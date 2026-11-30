// rive-rig.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_rive_rig_js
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
        // sm (rive-rig.js:11), called directly
        static double H168(double t_148) { return ((t_148 * t_148) * (3D - (2D * t_148))); }
        // clamp (rive-rig.js:20), called directly
        static double H393(double v_396, double a_394, double b_395) { return Max(a_394, Min(b_395, v_396)); }
        // SM (rive-rig.js:21), called directly
        static double H391(double x_392) { x_392 = H393(x_392, 0D, 1D); return ((x_392 * x_392) * (3D - (2D * x_392))); }
        // r2 (rive-rig.js:20), called directly
        static double H397(double n_398) { return (Round((n_398 * 100D)) / 100D); }
        // vis (rive-rig.js:583), called directly
        static double H1176(double z_1164) { return H391(((z_1164 - 1.5) / 6D)); }
        // lerp (rive-rig.js:20), called directly
        static double H2258(double a_2259, double b_2260, double t_2261) { return (a_2259 + ((b_2260 - a_2259) * t_2261)); }
        // hs (rive-rig.js:928), called directly
        static double H3655(double i_3628) { return ((((FdLibm.Sin(((i_3628 * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D); }
        // wrap (rive-rig.js:60), called directly
        static double H6429(double a_6410) { return FdLibm.Atan2(FdLibm.Sin(a_6410), FdLibm.Cos(a_6410)); }
        // clamp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_clamp(double p0, double p1, double p2) => H393(p0, p1, p2);
        // SM, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_SM(double p0) => H391(p0);
        // r2, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_r2(double p0) => H397(p0);
        // lerp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_lerp(double p0, double p1, double p2) => H2258(p0, p1, p2);
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("[a-zA-Z]|-?\\d*\\.?\\d+(?:e-?\\d+)?", "g");
RX1 = JsRegExp.Compile("[a-zA-Z]", "");
RX2 = JsRegExp.Compile("R$", "");
RX3 = JsRegExp.Compile("L$", "");
RX4 = JsRegExp.Compile("dance", "");
RX5 = JsRegExp.Compile("url\\([\"']?#([^\"')]+)[\"']?\\)", "");
RX6 = JsRegExp.Compile("^#f{6}$", "i");
RX7 = JsRegExp.Compile("url\\(#([^)]+)\\)", "");
RX8 = JsRegExp.Compile("Q", "g");
RX9 = JsRegExp.Compile("[MQZ]", "g");
RX10 = JsRegExp.Compile("[CLAHVS]", "i");
RX11 = JsRegExp.Compile("-?\\d+\\.?\\d*", "g");
RX12 = JsRegExp.Compile("rgba?\\(([\\d.]+),\\s*([\\d.]+),\\s*([\\d.]+)", "");
RX13 = JsRegExp.Compile("^#([\\da-f]{3}|[\\da-f]{6})$", "i");
RX14 = JsRegExp.Compile(".", "g");
_ic = NewIC(3313);
_mc = NewMC(781);
_sh = new Shape[284];
_ln = new string[][] {
new string[] { "c" },
new string[] { "c", "p" },
new string[] { "c", "p" },
new string[] { "c", "p" },
new string[] { "frozen" },
new string[] { "name", "t0" },
new string[] { "name", "t0" },
new string[] { "S", "t0", "x", "y" },
new string[] { "S", "t0", "x", "y" },
new string[] { "x", "y", "vx", "vy", "g", "life", "age", "r", "col", "kind", "ph", "gy" },
new string[] { "g", "b", "rc", "on", "m0", "cx", "hw" },
new string[] { "x", "y", "a" },
new string[] { "f", "w", "wl", "last" },
new string[] { "x", "y" },
new string[] { "lx", "ly", "yw", "vx", "vy" },
new string[] { "s", "c", "n" },
new string[] { "body", "head", "collar", "prop" },
new string[] { "r" },
new string[] { "c", "p" },
new string[] { "q", "z", "w" },
new string[] { "back", "bodyF", "headF" },
new string[] { "q", "w" },
new string[] { "a", "v", "x", "y", "vx", "vy", "t" },
new string[] { "x", "y" },
new string[] { "c", "r" },
new string[] { "length" },
new string[] { "p", "w" },
new string[] { "r", "n", "e", "len", "w", "o", "rim", "i" },
new string[] { "mesh", "sp", "nH", "nB", "tipF", "lay", "layUp" },
new string[] { "b1", "b2", "t", "n", "len", "i" },
new string[] { "b1", "b2", "t", "n", "len", "i" },
new string[] { "w" },
new string[] { "A", "B", "G", "QN", "sp" },
new string[] { "e", "ctm", "inv", "idx" },
new string[] { "e", "col", "sc", "forced", "k" },
new string[] { "e", "col", "sc", "forced", "ft" },
new string[] { "e", "fl", "sw0", "cap", "join", "col", "sc" },
new string[] { "out", "late", "tubes" },
new string[] { "par", "ts", "p" },
new string[] { "x", "y", "width", "height" },
new string[] { "mask", "data-lt" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill", "data-lt" },
new string[] { "pointer-events", "data-lt" },
new string[] { "clip-path" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "k", "size", "src", "g", "tube", "occ", "col", "gs", "sh", "hi", "tc" },
new string[] { "clip-path" },
new string[] { "o", "w", "src", "c", "e" },
new string[] { "pointer-events", "data-lt" },
new string[] { "fill", "stroke-linecap", "stroke-linejoin", "mask" },
new string[] { "k", "size", "src", "g", "occ", "st", "col", "sh", "mw", "mb" },
new string[] { "fill", "stroke-linecap", "stroke-linejoin", "pointer-events", "data-lt" },
new string[] { "g", "wg", "c0", "w0", "ps" },
new string[] { "gm", "tint", "cast", "part", "tailOL", "whOL", "ga", "ghi" },
new string[] { "name", "t0" },
new string[] { "viewBox", "width", "height" },
new string[] { "mk", "ellS", "toD", "parsePath", "ellAx", "smoothD", "SM", "clamp", "lerp", "r2", "D2R", "TAU", "Fol", "earSec", "flat", "hull", "closedD" },
new string[] { "fill", "opacity" },
new string[] { "filter" },
new string[] { "fill", "stroke", "stroke-width", "opacity", "stroke-linecap", "filter" },
new string[] { "length" },
new string[] { "stroke-width", "stroke-linejoin" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-dasharray", "stroke-linecap", "opacity" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "opacity" },
new string[] { "sh", "segs", "hl", "lo", "st", "bk", "bki", "bkp", "rg", "tg", "ti", "gl" },
new string[] { "mask" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-linecap", "stroke-linejoin" },
new string[] { "fill" },
new string[] { "fill", "opacity", "filter", "clip-path" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-linejoin" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-linecap" },
new string[] { "fill" },
new string[] { "fill", "opacity", "clip-path" },
new string[] { "leg", "f", "p", "clip" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linejoin" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill", "opacity" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill", "opacity" },
new string[] { "fill" },
new string[] { "fill", "opacity", "clip-path" },
new string[] { "o", "n", "clip" },
new string[] { "id", "maskUnits", "x", "y", "width", "height" },
new string[] { "x", "y", "width", "height", "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill", "opacity" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "clip-path" },
new string[] { "fill" },
new string[] { "fill", "opacity" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-linecap", "stroke-linejoin" },
new string[] { "clip-path" },
new string[] { "fill", "opacity" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "g", "e", "tp", "h1", "h2", "clip" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-linejoin" },
new string[] { "fill", "stroke", "stroke-width", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-linecap", "opacity" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "fill", "opacity" },
new string[] { "th", "t" },
new string[] { "th", "t" },
new string[] { "C", "rt", "rb", "w", "list" },
new string[] { "x", "y" },
new string[] { "o", "n", "ux", "uy", "len" },
new string[] { "s" },
new string[] { "length" },
new string[] { "length" },
new string[] { "length" },
new string[] { "body", "skull", "muzzle", "mane", "spk", "hx", "crown", "pup", "nose", "noseHL", "belly", "collar", "fx", "fxBig", "fxC", "feet", "web", "wing", "wingF", "webT", "ears", "arms", "tail", "stripes", "back", "wh", "tufts", "crest" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linejoin", "stroke-linecap" },
new string[] { "length" },
new string[] { "fill", "stroke" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "mB", "back", "mBF", "bodyF", "mHF", "headF" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linejoin", "stroke-linecap" },
new string[] { "length" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "pre", "domeB", "post", "domeF", "fs" },
new string[] { "r", "x", "y" },
new string[] { "x", "y" },
new string[] { "cx", "x", "y" },
new string[] { "from", "to", "t0", "d" },
new string[] { "S", "t0" },
new string[] { "S", "t0", "x", "y" },
new string[] { "name", "t0" },
new string[] { "l", "io", "s", "o", "i", "bk" },
new string[] { "c", "p" },
new string[] { "c", "p" },
new string[] { "c" },
new string[] { "th", "D", "r" },
new string[] { "th", "D", "r" },
new string[] { "R", "cx", "cy", "rx", "ry", "vfn", "n" },
new string[] { "s", "ph", "r" },
new string[] { "s", "cx", "cy", "hw", "hd" },
new string[] { "secs", "amax", "nx", "ny" },
new string[] { "tail", "pad", "inner", "muzzle", "nose", "cheek", "mouth", "whisker", "stripe", "arm", "g" },
new string[] { "side", "pivot", "tip", "d", "inner" },
new string[] { "side", "pivot", "tip", "d", "inner" },
new string[] { "side", "e", "pivot" },
new string[] { "side", "e", "pivot" },
new string[] { "G", "top", "head", "neck", "c", "body", "feet", "ears", "arms", "tail", "eyes", "eyeR", "tail3", "whiskers", "stripes", "back" },
new string[] { "mittens" },
new string[] { "tail", "tailB", "pad", "inner", "muzzle", "nose", "cheek", "mouth", "whisker", "stripe", "arm", "g", "ge", "tailHL" },
new string[] { "side", "flop", "lobe", "pivot", "tip", "d" },
new string[] { "side", "flop", "lobe", "pivot", "tip", "d" },
new string[] { "side", "e", "pivot" },
new string[] { "side", "e", "pivot" },
new string[] { "d", "fill", "op" },
new string[] { "d", "stroke", "sw" },
new string[] { "ys", "af", "ab", "w", "rx", "rz", "dark", "light" },
new string[] { "d", "fill", "ring" },
new string[] { "x", "y", "r", "fill" },
new string[] { "tail", "tailB", "pad", "inner", "muzzle", "nose", "cheek", "mouth", "whisker", "stripe", "arm", "g", "tailHL" },
new string[] { "wcr" },
new string[] { "side", "pivot", "tip", "d" },
new string[] { "side", "pivot", "tip", "d" },
new string[] { "side", "e", "pivot" },
new string[] { "side", "e", "pivot" },
new string[] { "c", "d" },
new string[] { "c", "d" },
new string[] { "d", "fill", "op" },
new string[] { "d", "fill", "op" },
new string[] { "d", "stroke", "sw" },
new string[] { "d", "fill" },
new string[] { "ys", "af", "ab", "w", "rx", "rz", "dark", "light", "stitch" },
new string[] { "d", "fill", "ring" },
new string[] { "x", "y", "r", "fill", "metal" },
new string[] { "tail", "tailB", "pad", "inner", "muzzle", "nose", "cheek", "mouth", "whisker", "stripe", "arm", "g" },
new string[] { "pcr" },
new string[] { "side", "pivot", "tip", "d", "inner" },
new string[] { "side", "pivot", "tip", "d", "inner" },
new string[] { "side", "e", "pivot" },
new string[] { "side", "e", "pivot" },
new string[] { "d", "fill" },
new string[] { "d", "fill" },
new string[] { "d", "fill", "op" },
new string[] { "G", "top", "head", "neck", "c", "grads", "body", "belly", "bellyTurn", "feet", "pads", "ears", "arms", "tail", "eyes", "eyeR", "tail3", "tailWag", "tailK", "tailTaper", "tailShade", "muzzle", "nose", "mouth", "cheeks", "faceExtra", "whiskers", "stripes", "back" },
new string[] { "pad", "inner", "muzzle", "nose", "cheek", "mouth", "whisker", "stripe", "arm", "g" },
new string[] { "fcr" },
new string[] { "c", "r", "lift", "white", "d", "fill" },
new string[] { "c", "r", "lift", "white", "d", "fill" },
new string[] { "side", "e", "pivot" },
new string[] { "side", "e", "pivot" },
new string[] { "d", "fill", "op" },
new string[] { "d", "fill", "op" },
new string[] { "d", "fill", "op" },
new string[] { "d", "fill", "op" },
new string[] { "d", "fill" },
new string[] { "d", "fill" },
new string[] { "G", "top", "head", "neck", "c", "grads", "body", "belly", "bellyTurn", "feet", "footS", "pads", "tufts", "eyeDome", "ears", "arms", "eyes", "eyeR", "muzzle", "nose", "mouth", "cheeks", "faceExtra", "whiskers", "stripes", "back" },
new string[] { "armL", "armR" },
new string[] { "earL", "earR" },
new string[] { "sq", "lean", "htilt", "wag", "earR" },
new string[] { "loop", "look", "k" },
new string[] { "lx", "ly", "turn", "pitch", "htilt", "lean", "sq", "armL", "armR", "footL", "footR" },
new string[] { "dur", "ev", "k" },
new string[] { "dur", "loop", "k" },
new string[] { "dur", "ev", "k" },
new string[] { "dur", "loop", "k" },
new string[] { "dur", "loop", "k" },
new string[] { "dur", "ev", "k" },
new string[] { "dur", "noBlink", "ev", "k" },
new string[] { "idle", "look", "squish", "spin", "hop", "happy", "surprised", "sleep" },
new string[] { "dur", "k" },
new string[] { "dent", "lean", "close", "hap", "smile", "open", "sq" },
new string[] { "dur", "k" },
new string[] { "dent", "sq" },
new string[] { "dur", "k" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vx", "vy", "g", "life", "r", "col", "kind", "out" },
new string[] { "n", "sp", "vy", "g", "life", "r", "kind" },
new string[] { "n", "sp", "vx", "vy", "g", "life", "r", "kind", "out" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vx", "vy", "g", "life", "r", "col", "kind", "out" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vx", "vy", "g", "life", "r", "kind", "out", "hop" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vy", "g", "life", "r", "col", "kind" },
new string[] { "n", "sp", "vx", "vy", "g", "life", "r", "col", "kind", "out" },
new string[] { "crumb", "drop", "splash", "tear", "gush", "bubble", "bigbubble", "spark", "heart", "stink", "steam", "foam", "seed", "sneeze", "note", "sweat", "duck", "dust", "sprinkle", "salt", "ketchup", "coffee", "gust" },
new string[] { "body", "footL", "footR", "tail" },
new string[] { "dir", "sh", "rim", "rimC", "line", "cast", "contact" },
new string[] { "line" },
new string[] { "line", "lineC" },
new string[] { "line", "lineC" },
new string[] { "line", "lineC" },
new string[] { "v", "setLook", "look", "lineOf", "HYAW", "SOFT", "DEFS", "mount", "STATES", "REST", "FIDGETS", "FIDK", "PRESS", "REL", "PRE", "EZ", "kv", "r2", "star4", "clamp", "SM", "add", "emit", "tick1" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic6160 = _ic;
V FAB_8 = default;
V fabricFx_9 = default;
V NS_10 = default;
double D2R_11 = 0;
double TAU_12 = 0;
V clamp_13 = default;
V r2_14 = default;
V lerp_15 = default;
V SM_16 = default;
V bez_17 = default;
V EZ_18 = default;
V kv_19 = default;
V Fol_20 = default;
V parsePath_21 = default;
V ellS_22 = default;
V furRing_23 = default;
V furPts_24 = default;
V toD_25 = default;
V smoothD_26 = default;
V flat_27 = default;
V hull_28 = default;
V closedD_29 = default;
V ellAx_30 = default;
V earSec_31 = default;
V mk_32 = default;
V star4_33 = default;
V DEFS_34 = default;
V REST_35 = default;
V AR_36 = default;
V ER_37 = default;
V STATES_38 = default;
V RELEASE_39 = default;
V POKE_40 = default;
V HYAW_41 = default;
V SOFT_42 = default;
V poseAt_43 = default;
V DENT_44 = default;
V setState_45 = default;
V fire_46 = default;
V poke_47 = default;
V region_48 = default;
V PRE_49 = default;
V where_50 = default;
V emit_51 = default;
V drawParts_52 = default;
V wPrep_53 = default;
V DUCK_54 = default;
V bub_55 = default;
V dustBath_56 = default;
V water_57 = default;
V blinkC_58 = default;
V tick_59 = default;
V whipFx_60 = default;
V FX_61 = default;
V render_62 = default;
V coatBuild_63 = default;
V hogBuild_64 = default;
V ALL_65 = default;
V raf_66 = default;
V last_67 = default;
double UID_68 = 0;
V loop_69 = default;
V kick_70 = default;
V LPARTS_71 = default;
V LOCC_72 = default;
V LRECT_73 = default;
V LOOK0_74 = default;
V MODES_75 = default;
double LOOK_76 = 0;
V rgbP_77 = default;
V rgbOf_78 = default;
V hsl_79 = default;
V hex_80 = default;
V lineOf_81 = default;
V shadeOf_82 = default;
V mixHex_83 = default;
V lightSrc_84 = default;
V FACE_85 = default;
V applyLook_86 = default;
V faceLines_87 = default;
V sqSvgPt_88 = default;
V outlineEls_89 = default;
V SVGNS_90 = default;
V outline_91 = default;
V outlineTick_92 = default;
V setLight_93 = default;
V litTick_94 = default;
V mount_95 = default;
V FIDGETS_96 = default;
V FIDK_97 = default;
V PRESS_98 = default;
V REL_99 = default;
if (_self1.IsNullish) _self1 = GlobalV;
fabricFx_9 = Fn((V _self100, int _argc101, V _a103, V _a104, V _a105, V _a106, V[] _rest102) => {
MC[] _mc120 = _mc;
IC[] _ic119 = _ic;
if (_self100.IsNullish) _self100 = GlobalV;
if (SEq(FAB_8, V.Null)) {
FAB_8 = ((V)(""));
try {
double S_107 = 0;
V cv_108 = default;
V x_109 = default;
V im_110 = default;
double sd_111 = 0;
V rnd_112 = default;
V oct_113 = default;
V o1_114 = default;
V o2_115 = default;
double B_116 = 0;
V cb_117 = default;
V xb_118 = default;
S_107 = 128D;
cv_108 = InvokeC(GV("document", ref _ic119[0]), "createElement", ref _mc120[0], ((V)("canvas")));
SetC(cv_108, "width", SetC(cv_108, "height", ((V)(S_107)), ref _ic119[1]), ref _ic119[2]);
x_109 = InvokeC(cv_108, "getContext", ref _mc120[1], ((V)("2d")));
im_110 = InvokeC(x_109, "createImageData", ref _mc120[2], ((V)(S_107)), ((V)(S_107)));
sd_111 = 7D;
rnd_112 = Fn((V _arrowThis127, int _argc121, V _a123, V _a124, V _a125, V _a126, V[] _rest122) => {
return ((V)(((sd_111 = ((sd_111 * 16807D) % 2147483647D)) / 2147483647D)));
}, 0, "", true);
oct_113 = Fn((V _arrowThis135, int _argc128, V n_134, V _a131, V _a132, V _a133, V[] _rest129) => {
MC[] _mc141 = _mc;
V g_136 = default;
double c_137 = 0;
V sm_138 = default;
g_136 = Arr();
{
double i_139 = 0;
i_139 = 0D;
while (true) {
if (!((i_139 < (ToNum(n_134) * ToNum(n_134))))) break;
PushC(g_136, ref _mc141[3], Call(rnd_112, V.Undef));
i_139++;
}
}
c_137 = (S_107 / ToNum(n_134));
sm_138 = Fn((V _arrowThis149, int _argc142, V t_148, V _a145, V _a146, V _a147, V[] _rest143) => {
return ((V)(((ToNum(t_148) * ToNum(t_148)) * (3D - (2D * ToNum(t_148))))));
}, 1, "", true);
return Fn((V _arrowThis158, int _argc150, V px_156, V py_157, V _a154, V _a155, V[] _rest151) => {
double gx_159 = 0;
double gy_160 = 0;
double x0_161 = 0;
double y0_162 = 0;
double fx_163 = 0;
double fy_164 = 0;
V a_165 = default;
V t_166 = default;
V b_167 = default;
gx_159 = (ToNum(px_156) / c_137);
gy_160 = (ToNum(py_157) / c_137);
x0_161 = System.Math.Floor(gx_159);
y0_162 = System.Math.Floor(gy_160);
fx_163 = H168((gx_159 - x0_161));
fy_164 = H168((gy_160 - y0_162));
a_165 = Fn((V _arrowThis177, int _argc169, V i_175, V j_176, V _a173, V _a174, V[] _rest170) => {
return GetIdx(g_136, (((ToNum(Add(((V)((ToNum(j_176) % ToNum(n_134)))), n_134)) % ToNum(n_134)) * ToNum(n_134)) + (ToNum(Add(((V)((ToNum(i_175) % ToNum(n_134)))), n_134)) % ToNum(n_134))));
}, 2, "", true);
t_166 = Add(Call(a_165, V.Undef, ((V)(x0_161)), ((V)(y0_162))), ((V)(((ToNum(Call(a_165, V.Undef, ((V)((x0_161 + 1D))), ((V)(y0_162)))) - ToNum(Call(a_165, V.Undef, ((V)(x0_161)), ((V)(y0_162))))) * fx_163))));
b_167 = Add(Call(a_165, V.Undef, ((V)(x0_161)), ((V)((y0_162 + 1D)))), ((V)(((ToNum(Call(a_165, V.Undef, ((V)((x0_161 + 1D))), ((V)((y0_162 + 1D))))) - ToNum(Call(a_165, V.Undef, ((V)(x0_161)), ((V)((y0_162 + 1D)))))) * fx_163))));
return Add(t_166, ((V)(((ToNum(b_167) - ToNum(t_166)) * fy_164))));
return default;
}, 2, "", true);
return default;
}, 1, "", true);
o1_114 = Call(oct_113, V.Undef, ((V)(32D)));
o2_115 = Call(oct_113, V.Undef, ((V)(64D)));
{
double y_178 = 0;
y_178 = 0D;
while (true) {
if (!((y_178 < S_107))) break;
{
double X_180 = 0;
X_180 = 0D;
while (true) {
if (!((X_180 < S_107))) break;
double v_182 = 0;
double k_183 = 0;
v_182 = (ToNum(Add(Call(o1_114, V.Undef, ((V)(X_180)), ((V)(y_178))), Call(o2_115, V.Undef, ((V)(X_180)), ((V)(y_178))))) / 2D);
k_183 = (((y_178 * S_107) + X_180) * 4D);
SetIdx(GetC(im_110, "data", ref _ic119[3]), (k_183 + 3D), ((V)(Round(((0.2 * 255D) * v_182)))));
X_180++;
}
}
y_178++;
}
}
InvokeC(x_109, "putImageData", ref _mc120[4], im_110, ((V)(0D)), ((V)(0D)));
B_116 = 1024D;
cb_117 = InvokeC(GV("document", ref _ic119[4]), "createElement", ref _mc120[5], ((V)("canvas")));
SetC(cb_117, "width", SetC(cb_117, "height", ((V)(B_116)), ref _ic119[5]), ref _ic119[6]);
xb_118 = InvokeC(cb_117, "getContext", ref _mc120[6], ((V)("2d")));
SetC(xb_118, "fillStyle", InvokeC(xb_118, "createPattern", ref _mc120[7], cv_108, ((V)("repeat"))), ref _ic119[7]);
InvokeC(xb_118, "fillRect", ref _mc120[8], ((V)(0D)), ((V)(0D)), ((V)(B_116)), ((V)(B_116)));
FAB_8 = InvokeC(cb_117, "toDataURL", ref _mc120[9], ((V)("image/png")));
} catch (System.Exception _ex184) {
V e_185 = default;
e_185 = Caught(_ex184);
FAB_8 = ((V)(""));
}
}
return ((V)((Truthy(FAB_8) ? JsStrBuf.Begin().S("<feImage href=\"").V(FAB_8).S("\" x=\"-30\" y=\"-30\" width=\"160\" height=\"160\" preserveAspectRatio=\"none\"/>").End() : "<feFlood flood-opacity=\"0\"/>")));
return default;
}, 0, "fabricFx", false);
parsePath_21 = Fn((V _self186, int _argc187, V d_193, V _a190, V _a191, V _a192, V[] _rest188) => {
MC[] _mc203 = _mc;
V tk_194 = default;
double i_195 = 0;
V cmd_196 = default;
V x_197 = default;
V y_198 = default;
V sx_199 = default;
V sy_200 = default;
V @out_201 = default;
V n_202 = default;
if (_self186.IsNullish) _self186 = GlobalV;
tk_194 = (InvokeC(d_193, "match", ref _mc203[10], NewRegExp(RX0, "[a-zA-Z]|-?\\d*\\.?\\d+(?:e-?\\d+)?", "g")) is var _t204 && Truthy(_t204) ? _t204 : Arr());
i_195 = 0D;
cmd_196 = ((V)(""));
x_197 = ((V)(0D));
y_198 = ((V)(0D));
sx_199 = ((V)(0D));
sy_200 = ((V)(0D));
@out_201 = Arr();
n_202 = Fn((V _arrowThis211, int _argc205, V _a207, V _a208, V _a209, V _a210, V[] _rest206) => {
return ((V)(ToNum(GetIdx(tk_194, i_195++))));
}, 0, "", true);
while (Lt(((V)(i_195)), GetLen(tk_194))) {
V C_212 = default;
V rel_213 = default;
V ox_214 = default;
V oy_215 = default;
if (Truthy(InvokeC(NewRegExp(RX1, "[a-zA-Z]", ""), "test", ref _mc203[11], GetIdx(tk_194, i_195)))) {
cmd_196 = GetIdx(tk_194, i_195++);
}
C_212 = InvokeC(cmd_196, "toUpperCase", ref _mc203[12]);
rel_213 = (!SEq(cmd_196, C_212) ? V.True : V.False);
ox_214 = (Truthy(rel_213) ? x_197 : ((V)(0D)));
oy_215 = (Truthy(rel_213) ? y_198 : ((V)(0D)));
if (SEqS(C_212, "Z")) {
PushC(@out_201, ref _mc203[13], Lit(ref _sh[0], _ln[0], ((V)("Z"))));
x_197 = sx_199;
y_198 = sy_200;
continue;
}
if ((SEqS(C_212, "M") || SEqS(C_212, "L"))) {
V p_216 = default;
p_216 = Arr(Add(ox_214, Call(n_202, V.Undef)), Add(oy_215, Call(n_202, V.Undef)));
PushC(@out_201, ref _mc203[14], Lit(ref _sh[1], _ln[1], C_212, Arr(p_216)));
{ V _t217 = p_216;
{ V _t218 = ListOf(_t217);
{ V _t219 = GetIdx(_t218, 0D);
x_197 = _t219; }
{ V _t220 = GetIdx(_t218, 1D);
y_198 = _t220; }
} }
if (SEqS(C_212, "M")) {
sx_199 = x_197;
sy_200 = y_198;
cmd_196 = ((V)((Truthy(rel_213) ? "l" : "L")));
}
} else {
if (SEqS(C_212, "Q")) {
V a_221 = default;
V b_222 = default;
a_221 = Arr(Add(ox_214, Call(n_202, V.Undef)), Add(oy_215, Call(n_202, V.Undef)));
b_222 = Arr(Add(ox_214, Call(n_202, V.Undef)), Add(oy_215, Call(n_202, V.Undef)));
PushC(@out_201, ref _mc203[15], Lit(ref _sh[2], _ln[2], ((V)("Q")), Arr(a_221, b_222)));
{ V _t223 = b_222;
{ V _t224 = ListOf(_t223);
{ V _t225 = GetIdx(_t224, 0D);
x_197 = _t225; }
{ V _t226 = GetIdx(_t224, 1D);
y_198 = _t226; }
} }
} else {
if (SEqS(C_212, "C")) {
V a_227 = default;
V b_228 = default;
V c_229 = default;
a_227 = Arr(Add(ox_214, Call(n_202, V.Undef)), Add(oy_215, Call(n_202, V.Undef)));
b_228 = Arr(Add(ox_214, Call(n_202, V.Undef)), Add(oy_215, Call(n_202, V.Undef)));
c_229 = Arr(Add(ox_214, Call(n_202, V.Undef)), Add(oy_215, Call(n_202, V.Undef)));
PushC(@out_201, ref _mc203[16], Lit(ref _sh[3], _ln[3], ((V)("C")), Arr(a_227, b_228, c_229)));
{ V _t230 = c_229;
{ V _t231 = ListOf(_t230);
{ V _t232 = GetIdx(_t231, 0D);
x_197 = _t232; }
{ V _t233 = GetIdx(_t231, 1D);
y_198 = _t233; }
} }
} else {
i_195++;
}
}
}
}
return @out_201;
return default;
}, 1, "parsePath", false);
poseAt_43 = Fn((V _self234, int _argc235, V name_241, V t_242, V key_243, V _a240, V[] _rest236) => {
MC[] _mc250 = _mc;
IC[] _ic248 = _ic;
V st_244 = default;
V P_245 = default;
V id_246 = default;
double tl_247 = 0;
if (_self234.IsNullish) _self234 = GlobalV;
if (Truthy((key_243 is var _t249 && !Truthy(_t249) ? _t249 : GetC(GV("window", ref _ic248[8]), "SquishLazy", ref _ic248[9])))) {
InvokeC(GetC(GV("window", ref _ic248[10]), "SquishLazy", ref _ic248[11]), "need", ref _mc250[17], key_243);
}
st_244 = ((key_243 is var _t251 && !Truthy(_t251) ? _t251 : GetK(STATES_38, ((V)(JsStrBuf.Begin().V(name_241).S("@").V(key_243).End())))) is var _t252 && Truthy(_t252) ? _t252 : GetK(STATES_38, name_241));
P_245 = Object_assign(NewObj(0).V, REST_35);
id_246 = GetC(STATES_38, "idle", ref _ic248[12]);
if (!SEqS(name_241, "idle")) {
double ti_253 = 0;
ti_253 = (ToNum(t_242) % ToNum(GetC(id_246, "loop", ref _ic248[13])));
{
foreach (V _k254 in ForInKeys(GetC(id_246, "k", ref _ic248[14]))) {
V k_255 = default;
k_255 = _k254;
SetK(P_245, k_255, Call(kv_19, V.Undef, GetK(GetC(id_246, "k", ref _ic248[15]), k_255), ((V)(ti_253))));
}
}
}
tl_247 = (Truthy(GetC(st_244, "loop", ref _ic248[18])) ? (ToNum(t_242) % ToNum(GetC(st_244, "loop", ref _ic248[16]))) : Min(ToNum(t_242), ToNum((GetC(st_244, "dur", ref _ic248[17]) is var _t256 && Truthy(_t256) ? _t256 : t_242))));
{
foreach (V _k257 in ForInKeys(GetC(st_244, "k", ref _ic248[19]))) {
V k_258 = default;
k_258 = _k257;
SetK(P_245, k_258, Call(kv_19, V.Undef, GetK(GetC(st_244, "k", ref _ic248[20]), k_258), ((V)(tl_247))));
}
}
if (Truthy(GetC(st_244, "breathe", ref _ic248[21]))) {
V bk_259 = default;
bk_259 = GetC(st_244, "breathe", ref _ic248[22]);
OpSetC(P_245, "sq", 0, ((V)(((FdLibm.Sin((ToNum(t_242) / 640D)) * 0.013) * ToNum(bk_259)))), ref _ic248[23]);
OpSetC(P_245, "lean", 0, ((V)(((FdLibm.Sin((ToNum(t_242) / 1350D)) * 0.4) * ToNum(bk_259)))), ref _ic248[24]);
OpSetC(P_245, "htilt", 0, ((V)(((FdLibm.Sin(((ToNum(t_242) / 1900D) + 1D)) * 0.8) * ToNum(bk_259)))), ref _ic248[25]);
}
return P_245;
return default;
}, 3, "poseAt", false);
setState_45 = Fn((V _self260, int _argc261, V I_267, V name_268, V now_269, V keepQ_270, V[] _rest262) => {
MC[] _mc273 = _mc;
IC[] _ic272 = _ic;
V st_271 = default;
if (_self260.IsNullish) _self260 = GlobalV;
if (!(Truthy(GetK(STATES_38, name_268)))) {
name_268 = ((V)("idle"));
}
if (Truthy(GetC(GV("window", ref _ic272[26]), "SquishConfig", ref _ic272[27]))) {
name_268 = InvokeC(GetC(GV("window", ref _ic272[29]), "SquishConfig", ref _ic272[30]), "gateState", ref _mc273[18], GetC(I_267, "ak", ref _ic272[28]), name_268, STATES_38);
}
if (!(Truthy(keepQ_270))) {
SetC(I_267, "queue", Arr(), ref _ic272[31]);
}
if (Truthy(GetC(GetK(STATES_38, name_268), "seq", ref _ic272[32]))) {
SetC(I_267, "queue", InvokeC(GetC(GetK(STATES_38, name_268), "seq", ref _ic272[33]), "slice", ref _mc273[19], ((V)(1D))), ref _ic272[34]);
name_268 = GetI(GetC(GetK(STATES_38, name_268), "seq", ref _ic272[35]), 0);
if (!(Truthy(GetK(STATES_38, name_268)))) {
name_268 = ((V)("idle"));
}
if (Truthy(GetC(GV("window", ref _ic272[36]), "SquishConfig", ref _ic272[37]))) {
name_268 = InvokeC(GetC(GV("window", ref _ic272[39]), "SquishConfig", ref _ic272[40]), "gateState", ref _mc273[20], GetC(I_267, "ak", ref _ic272[38]), name_268, STATES_38);
}
}
SetC(I_267, "prev", (Truthy(GetC(I_267, "prev", ref _ic272[46])) ? Lit(ref _sh[4], _ln[4], GetC(I_267, "lastP", ref _ic272[41])) : Lit(ref _sh[5], _ln[5], GetC(GetC(I_267, "cur", ref _ic272[42]), "name", ref _ic272[43]), GetC(GetC(I_267, "cur", ref _ic272[44]), "t0", ref _ic272[45]))), ref _ic272[47]);
SetC(I_267, "cur", Lit(ref _sh[6], _ln[6], name_268, now_269), ref _ic272[48]);
SetC(I_267, "bt0", now_269, ref _ic272[49]);
SetC(I_267, "bd", (GetC(GetK(STATES_38, name_268), "blend", ref _ic272[50]) is var _t274 && Truthy(_t274) ? _t274 : ((V)(280D))), ref _ic272[51]);
SetC(I_267, "evC", ((V)((-1D))), ref _ic272[52]);
SetC(I_267, "evF", NewObj(0).V, ref _ic272[53]);
SetC(I_267, "ctr", NewObj(0).V, ref _ic272[54]);
SetC(I_267, "ctT", NewObj(0).V, ref _ic272[55]);
SetC(I_267, "emL", NewObj(0).V, ref _ic272[56]);
st_271 = GetK(STATES_38, name_268);
if (Truthy(GetC(st_271, "tap", ref _ic272[57]))) {
V tp_275 = default;
tp_275 = (Truthy(GetC(I_267, "fromM", ref _ic272[61])) ? InvokeC(I_267, "fromM", ref _mc273[21], GetI(GetC(st_271, "tap", ref _ic272[58]), 0), GetI(GetC(st_271, "tap", ref _ic272[59]), 1)) : GetC(st_271, "tap", ref _ic272[60]));
PushC(GetC(I_267, "shots", ref _ic272[62]), ref _mc273[22], Lit(ref _sh[7], _ln[7], DENT_44, now_269, GetI(tp_275, 0), GetI(tp_275, 1)));
}
if (Truthy(GetC(I_267, "onState", ref _ic272[63]))) {
InvokeC(I_267, "onState", ref _mc273[23], name_268);
}
return default;
}, 4, "setState", false);
fire_46 = Fn((V _self276, int _argc277, V I_283, V e_284, V now_285, V _a282, V[] _rest278) => {
IC[] _ic288 = _ic;
V n_286 = default;
V st_287 = default;
if (_self276.IsNullish) _self276 = GlobalV;
n_286 = GetI(e_284, 1);
SetK(GetC(I_283, "ctr", ref _ic288[65]), n_286, Add((GetK(GetC(I_283, "ctr", ref _ic288[64]), n_286) is var _t289 && Truthy(_t289) ? _t289 : ((V)(0D))), ((V)(1D))));
SetK(GetC(I_283, "ctT", ref _ic288[66]), n_286, now_285);
if ((SEqS(n_286, "blink") || SEqS(n_286, "blink2"))) {
SetC(I_283, "blinkT", now_285, ref _ic288[67]);
SetC(I_283, "dbl", (SEqS(n_286, "blink2") ? V.True : V.False), ref _ic288[68]);
SetC(I_283, "blinkAt", Add(now_285, ((V)(2600D))), ref _ic288[69]);
} else {
if (SEqS(n_286, "poke")) {
Call(poke_47, V.Undef, I_283, GetI(e_284, 2), GetI(e_284, 3), now_285);
} else {
if (SEqS(n_286, "emit")) {
Call(emit_51, V.Undef, I_283, GetI(e_284, 2), GetI(e_284, 3), GetI(e_284, 4));
}
}
}
st_287 = GetK(STATES_38, GetC(GetC(I_283, "cur", ref _ic288[70]), "name", ref _ic288[71]));
if (Truthy((GetC(st_287, "on", ref _ic288[72]) is var _t290 && !Truthy(_t290) ? _t290 : GetK(GetC(st_287, "on", ref _ic288[73]), n_286)))) {
InvokeK(GetC(st_287, "on", ref _ic288[74]), n_286, I_283, e_284, now_285);
}
return default;
}, 3, "fire", false);
poke_47 = Fn((V _self291, int _argc292, V I_298, V x_299, V y_300, V now_301, V[] _rest293) => {
MC[] _mc303 = _mc;
IC[] _ic302 = _ic;
if (_self291.IsNullish) _self291 = GlobalV;
PushC(GetC(I_298, "shots", ref _ic302[75]), ref _mc303[24], Lit(ref _sh[8], _ln[8], Call(POKE_40, V.Undef, ((V)((LtN(x_299, 50D) ? 1D : (-1D))))), now_301, x_299, y_300));
return default;
}, 4, "poke", false);
region_48 = Fn((V _self304, int _argc305, V I_311, V x_312, V y_313, V _a310, V[] _rest306) => {
MC[] _mc321 = _mc;
IC[] _ic318 = _ic;
V P_314 = default;
double dx_315 = 0;
double dh_316 = 0;
V L_317 = default;
if (_self304.IsNullish) _self304 = GlobalV;
P_314 = (GetC(I_311, "lastP", ref _ic318[76]) is var _t319 && Truthy(_t319) ? _t319 : REST_35);
x_312 = ((V)((ToNum(x_312) - ToNum(GetC(P_314, "x", ref _ic318[77])))));
y_313 = Add(y_313, GetC(P_314, "lift", ref _ic318[78]));
if (Truthy(GetC(I_311, "toM", ref _ic318[79]))) {
{ V _t320 = InvokeC(I_311, "toM", ref _mc321[25], x_312, y_313);
{ V _t322 = ListOf(_t320);
{ V _t323 = GetIdx(_t322, 0D);
x_312 = _t323; }
{ V _t324 = GetIdx(_t322, 1D);
y_313 = _t324; }
} }
}
dx_315 = (ToNum(x_312) - 50D);
dh_316 = Hypot(dx_315, (ToNum(y_313) - 46D));
L_317 = ((dx_315 < 0D) ? V.True : V.False);
if (((GtN(x_312, 74D) && GtN(y_313, 56D)) && LtN(y_313, 92D))) {
return ((V)("tail"));
}
if (GtN(y_313, 87D)) {
return ((V)((Truthy(L_317) ? "footL" : "footR")));
}
if ((LtN(y_313, 30D) && (System.Math.Abs(dx_315) > 9D))) {
return ((V)((Truthy(L_317) ? "earL" : "earR")));
}
if ((GeN(y_313, 70D) && (System.Math.Abs(dx_315) < 13D))) {
return ((V)("belly"));
}
if ((GeN(y_313, 64D) && (System.Math.Abs(dx_315) >= 13D))) {
return ((V)((Truthy(L_317) ? "sideL" : "sideR")));
}
if ((dh_316 < 31D)) {
if (LtN(y_313, 38D)) {
return ((V)("head"));
}
if ((((System.Math.Abs(dx_315) < 6D) && GeN(y_313, 50D)) && LtN(y_313, 62D))) {
return ((V)("nose"));
}
if (((GeN(y_313, 40D) && LtN(y_313, 52D)) && (System.Math.Abs((System.Math.Abs(dx_315) - 12D)) < 6D))) {
return ((V)((Truthy(L_317) ? "eyeL" : "eyeR")));
}
if (LtN(y_313, 50D)) {
return ((V)("head"));
}
return ((V)((Truthy(L_317) ? "cheekL" : "cheekR")));
}
return ((V)((Truthy(L_317) ? "sideL" : "sideR")));
return default;
}, 3, "region", false);
where_50 = FnTup((V _self325, int _argc326, V I_332, V w_333, V _a330, V _a331, V[] _rest327) => {
MC[] _mc339 = _mc;
IC[] _ic336 = _ic;
V p_334 = default;
double sd_335 = 0;
if (_self325.IsNullish) _self325 = GlobalV;
if (w_333.IsArr) {
return new Tup(GetI(w_333, 0), GetI(w_333, 1), ((V)((LtN(GetI(w_333, 0), 50D) ? (-1D) : 1D))));
}
p_334 = ((GetC(I_332, "W", ref _ic336[80]) is var _t337 && !Truthy(_t337) ? _t337 : GetK(GetC(I_332, "W", ref _ic336[81]), w_333)) is var _t338 && Truthy(_t338) ? _t338 : Arr(((V)(50D)), ((V)(50D))));
sd_335 = (Truthy(InvokeC(NewRegExp(RX3, "L$", ""), "test", ref _mc339[27], w_333)) ? (-1D) : (Truthy((InvokeC(NewRegExp(RX2, "R$", ""), "test", ref _mc339[26], w_333) is var _t340 && Truthy(_t340) ? _t340 : (SEqS(w_333, "tail") ? V.True : V.False))) ? 1D : 0D));
return new Tup(GetI(p_334, 0), GetI(p_334, 1), ((V)(sd_335)));
return default;
}, 2, "where", false);
emit_51 = Fn((V _self341, int _argc342, V I_348, V name_349, V w_350, V n_351, V[] _rest343) => {
MC[] _mc364 = _mc;
IC[] _ic357 = _ic;
V q_352 = default;
V x_353 = default;
V y_354 = default;
V sd_355 = default;
if (_self341.IsNullish) _self341 = GlobalV;
q_352 = GetK(PRE_49, name_349);
if (!(Truthy(q_352))) {
return default;
}
{ Tup _t356 = CallT(where_50, V.Undef, I_348, w_350).Listed();
x_353 = _t356.Get(0);
y_354 = _t356.Get(1);
sd_355 = _t356.Get(2);
}
n_351 = (n_351 is var _t358 && Truthy(_t358) ? _t358 : GetC(q_352, "n", ref _ic357[82]));
{
double i_359 = 0;
i_359 = 0D;
while (true) {
if (!((Lt(((V)(i_359)), n_351) && LtN(GetLen(GetC(I_348, "parts", ref _ic357[83])), 140D)))) break;
double a_361 = 0;
double m_362 = 0;
V side_363 = default;
a_361 = (ToNum(InvokeC(GV("Math", ref _ic357[84]), "random", ref _mc364[28])) * TAU_12);
m_362 = (ToNum(InvokeC(GV("Math", ref _ic357[85]), "random", ref _mc364[29])) * ToNum(GetC(q_352, "sp", ref _ic357[86])));
side_363 = (Truthy(GetC(q_352, "out", ref _ic357[88])) ? (sd_355 is var _t365 && Truthy(_t365) ? _t365 : ((V)((LtN(InvokeC(GV("Math", ref _ic357[87]), "random", ref _mc364[30]), 0.5) ? (-1D) : 1D)))) : ((V)(1D)));
PushC(GetC(I_348, "parts", ref _ic357[105]), ref _mc364[35], Lit(ref _sh[9], _ln[9], Add(x_353, ((V)((FdLibm.Cos(a_361) * 0.6)))), Add(y_354, ((V)((FdLibm.Sin(a_361) * 0.6)))), ((V)(((ToNum((GetC(q_352, "vx", ref _ic357[89]) is var _t366 && Truthy(_t366) ? _t366 : ((V)(0D)))) * ToNum(side_363)) + (FdLibm.Cos(a_361) * m_362)))), Add((GetC(q_352, "vy", ref _ic357[90]) is var _t367 && Truthy(_t367) ? _t367 : ((V)(0D))), ((V)(((FdLibm.Sin(a_361) * m_362) * 0.7)))), GetC(q_352, "g", ref _ic357[91]), ((V)((ToNum(GetC(q_352, "life", ref _ic357[92])) * (0.8 + (ToNum(InvokeC(GV("Math", ref _ic357[93]), "random", ref _mc364[31])) * 0.4))))), ((V)(0D)), Add(GetI(GetC(q_352, "r", ref _ic357[94]), 0), ((V)((ToNum(InvokeC(GV("Math", ref _ic357[95]), "random", ref _mc364[32])) * (ToNum(GetI(GetC(q_352, "r", ref _ic357[96]), 1)) - ToNum(GetI(GetC(q_352, "r", ref _ic357[97]), 0))))))), (Truthy(GetC(q_352, "col", ref _ic357[101])) ? GetIdx(GetC(q_352, "col", ref _ic357[98]), System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic357[99]), "random", ref _mc364[33])) * ToNum(GetLen(GetC(q_352, "col", ref _ic357[100])))))) : ((V)("#fff"))), GetC(q_352, "kind", ref _ic357[102]), ((V)((ToNum(InvokeC(GV("Math", ref _ic357[103]), "random", ref _mc364[34])) * TAU_12))), (Truthy(GetC(q_352, "hop", ref _ic357[104])) ? y_354 : V.Null)));
i_359++;
}
}
return default;
}, 4, "emit", false);
drawParts_52 = Fn((V _self368, int _argc369, V I_375, V dt_376, V _a373, V _a374, V[] _rest370) => {
MC[] _mc410 = _mc;
IC[] _ic409 = _ic;
JsStrBuf h_377 = null;
if (_self368.IsNullish) _self368 = GlobalV;
h_377 = new JsStrBuf("");
SetC(I_375, "parts", InvokeC(GetC(I_375, "parts", ref _ic409[201]), "filter", ref _mc410[37], Fn((V _arrowThis385, int _argc378, V p_384, V _a381, V _a382, V _a383, V[] _rest379) => {
MC[] _mc390 = _mc;
IC[] _ic389 = _ic;
double u_386 = 0;
double op_387 = 0;
V tr_388 = default;
OpSetC(p_384, "age", 0, ((V)((ToNum(dt_376) * 1000D))), ref _ic389[106]);
if (Gt(GetC(p_384, "age", ref _ic389[107]), GetC(p_384, "life", ref _ic389[108]))) {
return (false ? V.True : V.False);
}
OpSetC(p_384, "vy", 0, ((V)((ToNum(GetC(p_384, "g", ref _ic389[109])) * ToNum(dt_376)))), ref _ic389[110]);
OpSetC(p_384, "x", 0, ((V)((ToNum(GetC(p_384, "vx", ref _ic389[111])) * ToNum(dt_376)))), ref _ic389[112]);
OpSetC(p_384, "y", 0, ((V)((ToNum(GetC(p_384, "vy", ref _ic389[113])) * ToNum(dt_376)))), ref _ic389[114]);
if (((!GetC(p_384, "gy", ref _ic389[115]).IsNullish && Gt(GetC(p_384, "y", ref _ic389[116]), GetC(p_384, "gy", ref _ic389[117]))) && GtN(GetC(p_384, "vy", ref _ic389[118]), 0D))) {
SetC(p_384, "y", GetC(p_384, "gy", ref _ic389[119]), ref _ic389[120]);
SetC(p_384, "vy", ((V)(((-24D) * (0.85 + (ToNum(InvokeC(GV("Math", ref _ic389[121]), "random", ref _mc390[36])) * 0.3))))), ref _ic389[122]);
SetC(p_384, "land", GetC(p_384, "age", ref _ic389[123]), ref _ic389[124]);
}
u_386 = (ToNum(GetC(p_384, "age", ref _ic389[125])) / ToNum(GetC(p_384, "life", ref _ic389[126])));
op_387 = H397((Min(1D, (u_386 * 8D)) * (1D - H391(((u_386 - 0.7) / 0.3)))));
tr_388 = ((V)(JsStrBuf.Begin().S("translate(").N(H397(ToNum(GetC(p_384, "x", ref _ic389[127])))).S(" ").N(H397(ToNum(GetC(p_384, "y", ref _ic389[128])))).S(")").End()));
if (SEqS(GetC(p_384, "kind", ref _ic389[129]), "dot")) {
h_377.S("<circle cx=\"").N(H397(ToNum(GetC(p_384, "x", ref _ic389[130])))).S("\" cy=\"").N(H397(ToNum(GetC(p_384, "y", ref _ic389[131])))).S("\" r=\"").N(H397(ToNum(GetC(p_384, "r", ref _ic389[132])))).S("\" fill=\"").V(GetC(p_384, "col", ref _ic389[133])).S("\" opacity=\"").N(op_387).S("\"/>");
} else {
if (SEqS(GetC(p_384, "kind", ref _ic389[134]), "drop")) {
h_377.S("<path transform=\"").V(tr_388).S(" rotate(").N(H397((FdLibm.Atan2((-ToNum(GetC(p_384, "vx", ref _ic389[135]))), ToNum(GetC(p_384, "vy", ref _ic389[136]))) / D2R_11))).S(") scale(").N(H397(ToNum(GetC(p_384, "r", ref _ic389[137])))).S(")\" d=\"M0 -2 Q1.4 0.4 0 1.3 Q-1.4 0.4 0 -2Z\" fill=\"").V(GetC(p_384, "col", ref _ic389[138])).S("\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"").N(op_387).S("\"/>");
} else {
if (SEqS(GetC(p_384, "kind", ref _ic389[139]), "bubble")) {
double pop_399 = 0;
double rr_400 = 0;
pop_399 = H391(((u_386 - 0.88) / 0.12));
rr_400 = (ToNum(GetC(p_384, "r", ref _ic389[140])) * (1D + (pop_399 * 0.4)));
h_377.S("<g opacity=\"").N(H397((op_387 * (1D - pop_399)))).S("\"><circle cx=\"").N(H397(ToNum(Add(GetC(p_384, "x", ref _ic389[141]), ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_384, "age", ref _ic389[142])) / 300D))), GetC(p_384, "ph", ref _ic389[143])))) * 1.2))))))).S("\" cy=\"").N(H397(ToNum(GetC(p_384, "y", ref _ic389[144])))).S("\" r=\"").N(H397(rr_400)).S("\" fill=\"rgba(215,240,255,0.35)\" stroke=\"#ffffff\" stroke-width=\"0.45\"/><circle cx=\"").N(H397((ToNum(GetC(p_384, "x", ref _ic389[145])) - (rr_400 * 0.35)))).S("\" cy=\"").N(H397((ToNum(GetC(p_384, "y", ref _ic389[146])) - (rr_400 * 0.35)))).S("\" r=\"").N(H397((rr_400 * 0.22))).S("\" fill=\"#ffffff\"/></g>");
} else {
if (SEqS(GetC(p_384, "kind", ref _ic389[147]), "star")) {
h_377.S("<path d=\"").V(Call(star4_33, V.Undef, GetC(p_384, "x", ref _ic389[148]), GetC(p_384, "y", ref _ic389[149]), ((V)((ToNum(GetC(p_384, "r", ref _ic389[150])) * (0.6 + (0.6 * FdLibm.Sin((System.Math.PI * u_386))))))))).S("\" fill=\"").V(GetC(p_384, "col", ref _ic389[151])).S("\" opacity=\"").N(op_387).S("\"/>");
} else {
if (SEqS(GetC(p_384, "kind", ref _ic389[152]), "heart")) {
h_377.S("<path transform=\"").V(tr_388).S(" scale(").N(H397((ToNum(GetC(p_384, "r", ref _ic389[153])) * (0.8 + (u_386 * 0.5))))).S(")\" d=\"M0 2.6 C-4.6 -0.6 -3.4 -5.6 0 -3 C3.4 -5.6 4.6 -0.6 0 2.6Z\" fill=\"#ff5c9e\" stroke=\"#ffffff\" stroke-width=\"0.5\" opacity=\"").N(op_387).S("\"/>");
} else {
if (SEqS(GetC(p_384, "kind", ref _ic389[154]), "wave")) {
double w_401 = 0;
w_401 = (FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_384, "age", ref _ic389[155])) / 260D))), GetC(p_384, "ph", ref _ic389[156])))) * 1.2);
h_377.S("<path transform=\"").V(tr_388).S(" scale(").N(H397(ToNum(GetC(p_384, "r", ref _ic389[157])))).S(")\" d=\"M0 0 q").N(H397(((-1.6) + w_401))).S(" -2 0 -4 q").N(H397((1.6 + w_401))).S(" -2 0 -4\" stroke=\"").V(GetC(p_384, "col", ref _ic389[158])).S("\" stroke-width=\"1.1\" fill=\"none\" stroke-linecap=\"round\" opacity=\"").N(H397((op_387 * 0.9))).S("\"/>");
} else {
if (SEqS(GetC(p_384, "kind", ref _ic389[159]), "wisp")) {
double s_402 = 0;
double dr_403 = 0;
s_402 = (ToNum(GetC(p_384, "r", ref _ic389[160])) * (0.8 + (u_386 * 0.6)));
dr_403 = (LtN(GetC(p_384, "vx", ref _ic389[161]), 0D) ? (-1D) : 1D);
h_377.S("<path transform=\"").V(tr_388).S(" scale(").N(H397((dr_403 * s_402))).S(" ").N(H397(s_402)).S(")\" d=\"M-5 0 Q-2 -1.6 1 0 T5 -0.6 Q7 -1.6 6 -3 Q4.6 -3.6 4.6 -2.2\" stroke=\"").V(GetC(p_384, "col", ref _ic389[162])).S("\" stroke-width=\"").N(H397((0.9 / s_402))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"").N(H397((op_387 * 0.9))).S("\"/>");
} else {
if (SEqS(GetC(p_384, "kind", ref _ic389[163]), "leaf")) {
double sw_404 = 0;
sw_404 = FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_384, "age", ref _ic389[164])) / 260D))), GetC(p_384, "ph", ref _ic389[165]))));
h_377.S("<path transform=\"translate(").N(H397(ToNum(Add(GetC(p_384, "x", ref _ic389[166]), ((V)((sw_404 * 2.2))))))).S(" ").N(H397(ToNum(GetC(p_384, "y", ref _ic389[167])))).S(") rotate(").N(H397(((ToNum(GetC(p_384, "ph", ref _ic389[168])) * 57D) + (sw_404 * 55D)))).S(") scale(").N(H397(ToNum(GetC(p_384, "r", ref _ic389[169])))).S(")\" d=\"M0 -2.6 Q1.8 -0.8 0.3 2.3 L0 2.9 L-0.3 2.3 Q-1.8 -0.8 0 -2.6Z\" fill=\"").V(GetC(p_384, "col", ref _ic389[170])).S("\" stroke=\"#ffffff\" stroke-width=\"0.25\" opacity=\"").N(op_387).S("\"/>");
} else {
if (SEqS(GetC(p_384, "kind", ref _ic389[171]), "duck")) {
double sq_405 = 0;
double wd_406 = 0;
double dr_407 = 0;
double s_408 = 0;
sq_405 = ((!GetC(p_384, "land", ref _ic389[174]).IsNullish && ((ToNum(GetC(p_384, "age", ref _ic389[175])) - ToNum(GetC(p_384, "land", ref _ic389[176]))) < 140D)) ? (1D - H391(((ToNum(GetC(p_384, "age", ref _ic389[172])) - ToNum(GetC(p_384, "land", ref _ic389[173]))) / 140D))) : 0D);
wd_406 = (FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_384, "age", ref _ic389[177])) / 110D))), GetC(p_384, "ph", ref _ic389[178])))) * 14D);
dr_407 = (LtN(GetC(p_384, "vx", ref _ic389[179]), 0D) ? (-1D) : 1D);
s_408 = (ToNum(GetC(p_384, "r", ref _ic389[180])) * 1.5);
h_377.S("<g transform=\"").V(tr_388).S(" scale(").N(H397(((dr_407 * s_408) * (1D + (sq_405 * 0.18))))).S(" ").N(H397((s_408 * (1D - (sq_405 * 0.22))))).S(") rotate(").N(H397(wd_406)).S(")\" opacity=\"").N(op_387).S("\"><ellipse cx=\"0.2\" cy=\"-2\" rx=\"3.5\" ry=\"2.3\" fill=\"#e9a512\"/><ellipse cx=\"-0.2\" cy=\"-2.4\" rx=\"3.1\" ry=\"1.9\" fill=\"#ffd43b\"/><path d=\"M-3 -2.6 L-4.5 -4.2 L-2.4 -3.5Z\" fill=\"#ffd43b\"/><path d=\"M-1.6 -2.6 Q0 -1.2 1.4 -2.6\" stroke=\"#e9a512\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"1.95\" cy=\"-4.85\" r=\"1.85\" fill=\"#e9a512\"/><circle cx=\"1.8\" cy=\"-5\" r=\"1.75\" fill=\"#ffd43b\"/><ellipse cx=\"3.7\" cy=\"-4.6\" rx=\"1.05\" ry=\"0.5\" fill=\"#ff8a2a\"/><circle cx=\"2.4\" cy=\"-5.4\" r=\"0.36\" fill=\"#2a1a30\"/><ellipse cx=\"1.1\" cy=\"-5.8\" rx=\"0.6\" ry=\"0.35\" fill=\"#fff8d0\"/><ellipse cx=\"-1.2\" cy=\"-3.3\" rx=\"1\" ry=\"0.4\" fill=\"#fff8d0\" opacity=\"0.8\"/></g>");
} else {
if (SEqS(GetC(p_384, "kind", ref _ic389[181]), "haze")) {
h_377.S("<circle cx=\"").N(H397(ToNum(GetC(p_384, "x", ref _ic389[182])))).S("\" cy=\"").N(H397(ToNum(GetC(p_384, "y", ref _ic389[183])))).S("\" r=\"").N(H397((ToNum(GetC(p_384, "r", ref _ic389[184])) * (0.8 + (u_386 * 1.1))))).S("\" fill=\"url(#phz").V(GetC(I_375, "u", ref _ic389[185])).S(")\" opacity=\"").N(op_387).S("\"/>");
} else {
if (SEqS(GetC(p_384, "kind", ref _ic389[186]), "puff")) {
h_377.S("<circle cx=\"").N(H397(ToNum(GetC(p_384, "x", ref _ic389[187])))).S("\" cy=\"").N(H397(ToNum(GetC(p_384, "y", ref _ic389[188])))).S("\" r=\"").N(H397((ToNum(GetC(p_384, "r", ref _ic389[189])) * (0.7 + (u_386 * 0.8))))).S("\" fill=\"").V(GetC(p_384, "col", ref _ic389[190])).S("\" opacity=\"").N(H397((op_387 * 0.85))).S("\"/>");
} else {
if (SEqS(GetC(p_384, "kind", ref _ic389[191]), "seed")) {
h_377.S("<ellipse cx=\"").N(H397(ToNum(GetC(p_384, "x", ref _ic389[192])))).S("\" cy=\"").N(H397(ToNum(GetC(p_384, "y", ref _ic389[193])))).S("\" rx=\"").N(H397((ToNum(GetC(p_384, "r", ref _ic389[194])) * 0.7))).S("\" ry=\"").N(H397(ToNum(GetC(p_384, "r", ref _ic389[195])))).S("\" fill=\"").V(GetC(p_384, "col", ref _ic389[196])).S("\" opacity=\"").N(op_387).S("\"/>");
} else {
if (SEqS(GetC(p_384, "kind", ref _ic389[197]), "note")) {
h_377.S("<g transform=\"").V(tr_388).S(" rotate(").N(H397((FdLibm.Sin((ToNum(GetC(p_384, "age", ref _ic389[198])) / 200D)) * 12D))).S(")\" opacity=\"").N(op_387).S("\"><ellipse cx=\"0\" cy=\"0\" rx=\"1.5\" ry=\"1.1\" fill=\"").V(GetC(p_384, "col", ref _ic389[199])).S("\" transform=\"rotate(-20)\"/><path d=\"M1.3 -0.3 L1.3 -5 Q3 -4.2 3.3 -2.6\" stroke=\"").V(GetC(p_384, "col", ref _ic389[200])).S("\" stroke-width=\"0.8\" fill=\"none\" stroke-linecap=\"round\"/></g>");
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
return (true ? V.True : V.False);
return default;
}, 1, "", true)), ref _ic409[202]);
return ((V)(h_377.Str));
return default;
}, 2, "drawParts", false);
wPrep_53 = Fn((V _self411, int _argc412, V I_418, V _a415, V _a416, V _a417, V[] _rest413) => {
MC[] _mc440 = _mc;
IC[] _ic428 = _ic;
V fx_419 = default;
V par_420 = default;
V NS_421 = default;
V mkE_422 = default;
V df_423 = default;
V cp_424 = default;
V rc_425 = default;
V b_426 = default;
V g_427 = default;
if (_self411.IsNullish) _self411 = GlobalV;
fx_419 = GetC(I_418, "fxG", ref _ic428[203]);
par_420 = (fx_419 is var _t429 && !Truthy(_t429) ? _t429 : GetC(fx_419, "parentNode", ref _ic428[204]));
if (!(Truthy(par_420))) {
return V.Null;
}
NS_421 = ((V)("http://www.w3.org/2000/svg"));
mkE_422 = Fn((V _arrowThis437, int _argc430, V n_436, V _a433, V _a434, V _a435, V[] _rest431) => {
MC[] _mc439 = _mc;
IC[] _ic438 = _ic;
return InvokeC(GV("document", ref _ic438[205]), "createElementNS", ref _mc439[38], NS_421, n_436);
}, 1, "", true);
df_423 = Call(mkE_422, V.Undef, ((V)("defs")));
cp_424 = Call(mkE_422, V.Undef, ((V)("clipPath")));
rc_425 = Call(mkE_422, V.Undef, ((V)("rect")));
InvokeC(cp_424, "setAttribute", ref _mc440[39], ((V)("id")), ((V)(JsStrBuf.Begin().S("wcl").V(GetC(I_418, "u", ref _ic428[206])).End())));
InvokeC(cp_424, "setAttribute", ref _mc440[40], ((V)("clipPathUnits")), ((V)("userSpaceOnUse")));
InvokeC(rc_425, "setAttribute", ref _mc440[41], ((V)("x")), ((V)((-300D))));
InvokeC(rc_425, "setAttribute", ref _mc440[42], ((V)("y")), ((V)((-400D))));
InvokeC(rc_425, "setAttribute", ref _mc440[43], ((V)("width")), ((V)(700D)));
InvokeC(rc_425, "setAttribute", ref _mc440[44], ((V)("height")), ((V)(500D)));
InvokeC(cp_424, "appendChild", ref _mc440[45], rc_425);
InvokeC(df_423, "appendChild", ref _mc440[46], cp_424);
InvokeC(par_420, "insertBefore", ref _mc440[47], df_423, GetC(par_420, "firstChild", ref _ic428[207]));
b_426 = Call(mkE_422, V.Undef, ((V)("g")));
g_427 = Call(mkE_422, V.Undef, ((V)("g")));
InvokeC(new ArrBuilder().Spread(GetC(par_420, "childNodes", ref _ic428[209])).V, "forEach", ref _mc440[49], Fn((V _arrowThis448, int _argc441, V n_447, V _a444, V _a445, V _a446, V[] _rest442) => {
MC[] _mc450 = _mc;
IC[] _ic449 = _ic;
if (((SEq(n_447, fx_419) || SEq(n_447, df_423)) || SEqS(GetC(n_447, "nodeName", ref _ic449[208]), "defs"))) {
return default;
}
InvokeC(g_427, "appendChild", ref _mc450[48], n_447);
return default;
}, 1, "", true));
InvokeC(par_420, "insertBefore", ref _mc440[50], g_427, fx_419);
InvokeC(par_420, "insertBefore", ref _mc440[51], b_426, g_427);
return Lit(ref _sh[10], _ln[10], g_427, b_426, rc_425, (false ? V.True : V.False), V.Null, V.Null, V.Null);
return default;
}, 1, "wPrep", false);
dustBath_56 = Fn((V _self451, int _argc452, V I_458, V P_459, V now_460, V _a457, V[] _rest453) => {
MC[] _mc497 = _mc;
IC[] _ic493 = _ic;
double s_461 = 0;
double hz_462 = 0;
V u_463 = default;
double cx_464 = 0;
double rx_465 = 0;
double ry_466 = 0;
double rim_467 = 0;
double wh_468 = 0;
double brx_469 = 0;
double bry_470 = 0;
double by_471 = 0;
double al_472 = 0;
double T_473 = 0;
V arc_474 = default;
V lvl_475 = default;
V blob_476 = default;
double sy_477 = 0;
double srx_478 = 0;
double sry_479 = 0;
JsStrBuf sp_480 = null;
JsStrBuf gr_481 = null;
JsStrBuf hzB_482 = null;
JsStrBuf hzF_483 = null;
JsStrBuf st_484 = null;
V hy_485 = default;
V ha_486 = default;
V hb_487 = default;
V hy2_488 = default;
V ha2_489 = default;
V hb2_490 = default;
JsStrBuf heap_491 = null;
double dk_492 = 0;
if (_self451.IsNullish) _self451 = GlobalV;
s_461 = H393(ToNum((GetC(P_459, "dbb", ref _ic493[210]) is var _t494 && Truthy(_t494) ? _t494 : ((V)(0D)))), 0D, 1.3);
hz_462 = (H393(ToNum((GetC(P_459, "dbh", ref _ic493[211]) is var _t495 && Truthy(_t495) ? _t495 : ((V)(0D)))), 0D, 1D) * H393(s_461, 0D, 1D));
if ((s_461 < 0.02)) {
if (Truthy((GetC(I_458, "dbG", ref _ic493[212]) is var _t496 && !Truthy(_t496) ? _t496 : GetC(I_458, "dbOn", ref _ic493[213])))) {
SetC(GetC(I_458, "dbG", ref _ic493[214]), "innerHTML", ((V)("")), ref _ic493[215]);
SetC(I_458, "dbOn", (false ? V.True : V.False), ref _ic493[216]);
InvokeC(GetC(I_458, "root", ref _ic493[217]), "removeAttribute", ref _mc497[52], ((V)("clip-path")));
}
return ((V)(""));
}
if (!(Truthy(GetC(I_458, "dbG", ref _ic493[218])))) {
SetC(I_458, "dbG", InvokeC(GV("document", ref _ic493[219]), "createElementNS", ref _mc497[53], ((V)("http://www.w3.org/2000/svg")), ((V)("g"))), ref _ic493[220]);
InvokeC(GetC(GetC(I_458, "root", ref _ic493[223]), "parentNode", ref _ic493[224]), "insertBefore", ref _mc497[54], GetC(I_458, "dbG", ref _ic493[221]), GetC(I_458, "root", ref _ic493[222]));
}
u_463 = GetC(I_458, "u", ref _ic493[225]);
cx_464 = 50D;
rx_465 = (46D * s_461);
ry_466 = (11.5 * s_461);
rim_467 = (79D + (9D * (1D - Min(1D, s_461))));
wh_468 = (11D * s_461);
brx_469 = (rx_465 * 0.94);
bry_470 = (ry_466 * 0.94);
by_471 = (rim_467 + wh_468);
al_472 = H397(H393((s_461 * 3D), 0D, 1D));
T_473 = (ToNum((now_460 is var _t498 && Truthy(_t498) ? _t498 : ((V)(0D)))) / 1000D);
arc_474 = Fn((V _arrowThis509, int _argc499, V y_505, V a_506, V b_507, V up_508, V[] _rest500) => {
return ((V)(JsStrBuf.Begin().S("M").N(H397((cx_464 - ToNum(a_506)))).S(" ").N(H397(ToNum(y_505))).S("A").N(H397(ToNum(a_506))).S(" ").N(H397(ToNum(b_507))).S(" 0 0 ").N((Truthy(up_508) ? 1D : 0D)).S(" ").N(H397(ToNum(Add(((V)(cx_464)), a_506)))).S(" ").N(H397(ToNum(y_505))).End()));
}, 4, "", true);
lvl_475 = FnTup((V _arrowThis517, int _argc510, V f_516, V _a513, V _a514, V _a515, V[] _rest511) => {
return new Tup(((V)((rim_467 + (wh_468 * ToNum(f_516))))), ((V)((rx_465 + ((brx_469 - rx_465) * ToNum(f_516))))), ((V)((ry_466 + ((bry_470 - ry_466) * ToNum(f_516))))));
}, 1, "", true);
blob_476 = Fn((V _arrowThis528, int _argc518, V x_524, V y_525, V r_526, V o_527, V[] _rest519) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N(H397(ToNum(x_524))).S("\" cy=\"").N(H397(ToNum(y_525))).S("\" r=\"").N(H397(ToNum(r_526))).S("\" fill=\"url(#dbh").V(u_463).S(")\" opacity=\"").N(H397(ToNum(o_527))).S("\"/>").End()));
}, 4, "", true);
sy_477 = (rim_467 + (3D * s_461));
srx_478 = (rx_465 - (2.6 * s_461));
sry_479 = (ry_466 - (0.6 * s_461));
sp_480 = JsStrBuf.Local("");
{
double i_529 = 0;
i_529 = 0D;
while (true) {
if (!((i_529 < 26D))) break;
double a_531 = 0;
double rr_532 = 0;
a_531 = (i_529 * 2.4);
rr_532 = (((0.15 + (((i_529 * 7D) % 10D) / 11.5)) * srx_478) * 0.92);
sp_480.S("<circle cx=\"").N(H397((cx_464 + (FdLibm.Cos(a_531) * rr_532)))).S("\" cy=\"").N(H397((sy_477 + ((((FdLibm.Sin(a_531) * rr_532) * sry_479) / srx_478) * 0.85)))).S("\" r=\"").N(H397(((0.3 + ((i_529 % 3D) * 0.12)) * s_461))).S("\" fill=\"").S((NumTruthy((i_529 % 2D)) ? "#bdb2a2" : "#fbf8f3")).S("\" opacity=\"0.6\"/>");
i_529++;
}
}
gr_481 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-24D))), ((V)((-2.5))), ((V)(9D)), ((V)(0.9))), Arr(((V)((-6D))), ((V)(1.2)), ((V)(12D)), ((V)(1.1))), Arr(((V)(17D)), ((V)((-1.4))), ((V)(10D)), ((V)(0.8))), Arr(((V)(29D)), ((V)(2.6)), ((V)(7D)), ((V)(0.7))), Arr(((V)((-31D))), ((V)(3.2)), ((V)(6D)), ((V)(0.6)))), "forEach", ref _mc497[55], Fn((V _arrowThis548, int _argc533, V _a535, V _a536, V _a537, V _a538, V[] _rest534) => {
double x_549 = 0;
double y_550 = 0;
double ww_551 = 0;
V dx_541 = default;
V dy_543 = default;
V w_545 = default;
V b_547 = default;
{ V _t539 = ListOf(_a535);
{ V _t540 = GetIdx(_t539, 0D);
dx_541 = _t540; }
{ V _t542 = GetIdx(_t539, 1D);
dy_543 = _t542; }
{ V _t544 = GetIdx(_t539, 2D);
w_545 = _t544; }
{ V _t546 = GetIdx(_t539, 3D);
b_547 = _t546; }
}
x_549 = (cx_464 + (ToNum(dx_541) * s_461));
y_550 = (sy_477 + (ToNum(dy_543) * s_461));
ww_551 = (ToNum(w_545) * s_461);
gr_481.S("<path d=\"M").N(H397((x_549 - ww_551))).S(" ").N(H397(y_550)).S("Q").N(H397(x_549)).S(" ").N(H397((y_550 + ((ToNum(b_547) * 1.6) * s_461)))).S(" ").N(H397((x_549 + ww_551))).S(" ").N(H397(y_550)).S("\" stroke=\"#c3b8a8\" stroke-width=\"").N(H397((0.7 * s_461))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.55\"/><path d=\"M").N(H397((x_549 - (ww_551 * 0.9)))).S(" ").N(H397((y_550 - (0.6 * s_461)))).S("Q").N(H397(x_549)).S(" ").N(H397(((y_550 + ((ToNum(b_547) * 1.6) * s_461)) - (0.6 * s_461)))).S(" ").N(H397((x_549 + (ww_551 * 0.9)))).S(" ").N(H397((y_550 - (0.6 * s_461)))).S("\" stroke=\"#fdfbf8\" stroke-width=\"").N(H397((0.5 * s_461))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
return default;
}, 1, "", true));
hzB_482 = JsStrBuf.Local("");
hzF_483 = JsStrBuf.Local("");
if ((hz_462 > 0.01)) {
{
double i_552 = 0;
i_552 = 0D;
while (true) {
if (!((i_552 < 6D))) break;
double x_554 = 0;
double y_555 = 0;
double r_556 = 0;
x_554 = ((cx_464 + (((-34D) + (i_552 * 13.6)) * s_461)) + (FdLibm.Sin(((T_473 * 0.8) + (i_552 * 1.7))) * 3.5));
y_555 = (((rim_467 - 7D) - ((i_552 % 2D) * 6D)) + (FdLibm.Sin(((T_473 * 1.1) + (i_552 * 2.3))) * 2.2));
r_556 = ((12D + (((i_552 * 5D) % 3D) * 3.5)) * (0.9 + (0.1 * FdLibm.Sin(((T_473 * 1.6) + i_552)))));
hzB_482.V(Call(blob_476, V.Undef, ((V)(x_554)), ((V)(y_555)), ((V)(r_556)), ((V)((hz_462 * 0.85)))));
if (((i_552 % 2D) == 0D)) {
hzF_483.V(Call(blob_476, V.Undef, ((V)((x_554 + 3D))), ((V)((y_555 + 6D))), ((V)((r_556 * 0.85))), ((V)((hz_462 * 0.18)))));
}
i_552++;
}
}
}
if ((hz_462 > 0.01)) {
{
double i_557 = 0;
i_557 = 0D;
while (true) {
if (!((i_557 < 4D))) break;
hzF_483.V(Call(blob_476, V.Undef, ((V)(((cx_464 + (((-30D) + (i_557 * 20D)) * s_461)) + (FdLibm.Sin(((T_473 * 1.3) + (i_557 * 2.1))) * 3D)))), ((V)(((rim_467 + 2D) + (FdLibm.Sin(((T_473 * 1.7) + i_557)) * 1.5)))), ((V)((8D + ((i_557 % 2D) * 3D)))), ((V)((hz_462 * 0.2)))));
i_557++;
}
}
}
SetC(GetC(I_458, "dbG", ref _ic493[226]), "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"dbw").V(u_463).S("\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#a5763e\"/><stop offset=\"0.16\" stop-color=\"#d6a967\"/><stop offset=\"0.4\" stop-color=\"#f0cf98\"/><stop offset=\"0.62\" stop-color=\"#e5bc7e\"/><stop offset=\"0.86\" stop-color=\"#c49352\"/><stop offset=\"1\" stop-color=\"#9a6c37\"/></linearGradient>").S("<linearGradient id=\"dbi").V(u_463).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e4bd84\"/><stop offset=\"1\" stop-color=\"#b08048\"/></linearGradient>").S("<radialGradient id=\"dbs").V(u_463).S("\" cx=\"42%\" cy=\"35%\" r=\"72%\"><stop offset=\"0\" stop-color=\"#f6f3ee\"/><stop offset=\"0.7\" stop-color=\"#e3dbcf\"/><stop offset=\"1\" stop-color=\"#cdc2b2\"/></radialGradient>").S("<radialGradient id=\"dbh").V(u_463).S("\"><stop offset=\"0\" stop-color=\"#c9c8c6\" stop-opacity=\"0.9\"/><stop offset=\"0.55\" stop-color=\"#d2d1cf\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#d8d7d5\" stop-opacity=\"0\"/></radialGradient>").S("<clipPath id=\"dbk").V(u_463).S("\" clipPathUnits=\"userSpaceOnUse\"><path d=\"M-200 -300L300 -300L300 300L").N(H397((cx_464 + brx_469))).S(" 300L").N(H397((cx_464 + brx_469))).S(" ").N(H397(by_471)).S("A").N(H397(brx_469)).S(" ").N(H397(bry_470)).S(" 0 0 1 ").N(H397((cx_464 - brx_469))).S(" ").N(H397(by_471)).S("L").N(H397((cx_464 - brx_469))).S(" 300L-200 300Z\"/></clipPath>").S("<clipPath id=\"dbc").V(u_463).S("\"><ellipse cx=\"").N(cx_464).S("\" cy=\"").N(H397(rim_467)).S("\" rx=\"").N(H397((rx_465 - 0.4))).S("\" ry=\"").N(H397((ry_466 - 0.3))).S("\"/></clipPath></defs>").S("<g opacity=\"").N(al_472).S("\"><ellipse cx=\"").N(cx_464).S("\" cy=\"").N(H397((by_471 + 0.8))).S("\" rx=\"").N(H397((brx_469 * 1.04))).S("\" ry=\"").N(H397((bry_470 * 0.95))).S("\" fill=\"#6d4f9a\" opacity=\"0.17\"/>").S("<ellipse cx=\"").N(cx_464).S("\" cy=\"").N(H397(rim_467)).S("\" rx=\"").N(H397(rx_465)).S("\" ry=\"").N(H397(ry_466)).S("\" fill=\"url(#dbi").V(u_463).S(")\"/>").S("<g clip-path=\"url(#dbc").V(u_463).S(")\"><ellipse cx=\"").N(cx_464).S("\" cy=\"").N(H397((sy_477 + (0.5 * s_461)))).S("\" rx=\"").N(H397((srx_478 + 0.8))).S("\" ry=\"").N(H397((sry_479 + 0.6))).S("\" fill=\"#8d6232\" opacity=\"0.35\"/>").S("<ellipse cx=\"").N(cx_464).S("\" cy=\"").N(H397(sy_477)).S("\" rx=\"").N(H397(srx_478)).S("\" ry=\"").N(H397(sry_479)).S("\" fill=\"url(#dbs").V(u_463).S(")\"/>").S(gr_481.Str).S(sp_480.Str).S("</g>").S("<path d=\"").V(Call(arc_474, V.Undef, ((V)(rim_467)), ((V)(rx_465)), ((V)(ry_466)), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#f6dfb4\" stroke-width=\"").N(H397((1.9 * s_461))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"").V(Call(arc_474, V.Undef, ((V)((rim_467 + (0.35 * s_461)))), ((V)((rx_465 - (1.1 * s_461)))), ((V)((ry_466 - (0.7 * s_461)))), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#a87a42\" stroke-width=\"").N(H397((0.45 * s_461))).S("\" opacity=\"0.55\"/>").S(hzB_482.Str).S("</g>").End())), ref _ic493[227]);
if (!(Truthy(GetC(I_458, "dbOn", ref _ic493[228])))) {
InvokeC(GetC(I_458, "root", ref _ic493[229]), "setAttribute", ref _mc497[56], ((V)("clip-path")), ((V)(JsStrBuf.Begin().S("url(#dbk").V(u_463).S(")").End())));
}
SetC(I_458, "dbOn", (true ? V.True : V.False), ref _ic493[230]);
st_484 = JsStrBuf.Local("");
{
double a_559 = 0;
a_559 = (-72D);
while (true) {
if (!((a_559 <= 72D))) break;
double q_561 = 0;
double x0_562 = 0;
double y0_563 = 0;
double x1_564 = 0;
double y1_565 = 0;
q_561 = (a_559 * D2R_11);
x0_562 = (cx_464 + (rx_465 * FdLibm.Sin(q_561)));
y0_563 = (rim_467 + (ry_466 * FdLibm.Cos(q_561)));
x1_564 = (cx_464 + (brx_469 * FdLibm.Sin(q_561)));
y1_565 = (by_471 + (bry_470 * FdLibm.Cos(q_561)));
st_484.S("<path d=\"M").N(H397(x0_562)).S(" ").N(H397((y0_563 + 1D))).S("L").N(H397(x1_564)).S(" ").N(H397(y1_565)).S("\" stroke=\"#9c6d38\" stroke-width=\"").N(H397((0.35 * s_461))).S("\" opacity=\"0.38\"/>");
a_559 = (a_559 + 12D);
}
}
{ Tup _t566 = CallT(lvl_475, V.Undef, ((V)(0.66))).Listed();
hy_485 = _t566.Get(0);
ha_486 = _t566.Get(1);
hb_487 = _t566.Get(2);
}
{ Tup _t567 = CallT(lvl_475, V.Undef, ((V)((0.66 + (1.5 / Max(1D, wh_468)))))).Listed();
hy2_488 = _t567.Get(0);
ha2_489 = _t567.Get(1);
hb2_490 = _t567.Get(2);
}
heap_491 = JsStrBuf.Local("");
dk_492 = (H393(ToNum((GetC(P_459, "dbs", ref _ic493[231]) is var _t568 && Truthy(_t568) ? _t568 : ((V)(0D)))), 0D, 1D) * Min(1D, s_461));
if ((dk_492 > 0.01)) {
double N_569 = 0;
double x0_570 = 0;
double x1_571 = 0;
V rf_572 = default;
double mv_573 = 0;
JsStrBuf top_574 = null;
V pts_575 = default;
JsStrBuf gn_576 = null;
N_569 = 22D;
x0_570 = (cx_464 - (41D * s_461));
x1_571 = (cx_464 + (41D * s_461));
rf_572 = Fn((V _arrowThis584, int _argc577, V x_583, V _a580, V _a581, V _a582, V[] _rest578) => {
return ((V)((rim_467 + (ry_466 * System.Math.Sqrt(Max(0D, (1D - (((ToNum(x_583) - cx_464) / rx_465) * ((ToNum(x_583) - cx_464) / rx_465)))))))));
}, 1, "", true);
mv_573 = hz_462;
top_574 = new JsStrBuf("");
pts_575 = Arr();
{
double i_585 = 0;
i_585 = 0D;
while (true) {
if (!((i_585 <= N_569))) break;
double q_587 = 0;
double x_588 = 0;
double e_589 = 0;
double lump_590 = 0;
q_587 = (i_585 / N_569);
x_588 = (x0_570 + ((x1_571 - x0_570) * q_587));
e_589 = Pow(FdLibm.Sin((System.Math.PI * q_587)), 0.55);
lump_590 = ((1D + (0.22 * FdLibm.Sin((((q_587 * 19D) + 1.3) + ((T_473 * 5D) * mv_573))))) + (0.12 * FdLibm.Sin(((q_587 * 41D) + ((T_473 * 8D) * mv_573)))));
PushC(pts_575, ref _mc497[57], Arr(((V)(x_588)), ((V)((ToNum(Call(rf_572, V.Undef, ((V)(x_588)))) - ((((dk_492 * 5.5) * s_461) * e_589) * lump_590))))));
i_585++;
}
}
InvokeC(pts_575, "forEach", ref _mc497[58], Fn((V _arrowThis599, int _argc591, V p_597, V i_598, V _a595, V _a596, V[] _rest592) => {
top_574.S((Truthy(i_598) ? "L" : "M")).N(H397(ToNum(GetI(p_597, 0)))).S(" ").N(H397(ToNum(GetI(p_597, 1))));
return default;
}, 2, "", true));
gn_576 = JsStrBuf.Local("");
{
double i_600 = 0;
i_600 = 2D;
while (true) {
if (!((i_600 < (N_569 - 1D)))) break;
V p_602 = default;
p_602 = GetIdx(pts_575, i_600);
gn_576.S("<circle cx=\"").N(H397(ToNum(Add(GetI(p_602, 0), ((V)((FdLibm.Sin((i_600 * 3.7)) * 1.2))))))).S("\" cy=\"").N(H397(ToNum(Add(Add(GetI(p_602, 1), ((V)(1.4))), ((V)(((i_600 % 3D) * 0.7))))))).S("\" r=\"").N(H397((0.32 * s_461))).S("\" fill=\"").S((NumTruthy((i_600 % 4D)) ? "#b9b0a3" : "#fbf9f5")).S("\" opacity=\"0.7\"/>");
i_600 = (i_600 + 2D);
}
}
heap_491.Set(JsStrBuf.Begin().S("<g opacity=\"").N(H397((al_472 * Min(1D, (dk_492 * 2.5))))).S("\"><path d=\"").S(top_574.Str).S("L").N(H397(x1_571)).S(" ").N(H397((by_471 + 4D))).S("L").N(H397(x0_570)).S(" ").N(H397((by_471 + 4D))).S("Z\" fill=\"url(#dbs").V(u_463).S(")\"/>").S("<path d=\"").S(top_574.Str).S("\" fill=\"none\" stroke=\"#a99f91\" stroke-width=\"").N(H397((1.2 * s_461))).S("\" stroke-linejoin=\"round\" opacity=\"0.35\" transform=\"translate(0 -0.5)\"/>").S("<path d=\"").S(top_574.Str).S("\" fill=\"none\" stroke=\"#fcfaf6\" stroke-width=\"").N(H397((0.6 * s_461))).S("\" stroke-linejoin=\"round\" opacity=\"0.9\" transform=\"translate(0 0.45)\"/>").S(gn_576.Str).S("</g>").End());
}
return ((V)(JsStrBuf.Begin().S(heap_491.Str).S("<g opacity=\"").N(al_472).S("\"><path d=\"").V(Call(arc_474, V.Undef, ((V)(rim_467)), ((V)(rx_465)), ((V)(ry_466)), ((V)(0D)))).S("L").N(H397((cx_464 + brx_469))).S(" ").N(H397(by_471)).S("A").N(H397(brx_469)).S(" ").N(H397(bry_470)).S(" 0 0 1 ").N(H397((cx_464 - brx_469))).S(" ").N(H397(by_471)).S("Z\" fill=\"url(#dbw").V(u_463).S(")\"/>").S(st_484.Str).S("<path d=\"").V(Call(arc_474, V.Undef, hy_485, ha_486, hb_487, ((V)(0D)))).S("L").N(H397(ToNum(Add(((V)(cx_464)), ha2_489)))).S(" ").N(H397(ToNum(hy2_488))).S("A").N(H397(ToNum(ha2_489))).S(" ").N(H397(ToNum(hb2_490))).S(" 0 0 1 ").N(H397((cx_464 - ToNum(ha2_489)))).S(" ").N(H397(ToNum(hy2_488))).S("Z\" fill=\"#9b6c3a\" opacity=\"0.8\"/>").S("<path d=\"").V(Call(arc_474, V.Undef, hy_485, ha_486, hb_487, ((V)(0D)))).S("\" fill=\"none\" stroke=\"#e8c58e\" stroke-width=\"").N(H397((0.4 * s_461))).S("\" opacity=\"0.8\"/>").S("<path d=\"").V(Call(arc_474, V.Undef, ((V)((rim_467 + (0.9 * s_461)))), ((V)((rx_465 - 0.1))), ((V)(ry_466)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#a97b43\" stroke-width=\"").N(H397((0.6 * s_461))).S("\" opacity=\"0.6\"/>").S("<path d=\"").V(Call(arc_474, V.Undef, ((V)(rim_467)), ((V)(rx_465)), ((V)(ry_466)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#f8e4bf\" stroke-width=\"").N(H397((1.9 * s_461))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").N(H397((cx_464 - (rx_465 * 0.5)))).S(" ").N(H397(((rim_467 + (ry_466 * 0.86)) - 0.25))).S("Q").N(H397((cx_464 - (rx_465 * 0.2)))).S(" ").N(H397(((rim_467 + ry_466) + 0.05))).S(" ").N(H397((cx_464 + (rx_465 * 0.05)))).S(" ").N(H397(((rim_467 + (ry_466 * 0.99)) - 0.25))).S("\" stroke=\"#ffffff\" stroke-width=\"").N(H397((0.6 * s_461))).S("\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.65\"/>").S("<path d=\"M").N(H397((cx_464 - (brx_469 * 0.62)))).S(" ").N(H397((by_471 + (bry_470 * 0.6)))).S("Q").N(H397((cx_464 - (brx_469 * 0.3)))).S(" ").N(H397((by_471 + (bry_470 * 0.86)))).S(" ").N(H397((cx_464 - (brx_469 * 0.05)))).S(" ").N(H397((by_471 + (bry_470 * 0.86)))).S("\" stroke=\"#fff3da\" stroke-width=\"").N(H397((0.9 * s_461))).S("\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.35\"/>").S(hzF_483.Str).S("</g>").End()));
return default;
}, 3, "dustBath", false);
water_57 = Fn((V _self603, int _argc604, V I_610, V P_611, V now_612, V _a609, V[] _rest605) => {
MC[] _mc658 = _mc;
IC[] _ic636 = _ic;
double wd_613 = 0;
V on_614 = default;
V sh_615 = default;
V stm_616 = default;
V wet_617 = default;
V fh_618 = default;
V spg_619 = default;
V C_620 = default;
V W_621 = default;
V ok_622 = default;
double T_623 = 0;
V M_624 = default;
V m0_625 = default;
V sl_626 = default;
V sr_627 = default;
double hw0_628 = 0;
V cx0_629 = default;
JsStrBuf back_630 = null;
JsStrBuf h_631 = null;
double Y_632 = 0;
V cx_633 = default;
V hw_634 = default;
Tup HD_635 = default;
if (_self603.IsNullish) _self603 = GlobalV;
wd_613 = H393(ToNum((GetC(P_611, "wd", ref _ic636[232]) is var _t637 && Truthy(_t637) ? _t637 : ((V)(0D)))), 0D, 1.2);
on_614 = ((wd_613 > 0.02) ? V.True : V.False);
sh_615 = (GetC(P_611, "shw", ref _ic636[233]) is var _t638 && Truthy(_t638) ? _t638 : ((V)(0D)));
stm_616 = (GetC(P_611, "stm", ref _ic636[234]) is var _t639 && Truthy(_t639) ? _t639 : ((V)(0D)));
wet_617 = (GetC(P_611, "wet", ref _ic636[235]) is var _t640 && Truthy(_t640) ? _t640 : ((V)(0D)));
fh_618 = (GetC(P_611, "fh", ref _ic636[236]) is var _t641 && Truthy(_t641) ? _t641 : ((V)(0D)));
spg_619 = (GetC(P_611, "spg", ref _ic636[237]) is var _t642 && Truthy(_t642) ? _t642 : ((V)(0D)));
if (((((((!(Truthy(on_614)) && LtN(sh_615, 0.02)) && LtN(stm_616, 0.02)) && LtN(wet_617, 0.02)) && LtN(fh_618, 0.02)) && LtN(spg_619, 0.02)) && !(Truthy((GetC(I_610, "wc", ref _ic636[238]) is var _t643 && !Truthy(_t643) ? _t643 : GetC(GetC(I_610, "wc", ref _ic636[239]), "on", ref _ic636[240])))))) {
return ((V)(""));
}
if (Truthy((on_614 is var _t644 && !Truthy(_t644) ? _t644 : (!(Truthy(GetC(I_610, "wc", ref _ic636[241]))) ? V.True : V.False)))) {
SetC(I_610, "wc", Call(wPrep_53, V.Undef, I_610), ref _ic636[242]);
}
C_620 = GetC(I_610, "wc", ref _ic636[243]);
W_621 = (GetC(I_610, "W", ref _ic636[244]) is var _t645 && Truthy(_t645) ? _t645 : NewObj(0).V);
ok_622 = Fn((V _arrowThis653, int _argc646, V p_652, V _a649, V _a650, V _a651, V[] _rest647) => {
return ((p_652 is var _t654 && !Truthy(_t654) ? _t654 : (IsFiniteV(GetI(p_652, 0)) ? V.True : V.False)) is var _t655 && !Truthy(_t655) ? _t655 : (IsFiniteV(GetI(p_652, 1)) ? V.True : V.False));
}, 1, "", true);
T_623 = (ToNum(now_612) / 1000D);
M_624 = (Truthy(Call(ok_622, V.Undef, GetC(W_621, "mouth", ref _ic636[248]))) ? GetC(W_621, "mouth", ref _ic636[245]) : (Truthy(Call(ok_622, V.Undef, GetC(W_621, "nose", ref _ic636[247]))) ? GetC(W_621, "nose", ref _ic636[246]) : V.Null));
m0_625 = Add((Truthy(M_624) ? GetI(M_624, 1) : ((V)(58D))), GetC(P_611, "lift", ref _ic636[249]));
sl_626 = GetC(W_621, "sideL", ref _ic636[250]);
sr_627 = GetC(W_621, "sideR", ref _ic636[251]);
hw0_628 = (Truthy((Call(ok_622, V.Undef, sl_626) is var _t656 && !Truthy(_t656) ? _t656 : Call(ok_622, V.Undef, sr_627))) ? ((System.Math.Abs((ToNum(GetI(sr_627, 0)) - ToNum(GetI(sl_626, 0)))) * 0.56) + 4D) : 22D);
cx0_629 = (Truthy(Call(ok_622, V.Undef, GetC(W_621, "body", ref _ic636[254]))) ? GetI(GetC(W_621, "body", ref _ic636[252]), 0) : Add(((V)(50D)), GetC(P_611, "x", ref _ic636[253])));
back_630 = JsStrBuf.Local("");
h_631 = new JsStrBuf("");
Y_632 = 0D;
cx_633 = cx0_629;
hw_634 = ((V)(H393(hw0_628, 14D, 38D)));
if (Truthy(C_620)) {
SetC(C_620, "m0", (GetC(C_620, "m0", ref _ic636[257]).IsNullish ? m0_625 : Add(GetC(C_620, "m0", ref _ic636[255]), ((V)(((ToNum(m0_625) - ToNum(GetC(C_620, "m0", ref _ic636[256]))) * 0.05))))), ref _ic636[258]);
SetC(C_620, "cx", (GetC(C_620, "cx", ref _ic636[261]).IsNullish ? cx0_629 : Add(GetC(C_620, "cx", ref _ic636[259]), ((V)(((ToNum(cx0_629) - ToNum(GetC(C_620, "cx", ref _ic636[260]))) * 0.2))))), ref _ic636[262]);
SetC(C_620, "hw", (GetC(C_620, "hw", ref _ic636[265]).IsNullish ? hw_634 : Add(GetC(C_620, "hw", ref _ic636[263]), ((V)(((ToNum(hw_634) - ToNum(GetC(C_620, "hw", ref _ic636[264]))) * 0.1))))), ref _ic636[266]);
cx_633 = GetC(C_620, "cx", ref _ic636[267]);
hw_634 = GetC(C_620, "hw", ref _ic636[268]);
}
if (Truthy((C_620 is var _t657 && !Truthy(_t657) ? _t657 : (!SEq(on_614, GetC(C_620, "on", ref _ic636[269])) ? V.True : V.False)))) {
SetC(C_620, "on", on_614, ref _ic636[270]);
if (Truthy(on_614)) {
InvokeC(GetC(C_620, "g", ref _ic636[272]), "setAttribute", ref _mc658[59], ((V)("clip-path")), ((V)(JsStrBuf.Begin().S("url(#wcl").V(GetC(I_610, "u", ref _ic636[271])).S(")").End())));
} else {
InvokeC(GetC(C_620, "g", ref _ic636[273]), "removeAttribute", ref _mc658[60], ((V)("clip-path")));
SetC(GetC(C_620, "b", ref _ic636[274]), "innerHTML", ((V)("")), ref _ic636[275]);
}
}
if (Truthy((on_614 is var _t659 && !Truthy(_t659) ? _t659 : C_620))) {
double G0_660 = 0;
V top_661 = default;
V rx_662 = default;
double ry_663 = 0;
V half_664 = default;
double fm_665 = 0;
double dk_666 = 0;
G0_660 = 96D;
top_661 = Add(Add(GetC(C_620, "m0", ref _ic636[276]), (GetC(P_611, "sk", ref _ic636[277]) is var _t667 && Truthy(_t667) ? _t667 : ((V)(0D)))), ((V)(5D)));
Y_632 = (G0_660 - (Min(wd_613, 1D) * (G0_660 - ToNum(top_661))));
InvokeC(GetC(C_620, "rc", ref _ic636[278]), "setAttribute", ref _mc658[61], ((V)("height")), ((V)(H397(((400D + Y_632) + 1.2)))));
rx_662 = Add(hw_634, ((V)(6D)));
ry_663 = Max(2.6, (ToNum(rx_662) * 0.19));
half_664 = Fn((V _arrowThis678, int _argc668, V y_674, V rxx_675, V ryy_676, V up_677, V[] _rest669) => {
return ((V)(JsStrBuf.Begin().S("M").N(H397((ToNum(cx_633) - ToNum(rxx_675)))).S(" ").N(H397(ToNum(y_674))).S("A").N(H397(ToNum(rxx_675))).S(" ").N(H397(ToNum(ryy_676))).S(" 0 0 ").N((Truthy(up_677) ? 1D : 0D)).S(" ").N(H397(ToNum(Add(cx_633, rxx_675)))).S(" ").N(H397(ToNum(y_674))).End()));
}, 4, "", true);
back_630.S("<path d=\"").V(Call(half_664, V.Undef, ((V)(Y_632)), rx_662, ((V)(ry_663)), ((V)(1D)))).S("Z\" fill=\"#8fd0ee\" opacity=\"0.55\"/><path d=\"").V(Call(half_664, V.Undef, ((V)(Y_632)), rx_662, ((V)(ry_663)), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.7\"/>");
h_631.S("<path d=\"").V(Call(half_664, V.Undef, ((V)(Y_632)), rx_662, ((V)(ry_663)), ((V)(0D)))).S("Z\" fill=\"#7cc6ea\" opacity=\"0.62\"/><path d=\"").V(Call(half_664, V.Undef, ((V)((Y_632 + 0.2))), ((V)((ToNum(rx_662) - 0.6))), ((V)((ry_663 * 0.86))), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.9\" stroke-linecap=\"round\" opacity=\"0.85\"/>");
h_631.S("<path d=\"M").N(H397(((ToNum(cx_633) - ToNum(hw_634)) + 1.5))).S(" ").N(H397((Y_632 + 0.3))).S("Q").N(H397(ToNum(cx_633))).S(" ").N(H397((Y_632 + 2.2))).S(" ").N(H397((ToNum(Add(cx_633, hw_634)) - 1.5))).S(" ").N(H397((Y_632 + 0.3))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.1\" stroke-linecap=\"round\" opacity=\"0.9\"/>");
{
double i_679 = 0;
i_679 = 0D;
while (true) {
if (!((i_679 < 2D))) break;
double u_681 = 0;
double k_682 = 0;
double op_683 = 0;
u_681 = (((T_623 / 1.8) + (i_679 / 2D)) % 1D);
k_682 = (1D + (u_681 * 0.55));
op_683 = H397(((1D - u_681) * 0.6));
back_630.S("<path d=\"").V(Call(half_664, V.Undef, ((V)(Y_632)), ((V)((ToNum(rx_662) * k_682))), ((V)((ry_663 * k_682))), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.55\" opacity=\"").N(op_683).S("\"/>");
h_631.S("<path d=\"").V(Call(half_664, V.Undef, ((V)(Y_632)), ((V)((ToNum(rx_662) * k_682))), ((V)((ry_663 * k_682))), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.55\" opacity=\"").N(op_683).S("\"/>");
i_679++;
}
}
fm_665 = H393(ToNum((GetC(P_611, "fm", ref _ic636[279]) is var _t684 && Truthy(_t684) ? _t684 : ((V)(0D)))), 0D, 1.4);
if ((fm_665 > 0.02)) {
double N_685 = 0;
N_685 = 24D;
{
double i_686 = 0;
i_686 = 0D;
while (true) {
if (!((i_686 < N_685))) break;
double a_688 = 0;
V rr_689 = default;
V x_690 = default;
double y_691 = 0;
double r_692 = 0;
V s_693 = default;
a_688 = (((i_686 / N_685) * TAU_12) + (FdLibm.Sin(((T_623 * 0.6) + i_686)) * 0.05));
rr_689 = Add(Add(hw_634, ((V)(0.5))), ((V)((((i_686 * 7D) % 5D) * 1.1))));
x_690 = Add(cx_633, ((V)((FdLibm.Cos(a_688) * ToNum(rr_689)))));
y_691 = (Y_632 + ((FdLibm.Sin(a_688) * ry_663) * 0.95));
r_692 = (((2.1 + (((i_686 * 5D) % 4D) * 0.6)) * fm_665) * (0.9 + (0.1 * FdLibm.Sin(((T_623 * 2.2) + (i_686 * 1.7))))));
s_693 = Call(bub_55, V.Undef, x_690, ((V)((y_691 - (r_692 * 0.4)))), ((V)(r_692)), ((V)(Min(1D, fm_665))));
if ((FdLibm.Sin(a_688) < 0D)) {
back_630.V(s_693);
} else {
h_631.V(s_693);
}
i_686++;
}
}
InvokeC(Arr(Arr(((V)((-1.06))), ((V)(0.4)), ((V)(3.6))), Arr(((V)((-0.9))), ((V)(0.8)), ((V)(2.6))), Arr(((V)(1.1)), ((V)(0.3)), ((V)(3.2))), Arr(((V)(0.85)), ((V)(0.85)), ((V)(2.8))), Arr(((V)((-0.45))), ((V)(1.05)), ((V)(2.4))), Arr(((V)(0.2)), ((V)(1.15)), ((V)(2.2))), Arr(((V)(1.28)), ((V)((-0.3))), ((V)(2.4))), Arr(((V)((-1.25))), ((V)((-0.25))), ((V)(2.6)))), "forEach", ref _mc658[62], Fn((V _arrowThis708, int _argc694, V _a696, V i_700, V _a698, V _a699, V[] _rest695) => {
V fx_703 = default;
V fy_705 = default;
V r_707 = default;
{ V _t701 = ListOf(_a696);
{ V _t702 = GetIdx(_t701, 0D);
fx_703 = _t702; }
{ V _t704 = GetIdx(_t701, 1D);
fy_705 = _t704; }
{ V _t706 = GetIdx(_t701, 2D);
r_707 = _t706; }
}
h_631.V(Call(bub_55, V.Undef, Add(cx_633, ((V)((ToNum(fx_703) * ToNum(rx_662))))), ((V)(((Y_632 + (ToNum(fy_705) * ry_663)) - 1D))), ((V)(((ToNum(r_707) * fm_665) * (0.92 + (0.08 * FdLibm.Sin(ToNum(Add(((V)((T_623 * 1.9))), i_700)))))))), ((V)(Min(1D, fm_665)))));
return default;
}, 2, "", true));
}
dk_666 = H393(ToNum((GetC(P_611, "dk", ref _ic636[280]) is var _t709 && Truthy(_t709) ? _t709 : ((V)(0D)))), 0D, 1D);
if ((dk_666 > 0.02)) {
V dx_710 = default;
double dy_711 = 0;
double s_712 = 0;
dx_710 = Add(cx_633, ((V)((ToNum(rx_662) * ToNum(Add(((V)(0.62)), (GetC(P_611, "dkx", ref _ic636[281]) is var _t713 && Truthy(_t713) ? _t713 : ((V)(0D)))))))));
dy_711 = (((Y_632 + (ry_663 * 0.75)) + (FdLibm.Sin((T_623 * 2.4)) * 0.6)) + ((1D - dk_666) * 5D));
s_712 = (1.8 * dk_666);
h_631.S("<g transform=\"translate(").N(H397(ToNum(dx_710))).S(" ").N(H397(dy_711)).S(") rotate(").N(H397((FdLibm.Sin((T_623 * 1.7)) * 6D))).S(") scale(").N(H397((-s_712))).S(" ").N(H397(s_712)).S(")\" opacity=\"").N(H397(dk_666)).S("\">").V(DUCK_54).S("</g>");
}
if (GtN((GetC(P_611, "dv", ref _ic636[282]) is var _t714 && Truthy(_t714) ? _t714 : ((V)(0D))), 0.3)) {
{
double i_715 = 0;
i_715 = 0D;
while (true) {
if (!((i_715 < 3D))) break;
double u_717 = 0;
u_717 = (((T_623 * 1.4) + (i_715 / 3D)) % 1D);
h_631.V(Call(bub_55, V.Undef, Add(cx_633, ((V)((FdLibm.Sin(((i_715 * 2.1) + T_623)) * 4D)))), ((V)(((Y_632 - 1D) - (u_717 * 3D)))), ((V)((0.9 + (u_717 * 0.8)))), ((V)(((1D - u_717) * 0.9)))));
i_715++;
}
}
}
}
if (Truthy(C_620)) {
SetC(GetC(C_620, "b", ref _ic636[283]), "innerHTML", ((V)(back_630.Str)), ref _ic636[284]);
}
HD_635 = (Truthy(Call(ok_622, V.Undef, GetC(W_621, "head", ref _ic636[285]))) ? Tup.Of(GetC(W_621, "head", ref _ic636[286])) : (Truthy(Call(ok_622, V.Undef, GetC(I_610, "topW", ref _ic636[287]))) ? Tup.Of(GetC(I_610, "topW", ref _ic636[288])) : new Tup(Add(((V)(50D)), GetC(P_611, "x", ref _ic636[289])), ((V)(20D)))));
if (GtN(fh_618, 0.02)) {
double k_718 = 0;
k_718 = Min(ToNum(fh_618), 1.8);
InvokeC(Arr(Arr(((V)(0D)), ((V)((-2D))), ((V)(4D))), Arr(((V)((-4.2))), ((V)(0.3)), ((V)(3D))), Arr(((V)(4D)), ((V)((-0.1))), ((V)(3.2))), Arr(((V)((-1.9))), ((V)((-5.4))), ((V)(2.8))), Arr(((V)(2.2)), ((V)((-5D))), ((V)(2.5))), Arr(((V)(0.2)), ((V)((-8.4))), ((V)((2.3 * Max(0D, (k_718 - 0.6)))))), Arr(((V)((-0.6))), ((V)((-11D))), ((V)((1.6 * Max(0D, (k_718 - 1.1))))))), "forEach", ref _mc658[63], Fn((V _arrowThis733, int _argc719, V _a721, V i_725, V _a723, V _a724, V[] _rest720) => {
V x_728 = default;
V y_730 = default;
V r_732 = default;
{ V _t726 = ListOf(_a721);
{ V _t727 = GetIdx(_t726, 0D);
x_728 = _t727; }
{ V _t729 = GetIdx(_t726, 1D);
y_730 = _t729; }
{ V _t731 = GetIdx(_t726, 2D);
r_732 = _t731; }
}
if (GtN(r_732, 0.1)) {
h_631.V(Call(bub_55, V.Undef, Add(HD_635.Get(0), ((V)((ToNum(x_728) * Min(1D, k_718))))), Add(Add(Add(HD_635.Get(1), ((V)(1.4))), ((V)((ToNum(y_730) * k_718)))), ((V)((FdLibm.Sin(ToNum(Add(((V)((T_623 * 2D))), i_725))) * 0.3)))), ((V)(((ToNum(r_732) * Min(1D, k_718)) * (0.94 + (0.06 * FdLibm.Sin(ToNum(Add(((V)((T_623 * 3D))), i_725)))))))), ((V)(Min(1D, (ToNum(fh_618) * 1.4))))));
}
return default;
}, 2, "", true));
}
if (Truthy((((GtN(spg_619, 0.02) ? V.True : V.False) is var _t734 && !Truthy(_t734) ? _t734 : Call(ok_622, V.Undef, GetC(W_621, "pawR", ref _ic636[290]))) is var _t735 && !Truthy(_t735) ? _t735 : ((!(Truthy(on_614)) || LtN(GetI(GetC(W_621, "pawR", ref _ic636[291]), 1), (Y_632 + 1.5))) ? V.True : V.False)))) {
V x_736 = default;
V y_737 = default;
double s_738 = 0;
{ V _t739 = GetC(W_621, "pawR", ref _ic636[292]);
{ V _t740 = ListOf(_t739);
{ V _t741 = GetIdx(_t740, 0D);
x_736 = _t741; }
{ V _t742 = GetIdx(_t740, 1D);
y_737 = _t742; }
} }
s_738 = Min(1D, ToNum(spg_619));
h_631.S("<g transform=\"translate(").N(H397(ToNum(x_736))).S(" ").N(H397((ToNum(y_737) - 1.4))).S(") rotate(").N(H397(((-14D) + (FdLibm.Sin((T_623 * 9D)) * 6D)))).S(") scale(").N(H397(s_738)).S(")\"><rect x=\"-3.6\" y=\"-2.5\" width=\"7.2\" height=\"5\" rx=\"1.6\" fill=\"#ffd04a\" stroke=\"#e0a21e\" stroke-width=\"0.4\"/><rect x=\"-3.6\" y=\"1\" width=\"7.2\" height=\"1.5\" rx=\"0.7\" fill=\"#7cc35a\"/><circle cx=\"-1.6\" cy=\"-0.6\" r=\"0.5\" fill=\"#e0a21e\"/><circle cx=\"1.2\" cy=\"-1.3\" r=\"0.45\" fill=\"#e0a21e\"/><circle cx=\"0.4\" cy=\"0.2\" r=\"0.35\" fill=\"#e0a21e\"/>").V(Call(bub_55, V.Undef, ((V)(2.6)), ((V)((-2.8))), ((V)((1.2 * s_738))), ((V)(s_738)))).S("</g>");
}
if (GtN(sh_615, 0.02)) {
double n_743 = 0;
double Yb_744 = 0;
double hr_745 = 0;
n_743 = 13D;
Yb_744 = (Truthy(on_614) ? Y_632 : 95D);
hr_745 = Max(9D, (ToNum(hw_634) * 0.62));
{
double i_746 = 0;
i_746 = 0D;
while (true) {
if (!((i_746 < n_743))) break;
double x_748 = 0;
V inside_749 = default;
V yb_750 = default;
double L_751 = 0;
x_748 = ((((ToNum(cx_633) - ToNum(hw_634)) - 4D) + (((i_746 + 0.5) * ((2D * ToNum(hw_634)) + 8D)) / n_743)) + (FdLibm.Sin((i_746 * 3.1)) * 0.8));
inside_749 = ((System.Math.Abs((x_748 - ToNum(cx_633))) < hr_745) ? V.True : V.False);
yb_750 = (Truthy(inside_749) ? Add(Add(HD_635.Get(1), ((V)(2D))), ((V)((Pow(((x_748 - ToNum(cx_633)) / hr_745), 2D) * 8D)))) : ((V)(Yb_744)));
L_751 = (7D + ((i_746 % 3D) * 2D));
{
double j_752 = 0;
j_752 = 0D;
while (true) {
if (!((j_752 < 3D))) break;
double yy_754 = 0;
double y2_755 = 0;
yy_754 = ((-26D) + ((((T_623 * 95D) + (i_746 * 23D)) + (j_752 * 31D)) % ToNum(Add(yb_750, ((V)(26D))))));
y2_755 = Min(ToNum(yb_750), (yy_754 + L_751));
if ((y2_755 > yy_754)) {
h_631.S("<path d=\"M").N(H397(x_748)).S(" ").N(H397(yy_754)).S("L").N(H397((x_748 - 0.5))).S(" ").N(H397(y2_755)).S("\" stroke=\"#5fb8ea\" stroke-width=\"1.25\" stroke-linecap=\"round\" opacity=\"").N(H397((0.8 * ToNum(sh_615)))).S("\"/><path d=\"M").N(H397((x_748 - 0.2))).S(" ").N(H397(yy_754)).S("L").N(H397((x_748 - 0.6))).S(" ").N(H397(y2_755)).S("\" stroke=\"#ffffff\" stroke-width=\"0.45\" stroke-linecap=\"round\" opacity=\"").N(H397((0.9 * ToNum(sh_615)))).S("\"/>");
}
j_752++;
}
}
if (Truthy((inside_749 is var _t756 && !Truthy(_t756) ? _t756 : ((V)((i_746 % 2D)))))) {
double u_757 = 0;
u_757 = (((T_623 * 3D) + (i_746 * 0.37)) % 1D);
h_631.S("<circle cx=\"").N(H397((x_748 + (((Lt(((V)(x_748)), cx_633) ? (-1D) : 1D) * u_757) * 4D)))).S("\" cy=\"").N(H397((ToNum(yb_750) - (FdLibm.Sin((u_757 * System.Math.PI)) * 3D)))).S("\" r=\"0.55\" fill=\"#bfe8ff\" opacity=\"").N(H397(((1D - u_757) * ToNum(sh_615)))).S("\"/>");
}
i_746++;
}
}
}
if (GtN(stm_616, 0.02)) {
{
double i_758 = 0;
i_758 = 0D;
while (true) {
if (!((i_758 < 5D))) break;
double u_760 = 0;
V x_761 = default;
double y_762 = 0;
u_760 = (((T_623 / 3.2) + (i_758 / 5D)) % 1D);
x_761 = Add(Add(cx_633, ((V)((((i_758 - 2D) * ToNum(hw_634)) * 0.42)))), ((V)((FdLibm.Sin((T_623 + i_758)) * 3D))));
y_762 = ((Truthy(on_614) ? Y_632 : 70D) - (u_760 * 46D));
h_631.S("<circle cx=\"").N(H397(ToNum(x_761))).S("\" cy=\"").N(H397(y_762)).S("\" r=\"").N(H397((3D + (u_760 * 6D)))).S("\" fill=\"#ffffff\" opacity=\"").N(H397(((FdLibm.Sin((System.Math.PI * u_760)) * 0.32) * Min(1D, ToNum(stm_616))))).S("\"/>");
i_758++;
}
}
}
if (GtN(wet_617, 0.02)) {
V src_763 = default;
src_763 = InvokeC(Arr(GetC(W_621, "sideL", ref _ic636[293]), GetC(W_621, "sideR", ref _ic636[294]), M_624, GetC(W_621, "belly", ref _ic636[295]), (Truthy(Call(ok_622, V.Undef, GetC(W_621, "earL", ref _ic636[297]))) ? GetC(W_621, "earL", ref _ic636[296]) : V.Null)), "filter", ref _mc658[64], ok_622);
InvokeC(src_763, "forEach", ref _mc658[65], Fn((V _arrowThis772, int _argc764, V p_770, V i_771, V _a768, V _a769, V[] _rest765) => {
double u_773 = 0;
V y_774 = default;
u_773 = (((T_623 / 0.95) + (ToNum(i_771) * 0.29)) % 1D);
y_774 = Add(Add(GetI(p_770, 1), ((V)(2D))), ((V)((u_773 * 13D))));
if (Truthy((on_614 is var _t775 && !Truthy(_t775) ? _t775 : (GtN(y_774, Y_632) ? V.True : V.False)))) {
return default;
}
h_631.S("<path transform=\"translate(").N(H397(ToNum(Add(GetI(p_770, 0), ((V)(((NumTruthy((ToNum(i_771) % 2D)) ? 1D : (-1D)) * 1.2))))))).S(" ").N(H397(ToNum(y_774))).S(") scale(").N(H397((0.9 * Min(1D, ToNum(wet_617))))).S(")\" d=\"M0 -2 Q1.4 0.4 0 1.3 Q-1.4 0.4 0 -2Z\" fill=\"#8fd3ff\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"").N(H397(((1D - u_773) * Min(1D, ToNum(wet_617))))).S("\"/>");
return default;
}, 2, "", true));
}
return ((V)(h_631.Str));
return default;
}, 3, "water", false);
tick_59 = Fn((V _self776, int _argc777, V I_783, V now_784, V dt_785, V _a782, V[] _rest778) => {
MC[] _mc816 = _mc;
IC[] _ic814 = _ic;
V SO_786 = default;
V st_787 = default;
double t_788 = 0;
V FL_789 = default;
V P_790 = default;
double lw_791 = 0;
V tx_792 = default;
V ty_793 = default;
double pv_794 = 0;
double ht_795 = 0;
V hx_796 = default;
double ed_797 = 0;
double ld_798 = 0;
double sd_799 = 0;
double tt_800 = 0;
V fx_801 = default;
V pr_802 = default;
if (_self776.IsNullish) _self776 = GlobalV;
SO_786 = Fn((V _arrowThis810, int _argc803, V n_809, V _a806, V _a807, V _a808, V[] _rest804) => {
IC[] _ic811 = _ic;
return ((GetC(I_783, "key", ref _ic811[298]) is var _t812 && !Truthy(_t812) ? _t812 : GetK(STATES_38, ((V)(JsStrBuf.Begin().V(n_809).S("@").V(GetC(I_783, "key", ref _ic811[299])).End())))) is var _t813 && Truthy(_t813) ? _t813 : GetK(STATES_38, n_809));
}, 1, "", true);
st_787 = Call(SO_786, V.Undef, GetC(GetC(I_783, "cur", ref _ic814[300]), "name", ref _ic814[301]));
t_788 = (ToNum(now_784) - ToNum(GetC(GetC(I_783, "cur", ref _ic814[302]), "t0", ref _ic814[303])));
if (Truthy((GetC(st_787, "dur", ref _ic814[304]) is var _t815 && !Truthy(_t815) ? _t815 : (Ge(((V)(t_788)), GetC(st_787, "dur", ref _ic814[305])) ? V.True : V.False)))) {
Call(setState_45, V.Undef, I_783, (Truthy(GetLen(GetC(I_783, "queue", ref _ic814[308]))) ? InvokeC(GetC(I_783, "queue", ref _ic814[306]), "shift", ref _mc816[66]) : (GetC(st_787, "next", ref _ic814[307]) is var _t817 && Truthy(_t817) ? _t817 : ((V)("idle")))), now_784, (true ? V.True : V.False));
st_787 = Call(SO_786, V.Undef, GetC(GetC(I_783, "cur", ref _ic814[309]), "name", ref _ic814[310]));
t_788 = 0D;
}
FL_789 = (Truthy(GetC(GV("window", ref _ic814[320]), "SquishConfig", ref _ic814[321])) ? InvokeC(GetC(GV("window", ref _ic814[315]), "SquishConfig", ref _ic814[316]), "filter", ref _mc816[67], GetC(I_783, "ak", ref _ic814[311]), (((GetC(I_783, "hfid", ref _ic814[312]) is var _t818 && !Truthy(_t818) ? _t818 : GetC(I_783, "key", ref _ic814[313])) is var _t819 && !Truthy(_t819) ? _t819 : GetK(FIDK_97, GetC(I_783, "key", ref _ic814[314]))) is var _t820 && Truthy(_t820) ? _t820 : FIDGETS_96)) : (((GetC(I_783, "hfid", ref _ic814[317]) is var _t821 && !Truthy(_t821) ? _t821 : GetC(I_783, "key", ref _ic814[318])) is var _t822 && !Truthy(_t822) ? _t822 : GetK(FIDK_97, GetC(I_783, "key", ref _ic814[319]))) is var _t823 && Truthy(_t823) ? _t823 : FIDGETS_96));
if (Truthy((((((SEqS(GetC(GetC(I_783, "cur", ref _ic814[322]), "name", ref _ic814[323]), "idle") ? V.True : V.False) is var _t824 && !Truthy(_t824) ? _t824 : GetC(I_783, "fidgets", ref _ic814[324])) is var _t825 && !Truthy(_t825) ? _t825 : (!(Truthy(GetC(I_783, "press", ref _ic814[325]))) ? V.True : V.False)) is var _t826 && !Truthy(_t826) ? _t826 : (!(Truthy(GetC(I_783, "down", ref _ic814[326]))) ? V.True : V.False)) is var _t827 && !Truthy(_t827) ? _t827 : GetLen(FL_789)))) {
if (!(Truthy(GetC(I_783, "fidAt", ref _ic814[327])))) {
SetC(I_783, "fidAt", Add(now_784, ((V)((Truthy(GetC(I_783, "hfid", ref _ic814[330])) ? (3200D + (ToNum(InvokeC(GV("Math", ref _ic814[328]), "random", ref _mc816[68])) * 3600D)) : (4200D + (ToNum(InvokeC(GV("Math", ref _ic814[329]), "random", ref _mc816[69])) * 4200D)))))), ref _ic814[331]);
} else {
if (Gt(now_784, GetC(I_783, "fidAt", ref _ic814[332]))) {
V f_828 = default;
SetC(I_783, "fidAt", ((V)(0D)), ref _ic814[333]);
f_828 = V.Undef;
do {
f_828 = GetIdx(FL_789, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic814[334]), "random", ref _mc816[70])) * ToNum(GetLen(FL_789)))));
} while ((GtN(GetLen(FL_789), 1D) && SEq(f_828, GetC(I_783, "lastFid", ref _ic814[335]))));
SetC(I_783, "lastFid", f_828, ref _ic814[336]);
Call(setState_45, V.Undef, I_783, f_828, now_784, (true ? V.True : V.False));
st_787 = Call(SO_786, V.Undef, f_828);
t_788 = 0D;
}
}
} else {
if (!SEqS(GetC(GetC(I_783, "cur", ref _ic814[337]), "name", ref _ic814[338]), "idle")) {
SetC(I_783, "fidAt", ((V)(0D)), ref _ic814[339]);
}
}
if (Truthy(GetC(st_787, "emit", ref _ic814[340]))) {
double tl_829 = 0;
tl_829 = (Truthy(GetC(st_787, "loop", ref _ic814[342])) ? (t_788 % ToNum(GetC(st_787, "loop", ref _ic814[341]))) : t_788);
InvokeC(GetC(st_787, "emit", ref _ic814[345]), "forEach", ref _mc816[71], Fn((V _arrowThis838, int _argc830, V m_836, V i_837, V _a834, V _a835, V[] _rest831) => {
IC[] _ic839 = _ic;
if (((Ge(((V)(tl_829)), GetI(m_836, 0)) && Le(((V)(tl_829)), GetI(m_836, 1))) && Ge(((V)((ToNum(now_784) - ToNum((GetK(GetC(I_783, "emL", ref _ic839[343]), i_837) is var _t840 && Truthy(_t840) ? _t840 : ((V)(0D))))))), GetI(m_836, 2)))) {
SetK(GetC(I_783, "emL", ref _ic839[344]), i_837, now_784);
Call(emit_51, V.Undef, I_783, GetI(m_836, 3), GetI(m_836, 4), GetI(m_836, 5));
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(st_787, "ev", ref _ic814[346]))) {
double c_841 = 0;
double tl_842 = 0;
c_841 = (Truthy(GetC(st_787, "loop", ref _ic814[348])) ? System.Math.Floor((t_788 / ToNum(GetC(st_787, "loop", ref _ic814[347])))) : 0D);
tl_842 = (Truthy(GetC(st_787, "loop", ref _ic814[350])) ? (t_788 % ToNum(GetC(st_787, "loop", ref _ic814[349]))) : t_788);
if (!SEqN(GetC(I_783, "evC", ref _ic814[351]), c_841)) {
SetC(I_783, "evC", ((V)(c_841)), ref _ic814[352]);
SetC(I_783, "evF", NewObj(0).V, ref _ic814[353]);
}
InvokeC(GetC(st_787, "ev", ref _ic814[356]), "forEach", ref _mc816[72], Fn((V _arrowThis851, int _argc843, V e_849, V i_850, V _a847, V _a848, V[] _rest844) => {
IC[] _ic852 = _ic;
if ((Ge(((V)(tl_842)), GetI(e_849, 0)) && !(Truthy(GetK(GetC(I_783, "evF", ref _ic852[354]), i_850))))) {
SetK(GetC(I_783, "evF", ref _ic852[355]), i_850, ((V)(1D)));
Call(fire_46, V.Undef, I_783, e_849, now_784);
}
return default;
}, 2, "", true));
}
P_790 = Call(poseAt_43, V.Undef, GetC(GetC(I_783, "cur", ref _ic814[357]), "name", ref _ic814[358]), ((V)(t_788)), GetC(I_783, "key", ref _ic814[359]));
if (Truthy(GetC(I_783, "prev", ref _ic814[360]))) {
V w_853 = default;
w_853 = InvokeC(EZ_18, "io", ref _mc816[73], ((V)(H393(((ToNum(now_784) - ToNum(GetC(I_783, "bt0", ref _ic814[361]))) / ToNum(GetC(I_783, "bd", ref _ic814[362]))), 0D, 1D))));
if (GeN(w_853, 1D)) {
SetC(I_783, "prev", V.Null, ref _ic814[363]);
} else {
V Q_854 = default;
Q_854 = (GetC(GetC(I_783, "prev", ref _ic814[364]), "frozen", ref _ic814[365]) is var _t855 && Truthy(_t855) ? _t855 : Call(poseAt_43, V.Undef, GetC(GetC(I_783, "prev", ref _ic814[366]), "name", ref _ic814[367]), ((V)((ToNum(now_784) - ToNum(GetC(GetC(I_783, "prev", ref _ic814[368]), "t0", ref _ic814[369]))))), GetC(I_783, "key", ref _ic814[370])));
{
foreach (V _k856 in ForInKeys(P_790)) {
V k_857 = default;
k_857 = _k856;
if (SEqS(k_857, "spin")) {
double d_858 = 0;
d_858 = (ToNum(GetC(P_790, "spin", ref _ic814[371])) - ToNum(GetC(Q_854, "spin", ref _ic814[372])));
d_858 = ((((d_858 % 360D) + 540D) % 360D) - 180D);
SetC(P_790, "spin", Add(GetC(Q_854, "spin", ref _ic814[373]), ((V)((d_858 * ToNum(w_853))))), ref _ic814[374]);
} else {
SetK(P_790, k_857, Call(lerp_15, V.Undef, (GetK(Q_854, k_857).IsNullish ? GetK(P_790, k_857) : GetK(Q_854, k_857)), GetK(P_790, k_857), w_853));
}
}
}
}
}
if (Truthy(GetC(I_783, "ext", ref _ic814[375]))) {
{
foreach (V _k859 in ForInKeys(GetC(I_783, "ext", ref _ic814[376]))) {
V k_860 = default;
k_860 = _k859;
SetK(P_790, k_860, Add((GetK(P_790, k_860) is var _t861 && Truthy(_t861) ? _t861 : ((V)(0D))), GetK(GetC(I_783, "ext", ref _ic814[377]), k_860)));
}
}
}
SetC(I_783, "lastP", Object_assign(NewObj(0).V, P_790), ref _ic814[378]);
InvokeC(GetC(I_783, "flw", ref _ic814[380]), "step", ref _mc816[74], ((V)((Truthy(GetC(st_787, "look", ref _ic814[379])) ? 1D : 0D))), dt_785);
lw_791 = H393(ToNum(GetC(GetC(I_783, "flw", ref _ic814[381]), "v", ref _ic814[382])), 0D, 1D);
tx_792 = ((V)(0D));
ty_793 = ((V)(0D));
if (Truthy(GetC(I_783, "ptr", ref _ic814[383]))) {
tx_792 = GetC(GetC(I_783, "ptr", ref _ic814[384]), "x", ref _ic814[385]);
ty_793 = GetC(GetC(I_783, "ptr", ref _ic814[386]), "y", ref _ic814[387]);
} else {
if (Gt(now_784, GetC(I_783, "glAt", ref _ic814[388]))) {
V g_862 = default;
g_862 = (LtN(InvokeC(GV("Math", ref _ic814[391]), "random", ref _mc816[77]), 0.3) ? Arr(((V)(0D)), ((V)(0D))) : Arr(((V)((((ToNum(InvokeC(GV("Math", ref _ic814[389]), "random", ref _mc816[75])) * 2D) - 1D) * 0.9))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic814[390]), "random", ref _mc816[76])) - 0.5) * 0.7)))));
if (((System.Math.Abs((ToNum(GetI(g_862, 0)) - ToNum(GetI(GetC(I_783, "gl", ref _ic814[392]), 0)))) > 0.9) && ((ToNum(now_784) - ToNum(GetC(I_783, "blinkT", ref _ic814[393]))) > 800D))) {
SetC(I_783, "blinkT", Add(now_784, ((V)(60D))), ref _ic814[394]);
SetC(I_783, "dbl", (false ? V.True : V.False), ref _ic814[395]);
}
SetC(I_783, "gl", g_862, ref _ic814[396]);
SetC(I_783, "glAt", Add(Add(now_784, ((V)(1400D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic814[397]), "random", ref _mc816[78])) * 2600D)))), ref _ic814[398]);
}
tx_792 = GetI(GetC(I_783, "gl", ref _ic814[399]), 0);
ty_793 = GetI(GetC(I_783, "gl", ref _ic814[400]), 1);
}
InvokeC(GetC(I_783, "fex", ref _ic814[401]), "step", ref _mc816[79], tx_792, dt_785);
InvokeC(GetC(I_783, "fey", ref _ic814[402]), "step", ref _mc816[80], ty_793, dt_785);
InvokeC(GetC(I_783, "fhx", ref _ic814[403]), "step", ref _mc816[81], tx_792, dt_785);
InvokeC(GetC(I_783, "fhy", ref _ic814[404]), "step", ref _mc816[82], ty_793, dt_785);
if (Truthy(InvokeC(HYAW_41, "has", ref _mc816[83], GetC(I_783, "key", ref _ic814[405])))) {
OpSetC(P_790, "hyaw", 0, ((V)(((ToNum(GetC(GetC(I_783, "fhx", ref _ic814[406]), "v", ref _ic814[407])) * 0.62) * lw_791))), ref _ic814[408]);
OpSetC(P_790, "turn", 0, ((V)(((ToNum(GetC(GetC(I_783, "fhx", ref _ic814[409]), "v", ref _ic814[410])) * 0.06) * lw_791))), ref _ic814[411]);
} else {
OpSetC(P_790, "turn", 0, ((V)(((ToNum(GetC(GetC(I_783, "fhx", ref _ic814[412]), "v", ref _ic814[413])) * 0.6) * lw_791))), ref _ic814[414]);
}
OpSetC(P_790, "lx", 0, ((V)((ToNum(GetC(GetC(I_783, "fex", ref _ic814[415]), "v", ref _ic814[416])) * lw_791))), ref _ic814[417]);
OpSetC(P_790, "ly", 0, ((V)((ToNum(GetC(GetC(I_783, "fey", ref _ic814[418]), "v", ref _ic814[419])) * lw_791))), ref _ic814[420]);
OpSetC(P_790, "pitch", 1, ((V)(((ToNum(GetC(GetC(I_783, "fhy", ref _ic814[421]), "v", ref _ic814[422])) * 0.35) * lw_791))), ref _ic814[423]);
OpSetC(P_790, "htilt", 0, ((V)(((ToNum(GetC(GetC(I_783, "fhx", ref _ic814[424]), "v", ref _ic814[425])) * 2.5) * lw_791))), ref _ic814[426]);
if (Gt(now_784, GetC(I_783, "blinkAt", ref _ic814[427]))) {
SetC(I_783, "blinkT", now_784, ref _ic814[428]);
SetC(I_783, "dbl", (LtN(InvokeC(GV("Math", ref _ic814[429]), "random", ref _mc816[84]), 0.2) ? V.True : V.False), ref _ic814[430]);
SetC(I_783, "blinkAt", Add(Add(now_784, ((V)(2200D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic814[431]), "random", ref _mc816[85])) * 3200D)))), ref _ic814[432]);
}
if (!(Truthy(GetC(st_787, "noBlink", ref _ic814[433])))) {
V b_863 = default;
b_863 = Call(blinkC_58, V.Undef, ((V)((ToNum(now_784) - ToNum(GetC(I_783, "blinkT", ref _ic814[434]))))));
if (Truthy(GetC(I_783, "dbl", ref _ic814[435]))) {
b_863 = ((V)(Max(ToNum(b_863), ToNum(Call(blinkC_58, V.Undef, ((V)(((ToNum(now_784) - ToNum(GetC(I_783, "blinkT", ref _ic814[436]))) - 260D))))))));
}
SetC(P_790, "close", ((V)(Max(ToNum(GetC(P_790, "close", ref _ic814[437])), ToNum(b_863)))), ref _ic814[438]);
}
SetC(GetC(I_783, "fp", ref _ic814[440]), "w", ((V)((Truthy(GetC(I_783, "press", ref _ic814[439])) ? 14D : 28D))), ref _ic814[441]);
InvokeC(GetC(I_783, "fp", ref _ic814[443]), "step", ref _mc816[86], ((V)((Truthy(GetC(I_783, "press", ref _ic814[442])) ? 1D : 0D))), dt_785);
pv_794 = H393(ToNum(GetC(GetC(I_783, "fp", ref _ic814[444]), "v", ref _ic814[445])), 0D, 1.05);
ht_795 = (Truthy(GetC(I_783, "press", ref _ic814[447])) ? (ToNum(now_784) - ToNum(GetC(I_783, "pressT", ref _ic814[446]))) : 0D);
if ((pv_794 > 0.001)) {
V PR_864 = default;
OpSetC(P_790, "sq", 0, ((V)((pv_794 * (0.34 + (0.06 * H393((ht_795 / 2000D), 0D, 1D)))))), ref _ic814[448]);
SetC(P_790, "hap", ((V)(Max(ToNum(GetC(P_790, "hap", ref _ic814[449])), (pv_794 * 0.85)))), ref _ic814[450]);
OpSetC(P_790, "armL", 0, ((V)((pv_794 * 22D))), ref _ic814[451]);
OpSetC(P_790, "armR", 0, ((V)((pv_794 * 22D))), ref _ic814[452]);
OpSetC(P_790, "earL", 0, ((V)((pv_794 * 14D))), ref _ic814[453]);
OpSetC(P_790, "earR", 0, ((V)((pv_794 * 14D))), ref _ic814[454]);
SetC(P_790, "blush", ((V)(Max(ToNum(GetC(P_790, "blush", ref _ic814[455])), (pv_794 * H393(((ht_795 - 400D) / 900D), 0D, 1D))))), ref _ic814[456]);
if ((ht_795 > 1300D)) {
OpSetC(P_790, "x", 0, ((V)(((FdLibm.Sin((ToNum(now_784) / 24D)) * 0.22) * pv_794))), ref _ic814[457]);
}
PR_864 = (GetC(I_783, "key", ref _ic814[458]) is var _t865 && !Truthy(_t865) ? _t865 : GetK(PRESS_98, GetC(I_783, "key", ref _ic814[459])));
if (Truthy(PR_864)) {
{
foreach (V _k866 in ForInKeys(PR_864)) {
V k_867 = default;
k_867 = _k866;
OpSetK(P_790, k_867, 0, ((V)((pv_794 * ToNum(GetK(PR_864, k_867))))));
}
}
}
}
SetC(I_783, "dent", V.Null, ref _ic814[460]);
SetC(I_783, "shots", InvokeC(GetC(I_783, "shots", ref _ic814[471]), "filter", ref _mc816[87], Fn((V _arrowThis875, int _argc868, V s_874, V _a871, V _a872, V _a873, V[] _rest869) => {
IC[] _ic877 = _ic;
double u_876 = 0;
u_876 = (ToNum(now_784) - ToNum(GetC(s_874, "t0", ref _ic877[461])));
if (Gt(((V)(u_876)), GetC(GetC(s_874, "S", ref _ic877[462]), "dur", ref _ic877[463]))) {
return (false ? V.True : V.False);
}
{
foreach (V _k878 in ForInKeys(GetC(GetC(s_874, "S", ref _ic877[464]), "k", ref _ic877[465]))) {
V k_879 = default;
k_879 = _k878;
V v_880 = default;
v_880 = Call(kv_19, V.Undef, GetK(GetC(GetC(s_874, "S", ref _ic877[466]), "k", ref _ic877[467]), k_879), ((V)(u_876)));
if (SEqS(k_879, "dent")) {
SetC(I_783, "dent", Lit(ref _sh[11], _ln[11], GetC(s_874, "x", ref _ic877[468]), GetC(s_874, "y", ref _ic877[469]), v_880), ref _ic877[470]);
} else {
OpSetK(P_790, k_879, 0, v_880);
}
}
}
return (true ? V.True : V.False);
return default;
}, 1, "", true)), ref _ic814[472]);
if (Truthy(GetC(I_783, "spinTw", ref _ic814[473]))) {
double u_881 = 0;
u_881 = H393(((ToNum(now_784) - ToNum(GetC(GetC(I_783, "spinTw", ref _ic814[474]), "t0", ref _ic814[475]))) / ToNum(GetC(GetC(I_783, "spinTw", ref _ic814[476]), "d", ref _ic814[477]))), 0D, 1D);
SetC(I_783, "spinOff", Call(lerp_15, V.Undef, GetC(GetC(I_783, "spinTw", ref _ic814[482]), "from", ref _ic814[483]), GetC(GetC(I_783, "spinTw", ref _ic814[484]), "to", ref _ic814[485]), InvokeC(EZ_18, "bk", ref _mc816[89], ((V)(u_881)))), ref _ic814[486]);
if ((u_881 >= 1D)) {
SetC(I_783, "spinOff", ((V)((ToNum(GetC(GetC(I_783, "spinTw", ref _ic814[487]), "to", ref _ic814[488])) % 360D))), ref _ic814[489]);
SetC(I_783, "spinTw", V.Null, ref _ic814[490]);
}
}
OpSetC(P_790, "spin", 0, GetC(I_783, "spinOff", ref _ic814[491]), ref _ic814[492]);
InvokeC(GetC(I_783, "fs", ref _ic814[494]), "step", ref _mc816[90], GetC(P_790, "sq", ref _ic814[493]), dt_785);
SetC(I_783, "hs", ((V)(H393(((ToNum(GetC(GetC(I_783, "fs", ref _ic814[495]), "v", ref _ic814[496])) - ToNum(GetC(P_790, "sq", ref _ic814[497]))) * 0.55), (-0.12), 0.12))), ref _ic814[498]);
hx_796 = Add(Add(Add(GetC(P_790, "x", ref _ic814[499]), GetC(P_790, "lean", ref _ic814[500])), ((V)((ToNum(GetC(P_790, "tilt", ref _ic814[501])) * 0.9)))), ((V)((ToNum(GetC(P_790, "htilt", ref _ic814[502])) * 0.4))));
InvokeC(GetC(I_783, "fx", ref _ic814[503]), "step", ref _mc816[91], hx_796, dt_785);
ed_797 = H393((ToNum(GetC(GetC(I_783, "fx", ref _ic814[504]), "v", ref _ic814[505])) - ToNum(hx_796)), (-8D), 8D);
InvokeC(GetC(I_783, "fl", ref _ic814[507]), "step", ref _mc816[92], GetC(P_790, "lift", ref _ic814[506]), dt_785);
ld_798 = H393((ToNum(GetC(GetC(I_783, "fl", ref _ic814[508]), "v", ref _ic814[509])) - ToNum(GetC(P_790, "lift", ref _ic814[510]))), (-10D), 10D);
SetC(I_783, "ld", ((V)(ld_798)), ref _ic814[511]);
if (!GetC(I_783, "lastSpin", ref _ic814[512]).IsNullish) {
double dd_882 = 0;
dd_882 = (ToNum(GetC(P_790, "spin", ref _ic814[513])) - ToNum(GetC(I_783, "lastSpin", ref _ic814[514])));
if ((System.Math.Abs(dd_882) > 180D)) {
OpSetC(GetC(I_783, "fsp", ref _ic814[515]), "v", 0, ((V)((Round((dd_882 / 360D)) * 360D))), ref _ic814[516]);
}
}
SetC(I_783, "lastSpin", GetC(P_790, "spin", ref _ic814[517]), ref _ic814[518]);
InvokeC(GetC(I_783, "fsp", ref _ic814[520]), "step", ref _mc816[93], GetC(P_790, "spin", ref _ic814[519]), dt_785);
sd_799 = H393((ToNum(GetC(GetC(I_783, "fsp", ref _ic814[521]), "v", ref _ic814[522])) - ToNum(GetC(P_790, "spin", ref _ic814[523]))), (-40D), 40D);
if (Truthy(GetC(st_787, "whip", ref _ic814[524]))) {
V SB_883 = default;
SB_883 = GetC(I_783, "spb", ref _ic814[525]);
if (Truthy(SB_883)) {
SetC(GetC(SB_883, "f", ref _ic814[527]), "v", GetC(P_790, "spin", ref _ic814[526]), ref _ic814[528]);
SetC(GetC(SB_883, "f", ref _ic814[529]), "d", ((V)(0D)), ref _ic814[530]);
SetC(SB_883, "last", GetC(P_790, "spin", ref _ic814[531]), ref _ic814[532]);
SetC(GetC(SB_883, "w", ref _ic814[533]), "v", ((V)(0D)), ref _ic814[534]);
SetC(GetC(SB_883, "w", ref _ic814[535]), "d", ((V)(0D)), ref _ic814[536]);
SetC(GetC(SB_883, "wl", ref _ic814[537]), "v", ((V)(0D)), ref _ic814[538]);
SetC(GetC(SB_883, "wl", ref _ic814[539]), "d", ((V)(0D)), ref _ic814[540]);
}
SetC(I_783, "spTw", ((V)(0D)), ref _ic814[541]);
SetC(I_783, "spF", ((V)(0D)), ref _ic814[542]);
} else {
V SB_884 = default;
double dd_885 = 0;
double tw_886 = 0;
double om_887 = 0;
double f_888 = 0;
SB_884 = (GetC(I_783, "spb", ref _ic814[543]) is var _t889 && Truthy(_t889) ? _t889 : SetC(I_783, "spb", Lit(ref _sh[12], _ln[12], New(Fol_20, GetC(P_790, "spin", ref _ic814[544]), ((V)(7.5)), ((V)(0.42))), New(Fol_20, ((V)(0D)), ((V)(10D)), ((V)(0.75))), New(Fol_20, ((V)(0D)), ((V)(6D)), ((V)(0.55))), GetC(P_790, "spin", ref _ic814[545])), ref _ic814[546]));
dd_885 = (ToNum(GetC(P_790, "spin", ref _ic814[547])) - ToNum(GetC(SB_884, "last", ref _ic814[548])));
if ((System.Math.Abs(dd_885) > 180D)) {
double k_890 = 0;
k_890 = (Round((dd_885 / 360D)) * 360D);
OpSetC(GetC(SB_884, "f", ref _ic814[549]), "v", 0, ((V)(k_890)), ref _ic814[550]);
dd_885 = (dd_885 - k_890);
}
SetC(SB_884, "last", GetC(P_790, "spin", ref _ic814[551]), ref _ic814[552]);
InvokeC(GetC(SB_884, "f", ref _ic814[554]), "step", ref _mc816[94], GetC(P_790, "spin", ref _ic814[553]), dt_785);
tw_886 = H393((ToNum(GetC(GetC(SB_884, "f", ref _ic814[555]), "v", ref _ic814[556])) - ToNum(GetC(P_790, "spin", ref _ic814[557]))), (-40D), 40D);
om_887 = (GtN(dt_785, 0.002) ? (System.Math.Abs(dd_885) / ToNum(dt_785)) : 0D);
InvokeC(GetC(SB_884, "w", ref _ic814[558]), "step", ref _mc816[95], ((V)(H393((om_887 / 540D), 0D, 1D))), dt_785);
f_888 = H393(ToNum(GetC(GetC(SB_884, "w", ref _ic814[559]), "v", ref _ic814[560])), 0D, 1D);
InvokeC(GetC(SB_884, "wl", ref _ic814[561]), "step", ref _mc816[96], ((V)(f_888)), dt_785);
SetC(I_783, "spTw", ((V)(((tw_886 * 0.9) * D2R_11))), ref _ic814[562]);
SetC(I_783, "spF", ((V)(f_888)), ref _ic814[563]);
if (!(Truthy(GetC(I_783, "generic", ref _ic814[564])))) {
SetC(P_790, "twist", Add((GetC(P_790, "twist", ref _ic814[565]) is var _t891 && Truthy(_t891) ? _t891 : ((V)(0D))), ((V)(((tw_886 * 0.9) / 40D)))), ref _ic814[566]);
}
OpSetC(P_790, "sq", 0, ((V)((((-0.045) * f_888) + H393(((ToNum(GetC(GetC(SB_884, "wl", ref _ic814[567]), "v", ref _ic814[568])) - f_888) * 0.14), (-0.03), 0.05)))), ref _ic814[569]);
OpSetC(P_790, "lift", 0, ((V)((1.5 * f_888))), ref _ic814[570]);
OpSetC(P_790, "armL", 0, ((V)((18D * f_888))), ref _ic814[571]);
OpSetC(P_790, "armR", 0, ((V)((18D * f_888))), ref _ic814[572]);
}
SetC(I_783, "ed", ((V)(ed_797)), ref _ic814[573]);
OpSetC(P_790, "earL", 0, ((V)(H393((((-ed_797) * 2D) - (ld_798 * 1.3)), (-22D), 22D))), ref _ic814[574]);
OpSetC(P_790, "earR", 0, ((V)(H393(((ed_797 * 2D) - (ld_798 * 1.3)), (-22D), 22D))), ref _ic814[575]);
OpSetC(P_790, "wag", 0, ((V)(H393(((sd_799 * 0.5) - (ed_797 * 3D)), (-30D), 30D))), ref _ic814[576]);
if (Truthy(InvokeC(SOFT_42, "has", ref _mc816[97], GetC(I_783, "key", ref _ic814[577])))) {
V J_892 = default;
V g_893 = default;
V tx_894 = default;
V ty_895 = default;
V M_896 = default;
V lx_897 = default;
double yw_898 = 0;
double spd_899 = 0;
V sg_900 = default;
J_892 = (GetC(I_783, "jel", ref _ic814[578]) is var _t901 && Truthy(_t901) ? _t901 : SetC(I_783, "jel", Lit(ref _sh[13], _ln[13], New(Fol_20, ((V)(0D)), ((V)(7D)), ((V)(0.3))), New(Fol_20, ((V)(0D)), ((V)(8D)), ((V)(0.36)))), ref _ic814[579]));
g_893 = (GetC(st_787, "soft", ref _ic814[580]) is var _t902 && Truthy(_t902) ? _t902 : ((V)(1D)));
tx_894 = Add(Add(Add(Add(GetC(P_790, "x", ref _ic814[581]), ((V)((ToNum(GetC(P_790, "tilt", ref _ic814[582])) * 0.9)))), ((V)((ToNum(GetC(P_790, "turn", ref _ic814[583])) * 5D)))), ((V)((ToNum(GetC(P_790, "bend", ref _ic814[584])) * 0.3)))), GetC(P_790, "lean", ref _ic814[585]));
ty_895 = GetC(P_790, "lift", ref _ic814[586]);
OpSetC(P_790, "bend", 0, ((V)(H393((((ToNum(GetC(GetC(J_892, "x", ref _ic814[587]), "v", ref _ic814[588])) - ToNum(tx_894)) * 2.6) * ToNum(g_893)), (-16D), 16D))), ref _ic814[589]);
OpSetC(P_790, "sq", 0, ((V)(H393((((ToNum(GetC(GetC(J_892, "y", ref _ic814[590]), "v", ref _ic814[591])) - ToNum(ty_895)) * 0.008) * ToNum(g_893)), (-0.06), 0.06))), ref _ic814[592]);
M_896 = (GetC(I_783, "mot", ref _ic814[593]) is var _t903 && Truthy(_t903) ? _t903 : SetC(I_783, "mot", Lit(ref _sh[14], _ln[14], V.Null, ((V)(0D)), ((V)(0D)), New(Fol_20, ((V)(0D)), ((V)(15D)), ((V)(1D))), New(Fol_20, ((V)(0D)), ((V)(15D)), ((V)(1D)))), ref _ic814[594]));
lx_897 = Add(Add(Add(GetC(P_790, "x", ref _ic814[595]), ((V)((ToNum(GetC(P_790, "tilt", ref _ic814[596])) * 0.9)))), GetC(P_790, "lean", ref _ic814[597])), ((V)((ToNum(GetC(P_790, "bend", ref _ic814[598])) * 0.35))));
yw_898 = (ToNum(Add(Add(GetC(P_790, "turn", ref _ic814[599]), GetC(P_790, "hyaw", ref _ic814[600])), GetC(P_790, "twist", ref _ic814[601]))) * 40D);
if ((!GetC(M_896, "lx", ref _ic814[602]).IsNullish && GtN(dt_785, 0.002))) {
InvokeC(GetC(M_896, "vx", ref _ic814[605]), "step", ref _mc816[98], ((V)((((ToNum(lx_897) - ToNum(GetC(M_896, "lx", ref _ic814[603]))) / ToNum(dt_785)) + ((((yw_898 - ToNum(GetC(M_896, "yw", ref _ic814[604]))) * D2R_11) / ToNum(dt_785)) * 4D)))), dt_785);
InvokeC(GetC(M_896, "vy", ref _ic814[608]), "step", ref _mc816[99], ((V)((((-(ToNum(GetC(P_790, "lift", ref _ic814[606])) - ToNum(GetC(M_896, "ly", ref _ic814[607])))) / ToNum(dt_785)) * 0.45))), dt_785);
}
SetC(M_896, "lx", lx_897, ref _ic814[609]);
SetC(M_896, "ly", GetC(P_790, "lift", ref _ic814[610]), ref _ic814[611]);
SetC(M_896, "yw", ((V)(yw_898)), ref _ic814[612]);
spd_899 = Hypot(ToNum(GetC(GetC(M_896, "vx", ref _ic814[613]), "v", ref _ic814[614])), ToNum(GetC(GetC(M_896, "vy", ref _ic814[615]), "v", ref _ic814[616])));
sg_900 = (!GetC(st_787, "stretch", ref _ic814[618]).IsNullish ? GetC(st_787, "stretch", ref _ic814[617]) : ((V)(1D)));
SetC(I_783, "ms", ((spd_899 > 2D) ? Lit(ref _sh[15], _ln[15], ((V)(H393(((spd_899 * 0.0034) * ToNum(sg_900)), 0D, (0.26 * Max(1D, (ToNum(sg_900) * 0.8)))))), ((V)((ToNum(GetC(GetC(M_896, "vx", ref _ic814[619]), "v", ref _ic814[620])) / spd_899))), ((V)((ToNum(GetC(GetC(M_896, "vy", ref _ic814[621]), "v", ref _ic814[622])) / spd_899)))) : V.Null), ref _ic814[623]);
} else {
SetC(I_783, "ms", V.Null, ref _ic814[624]);
}
if (Truthy((GetC(P_790, "sk", ref _ic814[625]) is var _t904 && Truthy(_t904) ? _t904 : GetC(P_790, "dv", ref _ic814[626])))) {
OpSetC(P_790, "lift", 1, Add((GetC(P_790, "sk", ref _ic814[627]) is var _t905 && Truthy(_t905) ? _t905 : ((V)(0D))), ((V)((ToNum((GetC(P_790, "dv", ref _ic814[628]) is var _t906 && Truthy(_t906) ? _t906 : ((V)(0D)))) * 30D)))), ref _ic814[629]);
}
SetC(I_783, "propZ", GetC(st_787, "propZ", ref _ic814[630]), ref _ic814[631]);
if (Truthy(GetC(I_783, "generic", ref _ic814[632]))) {
if (!(Truthy(GetC(I_783, "ready", ref _ic814[633])))) {
return default;
}
InvokeC(I_783, "render", ref _mc816[100], I_783, P_790, now_784);
} else {
Call(render_62, V.Undef, I_783, P_790, now_784);
}
if (Truthy(GetC(I_783, "olDirty", ref _ic814[634]))) {
Call(outline_91, V.Undef, I_783);
}
if (Truthy(GetC(I_783, "olEls", ref _ic814[635]))) {
Call(outlineTick_92, V.Undef, I_783);
}
tt_800 = (ToNum(now_784) - ToNum(GetC(GetC(I_783, "cur", ref _ic814[636]), "t0", ref _ic814[637])));
fx_801 = (GetC(st_787, "fx", ref _ic814[638]) is var _t907 && Truthy(_t907) ? _t907 : GetK(FX_61, GetC(GetC(I_783, "cur", ref _ic814[639]), "name", ref _ic814[640])));
pr_802 = (Truthy(GetC(st_787, "prop", ref _ic814[642])) ? InvokeC(st_787, "prop", ref _mc816[101], I_783, ((V)(tt_800))) : (Truthy(GetC(I_783, "propFn", ref _ic814[641])) ? InvokeC(I_783, "propFn", ref _mc816[102], I_783, now_784) : ((V)(""))));
if (Truthy((pr_802 is var _t908 && Truthy(_t908) ? _t908 : GetC(I_783, "propOn", ref _ic814[643])))) {
SetC(GetC(GetC(I_783, "pg", ref _ic814[644]), "prop", ref _ic814[645]), "innerHTML", pr_802, ref _ic814[646]);
SetC(I_783, "propOn", (!(!(Truthy(pr_802))) ? V.True : V.False), ref _ic814[647]);
}
SetC(GetC(I_783, "fxG", ref _ic814[648]), "innerHTML", Add(Add(Add(Add(Call(drawParts_52, V.Undef, I_783, dt_785), (Truthy(fx_801) ? Call(fx_801, V.Undef, I_783, ((V)(tt_800))) : ((V)("")))), Call(water_57, V.Undef, I_783, P_790, now_784)), Call(dustBath_56, V.Undef, I_783, P_790, now_784)), Call(whipFx_60, V.Undef, I_783, P_790)), ref _ic814[649]);
return default;
}, 3, "tick", false);
whipFx_60 = Fn((V _self909, int _argc910, V I_916, V P_917, V _a914, V _a915, V[] _rest911) => {
MC[] _mc929 = _mc;
IC[] _ic920 = _ic;
double s_918 = 0;
V R_919 = default;
if (_self909.IsNullish) _self909 = GlobalV;
s_918 = H393(ToNum((((V)(ToNum(GetC(P_917, "sblur", ref _ic920[650])))) is var _t921 && Truthy(_t921) ? _t921 : ((V)(0D)))), 0D, 1.5);
R_919 = (GetC(I_916, "root", ref _ic920[651]) is var _t922 && Truthy(_t922) ? _t922 : GetC(I_916, "art", ref _ic920[652]));
if (!(Truthy(R_919))) {
return ((V)(""));
}
if (((s_918 > 0.02) && !(Truthy(GetC(I_916, "mbW", ref _ic920[653]))))) {
V svg_923 = default;
V NS_924 = default;
V df_925 = default;
V f_926 = default;
V b_927 = default;
V W_928 = default;
svg_923 = GetC(R_919, "ownerSVGElement", ref _ic920[654]);
NS_924 = ((V)("http://www.w3.org/2000/svg"));
df_925 = (InvokeC(svg_923, "querySelector", ref _mc929[103], ((V)("defs"))) is var _t930 && Truthy(_t930) ? _t930 : InvokeC(svg_923, "insertBefore", ref _mc929[105], InvokeC(GV("document", ref _ic920[655]), "createElementNS", ref _mc929[104], NS_924, ((V)("defs"))), GetC(svg_923, "firstChild", ref _ic920[656])));
f_926 = InvokeC(GV("document", ref _ic920[657]), "createElementNS", ref _mc929[106], NS_924, ((V)("filter")));
b_927 = InvokeC(GV("document", ref _ic920[658]), "createElementNS", ref _mc929[107], NS_924, ((V)("feGaussianBlur")));
W_928 = InvokeC(GV("document", ref _ic920[659]), "createElementNS", ref _mc929[108], NS_924, ((V)("g")));
InvokeC(f_926, "setAttribute", ref _mc929[109], ((V)("id")), ((V)(JsStrBuf.Begin().S("mbl").V(GetC(I_916, "u", ref _ic920[660])).End())));
InvokeC(f_926, "setAttribute", ref _mc929[110], ((V)("x")), ((V)("-40%")));
InvokeC(f_926, "setAttribute", ref _mc929[111], ((V)("y")), ((V)("-10%")));
InvokeC(f_926, "setAttribute", ref _mc929[112], ((V)("width")), ((V)("180%")));
InvokeC(f_926, "setAttribute", ref _mc929[113], ((V)("height")), ((V)("120%")));
InvokeC(b_927, "setAttribute", ref _mc929[114], ((V)("in")), ((V)("SourceGraphic")));
InvokeC(b_927, "setAttribute", ref _mc929[115], ((V)("stdDeviation")), ((V)("0 0")));
InvokeC(f_926, "appendChild", ref _mc929[116], b_927);
InvokeC(df_925, "appendChild", ref _mc929[117], f_926);
InvokeC(GetC(R_919, "parentNode", ref _ic920[661]), "insertBefore", ref _mc929[118], W_928, R_919);
InvokeC(W_928, "appendChild", ref _mc929[119], R_919);
SetC(I_916, "mbW", W_928, ref _ic920[662]);
SetC(I_916, "mbF", b_927, ref _ic920[663]);
}
if (!(Truthy(GetC(I_916, "mbW", ref _ic920[664])))) {
return ((V)(""));
}
if ((s_918 <= 0.02)) {
if (Truthy(GetC(I_916, "mbOn", ref _ic920[665]))) {
InvokeC(GetC(I_916, "mbW", ref _ic920[666]), "removeAttribute", ref _mc929[120], ((V)("filter")));
SetC(I_916, "mbOn", (false ? V.True : V.False), ref _ic920[667]);
}
return ((V)(""));
}
InvokeC(GetC(I_916, "mbF", ref _ic920[668]), "setAttribute", ref _mc929[121], ((V)("stdDeviation")), ((V)(JsStrBuf.Begin().N(H397((s_918 * 3.4))).S(" 0").End())));
if (!(Truthy(GetC(I_916, "mbOn", ref _ic920[669])))) {
InvokeC(GetC(I_916, "mbW", ref _ic920[671]), "setAttribute", ref _mc929[122], ((V)("filter")), ((V)(JsStrBuf.Begin().S("url(#mbl").V(GetC(I_916, "u", ref _ic920[670])).S(")").End())));
SetC(I_916, "mbOn", (true ? V.True : V.False), ref _ic920[672]);
}
return ((V)(""));
return default;
}, 2, "whipFx", false);
render_62 = Fn((V _self931, int _argc932, V I_938, V P_939, V now_940, V _a937, V[] _rest933) => {
MC[] _mc1255 = _mc;
IC[] _ic1024 = _ic;
V D_941 = default;
V R_942 = default;
V E_943 = default;
V G_944 = default;
double Hh_945 = 0;
V HX_946 = default;
V HY_947 = default;
V HR_948 = default;
V SR_949 = default;
V HRY_950 = default;
V SRY_951 = default;
double KY_952 = 0;
V NX_953 = default;
V NY_954 = default;
double yb_955 = 0;
double yh_956 = 0;
double ya_957 = 0;
double cya_958 = 0;
double sya_959 = 0;
double ph_960 = 0;
double cyb_961 = 0;
double syb_962 = 0;
double cyh_963 = 0;
double syh_964 = 0;
double cp_965 = 0;
double sp_966 = 0;
double bnd_967 = 0;
double HN_968 = 0;
V MS_969 = default;
V MAx_970 = default;
double MAy_971 = 0;
double sq_972 = 0;
double sy_973 = 0;
double tr_974 = 0;
double ct_975 = 0;
double stt_976 = 0;
V dn_977 = default;
V glob_978 = default;
V hs_979 = default;
double hr_980 = 0;
double chr_981 = 0;
double shr_982 = 0;
double hyo_983 = 0;
V headT_984 = default;
V sz_985 = default;
V sph_986 = default;
V sphZ_987 = default;
V face_988 = default;
V face0_989 = default;
V wrapF_990 = default;
V vis_991 = default;
V zc_992 = default;
double yw_993 = 0;
double hY_994 = 0;
double hw_995 = 0;
double HP_996 = 0;
V hugF_997 = default;
V byw_998 = default;
V bywZ_999 = default;
V set_1000 = default;
double pf_1001 = 0;
V hF_1002 = default;
V skD_1003 = default;
double rd_1004 = 0;
double gr_1005 = 0;
V keys_1006 = default;
V MZ_1007 = default;
V NS0_1008 = default;
double sm_1009 = 0;
V decal_1010 = default;
V CK_1011 = default;
double ox_1012 = 0;
double oy_1013 = 0;
double ws_1014 = 0;
double h_1015 = 0;
double qz_1016 = 0;
double cr_1017 = 0;
double ty_1018 = 0;
double wk_1019 = 0;
V wFold_1020 = default;
double gl_1021 = 0;
V order_1022 = default;
V os_1023 = default;
if (_self931.IsNullish) _self931 = GlobalV;
D_941 = GetC(I_938, "D", ref _ic1024[673]);
R_942 = GetC(I_938, "RG", ref _ic1024[674]);
E_943 = GetC(I_938, "E", ref _ic1024[675]);
G_944 = GetC(D_941, "G", ref _ic1024[676]);
Hh_945 = (ToNum(G_944) - ToNum(GetC(D_941, "top", ref _ic1024[677])));
{ V _t1025 = GetC(D_941, "head", ref _ic1024[678]);
{ V _t1026 = ListOf(_t1025);
{ V _t1027 = GetIdx(_t1026, 0D);
HX_946 = _t1027; }
{ V _t1028 = GetIdx(_t1026, 1D);
HY_947 = _t1028; }
{ V _t1029 = GetIdx(_t1026, 2D);
HR_948 = _t1029; }
} }
SR_949 = Add(HR_948, ((V)(0.5)));
HRY_950 = (GetI(GetC(D_941, "head", ref _ic1024[679]), 3) is var _t1030 && Truthy(_t1030) ? _t1030 : HR_948);
SRY_951 = Add(HRY_950, ((V)(0.5)));
KY_952 = (ToNum(SRY_951) / ToNum(SR_949));
{ V _t1031 = GetC(D_941, "neck", ref _ic1024[680]);
{ V _t1032 = ListOf(_t1031);
{ V _t1033 = GetIdx(_t1032, 0D);
NX_953 = _t1033; }
{ V _t1034 = GetIdx(_t1032, 1D);
NY_954 = _t1034; }
} }
yb_955 = (ToNum(Add(GetC(P_939, "spin", ref _ic1024[681]), ((V)((ToNum(GetC(P_939, "turn", ref _ic1024[682])) * 40D))))) * D2R_11);
yh_956 = (yb_955 + ((ToNum(Add((GetC(P_939, "hyaw", ref _ic1024[683]) is var _t1035 && Truthy(_t1035) ? _t1035 : ((V)(0D))), (GetC(P_939, "twist", ref _ic1024[684]) is var _t1036 && Truthy(_t1036) ? _t1036 : ((V)(0D))))) * 40D) * D2R_11));
ya_957 = (yb_955 + ((ToNum((GetC(P_939, "twist", ref _ic1024[685]) is var _t1037 && Truthy(_t1037) ? _t1037 : ((V)(0D)))) * 24D) * D2R_11));
cya_958 = FdLibm.Cos(ya_957);
sya_959 = FdLibm.Sin(ya_957);
ph_960 = ((ToNum(GetC(P_939, "pitch", ref _ic1024[686])) * 22D) * D2R_11);
cyb_961 = FdLibm.Cos(yb_955);
syb_962 = FdLibm.Sin(yb_955);
cyh_963 = FdLibm.Cos(yh_956);
syh_964 = FdLibm.Sin(yh_956);
cp_965 = FdLibm.Cos(ph_960);
sp_966 = FdLibm.Sin(ph_960);
bnd_967 = (H393(ToNum((GetC(P_939, "bend", ref _ic1024[687]) is var _t1038 && Truthy(_t1038) ? _t1038 : ((V)(0D)))), (-32D), 32D) * D2R_11);
HN_968 = Max(8D, ((ToNum(G_944) - ToNum(GetI(GetC(D_941, "neck", ref _ic1024[688]), 1))) + 2D));
MS_969 = (Truthy((GetC(I_938, "ms", ref _ic1024[690]) is var _t1039 && !Truthy(_t1039) ? _t1039 : (GtN(GetC(GetC(I_938, "ms", ref _ic1024[691]), "s", ref _ic1024[692]), 0.004) ? V.True : V.False))) ? GetC(I_938, "ms", ref _ic1024[689]) : V.Null);
MAx_970 = Add(((V)(50D)), GetC(P_939, "x", ref _ic1024[693]));
MAy_971 = ((ToNum(G_944) - ToNum(GetC(P_939, "lift", ref _ic1024[694]))) - ((ToNum(G_944) - ToNum(GetI(GetC(D_941, "head", ref _ic1024[695]), 1))) * (1D - H393(ToNum(GetC(P_939, "sq", ref _ic1024[696])), (-0.25), 0.45))));
sq_972 = H393(ToNum(GetC(P_939, "sq", ref _ic1024[697])), (-0.25), 0.45);
sy_973 = (1D - sq_972);
tr_974 = (ToNum(GetC(P_939, "tilt", ref _ic1024[698])) * D2R_11);
ct_975 = FdLibm.Cos(tr_974);
stt_976 = FdLibm.Sin(tr_974);
dn_977 = (Truthy((GetC(I_938, "dent", ref _ic1024[700]) is var _t1040 && !Truthy(_t1040) ? _t1040 : (GtN(GetC(GetC(I_938, "dent", ref _ic1024[701]), "a", ref _ic1024[702]), 0.01) ? V.True : V.False))) ? GetC(I_938, "dent", ref _ic1024[699]) : V.Null);
glob_978 = FnTup((V _arrowThis1049, int _argc1041, V x_1047, V y_1048, V _a1045, V _a1046, V[] _rest1042) => {
IC[] _ic1061 = _ic;
double u_1050 = 0;
double kx_1051 = 0;
double X0_1052 = 0;
double h_1053 = 0;
double X_1054 = 0;
double Y_1055 = 0;
V gx_1056 = default;
double gy_1057 = 0;
if (Truthy(dn_977)) {
double ddx_1058 = 0;
double ddy_1059 = 0;
double g_1060 = 0;
ddx_1058 = (ToNum(x_1047) - ToNum(GetC(dn_977, "x", ref _ic1061[703])));
ddy_1059 = (ToNum(y_1048) - ToNum(GetC(dn_977, "y", ref _ic1061[704])));
g_1060 = FdLibm.Exp(((-((ddx_1058 * ddx_1058) + (ddy_1059 * ddy_1059))) / 90D));
if ((g_1060 > 0.01)) {
double vx_1062 = 0;
double vy_1063 = 0;
V L_1064 = default;
vx_1062 = (50D - ToNum(GetC(dn_977, "x", ref _ic1061[705])));
vy_1063 = (60D - ToNum(GetC(dn_977, "y", ref _ic1061[706])));
L_1064 = (((V)(Hypot(vx_1062, vy_1063))) is var _t1065 && Truthy(_t1065) ? _t1065 : ((V)(1D)));
x_1047 = Add(x_1047, ((V)(((((vx_1062 / ToNum(L_1064)) * ToNum(GetC(dn_977, "a", ref _ic1061[707]))) * 4.5) * g_1060))));
y_1048 = Add(y_1048, ((V)(((((vy_1063 / ToNum(L_1064)) * ToNum(GetC(dn_977, "a", ref _ic1061[708]))) * 4.5) * g_1060))));
}
}
u_1050 = H393(((ToNum(G_944) - ToNum(y_1048)) / Hh_945), 0D, 1D);
kx_1051 = (1D + (sq_972 * (0.45 + (((0.6 * 4D) * u_1050) * (1D - u_1050)))));
X0_1052 = (((ToNum(x_1047) - 50D) * kx_1051) + (ToNum(GetC(P_939, "lean", ref _ic1061[709])) * Pow(u_1050, 1.5)));
h_1053 = ((ToNum(G_944) - ToNum(y_1048)) * sy_973);
X_1054 = X0_1052;
Y_1055 = (-h_1053);
if (NumTruthy(bnd_967)) {
double hn_1066 = 0;
double c_1067 = 0;
hn_1066 = (HN_968 * sy_973);
c_1067 = (bnd_967 / hn_1066);
if ((h_1053 <= hn_1066)) {
double a_1068 = 0;
a_1068 = (c_1067 * h_1053);
X_1054 = (((1D - FdLibm.Cos(a_1068)) / c_1067) + (X0_1052 * FdLibm.Cos(a_1068)));
Y_1055 = (-((FdLibm.Sin(a_1068) / c_1067) - (X0_1052 * FdLibm.Sin(a_1068))));
} else {
double dh_1069 = 0;
double cb_1070 = 0;
double sb_1071 = 0;
dh_1069 = (h_1053 - hn_1066);
cb_1070 = FdLibm.Cos(bnd_967);
sb_1071 = FdLibm.Sin(bnd_967);
X_1054 = ((((1D - cb_1070) / c_1067) + (X0_1052 * cb_1070)) + (dh_1069 * sb_1071));
Y_1055 = (-(((sb_1071 / c_1067) - (X0_1052 * sb_1071)) + (dh_1069 * cb_1070)));
}
}
gx_1056 = Add(((V)(((50D + (X_1054 * ct_975)) - (Y_1055 * stt_976)))), GetC(P_939, "x", ref _ic1061[710]));
gy_1057 = (ToNum(Add(Add(G_944, ((V)((X_1054 * stt_976)))), ((V)((Y_1055 * ct_975))))) - ToNum(GetC(P_939, "lift", ref _ic1061[711])));
if (Truthy(MS_969)) {
double w_1072 = 0;
double k_1073 = 0;
double dx_1074 = 0;
double dy_1075 = 0;
double al_1076 = 0;
double pe_1077 = 0;
w_1072 = H391((u_1050 * 1.5));
k_1073 = (1D + (ToNum(GetC(MS_969, "s", ref _ic1061[712])) * w_1072));
dx_1074 = (ToNum(gx_1056) - ToNum(MAx_970));
dy_1075 = (gy_1057 - MAy_971);
al_1076 = (((dx_1074 * ToNum(GetC(MS_969, "c", ref _ic1061[713]))) + (dy_1075 * ToNum(GetC(MS_969, "n", ref _ic1061[714])))) * k_1073);
pe_1077 = ((((-dx_1074) * ToNum(GetC(MS_969, "n", ref _ic1061[715]))) + (dy_1075 * ToNum(GetC(MS_969, "c", ref _ic1061[716])))) / k_1073);
gx_1056 = ((V)((ToNum(Add(MAx_970, ((V)((al_1076 * ToNum(GetC(MS_969, "c", ref _ic1061[717]))))))) - (pe_1077 * ToNum(GetC(MS_969, "n", ref _ic1061[718]))))));
gy_1057 = ((MAy_971 + (al_1076 * ToNum(GetC(MS_969, "n", ref _ic1061[719])))) + (pe_1077 * ToNum(GetC(MS_969, "c", ref _ic1061[720]))));
}
return new Tup(gx_1056, ((V)(gy_1057)));
return default;
}, 2, "", true);
hs_979 = GetC(I_938, "hs", ref _ic1024[721]);
hr_980 = (ToNum(GetC(P_939, "htilt", ref _ic1024[722])) * D2R_11);
chr_981 = FdLibm.Cos(hr_980);
shr_982 = FdLibm.Sin(hr_980);
hyo_983 = ((-ToNum(GetC(P_939, "pitch", ref _ic1024[723]))) * 1.1);
headT_984 = FnTup((V _arrowThis1086, int _argc1078, V x_1084, V y_1085, V _a1082, V _a1083, V[] _rest1079) => {
double dx_1087 = 0;
double dy_1088 = 0;
x_1084 = ((V)((50D + ((ToNum(x_1084) - 50D) * (1D + (ToNum(hs_979) * 0.6))))));
y_1085 = ((V)(((ToNum(NY_954) - ((ToNum(NY_954) - ToNum(y_1085)) * (1D - ToNum(hs_979)))) + hyo_983)));
dx_1087 = (ToNum(x_1084) - ToNum(NX_953));
dy_1088 = (ToNum(y_1085) - ToNum(NY_954));
return CallT(glob_978, V.Undef, ((V)((ToNum(Add(NX_953, ((V)((dx_1087 * chr_981))))) - (dy_1088 * shr_982)))), Add(Add(NY_954, ((V)((dx_1087 * shr_982)))), ((V)((dy_1088 * chr_981)))));
return default;
}, 2, "", true);
sz_985 = Fn((V _arrowThis1098, int _argc1089, V dx_1095, V dy_1096, V zm_1097, V _a1094, V[] _rest1090) => {
double q_1099 = 0;
double z_1100 = 0;
if (string.Equals(Typeof(zm_1097), "number")) {
return zm_1097;
}
q_1099 = ((1D - ((ToNum(dx_1095) / ToNum(SR_949)) * (ToNum(dx_1095) / ToNum(SR_949)))) - ((ToNum(dy_1096) / ToNum(SRY_951)) * (ToNum(dy_1096) / ToNum(SRY_951))));
z_1100 = ((q_1099 > 0D) ? (ToNum(SR_949) * System.Math.Sqrt(q_1099)) : 0D);
return ((V)((SEqS(zm_1097, "b") ? (-z_1100) : z_1100)));
return default;
}, 3, "", true);
sph_986 = FnTup((V _arrowThis1110, int _argc1101, V x_1107, V y_1108, V zm_1109, V _a1106, V[] _rest1102) => {
double dx_1111 = 0;
double dy_1112 = 0;
V z_1113 = default;
double x1_1114 = 0;
double z1_1115 = 0;
double X_1116 = 0;
double Y_1117 = 0;
dx_1111 = (ToNum(x_1107) - ToNum(HX_946));
dy_1112 = (ToNum(y_1108) - ToNum(HY_947));
z_1113 = Call(sz_985, V.Undef, ((V)(dx_1111)), ((V)(dy_1112)), zm_1109);
x1_1114 = ((dx_1111 * cyh_963) + (ToNum(z_1113) * syh_964));
z1_1115 = (((-dx_1111) * syh_964) + (ToNum(z_1113) * cyh_963));
X_1116 = x1_1114;
Y_1117 = ((dy_1112 * cp_965) - ((z1_1115 * sp_966) * KY_952));
if ((SEq(zm_1109, V.Undef) && ((((dy_1112 * sp_966) / KY_952) + (z1_1115 * cp_965)) < 0D))) {
V nr_1118 = default;
nr_1118 = (((V)(Hypot((X_1116 / ToNum(SR_949)), (Y_1117 / ToNum(SRY_951))))) is var _t1119 && Truthy(_t1119) ? _t1119 : ((V)(1D)));
X_1116 = (X_1116 / ToNum(nr_1118));
Y_1117 = (Y_1117 / ToNum(nr_1118));
}
return CallT(headT_984, V.Undef, Add(HX_946, ((V)(X_1116))), Add(HY_947, ((V)(Y_1117))));
return default;
}, 3, "", true);
sphZ_987 = Fn((V _arrowThis1129, int _argc1120, V x_1126, V y_1127, V zm_1128, V _a1125, V[] _rest1121) => {
double dx_1130 = 0;
double dy_1131 = 0;
V z_1132 = default;
double z1_1133 = 0;
dx_1130 = (ToNum(x_1126) - ToNum(HX_946));
dy_1131 = (ToNum(y_1127) - ToNum(HY_947));
z_1132 = Call(sz_985, V.Undef, ((V)(dx_1130)), ((V)(dy_1131)), zm_1128);
z1_1133 = (((-dx_1130) * syh_964) + (ToNum(z_1132) * cyh_963));
return ((V)((((dy_1131 * sp_966) / KY_952) + (z1_1133 * cp_965))));
return default;
}, 3, "", true);
face_988 = FnTup((V _arrowThis1142, int _argc1134, V x_1140, V y_1141, V _a1138, V _a1139, V[] _rest1135) => {
return CallT(sph_986, V.Undef, x_1140, y_1141);
}, 2, "", true);
face0_989 = face_988;
wrapF_990 = FnTup((V _arrowThis1151, int _argc1143, V x_1149, V y_1150, V _a1147, V _a1148, V[] _rest1144) => {
double dx_1152 = 0;
double dy_1153 = 0;
double q_1154 = 0;
double w_1155 = 0;
Tup a_1156 = default;
Tup b_1157 = default;
dx_1152 = (ToNum(x_1149) - ToNum(HX_946));
dy_1153 = (ToNum(y_1150) - ToNum(HY_947));
q_1154 = ((1D - ((dx_1152 / ToNum(SR_949)) * (dx_1152 / ToNum(SR_949)))) - ((dy_1153 / ToNum(SRY_951)) * (dy_1153 / ToNum(SRY_951))));
w_1155 = H391(((q_1154 - 0.04) / 0.32));
if ((w_1155 >= 1D)) {
return CallT(sph_986, V.Undef, x_1149, y_1150);
}
a_1156 = CallT(sph_986, V.Undef, x_1149, y_1150);
b_1157 = CallT(headT_984, V.Undef, x_1149, y_1150);
return new Tup(Add(b_1157.Get(0), ((V)(((ToNum(a_1156.Get(0)) - ToNum(b_1157.Get(0))) * w_1155)))), Add(b_1157.Get(1), ((V)(((ToNum(a_1156.Get(1)) - ToNum(b_1157.Get(1))) * w_1155)))));
return default;
}, 2, "", true);
vis_991 = Fn((V _arrowThis1165, int _argc1158, V z_1164, V _a1161, V _a1162, V _a1163, V[] _rest1159) => {
return ((V)(H391(((ToNum(z_1164) - 1.5) / 6D))));
}, 1, "", true);
zc_992 = Fn((V _arrowThis1175, int _argc1166, V x_1172, V y_1173, V zm_1174, V _a1171, V[] _rest1167) => {
return ((V)(H1176(ToNum(Call(sphZ_987, V.Undef, x_1172, y_1173, zm_1174)))));
}, 3, "", true);
yw_993 = (((((yh_956 / D2R_11) % 360D) + 540D) % 360D) - 180D);
hY_994 = (H393(yw_993, (-85D), 85D) * D2R_11);
hw_995 = (1D - H391(((System.Math.Abs(yw_993) - 45D) / 40D)));
HP_996 = (System.Math.PI / 2D);
hugF_997 = FnTup((V _arrowThis1185, int _argc1177, V x_1183, V y_1184, V _a1181, V _a1182, V[] _rest1178) => {
double dx_1186 = 0;
double dy_1187 = 0;
V z_1188 = default;
double r_1189 = 0;
double th_1190 = 0;
double t2_1191 = 0;
double z1_1192 = 0;
V b_1193 = default;
Tup a_1194 = default;
dx_1186 = (ToNum(x_1183) - ToNum(HX_946));
dy_1187 = (ToNum(y_1184) - ToNum(HY_947));
z_1188 = Call(sz_985, V.Undef, ((V)(dx_1186)), ((V)(dy_1187)));
r_1189 = Hypot(dx_1186, ToNum(z_1188));
th_1190 = FdLibm.Atan2(dx_1186, ToNum(z_1188));
t2_1191 = ((th_1190 < 0D) ? ((-HP_996) + (((th_1190 + HP_996) * (HP_996 + hY_994)) / HP_996)) : (hY_994 + ((th_1190 * (HP_996 - hY_994)) / HP_996)));
z1_1192 = (r_1189 * FdLibm.Cos(t2_1191));
b_1193 = Call(headT_984, V.Undef, Add(HX_946, ((V)((r_1189 * FdLibm.Sin(t2_1191))))), ((V)((ToNum(Add(HY_947, ((V)((dy_1187 * cp_965))))) - ((z1_1192 * sp_966) * KY_952)))));
if ((hw_995 >= 1D)) {
return Tup.Of(b_1193);
}
a_1194 = CallT(wrapF_990, V.Undef, x_1183, y_1184);
return new Tup(Add(a_1194.Get(0), ((V)(((ToNum(GetI(b_1193, 0)) - ToNum(a_1194.Get(0))) * hw_995)))), Add(a_1194.Get(1), ((V)(((ToNum(GetI(b_1193, 1)) - ToNum(a_1194.Get(1))) * hw_995)))));
return default;
}, 2, "", true);
byw_998 = FnTup((V _arrowThis1204, int _argc1195, V x_1201, V y_1202, V z_1203, V _a1200, V[] _rest1196) => {
return CallT(glob_978, V.Undef, ((V)(((50D + ((ToNum(x_1201) - 50D) * cyb_961)) + (ToNum(z_1203) * syb_962)))), y_1202);
}, 3, "", true);
bywZ_999 = Fn((V _arrowThis1213, int _argc1205, V x_1211, V z_1212, V _a1209, V _a1210, V[] _rest1206) => {
return ((V)((((-(ToNum(x_1211) - 50D)) * syb_962) + (ToNum(z_1212) * cyb_961))));
}, 2, "", true);
set_1000 = Fn((V _arrowThis1223, int _argc1214, V e_1220, V a_1221, V v_1222, V _a1219, V[] _rest1215) => {
MC[] _mc1224 = _mc;
return InvokeC(e_1220, "setAttribute", ref _mc1224[123], a_1221, v_1222);
}, 3, "", true);
if (Truthy(GetC(D_941, "body3", ref _ic1024[724]))) {
V B3_1225 = default;
V bx_1226 = default;
V by_1227 = default;
V bz_1228 = default;
V brx_1229 = default;
V bry_1230 = default;
V brz_1231 = default;
double t3_1232 = 0;
double c3_1233 = 0;
double s3_1234 = 0;
B3_1225 = GetC(D_941, "body3", ref _ic1024[725]);
{ V _t1235 = GetC(B3_1225, "c", ref _ic1024[726]);
{ V _t1236 = ListOf(_t1235);
{ V _t1237 = GetIdx(_t1236, 0D);
bx_1226 = _t1237; }
{ V _t1238 = GetIdx(_t1236, 1D);
by_1227 = _t1238; }
{ V _t1239 = GetIdx(_t1236, 2D);
bz_1228 = _t1239; }
} }
{ V _t1240 = GetC(B3_1225, "r", ref _ic1024[727]);
{ V _t1241 = ListOf(_t1240);
{ V _t1242 = GetIdx(_t1241, 0D);
brx_1229 = _t1242; }
{ V _t1243 = GetIdx(_t1241, 1D);
bry_1230 = _t1243; }
{ V _t1244 = GetIdx(_t1241, 2D);
brz_1231 = _t1244; }
} }
t3_1232 = (ToNum((GetC(B3_1225, "tilt", ref _ic1024[728]) is var _t1245 && Truthy(_t1245) ? _t1245 : ((V)(0D)))) * D2R_11);
c3_1233 = FdLibm.Cos(t3_1232);
s3_1234 = FdLibm.Sin(t3_1232);
Call(set_1000, V.Undef, GetC(E_943, "body", ref _ic1024[729]), ((V)("d")), Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, ((V)(((50D + ((ToNum(bx_1226) - 50D) * cyb_961)) + (ToNum(bz_1228) * syb_962)))), by_1227, Arr(Arr(((V)((ToNum(brx_1229) * cyb_961))), ((V)(0D))), Arr(((V)(((ToNum(bry_1230) * s3_1234) * syb_962))), ((V)((ToNum(bry_1230) * c3_1233)))), Arr(((V)(((ToNum(brz_1231) * c3_1233) * syb_962))), ((V)(((-ToNum(brz_1231)) * s3_1234)))))), glob_978));
} else {
if (Truthy(GetC(I_938, "furB", ref _ic1024[730]))) {
Call(set_1000, V.Undef, GetC(E_943, "body", ref _ic1024[731]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(furPts_24, V.Undef, GetC(I_938, "furB", ref _ic1024[732]), ((V)(yb_955))), "map", ref _mc1255[124], Fn((V _arrowThis1253, int _argc1246, V p_1252, V _a1249, V _a1250, V _a1251, V[] _rest1247) => {
Tup q_1254 = default;
q_1254 = CallT(glob_978, V.Undef, GetI(p_1252, 0), GetI(p_1252, 1));
return ((V)(JsStrBuf.Begin().N(H397(ToNum(q_1254.Get(0)))).S(" ").N(H397(ToNum(q_1254.Get(1)))).End()));
return default;
}, 1, "", true)), "join", ref _mc1255[125], ((V)("L")))).S("Z").End())));
} else {
Call(set_1000, V.Undef, GetC(E_943, "body", ref _ic1024[733]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_942, "body", ref _ic1024[734]), glob_978));
}
}
if (Truthy(GetC(E_943, "lumps", ref _ic1024[735]))) {
double dB_1256 = 0;
dB_1256 = (ToNum((Truthy(GetC(D_941, "body3", ref _ic1024[738])) ? GetI(GetC(GetC(D_941, "body3", ref _ic1024[736]), "c", ref _ic1024[737]), 2) : ((V)(0D)))) * cyb_961);
InvokeC(GetC(D_941, "lumps", ref _ic1024[748]), "forEach", ref _mc1255[127], Fn((V _arrowThis1265, int _argc1257, V L_1263, V i_1264, V _a1261, V _a1262, V[] _rest1258) => {
MC[] _mc1285 = _mc;
IC[] _ic1275 = _ic;
V lx_1266 = default;
V ly_1267 = default;
V lz_1268 = default;
V lrx_1269 = default;
V lry_1270 = default;
V lrz_1271 = default;
V el_1272 = default;
V fr_1273 = default;
{ V _t1274 = GetC(L_1263, "c", ref _ic1275[739]);
{ V _t1276 = ListOf(_t1274);
{ V _t1277 = GetIdx(_t1276, 0D);
lx_1266 = _t1277; }
{ V _t1278 = GetIdx(_t1276, 1D);
ly_1267 = _t1278; }
{ V _t1279 = GetIdx(_t1276, 2D);
lz_1268 = _t1279; }
} }
{ V _t1280 = GetC(L_1263, "r", ref _ic1275[740]);
{ V _t1281 = ListOf(_t1280);
{ V _t1282 = GetIdx(_t1281, 0D);
lrx_1269 = _t1282; }
{ V _t1283 = GetIdx(_t1281, 1D);
lry_1270 = _t1283; }
{ V _t1284 = GetIdx(_t1281, 2D);
lrz_1271 = _t1284; }
} }
el_1272 = GetK(GetC(E_943, "lumps", ref _ic1275[741]), i_1264);
fr_1273 = (((((-(ToNum(lx_1266) - 50D)) * syb_962) + (ToNum(lz_1268) * cyb_961)) > dB_1256) ? V.True : V.False);
Call(set_1000, V.Undef, el_1272, ((V)("d")), Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, ((V)(((50D + ((ToNum(lx_1266) - 50D) * cyb_961)) + (ToNum(lz_1268) * syb_962)))), ly_1267, Arr(Arr(((V)((ToNum(lrx_1269) * cyb_961))), ((V)(0D))), Arr(((V)(0D)), lry_1270), Arr(((V)((ToNum(lrz_1271) * syb_962))), ((V)(0D))))), glob_978));
if (!SEq(fr_1273, GetC(el_1272, "__fr", ref _ic1275[742]))) {
SetC(el_1272, "__fr", fr_1273, ref _ic1275[743]);
InvokeC(GetC(el_1272, "parentNode", ref _ic1275[747]), "insertBefore", ref _mc1285[126], el_1272, (Truthy(fr_1273) ? GetC(GetC(E_943, "body", ref _ic1275[744]), "nextSibling", ref _ic1275[745]) : GetC(E_943, "body", ref _ic1275[746])));
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(E_943, "neck3", ref _ic1024[749]))) {
V N3_1286 = default;
V nx_1287 = default;
V ny_1288 = default;
V nz_1289 = default;
V nrx_1290 = default;
V nry_1291 = default;
V nrz_1292 = default;
N3_1286 = GetC(D_941, "neck3", ref _ic1024[750]);
{ V _t1293 = GetC(N3_1286, "c", ref _ic1024[751]);
{ V _t1294 = ListOf(_t1293);
{ V _t1295 = GetIdx(_t1294, 0D);
nx_1287 = _t1295; }
{ V _t1296 = GetIdx(_t1294, 1D);
ny_1288 = _t1296; }
{ V _t1297 = GetIdx(_t1294, 2D);
nz_1289 = _t1297; }
} }
{ V _t1298 = GetC(N3_1286, "r", ref _ic1024[752]);
{ V _t1299 = ListOf(_t1298);
{ V _t1300 = GetIdx(_t1299, 0D);
nrx_1290 = _t1300; }
{ V _t1301 = GetIdx(_t1299, 1D);
nry_1291 = _t1301; }
{ V _t1302 = GetIdx(_t1299, 2D);
nrz_1292 = _t1302; }
} }
Call(set_1000, V.Undef, GetC(E_943, "neck3", ref _ic1024[753]), ((V)("d")), Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, ((V)(((50D + ((ToNum(nx_1287) - 50D) * cyb_961)) + (ToNum(nz_1289) * syb_962)))), ny_1288, Arr(Arr(((V)((ToNum(nrx_1290) * cyb_961))), ((V)(0D))), Arr(((V)(0D)), nry_1291), Arr(((V)((ToNum(nrz_1292) * syb_962))), ((V)(0D))))), glob_978));
}
pf_1001 = H393(ToNum(GetC(P_939, "puff", ref _ic1024[754])), (-0.5), 1.2);
hF_1002 = (NumTruthy(pf_1001) ? FnTup((V _arrowThis1311, int _argc1303, V x_1309, V y_1310, V _a1307, V _a1308, V[] _rest1304) => {
double dy_1312 = 0;
double g_1313 = 0;
dy_1312 = (ToNum(y_1310) - 58D);
g_1313 = FdLibm.Exp((((-dy_1312) * dy_1312) / 80D));
return CallT(headT_984, V.Undef, Add(x_1309, ((V)((((((LtN(x_1309, 50D) ? (-1D) : 1D) * pf_1001) * 3.2) * g_1313) * H393((System.Math.Abs((ToNum(x_1309) - 50D)) / 20D), 0D, 1D))))), y_1310);
return default;
}, 2, "", true) : headT_984);
skD_1003 = (Truthy(GetC(I_938, "furH", ref _ic1024[757])) ? ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(furPts_24, V.Undef, GetC(I_938, "furH", ref _ic1024[755]), ((V)(yh_956))), "map", ref _mc1255[128], Fn((V _arrowThis1321, int _argc1314, V p_1320, V _a1317, V _a1318, V _a1319, V[] _rest1315) => {
Tup q_1322 = default;
q_1322 = CallT(hF_1002, V.Undef, GetI(p_1320, 0), GetI(p_1320, 1));
return ((V)(JsStrBuf.Begin().N(H397(ToNum(q_1322.Get(0)))).S(" ").N(H397(ToNum(q_1322.Get(1)))).End()));
return default;
}, 1, "", true)), "join", ref _mc1255[129], ((V)("L")))).S("Z").End())) : Call(toD_25, V.Undef, GetC(R_942, "skull", ref _ic1024[756]), hF_1002));
Call(set_1000, V.Undef, GetC(E_943, "skull", ref _ic1024[758]), ((V)("d")), skD_1003);
Call(set_1000, V.Undef, GetC(E_943, "clip", ref _ic1024[759]), ((V)("d")), skD_1003);
rd_1004 = H393(ToNum(GetC(P_939, "red", ref _ic1024[760])), 0D, 1D);
gr_1005 = H393(ToNum(GetC(P_939, "green", ref _ic1024[761])), 0D, 1D);
Call(set_1000, V.Undef, GetC(E_943, "tintR", ref _ic1024[762]), ((V)("d")), skD_1003);
Call(set_1000, V.Undef, GetC(E_943, "tintR", ref _ic1024[763]), ((V)("opacity")), ((V)(H397((rd_1004 * 0.34)))));
Call(set_1000, V.Undef, GetC(E_943, "tintG", ref _ic1024[764]), ((V)("d")), skD_1003);
Call(set_1000, V.Undef, GetC(E_943, "tintG", ref _ic1024[765]), ((V)("opacity")), ((V)(H397((gr_1005 * 0.26)))));
if ((gr_1005 > 0.01)) {
Call(set_1000, V.Undef, GetC(E_943, "bodyG", ref _ic1024[766]), ((V)("d")), InvokeC(GetC(E_943, "body", ref _ic1024[767]), "getAttribute", ref _mc1255[130], ((V)("d"))));
}
Call(set_1000, V.Undef, GetC(E_943, "bodyG", ref _ic1024[768]), ((V)("opacity")), ((V)(H397((gr_1005 * 0.26)))));
keys_1006 = Lit(ref _sh[16], _ln[16], ((V)(0D)), ((V)(1D)), ((V)(1.5)), (!GetC(I_938, "propZ", ref _ic1024[770]).IsNullish ? GetC(I_938, "propZ", ref _ic1024[769]) : ((V)(5D))));
SetC(I_938, "W", NewObj(0).V, ref _ic1024[771]);
InvokeC(GetC(R_942, "feet", ref _ic1024[823]), "forEach", ref _mc1255[133], Fn((V _arrowThis1331, int _argc1323, V f_1329, V i_1330, V _a1327, V _a1328, V[] _rest1324) => {
MC[] _mc1388 = _mc;
IC[] _ic1341 = _ic;
double st_1332 = 0;
double cy_1333 = 0;
V z_1334 = default;
double X_1335 = 0;
double fsd_1336 = 0;
V FS0_1337 = default;
Tup FS_1338 = default;
V fd_1339 = default;
V zp_1340 = default;
st_1332 = H393(ToNum((((V)(ToNum(GetC(P_939, "sit", ref _ic1341[772])))) is var _t1342 && Truthy(_t1342) ? _t1342 : ((V)(0D)))), 0D, 1D);
cy_1333 = ((ToNum(GetC(f_1329, "y", ref _ic1341[773])) - ToNum((Truthy(i_1330) ? GetC(P_939, "footR", ref _ic1341[774]) : GetC(P_939, "footL", ref _ic1341[775])))) + (st_1332 * 4.6));
z_1334 = Add((!GetC(D_941, "footZ", ref _ic1341[777]).IsNullish ? GetC(D_941, "footZ", ref _ic1341[776]) : ((V)(8D))), ((V)((st_1332 * 7D))));
X_1335 = ((50D + (((ToNum(GetC(f_1329, "x", ref _ic1341[778])) - 50D) * (1D + (st_1332 * 0.3))) * cyb_961)) + (ToNum(z_1334) * syb_962));
fsd_1336 = (LtN(GetC(f_1329, "x", ref _ic1341[779]), 50D) ? 1D : (-1D));
if (Truthy(GetC(D_941, "web", ref _ic1341[780]))) {
V W_1343 = default;
V kk_1344 = default;
double ao_1345 = 0;
double co_1346 = 0;
double so_1347 = 0;
double bx0_1348 = 0;
double d0_1349 = 0;
V mp_1350 = default;
V fd_1351 = default;
W_1343 = GetC(D_941, "web", ref _ic1341[781]);
kk_1344 = (GetC(W_1343, "k", ref _ic1341[782]) is var _t1352 && Truthy(_t1352) ? _t1352 : ((V)(0.32)));
ao_1345 = ((ToNum((GetC(W_1343, "out", ref _ic1341[783]) is var _t1353 && Truthy(_t1353) ? _t1353 : ((V)(0D)))) * D2R_11) * (LtN(GetC(f_1329, "x", ref _ic1341[784]), 50D) ? (-1D) : 1D));
co_1346 = FdLibm.Cos(ao_1345);
so_1347 = FdLibm.Sin(ao_1345);
bx0_1348 = (50D + ((ToNum(GetC(f_1329, "x", ref _ic1341[785])) - 50D) * (1D + (st_1332 * 0.3))));
d0_1349 = (((-(bx0_1348 - 50D)) * syb_962) + (ToNum(z_1334) * cyb_961));
mp_1350 = FnTup((V _arrowThis1362, int _argc1354, V u_1360, V v_1361, V _a1358, V _a1359, V[] _rest1355) => {
double wx_1363 = 0;
double wz_1364 = 0;
wx_1363 = ((bx0_1348 + (ToNum(u_1360) * co_1346)) + (ToNum(v_1361) * so_1347));
wz_1364 = ((ToNum(z_1334) - (ToNum(u_1360) * so_1347)) + (ToNum(v_1361) * co_1346));
return CallT(glob_978, V.Undef, ((V)(((50D + ((wx_1363 - 50D) * cyb_961)) + (wz_1364 * syb_962)))), ((V)((cy_1333 + (ToNum(kk_1344) * ((((-(wx_1363 - 50D)) * syb_962) + (wz_1364 * cyb_961)) - d0_1349))))));
return default;
}, 2, "", true);
fd_1351 = Call(toD_25, V.Undef, GetC(R_942, "web", ref _ic1341[786]), mp_1350);
Call(set_1000, V.Undef, GetC(GetK(GetC(E_943, "feet", ref _ic1341[787]), i_1330), "f", ref _ic1341[788]), ((V)("d")), fd_1351);
Call(set_1000, V.Undef, GetC(GetK(GetC(E_943, "feet", ref _ic1341[789]), i_1330), "clip", ref _ic1341[790]), ((V)("d")), fd_1351);
Call(set_1000, V.Undef, GetC(GetK(GetC(E_943, "feet", ref _ic1341[791]), i_1330), "p", ref _ic1341[792]), ((V)("d")), (Truthy(GetC(R_942, "webT", ref _ic1341[794])) ? Call(toD_25, V.Undef, GetC(R_942, "webT", ref _ic1341[793]), mp_1350) : ((V)(""))));
if (Truthy(GetC(GetK(GetC(E_943, "feet", ref _ic1341[795]), i_1330), "leg", ref _ic1341[796]))) {
V L_1365 = default;
Tup h0_1366 = default;
Tup top_1367 = default;
L_1365 = GetC(W_1343, "leg", ref _ic1341[797]);
h0_1366 = CallT(mp_1350, V.Undef, ((V)(0D)), ((V)(0.6)));
top_1367 = CallT(glob_978, V.Undef, ((V)(X_1335)), ((V)(Min((cy_1333 - 1D), ToNum(Add(GetC(L_1365, "top", ref _ic1341[798]), ((V)(((cy_1333 - ToNum(GetC(f_1329, "y", ref _ic1341[799]))) * 0.4)))))))));
Call(set_1000, V.Undef, GetC(GetK(GetC(E_943, "feet", ref _ic1341[800]), i_1330), "leg", ref _ic1341[801]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H397(ToNum(h0_1366.Get(0)))).S(" ").N(H397(ToNum(h0_1366.Get(1)))).S(" L").N(H397(ToNum(top_1367.Get(0)))).S(" ").N(H397(ToNum(top_1367.Get(1)))).End())));
Call(set_1000, V.Undef, GetC(GetK(GetC(E_943, "feet", ref _ic1341[802]), i_1330), "leg", ref _ic1341[803]), ((V)("stroke-width")), ((V)(H397((ToNum((GetC(L_1365, "w", ref _ic1341[804]) is var _t1368 && Truthy(_t1368) ? _t1368 : ((V)(3D)))) * System.Math.Sqrt(sy_973))))));
}
SetK(keys_1006, ((V)((Truthy(i_1330) ? "footR" : "footL"))), Add(((V)(d0_1349)), (!GetC(D_941, "footK", ref _ic1341[806]).IsNullish ? GetC(D_941, "footK", ref _ic1341[805]) : ((V)((-10D))))));
SetK(GetC(I_938, "W", ref _ic1341[807]), ((V)((Truthy(i_1330) ? "footR" : "footL"))), Call(glob_978, V.Undef, ((V)(X_1335)), ((V)(cy_1333))));
return default;
}
FS0_1337 = (GetC(D_941, "footS", ref _ic1341[808]) is var _t1369 && Truthy(_t1369) ? _t1369 : Arr(((V)(9D)), ((V)(5.5)), ((V)(8D))));
FS_1338 = new Tup(((V)((ToNum(GetI(FS0_1337, 0)) * (1D + (st_1332 * 0.06))))), ((V)((ToNum(GetI(FS0_1337, 1)) * (1D + (st_1332 * 0.75))))), GetI(FS0_1337, 2));
fd_1339 = Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, ((V)(X_1335)), ((V)(cy_1333)), Arr(Arr(((V)((ToNum(FS_1338.Get(0)) * cyb_961))), ((V)(0D))), Arr(((V)(((((fsd_1336 * st_1332) * ToNum(FS_1338.Get(1))) * 0.28) * cyb_961))), FS_1338.Get(1)), Arr(((V)((ToNum(FS_1338.Get(2)) * syb_962))), ((V)(0D))))), glob_978);
Call(set_1000, V.Undef, GetC(GetK(GetC(E_943, "feet", ref _ic1341[809]), i_1330), "f", ref _ic1341[810]), ((V)("d")), fd_1339);
Call(set_1000, V.Undef, GetC(GetK(GetC(E_943, "feet", ref _ic1341[811]), i_1330), "clip", ref _ic1341[812]), ((V)("d")), fd_1339);
zp_1340 = Add(z_1334, ((V)(7.5)));
Call(set_1000, V.Undef, GetC(GetK(GetC(E_943, "feet", ref _ic1341[813]), i_1330), "p", ref _ic1341[814]), ((V)("d")), InvokeC(InvokeC((GetC(D_941, "pads", ref _ic1341[816]) is var _t1387 && Truthy(_t1387) ? _t1387 : Arr(Arr(((V)(0D)), ((V)(1D)), ((V)(5D)), ((V)(2.8))))), "map", ref _mc1388[131], Fn((V _arrowThis1385, int _argc1370, V _a1372, V _a1373, V _a1374, V _a1375, V[] _rest1371) => {
IC[] _ic1386 = _ic;
V dx_1378 = default;
V dy_1380 = default;
V rx_1382 = default;
V ry_1384 = default;
{ V _t1376 = ListOf(_a1372);
{ V _t1377 = GetIdx(_t1376, 0D);
dx_1378 = _t1377; }
{ V _t1379 = GetIdx(_t1376, 1D);
dy_1380 = _t1379; }
{ V _t1381 = GetIdx(_t1376, 2D);
rx_1382 = _t1381; }
{ V _t1383 = GetIdx(_t1376, 3D);
ry_1384 = _t1383; }
}
return Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, ((V)(((50D + (((ToNum(Add(((V)(((ToNum(GetC(f_1329, "x", ref _ic1386[815])) * (1D + (st_1332 * 0.3))) - (st_1332 * 15D)))), dx_1378)) - (((fsd_1336 * st_1332) * ToNum(dy_1380)) * 0.28)) - 50D) * cyb_961)) + (ToNum(zp_1340) * syb_962)))), ((V)(((cy_1333 + (ToNum(dy_1380) * (1D + (st_1332 * 0.75)))) - (st_1332 * 0.8)))), Arr(Arr(((V)((ToNum(rx_1382) * cyb_961))), ((V)(0D))), Arr(((V)(0D)), ((V)((ToNum(ry_1384) * (1D + (st_1332 * 0.6)))))))), glob_978);
}, 1, "", true)), "join", ref _mc1388[132], ((V)(" "))));
Call(set_1000, V.Undef, GetC(GetK(GetC(E_943, "feet", ref _ic1341[817]), i_1330), "p", ref _ic1341[818]), ((V)("opacity")), ((V)(H397((0.9 * H391((cyb_961 * 3D)))))));
SetK(keys_1006, ((V)((Truthy(i_1330) ? "footR" : "footL"))), Add(((V)((((-(ToNum(GetC(f_1329, "x", ref _ic1341[819])) - 50D)) * syb_962) + (ToNum(z_1334) * cyb_961)))), (!GetC(D_941, "footK", ref _ic1341[821]).IsNullish ? GetC(D_941, "footK", ref _ic1341[820]) : ((V)((-10D))))));
SetK(GetC(I_938, "W", ref _ic1341[822]), ((V)((Truthy(i_1330) ? "footR" : "footL"))), Call(glob_978, V.Undef, ((V)(X_1335)), ((V)(cy_1333))));
return default;
}, 2, "", true));
if (Truthy(GetC(E_943, "crest", ref _ic1024[824]))) {
InvokeC(GetC(D_941, "crest", ref _ic1024[833]), "forEach", ref _mc1255[134], Fn((V _arrowThis1397, int _argc1389, V C_1395, V i_1396, V _a1393, V _a1394, V[] _rest1390) => {
IC[] _ic1406 = _ic;
double a_1398 = 0;
double ca_1399 = 0;
double sa_1400 = 0;
V u0_1401 = default;
V v0_1402 = default;
double tu_1403 = 0;
double st_1404 = 0;
double ct_1405 = 0;
a_1398 = (((ToNum(Add((GetC(P_939, "earL", ref _ic1406[825]) is var _t1407 && Truthy(_t1407) ? _t1407 : ((V)(0D))), (GetC(P_939, "earR", ref _ic1406[826]) is var _t1408 && Truthy(_t1408) ? _t1408 : ((V)(0D))))) / 2D) * ToNum((!GetC(C_1395, "k", ref _ic1406[828]).IsNullish ? GetC(C_1395, "k", ref _ic1406[827]) : ((V)(1D))))) * D2R_11);
ca_1399 = FdLibm.Cos(a_1398);
sa_1400 = FdLibm.Sin(a_1398);
{ V _t1409 = GetC(C_1395, "root", ref _ic1406[829]);
{ V _t1410 = ListOf(_t1409);
{ V _t1411 = GetIdx(_t1410, 0D);
u0_1401 = _t1411; }
{ V _t1412 = GetIdx(_t1410, 1D);
v0_1402 = _t1412; }
} }
tu_1403 = (ToNum((GetC(C_1395, "turn", ref _ic1406[830]) is var _t1413 && Truthy(_t1413) ? _t1413 : ((V)(0D)))) * D2R_11);
st_1404 = FdLibm.Sin(tu_1403);
ct_1405 = FdLibm.Cos(tu_1403);
Call(set_1000, V.Undef, GetK(GetC(E_943, "crest", ref _ic1406[831]), i_1396), ((V)("d")), Call(toD_25, V.Undef, GetK(GetC(R_942, "crest", ref _ic1406[832]), i_1396), FnTup((V _arrowThis1422, int _argc1414, V u_1420, V v_1421, V _a1418, V _a1419, V[] _rest1415) => {
double du_1423 = 0;
double dv_1424 = 0;
double U_1425 = 0;
V V_1426 = default;
du_1423 = (ToNum(u_1420) - ToNum(u0_1401));
dv_1424 = (ToNum(v_1421) - ToNum(v0_1402));
U_1425 = (ToNum(Add(u0_1401, ((V)((du_1423 * ca_1399))))) - (dv_1424 * sa_1400));
V_1426 = Add(Add(v0_1402, ((V)((du_1423 * sa_1400)))), ((V)((dv_1424 * ca_1399))));
return CallT(sph_986, V.Undef, Add(HX_946, ((V)((U_1425 * st_1404)))), V_1426, ((V)(((-U_1425) * ct_1405))));
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
}
InvokeC(GetC(R_942, "ears", ref _ic1024[914]), "forEach", ref _mc1255[138], Fn((V _arrowThis1435, int _argc1427, V e_1433, V i_1434, V _a1431, V _a1432, V[] _rest1428) => {
MC[] _mc1508 = _mc;
IC[] _ic1448 = _ic;
double a_1436 = 0;
V px_1437 = default;
V py_1438 = default;
V S_1439 = default;
V pts_1440 = default;
double lim_1441 = 0;
V zm_1442 = default;
V bend_1443 = default;
V ed_1444 = default;
V hdAt_1445 = default;
V tq_1446 = default;
Tup tb_1447 = default;
a_1436 = (ToNum((Truthy(GetC(e_1433, "flop", ref _ic1448[840])) ? ((V)((ToNum((LtN(GetC(e_1433, "side", ref _ic1448[836]), 0D) ? GetC(P_939, "earL", ref _ic1448[834]) : ((V)((-ToNum(GetC(P_939, "earR", ref _ic1448[835]))))))) * 0.9))) : (LtN(GetC(e_1433, "side", ref _ic1448[839]), 0D) ? ((V)((-ToNum(GetC(P_939, "earL", ref _ic1448[837]))))) : GetC(P_939, "earR", ref _ic1448[838])))) * D2R_11);
{ V _t1449 = GetC(e_1433, "pivot", ref _ic1448[841]);
{ V _t1450 = ListOf(_t1449);
{ V _t1451 = GetIdx(_t1450, 0D);
px_1437 = _t1451; }
{ V _t1452 = GetIdx(_t1450, 1D);
py_1438 = _t1452; }
} }
S_1439 = GetC(e_1433, "S", ref _ic1448[842]);
pts_1440 = Arr();
lim_1441 = ((ToNum(SR_949) * ToNum(SR_949)) * 0.81);
if (Truthy(GetC(e_1433, "lobe", ref _ic1448[843]))) {
V lx_1453 = default;
V ly_1454 = default;
V la_1455 = default;
V lb_1456 = default;
V lc_1457 = default;
V lz_1458 = default;
V lr_1459 = default;
double ca_1460 = 0;
double sa_1461 = 0;
double vx_1462 = 0;
double vy_1463 = 0;
double cx_1464 = 0;
V cy_1465 = default;
double rr_1466 = 0;
double cr_1467 = 0;
double sr_1468 = 0;
V pv_1469 = default;
Tup C_1470 = default;
V ld_1471 = default;
double bk_1472 = 0;
V msh_1473 = default;
{ V _t1474 = GetC(e_1433, "lobe", ref _ic1448[844]);
{ V _t1475 = ListOf(_t1474);
{ V _t1476 = GetIdx(_t1475, 0D);
lx_1453 = _t1476; }
{ V _t1477 = GetIdx(_t1475, 1D);
ly_1454 = _t1477; }
{ V _t1478 = GetIdx(_t1475, 2D);
la_1455 = _t1478; }
{ V _t1479 = GetIdx(_t1475, 3D);
lb_1456 = _t1479; }
{ V _t1480 = GetIdx(_t1475, 4D);
lc_1457 = _t1480; }
{ V _t1481 = GetIdx(_t1475, 5D);
lz_1458 = _t1481; }
{ V _t1482 = GetIdx(_t1475, 6D);
lr_1459 = _t1482; }
} }
ca_1460 = FdLibm.Cos(a_1436);
sa_1461 = FdLibm.Sin(a_1436);
vx_1462 = (ToNum(lx_1453) - ToNum(px_1437));
vy_1463 = (ToNum(ly_1454) - ToNum(py_1438));
cx_1464 = (ToNum(Add(px_1437, ((V)((vx_1462 * ca_1460))))) - (vy_1463 * sa_1461));
cy_1465 = Add(Add(py_1438, ((V)((vx_1462 * sa_1461)))), ((V)((vy_1463 * ca_1460))));
rr_1466 = ((ToNum((lr_1459 is var _t1483 && Truthy(_t1483) ? _t1483 : ((V)(0D)))) * D2R_11) + a_1436);
cr_1467 = FdLibm.Cos(rr_1466);
sr_1468 = FdLibm.Sin(rr_1466);
pv_1469 = FnTup((V _arrowThis1493, int _argc1484, V x_1490, V y_1491, V z_1492, V _a1489, V[] _rest1485) => {
double z1_1494 = 0;
z1_1494 = (((-ToNum(x_1490)) * syh_964) + (ToNum(z_1492) * cyh_963));
return new Tup(((V)(((ToNum(x_1490) * cyh_963) + (ToNum(z_1492) * syh_964)))), ((V)(((ToNum(y_1491) * cp_965) - ((z1_1494 * sp_966) * KY_952)))));
return default;
}, 3, "", true);
C_1470 = CallT(pv_1469, V.Undef, ((V)((cx_1464 - ToNum(HX_946)))), ((V)((ToNum(cy_1465) - ToNum(HY_947)))), (lz_1458 is var _t1495 && Truthy(_t1495) ? _t1495 : ((V)(0D))));
ld_1471 = Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, Add(HX_946, C_1470.Get(0)), Add(HY_947, C_1470.Get(1)), Arr(Call(pv_1469, V.Undef, ((V)((ToNum(la_1455) * cr_1467))), ((V)((ToNum(la_1455) * sr_1468))), ((V)(0D))), Call(pv_1469, V.Undef, ((V)(((-ToNum(lb_1456)) * sr_1468))), ((V)((ToNum(lb_1456) * cr_1467))), ((V)(0D))), Call(pv_1469, V.Undef, ((V)(0D)), ((V)(0D)), lc_1457))), headT_984);
Call(set_1000, V.Undef, GetC(GetK(GetC(E_943, "ears", ref _ic1448[845]), i_1434), "o", ref _ic1448[846]), ((V)("d")), ld_1471);
Call(set_1000, V.Undef, GetC(GetK(GetC(E_943, "ears", ref _ic1448[847]), i_1434), "clip", ref _ic1448[848]), ((V)("d")), ld_1471);
Call(set_1000, V.Undef, GetC(GetK(GetC(E_943, "ears", ref _ic1448[849]), i_1434), "n", ref _ic1448[850]), ((V)("opacity")), ((V)(0D)));
bk_1472 = (1D - H391(((((-ToNum(GetC(e_1433, "side", ref _ic1448[851]))) * syh_964) - 0.2) / 0.35)));
msh_1473 = ((V)(JsStrBuf.Begin().S("translate(").N(H397(((((-ToNum(GetC(e_1433, "side", ref _ic1448[852]))) * (1D - bk_1472)) * 2D) * ToNum(Add(la_1455, lb_1456))))).S(" 0)").End()));
InvokeC((GetC(GetK(GetC(E_943, "ears", ref _ic1448[854]), i_1434), "mk", ref _ic1448[855]) is var _t1507 && Truthy(_t1507) ? _t1507 : Arr()), "forEach", ref _mc1508[136], Fn((V _arrowThis1504, int _argc1496, V m_1502, V j_1503, V _a1500, V _a1501, V[] _rest1497) => {
MC[] _mc1506 = _mc;
IC[] _ic1505 = _ic;
Call(set_1000, V.Undef, m_1502, ((V)("d")), (Truthy(j_1503) ? InvokeC(GetC(E_943, "body", ref _ic1505[853]), "getAttribute", ref _mc1506[135], ((V)("d"))) : skD_1003));
Call(set_1000, V.Undef, m_1502, ((V)("transform")), msh_1473);
return default;
}, 2, "", true));
SetK(keys_1006, ((V)((Truthy(i_1434) ? "earR" : "earL"))), ((V)(2.5)));
SetK(GetC(I_938, "W", ref _ic1448[856]), ((V)((Truthy(i_1434) ? "earR" : "earL"))), Call(headT_984, V.Undef, Add(HX_946, C_1470.Get(0)), Add(Add(HY_947, C_1470.Get(1)), ((V)((ToNum(lb_1456) * 0.8))))));
return default;
}
zm_1442 = Fn((V _arrowThis1517, int _argc1509, V x_1515, V y_1516, V _a1513, V _a1514, V[] _rest1510) => {
IC[] _ic1521 = _ic;
double dx_1518 = 0;
double dy_1519 = 0;
double q_1520 = 0;
dx_1518 = (ToNum(x_1515) - ToNum(HX_946));
dy_1519 = (ToNum(y_1516) - ToNum(HY_947));
q_1520 = ((1D - ((dx_1518 / ToNum(SR_949)) * (dx_1518 / ToNum(SR_949)))) - ((dy_1519 / ToNum(SRY_951)) * (dy_1519 / ToNum(SRY_951))));
return ((V)((Truthy(GetC(e_1433, "flop", ref _ic1521[857])) ? ((q_1520 > 0D) ? ((0.12 * ToNum(SR_949)) * System.Math.Sqrt(q_1520)) : 1D) : ((q_1520 > 0D) ? (((-0.35) * ToNum(SR_949)) * System.Math.Sqrt(q_1520)) : 0D))));
return default;
}, 2, "", true);
bend_1443 = FnTup((V _arrowThis1531, int _argc1522, V x_1528, V y_1529, V w_1530, V _a1527, V[] _rest1523) => {
double vx_1532 = 0;
double vy_1533 = 0;
double c_1534 = 0;
double s_1535 = 0;
vx_1532 = (ToNum(x_1528) - ToNum(px_1437));
vy_1533 = (ToNum(y_1529) - ToNum(py_1438));
c_1534 = FdLibm.Cos((a_1436 * ToNum(w_1530)));
s_1535 = FdLibm.Sin((a_1436 * ToNum(w_1530)));
return new Tup(((V)((ToNum(Add(px_1437, ((V)((vx_1532 * c_1534))))) - (vy_1533 * s_1535)))), Add(Add(py_1438, ((V)((vx_1532 * s_1535)))), ((V)((vy_1533 * c_1534)))));
return default;
}, 3, "", true);
{
foreach (V _k1536 in new JsIter(GetC(S_1439, "secs", ref _ic1448[858]))) {
V q_1537 = default;
q_1537 = _k1536;
double w_1538 = 0;
double c_1539 = 0;
double s_1540 = 0;
double nx_1541 = 0;
double ny_1542 = 0;
V cx_1543 = default;
V cy_1544 = default;
w_1538 = Pow(ToNum(GetC(q_1537, "s", ref _ic1448[859])), 1.3);
c_1539 = FdLibm.Cos((a_1436 * w_1538));
s_1540 = FdLibm.Sin((a_1436 * w_1538));
nx_1541 = ((ToNum(GetC(S_1439, "nx", ref _ic1448[860])) * c_1539) - (ToNum(GetC(S_1439, "ny", ref _ic1448[861])) * s_1540));
ny_1542 = ((ToNum(GetC(S_1439, "nx", ref _ic1448[862])) * s_1540) + (ToNum(GetC(S_1439, "ny", ref _ic1448[863])) * c_1539));
{ Tup _t1545 = CallT(bend_1443, V.Undef, GetC(q_1537, "cx", ref _ic1448[864]), GetC(q_1537, "cy", ref _ic1448[865]), ((V)(w_1538))).Listed();
cx_1543 = _t1545.Get(0);
cy_1544 = _t1545.Get(1);
}
{
double k_1546 = 0;
k_1546 = 0D;
while (true) {
if (!((k_1546 < 14D))) break;
double f_1548 = 0;
double cf_1549 = 0;
V X_1550 = default;
V Y_1551 = default;
double Z_1552 = 0;
double dx_1553 = 0;
double dy_1554 = 0;
f_1548 = ((k_1546 / 14D) * TAU_12);
cf_1549 = FdLibm.Cos(f_1548);
X_1550 = Add(cx_1543, ((V)(((nx_1541 * ToNum(GetC(q_1537, "hw", ref _ic1448[866]))) * cf_1549))));
Y_1551 = Add(cy_1544, ((V)(((ny_1542 * ToNum(GetC(q_1537, "hw", ref _ic1448[867]))) * cf_1549))));
if (!(Truthy(GetC(e_1433, "flop", ref _ic1448[868])))) {
double wr_1555 = 0;
wr_1555 = (1D - H391(((ToNum(GetC(q_1537, "s", ref _ic1448[869])) - 0.08) / 0.3)));
if ((wr_1555 > 0D)) {
double dx0_1556 = 0;
double dy0_1557 = 0;
double rr_1558 = 0;
dx0_1556 = (ToNum(X_1550) - ToNum(HX_946));
dy0_1557 = (ToNum(Y_1551) - ToNum(HY_947));
rr_1558 = Hypot((dx0_1556 / ToNum(SR_949)), (dy0_1557 / ToNum(SRY_951)));
if ((rr_1558 > 0.94)) {
double r1_1559 = 0;
r1_1559 = (0.94 + ((rr_1558 - 0.94) * (1D - wr_1555)));
X_1550 = Add(HX_946, ((V)(((dx0_1556 * r1_1559) / rr_1558))));
Y_1551 = Add(HY_947, ((V)(((dy0_1557 * r1_1559) / rr_1558))));
}
}
}
Z_1552 = ((ToNum(Call(zm_1442, V.Undef, X_1550, Y_1551)) - (ToNum(GetC(q_1537, "hd", ref _ic1448[870])) * 0.15)) + (ToNum(GetC(q_1537, "hd", ref _ic1448[871])) * FdLibm.Sin(f_1548)));
dx_1553 = (ToNum(X_1550) - ToNum(HX_946));
dy_1554 = (ToNum(Y_1551) - ToNum(HY_947));
if (Truthy((GetC(e_1433, "flop", ref _ic1448[872]) is var _t1560 && Truthy(_t1560) ? _t1560 : ((((((dx_1553 / ToNum(SR_949)) * (dx_1553 / ToNum(SR_949))) + ((dy_1554 / ToNum(SRY_951)) * (dy_1554 / ToNum(SRY_951)))) + ((Z_1552 / ToNum(SR_949)) * (Z_1552 / ToNum(SR_949)))) >= 0.81) ? V.True : V.False)))) {
PushC(pts_1440, ref _mc1508[137], Call(sph_986, V.Undef, X_1550, Y_1551, ((V)(Z_1552))));
}
k_1546++;
}
}
}
}
ed_1444 = Call(closedD_29, V.Undef, Call(hull_28, V.Undef, pts_1440));
Call(set_1000, V.Undef, GetC(GetK(GetC(E_943, "ears", ref _ic1448[873]), i_1434), "o", ref _ic1448[874]), ((V)("d")), ed_1444);
Call(set_1000, V.Undef, GetC(GetK(GetC(E_943, "ears", ref _ic1448[875]), i_1434), "clip", ref _ic1448[876]), ((V)("d")), ed_1444);
hdAt_1445 = Fn((V _arrowThis1568, int _argc1561, V s_1567, V _a1564, V _a1565, V _a1566, V[] _rest1562) => {
IC[] _ic1574 = _ic;
V L_1569 = default;
double j_1570 = 0;
V A_1571 = default;
V B_1572 = default;
double u_1573 = 0;
L_1569 = GetC(S_1439, "secs", ref _ic1574[877]);
j_1570 = 0D;
while (((j_1570 < (ToNum(GetLen(L_1569)) - 2D)) && Lt(GetC(GetIdx(L_1569, (j_1570 + 1D)), "s", ref _ic1574[878]), s_1567))) {
j_1570++;
}
A_1571 = GetIdx(L_1569, j_1570);
B_1572 = (GetIdx(L_1569, (j_1570 + 1D)) is var _t1575 && Truthy(_t1575) ? _t1575 : A_1571);
u_1573 = (Gt(GetC(B_1572, "s", ref _ic1574[882]), GetC(A_1571, "s", ref _ic1574[883])) ? H393(((ToNum(s_1567) - ToNum(GetC(A_1571, "s", ref _ic1574[879]))) / (ToNum(GetC(B_1572, "s", ref _ic1574[880])) - ToNum(GetC(A_1571, "s", ref _ic1574[881])))), 0D, 1D) : 0D);
return Call(lerp_15, V.Undef, GetC(A_1571, "hd", ref _ic1574[886]), GetC(B_1572, "hd", ref _ic1574[887]), ((V)(u_1573)));
return default;
}, 1, "", true);
if (Truthy(GetC(e_1433, "n", ref _ic1448[888]))) {
Call(set_1000, V.Undef, GetC(GetK(GetC(E_943, "ears", ref _ic1448[889]), i_1434), "n", ref _ic1448[890]), ((V)("d")), Call(toD_25, V.Undef, GetC(e_1433, "n", ref _ic1448[891]), FnTup((V _arrowThis1584, int _argc1576, V x_1582, V y_1583, V _a1580, V _a1581, V[] _rest1577) => {
IC[] _ic1589 = _ic;
double s_1585 = 0;
V hd_1586 = default;
V bx_1587 = default;
V by_1588 = default;
s_1585 = H393(((((ToNum(x_1582) - ToNum(px_1437)) * ToNum(GetC(e_1433, "ux", ref _ic1589[892]))) + ((ToNum(y_1583) - ToNum(py_1438)) * ToNum(GetC(e_1433, "uy", ref _ic1589[893])))) / ToNum(GetC(S_1439, "amax", ref _ic1589[894]))), 0D, 1D);
hd_1586 = Call(hdAt_1445, V.Undef, ((V)(s_1585)));
{ Tup _t1590 = CallT(bend_1443, V.Undef, x_1582, y_1583, ((V)(Pow(s_1585, 1.3)))).Listed();
bx_1587 = _t1590.Get(0);
by_1588 = _t1590.Get(1);
}
return CallT(sph_986, V.Undef, bx_1587, by_1588, ((V)(((ToNum(Call(zm_1442, V.Undef, bx_1587, by_1588)) - (ToNum(hd_1586) * 0.15)) + (ToNum(hd_1586) * 0.85)))));
return default;
}, 2, "", true)));
}
Call(set_1000, V.Undef, GetC(GetK(GetC(E_943, "ears", ref _ic1448[895]), i_1434), "n", ref _ic1448[896]), ((V)("opacity")), ((V)(H397((0.8 * H391(((cyh_963 * cp_965) * 3D)))))));
SetK(keys_1006, ((V)((Truthy(i_1434) ? "earR" : "earL"))), (Truthy(GetC(e_1433, "behind", ref _ic1448[898])) ? ((V)((-99D))) : Add(Call(sphZ_987, V.Undef, px_1437, py_1438, Call(zm_1442, V.Undef, px_1437, py_1438)), ((V)((Truthy(GetC(e_1433, "flop", ref _ic1448[897])) ? 2.5 : 1D))))));
if (Truthy((GetC(D_941, "earK", ref _ic1448[899]) is var _t1591 && !Truthy(_t1591) ? _t1591 : (!(Truthy(GetC(e_1433, "behind", ref _ic1448[900]))) ? V.True : V.False)))) {
V k_1592 = default;
double hf_1593 = 0;
k_1592 = Add(GetK(keys_1006, ((V)((Truthy(i_1434) ? "earR" : "earL")))), GetC(D_941, "earK", ref _ic1448[901]));
hf_1593 = (cyh_963 * cp_965);
if (!GetC(D_941, "earF", ref _ic1448[902]).IsNullish) {
if (Truthy(GetC(I_938, "eBk", ref _ic1448[903]))) {
if (Gt(((V)(hf_1593)), Add(GetC(D_941, "earF", ref _ic1448[904]), ((V)(0.05))))) {
SetC(I_938, "eBk", ((V)(0D)), ref _ic1448[905]);
}
} else {
if ((hf_1593 < (ToNum(GetC(D_941, "earF", ref _ic1448[906])) - 0.05))) {
SetC(I_938, "eBk", ((V)(1D)), ref _ic1448[907]);
}
}
}
SetK(keys_1006, ((V)((Truthy(i_1434) ? "earR" : "earL"))), ((GtN(k_1592, 1.35) && !(Truthy(GetC(I_938, "eBk", ref _ic1448[908])))) ? k_1592 : ((V)((-40D)))));
}
tq_1446 = GetIdx(GetC(S_1439, "secs", ref _ic1448[909]), (ToNum(GetLen(GetC(S_1439, "secs", ref _ic1448[910]))) - 1D));
tb_1447 = CallT(bend_1443, V.Undef, GetC(tq_1446, "cx", ref _ic1448[911]), GetC(tq_1446, "cy", ref _ic1448[912]), ((V)(1D)));
SetK(GetC(I_938, "W", ref _ic1448[913]), ((V)((Truthy(i_1434) ? "earR" : "earL"))), Call(sph_986, V.Undef, tb_1447.Get(0), tb_1447.Get(1), ((V)(0D))));
return default;
}, 2, "", true));
if (Truthy(GetC(D_941, "wing", ref _ic1024[915]))) {
InvokeC(GetC(R_942, "arms", ref _ic1024[940]), "forEach", ref _mc1255[139], Fn((V _arrowThis1602, int _argc1594, V a_1600, V i_1601, V _a1598, V _a1599, V[] _rest1595) => {
IC[] _ic1628 = _ic;
V WG_1603 = default;
V sd_1604 = default;
V Lf_1605 = default;
double av_1606 = 0;
double o_1607 = 0;
double co_1608 = 0;
double so_1609 = 0;
double om_1610 = 0;
double lm_1611 = 0;
double cw_1612 = 0;
double sw_1613 = 0;
double cl_1614 = 0;
double sl_1615 = 0;
V ro_1616 = default;
V ry0_1617 = default;
V rz0_1618 = default;
double xr_1619 = 0;
V rot_1620 = default;
V W3_1621 = default;
V P3_1622 = default;
Tup Nv_1623 = default;
double nd_1624 = 0;
Tup C_1625 = default;
double dC_1626 = 0;
V bz0_1627 = default;
WG_1603 = GetC(D_941, "wing", ref _ic1628[916]);
sd_1604 = GetC(a_1600, "side", ref _ic1628[917]);
Lf_1605 = (LtN(sd_1604, 0D) ? V.True : V.False);
av_1606 = H393((ToNum((Truthy(Lf_1605) ? GetC(P_939, "armL", ref _ic1628[918]) : GetC(P_939, "armR", ref _ic1628[919]))) - (ToNum((Truthy(Lf_1605) ? GetC(P_939, "hLy", ref _ic1628[920]) : GetC(P_939, "hRy", ref _ic1628[921]))) * 2D)), (-40D), 170D);
o_1607 = (ToNum((GetC(WG_1603, "out", ref _ic1628[922]) is var _t1629 && Truthy(_t1629) ? _t1629 : ((V)(0D)))) * D2R_11);
co_1608 = FdLibm.Cos(o_1607);
so_1609 = FdLibm.Sin(o_1607);
om_1610 = (ToNum(Add((GetC(WG_1603, "rest", ref _ic1628[923]) is var _t1630 && Truthy(_t1630) ? _t1630 : ((V)(0D))), ((V)(((90D - ToNum((GetC(WG_1603, "rest", ref _ic1628[924]) is var _t1631 && Truthy(_t1631) ? _t1631 : ((V)(0D))))) * H391((av_1606 / 60D))))))) * D2R_11);
lm_1611 = (((av_1606 > 30D) ? ((av_1606 - 30D) * 0.9) : ((av_1606 < 0D) ? (av_1606 * 0.4) : 0D)) * D2R_11);
cw_1612 = FdLibm.Cos(om_1610);
sw_1613 = FdLibm.Sin(om_1610);
cl_1614 = FdLibm.Cos(lm_1611);
sl_1615 = FdLibm.Sin(lm_1611);
{ V _t1632 = GetC(WG_1603, "root", ref _ic1628[925]);
{ V _t1633 = ListOf(_t1632);
{ V _t1634 = GetIdx(_t1633, 0D);
ro_1616 = _t1634; }
{ V _t1635 = GetIdx(_t1633, 1D);
ry0_1617 = _t1635; }
{ V _t1636 = GetIdx(_t1633, 2D);
rz0_1618 = _t1636; }
} }
xr_1619 = ((50D + (ToNum(sd_1604) * ToNum(ro_1616))) + (ToNum((Truthy(Lf_1605) ? GetC(P_939, "hLx", ref _ic1628[926]) : ((V)((-ToNum(GetC(P_939, "hRx", ref _ic1628[927]))))))) * 0.3));
rot_1620 = FnTup((V _arrowThis1646, int _argc1637, V x0_1643, V y0_1644, V z0_1645, V _a1642, V[] _rest1638) => {
double x1_1647 = 0;
double z1_1648 = 0;
x1_1647 = ((ToNum(x0_1643) * cw_1612) - ((ToNum(sd_1604) * ToNum(z0_1645)) * sw_1613));
z1_1648 = (((ToNum(sd_1604) * ToNum(x0_1643)) * sw_1613) + (ToNum(z0_1645) * cw_1612));
return new Tup(((V)(((x1_1647 * cl_1614) + ((ToNum(sd_1604) * ToNum(y0_1644)) * sl_1615)))), ((V)(((((-ToNum(sd_1604)) * x1_1647) * sl_1615) + (ToNum(y0_1644) * cl_1614)))), ((V)(z1_1648)));
return default;
}, 3, "", true);
W3_1621 = FnTup((V _arrowThis1658, int _argc1649, V A_1655, V B_1656, V bu_1657, V _a1654, V[] _rest1650) => {
V x_1659 = default;
V y_1660 = default;
V z_1661 = default;
{ Tup _t1662 = CallT(rot_1620, V.Undef, ((V)((ToNum(sd_1604) * ((ToNum(B_1656) * so_1609) + (ToNum(bu_1657) * co_1608))))), ((V)(((ToNum(B_1656) * co_1608) - (ToNum(bu_1657) * so_1609)))), ((V)((-ToNum(A_1655))))).Listed();
x_1659 = _t1662.Get(0);
y_1660 = _t1662.Get(1);
z_1661 = _t1662.Get(2);
}
return new Tup(Add(((V)(xr_1619)), x_1659), Add(ry0_1617, y_1660), Add(rz0_1618, z_1661));
return default;
}, 3, "", true);
P3_1622 = FnTup((V _arrowThis1671, int _argc1663, V A_1669, V B_1670, V _a1667, V _a1668, V[] _rest1664) => {
IC[] _ic1676 = _ic;
V x_1672 = default;
V y_1673 = default;
V z_1674 = default;
{ Tup _t1675 = CallT(W3_1621, V.Undef, A_1669, B_1670, ((V)((ToNum((GetC(WG_1603, "bulge", ref _ic1676[928]) is var _t1677 && Truthy(_t1677) ? _t1677 : ((V)(0D)))) * Max(0D, ((1D - Pow(((ToNum(A_1669) - 10D) / 12D), 2D)) - Pow(((ToNum(B_1670) - 3D) / 7D), 2D))))))).Listed();
x_1672 = _t1675.Get(0);
y_1673 = _t1675.Get(1);
z_1674 = _t1675.Get(2);
}
return CallT(glob_978, V.Undef, ((V)(((50D + ((ToNum(x_1672) - 50D) * cya_958)) + (ToNum(z_1674) * sya_959)))), y_1673);
return default;
}, 2, "", true);
Nv_1623 = CallT(rot_1620, V.Undef, ((V)((ToNum(sd_1604) * co_1608))), ((V)((-so_1609))), ((V)(0D)));
nd_1624 = (((-ToNum(Nv_1623.Get(0))) * sya_959) + (ToNum(Nv_1623.Get(2)) * cya_958));
C_1625 = CallT(W3_1621, V.Undef, ((V)(10D)), ((V)(3D)), ((V)(0D)));
dC_1626 = (((-(ToNum(C_1625.Get(0)) - 50D)) * sya_959) + (ToNum(C_1625.Get(2)) * cya_958));
bz0_1627 = (Truthy(GetC(D_941, "body3", ref _ic1628[931])) ? GetI(GetC(GetC(D_941, "body3", ref _ic1628[929]), "c", ref _ic1628[930]), 2) : ((V)(0D)));
Call(set_1000, V.Undef, GetK(GetC(E_943, "arms", ref _ic1628[932]), i_1601), ((V)("d")), Call(toD_25, V.Undef, GetC(R_942, "wing", ref _ic1628[933]), P3_1622));
if (Truthy(GetC(E_943, "wingF", ref _ic1628[934]))) {
Call(set_1000, V.Undef, GetK(GetC(E_943, "wingF", ref _ic1628[935]), i_1601), ((V)("d")), Call(toD_25, V.Undef, GetC(R_942, "wingF", ref _ic1628[936]), P3_1622));
Call(set_1000, V.Undef, GetK(GetC(E_943, "wingF", ref _ic1628[937]), i_1601), ((V)("opacity")), ((V)(H397((0.8 * H391(((System.Math.Abs(nd_1624) * 3D) - 0.3)))))));
}
Call(set_1000, V.Undef, GetK(GetC(E_943, "armT", ref _ic1628[938]), i_1601), ((V)("opacity")), ((V)(0D)));
SetK(keys_1006, ((V)((Truthy(i_1601) ? "armR" : "armL"))), ((V)((dC_1626 - (ToNum(bz0_1627) * cya_958)))));
SetK(GetC(I_938, "W", ref _ic1628[939]), ((V)((Truthy(Lf_1605) ? "pawL" : "pawR"))), Call(P3_1622, V.Undef, ((V)(19D)), ((V)(4D))));
return default;
}, 2, "", true));
} else {
InvokeC(GetC(R_942, "arms", ref _ic1024[988]), "forEach", ref _mc1255[142], Fn((V _arrowThis1686, int _argc1678, V a_1684, V i_1685, V _a1682, V _a1683, V[] _rest1679) => {
MC[] _mc1731 = _mc;
IC[] _ic1725 = _ic;
V Lf_1687 = default;
V av_1688 = default;
double @base_1689 = 0;
double wr_1690 = 0;
double ang_1691 = 0;
double c_1692 = 0;
double s_1693 = 0;
V px_1694 = default;
V py_1695 = default;
double vx_1696 = 0;
double vy_1697 = 0;
V mhx_1698 = default;
V mhy_1699 = default;
V hy_1700 = default;
V hz_1701 = default;
V cx_1702 = default;
V cy_1703 = default;
V z_1704 = default;
double sx_1705 = 0;
V sy0_1706 = default;
double ddx_1707 = 0;
double ddy_1708 = 0;
double len_1709 = 0;
double r0_1710 = 0;
double c0_1711 = 0;
double s0_1712 = 0;
V ax_1713 = default;
double PX_1714 = 0;
Tup Sw_1715 = default;
V Pw_1716 = default;
double mx_1717 = 0;
double my_1718 = 0;
double tx_1719 = 0;
double ty_1720 = 0;
V tl_1721 = default;
double nx_1722 = 0;
double ny_1723 = 0;
double bu_1724 = 0;
Lf_1687 = (LtN(GetC(a_1684, "side", ref _ic1725[941]), 0D) ? V.True : V.False);
av_1688 = (Truthy(Lf_1687) ? GetC(P_939, "armL", ref _ic1725[942]) : GetC(P_939, "armR", ref _ic1725[943]));
@base_1689 = (Truthy(Lf_1687) ? 20D : (-20D));
wr_1690 = H391((System.Math.Abs(ToNum(av_1688)) / 45D));
ang_1691 = (ToNum(Add((Truthy(Lf_1687) ? GetC(P_939, "armL", ref _ic1725[944]) : ((V)((-ToNum(GetC(P_939, "armR", ref _ic1725[945])))))), ((V)(((@base_1689 - ToNum(GetI(GetC(a_1684, "e", ref _ic1725[946]), 4))) * wr_1690))))) * D2R_11);
c_1692 = FdLibm.Cos(ang_1691);
s_1693 = FdLibm.Sin(ang_1691);
{ V _t1726 = GetC(a_1684, "pivot", ref _ic1725[947]);
{ V _t1727 = ListOf(_t1726);
{ V _t1728 = GetIdx(_t1727, 0D);
px_1694 = _t1728; }
{ V _t1729 = GetIdx(_t1727, 1D);
py_1695 = _t1729; }
} }
vx_1696 = (ToNum(GetI(GetC(a_1684, "e", ref _ic1725[948]), 0)) - ToNum(px_1694));
vy_1697 = (ToNum(GetI(GetC(a_1684, "e", ref _ic1725[949]), 1)) - ToNum(py_1695));
{ Tup _t1730 = (Truthy(GetC(I_938, "mapHand", ref _ic1725[950])) ? Tup.Of(InvokeC(I_938, "mapHand", ref _mc1731[140], (Truthy(Lf_1687) ? GetC(P_939, "hLx", ref _ic1725[951]) : ((V)((-ToNum(GetC(P_939, "hRx", ref _ic1725[952])))))), (Truthy(Lf_1687) ? GetC(P_939, "hLy", ref _ic1725[953]) : GetC(P_939, "hRy", ref _ic1725[954])))) : new Tup(((V)((ToNum((Truthy(Lf_1687) ? GetC(P_939, "hLx", ref _ic1725[955]) : ((V)((-ToNum(GetC(P_939, "hRx", ref _ic1725[956]))))))) * ToNum((GetC(I_938, "hkx", ref _ic1725[957]) is var _t1732 && Truthy(_t1732) ? _t1732 : ((V)(1D))))))), (Truthy(Lf_1687) ? GetC(P_939, "hLy", ref _ic1725[958]) : GetC(P_939, "hRy", ref _ic1725[959])))).Listed();
mhx_1698 = _t1730.Get(0);
mhy_1699 = _t1730.Get(1);
}
hy_1700 = mhy_1699;
hz_1701 = (Truthy(Lf_1687) ? GetC(P_939, "hLz", ref _ic1725[960]) : GetC(P_939, "hRz", ref _ic1725[961]));
cx_1702 = Add(Add(Add(((V)((ToNum(Add(px_1694, ((V)((vx_1696 * c_1692))))) - (vy_1697 * s_1693)))), (Truthy(Lf_1687) ? mhx_1698 : ((V)((-ToNum(mhx_1698)))))), ((V)((ToNum((GetC(I_938, "ed", ref _ic1725[962]) is var _t1733 && Truthy(_t1733) ? _t1733 : ((V)(0D)))) * 0.35)))), ((V)((Truthy(GetC(I_938, "mapHand", ref _ic1725[964])) ? ((ToNum(GetC(a_1684, "side", ref _ic1725[963])) * 7D) * wr_1690) : 0D))));
cy_1703 = Add(Add(Add(py_1695, ((V)((vx_1696 * s_1693)))), ((V)((vy_1697 * c_1692)))), hy_1700);
z_1704 = Add(Add((!GetC(D_941, "armZ", ref _ic1725[966]).IsNullish ? GetC(D_941, "armZ", ref _ic1725[965]) : ((V)(9D))), hz_1701), ((V)((Max(0D, (-ToNum(hy_1700))) * 0.25))));
sx_1705 = (ToNum(px_1694) - (ToNum(GetC(a_1684, "side", ref _ic1725[967])) * 1.2));
sy0_1706 = Add(py_1695, ((V)(1.5)));
ddx_1707 = (ToNum(cx_1702) - sx_1705);
ddy_1708 = (ToNum(cy_1703) - ToNum(sy0_1706));
len_1709 = Hypot(ddx_1707, ddy_1708);
r0_1710 = ((ToNum(GetI(GetC(a_1684, "e", ref _ic1725[968]), 4)) * D2R_11) + ang_1691);
if ((len_1709 > 9D)) {
double want_1734 = 0;
double df_1735 = 0;
want_1734 = (FdLibm.Atan2(ddy_1708, ddx_1707) - (System.Math.PI / 2D));
df_1735 = (want_1734 - r0_1710);
df_1735 = ((((df_1735 % TAU_12) + (TAU_12 * 1.5)) % TAU_12) - System.Math.PI);
r0_1710 = (r0_1710 + (df_1735 * H391(((len_1709 - 9D) / 8D))));
}
c0_1711 = FdLibm.Cos(r0_1710);
s0_1712 = FdLibm.Sin(r0_1710);
ax_1713 = InvokeC(Arr(Arr(((V)((ToNum(GetI(GetC(a_1684, "e", ref _ic1725[969]), 2)) * c0_1711))), ((V)((ToNum(GetI(GetC(a_1684, "e", ref _ic1725[970]), 2)) * s0_1712))), ((V)(0D))), Arr(((V)(((-ToNum(GetI(GetC(a_1684, "e", ref _ic1725[971]), 3))) * s0_1712))), ((V)((ToNum(GetI(GetC(a_1684, "e", ref _ic1725[972]), 3)) * c0_1711))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), (GetC(D_941, "armD", ref _ic1725[973]) is var _t1750 && Truthy(_t1750) ? _t1750 : ((V)(6.5))))), "map", ref _mc1731[141], FnTup((V _arrowThis1749, int _argc1736, V _a1738, V _a1739, V _a1740, V _a1741, V[] _rest1737) => {
V x_1744 = default;
V y_1746 = default;
V zz_1748 = default;
{ V _t1742 = ListOf(_a1738);
{ V _t1743 = GetIdx(_t1742, 0D);
x_1744 = _t1743; }
{ V _t1745 = GetIdx(_t1742, 1D);
y_1746 = _t1745; }
{ V _t1747 = GetIdx(_t1742, 2D);
zz_1748 = _t1747; }
}
return new Tup(((V)(((ToNum(x_1744) * cya_958) + (ToNum(zz_1748) * sya_959)))), y_1746);
}, 1, "", true));
PX_1714 = ((50D + ((ToNum(cx_1702) - 50D) * cya_958)) + (ToNum(z_1704) * sya_959));
Call(set_1000, V.Undef, GetK(GetC(E_943, "arms", ref _ic1725[974]), i_1685), ((V)("d")), Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, ((V)(PX_1714)), cy_1703, ax_1713), glob_978));
SetK(keys_1006, ((V)((Truthy(i_1685) ? "armR" : "armL"))), ((V)((((-(ToNum(cx_1702) - 50D)) * sya_959) + (ToNum(z_1704) * cya_958)))));
if (!GetC(D_941, "armCut", ref _ic1725[975]).IsNullish) {
double rf_1751 = 0;
V ab_1752 = default;
rf_1751 = (((-(ToNum(GetI(GetC(a_1684, "e", ref _ic1725[976]), 0)) - 50D)) * sya_959) + (ToNum((!GetC(D_941, "armZ", ref _ic1725[978]).IsNullish ? GetC(D_941, "armZ", ref _ic1725[977]) : ((V)(9D)))) * cya_958));
ab_1752 = (GetC(I_938, "aBk", ref _ic1725[979]) is var _t1753 && Truthy(_t1753) ? _t1753 : SetC(I_938, "aBk", Arr(((V)(0D)), ((V)(0D))), ref _ic1725[980]));
if (Truthy(GetK(ab_1752, i_1685))) {
if (Gt(((V)(rf_1751)), Add(GetC(D_941, "armCut", ref _ic1725[981]), ((V)(0.6))))) {
SetK(ab_1752, i_1685, ((V)(0D)));
}
} else {
if ((rf_1751 < (ToNum(GetC(D_941, "armCut", ref _ic1725[982])) - 0.6))) {
SetK(ab_1752, i_1685, ((V)(1D)));
}
}
if (Truthy(GetK(ab_1752, i_1685))) {
SetK(keys_1006, ((V)((Truthy(i_1685) ? "armR" : "armL"))), ((V)(Min(ToNum(GetK(keys_1006, ((V)((Truthy(i_1685) ? "armR" : "armL"))))), 0.3))));
}
}
Sw_1715 = CallT(glob_978, V.Undef, ((V)(((50D + ((sx_1705 - 50D) * cya_958)) + (4D * sya_959)))), sy0_1706);
Pw_1716 = Call(glob_978, V.Undef, ((V)(PX_1714)), cy_1703);
mx_1717 = (ToNum(Add(Sw_1715.Get(0), GetI(Pw_1716, 0))) / 2D);
my_1718 = (ToNum(Add(Sw_1715.Get(1), GetI(Pw_1716, 1))) / 2D);
tx_1719 = (ToNum(GetI(Pw_1716, 0)) - ToNum(Sw_1715.Get(0)));
ty_1720 = (ToNum(GetI(Pw_1716, 1)) - ToNum(Sw_1715.Get(1)));
tl_1721 = (((V)(Hypot(tx_1719, ty_1720))) is var _t1754 && Truthy(_t1754) ? _t1754 : ((V)(1D)));
nx_1722 = ((-ty_1720) / ToNum(tl_1721));
ny_1723 = (tx_1719 / ToNum(tl_1721));
if (((nx_1722 * ToNum(GetC(a_1684, "side", ref _ic1725[983]))) < 0D)) {
nx_1722 = (-nx_1722);
ny_1723 = (-ny_1723);
}
bu_1724 = (Max(0D, (ToNum(tl_1721) - 10D)) * 0.18);
Call(set_1000, V.Undef, GetK(GetC(E_943, "armT", ref _ic1725[984]), i_1685), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H397(ToNum(Sw_1715.Get(0)))).S(" ").N(H397(ToNum(Sw_1715.Get(1)))).S(" Q").N(H397((mx_1717 + (nx_1722 * bu_1724)))).S(" ").N(H397((my_1718 + (ny_1723 * bu_1724)))).S(" ").N(H397(ToNum(GetI(Pw_1716, 0)))).S(" ").N(H397(ToNum(GetI(Pw_1716, 1)))).End())));
Call(set_1000, V.Undef, GetK(GetC(E_943, "armT", ref _ic1725[985]), i_1685), ((V)("stroke-width")), ((V)(H397((9.5 * System.Math.Sqrt(((1D + (sq_972 * 0.4)) * sy_973)))))));
Call(set_1000, V.Undef, GetK(GetC(E_943, "armT", ref _ic1725[986]), i_1685), ((V)("opacity")), ((V)(H397(H391(((len_1709 - 7.5) / 5D))))));
SetK(GetC(I_938, "W", ref _ic1725[987]), ((V)((Truthy(Lf_1687) ? "pawL" : "pawR"))), Pw_1716);
return default;
}, 2, "", true));
}
{
V b_1755 = default;
double wa_1756 = 0;
double cu_1757 = 0;
double dnk_1758 = 0;
V T3_1759 = default;
V sp3_1760 = default;
double tw_1761 = 0;
b_1755 = GetI(GetC(R_942, "tail", ref _ic1024[989]), 0);
wa_1756 = (ToNum(GetC(P_939, "wag", ref _ic1024[990])) * D2R_11);
cu_1757 = ((ToNum(GetC(P_939, "curl", ref _ic1024[991])) * 40D) * D2R_11);
dnk_1758 = ((SEqS(GetC(I_938, "key", ref _ic1024[993]), "mittens") || SEqS(GetC(I_938, "key", ref _ic1024[994]), "duchess")) ? (H393((ToNum((GetC(P_939, "wd", ref _ic1024[992]) is var _t1762 && Truthy(_t1762) ? _t1762 : ((V)(0D)))) * 1.6), 0D, 1D) * 1.4) : 0D);
T3_1759 = (!(!(Truthy(GetC(D_941, "tail3", ref _ic1024[995])))) ? V.True : V.False);
sp3_1760 = InvokeC(GetC(R_942, "tail", ref _ic1024[997]), "map", ref _mc1255[143], FnTup((V _arrowThis1778, int _argc1763, V _a1765, V _a1766, V _a1767, V _a1768, V[] _rest1764) => {
IC[] _ic1792 = _ic;
double th_1779 = 0;
double c_1780 = 0;
double sn_1781 = 0;
double vx_1782 = 0;
double vy_1783 = 0;
double X_1784 = 0;
V Y_1785 = default;
V Z_1786 = default;
V x_1771 = default;
V y_1773 = default;
V s_1775 = default;
V z_1777 = default;
{ V _t1769 = ListOf(_a1765);
{ V _t1770 = GetIdx(_t1769, 0D);
x_1771 = _t1770; }
{ V _t1772 = GetIdx(_t1769, 1D);
y_1773 = _t1772; }
{ V _t1774 = GetIdx(_t1769, 2D);
s_1775 = _t1774; }
{ V _t1776 = GetIdx(_t1769, 3D);
z_1777 = _t1776; }
}
th_1779 = ((((Truthy(T3_1759) ? (wa_1756 * 0.3) : wa_1756) * Pow(ToNum(s_1775), 1.2)) - (cu_1757 * Pow(ToNum(s_1775), 1.6))) + (dnk_1758 * Pow(ToNum(s_1775), 1.1)));
c_1780 = FdLibm.Cos(th_1779);
sn_1781 = FdLibm.Sin(th_1779);
vx_1782 = (ToNum(x_1771) - ToNum(GetI(b_1755, 0)));
vy_1783 = (ToNum(y_1773) - ToNum(GetI(b_1755, 1)));
X_1784 = (ToNum(Add(GetI(b_1755, 0), ((V)((vx_1782 * c_1780))))) - (vy_1783 * sn_1781));
Y_1785 = Add(Add(GetI(b_1755, 1), ((V)((vx_1782 * sn_1781)))), ((V)((vy_1783 * c_1780))));
Z_1786 = z_1777;
if (Truthy(T3_1759)) {
double ty_1787 = 0;
double cw_1788 = 0;
double sw_1789 = 0;
double ux_1790 = 0;
double uz_1791 = 0;
ty_1787 = ((wa_1756 * ToNum((GetC(D_941, "tailWag", ref _ic1792[996]) is var _t1793 && Truthy(_t1793) ? _t1793 : ((V)(1.3))))) * Pow(ToNum(s_1775), 1.1));
cw_1788 = FdLibm.Cos(ty_1787);
sw_1789 = FdLibm.Sin(ty_1787);
ux_1790 = (X_1784 - ToNum(GetI(b_1755, 0)));
uz_1791 = (ToNum(Z_1786) - ToNum(GetI(b_1755, 3)));
X_1784 = (ToNum(Add(GetI(b_1755, 0), ((V)((ux_1790 * cw_1788))))) - (uz_1791 * sw_1789));
Z_1786 = Add(Add(GetI(b_1755, 3), ((V)((ux_1790 * sw_1789)))), ((V)((uz_1791 * cw_1788))));
}
return CallT(byw_998, V.Undef, ((V)(X_1784)), Y_1785, Z_1786);
return default;
}, 1, "", true));
tw_1761 = (ToNum((GetC(D_941, "tailK", ref _ic1024[998]) is var _t1794 && Truthy(_t1794) ? _t1794 : ((V)(7D)))) * System.Math.Sqrt(((1D + (sq_972 * 0.5)) * sy_973)));
Call(set_1000, V.Undef, GetC(E_943, "tail", ref _ic1024[999]), ((V)("d")), Call(smoothD_26, V.Undef, sp3_1760));
Call(set_1000, V.Undef, GetC(E_943, "tail", ref _ic1024[1000]), ((V)("stroke-width")), ((V)(H397(((tw_1761 * ToNum((GetC(D_941, "tailW", ref _ic1024[1001]) is var _t1795 && Truthy(_t1795) ? _t1795 : ((V)(7D))))) / 7D)))));
Call(set_1000, V.Undef, GetC(E_943, "tailH", ref _ic1024[1002]), ((V)("d")), Call(smoothD_26, V.Undef, InvokeC(InvokeC(sp3_1760, "slice", ref _mc1255[144], ((V)(0D)), ((V)((-1D)))), "map", ref _mc1255[145], FnTup((V _arrowThis1803, int _argc1796, V p_1802, V _a1799, V _a1800, V _a1801, V[] _rest1797) => {
return new Tup(((V)((ToNum(GetI(p_1802, 0)) - (tw_1761 * 0.16)))), ((V)((ToNum(GetI(p_1802, 1)) - (tw_1761 * 0.18)))));
}, 1, "", true))));
Call(set_1000, V.Undef, GetC(E_943, "tailH", ref _ic1024[1003]), ((V)("stroke-width")), ((V)(H397((((tw_1761 * ToNum((GetC(D_941, "tailW", ref _ic1024[1004]) is var _t1804 && Truthy(_t1804) ? _t1804 : ((V)(7D))))) / 7D) * ToNum((GetC(D_941, "tailHLW", ref _ic1024[1005]) is var _t1805 && Truthy(_t1805) ? _t1805 : ((V)(0.3)))))))));
if (Truthy(GetC(E_943, "tailF", ref _ic1024[1006]))) {
V wb_1806 = default;
V wt_1807 = default;
V n_1808 = default;
V hwAt_1809 = default;
V NR_1810 = default;
double dn_1811 = 0;
V L_1812 = default;
V Rr_1813 = default;
V tp_1814 = default;
V tq_1815 = default;
double ux_1816 = 0;
double uy_1817 = 0;
V ul_1818 = default;
V hT_1819 = default;
V cap_1820 = default;
V s0_1821 = default;
V s1_1822 = default;
double vx0_1823 = 0;
double vy0_1824 = 0;
V vl0_1825 = default;
V h0_1826 = default;
double nx0_1827 = 0;
double ny0_1828 = 0;
V @base_1829 = default;
V fd_1830 = default;
V mid_1831 = default;
V Rx_1832 = default;
{ V _t1833 = GetC(D_941, "tailTaper", ref _ic1024[1007]);
{ V _t1834 = ListOf(_t1833);
{ V _t1835 = GetIdx(_t1834, 0D);
wb_1806 = _t1835; }
{ V _t1836 = GetIdx(_t1834, 1D);
wt_1807 = _t1836; }
} }
n_1808 = GetLen(sp3_1760);
hwAt_1809 = Fn((V _arrowThis1844, int _argc1837, V i_1843, V _a1840, V _a1841, V _a1842, V[] _rest1838) => {
return ((V)(((tw_1761 * ToNum(Add(wb_1806, ((V)(((ToNum(wt_1807) - ToNum(wb_1806)) * Pow((ToNum(i_1843) / (ToNum(n_1808) - 1D)), 0.85))))))) * (1D + (0.14 * (1D - H391(((ToNum(i_1843) / (ToNum(n_1808) - 1D)) / 0.3))))))));
}, 1, "", true);
NR_1810 = InvokeC(sp3_1760, "map", ref _mc1255[146], FnTup((V _arrowThis1853, int _argc1845, V p_1851, V i_1852, V _a1849, V _a1850, V[] _rest1846) => {
V a_1854 = default;
V b_1855 = default;
double dx_1856 = 0;
double dy_1857 = 0;
V l_1858 = default;
a_1854 = GetIdx(sp3_1760, Max(0D, (ToNum(i_1852) - 1D)));
b_1855 = GetIdx(sp3_1760, Min((ToNum(n_1808) - 1D), ToNum(Add(i_1852, ((V)(1D))))));
dx_1856 = (ToNum(GetI(b_1855, 0)) - ToNum(GetI(a_1854, 0)));
dy_1857 = (ToNum(GetI(b_1855, 1)) - ToNum(GetI(a_1854, 1)));
l_1858 = (((V)(Hypot(dx_1856, dy_1857))) is var _t1859 && Truthy(_t1859) ? _t1859 : ((V)(1D)));
return new Tup(((V)(((-dy_1857) / ToNum(l_1858)))), ((V)((dx_1856 / ToNum(l_1858)))));
return default;
}, 2, "", true));
dn_1811 = (GeN(InvokeC(NR_1810, "reduce", ref _mc1255[147], Fn((V _arrowThis1868, int _argc1860, V q_1866, V v_1867, V _a1864, V _a1865, V[] _rest1861) => {
return Add(q_1866, GetI(v_1867, 1));
}, 2, "", true), ((V)(0D))), 0D) ? 1D : (-1D));
L_1812 = InvokeC(sp3_1760, "map", ref _mc1255[148], FnTup((V _arrowThis1877, int _argc1869, V p_1875, V i_1876, V _a1873, V _a1874, V[] _rest1870) => {
return new Tup(((V)((ToNum(GetI(p_1875, 0)) - ((ToNum(GetI(GetK(NR_1810, i_1876), 0)) * ToNum(Call(hwAt_1809, V.Undef, i_1876))) * dn_1811)))), ((V)((ToNum(GetI(p_1875, 1)) - ((ToNum(GetI(GetK(NR_1810, i_1876), 1)) * ToNum(Call(hwAt_1809, V.Undef, i_1876))) * dn_1811)))));
}, 2, "", true));
Rr_1813 = InvokeC(sp3_1760, "map", ref _mc1255[149], FnTup((V _arrowThis1886, int _argc1878, V p_1884, V i_1885, V _a1882, V _a1883, V[] _rest1879) => {
return new Tup(Add(GetI(p_1884, 0), ((V)(((ToNum(GetI(GetK(NR_1810, i_1885), 0)) * ToNum(Call(hwAt_1809, V.Undef, i_1885))) * dn_1811)))), Add(GetI(p_1884, 1), ((V)(((ToNum(GetI(GetK(NR_1810, i_1885), 1)) * ToNum(Call(hwAt_1809, V.Undef, i_1885))) * dn_1811)))));
}, 2, "", true));
tp_1814 = GetIdx(sp3_1760, (ToNum(n_1808) - 1D));
tq_1815 = GetIdx(sp3_1760, (ToNum(n_1808) - 2D));
ux_1816 = (ToNum(GetI(tp_1814, 0)) - ToNum(GetI(tq_1815, 0)));
uy_1817 = (ToNum(GetI(tp_1814, 1)) - ToNum(GetI(tq_1815, 1)));
ul_1818 = (((V)(Hypot(ux_1816, uy_1817))) is var _t1887 && Truthy(_t1887) ? _t1887 : ((V)(1D)));
hT_1819 = Call(hwAt_1809, V.Undef, ((V)((ToNum(n_1808) - 1D))));
cap_1820 = InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "map", ref _mc1255[150], FnTup((V _arrowThis1895, int _argc1888, V f_1894, V _a1891, V _a1892, V _a1893, V[] _rest1889) => {
double t_1896 = 0;
double nx_1897 = 0;
double ny_1898 = 0;
t_1896 = (ToNum(f_1894) * System.Math.PI);
nx_1897 = (ToNum(GetI(GetIdx(NR_1810, (ToNum(n_1808) - 1D)), 0)) * dn_1811);
ny_1898 = (ToNum(GetI(GetIdx(NR_1810, (ToNum(n_1808) - 1D)), 1)) * dn_1811);
return new Tup(Add(GetI(tp_1814, 0), ((V)(((((ux_1816 / ToNum(ul_1818)) * FdLibm.Sin(t_1896)) - (nx_1897 * FdLibm.Cos(t_1896))) * ToNum(hT_1819))))), Add(GetI(tp_1814, 1), ((V)(((((uy_1817 / ToNum(ul_1818)) * FdLibm.Sin(t_1896)) - (ny_1898 * FdLibm.Cos(t_1896))) * ToNum(hT_1819))))));
return default;
}, 1, "", true));
s0_1821 = GetI(sp3_1760, 0);
s1_1822 = GetI(sp3_1760, 2);
vx0_1823 = (ToNum(GetI(s1_1822, 0)) - ToNum(GetI(s0_1821, 0)));
vy0_1824 = (ToNum(GetI(s1_1822, 1)) - ToNum(GetI(s0_1821, 1)));
vl0_1825 = (((V)(Hypot(vx0_1823, vy0_1824))) is var _t1899 && Truthy(_t1899) ? _t1899 : ((V)(1D)));
h0_1826 = Call(hwAt_1809, V.Undef, ((V)(0D)));
nx0_1827 = (ToNum(GetI(GetI(NR_1810, 0), 0)) * dn_1811);
ny0_1828 = (ToNum(GetI(GetI(NR_1810, 0), 1)) * dn_1811);
@base_1829 = InvokeC(Arr(((V)(0.2)), ((V)(0.4)), ((V)(0.6)), ((V)(0.8))), "map", ref _mc1255[151], FnTup((V _arrowThis1907, int _argc1900, V f_1906, V _a1903, V _a1904, V _a1905, V[] _rest1901) => {
double t_1908 = 0;
t_1908 = (ToNum(f_1906) * System.Math.PI);
return new Tup(Add(GetI(s0_1821, 0), ((V)((((nx0_1827 * FdLibm.Cos(t_1908)) - (((vx0_1823 / ToNum(vl0_1825)) * FdLibm.Sin(t_1908)) * 0.55)) * ToNum(h0_1826))))), Add(GetI(s0_1821, 1), ((V)((((ny0_1828 * FdLibm.Cos(t_1908)) - (((vy0_1824 / ToNum(vl0_1825)) * FdLibm.Sin(t_1908)) * 0.55)) * ToNum(h0_1826))))));
return default;
}, 1, "", true));
fd_1830 = Call(closedD_29, V.Undef, InvokeC(L_1812, "concat", ref _mc1255[154], cap_1820, InvokeC(InvokeC(Rr_1813, "slice", ref _mc1255[152]), "reverse", ref _mc1255[153]), @base_1829));
Call(set_1000, V.Undef, GetC(E_943, "tailF", ref _ic1024[1008]), ((V)("d")), fd_1830);
Call(set_1000, V.Undef, GetC(E_943, "tailSC", ref _ic1024[1009]), ((V)("d")), fd_1830);
mid_1831 = InvokeC(sp3_1760, "map", ref _mc1255[155], FnTup((V _arrowThis1917, int _argc1909, V p_1915, V i_1916, V _a1913, V _a1914, V[] _rest1910) => {
return new Tup(Add(GetI(p_1915, 0), ((V)((((ToNum(GetI(GetK(NR_1810, i_1916), 0)) * ToNum(Call(hwAt_1809, V.Undef, i_1916))) * dn_1811) * 0.25)))), Add(GetI(p_1915, 1), ((V)((((ToNum(GetI(GetK(NR_1810, i_1916), 1)) * ToNum(Call(hwAt_1809, V.Undef, i_1916))) * dn_1811) * 0.25)))));
}, 2, "", true));
Rx_1832 = InvokeC(sp3_1760, "map", ref _mc1255[156], FnTup((V _arrowThis1926, int _argc1918, V p_1924, V i_1925, V _a1922, V _a1923, V[] _rest1919) => {
return new Tup(Add(GetI(p_1924, 0), ((V)((((ToNum(GetI(GetK(NR_1810, i_1925), 0)) * ToNum(Call(hwAt_1809, V.Undef, i_1925))) * dn_1811) * 1.5)))), Add(GetI(p_1924, 1), ((V)((((ToNum(GetI(GetK(NR_1810, i_1925), 1)) * ToNum(Call(hwAt_1809, V.Undef, i_1925))) * dn_1811) * 1.5)))));
}, 2, "", true));
Call(set_1000, V.Undef, GetC(E_943, "tailS", ref _ic1024[1010]), ((V)("d")), Call(closedD_29, V.Undef, InvokeC(InvokeC(mid_1831, "slice", ref _mc1255[159], ((V)(1D)), ((V)((ToNum(n_1808) - 1D)))), "concat", ref _mc1255[160], InvokeC(InvokeC(Rx_1832, "slice", ref _mc1255[157], ((V)(1D)), ((V)((ToNum(n_1808) - 1D)))), "reverse", ref _mc1255[158]))));
InvokeC(InvokeC(Arr(GetC(E_943, "tail", ref _ic1024[1014]), GetC(E_943, "tailH", ref _ic1024[1015])), "concat", ref _mc1255[161], GetC(E_943, "tailT", ref _ic1024[1013])), "forEach", ref _mc1255[162], Fn((V _arrowThis1934, int _argc1927, V e_1933, V _a1930, V _a1931, V _a1932, V[] _rest1928) => {
IC[] _ic1935 = _ic;
return SetC(GetC(e_1933, "style", ref _ic1935[1011]), "display", ((V)("none")), ref _ic1935[1012]);
}, 1, "", true));
}
if (Truthy(GetC(E_943, "tailT", ref _ic1024[1016]))) {
V r0_1936 = default;
V r1_1937 = default;
double dx_1938 = 0;
double dy_1939 = 0;
V dl_1940 = default;
InvokeC(Arr(Arr(((V)(1.55)), ((V)(6D))), Arr(((V)(1.25)), ((V)(10D)))), "forEach", ref _mc1255[164], Fn((V _arrowThis1953, int _argc1941, V _a1943, V i_1947, V _a1945, V _a1946, V[] _rest1942) => {
MC[] _mc1955 = _mc;
IC[] _ic1954 = _ic;
V k_1950 = default;
V n_1952 = default;
{ V _t1948 = ListOf(_a1943);
{ V _t1949 = GetIdx(_t1948, 0D);
k_1950 = _t1949; }
{ V _t1951 = GetIdx(_t1948, 1D);
n_1952 = _t1951; }
}
Call(set_1000, V.Undef, GetK(GetC(E_943, "tailT", ref _ic1954[1017]), i_1947), ((V)("d")), Call(smoothD_26, V.Undef, InvokeC(sp3_1760, "slice", ref _mc1955[163], ((V)(0D)), n_1952)));
Call(set_1000, V.Undef, GetK(GetC(E_943, "tailT", ref _ic1954[1018]), i_1947), ((V)("stroke-width")), ((V)(H397((tw_1761 * ToNum(k_1950))))));
return default;
}, 2, "", true));
r0_1936 = GetI(sp3_1760, 0);
r1_1937 = GetI(sp3_1760, 2);
dx_1938 = (ToNum(GetI(r1_1937, 0)) - ToNum(GetI(r0_1936, 0)));
dy_1939 = (ToNum(GetI(r1_1937, 1)) - ToNum(GetI(r0_1936, 1)));
dl_1940 = (((V)(Hypot(dx_1938, dy_1939))) is var _t1956 && Truthy(_t1956) ? _t1956 : ((V)(1D)));
Call(set_1000, V.Undef, GetC(E_943, "tailB", ref _ic1024[1019]), ((V)("cx")), ((V)(H397(ToNum(Add(GetI(r0_1936, 0), ((V)((((dx_1938 / ToNum(dl_1940)) * tw_1761) * 0.3)))))))));
Call(set_1000, V.Undef, GetC(E_943, "tailB", ref _ic1024[1020]), ((V)("cy")), ((V)(H397(ToNum(Add(GetI(r0_1936, 1), ((V)((((dy_1939 / ToNum(dl_1940)) * tw_1761) * 0.3)))))))));
Call(set_1000, V.Undef, GetC(E_943, "tailB", ref _ic1024[1021]), ((V)("rx")), ((V)(H397((tw_1761 * 1.12)))));
Call(set_1000, V.Undef, GetC(E_943, "tailB", ref _ic1024[1022]), ((V)("ry")), ((V)(H397((tw_1761 * 0.95)))));
Call(set_1000, V.Undef, GetC(E_943, "tailB", ref _ic1024[1023]), ((V)("opacity")), ((V)(H397(H391((((-0.15) - cyb_961) / 0.5))))));
}
if (Truthy(GetC(D_941, "tail", ref _ic1024[1024]))) {
SetC(keys_1006, "tail", (Truthy(T3_1759) ? Call(bywZ_999, V.Undef, ((V)(64D)), ((V)((-22D)))) : Call(bywZ_999, V.Undef, ((V)(66D)), ((V)((-12D))))), ref _ic1024[1025]);
}
SetC(keys_1006, "collar", ((V)(1.5)), ref _ic1024[1026]);
if (Truthy(GetC(D_941, "mane", ref _ic1024[1027]))) {
SetC(keys_1006, "mane", ((V)((-30D))), ref _ic1024[1028]);
SetC(keys_1006, "maneF", ((V)(1.3)), ref _ic1024[1029]);
if (Truthy(GetC(E_943, "coat", ref _ic1024[1030]))) {
SetC(keys_1006, "coatB", ((V)(0.6)), ref _ic1024[1031]);
}
}
if (Truthy(GetC(D_941, "pup", ref _ic1024[1032]))) {
SetC(keys_1006, "pup", ((V)(12D)), ref _ic1024[1033]);
}
SetC(GetC(I_938, "W", ref _ic1024[1034]), "tail", GetIdx(sp3_1760, (ToNum(GetLen(sp3_1760)) - 1D)), ref _ic1024[1035]);
}
MZ_1007 = (GetC(D_941, "muzzle", ref _ic1024[1036]) is var _t1957 && Truthy(_t1957) ? _t1957 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D))));
Call(set_1000, V.Undef, GetC(E_943, "muzzle", ref _ic1024[1037]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_942, "muzzle", ref _ic1024[1038]), face_988));
Call(set_1000, V.Undef, GetC(E_943, "muzzle", ref _ic1024[1039]), ((V)("opacity")), ((V)(H397(ToNum(Call(zc_992, V.Undef, GetI(MZ_1007, 0), GetI(MZ_1007, 1)))))));
if (Truthy(GetC(E_943, "tufts", ref _ic1024[1040]))) {
InvokeC(GetC(D_941, "tufts", ref _ic1024[1059]), "forEach", ref _mc1255[170], Fn((V _arrowThis1966, int _argc1958, V T_1964, V i_1965, V _a1962, V _a1963, V[] _rest1959) => {
MC[] _mc2016 = _mc;
IC[] _ic1996 = _ic;
V cx_1967 = default;
V cy_1968 = default;
double dx_1969 = 0;
double dy_1970 = 0;
double q_1971 = 0;
double z0_1972 = 0;
double th0_1973 = 0;
double thN_1974 = 0;
double th_1975 = 0;
double fxs_1976 = 0;
double lf_1977 = 0;
Tup C0_1978 = default;
double hr2_1979 = 0;
double c2_1980 = 0;
double s2_1981 = 0;
double ct_1982 = 0;
V el_1983 = default;
V eb_1984 = default;
V TM_1985 = default;
V td_1986 = default;
Tup Hc_1987 = default;
double dC_1988 = 0;
V tr_1989 = default;
double f_1990 = 0;
double rho_1991 = 0;
double Rg_1992 = 0;
double ky_1993 = 0;
double o1_1994 = 0;
{ V _t1995 = GetC(T_1964, "c", ref _ic1996[1041]);
{ V _t1997 = ListOf(_t1995);
{ V _t1998 = GetIdx(_t1997, 0D);
cx_1967 = _t1998; }
{ V _t1999 = GetIdx(_t1997, 1D);
cy_1968 = _t1999; }
} }
dx_1969 = (ToNum(cx_1967) - ToNum(HX_946));
dy_1970 = (ToNum(cy_1968) - ToNum(HY_947));
q_1971 = ((1D - ((dx_1969 / ToNum(SR_949)) * (dx_1969 / ToNum(SR_949)))) - ((dy_1970 / ToNum(SRY_951)) * (dy_1970 / ToNum(SRY_951))));
z0_1972 = (ToNum(SR_949) * System.Math.Sqrt(Max(0.02, q_1971)));
th0_1973 = FdLibm.Atan2(dx_1969, z0_1972);
thN_1974 = (th0_1973 * 0.55);
th_1975 = (th0_1973 + yh_956);
fxs_1976 = ((0.64 + (0.36 * H393(FdLibm.Cos((thN_1974 + yh_956)), 0D, 1D))) / (0.64 + (0.36 * FdLibm.Cos(thN_1974))));
lf_1977 = (1D + (ToNum((GetC(T_1964, "lift", ref _ic1996[1042]) is var _t2000 && Truthy(_t2000) ? _t2000 : ((V)(0D)))) / ToNum(SR_949)));
C0_1978 = ((lf_1977 > 1D) ? CallT(sph_986, V.Undef, Add(HX_946, ((V)((dx_1969 * lf_1977)))), Add(HY_947, ((V)((dy_1970 * lf_1977)))), ((V)((z0_1972 * lf_1977)))) : CallT(sph_986, V.Undef, cx_1967, cy_1968));
hr2_1979 = ((ToNum(GetC(P_939, "htilt", ref _ic1996[1043])) * D2R_11) * 0.6);
c2_1980 = FdLibm.Cos(hr2_1979);
s2_1981 = FdLibm.Sin(hr2_1979);
ct_1982 = FdLibm.Cos(th_1975);
el_1983 = GetK(GetC(E_943, "tufts", ref _ic1996[1044]), i_1965);
eb_1984 = GetK(GetC(E_943, "tuftsB", ref _ic1996[1045]), i_1965);
TM_1985 = FnTup((V _arrowThis2009, int _argc2001, V x_2007, V y_2008, V _a2005, V _a2006, V[] _rest2002) => {
double lx_2010 = 0;
double ly_2011 = 0;
lx_2010 = ((ToNum(x_2007) - ToNum(cx_1967)) * fxs_1976);
ly_2011 = (ToNum(y_2008) - ToNum(cy_1968));
return new Tup(((V)((ToNum(Add(C0_1978.Get(0), ((V)((lx_2010 * c2_1980))))) - (ly_2011 * s2_1981)))), Add(Add(C0_1978.Get(1), ((V)((lx_2010 * s2_1981)))), ((V)((ly_2011 * c2_1980)))));
return default;
}, 2, "", true);
td_1986 = Call(toD_25, V.Undef, GetK(GetC(R_942, "tufts", ref _ic1996[1046]), i_1965), TM_1985);
Call(set_1000, V.Undef, el_1983, ((V)("d")), td_1986);
Call(set_1000, V.Undef, eb_1984, ((V)("d")), td_1986);
SetK((GetC(I_938, "tuftMap", ref _ic1996[1047]) is var _t2012 && Truthy(_t2012) ? _t2012 : SetC(I_938, "tuftMap", Arr(), ref _ic1996[1048])), i_1965, TM_1985);
if (Truthy((GetC(E_943, "tuftsW", ref _ic1996[1049]) is var _t2013 && !Truthy(_t2013) ? _t2013 : GetK(GetC(E_943, "tuftsW", ref _ic1996[1050]), i_1965)))) {
V Wt_2014 = default;
Wt_2014 = GetC(T_1964, "white", ref _ic1996[1051]);
Call(set_1000, V.Undef, GetK(GetC(E_943, "tuftsW", ref _ic1996[1052]), i_1965), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, Add(cx_1967, GetI(Wt_2014, 0)), Add(cy_1968, GetI(Wt_2014, 1)), GetI(Wt_2014, 2), GetI(Wt_2014, 2), ((V)(0D)), ((V)(10D))), TM_1985));
}
Hc_1987 = CallT(headT_984, V.Undef, HX_946, HY_947);
dC_1988 = Hypot((ToNum(C0_1978.Get(0)) - ToNum(Hc_1987.Get(0))), (ToNum(C0_1978.Get(1)) - ToNum(Hc_1987.Get(1))));
tr_1989 = (GetC(T_1964, "r", ref _ic1996[1053]) is var _t2015 && Truthy(_t2015) ? _t2015 : ((V)(9.5)));
f_1990 = H391(((0.26 - ct_1982) / 0.52));
rho_1991 = ((dC_1988 - ToNum(tr_1989)) + ((f_1990 * 2D) * ToNum(tr_1989)));
Rg_1992 = 60D;
ky_1993 = (ToNum(SRY_951) / ToNum(SR_949));
Call(set_1000, V.Undef, GetC(el_1983, "_g", ref _ic1996[1054]), ((V)("cx")), ((V)(H397(ToNum(Hc_1987.Get(0))))));
Call(set_1000, V.Undef, GetC(el_1983, "_g", ref _ic1996[1055]), ((V)("cy")), ((V)(H397(ToNum(Hc_1987.Get(1))))));
Call(set_1000, V.Undef, GetC(el_1983, "_g", ref _ic1996[1056]), ((V)("gradientTransform")), ((V)(JsStrBuf.Begin().S("translate(").N(H397(ToNum(Hc_1987.Get(0)))).S(" ").N(H397(ToNum(Hc_1987.Get(1)))).S(") scale(1 ").V(InvokeC(((V)(ky_1993)), "toFixed", ref _mc2016[165], ((V)(4D)))).S(") translate(").N(H397((-ToNum(Hc_1987.Get(0))))).S(" ").N(H397((-ToNum(Hc_1987.Get(1))))).S(")").End())));
o1_1994 = ((f_1990 > 0.001) ? H393((rho_1991 / Rg_1992), 0D, 1D) : 0D);
InvokeC(GetI(GetC(el_1983, "_s", ref _ic1996[1057]), 0), "setAttribute", ref _mc2016[167], ((V)("offset")), InvokeC(((V)(o1_1994)), "toFixed", ref _mc2016[166], ((V)(4D))));
InvokeC(GetI(GetC(el_1983, "_s", ref _ic1996[1058]), 1), "setAttribute", ref _mc2016[169], ((V)("offset")), InvokeC(((V)(((f_1990 > 0.001) ? H393(((rho_1991 + 1.8) / Rg_1992), 0D, 1D) : 0D))), "toFixed", ref _mc2016[168], ((V)(4D))));
Call(set_1000, V.Undef, el_1983, ((V)("opacity")), ((V)(1D)));
Call(set_1000, V.Undef, eb_1984, ((V)("opacity")), ((V)(H397(H391(((ct_1982 + 0.95) / 0.25))))));
return default;
}, 2, "", true));
}
InvokeC((GetC(E_943, "fx", ref _ic1024[1074]) is var _t2033 && Truthy(_t2033) ? _t2033 : Arr()), "forEach", ref _mc1255[171], Fn((V _arrowThis2025, int _argc2017, V el_2023, V i_2024, V _a2021, V _a2022, V[] _rest2018) => {
IC[] _ic2028 = _ic;
V fe_2026 = default;
V big_2027 = default;
fe_2026 = GetK(GetC(D_941, "faceExtra", ref _ic2028[1060]), i_2024);
big_2027 = (GetC(R_942, "fxBig", ref _ic2028[1061]) is var _t2029 && !Truthy(_t2029) ? _t2029 : GetK(GetC(R_942, "fxBig", ref _ic2028[1062]), i_2024));
Call(set_1000, V.Undef, el_2023, ((V)("d")), Call(toD_25, V.Undef, GetK(GetC(R_942, "fx", ref _ic2028[1063]), i_2024), (Truthy(GetC(fe_2026, "gloss", ref _ic2028[1066])) ? headT_984 : (Truthy(GetC(fe_2026, "hug", ref _ic2028[1065])) ? hugF_997 : (Truthy((big_2027 is var _t2030 && !Truthy(_t2030) ? _t2030 : (!(Truthy(GetC(fe_2026, "sph", ref _ic2028[1064]))) ? V.True : V.False))) ? wrapF_990 : face_988)))));
Call(set_1000, V.Undef, el_2023, ((V)("opacity")), ((V)(H397((ToNum((GetC(fe_2026, "op", ref _ic2028[1067]) is var _t2031 && Truthy(_t2031) ? _t2031 : ((V)(1D)))) * ToNum((Truthy(GetC(fe_2026, "gloss", ref _ic2028[1073])) ? ((V)(1D)) : (Truthy(GetC(fe_2026, "hug", ref _ic2028[1072])) ? Call(zc_992, V.Undef, HX_946, GetI(GetK(GetC(R_942, "fxC", ref _ic2028[1068]), i_2024), 1)) : (Truthy((big_2027 is var _t2032 && !Truthy(_t2032) ? _t2032 : (!(Truthy(GetC(fe_2026, "sph", ref _ic2028[1071]))) ? V.True : V.False))) ? ((V)(1D)) : Call(zc_992, V.Undef, GetI(GetK(GetC(R_942, "fxC", ref _ic2028[1069]), i_2024), 0), GetI(GetK(GetC(R_942, "fxC", ref _ic2028[1070]), i_2024), 1)))))))))));
return default;
}, 2, "", true));
Call(set_1000, V.Undef, GetC(E_943, "stripes", ref _ic1024[1075]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_942, "stripes", ref _ic1024[1076]), face_988));
Call(set_1000, V.Undef, GetC(E_943, "stripes", ref _ic1024[1077]), ((V)("opacity")), ((V)(H397(ToNum(Call(zc_992, V.Undef, ((V)(50D)), ((V)(21D))))))));
Call(set_1000, V.Undef, GetC(E_943, "back", ref _ic1024[1078]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_942, "back", ref _ic1024[1079]), FnTup((V _arrowThis2042, int _argc2034, V x_2040, V y_2041, V _a2038, V _a2039, V[] _rest2035) => {
return CallT(sph_986, V.Undef, x_2040, y_2041, ((V)("b")));
}, 2, "", true)));
Call(set_1000, V.Undef, GetC(E_943, "back", ref _ic1024[1080]), ((V)("opacity")), ((V)(H397(ToNum(Call(zc_992, V.Undef, (Truthy(GetC(D_941, "backAt", ref _ic1024[1082])) ? GetI(GetC(D_941, "backAt", ref _ic1024[1081]), 0) : ((V)(50D))), (Truthy(GetC(D_941, "backAt", ref _ic1024[1084])) ? GetI(GetC(D_941, "backAt", ref _ic1024[1083]), 1) : ((V)(23D))), ((V)("b"))))))));
if (Truthy(GetC(E_943, "snout", ref _ic1024[1085]))) {
V S0_2043 = default;
V la_2044 = default;
V lb_2045 = default;
V lc_2046 = default;
double dx_2047 = 0;
double dy_2048 = 0;
double q_2049 = 0;
V z0_2050 = default;
V pv_2051 = default;
V dep_2052 = default;
Tup C_2053 = default;
V ux_2054 = default;
V A_2055 = default;
double sv_2056 = 0;
double svv_2057 = 0;
V N0_2058 = default;
V nz_2059 = default;
double ny_2060 = 0;
Tup NC_2061 = default;
V na_2062 = default;
V nb_2063 = default;
V nc_2064 = default;
Tup HC_2065 = default;
S0_2043 = GetC(D_941, "snout", ref _ic1024[1086]);
{ V _t2066 = GetC(S0_2043, "r", ref _ic1024[1087]);
{ V _t2067 = ListOf(_t2066);
{ V _t2068 = GetIdx(_t2067, 0D);
la_2044 = _t2068; }
{ V _t2069 = GetIdx(_t2067, 1D);
lb_2045 = _t2069; }
{ V _t2070 = GetIdx(_t2067, 2D);
lc_2046 = _t2070; }
} }
dx_2047 = (ToNum(GetI(GetC(S0_2043, "c", ref _ic1024[1088]), 0)) - ToNum(HX_946));
dy_2048 = (ToNum(GetI(GetC(S0_2043, "c", ref _ic1024[1089]), 1)) - ToNum(HY_947));
q_2049 = ((1D - Pow((dx_2047 / ToNum(SR_949)), 2D)) - Pow((dy_2048 / ToNum(SRY_951)), 2D));
z0_2050 = Add(((V)(((q_2049 > 0D) ? (ToNum(SR_949) * System.Math.Sqrt(q_2049)) : 0D))), (GetC(S0_2043, "out", ref _ic1024[1090]) is var _t2071 && Truthy(_t2071) ? _t2071 : ((V)(0D))));
pv_2051 = FnTup((V _arrowThis2081, int _argc2072, V x_2078, V y_2079, V z_2080, V _a2077, V[] _rest2073) => {
double z1_2082 = 0;
z1_2082 = (((-ToNum(x_2078)) * syh_964) + (ToNum(z_2080) * cyh_963));
return new Tup(((V)(((ToNum(x_2078) * cyh_963) + (ToNum(z_2080) * syh_964)))), ((V)(((ToNum(y_2079) * cp_965) - ((z1_2082 * sp_966) * KY_952)))));
return default;
}, 3, "", true);
dep_2052 = Fn((V _arrowThis2092, int _argc2083, V x_2089, V y_2090, V z_2091, V _a2088, V[] _rest2084) => {
double z1_2093 = 0;
z1_2093 = (((-ToNum(x_2089)) * syh_964) + (ToNum(z_2091) * cyh_963));
return ((V)((((ToNum(y_2090) * sp_966) / KY_952) + (z1_2093 * cp_965))));
return default;
}, 3, "", true);
C_2053 = CallT(pv_2051, V.Undef, ((V)(dx_2047)), ((V)(dy_2048)), z0_2050);
ux_2054 = (GetC(S0_2043, "tilt", ref _ic1024[1091]) is var _t2094 && Truthy(_t2094) ? _t2094 : ((V)(0D)));
A_2055 = Arr(Call(pv_2051, V.Undef, la_2044, ((V)(0D)), ((V)(0D))), Call(pv_2051, V.Undef, ((V)(0D)), lb_2045, ((V)(0D))), Call(pv_2051, V.Undef, ((V)(0D)), ((V)((ToNum(lb_2045) * ToNum(ux_2054)))), lc_2046));
sv_2056 = H391((ToNum(Add(Call(dep_2052, V.Undef, ((V)(dx_2047)), ((V)(dy_2048)), z0_2050), ((V)(5D)))) / 4.5));
svv_2057 = sv_2056;
if (Truthy(GetC(S0_2043, "occlude", ref _ic1024[1092]))) {
V bk_2095 = default;
bk_2095 = (LtN(Call(dep_2052, V.Undef, ((V)(dx_2047)), ((V)(dy_2048)), z0_2050), 0D) ? V.True : V.False);
svv_2057 = 1D;
if (!SEq(bk_2095, GetC(I_938, "snBk", ref _ic1024[1093]))) {
V els_2096 = default;
V hg_2097 = default;
SetC(I_938, "snBk", bk_2095, ref _ic1024[1094]);
els_2096 = InvokeC(Arr(GetC(E_943, "snoutJ", ref _ic1024[1096]), GetC(E_943, "snout", ref _ic1024[1097]), GetC(E_943, "snoutN", ref _ic1024[1098]), GetC(E_943, "snoutH", ref _ic1024[1099])), "filter", ref _mc1255[172], GV("Boolean", ref _ic1024[1095]));
hg_2097 = GetC(GetC(E_943, "skull", ref _ic1024[1100]), "parentNode", ref _ic1024[1101]);
if (Truthy((bk_2095 is var _t2098 && !Truthy(_t2098) ? _t2098 : (SEq(GetC(I_938, "snAnchor", ref _ic1024[1102]), V.Undef) ? V.True : V.False)))) {
SetC(I_938, "snAnchor", GetC(GetIdx(els_2096, (ToNum(GetLen(els_2096)) - 1D)), "nextSibling", ref _ic1024[1103]), ref _ic1024[1104]);
}
InvokeC(els_2096, "forEach", ref _mc1255[174], Fn((V _arrowThis2106, int _argc2099, V el_2105, V _a2102, V _a2103, V _a2104, V[] _rest2100) => {
MC[] _mc2109 = _mc;
IC[] _ic2107 = _ic;
return InvokeC(hg_2097, "insertBefore", ref _mc2109[173], el_2105, (Truthy(bk_2095) ? GetC(E_943, "skull", ref _ic2107[1105]) : (GetC(I_938, "snAnchor", ref _ic2107[1106]) is var _t2108 && Truthy(_t2108) ? _t2108 : V.Null)));
}, 1, "", true));
}
}
Call(set_1000, V.Undef, GetC(E_943, "snout", ref _ic1024[1107]), ((V)("d")), Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, Add(HX_946, C_2053.Get(0)), Add(HY_947, C_2053.Get(1)), A_2055), headT_984));
Call(set_1000, V.Undef, GetC(E_943, "snout", ref _ic1024[1108]), ((V)("opacity")), ((V)(H397(svv_2057))));
if (Truthy(GetC(E_943, "snoutJ", ref _ic1024[1109]))) {
V J_2110 = default;
V ja_2111 = default;
V jb_2112 = default;
V jc_2113 = default;
double op_2114 = 0;
Tup JC_2115 = default;
V jt_2116 = default;
J_2110 = GetC(S0_2043, "jaw", ref _ic1024[1110]);
{ V _t2117 = GetC(J_2110, "r", ref _ic1024[1111]);
{ V _t2118 = ListOf(_t2117);
{ V _t2119 = GetIdx(_t2118, 0D);
ja_2111 = _t2119; }
{ V _t2120 = GetIdx(_t2118, 1D);
jb_2112 = _t2120; }
{ V _t2121 = GetIdx(_t2118, 2D);
jc_2113 = _t2121; }
} }
op_2114 = H393(ToNum(GetC(P_939, "open", ref _ic1024[1112])), 0D, 1D);
JC_2115 = CallT(pv_2051, V.Undef, ((V)(dx_2047)), ((V)(((dy_2048 + (ToNum(lb_2045) * 0.62)) + (op_2114 * ToNum((GetC(J_2110, "drop", ref _ic1024[1113]) is var _t2122 && Truthy(_t2122) ? _t2122 : ((V)(2.2)))))))), ((V)(((ToNum(z0_2050) - (ToNum(lc_2046) * 0.08)) - (op_2114 * 0.6)))));
jt_2116 = Add((GetC(J_2110, "tilt", ref _ic1024[1114]) is var _t2123 && Truthy(_t2123) ? _t2123 : ((V)(0D))), ((V)((op_2114 * ToNum((GetC(J_2110, "tiltOpen", ref _ic1024[1115]) is var _t2124 && Truthy(_t2124) ? _t2124 : ((V)(0.5))))))));
Call(set_1000, V.Undef, GetC(E_943, "snoutJ", ref _ic1024[1116]), ((V)("d")), Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, Add(HX_946, JC_2115.Get(0)), Add(HY_947, JC_2115.Get(1)), Arr(Call(pv_2051, V.Undef, ja_2111, ((V)(0D)), ((V)(0D))), Call(pv_2051, V.Undef, ((V)(0D)), jb_2112, ((V)(0D))), Call(pv_2051, V.Undef, ((V)(0D)), ((V)((ToNum(jc_2113) * ToNum(jt_2116)))), jc_2113))), headT_984));
Call(set_1000, V.Undef, GetC(E_943, "snoutJ", ref _ic1024[1117]), ((V)("opacity")), ((V)(H397(svv_2057))));
}
N0_2058 = (GetC(S0_2043, "nose", ref _ic1024[1118]) is var _t2125 && Truthy(_t2125) ? _t2125 : Lit(ref _sh[17], _ln[17], Arr(((V)(2.5)), ((V)(2D)), ((V)(1.6)))));
nz_2059 = Add(z0_2050, ((V)((ToNum(lc_2046) * 0.9))));
ny_2060 = ((dy_2048 + ((ToNum(lb_2045) * ToNum(ux_2054)) * 0.9)) - (ToNum(lb_2045) * 0.12));
NC_2061 = CallT(pv_2051, V.Undef, ((V)(dx_2047)), ((V)(ny_2060)), nz_2059);
{ V _t2126 = GetC(N0_2058, "r", ref _ic1024[1119]);
{ V _t2127 = ListOf(_t2126);
{ V _t2128 = GetIdx(_t2127, 0D);
na_2062 = _t2128; }
{ V _t2129 = GetIdx(_t2127, 1D);
nb_2063 = _t2129; }
{ V _t2130 = GetIdx(_t2127, 2D);
nc_2064 = _t2130; }
} }
Call(set_1000, V.Undef, GetC(E_943, "snoutN", ref _ic1024[1120]), ((V)("d")), Call(toD_25, V.Undef, Call(ellAx_30, V.Undef, Add(HX_946, NC_2061.Get(0)), Add(HY_947, NC_2061.Get(1)), Arr(Call(pv_2051, V.Undef, na_2062, ((V)(0D)), ((V)(0D))), Call(pv_2051, V.Undef, ((V)(0D)), nb_2063, ((V)(0D))), Call(pv_2051, V.Undef, ((V)(0D)), ((V)(0D)), nc_2064))), headT_984));
Call(set_1000, V.Undef, GetC(E_943, "snoutN", ref _ic1024[1121]), ((V)("opacity")), ((V)(H397(svv_2057))));
HC_2065 = CallT(pv_2051, V.Undef, ((V)((dx_2047 - (ToNum(na_2062) * 0.35)))), ((V)((ny_2060 - (ToNum(nb_2063) * 0.4)))), Add(nz_2059, ((V)((ToNum(nc_2064) * 0.6)))));
Call(set_1000, V.Undef, GetC(E_943, "snoutH", ref _ic1024[1122]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, Add(HX_946, HC_2065.Get(0)), Add(HY_947, HC_2065.Get(1)), ((V)((ToNum(na_2062) * 0.32))), ((V)((ToNum(nb_2063) * 0.26))), ((V)(0D)), ((V)(6D))), headT_984));
Call(set_1000, V.Undef, GetC(E_943, "snoutH", ref _ic1024[1123]), ((V)("opacity")), ((V)(H397((Truthy(GetC(S0_2043, "occlude", ref _ic1024[1125])) ? (Truthy(GetC(I_938, "snBk", ref _ic1024[1124])) ? 0D : (0.75 * H391((ToNum(Add(Call(dep_2052, V.Undef, ((V)(dx_2047)), ((V)(dy_2048)), z0_2050), ((V)(2D)))) / 4D)))) : (sv_2056 * 0.75))))));
SetC(GetC(I_938, "W", ref _ic1024[1126]), "nose", Call(headT_984, V.Undef, Add(HX_946, NC_2061.Get(0)), Add(HY_947, NC_2061.Get(1))), ref _ic1024[1127]);
}
NS0_1008 = (GetC(D_941, "nose", ref _ic1024[1128]) is var _t2131 && Truthy(_t2131) ? _t2131 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))));
Call(set_1000, V.Undef, GetC(E_943, "nose", ref _ic1024[1129]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_942, "nose", ref _ic1024[1130]), face_988));
Call(set_1000, V.Undef, GetC(E_943, "nose", ref _ic1024[1131]), ((V)("opacity")), ((V)(H397(ToNum(Call(zc_992, V.Undef, GetI(NS0_1008, 0), GetI(NS0_1008, 1)))))));
if (Truthy(GetC(E_943, "noseHL", ref _ic1024[1132]))) {
Call(set_1000, V.Undef, GetC(E_943, "noseHL", ref _ic1024[1133]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_942, "noseHL", ref _ic1024[1134]), face_988));
Call(set_1000, V.Undef, GetC(E_943, "noseHL", ref _ic1024[1135]), ((V)("opacity")), ((V)(H397((0.7 * ToNum(Call(zc_992, V.Undef, GetI(NS0_1008, 0), GetI(NS0_1008, 1))))))));
}
sm_1009 = H393(ToNum(GetC(P_939, "smile", ref _ic1024[1136])), 0D, 1D);
decal_1010 = Fn((V _arrowThis2141, int _argc2132, V F_2138, V cx_2139, V cy_2140, V _a2137, V[] _rest2133) => {
double e_2142 = 0;
double k_2143 = 0;
Tup C_2144 = default;
Tup a_2145 = default;
Tup b_2146 = default;
Tup c_2147 = default;
Tup d_2148 = default;
Tup h1_2149 = default;
Tup h2_2150 = default;
Tup h3_2151 = default;
Tup h4_2152 = default;
V mul_2153 = default;
V J_2154 = default;
V Hm_2155 = default;
V dt_2156 = default;
Tup m_2157 = default;
double e1_2158 = 0;
double f1_2159 = 0;
double g1_2160 = 0;
double k1_2161 = 0;
double q1_2162 = 0;
double q2_2163 = 0;
double a1_2164 = 0;
double a2_2165 = 0;
double th_2166 = 0;
double ph2_2167 = 0;
double s1_2168 = 0;
double s2_2169 = 0;
double cf_2170 = 0;
double sf_2171 = 0;
double ct_2172 = 0;
double st_2173 = 0;
Tup M_2174 = default;
e_2142 = 0.5;
k_2143 = (1D / (2D * e_2142));
C_2144 = CallT(F_2138, V.Undef, cx_2139, cy_2140);
a_2145 = CallT(F_2138, V.Undef, Add(cx_2139, ((V)(e_2142))), cy_2140);
b_2146 = CallT(F_2138, V.Undef, ((V)((ToNum(cx_2139) - e_2142))), cy_2140);
c_2147 = CallT(F_2138, V.Undef, cx_2139, Add(cy_2140, ((V)(e_2142))));
d_2148 = CallT(F_2138, V.Undef, cx_2139, ((V)((ToNum(cy_2140) - e_2142))));
h1_2149 = CallT(headT_984, V.Undef, Add(cx_2139, ((V)(e_2142))), cy_2140);
h2_2150 = CallT(headT_984, V.Undef, ((V)((ToNum(cx_2139) - e_2142))), cy_2140);
h3_2151 = CallT(headT_984, V.Undef, cx_2139, Add(cy_2140, ((V)(e_2142))));
h4_2152 = CallT(headT_984, V.Undef, cx_2139, ((V)((ToNum(cy_2140) - e_2142))));
mul_2153 = Fn((V _arrowThis2183, int _argc2175, V A_2181, V B_2182, V _a2179, V _a2180, V[] _rest2176) => {
return Arr(((V)(((ToNum(GetI(A_2181, 0)) * ToNum(GetI(B_2182, 0))) + (ToNum(GetI(A_2181, 1)) * ToNum(GetI(B_2182, 2)))))), ((V)(((ToNum(GetI(A_2181, 0)) * ToNum(GetI(B_2182, 1))) + (ToNum(GetI(A_2181, 1)) * ToNum(GetI(B_2182, 3)))))), ((V)(((ToNum(GetI(A_2181, 2)) * ToNum(GetI(B_2182, 0))) + (ToNum(GetI(A_2181, 3)) * ToNum(GetI(B_2182, 2)))))), ((V)(((ToNum(GetI(A_2181, 2)) * ToNum(GetI(B_2182, 1))) + (ToNum(GetI(A_2181, 3)) * ToNum(GetI(B_2182, 3)))))));
}, 2, "", true);
J_2154 = Arr(((V)(((ToNum(a_2145.Get(0)) - ToNum(b_2146.Get(0))) * k_2143))), ((V)(((ToNum(c_2147.Get(0)) - ToNum(d_2148.Get(0))) * k_2143))), ((V)(((ToNum(a_2145.Get(1)) - ToNum(b_2146.Get(1))) * k_2143))), ((V)(((ToNum(c_2147.Get(1)) - ToNum(d_2148.Get(1))) * k_2143))));
Hm_2155 = Arr(((V)(((ToNum(h1_2149.Get(0)) - ToNum(h2_2150.Get(0))) * k_2143))), ((V)(((ToNum(h3_2151.Get(0)) - ToNum(h4_2152.Get(0))) * k_2143))), ((V)(((ToNum(h1_2149.Get(1)) - ToNum(h2_2150.Get(1))) * k_2143))), ((V)(((ToNum(h3_2151.Get(1)) - ToNum(h4_2152.Get(1))) * k_2143))));
dt_2156 = (((V)(((ToNum(GetI(Hm_2155, 0)) * ToNum(GetI(Hm_2155, 3))) - (ToNum(GetI(Hm_2155, 1)) * ToNum(GetI(Hm_2155, 2)))))) is var _t2184 && Truthy(_t2184) ? _t2184 : ((V)(1D)));
m_2157 = CallT(mul_2153, V.Undef, Arr(((V)((ToNum(GetI(Hm_2155, 3)) / ToNum(dt_2156)))), ((V)(((-ToNum(GetI(Hm_2155, 1))) / ToNum(dt_2156)))), ((V)(((-ToNum(GetI(Hm_2155, 2))) / ToNum(dt_2156)))), ((V)((ToNum(GetI(Hm_2155, 0)) / ToNum(dt_2156))))), J_2154);
e1_2158 = (ToNum(Add(m_2157.Get(0), m_2157.Get(3))) / 2D);
f1_2159 = ((ToNum(m_2157.Get(0)) - ToNum(m_2157.Get(3))) / 2D);
g1_2160 = (ToNum(Add(m_2157.Get(2), m_2157.Get(1))) / 2D);
k1_2161 = ((ToNum(m_2157.Get(2)) - ToNum(m_2157.Get(1))) / 2D);
q1_2162 = Hypot(e1_2158, k1_2161);
q2_2163 = Hypot(f1_2159, g1_2160);
a1_2164 = FdLibm.Atan2(g1_2160, f1_2159);
a2_2165 = FdLibm.Atan2(k1_2161, e1_2158);
th_2166 = ((a2_2165 - a1_2164) / 2D);
ph2_2167 = ((a2_2165 + a1_2164) / 2D);
s1_2168 = Min((q1_2162 + q2_2163), 1D);
s2_2169 = (Sign((q1_2162 - q2_2163)) * Min(System.Math.Abs((q1_2162 - q2_2163)), 1D));
cf_2170 = FdLibm.Cos(ph2_2167);
sf_2171 = FdLibm.Sin(ph2_2167);
ct_2172 = FdLibm.Cos(th_2166);
st_2173 = FdLibm.Sin(th_2166);
M_2174 = CallT(mul_2153, V.Undef, Hm_2155, Call(mul_2153, V.Undef, Arr(((V)((cf_2170 * s1_2168))), ((V)(((-sf_2171) * s2_2169))), ((V)((sf_2171 * s1_2168))), ((V)((cf_2170 * s2_2169)))), Arr(((V)(ct_2172)), ((V)((-st_2173))), ((V)(st_2173)), ((V)(ct_2172)))));
return FnTup((V _arrowThis2193, int _argc2185, V x_2191, V y_2192, V _a2189, V _a2190, V[] _rest2186) => {
double u_2194 = 0;
double v_2195 = 0;
u_2194 = (ToNum(x_2191) - ToNum(cx_2139));
v_2195 = (ToNum(y_2192) - ToNum(cy_2140));
return new Tup(Add(Add(C_2144.Get(0), ((V)((ToNum(M_2174.Get(0)) * u_2194)))), ((V)((ToNum(M_2174.Get(1)) * v_2195)))), Add(Add(C_2144.Get(1), ((V)((ToNum(M_2174.Get(2)) * u_2194)))), ((V)((ToNum(M_2174.Get(3)) * v_2195)))));
return default;
}, 2, "", true);
return default;
}, 3, "", true);
CK_1011 = (GetC(D_941, "cheekR", ref _ic1024[1137]) is var _t2196 && Truthy(_t2196) ? _t2196 : Arr(((V)(4D)), ((V)(2.6))));
InvokeC((GetC(D_941, "cheeks", ref _ic1024[1143]) is var _t2213 && Truthy(_t2213) ? _t2213 : Arr(Arr(((V)(33D)), ((V)(56D))), Arr(((V)(67D)), ((V)(56D))))), "forEach", ref _mc1255[175], Fn((V _arrowThis2209, int _argc2197, V _a2199, V i_2203, V _a2201, V _a2202, V[] _rest2198) => {
IC[] _ic2212 = _ic;
double cy_2210 = 0;
double pk_2211 = 0;
V cx_2206 = default;
V cy0_2208 = default;
{ V _t2204 = ListOf(_a2199);
{ V _t2205 = GetIdx(_t2204, 0D);
cx_2206 = _t2205; }
{ V _t2207 = GetIdx(_t2204, 1D);
cy0_2208 = _t2207; }
}
cy_2210 = (ToNum(cy0_2208) - (sm_1009 * 0.6));
pk_2211 = (1D + (Max(0D, pf_1001) * 0.35));
Call(set_1000, V.Undef, GetK(GetC(E_943, "cheeks", ref _ic2212[1138]), i_2203), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, Add(cx_2206, ((V)((((Truthy(i_2203) ? 1D : (-1D)) * Max(0D, pf_1001)) * 1.2)))), ((V)(cy_2210)), ((V)(((ToNum(GetI(CK_1011, 0)) * (1D + (sm_1009 * 0.08))) * pk_2211))), ((V)((ToNum(GetI(CK_1011, 1)) * pk_2211))), ((V)(0D)), ((V)(8D))), (Truthy(GetC(D_941, "hugCheeks", ref _ic2212[1139])) ? Call(decal_1010, V.Undef, hugF_997, cx_2206, ((V)(cy_2210))) : face_988)));
Call(set_1000, V.Undef, GetK(GetC(E_943, "cheeks", ref _ic2212[1140]), i_2203), ((V)("opacity")), ((V)(H397((H393((((0.5 + (H393(ToNum(GetC(P_939, "blush", ref _ic2212[1141])), 0D, 1D) * 0.45)) + (Max(0D, pf_1001) * 0.25)) + (rd_1004 * 0.3)), 0D, 1D) * ToNum(Call(zc_992, V.Undef, (Truthy(GetC(D_941, "hugCheeks", ref _ic2212[1142])) ? HX_946 : cx_2206), ((V)(cy_2210)))))))));
return default;
}, 2, "", true));
ox_1012 = (ToNum(GetC(P_939, "lx", ref _ic1024[1144])) * 2.6);
oy_1013 = (ToNum(GetC(P_939, "ly", ref _ic1024[1145])) * 2.2);
ws_1014 = (1D + (H393(ToNum(GetC(P_939, "wide", ref _ic1024[1146])), 0D, 1D) * 0.22));
h_1015 = H393(ToNum(GetC(P_939, "hap", ref _ic1024[1147])), 0D, 1D);
qz_1016 = H393(ToNum(GetC(P_939, "sqz", ref _ic1024[1148])), 0D, 1D);
cr_1017 = (H393(ToNum(GetC(P_939, "cross", ref _ic1024[1149])), 0D, 1D) * 1.8);
ty_1018 = H393(ToNum(GetC(P_939, "teary", ref _ic1024[1150])), 0D, 1D);
SetC(I_938, "eyeW", Arr(), ref _ic1024[1151]);
InvokeC(GetC(D_941, "eyes", ref _ic1024[1174]), "forEach", ref _mc1255[177], Fn((V _arrowThis2226, int _argc2214, V _a2216, V i_2220, V _a2218, V _a2219, V[] _rest2215) => {
MC[] _mc2262 = _mc;
IC[] _ic2240 = _ic;
double c_2227 = 0;
double dir_2228 = 0;
V cx_2229 = default;
double cy_2230 = 0;
double r_2231 = 0;
V o_2232 = default;
V face_2233 = default;
double sl_2234 = 0;
double @out_2235 = 0;
V eD_2236 = default;
double ha_2237 = 0;
double hk_2238 = 0;
double hd_2239 = 0;
V ex_2223 = default;
V ey_2225 = default;
{ V _t2221 = ListOf(_a2216);
{ V _t2222 = GetIdx(_t2221, 0D);
ex_2223 = _t2222; }
{ V _t2224 = GetIdx(_t2221, 1D);
ey_2225 = _t2224; }
}
c_2227 = (H393(Max(ToNum(GetC(P_939, "close", ref _ic2240[1152])), ToNum((Truthy(i_2220) ? GetC(P_939, "winkR", ref _ic2240[1153]) : GetC(P_939, "winkL", ref _ic2240[1154])))), 0D, 1D) * (1D - H391((h_1015 * 1.6))));
dir_2228 = (Truthy(i_2220) ? (-1D) : 1D);
cx_2229 = Add(Add(ex_2223, ((V)(ox_1012))), ((V)((dir_2228 * cr_1017))));
cy_2230 = (ToNum(Add(ey_2225, ((V)(oy_1013)))) - (h_1015 * 0.8));
r_2231 = (ToNum(GetC(D_941, "eyeR", ref _ic2240[1155])) * ws_1014);
o_2232 = GetK(GetC(E_943, "eyes", ref _ic2240[1156]), i_2220);
face_2233 = (Truthy(((GetC(D_941, "eyeDome", ref _ic2240[1158]) is var _t2241 && !Truthy(_t2241) ? _t2241 : GetC(I_938, "tuftMap", ref _ic2240[1159])) is var _t2242 && !Truthy(_t2242) ? _t2242 : GetK(GetC(I_938, "tuftMap", ref _ic2240[1160]), i_2220))) ? GetK(GetC(I_938, "tuftMap", ref _ic2240[1157]), i_2220) : face0_989);
sl_2234 = (H393(ToNum(GetC(P_939, "sl", ref _ic2240[1161])), 0D, 1D) * 0.32);
@out_2235 = (Truthy(i_2220) ? 1D : (-1D));
eD_2236 = Call(toD_25, V.Undef, Call(ellS_22, V.Undef, cx_2229, ((V)(cy_2230)), ((V)(r_2231)), ((V)(r_2231)), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis2251, int _argc2243, V x_2249, V y_2250, V _a2247, V _a2248, V[] _rest2244) => {
double dy_2252 = 0;
double ce_2253 = 0;
V X_2254 = default;
double Y_2255 = 0;
dy_2252 = (ToNum(y_2250) - cy_2230);
ce_2253 = H393((c_2227 + (sl_2234 * (0.5 + (((0.5 * @out_2235) * (ToNum(x_2249) - ToNum(cx_2229))) / r_2231)))), 0D, 1D);
X_2254 = x_2249;
Y_2255 = (cy_2230 + (dy_2252 * ((dy_2252 < 0D) ? (1D - (2D * ce_2253)) : (1D - (2D * h_1015)))));
if ((qz_1016 > 0D)) {
double cu_2256 = 0;
double u_2257 = 0;
cu_2256 = H393(((ToNum(x_2249) - ToNum(cx_2229)) / r_2231), (-1D), 1D);
u_2257 = ((dir_2228 > 0D) ? ((cu_2256 + 1D) / 2D) : ((1D - cu_2256) / 2D));
X_2254 = Call(lerp_15, V.Undef, X_2254, Add(cx_2229, ((V)(((dir_2228 * ((-0.8) + (u_2257 * 1.4))) * r_2231)))), ((V)(qz_1016)));
Y_2255 = H2258(Y_2255, (cy_2230 + (((Sign(dy_2252) * (1D - u_2257)) * 0.6) * r_2231)), qz_1016);
}
return CallT(face_2233, V.Undef, X_2254, ((V)(Y_2255)));
return default;
}, 2, "", true));
Call(set_1000, V.Undef, GetC(o_2232, "e", ref _ic2240[1162]), ((V)("d")), eD_2236);
Call(set_1000, V.Undef, GetC(o_2232, "clip", ref _ic2240[1163]), ((V)("d")), eD_2236);
Call(set_1000, V.Undef, GetC(o_2232, "e", ref _ic2240[1164]), ((V)("stroke-width")), ((V)(H397((1.3 * Max(H391(((c_2227 - 0.5) / 0.45)), H391(((h_1015 - 0.5) / 0.45)), H391((qz_1016 * 1.6))))))));
ha_2237 = (((1D - H391(((c_2227 - 0.4) / 0.25))) * (1D - H391(((h_1015 - 0.12) / 0.3)))) * (1D - H391((qz_1016 * 2.5))));
hk_2238 = (ws_1014 * (1D + (ty_1018 * 0.4)));
hd_2239 = ((c_2227 * r_2231) * 0.7);
Call(set_1000, V.Undef, GetC(o_2232, "h1", ref _ic2240[1165]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, ((V)((ToNum(cx_2229) - (1.7 * ws_1014)))), ((V)(((cy_2230 - (1.9 * ws_1014)) + hd_2239))), ((V)((1.8 * hk_2238))), ((V)((1.8 * hk_2238))), ((V)(0D)), ((V)(6D))), face_2233));
Call(set_1000, V.Undef, GetC(o_2232, "h2", ref _ic2240[1166]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, Add(cx_2229, ((V)((1.8 * ws_1014)))), ((V)((cy_2230 + (1.6 * ws_1014)))), ((V)((0.7 * hk_2238))), ((V)((0.7 * hk_2238))), ((V)(0D)), ((V)(6D))), face_2233));
Call(set_1000, V.Undef, GetC(o_2232, "tp", ref _ic2240[1167]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, cx_2229, ((V)((cy_2230 + (r_2231 * 0.8)))), ((V)(r_2231)), ((V)((r_2231 * 0.42))), ((V)(0D)), ((V)(8D))), face_2233));
Call(set_1000, V.Undef, GetC(o_2232, "tp", ref _ic2240[1168]), ((V)("opacity")), ((V)(H397((((ty_1018 * 0.85) * (1D - qz_1016)) * (1D - H391((c_2227 * 1.5))))))));
Call(set_1000, V.Undef, GetC(o_2232, "h1", ref _ic2240[1169]), ((V)("opacity")), ((V)(H397(ha_2237))));
Call(set_1000, V.Undef, GetC(o_2232, "h2", ref _ic2240[1170]), ((V)("opacity")), ((V)(H397((ha_2237 * 0.9)))));
Call(set_1000, V.Undef, GetC(o_2232, "g", ref _ic2240[1171]), ((V)("opacity")), ((V)(H397(ToNum(Call(zc_992, V.Undef, cx_2229, ((V)(cy_2230))))))));
PushC(GetC(I_938, "eyeW", ref _ic2240[1172]), ref _mc2262[176], Call(face_2233, V.Undef, cx_2229, ((V)(cy_2230))));
SetK(GetC(I_938, "W", ref _ic2240[1173]), ((V)((Truthy(i_2220) ? "eyeR" : "eyeL"))), Call(face_2233, V.Undef, cx_2229, ((V)(cy_2230))));
return default;
}, 2, "", true));
{
V MX0_2263 = default;
V MY0_2264 = default;
V MH0_2265 = default;
V mk0_2266 = default;
double op_2267 = 0;
double fr_2268 = 0;
double mw_2269 = 0;
double hw_2270 = 0;
V y0_2271 = default;
double d_2272 = 0;
double ym_2273 = 0;
V lip_2274 = default;
V mv_2275 = default;
double tg_2276 = 0;
{ V _t2277 = (GetC(D_941, "mouth", ref _ic1024[1175]) is var _t2278 && Truthy(_t2278) ? _t2278 : Arr(((V)(50D)), ((V)(58D)), ((V)(3.5))));
{ V _t2279 = ListOf(_t2277);
{ V _t2280 = GetIdx(_t2279, 0D);
MX0_2263 = _t2280; }
{ V _t2281 = GetIdx(_t2279, 1D);
MY0_2264 = _t2281; }
{ V _t2282 = GetIdx(_t2279, 2D);
MH0_2265 = _t2282; }
} }
mk0_2266 = (!GetC(D_941, "mouthD", ref _ic1024[1177]).IsNullish ? GetC(D_941, "mouthD", ref _ic1024[1176]) : ((V)((ToNum(MH0_2265) / 3.5))));
op_2267 = H393(ToNum(GetC(P_939, "open", ref _ic1024[1178])), 0D, 1D);
fr_2268 = H393(ToNum(GetC(P_939, "frown", ref _ic1024[1179])), 0D, 1D);
mw_2269 = (ToNum(GetC(P_939, "mw", ref _ic1024[1180])) * (1D + (sm_1009 * 0.12)));
hw_2270 = ((ToNum(MH0_2265) * mw_2269) * (1D + (op_2267 * 0.3)));
y0_2271 = Add(MY0_2264, ((V)(((((-sm_1009) * 0.5) + (fr_2268 * 1.3)) * ToNum(mk0_2266)))));
d_2272 = ((((2.3 * (1D + (sm_1009 * 0.45))) - (fr_2268 * 4D)) * (1D - (op_2267 * 0.55))) * ToNum(mk0_2266));
ym_2273 = (ToNum(MY0_2264) - ((fr_2268 * 0.2) * ToNum(mk0_2266)));
lip_2274 = ((V)((Truthy(GetC(D_941, "mouthOne", ref _ic1024[1181])) ? JsStrBuf.Begin().S("M").N(H397((ToNum(MX0_2263) - hw_2270))).S(" ").N(H397(ToNum(y0_2271))).S(" Q").N(H397(ToNum(MX0_2263))).S(" ").N(H397(ToNum(Add(y0_2271, ((V)((d_2272 * 2.2))))))).S(" ").N(H397(ToNum(Add(MX0_2263, ((V)(hw_2270)))))).S(" ").N(H397(ToNum(y0_2271))).End() : JsStrBuf.Begin().S("M").N(H397((ToNum(MX0_2263) - hw_2270))).S(" ").N(H397(ToNum(y0_2271))).S(" Q").N(H397((ToNum(MX0_2263) - (hw_2270 / 2D)))).S(" ").N(H397(ToNum(Add(y0_2271, ((V)(d_2272)))))).S(" ").N(H397(ToNum(MX0_2263))).S(" ").N(H397(ym_2273)).S(" Q").N(H397(ToNum(Add(MX0_2263, ((V)((hw_2270 / 2D))))))).S(" ").N(H397((ym_2273 + d_2272))).S(" ").N(H397(ToNum(Add(MX0_2263, ((V)(hw_2270)))))).S(" ").N(H397(ToNum(y0_2271))).End())));
mv_2275 = Call(zc_992, V.Undef, MX0_2263, MY0_2264);
Call(set_1000, V.Undef, GetC(E_943, "mouth", ref _ic1024[1182]), ((V)("d")), Call(toD_25, V.Undef, Call(parsePath_21, V.Undef, lip_2274), face_988));
Call(set_1000, V.Undef, GetC(E_943, "mouth", ref _ic1024[1183]), ((V)("opacity")), ((V)(H397(ToNum(mv_2275)))));
if ((op_2267 > 0.03)) {
Call(set_1000, V.Undef, GetC(E_943, "mopen", ref _ic1024[1184]), ((V)("d")), Call(toD_25, V.Undef, Call(parsePath_21, V.Undef, ((V)(JsStrBuf.Begin().V(lip_2274).S(" C").N(H397(ToNum(Add(MX0_2263, ((V)(hw_2270)))))).S(" ").N(H397(ToNum(Add(y0_2271, ((V)(((op_2267 * 8D) * ToNum(mk0_2266)))))))).S(" ").N(H397((ToNum(MX0_2263) - hw_2270))).S(" ").N(H397(ToNum(Add(y0_2271, ((V)(((op_2267 * 8D) * ToNum(mk0_2266)))))))).S(" ").N(H397((ToNum(MX0_2263) - hw_2270))).S(" ").N(H397(ToNum(y0_2271))).S("Z").End()))), face_988));
Call(set_1000, V.Undef, GetC(E_943, "tongue", ref _ic1024[1185]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, MX0_2263, Add(y0_2271, ((V)(((op_2267 * 4.2) * ToNum(mk0_2266))))), ((V)((((2.3 * op_2267) * mw_2269) * ToNum(mk0_2266)))), ((V)(((1.4 * op_2267) * ToNum(mk0_2266)))), ((V)(0D)), ((V)(8D))), face_988));
Call(set_1000, V.Undef, GetC(E_943, "mopen", ref _ic1024[1186]), ((V)("opacity")), ((V)(H397(ToNum(mv_2275)))));
Call(set_1000, V.Undef, GetC(E_943, "tongue", ref _ic1024[1187]), ((V)("opacity")), ((V)(H397(ToNum(mv_2275)))));
} else {
Call(set_1000, V.Undef, GetC(E_943, "mopen", ref _ic1024[1188]), ((V)("opacity")), ((V)(0D)));
Call(set_1000, V.Undef, GetC(E_943, "tongue", ref _ic1024[1189]), ((V)("opacity")), ((V)(0D)));
}
tg_2276 = H393(ToNum(GetC(P_939, "tongue", ref _ic1024[1190])), 0D, 1D);
Call(set_1000, V.Undef, GetC(E_943, "tout", ref _ic1024[1191]), ((V)("opacity")), ((V)(H397((ToNum(mv_2275) * H391((tg_2276 * 3D)))))));
if ((tg_2276 > 0.02)) {
Call(set_1000, V.Undef, GetC(E_943, "tout", ref _ic1024[1192]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, MX0_2263, Add(y0_2271, ((V)(((1.3 + (tg_2276 * 1.9)) * ToNum(mk0_2266))))), ((V)(((2.2 * (1D + (tg_2276 * 0.15))) * ToNum(mk0_2266)))), ((V)(((1D + (tg_2276 * 1.7)) * ToNum(mk0_2266)))), ((V)(0D)), ((V)(8D))), face_988));
}
}
{
V M0_2283 = default;
V N0_2284 = default;
M0_2283 = (GetC(D_941, "mouth", ref _ic1024[1193]) is var _t2285 && Truthy(_t2285) ? _t2285 : Arr(((V)(50D)), ((V)(58D))));
N0_2284 = (GetC(D_941, "nose", ref _ic1024[1194]) is var _t2286 && Truthy(_t2286) ? _t2286 : Arr(((V)(50D)), ((V)(54D))));
SetC(GetC(I_938, "W", ref _ic1024[1195]), "mouth", Call(face_988, V.Undef, GetI(M0_2283, 0), GetI(M0_2283, 1)), ref _ic1024[1196]);
if (!(Truthy(GetC(D_941, "snout", ref _ic1024[1197])))) {
SetC(GetC(I_938, "W", ref _ic1024[1198]), "nose", Call(face_988, V.Undef, GetI(N0_2284, 0), GetI(N0_2284, 1)), ref _ic1024[1199]);
}
}
SetC(GetC(I_938, "W", ref _ic1024[1200]), "body", Call(glob_978, V.Undef, ((V)(50D)), ((V)(78D))), ref _ic1024[1201]);
SetC(GetC(I_938, "W", ref _ic1024[1202]), "belly", Call(glob_978, V.Undef, ((V)(50D)), ((V)(83D))), ref _ic1024[1203]);
SetC(GetC(I_938, "W", ref _ic1024[1204]), "sideL", Call(glob_978, V.Undef, ((V)(30D)), ((V)(78D))), ref _ic1024[1205]);
SetC(GetC(I_938, "W", ref _ic1024[1206]), "sideR", Call(glob_978, V.Undef, ((V)(70D)), ((V)(78D))), ref _ic1024[1207]);
wk_1019 = H393(ToNum((GetC(P_939, "wsk", ref _ic1024[1208]) is var _t2287 && Truthy(_t2287) ? _t2287 : ((V)(0D)))), 0D, 1D);
wFold_1020 = Fn((V _arrowThis2296, int _argc2288, V w_2294, V sg_2295, V _a2292, V _a2293, V[] _rest2289) => {
MC[] _mc2327 = _mc;
IC[] _ic2302 = _ic;
V r0_2297 = default;
double a_2298 = 0;
double ca_2299 = 0;
double sa_2300 = 0;
double k_2301 = 0;
r0_2297 = GetI(GetC(GetI(w_2294, 0), "p", ref _ic2302[1209]), 0);
a_2298 = ((0.34 * wk_1019) * ToNum(sg_2295));
ca_2299 = FdLibm.Cos(a_2298);
sa_2300 = FdLibm.Sin(a_2298);
k_2301 = (1D - (0.5 * wk_1019));
return InvokeC(w_2294, "map", ref _mc2327[179], Fn((V _arrowThis2310, int _argc2303, V g_2309, V _a2306, V _a2307, V _a2308, V[] _rest2304) => {
MC[] _mc2326 = _mc;
IC[] _ic2311 = _ic;
return (SEqS(GetC(g_2309, "c", ref _ic2311[1212]), "Z") ? g_2309 : Lit(ref _sh[18], _ln[18], GetC(g_2309, "c", ref _ic2311[1210]), InvokeC(GetC(g_2309, "p", ref _ic2311[1211]), "map", ref _mc2326[178], FnTup((V _arrowThis2323, int _argc2312, V _a2314, V _a2315, V _a2316, V _a2317, V[] _rest2313) => {
double dx_2324 = 0;
double dy_2325 = 0;
V x_2320 = default;
V y_2322 = default;
{ V _t2318 = ListOf(_a2314);
{ V _t2319 = GetIdx(_t2318, 0D);
x_2320 = _t2319; }
{ V _t2321 = GetIdx(_t2318, 1D);
y_2322 = _t2321; }
}
dx_2324 = ((ToNum(x_2320) - ToNum(GetI(r0_2297, 0))) * k_2301);
dy_2325 = ((ToNum(y_2322) - ToNum(GetI(r0_2297, 1))) * k_2301);
return new Tup(((V)((ToNum(Add(GetI(r0_2297, 0), ((V)((dx_2324 * ca_2299))))) - (dy_2325 * sa_2300)))), Add(Add(GetI(r0_2297, 1), ((V)((dx_2324 * sa_2300)))), ((V)((dy_2325 * ca_2299)))));
return default;
}, 1, "", true))));
}, 1, "", true));
return default;
}, 2, "", true);
InvokeC(GetC(R_942, "wh", ref _ic1024[1215]), "forEach", ref _mc1255[180], Fn((V _arrowThis2336, int _argc2328, V w_2334, V i_2335, V _a2332, V _a2333, V[] _rest2329) => {
IC[] _ic2339 = _ic;
double sd_2337 = 0;
double far_2338 = 0;
sd_2337 = (LtN(i_2335, 2D) ? (-1D) : 1D);
far_2338 = (1D - H391((((syh_964 * sd_2337) - 0.06) / 0.22)));
Call(set_1000, V.Undef, GetK(GetC(E_943, "wh", ref _ic2339[1213]), i_2335), ((V)("d")), Call(toD_25, V.Undef, ((wk_1019 > 0.01) ? Call(wFold_1020, V.Undef, w_2334, ((V)(((SEqN(i_2335, 0D) || SEqN(i_2335, 3D)) ? 1D : (-1D))))) : w_2334), face_988));
Call(set_1000, V.Undef, GetK(GetC(E_943, "wh", ref _ic2339[1214]), i_2335), ((V)("opacity")), ((V)(H397(((0.8 * ToNum(Call(zc_992, V.Undef, ((V)((LtN(i_2335, 2D) ? 36D : 64D))), ((V)(56D))))) * far_2338)))));
return default;
}, 2, "", true));
if (Truthy((GetC(E_943, "spots3", ref _ic1024[1216]) is var _t2340 && !Truthy(_t2340) ? _t2340 : GetC(D_941, "body3", ref _ic1024[1217])))) {
V bx_2341 = default;
V by_2342 = default;
V bz_2343 = default;
V brx_2344 = default;
V bry_2345 = default;
V brz_2346 = default;
double t3_2347 = 0;
double c3_2348 = 0;
double s3_2349 = 0;
JsStrBuf dd_2350 = null;
{ V _t2351 = GetC(GetC(D_941, "body3", ref _ic1024[1218]), "c", ref _ic1024[1219]);
{ V _t2352 = ListOf(_t2351);
{ V _t2353 = GetIdx(_t2352, 0D);
bx_2341 = _t2353; }
{ V _t2354 = GetIdx(_t2352, 1D);
by_2342 = _t2354; }
{ V _t2355 = GetIdx(_t2352, 2D);
bz_2343 = _t2355; }
} }
{ V _t2356 = GetC(GetC(D_941, "body3", ref _ic1024[1220]), "r", ref _ic1024[1221]);
{ V _t2357 = ListOf(_t2356);
{ V _t2358 = GetIdx(_t2357, 0D);
brx_2344 = _t2358; }
{ V _t2359 = GetIdx(_t2357, 1D);
bry_2345 = _t2359; }
{ V _t2360 = GetIdx(_t2357, 2D);
brz_2346 = _t2360; }
} }
t3_2347 = (ToNum((GetC(GetC(D_941, "body3", ref _ic1024[1222]), "tilt", ref _ic1024[1223]) is var _t2361 && Truthy(_t2361) ? _t2361 : ((V)(0D)))) * D2R_11);
c3_2348 = FdLibm.Cos(t3_2347);
s3_2349 = FdLibm.Sin(t3_2347);
dd_2350 = new JsStrBuf("");
InvokeC(GetC(GetC(D_941, "spots3", ref _ic1024[1224]), "pts", ref _ic1024[1225]), "forEach", ref _mc1255[182], Fn((V _arrowThis2375, int _argc2362, V _a2364, V _a2365, V _a2366, V _a2367, V[] _rest2363) => {
MC[] _mc2408 = _mc;
double A_2376 = 0;
double B_2377 = 0;
double lx_2378 = 0;
double ly_2379 = 0;
double lz_2380 = 0;
double X_2381 = 0;
double Y_2382 = 0;
double Z_2383 = 0;
double nlx_2384 = 0;
double nly_2385 = 0;
double nlz_2386 = 0;
double NX_2387 = 0;
double NY_2388 = 0;
double NZ_2389 = 0;
V NL_2390 = default;
double fz_2391 = 0;
double sx_2392 = 0;
V sy_2393 = default;
double nxs_2394 = 0;
double nys_2395 = 0;
V nl_2396 = default;
double ux_2397 = 0;
double uy_2398 = 0;
double mn_2399 = 0;
V pts_2400 = default;
V a_2370 = default;
V b_2372 = default;
V r_2374 = default;
{ V _t2368 = ListOf(_a2364);
{ V _t2369 = GetIdx(_t2368, 0D);
a_2370 = _t2369; }
{ V _t2371 = GetIdx(_t2368, 1D);
b_2372 = _t2371; }
{ V _t2373 = GetIdx(_t2368, 2D);
r_2374 = _t2373; }
}
A_2376 = (ToNum(a_2370) * D2R_11);
B_2377 = (ToNum(b_2372) * D2R_11);
lx_2378 = ((ToNum(brx_2344) * FdLibm.Cos(B_2377)) * FdLibm.Sin(A_2376));
ly_2379 = ((-ToNum(bry_2345)) * FdLibm.Sin(B_2377));
lz_2380 = ((ToNum(brz_2346) * FdLibm.Cos(B_2377)) * FdLibm.Cos(A_2376));
X_2381 = lx_2378;
Y_2382 = ((ly_2379 * c3_2348) - (lz_2380 * s3_2349));
Z_2383 = ((ly_2379 * s3_2349) + (lz_2380 * c3_2348));
nlx_2384 = (lx_2378 / (ToNum(brx_2344) * ToNum(brx_2344)));
nly_2385 = (ly_2379 / (ToNum(bry_2345) * ToNum(bry_2345)));
nlz_2386 = (lz_2380 / (ToNum(brz_2346) * ToNum(brz_2346)));
NX_2387 = nlx_2384;
NY_2388 = ((nly_2385 * c3_2348) - (nlz_2386 * s3_2349));
NZ_2389 = ((nly_2385 * s3_2349) + (nlz_2386 * c3_2348));
NL_2390 = (((V)(Hypot(NX_2387, NY_2388, NZ_2389))) is var _t2401 && Truthy(_t2401) ? _t2401 : ((V)(1D)));
fz_2391 = ((((-NX_2387) * syb_962) + (NZ_2389 * cyb_961)) / ToNum(NL_2390));
if ((fz_2391 < 0.06)) {
return default;
}
sx_2392 = ((50D + ((ToNum(Add(bx_2341, ((V)(X_2381)))) - 50D) * cyb_961)) + (ToNum(Add(bz_2343, ((V)(Z_2383)))) * syb_962));
sy_2393 = Add(by_2342, ((V)(Y_2382)));
nxs_2394 = ((NX_2387 * cyb_961) + (NZ_2389 * syb_962));
nys_2395 = NY_2388;
nl_2396 = (((V)(Hypot(nxs_2394, nys_2395))) is var _t2402 && Truthy(_t2402) ? _t2402 : ((V)(1D)));
ux_2397 = (nxs_2394 / ToNum(nl_2396));
uy_2398 = (nys_2395 / ToNum(nl_2396));
mn_2399 = (ToNum(r_2374) * fz_2391);
pts_2400 = Arr();
{
double k_2403 = 0;
k_2403 = 0D;
while (true) {
if (!((k_2403 < 10D))) break;
double t_2405 = 0;
double c_2406 = 0;
double s_2407 = 0;
t_2405 = ((k_2403 / 10D) * TAU_12);
c_2406 = FdLibm.Cos(t_2405);
s_2407 = FdLibm.Sin(t_2405);
PushC(pts_2400, ref _mc2408[181], Call(glob_978, V.Undef, ((V)(((sx_2392 - ((uy_2398 * ToNum(r_2374)) * c_2406)) + ((ux_2397 * mn_2399) * s_2407)))), Add(Add(sy_2393, ((V)(((ux_2397 * ToNum(r_2374)) * c_2406)))), ((V)(((uy_2398 * mn_2399) * s_2407))))));
k_2403++;
}
}
dd_2350.V(Call(closedD_29, V.Undef, pts_2400));
return default;
}, 1, "", true));
Call(set_1000, V.Undef, GetC(E_943, "spots3", ref _ic1024[1226]), ((V)("d")), (((V)(dd_2350.Str)) is var _t2409 && Truthy(_t2409) ? _t2409 : ((V)("M0 0"))));
}
if (Truthy(((GetC(E_943, "belly", ref _ic1024[1227]) is var _t2410 && !Truthy(_t2410) ? _t2410 : GetC(D_941, "body3", ref _ic1024[1228])) is var _t2411 && !Truthy(_t2411) ? _t2411 : GetC(D_941, "belly", ref _ic1024[1229])))) {
V bx_2412 = default;
V by_2413 = default;
V bz_2414 = default;
V brx_2415 = default;
V bry_2416 = default;
V brz_2417 = default;
V bf_2418 = default;
{ V _t2419 = GetC(GetC(D_941, "body3", ref _ic1024[1230]), "c", ref _ic1024[1231]);
{ V _t2420 = ListOf(_t2419);
{ V _t2421 = GetIdx(_t2420, 0D);
bx_2412 = _t2421; }
{ V _t2422 = GetIdx(_t2420, 1D);
by_2413 = _t2422; }
{ V _t2423 = GetIdx(_t2420, 2D);
bz_2414 = _t2423; }
} }
{ V _t2424 = GetC(GetC(D_941, "body3", ref _ic1024[1232]), "r", ref _ic1024[1233]);
{ V _t2425 = ListOf(_t2424);
{ V _t2426 = GetIdx(_t2425, 0D);
brx_2415 = _t2426; }
{ V _t2427 = GetIdx(_t2425, 1D);
bry_2416 = _t2427; }
{ V _t2428 = GetIdx(_t2425, 2D);
brz_2417 = _t2428; }
} }
bf_2418 = FnTup((V _arrowThis2437, int _argc2429, V x_2435, V y_2436, V _a2433, V _a2434, V[] _rest2430) => {
double dx_2438 = 0;
double v_2439 = 0;
double cw_2440 = 0;
double w_2441 = 0;
double dd_2442 = 0;
double q_2443 = 0;
V z_2444 = default;
double rim_2445 = 0;
double Xc_2446 = 0;
dx_2438 = (ToNum(x_2435) - ToNum(bx_2412));
v_2439 = H393(((ToNum(y_2436) - ToNum(by_2413)) / ToNum(bry_2416)), (-0.98), 0.98);
cw_2440 = System.Math.Sqrt((1D - (v_2439 * v_2439)));
w_2441 = (ToNum(brx_2415) * cw_2440);
dd_2442 = (ToNum(brz_2417) * cw_2440);
q_2443 = (1D - ((dx_2438 / w_2441) * (dx_2438 / w_2441)));
z_2444 = Add(bz_2414, ((V)((dd_2442 * System.Math.Sqrt(Max(0D, q_2443))))));
rim_2445 = Hypot((w_2441 * cyb_961), (dd_2442 * syb_962));
Xc_2446 = (ToNum(bz_2414) * syb_962);
return CallT(glob_978, V.Undef, ((V)((50D + H393(((dx_2438 * cyb_961) + (ToNum(z_2444) * syb_962)), (Xc_2446 - rim_2445), (Xc_2446 + rim_2445))))), y_2436);
return default;
}, 2, "", true);
Call(set_1000, V.Undef, GetC(E_943, "belly", ref _ic1024[1234]), ((V)("d")), Call(closedD_29, V.Undef, InvokeC((GetC(R_942, "bellyP", ref _ic1024[1235]) is var _t2455 && Truthy(_t2455) ? _t2455 : SetC(R_942, "bellyP", InvokeC(Call(flat_27, V.Undef, GetC(R_942, "belly", ref _ic1024[1236]), ((V)(4D))), "slice", ref _mc1255[183], ((V)(0D)), ((V)((-1D)))), ref _ic1024[1237])), "map", ref _mc1255[184], FnTup((V _arrowThis2454, int _argc2447, V p_2453, V _a2450, V _a2451, V _a2452, V[] _rest2448) => {
return CallT(bf_2418, V.Undef, GetI(p_2453, 0), GetI(p_2453, 1));
}, 1, "", true))));
Call(set_1000, V.Undef, GetC(E_943, "belly", ref _ic1024[1238]), ((V)("opacity")), ((V)(H397(H391(((cyb_961 - 0.15) / 0.45))))));
} else {
if (Truthy(GetC(E_943, "belly", ref _ic1024[1239]))) {
if (Truthy((GetC(D_941, "bellyTurn", ref _ic1024[1240]) is var _t2456 && !Truthy(_t2456) ? _t2456 : GetC(D_941, "belly", ref _ic1024[1241])))) {
V BX_2457 = default;
V BY_2458 = default;
V BW_2459 = default;
V BH_2460 = default;
V bf_2461 = default;
{ V _t2462 = GetC(D_941, "body", ref _ic1024[1242]);
{ V _t2463 = ListOf(_t2462);
{ V _t2464 = GetIdx(_t2463, 0D);
BX_2457 = _t2464; }
{ V _t2465 = GetIdx(_t2463, 1D);
BY_2458 = _t2465; }
{ V _t2466 = GetIdx(_t2463, 2D);
BW_2459 = _t2466; }
{ V _t2467 = GetIdx(_t2463, 3D);
BH_2460 = _t2467; }
} }
bf_2461 = FnTup((V _arrowThis2476, int _argc2468, V x_2474, V y_2475, V _a2472, V _a2473, V[] _rest2469) => {
double dx_2477 = 0;
double v_2478 = 0;
double w_2479 = 0;
double wc_2480 = 0;
double q_2481 = 0;
double z_2482 = 0;
double X_2483 = 0;
dx_2477 = (ToNum(x_2474) - ToNum(BX_2457));
v_2478 = H393(((ToNum(y_2475) - ToNum(BY_2458)) / ToNum(BH_2460)), (-1D), 1D);
w_2479 = (ToNum(BW_2459) * System.Math.Sqrt((1D - (v_2478 * v_2478))));
wc_2480 = (ToNum(BW_2459) * System.Math.Sqrt((1D - ((v_2478 * v_2478) * 0.36))));
q_2481 = ((wc_2480 * wc_2480) - (dx_2477 * dx_2477));
z_2482 = ((q_2481 > 0D) ? System.Math.Sqrt(q_2481) : 0D);
X_2483 = ((dx_2477 * cyb_961) + (z_2482 * syb_962));
if (((((-dx_2477) * syb_962) + (z_2482 * cyb_961)) < 0D)) {
X_2483 = (((X_2483 < 0D) ? (-1D) : 1D) * wc_2480);
}
return CallT(glob_978, V.Undef, Add(BX_2457, ((V)(H393(X_2483, (-w_2479), w_2479)))), y_2475);
return default;
}, 2, "", true);
Call(set_1000, V.Undef, GetC(E_943, "belly", ref _ic1024[1243]), ((V)("d")), Call(closedD_29, V.Undef, InvokeC((GetC(R_942, "bellyP", ref _ic1024[1244]) is var _t2492 && Truthy(_t2492) ? _t2492 : SetC(R_942, "bellyP", InvokeC(Call(flat_27, V.Undef, GetC(R_942, "belly", ref _ic1024[1245]), ((V)(4D))), "slice", ref _mc1255[185], ((V)(0D)), ((V)((-1D)))), ref _ic1024[1246])), "map", ref _mc1255[186], FnTup((V _arrowThis2491, int _argc2484, V p_2490, V _a2487, V _a2488, V _a2489, V[] _rest2485) => {
return CallT(bf_2461, V.Undef, GetI(p_2490, 0), GetI(p_2490, 1));
}, 1, "", true))));
Call(set_1000, V.Undef, GetC(E_943, "belly", ref _ic1024[1247]), ((V)("opacity")), ((V)(H397(H391(((cyb_961 + 0.3) / 0.4))))));
} else {
Call(set_1000, V.Undef, GetC(E_943, "belly", ref _ic1024[1248]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_942, "belly", ref _ic1024[1249]), glob_978));
}
}
}
if (Truthy(GetC(E_943, "coat", ref _ic1024[1250]))) {
V K_2493 = default;
V ed_2494 = default;
V ld_2495 = default;
V p2s_2496 = default;
double br_2497 = 0;
V LA_2498 = default;
double gl_2499 = 0;
V PJ_2500 = default;
V SM2_2501 = default;
JsStrBuf mB_2502 = null;
JsStrBuf mBF_2503 = null;
JsStrBuf mHF_2504 = null;
V LS_2505 = default;
V cS_2506 = default;
V f_2507 = default;
V put_2508 = default;
K_2493 = GetC(R_942, "coat", ref _ic1024[1251]);
ed_2494 = (GetC(I_938, "ed", ref _ic1024[1252]) is var _t2509 && Truthy(_t2509) ? _t2509 : ((V)(0D)));
ld_2495 = (GetC(I_938, "ld", ref _ic1024[1253]) is var _t2510 && Truthy(_t2510) ? _t2510 : ((V)(0D)));
p2s_2496 = Fn((V _arrowThis2518, int _argc2511, V q_2517, V _a2514, V _a2515, V _a2516, V[] _rest2512) => {
return ((V)(JsStrBuf.Begin().N(H397(ToNum(GetI(q_2517, 0)))).S(" ").N(H397(ToNum(GetI(q_2517, 1)))).End()));
}, 1, "", true);
br_2497 = H393(Max(ToNum((GetC(P_939, "bristle", ref _ic1024[1254]) is var _t2519 && Truthy(_t2519) ? _t2519 : ((V)(0D)))), (H393(ToNum(GetC(P_939, "wide", ref _ic1024[1255])), 0D, 1D) * 0.85), (H391((((-ToNum(GetC(P_939, "pitch", ref _ic1024[1256]))) - 0.3) / 0.25)) * H391(((sq_972 - 0.08) / 0.06)))), 0D, 1D);
LA_2498 = InvokeC(GetC(K_2493, "lay", ref _ic1024[1258]), "map", ref _mc1255[187], Fn((V _arrowThis2528, int _argc2520, V v_2526, V j_2527, V _a2524, V _a2525, V[] _rest2521) => {
IC[] _ic2529 = _ic;
return Add(v_2526, ((V)(((ToNum(GetK(GetC(K_2493, "layUp", ref _ic2529[1257]), j_2527)) - ToNum(v_2526)) * br_2497))));
}, 2, "", true));
gl_2499 = (1D + (br_2497 * 0.22));
PJ_2500 = FnTup((V _arrowThis2538, int _argc2530, V p_2536, V w_2537, V _a2534, V _a2535, V[] _rest2531) => {
V B_2539 = default;
V zb_2540 = default;
V A_2541 = default;
V za_2542 = default;
B_2539 = Call(byw_998, V.Undef, GetI(p_2536, 0), GetI(p_2536, 1), GetI(p_2536, 2));
zb_2540 = Call(bywZ_999, V.Undef, GetI(p_2536, 0), GetI(p_2536, 2));
if (LeN(w_2537, 0.002)) {
return new Tup(B_2539, zb_2540);
}
A_2541 = Call(sph_986, V.Undef, GetI(p_2536, 0), GetI(p_2536, 1), GetI(p_2536, 2));
za_2542 = Call(sphZ_987, V.Undef, GetI(p_2536, 0), GetI(p_2536, 1), GetI(p_2536, 2));
if (GeN(w_2537, 0.998)) {
return new Tup(A_2541, za_2542);
}
return new Tup(Arr(Add(GetI(B_2539, 0), ((V)(((ToNum(GetI(A_2541, 0)) - ToNum(GetI(B_2539, 0))) * ToNum(w_2537))))), Add(GetI(B_2539, 1), ((V)(((ToNum(GetI(A_2541, 1)) - ToNum(GetI(B_2539, 1))) * ToNum(w_2537)))))), Add(zb_2540, ((V)(((ToNum(za_2542) - ToNum(zb_2540)) * ToNum(w_2537))))));
return default;
}, 2, "", true);
SM2_2501 = InvokeC(GetC(K_2493, "mesh", ref _ic1024[1262]), "map", ref _mc1255[189], Fn((V _arrowThis2550, int _argc2543, V row_2549, V _a2546, V _a2547, V _a2548, V[] _rest2544) => {
MC[] _mc2563 = _mc;
return InvokeC(row_2549, "map", ref _mc2563[188], Fn((V _arrowThis2558, int _argc2551, V v_2557, V _a2554, V _a2555, V _a2556, V[] _rest2552) => {
IC[] _ic2562 = _ic;
V q_2559 = default;
V z_2560 = default;
{ Tup _t2561 = CallT(PJ_2500, V.Undef, GetC(v_2557, "p", ref _ic2562[1259]), GetC(v_2557, "w", ref _ic2562[1260])).Listed();
q_2559 = _t2561.Get(0);
z_2560 = _t2561.Get(1);
}
return Lit(ref _sh[19], _ln[19], q_2559, z_2560, GetC(v_2557, "w", ref _ic2562[1261]));
return default;
}, 1, "", true));
}, 1, "", true));
mB_2502 = JsStrBuf.Local("");
mBF_2503 = JsStrBuf.Local("");
mHF_2504 = JsStrBuf.Local("");
{
double r_2564 = 0;
r_2564 = 0D;
while (true) {
if (!((r_2564 < (ToNum(GetLen(SM2_2501)) - 1D)))) break;
{
double i_2566 = 0;
i_2566 = 0D;
while (true) {
if (!(Lt(((V)(i_2566)), GetLen(GetIdx(SM2_2501, r_2564))))) break;
double i2_2568 = 0;
V c_2569 = default;
V w_2570 = default;
double ar_2571 = 0;
V d_2572 = default;
i2_2568 = ((i_2566 + 1D) % ToNum(GetLen(GetIdx(SM2_2501, r_2564))));
c_2569 = Arr(GetIdx(GetIdx(SM2_2501, r_2564), i_2566), GetIdx(GetIdx(SM2_2501, r_2564), i2_2568), GetIdx(GetIdx(SM2_2501, (r_2564 + 1D)), i2_2568), GetIdx(GetIdx(SM2_2501, (r_2564 + 1D)), i_2566));
w_2570 = InvokeC(c_2569, "map", ref _mc1255[190], Fn((V _arrowThis2580, int _argc2573, V o_2579, V _a2576, V _a2577, V _a2578, V[] _rest2574) => {
IC[] _ic2581 = _ic;
return GetC(o_2579, "q", ref _ic2581[1263]);
}, 1, "", true));
ar_2571 = 0D;
{
double k_2582 = 0;
k_2582 = 0D;
while (true) {
if (!((k_2582 < 4D))) break;
V A_2584 = default;
V B_2585 = default;
A_2584 = GetIdx(w_2570, k_2582);
B_2585 = GetIdx(w_2570, ((k_2582 + 1D) % 4D));
ar_2571 = (ar_2571 + ((ToNum(GetI(A_2584, 0)) * ToNum(GetI(B_2585, 1))) - (ToNum(GetI(B_2585, 0)) * ToNum(GetI(A_2584, 1)))));
k_2582++;
}
}
if ((ar_2571 < 0D)) {
InvokeC(w_2570, "reverse", ref _mc1255[191]);
}
d_2572 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2570, "map", ref _mc1255[192], p2s_2496), "join", ref _mc1255[193], ((V)(" L")))).S("Z").End()));
if (((ToNum(Add(Add(Add(GetC(GetI(c_2569, 0), "z", ref _ic1024[1264]), GetC(GetI(c_2569, 1), "z", ref _ic1024[1265])), GetC(GetI(c_2569, 2), "z", ref _ic1024[1266])), GetC(GetI(c_2569, 3), "z", ref _ic1024[1267]))) / 4D) > 0D)) {
if (((ToNum(Add(Add(Add(GetC(GetI(c_2569, 0), "w", ref _ic1024[1268]), GetC(GetI(c_2569, 1), "w", ref _ic1024[1269])), GetC(GetI(c_2569, 2), "w", ref _ic1024[1270])), GetC(GetI(c_2569, 3), "w", ref _ic1024[1271]))) / 4D) > 0.5)) {
mHF_2504.V(d_2572);
} else {
mBF_2503.V(d_2572);
}
} else {
mB_2502.V(d_2572);
}
i_2566++;
}
}
r_2564++;
}
}
LS_2505 = Lit(ref _sh[20], _ln[20], Arr(), Arr(), Arr());
cS_2506 = CallT(PJ_2500, V.Undef, Arr(((V)(50D)), ((V)(62D)), ((V)(0D))), ((V)(0.5))).Get(0);
f_2507 = GetC(K_2493, "tipF", ref _ic1024[1272]);
InvokeC(GetC(K_2493, "sp", ref _ic1024[1285]), "forEach", ref _mc1255[197], Fn((V _arrowThis2593, int _argc2586, V s_2592, V _a2589, V _a2590, V _a2591, V[] _rest2587) => {
MC[] _mc2626 = _mc;
IC[] _ic2616 = _ic;
V ou_2594 = default;
V dv_2595 = default;
V dl_2596 = default;
double ln_2597 = 0;
V tip_2598 = default;
V A_2599 = default;
V zr_2600 = default;
V Tt_2601 = default;
V zt_2602 = default;
double k_2603 = 0;
double vx_2604 = 0;
double vy_2605 = 0;
double L_2606 = 0;
double nx_2607 = 0;
double ny_2608 = 0;
V w_2609 = default;
double wob_2610 = 0;
V T_2611 = default;
V B1_2612 = default;
V B2_2613 = default;
V d_2614 = default;
V dt_2615 = default;
ou_2594 = Add(GetI(LA_2498, 0), ((V)((ToNum(GetC(s_2592, "rim", ref _ic2616[1273])) * (1D - br_2497)))));
dv_2595 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2626[194], Fn((V _arrowThis2624, int _argc2617, V j_2623, V _a2620, V _a2621, V _a2622, V[] _rest2618) => {
IC[] _ic2625 = _ic;
return Add(((V)(((ToNum(GetK(GetC(s_2592, "n", ref _ic2625[1274]), j_2623)) * ToNum(ou_2594)) + (ToNum(GetK(GetC(s_2592, "e", ref _ic2625[1275]), j_2623)) * ToNum(GetI(LA_2498, 1)))))), (SEqN(j_2623, 1D) ? GetI(LA_2498, 2) : ((V)(0D))));
}, 1, "", true));
dl_2596 = (((V)(Hypot(ToNum(GetI(dv_2595, 0)), ToNum(GetI(dv_2595, 1)), ToNum(GetI(dv_2595, 2))))) is var _t2627 && Truthy(_t2627) ? _t2627 : ((V)(1D)));
ln_2597 = ((ToNum(GetC(s_2592, "len", ref _ic2616[1276])) * gl_2499) / ToNum(dl_2596));
tip_2598 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2626[195], Fn((V _arrowThis2635, int _argc2628, V j_2634, V _a2631, V _a2632, V _a2633, V[] _rest2629) => {
IC[] _ic2636 = _ic;
return Add(GetK(GetC(s_2592, "r", ref _ic2636[1277]), j_2634), ((V)((ToNum(GetK(dv_2595, j_2634)) * ln_2597))));
}, 1, "", true));
{ Tup _t2637 = CallT(PJ_2500, V.Undef, GetC(s_2592, "r", ref _ic2616[1278]), GetC(s_2592, "o", ref _ic2616[1279])).Listed();
A_2599 = _t2637.Get(0);
zr_2600 = _t2637.Get(1);
}
{ Tup _t2638 = CallT(PJ_2500, V.Undef, tip_2598, GetC(s_2592, "o", ref _ic2616[1280])).Listed();
Tt_2601 = _t2638.Get(0);
zt_2602 = _t2638.Get(1);
}
k_2603 = (ToNum(GetC(s_2592, "len", ref _ic2616[1281])) / 10D);
vx_2604 = (ToNum(GetI(Tt_2601, 0)) - ToNum(GetI(A_2599, 0)));
vy_2605 = (ToNum(GetI(Tt_2601, 1)) - ToNum(GetI(A_2599, 1)));
L_2606 = Hypot(vx_2604, vy_2605);
if ((L_2606 < 1.2)) {
double ox_2639 = 0;
double oy_2640 = 0;
V ol_2641 = default;
ox_2639 = (ToNum(GetI(A_2599, 0)) - ToNum(GetI(cS_2506, 0)));
oy_2640 = (ToNum(GetI(A_2599, 1)) - ToNum(GetI(cS_2506, 1)));
ol_2641 = (((V)(Hypot(ox_2639, oy_2640))) is var _t2642 && Truthy(_t2642) ? _t2642 : ((V)(1D)));
vx_2604 = ((ox_2639 / ToNum(ol_2641)) * 1.2);
vy_2605 = ((oy_2640 / ToNum(ol_2641)) * 1.2);
L_2606 = 1.2;
}
nx_2607 = ((-vy_2605) / L_2606);
ny_2608 = (vx_2604 / L_2606);
w_2609 = GetC(s_2592, "w", ref _ic2616[1282]);
wob_2610 = ((FdLibm.Sin(((ToNum(now_940) / 520D) + (ToNum(GetC(s_2592, "i", ref _ic2616[1283])) * 1.7))) * 0.2) * k_2603);
T_2611 = Arr(Add(Add(Add(GetI(A_2599, 0), ((V)(vx_2604))), ((V)(((ToNum(ed_2494) * 0.3) * k_2603)))), ((V)((nx_2607 * wob_2610)))), ((V)(((ToNum(Add(GetI(A_2599, 1), ((V)(vy_2605)))) - ((ToNum(ld_2495) * 0.25) * k_2603)) + (ny_2608 * wob_2610)))));
B1_2612 = Arr(Add(GetI(A_2599, 0), ((V)((nx_2607 * ToNum(w_2609))))), Add(GetI(A_2599, 1), ((V)((ny_2608 * ToNum(w_2609))))));
B2_2613 = Arr(((V)((ToNum(GetI(A_2599, 0)) - (nx_2607 * ToNum(w_2609))))), ((V)((ToNum(GetI(A_2599, 1)) - (ny_2608 * ToNum(w_2609))))));
d_2614 = ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2496, V.Undef, B1_2612)).S(" L").V(Call(p2s_2496, V.Undef, T_2611)).S(" L").V(Call(p2s_2496, V.Undef, B2_2613)).End()));
dt_2615 = ((V)((Truthy(f_2507) ? JsStrBuf.Begin().S("M").V(Call(p2s_2496, V.Undef, Arr(Add(GetI(B1_2612, 0), ((V)(((ToNum(GetI(T_2611, 0)) - ToNum(GetI(B1_2612, 0))) * ToNum(f_2507))))), Add(GetI(B1_2612, 1), ((V)(((ToNum(GetI(T_2611, 1)) - ToNum(GetI(B1_2612, 1))) * ToNum(f_2507)))))))).S(" L").V(Call(p2s_2496, V.Undef, T_2611)).S(" L").V(Call(p2s_2496, V.Undef, Arr(Add(GetI(B2_2613, 0), ((V)(((ToNum(GetI(T_2611, 0)) - ToNum(GetI(B2_2613, 0))) * ToNum(f_2507))))), Add(GetI(B2_2613, 1), ((V)(((ToNum(GetI(T_2611, 1)) - ToNum(GetI(B2_2613, 1))) * ToNum(f_2507)))))))).S("Z").End() : "")));
PushC(GetK(LS_2505, ((V)((GtN(zr_2600, (-1.5)) ? (GtN(GetC(s_2592, "o", ref _ic2616[1284]), 0.5) ? "headF" : "bodyF") : "back")))), ref _mc2626[196], Arr(((V)((ToNum(Add(zr_2600, zt_2602)) / 2D))), d_2614, dt_2615));
return default;
}, 1, "", true));
put_2508 = Fn((V _arrowThis2651, int _argc2643, V pool_2649, V list_2650, V _a2647, V _a2648, V[] _rest2644) => {
MC[] _mc2661 = _mc;
InvokeC(list_2650, "sort", ref _mc2661[198], Fn((V _arrowThis2660, int _argc2652, V a_2658, V b_2659, V _a2656, V _a2657, V[] _rest2653) => {
return ((V)((ToNum(GetI(a_2658, 0)) - ToNum(GetI(b_2659, 0)))));
}, 2, "", true));
InvokeC(pool_2649, "forEach", ref _mc2661[199], Fn((V _arrowThis2670, int _argc2662, V el_2668, V i_2669, V _a2666, V _a2667, V[] _rest2663) => {
IC[] _ic2674 = _ic;
V v_2671 = default;
V d_2672 = default;
V dt_2673 = default;
v_2671 = GetK(list_2650, i_2669);
d_2672 = (Truthy(v_2671) ? GetI(v_2671, 1) : ((V)("")));
dt_2673 = (Truthy(v_2671) ? GetI(v_2671, 2) : ((V)("")));
if (!SEq(GetC(el_2668, "_d", ref _ic2674[1286]), d_2672)) {
SetC(el_2668, "_d", d_2672, ref _ic2674[1287]);
Call(set_1000, V.Undef, GetC(el_2668, "firstChild", ref _ic2674[1288]), ((V)("d")), d_2672);
}
if (!SEq(GetC(el_2668, "_t", ref _ic2674[1289]), dt_2673)) {
SetC(el_2668, "_t", dt_2673, ref _ic2674[1290]);
Call(set_1000, V.Undef, GetC(el_2668, "lastChild", ref _ic2674[1291]), ((V)("d")), dt_2673);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2508, V.Undef, GetC(GetC(E_943, "coat", ref _ic1024[1292]), "back", ref _ic1024[1293]), GetC(LS_2505, "back", ref _ic1024[1294]));
Call(put_2508, V.Undef, GetC(GetC(E_943, "coat", ref _ic1024[1295]), "bodyF", ref _ic1024[1296]), GetC(LS_2505, "bodyF", ref _ic1024[1297]));
Call(put_2508, V.Undef, GetC(GetC(E_943, "coat", ref _ic1024[1298]), "headF", ref _ic1024[1299]), GetC(LS_2505, "headF", ref _ic1024[1300]));
Call(set_1000, V.Undef, GetC(GetC(E_943, "coat", ref _ic1024[1301]), "mB", ref _ic1024[1302]), ((V)("d")), ((V)(mB_2502.Str)));
Call(set_1000, V.Undef, GetC(GetC(E_943, "coat", ref _ic1024[1303]), "mBF", ref _ic1024[1304]), ((V)("d")), ((V)(mBF_2503.Str)));
Call(set_1000, V.Undef, GetC(GetC(E_943, "coat", ref _ic1024[1305]), "mHF", ref _ic1024[1306]), ((V)("d")), ((V)(mHF_2504.Str)));
} else {
if (Truthy(GetC(E_943, "hog", ref _ic1024[1307]))) {
V K_2675 = default;
V ed_2676 = default;
V ld_2677 = default;
double grow_2678 = 0;
V BX0_2679 = default;
V BY0_2680 = default;
V BW0_2681 = default;
V BH0_2682 = default;
double BZ_2683 = 0;
V hw_2684 = default;
double dyw_2685 = 0;
V rot_2686 = default;
V fac_2687 = default;
V p2s_2688 = default;
V W2_2689 = default;
V surf_2690 = default;
V S_2691 = default;
V na_2692 = default;
JsStrBuf dB_2693 = null;
JsStrBuf dF_2694 = null;
V LS_2695 = default;
V put_2696 = default;
K_2675 = GetC(R_942, "hog", ref _ic1024[1308]);
ed_2676 = (GetC(I_938, "ed", ref _ic1024[1309]) is var _t2697 && Truthy(_t2697) ? _t2697 : ((V)(0D)));
ld_2677 = (GetC(I_938, "ld", ref _ic1024[1310]) is var _t2698 && Truthy(_t2698) ? _t2698 : ((V)(0D)));
grow_2678 = ((1D + (H393(ToNum(GetC(P_939, "wide", ref _ic1024[1311])), 0D, 1D) * 0.2)) + (Max(0D, sq_972) * 0.15));
{ V _t2699 = GetC(D_941, "body", ref _ic1024[1312]);
{ V _t2700 = ListOf(_t2699);
{ V _t2701 = GetIdx(_t2700, 0D);
BX0_2679 = _t2701; }
{ V _t2702 = GetIdx(_t2700, 1D);
BY0_2680 = _t2702; }
{ V _t2703 = GetIdx(_t2700, 2D);
BW0_2681 = _t2703; }
{ V _t2704 = GetIdx(_t2700, 3D);
BH0_2682 = _t2704; }
} }
BZ_2683 = (ToNum(BW0_2681) * 0.75);
hw_2684 = Fn((V _arrowThis2712, int _argc2705, V p_2711, V _a2708, V _a2709, V _a2710, V[] _rest2706) => {
return ((V)((H391(((60D - ToNum(GetI(p_2711, 1))) / 18D)) * H391((ToNum(Add(GetI(p_2711, 2), ((V)(26D)))) / 14D)))));
}, 1, "", true);
dyw_2685 = (yh_956 - yb_955);
rot_2686 = FnTup((V _arrowThis2721, int _argc2713, V p_2719, V w_2720, V _a2717, V _a2718, V[] _rest2714) => {
double a_2722 = 0;
double c_2723 = 0;
double s_2724 = 0;
double x_2725 = 0;
V y_2726 = default;
double z_2727 = 0;
if (!(Truthy(w_2720))) {
return new Tup(((V)(((50D + ((ToNum(GetI(p_2719, 0)) - 50D) * cyb_961)) + (ToNum(GetI(p_2719, 2)) * syb_962)))), GetI(p_2719, 1), ((V)((((-(ToNum(GetI(p_2719, 0)) - 50D)) * syb_962) + (ToNum(GetI(p_2719, 2)) * cyb_961)))));
}
a_2722 = (yb_955 + (dyw_2685 * ToNum(w_2720)));
c_2723 = FdLibm.Cos(a_2722);
s_2724 = FdLibm.Sin(a_2722);
x_2725 = ((50D + ((ToNum(GetI(p_2719, 0)) - 50D) * c_2723)) + (ToNum(GetI(p_2719, 2)) * s_2724));
y_2726 = GetI(p_2719, 1);
z_2727 = (((-(ToNum(GetI(p_2719, 0)) - 50D)) * s_2724) + (ToNum(GetI(p_2719, 2)) * c_2723));
if (NumTruthy(ph_960)) {
double pa_2728 = 0;
double cc_2729 = 0;
double ss_2730 = 0;
double dy_2731 = 0;
pa_2728 = (ph_960 * ToNum(w_2720));
cc_2729 = FdLibm.Cos(pa_2728);
ss_2730 = FdLibm.Sin(pa_2728);
dy_2731 = (ToNum(y_2726) - ToNum(HY_947));
y_2726 = ((V)((ToNum(Add(HY_947, ((V)((dy_2731 * cc_2729))))) - (z_2727 * ss_2730))));
z_2727 = ((dy_2731 * ss_2730) + (z_2727 * cc_2729));
}
return new Tup(((V)(x_2725)), y_2726, ((V)(z_2727)));
return default;
}, 2, "", true);
fac_2687 = Fn((V _arrowThis2740, int _argc2732, V n_2738, V w_2739, V _a2736, V _a2737, V[] _rest2733) => {
double a_2741 = 0;
if (!(Truthy(w_2739))) {
return ((V)((((-ToNum(GetI(n_2738, 0))) * syb_962) + (ToNum(GetI(n_2738, 2)) * cyb_961))));
}
a_2741 = (yb_955 + (dyw_2685 * ToNum(w_2739)));
return ((V)((((-ToNum(GetI(n_2738, 0))) * FdLibm.Sin(a_2741)) + (ToNum(GetI(n_2738, 2)) * FdLibm.Cos(a_2741)))));
return default;
}, 2, "", true);
p2s_2688 = Fn((V _arrowThis2749, int _argc2742, V q_2748, V _a2745, V _a2746, V _a2747, V[] _rest2743) => {
return ((V)(JsStrBuf.Begin().N(H397(ToNum(GetI(q_2748, 0)))).S(" ").N(H397(ToNum(GetI(q_2748, 1)))).End()));
}, 1, "", true);
if (!(Truthy(GetC(K_2675, "GW", ref _ic1024[1313])))) {
SetC(K_2675, "GW", InvokeC(GetC(K_2675, "G", ref _ic1024[1314]), "map", ref _mc1255[201], Fn((V _arrowThis2757, int _argc2750, V row_2756, V _a2753, V _a2754, V _a2755, V[] _rest2751) => {
MC[] _mc2758 = _mc;
return InvokeC(row_2756, "map", ref _mc2758[200], hw_2684);
}, 1, "", true)), ref _ic1024[1315]);
InvokeC(GetC(K_2675, "sp", ref _ic1024[1323]), "forEach", ref _mc1255[202], Fn((V _arrowThis2766, int _argc2759, V s_2765, V _a2762, V _a2763, V _a2764, V[] _rest2760) => {
IC[] _ic2767 = _ic;
SetC(s_2765, "hw", Call(hw_2684, V.Undef, Arr(((V)((ToNum(Add(GetI(GetC(s_2765, "b1", ref _ic2767[1316]), 0), GetI(GetC(s_2765, "b2", ref _ic2767[1317]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2765, "b1", ref _ic2767[1318]), 1), GetI(GetC(s_2765, "b2", ref _ic2767[1319]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2765, "b1", ref _ic2767[1320]), 2), GetI(GetC(s_2765, "b2", ref _ic2767[1321]), 2))) / 2D))))), ref _ic2767[1322]);
return default;
}, 1, "", true));
}
W2_2689 = FnTup((V _arrowThis2776, int _argc2768, V X_2774, V Y_2775, V _a2772, V _a2773, V[] _rest2769) => {
double w_2777 = 0;
V a_2778 = default;
Tup b_2779 = default;
w_2777 = H391(((ToNum(NY_954) - ToNum(Y_2775)) / 12D));
if ((w_2777 <= 0D)) {
return CallT(glob_978, V.Undef, X_2774, Y_2775);
}
a_2778 = Call(headT_984, V.Undef, X_2774, Y_2775);
if ((w_2777 >= 1D)) {
return Tup.Of(a_2778);
}
b_2779 = CallT(glob_978, V.Undef, X_2774, Y_2775);
return new Tup(Add(b_2779.Get(0), ((V)(((ToNum(GetI(a_2778, 0)) - ToNum(b_2779.Get(0))) * w_2777)))), Add(b_2779.Get(1), ((V)(((ToNum(GetI(a_2778, 1)) - ToNum(b_2779.Get(1))) * w_2777)))));
return default;
}, 2, "", true);
surf_2690 = Fn((V _arrowThis2788, int _argc2780, V X_2786, V Y_2787, V _a2784, V _a2785, V[] _rest2781) => {
double a_2789 = 0;
double b_2790 = 0;
a_2789 = ((1D - Pow(((ToNum(X_2786) - ToNum(HX_946)) / ToNum(SR_949)), 2D)) - Pow(((ToNum(Y_2787) - ToNum(HY_947)) / ToNum(SRY_951)), 2D));
b_2790 = ((1D - Pow(((ToNum(X_2786) - ToNum(BX0_2679)) / ToNum(BW0_2681)), 2D)) - Pow(((ToNum(Y_2787) - ToNum(BY0_2680)) / ToNum(BH0_2682)), 2D));
return ((V)(Max(((a_2789 > 0D) ? (ToNum(SR_949) * System.Math.Sqrt(a_2789)) : (-1000000000D)), ((b_2790 > 0D) ? (BZ_2683 * System.Math.Sqrt(b_2790)) : (-1000000000D)))));
return default;
}, 2, "", true);
S_2691 = InvokeC(GetC(K_2675, "G", ref _ic1024[1325]), "map", ref _mc1255[204], Fn((V _arrowThis2799, int _argc2791, V row_2797, V j_2798, V _a2795, V _a2796, V[] _rest2792) => {
MC[] _mc2811 = _mc;
return InvokeC(row_2797, "map", ref _mc2811[203], Fn((V _arrowThis2808, int _argc2800, V p_2806, V i_2807, V _a2804, V _a2805, V[] _rest2801) => {
IC[] _ic2810 = _ic;
V q_2809 = default;
q_2809 = Call(rot_2686, V.Undef, p_2806, GetK(GetK(GetC(K_2675, "GW", ref _ic2810[1324]), j_2798), i_2807));
return Lit(ref _sh[21], _ln[21], q_2809, Call(W2_2689, V.Undef, GetI(q_2809, 0), GetI(q_2809, 1)));
return default;
}, 2, "", true));
}, 2, "", true));
na_2692 = GetLen(GetC(K_2675, "A", ref _ic1024[1326]));
dB_2693 = JsStrBuf.Local("");
dF_2694 = JsStrBuf.Local("");
{
double j_2812 = 0;
j_2812 = 0D;
while (true) {
if (!((j_2812 < (ToNum(GetLen(GetC(K_2675, "B", ref _ic1024[1327]))) - 1D)))) break;
{
double i_2814 = 0;
i_2814 = 0D;
while (true) {
if (!(Lt(((V)(i_2814)), na_2692))) break;
double i2_2816 = 0;
V c_2817 = default;
V w_2818 = default;
double ar_2819 = 0;
V d_2820 = default;
i2_2816 = ((i_2814 + 1D) % ToNum(na_2692));
c_2817 = Arr(GetIdx(GetIdx(S_2691, j_2812), i_2814), GetIdx(GetIdx(S_2691, j_2812), i2_2816), GetIdx(GetIdx(S_2691, (j_2812 + 1D)), i2_2816), GetIdx(GetIdx(S_2691, (j_2812 + 1D)), i_2814));
w_2818 = InvokeC(c_2817, "map", ref _mc1255[205], Fn((V _arrowThis2828, int _argc2821, V o_2827, V _a2824, V _a2825, V _a2826, V[] _rest2822) => {
IC[] _ic2829 = _ic;
return GetC(o_2827, "w", ref _ic2829[1328]);
}, 1, "", true));
ar_2819 = 0D;
{
double k_2830 = 0;
k_2830 = 0D;
while (true) {
if (!((k_2830 < 4D))) break;
V a_2832 = default;
V b_2833 = default;
a_2832 = GetIdx(w_2818, k_2830);
b_2833 = GetIdx(w_2818, ((k_2830 + 1D) % 4D));
ar_2819 = (ar_2819 + ((ToNum(GetI(a_2832, 0)) * ToNum(GetI(b_2833, 1))) - (ToNum(GetI(b_2833, 0)) * ToNum(GetI(a_2832, 1)))));
k_2830++;
}
}
if ((ar_2819 < 0D)) {
InvokeC(w_2818, "reverse", ref _mc1255[206]);
}
d_2820 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2818, "map", ref _mc1255[207], p2s_2688), "join", ref _mc1255[208], ((V)(" L")))).S("Z").End()));
dB_2693.V(d_2820);
if (GtN(Call(fac_2687, V.Undef, GetIdx(GetIdx(GetC(K_2675, "QN", ref _ic1024[1329]), j_2812), i_2814), ((V)((ToNum(Add(GetIdx(GetIdx(GetC(K_2675, "GW", ref _ic1024[1330]), j_2812), i_2814), GetIdx(GetIdx(GetC(K_2675, "GW", ref _ic1024[1331]), (j_2812 + 1D)), ((i_2814 + 1D) % ToNum(na_2692))))) / 2D)))), 0.02)) {
double mx_2834 = 0;
double my_2835 = 0;
double mz_2836 = 0;
mx_2834 = (ToNum(Add(GetI(GetC(GetI(c_2817, 0), "q", ref _ic1024[1332]), 0), GetI(GetC(GetI(c_2817, 2), "q", ref _ic1024[1333]), 0))) / 2D);
my_2835 = (ToNum(Add(GetI(GetC(GetI(c_2817, 0), "q", ref _ic1024[1334]), 1), GetI(GetC(GetI(c_2817, 2), "q", ref _ic1024[1335]), 1))) / 2D);
mz_2836 = (ToNum(Add(Add(Add(GetI(GetC(GetI(c_2817, 0), "q", ref _ic1024[1336]), 2), GetI(GetC(GetI(c_2817, 1), "q", ref _ic1024[1337]), 2)), GetI(GetC(GetI(c_2817, 2), "q", ref _ic1024[1338]), 2)), GetI(GetC(GetI(c_2817, 3), "q", ref _ic1024[1339]), 2))) / 4D);
if ((mz_2836 > (ToNum(Call(surf_2690, V.Undef, ((V)(mx_2834)), ((V)(my_2835)))) - 1.5))) {
dF_2694.V(d_2820);
}
}
i_2814++;
}
}
j_2812++;
}
}
LS_2695 = Arr(Arr(), Arr(), Arr());
InvokeC(GetC(K_2675, "sp", ref _ic1024[1358]), "forEach", ref _mc1255[211], Fn((V _arrowThis2844, int _argc2837, V s_2843, V _a2840, V _a2841, V _a2842, V[] _rest2838) => {
MC[] _mc2873 = _mc;
IC[] _ic2863 = _ic;
V bc_2845 = default;
V t3_2846 = default;
Tup q1_2847 = default;
Tup q2_2848 = default;
Tup qt_2849 = default;
V f_2850 = default;
double k_2851 = 0;
double wob_2852 = 0;
V A1_2853 = default;
V A2_2854 = default;
Tup At_2855 = default;
double tx_2856 = 0;
double ty_2857 = 0;
V tl_2858 = default;
V Tp_2859 = default;
double vis_2860 = 0;
Tup qc_2861 = default;
V front_2862 = default;
bc_2845 = Arr(((V)((ToNum(Add(GetI(GetC(s_2843, "b1", ref _ic2863[1340]), 0), GetI(GetC(s_2843, "b2", ref _ic2863[1341]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2843, "b1", ref _ic2863[1342]), 1), GetI(GetC(s_2843, "b2", ref _ic2863[1343]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2843, "b1", ref _ic2863[1344]), 2), GetI(GetC(s_2843, "b2", ref _ic2863[1345]), 2))) / 2D))));
t3_2846 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2873[209], Fn((V _arrowThis2871, int _argc2864, V k_2870, V _a2867, V _a2868, V _a2869, V[] _rest2865) => {
IC[] _ic2872 = _ic;
return Add(GetK(bc_2845, k_2870), ((V)(((ToNum(GetK(GetC(s_2843, "t", ref _ic2872[1346]), k_2870)) - ToNum(GetK(bc_2845, k_2870))) * grow_2678))));
}, 1, "", true));
q1_2847 = CallT(rot_2686, V.Undef, GetC(s_2843, "b1", ref _ic2863[1347]), GetC(s_2843, "hw", ref _ic2863[1348]));
q2_2848 = CallT(rot_2686, V.Undef, GetC(s_2843, "b2", ref _ic2863[1349]), GetC(s_2843, "hw", ref _ic2863[1350]));
qt_2849 = CallT(rot_2686, V.Undef, t3_2846, GetC(s_2843, "hw", ref _ic2863[1351]));
f_2850 = Call(fac_2687, V.Undef, GetC(s_2843, "n", ref _ic2863[1352]), GetC(s_2843, "hw", ref _ic2863[1353]));
k_2851 = (ToNum(GetC(s_2843, "len", ref _ic2863[1354])) / 10D);
wob_2852 = ((FdLibm.Sin(((ToNum(now_940) / 520D) + (ToNum(GetC(s_2843, "i", ref _ic2863[1355])) * 1.7))) * 0.25) * k_2851);
A1_2853 = Call(W2_2689, V.Undef, q1_2847.Get(0), q1_2847.Get(1));
A2_2854 = Call(W2_2689, V.Undef, q2_2848.Get(0), q2_2848.Get(1));
At_2855 = CallT(W2_2689, V.Undef, qt_2849.Get(0), qt_2849.Get(1));
{
double mx_2874 = 0;
double my_2875 = 0;
double ax_2876 = 0;
double ay_2877 = 0;
V al_2878 = default;
double px_2879 = 0;
double py_2880 = 0;
double hx_2881 = 0;
double hy_2882 = 0;
double dp_2883 = 0;
double need_2884 = 0;
mx_2874 = (ToNum(Add(GetI(A1_2853, 0), GetI(A2_2854, 0))) / 2D);
my_2875 = (ToNum(Add(GetI(A1_2853, 1), GetI(A2_2854, 1))) / 2D);
ax_2876 = (ToNum(At_2855.Get(0)) - mx_2874);
ay_2877 = (ToNum(At_2855.Get(1)) - my_2875);
al_2878 = (((V)(Hypot(ax_2876, ay_2877))) is var _t2885 && Truthy(_t2885) ? _t2885 : ((V)(1D)));
px_2879 = ((-ay_2877) / ToNum(al_2878));
py_2880 = (ax_2876 / ToNum(al_2878));
hx_2881 = ((ToNum(GetI(A2_2854, 0)) - ToNum(GetI(A1_2853, 0))) / 2D);
hy_2882 = ((ToNum(GetI(A2_2854, 1)) - ToNum(GetI(A1_2853, 1))) / 2D);
dp_2883 = ((hx_2881 * px_2879) + (hy_2882 * py_2880));
need_2884 = ((ToNum(GetC(s_2843, "w", ref _ic2863[1356])) * 0.8) - System.Math.Abs(dp_2883));
if ((need_2884 > 0D)) {
double sg_2886 = 0;
double nx_2887 = 0;
double ny_2888 = 0;
sg_2886 = ((dp_2883 < 0D) ? (-1D) : 1D);
nx_2887 = (hx_2881 + ((px_2879 * need_2884) * sg_2886));
ny_2888 = (hy_2882 + ((py_2880 * need_2884) * sg_2886));
A1_2853 = Arr(((V)((mx_2874 - nx_2887))), ((V)((my_2875 - ny_2888))));
A2_2854 = Arr(((V)((mx_2874 + nx_2887))), ((V)((my_2875 + ny_2888))));
}
}
tx_2856 = (ToNum(GetI(A2_2854, 0)) - ToNum(GetI(A1_2853, 0)));
ty_2857 = (ToNum(GetI(A2_2854, 1)) - ToNum(GetI(A1_2853, 1)));
tl_2858 = (((V)(Hypot(tx_2856, ty_2857))) is var _t2889 && Truthy(_t2889) ? _t2889 : ((V)(1D)));
Tp_2859 = Arr(Add(Add(At_2855.Get(0), ((V)(((ToNum(ed_2676) * 0.35) * k_2851)))), ((V)(((tx_2856 / ToNum(tl_2858)) * wob_2852)))), ((V)(((ToNum(At_2855.Get(1)) - ((ToNum(ld_2677) * 0.3) * k_2851)) + ((ty_2857 / ToNum(tl_2858)) * wob_2852)))));
vis_2860 = (System.Math.Abs((((ToNum(GetI(Tp_2859, 0)) - ToNum(GetI(A1_2853, 0))) * ty_2857) - ((ToNum(GetI(Tp_2859, 1)) - ToNum(GetI(A1_2853, 1))) * tx_2856))) / (ToNum(tl_2858) * Max(1D, (ToNum(GetC(s_2843, "len", ref _ic2863[1357])) * grow_2678))));
qc_2861 = new Tup(((V)((ToNum(Add(q1_2847.Get(0), q2_2848.Get(0))) / 2D))), ((V)((ToNum(Add(q1_2847.Get(1), q2_2848.Get(1))) / 2D))), ((V)((ToNum(Add(q1_2847.Get(2), q2_2848.Get(2))) / 2D))));
front_2862 = ((GtN(f_2850, 0.1) && GtN(qc_2861.Get(2), (ToNum(Call(surf_2690, V.Undef, qc_2861.Get(0), qc_2861.Get(1))) - 1.5))) ? V.True : V.False);
PushC(GetIdx(LS_2695, (Truthy(front_2862) ? 2D : (LtN(f_2850, (-0.01)) ? 0D : 1D))), ref _mc2873[210], Arr(((V)((ToNum(Add(qc_2861.Get(2), qt_2849.Get(2))) / 2D))), ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2688, V.Undef, A1_2853)).S(" L").V(Call(p2s_2688, V.Undef, Tp_2859)).S(" L").V(Call(p2s_2688, V.Undef, A2_2854)).End())), ((V)(H397(H391((vis_2860 * 3D)))))));
return default;
}, 1, "", true));
put_2696 = Fn((V _arrowThis2898, int _argc2890, V pool_2896, V list_2897, V _a2894, V _a2895, V[] _rest2891) => {
MC[] _mc2908 = _mc;
InvokeC(list_2897, "sort", ref _mc2908[212], Fn((V _arrowThis2907, int _argc2899, V a_2905, V b_2906, V _a2903, V _a2904, V[] _rest2900) => {
return ((V)((ToNum(GetI(a_2905, 0)) - ToNum(GetI(b_2906, 0)))));
}, 2, "", true));
InvokeC(pool_2896, "forEach", ref _mc2908[213], Fn((V _arrowThis2917, int _argc2909, V el_2915, V i_2916, V _a2913, V _a2914, V[] _rest2910) => {
IC[] _ic2921 = _ic;
V v_2918 = default;
V d_2919 = default;
V o_2920 = default;
v_2918 = GetK(list_2897, i_2916);
d_2919 = (Truthy(v_2918) ? GetI(v_2918, 1) : ((V)("")));
o_2920 = (Truthy(v_2918) ? GetI(v_2918, 2) : ((V)(1D)));
if (!SEq(GetC(el_2915, "_d", ref _ic2921[1359]), d_2919)) {
SetC(el_2915, "_d", d_2919, ref _ic2921[1360]);
Call(set_1000, V.Undef, el_2915, ((V)("d")), d_2919);
}
if (!SEq(GetC(el_2915, "_o", ref _ic2921[1361]), o_2920)) {
SetC(el_2915, "_o", o_2920, ref _ic2921[1362]);
Call(set_1000, V.Undef, el_2915, ((V)("stroke-opacity")), o_2920);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2696, V.Undef, GetC(GetC(E_943, "hog", ref _ic1024[1363]), "pre", ref _ic1024[1364]), GetI(LS_2695, 0));
Call(put_2696, V.Undef, GetC(GetC(E_943, "hog", ref _ic1024[1365]), "post", ref _ic1024[1366]), GetI(LS_2695, 1));
Call(put_2696, V.Undef, GetC(GetC(E_943, "hog", ref _ic1024[1367]), "fs", ref _ic1024[1368]), GetI(LS_2695, 2));
Call(set_1000, V.Undef, GetC(GetC(E_943, "hog", ref _ic1024[1369]), "domeB", ref _ic1024[1370]), ((V)("d")), ((V)(dB_2693.Str)));
Call(set_1000, V.Undef, GetC(GetC(E_943, "hog", ref _ic1024[1371]), "domeF", ref _ic1024[1372]), ((V)("d")), ((V)(dF_2694.Str)));
} else {
if (Truthy((GetC(E_943, "mane", ref _ic1024[1373]) is var _t2922 && !Truthy(_t2922) ? _t2922 : GetC(R_942, "spk", ref _ic1024[1374])))) {
V K_2923 = default;
V cx0_2924 = default;
V cy0_2925 = default;
double grow_2926 = 0;
V tris_2927 = default;
double cY_2928 = 0;
double sY_2929 = 0;
V rot_2930 = default;
V pth_2931 = default;
K_2923 = GetC(R_942, "spk", ref _ic1024[1375]);
{ V _t2932 = GetC(K_2923, "C", ref _ic1024[1376]);
{ V _t2933 = ListOf(_t2932);
{ V _t2934 = GetIdx(_t2933, 0D);
cx0_2924 = _t2934; }
{ V _t2935 = GetIdx(_t2933, 1D);
cy0_2925 = _t2935; }
} }
grow_2926 = (1D + (H393(ToNum(GetC(P_939, "wide", ref _ic1024[1377])), 0D, 1D) * 0.12));
tris_2927 = Arr();
cY_2928 = FdLibm.Cos(yh_956);
sY_2929 = FdLibm.Sin(yh_956);
rot_2930 = FnTup((V _arrowThis2943, int _argc2936, V v_2942, V _a2939, V _a2940, V _a2941, V[] _rest2937) => {
double x1_2944 = 0;
double z0_2945 = 0;
x1_2944 = ((ToNum(GetI(v_2942, 0)) * cY_2928) + (ToNum(GetI(v_2942, 2)) * sY_2929));
z0_2945 = (((-ToNum(GetI(v_2942, 0))) * sY_2929) + (ToNum(GetI(v_2942, 2)) * cY_2928));
return new Tup(((V)(x1_2944)), ((V)(((ToNum(GetI(v_2942, 1)) * cp_965) - (z0_2945 * sp_966)))), ((V)(((ToNum(GetI(v_2942, 1)) * sp_966) + (z0_2945 * cp_965)))));
return default;
}, 1, "", true);
{
foreach (V _k2946 in new JsIter(GetC(K_2923, "list", ref _ic1024[1378]))) {
V q_2947 = default;
q_2947 = _k2946;
double sT_2948 = 0;
double ct2_2949 = 0;
double st2_2950 = 0;
Tup d_2951 = default;
Tup tg_2952 = default;
V pr_2953 = default;
sT_2948 = FdLibm.Sin(ToNum(GetC(q_2947, "th", ref _ic1024[1379])));
ct2_2949 = FdLibm.Cos(ToNum(GetC(q_2947, "t", ref _ic1024[1380])));
st2_2950 = FdLibm.Sin(ToNum(GetC(q_2947, "t", ref _ic1024[1381])));
d_2951 = CallT(rot_2930, V.Undef, Arr(((V)((sT_2948 * ct2_2949))), ((V)((sT_2948 * st2_2950))), ((V)((-FdLibm.Cos(ToNum(GetC(q_2947, "th", ref _ic1024[1382]))))))));
tg_2952 = CallT(rot_2930, V.Undef, (Truthy(GetC(q_2947, "th", ref _ic1024[1383])) ? Arr(((V)((-st2_2950))), ((V)(ct2_2949)), ((V)(0D))) : Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))));
pr_2953 = FnTup((V _arrowThis2962, int _argc2954, V rr_2960, V ww_2961, V _a2958, V _a2959, V[] _rest2955) => {
return CallT(headT_984, V.Undef, Add(Add(cx0_2924, ((V)((ToNum(d_2951.Get(0)) * ToNum(rr_2960))))), ((V)((ToNum(tg_2952.Get(0)) * ToNum(ww_2961))))), Add(Add(cy0_2925, ((V)((ToNum(d_2951.Get(1)) * ToNum(rr_2960))))), ((V)((ToNum(tg_2952.Get(1)) * ToNum(ww_2961))))));
}, 2, "", true);
PushC(tris_2927, ref _mc1255[214], Arr(d_2951.Get(2), Call(pr_2953, V.Undef, ((V)((ToNum(GetC(K_2923, "rb", ref _ic1024[1384])) * 0.9))), GetC(K_2923, "w", ref _ic1024[1385])), Call(pr_2953, V.Undef, ((V)((ToNum(GetC(K_2923, "rt", ref _ic1024[1386])) * grow_2926))), ((V)(0D))), Call(pr_2953, V.Undef, ((V)((ToNum(GetC(K_2923, "rb", ref _ic1024[1387])) * 0.9))), ((V)((-ToNum(GetC(K_2923, "w", ref _ic1024[1388]))))))));
}
}
InvokeC(tris_2927, "sort", ref _mc1255[215], Fn((V _arrowThis2971, int _argc2963, V a_2969, V b_2970, V _a2967, V _a2968, V[] _rest2964) => {
return ((V)((ToNum(GetI(a_2969, 0)) - ToNum(GetI(b_2970, 0)))));
}, 2, "", true));
pth_2931 = Fn((V _arrowThis2979, int _argc2972, V L_2978, V _a2975, V _a2976, V _a2977, V[] _rest2973) => {
MC[] _mc2996 = _mc;
return InvokeC(InvokeC(L_2978, "map", ref _mc2996[216], Fn((V _arrowThis2995, int _argc2980, V _a2982, V _a2983, V _a2984, V _a2985, V[] _rest2981) => {
V z_2988 = default;
V a_2990 = default;
V b_2992 = default;
V c_2994 = default;
{ V _t2986 = ListOf(_a2982);
{ V _t2987 = GetIdx(_t2986, 0D);
z_2988 = _t2987; }
{ V _t2989 = GetIdx(_t2986, 1D);
a_2990 = _t2989; }
{ V _t2991 = GetIdx(_t2986, 2D);
b_2992 = _t2991; }
{ V _t2993 = GetIdx(_t2986, 3D);
c_2994 = _t2993; }
}
return ((V)(JsStrBuf.Begin().S("M").N(H397(ToNum(GetI(a_2990, 0)))).S(" ").N(H397(ToNum(GetI(a_2990, 1)))).S(" L").N(H397(ToNum(GetI(b_2992, 0)))).S(" ").N(H397(ToNum(GetI(b_2992, 1)))).S(" L").N(H397(ToNum(GetI(c_2994, 0)))).S(" ").N(H397(ToNum(GetI(c_2994, 1)))).S("Z").End()));
}, 1, "", true)), "join", ref _mc2996[217], ((V)(" ")));
}, 1, "", true);
Call(set_1000, V.Undef, GetC(E_943, "mane", ref _ic1024[1389]), ((V)("d")), Call(pth_2931, V.Undef, InvokeC(tris_2927, "filter", ref _mc1255[218], Fn((V _arrowThis3004, int _argc2997, V t_3003, V _a3000, V _a3001, V _a3002, V[] _rest2998) => {
return (LtN(GetI(t_3003, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
if (Truthy(GetC(E_943, "maneF", ref _ic1024[1390]))) {
Call(set_1000, V.Undef, GetC(E_943, "maneF", ref _ic1024[1391]), ((V)("d")), Call(pth_2931, V.Undef, InvokeC(tris_2927, "filter", ref _mc1255[219], Fn((V _arrowThis3012, int _argc3005, V t_3011, V _a3008, V _a3009, V _a3010, V[] _rest3006) => {
return (GeN(GetI(t_3011, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
}
} else {
if (Truthy(GetC(E_943, "mane", ref _ic1024[1392]))) {
double k_3013 = 0;
double rp_3014 = 0;
double tt_3015 = 0;
V HC_3016 = default;
V T_3017 = default;
k_3013 = ((1D + (H393(ToNum(GetC(P_939, "wide", ref _ic1024[1393])), 0D, 1D) * 0.1)) + (Max(0D, sq_972) * 0.05));
rp_3014 = (0.025 + (H393(ToNum(GetC(P_939, "wide", ref _ic1024[1394])), 0D, 1D) * 0.05));
tt_3015 = (ToNum(now_940) / 260D);
HC_3016 = (GetC(GetC(D_941, "mane", ref _ic1024[1395]), "c", ref _ic1024[1396]) is var _t3018 && Truthy(_t3018) ? _t3018 : Arr(HX_946, HY_947));
T_3017 = (SEqS(GetC(GetC(D_941, "mane", ref _ic1024[1397]), "mode", ref _ic1024[1398]), "body") ? glob_978 : headT_984);
Call(set_1000, V.Undef, GetC(E_943, "mane", ref _ic1024[1399]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_942, "mane", ref _ic1024[1400]), FnTup((V _arrowThis3027, int _argc3019, V x_3025, V y_3026, V _a3023, V _a3024, V[] _rest3020) => {
IC[] _ic3032 = _ic;
double dx_3028 = 0;
double dy_3029 = 0;
double th_3030 = 0;
double m_3031 = 0;
dx_3028 = (ToNum(x_3025) - ToNum(GetI(HC_3016, 0)));
dy_3029 = (ToNum(y_3026) - ToNum(GetI(HC_3016, 1)));
th_3030 = FdLibm.Atan2(dy_3029, dx_3028);
m_3031 = (k_3013 * (1D + ((rp_3014 * H393(ToNum(GetC(P_939, "wide", ref _ic3032[1401])), 0D, 1D)) * FdLibm.Sin((th_3030 * 7D)))));
return CallT(T_3017, V.Undef, Add(GetI(HC_3016, 0), ((V)((dx_3028 * m_3031)))), Add(GetI(HC_3016, 1), ((V)((dy_3029 * m_3031)))));
return default;
}, 2, "", true)));
}
}
}
}
InvokeC((GetC(E_943, "hx", ref _ic1024[1403]) is var _t3043 && Truthy(_t3043) ? _t3043 : Arr()), "forEach", ref _mc1255[220], Fn((V _arrowThis3041, int _argc3033, V el_3039, V i_3040, V _a3037, V _a3038, V[] _rest3034) => {
IC[] _ic3042 = _ic;
return Call(set_1000, V.Undef, el_3039, ((V)("d")), Call(toD_25, V.Undef, GetK(GetC(R_942, "hx", ref _ic3042[1402]), i_3040), wrapF_990));
}, 2, "", true));
if (Truthy(GetLen(GetC(E_943, "crown", ref _ic1024[1404])))) {
double ang_3044 = 0;
V bx_3045 = default;
V by_3046 = default;
double c_3047 = 0;
double sn_3048 = 0;
ang_3044 = (((((ToNum(GetC(P_939, "earR", ref _ic1024[1405])) - ToNum(GetC(P_939, "earL", ref _ic1024[1406]))) * 0.25) - (ToNum((GetC(I_938, "ed", ref _ic1024[1407]) is var _t3049 && Truthy(_t3049) ? _t3049 : ((V)(0D)))) * 2.5)) + (ToNum(GetC(P_939, "htilt", ref _ic1024[1408])) * 0.3)) * D2R_11);
{ V _t3050 = GetC(D_941, "crownBase", ref _ic1024[1409]);
{ V _t3051 = ListOf(_t3050);
{ V _t3052 = GetIdx(_t3051, 0D);
bx_3045 = _t3052; }
{ V _t3053 = GetIdx(_t3051, 1D);
by_3046 = _t3053; }
} }
c_3047 = FdLibm.Cos(ang_3044);
sn_3048 = FdLibm.Sin(ang_3044);
InvokeC(GetC(E_943, "crown", ref _ic1024[1414]), "forEach", ref _mc1255[221], Fn((V _arrowThis3062, int _argc3054, V el_3060, V i_3061, V _a3058, V _a3059, V[] _rest3055) => {
IC[] _ic3063 = _ic;
return Call(set_1000, V.Undef, el_3060, ((V)("d")), Call(toD_25, V.Undef, GetK(GetC(R_942, "crown", ref _ic3063[1410]), i_3061), FnTup((V _arrowThis3072, int _argc3064, V x_3070, V y_3071, V _a3068, V _a3069, V[] _rest3065) => {
IC[] _ic3075 = _ic;
double vx_3073 = 0;
double vy_3074 = 0;
vx_3073 = (ToNum(x_3070) - ToNum(bx_3045));
vy_3074 = (ToNum(y_3071) - ToNum(by_3046));
return CallT(sph_986, V.Undef, ((V)((ToNum(Add(bx_3045, ((V)((vx_3073 * c_3047))))) - (vy_3074 * sn_3048)))), Add(Add(Add(Add(by_3046, ((V)((vx_3073 * sn_3048)))), ((V)((vy_3074 * c_3047)))), ((V)((Min(0D, sq_972) * 2D)))), (GetC(D_941, "crownDy", ref _ic3075[1411]) is var _t3076 && Truthy(_t3076) ? _t3076 : ((V)(0D)))), (!GetC(D_941, "crownZ", ref _ic3075[1413]).IsNullish ? GetC(D_941, "crownZ", ref _ic3075[1412]) : ((V)((-3D)))));
return default;
}, 2, "", true)));
}, 2, "", true));
}
if (Truthy(GetLen(GetC(E_943, "pup", ref _ic1024[1415])))) {
V pcx_3077 = default;
V pcy_3078 = default;
V pr_3079 = default;
V BX_3080 = default;
V BY_3081 = default;
V BW_3082 = default;
V BH_3083 = default;
double t_3084 = 0;
double pdt_3085 = 0;
double pj_3086 = 0;
double fb_3087 = 0;
double td_3088 = 0;
double tl_3089 = 0;
double ca_3090 = 0;
double sa_3091 = 0;
double sq_3092 = 0;
double bl_3093 = 0;
{ V _t3094 = (GetC(D_941, "pupC", ref _ic1024[1416]) is var _t3095 && Truthy(_t3095) ? _t3095 : Arr(((V)(50D)), ((V)(71D)), ((V)(11D))));
{ V _t3096 = ListOf(_t3094);
{ V _t3097 = GetIdx(_t3096, 0D);
pcx_3077 = _t3097; }
{ V _t3098 = GetIdx(_t3096, 1D);
pcy_3078 = _t3098; }
{ V _t3099 = GetIdx(_t3096, 2D);
pr_3079 = _t3099; }
} }
{ V _t3100 = GetC(D_941, "body", ref _ic1024[1417]);
{ V _t3101 = ListOf(_t3100);
{ V _t3102 = GetIdx(_t3101, 0D);
BX_3080 = _t3102; }
{ V _t3103 = GetIdx(_t3101, 1D);
BY_3081 = _t3103; }
{ V _t3104 = GetIdx(_t3101, 2D);
BW_3082 = _t3104; }
{ V _t3105 = GetIdx(_t3101, 3D);
BH_3083 = _t3105; }
} }
t_3084 = (ToNum(now_940) / 1000D);
pdt_3085 = (Truthy(GetC(I_938, "pjT", ref _ic1024[1419])) ? Min(0.05, ((ToNum(now_940) - ToNum(GetC(I_938, "pjT", ref _ic1024[1418]))) / 1000D)) : 0.016);
SetC(I_938, "pjT", now_940, ref _ic1024[1420]);
SetC(I_938, "pj", Add((GetC(I_938, "pj", ref _ic1024[1421]) is var _t3106 && Truthy(_t3106) ? _t3106 : ((V)(0D))), ((V)((((Truthy(InvokeC(NewRegExp(RX4, "dance", ""), "test", ref _mc1255[222], GetC(GetC(I_938, "cur", ref _ic1024[1422]), "name", ref _ic1024[1423]))) ? 1D : 0D) - ToNum((GetC(I_938, "pj", ref _ic1024[1424]) is var _t3107 && Truthy(_t3107) ? _t3107 : ((V)(0D))))) * Min(1D, (pdt_3085 * 5D)))))), ref _ic1024[1425]);
pj_3086 = H391(ToNum(GetC(I_938, "pj", ref _ic1024[1426])));
fb_3087 = (ToNum(Add(pcy_3078, pr_3079)) - 1D);
td_3088 = ((((FdLibm.Sin((t_3084 * 1.3)) * 6D) * (1D - pj_3086)) + ((FdLibm.Sin(((t_3084 * System.Math.PI) * 2D)) * 9D) * pj_3086)) + (H393(ToNum((GetC(I_938, "ed", ref _ic1024[1427]) is var _t3108 && Truthy(_t3108) ? _t3108 : ((V)(0D)))), (-4D), 4D) * 2D));
tl_3089 = (td_3088 * D2R_11);
ca_3090 = FdLibm.Cos(tl_3089);
sa_3091 = FdLibm.Sin(tl_3089);
sq_3092 = ((((FdLibm.Sin((t_3084 * 2.6)) * 0.03) * (1D - pj_3086)) - ((H393(ToNum((GetC(P_939, "sq", ref _ic1024[1428]) is var _t3109 && Truthy(_t3109) ? _t3109 : ((V)(0D)))), (-0.3), 0.3) * 0.7) * pj_3086)) + (H393(ToNum((GetC(I_938, "ld", ref _ic1024[1429]) is var _t3110 && Truthy(_t3110) ? _t3110 : ((V)(0D)))), (-6D), 6D) * 0.008));
bl_3093 = (((ToNum(now_940) % 3400D) < 150D) ? 0.12 : 1D);
InvokeC(GetC(E_943, "pup", ref _ic1024[1460]), "forEach", ref _mc1255[223], Fn((V _arrowThis3119, int _argc3111, V el_3117, V i_3118, V _a3115, V _a3116, V[] _rest3112) => {
IC[] _ic3125 = _ic;
V h_3120 = default;
double ea_3121 = 0;
double ec_3122 = 0;
double es_3123 = 0;
double cs_3124 = 0;
h_3120 = GetK(GetC(D_941, "pup", ref _ic3125[1430]), i_3118);
ea_3121 = (Truthy(GetC(h_3120, "ear", ref _ic3125[1433])) ? ((((-ToNum(GetI(GetC(h_3120, "ear", ref _ic3125[1431]), 2))) * (((5D + ((FdLibm.Sin(((t_3084 * 2.6) - 0.9)) * 5D) * (1D - pj_3086))) + ((System.Math.Abs(FdLibm.Sin((((t_3084 * System.Math.PI) * 2D) - 0.6))) * 16D) * pj_3086)) + (H393(ToNum((GetC(I_938, "ld", ref _ic3125[1432]) is var _t3126 && Truthy(_t3126) ? _t3126 : ((V)(0D)))), (-6D), 6D) * 1.2))) * D2R_11) - ((td_3088 * 0.5) * D2R_11)) : 0D);
ec_3122 = FdLibm.Cos(ea_3121);
es_3123 = FdLibm.Sin(ea_3121);
cs_3124 = (Truthy(GetC(h_3120, "cheek", ref _ic3125[1434])) ? (1D + (pj_3086 * 0.18)) : 1D);
if (Truthy((((GetC(h_3120, "shine", ref _ic3125[1435]) is var _t3127 && Truthy(_t3127) ? _t3127 : GetC(h_3120, "mouthLine", ref _ic3125[1436])) is var _t3128 && Truthy(_t3128) ? _t3128 : GetC(h_3120, "joy", ref _ic3125[1437])) is var _t3129 && Truthy(_t3129) ? _t3129 : GetC(h_3120, "cheek", ref _ic3125[1438])))) {
Call(set_1000, V.Undef, el_3117, ((V)("opacity")), ((V)(H397((Truthy(GetC(h_3120, "joy", ref _ic3125[1442])) ? pj_3086 : (Truthy(GetC(h_3120, "cheek", ref _ic3125[1441])) ? Min(1D, ToNum(Add((GetC(h_3120, "op", ref _ic3125[1439]) is var _t3130 && Truthy(_t3130) ? _t3130 : ((V)(1D))), ((V)((pj_3086 * 0.4)))))) : (ToNum((GetC(h_3120, "op", ref _ic3125[1440]) is var _t3131 && Truthy(_t3131) ? _t3131 : ((V)(1D)))) * (1D - pj_3086))))))));
}
Call(set_1000, V.Undef, el_3117, ((V)("d")), Call(toD_25, V.Undef, GetK(GetC(R_942, "pup", ref _ic3125[1443]), i_3118), FnTup((V _arrowThis3140, int _argc3132, V x_3138, V y_3139, V _a3136, V _a3137, V[] _rest3133) => {
IC[] _ic3150 = _ic;
double u0_3141 = 0;
double v0_3142 = 0;
double zp_3143 = 0;
double p_3144 = 0;
double q_3145 = 0;
double dx_3146 = 0;
double v_3147 = 0;
double wc_3148 = 0;
double zb_3149 = 0;
if (Truthy(GetC(h_3120, "eye", ref _ic3150[1444]))) {
double dy_3151 = 0;
dy_3151 = (ToNum(y_3139) - ToNum(GetI(GetC(h_3120, "eye", ref _ic3150[1445]), 1)));
y_3139 = ((V)(((ToNum(GetI(GetC(h_3120, "eye", ref _ic3150[1446]), 1)) - (pj_3086 * 0.5)) + (dy_3151 * ((dy_3151 > 0D) ? (bl_3093 * (1D - (1.75 * pj_3086))) : bl_3093)))));
}
if (Truthy(GetC(h_3120, "joy", ref _ic3150[1447]))) {
y_3139 = Add(GetI(GetC(h_3120, "joy", ref _ic3150[1448]), 1), ((V)(((ToNum(y_3139) - ToNum(GetI(GetC(h_3120, "joy", ref _ic3150[1449]), 1))) * Max(0.05, pj_3086)))));
}
if (Truthy(GetC(h_3120, "cheek", ref _ic3150[1450]))) {
x_3138 = Add(GetI(GetC(h_3120, "cheek", ref _ic3150[1451]), 0), ((V)(((ToNum(x_3138) - ToNum(GetI(GetC(h_3120, "cheek", ref _ic3150[1452]), 0))) * cs_3124))));
y_3139 = Add(GetI(GetC(h_3120, "cheek", ref _ic3150[1453]), 1), ((V)(((ToNum(y_3139) - ToNum(GetI(GetC(h_3120, "cheek", ref _ic3150[1454]), 1))) * cs_3124))));
}
if (Truthy(GetC(h_3120, "ear", ref _ic3150[1455]))) {
double p_3152 = 0;
double q_3153 = 0;
p_3152 = (ToNum(x_3138) - ToNum(GetI(GetC(h_3120, "ear", ref _ic3150[1456]), 0)));
q_3153 = (ToNum(y_3139) - ToNum(GetI(GetC(h_3120, "ear", ref _ic3150[1457]), 1)));
x_3138 = ((V)((ToNum(Add(GetI(GetC(h_3120, "ear", ref _ic3150[1458]), 0), ((V)((p_3152 * ec_3122))))) - (q_3153 * es_3123))));
y_3139 = Add(Add(GetI(GetC(h_3120, "ear", ref _ic3150[1459]), 1), ((V)((p_3152 * es_3123)))), ((V)((q_3153 * ec_3122))));
}
u0_3141 = (ToNum(x_3138) - ToNum(pcx_3077));
v0_3142 = (ToNum(y_3139) - ToNum(pcy_3078));
zp_3143 = ((System.Math.Sqrt(Max(0D, (1D - (((u0_3141 * u0_3141) + (v0_3142 * v0_3142)) / (ToNum(pr_3079) * ToNum(pr_3079)))))) * ToNum(pr_3079)) * 0.5);
x_3138 = Add(pcx_3077, ((V)((u0_3141 * (1D - (sq_3092 * 0.5))))));
y_3139 = ((V)((fb_3087 + ((ToNum(y_3139) - fb_3087) * (1D + sq_3092)))));
p_3144 = (ToNum(x_3138) - ToNum(pcx_3077));
q_3145 = (ToNum(y_3139) - fb_3087);
x_3138 = ((V)((ToNum(Add(pcx_3077, ((V)((p_3144 * ca_3090))))) - (q_3145 * sa_3091))));
y_3139 = ((V)(((fb_3087 + (p_3144 * sa_3091)) + (q_3145 * ca_3090))));
dx_3146 = (ToNum(x_3138) - ToNum(BX_3080));
v_3147 = H393(((ToNum(y_3139) - ToNum(BY_3081)) / ToNum(BH_3083)), (-1D), 1D);
wc_3148 = (ToNum(BW_3082) * System.Math.Sqrt((1D - ((v_3147 * v_3147) * 0.36))));
zb_3149 = System.Math.Sqrt(Max(0D, ((wc_3148 * wc_3148) - (dx_3146 * dx_3146))));
return CallT(glob_978, V.Undef, Add(Add(BX_3080, ((V)((dx_3146 * cyb_961)))), ((V)(((zb_3149 + zp_3143) * syb_962)))), y_3139);
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
Call(set_1000, V.Undef, GetC(GetC(I_938, "pg", ref _ic1024[1461]), "pup", ref _ic1024[1462]), ((V)("opacity")), ((V)(H397(H391(((cyb_961 + 0.15) / 0.35))))));
}
if (Truthy(GetC(E_943, "cr", ref _ic1024[1463]))) {
V C_3154 = default;
V Q_3155 = default;
double N_3156 = 0;
V W_3157 = default;
V ty_3158 = default;
V keys2_3159 = default;
V RB_3160 = default;
V rS_3161 = default;
V pt_3162 = default;
V dep_3163 = default;
V P2_3164 = default;
V hx_3165 = default;
V cD_3166 = default;
V cB_3167 = default;
V cL_3168 = default;
V mix_3169 = default;
V vis_3170 = default;
double k0_3171 = 0;
V run_3172 = default;
V line_3173 = default;
Call(set_1000, V.Undef, GetI(GetC(GetC(E_943, "cr", ref _ic1024[1464]), "mk", ref _ic1024[1465]), 0), ((V)("d")), InvokeC(GetC(E_943, "body", ref _ic1024[1466]), "getAttribute", ref _mc1255[224], ((V)("d"))));
Call(set_1000, V.Undef, GetI(GetC(GetC(E_943, "cr", ref _ic1024[1467]), "mk", ref _ic1024[1468]), 1), ((V)("d")), skD_1003);
C_3154 = GetC(GetC(D_941, "collar", ref _ic1024[1469]), "ring", ref _ic1024[1470]);
Q_3155 = GetC(E_943, "cr", ref _ic1024[1471]);
N_3156 = 48D;
W_3157 = GetC(C_3154, "w", ref _ic1024[1472]);
ty_3158 = Fn((V _arrowThis3181, int _argc3174, V t_3180, V _a3177, V _a3178, V _a3179, V[] _rest3175) => {
IC[] _ic3183 = _ic;
double c_3182 = 0;
c_3182 = FdLibm.Cos(ToNum(t_3180));
return Add(GetC(C_3154, "ys", ref _ic3183[1473]), ((V)(((ToNum(((c_3182 >= 0D) ? GetC(C_3154, "af", ref _ic3183[1474]) : GetC(C_3154, "ab", ref _ic3183[1475]))) * c_3182) * c_3182))));
return default;
}, 1, "", true);
keys2_3159 = keys_1006;
SetC(keys2_3159, "collar", ((V)(1.5)), ref _ic1024[1476]);
RB_3160 = GetC(D_941, "body", ref _ic1024[1477]);
rS_3161 = Fn((V _arrowThis3191, int _argc3184, V y_3190, V _a3187, V _a3188, V _a3189, V[] _rest3185) => {
IC[] _ic3194 = _ic;
double a_3192 = 0;
double b_3193 = 0;
a_3192 = ((ToNum(y_3190) - ToNum(HY_947)) / ToNum(SRY_951));
b_3193 = ((ToNum(y_3190) - ToNum(GetI(RB_3160, 1))) / ToNum(GetI(RB_3160, 3)));
return Add(((V)(Max((((a_3192 * a_3192) < 1D) ? (ToNum(SR_949) * System.Math.Sqrt((1D - (a_3192 * a_3192)))) : 0D), (((b_3193 * b_3193) < 1D) ? (ToNum(GetI(RB_3160, 2)) * System.Math.Sqrt((1D - (b_3193 * b_3193)))) : 0D)))), (GetC(C_3154, "pad", ref _ic3194[1478]) is var _t3195 && Truthy(_t3195) ? _t3195 : ((V)(0.25))));
return default;
}, 1, "", true);
pt_3162 = FnTup((V _arrowThis3204, int _argc3196, V t_3202, V dy_3203, V _a3200, V _a3201, V[] _rest3197) => {
V y_3205 = default;
V r_3206 = default;
y_3205 = Add(Call(ty_3158, V.Undef, t_3202), dy_3203);
r_3206 = Call(rS_3161, V.Undef, y_3205);
return CallT(byw_998, V.Undef, ((V)((50D + (ToNum(r_3206) * FdLibm.Sin(ToNum(t_3202)))))), y_3205, ((V)((ToNum(r_3206) * FdLibm.Cos(ToNum(t_3202))))));
return default;
}, 2, "", true);
dep_3163 = Fn((V _arrowThis3214, int _argc3207, V t_3213, V _a3210, V _a3211, V _a3212, V[] _rest3208) => {
IC[] _ic3215 = _ic;
return ((V)(((((-ToNum(GetC(C_3154, "rx", ref _ic3215[1479]))) * FdLibm.Sin(ToNum(t_3213))) * syb_962) + ((ToNum(GetC(C_3154, "rz", ref _ic3215[1480])) * FdLibm.Cos(ToNum(t_3213))) * cyb_961))));
}, 1, "", true);
P2_3164 = Fn((V _arrowThis3223, int _argc3216, V q_3222, V _a3219, V _a3220, V _a3221, V[] _rest3217) => {
return ((V)(JsStrBuf.Begin().N(H397(ToNum(GetI(q_3222, 0)))).S(" ").N(H397(ToNum(GetI(q_3222, 1)))).End()));
}, 1, "", true);
hx_3165 = FnTup((V _arrowThis3231, int _argc3224, V c_3230, V _a3227, V _a3228, V _a3229, V[] _rest3225) => {
MC[] _mc3232 = _mc;
return new Tup(((V)(ParseInt(InvokeC(c_3230, "slice", ref _mc3232[225], ((V)(1D)), ((V)(3D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3230, "slice", ref _mc3232[226], ((V)(3D)), ((V)(5D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3230, "slice", ref _mc3232[227], ((V)(5D)), ((V)(7D))), ((V)(16D))))));
}, 1, "", true);
cD_3166 = Call(hx_3165, V.Undef, GetC(C_3154, "dark", ref _ic1024[1481]));
cB_3167 = Call(hx_3165, V.Undef, GetC(GetC(D_941, "collar", ref _ic1024[1482]), "fill", ref _ic1024[1483]));
cL_3168 = Call(hx_3165, V.Undef, GetC(C_3154, "light", ref _ic1024[1484]));
mix_3169 = Fn((V _arrowThis3242, int _argc3233, V a_3239, V b_3240, V f_3241, V _a3238, V[] _rest3234) => {
MC[] _mc3252 = _mc;
return InvokeC(a_3239, "map", ref _mc3252[228], Fn((V _arrowThis3251, int _argc3243, V v_3249, V i_3250, V _a3247, V _a3248, V[] _rest3244) => {
return ((V)(Round(ToNum(Add(v_3249, ((V)(((ToNum(GetK(b_3240, i_3250)) - ToNum(v_3249)) * ToNum(f_3241)))))))));
}, 2, "", true));
}, 3, "", true);
vis_3170 = Arr();
{
double i_3253 = 0;
i_3253 = 0D;
while (true) {
if (!((i_3253 < N_3156))) break;
double t0_3255 = 0;
double t1_3256 = 0;
double tm_3257 = 0;
V seg_3258 = default;
double nx_3259 = 0;
double nz_3260 = 0;
double lam_3261 = 0;
V col_3262 = default;
V cs_3263 = default;
t0_3255 = ((i_3253 / N_3156) * TAU_12);
t1_3256 = (((i_3253 + 1D) / N_3156) * TAU_12);
tm_3257 = ((t0_3255 + t1_3256) / 2D);
seg_3258 = GetIdx(GetC(Q_3155, "segs", ref _ic1024[1485]), i_3253);
if (LeN(Call(dep_3163, V.Undef, ((V)(tm_3257))), 0D)) {
InvokeC(seg_3258, "setAttribute", ref _mc1255[229], ((V)("d")), ((V)("")));
goto _cont3254;
}
PushC(vis_3170, ref _mc1255[230], ((V)(i_3253)));
nx_3259 = ((FdLibm.Sin(tm_3257) * cyb_961) + (FdLibm.Cos(tm_3257) * syb_962));
nz_3260 = (((-FdLibm.Sin(tm_3257)) * syb_962) + (FdLibm.Cos(tm_3257) * cyb_961));
lam_3261 = H393(((((-0.42) * nx_3259) + (0.9 * nz_3260)) / 0.993), 0D, 1D);
col_3262 = ((lam_3261 < 0.6) ? Call(mix_3169, V.Undef, cD_3166, cB_3167, ((V)((lam_3261 / 0.6)))) : Call(mix_3169, V.Undef, cB_3167, cL_3168, ((V)((((lam_3261 - 0.6) / 0.4) * 0.45)))));
cs_3263 = ((V)(JsStrBuf.Begin().S("rgb(").V(InvokeC(col_3262, "join", ref _mc1255[231], ((V)(",")))).S(")").End()));
Call(set_1000, V.Undef, seg_3258, ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3162, V.Undef, ((V)(t0_3255)), ((V)(0D))), Call(pt_3162, V.Undef, ((V)(t1_3256)), ((V)(0D))), Call(pt_3162, V.Undef, ((V)(t1_3256)), W_3157), Call(pt_3162, V.Undef, ((V)(t0_3255)), W_3157)), "map", ref _mc1255[232], P2_3164), "join", ref _mc1255[233], ((V)("L")))).S("Z").End())));
Call(set_1000, V.Undef, seg_3258, ((V)("fill")), cs_3263);
Call(set_1000, V.Undef, seg_3258, ((V)("stroke")), cs_3263);
_cont3254: ;
i_3253++;
}
}
k0_3171 = 0D;
{
double j_3264 = 0;
j_3264 = 0D;
while (true) {
if (!(Lt(((V)(j_3264)), GetLen(vis_3170)))) break;
if (!SEqN(GetIdx(vis_3170, ((ToNum(Add(((V)(j_3264)), GetLen(vis_3170))) - 1D) % ToNum(GetLen(vis_3170)))), ((ToNum(Add(GetIdx(vis_3170, j_3264), ((V)(N_3156)))) - 1D) % N_3156))) {
k0_3171 = j_3264;
break;
}
j_3264++;
}
}
run_3172 = InvokeC(InvokeC(vis_3170, "slice", ref _mc1255[235], ((V)(k0_3171))), "concat", ref _mc1255[236], InvokeC(vis_3170, "slice", ref _mc1255[234], ((V)(0D)), ((V)(k0_3171))));
line_3173 = Fn((V _arrowThis3273, int _argc3266, V dy_3272, V _a3269, V _a3270, V _a3271, V[] _rest3267) => {
MC[] _mc3282 = _mc;
return ((V)((Truthy(GetLen(run_3172)) ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(run_3172, "map", ref _mc3282[237], Fn((V _arrowThis3281, int _argc3274, V i_3280, V _a3277, V _a3278, V _a3279, V[] _rest3275) => {
return Call(P2_3164, V.Undef, Call(pt_3162, V.Undef, ((V)(((ToNum(i_3280) / N_3156) * TAU_12))), dy_3272));
}, 1, "", true)), "concat", ref _mc3282[238], Arr(Call(P2_3164, V.Undef, Call(pt_3162, V.Undef, ((V)(((ToNum(Add(GetIdx(run_3172, (ToNum(GetLen(run_3172)) - 1D)), ((V)(1D)))) / N_3156) * TAU_12))), dy_3272)))), "join", ref _mc3282[239], ((V)("L")))).End() : "")));
}, 1, "", true);
Call(set_1000, V.Undef, GetC(Q_3155, "sh", ref _ic1024[1486]), ((V)("d")), Call(line_3173, V.Undef, Add(W_3157, ((V)(0.7)))));
Call(set_1000, V.Undef, GetC(Q_3155, "hl", ref _ic1024[1487]), ((V)("d")), Call(line_3173, V.Undef, ((V)(0.45))));
Call(set_1000, V.Undef, GetC(Q_3155, "lo", ref _ic1024[1488]), ((V)("d")), Call(line_3173, V.Undef, ((V)((ToNum(W_3157) - 0.35)))));
Call(set_1000, V.Undef, GetC(Q_3155, "st", ref _ic1024[1489]), ((V)("d")), Call(line_3173, V.Undef, ((V)((ToNum(W_3157) * 0.5)))));
{
V db_3283 = default;
double o_3284 = 0;
double d1_3285 = 0;
double d2_3286 = 0;
V Bq_3287 = default;
db_3283 = Call(dep_3163, V.Undef, ((V)(System.Math.PI)));
o_3284 = H391(((ToNum(db_3283) - 5D) / 5D));
d1_3285 = (2.4 / ToNum(GetC(C_3154, "rz", ref _ic1024[1490])));
d2_3286 = (1.25 / ToNum(GetC(C_3154, "rz", ref _ic1024[1491])));
Bq_3287 = Fn((V _arrowThis3297, int _argc3288, V a_3294, V y0_3295, V y1_3296, V _a3293, V[] _rest3289) => {
MC[] _mc3298 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3162, V.Undef, ((V)((System.Math.PI - ToNum(a_3294)))), y0_3295), Call(pt_3162, V.Undef, Add(((V)(System.Math.PI)), a_3294), y0_3295), Call(pt_3162, V.Undef, Add(((V)(System.Math.PI)), a_3294), y1_3296), Call(pt_3162, V.Undef, ((V)((System.Math.PI - ToNum(a_3294)))), y1_3296)), "map", ref _mc3298[240], P2_3164), "join", ref _mc3298[241], ((V)("L")))).S("Z").End()));
}, 3, "", true);
if ((o_3284 > 0.01)) {
Call(set_1000, V.Undef, GetC(Q_3155, "bk", ref _ic1024[1492]), ((V)("d")), Call(Bq_3287, V.Undef, ((V)(d1_3285)), ((V)((-0.9))), Add(W_3157, ((V)(0.9)))));
Call(set_1000, V.Undef, GetC(Q_3155, "bki", ref _ic1024[1493]), ((V)("d")), Call(Bq_3287, V.Undef, ((V)(d2_3286)), ((V)(0.25)), ((V)((ToNum(W_3157) - 0.25)))));
Call(set_1000, V.Undef, GetC(Q_3155, "bkp", ref _ic1024[1494]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(P2_3164, V.Undef, Call(pt_3162, V.Undef, ((V)((System.Math.PI - d2_3286))), ((V)((ToNum(W_3157) / 2D)))))).S("L").V(Call(P2_3164, V.Undef, Call(pt_3162, V.Undef, ((V)((System.Math.PI + (d1_3285 * 0.15)))), ((V)((ToNum(W_3157) / 2D)))))).End())));
} else {
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1255[242], Fn((V _arrowThis3306, int _argc3299, V k_3305, V _a3302, V _a3303, V _a3304, V[] _rest3300) => {
return Call(set_1000, V.Undef, GetK(Q_3155, k_3305), ((V)("d")), ((V)("")));
}, 1, "", true));
}
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1255[243], Fn((V _arrowThis3314, int _argc3307, V k_3313, V _a3310, V _a3311, V _a3312, V[] _rest3308) => {
return Call(set_1000, V.Undef, GetK(Q_3155, k_3313), ((V)("opacity")), ((V)(H397(o_3284))));
}, 1, "", true));
}
{
V T_3315 = default;
Tup A_3316 = default;
V df_3317 = default;
double o_3318 = 0;
V G2_3319 = default;
double dt_3320 = 0;
double vx_3321 = 0;
double vy_3322 = 0;
double ax_3323 = 0;
double ay_3324 = 0;
V Lh_3325 = default;
double g_3326 = 0;
V a_3327 = default;
Tup rc_3328 = default;
V tc_3329 = default;
double fx_3330 = 0;
V rot_3331 = default;
T_3315 = GetC(D_941, "tag", ref _ic1024[1495]);
A_3316 = CallT(pt_3162, V.Undef, ((V)(0D)), Add(W_3157, ((V)(0.2))));
df_3317 = Call(dep_3163, V.Undef, ((V)(0D)));
o_3318 = H391(((cyb_961 + 0.06) / 0.16));
G2_3319 = (GetC(I_938, "tgp", ref _ic1024[1496]) is var _t3332 && Truthy(_t3332) ? _t3332 : SetC(I_938, "tgp", Lit(ref _sh[22], _ln[22], ((V)(0D)), ((V)(0D)), A_3316.Get(0), A_3316.Get(1), ((V)(0D)), ((V)(0D)), now_940), ref _ic1024[1497]));
dt_3320 = H393(((ToNum(now_940) - ToNum(GetC(G2_3319, "t", ref _ic1024[1498]))) / 1000D), 0.001, 0.05);
vx_3321 = ((ToNum(A_3316.Get(0)) - ToNum(GetC(G2_3319, "x", ref _ic1024[1499]))) / dt_3320);
vy_3322 = ((ToNum(A_3316.Get(1)) - ToNum(GetC(G2_3319, "y", ref _ic1024[1500]))) / dt_3320);
ax_3323 = H393(((vx_3321 - ToNum(GetC(G2_3319, "vx", ref _ic1024[1501]))) / dt_3320), (-4000D), 4000D);
ay_3324 = H393(((vy_3322 - ToNum(GetC(G2_3319, "vy", ref _ic1024[1502]))) / dt_3320), (-4000D), 4000D);
Lh_3325 = Add(GetC(T_3315, "r", ref _ic1024[1503]), ((V)(1.7)));
g_3326 = 700D;
OpSetC(G2_3319, "v", 0, ((V)(((((((-(g_3326 - ay_3324)) / ToNum(Lh_3325)) * FdLibm.Sin(ToNum(GetC(G2_3319, "a", ref _ic1024[1504])))) - ((ax_3323 / ToNum(Lh_3325)) * FdLibm.Cos(ToNum(GetC(G2_3319, "a", ref _ic1024[1505]))))) - (3.2 * ToNum(GetC(G2_3319, "v", ref _ic1024[1506])))) * dt_3320))), ref _ic1024[1507]);
SetC(G2_3319, "a", ((V)(H393(ToNum(Add(GetC(G2_3319, "a", ref _ic1024[1508]), ((V)((ToNum(GetC(G2_3319, "v", ref _ic1024[1509])) * dt_3320))))), (-0.95), 0.95))), ref _ic1024[1510]);
SetC(G2_3319, "x", A_3316.Get(0), ref _ic1024[1511]);
SetC(G2_3319, "y", A_3316.Get(1), ref _ic1024[1512]);
SetC(G2_3319, "vx", ((V)(vx_3321)), ref _ic1024[1513]);
SetC(G2_3319, "vy", ((V)(vy_3322)), ref _ic1024[1514]);
SetC(G2_3319, "t", now_940, ref _ic1024[1515]);
a_3327 = Add(GetC(G2_3319, "a", ref _ic1024[1516]), ((V)((FdLibm.Sin((ToNum(now_940) / 900D)) * 0.035))));
rc_3328 = new Tup(Add(A_3316.Get(0), ((V)((FdLibm.Sin(ToNum(a_3327)) * 1.1)))), Add(A_3316.Get(1), ((V)((FdLibm.Cos(ToNum(a_3327)) * 1.1)))));
tc_3329 = Arr(Add(A_3316.Get(0), ((V)((FdLibm.Sin(ToNum(a_3327)) * ToNum(Lh_3325))))), Add(A_3316.Get(1), ((V)((FdLibm.Cos(ToNum(a_3327)) * ToNum(Lh_3325))))));
fx_3330 = (0.22 + (0.78 * System.Math.Abs(cyb_961)));
rot_3331 = ((V)(JsStrBuf.Begin().S("rotate(").N(H397(((-ToNum(a_3327)) / D2R_11))).S(" ").V(InvokeC(Call(P2_3164, V.Undef, tc_3329), "replace", ref _mc1255[244], ((V)(" ")), ((V)(" ")))).S(")").End()));
Call(set_1000, V.Undef, GetC(Q_3155, "rg", ref _ic1024[1517]), ((V)("cx")), ((V)(H397(ToNum(rc_3328.Get(0))))));
Call(set_1000, V.Undef, GetC(Q_3155, "rg", ref _ic1024[1518]), ((V)("cy")), ((V)(H397(ToNum(rc_3328.Get(1))))));
Call(set_1000, V.Undef, GetC(Q_3155, "rg", ref _ic1024[1519]), ((V)("rx")), ((V)(H397((1.05 * fx_3330)))));
Call(set_1000, V.Undef, GetC(Q_3155, "rg", ref _ic1024[1520]), ((V)("ry")), ((V)(1.05)));
InvokeC(Arr(Arr(GetC(Q_3155, "tg", ref _ic1024[1523]), ((V)(1D))), Arr(GetC(Q_3155, "ti", ref _ic1024[1524]), ((V)(0.62)))), "forEach", ref _mc1255[245], Fn((V _arrowThis3344, int _argc3333, V _a3335, V _a3336, V _a3337, V _a3338, V[] _rest3334) => {
IC[] _ic3345 = _ic;
V e_3341 = default;
V k_3343 = default;
{ V _t3339 = ListOf(_a3335);
{ V _t3340 = GetIdx(_t3339, 0D);
e_3341 = _t3340; }
{ V _t3342 = GetIdx(_t3339, 1D);
k_3343 = _t3342; }
}
Call(set_1000, V.Undef, e_3341, ((V)("cx")), ((V)(H397(ToNum(GetI(tc_3329, 0))))));
Call(set_1000, V.Undef, e_3341, ((V)("cy")), ((V)(H397(ToNum(GetI(tc_3329, 1))))));
Call(set_1000, V.Undef, e_3341, ((V)("rx")), ((V)(H397(((ToNum(GetC(T_3315, "r", ref _ic3345[1521])) * ToNum(k_3343)) * fx_3330)))));
Call(set_1000, V.Undef, e_3341, ((V)("ry")), ((V)(H397((ToNum(GetC(T_3315, "r", ref _ic3345[1522])) * ToNum(k_3343))))));
Call(set_1000, V.Undef, e_3341, ((V)("transform")), rot_3331);
return default;
}, 1, "", true));
Call(set_1000, V.Undef, GetC(Q_3155, "gl", ref _ic1024[1525]), ((V)("cx")), ((V)(H397((ToNum(GetI(tc_3329, 0)) - ((ToNum(GetC(T_3315, "r", ref _ic1024[1526])) * 0.38) * fx_3330))))));
Call(set_1000, V.Undef, GetC(Q_3155, "gl", ref _ic1024[1527]), ((V)("cy")), ((V)(H397((ToNum(GetI(tc_3329, 1)) - (ToNum(GetC(T_3315, "r", ref _ic1024[1528])) * 0.42))))));
Call(set_1000, V.Undef, GetC(Q_3155, "gl", ref _ic1024[1529]), ((V)("rx")), ((V)(H397(((ToNum(GetC(T_3315, "r", ref _ic1024[1530])) * 0.3) * fx_3330)))));
Call(set_1000, V.Undef, GetC(Q_3155, "gl", ref _ic1024[1531]), ((V)("ry")), ((V)(H397((ToNum(GetC(T_3315, "r", ref _ic1024[1532])) * 0.2)))));
Call(set_1000, V.Undef, GetC(Q_3155, "gl", ref _ic1024[1533]), ((V)("transform")), rot_3331);
InvokeC(Arr(GetC(Q_3155, "rg", ref _ic1024[1534]), GetC(Q_3155, "tg", ref _ic1024[1535]), GetC(Q_3155, "ti", ref _ic1024[1536])), "forEach", ref _mc1255[246], Fn((V _arrowThis3353, int _argc3346, V e_3352, V _a3349, V _a3350, V _a3351, V[] _rest3347) => {
return Call(set_1000, V.Undef, e_3352, ((V)("opacity")), ((V)(H397(o_3318))));
}, 1, "", true));
Call(set_1000, V.Undef, GetC(Q_3155, "gl", ref _ic1024[1537]), ((V)("opacity")), ((V)(H397((o_3318 * 0.75)))));
}
}
if (Truthy(GetC(E_943, "collar", ref _ic1024[1538]))) {
if (Truthy(GetC(GetC(D_941, "collar", ref _ic1024[1539]), "head", ref _ic1024[1540]))) {
V T_3354 = default;
double fa_3355 = 0;
double ca_3356 = 0;
double sa_3357 = 0;
double fl_3358 = 0;
T_3354 = (GetC(D_941, "tag", ref _ic1024[1541]) is var _t3359 && Truthy(_t3359) ? _t3359 : Lit(ref _sh[23], _ln[23], ((V)(50D)), ((V)(66D))));
fa_3355 = (((((((-ToNum((GetC(I_938, "ed", ref _ic1024[1542]) is var _t3360 && Truthy(_t3360) ? _t3360 : ((V)(0D))))) * 4D) + (ToNum(GetC(P_939, "lean", ref _ic1024[1543])) * 1.5)) + (ToNum(GetC(P_939, "htilt", ref _ic1024[1544])) * 0.4)) - (ToNum((GetC(I_938, "ld", ref _ic1024[1545]) is var _t3361 && Truthy(_t3361) ? _t3361 : ((V)(0D)))) * 1.2)) + (FdLibm.Sin((ToNum(now_940) / 520D)) * 2D)) * D2R_11);
ca_3356 = FdLibm.Cos(fa_3355);
sa_3357 = FdLibm.Sin(fa_3355);
fl_3358 = ((1D + (FdLibm.Sin((ToNum(now_940) / 430D)) * 0.05)) + (H393(ToNum((GetC(I_938, "ld", ref _ic1024[1546]) is var _t3362 && Truthy(_t3362) ? _t3362 : ((V)(0D)))), (-10D), 10D) * 0.012));
Call(set_1000, V.Undef, GetC(E_943, "collar", ref _ic1024[1547]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_942, "collar", ref _ic1024[1548]), FnTup((V _arrowThis3371, int _argc3363, V x_3369, V y_3370, V _a3367, V _a3368, V[] _rest3364) => {
IC[] _ic3374 = _ic;
double u_3372 = 0;
double v_3373 = 0;
u_3372 = ((ToNum(x_3369) - ToNum(GetC(T_3354, "x", ref _ic3374[1549]))) * fl_3358);
v_3373 = (ToNum(y_3370) - ToNum(GetC(T_3354, "y", ref _ic3374[1550])));
return CallT(face_988, V.Undef, ((V)((ToNum(Add(GetC(T_3354, "x", ref _ic3374[1551]), ((V)((u_3372 * ca_3356))))) - (v_3373 * sa_3357)))), Add(Add(GetC(T_3354, "y", ref _ic3374[1552]), ((V)((u_3372 * sa_3357)))), ((V)((v_3373 * ca_3356)))));
return default;
}, 2, "", true)));
Call(set_1000, V.Undef, GetC(E_943, "collar", ref _ic1024[1553]), ((V)("opacity")), ((V)(H397(ToNum(Call(zc_992, V.Undef, GetC(T_3354, "x", ref _ic1024[1554]), GetC(T_3354, "y", ref _ic1024[1555])))))));
} else {
if (Truthy(GetC(GetC(D_941, "collar", ref _ic1024[1556]), "body", ref _ic1024[1557]))) {
V T_3375 = default;
V cz_3376 = default;
double fa_3377 = 0;
double ca_3378 = 0;
double sa_3379 = 0;
double fl_3380 = 0;
T_3375 = GetC(D_941, "tag", ref _ic1024[1558]);
cz_3376 = (GetC(GetC(D_941, "collar", ref _ic1024[1559]), "z", ref _ic1024[1560]) is var _t3381 && Truthy(_t3381) ? _t3381 : ((V)(14D)));
fa_3377 = ((((FdLibm.Sin((ToNum(now_940) / 520D)) * 3D) + (ToNum(GetC(P_939, "lean", ref _ic1024[1561])) * 1.5)) - (ToNum((GetC(I_938, "ld", ref _ic1024[1562]) is var _t3382 && Truthy(_t3382) ? _t3382 : ((V)(0D)))) * 1.2)) * D2R_11);
ca_3378 = FdLibm.Cos(fa_3377);
sa_3379 = FdLibm.Sin(fa_3377);
fl_3380 = (1D + (FdLibm.Sin((ToNum(now_940) / 430D)) * 0.05));
Call(set_1000, V.Undef, GetC(E_943, "collar", ref _ic1024[1563]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_942, "collar", ref _ic1024[1564]), FnTup((V _arrowThis3391, int _argc3383, V x_3389, V y_3390, V _a3387, V _a3388, V[] _rest3384) => {
IC[] _ic3394 = _ic;
double u_3392 = 0;
double v_3393 = 0;
u_3392 = ((ToNum(x_3389) - ToNum(GetC(T_3375, "x", ref _ic3394[1565]))) * fl_3380);
v_3393 = (ToNum(y_3390) - ToNum(GetC(T_3375, "y", ref _ic3394[1566])));
return CallT(byw_998, V.Undef, ((V)((ToNum(Add(GetC(T_3375, "x", ref _ic3394[1567]), ((V)((u_3392 * ca_3378))))) - (v_3393 * sa_3379)))), Add(Add(GetC(T_3375, "y", ref _ic3394[1568]), ((V)((u_3392 * sa_3379)))), ((V)((v_3393 * ca_3378)))), cz_3376);
return default;
}, 2, "", true)));
Call(set_1000, V.Undef, GetC(E_943, "collar", ref _ic1024[1569]), ((V)("opacity")), ((V)(H397(H391((ToNum(Call(bywZ_999, V.Undef, GetC(T_3375, "x", ref _ic1024[1570]), cz_3376)) / 4D))))));
} else {
Call(set_1000, V.Undef, GetC(E_943, "collar", ref _ic1024[1571]), ((V)("d")), Call(toD_25, V.Undef, GetC(R_942, "collar", ref _ic1024[1572]), glob_978));
}
}
}
if (Truthy((GetC(E_943, "tag", ref _ic1024[1573]) is var _t3395 && !Truthy(_t3395) ? _t3395 : GetC(GetC(D_941, "collar", ref _ic1024[1574]), "head", ref _ic1024[1575])))) {
V T_3396 = default;
T_3396 = GetC(D_941, "tag", ref _ic1024[1576]);
Call(set_1000, V.Undef, GetC(E_943, "tag", ref _ic1024[1577]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, GetC(T_3396, "x", ref _ic1024[1578]), GetC(T_3396, "y", ref _ic1024[1579]), GetC(T_3396, "r", ref _ic1024[1580]), GetC(T_3396, "r", ref _ic1024[1581]), ((V)(0D)), ((V)(8D))), face_988));
Call(set_1000, V.Undef, GetC(E_943, "tag", ref _ic1024[1582]), ((V)("opacity")), ((V)(H397(ToNum(Call(zc_992, V.Undef, GetC(T_3396, "x", ref _ic1024[1583]), GetC(T_3396, "y", ref _ic1024[1584])))))));
} else {
if (Truthy((GetC(E_943, "tag", ref _ic1024[1585]) is var _t3397 && !Truthy(_t3397) ? _t3397 : GetC(GetC(D_941, "collar", ref _ic1024[1586]), "body", ref _ic1024[1587])))) {
V T_3398 = default;
V cz_3399 = default;
T_3398 = GetC(D_941, "tag", ref _ic1024[1588]);
cz_3399 = Add((GetC(GetC(D_941, "collar", ref _ic1024[1589]), "z", ref _ic1024[1590]) is var _t3400 && Truthy(_t3400) ? _t3400 : ((V)(14D))), ((V)(0.5)));
Call(set_1000, V.Undef, GetC(E_943, "tag", ref _ic1024[1591]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, GetC(T_3398, "x", ref _ic1024[1592]), GetC(T_3398, "y", ref _ic1024[1593]), GetC(T_3398, "r", ref _ic1024[1594]), GetC(T_3398, "r", ref _ic1024[1595]), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis3409, int _argc3401, V x_3407, V y_3408, V _a3405, V _a3406, V[] _rest3402) => {
return CallT(byw_998, V.Undef, x_3407, y_3408, cz_3399);
}, 2, "", true)));
Call(set_1000, V.Undef, GetC(E_943, "tag", ref _ic1024[1596]), ((V)("opacity")), ((V)(H397(H391((ToNum(Call(bywZ_999, V.Undef, GetC(T_3398, "x", ref _ic1024[1597]), cz_3399)) / 4D))))));
} else {
if (Truthy(GetC(E_943, "tag", ref _ic1024[1598]))) {
V T_3410 = default;
double sw_3411 = 0;
double cz_3412 = 0;
V tx_3413 = default;
V ty_3414 = default;
double X_3415 = 0;
T_3410 = GetC(D_941, "tag", ref _ic1024[1599]);
sw_3411 = ((((((-ToNum((GetC(I_938, "ed", ref _ic1024[1600]) is var _t3416 && Truthy(_t3416) ? _t3416 : ((V)(0D))))) * 6D) + (FdLibm.Sin((ToNum(now_940) / 360D)) * 4D)) + (ToNum(GetC(P_939, "lean", ref _ic1024[1601])) * 2D)) - (ToNum((GetC(I_938, "ld", ref _ic1024[1602]) is var _t3417 && Truthy(_t3417) ? _t3417 : ((V)(0D)))) * 1.5)) * D2R_11);
cz_3412 = 13D;
tx_3413 = Add(GetC(T_3410, "x", ref _ic1024[1603]), ((V)(((FdLibm.Sin(sw_3411) * ToNum(GetC(T_3410, "r", ref _ic1024[1604]))) * 1.2))));
ty_3414 = Add(GetC(T_3410, "y", ref _ic1024[1605]), ((V)(((FdLibm.Cos(sw_3411) - 1D) * ToNum(GetC(T_3410, "r", ref _ic1024[1606]))))));
X_3415 = ((50D + ((ToNum(tx_3413) - 50D) * cyb_961)) + (cz_3412 * syb_962));
Call(set_1000, V.Undef, GetC(E_943, "tag", ref _ic1024[1607]), ((V)("d")), Call(toD_25, V.Undef, Call(ellS_22, V.Undef, ((V)(X_3415)), ty_3414, ((V)((ToNum(GetC(T_3410, "r", ref _ic1024[1608])) * (0.75 + (0.25 * System.Math.Abs(cyb_961)))))), GetC(T_3410, "r", ref _ic1024[1609]), ((V)(0D)), ((V)(8D))), glob_978));
Call(set_1000, V.Undef, GetC(E_943, "tag", ref _ic1024[1610]), ((V)("opacity")), ((V)(H397(H391(((((-(ToNum(tx_3413) - 50D)) * syb_962) + (cz_3412 * cyb_961)) / 4D))))));
}
}
}
SetC(I_938, "topW", Call(headT_984, V.Undef, ((V)(50D)), GetC(D_941, "top", ref _ic1024[1611])), ref _ic1024[1612]);
SetC(GetC(I_938, "W", ref _ic1024[1614]), "head", GetC(I_938, "topW", ref _ic1024[1613]), ref _ic1024[1615]);
gl_1021 = Max(0D, ToNum(GetC(P_939, "lift", ref _ic1024[1616])));
Call(set_1000, V.Undef, GetC(I_938, "shadow", ref _ic1024[1617]), ((V)("cx")), ((V)(H397(ToNum(Add(Add(((V)(50D)), GetC(P_939, "x", ref _ic1024[1618])), ((V)((ToNum(GetC(P_939, "lean", ref _ic1024[1619])) * 0.15)))))))));
Call(set_1000, V.Undef, GetC(I_938, "shadow", ref _ic1024[1620]), ((V)("cy")), ((V)(H397(ToNum(Add(G_944, ((V)(0.6))))))));
Call(set_1000, V.Undef, GetC(I_938, "shadow", ref _ic1024[1621]), ((V)("rx")), ((V)(H397(((25D * (1D + (sq_972 * 0.45))) * (1D - (gl_1021 / 70D)))))));
Call(set_1000, V.Undef, GetC(I_938, "shadow", ref _ic1024[1622]), ((V)("ry")), ((V)(H397((3.6 * (1D - (gl_1021 / 90D)))))));
Call(set_1000, V.Undef, GetC(I_938, "shadow", ref _ic1024[1623]), ((V)("opacity")), ((V)(H397((((0.2 * ToNum((Truthy((GetC(I_938, "lt", ref _ic1024[1627]) is var _t3419 && !Truthy(_t3419) ? _t3419 : GetC(GetC(I_938, "lt", ref _ic1024[1628]), "L", ref _ic1024[1629]))) ? (GetC(GetC(GetC(I_938, "lt", ref _ic1024[1624]), "L", ref _ic1024[1625]), "contact", ref _ic1024[1626]) is var _t3418 && Truthy(_t3418) ? _t3418 : ((V)(1D))) : ((V)(1D))))) * (1D - (gl_1021 / 50D))) * (1D - H393(ToNum((GetC(P_939, "dbb", ref _ic1024[1630]) is var _t3420 && Truthy(_t3420) ? _t3420 : ((V)(0D)))), 0D, 1D)))))));
if (Truthy(GetC(I_938, "lt", ref _ic1024[1631]))) {
Call(litTick_94, V.Undef, I_938, P_939, G_944, ((V)(sq_972)), ((V)(gl_1021)));
}
if (Truthy((GetC(I_938, "propArm", ref _ic1024[1632]) is var _t3421 && !Truthy(_t3421) ? _t3421 : (!GetK(keys_1006, GetC(I_938, "propArm", ref _ic1024[1633])).IsNullish ? V.True : V.False)))) {
SetC(keys_1006, "prop", Add(GetK(keys_1006, GetC(I_938, "propArm", ref _ic1024[1634])), (!GetC(I_938, "propK", ref _ic1024[1636]).IsNullish ? GetC(I_938, "propK", ref _ic1024[1635]) : ((V)(0.3)))), ref _ic1024[1637]);
}
order_1022 = InvokeC(Object_keys(keys_1006), "sort", ref _mc1255[247], Fn((V _arrowThis3430, int _argc3422, V a_3428, V b_3429, V _a3426, V _a3427, V[] _rest3423) => {
return ((V)((ToNum(GetK(keys_1006, a_3428)) - ToNum(GetK(keys_1006, b_3429)))));
}, 2, "", true));
os_1023 = InvokeC(order_1022, "join", ref _mc1255[248]);
if (!SEq(os_1023, GetC(I_938, "order", ref _ic1024[1638]))) {
SetC(I_938, "order", os_1023, ref _ic1024[1639]);
InvokeC(order_1022, "forEach", ref _mc1255[252], Fn((V _arrowThis3438, int _argc3431, V k_3437, V _a3434, V _a3435, V _a3436, V[] _rest3432) => {
MC[] _mc3444 = _mc;
IC[] _ic3441 = _ic;
V O_3439 = default;
V Q_3440 = default;
O_3439 = (((SEqS(k_3437, "tail") ? V.True : V.False) is var _t3442 && !Truthy(_t3442) ? _t3442 : GetC(I_938, "lt", ref _ic3441[1640])) is var _t3443 && !Truthy(_t3443) ? _t3443 : GetC(GetC(I_938, "lt", ref _ic3441[1641]), "tailOL", ref _ic3441[1642]));
if (Truthy(O_3439)) {
InvokeC(GetC(I_938, "root", ref _ic3441[1643]), "appendChild", ref _mc3444[249], O_3439);
}
InvokeC(GetC(I_938, "root", ref _ic3441[1645]), "appendChild", ref _mc3444[250], GetK(GetC(I_938, "pg", ref _ic3441[1644]), k_3437));
Q_3440 = (GetC(I_938, "lt", ref _ic3441[1646]) is var _t3445 && !Truthy(_t3445) ? _t3445 : GetK(GetC(GetC(I_938, "lt", ref _ic3441[1647]), "part", ref _ic3441[1648]), k_3437));
if (Truthy(Q_3440)) {
InvokeC(GetC(I_938, "root", ref _ic3441[1650]), "appendChild", ref _mc3444[251], GetC(Q_3440, "g", ref _ic3441[1649]));
}
return default;
}, 1, "", true));
if (Truthy(GetC(I_938, "lt", ref _ic1024[1651]))) {
InvokeC(GetC(I_938, "root", ref _ic1024[1654]), "appendChild", ref _mc1255[253], GetC(GetC(I_938, "lt", ref _ic1024[1652]), "gm", ref _ic1024[1653]));
}
}
return default;
}, 3, "render", false);
coatBuild_63 = Fn((V _self3446, int _argc3447, V D_3453, V _a3450, V _a3451, V _a3452, V[] _rest3448) => {
MC[] _mc3621 = _mc;
IC[] _ic3494 = _ic;
V H_3454 = default;
V HX_3455 = default;
V HY_3456 = default;
V HR_3457 = default;
V SR_3458 = default;
V SRY_3459 = default;
V BX_3460 = default;
V BY_3461 = default;
V BW_3462 = default;
V BH_3463 = default;
double BZ_3464 = 0;
V SH_3465 = default;
V CX_3466 = default;
V CY_3467 = default;
V RX_3468 = default;
V RY_3469 = default;
V RZ_3470 = default;
V tab_3471 = default;
V hA_3472 = default;
V bA_3473 = default;
V dir_3474 = default;
V nrm_3475 = default;
V S_3476 = default;
V NY_3477 = default;
V NS_3478 = default;
V own_3479 = default;
V ang_3480 = default;
V cov_3481 = default;
V NA_3482 = default;
V NR_3483 = default;
double PM_3484 = 0;
V edge_3485 = default;
double zig_3486 = 0;
V mesh_3487 = default;
V hs_3488 = default;
V sp_3489 = default;
V n_3490 = default;
V L0_3491 = default;
V W0_3492 = default;
V nH_3493 = default;
if (_self3446.IsNullish) _self3446 = GlobalV;
H_3454 = GetC(GetC(GetC(D_3453, "mane", ref _ic3494[1655]), "hog", ref _ic3494[1656]), "coat", ref _ic3494[1657]);
{ V _t3495 = GetC(D_3453, "head", ref _ic3494[1658]);
{ V _t3496 = ListOf(_t3495);
{ V _t3497 = GetIdx(_t3496, 0D);
HX_3455 = _t3497; }
{ V _t3498 = GetIdx(_t3496, 1D);
HY_3456 = _t3498; }
{ V _t3499 = GetIdx(_t3496, 2D);
HR_3457 = _t3499; }
} }
SR_3458 = Add(HR_3457, ((V)(0.5)));
SRY_3459 = Add((GetI(GetC(D_3453, "head", ref _ic3494[1659]), 3) is var _t3500 && Truthy(_t3500) ? _t3500 : HR_3457), ((V)(0.5)));
{ V _t3501 = GetC(D_3453, "body", ref _ic3494[1660]);
{ V _t3502 = ListOf(_t3501);
{ V _t3503 = GetIdx(_t3502, 0D);
BX_3460 = _t3503; }
{ V _t3504 = GetIdx(_t3502, 1D);
BY_3461 = _t3504; }
{ V _t3505 = GetIdx(_t3502, 2D);
BW_3462 = _t3505; }
{ V _t3506 = GetIdx(_t3502, 3D);
BH_3463 = _t3506; }
} }
BZ_3464 = (ToNum(BW_3462) * 0.75);
SH_3465 = (GetC(H_3454, "shell", ref _ic3494[1661]) is var _t3507 && Truthy(_t3507) ? _t3507 : Lit(ref _sh[24], _ln[24], Arr(((V)(50D)), ((V)(62D))), Arr(((V)(27D)), ((V)(29D)), ((V)(26D)))));
{ V _t3508 = GetC(SH_3465, "c", ref _ic3494[1662]);
{ V _t3509 = ListOf(_t3508);
{ V _t3510 = GetIdx(_t3509, 0D);
CX_3466 = _t3510; }
{ V _t3511 = GetIdx(_t3509, 1D);
CY_3467 = _t3511; }
} }
{ V _t3512 = GetC(SH_3465, "r", ref _ic3494[1663]);
{ V _t3513 = ListOf(_t3512);
{ V _t3514 = GetIdx(_t3513, 0D);
RX_3468 = _t3514; }
{ V _t3515 = GetIdx(_t3513, 1D);
RY_3469 = _t3515; }
{ V _t3516 = GetIdx(_t3513, 2D);
RZ_3470 = _t3516; }
} }
tab_3471 = Fn((V _arrowThis3525, int _argc3517, V T_3523, V a_3524, V _a3521, V _a3522, V[] _rest3518) => {
if (Le(a_3524, GetI(GetI(T_3523, 0), 0))) {
return GetI(GetI(T_3523, 0), 1);
}
{
double i_3526 = 0;
i_3526 = 1D;
while (true) {
if (!(Lt(((V)(i_3526)), GetLen(T_3523)))) break;
if (Le(a_3524, GetI(GetIdx(T_3523, i_3526), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(T_3523, (i_3526 - 1D)), 1), GetI(GetIdx(T_3523, i_3526), 1), ((V)(((ToNum(a_3524) - ToNum(GetI(GetIdx(T_3523, (i_3526 - 1D)), 0))) / (ToNum(GetI(GetIdx(T_3523, i_3526), 0)) - ToNum(GetI(GetIdx(T_3523, (i_3526 - 1D)), 0)))))));
}
i_3526++;
}
}
return GetI(GetIdx(T_3523, (ToNum(GetLen(T_3523)) - 1D)), 1);
return default;
}, 2, "", true);
hA_3472 = (GetC(H_3454, "headEdge", ref _ic3494[1664]) is var _t3528 && Truthy(_t3528) ? _t3528 : Arr(Arr(((V)(0D)), ((V)(27D))), Arr(((V)(14D)), ((V)(34D))), Arr(((V)(40D)), ((V)(52D))), Arr(((V)(90D)), ((V)(84D))), Arr(((V)(130D)), ((V)(104D))), Arr(((V)(180D)), ((V)(98D)))));
bA_3473 = (GetC(H_3454, "bodyEdge", ref _ic3494[1665]) is var _t3529 && Truthy(_t3529) ? _t3529 : Arr(Arr(((V)(0D)), ((V)(55D))), Arr(((V)(90D)), ((V)(82D))), Arr(((V)(150D)), ((V)(112D))), Arr(((V)(180D)), ((V)(135D)))));
dir_3474 = FnTup((V _arrowThis3538, int _argc3530, V pa_3536, V ph_3537, V _a3534, V _a3535, V[] _rest3531) => {
return new Tup(((V)((FdLibm.Sin(ToNum(pa_3536)) * FdLibm.Sin(ToNum(ph_3537))))), ((V)(((-FdLibm.Sin(ToNum(pa_3536))) * FdLibm.Cos(ToNum(ph_3537))))), ((V)(FdLibm.Cos(ToNum(pa_3536)))));
}, 2, "", true);
nrm_3475 = FnTup((V _arrowThis3546, int _argc3539, V v_3545, V _a3542, V _a3543, V _a3544, V[] _rest3540) => {
V l_3547 = default;
l_3547 = (((V)(Hypot(ToNum(GetI(v_3545, 0)), ToNum(GetI(v_3545, 1)), ToNum(GetI(v_3545, 2))))) is var _t3548 && Truthy(_t3548) ? _t3548 : ((V)(1D)));
return new Tup(((V)((ToNum(GetI(v_3545, 0)) / ToNum(l_3547)))), ((V)((ToNum(GetI(v_3545, 1)) / ToNum(l_3547)))), ((V)((ToNum(GetI(v_3545, 2)) / ToNum(l_3547)))));
return default;
}, 1, "", true);
S_3476 = FnTup((V _arrowThis3557, int _argc3549, V u_3555, V k_3556, V _a3553, V _a3554, V[] _rest3550) => {
return new Tup(Add(CX_3466, ((V)(((ToNum(RX_3468) * ToNum(GetI(u_3555, 0))) * ToNum(k_3556))))), Add(CY_3467, ((V)(((ToNum(RY_3469) * ToNum(GetI(u_3555, 1))) * ToNum(k_3556))))), ((V)(((ToNum(RZ_3470) * ToNum(GetI(u_3555, 2))) * ToNum(k_3556)))));
}, 2, "", true);
NY_3477 = (GetC(H_3454, "neckY", ref _ic3494[1666]) is var _t3558 && Truthy(_t3558) ? _t3558 : ((V)(66D)));
NS_3478 = (GetC(H_3454, "neckSpan", ref _ic3494[1667]) is var _t3559 && Truthy(_t3559) ? _t3559 : ((V)(12D)));
own_3479 = Fn((V _arrowThis3567, int _argc3560, V p_3566, V _a3563, V _a3564, V _a3565, V[] _rest3561) => {
return ((V)(H391(((ToNum(Add(NY_3477, NS_3478)) - ToNum(GetI(p_3566, 1))) / ToNum(NS_3478)))));
}, 1, "", true);
ang_3480 = FnTup((V _arrowThis3577, int _argc3568, V x_3574, V y_3575, V z_3576, V _a3573, V[] _rest3569) => {
V l_3578 = default;
l_3578 = (((V)(Hypot(ToNum(x_3574), ToNum(y_3575), ToNum(z_3576)))) is var _t3579 && Truthy(_t3579) ? _t3579 : ((V)(1D)));
return new Tup(((V)((FdLibm.Acos(H393((ToNum(z_3576) / ToNum(l_3578)), (-1D), 1D)) / D2R_11))), ((V)((System.Math.Abs(FdLibm.Atan2(ToNum(x_3574), (-ToNum(y_3575)))) / D2R_11))));
return default;
}, 3, "", true);
cov_3481 = Fn((V _arrowThis3587, int _argc3580, V p_3586, V _a3583, V _a3584, V _a3585, V[] _rest3581) => {
V hpa_3588 = default;
V hph_3589 = default;
V bpa_3590 = default;
V bph_3591 = default;
V w_3592 = default;
{ Tup _t3593 = CallT(ang_3480, V.Undef, ((V)(((ToNum(GetI(p_3586, 0)) - ToNum(HX_3455)) / ToNum(SR_3458)))), ((V)(((ToNum(GetI(p_3586, 1)) - ToNum(HY_3456)) / ToNum(SRY_3459)))), ((V)((ToNum(GetI(p_3586, 2)) / ToNum(SR_3458))))).Listed();
hpa_3588 = _t3593.Get(0);
hph_3589 = _t3593.Get(1);
}
{ Tup _t3594 = CallT(ang_3480, V.Undef, ((V)(((ToNum(GetI(p_3586, 0)) - ToNum(BX_3460)) / ToNum(BW_3462)))), ((V)(((ToNum(GetI(p_3586, 1)) - ToNum(BY_3461)) / ToNum(BH_3463)))), ((V)((ToNum(GetI(p_3586, 2)) / BZ_3464)))).Listed();
bpa_3590 = _t3594.Get(0);
bph_3591 = _t3594.Get(1);
}
w_3592 = Call(own_3479, V.Undef, p_3586);
return ((V)(((ToNum(w_3592) * (ToNum(hpa_3588) - ToNum(Call(tab_3471, V.Undef, hA_3472, hph_3589)))) + ((1D - ToNum(w_3592)) * (ToNum(bpa_3590) - ToNum(Call(tab_3471, V.Undef, bA_3473, bph_3591)))))));
return default;
}, 1, "", true);
NA_3482 = (GetC(H_3454, "meshA", ref _ic3494[1668]) is var _t3595 && Truthy(_t3595) ? _t3595 : ((V)(44D)));
NR_3483 = (GetC(H_3454, "meshR", ref _ic3494[1669]) is var _t3596 && Truthy(_t3596) ? _t3596 : ((V)(8D)));
PM_3484 = (System.Math.PI * 0.985);
edge_3485 = Array_from(Lit(ref _sh[25], _ln[25], NA_3482), Fn((V _arrowThis3605, int _argc3597, V __3603, V i_3604, V _a3601, V _a3602, V[] _rest3598) => {
double ph_3606 = 0;
double lo_3607 = 0;
double hi_3608 = 0;
ph_3606 = ((ToNum(i_3604) / ToNum(NA_3482)) * TAU_12);
lo_3607 = 0D;
hi_3608 = PM_3484;
if (LeN(Call(cov_3481, V.Undef, Call(S_3476, V.Undef, Call(dir_3474, V.Undef, ((V)(hi_3608)), ((V)(ph_3606))), ((V)(1D)))), 0D)) {
return ((V)(hi_3608));
}
if (GtN(Call(cov_3481, V.Undef, Call(S_3476, V.Undef, Call(dir_3474, V.Undef, ((V)(lo_3607)), ((V)(ph_3606))), ((V)(1D)))), 0D)) {
return ((V)(lo_3607));
}
{
double k_3609 = 0;
k_3609 = 0D;
while (true) {
if (!((k_3609 < 24D))) break;
double m_3611 = 0;
m_3611 = ((lo_3607 + hi_3608) / 2D);
if (GtN(Call(cov_3481, V.Undef, Call(S_3476, V.Undef, Call(dir_3474, V.Undef, ((V)(m_3611)), ((V)(ph_3606))), ((V)(1D)))), 0D)) {
hi_3608 = m_3611;
} else {
lo_3607 = m_3611;
}
k_3609++;
}
}
return ((V)(hi_3608));
return default;
}, 2, "", true));
zig_3486 = (ToNum((!GetC(H_3454, "zig", ref _ic3494[1671]).IsNullish ? GetC(H_3454, "zig", ref _ic3494[1670]) : ((V)(7D)))) * D2R_11);
mesh_3487 = Arr();
{
double r_3612 = 0;
r_3612 = 0D;
while (true) {
if (!(Le(((V)(r_3612)), NR_3483))) break;
V row_3614 = default;
row_3614 = Arr();
{
double i_3615 = 0;
i_3615 = 0D;
while (true) {
if (!(Lt(((V)(i_3615)), NA_3482))) break;
double ph_3617 = 0;
V a0_3618 = default;
V a_3619 = default;
V p_3620 = default;
ph_3617 = ((i_3615 / ToNum(NA_3482)) * TAU_12);
a0_3618 = GetIdx(edge_3485, i_3615);
a_3619 = ((r_3612 == 0D) ? ((V)(Max(0D, (ToNum(a0_3618) - (NumTruthy((i_3615 % 2D)) ? 0D : zig_3486))))) : Add(a0_3618, ((V)((((PM_3484 - ToNum(a0_3618)) * r_3612) / ToNum(NR_3483))))));
p_3620 = Call(S_3476, V.Undef, Call(dir_3474, V.Undef, a_3619, ((V)(ph_3617))), ((V)(0.985)));
PushC(row_3614, ref _mc3621[254], Lit(ref _sh[26], _ln[26], p_3620, Call(own_3479, V.Undef, p_3620)));
i_3615++;
}
}
PushC(mesh_3487, ref _mc3621[255], row_3614);
r_3612++;
}
}
hs_3488 = Fn((V _arrowThis3629, int _argc3622, V i_3628, V _a3625, V _a3626, V _a3627, V[] _rest3623) => {
return ((V)(((((FdLibm.Sin(((ToNum(i_3628) * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D)));
}, 1, "", true);
sp_3489 = Arr();
n_3490 = (GetC(H_3454, "n", ref _ic3494[1672]) is var _t3630 && Truthy(_t3630) ? _t3630 : ((V)(300D)));
L0_3491 = (GetC(H_3454, "len", ref _ic3494[1673]) is var _t3631 && Truthy(_t3631) ? _t3631 : ((V)(9D)));
W0_3492 = (GetC(H_3454, "w", ref _ic3494[1674]) is var _t3632 && Truthy(_t3632) ? _t3632 : ((V)(3.4)));
{
double i_3633 = 0;
i_3633 = 0D;
while (true) {
if (!(Lt(((V)(i_3633)), n_3490))) break;
double y_3635 = 0;
double rr_3636 = 0;
double t_3637 = 0;
V u_3638 = default;
V root_3639 = default;
double pa_3640 = 0;
double ph_3641 = 0;
V nr_3642 = default;
V e_3643 = default;
y_3635 = (1D - ((2D * (i_3633 + 0.5)) / ToNum(n_3490)));
rr_3636 = System.Math.Sqrt((1D - (y_3635 * y_3635)));
t_3637 = (i_3633 * 2.399963);
u_3638 = Arr(((V)((rr_3636 * FdLibm.Cos(t_3637)))), ((V)(y_3635)), ((V)((rr_3636 * FdLibm.Sin(t_3637)))));
root_3639 = Call(S_3476, V.Undef, u_3638, ((V)(1D)));
if (LtN(Call(cov_3481, V.Undef, root_3639), 3D)) {
goto _cont3634;
}
pa_3640 = FdLibm.Acos(H393(ToNum(GetI(u_3638, 2)), (-1D), 1D));
ph_3641 = FdLibm.Atan2(ToNum(GetI(u_3638, 0)), (-ToNum(GetI(u_3638, 1))));
nr_3642 = Call(nrm_3475, V.Undef, Arr(((V)((ToNum(GetI(u_3638, 0)) / ToNum(RX_3468)))), ((V)((ToNum(GetI(u_3638, 1)) / ToNum(RY_3469)))), ((V)((ToNum(GetI(u_3638, 2)) / ToNum(RZ_3470))))));
e_3643 = Call(nrm_3475, V.Undef, Arr(((V)(((ToNum(RX_3468) * FdLibm.Cos(pa_3640)) * FdLibm.Sin(ph_3641)))), ((V)((((-ToNum(RY_3469)) * FdLibm.Cos(pa_3640)) * FdLibm.Cos(ph_3641)))), ((V)(((-ToNum(RZ_3470)) * FdLibm.Sin(pa_3640))))));
if (Truthy(GetC(H_3454, "comb", ref _ic3494[1675]))) {
V v_3644 = default;
double vn_3645 = 0;
v_3644 = Arr(((V)(0D)), Add(GetI(GetC(H_3454, "comb", ref _ic3494[1676]), 0), ((V)((ToNum(GetI(GetC(H_3454, "comb", ref _ic3494[1677]), 1)) * Max(0D, (-ToNum(GetI(nr_3642, 2)))))))), ((V)((-1D))));
vn_3645 = ((ToNum(GetI(v_3644, 1)) * ToNum(GetI(nr_3642, 1))) + (ToNum(GetI(v_3644, 2)) * ToNum(GetI(nr_3642, 2))));
e_3643 = InvokeC(v_3644, "map", ref _mc3621[256], Fn((V _arrowThis3654, int _argc3646, V x_3652, V j_3653, V _a3650, V _a3651, V[] _rest3647) => {
return ((V)((ToNum(x_3652) - (vn_3645 * ToNum(GetK(nr_3642, j_3653))))));
}, 2, "", true));
OpSetK(e_3643, ((V)(0D)), 2, ((V)((1D - (H391((ToNum(GetI(nr_3642, 1)) / 0.5)) * H391(((-ToNum(GetI(nr_3642, 2))) / 0.4)))))));
e_3643 = Call(nrm_3475, V.Undef, e_3643);
}
PushC(sp_3489, ref _mc3621[257], Lit(ref _sh[27], _ln[27], root_3639, nr_3642, e_3643, ((V)((ToNum(L0_3491) * (0.8 + (0.4 * H3655(i_3633)))))), W0_3492, Call(own_3479, V.Undef, root_3639), ((V)((ToNum((!GetC(H_3454, "rim", ref _ic3494[1679]).IsNullish ? GetC(H_3454, "rim", ref _ic3494[1678]) : ((V)(0.45)))) * Pow((1D - System.Math.Abs(ToNum(GetI(nr_3642, 2)))), 2D)))), GetLen(sp_3489)));
_cont3634: ;
i_3633++;
}
}
nH_3493 = GetLen(InvokeC(sp_3489, "filter", ref _mc3621[258], Fn((V _arrowThis3663, int _argc3656, V q_3662, V _a3659, V _a3660, V _a3661, V[] _rest3657) => {
IC[] _ic3664 = _ic;
return (GtN(GetC(q_3662, "o", ref _ic3664[1680]), 0.5) ? V.True : V.False);
}, 1, "", true)));
return Lit(ref _sh[28], _ln[28], mesh_3487, sp_3489, nH_3493, ((V)((ToNum(GetLen(sp_3489)) - ToNum(nH_3493)))), (!GetC(H_3454, "tipF", ref _ic3494[1682]).IsNullish ? GetC(H_3454, "tipF", ref _ic3494[1681]) : ((V)(0.62))), (GetC(H_3454, "lay", ref _ic3494[1683]) is var _t3665 && Truthy(_t3665) ? _t3665 : Arr(((V)(0.28)), ((V)(1D)), ((V)(0.22)))), (GetC(H_3454, "layUp", ref _ic3494[1684]) is var _t3666 && Truthy(_t3666) ? _t3666 : Arr(((V)(1.25)), ((V)(0.45)), ((V)(0D)))));
return default;
}, 1, "coatBuild", false);
hogBuild_64 = Fn((V _self3667, int _argc3668, V D_3674, V _a3671, V _a3672, V _a3673, V[] _rest3669) => {
MC[] _mc3705 = _mc;
IC[] _ic3703 = _ic;
V M_3675 = default;
V H_3676 = default;
V C_3677 = default;
V zc_3678 = default;
V RZ_3679 = default;
V P_3680 = default;
V ring_3681 = default;
V c0_3682 = default;
V c1_3683 = default;
V ang_3684 = default;
V rad_3685 = default;
V V_3686 = default;
V T_3687 = default;
V prof_3688 = default;
V rim_3689 = default;
V rv0_3690 = default;
V rt_3691 = default;
double aE_3692 = 0;
double yc_3693 = 0;
V rv_3694 = default;
V zr_3695 = default;
V sh_3696 = default;
V nrm_3697 = default;
V A_3698 = default;
V B_3699 = default;
V G_3700 = default;
V QN_3701 = default;
V sp_3702 = default;
if (_self3667.IsNullish) _self3667 = GlobalV;
M_3675 = GetC(D_3674, "mane", ref _ic3703[1685]);
H_3676 = GetC(M_3675, "hog", ref _ic3703[1686]);
C_3677 = GetC(M_3675, "c", ref _ic3703[1687]);
zc_3678 = (!GetC(H_3676, "z", ref _ic3703[1689]).IsNullish ? GetC(H_3676, "z", ref _ic3703[1688]) : ((V)((-5D))));
RZ_3679 = (GetC(H_3676, "rz", ref _ic3703[1690]) is var _t3704 && Truthy(_t3704) ? _t3704 : ((V)(30D)));
P_3680 = Call(flat_27, V.Undef, Call(parsePath_21, V.Undef, GetC(M_3675, "d", ref _ic3703[1691])), ((V)(1D)));
ring_3681 = InvokeC(P_3680, "slice", ref _mc3705[259], ((V)(1D)), ((V)((ToNum(GetLen(P_3680)) - 2D))));
c0_3682 = GetI(P_3680, 0);
c1_3683 = GetIdx(P_3680, (ToNum(GetLen(P_3680)) - 2D));
ang_3684 = Fn((V _arrowThis3713, int _argc3706, V p_3712, V _a3709, V _a3710, V _a3711, V[] _rest3707) => {
return ((V)(FdLibm.Atan2((ToNum(GetI(p_3712, 0)) - ToNum(GetI(C_3677, 0))), (ToNum(GetI(C_3677, 1)) - ToNum(GetI(p_3712, 1))))));
}, 1, "", true);
rad_3685 = Fn((V _arrowThis3721, int _argc3714, V p_3720, V _a3717, V _a3718, V _a3719, V[] _rest3715) => {
return ((V)(Hypot((ToNum(GetI(p_3720, 0)) - ToNum(GetI(C_3677, 0))), (ToNum(GetI(p_3720, 1)) - ToNum(GetI(C_3677, 1))))));
}, 1, "", true);
V_3686 = InvokeC(ring_3681, "filter", ref _mc3705[260], Fn((V _arrowThis3730, int _argc3722, V p_3728, V i_3729, V _a3726, V _a3727, V[] _rest3723) => {
return (((ToNum(i_3729) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true));
T_3687 = InvokeC(ring_3681, "filter", ref _mc3705[261], Fn((V _arrowThis3739, int _argc3731, V p_3737, V i_3738, V _a3735, V _a3736, V[] _rest3732) => {
return (((ToNum(i_3738) % 2D) == 1D) ? V.True : V.False);
}, 2, "", true));
prof_3688 = Fn((V _arrowThis3747, int _argc3740, V L_3746, V _a3743, V _a3744, V _a3745, V[] _rest3741) => {
MC[] _mc3766 = _mc;
V A_3748 = default;
A_3748 = InvokeC(InvokeC(L_3746, "map", ref _mc3766[262], FnTup((V _arrowThis3765, int _argc3758, V p_3764, V _a3761, V _a3762, V _a3763, V[] _rest3759) => {
return new Tup(Call(ang_3684, V.Undef, p_3764), Call(rad_3685, V.Undef, p_3764));
}, 1, "", true)), "sort", ref _mc3766[263], Fn((V _arrowThis3757, int _argc3749, V a_3755, V b_3756, V _a3753, V _a3754, V[] _rest3750) => {
return ((V)((ToNum(GetI(a_3755, 0)) - ToNum(GetI(b_3756, 0)))));
}, 2, "", true));
return Fn((V _arrowThis3774, int _argc3767, V a_3773, V _a3770, V _a3771, V _a3772, V[] _rest3768) => {
if (Le(a_3773, GetI(GetI(A_3748, 0), 0))) {
return GetI(GetI(A_3748, 0), 1);
}
{
double i_3775 = 0;
i_3775 = 1D;
while (true) {
if (!(Lt(((V)(i_3775)), GetLen(A_3748)))) break;
if (Le(a_3773, GetI(GetIdx(A_3748, i_3775), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(A_3748, (i_3775 - 1D)), 1), GetI(GetIdx(A_3748, i_3775), 1), ((V)(((ToNum(a_3773) - ToNum(GetI(GetIdx(A_3748, (i_3775 - 1D)), 0))) / (ToNum(GetI(GetIdx(A_3748, i_3775), 0)) - ToNum(GetI(GetIdx(A_3748, (i_3775 - 1D)), 0)))))));
}
i_3775++;
}
}
return GetI(GetIdx(A_3748, (ToNum(GetLen(A_3748)) - 1D)), 1);
return default;
}, 1, "", true);
return default;
}, 1, "", true);
rim_3689 = new ArrBuilder().Add(c0_3682).Spread(V_3686).Add(c1_3683).V;
rv0_3690 = Call(prof_3688, V.Undef, rim_3689);
rt_3691 = Call(prof_3688, V.Undef, T_3687);
aE_3692 = System.Math.Abs(ToNum(Call(ang_3684, V.Undef, c0_3682)));
yc_3693 = (ToNum(Add(GetI(c0_3682, 1), GetI(c1_3683, 1))) / 2D);
rv_3694 = Fn((V _arrowThis3784, int _argc3777, V a_3783, V _a3780, V _a3781, V _a3782, V[] _rest3778) => {
return ((System.Math.Abs(ToNum(a_3783)) <= aE_3692) ? Call(rv0_3690, V.Undef, a_3783) : ((V)(((yc_3693 - ToNum(GetI(C_3677, 1))) / Max(0.3, (-FdLibm.Cos(ToNum(a_3783))))))));
}, 1, "", true);
zr_3695 = Fn((V _arrowThis3792, int _argc3785, V a_3791, V _a3788, V _a3789, V _a3790, V[] _rest3786) => {
IC[] _ic3793 = _ic;
return ((V)((ToNum(Add(zc_3678, ((V)((ToNum((!GetC(H_3676, "zt", ref _ic3793[1693]).IsNullish ? GetC(H_3676, "zt", ref _ic3793[1692]) : ((V)(9D)))) * Max(0D, FdLibm.Cos(ToNum(a_3791)))))))) - (ToNum((!GetC(H_3676, "zb", ref _ic3793[1695]).IsNullish ? GetC(H_3676, "zb", ref _ic3793[1694]) : ((V)(6D)))) * Max(0D, (-FdLibm.Cos(ToNum(a_3791))))))));
}, 1, "", true);
sh_3696 = FnTup((V _arrowThis3804, int _argc3794, V a_3800, V b_3801, V r_3802, V rz_3803, V[] _rest3795) => {
return new Tup(Add(GetI(C_3677, 0), ((V)(((ToNum(r_3802) * FdLibm.Cos(ToNum(b_3801))) * FdLibm.Sin(ToNum(a_3800)))))), ((V)((ToNum(GetI(C_3677, 1)) - ((ToNum(r_3802) * FdLibm.Cos(ToNum(b_3801))) * FdLibm.Cos(ToNum(a_3800)))))), ((V)(((ToNum(zc_3678) - (ToNum(rz_3803) * FdLibm.Sin(ToNum(b_3801)))) + ((ToNum(Call(zr_3695, V.Undef, a_3800)) - ToNum(zc_3678)) * FdLibm.Cos(ToNum(b_3801)))))));
}, 4, "", true);
nrm_3697 = FnTup((V _arrowThis3813, int _argc3805, V a_3811, V b_3812, V _a3809, V _a3810, V[] _rest3806) => {
return new Tup(((V)((FdLibm.Cos(ToNum(b_3812)) * FdLibm.Sin(ToNum(a_3811))))), ((V)(((-FdLibm.Cos(ToNum(b_3812))) * FdLibm.Cos(ToNum(a_3811))))), ((V)((-FdLibm.Sin(ToNum(b_3812))))));
}, 2, "", true);
A_3698 = InvokeC(InvokeC(rim_3689, "map", ref _mc3705[265], ang_3684), "concat", ref _mc3705[266], InvokeC(Arr(((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _mc3705[264], Fn((V _arrowThis3821, int _argc3814, V k_3820, V _a3817, V _a3818, V _a3819, V[] _rest3815) => {
return ((V)((aE_3692 + ((ToNum(k_3820) * (TAU_12 - (2D * aE_3692))) / 4D))));
}, 1, "", true)));
B_3699 = InvokeC(Arr(((V)(0D)), ((V)(18D)), ((V)(36D)), ((V)(54D)), ((V)(72D)), ((V)(90D))), "map", ref _mc3705[267], Fn((V _arrowThis3829, int _argc3822, V d_3828, V _a3825, V _a3826, V _a3827, V[] _rest3823) => {
return ((V)((ToNum(d_3828) * D2R_11)));
}, 1, "", true));
G_3700 = InvokeC(B_3699, "map", ref _mc3705[269], Fn((V _arrowThis3837, int _argc3830, V b_3836, V _a3833, V _a3834, V _a3835, V[] _rest3831) => {
MC[] _mc3846 = _mc;
return InvokeC(A_3698, "map", ref _mc3846[268], FnTup((V _arrowThis3845, int _argc3838, V a_3844, V _a3841, V _a3842, V _a3843, V[] _rest3839) => {
return CallT(sh_3696, V.Undef, a_3844, b_3836, Call(rv_3694, V.Undef, a_3844), RZ_3679);
}, 1, "", true));
}, 1, "", true));
QN_3701 = InvokeC(InvokeC(B_3699, "slice", ref _mc3705[271], ((V)(0D)), ((V)((-1D)))), "map", ref _mc3705[272], Fn((V _arrowThis3855, int _argc3847, V b_3853, V j_3854, V _a3851, V _a3852, V[] _rest3848) => {
MC[] _mc3866 = _mc;
return InvokeC(A_3698, "map", ref _mc3866[270], FnTup((V _arrowThis3864, int _argc3856, V a_3862, V i_3863, V _a3860, V _a3861, V[] _rest3857) => {
V a2_3865 = default;
a2_3865 = GetIdx(A_3698, (ToNum(Add(i_3863, ((V)(1D)))) % ToNum(GetLen(A_3698))));
if (Lt(a2_3865, a_3862)) {
a2_3865 = Add(a2_3865, ((V)(TAU_12)));
}
return CallT(nrm_3697, V.Undef, ((V)((ToNum(Add(a_3862, a2_3865)) / 2D))), ((V)((ToNum(Add(b_3853, GetK(B_3699, Add(j_3854, ((V)(1D)))))) / 2D))));
return default;
}, 2, "", true));
}, 2, "", true));
sp_3702 = Arr();
{
double k_3867 = 0;
k_3867 = 0D;
while (true) {
if (!(Lt(((V)(k_3867)), GetLen(T_3687)))) break;
V b1_3869 = default;
V b2_3870 = default;
V t_3871 = default;
double len_3872 = 0;
b1_3869 = GetIdx(V_3686, k_3867);
b2_3870 = GetIdx(V_3686, (k_3867 + 1D));
t_3871 = GetIdx(T_3687, k_3867);
len_3872 = (ToNum(Call(rad_3685, V.Undef, t_3871)) - (ToNum(Add(Call(rad_3685, V.Undef, b1_3869), Call(rad_3685, V.Undef, b2_3870))) / 2D));
PushC(sp_3702, ref _mc3705[273], Lit(ref _sh[29], _ln[29], Arr(GetI(b1_3869, 0), GetI(b1_3869, 1), Call(zr_3695, V.Undef, Call(ang_3684, V.Undef, b1_3869))), Arr(GetI(b2_3870, 0), GetI(b2_3870, 1), Call(zr_3695, V.Undef, Call(ang_3684, V.Undef, b2_3870))), Arr(GetI(t_3871, 0), GetI(t_3871, 1), ((V)((ToNum(Call(zr_3695, V.Undef, Call(ang_3684, V.Undef, t_3871))) - (len_3872 * ToNum(Add((!GetC(H_3676, "tilt", ref _ic3703[1697]).IsNullish ? GetC(H_3676, "tilt", ref _ic3703[1696]) : ((V)(1D))), ((V)((0.8 * Max(0D, FdLibm.Cos(ToNum(Call(ang_3684, V.Undef, t_3871)))))))))))))), Call(nrm_3697, V.Undef, Call(ang_3684, V.Undef, t_3871), ((V)(0D))), ((V)(len_3872)), GetLen(sp_3702)));
k_3867++;
}
}
InvokeC((GetC(H_3676, "rows", ref _ic3703[1699]) is var _t3899 && Truthy(_t3899) ? _t3899 : Arr()), "forEach", ref _mc3705[275], Fn((V _arrowThis3886, int _argc3873, V _a3875, V _a3876, V _a3877, V _a3878, V[] _rest3874) => {
MC[] _mc3898 = _mc;
IC[] _ic3896 = _ic;
double b_3887 = 0;
V full_3888 = default;
double stp_3889 = 0;
double a0_3890 = 0;
V bd_3881 = default;
V m_3883 = default;
V am_3885 = default;
{ V _t3879 = ListOf(_a3875);
{ V _t3880 = GetIdx(_t3879, 0D);
bd_3881 = _t3880; }
{ V _t3882 = GetIdx(_t3879, 1D);
m_3883 = _t3882; }
{ V _t3884 = GetIdx(_t3879, 2D);
am_3885 = _t3884; }
}
b_3887 = (ToNum(bd_3881) * D2R_11);
full_3888 = (GeN(am_3885, 180D) ? V.True : V.False);
stp_3889 = (((Truthy(full_3888) ? 360D : (2D * ToNum(am_3885))) / ToNum(m_3883)) * D2R_11);
a0_3890 = (Truthy(full_3888) ? (-System.Math.PI) : ((-ToNum(am_3885)) * D2R_11));
{
double j_3891 = 0;
j_3891 = 0D;
while (true) {
if (!(Lt(((V)(j_3891)), m_3883))) break;
double a_3893 = 0;
double da_3894 = 0;
double len_3895 = 0;
a_3893 = (a0_3890 + ((j_3891 + 0.5) * stp_3889));
da_3894 = (stp_3889 / 2D);
len_3895 = Max(2D, ((ToNum(Call(rt_3691, V.Undef, ((V)(a_3893)))) - ToNum(Call(rv_3694, V.Undef, ((V)(a_3893))))) * ToNum((GetC(H_3676, "lk", ref _ic3896[1698]) is var _t3897 && Truthy(_t3897) ? _t3897 : ((V)(0.9))))));
PushC(sp_3702, ref _mc3898[274], Lit(ref _sh[30], _ln[30], Call(sh_3696, V.Undef, ((V)((a_3893 - da_3894))), ((V)(b_3887)), Call(rv_3694, V.Undef, ((V)((a_3893 - da_3894)))), RZ_3679), Call(sh_3696, V.Undef, ((V)((a_3893 + da_3894))), ((V)(b_3887)), Call(rv_3694, V.Undef, ((V)((a_3893 + da_3894)))), RZ_3679), Call(sh_3696, V.Undef, ((V)(a_3893)), ((V)(b_3887)), Add(Call(rv_3694, V.Undef, ((V)(a_3893))), ((V)(len_3895))), Add(RZ_3679, ((V)(len_3895)))), Call(nrm_3697, V.Undef, ((V)(a_3893)), ((V)(b_3887))), ((V)(len_3895)), GetLen(sp_3702)));
j_3891++;
}
}
return default;
}, 1, "", true));
return Lit(ref _sh[32], _ln[32], A_3698, B_3699, G_3700, QN_3701, InvokeC(sp_3702, "map", ref _mc3705[276], Fn((V _arrowThis3907, int _argc3900, V s_3906, V _a3903, V _a3904, V _a3905, V[] _rest3901) => {
IC[] _ic3908 = _ic;
return Object_assign(s_3906, Lit(ref _sh[31], _ln[31], ((V)((Hypot((ToNum(GetI(GetC(s_3906, "b2", ref _ic3908[1700]), 0)) - ToNum(GetI(GetC(s_3906, "b1", ref _ic3908[1701]), 0))), (ToNum(GetI(GetC(s_3906, "b2", ref _ic3908[1702]), 1)) - ToNum(GetI(GetC(s_3906, "b1", ref _ic3908[1703]), 1))), (ToNum(GetI(GetC(s_3906, "b2", ref _ic3908[1704]), 2)) - ToNum(GetI(GetC(s_3906, "b1", ref _ic3908[1705]), 2)))) / 2D)))));
}, 1, "", true)));
return default;
}, 1, "hogBuild", false);
loop_69 = Fn((V _self3909, int _argc3910, V now_3916, V _a3913, V _a3914, V _a3915, V[] _rest3911) => {
MC[] _mc3934 = _mc;
IC[] _ic3922 = _ic;
V SP_3917 = default;
V N_3918 = default;
double F_3919 = 0;
double j_3920 = 0;
V c0_3921 = default;
if (_self3909.IsNullish) _self3909 = GlobalV;
SP_3917 = GetC(GV("window", ref _ic3922[1706]), "SquishPerf", ref _ic3922[1707]);
if (Truthy((SP_3917 is var _t3923 && !Truthy(_t3923) ? _t3923 : GetC(SP_3917, "freeze", ref _ic3922[1708])))) {
V back_3924 = default;
if (Truthy(raf_66)) {
Call(GV("cancelAnimationFrame", ref _ic3922[1709]), V.Undef, raf_66);
}
raf_66 = ((V)(0D));
last_67 = now_3916;
Call(GV("clearTimeout", ref _ic3922[1712]), V.Undef, GetC(loop_69, "fz", ref _ic3922[1711]));
back_3924 = Fn((V _arrowThis3931, int _argc3925, V _a3927, V _a3928, V _a3929, V _a3930, V[] _rest3926) => {
IC[] _ic3932 = _ic;
if (Truthy(GetC(SP_3917, "freeze", ref _ic3932[1713]))) {
SetC(loop_69, "fz", Call(GV("setTimeout", ref _ic3932[1714]), V.Undef, back_3924, ((V)(120D))), ref _ic3932[1715]);
return default;
}
if (Truthy(((!(Truthy(raf_66)) ? V.True : V.False) is var _t3933 && !Truthy(_t3933) ? _t3933 : GetC(ALL_65, "size", ref _ic3932[1716])))) {
raf_66 = Call(GV("requestAnimationFrame", ref _ic3932[1717]), V.Undef, loop_69);
}
return default;
}, 0, "", true);
SetC(loop_69, "fz", Call(GV("setTimeout", ref _ic3922[1718]), V.Undef, back_3924, ((V)(120D))), ref _ic3922[1719]);
return default;
}
raf_66 = (Truthy(GetC(ALL_65, "size", ref _ic3922[1721])) ? Call(GV("requestAnimationFrame", ref _ic3922[1720]), V.Undef, loop_69) : ((V)(0D)));
N_3918 = (Truthy((SP_3917 is var _t3935 && !Truthy(_t3935) ? _t3935 : GetC(SP_3917, "rigStride", ref _ic3922[1722]))) ? InvokeC(SP_3917, "rigStride", ref _mc3934[277]) : ((V)(1D)));
F_3919 = ToNum(SetC(loop_69, "f", ((V)((ToNum(Add((GetC(loop_69, "f", ref _ic3922[1723]) is var _t3936 && Truthy(_t3936) ? _t3936 : ((V)(0D))), ((V)(1D)))) % 997920D))), ref _ic3922[1724]));
j_3920 = 0D;
last_67 = now_3916;
c0_3921 = InvokeC(GV("performance", ref _ic3922[1725]), "now", ref _mc3934[278]);
InvokeC(ALL_65, "forEach", ref _mc3934[281], Fn((V _arrowThis3944, int _argc3937, V I_3943, V _a3940, V _a3941, V _a3942, V[] _rest3938) => {
MC[] _mc3948 = _mc;
IC[] _ic3946 = _ic;
double dt_3945 = 0;
if (Truthy(GetC(I_3943, "sqHold", ref _ic3946[1726]))) {
return default;
}
if (NumTruthy(((j_3920++ + F_3919) % ToNum(N_3918)))) {
return default;
}
if (Truthy((GetC(I_3943, "key", ref _ic3946[1727]) is var _t3947 && !Truthy(_t3947) ? _t3947 : GetC(GV("window", ref _ic3946[1728]), "SquishLazy", ref _ic3946[1729])))) {
InvokeC(GetC(GV("window", ref _ic3946[1731]), "SquishLazy", ref _ic3946[1732]), "need", ref _mc3948[279], GetC(I_3943, "key", ref _ic3946[1730]));
}
dt_3945 = H393(((ToNum(now_3916) - ToNum((GetC(I_3943, "sqT", ref _ic3946[1733]) is var _t3949 && Truthy(_t3949) ? _t3949 : ((V)((ToNum(now_3916) - (16D * ToNum(N_3918)))))))) / 1000D), 0.001, (1D / 20D));
SetC(I_3943, "sqT", now_3916, ref _ic3946[1734]);
try {
Call(tick_59, V.Undef, I_3943, now_3916, ((V)(dt_3945)));
} catch (System.Exception _ex3950) {
V e_3951 = default;
e_3951 = Caught(_ex3950);
if (!(Truthy(GetC(I_3943, "err", ref _ic3946[1735])))) {
SetC(I_3943, "err", ((V)(1D)), ref _ic3946[1736]);
InvokeC(GV("console", ref _ic3946[1737]), "error", ref _mc3948[280], ((V)("RiveRig")), e_3951);
}
}
return default;
}, 1, "", true));
if (Truthy(((SP_3917 is var _t3952 && !Truthy(_t3952) ? _t3952 : GetC(SP_3917, "rigCost", ref _ic3922[1738])) is var _t3953 && !Truthy(_t3953) ? _t3953 : ((V)(j_3920))))) {
InvokeC(SP_3917, "rigCost", ref _mc3934[283], ((V)((ToNum(InvokeC(GV("performance", ref _ic3922[1739]), "now", ref _mc3934[282])) - ToNum(c0_3921)))), N_3918);
}
return default;
}, 1, "loop", false);
rgbOf_78 = FnTup((V _self3954, int _argc3955, V e_3961, V _a3958, V _a3959, V _a3960, V[] _rest3956) => {
MC[] _mc3966 = _mc;
IC[] _ic3964 = _ic;
if (_self3954.IsNullish) _self3954 = GlobalV;
try {
V f_3962 = default;
V m_3963 = default;
f_3962 = (GetC(Call(GV("getComputedStyle", ref _ic3964[1740]), V.Undef, e_3961), "fill", ref _ic3964[1741]) is var _t3965 && Truthy(_t3965) ? _t3965 : ((V)("")));
m_3963 = InvokeC(f_3962, "match", ref _mc3966[284], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_3963)) {
V svg_3967 = default;
V g_3968 = default;
V cs_3969 = default;
svg_3967 = GetC(e_3961, "ownerSVGElement", ref _ic3964[1742]);
g_3968 = (svg_3967 is var _t3970 && !Truthy(_t3970) ? _t3970 : InvokeC(svg_3967, "querySelector", ref _mc3966[285], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_3963, 1)).S("\"]").End()))));
{
double i_3971 = 0;
i_3971 = 0D;
while (true) {
if (!(Truthy(((((i_3971 < 3D) ? V.True : V.False) is var _t3973 && !Truthy(_t3973) ? _t3973 : g_3968) is var _t3974 && !Truthy(_t3974) ? _t3974 : (!(Truthy(InvokeC(g_3968, "querySelector", ref _mc3966[286], ((V)("stop"))))) ? V.True : V.False))))) break;
V hr_3975 = default;
hr_3975 = InvokeC(((InvokeC(g_3968, "getAttribute", ref _mc3966[287], ((V)("href"))) is var _t3976 && Truthy(_t3976) ? _t3976 : InvokeC(g_3968, "getAttribute", ref _mc3966[288], ((V)("xlink:href")))) is var _t3977 && Truthy(_t3977) ? _t3977 : ((V)(""))), "slice", ref _mc3966[289], ((V)(1D)));
g_3968 = (Truthy(hr_3975) ? InvokeC(svg_3967, "querySelector", ref _mc3966[290], ((V)(JsStrBuf.Begin().S("[id=\"").V(hr_3975).S("\"]").End()))) : V.Null);
i_3971++;
}
}
cs_3969 = (Truthy(g_3968) ? InvokeC(InvokeC(new ArrBuilder().Spread(InvokeC(g_3968, "querySelectorAll", ref _mc3966[291], ((V)("stop")))).V, "map", ref _mc3966[292], FnTup((V _arrowThis3985, int _argc3978, V s_3984, V _a3981, V _a3982, V _a3983, V[] _rest3979) => {
IC[] _ic3986 = _ic;
return CallT(rgbP_77, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic3986[1744]), V.Undef, s_3984), "stopColor", ref _ic3986[1745]));
}, 1, "", true)), "filter", ref _mc3966[293], GV("Boolean", ref _ic3964[1743])) : Arr());
if (!(Truthy(GetLen(cs_3969)))) {
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc3966[295], Fn((V _arrowThis3994, int _argc3987, V i_3993, V _a3990, V _a3991, V _a3992, V[] _rest3988) => {
MC[] _mc4004 = _mc;
return ((V)((ToNum(InvokeC(cs_3969, "reduce", ref _mc4004[294], Fn((V _arrowThis4003, int _argc3995, V a_4001, V c_4002, V _a3999, V _a4000, V[] _rest3996) => {
return Add(a_4001, GetK(c_4002, i_3993));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(cs_3969)))));
}, 1, "", true)));
}
return Tup.Of((Call(rgbP_77, V.Undef, f_3962) is var _t4005 && Truthy(_t4005) ? _t4005 : Arr(((V)(200D)), ((V)(140D)), ((V)(100D)))));
} catch (System.Exception _ex4006) {
V x_4007 = default;
x_4007 = Caught(_ex4006);
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return default;
}, 1, "rgbOf", false);
hsl_79 = FnTup((V _self4008, int _argc4009, V _a4011, V _a4012, V _a4013, V _a4014, V[] _rest4010) => {
double mx_4022 = 0;
double mn_4023 = 0;
double l_4024 = 0;
double h_4025 = 0;
double s_4026 = 0;
V r_4017 = default;
V g_4019 = default;
V b_4021 = default;
if (_self4008.IsNullish) _self4008 = GlobalV;
{ V _t4015 = ListOf(_a4011);
{ V _t4016 = GetIdx(_t4015, 0D);
r_4017 = _t4016; }
{ V _t4018 = GetIdx(_t4015, 1D);
g_4019 = _t4018; }
{ V _t4020 = GetIdx(_t4015, 2D);
b_4021 = _t4020; }
}
r_4017 = ((V)((ToNum(r_4017) / 255D)));
g_4019 = ((V)((ToNum(g_4019) / 255D)));
b_4021 = ((V)((ToNum(b_4021) / 255D)));
mx_4022 = Max(ToNum(r_4017), ToNum(g_4019), ToNum(b_4021));
mn_4023 = Min(ToNum(r_4017), ToNum(g_4019), ToNum(b_4021));
l_4024 = ((mx_4022 + mn_4023) / 2D);
h_4025 = 0D;
s_4026 = 0D;
if ((mx_4022 != mn_4023)) {
double d_4027 = 0;
d_4027 = (mx_4022 - mn_4023);
s_4026 = ((l_4024 > 0.5) ? (d_4027 / ((2D - mx_4022) - mn_4023)) : (d_4027 / (mx_4022 + mn_4023)));
h_4025 = (SEqN(r_4017, mx_4022) ? (((ToNum(g_4019) - ToNum(b_4021)) / d_4027) + (Lt(g_4019, b_4021) ? 6D : 0D)) : (SEqN(g_4019, mx_4022) ? (((ToNum(b_4021) - ToNum(r_4017)) / d_4027) + 2D) : (((ToNum(r_4017) - ToNum(g_4019)) / d_4027) + 4D)));
h_4025 = (h_4025 / 6D);
}
return new Tup(((V)(h_4025)), ((V)(s_4026)), ((V)(l_4024)));
return default;
}, 1, "hsl", false);
hex_80 = Fn((V _self4028, int _argc4029, V _a4031, V _a4032, V _a4033, V _a4034, V[] _rest4030) => {
MC[] _mc4062 = _mc;
V f_4042 = default;
V h_4037 = default;
V s_4039 = default;
V l_4041 = default;
if (_self4028.IsNullish) _self4028 = GlobalV;
{ V _t4035 = ListOf(_a4031);
{ V _t4036 = GetIdx(_t4035, 0D);
h_4037 = _t4036; }
{ V _t4038 = GetIdx(_t4035, 1D);
s_4039 = _t4038; }
{ V _t4040 = GetIdx(_t4035, 2D);
l_4041 = _t4040; }
}
f_4042 = Fn((V _arrowThis4050, int _argc4043, V n_4049, V _a4046, V _a4047, V _a4048, V[] _rest4044) => {
double k_4051 = 0;
double a_4052 = 0;
k_4051 = (ToNum(Add(n_4049, ((V)((ToNum(h_4037) * 12D))))) % 12D);
a_4052 = (ToNum(s_4039) * Min(ToNum(l_4041), (1D - ToNum(l_4041))));
return ((V)(Round((255D * (ToNum(l_4041) - (a_4052 * Max((-1D), Min((k_4051 - 3D), (9D - k_4051), 1D))))))));
return default;
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(Arr(Call(f_4042, V.Undef, ((V)(0D))), Call(f_4042, V.Undef, ((V)(8D))), Call(f_4042, V.Undef, ((V)(4D)))), "map", ref _mc4062[298], Fn((V _arrowThis4060, int _argc4053, V v_4059, V _a4056, V _a4057, V _a4058, V[] _rest4054) => {
MC[] _mc4061 = _mc;
return InvokeC(InvokeC(v_4059, "toString", ref _mc4061[296], ((V)(16D))), "padStart", ref _mc4061[297], ((V)(2D)), ((V)("0")));
}, 1, "", true)), "join", ref _mc4062[299], ((V)("")))).End()));
return default;
}, 1, "hex", false);
lightSrc_84 = Fn((V _self4063, int _argc4064, V I_4070, V k_4071, V _a4068, V _a4069, V[] _rest4065) => {
MC[] _mc4090 = _mc;
IC[] _ic4073 = _ic;
V E_4072 = default;
if (_self4063.IsNullish) _self4063 = GlobalV;
E_4072 = (GetC(I_4070, "E", ref _ic4073[1746]) is var _t4074 && Truthy(_t4074) ? _t4074 : NewObj(0).V);
if (SEqS(k_4071, "head")) {
return GetC(E_4072, "skull", ref _ic4073[1747]);
}
if (SEqS(k_4071, "body")) {
return GetC(E_4072, "body", ref _ic4073[1748]);
}
if (SEqS(k_4071, "mane")) {
return GetC(E_4072, "mane", ref _ic4073[1749]);
}
if (SEqS(k_4071, "tail")) {
return GetC(E_4072, "tailF", ref _ic4073[1750]);
}
if ((SEqS(k_4071, "armL") || SEqS(k_4071, "armR"))) {
return (GetC(E_4072, "arms", ref _ic4073[1751]) is var _t4075 && !Truthy(_t4075) ? _t4075 : GetIdx(GetC(E_4072, "arms", ref _ic4073[1752]), (SEqS(k_4071, "armL") ? 0D : 1D)));
}
if ((SEqS(k_4071, "footL") || SEqS(k_4071, "footR"))) {
return ((GetC(E_4072, "feet", ref _ic4073[1753]) is var _t4076 && !Truthy(_t4076) ? _t4076 : GetIdx(GetC(E_4072, "feet", ref _ic4073[1754]), (SEqS(k_4071, "footL") ? 0D : 1D))) is var _t4077 && !Truthy(_t4077) ? _t4077 : GetC(GetIdx(GetC(E_4072, "feet", ref _ic4073[1755]), (SEqS(k_4071, "footL") ? 0D : 1D)), "f", ref _ic4073[1756]));
}
if ((SEqS(k_4071, "earL") || SEqS(k_4071, "earR"))) {
V e_4078 = default;
e_4078 = InvokeC((GetC(E_4072, "ears", ref _ic4073[1761]) is var _t4089 && Truthy(_t4089) ? _t4089 : Arr()), "find", ref _mc4090[300], Fn((V _arrowThis4086, int _argc4079, V x_4085, V _a4082, V _a4083, V _a4084, V[] _rest4080) => {
IC[] _ic4087 = _ic;
return (GetC(x_4085, "o", ref _ic4087[1757]) is var _t4088 && !Truthy(_t4088) ? _t4088 : (SEq(GetC(GetC(x_4085, "o", ref _ic4087[1758]), "parentNode", ref _ic4087[1759]), GetK(GetC(I_4070, "pg", ref _ic4087[1760]), k_4071)) ? V.True : V.False));
}, 1, "", true));
return (e_4078 is var _t4091 && !Truthy(_t4091) ? _t4091 : GetC(e_4078, "o", ref _ic4073[1762]));
}
return V.Null;
return default;
}, 2, "lightSrc", false);
applyLook_86 = Fn((V _self4092, int _argc4093, V I_4099, V _a4096, V _a4097, V _a4098, V[] _rest4094) => {
MC[] _mc4107 = _mc;
IC[] _ic4102 = _ic;
V LK_4100 = default;
V L_4101 = default;
if (_self4092.IsNullish) _self4092 = GlobalV;
LK_4100 = (!GetC(I_4099, "lookM", ref _ic4102[1764]).IsNullish ? GetC(I_4099, "lookM", ref _ic4102[1763]) : ((V)(LOOK_76)));
L_4101 = (Truthy(LK_4100) ? Object_assign(NewObj(0).V, (GetC(I_4099, "sceneL", ref _ic4102[1765]) is var _t4103 && Truthy(_t4103) ? _t4103 : LOOK0_74), (GetK(MODES_75, LK_4100) is var _t4104 && Truthy(_t4104) ? _t4104 : NewObj(0).V)) : V.Null);
if (Truthy((L_4101 is var _t4105 && !Truthy(_t4105) ? _t4105 : (SEq(GetC(L_4101, "lineC", ref _ic4102[1766]), V.Null) ? V.True : V.False)))) {
Delete(L_4101, "lineC");
}
if (Truthy(((L_4101 is var _t4106 && !Truthy(_t4106) ? _t4106 : (GetC(L_4101, "face", ref _ic4102[1767]).IsNullish ? V.True : V.False)) is var _t4108 && !Truthy(_t4108) ? _t4108 : InvokeC(FACE_85, "has", ref _mc4107[301], GetC(I_4099, "key", ref _ic4102[1768]))))) {
SetC(L_4101, "face", InvokeC(FACE_85, "get", ref _mc4107[302], GetC(I_4099, "key", ref _ic4102[1769])), ref _ic4102[1770]);
}
SetC(I_4099, "curL", L_4101, ref _ic4102[1771]);
if (Truthy(GetC(I_4099, "root", ref _ic4102[1772]))) {
Call(setLight_93, V.Undef, I_4099, L_4101);
}
SetC(I_4099, "olDirty", ((V)(1D)), ref _ic4102[1773]);
return default;
}, 1, "applyLook", false);
faceLines_87 = Fn((V _self4109, int _argc4110, V I_4116, V L_4117, V _a4114, V _a4115, V[] _rest4111) => {
MC[] _mc4146 = _mc;
IC[] _ic4122 = _ic;
V E_4118 = default;
V fw_4119 = default;
V NS_4120 = default;
V one_4121 = default;
if (_self4109.IsNullish) _self4109 = GlobalV;
E_4118 = (GetC(I_4116, "E", ref _ic4122[1774]) is var _t4123 && Truthy(_t4123) ? _t4123 : NewObj(0).V);
fw_4119 = ((L_4117 is var _t4124 && !Truthy(_t4124) ? _t4124 : GetC(L_4117, "face", ref _ic4122[1775])) is var _t4125 && Truthy(_t4125) ? _t4125 : ((V)(0D)));
NS_4120 = ((V)("http://www.w3.org/2000/svg"));
SetC(I_4116, "faceW", fw_4119, ref _ic4122[1776]);
one_4121 = Fn((V _arrowThis4134, int _argc4126, V e_4132, V w_4133, V _a4130, V _a4131, V[] _rest4127) => {
MC[] _mc4135 = _mc;
if (!(Truthy(e_4132))) {
return default;
}
if (Truthy(fw_4119)) {
InvokeC(e_4132, "setAttribute", ref _mc4135[303], ((V)("stroke")), Call(lineOf_81, V.Undef, Call(rgbOf_78, V.Undef, e_4132)));
InvokeC(e_4132, "setAttribute", ref _mc4135[304], ((V)("stroke-width")), ((V)(H397(ToNum(w_4133)))));
InvokeC(e_4132, "setAttribute", ref _mc4135[305], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4132, "setAttribute", ref _mc4135[306], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4135[308], Fn((V _arrowThis4143, int _argc4136, V a_4142, V _a4139, V _a4140, V _a4141, V[] _rest4137) => {
MC[] _mc4144 = _mc;
return InvokeC(e_4132, "removeAttribute", ref _mc4144[307], a_4142);
}, 1, "", true));
}
return default;
}, 2, "", true);
Call(one_4121, V.Undef, GetC(E_4118, "nose", ref _ic4122[1777]), ((V)((ToNum(fw_4119) * 1.7))));
Call(one_4121, V.Undef, GetC(E_4118, "mopen", ref _ic4122[1778]), ((V)((ToNum(fw_4119) * 1.7))));
if (Truthy(GetC(E_4118, "muzzle", ref _ic4122[1779]))) {
Call(one_4121, V.Undef, GetC(E_4118, "muzzle", ref _ic4122[1780]), ((V)((ToNum(fw_4119) * 1.6))));
if (Truthy(fw_4119)) {
InvokeC(GetC(E_4118, "muzzle", ref _ic4122[1783]), "setAttribute", ref _mc4146[309], ((V)("stroke")), Call(lineOf_81, V.Undef, Call(rgbOf_78, V.Undef, (GetC(E_4118, "skull", ref _ic4122[1781]) is var _t4145 && Truthy(_t4145) ? _t4145 : GetC(E_4118, "muzzle", ref _ic4122[1782])))));
InvokeC(GetC(E_4118, "muzzle", ref _ic4122[1784]), "setAttribute", ref _mc4146[310], ((V)("stroke-opacity")), ((V)("0.5")));
} else {
InvokeC(GetC(E_4118, "muzzle", ref _ic4122[1785]), "removeAttribute", ref _mc4146[311], ((V)("stroke-opacity")));
}
}
if (Truthy(GetC(E_4118, "mouth", ref _ic4122[1786]))) {
if (GetC(I_4116, "mouthW0", ref _ic4122[1787]).IsNullish) {
SetC(I_4116, "mouthW0", (InvokeC(GetC(E_4118, "mouth", ref _ic4122[1788]), "getAttribute", ref _mc4146[312], ((V)("stroke-width"))) is var _t4147 && Truthy(_t4147) ? _t4147 : ((V)("1.2"))), ref _ic4122[1789]);
}
InvokeC(GetC(E_4118, "mouth", ref _ic4122[1793]), "setAttribute", ref _mc4146[313], ((V)("stroke-width")), (Truthy(fw_4119) ? ((V)(H397(Max(ToNum(GetC(I_4116, "mouthW0", ref _ic4122[1790])), (ToNum(GetC(I_4116, "mouthW0", ref _ic4122[1791])) + (ToNum(fw_4119) * 0.55)))))) : GetC(I_4116, "mouthW0", ref _ic4122[1792])));
}
InvokeC((GetC(E_4118, "eyes", ref _ic4122[1807]) is var _t4172 && Truthy(_t4172) ? _t4172 : Arr()), "forEach", ref _mc4146[319], Fn((V _arrowThis4155, int _argc4148, V o_4154, V _a4151, V _a4152, V _a4153, V[] _rest4149) => {
MC[] _mc4158 = _mc;
IC[] _ic4156 = _ic;
if (!(Truthy(GetC(o_4154, "e", ref _ic4156[1794])))) {
return default;
}
if (Truthy(((!(Truthy(GetC(o_4154, "ring", ref _ic4156[1795]))) ? V.True : V.False) is var _t4157 && !Truthy(_t4157) ? _t4157 : fw_4119))) {
SetC(o_4154, "ring", InvokeC(GV("document", ref _ic4156[1796]), "createElementNS", ref _mc4158[314], NS_4120, ((V)("path"))), ref _ic4156[1797]);
InvokeC(Arr(((V)("fill")), ((V)("none")), ((V)("stroke-linecap")), ((V)("round")), ((V)("stroke-linejoin")), ((V)("round")), ((V)("pointer-events")), ((V)("none")), ((V)("data-lt")), ((V)("1"))), "reduce", ref _mc4158[316], Fn((V _arrowThis4169, int _argc4159, V k_4165, V v_4166, V i_4167, V a_4168, V[] _rest4160) => {
MC[] _mc4171 = _mc;
IC[] _ic4170 = _ic;
if (NumTruthy((ToNum(i_4167) % 2D))) {
InvokeC(GetC(o_4154, "ring", ref _ic4170[1798]), "setAttribute", ref _mc4171[315], GetIdx(a_4168, (ToNum(i_4167) - 1D)), v_4166);
}
return k_4165;
return default;
}, 4, "", true), ((V)(0D)));
InvokeC(GetC(o_4154, "e", ref _ic4156[1800]), "before", ref _mc4158[317], GetC(o_4154, "ring", ref _ic4156[1799]));
SetC(o_4154, "ringD", V.Null, ref _ic4156[1801]);
}
if (Truthy(GetC(o_4154, "ring", ref _ic4156[1802]))) {
SetC(GetC(GetC(o_4154, "ring", ref _ic4156[1803]), "style", ref _ic4156[1804]), "display", ((V)((Truthy(fw_4119) ? "" : "none"))), ref _ic4156[1805]);
InvokeC(GetC(o_4154, "ring", ref _ic4156[1806]), "setAttribute", ref _mc4158[318], ((V)("stroke")), ((V)("#1c1024")));
}
return default;
}, 1, "", true));
return default;
}, 2, "faceLines", false);
sqSvgPt_88 = Fn((V _self4173, int _argc4174, V e_4180, V x_4181, V y_4182, V _a4179, V[] _rest4175) => {
MC[] _mc4186 = _mc;
IC[] _ic4185 = _ic;
V s_4183 = default;
V q_4184 = default;
if (_self4173.IsNullish) _self4173 = GlobalV;
s_4183 = GetC(e_4180, "ownerSVGElement", ref _ic4185[1808]);
if ((!(Truthy(s_4183)) || !(Truthy(GetC(s_4183, "createSVGPoint", ref _ic4185[1809]))))) {
return New(GV("DOMPoint", ref _ic4185[1810]), x_4181, y_4182);
}
q_4184 = InvokeC(s_4183, "createSVGPoint", ref _mc4186[320]);
SetC(q_4184, "x", x_4181, ref _ic4185[1811]);
SetC(q_4184, "y", y_4182, ref _ic4185[1812]);
return q_4184;
return default;
}, 3, "sqSvgPt", false);
outlineEls_89 = Fn((V _self4187, int _argc4188, V I_4194, V _a4191, V _a4192, V _a4193, V[] _rest4189) => {
MC[] _mc4219 = _mc;
IC[] _ic4217 = _ic;
V root_4195 = default;
V els_4196 = default;
V info_4197 = default;
V all_4198 = default;
V late_4199 = default;
V tubes_4200 = default;
V filledT_4201 = default;
V rb_4202 = default;
double RA_4203 = 0;
V each_4204 = default;
V RSE_4205 = default;
V PART_4206 = default;
V roleOf_4207 = default;
V footOf_4208 = default;
V BE_4209 = default;
V fillA_4210 = default;
V @out_4211 = default;
V R0_4212 = default;
V rs_4213 = default;
V grp_4214 = default;
double ci_4215 = 0;
V tb_4216 = default;
if (_self4187.IsNullish) _self4187 = GlobalV;
root_4195 = (GetC(I_4194, "root", ref _ic4217[1813]) is var _t4218 && Truthy(_t4218) ? _t4218 : GetC(I_4194, "art", ref _ic4217[1814]));
if (((!(Truthy(root_4195)) || !(Truthy(GetC(root_4195, "getCTM", ref _ic4217[1815])))) || !(Truthy(InvokeC(root_4195, "getCTM", ref _mc4219[321]))))) {
return V.Null;
}
els_4196 = InvokeC(new ArrBuilder().Spread(InvokeC(root_4195, "querySelectorAll", ref _mc4219[323], ((V)("path,ellipse,circle,rect,polygon")))).V, "filter", ref _mc4219[324], Fn((V _arrowThis4227, int _argc4220, V e_4226, V _a4223, V _a4224, V _a4225, V[] _rest4221) => {
MC[] _mc4228 = _mc;
return (!(Truthy(InvokeC(e_4226, "closest", ref _mc4228[322], ((V)("defs,clipPath,mask,pattern,[data-lt]"))))) ? V.True : V.False);
}, 1, "", true));
info_4197 = Arr();
all_4198 = Arr();
late_4199 = Arr();
tubes_4200 = Arr();
filledT_4201 = New(GV("Set", ref _ic4217[1816]));
rb_4202 = InvokeC(root_4195, "getBoundingClientRect", ref _mc4219[325]);
RA_4203 = Max(1D, (ToNum(GetC(rb_4202, "width", ref _ic4217[1817])) * ToNum(GetC(rb_4202, "height", ref _ic4217[1818]))));
each_4204 = Arr();
RSE_4205 = Call(Fn((V _arrowThis4236, int _argc4229, V q_4235, V _a4232, V _a4233, V _a4234, V[] _rest4230) => {
IC[] _ic4237 = _ic;
return (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(q_4235, "a", ref _ic4237[1819])) * ToNum(GetC(q_4235, "d", ref _ic4237[1820]))) - (ToNum(GetC(q_4235, "b", ref _ic4237[1821])) * ToNum(GetC(q_4235, "c", ref _ic4237[1822])))))))) is var _t4238 && Truthy(_t4238) ? _t4238 : ((V)(1D)));
}, 1, "", true), V.Undef, InvokeC(root_4195, "getCTM", ref _mc4219[326]));
PART_4206 = New(GV("Set", ref _ic4217[1823]), Arr(((V)("head")), ((V)("arm")), ((V)("hand")), ((V)("foot")), ((V)("leg")), ((V)("wing")), ((V)("tail")), ((V)("earF")), ((V)("earP")), ((V)("pup"))));
roleOf_4207 = New(GV("Map", ref _ic4217[1824]));
InvokeC((GetC(I_4194, "items", ref _ic4217[1829]) is var _t4251 && Truthy(_t4251) ? _t4251 : Arr()), "forEach", ref _mc4219[330], Fn((V _arrowThis4246, int _argc4239, V q_4245, V _a4242, V _a4243, V _a4244, V[] _rest4240) => {
MC[] _mc4249 = _mc;
IC[] _ic4247 = _ic;
if (Truthy((q_4245 is var _t4248 && !Truthy(_t4248) ? _t4248 : GetC(q_4245, "e", ref _ic4247[1825])))) {
InvokeC(roleOf_4207, "set", ref _mc4249[329], GetC(q_4245, "e", ref _ic4247[1826]), (InvokeC(PART_4206, "has", ref _mc4249[327], GetC(q_4245, "role", ref _ic4247[1827])) is var _t4250 && Truthy(_t4250) ? _t4250 : InvokeC(PART_4206, "has", ref _mc4249[328], GetC(q_4245, "pet", ref _ic4247[1828]))));
}
return default;
}, 1, "", true));
footOf_4208 = New(GV("Map", ref _ic4217[1830]));
BE_4209 = ((!(Truthy(GetC(I_4194, "generic", ref _ic4217[1831]))) ? V.True : V.False) is var _t4252 && !Truthy(_t4252) ? _t4252 : GetC(I_4194, "E", ref _ic4217[1832]));
if (Truthy(BE_4209)) {
InvokeC(InvokeC(Arr(GetC(BE_4209, "skull", ref _ic4217[1836]), GetC(BE_4209, "tailF", ref _ic4217[1837])), "concat", ref _mc4219[333], (GetC(BE_4209, "arms", ref _ic4217[1833]) is var _t4262 && Truthy(_t4262) ? _t4262 : Arr()), InvokeC((GetC(BE_4209, "ears", ref _ic4217[1835]) is var _t4273 && Truthy(_t4273) ? _t4273 : Arr()), "map", ref _mc4219[332], Fn((V _arrowThis4270, int _argc4263, V x_4269, V _a4266, V _a4267, V _a4268, V[] _rest4264) => {
IC[] _ic4271 = _ic;
return (x_4269 is var _t4272 && !Truthy(_t4272) ? _t4272 : GetC(x_4269, "o", ref _ic4271[1834]));
}, 1, "", true))), "forEach", ref _mc4219[334], Fn((V _arrowThis4260, int _argc4253, V e_4259, V _a4256, V _a4257, V _a4258, V[] _rest4254) => {
MC[] _mc4261 = _mc;
if (Truthy(e_4259)) {
InvokeC(roleOf_4207, "set", ref _mc4261[331], e_4259, (true ? V.True : V.False));
}
return default;
}, 1, "", true));
InvokeC((GetC(BE_4209, "feet", ref _ic4217[1841]) is var _t4286 && Truthy(_t4286) ? _t4286 : Arr()), "forEach", ref _mc4219[337], Fn((V _arrowThis4282, int _argc4274, V f_4280, V i_4281, V _a4278, V _a4279, V[] _rest4275) => {
MC[] _mc4285 = _mc;
IC[] _ic4283 = _ic;
if (Truthy((f_4280 is var _t4284 && !Truthy(_t4284) ? _t4284 : GetC(f_4280, "f", ref _ic4283[1838])))) {
InvokeC(roleOf_4207, "set", ref _mc4285[335], GetC(f_4280, "f", ref _ic4283[1839]), (true ? V.True : V.False));
InvokeC(footOf_4208, "set", ref _mc4285[336], GetC(f_4280, "f", ref _ic4283[1840]), ((V)((Truthy(i_4281) ? "footR" : "footL"))));
}
return default;
}, 2, "", true));
if (Truthy(GetC(BE_4209, "collar", ref _ic4217[1842]))) {
InvokeC(roleOf_4207, "set", ref _mc4219[338], GetC(BE_4209, "collar", ref _ic4217[1843]), (true ? V.True : V.False));
}
}
fillA_4210 = Fn((V _arrowThis4295, int _argc4287, V e_4293, V cs_4294, V _a4291, V _a4292, V[] _rest4288) => {
MC[] _mc4300 = _mc;
IC[] _ic4298 = _ic;
double a_4296 = 0;
V m_4297 = default;
a_4296 = ToNum(GetC(cs_4294, "fillOpacity", ref _ic4298[1844]));
m_4297 = InvokeC((GetC(cs_4294, "fill", ref _ic4298[1845]) is var _t4299 && Truthy(_t4299) ? _t4299 : ((V)(""))), "match", ref _mc4300[339], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_4297)) {
V svg_4301 = default;
V g_4302 = default;
V st_4303 = default;
svg_4301 = GetC(e_4293, "ownerSVGElement", ref _ic4298[1846]);
g_4302 = (svg_4301 is var _t4304 && !Truthy(_t4304) ? _t4304 : InvokeC(svg_4301, "querySelector", ref _mc4300[340], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_4297, 1)).S("\"]").End()))));
st_4303 = (Truthy(g_4302) ? new ArrBuilder().Spread(InvokeC(g_4302, "querySelectorAll", ref _mc4300[341], ((V)("stop")))).V : Arr());
if (Truthy(GetLen(st_4303))) {
a_4296 = (a_4296 * (ToNum(InvokeC(st_4303, "reduce", ref _mc4300[342], Fn((V _arrowThis4313, int _argc4305, V t_4311, V x_4312, V _a4309, V _a4310, V[] _rest4306) => {
IC[] _ic4314 = _ic;
return Add(t_4311, ((V)(ToNum(GetC(Call(GV("getComputedStyle", ref _ic4314[1847]), V.Undef, x_4312), "stopOpacity", ref _ic4314[1848])))));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(st_4303))));
}
}
return ((V)(a_4296));
return default;
}, 2, "", true);
InvokeC(els_4196, "forEach", ref _mc4219[360], Fn((V _arrowThis4322, int _argc4315, V e_4321, V _a4318, V _a4319, V _a4320, V[] _rest4316) => {
MC[] _mc4338 = _mc;
IC[] _ic4334 = _ic;
V cs_4323 = default;
double op_4324 = 0;
V cl_4325 = default;
V a_4326 = default;
V hid_4327 = default;
V ctm_4328 = default;
double fa_4329 = 0;
V it_4330 = default;
V olg_4331 = default;
V ss_4332 = default;
V r_4333 = default;
cs_4323 = Call(GV("getComputedStyle", ref _ic4334[1849]), V.Undef, e_4321);
if ((!(Truthy(GetC(cs_4323, "fill", ref _ic4334[1850]))) || SEqS(GetC(cs_4323, "fill", ref _ic4334[1851]), "none"))) {
if (Truthy(((((((SEqS(GetC(e_4321, "tagName", ref _ic4334[1852]), "path") ? V.True : V.False) is var _t4335 && !Truthy(_t4335) ? _t4335 : GetC(cs_4323, "stroke", ref _ic4334[1853])) is var _t4336 && !Truthy(_t4336) ? _t4336 : (!SEqS(GetC(cs_4323, "stroke", ref _ic4334[1854]), "none") ? V.True : V.False)) is var _t4337 && !Truthy(_t4337) ? _t4337 : ((!(Truthy(GetC(cs_4323, "strokeDasharray", ref _ic4334[1855]))) || SEqS(GetC(cs_4323, "strokeDasharray", ref _ic4334[1856]), "none")) ? V.True : V.False)) is var _t4339 && !Truthy(_t4339) ? _t4339 : (!(Truthy(InvokeC(e_4321, "getAttribute", ref _mc4338[343], ((V)("clip-path"))))) ? V.True : V.False)) is var _t4340 && !Truthy(_t4340) ? _t4340 : (!(Truthy(InvokeC(e_4321, "getAttribute", ref _mc4338[344], ((V)("mask"))))) ? V.True : V.False)))) {
PushC(tubes_4200, ref _mc4338[345], e_4321);
}
return default;
}
if (SEqS(GetC(cs_4323, "visibility", ref _ic4334[1857]), "hidden")) {
return default;
}
op_4324 = (SEqS(GetC(cs_4323, "display", ref _ic4334[1859]), "none") ? 0D : ToNum(GetC(cs_4323, "opacity", ref _ic4334[1858])));
cl_4325 = (!(!(Truthy((InvokeC(e_4321, "getAttribute", ref _mc4338[346], ((V)("clip-path"))) is var _t4341 && Truthy(_t4341) ? _t4341 : InvokeC(e_4321, "getAttribute", ref _mc4338[347], ((V)("mask"))))))) ? V.True : V.False);
a_4326 = GetC(e_4321, "parentNode", ref _ic4334[1860]);
hid_4327 = (SEqS(GetC(cs_4323, "display", ref _ic4334[1861]), "none") ? V.True : V.False);
while (Truthy(((a_4326 is var _t4342 && !Truthy(_t4342) ? _t4342 : (!SEq(a_4326, root_4195) ? V.True : V.False)) is var _t4343 && !Truthy(_t4343) ? _t4343 : (SEqN(GetC(a_4326, "nodeType", ref _ic4334[1862]), 1D) ? V.True : V.False)))) {
V s2_4344 = default;
if (Truthy(((InvokeC(a_4326, "getAttribute", ref _mc4338[348], ((V)("clip-path"))) is var _t4345 && Truthy(_t4345) ? _t4345 : InvokeC(a_4326, "getAttribute", ref _mc4338[349], ((V)("mask")))) is var _t4348 && !Truthy(_t4348) ? _t4348 : (!(Truthy(((BE_4209 is var _t4346 && !Truthy(_t4346) ? _t4346 : InvokeC(roleOf_4207, "get", ref _mc4338[350], e_4321)) is var _t4347 && !Truthy(_t4347) ? _t4347 : (SEq(GetC(a_4326, "parentNode", ref _ic4334[1863]), root_4195) ? V.True : V.False)))) ? V.True : V.False)))) {
cl_4325 = (true ? V.True : V.False);
}
s2_4344 = Call(GV("getComputedStyle", ref _ic4334[1864]), V.Undef, a_4326);
if (SEqS(GetC(s2_4344, "display", ref _ic4334[1865]), "none")) {
hid_4327 = (true ? V.True : V.False);
break;
}
op_4324 = (op_4324 * ToNum(GetC(s2_4344, "opacity", ref _ic4334[1866])));
a_4326 = GetC(a_4326, "parentNode", ref _ic4334[1867]);
}
if (Truthy((hid_4327 is var _t4349 && Truthy(_t4349) ? _t4349 : ((op_4324 < 0.5) ? V.True : V.False)))) {
if (!(Truthy(cl_4325))) {
PushC(late_4199, ref _mc4338[351], e_4321);
}
return default;
}
ctm_4328 = InvokeC(e_4321, "getCTM", ref _mc4338[352]);
if (!(Truthy(ctm_4328))) {
return default;
}
fa_4329 = (ToNum(Call(fillA_4210, V.Undef, e_4321, cs_4323)) * op_4324);
it_4330 = Lit(ref _sh[33], _ln[33], e_4321, ctm_4328, InvokeC(ctm_4328, "inverse", ref _mc4338[353]), GetLen(all_4198));
if ((fa_4329 >= 0.35)) {
PushC(all_4198, ref _mc4338[354], it_4330);
}
olg_4331 = ((!(Truthy(cl_4325)) ? V.True : V.False) is var _t4350 && !Truthy(_t4350) ? _t4350 : InvokeC(e_4321, "closest", ref _mc4338[355], ((V)("[data-ol]"))));
if (Truthy((olg_4331 is var _t4351 && !Truthy(_t4351) ? _t4351 : ((fa_4329 >= 0.6) ? V.True : V.False)))) {
PushC(each_4204, ref _mc4338[357], Lit(ref _sh[34], _ln[34], e_4321, Call(rgbOf_78, V.Undef, e_4321), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(ctm_4328, "a", ref _ic4334[1868])) * ToNum(GetC(ctm_4328, "d", ref _ic4334[1869]))) - (ToNum(GetC(ctm_4328, "b", ref _ic4334[1870])) * ToNum(GetC(ctm_4328, "c", ref _ic4334[1871])))))) / ToNum(RSE_4205)))) is var _t4352 && Truthy(_t4352) ? _t4352 : ((V)(1D))), (true ? V.True : V.False), (((V)(ToNum(InvokeC(olg_4331, "getAttribute", ref _mc4338[356], ((V)("data-ol")))))) is var _t4353 && Truthy(_t4353) ? _t4353 : ((V)(1D)))));
return default;
}
ss_4332 = (((((!(Truthy(cl_4325)) && (fa_4329 >= 0.6)) ? V.True : V.False) is var _t4354 && !Truthy(_t4354) ? _t4354 : GetC(cs_4323, "stroke", ref _ic4334[1872])) is var _t4355 && !Truthy(_t4355) ? _t4355 : (!SEqS(GetC(cs_4323, "stroke", ref _ic4334[1873]), "none") ? V.True : V.False)) is var _t4356 && !Truthy(_t4356) ? _t4356 : (SEq(GetC(cs_4323, "stroke", ref _ic4334[1874]), GetC(cs_4323, "fill", ref _ic4334[1875])) ? V.True : V.False));
if (Truthy(ss_4332)) {
SetC(it_4330, "ss", ((V)(1D)), ref _ic4334[1876]);
}
if (Truthy(((cl_4325 is var _t4357 && Truthy(_t4357) ? _t4357 : ((fa_4329 < 0.6) ? V.True : V.False)) is var _t4360 && Truthy(_t4360) ? _t4360 : ((GetC(cs_4323, "stroke", ref _ic4334[1877]) is var _t4358 && !Truthy(_t4358) ? _t4358 : (!SEqS(GetC(cs_4323, "stroke", ref _ic4334[1878]), "none") ? V.True : V.False)) is var _t4359 && !Truthy(_t4359) ? _t4359 : (!(Truthy(ss_4332)) ? V.True : V.False))))) {
return default;
}
r_4333 = InvokeC(e_4321, "getBoundingClientRect", ref _mc4338[358]);
if (((ToNum(GetC(r_4333, "width", ref _ic4334[1879])) * ToNum(GetC(r_4333, "height", ref _ic4334[1880]))) < (RA_4203 * 0.004))) {
return default;
}
PushC(info_4197, ref _mc4338[359], it_4330);
return default;
}, 1, "", true));
@out_4211 = Arr();
R0_4212 = InvokeC(root_4195, "getCTM", ref _mc4219[361]);
rs_4213 = (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(R0_4212, "a", ref _ic4217[1881])) * ToNum(GetC(R0_4212, "d", ref _ic4217[1882]))) - (ToNum(GetC(R0_4212, "b", ref _ic4217[1883])) * ToNum(GetC(R0_4212, "c", ref _ic4217[1884])))))))) is var _t4361 && Truthy(_t4361) ? _t4361 : ((V)(1D)));
InvokeC(info_4197, "forEach", ref _mc4219[375], Fn((V _arrowThis4370, int _argc4362, V it_4368, V i_4369, V _a4366, V _a4367, V[] _rest4363) => {
MC[] _mc4379 = _mc;
IC[] _ic4378 = _ic;
V len_4371 = default;
V bb_4372 = default;
double N_4373 = 0;
double cov_4374 = 0;
V under_4375 = default;
V bx_4376 = default;
V by_4377 = default;
len_4371 = ((V)(0D));
bb_4372 = V.Null;
try {
len_4371 = InvokeC(GetC(it_4368, "e", ref _ic4378[1885]), "getTotalLength", ref _mc4379[362]);
bb_4372 = InvokeC(GetC(it_4368, "e", ref _ic4378[1886]), "getBBox", ref _mc4379[363]);
} catch (System.Exception _ex4380) {
V x_4381 = default;
x_4381 = Caught(_ex4380);

}
if ((!(Truthy(len_4371)) || !(Truthy(bb_4372)))) {
return default;
}
N_4373 = 28D;
cov_4374 = 0D;
under_4375 = InvokeC(all_4198, "slice", ref _mc4379[364], ((V)(0D)), GetC(it_4368, "idx", ref _ic4378[1887]));
bx_4376 = Add(GetC(bb_4372, "x", ref _ic4378[1888]), ((V)((ToNum(GetC(bb_4372, "width", ref _ic4378[1889])) / 2D))));
by_4377 = Add(GetC(bb_4372, "y", ref _ic4378[1890]), ((V)((ToNum(GetC(bb_4372, "height", ref _ic4378[1891])) / 2D))));
{
double j_4382 = 0;
j_4382 = 0D;
while (true) {
if (!((j_4382 < N_4373))) break;
V p0_4384 = default;
double vx_4385 = 0;
double vy_4386 = 0;
V vl_4387 = default;
double nd_4388 = 0;
V sp_4389 = default;
p0_4384 = InvokeC(GetC(it_4368, "e", ref _ic4378[1892]), "getPointAtLength", ref _mc4379[365], ((V)(((ToNum(len_4371) * (j_4382 + 0.5)) / N_4373))));
vx_4385 = (ToNum(bx_4376) - ToNum(GetC(p0_4384, "x", ref _ic4378[1893])));
vy_4386 = (ToNum(by_4377) - ToNum(GetC(p0_4384, "y", ref _ic4378[1894])));
vl_4387 = (((V)(Hypot(vx_4385, vy_4386))) is var _t4390 && Truthy(_t4390) ? _t4390 : ((V)(1D)));
nd_4388 = Min(1.2, (ToNum(vl_4387) * 0.5));
sp_4389 = InvokeC(New(GV("DOMPoint", ref _ic4378[1898]), Add(GetC(p0_4384, "x", ref _ic4378[1896]), ((V)(((vx_4385 / ToNum(vl_4387)) * nd_4388)))), Add(GetC(p0_4384, "y", ref _ic4378[1897]), ((V)(((vy_4386 / ToNum(vl_4387)) * nd_4388))))), "matrixTransform", ref _mc4379[366], GetC(it_4368, "ctm", ref _ic4378[1895]));
{
double k_4391 = 0;
k_4391 = 0D;
while (true) {
if (!(Lt(((V)(k_4391)), GetLen(under_4375)))) break;
V lp_4393 = default;
if (Truthy(((GetC(it_4368, "ss", ref _ic4378[1899]) is var _t4394 && !Truthy(_t4394) ? _t4394 : GetC(GetIdx(under_4375, k_4391), "ss", ref _ic4378[1900])) is var _t4395 && !Truthy(_t4395) ? _t4395 : (SEq(GetC(GetC(GetIdx(under_4375, k_4391), "e", ref _ic4378[1901]), "parentNode", ref _ic4378[1902]), GetC(GetC(it_4368, "e", ref _ic4378[1903]), "parentNode", ref _ic4378[1904])) ? V.True : V.False)))) {
goto _cont4392;
}
lp_4393 = InvokeC(sp_4389, "matrixTransform", ref _mc4379[367], GetC(GetIdx(under_4375, k_4391), "inv", ref _ic4378[1905]));
if (Truthy(InvokeC(GetC(GetIdx(under_4375, k_4391), "e", ref _ic4378[1909]), "isPointInFill", ref _mc4379[368], Call(sqSvgPt_88, V.Undef, GetC(GetIdx(under_4375, k_4391), "e", ref _ic4378[1906]), GetC(lp_4393, "x", ref _ic4378[1907]), GetC(lp_4393, "y", ref _ic4378[1908]))))) {
cov_4374++;
break;
}
_cont4392: ;
k_4391++;
}
}
j_4382++;
}
}
if (Truthy(GetC(it_4368, "ss", ref _ic4378[1910]))) {
if (Truthy(((((cov_4374 / N_4373) < 0.88) ? V.True : V.False) is var _t4396 && Truthy(_t4396) ? _t4396 : InvokeC(roleOf_4207, "get", ref _mc4379[369], GetC(it_4368, "e", ref _ic4378[1911]))))) {
PushC(tubes_4200, ref _mc4379[370], GetC(it_4368, "e", ref _ic4378[1912]));
InvokeC(filledT_4201, "add", ref _mc4379[371], GetC(it_4368, "e", ref _ic4378[1913]));
}
return default;
}
if (Truthy(((((cov_4374 / N_4373) < 0.88) ? V.True : V.False) is var _t4397 && Truthy(_t4397) ? _t4397 : InvokeC(roleOf_4207, "get", ref _mc4379[372], GetC(it_4368, "e", ref _ic4378[1914]))))) {
PushC(@out_4211, ref _mc4379[374], Lit(ref _sh[35], _ln[35], GetC(it_4368, "e", ref _ic4378[1915]), Call(rgbOf_78, V.Undef, GetC(it_4368, "e", ref _ic4378[1916])), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(GetC(it_4368, "ctm", ref _ic4378[1917]), "a", ref _ic4378[1918])) * ToNum(GetC(GetC(it_4368, "ctm", ref _ic4378[1919]), "d", ref _ic4378[1920]))) - (ToNum(GetC(GetC(it_4368, "ctm", ref _ic4378[1921]), "b", ref _ic4378[1922])) * ToNum(GetC(GetC(it_4368, "ctm", ref _ic4378[1923]), "c", ref _ic4378[1924])))))) / ToNum(rs_4213)))) is var _t4398 && Truthy(_t4398) ? _t4398 : ((V)(1D))), (((cov_4374 / N_4373) >= 0.88) ? V.True : V.False), InvokeC(footOf_4208, "get", ref _mc4379[373], GetC(it_4368, "e", ref _ic4378[1925]))));
}
return default;
}, 2, "", true));
grp_4214 = New(GV("Map", ref _ic4217[1926]));
InvokeC(@out_4211, "forEach", ref _mc4219[383], Fn((V _arrowThis4406, int _argc4399, V o_4405, V _a4402, V _a4403, V _a4404, V[] _rest4400) => {
MC[] _mc4410 = _mc;
IC[] _ic4408 = _ic;
V k_4407 = default;
k_4407 = ((V)(JsStrBuf.Begin().V(((GetC(GetC(o_4405, "e", ref _ic4408[1927]), "parentNode", ref _ic4408[1928]) is var _t4409 && !Truthy(_t4409) ? _t4409 : GetC(GetC(GetC(o_4405, "e", ref _ic4408[1929]), "parentNode", ref _ic4408[1930]), "__olk", ref _ic4408[1931])) is var _t4411 && Truthy(_t4411) ? _t4411 : SetC(GetC(GetC(o_4405, "e", ref _ic4408[1933]), "parentNode", ref _ic4408[1934]), "__olk", InvokeC(GV("Math", ref _ic4408[1932]), "random", ref _mc4410[376]), ref _ic4408[1935]))).S(":").V(InvokeC(InvokeC(GetC(o_4405, "col", ref _ic4408[1936]), "map", ref _mc4410[377], Fn((V _arrowThis4419, int _argc4412, V v_4418, V _a4415, V _a4416, V _a4417, V[] _rest4413) => {
return ((V)(Round((ToNum(v_4418) / 22D))));
}, 1, "", true)), "join", ref _mc4410[378], ((V)(",")))).End()));
PushC((InvokeC(grp_4214, "get", ref _mc4410[379], k_4407) is var _t4420 && Truthy(_t4420) ? _t4420 : InvokeC(InvokeC(grp_4214, "set", ref _mc4410[380], k_4407, Arr()), "get", ref _mc4410[381], k_4407)), ref _mc4410[382], o_4405);
return default;
}, 1, "", true));
ci_4215 = 0D;
InvokeC(grp_4214, "forEach", ref _mc4219[385], Fn((V _arrowThis4428, int _argc4421, V list_4427, V _a4424, V _a4425, V _a4426, V[] _rest4422) => {
MC[] _mc4438 = _mc;
if (GeN(GetLen(list_4427), 5D)) {
ci_4215++;
InvokeC(list_4427, "forEach", ref _mc4438[384], Fn((V _arrowThis4436, int _argc4429, V o_4435, V _a4432, V _a4433, V _a4434, V[] _rest4430) => {
IC[] _ic4437 = _ic;
SetC(o_4435, "cl", ((V)(ci_4215)), ref _ic4437[1937]);
return default;
}, 1, "", true));
}
return default;
}, 1, "", true));
InvokeC(each_4204, "forEach", ref _mc4219[387], Fn((V _arrowThis4446, int _argc4439, V o_4445, V _a4442, V _a4443, V _a4444, V[] _rest4440) => {
MC[] _mc4447 = _mc;
return PushC(@out_4211, ref _mc4447[386], o_4445);
}, 1, "", true));
tb_4216 = InvokeC(tubes_4200, "map", ref _mc4219[390], Fn((V _arrowThis4455, int _argc4448, V e_4454, V _a4451, V _a4452, V _a4453, V[] _rest4449) => {
MC[] _mc4460 = _mc;
IC[] _ic4459 = _ic;
V cs_4456 = default;
V c_4457 = default;
V fl_4458 = default;
cs_4456 = Call(GV("getComputedStyle", ref _ic4459[1938]), V.Undef, e_4454);
c_4457 = InvokeC(e_4454, "getCTM", ref _mc4460[388]);
fl_4458 = InvokeC(filledT_4201, "has", ref _mc4460[389], e_4454);
return Lit(ref _sh[36], _ln[36], e_4454, fl_4458, (((V)(ParseFloat(GetC(cs_4456, "strokeWidth", ref _ic4459[1939])))) is var _t4461 && Truthy(_t4461) ? _t4461 : ((V)((Truthy(fl_4458) ? 0D : 1D)))), (GetC(cs_4456, "strokeLinecap", ref _ic4459[1940]) is var _t4462 && Truthy(_t4462) ? _t4462 : ((V)("round"))), (GetC(cs_4456, "strokeLinejoin", ref _ic4459[1941]) is var _t4463 && Truthy(_t4463) ? _t4463 : ((V)("round"))), (Truthy(fl_4458) ? Call(rgbOf_78, V.Undef, e_4454) : (Call(rgbP_77, V.Undef, GetC(cs_4456, "stroke", ref _ic4459[1942])) is var _t4464 && Truthy(_t4464) ? _t4464 : Arr(((V)(180D)), ((V)(120D)), ((V)(80D))))), (Truthy(c_4457) ? (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(c_4457, "a", ref _ic4459[1943])) * ToNum(GetC(c_4457, "d", ref _ic4459[1944]))) - (ToNum(GetC(c_4457, "b", ref _ic4459[1945])) * ToNum(GetC(c_4457, "c", ref _ic4459[1946])))))) / ToNum(rs_4213)))) is var _t4465 && Truthy(_t4465) ? _t4465 : ((V)(1D))) : ((V)(1D))));
return default;
}, 1, "", true));
return Lit(ref _sh[37], _ln[37], @out_4211, late_4199, tb_4216);
return default;
}, 1, "outlineEls", false);
outline_91 = Fn((V _self4466, int _argc4467, V I_4473, V _a4470, V _a4471, V _a4472, V[] _rest4468) => {
MC[] _mc4519 = _mc;
IC[] _ic4477 = _ic;
V L_4474 = default;
V lw_4475 = default;
V stk_4476 = default;
if (_self4466.IsNullish) _self4466 = GlobalV;
if (Truthy((GetC(I_4473, "generic", ref _ic4477[1947]) is var _t4478 && !Truthy(_t4478) ? _t4478 : (!(Truthy(GetC(I_4473, "ready", ref _ic4477[1948]))) ? V.True : V.False)))) {
return default;
}
if ((!(Truthy(GetC(I_4473, "olEls", ref _ic4477[1949]))) && !(Truthy((GetC(I_4473, "curL", ref _ic4477[1950]) is var _t4479 && !Truthy(_t4479) ? _t4479 : GetC(GetC(I_4473, "curL", ref _ic4477[1951]), "line", ref _ic4477[1952])))))) {
SetC(I_4473, "olDirty", ((V)(0D)), ref _ic4477[1953]);
return default;
}
if (!(Truthy(GetC(I_4473, "olEls", ref _ic4477[1954])))) {
V r_4480 = default;
r_4480 = Call(outlineEls_89, V.Undef, I_4473);
if (!(Truthy(r_4480))) {
return default;
}
SetC(I_4473, "olEls", GetC(r_4480, "out", ref _ic4477[1955]), ref _ic4477[1956]);
SetC(I_4473, "olLate", GetC(r_4480, "late", ref _ic4477[1957]), ref _ic4477[1958]);
SetC(I_4473, "olTubes", GetC(r_4480, "tubes", ref _ic4477[1959]), ref _ic4477[1960]);
SetC(I_4473, "olN", ((V)(0D)), ref _ic4477[1961]);
}
L_4474 = GetC(I_4473, "curL", ref _ic4477[1962]);
lw_4475 = ((L_4474 is var _t4481 && !Truthy(_t4481) ? _t4481 : GetC(L_4474, "line", ref _ic4477[1963])) is var _t4482 && Truthy(_t4482) ? _t4482 : ((V)(0D)));
SetC(I_4473, "olDirty", ((V)(0D)), ref _ic4477[1964]);
if (!(Truthy(GetC(I_4473, "generic", ref _ic4477[1965])))) {
Call(faceLines_87, V.Undef, I_4473, L_4474);
}
InvokeC(GetC(I_4473, "olEls", ref _ic4477[2011]), "forEach", ref _mc4519[420], Fn((V _arrowThis4490, int _argc4483, V o_4489, V _a4486, V _a4487, V _a4488, V[] _rest4484) => {
MC[] _mc4495 = _mc;
IC[] _ic4492 = _ic;
V e_4491 = default;
e_4491 = GetC(o_4489, "e", ref _ic4492[1966]);
if (Truthy(GetC(o_4489, "cl", ref _ic4492[1967]))) {
V g_4493 = default;
g_4493 = GetK((GetC(I_4473, "olCl", ref _ic4492[1968]) is var _t4494 && Truthy(_t4494) ? _t4494 : SetC(I_4473, "olCl", NewObj(0).V, ref _ic4492[1969])), GetC(o_4489, "cl", ref _ic4492[1970]));
if (!(Truthy(g_4493))) {
g_4493 = SetK(GetC(I_4473, "olCl", ref _ic4492[1972]), GetC(o_4489, "cl", ref _ic4492[1973]), InvokeC(GV("document", ref _ic4492[1971]), "createElementNS", ref _mc4495[391], SVGNS_90, ((V)("g"))));
InvokeC(g_4493, "setAttribute", ref _mc4495[392], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4493, "setAttribute", ref _mc4495[393], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4491, "before", ref _mc4495[394], g_4493);
}
if (!(Truthy(GetC(o_4489, "use", ref _ic4492[1974])))) {
if (!(Truthy(GetC(e_4491, "id", ref _ic4492[1975])))) {
SetC(e_4491, "id", ((V)(JsStrBuf.Begin().S("olc").V((GetC(I_4473, "u", ref _ic4492[1976]) is var _t4496 && Truthy(_t4496) ? _t4496 : ((V)("")))).S("_").V(InvokeC(InvokeC(InvokeC(GV("Math", ref _ic4492[1977]), "random", ref _mc4495[395]), "toString", ref _mc4495[396], ((V)(36D))), "slice", ref _mc4495[397], ((V)(2D)), ((V)(8D)))).End())), ref _ic4492[1978]);
}
SetC(o_4489, "use", InvokeC(GV("document", ref _ic4492[1979]), "createElementNS", ref _mc4495[398], SVGNS_90, ((V)("use"))), ref _ic4492[1980]);
InvokeC(GetC(o_4489, "use", ref _ic4492[1982]), "setAttribute", ref _mc4495[399], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(e_4491, "id", ref _ic4492[1981])).End())));
InvokeC(g_4493, "appendChild", ref _mc4495[400], GetC(o_4489, "use", ref _ic4492[1983]));
}
SetC(GetC(g_4493, "style", ref _ic4492[1984]), "display", ((V)((Truthy(lw_4475) ? "" : "none"))), ref _ic4492[1985]);
if (Truthy(lw_4475)) {
InvokeC(g_4493, "setAttribute", ref _mc4495[401], ((V)("stroke")), (GetC(L_4474, "lineC", ref _ic4492[1986]) is var _t4497 && Truthy(_t4497) ? _t4497 : Call(lineOf_81, V.Undef, GetC(o_4489, "col", ref _ic4492[1987]))));
InvokeC(g_4493, "setAttribute", ref _mc4495[402], ((V)("stroke-width")), ((V)(H397(((ToNum(lw_4475) * 2D) / ToNum(GetC(o_4489, "sc", ref _ic4492[1988])))))));
InvokeC(g_4493, "setAttribute", ref _mc4495[403], ((V)("stroke-linejoin")), ((V)("round")));
}
return default;
}
if (Truthy(GetC(o_4489, "ft", ref _ic4492[1989]))) {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4495[405], Fn((V _arrowThis4505, int _argc4498, V a_4504, V _a4501, V _a4502, V _a4503, V[] _rest4499) => {
MC[] _mc4506 = _mc;
return InvokeC(e_4491, "removeAttribute", ref _mc4506[404], a_4504);
}, 1, "", true));
if (!(Truthy(GetC(o_4489, "fo", ref _ic4492[1990])))) {
SetC(o_4489, "fo", InvokeC(GV("document", ref _ic4492[1991]), "createElementNS", ref _mc4495[406], SVGNS_90, ((V)("path"))), ref _ic4492[1992]);
InvokeC(GetC(o_4489, "fo", ref _ic4492[1993]), "setAttribute", ref _mc4495[407], ((V)("fill")), ((V)("none")));
InvokeC(GetC(o_4489, "fo", ref _ic4492[1994]), "setAttribute", ref _mc4495[408], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(GetC(o_4489, "fo", ref _ic4492[1995]), "setAttribute", ref _mc4495[409], ((V)("data-lt")), ((V)(1D)));
InvokeC(GetC(o_4489, "fo", ref _ic4492[1996]), "setAttribute", ref _mc4495[410], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4491, "before", ref _mc4495[411], GetC(o_4489, "fo", ref _ic4492[1997]));
}
SetC(GetC(GetC(o_4489, "fo", ref _ic4492[1998]), "style", ref _ic4492[1999]), "display", ((V)((Truthy(lw_4475) ? "" : "none"))), ref _ic4492[2000]);
SetC(o_4489, "fd", V.Null, ref _ic4492[2001]);
if (Truthy(lw_4475)) {
InvokeC(GetC(o_4489, "fo", ref _ic4492[2004]), "setAttribute", ref _mc4495[412], ((V)("stroke")), (GetC(L_4474, "lineC", ref _ic4492[2002]) is var _t4507 && Truthy(_t4507) ? _t4507 : Call(lineOf_81, V.Undef, GetC(o_4489, "col", ref _ic4492[2003]))));
InvokeC(GetC(o_4489, "fo", ref _ic4492[2006]), "setAttribute", ref _mc4495[413], ((V)("stroke-width")), ((V)(H397(((ToNum(lw_4475) * 2D) / ToNum(GetC(o_4489, "sc", ref _ic4492[2005])))))));
}
return default;
}
if (Truthy(lw_4475)) {
InvokeC(e_4491, "setAttribute", ref _mc4495[414], ((V)("stroke")), (GetC(L_4474, "lineC", ref _ic4492[2007]) is var _t4508 && Truthy(_t4508) ? _t4508 : Call(lineOf_81, V.Undef, GetC(o_4489, "col", ref _ic4492[2008]))));
InvokeC(e_4491, "setAttribute", ref _mc4495[415], ((V)("stroke-width")), ((V)(H397((((ToNum(lw_4475) * 2D) * ToNum((GetC(o_4489, "k", ref _ic4492[2009]) is var _t4509 && Truthy(_t4509) ? _t4509 : ((V)(1D))))) / ToNum(GetC(o_4489, "sc", ref _ic4492[2010])))))));
InvokeC(e_4491, "setAttribute", ref _mc4495[416], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4491, "setAttribute", ref _mc4495[417], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4495[419], Fn((V _arrowThis4517, int _argc4510, V a_4516, V _a4513, V _a4514, V _a4515, V[] _rest4511) => {
MC[] _mc4518 = _mc;
return InvokeC(e_4491, "removeAttribute", ref _mc4518[418], a_4516);
}, 1, "", true));
}
return default;
}, 1, "", true));
if (Truthy(((!(Truthy(GetC(I_4473, "generic", ref _ic4477[2012]))) ? V.True : V.False) is var _t4520 && !Truthy(_t4520) ? _t4520 : GetC(I_4473, "E", ref _ic4477[2013])))) {
InvokeC((GetC(GetC(I_4473, "E", ref _ic4477[2015]), "ears", ref _ic4477[2016]) is var _t4541 && Truthy(_t4541) ? _t4541 : Arr()), "forEach", ref _mc4519[426], Fn((V _arrowThis4528, int _argc4521, V x_4527, V _a4524, V _a4525, V _a4526, V[] _rest4522) => {
MC[] _mc4540 = _mc;
IC[] _ic4538 = _ic;
return InvokeC((GetC(x_4527, "mk", ref _ic4538[2014]) is var _t4539 && Truthy(_t4539) ? _t4539 : Arr()), "forEach", ref _mc4540[425], Fn((V _arrowThis4536, int _argc4529, V m_4535, V _a4532, V _a4533, V _a4534, V[] _rest4530) => {
MC[] _mc4537 = _mc;
if (Truthy(lw_4475)) {
InvokeC(m_4535, "setAttribute", ref _mc4537[421], ((V)("stroke")), ((V)("#000")));
InvokeC(m_4535, "setAttribute", ref _mc4537[422], ((V)("stroke-width")), ((V)(H397((ToNum(lw_4475) * 2D)))));
InvokeC(m_4535, "setAttribute", ref _mc4537[423], ((V)("stroke-linejoin")), ((V)("round")));
} else {
InvokeC(m_4535, "removeAttribute", ref _mc4537[424], ((V)("stroke")));
}
return default;
}, 1, "", true));
}, 1, "", true));
}
stk_4476 = (GetC(I_4473, "olStk", ref _ic4477[2017]) is var _t4542 && Truthy(_t4542) ? _t4542 : SetC(I_4473, "olStk", New(GV("Map", ref _ic4477[2018])), ref _ic4477[2019]));
InvokeC((GetC(I_4473, "olTubes", ref _ic4477[2037]) is var _t4556 && Truthy(_t4556) ? _t4556 : Arr()), "forEach", ref _mc4519[440], Fn((V _arrowThis4550, int _argc4543, V t_4549, V _a4546, V _a4547, V _a4548, V[] _rest4544) => {
MC[] _mc4554 = _mc;
IC[] _ic4553 = _ic;
V par_4551 = default;
V S_4552 = default;
if (!(Truthy(GetC(t_4549, "fl", ref _ic4553[2020])))) {
return default;
}
par_4551 = GetC(GetC(t_4549, "e", ref _ic4553[2021]), "parentNode", ref _ic4553[2022]);
if (!(Truthy(par_4551))) {
return default;
}
S_4552 = InvokeC(stk_4476, "get", ref _mc4554[427], par_4551);
if (!(Truthy(S_4552))) {
V g_4555 = default;
g_4555 = GetC(par_4551, "__olTube", ref _ic4553[2023]);
if ((!(Truthy(g_4555)) || !SEq(GetC(g_4555, "parentNode", ref _ic4553[2024]), par_4551))) {
g_4555 = SetC(par_4551, "__olTube", InvokeC(GV("document", ref _ic4553[2025]), "createElementNS", ref _mc4554[428], SVGNS_90, ((V)("g"))), ref _ic4553[2026]);
InvokeC(g_4555, "setAttribute", ref _mc4554[429], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4555, "setAttribute", ref _mc4554[430], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4555, "setAttribute", ref _mc4554[431], ((V)("fill")), ((V)("none")));
InvokeC(par_4551, "insertBefore", ref _mc4554[432], g_4555, GetC(par_4551, "firstChild", ref _ic4553[2027]));
}
S_4552 = Lit(ref _sh[38], _ln[38], par_4551, Arr(), InvokeC(GV("document", ref _ic4553[2028]), "createElementNS", ref _mc4554[433], SVGNS_90, ((V)("path"))));
InvokeC(GetC(S_4552, "p", ref _ic4553[2029]), "setAttribute", ref _mc4554[434], ((V)("stroke-linecap")), ((V)("round")));
InvokeC(GetC(S_4552, "p", ref _ic4553[2030]), "setAttribute", ref _mc4554[435], ((V)("stroke-linejoin")), ((V)("round")));
SetC(GetC(GetC(S_4552, "p", ref _ic4553[2031]), "style", ref _ic4553[2032]), "display", ((V)("none")), ref _ic4553[2033]);
InvokeC(g_4555, "appendChild", ref _mc4554[436], GetC(S_4552, "p", ref _ic4553[2034]));
InvokeC(stk_4476, "set", ref _mc4554[437], par_4551, S_4552);
}
if (LtN(InvokeC(GetC(S_4552, "ts", ref _ic4553[2035]), "indexOf", ref _mc4554[438], t_4549), 0D)) {
PushC(GetC(S_4552, "ts", ref _ic4553[2036]), ref _mc4554[439], t_4549);
}
return default;
}, 1, "", true));
InvokeC(stk_4476, "forEach", ref _mc4519[442], Fn((V _arrowThis4564, int _argc4557, V S_4563, V _a4560, V _a4561, V _a4562, V[] _rest4558) => {
MC[] _mc4568 = _mc;
IC[] _ic4565 = _ic;
InvokeC(GetC(S_4563, "p", ref _ic4565[2041]), "setAttribute", ref _mc4568[441], ((V)("stroke")), ((L_4474 is var _t4566 && !Truthy(_t4566) ? _t4566 : GetC(L_4474, "lineC", ref _ic4565[2038])) is var _t4567 && Truthy(_t4567) ? _t4567 : Call(lineOf_81, V.Undef, GetC(GetI(GetC(S_4563, "ts", ref _ic4565[2039]), 0), "col", ref _ic4565[2040]))));
SetC(S_4563, "d", SetC(S_4563, "w", SetC(S_4563, "o", SetC(S_4563, "tr", V.Undef, ref _ic4565[2042]), ref _ic4565[2043]), ref _ic4565[2044]), ref _ic4565[2045]);
if (!(Truthy(lw_4475))) {
SetC(GetC(GetC(S_4563, "p", ref _ic4565[2046]), "style", ref _ic4565[2047]), "display", ((V)("none")), ref _ic4565[2048]);
}
return default;
}, 1, "", true));
InvokeC((GetC(I_4473, "olTubes", ref _ic4477[2079]) is var _t4584 && Truthy(_t4584) ? _t4584 : Arr()), "forEach", ref _mc4519[453], Fn((V _arrowThis4576, int _argc4569, V t_4575, V _a4572, V _a4573, V _a4574, V[] _rest4570) => {
MC[] _mc4581 = _mc;
IC[] _ic4578 = _ic;
V par_4577 = default;
par_4577 = GetC(GetC(t_4575, "e", ref _ic4578[2049]), "parentNode", ref _ic4578[2050]);
if (Truthy(((!(Truthy(par_4577)) ? V.True : V.False) is var _t4579 && Truthy(_t4579) ? _t4579 : GetC(t_4575, "fl", ref _ic4578[2051])))) {
return default;
}
if (!(Truthy(GetC(t_4575, "p", ref _ic4578[2052])))) {
V g_4580 = default;
g_4580 = GetC(par_4577, "__olTube", ref _ic4578[2053]);
if ((!(Truthy(g_4580)) || !SEq(GetC(g_4580, "parentNode", ref _ic4578[2054]), par_4577))) {
g_4580 = SetC(par_4577, "__olTube", InvokeC(GV("document", ref _ic4578[2055]), "createElementNS", ref _mc4581[443], SVGNS_90, ((V)("g"))), ref _ic4578[2056]);
InvokeC(g_4580, "setAttribute", ref _mc4581[444], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4580, "setAttribute", ref _mc4581[445], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4580, "setAttribute", ref _mc4581[446], ((V)("fill")), ((V)("none")));
InvokeC(par_4577, "insertBefore", ref _mc4581[447], g_4580, GetC(par_4577, "firstChild", ref _ic4578[2057]));
}
SetC(t_4575, "p", InvokeC(GV("document", ref _ic4578[2058]), "createElementNS", ref _mc4581[448], SVGNS_90, ((V)("path"))), ref _ic4578[2059]);
InvokeC(GetC(t_4575, "p", ref _ic4578[2061]), "setAttribute", ref _mc4581[449], ((V)("stroke-linecap")), GetC(t_4575, "cap", ref _ic4578[2060]));
InvokeC(GetC(t_4575, "p", ref _ic4578[2063]), "setAttribute", ref _mc4581[450], ((V)("stroke-linejoin")), GetC(t_4575, "join", ref _ic4578[2062]));
SetC(GetC(GetC(t_4575, "p", ref _ic4578[2064]), "style", ref _ic4578[2065]), "display", ((V)("none")), ref _ic4578[2066]);
InvokeC(g_4580, "appendChild", ref _mc4581[451], GetC(t_4575, "p", ref _ic4578[2067]));
SetC(t_4575, "d", SetC(t_4575, "w", SetC(t_4575, "o", SetC(t_4575, "tr", V.Null, ref _ic4578[2068]), ref _ic4578[2069]), ref _ic4578[2070]), ref _ic4578[2071]);
}
InvokeC(GetC(t_4575, "p", ref _ic4578[2074]), "setAttribute", ref _mc4581[452], ((V)("stroke")), ((L_4474 is var _t4582 && !Truthy(_t4582) ? _t4582 : GetC(L_4474, "lineC", ref _ic4578[2072])) is var _t4583 && Truthy(_t4583) ? _t4583 : Call(lineOf_81, V.Undef, GetC(t_4575, "col", ref _ic4578[2073]))));
SetC(t_4575, "w", V.Null, ref _ic4578[2075]);
if (!(Truthy(lw_4475))) {
SetC(GetC(GetC(t_4575, "p", ref _ic4578[2076]), "style", ref _ic4578[2077]), "display", ((V)("none")), ref _ic4578[2078]);
}
return default;
}, 1, "", true));
return default;
}, 1, "outline", false);
outlineTick_92 = Fn((V _self4585, int _argc4586, V I_4592, V _a4589, V _a4590, V _a4591, V[] _rest4587) => {
MC[] _mc4620 = _mc;
IC[] _ic4595 = _ic;
V L_4593 = default;
V lw_4594 = default;
if (_self4585.IsNullish) _self4585 = GlobalV;
L_4593 = GetC(I_4592, "curL", ref _ic4595[2080]);
lw_4594 = ((L_4593 is var _t4596 && !Truthy(_t4596) ? _t4596 : GetC(L_4593, "line", ref _ic4595[2081])) is var _t4597 && Truthy(_t4597) ? _t4597 : ((V)(0D)));
if ((!(Truthy(lw_4594)) || !(Truthy(GetC(I_4592, "olEls", ref _ic4595[2082]))))) {
return default;
}
if (!(Truthy(GetC(I_4592, "generic", ref _ic4595[2083])))) {
V pb_4598 = default;
pb_4598 = GetC(GetC(I_4592, "pg", ref _ic4595[2084]), "body", ref _ic4595[2085]);
InvokeC(GetC(I_4592, "olEls", ref _ic4595[2127]), "forEach", ref _mc4620[468], Fn((V _arrowThis4606, int _argc4599, V o_4605, V _a4602, V _a4603, V _a4604, V[] _rest4600) => {
MC[] _mc4613 = _mc;
IC[] _ic4611 = _ic;
V e_4607 = default;
V pf_4608 = default;
V vis_4609 = default;
V d_4610 = default;
if (!(Truthy(GetC(o_4605, "fo", ref _ic4611[2086])))) {
return default;
}
e_4607 = GetC(o_4605, "e", ref _ic4611[2087]);
pf_4608 = GetK(GetC(I_4592, "pg", ref _ic4611[2088]), GetC(o_4605, "ft", ref _ic4611[2089]));
vis_4609 = ((GetC(e_4607, "isConnected", ref _ic4611[2090]) is var _t4612 && !Truthy(_t4612) ? _t4612 : (!SEqS(GetC(GetC(e_4607, "style", ref _ic4611[2091]), "display", ref _ic4611[2092]), "none") ? V.True : V.False)) is var _t4614 && !Truthy(_t4614) ? _t4614 : (!SEqS(InvokeC(e_4607, "getAttribute", ref _mc4613[454], ((V)("opacity"))), "0") ? V.True : V.False));
if (!(Truthy(vis_4609))) {
if (!SEqS(GetC(GetC(GetC(o_4605, "fo", ref _ic4611[2093]), "style", ref _ic4611[2094]), "display", ref _ic4611[2095]), "none")) {
SetC(GetC(GetC(o_4605, "fo", ref _ic4611[2096]), "style", ref _ic4611[2097]), "display", ((V)("none")), ref _ic4611[2098]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(o_4605, "fo", ref _ic4611[2099]), "style", ref _ic4611[2100]), "display", ref _ic4611[2101]), "none")) {
SetC(GetC(GetC(o_4605, "fo", ref _ic4611[2102]), "style", ref _ic4611[2103]), "display", ((V)("")), ref _ic4611[2104]);
}
if (Truthy(((pb_4598 is var _t4615 && !Truthy(_t4615) ? _t4615 : pf_4608) is var _t4616 && !Truthy(_t4616) ? _t4616 : ((V)(((double)(ToInt32(ToNum(InvokeC(pb_4598, "compareDocumentPosition", ref _mc4613[455], pf_4608))) & ToInt32(4D)))))))) {
V g_4617 = default;
V po_4618 = default;
g_4617 = GetC(I_4592, "olFootG", ref _ic4611[2105]);
if ((!(Truthy(g_4617)) || !SEq(GetC(g_4617, "parentNode", ref _ic4611[2106]), pb_4598))) {
g_4617 = SetC(I_4592, "olFootG", InvokeC(GV("document", ref _ic4611[2107]), "createElementNS", ref _mc4613[456], SVGNS_90, ((V)("g"))), ref _ic4611[2108]);
InvokeC(g_4617, "setAttribute", ref _mc4613[457], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4617, "setAttribute", ref _mc4613[458], ((V)("pointer-events")), ((V)("none")));
}
if (!SEq(GetC(pb_4598, "firstChild", ref _ic4611[2109]), g_4617)) {
InvokeC(pb_4598, "insertBefore", ref _mc4613[459], g_4617, GetC(pb_4598, "firstChild", ref _ic4611[2110]));
}
if (!SEq(GetC(GetC(o_4605, "fo", ref _ic4611[2111]), "parentNode", ref _ic4611[2112]), g_4617)) {
InvokeC(g_4617, "appendChild", ref _mc4613[460], GetC(o_4605, "fo", ref _ic4611[2113]));
}
po_4618 = InvokeC(pf_4608, "getAttribute", ref _mc4613[461], ((V)("opacity")));
if (!SEq(GetC(o_4605, "po", ref _ic4611[2114]), po_4618)) {
SetC(o_4605, "po", po_4618, ref _ic4611[2115]);
if (po_4618.IsNullish) {
InvokeC(GetC(o_4605, "fo", ref _ic4611[2116]), "removeAttribute", ref _mc4613[462], ((V)("opacity")));
} else {
InvokeC(GetC(o_4605, "fo", ref _ic4611[2117]), "setAttribute", ref _mc4613[463], ((V)("opacity")), po_4618);
}
}
} else {
if (!SEq(GetC(GetC(o_4605, "fo", ref _ic4611[2118]), "nextSibling", ref _ic4611[2119]), e_4607)) {
InvokeC(e_4607, "before", ref _mc4613[464], GetC(o_4605, "fo", ref _ic4611[2120]));
}
if (!GetC(o_4605, "po", ref _ic4611[2121]).IsNullish) {
SetC(o_4605, "po", V.Null, ref _ic4611[2122]);
InvokeC(GetC(o_4605, "fo", ref _ic4611[2123]), "removeAttribute", ref _mc4613[465], ((V)("opacity")));
}
}
d_4610 = (InvokeC(e_4607, "getAttribute", ref _mc4613[466], ((V)("d"))) is var _t4619 && Truthy(_t4619) ? _t4619 : ((V)("")));
if (!SEq(GetC(o_4605, "fd", ref _ic4611[2124]), d_4610)) {
SetC(o_4605, "fd", d_4610, ref _ic4611[2125]);
InvokeC(GetC(o_4605, "fo", ref _ic4611[2126]), "setAttribute", ref _mc4613[467], ((V)("d")), d_4610);
}
return default;
}, 1, "", true));
}
if (Truthy(GetC(I_4592, "olStk", ref _ic4595[2128]))) {
InvokeC(GetC(I_4592, "olStk", ref _ic4595[2171]), "forEach", ref _mc4620[480], Fn((V _arrowThis4628, int _argc4621, V S_4627, V _a4624, V _a4625, V _a4626, V[] _rest4622) => {
MC[] _mc4643 = _mc;
IC[] _ic4636 = _ic;
JsStrBuf d_4629 = null;
V w_4630 = default;
V o_4631 = default;
V tr_4632 = default;
double f_4633 = 0;
V g_4634 = default;
d_4629 = JsStrBuf.Local("");
w_4630 = ((V)(0D));
o_4631 = V.Null;
tr_4632 = V.Null;
f_4633 = 1D;
{
foreach (V _k4635 in new JsIter(GetC(S_4627, "ts", ref _ic4636[2129]))) {
V t_4637 = default;
t_4637 = _k4635;
V e_4638 = default;
V op_4639 = default;
V dd_4640 = default;
V swA_4641 = default;
V sw_4642 = default;
e_4638 = GetC(t_4637, "e", ref _ic4636[2130]);
if (((!(Truthy(GetC(e_4638, "isConnected", ref _ic4636[2131]))) || !SEq(GetC(e_4638, "parentNode", ref _ic4636[2132]), GetC(S_4627, "par", ref _ic4636[2133]))) || SEqS(GetC(GetC(e_4638, "style", ref _ic4636[2134]), "display", ref _ic4636[2135]), "none"))) {
continue;
}
op_4639 = InvokeC(e_4638, "getAttribute", ref _mc4643[469], ((V)("opacity")));
dd_4640 = InvokeC(e_4638, "getAttribute", ref _mc4643[470], ((V)("d")));
if ((SEqS(op_4639, "0") || !(Truthy(dd_4640)))) {
continue;
}
d_4629.V(dd_4640).S(" ");
swA_4641 = InvokeC(e_4638, "getAttribute", ref _mc4643[471], ((V)("stroke-width")));
sw_4642 = Add((!swA_4641.IsNullish ? ((V)(ParseFloat(swA_4641))) : GetC(t_4637, "sw0", ref _ic4636[2136])), ((V)(((2D * ToNum(lw_4594)) / ToNum(GetC(t_4637, "sc", ref _ic4636[2137]))))));
if (Gt(sw_4642, w_4630)) {
w_4630 = sw_4642;
}
if (NumTruthy(f_4633)) {
f_4633 = 0D;
o_4631 = op_4639;
tr_4632 = InvokeC(e_4638, "getAttribute", ref _mc4643[472], ((V)("transform")));
}
}
}
if (!(((d_4629.Str).Length != 0))) {
if (!SEqS(GetC(GetC(GetC(S_4627, "p", ref _ic4636[2138]), "style", ref _ic4636[2139]), "display", ref _ic4636[2140]), "none")) {
SetC(GetC(GetC(S_4627, "p", ref _ic4636[2141]), "style", ref _ic4636[2142]), "display", ((V)("none")), ref _ic4636[2143]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(S_4627, "p", ref _ic4636[2144]), "style", ref _ic4636[2145]), "display", ref _ic4636[2146]), "none")) {
SetC(GetC(GetC(S_4627, "p", ref _ic4636[2147]), "style", ref _ic4636[2148]), "display", ((V)("")), ref _ic4636[2149]);
}
g_4634 = GetC(GetC(S_4627, "p", ref _ic4636[2150]), "parentNode", ref _ic4636[2151]);
if (Truthy((g_4634 is var _t4644 && !Truthy(_t4644) ? _t4644 : (!SEq(GetC(GetC(S_4627, "par", ref _ic4636[2152]), "firstChild", ref _ic4636[2153]), g_4634) ? V.True : V.False)))) {
InvokeC(GetC(S_4627, "par", ref _ic4636[2156]), "insertBefore", ref _mc4643[473], g_4634, GetC(GetC(S_4627, "par", ref _ic4636[2154]), "firstChild", ref _ic4636[2155]));
}
if (!SEqS(GetC(S_4627, "d", ref _ic4636[2157]), d_4629.Str)) {
SetC(S_4627, "d", ((V)(d_4629.Str)), ref _ic4636[2158]);
InvokeC(GetC(S_4627, "p", ref _ic4636[2159]), "setAttribute", ref _mc4643[474], ((V)("d")), ((V)(d_4629.Str)));
}
w_4630 = ((V)(H397(ToNum(w_4630))));
if (!SEq(GetC(S_4627, "w", ref _ic4636[2160]), w_4630)) {
SetC(S_4627, "w", w_4630, ref _ic4636[2161]);
InvokeC(GetC(S_4627, "p", ref _ic4636[2162]), "setAttribute", ref _mc4643[475], ((V)("stroke-width")), w_4630);
}
if (!SEq(GetC(S_4627, "o", ref _ic4636[2163]), o_4631)) {
SetC(S_4627, "o", o_4631, ref _ic4636[2164]);
if (o_4631.IsNullish) {
InvokeC(GetC(S_4627, "p", ref _ic4636[2165]), "removeAttribute", ref _mc4643[476], ((V)("opacity")));
} else {
InvokeC(GetC(S_4627, "p", ref _ic4636[2166]), "setAttribute", ref _mc4643[477], ((V)("opacity")), o_4631);
}
}
if (!SEq(GetC(S_4627, "tr", ref _ic4636[2167]), tr_4632)) {
SetC(S_4627, "tr", tr_4632, ref _ic4636[2168]);
if (tr_4632.IsNullish) {
InvokeC(GetC(S_4627, "p", ref _ic4636[2169]), "removeAttribute", ref _mc4643[478], ((V)("transform")));
} else {
InvokeC(GetC(S_4627, "p", ref _ic4636[2170]), "setAttribute", ref _mc4643[479], ((V)("transform")), tr_4632);
}
}
return default;
}, 1, "", true));
}
InvokeC((GetC(I_4592, "olTubes", ref _ic4595[2226]) is var _t4668 && Truthy(_t4668) ? _t4668 : Arr()), "forEach", ref _mc4620[498], Fn((V _arrowThis4652, int _argc4645, V t_4651, V _a4648, V _a4649, V _a4650, V[] _rest4646) => {
MC[] _mc4662 = _mc;
IC[] _ic4661 = _ic;
V e_4653 = default;
V swA_4654 = default;
V sw_4655 = default;
V op_4656 = default;
V par_4657 = default;
V d_4658 = default;
double w_4659 = 0;
V tr_4660 = default;
if (!(Truthy(GetC(t_4651, "p", ref _ic4661[2172])))) {
return default;
}
e_4653 = GetC(t_4651, "e", ref _ic4661[2173]);
swA_4654 = InvokeC(e_4653, "getAttribute", ref _mc4662[481], ((V)("stroke-width")));
sw_4655 = (!swA_4654.IsNullish ? ((V)(ParseFloat(swA_4654))) : GetC(t_4651, "sw0", ref _ic4661[2174]));
op_4656 = InvokeC(e_4653, "getAttribute", ref _mc4662[482], ((V)("opacity")));
if ((((SEqS(GetC(GetC(e_4653, "style", ref _ic4661[2175]), "display", ref _ic4661[2176]), "none") || SEqS(op_4656, "0")) || !(Truthy((GetC(t_4651, "fl", ref _ic4661[2177]) is var _t4663 && Truthy(_t4663) ? _t4663 : (GeN(sw_4655, 3D) ? V.True : V.False))))) || !(Truthy(GetC(e_4653, "isConnected", ref _ic4661[2178]))))) {
if (!SEqS(GetC(GetC(GetC(t_4651, "p", ref _ic4661[2179]), "style", ref _ic4661[2180]), "display", ref _ic4661[2181]), "none")) {
SetC(GetC(GetC(t_4651, "p", ref _ic4661[2182]), "style", ref _ic4661[2183]), "display", ((V)("none")), ref _ic4661[2184]);
}
return default;
}
par_4657 = GetC(e_4653, "parentNode", ref _ic4661[2185]);
if (Truthy((GetC(GetC(t_4651, "p", ref _ic4661[2186]), "parentNode", ref _ic4661[2187]) is var _t4664 && !Truthy(_t4664) ? _t4664 : (!SEq(GetC(GetC(GetC(t_4651, "p", ref _ic4661[2188]), "parentNode", ref _ic4661[2189]), "parentNode", ref _ic4661[2190]), par_4657) ? V.True : V.False)))) {
V g_4665 = default;
g_4665 = GetC(par_4657, "__olTube", ref _ic4661[2191]);
if ((!(Truthy(g_4665)) || !SEq(GetC(g_4665, "parentNode", ref _ic4661[2192]), par_4657))) {
g_4665 = SetC(par_4657, "__olTube", InvokeC(GV("document", ref _ic4661[2193]), "createElementNS", ref _mc4662[483], SVGNS_90, ((V)("g"))), ref _ic4661[2194]);
InvokeC(g_4665, "setAttribute", ref _mc4662[484], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4665, "setAttribute", ref _mc4662[485], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4665, "setAttribute", ref _mc4662[486], ((V)("fill")), ((V)("none")));
InvokeC(par_4657, "insertBefore", ref _mc4662[487], g_4665, GetC(par_4657, "firstChild", ref _ic4661[2195]));
}
InvokeC(g_4665, "appendChild", ref _mc4662[488], GetC(t_4651, "p", ref _ic4661[2196]));
} else {
if (Truthy(((!SEq(GetC(par_4657, "firstChild", ref _ic4661[2197]), GetC(GetC(t_4651, "p", ref _ic4661[2198]), "parentNode", ref _ic4661[2199])) ? V.True : V.False) is var _t4666 && !Truthy(_t4666) ? _t4666 : GetC(GetC(t_4651, "p", ref _ic4661[2200]), "parentNode", ref _ic4661[2201])))) {
InvokeC(par_4657, "insertBefore", ref _mc4662[489], GetC(GetC(t_4651, "p", ref _ic4661[2202]), "parentNode", ref _ic4661[2203]), GetC(par_4657, "firstChild", ref _ic4661[2204]));
}
}
if (SEqS(GetC(GetC(GetC(t_4651, "p", ref _ic4661[2205]), "style", ref _ic4661[2206]), "display", ref _ic4661[2207]), "none")) {
SetC(GetC(GetC(t_4651, "p", ref _ic4661[2208]), "style", ref _ic4661[2209]), "display", ((V)("")), ref _ic4661[2210]);
}
d_4658 = (InvokeC(e_4653, "getAttribute", ref _mc4662[490], ((V)("d"))) is var _t4667 && Truthy(_t4667) ? _t4667 : ((V)("")));
if (!SEq(GetC(t_4651, "d", ref _ic4661[2211]), d_4658)) {
SetC(t_4651, "d", d_4658, ref _ic4661[2212]);
InvokeC(GetC(t_4651, "p", ref _ic4661[2213]), "setAttribute", ref _mc4662[491], ((V)("d")), d_4658);
}
w_4659 = H397(ToNum(Add(sw_4655, ((V)(((2D * ToNum(lw_4594)) / ToNum(GetC(t_4651, "sc", ref _ic4661[2214]))))))));
if (!SEqN(GetC(t_4651, "w", ref _ic4661[2215]), w_4659)) {
SetC(t_4651, "w", ((V)(w_4659)), ref _ic4661[2216]);
InvokeC(GetC(t_4651, "p", ref _ic4661[2217]), "setAttribute", ref _mc4662[492], ((V)("stroke-width")), ((V)(w_4659)));
}
if (!SEq(GetC(t_4651, "o", ref _ic4661[2218]), op_4656)) {
SetC(t_4651, "o", op_4656, ref _ic4661[2219]);
if (op_4656.IsNullish) {
InvokeC(GetC(t_4651, "p", ref _ic4661[2220]), "removeAttribute", ref _mc4662[493], ((V)("opacity")));
} else {
InvokeC(GetC(t_4651, "p", ref _ic4661[2221]), "setAttribute", ref _mc4662[494], ((V)("opacity")), op_4656);
}
}
tr_4660 = InvokeC(e_4653, "getAttribute", ref _mc4662[495], ((V)("transform")));
if (!SEq(GetC(t_4651, "tr", ref _ic4661[2222]), tr_4660)) {
SetC(t_4651, "tr", tr_4660, ref _ic4661[2223]);
if (tr_4660.IsNullish) {
InvokeC(GetC(t_4651, "p", ref _ic4661[2224]), "removeAttribute", ref _mc4662[496], ((V)("transform")));
} else {
InvokeC(GetC(t_4651, "p", ref _ic4661[2225]), "setAttribute", ref _mc4662[497], ((V)("transform")), tr_4660);
}
}
return default;
}, 1, "", true));
if (Truthy(((GetC(I_4592, "olLate", ref _ic4595[2227]) is var _t4669 && !Truthy(_t4669) ? _t4669 : GetLen(GetC(I_4592, "olLate", ref _ic4595[2228]))) is var _t4670 && !Truthy(_t4670) ? _t4670 : (((IncM(I_4592, "olN", 1D, true) % 20D) == 0D) ? V.True : V.False)))) {
V root_4671 = default;
V seen_4672 = default;
root_4671 = (GetC(I_4592, "root", ref _ic4595[2229]) is var _t4673 && Truthy(_t4673) ? _t4673 : GetC(I_4592, "art", ref _ic4595[2230]));
seen_4672 = InvokeC(GetC(I_4592, "olLate", ref _ic4595[2237]), "some", ref _mc4620[499], Fn((V _arrowThis4681, int _argc4674, V e_4680, V _a4677, V _a4678, V _a4679, V[] _rest4675) => {
IC[] _ic4684 = _ic;
V a_4682 = default;
double op_4683 = 0;
if (!(Truthy(GetC(e_4680, "isConnected", ref _ic4684[2231])))) {
return (false ? V.True : V.False);
}
a_4682 = e_4680;
op_4683 = 1D;
while (Truthy(((a_4682 is var _t4685 && !Truthy(_t4685) ? _t4685 : (!SEq(a_4682, root_4671) ? V.True : V.False)) is var _t4686 && !Truthy(_t4686) ? _t4686 : (SEqN(GetC(a_4682, "nodeType", ref _ic4684[2232]), 1D) ? V.True : V.False)))) {
V s2_4687 = default;
s2_4687 = Call(GV("getComputedStyle", ref _ic4684[2233]), V.Undef, a_4682);
if (SEqS(GetC(s2_4687, "display", ref _ic4684[2234]), "none")) {
return (false ? V.True : V.False);
}
op_4683 = (op_4683 * ToNum(GetC(s2_4687, "opacity", ref _ic4684[2235])));
a_4682 = GetC(a_4682, "parentNode", ref _ic4684[2236]);
}
return ((op_4683 >= 0.6) ? V.True : V.False);
return default;
}, 1, "", true));
if (Truthy(seen_4672)) {
V r_4688 = default;
r_4688 = Call(outlineEls_89, V.Undef, I_4592);
if (Truthy(r_4688)) {
V have_4689 = default;
V tb_4690 = default;
have_4689 = New(GV("Set", ref _ic4595[2240]), InvokeC(GetC(I_4592, "olEls", ref _ic4595[2239]), "map", ref _mc4620[500], Fn((V _arrowThis4698, int _argc4691, V o_4697, V _a4694, V _a4695, V _a4696, V[] _rest4692) => {
IC[] _ic4699 = _ic;
return GetC(o_4697, "e", ref _ic4699[2238]);
}, 1, "", true)));
tb_4690 = New(GV("Set", ref _ic4595[2243]), InvokeC((GetC(I_4592, "olTubes", ref _ic4595[2242]) is var _t4709 && Truthy(_t4709) ? _t4709 : Arr()), "map", ref _mc4620[501], Fn((V _arrowThis4707, int _argc4700, V t_4706, V _a4703, V _a4704, V _a4705, V[] _rest4701) => {
IC[] _ic4708 = _ic;
return GetC(t_4706, "e", ref _ic4708[2241]);
}, 1, "", true)));
InvokeC(GetC(r_4688, "out", ref _ic4595[2246]), "forEach", ref _mc4620[504], Fn((V _arrowThis4717, int _argc4710, V o_4716, V _a4713, V _a4714, V _a4715, V[] _rest4711) => {
MC[] _mc4719 = _mc;
IC[] _ic4718 = _ic;
if (!(Truthy(InvokeC(have_4689, "has", ref _mc4719[502], GetC(o_4716, "e", ref _ic4718[2244]))))) {
PushC(GetC(I_4592, "olEls", ref _ic4718[2245]), ref _mc4719[503], o_4716);
}
return default;
}, 1, "", true));
InvokeC(GetC(r_4688, "tubes", ref _ic4595[2249]), "forEach", ref _mc4620[507], Fn((V _arrowThis4727, int _argc4720, V t_4726, V _a4723, V _a4724, V _a4725, V[] _rest4721) => {
MC[] _mc4729 = _mc;
IC[] _ic4728 = _ic;
if (!(Truthy(InvokeC(tb_4690, "has", ref _mc4729[505], GetC(t_4726, "e", ref _ic4728[2247]))))) {
PushC(GetC(I_4592, "olTubes", ref _ic4728[2248]), ref _mc4729[506], t_4726);
}
return default;
}, 1, "", true));
SetC(I_4592, "olLate", InvokeC(GetC(I_4592, "olLate", ref _ic4595[2251]), "filter", ref _mc4620[509], Fn((V _arrowThis4737, int _argc4730, V e_4736, V _a4733, V _a4734, V _a4735, V[] _rest4731) => {
MC[] _mc4739 = _mc;
IC[] _ic4738 = _ic;
return (GeN(InvokeC(GetC(r_4688, "late", ref _ic4738[2250]), "indexOf", ref _mc4739[508], e_4736), 0D) ? V.True : V.False);
}, 1, "", true)), ref _ic4595[2252]);
Call(outline_91, V.Undef, I_4592);
}
}
}
return default;
}, 1, "outlineTick", false);
setLight_93 = Fn((V _self4740, int _argc4741, V I_4747, V L_4748, V _a4745, V _a4746, V[] _rest4742) => {
MC[] _mc4766 = _mc;
IC[] _ic4764 = _ic;
V svg_4749 = default;
V u_4750 = default;
V NS_4751 = default;
V df_4752 = default;
V mkL_4753 = default;
V T_4754 = default;
V tintOn_4755 = default;
V st_4756 = default;
V ac_4757 = default;
V rc_4758 = default;
V sh_4759 = default;
V mix_4760 = default;
V d_4761 = default;
V n_4762 = default;
V oc_4763 = default;
if (_self4740.IsNullish) _self4740 = GlobalV;
svg_4749 = (GetC(I_4747, "root", ref _ic4764[2253]) is var _t4765 && !Truthy(_t4765) ? _t4765 : GetC(GetC(I_4747, "root", ref _ic4764[2254]), "ownerSVGElement", ref _ic4764[2255]));
if (!(Truthy(svg_4749))) {
return default;
}
u_4750 = GetC(I_4747, "u", ref _ic4764[2256]);
NS_4751 = ((V)("http://www.w3.org/2000/svg"));
df_4752 = InvokeC(svg_4749, "querySelector", ref _mc4766[510], ((V)("defs")));
mkL_4753 = Fn((V _arrowThis4776, int _argc4767, V tag_4773, V at_4774, V par_4775, V _a4772, V[] _rest4768) => {
MC[] _mc4779 = _mc;
IC[] _ic4778 = _ic;
V e_4777 = default;
e_4777 = InvokeC(GV("document", ref _ic4778[2257]), "createElementNS", ref _mc4779[511], NS_4751, tag_4773);
InvokeC(Object_keys(at_4774), "forEach", ref _mc4779[513], Fn((V _arrowThis4787, int _argc4780, V k_4786, V _a4783, V _a4784, V _a4785, V[] _rest4781) => {
MC[] _mc4788 = _mc;
return InvokeC(e_4777, "setAttribute", ref _mc4788[512], k_4786, GetK(at_4774, k_4786));
}, 1, "", true));
if (Truthy(par_4775)) {
InvokeC(par_4775, "appendChild", ref _mc4779[514], e_4777);
}
return e_4777;
return default;
}, 3, "", true);
if (!(Truthy(GetC(I_4747, "lt", ref _ic4764[2258])))) {
V R_4789 = default;
V gm_4790 = default;
V tint_4791 = default;
V cast_4792 = default;
V part_4793 = default;
V E0_4794 = default;
V tailOL_4795 = default;
V wg0_4796 = default;
V whOL_4797 = default;
V WHISK_4798 = default;
if (!(Truthy(L_4748))) {
return default;
}
InvokeC(Object_keys(GetC(I_4747, "pg", ref _ic4764[2261])), "forEach", ref _mc4766[515], Fn((V _arrowThis4806, int _argc4799, V k_4805, V _a4802, V _a4803, V _a4804, V[] _rest4800) => {
IC[] _ic4807 = _ic;
SetC(GetK(GetC(I_4747, "pg", ref _ic4807[2259]), k_4805), "id", ((V)(JsStrBuf.Begin().S("pg").V(k_4805).V(u_4750).End())), ref _ic4807[2260]);
return default;
}, 1, "", true));
InvokeC(df_4752, "insertAdjacentHTML", ref _mc4766[518], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"lm").V(u_4750).S("\" maskUnits=\"userSpaceOnUse\" x=\"-12\" y=\"-25\" width=\"124\" height=\"128\" style=\"mask-type:alpha\">").V(InvokeC(InvokeC(Object_keys(GetC(I_4747, "pg", ref _ic4764[2262])), "map", ref _mc4766[516], Fn((V _arrowThis4815, int _argc4808, V k_4814, V _a4811, V _a4812, V _a4813, V[] _rest4809) => {
return ((V)(JsStrBuf.Begin().S("<use href=\"#pg").V(k_4814).V(u_4750).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc4766[517], ((V)("")))).S("</mask>").S("<linearGradient id=\"la").V(u_4750).S("\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" x2=\"0\"><stop offset=\"0\"/><stop offset=\"1\"/></linearGradient>").S("<radialGradient id=\"lhg").V(u_4750).S("\" r=\"0.42\"><stop offset=\"0\"/><stop offset=\"1\"/></radialGradient>").S("<radialGradient id=\"lc").V(u_4750).S("\"><stop offset=\"0\" stop-opacity=\"1\"/><stop offset=\"0.45\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-opacity=\"0\"/></radialGradient>").End())));
R_4789 = Lit(ref _sh[39], _ln[39], ((V)((-12D))), ((V)((-25D))), ((V)(124D)), ((V)(128D)));
gm_4790 = Call(mkL_4753, V.Undef, ((V)("g")), Lit(ref _sh[40], _ln[40], ((V)(JsStrBuf.Begin().S("url(#lm").V(u_4750).S(")").End())), ((V)(1D))));
SetC(GetC(gm_4790, "style", ref _ic4764[2263]), "mixBlendMode", ((V)("multiply")), ref _ic4764[2264]);
tint_4791 = Call(mkL_4753, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[41], _ln[41], ((V)("#ffffff"))), R_4789), gm_4790);
Call(mkL_4753, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[42], _ln[42], ((V)(JsStrBuf.Begin().S("url(#la").V(u_4750).S(")").End()))), R_4789), gm_4790);
cast_4792 = Call(mkL_4753, V.Undef, ((V)("ellipse")), Lit(ref _sh[43], _ln[43], ((V)(JsStrBuf.Begin().S("url(#lc").V(u_4750).S(")").End())), ((V)(1D))));
InvokeC(GetC(GetC(I_4747, "shadow", ref _ic4764[2266]), "parentNode", ref _ic4764[2267]), "insertBefore", ref _mc4766[519], cast_4792, GetC(I_4747, "shadow", ref _ic4764[2265]));
part_4793 = NewObj(0).V;
InvokeC(LPARTS_71, "forEach", ref _mc4766[531], Fn((V _arrowThis4829, int _argc4816, V _a4818, V _a4819, V _a4820, V _a4821, V[] _rest4817) => {
MC[] _mc4836 = _mc;
IC[] _ic4835 = _ic;
V src_4830 = default;
V g_4831 = default;
V tube_4832 = default;
V P_4833 = default;
V mA_4834 = default;
V k_4824 = default;
V size_4826 = default;
V mode_4828 = default;
{ V _t4822 = ListOf(_a4818);
{ V _t4823 = GetIdx(_t4822, 0D);
k_4824 = _t4823; }
{ V _t4825 = GetIdx(_t4822, 1D);
size_4826 = _t4825; }
{ V _t4827 = GetIdx(_t4822, 2D);
mode_4828 = _t4827; }
}
src_4830 = Call(lightSrc_84, V.Undef, I_4747, k_4824);
if ((!(Truthy(src_4830)) || !(Truthy(GetK(GetC(I_4747, "pg", ref _ic4835[2268]), k_4824))))) {
return default;
}
g_4831 = Call(mkL_4753, V.Undef, ((V)("g")), Lit(ref _sh[44], _ln[44], ((V)("none")), ((V)(1D))));
tube_4832 = (SEqS(mode_4828, "tube") ? V.True : V.False);
if (Truthy(tube_4832)) {
InvokeC(df_4752, "insertAdjacentHTML", ref _mc4836[520], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"ltc").V(k_4824).V(u_4750).S("\" clipPathUnits=\"userSpaceOnUse\"><path clip-rule=\"evenodd\"/></clipPath>").End())));
} else {
InvokeC(df_4752, "insertAdjacentHTML", ref _mc4836[521], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"lsg").V(k_4824).V(u_4750).S("\" r=\"0.78\"><stop offset=\"0.42\"/><stop offset=\"0.72\"/><stop offset=\"0.9\"/><stop offset=\"1\"/></radialGradient>").End())));
}
P_4833 = Lit(ref _sh[48], _ln[48], k_4824, size_4826, src_4830, g_4831, tube_4832, Arr(), Call(rgbOf_78, V.Undef, src_4830), (Truthy(tube_4832) ? V.Null : InvokeC(df_4752, "querySelector", ref _mc4836[522], ((V)(JsStrBuf.Begin().S("#lsg").V(k_4824).V(u_4750).End())))), Call(mkL_4753, V.Undef, ((V)("path")), (Truthy(tube_4832) ? Lit(ref _sh[45], _ln[45], ((V)(JsStrBuf.Begin().S("url(#ltc").V(k_4824).V(u_4750).S(")").End()))) : Lit(ref _sh[46], _ln[46], ((V)(JsStrBuf.Begin().S("url(#lsg").V(k_4824).V(u_4750).S(")").End())))), g_4831), (Truthy(tube_4832) ? V.Null : Call(mkL_4753, V.Undef, ((V)("path")), Lit(ref _sh[47], _ln[47], ((V)(JsStrBuf.Begin().S("url(#lhg").V(u_4750).S(")").End()))), g_4831)), (Truthy(tube_4832) ? InvokeC(df_4752, "querySelector", ref _mc4836[523], ((V)(JsStrBuf.Begin().S("#ltc").V(k_4824).V(u_4750).S(" path").End()))) : V.Null));
InvokeC((GetK(LOCC_72, k_4824) is var _t4853 && Truthy(_t4853) ? _t4853 : Arr()), "forEach", ref _mc4836[527], Fn((V _arrowThis4848, int _argc4837, V _a4839, V _a4840, V _a4841, V _a4842, V[] _rest4838) => {
MC[] _mc4851 = _mc;
IC[] _ic4852 = _ic;
V os_4849 = default;
V id_4850 = default;
V o_4845 = default;
V w_4847 = default;
{ V _t4843 = ListOf(_a4839);
{ V _t4844 = GetIdx(_t4843, 0D);
o_4845 = _t4844; }
{ V _t4846 = GetIdx(_t4843, 1D);
w_4847 = _t4846; }
}
os_4849 = Call(lightSrc_84, V.Undef, I_4747, o_4845);
if (!(Truthy(os_4849))) {
return default;
}
id_4850 = ((V)(JsStrBuf.Begin().S("lo").V(k_4824).V(o_4845).V(u_4750).End()));
InvokeC(df_4752, "insertAdjacentHTML", ref _mc4851[524], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"").V(id_4850).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
PushC(GetC(P_4833, "occ", ref _ic4852[2269]), ref _mc4851[526], Lit(ref _sh[50], _ln[50], o_4845, w_4847, os_4849, InvokeC(df_4752, "querySelector", ref _mc4851[525], ((V)(JsStrBuf.Begin().S("#").V(id_4850).S(" path").End()))), Call(mkL_4753, V.Undef, ((V)("path")), Lit(ref _sh[49], _ln[49], ((V)(JsStrBuf.Begin().S("url(#").V(id_4850).S(")").End()))), g_4831)));
return default;
}, 1, "", true));
mA_4834 = InvokeC(GetK(GetC(I_4747, "pg", ref _ic4835[2270]), k_4824), "getAttribute", ref _mc4836[528], ((V)("mask")));
if (Truthy(mA_4834)) {
InvokeC(g_4831, "setAttribute", ref _mc4836[529], ((V)("mask")), mA_4834);
}
SetK(part_4793, k_4824, P_4833);
InvokeC(GetK(GetC(I_4747, "pg", ref _ic4835[2271]), k_4824), "after", ref _mc4836[530], g_4831);
return default;
}, 1, "", true));
E0_4794 = (GetC(I_4747, "E", ref _ic4764[2272]) is var _t4854 && Truthy(_t4854) ? _t4854 : NewObj(0).V);
tailOL_4795 = V.Null;
if (Truthy(((GetC(E0_4794, "tail", ref _ic4764[2273]) is var _t4855 && !Truthy(_t4855) ? _t4855 : (!(Truthy(GetC(E0_4794, "tailF", ref _ic4764[2274]))) ? V.True : V.False)) is var _t4856 && !Truthy(_t4856) ? _t4856 : (!(Truthy(GetC(part_4793, "tail", ref _ic4764[2275]))) ? V.True : V.False)))) {
V g_4857 = default;
V mp_4858 = default;
V tc_4859 = default;
InvokeC(df_4752, "insertAdjacentHTML", ref _mc4766[532], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"ltm").V(u_4750).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"none\" stroke=\"#fff\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path fill=\"none\" stroke=\"#000\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></mask>").End())));
g_4857 = Call(mkL_4753, V.Undef, ((V)("g")), Lit(ref _sh[51], _ln[51], ((V)("none")), ((V)(1D))));
mp_4858 = InvokeC(df_4752, "querySelectorAll", ref _mc4766[533], ((V)(JsStrBuf.Begin().S("#ltm").V(u_4750).S(" path").End())));
tc_4859 = Arr(((V)(200D)), ((V)(140D)), ((V)(100D)));
try {
tc_4859 = (Call(rgbP_77, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic4764[2278]), V.Undef, GetC(E0_4794, "tail", ref _ic4764[2277])), "stroke", ref _ic4764[2279])) is var _t4860 && Truthy(_t4860) ? _t4860 : tc_4859);
} catch (System.Exception _ex4861) {
V x_4862 = default;
x_4862 = Caught(_ex4861);

}
SetC(part_4793, "tail", Lit(ref _sh[53], _ln[53], ((V)("tail")), ((V)(16D)), GetC(E0_4794, "tail", ref _ic4764[2280]), g_4857, Arr(), (true ? V.True : V.False), tc_4859, Call(mkL_4753, V.Undef, ((V)("path")), Lit(ref _sh[52], _ln[52], ((V)("none")), ((V)("round")), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#ltm").V(u_4750).S(")").End()))), g_4857), GetI(mp_4858, 0), GetI(mp_4858, 1)), ref _ic4764[2281]);
InvokeC(GetC(GetC(I_4747, "pg", ref _ic4764[2282]), "tail", ref _ic4764[2283]), "after", ref _mc4766[534], g_4857);
}
wg0_4796 = ((GetC(E0_4794, "wh", ref _ic4764[2284]) is var _t4863 && !Truthy(_t4863) ? _t4863 : GetI(GetC(E0_4794, "wh", ref _ic4764[2285]), 0)) is var _t4864 && !Truthy(_t4864) ? _t4864 : GetC(GetI(GetC(E0_4794, "wh", ref _ic4764[2286]), 0), "parentNode", ref _ic4764[2287]));
whOL_4797 = V.Null;
WHISK_4798 = (false ? V.True : V.False);
if (Truthy(((WHISK_4798 is var _t4865 && !Truthy(_t4865) ? _t4865 : wg0_4796) is var _t4867 && !Truthy(_t4867) ? _t4867 : (!SEqS((InvokeC(wg0_4796, "getAttribute", ref _mc4766[535], ((V)("stroke"))) is var _t4866 && Truthy(_t4866) ? _t4866 : ((V)("none"))), "none") ? V.True : V.False)))) {
V g_4868 = default;
g_4868 = Call(mkL_4753, V.Undef, ((V)("g")), Lit(ref _sh[54], _ln[54], ((V)("none")), ((V)("round")), ((V)("round")), ((V)("none")), ((V)(1D))));
InvokeC(wg0_4796, "before", ref _mc4766[536], g_4868);
whOL_4797 = Lit(ref _sh[55], _ln[55], g_4868, wg0_4796, InvokeC(wg0_4796, "getAttribute", ref _mc4766[537], ((V)("stroke"))), (((V)(ToNum(InvokeC(wg0_4796, "getAttribute", ref _mc4766[538], ((V)("stroke-width")))))) is var _t4869 && Truthy(_t4869) ? _t4869 : ((V)(0.9))), InvokeC(GetC(E0_4794, "wh", ref _ic4764[2288]), "map", ref _mc4766[539], Fn((V _arrowThis4876, int _argc4870, V _a4872, V _a4873, V _a4874, V _a4875, V[] _rest4871) => {
return Call(mkL_4753, V.Undef, ((V)("path")), NewObj(0).V, g_4868);
}, 0, "", true)));
}
InvokeC(GetC(I_4747, "root", ref _ic4764[2289]), "appendChild", ref _mc4766[540], gm_4790);
SetC(I_4747, "lt", Lit(ref _sh[56], _ln[56], gm_4790, tint_4791, cast_4792, part_4793, tailOL_4795, whOL_4797, InvokeC(df_4752, "querySelector", ref _mc4766[541], ((V)(JsStrBuf.Begin().S("#la").V(u_4750).End()))), InvokeC(df_4752, "querySelector", ref _mc4766[542], ((V)(JsStrBuf.Begin().S("#lhg").V(u_4750).End())))), ref _ic4764[2290]);
}
T_4754 = GetC(I_4747, "lt", ref _ic4764[2291]);
SetC(T_4754, "L", (L_4748 is var _t4877 && Truthy(_t4877) ? _t4877 : V.Null), ref _ic4764[2292]);
InvokeC(InvokeC(Arr(GetC(T_4754, "cast", ref _ic4764[2297])), "concat", ref _mc4766[544], InvokeC(Object_values(GetC(T_4754, "part", ref _ic4764[2296])), "map", ref _mc4766[543], Fn((V _arrowThis4894, int _argc4887, V P_4893, V _a4890, V _a4891, V _a4892, V[] _rest4888) => {
IC[] _ic4895 = _ic;
return GetC(P_4893, "g", ref _ic4895[2295]);
}, 1, "", true))), "forEach", ref _mc4766[545], Fn((V _arrowThis4885, int _argc4878, V e_4884, V _a4881, V _a4882, V _a4883, V[] _rest4879) => {
IC[] _ic4886 = _ic;
SetC(GetC(e_4884, "style", ref _ic4886[2293]), "display", ((V)((Truthy(L_4748) ? "" : "none"))), ref _ic4886[2294]);
return default;
}, 1, "", true));
InvokeC(GetC(I_4747, "shadow", ref _ic4764[2300]), "setAttribute", ref _mc4766[546], ((V)("fill")), (Truthy((L_4748 is var _t4896 && !Truthy(_t4896) ? _t4896 : GetC(L_4748, "castC", ref _ic4764[2299]))) ? GetC(L_4748, "castC", ref _ic4764[2298]) : ((V)("#6a1b9a"))));
if (!(Truthy(L_4748))) {
SetC(GetC(GetC(T_4754, "gm", ref _ic4764[2301]), "style", ref _ic4764[2302]), "display", ((V)("none")), ref _ic4764[2303]);
if (Truthy(GetC(T_4754, "tailOL", ref _ic4764[2304]))) {
SetC(GetC(GetC(T_4754, "tailOL", ref _ic4764[2305]), "style", ref _ic4764[2306]), "display", ((V)("none")), ref _ic4764[2307]);
}
if (Truthy(GetC(T_4754, "whOL", ref _ic4764[2308]))) {
SetC(GetC(GetC(GetC(T_4754, "whOL", ref _ic4764[2309]), "g", ref _ic4764[2310]), "style", ref _ic4764[2311]), "display", ((V)("none")), ref _ic4764[2312]);
InvokeC(GetC(GetC(T_4754, "whOL", ref _ic4764[2315]), "wg", ref _ic4764[2316]), "setAttribute", ref _mc4766[547], ((V)("stroke")), GetC(GetC(T_4754, "whOL", ref _ic4764[2313]), "c0", ref _ic4764[2314]));
}
return default;
}
tintOn_4755 = ((!(!(Truthy((GetC(L_4748, "tint", ref _ic4764[2317]) is var _t4897 && !Truthy(_t4897) ? _t4897 : (!(Truthy(InvokeC(NewRegExp(RX6, "^#f{6}$", "i"), "test", ref _mc4766[548], GetC(L_4748, "tint", ref _ic4764[2318])))) ? V.True : V.False))))) || GtN((GetC(L_4748, "ao", ref _ic4764[2319]) is var _t4898 && Truthy(_t4898) ? _t4898 : ((V)(0D))), 0D)) ? V.True : V.False);
SetC(GetC(GetC(T_4754, "gm", ref _ic4764[2320]), "style", ref _ic4764[2321]), "display", ((V)((Truthy(tintOn_4755) ? "" : "none"))), ref _ic4764[2322]);
st_4756 = Fn((V _arrowThis4907, int _argc4899, V g_4905, V cols_4906, V _a4903, V _a4904, V[] _rest4900) => {
MC[] _mc4919 = _mc;
IC[] _ic4918 = _ic;
return InvokeC(new ArrBuilder().Spread(GetC(g_4905, "children", ref _ic4918[2323])).V, "forEach", ref _mc4919[551], Fn((V _arrowThis4916, int _argc4908, V s_4914, V i_4915, V _a4912, V _a4913, V[] _rest4909) => {
MC[] _mc4917 = _mc;
InvokeC(s_4914, "setAttribute", ref _mc4917[549], ((V)("stop-color")), GetI(GetK(cols_4906, i_4915), 0));
InvokeC(s_4914, "setAttribute", ref _mc4917[550], ((V)("stop-opacity")), GetI(GetK(cols_4906, i_4915), 1));
return default;
}, 2, "", true));
}, 2, "", true);
ac_4757 = ((GetC(L_4748, "aoC", ref _ic4764[2324]) is var _t4920 && Truthy(_t4920) ? _t4920 : GetC(L_4748, "shC", ref _ic4764[2325])) is var _t4921 && Truthy(_t4921) ? _t4921 : ((V)("#5a2a48")));
rc_4758 = (GetC(L_4748, "rimC", ref _ic4764[2326]) is var _t4922 && Truthy(_t4922) ? _t4922 : ((V)("#fff3d2")));
sh_4759 = (GetC(L_4748, "sh", ref _ic4764[2328]).IsNullish ? ((V)(0.4)) : GetC(L_4748, "sh", ref _ic4764[2327]));
mix_4760 = (GetC(L_4748, "shMix", ref _ic4764[2330]).IsNullish ? ((V)(1D)) : GetC(L_4748, "shMix", ref _ic4764[2329]));
Call(st_4756, V.Undef, GetC(T_4754, "ga", ref _ic4764[2331]), Arr(Arr(ac_4757, ((V)(0D))), Arr(ac_4757, (GetC(L_4748, "ao", ref _ic4764[2332]) is var _t4923 && Truthy(_t4923) ? _t4923 : ((V)(0D))))));
InvokeC(GetC(T_4754, "tint", ref _ic4764[2334]), "setAttribute", ref _mc4766[552], ((V)("fill")), (GetC(L_4748, "tint", ref _ic4764[2333]) is var _t4924 && Truthy(_t4924) ? _t4924 : ((V)("#ffffff"))));
Call(st_4756, V.Undef, GetC(T_4754, "ghi", ref _ic4764[2335]), Arr(Arr(rc_4758, (GetC(L_4748, "rim", ref _ic4764[2336]) is var _t4925 && Truthy(_t4925) ? _t4925 : ((V)(0D)))), Arr(rc_4758, ((V)(0D)))));
InvokeC(new ArrBuilder().Spread(GetC(InvokeC(GetC(GetC(T_4754, "cast", ref _ic4764[2338]), "ownerSVGElement", ref _ic4764[2339]), "querySelector", ref _mc4766[554], ((V)(JsStrBuf.Begin().S("#lc").V(u_4750).End()))), "children", ref _ic4764[2340])).V, "forEach", ref _mc4766[555], Fn((V _arrowThis4933, int _argc4926, V s_4932, V _a4929, V _a4930, V _a4931, V[] _rest4927) => {
MC[] _mc4936 = _mc;
IC[] _ic4934 = _ic;
return InvokeC(s_4932, "setAttribute", ref _mc4936[553], ((V)("stop-color")), (GetC(L_4748, "castC", ref _ic4934[2337]) is var _t4935 && Truthy(_t4935) ? _t4935 : ((V)("#2a1a30"))));
}, 1, "", true));
d_4761 = (GetC(L_4748, "dir", ref _ic4764[2341]) is var _t4937 && Truthy(_t4937) ? _t4937 : Arr(((V)(0.7)), ((V)(0.6))));
n_4762 = (((V)(Hypot(ToNum(GetI(d_4761, 0)), ToNum(GetI(d_4761, 1))))) is var _t4938 && Truthy(_t4938) ? _t4938 : ((V)(1D)));
SetC(T_4754, "dx", ((V)((ToNum(GetI(d_4761, 0)) / ToNum(n_4762)))), ref _ic4764[2342]);
SetC(T_4754, "dy", ((V)((ToNum(GetI(d_4761, 1)) / ToNum(n_4762)))), ref _ic4764[2343]);
InvokeC(GetC(T_4754, "ghi", ref _ic4764[2345]), "setAttribute", ref _mc4766[556], ((V)("cx")), ((V)(H397((0.5 - (0.24 * ToNum(GetC(T_4754, "dx", ref _ic4764[2344]))))))));
InvokeC(GetC(T_4754, "ghi", ref _ic4764[2347]), "setAttribute", ref _mc4766[557], ((V)("cy")), ((V)(H397((0.42 - (0.24 * ToNum(GetC(T_4754, "dy", ref _ic4764[2346]))))))));
InvokeC(Object_values(GetC(T_4754, "part", ref _ic4764[2366])), "forEach", ref _mc4766[564], Fn((V _arrowThis4946, int _argc4939, V P_4945, V _a4942, V _a4943, V _a4944, V[] _rest4940) => {
MC[] _mc4949 = _mc;
IC[] _ic4948 = _ic;
V sc_4947 = default;
SetC(P_4945, "sc", (Truthy(GetC(L_4748, "shC", ref _ic4948[2351])) ? Call(mixHex_83, V.Undef, Call(shadeOf_82, V.Undef, GetC(P_4945, "col", ref _ic4948[2348])), GetC(L_4748, "shC", ref _ic4948[2349]), mix_4760) : Call(shadeOf_82, V.Undef, GetC(P_4945, "col", ref _ic4948[2350]))), ref _ic4948[2352]);
sc_4947 = GetC(P_4945, "sc", ref _ic4948[2353]);
if (Truthy(GetC(P_4945, "gs", ref _ic4948[2354]))) {
Call(st_4756, V.Undef, GetC(P_4945, "gs", ref _ic4948[2355]), Arr(Arr(sc_4947, ((V)(0D))), Arr(sc_4947, ((V)((ToNum(sh_4759) * 0.42)))), Arr(sc_4947, ((V)((ToNum(sh_4759) * 0.85)))), Arr(sc_4947, sh_4759)));
InvokeC(GetC(P_4945, "gs", ref _ic4948[2357]), "setAttribute", ref _mc4949[558], ((V)("cx")), ((V)(H397((0.5 - (0.2 * ToNum(GetC(T_4754, "dx", ref _ic4948[2356]))))))));
InvokeC(GetC(P_4945, "gs", ref _ic4948[2359]), "setAttribute", ref _mc4949[559], ((V)("cy")), ((V)(H397((0.5 - (0.2 * ToNum(GetC(T_4754, "dy", ref _ic4948[2358]))))))));
}
if (Truthy(GetC(P_4945, "tube", ref _ic4948[2360]))) {
InvokeC(GetC(P_4945, "sh", ref _ic4948[2361]), "setAttribute", ref _mc4949[560], ((V)("fill")), sc_4947);
InvokeC(GetC(P_4945, "sh", ref _ic4948[2362]), "setAttribute", ref _mc4949[561], ((V)("opacity")), ((V)(H397((ToNum(sh_4759) * 0.8)))));
}
if (Truthy(GetC(P_4945, "st", ref _ic4948[2363]))) {
InvokeC(GetC(P_4945, "sh", ref _ic4948[2364]), "setAttribute", ref _mc4949[562], ((V)("stroke")), sc_4947);
InvokeC(GetC(P_4945, "sh", ref _ic4948[2365]), "setAttribute", ref _mc4949[563], ((V)("opacity")), ((V)(H397((ToNum(sh_4759) * 0.8)))));
}
return default;
}, 1, "", true));
oc_4763 = (GetC(L_4748, "occ", ref _ic4764[2368]).IsNullish ? sh_4759 : GetC(L_4748, "occ", ref _ic4764[2367]));
InvokeC(Object_values(GetC(T_4754, "part", ref _ic4764[2374])), "forEach", ref _mc4766[568], Fn((V _arrowThis4957, int _argc4950, V P_4956, V _a4953, V _a4954, V _a4955, V[] _rest4951) => {
MC[] _mc4969 = _mc;
IC[] _ic4968 = _ic;
return InvokeC(GetC(P_4956, "occ", ref _ic4968[2373]), "forEach", ref _mc4969[567], Fn((V _arrowThis4965, int _argc4958, V O_4964, V _a4961, V _a4962, V _a4963, V[] _rest4959) => {
MC[] _mc4967 = _mc;
IC[] _ic4966 = _ic;
InvokeC(GetC(O_4964, "e", ref _ic4966[2370]), "setAttribute", ref _mc4967[565], ((V)("fill")), GetC(P_4956, "sc", ref _ic4966[2369]));
InvokeC(GetC(O_4964, "e", ref _ic4966[2372]), "setAttribute", ref _mc4967[566], ((V)("opacity")), ((V)(H397(Min(0.9, ((ToNum(oc_4763) * ToNum(GetC(O_4964, "w", ref _ic4966[2371]))) * 1.3))))));
return default;
}, 1, "", true));
}, 1, "", true));
SetC(T_4754, "lw", (GetC(L_4748, "line", ref _ic4764[2375]) is var _t4970 && Truthy(_t4970) ? _t4970 : ((V)(0D))), ref _ic4764[2376]);
SetC(T_4754, "dirty", ((V)(1D)), ref _ic4764[2377]);
if (Truthy(GetC(T_4754, "whOL", ref _ic4764[2378]))) {
V W_4971 = default;
W_4971 = GetC(T_4754, "whOL", ref _ic4764[2379]);
SetC(GetC(GetC(W_4971, "g", ref _ic4764[2381]), "style", ref _ic4764[2382]), "display", ((V)((Truthy(GetC(T_4754, "lw", ref _ic4764[2380])) ? "" : "none"))), ref _ic4764[2383]);
InvokeC(GetC(W_4971, "wg", ref _ic4764[2387]), "setAttribute", ref _mc4766[569], ((V)("stroke")), (Truthy(GetC(T_4754, "lw", ref _ic4764[2386])) ? Call(mixHex_83, V.Undef, GetC(W_4971, "c0", ref _ic4764[2384]), ((V)("#ffffff")), ((V)(0.5))) : GetC(W_4971, "c0", ref _ic4764[2385])));
InvokeC(GetC(W_4971, "g", ref _ic4764[2393]), "setAttribute", ref _mc4766[570], ((V)("stroke")), (GetC(L_4748, "lineC", ref _ic4764[2388]) is var _t4974 && Truthy(_t4974) ? _t4974 : Call(lineOf_81, V.Undef, Call(rgbOf_78, V.Undef, ((GetC(I_4747, "E", ref _ic4764[2389]) is var _t4972 && !Truthy(_t4972) ? _t4972 : GetC(GetC(I_4747, "E", ref _ic4764[2390]), "skull", ref _ic4764[2391])) is var _t4973 && Truthy(_t4973) ? _t4973 : GetC(I_4747, "root", ref _ic4764[2392]))))));
InvokeC(GetC(W_4971, "g", ref _ic4764[2396]), "setAttribute", ref _mc4766[571], ((V)("stroke-width")), ((V)(H397(ToNum(Add(GetC(W_4971, "w0", ref _ic4764[2394]), ((V)((2D * Min(0.32, (ToNum(GetC(T_4754, "lw", ref _ic4764[2395])) * 0.3)))))))))));
InvokeC(GetC(W_4971, "ps", ref _ic4764[2399]), "forEach", ref _mc4766[572], Fn((V _arrowThis4982, int _argc4975, V q_4981, V _a4978, V _a4979, V _a4980, V[] _rest4976) => {
IC[] _ic4983 = _ic;
SetC(q_4981, "_d", V.Null, ref _ic4983[2397]);
SetC(q_4981, "_o", V.Null, ref _ic4983[2398]);
return default;
}, 1, "", true));
}
return default;
}, 2, "setLight", false);
litTick_94 = Fn((V _self4984, int _argc4985, V I_4991, V P_4992, V G_4993, V sq_4994, V[] _rest4986) => {
MC[] _mc5068 = _mc;
IC[] _ic5004 = _ic;
V T_4996 = default;
V L_4997 = default;
V S_4998 = default;
V cx_4999 = default;
V dx_5000 = default;
V dy_5001 = default;
double len_5002 = 0;
double off_5003 = 0;
V gl_4995 = default;
if (_self4984.IsNullish) _self4984 = GlobalV;
gl_4995 = (_argc4985 > 4 ? _rest4986[0] : V.Undef);
T_4996 = GetC(I_4991, "lt", ref _ic5004[2400]);
L_4997 = (T_4996 is var _t5005 && !Truthy(_t5005) ? _t5005 : GetC(T_4996, "L", ref _ic5004[2401]));
if (!(Truthy(L_4997))) {
return default;
}
S_4998 = Fn((V _arrowThis5015, int _argc5006, V e_5012, V a_5013, V v_5014, V _a5011, V[] _rest5007) => {
MC[] _mc5016 = _mc;
return InvokeC(e_5012, "setAttribute", ref _mc5016[573], a_5013, ((V)(H397(ToNum(v_5014)))));
}, 3, "", true);
cx_4999 = Add(Add(((V)(50D)), GetC(P_4992, "x", ref _ic5004[2402])), ((V)((ToNum(GetC(P_4992, "lean", ref _ic5004[2403])) * 0.1))));
dx_5000 = GetC(T_4996, "dx", ref _ic5004[2404]);
dy_5001 = GetC(T_4996, "dy", ref _ic5004[2405]);
if (!SEqS(GetC(GetC(GetC(T_4996, "gm", ref _ic5004[2406]), "style", ref _ic5004[2407]), "display", ref _ic5004[2408]), "none")) {
Call(S_4998, V.Undef, GetC(T_4996, "ga", ref _ic5004[2409]), ((V)("y1")), ((V)(((ToNum(G_4993) - 19D) - (ToNum(gl_4995) * 0.6)))));
Call(S_4998, V.Undef, GetC(T_4996, "ga", ref _ic5004[2410]), ((V)("y2")), ((V)((ToNum(Add(G_4993, ((V)(1D)))) - (ToNum(gl_4995) * 0.6)))));
}
InvokeC(Object_values(GetC(T_4996, "part", ref _ic5004[2497])), "forEach", ref _mc5068[599], Fn((V _arrowThis5024, int _argc5017, V Q_5023, V _a5020, V _a5021, V _a5022, V[] _rest5018) => {
MC[] _mc5033 = _mc;
IC[] _ic5032 = _ic;
V dd_5025 = default;
V vis_5026 = default;
V O_5027 = default;
V po_5028 = default;
V so_5029 = default;
double op_5030 = 0;
V fr_5031 = default;
dd_5025 = (InvokeC(GetC(Q_5023, "src", ref _ic5032[2411]), "getAttribute", ref _mc5033[574], ((V)("d"))) is var _t5034 && Truthy(_t5034) ? _t5034 : ((V)("")));
vis_5026 = ((dd_5025 is var _t5035 && !Truthy(_t5035) ? _t5035 : (!SEqS(GetC(GetC(GetC(Q_5023, "src", ref _ic5032[2412]), "style", ref _ic5032[2413]), "display", ref _ic5032[2414]), "none") ? V.True : V.False)) is var _t5036 && !Truthy(_t5036) ? _t5036 : (!SEqS(InvokeC(GetC(Q_5023, "src", ref _ic5032[2415]), "getAttribute", ref _mc5033[575], ((V)("opacity"))), "0") ? V.True : V.False));
O_5027 = (Truthy((GetC(Q_5023, "st", ref _ic5032[2417]) is var _t5037 && !Truthy(_t5037) ? _t5037 : GetC(T_4996, "lw", ref _ic5032[2418]))) ? GetC(T_4996, "tailOL", ref _ic5032[2416]) : V.Null);
if (!(Truthy(vis_5026))) {
if (!SEqS(GetC(GetC(GetC(Q_5023, "g", ref _ic5032[2419]), "style", ref _ic5032[2420]), "display", ref _ic5032[2421]), "none")) {
SetC(GetC(GetC(Q_5023, "g", ref _ic5032[2422]), "style", ref _ic5032[2423]), "display", ((V)("none")), ref _ic5032[2424]);
}
if (Truthy(O_5027)) {
SetC(GetC(O_5027, "style", ref _ic5032[2425]), "display", ((V)("none")), ref _ic5032[2426]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(Q_5023, "g", ref _ic5032[2427]), "style", ref _ic5032[2428]), "display", ref _ic5032[2429]), "none")) {
SetC(GetC(GetC(Q_5023, "g", ref _ic5032[2430]), "style", ref _ic5032[2431]), "display", ((V)("")), ref _ic5032[2432]);
}
if (!SEq(GetC(GetC(Q_5023, "g", ref _ic5032[2433]), "previousSibling", ref _ic5032[2434]), GetK(GetC(I_4991, "pg", ref _ic5032[2435]), GetC(Q_5023, "k", ref _ic5032[2436])))) {
InvokeC(GetK(GetC(I_4991, "pg", ref _ic5032[2438]), GetC(Q_5023, "k", ref _ic5032[2439])), "after", ref _mc5033[576], GetC(Q_5023, "g", ref _ic5032[2437]));
}
po_5028 = InvokeC(GetK(GetC(I_4991, "pg", ref _ic5032[2440]), GetC(Q_5023, "k", ref _ic5032[2441])), "getAttribute", ref _mc5033[577], ((V)("opacity")));
so_5029 = InvokeC(GetC(Q_5023, "src", ref _ic5032[2442]), "getAttribute", ref _mc5033[578], ((V)("opacity")));
op_5030 = ((po_5028.IsNullish ? 1D : ToNum(po_5028)) * (so_5029.IsNullish ? 1D : ToNum(so_5029)));
InvokeC(GetC(Q_5023, "g", ref _ic5032[2443]), "setAttribute", ref _mc5033[579], ((V)("opacity")), ((V)(H397(op_5030))));
if (Truthy(GetC(Q_5023, "st", ref _ic5032[2444]))) {
V tw_5038 = default;
V key_5039 = default;
double sw_5040 = 0;
double w_5041 = 0;
if (Truthy(O_5027)) {
if (SEqS(GetC(GetC(O_5027, "style", ref _ic5032[2445]), "display", ref _ic5032[2446]), "none")) {
SetC(GetC(O_5027, "style", ref _ic5032[2447]), "display", ((V)("")), ref _ic5032[2448]);
}
if (!SEq(GetC(O_5027, "nextSibling", ref _ic5032[2449]), GetC(GetC(I_4991, "pg", ref _ic5032[2450]), "tail", ref _ic5032[2451]))) {
InvokeC(GetC(GetC(I_4991, "pg", ref _ic5032[2452]), "tail", ref _ic5032[2453]), "before", ref _mc5033[580], O_5027);
}
InvokeC(O_5027, "setAttribute", ref _mc5033[581], ((V)("opacity")), ((V)(H397(op_5030))));
}
tw_5038 = (((V)(ToNum(InvokeC(GetC(Q_5023, "src", ref _ic5032[2454]), "getAttribute", ref _mc5033[582], ((V)("stroke-width")))))) is var _t5042 && Truthy(_t5042) ? _t5042 : ((V)(7D)));
key_5039 = Add(Add(dd_5025, tw_5038), GetC(T_4996, "lw", ref _ic5032[2455]));
if ((SEq(GetC(Q_5023, "d", ref _ic5032[2456]), key_5039) && !(Truthy(GetC(T_4996, "dirty", ref _ic5032[2457]))))) {
return default;
}
SetC(Q_5023, "d", key_5039, ref _ic5032[2458]);
sw_5040 = H397(ToNum(tw_5038));
w_5041 = (ToNum(tw_5038) * 0.36);
InvokeC(Arr(GetC(Q_5023, "sh", ref _ic5032[2459]), GetC(Q_5023, "mw", ref _ic5032[2460]), GetC(Q_5023, "mb", ref _ic5032[2461])), "forEach", ref _mc5033[585], Fn((V _arrowThis5050, int _argc5043, V e_5049, V _a5046, V _a5047, V _a5048, V[] _rest5044) => {
MC[] _mc5051 = _mc;
InvokeC(e_5049, "setAttribute", ref _mc5051[583], ((V)("d")), dd_5025);
InvokeC(e_5049, "setAttribute", ref _mc5051[584], ((V)("stroke-width")), ((V)(sw_5040)));
return default;
}, 1, "", true));
InvokeC(GetC(Q_5023, "mb", ref _ic5032[2462]), "setAttribute", ref _mc5033[586], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H397(((-ToNum(dx_5000)) * w_5041))).S(" ").N(H397(((-ToNum(dy_5001)) * w_5041))).S(")").End())));
if (Truthy(O_5027)) {
InvokeC(O_5027, "setAttribute", ref _mc5033[587], ((V)("d")), dd_5025);
InvokeC(O_5027, "setAttribute", ref _mc5033[588], ((V)("stroke-width")), ((V)(H397(ToNum(Add(tw_5038, ((V)((2D * ToNum(GetC(T_4996, "lw", ref _ic5032[2463])))))))))));
}
return default;
}
if (Truthy(((!SEq(GetC(Q_5023, "d", ref _ic5032[2464]), dd_5025) ? V.True : V.False) is var _t5052 && Truthy(_t5052) ? _t5052 : GetC(T_4996, "dirty", ref _ic5032[2465])))) {
SetC(Q_5023, "d", dd_5025, ref _ic5032[2466]);
InvokeC(GetC(Q_5023, "sh", ref _ic5032[2467]), "setAttribute", ref _mc5033[589], ((V)("d")), dd_5025);
if (Truthy(GetC(Q_5023, "hi", ref _ic5032[2468]))) {
InvokeC(GetC(Q_5023, "hi", ref _ic5032[2469]), "setAttribute", ref _mc5033[590], ((V)("d")), dd_5025);
}
if (Truthy(GetC(Q_5023, "tc", ref _ic5032[2470]))) {
double w_5053 = 0;
w_5053 = (ToNum(GetC(Q_5023, "size", ref _ic5032[2471])) * 0.22);
InvokeC(GetC(Q_5023, "tc", ref _ic5032[2472]), "setAttribute", ref _mc5033[591], ((V)("d")), Add(LRECT_73, dd_5025));
InvokeC(GetC(Q_5023, "tc", ref _ic5032[2473]), "setAttribute", ref _mc5033[592], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H397(((-ToNum(dx_5000)) * w_5053))).S(" ").N(H397(((-ToNum(dy_5001)) * w_5053))).S(")").End())));
}
}
fr_5031 = ((SEqS(GetI(GetC(Q_5023, "k", ref _ic5032[2474]), 0), "f") && !(!(NumTruthy(((double)(ToInt32(ToNum(InvokeC(GetC(GetC(I_4991, "pg", ref _ic5032[2477]), "body", ref _ic5032[2478]), "compareDocumentPosition", ref _mc5033[593], GetK(GetC(I_4991, "pg", ref _ic5032[2475]), GetC(Q_5023, "k", ref _ic5032[2476]))))) & ToInt32(4D))))))) ? V.True : V.False);
InvokeC(GetC(Q_5023, "occ", ref _ic5032[2496]), "forEach", ref _mc5033[598], Fn((V _arrowThis5061, int _argc5054, V O_5060, V _a5057, V _a5058, V _a5059, V[] _rest5055) => {
MC[] _mc5066 = _mc;
IC[] _ic5064 = _ic;
V od_5062 = default;
double k_5063 = 0;
if (SEqS(GetC(O_5060, "o", ref _ic5064[2479]), "body")) {
V dp_5065 = default;
dp_5065 = ((V)((Truthy(fr_5031) ? "none" : "")));
if (!SEq(GetC(GetC(GetC(O_5060, "e", ref _ic5064[2480]), "style", ref _ic5064[2481]), "display", ref _ic5064[2482]), dp_5065)) {
SetC(GetC(GetC(O_5060, "e", ref _ic5064[2483]), "style", ref _ic5064[2484]), "display", dp_5065, ref _ic5064[2485]);
}
}
od_5062 = (InvokeC(GetC(O_5060, "src", ref _ic5064[2486]), "getAttribute", ref _mc5066[594], ((V)("d"))) is var _t5067 && Truthy(_t5067) ? _t5067 : ((V)("")));
if (((SEq(GetC(O_5060, "d", ref _ic5064[2487]), od_5062) && SEq(GetC(O_5060, "dd", ref _ic5064[2488]), dd_5025)) && !(Truthy(GetC(T_4996, "dirty", ref _ic5064[2489]))))) {
return default;
}
SetC(O_5060, "d", od_5062, ref _ic5064[2490]);
SetC(O_5060, "dd", dd_5025, ref _ic5064[2491]);
InvokeC(GetC(O_5060, "e", ref _ic5064[2492]), "setAttribute", ref _mc5066[595], ((V)("d")), dd_5025);
InvokeC(GetC(O_5060, "c", ref _ic5064[2493]), "setAttribute", ref _mc5066[596], ((V)("d")), od_5062);
k_5063 = (SEqS(GetC(O_5060, "o", ref _ic5064[2494]), "body") ? 1.6 : 1D);
InvokeC(GetC(O_5060, "c", ref _ic5064[2495]), "setAttribute", ref _mc5066[597], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H397(((ToNum(dx_5000) * 2.2) * k_5063))).S(" ").N(H397(((2.6 + (Max(0D, ToNum(dy_5001)) * 1.8)) * k_5063))).S(")").End())));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
SetC(T_4996, "dirty", ((V)(0D)), ref _ic5004[2498]);
if (Truthy((GetC(T_4996, "whOL", ref _ic5004[2499]) is var _t5069 && !Truthy(_t5069) ? _t5069 : GetC(T_4996, "lw", ref _ic5004[2500])))) {
InvokeC(GetC(GetC(I_4991, "E", ref _ic5004[2507]), "wh", ref _ic5004[2508]), "forEach", ref _mc5068[604], Fn((V _arrowThis5078, int _argc5070, V w_5076, V i_5077, V _a5074, V _a5075, V[] _rest5071) => {
MC[] _mc5083 = _mc;
IC[] _ic5082 = _ic;
V q_5079 = default;
V d_5080 = default;
V o_5081 = default;
q_5079 = GetK(GetC(GetC(T_4996, "whOL", ref _ic5082[2501]), "ps", ref _ic5082[2502]), i_5077);
if (!(Truthy(q_5079))) {
return default;
}
d_5080 = (InvokeC(w_5076, "getAttribute", ref _mc5083[600], ((V)("d"))) is var _t5084 && Truthy(_t5084) ? _t5084 : ((V)("")));
o_5081 = InvokeC(w_5076, "getAttribute", ref _mc5083[601], ((V)("opacity")));
if (!SEq(GetC(q_5079, "_d", ref _ic5082[2503]), d_5080)) {
SetC(q_5079, "_d", d_5080, ref _ic5082[2504]);
InvokeC(q_5079, "setAttribute", ref _mc5083[602], ((V)("d")), d_5080);
}
if (!SEq(GetC(q_5079, "_o", ref _ic5082[2505]), o_5081)) {
SetC(q_5079, "_o", o_5081, ref _ic5082[2506]);
if (!o_5081.IsNullish) {
InvokeC(q_5079, "setAttribute", ref _mc5083[603], ((V)("opacity")), ((V)(H397(Min(1D, (ToNum(o_5081) / 0.8))))));
}
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(I_4991, "faceW", ref _ic5004[2509]))) {
InvokeC((GetC(GetC(I_4991, "E", ref _ic5004[2522]), "eyes", ref _ic5004[2523]) is var _t5101 && Truthy(_t5101) ? _t5101 : Arr()), "forEach", ref _mc5068[611], Fn((V _arrowThis5092, int _argc5085, V o_5091, V _a5088, V _a5089, V _a5090, V[] _rest5086) => {
MC[] _mc5098 = _mc;
IC[] _ic5097 = _ic;
V ed_5093 = default;
V sw_5094 = default;
double w_5095 = 0;
V op_5096 = default;
if (!(Truthy(GetC(o_5091, "ring", ref _ic5097[2510])))) {
return default;
}
ed_5093 = (InvokeC(GetC(o_5091, "e", ref _ic5097[2511]), "getAttribute", ref _mc5098[605], ((V)("d"))) is var _t5099 && Truthy(_t5099) ? _t5099 : ((V)("")));
sw_5094 = (((V)(ToNum(InvokeC(GetC(o_5091, "e", ref _ic5097[2512]), "getAttribute", ref _mc5098[606], ((V)("stroke-width")))))) is var _t5100 && Truthy(_t5100) ? _t5100 : ((V)(0D)));
w_5095 = H397(ToNum(Add(sw_5094, ((V)((ToNum(GetC(I_4991, "faceW", ref _ic5097[2513])) * 1.7))))));
op_5096 = InvokeC(GetC(o_5091, "e", ref _ic5097[2514]), "getAttribute", ref _mc5098[607], ((V)("opacity")));
if (!SEq(GetC(o_5091, "ringD", ref _ic5097[2515]), ed_5093)) {
SetC(o_5091, "ringD", ed_5093, ref _ic5097[2516]);
InvokeC(GetC(o_5091, "ring", ref _ic5097[2517]), "setAttribute", ref _mc5098[608], ((V)("d")), ed_5093);
}
if (!SEqN(GetC(o_5091, "ringW", ref _ic5097[2518]), w_5095)) {
SetC(o_5091, "ringW", ((V)(w_5095)), ref _ic5097[2519]);
InvokeC(GetC(o_5091, "ring", ref _ic5097[2520]), "setAttribute", ref _mc5098[609], ((V)("stroke-width")), ((V)(w_5095)));
}
if (!op_5096.IsNullish) {
InvokeC(GetC(o_5091, "ring", ref _ic5097[2521]), "setAttribute", ref _mc5098[610], ((V)("opacity")), op_5096);
}
return default;
}, 1, "", true));
}
len_5002 = (ToNum((GetC(L_4997, "castLen", ref _ic5004[2524]) is var _t5102 && Truthy(_t5102) ? _t5102 : ((V)(16D)))) * (1D - Min(1D, (ToNum(gl_4995) / 60D))));
off_5003 = ((ToNum(dx_5000) * len_5002) * 0.55);
Call(S_4998, V.Undef, GetC(T_4996, "cast", ref _ic5004[2525]), ((V)("cx")), Add(cx_4999, ((V)(off_5003))));
Call(S_4998, V.Undef, GetC(T_4996, "cast", ref _ic5004[2526]), ((V)("cy")), Add(Add(G_4993, ((V)(0.8))), ((V)((System.Math.Abs(ToNum(dy_5001)) * 0.6)))));
Call(S_4998, V.Undef, GetC(T_4996, "cast", ref _ic5004[2527]), ((V)("rx")), ((V)(((27D * (1D + (ToNum(sq_4994) * 0.45))) + (System.Math.Abs(off_5003) * 0.8)))));
Call(S_4998, V.Undef, GetC(T_4996, "cast", ref _ic5004[2528]), ((V)("ry")), ((V)((6.2 * (1D - (ToNum(gl_4995) / 90D))))));
InvokeC(GetC(T_4996, "cast", ref _ic5004[2530]), "setAttribute", ref _mc5068[612], ((V)("opacity")), ((V)(H397((ToNum((GetC(L_4997, "cast", ref _ic5004[2529]) is var _t5103 && Truthy(_t5103) ? _t5103 : ((V)(0D)))) * Max(0D, (1D - (ToNum(gl_4995) / 45D))))))));
return default;
}, 5, "litTick", false);
mount_95 = Fn((V _self5104, int _argc5105, V host_5111, V key_5112, V opts_5113, V _a5110, V[] _rest5106) => {
MC[] _mc5128 = _mc;
IC[] _ic5123 = _ic;
V ak0_5114 = default;
V D_5115 = default;
V u_5116 = default;
V now_5117 = default;
V I_5118 = default;
V wrap_5119 = default;
V svg_5120 = default;
V loc_5121 = default;
V up_5122 = default;
if (_self5104.IsNullish) _self5104 = GlobalV;
ak0_5114 = key_5112;
key_5112 = ((GetC(GV("window", ref _ic5123[2531]), "SQ_ALIAS", ref _ic5123[2532]) is var _t5124 && !Truthy(_t5124) ? _t5124 : GetK(GetC(GV("window", ref _ic5123[2533]), "SQ_ALIAS", ref _ic5123[2534]), key_5112)) is var _t5125 && Truthy(_t5125) ? _t5125 : key_5112);
opts_5113 = (opts_5113 is var _t5126 && Truthy(_t5126) ? _t5126 : NewObj(0).V);
D_5115 = (GetK(DEFS_34, key_5112) is var _t5127 && Truthy(_t5127) ? _t5127 : GetC(DEFS_34, "mittens", ref _ic5123[2535]));
u_5116 = ((V)(JsStrBuf.Begin().S("rv").N(++UID_68).End()));
now_5117 = InvokeC(GV("performance", ref _ic5123[2536]), "now", ref _mc5128[613]);
I_5118 = NewObj(33).Put("D", D_5115).Put("lookM", (!GetC(opts_5113, "look", ref _ic5123[2538]).IsNullish ? ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(GetC(opts_5113, "look", ref _ic5123[2537]))) | ToInt32(0D))))))) : V.Null)).Put("onState", GetC(opts_5113, "onState", ref _ic5123[2539])).Put("cur", Lit(ref _sh[57], _ln[57], ((V)("idle")), now_5117)).Put("prev", V.Null).Put("shots", Arr()).Put("press", (false ? V.True : V.False)).Put("spinOff", ((V)(0D))).Put("ptr", V.Null).Put("gl", Arr(((V)(0D)), ((V)(0D)))).Put("glAt", Add(now_5117, ((V)(1200D)))).Put("blinkT", ((V)((-1000000000D)))).Put("blinkAt", Add(now_5117, ((V)(1500D)))).Put("dbl", (false ? V.True : V.False)).Put("hs", ((V)(0D))).Put("lastSpin", V.Null).Put("queue", Arr()).Put("ctr", NewObj(0).V).Put("ctT", NewObj(0).V).Put("emL", NewObj(0).V).Put("parts", Arr()).Put("fidgets", (!SEq(GetC(opts_5113, "fidgets", ref _ic5123[2540]), (false ? V.True : V.False)) ? V.True : V.False)).Put("ak", ak0_5114).Put("flw", New(Fol_20, ((V)(1D)), ((V)(8D)))).Put("fex", New(Fol_20, ((V)(0D)), ((V)(22D)))).Put("fey", New(Fol_20, ((V)(0D)), ((V)(22D)))).Put("fhx", New(Fol_20, ((V)(0D)), ((V)(6.5)))).Put("fhy", New(Fol_20, ((V)(0D)), ((V)(6.5)))).Put("fp", New(Fol_20, ((V)(0D)), ((V)(14D)))).Put("fs", New(Fol_20, ((V)(0D)), ((V)(18D)), ((V)(0.55)))).Put("fx", New(Fol_20, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fl", New(Fol_20, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fsp", New(Fol_20, ((V)(0D)), ((V)(7D)), ((V)(0.7)))).V;
wrap_5119 = InvokeC(GV("document", ref _ic5123[2541]), "createElement", ref _mc5128[614], ((V)("div")));
SetC(GetC(wrap_5119, "style", ref _ic5123[2542]), "cssText", ((V)("position:relative;width:100%;height:100%;touch-action:none;cursor:pointer;user-select:none;-webkit-user-select:none;will-change:opacity;")), ref _ic5123[2543]);
SetC(host_5111, "innerHTML", ((V)("")), ref _ic5123[2544]);
InvokeC(host_5111, "appendChild", ref _mc5128[615], wrap_5119);
svg_5120 = Call(mk_32, V.Undef, ((V)("svg")), Lit(ref _sh[58], _ln[58], ((V)("0 0 100 100")), ((V)("100%")), ((V)("100%"))));
SetC(GetC(svg_5120, "style", ref _ic5123[2545]), "cssText", ((V)("position:absolute;inset:0;overflow:visible;pointer-events:none;")), ref _ic5123[2546]);
InvokeC(wrap_5119, "appendChild", ref _mc5128[616], svg_5120);
if (Truthy(((!(Truthy(GetK(DEFS_34, key_5112))) ? V.True : V.False) is var _t5129 && !Truthy(_t5129) ? _t5129 : GetC(GV("window", ref _ic5123[2547]), "RiveGeneric", ref _ic5123[2548])))) {
SetC(I_5118, "generic", (true ? V.True : V.False), ref _ic5123[2549]);
SetC(I_5118, "key", key_5112, ref _ic5123[2550]);
SetC(I_5118, "u", u_5116, ref _ic5123[2551]);
InvokeC(GetC(GV("window", ref _ic5123[2552]), "RiveGeneric", ref _ic5123[2553]), "build", ref _mc5128[617], I_5118, svg_5120, key_5112, Lit(ref _sh[59], _ln[59], mk_32, ellS_22, toD_25, parsePath_21, ellAx_30, smoothD_26, SM_16, clamp_13, lerp_15, r2_14, ((V)(D2R_11)), ((V)(TAU_12)), Fol_20, earSec_31, flat_27, hull_28, closedD_29));
} else {
V g_5130 = default;
V FUR_5131 = default;
V CF_5132 = default;
V pg_5133 = default;
V E_5134 = default;
V face_5135 = default;
V wg_5136 = default;
V t0_5137 = default;
V t1_5138 = default;
V t2_5139 = default;
V t3_5140 = default;
V cub_5141 = default;
SetC(I_5118, "key", key_5112, ref _ic5123[2554]);
g_5130 = GetC(GetC(D_5115, "c", ref _ic5123[2555]), "g", ref _ic5123[2556]);
SetC(Call(mk_32, V.Undef, ((V)("defs")), NewObj(0).V, svg_5120), "innerHTML", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"g").V(u_5116).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(g_5130, 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(g_5130, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(g_5130, 2)).S("\"/></radialGradient>").S((Truthy(GetC(GetC(D_5115, "c", ref _ic5123[2563]), "ge", ref _ic5123[2564])) ? JsStrBuf.Begin().S("<radialGradient id=\"ge").V(u_5116).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(GetC(GetC(D_5115, "c", ref _ic5123[2557]), "ge", ref _ic5123[2558]), 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(GetC(GetC(D_5115, "c", ref _ic5123[2559]), "ge", ref _ic5123[2560]), 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(GetC(GetC(D_5115, "c", ref _ic5123[2561]), "ge", ref _ic5123[2562]), 2)).S("\"/></radialGradient>").End() : "")).S("<radialGradient id=\"ey").V(u_5116).S("\" cx=\"35%\" cy=\"30%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#6b5470\"/><stop offset=\"1\" stop-color=\"#2a1a30\"/></radialGradient>").S("<filter id=\"ft").V(u_5116).S("\" x=\"-15%\" y=\"-15%\" width=\"130%\" height=\"130%\">").V(Call(fabricFx_9, V.Undef)).S("<feComposite in2=\"SourceGraphic\" operator=\"in\"/><feBlend in=\"SourceGraphic\" mode=\"multiply\"/></filter>").S("<clipPath id=\"fc").V(u_5116).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5128[618], Fn((V _arrowThis5149, int _argc5142, V i_5148, V _a5145, V _a5146, V _a5147, V[] _rest5143) => {
return ((V)(JsStrBuf.Begin().S("<clipPath id=\"fk").V(i_5148).V(u_5116).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ek").V(i_5148).V(u_5116).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End()));
}, 1, "", true)), "join", ref _mc5128[619], ((V)("")))).S("<clipPath id=\"ec0").V(u_5116).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ec1").V(u_5116).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())), ref _ic5123[2565]);
if (Truthy(((SEqS(key_5112, "mittens") ? V.True : V.False) is var _t5150 && !Truthy(_t5150) ? _t5150 : GetC(D_5115, "arms", ref _ic5123[2566])))) {
SetC(I_5118, "hkx", ((V)((System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_5115, "arms", ref _ic5123[2567]), 0), "e", ref _ic5123[2568]), 0)))) / 18D))), ref _ic5123[2569]);
}
if (Truthy((((((!SEqS(key_5112, "mittens") && !(Truthy(GetC(D_5115, "mittensFrame", ref _ic5123[2570])))) ? V.True : V.False) is var _t5151 && !Truthy(_t5151) ? _t5151 : GetC(D_5115, "mouth", ref _ic5123[2571])) is var _t5152 && !Truthy(_t5152) ? _t5152 : GetC(D_5115, "eyes", ref _ic5123[2572])) is var _t5153 && !Truthy(_t5153) ? _t5153 : GetC(D_5115, "arms", ref _ic5123[2573])))) {
double pawY_5154 = 0;
V pawX_5155 = default;
V MY_5156 = default;
V CY_5157 = default;
V pl_5158 = default;
double kx_5159 = 0;
double mxk_5160 = 0;
pawY_5154 = (ToNum(Add(GetI(GetC(GetI(GetC(D_5115, "arms", ref _ic5123[2574]), 0), "e", ref _ic5123[2575]), 1), GetI(GetC(GetI(GetC(D_5115, "arms", ref _ic5123[2576]), 1), "e", ref _ic5123[2577]), 1))) / 2D);
pawX_5155 = GetI(GetC(GetI(GetC(D_5115, "arms", ref _ic5123[2578]), 0), "e", ref _ic5123[2579]), 0);
MY_5156 = Arr(((V)(17D)), ((V)(47D)), ((V)(58D)), ((V)(76D)), ((V)(95.5)));
CY_5157 = InvokeC(Arr(GetC(D_5115, "top", ref _ic5123[2580]), GetI(GetI(GetC(D_5115, "eyes", ref _ic5123[2581]), 0), 1), GetI(GetC(D_5115, "mouth", ref _ic5123[2582]), 1), ((V)(pawY_5154)), GetC(D_5115, "G", ref _ic5123[2583])), "map", ref _mc5128[620], Fn((V _arrowThis5170, int _argc5161, V v_5167, V i_5168, V a2_5169, V _a5166, V[] _rest5162) => {
return (Truthy((i_5168 is var _t5171 && !Truthy(_t5171) ? _t5171 : (Le(v_5167, GetIdx(a2_5169, (ToNum(i_5168) - 1D))) ? V.True : V.False))) ? Add(GetIdx(a2_5169, (ToNum(i_5168) - 1D)), ((V)(1D))) : v_5167);
}, 3, "", true));
pl_5158 = Fn((V _arrowThis5181, int _argc5172, V A_5178, V B_5179, V v_5180, V _a5177, V[] _rest5173) => {
{
double i_5182 = 0;
i_5182 = 1D;
while (true) {
if (!(Lt(((V)(i_5182)), GetLen(A_5178)))) break;
if ((Le(v_5180, GetIdx(A_5178, i_5182)) || (i_5182 == (ToNum(GetLen(A_5178)) - 1D)))) {
return Add(GetIdx(B_5179, (i_5182 - 1D)), ((V)((((ToNum(v_5180) - ToNum(GetIdx(A_5178, (i_5182 - 1D)))) * (ToNum(GetIdx(B_5179, i_5182)) - ToNum(GetIdx(B_5179, (i_5182 - 1D))))) / (ToNum(GetIdx(A_5178, i_5182)) - ToNum(GetIdx(A_5178, (i_5182 - 1D))))))));
}
i_5182++;
}
}
return default;
}, 3, "", true);
kx_5159 = Max(0.5, (System.Math.Abs((50D - ToNum(pawX_5155))) / 18D));
mxk_5160 = ((System.Math.Abs((50D - ToNum(GetI(GetC(D_5115, "mouth", ref _ic5123[2584]), 0)))) < 1D) ? 1D : 1D);
SetC(I_5118, "mapHand", FnTup((V _arrowThis5192, int _argc5184, V inX_5190, V hy_5191, V _a5188, V _a5189, V[] _rest5185) => {
return new Tup(((V)((ToNum(inX_5190) * kx_5159))), ((V)((ToNum(Call(pl_5158, V.Undef, MY_5156, CY_5157, Add(((V)(76D)), hy_5191))) - pawY_5154))));
}, 2, "", true), ref _ic5123[2585]);
SetC(I_5118, "foodK", ((V)(Max(0.05, Min(1.5, ((pawY_5154 - ToNum(GetI(GetC(D_5115, "mouth", ref _ic5123[2586]), 1))) / 18D))))), ref _ic5123[2587]);
SetC(I_5118, "toM", FnTup((V _arrowThis5201, int _argc5193, V x_5199, V y_5200, V _a5197, V _a5198, V[] _rest5194) => {
IC[] _ic5202 = _ic;
return new Tup(((V)((50D + (((ToNum(x_5199) - ToNum(GetI(GetC(D_5115, "head", ref _ic5202[2588]), 0))) / ToNum(GetI(GetC(D_5115, "head", ref _ic5202[2589]), 2))) * 29D)))), Call(pl_5158, V.Undef, CY_5157, MY_5156, y_5200));
}, 2, "", true), ref _ic5123[2590]);
SetC(I_5118, "fromM", FnTup((V _arrowThis5211, int _argc5203, V x_5209, V y_5210, V _a5207, V _a5208, V[] _rest5204) => {
IC[] _ic5212 = _ic;
return new Tup(Add(GetI(GetC(D_5115, "head", ref _ic5212[2591]), 0), ((V)((((ToNum(x_5209) - 50D) / 29D) * ToNum(GetI(GetC(D_5115, "head", ref _ic5212[2592]), 2)))))), Call(pl_5158, V.Undef, MY_5156, CY_5157, y_5210));
}, 2, "", true), ref _ic5123[2593]);
}
FUR_5131 = ((V)(JsStrBuf.Begin().S("url(#g").V(u_5116).S(")").End()));
CF_5132 = Fn((V _arrowThis5220, int _argc5213, V f_5219, V _a5216, V _a5217, V _a5218, V[] _rest5214) => {
MC[] _mc5221 = _mc;
return (Truthy(f_5219) ? InvokeC(((V)(ToStrS(f_5219))), "replace", ref _mc5221[621], NewRegExp(RX7, "url\\(#([^)]+)\\)", ""), ((V)(JsStrBuf.Begin().S("url(#$1").V(u_5116).S(")").End()))) : FUR_5131);
}, 1, "", true);
InvokeC(InvokeC(svg_5120, "querySelector", ref _mc5128[622], ((V)("defs"))), "insertAdjacentHTML", ref _mc5128[623], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"phz").V(u_5116).S("\"><stop offset=\"0\" stop-color=\"#cbcac7\" stop-opacity=\"0.85\"/><stop offset=\"0.5\" stop-color=\"#d3d2cf\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#d9d8d5\" stop-opacity=\"0\"/></radialGradient>").End())));
if (Truthy(GetC(D_5115, "grads", ref _ic5123[2594]))) {
InvokeC(InvokeC(svg_5120, "querySelector", ref _mc5128[628], ((V)("defs"))), "insertAdjacentHTML", ref _mc5128[629], ((V)("beforeend")), InvokeC(InvokeC(Object_keys(GetC(D_5115, "grads", ref _ic5123[2596])), "map", ref _mc5128[626], Fn((V _arrowThis5229, int _argc5222, V id_5228, V _a5225, V _a5226, V _a5227, V[] _rest5223) => {
MC[] _mc5243 = _mc;
IC[] _ic5242 = _ic;
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_5228).V(u_5116).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\">").V(InvokeC(InvokeC(GetK(GetC(D_5115, "grads", ref _ic5242[2595]), id_5228), "map", ref _mc5243[624], Fn((V _arrowThis5241, int _argc5230, V _a5232, V _a5233, V _a5234, V _a5235, V[] _rest5231) => {
V o_5238 = default;
V c_5240 = default;
{ V _t5236 = ListOf(_a5232);
{ V _t5237 = GetIdx(_t5236, 0D);
o_5238 = _t5237; }
{ V _t5239 = GetIdx(_t5236, 1D);
c_5240 = _t5239; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5238).S("\" stop-color=\"").V(c_5240).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5243[625], ((V)("")))).S("</radialGradient>").End()));
}, 1, "", true)), "join", ref _mc5128[627], ((V)(""))));
}
if (Truthy((GetC(D_5115, "mane", ref _ic5123[2597]) is var _t5244 && !Truthy(_t5244) ? _t5244 : GetC(GetC(D_5115, "mane", ref _ic5123[2598]), "hog", ref _ic5123[2599])))) {
V gs_5245 = default;
gs_5245 = ((GetC(D_5115, "grads", ref _ic5123[2600]) is var _t5247 && !Truthy(_t5247) ? _t5247 : GetK(GetC(D_5115, "grads", ref _ic5123[2601]), GetI((InvokeC(((V)(ToStrS(GetC(GetC(D_5115, "mane", ref _ic5123[2602]), "fill", ref _ic5123[2603])))), "match", ref _mc5128[630], NewRegExp(RX7, "url\\(#([^)]+)\\)", "")) is var _t5246 && Truthy(_t5246) ? _t5246 : Arr()), 1))) is var _t5248 && Truthy(_t5248) ? _t5248 : Arr(Arr(((V)("0")), ((V)("#a8794e"))), Arr(((V)("1")), ((V)("#5a3a22")))));
InvokeC(InvokeC(svg_5120, "querySelector", ref _mc5128[633], ((V)("defs"))), "insertAdjacentHTML", ref _mc5128[634], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"hg").V(u_5116).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"40\" cy=\"38\" r=\"58\">").V(InvokeC(InvokeC(gs_5245, "map", ref _mc5128[631], Fn((V _arrowThis5260, int _argc5249, V _a5251, V _a5252, V _a5253, V _a5254, V[] _rest5250) => {
V o_5257 = default;
V c_5259 = default;
{ V _t5255 = ListOf(_a5251);
{ V _t5256 = GetIdx(_t5255, 0D);
o_5257 = _t5256; }
{ V _t5258 = GetIdx(_t5255, 1D);
c_5259 = _t5258; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5257).S("\" stop-color=\"").V(c_5259).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5128[632], ((V)("")))).S("</radialGradient>").End())));
}
SetC(I_5118, "shadow", Call(mk_32, V.Undef, ((V)("ellipse")), Lit(ref _sh[60], _ln[60], ((V)("#6a1b9a")), ((V)(0.2))), svg_5120), ref _ic5123[2604]);
SetC(I_5118, "root", Call(mk_32, V.Undef, ((V)("g")), Lit(ref _sh[61], _ln[61], ((V)(JsStrBuf.Begin().S("url(#ft").V(u_5116).S(")").End()))), svg_5120), ref _ic5123[2605]);
SetC(I_5118, "pg", NewObj(0).V, ref _ic5123[2606]);
SetC(I_5118, "u", u_5116, ref _ic5123[2607]);
InvokeC(Arr(((V)("mane")), ((V)("tail")), ((V)("footL")), ((V)("footR")), ((V)("body")), ((V)("coatB")), ((V)("earL")), ((V)("earR")), ((V)("head")), ((V)("maneF")), ((V)("collar")), ((V)("pup")), ((V)("prop")), ((V)("armL")), ((V)("armR"))), "forEach", ref _mc5128[635], Fn((V _arrowThis5268, int _argc5261, V k_5267, V _a5264, V _a5265, V _a5266, V[] _rest5262) => {
IC[] _ic5269 = _ic;
return SetK(GetC(I_5118, "pg", ref _ic5269[2609]), k_5267, Call(mk_32, V.Undef, ((V)("g")), NewObj(0).V, GetC(I_5118, "root", ref _ic5269[2608])));
}, 1, "", true));
pg_5133 = GetC(I_5118, "pg", ref _ic5123[2610]);
E_5134 = SetC(I_5118, "E", NewObj(0).V, ref _ic5123[2611]);
if (Truthy((GetC(D_5115, "collar", ref _ic5123[2612]) is var _t5270 && !Truthy(_t5270) ? _t5270 : GetC(GetC(D_5115, "collar", ref _ic5123[2613]), "ring", ref _ic5123[2614])))) {
V g_5271 = default;
V Q0_5272 = default;
V gb_5273 = default;
g_5271 = GetC(pg_5133, "collar", ref _ic5123[2615]);
InvokeC(InvokeC(svg_5120, "querySelector", ref _mc5128[636], ((V)("defs"))), "insertAdjacentHTML", ref _mc5128[637], ((V)("beforeend")), ((V)(JsStrBuf.Begin().V(Call(Fn((V _arrowThis5283, int _argc5276, V M_5282, V _a5279, V _a5280, V _a5281, V[] _rest5277) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tg").V(u_5116).S("\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(M_5282, 0)).S("\"/><stop offset=\"0.45\" stop-color=\"").V(GetI(M_5282, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(M_5282, 2)).S("\"/></radialGradient>").End()));
}, 1, "", true), V.Undef, ((GetC(D_5115, "tag", ref _ic5123[2616]) is var _t5274 && !Truthy(_t5274) ? _t5274 : GetC(GetC(D_5115, "tag", ref _ic5123[2617]), "metal", ref _ic5123[2618])) is var _t5275 && Truthy(_t5275) ? _t5275 : Arr(((V)("#fff7c4")), ((V)("#ffd84a")), ((V)("#c9921c")))))).S("<linearGradient id=\"bg").V(u_5116).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0a8\"/><stop offset=\"1\" stop-color=\"#c9921c\"/></linearGradient>").S("<filter id=\"csb").V(u_5116).S("\" x=\"-20%\" y=\"-50%\" width=\"140%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.7\"/></filter>").End())));
SetC(E_5134, "cr", Lit(ref _sh[75], _ln[75], Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[62], _ln[62], ((V)("none")), ((V)("#6a3d14")), ((V)(1.7)), ((V)(0.22)), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#csb").V(u_5116).S(")").End()))), g_5271), Array_from(Lit(ref _sh[63], _ln[63], ((V)(48D))), Fn((V _arrowThis5290, int _argc5284, V _a5286, V _a5287, V _a5288, V _a5289, V[] _rest5285) => {
return Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[64], _ln[64], ((V)(0.3)), ((V)("round"))), g_5271);
}, 0, "", true)), Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[65], _ln[65], ((V)("none")), GetC(GetC(GetC(D_5115, "collar", ref _ic5123[2619]), "ring", ref _ic5123[2620]), "light", ref _ic5123[2621]), ((V)(0.6)), ((V)("round")), ((V)(0.85))), g_5271), Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[66], _ln[66], ((V)("none")), GetC(GetC(GetC(D_5115, "collar", ref _ic5123[2622]), "ring", ref _ic5123[2623]), "dark", ref _ic5123[2624]), ((V)(0.55)), ((V)("round")), ((V)(0.7))), g_5271), Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[67], _ln[67], ((V)("none")), (GetC(GetC(GetC(D_5115, "collar", ref _ic5123[2625]), "ring", ref _ic5123[2626]), "stitch", ref _ic5123[2627]) is var _t5291 && Truthy(_t5291) ? _t5291 : ((V)("#ffd6df"))), ((V)(0.32)), ((V)("0.9 0.75")), ((V)("round")), ((V)(0.8))), g_5271), Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[68], _ln[68], ((V)(JsStrBuf.Begin().S("url(#bg").V(u_5116).S(")").End())), ((V)("#a8761a")), ((V)(0.35))), g_5271), Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[69], _ln[69], GetC(GetC(GetC(D_5115, "collar", ref _ic5123[2628]), "ring", ref _ic5123[2629]), "dark", ref _ic5123[2630])), g_5271), Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[70], _ln[70], ((V)("none")), ((V)("#c9921c")), ((V)(0.6)), ((V)("round"))), g_5271), Call(mk_32, V.Undef, ((V)("ellipse")), Lit(ref _sh[71], _ln[71], ((V)("none")), (((GetC(D_5115, "tag", ref _ic5123[2631]) is var _t5292 && !Truthy(_t5292) ? _t5292 : GetC(GetC(D_5115, "tag", ref _ic5123[2632]), "metal", ref _ic5123[2633])) is var _t5293 && !Truthy(_t5293) ? _t5293 : GetI(GetC(GetC(D_5115, "tag", ref _ic5123[2634]), "metal", ref _ic5123[2635]), 3)) is var _t5294 && Truthy(_t5294) ? _t5294 : ((V)("#c9921c"))), ((V)(0.55))), g_5271), Call(mk_32, V.Undef, ((V)("ellipse")), Lit(ref _sh[72], _ln[72], ((V)(JsStrBuf.Begin().S("url(#tg").V(u_5116).S(")").End())), (((GetC(D_5115, "tag", ref _ic5123[2636]) is var _t5295 && !Truthy(_t5295) ? _t5295 : GetC(GetC(D_5115, "tag", ref _ic5123[2637]), "metal", ref _ic5123[2638])) is var _t5296 && !Truthy(_t5296) ? _t5296 : GetI(GetC(GetC(D_5115, "tag", ref _ic5123[2639]), "metal", ref _ic5123[2640]), 3)) is var _t5297 && Truthy(_t5297) ? _t5297 : ((V)("#b07d14"))), ((V)(0.45))), g_5271), Call(mk_32, V.Undef, ((V)("ellipse")), Lit(ref _sh[73], _ln[73], ((V)("none")), (((GetC(D_5115, "tag", ref _ic5123[2641]) is var _t5298 && !Truthy(_t5298) ? _t5298 : GetC(GetC(D_5115, "tag", ref _ic5123[2642]), "metal", ref _ic5123[2643])) is var _t5299 && !Truthy(_t5299) ? _t5299 : GetI(GetC(GetC(D_5115, "tag", ref _ic5123[2644]), "metal", ref _ic5123[2645]), 2)) is var _t5300 && Truthy(_t5300) ? _t5300 : ((V)("#e8b52c"))), ((V)(0.35))), g_5271), Call(mk_32, V.Undef, ((V)("ellipse")), Lit(ref _sh[74], _ln[74], ((V)("#ffffff")), ((V)(0.75))), g_5271)), ref _ic5123[2646]);
InvokeC(InvokeC(svg_5120, "querySelector", ref _mc5128[638], ((V)("defs"))), "insertAdjacentHTML", ref _mc5128[639], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"cm").V(u_5116).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"#fff\"/><path fill=\"#fff\"/></mask>").End())));
Q0_5272 = GetC(E_5134, "cr", ref _ic5123[2647]);
gb_5273 = Call(mk_32, V.Undef, ((V)("g")), Lit(ref _sh[76], _ln[76], ((V)(JsStrBuf.Begin().S("url(#cm").V(u_5116).S(")").End()))), g_5271);
InvokeC(g_5271, "insertBefore", ref _mc5128[640], gb_5273, GetC(g_5271, "firstChild", ref _ic5123[2648]));
InvokeC(InvokeC(Arr(GetC(Q0_5272, "sh", ref _ic5123[2656])), "concat", ref _mc5128[642], GetC(Q0_5272, "segs", ref _ic5123[2649]), Arr(GetC(Q0_5272, "hl", ref _ic5123[2650]), GetC(Q0_5272, "lo", ref _ic5123[2651]), GetC(Q0_5272, "st", ref _ic5123[2652]), GetC(Q0_5272, "bk", ref _ic5123[2653]), GetC(Q0_5272, "bki", ref _ic5123[2654]), GetC(Q0_5272, "bkp", ref _ic5123[2655]))), "forEach", ref _mc5128[643], Fn((V _arrowThis5308, int _argc5301, V e_5307, V _a5304, V _a5305, V _a5306, V[] _rest5302) => {
MC[] _mc5309 = _mc;
return InvokeC(gb_5273, "appendChild", ref _mc5309[641], e_5307);
}, 1, "", true));
SetC(Q0_5272, "mk", new ArrBuilder().Spread(InvokeC(svg_5120, "querySelectorAll", ref _mc5128[644], ((V)(JsStrBuf.Begin().S("#cm").V(u_5116).S(" path").End())))).V, ref _ic5123[2657]);
} else {
if (Truthy(GetC(D_5115, "collar", ref _ic5123[2658]))) {
SetC(E_5134, "collar", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[77], _ln[77], GetC(GetC(D_5115, "collar", ref _ic5123[2659]), "fill", ref _ic5123[2660])), GetC(pg_5133, "collar", ref _ic5123[2661])), ref _ic5123[2662]);
SetC(E_5134, "tag", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[78], _ln[78], GetC(GetC(D_5115, "tag", ref _ic5123[2663]), "fill", ref _ic5123[2664]), ((V)("#ffffff")), ((V)(0.8))), GetC(pg_5133, "collar", ref _ic5123[2665])), ref _ic5123[2666]);
}
}
if (Truthy(GetC(D_5115, "tail3", ref _ic5123[2667]))) {
InvokeC(InvokeC(svg_5120, "querySelector", ref _mc5128[645], ((V)("defs"))), "insertAdjacentHTML", ref _mc5128[646], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tb").V(u_5116).S("\"><stop offset=\"0\" stop-color=\"").V((GetC(GetC(D_5115, "c", ref _ic5123[2668]), "tailB", ref _ic5123[2669]) is var _t5310 && Truthy(_t5310) ? _t5310 : ((V)("#eba264")))).S("\"/><stop offset=\"0.55\" stop-color=\"").V((GetC(GetC(D_5115, "c", ref _ic5123[2670]), "tailB", ref _ic5123[2671]) is var _t5311 && Truthy(_t5311) ? _t5311 : ((V)("#eba264")))).S("\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"").V((GetC(GetC(D_5115, "c", ref _ic5123[2672]), "tailB", ref _ic5123[2673]) is var _t5312 && Truthy(_t5312) ? _t5312 : ((V)("#eba264")))).S("\" stop-opacity=\"0\"/></radialGradient>").End())));
SetC(E_5134, "tailT", InvokeC(Arr(((V)(1.55)), ((V)(1.25))), "map", ref _mc5128[647], Fn((V _arrowThis5319, int _argc5313, V _a5315, V _a5316, V _a5317, V _a5318, V[] _rest5314) => {
IC[] _ic5320 = _ic;
return Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[79], _ln[79], ((V)("none")), GetC(GetC(D_5115, "c", ref _ic5320[2674]), "tail", ref _ic5320[2675]), ((V)("round")), ((V)("round"))), GetC(pg_5133, "tail", ref _ic5320[2676]));
}, 0, "", true)), ref _ic5123[2677]);
if (Truthy(GetC(D_5115, "tailTaper", ref _ic5123[2678]))) {
SetC(E_5134, "tailF", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[80], _ln[80], GetC(GetC(D_5115, "c", ref _ic5123[2679]), "tail", ref _ic5123[2680])), GetC(pg_5133, "tail", ref _ic5123[2681])), ref _ic5123[2682]);
InvokeC(InvokeC(svg_5120, "querySelector", ref _mc5128[648], ((V)("defs"))), "insertAdjacentHTML", ref _mc5128[649], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<filter id=\"tsb").V(u_5116).S("\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.9\"/></filter>").End())));
SetC(E_5134, "tailS", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[81], _ln[81], (GetC(D_5115, "tailShade", ref _ic5123[2683]) is var _t5321 && Truthy(_t5321) ? _t5321 : ((V)("#c9873f"))), ((V)(0.38)), ((V)(JsStrBuf.Begin().S("url(#tsb").V(u_5116).S(")").End())), ((V)(JsStrBuf.Begin().S("url(#tsc").V(u_5116).S(")").End()))), GetC(pg_5133, "tail", ref _ic5123[2684])), ref _ic5123[2685]);
InvokeC(InvokeC(svg_5120, "querySelector", ref _mc5128[650], ((V)("defs"))), "insertAdjacentHTML", ref _mc5128[651], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"tsc").V(u_5116).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
SetC(E_5134, "tailSC", InvokeC(svg_5120, "querySelector", ref _mc5128[652], ((V)(JsStrBuf.Begin().S("#tsc").V(u_5116).S(" path").End()))), ref _ic5123[2686]);
}
}
SetC(E_5134, "tail", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[82], _ln[82], ((V)("none")), GetC(GetC(D_5115, "c", ref _ic5123[2687]), "tail", ref _ic5123[2688]), ((V)(7D)), ((V)("round")), ((V)("round"))), GetC(pg_5133, "tail", ref _ic5123[2689])), ref _ic5123[2690]);
SetC(E_5134, "tailH", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], ((V)("none")), (GetC(GetC(D_5115, "c", ref _ic5123[2691]), "tailHL", ref _ic5123[2692]) is var _t5322 && Truthy(_t5322) ? _t5322 : ((V)("#ffd2a3"))), ((V)(2D)), ((V)("round")), ((V)(0.55))), GetC(pg_5133, "tail", ref _ic5123[2693])), ref _ic5123[2694]);
if (Truthy(GetC(D_5115, "tail3", ref _ic5123[2695]))) {
SetC(E_5134, "tailB", Call(mk_32, V.Undef, ((V)("ellipse")), Lit(ref _sh[84], _ln[84], ((V)(JsStrBuf.Begin().S("url(#tb").V(u_5116).S(")").End()))), GetC(pg_5133, "tail", ref _ic5123[2696])), ref _ic5123[2697]);
}
SetC(E_5134, "feet", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5128[654], Fn((V _arrowThis5330, int _argc5323, V i_5329, V _a5326, V _a5327, V _a5328, V[] _rest5324) => {
MC[] _mc5336 = _mc;
IC[] _ic5333 = _ic;
V p_5331 = default;
V lg_5332 = default;
p_5331 = GetK(pg_5133, ((V)((Truthy(i_5329) ? "footR" : "footL"))));
lg_5332 = (Truthy((GetC(D_5115, "web", ref _ic5333[2703]) is var _t5335 && !Truthy(_t5335) ? _t5335 : GetC(GetC(D_5115, "web", ref _ic5333[2704]), "leg", ref _ic5333[2705]))) ? Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[85], _ln[85], ((V)("none")), Call(CF_5132, V.Undef, (GetC(GetC(GetC(D_5115, "web", ref _ic5333[2698]), "leg", ref _ic5333[2699]), "fill", ref _ic5333[2700]) is var _t5334 && Truthy(_t5334) ? _t5334 : GetC(GetC(D_5115, "c", ref _ic5333[2701]), "foot", ref _ic5333[2702]))), ((V)("round"))), p_5331) : V.Null);
return Lit(ref _sh[88], _ln[88], lg_5332, Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[86], _ln[86], Call(CF_5132, V.Undef, GetC(GetC(D_5115, "c", ref _ic5333[2706]), "foot", ref _ic5333[2707]))), p_5331), Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[87], _ln[87], GetC(GetC(D_5115, "c", ref _ic5333[2708]), "pad", ref _ic5333[2709]), ((V)(0.9)), ((V)(JsStrBuf.Begin().S("url(#fk").V(i_5329).V(u_5116).S(")").End()))), p_5331), InvokeC(svg_5120, "querySelector", ref _mc5336[653], ((V)(JsStrBuf.Begin().S("#fk").V(i_5329).V(u_5116).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5123[2710]);
if (Truthy(GetC(D_5115, "mane", ref _ic5123[2711]))) {
V ma_5337 = default;
ma_5337 = Lit(ref _sh[89], _ln[89], Call(CF_5132, V.Undef, GetC(GetC(D_5115, "mane", ref _ic5123[2712]), "fill", ref _ic5123[2713])), (Truthy(GetC(GetC(D_5115, "mane", ref _ic5123[2716]), "stroke", ref _ic5123[2717])) ? Call(CF_5132, V.Undef, GetC(GetC(D_5115, "mane", ref _ic5123[2714]), "stroke", ref _ic5123[2715])) : ((V)("none"))), (GetC(GetC(D_5115, "mane", ref _ic5123[2718]), "sw", ref _ic5123[2719]) is var _t5338 && Truthy(_t5338) ? _t5338 : ((V)(0D))), ((V)("round")));
SetC(E_5134, "mane", Call(mk_32, V.Undef, ((V)("path")), ma_5337, GetC(pg_5133, "mane", ref _ic5123[2720])), ref _ic5123[2721]);
if (Truthy(GetC(GetC(D_5115, "mane", ref _ic5123[2722]), "spiky", ref _ic5123[2723]))) {
SetC(E_5134, "maneF", Call(mk_32, V.Undef, ((V)("path")), ma_5337, GetC(pg_5133, "maneF", ref _ic5123[2724])), ref _ic5123[2725]);
}
}
SetC(E_5134, "body", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[90], _ln[90], Call(CF_5132, V.Undef, GetC(GetC(D_5115, "c", ref _ic5123[2726]), "body", ref _ic5123[2727]))), GetC(pg_5133, "body", ref _ic5123[2728])), ref _ic5123[2729]);
if (Truthy(GetC(D_5115, "hideBody", ref _ic5123[2730]))) {
SetC(GetC(GetC(E_5134, "body", ref _ic5123[2731]), "style", ref _ic5123[2732]), "display", ((V)("none")), ref _ic5123[2733]);
}
if (Truthy((GetC(D_5115, "belly", ref _ic5123[2734]) is var _t5339 && Truthy(_t5339) ? _t5339 : GetC(D_5115, "bellyD", ref _ic5123[2735])))) {
SetC(E_5134, "belly", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[91], _ln[91], Call(CF_5132, V.Undef, (Truthy(GetC(D_5115, "bellyD", ref _ic5123[2739])) ? GetC(GetC(D_5115, "bellyD", ref _ic5123[2736]), "fill", ref _ic5123[2737]) : GetI(GetC(D_5115, "belly", ref _ic5123[2738]), 4)))), GetC(pg_5133, "body", ref _ic5123[2740])), ref _ic5123[2741]);
}
SetC(E_5134, "bodyG", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[92], _ln[92], ((V)("#93b84a")), ((V)(0D))), GetC(pg_5133, "body", ref _ic5123[2742])), ref _ic5123[2743]);
if (Truthy(GetC(D_5115, "neck3", ref _ic5123[2744]))) {
SetC(E_5134, "neck3", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[93], _ln[93], Call(CF_5132, V.Undef, (GetC(GetC(D_5115, "neck3", ref _ic5123[2745]), "fill", ref _ic5123[2746]) is var _t5340 && Truthy(_t5340) ? _t5340 : GetC(GetC(D_5115, "c", ref _ic5123[2747]), "body", ref _ic5123[2748])))), GetC(pg_5133, "body", ref _ic5123[2749])), ref _ic5123[2750]);
InvokeC(GetC(pg_5133, "body", ref _ic5123[2753]), "insertBefore", ref _mc5128[655], GetC(E_5134, "neck3", ref _ic5123[2751]), GetC(E_5134, "body", ref _ic5123[2752]));
}
if (Truthy(GetC(D_5115, "lumps", ref _ic5123[2754]))) {
SetC(E_5134, "lumps", InvokeC(GetC(D_5115, "lumps", ref _ic5123[2759]), "map", ref _mc5128[656], Fn((V _arrowThis5348, int _argc5341, V L_5347, V _a5344, V _a5345, V _a5346, V[] _rest5342) => {
IC[] _ic5349 = _ic;
return Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[94], _ln[94], Call(CF_5132, V.Undef, (GetC(L_5347, "fill", ref _ic5349[2755]) is var _t5350 && Truthy(_t5350) ? _t5350 : GetC(GetC(D_5115, "c", ref _ic5349[2756]), "body", ref _ic5349[2757])))), GetC(pg_5133, "body", ref _ic5349[2758]));
}, 1, "", true)), ref _ic5123[2760]);
}
if (Truthy((GetC(D_5115, "spots3", ref _ic5123[2761]) is var _t5351 && !Truthy(_t5351) ? _t5351 : GetC(D_5115, "body3", ref _ic5123[2762])))) {
SetC(E_5134, "spots3", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], Call(CF_5132, V.Undef, (GetC(GetC(D_5115, "spots3", ref _ic5123[2763]), "fill", ref _ic5123[2764]) is var _t5352 && Truthy(_t5352) ? _t5352 : ((V)("#5a3a1e")))), (!GetC(GetC(D_5115, "spots3", ref _ic5123[2767]), "op", ref _ic5123[2768]).IsNullish ? GetC(GetC(D_5115, "spots3", ref _ic5123[2765]), "op", ref _ic5123[2766]) : ((V)(1D)))), GetC(pg_5133, "body", ref _ic5123[2769])), ref _ic5123[2770]);
}
SetC(E_5134, "ears", InvokeC(GetC(D_5115, "ears", ref _ic5123[2780]), "map", ref _mc5128[658], Fn((V _arrowThis5361, int _argc5353, V ed_5359, V i_5360, V _a5357, V _a5358, V[] _rest5354) => {
MC[] _mc5366 = _mc;
IC[] _ic5363 = _ic;
V p_5362 = default;
p_5362 = GetK(pg_5133, ((V)((GtN(GetC(ed_5359, "side", ref _ic5363[2771]), 0D) ? "earR" : "earL"))));
return Lit(ref _sh[98], _ln[98], Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[96], _ln[96], (Truthy(GetC(ed_5359, "fill", ref _ic5363[2775])) ? Call(CF_5132, V.Undef, GetC(ed_5359, "fill", ref _ic5363[2772])) : (Truthy(GetC(GetC(D_5115, "c", ref _ic5363[2773]), "ge", ref _ic5363[2774])) ? ((V)(JsStrBuf.Begin().S("url(#ge").V(u_5116).S(")").End())) : FUR_5131))), p_5362), Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], Call(CF_5132, V.Undef, (GetC(ed_5359, "innerFill", ref _ic5363[2776]) is var _t5364 && Truthy(_t5364) ? _t5364 : GetC(GetC(D_5115, "c", ref _ic5363[2777]), "inner", ref _ic5363[2778]))), (GetC(ed_5359, "innerOp", ref _ic5363[2779]) is var _t5365 && Truthy(_t5365) ? _t5365 : ((V)(0.8))), ((V)(JsStrBuf.Begin().S("url(#ek").V(i_5360).V(u_5116).S(")").End()))), p_5362), InvokeC(svg_5120, "querySelector", ref _mc5366[657], ((V)(JsStrBuf.Begin().S("#ek").V(i_5360).V(u_5116).S(" path").End()))));
return default;
}, 2, "", true)), ref _ic5123[2781]);
InvokeC(GetC(D_5115, "ears", ref _ic5123[2786]), "forEach", ref _mc5128[661], Fn((V _arrowThis5375, int _argc5367, V ed_5373, V i_5374, V _a5371, V _a5372, V[] _rest5368) => {
MC[] _mc5378 = _mc;
IC[] _ic5377 = _ic;
V m_5376 = default;
if (!(Truthy(GetC(ed_5373, "lobe", ref _ic5377[2782])))) {
return default;
}
m_5376 = Call(mk_32, V.Undef, ((V)("mask")), Lit(ref _sh[99], _ln[99], ((V)(JsStrBuf.Begin().S("em").V(i_5374).V(u_5116).End())), ((V)("userSpaceOnUse")), ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D))), InvokeC(svg_5120, "querySelector", ref _mc5378[659], ((V)("defs"))));
Call(mk_32, V.Undef, ((V)("rect")), Lit(ref _sh[100], _ln[100], ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D)), ((V)("#fff"))), m_5376);
SetC(GetK(GetC(E_5134, "ears", ref _ic5377[2783]), i_5374), "mk", Arr(Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[101], _ln[101], ((V)("#000"))), m_5376), Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[102], _ln[102], ((V)("#000"))), m_5376)), ref _ic5377[2784]);
InvokeC(GetK(pg_5133, ((V)((GtN(GetC(ed_5373, "side", ref _ic5377[2785]), 0D) ? "earR" : "earL")))), "setAttribute", ref _mc5378[660], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#em").V(i_5374).V(u_5116).S(")").End())));
return default;
}, 2, "", true));
if (Truthy(GetC(D_5115, "tufts", ref _ic5123[2787]))) {
SetC(E_5134, "tuftB", Call(mk_32, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5133, "head", ref _ic5123[2788])), ref _ic5123[2789]);
}
SetC(E_5134, "skull", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[103], _ln[103], Call(CF_5132, V.Undef, GetC(GetC(D_5115, "c", ref _ic5123[2790]), "head", ref _ic5123[2791]))), GetC(pg_5133, "head", ref _ic5123[2792])), ref _ic5123[2793]);
SetC(E_5134, "hx", InvokeC((GetC(D_5115, "headExtra", ref _ic5123[2797]) is var _t5389 && Truthy(_t5389) ? _t5389 : Arr()), "map", ref _mc5128[662], Fn((V _arrowThis5386, int _argc5379, V h_5385, V _a5382, V _a5383, V _a5384, V[] _rest5380) => {
IC[] _ic5387 = _ic;
return Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[104], _ln[104], Call(CF_5132, V.Undef, GetC(h_5385, "fill", ref _ic5387[2794])), (GetC(h_5385, "op", ref _ic5387[2795]) is var _t5388 && Truthy(_t5388) ? _t5388 : ((V)(1D)))), GetC(pg_5133, "head", ref _ic5387[2796]));
}, 1, "", true)), ref _ic5123[2798]);
if (Truthy(GetC(D_5115, "crest", ref _ic5123[2799]))) {
SetC(E_5134, "crest", InvokeC(GetC(D_5115, "crest", ref _ic5123[2804]), "map", ref _mc5128[663], Fn((V _arrowThis5397, int _argc5390, V c_5396, V _a5393, V _a5394, V _a5395, V[] _rest5391) => {
IC[] _ic5398 = _ic;
return Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[105], _ln[105], Call(CF_5132, V.Undef, (GetC(c_5396, "fill", ref _ic5398[2800]) is var _t5399 && Truthy(_t5399) ? _t5399 : GetC(GetC(D_5115, "c", ref _ic5398[2801]), "inner", ref _ic5398[2802])))), GetC(pg_5133, "earL", ref _ic5398[2803]));
}, 1, "", true)), ref _ic5123[2805]);
}
if (Truthy(GetC(D_5115, "tufts", ref _ic5123[2806]))) {
SetC(E_5134, "tuftF", Call(mk_32, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5133, "head", ref _ic5123[2807])), ref _ic5123[2808]);
SetC(E_5134, "tuftG", InvokeC(GetC(D_5115, "tufts", ref _ic5123[2810]), "map", ref _mc5128[664], Fn((V _arrowThis5406, int _argc5400, V _a5402, V _a5403, V _a5404, V _a5405, V[] _rest5401) => {
IC[] _ic5407 = _ic;
return Call(mk_32, V.Undef, ((V)("g")), NewObj(0).V, GetC(E_5134, "tuftF", ref _ic5407[2809]));
}, 0, "", true)), ref _ic5123[2811]);
SetC(E_5134, "tufts", InvokeC(GetC(D_5115, "tufts", ref _ic5123[2814]), "map", ref _mc5128[665], Fn((V _arrowThis5416, int _argc5408, V t_5414, V i_5415, V _a5412, V _a5413, V[] _rest5409) => {
IC[] _ic5417 = _ic;
return Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[106], _ln[106], Call(CF_5132, V.Undef, (GetC(t_5414, "fill", ref _ic5417[2812]) is var _t5418 && Truthy(_t5418) ? _t5418 : ((V)("url(#wcr)"))))), GetK(GetC(E_5134, "tuftG", ref _ic5417[2813]), i_5415));
}, 2, "", true)), ref _ic5123[2815]);
SetC(E_5134, "tuftsB", InvokeC(GetC(D_5115, "tufts", ref _ic5123[2818]), "map", ref _mc5128[666], Fn((V _arrowThis5426, int _argc5419, V t_5425, V _a5422, V _a5423, V _a5424, V[] _rest5420) => {
IC[] _ic5427 = _ic;
return Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[107], _ln[107], Call(CF_5132, V.Undef, (GetC(t_5425, "fill", ref _ic5427[2816]) is var _t5428 && Truthy(_t5428) ? _t5428 : ((V)("url(#wcr)"))))), GetC(E_5134, "tuftB", ref _ic5427[2817]));
}, 1, "", true)), ref _ic5123[2819]);
SetC(E_5134, "tuftsW", InvokeC(GetC(D_5115, "tufts", ref _ic5123[2823]), "map", ref _mc5128[667], Fn((V _arrowThis5437, int _argc5429, V t_5435, V i_5436, V _a5433, V _a5434, V[] _rest5430) => {
IC[] _ic5438 = _ic;
return (Truthy(GetC(t_5435, "white", ref _ic5438[2822])) ? Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], (GetI(GetC(t_5435, "white", ref _ic5438[2820]), 3) is var _t5439 && Truthy(_t5439) ? _t5439 : ((V)("#fffef4")))), GetK(GetC(E_5134, "tuftG", ref _ic5438[2821]), i_5436)) : V.Null);
}, 2, "", true)), ref _ic5123[2824]);
InvokeC(InvokeC(svg_5120, "querySelector", ref _mc5128[670], ((V)("defs"))), "insertAdjacentHTML", ref _mc5128[671], ((V)("beforeend")), InvokeC(InvokeC(GetC(D_5115, "tufts", ref _ic5123[2825]), "map", ref _mc5128[668], Fn((V _arrowThis5448, int _argc5440, V t_5446, V i_5447, V _a5444, V _a5445, V[] _rest5441) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tfg").V(i_5447).V(u_5116).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"50\" cy=\"46\" r=\"60\"><stop offset=\"0\" stop-color=\"#000\"/><stop offset=\"0\" stop-color=\"#fff\"/></radialGradient>").S("<mask id=\"tfm").V(i_5447).V(u_5116).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><rect x=\"-60\" y=\"-60\" width=\"220\" height=\"220\" fill=\"url(#tfg").V(i_5447).V(u_5116).S(")\"/></mask>").End()));
}, 2, "", true)), "join", ref _mc5128[669], ((V)(""))));
InvokeC(GetC(E_5134, "tufts", ref _ic5123[2829]), "forEach", ref _mc5128[675], Fn((V _arrowThis5457, int _argc5449, V el_5455, V i_5456, V _a5453, V _a5454, V[] _rest5450) => {
MC[] _mc5460 = _mc;
IC[] _ic5459 = _ic;
V gq_5458 = default;
InvokeC(GetK(GetC(E_5134, "tuftG", ref _ic5459[2826]), i_5456), "setAttribute", ref _mc5460[672], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#tfm").V(i_5456).V(u_5116).S(")").End())));
gq_5458 = InvokeC(svg_5120, "querySelector", ref _mc5460[673], ((V)(JsStrBuf.Begin().S("#tfg").V(i_5456).V(u_5116).End())));
SetC(el_5455, "_g", gq_5458, ref _ic5459[2827]);
SetC(el_5455, "_s", InvokeC(gq_5458, "querySelectorAll", ref _mc5460[674], ((V)("stop"))), ref _ic5459[2828]);
return default;
}, 2, "", true));
}
face_5135 = Call(mk_32, V.Undef, ((V)("g")), Lit(ref _sh[109], _ln[109], ((V)(JsStrBuf.Begin().S("url(#fc").V(u_5116).S(")").End()))), GetC(pg_5133, "head", ref _ic5123[2830]));
SetC(E_5134, "muzzle", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[110], _ln[110], GetC(GetC(D_5115, "c", ref _ic5123[2831]), "muzzle", ref _ic5123[2832])), face_5135), ref _ic5123[2833]);
InvokeC((GetC(E_5134, "hx", ref _ic5123[2835]) is var _t5471 && Truthy(_t5471) ? _t5471 : Arr()), "forEach", ref _mc5128[677], Fn((V _arrowThis5468, int _argc5461, V el_5467, V _a5464, V _a5465, V _a5466, V[] _rest5462) => {
MC[] _mc5470 = _mc;
IC[] _ic5469 = _ic;
return InvokeC(face_5135, "insertBefore", ref _mc5470[676], el_5467, GetC(E_5134, "muzzle", ref _ic5469[2834]));
}, 1, "", true));
SetC(E_5134, "tintR", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[111], _ln[111], ((V)("#ff4040")), ((V)(0D))), face_5135), ref _ic5123[2836]);
SetC(E_5134, "tintG", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[112], _ln[112], ((V)("#93b84a")), ((V)(0D))), face_5135), ref _ic5123[2837]);
SetC(E_5134, "stripes", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[113], _ln[113], ((V)("none")), GetC(GetC(D_5115, "c", ref _ic5123[2838]), "stripe", ref _ic5123[2839]), ((V)(2D)), ((V)("round"))), face_5135), ref _ic5123[2840]);
SetC(E_5134, "back", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[114], _ln[114], ((V)("none")), GetC(GetC(D_5115, "c", ref _ic5123[2841]), "stripe", ref _ic5123[2842]), (GetC(D_5115, "backW", ref _ic5123[2843]) is var _t5472 && Truthy(_t5472) ? _t5472 : ((V)(2.2))), ((V)("round"))), face_5135), ref _ic5123[2844]);
SetC(E_5134, "fx", InvokeC((GetC(D_5115, "faceExtra", ref _ic5123[2852]) is var _t5486 && Truthy(_t5486) ? _t5486 : Arr()), "map", ref _mc5128[678], Fn((V _arrowThis5480, int _argc5473, V fe_5479, V _a5476, V _a5477, V _a5478, V[] _rest5474) => {
IC[] _ic5481 = _ic;
return Call(mk_32, V.Undef, ((V)("path")), (Truthy((GetC(fe_5479, "stroke", ref _ic5481[2850]) is var _t5485 && !Truthy(_t5485) ? _t5485 : (!(Truthy(GetC(fe_5479, "fill", ref _ic5481[2851]))) ? V.True : V.False))) ? Lit(ref _sh[115], _ln[115], ((V)("none")), GetC(fe_5479, "stroke", ref _ic5481[2845]), (GetC(fe_5479, "sw", ref _ic5481[2846]) is var _t5482 && Truthy(_t5482) ? _t5482 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[116], _ln[116], Call(CF_5132, V.Undef, GetC(fe_5479, "fill", ref _ic5481[2847])), (GetC(fe_5479, "stroke", ref _ic5481[2848]) is var _t5483 && Truthy(_t5483) ? _t5483 : ((V)("none"))), (GetC(fe_5479, "sw", ref _ic5481[2849]) is var _t5484 && Truthy(_t5484) ? _t5484 : ((V)(0D))))), face_5135);
}, 1, "", true)), ref _ic5123[2853]);
SetC(E_5134, "nose", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[117], _ln[117], GetC(GetC(D_5115, "c", ref _ic5123[2854]), "nose", ref _ic5123[2855])), face_5135), ref _ic5123[2856]);
if (Truthy(GetC(D_5115, "noseHL", ref _ic5123[2857]))) {
SetC(E_5134, "noseHL", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[118], _ln[118], ((V)("#ffffff"))), face_5135), ref _ic5123[2858]);
}
SetC(E_5134, "cheeks", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5128[679], Fn((V _arrowThis5493, int _argc5487, V _a5489, V _a5490, V _a5491, V _a5492, V[] _rest5488) => {
IC[] _ic5494 = _ic;
return Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], GetC(GetC(D_5115, "c", ref _ic5494[2859]), "cheek", ref _ic5494[2860])), face_5135);
}, 0, "", true)), ref _ic5123[2861]);
SetC(E_5134, "eyes", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5128[681], Fn((V _arrowThis5502, int _argc5495, V i_5501, V _a5498, V _a5499, V _a5500, V[] _rest5496) => {
MC[] _mc5506 = _mc;
V gg_5503 = default;
V e_5504 = default;
V hg_5505 = default;
gg_5503 = Call(mk_32, V.Undef, ((V)("g")), NewObj(0).V, face_5135);
e_5504 = Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[120], _ln[120], ((V)(JsStrBuf.Begin().S("url(#ey").V(u_5116).S(")").End())), ((V)("#2a1a30")), ((V)("round")), ((V)("round"))), gg_5503);
hg_5505 = Call(mk_32, V.Undef, ((V)("g")), Lit(ref _sh[121], _ln[121], ((V)(JsStrBuf.Begin().S("url(#ec").V(i_5501).V(u_5116).S(")").End()))), gg_5503);
return Lit(ref _sh[125], _ln[125], gg_5503, e_5504, Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[122], _ln[122], ((V)("#a8dcff")), ((V)(0D))), hg_5505), Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[123], _ln[123], ((V)("#fff"))), hg_5505), Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[124], _ln[124], ((V)("#fff"))), hg_5505), InvokeC(svg_5120, "querySelector", ref _mc5506[680], ((V)(JsStrBuf.Begin().S("#ec").V(i_5501).V(u_5116).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5123[2862]);
if (Truthy((GetC(D_5115, "eyeDome", ref _ic5123[2863]) is var _t5507 && !Truthy(_t5507) ? _t5507 : GetC(E_5134, "tuftG", ref _ic5123[2864])))) {
InvokeC(GetC(E_5134, "eyes", ref _ic5123[2868]), "forEach", ref _mc5128[683], Fn((V _arrowThis5516, int _argc5508, V o_5514, V i_5515, V _a5512, V _a5513, V[] _rest5509) => {
MC[] _mc5518 = _mc;
IC[] _ic5517 = _ic;
if (Truthy(GetK(GetC(E_5134, "tuftG", ref _ic5517[2865]), i_5515))) {
InvokeC(GetK(GetC(E_5134, "tuftG", ref _ic5517[2867]), i_5515), "appendChild", ref _mc5518[682], GetC(o_5514, "g", ref _ic5517[2866]));
}
return default;
}, 2, "", true));
}
SetC(E_5134, "mopen", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[126], _ln[126], ((V)("#7a2a40"))), face_5135), ref _ic5123[2869]);
SetC(E_5134, "tongue", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[127], _ln[127], ((V)("#ff8fa3"))), face_5135), ref _ic5123[2870]);
SetC(E_5134, "mouth", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[128], _ln[128], ((V)("none")), GetC(GetC(D_5115, "c", ref _ic5123[2871]), "mouth", ref _ic5123[2872]), ((V)(1.2)), ((V)("round")), ((V)("round"))), face_5135), ref _ic5123[2873]);
SetC(E_5134, "tout", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[129], _ln[129], ((V)("#ff7f9a")), ((V)("#e0607e")), ((V)(0.3)), ((V)(0D))), face_5135), ref _ic5123[2874]);
wg_5136 = Call(mk_32, V.Undef, ((V)("g")), Lit(ref _sh[130], _ln[130], ((V)("none")), GetC(GetC(D_5115, "c", ref _ic5123[2875]), "whisker", ref _ic5123[2876]), ((V)(0.9)), ((V)("round"))), GetC(pg_5133, "head", ref _ic5123[2877]));
SetC(E_5134, "wh", InvokeC(GetC(D_5115, "whiskers", ref _ic5123[2878]), "map", ref _mc5128[684], Fn((V _arrowThis5525, int _argc5519, V _a5521, V _a5522, V _a5523, V _a5524, V[] _rest5520) => {
return Call(mk_32, V.Undef, ((V)("path")), NewObj(0).V, wg_5136);
}, 0, "", true)), ref _ic5123[2879]);
if (Truthy(GetC(D_5115, "snout", ref _ic5123[2880]))) {
if (Truthy(GetC(GetC(D_5115, "snout", ref _ic5123[2881]), "jaw", ref _ic5123[2882]))) {
SetC(E_5134, "snoutJ", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], Call(CF_5132, V.Undef, ((GetC(GetC(GetC(D_5115, "snout", ref _ic5123[2883]), "jaw", ref _ic5123[2884]), "fill", ref _ic5123[2885]) is var _t5526 && Truthy(_t5526) ? _t5526 : GetC(GetC(D_5115, "snout", ref _ic5123[2886]), "fill", ref _ic5123[2887])) is var _t5527 && Truthy(_t5527) ? _t5527 : GetC(GetC(D_5115, "c", ref _ic5123[2888]), "muzzle", ref _ic5123[2889]))), (GetC(GetC(D_5115, "snout", ref _ic5123[2890]), "stroke", ref _ic5123[2891]) is var _t5528 && Truthy(_t5528) ? _t5528 : ((V)("none"))), (GetC(GetC(D_5115, "snout", ref _ic5123[2892]), "sw", ref _ic5123[2893]) is var _t5529 && Truthy(_t5529) ? _t5529 : ((V)(0D)))), GetC(pg_5133, "head", ref _ic5123[2894])), ref _ic5123[2895]);
}
SetC(E_5134, "snout", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[132], _ln[132], Call(CF_5132, V.Undef, (GetC(GetC(D_5115, "snout", ref _ic5123[2896]), "fill", ref _ic5123[2897]) is var _t5530 && Truthy(_t5530) ? _t5530 : GetC(GetC(D_5115, "c", ref _ic5123[2898]), "muzzle", ref _ic5123[2899]))), (GetC(GetC(D_5115, "snout", ref _ic5123[2900]), "stroke", ref _ic5123[2901]) is var _t5531 && Truthy(_t5531) ? _t5531 : ((V)("none"))), (GetC(GetC(D_5115, "snout", ref _ic5123[2902]), "sw", ref _ic5123[2903]) is var _t5532 && Truthy(_t5532) ? _t5532 : ((V)(0D)))), GetC(pg_5133, "head", ref _ic5123[2904])), ref _ic5123[2905]);
SetC(E_5134, "snoutN", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[133], _ln[133], Call(CF_5132, V.Undef, ((GetC(GetC(D_5115, "snout", ref _ic5123[2906]), "nose", ref _ic5123[2907]) is var _t5533 && !Truthy(_t5533) ? _t5533 : GetC(GetC(GetC(D_5115, "snout", ref _ic5123[2908]), "nose", ref _ic5123[2909]), "fill", ref _ic5123[2910])) is var _t5534 && Truthy(_t5534) ? _t5534 : ((V)("#3a2340"))))), GetC(pg_5133, "head", ref _ic5123[2911])), ref _ic5123[2912]);
SetC(E_5134, "snoutH", Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[134], _ln[134], ((V)("#ffffff"))), GetC(pg_5133, "head", ref _ic5123[2913])), ref _ic5123[2914]);
}
SetC(E_5134, "armT", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5128[685], Fn((V _arrowThis5542, int _argc5535, V i_5541, V _a5538, V _a5539, V _a5540, V[] _rest5536) => {
IC[] _ic5543 = _ic;
return Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[135], _ln[135], ((V)("none")), GetC(GetC(D_5115, "c", ref _ic5543[2915]), "arm", ref _ic5543[2916]), ((V)("round")), ((V)(0D))), GetK(pg_5133, ((V)((Truthy(i_5541) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5123[2917]);
SetC(E_5134, "arms", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5128[686], Fn((V _arrowThis5551, int _argc5544, V i_5550, V _a5547, V _a5548, V _a5549, V[] _rest5545) => {
IC[] _ic5552 = _ic;
return Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[136], _ln[136], Call(CF_5132, V.Undef, GetC(GetC(D_5115, "c", ref _ic5552[2918]), "armFill", ref _ic5552[2919]))), GetK(pg_5133, ((V)((Truthy(i_5550) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5123[2920]);
if (Truthy((GetC(D_5115, "wing", ref _ic5123[2921]) is var _t5553 && !Truthy(_t5553) ? _t5553 : GetC(GetC(D_5115, "wing", ref _ic5123[2922]), "f", ref _ic5123[2923])))) {
SetC(E_5134, "wingF", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5128[687], Fn((V _arrowThis5561, int _argc5554, V i_5560, V _a5557, V _a5558, V _a5559, V[] _rest5555) => {
IC[] _ic5562 = _ic;
return Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[137], _ln[137], ((V)("none")), (GetC(GetC(D_5115, "wing", ref _ic5562[2924]), "fc", ref _ic5562[2925]) is var _t5563 && Truthy(_t5563) ? _t5563 : ((V)("#e8b43a"))), (GetC(GetC(D_5115, "wing", ref _ic5562[2926]), "sw", ref _ic5562[2927]) is var _t5564 && Truthy(_t5564) ? _t5564 : ((V)(0.5))), ((V)("round"))), GetK(pg_5133, ((V)((Truthy(i_5560) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5123[2928]);
}
SetC(E_5134, "crown", InvokeC((GetC(D_5115, "crown", ref _ic5123[2933]) is var _t5576 && Truthy(_t5576) ? _t5576 : Arr()), "map", ref _mc5128[688], Fn((V _arrowThis5572, int _argc5565, V h_5571, V _a5568, V _a5569, V _a5570, V[] _rest5566) => {
IC[] _ic5573 = _ic;
return Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[138], _ln[138], Call(CF_5132, V.Undef, GetC(h_5571, "fill", ref _ic5573[2929])), (GetC(h_5571, "stroke", ref _ic5573[2930]) is var _t5574 && Truthy(_t5574) ? _t5574 : ((V)("none"))), (GetC(h_5571, "sw", ref _ic5573[2931]) is var _t5575 && Truthy(_t5575) ? _t5575 : ((V)(0D)))), GetC(pg_5133, "head", ref _ic5573[2932]));
}, 1, "", true)), ref _ic5123[2934]);
SetC(E_5134, "pup", InvokeC((GetC(D_5115, "pup", ref _ic5123[2942]) is var _t5589 && Truthy(_t5589) ? _t5589 : Arr()), "map", ref _mc5128[689], Fn((V _arrowThis5584, int _argc5577, V h_5583, V _a5580, V _a5581, V _a5582, V[] _rest5578) => {
IC[] _ic5585 = _ic;
return Call(mk_32, V.Undef, ((V)("path")), (Truthy((GetC(h_5583, "stroke", ref _ic5585[2939]) is var _t5588 && !Truthy(_t5588) ? _t5588 : (!(Truthy(GetC(h_5583, "fill", ref _ic5585[2940]))) ? V.True : V.False))) ? Lit(ref _sh[139], _ln[139], ((V)("none")), GetC(h_5583, "stroke", ref _ic5585[2935]), (GetC(h_5583, "sw", ref _ic5585[2936]) is var _t5586 && Truthy(_t5586) ? _t5586 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[140], _ln[140], Call(CF_5132, V.Undef, GetC(h_5583, "fill", ref _ic5585[2937])), (GetC(h_5583, "op", ref _ic5585[2938]) is var _t5587 && Truthy(_t5587) ? _t5587 : ((V)(1D))))), GetC(pg_5133, "pup", ref _ic5585[2941]));
}, 1, "", true)), ref _ic5123[2943]);
if (!(Truthy(GetC(D_5115, "tail", ref _ic5123[2944])))) {
SetC(GetC(GetC(pg_5133, "tail", ref _ic5123[2945]), "style", ref _ic5123[2946]), "display", ((V)("none")), ref _ic5123[2947]);
}
if (SEq(GetC(D_5115, "muzzle", ref _ic5123[2948]), V.Null)) {
SetC(GetC(GetC(E_5134, "muzzle", ref _ic5123[2949]), "style", ref _ic5123[2950]), "display", ((V)("none")), ref _ic5123[2951]);
}
if (SEq(GetC(D_5115, "nose", ref _ic5123[2952]), V.Null)) {
SetC(GetC(GetC(E_5134, "nose", ref _ic5123[2953]), "style", ref _ic5123[2954]), "display", ((V)("none")), ref _ic5123[2955]);
}
SetC(E_5134, "clip", InvokeC(svg_5120, "querySelector", ref _mc5128[690], ((V)(JsStrBuf.Begin().S("#fc").V(u_5116).S(" path").End()))), ref _ic5123[2956]);
SetC(I_5118, "fxG", Call(mk_32, V.Undef, ((V)("g")), NewObj(0).V, svg_5120), ref _ic5123[2957]);
{ V _t5590 = (GetC(D_5115, "tail", ref _ic5123[2958]) is var _t5591 && Truthy(_t5591) ? _t5591 : Arr(Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D)))));
{ V _t5592 = ListOf(_t5590);
{ V _t5593 = GetIdx(_t5592, 0D);
t0_5137 = _t5593; }
{ V _t5594 = GetIdx(_t5592, 1D);
t1_5138 = _t5594; }
{ V _t5595 = GetIdx(_t5592, 2D);
t2_5139 = _t5595; }
{ V _t5596 = GetIdx(_t5592, 3D);
t3_5140 = _t5596; }
} }
cub_5141 = Fn((V _arrowThis5608, int _argc5597, V a_5603, V b_5604, V c_5605, V d_5606, V[] _rest5598) => {
double m_5609 = 0;
V t_5607 = default;
t_5607 = (_argc5597 > 4 ? _rest5598[0] : V.Undef);
m_5609 = (1D - ToNum(t_5607));
return ((V)(((((((m_5609 * m_5609) * m_5609) * ToNum(a_5603)) + ((((3D * m_5609) * m_5609) * ToNum(t_5607)) * ToNum(b_5604))) + ((((3D * m_5609) * ToNum(t_5607)) * ToNum(t_5607)) * ToNum(c_5605))) + (((ToNum(t_5607) * ToNum(t_5607)) * ToNum(t_5607)) * ToNum(d_5606)))));
return default;
}, 5, "", true);
SetC(I_5118, "furH", (Truthy(GetC(D_5115, "headD", ref _ic5123[2961])) ? Call(furRing_23, V.Undef, GetC(D_5115, "headD", ref _ic5123[2959]), GetC(D_5115, "head", ref _ic5123[2960])) : V.Null), ref _ic5123[2962]);
SetC(I_5118, "furB", (Truthy((GetC(D_5115, "bodyD", ref _ic5123[2965]) is var _t5610 && !Truthy(_t5610) ? _t5610 : (!(Truthy(GetC(D_5115, "body3", ref _ic5123[2966]))) ? V.True : V.False))) ? Call(furRing_23, V.Undef, GetC(D_5115, "bodyD", ref _ic5123[2963]), GetC(D_5115, "body", ref _ic5123[2964])) : V.Null), ref _ic5123[2967]);
SetC(I_5118, "RG", Lit(ref _sh[150], _ln[150], (Truthy(GetC(D_5115, "bodyD", ref _ic5123[2973])) ? Call(parsePath_21, V.Undef, GetC(D_5115, "bodyD", ref _ic5123[2968])) : Call(ellS_22, V.Undef, GetI(GetC(D_5115, "body", ref _ic5123[2969]), 0), GetI(GetC(D_5115, "body", ref _ic5123[2970]), 1), GetI(GetC(D_5115, "body", ref _ic5123[2971]), 2), GetI(GetC(D_5115, "body", ref _ic5123[2972]), 3), ((V)(0D)), ((V)(16D)))), (Truthy(GetC(D_5115, "headD", ref _ic5123[2980])) ? Call(parsePath_21, V.Undef, GetC(D_5115, "headD", ref _ic5123[2974])) : Call(ellS_22, V.Undef, GetI(GetC(D_5115, "head", ref _ic5123[2975]), 0), GetI(GetC(D_5115, "head", ref _ic5123[2976]), 1), GetI(GetC(D_5115, "head", ref _ic5123[2977]), 2), (GetI(GetC(D_5115, "head", ref _ic5123[2978]), 3) is var _t5611 && Truthy(_t5611) ? _t5611 : GetI(GetC(D_5115, "head", ref _ic5123[2979]), 2)), ((V)(0D)), ((V)(16D)))), (SEq(GetC(D_5115, "muzzle", ref _ic5123[2982]), V.Null) ? Arr() : CallSpread(ellS_22, V.Undef, new ArrBuilder().Spread(InvokeC((GetC(D_5115, "muzzle", ref _ic5123[2981]) is var _t5612 && Truthy(_t5612) ? _t5612 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D)))), "slice", ref _mc5128[691], ((V)(0D)), ((V)(4D)))).Add(((V)(0D))).Add(((V)(12D))).V)), (Truthy(GetC(D_5115, "mane", ref _ic5123[2985])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5115, "mane", ref _ic5123[2983]), "d", ref _ic5123[2984])) : V.Null), (Truthy((GetC(D_5115, "mane", ref _ic5123[2992]) is var _t5710 && !Truthy(_t5710) ? _t5710 : GetC(GetC(D_5115, "mane", ref _ic5123[2993]), "spiky", ref _ic5123[2994]))) ? Call(Fn((V _arrowThis5619, int _argc5613, V _a5615, V _a5616, V _a5617, V _a5618, V[] _rest5614) => {
MC[] _mc5640 = _mc;
IC[] _ic5630 = _ic;
V C_5620 = default;
V P_5621 = default;
double avg_5622 = 0;
V tips_5623 = default;
V vals_5624 = default;
double rt_5625 = 0;
double rb_5626 = 0;
V n_5627 = default;
V th_5628 = default;
V list_5629 = default;
C_5620 = (GetC(GetC(D_5115, "mane", ref _ic5630[2986]), "c", ref _ic5630[2987]) is var _t5631 && Truthy(_t5631) ? _t5631 : Arr(GetI(GetC(D_5115, "head", ref _ic5630[2988]), 0), GetI(GetC(D_5115, "head", ref _ic5630[2989]), 1)));
P_5621 = InvokeC(Call(flat_27, V.Undef, Call(parsePath_21, V.Undef, GetC(GetC(D_5115, "mane", ref _ic5630[2990]), "d", ref _ic5630[2991])), ((V)(1D))), "map", ref _mc5640[692], FnTup((V _arrowThis5639, int _argc5632, V p_5638, V _a5635, V _a5636, V _a5637, V[] _rest5633) => {
return new Tup(((V)(FdLibm.Atan2((ToNum(GetI(p_5638, 1)) - ToNum(GetI(C_5620, 1))), (ToNum(GetI(p_5638, 0)) - ToNum(GetI(C_5620, 0)))))), ((V)(Hypot((ToNum(GetI(p_5638, 0)) - ToNum(GetI(C_5620, 0))), (ToNum(GetI(p_5638, 1)) - ToNum(GetI(C_5620, 1)))))));
}, 1, "", true));
avg_5622 = (ToNum(InvokeC(P_5621, "reduce", ref _mc5640[693], Fn((V _arrowThis5649, int _argc5641, V a_5647, V q_5648, V _a5645, V _a5646, V[] _rest5642) => {
return Add(a_5647, GetI(q_5648, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_5621)));
tips_5623 = InvokeC(P_5621, "filter", ref _mc5640[694], Fn((V _arrowThis5657, int _argc5650, V q_5656, V _a5653, V _a5654, V _a5655, V[] _rest5651) => {
return (GtN(GetI(q_5656, 1), avg_5622) ? V.True : V.False);
}, 1, "", true));
vals_5624 = InvokeC(P_5621, "filter", ref _mc5640[695], Fn((V _arrowThis5665, int _argc5658, V q_5664, V _a5661, V _a5662, V _a5663, V[] _rest5659) => {
return (LeN(GetI(q_5664, 1), avg_5622) ? V.True : V.False);
}, 1, "", true));
rt_5625 = (ToNum(InvokeC(tips_5623, "reduce", ref _mc5640[696], Fn((V _arrowThis5674, int _argc5666, V a_5672, V q_5673, V _a5670, V _a5671, V[] _rest5667) => {
return Add(a_5672, GetI(q_5673, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(tips_5623)));
rb_5626 = (ToNum(InvokeC(vals_5624, "reduce", ref _mc5640[697], Fn((V _arrowThis5683, int _argc5675, V a_5681, V q_5682, V _a5679, V _a5680, V[] _rest5676) => {
return Add(a_5681, GetI(q_5682, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(vals_5624)));
n_5627 = GetLen(tips_5623);
th_5628 = InvokeC(tips_5623, "map", ref _mc5640[698], Fn((V _arrowThis5691, int _argc5684, V q_5690, V _a5687, V _a5688, V _a5689, V[] _rest5685) => {
return GetI(q_5690, 0);
}, 1, "", true));
list_5629 = Arr();
InvokeC(Arr(Arr(((V)(90D)), ((V)(1D)), ((V)(0D))), Arr(((V)(58D)), ((V)(0.8)), ((V)(0.5))), Arr(((V)(28D)), ((V)(0.45)), ((V)(0D)))), "forEach", ref _mc5640[700], Fn((V _arrowThis5705, int _argc5692, V _a5694, V _a5695, V _a5696, V _a5697, V[] _rest5693) => {
MC[] _mc5709 = _mc;
double m_5706 = 0;
V tq_5700 = default;
V f_5702 = default;
V off_5704 = default;
{ V _t5698 = ListOf(_a5694);
{ V _t5699 = GetIdx(_t5698, 0D);
tq_5700 = _t5699; }
{ V _t5701 = GetIdx(_t5698, 1D);
f_5702 = _t5701; }
{ V _t5703 = GetIdx(_t5698, 2D);
off_5704 = _t5703; }
}
m_5706 = Max(3D, Round((ToNum(n_5627) * ToNum(f_5702))));
{
double k_5707 = 0;
k_5707 = 0D;
while (true) {
if (!((k_5707 < m_5706))) break;
PushC(list_5629, ref _mc5709[699], Lit(ref _sh[141], _ln[141], ((V)((ToNum(tq_5700) * D2R_11))), Add(((V)(((ToNum(Add(((V)(k_5707)), off_5704)) / m_5706) * TAU_12))), (SEqN(f_5702, 1D) ? GetI(th_5628, 0) : ((V)(0D))))));
k_5707++;
}
}
return default;
}, 1, "", true));
PushC(list_5629, ref _mc5640[701], Lit(ref _sh[142], _ln[142], ((V)(0D)), ((V)(0D))));
return Lit(ref _sh[143], _ln[143], C_5620, ((V)(rt_5625)), ((V)(rb_5626)), ((V)(((rb_5626 * FdLibm.Sin((System.Math.PI / ToNum(n_5627)))) * 1.05))), list_5629);
return default;
}, 0, "", true), V.Undef) : V.Null), InvokeC((GetC(D_5115, "headExtra", ref _ic5123[2996]) is var _t5720 && Truthy(_t5720) ? _t5720 : Arr()), "map", ref _mc5128[702], Fn((V _arrowThis5718, int _argc5711, V h_5717, V _a5714, V _a5715, V _a5716, V[] _rest5712) => {
IC[] _ic5719 = _ic;
return Call(parsePath_21, V.Undef, GetC(h_5717, "d", ref _ic5719[2995]));
}, 1, "", true)), InvokeC((GetC(D_5115, "crown", ref _ic5123[2998]) is var _t5730 && Truthy(_t5730) ? _t5730 : Arr()), "map", ref _mc5128[703], Fn((V _arrowThis5728, int _argc5721, V h_5727, V _a5724, V _a5725, V _a5726, V[] _rest5722) => {
IC[] _ic5729 = _ic;
return Call(parsePath_21, V.Undef, GetC(h_5727, "d", ref _ic5729[2997]));
}, 1, "", true)), InvokeC((GetC(D_5115, "pup", ref _ic5123[3000]) is var _t5740 && Truthy(_t5740) ? _t5740 : Arr()), "map", ref _mc5128[704], Fn((V _arrowThis5738, int _argc5731, V h_5737, V _a5734, V _a5735, V _a5736, V[] _rest5732) => {
IC[] _ic5739 = _ic;
return Call(parsePath_21, V.Undef, GetC(h_5737, "d", ref _ic5739[2999]));
}, 1, "", true)), (SEq(GetC(D_5115, "nose", ref _ic5123[3002]), V.Null) ? Arr() : CallSpread(ellS_22, V.Undef, new ArrBuilder().Spread((GetC(D_5115, "nose", ref _ic5123[3001]) is var _t5741 && Truthy(_t5741) ? _t5741 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))))).Add(((V)(0D))).Add(((V)(8D))).V)), (Truthy(GetC(D_5115, "noseHL", ref _ic5123[3004])) ? CallSpread(ellS_22, V.Undef, new ArrBuilder().Spread(GetC(D_5115, "noseHL", ref _ic5123[3003])).Add(((V)(0D))).Add(((V)(6D))).V) : V.Null), (Truthy(GetC(D_5115, "bellyD", ref _ic5123[3012])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5115, "bellyD", ref _ic5123[3005]), "d", ref _ic5123[3006])) : (Truthy(GetC(D_5115, "belly", ref _ic5123[3011])) ? Call(ellS_22, V.Undef, GetI(GetC(D_5115, "belly", ref _ic5123[3007]), 0), GetI(GetC(D_5115, "belly", ref _ic5123[3008]), 1), GetI(GetC(D_5115, "belly", ref _ic5123[3009]), 2), GetI(GetC(D_5115, "belly", ref _ic5123[3010]), 3), ((V)(0D)), ((V)(12D))) : V.Null)), (Truthy(GetC(D_5115, "collar", ref _ic5123[3015])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5115, "collar", ref _ic5123[3013]), "d", ref _ic5123[3014])) : V.Null), InvokeC((GetC(D_5115, "faceExtra", ref _ic5123[3017]) is var _t5751 && Truthy(_t5751) ? _t5751 : Arr()), "map", ref _mc5128[705], Fn((V _arrowThis5749, int _argc5742, V fe_5748, V _a5745, V _a5746, V _a5747, V[] _rest5743) => {
IC[] _ic5750 = _ic;
return Call(parsePath_21, V.Undef, GetC(fe_5748, "d", ref _ic5750[3016]));
}, 1, "", true)), InvokeC((GetC(D_5115, "faceExtra", ref _ic5123[3025]) is var _t5786 && Truthy(_t5786) ? _t5786 : Arr()), "map", ref _mc5128[708], Fn((V _arrowThis5759, int _argc5752, V fe_5758, V _a5755, V _a5756, V _a5757, V[] _rest5753) => {
MC[] _mc5776 = _mc;
IC[] _ic5775 = _ic;
V P_5760 = default;
V hx_5761 = default;
V hy_5762 = default;
V rx_5763 = default;
V ry_5764 = default;
P_5760 = InvokeC(Call(parsePath_21, V.Undef, GetC(fe_5758, "d", ref _ic5775[3019])), "flatMap", ref _mc5776[706], Fn((V _arrowThis5772, int _argc5765, V g_5771, V _a5768, V _a5769, V _a5770, V[] _rest5766) => {
IC[] _ic5773 = _ic;
return (GetC(g_5771, "p", ref _ic5773[3018]) is var _t5774 && Truthy(_t5774) ? _t5774 : Arr());
}, 1, "", true));
hx_5761 = GetI(GetC(D_5115, "head", ref _ic5775[3020]), 0);
hy_5762 = GetI(GetC(D_5115, "head", ref _ic5775[3021]), 1);
rx_5763 = GetI(GetC(D_5115, "head", ref _ic5775[3022]), 2);
ry_5764 = (GetI(GetC(D_5115, "head", ref _ic5775[3023]), 3) is var _t5777 && Truthy(_t5777) ? _t5777 : GetI(GetC(D_5115, "head", ref _ic5775[3024]), 2));
return InvokeC(P_5760, "some", ref _mc5776[707], Fn((V _arrowThis5785, int _argc5778, V p_5784, V _a5781, V _a5782, V _a5783, V[] _rest5779) => {
return (((Pow(((ToNum(GetI(p_5784, 0)) - ToNum(hx_5761)) / ToNum(rx_5763)), 2D) + Pow(((ToNum(GetI(p_5784, 1)) - ToNum(hy_5762)) / ToNum(ry_5764)), 2D)) > 0.8) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true)), InvokeC((GetC(D_5115, "faceExtra", ref _ic5123[3028]) is var _t5826 && Truthy(_t5826) ? _t5826 : Arr()), "map", ref _mc5128[712], FnTup((V _arrowThis5794, int _argc5787, V fe_5793, V _a5790, V _a5791, V _a5792, V[] _rest5788) => {
MC[] _mc5807 = _mc;
IC[] _ic5806 = _ic;
V P_5795 = default;
P_5795 = InvokeC(Call(parsePath_21, V.Undef, GetC(fe_5793, "d", ref _ic5806[3027])), "flatMap", ref _mc5807[709], Fn((V _arrowThis5803, int _argc5796, V g_5802, V _a5799, V _a5800, V _a5801, V[] _rest5797) => {
IC[] _ic5804 = _ic;
return (GetC(g_5802, "p", ref _ic5804[3026]) is var _t5805 && Truthy(_t5805) ? _t5805 : Arr());
}, 1, "", true));
return new Tup(((V)((ToNum(InvokeC(P_5795, "reduce", ref _mc5807[710], Fn((V _arrowThis5816, int _argc5808, V a_5814, V p_5815, V _a5812, V _a5813, V[] _rest5809) => {
return Add(a_5814, GetI(p_5815, 0));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_5795))))), ((V)((ToNum(InvokeC(P_5795, "reduce", ref _mc5807[711], Fn((V _arrowThis5825, int _argc5817, V a_5823, V p_5824, V _a5821, V _a5822, V[] _rest5818) => {
return Add(a_5823, GetI(p_5824, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_5795))))));
return default;
}, 1, "", true)), InvokeC(GetC(D_5115, "feet", ref _ic5123[3029]), "map", ref _mc5128[713], Fn((V _arrowThis5838, int _argc5827, V _a5829, V _a5830, V _a5831, V _a5832, V[] _rest5828) => {
V x_5835 = default;
V y_5837 = default;
{ V _t5833 = ListOf(_a5829);
{ V _t5834 = GetIdx(_t5833, 0D);
x_5835 = _t5834; }
{ V _t5836 = GetIdx(_t5833, 1D);
y_5837 = _t5836; }
}
return Lit(ref _sh[144], _ln[144], x_5835, y_5837);
}, 1, "", true)), (Truthy(GetC(D_5115, "web", ref _ic5123[3032])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5115, "web", ref _ic5123[3030]), "d", ref _ic5123[3031])) : V.Null), (Truthy(GetC(D_5115, "wing", ref _ic5123[3035])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5115, "wing", ref _ic5123[3033]), "d", ref _ic5123[3034])) : V.Null), (Truthy((GetC(D_5115, "wing", ref _ic5123[3038]) is var _t5839 && !Truthy(_t5839) ? _t5839 : GetC(GetC(D_5115, "wing", ref _ic5123[3039]), "f", ref _ic5123[3040]))) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5115, "wing", ref _ic5123[3036]), "f", ref _ic5123[3037])) : V.Null), (Truthy((GetC(D_5115, "web", ref _ic5123[3043]) is var _t5840 && !Truthy(_t5840) ? _t5840 : GetC(GetC(D_5115, "web", ref _ic5123[3044]), "toes", ref _ic5123[3045]))) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5115, "web", ref _ic5123[3041]), "toes", ref _ic5123[3042])) : V.Null), InvokeC(GetC(D_5115, "ears", ref _ic5123[3055]), "map", ref _mc5128[714], Fn((V _arrowThis5848, int _argc5841, V e_5847, V _a5844, V _a5845, V _a5846, V[] _rest5842) => {
IC[] _ic5853 = _ic;
double vx_5849 = 0;
double vy_5850 = 0;
double len_5851 = 0;
V q_5852 = default;
vx_5849 = (ToNum(GetI(GetC(e_5847, "tip", ref _ic5853[3046]), 0)) - ToNum(GetI(GetC(e_5847, "pivot", ref _ic5853[3047]), 0)));
vy_5850 = (ToNum(GetI(GetC(e_5847, "tip", ref _ic5853[3048]), 1)) - ToNum(GetI(GetC(e_5847, "pivot", ref _ic5853[3049]), 1)));
len_5851 = Hypot(vx_5849, vy_5850);
q_5852 = Object_assign(NewObj(0).V, e_5847, Lit(ref _sh[145], _ln[145], Call(parsePath_21, V.Undef, GetC(e_5847, "d", ref _ic5853[3050])), (Truthy(GetC(e_5847, "inner", ref _ic5853[3052])) ? Call(parsePath_21, V.Undef, GetC(e_5847, "inner", ref _ic5853[3051])) : V.Null), ((V)((vx_5849 / len_5851))), ((V)((vy_5850 / len_5851))), ((V)(len_5851))));
SetC(q_5852, "S", Call(earSec_31, V.Undef, q_5852, Call(flat_27, V.Undef, GetC(q_5852, "o", ref _ic5853[3053]), ((V)(14D)))), ref _ic5853[3054]);
return q_5852;
return default;
}, 1, "", true)), InvokeC(GetC(D_5115, "arms", ref _ic5123[3061]), "map", ref _mc5128[715], Fn((V _arrowThis5861, int _argc5854, V a_5860, V _a5857, V _a5858, V _a5859, V[] _rest5855) => {
IC[] _ic5862 = _ic;
return Object_assign(NewObj(0).V, a_5860, Lit(ref _sh[146], _ln[146], Call(ellS_22, V.Undef, GetI(GetC(a_5860, "e", ref _ic5862[3056]), 0), GetI(GetC(a_5860, "e", ref _ic5862[3057]), 1), GetI(GetC(a_5860, "e", ref _ic5862[3058]), 2), GetI(GetC(a_5860, "e", ref _ic5862[3059]), 3), GetI(GetC(a_5860, "e", ref _ic5862[3060]), 4), ((V)(8D)))));
}, 1, "", true)), (Truthy((GetC(D_5115, "tail3", ref _ic5123[3065]) is var _t5935 && !Truthy(_t5935) ? _t5935 : (GtN(GetLen(GetC(D_5115, "tail3", ref _ic5123[3066])), 4D) ? V.True : V.False))) ? Call(Fn((V _arrowThis5869, int _argc5863, V _a5865, V _a5866, V _a5867, V _a5868, V[] _rest5864) => {
IC[] _ic5874 = _ic;
V Q_5870 = default;
double m_5871 = 0;
double n_5872 = 0;
V cr_5873 = default;
Q_5870 = GetC(D_5115, "tail3", ref _ic5874[3062]);
m_5871 = (ToNum(GetLen(Q_5870)) - 1D);
n_5872 = (m_5871 * 4D);
cr_5873 = Fn((V _arrowThis5886, int _argc5875, V p0_5881, V p1_5882, V p2_5883, V p3_5884, V[] _rest5876) => {
V t_5885 = default;
t_5885 = (_argc5875 > 4 ? _rest5876[0] : V.Undef);
return ((V)((0.5 * ((((2D * ToNum(p1_5882)) + ((ToNum(p2_5883) - ToNum(p0_5881)) * ToNum(t_5885))) + ((((((2D * ToNum(p0_5881)) - (5D * ToNum(p1_5882))) + (4D * ToNum(p2_5883))) - ToNum(p3_5884)) * ToNum(t_5885)) * ToNum(t_5885))) + (((ToNum(Add(((V)((((3D * ToNum(p1_5882)) - ToNum(p0_5881)) - (3D * ToNum(p2_5883))))), p3_5884)) * ToNum(t_5885)) * ToNum(t_5885)) * ToNum(t_5885))))));
}, 5, "", true);
return Array_from(Lit(ref _sh[147], _ln[147], ((V)((n_5872 + 1D)))), Fn((V _arrowThis5895, int _argc5887, V __5893, V i_5894, V _a5891, V _a5892, V[] _rest5888) => {
double u_5896 = 0;
double j_5897 = 0;
double t_5898 = 0;
V A_5899 = default;
V B_5900 = default;
V C_5901 = default;
V E2_5902 = default;
u_5896 = Min((ToNum(i_5894) / 4D), (m_5871 - 0.000001));
j_5897 = System.Math.Floor(u_5896);
t_5898 = (u_5896 - j_5897);
A_5899 = GetIdx(Q_5870, Max(0D, (j_5897 - 1D)));
B_5900 = GetIdx(Q_5870, j_5897);
C_5901 = GetIdx(Q_5870, (j_5897 + 1D));
E2_5902 = GetIdx(Q_5870, Min(m_5871, (j_5897 + 2D)));
return Arr(Call(cr_5873, V.Undef, GetI(A_5899, 0), GetI(B_5900, 0), GetI(C_5901, 0), GetI(E2_5902, 0), ((V)(t_5898))), Call(cr_5873, V.Undef, GetI(A_5899, 1), GetI(B_5900, 1), GetI(C_5901, 1), GetI(E2_5902, 1), ((V)(t_5898))), ((V)((ToNum(i_5894) / n_5872))), Call(cr_5873, V.Undef, GetI(A_5899, 2), GetI(B_5900, 2), GetI(C_5901, 2), GetI(E2_5902, 2), ((V)(t_5898))));
return default;
}, 2, "", true));
return default;
}, 0, "", true), V.Undef) : (Truthy(GetC(D_5115, "tail3", ref _ic5123[3064])) ? Array_from(Lit(ref _sh[148], _ln[148], ((V)(16D))), Fn((V _arrowThis5911, int _argc5903, V __5909, V i_5910, V _a5907, V _a5908, V[] _rest5904) => {
IC[] _ic5918 = _ic;
double s_5912 = 0;
V a_5913 = default;
V b_5914 = default;
V c_5915 = default;
V d_5916 = default;
s_5912 = (ToNum(i_5910) / 15D);
{ V _t5917 = GetC(D_5115, "tail3", ref _ic5918[3063]);
{ V _t5919 = ListOf(_t5917);
{ V _t5920 = GetIdx(_t5919, 0D);
a_5913 = _t5920; }
{ V _t5921 = GetIdx(_t5919, 1D);
b_5914 = _t5921; }
{ V _t5922 = GetIdx(_t5919, 2D);
c_5915 = _t5922; }
{ V _t5923 = GetIdx(_t5919, 3D);
d_5916 = _t5923; }
} }
return Arr(Call(cub_5141, V.Undef, GetI(a_5913, 0), GetI(b_5914, 0), GetI(c_5915, 0), GetI(d_5916, 0), ((V)(s_5912))), Call(cub_5141, V.Undef, GetI(a_5913, 1), GetI(b_5914, 1), GetI(c_5915, 1), GetI(d_5916, 1), ((V)(s_5912))), ((V)(s_5912)), Call(cub_5141, V.Undef, GetI(a_5913, 2), GetI(b_5914, 2), GetI(c_5915, 2), GetI(d_5916, 2), ((V)(s_5912))));
return default;
}, 2, "", true)) : Array_from(Lit(ref _sh[149], _ln[149], ((V)(14D))), Fn((V _arrowThis5932, int _argc5924, V __5930, V i_5931, V _a5928, V _a5929, V[] _rest5925) => {
double s_5933 = 0;
double ins_5934 = 0;
s_5933 = (ToNum(i_5931) / 13D);
ins_5934 = ((1D - H391((s_5933 / 0.18))) * 3.2);
return Arr(((V)((ToNum(Call(cub_5141, V.Undef, GetI(t0_5137, 0), GetI(t1_5138, 0), GetI(t2_5139, 0), GetI(t3_5140, 0), ((V)(s_5933)))) - ins_5934))), Add(Call(cub_5141, V.Undef, GetI(t0_5137, 1), GetI(t1_5138, 1), GetI(t2_5139, 1), GetI(t3_5140, 1), ((V)(s_5933))), ((V)((ins_5934 * 0.25)))), ((V)(s_5933)), ((V)(((-9D) - (9D * Pow(s_5933, 0.9))))));
return default;
}, 2, "", true)))), Call(parsePath_21, V.Undef, GetC(D_5115, "stripes", ref _ic5123[3067])), Call(parsePath_21, V.Undef, GetC(D_5115, "back", ref _ic5123[3068])), InvokeC(GetC(D_5115, "whiskers", ref _ic5123[3069]), "map", ref _mc5128[716], parsePath_21), InvokeC((GetC(D_5115, "tufts", ref _ic5123[3071]) is var _t5945 && Truthy(_t5945) ? _t5945 : Arr()), "map", ref _mc5128[717], Fn((V _arrowThis5943, int _argc5936, V t_5942, V _a5939, V _a5940, V _a5941, V[] _rest5937) => {
IC[] _ic5944 = _ic;
return Call(parsePath_21, V.Undef, GetC(t_5942, "d", ref _ic5944[3070]));
}, 1, "", true)), InvokeC((GetC(D_5115, "crest", ref _ic5123[3073]) is var _t5955 && Truthy(_t5955) ? _t5955 : Arr()), "map", ref _mc5128[718], Fn((V _arrowThis5953, int _argc5946, V c_5952, V _a5949, V _a5950, V _a5951, V[] _rest5947) => {
IC[] _ic5954 = _ic;
return Call(parsePath_21, V.Undef, GetC(c_5952, "d", ref _ic5954[3072]));
}, 1, "", true))), ref _ic5123[3074]);
if (Truthy(((GetC(D_5115, "mane", ref _ic5123[3075]) is var _t5956 && !Truthy(_t5956) ? _t5956 : GetC(GetC(D_5115, "mane", ref _ic5123[3076]), "hog", ref _ic5123[3077])) is var _t5957 && !Truthy(_t5957) ? _t5957 : GetC(GetC(GetC(D_5115, "mane", ref _ic5123[3078]), "hog", ref _ic5123[3079]), "coat", ref _ic5123[3080])))) {
V K_5958 = default;
V CT_5959 = default;
V HF_5960 = default;
V sa_5961 = default;
V pool_5962 = default;
V mB_5963 = default;
V back_5964 = default;
V mBF_5965 = default;
V bodyF_5966 = default;
V mHF_5967 = default;
V headF_5968 = default;
K_5958 = SetC(GetC(I_5118, "RG", ref _ic5123[3081]), "coat", Call(coatBuild_63, V.Undef, D_5115), ref _ic5123[3082]);
CT_5959 = GetC(GetC(GetC(D_5115, "mane", ref _ic5123[3083]), "hog", ref _ic5123[3084]), "coat", ref _ic5123[3085]);
HF_5960 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5116).S(")").End()));
sa_5961 = Lit(ref _sh[151], _ln[151], HF_5960, ((GetC(CT_5959, "stroke", ref _ic5123[3086]) is var _t5969 && Truthy(_t5969) ? _t5969 : GetC(GetC(D_5115, "mane", ref _ic5123[3087]), "stroke", ref _ic5123[3088])) is var _t5970 && Truthy(_t5970) ? _t5970 : ((V)("none"))), (!GetC(CT_5959, "sw", ref _ic5123[3092]).IsNullish ? GetC(CT_5959, "sw", ref _ic5123[3089]) : (GetC(GetC(D_5115, "mane", ref _ic5123[3090]), "sw", ref _ic5123[3091]) is var _t5971 && Truthy(_t5971) ? _t5971 : ((V)(0D)))), ((V)("round")), ((V)("round")));
pool_5962 = Fn((V _arrowThis5980, int _argc5972, V par_5978, V n_5979, V _a5976, V _a5977, V[] _rest5973) => {
return Array_from(Lit(ref _sh[152], _ln[152], n_5979), Fn((V _arrowThis5987, int _argc5981, V _a5983, V _a5984, V _a5985, V _a5986, V[] _rest5982) => {
IC[] _ic5989 = _ic;
V g_5988 = default;
g_5988 = Call(mk_32, V.Undef, ((V)("g")), NewObj(0).V, par_5978);
Call(mk_32, V.Undef, ((V)("path")), sa_5961, g_5988);
Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[153], _ln[153], (GetC(CT_5959, "tip", ref _ic5989[3093]) is var _t5990 && Truthy(_t5990) ? _t5990 : ((V)("#f3e2c4"))), ((V)("none"))), g_5988);
return g_5988;
return default;
}, 0, "", true));
}, 2, "", true);
SetC(GetC(GetC(E_5134, "mane", ref _ic5123[3094]), "style", ref _ic5123[3095]), "display", ((V)("none")), ref _ic5123[3096]);
mB_5963 = Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[154], _ln[154], HF_5960), GetC(pg_5133, "mane", ref _ic5123[3097]));
back_5964 = Call(pool_5962, V.Undef, GetC(pg_5133, "mane", ref _ic5123[3098]), GetLen(GetC(K_5958, "sp", ref _ic5123[3099])));
mBF_5965 = Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[155], _ln[155], HF_5960), GetC(pg_5133, "coatB", ref _ic5123[3100]));
bodyF_5966 = Call(pool_5962, V.Undef, GetC(pg_5133, "coatB", ref _ic5123[3101]), GetC(K_5958, "nB", ref _ic5123[3102]));
mHF_5967 = Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[156], _ln[156], HF_5960), GetC(pg_5133, "maneF", ref _ic5123[3103]));
headF_5968 = Call(pool_5962, V.Undef, GetC(pg_5133, "maneF", ref _ic5123[3104]), GetC(K_5958, "nH", ref _ic5123[3105]));
SetC(E_5134, "coat", Lit(ref _sh[157], _ln[157], mB_5963, back_5964, mBF_5965, bodyF_5966, mHF_5967, headF_5968), ref _ic5123[3106]);
} else {
if (Truthy((GetC(D_5115, "mane", ref _ic5123[3107]) is var _t5991 && !Truthy(_t5991) ? _t5991 : GetC(GetC(D_5115, "mane", ref _ic5123[3108]), "hog", ref _ic5123[3109])))) {
V n_5992 = default;
V HF_5993 = default;
V sa_5994 = default;
V pool_5995 = default;
SetC(GetC(I_5118, "RG", ref _ic5123[3110]), "hog", Call(hogBuild_64, V.Undef, D_5115), ref _ic5123[3111]);
n_5992 = GetLen(GetC(GetC(GetC(I_5118, "RG", ref _ic5123[3112]), "hog", ref _ic5123[3113]), "sp", ref _ic5123[3114]));
HF_5993 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5116).S(")").End()));
sa_5994 = Lit(ref _sh[158], _ln[158], HF_5993, (GetC(GetC(D_5115, "mane", ref _ic5123[3115]), "stroke", ref _ic5123[3116]) is var _t5996 && Truthy(_t5996) ? _t5996 : ((V)("none"))), (GetC(GetC(D_5115, "mane", ref _ic5123[3117]), "sw", ref _ic5123[3118]) is var _t5997 && Truthy(_t5997) ? _t5997 : ((V)(0D))), ((V)("round")), ((V)("round")));
pool_5995 = Fn((V _arrowThis6005, int _argc5998, V par_6004, V _a6001, V _a6002, V _a6003, V[] _rest5999) => {
return Array_from(Lit(ref _sh[159], _ln[159], n_5992), Fn((V _arrowThis6012, int _argc6006, V _a6008, V _a6009, V _a6010, V _a6011, V[] _rest6007) => {
return Call(mk_32, V.Undef, ((V)("path")), sa_5994, par_6004);
}, 0, "", true));
}, 1, "", true);
SetC(GetC(GetC(E_5134, "mane", ref _ic5123[3119]), "style", ref _ic5123[3120]), "display", ((V)("none")), ref _ic5123[3121]);
SetC(E_5134, "hog", Lit(ref _sh[162], _ln[162], Call(pool_5995, V.Undef, GetC(pg_5133, "mane", ref _ic5123[3122])), Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[160], _ln[160], HF_5993), GetC(pg_5133, "mane", ref _ic5123[3123])), Call(pool_5995, V.Undef, GetC(pg_5133, "mane", ref _ic5123[3124])), Call(mk_32, V.Undef, ((V)("path")), Lit(ref _sh[161], _ln[161], HF_5993), GetC(pg_5133, "maneF", ref _ic5123[3125])), Call(pool_5995, V.Undef, GetC(pg_5133, "maneF", ref _ic5123[3126]))), ref _ic5123[3127]);
}
}
}
loc_5121 = Fn((V _arrowThis6020, int _argc6013, V e_6019, V _a6016, V _a6017, V _a6018, V[] _rest6014) => {
MC[] _mc6022 = _mc;
IC[] _ic6023 = _ic;
V r_6021 = default;
r_6021 = InvokeC(wrap_5119, "getBoundingClientRect", ref _mc6022[719]);
return Lit(ref _sh[163], _ln[163], r_6021, ((V)((((ToNum(GetC(e_6019, "clientX", ref _ic6023[3128])) - ToNum(GetC(r_6021, "left", ref _ic6023[3129]))) / ToNum(GetC(r_6021, "width", ref _ic6023[3130]))) * 100D))), ((V)((((ToNum(GetC(e_6019, "clientY", ref _ic6023[3131])) - ToNum(GetC(r_6021, "top", ref _ic6023[3132]))) / ToNum(GetC(r_6021, "height", ref _ic6023[3133]))) * 100D))));
return default;
}, 1, "", true);
InvokeC(wrap_5119, "addEventListener", ref _mc5128[720], ((V)("pointermove")), Fn((V _arrowThis6031, int _argc6024, V e_6030, V _a6027, V _a6028, V _a6029, V[] _rest6025) => {
IC[] _ic6033 = _ic;
V p_6032 = default;
p_6032 = Call(loc_5121, V.Undef, e_6030);
SetC(I_5118, "ptr", Lit(ref _sh[164], _ln[164], ((V)(H393(((ToNum(GetC(p_6032, "x", ref _ic6033[3134])) - 50D) / 42D), (-1D), 1D))), ((V)(H393(((ToNum(GetC(p_6032, "y", ref _ic6033[3135])) - 46D) / 42D), (-1D), 1D)))), ref _ic6033[3136]);
if (Truthy(GetC(I_5118, "down", ref _ic6033[3137]))) {
double dx_6034 = 0;
dx_6034 = (ToNum(GetC(e_6030, "clientX", ref _ic6033[3138])) - ToNum(GetC(GetC(I_5118, "down", ref _ic6033[3139]), "cx", ref _ic6033[3140])));
if (((!(Truthy(GetC(I_5118, "drag", ref _ic6033[3141]))) && !(Truthy(GetC(I_5118, "press", ref _ic6033[3142])))) && (System.Math.Abs(dx_6034) > 10D))) {
SetC(I_5118, "drag", (true ? V.True : V.False), ref _ic6033[3143]);
Call(GV("clearTimeout", ref _ic6033[3146]), V.Undef, GetC(I_5118, "ht", ref _ic6033[3145]));
SetC(I_5118, "spinTw", V.Null, ref _ic6033[3147]);
SetC(I_5118, "spin0", GetC(I_5118, "spinOff", ref _ic6033[3148]), ref _ic6033[3149]);
}
if (Truthy(GetC(I_5118, "drag", ref _ic6033[3150]))) {
SetC(I_5118, "spinOff", Add(GetC(I_5118, "spin0", ref _ic6033[3151]), ((V)(((dx_6034 / ToNum(GetC(GetC(p_6032, "r", ref _ic6033[3152]), "width", ref _ic6033[3153]))) * 360D)))), ref _ic6033[3154]);
}
}
return default;
}, 1, "", true));
InvokeC(wrap_5119, "addEventListener", ref _mc5128[721], ((V)("pointerleave")), Fn((V _arrowThis6041, int _argc6035, V _a6037, V _a6038, V _a6039, V _a6040, V[] _rest6036) => {
IC[] _ic6042 = _ic;
SetC(I_5118, "ptr", V.Null, ref _ic6042[3155]);
return default;
}, 0, "", true));
InvokeC(wrap_5119, "addEventListener", ref _mc5128[726], ((V)("pointerdown")), Fn((V _arrowThis6050, int _argc6043, V e_6049, V _a6046, V _a6047, V _a6048, V[] _rest6044) => {
MC[] _mc6054 = _mc;
IC[] _ic6053 = _ic;
V p_6051 = default;
V n_6052 = default;
try {
InvokeC(wrap_5119, "setPointerCapture", ref _mc6054[722], GetC(e_6049, "pointerId", ref _ic6053[3156]));
} catch (System.Exception _ex6055) {
V x_6056 = default;
x_6056 = Caught(_ex6055);

}
p_6051 = Call(loc_5121, V.Undef, e_6049);
n_6052 = InvokeC(GV("performance", ref _ic6053[3157]), "now", ref _mc6054[723]);
if (!SEqS(GetC(GetC(I_5118, "cur", ref _ic6053[3158]), "name", ref _ic6053[3159]), "idle")) {
Call(setState_45, V.Undef, I_5118, ((V)("idle")), n_6052);
}
SetC(I_5118, "down", Lit(ref _sh[165], _ln[165], GetC(e_6049, "clientX", ref _ic6053[3160]), GetC(p_6051, "x", ref _ic6053[3161]), GetC(p_6051, "y", ref _ic6053[3162])), ref _ic6053[3163]);
SetC(I_5118, "drag", (false ? V.True : V.False), ref _ic6053[3164]);
Call(GV("clearTimeout", ref _ic6053[3167]), V.Undef, GetC(I_5118, "ht", ref _ic6053[3166]));
SetC(I_5118, "ht", Call(GV("setTimeout", ref _ic6053[3178]), V.Undef, Fn((V _arrowThis6073, int _argc6067, V _a6069, V _a6070, V _a6071, V _a6072, V[] _rest6068) => {
MC[] _mc6076 = _mc;
IC[] _ic6074 = _ic;
if (Truthy((GetC(I_5118, "down", ref _ic6074[3173]) is var _t6075 && !Truthy(_t6075) ? _t6075 : (!(Truthy(GetC(I_5118, "drag", ref _ic6074[3174]))) ? V.True : V.False)))) {
SetC(I_5118, "press", (true ? V.True : V.False), ref _ic6074[3175]);
SetC(I_5118, "pressT", InvokeC(GV("performance", ref _ic6074[3176]), "now", ref _mc6076[725]), ref _ic6074[3177]);
}
return default;
}, 0, "", true), ((V)(170D))), ref _ic6053[3179]);
return default;
}, 1, "", true));
up_5122 = Fn((V _arrowThis6083, int _argc6077, V _a6079, V _a6080, V _a6081, V _a6082, V[] _rest6078) => {
MC[] _mc6086 = _mc;
IC[] _ic6085 = _ic;
V n_6084 = default;
if (!(Truthy(GetC(I_5118, "down", ref _ic6085[3180])))) {
return default;
}
Call(GV("clearTimeout", ref _ic6085[3183]), V.Undef, GetC(I_5118, "ht", ref _ic6085[3182]));
n_6084 = InvokeC(GV("performance", ref _ic6085[3184]), "now", ref _mc6086[727]);
if (Truthy(GetC(I_5118, "drag", ref _ic6085[3185]))) {
SetC(I_5118, "spinTw", Lit(ref _sh[166], _ln[166], GetC(I_5118, "spinOff", ref _ic6085[3186]), ((V)((Round((ToNum(GetC(I_5118, "spinOff", ref _ic6085[3187])) / 360D)) * 360D))), n_6084, ((V)(650D))), ref _ic6085[3188]);
} else {
if (Truthy(GetC(I_5118, "press", ref _ic6085[3189]))) {
V RS_6087 = default;
SetC(I_5118, "press", (false ? V.True : V.False), ref _ic6085[3190]);
RS_6087 = ((GetC(I_5118, "key", ref _ic6085[3191]) is var _t6088 && !Truthy(_t6088) ? _t6088 : GetK(REL_99, GetC(I_5118, "key", ref _ic6085[3192]))) is var _t6089 && Truthy(_t6089) ? _t6089 : RELEASE_39);
PushC(GetC(I_5118, "shots", ref _ic6085[3193]), ref _mc6086[728], Lit(ref _sh[167], _ln[167], RS_6087, n_6084));
InvokeC((GetC(RS_6087, "em", ref _ic6085[3194]) is var _t6098 && Truthy(_t6098) ? _t6098 : Arr()), "forEach", ref _mc6086[729], Fn((V _arrowThis6097, int _argc6090, V m_6096, V _a6093, V _a6094, V _a6095, V[] _rest6091) => {
return Call(emit_51, V.Undef, I_5118, GetI(m_6096, 0), GetI(m_6096, 1), GetI(m_6096, 2));
}, 1, "", true));
} else {
V nm_6099 = default;
nm_6099 = ((V)(JsStrBuf.Begin().S("poke_").V(Call(region_48, V.Undef, I_5118, GetC(GetC(I_5118, "down", ref _ic6085[3195]), "x", ref _ic6085[3196]), GetC(GetC(I_5118, "down", ref _ic6085[3197]), "y", ref _ic6085[3198]))).End()));
PushC(GetC(I_5118, "shots", ref _ic6085[3203]), ref _mc6086[730], Lit(ref _sh[168], _ln[168], DENT_44, n_6084, GetC(GetC(I_5118, "down", ref _ic6085[3199]), "x", ref _ic6085[3200]), GetC(GetC(I_5118, "down", ref _ic6085[3201]), "y", ref _ic6085[3202])));
if (Truthy(GetK(STATES_38, nm_6099))) {
V tp_6100 = default;
tp_6100 = GetC(GetK(STATES_38, nm_6099), "tap", ref _ic6085[3204]);
SetC(GetK(STATES_38, nm_6099), "tap", V.Null, ref _ic6085[3205]);
Call(setState_45, V.Undef, I_5118, nm_6099, n_6084);
SetC(GetK(STATES_38, nm_6099), "tap", tp_6100, ref _ic6085[3206]);
} else {
Call(poke_47, V.Undef, I_5118, GetC(GetC(I_5118, "down", ref _ic6085[3207]), "x", ref _ic6085[3208]), GetC(GetC(I_5118, "down", ref _ic6085[3209]), "y", ref _ic6085[3210]), n_6084);
}
}
}
SetC(I_5118, "down", V.Null, ref _ic6085[3211]);
SetC(I_5118, "drag", (false ? V.True : V.False), ref _ic6085[3212]);
return default;
}, 0, "", true);
InvokeC(wrap_5119, "addEventListener", ref _mc5128[731], ((V)("pointerup")), up_5122);
InvokeC(wrap_5119, "addEventListener", ref _mc5128[732], ((V)("pointercancel")), up_5122);
InvokeC(ALL_65, "add", ref _mc5128[733], I_5118);
Call(applyLook_86, V.Undef, I_5118);
Call(kick_70, V.Undef);
Call(tick_59, V.Undef, I_5118, now_5117, ((V)(0.016)));
return SetC(GetC(GV("window", ref _ic5123[3229]), "RiveRig", ref _ic5123[3230]), "_last", NewObj(7).Put("play", Fn((V _arrowThis6108, int _argc6101, V n_6107, V _a6104, V _a6105, V _a6106, V[] _rest6102) => {
MC[] _mc6110 = _mc;
IC[] _ic6109 = _ic;
return Call(setState_45, V.Undef, I_5118, n_6107, InvokeC(GV("performance", ref _ic6109[3213]), "now", ref _mc6110[734]));
}, 1, "play", true)).Put("ext", Fn((V _arrowThis6118, int _argc6111, V o_6117, V _a6114, V _a6115, V _a6116, V[] _rest6112) => {
IC[] _ic6119 = _ic;
SetC(I_5118, "ext", o_6117, ref _ic6119[3214]);
return default;
}, 1, "ext", true)).Put("light", Fn((V _arrowThis6127, int _argc6120, V L_6126, V _a6123, V _a6124, V _a6125, V[] _rest6121) => {
MC[] _mc6130 = _mc;
IC[] _ic6129 = _ic;
SetC(I_5118, "sceneL", (L_6126 is var _t6128 && Truthy(_t6128) ? _t6128 : V.Null), ref _ic6129[3215]);
Call(applyLook_86, V.Undef, I_5118);
Call(tick_59, V.Undef, I_5118, InvokeC(GV("performance", ref _ic6129[3216]), "now", ref _mc6130[735]), ((V)(0.016)));
return default;
}, 1, "light", true)).Put("destroy", Fn((V _arrowThis6137, int _argc6131, V _a6133, V _a6134, V _a6135, V _a6136, V[] _rest6132) => {
MC[] _mc6138 = _mc;
IC[] _ic6139 = _ic;
InvokeC(ALL_65, "delete", ref _mc6138[736], I_5118);
Call(GV("clearTimeout", ref _ic6139[3219]), V.Undef, GetC(I_5118, "ht", ref _ic6139[3218]));
SetC(host_5111, "innerHTML", ((V)("")), ref _ic6139[3220]);
return default;
}, 0, "destroy", true)).Put("_pose", Fn((V _arrowThis6148, int _argc6140, V name_6146, V t_6147, V _a6144, V _a6145, V[] _rest6141) => {
MC[] _mc6151 = _mc;
IC[] _ic6150 = _ic;
V n_6149 = default;
n_6149 = InvokeC(GV("performance", ref _ic6150[3221]), "now", ref _mc6151[737]);
SetC(I_5118, "cur", Lit(ref _sh[169], _ln[169], name_6146, ((V)((ToNum(n_6149) - ToNum(t_6147))))), ref _ic6150[3222]);
SetC(I_5118, "prev", V.Null, ref _ic6150[3223]);
SetC(I_5118, "shots", Arr(), ref _ic6150[3224]);
SetC(GetC(I_5118, "flw", ref _ic6150[3225]), "v", ((V)(0D)), ref _ic6150[3226]);
Call(tick_59, V.Undef, I_5118, n_6149, ((V)(0.016)));
return default;
}, 2, "_pose", true)).Getter("state", Fn((V _self6152, int _argc6153, V _a6155, V _a6156, V _a6157, V _a6158, V[] _rest6154) => {
IC[] _ic6159 = _ic;
if (_self6152.IsNullish) _self6152 = GlobalV;
return GetC(GetC(I_5118, "cur", ref _ic6159[3227]), "name", ref _ic6159[3228]);
return default;
}, 0, "state", false)).Put("_I", I_5118).V, ref _ic5123[3231]);
return default;
}, 3, "mount", false);
if (Truthy(GetC(GV("window", ref _ic6160[3232]), "RiveRig", ref _ic6160[3233]))) {
return default;
}
FAB_8 = V.Null;
NS_10 = ((V)("http://www.w3.org/2000/svg"));
D2R_11 = (System.Math.PI / 180D);
TAU_12 = (System.Math.PI * 2D);
clamp_13 = KnownFn(Fn((V _arrowThis6167, int _argc6161, V v_396, V a_394, V b_395, V _a6166, V[] _rest6162) => {
return ((V)(Max(ToNum(a_394), Min(ToNum(b_395), ToNum(v_396)))));
}, 3, "", true), 1);
r2_14 = KnownFn(Fn((V _arrowThis6174, int _argc6168, V n_398, V _a6171, V _a6172, V _a6173, V[] _rest6169) => {
return ((V)((Round((ToNum(n_398) * 100D)) / 100D)));
}, 1, "", true), 3);
lerp_15 = KnownFn(Fn((V _arrowThis6181, int _argc6175, V a_2259, V b_2260, V t_2261, V _a6180, V[] _rest6176) => {
return Add(a_2259, ((V)(((ToNum(b_2260) - ToNum(a_2259)) * ToNum(t_2261)))));
}, 3, "", true), 4);
SM_16 = KnownFn(Fn((V _arrowThis6188, int _argc6182, V x_392, V _a6185, V _a6186, V _a6187, V[] _rest6183) => {
x_392 = ((V)(H393(ToNum(x_392), 0D, 1D)));
return ((V)(((ToNum(x_392) * ToNum(x_392)) * (3D - (2D * ToNum(x_392))))));
return default;
}, 1, "", true), 2);
bez_17 = Fn((V _arrowThis6199, int _argc6189, V x1_6195, V y1_6196, V x2_6197, V y2_6198, V[] _rest6190) => {
double cx_6200 = 0;
double bx_6201 = 0;
double ax_6202 = 0;
double cy_6203 = 0;
double by_6204 = 0;
double ay_6205 = 0;
V X_6206 = default;
V dX_6207 = default;
V Y_6208 = default;
cx_6200 = (3D * ToNum(x1_6195));
bx_6201 = ((3D * (ToNum(x2_6197) - ToNum(x1_6195))) - cx_6200);
ax_6202 = ((1D - cx_6200) - bx_6201);
cy_6203 = (3D * ToNum(y1_6196));
by_6204 = ((3D * (ToNum(y2_6198) - ToNum(y1_6196))) - cy_6203);
ay_6205 = ((1D - cy_6203) - by_6204);
X_6206 = Fn((V _arrowThis6216, int _argc6209, V t_6215, V _a6212, V _a6213, V _a6214, V[] _rest6210) => {
return ((V)((((((ax_6202 * ToNum(t_6215)) + bx_6201) * ToNum(t_6215)) + cx_6200) * ToNum(t_6215))));
}, 1, "", true);
dX_6207 = Fn((V _arrowThis6224, int _argc6217, V t_6223, V _a6220, V _a6221, V _a6222, V[] _rest6218) => {
return ((V)((((((3D * ax_6202) * ToNum(t_6223)) + (2D * bx_6201)) * ToNum(t_6223)) + cx_6200)));
}, 1, "", true);
Y_6208 = Fn((V _arrowThis6232, int _argc6225, V t_6231, V _a6228, V _a6229, V _a6230, V[] _rest6226) => {
return ((V)((((((ay_6205 * ToNum(t_6231)) + by_6204) * ToNum(t_6231)) + cy_6203) * ToNum(t_6231))));
}, 1, "", true);
return Fn((V _arrowThis6240, int _argc6233, V x_6239, V _a6236, V _a6237, V _a6238, V[] _rest6234) => {
V t_6241 = default;
if (LeN(x_6239, 0D)) {
return ((V)(0D));
}
if (GeN(x_6239, 1D)) {
return ((V)(1D));
}
t_6241 = x_6239;
{
double i_6242 = 0;
i_6242 = 0D;
while (true) {
if (!((i_6242 < 8D))) break;
V d_6244 = default;
d_6244 = Call(dX_6207, V.Undef, t_6241);
if ((System.Math.Abs(ToNum(d_6244)) < 0.00001)) {
break;
}
t_6241 = ((V)(H393((ToNum(t_6241) - ((ToNum(Call(X_6206, V.Undef, t_6241)) - ToNum(x_6239)) / ToNum(d_6244))), 0D, 1D)));
i_6242++;
}
}
return Call(Y_6208, V.Undef, t_6241);
return default;
}, 1, "", true);
return default;
}, 4, "", true);
EZ_18 = Lit(ref _sh[170], _ln[170], Fn((V _arrowThis6252, int _argc6245, V x_6251, V _a6248, V _a6249, V _a6250, V[] _rest6246) => {
return x_6251;
}, 1, "l", true), Call(bez_17, V.Undef, ((V)(0.45)), ((V)(0D)), ((V)(0.55)), ((V)(1D))), Call(bez_17, V.Undef, ((V)(0.37)), ((V)(0D)), ((V)(0.63)), ((V)(1D))), Fn((V _arrowThis6260, int _argc6253, V x_6259, V _a6256, V _a6257, V _a6258, V[] _rest6254) => {
return ((V)((1D - Pow((1D - ToNum(x_6259)), 2.4))));
}, 1, "o", true), Fn((V _arrowThis6268, int _argc6261, V x_6267, V _a6264, V _a6265, V _a6266, V[] _rest6262) => {
return ((V)(Pow(ToNum(x_6267), 2.2)));
}, 1, "i", true), Call(bez_17, V.Undef, ((V)(0.34)), ((V)(1.45)), ((V)(0.64)), ((V)(1D))));
kv_19 = Fn((V _arrowThis6277, int _argc6269, V K_6275, V t_6276, V _a6273, V _a6274, V[] _rest6270) => {
if (Le(t_6276, GetI(GetI(K_6275, 0), 0))) {
return GetI(GetI(K_6275, 0), 1);
}
{
double i_6278 = 0;
i_6278 = 1D;
while (true) {
if (!(Lt(((V)(i_6278)), GetLen(K_6275)))) break;
V b_6280 = default;
b_6280 = GetIdx(K_6275, i_6278);
if (Le(t_6276, GetI(b_6280, 0))) {
V a_6281 = default;
a_6281 = GetIdx(K_6275, (i_6278 - 1D));
return Add(GetI(a_6281, 1), ((V)(((ToNum(GetI(b_6280, 1)) - ToNum(GetI(a_6281, 1))) * ToNum(InvokeK(EZ_18, (GetI(b_6280, 2) is var _t6282 && Truthy(_t6282) ? _t6282 : ((V)("io"))), ((V)(((ToNum(t_6276) - ToNum(GetI(a_6281, 0))) / Max(1D, (ToNum(GetI(b_6280, 0)) - ToNum(GetI(a_6281, 0)))))))))))));
}
i_6278++;
}
}
return GetI(GetIdx(K_6275, (ToNum(GetLen(K_6275)) - 1D)), 1);
return default;
}, 2, "", true);
Fol_20 = ClassOf(Fn((V _self6283, int _argc6284, V v_6290, V w_6291, V z_6292, V _a6289, V[] _rest6285) => {
IC[] _ic6294 = _ic;
if (_self6283.IsNullish) _self6283 = GlobalV;
SetC(_self6283, "v", (v_6290 is var _t6293 && Truthy(_t6293) ? _t6293 : ((V)(0D))), ref _ic6294[3234]);
SetC(_self6283, "d", ((V)(0D)), ref _ic6294[3235]);
SetC(_self6283, "w", w_6291, ref _ic6294[3236]);
SetC(_self6283, "z", (z_6292.IsNullish ? ((V)(1D)) : z_6292), ref _ic6294[3237]);
return default;
}, 3, "Fol", false)).Method("step", Fn((V _self6295, int _argc6296, V t_6302, V dt_6303, V _a6300, V _a6301, V[] _rest6297) => {
IC[] _ic6308 = _ic;
double n_6304 = 0;
double h_6305 = 0;
if (_self6295.IsNullish) _self6295 = GlobalV;
n_6304 = Max(1D, System.Math.Ceiling((ToNum(dt_6303) / 0.006)));
h_6305 = (ToNum(dt_6303) / n_6304);
{
double i_6306 = 0;
i_6306 = 0D;
while (true) {
if (!((i_6306 < n_6304))) break;
OpSetC(_self6295, "d", 0, ((V)(((((ToNum(GetC(_self6295, "w", ref _ic6308[3238])) * ToNum(GetC(_self6295, "w", ref _ic6308[3239]))) * (ToNum(t_6302) - ToNum(GetC(_self6295, "v", ref _ic6308[3240])))) - (((2D * ToNum(GetC(_self6295, "z", ref _ic6308[3241]))) * ToNum(GetC(_self6295, "w", ref _ic6308[3242]))) * ToNum(GetC(_self6295, "d", ref _ic6308[3243])))) * h_6305))), ref _ic6308[3244]);
OpSetC(_self6295, "v", 0, ((V)((ToNum(GetC(_self6295, "d", ref _ic6308[3245])) * h_6305))), ref _ic6308[3246]);
i_6306++;
}
}
return GetC(_self6295, "v", ref _ic6308[3247]);
return default;
}, 2, "step", false)).V;
ellS_22 = Fn((V _arrowThis6321, int _argc6309, V cx_6315, V cy_6316, V rx_6317, V ry_6318, V[] _rest6310) => {
MC[] _mc6347 = _mc;
double k_6322 = 0;
double c_6323 = 0;
double s_6324 = 0;
V P_6325 = default;
V @out_6326 = default;
V rot_6319 = default;
V n_6320 = default;
rot_6319 = (_argc6309 > 4 ? _rest6310[0] : V.Undef);
n_6320 = (_argc6309 > 5 ? _rest6310[1] : V.Undef);
n_6320 = (n_6320 is var _t6327 && Truthy(_t6327) ? _t6327 : ((V)(8D)));
k_6322 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6320)))));
c_6323 = FdLibm.Cos((ToNum((rot_6319 is var _t6328 && Truthy(_t6328) ? _t6328 : ((V)(0D)))) * D2R_11));
s_6324 = FdLibm.Sin((ToNum((rot_6319 is var _t6329 && Truthy(_t6329) ? _t6329 : ((V)(0D)))) * D2R_11));
P_6325 = FnTup((V _arrowThis6338, int _argc6330, V x_6336, V y_6337, V _a6334, V _a6335, V[] _rest6331) => {
return new Tup(((V)((ToNum(Add(cx_6315, ((V)((ToNum(x_6336) * c_6323))))) - (ToNum(y_6337) * s_6324)))), Add(Add(cy_6316, ((V)((ToNum(x_6336) * s_6324)))), ((V)((ToNum(y_6337) * c_6323)))));
}, 2, "", true);
@out_6326 = Arr(Lit(ref _sh[171], _ln[171], ((V)("M")), Arr(Call(P_6325, V.Undef, rx_6317, ((V)(0D))))));
{
double i_6339 = 0;
i_6339 = 0D;
while (true) {
if (!(Lt(((V)(i_6339)), n_6320))) break;
double a0_6341 = 0;
double a1_6342 = 0;
double c0_6343 = 0;
double s0_6344 = 0;
double c1_6345 = 0;
double s1_6346 = 0;
a0_6341 = ((i_6339 / ToNum(n_6320)) * TAU_12);
a1_6342 = (((i_6339 + 1D) / ToNum(n_6320)) * TAU_12);
c0_6343 = FdLibm.Cos(a0_6341);
s0_6344 = FdLibm.Sin(a0_6341);
c1_6345 = FdLibm.Cos(a1_6342);
s1_6346 = FdLibm.Sin(a1_6342);
PushC(@out_6326, ref _mc6347[738], Lit(ref _sh[172], _ln[172], ((V)("C")), Arr(Call(P_6325, V.Undef, ((V)((ToNum(rx_6317) * (c0_6343 - (k_6322 * s0_6344))))), ((V)((ToNum(ry_6318) * (s0_6344 + (k_6322 * c0_6343)))))), Call(P_6325, V.Undef, ((V)((ToNum(rx_6317) * (c1_6345 + (k_6322 * s1_6346))))), ((V)((ToNum(ry_6318) * (s1_6346 - (k_6322 * c1_6345)))))), Call(P_6325, V.Undef, ((V)((ToNum(rx_6317) * c1_6345))), ((V)((ToNum(ry_6318) * s1_6346)))))));
i_6339++;
}
}
PushC(@out_6326, ref _mc6347[739], Lit(ref _sh[173], _ln[173], ((V)("Z"))));
return @out_6326;
return default;
}, 6, "", true);
furRing_23 = Fn((V _arrowThis6356, int _argc6348, V d_6354, V E_6355, V _a6352, V _a6353, V[] _rest6349) => {
MC[] _mc6373 = _mc;
IC[] _ic6383 = _ic;
V n_6357 = default;
V cx_6358 = default;
V cy_6359 = default;
V rx_6360 = default;
V ry0_6361 = default;
V ry_6362 = default;
V v_6363 = default;
V pol_6364 = default;
V V_6365 = default;
V Pk_6366 = default;
V p0_6367 = default;
V wrap_6368 = default;
V Vs_6369 = default;
V vfn_6370 = default;
V T_6371 = default;
V T2_6372 = default;
n_6357 = GetLen((InvokeC(d_6354, "match", ref _mc6373[740], NewRegExp(RX8, "Q", "g")) is var _t6374 && Truthy(_t6374) ? _t6374 : Arr()));
if (Truthy(((LtN(n_6357, 8D) ? V.True : V.False) is var _t6375 && Truthy(_t6375) ? _t6375 : InvokeC(NewRegExp(RX10, "[CLAHVS]", "i"), "test", ref _mc6373[742], InvokeC(d_6354, "replace", ref _mc6373[741], NewRegExp(RX9, "[MQZ]", "g"), ((V)(""))))))) {
return V.Null;
}
{ V _t6376 = E_6355;
{ V _t6377 = ListOf(_t6376);
{ V _t6378 = GetIdx(_t6377, 0D);
cx_6358 = _t6378; }
{ V _t6379 = GetIdx(_t6377, 1D);
cy_6359 = _t6379; }
{ V _t6380 = GetIdx(_t6377, 2D);
rx_6360 = _t6380; }
{ V _t6381 = GetIdx(_t6377, 3D);
ry0_6361 = _t6381; }
} }
ry_6362 = (ry0_6361 is var _t6382 && Truthy(_t6382) ? _t6382 : rx_6360);
v_6363 = InvokeC((InvokeC(d_6354, "match", ref _mc6373[743], NewRegExp(RX11, "-?\\d+\\.?\\d*", "g")) is var _t6384 && Truthy(_t6384) ? _t6384 : Arr()), "map", ref _mc6373[744], GV("Number", ref _ic6383[3248]));
pol_6364 = FnTup((V _arrowThis6393, int _argc6385, V x_6391, V y_6392, V _a6389, V _a6390, V[] _rest6386) => {
return new Tup(((V)(FdLibm.Atan2(((ToNum(x_6391) - ToNum(cx_6358)) / ToNum(rx_6360)), ((-(ToNum(y_6392) - ToNum(cy_6359))) / ToNum(ry_6362))))), ((V)(Hypot(((ToNum(x_6391) - ToNum(cx_6358)) / ToNum(rx_6360)), ((ToNum(y_6392) - ToNum(cy_6359)) / ToNum(ry_6362))))));
}, 2, "", true);
V_6365 = Arr();
Pk_6366 = Arr();
p0_6367 = Arr(GetI(v_6363, 0), GetI(v_6363, 1));
{
double k_6394 = 0;
k_6394 = 2D;
while (true) {
if (!(Lt(((V)((k_6394 + 3D))), GetLen(v_6363)))) break;
Tup c_6396 = default;
V p1_6397 = default;
V best_6398 = default;
c_6396 = new Tup(GetIdx(v_6363, k_6394), GetIdx(v_6363, (k_6394 + 1D)));
p1_6397 = Arr(GetIdx(v_6363, (k_6394 + 2D)), GetIdx(v_6363, (k_6394 + 3D)));
PushC(V_6365, ref _mc6373[745], Call(pol_6364, V.Undef, GetI(p0_6367, 0), GetI(p0_6367, 1)));
best_6398 = V.Null;
{
double i_6399 = 0;
i_6399 = 1D;
while (true) {
if (!((i_6399 < 20D))) break;
double t_6401 = 0;
double u_6402 = 0;
V q_6403 = default;
t_6401 = (i_6399 / 20D);
u_6402 = (1D - t_6401);
q_6403 = Call(pol_6364, V.Undef, ((V)(((((u_6402 * u_6402) * ToNum(GetI(p0_6367, 0))) + (((2D * u_6402) * t_6401) * ToNum(c_6396.Get(0)))) + ((t_6401 * t_6401) * ToNum(GetI(p1_6397, 0)))))), ((V)(((((u_6402 * u_6402) * ToNum(GetI(p0_6367, 1))) + (((2D * u_6402) * t_6401) * ToNum(c_6396.Get(1)))) + ((t_6401 * t_6401) * ToNum(GetI(p1_6397, 1)))))));
if ((!(Truthy(best_6398)) || Gt(GetI(q_6403, 1), GetI(best_6398, 1)))) {
best_6398 = q_6403;
}
i_6399++;
}
}
PushC(Pk_6366, ref _mc6373[746], best_6398);
p0_6367 = p1_6397;
k_6394 = (k_6394 + 4D);
}
}
wrap_6368 = Fn((V _arrowThis6411, int _argc6404, V a_6410, V _a6407, V _a6408, V _a6409, V[] _rest6405) => {
return ((V)(FdLibm.Atan2(FdLibm.Sin(ToNum(a_6410)), FdLibm.Cos(ToNum(a_6410)))));
}, 1, "", true);
Vs_6369 = InvokeC(InvokeC(V_6365, "slice", ref _mc6373[747]), "sort", ref _mc6373[748], Fn((V _arrowThis6420, int _argc6412, V a_6418, V b_6419, V _a6416, V _a6417, V[] _rest6413) => {
return ((V)((ToNum(GetI(a_6418, 0)) - ToNum(GetI(b_6419, 0)))));
}, 2, "", true));
vfn_6370 = Fn((V _arrowThis6428, int _argc6421, V th_6427, V _a6424, V _a6425, V _a6426, V[] _rest6422) => {
th_6427 = ((V)(H6429(ToNum(th_6427))));
{
double i_6430 = 0;
i_6430 = 0D;
while (true) {
if (!(Lt(((V)(i_6430)), GetLen(Vs_6369)))) break;
V a_6432 = default;
V b_6433 = default;
double span_6434 = 0;
double o_6435 = 0;
a_6432 = GetIdx(Vs_6369, i_6430);
b_6433 = GetIdx(Vs_6369, ((i_6430 + 1D) % ToNum(GetLen(Vs_6369))));
span_6434 = H6429((ToNum(GetI(b_6433, 0)) - ToNum(GetI(a_6432, 0))));
if ((span_6434 <= 0D)) {
span_6434 = (span_6434 + TAU_12);
}
o_6435 = H6429((ToNum(th_6427) - ToNum(GetI(a_6432, 0))));
if ((o_6435 < 0D)) {
o_6435 = (o_6435 + TAU_12);
}
if ((o_6435 <= span_6434)) {
return Add(GetI(a_6432, 1), ((V)((((ToNum(GetI(b_6433, 1)) - ToNum(GetI(a_6432, 1))) * o_6435) / span_6434))));
}
i_6430++;
}
}
return GetI(GetI(Vs_6369, 0), 1);
return default;
}, 1, "", true);
T_6371 = InvokeC(Pk_6366, "map", ref _mc6373[749], Fn((V _arrowThis6444, int _argc6436, V q_6442, V i_6443, V _a6440, V _a6441, V[] _rest6437) => {
V pv_6445 = default;
V nx_6446 = default;
double dl_6447 = 0;
double vv_6448 = 0;
double lo_6449 = 0;
V hi_6450 = default;
double r_6451 = 0;
pv_6445 = GetIdx(Pk_6366, (ToNum(Add(((V)((ToNum(i_6443) - 1D))), n_6357)) % ToNum(n_6357)));
nx_6446 = GetIdx(Pk_6366, (ToNum(Add(i_6443, ((V)(1D)))) % ToNum(n_6357)));
dl_6447 = ((System.Math.Abs(H6429((ToNum(GetI(q_6442, 0)) - ToNum(GetI(pv_6445, 0))))) + System.Math.Abs(H6429((ToNum(GetI(nx_6446, 0)) - ToNum(GetI(q_6442, 0)))))) / 4D);
vv_6448 = (ToNum(Add(Call(vfn_6370, V.Undef, ((V)((ToNum(GetI(q_6442, 0)) - dl_6447)))), Call(vfn_6370, V.Undef, Add(GetI(q_6442, 0), ((V)(dl_6447)))))) / 2D);
lo_6449 = 0.001;
hi_6450 = GetI(q_6442, 1);
{
double it_6452 = 0;
it_6452 = 0D;
while (true) {
if (!((it_6452 < 40D))) break;
double r_6454 = 0;
double D0_6455 = 0;
double f_6456 = 0;
r_6454 = (ToNum(Add(((V)(lo_6449)), hi_6450)) / 2D);
D0_6455 = (ToNum(GetI(q_6442, 1)) - r_6454);
f_6456 = (((D0_6455 * FdLibm.Cos(dl_6447)) + System.Math.Sqrt(Max(0D, ((r_6454 * r_6454) - (((D0_6455 * D0_6455) * FdLibm.Sin(dl_6447)) * FdLibm.Sin(dl_6447)))))) - vv_6448);
if ((f_6456 > 0D)) {
hi_6450 = ((V)(r_6454));
} else {
lo_6449 = r_6454;
}
it_6452++;
}
}
r_6451 = (ToNum(Add(((V)(lo_6449)), hi_6450)) / 2D);
return Lit(ref _sh[174], _ln[174], GetI(q_6442, 0), ((V)((ToNum(GetI(q_6442, 1)) - r_6451))), ((V)(r_6451)));
return default;
}, 2, "", true));
T2_6372 = InvokeC(T_6371, "map", ref _mc6373[750], Fn((V _arrowThis6465, int _argc6457, V t_6463, V i_6464, V _a6461, V _a6462, V[] _rest6458) => {
IC[] _ic6467 = _ic;
V u_6466 = default;
u_6466 = GetIdx(T_6371, (ToNum(Add(i_6464, ((V)(1D)))) % ToNum(n_6357)));
return Lit(ref _sh[175], _ln[175], Add(GetC(t_6463, "th", ref _ic6467[3249]), ((V)((H6429((ToNum(GetC(u_6466, "th", ref _ic6467[3250])) - ToNum(GetC(t_6463, "th", ref _ic6467[3251])))) / 2D)))), ((V)((ToNum(Add(GetC(t_6463, "D", ref _ic6467[3252]), GetC(u_6466, "D", ref _ic6467[3253]))) / 2D))), ((V)((ToNum(Add(GetC(t_6463, "r", ref _ic6467[3254]), GetC(u_6466, "r", ref _ic6467[3255]))) / 2D))));
return default;
}, 2, "", true));
return Lit(ref _sh[176], _ln[176], Arr(Arr(((V)((System.Math.PI / 2D))), T_6371), Arr(((V)(0D)), T_6371), Arr(((V)((System.Math.PI / 4D))), T2_6372), Arr(((V)(((3D * System.Math.PI) / 4D))), T2_6372)), cx_6358, cy_6359, rx_6360, ry_6362, vfn_6370, n_6357);
return default;
}, 2, "", true);
furPts_24 = Fn((V _arrowThis6476, int _argc6468, V F_6474, V yaw_6475, V _a6472, V _a6473, V[] _rest6469) => {
MC[] _mc6507 = _mc;
IC[] _ic6506 = _ic;
double M_6477 = 0;
V @out_6478 = default;
V C_6479 = default;
M_6477 = 168D;
@out_6478 = Arr();
C_6479 = Arr();
InvokeC(GetC(F_6474, "R", ref _ic6506[3261]), "forEach", ref _mc6507[753], Fn((V _arrowThis6491, int _argc6480, V _a6482, V _a6483, V _a6484, V _a6485, V[] _rest6481) => {
MC[] _mc6505 = _mc;
double xs_6492 = 0;
V l0_6488 = default;
V T_6490 = default;
{ V _t6486 = ListOf(_a6482);
{ V _t6487 = GetIdx(_t6486, 0D);
l0_6488 = _t6487; }
{ V _t6489 = GetIdx(_t6486, 1D);
T_6490 = _t6489; }
}
xs_6492 = FdLibm.Sin(ToNum(Add(l0_6488, yaw_6475)));
InvokeC(T_6490, "forEach", ref _mc6505[752], Fn((V _arrowThis6500, int _argc6493, V t_6499, V _a6496, V _a6497, V _a6498, V[] _rest6494) => {
MC[] _mc6504 = _mc;
IC[] _ic6503 = _ic;
double x_6501 = 0;
double y_6502 = 0;
x_6501 = ((FdLibm.Sin(ToNum(GetC(t_6499, "th", ref _ic6503[3256]))) * ToNum(GetC(t_6499, "D", ref _ic6503[3257]))) * xs_6492);
y_6502 = (FdLibm.Cos(ToNum(GetC(t_6499, "th", ref _ic6503[3258]))) * ToNum(GetC(t_6499, "D", ref _ic6503[3259])));
PushC(C_6479, ref _mc6504[751], Lit(ref _sh[177], _ln[177], ((V)(Hypot(x_6501, y_6502))), ((V)(FdLibm.Atan2(x_6501, y_6502))), GetC(t_6499, "r", ref _ic6503[3260])));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
{
double i_6508 = 0;
i_6508 = 0D;
while (true) {
if (!((i_6508 < M_6477))) break;
double th_6510 = 0;
double rho_6511 = 0;
th_6510 = ((i_6508 / M_6477) * TAU_12);
rho_6511 = (ToNum(InvokeC(F_6474, "vfn", ref _mc6507[754], ((V)(th_6510)))) * 0.995);
{
foreach (V _k6512 in new JsIter(C_6479)) {
V q_6513 = default;
q_6513 = _k6512;
double dl_6514 = 0;
double sn_6515 = 0;
dl_6514 = (th_6510 - ToNum(GetC(q_6513, "ph", ref _ic6506[3262])));
sn_6515 = (ToNum(GetC(q_6513, "s", ref _ic6506[3263])) * FdLibm.Sin(dl_6514));
if ((Lt(((V)(System.Math.Abs(sn_6515))), GetC(q_6513, "r", ref _ic6506[3264])) && (FdLibm.Cos(dl_6514) > 0D))) {
double e_6516 = 0;
e_6516 = ((ToNum(GetC(q_6513, "s", ref _ic6506[3265])) * FdLibm.Cos(dl_6514)) + System.Math.Sqrt(((ToNum(GetC(q_6513, "r", ref _ic6506[3266])) * ToNum(GetC(q_6513, "r", ref _ic6506[3267]))) - (sn_6515 * sn_6515))));
if ((e_6516 > rho_6511)) {
rho_6511 = e_6516;
}
}
}
}
PushC(@out_6478, ref _mc6507[755], Arr(Add(GetC(F_6474, "cx", ref _ic6506[3268]), ((V)(((ToNum(GetC(F_6474, "rx", ref _ic6506[3269])) * rho_6511) * FdLibm.Sin(th_6510))))), ((V)((ToNum(GetC(F_6474, "cy", ref _ic6506[3270])) - ((ToNum(GetC(F_6474, "ry", ref _ic6506[3271])) * rho_6511) * FdLibm.Cos(th_6510)))))));
i_6508++;
}
}
return @out_6478;
return default;
}, 2, "", true);
toD_25 = Fn((V _arrowThis6525, int _argc6517, V segs_6523, V F_6524, V _a6521, V _a6522, V[] _rest6518) => {
IC[] _ic6529 = _ic;
JsStrBuf s_6526 = null;
s_6526 = JsStrBuf.Local("");
{
foreach (V _k6527 in new JsIter(segs_6523)) {
V g_6528 = default;
g_6528 = _k6527;
if (SEqS(GetC(g_6528, "c", ref _ic6529[3272]), "Z")) {
s_6526.S("Z");
continue;
}
s_6526.V(GetC(g_6528, "c", ref _ic6529[3273]));
{
foreach (V _k6530 in new JsIter(GetC(g_6528, "p", ref _ic6529[3274]))) {
V p_6531 = default;
p_6531 = _k6530;
Tup q_6532 = default;
q_6532 = CallT(F_6524, V.Undef, GetI(p_6531, 0), GetI(p_6531, 1));
s_6526.N(H397(ToNum(q_6532.Get(0)))).S(" ").N(H397(ToNum(q_6532.Get(1)))).S(" ");
}
}
}
}
return ((V)(s_6526.Str));
return default;
}, 2, "", true);
smoothD_26 = Fn((V _arrowThis6540, int _argc6533, V P_6539, V _a6536, V _a6537, V _a6538, V[] _rest6534) => {
JsStrBuf s_6541 = null;
s_6541 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H397(ToNum(GetI(GetI(P_6539, 0), 0)))).S(" ").N(H397(ToNum(GetI(GetI(P_6539, 0), 1)))).End());
{
double i_6542 = 0;
i_6542 = 0D;
while (true) {
if (!((i_6542 < (ToNum(GetLen(P_6539)) - 1D)))) break;
V p0_6544 = default;
V p1_6545 = default;
V p2_6546 = default;
V p3_6547 = default;
p0_6544 = (GetIdx(P_6539, (i_6542 - 1D)) is var _t6548 && Truthy(_t6548) ? _t6548 : GetIdx(P_6539, i_6542));
p1_6545 = GetIdx(P_6539, i_6542);
p2_6546 = GetIdx(P_6539, (i_6542 + 1D));
p3_6547 = (GetIdx(P_6539, (i_6542 + 2D)) is var _t6549 && Truthy(_t6549) ? _t6549 : p2_6546);
s_6541.S(" C").N(H397(ToNum(Add(GetI(p1_6545, 0), ((V)(((ToNum(GetI(p2_6546, 0)) - ToNum(GetI(p0_6544, 0))) / 6D))))))).S(" ").N(H397(ToNum(Add(GetI(p1_6545, 1), ((V)(((ToNum(GetI(p2_6546, 1)) - ToNum(GetI(p0_6544, 1))) / 6D))))))).S(" ").N(H397((ToNum(GetI(p2_6546, 0)) - ((ToNum(GetI(p3_6547, 0)) - ToNum(GetI(p1_6545, 0))) / 6D)))).S(" ").N(H397((ToNum(GetI(p2_6546, 1)) - ((ToNum(GetI(p3_6547, 1)) - ToNum(GetI(p1_6545, 1))) / 6D)))).S(" ").N(H397(ToNum(GetI(p2_6546, 0)))).S(" ").N(H397(ToNum(GetI(p2_6546, 1))));
i_6542++;
}
}
return ((V)(s_6541.Str));
return default;
}, 1, "", true);
flat_27 = Fn((V _arrowThis6558, int _argc6550, V segs_6556, V n_6557, V _a6554, V _a6555, V[] _rest6551) => {
MC[] _mc6564 = _mc;
IC[] _ic6563 = _ic;
V @out_6559 = default;
V p_6560 = default;
@out_6559 = Arr();
p_6560 = V.Null;
{
foreach (V _k6561 in new JsIter(segs_6556)) {
V g_6562 = default;
g_6562 = _k6561;
if ((SEqS(GetC(g_6562, "c", ref _ic6563[3275]), "M") || SEqS(GetC(g_6562, "c", ref _ic6563[3276]), "L"))) {
p_6560 = GetI(GetC(g_6562, "p", ref _ic6563[3277]), 0);
PushC(@out_6559, ref _mc6564[756], p_6560);
} else {
if (SEqS(GetC(g_6562, "c", ref _ic6563[3278]), "Q")) {
V a_6565 = default;
V b_6566 = default;
{ V _t6567 = GetC(g_6562, "p", ref _ic6563[3279]);
{ V _t6568 = ListOf(_t6567);
{ V _t6569 = GetIdx(_t6568, 0D);
a_6565 = _t6569; }
{ V _t6570 = GetIdx(_t6568, 1D);
b_6566 = _t6570; }
} }
{
double i_6571 = 0;
i_6571 = 1D;
while (true) {
if (!(Le(((V)(i_6571)), n_6557))) break;
double t_6573 = 0;
double m_6574 = 0;
t_6573 = (i_6571 / ToNum(n_6557));
m_6574 = (1D - t_6573);
PushC(@out_6559, ref _mc6564[757], Arr(((V)(((((m_6574 * m_6574) * ToNum(GetI(p_6560, 0))) + (((2D * m_6574) * t_6573) * ToNum(GetI(a_6565, 0)))) + ((t_6573 * t_6573) * ToNum(GetI(b_6566, 0)))))), ((V)(((((m_6574 * m_6574) * ToNum(GetI(p_6560, 1))) + (((2D * m_6574) * t_6573) * ToNum(GetI(a_6565, 1)))) + ((t_6573 * t_6573) * ToNum(GetI(b_6566, 1))))))));
i_6571++;
}
}
p_6560 = b_6566;
} else {
if (SEqS(GetC(g_6562, "c", ref _ic6563[3280]), "C")) {
V a_6575 = default;
V b_6576 = default;
V c_6577 = default;
{ V _t6578 = GetC(g_6562, "p", ref _ic6563[3281]);
{ V _t6579 = ListOf(_t6578);
{ V _t6580 = GetIdx(_t6579, 0D);
a_6575 = _t6580; }
{ V _t6581 = GetIdx(_t6579, 1D);
b_6576 = _t6581; }
{ V _t6582 = GetIdx(_t6579, 2D);
c_6577 = _t6582; }
} }
{
double i_6583 = 0;
i_6583 = 1D;
while (true) {
if (!(Le(((V)(i_6583)), n_6557))) break;
double t_6585 = 0;
double m_6586 = 0;
t_6585 = (i_6583 / ToNum(n_6557));
m_6586 = (1D - t_6585);
PushC(@out_6559, ref _mc6564[758], Arr(((V)(((((((m_6586 * m_6586) * m_6586) * ToNum(GetI(p_6560, 0))) + ((((3D * m_6586) * m_6586) * t_6585) * ToNum(GetI(a_6575, 0)))) + ((((3D * m_6586) * t_6585) * t_6585) * ToNum(GetI(b_6576, 0)))) + (((t_6585 * t_6585) * t_6585) * ToNum(GetI(c_6577, 0)))))), ((V)(((((((m_6586 * m_6586) * m_6586) * ToNum(GetI(p_6560, 1))) + ((((3D * m_6586) * m_6586) * t_6585) * ToNum(GetI(a_6575, 1)))) + ((((3D * m_6586) * t_6585) * t_6585) * ToNum(GetI(b_6576, 1)))) + (((t_6585 * t_6585) * t_6585) * ToNum(GetI(c_6577, 1))))))));
i_6583++;
}
}
p_6560 = c_6577;
}
}
}
}
}
return @out_6559;
return default;
}, 2, "", true);
hull_28 = Fn(Natives.HullFn, 1, "hull", true);
closedD_29 = Fn((V _arrowThis6594, int _argc6587, V P_6593, V _a6590, V _a6591, V _a6592, V[] _rest6588) => {
V n_6595 = default;
JsStrBuf s_6596 = null;
n_6595 = GetLen(P_6593);
if (LtN(n_6595, 3D)) {
return ((V)(""));
}
s_6596 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H397(ToNum(GetI(GetI(P_6593, 0), 0)))).S(" ").N(H397(ToNum(GetI(GetI(P_6593, 0), 1)))).End());
{
double i_6597 = 0;
i_6597 = 0D;
while (true) {
if (!(Lt(((V)(i_6597)), n_6595))) break;
V p0_6599 = default;
V p1_6600 = default;
V p2_6601 = default;
V p3_6602 = default;
p0_6599 = GetIdx(P_6593, (ToNum(Add(((V)((i_6597 - 1D))), n_6595)) % ToNum(n_6595)));
p1_6600 = GetIdx(P_6593, i_6597);
p2_6601 = GetIdx(P_6593, ((i_6597 + 1D) % ToNum(n_6595)));
p3_6602 = GetIdx(P_6593, ((i_6597 + 2D) % ToNum(n_6595)));
s_6596.S(" C").N(H397(ToNum(Add(GetI(p1_6600, 0), ((V)(((ToNum(GetI(p2_6601, 0)) - ToNum(GetI(p0_6599, 0))) / 6D))))))).S(" ").N(H397(ToNum(Add(GetI(p1_6600, 1), ((V)(((ToNum(GetI(p2_6601, 1)) - ToNum(GetI(p0_6599, 1))) / 6D))))))).S(" ").N(H397((ToNum(GetI(p2_6601, 0)) - ((ToNum(GetI(p3_6602, 0)) - ToNum(GetI(p1_6600, 0))) / 6D)))).S(" ").N(H397((ToNum(GetI(p2_6601, 1)) - ((ToNum(GetI(p3_6602, 1)) - ToNum(GetI(p1_6600, 1))) / 6D)))).S(" ").N(H397(ToNum(GetI(p2_6601, 0)))).S(" ").N(H397(ToNum(GetI(p2_6601, 1))));
i_6597++;
}
}
return ((V)(string.Concat(s_6596.Str, "Z")));
return default;
}, 1, "", true);
ellAx_30 = Fn((V _arrowThis6612, int _argc6603, V cx_6609, V cy_6610, V A_6611, V _a6608, V[] _rest6604) => {
double a_6613 = 0;
double b_6614 = 0;
double c_6615 = 0;
double tr_6616 = 0;
double df_6617 = 0;
a_6613 = 0D;
b_6614 = 0D;
c_6615 = 0D;
{
foreach (V _k6618 in new JsIter(A_6611)) {
V v_6619 = default;
v_6619 = _k6618;
a_6613 = (a_6613 + (ToNum(GetI(v_6619, 0)) * ToNum(GetI(v_6619, 0))));
b_6614 = (b_6614 + (ToNum(GetI(v_6619, 0)) * ToNum(GetI(v_6619, 1))));
c_6615 = (c_6615 + (ToNum(GetI(v_6619, 1)) * ToNum(GetI(v_6619, 1))));
}
}
tr_6616 = ((a_6613 + c_6615) / 2D);
df_6617 = System.Math.Sqrt(Max(0D, ((((a_6613 - c_6615) * (a_6613 - c_6615)) / 4D) + (b_6614 * b_6614))));
return Call(ellS_22, V.Undef, cx_6609, cy_6610, ((V)(System.Math.Sqrt((tr_6616 + df_6617)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_6616 - df_6617))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_6614), (a_6613 - c_6615))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
earSec_31 = Fn((V _arrowThis6628, int _argc6620, V e_6626, V poly_6627, V _a6624, V _a6625, V[] _rest6621) => {
MC[] _mc6656 = _mc;
IC[] _ic6640 = _ic;
V px_6629 = default;
V py_6630 = default;
V ux_6631 = default;
V uy_6632 = default;
double nx_6633 = 0;
V ny_6634 = default;
V A_6635 = default;
V amax_6636 = default;
double amin_6637 = 0;
V secs_6638 = default;
{ V _t6639 = GetC(e_6626, "pivot", ref _ic6640[3282]);
{ V _t6641 = ListOf(_t6639);
{ V _t6642 = GetIdx(_t6641, 0D);
px_6629 = _t6642; }
{ V _t6643 = GetIdx(_t6641, 1D);
py_6630 = _t6643; }
} }
ux_6631 = GetC(e_6626, "ux", ref _ic6640[3283]);
uy_6632 = GetC(e_6626, "uy", ref _ic6640[3284]);
nx_6633 = (-ToNum(uy_6632));
ny_6634 = ux_6631;
A_6635 = InvokeC(poly_6627, "map", ref _mc6656[759], FnTup((V _arrowThis6655, int _argc6644, V _a6646, V _a6647, V _a6648, V _a6649, V[] _rest6645) => {
V x_6652 = default;
V y_6654 = default;
{ V _t6650 = ListOf(_a6646);
{ V _t6651 = GetIdx(_t6650, 0D);
x_6652 = _t6651; }
{ V _t6653 = GetIdx(_t6650, 1D);
y_6654 = _t6653; }
}
return new Tup(((V)((((ToNum(x_6652) - ToNum(px_6629)) * ToNum(ux_6631)) + ((ToNum(y_6654) - ToNum(py_6630)) * ToNum(uy_6632))))), ((V)((((ToNum(x_6652) - ToNum(px_6629)) * nx_6633) + ((ToNum(y_6654) - ToNum(py_6630)) * ToNum(ny_6634))))));
}, 1, "", true));
amax_6636 = InvokeSpread(GV("Math", ref _ic6640[3285]), "max", new ArrBuilder().Spread(InvokeC(A_6635, "map", ref _mc6656[760], Fn((V _arrowThis6664, int _argc6657, V a_6663, V _a6660, V _a6661, V _a6662, V[] _rest6658) => {
return GetI(a_6663, 0);
}, 1, "", true))).V);
amin_6637 = Max(ToNum(InvokeSpread(GV("Math", ref _ic6640[3286]), "min", new ArrBuilder().Spread(InvokeC(A_6635, "map", ref _mc6656[761], Fn((V _arrowThis6672, int _argc6665, V a_6671, V _a6668, V _a6669, V _a6670, V[] _rest6666) => {
return GetI(a_6671, 0);
}, 1, "", true))).V)), (-4D));
secs_6638 = Arr();
{
double i_6673 = 0;
i_6673 = 0D;
while (true) {
if (!((i_6673 <= 13D))) break;
double a_6675 = 0;
double lo_6676 = 0;
double hi_6677 = 0;
double hw_6678 = 0;
double tc_6679 = 0;
double s_6680 = 0;
a_6675 = (amin_6637 + ((((ToNum(amax_6636) - amin_6637) - 0.5) * i_6673) / 13D));
lo_6676 = 1000000000D;
hi_6677 = (-1000000000D);
{
double j_6681 = 0;
j_6681 = 0D;
while (true) {
if (!(Lt(((V)(j_6681)), GetLen(A_6635)))) break;
V p_6683 = default;
V q_6684 = default;
p_6683 = GetIdx(A_6635, j_6681);
q_6684 = GetIdx(A_6635, ((j_6681 + 1D) % ToNum(GetLen(A_6635))));
if (((((ToNum(GetI(p_6683, 0)) - a_6675) * (ToNum(GetI(q_6684, 0)) - a_6675)) <= 0D) && !SEq(GetI(p_6683, 0), GetI(q_6684, 0)))) {
V t_6685 = default;
t_6685 = Add(GetI(p_6683, 1), ((V)((((ToNum(GetI(q_6684, 1)) - ToNum(GetI(p_6683, 1))) * (a_6675 - ToNum(GetI(p_6683, 0)))) / (ToNum(GetI(q_6684, 0)) - ToNum(GetI(p_6683, 0)))))));
lo_6676 = Min(lo_6676, ToNum(t_6685));
hi_6677 = Max(hi_6677, ToNum(t_6685));
}
j_6681++;
}
}
if ((lo_6676 > hi_6677)) {
goto _cont6674;
}
hw_6678 = Max(0.8, ((hi_6677 - lo_6676) / 2D));
tc_6679 = ((hi_6677 + lo_6676) / 2D);
s_6680 = H393((a_6675 / ToNum(amax_6636)), 0D, 1D);
PushC(secs_6638, ref _mc6656[762], Lit(ref _sh[178], _ln[178], ((V)(s_6680)), Add(Add(px_6629, ((V)((a_6675 * ToNum(ux_6631))))), ((V)((tc_6679 * nx_6633)))), Add(Add(py_6630, ((V)((a_6675 * ToNum(uy_6632))))), ((V)((tc_6679 * ToNum(ny_6634))))), ((V)(hw_6678)), ((V)(Max(0.8, ((hw_6678 * 0.55) * (0.3 + (0.7 * H391(((s_6680 - 0.1) / 0.4))))))))));
_cont6674: ;
i_6673++;
}
}
return Lit(ref _sh[179], _ln[179], secs_6638, amax_6636, ((V)(nx_6633)), ny_6634);
return default;
}, 2, "", true);
mk_32 = Fn((V _arrowThis6695, int _argc6686, V tag_6692, V at_6693, V par_6694, V _a6691, V[] _rest6687) => {
MC[] _mc6698 = _mc;
IC[] _ic6697 = _ic;
V e_6696 = default;
e_6696 = InvokeC(GV("document", ref _ic6697[3287]), "createElementNS", ref _mc6698[763], NS_10, tag_6692);
{
foreach (V _k6699 in ForInKeys(at_6693)) {
V k_6700 = default;
k_6700 = _k6699;
InvokeC(e_6696, "setAttribute", ref _mc6698[764], k_6700, GetK(at_6693, k_6700));
}
}
if (Truthy(par_6694)) {
InvokeC(par_6694, "appendChild", ref _mc6698[765], e_6696);
}
return e_6696;
return default;
}, 3, "", true);
star4_33 = Fn((V _arrowThis6710, int _argc6701, V x_6707, V y_6708, V r_6709, V _a6706, V[] _rest6702) => {
return ((V)(JsStrBuf.Begin().S("M").N(H397(ToNum(x_6707))).S(" ").N(H397((ToNum(y_6708) - ToNum(r_6709)))).S(" Q").N(H397(ToNum(x_6707))).S(" ").N(H397(ToNum(y_6708))).S(" ").N(H397(ToNum(Add(x_6707, r_6709)))).S(" ").N(H397(ToNum(y_6708))).S(" Q").N(H397(ToNum(x_6707))).S(" ").N(H397(ToNum(y_6708))).S(" ").N(H397(ToNum(x_6707))).S(" ").N(H397(ToNum(Add(y_6708, r_6709)))).S(" Q").N(H397(ToNum(x_6707))).S(" ").N(H397(ToNum(y_6708))).S(" ").N(H397((ToNum(x_6707) - ToNum(r_6709)))).S(" ").N(H397(ToNum(y_6708))).S(" Q").N(H397(ToNum(x_6707))).S(" ").N(H397(ToNum(y_6708))).S(" ").N(H397(ToNum(x_6707))).S(" ").N(H397((ToNum(y_6708) - ToNum(r_6709)))).S("Z").End()));
}, 3, "", true);
DEFS_34 = Lit(ref _sh[186], _ln[186], Lit(ref _sh[185], _ln[185], ((V)(95.5)), ((V)(17D)), Arr(((V)(50D)), ((V)(46D)), ((V)(29D))), Arr(((V)(50D)), ((V)(73D))), Lit(ref _sh[180], _ln[180], ((V)("#e59a58")), ((V)("#ffb8c6")), ((V)("#ffb3c1")), ((V)("#fff1e2")), ((V)("#e8798f")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("#a86a3a")), ((V)("#e08e48")), ((V)("#f0aa6a")), Arr(((V)("#ffe4c0")), ((V)("#f8b77a")), ((V)("#d98a4a")))), Arr(((V)(50D)), ((V)(78D)), ((V)(22D)), ((V)(13D))), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Lit(ref _sh[181], _ln[181], ((V)((-1D))), Arr(((V)(34D)), ((V)(30D))), Arr(((V)(26D)), ((V)(9D))), ((V)("M22 36 Q20 8 30 10 Q38 14 46 24 Z")), ((V)("M28 28 Q28 16 32 16 Q36 18 40 24 Z"))), Lit(ref _sh[182], _ln[182], ((V)(1D)), Arr(((V)(66D)), ((V)(30D))), Arr(((V)(74D)), ((V)(9D))), ((V)("M78 36 Q80 8 70 10 Q62 14 54 24 Z")), ((V)("M72 28 Q72 16 68 16 Q64 18 60 24 Z")))), Arr(Lit(ref _sh[183], _ln[183], ((V)((-1D))), Arr(((V)(30.6)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)(20D))), Arr(((V)(33.2)), ((V)(68.6)))), Lit(ref _sh[184], _ln[184], ((V)(1D)), Arr(((V)(69.4)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)((-20D)))), Arr(((V)(66.8)), ((V)(68.6))))), Arr(Arr(((V)(52D)), ((V)(86D))), Arr(((V)(74D)), ((V)(92D))), Arr(((V)(92D)), ((V)(82D))), Arr(((V)(88D)), ((V)(66D)))), Arr(Arr(((V)(38D)), ((V)(47D))), Arr(((V)(62D)), ((V)(47D)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(81D)), ((V)((-18D)))), Arr(((V)(51D)), ((V)(90D)), ((V)((-35D)))), Arr(((V)(80D)), ((V)(94D)), ((V)((-36D)))), Arr(((V)(90D)), ((V)(71D)), ((V)((-26D))))), Arr(((V)("M36 55 Q27 52.5 18 52")), ((V)("M36 58 Q27 58.5 18 60")), ((V)("M64 55 Q73 52.5 82 52")), ((V)("M64 58 Q73 58.5 82 60"))), ((V)("M44 18 L45 24 M56 18 L55 24")), ((V)("M43 21 L44 28 M50 19 L50 27 M57 21 L56 28"))));
SetC(DEFS_34, "biscuit", NewObj(33).Put("G", ((V)(95.5))).Put("top", ((V)(16D))).Put("head", Arr(((V)(50D)), ((V)(44D)), ((V)(28D)))).Put("neck", Arr(((V)(50D)), ((V)(71D)))).Put("c", Lit(ref _sh[187], _ln[187], ((V)("#e8a45a")), ((V)("#e2a056")), ((V)("#7a4a2a")), ((V)("#c98a50")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#efae62")), Arr(((V)("#ffe2b8")), ((V)("#f2b56c")), ((V)("#d48a3e"))), Arr(((V)("#c98a50")), ((V)("#a8693a")), ((V)("#7c4724"))), ((V)("#ffe2b8")))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("#fff3e0")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[188], _ln[188], ((V)((-1D))), (true ? V.True : V.False), Arr(((V)(19D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)(14D))), Arr(((V)(27D)), ((V)(30D))), Arr(((V)(15D)), ((V)(58D))), ((V)("M28 26 Q14 22 10 36 Q8 52 18 60 Q24 62 26 54 Q26 40 32 32Z"))), Lit(ref _sh[189], _ln[189], ((V)(1D)), (true ? V.True : V.False), Arr(((V)(81D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)((-14D)))), Arr(((V)(73D)), ((V)(30D))), Arr(((V)(85D)), ((V)(58D))), ((V)("M72 26 Q86 22 90 36 Q92 52 82 60 Q76 62 74 54 Q74 40 68 32Z"))))).Put("arms", Arr(Lit(ref _sh[190], _ln[190], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[191], _ln[191], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("tailW", ((V)(6D))).Put("tailRoot", Arr(Arr(((V)(62D)), ((V)(86D))), Arr(((V)(67D)), ((V)(83D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51D)), ((V)(79D)), ((V)((-31D)))), Arr(((V)(60D)), ((V)(74D)), ((V)((-34D)))), Arr(((V)(71D)), ((V)(62D)), ((V)((-27D)))))).Put("tailWag", ((V)(1.7))).Put("tailK", ((V)(8D))).Put("tailTaper", Arr(((V)(0.86)), ((V)(0.36)))).Put("tailShade", ((V)("#c9873f"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("faceExtra", Arr(Lit(ref _sh[192], _ln[192], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[193], _ln[193], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)("M44 22 Q50 18 56 22"))).Put("collar", Lit(ref _sh[195], _ln[195], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#ff6f86")), Lit(ref _sh[194], _ln[194], ((V)(64D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#c8445d")), ((V)("#ff9cb0"))))).Put("tag", Lit(ref _sh[196], _ln[196], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#ffd84a")))).V, ref _ic6160[3288]);
SetC(DEFS_34, "waffles", NewObj(34).Put("G", ((V)(95.5))).Put("top", ((V)(15D))).Put("head", Arr(((V)(50D)), ((V)(46D)), ((V)(30D)), ((V)(26.5)))).Put("neck", Arr(((V)(50D)), ((V)(72D)))).Put("c", Lit(ref _sh[197], _ln[197], ((V)("#e8953e")), ((V)("#e0903c")), ((V)("#fff1de")), ((V)("#ffd29a")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#eda052")), Arr(((V)("#ffd29a")), ((V)("#e8953e")), ((V)("#b86424"))), ((V)("#ffd29a")))).Put("grads", Lit(ref _sh[198], _ln[198], Arr(Arr(((V)("0")), ((V)("#fffaf2"))), Arr(((V)("0.6")), ((V)("#fff1de"))), Arr(((V)("1")), ((V)("#f0d9b8")))))).Put("headD", ((V)("M50 20 Q57.38 14.9 61.86 21.98 Q71 19.63 71.92 27.62 Q81.44 28.38 78.64 36.05 Q87.08 39.81 81 46 Q87.08 52.19 78.64 55.95 Q81.44 63.62 71.92 64.38 Q71 72.37 61.86 70.02 Q57.38 77.1 50 72 Q42.62 77.1 38.14 70.02 Q29 72.37 28.08 64.38 Q18.56 63.62 21.36 55.95 Q12.92 52.19 19 46 Q12.92 39.81 21.36 36.05 Q18.56 28.38 28.08 27.62 Q29 19.63 38.14 21.98 Q42.62 14.9 50 20Z"))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("url(#wcr)")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[199], _ln[199], ((V)((-1D))), Arr(((V)(33D)), ((V)(34D))), Arr(((V)(28D)), ((V)(7D))), ((V)("M24 40 Q18 14 28 6 Q40 14 42 34Z"))), Lit(ref _sh[200], _ln[200], ((V)(1D)), Arr(((V)(67D)), ((V)(34D))), Arr(((V)(72D)), ((V)(7D))), ((V)("M76 40 Q82 14 72 6 Q60 14 58 34Z"))))).Put("arms", Arr(Lit(ref _sh[201], _ln[201], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[202], _ln[202], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(50D)), ((V)(79D)), ((V)((-22.5)))), Arr(((V)(51D)), ((V)(77D)), ((V)((-25.5)))), Arr(((V)(52.5)), ((V)(74D)), ((V)((-26.5)))))).Put("tailWag", ((V)(1.9))).Put("tailK", ((V)(8.5))).Put("tailTaper", Arr(((V)(0.92)), ((V)(0.78)))).Put("tailShade", ((V)("#b86424"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("tufts", Arr(Lit(ref _sh[203], _ln[203], Arr(((V)(26D)), ((V)(58D))), ((V)("M26 49 Q29.06 46.57 30.5 50.21 Q34.37 49.63 33.79 53.5 Q37.43 54.94 35 58 Q37.43 61.06 33.79 62.5 Q34.37 66.37 30.5 65.79 Q29.06 69.43 26 67 Q22.94 69.43 21.5 65.79 Q17.63 66.37 18.21 62.5 Q14.57 61.06 17 58 Q14.57 54.94 18.21 53.5 Q17.63 49.63 21.5 50.21 Q22.94 46.57 26 49Z"))), Lit(ref _sh[204], _ln[204], Arr(((V)(74D)), ((V)(58D))), ((V)("M74 49 Q77.06 46.57 78.5 50.21 Q82.37 49.63 81.79 53.5 Q85.43 54.94 83 58 Q85.43 61.06 81.79 62.5 Q82.37 66.37 78.5 65.79 Q77.06 69.43 74 67 Q70.94 69.43 69.5 65.79 Q65.63 66.37 66.21 62.5 Q62.57 61.06 65 58 Q62.57 54.94 66.21 53.5 Q65.63 49.63 69.5 50.21 Q70.94 46.57 74 49Z"))))).Put("faceExtra", Arr(Lit(ref _sh[205], _ln[205], ((V)("M50 30 Q54.77 28.38 57 30.8 Q63.02 30.42 62.12 33 Q67.79 33.96 64 36 Q67.79 38.04 62.12 39 Q63.02 41.58 57 41.2 Q54.77 43.62 50 42 Q45.23 43.62 43 41.2 Q36.98 41.58 37.88 39 Q32.21 38.04 36 36 Q32.21 33.96 37.88 33 Q36.98 30.42 43 30.8 Q45.23 28.38 50 30Z")), ((V)("url(#wcr)")), ((V)(0.85))), Lit(ref _sh[206], _ln[206], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[207], _ln[207], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))), Lit(ref _sh[208], _ln[208], ((V)("M47.5 61 Q50 67 52.5 61Z")), ((V)("#ff7f96"))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)(""))).Put("collar", Lit(ref _sh[210], _ln[210], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#b86424")), Lit(ref _sh[209], _ln[209], ((V)(66D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#7e3f12")), ((V)("#d9894a")), ((V)("#f2c48c"))))).Put("tag", Lit(ref _sh[211], _ln[211], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#fff8ee")), Arr(((V)("#ffffff")), ((V)("#efece6")), ((V)("#b3ada2")), ((V)("#8a8478"))))).V, ref _ic6160[3289]);
SetC(DEFS_34, "truffle", Lit(ref _sh[221], _ln[221], ((V)(95.5)), ((V)(21D)), Arr(((V)(50D)), ((V)(47D)), ((V)(30D)), ((V)(26D))), Arr(((V)(50D)), ((V)(72D))), Lit(ref _sh[212], _ln[212], ((V)("#f095ad")), ((V)("#f4a3b8")), ((V)("#d9718f")), ((V)("#f59ab2")), ((V)("#ff9fb6")), ((V)("#b8506e")), ((V)("#ff7f9a")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#ffb3c6")), Arr(((V)("#ffe6ec")), ((V)("#ffb8c8")), ((V)("#ee8aa6")))), Lit(ref _sh[213], _ln[213], Arr(Arr(((V)("0")), ((V)("#fff6f8"))), Arr(((V)("0.6")), ((V)("#ffe2ea"))), Arr(((V)("1")), ((V)("#f7c3d1"))))), Arr(((V)(50D)), ((V)(77D)), ((V)(23D)), ((V)(15.5))), Arr(((V)(50D)), ((V)(80D)), ((V)(14D)), ((V)(10D)), ((V)("url(#pcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Arr(((V)(0D)), ((V)(3.2)), ((V)(5.6)), ((V)(1.6)))), Arr(Lit(ref _sh[214], _ln[214], ((V)((-1D))), Arr(((V)(32D)), ((V)(30D))), Arr(((V)(27D)), ((V)(13.5))), ((V)("M25 33 Q16 16 28 13 Q38 16 39 27 Z")), ((V)("M27 28 Q22 18 29 17 Q35 19 35 26 Z"))), Lit(ref _sh[215], _ln[215], ((V)(1D)), Arr(((V)(68D)), ((V)(30D))), Arr(((V)(73D)), ((V)(13.5))), ((V)("M75 33 Q84 16 72 13 Q62 16 61 27 Z")), ((V)("M73 28 Q78 18 71 17 Q65 19 65 26 Z")))), Arr(Lit(ref _sh[216], _ln[216], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[217], _ln[217], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3))))), Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D)))), Arr(Arr(((V)(37D)), ((V)(43.5))), Arr(((V)(63D)), ((V)(43.5)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51.5)), ((V)(79D)), ((V)((-24D)))), Arr(((V)(58D)), ((V)(77D)), ((V)((-28D)))), Arr(((V)(66D)), ((V)(76D)), ((V)((-27D)))), Arr(((V)(73D)), ((V)(75D)), ((V)((-24D)))), Arr(((V)(78D)), ((V)(72D)), ((V)((-21D)))), Arr(((V)(79.5)), ((V)(68.5)), ((V)((-19.5)))), Arr(((V)(77D)), ((V)(66.5)), ((V)((-19.5)))), Arr(((V)(74.5)), ((V)(68D)), ((V)((-20.5)))), Arr(((V)(75.5)), ((V)(71D)), ((V)((-21.5)))), Arr(((V)(78D)), ((V)(71.5)), ((V)((-21D))))), ((V)(1.3)), ((V)(2.1)), Arr(((V)(1D)), ((V)(0.78))), ((V)("#d9718f")), Arr(((V)(50D)), ((V)(56D)), ((V)(10D)), ((V)(7D))), V.Null, Arr(((V)(50D)), ((V)(64.6)), ((V)(4.6))), Arr(Arr(((V)(27D)), ((V)(54D))), Arr(((V)(73D)), ((V)(54D)))), Arr(Lit(ref _sh[218], _ln[218], ((V)("M44.60 56.00 C44.60 54.62 45.36 53.50 46.30 53.50 C47.24 53.50 48.00 54.62 48.00 56.00 C48.00 57.38 47.24 58.50 46.30 58.50 C45.36 58.50 44.60 57.38 44.60 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[219], _ln[219], ((V)("M52.00 56.00 C52.00 54.62 52.76 53.50 53.70 53.50 C54.64 53.50 55.40 54.62 55.40 56.00 C55.40 57.38 54.64 58.50 53.70 58.50 C52.76 58.50 52.00 57.38 52.00 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[220], _ln[220], ((V)("M44.50 52.60 C44.50 51.99 45.84 51.50 47.50 51.50 C49.16 51.50 50.50 51.99 50.50 52.60 C50.50 53.21 49.16 53.70 47.50 53.70 C45.84 53.70 44.50 53.21 44.50 52.60Z")), ((V)("#ffffff")), ((V)(0.45)))), Arr(), ((V)("")), ((V)(""))), ref _ic6160[3290]);
SetC(DEFS_34, "ribbit", Lit(ref _sh[234], _ln[234], ((V)(95.5)), ((V)(19D)), Arr(((V)(50D)), ((V)(46D)), ((V)(34D)), ((V)(27D))), Arr(((V)(50D)), ((V)(70D))), Lit(ref _sh[222], _ln[222], ((V)("#b9e88e")), ((V)("#9fdb66")), ((V)("#fff2b8")), ((V)("#3f7a26")), ((V)("#ff4f86")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#9fdb66")), Arr(((V)("#ecffc6")), ((V)("#9fdb66")), ((V)("#5fa63a")))), Lit(ref _sh[223], _ln[223], Arr(Arr(((V)("0")), ((V)("#fffbe2"))), Arr(((V)("0.6")), ((V)("#fff2b8"))), Arr(((V)("1")), ((V)("#f2dc8c"))))), Arr(((V)(50D)), ((V)(78D)), ((V)(23D)), ((V)(15D))), Arr(((V)(50D)), ((V)(81D)), ((V)(15D)), ((V)(10D)), ((V)("url(#fcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(34D)), ((V)(90D))), Arr(((V)(66D)), ((V)(90D)))), Arr(((V)(10.5)), ((V)(5D)), ((V)(8D))), Arr(Arr(((V)((-5D))), ((V)(3.2)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(0D)), ((V)(4D)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(5D)), ((V)(3.2)), ((V)(2.3)), ((V)(2.1)))), Arr(Lit(ref _sh[224], _ln[224], Arr(((V)(33D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M21.00 31.00 C21.00 24.37 26.37 19.00 33.00 19.00 C39.63 19.00 45.00 24.37 45.00 31.00 C45.00 37.63 39.63 43.00 33.00 43.00 C26.37 43.00 21.00 37.63 21.00 31.00Z")), ((V)("url(#g)"))), Lit(ref _sh[225], _ln[225], Arr(((V)(67D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M55.00 31.00 C55.00 24.37 60.37 19.00 67.00 19.00 C73.63 19.00 79.00 24.37 79.00 31.00 C79.00 37.63 73.63 43.00 67.00 43.00 C60.37 43.00 55.00 37.63 55.00 31.00Z")), ((V)("url(#g)")))), (true ? V.True : V.False), Arr(), Arr(Lit(ref _sh[226], _ln[226], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)(15D))), Arr(((V)(33.1)), ((V)(69.5)))), Lit(ref _sh[227], _ln[227], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(66.9)), ((V)(69.5))))), Arr(Arr(((V)(33.5)), ((V)(32D))), Arr(((V)(66.5)), ((V)(32D)))), ((V)(5.6)), V.Null, V.Null, Arr(((V)(50D)), ((V)(52.4)), ((V)(3.8))), Arr(Arr(((V)(26D)), ((V)(56D))), Arr(((V)(74D)), ((V)(56D)))), Arr(Lit(ref _sh[228], _ln[228], ((V)("M41.80 37.00 C41.80 35.78 42.78 34.80 44.00 34.80 C45.22 34.80 46.20 35.78 46.20 37.00 C46.20 38.22 45.22 39.20 44.00 39.20 C42.78 39.20 41.80 38.22 41.80 37.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[229], _ln[229], ((V)("M55.40 38.50 C55.40 37.62 56.12 36.90 57.00 36.90 C57.88 36.90 58.60 37.62 58.60 38.50 C58.60 39.38 57.88 40.10 57.00 40.10 C56.12 40.10 55.40 39.38 55.40 38.50Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[230], _ln[230], ((V)("M21.20 48.00 C21.20 47.01 22.01 46.20 23.00 46.20 C23.99 46.20 24.80 47.01 24.80 48.00 C24.80 48.99 23.99 49.80 23.00 49.80 C22.01 49.80 21.20 48.99 21.20 48.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[231], _ln[231], ((V)("M75.00 47.00 C75.00 45.90 75.90 45.00 77.00 45.00 C78.10 45.00 79.00 45.90 79.00 47.00 C79.00 48.10 78.10 49.00 77.00 49.00 C75.90 49.00 75.00 48.10 75.00 47.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[232], _ln[232], ((V)("M45.60 47.00 C45.60 46.50 46.00 46.10 46.50 46.10 C47.00 46.10 47.40 46.50 47.40 47.00 C47.40 47.50 47.00 47.90 46.50 47.90 C46.00 47.90 45.60 47.50 45.60 47.00Z")), ((V)("#3f7a26"))), Lit(ref _sh[233], _ln[233], ((V)("M52.60 47.00 C52.60 46.50 53.00 46.10 53.50 46.10 C54.00 46.10 54.40 46.50 54.40 47.00 C54.40 47.50 54.00 47.90 53.50 47.90 C53.00 47.90 52.60 47.50 52.60 47.00Z")), ((V)("#3f7a26")))), Arr(), ((V)("")), ((V)(""))), ref _ic6160[3291]);
REST_35 = NewObj(53).Put("sblur", ((V)(0D))).Put("x", ((V)(0D))).Put("lift", ((V)(0D))).Put("tilt", ((V)(0D))).Put("sq", ((V)(0D))).Put("lean", ((V)(0D))).Put("bend", ((V)(0D))).Put("spin", ((V)(0D))).Put("turn", ((V)(0D))).Put("hyaw", ((V)(0D))).Put("twist", ((V)(0D))).Put("pitch", ((V)(0D))).Put("htilt", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("earL", ((V)(0D))).Put("earR", ((V)(0D))).Put("wag", ((V)(0D))).Put("curl", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).Put("close", ((V)(0D))).Put("sl", ((V)(0D))).Put("winkL", ((V)(0D))).Put("winkR", ((V)(0D))).Put("hap", ((V)(0D))).Put("wide", ((V)(0D))).Put("smile", ((V)(0D))).Put("open", ((V)(0D))).Put("mw", ((V)(1D))).Put("frown", ((V)(0D))).Put("blush", ((V)(0D))).Put("hLx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hLz", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hRy", ((V)(0D))).Put("hRz", ((V)(0D))).Put("puff", ((V)(0D))).Put("tongue", ((V)(0D))).Put("sqz", ((V)(0D))).Put("cross", ((V)(0D))).Put("teary", ((V)(0D))).Put("red", ((V)(0D))).Put("green", ((V)(0D))).Put("sit", ((V)(0D))).Put("bristle", ((V)(0D))).Put("dbb", ((V)(0D))).Put("dbh", ((V)(0D))).Put("dbs", ((V)(0D))).Put("wsk", ((V)(0D))).V;
AR_36 = Fn((V _arrowThis6718, int _argc6711, V K_6717, V _a6714, V _a6715, V _a6716, V[] _rest6712) => {
return Lit(ref _sh[235], _ln[235], K_6717, K_6717);
}, 1, "", true);
ER_37 = Fn((V _arrowThis6726, int _argc6719, V K_6725, V _a6722, V _a6723, V _a6724, V[] _rest6720) => {
return Lit(ref _sh[236], _ln[236], K_6725, K_6725);
}, 1, "", true);
STATES_38 = Lit(ref _sh[247], _ln[247], Lit(ref _sh[238], _ln[238], ((V)(8400D)), (true ? V.True : V.False), Lit(ref _sh[237], _ln[237], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(4200D)), ((V)(0.012)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(0.9)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.9))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(1.4)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-1.4))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(9D)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-9D))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(5200D)), ((V)(0D))), Arr(((V)(5280D)), ((V)((-9D))), ((V)("o"))), Arr(((V)(5420D)), ((V)(4D)), ((V)("io"))), Arr(((V)(5600D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[240], _ln[240], ((V)(6000D)), Arr(Arr(((V)(1950D)), ((V)("blink"))), Arr(((V)(4500D)), ((V)("blink")))), Lit(ref _sh[239], _ln[239], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-1D))), ((V)("o"))), Arr(((V)(1700D)), ((V)((-1D)))), Arr(((V)(1880D)), ((V)(1D)), ((V)("io"))), Arr(((V)(3200D)), ((V)(1D))), Arr(((V)(3380D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(0D))), Arr(((V)(3580D)), ((V)((-1D))), ((V)("o"))), Arr(((V)(4400D)), ((V)((-1D)))), Arr(((V)(4580D)), ((V)(0.8)), ((V)("io"))), Arr(((V)(5200D)), ((V)(0.8))), Arr(((V)(5400D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(850D)), ((V)((-0.97))), ((V)("io"))), Arr(((V)(1050D)), ((V)((-0.9))), ((V)("io"))), Arr(((V)(1950D)), ((V)((-0.9)))), Arr(((V)(2550D)), ((V)(0.97)), ((V)("io"))), Arr(((V)(2750D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(3300D)), ((V)(0.9))), Arr(((V)(3750D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(3950D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(3450D)), ((V)(0D))), Arr(((V)(3950D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(4450D)), ((V)(0.7))), Arr(((V)(4950D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(5250D)), ((V)((-0.5)))), Arr(((V)(5800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(900D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(1950D)), ((V)((-4D)))), Arr(((V)(2600D)), ((V)(4D)), ((V)("io"))), Arr(((V)(3300D)), ((V)(4D))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0D))), Arr(((V)(950D)), ((V)((-1.5))), ((V)("io"))), Arr(((V)(1950D)), ((V)((-1.5)))), Arr(((V)(2650D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(3300D)), ((V)(1.5))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(3450D)), ((V)(0D))), Arr(((V)(3950D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4450D)), ((V)((-0.04)))), Arr(((V)(4950D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(5250D)), ((V)(0.03))), Arr(((V)(5800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(850D)), ((V)(10D)), ((V)("io"))), Arr(((V)(1950D)), ((V)(10D))), Arr(((V)(2550D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1950D)), ((V)(0D))), Arr(((V)(2550D)), ((V)(10D)), ((V)("io"))), Arr(((V)(3300D)), ((V)(10D))), Arr(((V)(3750D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0D))), Arr(((V)(550D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(750D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D))), Arr(((V)(2200D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3350D)), ((V)(0D))), Arr(((V)(3550D)), ((V)(1.6)), ((V)("o"))), Arr(((V)(3750D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0D))), Arr(((V)(700D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2150D)), ((V)(0D))), Arr(((V)(2350D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(2550D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3500D)), ((V)(0D))), Arr(((V)(3700D)), ((V)(1.6)), ((V)("o"))), Arr(((V)(3900D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[241], _ln[241], ((V)(5400D)), ((V)(1800D)), NewObj(8).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)((-0.05))), ((V)("o"))), Arr(((V)(480D)), ((V)(0.38)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.4)), ((V)("l"))), Arr(((V)(1030D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(1180D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(1340D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(1520D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.85)), ((V)("o"))), Arr(((V)(920D)), ((V)(0.85))), Arr(((V)(1040D)), ((V)(0D)), ((V)("o"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(1D)), ((V)("o"))), Arr(((V)(1500D)), ((V)(1D))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0.45)), ((V)("o"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(980D)), ((V)(0D))), Arr(((V)(1110D)), ((V)(3.5)), ((V)("o"))), Arr(((V)(1240D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_36, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(18D)), ((V)("io"))), Arr(((V)(900D)), ((V)(20D))), Arr(((V)(1050D)), ((V)((-4D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_37, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(12D)), ((V)("io"))), Arr(((V)(900D)), ((V)(14D))), Arr(((V)(1050D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(1000D)), ((V)(0.6))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[242], _ln[242], ((V)(5400D)), Arr(Arr(((V)(1750D)), ((V)("blink"))), Arr(((V)(4450D)), ((V)("blink")))), NewObj(7).Put("spin", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-25D))), ((V)("io"))), Arr(((V)(1450D)), ((V)(375D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(360D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(360D))), Arr(((V)(3200D)), ((V)(335D)), ((V)("io"))), Arr(((V)(4150D)), ((V)(735D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(720D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(900D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3600D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(700D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(1250D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(1600D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(3400D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(3950D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(4300D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(550D)), ((V)(0D))), Arr(((V)(850D)), ((V)(4D)), ((V)("o"))), Arr(((V)(1200D)), ((V)(4D))), Arr(((V)(1450D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3250D)), ((V)(0D))), Arr(((V)(3550D)), ((V)(4D)), ((V)("o"))), Arr(((V)(3900D)), ((V)(4D))), Arr(((V)(4150D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_36, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(750D)), ((V)(35D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(35D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(3450D)), ((V)(35D)), ((V)("o"))), Arr(((V)(4000D)), ((V)(35D))), Arr(((V)(4200D)), ((V)(0D)), ((V)("io")))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(1700D)), ((V)(0.7))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(4400D)), ((V)(0.7))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(1D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(1D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(1D))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[243], _ln[243], ((V)(5700D)), ((V)(1900D)), NewObj(7).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0.24)), ((V)("io"))), Arr(((V)(410D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(640D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(780D)), ((V)((-0.12))), ((V)("i"))), Arr(((V)(820D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(960D)), ((V)((-0.07))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.035)), ((V)("io"))), Arr(((V)(1260D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)(0D))), Arr(((V)(620D)), ((V)(18D)), ((V)("o"))), Arr(((V)(820D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_36, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(460D)), ((V)(38D)), ((V)("o"))), Arr(((V)(700D)), ((V)(26D)), ((V)("io"))), Arr(((V)(830D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_37, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(450D)), ((V)(10D)), ((V)("o"))), Arr(((V)(650D)), ((V)(2D)), ((V)("io"))), Arr(((V)(830D)), ((V)(12D)), ((V)("o"))), Arr(((V)(1000D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io")))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(450D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(850D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(500D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(820D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(430D)), ((V)(0D)), ((V)("io"))), Arr(((V)(800D)), ((V)(0D))), Arr(((V)(840D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[244], _ln[244], ((V)(7200D)), ((V)(2400D)), NewObj(10).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(270D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(600D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(640D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(760D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(860D)), ((V)(0.18)), ((V)("io"))), Arr(((V)(930D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(1140D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(1260D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(1300D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(1440D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)(13D)), ((V)("o"))), Arr(((V)(640D)), ((V)(0D)), ((V)("i"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(13D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("i"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-7D))), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(7D)), ((V)("io"))), Arr(((V)(1360D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(720D)), ((V)(4D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(3D)), ((V)("io"))), Arr(((V)(1380D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_36, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(330D)), ((V)(48D)), ((V)("o"))), Arr(((V)(640D)), ((V)(40D))), Arr(((V)(700D)), ((V)(24D)), ((V)("io"))), Arr(((V)(860D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(990D)), ((V)(48D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(40D))), Arr(((V)(1400D)), ((V)(24D)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io")))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(16D)), ((V)("io"))), Arr(((V)(600D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(900D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(1500D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1800D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(2100D)), ((V)(10D)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.5))))).Put("ly", Arr(Arr(((V)(0D)), ((V)((-0.3)))))).V), Lit(ref _sh[245], _ln[245], ((V)(5200D)), Arr(Arr(((V)(2400D)), ((V)("blink2")))), NewObj(14).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0.16)), ((V)("o"))), Arr(((V)(380D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(700D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(900D)), ((V)(0.12)), ((V)("o"))), Arr(((V)(1050D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)(0.1)), ((V)("o"))), Arr(((V)(3900D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(4200D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(4350D)), ((V)(0.08)), ((V)("o"))), Arr(((V)(4550D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(560D)), ((V)(9D)), ((V)("o"))), Arr(((V)(880D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3820D)), ((V)(0D))), Arr(((V)(4020D)), ((V)(6D)), ((V)("o"))), Arr(((V)(4300D)), ((V)(0D)), ((V)("i"))))).Put("x", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(880D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(2500D)), ((V)((-7D)))), Arr(((V)(3300D)), ((V)(0D)), ((V)("io"))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-5D))), ((V)("o"))), Arr(((V)(880D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1100D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(900D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io"))))).Put("wide", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(340D)), ((V)(1D)), ((V)("o"))), Arr(((V)(2300D)), ((V)(1D))), Arr(((V)(2700D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.3))), Arr(((V)(3800D)), ((V)(1D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(1D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.7)), ((V)("o"))), Arr(((V)(1900D)), ((V)(0.65))), Arr(((V)(2300D)), ((V)(0.15)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.1))), Arr(((V)(3800D)), ((V)(0.65)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.55))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(280D)), ((V)(1D))), Arr(((V)(360D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(2300D)), ((V)(0.6))), Arr(((V)(2700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(1D))), Arr(((V)(3800D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.6))), Arr(((V)(4900D)), ((V)(1D)), ((V)("io"))))).Spread(Call(AR_36, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)(34D)), ((V)("o"))), Arr(((V)(1900D)), ((V)(30D))), Arr(((V)(2400D)), ((V)(8D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(8D))), Arr(((V)(3800D)), ((V)(34D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(30D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_37, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-12D))), ((V)("o"))), Arr(((V)(1700D)), ((V)((-10D)))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)((-10D))), ((V)("o"))), Arr(((V)(4500D)), ((V)((-8D)))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Put("lx", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2500D)), ((V)(0D))), Arr(((V)(2650D)), ((V)((-0.9))), ((V)("o"))), Arr(((V)(3000D)), ((V)((-0.9)))), Arr(((V)(3150D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(3550D)), ((V)(0.9))), Arr(((V)(3700D)), ((V)(0D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2550D)), ((V)(0D))), Arr(((V)(2900D)), ((V)((-0.35))), ((V)("io"))), Arr(((V)(3100D)), ((V)((-0.35)))), Arr(((V)(3450D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(3600D)), ((V)(0.35))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.25)), ((V)("o"))), Arr(((V)(1500D)), ((V)(0.2))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(2000D)), ((V)(0.6))), Arr(((V)(2600D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[246], _ln[246], ((V)(9000D)), (true ? V.True : V.False), Arr(Arr(((V)(8550D)), ((V)("blink2")))), NewObj(10).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.9))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(1D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(1100D)), ((V)((-0.08)))), Arr(((V)(1500D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(2800D)), ((V)(0.05))), Arr(((V)(4100D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(5400D)), ((V)(0.03)), ((V)("s"))), Arr(((V)(6700D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(8000D)), ((V)(0.05)), ((V)("s"))), Arr(((V)(8250D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(8500D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(8800D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_36, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(36D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(36D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io")))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(2300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(2800D)), ((V)(1D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(1D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("o"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.4))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2800D)), ((V)((-0.4))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.4)))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(7D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(7D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_37, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(8D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(8D))), Arr(((V)(8300D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io")))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(8200D)), ((V)(0.3))), Arr(((V)(8400D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3400D)), ((V)((-0.3))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.3)))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io"))))).V));
RELEASE_39 = Lit(ref _sh[248], _ln[248], ((V)(1000D)), NewObj(5).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(3D)), ((V)("o"))), Arr(((V)(270D)), ((V)(0D)), ((V)("i"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(700D)), ((V)(0.8))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_37, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(300D)), ((V)(6D)), ((V)("io"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io")))))).V);
POKE_40 = Fn((V _arrowThis6734, int _argc6727, V s_6733, V _a6730, V _a6731, V _a6732, V[] _rest6728) => {
return Lit(ref _sh[250], _ln[250], ((V)(1100D)), Lit(ref _sh[249], _ln[249], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)((4D * ToNum(s_6733)))), ((V)("o"))), Arr(((V)(300D)), ((V)(((-1.6) * ToNum(s_6733)))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(40D)), ((V)(1D)), ((V)("o"))), Arr(((V)(170D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(850D)), ((V)(0.3))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)(0.06)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(380D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(580D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(680D)), ((V)((-0.01))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))))));
}, 1, "", true);
HYAW_41 = New(GV("Set", ref _ic6160[3292]), Arr());
SOFT_42 = New(GV("Set", ref _ic6160[3293]), Arr(((V)("mittens")), ((V)("biscuit")), ((V)("prickle")), ((V)("nibbles")), ((V)("quill")), ((V)("poppy")), ((V)("duchess")), ((V)("mamapaws")), ((V)("waffles")), ((V)("truffle")), ((V)("ribbit"))));
DENT_44 = Lit(ref _sh[252], _ln[252], ((V)(600D)), Lit(ref _sh[251], _ln[251], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(50D)), ((V)(0.05)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(360D)), ((V)(0D)), ((V)("io"))))));
PRE_49 = Lit(ref _sh[276], _ln[276], Lit(ref _sh[253], _ln[253], ((V)(3D)), ((V)(9D)), ((V)((-6D))), ((V)(90D)), ((V)(650D)), Arr(((V)(0.5)), ((V)(0.9))), Arr(((V)("#d9a35a")), ((V)("#b77a3a")), ((V)("#f0c890"))), ((V)("dot"))), Lit(ref _sh[254], _ln[254], ((V)(5D)), ((V)(20D)), ((V)((-16D))), ((V)(80D)), ((V)(750D)), Arr(((V)(0.7)), ((V)(1.2))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[255], _ln[255], ((V)(8D)), ((V)(28D)), ((V)((-28D))), ((V)(95D)), ((V)(820D)), Arr(((V)(0.8)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[256], _ln[256], ((V)(1D)), ((V)(0.6)), ((V)(3D)), ((V)(16D)), ((V)(1150D)), Arr(((V)(1D)), ((V)(1.2))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[257], _ln[257], ((V)(2D)), ((V)(5D)), ((V)(24D)), ((V)((-15D))), ((V)(75D)), ((V)(760D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop")), ((V)(1D))), Lit(ref _sh[258], _ln[258], ((V)(2D)), ((V)(7D)), ((V)((-9D))), ((V)((-3D))), ((V)(1700D)), Arr(((V)(1.2)), ((V)(2.6))), ((V)("bubble"))), Lit(ref _sh[259], _ln[259], ((V)(1D)), ((V)(3D)), ((V)(7D)), ((V)((-6D))), ((V)((-1.5))), ((V)(2600D)), Arr(((V)(3.6)), ((V)(4.6))), ((V)("bubble")), ((V)(1D))), Lit(ref _sh[260], _ln[260], ((V)(4D)), ((V)(16D)), ((V)((-6D))), ((V)(0D)), ((V)(700D)), Arr(((V)(1.4)), ((V)(2.4))), Arr(((V)("#fff3a0")), ((V)("#ffffff"))), ((V)("star"))), Lit(ref _sh[261], _ln[261], ((V)(1D)), ((V)(7D)), ((V)((-12D))), ((V)((-2D))), ((V)(1300D)), Arr(((V)(0.8)), ((V)(1.1))), ((V)("heart"))), Lit(ref _sh[262], _ln[262], ((V)(1D)), ((V)(7D)), ((V)((-7D))), ((V)((-1D))), ((V)(1900D)), Arr(((V)(1D)), ((V)(1.3))), Arr(((V)("#8fae55")), ((V)("#a3c266"))), ((V)("wave"))), Lit(ref _sh[263], _ln[263], ((V)(2D)), ((V)(3D)), ((V)((-13D))), ((V)((-4D))), ((V)(900D)), Arr(((V)(1.6)), ((V)(2.6))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[264], _ln[264], ((V)(2D)), ((V)(9D)), ((V)((-3D))), ((V)(0D)), ((V)(1300D)), Arr(((V)(1.6)), ((V)(2.8))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[265], _ln[265], ((V)(1D)), ((V)(2D)), ((V)(20D)), ((V)((-10D))), ((V)(70D)), ((V)(800D)), Arr(((V)(0.7)), ((V)(0.8))), Arr(((V)("#2a1a30"))), ((V)("seed")), ((V)(1D))), Lit(ref _sh[266], _ln[266], ((V)(9D)), ((V)(20D)), ((V)(2D)), ((V)(18D)), ((V)(620D)), Arr(((V)(0.5)), ((V)(1D))), Arr(((V)("#d6f2fc")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[267], _ln[267], ((V)(1D)), ((V)(9D)), ((V)((-11D))), ((V)((-2D))), ((V)(1400D)), Arr(((V)(1D)), ((V)(1D))), Arr(((V)("#8f3cf2")), ((V)("#ff5cc6")), ((V)("#2f7fd6"))), ((V)("note"))), Lit(ref _sh[268], _ln[268], ((V)(1D)), ((V)(0D)), ((V)(2D)), ((V)(20D)), ((V)(900D)), Arr(((V)(1.1)), ((V)(1.1))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[269], _ln[269], ((V)(1D)), ((V)(0D)), ((V)(2.2)), ((V)((-24D))), ((V)(120D)), ((V)(3600D)), Arr(((V)(1D)), ((V)(1.15))), ((V)("duck")), ((V)(1D)), ((V)(1D))), Lit(ref _sh[270], _ln[270], ((V)(3D)), ((V)(8D)), ((V)((-2D))), ((V)(5D)), ((V)(1500D)), Arr(((V)(0.35)), ((V)(0.75))), Arr(((V)("#fff1d6")), ((V)("#d2b6f4")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[271], _ln[271], ((V)(4D)), ((V)(22D)), ((V)((-22D))), ((V)(90D)), ((V)(950D)), Arr(((V)(0.7)), ((V)(0.9))), Arr(((V)("#ffd84a")), ((V)("#7cc8ff")), ((V)("#9be38a")), ((V)("#ffffff")), ((V)("#ff5cc6"))), ((V)("seed"))), Lit(ref _sh[272], _ln[272], ((V)(3D)), ((V)(10D)), ((V)(2D)), ((V)(70D)), ((V)(900D)), Arr(((V)(0.45)), ((V)(0.75))), Arr(((V)("#ffffff")), ((V)("#f2f0ff")), ((V)("#fffbe6"))), ((V)("dot"))), Lit(ref _sh[273], _ln[273], ((V)(3D)), ((V)(14D)), ((V)((-15D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#e8352a")), ((V)("#ff5a4a")), ((V)("#c8241c"))), ((V)("drop"))), Lit(ref _sh[274], _ln[274], ((V)(4D)), ((V)(18D)), ((V)((-20D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.8)), ((V)(1.3))), Arr(((V)("#8a5a3a")), ((V)("#b07a52"))), ((V)("drop"))), Lit(ref _sh[275], _ln[275], ((V)(1D)), ((V)(3D)), ((V)(26D)), ((V)((-3D))), ((V)(0D)), ((V)(1000D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#9ad8cc")), ((V)("#7cc8ff"))), ((V)("wisp")), ((V)(1D))));
DUCK_54 = ((V)("<ellipse cx=\"0.2\" cy=\"-2\" rx=\"3.5\" ry=\"2.3\" fill=\"#e9a512\"/><ellipse cx=\"-0.2\" cy=\"-2.4\" rx=\"3.1\" ry=\"1.9\" fill=\"#ffd43b\"/><path d=\"M-3 -2.6 L-4.5 -4.2 L-2.4 -3.5Z\" fill=\"#ffd43b\"/><path d=\"M-1.6 -2.6 Q0 -1.2 1.4 -2.6\" stroke=\"#e9a512\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"1.95\" cy=\"-4.85\" r=\"1.85\" fill=\"#e9a512\"/><circle cx=\"1.8\" cy=\"-5\" r=\"1.75\" fill=\"#ffd43b\"/><ellipse cx=\"3.7\" cy=\"-4.6\" rx=\"1.05\" ry=\"0.5\" fill=\"#ff8a2a\"/><circle cx=\"2.4\" cy=\"-5.4\" r=\"0.36\" fill=\"#2a1a30\"/><ellipse cx=\"1.1\" cy=\"-5.8\" rx=\"0.6\" ry=\"0.35\" fill=\"#fff8d0\"/><ellipse cx=\"-1.2\" cy=\"-3.3\" rx=\"1\" ry=\"0.4\" fill=\"#fff8d0\" opacity=\"0.8\"/>"));
bub_55 = Fn((V _arrowThis6745, int _argc6735, V x_6741, V y_6742, V r_6743, V op_6744, V[] _rest6736) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N(H397(ToNum(x_6741))).S("\" cy=\"").N(H397(ToNum(y_6742))).S("\" r=\"").N(H397(ToNum(r_6743))).S("\" fill=\"#ffffff\" stroke=\"#cfe8f4\" stroke-width=\"0.35\" opacity=\"").N(H397(ToNum(op_6744))).S("\"/><circle cx=\"").N(H397((ToNum(x_6741) - (ToNum(r_6743) * 0.35)))).S("\" cy=\"").N(H397((ToNum(y_6742) - (ToNum(r_6743) * 0.38)))).S("\" r=\"").N(H397((ToNum(r_6743) * 0.26))).S("\" fill=\"#eaf7ff\" opacity=\"").N(H397(ToNum(op_6744))).S("\"/>").End()));
}, 4, "", true);
blinkC_58 = Fn((V _arrowThis6753, int _argc6746, V t_6752, V _a6749, V _a6750, V _a6751, V[] _rest6747) => {
MC[] _mc6754 = _mc;
return (LtN(t_6752, 0D) ? ((V)(0D)) : (LtN(t_6752, 75D) ? InvokeC(EZ_18, "i", ref _mc6754[766], ((V)((ToNum(t_6752) / 75D)))) : ((V)((LtN(t_6752, 105D) ? 1D : (LtN(t_6752, 240D) ? (1D - ToNum(InvokeC(EZ_18, "o", ref _mc6754[767], ((V)(((ToNum(t_6752) - 105D) / 135D)))))) : 0D))))));
}, 1, "", true);
FX_61 = NewObj(3).Put("sleep", Fn((V _self6755, int _argc6756, V I_6762, V t_6763, V _a6760, V _a6761, V[] _rest6757) => {
IC[] _ic6768 = _ic;
JsStrBuf h_6764 = null;
V x0_6765 = default;
V y0_6766 = default;
if (_self6755.IsNullish) _self6755 = GlobalV;
if ((LtN(t_6763, 2900D) || GtN(t_6763, 8150D))) {
return ((V)(""));
}
h_6764 = JsStrBuf.Local("");
{ V _t6767 = GetC(I_6762, "topW", ref _ic6768[3294]);
{ V _t6769 = ListOf(_t6767);
{ V _t6770 = GetIdx(_t6769, 0D);
x0_6765 = _t6770; }
{ V _t6771 = GetIdx(_t6769, 1D);
y0_6766 = _t6771; }
} }
{
double i_6772 = 0;
i_6772 = 0D;
while (true) {
if (!((i_6772 < 3D))) break;
double u_6774 = 0;
V x_6775 = default;
double y_6776 = 0;
u_6774 = ((((ToNum(t_6763) - 2900D) / 2600D) + (i_6772 / 3D)) % 1D);
x_6775 = Add(Add(Add(x0_6765, ((V)(16D))), ((V)((u_6774 * 14D)))), ((V)((FdLibm.Sin((u_6774 * TAU_12)) * 2D))));
y_6776 = (ToNum(Add(y0_6766, ((V)(4D)))) - (u_6774 * 22D));
h_6764.S("<text x=\"").N(H397(ToNum(x_6775))).S("\" y=\"").N(H397(y_6776)).S("\" font-family=\"Fredoka,sans-serif\" font-weight=\"700\" font-size=\"").N(H397((5D + (u_6774 * 5D)))).S("\" fill=\"#8f3cf2\" stroke=\"#ffffff\" stroke-width=\"0.6\" paint-order=\"stroke\" opacity=\"").N(H397(FdLibm.Sin((System.Math.PI * u_6774)))).S("\">z</text>");
i_6772++;
}
}
return ((V)(h_6764.Str));
return default;
}, 2, "sleep", false)).Put("happy", Fn((V _self6777, int _argc6778, V I_6784, V t_6785, V _a6782, V _a6783, V[] _rest6779) => {
JsStrBuf h_6786 = null;
if (_self6777.IsNullish) _self6777 = GlobalV;
h_6786 = JsStrBuf.Local("");
{
double i_6787 = 0;
i_6787 = 0D;
while (true) {
if (!((i_6787 < 8D))) break;
double a_6789 = 0;
double u_6790 = 0;
double r_6791 = 0;
a_6789 = (((i_6787 / 8D) * TAU_12) + (i_6787 * 0.7));
u_6790 = (((ToNum(t_6785) / 900D) + (i_6787 / 8D)) % 1D);
r_6791 = (36D * (0.55 + (0.45 * u_6790)));
h_6786.S("<path d=\"").V(Call(star4_33, V.Undef, ((V)((50D + (FdLibm.Cos(a_6789) * r_6791)))), ((V)((52D + ((FdLibm.Sin(a_6789) * r_6791) * 0.8)))), ((V)((1.2 + (2.2 * FdLibm.Sin((System.Math.PI * u_6790)))))))).S("\" fill=\"").S((NumTruthy((i_6787 % 2D)) ? "#fff3a0" : "#ffffff")).S("\" opacity=\"").N(H397(FdLibm.Sin((System.Math.PI * u_6790)))).S("\"/>");
i_6787++;
}
}
return ((V)(h_6786.Str));
return default;
}, 2, "happy", false)).Put("surprised", Fn((V _self6792, int _argc6793, V I_6799, V t_6800, V _a6797, V _a6798, V[] _rest6794) => {
MC[] _mc6825 = _mc;
IC[] _ic6807 = _ic;
double u_6801 = 0;
V x0_6802 = default;
V y0_6803 = default;
double a_6804 = 0;
JsStrBuf h_6805 = null;
if (_self6792.IsNullish) _self6792 = GlobalV;
u_6801 = H393(((ToNum(t_6800) - 300D) / 700D), 0D, 1D);
if (((u_6801 <= 0D) || (u_6801 >= 1D))) {
return ((V)(""));
}
{ V _t6806 = GetC(I_6799, "topW", ref _ic6807[3295]);
{ V _t6808 = ListOf(_t6806);
{ V _t6809 = GetIdx(_t6808, 0D);
x0_6802 = _t6809; }
{ V _t6810 = GetIdx(_t6808, 1D);
y0_6803 = _t6810; }
} }
a_6804 = FdLibm.Sin((System.Math.PI * u_6801));
h_6805 = new JsStrBuf("");
InvokeC(Arr(((V)((-34D))), ((V)(0D)), ((V)(34D))), "forEach", ref _mc6825[768], Fn((V _arrowThis6818, int _argc6811, V d_6817, V _a6814, V _a6815, V _a6816, V[] _rest6812) => {
double r_6819 = 0;
double s_6820 = 0;
V x1_6821 = default;
double y1_6822 = 0;
V x2_6823 = default;
double y2_6824 = 0;
r_6819 = (ToNum(d_6817) * D2R_11);
s_6820 = (6D + (u_6801 * 4D));
x1_6821 = Add(x0_6802, ((V)((FdLibm.Sin(r_6819) * s_6820))));
y1_6822 = ((ToNum(y0_6803) - 3D) - (FdLibm.Cos(r_6819) * s_6820));
x2_6823 = Add(x0_6802, ((V)((FdLibm.Sin(r_6819) * (s_6820 + 5D)))));
y2_6824 = ((ToNum(y0_6803) - 3D) - (FdLibm.Cos(r_6819) * (s_6820 + 5D)));
h_6805.S("<path d=\"M").N(H397(ToNum(x1_6821))).S(" ").N(H397(y1_6822)).S(" L").N(H397(ToNum(x2_6823))).S(" ").N(H397(y2_6824)).S("\" stroke=\"#8f3cf2\" stroke-width=\"1.6\" stroke-linecap=\"round\" opacity=\"").N(H397(a_6804)).S("\"/>");
return default;
}, 1, "", true));
return ((V)(h_6805.Str));
return default;
}, 2, "surprised", false)).V;
ALL_65 = New(GV("Set", ref _ic6160[3296]));
raf_66 = ((V)(0D));
last_67 = ((V)(0D));
UID_68 = 0D;
kick_70 = Fn((V _arrowThis6832, int _argc6826, V _a6828, V _a6829, V _a6830, V _a6831, V[] _rest6827) => {
IC[] _ic6833 = _ic;
if (!(Truthy(raf_66))) {
last_67 = ((V)(0D));
raf_66 = Call(GV("requestAnimationFrame", ref _ic6833[3297]), V.Undef, loop_69);
}
return default;
}, 0, "", true);
Call(GV("setInterval", ref _ic6160[3304]), V.Undef, Fn((V _arrowThis6852, int _argc6846, V _a6848, V _a6849, V _a6850, V _a6851, V[] _rest6847) => {
MC[] _mc6854 = _mc;
IC[] _ic6853 = _ic;
V n_6841 = default;
n_6841 = InvokeC(GV("performance", ref _ic6853[3301]), "now", ref _mc6854[770]);
if (Truthy((GetC(ALL_65, "size", ref _ic6853[3302]) is var _t6855 && !Truthy(_t6855) ? _t6855 : (((ToNum(n_6841) - ToNum(last_67)) > 80D) ? V.True : V.False)))) {
V r_6845 = default;
r_6845 = raf_66;
raf_66 = ((V)(0D));
if (Truthy(r_6845)) {
Call(GV("cancelAnimationFrame", ref _ic6853[3303]), V.Undef, r_6845);
}
Call(loop_69, V.Undef, n_6841);
}
return default;
}, 0, "", true), ((V)(50D)));
LPARTS_71 = Arr(Arr(((V)("mane")), ((V)(40D))), Arr(((V)("tail")), ((V)(16D)), ((V)("tube"))), Arr(((V)("body")), ((V)(36D))), Arr(((V)("earL")), ((V)(18D)), ((V)("tube"))), Arr(((V)("earR")), ((V)(18D)), ((V)("tube"))), Arr(((V)("head")), ((V)(40D))), Arr(((V)("armL")), ((V)(16D))), Arr(((V)("armR")), ((V)(16D))), Arr(((V)("footL")), ((V)(13D))), Arr(((V)("footR")), ((V)(13D))));
LOCC_72 = Lit(ref _sh[277], _ln[277], Arr(Arr(((V)("head")), ((V)(0.75))), Arr(((V)("armL")), ((V)(0.6))), Arr(((V)("armR")), ((V)(0.6)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.6)))));
LRECT_73 = ((V)("M-90 -110H190V210H-90Z "));
LOOK0_74 = Lit(ref _sh[278], _ln[278], Arr(((V)(0.75)), ((V)(0.55))), ((V)(0.5)), ((V)(0.42)), ((V)("#fff4dc")), ((V)(1.05)), ((V)(0D)), ((V)(1D)));
MODES_75 = NewObj(4).Put("1", Lit(ref _sh[279], _ln[279], ((V)(0D)))).Put("2", Lit(ref _sh[280], _ln[280], ((V)(0.7)), ((V)("#4a3a2e")))).Put("3", Lit(ref _sh[281], _ln[281], ((V)(1.05)), ((V)("#4a3a2e")))).Put("4", Lit(ref _sh[282], _ln[282], ((V)(1.05)), V.Null)).V;
LOOK_76 = 4D;
rgbP_77 = FnTup((V _arrowThis6863, int _argc6856, V c_6862, V _a6859, V _a6860, V _a6861, V[] _rest6857) => {
MC[] _mc6868 = _mc;
V m_6864 = default;
V h_6865 = default;
V x_6866 = default;
m_6864 = InvokeC(((V)(ToStrS((c_6862 is var _t6867 && Truthy(_t6867) ? _t6867 : ((V)("")))))), "match", ref _mc6868[771], NewRegExp(RX12, "rgba?\\(([\\d.]+),\\s*([\\d.]+),\\s*([\\d.]+)", ""));
if (Truthy(m_6864)) {
return new Tup(((V)(ToNum(GetI(m_6864, 1)))), ((V)(ToNum(GetI(m_6864, 2)))), ((V)(ToNum(GetI(m_6864, 3)))));
}
h_6865 = InvokeC(((V)(ToStrS((c_6862 is var _t6869 && Truthy(_t6869) ? _t6869 : ((V)("")))))), "match", ref _mc6868[772], NewRegExp(RX13, "^#([\\da-f]{3}|[\\da-f]{6})$", "i"));
if (!(Truthy(h_6865))) {
return Tup.Of(V.Null);
}
x_6866 = GetI(h_6865, 1);
if (SEqN(GetLen(x_6866), 3D)) {
x_6866 = InvokeC(x_6866, "replace", ref _mc6868[773], NewRegExp(RX14, ".", "g"), ((V)("$&$&")));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(2D)), ((V)(4D))), "map", ref _mc6868[775], Fn((V _arrowThis6877, int _argc6870, V i_6876, V _a6873, V _a6874, V _a6875, V[] _rest6871) => {
MC[] _mc6878 = _mc;
return ((V)(ParseInt(InvokeC(x_6866, "slice", ref _mc6878[774], i_6876, Add(i_6876, ((V)(2D)))), ((V)(16D)))));
}, 1, "", true)));
return default;
}, 1, "", true);
lineOf_81 = Fn((V _arrowThis6886, int _argc6879, V c_6885, V _a6882, V _a6883, V _a6884, V[] _rest6880) => {
V h_6887 = default;
V s_6888 = default;
V l_6889 = default;
{ Tup _t6890 = CallT(hsl_79, V.Undef, c_6885).Listed();
h_6887 = _t6890.Get(0);
s_6888 = _t6890.Get(1);
l_6889 = _t6890.Get(2);
}
if (LtN(s_6888, 0.1)) {
h_6887 = (LtN(s_6888, 0.03) ? ((V)(0.08)) : h_6887);
s_6888 = ((V)(0.22));
}
return Call(hex_80, V.Undef, Arr(h_6887, ((V)(Min(1D, ((ToNum(s_6888) * 1.12) + 0.06)))), ((V)(Max(0.1, Min(0.42, (ToNum(l_6889) * 0.42)))))));
return default;
}, 1, "", true);
shadeOf_82 = Fn((V _arrowThis6898, int _argc6891, V c_6897, V _a6894, V _a6895, V _a6896, V[] _rest6892) => {
V h_6899 = default;
V s_6900 = default;
V l_6901 = default;
{ Tup _t6902 = CallT(hsl_79, V.Undef, c_6897).Listed();
h_6899 = _t6902.Get(0);
s_6900 = _t6902.Get(1);
l_6901 = _t6902.Get(2);
}
return Call(hex_80, V.Undef, Arr(h_6899, ((V)(Min(1D, ((ToNum(s_6900) * 1.05) + 0.05)))), ((V)((ToNum(l_6901) * 0.55)))));
return default;
}, 1, "", true);
mixHex_83 = Fn((V _arrowThis6912, int _argc6903, V a_6909, V b_6910, V t_6911, V _a6908, V[] _rest6904) => {
MC[] _mc6924 = _mc;
V A_6913 = default;
V B_6914 = default;
A_6913 = Call(rgbP_77, V.Undef, a_6909);
B_6914 = Call(rgbP_77, V.Undef, b_6910);
return Call(hex_80, V.Undef, Call(hsl_79, V.Undef, InvokeC(A_6913, "map", ref _mc6924[776], Fn((V _arrowThis6923, int _argc6915, V v_6921, V i_6922, V _a6919, V _a6920, V[] _rest6916) => {
return Add(v_6921, ((V)(((ToNum(GetK(B_6914, i_6922)) - ToNum(v_6921)) * ToNum(t_6911)))));
}, 2, "", true))));
return default;
}, 3, "", true);
FACE_85 = New(GV("Map", ref _ic6160[3305]));
SVGNS_90 = ((V)("http://www.w3.org/2000/svg"));
FIDGETS_96 = Arr();
FIDK_97 = NewObj(0).V;
PRESS_98 = NewObj(0).V;
REL_99 = NewObj(0).V;
SetC(GV("window", ref _ic6160[3311]), "RiveRig", Lit(ref _sh[283], _ln[283], ((V)(2D)), Fn((V _arrowThis6932, int _argc6925, V m_6931, V _a6928, V _a6929, V _a6930, V[] _rest6926) => {
MC[] _mc6945 = _mc;
LOOK_76 = (SEq(m_6931, (true ? V.True : V.False)) ? 4D : (SEq(m_6931, (false ? V.True : V.False)) ? 0D : Max(0D, Min(4D, ((double)(ToInt32(ToNum(m_6931)) | ToInt32(0D)))))));
InvokeC(ALL_65, "forEach", ref _mc6945[778], Fn((V _arrowThis6940, int _argc6933, V I_6939, V _a6936, V _a6937, V _a6938, V[] _rest6934) => {
MC[] _mc6942 = _mc;
IC[] _ic6941 = _ic;
Call(applyLook_86, V.Undef, I_6939);
try {
Call(tick_59, V.Undef, I_6939, InvokeC(GV("performance", ref _ic6941[3306]), "now", ref _mc6942[777]), ((V)(0.016)));
} catch (System.Exception _ex6943) {
V e_6944 = default;
e_6944 = Caught(_ex6943);

}
return default;
}, 1, "", true));
return default;
}, 1, "setLook", true), Fn((V _arrowThis6952, int _argc6946, V _a6948, V _a6949, V _a6950, V _a6951, V[] _rest6947) => {
return ((V)(LOOK_76));
}, 0, "look", true), lineOf_81, HYAW_41, SOFT_42, DEFS_34, mount_95, STATES_38, REST_35, FIDGETS_96, FIDK_97, PRESS_98, REL_99, PRE_49, EZ_18, kv_19, r2_14, star4_33, clamp_13, SM_16, Fn((V _arrowThis6960, int _argc6953, V o_6959, V _a6956, V _a6957, V _a6958, V[] _rest6954) => {
return Object_assign(STATES_38, o_6959);
}, 1, "add", true), emit_51, Fn((V _arrowThis6968, int _argc6961, V I_6967, V _a6964, V _a6965, V _a6966, V[] _rest6962) => {
MC[] _mc6970 = _mc;
IC[] _ic6969 = _ic;
try {
Call(tick_59, V.Undef, I_6967, InvokeC(GV("performance", ref _ic6969[3307]), "now", ref _mc6970[779]), ((V)(0.016)));
} catch (System.Exception _ex6971) {
V e_6972 = default;
e_6972 = Caught(_ex6971);
if (!(Truthy(GetC(I_6967, "err", ref _ic6969[3308])))) {
SetC(I_6967, "err", ((V)(1D)), ref _ic6969[3309]);
InvokeC(GV("console", ref _ic6969[3310]), "error", ref _mc6970[780], ((V)("RiveRig")), e_6972);
}
}
return default;
}, 1, "tick1", true)), ref _ic6160[3312]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
