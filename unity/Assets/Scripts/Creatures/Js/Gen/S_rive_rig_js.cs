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
        static double H171(double t_151) { return ((t_151 * t_151) * (3D - (2D * t_151))); }
        // clamp (rive-rig.js:20), called directly
        static double H396(double v_399, double a_397, double b_398) { return Max(a_397, Min(b_398, v_399)); }
        // SM (rive-rig.js:21), called directly
        static double H394(double x_395) { x_395 = H396(x_395, 0D, 1D); return ((x_395 * x_395) * (3D - (2D * x_395))); }
        // r2 (rive-rig.js:20), called directly
        static double H400(double n_401) { return (Round((n_401 * 100D)) / 100D); }
        // vis (rive-rig.js:591), called directly
        static double H1179(double z_1167) { return H394(((z_1167 - 1.5) / 6D)); }
        // lerp (rive-rig.js:20), called directly
        static double H2269(double a_2270, double b_2271, double t_2272) { return (a_2270 + ((b_2271 - a_2270) * t_2272)); }
        // hs (rive-rig.js:936), called directly
        static double H3666(double i_3639) { return ((((FdLibm.Sin(((i_3639 * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D); }
        // wrap (rive-rig.js:66), called directly
        static double H6481(double a_6462) { return FdLibm.Atan2(FdLibm.Sin(a_6462), FdLibm.Cos(a_6462)); }
        // clamp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_clamp(double p0, double p1, double p2) => H396(p0, p1, p2);
        // SM, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_SM(double p0) => H394(p0);
        // r2, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_r2(double p0) => H400(p0);
        // lerp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_lerp(double p0, double p1, double p2) => H2269(p0, p1, p2);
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
_ic = NewIC(3323);
_mc = NewMC(783);
_sh = new Shape[287];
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
new string[] { "mk", "ellS", "ellS1", "ellAx1", "toD", "parsePath", "ellAx", "smoothD", "SM", "clamp", "lerp", "r2", "D2R", "TAU", "Fol", "earSec", "flat", "hull", "closedD" },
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
IC[] _ic6171 = _ic;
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
V ELB_23 = default;
V ellS1_24 = default;
V furRing_25 = default;
V furPts_26 = default;
V toD_27 = default;
V smoothD_28 = default;
V flat_29 = default;
V hull_30 = default;
V closedD_31 = default;
V ellAx_32 = default;
V ellAx1_33 = default;
V earSec_34 = default;
V mk_35 = default;
V star4_36 = default;
V DEFS_37 = default;
V REST_38 = default;
V AR_39 = default;
V ER_40 = default;
V STATES_41 = default;
V RELEASE_42 = default;
V POKE_43 = default;
V HYAW_44 = default;
V SOFT_45 = default;
V poseAt_46 = default;
V DENT_47 = default;
V setState_48 = default;
V fire_49 = default;
V poke_50 = default;
V region_51 = default;
V PRE_52 = default;
V where_53 = default;
V emit_54 = default;
V drawParts_55 = default;
V wPrep_56 = default;
V DUCK_57 = default;
V bub_58 = default;
V dustBath_59 = default;
V water_60 = default;
V blinkC_61 = default;
V tick_62 = default;
V whipFx_63 = default;
V FX_64 = default;
V render_65 = default;
V coatBuild_66 = default;
V hogBuild_67 = default;
V ALL_68 = default;
V raf_69 = default;
V last_70 = default;
double UID_71 = 0;
V loop_72 = default;
V kick_73 = default;
V LPARTS_74 = default;
V LOCC_75 = default;
V LRECT_76 = default;
V LOOK0_77 = default;
V MODES_78 = default;
double LOOK_79 = 0;
V rgbP_80 = default;
V rgbOf_81 = default;
V hsl_82 = default;
V hex_83 = default;
V lineOf_84 = default;
V shadeOf_85 = default;
V mixHex_86 = default;
V lightSrc_87 = default;
V FACE_88 = default;
V applyLook_89 = default;
V faceLines_90 = default;
V sqSvgPt_91 = default;
V outlineEls_92 = default;
V SVGNS_93 = default;
V outline_94 = default;
V outlineTick_95 = default;
V setLight_96 = default;
V litTick_97 = default;
V mount_98 = default;
V FIDGETS_99 = default;
V FIDK_100 = default;
V PRESS_101 = default;
V REL_102 = default;
if (_self1.IsNullish) _self1 = GlobalV;
fabricFx_9 = Fn((V _self103, int _argc104, V _a106, V _a107, V _a108, V _a109, V[] _rest105) => {
MC[] _mc123 = _mc;
IC[] _ic122 = _ic;
if (_self103.IsNullish) _self103 = GlobalV;
if (SEq(FAB_8, V.Null)) {
FAB_8 = ((V)(""));
try {
double S_110 = 0;
V cv_111 = default;
V x_112 = default;
V im_113 = default;
double sd_114 = 0;
V rnd_115 = default;
V oct_116 = default;
V o1_117 = default;
V o2_118 = default;
double B_119 = 0;
V cb_120 = default;
V xb_121 = default;
S_110 = 128D;
cv_111 = InvokeC(GV("document", ref _ic122[0]), "createElement", ref _mc123[0], ((V)("canvas")));
SetC(cv_111, "width", SetC(cv_111, "height", ((V)(S_110)), ref _ic122[1]), ref _ic122[2]);
x_112 = InvokeC(cv_111, "getContext", ref _mc123[1], ((V)("2d")));
im_113 = InvokeC(x_112, "createImageData", ref _mc123[2], ((V)(S_110)), ((V)(S_110)));
sd_114 = 7D;
rnd_115 = Fn((V _arrowThis130, int _argc124, V _a126, V _a127, V _a128, V _a129, V[] _rest125) => {
return ((V)(((sd_114 = ((sd_114 * 16807D) % 2147483647D)) / 2147483647D)));
}, 0, "", true);
oct_116 = Fn((V _arrowThis138, int _argc131, V n_137, V _a134, V _a135, V _a136, V[] _rest132) => {
MC[] _mc144 = _mc;
V g_139 = default;
double c_140 = 0;
V sm_141 = default;
g_139 = Arr();
{
double i_142 = 0;
i_142 = 0D;
while (true) {
if (!((i_142 < (ToNum(n_137) * ToNum(n_137))))) break;
PushC(g_139, ref _mc144[3], Call(rnd_115, V.Undef));
i_142++;
}
}
c_140 = (S_110 / ToNum(n_137));
sm_141 = Fn((V _arrowThis152, int _argc145, V t_151, V _a148, V _a149, V _a150, V[] _rest146) => {
return ((V)(((ToNum(t_151) * ToNum(t_151)) * (3D - (2D * ToNum(t_151))))));
}, 1, "", true);
return Fn((V _arrowThis161, int _argc153, V px_159, V py_160, V _a157, V _a158, V[] _rest154) => {
double gx_162 = 0;
double gy_163 = 0;
double x0_164 = 0;
double y0_165 = 0;
double fx_166 = 0;
double fy_167 = 0;
V a_168 = default;
V t_169 = default;
V b_170 = default;
gx_162 = (ToNum(px_159) / c_140);
gy_163 = (ToNum(py_160) / c_140);
x0_164 = System.Math.Floor(gx_162);
y0_165 = System.Math.Floor(gy_163);
fx_166 = H171((gx_162 - x0_164));
fy_167 = H171((gy_163 - y0_165));
a_168 = Fn((V _arrowThis180, int _argc172, V i_178, V j_179, V _a176, V _a177, V[] _rest173) => {
return GetIdx(g_139, (((ToNum(Add(((V)((ToNum(j_179) % ToNum(n_137)))), n_137)) % ToNum(n_137)) * ToNum(n_137)) + (ToNum(Add(((V)((ToNum(i_178) % ToNum(n_137)))), n_137)) % ToNum(n_137))));
}, 2, "", true);
t_169 = Add(Call(a_168, V.Undef, ((V)(x0_164)), ((V)(y0_165))), ((V)(((ToNum(Call(a_168, V.Undef, ((V)((x0_164 + 1D))), ((V)(y0_165)))) - ToNum(Call(a_168, V.Undef, ((V)(x0_164)), ((V)(y0_165))))) * fx_166))));
b_170 = Add(Call(a_168, V.Undef, ((V)(x0_164)), ((V)((y0_165 + 1D)))), ((V)(((ToNum(Call(a_168, V.Undef, ((V)((x0_164 + 1D))), ((V)((y0_165 + 1D))))) - ToNum(Call(a_168, V.Undef, ((V)(x0_164)), ((V)((y0_165 + 1D)))))) * fx_166))));
return Add(t_169, ((V)(((ToNum(b_170) - ToNum(t_169)) * fy_167))));
return default;
}, 2, "", true);
return default;
}, 1, "", true);
o1_117 = Call(oct_116, V.Undef, ((V)(32D)));
o2_118 = Call(oct_116, V.Undef, ((V)(64D)));
{
double y_181 = 0;
y_181 = 0D;
while (true) {
if (!((y_181 < S_110))) break;
{
double X_183 = 0;
X_183 = 0D;
while (true) {
if (!((X_183 < S_110))) break;
double v_185 = 0;
double k_186 = 0;
v_185 = (ToNum(Add(Call(o1_117, V.Undef, ((V)(X_183)), ((V)(y_181))), Call(o2_118, V.Undef, ((V)(X_183)), ((V)(y_181))))) / 2D);
k_186 = (((y_181 * S_110) + X_183) * 4D);
SetIdx(GetC(im_113, "data", ref _ic122[3]), (k_186 + 3D), ((V)(Round(((0.2 * 255D) * v_185)))));
X_183++;
}
}
y_181++;
}
}
InvokeC(x_112, "putImageData", ref _mc123[4], im_113, ((V)(0D)), ((V)(0D)));
B_119 = 1024D;
cb_120 = InvokeC(GV("document", ref _ic122[4]), "createElement", ref _mc123[5], ((V)("canvas")));
SetC(cb_120, "width", SetC(cb_120, "height", ((V)(B_119)), ref _ic122[5]), ref _ic122[6]);
xb_121 = InvokeC(cb_120, "getContext", ref _mc123[6], ((V)("2d")));
SetC(xb_121, "fillStyle", InvokeC(xb_121, "createPattern", ref _mc123[7], cv_111, ((V)("repeat"))), ref _ic122[7]);
InvokeC(xb_121, "fillRect", ref _mc123[8], ((V)(0D)), ((V)(0D)), ((V)(B_119)), ((V)(B_119)));
FAB_8 = InvokeC(cb_120, "toDataURL", ref _mc123[9], ((V)("image/png")));
} catch (System.Exception _ex187) {
V e_188 = default;
e_188 = Caught(_ex187);
FAB_8 = ((V)(""));
}
}
return ((V)((Truthy(FAB_8) ? JsStrBuf.Begin().S("<feImage href=\"").V(FAB_8).S("\" x=\"-30\" y=\"-30\" width=\"160\" height=\"160\" preserveAspectRatio=\"none\"/>").End() : "<feFlood flood-opacity=\"0\"/>")));
return default;
}, 0, "fabricFx", false);
parsePath_21 = Fn((V _self189, int _argc190, V d_196, V _a193, V _a194, V _a195, V[] _rest191) => {
MC[] _mc206 = _mc;
V tk_197 = default;
double i_198 = 0;
V cmd_199 = default;
V x_200 = default;
V y_201 = default;
V sx_202 = default;
V sy_203 = default;
V @out_204 = default;
V n_205 = default;
if (_self189.IsNullish) _self189 = GlobalV;
tk_197 = (InvokeC(d_196, "match", ref _mc206[10], NewRegExp(RX0, "[a-zA-Z]|-?\\d*\\.?\\d+(?:e-?\\d+)?", "g")) is var _t207 && Truthy(_t207) ? _t207 : Arr());
i_198 = 0D;
cmd_199 = ((V)(""));
x_200 = ((V)(0D));
y_201 = ((V)(0D));
sx_202 = ((V)(0D));
sy_203 = ((V)(0D));
@out_204 = Arr();
n_205 = Fn((V _arrowThis214, int _argc208, V _a210, V _a211, V _a212, V _a213, V[] _rest209) => {
return ((V)(ToNum(GetIdx(tk_197, i_198++))));
}, 0, "", true);
while (Lt(((V)(i_198)), GetLen(tk_197))) {
V C_215 = default;
V rel_216 = default;
V ox_217 = default;
V oy_218 = default;
if (Truthy(InvokeC(NewRegExp(RX1, "[a-zA-Z]", ""), "test", ref _mc206[11], GetIdx(tk_197, i_198)))) {
cmd_199 = GetIdx(tk_197, i_198++);
}
C_215 = InvokeC(cmd_199, "toUpperCase", ref _mc206[12]);
rel_216 = (!SEq(cmd_199, C_215) ? V.True : V.False);
ox_217 = (Truthy(rel_216) ? x_200 : ((V)(0D)));
oy_218 = (Truthy(rel_216) ? y_201 : ((V)(0D)));
if (SEqS(C_215, "Z")) {
PushC(@out_204, ref _mc206[13], Lit(ref _sh[0], _ln[0], ((V)("Z"))));
x_200 = sx_202;
y_201 = sy_203;
continue;
}
if ((SEqS(C_215, "M") || SEqS(C_215, "L"))) {
V p_219 = default;
p_219 = Arr(Add(ox_217, Call(n_205, V.Undef)), Add(oy_218, Call(n_205, V.Undef)));
PushC(@out_204, ref _mc206[14], Lit(ref _sh[1], _ln[1], C_215, Arr(p_219)));
{ V _t220 = p_219;
{ V _t221 = ListOf(_t220);
{ V _t222 = GetIdx(_t221, 0D);
x_200 = _t222; }
{ V _t223 = GetIdx(_t221, 1D);
y_201 = _t223; }
} }
if (SEqS(C_215, "M")) {
sx_202 = x_200;
sy_203 = y_201;
cmd_199 = ((V)((Truthy(rel_216) ? "l" : "L")));
}
} else {
if (SEqS(C_215, "Q")) {
V a_224 = default;
V b_225 = default;
a_224 = Arr(Add(ox_217, Call(n_205, V.Undef)), Add(oy_218, Call(n_205, V.Undef)));
b_225 = Arr(Add(ox_217, Call(n_205, V.Undef)), Add(oy_218, Call(n_205, V.Undef)));
PushC(@out_204, ref _mc206[15], Lit(ref _sh[2], _ln[2], ((V)("Q")), Arr(a_224, b_225)));
{ V _t226 = b_225;
{ V _t227 = ListOf(_t226);
{ V _t228 = GetIdx(_t227, 0D);
x_200 = _t228; }
{ V _t229 = GetIdx(_t227, 1D);
y_201 = _t229; }
} }
} else {
if (SEqS(C_215, "C")) {
V a_230 = default;
V b_231 = default;
V c_232 = default;
a_230 = Arr(Add(ox_217, Call(n_205, V.Undef)), Add(oy_218, Call(n_205, V.Undef)));
b_231 = Arr(Add(ox_217, Call(n_205, V.Undef)), Add(oy_218, Call(n_205, V.Undef)));
c_232 = Arr(Add(ox_217, Call(n_205, V.Undef)), Add(oy_218, Call(n_205, V.Undef)));
PushC(@out_204, ref _mc206[16], Lit(ref _sh[3], _ln[3], ((V)("C")), Arr(a_230, b_231, c_232)));
{ V _t233 = c_232;
{ V _t234 = ListOf(_t233);
{ V _t235 = GetIdx(_t234, 0D);
x_200 = _t235; }
{ V _t236 = GetIdx(_t234, 1D);
y_201 = _t236; }
} }
} else {
i_198++;
}
}
}
}
return @out_204;
return default;
}, 1, "parsePath", false);
poseAt_46 = Fn((V _self237, int _argc238, V name_244, V t_245, V key_246, V _a243, V[] _rest239) => {
MC[] _mc253 = _mc;
IC[] _ic251 = _ic;
V st_247 = default;
V P_248 = default;
V id_249 = default;
double tl_250 = 0;
if (_self237.IsNullish) _self237 = GlobalV;
if (Truthy((key_246 is var _t252 && !Truthy(_t252) ? _t252 : GetC(GV("window", ref _ic251[8]), "SquishLazy", ref _ic251[9])))) {
InvokeC(GetC(GV("window", ref _ic251[10]), "SquishLazy", ref _ic251[11]), "need", ref _mc253[17], key_246);
}
st_247 = ((key_246 is var _t254 && !Truthy(_t254) ? _t254 : GetK(STATES_41, ((V)(JsStrBuf.Begin().V(name_244).S("@").V(key_246).End())))) is var _t255 && Truthy(_t255) ? _t255 : GetK(STATES_41, name_244));
P_248 = Object_assign(NewObj(0).V, REST_38);
id_249 = GetC(STATES_41, "idle", ref _ic251[12]);
if (!SEqS(name_244, "idle")) {
double ti_256 = 0;
ti_256 = (ToNum(t_245) % ToNum(GetC(id_249, "loop", ref _ic251[13])));
{
foreach (V _k257 in ForInKeys(GetC(id_249, "k", ref _ic251[14]))) {
V k_258 = default;
k_258 = _k257;
SetK(P_248, k_258, Call(kv_19, V.Undef, GetK(GetC(id_249, "k", ref _ic251[15]), k_258), ((V)(ti_256))));
}
}
}
tl_250 = (Truthy(GetC(st_247, "loop", ref _ic251[18])) ? (ToNum(t_245) % ToNum(GetC(st_247, "loop", ref _ic251[16]))) : Min(ToNum(t_245), ToNum((GetC(st_247, "dur", ref _ic251[17]) is var _t259 && Truthy(_t259) ? _t259 : t_245))));
{
foreach (V _k260 in ForInKeys(GetC(st_247, "k", ref _ic251[19]))) {
V k_261 = default;
k_261 = _k260;
SetK(P_248, k_261, Call(kv_19, V.Undef, GetK(GetC(st_247, "k", ref _ic251[20]), k_261), ((V)(tl_250))));
}
}
if (Truthy(GetC(st_247, "breathe", ref _ic251[21]))) {
V bk_262 = default;
bk_262 = GetC(st_247, "breathe", ref _ic251[22]);
OpSetC(P_248, "sq", 0, ((V)(((FdLibm.Sin((ToNum(t_245) / 640D)) * 0.013) * ToNum(bk_262)))), ref _ic251[23]);
OpSetC(P_248, "lean", 0, ((V)(((FdLibm.Sin((ToNum(t_245) / 1350D)) * 0.4) * ToNum(bk_262)))), ref _ic251[24]);
OpSetC(P_248, "htilt", 0, ((V)(((FdLibm.Sin(((ToNum(t_245) / 1900D) + 1D)) * 0.8) * ToNum(bk_262)))), ref _ic251[25]);
}
return P_248;
return default;
}, 3, "poseAt", false);
setState_48 = Fn((V _self263, int _argc264, V I_270, V name_271, V now_272, V keepQ_273, V[] _rest265) => {
MC[] _mc276 = _mc;
IC[] _ic275 = _ic;
V st_274 = default;
if (_self263.IsNullish) _self263 = GlobalV;
if (!(Truthy(GetK(STATES_41, name_271)))) {
name_271 = ((V)("idle"));
}
if (Truthy(GetC(GV("window", ref _ic275[26]), "SquishConfig", ref _ic275[27]))) {
name_271 = InvokeC(GetC(GV("window", ref _ic275[29]), "SquishConfig", ref _ic275[30]), "gateState", ref _mc276[18], GetC(I_270, "ak", ref _ic275[28]), name_271, STATES_41);
}
if (!(Truthy(keepQ_273))) {
SetC(I_270, "queue", Arr(), ref _ic275[31]);
}
if (Truthy(GetC(GetK(STATES_41, name_271), "seq", ref _ic275[32]))) {
SetC(I_270, "queue", InvokeC(GetC(GetK(STATES_41, name_271), "seq", ref _ic275[33]), "slice", ref _mc276[19], ((V)(1D))), ref _ic275[34]);
name_271 = GetI(GetC(GetK(STATES_41, name_271), "seq", ref _ic275[35]), 0);
if (!(Truthy(GetK(STATES_41, name_271)))) {
name_271 = ((V)("idle"));
}
if (Truthy(GetC(GV("window", ref _ic275[36]), "SquishConfig", ref _ic275[37]))) {
name_271 = InvokeC(GetC(GV("window", ref _ic275[39]), "SquishConfig", ref _ic275[40]), "gateState", ref _mc276[20], GetC(I_270, "ak", ref _ic275[38]), name_271, STATES_41);
}
}
SetC(I_270, "prev", (Truthy(GetC(I_270, "prev", ref _ic275[46])) ? Lit(ref _sh[4], _ln[4], GetC(I_270, "lastP", ref _ic275[41])) : Lit(ref _sh[5], _ln[5], GetC(GetC(I_270, "cur", ref _ic275[42]), "name", ref _ic275[43]), GetC(GetC(I_270, "cur", ref _ic275[44]), "t0", ref _ic275[45]))), ref _ic275[47]);
SetC(I_270, "cur", Lit(ref _sh[6], _ln[6], name_271, now_272), ref _ic275[48]);
SetC(I_270, "bt0", now_272, ref _ic275[49]);
SetC(I_270, "bd", (GetC(GetK(STATES_41, name_271), "blend", ref _ic275[50]) is var _t277 && Truthy(_t277) ? _t277 : ((V)(280D))), ref _ic275[51]);
SetC(I_270, "evC", ((V)((-1D))), ref _ic275[52]);
SetC(I_270, "evF", NewObj(0).V, ref _ic275[53]);
SetC(I_270, "ctr", NewObj(0).V, ref _ic275[54]);
SetC(I_270, "ctT", NewObj(0).V, ref _ic275[55]);
SetC(I_270, "emL", NewObj(0).V, ref _ic275[56]);
st_274 = GetK(STATES_41, name_271);
if (Truthy(GetC(st_274, "tap", ref _ic275[57]))) {
V tp_278 = default;
tp_278 = (Truthy(GetC(I_270, "fromM", ref _ic275[61])) ? InvokeC(I_270, "fromM", ref _mc276[21], GetI(GetC(st_274, "tap", ref _ic275[58]), 0), GetI(GetC(st_274, "tap", ref _ic275[59]), 1)) : GetC(st_274, "tap", ref _ic275[60]));
PushC(GetC(I_270, "shots", ref _ic275[62]), ref _mc276[22], Lit(ref _sh[7], _ln[7], DENT_47, now_272, GetI(tp_278, 0), GetI(tp_278, 1)));
}
if (Truthy(GetC(I_270, "onState", ref _ic275[63]))) {
InvokeC(I_270, "onState", ref _mc276[23], name_271);
}
return default;
}, 4, "setState", false);
fire_49 = Fn((V _self279, int _argc280, V I_286, V e_287, V now_288, V _a285, V[] _rest281) => {
IC[] _ic291 = _ic;
V n_289 = default;
V st_290 = default;
if (_self279.IsNullish) _self279 = GlobalV;
n_289 = GetI(e_287, 1);
SetK(GetC(I_286, "ctr", ref _ic291[65]), n_289, Add((GetK(GetC(I_286, "ctr", ref _ic291[64]), n_289) is var _t292 && Truthy(_t292) ? _t292 : ((V)(0D))), ((V)(1D))));
SetK(GetC(I_286, "ctT", ref _ic291[66]), n_289, now_288);
if ((SEqS(n_289, "blink") || SEqS(n_289, "blink2"))) {
SetC(I_286, "blinkT", now_288, ref _ic291[67]);
SetC(I_286, "dbl", (SEqS(n_289, "blink2") ? V.True : V.False), ref _ic291[68]);
SetC(I_286, "blinkAt", Add(now_288, ((V)(2600D))), ref _ic291[69]);
} else {
if (SEqS(n_289, "poke")) {
Call(poke_50, V.Undef, I_286, GetI(e_287, 2), GetI(e_287, 3), now_288);
} else {
if (SEqS(n_289, "emit")) {
Call(emit_54, V.Undef, I_286, GetI(e_287, 2), GetI(e_287, 3), GetI(e_287, 4));
}
}
}
st_290 = GetK(STATES_41, GetC(GetC(I_286, "cur", ref _ic291[70]), "name", ref _ic291[71]));
if (Truthy((GetC(st_290, "on", ref _ic291[72]) is var _t293 && !Truthy(_t293) ? _t293 : GetK(GetC(st_290, "on", ref _ic291[73]), n_289)))) {
InvokeK(GetC(st_290, "on", ref _ic291[74]), n_289, I_286, e_287, now_288);
}
return default;
}, 3, "fire", false);
poke_50 = Fn((V _self294, int _argc295, V I_301, V x_302, V y_303, V now_304, V[] _rest296) => {
MC[] _mc306 = _mc;
IC[] _ic305 = _ic;
if (_self294.IsNullish) _self294 = GlobalV;
PushC(GetC(I_301, "shots", ref _ic305[75]), ref _mc306[24], Lit(ref _sh[8], _ln[8], Call(POKE_43, V.Undef, ((V)((LtN(x_302, 50D) ? 1D : (-1D))))), now_304, x_302, y_303));
return default;
}, 4, "poke", false);
region_51 = Fn((V _self307, int _argc308, V I_314, V x_315, V y_316, V _a313, V[] _rest309) => {
MC[] _mc324 = _mc;
IC[] _ic321 = _ic;
V P_317 = default;
double dx_318 = 0;
double dh_319 = 0;
V L_320 = default;
if (_self307.IsNullish) _self307 = GlobalV;
P_317 = (GetC(I_314, "lastP", ref _ic321[76]) is var _t322 && Truthy(_t322) ? _t322 : REST_38);
x_315 = ((V)((ToNum(x_315) - ToNum(GetC(P_317, "x", ref _ic321[77])))));
y_316 = Add(y_316, GetC(P_317, "lift", ref _ic321[78]));
if (Truthy(GetC(I_314, "toM", ref _ic321[79]))) {
{ V _t323 = InvokeC(I_314, "toM", ref _mc324[25], x_315, y_316);
{ V _t325 = ListOf(_t323);
{ V _t326 = GetIdx(_t325, 0D);
x_315 = _t326; }
{ V _t327 = GetIdx(_t325, 1D);
y_316 = _t327; }
} }
}
dx_318 = (ToNum(x_315) - 50D);
dh_319 = Hypot(dx_318, (ToNum(y_316) - 46D));
L_320 = ((dx_318 < 0D) ? V.True : V.False);
if (((GtN(x_315, 74D) && GtN(y_316, 56D)) && LtN(y_316, 92D))) {
return ((V)("tail"));
}
if (GtN(y_316, 87D)) {
return ((V)((Truthy(L_320) ? "footL" : "footR")));
}
if ((LtN(y_316, 30D) && (System.Math.Abs(dx_318) > 9D))) {
return ((V)((Truthy(L_320) ? "earL" : "earR")));
}
if ((GeN(y_316, 70D) && (System.Math.Abs(dx_318) < 13D))) {
return ((V)("belly"));
}
if ((GeN(y_316, 64D) && (System.Math.Abs(dx_318) >= 13D))) {
return ((V)((Truthy(L_320) ? "sideL" : "sideR")));
}
if ((dh_319 < 31D)) {
if (LtN(y_316, 38D)) {
return ((V)("head"));
}
if ((((System.Math.Abs(dx_318) < 6D) && GeN(y_316, 50D)) && LtN(y_316, 62D))) {
return ((V)("nose"));
}
if (((GeN(y_316, 40D) && LtN(y_316, 52D)) && (System.Math.Abs((System.Math.Abs(dx_318) - 12D)) < 6D))) {
return ((V)((Truthy(L_320) ? "eyeL" : "eyeR")));
}
if (LtN(y_316, 50D)) {
return ((V)("head"));
}
return ((V)((Truthy(L_320) ? "cheekL" : "cheekR")));
}
return ((V)((Truthy(L_320) ? "sideL" : "sideR")));
return default;
}, 3, "region", false);
where_53 = FnTup((V _self328, int _argc329, V I_335, V w_336, V _a333, V _a334, V[] _rest330) => {
MC[] _mc342 = _mc;
IC[] _ic339 = _ic;
V p_337 = default;
double sd_338 = 0;
if (_self328.IsNullish) _self328 = GlobalV;
if (w_336.IsArr) {
return new Tup(GetI(w_336, 0), GetI(w_336, 1), ((V)((LtN(GetI(w_336, 0), 50D) ? (-1D) : 1D))));
}
p_337 = ((GetC(I_335, "W", ref _ic339[80]) is var _t340 && !Truthy(_t340) ? _t340 : GetK(GetC(I_335, "W", ref _ic339[81]), w_336)) is var _t341 && Truthy(_t341) ? _t341 : Arr(((V)(50D)), ((V)(50D))));
sd_338 = (Truthy(InvokeC(NewRegExp(RX3, "L$", ""), "test", ref _mc342[27], w_336)) ? (-1D) : (Truthy((InvokeC(NewRegExp(RX2, "R$", ""), "test", ref _mc342[26], w_336) is var _t343 && Truthy(_t343) ? _t343 : (SEqS(w_336, "tail") ? V.True : V.False))) ? 1D : 0D));
return new Tup(GetI(p_337, 0), GetI(p_337, 1), ((V)(sd_338)));
return default;
}, 2, "where", false);
emit_54 = Fn((V _self344, int _argc345, V I_351, V name_352, V w_353, V n_354, V[] _rest346) => {
MC[] _mc367 = _mc;
IC[] _ic360 = _ic;
V q_355 = default;
V x_356 = default;
V y_357 = default;
V sd_358 = default;
if (_self344.IsNullish) _self344 = GlobalV;
q_355 = GetK(PRE_52, name_352);
if (!(Truthy(q_355))) {
return default;
}
{ Tup _t359 = CallT(where_53, V.Undef, I_351, w_353).Listed();
x_356 = _t359.Get(0);
y_357 = _t359.Get(1);
sd_358 = _t359.Get(2);
}
n_354 = (n_354 is var _t361 && Truthy(_t361) ? _t361 : GetC(q_355, "n", ref _ic360[82]));
{
double i_362 = 0;
i_362 = 0D;
while (true) {
if (!((Lt(((V)(i_362)), n_354) && LtN(GetLen(GetC(I_351, "parts", ref _ic360[83])), 140D)))) break;
double a_364 = 0;
double m_365 = 0;
V side_366 = default;
a_364 = (ToNum(InvokeC(GV("Math", ref _ic360[84]), "random", ref _mc367[28])) * TAU_12);
m_365 = (ToNum(InvokeC(GV("Math", ref _ic360[85]), "random", ref _mc367[29])) * ToNum(GetC(q_355, "sp", ref _ic360[86])));
side_366 = (Truthy(GetC(q_355, "out", ref _ic360[88])) ? (sd_358 is var _t368 && Truthy(_t368) ? _t368 : ((V)((LtN(InvokeC(GV("Math", ref _ic360[87]), "random", ref _mc367[30]), 0.5) ? (-1D) : 1D)))) : ((V)(1D)));
PushC(GetC(I_351, "parts", ref _ic360[105]), ref _mc367[35], Lit(ref _sh[9], _ln[9], Add(x_356, ((V)((FdLibm.Cos(a_364) * 0.6)))), Add(y_357, ((V)((FdLibm.Sin(a_364) * 0.6)))), ((V)(((ToNum((GetC(q_355, "vx", ref _ic360[89]) is var _t369 && Truthy(_t369) ? _t369 : ((V)(0D)))) * ToNum(side_366)) + (FdLibm.Cos(a_364) * m_365)))), Add((GetC(q_355, "vy", ref _ic360[90]) is var _t370 && Truthy(_t370) ? _t370 : ((V)(0D))), ((V)(((FdLibm.Sin(a_364) * m_365) * 0.7)))), GetC(q_355, "g", ref _ic360[91]), ((V)((ToNum(GetC(q_355, "life", ref _ic360[92])) * (0.8 + (ToNum(InvokeC(GV("Math", ref _ic360[93]), "random", ref _mc367[31])) * 0.4))))), ((V)(0D)), Add(GetI(GetC(q_355, "r", ref _ic360[94]), 0), ((V)((ToNum(InvokeC(GV("Math", ref _ic360[95]), "random", ref _mc367[32])) * (ToNum(GetI(GetC(q_355, "r", ref _ic360[96]), 1)) - ToNum(GetI(GetC(q_355, "r", ref _ic360[97]), 0))))))), (Truthy(GetC(q_355, "col", ref _ic360[101])) ? GetIdx(GetC(q_355, "col", ref _ic360[98]), System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic360[99]), "random", ref _mc367[33])) * ToNum(GetLen(GetC(q_355, "col", ref _ic360[100])))))) : ((V)("#fff"))), GetC(q_355, "kind", ref _ic360[102]), ((V)((ToNum(InvokeC(GV("Math", ref _ic360[103]), "random", ref _mc367[34])) * TAU_12))), (Truthy(GetC(q_355, "hop", ref _ic360[104])) ? y_357 : V.Null)));
i_362++;
}
}
return default;
}, 4, "emit", false);
drawParts_55 = Fn((V _self371, int _argc372, V I_378, V dt_379, V _a376, V _a377, V[] _rest373) => {
MC[] _mc413 = _mc;
IC[] _ic412 = _ic;
JsStrBuf h_380 = null;
if (_self371.IsNullish) _self371 = GlobalV;
h_380 = new JsStrBuf("");
SetC(I_378, "parts", InvokeC(GetC(I_378, "parts", ref _ic412[201]), "filter", ref _mc413[37], Fn((V _arrowThis388, int _argc381, V p_387, V _a384, V _a385, V _a386, V[] _rest382) => {
MC[] _mc393 = _mc;
IC[] _ic392 = _ic;
double u_389 = 0;
double op_390 = 0;
V tr_391 = default;
OpSetC(p_387, "age", 0, ((V)((ToNum(dt_379) * 1000D))), ref _ic392[106]);
if (Gt(GetC(p_387, "age", ref _ic392[107]), GetC(p_387, "life", ref _ic392[108]))) {
return (false ? V.True : V.False);
}
OpSetC(p_387, "vy", 0, ((V)((ToNum(GetC(p_387, "g", ref _ic392[109])) * ToNum(dt_379)))), ref _ic392[110]);
OpSetC(p_387, "x", 0, ((V)((ToNum(GetC(p_387, "vx", ref _ic392[111])) * ToNum(dt_379)))), ref _ic392[112]);
OpSetC(p_387, "y", 0, ((V)((ToNum(GetC(p_387, "vy", ref _ic392[113])) * ToNum(dt_379)))), ref _ic392[114]);
if (((!GetC(p_387, "gy", ref _ic392[115]).IsNullish && Gt(GetC(p_387, "y", ref _ic392[116]), GetC(p_387, "gy", ref _ic392[117]))) && GtN(GetC(p_387, "vy", ref _ic392[118]), 0D))) {
SetC(p_387, "y", GetC(p_387, "gy", ref _ic392[119]), ref _ic392[120]);
SetC(p_387, "vy", ((V)(((-24D) * (0.85 + (ToNum(InvokeC(GV("Math", ref _ic392[121]), "random", ref _mc393[36])) * 0.3))))), ref _ic392[122]);
SetC(p_387, "land", GetC(p_387, "age", ref _ic392[123]), ref _ic392[124]);
}
u_389 = (ToNum(GetC(p_387, "age", ref _ic392[125])) / ToNum(GetC(p_387, "life", ref _ic392[126])));
op_390 = H400((Min(1D, (u_389 * 8D)) * (1D - H394(((u_389 - 0.7) / 0.3)))));
tr_391 = ((V)(JsStrBuf.Begin().S("translate(").N(H400(ToNum(GetC(p_387, "x", ref _ic392[127])))).S(" ").N(H400(ToNum(GetC(p_387, "y", ref _ic392[128])))).S(")").End()));
if (SEqS(GetC(p_387, "kind", ref _ic392[129]), "dot")) {
h_380.S("<circle cx=\"").N(H400(ToNum(GetC(p_387, "x", ref _ic392[130])))).S("\" cy=\"").N(H400(ToNum(GetC(p_387, "y", ref _ic392[131])))).S("\" r=\"").N(H400(ToNum(GetC(p_387, "r", ref _ic392[132])))).S("\" fill=\"").V(GetC(p_387, "col", ref _ic392[133])).S("\" opacity=\"").N(op_390).S("\"/>");
} else {
if (SEqS(GetC(p_387, "kind", ref _ic392[134]), "drop")) {
h_380.S("<path transform=\"").V(tr_391).S(" rotate(").N(H400((FdLibm.Atan2((-ToNum(GetC(p_387, "vx", ref _ic392[135]))), ToNum(GetC(p_387, "vy", ref _ic392[136]))) / D2R_11))).S(") scale(").N(H400(ToNum(GetC(p_387, "r", ref _ic392[137])))).S(")\" d=\"M0 -2 Q1.4 0.4 0 1.3 Q-1.4 0.4 0 -2Z\" fill=\"").V(GetC(p_387, "col", ref _ic392[138])).S("\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"").N(op_390).S("\"/>");
} else {
if (SEqS(GetC(p_387, "kind", ref _ic392[139]), "bubble")) {
double pop_402 = 0;
double rr_403 = 0;
pop_402 = H394(((u_389 - 0.88) / 0.12));
rr_403 = (ToNum(GetC(p_387, "r", ref _ic392[140])) * (1D + (pop_402 * 0.4)));
h_380.S("<g opacity=\"").N(H400((op_390 * (1D - pop_402)))).S("\"><circle cx=\"").N(H400(ToNum(Add(GetC(p_387, "x", ref _ic392[141]), ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_387, "age", ref _ic392[142])) / 300D))), GetC(p_387, "ph", ref _ic392[143])))) * 1.2))))))).S("\" cy=\"").N(H400(ToNum(GetC(p_387, "y", ref _ic392[144])))).S("\" r=\"").N(H400(rr_403)).S("\" fill=\"rgba(215,240,255,0.35)\" stroke=\"#ffffff\" stroke-width=\"0.45\"/><circle cx=\"").N(H400((ToNum(GetC(p_387, "x", ref _ic392[145])) - (rr_403 * 0.35)))).S("\" cy=\"").N(H400((ToNum(GetC(p_387, "y", ref _ic392[146])) - (rr_403 * 0.35)))).S("\" r=\"").N(H400((rr_403 * 0.22))).S("\" fill=\"#ffffff\"/></g>");
} else {
if (SEqS(GetC(p_387, "kind", ref _ic392[147]), "star")) {
h_380.S("<path d=\"").V(Call(star4_36, V.Undef, GetC(p_387, "x", ref _ic392[148]), GetC(p_387, "y", ref _ic392[149]), ((V)((ToNum(GetC(p_387, "r", ref _ic392[150])) * (0.6 + (0.6 * FdLibm.Sin((System.Math.PI * u_389))))))))).S("\" fill=\"").V(GetC(p_387, "col", ref _ic392[151])).S("\" opacity=\"").N(op_390).S("\"/>");
} else {
if (SEqS(GetC(p_387, "kind", ref _ic392[152]), "heart")) {
h_380.S("<path transform=\"").V(tr_391).S(" scale(").N(H400((ToNum(GetC(p_387, "r", ref _ic392[153])) * (0.8 + (u_389 * 0.5))))).S(")\" d=\"M0 2.6 C-4.6 -0.6 -3.4 -5.6 0 -3 C3.4 -5.6 4.6 -0.6 0 2.6Z\" fill=\"#ff5c9e\" stroke=\"#ffffff\" stroke-width=\"0.5\" opacity=\"").N(op_390).S("\"/>");
} else {
if (SEqS(GetC(p_387, "kind", ref _ic392[154]), "wave")) {
double w_404 = 0;
w_404 = (FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_387, "age", ref _ic392[155])) / 260D))), GetC(p_387, "ph", ref _ic392[156])))) * 1.2);
h_380.S("<path transform=\"").V(tr_391).S(" scale(").N(H400(ToNum(GetC(p_387, "r", ref _ic392[157])))).S(")\" d=\"M0 0 q").N(H400(((-1.6) + w_404))).S(" -2 0 -4 q").N(H400((1.6 + w_404))).S(" -2 0 -4\" stroke=\"").V(GetC(p_387, "col", ref _ic392[158])).S("\" stroke-width=\"1.1\" fill=\"none\" stroke-linecap=\"round\" opacity=\"").N(H400((op_390 * 0.9))).S("\"/>");
} else {
if (SEqS(GetC(p_387, "kind", ref _ic392[159]), "wisp")) {
double s_405 = 0;
double dr_406 = 0;
s_405 = (ToNum(GetC(p_387, "r", ref _ic392[160])) * (0.8 + (u_389 * 0.6)));
dr_406 = (LtN(GetC(p_387, "vx", ref _ic392[161]), 0D) ? (-1D) : 1D);
h_380.S("<path transform=\"").V(tr_391).S(" scale(").N(H400((dr_406 * s_405))).S(" ").N(H400(s_405)).S(")\" d=\"M-5 0 Q-2 -1.6 1 0 T5 -0.6 Q7 -1.6 6 -3 Q4.6 -3.6 4.6 -2.2\" stroke=\"").V(GetC(p_387, "col", ref _ic392[162])).S("\" stroke-width=\"").N(H400((0.9 / s_405))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"").N(H400((op_390 * 0.9))).S("\"/>");
} else {
if (SEqS(GetC(p_387, "kind", ref _ic392[163]), "leaf")) {
double sw_407 = 0;
sw_407 = FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_387, "age", ref _ic392[164])) / 260D))), GetC(p_387, "ph", ref _ic392[165]))));
h_380.S("<path transform=\"translate(").N(H400(ToNum(Add(GetC(p_387, "x", ref _ic392[166]), ((V)((sw_407 * 2.2))))))).S(" ").N(H400(ToNum(GetC(p_387, "y", ref _ic392[167])))).S(") rotate(").N(H400(((ToNum(GetC(p_387, "ph", ref _ic392[168])) * 57D) + (sw_407 * 55D)))).S(") scale(").N(H400(ToNum(GetC(p_387, "r", ref _ic392[169])))).S(")\" d=\"M0 -2.6 Q1.8 -0.8 0.3 2.3 L0 2.9 L-0.3 2.3 Q-1.8 -0.8 0 -2.6Z\" fill=\"").V(GetC(p_387, "col", ref _ic392[170])).S("\" stroke=\"#ffffff\" stroke-width=\"0.25\" opacity=\"").N(op_390).S("\"/>");
} else {
if (SEqS(GetC(p_387, "kind", ref _ic392[171]), "duck")) {
double sq_408 = 0;
double wd_409 = 0;
double dr_410 = 0;
double s_411 = 0;
sq_408 = ((!GetC(p_387, "land", ref _ic392[174]).IsNullish && ((ToNum(GetC(p_387, "age", ref _ic392[175])) - ToNum(GetC(p_387, "land", ref _ic392[176]))) < 140D)) ? (1D - H394(((ToNum(GetC(p_387, "age", ref _ic392[172])) - ToNum(GetC(p_387, "land", ref _ic392[173]))) / 140D))) : 0D);
wd_409 = (FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_387, "age", ref _ic392[177])) / 110D))), GetC(p_387, "ph", ref _ic392[178])))) * 14D);
dr_410 = (LtN(GetC(p_387, "vx", ref _ic392[179]), 0D) ? (-1D) : 1D);
s_411 = (ToNum(GetC(p_387, "r", ref _ic392[180])) * 1.5);
h_380.S("<g transform=\"").V(tr_391).S(" scale(").N(H400(((dr_410 * s_411) * (1D + (sq_408 * 0.18))))).S(" ").N(H400((s_411 * (1D - (sq_408 * 0.22))))).S(") rotate(").N(H400(wd_409)).S(")\" opacity=\"").N(op_390).S("\"><ellipse cx=\"0.2\" cy=\"-2\" rx=\"3.5\" ry=\"2.3\" fill=\"#e9a512\"/><ellipse cx=\"-0.2\" cy=\"-2.4\" rx=\"3.1\" ry=\"1.9\" fill=\"#ffd43b\"/><path d=\"M-3 -2.6 L-4.5 -4.2 L-2.4 -3.5Z\" fill=\"#ffd43b\"/><path d=\"M-1.6 -2.6 Q0 -1.2 1.4 -2.6\" stroke=\"#e9a512\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"1.95\" cy=\"-4.85\" r=\"1.85\" fill=\"#e9a512\"/><circle cx=\"1.8\" cy=\"-5\" r=\"1.75\" fill=\"#ffd43b\"/><ellipse cx=\"3.7\" cy=\"-4.6\" rx=\"1.05\" ry=\"0.5\" fill=\"#ff8a2a\"/><circle cx=\"2.4\" cy=\"-5.4\" r=\"0.36\" fill=\"#2a1a30\"/><ellipse cx=\"1.1\" cy=\"-5.8\" rx=\"0.6\" ry=\"0.35\" fill=\"#fff8d0\"/><ellipse cx=\"-1.2\" cy=\"-3.3\" rx=\"1\" ry=\"0.4\" fill=\"#fff8d0\" opacity=\"0.8\"/></g>");
} else {
if (SEqS(GetC(p_387, "kind", ref _ic392[181]), "haze")) {
h_380.S("<circle cx=\"").N(H400(ToNum(GetC(p_387, "x", ref _ic392[182])))).S("\" cy=\"").N(H400(ToNum(GetC(p_387, "y", ref _ic392[183])))).S("\" r=\"").N(H400((ToNum(GetC(p_387, "r", ref _ic392[184])) * (0.8 + (u_389 * 1.1))))).S("\" fill=\"url(#phz").V(GetC(I_378, "u", ref _ic392[185])).S(")\" opacity=\"").N(op_390).S("\"/>");
} else {
if (SEqS(GetC(p_387, "kind", ref _ic392[186]), "puff")) {
h_380.S("<circle cx=\"").N(H400(ToNum(GetC(p_387, "x", ref _ic392[187])))).S("\" cy=\"").N(H400(ToNum(GetC(p_387, "y", ref _ic392[188])))).S("\" r=\"").N(H400((ToNum(GetC(p_387, "r", ref _ic392[189])) * (0.7 + (u_389 * 0.8))))).S("\" fill=\"").V(GetC(p_387, "col", ref _ic392[190])).S("\" opacity=\"").N(H400((op_390 * 0.85))).S("\"/>");
} else {
if (SEqS(GetC(p_387, "kind", ref _ic392[191]), "seed")) {
h_380.S("<ellipse cx=\"").N(H400(ToNum(GetC(p_387, "x", ref _ic392[192])))).S("\" cy=\"").N(H400(ToNum(GetC(p_387, "y", ref _ic392[193])))).S("\" rx=\"").N(H400((ToNum(GetC(p_387, "r", ref _ic392[194])) * 0.7))).S("\" ry=\"").N(H400(ToNum(GetC(p_387, "r", ref _ic392[195])))).S("\" fill=\"").V(GetC(p_387, "col", ref _ic392[196])).S("\" opacity=\"").N(op_390).S("\"/>");
} else {
if (SEqS(GetC(p_387, "kind", ref _ic392[197]), "note")) {
h_380.S("<g transform=\"").V(tr_391).S(" rotate(").N(H400((FdLibm.Sin((ToNum(GetC(p_387, "age", ref _ic392[198])) / 200D)) * 12D))).S(")\" opacity=\"").N(op_390).S("\"><ellipse cx=\"0\" cy=\"0\" rx=\"1.5\" ry=\"1.1\" fill=\"").V(GetC(p_387, "col", ref _ic392[199])).S("\" transform=\"rotate(-20)\"/><path d=\"M1.3 -0.3 L1.3 -5 Q3 -4.2 3.3 -2.6\" stroke=\"").V(GetC(p_387, "col", ref _ic392[200])).S("\" stroke-width=\"0.8\" fill=\"none\" stroke-linecap=\"round\"/></g>");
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
}, 1, "", true)), ref _ic412[202]);
return ((V)(h_380.Str));
return default;
}, 2, "drawParts", false);
wPrep_56 = Fn((V _self414, int _argc415, V I_421, V _a418, V _a419, V _a420, V[] _rest416) => {
MC[] _mc443 = _mc;
IC[] _ic431 = _ic;
V fx_422 = default;
V par_423 = default;
V NS_424 = default;
V mkE_425 = default;
V df_426 = default;
V cp_427 = default;
V rc_428 = default;
V b_429 = default;
V g_430 = default;
if (_self414.IsNullish) _self414 = GlobalV;
fx_422 = GetC(I_421, "fxG", ref _ic431[203]);
par_423 = (fx_422 is var _t432 && !Truthy(_t432) ? _t432 : GetC(fx_422, "parentNode", ref _ic431[204]));
if (!(Truthy(par_423))) {
return V.Null;
}
NS_424 = ((V)("http://www.w3.org/2000/svg"));
mkE_425 = Fn((V _arrowThis440, int _argc433, V n_439, V _a436, V _a437, V _a438, V[] _rest434) => {
MC[] _mc442 = _mc;
IC[] _ic441 = _ic;
return InvokeC(GV("document", ref _ic441[205]), "createElementNS", ref _mc442[38], NS_424, n_439);
}, 1, "", true);
df_426 = Call(mkE_425, V.Undef, ((V)("defs")));
cp_427 = Call(mkE_425, V.Undef, ((V)("clipPath")));
rc_428 = Call(mkE_425, V.Undef, ((V)("rect")));
InvokeC(cp_427, "setAttribute", ref _mc443[39], ((V)("id")), ((V)(JsStrBuf.Begin().S("wcl").V(GetC(I_421, "u", ref _ic431[206])).End())));
InvokeC(cp_427, "setAttribute", ref _mc443[40], ((V)("clipPathUnits")), ((V)("userSpaceOnUse")));
InvokeC(rc_428, "setAttribute", ref _mc443[41], ((V)("x")), ((V)((-300D))));
InvokeC(rc_428, "setAttribute", ref _mc443[42], ((V)("y")), ((V)((-400D))));
InvokeC(rc_428, "setAttribute", ref _mc443[43], ((V)("width")), ((V)(700D)));
InvokeC(rc_428, "setAttribute", ref _mc443[44], ((V)("height")), ((V)(500D)));
InvokeC(cp_427, "appendChild", ref _mc443[45], rc_428);
InvokeC(df_426, "appendChild", ref _mc443[46], cp_427);
InvokeC(par_423, "insertBefore", ref _mc443[47], df_426, GetC(par_423, "firstChild", ref _ic431[207]));
b_429 = Call(mkE_425, V.Undef, ((V)("g")));
g_430 = Call(mkE_425, V.Undef, ((V)("g")));
InvokeC(new ArrBuilder().Spread(GetC(par_423, "childNodes", ref _ic431[209])).V, "forEach", ref _mc443[49], Fn((V _arrowThis451, int _argc444, V n_450, V _a447, V _a448, V _a449, V[] _rest445) => {
MC[] _mc453 = _mc;
IC[] _ic452 = _ic;
if (((SEq(n_450, fx_422) || SEq(n_450, df_426)) || SEqS(GetC(n_450, "nodeName", ref _ic452[208]), "defs"))) {
return default;
}
InvokeC(g_430, "appendChild", ref _mc453[48], n_450);
return default;
}, 1, "", true));
InvokeC(par_423, "insertBefore", ref _mc443[50], g_430, fx_422);
InvokeC(par_423, "insertBefore", ref _mc443[51], b_429, g_430);
return Lit(ref _sh[10], _ln[10], g_430, b_429, rc_428, (false ? V.True : V.False), V.Null, V.Null, V.Null);
return default;
}, 1, "wPrep", false);
dustBath_59 = Fn((V _self454, int _argc455, V I_461, V P_462, V now_463, V _a460, V[] _rest456) => {
MC[] _mc500 = _mc;
IC[] _ic496 = _ic;
double s_464 = 0;
double hz_465 = 0;
V u_466 = default;
double cx_467 = 0;
double rx_468 = 0;
double ry_469 = 0;
double rim_470 = 0;
double wh_471 = 0;
double brx_472 = 0;
double bry_473 = 0;
double by_474 = 0;
double al_475 = 0;
double T_476 = 0;
V arc_477 = default;
V lvl_478 = default;
V blob_479 = default;
double sy_480 = 0;
double srx_481 = 0;
double sry_482 = 0;
JsStrBuf sp_483 = null;
JsStrBuf gr_484 = null;
JsStrBuf hzB_485 = null;
JsStrBuf hzF_486 = null;
JsStrBuf st_487 = null;
V hy_488 = default;
V ha_489 = default;
V hb_490 = default;
V hy2_491 = default;
V ha2_492 = default;
V hb2_493 = default;
JsStrBuf heap_494 = null;
double dk_495 = 0;
if (_self454.IsNullish) _self454 = GlobalV;
s_464 = H396(ToNum((GetC(P_462, "dbb", ref _ic496[210]) is var _t497 && Truthy(_t497) ? _t497 : ((V)(0D)))), 0D, 1.3);
hz_465 = (H396(ToNum((GetC(P_462, "dbh", ref _ic496[211]) is var _t498 && Truthy(_t498) ? _t498 : ((V)(0D)))), 0D, 1D) * H396(s_464, 0D, 1D));
if ((s_464 < 0.02)) {
if (Truthy((GetC(I_461, "dbG", ref _ic496[212]) is var _t499 && !Truthy(_t499) ? _t499 : GetC(I_461, "dbOn", ref _ic496[213])))) {
SetC(GetC(I_461, "dbG", ref _ic496[214]), "innerHTML", ((V)("")), ref _ic496[215]);
SetC(I_461, "dbOn", (false ? V.True : V.False), ref _ic496[216]);
InvokeC(GetC(I_461, "root", ref _ic496[217]), "removeAttribute", ref _mc500[52], ((V)("clip-path")));
}
return ((V)(""));
}
if (!(Truthy(GetC(I_461, "dbG", ref _ic496[218])))) {
SetC(I_461, "dbG", InvokeC(GV("document", ref _ic496[219]), "createElementNS", ref _mc500[53], ((V)("http://www.w3.org/2000/svg")), ((V)("g"))), ref _ic496[220]);
InvokeC(GetC(GetC(I_461, "root", ref _ic496[223]), "parentNode", ref _ic496[224]), "insertBefore", ref _mc500[54], GetC(I_461, "dbG", ref _ic496[221]), GetC(I_461, "root", ref _ic496[222]));
}
u_466 = GetC(I_461, "u", ref _ic496[225]);
cx_467 = 50D;
rx_468 = (46D * s_464);
ry_469 = (11.5 * s_464);
rim_470 = (79D + (9D * (1D - Min(1D, s_464))));
wh_471 = (11D * s_464);
brx_472 = (rx_468 * 0.94);
bry_473 = (ry_469 * 0.94);
by_474 = (rim_470 + wh_471);
al_475 = H400(H396((s_464 * 3D), 0D, 1D));
T_476 = (ToNum((now_463 is var _t501 && Truthy(_t501) ? _t501 : ((V)(0D)))) / 1000D);
arc_477 = Fn((V _arrowThis512, int _argc502, V y_508, V a_509, V b_510, V up_511, V[] _rest503) => {
return ((V)(JsStrBuf.Begin().S("M").N(H400((cx_467 - ToNum(a_509)))).S(" ").N(H400(ToNum(y_508))).S("A").N(H400(ToNum(a_509))).S(" ").N(H400(ToNum(b_510))).S(" 0 0 ").N((Truthy(up_511) ? 1D : 0D)).S(" ").N(H400(ToNum(Add(((V)(cx_467)), a_509)))).S(" ").N(H400(ToNum(y_508))).End()));
}, 4, "", true);
lvl_478 = FnTup((V _arrowThis520, int _argc513, V f_519, V _a516, V _a517, V _a518, V[] _rest514) => {
return new Tup(((V)((rim_470 + (wh_471 * ToNum(f_519))))), ((V)((rx_468 + ((brx_472 - rx_468) * ToNum(f_519))))), ((V)((ry_469 + ((bry_473 - ry_469) * ToNum(f_519))))));
}, 1, "", true);
blob_479 = Fn((V _arrowThis531, int _argc521, V x_527, V y_528, V r_529, V o_530, V[] _rest522) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N(H400(ToNum(x_527))).S("\" cy=\"").N(H400(ToNum(y_528))).S("\" r=\"").N(H400(ToNum(r_529))).S("\" fill=\"url(#dbh").V(u_466).S(")\" opacity=\"").N(H400(ToNum(o_530))).S("\"/>").End()));
}, 4, "", true);
sy_480 = (rim_470 + (3D * s_464));
srx_481 = (rx_468 - (2.6 * s_464));
sry_482 = (ry_469 - (0.6 * s_464));
sp_483 = JsStrBuf.Local("");
{
double i_532 = 0;
i_532 = 0D;
while (true) {
if (!((i_532 < 26D))) break;
double a_534 = 0;
double rr_535 = 0;
a_534 = (i_532 * 2.4);
rr_535 = (((0.15 + (((i_532 * 7D) % 10D) / 11.5)) * srx_481) * 0.92);
sp_483.S("<circle cx=\"").N(H400((cx_467 + (FdLibm.Cos(a_534) * rr_535)))).S("\" cy=\"").N(H400((sy_480 + ((((FdLibm.Sin(a_534) * rr_535) * sry_482) / srx_481) * 0.85)))).S("\" r=\"").N(H400(((0.3 + ((i_532 % 3D) * 0.12)) * s_464))).S("\" fill=\"").S((NumTruthy((i_532 % 2D)) ? "#bdb2a2" : "#fbf8f3")).S("\" opacity=\"0.6\"/>");
i_532++;
}
}
gr_484 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-24D))), ((V)((-2.5))), ((V)(9D)), ((V)(0.9))), Arr(((V)((-6D))), ((V)(1.2)), ((V)(12D)), ((V)(1.1))), Arr(((V)(17D)), ((V)((-1.4))), ((V)(10D)), ((V)(0.8))), Arr(((V)(29D)), ((V)(2.6)), ((V)(7D)), ((V)(0.7))), Arr(((V)((-31D))), ((V)(3.2)), ((V)(6D)), ((V)(0.6)))), "forEach", ref _mc500[55], Fn((V _arrowThis551, int _argc536, V _a538, V _a539, V _a540, V _a541, V[] _rest537) => {
double x_552 = 0;
double y_553 = 0;
double ww_554 = 0;
V dx_544 = default;
V dy_546 = default;
V w_548 = default;
V b_550 = default;
{ V _t542 = ListOf(_a538);
{ V _t543 = GetIdx(_t542, 0D);
dx_544 = _t543; }
{ V _t545 = GetIdx(_t542, 1D);
dy_546 = _t545; }
{ V _t547 = GetIdx(_t542, 2D);
w_548 = _t547; }
{ V _t549 = GetIdx(_t542, 3D);
b_550 = _t549; }
}
x_552 = (cx_467 + (ToNum(dx_544) * s_464));
y_553 = (sy_480 + (ToNum(dy_546) * s_464));
ww_554 = (ToNum(w_548) * s_464);
gr_484.S("<path d=\"M").N(H400((x_552 - ww_554))).S(" ").N(H400(y_553)).S("Q").N(H400(x_552)).S(" ").N(H400((y_553 + ((ToNum(b_550) * 1.6) * s_464)))).S(" ").N(H400((x_552 + ww_554))).S(" ").N(H400(y_553)).S("\" stroke=\"#c3b8a8\" stroke-width=\"").N(H400((0.7 * s_464))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.55\"/><path d=\"M").N(H400((x_552 - (ww_554 * 0.9)))).S(" ").N(H400((y_553 - (0.6 * s_464)))).S("Q").N(H400(x_552)).S(" ").N(H400(((y_553 + ((ToNum(b_550) * 1.6) * s_464)) - (0.6 * s_464)))).S(" ").N(H400((x_552 + (ww_554 * 0.9)))).S(" ").N(H400((y_553 - (0.6 * s_464)))).S("\" stroke=\"#fdfbf8\" stroke-width=\"").N(H400((0.5 * s_464))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
return default;
}, 1, "", true));
hzB_485 = JsStrBuf.Local("");
hzF_486 = JsStrBuf.Local("");
if ((hz_465 > 0.01)) {
{
double i_555 = 0;
i_555 = 0D;
while (true) {
if (!((i_555 < 6D))) break;
double x_557 = 0;
double y_558 = 0;
double r_559 = 0;
x_557 = ((cx_467 + (((-34D) + (i_555 * 13.6)) * s_464)) + (FdLibm.Sin(((T_476 * 0.8) + (i_555 * 1.7))) * 3.5));
y_558 = (((rim_470 - 7D) - ((i_555 % 2D) * 6D)) + (FdLibm.Sin(((T_476 * 1.1) + (i_555 * 2.3))) * 2.2));
r_559 = ((12D + (((i_555 * 5D) % 3D) * 3.5)) * (0.9 + (0.1 * FdLibm.Sin(((T_476 * 1.6) + i_555)))));
hzB_485.V(Call(blob_479, V.Undef, ((V)(x_557)), ((V)(y_558)), ((V)(r_559)), ((V)((hz_465 * 0.85)))));
if (((i_555 % 2D) == 0D)) {
hzF_486.V(Call(blob_479, V.Undef, ((V)((x_557 + 3D))), ((V)((y_558 + 6D))), ((V)((r_559 * 0.85))), ((V)((hz_465 * 0.18)))));
}
i_555++;
}
}
}
if ((hz_465 > 0.01)) {
{
double i_560 = 0;
i_560 = 0D;
while (true) {
if (!((i_560 < 4D))) break;
hzF_486.V(Call(blob_479, V.Undef, ((V)(((cx_467 + (((-30D) + (i_560 * 20D)) * s_464)) + (FdLibm.Sin(((T_476 * 1.3) + (i_560 * 2.1))) * 3D)))), ((V)(((rim_470 + 2D) + (FdLibm.Sin(((T_476 * 1.7) + i_560)) * 1.5)))), ((V)((8D + ((i_560 % 2D) * 3D)))), ((V)((hz_465 * 0.2)))));
i_560++;
}
}
}
SetC(GetC(I_461, "dbG", ref _ic496[226]), "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"dbw").V(u_466).S("\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#a5763e\"/><stop offset=\"0.16\" stop-color=\"#d6a967\"/><stop offset=\"0.4\" stop-color=\"#f0cf98\"/><stop offset=\"0.62\" stop-color=\"#e5bc7e\"/><stop offset=\"0.86\" stop-color=\"#c49352\"/><stop offset=\"1\" stop-color=\"#9a6c37\"/></linearGradient>").S("<linearGradient id=\"dbi").V(u_466).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e4bd84\"/><stop offset=\"1\" stop-color=\"#b08048\"/></linearGradient>").S("<radialGradient id=\"dbs").V(u_466).S("\" cx=\"42%\" cy=\"35%\" r=\"72%\"><stop offset=\"0\" stop-color=\"#f6f3ee\"/><stop offset=\"0.7\" stop-color=\"#e3dbcf\"/><stop offset=\"1\" stop-color=\"#cdc2b2\"/></radialGradient>").S("<radialGradient id=\"dbh").V(u_466).S("\"><stop offset=\"0\" stop-color=\"#c9c8c6\" stop-opacity=\"0.9\"/><stop offset=\"0.55\" stop-color=\"#d2d1cf\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#d8d7d5\" stop-opacity=\"0\"/></radialGradient>").S("<clipPath id=\"dbk").V(u_466).S("\" clipPathUnits=\"userSpaceOnUse\"><path d=\"M-200 -300L300 -300L300 300L").N(H400((cx_467 + brx_472))).S(" 300L").N(H400((cx_467 + brx_472))).S(" ").N(H400(by_474)).S("A").N(H400(brx_472)).S(" ").N(H400(bry_473)).S(" 0 0 1 ").N(H400((cx_467 - brx_472))).S(" ").N(H400(by_474)).S("L").N(H400((cx_467 - brx_472))).S(" 300L-200 300Z\"/></clipPath>").S("<clipPath id=\"dbc").V(u_466).S("\"><ellipse cx=\"").N(cx_467).S("\" cy=\"").N(H400(rim_470)).S("\" rx=\"").N(H400((rx_468 - 0.4))).S("\" ry=\"").N(H400((ry_469 - 0.3))).S("\"/></clipPath></defs>").S("<g opacity=\"").N(al_475).S("\"><ellipse cx=\"").N(cx_467).S("\" cy=\"").N(H400((by_474 + 0.8))).S("\" rx=\"").N(H400((brx_472 * 1.04))).S("\" ry=\"").N(H400((bry_473 * 0.95))).S("\" fill=\"#6d4f9a\" opacity=\"0.17\"/>").S("<ellipse cx=\"").N(cx_467).S("\" cy=\"").N(H400(rim_470)).S("\" rx=\"").N(H400(rx_468)).S("\" ry=\"").N(H400(ry_469)).S("\" fill=\"url(#dbi").V(u_466).S(")\"/>").S("<g clip-path=\"url(#dbc").V(u_466).S(")\"><ellipse cx=\"").N(cx_467).S("\" cy=\"").N(H400((sy_480 + (0.5 * s_464)))).S("\" rx=\"").N(H400((srx_481 + 0.8))).S("\" ry=\"").N(H400((sry_482 + 0.6))).S("\" fill=\"#8d6232\" opacity=\"0.35\"/>").S("<ellipse cx=\"").N(cx_467).S("\" cy=\"").N(H400(sy_480)).S("\" rx=\"").N(H400(srx_481)).S("\" ry=\"").N(H400(sry_482)).S("\" fill=\"url(#dbs").V(u_466).S(")\"/>").S(gr_484.Str).S(sp_483.Str).S("</g>").S("<path d=\"").V(Call(arc_477, V.Undef, ((V)(rim_470)), ((V)(rx_468)), ((V)(ry_469)), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#f6dfb4\" stroke-width=\"").N(H400((1.9 * s_464))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"").V(Call(arc_477, V.Undef, ((V)((rim_470 + (0.35 * s_464)))), ((V)((rx_468 - (1.1 * s_464)))), ((V)((ry_469 - (0.7 * s_464)))), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#a87a42\" stroke-width=\"").N(H400((0.45 * s_464))).S("\" opacity=\"0.55\"/>").S(hzB_485.Str).S("</g>").End())), ref _ic496[227]);
if (!(Truthy(GetC(I_461, "dbOn", ref _ic496[228])))) {
InvokeC(GetC(I_461, "root", ref _ic496[229]), "setAttribute", ref _mc500[56], ((V)("clip-path")), ((V)(JsStrBuf.Begin().S("url(#dbk").V(u_466).S(")").End())));
}
SetC(I_461, "dbOn", (true ? V.True : V.False), ref _ic496[230]);
st_487 = JsStrBuf.Local("");
{
double a_562 = 0;
a_562 = (-72D);
while (true) {
if (!((a_562 <= 72D))) break;
double q_564 = 0;
double x0_565 = 0;
double y0_566 = 0;
double x1_567 = 0;
double y1_568 = 0;
q_564 = (a_562 * D2R_11);
x0_565 = (cx_467 + (rx_468 * FdLibm.Sin(q_564)));
y0_566 = (rim_470 + (ry_469 * FdLibm.Cos(q_564)));
x1_567 = (cx_467 + (brx_472 * FdLibm.Sin(q_564)));
y1_568 = (by_474 + (bry_473 * FdLibm.Cos(q_564)));
st_487.S("<path d=\"M").N(H400(x0_565)).S(" ").N(H400((y0_566 + 1D))).S("L").N(H400(x1_567)).S(" ").N(H400(y1_568)).S("\" stroke=\"#9c6d38\" stroke-width=\"").N(H400((0.35 * s_464))).S("\" opacity=\"0.38\"/>");
a_562 = (a_562 + 12D);
}
}
{ Tup _t569 = CallT(lvl_478, V.Undef, ((V)(0.66))).Listed();
hy_488 = _t569.Get(0);
ha_489 = _t569.Get(1);
hb_490 = _t569.Get(2);
}
{ Tup _t570 = CallT(lvl_478, V.Undef, ((V)((0.66 + (1.5 / Max(1D, wh_471)))))).Listed();
hy2_491 = _t570.Get(0);
ha2_492 = _t570.Get(1);
hb2_493 = _t570.Get(2);
}
heap_494 = JsStrBuf.Local("");
dk_495 = (H396(ToNum((GetC(P_462, "dbs", ref _ic496[231]) is var _t571 && Truthy(_t571) ? _t571 : ((V)(0D)))), 0D, 1D) * Min(1D, s_464));
if ((dk_495 > 0.01)) {
double N_572 = 0;
double x0_573 = 0;
double x1_574 = 0;
V rf_575 = default;
double mv_576 = 0;
JsStrBuf top_577 = null;
V pts_578 = default;
JsStrBuf gn_579 = null;
N_572 = 22D;
x0_573 = (cx_467 - (41D * s_464));
x1_574 = (cx_467 + (41D * s_464));
rf_575 = Fn((V _arrowThis587, int _argc580, V x_586, V _a583, V _a584, V _a585, V[] _rest581) => {
return ((V)((rim_470 + (ry_469 * System.Math.Sqrt(Max(0D, (1D - (((ToNum(x_586) - cx_467) / rx_468) * ((ToNum(x_586) - cx_467) / rx_468)))))))));
}, 1, "", true);
mv_576 = hz_465;
top_577 = new JsStrBuf("");
pts_578 = Arr();
{
double i_588 = 0;
i_588 = 0D;
while (true) {
if (!((i_588 <= N_572))) break;
double q_590 = 0;
double x_591 = 0;
double e_592 = 0;
double lump_593 = 0;
q_590 = (i_588 / N_572);
x_591 = (x0_573 + ((x1_574 - x0_573) * q_590));
e_592 = Pow(FdLibm.Sin((System.Math.PI * q_590)), 0.55);
lump_593 = ((1D + (0.22 * FdLibm.Sin((((q_590 * 19D) + 1.3) + ((T_476 * 5D) * mv_576))))) + (0.12 * FdLibm.Sin(((q_590 * 41D) + ((T_476 * 8D) * mv_576)))));
PushC(pts_578, ref _mc500[57], Arr(((V)(x_591)), ((V)((ToNum(Call(rf_575, V.Undef, ((V)(x_591)))) - ((((dk_495 * 5.5) * s_464) * e_592) * lump_593))))));
i_588++;
}
}
InvokeC(pts_578, "forEach", ref _mc500[58], Fn((V _arrowThis602, int _argc594, V p_600, V i_601, V _a598, V _a599, V[] _rest595) => {
top_577.S((Truthy(i_601) ? "L" : "M")).N(H400(ToNum(GetI(p_600, 0)))).S(" ").N(H400(ToNum(GetI(p_600, 1))));
return default;
}, 2, "", true));
gn_579 = JsStrBuf.Local("");
{
double i_603 = 0;
i_603 = 2D;
while (true) {
if (!((i_603 < (N_572 - 1D)))) break;
V p_605 = default;
p_605 = GetIdx(pts_578, i_603);
gn_579.S("<circle cx=\"").N(H400(ToNum(Add(GetI(p_605, 0), ((V)((FdLibm.Sin((i_603 * 3.7)) * 1.2))))))).S("\" cy=\"").N(H400(ToNum(Add(Add(GetI(p_605, 1), ((V)(1.4))), ((V)(((i_603 % 3D) * 0.7))))))).S("\" r=\"").N(H400((0.32 * s_464))).S("\" fill=\"").S((NumTruthy((i_603 % 4D)) ? "#b9b0a3" : "#fbf9f5")).S("\" opacity=\"0.7\"/>");
i_603 = (i_603 + 2D);
}
}
heap_494.Set(JsStrBuf.Begin().S("<g opacity=\"").N(H400((al_475 * Min(1D, (dk_495 * 2.5))))).S("\"><path d=\"").S(top_577.Str).S("L").N(H400(x1_574)).S(" ").N(H400((by_474 + 4D))).S("L").N(H400(x0_573)).S(" ").N(H400((by_474 + 4D))).S("Z\" fill=\"url(#dbs").V(u_466).S(")\"/>").S("<path d=\"").S(top_577.Str).S("\" fill=\"none\" stroke=\"#a99f91\" stroke-width=\"").N(H400((1.2 * s_464))).S("\" stroke-linejoin=\"round\" opacity=\"0.35\" transform=\"translate(0 -0.5)\"/>").S("<path d=\"").S(top_577.Str).S("\" fill=\"none\" stroke=\"#fcfaf6\" stroke-width=\"").N(H400((0.6 * s_464))).S("\" stroke-linejoin=\"round\" opacity=\"0.9\" transform=\"translate(0 0.45)\"/>").S(gn_579.Str).S("</g>").End());
}
return ((V)(JsStrBuf.Begin().S(heap_494.Str).S("<g opacity=\"").N(al_475).S("\"><path d=\"").V(Call(arc_477, V.Undef, ((V)(rim_470)), ((V)(rx_468)), ((V)(ry_469)), ((V)(0D)))).S("L").N(H400((cx_467 + brx_472))).S(" ").N(H400(by_474)).S("A").N(H400(brx_472)).S(" ").N(H400(bry_473)).S(" 0 0 1 ").N(H400((cx_467 - brx_472))).S(" ").N(H400(by_474)).S("Z\" fill=\"url(#dbw").V(u_466).S(")\"/>").S(st_487.Str).S("<path d=\"").V(Call(arc_477, V.Undef, hy_488, ha_489, hb_490, ((V)(0D)))).S("L").N(H400(ToNum(Add(((V)(cx_467)), ha2_492)))).S(" ").N(H400(ToNum(hy2_491))).S("A").N(H400(ToNum(ha2_492))).S(" ").N(H400(ToNum(hb2_493))).S(" 0 0 1 ").N(H400((cx_467 - ToNum(ha2_492)))).S(" ").N(H400(ToNum(hy2_491))).S("Z\" fill=\"#9b6c3a\" opacity=\"0.8\"/>").S("<path d=\"").V(Call(arc_477, V.Undef, hy_488, ha_489, hb_490, ((V)(0D)))).S("\" fill=\"none\" stroke=\"#e8c58e\" stroke-width=\"").N(H400((0.4 * s_464))).S("\" opacity=\"0.8\"/>").S("<path d=\"").V(Call(arc_477, V.Undef, ((V)((rim_470 + (0.9 * s_464)))), ((V)((rx_468 - 0.1))), ((V)(ry_469)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#a97b43\" stroke-width=\"").N(H400((0.6 * s_464))).S("\" opacity=\"0.6\"/>").S("<path d=\"").V(Call(arc_477, V.Undef, ((V)(rim_470)), ((V)(rx_468)), ((V)(ry_469)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#f8e4bf\" stroke-width=\"").N(H400((1.9 * s_464))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").N(H400((cx_467 - (rx_468 * 0.5)))).S(" ").N(H400(((rim_470 + (ry_469 * 0.86)) - 0.25))).S("Q").N(H400((cx_467 - (rx_468 * 0.2)))).S(" ").N(H400(((rim_470 + ry_469) + 0.05))).S(" ").N(H400((cx_467 + (rx_468 * 0.05)))).S(" ").N(H400(((rim_470 + (ry_469 * 0.99)) - 0.25))).S("\" stroke=\"#ffffff\" stroke-width=\"").N(H400((0.6 * s_464))).S("\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.65\"/>").S("<path d=\"M").N(H400((cx_467 - (brx_472 * 0.62)))).S(" ").N(H400((by_474 + (bry_473 * 0.6)))).S("Q").N(H400((cx_467 - (brx_472 * 0.3)))).S(" ").N(H400((by_474 + (bry_473 * 0.86)))).S(" ").N(H400((cx_467 - (brx_472 * 0.05)))).S(" ").N(H400((by_474 + (bry_473 * 0.86)))).S("\" stroke=\"#fff3da\" stroke-width=\"").N(H400((0.9 * s_464))).S("\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.35\"/>").S(hzF_486.Str).S("</g>").End()));
return default;
}, 3, "dustBath", false);
water_60 = Fn((V _self606, int _argc607, V I_613, V P_614, V now_615, V _a612, V[] _rest608) => {
MC[] _mc661 = _mc;
IC[] _ic639 = _ic;
double wd_616 = 0;
V on_617 = default;
V sh_618 = default;
V stm_619 = default;
V wet_620 = default;
V fh_621 = default;
V spg_622 = default;
V C_623 = default;
V W_624 = default;
V ok_625 = default;
double T_626 = 0;
V M_627 = default;
V m0_628 = default;
V sl_629 = default;
V sr_630 = default;
double hw0_631 = 0;
V cx0_632 = default;
JsStrBuf back_633 = null;
JsStrBuf h_634 = null;
double Y_635 = 0;
V cx_636 = default;
V hw_637 = default;
Tup HD_638 = default;
if (_self606.IsNullish) _self606 = GlobalV;
wd_616 = H396(ToNum((GetC(P_614, "wd", ref _ic639[232]) is var _t640 && Truthy(_t640) ? _t640 : ((V)(0D)))), 0D, 1.2);
on_617 = ((wd_616 > 0.02) ? V.True : V.False);
sh_618 = (GetC(P_614, "shw", ref _ic639[233]) is var _t641 && Truthy(_t641) ? _t641 : ((V)(0D)));
stm_619 = (GetC(P_614, "stm", ref _ic639[234]) is var _t642 && Truthy(_t642) ? _t642 : ((V)(0D)));
wet_620 = (GetC(P_614, "wet", ref _ic639[235]) is var _t643 && Truthy(_t643) ? _t643 : ((V)(0D)));
fh_621 = (GetC(P_614, "fh", ref _ic639[236]) is var _t644 && Truthy(_t644) ? _t644 : ((V)(0D)));
spg_622 = (GetC(P_614, "spg", ref _ic639[237]) is var _t645 && Truthy(_t645) ? _t645 : ((V)(0D)));
if (((((((!(Truthy(on_617)) && LtN(sh_618, 0.02)) && LtN(stm_619, 0.02)) && LtN(wet_620, 0.02)) && LtN(fh_621, 0.02)) && LtN(spg_622, 0.02)) && !(Truthy((GetC(I_613, "wc", ref _ic639[238]) is var _t646 && !Truthy(_t646) ? _t646 : GetC(GetC(I_613, "wc", ref _ic639[239]), "on", ref _ic639[240])))))) {
return ((V)(""));
}
if (Truthy((on_617 is var _t647 && !Truthy(_t647) ? _t647 : (!(Truthy(GetC(I_613, "wc", ref _ic639[241]))) ? V.True : V.False)))) {
SetC(I_613, "wc", Call(wPrep_56, V.Undef, I_613), ref _ic639[242]);
}
C_623 = GetC(I_613, "wc", ref _ic639[243]);
W_624 = (GetC(I_613, "W", ref _ic639[244]) is var _t648 && Truthy(_t648) ? _t648 : NewObj(0).V);
ok_625 = Fn((V _arrowThis656, int _argc649, V p_655, V _a652, V _a653, V _a654, V[] _rest650) => {
return ((p_655 is var _t657 && !Truthy(_t657) ? _t657 : (IsFiniteV(GetI(p_655, 0)) ? V.True : V.False)) is var _t658 && !Truthy(_t658) ? _t658 : (IsFiniteV(GetI(p_655, 1)) ? V.True : V.False));
}, 1, "", true);
T_626 = (ToNum(now_615) / 1000D);
M_627 = (Truthy(Call(ok_625, V.Undef, GetC(W_624, "mouth", ref _ic639[248]))) ? GetC(W_624, "mouth", ref _ic639[245]) : (Truthy(Call(ok_625, V.Undef, GetC(W_624, "nose", ref _ic639[247]))) ? GetC(W_624, "nose", ref _ic639[246]) : V.Null));
m0_628 = Add((Truthy(M_627) ? GetI(M_627, 1) : ((V)(58D))), GetC(P_614, "lift", ref _ic639[249]));
sl_629 = GetC(W_624, "sideL", ref _ic639[250]);
sr_630 = GetC(W_624, "sideR", ref _ic639[251]);
hw0_631 = (Truthy((Call(ok_625, V.Undef, sl_629) is var _t659 && !Truthy(_t659) ? _t659 : Call(ok_625, V.Undef, sr_630))) ? ((System.Math.Abs((ToNum(GetI(sr_630, 0)) - ToNum(GetI(sl_629, 0)))) * 0.56) + 4D) : 22D);
cx0_632 = (Truthy(Call(ok_625, V.Undef, GetC(W_624, "body", ref _ic639[254]))) ? GetI(GetC(W_624, "body", ref _ic639[252]), 0) : Add(((V)(50D)), GetC(P_614, "x", ref _ic639[253])));
back_633 = JsStrBuf.Local("");
h_634 = new JsStrBuf("");
Y_635 = 0D;
cx_636 = cx0_632;
hw_637 = ((V)(H396(hw0_631, 14D, 38D)));
if (Truthy(C_623)) {
SetC(C_623, "m0", (GetC(C_623, "m0", ref _ic639[257]).IsNullish ? m0_628 : Add(GetC(C_623, "m0", ref _ic639[255]), ((V)(((ToNum(m0_628) - ToNum(GetC(C_623, "m0", ref _ic639[256]))) * 0.05))))), ref _ic639[258]);
SetC(C_623, "cx", (GetC(C_623, "cx", ref _ic639[261]).IsNullish ? cx0_632 : Add(GetC(C_623, "cx", ref _ic639[259]), ((V)(((ToNum(cx0_632) - ToNum(GetC(C_623, "cx", ref _ic639[260]))) * 0.2))))), ref _ic639[262]);
SetC(C_623, "hw", (GetC(C_623, "hw", ref _ic639[265]).IsNullish ? hw_637 : Add(GetC(C_623, "hw", ref _ic639[263]), ((V)(((ToNum(hw_637) - ToNum(GetC(C_623, "hw", ref _ic639[264]))) * 0.1))))), ref _ic639[266]);
cx_636 = GetC(C_623, "cx", ref _ic639[267]);
hw_637 = GetC(C_623, "hw", ref _ic639[268]);
}
if (Truthy((C_623 is var _t660 && !Truthy(_t660) ? _t660 : (!SEq(on_617, GetC(C_623, "on", ref _ic639[269])) ? V.True : V.False)))) {
SetC(C_623, "on", on_617, ref _ic639[270]);
if (Truthy(on_617)) {
InvokeC(GetC(C_623, "g", ref _ic639[272]), "setAttribute", ref _mc661[59], ((V)("clip-path")), ((V)(JsStrBuf.Begin().S("url(#wcl").V(GetC(I_613, "u", ref _ic639[271])).S(")").End())));
} else {
InvokeC(GetC(C_623, "g", ref _ic639[273]), "removeAttribute", ref _mc661[60], ((V)("clip-path")));
SetC(GetC(C_623, "b", ref _ic639[274]), "innerHTML", ((V)("")), ref _ic639[275]);
}
}
if (Truthy((on_617 is var _t662 && !Truthy(_t662) ? _t662 : C_623))) {
double G0_663 = 0;
V top_664 = default;
V rx_665 = default;
double ry_666 = 0;
V half_667 = default;
double fm_668 = 0;
double dk_669 = 0;
G0_663 = 96D;
top_664 = Add(Add(GetC(C_623, "m0", ref _ic639[276]), (GetC(P_614, "sk", ref _ic639[277]) is var _t670 && Truthy(_t670) ? _t670 : ((V)(0D)))), ((V)(5D)));
Y_635 = (G0_663 - (Min(wd_616, 1D) * (G0_663 - ToNum(top_664))));
InvokeC(GetC(C_623, "rc", ref _ic639[278]), "setAttribute", ref _mc661[61], ((V)("height")), ((V)(H400(((400D + Y_635) + 1.2)))));
rx_665 = Add(hw_637, ((V)(6D)));
ry_666 = Max(2.6, (ToNum(rx_665) * 0.19));
half_667 = Fn((V _arrowThis681, int _argc671, V y_677, V rxx_678, V ryy_679, V up_680, V[] _rest672) => {
return ((V)(JsStrBuf.Begin().S("M").N(H400((ToNum(cx_636) - ToNum(rxx_678)))).S(" ").N(H400(ToNum(y_677))).S("A").N(H400(ToNum(rxx_678))).S(" ").N(H400(ToNum(ryy_679))).S(" 0 0 ").N((Truthy(up_680) ? 1D : 0D)).S(" ").N(H400(ToNum(Add(cx_636, rxx_678)))).S(" ").N(H400(ToNum(y_677))).End()));
}, 4, "", true);
back_633.S("<path d=\"").V(Call(half_667, V.Undef, ((V)(Y_635)), rx_665, ((V)(ry_666)), ((V)(1D)))).S("Z\" fill=\"#8fd0ee\" opacity=\"0.55\"/><path d=\"").V(Call(half_667, V.Undef, ((V)(Y_635)), rx_665, ((V)(ry_666)), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.7\"/>");
h_634.S("<path d=\"").V(Call(half_667, V.Undef, ((V)(Y_635)), rx_665, ((V)(ry_666)), ((V)(0D)))).S("Z\" fill=\"#7cc6ea\" opacity=\"0.62\"/><path d=\"").V(Call(half_667, V.Undef, ((V)((Y_635 + 0.2))), ((V)((ToNum(rx_665) - 0.6))), ((V)((ry_666 * 0.86))), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.9\" stroke-linecap=\"round\" opacity=\"0.85\"/>");
h_634.S("<path d=\"M").N(H400(((ToNum(cx_636) - ToNum(hw_637)) + 1.5))).S(" ").N(H400((Y_635 + 0.3))).S("Q").N(H400(ToNum(cx_636))).S(" ").N(H400((Y_635 + 2.2))).S(" ").N(H400((ToNum(Add(cx_636, hw_637)) - 1.5))).S(" ").N(H400((Y_635 + 0.3))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.1\" stroke-linecap=\"round\" opacity=\"0.9\"/>");
{
double i_682 = 0;
i_682 = 0D;
while (true) {
if (!((i_682 < 2D))) break;
double u_684 = 0;
double k_685 = 0;
double op_686 = 0;
u_684 = (((T_626 / 1.8) + (i_682 / 2D)) % 1D);
k_685 = (1D + (u_684 * 0.55));
op_686 = H400(((1D - u_684) * 0.6));
back_633.S("<path d=\"").V(Call(half_667, V.Undef, ((V)(Y_635)), ((V)((ToNum(rx_665) * k_685))), ((V)((ry_666 * k_685))), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.55\" opacity=\"").N(op_686).S("\"/>");
h_634.S("<path d=\"").V(Call(half_667, V.Undef, ((V)(Y_635)), ((V)((ToNum(rx_665) * k_685))), ((V)((ry_666 * k_685))), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.55\" opacity=\"").N(op_686).S("\"/>");
i_682++;
}
}
fm_668 = H396(ToNum((GetC(P_614, "fm", ref _ic639[279]) is var _t687 && Truthy(_t687) ? _t687 : ((V)(0D)))), 0D, 1.4);
if ((fm_668 > 0.02)) {
double N_688 = 0;
N_688 = 24D;
{
double i_689 = 0;
i_689 = 0D;
while (true) {
if (!((i_689 < N_688))) break;
double a_691 = 0;
V rr_692 = default;
V x_693 = default;
double y_694 = 0;
double r_695 = 0;
V s_696 = default;
a_691 = (((i_689 / N_688) * TAU_12) + (FdLibm.Sin(((T_626 * 0.6) + i_689)) * 0.05));
rr_692 = Add(Add(hw_637, ((V)(0.5))), ((V)((((i_689 * 7D) % 5D) * 1.1))));
x_693 = Add(cx_636, ((V)((FdLibm.Cos(a_691) * ToNum(rr_692)))));
y_694 = (Y_635 + ((FdLibm.Sin(a_691) * ry_666) * 0.95));
r_695 = (((2.1 + (((i_689 * 5D) % 4D) * 0.6)) * fm_668) * (0.9 + (0.1 * FdLibm.Sin(((T_626 * 2.2) + (i_689 * 1.7))))));
s_696 = Call(bub_58, V.Undef, x_693, ((V)((y_694 - (r_695 * 0.4)))), ((V)(r_695)), ((V)(Min(1D, fm_668))));
if ((FdLibm.Sin(a_691) < 0D)) {
back_633.V(s_696);
} else {
h_634.V(s_696);
}
i_689++;
}
}
InvokeC(Arr(Arr(((V)((-1.06))), ((V)(0.4)), ((V)(3.6))), Arr(((V)((-0.9))), ((V)(0.8)), ((V)(2.6))), Arr(((V)(1.1)), ((V)(0.3)), ((V)(3.2))), Arr(((V)(0.85)), ((V)(0.85)), ((V)(2.8))), Arr(((V)((-0.45))), ((V)(1.05)), ((V)(2.4))), Arr(((V)(0.2)), ((V)(1.15)), ((V)(2.2))), Arr(((V)(1.28)), ((V)((-0.3))), ((V)(2.4))), Arr(((V)((-1.25))), ((V)((-0.25))), ((V)(2.6)))), "forEach", ref _mc661[62], Fn((V _arrowThis711, int _argc697, V _a699, V i_703, V _a701, V _a702, V[] _rest698) => {
V fx_706 = default;
V fy_708 = default;
V r_710 = default;
{ V _t704 = ListOf(_a699);
{ V _t705 = GetIdx(_t704, 0D);
fx_706 = _t705; }
{ V _t707 = GetIdx(_t704, 1D);
fy_708 = _t707; }
{ V _t709 = GetIdx(_t704, 2D);
r_710 = _t709; }
}
h_634.V(Call(bub_58, V.Undef, Add(cx_636, ((V)((ToNum(fx_706) * ToNum(rx_665))))), ((V)(((Y_635 + (ToNum(fy_708) * ry_666)) - 1D))), ((V)(((ToNum(r_710) * fm_668) * (0.92 + (0.08 * FdLibm.Sin(ToNum(Add(((V)((T_626 * 1.9))), i_703)))))))), ((V)(Min(1D, fm_668)))));
return default;
}, 2, "", true));
}
dk_669 = H396(ToNum((GetC(P_614, "dk", ref _ic639[280]) is var _t712 && Truthy(_t712) ? _t712 : ((V)(0D)))), 0D, 1D);
if ((dk_669 > 0.02)) {
V dx_713 = default;
double dy_714 = 0;
double s_715 = 0;
dx_713 = Add(cx_636, ((V)((ToNum(rx_665) * ToNum(Add(((V)(0.62)), (GetC(P_614, "dkx", ref _ic639[281]) is var _t716 && Truthy(_t716) ? _t716 : ((V)(0D)))))))));
dy_714 = (((Y_635 + (ry_666 * 0.75)) + (FdLibm.Sin((T_626 * 2.4)) * 0.6)) + ((1D - dk_669) * 5D));
s_715 = (1.8 * dk_669);
h_634.S("<g transform=\"translate(").N(H400(ToNum(dx_713))).S(" ").N(H400(dy_714)).S(") rotate(").N(H400((FdLibm.Sin((T_626 * 1.7)) * 6D))).S(") scale(").N(H400((-s_715))).S(" ").N(H400(s_715)).S(")\" opacity=\"").N(H400(dk_669)).S("\">").V(DUCK_57).S("</g>");
}
if (GtN((GetC(P_614, "dv", ref _ic639[282]) is var _t717 && Truthy(_t717) ? _t717 : ((V)(0D))), 0.3)) {
{
double i_718 = 0;
i_718 = 0D;
while (true) {
if (!((i_718 < 3D))) break;
double u_720 = 0;
u_720 = (((T_626 * 1.4) + (i_718 / 3D)) % 1D);
h_634.V(Call(bub_58, V.Undef, Add(cx_636, ((V)((FdLibm.Sin(((i_718 * 2.1) + T_626)) * 4D)))), ((V)(((Y_635 - 1D) - (u_720 * 3D)))), ((V)((0.9 + (u_720 * 0.8)))), ((V)(((1D - u_720) * 0.9)))));
i_718++;
}
}
}
}
if (Truthy(C_623)) {
SetC(GetC(C_623, "b", ref _ic639[283]), "innerHTML", ((V)(back_633.Str)), ref _ic639[284]);
}
HD_638 = (Truthy(Call(ok_625, V.Undef, GetC(W_624, "head", ref _ic639[285]))) ? Tup.Of(GetC(W_624, "head", ref _ic639[286])) : (Truthy(Call(ok_625, V.Undef, GetC(I_613, "topW", ref _ic639[287]))) ? Tup.Of(GetC(I_613, "topW", ref _ic639[288])) : new Tup(Add(((V)(50D)), GetC(P_614, "x", ref _ic639[289])), ((V)(20D)))));
if (GtN(fh_621, 0.02)) {
double k_721 = 0;
k_721 = Min(ToNum(fh_621), 1.8);
InvokeC(Arr(Arr(((V)(0D)), ((V)((-2D))), ((V)(4D))), Arr(((V)((-4.2))), ((V)(0.3)), ((V)(3D))), Arr(((V)(4D)), ((V)((-0.1))), ((V)(3.2))), Arr(((V)((-1.9))), ((V)((-5.4))), ((V)(2.8))), Arr(((V)(2.2)), ((V)((-5D))), ((V)(2.5))), Arr(((V)(0.2)), ((V)((-8.4))), ((V)((2.3 * Max(0D, (k_721 - 0.6)))))), Arr(((V)((-0.6))), ((V)((-11D))), ((V)((1.6 * Max(0D, (k_721 - 1.1))))))), "forEach", ref _mc661[63], Fn((V _arrowThis736, int _argc722, V _a724, V i_728, V _a726, V _a727, V[] _rest723) => {
V x_731 = default;
V y_733 = default;
V r_735 = default;
{ V _t729 = ListOf(_a724);
{ V _t730 = GetIdx(_t729, 0D);
x_731 = _t730; }
{ V _t732 = GetIdx(_t729, 1D);
y_733 = _t732; }
{ V _t734 = GetIdx(_t729, 2D);
r_735 = _t734; }
}
if (GtN(r_735, 0.1)) {
h_634.V(Call(bub_58, V.Undef, Add(HD_638.Get(0), ((V)((ToNum(x_731) * Min(1D, k_721))))), Add(Add(Add(HD_638.Get(1), ((V)(1.4))), ((V)((ToNum(y_733) * k_721)))), ((V)((FdLibm.Sin(ToNum(Add(((V)((T_626 * 2D))), i_728))) * 0.3)))), ((V)(((ToNum(r_735) * Min(1D, k_721)) * (0.94 + (0.06 * FdLibm.Sin(ToNum(Add(((V)((T_626 * 3D))), i_728)))))))), ((V)(Min(1D, (ToNum(fh_621) * 1.4))))));
}
return default;
}, 2, "", true));
}
if (Truthy((((GtN(spg_622, 0.02) ? V.True : V.False) is var _t737 && !Truthy(_t737) ? _t737 : Call(ok_625, V.Undef, GetC(W_624, "pawR", ref _ic639[290]))) is var _t738 && !Truthy(_t738) ? _t738 : ((!(Truthy(on_617)) || LtN(GetI(GetC(W_624, "pawR", ref _ic639[291]), 1), (Y_635 + 1.5))) ? V.True : V.False)))) {
V x_739 = default;
V y_740 = default;
double s_741 = 0;
{ V _t742 = GetC(W_624, "pawR", ref _ic639[292]);
{ V _t743 = ListOf(_t742);
{ V _t744 = GetIdx(_t743, 0D);
x_739 = _t744; }
{ V _t745 = GetIdx(_t743, 1D);
y_740 = _t745; }
} }
s_741 = Min(1D, ToNum(spg_622));
h_634.S("<g transform=\"translate(").N(H400(ToNum(x_739))).S(" ").N(H400((ToNum(y_740) - 1.4))).S(") rotate(").N(H400(((-14D) + (FdLibm.Sin((T_626 * 9D)) * 6D)))).S(") scale(").N(H400(s_741)).S(")\"><rect x=\"-3.6\" y=\"-2.5\" width=\"7.2\" height=\"5\" rx=\"1.6\" fill=\"#ffd04a\" stroke=\"#e0a21e\" stroke-width=\"0.4\"/><rect x=\"-3.6\" y=\"1\" width=\"7.2\" height=\"1.5\" rx=\"0.7\" fill=\"#7cc35a\"/><circle cx=\"-1.6\" cy=\"-0.6\" r=\"0.5\" fill=\"#e0a21e\"/><circle cx=\"1.2\" cy=\"-1.3\" r=\"0.45\" fill=\"#e0a21e\"/><circle cx=\"0.4\" cy=\"0.2\" r=\"0.35\" fill=\"#e0a21e\"/>").V(Call(bub_58, V.Undef, ((V)(2.6)), ((V)((-2.8))), ((V)((1.2 * s_741))), ((V)(s_741)))).S("</g>");
}
if (GtN(sh_618, 0.02)) {
double n_746 = 0;
double Yb_747 = 0;
double hr_748 = 0;
n_746 = 13D;
Yb_747 = (Truthy(on_617) ? Y_635 : 95D);
hr_748 = Max(9D, (ToNum(hw_637) * 0.62));
{
double i_749 = 0;
i_749 = 0D;
while (true) {
if (!((i_749 < n_746))) break;
double x_751 = 0;
V inside_752 = default;
V yb_753 = default;
double L_754 = 0;
x_751 = ((((ToNum(cx_636) - ToNum(hw_637)) - 4D) + (((i_749 + 0.5) * ((2D * ToNum(hw_637)) + 8D)) / n_746)) + (FdLibm.Sin((i_749 * 3.1)) * 0.8));
inside_752 = ((System.Math.Abs((x_751 - ToNum(cx_636))) < hr_748) ? V.True : V.False);
yb_753 = (Truthy(inside_752) ? Add(Add(HD_638.Get(1), ((V)(2D))), ((V)((Pow(((x_751 - ToNum(cx_636)) / hr_748), 2D) * 8D)))) : ((V)(Yb_747)));
L_754 = (7D + ((i_749 % 3D) * 2D));
{
double j_755 = 0;
j_755 = 0D;
while (true) {
if (!((j_755 < 3D))) break;
double yy_757 = 0;
double y2_758 = 0;
yy_757 = ((-26D) + ((((T_626 * 95D) + (i_749 * 23D)) + (j_755 * 31D)) % ToNum(Add(yb_753, ((V)(26D))))));
y2_758 = Min(ToNum(yb_753), (yy_757 + L_754));
if ((y2_758 > yy_757)) {
h_634.S("<path d=\"M").N(H400(x_751)).S(" ").N(H400(yy_757)).S("L").N(H400((x_751 - 0.5))).S(" ").N(H400(y2_758)).S("\" stroke=\"#5fb8ea\" stroke-width=\"1.25\" stroke-linecap=\"round\" opacity=\"").N(H400((0.8 * ToNum(sh_618)))).S("\"/><path d=\"M").N(H400((x_751 - 0.2))).S(" ").N(H400(yy_757)).S("L").N(H400((x_751 - 0.6))).S(" ").N(H400(y2_758)).S("\" stroke=\"#ffffff\" stroke-width=\"0.45\" stroke-linecap=\"round\" opacity=\"").N(H400((0.9 * ToNum(sh_618)))).S("\"/>");
}
j_755++;
}
}
if (Truthy((inside_752 is var _t759 && !Truthy(_t759) ? _t759 : ((V)((i_749 % 2D)))))) {
double u_760 = 0;
u_760 = (((T_626 * 3D) + (i_749 * 0.37)) % 1D);
h_634.S("<circle cx=\"").N(H400((x_751 + (((Lt(((V)(x_751)), cx_636) ? (-1D) : 1D) * u_760) * 4D)))).S("\" cy=\"").N(H400((ToNum(yb_753) - (FdLibm.Sin((u_760 * System.Math.PI)) * 3D)))).S("\" r=\"0.55\" fill=\"#bfe8ff\" opacity=\"").N(H400(((1D - u_760) * ToNum(sh_618)))).S("\"/>");
}
i_749++;
}
}
}
if (GtN(stm_619, 0.02)) {
{
double i_761 = 0;
i_761 = 0D;
while (true) {
if (!((i_761 < 5D))) break;
double u_763 = 0;
V x_764 = default;
double y_765 = 0;
u_763 = (((T_626 / 3.2) + (i_761 / 5D)) % 1D);
x_764 = Add(Add(cx_636, ((V)((((i_761 - 2D) * ToNum(hw_637)) * 0.42)))), ((V)((FdLibm.Sin((T_626 + i_761)) * 3D))));
y_765 = ((Truthy(on_617) ? Y_635 : 70D) - (u_763 * 46D));
h_634.S("<circle cx=\"").N(H400(ToNum(x_764))).S("\" cy=\"").N(H400(y_765)).S("\" r=\"").N(H400((3D + (u_763 * 6D)))).S("\" fill=\"#ffffff\" opacity=\"").N(H400(((FdLibm.Sin((System.Math.PI * u_763)) * 0.32) * Min(1D, ToNum(stm_619))))).S("\"/>");
i_761++;
}
}
}
if (GtN(wet_620, 0.02)) {
V src_766 = default;
src_766 = InvokeC(Arr(GetC(W_624, "sideL", ref _ic639[293]), GetC(W_624, "sideR", ref _ic639[294]), M_627, GetC(W_624, "belly", ref _ic639[295]), (Truthy(Call(ok_625, V.Undef, GetC(W_624, "earL", ref _ic639[297]))) ? GetC(W_624, "earL", ref _ic639[296]) : V.Null)), "filter", ref _mc661[64], ok_625);
InvokeC(src_766, "forEach", ref _mc661[65], Fn((V _arrowThis775, int _argc767, V p_773, V i_774, V _a771, V _a772, V[] _rest768) => {
double u_776 = 0;
V y_777 = default;
u_776 = (((T_626 / 0.95) + (ToNum(i_774) * 0.29)) % 1D);
y_777 = Add(Add(GetI(p_773, 1), ((V)(2D))), ((V)((u_776 * 13D))));
if (Truthy((on_617 is var _t778 && !Truthy(_t778) ? _t778 : (GtN(y_777, Y_635) ? V.True : V.False)))) {
return default;
}
h_634.S("<path transform=\"translate(").N(H400(ToNum(Add(GetI(p_773, 0), ((V)(((NumTruthy((ToNum(i_774) % 2D)) ? 1D : (-1D)) * 1.2))))))).S(" ").N(H400(ToNum(y_777))).S(") scale(").N(H400((0.9 * Min(1D, ToNum(wet_620))))).S(")\" d=\"M0 -2 Q1.4 0.4 0 1.3 Q-1.4 0.4 0 -2Z\" fill=\"#8fd3ff\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"").N(H400(((1D - u_776) * Min(1D, ToNum(wet_620))))).S("\"/>");
return default;
}, 2, "", true));
}
return ((V)(h_634.Str));
return default;
}, 3, "water", false);
tick_62 = Fn((V _self779, int _argc780, V I_786, V now_787, V dt_788, V _a785, V[] _rest781) => {
MC[] _mc819 = _mc;
IC[] _ic817 = _ic;
V SO_789 = default;
V st_790 = default;
double t_791 = 0;
V FL_792 = default;
V P_793 = default;
double lw_794 = 0;
V tx_795 = default;
V ty_796 = default;
double pv_797 = 0;
double ht_798 = 0;
V hx_799 = default;
double ed_800 = 0;
double ld_801 = 0;
double sd_802 = 0;
double tt_803 = 0;
V fx_804 = default;
V pr_805 = default;
if (_self779.IsNullish) _self779 = GlobalV;
SO_789 = Fn((V _arrowThis813, int _argc806, V n_812, V _a809, V _a810, V _a811, V[] _rest807) => {
IC[] _ic814 = _ic;
return ((GetC(I_786, "key", ref _ic814[298]) is var _t815 && !Truthy(_t815) ? _t815 : GetK(STATES_41, ((V)(JsStrBuf.Begin().V(n_812).S("@").V(GetC(I_786, "key", ref _ic814[299])).End())))) is var _t816 && Truthy(_t816) ? _t816 : GetK(STATES_41, n_812));
}, 1, "", true);
st_790 = Call(SO_789, V.Undef, GetC(GetC(I_786, "cur", ref _ic817[300]), "name", ref _ic817[301]));
t_791 = (ToNum(now_787) - ToNum(GetC(GetC(I_786, "cur", ref _ic817[302]), "t0", ref _ic817[303])));
if (Truthy((GetC(st_790, "dur", ref _ic817[304]) is var _t818 && !Truthy(_t818) ? _t818 : (Ge(((V)(t_791)), GetC(st_790, "dur", ref _ic817[305])) ? V.True : V.False)))) {
Call(setState_48, V.Undef, I_786, (Truthy(GetLen(GetC(I_786, "queue", ref _ic817[308]))) ? InvokeC(GetC(I_786, "queue", ref _ic817[306]), "shift", ref _mc819[66]) : (GetC(st_790, "next", ref _ic817[307]) is var _t820 && Truthy(_t820) ? _t820 : ((V)("idle")))), now_787, (true ? V.True : V.False));
st_790 = Call(SO_789, V.Undef, GetC(GetC(I_786, "cur", ref _ic817[309]), "name", ref _ic817[310]));
t_791 = 0D;
}
FL_792 = (Truthy(GetC(GV("window", ref _ic817[320]), "SquishConfig", ref _ic817[321])) ? InvokeC(GetC(GV("window", ref _ic817[315]), "SquishConfig", ref _ic817[316]), "filter", ref _mc819[67], GetC(I_786, "ak", ref _ic817[311]), (((GetC(I_786, "hfid", ref _ic817[312]) is var _t821 && !Truthy(_t821) ? _t821 : GetC(I_786, "key", ref _ic817[313])) is var _t822 && !Truthy(_t822) ? _t822 : GetK(FIDK_100, GetC(I_786, "key", ref _ic817[314]))) is var _t823 && Truthy(_t823) ? _t823 : FIDGETS_99)) : (((GetC(I_786, "hfid", ref _ic817[317]) is var _t824 && !Truthy(_t824) ? _t824 : GetC(I_786, "key", ref _ic817[318])) is var _t825 && !Truthy(_t825) ? _t825 : GetK(FIDK_100, GetC(I_786, "key", ref _ic817[319]))) is var _t826 && Truthy(_t826) ? _t826 : FIDGETS_99));
if (Truthy((((((SEqS(GetC(GetC(I_786, "cur", ref _ic817[322]), "name", ref _ic817[323]), "idle") ? V.True : V.False) is var _t827 && !Truthy(_t827) ? _t827 : GetC(I_786, "fidgets", ref _ic817[324])) is var _t828 && !Truthy(_t828) ? _t828 : (!(Truthy(GetC(I_786, "press", ref _ic817[325]))) ? V.True : V.False)) is var _t829 && !Truthy(_t829) ? _t829 : (!(Truthy(GetC(I_786, "down", ref _ic817[326]))) ? V.True : V.False)) is var _t830 && !Truthy(_t830) ? _t830 : GetLen(FL_792)))) {
if (!(Truthy(GetC(I_786, "fidAt", ref _ic817[327])))) {
SetC(I_786, "fidAt", Add(now_787, ((V)((Truthy(GetC(I_786, "hfid", ref _ic817[330])) ? (3200D + (ToNum(InvokeC(GV("Math", ref _ic817[328]), "random", ref _mc819[68])) * 3600D)) : (4200D + (ToNum(InvokeC(GV("Math", ref _ic817[329]), "random", ref _mc819[69])) * 4200D)))))), ref _ic817[331]);
} else {
if (Gt(now_787, GetC(I_786, "fidAt", ref _ic817[332]))) {
V f_831 = default;
SetC(I_786, "fidAt", ((V)(0D)), ref _ic817[333]);
f_831 = V.Undef;
do {
f_831 = GetIdx(FL_792, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic817[334]), "random", ref _mc819[70])) * ToNum(GetLen(FL_792)))));
} while ((GtN(GetLen(FL_792), 1D) && SEq(f_831, GetC(I_786, "lastFid", ref _ic817[335]))));
SetC(I_786, "lastFid", f_831, ref _ic817[336]);
Call(setState_48, V.Undef, I_786, f_831, now_787, (true ? V.True : V.False));
st_790 = Call(SO_789, V.Undef, f_831);
t_791 = 0D;
}
}
} else {
if (!SEqS(GetC(GetC(I_786, "cur", ref _ic817[337]), "name", ref _ic817[338]), "idle")) {
SetC(I_786, "fidAt", ((V)(0D)), ref _ic817[339]);
}
}
if (Truthy(GetC(st_790, "emit", ref _ic817[340]))) {
double tl_832 = 0;
tl_832 = (Truthy(GetC(st_790, "loop", ref _ic817[342])) ? (t_791 % ToNum(GetC(st_790, "loop", ref _ic817[341]))) : t_791);
InvokeC(GetC(st_790, "emit", ref _ic817[345]), "forEach", ref _mc819[71], Fn((V _arrowThis841, int _argc833, V m_839, V i_840, V _a837, V _a838, V[] _rest834) => {
IC[] _ic842 = _ic;
if (((Ge(((V)(tl_832)), GetI(m_839, 0)) && Le(((V)(tl_832)), GetI(m_839, 1))) && Ge(((V)((ToNum(now_787) - ToNum((GetK(GetC(I_786, "emL", ref _ic842[343]), i_840) is var _t843 && Truthy(_t843) ? _t843 : ((V)(0D))))))), GetI(m_839, 2)))) {
SetK(GetC(I_786, "emL", ref _ic842[344]), i_840, now_787);
Call(emit_54, V.Undef, I_786, GetI(m_839, 3), GetI(m_839, 4), GetI(m_839, 5));
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(st_790, "ev", ref _ic817[346]))) {
double c_844 = 0;
double tl_845 = 0;
c_844 = (Truthy(GetC(st_790, "loop", ref _ic817[348])) ? System.Math.Floor((t_791 / ToNum(GetC(st_790, "loop", ref _ic817[347])))) : 0D);
tl_845 = (Truthy(GetC(st_790, "loop", ref _ic817[350])) ? (t_791 % ToNum(GetC(st_790, "loop", ref _ic817[349]))) : t_791);
if (!SEqN(GetC(I_786, "evC", ref _ic817[351]), c_844)) {
SetC(I_786, "evC", ((V)(c_844)), ref _ic817[352]);
SetC(I_786, "evF", NewObj(0).V, ref _ic817[353]);
}
InvokeC(GetC(st_790, "ev", ref _ic817[356]), "forEach", ref _mc819[72], Fn((V _arrowThis854, int _argc846, V e_852, V i_853, V _a850, V _a851, V[] _rest847) => {
IC[] _ic855 = _ic;
if ((Ge(((V)(tl_845)), GetI(e_852, 0)) && !(Truthy(GetK(GetC(I_786, "evF", ref _ic855[354]), i_853))))) {
SetK(GetC(I_786, "evF", ref _ic855[355]), i_853, ((V)(1D)));
Call(fire_49, V.Undef, I_786, e_852, now_787);
}
return default;
}, 2, "", true));
}
P_793 = Call(poseAt_46, V.Undef, GetC(GetC(I_786, "cur", ref _ic817[357]), "name", ref _ic817[358]), ((V)(t_791)), GetC(I_786, "key", ref _ic817[359]));
if (Truthy(GetC(I_786, "prev", ref _ic817[360]))) {
V w_856 = default;
w_856 = InvokeC(EZ_18, "io", ref _mc819[73], ((V)(H396(((ToNum(now_787) - ToNum(GetC(I_786, "bt0", ref _ic817[361]))) / ToNum(GetC(I_786, "bd", ref _ic817[362]))), 0D, 1D))));
if (GeN(w_856, 1D)) {
SetC(I_786, "prev", V.Null, ref _ic817[363]);
} else {
V Q_857 = default;
Q_857 = (GetC(GetC(I_786, "prev", ref _ic817[364]), "frozen", ref _ic817[365]) is var _t858 && Truthy(_t858) ? _t858 : Call(poseAt_46, V.Undef, GetC(GetC(I_786, "prev", ref _ic817[366]), "name", ref _ic817[367]), ((V)((ToNum(now_787) - ToNum(GetC(GetC(I_786, "prev", ref _ic817[368]), "t0", ref _ic817[369]))))), GetC(I_786, "key", ref _ic817[370])));
{
foreach (V _k859 in ForInKeys(P_793)) {
V k_860 = default;
k_860 = _k859;
if (SEqS(k_860, "spin")) {
double d_861 = 0;
d_861 = (ToNum(GetC(P_793, "spin", ref _ic817[371])) - ToNum(GetC(Q_857, "spin", ref _ic817[372])));
d_861 = ((((d_861 % 360D) + 540D) % 360D) - 180D);
SetC(P_793, "spin", Add(GetC(Q_857, "spin", ref _ic817[373]), ((V)((d_861 * ToNum(w_856))))), ref _ic817[374]);
} else {
SetK(P_793, k_860, Call(lerp_15, V.Undef, (GetK(Q_857, k_860).IsNullish ? GetK(P_793, k_860) : GetK(Q_857, k_860)), GetK(P_793, k_860), w_856));
}
}
}
}
}
if (Truthy(GetC(I_786, "ext", ref _ic817[375]))) {
{
foreach (V _k862 in ForInKeys(GetC(I_786, "ext", ref _ic817[376]))) {
V k_863 = default;
k_863 = _k862;
SetK(P_793, k_863, Add((GetK(P_793, k_863) is var _t864 && Truthy(_t864) ? _t864 : ((V)(0D))), GetK(GetC(I_786, "ext", ref _ic817[377]), k_863)));
}
}
}
SetC(I_786, "lastP", Object_assign(NewObj(0).V, P_793), ref _ic817[378]);
InvokeC(GetC(I_786, "flw", ref _ic817[380]), "step", ref _mc819[74], ((V)((Truthy(GetC(st_790, "look", ref _ic817[379])) ? 1D : 0D))), dt_788);
lw_794 = H396(ToNum(GetC(GetC(I_786, "flw", ref _ic817[381]), "v", ref _ic817[382])), 0D, 1D);
tx_795 = ((V)(0D));
ty_796 = ((V)(0D));
if (Truthy(GetC(I_786, "ptr", ref _ic817[383]))) {
tx_795 = GetC(GetC(I_786, "ptr", ref _ic817[384]), "x", ref _ic817[385]);
ty_796 = GetC(GetC(I_786, "ptr", ref _ic817[386]), "y", ref _ic817[387]);
} else {
if (Gt(now_787, GetC(I_786, "glAt", ref _ic817[388]))) {
V g_865 = default;
g_865 = (LtN(InvokeC(GV("Math", ref _ic817[391]), "random", ref _mc819[77]), 0.3) ? Arr(((V)(0D)), ((V)(0D))) : Arr(((V)((((ToNum(InvokeC(GV("Math", ref _ic817[389]), "random", ref _mc819[75])) * 2D) - 1D) * 0.9))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic817[390]), "random", ref _mc819[76])) - 0.5) * 0.7)))));
if (((System.Math.Abs((ToNum(GetI(g_865, 0)) - ToNum(GetI(GetC(I_786, "gl", ref _ic817[392]), 0)))) > 0.9) && ((ToNum(now_787) - ToNum(GetC(I_786, "blinkT", ref _ic817[393]))) > 800D))) {
SetC(I_786, "blinkT", Add(now_787, ((V)(60D))), ref _ic817[394]);
SetC(I_786, "dbl", (false ? V.True : V.False), ref _ic817[395]);
}
SetC(I_786, "gl", g_865, ref _ic817[396]);
SetC(I_786, "glAt", Add(Add(now_787, ((V)(1400D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic817[397]), "random", ref _mc819[78])) * 2600D)))), ref _ic817[398]);
}
tx_795 = GetI(GetC(I_786, "gl", ref _ic817[399]), 0);
ty_796 = GetI(GetC(I_786, "gl", ref _ic817[400]), 1);
}
InvokeC(GetC(I_786, "fex", ref _ic817[401]), "step", ref _mc819[79], tx_795, dt_788);
InvokeC(GetC(I_786, "fey", ref _ic817[402]), "step", ref _mc819[80], ty_796, dt_788);
InvokeC(GetC(I_786, "fhx", ref _ic817[403]), "step", ref _mc819[81], tx_795, dt_788);
InvokeC(GetC(I_786, "fhy", ref _ic817[404]), "step", ref _mc819[82], ty_796, dt_788);
if (Truthy(InvokeC(HYAW_44, "has", ref _mc819[83], GetC(I_786, "key", ref _ic817[405])))) {
OpSetC(P_793, "hyaw", 0, ((V)(((ToNum(GetC(GetC(I_786, "fhx", ref _ic817[406]), "v", ref _ic817[407])) * 0.62) * lw_794))), ref _ic817[408]);
OpSetC(P_793, "turn", 0, ((V)(((ToNum(GetC(GetC(I_786, "fhx", ref _ic817[409]), "v", ref _ic817[410])) * 0.06) * lw_794))), ref _ic817[411]);
} else {
OpSetC(P_793, "turn", 0, ((V)(((ToNum(GetC(GetC(I_786, "fhx", ref _ic817[412]), "v", ref _ic817[413])) * 0.6) * lw_794))), ref _ic817[414]);
}
OpSetC(P_793, "lx", 0, ((V)((ToNum(GetC(GetC(I_786, "fex", ref _ic817[415]), "v", ref _ic817[416])) * lw_794))), ref _ic817[417]);
OpSetC(P_793, "ly", 0, ((V)((ToNum(GetC(GetC(I_786, "fey", ref _ic817[418]), "v", ref _ic817[419])) * lw_794))), ref _ic817[420]);
OpSetC(P_793, "pitch", 1, ((V)(((ToNum(GetC(GetC(I_786, "fhy", ref _ic817[421]), "v", ref _ic817[422])) * 0.35) * lw_794))), ref _ic817[423]);
OpSetC(P_793, "htilt", 0, ((V)(((ToNum(GetC(GetC(I_786, "fhx", ref _ic817[424]), "v", ref _ic817[425])) * 2.5) * lw_794))), ref _ic817[426]);
if (Gt(now_787, GetC(I_786, "blinkAt", ref _ic817[427]))) {
SetC(I_786, "blinkT", now_787, ref _ic817[428]);
SetC(I_786, "dbl", (LtN(InvokeC(GV("Math", ref _ic817[429]), "random", ref _mc819[84]), 0.2) ? V.True : V.False), ref _ic817[430]);
SetC(I_786, "blinkAt", Add(Add(now_787, ((V)(2200D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic817[431]), "random", ref _mc819[85])) * 3200D)))), ref _ic817[432]);
}
if (!(Truthy(GetC(st_790, "noBlink", ref _ic817[433])))) {
V b_866 = default;
b_866 = Call(blinkC_61, V.Undef, ((V)((ToNum(now_787) - ToNum(GetC(I_786, "blinkT", ref _ic817[434]))))));
if (Truthy(GetC(I_786, "dbl", ref _ic817[435]))) {
b_866 = ((V)(Max(ToNum(b_866), ToNum(Call(blinkC_61, V.Undef, ((V)(((ToNum(now_787) - ToNum(GetC(I_786, "blinkT", ref _ic817[436]))) - 260D))))))));
}
SetC(P_793, "close", ((V)(Max(ToNum(GetC(P_793, "close", ref _ic817[437])), ToNum(b_866)))), ref _ic817[438]);
}
SetC(GetC(I_786, "fp", ref _ic817[440]), "w", ((V)((Truthy(GetC(I_786, "press", ref _ic817[439])) ? 14D : 28D))), ref _ic817[441]);
InvokeC(GetC(I_786, "fp", ref _ic817[443]), "step", ref _mc819[86], ((V)((Truthy(GetC(I_786, "press", ref _ic817[442])) ? 1D : 0D))), dt_788);
pv_797 = H396(ToNum(GetC(GetC(I_786, "fp", ref _ic817[444]), "v", ref _ic817[445])), 0D, 1.05);
ht_798 = (Truthy(GetC(I_786, "press", ref _ic817[447])) ? (ToNum(now_787) - ToNum(GetC(I_786, "pressT", ref _ic817[446]))) : 0D);
if ((pv_797 > 0.001)) {
V PR_867 = default;
OpSetC(P_793, "sq", 0, ((V)((pv_797 * (0.34 + (0.06 * H396((ht_798 / 2000D), 0D, 1D)))))), ref _ic817[448]);
SetC(P_793, "hap", ((V)(Max(ToNum(GetC(P_793, "hap", ref _ic817[449])), (pv_797 * 0.85)))), ref _ic817[450]);
OpSetC(P_793, "armL", 0, ((V)((pv_797 * 22D))), ref _ic817[451]);
OpSetC(P_793, "armR", 0, ((V)((pv_797 * 22D))), ref _ic817[452]);
OpSetC(P_793, "earL", 0, ((V)((pv_797 * 14D))), ref _ic817[453]);
OpSetC(P_793, "earR", 0, ((V)((pv_797 * 14D))), ref _ic817[454]);
SetC(P_793, "blush", ((V)(Max(ToNum(GetC(P_793, "blush", ref _ic817[455])), (pv_797 * H396(((ht_798 - 400D) / 900D), 0D, 1D))))), ref _ic817[456]);
if ((ht_798 > 1300D)) {
OpSetC(P_793, "x", 0, ((V)(((FdLibm.Sin((ToNum(now_787) / 24D)) * 0.22) * pv_797))), ref _ic817[457]);
}
PR_867 = (GetC(I_786, "key", ref _ic817[458]) is var _t868 && !Truthy(_t868) ? _t868 : GetK(PRESS_101, GetC(I_786, "key", ref _ic817[459])));
if (Truthy(PR_867)) {
{
foreach (V _k869 in ForInKeys(PR_867)) {
V k_870 = default;
k_870 = _k869;
OpSetK(P_793, k_870, 0, ((V)((pv_797 * ToNum(GetK(PR_867, k_870))))));
}
}
}
}
SetC(I_786, "dent", V.Null, ref _ic817[460]);
SetC(I_786, "shots", InvokeC(GetC(I_786, "shots", ref _ic817[471]), "filter", ref _mc819[87], Fn((V _arrowThis878, int _argc871, V s_877, V _a874, V _a875, V _a876, V[] _rest872) => {
IC[] _ic880 = _ic;
double u_879 = 0;
u_879 = (ToNum(now_787) - ToNum(GetC(s_877, "t0", ref _ic880[461])));
if (Gt(((V)(u_879)), GetC(GetC(s_877, "S", ref _ic880[462]), "dur", ref _ic880[463]))) {
return (false ? V.True : V.False);
}
{
foreach (V _k881 in ForInKeys(GetC(GetC(s_877, "S", ref _ic880[464]), "k", ref _ic880[465]))) {
V k_882 = default;
k_882 = _k881;
V v_883 = default;
v_883 = Call(kv_19, V.Undef, GetK(GetC(GetC(s_877, "S", ref _ic880[466]), "k", ref _ic880[467]), k_882), ((V)(u_879)));
if (SEqS(k_882, "dent")) {
SetC(I_786, "dent", Lit(ref _sh[11], _ln[11], GetC(s_877, "x", ref _ic880[468]), GetC(s_877, "y", ref _ic880[469]), v_883), ref _ic880[470]);
} else {
OpSetK(P_793, k_882, 0, v_883);
}
}
}
return (true ? V.True : V.False);
return default;
}, 1, "", true)), ref _ic817[472]);
if (Truthy(GetC(I_786, "spinTw", ref _ic817[473]))) {
double u_884 = 0;
u_884 = H396(((ToNum(now_787) - ToNum(GetC(GetC(I_786, "spinTw", ref _ic817[474]), "t0", ref _ic817[475]))) / ToNum(GetC(GetC(I_786, "spinTw", ref _ic817[476]), "d", ref _ic817[477]))), 0D, 1D);
SetC(I_786, "spinOff", Call(lerp_15, V.Undef, GetC(GetC(I_786, "spinTw", ref _ic817[482]), "from", ref _ic817[483]), GetC(GetC(I_786, "spinTw", ref _ic817[484]), "to", ref _ic817[485]), InvokeC(EZ_18, "bk", ref _mc819[89], ((V)(u_884)))), ref _ic817[486]);
if ((u_884 >= 1D)) {
SetC(I_786, "spinOff", ((V)((ToNum(GetC(GetC(I_786, "spinTw", ref _ic817[487]), "to", ref _ic817[488])) % 360D))), ref _ic817[489]);
SetC(I_786, "spinTw", V.Null, ref _ic817[490]);
}
}
OpSetC(P_793, "spin", 0, GetC(I_786, "spinOff", ref _ic817[491]), ref _ic817[492]);
InvokeC(GetC(I_786, "fs", ref _ic817[494]), "step", ref _mc819[90], GetC(P_793, "sq", ref _ic817[493]), dt_788);
SetC(I_786, "hs", ((V)(H396(((ToNum(GetC(GetC(I_786, "fs", ref _ic817[495]), "v", ref _ic817[496])) - ToNum(GetC(P_793, "sq", ref _ic817[497]))) * 0.55), (-0.12), 0.12))), ref _ic817[498]);
hx_799 = Add(Add(Add(GetC(P_793, "x", ref _ic817[499]), GetC(P_793, "lean", ref _ic817[500])), ((V)((ToNum(GetC(P_793, "tilt", ref _ic817[501])) * 0.9)))), ((V)((ToNum(GetC(P_793, "htilt", ref _ic817[502])) * 0.4))));
InvokeC(GetC(I_786, "fx", ref _ic817[503]), "step", ref _mc819[91], hx_799, dt_788);
ed_800 = H396((ToNum(GetC(GetC(I_786, "fx", ref _ic817[504]), "v", ref _ic817[505])) - ToNum(hx_799)), (-8D), 8D);
InvokeC(GetC(I_786, "fl", ref _ic817[507]), "step", ref _mc819[92], GetC(P_793, "lift", ref _ic817[506]), dt_788);
ld_801 = H396((ToNum(GetC(GetC(I_786, "fl", ref _ic817[508]), "v", ref _ic817[509])) - ToNum(GetC(P_793, "lift", ref _ic817[510]))), (-10D), 10D);
SetC(I_786, "ld", ((V)(ld_801)), ref _ic817[511]);
if (!GetC(I_786, "lastSpin", ref _ic817[512]).IsNullish) {
double dd_885 = 0;
dd_885 = (ToNum(GetC(P_793, "spin", ref _ic817[513])) - ToNum(GetC(I_786, "lastSpin", ref _ic817[514])));
if ((System.Math.Abs(dd_885) > 180D)) {
OpSetC(GetC(I_786, "fsp", ref _ic817[515]), "v", 0, ((V)((Round((dd_885 / 360D)) * 360D))), ref _ic817[516]);
}
}
SetC(I_786, "lastSpin", GetC(P_793, "spin", ref _ic817[517]), ref _ic817[518]);
InvokeC(GetC(I_786, "fsp", ref _ic817[520]), "step", ref _mc819[93], GetC(P_793, "spin", ref _ic817[519]), dt_788);
sd_802 = H396((ToNum(GetC(GetC(I_786, "fsp", ref _ic817[521]), "v", ref _ic817[522])) - ToNum(GetC(P_793, "spin", ref _ic817[523]))), (-40D), 40D);
if (Truthy(GetC(st_790, "whip", ref _ic817[524]))) {
V SB_886 = default;
SB_886 = GetC(I_786, "spb", ref _ic817[525]);
if (Truthy(SB_886)) {
SetC(GetC(SB_886, "f", ref _ic817[527]), "v", GetC(P_793, "spin", ref _ic817[526]), ref _ic817[528]);
SetC(GetC(SB_886, "f", ref _ic817[529]), "d", ((V)(0D)), ref _ic817[530]);
SetC(SB_886, "last", GetC(P_793, "spin", ref _ic817[531]), ref _ic817[532]);
SetC(GetC(SB_886, "w", ref _ic817[533]), "v", ((V)(0D)), ref _ic817[534]);
SetC(GetC(SB_886, "w", ref _ic817[535]), "d", ((V)(0D)), ref _ic817[536]);
SetC(GetC(SB_886, "wl", ref _ic817[537]), "v", ((V)(0D)), ref _ic817[538]);
SetC(GetC(SB_886, "wl", ref _ic817[539]), "d", ((V)(0D)), ref _ic817[540]);
}
SetC(I_786, "spTw", ((V)(0D)), ref _ic817[541]);
SetC(I_786, "spF", ((V)(0D)), ref _ic817[542]);
} else {
V SB_887 = default;
double dd_888 = 0;
double tw_889 = 0;
double om_890 = 0;
double f_891 = 0;
SB_887 = (GetC(I_786, "spb", ref _ic817[543]) is var _t892 && Truthy(_t892) ? _t892 : SetC(I_786, "spb", Lit(ref _sh[12], _ln[12], New(Fol_20, GetC(P_793, "spin", ref _ic817[544]), ((V)(7.5)), ((V)(0.42))), New(Fol_20, ((V)(0D)), ((V)(10D)), ((V)(0.75))), New(Fol_20, ((V)(0D)), ((V)(6D)), ((V)(0.55))), GetC(P_793, "spin", ref _ic817[545])), ref _ic817[546]));
dd_888 = (ToNum(GetC(P_793, "spin", ref _ic817[547])) - ToNum(GetC(SB_887, "last", ref _ic817[548])));
if ((System.Math.Abs(dd_888) > 180D)) {
double k_893 = 0;
k_893 = (Round((dd_888 / 360D)) * 360D);
OpSetC(GetC(SB_887, "f", ref _ic817[549]), "v", 0, ((V)(k_893)), ref _ic817[550]);
dd_888 = (dd_888 - k_893);
}
SetC(SB_887, "last", GetC(P_793, "spin", ref _ic817[551]), ref _ic817[552]);
InvokeC(GetC(SB_887, "f", ref _ic817[554]), "step", ref _mc819[94], GetC(P_793, "spin", ref _ic817[553]), dt_788);
tw_889 = H396((ToNum(GetC(GetC(SB_887, "f", ref _ic817[555]), "v", ref _ic817[556])) - ToNum(GetC(P_793, "spin", ref _ic817[557]))), (-40D), 40D);
om_890 = (GtN(dt_788, 0.002) ? (System.Math.Abs(dd_888) / ToNum(dt_788)) : 0D);
InvokeC(GetC(SB_887, "w", ref _ic817[558]), "step", ref _mc819[95], ((V)(H396((om_890 / 540D), 0D, 1D))), dt_788);
f_891 = H396(ToNum(GetC(GetC(SB_887, "w", ref _ic817[559]), "v", ref _ic817[560])), 0D, 1D);
InvokeC(GetC(SB_887, "wl", ref _ic817[561]), "step", ref _mc819[96], ((V)(f_891)), dt_788);
SetC(I_786, "spTw", ((V)(((tw_889 * 0.9) * D2R_11))), ref _ic817[562]);
SetC(I_786, "spF", ((V)(f_891)), ref _ic817[563]);
if (!(Truthy(GetC(I_786, "generic", ref _ic817[564])))) {
SetC(P_793, "twist", Add((GetC(P_793, "twist", ref _ic817[565]) is var _t894 && Truthy(_t894) ? _t894 : ((V)(0D))), ((V)(((tw_889 * 0.9) / 40D)))), ref _ic817[566]);
}
OpSetC(P_793, "sq", 0, ((V)((((-0.045) * f_891) + H396(((ToNum(GetC(GetC(SB_887, "wl", ref _ic817[567]), "v", ref _ic817[568])) - f_891) * 0.14), (-0.03), 0.05)))), ref _ic817[569]);
OpSetC(P_793, "lift", 0, ((V)((1.5 * f_891))), ref _ic817[570]);
OpSetC(P_793, "armL", 0, ((V)((18D * f_891))), ref _ic817[571]);
OpSetC(P_793, "armR", 0, ((V)((18D * f_891))), ref _ic817[572]);
}
SetC(I_786, "ed", ((V)(ed_800)), ref _ic817[573]);
OpSetC(P_793, "earL", 0, ((V)(H396((((-ed_800) * 2D) - (ld_801 * 1.3)), (-22D), 22D))), ref _ic817[574]);
OpSetC(P_793, "earR", 0, ((V)(H396(((ed_800 * 2D) - (ld_801 * 1.3)), (-22D), 22D))), ref _ic817[575]);
OpSetC(P_793, "wag", 0, ((V)(H396(((sd_802 * 0.5) - (ed_800 * 3D)), (-30D), 30D))), ref _ic817[576]);
if (Truthy(InvokeC(SOFT_45, "has", ref _mc819[97], GetC(I_786, "key", ref _ic817[577])))) {
V J_895 = default;
V g_896 = default;
V tx_897 = default;
V ty_898 = default;
V M_899 = default;
V lx_900 = default;
double yw_901 = 0;
double spd_902 = 0;
V sg_903 = default;
J_895 = (GetC(I_786, "jel", ref _ic817[578]) is var _t904 && Truthy(_t904) ? _t904 : SetC(I_786, "jel", Lit(ref _sh[13], _ln[13], New(Fol_20, ((V)(0D)), ((V)(7D)), ((V)(0.3))), New(Fol_20, ((V)(0D)), ((V)(8D)), ((V)(0.36)))), ref _ic817[579]));
g_896 = (GetC(st_790, "soft", ref _ic817[580]) is var _t905 && Truthy(_t905) ? _t905 : ((V)(1D)));
tx_897 = Add(Add(Add(Add(GetC(P_793, "x", ref _ic817[581]), ((V)((ToNum(GetC(P_793, "tilt", ref _ic817[582])) * 0.9)))), ((V)((ToNum(GetC(P_793, "turn", ref _ic817[583])) * 5D)))), ((V)((ToNum(GetC(P_793, "bend", ref _ic817[584])) * 0.3)))), GetC(P_793, "lean", ref _ic817[585]));
ty_898 = GetC(P_793, "lift", ref _ic817[586]);
OpSetC(P_793, "bend", 0, ((V)(H396((((ToNum(GetC(GetC(J_895, "x", ref _ic817[587]), "v", ref _ic817[588])) - ToNum(tx_897)) * 2.6) * ToNum(g_896)), (-16D), 16D))), ref _ic817[589]);
OpSetC(P_793, "sq", 0, ((V)(H396((((ToNum(GetC(GetC(J_895, "y", ref _ic817[590]), "v", ref _ic817[591])) - ToNum(ty_898)) * 0.008) * ToNum(g_896)), (-0.06), 0.06))), ref _ic817[592]);
M_899 = (GetC(I_786, "mot", ref _ic817[593]) is var _t906 && Truthy(_t906) ? _t906 : SetC(I_786, "mot", Lit(ref _sh[14], _ln[14], V.Null, ((V)(0D)), ((V)(0D)), New(Fol_20, ((V)(0D)), ((V)(15D)), ((V)(1D))), New(Fol_20, ((V)(0D)), ((V)(15D)), ((V)(1D)))), ref _ic817[594]));
lx_900 = Add(Add(Add(GetC(P_793, "x", ref _ic817[595]), ((V)((ToNum(GetC(P_793, "tilt", ref _ic817[596])) * 0.9)))), GetC(P_793, "lean", ref _ic817[597])), ((V)((ToNum(GetC(P_793, "bend", ref _ic817[598])) * 0.35))));
yw_901 = (ToNum(Add(Add(GetC(P_793, "turn", ref _ic817[599]), GetC(P_793, "hyaw", ref _ic817[600])), GetC(P_793, "twist", ref _ic817[601]))) * 40D);
if ((!GetC(M_899, "lx", ref _ic817[602]).IsNullish && GtN(dt_788, 0.002))) {
InvokeC(GetC(M_899, "vx", ref _ic817[605]), "step", ref _mc819[98], ((V)((((ToNum(lx_900) - ToNum(GetC(M_899, "lx", ref _ic817[603]))) / ToNum(dt_788)) + ((((yw_901 - ToNum(GetC(M_899, "yw", ref _ic817[604]))) * D2R_11) / ToNum(dt_788)) * 4D)))), dt_788);
InvokeC(GetC(M_899, "vy", ref _ic817[608]), "step", ref _mc819[99], ((V)((((-(ToNum(GetC(P_793, "lift", ref _ic817[606])) - ToNum(GetC(M_899, "ly", ref _ic817[607])))) / ToNum(dt_788)) * 0.45))), dt_788);
}
SetC(M_899, "lx", lx_900, ref _ic817[609]);
SetC(M_899, "ly", GetC(P_793, "lift", ref _ic817[610]), ref _ic817[611]);
SetC(M_899, "yw", ((V)(yw_901)), ref _ic817[612]);
spd_902 = Hypot(ToNum(GetC(GetC(M_899, "vx", ref _ic817[613]), "v", ref _ic817[614])), ToNum(GetC(GetC(M_899, "vy", ref _ic817[615]), "v", ref _ic817[616])));
sg_903 = (!GetC(st_790, "stretch", ref _ic817[618]).IsNullish ? GetC(st_790, "stretch", ref _ic817[617]) : ((V)(1D)));
SetC(I_786, "ms", ((spd_902 > 2D) ? Lit(ref _sh[15], _ln[15], ((V)(H396(((spd_902 * 0.0034) * ToNum(sg_903)), 0D, (0.26 * Max(1D, (ToNum(sg_903) * 0.8)))))), ((V)((ToNum(GetC(GetC(M_899, "vx", ref _ic817[619]), "v", ref _ic817[620])) / spd_902))), ((V)((ToNum(GetC(GetC(M_899, "vy", ref _ic817[621]), "v", ref _ic817[622])) / spd_902)))) : V.Null), ref _ic817[623]);
} else {
SetC(I_786, "ms", V.Null, ref _ic817[624]);
}
if (Truthy((GetC(P_793, "sk", ref _ic817[625]) is var _t907 && Truthy(_t907) ? _t907 : GetC(P_793, "dv", ref _ic817[626])))) {
OpSetC(P_793, "lift", 1, Add((GetC(P_793, "sk", ref _ic817[627]) is var _t908 && Truthy(_t908) ? _t908 : ((V)(0D))), ((V)((ToNum((GetC(P_793, "dv", ref _ic817[628]) is var _t909 && Truthy(_t909) ? _t909 : ((V)(0D)))) * 30D)))), ref _ic817[629]);
}
SetC(I_786, "propZ", GetC(st_790, "propZ", ref _ic817[630]), ref _ic817[631]);
if (Truthy(GetC(I_786, "generic", ref _ic817[632]))) {
if (!(Truthy(GetC(I_786, "ready", ref _ic817[633])))) {
return default;
}
InvokeC(I_786, "render", ref _mc819[100], I_786, P_793, now_787);
} else {
Call(render_65, V.Undef, I_786, P_793, now_787);
}
if (Truthy(GetC(I_786, "olDirty", ref _ic817[634]))) {
Call(outline_94, V.Undef, I_786);
}
if (Truthy(GetC(I_786, "olEls", ref _ic817[635]))) {
Call(outlineTick_95, V.Undef, I_786);
}
tt_803 = (ToNum(now_787) - ToNum(GetC(GetC(I_786, "cur", ref _ic817[636]), "t0", ref _ic817[637])));
fx_804 = (GetC(st_790, "fx", ref _ic817[638]) is var _t910 && Truthy(_t910) ? _t910 : GetK(FX_64, GetC(GetC(I_786, "cur", ref _ic817[639]), "name", ref _ic817[640])));
pr_805 = (Truthy(GetC(st_790, "prop", ref _ic817[642])) ? InvokeC(st_790, "prop", ref _mc819[101], I_786, ((V)(tt_803))) : (Truthy(GetC(I_786, "propFn", ref _ic817[641])) ? InvokeC(I_786, "propFn", ref _mc819[102], I_786, now_787) : ((V)(""))));
if (Truthy((pr_805 is var _t911 && Truthy(_t911) ? _t911 : GetC(I_786, "propOn", ref _ic817[643])))) {
SetC(GetC(GetC(I_786, "pg", ref _ic817[644]), "prop", ref _ic817[645]), "innerHTML", pr_805, ref _ic817[646]);
SetC(I_786, "propOn", (!(!(Truthy(pr_805))) ? V.True : V.False), ref _ic817[647]);
}
SetC(GetC(I_786, "fxG", ref _ic817[648]), "innerHTML", Add(Add(Add(Add(Call(drawParts_55, V.Undef, I_786, dt_788), (Truthy(fx_804) ? Call(fx_804, V.Undef, I_786, ((V)(tt_803))) : ((V)("")))), Call(water_60, V.Undef, I_786, P_793, now_787)), Call(dustBath_59, V.Undef, I_786, P_793, now_787)), Call(whipFx_63, V.Undef, I_786, P_793)), ref _ic817[649]);
return default;
}, 3, "tick", false);
whipFx_63 = Fn((V _self912, int _argc913, V I_919, V P_920, V _a917, V _a918, V[] _rest914) => {
MC[] _mc932 = _mc;
IC[] _ic923 = _ic;
double s_921 = 0;
V R_922 = default;
if (_self912.IsNullish) _self912 = GlobalV;
s_921 = H396(ToNum((((V)(ToNum(GetC(P_920, "sblur", ref _ic923[650])))) is var _t924 && Truthy(_t924) ? _t924 : ((V)(0D)))), 0D, 1.5);
R_922 = (GetC(I_919, "root", ref _ic923[651]) is var _t925 && Truthy(_t925) ? _t925 : GetC(I_919, "art", ref _ic923[652]));
if (!(Truthy(R_922))) {
return ((V)(""));
}
if (((s_921 > 0.02) && !(Truthy(GetC(I_919, "mbW", ref _ic923[653]))))) {
V svg_926 = default;
V NS_927 = default;
V df_928 = default;
V f_929 = default;
V b_930 = default;
V W_931 = default;
svg_926 = GetC(R_922, "ownerSVGElement", ref _ic923[654]);
NS_927 = ((V)("http://www.w3.org/2000/svg"));
df_928 = (InvokeC(svg_926, "querySelector", ref _mc932[103], ((V)("defs"))) is var _t933 && Truthy(_t933) ? _t933 : InvokeC(svg_926, "insertBefore", ref _mc932[105], InvokeC(GV("document", ref _ic923[655]), "createElementNS", ref _mc932[104], NS_927, ((V)("defs"))), GetC(svg_926, "firstChild", ref _ic923[656])));
f_929 = InvokeC(GV("document", ref _ic923[657]), "createElementNS", ref _mc932[106], NS_927, ((V)("filter")));
b_930 = InvokeC(GV("document", ref _ic923[658]), "createElementNS", ref _mc932[107], NS_927, ((V)("feGaussianBlur")));
W_931 = InvokeC(GV("document", ref _ic923[659]), "createElementNS", ref _mc932[108], NS_927, ((V)("g")));
InvokeC(f_929, "setAttribute", ref _mc932[109], ((V)("id")), ((V)(JsStrBuf.Begin().S("mbl").V(GetC(I_919, "u", ref _ic923[660])).End())));
InvokeC(f_929, "setAttribute", ref _mc932[110], ((V)("x")), ((V)("-40%")));
InvokeC(f_929, "setAttribute", ref _mc932[111], ((V)("y")), ((V)("-10%")));
InvokeC(f_929, "setAttribute", ref _mc932[112], ((V)("width")), ((V)("180%")));
InvokeC(f_929, "setAttribute", ref _mc932[113], ((V)("height")), ((V)("120%")));
InvokeC(b_930, "setAttribute", ref _mc932[114], ((V)("in")), ((V)("SourceGraphic")));
InvokeC(b_930, "setAttribute", ref _mc932[115], ((V)("stdDeviation")), ((V)("0 0")));
InvokeC(f_929, "appendChild", ref _mc932[116], b_930);
InvokeC(df_928, "appendChild", ref _mc932[117], f_929);
InvokeC(GetC(R_922, "parentNode", ref _ic923[661]), "insertBefore", ref _mc932[118], W_931, R_922);
InvokeC(W_931, "appendChild", ref _mc932[119], R_922);
SetC(I_919, "mbW", W_931, ref _ic923[662]);
SetC(I_919, "mbF", b_930, ref _ic923[663]);
}
if (!(Truthy(GetC(I_919, "mbW", ref _ic923[664])))) {
return ((V)(""));
}
if ((s_921 <= 0.02)) {
if (Truthy(GetC(I_919, "mbOn", ref _ic923[665]))) {
InvokeC(GetC(I_919, "mbW", ref _ic923[666]), "removeAttribute", ref _mc932[120], ((V)("filter")));
SetC(I_919, "mbOn", (false ? V.True : V.False), ref _ic923[667]);
}
return ((V)(""));
}
InvokeC(GetC(I_919, "mbF", ref _ic923[668]), "setAttribute", ref _mc932[121], ((V)("stdDeviation")), ((V)(JsStrBuf.Begin().N(H400((s_921 * 3.4))).S(" 0").End())));
if (!(Truthy(GetC(I_919, "mbOn", ref _ic923[669])))) {
InvokeC(GetC(I_919, "mbW", ref _ic923[671]), "setAttribute", ref _mc932[122], ((V)("filter")), ((V)(JsStrBuf.Begin().S("url(#mbl").V(GetC(I_919, "u", ref _ic923[670])).S(")").End())));
SetC(I_919, "mbOn", (true ? V.True : V.False), ref _ic923[672]);
}
return ((V)(""));
return default;
}, 2, "whipFx", false);
render_65 = Fn((V _self934, int _argc935, V I_941, V P_942, V now_943, V _a940, V[] _rest936) => {
MC[] _mc1258 = _mc;
IC[] _ic1027 = _ic;
V D_944 = default;
V R_945 = default;
V E_946 = default;
V G_947 = default;
double Hh_948 = 0;
V HX_949 = default;
V HY_950 = default;
V HR_951 = default;
V SR_952 = default;
V HRY_953 = default;
V SRY_954 = default;
double KY_955 = 0;
V NX_956 = default;
V NY_957 = default;
double yb_958 = 0;
double yh_959 = 0;
double ya_960 = 0;
double cya_961 = 0;
double sya_962 = 0;
double ph_963 = 0;
double cyb_964 = 0;
double syb_965 = 0;
double cyh_966 = 0;
double syh_967 = 0;
double cp_968 = 0;
double sp_969 = 0;
double bnd_970 = 0;
double HN_971 = 0;
V MS_972 = default;
V MAx_973 = default;
double MAy_974 = 0;
double sq_975 = 0;
double sy_976 = 0;
double tr_977 = 0;
double ct_978 = 0;
double stt_979 = 0;
V dn_980 = default;
V glob_981 = default;
V hs_982 = default;
double hr_983 = 0;
double chr_984 = 0;
double shr_985 = 0;
double hyo_986 = 0;
V headT_987 = default;
V sz_988 = default;
V sph_989 = default;
V sphZ_990 = default;
V face_991 = default;
V face0_992 = default;
V wrapF_993 = default;
V vis_994 = default;
V zc_995 = default;
double yw_996 = 0;
double hY_997 = 0;
double hw_998 = 0;
double HP_999 = 0;
V hugF_1000 = default;
V byw_1001 = default;
V bywZ_1002 = default;
V set_1003 = default;
double pf_1004 = 0;
V hF_1005 = default;
V skD_1006 = default;
double rd_1007 = 0;
double gr_1008 = 0;
V keys_1009 = default;
V MZ_1010 = default;
V NS0_1011 = default;
double sm_1012 = 0;
V decal_1013 = default;
V CK_1014 = default;
double ox_1015 = 0;
double oy_1016 = 0;
double ws_1017 = 0;
double h_1018 = 0;
double qz_1019 = 0;
double cr_1020 = 0;
double ty_1021 = 0;
double wk_1022 = 0;
V wFold_1023 = default;
double gl_1024 = 0;
V order_1025 = default;
V os_1026 = default;
if (_self934.IsNullish) _self934 = GlobalV;
D_944 = GetC(I_941, "D", ref _ic1027[673]);
R_945 = GetC(I_941, "RG", ref _ic1027[674]);
E_946 = GetC(I_941, "E", ref _ic1027[675]);
G_947 = GetC(D_944, "G", ref _ic1027[676]);
Hh_948 = (ToNum(G_947) - ToNum(GetC(D_944, "top", ref _ic1027[677])));
{ V _t1028 = GetC(D_944, "head", ref _ic1027[678]);
{ V _t1029 = ListOf(_t1028);
{ V _t1030 = GetIdx(_t1029, 0D);
HX_949 = _t1030; }
{ V _t1031 = GetIdx(_t1029, 1D);
HY_950 = _t1031; }
{ V _t1032 = GetIdx(_t1029, 2D);
HR_951 = _t1032; }
} }
SR_952 = Add(HR_951, ((V)(0.5)));
HRY_953 = (GetI(GetC(D_944, "head", ref _ic1027[679]), 3) is var _t1033 && Truthy(_t1033) ? _t1033 : HR_951);
SRY_954 = Add(HRY_953, ((V)(0.5)));
KY_955 = (ToNum(SRY_954) / ToNum(SR_952));
{ V _t1034 = GetC(D_944, "neck", ref _ic1027[680]);
{ V _t1035 = ListOf(_t1034);
{ V _t1036 = GetIdx(_t1035, 0D);
NX_956 = _t1036; }
{ V _t1037 = GetIdx(_t1035, 1D);
NY_957 = _t1037; }
} }
yb_958 = (ToNum(Add(GetC(P_942, "spin", ref _ic1027[681]), ((V)((ToNum(GetC(P_942, "turn", ref _ic1027[682])) * 40D))))) * D2R_11);
yh_959 = (yb_958 + ((ToNum(Add((GetC(P_942, "hyaw", ref _ic1027[683]) is var _t1038 && Truthy(_t1038) ? _t1038 : ((V)(0D))), (GetC(P_942, "twist", ref _ic1027[684]) is var _t1039 && Truthy(_t1039) ? _t1039 : ((V)(0D))))) * 40D) * D2R_11));
ya_960 = (yb_958 + ((ToNum((GetC(P_942, "twist", ref _ic1027[685]) is var _t1040 && Truthy(_t1040) ? _t1040 : ((V)(0D)))) * 24D) * D2R_11));
cya_961 = FdLibm.Cos(ya_960);
sya_962 = FdLibm.Sin(ya_960);
ph_963 = ((ToNum(GetC(P_942, "pitch", ref _ic1027[686])) * 22D) * D2R_11);
cyb_964 = FdLibm.Cos(yb_958);
syb_965 = FdLibm.Sin(yb_958);
cyh_966 = FdLibm.Cos(yh_959);
syh_967 = FdLibm.Sin(yh_959);
cp_968 = FdLibm.Cos(ph_963);
sp_969 = FdLibm.Sin(ph_963);
bnd_970 = (H396(ToNum((GetC(P_942, "bend", ref _ic1027[687]) is var _t1041 && Truthy(_t1041) ? _t1041 : ((V)(0D)))), (-32D), 32D) * D2R_11);
HN_971 = Max(8D, ((ToNum(G_947) - ToNum(GetI(GetC(D_944, "neck", ref _ic1027[688]), 1))) + 2D));
MS_972 = (Truthy((GetC(I_941, "ms", ref _ic1027[690]) is var _t1042 && !Truthy(_t1042) ? _t1042 : (GtN(GetC(GetC(I_941, "ms", ref _ic1027[691]), "s", ref _ic1027[692]), 0.004) ? V.True : V.False))) ? GetC(I_941, "ms", ref _ic1027[689]) : V.Null);
MAx_973 = Add(((V)(50D)), GetC(P_942, "x", ref _ic1027[693]));
MAy_974 = ((ToNum(G_947) - ToNum(GetC(P_942, "lift", ref _ic1027[694]))) - ((ToNum(G_947) - ToNum(GetI(GetC(D_944, "head", ref _ic1027[695]), 1))) * (1D - H396(ToNum(GetC(P_942, "sq", ref _ic1027[696])), (-0.25), 0.45))));
sq_975 = H396(ToNum(GetC(P_942, "sq", ref _ic1027[697])), (-0.25), 0.45);
sy_976 = (1D - sq_975);
tr_977 = (ToNum(GetC(P_942, "tilt", ref _ic1027[698])) * D2R_11);
ct_978 = FdLibm.Cos(tr_977);
stt_979 = FdLibm.Sin(tr_977);
dn_980 = (Truthy((GetC(I_941, "dent", ref _ic1027[700]) is var _t1043 && !Truthy(_t1043) ? _t1043 : (GtN(GetC(GetC(I_941, "dent", ref _ic1027[701]), "a", ref _ic1027[702]), 0.01) ? V.True : V.False))) ? GetC(I_941, "dent", ref _ic1027[699]) : V.Null);
glob_981 = FnTup((V _arrowThis1052, int _argc1044, V x_1050, V y_1051, V _a1048, V _a1049, V[] _rest1045) => {
IC[] _ic1064 = _ic;
double u_1053 = 0;
double kx_1054 = 0;
double X0_1055 = 0;
double h_1056 = 0;
double X_1057 = 0;
double Y_1058 = 0;
V gx_1059 = default;
double gy_1060 = 0;
if (Truthy(dn_980)) {
double ddx_1061 = 0;
double ddy_1062 = 0;
double g_1063 = 0;
ddx_1061 = (ToNum(x_1050) - ToNum(GetC(dn_980, "x", ref _ic1064[703])));
ddy_1062 = (ToNum(y_1051) - ToNum(GetC(dn_980, "y", ref _ic1064[704])));
g_1063 = FdLibm.Exp(((-((ddx_1061 * ddx_1061) + (ddy_1062 * ddy_1062))) / 90D));
if ((g_1063 > 0.01)) {
double vx_1065 = 0;
double vy_1066 = 0;
V L_1067 = default;
vx_1065 = (50D - ToNum(GetC(dn_980, "x", ref _ic1064[705])));
vy_1066 = (60D - ToNum(GetC(dn_980, "y", ref _ic1064[706])));
L_1067 = (((V)(Hypot(vx_1065, vy_1066))) is var _t1068 && Truthy(_t1068) ? _t1068 : ((V)(1D)));
x_1050 = Add(x_1050, ((V)(((((vx_1065 / ToNum(L_1067)) * ToNum(GetC(dn_980, "a", ref _ic1064[707]))) * 4.5) * g_1063))));
y_1051 = Add(y_1051, ((V)(((((vy_1066 / ToNum(L_1067)) * ToNum(GetC(dn_980, "a", ref _ic1064[708]))) * 4.5) * g_1063))));
}
}
u_1053 = H396(((ToNum(G_947) - ToNum(y_1051)) / Hh_948), 0D, 1D);
kx_1054 = (1D + (sq_975 * (0.45 + (((0.6 * 4D) * u_1053) * (1D - u_1053)))));
X0_1055 = (((ToNum(x_1050) - 50D) * kx_1054) + (ToNum(GetC(P_942, "lean", ref _ic1064[709])) * Pow(u_1053, 1.5)));
h_1056 = ((ToNum(G_947) - ToNum(y_1051)) * sy_976);
X_1057 = X0_1055;
Y_1058 = (-h_1056);
if (NumTruthy(bnd_970)) {
double hn_1069 = 0;
double c_1070 = 0;
hn_1069 = (HN_971 * sy_976);
c_1070 = (bnd_970 / hn_1069);
if ((h_1056 <= hn_1069)) {
double a_1071 = 0;
a_1071 = (c_1070 * h_1056);
X_1057 = (((1D - FdLibm.Cos(a_1071)) / c_1070) + (X0_1055 * FdLibm.Cos(a_1071)));
Y_1058 = (-((FdLibm.Sin(a_1071) / c_1070) - (X0_1055 * FdLibm.Sin(a_1071))));
} else {
double dh_1072 = 0;
double cb_1073 = 0;
double sb_1074 = 0;
dh_1072 = (h_1056 - hn_1069);
cb_1073 = FdLibm.Cos(bnd_970);
sb_1074 = FdLibm.Sin(bnd_970);
X_1057 = ((((1D - cb_1073) / c_1070) + (X0_1055 * cb_1073)) + (dh_1072 * sb_1074));
Y_1058 = (-(((sb_1074 / c_1070) - (X0_1055 * sb_1074)) + (dh_1072 * cb_1073)));
}
}
gx_1059 = Add(((V)(((50D + (X_1057 * ct_978)) - (Y_1058 * stt_979)))), GetC(P_942, "x", ref _ic1064[710]));
gy_1060 = (ToNum(Add(Add(G_947, ((V)((X_1057 * stt_979)))), ((V)((Y_1058 * ct_978))))) - ToNum(GetC(P_942, "lift", ref _ic1064[711])));
if (Truthy(MS_972)) {
double w_1075 = 0;
double k_1076 = 0;
double dx_1077 = 0;
double dy_1078 = 0;
double al_1079 = 0;
double pe_1080 = 0;
w_1075 = H394((u_1053 * 1.5));
k_1076 = (1D + (ToNum(GetC(MS_972, "s", ref _ic1064[712])) * w_1075));
dx_1077 = (ToNum(gx_1059) - ToNum(MAx_973));
dy_1078 = (gy_1060 - MAy_974);
al_1079 = (((dx_1077 * ToNum(GetC(MS_972, "c", ref _ic1064[713]))) + (dy_1078 * ToNum(GetC(MS_972, "n", ref _ic1064[714])))) * k_1076);
pe_1080 = ((((-dx_1077) * ToNum(GetC(MS_972, "n", ref _ic1064[715]))) + (dy_1078 * ToNum(GetC(MS_972, "c", ref _ic1064[716])))) / k_1076);
gx_1059 = ((V)((ToNum(Add(MAx_973, ((V)((al_1079 * ToNum(GetC(MS_972, "c", ref _ic1064[717]))))))) - (pe_1080 * ToNum(GetC(MS_972, "n", ref _ic1064[718]))))));
gy_1060 = ((MAy_974 + (al_1079 * ToNum(GetC(MS_972, "n", ref _ic1064[719])))) + (pe_1080 * ToNum(GetC(MS_972, "c", ref _ic1064[720]))));
}
return new Tup(gx_1059, ((V)(gy_1060)));
return default;
}, 2, "", true);
hs_982 = GetC(I_941, "hs", ref _ic1027[721]);
hr_983 = (ToNum(GetC(P_942, "htilt", ref _ic1027[722])) * D2R_11);
chr_984 = FdLibm.Cos(hr_983);
shr_985 = FdLibm.Sin(hr_983);
hyo_986 = ((-ToNum(GetC(P_942, "pitch", ref _ic1027[723]))) * 1.1);
headT_987 = FnTup((V _arrowThis1089, int _argc1081, V x_1087, V y_1088, V _a1085, V _a1086, V[] _rest1082) => {
double dx_1090 = 0;
double dy_1091 = 0;
x_1087 = ((V)((50D + ((ToNum(x_1087) - 50D) * (1D + (ToNum(hs_982) * 0.6))))));
y_1088 = ((V)(((ToNum(NY_957) - ((ToNum(NY_957) - ToNum(y_1088)) * (1D - ToNum(hs_982)))) + hyo_986)));
dx_1090 = (ToNum(x_1087) - ToNum(NX_956));
dy_1091 = (ToNum(y_1088) - ToNum(NY_957));
return CallT(glob_981, V.Undef, ((V)((ToNum(Add(NX_956, ((V)((dx_1090 * chr_984))))) - (dy_1091 * shr_985)))), Add(Add(NY_957, ((V)((dx_1090 * shr_985)))), ((V)((dy_1091 * chr_984)))));
return default;
}, 2, "", true);
sz_988 = Fn((V _arrowThis1101, int _argc1092, V dx_1098, V dy_1099, V zm_1100, V _a1097, V[] _rest1093) => {
double q_1102 = 0;
double z_1103 = 0;
if (string.Equals(Typeof(zm_1100), "number")) {
return zm_1100;
}
q_1102 = ((1D - ((ToNum(dx_1098) / ToNum(SR_952)) * (ToNum(dx_1098) / ToNum(SR_952)))) - ((ToNum(dy_1099) / ToNum(SRY_954)) * (ToNum(dy_1099) / ToNum(SRY_954))));
z_1103 = ((q_1102 > 0D) ? (ToNum(SR_952) * System.Math.Sqrt(q_1102)) : 0D);
return ((V)((SEqS(zm_1100, "b") ? (-z_1103) : z_1103)));
return default;
}, 3, "", true);
sph_989 = FnTup((V _arrowThis1113, int _argc1104, V x_1110, V y_1111, V zm_1112, V _a1109, V[] _rest1105) => {
double dx_1114 = 0;
double dy_1115 = 0;
V z_1116 = default;
double x1_1117 = 0;
double z1_1118 = 0;
double X_1119 = 0;
double Y_1120 = 0;
dx_1114 = (ToNum(x_1110) - ToNum(HX_949));
dy_1115 = (ToNum(y_1111) - ToNum(HY_950));
z_1116 = Call(sz_988, V.Undef, ((V)(dx_1114)), ((V)(dy_1115)), zm_1112);
x1_1117 = ((dx_1114 * cyh_966) + (ToNum(z_1116) * syh_967));
z1_1118 = (((-dx_1114) * syh_967) + (ToNum(z_1116) * cyh_966));
X_1119 = x1_1117;
Y_1120 = ((dy_1115 * cp_968) - ((z1_1118 * sp_969) * KY_955));
if ((SEq(zm_1112, V.Undef) && ((((dy_1115 * sp_969) / KY_955) + (z1_1118 * cp_968)) < 0D))) {
V nr_1121 = default;
nr_1121 = (((V)(Hypot((X_1119 / ToNum(SR_952)), (Y_1120 / ToNum(SRY_954))))) is var _t1122 && Truthy(_t1122) ? _t1122 : ((V)(1D)));
X_1119 = (X_1119 / ToNum(nr_1121));
Y_1120 = (Y_1120 / ToNum(nr_1121));
}
return CallT(headT_987, V.Undef, Add(HX_949, ((V)(X_1119))), Add(HY_950, ((V)(Y_1120))));
return default;
}, 3, "", true);
sphZ_990 = Fn((V _arrowThis1132, int _argc1123, V x_1129, V y_1130, V zm_1131, V _a1128, V[] _rest1124) => {
double dx_1133 = 0;
double dy_1134 = 0;
V z_1135 = default;
double z1_1136 = 0;
dx_1133 = (ToNum(x_1129) - ToNum(HX_949));
dy_1134 = (ToNum(y_1130) - ToNum(HY_950));
z_1135 = Call(sz_988, V.Undef, ((V)(dx_1133)), ((V)(dy_1134)), zm_1131);
z1_1136 = (((-dx_1133) * syh_967) + (ToNum(z_1135) * cyh_966));
return ((V)((((dy_1134 * sp_969) / KY_955) + (z1_1136 * cp_968))));
return default;
}, 3, "", true);
face_991 = FnTup((V _arrowThis1145, int _argc1137, V x_1143, V y_1144, V _a1141, V _a1142, V[] _rest1138) => {
return CallT(sph_989, V.Undef, x_1143, y_1144);
}, 2, "", true);
face0_992 = face_991;
wrapF_993 = FnTup((V _arrowThis1154, int _argc1146, V x_1152, V y_1153, V _a1150, V _a1151, V[] _rest1147) => {
double dx_1155 = 0;
double dy_1156 = 0;
double q_1157 = 0;
double w_1158 = 0;
Tup a_1159 = default;
Tup b_1160 = default;
dx_1155 = (ToNum(x_1152) - ToNum(HX_949));
dy_1156 = (ToNum(y_1153) - ToNum(HY_950));
q_1157 = ((1D - ((dx_1155 / ToNum(SR_952)) * (dx_1155 / ToNum(SR_952)))) - ((dy_1156 / ToNum(SRY_954)) * (dy_1156 / ToNum(SRY_954))));
w_1158 = H394(((q_1157 - 0.04) / 0.32));
if ((w_1158 >= 1D)) {
return CallT(sph_989, V.Undef, x_1152, y_1153);
}
a_1159 = CallT(sph_989, V.Undef, x_1152, y_1153);
b_1160 = CallT(headT_987, V.Undef, x_1152, y_1153);
return new Tup(Add(b_1160.Get(0), ((V)(((ToNum(a_1159.Get(0)) - ToNum(b_1160.Get(0))) * w_1158)))), Add(b_1160.Get(1), ((V)(((ToNum(a_1159.Get(1)) - ToNum(b_1160.Get(1))) * w_1158)))));
return default;
}, 2, "", true);
vis_994 = Fn((V _arrowThis1168, int _argc1161, V z_1167, V _a1164, V _a1165, V _a1166, V[] _rest1162) => {
return ((V)(H394(((ToNum(z_1167) - 1.5) / 6D))));
}, 1, "", true);
zc_995 = Fn((V _arrowThis1178, int _argc1169, V x_1175, V y_1176, V zm_1177, V _a1174, V[] _rest1170) => {
return ((V)(H1179(ToNum(Call(sphZ_990, V.Undef, x_1175, y_1176, zm_1177)))));
}, 3, "", true);
yw_996 = (((((yh_959 / D2R_11) % 360D) + 540D) % 360D) - 180D);
hY_997 = (H396(yw_996, (-85D), 85D) * D2R_11);
hw_998 = (1D - H394(((System.Math.Abs(yw_996) - 45D) / 40D)));
HP_999 = (System.Math.PI / 2D);
hugF_1000 = FnTup((V _arrowThis1188, int _argc1180, V x_1186, V y_1187, V _a1184, V _a1185, V[] _rest1181) => {
double dx_1189 = 0;
double dy_1190 = 0;
V z_1191 = default;
double r_1192 = 0;
double th_1193 = 0;
double t2_1194 = 0;
double z1_1195 = 0;
V b_1196 = default;
Tup a_1197 = default;
dx_1189 = (ToNum(x_1186) - ToNum(HX_949));
dy_1190 = (ToNum(y_1187) - ToNum(HY_950));
z_1191 = Call(sz_988, V.Undef, ((V)(dx_1189)), ((V)(dy_1190)));
r_1192 = Hypot(dx_1189, ToNum(z_1191));
th_1193 = FdLibm.Atan2(dx_1189, ToNum(z_1191));
t2_1194 = ((th_1193 < 0D) ? ((-HP_999) + (((th_1193 + HP_999) * (HP_999 + hY_997)) / HP_999)) : (hY_997 + ((th_1193 * (HP_999 - hY_997)) / HP_999)));
z1_1195 = (r_1192 * FdLibm.Cos(t2_1194));
b_1196 = Call(headT_987, V.Undef, Add(HX_949, ((V)((r_1192 * FdLibm.Sin(t2_1194))))), ((V)((ToNum(Add(HY_950, ((V)((dy_1190 * cp_968))))) - ((z1_1195 * sp_969) * KY_955)))));
if ((hw_998 >= 1D)) {
return Tup.Of(b_1196);
}
a_1197 = CallT(wrapF_993, V.Undef, x_1186, y_1187);
return new Tup(Add(a_1197.Get(0), ((V)(((ToNum(GetI(b_1196, 0)) - ToNum(a_1197.Get(0))) * hw_998)))), Add(a_1197.Get(1), ((V)(((ToNum(GetI(b_1196, 1)) - ToNum(a_1197.Get(1))) * hw_998)))));
return default;
}, 2, "", true);
byw_1001 = FnTup((V _arrowThis1207, int _argc1198, V x_1204, V y_1205, V z_1206, V _a1203, V[] _rest1199) => {
return CallT(glob_981, V.Undef, ((V)(((50D + ((ToNum(x_1204) - 50D) * cyb_964)) + (ToNum(z_1206) * syb_965)))), y_1205);
}, 3, "", true);
bywZ_1002 = Fn((V _arrowThis1216, int _argc1208, V x_1214, V z_1215, V _a1212, V _a1213, V[] _rest1209) => {
return ((V)((((-(ToNum(x_1214) - 50D)) * syb_965) + (ToNum(z_1215) * cyb_964))));
}, 2, "", true);
set_1003 = Fn((V _arrowThis1226, int _argc1217, V e_1223, V a_1224, V v_1225, V _a1222, V[] _rest1218) => {
MC[] _mc1227 = _mc;
return InvokeC(e_1223, "setAttribute", ref _mc1227[123], a_1224, v_1225);
}, 3, "", true);
if (Truthy(GetC(D_944, "body3", ref _ic1027[724]))) {
V B3_1228 = default;
V bx_1229 = default;
V by_1230 = default;
V bz_1231 = default;
V brx_1232 = default;
V bry_1233 = default;
V brz_1234 = default;
double t3_1235 = 0;
double c3_1236 = 0;
double s3_1237 = 0;
B3_1228 = GetC(D_944, "body3", ref _ic1027[725]);
{ V _t1238 = GetC(B3_1228, "c", ref _ic1027[726]);
{ V _t1239 = ListOf(_t1238);
{ V _t1240 = GetIdx(_t1239, 0D);
bx_1229 = _t1240; }
{ V _t1241 = GetIdx(_t1239, 1D);
by_1230 = _t1241; }
{ V _t1242 = GetIdx(_t1239, 2D);
bz_1231 = _t1242; }
} }
{ V _t1243 = GetC(B3_1228, "r", ref _ic1027[727]);
{ V _t1244 = ListOf(_t1243);
{ V _t1245 = GetIdx(_t1244, 0D);
brx_1232 = _t1245; }
{ V _t1246 = GetIdx(_t1244, 1D);
bry_1233 = _t1246; }
{ V _t1247 = GetIdx(_t1244, 2D);
brz_1234 = _t1247; }
} }
t3_1235 = (ToNum((GetC(B3_1228, "tilt", ref _ic1027[728]) is var _t1248 && Truthy(_t1248) ? _t1248 : ((V)(0D)))) * D2R_11);
c3_1236 = FdLibm.Cos(t3_1235);
s3_1237 = FdLibm.Sin(t3_1235);
Call(set_1003, V.Undef, GetC(E_946, "body", ref _ic1027[729]), ((V)("d")), Call(toD_27, V.Undef, Call(ellAx1_33, V.Undef, ((V)(((50D + ((ToNum(bx_1229) - 50D) * cyb_964)) + (ToNum(bz_1231) * syb_965)))), by_1230, Arr(Arr(((V)((ToNum(brx_1232) * cyb_964))), ((V)(0D))), Arr(((V)(((ToNum(bry_1233) * s3_1237) * syb_965))), ((V)((ToNum(bry_1233) * c3_1236)))), Arr(((V)(((ToNum(brz_1234) * c3_1236) * syb_965))), ((V)(((-ToNum(brz_1234)) * s3_1237)))))), glob_981));
} else {
if (Truthy(GetC(I_941, "furB", ref _ic1027[730]))) {
Call(set_1003, V.Undef, GetC(E_946, "body", ref _ic1027[731]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(furPts_26, V.Undef, GetC(I_941, "furB", ref _ic1027[732]), ((V)(yb_958))), "map", ref _mc1258[124], Fn((V _arrowThis1256, int _argc1249, V p_1255, V _a1252, V _a1253, V _a1254, V[] _rest1250) => {
Tup q_1257 = default;
q_1257 = CallT(glob_981, V.Undef, GetI(p_1255, 0), GetI(p_1255, 1));
return ((V)(JsStrBuf.Begin().N(H400(ToNum(q_1257.Get(0)))).S(" ").N(H400(ToNum(q_1257.Get(1)))).End()));
return default;
}, 1, "", true)), "join", ref _mc1258[125], ((V)("L")))).S("Z").End())));
} else {
Call(set_1003, V.Undef, GetC(E_946, "body", ref _ic1027[733]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "body", ref _ic1027[734]), glob_981));
}
}
if (Truthy(GetC(E_946, "lumps", ref _ic1027[735]))) {
double dB_1259 = 0;
dB_1259 = (ToNum((Truthy(GetC(D_944, "body3", ref _ic1027[738])) ? GetI(GetC(GetC(D_944, "body3", ref _ic1027[736]), "c", ref _ic1027[737]), 2) : ((V)(0D)))) * cyb_964);
InvokeC(GetC(D_944, "lumps", ref _ic1027[748]), "forEach", ref _mc1258[127], Fn((V _arrowThis1268, int _argc1260, V L_1266, V i_1267, V _a1264, V _a1265, V[] _rest1261) => {
MC[] _mc1288 = _mc;
IC[] _ic1278 = _ic;
V lx_1269 = default;
V ly_1270 = default;
V lz_1271 = default;
V lrx_1272 = default;
V lry_1273 = default;
V lrz_1274 = default;
V el_1275 = default;
V fr_1276 = default;
{ V _t1277 = GetC(L_1266, "c", ref _ic1278[739]);
{ V _t1279 = ListOf(_t1277);
{ V _t1280 = GetIdx(_t1279, 0D);
lx_1269 = _t1280; }
{ V _t1281 = GetIdx(_t1279, 1D);
ly_1270 = _t1281; }
{ V _t1282 = GetIdx(_t1279, 2D);
lz_1271 = _t1282; }
} }
{ V _t1283 = GetC(L_1266, "r", ref _ic1278[740]);
{ V _t1284 = ListOf(_t1283);
{ V _t1285 = GetIdx(_t1284, 0D);
lrx_1272 = _t1285; }
{ V _t1286 = GetIdx(_t1284, 1D);
lry_1273 = _t1286; }
{ V _t1287 = GetIdx(_t1284, 2D);
lrz_1274 = _t1287; }
} }
el_1275 = GetK(GetC(E_946, "lumps", ref _ic1278[741]), i_1267);
fr_1276 = (((((-(ToNum(lx_1269) - 50D)) * syb_965) + (ToNum(lz_1271) * cyb_964)) > dB_1259) ? V.True : V.False);
Call(set_1003, V.Undef, el_1275, ((V)("d")), Call(toD_27, V.Undef, Call(ellAx1_33, V.Undef, ((V)(((50D + ((ToNum(lx_1269) - 50D) * cyb_964)) + (ToNum(lz_1271) * syb_965)))), ly_1270, Arr(Arr(((V)((ToNum(lrx_1272) * cyb_964))), ((V)(0D))), Arr(((V)(0D)), lry_1273), Arr(((V)((ToNum(lrz_1274) * syb_965))), ((V)(0D))))), glob_981));
if (!SEq(fr_1276, GetC(el_1275, "__fr", ref _ic1278[742]))) {
SetC(el_1275, "__fr", fr_1276, ref _ic1278[743]);
InvokeC(GetC(el_1275, "parentNode", ref _ic1278[747]), "insertBefore", ref _mc1288[126], el_1275, (Truthy(fr_1276) ? GetC(GetC(E_946, "body", ref _ic1278[744]), "nextSibling", ref _ic1278[745]) : GetC(E_946, "body", ref _ic1278[746])));
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(E_946, "neck3", ref _ic1027[749]))) {
V N3_1289 = default;
V nx_1290 = default;
V ny_1291 = default;
V nz_1292 = default;
V nrx_1293 = default;
V nry_1294 = default;
V nrz_1295 = default;
N3_1289 = GetC(D_944, "neck3", ref _ic1027[750]);
{ V _t1296 = GetC(N3_1289, "c", ref _ic1027[751]);
{ V _t1297 = ListOf(_t1296);
{ V _t1298 = GetIdx(_t1297, 0D);
nx_1290 = _t1298; }
{ V _t1299 = GetIdx(_t1297, 1D);
ny_1291 = _t1299; }
{ V _t1300 = GetIdx(_t1297, 2D);
nz_1292 = _t1300; }
} }
{ V _t1301 = GetC(N3_1289, "r", ref _ic1027[752]);
{ V _t1302 = ListOf(_t1301);
{ V _t1303 = GetIdx(_t1302, 0D);
nrx_1293 = _t1303; }
{ V _t1304 = GetIdx(_t1302, 1D);
nry_1294 = _t1304; }
{ V _t1305 = GetIdx(_t1302, 2D);
nrz_1295 = _t1305; }
} }
Call(set_1003, V.Undef, GetC(E_946, "neck3", ref _ic1027[753]), ((V)("d")), Call(toD_27, V.Undef, Call(ellAx1_33, V.Undef, ((V)(((50D + ((ToNum(nx_1290) - 50D) * cyb_964)) + (ToNum(nz_1292) * syb_965)))), ny_1291, Arr(Arr(((V)((ToNum(nrx_1293) * cyb_964))), ((V)(0D))), Arr(((V)(0D)), nry_1294), Arr(((V)((ToNum(nrz_1295) * syb_965))), ((V)(0D))))), glob_981));
}
pf_1004 = H396(ToNum(GetC(P_942, "puff", ref _ic1027[754])), (-0.5), 1.2);
hF_1005 = (NumTruthy(pf_1004) ? FnTup((V _arrowThis1314, int _argc1306, V x_1312, V y_1313, V _a1310, V _a1311, V[] _rest1307) => {
double dy_1315 = 0;
double g_1316 = 0;
dy_1315 = (ToNum(y_1313) - 58D);
g_1316 = FdLibm.Exp((((-dy_1315) * dy_1315) / 80D));
return CallT(headT_987, V.Undef, Add(x_1312, ((V)((((((LtN(x_1312, 50D) ? (-1D) : 1D) * pf_1004) * 3.2) * g_1316) * H396((System.Math.Abs((ToNum(x_1312) - 50D)) / 20D), 0D, 1D))))), y_1313);
return default;
}, 2, "", true) : headT_987);
skD_1006 = (Truthy(GetC(I_941, "furH", ref _ic1027[757])) ? ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(furPts_26, V.Undef, GetC(I_941, "furH", ref _ic1027[755]), ((V)(yh_959))), "map", ref _mc1258[128], Fn((V _arrowThis1324, int _argc1317, V p_1323, V _a1320, V _a1321, V _a1322, V[] _rest1318) => {
Tup q_1325 = default;
q_1325 = CallT(hF_1005, V.Undef, GetI(p_1323, 0), GetI(p_1323, 1));
return ((V)(JsStrBuf.Begin().N(H400(ToNum(q_1325.Get(0)))).S(" ").N(H400(ToNum(q_1325.Get(1)))).End()));
return default;
}, 1, "", true)), "join", ref _mc1258[129], ((V)("L")))).S("Z").End())) : Call(toD_27, V.Undef, GetC(R_945, "skull", ref _ic1027[756]), hF_1005));
Call(set_1003, V.Undef, GetC(E_946, "skull", ref _ic1027[758]), ((V)("d")), skD_1006);
Call(set_1003, V.Undef, GetC(E_946, "clip", ref _ic1027[759]), ((V)("d")), skD_1006);
rd_1007 = H396(ToNum(GetC(P_942, "red", ref _ic1027[760])), 0D, 1D);
gr_1008 = H396(ToNum(GetC(P_942, "green", ref _ic1027[761])), 0D, 1D);
Call(set_1003, V.Undef, GetC(E_946, "tintR", ref _ic1027[762]), ((V)("d")), skD_1006);
Call(set_1003, V.Undef, GetC(E_946, "tintR", ref _ic1027[763]), ((V)("opacity")), ((V)(H400((rd_1007 * 0.34)))));
Call(set_1003, V.Undef, GetC(E_946, "tintG", ref _ic1027[764]), ((V)("d")), skD_1006);
Call(set_1003, V.Undef, GetC(E_946, "tintG", ref _ic1027[765]), ((V)("opacity")), ((V)(H400((gr_1008 * 0.26)))));
if ((gr_1008 > 0.01)) {
Call(set_1003, V.Undef, GetC(E_946, "bodyG", ref _ic1027[766]), ((V)("d")), InvokeC(GetC(E_946, "body", ref _ic1027[767]), "getAttribute", ref _mc1258[130], ((V)("d"))));
}
Call(set_1003, V.Undef, GetC(E_946, "bodyG", ref _ic1027[768]), ((V)("opacity")), ((V)(H400((gr_1008 * 0.26)))));
keys_1009 = Lit(ref _sh[16], _ln[16], ((V)(0D)), ((V)(1D)), ((V)(1.5)), (!GetC(I_941, "propZ", ref _ic1027[770]).IsNullish ? GetC(I_941, "propZ", ref _ic1027[769]) : ((V)(5D))));
SetC(I_941, "W", NewObj(0).V, ref _ic1027[771]);
InvokeC(GetC(R_945, "feet", ref _ic1027[823]), "forEach", ref _mc1258[133], Fn((V _arrowThis1334, int _argc1326, V f_1332, V i_1333, V _a1330, V _a1331, V[] _rest1327) => {
MC[] _mc1391 = _mc;
IC[] _ic1344 = _ic;
double st_1335 = 0;
double cy_1336 = 0;
V z_1337 = default;
double X_1338 = 0;
double fsd_1339 = 0;
V FS0_1340 = default;
Tup FS_1341 = default;
V fd_1342 = default;
V zp_1343 = default;
st_1335 = H396(ToNum((((V)(ToNum(GetC(P_942, "sit", ref _ic1344[772])))) is var _t1345 && Truthy(_t1345) ? _t1345 : ((V)(0D)))), 0D, 1D);
cy_1336 = ((ToNum(GetC(f_1332, "y", ref _ic1344[773])) - ToNum((Truthy(i_1333) ? GetC(P_942, "footR", ref _ic1344[774]) : GetC(P_942, "footL", ref _ic1344[775])))) + (st_1335 * 4.6));
z_1337 = Add((!GetC(D_944, "footZ", ref _ic1344[777]).IsNullish ? GetC(D_944, "footZ", ref _ic1344[776]) : ((V)(8D))), ((V)((st_1335 * 7D))));
X_1338 = ((50D + (((ToNum(GetC(f_1332, "x", ref _ic1344[778])) - 50D) * (1D + (st_1335 * 0.3))) * cyb_964)) + (ToNum(z_1337) * syb_965));
fsd_1339 = (LtN(GetC(f_1332, "x", ref _ic1344[779]), 50D) ? 1D : (-1D));
if (Truthy(GetC(D_944, "web", ref _ic1344[780]))) {
V W_1346 = default;
V kk_1347 = default;
double ao_1348 = 0;
double co_1349 = 0;
double so_1350 = 0;
double bx0_1351 = 0;
double d0_1352 = 0;
V mp_1353 = default;
V fd_1354 = default;
W_1346 = GetC(D_944, "web", ref _ic1344[781]);
kk_1347 = (GetC(W_1346, "k", ref _ic1344[782]) is var _t1355 && Truthy(_t1355) ? _t1355 : ((V)(0.32)));
ao_1348 = ((ToNum((GetC(W_1346, "out", ref _ic1344[783]) is var _t1356 && Truthy(_t1356) ? _t1356 : ((V)(0D)))) * D2R_11) * (LtN(GetC(f_1332, "x", ref _ic1344[784]), 50D) ? (-1D) : 1D));
co_1349 = FdLibm.Cos(ao_1348);
so_1350 = FdLibm.Sin(ao_1348);
bx0_1351 = (50D + ((ToNum(GetC(f_1332, "x", ref _ic1344[785])) - 50D) * (1D + (st_1335 * 0.3))));
d0_1352 = (((-(bx0_1351 - 50D)) * syb_965) + (ToNum(z_1337) * cyb_964));
mp_1353 = FnTup((V _arrowThis1365, int _argc1357, V u_1363, V v_1364, V _a1361, V _a1362, V[] _rest1358) => {
double wx_1366 = 0;
double wz_1367 = 0;
wx_1366 = ((bx0_1351 + (ToNum(u_1363) * co_1349)) + (ToNum(v_1364) * so_1350));
wz_1367 = ((ToNum(z_1337) - (ToNum(u_1363) * so_1350)) + (ToNum(v_1364) * co_1349));
return CallT(glob_981, V.Undef, ((V)(((50D + ((wx_1366 - 50D) * cyb_964)) + (wz_1367 * syb_965)))), ((V)((cy_1336 + (ToNum(kk_1347) * ((((-(wx_1366 - 50D)) * syb_965) + (wz_1367 * cyb_964)) - d0_1352))))));
return default;
}, 2, "", true);
fd_1354 = Call(toD_27, V.Undef, GetC(R_945, "web", ref _ic1344[786]), mp_1353);
Call(set_1003, V.Undef, GetC(GetK(GetC(E_946, "feet", ref _ic1344[787]), i_1333), "f", ref _ic1344[788]), ((V)("d")), fd_1354);
Call(set_1003, V.Undef, GetC(GetK(GetC(E_946, "feet", ref _ic1344[789]), i_1333), "clip", ref _ic1344[790]), ((V)("d")), fd_1354);
Call(set_1003, V.Undef, GetC(GetK(GetC(E_946, "feet", ref _ic1344[791]), i_1333), "p", ref _ic1344[792]), ((V)("d")), (Truthy(GetC(R_945, "webT", ref _ic1344[794])) ? Call(toD_27, V.Undef, GetC(R_945, "webT", ref _ic1344[793]), mp_1353) : ((V)(""))));
if (Truthy(GetC(GetK(GetC(E_946, "feet", ref _ic1344[795]), i_1333), "leg", ref _ic1344[796]))) {
V L_1368 = default;
Tup h0_1369 = default;
Tup top_1370 = default;
L_1368 = GetC(W_1346, "leg", ref _ic1344[797]);
h0_1369 = CallT(mp_1353, V.Undef, ((V)(0D)), ((V)(0.6)));
top_1370 = CallT(glob_981, V.Undef, ((V)(X_1338)), ((V)(Min((cy_1336 - 1D), ToNum(Add(GetC(L_1368, "top", ref _ic1344[798]), ((V)(((cy_1336 - ToNum(GetC(f_1332, "y", ref _ic1344[799]))) * 0.4)))))))));
Call(set_1003, V.Undef, GetC(GetK(GetC(E_946, "feet", ref _ic1344[800]), i_1333), "leg", ref _ic1344[801]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H400(ToNum(h0_1369.Get(0)))).S(" ").N(H400(ToNum(h0_1369.Get(1)))).S(" L").N(H400(ToNum(top_1370.Get(0)))).S(" ").N(H400(ToNum(top_1370.Get(1)))).End())));
Call(set_1003, V.Undef, GetC(GetK(GetC(E_946, "feet", ref _ic1344[802]), i_1333), "leg", ref _ic1344[803]), ((V)("stroke-width")), ((V)(H400((ToNum((GetC(L_1368, "w", ref _ic1344[804]) is var _t1371 && Truthy(_t1371) ? _t1371 : ((V)(3D)))) * System.Math.Sqrt(sy_976))))));
}
SetK(keys_1009, ((V)((Truthy(i_1333) ? "footR" : "footL"))), Add(((V)(d0_1352)), (!GetC(D_944, "footK", ref _ic1344[806]).IsNullish ? GetC(D_944, "footK", ref _ic1344[805]) : ((V)((-10D))))));
SetK(GetC(I_941, "W", ref _ic1344[807]), ((V)((Truthy(i_1333) ? "footR" : "footL"))), Call(glob_981, V.Undef, ((V)(X_1338)), ((V)(cy_1336))));
return default;
}
FS0_1340 = (GetC(D_944, "footS", ref _ic1344[808]) is var _t1372 && Truthy(_t1372) ? _t1372 : Arr(((V)(9D)), ((V)(5.5)), ((V)(8D))));
FS_1341 = new Tup(((V)((ToNum(GetI(FS0_1340, 0)) * (1D + (st_1335 * 0.06))))), ((V)((ToNum(GetI(FS0_1340, 1)) * (1D + (st_1335 * 0.75))))), GetI(FS0_1340, 2));
fd_1342 = Call(toD_27, V.Undef, Call(ellAx1_33, V.Undef, ((V)(X_1338)), ((V)(cy_1336)), Arr(Arr(((V)((ToNum(FS_1341.Get(0)) * cyb_964))), ((V)(0D))), Arr(((V)(((((fsd_1339 * st_1335) * ToNum(FS_1341.Get(1))) * 0.28) * cyb_964))), FS_1341.Get(1)), Arr(((V)((ToNum(FS_1341.Get(2)) * syb_965))), ((V)(0D))))), glob_981);
Call(set_1003, V.Undef, GetC(GetK(GetC(E_946, "feet", ref _ic1344[809]), i_1333), "f", ref _ic1344[810]), ((V)("d")), fd_1342);
Call(set_1003, V.Undef, GetC(GetK(GetC(E_946, "feet", ref _ic1344[811]), i_1333), "clip", ref _ic1344[812]), ((V)("d")), fd_1342);
zp_1343 = Add(z_1337, ((V)(7.5)));
Call(set_1003, V.Undef, GetC(GetK(GetC(E_946, "feet", ref _ic1344[813]), i_1333), "p", ref _ic1344[814]), ((V)("d")), InvokeC(InvokeC((GetC(D_944, "pads", ref _ic1344[816]) is var _t1390 && Truthy(_t1390) ? _t1390 : Arr(Arr(((V)(0D)), ((V)(1D)), ((V)(5D)), ((V)(2.8))))), "map", ref _mc1391[131], Fn((V _arrowThis1388, int _argc1373, V _a1375, V _a1376, V _a1377, V _a1378, V[] _rest1374) => {
IC[] _ic1389 = _ic;
V dx_1381 = default;
V dy_1383 = default;
V rx_1385 = default;
V ry_1387 = default;
{ V _t1379 = ListOf(_a1375);
{ V _t1380 = GetIdx(_t1379, 0D);
dx_1381 = _t1380; }
{ V _t1382 = GetIdx(_t1379, 1D);
dy_1383 = _t1382; }
{ V _t1384 = GetIdx(_t1379, 2D);
rx_1385 = _t1384; }
{ V _t1386 = GetIdx(_t1379, 3D);
ry_1387 = _t1386; }
}
return Call(toD_27, V.Undef, Call(ellAx1_33, V.Undef, ((V)(((50D + (((ToNum(Add(((V)(((ToNum(GetC(f_1332, "x", ref _ic1389[815])) * (1D + (st_1335 * 0.3))) - (st_1335 * 15D)))), dx_1381)) - (((fsd_1339 * st_1335) * ToNum(dy_1383)) * 0.28)) - 50D) * cyb_964)) + (ToNum(zp_1343) * syb_965)))), ((V)(((cy_1336 + (ToNum(dy_1383) * (1D + (st_1335 * 0.75)))) - (st_1335 * 0.8)))), Arr(Arr(((V)((ToNum(rx_1385) * cyb_964))), ((V)(0D))), Arr(((V)(0D)), ((V)((ToNum(ry_1387) * (1D + (st_1335 * 0.6)))))))), glob_981);
}, 1, "", true)), "join", ref _mc1391[132], ((V)(" "))));
Call(set_1003, V.Undef, GetC(GetK(GetC(E_946, "feet", ref _ic1344[817]), i_1333), "p", ref _ic1344[818]), ((V)("opacity")), ((V)(H400((0.9 * H394((cyb_964 * 3D)))))));
SetK(keys_1009, ((V)((Truthy(i_1333) ? "footR" : "footL"))), Add(((V)((((-(ToNum(GetC(f_1332, "x", ref _ic1344[819])) - 50D)) * syb_965) + (ToNum(z_1337) * cyb_964)))), (!GetC(D_944, "footK", ref _ic1344[821]).IsNullish ? GetC(D_944, "footK", ref _ic1344[820]) : ((V)((-10D))))));
SetK(GetC(I_941, "W", ref _ic1344[822]), ((V)((Truthy(i_1333) ? "footR" : "footL"))), Call(glob_981, V.Undef, ((V)(X_1338)), ((V)(cy_1336))));
return default;
}, 2, "", true));
if (Truthy(GetC(E_946, "crest", ref _ic1027[824]))) {
InvokeC(GetC(D_944, "crest", ref _ic1027[833]), "forEach", ref _mc1258[134], Fn((V _arrowThis1400, int _argc1392, V C_1398, V i_1399, V _a1396, V _a1397, V[] _rest1393) => {
IC[] _ic1409 = _ic;
double a_1401 = 0;
double ca_1402 = 0;
double sa_1403 = 0;
V u0_1404 = default;
V v0_1405 = default;
double tu_1406 = 0;
double st_1407 = 0;
double ct_1408 = 0;
a_1401 = (((ToNum(Add((GetC(P_942, "earL", ref _ic1409[825]) is var _t1410 && Truthy(_t1410) ? _t1410 : ((V)(0D))), (GetC(P_942, "earR", ref _ic1409[826]) is var _t1411 && Truthy(_t1411) ? _t1411 : ((V)(0D))))) / 2D) * ToNum((!GetC(C_1398, "k", ref _ic1409[828]).IsNullish ? GetC(C_1398, "k", ref _ic1409[827]) : ((V)(1D))))) * D2R_11);
ca_1402 = FdLibm.Cos(a_1401);
sa_1403 = FdLibm.Sin(a_1401);
{ V _t1412 = GetC(C_1398, "root", ref _ic1409[829]);
{ V _t1413 = ListOf(_t1412);
{ V _t1414 = GetIdx(_t1413, 0D);
u0_1404 = _t1414; }
{ V _t1415 = GetIdx(_t1413, 1D);
v0_1405 = _t1415; }
} }
tu_1406 = (ToNum((GetC(C_1398, "turn", ref _ic1409[830]) is var _t1416 && Truthy(_t1416) ? _t1416 : ((V)(0D)))) * D2R_11);
st_1407 = FdLibm.Sin(tu_1406);
ct_1408 = FdLibm.Cos(tu_1406);
Call(set_1003, V.Undef, GetK(GetC(E_946, "crest", ref _ic1409[831]), i_1399), ((V)("d")), Call(toD_27, V.Undef, GetK(GetC(R_945, "crest", ref _ic1409[832]), i_1399), FnTup((V _arrowThis1425, int _argc1417, V u_1423, V v_1424, V _a1421, V _a1422, V[] _rest1418) => {
double du_1426 = 0;
double dv_1427 = 0;
double U_1428 = 0;
V V_1429 = default;
du_1426 = (ToNum(u_1423) - ToNum(u0_1404));
dv_1427 = (ToNum(v_1424) - ToNum(v0_1405));
U_1428 = (ToNum(Add(u0_1404, ((V)((du_1426 * ca_1402))))) - (dv_1427 * sa_1403));
V_1429 = Add(Add(v0_1405, ((V)((du_1426 * sa_1403)))), ((V)((dv_1427 * ca_1402))));
return CallT(sph_989, V.Undef, Add(HX_949, ((V)((U_1428 * st_1407)))), V_1429, ((V)(((-U_1428) * ct_1408))));
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
}
InvokeC(GetC(R_945, "ears", ref _ic1027[921]), "forEach", ref _mc1258[138], Fn((V _arrowThis1438, int _argc1430, V e_1436, V i_1437, V _a1434, V _a1435, V[] _rest1431) => {
MC[] _mc1513 = _mc;
IC[] _ic1452 = _ic;
double a_1439 = 0;
V px_1440 = default;
V py_1441 = default;
V S_1442 = default;
V pts_1443 = default;
V EP_1444 = default;
double lim_1445 = 0;
V zm_1446 = default;
V bend_1447 = default;
V ed_1448 = default;
V hdAt_1449 = default;
V tq_1450 = default;
Tup tb_1451 = default;
a_1439 = (ToNum((Truthy(GetC(e_1436, "flop", ref _ic1452[840])) ? ((V)((ToNum((LtN(GetC(e_1436, "side", ref _ic1452[836]), 0D) ? GetC(P_942, "earL", ref _ic1452[834]) : ((V)((-ToNum(GetC(P_942, "earR", ref _ic1452[835]))))))) * 0.9))) : (LtN(GetC(e_1436, "side", ref _ic1452[839]), 0D) ? ((V)((-ToNum(GetC(P_942, "earL", ref _ic1452[837]))))) : GetC(P_942, "earR", ref _ic1452[838])))) * D2R_11);
{ V _t1453 = GetC(e_1436, "pivot", ref _ic1452[841]);
{ V _t1454 = ListOf(_t1453);
{ V _t1455 = GetIdx(_t1454, 0D);
px_1440 = _t1455; }
{ V _t1456 = GetIdx(_t1454, 1D);
py_1441 = _t1456; }
} }
S_1442 = GetC(e_1436, "S", ref _ic1452[842]);
pts_1443 = (Truthy(GetC(e_1436, "__pt", ref _ic1452[847])) ? Seq(SetC(GetC(e_1436, "__pt", ref _ic1452[843]), "length", ((V)(0D)), ref _ic1452[844]), GetC(e_1436, "__pt", ref _ic1452[845])) : SetC(e_1436, "__pt", Arr(), ref _ic1452[846]));
EP_1444 = (GetC(e_1436, "__pp", ref _ic1452[848]) is var _t1457 && Truthy(_t1457) ? _t1457 : SetC(e_1436, "__pp", Arr(), ref _ic1452[849]));
lim_1445 = ((ToNum(SR_952) * ToNum(SR_952)) * 0.81);
if (Truthy(GetC(e_1436, "lobe", ref _ic1452[850]))) {
V lx_1458 = default;
V ly_1459 = default;
V la_1460 = default;
V lb_1461 = default;
V lc_1462 = default;
V lz_1463 = default;
V lr_1464 = default;
double ca_1465 = 0;
double sa_1466 = 0;
double vx_1467 = 0;
double vy_1468 = 0;
double cx_1469 = 0;
V cy_1470 = default;
double rr_1471 = 0;
double cr_1472 = 0;
double sr_1473 = 0;
V pv_1474 = default;
Tup C_1475 = default;
V ld_1476 = default;
double bk_1477 = 0;
V msh_1478 = default;
{ V _t1479 = GetC(e_1436, "lobe", ref _ic1452[851]);
{ V _t1480 = ListOf(_t1479);
{ V _t1481 = GetIdx(_t1480, 0D);
lx_1458 = _t1481; }
{ V _t1482 = GetIdx(_t1480, 1D);
ly_1459 = _t1482; }
{ V _t1483 = GetIdx(_t1480, 2D);
la_1460 = _t1483; }
{ V _t1484 = GetIdx(_t1480, 3D);
lb_1461 = _t1484; }
{ V _t1485 = GetIdx(_t1480, 4D);
lc_1462 = _t1485; }
{ V _t1486 = GetIdx(_t1480, 5D);
lz_1463 = _t1486; }
{ V _t1487 = GetIdx(_t1480, 6D);
lr_1464 = _t1487; }
} }
ca_1465 = FdLibm.Cos(a_1439);
sa_1466 = FdLibm.Sin(a_1439);
vx_1467 = (ToNum(lx_1458) - ToNum(px_1440));
vy_1468 = (ToNum(ly_1459) - ToNum(py_1441));
cx_1469 = (ToNum(Add(px_1440, ((V)((vx_1467 * ca_1465))))) - (vy_1468 * sa_1466));
cy_1470 = Add(Add(py_1441, ((V)((vx_1467 * sa_1466)))), ((V)((vy_1468 * ca_1465))));
rr_1471 = ((ToNum((lr_1464 is var _t1488 && Truthy(_t1488) ? _t1488 : ((V)(0D)))) * D2R_11) + a_1439);
cr_1472 = FdLibm.Cos(rr_1471);
sr_1473 = FdLibm.Sin(rr_1471);
pv_1474 = FnTup((V _arrowThis1498, int _argc1489, V x_1495, V y_1496, V z_1497, V _a1494, V[] _rest1490) => {
double z1_1499 = 0;
z1_1499 = (((-ToNum(x_1495)) * syh_967) + (ToNum(z_1497) * cyh_966));
return new Tup(((V)(((ToNum(x_1495) * cyh_966) + (ToNum(z_1497) * syh_967)))), ((V)(((ToNum(y_1496) * cp_968) - ((z1_1499 * sp_969) * KY_955)))));
return default;
}, 3, "", true);
C_1475 = CallT(pv_1474, V.Undef, ((V)((cx_1469 - ToNum(HX_949)))), ((V)((ToNum(cy_1470) - ToNum(HY_950)))), (lz_1463 is var _t1500 && Truthy(_t1500) ? _t1500 : ((V)(0D))));
ld_1476 = Call(toD_27, V.Undef, Call(ellAx1_33, V.Undef, Add(HX_949, C_1475.Get(0)), Add(HY_950, C_1475.Get(1)), Arr(Call(pv_1474, V.Undef, ((V)((ToNum(la_1460) * cr_1472))), ((V)((ToNum(la_1460) * sr_1473))), ((V)(0D))), Call(pv_1474, V.Undef, ((V)(((-ToNum(lb_1461)) * sr_1473))), ((V)((ToNum(lb_1461) * cr_1472))), ((V)(0D))), Call(pv_1474, V.Undef, ((V)(0D)), ((V)(0D)), lc_1462))), headT_987);
Call(set_1003, V.Undef, GetC(GetK(GetC(E_946, "ears", ref _ic1452[852]), i_1437), "o", ref _ic1452[853]), ((V)("d")), ld_1476);
Call(set_1003, V.Undef, GetC(GetK(GetC(E_946, "ears", ref _ic1452[854]), i_1437), "clip", ref _ic1452[855]), ((V)("d")), ld_1476);
Call(set_1003, V.Undef, GetC(GetK(GetC(E_946, "ears", ref _ic1452[856]), i_1437), "n", ref _ic1452[857]), ((V)("opacity")), ((V)(0D)));
bk_1477 = (1D - H394(((((-ToNum(GetC(e_1436, "side", ref _ic1452[858]))) * syh_967) - 0.2) / 0.35)));
msh_1478 = ((V)(JsStrBuf.Begin().S("translate(").N(H400(((((-ToNum(GetC(e_1436, "side", ref _ic1452[859]))) * (1D - bk_1477)) * 2D) * ToNum(Add(la_1460, lb_1461))))).S(" 0)").End()));
InvokeC((GetC(GetK(GetC(E_946, "ears", ref _ic1452[861]), i_1437), "mk", ref _ic1452[862]) is var _t1512 && Truthy(_t1512) ? _t1512 : Arr()), "forEach", ref _mc1513[136], Fn((V _arrowThis1509, int _argc1501, V m_1507, V j_1508, V _a1505, V _a1506, V[] _rest1502) => {
MC[] _mc1511 = _mc;
IC[] _ic1510 = _ic;
Call(set_1003, V.Undef, m_1507, ((V)("d")), (Truthy(j_1508) ? InvokeC(GetC(E_946, "body", ref _ic1510[860]), "getAttribute", ref _mc1511[135], ((V)("d"))) : skD_1006));
Call(set_1003, V.Undef, m_1507, ((V)("transform")), msh_1478);
return default;
}, 2, "", true));
SetK(keys_1009, ((V)((Truthy(i_1437) ? "earR" : "earL"))), ((V)(2.5)));
SetK(GetC(I_941, "W", ref _ic1452[863]), ((V)((Truthy(i_1437) ? "earR" : "earL"))), Call(headT_987, V.Undef, Add(HX_949, C_1475.Get(0)), Add(Add(HY_950, C_1475.Get(1)), ((V)((ToNum(lb_1461) * 0.8))))));
return default;
}
zm_1446 = Fn((V _arrowThis1522, int _argc1514, V x_1520, V y_1521, V _a1518, V _a1519, V[] _rest1515) => {
IC[] _ic1526 = _ic;
double dx_1523 = 0;
double dy_1524 = 0;
double q_1525 = 0;
dx_1523 = (ToNum(x_1520) - ToNum(HX_949));
dy_1524 = (ToNum(y_1521) - ToNum(HY_950));
q_1525 = ((1D - ((dx_1523 / ToNum(SR_952)) * (dx_1523 / ToNum(SR_952)))) - ((dy_1524 / ToNum(SRY_954)) * (dy_1524 / ToNum(SRY_954))));
return ((V)((Truthy(GetC(e_1436, "flop", ref _ic1526[864])) ? ((q_1525 > 0D) ? ((0.12 * ToNum(SR_952)) * System.Math.Sqrt(q_1525)) : 1D) : ((q_1525 > 0D) ? (((-0.35) * ToNum(SR_952)) * System.Math.Sqrt(q_1525)) : 0D))));
return default;
}, 2, "", true);
bend_1447 = FnTup((V _arrowThis1536, int _argc1527, V x_1533, V y_1534, V w_1535, V _a1532, V[] _rest1528) => {
double vx_1537 = 0;
double vy_1538 = 0;
double c_1539 = 0;
double s_1540 = 0;
vx_1537 = (ToNum(x_1533) - ToNum(px_1440));
vy_1538 = (ToNum(y_1534) - ToNum(py_1441));
c_1539 = FdLibm.Cos((a_1439 * ToNum(w_1535)));
s_1540 = FdLibm.Sin((a_1439 * ToNum(w_1535)));
return new Tup(((V)((ToNum(Add(px_1440, ((V)((vx_1537 * c_1539))))) - (vy_1538 * s_1540)))), Add(Add(py_1441, ((V)((vx_1537 * s_1540)))), ((V)((vy_1538 * c_1539)))));
return default;
}, 3, "", true);
{
foreach (V _k1541 in new JsIter(GetC(S_1442, "secs", ref _ic1452[865]))) {
V q_1542 = default;
q_1542 = _k1541;
double w_1543 = 0;
double c_1544 = 0;
double s_1545 = 0;
double nx_1546 = 0;
double ny_1547 = 0;
V cx_1548 = default;
V cy_1549 = default;
w_1543 = Pow(ToNum(GetC(q_1542, "s", ref _ic1452[866])), 1.3);
c_1544 = FdLibm.Cos((a_1439 * w_1543));
s_1545 = FdLibm.Sin((a_1439 * w_1543));
nx_1546 = ((ToNum(GetC(S_1442, "nx", ref _ic1452[867])) * c_1544) - (ToNum(GetC(S_1442, "ny", ref _ic1452[868])) * s_1545));
ny_1547 = ((ToNum(GetC(S_1442, "nx", ref _ic1452[869])) * s_1545) + (ToNum(GetC(S_1442, "ny", ref _ic1452[870])) * c_1544));
{ Tup _t1550 = CallT(bend_1447, V.Undef, GetC(q_1542, "cx", ref _ic1452[871]), GetC(q_1542, "cy", ref _ic1452[872]), ((V)(w_1543))).Listed();
cx_1548 = _t1550.Get(0);
cy_1549 = _t1550.Get(1);
}
{
double k_1551 = 0;
k_1551 = 0D;
while (true) {
if (!((k_1551 < 14D))) break;
double f_1553 = 0;
double cf_1554 = 0;
V X_1555 = default;
V Y_1556 = default;
double Z_1557 = 0;
double dx_1558 = 0;
double dy_1559 = 0;
f_1553 = ((k_1551 / 14D) * TAU_12);
cf_1554 = FdLibm.Cos(f_1553);
X_1555 = Add(cx_1548, ((V)(((nx_1546 * ToNum(GetC(q_1542, "hw", ref _ic1452[873]))) * cf_1554))));
Y_1556 = Add(cy_1549, ((V)(((ny_1547 * ToNum(GetC(q_1542, "hw", ref _ic1452[874]))) * cf_1554))));
if (!(Truthy(GetC(e_1436, "flop", ref _ic1452[875])))) {
double wr_1560 = 0;
wr_1560 = (1D - H394(((ToNum(GetC(q_1542, "s", ref _ic1452[876])) - 0.08) / 0.3)));
if ((wr_1560 > 0D)) {
double dx0_1561 = 0;
double dy0_1562 = 0;
double rr_1563 = 0;
dx0_1561 = (ToNum(X_1555) - ToNum(HX_949));
dy0_1562 = (ToNum(Y_1556) - ToNum(HY_950));
rr_1563 = Hypot((dx0_1561 / ToNum(SR_952)), (dy0_1562 / ToNum(SRY_954)));
if ((rr_1563 > 0.94)) {
double r1_1564 = 0;
r1_1564 = (0.94 + ((rr_1563 - 0.94) * (1D - wr_1560)));
X_1555 = Add(HX_949, ((V)(((dx0_1561 * r1_1564) / rr_1563))));
Y_1556 = Add(HY_950, ((V)(((dy0_1562 * r1_1564) / rr_1563))));
}
}
}
Z_1557 = ((ToNum(Call(zm_1446, V.Undef, X_1555, Y_1556)) - (ToNum(GetC(q_1542, "hd", ref _ic1452[877])) * 0.15)) + (ToNum(GetC(q_1542, "hd", ref _ic1452[878])) * FdLibm.Sin(f_1553)));
dx_1558 = (ToNum(X_1555) - ToNum(HX_949));
dy_1559 = (ToNum(Y_1556) - ToNum(HY_950));
if (Truthy((GetC(e_1436, "flop", ref _ic1452[879]) is var _t1565 && Truthy(_t1565) ? _t1565 : ((((((dx_1558 / ToNum(SR_952)) * (dx_1558 / ToNum(SR_952))) + ((dy_1559 / ToNum(SRY_954)) * (dy_1559 / ToNum(SRY_954)))) + ((Z_1557 / ToNum(SR_952)) * (Z_1557 / ToNum(SR_952)))) >= 0.81) ? V.True : V.False)))) {
V sx_1566 = default;
V sy_1567 = default;
V j_1568 = default;
V q_1569 = default;
{ Tup _t1570 = CallT(sph_989, V.Undef, X_1555, Y_1556, ((V)(Z_1557))).Listed();
sx_1566 = _t1570.Get(0);
sy_1567 = _t1570.Get(1);
}
j_1568 = GetLen(pts_1443);
q_1569 = GetK(EP_1444, j_1568);
if (!(Truthy(q_1569))) {
SetK(EP_1444, j_1568, (q_1569 = Arr(((V)(0D)), ((V)(0D)))));
}
SetIdx(q_1569, 0D, sx_1566);
SetIdx(q_1569, 1D, sy_1567);
PushC(pts_1443, ref _mc1513[137], q_1569);
}
k_1551++;
}
}
}
}
ed_1448 = Call(closedD_31, V.Undef, Call(hull_30, V.Undef, pts_1443));
Call(set_1003, V.Undef, GetC(GetK(GetC(E_946, "ears", ref _ic1452[880]), i_1437), "o", ref _ic1452[881]), ((V)("d")), ed_1448);
Call(set_1003, V.Undef, GetC(GetK(GetC(E_946, "ears", ref _ic1452[882]), i_1437), "clip", ref _ic1452[883]), ((V)("d")), ed_1448);
hdAt_1449 = Fn((V _arrowThis1578, int _argc1571, V s_1577, V _a1574, V _a1575, V _a1576, V[] _rest1572) => {
IC[] _ic1584 = _ic;
V L_1579 = default;
double j_1580 = 0;
V A_1581 = default;
V B_1582 = default;
double u_1583 = 0;
L_1579 = GetC(S_1442, "secs", ref _ic1584[884]);
j_1580 = 0D;
while (((j_1580 < (ToNum(GetLen(L_1579)) - 2D)) && Lt(GetC(GetIdx(L_1579, (j_1580 + 1D)), "s", ref _ic1584[885]), s_1577))) {
j_1580++;
}
A_1581 = GetIdx(L_1579, j_1580);
B_1582 = (GetIdx(L_1579, (j_1580 + 1D)) is var _t1585 && Truthy(_t1585) ? _t1585 : A_1581);
u_1583 = (Gt(GetC(B_1582, "s", ref _ic1584[889]), GetC(A_1581, "s", ref _ic1584[890])) ? H396(((ToNum(s_1577) - ToNum(GetC(A_1581, "s", ref _ic1584[886]))) / (ToNum(GetC(B_1582, "s", ref _ic1584[887])) - ToNum(GetC(A_1581, "s", ref _ic1584[888])))), 0D, 1D) : 0D);
return Call(lerp_15, V.Undef, GetC(A_1581, "hd", ref _ic1584[893]), GetC(B_1582, "hd", ref _ic1584[894]), ((V)(u_1583)));
return default;
}, 1, "", true);
if (Truthy(GetC(e_1436, "n", ref _ic1452[895]))) {
Call(set_1003, V.Undef, GetC(GetK(GetC(E_946, "ears", ref _ic1452[896]), i_1437), "n", ref _ic1452[897]), ((V)("d")), Call(toD_27, V.Undef, GetC(e_1436, "n", ref _ic1452[898]), FnTup((V _arrowThis1594, int _argc1586, V x_1592, V y_1593, V _a1590, V _a1591, V[] _rest1587) => {
IC[] _ic1599 = _ic;
double s_1595 = 0;
V hd_1596 = default;
V bx_1597 = default;
V by_1598 = default;
s_1595 = H396(((((ToNum(x_1592) - ToNum(px_1440)) * ToNum(GetC(e_1436, "ux", ref _ic1599[899]))) + ((ToNum(y_1593) - ToNum(py_1441)) * ToNum(GetC(e_1436, "uy", ref _ic1599[900])))) / ToNum(GetC(S_1442, "amax", ref _ic1599[901]))), 0D, 1D);
hd_1596 = Call(hdAt_1449, V.Undef, ((V)(s_1595)));
{ Tup _t1600 = CallT(bend_1447, V.Undef, x_1592, y_1593, ((V)(Pow(s_1595, 1.3)))).Listed();
bx_1597 = _t1600.Get(0);
by_1598 = _t1600.Get(1);
}
return CallT(sph_989, V.Undef, bx_1597, by_1598, ((V)(((ToNum(Call(zm_1446, V.Undef, bx_1597, by_1598)) - (ToNum(hd_1596) * 0.15)) + (ToNum(hd_1596) * 0.85)))));
return default;
}, 2, "", true)));
}
Call(set_1003, V.Undef, GetC(GetK(GetC(E_946, "ears", ref _ic1452[902]), i_1437), "n", ref _ic1452[903]), ((V)("opacity")), ((V)(H400((0.8 * H394(((cyh_966 * cp_968) * 3D)))))));
SetK(keys_1009, ((V)((Truthy(i_1437) ? "earR" : "earL"))), (Truthy(GetC(e_1436, "behind", ref _ic1452[905])) ? ((V)((-99D))) : Add(Call(sphZ_990, V.Undef, px_1440, py_1441, Call(zm_1446, V.Undef, px_1440, py_1441)), ((V)((Truthy(GetC(e_1436, "flop", ref _ic1452[904])) ? 2.5 : 1D))))));
if (Truthy((GetC(D_944, "earK", ref _ic1452[906]) is var _t1601 && !Truthy(_t1601) ? _t1601 : (!(Truthy(GetC(e_1436, "behind", ref _ic1452[907]))) ? V.True : V.False)))) {
V k_1602 = default;
double hf_1603 = 0;
k_1602 = Add(GetK(keys_1009, ((V)((Truthy(i_1437) ? "earR" : "earL")))), GetC(D_944, "earK", ref _ic1452[908]));
hf_1603 = (cyh_966 * cp_968);
if (!GetC(D_944, "earF", ref _ic1452[909]).IsNullish) {
if (Truthy(GetC(I_941, "eBk", ref _ic1452[910]))) {
if (Gt(((V)(hf_1603)), Add(GetC(D_944, "earF", ref _ic1452[911]), ((V)(0.05))))) {
SetC(I_941, "eBk", ((V)(0D)), ref _ic1452[912]);
}
} else {
if ((hf_1603 < (ToNum(GetC(D_944, "earF", ref _ic1452[913])) - 0.05))) {
SetC(I_941, "eBk", ((V)(1D)), ref _ic1452[914]);
}
}
}
SetK(keys_1009, ((V)((Truthy(i_1437) ? "earR" : "earL"))), ((GtN(k_1602, 1.35) && !(Truthy(GetC(I_941, "eBk", ref _ic1452[915])))) ? k_1602 : ((V)((-40D)))));
}
tq_1450 = GetIdx(GetC(S_1442, "secs", ref _ic1452[916]), (ToNum(GetLen(GetC(S_1442, "secs", ref _ic1452[917]))) - 1D));
tb_1451 = CallT(bend_1447, V.Undef, GetC(tq_1450, "cx", ref _ic1452[918]), GetC(tq_1450, "cy", ref _ic1452[919]), ((V)(1D)));
SetK(GetC(I_941, "W", ref _ic1452[920]), ((V)((Truthy(i_1437) ? "earR" : "earL"))), Call(sph_989, V.Undef, tb_1451.Get(0), tb_1451.Get(1), ((V)(0D))));
return default;
}, 2, "", true));
if (Truthy(GetC(D_944, "wing", ref _ic1027[922]))) {
InvokeC(GetC(R_945, "arms", ref _ic1027[947]), "forEach", ref _mc1258[139], Fn((V _arrowThis1612, int _argc1604, V a_1610, V i_1611, V _a1608, V _a1609, V[] _rest1605) => {
IC[] _ic1638 = _ic;
V WG_1613 = default;
V sd_1614 = default;
V Lf_1615 = default;
double av_1616 = 0;
double o_1617 = 0;
double co_1618 = 0;
double so_1619 = 0;
double om_1620 = 0;
double lm_1621 = 0;
double cw_1622 = 0;
double sw_1623 = 0;
double cl_1624 = 0;
double sl_1625 = 0;
V ro_1626 = default;
V ry0_1627 = default;
V rz0_1628 = default;
double xr_1629 = 0;
V rot_1630 = default;
V W3_1631 = default;
V P3_1632 = default;
Tup Nv_1633 = default;
double nd_1634 = 0;
Tup C_1635 = default;
double dC_1636 = 0;
V bz0_1637 = default;
WG_1613 = GetC(D_944, "wing", ref _ic1638[923]);
sd_1614 = GetC(a_1610, "side", ref _ic1638[924]);
Lf_1615 = (LtN(sd_1614, 0D) ? V.True : V.False);
av_1616 = H396((ToNum((Truthy(Lf_1615) ? GetC(P_942, "armL", ref _ic1638[925]) : GetC(P_942, "armR", ref _ic1638[926]))) - (ToNum((Truthy(Lf_1615) ? GetC(P_942, "hLy", ref _ic1638[927]) : GetC(P_942, "hRy", ref _ic1638[928]))) * 2D)), (-40D), 170D);
o_1617 = (ToNum((GetC(WG_1613, "out", ref _ic1638[929]) is var _t1639 && Truthy(_t1639) ? _t1639 : ((V)(0D)))) * D2R_11);
co_1618 = FdLibm.Cos(o_1617);
so_1619 = FdLibm.Sin(o_1617);
om_1620 = (ToNum(Add((GetC(WG_1613, "rest", ref _ic1638[930]) is var _t1640 && Truthy(_t1640) ? _t1640 : ((V)(0D))), ((V)(((90D - ToNum((GetC(WG_1613, "rest", ref _ic1638[931]) is var _t1641 && Truthy(_t1641) ? _t1641 : ((V)(0D))))) * H394((av_1616 / 60D))))))) * D2R_11);
lm_1621 = (((av_1616 > 30D) ? ((av_1616 - 30D) * 0.9) : ((av_1616 < 0D) ? (av_1616 * 0.4) : 0D)) * D2R_11);
cw_1622 = FdLibm.Cos(om_1620);
sw_1623 = FdLibm.Sin(om_1620);
cl_1624 = FdLibm.Cos(lm_1621);
sl_1625 = FdLibm.Sin(lm_1621);
{ V _t1642 = GetC(WG_1613, "root", ref _ic1638[932]);
{ V _t1643 = ListOf(_t1642);
{ V _t1644 = GetIdx(_t1643, 0D);
ro_1626 = _t1644; }
{ V _t1645 = GetIdx(_t1643, 1D);
ry0_1627 = _t1645; }
{ V _t1646 = GetIdx(_t1643, 2D);
rz0_1628 = _t1646; }
} }
xr_1629 = ((50D + (ToNum(sd_1614) * ToNum(ro_1626))) + (ToNum((Truthy(Lf_1615) ? GetC(P_942, "hLx", ref _ic1638[933]) : ((V)((-ToNum(GetC(P_942, "hRx", ref _ic1638[934]))))))) * 0.3));
rot_1630 = FnTup((V _arrowThis1656, int _argc1647, V x0_1653, V y0_1654, V z0_1655, V _a1652, V[] _rest1648) => {
double x1_1657 = 0;
double z1_1658 = 0;
x1_1657 = ((ToNum(x0_1653) * cw_1622) - ((ToNum(sd_1614) * ToNum(z0_1655)) * sw_1623));
z1_1658 = (((ToNum(sd_1614) * ToNum(x0_1653)) * sw_1623) + (ToNum(z0_1655) * cw_1622));
return new Tup(((V)(((x1_1657 * cl_1624) + ((ToNum(sd_1614) * ToNum(y0_1654)) * sl_1625)))), ((V)(((((-ToNum(sd_1614)) * x1_1657) * sl_1625) + (ToNum(y0_1654) * cl_1624)))), ((V)(z1_1658)));
return default;
}, 3, "", true);
W3_1631 = FnTup((V _arrowThis1668, int _argc1659, V A_1665, V B_1666, V bu_1667, V _a1664, V[] _rest1660) => {
V x_1669 = default;
V y_1670 = default;
V z_1671 = default;
{ Tup _t1672 = CallT(rot_1630, V.Undef, ((V)((ToNum(sd_1614) * ((ToNum(B_1666) * so_1619) + (ToNum(bu_1667) * co_1618))))), ((V)(((ToNum(B_1666) * co_1618) - (ToNum(bu_1667) * so_1619)))), ((V)((-ToNum(A_1665))))).Listed();
x_1669 = _t1672.Get(0);
y_1670 = _t1672.Get(1);
z_1671 = _t1672.Get(2);
}
return new Tup(Add(((V)(xr_1629)), x_1669), Add(ry0_1627, y_1670), Add(rz0_1628, z_1671));
return default;
}, 3, "", true);
P3_1632 = FnTup((V _arrowThis1681, int _argc1673, V A_1679, V B_1680, V _a1677, V _a1678, V[] _rest1674) => {
IC[] _ic1686 = _ic;
V x_1682 = default;
V y_1683 = default;
V z_1684 = default;
{ Tup _t1685 = CallT(W3_1631, V.Undef, A_1679, B_1680, ((V)((ToNum((GetC(WG_1613, "bulge", ref _ic1686[935]) is var _t1687 && Truthy(_t1687) ? _t1687 : ((V)(0D)))) * Max(0D, ((1D - Pow(((ToNum(A_1679) - 10D) / 12D), 2D)) - Pow(((ToNum(B_1680) - 3D) / 7D), 2D))))))).Listed();
x_1682 = _t1685.Get(0);
y_1683 = _t1685.Get(1);
z_1684 = _t1685.Get(2);
}
return CallT(glob_981, V.Undef, ((V)(((50D + ((ToNum(x_1682) - 50D) * cya_961)) + (ToNum(z_1684) * sya_962)))), y_1683);
return default;
}, 2, "", true);
Nv_1633 = CallT(rot_1630, V.Undef, ((V)((ToNum(sd_1614) * co_1618))), ((V)((-so_1619))), ((V)(0D)));
nd_1634 = (((-ToNum(Nv_1633.Get(0))) * sya_962) + (ToNum(Nv_1633.Get(2)) * cya_961));
C_1635 = CallT(W3_1631, V.Undef, ((V)(10D)), ((V)(3D)), ((V)(0D)));
dC_1636 = (((-(ToNum(C_1635.Get(0)) - 50D)) * sya_962) + (ToNum(C_1635.Get(2)) * cya_961));
bz0_1637 = (Truthy(GetC(D_944, "body3", ref _ic1638[938])) ? GetI(GetC(GetC(D_944, "body3", ref _ic1638[936]), "c", ref _ic1638[937]), 2) : ((V)(0D)));
Call(set_1003, V.Undef, GetK(GetC(E_946, "arms", ref _ic1638[939]), i_1611), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "wing", ref _ic1638[940]), P3_1632));
if (Truthy(GetC(E_946, "wingF", ref _ic1638[941]))) {
Call(set_1003, V.Undef, GetK(GetC(E_946, "wingF", ref _ic1638[942]), i_1611), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "wingF", ref _ic1638[943]), P3_1632));
Call(set_1003, V.Undef, GetK(GetC(E_946, "wingF", ref _ic1638[944]), i_1611), ((V)("opacity")), ((V)(H400((0.8 * H394(((System.Math.Abs(nd_1634) * 3D) - 0.3)))))));
}
Call(set_1003, V.Undef, GetK(GetC(E_946, "armT", ref _ic1638[945]), i_1611), ((V)("opacity")), ((V)(0D)));
SetK(keys_1009, ((V)((Truthy(i_1611) ? "armR" : "armL"))), ((V)((dC_1636 - (ToNum(bz0_1637) * cya_961)))));
SetK(GetC(I_941, "W", ref _ic1638[946]), ((V)((Truthy(Lf_1615) ? "pawL" : "pawR"))), Call(P3_1632, V.Undef, ((V)(19D)), ((V)(4D))));
return default;
}, 2, "", true));
} else {
InvokeC(GetC(R_945, "arms", ref _ic1027[996]), "forEach", ref _mc1258[142], Fn((V _arrowThis1696, int _argc1688, V a_1694, V i_1695, V _a1692, V _a1693, V[] _rest1689) => {
MC[] _mc1741 = _mc;
IC[] _ic1735 = _ic;
V Lf_1697 = default;
V av_1698 = default;
double @base_1699 = 0;
double wr_1700 = 0;
double ang_1701 = 0;
double c_1702 = 0;
double s_1703 = 0;
V px_1704 = default;
V py_1705 = default;
double vx_1706 = 0;
double vy_1707 = 0;
V mhx_1708 = default;
V mhy_1709 = default;
V hy_1710 = default;
V hz_1711 = default;
V cx_1712 = default;
V cy_1713 = default;
V z_1714 = default;
double sx_1715 = 0;
V sy0_1716 = default;
double ddx_1717 = 0;
double ddy_1718 = 0;
double len_1719 = 0;
double r0_1720 = 0;
double c0_1721 = 0;
double s0_1722 = 0;
V ax_1723 = default;
double PX_1724 = 0;
Tup Sw_1725 = default;
V Pw_1726 = default;
double mx_1727 = 0;
double my_1728 = 0;
double tx_1729 = 0;
double ty_1730 = 0;
V tl_1731 = default;
double nx_1732 = 0;
double ny_1733 = 0;
double bu_1734 = 0;
Lf_1697 = (LtN(GetC(a_1694, "side", ref _ic1735[948]), 0D) ? V.True : V.False);
av_1698 = (Truthy(Lf_1697) ? GetC(P_942, "armL", ref _ic1735[949]) : GetC(P_942, "armR", ref _ic1735[950]));
@base_1699 = (Truthy(Lf_1697) ? 20D : (-20D));
wr_1700 = H394((System.Math.Abs(ToNum(av_1698)) / 45D));
ang_1701 = (ToNum(Add((Truthy(Lf_1697) ? GetC(P_942, "armL", ref _ic1735[951]) : ((V)((-ToNum(GetC(P_942, "armR", ref _ic1735[952])))))), ((V)(((@base_1699 - ToNum(GetI(GetC(a_1694, "e", ref _ic1735[953]), 4))) * wr_1700))))) * D2R_11);
c_1702 = FdLibm.Cos(ang_1701);
s_1703 = FdLibm.Sin(ang_1701);
{ V _t1736 = GetC(a_1694, "pivot", ref _ic1735[954]);
{ V _t1737 = ListOf(_t1736);
{ V _t1738 = GetIdx(_t1737, 0D);
px_1704 = _t1738; }
{ V _t1739 = GetIdx(_t1737, 1D);
py_1705 = _t1739; }
} }
vx_1706 = (ToNum(GetI(GetC(a_1694, "e", ref _ic1735[955]), 0)) - ToNum(px_1704));
vy_1707 = (ToNum(GetI(GetC(a_1694, "e", ref _ic1735[956]), 1)) - ToNum(py_1705));
{ Tup _t1740 = (Truthy(GetC(I_941, "mapHand", ref _ic1735[957])) ? Tup.Of(InvokeC(I_941, "mapHand", ref _mc1741[140], (Truthy(Lf_1697) ? GetC(P_942, "hLx", ref _ic1735[958]) : ((V)((-ToNum(GetC(P_942, "hRx", ref _ic1735[959])))))), (Truthy(Lf_1697) ? GetC(P_942, "hLy", ref _ic1735[960]) : GetC(P_942, "hRy", ref _ic1735[961])))) : new Tup(((V)((ToNum((Truthy(Lf_1697) ? GetC(P_942, "hLx", ref _ic1735[962]) : ((V)((-ToNum(GetC(P_942, "hRx", ref _ic1735[963]))))))) * ToNum((GetC(I_941, "hkx", ref _ic1735[964]) is var _t1742 && Truthy(_t1742) ? _t1742 : ((V)(1D))))))), (Truthy(Lf_1697) ? GetC(P_942, "hLy", ref _ic1735[965]) : GetC(P_942, "hRy", ref _ic1735[966])))).Listed();
mhx_1708 = _t1740.Get(0);
mhy_1709 = _t1740.Get(1);
}
hy_1710 = mhy_1709;
hz_1711 = (Truthy(Lf_1697) ? GetC(P_942, "hLz", ref _ic1735[967]) : GetC(P_942, "hRz", ref _ic1735[968]));
cx_1712 = Add(Add(Add(((V)((ToNum(Add(px_1704, ((V)((vx_1706 * c_1702))))) - (vy_1707 * s_1703)))), (Truthy(Lf_1697) ? mhx_1708 : ((V)((-ToNum(mhx_1708)))))), ((V)((ToNum((GetC(I_941, "ed", ref _ic1735[969]) is var _t1743 && Truthy(_t1743) ? _t1743 : ((V)(0D)))) * 0.35)))), ((V)((Truthy(GetC(I_941, "mapHand", ref _ic1735[971])) ? ((ToNum(GetC(a_1694, "side", ref _ic1735[970])) * 7D) * wr_1700) : 0D))));
cy_1713 = Add(Add(Add(py_1705, ((V)((vx_1706 * s_1703)))), ((V)((vy_1707 * c_1702)))), hy_1710);
z_1714 = Add(Add((!GetC(D_944, "armZ", ref _ic1735[973]).IsNullish ? GetC(D_944, "armZ", ref _ic1735[972]) : ((V)(9D))), hz_1711), ((V)((Max(0D, (-ToNum(hy_1710))) * 0.25))));
sx_1715 = (ToNum(px_1704) - (ToNum(GetC(a_1694, "side", ref _ic1735[974])) * 1.2));
sy0_1716 = Add(py_1705, ((V)(1.5)));
ddx_1717 = (ToNum(cx_1712) - sx_1715);
ddy_1718 = (ToNum(cy_1713) - ToNum(sy0_1716));
len_1719 = Hypot(ddx_1717, ddy_1718);
r0_1720 = ((ToNum(GetI(GetC(a_1694, "e", ref _ic1735[975]), 4)) * D2R_11) + ang_1701);
if ((len_1719 > 9D)) {
double want_1744 = 0;
double df_1745 = 0;
want_1744 = (FdLibm.Atan2(ddy_1718, ddx_1717) - (System.Math.PI / 2D));
df_1745 = (want_1744 - r0_1720);
df_1745 = ((((df_1745 % TAU_12) + (TAU_12 * 1.5)) % TAU_12) - System.Math.PI);
r0_1720 = (r0_1720 + (df_1745 * H394(((len_1719 - 9D) / 8D))));
}
c0_1721 = FdLibm.Cos(r0_1720);
s0_1722 = FdLibm.Sin(r0_1720);
ax_1723 = InvokeC(Arr(Arr(((V)((ToNum(GetI(GetC(a_1694, "e", ref _ic1735[976]), 2)) * c0_1721))), ((V)((ToNum(GetI(GetC(a_1694, "e", ref _ic1735[977]), 2)) * s0_1722))), ((V)(0D))), Arr(((V)(((-ToNum(GetI(GetC(a_1694, "e", ref _ic1735[978]), 3))) * s0_1722))), ((V)((ToNum(GetI(GetC(a_1694, "e", ref _ic1735[979]), 3)) * c0_1721))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), (GetC(D_944, "armD", ref _ic1735[980]) is var _t1760 && Truthy(_t1760) ? _t1760 : ((V)(6.5))))), "map", ref _mc1741[141], FnTup((V _arrowThis1759, int _argc1746, V _a1748, V _a1749, V _a1750, V _a1751, V[] _rest1747) => {
V x_1754 = default;
V y_1756 = default;
V zz_1758 = default;
{ V _t1752 = ListOf(_a1748);
{ V _t1753 = GetIdx(_t1752, 0D);
x_1754 = _t1753; }
{ V _t1755 = GetIdx(_t1752, 1D);
y_1756 = _t1755; }
{ V _t1757 = GetIdx(_t1752, 2D);
zz_1758 = _t1757; }
}
return new Tup(((V)(((ToNum(x_1754) * cya_961) + (ToNum(zz_1758) * sya_962)))), y_1756);
}, 1, "", true));
PX_1724 = ((50D + ((ToNum(cx_1712) - 50D) * cya_961)) + (ToNum(z_1714) * sya_962));
Call(set_1003, V.Undef, GetK(GetC(E_946, "arms", ref _ic1735[981]), i_1695), ((V)("d")), Call(toD_27, V.Undef, Call(ellAx1_33, V.Undef, ((V)(PX_1724)), cy_1713, ax_1723), glob_981));
SetK(keys_1009, ((V)((Truthy(i_1695) ? "armR" : "armL"))), ((V)((((-(ToNum(cx_1712) - 50D)) * sya_962) + (ToNum(z_1714) * cya_961)))));
if (!GetC(D_944, "armCut", ref _ic1735[982]).IsNullish) {
double rf_1761 = 0;
V ab_1762 = default;
rf_1761 = (((-(ToNum(GetI(GetC(a_1694, "e", ref _ic1735[983]), 0)) - 50D)) * sya_962) + (ToNum((!GetC(D_944, "armZ", ref _ic1735[985]).IsNullish ? GetC(D_944, "armZ", ref _ic1735[984]) : ((V)(9D)))) * cya_961));
ab_1762 = (GetC(I_941, "aBk", ref _ic1735[986]) is var _t1763 && Truthy(_t1763) ? _t1763 : SetC(I_941, "aBk", Arr(((V)(0D)), ((V)(0D))), ref _ic1735[987]));
if (Truthy(GetK(ab_1762, i_1695))) {
if (Gt(((V)(rf_1761)), Add(GetC(D_944, "armCut", ref _ic1735[988]), ((V)(0.6))))) {
SetK(ab_1762, i_1695, ((V)(0D)));
}
} else {
if ((rf_1761 < (ToNum(GetC(D_944, "armCut", ref _ic1735[989])) - 0.6))) {
SetK(ab_1762, i_1695, ((V)(1D)));
}
}
if (Truthy(GetK(ab_1762, i_1695))) {
SetK(keys_1009, ((V)((Truthy(i_1695) ? "armR" : "armL"))), ((V)(Min(ToNum(GetK(keys_1009, ((V)((Truthy(i_1695) ? "armR" : "armL"))))), 0.3))));
}
}
Sw_1725 = CallT(glob_981, V.Undef, ((V)(((50D + ((sx_1715 - 50D) * cya_961)) + (4D * sya_962)))), sy0_1716);
Pw_1726 = Call(glob_981, V.Undef, ((V)(PX_1724)), cy_1713);
mx_1727 = (ToNum(Add(Sw_1725.Get(0), GetI(Pw_1726, 0))) / 2D);
my_1728 = (ToNum(Add(Sw_1725.Get(1), GetI(Pw_1726, 1))) / 2D);
tx_1729 = (ToNum(GetI(Pw_1726, 0)) - ToNum(Sw_1725.Get(0)));
ty_1730 = (ToNum(GetI(Pw_1726, 1)) - ToNum(Sw_1725.Get(1)));
tl_1731 = (((V)(Hypot(tx_1729, ty_1730))) is var _t1764 && Truthy(_t1764) ? _t1764 : ((V)(1D)));
nx_1732 = ((-ty_1730) / ToNum(tl_1731));
ny_1733 = (tx_1729 / ToNum(tl_1731));
if (((nx_1732 * ToNum(GetC(a_1694, "side", ref _ic1735[990]))) < 0D)) {
nx_1732 = (-nx_1732);
ny_1733 = (-ny_1733);
}
bu_1734 = (Max(0D, (ToNum(tl_1731) - 10D)) * 0.18);
Call(set_1003, V.Undef, GetK(GetC(E_946, "armT", ref _ic1735[991]), i_1695), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H400(ToNum(Sw_1725.Get(0)))).S(" ").N(H400(ToNum(Sw_1725.Get(1)))).S(" Q").N(H400((mx_1727 + (nx_1732 * bu_1734)))).S(" ").N(H400((my_1728 + (ny_1733 * bu_1734)))).S(" ").N(H400(ToNum(GetI(Pw_1726, 0)))).S(" ").N(H400(ToNum(GetI(Pw_1726, 1)))).End())));
Call(set_1003, V.Undef, GetK(GetC(E_946, "armT", ref _ic1735[992]), i_1695), ((V)("stroke-width")), ((V)(H400((9.5 * System.Math.Sqrt(((1D + (sq_975 * 0.4)) * sy_976)))))));
Call(set_1003, V.Undef, GetK(GetC(E_946, "armT", ref _ic1735[993]), i_1695), ((V)("opacity")), ((V)(H400((H394(((len_1719 - 7.5) / 5D)) * (1D - H396(ToNum((GetC(P_942, "noArm", ref _ic1735[994]) is var _t1765 && Truthy(_t1765) ? _t1765 : ((V)(0D)))), 0D, 1D)))))));
SetK(GetC(I_941, "W", ref _ic1735[995]), ((V)((Truthy(Lf_1697) ? "pawL" : "pawR"))), Pw_1726);
return default;
}, 2, "", true));
}
{
V b_1766 = default;
double wa_1767 = 0;
double cu_1768 = 0;
double dnk_1769 = 0;
V T3_1770 = default;
V sp3_1771 = default;
double tw_1772 = 0;
b_1766 = GetI(GetC(R_945, "tail", ref _ic1027[997]), 0);
wa_1767 = (ToNum(GetC(P_942, "wag", ref _ic1027[998])) * D2R_11);
cu_1768 = ((ToNum(GetC(P_942, "curl", ref _ic1027[999])) * 40D) * D2R_11);
dnk_1769 = ((SEqS(GetC(I_941, "key", ref _ic1027[1001]), "mittens") || SEqS(GetC(I_941, "key", ref _ic1027[1002]), "duchess")) ? (H396((ToNum((GetC(P_942, "wd", ref _ic1027[1000]) is var _t1773 && Truthy(_t1773) ? _t1773 : ((V)(0D)))) * 1.6), 0D, 1D) * 1.4) : 0D);
T3_1770 = (!(!(Truthy(GetC(D_944, "tail3", ref _ic1027[1003])))) ? V.True : V.False);
sp3_1771 = InvokeC(GetC(R_945, "tail", ref _ic1027[1005]), "map", ref _mc1258[143], FnTup((V _arrowThis1789, int _argc1774, V _a1776, V _a1777, V _a1778, V _a1779, V[] _rest1775) => {
IC[] _ic1803 = _ic;
double th_1790 = 0;
double c_1791 = 0;
double sn_1792 = 0;
double vx_1793 = 0;
double vy_1794 = 0;
double X_1795 = 0;
V Y_1796 = default;
V Z_1797 = default;
V x_1782 = default;
V y_1784 = default;
V s_1786 = default;
V z_1788 = default;
{ V _t1780 = ListOf(_a1776);
{ V _t1781 = GetIdx(_t1780, 0D);
x_1782 = _t1781; }
{ V _t1783 = GetIdx(_t1780, 1D);
y_1784 = _t1783; }
{ V _t1785 = GetIdx(_t1780, 2D);
s_1786 = _t1785; }
{ V _t1787 = GetIdx(_t1780, 3D);
z_1788 = _t1787; }
}
th_1790 = ((((Truthy(T3_1770) ? (wa_1767 * 0.3) : wa_1767) * Pow(ToNum(s_1786), 1.2)) - (cu_1768 * Pow(ToNum(s_1786), 1.6))) + (dnk_1769 * Pow(ToNum(s_1786), 1.1)));
c_1791 = FdLibm.Cos(th_1790);
sn_1792 = FdLibm.Sin(th_1790);
vx_1793 = (ToNum(x_1782) - ToNum(GetI(b_1766, 0)));
vy_1794 = (ToNum(y_1784) - ToNum(GetI(b_1766, 1)));
X_1795 = (ToNum(Add(GetI(b_1766, 0), ((V)((vx_1793 * c_1791))))) - (vy_1794 * sn_1792));
Y_1796 = Add(Add(GetI(b_1766, 1), ((V)((vx_1793 * sn_1792)))), ((V)((vy_1794 * c_1791))));
Z_1797 = z_1788;
if (Truthy(T3_1770)) {
double ty_1798 = 0;
double cw_1799 = 0;
double sw_1800 = 0;
double ux_1801 = 0;
double uz_1802 = 0;
ty_1798 = ((wa_1767 * ToNum((GetC(D_944, "tailWag", ref _ic1803[1004]) is var _t1804 && Truthy(_t1804) ? _t1804 : ((V)(1.3))))) * Pow(ToNum(s_1786), 1.1));
cw_1799 = FdLibm.Cos(ty_1798);
sw_1800 = FdLibm.Sin(ty_1798);
ux_1801 = (X_1795 - ToNum(GetI(b_1766, 0)));
uz_1802 = (ToNum(Z_1797) - ToNum(GetI(b_1766, 3)));
X_1795 = (ToNum(Add(GetI(b_1766, 0), ((V)((ux_1801 * cw_1799))))) - (uz_1802 * sw_1800));
Z_1797 = Add(Add(GetI(b_1766, 3), ((V)((ux_1801 * sw_1800)))), ((V)((uz_1802 * cw_1799))));
}
return CallT(byw_1001, V.Undef, ((V)(X_1795)), Y_1796, Z_1797);
return default;
}, 1, "", true));
tw_1772 = (ToNum((GetC(D_944, "tailK", ref _ic1027[1006]) is var _t1805 && Truthy(_t1805) ? _t1805 : ((V)(7D)))) * System.Math.Sqrt(((1D + (sq_975 * 0.5)) * sy_976)));
Call(set_1003, V.Undef, GetC(E_946, "tail", ref _ic1027[1007]), ((V)("d")), Call(smoothD_28, V.Undef, sp3_1771));
Call(set_1003, V.Undef, GetC(E_946, "tail", ref _ic1027[1008]), ((V)("stroke-width")), ((V)(H400(((tw_1772 * ToNum((GetC(D_944, "tailW", ref _ic1027[1009]) is var _t1806 && Truthy(_t1806) ? _t1806 : ((V)(7D))))) / 7D)))));
Call(set_1003, V.Undef, GetC(E_946, "tailH", ref _ic1027[1010]), ((V)("d")), Call(smoothD_28, V.Undef, InvokeC(InvokeC(sp3_1771, "slice", ref _mc1258[144], ((V)(0D)), ((V)((-1D)))), "map", ref _mc1258[145], FnTup((V _arrowThis1814, int _argc1807, V p_1813, V _a1810, V _a1811, V _a1812, V[] _rest1808) => {
return new Tup(((V)((ToNum(GetI(p_1813, 0)) - (tw_1772 * 0.16)))), ((V)((ToNum(GetI(p_1813, 1)) - (tw_1772 * 0.18)))));
}, 1, "", true))));
Call(set_1003, V.Undef, GetC(E_946, "tailH", ref _ic1027[1011]), ((V)("stroke-width")), ((V)(H400((((tw_1772 * ToNum((GetC(D_944, "tailW", ref _ic1027[1012]) is var _t1815 && Truthy(_t1815) ? _t1815 : ((V)(7D))))) / 7D) * ToNum((GetC(D_944, "tailHLW", ref _ic1027[1013]) is var _t1816 && Truthy(_t1816) ? _t1816 : ((V)(0.3)))))))));
if (Truthy(GetC(E_946, "tailF", ref _ic1027[1014]))) {
V wb_1817 = default;
V wt_1818 = default;
V n_1819 = default;
V hwAt_1820 = default;
V NR_1821 = default;
double dn_1822 = 0;
V L_1823 = default;
V Rr_1824 = default;
V tp_1825 = default;
V tq_1826 = default;
double ux_1827 = 0;
double uy_1828 = 0;
V ul_1829 = default;
V hT_1830 = default;
V cap_1831 = default;
V s0_1832 = default;
V s1_1833 = default;
double vx0_1834 = 0;
double vy0_1835 = 0;
V vl0_1836 = default;
V h0_1837 = default;
double nx0_1838 = 0;
double ny0_1839 = 0;
V @base_1840 = default;
V fd_1841 = default;
V mid_1842 = default;
V Rx_1843 = default;
{ V _t1844 = GetC(D_944, "tailTaper", ref _ic1027[1015]);
{ V _t1845 = ListOf(_t1844);
{ V _t1846 = GetIdx(_t1845, 0D);
wb_1817 = _t1846; }
{ V _t1847 = GetIdx(_t1845, 1D);
wt_1818 = _t1847; }
} }
n_1819 = GetLen(sp3_1771);
hwAt_1820 = Fn((V _arrowThis1855, int _argc1848, V i_1854, V _a1851, V _a1852, V _a1853, V[] _rest1849) => {
return ((V)(((tw_1772 * ToNum(Add(wb_1817, ((V)(((ToNum(wt_1818) - ToNum(wb_1817)) * Pow((ToNum(i_1854) / (ToNum(n_1819) - 1D)), 0.85))))))) * (1D + (0.14 * (1D - H394(((ToNum(i_1854) / (ToNum(n_1819) - 1D)) / 0.3))))))));
}, 1, "", true);
NR_1821 = InvokeC(sp3_1771, "map", ref _mc1258[146], FnTup((V _arrowThis1864, int _argc1856, V p_1862, V i_1863, V _a1860, V _a1861, V[] _rest1857) => {
V a_1865 = default;
V b_1866 = default;
double dx_1867 = 0;
double dy_1868 = 0;
V l_1869 = default;
a_1865 = GetIdx(sp3_1771, Max(0D, (ToNum(i_1863) - 1D)));
b_1866 = GetIdx(sp3_1771, Min((ToNum(n_1819) - 1D), ToNum(Add(i_1863, ((V)(1D))))));
dx_1867 = (ToNum(GetI(b_1866, 0)) - ToNum(GetI(a_1865, 0)));
dy_1868 = (ToNum(GetI(b_1866, 1)) - ToNum(GetI(a_1865, 1)));
l_1869 = (((V)(Hypot(dx_1867, dy_1868))) is var _t1870 && Truthy(_t1870) ? _t1870 : ((V)(1D)));
return new Tup(((V)(((-dy_1868) / ToNum(l_1869)))), ((V)((dx_1867 / ToNum(l_1869)))));
return default;
}, 2, "", true));
dn_1822 = (GeN(InvokeC(NR_1821, "reduce", ref _mc1258[147], Fn((V _arrowThis1879, int _argc1871, V q_1877, V v_1878, V _a1875, V _a1876, V[] _rest1872) => {
return Add(q_1877, GetI(v_1878, 1));
}, 2, "", true), ((V)(0D))), 0D) ? 1D : (-1D));
L_1823 = InvokeC(sp3_1771, "map", ref _mc1258[148], FnTup((V _arrowThis1888, int _argc1880, V p_1886, V i_1887, V _a1884, V _a1885, V[] _rest1881) => {
return new Tup(((V)((ToNum(GetI(p_1886, 0)) - ((ToNum(GetI(GetK(NR_1821, i_1887), 0)) * ToNum(Call(hwAt_1820, V.Undef, i_1887))) * dn_1822)))), ((V)((ToNum(GetI(p_1886, 1)) - ((ToNum(GetI(GetK(NR_1821, i_1887), 1)) * ToNum(Call(hwAt_1820, V.Undef, i_1887))) * dn_1822)))));
}, 2, "", true));
Rr_1824 = InvokeC(sp3_1771, "map", ref _mc1258[149], FnTup((V _arrowThis1897, int _argc1889, V p_1895, V i_1896, V _a1893, V _a1894, V[] _rest1890) => {
return new Tup(Add(GetI(p_1895, 0), ((V)(((ToNum(GetI(GetK(NR_1821, i_1896), 0)) * ToNum(Call(hwAt_1820, V.Undef, i_1896))) * dn_1822)))), Add(GetI(p_1895, 1), ((V)(((ToNum(GetI(GetK(NR_1821, i_1896), 1)) * ToNum(Call(hwAt_1820, V.Undef, i_1896))) * dn_1822)))));
}, 2, "", true));
tp_1825 = GetIdx(sp3_1771, (ToNum(n_1819) - 1D));
tq_1826 = GetIdx(sp3_1771, (ToNum(n_1819) - 2D));
ux_1827 = (ToNum(GetI(tp_1825, 0)) - ToNum(GetI(tq_1826, 0)));
uy_1828 = (ToNum(GetI(tp_1825, 1)) - ToNum(GetI(tq_1826, 1)));
ul_1829 = (((V)(Hypot(ux_1827, uy_1828))) is var _t1898 && Truthy(_t1898) ? _t1898 : ((V)(1D)));
hT_1830 = Call(hwAt_1820, V.Undef, ((V)((ToNum(n_1819) - 1D))));
cap_1831 = InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "map", ref _mc1258[150], FnTup((V _arrowThis1906, int _argc1899, V f_1905, V _a1902, V _a1903, V _a1904, V[] _rest1900) => {
double t_1907 = 0;
double nx_1908 = 0;
double ny_1909 = 0;
t_1907 = (ToNum(f_1905) * System.Math.PI);
nx_1908 = (ToNum(GetI(GetIdx(NR_1821, (ToNum(n_1819) - 1D)), 0)) * dn_1822);
ny_1909 = (ToNum(GetI(GetIdx(NR_1821, (ToNum(n_1819) - 1D)), 1)) * dn_1822);
return new Tup(Add(GetI(tp_1825, 0), ((V)(((((ux_1827 / ToNum(ul_1829)) * FdLibm.Sin(t_1907)) - (nx_1908 * FdLibm.Cos(t_1907))) * ToNum(hT_1830))))), Add(GetI(tp_1825, 1), ((V)(((((uy_1828 / ToNum(ul_1829)) * FdLibm.Sin(t_1907)) - (ny_1909 * FdLibm.Cos(t_1907))) * ToNum(hT_1830))))));
return default;
}, 1, "", true));
s0_1832 = GetI(sp3_1771, 0);
s1_1833 = GetI(sp3_1771, 2);
vx0_1834 = (ToNum(GetI(s1_1833, 0)) - ToNum(GetI(s0_1832, 0)));
vy0_1835 = (ToNum(GetI(s1_1833, 1)) - ToNum(GetI(s0_1832, 1)));
vl0_1836 = (((V)(Hypot(vx0_1834, vy0_1835))) is var _t1910 && Truthy(_t1910) ? _t1910 : ((V)(1D)));
h0_1837 = Call(hwAt_1820, V.Undef, ((V)(0D)));
nx0_1838 = (ToNum(GetI(GetI(NR_1821, 0), 0)) * dn_1822);
ny0_1839 = (ToNum(GetI(GetI(NR_1821, 0), 1)) * dn_1822);
@base_1840 = InvokeC(Arr(((V)(0.2)), ((V)(0.4)), ((V)(0.6)), ((V)(0.8))), "map", ref _mc1258[151], FnTup((V _arrowThis1918, int _argc1911, V f_1917, V _a1914, V _a1915, V _a1916, V[] _rest1912) => {
double t_1919 = 0;
t_1919 = (ToNum(f_1917) * System.Math.PI);
return new Tup(Add(GetI(s0_1832, 0), ((V)((((nx0_1838 * FdLibm.Cos(t_1919)) - (((vx0_1834 / ToNum(vl0_1836)) * FdLibm.Sin(t_1919)) * 0.55)) * ToNum(h0_1837))))), Add(GetI(s0_1832, 1), ((V)((((ny0_1839 * FdLibm.Cos(t_1919)) - (((vy0_1835 / ToNum(vl0_1836)) * FdLibm.Sin(t_1919)) * 0.55)) * ToNum(h0_1837))))));
return default;
}, 1, "", true));
fd_1841 = Call(closedD_31, V.Undef, InvokeC(L_1823, "concat", ref _mc1258[154], cap_1831, InvokeC(InvokeC(Rr_1824, "slice", ref _mc1258[152]), "reverse", ref _mc1258[153]), @base_1840));
Call(set_1003, V.Undef, GetC(E_946, "tailF", ref _ic1027[1016]), ((V)("d")), fd_1841);
Call(set_1003, V.Undef, GetC(E_946, "tailSC", ref _ic1027[1017]), ((V)("d")), fd_1841);
mid_1842 = InvokeC(sp3_1771, "map", ref _mc1258[155], FnTup((V _arrowThis1928, int _argc1920, V p_1926, V i_1927, V _a1924, V _a1925, V[] _rest1921) => {
return new Tup(Add(GetI(p_1926, 0), ((V)((((ToNum(GetI(GetK(NR_1821, i_1927), 0)) * ToNum(Call(hwAt_1820, V.Undef, i_1927))) * dn_1822) * 0.25)))), Add(GetI(p_1926, 1), ((V)((((ToNum(GetI(GetK(NR_1821, i_1927), 1)) * ToNum(Call(hwAt_1820, V.Undef, i_1927))) * dn_1822) * 0.25)))));
}, 2, "", true));
Rx_1843 = InvokeC(sp3_1771, "map", ref _mc1258[156], FnTup((V _arrowThis1937, int _argc1929, V p_1935, V i_1936, V _a1933, V _a1934, V[] _rest1930) => {
return new Tup(Add(GetI(p_1935, 0), ((V)((((ToNum(GetI(GetK(NR_1821, i_1936), 0)) * ToNum(Call(hwAt_1820, V.Undef, i_1936))) * dn_1822) * 1.5)))), Add(GetI(p_1935, 1), ((V)((((ToNum(GetI(GetK(NR_1821, i_1936), 1)) * ToNum(Call(hwAt_1820, V.Undef, i_1936))) * dn_1822) * 1.5)))));
}, 2, "", true));
Call(set_1003, V.Undef, GetC(E_946, "tailS", ref _ic1027[1018]), ((V)("d")), Call(closedD_31, V.Undef, InvokeC(InvokeC(mid_1842, "slice", ref _mc1258[159], ((V)(1D)), ((V)((ToNum(n_1819) - 1D)))), "concat", ref _mc1258[160], InvokeC(InvokeC(Rx_1843, "slice", ref _mc1258[157], ((V)(1D)), ((V)((ToNum(n_1819) - 1D)))), "reverse", ref _mc1258[158]))));
InvokeC(InvokeC(Arr(GetC(E_946, "tail", ref _ic1027[1022]), GetC(E_946, "tailH", ref _ic1027[1023])), "concat", ref _mc1258[161], GetC(E_946, "tailT", ref _ic1027[1021])), "forEach", ref _mc1258[162], Fn((V _arrowThis1945, int _argc1938, V e_1944, V _a1941, V _a1942, V _a1943, V[] _rest1939) => {
IC[] _ic1946 = _ic;
return SetC(GetC(e_1944, "style", ref _ic1946[1019]), "display", ((V)("none")), ref _ic1946[1020]);
}, 1, "", true));
}
if (Truthy(GetC(E_946, "tailT", ref _ic1027[1024]))) {
V r0_1947 = default;
V r1_1948 = default;
double dx_1949 = 0;
double dy_1950 = 0;
V dl_1951 = default;
InvokeC(Arr(Arr(((V)(1.55)), ((V)(6D))), Arr(((V)(1.25)), ((V)(10D)))), "forEach", ref _mc1258[164], Fn((V _arrowThis1964, int _argc1952, V _a1954, V i_1958, V _a1956, V _a1957, V[] _rest1953) => {
MC[] _mc1966 = _mc;
IC[] _ic1965 = _ic;
V k_1961 = default;
V n_1963 = default;
{ V _t1959 = ListOf(_a1954);
{ V _t1960 = GetIdx(_t1959, 0D);
k_1961 = _t1960; }
{ V _t1962 = GetIdx(_t1959, 1D);
n_1963 = _t1962; }
}
Call(set_1003, V.Undef, GetK(GetC(E_946, "tailT", ref _ic1965[1025]), i_1958), ((V)("d")), Call(smoothD_28, V.Undef, InvokeC(sp3_1771, "slice", ref _mc1966[163], ((V)(0D)), n_1963)));
Call(set_1003, V.Undef, GetK(GetC(E_946, "tailT", ref _ic1965[1026]), i_1958), ((V)("stroke-width")), ((V)(H400((tw_1772 * ToNum(k_1961))))));
return default;
}, 2, "", true));
r0_1947 = GetI(sp3_1771, 0);
r1_1948 = GetI(sp3_1771, 2);
dx_1949 = (ToNum(GetI(r1_1948, 0)) - ToNum(GetI(r0_1947, 0)));
dy_1950 = (ToNum(GetI(r1_1948, 1)) - ToNum(GetI(r0_1947, 1)));
dl_1951 = (((V)(Hypot(dx_1949, dy_1950))) is var _t1967 && Truthy(_t1967) ? _t1967 : ((V)(1D)));
Call(set_1003, V.Undef, GetC(E_946, "tailB", ref _ic1027[1027]), ((V)("cx")), ((V)(H400(ToNum(Add(GetI(r0_1947, 0), ((V)((((dx_1949 / ToNum(dl_1951)) * tw_1772) * 0.3)))))))));
Call(set_1003, V.Undef, GetC(E_946, "tailB", ref _ic1027[1028]), ((V)("cy")), ((V)(H400(ToNum(Add(GetI(r0_1947, 1), ((V)((((dy_1950 / ToNum(dl_1951)) * tw_1772) * 0.3)))))))));
Call(set_1003, V.Undef, GetC(E_946, "tailB", ref _ic1027[1029]), ((V)("rx")), ((V)(H400((tw_1772 * 1.12)))));
Call(set_1003, V.Undef, GetC(E_946, "tailB", ref _ic1027[1030]), ((V)("ry")), ((V)(H400((tw_1772 * 0.95)))));
Call(set_1003, V.Undef, GetC(E_946, "tailB", ref _ic1027[1031]), ((V)("opacity")), ((V)(H400(H394((((-0.15) - cyb_964) / 0.5))))));
}
if (Truthy(GetC(D_944, "tail", ref _ic1027[1032]))) {
SetC(keys_1009, "tail", (Truthy(T3_1770) ? Call(bywZ_1002, V.Undef, ((V)(64D)), ((V)((-22D)))) : Call(bywZ_1002, V.Undef, ((V)(66D)), ((V)((-12D))))), ref _ic1027[1033]);
}
SetC(keys_1009, "collar", ((V)(1.5)), ref _ic1027[1034]);
if (Truthy(GetC(D_944, "mane", ref _ic1027[1035]))) {
SetC(keys_1009, "mane", ((V)((-30D))), ref _ic1027[1036]);
SetC(keys_1009, "maneF", ((V)(1.3)), ref _ic1027[1037]);
if (Truthy(GetC(E_946, "coat", ref _ic1027[1038]))) {
SetC(keys_1009, "coatB", ((V)(0.6)), ref _ic1027[1039]);
}
}
if (Truthy(GetC(D_944, "pup", ref _ic1027[1040]))) {
SetC(keys_1009, "pup", ((V)(12D)), ref _ic1027[1041]);
}
SetC(GetC(I_941, "W", ref _ic1027[1042]), "tail", GetIdx(sp3_1771, (ToNum(GetLen(sp3_1771)) - 1D)), ref _ic1027[1043]);
}
MZ_1010 = (GetC(D_944, "muzzle", ref _ic1027[1044]) is var _t1968 && Truthy(_t1968) ? _t1968 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D))));
Call(set_1003, V.Undef, GetC(E_946, "muzzle", ref _ic1027[1045]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "muzzle", ref _ic1027[1046]), face_991));
Call(set_1003, V.Undef, GetC(E_946, "muzzle", ref _ic1027[1047]), ((V)("opacity")), ((V)(H400(ToNum(Call(zc_995, V.Undef, GetI(MZ_1010, 0), GetI(MZ_1010, 1)))))));
if (Truthy(GetC(E_946, "tufts", ref _ic1027[1048]))) {
InvokeC(GetC(D_944, "tufts", ref _ic1027[1067]), "forEach", ref _mc1258[170], Fn((V _arrowThis1977, int _argc1969, V T_1975, V i_1976, V _a1973, V _a1974, V[] _rest1970) => {
MC[] _mc2027 = _mc;
IC[] _ic2007 = _ic;
V cx_1978 = default;
V cy_1979 = default;
double dx_1980 = 0;
double dy_1981 = 0;
double q_1982 = 0;
double z0_1983 = 0;
double th0_1984 = 0;
double thN_1985 = 0;
double th_1986 = 0;
double fxs_1987 = 0;
double lf_1988 = 0;
Tup C0_1989 = default;
double hr2_1990 = 0;
double c2_1991 = 0;
double s2_1992 = 0;
double ct_1993 = 0;
V el_1994 = default;
V eb_1995 = default;
V TM_1996 = default;
V td_1997 = default;
Tup Hc_1998 = default;
double dC_1999 = 0;
V tr_2000 = default;
double f_2001 = 0;
double rho_2002 = 0;
double Rg_2003 = 0;
double ky_2004 = 0;
double o1_2005 = 0;
{ V _t2006 = GetC(T_1975, "c", ref _ic2007[1049]);
{ V _t2008 = ListOf(_t2006);
{ V _t2009 = GetIdx(_t2008, 0D);
cx_1978 = _t2009; }
{ V _t2010 = GetIdx(_t2008, 1D);
cy_1979 = _t2010; }
} }
dx_1980 = (ToNum(cx_1978) - ToNum(HX_949));
dy_1981 = (ToNum(cy_1979) - ToNum(HY_950));
q_1982 = ((1D - ((dx_1980 / ToNum(SR_952)) * (dx_1980 / ToNum(SR_952)))) - ((dy_1981 / ToNum(SRY_954)) * (dy_1981 / ToNum(SRY_954))));
z0_1983 = (ToNum(SR_952) * System.Math.Sqrt(Max(0.02, q_1982)));
th0_1984 = FdLibm.Atan2(dx_1980, z0_1983);
thN_1985 = (th0_1984 * 0.55);
th_1986 = (th0_1984 + yh_959);
fxs_1987 = ((0.64 + (0.36 * H396(FdLibm.Cos((thN_1985 + yh_959)), 0D, 1D))) / (0.64 + (0.36 * FdLibm.Cos(thN_1985))));
lf_1988 = (1D + (ToNum((GetC(T_1975, "lift", ref _ic2007[1050]) is var _t2011 && Truthy(_t2011) ? _t2011 : ((V)(0D)))) / ToNum(SR_952)));
C0_1989 = ((lf_1988 > 1D) ? CallT(sph_989, V.Undef, Add(HX_949, ((V)((dx_1980 * lf_1988)))), Add(HY_950, ((V)((dy_1981 * lf_1988)))), ((V)((z0_1983 * lf_1988)))) : CallT(sph_989, V.Undef, cx_1978, cy_1979));
hr2_1990 = ((ToNum(GetC(P_942, "htilt", ref _ic2007[1051])) * D2R_11) * 0.6);
c2_1991 = FdLibm.Cos(hr2_1990);
s2_1992 = FdLibm.Sin(hr2_1990);
ct_1993 = FdLibm.Cos(th_1986);
el_1994 = GetK(GetC(E_946, "tufts", ref _ic2007[1052]), i_1976);
eb_1995 = GetK(GetC(E_946, "tuftsB", ref _ic2007[1053]), i_1976);
TM_1996 = FnTup((V _arrowThis2020, int _argc2012, V x_2018, V y_2019, V _a2016, V _a2017, V[] _rest2013) => {
double lx_2021 = 0;
double ly_2022 = 0;
lx_2021 = ((ToNum(x_2018) - ToNum(cx_1978)) * fxs_1987);
ly_2022 = (ToNum(y_2019) - ToNum(cy_1979));
return new Tup(((V)((ToNum(Add(C0_1989.Get(0), ((V)((lx_2021 * c2_1991))))) - (ly_2022 * s2_1992)))), Add(Add(C0_1989.Get(1), ((V)((lx_2021 * s2_1992)))), ((V)((ly_2022 * c2_1991)))));
return default;
}, 2, "", true);
td_1997 = Call(toD_27, V.Undef, GetK(GetC(R_945, "tufts", ref _ic2007[1054]), i_1976), TM_1996);
Call(set_1003, V.Undef, el_1994, ((V)("d")), td_1997);
Call(set_1003, V.Undef, eb_1995, ((V)("d")), td_1997);
SetK((GetC(I_941, "tuftMap", ref _ic2007[1055]) is var _t2023 && Truthy(_t2023) ? _t2023 : SetC(I_941, "tuftMap", Arr(), ref _ic2007[1056])), i_1976, TM_1996);
if (Truthy((GetC(E_946, "tuftsW", ref _ic2007[1057]) is var _t2024 && !Truthy(_t2024) ? _t2024 : GetK(GetC(E_946, "tuftsW", ref _ic2007[1058]), i_1976)))) {
V Wt_2025 = default;
Wt_2025 = GetC(T_1975, "white", ref _ic2007[1059]);
Call(set_1003, V.Undef, GetK(GetC(E_946, "tuftsW", ref _ic2007[1060]), i_1976), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, Add(cx_1978, GetI(Wt_2025, 0)), Add(cy_1979, GetI(Wt_2025, 1)), GetI(Wt_2025, 2), GetI(Wt_2025, 2), ((V)(0D)), ((V)(10D))), TM_1996));
}
Hc_1998 = CallT(headT_987, V.Undef, HX_949, HY_950);
dC_1999 = Hypot((ToNum(C0_1989.Get(0)) - ToNum(Hc_1998.Get(0))), (ToNum(C0_1989.Get(1)) - ToNum(Hc_1998.Get(1))));
tr_2000 = (GetC(T_1975, "r", ref _ic2007[1061]) is var _t2026 && Truthy(_t2026) ? _t2026 : ((V)(9.5)));
f_2001 = H394(((0.26 - ct_1993) / 0.52));
rho_2002 = ((dC_1999 - ToNum(tr_2000)) + ((f_2001 * 2D) * ToNum(tr_2000)));
Rg_2003 = 60D;
ky_2004 = (ToNum(SRY_954) / ToNum(SR_952));
Call(set_1003, V.Undef, GetC(el_1994, "_g", ref _ic2007[1062]), ((V)("cx")), ((V)(H400(ToNum(Hc_1998.Get(0))))));
Call(set_1003, V.Undef, GetC(el_1994, "_g", ref _ic2007[1063]), ((V)("cy")), ((V)(H400(ToNum(Hc_1998.Get(1))))));
Call(set_1003, V.Undef, GetC(el_1994, "_g", ref _ic2007[1064]), ((V)("gradientTransform")), ((V)(JsStrBuf.Begin().S("translate(").N(H400(ToNum(Hc_1998.Get(0)))).S(" ").N(H400(ToNum(Hc_1998.Get(1)))).S(") scale(1 ").V(InvokeC(((V)(ky_2004)), "toFixed", ref _mc2027[165], ((V)(4D)))).S(") translate(").N(H400((-ToNum(Hc_1998.Get(0))))).S(" ").N(H400((-ToNum(Hc_1998.Get(1))))).S(")").End())));
o1_2005 = ((f_2001 > 0.001) ? H396((rho_2002 / Rg_2003), 0D, 1D) : 0D);
InvokeC(GetI(GetC(el_1994, "_s", ref _ic2007[1065]), 0), "setAttribute", ref _mc2027[167], ((V)("offset")), InvokeC(((V)(o1_2005)), "toFixed", ref _mc2027[166], ((V)(4D))));
InvokeC(GetI(GetC(el_1994, "_s", ref _ic2007[1066]), 1), "setAttribute", ref _mc2027[169], ((V)("offset")), InvokeC(((V)(((f_2001 > 0.001) ? H396(((rho_2002 + 1.8) / Rg_2003), 0D, 1D) : 0D))), "toFixed", ref _mc2027[168], ((V)(4D))));
Call(set_1003, V.Undef, el_1994, ((V)("opacity")), ((V)(1D)));
Call(set_1003, V.Undef, eb_1995, ((V)("opacity")), ((V)(H400(H394(((ct_1993 + 0.95) / 0.25))))));
return default;
}, 2, "", true));
}
InvokeC((GetC(E_946, "fx", ref _ic1027[1082]) is var _t2044 && Truthy(_t2044) ? _t2044 : Arr()), "forEach", ref _mc1258[171], Fn((V _arrowThis2036, int _argc2028, V el_2034, V i_2035, V _a2032, V _a2033, V[] _rest2029) => {
IC[] _ic2039 = _ic;
V fe_2037 = default;
V big_2038 = default;
fe_2037 = GetK(GetC(D_944, "faceExtra", ref _ic2039[1068]), i_2035);
big_2038 = (GetC(R_945, "fxBig", ref _ic2039[1069]) is var _t2040 && !Truthy(_t2040) ? _t2040 : GetK(GetC(R_945, "fxBig", ref _ic2039[1070]), i_2035));
Call(set_1003, V.Undef, el_2034, ((V)("d")), Call(toD_27, V.Undef, GetK(GetC(R_945, "fx", ref _ic2039[1071]), i_2035), (Truthy(GetC(fe_2037, "gloss", ref _ic2039[1074])) ? headT_987 : (Truthy(GetC(fe_2037, "hug", ref _ic2039[1073])) ? hugF_1000 : (Truthy((big_2038 is var _t2041 && !Truthy(_t2041) ? _t2041 : (!(Truthy(GetC(fe_2037, "sph", ref _ic2039[1072]))) ? V.True : V.False))) ? wrapF_993 : face_991)))));
Call(set_1003, V.Undef, el_2034, ((V)("opacity")), ((V)(H400((ToNum((GetC(fe_2037, "op", ref _ic2039[1075]) is var _t2042 && Truthy(_t2042) ? _t2042 : ((V)(1D)))) * ToNum((Truthy(GetC(fe_2037, "gloss", ref _ic2039[1081])) ? ((V)(1D)) : (Truthy(GetC(fe_2037, "hug", ref _ic2039[1080])) ? Call(zc_995, V.Undef, HX_949, GetI(GetK(GetC(R_945, "fxC", ref _ic2039[1076]), i_2035), 1)) : (Truthy((big_2038 is var _t2043 && !Truthy(_t2043) ? _t2043 : (!(Truthy(GetC(fe_2037, "sph", ref _ic2039[1079]))) ? V.True : V.False))) ? ((V)(1D)) : Call(zc_995, V.Undef, GetI(GetK(GetC(R_945, "fxC", ref _ic2039[1077]), i_2035), 0), GetI(GetK(GetC(R_945, "fxC", ref _ic2039[1078]), i_2035), 1)))))))))));
return default;
}, 2, "", true));
Call(set_1003, V.Undef, GetC(E_946, "stripes", ref _ic1027[1083]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "stripes", ref _ic1027[1084]), face_991));
Call(set_1003, V.Undef, GetC(E_946, "stripes", ref _ic1027[1085]), ((V)("opacity")), ((V)(H400(ToNum(Call(zc_995, V.Undef, ((V)(50D)), ((V)(21D))))))));
Call(set_1003, V.Undef, GetC(E_946, "back", ref _ic1027[1086]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "back", ref _ic1027[1087]), FnTup((V _arrowThis2053, int _argc2045, V x_2051, V y_2052, V _a2049, V _a2050, V[] _rest2046) => {
return CallT(sph_989, V.Undef, x_2051, y_2052, ((V)("b")));
}, 2, "", true)));
Call(set_1003, V.Undef, GetC(E_946, "back", ref _ic1027[1088]), ((V)("opacity")), ((V)(H400(ToNum(Call(zc_995, V.Undef, (Truthy(GetC(D_944, "backAt", ref _ic1027[1090])) ? GetI(GetC(D_944, "backAt", ref _ic1027[1089]), 0) : ((V)(50D))), (Truthy(GetC(D_944, "backAt", ref _ic1027[1092])) ? GetI(GetC(D_944, "backAt", ref _ic1027[1091]), 1) : ((V)(23D))), ((V)("b"))))))));
if (Truthy(GetC(E_946, "snout", ref _ic1027[1093]))) {
V S0_2054 = default;
V la_2055 = default;
V lb_2056 = default;
V lc_2057 = default;
double dx_2058 = 0;
double dy_2059 = 0;
double q_2060 = 0;
V z0_2061 = default;
V pv_2062 = default;
V dep_2063 = default;
Tup C_2064 = default;
V ux_2065 = default;
V A_2066 = default;
double sv_2067 = 0;
double svv_2068 = 0;
V N0_2069 = default;
V nz_2070 = default;
double ny_2071 = 0;
Tup NC_2072 = default;
V na_2073 = default;
V nb_2074 = default;
V nc_2075 = default;
Tup HC_2076 = default;
S0_2054 = GetC(D_944, "snout", ref _ic1027[1094]);
{ V _t2077 = GetC(S0_2054, "r", ref _ic1027[1095]);
{ V _t2078 = ListOf(_t2077);
{ V _t2079 = GetIdx(_t2078, 0D);
la_2055 = _t2079; }
{ V _t2080 = GetIdx(_t2078, 1D);
lb_2056 = _t2080; }
{ V _t2081 = GetIdx(_t2078, 2D);
lc_2057 = _t2081; }
} }
dx_2058 = (ToNum(GetI(GetC(S0_2054, "c", ref _ic1027[1096]), 0)) - ToNum(HX_949));
dy_2059 = (ToNum(GetI(GetC(S0_2054, "c", ref _ic1027[1097]), 1)) - ToNum(HY_950));
q_2060 = ((1D - Pow((dx_2058 / ToNum(SR_952)), 2D)) - Pow((dy_2059 / ToNum(SRY_954)), 2D));
z0_2061 = Add(((V)(((q_2060 > 0D) ? (ToNum(SR_952) * System.Math.Sqrt(q_2060)) : 0D))), (GetC(S0_2054, "out", ref _ic1027[1098]) is var _t2082 && Truthy(_t2082) ? _t2082 : ((V)(0D))));
pv_2062 = FnTup((V _arrowThis2092, int _argc2083, V x_2089, V y_2090, V z_2091, V _a2088, V[] _rest2084) => {
double z1_2093 = 0;
z1_2093 = (((-ToNum(x_2089)) * syh_967) + (ToNum(z_2091) * cyh_966));
return new Tup(((V)(((ToNum(x_2089) * cyh_966) + (ToNum(z_2091) * syh_967)))), ((V)(((ToNum(y_2090) * cp_968) - ((z1_2093 * sp_969) * KY_955)))));
return default;
}, 3, "", true);
dep_2063 = Fn((V _arrowThis2103, int _argc2094, V x_2100, V y_2101, V z_2102, V _a2099, V[] _rest2095) => {
double z1_2104 = 0;
z1_2104 = (((-ToNum(x_2100)) * syh_967) + (ToNum(z_2102) * cyh_966));
return ((V)((((ToNum(y_2101) * sp_969) / KY_955) + (z1_2104 * cp_968))));
return default;
}, 3, "", true);
C_2064 = CallT(pv_2062, V.Undef, ((V)(dx_2058)), ((V)(dy_2059)), z0_2061);
ux_2065 = (GetC(S0_2054, "tilt", ref _ic1027[1099]) is var _t2105 && Truthy(_t2105) ? _t2105 : ((V)(0D)));
A_2066 = Arr(Call(pv_2062, V.Undef, la_2055, ((V)(0D)), ((V)(0D))), Call(pv_2062, V.Undef, ((V)(0D)), lb_2056, ((V)(0D))), Call(pv_2062, V.Undef, ((V)(0D)), ((V)((ToNum(lb_2056) * ToNum(ux_2065)))), lc_2057));
sv_2067 = H394((ToNum(Add(Call(dep_2063, V.Undef, ((V)(dx_2058)), ((V)(dy_2059)), z0_2061), ((V)(5D)))) / 4.5));
svv_2068 = sv_2067;
if (Truthy(GetC(S0_2054, "occlude", ref _ic1027[1100]))) {
V bk_2106 = default;
bk_2106 = (LtN(Call(dep_2063, V.Undef, ((V)(dx_2058)), ((V)(dy_2059)), z0_2061), 0D) ? V.True : V.False);
svv_2068 = 1D;
if (!SEq(bk_2106, GetC(I_941, "snBk", ref _ic1027[1101]))) {
V els_2107 = default;
V hg_2108 = default;
SetC(I_941, "snBk", bk_2106, ref _ic1027[1102]);
els_2107 = InvokeC(Arr(GetC(E_946, "snoutJ", ref _ic1027[1104]), GetC(E_946, "snout", ref _ic1027[1105]), GetC(E_946, "snoutN", ref _ic1027[1106]), GetC(E_946, "snoutH", ref _ic1027[1107])), "filter", ref _mc1258[172], GV("Boolean", ref _ic1027[1103]));
hg_2108 = GetC(GetC(E_946, "skull", ref _ic1027[1108]), "parentNode", ref _ic1027[1109]);
if (Truthy((bk_2106 is var _t2109 && !Truthy(_t2109) ? _t2109 : (SEq(GetC(I_941, "snAnchor", ref _ic1027[1110]), V.Undef) ? V.True : V.False)))) {
SetC(I_941, "snAnchor", GetC(GetIdx(els_2107, (ToNum(GetLen(els_2107)) - 1D)), "nextSibling", ref _ic1027[1111]), ref _ic1027[1112]);
}
InvokeC(els_2107, "forEach", ref _mc1258[174], Fn((V _arrowThis2117, int _argc2110, V el_2116, V _a2113, V _a2114, V _a2115, V[] _rest2111) => {
MC[] _mc2120 = _mc;
IC[] _ic2118 = _ic;
return InvokeC(hg_2108, "insertBefore", ref _mc2120[173], el_2116, (Truthy(bk_2106) ? GetC(E_946, "skull", ref _ic2118[1113]) : (GetC(I_941, "snAnchor", ref _ic2118[1114]) is var _t2119 && Truthy(_t2119) ? _t2119 : V.Null)));
}, 1, "", true));
}
}
Call(set_1003, V.Undef, GetC(E_946, "snout", ref _ic1027[1115]), ((V)("d")), Call(toD_27, V.Undef, Call(ellAx1_33, V.Undef, Add(HX_949, C_2064.Get(0)), Add(HY_950, C_2064.Get(1)), A_2066), headT_987));
Call(set_1003, V.Undef, GetC(E_946, "snout", ref _ic1027[1116]), ((V)("opacity")), ((V)(H400(svv_2068))));
if (Truthy(GetC(E_946, "snoutJ", ref _ic1027[1117]))) {
V J_2121 = default;
V ja_2122 = default;
V jb_2123 = default;
V jc_2124 = default;
double op_2125 = 0;
Tup JC_2126 = default;
V jt_2127 = default;
J_2121 = GetC(S0_2054, "jaw", ref _ic1027[1118]);
{ V _t2128 = GetC(J_2121, "r", ref _ic1027[1119]);
{ V _t2129 = ListOf(_t2128);
{ V _t2130 = GetIdx(_t2129, 0D);
ja_2122 = _t2130; }
{ V _t2131 = GetIdx(_t2129, 1D);
jb_2123 = _t2131; }
{ V _t2132 = GetIdx(_t2129, 2D);
jc_2124 = _t2132; }
} }
op_2125 = H396(ToNum(GetC(P_942, "open", ref _ic1027[1120])), 0D, 1D);
JC_2126 = CallT(pv_2062, V.Undef, ((V)(dx_2058)), ((V)(((dy_2059 + (ToNum(lb_2056) * 0.62)) + (op_2125 * ToNum((GetC(J_2121, "drop", ref _ic1027[1121]) is var _t2133 && Truthy(_t2133) ? _t2133 : ((V)(2.2)))))))), ((V)(((ToNum(z0_2061) - (ToNum(lc_2057) * 0.08)) - (op_2125 * 0.6)))));
jt_2127 = Add((GetC(J_2121, "tilt", ref _ic1027[1122]) is var _t2134 && Truthy(_t2134) ? _t2134 : ((V)(0D))), ((V)((op_2125 * ToNum((GetC(J_2121, "tiltOpen", ref _ic1027[1123]) is var _t2135 && Truthy(_t2135) ? _t2135 : ((V)(0.5))))))));
Call(set_1003, V.Undef, GetC(E_946, "snoutJ", ref _ic1027[1124]), ((V)("d")), Call(toD_27, V.Undef, Call(ellAx1_33, V.Undef, Add(HX_949, JC_2126.Get(0)), Add(HY_950, JC_2126.Get(1)), Arr(Call(pv_2062, V.Undef, ja_2122, ((V)(0D)), ((V)(0D))), Call(pv_2062, V.Undef, ((V)(0D)), jb_2123, ((V)(0D))), Call(pv_2062, V.Undef, ((V)(0D)), ((V)((ToNum(jc_2124) * ToNum(jt_2127)))), jc_2124))), headT_987));
Call(set_1003, V.Undef, GetC(E_946, "snoutJ", ref _ic1027[1125]), ((V)("opacity")), ((V)(H400(svv_2068))));
}
N0_2069 = (GetC(S0_2054, "nose", ref _ic1027[1126]) is var _t2136 && Truthy(_t2136) ? _t2136 : Lit(ref _sh[17], _ln[17], Arr(((V)(2.5)), ((V)(2D)), ((V)(1.6)))));
nz_2070 = Add(z0_2061, ((V)((ToNum(lc_2057) * 0.9))));
ny_2071 = ((dy_2059 + ((ToNum(lb_2056) * ToNum(ux_2065)) * 0.9)) - (ToNum(lb_2056) * 0.12));
NC_2072 = CallT(pv_2062, V.Undef, ((V)(dx_2058)), ((V)(ny_2071)), nz_2070);
{ V _t2137 = GetC(N0_2069, "r", ref _ic1027[1127]);
{ V _t2138 = ListOf(_t2137);
{ V _t2139 = GetIdx(_t2138, 0D);
na_2073 = _t2139; }
{ V _t2140 = GetIdx(_t2138, 1D);
nb_2074 = _t2140; }
{ V _t2141 = GetIdx(_t2138, 2D);
nc_2075 = _t2141; }
} }
Call(set_1003, V.Undef, GetC(E_946, "snoutN", ref _ic1027[1128]), ((V)("d")), Call(toD_27, V.Undef, Call(ellAx1_33, V.Undef, Add(HX_949, NC_2072.Get(0)), Add(HY_950, NC_2072.Get(1)), Arr(Call(pv_2062, V.Undef, na_2073, ((V)(0D)), ((V)(0D))), Call(pv_2062, V.Undef, ((V)(0D)), nb_2074, ((V)(0D))), Call(pv_2062, V.Undef, ((V)(0D)), ((V)(0D)), nc_2075))), headT_987));
Call(set_1003, V.Undef, GetC(E_946, "snoutN", ref _ic1027[1129]), ((V)("opacity")), ((V)(H400(svv_2068))));
HC_2076 = CallT(pv_2062, V.Undef, ((V)((dx_2058 - (ToNum(na_2073) * 0.35)))), ((V)((ny_2071 - (ToNum(nb_2074) * 0.4)))), Add(nz_2070, ((V)((ToNum(nc_2075) * 0.6)))));
Call(set_1003, V.Undef, GetC(E_946, "snoutH", ref _ic1027[1130]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, Add(HX_949, HC_2076.Get(0)), Add(HY_950, HC_2076.Get(1)), ((V)((ToNum(na_2073) * 0.32))), ((V)((ToNum(nb_2074) * 0.26))), ((V)(0D)), ((V)(6D))), headT_987));
Call(set_1003, V.Undef, GetC(E_946, "snoutH", ref _ic1027[1131]), ((V)("opacity")), ((V)(H400((Truthy(GetC(S0_2054, "occlude", ref _ic1027[1133])) ? (Truthy(GetC(I_941, "snBk", ref _ic1027[1132])) ? 0D : (0.75 * H394((ToNum(Add(Call(dep_2063, V.Undef, ((V)(dx_2058)), ((V)(dy_2059)), z0_2061), ((V)(2D)))) / 4D)))) : (sv_2067 * 0.75))))));
SetC(GetC(I_941, "W", ref _ic1027[1134]), "nose", Call(headT_987, V.Undef, Add(HX_949, NC_2072.Get(0)), Add(HY_950, NC_2072.Get(1))), ref _ic1027[1135]);
}
NS0_1011 = (GetC(D_944, "nose", ref _ic1027[1136]) is var _t2142 && Truthy(_t2142) ? _t2142 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))));
Call(set_1003, V.Undef, GetC(E_946, "nose", ref _ic1027[1137]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "nose", ref _ic1027[1138]), face_991));
Call(set_1003, V.Undef, GetC(E_946, "nose", ref _ic1027[1139]), ((V)("opacity")), ((V)(H400(ToNum(Call(zc_995, V.Undef, GetI(NS0_1011, 0), GetI(NS0_1011, 1)))))));
if (Truthy(GetC(E_946, "noseHL", ref _ic1027[1140]))) {
Call(set_1003, V.Undef, GetC(E_946, "noseHL", ref _ic1027[1141]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "noseHL", ref _ic1027[1142]), face_991));
Call(set_1003, V.Undef, GetC(E_946, "noseHL", ref _ic1027[1143]), ((V)("opacity")), ((V)(H400((0.7 * ToNum(Call(zc_995, V.Undef, GetI(NS0_1011, 0), GetI(NS0_1011, 1))))))));
}
sm_1012 = H396(ToNum(GetC(P_942, "smile", ref _ic1027[1144])), 0D, 1D);
decal_1013 = Fn((V _arrowThis2152, int _argc2143, V F_2149, V cx_2150, V cy_2151, V _a2148, V[] _rest2144) => {
double e_2153 = 0;
double k_2154 = 0;
Tup C_2155 = default;
Tup a_2156 = default;
Tup b_2157 = default;
Tup c_2158 = default;
Tup d_2159 = default;
Tup h1_2160 = default;
Tup h2_2161 = default;
Tup h3_2162 = default;
Tup h4_2163 = default;
V mul_2164 = default;
V J_2165 = default;
V Hm_2166 = default;
V dt_2167 = default;
Tup m_2168 = default;
double e1_2169 = 0;
double f1_2170 = 0;
double g1_2171 = 0;
double k1_2172 = 0;
double q1_2173 = 0;
double q2_2174 = 0;
double a1_2175 = 0;
double a2_2176 = 0;
double th_2177 = 0;
double ph2_2178 = 0;
double s1_2179 = 0;
double s2_2180 = 0;
double cf_2181 = 0;
double sf_2182 = 0;
double ct_2183 = 0;
double st_2184 = 0;
Tup M_2185 = default;
e_2153 = 0.5;
k_2154 = (1D / (2D * e_2153));
C_2155 = CallT(F_2149, V.Undef, cx_2150, cy_2151);
a_2156 = CallT(F_2149, V.Undef, Add(cx_2150, ((V)(e_2153))), cy_2151);
b_2157 = CallT(F_2149, V.Undef, ((V)((ToNum(cx_2150) - e_2153))), cy_2151);
c_2158 = CallT(F_2149, V.Undef, cx_2150, Add(cy_2151, ((V)(e_2153))));
d_2159 = CallT(F_2149, V.Undef, cx_2150, ((V)((ToNum(cy_2151) - e_2153))));
h1_2160 = CallT(headT_987, V.Undef, Add(cx_2150, ((V)(e_2153))), cy_2151);
h2_2161 = CallT(headT_987, V.Undef, ((V)((ToNum(cx_2150) - e_2153))), cy_2151);
h3_2162 = CallT(headT_987, V.Undef, cx_2150, Add(cy_2151, ((V)(e_2153))));
h4_2163 = CallT(headT_987, V.Undef, cx_2150, ((V)((ToNum(cy_2151) - e_2153))));
mul_2164 = Fn((V _arrowThis2194, int _argc2186, V A_2192, V B_2193, V _a2190, V _a2191, V[] _rest2187) => {
return Arr(((V)(((ToNum(GetI(A_2192, 0)) * ToNum(GetI(B_2193, 0))) + (ToNum(GetI(A_2192, 1)) * ToNum(GetI(B_2193, 2)))))), ((V)(((ToNum(GetI(A_2192, 0)) * ToNum(GetI(B_2193, 1))) + (ToNum(GetI(A_2192, 1)) * ToNum(GetI(B_2193, 3)))))), ((V)(((ToNum(GetI(A_2192, 2)) * ToNum(GetI(B_2193, 0))) + (ToNum(GetI(A_2192, 3)) * ToNum(GetI(B_2193, 2)))))), ((V)(((ToNum(GetI(A_2192, 2)) * ToNum(GetI(B_2193, 1))) + (ToNum(GetI(A_2192, 3)) * ToNum(GetI(B_2193, 3)))))));
}, 2, "", true);
J_2165 = Arr(((V)(((ToNum(a_2156.Get(0)) - ToNum(b_2157.Get(0))) * k_2154))), ((V)(((ToNum(c_2158.Get(0)) - ToNum(d_2159.Get(0))) * k_2154))), ((V)(((ToNum(a_2156.Get(1)) - ToNum(b_2157.Get(1))) * k_2154))), ((V)(((ToNum(c_2158.Get(1)) - ToNum(d_2159.Get(1))) * k_2154))));
Hm_2166 = Arr(((V)(((ToNum(h1_2160.Get(0)) - ToNum(h2_2161.Get(0))) * k_2154))), ((V)(((ToNum(h3_2162.Get(0)) - ToNum(h4_2163.Get(0))) * k_2154))), ((V)(((ToNum(h1_2160.Get(1)) - ToNum(h2_2161.Get(1))) * k_2154))), ((V)(((ToNum(h3_2162.Get(1)) - ToNum(h4_2163.Get(1))) * k_2154))));
dt_2167 = (((V)(((ToNum(GetI(Hm_2166, 0)) * ToNum(GetI(Hm_2166, 3))) - (ToNum(GetI(Hm_2166, 1)) * ToNum(GetI(Hm_2166, 2)))))) is var _t2195 && Truthy(_t2195) ? _t2195 : ((V)(1D)));
m_2168 = CallT(mul_2164, V.Undef, Arr(((V)((ToNum(GetI(Hm_2166, 3)) / ToNum(dt_2167)))), ((V)(((-ToNum(GetI(Hm_2166, 1))) / ToNum(dt_2167)))), ((V)(((-ToNum(GetI(Hm_2166, 2))) / ToNum(dt_2167)))), ((V)((ToNum(GetI(Hm_2166, 0)) / ToNum(dt_2167))))), J_2165);
e1_2169 = (ToNum(Add(m_2168.Get(0), m_2168.Get(3))) / 2D);
f1_2170 = ((ToNum(m_2168.Get(0)) - ToNum(m_2168.Get(3))) / 2D);
g1_2171 = (ToNum(Add(m_2168.Get(2), m_2168.Get(1))) / 2D);
k1_2172 = ((ToNum(m_2168.Get(2)) - ToNum(m_2168.Get(1))) / 2D);
q1_2173 = Hypot(e1_2169, k1_2172);
q2_2174 = Hypot(f1_2170, g1_2171);
a1_2175 = FdLibm.Atan2(g1_2171, f1_2170);
a2_2176 = FdLibm.Atan2(k1_2172, e1_2169);
th_2177 = ((a2_2176 - a1_2175) / 2D);
ph2_2178 = ((a2_2176 + a1_2175) / 2D);
s1_2179 = Min((q1_2173 + q2_2174), 1D);
s2_2180 = (Sign((q1_2173 - q2_2174)) * Min(System.Math.Abs((q1_2173 - q2_2174)), 1D));
cf_2181 = FdLibm.Cos(ph2_2178);
sf_2182 = FdLibm.Sin(ph2_2178);
ct_2183 = FdLibm.Cos(th_2177);
st_2184 = FdLibm.Sin(th_2177);
M_2185 = CallT(mul_2164, V.Undef, Hm_2166, Call(mul_2164, V.Undef, Arr(((V)((cf_2181 * s1_2179))), ((V)(((-sf_2182) * s2_2180))), ((V)((sf_2182 * s1_2179))), ((V)((cf_2181 * s2_2180)))), Arr(((V)(ct_2183)), ((V)((-st_2184))), ((V)(st_2184)), ((V)(ct_2183)))));
return FnTup((V _arrowThis2204, int _argc2196, V x_2202, V y_2203, V _a2200, V _a2201, V[] _rest2197) => {
double u_2205 = 0;
double v_2206 = 0;
u_2205 = (ToNum(x_2202) - ToNum(cx_2150));
v_2206 = (ToNum(y_2203) - ToNum(cy_2151));
return new Tup(Add(Add(C_2155.Get(0), ((V)((ToNum(M_2185.Get(0)) * u_2205)))), ((V)((ToNum(M_2185.Get(1)) * v_2206)))), Add(Add(C_2155.Get(1), ((V)((ToNum(M_2185.Get(2)) * u_2205)))), ((V)((ToNum(M_2185.Get(3)) * v_2206)))));
return default;
}, 2, "", true);
return default;
}, 3, "", true);
CK_1014 = (GetC(D_944, "cheekR", ref _ic1027[1145]) is var _t2207 && Truthy(_t2207) ? _t2207 : Arr(((V)(4D)), ((V)(2.6))));
InvokeC((GetC(D_944, "cheeks", ref _ic1027[1151]) is var _t2224 && Truthy(_t2224) ? _t2224 : Arr(Arr(((V)(33D)), ((V)(56D))), Arr(((V)(67D)), ((V)(56D))))), "forEach", ref _mc1258[175], Fn((V _arrowThis2220, int _argc2208, V _a2210, V i_2214, V _a2212, V _a2213, V[] _rest2209) => {
IC[] _ic2223 = _ic;
double cy_2221 = 0;
double pk_2222 = 0;
V cx_2217 = default;
V cy0_2219 = default;
{ V _t2215 = ListOf(_a2210);
{ V _t2216 = GetIdx(_t2215, 0D);
cx_2217 = _t2216; }
{ V _t2218 = GetIdx(_t2215, 1D);
cy0_2219 = _t2218; }
}
cy_2221 = (ToNum(cy0_2219) - (sm_1012 * 0.6));
pk_2222 = (1D + (Max(0D, pf_1004) * 0.35));
Call(set_1003, V.Undef, GetK(GetC(E_946, "cheeks", ref _ic2223[1146]), i_2214), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, Add(cx_2217, ((V)((((Truthy(i_2214) ? 1D : (-1D)) * Max(0D, pf_1004)) * 1.2)))), ((V)(cy_2221)), ((V)(((ToNum(GetI(CK_1014, 0)) * (1D + (sm_1012 * 0.08))) * pk_2222))), ((V)((ToNum(GetI(CK_1014, 1)) * pk_2222))), ((V)(0D)), ((V)(8D))), (Truthy(GetC(D_944, "hugCheeks", ref _ic2223[1147])) ? Call(decal_1013, V.Undef, hugF_1000, cx_2217, ((V)(cy_2221))) : face_991)));
Call(set_1003, V.Undef, GetK(GetC(E_946, "cheeks", ref _ic2223[1148]), i_2214), ((V)("opacity")), ((V)(H400((H396((((0.5 + (H396(ToNum(GetC(P_942, "blush", ref _ic2223[1149])), 0D, 1D) * 0.45)) + (Max(0D, pf_1004) * 0.25)) + (rd_1007 * 0.3)), 0D, 1D) * ToNum(Call(zc_995, V.Undef, (Truthy(GetC(D_944, "hugCheeks", ref _ic2223[1150])) ? HX_949 : cx_2217), ((V)(cy_2221)))))))));
return default;
}, 2, "", true));
ox_1015 = (ToNum(GetC(P_942, "lx", ref _ic1027[1152])) * 2.6);
oy_1016 = (ToNum(GetC(P_942, "ly", ref _ic1027[1153])) * 2.2);
ws_1017 = (1D + (H396(ToNum(GetC(P_942, "wide", ref _ic1027[1154])), 0D, 1D) * 0.22));
h_1018 = H396(ToNum(GetC(P_942, "hap", ref _ic1027[1155])), 0D, 1D);
qz_1019 = H396(ToNum(GetC(P_942, "sqz", ref _ic1027[1156])), 0D, 1D);
cr_1020 = (H396(ToNum(GetC(P_942, "cross", ref _ic1027[1157])), 0D, 1D) * 1.8);
ty_1021 = H396(ToNum(GetC(P_942, "teary", ref _ic1027[1158])), 0D, 1D);
SetC(I_941, "eyeW", Arr(), ref _ic1027[1159]);
InvokeC(GetC(D_944, "eyes", ref _ic1027[1182]), "forEach", ref _mc1258[177], Fn((V _arrowThis2237, int _argc2225, V _a2227, V i_2231, V _a2229, V _a2230, V[] _rest2226) => {
MC[] _mc2273 = _mc;
IC[] _ic2251 = _ic;
double c_2238 = 0;
double dir_2239 = 0;
V cx_2240 = default;
double cy_2241 = 0;
double r_2242 = 0;
V o_2243 = default;
V face_2244 = default;
double sl_2245 = 0;
double @out_2246 = 0;
V eD_2247 = default;
double ha_2248 = 0;
double hk_2249 = 0;
double hd_2250 = 0;
V ex_2234 = default;
V ey_2236 = default;
{ V _t2232 = ListOf(_a2227);
{ V _t2233 = GetIdx(_t2232, 0D);
ex_2234 = _t2233; }
{ V _t2235 = GetIdx(_t2232, 1D);
ey_2236 = _t2235; }
}
c_2238 = (H396(Max(ToNum(GetC(P_942, "close", ref _ic2251[1160])), ToNum((Truthy(i_2231) ? GetC(P_942, "winkR", ref _ic2251[1161]) : GetC(P_942, "winkL", ref _ic2251[1162])))), 0D, 1D) * (1D - H394((h_1018 * 1.6))));
dir_2239 = (Truthy(i_2231) ? (-1D) : 1D);
cx_2240 = Add(Add(ex_2234, ((V)(ox_1015))), ((V)((dir_2239 * cr_1020))));
cy_2241 = (ToNum(Add(ey_2236, ((V)(oy_1016)))) - (h_1018 * 0.8));
r_2242 = (ToNum(GetC(D_944, "eyeR", ref _ic2251[1163])) * ws_1017);
o_2243 = GetK(GetC(E_946, "eyes", ref _ic2251[1164]), i_2231);
face_2244 = (Truthy(((GetC(D_944, "eyeDome", ref _ic2251[1166]) is var _t2252 && !Truthy(_t2252) ? _t2252 : GetC(I_941, "tuftMap", ref _ic2251[1167])) is var _t2253 && !Truthy(_t2253) ? _t2253 : GetK(GetC(I_941, "tuftMap", ref _ic2251[1168]), i_2231))) ? GetK(GetC(I_941, "tuftMap", ref _ic2251[1165]), i_2231) : face0_992);
sl_2245 = (H396(ToNum(GetC(P_942, "sl", ref _ic2251[1169])), 0D, 1D) * 0.32);
@out_2246 = (Truthy(i_2231) ? 1D : (-1D));
eD_2247 = Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, cx_2240, ((V)(cy_2241)), ((V)(r_2242)), ((V)(r_2242)), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis2262, int _argc2254, V x_2260, V y_2261, V _a2258, V _a2259, V[] _rest2255) => {
double dy_2263 = 0;
double ce_2264 = 0;
V X_2265 = default;
double Y_2266 = 0;
dy_2263 = (ToNum(y_2261) - cy_2241);
ce_2264 = H396((c_2238 + (sl_2245 * (0.5 + (((0.5 * @out_2246) * (ToNum(x_2260) - ToNum(cx_2240))) / r_2242)))), 0D, 1D);
X_2265 = x_2260;
Y_2266 = (cy_2241 + (dy_2263 * ((dy_2263 < 0D) ? (1D - (2D * ce_2264)) : (1D - (2D * h_1018)))));
if ((qz_1019 > 0D)) {
double cu_2267 = 0;
double u_2268 = 0;
cu_2267 = H396(((ToNum(x_2260) - ToNum(cx_2240)) / r_2242), (-1D), 1D);
u_2268 = ((dir_2239 > 0D) ? ((cu_2267 + 1D) / 2D) : ((1D - cu_2267) / 2D));
X_2265 = Call(lerp_15, V.Undef, X_2265, Add(cx_2240, ((V)(((dir_2239 * ((-0.8) + (u_2268 * 1.4))) * r_2242)))), ((V)(qz_1019)));
Y_2266 = H2269(Y_2266, (cy_2241 + (((Sign(dy_2263) * (1D - u_2268)) * 0.6) * r_2242)), qz_1019);
}
return CallT(face_2244, V.Undef, X_2265, ((V)(Y_2266)));
return default;
}, 2, "", true));
Call(set_1003, V.Undef, GetC(o_2243, "e", ref _ic2251[1170]), ((V)("d")), eD_2247);
Call(set_1003, V.Undef, GetC(o_2243, "clip", ref _ic2251[1171]), ((V)("d")), eD_2247);
Call(set_1003, V.Undef, GetC(o_2243, "e", ref _ic2251[1172]), ((V)("stroke-width")), ((V)(H400((1.3 * Max(H394(((c_2238 - 0.5) / 0.45)), H394(((h_1018 - 0.5) / 0.45)), H394((qz_1019 * 1.6))))))));
ha_2248 = (((1D - H394(((c_2238 - 0.4) / 0.25))) * (1D - H394(((h_1018 - 0.12) / 0.3)))) * (1D - H394((qz_1019 * 2.5))));
hk_2249 = (ws_1017 * (1D + (ty_1021 * 0.4)));
hd_2250 = ((c_2238 * r_2242) * 0.7);
Call(set_1003, V.Undef, GetC(o_2243, "h1", ref _ic2251[1173]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, ((V)((ToNum(cx_2240) - (1.7 * ws_1017)))), ((V)(((cy_2241 - (1.9 * ws_1017)) + hd_2250))), ((V)((1.8 * hk_2249))), ((V)((1.8 * hk_2249))), ((V)(0D)), ((V)(6D))), face_2244));
Call(set_1003, V.Undef, GetC(o_2243, "h2", ref _ic2251[1174]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, Add(cx_2240, ((V)((1.8 * ws_1017)))), ((V)((cy_2241 + (1.6 * ws_1017)))), ((V)((0.7 * hk_2249))), ((V)((0.7 * hk_2249))), ((V)(0D)), ((V)(6D))), face_2244));
Call(set_1003, V.Undef, GetC(o_2243, "tp", ref _ic2251[1175]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, cx_2240, ((V)((cy_2241 + (r_2242 * 0.8)))), ((V)(r_2242)), ((V)((r_2242 * 0.42))), ((V)(0D)), ((V)(8D))), face_2244));
Call(set_1003, V.Undef, GetC(o_2243, "tp", ref _ic2251[1176]), ((V)("opacity")), ((V)(H400((((ty_1021 * 0.85) * (1D - qz_1019)) * (1D - H394((c_2238 * 1.5))))))));
Call(set_1003, V.Undef, GetC(o_2243, "h1", ref _ic2251[1177]), ((V)("opacity")), ((V)(H400(ha_2248))));
Call(set_1003, V.Undef, GetC(o_2243, "h2", ref _ic2251[1178]), ((V)("opacity")), ((V)(H400((ha_2248 * 0.9)))));
Call(set_1003, V.Undef, GetC(o_2243, "g", ref _ic2251[1179]), ((V)("opacity")), ((V)(H400(ToNum(Call(zc_995, V.Undef, cx_2240, ((V)(cy_2241))))))));
PushC(GetC(I_941, "eyeW", ref _ic2251[1180]), ref _mc2273[176], Call(face_2244, V.Undef, cx_2240, ((V)(cy_2241))));
SetK(GetC(I_941, "W", ref _ic2251[1181]), ((V)((Truthy(i_2231) ? "eyeR" : "eyeL"))), Call(face_2244, V.Undef, cx_2240, ((V)(cy_2241))));
return default;
}, 2, "", true));
{
V MX0_2274 = default;
V MY0_2275 = default;
V MH0_2276 = default;
V mk0_2277 = default;
double op_2278 = 0;
double fr_2279 = 0;
double mw_2280 = 0;
double hw_2281 = 0;
V y0_2282 = default;
double d_2283 = 0;
double ym_2284 = 0;
V lip_2285 = default;
V mv_2286 = default;
double tg_2287 = 0;
{ V _t2288 = (GetC(D_944, "mouth", ref _ic1027[1183]) is var _t2289 && Truthy(_t2289) ? _t2289 : Arr(((V)(50D)), ((V)(58D)), ((V)(3.5))));
{ V _t2290 = ListOf(_t2288);
{ V _t2291 = GetIdx(_t2290, 0D);
MX0_2274 = _t2291; }
{ V _t2292 = GetIdx(_t2290, 1D);
MY0_2275 = _t2292; }
{ V _t2293 = GetIdx(_t2290, 2D);
MH0_2276 = _t2293; }
} }
mk0_2277 = (!GetC(D_944, "mouthD", ref _ic1027[1185]).IsNullish ? GetC(D_944, "mouthD", ref _ic1027[1184]) : ((V)((ToNum(MH0_2276) / 3.5))));
op_2278 = H396(ToNum(GetC(P_942, "open", ref _ic1027[1186])), 0D, 1D);
fr_2279 = H396(ToNum(GetC(P_942, "frown", ref _ic1027[1187])), 0D, 1D);
mw_2280 = (ToNum(GetC(P_942, "mw", ref _ic1027[1188])) * (1D + (sm_1012 * 0.12)));
hw_2281 = ((ToNum(MH0_2276) * mw_2280) * (1D + (op_2278 * 0.3)));
y0_2282 = Add(MY0_2275, ((V)(((((-sm_1012) * 0.5) + (fr_2279 * 1.3)) * ToNum(mk0_2277)))));
d_2283 = ((((2.3 * (1D + (sm_1012 * 0.45))) - (fr_2279 * 4D)) * (1D - (op_2278 * 0.55))) * ToNum(mk0_2277));
ym_2284 = (ToNum(MY0_2275) - ((fr_2279 * 0.2) * ToNum(mk0_2277)));
lip_2285 = ((V)((Truthy(GetC(D_944, "mouthOne", ref _ic1027[1189])) ? JsStrBuf.Begin().S("M").N(H400((ToNum(MX0_2274) - hw_2281))).S(" ").N(H400(ToNum(y0_2282))).S(" Q").N(H400(ToNum(MX0_2274))).S(" ").N(H400(ToNum(Add(y0_2282, ((V)((d_2283 * 2.2))))))).S(" ").N(H400(ToNum(Add(MX0_2274, ((V)(hw_2281)))))).S(" ").N(H400(ToNum(y0_2282))).End() : JsStrBuf.Begin().S("M").N(H400((ToNum(MX0_2274) - hw_2281))).S(" ").N(H400(ToNum(y0_2282))).S(" Q").N(H400((ToNum(MX0_2274) - (hw_2281 / 2D)))).S(" ").N(H400(ToNum(Add(y0_2282, ((V)(d_2283)))))).S(" ").N(H400(ToNum(MX0_2274))).S(" ").N(H400(ym_2284)).S(" Q").N(H400(ToNum(Add(MX0_2274, ((V)((hw_2281 / 2D))))))).S(" ").N(H400((ym_2284 + d_2283))).S(" ").N(H400(ToNum(Add(MX0_2274, ((V)(hw_2281)))))).S(" ").N(H400(ToNum(y0_2282))).End())));
mv_2286 = Call(zc_995, V.Undef, MX0_2274, MY0_2275);
Call(set_1003, V.Undef, GetC(E_946, "mouth", ref _ic1027[1190]), ((V)("d")), Call(toD_27, V.Undef, Call(parsePath_21, V.Undef, lip_2285), face_991));
Call(set_1003, V.Undef, GetC(E_946, "mouth", ref _ic1027[1191]), ((V)("opacity")), ((V)(H400(ToNum(mv_2286)))));
if ((op_2278 > 0.03)) {
Call(set_1003, V.Undef, GetC(E_946, "mopen", ref _ic1027[1192]), ((V)("d")), Call(toD_27, V.Undef, Call(parsePath_21, V.Undef, ((V)(JsStrBuf.Begin().V(lip_2285).S(" C").N(H400(ToNum(Add(MX0_2274, ((V)(hw_2281)))))).S(" ").N(H400(ToNum(Add(y0_2282, ((V)(((op_2278 * 8D) * ToNum(mk0_2277)))))))).S(" ").N(H400((ToNum(MX0_2274) - hw_2281))).S(" ").N(H400(ToNum(Add(y0_2282, ((V)(((op_2278 * 8D) * ToNum(mk0_2277)))))))).S(" ").N(H400((ToNum(MX0_2274) - hw_2281))).S(" ").N(H400(ToNum(y0_2282))).S("Z").End()))), face_991));
Call(set_1003, V.Undef, GetC(E_946, "tongue", ref _ic1027[1193]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, MX0_2274, Add(y0_2282, ((V)(((op_2278 * 4.2) * ToNum(mk0_2277))))), ((V)((((2.3 * op_2278) * mw_2280) * ToNum(mk0_2277)))), ((V)(((1.4 * op_2278) * ToNum(mk0_2277)))), ((V)(0D)), ((V)(8D))), face_991));
Call(set_1003, V.Undef, GetC(E_946, "mopen", ref _ic1027[1194]), ((V)("opacity")), ((V)(H400(ToNum(mv_2286)))));
Call(set_1003, V.Undef, GetC(E_946, "tongue", ref _ic1027[1195]), ((V)("opacity")), ((V)(H400(ToNum(mv_2286)))));
} else {
Call(set_1003, V.Undef, GetC(E_946, "mopen", ref _ic1027[1196]), ((V)("opacity")), ((V)(0D)));
Call(set_1003, V.Undef, GetC(E_946, "tongue", ref _ic1027[1197]), ((V)("opacity")), ((V)(0D)));
}
tg_2287 = H396(ToNum(GetC(P_942, "tongue", ref _ic1027[1198])), 0D, 1D);
Call(set_1003, V.Undef, GetC(E_946, "tout", ref _ic1027[1199]), ((V)("opacity")), ((V)(H400((ToNum(mv_2286) * H394((tg_2287 * 3D)))))));
if ((tg_2287 > 0.02)) {
Call(set_1003, V.Undef, GetC(E_946, "tout", ref _ic1027[1200]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, MX0_2274, Add(y0_2282, ((V)(((1.3 + (tg_2287 * 1.9)) * ToNum(mk0_2277))))), ((V)(((2.2 * (1D + (tg_2287 * 0.15))) * ToNum(mk0_2277)))), ((V)(((1D + (tg_2287 * 1.7)) * ToNum(mk0_2277)))), ((V)(0D)), ((V)(8D))), face_991));
}
}
{
V M0_2294 = default;
V N0_2295 = default;
M0_2294 = (GetC(D_944, "mouth", ref _ic1027[1201]) is var _t2296 && Truthy(_t2296) ? _t2296 : Arr(((V)(50D)), ((V)(58D))));
N0_2295 = (GetC(D_944, "nose", ref _ic1027[1202]) is var _t2297 && Truthy(_t2297) ? _t2297 : Arr(((V)(50D)), ((V)(54D))));
SetC(GetC(I_941, "W", ref _ic1027[1203]), "mouth", Call(face_991, V.Undef, GetI(M0_2294, 0), GetI(M0_2294, 1)), ref _ic1027[1204]);
if (!(Truthy(GetC(D_944, "snout", ref _ic1027[1205])))) {
SetC(GetC(I_941, "W", ref _ic1027[1206]), "nose", Call(face_991, V.Undef, GetI(N0_2295, 0), GetI(N0_2295, 1)), ref _ic1027[1207]);
}
}
SetC(GetC(I_941, "W", ref _ic1027[1208]), "body", Call(glob_981, V.Undef, ((V)(50D)), ((V)(78D))), ref _ic1027[1209]);
SetC(GetC(I_941, "W", ref _ic1027[1210]), "belly", Call(glob_981, V.Undef, ((V)(50D)), ((V)(83D))), ref _ic1027[1211]);
SetC(GetC(I_941, "W", ref _ic1027[1212]), "sideL", Call(glob_981, V.Undef, ((V)(30D)), ((V)(78D))), ref _ic1027[1213]);
SetC(GetC(I_941, "W", ref _ic1027[1214]), "sideR", Call(glob_981, V.Undef, ((V)(70D)), ((V)(78D))), ref _ic1027[1215]);
wk_1022 = H396(ToNum((GetC(P_942, "wsk", ref _ic1027[1216]) is var _t2298 && Truthy(_t2298) ? _t2298 : ((V)(0D)))), 0D, 1D);
wFold_1023 = Fn((V _arrowThis2307, int _argc2299, V w_2305, V sg_2306, V _a2303, V _a2304, V[] _rest2300) => {
MC[] _mc2338 = _mc;
IC[] _ic2313 = _ic;
V r0_2308 = default;
double a_2309 = 0;
double ca_2310 = 0;
double sa_2311 = 0;
double k_2312 = 0;
r0_2308 = GetI(GetC(GetI(w_2305, 0), "p", ref _ic2313[1217]), 0);
a_2309 = ((0.34 * wk_1022) * ToNum(sg_2306));
ca_2310 = FdLibm.Cos(a_2309);
sa_2311 = FdLibm.Sin(a_2309);
k_2312 = (1D - (0.5 * wk_1022));
return InvokeC(w_2305, "map", ref _mc2338[179], Fn((V _arrowThis2321, int _argc2314, V g_2320, V _a2317, V _a2318, V _a2319, V[] _rest2315) => {
MC[] _mc2337 = _mc;
IC[] _ic2322 = _ic;
return (SEqS(GetC(g_2320, "c", ref _ic2322[1220]), "Z") ? g_2320 : Lit(ref _sh[18], _ln[18], GetC(g_2320, "c", ref _ic2322[1218]), InvokeC(GetC(g_2320, "p", ref _ic2322[1219]), "map", ref _mc2337[178], FnTup((V _arrowThis2334, int _argc2323, V _a2325, V _a2326, V _a2327, V _a2328, V[] _rest2324) => {
double dx_2335 = 0;
double dy_2336 = 0;
V x_2331 = default;
V y_2333 = default;
{ V _t2329 = ListOf(_a2325);
{ V _t2330 = GetIdx(_t2329, 0D);
x_2331 = _t2330; }
{ V _t2332 = GetIdx(_t2329, 1D);
y_2333 = _t2332; }
}
dx_2335 = ((ToNum(x_2331) - ToNum(GetI(r0_2308, 0))) * k_2312);
dy_2336 = ((ToNum(y_2333) - ToNum(GetI(r0_2308, 1))) * k_2312);
return new Tup(((V)((ToNum(Add(GetI(r0_2308, 0), ((V)((dx_2335 * ca_2310))))) - (dy_2336 * sa_2311)))), Add(Add(GetI(r0_2308, 1), ((V)((dx_2335 * sa_2311)))), ((V)((dy_2336 * ca_2310)))));
return default;
}, 1, "", true))));
}, 1, "", true));
return default;
}, 2, "", true);
InvokeC(GetC(R_945, "wh", ref _ic1027[1223]), "forEach", ref _mc1258[180], Fn((V _arrowThis2347, int _argc2339, V w_2345, V i_2346, V _a2343, V _a2344, V[] _rest2340) => {
IC[] _ic2350 = _ic;
double sd_2348 = 0;
double far_2349 = 0;
sd_2348 = (LtN(i_2346, 2D) ? (-1D) : 1D);
far_2349 = (1D - H394((((syh_967 * sd_2348) - 0.06) / 0.22)));
Call(set_1003, V.Undef, GetK(GetC(E_946, "wh", ref _ic2350[1221]), i_2346), ((V)("d")), Call(toD_27, V.Undef, ((wk_1022 > 0.01) ? Call(wFold_1023, V.Undef, w_2345, ((V)(((SEqN(i_2346, 0D) || SEqN(i_2346, 3D)) ? 1D : (-1D))))) : w_2345), face_991));
Call(set_1003, V.Undef, GetK(GetC(E_946, "wh", ref _ic2350[1222]), i_2346), ((V)("opacity")), ((V)(H400(((0.8 * ToNum(Call(zc_995, V.Undef, ((V)((LtN(i_2346, 2D) ? 36D : 64D))), ((V)(56D))))) * far_2349)))));
return default;
}, 2, "", true));
if (Truthy((GetC(E_946, "spots3", ref _ic1027[1224]) is var _t2351 && !Truthy(_t2351) ? _t2351 : GetC(D_944, "body3", ref _ic1027[1225])))) {
V bx_2352 = default;
V by_2353 = default;
V bz_2354 = default;
V brx_2355 = default;
V bry_2356 = default;
V brz_2357 = default;
double t3_2358 = 0;
double c3_2359 = 0;
double s3_2360 = 0;
JsStrBuf dd_2361 = null;
{ V _t2362 = GetC(GetC(D_944, "body3", ref _ic1027[1226]), "c", ref _ic1027[1227]);
{ V _t2363 = ListOf(_t2362);
{ V _t2364 = GetIdx(_t2363, 0D);
bx_2352 = _t2364; }
{ V _t2365 = GetIdx(_t2363, 1D);
by_2353 = _t2365; }
{ V _t2366 = GetIdx(_t2363, 2D);
bz_2354 = _t2366; }
} }
{ V _t2367 = GetC(GetC(D_944, "body3", ref _ic1027[1228]), "r", ref _ic1027[1229]);
{ V _t2368 = ListOf(_t2367);
{ V _t2369 = GetIdx(_t2368, 0D);
brx_2355 = _t2369; }
{ V _t2370 = GetIdx(_t2368, 1D);
bry_2356 = _t2370; }
{ V _t2371 = GetIdx(_t2368, 2D);
brz_2357 = _t2371; }
} }
t3_2358 = (ToNum((GetC(GetC(D_944, "body3", ref _ic1027[1230]), "tilt", ref _ic1027[1231]) is var _t2372 && Truthy(_t2372) ? _t2372 : ((V)(0D)))) * D2R_11);
c3_2359 = FdLibm.Cos(t3_2358);
s3_2360 = FdLibm.Sin(t3_2358);
dd_2361 = new JsStrBuf("");
InvokeC(GetC(GetC(D_944, "spots3", ref _ic1027[1232]), "pts", ref _ic1027[1233]), "forEach", ref _mc1258[182], Fn((V _arrowThis2386, int _argc2373, V _a2375, V _a2376, V _a2377, V _a2378, V[] _rest2374) => {
MC[] _mc2419 = _mc;
double A_2387 = 0;
double B_2388 = 0;
double lx_2389 = 0;
double ly_2390 = 0;
double lz_2391 = 0;
double X_2392 = 0;
double Y_2393 = 0;
double Z_2394 = 0;
double nlx_2395 = 0;
double nly_2396 = 0;
double nlz_2397 = 0;
double NX_2398 = 0;
double NY_2399 = 0;
double NZ_2400 = 0;
V NL_2401 = default;
double fz_2402 = 0;
double sx_2403 = 0;
V sy_2404 = default;
double nxs_2405 = 0;
double nys_2406 = 0;
V nl_2407 = default;
double ux_2408 = 0;
double uy_2409 = 0;
double mn_2410 = 0;
V pts_2411 = default;
V a_2381 = default;
V b_2383 = default;
V r_2385 = default;
{ V _t2379 = ListOf(_a2375);
{ V _t2380 = GetIdx(_t2379, 0D);
a_2381 = _t2380; }
{ V _t2382 = GetIdx(_t2379, 1D);
b_2383 = _t2382; }
{ V _t2384 = GetIdx(_t2379, 2D);
r_2385 = _t2384; }
}
A_2387 = (ToNum(a_2381) * D2R_11);
B_2388 = (ToNum(b_2383) * D2R_11);
lx_2389 = ((ToNum(brx_2355) * FdLibm.Cos(B_2388)) * FdLibm.Sin(A_2387));
ly_2390 = ((-ToNum(bry_2356)) * FdLibm.Sin(B_2388));
lz_2391 = ((ToNum(brz_2357) * FdLibm.Cos(B_2388)) * FdLibm.Cos(A_2387));
X_2392 = lx_2389;
Y_2393 = ((ly_2390 * c3_2359) - (lz_2391 * s3_2360));
Z_2394 = ((ly_2390 * s3_2360) + (lz_2391 * c3_2359));
nlx_2395 = (lx_2389 / (ToNum(brx_2355) * ToNum(brx_2355)));
nly_2396 = (ly_2390 / (ToNum(bry_2356) * ToNum(bry_2356)));
nlz_2397 = (lz_2391 / (ToNum(brz_2357) * ToNum(brz_2357)));
NX_2398 = nlx_2395;
NY_2399 = ((nly_2396 * c3_2359) - (nlz_2397 * s3_2360));
NZ_2400 = ((nly_2396 * s3_2360) + (nlz_2397 * c3_2359));
NL_2401 = (((V)(Hypot(NX_2398, NY_2399, NZ_2400))) is var _t2412 && Truthy(_t2412) ? _t2412 : ((V)(1D)));
fz_2402 = ((((-NX_2398) * syb_965) + (NZ_2400 * cyb_964)) / ToNum(NL_2401));
if ((fz_2402 < 0.06)) {
return default;
}
sx_2403 = ((50D + ((ToNum(Add(bx_2352, ((V)(X_2392)))) - 50D) * cyb_964)) + (ToNum(Add(bz_2354, ((V)(Z_2394)))) * syb_965));
sy_2404 = Add(by_2353, ((V)(Y_2393)));
nxs_2405 = ((NX_2398 * cyb_964) + (NZ_2400 * syb_965));
nys_2406 = NY_2399;
nl_2407 = (((V)(Hypot(nxs_2405, nys_2406))) is var _t2413 && Truthy(_t2413) ? _t2413 : ((V)(1D)));
ux_2408 = (nxs_2405 / ToNum(nl_2407));
uy_2409 = (nys_2406 / ToNum(nl_2407));
mn_2410 = (ToNum(r_2385) * fz_2402);
pts_2411 = Arr();
{
double k_2414 = 0;
k_2414 = 0D;
while (true) {
if (!((k_2414 < 10D))) break;
double t_2416 = 0;
double c_2417 = 0;
double s_2418 = 0;
t_2416 = ((k_2414 / 10D) * TAU_12);
c_2417 = FdLibm.Cos(t_2416);
s_2418 = FdLibm.Sin(t_2416);
PushC(pts_2411, ref _mc2419[181], Call(glob_981, V.Undef, ((V)(((sx_2403 - ((uy_2409 * ToNum(r_2385)) * c_2417)) + ((ux_2408 * mn_2410) * s_2418)))), Add(Add(sy_2404, ((V)(((ux_2408 * ToNum(r_2385)) * c_2417)))), ((V)(((uy_2409 * mn_2410) * s_2418))))));
k_2414++;
}
}
dd_2361.V(Call(closedD_31, V.Undef, pts_2411));
return default;
}, 1, "", true));
Call(set_1003, V.Undef, GetC(E_946, "spots3", ref _ic1027[1234]), ((V)("d")), (((V)(dd_2361.Str)) is var _t2420 && Truthy(_t2420) ? _t2420 : ((V)("M0 0"))));
}
if (Truthy(((GetC(E_946, "belly", ref _ic1027[1235]) is var _t2421 && !Truthy(_t2421) ? _t2421 : GetC(D_944, "body3", ref _ic1027[1236])) is var _t2422 && !Truthy(_t2422) ? _t2422 : GetC(D_944, "belly", ref _ic1027[1237])))) {
V bx_2423 = default;
V by_2424 = default;
V bz_2425 = default;
V brx_2426 = default;
V bry_2427 = default;
V brz_2428 = default;
V bf_2429 = default;
{ V _t2430 = GetC(GetC(D_944, "body3", ref _ic1027[1238]), "c", ref _ic1027[1239]);
{ V _t2431 = ListOf(_t2430);
{ V _t2432 = GetIdx(_t2431, 0D);
bx_2423 = _t2432; }
{ V _t2433 = GetIdx(_t2431, 1D);
by_2424 = _t2433; }
{ V _t2434 = GetIdx(_t2431, 2D);
bz_2425 = _t2434; }
} }
{ V _t2435 = GetC(GetC(D_944, "body3", ref _ic1027[1240]), "r", ref _ic1027[1241]);
{ V _t2436 = ListOf(_t2435);
{ V _t2437 = GetIdx(_t2436, 0D);
brx_2426 = _t2437; }
{ V _t2438 = GetIdx(_t2436, 1D);
bry_2427 = _t2438; }
{ V _t2439 = GetIdx(_t2436, 2D);
brz_2428 = _t2439; }
} }
bf_2429 = FnTup((V _arrowThis2448, int _argc2440, V x_2446, V y_2447, V _a2444, V _a2445, V[] _rest2441) => {
double dx_2449 = 0;
double v_2450 = 0;
double cw_2451 = 0;
double w_2452 = 0;
double dd_2453 = 0;
double q_2454 = 0;
V z_2455 = default;
double rim_2456 = 0;
double Xc_2457 = 0;
dx_2449 = (ToNum(x_2446) - ToNum(bx_2423));
v_2450 = H396(((ToNum(y_2447) - ToNum(by_2424)) / ToNum(bry_2427)), (-0.98), 0.98);
cw_2451 = System.Math.Sqrt((1D - (v_2450 * v_2450)));
w_2452 = (ToNum(brx_2426) * cw_2451);
dd_2453 = (ToNum(brz_2428) * cw_2451);
q_2454 = (1D - ((dx_2449 / w_2452) * (dx_2449 / w_2452)));
z_2455 = Add(bz_2425, ((V)((dd_2453 * System.Math.Sqrt(Max(0D, q_2454))))));
rim_2456 = Hypot((w_2452 * cyb_964), (dd_2453 * syb_965));
Xc_2457 = (ToNum(bz_2425) * syb_965);
return CallT(glob_981, V.Undef, ((V)((50D + H396(((dx_2449 * cyb_964) + (ToNum(z_2455) * syb_965)), (Xc_2457 - rim_2456), (Xc_2457 + rim_2456))))), y_2447);
return default;
}, 2, "", true);
Call(set_1003, V.Undef, GetC(E_946, "belly", ref _ic1027[1242]), ((V)("d")), Call(closedD_31, V.Undef, InvokeC((GetC(R_945, "bellyP", ref _ic1027[1243]) is var _t2466 && Truthy(_t2466) ? _t2466 : SetC(R_945, "bellyP", InvokeC(Call(flat_29, V.Undef, GetC(R_945, "belly", ref _ic1027[1244]), ((V)(4D))), "slice", ref _mc1258[183], ((V)(0D)), ((V)((-1D)))), ref _ic1027[1245])), "map", ref _mc1258[184], FnTup((V _arrowThis2465, int _argc2458, V p_2464, V _a2461, V _a2462, V _a2463, V[] _rest2459) => {
return CallT(bf_2429, V.Undef, GetI(p_2464, 0), GetI(p_2464, 1));
}, 1, "", true))));
Call(set_1003, V.Undef, GetC(E_946, "belly", ref _ic1027[1246]), ((V)("opacity")), ((V)(H400(H394(((cyb_964 - 0.15) / 0.45))))));
} else {
if (Truthy(GetC(E_946, "belly", ref _ic1027[1247]))) {
if (Truthy((GetC(D_944, "bellyTurn", ref _ic1027[1248]) is var _t2467 && !Truthy(_t2467) ? _t2467 : GetC(D_944, "belly", ref _ic1027[1249])))) {
V BX_2468 = default;
V BY_2469 = default;
V BW_2470 = default;
V BH_2471 = default;
V bf_2472 = default;
{ V _t2473 = GetC(D_944, "body", ref _ic1027[1250]);
{ V _t2474 = ListOf(_t2473);
{ V _t2475 = GetIdx(_t2474, 0D);
BX_2468 = _t2475; }
{ V _t2476 = GetIdx(_t2474, 1D);
BY_2469 = _t2476; }
{ V _t2477 = GetIdx(_t2474, 2D);
BW_2470 = _t2477; }
{ V _t2478 = GetIdx(_t2474, 3D);
BH_2471 = _t2478; }
} }
bf_2472 = FnTup((V _arrowThis2487, int _argc2479, V x_2485, V y_2486, V _a2483, V _a2484, V[] _rest2480) => {
double dx_2488 = 0;
double v_2489 = 0;
double w_2490 = 0;
double wc_2491 = 0;
double q_2492 = 0;
double z_2493 = 0;
double X_2494 = 0;
dx_2488 = (ToNum(x_2485) - ToNum(BX_2468));
v_2489 = H396(((ToNum(y_2486) - ToNum(BY_2469)) / ToNum(BH_2471)), (-1D), 1D);
w_2490 = (ToNum(BW_2470) * System.Math.Sqrt((1D - (v_2489 * v_2489))));
wc_2491 = (ToNum(BW_2470) * System.Math.Sqrt((1D - ((v_2489 * v_2489) * 0.36))));
q_2492 = ((wc_2491 * wc_2491) - (dx_2488 * dx_2488));
z_2493 = ((q_2492 > 0D) ? System.Math.Sqrt(q_2492) : 0D);
X_2494 = ((dx_2488 * cyb_964) + (z_2493 * syb_965));
if (((((-dx_2488) * syb_965) + (z_2493 * cyb_964)) < 0D)) {
X_2494 = (((X_2494 < 0D) ? (-1D) : 1D) * wc_2491);
}
return CallT(glob_981, V.Undef, Add(BX_2468, ((V)(H396(X_2494, (-w_2490), w_2490)))), y_2486);
return default;
}, 2, "", true);
Call(set_1003, V.Undef, GetC(E_946, "belly", ref _ic1027[1251]), ((V)("d")), Call(closedD_31, V.Undef, InvokeC((GetC(R_945, "bellyP", ref _ic1027[1252]) is var _t2503 && Truthy(_t2503) ? _t2503 : SetC(R_945, "bellyP", InvokeC(Call(flat_29, V.Undef, GetC(R_945, "belly", ref _ic1027[1253]), ((V)(4D))), "slice", ref _mc1258[185], ((V)(0D)), ((V)((-1D)))), ref _ic1027[1254])), "map", ref _mc1258[186], FnTup((V _arrowThis2502, int _argc2495, V p_2501, V _a2498, V _a2499, V _a2500, V[] _rest2496) => {
return CallT(bf_2472, V.Undef, GetI(p_2501, 0), GetI(p_2501, 1));
}, 1, "", true))));
Call(set_1003, V.Undef, GetC(E_946, "belly", ref _ic1027[1255]), ((V)("opacity")), ((V)(H400(H394(((cyb_964 + 0.3) / 0.4))))));
} else {
Call(set_1003, V.Undef, GetC(E_946, "belly", ref _ic1027[1256]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "belly", ref _ic1027[1257]), glob_981));
}
}
}
if (Truthy(GetC(E_946, "coat", ref _ic1027[1258]))) {
V K_2504 = default;
V ed_2505 = default;
V ld_2506 = default;
V p2s_2507 = default;
double br_2508 = 0;
V LA_2509 = default;
double gl_2510 = 0;
V PJ_2511 = default;
V SM2_2512 = default;
JsStrBuf mB_2513 = null;
JsStrBuf mBF_2514 = null;
JsStrBuf mHF_2515 = null;
V LS_2516 = default;
V cS_2517 = default;
V f_2518 = default;
V put_2519 = default;
K_2504 = GetC(R_945, "coat", ref _ic1027[1259]);
ed_2505 = (GetC(I_941, "ed", ref _ic1027[1260]) is var _t2520 && Truthy(_t2520) ? _t2520 : ((V)(0D)));
ld_2506 = (GetC(I_941, "ld", ref _ic1027[1261]) is var _t2521 && Truthy(_t2521) ? _t2521 : ((V)(0D)));
p2s_2507 = Fn((V _arrowThis2529, int _argc2522, V q_2528, V _a2525, V _a2526, V _a2527, V[] _rest2523) => {
return ((V)(JsStrBuf.Begin().N(H400(ToNum(GetI(q_2528, 0)))).S(" ").N(H400(ToNum(GetI(q_2528, 1)))).End()));
}, 1, "", true);
br_2508 = H396(Max(ToNum((GetC(P_942, "bristle", ref _ic1027[1262]) is var _t2530 && Truthy(_t2530) ? _t2530 : ((V)(0D)))), (H396(ToNum(GetC(P_942, "wide", ref _ic1027[1263])), 0D, 1D) * 0.85), (H394((((-ToNum(GetC(P_942, "pitch", ref _ic1027[1264]))) - 0.3) / 0.25)) * H394(((sq_975 - 0.08) / 0.06)))), 0D, 1D);
LA_2509 = InvokeC(GetC(K_2504, "lay", ref _ic1027[1266]), "map", ref _mc1258[187], Fn((V _arrowThis2539, int _argc2531, V v_2537, V j_2538, V _a2535, V _a2536, V[] _rest2532) => {
IC[] _ic2540 = _ic;
return Add(v_2537, ((V)(((ToNum(GetK(GetC(K_2504, "layUp", ref _ic2540[1265]), j_2538)) - ToNum(v_2537)) * br_2508))));
}, 2, "", true));
gl_2510 = (1D + (br_2508 * 0.22));
PJ_2511 = FnTup((V _arrowThis2549, int _argc2541, V p_2547, V w_2548, V _a2545, V _a2546, V[] _rest2542) => {
V B_2550 = default;
V zb_2551 = default;
V A_2552 = default;
V za_2553 = default;
B_2550 = Call(byw_1001, V.Undef, GetI(p_2547, 0), GetI(p_2547, 1), GetI(p_2547, 2));
zb_2551 = Call(bywZ_1002, V.Undef, GetI(p_2547, 0), GetI(p_2547, 2));
if (LeN(w_2548, 0.002)) {
return new Tup(B_2550, zb_2551);
}
A_2552 = Call(sph_989, V.Undef, GetI(p_2547, 0), GetI(p_2547, 1), GetI(p_2547, 2));
za_2553 = Call(sphZ_990, V.Undef, GetI(p_2547, 0), GetI(p_2547, 1), GetI(p_2547, 2));
if (GeN(w_2548, 0.998)) {
return new Tup(A_2552, za_2553);
}
return new Tup(Arr(Add(GetI(B_2550, 0), ((V)(((ToNum(GetI(A_2552, 0)) - ToNum(GetI(B_2550, 0))) * ToNum(w_2548))))), Add(GetI(B_2550, 1), ((V)(((ToNum(GetI(A_2552, 1)) - ToNum(GetI(B_2550, 1))) * ToNum(w_2548)))))), Add(zb_2551, ((V)(((ToNum(za_2553) - ToNum(zb_2551)) * ToNum(w_2548))))));
return default;
}, 2, "", true);
SM2_2512 = InvokeC(GetC(K_2504, "mesh", ref _ic1027[1270]), "map", ref _mc1258[189], Fn((V _arrowThis2561, int _argc2554, V row_2560, V _a2557, V _a2558, V _a2559, V[] _rest2555) => {
MC[] _mc2574 = _mc;
return InvokeC(row_2560, "map", ref _mc2574[188], Fn((V _arrowThis2569, int _argc2562, V v_2568, V _a2565, V _a2566, V _a2567, V[] _rest2563) => {
IC[] _ic2573 = _ic;
V q_2570 = default;
V z_2571 = default;
{ Tup _t2572 = CallT(PJ_2511, V.Undef, GetC(v_2568, "p", ref _ic2573[1267]), GetC(v_2568, "w", ref _ic2573[1268])).Listed();
q_2570 = _t2572.Get(0);
z_2571 = _t2572.Get(1);
}
return Lit(ref _sh[19], _ln[19], q_2570, z_2571, GetC(v_2568, "w", ref _ic2573[1269]));
return default;
}, 1, "", true));
}, 1, "", true));
mB_2513 = JsStrBuf.Local("");
mBF_2514 = JsStrBuf.Local("");
mHF_2515 = JsStrBuf.Local("");
{
double r_2575 = 0;
r_2575 = 0D;
while (true) {
if (!((r_2575 < (ToNum(GetLen(SM2_2512)) - 1D)))) break;
{
double i_2577 = 0;
i_2577 = 0D;
while (true) {
if (!(Lt(((V)(i_2577)), GetLen(GetIdx(SM2_2512, r_2575))))) break;
double i2_2579 = 0;
V c_2580 = default;
V w_2581 = default;
double ar_2582 = 0;
V d_2583 = default;
i2_2579 = ((i_2577 + 1D) % ToNum(GetLen(GetIdx(SM2_2512, r_2575))));
c_2580 = Arr(GetIdx(GetIdx(SM2_2512, r_2575), i_2577), GetIdx(GetIdx(SM2_2512, r_2575), i2_2579), GetIdx(GetIdx(SM2_2512, (r_2575 + 1D)), i2_2579), GetIdx(GetIdx(SM2_2512, (r_2575 + 1D)), i_2577));
w_2581 = InvokeC(c_2580, "map", ref _mc1258[190], Fn((V _arrowThis2591, int _argc2584, V o_2590, V _a2587, V _a2588, V _a2589, V[] _rest2585) => {
IC[] _ic2592 = _ic;
return GetC(o_2590, "q", ref _ic2592[1271]);
}, 1, "", true));
ar_2582 = 0D;
{
double k_2593 = 0;
k_2593 = 0D;
while (true) {
if (!((k_2593 < 4D))) break;
V A_2595 = default;
V B_2596 = default;
A_2595 = GetIdx(w_2581, k_2593);
B_2596 = GetIdx(w_2581, ((k_2593 + 1D) % 4D));
ar_2582 = (ar_2582 + ((ToNum(GetI(A_2595, 0)) * ToNum(GetI(B_2596, 1))) - (ToNum(GetI(B_2596, 0)) * ToNum(GetI(A_2595, 1)))));
k_2593++;
}
}
if ((ar_2582 < 0D)) {
InvokeC(w_2581, "reverse", ref _mc1258[191]);
}
d_2583 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2581, "map", ref _mc1258[192], p2s_2507), "join", ref _mc1258[193], ((V)(" L")))).S("Z").End()));
if (((ToNum(Add(Add(Add(GetC(GetI(c_2580, 0), "z", ref _ic1027[1272]), GetC(GetI(c_2580, 1), "z", ref _ic1027[1273])), GetC(GetI(c_2580, 2), "z", ref _ic1027[1274])), GetC(GetI(c_2580, 3), "z", ref _ic1027[1275]))) / 4D) > 0D)) {
if (((ToNum(Add(Add(Add(GetC(GetI(c_2580, 0), "w", ref _ic1027[1276]), GetC(GetI(c_2580, 1), "w", ref _ic1027[1277])), GetC(GetI(c_2580, 2), "w", ref _ic1027[1278])), GetC(GetI(c_2580, 3), "w", ref _ic1027[1279]))) / 4D) > 0.5)) {
mHF_2515.V(d_2583);
} else {
mBF_2514.V(d_2583);
}
} else {
mB_2513.V(d_2583);
}
i_2577++;
}
}
r_2575++;
}
}
LS_2516 = Lit(ref _sh[20], _ln[20], Arr(), Arr(), Arr());
cS_2517 = CallT(PJ_2511, V.Undef, Arr(((V)(50D)), ((V)(62D)), ((V)(0D))), ((V)(0.5))).Get(0);
f_2518 = GetC(K_2504, "tipF", ref _ic1027[1280]);
InvokeC(GetC(K_2504, "sp", ref _ic1027[1293]), "forEach", ref _mc1258[197], Fn((V _arrowThis2604, int _argc2597, V s_2603, V _a2600, V _a2601, V _a2602, V[] _rest2598) => {
MC[] _mc2637 = _mc;
IC[] _ic2627 = _ic;
V ou_2605 = default;
V dv_2606 = default;
V dl_2607 = default;
double ln_2608 = 0;
V tip_2609 = default;
V A_2610 = default;
V zr_2611 = default;
V Tt_2612 = default;
V zt_2613 = default;
double k_2614 = 0;
double vx_2615 = 0;
double vy_2616 = 0;
double L_2617 = 0;
double nx_2618 = 0;
double ny_2619 = 0;
V w_2620 = default;
double wob_2621 = 0;
V T_2622 = default;
V B1_2623 = default;
V B2_2624 = default;
V d_2625 = default;
V dt_2626 = default;
ou_2605 = Add(GetI(LA_2509, 0), ((V)((ToNum(GetC(s_2603, "rim", ref _ic2627[1281])) * (1D - br_2508)))));
dv_2606 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2637[194], Fn((V _arrowThis2635, int _argc2628, V j_2634, V _a2631, V _a2632, V _a2633, V[] _rest2629) => {
IC[] _ic2636 = _ic;
return Add(((V)(((ToNum(GetK(GetC(s_2603, "n", ref _ic2636[1282]), j_2634)) * ToNum(ou_2605)) + (ToNum(GetK(GetC(s_2603, "e", ref _ic2636[1283]), j_2634)) * ToNum(GetI(LA_2509, 1)))))), (SEqN(j_2634, 1D) ? GetI(LA_2509, 2) : ((V)(0D))));
}, 1, "", true));
dl_2607 = (((V)(Hypot(ToNum(GetI(dv_2606, 0)), ToNum(GetI(dv_2606, 1)), ToNum(GetI(dv_2606, 2))))) is var _t2638 && Truthy(_t2638) ? _t2638 : ((V)(1D)));
ln_2608 = ((ToNum(GetC(s_2603, "len", ref _ic2627[1284])) * gl_2510) / ToNum(dl_2607));
tip_2609 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2637[195], Fn((V _arrowThis2646, int _argc2639, V j_2645, V _a2642, V _a2643, V _a2644, V[] _rest2640) => {
IC[] _ic2647 = _ic;
return Add(GetK(GetC(s_2603, "r", ref _ic2647[1285]), j_2645), ((V)((ToNum(GetK(dv_2606, j_2645)) * ln_2608))));
}, 1, "", true));
{ Tup _t2648 = CallT(PJ_2511, V.Undef, GetC(s_2603, "r", ref _ic2627[1286]), GetC(s_2603, "o", ref _ic2627[1287])).Listed();
A_2610 = _t2648.Get(0);
zr_2611 = _t2648.Get(1);
}
{ Tup _t2649 = CallT(PJ_2511, V.Undef, tip_2609, GetC(s_2603, "o", ref _ic2627[1288])).Listed();
Tt_2612 = _t2649.Get(0);
zt_2613 = _t2649.Get(1);
}
k_2614 = (ToNum(GetC(s_2603, "len", ref _ic2627[1289])) / 10D);
vx_2615 = (ToNum(GetI(Tt_2612, 0)) - ToNum(GetI(A_2610, 0)));
vy_2616 = (ToNum(GetI(Tt_2612, 1)) - ToNum(GetI(A_2610, 1)));
L_2617 = Hypot(vx_2615, vy_2616);
if ((L_2617 < 1.2)) {
double ox_2650 = 0;
double oy_2651 = 0;
V ol_2652 = default;
ox_2650 = (ToNum(GetI(A_2610, 0)) - ToNum(GetI(cS_2517, 0)));
oy_2651 = (ToNum(GetI(A_2610, 1)) - ToNum(GetI(cS_2517, 1)));
ol_2652 = (((V)(Hypot(ox_2650, oy_2651))) is var _t2653 && Truthy(_t2653) ? _t2653 : ((V)(1D)));
vx_2615 = ((ox_2650 / ToNum(ol_2652)) * 1.2);
vy_2616 = ((oy_2651 / ToNum(ol_2652)) * 1.2);
L_2617 = 1.2;
}
nx_2618 = ((-vy_2616) / L_2617);
ny_2619 = (vx_2615 / L_2617);
w_2620 = GetC(s_2603, "w", ref _ic2627[1290]);
wob_2621 = ((FdLibm.Sin(((ToNum(now_943) / 520D) + (ToNum(GetC(s_2603, "i", ref _ic2627[1291])) * 1.7))) * 0.2) * k_2614);
T_2622 = Arr(Add(Add(Add(GetI(A_2610, 0), ((V)(vx_2615))), ((V)(((ToNum(ed_2505) * 0.3) * k_2614)))), ((V)((nx_2618 * wob_2621)))), ((V)(((ToNum(Add(GetI(A_2610, 1), ((V)(vy_2616)))) - ((ToNum(ld_2506) * 0.25) * k_2614)) + (ny_2619 * wob_2621)))));
B1_2623 = Arr(Add(GetI(A_2610, 0), ((V)((nx_2618 * ToNum(w_2620))))), Add(GetI(A_2610, 1), ((V)((ny_2619 * ToNum(w_2620))))));
B2_2624 = Arr(((V)((ToNum(GetI(A_2610, 0)) - (nx_2618 * ToNum(w_2620))))), ((V)((ToNum(GetI(A_2610, 1)) - (ny_2619 * ToNum(w_2620))))));
d_2625 = ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2507, V.Undef, B1_2623)).S(" L").V(Call(p2s_2507, V.Undef, T_2622)).S(" L").V(Call(p2s_2507, V.Undef, B2_2624)).End()));
dt_2626 = ((V)((Truthy(f_2518) ? JsStrBuf.Begin().S("M").V(Call(p2s_2507, V.Undef, Arr(Add(GetI(B1_2623, 0), ((V)(((ToNum(GetI(T_2622, 0)) - ToNum(GetI(B1_2623, 0))) * ToNum(f_2518))))), Add(GetI(B1_2623, 1), ((V)(((ToNum(GetI(T_2622, 1)) - ToNum(GetI(B1_2623, 1))) * ToNum(f_2518)))))))).S(" L").V(Call(p2s_2507, V.Undef, T_2622)).S(" L").V(Call(p2s_2507, V.Undef, Arr(Add(GetI(B2_2624, 0), ((V)(((ToNum(GetI(T_2622, 0)) - ToNum(GetI(B2_2624, 0))) * ToNum(f_2518))))), Add(GetI(B2_2624, 1), ((V)(((ToNum(GetI(T_2622, 1)) - ToNum(GetI(B2_2624, 1))) * ToNum(f_2518)))))))).S("Z").End() : "")));
PushC(GetK(LS_2516, ((V)((GtN(zr_2611, (-1.5)) ? (GtN(GetC(s_2603, "o", ref _ic2627[1292]), 0.5) ? "headF" : "bodyF") : "back")))), ref _mc2637[196], Arr(((V)((ToNum(Add(zr_2611, zt_2613)) / 2D))), d_2625, dt_2626));
return default;
}, 1, "", true));
put_2519 = Fn((V _arrowThis2662, int _argc2654, V pool_2660, V list_2661, V _a2658, V _a2659, V[] _rest2655) => {
MC[] _mc2672 = _mc;
InvokeC(list_2661, "sort", ref _mc2672[198], Fn((V _arrowThis2671, int _argc2663, V a_2669, V b_2670, V _a2667, V _a2668, V[] _rest2664) => {
return ((V)((ToNum(GetI(a_2669, 0)) - ToNum(GetI(b_2670, 0)))));
}, 2, "", true));
InvokeC(pool_2660, "forEach", ref _mc2672[199], Fn((V _arrowThis2681, int _argc2673, V el_2679, V i_2680, V _a2677, V _a2678, V[] _rest2674) => {
IC[] _ic2685 = _ic;
V v_2682 = default;
V d_2683 = default;
V dt_2684 = default;
v_2682 = GetK(list_2661, i_2680);
d_2683 = (Truthy(v_2682) ? GetI(v_2682, 1) : ((V)("")));
dt_2684 = (Truthy(v_2682) ? GetI(v_2682, 2) : ((V)("")));
if (!SEq(GetC(el_2679, "_d", ref _ic2685[1294]), d_2683)) {
SetC(el_2679, "_d", d_2683, ref _ic2685[1295]);
Call(set_1003, V.Undef, GetC(el_2679, "firstChild", ref _ic2685[1296]), ((V)("d")), d_2683);
}
if (!SEq(GetC(el_2679, "_t", ref _ic2685[1297]), dt_2684)) {
SetC(el_2679, "_t", dt_2684, ref _ic2685[1298]);
Call(set_1003, V.Undef, GetC(el_2679, "lastChild", ref _ic2685[1299]), ((V)("d")), dt_2684);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2519, V.Undef, GetC(GetC(E_946, "coat", ref _ic1027[1300]), "back", ref _ic1027[1301]), GetC(LS_2516, "back", ref _ic1027[1302]));
Call(put_2519, V.Undef, GetC(GetC(E_946, "coat", ref _ic1027[1303]), "bodyF", ref _ic1027[1304]), GetC(LS_2516, "bodyF", ref _ic1027[1305]));
Call(put_2519, V.Undef, GetC(GetC(E_946, "coat", ref _ic1027[1306]), "headF", ref _ic1027[1307]), GetC(LS_2516, "headF", ref _ic1027[1308]));
Call(set_1003, V.Undef, GetC(GetC(E_946, "coat", ref _ic1027[1309]), "mB", ref _ic1027[1310]), ((V)("d")), ((V)(mB_2513.Str)));
Call(set_1003, V.Undef, GetC(GetC(E_946, "coat", ref _ic1027[1311]), "mBF", ref _ic1027[1312]), ((V)("d")), ((V)(mBF_2514.Str)));
Call(set_1003, V.Undef, GetC(GetC(E_946, "coat", ref _ic1027[1313]), "mHF", ref _ic1027[1314]), ((V)("d")), ((V)(mHF_2515.Str)));
} else {
if (Truthy(GetC(E_946, "hog", ref _ic1027[1315]))) {
V K_2686 = default;
V ed_2687 = default;
V ld_2688 = default;
double grow_2689 = 0;
V BX0_2690 = default;
V BY0_2691 = default;
V BW0_2692 = default;
V BH0_2693 = default;
double BZ_2694 = 0;
V hw_2695 = default;
double dyw_2696 = 0;
V rot_2697 = default;
V fac_2698 = default;
V p2s_2699 = default;
V W2_2700 = default;
V surf_2701 = default;
V S_2702 = default;
V na_2703 = default;
JsStrBuf dB_2704 = null;
JsStrBuf dF_2705 = null;
V LS_2706 = default;
V put_2707 = default;
K_2686 = GetC(R_945, "hog", ref _ic1027[1316]);
ed_2687 = (GetC(I_941, "ed", ref _ic1027[1317]) is var _t2708 && Truthy(_t2708) ? _t2708 : ((V)(0D)));
ld_2688 = (GetC(I_941, "ld", ref _ic1027[1318]) is var _t2709 && Truthy(_t2709) ? _t2709 : ((V)(0D)));
grow_2689 = ((1D + (H396(ToNum(GetC(P_942, "wide", ref _ic1027[1319])), 0D, 1D) * 0.2)) + (Max(0D, sq_975) * 0.15));
{ V _t2710 = GetC(D_944, "body", ref _ic1027[1320]);
{ V _t2711 = ListOf(_t2710);
{ V _t2712 = GetIdx(_t2711, 0D);
BX0_2690 = _t2712; }
{ V _t2713 = GetIdx(_t2711, 1D);
BY0_2691 = _t2713; }
{ V _t2714 = GetIdx(_t2711, 2D);
BW0_2692 = _t2714; }
{ V _t2715 = GetIdx(_t2711, 3D);
BH0_2693 = _t2715; }
} }
BZ_2694 = (ToNum(BW0_2692) * 0.75);
hw_2695 = Fn((V _arrowThis2723, int _argc2716, V p_2722, V _a2719, V _a2720, V _a2721, V[] _rest2717) => {
return ((V)((H394(((60D - ToNum(GetI(p_2722, 1))) / 18D)) * H394((ToNum(Add(GetI(p_2722, 2), ((V)(26D)))) / 14D)))));
}, 1, "", true);
dyw_2696 = (yh_959 - yb_958);
rot_2697 = FnTup((V _arrowThis2732, int _argc2724, V p_2730, V w_2731, V _a2728, V _a2729, V[] _rest2725) => {
double a_2733 = 0;
double c_2734 = 0;
double s_2735 = 0;
double x_2736 = 0;
V y_2737 = default;
double z_2738 = 0;
if (!(Truthy(w_2731))) {
return new Tup(((V)(((50D + ((ToNum(GetI(p_2730, 0)) - 50D) * cyb_964)) + (ToNum(GetI(p_2730, 2)) * syb_965)))), GetI(p_2730, 1), ((V)((((-(ToNum(GetI(p_2730, 0)) - 50D)) * syb_965) + (ToNum(GetI(p_2730, 2)) * cyb_964)))));
}
a_2733 = (yb_958 + (dyw_2696 * ToNum(w_2731)));
c_2734 = FdLibm.Cos(a_2733);
s_2735 = FdLibm.Sin(a_2733);
x_2736 = ((50D + ((ToNum(GetI(p_2730, 0)) - 50D) * c_2734)) + (ToNum(GetI(p_2730, 2)) * s_2735));
y_2737 = GetI(p_2730, 1);
z_2738 = (((-(ToNum(GetI(p_2730, 0)) - 50D)) * s_2735) + (ToNum(GetI(p_2730, 2)) * c_2734));
if (NumTruthy(ph_963)) {
double pa_2739 = 0;
double cc_2740 = 0;
double ss_2741 = 0;
double dy_2742 = 0;
pa_2739 = (ph_963 * ToNum(w_2731));
cc_2740 = FdLibm.Cos(pa_2739);
ss_2741 = FdLibm.Sin(pa_2739);
dy_2742 = (ToNum(y_2737) - ToNum(HY_950));
y_2737 = ((V)((ToNum(Add(HY_950, ((V)((dy_2742 * cc_2740))))) - (z_2738 * ss_2741))));
z_2738 = ((dy_2742 * ss_2741) + (z_2738 * cc_2740));
}
return new Tup(((V)(x_2736)), y_2737, ((V)(z_2738)));
return default;
}, 2, "", true);
fac_2698 = Fn((V _arrowThis2751, int _argc2743, V n_2749, V w_2750, V _a2747, V _a2748, V[] _rest2744) => {
double a_2752 = 0;
if (!(Truthy(w_2750))) {
return ((V)((((-ToNum(GetI(n_2749, 0))) * syb_965) + (ToNum(GetI(n_2749, 2)) * cyb_964))));
}
a_2752 = (yb_958 + (dyw_2696 * ToNum(w_2750)));
return ((V)((((-ToNum(GetI(n_2749, 0))) * FdLibm.Sin(a_2752)) + (ToNum(GetI(n_2749, 2)) * FdLibm.Cos(a_2752)))));
return default;
}, 2, "", true);
p2s_2699 = Fn((V _arrowThis2760, int _argc2753, V q_2759, V _a2756, V _a2757, V _a2758, V[] _rest2754) => {
return ((V)(JsStrBuf.Begin().N(H400(ToNum(GetI(q_2759, 0)))).S(" ").N(H400(ToNum(GetI(q_2759, 1)))).End()));
}, 1, "", true);
if (!(Truthy(GetC(K_2686, "GW", ref _ic1027[1321])))) {
SetC(K_2686, "GW", InvokeC(GetC(K_2686, "G", ref _ic1027[1322]), "map", ref _mc1258[201], Fn((V _arrowThis2768, int _argc2761, V row_2767, V _a2764, V _a2765, V _a2766, V[] _rest2762) => {
MC[] _mc2769 = _mc;
return InvokeC(row_2767, "map", ref _mc2769[200], hw_2695);
}, 1, "", true)), ref _ic1027[1323]);
InvokeC(GetC(K_2686, "sp", ref _ic1027[1331]), "forEach", ref _mc1258[202], Fn((V _arrowThis2777, int _argc2770, V s_2776, V _a2773, V _a2774, V _a2775, V[] _rest2771) => {
IC[] _ic2778 = _ic;
SetC(s_2776, "hw", Call(hw_2695, V.Undef, Arr(((V)((ToNum(Add(GetI(GetC(s_2776, "b1", ref _ic2778[1324]), 0), GetI(GetC(s_2776, "b2", ref _ic2778[1325]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2776, "b1", ref _ic2778[1326]), 1), GetI(GetC(s_2776, "b2", ref _ic2778[1327]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2776, "b1", ref _ic2778[1328]), 2), GetI(GetC(s_2776, "b2", ref _ic2778[1329]), 2))) / 2D))))), ref _ic2778[1330]);
return default;
}, 1, "", true));
}
W2_2700 = FnTup((V _arrowThis2787, int _argc2779, V X_2785, V Y_2786, V _a2783, V _a2784, V[] _rest2780) => {
double w_2788 = 0;
V a_2789 = default;
Tup b_2790 = default;
w_2788 = H394(((ToNum(NY_957) - ToNum(Y_2786)) / 12D));
if ((w_2788 <= 0D)) {
return CallT(glob_981, V.Undef, X_2785, Y_2786);
}
a_2789 = Call(headT_987, V.Undef, X_2785, Y_2786);
if ((w_2788 >= 1D)) {
return Tup.Of(a_2789);
}
b_2790 = CallT(glob_981, V.Undef, X_2785, Y_2786);
return new Tup(Add(b_2790.Get(0), ((V)(((ToNum(GetI(a_2789, 0)) - ToNum(b_2790.Get(0))) * w_2788)))), Add(b_2790.Get(1), ((V)(((ToNum(GetI(a_2789, 1)) - ToNum(b_2790.Get(1))) * w_2788)))));
return default;
}, 2, "", true);
surf_2701 = Fn((V _arrowThis2799, int _argc2791, V X_2797, V Y_2798, V _a2795, V _a2796, V[] _rest2792) => {
double a_2800 = 0;
double b_2801 = 0;
a_2800 = ((1D - Pow(((ToNum(X_2797) - ToNum(HX_949)) / ToNum(SR_952)), 2D)) - Pow(((ToNum(Y_2798) - ToNum(HY_950)) / ToNum(SRY_954)), 2D));
b_2801 = ((1D - Pow(((ToNum(X_2797) - ToNum(BX0_2690)) / ToNum(BW0_2692)), 2D)) - Pow(((ToNum(Y_2798) - ToNum(BY0_2691)) / ToNum(BH0_2693)), 2D));
return ((V)(Max(((a_2800 > 0D) ? (ToNum(SR_952) * System.Math.Sqrt(a_2800)) : (-1000000000D)), ((b_2801 > 0D) ? (BZ_2694 * System.Math.Sqrt(b_2801)) : (-1000000000D)))));
return default;
}, 2, "", true);
S_2702 = InvokeC(GetC(K_2686, "G", ref _ic1027[1333]), "map", ref _mc1258[204], Fn((V _arrowThis2810, int _argc2802, V row_2808, V j_2809, V _a2806, V _a2807, V[] _rest2803) => {
MC[] _mc2822 = _mc;
return InvokeC(row_2808, "map", ref _mc2822[203], Fn((V _arrowThis2819, int _argc2811, V p_2817, V i_2818, V _a2815, V _a2816, V[] _rest2812) => {
IC[] _ic2821 = _ic;
V q_2820 = default;
q_2820 = Call(rot_2697, V.Undef, p_2817, GetK(GetK(GetC(K_2686, "GW", ref _ic2821[1332]), j_2809), i_2818));
return Lit(ref _sh[21], _ln[21], q_2820, Call(W2_2700, V.Undef, GetI(q_2820, 0), GetI(q_2820, 1)));
return default;
}, 2, "", true));
}, 2, "", true));
na_2703 = GetLen(GetC(K_2686, "A", ref _ic1027[1334]));
dB_2704 = JsStrBuf.Local("");
dF_2705 = JsStrBuf.Local("");
{
double j_2823 = 0;
j_2823 = 0D;
while (true) {
if (!((j_2823 < (ToNum(GetLen(GetC(K_2686, "B", ref _ic1027[1335]))) - 1D)))) break;
{
double i_2825 = 0;
i_2825 = 0D;
while (true) {
if (!(Lt(((V)(i_2825)), na_2703))) break;
double i2_2827 = 0;
V c_2828 = default;
V w_2829 = default;
double ar_2830 = 0;
V d_2831 = default;
i2_2827 = ((i_2825 + 1D) % ToNum(na_2703));
c_2828 = Arr(GetIdx(GetIdx(S_2702, j_2823), i_2825), GetIdx(GetIdx(S_2702, j_2823), i2_2827), GetIdx(GetIdx(S_2702, (j_2823 + 1D)), i2_2827), GetIdx(GetIdx(S_2702, (j_2823 + 1D)), i_2825));
w_2829 = InvokeC(c_2828, "map", ref _mc1258[205], Fn((V _arrowThis2839, int _argc2832, V o_2838, V _a2835, V _a2836, V _a2837, V[] _rest2833) => {
IC[] _ic2840 = _ic;
return GetC(o_2838, "w", ref _ic2840[1336]);
}, 1, "", true));
ar_2830 = 0D;
{
double k_2841 = 0;
k_2841 = 0D;
while (true) {
if (!((k_2841 < 4D))) break;
V a_2843 = default;
V b_2844 = default;
a_2843 = GetIdx(w_2829, k_2841);
b_2844 = GetIdx(w_2829, ((k_2841 + 1D) % 4D));
ar_2830 = (ar_2830 + ((ToNum(GetI(a_2843, 0)) * ToNum(GetI(b_2844, 1))) - (ToNum(GetI(b_2844, 0)) * ToNum(GetI(a_2843, 1)))));
k_2841++;
}
}
if ((ar_2830 < 0D)) {
InvokeC(w_2829, "reverse", ref _mc1258[206]);
}
d_2831 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2829, "map", ref _mc1258[207], p2s_2699), "join", ref _mc1258[208], ((V)(" L")))).S("Z").End()));
dB_2704.V(d_2831);
if (GtN(Call(fac_2698, V.Undef, GetIdx(GetIdx(GetC(K_2686, "QN", ref _ic1027[1337]), j_2823), i_2825), ((V)((ToNum(Add(GetIdx(GetIdx(GetC(K_2686, "GW", ref _ic1027[1338]), j_2823), i_2825), GetIdx(GetIdx(GetC(K_2686, "GW", ref _ic1027[1339]), (j_2823 + 1D)), ((i_2825 + 1D) % ToNum(na_2703))))) / 2D)))), 0.02)) {
double mx_2845 = 0;
double my_2846 = 0;
double mz_2847 = 0;
mx_2845 = (ToNum(Add(GetI(GetC(GetI(c_2828, 0), "q", ref _ic1027[1340]), 0), GetI(GetC(GetI(c_2828, 2), "q", ref _ic1027[1341]), 0))) / 2D);
my_2846 = (ToNum(Add(GetI(GetC(GetI(c_2828, 0), "q", ref _ic1027[1342]), 1), GetI(GetC(GetI(c_2828, 2), "q", ref _ic1027[1343]), 1))) / 2D);
mz_2847 = (ToNum(Add(Add(Add(GetI(GetC(GetI(c_2828, 0), "q", ref _ic1027[1344]), 2), GetI(GetC(GetI(c_2828, 1), "q", ref _ic1027[1345]), 2)), GetI(GetC(GetI(c_2828, 2), "q", ref _ic1027[1346]), 2)), GetI(GetC(GetI(c_2828, 3), "q", ref _ic1027[1347]), 2))) / 4D);
if ((mz_2847 > (ToNum(Call(surf_2701, V.Undef, ((V)(mx_2845)), ((V)(my_2846)))) - 1.5))) {
dF_2705.V(d_2831);
}
}
i_2825++;
}
}
j_2823++;
}
}
LS_2706 = Arr(Arr(), Arr(), Arr());
InvokeC(GetC(K_2686, "sp", ref _ic1027[1366]), "forEach", ref _mc1258[211], Fn((V _arrowThis2855, int _argc2848, V s_2854, V _a2851, V _a2852, V _a2853, V[] _rest2849) => {
MC[] _mc2884 = _mc;
IC[] _ic2874 = _ic;
V bc_2856 = default;
V t3_2857 = default;
Tup q1_2858 = default;
Tup q2_2859 = default;
Tup qt_2860 = default;
V f_2861 = default;
double k_2862 = 0;
double wob_2863 = 0;
V A1_2864 = default;
V A2_2865 = default;
Tup At_2866 = default;
double tx_2867 = 0;
double ty_2868 = 0;
V tl_2869 = default;
V Tp_2870 = default;
double vis_2871 = 0;
Tup qc_2872 = default;
V front_2873 = default;
bc_2856 = Arr(((V)((ToNum(Add(GetI(GetC(s_2854, "b1", ref _ic2874[1348]), 0), GetI(GetC(s_2854, "b2", ref _ic2874[1349]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2854, "b1", ref _ic2874[1350]), 1), GetI(GetC(s_2854, "b2", ref _ic2874[1351]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2854, "b1", ref _ic2874[1352]), 2), GetI(GetC(s_2854, "b2", ref _ic2874[1353]), 2))) / 2D))));
t3_2857 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2884[209], Fn((V _arrowThis2882, int _argc2875, V k_2881, V _a2878, V _a2879, V _a2880, V[] _rest2876) => {
IC[] _ic2883 = _ic;
return Add(GetK(bc_2856, k_2881), ((V)(((ToNum(GetK(GetC(s_2854, "t", ref _ic2883[1354]), k_2881)) - ToNum(GetK(bc_2856, k_2881))) * grow_2689))));
}, 1, "", true));
q1_2858 = CallT(rot_2697, V.Undef, GetC(s_2854, "b1", ref _ic2874[1355]), GetC(s_2854, "hw", ref _ic2874[1356]));
q2_2859 = CallT(rot_2697, V.Undef, GetC(s_2854, "b2", ref _ic2874[1357]), GetC(s_2854, "hw", ref _ic2874[1358]));
qt_2860 = CallT(rot_2697, V.Undef, t3_2857, GetC(s_2854, "hw", ref _ic2874[1359]));
f_2861 = Call(fac_2698, V.Undef, GetC(s_2854, "n", ref _ic2874[1360]), GetC(s_2854, "hw", ref _ic2874[1361]));
k_2862 = (ToNum(GetC(s_2854, "len", ref _ic2874[1362])) / 10D);
wob_2863 = ((FdLibm.Sin(((ToNum(now_943) / 520D) + (ToNum(GetC(s_2854, "i", ref _ic2874[1363])) * 1.7))) * 0.25) * k_2862);
A1_2864 = Call(W2_2700, V.Undef, q1_2858.Get(0), q1_2858.Get(1));
A2_2865 = Call(W2_2700, V.Undef, q2_2859.Get(0), q2_2859.Get(1));
At_2866 = CallT(W2_2700, V.Undef, qt_2860.Get(0), qt_2860.Get(1));
{
double mx_2885 = 0;
double my_2886 = 0;
double ax_2887 = 0;
double ay_2888 = 0;
V al_2889 = default;
double px_2890 = 0;
double py_2891 = 0;
double hx_2892 = 0;
double hy_2893 = 0;
double dp_2894 = 0;
double need_2895 = 0;
mx_2885 = (ToNum(Add(GetI(A1_2864, 0), GetI(A2_2865, 0))) / 2D);
my_2886 = (ToNum(Add(GetI(A1_2864, 1), GetI(A2_2865, 1))) / 2D);
ax_2887 = (ToNum(At_2866.Get(0)) - mx_2885);
ay_2888 = (ToNum(At_2866.Get(1)) - my_2886);
al_2889 = (((V)(Hypot(ax_2887, ay_2888))) is var _t2896 && Truthy(_t2896) ? _t2896 : ((V)(1D)));
px_2890 = ((-ay_2888) / ToNum(al_2889));
py_2891 = (ax_2887 / ToNum(al_2889));
hx_2892 = ((ToNum(GetI(A2_2865, 0)) - ToNum(GetI(A1_2864, 0))) / 2D);
hy_2893 = ((ToNum(GetI(A2_2865, 1)) - ToNum(GetI(A1_2864, 1))) / 2D);
dp_2894 = ((hx_2892 * px_2890) + (hy_2893 * py_2891));
need_2895 = ((ToNum(GetC(s_2854, "w", ref _ic2874[1364])) * 0.8) - System.Math.Abs(dp_2894));
if ((need_2895 > 0D)) {
double sg_2897 = 0;
double nx_2898 = 0;
double ny_2899 = 0;
sg_2897 = ((dp_2894 < 0D) ? (-1D) : 1D);
nx_2898 = (hx_2892 + ((px_2890 * need_2895) * sg_2897));
ny_2899 = (hy_2893 + ((py_2891 * need_2895) * sg_2897));
A1_2864 = Arr(((V)((mx_2885 - nx_2898))), ((V)((my_2886 - ny_2899))));
A2_2865 = Arr(((V)((mx_2885 + nx_2898))), ((V)((my_2886 + ny_2899))));
}
}
tx_2867 = (ToNum(GetI(A2_2865, 0)) - ToNum(GetI(A1_2864, 0)));
ty_2868 = (ToNum(GetI(A2_2865, 1)) - ToNum(GetI(A1_2864, 1)));
tl_2869 = (((V)(Hypot(tx_2867, ty_2868))) is var _t2900 && Truthy(_t2900) ? _t2900 : ((V)(1D)));
Tp_2870 = Arr(Add(Add(At_2866.Get(0), ((V)(((ToNum(ed_2687) * 0.35) * k_2862)))), ((V)(((tx_2867 / ToNum(tl_2869)) * wob_2863)))), ((V)(((ToNum(At_2866.Get(1)) - ((ToNum(ld_2688) * 0.3) * k_2862)) + ((ty_2868 / ToNum(tl_2869)) * wob_2863)))));
vis_2871 = (System.Math.Abs((((ToNum(GetI(Tp_2870, 0)) - ToNum(GetI(A1_2864, 0))) * ty_2868) - ((ToNum(GetI(Tp_2870, 1)) - ToNum(GetI(A1_2864, 1))) * tx_2867))) / (ToNum(tl_2869) * Max(1D, (ToNum(GetC(s_2854, "len", ref _ic2874[1365])) * grow_2689))));
qc_2872 = new Tup(((V)((ToNum(Add(q1_2858.Get(0), q2_2859.Get(0))) / 2D))), ((V)((ToNum(Add(q1_2858.Get(1), q2_2859.Get(1))) / 2D))), ((V)((ToNum(Add(q1_2858.Get(2), q2_2859.Get(2))) / 2D))));
front_2873 = ((GtN(f_2861, 0.1) && GtN(qc_2872.Get(2), (ToNum(Call(surf_2701, V.Undef, qc_2872.Get(0), qc_2872.Get(1))) - 1.5))) ? V.True : V.False);
PushC(GetIdx(LS_2706, (Truthy(front_2873) ? 2D : (LtN(f_2861, (-0.01)) ? 0D : 1D))), ref _mc2884[210], Arr(((V)((ToNum(Add(qc_2872.Get(2), qt_2860.Get(2))) / 2D))), ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2699, V.Undef, A1_2864)).S(" L").V(Call(p2s_2699, V.Undef, Tp_2870)).S(" L").V(Call(p2s_2699, V.Undef, A2_2865)).End())), ((V)(H400(H394((vis_2871 * 3D)))))));
return default;
}, 1, "", true));
put_2707 = Fn((V _arrowThis2909, int _argc2901, V pool_2907, V list_2908, V _a2905, V _a2906, V[] _rest2902) => {
MC[] _mc2919 = _mc;
InvokeC(list_2908, "sort", ref _mc2919[212], Fn((V _arrowThis2918, int _argc2910, V a_2916, V b_2917, V _a2914, V _a2915, V[] _rest2911) => {
return ((V)((ToNum(GetI(a_2916, 0)) - ToNum(GetI(b_2917, 0)))));
}, 2, "", true));
InvokeC(pool_2907, "forEach", ref _mc2919[213], Fn((V _arrowThis2928, int _argc2920, V el_2926, V i_2927, V _a2924, V _a2925, V[] _rest2921) => {
IC[] _ic2932 = _ic;
V v_2929 = default;
V d_2930 = default;
V o_2931 = default;
v_2929 = GetK(list_2908, i_2927);
d_2930 = (Truthy(v_2929) ? GetI(v_2929, 1) : ((V)("")));
o_2931 = (Truthy(v_2929) ? GetI(v_2929, 2) : ((V)(1D)));
if (!SEq(GetC(el_2926, "_d", ref _ic2932[1367]), d_2930)) {
SetC(el_2926, "_d", d_2930, ref _ic2932[1368]);
Call(set_1003, V.Undef, el_2926, ((V)("d")), d_2930);
}
if (!SEq(GetC(el_2926, "_o", ref _ic2932[1369]), o_2931)) {
SetC(el_2926, "_o", o_2931, ref _ic2932[1370]);
Call(set_1003, V.Undef, el_2926, ((V)("stroke-opacity")), o_2931);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2707, V.Undef, GetC(GetC(E_946, "hog", ref _ic1027[1371]), "pre", ref _ic1027[1372]), GetI(LS_2706, 0));
Call(put_2707, V.Undef, GetC(GetC(E_946, "hog", ref _ic1027[1373]), "post", ref _ic1027[1374]), GetI(LS_2706, 1));
Call(put_2707, V.Undef, GetC(GetC(E_946, "hog", ref _ic1027[1375]), "fs", ref _ic1027[1376]), GetI(LS_2706, 2));
Call(set_1003, V.Undef, GetC(GetC(E_946, "hog", ref _ic1027[1377]), "domeB", ref _ic1027[1378]), ((V)("d")), ((V)(dB_2704.Str)));
Call(set_1003, V.Undef, GetC(GetC(E_946, "hog", ref _ic1027[1379]), "domeF", ref _ic1027[1380]), ((V)("d")), ((V)(dF_2705.Str)));
} else {
if (Truthy((GetC(E_946, "mane", ref _ic1027[1381]) is var _t2933 && !Truthy(_t2933) ? _t2933 : GetC(R_945, "spk", ref _ic1027[1382])))) {
V K_2934 = default;
V cx0_2935 = default;
V cy0_2936 = default;
double grow_2937 = 0;
V tris_2938 = default;
double cY_2939 = 0;
double sY_2940 = 0;
V rot_2941 = default;
V pth_2942 = default;
K_2934 = GetC(R_945, "spk", ref _ic1027[1383]);
{ V _t2943 = GetC(K_2934, "C", ref _ic1027[1384]);
{ V _t2944 = ListOf(_t2943);
{ V _t2945 = GetIdx(_t2944, 0D);
cx0_2935 = _t2945; }
{ V _t2946 = GetIdx(_t2944, 1D);
cy0_2936 = _t2946; }
} }
grow_2937 = (1D + (H396(ToNum(GetC(P_942, "wide", ref _ic1027[1385])), 0D, 1D) * 0.12));
tris_2938 = Arr();
cY_2939 = FdLibm.Cos(yh_959);
sY_2940 = FdLibm.Sin(yh_959);
rot_2941 = FnTup((V _arrowThis2954, int _argc2947, V v_2953, V _a2950, V _a2951, V _a2952, V[] _rest2948) => {
double x1_2955 = 0;
double z0_2956 = 0;
x1_2955 = ((ToNum(GetI(v_2953, 0)) * cY_2939) + (ToNum(GetI(v_2953, 2)) * sY_2940));
z0_2956 = (((-ToNum(GetI(v_2953, 0))) * sY_2940) + (ToNum(GetI(v_2953, 2)) * cY_2939));
return new Tup(((V)(x1_2955)), ((V)(((ToNum(GetI(v_2953, 1)) * cp_968) - (z0_2956 * sp_969)))), ((V)(((ToNum(GetI(v_2953, 1)) * sp_969) + (z0_2956 * cp_968)))));
return default;
}, 1, "", true);
{
foreach (V _k2957 in new JsIter(GetC(K_2934, "list", ref _ic1027[1386]))) {
V q_2958 = default;
q_2958 = _k2957;
double sT_2959 = 0;
double ct2_2960 = 0;
double st2_2961 = 0;
Tup d_2962 = default;
Tup tg_2963 = default;
V pr_2964 = default;
sT_2959 = FdLibm.Sin(ToNum(GetC(q_2958, "th", ref _ic1027[1387])));
ct2_2960 = FdLibm.Cos(ToNum(GetC(q_2958, "t", ref _ic1027[1388])));
st2_2961 = FdLibm.Sin(ToNum(GetC(q_2958, "t", ref _ic1027[1389])));
d_2962 = CallT(rot_2941, V.Undef, Arr(((V)((sT_2959 * ct2_2960))), ((V)((sT_2959 * st2_2961))), ((V)((-FdLibm.Cos(ToNum(GetC(q_2958, "th", ref _ic1027[1390]))))))));
tg_2963 = CallT(rot_2941, V.Undef, (Truthy(GetC(q_2958, "th", ref _ic1027[1391])) ? Arr(((V)((-st2_2961))), ((V)(ct2_2960)), ((V)(0D))) : Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))));
pr_2964 = FnTup((V _arrowThis2973, int _argc2965, V rr_2971, V ww_2972, V _a2969, V _a2970, V[] _rest2966) => {
return CallT(headT_987, V.Undef, Add(Add(cx0_2935, ((V)((ToNum(d_2962.Get(0)) * ToNum(rr_2971))))), ((V)((ToNum(tg_2963.Get(0)) * ToNum(ww_2972))))), Add(Add(cy0_2936, ((V)((ToNum(d_2962.Get(1)) * ToNum(rr_2971))))), ((V)((ToNum(tg_2963.Get(1)) * ToNum(ww_2972))))));
}, 2, "", true);
PushC(tris_2938, ref _mc1258[214], Arr(d_2962.Get(2), Call(pr_2964, V.Undef, ((V)((ToNum(GetC(K_2934, "rb", ref _ic1027[1392])) * 0.9))), GetC(K_2934, "w", ref _ic1027[1393])), Call(pr_2964, V.Undef, ((V)((ToNum(GetC(K_2934, "rt", ref _ic1027[1394])) * grow_2937))), ((V)(0D))), Call(pr_2964, V.Undef, ((V)((ToNum(GetC(K_2934, "rb", ref _ic1027[1395])) * 0.9))), ((V)((-ToNum(GetC(K_2934, "w", ref _ic1027[1396]))))))));
}
}
InvokeC(tris_2938, "sort", ref _mc1258[215], Fn((V _arrowThis2982, int _argc2974, V a_2980, V b_2981, V _a2978, V _a2979, V[] _rest2975) => {
return ((V)((ToNum(GetI(a_2980, 0)) - ToNum(GetI(b_2981, 0)))));
}, 2, "", true));
pth_2942 = Fn((V _arrowThis2990, int _argc2983, V L_2989, V _a2986, V _a2987, V _a2988, V[] _rest2984) => {
MC[] _mc3007 = _mc;
return InvokeC(InvokeC(L_2989, "map", ref _mc3007[216], Fn((V _arrowThis3006, int _argc2991, V _a2993, V _a2994, V _a2995, V _a2996, V[] _rest2992) => {
V z_2999 = default;
V a_3001 = default;
V b_3003 = default;
V c_3005 = default;
{ V _t2997 = ListOf(_a2993);
{ V _t2998 = GetIdx(_t2997, 0D);
z_2999 = _t2998; }
{ V _t3000 = GetIdx(_t2997, 1D);
a_3001 = _t3000; }
{ V _t3002 = GetIdx(_t2997, 2D);
b_3003 = _t3002; }
{ V _t3004 = GetIdx(_t2997, 3D);
c_3005 = _t3004; }
}
return ((V)(JsStrBuf.Begin().S("M").N(H400(ToNum(GetI(a_3001, 0)))).S(" ").N(H400(ToNum(GetI(a_3001, 1)))).S(" L").N(H400(ToNum(GetI(b_3003, 0)))).S(" ").N(H400(ToNum(GetI(b_3003, 1)))).S(" L").N(H400(ToNum(GetI(c_3005, 0)))).S(" ").N(H400(ToNum(GetI(c_3005, 1)))).S("Z").End()));
}, 1, "", true)), "join", ref _mc3007[217], ((V)(" ")));
}, 1, "", true);
Call(set_1003, V.Undef, GetC(E_946, "mane", ref _ic1027[1397]), ((V)("d")), Call(pth_2942, V.Undef, InvokeC(tris_2938, "filter", ref _mc1258[218], Fn((V _arrowThis3015, int _argc3008, V t_3014, V _a3011, V _a3012, V _a3013, V[] _rest3009) => {
return (LtN(GetI(t_3014, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
if (Truthy(GetC(E_946, "maneF", ref _ic1027[1398]))) {
Call(set_1003, V.Undef, GetC(E_946, "maneF", ref _ic1027[1399]), ((V)("d")), Call(pth_2942, V.Undef, InvokeC(tris_2938, "filter", ref _mc1258[219], Fn((V _arrowThis3023, int _argc3016, V t_3022, V _a3019, V _a3020, V _a3021, V[] _rest3017) => {
return (GeN(GetI(t_3022, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
}
} else {
if (Truthy(GetC(E_946, "mane", ref _ic1027[1400]))) {
double k_3024 = 0;
double rp_3025 = 0;
double tt_3026 = 0;
V HC_3027 = default;
V T_3028 = default;
k_3024 = ((1D + (H396(ToNum(GetC(P_942, "wide", ref _ic1027[1401])), 0D, 1D) * 0.1)) + (Max(0D, sq_975) * 0.05));
rp_3025 = (0.025 + (H396(ToNum(GetC(P_942, "wide", ref _ic1027[1402])), 0D, 1D) * 0.05));
tt_3026 = (ToNum(now_943) / 260D);
HC_3027 = (GetC(GetC(D_944, "mane", ref _ic1027[1403]), "c", ref _ic1027[1404]) is var _t3029 && Truthy(_t3029) ? _t3029 : Arr(HX_949, HY_950));
T_3028 = (SEqS(GetC(GetC(D_944, "mane", ref _ic1027[1405]), "mode", ref _ic1027[1406]), "body") ? glob_981 : headT_987);
Call(set_1003, V.Undef, GetC(E_946, "mane", ref _ic1027[1407]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "mane", ref _ic1027[1408]), FnTup((V _arrowThis3038, int _argc3030, V x_3036, V y_3037, V _a3034, V _a3035, V[] _rest3031) => {
IC[] _ic3043 = _ic;
double dx_3039 = 0;
double dy_3040 = 0;
double th_3041 = 0;
double m_3042 = 0;
dx_3039 = (ToNum(x_3036) - ToNum(GetI(HC_3027, 0)));
dy_3040 = (ToNum(y_3037) - ToNum(GetI(HC_3027, 1)));
th_3041 = FdLibm.Atan2(dy_3040, dx_3039);
m_3042 = (k_3024 * (1D + ((rp_3025 * H396(ToNum(GetC(P_942, "wide", ref _ic3043[1409])), 0D, 1D)) * FdLibm.Sin((th_3041 * 7D)))));
return CallT(T_3028, V.Undef, Add(GetI(HC_3027, 0), ((V)((dx_3039 * m_3042)))), Add(GetI(HC_3027, 1), ((V)((dy_3040 * m_3042)))));
return default;
}, 2, "", true)));
}
}
}
}
InvokeC((GetC(E_946, "hx", ref _ic1027[1411]) is var _t3054 && Truthy(_t3054) ? _t3054 : Arr()), "forEach", ref _mc1258[220], Fn((V _arrowThis3052, int _argc3044, V el_3050, V i_3051, V _a3048, V _a3049, V[] _rest3045) => {
IC[] _ic3053 = _ic;
return Call(set_1003, V.Undef, el_3050, ((V)("d")), Call(toD_27, V.Undef, GetK(GetC(R_945, "hx", ref _ic3053[1410]), i_3051), wrapF_993));
}, 2, "", true));
if (Truthy(GetLen(GetC(E_946, "crown", ref _ic1027[1412])))) {
double ang_3055 = 0;
V bx_3056 = default;
V by_3057 = default;
double c_3058 = 0;
double sn_3059 = 0;
ang_3055 = (((((ToNum(GetC(P_942, "earR", ref _ic1027[1413])) - ToNum(GetC(P_942, "earL", ref _ic1027[1414]))) * 0.25) - (ToNum((GetC(I_941, "ed", ref _ic1027[1415]) is var _t3060 && Truthy(_t3060) ? _t3060 : ((V)(0D)))) * 2.5)) + (ToNum(GetC(P_942, "htilt", ref _ic1027[1416])) * 0.3)) * D2R_11);
{ V _t3061 = GetC(D_944, "crownBase", ref _ic1027[1417]);
{ V _t3062 = ListOf(_t3061);
{ V _t3063 = GetIdx(_t3062, 0D);
bx_3056 = _t3063; }
{ V _t3064 = GetIdx(_t3062, 1D);
by_3057 = _t3064; }
} }
c_3058 = FdLibm.Cos(ang_3055);
sn_3059 = FdLibm.Sin(ang_3055);
InvokeC(GetC(E_946, "crown", ref _ic1027[1422]), "forEach", ref _mc1258[221], Fn((V _arrowThis3073, int _argc3065, V el_3071, V i_3072, V _a3069, V _a3070, V[] _rest3066) => {
IC[] _ic3074 = _ic;
return Call(set_1003, V.Undef, el_3071, ((V)("d")), Call(toD_27, V.Undef, GetK(GetC(R_945, "crown", ref _ic3074[1418]), i_3072), FnTup((V _arrowThis3083, int _argc3075, V x_3081, V y_3082, V _a3079, V _a3080, V[] _rest3076) => {
IC[] _ic3086 = _ic;
double vx_3084 = 0;
double vy_3085 = 0;
vx_3084 = (ToNum(x_3081) - ToNum(bx_3056));
vy_3085 = (ToNum(y_3082) - ToNum(by_3057));
return CallT(sph_989, V.Undef, ((V)((ToNum(Add(bx_3056, ((V)((vx_3084 * c_3058))))) - (vy_3085 * sn_3059)))), Add(Add(Add(Add(by_3057, ((V)((vx_3084 * sn_3059)))), ((V)((vy_3085 * c_3058)))), ((V)((Min(0D, sq_975) * 2D)))), (GetC(D_944, "crownDy", ref _ic3086[1419]) is var _t3087 && Truthy(_t3087) ? _t3087 : ((V)(0D)))), (!GetC(D_944, "crownZ", ref _ic3086[1421]).IsNullish ? GetC(D_944, "crownZ", ref _ic3086[1420]) : ((V)((-3D)))));
return default;
}, 2, "", true)));
}, 2, "", true));
}
if (Truthy(GetLen(GetC(E_946, "pup", ref _ic1027[1423])))) {
V pcx_3088 = default;
V pcy_3089 = default;
V pr_3090 = default;
V BX_3091 = default;
V BY_3092 = default;
V BW_3093 = default;
V BH_3094 = default;
double t_3095 = 0;
double pdt_3096 = 0;
double pj_3097 = 0;
double fb_3098 = 0;
double td_3099 = 0;
double tl_3100 = 0;
double ca_3101 = 0;
double sa_3102 = 0;
double sq_3103 = 0;
double bl_3104 = 0;
{ V _t3105 = (GetC(D_944, "pupC", ref _ic1027[1424]) is var _t3106 && Truthy(_t3106) ? _t3106 : Arr(((V)(50D)), ((V)(71D)), ((V)(11D))));
{ V _t3107 = ListOf(_t3105);
{ V _t3108 = GetIdx(_t3107, 0D);
pcx_3088 = _t3108; }
{ V _t3109 = GetIdx(_t3107, 1D);
pcy_3089 = _t3109; }
{ V _t3110 = GetIdx(_t3107, 2D);
pr_3090 = _t3110; }
} }
{ V _t3111 = GetC(D_944, "body", ref _ic1027[1425]);
{ V _t3112 = ListOf(_t3111);
{ V _t3113 = GetIdx(_t3112, 0D);
BX_3091 = _t3113; }
{ V _t3114 = GetIdx(_t3112, 1D);
BY_3092 = _t3114; }
{ V _t3115 = GetIdx(_t3112, 2D);
BW_3093 = _t3115; }
{ V _t3116 = GetIdx(_t3112, 3D);
BH_3094 = _t3116; }
} }
t_3095 = (ToNum(now_943) / 1000D);
pdt_3096 = (Truthy(GetC(I_941, "pjT", ref _ic1027[1427])) ? Min(0.05, ((ToNum(now_943) - ToNum(GetC(I_941, "pjT", ref _ic1027[1426]))) / 1000D)) : 0.016);
SetC(I_941, "pjT", now_943, ref _ic1027[1428]);
SetC(I_941, "pj", Add((GetC(I_941, "pj", ref _ic1027[1429]) is var _t3117 && Truthy(_t3117) ? _t3117 : ((V)(0D))), ((V)((((Truthy(InvokeC(NewRegExp(RX4, "dance", ""), "test", ref _mc1258[222], GetC(GetC(I_941, "cur", ref _ic1027[1430]), "name", ref _ic1027[1431]))) ? 1D : 0D) - ToNum((GetC(I_941, "pj", ref _ic1027[1432]) is var _t3118 && Truthy(_t3118) ? _t3118 : ((V)(0D))))) * Min(1D, (pdt_3096 * 5D)))))), ref _ic1027[1433]);
pj_3097 = H394(ToNum(GetC(I_941, "pj", ref _ic1027[1434])));
fb_3098 = (ToNum(Add(pcy_3089, pr_3090)) - 1D);
td_3099 = ((((FdLibm.Sin((t_3095 * 1.3)) * 6D) * (1D - pj_3097)) + ((FdLibm.Sin(((t_3095 * System.Math.PI) * 2D)) * 9D) * pj_3097)) + (H396(ToNum((GetC(I_941, "ed", ref _ic1027[1435]) is var _t3119 && Truthy(_t3119) ? _t3119 : ((V)(0D)))), (-4D), 4D) * 2D));
tl_3100 = (td_3099 * D2R_11);
ca_3101 = FdLibm.Cos(tl_3100);
sa_3102 = FdLibm.Sin(tl_3100);
sq_3103 = ((((FdLibm.Sin((t_3095 * 2.6)) * 0.03) * (1D - pj_3097)) - ((H396(ToNum((GetC(P_942, "sq", ref _ic1027[1436]) is var _t3120 && Truthy(_t3120) ? _t3120 : ((V)(0D)))), (-0.3), 0.3) * 0.7) * pj_3097)) + (H396(ToNum((GetC(I_941, "ld", ref _ic1027[1437]) is var _t3121 && Truthy(_t3121) ? _t3121 : ((V)(0D)))), (-6D), 6D) * 0.008));
bl_3104 = (((ToNum(now_943) % 3400D) < 150D) ? 0.12 : 1D);
InvokeC(GetC(E_946, "pup", ref _ic1027[1468]), "forEach", ref _mc1258[223], Fn((V _arrowThis3130, int _argc3122, V el_3128, V i_3129, V _a3126, V _a3127, V[] _rest3123) => {
IC[] _ic3136 = _ic;
V h_3131 = default;
double ea_3132 = 0;
double ec_3133 = 0;
double es_3134 = 0;
double cs_3135 = 0;
h_3131 = GetK(GetC(D_944, "pup", ref _ic3136[1438]), i_3129);
ea_3132 = (Truthy(GetC(h_3131, "ear", ref _ic3136[1441])) ? ((((-ToNum(GetI(GetC(h_3131, "ear", ref _ic3136[1439]), 2))) * (((5D + ((FdLibm.Sin(((t_3095 * 2.6) - 0.9)) * 5D) * (1D - pj_3097))) + ((System.Math.Abs(FdLibm.Sin((((t_3095 * System.Math.PI) * 2D) - 0.6))) * 16D) * pj_3097)) + (H396(ToNum((GetC(I_941, "ld", ref _ic3136[1440]) is var _t3137 && Truthy(_t3137) ? _t3137 : ((V)(0D)))), (-6D), 6D) * 1.2))) * D2R_11) - ((td_3099 * 0.5) * D2R_11)) : 0D);
ec_3133 = FdLibm.Cos(ea_3132);
es_3134 = FdLibm.Sin(ea_3132);
cs_3135 = (Truthy(GetC(h_3131, "cheek", ref _ic3136[1442])) ? (1D + (pj_3097 * 0.18)) : 1D);
if (Truthy((((GetC(h_3131, "shine", ref _ic3136[1443]) is var _t3138 && Truthy(_t3138) ? _t3138 : GetC(h_3131, "mouthLine", ref _ic3136[1444])) is var _t3139 && Truthy(_t3139) ? _t3139 : GetC(h_3131, "joy", ref _ic3136[1445])) is var _t3140 && Truthy(_t3140) ? _t3140 : GetC(h_3131, "cheek", ref _ic3136[1446])))) {
Call(set_1003, V.Undef, el_3128, ((V)("opacity")), ((V)(H400((Truthy(GetC(h_3131, "joy", ref _ic3136[1450])) ? pj_3097 : (Truthy(GetC(h_3131, "cheek", ref _ic3136[1449])) ? Min(1D, ToNum(Add((GetC(h_3131, "op", ref _ic3136[1447]) is var _t3141 && Truthy(_t3141) ? _t3141 : ((V)(1D))), ((V)((pj_3097 * 0.4)))))) : (ToNum((GetC(h_3131, "op", ref _ic3136[1448]) is var _t3142 && Truthy(_t3142) ? _t3142 : ((V)(1D)))) * (1D - pj_3097))))))));
}
Call(set_1003, V.Undef, el_3128, ((V)("d")), Call(toD_27, V.Undef, GetK(GetC(R_945, "pup", ref _ic3136[1451]), i_3129), FnTup((V _arrowThis3151, int _argc3143, V x_3149, V y_3150, V _a3147, V _a3148, V[] _rest3144) => {
IC[] _ic3161 = _ic;
double u0_3152 = 0;
double v0_3153 = 0;
double zp_3154 = 0;
double p_3155 = 0;
double q_3156 = 0;
double dx_3157 = 0;
double v_3158 = 0;
double wc_3159 = 0;
double zb_3160 = 0;
if (Truthy(GetC(h_3131, "eye", ref _ic3161[1452]))) {
double dy_3162 = 0;
dy_3162 = (ToNum(y_3150) - ToNum(GetI(GetC(h_3131, "eye", ref _ic3161[1453]), 1)));
y_3150 = ((V)(((ToNum(GetI(GetC(h_3131, "eye", ref _ic3161[1454]), 1)) - (pj_3097 * 0.5)) + (dy_3162 * ((dy_3162 > 0D) ? (bl_3104 * (1D - (1.75 * pj_3097))) : bl_3104)))));
}
if (Truthy(GetC(h_3131, "joy", ref _ic3161[1455]))) {
y_3150 = Add(GetI(GetC(h_3131, "joy", ref _ic3161[1456]), 1), ((V)(((ToNum(y_3150) - ToNum(GetI(GetC(h_3131, "joy", ref _ic3161[1457]), 1))) * Max(0.05, pj_3097)))));
}
if (Truthy(GetC(h_3131, "cheek", ref _ic3161[1458]))) {
x_3149 = Add(GetI(GetC(h_3131, "cheek", ref _ic3161[1459]), 0), ((V)(((ToNum(x_3149) - ToNum(GetI(GetC(h_3131, "cheek", ref _ic3161[1460]), 0))) * cs_3135))));
y_3150 = Add(GetI(GetC(h_3131, "cheek", ref _ic3161[1461]), 1), ((V)(((ToNum(y_3150) - ToNum(GetI(GetC(h_3131, "cheek", ref _ic3161[1462]), 1))) * cs_3135))));
}
if (Truthy(GetC(h_3131, "ear", ref _ic3161[1463]))) {
double p_3163 = 0;
double q_3164 = 0;
p_3163 = (ToNum(x_3149) - ToNum(GetI(GetC(h_3131, "ear", ref _ic3161[1464]), 0)));
q_3164 = (ToNum(y_3150) - ToNum(GetI(GetC(h_3131, "ear", ref _ic3161[1465]), 1)));
x_3149 = ((V)((ToNum(Add(GetI(GetC(h_3131, "ear", ref _ic3161[1466]), 0), ((V)((p_3163 * ec_3133))))) - (q_3164 * es_3134))));
y_3150 = Add(Add(GetI(GetC(h_3131, "ear", ref _ic3161[1467]), 1), ((V)((p_3163 * es_3134)))), ((V)((q_3164 * ec_3133))));
}
u0_3152 = (ToNum(x_3149) - ToNum(pcx_3088));
v0_3153 = (ToNum(y_3150) - ToNum(pcy_3089));
zp_3154 = ((System.Math.Sqrt(Max(0D, (1D - (((u0_3152 * u0_3152) + (v0_3153 * v0_3153)) / (ToNum(pr_3090) * ToNum(pr_3090)))))) * ToNum(pr_3090)) * 0.5);
x_3149 = Add(pcx_3088, ((V)((u0_3152 * (1D - (sq_3103 * 0.5))))));
y_3150 = ((V)((fb_3098 + ((ToNum(y_3150) - fb_3098) * (1D + sq_3103)))));
p_3155 = (ToNum(x_3149) - ToNum(pcx_3088));
q_3156 = (ToNum(y_3150) - fb_3098);
x_3149 = ((V)((ToNum(Add(pcx_3088, ((V)((p_3155 * ca_3101))))) - (q_3156 * sa_3102))));
y_3150 = ((V)(((fb_3098 + (p_3155 * sa_3102)) + (q_3156 * ca_3101))));
dx_3157 = (ToNum(x_3149) - ToNum(BX_3091));
v_3158 = H396(((ToNum(y_3150) - ToNum(BY_3092)) / ToNum(BH_3094)), (-1D), 1D);
wc_3159 = (ToNum(BW_3093) * System.Math.Sqrt((1D - ((v_3158 * v_3158) * 0.36))));
zb_3160 = System.Math.Sqrt(Max(0D, ((wc_3159 * wc_3159) - (dx_3157 * dx_3157))));
return CallT(glob_981, V.Undef, Add(Add(BX_3091, ((V)((dx_3157 * cyb_964)))), ((V)(((zb_3160 + zp_3154) * syb_965)))), y_3150);
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
Call(set_1003, V.Undef, GetC(GetC(I_941, "pg", ref _ic1027[1469]), "pup", ref _ic1027[1470]), ((V)("opacity")), ((V)(H400(H394(((cyb_964 + 0.15) / 0.35))))));
}
if (Truthy(GetC(E_946, "cr", ref _ic1027[1471]))) {
V C_3165 = default;
V Q_3166 = default;
double N_3167 = 0;
V W_3168 = default;
V ty_3169 = default;
V keys2_3170 = default;
V RB_3171 = default;
V rS_3172 = default;
V pt_3173 = default;
V dep_3174 = default;
V P2_3175 = default;
V hx_3176 = default;
V cD_3177 = default;
V cB_3178 = default;
V cL_3179 = default;
V mix_3180 = default;
V vis_3181 = default;
double k0_3182 = 0;
V run_3183 = default;
V line_3184 = default;
Call(set_1003, V.Undef, GetI(GetC(GetC(E_946, "cr", ref _ic1027[1472]), "mk", ref _ic1027[1473]), 0), ((V)("d")), InvokeC(GetC(E_946, "body", ref _ic1027[1474]), "getAttribute", ref _mc1258[224], ((V)("d"))));
Call(set_1003, V.Undef, GetI(GetC(GetC(E_946, "cr", ref _ic1027[1475]), "mk", ref _ic1027[1476]), 1), ((V)("d")), skD_1006);
C_3165 = GetC(GetC(D_944, "collar", ref _ic1027[1477]), "ring", ref _ic1027[1478]);
Q_3166 = GetC(E_946, "cr", ref _ic1027[1479]);
N_3167 = 48D;
W_3168 = GetC(C_3165, "w", ref _ic1027[1480]);
ty_3169 = Fn((V _arrowThis3192, int _argc3185, V t_3191, V _a3188, V _a3189, V _a3190, V[] _rest3186) => {
IC[] _ic3194 = _ic;
double c_3193 = 0;
c_3193 = FdLibm.Cos(ToNum(t_3191));
return Add(GetC(C_3165, "ys", ref _ic3194[1481]), ((V)(((ToNum(((c_3193 >= 0D) ? GetC(C_3165, "af", ref _ic3194[1482]) : GetC(C_3165, "ab", ref _ic3194[1483]))) * c_3193) * c_3193))));
return default;
}, 1, "", true);
keys2_3170 = keys_1009;
SetC(keys2_3170, "collar", ((V)(1.5)), ref _ic1027[1484]);
RB_3171 = GetC(D_944, "body", ref _ic1027[1485]);
rS_3172 = Fn((V _arrowThis3202, int _argc3195, V y_3201, V _a3198, V _a3199, V _a3200, V[] _rest3196) => {
IC[] _ic3205 = _ic;
double a_3203 = 0;
double b_3204 = 0;
a_3203 = ((ToNum(y_3201) - ToNum(HY_950)) / ToNum(SRY_954));
b_3204 = ((ToNum(y_3201) - ToNum(GetI(RB_3171, 1))) / ToNum(GetI(RB_3171, 3)));
return Add(((V)(Max((((a_3203 * a_3203) < 1D) ? (ToNum(SR_952) * System.Math.Sqrt((1D - (a_3203 * a_3203)))) : 0D), (((b_3204 * b_3204) < 1D) ? (ToNum(GetI(RB_3171, 2)) * System.Math.Sqrt((1D - (b_3204 * b_3204)))) : 0D)))), (GetC(C_3165, "pad", ref _ic3205[1486]) is var _t3206 && Truthy(_t3206) ? _t3206 : ((V)(0.25))));
return default;
}, 1, "", true);
pt_3173 = FnTup((V _arrowThis3215, int _argc3207, V t_3213, V dy_3214, V _a3211, V _a3212, V[] _rest3208) => {
V y_3216 = default;
V r_3217 = default;
y_3216 = Add(Call(ty_3169, V.Undef, t_3213), dy_3214);
r_3217 = Call(rS_3172, V.Undef, y_3216);
return CallT(byw_1001, V.Undef, ((V)((50D + (ToNum(r_3217) * FdLibm.Sin(ToNum(t_3213)))))), y_3216, ((V)((ToNum(r_3217) * FdLibm.Cos(ToNum(t_3213))))));
return default;
}, 2, "", true);
dep_3174 = Fn((V _arrowThis3225, int _argc3218, V t_3224, V _a3221, V _a3222, V _a3223, V[] _rest3219) => {
IC[] _ic3226 = _ic;
return ((V)(((((-ToNum(GetC(C_3165, "rx", ref _ic3226[1487]))) * FdLibm.Sin(ToNum(t_3224))) * syb_965) + ((ToNum(GetC(C_3165, "rz", ref _ic3226[1488])) * FdLibm.Cos(ToNum(t_3224))) * cyb_964))));
}, 1, "", true);
P2_3175 = Fn((V _arrowThis3234, int _argc3227, V q_3233, V _a3230, V _a3231, V _a3232, V[] _rest3228) => {
return ((V)(JsStrBuf.Begin().N(H400(ToNum(GetI(q_3233, 0)))).S(" ").N(H400(ToNum(GetI(q_3233, 1)))).End()));
}, 1, "", true);
hx_3176 = FnTup((V _arrowThis3242, int _argc3235, V c_3241, V _a3238, V _a3239, V _a3240, V[] _rest3236) => {
MC[] _mc3243 = _mc;
return new Tup(((V)(ParseInt(InvokeC(c_3241, "slice", ref _mc3243[225], ((V)(1D)), ((V)(3D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3241, "slice", ref _mc3243[226], ((V)(3D)), ((V)(5D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3241, "slice", ref _mc3243[227], ((V)(5D)), ((V)(7D))), ((V)(16D))))));
}, 1, "", true);
cD_3177 = Call(hx_3176, V.Undef, GetC(C_3165, "dark", ref _ic1027[1489]));
cB_3178 = Call(hx_3176, V.Undef, GetC(GetC(D_944, "collar", ref _ic1027[1490]), "fill", ref _ic1027[1491]));
cL_3179 = Call(hx_3176, V.Undef, GetC(C_3165, "light", ref _ic1027[1492]));
mix_3180 = Fn((V _arrowThis3253, int _argc3244, V a_3250, V b_3251, V f_3252, V _a3249, V[] _rest3245) => {
MC[] _mc3263 = _mc;
return InvokeC(a_3250, "map", ref _mc3263[228], Fn((V _arrowThis3262, int _argc3254, V v_3260, V i_3261, V _a3258, V _a3259, V[] _rest3255) => {
return ((V)(Round(ToNum(Add(v_3260, ((V)(((ToNum(GetK(b_3251, i_3261)) - ToNum(v_3260)) * ToNum(f_3252)))))))));
}, 2, "", true));
}, 3, "", true);
vis_3181 = Arr();
{
double i_3264 = 0;
i_3264 = 0D;
while (true) {
if (!((i_3264 < N_3167))) break;
double t0_3266 = 0;
double t1_3267 = 0;
double tm_3268 = 0;
V seg_3269 = default;
double nx_3270 = 0;
double nz_3271 = 0;
double lam_3272 = 0;
V col_3273 = default;
V cs_3274 = default;
t0_3266 = ((i_3264 / N_3167) * TAU_12);
t1_3267 = (((i_3264 + 1D) / N_3167) * TAU_12);
tm_3268 = ((t0_3266 + t1_3267) / 2D);
seg_3269 = GetIdx(GetC(Q_3166, "segs", ref _ic1027[1493]), i_3264);
if (LeN(Call(dep_3174, V.Undef, ((V)(tm_3268))), 0D)) {
InvokeC(seg_3269, "setAttribute", ref _mc1258[229], ((V)("d")), ((V)("")));
goto _cont3265;
}
PushC(vis_3181, ref _mc1258[230], ((V)(i_3264)));
nx_3270 = ((FdLibm.Sin(tm_3268) * cyb_964) + (FdLibm.Cos(tm_3268) * syb_965));
nz_3271 = (((-FdLibm.Sin(tm_3268)) * syb_965) + (FdLibm.Cos(tm_3268) * cyb_964));
lam_3272 = H396(((((-0.42) * nx_3270) + (0.9 * nz_3271)) / 0.993), 0D, 1D);
col_3273 = ((lam_3272 < 0.6) ? Call(mix_3180, V.Undef, cD_3177, cB_3178, ((V)((lam_3272 / 0.6)))) : Call(mix_3180, V.Undef, cB_3178, cL_3179, ((V)((((lam_3272 - 0.6) / 0.4) * 0.45)))));
cs_3274 = ((V)(JsStrBuf.Begin().S("rgb(").V(InvokeC(col_3273, "join", ref _mc1258[231], ((V)(",")))).S(")").End()));
Call(set_1003, V.Undef, seg_3269, ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3173, V.Undef, ((V)(t0_3266)), ((V)(0D))), Call(pt_3173, V.Undef, ((V)(t1_3267)), ((V)(0D))), Call(pt_3173, V.Undef, ((V)(t1_3267)), W_3168), Call(pt_3173, V.Undef, ((V)(t0_3266)), W_3168)), "map", ref _mc1258[232], P2_3175), "join", ref _mc1258[233], ((V)("L")))).S("Z").End())));
Call(set_1003, V.Undef, seg_3269, ((V)("fill")), cs_3274);
Call(set_1003, V.Undef, seg_3269, ((V)("stroke")), cs_3274);
_cont3265: ;
i_3264++;
}
}
k0_3182 = 0D;
{
double j_3275 = 0;
j_3275 = 0D;
while (true) {
if (!(Lt(((V)(j_3275)), GetLen(vis_3181)))) break;
if (!SEqN(GetIdx(vis_3181, ((ToNum(Add(((V)(j_3275)), GetLen(vis_3181))) - 1D) % ToNum(GetLen(vis_3181)))), ((ToNum(Add(GetIdx(vis_3181, j_3275), ((V)(N_3167)))) - 1D) % N_3167))) {
k0_3182 = j_3275;
break;
}
j_3275++;
}
}
run_3183 = InvokeC(InvokeC(vis_3181, "slice", ref _mc1258[235], ((V)(k0_3182))), "concat", ref _mc1258[236], InvokeC(vis_3181, "slice", ref _mc1258[234], ((V)(0D)), ((V)(k0_3182))));
line_3184 = Fn((V _arrowThis3284, int _argc3277, V dy_3283, V _a3280, V _a3281, V _a3282, V[] _rest3278) => {
MC[] _mc3293 = _mc;
return ((V)((Truthy(GetLen(run_3183)) ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(run_3183, "map", ref _mc3293[237], Fn((V _arrowThis3292, int _argc3285, V i_3291, V _a3288, V _a3289, V _a3290, V[] _rest3286) => {
return Call(P2_3175, V.Undef, Call(pt_3173, V.Undef, ((V)(((ToNum(i_3291) / N_3167) * TAU_12))), dy_3283));
}, 1, "", true)), "concat", ref _mc3293[238], Arr(Call(P2_3175, V.Undef, Call(pt_3173, V.Undef, ((V)(((ToNum(Add(GetIdx(run_3183, (ToNum(GetLen(run_3183)) - 1D)), ((V)(1D)))) / N_3167) * TAU_12))), dy_3283)))), "join", ref _mc3293[239], ((V)("L")))).End() : "")));
}, 1, "", true);
Call(set_1003, V.Undef, GetC(Q_3166, "sh", ref _ic1027[1494]), ((V)("d")), Call(line_3184, V.Undef, Add(W_3168, ((V)(0.7)))));
Call(set_1003, V.Undef, GetC(Q_3166, "hl", ref _ic1027[1495]), ((V)("d")), Call(line_3184, V.Undef, ((V)(0.45))));
Call(set_1003, V.Undef, GetC(Q_3166, "lo", ref _ic1027[1496]), ((V)("d")), Call(line_3184, V.Undef, ((V)((ToNum(W_3168) - 0.35)))));
Call(set_1003, V.Undef, GetC(Q_3166, "st", ref _ic1027[1497]), ((V)("d")), Call(line_3184, V.Undef, ((V)((ToNum(W_3168) * 0.5)))));
{
V db_3294 = default;
double o_3295 = 0;
double d1_3296 = 0;
double d2_3297 = 0;
V Bq_3298 = default;
db_3294 = Call(dep_3174, V.Undef, ((V)(System.Math.PI)));
o_3295 = H394(((ToNum(db_3294) - 5D) / 5D));
d1_3296 = (2.4 / ToNum(GetC(C_3165, "rz", ref _ic1027[1498])));
d2_3297 = (1.25 / ToNum(GetC(C_3165, "rz", ref _ic1027[1499])));
Bq_3298 = Fn((V _arrowThis3308, int _argc3299, V a_3305, V y0_3306, V y1_3307, V _a3304, V[] _rest3300) => {
MC[] _mc3309 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3173, V.Undef, ((V)((System.Math.PI - ToNum(a_3305)))), y0_3306), Call(pt_3173, V.Undef, Add(((V)(System.Math.PI)), a_3305), y0_3306), Call(pt_3173, V.Undef, Add(((V)(System.Math.PI)), a_3305), y1_3307), Call(pt_3173, V.Undef, ((V)((System.Math.PI - ToNum(a_3305)))), y1_3307)), "map", ref _mc3309[240], P2_3175), "join", ref _mc3309[241], ((V)("L")))).S("Z").End()));
}, 3, "", true);
if ((o_3295 > 0.01)) {
Call(set_1003, V.Undef, GetC(Q_3166, "bk", ref _ic1027[1500]), ((V)("d")), Call(Bq_3298, V.Undef, ((V)(d1_3296)), ((V)((-0.9))), Add(W_3168, ((V)(0.9)))));
Call(set_1003, V.Undef, GetC(Q_3166, "bki", ref _ic1027[1501]), ((V)("d")), Call(Bq_3298, V.Undef, ((V)(d2_3297)), ((V)(0.25)), ((V)((ToNum(W_3168) - 0.25)))));
Call(set_1003, V.Undef, GetC(Q_3166, "bkp", ref _ic1027[1502]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(P2_3175, V.Undef, Call(pt_3173, V.Undef, ((V)((System.Math.PI - d2_3297))), ((V)((ToNum(W_3168) / 2D)))))).S("L").V(Call(P2_3175, V.Undef, Call(pt_3173, V.Undef, ((V)((System.Math.PI + (d1_3296 * 0.15)))), ((V)((ToNum(W_3168) / 2D)))))).End())));
} else {
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1258[242], Fn((V _arrowThis3317, int _argc3310, V k_3316, V _a3313, V _a3314, V _a3315, V[] _rest3311) => {
return Call(set_1003, V.Undef, GetK(Q_3166, k_3316), ((V)("d")), ((V)("")));
}, 1, "", true));
}
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1258[243], Fn((V _arrowThis3325, int _argc3318, V k_3324, V _a3321, V _a3322, V _a3323, V[] _rest3319) => {
return Call(set_1003, V.Undef, GetK(Q_3166, k_3324), ((V)("opacity")), ((V)(H400(o_3295))));
}, 1, "", true));
}
{
V T_3326 = default;
Tup A_3327 = default;
V df_3328 = default;
double o_3329 = 0;
V G2_3330 = default;
double dt_3331 = 0;
double vx_3332 = 0;
double vy_3333 = 0;
double ax_3334 = 0;
double ay_3335 = 0;
V Lh_3336 = default;
double g_3337 = 0;
V a_3338 = default;
Tup rc_3339 = default;
V tc_3340 = default;
double fx_3341 = 0;
V rot_3342 = default;
T_3326 = GetC(D_944, "tag", ref _ic1027[1503]);
A_3327 = CallT(pt_3173, V.Undef, ((V)(0D)), Add(W_3168, ((V)(0.2))));
df_3328 = Call(dep_3174, V.Undef, ((V)(0D)));
o_3329 = H394(((cyb_964 + 0.06) / 0.16));
G2_3330 = (GetC(I_941, "tgp", ref _ic1027[1504]) is var _t3343 && Truthy(_t3343) ? _t3343 : SetC(I_941, "tgp", Lit(ref _sh[22], _ln[22], ((V)(0D)), ((V)(0D)), A_3327.Get(0), A_3327.Get(1), ((V)(0D)), ((V)(0D)), now_943), ref _ic1027[1505]));
dt_3331 = H396(((ToNum(now_943) - ToNum(GetC(G2_3330, "t", ref _ic1027[1506]))) / 1000D), 0.001, 0.05);
vx_3332 = ((ToNum(A_3327.Get(0)) - ToNum(GetC(G2_3330, "x", ref _ic1027[1507]))) / dt_3331);
vy_3333 = ((ToNum(A_3327.Get(1)) - ToNum(GetC(G2_3330, "y", ref _ic1027[1508]))) / dt_3331);
ax_3334 = H396(((vx_3332 - ToNum(GetC(G2_3330, "vx", ref _ic1027[1509]))) / dt_3331), (-4000D), 4000D);
ay_3335 = H396(((vy_3333 - ToNum(GetC(G2_3330, "vy", ref _ic1027[1510]))) / dt_3331), (-4000D), 4000D);
Lh_3336 = Add(GetC(T_3326, "r", ref _ic1027[1511]), ((V)(1.7)));
g_3337 = 700D;
OpSetC(G2_3330, "v", 0, ((V)(((((((-(g_3337 - ay_3335)) / ToNum(Lh_3336)) * FdLibm.Sin(ToNum(GetC(G2_3330, "a", ref _ic1027[1512])))) - ((ax_3334 / ToNum(Lh_3336)) * FdLibm.Cos(ToNum(GetC(G2_3330, "a", ref _ic1027[1513]))))) - (3.2 * ToNum(GetC(G2_3330, "v", ref _ic1027[1514])))) * dt_3331))), ref _ic1027[1515]);
SetC(G2_3330, "a", ((V)(H396(ToNum(Add(GetC(G2_3330, "a", ref _ic1027[1516]), ((V)((ToNum(GetC(G2_3330, "v", ref _ic1027[1517])) * dt_3331))))), (-0.95), 0.95))), ref _ic1027[1518]);
SetC(G2_3330, "x", A_3327.Get(0), ref _ic1027[1519]);
SetC(G2_3330, "y", A_3327.Get(1), ref _ic1027[1520]);
SetC(G2_3330, "vx", ((V)(vx_3332)), ref _ic1027[1521]);
SetC(G2_3330, "vy", ((V)(vy_3333)), ref _ic1027[1522]);
SetC(G2_3330, "t", now_943, ref _ic1027[1523]);
a_3338 = Add(GetC(G2_3330, "a", ref _ic1027[1524]), ((V)((FdLibm.Sin((ToNum(now_943) / 900D)) * 0.035))));
rc_3339 = new Tup(Add(A_3327.Get(0), ((V)((FdLibm.Sin(ToNum(a_3338)) * 1.1)))), Add(A_3327.Get(1), ((V)((FdLibm.Cos(ToNum(a_3338)) * 1.1)))));
tc_3340 = Arr(Add(A_3327.Get(0), ((V)((FdLibm.Sin(ToNum(a_3338)) * ToNum(Lh_3336))))), Add(A_3327.Get(1), ((V)((FdLibm.Cos(ToNum(a_3338)) * ToNum(Lh_3336))))));
fx_3341 = (0.22 + (0.78 * System.Math.Abs(cyb_964)));
rot_3342 = ((V)(JsStrBuf.Begin().S("rotate(").N(H400(((-ToNum(a_3338)) / D2R_11))).S(" ").V(InvokeC(Call(P2_3175, V.Undef, tc_3340), "replace", ref _mc1258[244], ((V)(" ")), ((V)(" ")))).S(")").End()));
Call(set_1003, V.Undef, GetC(Q_3166, "rg", ref _ic1027[1525]), ((V)("cx")), ((V)(H400(ToNum(rc_3339.Get(0))))));
Call(set_1003, V.Undef, GetC(Q_3166, "rg", ref _ic1027[1526]), ((V)("cy")), ((V)(H400(ToNum(rc_3339.Get(1))))));
Call(set_1003, V.Undef, GetC(Q_3166, "rg", ref _ic1027[1527]), ((V)("rx")), ((V)(H400((1.05 * fx_3341)))));
Call(set_1003, V.Undef, GetC(Q_3166, "rg", ref _ic1027[1528]), ((V)("ry")), ((V)(1.05)));
InvokeC(Arr(Arr(GetC(Q_3166, "tg", ref _ic1027[1531]), ((V)(1D))), Arr(GetC(Q_3166, "ti", ref _ic1027[1532]), ((V)(0.62)))), "forEach", ref _mc1258[245], Fn((V _arrowThis3355, int _argc3344, V _a3346, V _a3347, V _a3348, V _a3349, V[] _rest3345) => {
IC[] _ic3356 = _ic;
V e_3352 = default;
V k_3354 = default;
{ V _t3350 = ListOf(_a3346);
{ V _t3351 = GetIdx(_t3350, 0D);
e_3352 = _t3351; }
{ V _t3353 = GetIdx(_t3350, 1D);
k_3354 = _t3353; }
}
Call(set_1003, V.Undef, e_3352, ((V)("cx")), ((V)(H400(ToNum(GetI(tc_3340, 0))))));
Call(set_1003, V.Undef, e_3352, ((V)("cy")), ((V)(H400(ToNum(GetI(tc_3340, 1))))));
Call(set_1003, V.Undef, e_3352, ((V)("rx")), ((V)(H400(((ToNum(GetC(T_3326, "r", ref _ic3356[1529])) * ToNum(k_3354)) * fx_3341)))));
Call(set_1003, V.Undef, e_3352, ((V)("ry")), ((V)(H400((ToNum(GetC(T_3326, "r", ref _ic3356[1530])) * ToNum(k_3354))))));
Call(set_1003, V.Undef, e_3352, ((V)("transform")), rot_3342);
return default;
}, 1, "", true));
Call(set_1003, V.Undef, GetC(Q_3166, "gl", ref _ic1027[1533]), ((V)("cx")), ((V)(H400((ToNum(GetI(tc_3340, 0)) - ((ToNum(GetC(T_3326, "r", ref _ic1027[1534])) * 0.38) * fx_3341))))));
Call(set_1003, V.Undef, GetC(Q_3166, "gl", ref _ic1027[1535]), ((V)("cy")), ((V)(H400((ToNum(GetI(tc_3340, 1)) - (ToNum(GetC(T_3326, "r", ref _ic1027[1536])) * 0.42))))));
Call(set_1003, V.Undef, GetC(Q_3166, "gl", ref _ic1027[1537]), ((V)("rx")), ((V)(H400(((ToNum(GetC(T_3326, "r", ref _ic1027[1538])) * 0.3) * fx_3341)))));
Call(set_1003, V.Undef, GetC(Q_3166, "gl", ref _ic1027[1539]), ((V)("ry")), ((V)(H400((ToNum(GetC(T_3326, "r", ref _ic1027[1540])) * 0.2)))));
Call(set_1003, V.Undef, GetC(Q_3166, "gl", ref _ic1027[1541]), ((V)("transform")), rot_3342);
InvokeC(Arr(GetC(Q_3166, "rg", ref _ic1027[1542]), GetC(Q_3166, "tg", ref _ic1027[1543]), GetC(Q_3166, "ti", ref _ic1027[1544])), "forEach", ref _mc1258[246], Fn((V _arrowThis3364, int _argc3357, V e_3363, V _a3360, V _a3361, V _a3362, V[] _rest3358) => {
return Call(set_1003, V.Undef, e_3363, ((V)("opacity")), ((V)(H400(o_3329))));
}, 1, "", true));
Call(set_1003, V.Undef, GetC(Q_3166, "gl", ref _ic1027[1545]), ((V)("opacity")), ((V)(H400((o_3329 * 0.75)))));
}
}
if (Truthy(GetC(E_946, "collar", ref _ic1027[1546]))) {
if (Truthy(GetC(GetC(D_944, "collar", ref _ic1027[1547]), "head", ref _ic1027[1548]))) {
V T_3365 = default;
double fa_3366 = 0;
double ca_3367 = 0;
double sa_3368 = 0;
double fl_3369 = 0;
T_3365 = (GetC(D_944, "tag", ref _ic1027[1549]) is var _t3370 && Truthy(_t3370) ? _t3370 : Lit(ref _sh[23], _ln[23], ((V)(50D)), ((V)(66D))));
fa_3366 = (((((((-ToNum((GetC(I_941, "ed", ref _ic1027[1550]) is var _t3371 && Truthy(_t3371) ? _t3371 : ((V)(0D))))) * 4D) + (ToNum(GetC(P_942, "lean", ref _ic1027[1551])) * 1.5)) + (ToNum(GetC(P_942, "htilt", ref _ic1027[1552])) * 0.4)) - (ToNum((GetC(I_941, "ld", ref _ic1027[1553]) is var _t3372 && Truthy(_t3372) ? _t3372 : ((V)(0D)))) * 1.2)) + (FdLibm.Sin((ToNum(now_943) / 520D)) * 2D)) * D2R_11);
ca_3367 = FdLibm.Cos(fa_3366);
sa_3368 = FdLibm.Sin(fa_3366);
fl_3369 = ((1D + (FdLibm.Sin((ToNum(now_943) / 430D)) * 0.05)) + (H396(ToNum((GetC(I_941, "ld", ref _ic1027[1554]) is var _t3373 && Truthy(_t3373) ? _t3373 : ((V)(0D)))), (-10D), 10D) * 0.012));
Call(set_1003, V.Undef, GetC(E_946, "collar", ref _ic1027[1555]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "collar", ref _ic1027[1556]), FnTup((V _arrowThis3382, int _argc3374, V x_3380, V y_3381, V _a3378, V _a3379, V[] _rest3375) => {
IC[] _ic3385 = _ic;
double u_3383 = 0;
double v_3384 = 0;
u_3383 = ((ToNum(x_3380) - ToNum(GetC(T_3365, "x", ref _ic3385[1557]))) * fl_3369);
v_3384 = (ToNum(y_3381) - ToNum(GetC(T_3365, "y", ref _ic3385[1558])));
return CallT(face_991, V.Undef, ((V)((ToNum(Add(GetC(T_3365, "x", ref _ic3385[1559]), ((V)((u_3383 * ca_3367))))) - (v_3384 * sa_3368)))), Add(Add(GetC(T_3365, "y", ref _ic3385[1560]), ((V)((u_3383 * sa_3368)))), ((V)((v_3384 * ca_3367)))));
return default;
}, 2, "", true)));
Call(set_1003, V.Undef, GetC(E_946, "collar", ref _ic1027[1561]), ((V)("opacity")), ((V)(H400(ToNum(Call(zc_995, V.Undef, GetC(T_3365, "x", ref _ic1027[1562]), GetC(T_3365, "y", ref _ic1027[1563])))))));
} else {
if (Truthy(GetC(GetC(D_944, "collar", ref _ic1027[1564]), "body", ref _ic1027[1565]))) {
V T_3386 = default;
V cz_3387 = default;
double fa_3388 = 0;
double ca_3389 = 0;
double sa_3390 = 0;
double fl_3391 = 0;
T_3386 = GetC(D_944, "tag", ref _ic1027[1566]);
cz_3387 = (GetC(GetC(D_944, "collar", ref _ic1027[1567]), "z", ref _ic1027[1568]) is var _t3392 && Truthy(_t3392) ? _t3392 : ((V)(14D)));
fa_3388 = ((((FdLibm.Sin((ToNum(now_943) / 520D)) * 3D) + (ToNum(GetC(P_942, "lean", ref _ic1027[1569])) * 1.5)) - (ToNum((GetC(I_941, "ld", ref _ic1027[1570]) is var _t3393 && Truthy(_t3393) ? _t3393 : ((V)(0D)))) * 1.2)) * D2R_11);
ca_3389 = FdLibm.Cos(fa_3388);
sa_3390 = FdLibm.Sin(fa_3388);
fl_3391 = (1D + (FdLibm.Sin((ToNum(now_943) / 430D)) * 0.05));
Call(set_1003, V.Undef, GetC(E_946, "collar", ref _ic1027[1571]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "collar", ref _ic1027[1572]), FnTup((V _arrowThis3402, int _argc3394, V x_3400, V y_3401, V _a3398, V _a3399, V[] _rest3395) => {
IC[] _ic3405 = _ic;
double u_3403 = 0;
double v_3404 = 0;
u_3403 = ((ToNum(x_3400) - ToNum(GetC(T_3386, "x", ref _ic3405[1573]))) * fl_3391);
v_3404 = (ToNum(y_3401) - ToNum(GetC(T_3386, "y", ref _ic3405[1574])));
return CallT(byw_1001, V.Undef, ((V)((ToNum(Add(GetC(T_3386, "x", ref _ic3405[1575]), ((V)((u_3403 * ca_3389))))) - (v_3404 * sa_3390)))), Add(Add(GetC(T_3386, "y", ref _ic3405[1576]), ((V)((u_3403 * sa_3390)))), ((V)((v_3404 * ca_3389)))), cz_3387);
return default;
}, 2, "", true)));
Call(set_1003, V.Undef, GetC(E_946, "collar", ref _ic1027[1577]), ((V)("opacity")), ((V)(H400(H394((ToNum(Call(bywZ_1002, V.Undef, GetC(T_3386, "x", ref _ic1027[1578]), cz_3387)) / 4D))))));
} else {
Call(set_1003, V.Undef, GetC(E_946, "collar", ref _ic1027[1579]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "collar", ref _ic1027[1580]), glob_981));
}
}
}
if (Truthy((GetC(E_946, "tag", ref _ic1027[1581]) is var _t3406 && !Truthy(_t3406) ? _t3406 : GetC(GetC(D_944, "collar", ref _ic1027[1582]), "head", ref _ic1027[1583])))) {
V T_3407 = default;
T_3407 = GetC(D_944, "tag", ref _ic1027[1584]);
Call(set_1003, V.Undef, GetC(E_946, "tag", ref _ic1027[1585]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, GetC(T_3407, "x", ref _ic1027[1586]), GetC(T_3407, "y", ref _ic1027[1587]), GetC(T_3407, "r", ref _ic1027[1588]), GetC(T_3407, "r", ref _ic1027[1589]), ((V)(0D)), ((V)(8D))), face_991));
Call(set_1003, V.Undef, GetC(E_946, "tag", ref _ic1027[1590]), ((V)("opacity")), ((V)(H400(ToNum(Call(zc_995, V.Undef, GetC(T_3407, "x", ref _ic1027[1591]), GetC(T_3407, "y", ref _ic1027[1592])))))));
} else {
if (Truthy((GetC(E_946, "tag", ref _ic1027[1593]) is var _t3408 && !Truthy(_t3408) ? _t3408 : GetC(GetC(D_944, "collar", ref _ic1027[1594]), "body", ref _ic1027[1595])))) {
V T_3409 = default;
V cz_3410 = default;
T_3409 = GetC(D_944, "tag", ref _ic1027[1596]);
cz_3410 = Add((GetC(GetC(D_944, "collar", ref _ic1027[1597]), "z", ref _ic1027[1598]) is var _t3411 && Truthy(_t3411) ? _t3411 : ((V)(14D))), ((V)(0.5)));
Call(set_1003, V.Undef, GetC(E_946, "tag", ref _ic1027[1599]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, GetC(T_3409, "x", ref _ic1027[1600]), GetC(T_3409, "y", ref _ic1027[1601]), GetC(T_3409, "r", ref _ic1027[1602]), GetC(T_3409, "r", ref _ic1027[1603]), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis3420, int _argc3412, V x_3418, V y_3419, V _a3416, V _a3417, V[] _rest3413) => {
return CallT(byw_1001, V.Undef, x_3418, y_3419, cz_3410);
}, 2, "", true)));
Call(set_1003, V.Undef, GetC(E_946, "tag", ref _ic1027[1604]), ((V)("opacity")), ((V)(H400(H394((ToNum(Call(bywZ_1002, V.Undef, GetC(T_3409, "x", ref _ic1027[1605]), cz_3410)) / 4D))))));
} else {
if (Truthy(GetC(E_946, "tag", ref _ic1027[1606]))) {
V T_3421 = default;
double sw_3422 = 0;
double cz_3423 = 0;
V tx_3424 = default;
V ty_3425 = default;
double X_3426 = 0;
T_3421 = GetC(D_944, "tag", ref _ic1027[1607]);
sw_3422 = ((((((-ToNum((GetC(I_941, "ed", ref _ic1027[1608]) is var _t3427 && Truthy(_t3427) ? _t3427 : ((V)(0D))))) * 6D) + (FdLibm.Sin((ToNum(now_943) / 360D)) * 4D)) + (ToNum(GetC(P_942, "lean", ref _ic1027[1609])) * 2D)) - (ToNum((GetC(I_941, "ld", ref _ic1027[1610]) is var _t3428 && Truthy(_t3428) ? _t3428 : ((V)(0D)))) * 1.5)) * D2R_11);
cz_3423 = 13D;
tx_3424 = Add(GetC(T_3421, "x", ref _ic1027[1611]), ((V)(((FdLibm.Sin(sw_3422) * ToNum(GetC(T_3421, "r", ref _ic1027[1612]))) * 1.2))));
ty_3425 = Add(GetC(T_3421, "y", ref _ic1027[1613]), ((V)(((FdLibm.Cos(sw_3422) - 1D) * ToNum(GetC(T_3421, "r", ref _ic1027[1614]))))));
X_3426 = ((50D + ((ToNum(tx_3424) - 50D) * cyb_964)) + (cz_3423 * syb_965));
Call(set_1003, V.Undef, GetC(E_946, "tag", ref _ic1027[1615]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, ((V)(X_3426)), ty_3425, ((V)((ToNum(GetC(T_3421, "r", ref _ic1027[1616])) * (0.75 + (0.25 * System.Math.Abs(cyb_964)))))), GetC(T_3421, "r", ref _ic1027[1617]), ((V)(0D)), ((V)(8D))), glob_981));
Call(set_1003, V.Undef, GetC(E_946, "tag", ref _ic1027[1618]), ((V)("opacity")), ((V)(H400(H394(((((-(ToNum(tx_3424) - 50D)) * syb_965) + (cz_3423 * cyb_964)) / 4D))))));
}
}
}
SetC(I_941, "topW", Call(headT_987, V.Undef, ((V)(50D)), GetC(D_944, "top", ref _ic1027[1619])), ref _ic1027[1620]);
SetC(GetC(I_941, "W", ref _ic1027[1622]), "head", GetC(I_941, "topW", ref _ic1027[1621]), ref _ic1027[1623]);
gl_1024 = Max(0D, ToNum(GetC(P_942, "lift", ref _ic1027[1624])));
Call(set_1003, V.Undef, GetC(I_941, "shadow", ref _ic1027[1625]), ((V)("cx")), ((V)(H400(ToNum(Add(Add(((V)(50D)), GetC(P_942, "x", ref _ic1027[1626])), ((V)((ToNum(GetC(P_942, "lean", ref _ic1027[1627])) * 0.15)))))))));
Call(set_1003, V.Undef, GetC(I_941, "shadow", ref _ic1027[1628]), ((V)("cy")), ((V)(H400(ToNum(Add(G_947, ((V)(0.6))))))));
Call(set_1003, V.Undef, GetC(I_941, "shadow", ref _ic1027[1629]), ((V)("rx")), ((V)(H400(((25D * (1D + (sq_975 * 0.45))) * (1D - (gl_1024 / 70D)))))));
Call(set_1003, V.Undef, GetC(I_941, "shadow", ref _ic1027[1630]), ((V)("ry")), ((V)(H400((3.6 * (1D - (gl_1024 / 90D)))))));
Call(set_1003, V.Undef, GetC(I_941, "shadow", ref _ic1027[1631]), ((V)("opacity")), ((V)(H400((((0.2 * ToNum((Truthy((GetC(I_941, "lt", ref _ic1027[1635]) is var _t3430 && !Truthy(_t3430) ? _t3430 : GetC(GetC(I_941, "lt", ref _ic1027[1636]), "L", ref _ic1027[1637]))) ? (GetC(GetC(GetC(I_941, "lt", ref _ic1027[1632]), "L", ref _ic1027[1633]), "contact", ref _ic1027[1634]) is var _t3429 && Truthy(_t3429) ? _t3429 : ((V)(1D))) : ((V)(1D))))) * (1D - (gl_1024 / 50D))) * (1D - H396(ToNum((GetC(P_942, "dbb", ref _ic1027[1638]) is var _t3431 && Truthy(_t3431) ? _t3431 : ((V)(0D)))), 0D, 1D)))))));
if (Truthy(GetC(I_941, "lt", ref _ic1027[1639]))) {
Call(litTick_97, V.Undef, I_941, P_942, G_947, ((V)(sq_975)), ((V)(gl_1024)));
}
if (Truthy((GetC(I_941, "propArm", ref _ic1027[1640]) is var _t3432 && !Truthy(_t3432) ? _t3432 : (!GetK(keys_1009, GetC(I_941, "propArm", ref _ic1027[1641])).IsNullish ? V.True : V.False)))) {
SetC(keys_1009, "prop", Add(GetK(keys_1009, GetC(I_941, "propArm", ref _ic1027[1642])), (!GetC(I_941, "propK", ref _ic1027[1644]).IsNullish ? GetC(I_941, "propK", ref _ic1027[1643]) : ((V)(0.3)))), ref _ic1027[1645]);
}
order_1025 = InvokeC(Object_keys(keys_1009), "sort", ref _mc1258[247], Fn((V _arrowThis3441, int _argc3433, V a_3439, V b_3440, V _a3437, V _a3438, V[] _rest3434) => {
return ((V)((ToNum(GetK(keys_1009, a_3439)) - ToNum(GetK(keys_1009, b_3440)))));
}, 2, "", true));
os_1026 = InvokeC(order_1025, "join", ref _mc1258[248]);
if (!SEq(os_1026, GetC(I_941, "order", ref _ic1027[1646]))) {
SetC(I_941, "order", os_1026, ref _ic1027[1647]);
InvokeC(order_1025, "forEach", ref _mc1258[252], Fn((V _arrowThis3449, int _argc3442, V k_3448, V _a3445, V _a3446, V _a3447, V[] _rest3443) => {
MC[] _mc3455 = _mc;
IC[] _ic3452 = _ic;
V O_3450 = default;
V Q_3451 = default;
O_3450 = (((SEqS(k_3448, "tail") ? V.True : V.False) is var _t3453 && !Truthy(_t3453) ? _t3453 : GetC(I_941, "lt", ref _ic3452[1648])) is var _t3454 && !Truthy(_t3454) ? _t3454 : GetC(GetC(I_941, "lt", ref _ic3452[1649]), "tailOL", ref _ic3452[1650]));
if (Truthy(O_3450)) {
InvokeC(GetC(I_941, "root", ref _ic3452[1651]), "appendChild", ref _mc3455[249], O_3450);
}
InvokeC(GetC(I_941, "root", ref _ic3452[1653]), "appendChild", ref _mc3455[250], GetK(GetC(I_941, "pg", ref _ic3452[1652]), k_3448));
Q_3451 = (GetC(I_941, "lt", ref _ic3452[1654]) is var _t3456 && !Truthy(_t3456) ? _t3456 : GetK(GetC(GetC(I_941, "lt", ref _ic3452[1655]), "part", ref _ic3452[1656]), k_3448));
if (Truthy(Q_3451)) {
InvokeC(GetC(I_941, "root", ref _ic3452[1658]), "appendChild", ref _mc3455[251], GetC(Q_3451, "g", ref _ic3452[1657]));
}
return default;
}, 1, "", true));
if (Truthy(GetC(I_941, "lt", ref _ic1027[1659]))) {
InvokeC(GetC(I_941, "root", ref _ic1027[1662]), "appendChild", ref _mc1258[253], GetC(GetC(I_941, "lt", ref _ic1027[1660]), "gm", ref _ic1027[1661]));
}
}
return default;
}, 3, "render", false);
coatBuild_66 = Fn((V _self3457, int _argc3458, V D_3464, V _a3461, V _a3462, V _a3463, V[] _rest3459) => {
MC[] _mc3632 = _mc;
IC[] _ic3505 = _ic;
V H_3465 = default;
V HX_3466 = default;
V HY_3467 = default;
V HR_3468 = default;
V SR_3469 = default;
V SRY_3470 = default;
V BX_3471 = default;
V BY_3472 = default;
V BW_3473 = default;
V BH_3474 = default;
double BZ_3475 = 0;
V SH_3476 = default;
V CX_3477 = default;
V CY_3478 = default;
V RX_3479 = default;
V RY_3480 = default;
V RZ_3481 = default;
V tab_3482 = default;
V hA_3483 = default;
V bA_3484 = default;
V dir_3485 = default;
V nrm_3486 = default;
V S_3487 = default;
V NY_3488 = default;
V NS_3489 = default;
V own_3490 = default;
V ang_3491 = default;
V cov_3492 = default;
V NA_3493 = default;
V NR_3494 = default;
double PM_3495 = 0;
V edge_3496 = default;
double zig_3497 = 0;
V mesh_3498 = default;
V hs_3499 = default;
V sp_3500 = default;
V n_3501 = default;
V L0_3502 = default;
V W0_3503 = default;
V nH_3504 = default;
if (_self3457.IsNullish) _self3457 = GlobalV;
H_3465 = GetC(GetC(GetC(D_3464, "mane", ref _ic3505[1663]), "hog", ref _ic3505[1664]), "coat", ref _ic3505[1665]);
{ V _t3506 = GetC(D_3464, "head", ref _ic3505[1666]);
{ V _t3507 = ListOf(_t3506);
{ V _t3508 = GetIdx(_t3507, 0D);
HX_3466 = _t3508; }
{ V _t3509 = GetIdx(_t3507, 1D);
HY_3467 = _t3509; }
{ V _t3510 = GetIdx(_t3507, 2D);
HR_3468 = _t3510; }
} }
SR_3469 = Add(HR_3468, ((V)(0.5)));
SRY_3470 = Add((GetI(GetC(D_3464, "head", ref _ic3505[1667]), 3) is var _t3511 && Truthy(_t3511) ? _t3511 : HR_3468), ((V)(0.5)));
{ V _t3512 = GetC(D_3464, "body", ref _ic3505[1668]);
{ V _t3513 = ListOf(_t3512);
{ V _t3514 = GetIdx(_t3513, 0D);
BX_3471 = _t3514; }
{ V _t3515 = GetIdx(_t3513, 1D);
BY_3472 = _t3515; }
{ V _t3516 = GetIdx(_t3513, 2D);
BW_3473 = _t3516; }
{ V _t3517 = GetIdx(_t3513, 3D);
BH_3474 = _t3517; }
} }
BZ_3475 = (ToNum(BW_3473) * 0.75);
SH_3476 = (GetC(H_3465, "shell", ref _ic3505[1669]) is var _t3518 && Truthy(_t3518) ? _t3518 : Lit(ref _sh[24], _ln[24], Arr(((V)(50D)), ((V)(62D))), Arr(((V)(27D)), ((V)(29D)), ((V)(26D)))));
{ V _t3519 = GetC(SH_3476, "c", ref _ic3505[1670]);
{ V _t3520 = ListOf(_t3519);
{ V _t3521 = GetIdx(_t3520, 0D);
CX_3477 = _t3521; }
{ V _t3522 = GetIdx(_t3520, 1D);
CY_3478 = _t3522; }
} }
{ V _t3523 = GetC(SH_3476, "r", ref _ic3505[1671]);
{ V _t3524 = ListOf(_t3523);
{ V _t3525 = GetIdx(_t3524, 0D);
RX_3479 = _t3525; }
{ V _t3526 = GetIdx(_t3524, 1D);
RY_3480 = _t3526; }
{ V _t3527 = GetIdx(_t3524, 2D);
RZ_3481 = _t3527; }
} }
tab_3482 = Fn((V _arrowThis3536, int _argc3528, V T_3534, V a_3535, V _a3532, V _a3533, V[] _rest3529) => {
if (Le(a_3535, GetI(GetI(T_3534, 0), 0))) {
return GetI(GetI(T_3534, 0), 1);
}
{
double i_3537 = 0;
i_3537 = 1D;
while (true) {
if (!(Lt(((V)(i_3537)), GetLen(T_3534)))) break;
if (Le(a_3535, GetI(GetIdx(T_3534, i_3537), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(T_3534, (i_3537 - 1D)), 1), GetI(GetIdx(T_3534, i_3537), 1), ((V)(((ToNum(a_3535) - ToNum(GetI(GetIdx(T_3534, (i_3537 - 1D)), 0))) / (ToNum(GetI(GetIdx(T_3534, i_3537), 0)) - ToNum(GetI(GetIdx(T_3534, (i_3537 - 1D)), 0)))))));
}
i_3537++;
}
}
return GetI(GetIdx(T_3534, (ToNum(GetLen(T_3534)) - 1D)), 1);
return default;
}, 2, "", true);
hA_3483 = (GetC(H_3465, "headEdge", ref _ic3505[1672]) is var _t3539 && Truthy(_t3539) ? _t3539 : Arr(Arr(((V)(0D)), ((V)(27D))), Arr(((V)(14D)), ((V)(34D))), Arr(((V)(40D)), ((V)(52D))), Arr(((V)(90D)), ((V)(84D))), Arr(((V)(130D)), ((V)(104D))), Arr(((V)(180D)), ((V)(98D)))));
bA_3484 = (GetC(H_3465, "bodyEdge", ref _ic3505[1673]) is var _t3540 && Truthy(_t3540) ? _t3540 : Arr(Arr(((V)(0D)), ((V)(55D))), Arr(((V)(90D)), ((V)(82D))), Arr(((V)(150D)), ((V)(112D))), Arr(((V)(180D)), ((V)(135D)))));
dir_3485 = FnTup((V _arrowThis3549, int _argc3541, V pa_3547, V ph_3548, V _a3545, V _a3546, V[] _rest3542) => {
return new Tup(((V)((FdLibm.Sin(ToNum(pa_3547)) * FdLibm.Sin(ToNum(ph_3548))))), ((V)(((-FdLibm.Sin(ToNum(pa_3547))) * FdLibm.Cos(ToNum(ph_3548))))), ((V)(FdLibm.Cos(ToNum(pa_3547)))));
}, 2, "", true);
nrm_3486 = FnTup((V _arrowThis3557, int _argc3550, V v_3556, V _a3553, V _a3554, V _a3555, V[] _rest3551) => {
V l_3558 = default;
l_3558 = (((V)(Hypot(ToNum(GetI(v_3556, 0)), ToNum(GetI(v_3556, 1)), ToNum(GetI(v_3556, 2))))) is var _t3559 && Truthy(_t3559) ? _t3559 : ((V)(1D)));
return new Tup(((V)((ToNum(GetI(v_3556, 0)) / ToNum(l_3558)))), ((V)((ToNum(GetI(v_3556, 1)) / ToNum(l_3558)))), ((V)((ToNum(GetI(v_3556, 2)) / ToNum(l_3558)))));
return default;
}, 1, "", true);
S_3487 = FnTup((V _arrowThis3568, int _argc3560, V u_3566, V k_3567, V _a3564, V _a3565, V[] _rest3561) => {
return new Tup(Add(CX_3477, ((V)(((ToNum(RX_3479) * ToNum(GetI(u_3566, 0))) * ToNum(k_3567))))), Add(CY_3478, ((V)(((ToNum(RY_3480) * ToNum(GetI(u_3566, 1))) * ToNum(k_3567))))), ((V)(((ToNum(RZ_3481) * ToNum(GetI(u_3566, 2))) * ToNum(k_3567)))));
}, 2, "", true);
NY_3488 = (GetC(H_3465, "neckY", ref _ic3505[1674]) is var _t3569 && Truthy(_t3569) ? _t3569 : ((V)(66D)));
NS_3489 = (GetC(H_3465, "neckSpan", ref _ic3505[1675]) is var _t3570 && Truthy(_t3570) ? _t3570 : ((V)(12D)));
own_3490 = Fn((V _arrowThis3578, int _argc3571, V p_3577, V _a3574, V _a3575, V _a3576, V[] _rest3572) => {
return ((V)(H394(((ToNum(Add(NY_3488, NS_3489)) - ToNum(GetI(p_3577, 1))) / ToNum(NS_3489)))));
}, 1, "", true);
ang_3491 = FnTup((V _arrowThis3588, int _argc3579, V x_3585, V y_3586, V z_3587, V _a3584, V[] _rest3580) => {
V l_3589 = default;
l_3589 = (((V)(Hypot(ToNum(x_3585), ToNum(y_3586), ToNum(z_3587)))) is var _t3590 && Truthy(_t3590) ? _t3590 : ((V)(1D)));
return new Tup(((V)((FdLibm.Acos(H396((ToNum(z_3587) / ToNum(l_3589)), (-1D), 1D)) / D2R_11))), ((V)((System.Math.Abs(FdLibm.Atan2(ToNum(x_3585), (-ToNum(y_3586)))) / D2R_11))));
return default;
}, 3, "", true);
cov_3492 = Fn((V _arrowThis3598, int _argc3591, V p_3597, V _a3594, V _a3595, V _a3596, V[] _rest3592) => {
V hpa_3599 = default;
V hph_3600 = default;
V bpa_3601 = default;
V bph_3602 = default;
V w_3603 = default;
{ Tup _t3604 = CallT(ang_3491, V.Undef, ((V)(((ToNum(GetI(p_3597, 0)) - ToNum(HX_3466)) / ToNum(SR_3469)))), ((V)(((ToNum(GetI(p_3597, 1)) - ToNum(HY_3467)) / ToNum(SRY_3470)))), ((V)((ToNum(GetI(p_3597, 2)) / ToNum(SR_3469))))).Listed();
hpa_3599 = _t3604.Get(0);
hph_3600 = _t3604.Get(1);
}
{ Tup _t3605 = CallT(ang_3491, V.Undef, ((V)(((ToNum(GetI(p_3597, 0)) - ToNum(BX_3471)) / ToNum(BW_3473)))), ((V)(((ToNum(GetI(p_3597, 1)) - ToNum(BY_3472)) / ToNum(BH_3474)))), ((V)((ToNum(GetI(p_3597, 2)) / BZ_3475)))).Listed();
bpa_3601 = _t3605.Get(0);
bph_3602 = _t3605.Get(1);
}
w_3603 = Call(own_3490, V.Undef, p_3597);
return ((V)(((ToNum(w_3603) * (ToNum(hpa_3599) - ToNum(Call(tab_3482, V.Undef, hA_3483, hph_3600)))) + ((1D - ToNum(w_3603)) * (ToNum(bpa_3601) - ToNum(Call(tab_3482, V.Undef, bA_3484, bph_3602)))))));
return default;
}, 1, "", true);
NA_3493 = (GetC(H_3465, "meshA", ref _ic3505[1676]) is var _t3606 && Truthy(_t3606) ? _t3606 : ((V)(44D)));
NR_3494 = (GetC(H_3465, "meshR", ref _ic3505[1677]) is var _t3607 && Truthy(_t3607) ? _t3607 : ((V)(8D)));
PM_3495 = (System.Math.PI * 0.985);
edge_3496 = Array_from(Lit(ref _sh[25], _ln[25], NA_3493), Fn((V _arrowThis3616, int _argc3608, V __3614, V i_3615, V _a3612, V _a3613, V[] _rest3609) => {
double ph_3617 = 0;
double lo_3618 = 0;
double hi_3619 = 0;
ph_3617 = ((ToNum(i_3615) / ToNum(NA_3493)) * TAU_12);
lo_3618 = 0D;
hi_3619 = PM_3495;
if (LeN(Call(cov_3492, V.Undef, Call(S_3487, V.Undef, Call(dir_3485, V.Undef, ((V)(hi_3619)), ((V)(ph_3617))), ((V)(1D)))), 0D)) {
return ((V)(hi_3619));
}
if (GtN(Call(cov_3492, V.Undef, Call(S_3487, V.Undef, Call(dir_3485, V.Undef, ((V)(lo_3618)), ((V)(ph_3617))), ((V)(1D)))), 0D)) {
return ((V)(lo_3618));
}
{
double k_3620 = 0;
k_3620 = 0D;
while (true) {
if (!((k_3620 < 24D))) break;
double m_3622 = 0;
m_3622 = ((lo_3618 + hi_3619) / 2D);
if (GtN(Call(cov_3492, V.Undef, Call(S_3487, V.Undef, Call(dir_3485, V.Undef, ((V)(m_3622)), ((V)(ph_3617))), ((V)(1D)))), 0D)) {
hi_3619 = m_3622;
} else {
lo_3618 = m_3622;
}
k_3620++;
}
}
return ((V)(hi_3619));
return default;
}, 2, "", true));
zig_3497 = (ToNum((!GetC(H_3465, "zig", ref _ic3505[1679]).IsNullish ? GetC(H_3465, "zig", ref _ic3505[1678]) : ((V)(7D)))) * D2R_11);
mesh_3498 = Arr();
{
double r_3623 = 0;
r_3623 = 0D;
while (true) {
if (!(Le(((V)(r_3623)), NR_3494))) break;
V row_3625 = default;
row_3625 = Arr();
{
double i_3626 = 0;
i_3626 = 0D;
while (true) {
if (!(Lt(((V)(i_3626)), NA_3493))) break;
double ph_3628 = 0;
V a0_3629 = default;
V a_3630 = default;
V p_3631 = default;
ph_3628 = ((i_3626 / ToNum(NA_3493)) * TAU_12);
a0_3629 = GetIdx(edge_3496, i_3626);
a_3630 = ((r_3623 == 0D) ? ((V)(Max(0D, (ToNum(a0_3629) - (NumTruthy((i_3626 % 2D)) ? 0D : zig_3497))))) : Add(a0_3629, ((V)((((PM_3495 - ToNum(a0_3629)) * r_3623) / ToNum(NR_3494))))));
p_3631 = Call(S_3487, V.Undef, Call(dir_3485, V.Undef, a_3630, ((V)(ph_3628))), ((V)(0.985)));
PushC(row_3625, ref _mc3632[254], Lit(ref _sh[26], _ln[26], p_3631, Call(own_3490, V.Undef, p_3631)));
i_3626++;
}
}
PushC(mesh_3498, ref _mc3632[255], row_3625);
r_3623++;
}
}
hs_3499 = Fn((V _arrowThis3640, int _argc3633, V i_3639, V _a3636, V _a3637, V _a3638, V[] _rest3634) => {
return ((V)(((((FdLibm.Sin(((ToNum(i_3639) * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D)));
}, 1, "", true);
sp_3500 = Arr();
n_3501 = (GetC(H_3465, "n", ref _ic3505[1680]) is var _t3641 && Truthy(_t3641) ? _t3641 : ((V)(300D)));
L0_3502 = (GetC(H_3465, "len", ref _ic3505[1681]) is var _t3642 && Truthy(_t3642) ? _t3642 : ((V)(9D)));
W0_3503 = (GetC(H_3465, "w", ref _ic3505[1682]) is var _t3643 && Truthy(_t3643) ? _t3643 : ((V)(3.4)));
{
double i_3644 = 0;
i_3644 = 0D;
while (true) {
if (!(Lt(((V)(i_3644)), n_3501))) break;
double y_3646 = 0;
double rr_3647 = 0;
double t_3648 = 0;
V u_3649 = default;
V root_3650 = default;
double pa_3651 = 0;
double ph_3652 = 0;
V nr_3653 = default;
V e_3654 = default;
y_3646 = (1D - ((2D * (i_3644 + 0.5)) / ToNum(n_3501)));
rr_3647 = System.Math.Sqrt((1D - (y_3646 * y_3646)));
t_3648 = (i_3644 * 2.399963);
u_3649 = Arr(((V)((rr_3647 * FdLibm.Cos(t_3648)))), ((V)(y_3646)), ((V)((rr_3647 * FdLibm.Sin(t_3648)))));
root_3650 = Call(S_3487, V.Undef, u_3649, ((V)(1D)));
if (LtN(Call(cov_3492, V.Undef, root_3650), 3D)) {
goto _cont3645;
}
pa_3651 = FdLibm.Acos(H396(ToNum(GetI(u_3649, 2)), (-1D), 1D));
ph_3652 = FdLibm.Atan2(ToNum(GetI(u_3649, 0)), (-ToNum(GetI(u_3649, 1))));
nr_3653 = Call(nrm_3486, V.Undef, Arr(((V)((ToNum(GetI(u_3649, 0)) / ToNum(RX_3479)))), ((V)((ToNum(GetI(u_3649, 1)) / ToNum(RY_3480)))), ((V)((ToNum(GetI(u_3649, 2)) / ToNum(RZ_3481))))));
e_3654 = Call(nrm_3486, V.Undef, Arr(((V)(((ToNum(RX_3479) * FdLibm.Cos(pa_3651)) * FdLibm.Sin(ph_3652)))), ((V)((((-ToNum(RY_3480)) * FdLibm.Cos(pa_3651)) * FdLibm.Cos(ph_3652)))), ((V)(((-ToNum(RZ_3481)) * FdLibm.Sin(pa_3651))))));
if (Truthy(GetC(H_3465, "comb", ref _ic3505[1683]))) {
V v_3655 = default;
double vn_3656 = 0;
v_3655 = Arr(((V)(0D)), Add(GetI(GetC(H_3465, "comb", ref _ic3505[1684]), 0), ((V)((ToNum(GetI(GetC(H_3465, "comb", ref _ic3505[1685]), 1)) * Max(0D, (-ToNum(GetI(nr_3653, 2)))))))), ((V)((-1D))));
vn_3656 = ((ToNum(GetI(v_3655, 1)) * ToNum(GetI(nr_3653, 1))) + (ToNum(GetI(v_3655, 2)) * ToNum(GetI(nr_3653, 2))));
e_3654 = InvokeC(v_3655, "map", ref _mc3632[256], Fn((V _arrowThis3665, int _argc3657, V x_3663, V j_3664, V _a3661, V _a3662, V[] _rest3658) => {
return ((V)((ToNum(x_3663) - (vn_3656 * ToNum(GetK(nr_3653, j_3664))))));
}, 2, "", true));
OpSetK(e_3654, ((V)(0D)), 2, ((V)((1D - (H394((ToNum(GetI(nr_3653, 1)) / 0.5)) * H394(((-ToNum(GetI(nr_3653, 2))) / 0.4)))))));
e_3654 = Call(nrm_3486, V.Undef, e_3654);
}
PushC(sp_3500, ref _mc3632[257], Lit(ref _sh[27], _ln[27], root_3650, nr_3653, e_3654, ((V)((ToNum(L0_3502) * (0.8 + (0.4 * H3666(i_3644)))))), W0_3503, Call(own_3490, V.Undef, root_3650), ((V)((ToNum((!GetC(H_3465, "rim", ref _ic3505[1687]).IsNullish ? GetC(H_3465, "rim", ref _ic3505[1686]) : ((V)(0.45)))) * Pow((1D - System.Math.Abs(ToNum(GetI(nr_3653, 2)))), 2D)))), GetLen(sp_3500)));
_cont3645: ;
i_3644++;
}
}
nH_3504 = GetLen(InvokeC(sp_3500, "filter", ref _mc3632[258], Fn((V _arrowThis3674, int _argc3667, V q_3673, V _a3670, V _a3671, V _a3672, V[] _rest3668) => {
IC[] _ic3675 = _ic;
return (GtN(GetC(q_3673, "o", ref _ic3675[1688]), 0.5) ? V.True : V.False);
}, 1, "", true)));
return Lit(ref _sh[28], _ln[28], mesh_3498, sp_3500, nH_3504, ((V)((ToNum(GetLen(sp_3500)) - ToNum(nH_3504)))), (!GetC(H_3465, "tipF", ref _ic3505[1690]).IsNullish ? GetC(H_3465, "tipF", ref _ic3505[1689]) : ((V)(0.62))), (GetC(H_3465, "lay", ref _ic3505[1691]) is var _t3676 && Truthy(_t3676) ? _t3676 : Arr(((V)(0.28)), ((V)(1D)), ((V)(0.22)))), (GetC(H_3465, "layUp", ref _ic3505[1692]) is var _t3677 && Truthy(_t3677) ? _t3677 : Arr(((V)(1.25)), ((V)(0.45)), ((V)(0D)))));
return default;
}, 1, "coatBuild", false);
hogBuild_67 = Fn((V _self3678, int _argc3679, V D_3685, V _a3682, V _a3683, V _a3684, V[] _rest3680) => {
MC[] _mc3716 = _mc;
IC[] _ic3714 = _ic;
V M_3686 = default;
V H_3687 = default;
V C_3688 = default;
V zc_3689 = default;
V RZ_3690 = default;
V P_3691 = default;
V ring_3692 = default;
V c0_3693 = default;
V c1_3694 = default;
V ang_3695 = default;
V rad_3696 = default;
V V_3697 = default;
V T_3698 = default;
V prof_3699 = default;
V rim_3700 = default;
V rv0_3701 = default;
V rt_3702 = default;
double aE_3703 = 0;
double yc_3704 = 0;
V rv_3705 = default;
V zr_3706 = default;
V sh_3707 = default;
V nrm_3708 = default;
V A_3709 = default;
V B_3710 = default;
V G_3711 = default;
V QN_3712 = default;
V sp_3713 = default;
if (_self3678.IsNullish) _self3678 = GlobalV;
M_3686 = GetC(D_3685, "mane", ref _ic3714[1693]);
H_3687 = GetC(M_3686, "hog", ref _ic3714[1694]);
C_3688 = GetC(M_3686, "c", ref _ic3714[1695]);
zc_3689 = (!GetC(H_3687, "z", ref _ic3714[1697]).IsNullish ? GetC(H_3687, "z", ref _ic3714[1696]) : ((V)((-5D))));
RZ_3690 = (GetC(H_3687, "rz", ref _ic3714[1698]) is var _t3715 && Truthy(_t3715) ? _t3715 : ((V)(30D)));
P_3691 = Call(flat_29, V.Undef, Call(parsePath_21, V.Undef, GetC(M_3686, "d", ref _ic3714[1699])), ((V)(1D)));
ring_3692 = InvokeC(P_3691, "slice", ref _mc3716[259], ((V)(1D)), ((V)((ToNum(GetLen(P_3691)) - 2D))));
c0_3693 = GetI(P_3691, 0);
c1_3694 = GetIdx(P_3691, (ToNum(GetLen(P_3691)) - 2D));
ang_3695 = Fn((V _arrowThis3724, int _argc3717, V p_3723, V _a3720, V _a3721, V _a3722, V[] _rest3718) => {
return ((V)(FdLibm.Atan2((ToNum(GetI(p_3723, 0)) - ToNum(GetI(C_3688, 0))), (ToNum(GetI(C_3688, 1)) - ToNum(GetI(p_3723, 1))))));
}, 1, "", true);
rad_3696 = Fn((V _arrowThis3732, int _argc3725, V p_3731, V _a3728, V _a3729, V _a3730, V[] _rest3726) => {
return ((V)(Hypot((ToNum(GetI(p_3731, 0)) - ToNum(GetI(C_3688, 0))), (ToNum(GetI(p_3731, 1)) - ToNum(GetI(C_3688, 1))))));
}, 1, "", true);
V_3697 = InvokeC(ring_3692, "filter", ref _mc3716[260], Fn((V _arrowThis3741, int _argc3733, V p_3739, V i_3740, V _a3737, V _a3738, V[] _rest3734) => {
return (((ToNum(i_3740) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true));
T_3698 = InvokeC(ring_3692, "filter", ref _mc3716[261], Fn((V _arrowThis3750, int _argc3742, V p_3748, V i_3749, V _a3746, V _a3747, V[] _rest3743) => {
return (((ToNum(i_3749) % 2D) == 1D) ? V.True : V.False);
}, 2, "", true));
prof_3699 = Fn((V _arrowThis3758, int _argc3751, V L_3757, V _a3754, V _a3755, V _a3756, V[] _rest3752) => {
MC[] _mc3777 = _mc;
V A_3759 = default;
A_3759 = InvokeC(InvokeC(L_3757, "map", ref _mc3777[262], FnTup((V _arrowThis3776, int _argc3769, V p_3775, V _a3772, V _a3773, V _a3774, V[] _rest3770) => {
return new Tup(Call(ang_3695, V.Undef, p_3775), Call(rad_3696, V.Undef, p_3775));
}, 1, "", true)), "sort", ref _mc3777[263], Fn((V _arrowThis3768, int _argc3760, V a_3766, V b_3767, V _a3764, V _a3765, V[] _rest3761) => {
return ((V)((ToNum(GetI(a_3766, 0)) - ToNum(GetI(b_3767, 0)))));
}, 2, "", true));
return Fn((V _arrowThis3785, int _argc3778, V a_3784, V _a3781, V _a3782, V _a3783, V[] _rest3779) => {
if (Le(a_3784, GetI(GetI(A_3759, 0), 0))) {
return GetI(GetI(A_3759, 0), 1);
}
{
double i_3786 = 0;
i_3786 = 1D;
while (true) {
if (!(Lt(((V)(i_3786)), GetLen(A_3759)))) break;
if (Le(a_3784, GetI(GetIdx(A_3759, i_3786), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(A_3759, (i_3786 - 1D)), 1), GetI(GetIdx(A_3759, i_3786), 1), ((V)(((ToNum(a_3784) - ToNum(GetI(GetIdx(A_3759, (i_3786 - 1D)), 0))) / (ToNum(GetI(GetIdx(A_3759, i_3786), 0)) - ToNum(GetI(GetIdx(A_3759, (i_3786 - 1D)), 0)))))));
}
i_3786++;
}
}
return GetI(GetIdx(A_3759, (ToNum(GetLen(A_3759)) - 1D)), 1);
return default;
}, 1, "", true);
return default;
}, 1, "", true);
rim_3700 = new ArrBuilder().Add(c0_3693).Spread(V_3697).Add(c1_3694).V;
rv0_3701 = Call(prof_3699, V.Undef, rim_3700);
rt_3702 = Call(prof_3699, V.Undef, T_3698);
aE_3703 = System.Math.Abs(ToNum(Call(ang_3695, V.Undef, c0_3693)));
yc_3704 = (ToNum(Add(GetI(c0_3693, 1), GetI(c1_3694, 1))) / 2D);
rv_3705 = Fn((V _arrowThis3795, int _argc3788, V a_3794, V _a3791, V _a3792, V _a3793, V[] _rest3789) => {
return ((System.Math.Abs(ToNum(a_3794)) <= aE_3703) ? Call(rv0_3701, V.Undef, a_3794) : ((V)(((yc_3704 - ToNum(GetI(C_3688, 1))) / Max(0.3, (-FdLibm.Cos(ToNum(a_3794))))))));
}, 1, "", true);
zr_3706 = Fn((V _arrowThis3803, int _argc3796, V a_3802, V _a3799, V _a3800, V _a3801, V[] _rest3797) => {
IC[] _ic3804 = _ic;
return ((V)((ToNum(Add(zc_3689, ((V)((ToNum((!GetC(H_3687, "zt", ref _ic3804[1701]).IsNullish ? GetC(H_3687, "zt", ref _ic3804[1700]) : ((V)(9D)))) * Max(0D, FdLibm.Cos(ToNum(a_3802)))))))) - (ToNum((!GetC(H_3687, "zb", ref _ic3804[1703]).IsNullish ? GetC(H_3687, "zb", ref _ic3804[1702]) : ((V)(6D)))) * Max(0D, (-FdLibm.Cos(ToNum(a_3802))))))));
}, 1, "", true);
sh_3707 = FnTup((V _arrowThis3815, int _argc3805, V a_3811, V b_3812, V r_3813, V rz_3814, V[] _rest3806) => {
return new Tup(Add(GetI(C_3688, 0), ((V)(((ToNum(r_3813) * FdLibm.Cos(ToNum(b_3812))) * FdLibm.Sin(ToNum(a_3811)))))), ((V)((ToNum(GetI(C_3688, 1)) - ((ToNum(r_3813) * FdLibm.Cos(ToNum(b_3812))) * FdLibm.Cos(ToNum(a_3811)))))), ((V)(((ToNum(zc_3689) - (ToNum(rz_3814) * FdLibm.Sin(ToNum(b_3812)))) + ((ToNum(Call(zr_3706, V.Undef, a_3811)) - ToNum(zc_3689)) * FdLibm.Cos(ToNum(b_3812)))))));
}, 4, "", true);
nrm_3708 = FnTup((V _arrowThis3824, int _argc3816, V a_3822, V b_3823, V _a3820, V _a3821, V[] _rest3817) => {
return new Tup(((V)((FdLibm.Cos(ToNum(b_3823)) * FdLibm.Sin(ToNum(a_3822))))), ((V)(((-FdLibm.Cos(ToNum(b_3823))) * FdLibm.Cos(ToNum(a_3822))))), ((V)((-FdLibm.Sin(ToNum(b_3823))))));
}, 2, "", true);
A_3709 = InvokeC(InvokeC(rim_3700, "map", ref _mc3716[265], ang_3695), "concat", ref _mc3716[266], InvokeC(Arr(((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _mc3716[264], Fn((V _arrowThis3832, int _argc3825, V k_3831, V _a3828, V _a3829, V _a3830, V[] _rest3826) => {
return ((V)((aE_3703 + ((ToNum(k_3831) * (TAU_12 - (2D * aE_3703))) / 4D))));
}, 1, "", true)));
B_3710 = InvokeC(Arr(((V)(0D)), ((V)(18D)), ((V)(36D)), ((V)(54D)), ((V)(72D)), ((V)(90D))), "map", ref _mc3716[267], Fn((V _arrowThis3840, int _argc3833, V d_3839, V _a3836, V _a3837, V _a3838, V[] _rest3834) => {
return ((V)((ToNum(d_3839) * D2R_11)));
}, 1, "", true));
G_3711 = InvokeC(B_3710, "map", ref _mc3716[269], Fn((V _arrowThis3848, int _argc3841, V b_3847, V _a3844, V _a3845, V _a3846, V[] _rest3842) => {
MC[] _mc3857 = _mc;
return InvokeC(A_3709, "map", ref _mc3857[268], FnTup((V _arrowThis3856, int _argc3849, V a_3855, V _a3852, V _a3853, V _a3854, V[] _rest3850) => {
return CallT(sh_3707, V.Undef, a_3855, b_3847, Call(rv_3705, V.Undef, a_3855), RZ_3690);
}, 1, "", true));
}, 1, "", true));
QN_3712 = InvokeC(InvokeC(B_3710, "slice", ref _mc3716[271], ((V)(0D)), ((V)((-1D)))), "map", ref _mc3716[272], Fn((V _arrowThis3866, int _argc3858, V b_3864, V j_3865, V _a3862, V _a3863, V[] _rest3859) => {
MC[] _mc3877 = _mc;
return InvokeC(A_3709, "map", ref _mc3877[270], FnTup((V _arrowThis3875, int _argc3867, V a_3873, V i_3874, V _a3871, V _a3872, V[] _rest3868) => {
V a2_3876 = default;
a2_3876 = GetIdx(A_3709, (ToNum(Add(i_3874, ((V)(1D)))) % ToNum(GetLen(A_3709))));
if (Lt(a2_3876, a_3873)) {
a2_3876 = Add(a2_3876, ((V)(TAU_12)));
}
return CallT(nrm_3708, V.Undef, ((V)((ToNum(Add(a_3873, a2_3876)) / 2D))), ((V)((ToNum(Add(b_3864, GetK(B_3710, Add(j_3865, ((V)(1D)))))) / 2D))));
return default;
}, 2, "", true));
}, 2, "", true));
sp_3713 = Arr();
{
double k_3878 = 0;
k_3878 = 0D;
while (true) {
if (!(Lt(((V)(k_3878)), GetLen(T_3698)))) break;
V b1_3880 = default;
V b2_3881 = default;
V t_3882 = default;
double len_3883 = 0;
b1_3880 = GetIdx(V_3697, k_3878);
b2_3881 = GetIdx(V_3697, (k_3878 + 1D));
t_3882 = GetIdx(T_3698, k_3878);
len_3883 = (ToNum(Call(rad_3696, V.Undef, t_3882)) - (ToNum(Add(Call(rad_3696, V.Undef, b1_3880), Call(rad_3696, V.Undef, b2_3881))) / 2D));
PushC(sp_3713, ref _mc3716[273], Lit(ref _sh[29], _ln[29], Arr(GetI(b1_3880, 0), GetI(b1_3880, 1), Call(zr_3706, V.Undef, Call(ang_3695, V.Undef, b1_3880))), Arr(GetI(b2_3881, 0), GetI(b2_3881, 1), Call(zr_3706, V.Undef, Call(ang_3695, V.Undef, b2_3881))), Arr(GetI(t_3882, 0), GetI(t_3882, 1), ((V)((ToNum(Call(zr_3706, V.Undef, Call(ang_3695, V.Undef, t_3882))) - (len_3883 * ToNum(Add((!GetC(H_3687, "tilt", ref _ic3714[1705]).IsNullish ? GetC(H_3687, "tilt", ref _ic3714[1704]) : ((V)(1D))), ((V)((0.8 * Max(0D, FdLibm.Cos(ToNum(Call(ang_3695, V.Undef, t_3882)))))))))))))), Call(nrm_3708, V.Undef, Call(ang_3695, V.Undef, t_3882), ((V)(0D))), ((V)(len_3883)), GetLen(sp_3713)));
k_3878++;
}
}
InvokeC((GetC(H_3687, "rows", ref _ic3714[1707]) is var _t3910 && Truthy(_t3910) ? _t3910 : Arr()), "forEach", ref _mc3716[275], Fn((V _arrowThis3897, int _argc3884, V _a3886, V _a3887, V _a3888, V _a3889, V[] _rest3885) => {
MC[] _mc3909 = _mc;
IC[] _ic3907 = _ic;
double b_3898 = 0;
V full_3899 = default;
double stp_3900 = 0;
double a0_3901 = 0;
V bd_3892 = default;
V m_3894 = default;
V am_3896 = default;
{ V _t3890 = ListOf(_a3886);
{ V _t3891 = GetIdx(_t3890, 0D);
bd_3892 = _t3891; }
{ V _t3893 = GetIdx(_t3890, 1D);
m_3894 = _t3893; }
{ V _t3895 = GetIdx(_t3890, 2D);
am_3896 = _t3895; }
}
b_3898 = (ToNum(bd_3892) * D2R_11);
full_3899 = (GeN(am_3896, 180D) ? V.True : V.False);
stp_3900 = (((Truthy(full_3899) ? 360D : (2D * ToNum(am_3896))) / ToNum(m_3894)) * D2R_11);
a0_3901 = (Truthy(full_3899) ? (-System.Math.PI) : ((-ToNum(am_3896)) * D2R_11));
{
double j_3902 = 0;
j_3902 = 0D;
while (true) {
if (!(Lt(((V)(j_3902)), m_3894))) break;
double a_3904 = 0;
double da_3905 = 0;
double len_3906 = 0;
a_3904 = (a0_3901 + ((j_3902 + 0.5) * stp_3900));
da_3905 = (stp_3900 / 2D);
len_3906 = Max(2D, ((ToNum(Call(rt_3702, V.Undef, ((V)(a_3904)))) - ToNum(Call(rv_3705, V.Undef, ((V)(a_3904))))) * ToNum((GetC(H_3687, "lk", ref _ic3907[1706]) is var _t3908 && Truthy(_t3908) ? _t3908 : ((V)(0.9))))));
PushC(sp_3713, ref _mc3909[274], Lit(ref _sh[30], _ln[30], Call(sh_3707, V.Undef, ((V)((a_3904 - da_3905))), ((V)(b_3898)), Call(rv_3705, V.Undef, ((V)((a_3904 - da_3905)))), RZ_3690), Call(sh_3707, V.Undef, ((V)((a_3904 + da_3905))), ((V)(b_3898)), Call(rv_3705, V.Undef, ((V)((a_3904 + da_3905)))), RZ_3690), Call(sh_3707, V.Undef, ((V)(a_3904)), ((V)(b_3898)), Add(Call(rv_3705, V.Undef, ((V)(a_3904))), ((V)(len_3906))), Add(RZ_3690, ((V)(len_3906)))), Call(nrm_3708, V.Undef, ((V)(a_3904)), ((V)(b_3898))), ((V)(len_3906)), GetLen(sp_3713)));
j_3902++;
}
}
return default;
}, 1, "", true));
return Lit(ref _sh[32], _ln[32], A_3709, B_3710, G_3711, QN_3712, InvokeC(sp_3713, "map", ref _mc3716[276], Fn((V _arrowThis3918, int _argc3911, V s_3917, V _a3914, V _a3915, V _a3916, V[] _rest3912) => {
IC[] _ic3919 = _ic;
return Object_assign(s_3917, Lit(ref _sh[31], _ln[31], ((V)((Hypot((ToNum(GetI(GetC(s_3917, "b2", ref _ic3919[1708]), 0)) - ToNum(GetI(GetC(s_3917, "b1", ref _ic3919[1709]), 0))), (ToNum(GetI(GetC(s_3917, "b2", ref _ic3919[1710]), 1)) - ToNum(GetI(GetC(s_3917, "b1", ref _ic3919[1711]), 1))), (ToNum(GetI(GetC(s_3917, "b2", ref _ic3919[1712]), 2)) - ToNum(GetI(GetC(s_3917, "b1", ref _ic3919[1713]), 2)))) / 2D)))));
}, 1, "", true)));
return default;
}, 1, "hogBuild", false);
loop_72 = Fn((V _self3920, int _argc3921, V now_3927, V _a3924, V _a3925, V _a3926, V[] _rest3922) => {
MC[] _mc3945 = _mc;
IC[] _ic3933 = _ic;
V SP_3928 = default;
V N_3929 = default;
double F_3930 = 0;
double j_3931 = 0;
V c0_3932 = default;
if (_self3920.IsNullish) _self3920 = GlobalV;
SP_3928 = GetC(GV("window", ref _ic3933[1714]), "SquishPerf", ref _ic3933[1715]);
if (Truthy((SP_3928 is var _t3934 && !Truthy(_t3934) ? _t3934 : GetC(SP_3928, "freeze", ref _ic3933[1716])))) {
V back_3935 = default;
if (Truthy(raf_69)) {
Call(GV("cancelAnimationFrame", ref _ic3933[1717]), V.Undef, raf_69);
}
raf_69 = ((V)(0D));
last_70 = now_3927;
Call(GV("clearTimeout", ref _ic3933[1720]), V.Undef, GetC(loop_72, "fz", ref _ic3933[1719]));
back_3935 = Fn((V _arrowThis3942, int _argc3936, V _a3938, V _a3939, V _a3940, V _a3941, V[] _rest3937) => {
IC[] _ic3943 = _ic;
if (Truthy(GetC(SP_3928, "freeze", ref _ic3943[1721]))) {
SetC(loop_72, "fz", Call(GV("setTimeout", ref _ic3943[1722]), V.Undef, back_3935, ((V)(120D))), ref _ic3943[1723]);
return default;
}
if (Truthy(((!(Truthy(raf_69)) ? V.True : V.False) is var _t3944 && !Truthy(_t3944) ? _t3944 : GetC(ALL_68, "size", ref _ic3943[1724])))) {
raf_69 = Call(GV("requestAnimationFrame", ref _ic3943[1725]), V.Undef, loop_72);
}
return default;
}, 0, "", true);
SetC(loop_72, "fz", Call(GV("setTimeout", ref _ic3933[1726]), V.Undef, back_3935, ((V)(120D))), ref _ic3933[1727]);
return default;
}
raf_69 = (Truthy(GetC(ALL_68, "size", ref _ic3933[1729])) ? Call(GV("requestAnimationFrame", ref _ic3933[1728]), V.Undef, loop_72) : ((V)(0D)));
N_3929 = (Truthy((SP_3928 is var _t3946 && !Truthy(_t3946) ? _t3946 : GetC(SP_3928, "rigStride", ref _ic3933[1730]))) ? InvokeC(SP_3928, "rigStride", ref _mc3945[277]) : ((V)(1D)));
F_3930 = ToNum(SetC(loop_72, "f", ((V)((ToNum(Add((GetC(loop_72, "f", ref _ic3933[1731]) is var _t3947 && Truthy(_t3947) ? _t3947 : ((V)(0D))), ((V)(1D)))) % 997920D))), ref _ic3933[1732]));
j_3931 = 0D;
last_70 = now_3927;
c0_3932 = InvokeC(GV("performance", ref _ic3933[1733]), "now", ref _mc3945[278]);
InvokeC(ALL_68, "forEach", ref _mc3945[281], Fn((V _arrowThis3955, int _argc3948, V I_3954, V _a3951, V _a3952, V _a3953, V[] _rest3949) => {
MC[] _mc3959 = _mc;
IC[] _ic3957 = _ic;
double dt_3956 = 0;
if (Truthy(GetC(I_3954, "sqHold", ref _ic3957[1734]))) {
return default;
}
if (NumTruthy(((j_3931++ + F_3930) % ToNum(N_3929)))) {
return default;
}
if (Truthy((GetC(I_3954, "key", ref _ic3957[1735]) is var _t3958 && !Truthy(_t3958) ? _t3958 : GetC(GV("window", ref _ic3957[1736]), "SquishLazy", ref _ic3957[1737])))) {
InvokeC(GetC(GV("window", ref _ic3957[1739]), "SquishLazy", ref _ic3957[1740]), "need", ref _mc3959[279], GetC(I_3954, "key", ref _ic3957[1738]));
}
dt_3956 = H396(((ToNum(now_3927) - ToNum((GetC(I_3954, "sqT", ref _ic3957[1741]) is var _t3960 && Truthy(_t3960) ? _t3960 : ((V)((ToNum(now_3927) - (16D * ToNum(N_3929)))))))) / 1000D), 0.001, (1D / 20D));
SetC(I_3954, "sqT", now_3927, ref _ic3957[1742]);
try {
Call(tick_62, V.Undef, I_3954, now_3927, ((V)(dt_3956)));
} catch (System.Exception _ex3961) {
V e_3962 = default;
e_3962 = Caught(_ex3961);
if (!(Truthy(GetC(I_3954, "err", ref _ic3957[1743])))) {
SetC(I_3954, "err", ((V)(1D)), ref _ic3957[1744]);
InvokeC(GV("console", ref _ic3957[1745]), "error", ref _mc3959[280], ((V)("RiveRig")), e_3962);
}
}
return default;
}, 1, "", true));
if (Truthy(((SP_3928 is var _t3963 && !Truthy(_t3963) ? _t3963 : GetC(SP_3928, "rigCost", ref _ic3933[1746])) is var _t3964 && !Truthy(_t3964) ? _t3964 : ((V)(j_3931))))) {
InvokeC(SP_3928, "rigCost", ref _mc3945[283], ((V)((ToNum(InvokeC(GV("performance", ref _ic3933[1747]), "now", ref _mc3945[282])) - ToNum(c0_3932)))), N_3929);
}
return default;
}, 1, "loop", false);
rgbOf_81 = FnTup((V _self3965, int _argc3966, V e_3972, V _a3969, V _a3970, V _a3971, V[] _rest3967) => {
MC[] _mc3977 = _mc;
IC[] _ic3975 = _ic;
if (_self3965.IsNullish) _self3965 = GlobalV;
try {
V f_3973 = default;
V m_3974 = default;
f_3973 = (GetC(Call(GV("getComputedStyle", ref _ic3975[1748]), V.Undef, e_3972), "fill", ref _ic3975[1749]) is var _t3976 && Truthy(_t3976) ? _t3976 : ((V)("")));
m_3974 = InvokeC(f_3973, "match", ref _mc3977[284], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_3974)) {
V svg_3978 = default;
V g_3979 = default;
V cs_3980 = default;
svg_3978 = GetC(e_3972, "ownerSVGElement", ref _ic3975[1750]);
g_3979 = (svg_3978 is var _t3981 && !Truthy(_t3981) ? _t3981 : InvokeC(svg_3978, "querySelector", ref _mc3977[285], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_3974, 1)).S("\"]").End()))));
{
double i_3982 = 0;
i_3982 = 0D;
while (true) {
if (!(Truthy(((((i_3982 < 3D) ? V.True : V.False) is var _t3984 && !Truthy(_t3984) ? _t3984 : g_3979) is var _t3985 && !Truthy(_t3985) ? _t3985 : (!(Truthy(InvokeC(g_3979, "querySelector", ref _mc3977[286], ((V)("stop"))))) ? V.True : V.False))))) break;
V hr_3986 = default;
hr_3986 = InvokeC(((InvokeC(g_3979, "getAttribute", ref _mc3977[287], ((V)("href"))) is var _t3987 && Truthy(_t3987) ? _t3987 : InvokeC(g_3979, "getAttribute", ref _mc3977[288], ((V)("xlink:href")))) is var _t3988 && Truthy(_t3988) ? _t3988 : ((V)(""))), "slice", ref _mc3977[289], ((V)(1D)));
g_3979 = (Truthy(hr_3986) ? InvokeC(svg_3978, "querySelector", ref _mc3977[290], ((V)(JsStrBuf.Begin().S("[id=\"").V(hr_3986).S("\"]").End()))) : V.Null);
i_3982++;
}
}
cs_3980 = (Truthy(g_3979) ? InvokeC(InvokeC(new ArrBuilder().Spread(InvokeC(g_3979, "querySelectorAll", ref _mc3977[291], ((V)("stop")))).V, "map", ref _mc3977[292], FnTup((V _arrowThis3996, int _argc3989, V s_3995, V _a3992, V _a3993, V _a3994, V[] _rest3990) => {
IC[] _ic3997 = _ic;
return CallT(rgbP_80, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic3997[1752]), V.Undef, s_3995), "stopColor", ref _ic3997[1753]));
}, 1, "", true)), "filter", ref _mc3977[293], GV("Boolean", ref _ic3975[1751])) : Arr());
if (!(Truthy(GetLen(cs_3980)))) {
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc3977[295], Fn((V _arrowThis4005, int _argc3998, V i_4004, V _a4001, V _a4002, V _a4003, V[] _rest3999) => {
MC[] _mc4015 = _mc;
return ((V)((ToNum(InvokeC(cs_3980, "reduce", ref _mc4015[294], Fn((V _arrowThis4014, int _argc4006, V a_4012, V c_4013, V _a4010, V _a4011, V[] _rest4007) => {
return Add(a_4012, GetK(c_4013, i_4004));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(cs_3980)))));
}, 1, "", true)));
}
return Tup.Of((Call(rgbP_80, V.Undef, f_3973) is var _t4016 && Truthy(_t4016) ? _t4016 : Arr(((V)(200D)), ((V)(140D)), ((V)(100D)))));
} catch (System.Exception _ex4017) {
V x_4018 = default;
x_4018 = Caught(_ex4017);
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return default;
}, 1, "rgbOf", false);
hsl_82 = FnTup((V _self4019, int _argc4020, V _a4022, V _a4023, V _a4024, V _a4025, V[] _rest4021) => {
double mx_4033 = 0;
double mn_4034 = 0;
double l_4035 = 0;
double h_4036 = 0;
double s_4037 = 0;
V r_4028 = default;
V g_4030 = default;
V b_4032 = default;
if (_self4019.IsNullish) _self4019 = GlobalV;
{ V _t4026 = ListOf(_a4022);
{ V _t4027 = GetIdx(_t4026, 0D);
r_4028 = _t4027; }
{ V _t4029 = GetIdx(_t4026, 1D);
g_4030 = _t4029; }
{ V _t4031 = GetIdx(_t4026, 2D);
b_4032 = _t4031; }
}
r_4028 = ((V)((ToNum(r_4028) / 255D)));
g_4030 = ((V)((ToNum(g_4030) / 255D)));
b_4032 = ((V)((ToNum(b_4032) / 255D)));
mx_4033 = Max(ToNum(r_4028), ToNum(g_4030), ToNum(b_4032));
mn_4034 = Min(ToNum(r_4028), ToNum(g_4030), ToNum(b_4032));
l_4035 = ((mx_4033 + mn_4034) / 2D);
h_4036 = 0D;
s_4037 = 0D;
if ((mx_4033 != mn_4034)) {
double d_4038 = 0;
d_4038 = (mx_4033 - mn_4034);
s_4037 = ((l_4035 > 0.5) ? (d_4038 / ((2D - mx_4033) - mn_4034)) : (d_4038 / (mx_4033 + mn_4034)));
h_4036 = (SEqN(r_4028, mx_4033) ? (((ToNum(g_4030) - ToNum(b_4032)) / d_4038) + (Lt(g_4030, b_4032) ? 6D : 0D)) : (SEqN(g_4030, mx_4033) ? (((ToNum(b_4032) - ToNum(r_4028)) / d_4038) + 2D) : (((ToNum(r_4028) - ToNum(g_4030)) / d_4038) + 4D)));
h_4036 = (h_4036 / 6D);
}
return new Tup(((V)(h_4036)), ((V)(s_4037)), ((V)(l_4035)));
return default;
}, 1, "hsl", false);
hex_83 = Fn((V _self4039, int _argc4040, V _a4042, V _a4043, V _a4044, V _a4045, V[] _rest4041) => {
MC[] _mc4073 = _mc;
V f_4053 = default;
V h_4048 = default;
V s_4050 = default;
V l_4052 = default;
if (_self4039.IsNullish) _self4039 = GlobalV;
{ V _t4046 = ListOf(_a4042);
{ V _t4047 = GetIdx(_t4046, 0D);
h_4048 = _t4047; }
{ V _t4049 = GetIdx(_t4046, 1D);
s_4050 = _t4049; }
{ V _t4051 = GetIdx(_t4046, 2D);
l_4052 = _t4051; }
}
f_4053 = Fn((V _arrowThis4061, int _argc4054, V n_4060, V _a4057, V _a4058, V _a4059, V[] _rest4055) => {
double k_4062 = 0;
double a_4063 = 0;
k_4062 = (ToNum(Add(n_4060, ((V)((ToNum(h_4048) * 12D))))) % 12D);
a_4063 = (ToNum(s_4050) * Min(ToNum(l_4052), (1D - ToNum(l_4052))));
return ((V)(Round((255D * (ToNum(l_4052) - (a_4063 * Max((-1D), Min((k_4062 - 3D), (9D - k_4062), 1D))))))));
return default;
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(Arr(Call(f_4053, V.Undef, ((V)(0D))), Call(f_4053, V.Undef, ((V)(8D))), Call(f_4053, V.Undef, ((V)(4D)))), "map", ref _mc4073[298], Fn((V _arrowThis4071, int _argc4064, V v_4070, V _a4067, V _a4068, V _a4069, V[] _rest4065) => {
MC[] _mc4072 = _mc;
return InvokeC(InvokeC(v_4070, "toString", ref _mc4072[296], ((V)(16D))), "padStart", ref _mc4072[297], ((V)(2D)), ((V)("0")));
}, 1, "", true)), "join", ref _mc4073[299], ((V)("")))).End()));
return default;
}, 1, "hex", false);
lightSrc_87 = Fn((V _self4074, int _argc4075, V I_4081, V k_4082, V _a4079, V _a4080, V[] _rest4076) => {
MC[] _mc4101 = _mc;
IC[] _ic4084 = _ic;
V E_4083 = default;
if (_self4074.IsNullish) _self4074 = GlobalV;
E_4083 = (GetC(I_4081, "E", ref _ic4084[1754]) is var _t4085 && Truthy(_t4085) ? _t4085 : NewObj(0).V);
if (SEqS(k_4082, "head")) {
return GetC(E_4083, "skull", ref _ic4084[1755]);
}
if (SEqS(k_4082, "body")) {
return GetC(E_4083, "body", ref _ic4084[1756]);
}
if (SEqS(k_4082, "mane")) {
return GetC(E_4083, "mane", ref _ic4084[1757]);
}
if (SEqS(k_4082, "tail")) {
return GetC(E_4083, "tailF", ref _ic4084[1758]);
}
if ((SEqS(k_4082, "armL") || SEqS(k_4082, "armR"))) {
return (GetC(E_4083, "arms", ref _ic4084[1759]) is var _t4086 && !Truthy(_t4086) ? _t4086 : GetIdx(GetC(E_4083, "arms", ref _ic4084[1760]), (SEqS(k_4082, "armL") ? 0D : 1D)));
}
if ((SEqS(k_4082, "footL") || SEqS(k_4082, "footR"))) {
return ((GetC(E_4083, "feet", ref _ic4084[1761]) is var _t4087 && !Truthy(_t4087) ? _t4087 : GetIdx(GetC(E_4083, "feet", ref _ic4084[1762]), (SEqS(k_4082, "footL") ? 0D : 1D))) is var _t4088 && !Truthy(_t4088) ? _t4088 : GetC(GetIdx(GetC(E_4083, "feet", ref _ic4084[1763]), (SEqS(k_4082, "footL") ? 0D : 1D)), "f", ref _ic4084[1764]));
}
if ((SEqS(k_4082, "earL") || SEqS(k_4082, "earR"))) {
V e_4089 = default;
e_4089 = InvokeC((GetC(E_4083, "ears", ref _ic4084[1769]) is var _t4100 && Truthy(_t4100) ? _t4100 : Arr()), "find", ref _mc4101[300], Fn((V _arrowThis4097, int _argc4090, V x_4096, V _a4093, V _a4094, V _a4095, V[] _rest4091) => {
IC[] _ic4098 = _ic;
return (GetC(x_4096, "o", ref _ic4098[1765]) is var _t4099 && !Truthy(_t4099) ? _t4099 : (SEq(GetC(GetC(x_4096, "o", ref _ic4098[1766]), "parentNode", ref _ic4098[1767]), GetK(GetC(I_4081, "pg", ref _ic4098[1768]), k_4082)) ? V.True : V.False));
}, 1, "", true));
return (e_4089 is var _t4102 && !Truthy(_t4102) ? _t4102 : GetC(e_4089, "o", ref _ic4084[1770]));
}
return V.Null;
return default;
}, 2, "lightSrc", false);
applyLook_89 = Fn((V _self4103, int _argc4104, V I_4110, V _a4107, V _a4108, V _a4109, V[] _rest4105) => {
MC[] _mc4118 = _mc;
IC[] _ic4113 = _ic;
V LK_4111 = default;
V L_4112 = default;
if (_self4103.IsNullish) _self4103 = GlobalV;
LK_4111 = (!GetC(I_4110, "lookM", ref _ic4113[1772]).IsNullish ? GetC(I_4110, "lookM", ref _ic4113[1771]) : ((V)(LOOK_79)));
L_4112 = (Truthy(LK_4111) ? Object_assign(NewObj(0).V, (GetC(I_4110, "sceneL", ref _ic4113[1773]) is var _t4114 && Truthy(_t4114) ? _t4114 : LOOK0_77), (GetK(MODES_78, LK_4111) is var _t4115 && Truthy(_t4115) ? _t4115 : NewObj(0).V)) : V.Null);
if (Truthy((L_4112 is var _t4116 && !Truthy(_t4116) ? _t4116 : (SEq(GetC(L_4112, "lineC", ref _ic4113[1774]), V.Null) ? V.True : V.False)))) {
Delete(L_4112, "lineC");
}
if (Truthy(((L_4112 is var _t4117 && !Truthy(_t4117) ? _t4117 : (GetC(L_4112, "face", ref _ic4113[1775]).IsNullish ? V.True : V.False)) is var _t4119 && !Truthy(_t4119) ? _t4119 : InvokeC(FACE_88, "has", ref _mc4118[301], GetC(I_4110, "key", ref _ic4113[1776]))))) {
SetC(L_4112, "face", InvokeC(FACE_88, "get", ref _mc4118[302], GetC(I_4110, "key", ref _ic4113[1777])), ref _ic4113[1778]);
}
SetC(I_4110, "curL", L_4112, ref _ic4113[1779]);
if (Truthy(GetC(I_4110, "root", ref _ic4113[1780]))) {
Call(setLight_96, V.Undef, I_4110, L_4112);
}
SetC(I_4110, "olDirty", ((V)(1D)), ref _ic4113[1781]);
return default;
}, 1, "applyLook", false);
faceLines_90 = Fn((V _self4120, int _argc4121, V I_4127, V L_4128, V _a4125, V _a4126, V[] _rest4122) => {
MC[] _mc4157 = _mc;
IC[] _ic4133 = _ic;
V E_4129 = default;
V fw_4130 = default;
V NS_4131 = default;
V one_4132 = default;
if (_self4120.IsNullish) _self4120 = GlobalV;
E_4129 = (GetC(I_4127, "E", ref _ic4133[1782]) is var _t4134 && Truthy(_t4134) ? _t4134 : NewObj(0).V);
fw_4130 = ((L_4128 is var _t4135 && !Truthy(_t4135) ? _t4135 : GetC(L_4128, "face", ref _ic4133[1783])) is var _t4136 && Truthy(_t4136) ? _t4136 : ((V)(0D)));
NS_4131 = ((V)("http://www.w3.org/2000/svg"));
SetC(I_4127, "faceW", fw_4130, ref _ic4133[1784]);
one_4132 = Fn((V _arrowThis4145, int _argc4137, V e_4143, V w_4144, V _a4141, V _a4142, V[] _rest4138) => {
MC[] _mc4146 = _mc;
if (!(Truthy(e_4143))) {
return default;
}
if (Truthy(fw_4130)) {
InvokeC(e_4143, "setAttribute", ref _mc4146[303], ((V)("stroke")), Call(lineOf_84, V.Undef, Call(rgbOf_81, V.Undef, e_4143)));
InvokeC(e_4143, "setAttribute", ref _mc4146[304], ((V)("stroke-width")), ((V)(H400(ToNum(w_4144)))));
InvokeC(e_4143, "setAttribute", ref _mc4146[305], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4143, "setAttribute", ref _mc4146[306], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4146[308], Fn((V _arrowThis4154, int _argc4147, V a_4153, V _a4150, V _a4151, V _a4152, V[] _rest4148) => {
MC[] _mc4155 = _mc;
return InvokeC(e_4143, "removeAttribute", ref _mc4155[307], a_4153);
}, 1, "", true));
}
return default;
}, 2, "", true);
Call(one_4132, V.Undef, GetC(E_4129, "nose", ref _ic4133[1785]), ((V)((ToNum(fw_4130) * 1.7))));
Call(one_4132, V.Undef, GetC(E_4129, "mopen", ref _ic4133[1786]), ((V)((ToNum(fw_4130) * 1.7))));
if (Truthy(GetC(E_4129, "muzzle", ref _ic4133[1787]))) {
Call(one_4132, V.Undef, GetC(E_4129, "muzzle", ref _ic4133[1788]), ((V)((ToNum(fw_4130) * 1.6))));
if (Truthy(fw_4130)) {
InvokeC(GetC(E_4129, "muzzle", ref _ic4133[1791]), "setAttribute", ref _mc4157[309], ((V)("stroke")), Call(lineOf_84, V.Undef, Call(rgbOf_81, V.Undef, (GetC(E_4129, "skull", ref _ic4133[1789]) is var _t4156 && Truthy(_t4156) ? _t4156 : GetC(E_4129, "muzzle", ref _ic4133[1790])))));
InvokeC(GetC(E_4129, "muzzle", ref _ic4133[1792]), "setAttribute", ref _mc4157[310], ((V)("stroke-opacity")), ((V)("0.5")));
} else {
InvokeC(GetC(E_4129, "muzzle", ref _ic4133[1793]), "removeAttribute", ref _mc4157[311], ((V)("stroke-opacity")));
}
}
if (Truthy(GetC(E_4129, "mouth", ref _ic4133[1794]))) {
if (GetC(I_4127, "mouthW0", ref _ic4133[1795]).IsNullish) {
SetC(I_4127, "mouthW0", (InvokeC(GetC(E_4129, "mouth", ref _ic4133[1796]), "getAttribute", ref _mc4157[312], ((V)("stroke-width"))) is var _t4158 && Truthy(_t4158) ? _t4158 : ((V)("1.2"))), ref _ic4133[1797]);
}
InvokeC(GetC(E_4129, "mouth", ref _ic4133[1801]), "setAttribute", ref _mc4157[313], ((V)("stroke-width")), (Truthy(fw_4130) ? ((V)(H400(Max(ToNum(GetC(I_4127, "mouthW0", ref _ic4133[1798])), (ToNum(GetC(I_4127, "mouthW0", ref _ic4133[1799])) + (ToNum(fw_4130) * 0.55)))))) : GetC(I_4127, "mouthW0", ref _ic4133[1800])));
}
InvokeC((GetC(E_4129, "eyes", ref _ic4133[1815]) is var _t4183 && Truthy(_t4183) ? _t4183 : Arr()), "forEach", ref _mc4157[319], Fn((V _arrowThis4166, int _argc4159, V o_4165, V _a4162, V _a4163, V _a4164, V[] _rest4160) => {
MC[] _mc4169 = _mc;
IC[] _ic4167 = _ic;
if (!(Truthy(GetC(o_4165, "e", ref _ic4167[1802])))) {
return default;
}
if (Truthy(((!(Truthy(GetC(o_4165, "ring", ref _ic4167[1803]))) ? V.True : V.False) is var _t4168 && !Truthy(_t4168) ? _t4168 : fw_4130))) {
SetC(o_4165, "ring", InvokeC(GV("document", ref _ic4167[1804]), "createElementNS", ref _mc4169[314], NS_4131, ((V)("path"))), ref _ic4167[1805]);
InvokeC(Arr(((V)("fill")), ((V)("none")), ((V)("stroke-linecap")), ((V)("round")), ((V)("stroke-linejoin")), ((V)("round")), ((V)("pointer-events")), ((V)("none")), ((V)("data-lt")), ((V)("1"))), "reduce", ref _mc4169[316], Fn((V _arrowThis4180, int _argc4170, V k_4176, V v_4177, V i_4178, V a_4179, V[] _rest4171) => {
MC[] _mc4182 = _mc;
IC[] _ic4181 = _ic;
if (NumTruthy((ToNum(i_4178) % 2D))) {
InvokeC(GetC(o_4165, "ring", ref _ic4181[1806]), "setAttribute", ref _mc4182[315], GetIdx(a_4179, (ToNum(i_4178) - 1D)), v_4177);
}
return k_4176;
return default;
}, 4, "", true), ((V)(0D)));
InvokeC(GetC(o_4165, "e", ref _ic4167[1808]), "before", ref _mc4169[317], GetC(o_4165, "ring", ref _ic4167[1807]));
SetC(o_4165, "ringD", V.Null, ref _ic4167[1809]);
}
if (Truthy(GetC(o_4165, "ring", ref _ic4167[1810]))) {
SetC(GetC(GetC(o_4165, "ring", ref _ic4167[1811]), "style", ref _ic4167[1812]), "display", ((V)((Truthy(fw_4130) ? "" : "none"))), ref _ic4167[1813]);
InvokeC(GetC(o_4165, "ring", ref _ic4167[1814]), "setAttribute", ref _mc4169[318], ((V)("stroke")), ((V)("#1c1024")));
}
return default;
}, 1, "", true));
return default;
}, 2, "faceLines", false);
sqSvgPt_91 = Fn((V _self4184, int _argc4185, V e_4191, V x_4192, V y_4193, V _a4190, V[] _rest4186) => {
MC[] _mc4197 = _mc;
IC[] _ic4196 = _ic;
V s_4194 = default;
V q_4195 = default;
if (_self4184.IsNullish) _self4184 = GlobalV;
s_4194 = GetC(e_4191, "ownerSVGElement", ref _ic4196[1816]);
if ((!(Truthy(s_4194)) || !(Truthy(GetC(s_4194, "createSVGPoint", ref _ic4196[1817]))))) {
return New(GV("DOMPoint", ref _ic4196[1818]), x_4192, y_4193);
}
q_4195 = InvokeC(s_4194, "createSVGPoint", ref _mc4197[320]);
SetC(q_4195, "x", x_4192, ref _ic4196[1819]);
SetC(q_4195, "y", y_4193, ref _ic4196[1820]);
return q_4195;
return default;
}, 3, "sqSvgPt", false);
outlineEls_92 = Fn((V _self4198, int _argc4199, V I_4205, V _a4202, V _a4203, V _a4204, V[] _rest4200) => {
MC[] _mc4230 = _mc;
IC[] _ic4228 = _ic;
V root_4206 = default;
V els_4207 = default;
V info_4208 = default;
V all_4209 = default;
V late_4210 = default;
V tubes_4211 = default;
V filledT_4212 = default;
V rb_4213 = default;
double RA_4214 = 0;
V each_4215 = default;
V RSE_4216 = default;
V PART_4217 = default;
V roleOf_4218 = default;
V footOf_4219 = default;
V BE_4220 = default;
V fillA_4221 = default;
V @out_4222 = default;
V R0_4223 = default;
V rs_4224 = default;
V grp_4225 = default;
double ci_4226 = 0;
V tb_4227 = default;
if (_self4198.IsNullish) _self4198 = GlobalV;
root_4206 = (GetC(I_4205, "root", ref _ic4228[1821]) is var _t4229 && Truthy(_t4229) ? _t4229 : GetC(I_4205, "art", ref _ic4228[1822]));
if (((!(Truthy(root_4206)) || !(Truthy(GetC(root_4206, "getCTM", ref _ic4228[1823])))) || !(Truthy(InvokeC(root_4206, "getCTM", ref _mc4230[321]))))) {
return V.Null;
}
els_4207 = InvokeC(new ArrBuilder().Spread(InvokeC(root_4206, "querySelectorAll", ref _mc4230[323], ((V)("path,ellipse,circle,rect,polygon")))).V, "filter", ref _mc4230[324], Fn((V _arrowThis4238, int _argc4231, V e_4237, V _a4234, V _a4235, V _a4236, V[] _rest4232) => {
MC[] _mc4239 = _mc;
return (!(Truthy(InvokeC(e_4237, "closest", ref _mc4239[322], ((V)("defs,clipPath,mask,pattern,[data-lt]"))))) ? V.True : V.False);
}, 1, "", true));
info_4208 = Arr();
all_4209 = Arr();
late_4210 = Arr();
tubes_4211 = Arr();
filledT_4212 = New(GV("Set", ref _ic4228[1824]));
rb_4213 = InvokeC(root_4206, "getBoundingClientRect", ref _mc4230[325]);
RA_4214 = Max(1D, (ToNum(GetC(rb_4213, "width", ref _ic4228[1825])) * ToNum(GetC(rb_4213, "height", ref _ic4228[1826]))));
each_4215 = Arr();
RSE_4216 = Call(Fn((V _arrowThis4247, int _argc4240, V q_4246, V _a4243, V _a4244, V _a4245, V[] _rest4241) => {
IC[] _ic4248 = _ic;
return (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(q_4246, "a", ref _ic4248[1827])) * ToNum(GetC(q_4246, "d", ref _ic4248[1828]))) - (ToNum(GetC(q_4246, "b", ref _ic4248[1829])) * ToNum(GetC(q_4246, "c", ref _ic4248[1830])))))))) is var _t4249 && Truthy(_t4249) ? _t4249 : ((V)(1D)));
}, 1, "", true), V.Undef, InvokeC(root_4206, "getCTM", ref _mc4230[326]));
PART_4217 = New(GV("Set", ref _ic4228[1831]), Arr(((V)("head")), ((V)("arm")), ((V)("hand")), ((V)("foot")), ((V)("leg")), ((V)("wing")), ((V)("tail")), ((V)("earF")), ((V)("earP")), ((V)("pup"))));
roleOf_4218 = New(GV("Map", ref _ic4228[1832]));
InvokeC((GetC(I_4205, "items", ref _ic4228[1837]) is var _t4262 && Truthy(_t4262) ? _t4262 : Arr()), "forEach", ref _mc4230[330], Fn((V _arrowThis4257, int _argc4250, V q_4256, V _a4253, V _a4254, V _a4255, V[] _rest4251) => {
MC[] _mc4260 = _mc;
IC[] _ic4258 = _ic;
if (Truthy((q_4256 is var _t4259 && !Truthy(_t4259) ? _t4259 : GetC(q_4256, "e", ref _ic4258[1833])))) {
InvokeC(roleOf_4218, "set", ref _mc4260[329], GetC(q_4256, "e", ref _ic4258[1834]), (InvokeC(PART_4217, "has", ref _mc4260[327], GetC(q_4256, "role", ref _ic4258[1835])) is var _t4261 && Truthy(_t4261) ? _t4261 : InvokeC(PART_4217, "has", ref _mc4260[328], GetC(q_4256, "pet", ref _ic4258[1836]))));
}
return default;
}, 1, "", true));
footOf_4219 = New(GV("Map", ref _ic4228[1838]));
BE_4220 = ((!(Truthy(GetC(I_4205, "generic", ref _ic4228[1839]))) ? V.True : V.False) is var _t4263 && !Truthy(_t4263) ? _t4263 : GetC(I_4205, "E", ref _ic4228[1840]));
if (Truthy(BE_4220)) {
InvokeC(InvokeC(Arr(GetC(BE_4220, "skull", ref _ic4228[1844]), GetC(BE_4220, "tailF", ref _ic4228[1845])), "concat", ref _mc4230[333], (GetC(BE_4220, "arms", ref _ic4228[1841]) is var _t4273 && Truthy(_t4273) ? _t4273 : Arr()), InvokeC((GetC(BE_4220, "ears", ref _ic4228[1843]) is var _t4284 && Truthy(_t4284) ? _t4284 : Arr()), "map", ref _mc4230[332], Fn((V _arrowThis4281, int _argc4274, V x_4280, V _a4277, V _a4278, V _a4279, V[] _rest4275) => {
IC[] _ic4282 = _ic;
return (x_4280 is var _t4283 && !Truthy(_t4283) ? _t4283 : GetC(x_4280, "o", ref _ic4282[1842]));
}, 1, "", true))), "forEach", ref _mc4230[334], Fn((V _arrowThis4271, int _argc4264, V e_4270, V _a4267, V _a4268, V _a4269, V[] _rest4265) => {
MC[] _mc4272 = _mc;
if (Truthy(e_4270)) {
InvokeC(roleOf_4218, "set", ref _mc4272[331], e_4270, (true ? V.True : V.False));
}
return default;
}, 1, "", true));
InvokeC((GetC(BE_4220, "feet", ref _ic4228[1849]) is var _t4297 && Truthy(_t4297) ? _t4297 : Arr()), "forEach", ref _mc4230[337], Fn((V _arrowThis4293, int _argc4285, V f_4291, V i_4292, V _a4289, V _a4290, V[] _rest4286) => {
MC[] _mc4296 = _mc;
IC[] _ic4294 = _ic;
if (Truthy((f_4291 is var _t4295 && !Truthy(_t4295) ? _t4295 : GetC(f_4291, "f", ref _ic4294[1846])))) {
InvokeC(roleOf_4218, "set", ref _mc4296[335], GetC(f_4291, "f", ref _ic4294[1847]), (true ? V.True : V.False));
InvokeC(footOf_4219, "set", ref _mc4296[336], GetC(f_4291, "f", ref _ic4294[1848]), ((V)((Truthy(i_4292) ? "footR" : "footL"))));
}
return default;
}, 2, "", true));
if (Truthy(GetC(BE_4220, "collar", ref _ic4228[1850]))) {
InvokeC(roleOf_4218, "set", ref _mc4230[338], GetC(BE_4220, "collar", ref _ic4228[1851]), (true ? V.True : V.False));
}
}
fillA_4221 = Fn((V _arrowThis4306, int _argc4298, V e_4304, V cs_4305, V _a4302, V _a4303, V[] _rest4299) => {
MC[] _mc4311 = _mc;
IC[] _ic4309 = _ic;
double a_4307 = 0;
V m_4308 = default;
a_4307 = ToNum(GetC(cs_4305, "fillOpacity", ref _ic4309[1852]));
m_4308 = InvokeC((GetC(cs_4305, "fill", ref _ic4309[1853]) is var _t4310 && Truthy(_t4310) ? _t4310 : ((V)(""))), "match", ref _mc4311[339], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_4308)) {
V svg_4312 = default;
V g_4313 = default;
V st_4314 = default;
svg_4312 = GetC(e_4304, "ownerSVGElement", ref _ic4309[1854]);
g_4313 = (svg_4312 is var _t4315 && !Truthy(_t4315) ? _t4315 : InvokeC(svg_4312, "querySelector", ref _mc4311[340], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_4308, 1)).S("\"]").End()))));
st_4314 = (Truthy(g_4313) ? new ArrBuilder().Spread(InvokeC(g_4313, "querySelectorAll", ref _mc4311[341], ((V)("stop")))).V : Arr());
if (Truthy(GetLen(st_4314))) {
a_4307 = (a_4307 * (ToNum(InvokeC(st_4314, "reduce", ref _mc4311[342], Fn((V _arrowThis4324, int _argc4316, V t_4322, V x_4323, V _a4320, V _a4321, V[] _rest4317) => {
IC[] _ic4325 = _ic;
return Add(t_4322, ((V)(ToNum(GetC(Call(GV("getComputedStyle", ref _ic4325[1855]), V.Undef, x_4323), "stopOpacity", ref _ic4325[1856])))));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(st_4314))));
}
}
return ((V)(a_4307));
return default;
}, 2, "", true);
InvokeC(els_4207, "forEach", ref _mc4230[360], Fn((V _arrowThis4333, int _argc4326, V e_4332, V _a4329, V _a4330, V _a4331, V[] _rest4327) => {
MC[] _mc4349 = _mc;
IC[] _ic4345 = _ic;
V cs_4334 = default;
double op_4335 = 0;
V cl_4336 = default;
V a_4337 = default;
V hid_4338 = default;
V ctm_4339 = default;
double fa_4340 = 0;
V it_4341 = default;
V olg_4342 = default;
V ss_4343 = default;
V r_4344 = default;
cs_4334 = Call(GV("getComputedStyle", ref _ic4345[1857]), V.Undef, e_4332);
if ((!(Truthy(GetC(cs_4334, "fill", ref _ic4345[1858]))) || SEqS(GetC(cs_4334, "fill", ref _ic4345[1859]), "none"))) {
if (Truthy(((((((SEqS(GetC(e_4332, "tagName", ref _ic4345[1860]), "path") ? V.True : V.False) is var _t4346 && !Truthy(_t4346) ? _t4346 : GetC(cs_4334, "stroke", ref _ic4345[1861])) is var _t4347 && !Truthy(_t4347) ? _t4347 : (!SEqS(GetC(cs_4334, "stroke", ref _ic4345[1862]), "none") ? V.True : V.False)) is var _t4348 && !Truthy(_t4348) ? _t4348 : ((!(Truthy(GetC(cs_4334, "strokeDasharray", ref _ic4345[1863]))) || SEqS(GetC(cs_4334, "strokeDasharray", ref _ic4345[1864]), "none")) ? V.True : V.False)) is var _t4350 && !Truthy(_t4350) ? _t4350 : (!(Truthy(InvokeC(e_4332, "getAttribute", ref _mc4349[343], ((V)("clip-path"))))) ? V.True : V.False)) is var _t4351 && !Truthy(_t4351) ? _t4351 : (!(Truthy(InvokeC(e_4332, "getAttribute", ref _mc4349[344], ((V)("mask"))))) ? V.True : V.False)))) {
PushC(tubes_4211, ref _mc4349[345], e_4332);
}
return default;
}
if (SEqS(GetC(cs_4334, "visibility", ref _ic4345[1865]), "hidden")) {
return default;
}
op_4335 = (SEqS(GetC(cs_4334, "display", ref _ic4345[1867]), "none") ? 0D : ToNum(GetC(cs_4334, "opacity", ref _ic4345[1866])));
cl_4336 = (!(!(Truthy((InvokeC(e_4332, "getAttribute", ref _mc4349[346], ((V)("clip-path"))) is var _t4352 && Truthy(_t4352) ? _t4352 : InvokeC(e_4332, "getAttribute", ref _mc4349[347], ((V)("mask"))))))) ? V.True : V.False);
a_4337 = GetC(e_4332, "parentNode", ref _ic4345[1868]);
hid_4338 = (SEqS(GetC(cs_4334, "display", ref _ic4345[1869]), "none") ? V.True : V.False);
while (Truthy(((a_4337 is var _t4353 && !Truthy(_t4353) ? _t4353 : (!SEq(a_4337, root_4206) ? V.True : V.False)) is var _t4354 && !Truthy(_t4354) ? _t4354 : (SEqN(GetC(a_4337, "nodeType", ref _ic4345[1870]), 1D) ? V.True : V.False)))) {
V s2_4355 = default;
if (Truthy(((InvokeC(a_4337, "getAttribute", ref _mc4349[348], ((V)("clip-path"))) is var _t4356 && Truthy(_t4356) ? _t4356 : InvokeC(a_4337, "getAttribute", ref _mc4349[349], ((V)("mask")))) is var _t4359 && !Truthy(_t4359) ? _t4359 : (!(Truthy(((BE_4220 is var _t4357 && !Truthy(_t4357) ? _t4357 : InvokeC(roleOf_4218, "get", ref _mc4349[350], e_4332)) is var _t4358 && !Truthy(_t4358) ? _t4358 : (SEq(GetC(a_4337, "parentNode", ref _ic4345[1871]), root_4206) ? V.True : V.False)))) ? V.True : V.False)))) {
cl_4336 = (true ? V.True : V.False);
}
s2_4355 = Call(GV("getComputedStyle", ref _ic4345[1872]), V.Undef, a_4337);
if (SEqS(GetC(s2_4355, "display", ref _ic4345[1873]), "none")) {
hid_4338 = (true ? V.True : V.False);
break;
}
op_4335 = (op_4335 * ToNum(GetC(s2_4355, "opacity", ref _ic4345[1874])));
a_4337 = GetC(a_4337, "parentNode", ref _ic4345[1875]);
}
if (Truthy((hid_4338 is var _t4360 && Truthy(_t4360) ? _t4360 : ((op_4335 < 0.5) ? V.True : V.False)))) {
if (!(Truthy(cl_4336))) {
PushC(late_4210, ref _mc4349[351], e_4332);
}
return default;
}
ctm_4339 = InvokeC(e_4332, "getCTM", ref _mc4349[352]);
if (!(Truthy(ctm_4339))) {
return default;
}
fa_4340 = (ToNum(Call(fillA_4221, V.Undef, e_4332, cs_4334)) * op_4335);
it_4341 = Lit(ref _sh[33], _ln[33], e_4332, ctm_4339, InvokeC(ctm_4339, "inverse", ref _mc4349[353]), GetLen(all_4209));
if ((fa_4340 >= 0.35)) {
PushC(all_4209, ref _mc4349[354], it_4341);
}
olg_4342 = ((!(Truthy(cl_4336)) ? V.True : V.False) is var _t4361 && !Truthy(_t4361) ? _t4361 : InvokeC(e_4332, "closest", ref _mc4349[355], ((V)("[data-ol]"))));
if (Truthy((olg_4342 is var _t4362 && !Truthy(_t4362) ? _t4362 : ((fa_4340 >= 0.6) ? V.True : V.False)))) {
PushC(each_4215, ref _mc4349[357], Lit(ref _sh[34], _ln[34], e_4332, Call(rgbOf_81, V.Undef, e_4332), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(ctm_4339, "a", ref _ic4345[1876])) * ToNum(GetC(ctm_4339, "d", ref _ic4345[1877]))) - (ToNum(GetC(ctm_4339, "b", ref _ic4345[1878])) * ToNum(GetC(ctm_4339, "c", ref _ic4345[1879])))))) / ToNum(RSE_4216)))) is var _t4363 && Truthy(_t4363) ? _t4363 : ((V)(1D))), (true ? V.True : V.False), (((V)(ToNum(InvokeC(olg_4342, "getAttribute", ref _mc4349[356], ((V)("data-ol")))))) is var _t4364 && Truthy(_t4364) ? _t4364 : ((V)(1D)))));
return default;
}
ss_4343 = (((((!(Truthy(cl_4336)) && (fa_4340 >= 0.6)) ? V.True : V.False) is var _t4365 && !Truthy(_t4365) ? _t4365 : GetC(cs_4334, "stroke", ref _ic4345[1880])) is var _t4366 && !Truthy(_t4366) ? _t4366 : (!SEqS(GetC(cs_4334, "stroke", ref _ic4345[1881]), "none") ? V.True : V.False)) is var _t4367 && !Truthy(_t4367) ? _t4367 : (SEq(GetC(cs_4334, "stroke", ref _ic4345[1882]), GetC(cs_4334, "fill", ref _ic4345[1883])) ? V.True : V.False));
if (Truthy(ss_4343)) {
SetC(it_4341, "ss", ((V)(1D)), ref _ic4345[1884]);
}
if (Truthy(((cl_4336 is var _t4368 && Truthy(_t4368) ? _t4368 : ((fa_4340 < 0.6) ? V.True : V.False)) is var _t4371 && Truthy(_t4371) ? _t4371 : ((GetC(cs_4334, "stroke", ref _ic4345[1885]) is var _t4369 && !Truthy(_t4369) ? _t4369 : (!SEqS(GetC(cs_4334, "stroke", ref _ic4345[1886]), "none") ? V.True : V.False)) is var _t4370 && !Truthy(_t4370) ? _t4370 : (!(Truthy(ss_4343)) ? V.True : V.False))))) {
return default;
}
r_4344 = InvokeC(e_4332, "getBoundingClientRect", ref _mc4349[358]);
if (((ToNum(GetC(r_4344, "width", ref _ic4345[1887])) * ToNum(GetC(r_4344, "height", ref _ic4345[1888]))) < (RA_4214 * 0.004))) {
return default;
}
PushC(info_4208, ref _mc4349[359], it_4341);
return default;
}, 1, "", true));
@out_4222 = Arr();
R0_4223 = InvokeC(root_4206, "getCTM", ref _mc4230[361]);
rs_4224 = (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(R0_4223, "a", ref _ic4228[1889])) * ToNum(GetC(R0_4223, "d", ref _ic4228[1890]))) - (ToNum(GetC(R0_4223, "b", ref _ic4228[1891])) * ToNum(GetC(R0_4223, "c", ref _ic4228[1892])))))))) is var _t4372 && Truthy(_t4372) ? _t4372 : ((V)(1D)));
InvokeC(info_4208, "forEach", ref _mc4230[375], Fn((V _arrowThis4381, int _argc4373, V it_4379, V i_4380, V _a4377, V _a4378, V[] _rest4374) => {
MC[] _mc4390 = _mc;
IC[] _ic4389 = _ic;
V len_4382 = default;
V bb_4383 = default;
double N_4384 = 0;
double cov_4385 = 0;
V under_4386 = default;
V bx_4387 = default;
V by_4388 = default;
len_4382 = ((V)(0D));
bb_4383 = V.Null;
try {
len_4382 = InvokeC(GetC(it_4379, "e", ref _ic4389[1893]), "getTotalLength", ref _mc4390[362]);
bb_4383 = InvokeC(GetC(it_4379, "e", ref _ic4389[1894]), "getBBox", ref _mc4390[363]);
} catch (System.Exception _ex4391) {
V x_4392 = default;
x_4392 = Caught(_ex4391);

}
if ((!(Truthy(len_4382)) || !(Truthy(bb_4383)))) {
return default;
}
N_4384 = 28D;
cov_4385 = 0D;
under_4386 = InvokeC(all_4209, "slice", ref _mc4390[364], ((V)(0D)), GetC(it_4379, "idx", ref _ic4389[1895]));
bx_4387 = Add(GetC(bb_4383, "x", ref _ic4389[1896]), ((V)((ToNum(GetC(bb_4383, "width", ref _ic4389[1897])) / 2D))));
by_4388 = Add(GetC(bb_4383, "y", ref _ic4389[1898]), ((V)((ToNum(GetC(bb_4383, "height", ref _ic4389[1899])) / 2D))));
{
double j_4393 = 0;
j_4393 = 0D;
while (true) {
if (!((j_4393 < N_4384))) break;
V p0_4395 = default;
double vx_4396 = 0;
double vy_4397 = 0;
V vl_4398 = default;
double nd_4399 = 0;
V sp_4400 = default;
p0_4395 = InvokeC(GetC(it_4379, "e", ref _ic4389[1900]), "getPointAtLength", ref _mc4390[365], ((V)(((ToNum(len_4382) * (j_4393 + 0.5)) / N_4384))));
vx_4396 = (ToNum(bx_4387) - ToNum(GetC(p0_4395, "x", ref _ic4389[1901])));
vy_4397 = (ToNum(by_4388) - ToNum(GetC(p0_4395, "y", ref _ic4389[1902])));
vl_4398 = (((V)(Hypot(vx_4396, vy_4397))) is var _t4401 && Truthy(_t4401) ? _t4401 : ((V)(1D)));
nd_4399 = Min(1.2, (ToNum(vl_4398) * 0.5));
sp_4400 = InvokeC(New(GV("DOMPoint", ref _ic4389[1906]), Add(GetC(p0_4395, "x", ref _ic4389[1904]), ((V)(((vx_4396 / ToNum(vl_4398)) * nd_4399)))), Add(GetC(p0_4395, "y", ref _ic4389[1905]), ((V)(((vy_4397 / ToNum(vl_4398)) * nd_4399))))), "matrixTransform", ref _mc4390[366], GetC(it_4379, "ctm", ref _ic4389[1903]));
{
double k_4402 = 0;
k_4402 = 0D;
while (true) {
if (!(Lt(((V)(k_4402)), GetLen(under_4386)))) break;
V lp_4404 = default;
if (Truthy(((GetC(it_4379, "ss", ref _ic4389[1907]) is var _t4405 && !Truthy(_t4405) ? _t4405 : GetC(GetIdx(under_4386, k_4402), "ss", ref _ic4389[1908])) is var _t4406 && !Truthy(_t4406) ? _t4406 : (SEq(GetC(GetC(GetIdx(under_4386, k_4402), "e", ref _ic4389[1909]), "parentNode", ref _ic4389[1910]), GetC(GetC(it_4379, "e", ref _ic4389[1911]), "parentNode", ref _ic4389[1912])) ? V.True : V.False)))) {
goto _cont4403;
}
lp_4404 = InvokeC(sp_4400, "matrixTransform", ref _mc4390[367], GetC(GetIdx(under_4386, k_4402), "inv", ref _ic4389[1913]));
if (Truthy(InvokeC(GetC(GetIdx(under_4386, k_4402), "e", ref _ic4389[1917]), "isPointInFill", ref _mc4390[368], Call(sqSvgPt_91, V.Undef, GetC(GetIdx(under_4386, k_4402), "e", ref _ic4389[1914]), GetC(lp_4404, "x", ref _ic4389[1915]), GetC(lp_4404, "y", ref _ic4389[1916]))))) {
cov_4385++;
break;
}
_cont4403: ;
k_4402++;
}
}
j_4393++;
}
}
if (Truthy(GetC(it_4379, "ss", ref _ic4389[1918]))) {
if (Truthy(((((cov_4385 / N_4384) < 0.88) ? V.True : V.False) is var _t4407 && Truthy(_t4407) ? _t4407 : InvokeC(roleOf_4218, "get", ref _mc4390[369], GetC(it_4379, "e", ref _ic4389[1919]))))) {
PushC(tubes_4211, ref _mc4390[370], GetC(it_4379, "e", ref _ic4389[1920]));
InvokeC(filledT_4212, "add", ref _mc4390[371], GetC(it_4379, "e", ref _ic4389[1921]));
}
return default;
}
if (Truthy(((((cov_4385 / N_4384) < 0.88) ? V.True : V.False) is var _t4408 && Truthy(_t4408) ? _t4408 : InvokeC(roleOf_4218, "get", ref _mc4390[372], GetC(it_4379, "e", ref _ic4389[1922]))))) {
PushC(@out_4222, ref _mc4390[374], Lit(ref _sh[35], _ln[35], GetC(it_4379, "e", ref _ic4389[1923]), Call(rgbOf_81, V.Undef, GetC(it_4379, "e", ref _ic4389[1924])), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(GetC(it_4379, "ctm", ref _ic4389[1925]), "a", ref _ic4389[1926])) * ToNum(GetC(GetC(it_4379, "ctm", ref _ic4389[1927]), "d", ref _ic4389[1928]))) - (ToNum(GetC(GetC(it_4379, "ctm", ref _ic4389[1929]), "b", ref _ic4389[1930])) * ToNum(GetC(GetC(it_4379, "ctm", ref _ic4389[1931]), "c", ref _ic4389[1932])))))) / ToNum(rs_4224)))) is var _t4409 && Truthy(_t4409) ? _t4409 : ((V)(1D))), (((cov_4385 / N_4384) >= 0.88) ? V.True : V.False), InvokeC(footOf_4219, "get", ref _mc4390[373], GetC(it_4379, "e", ref _ic4389[1933]))));
}
return default;
}, 2, "", true));
grp_4225 = New(GV("Map", ref _ic4228[1934]));
InvokeC(@out_4222, "forEach", ref _mc4230[383], Fn((V _arrowThis4417, int _argc4410, V o_4416, V _a4413, V _a4414, V _a4415, V[] _rest4411) => {
MC[] _mc4421 = _mc;
IC[] _ic4419 = _ic;
V k_4418 = default;
k_4418 = ((V)(JsStrBuf.Begin().V(((GetC(GetC(o_4416, "e", ref _ic4419[1935]), "parentNode", ref _ic4419[1936]) is var _t4420 && !Truthy(_t4420) ? _t4420 : GetC(GetC(GetC(o_4416, "e", ref _ic4419[1937]), "parentNode", ref _ic4419[1938]), "__olk", ref _ic4419[1939])) is var _t4422 && Truthy(_t4422) ? _t4422 : SetC(GetC(GetC(o_4416, "e", ref _ic4419[1941]), "parentNode", ref _ic4419[1942]), "__olk", InvokeC(GV("Math", ref _ic4419[1940]), "random", ref _mc4421[376]), ref _ic4419[1943]))).S(":").V(InvokeC(InvokeC(GetC(o_4416, "col", ref _ic4419[1944]), "map", ref _mc4421[377], Fn((V _arrowThis4430, int _argc4423, V v_4429, V _a4426, V _a4427, V _a4428, V[] _rest4424) => {
return ((V)(Round((ToNum(v_4429) / 22D))));
}, 1, "", true)), "join", ref _mc4421[378], ((V)(",")))).End()));
PushC((InvokeC(grp_4225, "get", ref _mc4421[379], k_4418) is var _t4431 && Truthy(_t4431) ? _t4431 : InvokeC(InvokeC(grp_4225, "set", ref _mc4421[380], k_4418, Arr()), "get", ref _mc4421[381], k_4418)), ref _mc4421[382], o_4416);
return default;
}, 1, "", true));
ci_4226 = 0D;
InvokeC(grp_4225, "forEach", ref _mc4230[385], Fn((V _arrowThis4439, int _argc4432, V list_4438, V _a4435, V _a4436, V _a4437, V[] _rest4433) => {
MC[] _mc4449 = _mc;
if (GeN(GetLen(list_4438), 5D)) {
ci_4226++;
InvokeC(list_4438, "forEach", ref _mc4449[384], Fn((V _arrowThis4447, int _argc4440, V o_4446, V _a4443, V _a4444, V _a4445, V[] _rest4441) => {
IC[] _ic4448 = _ic;
SetC(o_4446, "cl", ((V)(ci_4226)), ref _ic4448[1945]);
return default;
}, 1, "", true));
}
return default;
}, 1, "", true));
InvokeC(each_4215, "forEach", ref _mc4230[387], Fn((V _arrowThis4457, int _argc4450, V o_4456, V _a4453, V _a4454, V _a4455, V[] _rest4451) => {
MC[] _mc4458 = _mc;
return PushC(@out_4222, ref _mc4458[386], o_4456);
}, 1, "", true));
tb_4227 = InvokeC(tubes_4211, "map", ref _mc4230[390], Fn((V _arrowThis4466, int _argc4459, V e_4465, V _a4462, V _a4463, V _a4464, V[] _rest4460) => {
MC[] _mc4471 = _mc;
IC[] _ic4470 = _ic;
V cs_4467 = default;
V c_4468 = default;
V fl_4469 = default;
cs_4467 = Call(GV("getComputedStyle", ref _ic4470[1946]), V.Undef, e_4465);
c_4468 = InvokeC(e_4465, "getCTM", ref _mc4471[388]);
fl_4469 = InvokeC(filledT_4212, "has", ref _mc4471[389], e_4465);
return Lit(ref _sh[36], _ln[36], e_4465, fl_4469, (((V)(ParseFloat(GetC(cs_4467, "strokeWidth", ref _ic4470[1947])))) is var _t4472 && Truthy(_t4472) ? _t4472 : ((V)((Truthy(fl_4469) ? 0D : 1D)))), (GetC(cs_4467, "strokeLinecap", ref _ic4470[1948]) is var _t4473 && Truthy(_t4473) ? _t4473 : ((V)("round"))), (GetC(cs_4467, "strokeLinejoin", ref _ic4470[1949]) is var _t4474 && Truthy(_t4474) ? _t4474 : ((V)("round"))), (Truthy(fl_4469) ? Call(rgbOf_81, V.Undef, e_4465) : (Call(rgbP_80, V.Undef, GetC(cs_4467, "stroke", ref _ic4470[1950])) is var _t4475 && Truthy(_t4475) ? _t4475 : Arr(((V)(180D)), ((V)(120D)), ((V)(80D))))), (Truthy(c_4468) ? (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(c_4468, "a", ref _ic4470[1951])) * ToNum(GetC(c_4468, "d", ref _ic4470[1952]))) - (ToNum(GetC(c_4468, "b", ref _ic4470[1953])) * ToNum(GetC(c_4468, "c", ref _ic4470[1954])))))) / ToNum(rs_4224)))) is var _t4476 && Truthy(_t4476) ? _t4476 : ((V)(1D))) : ((V)(1D))));
return default;
}, 1, "", true));
return Lit(ref _sh[37], _ln[37], @out_4222, late_4210, tb_4227);
return default;
}, 1, "outlineEls", false);
outline_94 = Fn((V _self4477, int _argc4478, V I_4484, V _a4481, V _a4482, V _a4483, V[] _rest4479) => {
MC[] _mc4530 = _mc;
IC[] _ic4488 = _ic;
V L_4485 = default;
V lw_4486 = default;
V stk_4487 = default;
if (_self4477.IsNullish) _self4477 = GlobalV;
if (Truthy((GetC(I_4484, "generic", ref _ic4488[1955]) is var _t4489 && !Truthy(_t4489) ? _t4489 : (!(Truthy(GetC(I_4484, "ready", ref _ic4488[1956]))) ? V.True : V.False)))) {
return default;
}
if ((!(Truthy(GetC(I_4484, "olEls", ref _ic4488[1957]))) && !(Truthy((GetC(I_4484, "curL", ref _ic4488[1958]) is var _t4490 && !Truthy(_t4490) ? _t4490 : GetC(GetC(I_4484, "curL", ref _ic4488[1959]), "line", ref _ic4488[1960])))))) {
SetC(I_4484, "olDirty", ((V)(0D)), ref _ic4488[1961]);
return default;
}
if (!(Truthy(GetC(I_4484, "olEls", ref _ic4488[1962])))) {
V r_4491 = default;
r_4491 = Call(outlineEls_92, V.Undef, I_4484);
if (!(Truthy(r_4491))) {
return default;
}
SetC(I_4484, "olEls", GetC(r_4491, "out", ref _ic4488[1963]), ref _ic4488[1964]);
SetC(I_4484, "olLate", GetC(r_4491, "late", ref _ic4488[1965]), ref _ic4488[1966]);
SetC(I_4484, "olTubes", GetC(r_4491, "tubes", ref _ic4488[1967]), ref _ic4488[1968]);
SetC(I_4484, "olN", ((V)(0D)), ref _ic4488[1969]);
}
L_4485 = GetC(I_4484, "curL", ref _ic4488[1970]);
lw_4486 = ((L_4485 is var _t4492 && !Truthy(_t4492) ? _t4492 : GetC(L_4485, "line", ref _ic4488[1971])) is var _t4493 && Truthy(_t4493) ? _t4493 : ((V)(0D)));
SetC(I_4484, "olDirty", ((V)(0D)), ref _ic4488[1972]);
if (!(Truthy(GetC(I_4484, "generic", ref _ic4488[1973])))) {
Call(faceLines_90, V.Undef, I_4484, L_4485);
}
InvokeC(GetC(I_4484, "olEls", ref _ic4488[2019]), "forEach", ref _mc4530[420], Fn((V _arrowThis4501, int _argc4494, V o_4500, V _a4497, V _a4498, V _a4499, V[] _rest4495) => {
MC[] _mc4506 = _mc;
IC[] _ic4503 = _ic;
V e_4502 = default;
e_4502 = GetC(o_4500, "e", ref _ic4503[1974]);
if (Truthy(GetC(o_4500, "cl", ref _ic4503[1975]))) {
V g_4504 = default;
g_4504 = GetK((GetC(I_4484, "olCl", ref _ic4503[1976]) is var _t4505 && Truthy(_t4505) ? _t4505 : SetC(I_4484, "olCl", NewObj(0).V, ref _ic4503[1977])), GetC(o_4500, "cl", ref _ic4503[1978]));
if (!(Truthy(g_4504))) {
g_4504 = SetK(GetC(I_4484, "olCl", ref _ic4503[1980]), GetC(o_4500, "cl", ref _ic4503[1981]), InvokeC(GV("document", ref _ic4503[1979]), "createElementNS", ref _mc4506[391], SVGNS_93, ((V)("g"))));
InvokeC(g_4504, "setAttribute", ref _mc4506[392], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4504, "setAttribute", ref _mc4506[393], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4502, "before", ref _mc4506[394], g_4504);
}
if (!(Truthy(GetC(o_4500, "use", ref _ic4503[1982])))) {
if (!(Truthy(GetC(e_4502, "id", ref _ic4503[1983])))) {
SetC(e_4502, "id", ((V)(JsStrBuf.Begin().S("olc").V((GetC(I_4484, "u", ref _ic4503[1984]) is var _t4507 && Truthy(_t4507) ? _t4507 : ((V)("")))).S("_").V(InvokeC(InvokeC(InvokeC(GV("Math", ref _ic4503[1985]), "random", ref _mc4506[395]), "toString", ref _mc4506[396], ((V)(36D))), "slice", ref _mc4506[397], ((V)(2D)), ((V)(8D)))).End())), ref _ic4503[1986]);
}
SetC(o_4500, "use", InvokeC(GV("document", ref _ic4503[1987]), "createElementNS", ref _mc4506[398], SVGNS_93, ((V)("use"))), ref _ic4503[1988]);
InvokeC(GetC(o_4500, "use", ref _ic4503[1990]), "setAttribute", ref _mc4506[399], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(e_4502, "id", ref _ic4503[1989])).End())));
InvokeC(g_4504, "appendChild", ref _mc4506[400], GetC(o_4500, "use", ref _ic4503[1991]));
}
SetC(GetC(g_4504, "style", ref _ic4503[1992]), "display", ((V)((Truthy(lw_4486) ? "" : "none"))), ref _ic4503[1993]);
if (Truthy(lw_4486)) {
InvokeC(g_4504, "setAttribute", ref _mc4506[401], ((V)("stroke")), (GetC(L_4485, "lineC", ref _ic4503[1994]) is var _t4508 && Truthy(_t4508) ? _t4508 : Call(lineOf_84, V.Undef, GetC(o_4500, "col", ref _ic4503[1995]))));
InvokeC(g_4504, "setAttribute", ref _mc4506[402], ((V)("stroke-width")), ((V)(H400(((ToNum(lw_4486) * 2D) / ToNum(GetC(o_4500, "sc", ref _ic4503[1996])))))));
InvokeC(g_4504, "setAttribute", ref _mc4506[403], ((V)("stroke-linejoin")), ((V)("round")));
}
return default;
}
if (Truthy(GetC(o_4500, "ft", ref _ic4503[1997]))) {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4506[405], Fn((V _arrowThis4516, int _argc4509, V a_4515, V _a4512, V _a4513, V _a4514, V[] _rest4510) => {
MC[] _mc4517 = _mc;
return InvokeC(e_4502, "removeAttribute", ref _mc4517[404], a_4515);
}, 1, "", true));
if (!(Truthy(GetC(o_4500, "fo", ref _ic4503[1998])))) {
SetC(o_4500, "fo", InvokeC(GV("document", ref _ic4503[1999]), "createElementNS", ref _mc4506[406], SVGNS_93, ((V)("path"))), ref _ic4503[2000]);
InvokeC(GetC(o_4500, "fo", ref _ic4503[2001]), "setAttribute", ref _mc4506[407], ((V)("fill")), ((V)("none")));
InvokeC(GetC(o_4500, "fo", ref _ic4503[2002]), "setAttribute", ref _mc4506[408], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(GetC(o_4500, "fo", ref _ic4503[2003]), "setAttribute", ref _mc4506[409], ((V)("data-lt")), ((V)(1D)));
InvokeC(GetC(o_4500, "fo", ref _ic4503[2004]), "setAttribute", ref _mc4506[410], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4502, "before", ref _mc4506[411], GetC(o_4500, "fo", ref _ic4503[2005]));
}
SetC(GetC(GetC(o_4500, "fo", ref _ic4503[2006]), "style", ref _ic4503[2007]), "display", ((V)((Truthy(lw_4486) ? "" : "none"))), ref _ic4503[2008]);
SetC(o_4500, "fd", V.Null, ref _ic4503[2009]);
if (Truthy(lw_4486)) {
InvokeC(GetC(o_4500, "fo", ref _ic4503[2012]), "setAttribute", ref _mc4506[412], ((V)("stroke")), (GetC(L_4485, "lineC", ref _ic4503[2010]) is var _t4518 && Truthy(_t4518) ? _t4518 : Call(lineOf_84, V.Undef, GetC(o_4500, "col", ref _ic4503[2011]))));
InvokeC(GetC(o_4500, "fo", ref _ic4503[2014]), "setAttribute", ref _mc4506[413], ((V)("stroke-width")), ((V)(H400(((ToNum(lw_4486) * 2D) / ToNum(GetC(o_4500, "sc", ref _ic4503[2013])))))));
}
return default;
}
if (Truthy(lw_4486)) {
InvokeC(e_4502, "setAttribute", ref _mc4506[414], ((V)("stroke")), (GetC(L_4485, "lineC", ref _ic4503[2015]) is var _t4519 && Truthy(_t4519) ? _t4519 : Call(lineOf_84, V.Undef, GetC(o_4500, "col", ref _ic4503[2016]))));
InvokeC(e_4502, "setAttribute", ref _mc4506[415], ((V)("stroke-width")), ((V)(H400((((ToNum(lw_4486) * 2D) * ToNum((GetC(o_4500, "k", ref _ic4503[2017]) is var _t4520 && Truthy(_t4520) ? _t4520 : ((V)(1D))))) / ToNum(GetC(o_4500, "sc", ref _ic4503[2018])))))));
InvokeC(e_4502, "setAttribute", ref _mc4506[416], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4502, "setAttribute", ref _mc4506[417], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4506[419], Fn((V _arrowThis4528, int _argc4521, V a_4527, V _a4524, V _a4525, V _a4526, V[] _rest4522) => {
MC[] _mc4529 = _mc;
return InvokeC(e_4502, "removeAttribute", ref _mc4529[418], a_4527);
}, 1, "", true));
}
return default;
}, 1, "", true));
if (Truthy(((!(Truthy(GetC(I_4484, "generic", ref _ic4488[2020]))) ? V.True : V.False) is var _t4531 && !Truthy(_t4531) ? _t4531 : GetC(I_4484, "E", ref _ic4488[2021])))) {
InvokeC((GetC(GetC(I_4484, "E", ref _ic4488[2023]), "ears", ref _ic4488[2024]) is var _t4552 && Truthy(_t4552) ? _t4552 : Arr()), "forEach", ref _mc4530[426], Fn((V _arrowThis4539, int _argc4532, V x_4538, V _a4535, V _a4536, V _a4537, V[] _rest4533) => {
MC[] _mc4551 = _mc;
IC[] _ic4549 = _ic;
return InvokeC((GetC(x_4538, "mk", ref _ic4549[2022]) is var _t4550 && Truthy(_t4550) ? _t4550 : Arr()), "forEach", ref _mc4551[425], Fn((V _arrowThis4547, int _argc4540, V m_4546, V _a4543, V _a4544, V _a4545, V[] _rest4541) => {
MC[] _mc4548 = _mc;
if (Truthy(lw_4486)) {
InvokeC(m_4546, "setAttribute", ref _mc4548[421], ((V)("stroke")), ((V)("#000")));
InvokeC(m_4546, "setAttribute", ref _mc4548[422], ((V)("stroke-width")), ((V)(H400((ToNum(lw_4486) * 2D)))));
InvokeC(m_4546, "setAttribute", ref _mc4548[423], ((V)("stroke-linejoin")), ((V)("round")));
} else {
InvokeC(m_4546, "removeAttribute", ref _mc4548[424], ((V)("stroke")));
}
return default;
}, 1, "", true));
}, 1, "", true));
}
stk_4487 = (GetC(I_4484, "olStk", ref _ic4488[2025]) is var _t4553 && Truthy(_t4553) ? _t4553 : SetC(I_4484, "olStk", New(GV("Map", ref _ic4488[2026])), ref _ic4488[2027]));
InvokeC((GetC(I_4484, "olTubes", ref _ic4488[2045]) is var _t4567 && Truthy(_t4567) ? _t4567 : Arr()), "forEach", ref _mc4530[440], Fn((V _arrowThis4561, int _argc4554, V t_4560, V _a4557, V _a4558, V _a4559, V[] _rest4555) => {
MC[] _mc4565 = _mc;
IC[] _ic4564 = _ic;
V par_4562 = default;
V S_4563 = default;
if (!(Truthy(GetC(t_4560, "fl", ref _ic4564[2028])))) {
return default;
}
par_4562 = GetC(GetC(t_4560, "e", ref _ic4564[2029]), "parentNode", ref _ic4564[2030]);
if (!(Truthy(par_4562))) {
return default;
}
S_4563 = InvokeC(stk_4487, "get", ref _mc4565[427], par_4562);
if (!(Truthy(S_4563))) {
V g_4566 = default;
g_4566 = GetC(par_4562, "__olTube", ref _ic4564[2031]);
if ((!(Truthy(g_4566)) || !SEq(GetC(g_4566, "parentNode", ref _ic4564[2032]), par_4562))) {
g_4566 = SetC(par_4562, "__olTube", InvokeC(GV("document", ref _ic4564[2033]), "createElementNS", ref _mc4565[428], SVGNS_93, ((V)("g"))), ref _ic4564[2034]);
InvokeC(g_4566, "setAttribute", ref _mc4565[429], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4566, "setAttribute", ref _mc4565[430], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4566, "setAttribute", ref _mc4565[431], ((V)("fill")), ((V)("none")));
InvokeC(par_4562, "insertBefore", ref _mc4565[432], g_4566, GetC(par_4562, "firstChild", ref _ic4564[2035]));
}
S_4563 = Lit(ref _sh[38], _ln[38], par_4562, Arr(), InvokeC(GV("document", ref _ic4564[2036]), "createElementNS", ref _mc4565[433], SVGNS_93, ((V)("path"))));
InvokeC(GetC(S_4563, "p", ref _ic4564[2037]), "setAttribute", ref _mc4565[434], ((V)("stroke-linecap")), ((V)("round")));
InvokeC(GetC(S_4563, "p", ref _ic4564[2038]), "setAttribute", ref _mc4565[435], ((V)("stroke-linejoin")), ((V)("round")));
SetC(GetC(GetC(S_4563, "p", ref _ic4564[2039]), "style", ref _ic4564[2040]), "display", ((V)("none")), ref _ic4564[2041]);
InvokeC(g_4566, "appendChild", ref _mc4565[436], GetC(S_4563, "p", ref _ic4564[2042]));
InvokeC(stk_4487, "set", ref _mc4565[437], par_4562, S_4563);
}
if (LtN(InvokeC(GetC(S_4563, "ts", ref _ic4564[2043]), "indexOf", ref _mc4565[438], t_4560), 0D)) {
PushC(GetC(S_4563, "ts", ref _ic4564[2044]), ref _mc4565[439], t_4560);
}
return default;
}, 1, "", true));
InvokeC(stk_4487, "forEach", ref _mc4530[442], Fn((V _arrowThis4575, int _argc4568, V S_4574, V _a4571, V _a4572, V _a4573, V[] _rest4569) => {
MC[] _mc4579 = _mc;
IC[] _ic4576 = _ic;
InvokeC(GetC(S_4574, "p", ref _ic4576[2049]), "setAttribute", ref _mc4579[441], ((V)("stroke")), ((L_4485 is var _t4577 && !Truthy(_t4577) ? _t4577 : GetC(L_4485, "lineC", ref _ic4576[2046])) is var _t4578 && Truthy(_t4578) ? _t4578 : Call(lineOf_84, V.Undef, GetC(GetI(GetC(S_4574, "ts", ref _ic4576[2047]), 0), "col", ref _ic4576[2048]))));
SetC(S_4574, "d", SetC(S_4574, "w", SetC(S_4574, "o", SetC(S_4574, "tr", V.Undef, ref _ic4576[2050]), ref _ic4576[2051]), ref _ic4576[2052]), ref _ic4576[2053]);
if (!(Truthy(lw_4486))) {
SetC(GetC(GetC(S_4574, "p", ref _ic4576[2054]), "style", ref _ic4576[2055]), "display", ((V)("none")), ref _ic4576[2056]);
}
return default;
}, 1, "", true));
InvokeC((GetC(I_4484, "olTubes", ref _ic4488[2087]) is var _t4595 && Truthy(_t4595) ? _t4595 : Arr()), "forEach", ref _mc4530[453], Fn((V _arrowThis4587, int _argc4580, V t_4586, V _a4583, V _a4584, V _a4585, V[] _rest4581) => {
MC[] _mc4592 = _mc;
IC[] _ic4589 = _ic;
V par_4588 = default;
par_4588 = GetC(GetC(t_4586, "e", ref _ic4589[2057]), "parentNode", ref _ic4589[2058]);
if (Truthy(((!(Truthy(par_4588)) ? V.True : V.False) is var _t4590 && Truthy(_t4590) ? _t4590 : GetC(t_4586, "fl", ref _ic4589[2059])))) {
return default;
}
if (!(Truthy(GetC(t_4586, "p", ref _ic4589[2060])))) {
V g_4591 = default;
g_4591 = GetC(par_4588, "__olTube", ref _ic4589[2061]);
if ((!(Truthy(g_4591)) || !SEq(GetC(g_4591, "parentNode", ref _ic4589[2062]), par_4588))) {
g_4591 = SetC(par_4588, "__olTube", InvokeC(GV("document", ref _ic4589[2063]), "createElementNS", ref _mc4592[443], SVGNS_93, ((V)("g"))), ref _ic4589[2064]);
InvokeC(g_4591, "setAttribute", ref _mc4592[444], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4591, "setAttribute", ref _mc4592[445], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4591, "setAttribute", ref _mc4592[446], ((V)("fill")), ((V)("none")));
InvokeC(par_4588, "insertBefore", ref _mc4592[447], g_4591, GetC(par_4588, "firstChild", ref _ic4589[2065]));
}
SetC(t_4586, "p", InvokeC(GV("document", ref _ic4589[2066]), "createElementNS", ref _mc4592[448], SVGNS_93, ((V)("path"))), ref _ic4589[2067]);
InvokeC(GetC(t_4586, "p", ref _ic4589[2069]), "setAttribute", ref _mc4592[449], ((V)("stroke-linecap")), GetC(t_4586, "cap", ref _ic4589[2068]));
InvokeC(GetC(t_4586, "p", ref _ic4589[2071]), "setAttribute", ref _mc4592[450], ((V)("stroke-linejoin")), GetC(t_4586, "join", ref _ic4589[2070]));
SetC(GetC(GetC(t_4586, "p", ref _ic4589[2072]), "style", ref _ic4589[2073]), "display", ((V)("none")), ref _ic4589[2074]);
InvokeC(g_4591, "appendChild", ref _mc4592[451], GetC(t_4586, "p", ref _ic4589[2075]));
SetC(t_4586, "d", SetC(t_4586, "w", SetC(t_4586, "o", SetC(t_4586, "tr", V.Null, ref _ic4589[2076]), ref _ic4589[2077]), ref _ic4589[2078]), ref _ic4589[2079]);
}
InvokeC(GetC(t_4586, "p", ref _ic4589[2082]), "setAttribute", ref _mc4592[452], ((V)("stroke")), ((L_4485 is var _t4593 && !Truthy(_t4593) ? _t4593 : GetC(L_4485, "lineC", ref _ic4589[2080])) is var _t4594 && Truthy(_t4594) ? _t4594 : Call(lineOf_84, V.Undef, GetC(t_4586, "col", ref _ic4589[2081]))));
SetC(t_4586, "w", V.Null, ref _ic4589[2083]);
if (!(Truthy(lw_4486))) {
SetC(GetC(GetC(t_4586, "p", ref _ic4589[2084]), "style", ref _ic4589[2085]), "display", ((V)("none")), ref _ic4589[2086]);
}
return default;
}, 1, "", true));
return default;
}, 1, "outline", false);
outlineTick_95 = Fn((V _self4596, int _argc4597, V I_4603, V _a4600, V _a4601, V _a4602, V[] _rest4598) => {
MC[] _mc4631 = _mc;
IC[] _ic4606 = _ic;
V L_4604 = default;
V lw_4605 = default;
if (_self4596.IsNullish) _self4596 = GlobalV;
L_4604 = GetC(I_4603, "curL", ref _ic4606[2088]);
lw_4605 = ((L_4604 is var _t4607 && !Truthy(_t4607) ? _t4607 : GetC(L_4604, "line", ref _ic4606[2089])) is var _t4608 && Truthy(_t4608) ? _t4608 : ((V)(0D)));
if ((!(Truthy(lw_4605)) || !(Truthy(GetC(I_4603, "olEls", ref _ic4606[2090]))))) {
return default;
}
if (!(Truthy(GetC(I_4603, "generic", ref _ic4606[2091])))) {
V pb_4609 = default;
pb_4609 = GetC(GetC(I_4603, "pg", ref _ic4606[2092]), "body", ref _ic4606[2093]);
InvokeC(GetC(I_4603, "olEls", ref _ic4606[2135]), "forEach", ref _mc4631[468], Fn((V _arrowThis4617, int _argc4610, V o_4616, V _a4613, V _a4614, V _a4615, V[] _rest4611) => {
MC[] _mc4624 = _mc;
IC[] _ic4622 = _ic;
V e_4618 = default;
V pf_4619 = default;
V vis_4620 = default;
V d_4621 = default;
if (!(Truthy(GetC(o_4616, "fo", ref _ic4622[2094])))) {
return default;
}
e_4618 = GetC(o_4616, "e", ref _ic4622[2095]);
pf_4619 = GetK(GetC(I_4603, "pg", ref _ic4622[2096]), GetC(o_4616, "ft", ref _ic4622[2097]));
vis_4620 = ((GetC(e_4618, "isConnected", ref _ic4622[2098]) is var _t4623 && !Truthy(_t4623) ? _t4623 : (!SEqS(GetC(GetC(e_4618, "style", ref _ic4622[2099]), "display", ref _ic4622[2100]), "none") ? V.True : V.False)) is var _t4625 && !Truthy(_t4625) ? _t4625 : (!SEqS(InvokeC(e_4618, "getAttribute", ref _mc4624[454], ((V)("opacity"))), "0") ? V.True : V.False));
if (!(Truthy(vis_4620))) {
if (!SEqS(GetC(GetC(GetC(o_4616, "fo", ref _ic4622[2101]), "style", ref _ic4622[2102]), "display", ref _ic4622[2103]), "none")) {
SetC(GetC(GetC(o_4616, "fo", ref _ic4622[2104]), "style", ref _ic4622[2105]), "display", ((V)("none")), ref _ic4622[2106]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(o_4616, "fo", ref _ic4622[2107]), "style", ref _ic4622[2108]), "display", ref _ic4622[2109]), "none")) {
SetC(GetC(GetC(o_4616, "fo", ref _ic4622[2110]), "style", ref _ic4622[2111]), "display", ((V)("")), ref _ic4622[2112]);
}
if (Truthy(((pb_4609 is var _t4626 && !Truthy(_t4626) ? _t4626 : pf_4619) is var _t4627 && !Truthy(_t4627) ? _t4627 : ((V)(((double)(ToInt32(ToNum(InvokeC(pb_4609, "compareDocumentPosition", ref _mc4624[455], pf_4619))) & ToInt32(4D)))))))) {
V g_4628 = default;
V po_4629 = default;
g_4628 = GetC(I_4603, "olFootG", ref _ic4622[2113]);
if ((!(Truthy(g_4628)) || !SEq(GetC(g_4628, "parentNode", ref _ic4622[2114]), pb_4609))) {
g_4628 = SetC(I_4603, "olFootG", InvokeC(GV("document", ref _ic4622[2115]), "createElementNS", ref _mc4624[456], SVGNS_93, ((V)("g"))), ref _ic4622[2116]);
InvokeC(g_4628, "setAttribute", ref _mc4624[457], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4628, "setAttribute", ref _mc4624[458], ((V)("pointer-events")), ((V)("none")));
}
if (!SEq(GetC(pb_4609, "firstChild", ref _ic4622[2117]), g_4628)) {
InvokeC(pb_4609, "insertBefore", ref _mc4624[459], g_4628, GetC(pb_4609, "firstChild", ref _ic4622[2118]));
}
if (!SEq(GetC(GetC(o_4616, "fo", ref _ic4622[2119]), "parentNode", ref _ic4622[2120]), g_4628)) {
InvokeC(g_4628, "appendChild", ref _mc4624[460], GetC(o_4616, "fo", ref _ic4622[2121]));
}
po_4629 = InvokeC(pf_4619, "getAttribute", ref _mc4624[461], ((V)("opacity")));
if (!SEq(GetC(o_4616, "po", ref _ic4622[2122]), po_4629)) {
SetC(o_4616, "po", po_4629, ref _ic4622[2123]);
if (po_4629.IsNullish) {
InvokeC(GetC(o_4616, "fo", ref _ic4622[2124]), "removeAttribute", ref _mc4624[462], ((V)("opacity")));
} else {
InvokeC(GetC(o_4616, "fo", ref _ic4622[2125]), "setAttribute", ref _mc4624[463], ((V)("opacity")), po_4629);
}
}
} else {
if (!SEq(GetC(GetC(o_4616, "fo", ref _ic4622[2126]), "nextSibling", ref _ic4622[2127]), e_4618)) {
InvokeC(e_4618, "before", ref _mc4624[464], GetC(o_4616, "fo", ref _ic4622[2128]));
}
if (!GetC(o_4616, "po", ref _ic4622[2129]).IsNullish) {
SetC(o_4616, "po", V.Null, ref _ic4622[2130]);
InvokeC(GetC(o_4616, "fo", ref _ic4622[2131]), "removeAttribute", ref _mc4624[465], ((V)("opacity")));
}
}
d_4621 = (InvokeC(e_4618, "getAttribute", ref _mc4624[466], ((V)("d"))) is var _t4630 && Truthy(_t4630) ? _t4630 : ((V)("")));
if (!SEq(GetC(o_4616, "fd", ref _ic4622[2132]), d_4621)) {
SetC(o_4616, "fd", d_4621, ref _ic4622[2133]);
InvokeC(GetC(o_4616, "fo", ref _ic4622[2134]), "setAttribute", ref _mc4624[467], ((V)("d")), d_4621);
}
return default;
}, 1, "", true));
}
if (Truthy(GetC(I_4603, "olStk", ref _ic4606[2136]))) {
InvokeC(GetC(I_4603, "olStk", ref _ic4606[2179]), "forEach", ref _mc4631[480], Fn((V _arrowThis4639, int _argc4632, V S_4638, V _a4635, V _a4636, V _a4637, V[] _rest4633) => {
MC[] _mc4654 = _mc;
IC[] _ic4647 = _ic;
JsStrBuf d_4640 = null;
V w_4641 = default;
V o_4642 = default;
V tr_4643 = default;
double f_4644 = 0;
V g_4645 = default;
d_4640 = JsStrBuf.Local("");
w_4641 = ((V)(0D));
o_4642 = V.Null;
tr_4643 = V.Null;
f_4644 = 1D;
{
foreach (V _k4646 in new JsIter(GetC(S_4638, "ts", ref _ic4647[2137]))) {
V t_4648 = default;
t_4648 = _k4646;
V e_4649 = default;
V op_4650 = default;
V dd_4651 = default;
V swA_4652 = default;
V sw_4653 = default;
e_4649 = GetC(t_4648, "e", ref _ic4647[2138]);
if (((!(Truthy(GetC(e_4649, "isConnected", ref _ic4647[2139]))) || !SEq(GetC(e_4649, "parentNode", ref _ic4647[2140]), GetC(S_4638, "par", ref _ic4647[2141]))) || SEqS(GetC(GetC(e_4649, "style", ref _ic4647[2142]), "display", ref _ic4647[2143]), "none"))) {
continue;
}
op_4650 = InvokeC(e_4649, "getAttribute", ref _mc4654[469], ((V)("opacity")));
dd_4651 = InvokeC(e_4649, "getAttribute", ref _mc4654[470], ((V)("d")));
if ((SEqS(op_4650, "0") || !(Truthy(dd_4651)))) {
continue;
}
d_4640.V(dd_4651).S(" ");
swA_4652 = InvokeC(e_4649, "getAttribute", ref _mc4654[471], ((V)("stroke-width")));
sw_4653 = Add((!swA_4652.IsNullish ? ((V)(ParseFloat(swA_4652))) : GetC(t_4648, "sw0", ref _ic4647[2144])), ((V)(((2D * ToNum(lw_4605)) / ToNum(GetC(t_4648, "sc", ref _ic4647[2145]))))));
if (Gt(sw_4653, w_4641)) {
w_4641 = sw_4653;
}
if (NumTruthy(f_4644)) {
f_4644 = 0D;
o_4642 = op_4650;
tr_4643 = InvokeC(e_4649, "getAttribute", ref _mc4654[472], ((V)("transform")));
}
}
}
if (!(((d_4640.Str).Length != 0))) {
if (!SEqS(GetC(GetC(GetC(S_4638, "p", ref _ic4647[2146]), "style", ref _ic4647[2147]), "display", ref _ic4647[2148]), "none")) {
SetC(GetC(GetC(S_4638, "p", ref _ic4647[2149]), "style", ref _ic4647[2150]), "display", ((V)("none")), ref _ic4647[2151]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(S_4638, "p", ref _ic4647[2152]), "style", ref _ic4647[2153]), "display", ref _ic4647[2154]), "none")) {
SetC(GetC(GetC(S_4638, "p", ref _ic4647[2155]), "style", ref _ic4647[2156]), "display", ((V)("")), ref _ic4647[2157]);
}
g_4645 = GetC(GetC(S_4638, "p", ref _ic4647[2158]), "parentNode", ref _ic4647[2159]);
if (Truthy((g_4645 is var _t4655 && !Truthy(_t4655) ? _t4655 : (!SEq(GetC(GetC(S_4638, "par", ref _ic4647[2160]), "firstChild", ref _ic4647[2161]), g_4645) ? V.True : V.False)))) {
InvokeC(GetC(S_4638, "par", ref _ic4647[2164]), "insertBefore", ref _mc4654[473], g_4645, GetC(GetC(S_4638, "par", ref _ic4647[2162]), "firstChild", ref _ic4647[2163]));
}
if (!SEqS(GetC(S_4638, "d", ref _ic4647[2165]), d_4640.Str)) {
SetC(S_4638, "d", ((V)(d_4640.Str)), ref _ic4647[2166]);
InvokeC(GetC(S_4638, "p", ref _ic4647[2167]), "setAttribute", ref _mc4654[474], ((V)("d")), ((V)(d_4640.Str)));
}
w_4641 = ((V)(H400(ToNum(w_4641))));
if (!SEq(GetC(S_4638, "w", ref _ic4647[2168]), w_4641)) {
SetC(S_4638, "w", w_4641, ref _ic4647[2169]);
InvokeC(GetC(S_4638, "p", ref _ic4647[2170]), "setAttribute", ref _mc4654[475], ((V)("stroke-width")), w_4641);
}
if (!SEq(GetC(S_4638, "o", ref _ic4647[2171]), o_4642)) {
SetC(S_4638, "o", o_4642, ref _ic4647[2172]);
if (o_4642.IsNullish) {
InvokeC(GetC(S_4638, "p", ref _ic4647[2173]), "removeAttribute", ref _mc4654[476], ((V)("opacity")));
} else {
InvokeC(GetC(S_4638, "p", ref _ic4647[2174]), "setAttribute", ref _mc4654[477], ((V)("opacity")), o_4642);
}
}
if (!SEq(GetC(S_4638, "tr", ref _ic4647[2175]), tr_4643)) {
SetC(S_4638, "tr", tr_4643, ref _ic4647[2176]);
if (tr_4643.IsNullish) {
InvokeC(GetC(S_4638, "p", ref _ic4647[2177]), "removeAttribute", ref _mc4654[478], ((V)("transform")));
} else {
InvokeC(GetC(S_4638, "p", ref _ic4647[2178]), "setAttribute", ref _mc4654[479], ((V)("transform")), tr_4643);
}
}
return default;
}, 1, "", true));
}
InvokeC((GetC(I_4603, "olTubes", ref _ic4606[2234]) is var _t4679 && Truthy(_t4679) ? _t4679 : Arr()), "forEach", ref _mc4631[498], Fn((V _arrowThis4663, int _argc4656, V t_4662, V _a4659, V _a4660, V _a4661, V[] _rest4657) => {
MC[] _mc4673 = _mc;
IC[] _ic4672 = _ic;
V e_4664 = default;
V swA_4665 = default;
V sw_4666 = default;
V op_4667 = default;
V par_4668 = default;
V d_4669 = default;
double w_4670 = 0;
V tr_4671 = default;
if (!(Truthy(GetC(t_4662, "p", ref _ic4672[2180])))) {
return default;
}
e_4664 = GetC(t_4662, "e", ref _ic4672[2181]);
swA_4665 = InvokeC(e_4664, "getAttribute", ref _mc4673[481], ((V)("stroke-width")));
sw_4666 = (!swA_4665.IsNullish ? ((V)(ParseFloat(swA_4665))) : GetC(t_4662, "sw0", ref _ic4672[2182]));
op_4667 = InvokeC(e_4664, "getAttribute", ref _mc4673[482], ((V)("opacity")));
if ((((SEqS(GetC(GetC(e_4664, "style", ref _ic4672[2183]), "display", ref _ic4672[2184]), "none") || SEqS(op_4667, "0")) || !(Truthy((GetC(t_4662, "fl", ref _ic4672[2185]) is var _t4674 && Truthy(_t4674) ? _t4674 : (GeN(sw_4666, 3D) ? V.True : V.False))))) || !(Truthy(GetC(e_4664, "isConnected", ref _ic4672[2186]))))) {
if (!SEqS(GetC(GetC(GetC(t_4662, "p", ref _ic4672[2187]), "style", ref _ic4672[2188]), "display", ref _ic4672[2189]), "none")) {
SetC(GetC(GetC(t_4662, "p", ref _ic4672[2190]), "style", ref _ic4672[2191]), "display", ((V)("none")), ref _ic4672[2192]);
}
return default;
}
par_4668 = GetC(e_4664, "parentNode", ref _ic4672[2193]);
if (Truthy((GetC(GetC(t_4662, "p", ref _ic4672[2194]), "parentNode", ref _ic4672[2195]) is var _t4675 && !Truthy(_t4675) ? _t4675 : (!SEq(GetC(GetC(GetC(t_4662, "p", ref _ic4672[2196]), "parentNode", ref _ic4672[2197]), "parentNode", ref _ic4672[2198]), par_4668) ? V.True : V.False)))) {
V g_4676 = default;
g_4676 = GetC(par_4668, "__olTube", ref _ic4672[2199]);
if ((!(Truthy(g_4676)) || !SEq(GetC(g_4676, "parentNode", ref _ic4672[2200]), par_4668))) {
g_4676 = SetC(par_4668, "__olTube", InvokeC(GV("document", ref _ic4672[2201]), "createElementNS", ref _mc4673[483], SVGNS_93, ((V)("g"))), ref _ic4672[2202]);
InvokeC(g_4676, "setAttribute", ref _mc4673[484], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4676, "setAttribute", ref _mc4673[485], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4676, "setAttribute", ref _mc4673[486], ((V)("fill")), ((V)("none")));
InvokeC(par_4668, "insertBefore", ref _mc4673[487], g_4676, GetC(par_4668, "firstChild", ref _ic4672[2203]));
}
InvokeC(g_4676, "appendChild", ref _mc4673[488], GetC(t_4662, "p", ref _ic4672[2204]));
} else {
if (Truthy(((!SEq(GetC(par_4668, "firstChild", ref _ic4672[2205]), GetC(GetC(t_4662, "p", ref _ic4672[2206]), "parentNode", ref _ic4672[2207])) ? V.True : V.False) is var _t4677 && !Truthy(_t4677) ? _t4677 : GetC(GetC(t_4662, "p", ref _ic4672[2208]), "parentNode", ref _ic4672[2209])))) {
InvokeC(par_4668, "insertBefore", ref _mc4673[489], GetC(GetC(t_4662, "p", ref _ic4672[2210]), "parentNode", ref _ic4672[2211]), GetC(par_4668, "firstChild", ref _ic4672[2212]));
}
}
if (SEqS(GetC(GetC(GetC(t_4662, "p", ref _ic4672[2213]), "style", ref _ic4672[2214]), "display", ref _ic4672[2215]), "none")) {
SetC(GetC(GetC(t_4662, "p", ref _ic4672[2216]), "style", ref _ic4672[2217]), "display", ((V)("")), ref _ic4672[2218]);
}
d_4669 = (InvokeC(e_4664, "getAttribute", ref _mc4673[490], ((V)("d"))) is var _t4678 && Truthy(_t4678) ? _t4678 : ((V)("")));
if (!SEq(GetC(t_4662, "d", ref _ic4672[2219]), d_4669)) {
SetC(t_4662, "d", d_4669, ref _ic4672[2220]);
InvokeC(GetC(t_4662, "p", ref _ic4672[2221]), "setAttribute", ref _mc4673[491], ((V)("d")), d_4669);
}
w_4670 = H400(ToNum(Add(sw_4666, ((V)(((2D * ToNum(lw_4605)) / ToNum(GetC(t_4662, "sc", ref _ic4672[2222]))))))));
if (!SEqN(GetC(t_4662, "w", ref _ic4672[2223]), w_4670)) {
SetC(t_4662, "w", ((V)(w_4670)), ref _ic4672[2224]);
InvokeC(GetC(t_4662, "p", ref _ic4672[2225]), "setAttribute", ref _mc4673[492], ((V)("stroke-width")), ((V)(w_4670)));
}
if (!SEq(GetC(t_4662, "o", ref _ic4672[2226]), op_4667)) {
SetC(t_4662, "o", op_4667, ref _ic4672[2227]);
if (op_4667.IsNullish) {
InvokeC(GetC(t_4662, "p", ref _ic4672[2228]), "removeAttribute", ref _mc4673[493], ((V)("opacity")));
} else {
InvokeC(GetC(t_4662, "p", ref _ic4672[2229]), "setAttribute", ref _mc4673[494], ((V)("opacity")), op_4667);
}
}
tr_4671 = InvokeC(e_4664, "getAttribute", ref _mc4673[495], ((V)("transform")));
if (!SEq(GetC(t_4662, "tr", ref _ic4672[2230]), tr_4671)) {
SetC(t_4662, "tr", tr_4671, ref _ic4672[2231]);
if (tr_4671.IsNullish) {
InvokeC(GetC(t_4662, "p", ref _ic4672[2232]), "removeAttribute", ref _mc4673[496], ((V)("transform")));
} else {
InvokeC(GetC(t_4662, "p", ref _ic4672[2233]), "setAttribute", ref _mc4673[497], ((V)("transform")), tr_4671);
}
}
return default;
}, 1, "", true));
if (Truthy(((GetC(I_4603, "olLate", ref _ic4606[2235]) is var _t4680 && !Truthy(_t4680) ? _t4680 : GetLen(GetC(I_4603, "olLate", ref _ic4606[2236]))) is var _t4681 && !Truthy(_t4681) ? _t4681 : (((IncM(I_4603, "olN", 1D, true) % 20D) == 0D) ? V.True : V.False)))) {
V root_4682 = default;
V seen_4683 = default;
root_4682 = (GetC(I_4603, "root", ref _ic4606[2237]) is var _t4684 && Truthy(_t4684) ? _t4684 : GetC(I_4603, "art", ref _ic4606[2238]));
seen_4683 = InvokeC(GetC(I_4603, "olLate", ref _ic4606[2245]), "some", ref _mc4631[499], Fn((V _arrowThis4692, int _argc4685, V e_4691, V _a4688, V _a4689, V _a4690, V[] _rest4686) => {
IC[] _ic4695 = _ic;
V a_4693 = default;
double op_4694 = 0;
if (!(Truthy(GetC(e_4691, "isConnected", ref _ic4695[2239])))) {
return (false ? V.True : V.False);
}
a_4693 = e_4691;
op_4694 = 1D;
while (Truthy(((a_4693 is var _t4696 && !Truthy(_t4696) ? _t4696 : (!SEq(a_4693, root_4682) ? V.True : V.False)) is var _t4697 && !Truthy(_t4697) ? _t4697 : (SEqN(GetC(a_4693, "nodeType", ref _ic4695[2240]), 1D) ? V.True : V.False)))) {
V s2_4698 = default;
s2_4698 = Call(GV("getComputedStyle", ref _ic4695[2241]), V.Undef, a_4693);
if (SEqS(GetC(s2_4698, "display", ref _ic4695[2242]), "none")) {
return (false ? V.True : V.False);
}
op_4694 = (op_4694 * ToNum(GetC(s2_4698, "opacity", ref _ic4695[2243])));
a_4693 = GetC(a_4693, "parentNode", ref _ic4695[2244]);
}
return ((op_4694 >= 0.6) ? V.True : V.False);
return default;
}, 1, "", true));
if (Truthy(seen_4683)) {
V r_4699 = default;
r_4699 = Call(outlineEls_92, V.Undef, I_4603);
if (Truthy(r_4699)) {
V have_4700 = default;
V tb_4701 = default;
have_4700 = New(GV("Set", ref _ic4606[2248]), InvokeC(GetC(I_4603, "olEls", ref _ic4606[2247]), "map", ref _mc4631[500], Fn((V _arrowThis4709, int _argc4702, V o_4708, V _a4705, V _a4706, V _a4707, V[] _rest4703) => {
IC[] _ic4710 = _ic;
return GetC(o_4708, "e", ref _ic4710[2246]);
}, 1, "", true)));
tb_4701 = New(GV("Set", ref _ic4606[2251]), InvokeC((GetC(I_4603, "olTubes", ref _ic4606[2250]) is var _t4720 && Truthy(_t4720) ? _t4720 : Arr()), "map", ref _mc4631[501], Fn((V _arrowThis4718, int _argc4711, V t_4717, V _a4714, V _a4715, V _a4716, V[] _rest4712) => {
IC[] _ic4719 = _ic;
return GetC(t_4717, "e", ref _ic4719[2249]);
}, 1, "", true)));
InvokeC(GetC(r_4699, "out", ref _ic4606[2254]), "forEach", ref _mc4631[504], Fn((V _arrowThis4728, int _argc4721, V o_4727, V _a4724, V _a4725, V _a4726, V[] _rest4722) => {
MC[] _mc4730 = _mc;
IC[] _ic4729 = _ic;
if (!(Truthy(InvokeC(have_4700, "has", ref _mc4730[502], GetC(o_4727, "e", ref _ic4729[2252]))))) {
PushC(GetC(I_4603, "olEls", ref _ic4729[2253]), ref _mc4730[503], o_4727);
}
return default;
}, 1, "", true));
InvokeC(GetC(r_4699, "tubes", ref _ic4606[2257]), "forEach", ref _mc4631[507], Fn((V _arrowThis4738, int _argc4731, V t_4737, V _a4734, V _a4735, V _a4736, V[] _rest4732) => {
MC[] _mc4740 = _mc;
IC[] _ic4739 = _ic;
if (!(Truthy(InvokeC(tb_4701, "has", ref _mc4740[505], GetC(t_4737, "e", ref _ic4739[2255]))))) {
PushC(GetC(I_4603, "olTubes", ref _ic4739[2256]), ref _mc4740[506], t_4737);
}
return default;
}, 1, "", true));
SetC(I_4603, "olLate", InvokeC(GetC(I_4603, "olLate", ref _ic4606[2259]), "filter", ref _mc4631[509], Fn((V _arrowThis4748, int _argc4741, V e_4747, V _a4744, V _a4745, V _a4746, V[] _rest4742) => {
MC[] _mc4750 = _mc;
IC[] _ic4749 = _ic;
return (GeN(InvokeC(GetC(r_4699, "late", ref _ic4749[2258]), "indexOf", ref _mc4750[508], e_4747), 0D) ? V.True : V.False);
}, 1, "", true)), ref _ic4606[2260]);
Call(outline_94, V.Undef, I_4603);
}
}
}
return default;
}, 1, "outlineTick", false);
setLight_96 = Fn((V _self4751, int _argc4752, V I_4758, V L_4759, V _a4756, V _a4757, V[] _rest4753) => {
MC[] _mc4777 = _mc;
IC[] _ic4775 = _ic;
V svg_4760 = default;
V u_4761 = default;
V NS_4762 = default;
V df_4763 = default;
V mkL_4764 = default;
V T_4765 = default;
V tintOn_4766 = default;
V st_4767 = default;
V ac_4768 = default;
V rc_4769 = default;
V sh_4770 = default;
V mix_4771 = default;
V d_4772 = default;
V n_4773 = default;
V oc_4774 = default;
if (_self4751.IsNullish) _self4751 = GlobalV;
svg_4760 = (GetC(I_4758, "root", ref _ic4775[2261]) is var _t4776 && !Truthy(_t4776) ? _t4776 : GetC(GetC(I_4758, "root", ref _ic4775[2262]), "ownerSVGElement", ref _ic4775[2263]));
if (!(Truthy(svg_4760))) {
return default;
}
u_4761 = GetC(I_4758, "u", ref _ic4775[2264]);
NS_4762 = ((V)("http://www.w3.org/2000/svg"));
df_4763 = InvokeC(svg_4760, "querySelector", ref _mc4777[510], ((V)("defs")));
mkL_4764 = Fn((V _arrowThis4787, int _argc4778, V tag_4784, V at_4785, V par_4786, V _a4783, V[] _rest4779) => {
MC[] _mc4790 = _mc;
IC[] _ic4789 = _ic;
V e_4788 = default;
e_4788 = InvokeC(GV("document", ref _ic4789[2265]), "createElementNS", ref _mc4790[511], NS_4762, tag_4784);
InvokeC(Object_keys(at_4785), "forEach", ref _mc4790[513], Fn((V _arrowThis4798, int _argc4791, V k_4797, V _a4794, V _a4795, V _a4796, V[] _rest4792) => {
MC[] _mc4799 = _mc;
return InvokeC(e_4788, "setAttribute", ref _mc4799[512], k_4797, GetK(at_4785, k_4797));
}, 1, "", true));
if (Truthy(par_4786)) {
InvokeC(par_4786, "appendChild", ref _mc4790[514], e_4788);
}
return e_4788;
return default;
}, 3, "", true);
if (!(Truthy(GetC(I_4758, "lt", ref _ic4775[2266])))) {
V R_4800 = default;
V gm_4801 = default;
V tint_4802 = default;
V cast_4803 = default;
V part_4804 = default;
V E0_4805 = default;
V tailOL_4806 = default;
V wg0_4807 = default;
V whOL_4808 = default;
V WHISK_4809 = default;
if (!(Truthy(L_4759))) {
return default;
}
InvokeC(Object_keys(GetC(I_4758, "pg", ref _ic4775[2269])), "forEach", ref _mc4777[515], Fn((V _arrowThis4817, int _argc4810, V k_4816, V _a4813, V _a4814, V _a4815, V[] _rest4811) => {
IC[] _ic4818 = _ic;
SetC(GetK(GetC(I_4758, "pg", ref _ic4818[2267]), k_4816), "id", ((V)(JsStrBuf.Begin().S("pg").V(k_4816).V(u_4761).End())), ref _ic4818[2268]);
return default;
}, 1, "", true));
InvokeC(df_4763, "insertAdjacentHTML", ref _mc4777[518], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"lm").V(u_4761).S("\" maskUnits=\"userSpaceOnUse\" x=\"-12\" y=\"-25\" width=\"124\" height=\"128\" style=\"mask-type:alpha\">").V(InvokeC(InvokeC(Object_keys(GetC(I_4758, "pg", ref _ic4775[2270])), "map", ref _mc4777[516], Fn((V _arrowThis4826, int _argc4819, V k_4825, V _a4822, V _a4823, V _a4824, V[] _rest4820) => {
return ((V)(JsStrBuf.Begin().S("<use href=\"#pg").V(k_4825).V(u_4761).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc4777[517], ((V)("")))).S("</mask>").S("<linearGradient id=\"la").V(u_4761).S("\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" x2=\"0\"><stop offset=\"0\"/><stop offset=\"1\"/></linearGradient>").S("<radialGradient id=\"lhg").V(u_4761).S("\" r=\"0.42\"><stop offset=\"0\"/><stop offset=\"1\"/></radialGradient>").S("<radialGradient id=\"lc").V(u_4761).S("\"><stop offset=\"0\" stop-opacity=\"1\"/><stop offset=\"0.45\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-opacity=\"0\"/></radialGradient>").End())));
R_4800 = Lit(ref _sh[39], _ln[39], ((V)((-12D))), ((V)((-25D))), ((V)(124D)), ((V)(128D)));
gm_4801 = Call(mkL_4764, V.Undef, ((V)("g")), Lit(ref _sh[40], _ln[40], ((V)(JsStrBuf.Begin().S("url(#lm").V(u_4761).S(")").End())), ((V)(1D))));
SetC(GetC(gm_4801, "style", ref _ic4775[2271]), "mixBlendMode", ((V)("multiply")), ref _ic4775[2272]);
tint_4802 = Call(mkL_4764, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[41], _ln[41], ((V)("#ffffff"))), R_4800), gm_4801);
Call(mkL_4764, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[42], _ln[42], ((V)(JsStrBuf.Begin().S("url(#la").V(u_4761).S(")").End()))), R_4800), gm_4801);
cast_4803 = Call(mkL_4764, V.Undef, ((V)("ellipse")), Lit(ref _sh[43], _ln[43], ((V)(JsStrBuf.Begin().S("url(#lc").V(u_4761).S(")").End())), ((V)(1D))));
InvokeC(GetC(GetC(I_4758, "shadow", ref _ic4775[2274]), "parentNode", ref _ic4775[2275]), "insertBefore", ref _mc4777[519], cast_4803, GetC(I_4758, "shadow", ref _ic4775[2273]));
part_4804 = NewObj(0).V;
InvokeC(LPARTS_74, "forEach", ref _mc4777[531], Fn((V _arrowThis4840, int _argc4827, V _a4829, V _a4830, V _a4831, V _a4832, V[] _rest4828) => {
MC[] _mc4847 = _mc;
IC[] _ic4846 = _ic;
V src_4841 = default;
V g_4842 = default;
V tube_4843 = default;
V P_4844 = default;
V mA_4845 = default;
V k_4835 = default;
V size_4837 = default;
V mode_4839 = default;
{ V _t4833 = ListOf(_a4829);
{ V _t4834 = GetIdx(_t4833, 0D);
k_4835 = _t4834; }
{ V _t4836 = GetIdx(_t4833, 1D);
size_4837 = _t4836; }
{ V _t4838 = GetIdx(_t4833, 2D);
mode_4839 = _t4838; }
}
src_4841 = Call(lightSrc_87, V.Undef, I_4758, k_4835);
if ((!(Truthy(src_4841)) || !(Truthy(GetK(GetC(I_4758, "pg", ref _ic4846[2276]), k_4835))))) {
return default;
}
g_4842 = Call(mkL_4764, V.Undef, ((V)("g")), Lit(ref _sh[44], _ln[44], ((V)("none")), ((V)(1D))));
tube_4843 = (SEqS(mode_4839, "tube") ? V.True : V.False);
if (Truthy(tube_4843)) {
InvokeC(df_4763, "insertAdjacentHTML", ref _mc4847[520], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"ltc").V(k_4835).V(u_4761).S("\" clipPathUnits=\"userSpaceOnUse\"><path clip-rule=\"evenodd\"/></clipPath>").End())));
} else {
InvokeC(df_4763, "insertAdjacentHTML", ref _mc4847[521], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"lsg").V(k_4835).V(u_4761).S("\" r=\"0.78\"><stop offset=\"0.42\"/><stop offset=\"0.72\"/><stop offset=\"0.9\"/><stop offset=\"1\"/></radialGradient>").End())));
}
P_4844 = Lit(ref _sh[48], _ln[48], k_4835, size_4837, src_4841, g_4842, tube_4843, Arr(), Call(rgbOf_81, V.Undef, src_4841), (Truthy(tube_4843) ? V.Null : InvokeC(df_4763, "querySelector", ref _mc4847[522], ((V)(JsStrBuf.Begin().S("#lsg").V(k_4835).V(u_4761).End())))), Call(mkL_4764, V.Undef, ((V)("path")), (Truthy(tube_4843) ? Lit(ref _sh[45], _ln[45], ((V)(JsStrBuf.Begin().S("url(#ltc").V(k_4835).V(u_4761).S(")").End()))) : Lit(ref _sh[46], _ln[46], ((V)(JsStrBuf.Begin().S("url(#lsg").V(k_4835).V(u_4761).S(")").End())))), g_4842), (Truthy(tube_4843) ? V.Null : Call(mkL_4764, V.Undef, ((V)("path")), Lit(ref _sh[47], _ln[47], ((V)(JsStrBuf.Begin().S("url(#lhg").V(u_4761).S(")").End()))), g_4842)), (Truthy(tube_4843) ? InvokeC(df_4763, "querySelector", ref _mc4847[523], ((V)(JsStrBuf.Begin().S("#ltc").V(k_4835).V(u_4761).S(" path").End()))) : V.Null));
InvokeC((GetK(LOCC_75, k_4835) is var _t4864 && Truthy(_t4864) ? _t4864 : Arr()), "forEach", ref _mc4847[527], Fn((V _arrowThis4859, int _argc4848, V _a4850, V _a4851, V _a4852, V _a4853, V[] _rest4849) => {
MC[] _mc4862 = _mc;
IC[] _ic4863 = _ic;
V os_4860 = default;
V id_4861 = default;
V o_4856 = default;
V w_4858 = default;
{ V _t4854 = ListOf(_a4850);
{ V _t4855 = GetIdx(_t4854, 0D);
o_4856 = _t4855; }
{ V _t4857 = GetIdx(_t4854, 1D);
w_4858 = _t4857; }
}
os_4860 = Call(lightSrc_87, V.Undef, I_4758, o_4856);
if (!(Truthy(os_4860))) {
return default;
}
id_4861 = ((V)(JsStrBuf.Begin().S("lo").V(k_4835).V(o_4856).V(u_4761).End()));
InvokeC(df_4763, "insertAdjacentHTML", ref _mc4862[524], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"").V(id_4861).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
PushC(GetC(P_4844, "occ", ref _ic4863[2277]), ref _mc4862[526], Lit(ref _sh[50], _ln[50], o_4856, w_4858, os_4860, InvokeC(df_4763, "querySelector", ref _mc4862[525], ((V)(JsStrBuf.Begin().S("#").V(id_4861).S(" path").End()))), Call(mkL_4764, V.Undef, ((V)("path")), Lit(ref _sh[49], _ln[49], ((V)(JsStrBuf.Begin().S("url(#").V(id_4861).S(")").End()))), g_4842)));
return default;
}, 1, "", true));
mA_4845 = InvokeC(GetK(GetC(I_4758, "pg", ref _ic4846[2278]), k_4835), "getAttribute", ref _mc4847[528], ((V)("mask")));
if (Truthy(mA_4845)) {
InvokeC(g_4842, "setAttribute", ref _mc4847[529], ((V)("mask")), mA_4845);
}
SetK(part_4804, k_4835, P_4844);
InvokeC(GetK(GetC(I_4758, "pg", ref _ic4846[2279]), k_4835), "after", ref _mc4847[530], g_4842);
return default;
}, 1, "", true));
E0_4805 = (GetC(I_4758, "E", ref _ic4775[2280]) is var _t4865 && Truthy(_t4865) ? _t4865 : NewObj(0).V);
tailOL_4806 = V.Null;
if (Truthy(((GetC(E0_4805, "tail", ref _ic4775[2281]) is var _t4866 && !Truthy(_t4866) ? _t4866 : (!(Truthy(GetC(E0_4805, "tailF", ref _ic4775[2282]))) ? V.True : V.False)) is var _t4867 && !Truthy(_t4867) ? _t4867 : (!(Truthy(GetC(part_4804, "tail", ref _ic4775[2283]))) ? V.True : V.False)))) {
V g_4868 = default;
V mp_4869 = default;
V tc_4870 = default;
InvokeC(df_4763, "insertAdjacentHTML", ref _mc4777[532], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"ltm").V(u_4761).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"none\" stroke=\"#fff\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path fill=\"none\" stroke=\"#000\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></mask>").End())));
g_4868 = Call(mkL_4764, V.Undef, ((V)("g")), Lit(ref _sh[51], _ln[51], ((V)("none")), ((V)(1D))));
mp_4869 = InvokeC(df_4763, "querySelectorAll", ref _mc4777[533], ((V)(JsStrBuf.Begin().S("#ltm").V(u_4761).S(" path").End())));
tc_4870 = Arr(((V)(200D)), ((V)(140D)), ((V)(100D)));
try {
tc_4870 = (Call(rgbP_80, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic4775[2286]), V.Undef, GetC(E0_4805, "tail", ref _ic4775[2285])), "stroke", ref _ic4775[2287])) is var _t4871 && Truthy(_t4871) ? _t4871 : tc_4870);
} catch (System.Exception _ex4872) {
V x_4873 = default;
x_4873 = Caught(_ex4872);

}
SetC(part_4804, "tail", Lit(ref _sh[53], _ln[53], ((V)("tail")), ((V)(16D)), GetC(E0_4805, "tail", ref _ic4775[2288]), g_4868, Arr(), (true ? V.True : V.False), tc_4870, Call(mkL_4764, V.Undef, ((V)("path")), Lit(ref _sh[52], _ln[52], ((V)("none")), ((V)("round")), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#ltm").V(u_4761).S(")").End()))), g_4868), GetI(mp_4869, 0), GetI(mp_4869, 1)), ref _ic4775[2289]);
InvokeC(GetC(GetC(I_4758, "pg", ref _ic4775[2290]), "tail", ref _ic4775[2291]), "after", ref _mc4777[534], g_4868);
}
wg0_4807 = ((GetC(E0_4805, "wh", ref _ic4775[2292]) is var _t4874 && !Truthy(_t4874) ? _t4874 : GetI(GetC(E0_4805, "wh", ref _ic4775[2293]), 0)) is var _t4875 && !Truthy(_t4875) ? _t4875 : GetC(GetI(GetC(E0_4805, "wh", ref _ic4775[2294]), 0), "parentNode", ref _ic4775[2295]));
whOL_4808 = V.Null;
WHISK_4809 = (false ? V.True : V.False);
if (Truthy(((WHISK_4809 is var _t4876 && !Truthy(_t4876) ? _t4876 : wg0_4807) is var _t4878 && !Truthy(_t4878) ? _t4878 : (!SEqS((InvokeC(wg0_4807, "getAttribute", ref _mc4777[535], ((V)("stroke"))) is var _t4877 && Truthy(_t4877) ? _t4877 : ((V)("none"))), "none") ? V.True : V.False)))) {
V g_4879 = default;
g_4879 = Call(mkL_4764, V.Undef, ((V)("g")), Lit(ref _sh[54], _ln[54], ((V)("none")), ((V)("round")), ((V)("round")), ((V)("none")), ((V)(1D))));
InvokeC(wg0_4807, "before", ref _mc4777[536], g_4879);
whOL_4808 = Lit(ref _sh[55], _ln[55], g_4879, wg0_4807, InvokeC(wg0_4807, "getAttribute", ref _mc4777[537], ((V)("stroke"))), (((V)(ToNum(InvokeC(wg0_4807, "getAttribute", ref _mc4777[538], ((V)("stroke-width")))))) is var _t4880 && Truthy(_t4880) ? _t4880 : ((V)(0.9))), InvokeC(GetC(E0_4805, "wh", ref _ic4775[2296]), "map", ref _mc4777[539], Fn((V _arrowThis4887, int _argc4881, V _a4883, V _a4884, V _a4885, V _a4886, V[] _rest4882) => {
return Call(mkL_4764, V.Undef, ((V)("path")), NewObj(0).V, g_4879);
}, 0, "", true)));
}
InvokeC(GetC(I_4758, "root", ref _ic4775[2297]), "appendChild", ref _mc4777[540], gm_4801);
SetC(I_4758, "lt", Lit(ref _sh[56], _ln[56], gm_4801, tint_4802, cast_4803, part_4804, tailOL_4806, whOL_4808, InvokeC(df_4763, "querySelector", ref _mc4777[541], ((V)(JsStrBuf.Begin().S("#la").V(u_4761).End()))), InvokeC(df_4763, "querySelector", ref _mc4777[542], ((V)(JsStrBuf.Begin().S("#lhg").V(u_4761).End())))), ref _ic4775[2298]);
}
T_4765 = GetC(I_4758, "lt", ref _ic4775[2299]);
SetC(T_4765, "L", (L_4759 is var _t4888 && Truthy(_t4888) ? _t4888 : V.Null), ref _ic4775[2300]);
InvokeC(InvokeC(Arr(GetC(T_4765, "cast", ref _ic4775[2305])), "concat", ref _mc4777[544], InvokeC(Object_values(GetC(T_4765, "part", ref _ic4775[2304])), "map", ref _mc4777[543], Fn((V _arrowThis4905, int _argc4898, V P_4904, V _a4901, V _a4902, V _a4903, V[] _rest4899) => {
IC[] _ic4906 = _ic;
return GetC(P_4904, "g", ref _ic4906[2303]);
}, 1, "", true))), "forEach", ref _mc4777[545], Fn((V _arrowThis4896, int _argc4889, V e_4895, V _a4892, V _a4893, V _a4894, V[] _rest4890) => {
IC[] _ic4897 = _ic;
SetC(GetC(e_4895, "style", ref _ic4897[2301]), "display", ((V)((Truthy(L_4759) ? "" : "none"))), ref _ic4897[2302]);
return default;
}, 1, "", true));
InvokeC(GetC(I_4758, "shadow", ref _ic4775[2308]), "setAttribute", ref _mc4777[546], ((V)("fill")), (Truthy((L_4759 is var _t4907 && !Truthy(_t4907) ? _t4907 : GetC(L_4759, "castC", ref _ic4775[2307]))) ? GetC(L_4759, "castC", ref _ic4775[2306]) : ((V)("#6a1b9a"))));
if (!(Truthy(L_4759))) {
SetC(GetC(GetC(T_4765, "gm", ref _ic4775[2309]), "style", ref _ic4775[2310]), "display", ((V)("none")), ref _ic4775[2311]);
if (Truthy(GetC(T_4765, "tailOL", ref _ic4775[2312]))) {
SetC(GetC(GetC(T_4765, "tailOL", ref _ic4775[2313]), "style", ref _ic4775[2314]), "display", ((V)("none")), ref _ic4775[2315]);
}
if (Truthy(GetC(T_4765, "whOL", ref _ic4775[2316]))) {
SetC(GetC(GetC(GetC(T_4765, "whOL", ref _ic4775[2317]), "g", ref _ic4775[2318]), "style", ref _ic4775[2319]), "display", ((V)("none")), ref _ic4775[2320]);
InvokeC(GetC(GetC(T_4765, "whOL", ref _ic4775[2323]), "wg", ref _ic4775[2324]), "setAttribute", ref _mc4777[547], ((V)("stroke")), GetC(GetC(T_4765, "whOL", ref _ic4775[2321]), "c0", ref _ic4775[2322]));
}
return default;
}
tintOn_4766 = ((!(!(Truthy((GetC(L_4759, "tint", ref _ic4775[2325]) is var _t4908 && !Truthy(_t4908) ? _t4908 : (!(Truthy(InvokeC(NewRegExp(RX6, "^#f{6}$", "i"), "test", ref _mc4777[548], GetC(L_4759, "tint", ref _ic4775[2326])))) ? V.True : V.False))))) || GtN((GetC(L_4759, "ao", ref _ic4775[2327]) is var _t4909 && Truthy(_t4909) ? _t4909 : ((V)(0D))), 0D)) ? V.True : V.False);
SetC(GetC(GetC(T_4765, "gm", ref _ic4775[2328]), "style", ref _ic4775[2329]), "display", ((V)((Truthy(tintOn_4766) ? "" : "none"))), ref _ic4775[2330]);
st_4767 = Fn((V _arrowThis4918, int _argc4910, V g_4916, V cols_4917, V _a4914, V _a4915, V[] _rest4911) => {
MC[] _mc4930 = _mc;
IC[] _ic4929 = _ic;
return InvokeC(new ArrBuilder().Spread(GetC(g_4916, "children", ref _ic4929[2331])).V, "forEach", ref _mc4930[551], Fn((V _arrowThis4927, int _argc4919, V s_4925, V i_4926, V _a4923, V _a4924, V[] _rest4920) => {
MC[] _mc4928 = _mc;
InvokeC(s_4925, "setAttribute", ref _mc4928[549], ((V)("stop-color")), GetI(GetK(cols_4917, i_4926), 0));
InvokeC(s_4925, "setAttribute", ref _mc4928[550], ((V)("stop-opacity")), GetI(GetK(cols_4917, i_4926), 1));
return default;
}, 2, "", true));
}, 2, "", true);
ac_4768 = ((GetC(L_4759, "aoC", ref _ic4775[2332]) is var _t4931 && Truthy(_t4931) ? _t4931 : GetC(L_4759, "shC", ref _ic4775[2333])) is var _t4932 && Truthy(_t4932) ? _t4932 : ((V)("#5a2a48")));
rc_4769 = (GetC(L_4759, "rimC", ref _ic4775[2334]) is var _t4933 && Truthy(_t4933) ? _t4933 : ((V)("#fff3d2")));
sh_4770 = (GetC(L_4759, "sh", ref _ic4775[2336]).IsNullish ? ((V)(0.4)) : GetC(L_4759, "sh", ref _ic4775[2335]));
mix_4771 = (GetC(L_4759, "shMix", ref _ic4775[2338]).IsNullish ? ((V)(1D)) : GetC(L_4759, "shMix", ref _ic4775[2337]));
Call(st_4767, V.Undef, GetC(T_4765, "ga", ref _ic4775[2339]), Arr(Arr(ac_4768, ((V)(0D))), Arr(ac_4768, (GetC(L_4759, "ao", ref _ic4775[2340]) is var _t4934 && Truthy(_t4934) ? _t4934 : ((V)(0D))))));
InvokeC(GetC(T_4765, "tint", ref _ic4775[2342]), "setAttribute", ref _mc4777[552], ((V)("fill")), (GetC(L_4759, "tint", ref _ic4775[2341]) is var _t4935 && Truthy(_t4935) ? _t4935 : ((V)("#ffffff"))));
Call(st_4767, V.Undef, GetC(T_4765, "ghi", ref _ic4775[2343]), Arr(Arr(rc_4769, (GetC(L_4759, "rim", ref _ic4775[2344]) is var _t4936 && Truthy(_t4936) ? _t4936 : ((V)(0D)))), Arr(rc_4769, ((V)(0D)))));
InvokeC(new ArrBuilder().Spread(GetC(InvokeC(GetC(GetC(T_4765, "cast", ref _ic4775[2346]), "ownerSVGElement", ref _ic4775[2347]), "querySelector", ref _mc4777[554], ((V)(JsStrBuf.Begin().S("#lc").V(u_4761).End()))), "children", ref _ic4775[2348])).V, "forEach", ref _mc4777[555], Fn((V _arrowThis4944, int _argc4937, V s_4943, V _a4940, V _a4941, V _a4942, V[] _rest4938) => {
MC[] _mc4947 = _mc;
IC[] _ic4945 = _ic;
return InvokeC(s_4943, "setAttribute", ref _mc4947[553], ((V)("stop-color")), (GetC(L_4759, "castC", ref _ic4945[2345]) is var _t4946 && Truthy(_t4946) ? _t4946 : ((V)("#2a1a30"))));
}, 1, "", true));
d_4772 = (GetC(L_4759, "dir", ref _ic4775[2349]) is var _t4948 && Truthy(_t4948) ? _t4948 : Arr(((V)(0.7)), ((V)(0.6))));
n_4773 = (((V)(Hypot(ToNum(GetI(d_4772, 0)), ToNum(GetI(d_4772, 1))))) is var _t4949 && Truthy(_t4949) ? _t4949 : ((V)(1D)));
SetC(T_4765, "dx", ((V)((ToNum(GetI(d_4772, 0)) / ToNum(n_4773)))), ref _ic4775[2350]);
SetC(T_4765, "dy", ((V)((ToNum(GetI(d_4772, 1)) / ToNum(n_4773)))), ref _ic4775[2351]);
InvokeC(GetC(T_4765, "ghi", ref _ic4775[2353]), "setAttribute", ref _mc4777[556], ((V)("cx")), ((V)(H400((0.5 - (0.24 * ToNum(GetC(T_4765, "dx", ref _ic4775[2352]))))))));
InvokeC(GetC(T_4765, "ghi", ref _ic4775[2355]), "setAttribute", ref _mc4777[557], ((V)("cy")), ((V)(H400((0.42 - (0.24 * ToNum(GetC(T_4765, "dy", ref _ic4775[2354]))))))));
InvokeC(Object_values(GetC(T_4765, "part", ref _ic4775[2374])), "forEach", ref _mc4777[564], Fn((V _arrowThis4957, int _argc4950, V P_4956, V _a4953, V _a4954, V _a4955, V[] _rest4951) => {
MC[] _mc4960 = _mc;
IC[] _ic4959 = _ic;
V sc_4958 = default;
SetC(P_4956, "sc", (Truthy(GetC(L_4759, "shC", ref _ic4959[2359])) ? Call(mixHex_86, V.Undef, Call(shadeOf_85, V.Undef, GetC(P_4956, "col", ref _ic4959[2356])), GetC(L_4759, "shC", ref _ic4959[2357]), mix_4771) : Call(shadeOf_85, V.Undef, GetC(P_4956, "col", ref _ic4959[2358]))), ref _ic4959[2360]);
sc_4958 = GetC(P_4956, "sc", ref _ic4959[2361]);
if (Truthy(GetC(P_4956, "gs", ref _ic4959[2362]))) {
Call(st_4767, V.Undef, GetC(P_4956, "gs", ref _ic4959[2363]), Arr(Arr(sc_4958, ((V)(0D))), Arr(sc_4958, ((V)((ToNum(sh_4770) * 0.42)))), Arr(sc_4958, ((V)((ToNum(sh_4770) * 0.85)))), Arr(sc_4958, sh_4770)));
InvokeC(GetC(P_4956, "gs", ref _ic4959[2365]), "setAttribute", ref _mc4960[558], ((V)("cx")), ((V)(H400((0.5 - (0.2 * ToNum(GetC(T_4765, "dx", ref _ic4959[2364]))))))));
InvokeC(GetC(P_4956, "gs", ref _ic4959[2367]), "setAttribute", ref _mc4960[559], ((V)("cy")), ((V)(H400((0.5 - (0.2 * ToNum(GetC(T_4765, "dy", ref _ic4959[2366]))))))));
}
if (Truthy(GetC(P_4956, "tube", ref _ic4959[2368]))) {
InvokeC(GetC(P_4956, "sh", ref _ic4959[2369]), "setAttribute", ref _mc4960[560], ((V)("fill")), sc_4958);
InvokeC(GetC(P_4956, "sh", ref _ic4959[2370]), "setAttribute", ref _mc4960[561], ((V)("opacity")), ((V)(H400((ToNum(sh_4770) * 0.8)))));
}
if (Truthy(GetC(P_4956, "st", ref _ic4959[2371]))) {
InvokeC(GetC(P_4956, "sh", ref _ic4959[2372]), "setAttribute", ref _mc4960[562], ((V)("stroke")), sc_4958);
InvokeC(GetC(P_4956, "sh", ref _ic4959[2373]), "setAttribute", ref _mc4960[563], ((V)("opacity")), ((V)(H400((ToNum(sh_4770) * 0.8)))));
}
return default;
}, 1, "", true));
oc_4774 = (GetC(L_4759, "occ", ref _ic4775[2376]).IsNullish ? sh_4770 : GetC(L_4759, "occ", ref _ic4775[2375]));
InvokeC(Object_values(GetC(T_4765, "part", ref _ic4775[2382])), "forEach", ref _mc4777[568], Fn((V _arrowThis4968, int _argc4961, V P_4967, V _a4964, V _a4965, V _a4966, V[] _rest4962) => {
MC[] _mc4980 = _mc;
IC[] _ic4979 = _ic;
return InvokeC(GetC(P_4967, "occ", ref _ic4979[2381]), "forEach", ref _mc4980[567], Fn((V _arrowThis4976, int _argc4969, V O_4975, V _a4972, V _a4973, V _a4974, V[] _rest4970) => {
MC[] _mc4978 = _mc;
IC[] _ic4977 = _ic;
InvokeC(GetC(O_4975, "e", ref _ic4977[2378]), "setAttribute", ref _mc4978[565], ((V)("fill")), GetC(P_4967, "sc", ref _ic4977[2377]));
InvokeC(GetC(O_4975, "e", ref _ic4977[2380]), "setAttribute", ref _mc4978[566], ((V)("opacity")), ((V)(H400(Min(0.9, ((ToNum(oc_4774) * ToNum(GetC(O_4975, "w", ref _ic4977[2379]))) * 1.3))))));
return default;
}, 1, "", true));
}, 1, "", true));
SetC(T_4765, "lw", (GetC(L_4759, "line", ref _ic4775[2383]) is var _t4981 && Truthy(_t4981) ? _t4981 : ((V)(0D))), ref _ic4775[2384]);
SetC(T_4765, "dirty", ((V)(1D)), ref _ic4775[2385]);
if (Truthy(GetC(T_4765, "whOL", ref _ic4775[2386]))) {
V W_4982 = default;
W_4982 = GetC(T_4765, "whOL", ref _ic4775[2387]);
SetC(GetC(GetC(W_4982, "g", ref _ic4775[2389]), "style", ref _ic4775[2390]), "display", ((V)((Truthy(GetC(T_4765, "lw", ref _ic4775[2388])) ? "" : "none"))), ref _ic4775[2391]);
InvokeC(GetC(W_4982, "wg", ref _ic4775[2395]), "setAttribute", ref _mc4777[569], ((V)("stroke")), (Truthy(GetC(T_4765, "lw", ref _ic4775[2394])) ? Call(mixHex_86, V.Undef, GetC(W_4982, "c0", ref _ic4775[2392]), ((V)("#ffffff")), ((V)(0.5))) : GetC(W_4982, "c0", ref _ic4775[2393])));
InvokeC(GetC(W_4982, "g", ref _ic4775[2401]), "setAttribute", ref _mc4777[570], ((V)("stroke")), (GetC(L_4759, "lineC", ref _ic4775[2396]) is var _t4985 && Truthy(_t4985) ? _t4985 : Call(lineOf_84, V.Undef, Call(rgbOf_81, V.Undef, ((GetC(I_4758, "E", ref _ic4775[2397]) is var _t4983 && !Truthy(_t4983) ? _t4983 : GetC(GetC(I_4758, "E", ref _ic4775[2398]), "skull", ref _ic4775[2399])) is var _t4984 && Truthy(_t4984) ? _t4984 : GetC(I_4758, "root", ref _ic4775[2400]))))));
InvokeC(GetC(W_4982, "g", ref _ic4775[2404]), "setAttribute", ref _mc4777[571], ((V)("stroke-width")), ((V)(H400(ToNum(Add(GetC(W_4982, "w0", ref _ic4775[2402]), ((V)((2D * Min(0.32, (ToNum(GetC(T_4765, "lw", ref _ic4775[2403])) * 0.3)))))))))));
InvokeC(GetC(W_4982, "ps", ref _ic4775[2407]), "forEach", ref _mc4777[572], Fn((V _arrowThis4993, int _argc4986, V q_4992, V _a4989, V _a4990, V _a4991, V[] _rest4987) => {
IC[] _ic4994 = _ic;
SetC(q_4992, "_d", V.Null, ref _ic4994[2405]);
SetC(q_4992, "_o", V.Null, ref _ic4994[2406]);
return default;
}, 1, "", true));
}
return default;
}, 2, "setLight", false);
litTick_97 = Fn((V _self4995, int _argc4996, V I_5002, V P_5003, V G_5004, V sq_5005, V[] _rest4997) => {
MC[] _mc5079 = _mc;
IC[] _ic5015 = _ic;
V T_5007 = default;
V L_5008 = default;
V S_5009 = default;
V cx_5010 = default;
V dx_5011 = default;
V dy_5012 = default;
double len_5013 = 0;
double off_5014 = 0;
V gl_5006 = default;
if (_self4995.IsNullish) _self4995 = GlobalV;
gl_5006 = (_argc4996 > 4 ? _rest4997[0] : V.Undef);
T_5007 = GetC(I_5002, "lt", ref _ic5015[2408]);
L_5008 = (T_5007 is var _t5016 && !Truthy(_t5016) ? _t5016 : GetC(T_5007, "L", ref _ic5015[2409]));
if (!(Truthy(L_5008))) {
return default;
}
S_5009 = Fn((V _arrowThis5026, int _argc5017, V e_5023, V a_5024, V v_5025, V _a5022, V[] _rest5018) => {
MC[] _mc5027 = _mc;
return InvokeC(e_5023, "setAttribute", ref _mc5027[573], a_5024, ((V)(H400(ToNum(v_5025)))));
}, 3, "", true);
cx_5010 = Add(Add(((V)(50D)), GetC(P_5003, "x", ref _ic5015[2410])), ((V)((ToNum(GetC(P_5003, "lean", ref _ic5015[2411])) * 0.1))));
dx_5011 = GetC(T_5007, "dx", ref _ic5015[2412]);
dy_5012 = GetC(T_5007, "dy", ref _ic5015[2413]);
if (!SEqS(GetC(GetC(GetC(T_5007, "gm", ref _ic5015[2414]), "style", ref _ic5015[2415]), "display", ref _ic5015[2416]), "none")) {
Call(S_5009, V.Undef, GetC(T_5007, "ga", ref _ic5015[2417]), ((V)("y1")), ((V)(((ToNum(G_5004) - 19D) - (ToNum(gl_5006) * 0.6)))));
Call(S_5009, V.Undef, GetC(T_5007, "ga", ref _ic5015[2418]), ((V)("y2")), ((V)((ToNum(Add(G_5004, ((V)(1D)))) - (ToNum(gl_5006) * 0.6)))));
}
InvokeC(Object_values(GetC(T_5007, "part", ref _ic5015[2505])), "forEach", ref _mc5079[599], Fn((V _arrowThis5035, int _argc5028, V Q_5034, V _a5031, V _a5032, V _a5033, V[] _rest5029) => {
MC[] _mc5044 = _mc;
IC[] _ic5043 = _ic;
V dd_5036 = default;
V vis_5037 = default;
V O_5038 = default;
V po_5039 = default;
V so_5040 = default;
double op_5041 = 0;
V fr_5042 = default;
dd_5036 = (InvokeC(GetC(Q_5034, "src", ref _ic5043[2419]), "getAttribute", ref _mc5044[574], ((V)("d"))) is var _t5045 && Truthy(_t5045) ? _t5045 : ((V)("")));
vis_5037 = ((dd_5036 is var _t5046 && !Truthy(_t5046) ? _t5046 : (!SEqS(GetC(GetC(GetC(Q_5034, "src", ref _ic5043[2420]), "style", ref _ic5043[2421]), "display", ref _ic5043[2422]), "none") ? V.True : V.False)) is var _t5047 && !Truthy(_t5047) ? _t5047 : (!SEqS(InvokeC(GetC(Q_5034, "src", ref _ic5043[2423]), "getAttribute", ref _mc5044[575], ((V)("opacity"))), "0") ? V.True : V.False));
O_5038 = (Truthy((GetC(Q_5034, "st", ref _ic5043[2425]) is var _t5048 && !Truthy(_t5048) ? _t5048 : GetC(T_5007, "lw", ref _ic5043[2426]))) ? GetC(T_5007, "tailOL", ref _ic5043[2424]) : V.Null);
if (!(Truthy(vis_5037))) {
if (!SEqS(GetC(GetC(GetC(Q_5034, "g", ref _ic5043[2427]), "style", ref _ic5043[2428]), "display", ref _ic5043[2429]), "none")) {
SetC(GetC(GetC(Q_5034, "g", ref _ic5043[2430]), "style", ref _ic5043[2431]), "display", ((V)("none")), ref _ic5043[2432]);
}
if (Truthy(O_5038)) {
SetC(GetC(O_5038, "style", ref _ic5043[2433]), "display", ((V)("none")), ref _ic5043[2434]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(Q_5034, "g", ref _ic5043[2435]), "style", ref _ic5043[2436]), "display", ref _ic5043[2437]), "none")) {
SetC(GetC(GetC(Q_5034, "g", ref _ic5043[2438]), "style", ref _ic5043[2439]), "display", ((V)("")), ref _ic5043[2440]);
}
if (!SEq(GetC(GetC(Q_5034, "g", ref _ic5043[2441]), "previousSibling", ref _ic5043[2442]), GetK(GetC(I_5002, "pg", ref _ic5043[2443]), GetC(Q_5034, "k", ref _ic5043[2444])))) {
InvokeC(GetK(GetC(I_5002, "pg", ref _ic5043[2446]), GetC(Q_5034, "k", ref _ic5043[2447])), "after", ref _mc5044[576], GetC(Q_5034, "g", ref _ic5043[2445]));
}
po_5039 = InvokeC(GetK(GetC(I_5002, "pg", ref _ic5043[2448]), GetC(Q_5034, "k", ref _ic5043[2449])), "getAttribute", ref _mc5044[577], ((V)("opacity")));
so_5040 = InvokeC(GetC(Q_5034, "src", ref _ic5043[2450]), "getAttribute", ref _mc5044[578], ((V)("opacity")));
op_5041 = ((po_5039.IsNullish ? 1D : ToNum(po_5039)) * (so_5040.IsNullish ? 1D : ToNum(so_5040)));
InvokeC(GetC(Q_5034, "g", ref _ic5043[2451]), "setAttribute", ref _mc5044[579], ((V)("opacity")), ((V)(H400(op_5041))));
if (Truthy(GetC(Q_5034, "st", ref _ic5043[2452]))) {
V tw_5049 = default;
V key_5050 = default;
double sw_5051 = 0;
double w_5052 = 0;
if (Truthy(O_5038)) {
if (SEqS(GetC(GetC(O_5038, "style", ref _ic5043[2453]), "display", ref _ic5043[2454]), "none")) {
SetC(GetC(O_5038, "style", ref _ic5043[2455]), "display", ((V)("")), ref _ic5043[2456]);
}
if (!SEq(GetC(O_5038, "nextSibling", ref _ic5043[2457]), GetC(GetC(I_5002, "pg", ref _ic5043[2458]), "tail", ref _ic5043[2459]))) {
InvokeC(GetC(GetC(I_5002, "pg", ref _ic5043[2460]), "tail", ref _ic5043[2461]), "before", ref _mc5044[580], O_5038);
}
InvokeC(O_5038, "setAttribute", ref _mc5044[581], ((V)("opacity")), ((V)(H400(op_5041))));
}
tw_5049 = (((V)(ToNum(InvokeC(GetC(Q_5034, "src", ref _ic5043[2462]), "getAttribute", ref _mc5044[582], ((V)("stroke-width")))))) is var _t5053 && Truthy(_t5053) ? _t5053 : ((V)(7D)));
key_5050 = Add(Add(dd_5036, tw_5049), GetC(T_5007, "lw", ref _ic5043[2463]));
if ((SEq(GetC(Q_5034, "d", ref _ic5043[2464]), key_5050) && !(Truthy(GetC(T_5007, "dirty", ref _ic5043[2465]))))) {
return default;
}
SetC(Q_5034, "d", key_5050, ref _ic5043[2466]);
sw_5051 = H400(ToNum(tw_5049));
w_5052 = (ToNum(tw_5049) * 0.36);
InvokeC(Arr(GetC(Q_5034, "sh", ref _ic5043[2467]), GetC(Q_5034, "mw", ref _ic5043[2468]), GetC(Q_5034, "mb", ref _ic5043[2469])), "forEach", ref _mc5044[585], Fn((V _arrowThis5061, int _argc5054, V e_5060, V _a5057, V _a5058, V _a5059, V[] _rest5055) => {
MC[] _mc5062 = _mc;
InvokeC(e_5060, "setAttribute", ref _mc5062[583], ((V)("d")), dd_5036);
InvokeC(e_5060, "setAttribute", ref _mc5062[584], ((V)("stroke-width")), ((V)(sw_5051)));
return default;
}, 1, "", true));
InvokeC(GetC(Q_5034, "mb", ref _ic5043[2470]), "setAttribute", ref _mc5044[586], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H400(((-ToNum(dx_5011)) * w_5052))).S(" ").N(H400(((-ToNum(dy_5012)) * w_5052))).S(")").End())));
if (Truthy(O_5038)) {
InvokeC(O_5038, "setAttribute", ref _mc5044[587], ((V)("d")), dd_5036);
InvokeC(O_5038, "setAttribute", ref _mc5044[588], ((V)("stroke-width")), ((V)(H400(ToNum(Add(tw_5049, ((V)((2D * ToNum(GetC(T_5007, "lw", ref _ic5043[2471])))))))))));
}
return default;
}
if (Truthy(((!SEq(GetC(Q_5034, "d", ref _ic5043[2472]), dd_5036) ? V.True : V.False) is var _t5063 && Truthy(_t5063) ? _t5063 : GetC(T_5007, "dirty", ref _ic5043[2473])))) {
SetC(Q_5034, "d", dd_5036, ref _ic5043[2474]);
InvokeC(GetC(Q_5034, "sh", ref _ic5043[2475]), "setAttribute", ref _mc5044[589], ((V)("d")), dd_5036);
if (Truthy(GetC(Q_5034, "hi", ref _ic5043[2476]))) {
InvokeC(GetC(Q_5034, "hi", ref _ic5043[2477]), "setAttribute", ref _mc5044[590], ((V)("d")), dd_5036);
}
if (Truthy(GetC(Q_5034, "tc", ref _ic5043[2478]))) {
double w_5064 = 0;
w_5064 = (ToNum(GetC(Q_5034, "size", ref _ic5043[2479])) * 0.22);
InvokeC(GetC(Q_5034, "tc", ref _ic5043[2480]), "setAttribute", ref _mc5044[591], ((V)("d")), Add(LRECT_76, dd_5036));
InvokeC(GetC(Q_5034, "tc", ref _ic5043[2481]), "setAttribute", ref _mc5044[592], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H400(((-ToNum(dx_5011)) * w_5064))).S(" ").N(H400(((-ToNum(dy_5012)) * w_5064))).S(")").End())));
}
}
fr_5042 = ((SEqS(GetI(GetC(Q_5034, "k", ref _ic5043[2482]), 0), "f") && !(!(NumTruthy(((double)(ToInt32(ToNum(InvokeC(GetC(GetC(I_5002, "pg", ref _ic5043[2485]), "body", ref _ic5043[2486]), "compareDocumentPosition", ref _mc5044[593], GetK(GetC(I_5002, "pg", ref _ic5043[2483]), GetC(Q_5034, "k", ref _ic5043[2484]))))) & ToInt32(4D))))))) ? V.True : V.False);
InvokeC(GetC(Q_5034, "occ", ref _ic5043[2504]), "forEach", ref _mc5044[598], Fn((V _arrowThis5072, int _argc5065, V O_5071, V _a5068, V _a5069, V _a5070, V[] _rest5066) => {
MC[] _mc5077 = _mc;
IC[] _ic5075 = _ic;
V od_5073 = default;
double k_5074 = 0;
if (SEqS(GetC(O_5071, "o", ref _ic5075[2487]), "body")) {
V dp_5076 = default;
dp_5076 = ((V)((Truthy(fr_5042) ? "none" : "")));
if (!SEq(GetC(GetC(GetC(O_5071, "e", ref _ic5075[2488]), "style", ref _ic5075[2489]), "display", ref _ic5075[2490]), dp_5076)) {
SetC(GetC(GetC(O_5071, "e", ref _ic5075[2491]), "style", ref _ic5075[2492]), "display", dp_5076, ref _ic5075[2493]);
}
}
od_5073 = (InvokeC(GetC(O_5071, "src", ref _ic5075[2494]), "getAttribute", ref _mc5077[594], ((V)("d"))) is var _t5078 && Truthy(_t5078) ? _t5078 : ((V)("")));
if (((SEq(GetC(O_5071, "d", ref _ic5075[2495]), od_5073) && SEq(GetC(O_5071, "dd", ref _ic5075[2496]), dd_5036)) && !(Truthy(GetC(T_5007, "dirty", ref _ic5075[2497]))))) {
return default;
}
SetC(O_5071, "d", od_5073, ref _ic5075[2498]);
SetC(O_5071, "dd", dd_5036, ref _ic5075[2499]);
InvokeC(GetC(O_5071, "e", ref _ic5075[2500]), "setAttribute", ref _mc5077[595], ((V)("d")), dd_5036);
InvokeC(GetC(O_5071, "c", ref _ic5075[2501]), "setAttribute", ref _mc5077[596], ((V)("d")), od_5073);
k_5074 = (SEqS(GetC(O_5071, "o", ref _ic5075[2502]), "body") ? 1.6 : 1D);
InvokeC(GetC(O_5071, "c", ref _ic5075[2503]), "setAttribute", ref _mc5077[597], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H400(((ToNum(dx_5011) * 2.2) * k_5074))).S(" ").N(H400(((2.6 + (Max(0D, ToNum(dy_5012)) * 1.8)) * k_5074))).S(")").End())));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
SetC(T_5007, "dirty", ((V)(0D)), ref _ic5015[2506]);
if (Truthy((GetC(T_5007, "whOL", ref _ic5015[2507]) is var _t5080 && !Truthy(_t5080) ? _t5080 : GetC(T_5007, "lw", ref _ic5015[2508])))) {
InvokeC(GetC(GetC(I_5002, "E", ref _ic5015[2515]), "wh", ref _ic5015[2516]), "forEach", ref _mc5079[604], Fn((V _arrowThis5089, int _argc5081, V w_5087, V i_5088, V _a5085, V _a5086, V[] _rest5082) => {
MC[] _mc5094 = _mc;
IC[] _ic5093 = _ic;
V q_5090 = default;
V d_5091 = default;
V o_5092 = default;
q_5090 = GetK(GetC(GetC(T_5007, "whOL", ref _ic5093[2509]), "ps", ref _ic5093[2510]), i_5088);
if (!(Truthy(q_5090))) {
return default;
}
d_5091 = (InvokeC(w_5087, "getAttribute", ref _mc5094[600], ((V)("d"))) is var _t5095 && Truthy(_t5095) ? _t5095 : ((V)("")));
o_5092 = InvokeC(w_5087, "getAttribute", ref _mc5094[601], ((V)("opacity")));
if (!SEq(GetC(q_5090, "_d", ref _ic5093[2511]), d_5091)) {
SetC(q_5090, "_d", d_5091, ref _ic5093[2512]);
InvokeC(q_5090, "setAttribute", ref _mc5094[602], ((V)("d")), d_5091);
}
if (!SEq(GetC(q_5090, "_o", ref _ic5093[2513]), o_5092)) {
SetC(q_5090, "_o", o_5092, ref _ic5093[2514]);
if (!o_5092.IsNullish) {
InvokeC(q_5090, "setAttribute", ref _mc5094[603], ((V)("opacity")), ((V)(H400(Min(1D, (ToNum(o_5092) / 0.8))))));
}
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(I_5002, "faceW", ref _ic5015[2517]))) {
InvokeC((GetC(GetC(I_5002, "E", ref _ic5015[2530]), "eyes", ref _ic5015[2531]) is var _t5112 && Truthy(_t5112) ? _t5112 : Arr()), "forEach", ref _mc5079[611], Fn((V _arrowThis5103, int _argc5096, V o_5102, V _a5099, V _a5100, V _a5101, V[] _rest5097) => {
MC[] _mc5109 = _mc;
IC[] _ic5108 = _ic;
V ed_5104 = default;
V sw_5105 = default;
double w_5106 = 0;
V op_5107 = default;
if (!(Truthy(GetC(o_5102, "ring", ref _ic5108[2518])))) {
return default;
}
ed_5104 = (InvokeC(GetC(o_5102, "e", ref _ic5108[2519]), "getAttribute", ref _mc5109[605], ((V)("d"))) is var _t5110 && Truthy(_t5110) ? _t5110 : ((V)("")));
sw_5105 = (((V)(ToNum(InvokeC(GetC(o_5102, "e", ref _ic5108[2520]), "getAttribute", ref _mc5109[606], ((V)("stroke-width")))))) is var _t5111 && Truthy(_t5111) ? _t5111 : ((V)(0D)));
w_5106 = H400(ToNum(Add(sw_5105, ((V)((ToNum(GetC(I_5002, "faceW", ref _ic5108[2521])) * 1.7))))));
op_5107 = InvokeC(GetC(o_5102, "e", ref _ic5108[2522]), "getAttribute", ref _mc5109[607], ((V)("opacity")));
if (!SEq(GetC(o_5102, "ringD", ref _ic5108[2523]), ed_5104)) {
SetC(o_5102, "ringD", ed_5104, ref _ic5108[2524]);
InvokeC(GetC(o_5102, "ring", ref _ic5108[2525]), "setAttribute", ref _mc5109[608], ((V)("d")), ed_5104);
}
if (!SEqN(GetC(o_5102, "ringW", ref _ic5108[2526]), w_5106)) {
SetC(o_5102, "ringW", ((V)(w_5106)), ref _ic5108[2527]);
InvokeC(GetC(o_5102, "ring", ref _ic5108[2528]), "setAttribute", ref _mc5109[609], ((V)("stroke-width")), ((V)(w_5106)));
}
if (!op_5107.IsNullish) {
InvokeC(GetC(o_5102, "ring", ref _ic5108[2529]), "setAttribute", ref _mc5109[610], ((V)("opacity")), op_5107);
}
return default;
}, 1, "", true));
}
len_5013 = (ToNum((GetC(L_5008, "castLen", ref _ic5015[2532]) is var _t5113 && Truthy(_t5113) ? _t5113 : ((V)(16D)))) * (1D - Min(1D, (ToNum(gl_5006) / 60D))));
off_5014 = ((ToNum(dx_5011) * len_5013) * 0.55);
Call(S_5009, V.Undef, GetC(T_5007, "cast", ref _ic5015[2533]), ((V)("cx")), Add(cx_5010, ((V)(off_5014))));
Call(S_5009, V.Undef, GetC(T_5007, "cast", ref _ic5015[2534]), ((V)("cy")), Add(Add(G_5004, ((V)(0.8))), ((V)((System.Math.Abs(ToNum(dy_5012)) * 0.6)))));
Call(S_5009, V.Undef, GetC(T_5007, "cast", ref _ic5015[2535]), ((V)("rx")), ((V)(((27D * (1D + (ToNum(sq_5005) * 0.45))) + (System.Math.Abs(off_5014) * 0.8)))));
Call(S_5009, V.Undef, GetC(T_5007, "cast", ref _ic5015[2536]), ((V)("ry")), ((V)((6.2 * (1D - (ToNum(gl_5006) / 90D))))));
InvokeC(GetC(T_5007, "cast", ref _ic5015[2538]), "setAttribute", ref _mc5079[612], ((V)("opacity")), ((V)(H400((ToNum((GetC(L_5008, "cast", ref _ic5015[2537]) is var _t5114 && Truthy(_t5114) ? _t5114 : ((V)(0D)))) * Max(0D, (1D - (ToNum(gl_5006) / 45D))))))));
return default;
}, 5, "litTick", false);
mount_98 = Fn((V _self5115, int _argc5116, V host_5122, V key_5123, V opts_5124, V _a5121, V[] _rest5117) => {
MC[] _mc5139 = _mc;
IC[] _ic5134 = _ic;
V ak0_5125 = default;
V D_5126 = default;
V u_5127 = default;
V now_5128 = default;
V I_5129 = default;
V wrap_5130 = default;
V svg_5131 = default;
V loc_5132 = default;
V up_5133 = default;
if (_self5115.IsNullish) _self5115 = GlobalV;
ak0_5125 = key_5123;
key_5123 = ((GetC(GV("window", ref _ic5134[2539]), "SQ_ALIAS", ref _ic5134[2540]) is var _t5135 && !Truthy(_t5135) ? _t5135 : GetK(GetC(GV("window", ref _ic5134[2541]), "SQ_ALIAS", ref _ic5134[2542]), key_5123)) is var _t5136 && Truthy(_t5136) ? _t5136 : key_5123);
opts_5124 = (opts_5124 is var _t5137 && Truthy(_t5137) ? _t5137 : NewObj(0).V);
D_5126 = (GetK(DEFS_37, key_5123) is var _t5138 && Truthy(_t5138) ? _t5138 : GetC(DEFS_37, "mittens", ref _ic5134[2543]));
u_5127 = ((V)(JsStrBuf.Begin().S("rv").N(++UID_71).End()));
now_5128 = InvokeC(GV("performance", ref _ic5134[2544]), "now", ref _mc5139[613]);
I_5129 = NewObj(33).Put("D", D_5126).Put("lookM", (!GetC(opts_5124, "look", ref _ic5134[2546]).IsNullish ? ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(GetC(opts_5124, "look", ref _ic5134[2545]))) | ToInt32(0D))))))) : V.Null)).Put("onState", GetC(opts_5124, "onState", ref _ic5134[2547])).Put("cur", Lit(ref _sh[57], _ln[57], ((V)("idle")), now_5128)).Put("prev", V.Null).Put("shots", Arr()).Put("press", (false ? V.True : V.False)).Put("spinOff", ((V)(0D))).Put("ptr", V.Null).Put("gl", Arr(((V)(0D)), ((V)(0D)))).Put("glAt", Add(now_5128, ((V)(1200D)))).Put("blinkT", ((V)((-1000000000D)))).Put("blinkAt", Add(now_5128, ((V)(1500D)))).Put("dbl", (false ? V.True : V.False)).Put("hs", ((V)(0D))).Put("lastSpin", V.Null).Put("queue", Arr()).Put("ctr", NewObj(0).V).Put("ctT", NewObj(0).V).Put("emL", NewObj(0).V).Put("parts", Arr()).Put("fidgets", (!SEq(GetC(opts_5124, "fidgets", ref _ic5134[2548]), (false ? V.True : V.False)) ? V.True : V.False)).Put("ak", ak0_5125).Put("flw", New(Fol_20, ((V)(1D)), ((V)(8D)))).Put("fex", New(Fol_20, ((V)(0D)), ((V)(22D)))).Put("fey", New(Fol_20, ((V)(0D)), ((V)(22D)))).Put("fhx", New(Fol_20, ((V)(0D)), ((V)(6.5)))).Put("fhy", New(Fol_20, ((V)(0D)), ((V)(6.5)))).Put("fp", New(Fol_20, ((V)(0D)), ((V)(14D)))).Put("fs", New(Fol_20, ((V)(0D)), ((V)(18D)), ((V)(0.55)))).Put("fx", New(Fol_20, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fl", New(Fol_20, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fsp", New(Fol_20, ((V)(0D)), ((V)(7D)), ((V)(0.7)))).V;
wrap_5130 = InvokeC(GV("document", ref _ic5134[2549]), "createElement", ref _mc5139[614], ((V)("div")));
SetC(GetC(wrap_5130, "style", ref _ic5134[2550]), "cssText", ((V)("position:relative;width:100%;height:100%;touch-action:none;cursor:pointer;user-select:none;-webkit-user-select:none;will-change:opacity;")), ref _ic5134[2551]);
SetC(host_5122, "innerHTML", ((V)("")), ref _ic5134[2552]);
InvokeC(host_5122, "appendChild", ref _mc5139[615], wrap_5130);
svg_5131 = Call(mk_35, V.Undef, ((V)("svg")), Lit(ref _sh[58], _ln[58], ((V)("0 0 100 100")), ((V)("100%")), ((V)("100%"))));
SetC(GetC(svg_5131, "style", ref _ic5134[2553]), "cssText", ((V)("position:absolute;inset:0;overflow:visible;pointer-events:none;")), ref _ic5134[2554]);
InvokeC(wrap_5130, "appendChild", ref _mc5139[616], svg_5131);
if (Truthy(((!(Truthy(GetK(DEFS_37, key_5123))) ? V.True : V.False) is var _t5140 && !Truthy(_t5140) ? _t5140 : GetC(GV("window", ref _ic5134[2555]), "RiveGeneric", ref _ic5134[2556])))) {
SetC(I_5129, "generic", (true ? V.True : V.False), ref _ic5134[2557]);
SetC(I_5129, "key", key_5123, ref _ic5134[2558]);
SetC(I_5129, "u", u_5127, ref _ic5134[2559]);
InvokeC(GetC(GV("window", ref _ic5134[2560]), "RiveGeneric", ref _ic5134[2561]), "build", ref _mc5139[617], I_5129, svg_5131, key_5123, Lit(ref _sh[59], _ln[59], mk_35, ellS_22, ellS1_24, ellAx1_33, toD_27, parsePath_21, ellAx_32, smoothD_28, SM_16, clamp_13, lerp_15, r2_14, ((V)(D2R_11)), ((V)(TAU_12)), Fol_20, earSec_34, flat_29, hull_30, closedD_31));
} else {
V g_5141 = default;
V FUR_5142 = default;
V CF_5143 = default;
V pg_5144 = default;
V E_5145 = default;
V face_5146 = default;
V wg_5147 = default;
V t0_5148 = default;
V t1_5149 = default;
V t2_5150 = default;
V t3_5151 = default;
V cub_5152 = default;
SetC(I_5129, "key", key_5123, ref _ic5134[2562]);
g_5141 = GetC(GetC(D_5126, "c", ref _ic5134[2563]), "g", ref _ic5134[2564]);
SetC(Call(mk_35, V.Undef, ((V)("defs")), NewObj(0).V, svg_5131), "innerHTML", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"g").V(u_5127).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(g_5141, 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(g_5141, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(g_5141, 2)).S("\"/></radialGradient>").S((Truthy(GetC(GetC(D_5126, "c", ref _ic5134[2571]), "ge", ref _ic5134[2572])) ? JsStrBuf.Begin().S("<radialGradient id=\"ge").V(u_5127).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(GetC(GetC(D_5126, "c", ref _ic5134[2565]), "ge", ref _ic5134[2566]), 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(GetC(GetC(D_5126, "c", ref _ic5134[2567]), "ge", ref _ic5134[2568]), 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(GetC(GetC(D_5126, "c", ref _ic5134[2569]), "ge", ref _ic5134[2570]), 2)).S("\"/></radialGradient>").End() : "")).S("<radialGradient id=\"ey").V(u_5127).S("\" cx=\"35%\" cy=\"30%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#6b5470\"/><stop offset=\"1\" stop-color=\"#2a1a30\"/></radialGradient>").S("<filter id=\"ft").V(u_5127).S("\" x=\"-15%\" y=\"-15%\" width=\"130%\" height=\"130%\">").V(Call(fabricFx_9, V.Undef)).S("<feComposite in2=\"SourceGraphic\" operator=\"in\"/><feBlend in=\"SourceGraphic\" mode=\"multiply\"/></filter>").S("<clipPath id=\"fc").V(u_5127).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5139[618], Fn((V _arrowThis5160, int _argc5153, V i_5159, V _a5156, V _a5157, V _a5158, V[] _rest5154) => {
return ((V)(JsStrBuf.Begin().S("<clipPath id=\"fk").V(i_5159).V(u_5127).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ek").V(i_5159).V(u_5127).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End()));
}, 1, "", true)), "join", ref _mc5139[619], ((V)("")))).S("<clipPath id=\"ec0").V(u_5127).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ec1").V(u_5127).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())), ref _ic5134[2573]);
if (Truthy(((SEqS(key_5123, "mittens") ? V.True : V.False) is var _t5161 && !Truthy(_t5161) ? _t5161 : GetC(D_5126, "arms", ref _ic5134[2574])))) {
SetC(I_5129, "hkx", ((V)((System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_5126, "arms", ref _ic5134[2575]), 0), "e", ref _ic5134[2576]), 0)))) / 18D))), ref _ic5134[2577]);
}
if (Truthy((((((!SEqS(key_5123, "mittens") && !(Truthy(GetC(D_5126, "mittensFrame", ref _ic5134[2578])))) ? V.True : V.False) is var _t5162 && !Truthy(_t5162) ? _t5162 : GetC(D_5126, "mouth", ref _ic5134[2579])) is var _t5163 && !Truthy(_t5163) ? _t5163 : GetC(D_5126, "eyes", ref _ic5134[2580])) is var _t5164 && !Truthy(_t5164) ? _t5164 : GetC(D_5126, "arms", ref _ic5134[2581])))) {
double pawY_5165 = 0;
V pawX_5166 = default;
V MY_5167 = default;
V CY_5168 = default;
V pl_5169 = default;
double kx_5170 = 0;
double mxk_5171 = 0;
pawY_5165 = (ToNum(Add(GetI(GetC(GetI(GetC(D_5126, "arms", ref _ic5134[2582]), 0), "e", ref _ic5134[2583]), 1), GetI(GetC(GetI(GetC(D_5126, "arms", ref _ic5134[2584]), 1), "e", ref _ic5134[2585]), 1))) / 2D);
pawX_5166 = GetI(GetC(GetI(GetC(D_5126, "arms", ref _ic5134[2586]), 0), "e", ref _ic5134[2587]), 0);
MY_5167 = Arr(((V)(17D)), ((V)(47D)), ((V)(58D)), ((V)(76D)), ((V)(95.5)));
CY_5168 = InvokeC(Arr(GetC(D_5126, "top", ref _ic5134[2588]), GetI(GetI(GetC(D_5126, "eyes", ref _ic5134[2589]), 0), 1), GetI(GetC(D_5126, "mouth", ref _ic5134[2590]), 1), ((V)(pawY_5165)), GetC(D_5126, "G", ref _ic5134[2591])), "map", ref _mc5139[620], Fn((V _arrowThis5181, int _argc5172, V v_5178, V i_5179, V a2_5180, V _a5177, V[] _rest5173) => {
return (Truthy((i_5179 is var _t5182 && !Truthy(_t5182) ? _t5182 : (Le(v_5178, GetIdx(a2_5180, (ToNum(i_5179) - 1D))) ? V.True : V.False))) ? Add(GetIdx(a2_5180, (ToNum(i_5179) - 1D)), ((V)(1D))) : v_5178);
}, 3, "", true));
pl_5169 = Fn((V _arrowThis5192, int _argc5183, V A_5189, V B_5190, V v_5191, V _a5188, V[] _rest5184) => {
{
double i_5193 = 0;
i_5193 = 1D;
while (true) {
if (!(Lt(((V)(i_5193)), GetLen(A_5189)))) break;
if ((Le(v_5191, GetIdx(A_5189, i_5193)) || (i_5193 == (ToNum(GetLen(A_5189)) - 1D)))) {
return Add(GetIdx(B_5190, (i_5193 - 1D)), ((V)((((ToNum(v_5191) - ToNum(GetIdx(A_5189, (i_5193 - 1D)))) * (ToNum(GetIdx(B_5190, i_5193)) - ToNum(GetIdx(B_5190, (i_5193 - 1D))))) / (ToNum(GetIdx(A_5189, i_5193)) - ToNum(GetIdx(A_5189, (i_5193 - 1D))))))));
}
i_5193++;
}
}
return default;
}, 3, "", true);
kx_5170 = Max(0.5, (System.Math.Abs((50D - ToNum(pawX_5166))) / 18D));
mxk_5171 = ((System.Math.Abs((50D - ToNum(GetI(GetC(D_5126, "mouth", ref _ic5134[2592]), 0)))) < 1D) ? 1D : 1D);
SetC(I_5129, "mapHand", FnTup((V _arrowThis5203, int _argc5195, V inX_5201, V hy_5202, V _a5199, V _a5200, V[] _rest5196) => {
return new Tup(((V)((ToNum(inX_5201) * kx_5170))), ((V)((ToNum(Call(pl_5169, V.Undef, MY_5167, CY_5168, Add(((V)(76D)), hy_5202))) - pawY_5165))));
}, 2, "", true), ref _ic5134[2593]);
SetC(I_5129, "foodK", ((V)(Max(0.05, Min(1.5, ((pawY_5165 - ToNum(GetI(GetC(D_5126, "mouth", ref _ic5134[2594]), 1))) / 18D))))), ref _ic5134[2595]);
SetC(I_5129, "toM", FnTup((V _arrowThis5212, int _argc5204, V x_5210, V y_5211, V _a5208, V _a5209, V[] _rest5205) => {
IC[] _ic5213 = _ic;
return new Tup(((V)((50D + (((ToNum(x_5210) - ToNum(GetI(GetC(D_5126, "head", ref _ic5213[2596]), 0))) / ToNum(GetI(GetC(D_5126, "head", ref _ic5213[2597]), 2))) * 29D)))), Call(pl_5169, V.Undef, CY_5168, MY_5167, y_5211));
}, 2, "", true), ref _ic5134[2598]);
SetC(I_5129, "fromM", FnTup((V _arrowThis5222, int _argc5214, V x_5220, V y_5221, V _a5218, V _a5219, V[] _rest5215) => {
IC[] _ic5223 = _ic;
return new Tup(Add(GetI(GetC(D_5126, "head", ref _ic5223[2599]), 0), ((V)((((ToNum(x_5220) - 50D) / 29D) * ToNum(GetI(GetC(D_5126, "head", ref _ic5223[2600]), 2)))))), Call(pl_5169, V.Undef, MY_5167, CY_5168, y_5221));
}, 2, "", true), ref _ic5134[2601]);
}
FUR_5142 = ((V)(JsStrBuf.Begin().S("url(#g").V(u_5127).S(")").End()));
CF_5143 = Fn((V _arrowThis5231, int _argc5224, V f_5230, V _a5227, V _a5228, V _a5229, V[] _rest5225) => {
MC[] _mc5232 = _mc;
return (Truthy(f_5230) ? InvokeC(((V)(ToStrS(f_5230))), "replace", ref _mc5232[621], NewRegExp(RX7, "url\\(#([^)]+)\\)", ""), ((V)(JsStrBuf.Begin().S("url(#$1").V(u_5127).S(")").End()))) : FUR_5142);
}, 1, "", true);
InvokeC(InvokeC(svg_5131, "querySelector", ref _mc5139[622], ((V)("defs"))), "insertAdjacentHTML", ref _mc5139[623], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"phz").V(u_5127).S("\"><stop offset=\"0\" stop-color=\"#cbcac7\" stop-opacity=\"0.85\"/><stop offset=\"0.5\" stop-color=\"#d3d2cf\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#d9d8d5\" stop-opacity=\"0\"/></radialGradient>").End())));
if (Truthy(GetC(D_5126, "grads", ref _ic5134[2602]))) {
InvokeC(InvokeC(svg_5131, "querySelector", ref _mc5139[628], ((V)("defs"))), "insertAdjacentHTML", ref _mc5139[629], ((V)("beforeend")), InvokeC(InvokeC(Object_keys(GetC(D_5126, "grads", ref _ic5134[2604])), "map", ref _mc5139[626], Fn((V _arrowThis5240, int _argc5233, V id_5239, V _a5236, V _a5237, V _a5238, V[] _rest5234) => {
MC[] _mc5254 = _mc;
IC[] _ic5253 = _ic;
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_5239).V(u_5127).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\">").V(InvokeC(InvokeC(GetK(GetC(D_5126, "grads", ref _ic5253[2603]), id_5239), "map", ref _mc5254[624], Fn((V _arrowThis5252, int _argc5241, V _a5243, V _a5244, V _a5245, V _a5246, V[] _rest5242) => {
V o_5249 = default;
V c_5251 = default;
{ V _t5247 = ListOf(_a5243);
{ V _t5248 = GetIdx(_t5247, 0D);
o_5249 = _t5248; }
{ V _t5250 = GetIdx(_t5247, 1D);
c_5251 = _t5250; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5249).S("\" stop-color=\"").V(c_5251).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5254[625], ((V)("")))).S("</radialGradient>").End()));
}, 1, "", true)), "join", ref _mc5139[627], ((V)(""))));
}
if (Truthy((GetC(D_5126, "mane", ref _ic5134[2605]) is var _t5255 && !Truthy(_t5255) ? _t5255 : GetC(GetC(D_5126, "mane", ref _ic5134[2606]), "hog", ref _ic5134[2607])))) {
V gs_5256 = default;
gs_5256 = ((GetC(D_5126, "grads", ref _ic5134[2608]) is var _t5258 && !Truthy(_t5258) ? _t5258 : GetK(GetC(D_5126, "grads", ref _ic5134[2609]), GetI((InvokeC(((V)(ToStrS(GetC(GetC(D_5126, "mane", ref _ic5134[2610]), "fill", ref _ic5134[2611])))), "match", ref _mc5139[630], NewRegExp(RX7, "url\\(#([^)]+)\\)", "")) is var _t5257 && Truthy(_t5257) ? _t5257 : Arr()), 1))) is var _t5259 && Truthy(_t5259) ? _t5259 : Arr(Arr(((V)("0")), ((V)("#a8794e"))), Arr(((V)("1")), ((V)("#5a3a22")))));
InvokeC(InvokeC(svg_5131, "querySelector", ref _mc5139[633], ((V)("defs"))), "insertAdjacentHTML", ref _mc5139[634], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"hg").V(u_5127).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"40\" cy=\"38\" r=\"58\">").V(InvokeC(InvokeC(gs_5256, "map", ref _mc5139[631], Fn((V _arrowThis5271, int _argc5260, V _a5262, V _a5263, V _a5264, V _a5265, V[] _rest5261) => {
V o_5268 = default;
V c_5270 = default;
{ V _t5266 = ListOf(_a5262);
{ V _t5267 = GetIdx(_t5266, 0D);
o_5268 = _t5267; }
{ V _t5269 = GetIdx(_t5266, 1D);
c_5270 = _t5269; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5268).S("\" stop-color=\"").V(c_5270).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5139[632], ((V)("")))).S("</radialGradient>").End())));
}
SetC(I_5129, "shadow", Call(mk_35, V.Undef, ((V)("ellipse")), Lit(ref _sh[60], _ln[60], ((V)("#6a1b9a")), ((V)(0.2))), svg_5131), ref _ic5134[2612]);
SetC(I_5129, "root", Call(mk_35, V.Undef, ((V)("g")), Lit(ref _sh[61], _ln[61], ((V)(JsStrBuf.Begin().S("url(#ft").V(u_5127).S(")").End()))), svg_5131), ref _ic5134[2613]);
SetC(I_5129, "pg", NewObj(0).V, ref _ic5134[2614]);
SetC(I_5129, "u", u_5127, ref _ic5134[2615]);
InvokeC(Arr(((V)("mane")), ((V)("tail")), ((V)("footL")), ((V)("footR")), ((V)("body")), ((V)("coatB")), ((V)("earL")), ((V)("earR")), ((V)("head")), ((V)("maneF")), ((V)("collar")), ((V)("pup")), ((V)("prop")), ((V)("armL")), ((V)("armR"))), "forEach", ref _mc5139[635], Fn((V _arrowThis5279, int _argc5272, V k_5278, V _a5275, V _a5276, V _a5277, V[] _rest5273) => {
IC[] _ic5280 = _ic;
return SetK(GetC(I_5129, "pg", ref _ic5280[2617]), k_5278, Call(mk_35, V.Undef, ((V)("g")), NewObj(0).V, GetC(I_5129, "root", ref _ic5280[2616])));
}, 1, "", true));
pg_5144 = GetC(I_5129, "pg", ref _ic5134[2618]);
E_5145 = SetC(I_5129, "E", NewObj(0).V, ref _ic5134[2619]);
if (Truthy((GetC(D_5126, "collar", ref _ic5134[2620]) is var _t5281 && !Truthy(_t5281) ? _t5281 : GetC(GetC(D_5126, "collar", ref _ic5134[2621]), "ring", ref _ic5134[2622])))) {
V g_5282 = default;
V Q0_5283 = default;
V gb_5284 = default;
g_5282 = GetC(pg_5144, "collar", ref _ic5134[2623]);
InvokeC(InvokeC(svg_5131, "querySelector", ref _mc5139[636], ((V)("defs"))), "insertAdjacentHTML", ref _mc5139[637], ((V)("beforeend")), ((V)(JsStrBuf.Begin().V(Call(Fn((V _arrowThis5294, int _argc5287, V M_5293, V _a5290, V _a5291, V _a5292, V[] _rest5288) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tg").V(u_5127).S("\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(M_5293, 0)).S("\"/><stop offset=\"0.45\" stop-color=\"").V(GetI(M_5293, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(M_5293, 2)).S("\"/></radialGradient>").End()));
}, 1, "", true), V.Undef, ((GetC(D_5126, "tag", ref _ic5134[2624]) is var _t5285 && !Truthy(_t5285) ? _t5285 : GetC(GetC(D_5126, "tag", ref _ic5134[2625]), "metal", ref _ic5134[2626])) is var _t5286 && Truthy(_t5286) ? _t5286 : Arr(((V)("#fff7c4")), ((V)("#ffd84a")), ((V)("#c9921c")))))).S("<linearGradient id=\"bg").V(u_5127).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0a8\"/><stop offset=\"1\" stop-color=\"#c9921c\"/></linearGradient>").S("<filter id=\"csb").V(u_5127).S("\" x=\"-20%\" y=\"-50%\" width=\"140%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.7\"/></filter>").End())));
SetC(E_5145, "cr", Lit(ref _sh[75], _ln[75], Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[62], _ln[62], ((V)("none")), ((V)("#6a3d14")), ((V)(1.7)), ((V)(0.22)), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#csb").V(u_5127).S(")").End()))), g_5282), Array_from(Lit(ref _sh[63], _ln[63], ((V)(48D))), Fn((V _arrowThis5301, int _argc5295, V _a5297, V _a5298, V _a5299, V _a5300, V[] _rest5296) => {
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[64], _ln[64], ((V)(0.3)), ((V)("round"))), g_5282);
}, 0, "", true)), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[65], _ln[65], ((V)("none")), GetC(GetC(GetC(D_5126, "collar", ref _ic5134[2627]), "ring", ref _ic5134[2628]), "light", ref _ic5134[2629]), ((V)(0.6)), ((V)("round")), ((V)(0.85))), g_5282), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[66], _ln[66], ((V)("none")), GetC(GetC(GetC(D_5126, "collar", ref _ic5134[2630]), "ring", ref _ic5134[2631]), "dark", ref _ic5134[2632]), ((V)(0.55)), ((V)("round")), ((V)(0.7))), g_5282), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[67], _ln[67], ((V)("none")), (GetC(GetC(GetC(D_5126, "collar", ref _ic5134[2633]), "ring", ref _ic5134[2634]), "stitch", ref _ic5134[2635]) is var _t5302 && Truthy(_t5302) ? _t5302 : ((V)("#ffd6df"))), ((V)(0.32)), ((V)("0.9 0.75")), ((V)("round")), ((V)(0.8))), g_5282), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[68], _ln[68], ((V)(JsStrBuf.Begin().S("url(#bg").V(u_5127).S(")").End())), ((V)("#a8761a")), ((V)(0.35))), g_5282), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[69], _ln[69], GetC(GetC(GetC(D_5126, "collar", ref _ic5134[2636]), "ring", ref _ic5134[2637]), "dark", ref _ic5134[2638])), g_5282), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[70], _ln[70], ((V)("none")), ((V)("#c9921c")), ((V)(0.6)), ((V)("round"))), g_5282), Call(mk_35, V.Undef, ((V)("ellipse")), Lit(ref _sh[71], _ln[71], ((V)("none")), (((GetC(D_5126, "tag", ref _ic5134[2639]) is var _t5303 && !Truthy(_t5303) ? _t5303 : GetC(GetC(D_5126, "tag", ref _ic5134[2640]), "metal", ref _ic5134[2641])) is var _t5304 && !Truthy(_t5304) ? _t5304 : GetI(GetC(GetC(D_5126, "tag", ref _ic5134[2642]), "metal", ref _ic5134[2643]), 3)) is var _t5305 && Truthy(_t5305) ? _t5305 : ((V)("#c9921c"))), ((V)(0.55))), g_5282), Call(mk_35, V.Undef, ((V)("ellipse")), Lit(ref _sh[72], _ln[72], ((V)(JsStrBuf.Begin().S("url(#tg").V(u_5127).S(")").End())), (((GetC(D_5126, "tag", ref _ic5134[2644]) is var _t5306 && !Truthy(_t5306) ? _t5306 : GetC(GetC(D_5126, "tag", ref _ic5134[2645]), "metal", ref _ic5134[2646])) is var _t5307 && !Truthy(_t5307) ? _t5307 : GetI(GetC(GetC(D_5126, "tag", ref _ic5134[2647]), "metal", ref _ic5134[2648]), 3)) is var _t5308 && Truthy(_t5308) ? _t5308 : ((V)("#b07d14"))), ((V)(0.45))), g_5282), Call(mk_35, V.Undef, ((V)("ellipse")), Lit(ref _sh[73], _ln[73], ((V)("none")), (((GetC(D_5126, "tag", ref _ic5134[2649]) is var _t5309 && !Truthy(_t5309) ? _t5309 : GetC(GetC(D_5126, "tag", ref _ic5134[2650]), "metal", ref _ic5134[2651])) is var _t5310 && !Truthy(_t5310) ? _t5310 : GetI(GetC(GetC(D_5126, "tag", ref _ic5134[2652]), "metal", ref _ic5134[2653]), 2)) is var _t5311 && Truthy(_t5311) ? _t5311 : ((V)("#e8b52c"))), ((V)(0.35))), g_5282), Call(mk_35, V.Undef, ((V)("ellipse")), Lit(ref _sh[74], _ln[74], ((V)("#ffffff")), ((V)(0.75))), g_5282)), ref _ic5134[2654]);
InvokeC(InvokeC(svg_5131, "querySelector", ref _mc5139[638], ((V)("defs"))), "insertAdjacentHTML", ref _mc5139[639], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"cm").V(u_5127).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"#fff\"/><path fill=\"#fff\"/></mask>").End())));
Q0_5283 = GetC(E_5145, "cr", ref _ic5134[2655]);
gb_5284 = Call(mk_35, V.Undef, ((V)("g")), Lit(ref _sh[76], _ln[76], ((V)(JsStrBuf.Begin().S("url(#cm").V(u_5127).S(")").End()))), g_5282);
InvokeC(g_5282, "insertBefore", ref _mc5139[640], gb_5284, GetC(g_5282, "firstChild", ref _ic5134[2656]));
InvokeC(InvokeC(Arr(GetC(Q0_5283, "sh", ref _ic5134[2664])), "concat", ref _mc5139[642], GetC(Q0_5283, "segs", ref _ic5134[2657]), Arr(GetC(Q0_5283, "hl", ref _ic5134[2658]), GetC(Q0_5283, "lo", ref _ic5134[2659]), GetC(Q0_5283, "st", ref _ic5134[2660]), GetC(Q0_5283, "bk", ref _ic5134[2661]), GetC(Q0_5283, "bki", ref _ic5134[2662]), GetC(Q0_5283, "bkp", ref _ic5134[2663]))), "forEach", ref _mc5139[643], Fn((V _arrowThis5319, int _argc5312, V e_5318, V _a5315, V _a5316, V _a5317, V[] _rest5313) => {
MC[] _mc5320 = _mc;
return InvokeC(gb_5284, "appendChild", ref _mc5320[641], e_5318);
}, 1, "", true));
SetC(Q0_5283, "mk", new ArrBuilder().Spread(InvokeC(svg_5131, "querySelectorAll", ref _mc5139[644], ((V)(JsStrBuf.Begin().S("#cm").V(u_5127).S(" path").End())))).V, ref _ic5134[2665]);
} else {
if (Truthy(GetC(D_5126, "collar", ref _ic5134[2666]))) {
SetC(E_5145, "collar", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[77], _ln[77], GetC(GetC(D_5126, "collar", ref _ic5134[2667]), "fill", ref _ic5134[2668])), GetC(pg_5144, "collar", ref _ic5134[2669])), ref _ic5134[2670]);
SetC(E_5145, "tag", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[78], _ln[78], GetC(GetC(D_5126, "tag", ref _ic5134[2671]), "fill", ref _ic5134[2672]), ((V)("#ffffff")), ((V)(0.8))), GetC(pg_5144, "collar", ref _ic5134[2673])), ref _ic5134[2674]);
}
}
if (Truthy(GetC(D_5126, "tail3", ref _ic5134[2675]))) {
InvokeC(InvokeC(svg_5131, "querySelector", ref _mc5139[645], ((V)("defs"))), "insertAdjacentHTML", ref _mc5139[646], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tb").V(u_5127).S("\"><stop offset=\"0\" stop-color=\"").V((GetC(GetC(D_5126, "c", ref _ic5134[2676]), "tailB", ref _ic5134[2677]) is var _t5321 && Truthy(_t5321) ? _t5321 : ((V)("#eba264")))).S("\"/><stop offset=\"0.55\" stop-color=\"").V((GetC(GetC(D_5126, "c", ref _ic5134[2678]), "tailB", ref _ic5134[2679]) is var _t5322 && Truthy(_t5322) ? _t5322 : ((V)("#eba264")))).S("\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"").V((GetC(GetC(D_5126, "c", ref _ic5134[2680]), "tailB", ref _ic5134[2681]) is var _t5323 && Truthy(_t5323) ? _t5323 : ((V)("#eba264")))).S("\" stop-opacity=\"0\"/></radialGradient>").End())));
SetC(E_5145, "tailT", InvokeC(Arr(((V)(1.55)), ((V)(1.25))), "map", ref _mc5139[647], Fn((V _arrowThis5330, int _argc5324, V _a5326, V _a5327, V _a5328, V _a5329, V[] _rest5325) => {
IC[] _ic5331 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[79], _ln[79], ((V)("none")), GetC(GetC(D_5126, "c", ref _ic5331[2682]), "tail", ref _ic5331[2683]), ((V)("round")), ((V)("round"))), GetC(pg_5144, "tail", ref _ic5331[2684]));
}, 0, "", true)), ref _ic5134[2685]);
if (Truthy(GetC(D_5126, "tailTaper", ref _ic5134[2686]))) {
SetC(E_5145, "tailF", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[80], _ln[80], GetC(GetC(D_5126, "c", ref _ic5134[2687]), "tail", ref _ic5134[2688])), GetC(pg_5144, "tail", ref _ic5134[2689])), ref _ic5134[2690]);
InvokeC(InvokeC(svg_5131, "querySelector", ref _mc5139[648], ((V)("defs"))), "insertAdjacentHTML", ref _mc5139[649], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<filter id=\"tsb").V(u_5127).S("\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.9\"/></filter>").End())));
SetC(E_5145, "tailS", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[81], _ln[81], (GetC(D_5126, "tailShade", ref _ic5134[2691]) is var _t5332 && Truthy(_t5332) ? _t5332 : ((V)("#c9873f"))), ((V)(0.38)), ((V)(JsStrBuf.Begin().S("url(#tsb").V(u_5127).S(")").End())), ((V)(JsStrBuf.Begin().S("url(#tsc").V(u_5127).S(")").End()))), GetC(pg_5144, "tail", ref _ic5134[2692])), ref _ic5134[2693]);
InvokeC(InvokeC(svg_5131, "querySelector", ref _mc5139[650], ((V)("defs"))), "insertAdjacentHTML", ref _mc5139[651], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"tsc").V(u_5127).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
SetC(E_5145, "tailSC", InvokeC(svg_5131, "querySelector", ref _mc5139[652], ((V)(JsStrBuf.Begin().S("#tsc").V(u_5127).S(" path").End()))), ref _ic5134[2694]);
}
}
SetC(E_5145, "tail", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[82], _ln[82], ((V)("none")), GetC(GetC(D_5126, "c", ref _ic5134[2695]), "tail", ref _ic5134[2696]), ((V)(7D)), ((V)("round")), ((V)("round"))), GetC(pg_5144, "tail", ref _ic5134[2697])), ref _ic5134[2698]);
SetC(E_5145, "tailH", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], ((V)("none")), (GetC(GetC(D_5126, "c", ref _ic5134[2699]), "tailHL", ref _ic5134[2700]) is var _t5333 && Truthy(_t5333) ? _t5333 : ((V)("#ffd2a3"))), ((V)(2D)), ((V)("round")), ((V)(0.55))), GetC(pg_5144, "tail", ref _ic5134[2701])), ref _ic5134[2702]);
if (Truthy(GetC(D_5126, "tail3", ref _ic5134[2703]))) {
SetC(E_5145, "tailB", Call(mk_35, V.Undef, ((V)("ellipse")), Lit(ref _sh[84], _ln[84], ((V)(JsStrBuf.Begin().S("url(#tb").V(u_5127).S(")").End()))), GetC(pg_5144, "tail", ref _ic5134[2704])), ref _ic5134[2705]);
}
SetC(E_5145, "feet", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5139[654], Fn((V _arrowThis5341, int _argc5334, V i_5340, V _a5337, V _a5338, V _a5339, V[] _rest5335) => {
MC[] _mc5347 = _mc;
IC[] _ic5344 = _ic;
V p_5342 = default;
V lg_5343 = default;
p_5342 = GetK(pg_5144, ((V)((Truthy(i_5340) ? "footR" : "footL"))));
lg_5343 = (Truthy((GetC(D_5126, "web", ref _ic5344[2711]) is var _t5346 && !Truthy(_t5346) ? _t5346 : GetC(GetC(D_5126, "web", ref _ic5344[2712]), "leg", ref _ic5344[2713]))) ? Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[85], _ln[85], ((V)("none")), Call(CF_5143, V.Undef, (GetC(GetC(GetC(D_5126, "web", ref _ic5344[2706]), "leg", ref _ic5344[2707]), "fill", ref _ic5344[2708]) is var _t5345 && Truthy(_t5345) ? _t5345 : GetC(GetC(D_5126, "c", ref _ic5344[2709]), "foot", ref _ic5344[2710]))), ((V)("round"))), p_5342) : V.Null);
return Lit(ref _sh[88], _ln[88], lg_5343, Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[86], _ln[86], Call(CF_5143, V.Undef, GetC(GetC(D_5126, "c", ref _ic5344[2714]), "foot", ref _ic5344[2715]))), p_5342), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[87], _ln[87], GetC(GetC(D_5126, "c", ref _ic5344[2716]), "pad", ref _ic5344[2717]), ((V)(0.9)), ((V)(JsStrBuf.Begin().S("url(#fk").V(i_5340).V(u_5127).S(")").End()))), p_5342), InvokeC(svg_5131, "querySelector", ref _mc5347[653], ((V)(JsStrBuf.Begin().S("#fk").V(i_5340).V(u_5127).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5134[2718]);
if (Truthy(GetC(D_5126, "mane", ref _ic5134[2719]))) {
V ma_5348 = default;
ma_5348 = Lit(ref _sh[89], _ln[89], Call(CF_5143, V.Undef, GetC(GetC(D_5126, "mane", ref _ic5134[2720]), "fill", ref _ic5134[2721])), (Truthy(GetC(GetC(D_5126, "mane", ref _ic5134[2724]), "stroke", ref _ic5134[2725])) ? Call(CF_5143, V.Undef, GetC(GetC(D_5126, "mane", ref _ic5134[2722]), "stroke", ref _ic5134[2723])) : ((V)("none"))), (GetC(GetC(D_5126, "mane", ref _ic5134[2726]), "sw", ref _ic5134[2727]) is var _t5349 && Truthy(_t5349) ? _t5349 : ((V)(0D))), ((V)("round")));
SetC(E_5145, "mane", Call(mk_35, V.Undef, ((V)("path")), ma_5348, GetC(pg_5144, "mane", ref _ic5134[2728])), ref _ic5134[2729]);
if (Truthy(GetC(GetC(D_5126, "mane", ref _ic5134[2730]), "spiky", ref _ic5134[2731]))) {
SetC(E_5145, "maneF", Call(mk_35, V.Undef, ((V)("path")), ma_5348, GetC(pg_5144, "maneF", ref _ic5134[2732])), ref _ic5134[2733]);
}
}
SetC(E_5145, "body", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[90], _ln[90], Call(CF_5143, V.Undef, GetC(GetC(D_5126, "c", ref _ic5134[2734]), "body", ref _ic5134[2735]))), GetC(pg_5144, "body", ref _ic5134[2736])), ref _ic5134[2737]);
if (Truthy(GetC(D_5126, "hideBody", ref _ic5134[2738]))) {
SetC(GetC(GetC(E_5145, "body", ref _ic5134[2739]), "style", ref _ic5134[2740]), "display", ((V)("none")), ref _ic5134[2741]);
}
if (Truthy((GetC(D_5126, "belly", ref _ic5134[2742]) is var _t5350 && Truthy(_t5350) ? _t5350 : GetC(D_5126, "bellyD", ref _ic5134[2743])))) {
SetC(E_5145, "belly", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[91], _ln[91], Call(CF_5143, V.Undef, (Truthy(GetC(D_5126, "bellyD", ref _ic5134[2747])) ? GetC(GetC(D_5126, "bellyD", ref _ic5134[2744]), "fill", ref _ic5134[2745]) : GetI(GetC(D_5126, "belly", ref _ic5134[2746]), 4)))), GetC(pg_5144, "body", ref _ic5134[2748])), ref _ic5134[2749]);
}
SetC(E_5145, "bodyG", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[92], _ln[92], ((V)("#93b84a")), ((V)(0D))), GetC(pg_5144, "body", ref _ic5134[2750])), ref _ic5134[2751]);
if (Truthy(GetC(D_5126, "neck3", ref _ic5134[2752]))) {
SetC(E_5145, "neck3", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[93], _ln[93], Call(CF_5143, V.Undef, (GetC(GetC(D_5126, "neck3", ref _ic5134[2753]), "fill", ref _ic5134[2754]) is var _t5351 && Truthy(_t5351) ? _t5351 : GetC(GetC(D_5126, "c", ref _ic5134[2755]), "body", ref _ic5134[2756])))), GetC(pg_5144, "body", ref _ic5134[2757])), ref _ic5134[2758]);
InvokeC(GetC(pg_5144, "body", ref _ic5134[2761]), "insertBefore", ref _mc5139[655], GetC(E_5145, "neck3", ref _ic5134[2759]), GetC(E_5145, "body", ref _ic5134[2760]));
}
if (Truthy(GetC(D_5126, "lumps", ref _ic5134[2762]))) {
SetC(E_5145, "lumps", InvokeC(GetC(D_5126, "lumps", ref _ic5134[2767]), "map", ref _mc5139[656], Fn((V _arrowThis5359, int _argc5352, V L_5358, V _a5355, V _a5356, V _a5357, V[] _rest5353) => {
IC[] _ic5360 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[94], _ln[94], Call(CF_5143, V.Undef, (GetC(L_5358, "fill", ref _ic5360[2763]) is var _t5361 && Truthy(_t5361) ? _t5361 : GetC(GetC(D_5126, "c", ref _ic5360[2764]), "body", ref _ic5360[2765])))), GetC(pg_5144, "body", ref _ic5360[2766]));
}, 1, "", true)), ref _ic5134[2768]);
}
if (Truthy((GetC(D_5126, "spots3", ref _ic5134[2769]) is var _t5362 && !Truthy(_t5362) ? _t5362 : GetC(D_5126, "body3", ref _ic5134[2770])))) {
SetC(E_5145, "spots3", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], Call(CF_5143, V.Undef, (GetC(GetC(D_5126, "spots3", ref _ic5134[2771]), "fill", ref _ic5134[2772]) is var _t5363 && Truthy(_t5363) ? _t5363 : ((V)("#5a3a1e")))), (!GetC(GetC(D_5126, "spots3", ref _ic5134[2775]), "op", ref _ic5134[2776]).IsNullish ? GetC(GetC(D_5126, "spots3", ref _ic5134[2773]), "op", ref _ic5134[2774]) : ((V)(1D)))), GetC(pg_5144, "body", ref _ic5134[2777])), ref _ic5134[2778]);
}
SetC(E_5145, "ears", InvokeC(GetC(D_5126, "ears", ref _ic5134[2788]), "map", ref _mc5139[658], Fn((V _arrowThis5372, int _argc5364, V ed_5370, V i_5371, V _a5368, V _a5369, V[] _rest5365) => {
MC[] _mc5377 = _mc;
IC[] _ic5374 = _ic;
V p_5373 = default;
p_5373 = GetK(pg_5144, ((V)((GtN(GetC(ed_5370, "side", ref _ic5374[2779]), 0D) ? "earR" : "earL"))));
return Lit(ref _sh[98], _ln[98], Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[96], _ln[96], (Truthy(GetC(ed_5370, "fill", ref _ic5374[2783])) ? Call(CF_5143, V.Undef, GetC(ed_5370, "fill", ref _ic5374[2780])) : (Truthy(GetC(GetC(D_5126, "c", ref _ic5374[2781]), "ge", ref _ic5374[2782])) ? ((V)(JsStrBuf.Begin().S("url(#ge").V(u_5127).S(")").End())) : FUR_5142))), p_5373), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], Call(CF_5143, V.Undef, (GetC(ed_5370, "innerFill", ref _ic5374[2784]) is var _t5375 && Truthy(_t5375) ? _t5375 : GetC(GetC(D_5126, "c", ref _ic5374[2785]), "inner", ref _ic5374[2786]))), (GetC(ed_5370, "innerOp", ref _ic5374[2787]) is var _t5376 && Truthy(_t5376) ? _t5376 : ((V)(0.8))), ((V)(JsStrBuf.Begin().S("url(#ek").V(i_5371).V(u_5127).S(")").End()))), p_5373), InvokeC(svg_5131, "querySelector", ref _mc5377[657], ((V)(JsStrBuf.Begin().S("#ek").V(i_5371).V(u_5127).S(" path").End()))));
return default;
}, 2, "", true)), ref _ic5134[2789]);
InvokeC(GetC(D_5126, "ears", ref _ic5134[2794]), "forEach", ref _mc5139[661], Fn((V _arrowThis5386, int _argc5378, V ed_5384, V i_5385, V _a5382, V _a5383, V[] _rest5379) => {
MC[] _mc5389 = _mc;
IC[] _ic5388 = _ic;
V m_5387 = default;
if (!(Truthy(GetC(ed_5384, "lobe", ref _ic5388[2790])))) {
return default;
}
m_5387 = Call(mk_35, V.Undef, ((V)("mask")), Lit(ref _sh[99], _ln[99], ((V)(JsStrBuf.Begin().S("em").V(i_5385).V(u_5127).End())), ((V)("userSpaceOnUse")), ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D))), InvokeC(svg_5131, "querySelector", ref _mc5389[659], ((V)("defs"))));
Call(mk_35, V.Undef, ((V)("rect")), Lit(ref _sh[100], _ln[100], ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D)), ((V)("#fff"))), m_5387);
SetC(GetK(GetC(E_5145, "ears", ref _ic5388[2791]), i_5385), "mk", Arr(Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[101], _ln[101], ((V)("#000"))), m_5387), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[102], _ln[102], ((V)("#000"))), m_5387)), ref _ic5388[2792]);
InvokeC(GetK(pg_5144, ((V)((GtN(GetC(ed_5384, "side", ref _ic5388[2793]), 0D) ? "earR" : "earL")))), "setAttribute", ref _mc5389[660], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#em").V(i_5385).V(u_5127).S(")").End())));
return default;
}, 2, "", true));
if (Truthy(GetC(D_5126, "tufts", ref _ic5134[2795]))) {
SetC(E_5145, "tuftB", Call(mk_35, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5144, "head", ref _ic5134[2796])), ref _ic5134[2797]);
}
SetC(E_5145, "skull", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[103], _ln[103], Call(CF_5143, V.Undef, GetC(GetC(D_5126, "c", ref _ic5134[2798]), "head", ref _ic5134[2799]))), GetC(pg_5144, "head", ref _ic5134[2800])), ref _ic5134[2801]);
SetC(E_5145, "hx", InvokeC((GetC(D_5126, "headExtra", ref _ic5134[2805]) is var _t5400 && Truthy(_t5400) ? _t5400 : Arr()), "map", ref _mc5139[662], Fn((V _arrowThis5397, int _argc5390, V h_5396, V _a5393, V _a5394, V _a5395, V[] _rest5391) => {
IC[] _ic5398 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[104], _ln[104], Call(CF_5143, V.Undef, GetC(h_5396, "fill", ref _ic5398[2802])), (GetC(h_5396, "op", ref _ic5398[2803]) is var _t5399 && Truthy(_t5399) ? _t5399 : ((V)(1D)))), GetC(pg_5144, "head", ref _ic5398[2804]));
}, 1, "", true)), ref _ic5134[2806]);
if (Truthy(GetC(D_5126, "crest", ref _ic5134[2807]))) {
SetC(E_5145, "crest", InvokeC(GetC(D_5126, "crest", ref _ic5134[2812]), "map", ref _mc5139[663], Fn((V _arrowThis5408, int _argc5401, V c_5407, V _a5404, V _a5405, V _a5406, V[] _rest5402) => {
IC[] _ic5409 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[105], _ln[105], Call(CF_5143, V.Undef, (GetC(c_5407, "fill", ref _ic5409[2808]) is var _t5410 && Truthy(_t5410) ? _t5410 : GetC(GetC(D_5126, "c", ref _ic5409[2809]), "inner", ref _ic5409[2810])))), GetC(pg_5144, "earL", ref _ic5409[2811]));
}, 1, "", true)), ref _ic5134[2813]);
}
if (Truthy(GetC(D_5126, "tufts", ref _ic5134[2814]))) {
SetC(E_5145, "tuftF", Call(mk_35, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5144, "head", ref _ic5134[2815])), ref _ic5134[2816]);
SetC(E_5145, "tuftG", InvokeC(GetC(D_5126, "tufts", ref _ic5134[2818]), "map", ref _mc5139[664], Fn((V _arrowThis5417, int _argc5411, V _a5413, V _a5414, V _a5415, V _a5416, V[] _rest5412) => {
IC[] _ic5418 = _ic;
return Call(mk_35, V.Undef, ((V)("g")), NewObj(0).V, GetC(E_5145, "tuftF", ref _ic5418[2817]));
}, 0, "", true)), ref _ic5134[2819]);
SetC(E_5145, "tufts", InvokeC(GetC(D_5126, "tufts", ref _ic5134[2822]), "map", ref _mc5139[665], Fn((V _arrowThis5427, int _argc5419, V t_5425, V i_5426, V _a5423, V _a5424, V[] _rest5420) => {
IC[] _ic5428 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[106], _ln[106], Call(CF_5143, V.Undef, (GetC(t_5425, "fill", ref _ic5428[2820]) is var _t5429 && Truthy(_t5429) ? _t5429 : ((V)("url(#wcr)"))))), GetK(GetC(E_5145, "tuftG", ref _ic5428[2821]), i_5426));
}, 2, "", true)), ref _ic5134[2823]);
SetC(E_5145, "tuftsB", InvokeC(GetC(D_5126, "tufts", ref _ic5134[2826]), "map", ref _mc5139[666], Fn((V _arrowThis5437, int _argc5430, V t_5436, V _a5433, V _a5434, V _a5435, V[] _rest5431) => {
IC[] _ic5438 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[107], _ln[107], Call(CF_5143, V.Undef, (GetC(t_5436, "fill", ref _ic5438[2824]) is var _t5439 && Truthy(_t5439) ? _t5439 : ((V)("url(#wcr)"))))), GetC(E_5145, "tuftB", ref _ic5438[2825]));
}, 1, "", true)), ref _ic5134[2827]);
SetC(E_5145, "tuftsW", InvokeC(GetC(D_5126, "tufts", ref _ic5134[2831]), "map", ref _mc5139[667], Fn((V _arrowThis5448, int _argc5440, V t_5446, V i_5447, V _a5444, V _a5445, V[] _rest5441) => {
IC[] _ic5449 = _ic;
return (Truthy(GetC(t_5446, "white", ref _ic5449[2830])) ? Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], (GetI(GetC(t_5446, "white", ref _ic5449[2828]), 3) is var _t5450 && Truthy(_t5450) ? _t5450 : ((V)("#fffef4")))), GetK(GetC(E_5145, "tuftG", ref _ic5449[2829]), i_5447)) : V.Null);
}, 2, "", true)), ref _ic5134[2832]);
InvokeC(InvokeC(svg_5131, "querySelector", ref _mc5139[670], ((V)("defs"))), "insertAdjacentHTML", ref _mc5139[671], ((V)("beforeend")), InvokeC(InvokeC(GetC(D_5126, "tufts", ref _ic5134[2833]), "map", ref _mc5139[668], Fn((V _arrowThis5459, int _argc5451, V t_5457, V i_5458, V _a5455, V _a5456, V[] _rest5452) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tfg").V(i_5458).V(u_5127).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"50\" cy=\"46\" r=\"60\"><stop offset=\"0\" stop-color=\"#000\"/><stop offset=\"0\" stop-color=\"#fff\"/></radialGradient>").S("<mask id=\"tfm").V(i_5458).V(u_5127).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><rect x=\"-60\" y=\"-60\" width=\"220\" height=\"220\" fill=\"url(#tfg").V(i_5458).V(u_5127).S(")\"/></mask>").End()));
}, 2, "", true)), "join", ref _mc5139[669], ((V)(""))));
InvokeC(GetC(E_5145, "tufts", ref _ic5134[2837]), "forEach", ref _mc5139[675], Fn((V _arrowThis5468, int _argc5460, V el_5466, V i_5467, V _a5464, V _a5465, V[] _rest5461) => {
MC[] _mc5471 = _mc;
IC[] _ic5470 = _ic;
V gq_5469 = default;
InvokeC(GetK(GetC(E_5145, "tuftG", ref _ic5470[2834]), i_5467), "setAttribute", ref _mc5471[672], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#tfm").V(i_5467).V(u_5127).S(")").End())));
gq_5469 = InvokeC(svg_5131, "querySelector", ref _mc5471[673], ((V)(JsStrBuf.Begin().S("#tfg").V(i_5467).V(u_5127).End())));
SetC(el_5466, "_g", gq_5469, ref _ic5470[2835]);
SetC(el_5466, "_s", InvokeC(gq_5469, "querySelectorAll", ref _mc5471[674], ((V)("stop"))), ref _ic5470[2836]);
return default;
}, 2, "", true));
}
face_5146 = Call(mk_35, V.Undef, ((V)("g")), Lit(ref _sh[109], _ln[109], ((V)(JsStrBuf.Begin().S("url(#fc").V(u_5127).S(")").End()))), GetC(pg_5144, "head", ref _ic5134[2838]));
SetC(E_5145, "muzzle", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[110], _ln[110], GetC(GetC(D_5126, "c", ref _ic5134[2839]), "muzzle", ref _ic5134[2840])), face_5146), ref _ic5134[2841]);
InvokeC((GetC(E_5145, "hx", ref _ic5134[2843]) is var _t5482 && Truthy(_t5482) ? _t5482 : Arr()), "forEach", ref _mc5139[677], Fn((V _arrowThis5479, int _argc5472, V el_5478, V _a5475, V _a5476, V _a5477, V[] _rest5473) => {
MC[] _mc5481 = _mc;
IC[] _ic5480 = _ic;
return InvokeC(face_5146, "insertBefore", ref _mc5481[676], el_5478, GetC(E_5145, "muzzle", ref _ic5480[2842]));
}, 1, "", true));
SetC(E_5145, "tintR", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[111], _ln[111], ((V)("#ff4040")), ((V)(0D))), face_5146), ref _ic5134[2844]);
SetC(E_5145, "tintG", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[112], _ln[112], ((V)("#93b84a")), ((V)(0D))), face_5146), ref _ic5134[2845]);
SetC(E_5145, "stripes", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[113], _ln[113], ((V)("none")), GetC(GetC(D_5126, "c", ref _ic5134[2846]), "stripe", ref _ic5134[2847]), ((V)(2D)), ((V)("round"))), face_5146), ref _ic5134[2848]);
SetC(E_5145, "back", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[114], _ln[114], ((V)("none")), GetC(GetC(D_5126, "c", ref _ic5134[2849]), "stripe", ref _ic5134[2850]), (GetC(D_5126, "backW", ref _ic5134[2851]) is var _t5483 && Truthy(_t5483) ? _t5483 : ((V)(2.2))), ((V)("round"))), face_5146), ref _ic5134[2852]);
SetC(E_5145, "fx", InvokeC((GetC(D_5126, "faceExtra", ref _ic5134[2860]) is var _t5497 && Truthy(_t5497) ? _t5497 : Arr()), "map", ref _mc5139[678], Fn((V _arrowThis5491, int _argc5484, V fe_5490, V _a5487, V _a5488, V _a5489, V[] _rest5485) => {
IC[] _ic5492 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), (Truthy((GetC(fe_5490, "stroke", ref _ic5492[2858]) is var _t5496 && !Truthy(_t5496) ? _t5496 : (!(Truthy(GetC(fe_5490, "fill", ref _ic5492[2859]))) ? V.True : V.False))) ? Lit(ref _sh[115], _ln[115], ((V)("none")), GetC(fe_5490, "stroke", ref _ic5492[2853]), (GetC(fe_5490, "sw", ref _ic5492[2854]) is var _t5493 && Truthy(_t5493) ? _t5493 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[116], _ln[116], Call(CF_5143, V.Undef, GetC(fe_5490, "fill", ref _ic5492[2855])), (GetC(fe_5490, "stroke", ref _ic5492[2856]) is var _t5494 && Truthy(_t5494) ? _t5494 : ((V)("none"))), (GetC(fe_5490, "sw", ref _ic5492[2857]) is var _t5495 && Truthy(_t5495) ? _t5495 : ((V)(0D))))), face_5146);
}, 1, "", true)), ref _ic5134[2861]);
SetC(E_5145, "nose", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[117], _ln[117], GetC(GetC(D_5126, "c", ref _ic5134[2862]), "nose", ref _ic5134[2863])), face_5146), ref _ic5134[2864]);
if (Truthy(GetC(D_5126, "noseHL", ref _ic5134[2865]))) {
SetC(E_5145, "noseHL", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[118], _ln[118], ((V)("#ffffff"))), face_5146), ref _ic5134[2866]);
}
SetC(E_5145, "cheeks", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5139[679], Fn((V _arrowThis5504, int _argc5498, V _a5500, V _a5501, V _a5502, V _a5503, V[] _rest5499) => {
IC[] _ic5505 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], GetC(GetC(D_5126, "c", ref _ic5505[2867]), "cheek", ref _ic5505[2868])), face_5146);
}, 0, "", true)), ref _ic5134[2869]);
SetC(E_5145, "eyes", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5139[681], Fn((V _arrowThis5513, int _argc5506, V i_5512, V _a5509, V _a5510, V _a5511, V[] _rest5507) => {
MC[] _mc5517 = _mc;
V gg_5514 = default;
V e_5515 = default;
V hg_5516 = default;
gg_5514 = Call(mk_35, V.Undef, ((V)("g")), NewObj(0).V, face_5146);
e_5515 = Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[120], _ln[120], ((V)(JsStrBuf.Begin().S("url(#ey").V(u_5127).S(")").End())), ((V)("#2a1a30")), ((V)("round")), ((V)("round"))), gg_5514);
hg_5516 = Call(mk_35, V.Undef, ((V)("g")), Lit(ref _sh[121], _ln[121], ((V)(JsStrBuf.Begin().S("url(#ec").V(i_5512).V(u_5127).S(")").End()))), gg_5514);
return Lit(ref _sh[125], _ln[125], gg_5514, e_5515, Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[122], _ln[122], ((V)("#a8dcff")), ((V)(0D))), hg_5516), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[123], _ln[123], ((V)("#fff"))), hg_5516), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[124], _ln[124], ((V)("#fff"))), hg_5516), InvokeC(svg_5131, "querySelector", ref _mc5517[680], ((V)(JsStrBuf.Begin().S("#ec").V(i_5512).V(u_5127).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5134[2870]);
if (Truthy((GetC(D_5126, "eyeDome", ref _ic5134[2871]) is var _t5518 && !Truthy(_t5518) ? _t5518 : GetC(E_5145, "tuftG", ref _ic5134[2872])))) {
InvokeC(GetC(E_5145, "eyes", ref _ic5134[2876]), "forEach", ref _mc5139[683], Fn((V _arrowThis5527, int _argc5519, V o_5525, V i_5526, V _a5523, V _a5524, V[] _rest5520) => {
MC[] _mc5529 = _mc;
IC[] _ic5528 = _ic;
if (Truthy(GetK(GetC(E_5145, "tuftG", ref _ic5528[2873]), i_5526))) {
InvokeC(GetK(GetC(E_5145, "tuftG", ref _ic5528[2875]), i_5526), "appendChild", ref _mc5529[682], GetC(o_5525, "g", ref _ic5528[2874]));
}
return default;
}, 2, "", true));
}
SetC(E_5145, "mopen", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[126], _ln[126], ((V)("#7a2a40"))), face_5146), ref _ic5134[2877]);
SetC(E_5145, "tongue", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[127], _ln[127], ((V)("#ff8fa3"))), face_5146), ref _ic5134[2878]);
SetC(E_5145, "mouth", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[128], _ln[128], ((V)("none")), GetC(GetC(D_5126, "c", ref _ic5134[2879]), "mouth", ref _ic5134[2880]), ((V)(1.2)), ((V)("round")), ((V)("round"))), face_5146), ref _ic5134[2881]);
SetC(E_5145, "tout", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[129], _ln[129], ((V)("#ff7f9a")), ((V)("#e0607e")), ((V)(0.3)), ((V)(0D))), face_5146), ref _ic5134[2882]);
wg_5147 = Call(mk_35, V.Undef, ((V)("g")), Lit(ref _sh[130], _ln[130], ((V)("none")), GetC(GetC(D_5126, "c", ref _ic5134[2883]), "whisker", ref _ic5134[2884]), ((V)(0.9)), ((V)("round"))), GetC(pg_5144, "head", ref _ic5134[2885]));
SetC(E_5145, "wh", InvokeC(GetC(D_5126, "whiskers", ref _ic5134[2886]), "map", ref _mc5139[684], Fn((V _arrowThis5536, int _argc5530, V _a5532, V _a5533, V _a5534, V _a5535, V[] _rest5531) => {
return Call(mk_35, V.Undef, ((V)("path")), NewObj(0).V, wg_5147);
}, 0, "", true)), ref _ic5134[2887]);
if (Truthy(GetC(D_5126, "snout", ref _ic5134[2888]))) {
if (Truthy(GetC(GetC(D_5126, "snout", ref _ic5134[2889]), "jaw", ref _ic5134[2890]))) {
SetC(E_5145, "snoutJ", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], Call(CF_5143, V.Undef, ((GetC(GetC(GetC(D_5126, "snout", ref _ic5134[2891]), "jaw", ref _ic5134[2892]), "fill", ref _ic5134[2893]) is var _t5537 && Truthy(_t5537) ? _t5537 : GetC(GetC(D_5126, "snout", ref _ic5134[2894]), "fill", ref _ic5134[2895])) is var _t5538 && Truthy(_t5538) ? _t5538 : GetC(GetC(D_5126, "c", ref _ic5134[2896]), "muzzle", ref _ic5134[2897]))), (GetC(GetC(D_5126, "snout", ref _ic5134[2898]), "stroke", ref _ic5134[2899]) is var _t5539 && Truthy(_t5539) ? _t5539 : ((V)("none"))), (GetC(GetC(D_5126, "snout", ref _ic5134[2900]), "sw", ref _ic5134[2901]) is var _t5540 && Truthy(_t5540) ? _t5540 : ((V)(0D)))), GetC(pg_5144, "head", ref _ic5134[2902])), ref _ic5134[2903]);
}
SetC(E_5145, "snout", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[132], _ln[132], Call(CF_5143, V.Undef, (GetC(GetC(D_5126, "snout", ref _ic5134[2904]), "fill", ref _ic5134[2905]) is var _t5541 && Truthy(_t5541) ? _t5541 : GetC(GetC(D_5126, "c", ref _ic5134[2906]), "muzzle", ref _ic5134[2907]))), (GetC(GetC(D_5126, "snout", ref _ic5134[2908]), "stroke", ref _ic5134[2909]) is var _t5542 && Truthy(_t5542) ? _t5542 : ((V)("none"))), (GetC(GetC(D_5126, "snout", ref _ic5134[2910]), "sw", ref _ic5134[2911]) is var _t5543 && Truthy(_t5543) ? _t5543 : ((V)(0D)))), GetC(pg_5144, "head", ref _ic5134[2912])), ref _ic5134[2913]);
SetC(E_5145, "snoutN", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[133], _ln[133], Call(CF_5143, V.Undef, ((GetC(GetC(D_5126, "snout", ref _ic5134[2914]), "nose", ref _ic5134[2915]) is var _t5544 && !Truthy(_t5544) ? _t5544 : GetC(GetC(GetC(D_5126, "snout", ref _ic5134[2916]), "nose", ref _ic5134[2917]), "fill", ref _ic5134[2918])) is var _t5545 && Truthy(_t5545) ? _t5545 : ((V)("#3a2340"))))), GetC(pg_5144, "head", ref _ic5134[2919])), ref _ic5134[2920]);
SetC(E_5145, "snoutH", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[134], _ln[134], ((V)("#ffffff"))), GetC(pg_5144, "head", ref _ic5134[2921])), ref _ic5134[2922]);
}
SetC(E_5145, "armT", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5139[685], Fn((V _arrowThis5553, int _argc5546, V i_5552, V _a5549, V _a5550, V _a5551, V[] _rest5547) => {
IC[] _ic5554 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[135], _ln[135], ((V)("none")), GetC(GetC(D_5126, "c", ref _ic5554[2923]), "arm", ref _ic5554[2924]), ((V)("round")), ((V)(0D))), GetK(pg_5144, ((V)((Truthy(i_5552) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5134[2925]);
SetC(E_5145, "arms", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5139[686], Fn((V _arrowThis5562, int _argc5555, V i_5561, V _a5558, V _a5559, V _a5560, V[] _rest5556) => {
IC[] _ic5563 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[136], _ln[136], Call(CF_5143, V.Undef, GetC(GetC(D_5126, "c", ref _ic5563[2926]), "armFill", ref _ic5563[2927]))), GetK(pg_5144, ((V)((Truthy(i_5561) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5134[2928]);
if (Truthy((GetC(D_5126, "wing", ref _ic5134[2929]) is var _t5564 && !Truthy(_t5564) ? _t5564 : GetC(GetC(D_5126, "wing", ref _ic5134[2930]), "f", ref _ic5134[2931])))) {
SetC(E_5145, "wingF", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5139[687], Fn((V _arrowThis5572, int _argc5565, V i_5571, V _a5568, V _a5569, V _a5570, V[] _rest5566) => {
IC[] _ic5573 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[137], _ln[137], ((V)("none")), (GetC(GetC(D_5126, "wing", ref _ic5573[2932]), "fc", ref _ic5573[2933]) is var _t5574 && Truthy(_t5574) ? _t5574 : ((V)("#e8b43a"))), (GetC(GetC(D_5126, "wing", ref _ic5573[2934]), "sw", ref _ic5573[2935]) is var _t5575 && Truthy(_t5575) ? _t5575 : ((V)(0.5))), ((V)("round"))), GetK(pg_5144, ((V)((Truthy(i_5571) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5134[2936]);
}
SetC(E_5145, "crown", InvokeC((GetC(D_5126, "crown", ref _ic5134[2941]) is var _t5587 && Truthy(_t5587) ? _t5587 : Arr()), "map", ref _mc5139[688], Fn((V _arrowThis5583, int _argc5576, V h_5582, V _a5579, V _a5580, V _a5581, V[] _rest5577) => {
IC[] _ic5584 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[138], _ln[138], Call(CF_5143, V.Undef, GetC(h_5582, "fill", ref _ic5584[2937])), (GetC(h_5582, "stroke", ref _ic5584[2938]) is var _t5585 && Truthy(_t5585) ? _t5585 : ((V)("none"))), (GetC(h_5582, "sw", ref _ic5584[2939]) is var _t5586 && Truthy(_t5586) ? _t5586 : ((V)(0D)))), GetC(pg_5144, "head", ref _ic5584[2940]));
}, 1, "", true)), ref _ic5134[2942]);
SetC(E_5145, "pup", InvokeC((GetC(D_5126, "pup", ref _ic5134[2950]) is var _t5600 && Truthy(_t5600) ? _t5600 : Arr()), "map", ref _mc5139[689], Fn((V _arrowThis5595, int _argc5588, V h_5594, V _a5591, V _a5592, V _a5593, V[] _rest5589) => {
IC[] _ic5596 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), (Truthy((GetC(h_5594, "stroke", ref _ic5596[2947]) is var _t5599 && !Truthy(_t5599) ? _t5599 : (!(Truthy(GetC(h_5594, "fill", ref _ic5596[2948]))) ? V.True : V.False))) ? Lit(ref _sh[139], _ln[139], ((V)("none")), GetC(h_5594, "stroke", ref _ic5596[2943]), (GetC(h_5594, "sw", ref _ic5596[2944]) is var _t5597 && Truthy(_t5597) ? _t5597 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[140], _ln[140], Call(CF_5143, V.Undef, GetC(h_5594, "fill", ref _ic5596[2945])), (GetC(h_5594, "op", ref _ic5596[2946]) is var _t5598 && Truthy(_t5598) ? _t5598 : ((V)(1D))))), GetC(pg_5144, "pup", ref _ic5596[2949]));
}, 1, "", true)), ref _ic5134[2951]);
if (!(Truthy(GetC(D_5126, "tail", ref _ic5134[2952])))) {
SetC(GetC(GetC(pg_5144, "tail", ref _ic5134[2953]), "style", ref _ic5134[2954]), "display", ((V)("none")), ref _ic5134[2955]);
}
if (SEq(GetC(D_5126, "muzzle", ref _ic5134[2956]), V.Null)) {
SetC(GetC(GetC(E_5145, "muzzle", ref _ic5134[2957]), "style", ref _ic5134[2958]), "display", ((V)("none")), ref _ic5134[2959]);
}
if (SEq(GetC(D_5126, "nose", ref _ic5134[2960]), V.Null)) {
SetC(GetC(GetC(E_5145, "nose", ref _ic5134[2961]), "style", ref _ic5134[2962]), "display", ((V)("none")), ref _ic5134[2963]);
}
SetC(E_5145, "clip", InvokeC(svg_5131, "querySelector", ref _mc5139[690], ((V)(JsStrBuf.Begin().S("#fc").V(u_5127).S(" path").End()))), ref _ic5134[2964]);
SetC(I_5129, "fxG", Call(mk_35, V.Undef, ((V)("g")), NewObj(0).V, svg_5131), ref _ic5134[2965]);
{ V _t5601 = (GetC(D_5126, "tail", ref _ic5134[2966]) is var _t5602 && Truthy(_t5602) ? _t5602 : Arr(Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D)))));
{ V _t5603 = ListOf(_t5601);
{ V _t5604 = GetIdx(_t5603, 0D);
t0_5148 = _t5604; }
{ V _t5605 = GetIdx(_t5603, 1D);
t1_5149 = _t5605; }
{ V _t5606 = GetIdx(_t5603, 2D);
t2_5150 = _t5606; }
{ V _t5607 = GetIdx(_t5603, 3D);
t3_5151 = _t5607; }
} }
cub_5152 = Fn((V _arrowThis5619, int _argc5608, V a_5614, V b_5615, V c_5616, V d_5617, V[] _rest5609) => {
double m_5620 = 0;
V t_5618 = default;
t_5618 = (_argc5608 > 4 ? _rest5609[0] : V.Undef);
m_5620 = (1D - ToNum(t_5618));
return ((V)(((((((m_5620 * m_5620) * m_5620) * ToNum(a_5614)) + ((((3D * m_5620) * m_5620) * ToNum(t_5618)) * ToNum(b_5615))) + ((((3D * m_5620) * ToNum(t_5618)) * ToNum(t_5618)) * ToNum(c_5616))) + (((ToNum(t_5618) * ToNum(t_5618)) * ToNum(t_5618)) * ToNum(d_5617)))));
return default;
}, 5, "", true);
SetC(I_5129, "furH", (Truthy(GetC(D_5126, "headD", ref _ic5134[2969])) ? Call(furRing_25, V.Undef, GetC(D_5126, "headD", ref _ic5134[2967]), GetC(D_5126, "head", ref _ic5134[2968])) : V.Null), ref _ic5134[2970]);
SetC(I_5129, "furB", (Truthy((GetC(D_5126, "bodyD", ref _ic5134[2973]) is var _t5621 && !Truthy(_t5621) ? _t5621 : (!(Truthy(GetC(D_5126, "body3", ref _ic5134[2974]))) ? V.True : V.False))) ? Call(furRing_25, V.Undef, GetC(D_5126, "bodyD", ref _ic5134[2971]), GetC(D_5126, "body", ref _ic5134[2972])) : V.Null), ref _ic5134[2975]);
SetC(I_5129, "RG", Lit(ref _sh[150], _ln[150], (Truthy(GetC(D_5126, "bodyD", ref _ic5134[2981])) ? Call(parsePath_21, V.Undef, GetC(D_5126, "bodyD", ref _ic5134[2976])) : Call(ellS_22, V.Undef, GetI(GetC(D_5126, "body", ref _ic5134[2977]), 0), GetI(GetC(D_5126, "body", ref _ic5134[2978]), 1), GetI(GetC(D_5126, "body", ref _ic5134[2979]), 2), GetI(GetC(D_5126, "body", ref _ic5134[2980]), 3), ((V)(0D)), ((V)(16D)))), (Truthy(GetC(D_5126, "headD", ref _ic5134[2988])) ? Call(parsePath_21, V.Undef, GetC(D_5126, "headD", ref _ic5134[2982])) : Call(ellS_22, V.Undef, GetI(GetC(D_5126, "head", ref _ic5134[2983]), 0), GetI(GetC(D_5126, "head", ref _ic5134[2984]), 1), GetI(GetC(D_5126, "head", ref _ic5134[2985]), 2), (GetI(GetC(D_5126, "head", ref _ic5134[2986]), 3) is var _t5622 && Truthy(_t5622) ? _t5622 : GetI(GetC(D_5126, "head", ref _ic5134[2987]), 2)), ((V)(0D)), ((V)(16D)))), (SEq(GetC(D_5126, "muzzle", ref _ic5134[2990]), V.Null) ? Arr() : CallSpread(ellS_22, V.Undef, new ArrBuilder().Spread(InvokeC((GetC(D_5126, "muzzle", ref _ic5134[2989]) is var _t5623 && Truthy(_t5623) ? _t5623 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D)))), "slice", ref _mc5139[691], ((V)(0D)), ((V)(4D)))).Add(((V)(0D))).Add(((V)(12D))).V)), (Truthy(GetC(D_5126, "mane", ref _ic5134[2993])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5126, "mane", ref _ic5134[2991]), "d", ref _ic5134[2992])) : V.Null), (Truthy((GetC(D_5126, "mane", ref _ic5134[3000]) is var _t5721 && !Truthy(_t5721) ? _t5721 : GetC(GetC(D_5126, "mane", ref _ic5134[3001]), "spiky", ref _ic5134[3002]))) ? Call(Fn((V _arrowThis5630, int _argc5624, V _a5626, V _a5627, V _a5628, V _a5629, V[] _rest5625) => {
MC[] _mc5651 = _mc;
IC[] _ic5641 = _ic;
V C_5631 = default;
V P_5632 = default;
double avg_5633 = 0;
V tips_5634 = default;
V vals_5635 = default;
double rt_5636 = 0;
double rb_5637 = 0;
V n_5638 = default;
V th_5639 = default;
V list_5640 = default;
C_5631 = (GetC(GetC(D_5126, "mane", ref _ic5641[2994]), "c", ref _ic5641[2995]) is var _t5642 && Truthy(_t5642) ? _t5642 : Arr(GetI(GetC(D_5126, "head", ref _ic5641[2996]), 0), GetI(GetC(D_5126, "head", ref _ic5641[2997]), 1)));
P_5632 = InvokeC(Call(flat_29, V.Undef, Call(parsePath_21, V.Undef, GetC(GetC(D_5126, "mane", ref _ic5641[2998]), "d", ref _ic5641[2999])), ((V)(1D))), "map", ref _mc5651[692], FnTup((V _arrowThis5650, int _argc5643, V p_5649, V _a5646, V _a5647, V _a5648, V[] _rest5644) => {
return new Tup(((V)(FdLibm.Atan2((ToNum(GetI(p_5649, 1)) - ToNum(GetI(C_5631, 1))), (ToNum(GetI(p_5649, 0)) - ToNum(GetI(C_5631, 0)))))), ((V)(Hypot((ToNum(GetI(p_5649, 0)) - ToNum(GetI(C_5631, 0))), (ToNum(GetI(p_5649, 1)) - ToNum(GetI(C_5631, 1)))))));
}, 1, "", true));
avg_5633 = (ToNum(InvokeC(P_5632, "reduce", ref _mc5651[693], Fn((V _arrowThis5660, int _argc5652, V a_5658, V q_5659, V _a5656, V _a5657, V[] _rest5653) => {
return Add(a_5658, GetI(q_5659, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_5632)));
tips_5634 = InvokeC(P_5632, "filter", ref _mc5651[694], Fn((V _arrowThis5668, int _argc5661, V q_5667, V _a5664, V _a5665, V _a5666, V[] _rest5662) => {
return (GtN(GetI(q_5667, 1), avg_5633) ? V.True : V.False);
}, 1, "", true));
vals_5635 = InvokeC(P_5632, "filter", ref _mc5651[695], Fn((V _arrowThis5676, int _argc5669, V q_5675, V _a5672, V _a5673, V _a5674, V[] _rest5670) => {
return (LeN(GetI(q_5675, 1), avg_5633) ? V.True : V.False);
}, 1, "", true));
rt_5636 = (ToNum(InvokeC(tips_5634, "reduce", ref _mc5651[696], Fn((V _arrowThis5685, int _argc5677, V a_5683, V q_5684, V _a5681, V _a5682, V[] _rest5678) => {
return Add(a_5683, GetI(q_5684, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(tips_5634)));
rb_5637 = (ToNum(InvokeC(vals_5635, "reduce", ref _mc5651[697], Fn((V _arrowThis5694, int _argc5686, V a_5692, V q_5693, V _a5690, V _a5691, V[] _rest5687) => {
return Add(a_5692, GetI(q_5693, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(vals_5635)));
n_5638 = GetLen(tips_5634);
th_5639 = InvokeC(tips_5634, "map", ref _mc5651[698], Fn((V _arrowThis5702, int _argc5695, V q_5701, V _a5698, V _a5699, V _a5700, V[] _rest5696) => {
return GetI(q_5701, 0);
}, 1, "", true));
list_5640 = Arr();
InvokeC(Arr(Arr(((V)(90D)), ((V)(1D)), ((V)(0D))), Arr(((V)(58D)), ((V)(0.8)), ((V)(0.5))), Arr(((V)(28D)), ((V)(0.45)), ((V)(0D)))), "forEach", ref _mc5651[700], Fn((V _arrowThis5716, int _argc5703, V _a5705, V _a5706, V _a5707, V _a5708, V[] _rest5704) => {
MC[] _mc5720 = _mc;
double m_5717 = 0;
V tq_5711 = default;
V f_5713 = default;
V off_5715 = default;
{ V _t5709 = ListOf(_a5705);
{ V _t5710 = GetIdx(_t5709, 0D);
tq_5711 = _t5710; }
{ V _t5712 = GetIdx(_t5709, 1D);
f_5713 = _t5712; }
{ V _t5714 = GetIdx(_t5709, 2D);
off_5715 = _t5714; }
}
m_5717 = Max(3D, Round((ToNum(n_5638) * ToNum(f_5713))));
{
double k_5718 = 0;
k_5718 = 0D;
while (true) {
if (!((k_5718 < m_5717))) break;
PushC(list_5640, ref _mc5720[699], Lit(ref _sh[141], _ln[141], ((V)((ToNum(tq_5711) * D2R_11))), Add(((V)(((ToNum(Add(((V)(k_5718)), off_5715)) / m_5717) * TAU_12))), (SEqN(f_5713, 1D) ? GetI(th_5639, 0) : ((V)(0D))))));
k_5718++;
}
}
return default;
}, 1, "", true));
PushC(list_5640, ref _mc5651[701], Lit(ref _sh[142], _ln[142], ((V)(0D)), ((V)(0D))));
return Lit(ref _sh[143], _ln[143], C_5631, ((V)(rt_5636)), ((V)(rb_5637)), ((V)(((rb_5637 * FdLibm.Sin((System.Math.PI / ToNum(n_5638)))) * 1.05))), list_5640);
return default;
}, 0, "", true), V.Undef) : V.Null), InvokeC((GetC(D_5126, "headExtra", ref _ic5134[3004]) is var _t5731 && Truthy(_t5731) ? _t5731 : Arr()), "map", ref _mc5139[702], Fn((V _arrowThis5729, int _argc5722, V h_5728, V _a5725, V _a5726, V _a5727, V[] _rest5723) => {
IC[] _ic5730 = _ic;
return Call(parsePath_21, V.Undef, GetC(h_5728, "d", ref _ic5730[3003]));
}, 1, "", true)), InvokeC((GetC(D_5126, "crown", ref _ic5134[3006]) is var _t5741 && Truthy(_t5741) ? _t5741 : Arr()), "map", ref _mc5139[703], Fn((V _arrowThis5739, int _argc5732, V h_5738, V _a5735, V _a5736, V _a5737, V[] _rest5733) => {
IC[] _ic5740 = _ic;
return Call(parsePath_21, V.Undef, GetC(h_5738, "d", ref _ic5740[3005]));
}, 1, "", true)), InvokeC((GetC(D_5126, "pup", ref _ic5134[3008]) is var _t5751 && Truthy(_t5751) ? _t5751 : Arr()), "map", ref _mc5139[704], Fn((V _arrowThis5749, int _argc5742, V h_5748, V _a5745, V _a5746, V _a5747, V[] _rest5743) => {
IC[] _ic5750 = _ic;
return Call(parsePath_21, V.Undef, GetC(h_5748, "d", ref _ic5750[3007]));
}, 1, "", true)), (SEq(GetC(D_5126, "nose", ref _ic5134[3010]), V.Null) ? Arr() : CallSpread(ellS_22, V.Undef, new ArrBuilder().Spread((GetC(D_5126, "nose", ref _ic5134[3009]) is var _t5752 && Truthy(_t5752) ? _t5752 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))))).Add(((V)(0D))).Add(((V)(8D))).V)), (Truthy(GetC(D_5126, "noseHL", ref _ic5134[3012])) ? CallSpread(ellS_22, V.Undef, new ArrBuilder().Spread(GetC(D_5126, "noseHL", ref _ic5134[3011])).Add(((V)(0D))).Add(((V)(6D))).V) : V.Null), (Truthy(GetC(D_5126, "bellyD", ref _ic5134[3020])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5126, "bellyD", ref _ic5134[3013]), "d", ref _ic5134[3014])) : (Truthy(GetC(D_5126, "belly", ref _ic5134[3019])) ? Call(ellS_22, V.Undef, GetI(GetC(D_5126, "belly", ref _ic5134[3015]), 0), GetI(GetC(D_5126, "belly", ref _ic5134[3016]), 1), GetI(GetC(D_5126, "belly", ref _ic5134[3017]), 2), GetI(GetC(D_5126, "belly", ref _ic5134[3018]), 3), ((V)(0D)), ((V)(12D))) : V.Null)), (Truthy(GetC(D_5126, "collar", ref _ic5134[3023])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5126, "collar", ref _ic5134[3021]), "d", ref _ic5134[3022])) : V.Null), InvokeC((GetC(D_5126, "faceExtra", ref _ic5134[3025]) is var _t5762 && Truthy(_t5762) ? _t5762 : Arr()), "map", ref _mc5139[705], Fn((V _arrowThis5760, int _argc5753, V fe_5759, V _a5756, V _a5757, V _a5758, V[] _rest5754) => {
IC[] _ic5761 = _ic;
return Call(parsePath_21, V.Undef, GetC(fe_5759, "d", ref _ic5761[3024]));
}, 1, "", true)), InvokeC((GetC(D_5126, "faceExtra", ref _ic5134[3033]) is var _t5797 && Truthy(_t5797) ? _t5797 : Arr()), "map", ref _mc5139[708], Fn((V _arrowThis5770, int _argc5763, V fe_5769, V _a5766, V _a5767, V _a5768, V[] _rest5764) => {
MC[] _mc5787 = _mc;
IC[] _ic5786 = _ic;
V P_5771 = default;
V hx_5772 = default;
V hy_5773 = default;
V rx_5774 = default;
V ry_5775 = default;
P_5771 = InvokeC(Call(parsePath_21, V.Undef, GetC(fe_5769, "d", ref _ic5786[3027])), "flatMap", ref _mc5787[706], Fn((V _arrowThis5783, int _argc5776, V g_5782, V _a5779, V _a5780, V _a5781, V[] _rest5777) => {
IC[] _ic5784 = _ic;
return (GetC(g_5782, "p", ref _ic5784[3026]) is var _t5785 && Truthy(_t5785) ? _t5785 : Arr());
}, 1, "", true));
hx_5772 = GetI(GetC(D_5126, "head", ref _ic5786[3028]), 0);
hy_5773 = GetI(GetC(D_5126, "head", ref _ic5786[3029]), 1);
rx_5774 = GetI(GetC(D_5126, "head", ref _ic5786[3030]), 2);
ry_5775 = (GetI(GetC(D_5126, "head", ref _ic5786[3031]), 3) is var _t5788 && Truthy(_t5788) ? _t5788 : GetI(GetC(D_5126, "head", ref _ic5786[3032]), 2));
return InvokeC(P_5771, "some", ref _mc5787[707], Fn((V _arrowThis5796, int _argc5789, V p_5795, V _a5792, V _a5793, V _a5794, V[] _rest5790) => {
return (((Pow(((ToNum(GetI(p_5795, 0)) - ToNum(hx_5772)) / ToNum(rx_5774)), 2D) + Pow(((ToNum(GetI(p_5795, 1)) - ToNum(hy_5773)) / ToNum(ry_5775)), 2D)) > 0.8) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true)), InvokeC((GetC(D_5126, "faceExtra", ref _ic5134[3036]) is var _t5837 && Truthy(_t5837) ? _t5837 : Arr()), "map", ref _mc5139[712], FnTup((V _arrowThis5805, int _argc5798, V fe_5804, V _a5801, V _a5802, V _a5803, V[] _rest5799) => {
MC[] _mc5818 = _mc;
IC[] _ic5817 = _ic;
V P_5806 = default;
P_5806 = InvokeC(Call(parsePath_21, V.Undef, GetC(fe_5804, "d", ref _ic5817[3035])), "flatMap", ref _mc5818[709], Fn((V _arrowThis5814, int _argc5807, V g_5813, V _a5810, V _a5811, V _a5812, V[] _rest5808) => {
IC[] _ic5815 = _ic;
return (GetC(g_5813, "p", ref _ic5815[3034]) is var _t5816 && Truthy(_t5816) ? _t5816 : Arr());
}, 1, "", true));
return new Tup(((V)((ToNum(InvokeC(P_5806, "reduce", ref _mc5818[710], Fn((V _arrowThis5827, int _argc5819, V a_5825, V p_5826, V _a5823, V _a5824, V[] _rest5820) => {
return Add(a_5825, GetI(p_5826, 0));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_5806))))), ((V)((ToNum(InvokeC(P_5806, "reduce", ref _mc5818[711], Fn((V _arrowThis5836, int _argc5828, V a_5834, V p_5835, V _a5832, V _a5833, V[] _rest5829) => {
return Add(a_5834, GetI(p_5835, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_5806))))));
return default;
}, 1, "", true)), InvokeC(GetC(D_5126, "feet", ref _ic5134[3037]), "map", ref _mc5139[713], Fn((V _arrowThis5849, int _argc5838, V _a5840, V _a5841, V _a5842, V _a5843, V[] _rest5839) => {
V x_5846 = default;
V y_5848 = default;
{ V _t5844 = ListOf(_a5840);
{ V _t5845 = GetIdx(_t5844, 0D);
x_5846 = _t5845; }
{ V _t5847 = GetIdx(_t5844, 1D);
y_5848 = _t5847; }
}
return Lit(ref _sh[144], _ln[144], x_5846, y_5848);
}, 1, "", true)), (Truthy(GetC(D_5126, "web", ref _ic5134[3040])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5126, "web", ref _ic5134[3038]), "d", ref _ic5134[3039])) : V.Null), (Truthy(GetC(D_5126, "wing", ref _ic5134[3043])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5126, "wing", ref _ic5134[3041]), "d", ref _ic5134[3042])) : V.Null), (Truthy((GetC(D_5126, "wing", ref _ic5134[3046]) is var _t5850 && !Truthy(_t5850) ? _t5850 : GetC(GetC(D_5126, "wing", ref _ic5134[3047]), "f", ref _ic5134[3048]))) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5126, "wing", ref _ic5134[3044]), "f", ref _ic5134[3045])) : V.Null), (Truthy((GetC(D_5126, "web", ref _ic5134[3051]) is var _t5851 && !Truthy(_t5851) ? _t5851 : GetC(GetC(D_5126, "web", ref _ic5134[3052]), "toes", ref _ic5134[3053]))) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5126, "web", ref _ic5134[3049]), "toes", ref _ic5134[3050])) : V.Null), InvokeC(GetC(D_5126, "ears", ref _ic5134[3063]), "map", ref _mc5139[714], Fn((V _arrowThis5859, int _argc5852, V e_5858, V _a5855, V _a5856, V _a5857, V[] _rest5853) => {
IC[] _ic5864 = _ic;
double vx_5860 = 0;
double vy_5861 = 0;
double len_5862 = 0;
V q_5863 = default;
vx_5860 = (ToNum(GetI(GetC(e_5858, "tip", ref _ic5864[3054]), 0)) - ToNum(GetI(GetC(e_5858, "pivot", ref _ic5864[3055]), 0)));
vy_5861 = (ToNum(GetI(GetC(e_5858, "tip", ref _ic5864[3056]), 1)) - ToNum(GetI(GetC(e_5858, "pivot", ref _ic5864[3057]), 1)));
len_5862 = Hypot(vx_5860, vy_5861);
q_5863 = Object_assign(NewObj(0).V, e_5858, Lit(ref _sh[145], _ln[145], Call(parsePath_21, V.Undef, GetC(e_5858, "d", ref _ic5864[3058])), (Truthy(GetC(e_5858, "inner", ref _ic5864[3060])) ? Call(parsePath_21, V.Undef, GetC(e_5858, "inner", ref _ic5864[3059])) : V.Null), ((V)((vx_5860 / len_5862))), ((V)((vy_5861 / len_5862))), ((V)(len_5862))));
SetC(q_5863, "S", Call(earSec_34, V.Undef, q_5863, Call(flat_29, V.Undef, GetC(q_5863, "o", ref _ic5864[3061]), ((V)(14D)))), ref _ic5864[3062]);
return q_5863;
return default;
}, 1, "", true)), InvokeC(GetC(D_5126, "arms", ref _ic5134[3069]), "map", ref _mc5139[715], Fn((V _arrowThis5872, int _argc5865, V a_5871, V _a5868, V _a5869, V _a5870, V[] _rest5866) => {
IC[] _ic5873 = _ic;
return Object_assign(NewObj(0).V, a_5871, Lit(ref _sh[146], _ln[146], Call(ellS_22, V.Undef, GetI(GetC(a_5871, "e", ref _ic5873[3064]), 0), GetI(GetC(a_5871, "e", ref _ic5873[3065]), 1), GetI(GetC(a_5871, "e", ref _ic5873[3066]), 2), GetI(GetC(a_5871, "e", ref _ic5873[3067]), 3), GetI(GetC(a_5871, "e", ref _ic5873[3068]), 4), ((V)(8D)))));
}, 1, "", true)), (Truthy((GetC(D_5126, "tail3", ref _ic5134[3073]) is var _t5946 && !Truthy(_t5946) ? _t5946 : (GtN(GetLen(GetC(D_5126, "tail3", ref _ic5134[3074])), 4D) ? V.True : V.False))) ? Call(Fn((V _arrowThis5880, int _argc5874, V _a5876, V _a5877, V _a5878, V _a5879, V[] _rest5875) => {
IC[] _ic5885 = _ic;
V Q_5881 = default;
double m_5882 = 0;
double n_5883 = 0;
V cr_5884 = default;
Q_5881 = GetC(D_5126, "tail3", ref _ic5885[3070]);
m_5882 = (ToNum(GetLen(Q_5881)) - 1D);
n_5883 = (m_5882 * 4D);
cr_5884 = Fn((V _arrowThis5897, int _argc5886, V p0_5892, V p1_5893, V p2_5894, V p3_5895, V[] _rest5887) => {
V t_5896 = default;
t_5896 = (_argc5886 > 4 ? _rest5887[0] : V.Undef);
return ((V)((0.5 * ((((2D * ToNum(p1_5893)) + ((ToNum(p2_5894) - ToNum(p0_5892)) * ToNum(t_5896))) + ((((((2D * ToNum(p0_5892)) - (5D * ToNum(p1_5893))) + (4D * ToNum(p2_5894))) - ToNum(p3_5895)) * ToNum(t_5896)) * ToNum(t_5896))) + (((ToNum(Add(((V)((((3D * ToNum(p1_5893)) - ToNum(p0_5892)) - (3D * ToNum(p2_5894))))), p3_5895)) * ToNum(t_5896)) * ToNum(t_5896)) * ToNum(t_5896))))));
}, 5, "", true);
return Array_from(Lit(ref _sh[147], _ln[147], ((V)((n_5883 + 1D)))), Fn((V _arrowThis5906, int _argc5898, V __5904, V i_5905, V _a5902, V _a5903, V[] _rest5899) => {
double u_5907 = 0;
double j_5908 = 0;
double t_5909 = 0;
V A_5910 = default;
V B_5911 = default;
V C_5912 = default;
V E2_5913 = default;
u_5907 = Min((ToNum(i_5905) / 4D), (m_5882 - 0.000001));
j_5908 = System.Math.Floor(u_5907);
t_5909 = (u_5907 - j_5908);
A_5910 = GetIdx(Q_5881, Max(0D, (j_5908 - 1D)));
B_5911 = GetIdx(Q_5881, j_5908);
C_5912 = GetIdx(Q_5881, (j_5908 + 1D));
E2_5913 = GetIdx(Q_5881, Min(m_5882, (j_5908 + 2D)));
return Arr(Call(cr_5884, V.Undef, GetI(A_5910, 0), GetI(B_5911, 0), GetI(C_5912, 0), GetI(E2_5913, 0), ((V)(t_5909))), Call(cr_5884, V.Undef, GetI(A_5910, 1), GetI(B_5911, 1), GetI(C_5912, 1), GetI(E2_5913, 1), ((V)(t_5909))), ((V)((ToNum(i_5905) / n_5883))), Call(cr_5884, V.Undef, GetI(A_5910, 2), GetI(B_5911, 2), GetI(C_5912, 2), GetI(E2_5913, 2), ((V)(t_5909))));
return default;
}, 2, "", true));
return default;
}, 0, "", true), V.Undef) : (Truthy(GetC(D_5126, "tail3", ref _ic5134[3072])) ? Array_from(Lit(ref _sh[148], _ln[148], ((V)(16D))), Fn((V _arrowThis5922, int _argc5914, V __5920, V i_5921, V _a5918, V _a5919, V[] _rest5915) => {
IC[] _ic5929 = _ic;
double s_5923 = 0;
V a_5924 = default;
V b_5925 = default;
V c_5926 = default;
V d_5927 = default;
s_5923 = (ToNum(i_5921) / 15D);
{ V _t5928 = GetC(D_5126, "tail3", ref _ic5929[3071]);
{ V _t5930 = ListOf(_t5928);
{ V _t5931 = GetIdx(_t5930, 0D);
a_5924 = _t5931; }
{ V _t5932 = GetIdx(_t5930, 1D);
b_5925 = _t5932; }
{ V _t5933 = GetIdx(_t5930, 2D);
c_5926 = _t5933; }
{ V _t5934 = GetIdx(_t5930, 3D);
d_5927 = _t5934; }
} }
return Arr(Call(cub_5152, V.Undef, GetI(a_5924, 0), GetI(b_5925, 0), GetI(c_5926, 0), GetI(d_5927, 0), ((V)(s_5923))), Call(cub_5152, V.Undef, GetI(a_5924, 1), GetI(b_5925, 1), GetI(c_5926, 1), GetI(d_5927, 1), ((V)(s_5923))), ((V)(s_5923)), Call(cub_5152, V.Undef, GetI(a_5924, 2), GetI(b_5925, 2), GetI(c_5926, 2), GetI(d_5927, 2), ((V)(s_5923))));
return default;
}, 2, "", true)) : Array_from(Lit(ref _sh[149], _ln[149], ((V)(14D))), Fn((V _arrowThis5943, int _argc5935, V __5941, V i_5942, V _a5939, V _a5940, V[] _rest5936) => {
double s_5944 = 0;
double ins_5945 = 0;
s_5944 = (ToNum(i_5942) / 13D);
ins_5945 = ((1D - H394((s_5944 / 0.18))) * 3.2);
return Arr(((V)((ToNum(Call(cub_5152, V.Undef, GetI(t0_5148, 0), GetI(t1_5149, 0), GetI(t2_5150, 0), GetI(t3_5151, 0), ((V)(s_5944)))) - ins_5945))), Add(Call(cub_5152, V.Undef, GetI(t0_5148, 1), GetI(t1_5149, 1), GetI(t2_5150, 1), GetI(t3_5151, 1), ((V)(s_5944))), ((V)((ins_5945 * 0.25)))), ((V)(s_5944)), ((V)(((-9D) - (9D * Pow(s_5944, 0.9))))));
return default;
}, 2, "", true)))), Call(parsePath_21, V.Undef, GetC(D_5126, "stripes", ref _ic5134[3075])), Call(parsePath_21, V.Undef, GetC(D_5126, "back", ref _ic5134[3076])), InvokeC(GetC(D_5126, "whiskers", ref _ic5134[3077]), "map", ref _mc5139[716], parsePath_21), InvokeC((GetC(D_5126, "tufts", ref _ic5134[3079]) is var _t5956 && Truthy(_t5956) ? _t5956 : Arr()), "map", ref _mc5139[717], Fn((V _arrowThis5954, int _argc5947, V t_5953, V _a5950, V _a5951, V _a5952, V[] _rest5948) => {
IC[] _ic5955 = _ic;
return Call(parsePath_21, V.Undef, GetC(t_5953, "d", ref _ic5955[3078]));
}, 1, "", true)), InvokeC((GetC(D_5126, "crest", ref _ic5134[3081]) is var _t5966 && Truthy(_t5966) ? _t5966 : Arr()), "map", ref _mc5139[718], Fn((V _arrowThis5964, int _argc5957, V c_5963, V _a5960, V _a5961, V _a5962, V[] _rest5958) => {
IC[] _ic5965 = _ic;
return Call(parsePath_21, V.Undef, GetC(c_5963, "d", ref _ic5965[3080]));
}, 1, "", true))), ref _ic5134[3082]);
if (Truthy(((GetC(D_5126, "mane", ref _ic5134[3083]) is var _t5967 && !Truthy(_t5967) ? _t5967 : GetC(GetC(D_5126, "mane", ref _ic5134[3084]), "hog", ref _ic5134[3085])) is var _t5968 && !Truthy(_t5968) ? _t5968 : GetC(GetC(GetC(D_5126, "mane", ref _ic5134[3086]), "hog", ref _ic5134[3087]), "coat", ref _ic5134[3088])))) {
V K_5969 = default;
V CT_5970 = default;
V HF_5971 = default;
V sa_5972 = default;
V pool_5973 = default;
V mB_5974 = default;
V back_5975 = default;
V mBF_5976 = default;
V bodyF_5977 = default;
V mHF_5978 = default;
V headF_5979 = default;
K_5969 = SetC(GetC(I_5129, "RG", ref _ic5134[3089]), "coat", Call(coatBuild_66, V.Undef, D_5126), ref _ic5134[3090]);
CT_5970 = GetC(GetC(GetC(D_5126, "mane", ref _ic5134[3091]), "hog", ref _ic5134[3092]), "coat", ref _ic5134[3093]);
HF_5971 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5127).S(")").End()));
sa_5972 = Lit(ref _sh[151], _ln[151], HF_5971, ((GetC(CT_5970, "stroke", ref _ic5134[3094]) is var _t5980 && Truthy(_t5980) ? _t5980 : GetC(GetC(D_5126, "mane", ref _ic5134[3095]), "stroke", ref _ic5134[3096])) is var _t5981 && Truthy(_t5981) ? _t5981 : ((V)("none"))), (!GetC(CT_5970, "sw", ref _ic5134[3100]).IsNullish ? GetC(CT_5970, "sw", ref _ic5134[3097]) : (GetC(GetC(D_5126, "mane", ref _ic5134[3098]), "sw", ref _ic5134[3099]) is var _t5982 && Truthy(_t5982) ? _t5982 : ((V)(0D)))), ((V)("round")), ((V)("round")));
pool_5973 = Fn((V _arrowThis5991, int _argc5983, V par_5989, V n_5990, V _a5987, V _a5988, V[] _rest5984) => {
return Array_from(Lit(ref _sh[152], _ln[152], n_5990), Fn((V _arrowThis5998, int _argc5992, V _a5994, V _a5995, V _a5996, V _a5997, V[] _rest5993) => {
IC[] _ic6000 = _ic;
V g_5999 = default;
g_5999 = Call(mk_35, V.Undef, ((V)("g")), NewObj(0).V, par_5989);
Call(mk_35, V.Undef, ((V)("path")), sa_5972, g_5999);
Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[153], _ln[153], (GetC(CT_5970, "tip", ref _ic6000[3101]) is var _t6001 && Truthy(_t6001) ? _t6001 : ((V)("#f3e2c4"))), ((V)("none"))), g_5999);
return g_5999;
return default;
}, 0, "", true));
}, 2, "", true);
SetC(GetC(GetC(E_5145, "mane", ref _ic5134[3102]), "style", ref _ic5134[3103]), "display", ((V)("none")), ref _ic5134[3104]);
mB_5974 = Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[154], _ln[154], HF_5971), GetC(pg_5144, "mane", ref _ic5134[3105]));
back_5975 = Call(pool_5973, V.Undef, GetC(pg_5144, "mane", ref _ic5134[3106]), GetLen(GetC(K_5969, "sp", ref _ic5134[3107])));
mBF_5976 = Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[155], _ln[155], HF_5971), GetC(pg_5144, "coatB", ref _ic5134[3108]));
bodyF_5977 = Call(pool_5973, V.Undef, GetC(pg_5144, "coatB", ref _ic5134[3109]), GetC(K_5969, "nB", ref _ic5134[3110]));
mHF_5978 = Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[156], _ln[156], HF_5971), GetC(pg_5144, "maneF", ref _ic5134[3111]));
headF_5979 = Call(pool_5973, V.Undef, GetC(pg_5144, "maneF", ref _ic5134[3112]), GetC(K_5969, "nH", ref _ic5134[3113]));
SetC(E_5145, "coat", Lit(ref _sh[157], _ln[157], mB_5974, back_5975, mBF_5976, bodyF_5977, mHF_5978, headF_5979), ref _ic5134[3114]);
} else {
if (Truthy((GetC(D_5126, "mane", ref _ic5134[3115]) is var _t6002 && !Truthy(_t6002) ? _t6002 : GetC(GetC(D_5126, "mane", ref _ic5134[3116]), "hog", ref _ic5134[3117])))) {
V n_6003 = default;
V HF_6004 = default;
V sa_6005 = default;
V pool_6006 = default;
SetC(GetC(I_5129, "RG", ref _ic5134[3118]), "hog", Call(hogBuild_67, V.Undef, D_5126), ref _ic5134[3119]);
n_6003 = GetLen(GetC(GetC(GetC(I_5129, "RG", ref _ic5134[3120]), "hog", ref _ic5134[3121]), "sp", ref _ic5134[3122]));
HF_6004 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5127).S(")").End()));
sa_6005 = Lit(ref _sh[158], _ln[158], HF_6004, (GetC(GetC(D_5126, "mane", ref _ic5134[3123]), "stroke", ref _ic5134[3124]) is var _t6007 && Truthy(_t6007) ? _t6007 : ((V)("none"))), (GetC(GetC(D_5126, "mane", ref _ic5134[3125]), "sw", ref _ic5134[3126]) is var _t6008 && Truthy(_t6008) ? _t6008 : ((V)(0D))), ((V)("round")), ((V)("round")));
pool_6006 = Fn((V _arrowThis6016, int _argc6009, V par_6015, V _a6012, V _a6013, V _a6014, V[] _rest6010) => {
return Array_from(Lit(ref _sh[159], _ln[159], n_6003), Fn((V _arrowThis6023, int _argc6017, V _a6019, V _a6020, V _a6021, V _a6022, V[] _rest6018) => {
return Call(mk_35, V.Undef, ((V)("path")), sa_6005, par_6015);
}, 0, "", true));
}, 1, "", true);
SetC(GetC(GetC(E_5145, "mane", ref _ic5134[3127]), "style", ref _ic5134[3128]), "display", ((V)("none")), ref _ic5134[3129]);
SetC(E_5145, "hog", Lit(ref _sh[162], _ln[162], Call(pool_6006, V.Undef, GetC(pg_5144, "mane", ref _ic5134[3130])), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[160], _ln[160], HF_6004), GetC(pg_5144, "mane", ref _ic5134[3131])), Call(pool_6006, V.Undef, GetC(pg_5144, "mane", ref _ic5134[3132])), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[161], _ln[161], HF_6004), GetC(pg_5144, "maneF", ref _ic5134[3133])), Call(pool_6006, V.Undef, GetC(pg_5144, "maneF", ref _ic5134[3134]))), ref _ic5134[3135]);
}
}
}
loc_5132 = Fn((V _arrowThis6031, int _argc6024, V e_6030, V _a6027, V _a6028, V _a6029, V[] _rest6025) => {
MC[] _mc6033 = _mc;
IC[] _ic6034 = _ic;
V r_6032 = default;
r_6032 = InvokeC(wrap_5130, "getBoundingClientRect", ref _mc6033[719]);
return Lit(ref _sh[163], _ln[163], r_6032, ((V)((((ToNum(GetC(e_6030, "clientX", ref _ic6034[3136])) - ToNum(GetC(r_6032, "left", ref _ic6034[3137]))) / ToNum(GetC(r_6032, "width", ref _ic6034[3138]))) * 100D))), ((V)((((ToNum(GetC(e_6030, "clientY", ref _ic6034[3139])) - ToNum(GetC(r_6032, "top", ref _ic6034[3140]))) / ToNum(GetC(r_6032, "height", ref _ic6034[3141]))) * 100D))));
return default;
}, 1, "", true);
InvokeC(wrap_5130, "addEventListener", ref _mc5139[720], ((V)("pointermove")), Fn((V _arrowThis6042, int _argc6035, V e_6041, V _a6038, V _a6039, V _a6040, V[] _rest6036) => {
IC[] _ic6044 = _ic;
V p_6043 = default;
p_6043 = Call(loc_5132, V.Undef, e_6041);
SetC(I_5129, "ptr", Lit(ref _sh[164], _ln[164], ((V)(H396(((ToNum(GetC(p_6043, "x", ref _ic6044[3142])) - 50D) / 42D), (-1D), 1D))), ((V)(H396(((ToNum(GetC(p_6043, "y", ref _ic6044[3143])) - 46D) / 42D), (-1D), 1D)))), ref _ic6044[3144]);
if (Truthy(GetC(I_5129, "down", ref _ic6044[3145]))) {
double dx_6045 = 0;
dx_6045 = (ToNum(GetC(e_6041, "clientX", ref _ic6044[3146])) - ToNum(GetC(GetC(I_5129, "down", ref _ic6044[3147]), "cx", ref _ic6044[3148])));
if (((!(Truthy(GetC(I_5129, "drag", ref _ic6044[3149]))) && !(Truthy(GetC(I_5129, "press", ref _ic6044[3150])))) && (System.Math.Abs(dx_6045) > 10D))) {
SetC(I_5129, "drag", (true ? V.True : V.False), ref _ic6044[3151]);
Call(GV("clearTimeout", ref _ic6044[3154]), V.Undef, GetC(I_5129, "ht", ref _ic6044[3153]));
SetC(I_5129, "spinTw", V.Null, ref _ic6044[3155]);
SetC(I_5129, "spin0", GetC(I_5129, "spinOff", ref _ic6044[3156]), ref _ic6044[3157]);
}
if (Truthy(GetC(I_5129, "drag", ref _ic6044[3158]))) {
SetC(I_5129, "spinOff", Add(GetC(I_5129, "spin0", ref _ic6044[3159]), ((V)(((dx_6045 / ToNum(GetC(GetC(p_6043, "r", ref _ic6044[3160]), "width", ref _ic6044[3161]))) * 360D)))), ref _ic6044[3162]);
}
}
return default;
}, 1, "", true));
InvokeC(wrap_5130, "addEventListener", ref _mc5139[721], ((V)("pointerleave")), Fn((V _arrowThis6052, int _argc6046, V _a6048, V _a6049, V _a6050, V _a6051, V[] _rest6047) => {
IC[] _ic6053 = _ic;
SetC(I_5129, "ptr", V.Null, ref _ic6053[3163]);
return default;
}, 0, "", true));
InvokeC(wrap_5130, "addEventListener", ref _mc5139[726], ((V)("pointerdown")), Fn((V _arrowThis6061, int _argc6054, V e_6060, V _a6057, V _a6058, V _a6059, V[] _rest6055) => {
MC[] _mc6065 = _mc;
IC[] _ic6064 = _ic;
V p_6062 = default;
V n_6063 = default;
try {
InvokeC(wrap_5130, "setPointerCapture", ref _mc6065[722], GetC(e_6060, "pointerId", ref _ic6064[3164]));
} catch (System.Exception _ex6066) {
V x_6067 = default;
x_6067 = Caught(_ex6066);

}
p_6062 = Call(loc_5132, V.Undef, e_6060);
n_6063 = InvokeC(GV("performance", ref _ic6064[3165]), "now", ref _mc6065[723]);
if (!SEqS(GetC(GetC(I_5129, "cur", ref _ic6064[3166]), "name", ref _ic6064[3167]), "idle")) {
Call(setState_48, V.Undef, I_5129, ((V)("idle")), n_6063);
}
SetC(I_5129, "down", Lit(ref _sh[165], _ln[165], GetC(e_6060, "clientX", ref _ic6064[3168]), GetC(p_6062, "x", ref _ic6064[3169]), GetC(p_6062, "y", ref _ic6064[3170])), ref _ic6064[3171]);
SetC(I_5129, "drag", (false ? V.True : V.False), ref _ic6064[3172]);
Call(GV("clearTimeout", ref _ic6064[3175]), V.Undef, GetC(I_5129, "ht", ref _ic6064[3174]));
SetC(I_5129, "ht", Call(GV("setTimeout", ref _ic6064[3186]), V.Undef, Fn((V _arrowThis6084, int _argc6078, V _a6080, V _a6081, V _a6082, V _a6083, V[] _rest6079) => {
MC[] _mc6087 = _mc;
IC[] _ic6085 = _ic;
if (Truthy((GetC(I_5129, "down", ref _ic6085[3181]) is var _t6086 && !Truthy(_t6086) ? _t6086 : (!(Truthy(GetC(I_5129, "drag", ref _ic6085[3182]))) ? V.True : V.False)))) {
SetC(I_5129, "press", (true ? V.True : V.False), ref _ic6085[3183]);
SetC(I_5129, "pressT", InvokeC(GV("performance", ref _ic6085[3184]), "now", ref _mc6087[725]), ref _ic6085[3185]);
}
return default;
}, 0, "", true), ((V)(170D))), ref _ic6064[3187]);
return default;
}, 1, "", true));
up_5133 = Fn((V _arrowThis6094, int _argc6088, V _a6090, V _a6091, V _a6092, V _a6093, V[] _rest6089) => {
MC[] _mc6097 = _mc;
IC[] _ic6096 = _ic;
V n_6095 = default;
if (!(Truthy(GetC(I_5129, "down", ref _ic6096[3188])))) {
return default;
}
Call(GV("clearTimeout", ref _ic6096[3191]), V.Undef, GetC(I_5129, "ht", ref _ic6096[3190]));
n_6095 = InvokeC(GV("performance", ref _ic6096[3192]), "now", ref _mc6097[727]);
if (Truthy(GetC(I_5129, "drag", ref _ic6096[3193]))) {
SetC(I_5129, "spinTw", Lit(ref _sh[166], _ln[166], GetC(I_5129, "spinOff", ref _ic6096[3194]), ((V)((Round((ToNum(GetC(I_5129, "spinOff", ref _ic6096[3195])) / 360D)) * 360D))), n_6095, ((V)(650D))), ref _ic6096[3196]);
} else {
if (Truthy(GetC(I_5129, "press", ref _ic6096[3197]))) {
V RS_6098 = default;
SetC(I_5129, "press", (false ? V.True : V.False), ref _ic6096[3198]);
RS_6098 = ((GetC(I_5129, "key", ref _ic6096[3199]) is var _t6099 && !Truthy(_t6099) ? _t6099 : GetK(REL_102, GetC(I_5129, "key", ref _ic6096[3200]))) is var _t6100 && Truthy(_t6100) ? _t6100 : RELEASE_42);
PushC(GetC(I_5129, "shots", ref _ic6096[3201]), ref _mc6097[728], Lit(ref _sh[167], _ln[167], RS_6098, n_6095));
InvokeC((GetC(RS_6098, "em", ref _ic6096[3202]) is var _t6109 && Truthy(_t6109) ? _t6109 : Arr()), "forEach", ref _mc6097[729], Fn((V _arrowThis6108, int _argc6101, V m_6107, V _a6104, V _a6105, V _a6106, V[] _rest6102) => {
return Call(emit_54, V.Undef, I_5129, GetI(m_6107, 0), GetI(m_6107, 1), GetI(m_6107, 2));
}, 1, "", true));
} else {
V nm_6110 = default;
nm_6110 = ((V)(JsStrBuf.Begin().S("poke_").V(Call(region_51, V.Undef, I_5129, GetC(GetC(I_5129, "down", ref _ic6096[3203]), "x", ref _ic6096[3204]), GetC(GetC(I_5129, "down", ref _ic6096[3205]), "y", ref _ic6096[3206]))).End()));
PushC(GetC(I_5129, "shots", ref _ic6096[3211]), ref _mc6097[730], Lit(ref _sh[168], _ln[168], DENT_47, n_6095, GetC(GetC(I_5129, "down", ref _ic6096[3207]), "x", ref _ic6096[3208]), GetC(GetC(I_5129, "down", ref _ic6096[3209]), "y", ref _ic6096[3210])));
if (Truthy(GetK(STATES_41, nm_6110))) {
V tp_6111 = default;
tp_6111 = GetC(GetK(STATES_41, nm_6110), "tap", ref _ic6096[3212]);
SetC(GetK(STATES_41, nm_6110), "tap", V.Null, ref _ic6096[3213]);
Call(setState_48, V.Undef, I_5129, nm_6110, n_6095);
SetC(GetK(STATES_41, nm_6110), "tap", tp_6111, ref _ic6096[3214]);
} else {
Call(poke_50, V.Undef, I_5129, GetC(GetC(I_5129, "down", ref _ic6096[3215]), "x", ref _ic6096[3216]), GetC(GetC(I_5129, "down", ref _ic6096[3217]), "y", ref _ic6096[3218]), n_6095);
}
}
}
SetC(I_5129, "down", V.Null, ref _ic6096[3219]);
SetC(I_5129, "drag", (false ? V.True : V.False), ref _ic6096[3220]);
return default;
}, 0, "", true);
InvokeC(wrap_5130, "addEventListener", ref _mc5139[731], ((V)("pointerup")), up_5133);
InvokeC(wrap_5130, "addEventListener", ref _mc5139[732], ((V)("pointercancel")), up_5133);
InvokeC(ALL_68, "add", ref _mc5139[733], I_5129);
Call(applyLook_89, V.Undef, I_5129);
Call(kick_73, V.Undef);
Call(tick_62, V.Undef, I_5129, now_5128, ((V)(0.016)));
return SetC(GetC(GV("window", ref _ic5134[3237]), "RiveRig", ref _ic5134[3238]), "_last", NewObj(7).Put("play", Fn((V _arrowThis6119, int _argc6112, V n_6118, V _a6115, V _a6116, V _a6117, V[] _rest6113) => {
MC[] _mc6121 = _mc;
IC[] _ic6120 = _ic;
return Call(setState_48, V.Undef, I_5129, n_6118, InvokeC(GV("performance", ref _ic6120[3221]), "now", ref _mc6121[734]));
}, 1, "play", true)).Put("ext", Fn((V _arrowThis6129, int _argc6122, V o_6128, V _a6125, V _a6126, V _a6127, V[] _rest6123) => {
IC[] _ic6130 = _ic;
SetC(I_5129, "ext", o_6128, ref _ic6130[3222]);
return default;
}, 1, "ext", true)).Put("light", Fn((V _arrowThis6138, int _argc6131, V L_6137, V _a6134, V _a6135, V _a6136, V[] _rest6132) => {
MC[] _mc6141 = _mc;
IC[] _ic6140 = _ic;
SetC(I_5129, "sceneL", (L_6137 is var _t6139 && Truthy(_t6139) ? _t6139 : V.Null), ref _ic6140[3223]);
Call(applyLook_89, V.Undef, I_5129);
Call(tick_62, V.Undef, I_5129, InvokeC(GV("performance", ref _ic6140[3224]), "now", ref _mc6141[735]), ((V)(0.016)));
return default;
}, 1, "light", true)).Put("destroy", Fn((V _arrowThis6148, int _argc6142, V _a6144, V _a6145, V _a6146, V _a6147, V[] _rest6143) => {
MC[] _mc6149 = _mc;
IC[] _ic6150 = _ic;
InvokeC(ALL_68, "delete", ref _mc6149[736], I_5129);
Call(GV("clearTimeout", ref _ic6150[3227]), V.Undef, GetC(I_5129, "ht", ref _ic6150[3226]));
SetC(host_5122, "innerHTML", ((V)("")), ref _ic6150[3228]);
return default;
}, 0, "destroy", true)).Put("_pose", Fn((V _arrowThis6159, int _argc6151, V name_6157, V t_6158, V _a6155, V _a6156, V[] _rest6152) => {
MC[] _mc6162 = _mc;
IC[] _ic6161 = _ic;
V n_6160 = default;
n_6160 = InvokeC(GV("performance", ref _ic6161[3229]), "now", ref _mc6162[737]);
SetC(I_5129, "cur", Lit(ref _sh[169], _ln[169], name_6157, ((V)((ToNum(n_6160) - ToNum(t_6158))))), ref _ic6161[3230]);
SetC(I_5129, "prev", V.Null, ref _ic6161[3231]);
SetC(I_5129, "shots", Arr(), ref _ic6161[3232]);
SetC(GetC(I_5129, "flw", ref _ic6161[3233]), "v", ((V)(0D)), ref _ic6161[3234]);
Call(tick_62, V.Undef, I_5129, n_6160, ((V)(0.016)));
return default;
}, 2, "_pose", true)).Getter("state", Fn((V _self6163, int _argc6164, V _a6166, V _a6167, V _a6168, V _a6169, V[] _rest6165) => {
IC[] _ic6170 = _ic;
if (_self6163.IsNullish) _self6163 = GlobalV;
return GetC(GetC(I_5129, "cur", ref _ic6170[3235]), "name", ref _ic6170[3236]);
return default;
}, 0, "state", false)).Put("_I", I_5129).V, ref _ic5134[3239]);
return default;
}, 3, "mount", false);
if (Truthy(GetC(GV("window", ref _ic6171[3240]), "RiveRig", ref _ic6171[3241]))) {
return default;
}
FAB_8 = V.Null;
NS_10 = ((V)("http://www.w3.org/2000/svg"));
D2R_11 = (System.Math.PI / 180D);
TAU_12 = (System.Math.PI * 2D);
clamp_13 = KnownFn(Fn((V _arrowThis6178, int _argc6172, V v_399, V a_397, V b_398, V _a6177, V[] _rest6173) => {
return ((V)(Max(ToNum(a_397), Min(ToNum(b_398), ToNum(v_399)))));
}, 3, "", true), 1);
r2_14 = KnownFn(Fn((V _arrowThis6185, int _argc6179, V n_401, V _a6182, V _a6183, V _a6184, V[] _rest6180) => {
return ((V)((Round((ToNum(n_401) * 100D)) / 100D)));
}, 1, "", true), 3);
lerp_15 = KnownFn(Fn((V _arrowThis6192, int _argc6186, V a_2270, V b_2271, V t_2272, V _a6191, V[] _rest6187) => {
return Add(a_2270, ((V)(((ToNum(b_2271) - ToNum(a_2270)) * ToNum(t_2272)))));
}, 3, "", true), 4);
SM_16 = KnownFn(Fn((V _arrowThis6199, int _argc6193, V x_395, V _a6196, V _a6197, V _a6198, V[] _rest6194) => {
x_395 = ((V)(H396(ToNum(x_395), 0D, 1D)));
return ((V)(((ToNum(x_395) * ToNum(x_395)) * (3D - (2D * ToNum(x_395))))));
return default;
}, 1, "", true), 2);
bez_17 = Fn((V _arrowThis6210, int _argc6200, V x1_6206, V y1_6207, V x2_6208, V y2_6209, V[] _rest6201) => {
double cx_6211 = 0;
double bx_6212 = 0;
double ax_6213 = 0;
double cy_6214 = 0;
double by_6215 = 0;
double ay_6216 = 0;
V X_6217 = default;
V dX_6218 = default;
V Y_6219 = default;
cx_6211 = (3D * ToNum(x1_6206));
bx_6212 = ((3D * (ToNum(x2_6208) - ToNum(x1_6206))) - cx_6211);
ax_6213 = ((1D - cx_6211) - bx_6212);
cy_6214 = (3D * ToNum(y1_6207));
by_6215 = ((3D * (ToNum(y2_6209) - ToNum(y1_6207))) - cy_6214);
ay_6216 = ((1D - cy_6214) - by_6215);
X_6217 = Fn((V _arrowThis6227, int _argc6220, V t_6226, V _a6223, V _a6224, V _a6225, V[] _rest6221) => {
return ((V)((((((ax_6213 * ToNum(t_6226)) + bx_6212) * ToNum(t_6226)) + cx_6211) * ToNum(t_6226))));
}, 1, "", true);
dX_6218 = Fn((V _arrowThis6235, int _argc6228, V t_6234, V _a6231, V _a6232, V _a6233, V[] _rest6229) => {
return ((V)((((((3D * ax_6213) * ToNum(t_6234)) + (2D * bx_6212)) * ToNum(t_6234)) + cx_6211)));
}, 1, "", true);
Y_6219 = Fn((V _arrowThis6243, int _argc6236, V t_6242, V _a6239, V _a6240, V _a6241, V[] _rest6237) => {
return ((V)((((((ay_6216 * ToNum(t_6242)) + by_6215) * ToNum(t_6242)) + cy_6214) * ToNum(t_6242))));
}, 1, "", true);
return Fn((V _arrowThis6251, int _argc6244, V x_6250, V _a6247, V _a6248, V _a6249, V[] _rest6245) => {
V t_6252 = default;
if (LeN(x_6250, 0D)) {
return ((V)(0D));
}
if (GeN(x_6250, 1D)) {
return ((V)(1D));
}
t_6252 = x_6250;
{
double i_6253 = 0;
i_6253 = 0D;
while (true) {
if (!((i_6253 < 8D))) break;
V d_6255 = default;
d_6255 = Call(dX_6218, V.Undef, t_6252);
if ((System.Math.Abs(ToNum(d_6255)) < 0.00001)) {
break;
}
t_6252 = ((V)(H396((ToNum(t_6252) - ((ToNum(Call(X_6217, V.Undef, t_6252)) - ToNum(x_6250)) / ToNum(d_6255))), 0D, 1D)));
i_6253++;
}
}
return Call(Y_6219, V.Undef, t_6252);
return default;
}, 1, "", true);
return default;
}, 4, "", true);
EZ_18 = Lit(ref _sh[170], _ln[170], Fn((V _arrowThis6263, int _argc6256, V x_6262, V _a6259, V _a6260, V _a6261, V[] _rest6257) => {
return x_6262;
}, 1, "l", true), Call(bez_17, V.Undef, ((V)(0.45)), ((V)(0D)), ((V)(0.55)), ((V)(1D))), Call(bez_17, V.Undef, ((V)(0.37)), ((V)(0D)), ((V)(0.63)), ((V)(1D))), Fn((V _arrowThis6271, int _argc6264, V x_6270, V _a6267, V _a6268, V _a6269, V[] _rest6265) => {
return ((V)((1D - Pow((1D - ToNum(x_6270)), 2.4))));
}, 1, "o", true), Fn((V _arrowThis6279, int _argc6272, V x_6278, V _a6275, V _a6276, V _a6277, V[] _rest6273) => {
return ((V)(Pow(ToNum(x_6278), 2.2)));
}, 1, "i", true), Call(bez_17, V.Undef, ((V)(0.34)), ((V)(1.45)), ((V)(0.64)), ((V)(1D))));
kv_19 = Fn((V _arrowThis6288, int _argc6280, V K_6286, V t_6287, V _a6284, V _a6285, V[] _rest6281) => {
if (Le(t_6287, GetI(GetI(K_6286, 0), 0))) {
return GetI(GetI(K_6286, 0), 1);
}
{
double i_6289 = 0;
i_6289 = 1D;
while (true) {
if (!(Lt(((V)(i_6289)), GetLen(K_6286)))) break;
V b_6291 = default;
b_6291 = GetIdx(K_6286, i_6289);
if (Le(t_6287, GetI(b_6291, 0))) {
V a_6292 = default;
a_6292 = GetIdx(K_6286, (i_6289 - 1D));
return Add(GetI(a_6292, 1), ((V)(((ToNum(GetI(b_6291, 1)) - ToNum(GetI(a_6292, 1))) * ToNum(InvokeK(EZ_18, (GetI(b_6291, 2) is var _t6293 && Truthy(_t6293) ? _t6293 : ((V)("io"))), ((V)(((ToNum(t_6287) - ToNum(GetI(a_6292, 0))) / Max(1D, (ToNum(GetI(b_6291, 0)) - ToNum(GetI(a_6292, 0)))))))))))));
}
i_6289++;
}
}
return GetI(GetIdx(K_6286, (ToNum(GetLen(K_6286)) - 1D)), 1);
return default;
}, 2, "", true);
Fol_20 = ClassOf(Fn((V _self6294, int _argc6295, V v_6301, V w_6302, V z_6303, V _a6300, V[] _rest6296) => {
IC[] _ic6305 = _ic;
if (_self6294.IsNullish) _self6294 = GlobalV;
SetC(_self6294, "v", (v_6301 is var _t6304 && Truthy(_t6304) ? _t6304 : ((V)(0D))), ref _ic6305[3242]);
SetC(_self6294, "d", ((V)(0D)), ref _ic6305[3243]);
SetC(_self6294, "w", w_6302, ref _ic6305[3244]);
SetC(_self6294, "z", (z_6303.IsNullish ? ((V)(1D)) : z_6303), ref _ic6305[3245]);
return default;
}, 3, "Fol", false)).Method("step", Fn((V _self6306, int _argc6307, V t_6313, V dt_6314, V _a6311, V _a6312, V[] _rest6308) => {
IC[] _ic6319 = _ic;
double n_6315 = 0;
double h_6316 = 0;
if (_self6306.IsNullish) _self6306 = GlobalV;
n_6315 = Max(1D, System.Math.Ceiling((ToNum(dt_6314) / 0.006)));
h_6316 = (ToNum(dt_6314) / n_6315);
{
double i_6317 = 0;
i_6317 = 0D;
while (true) {
if (!((i_6317 < n_6315))) break;
OpSetC(_self6306, "d", 0, ((V)(((((ToNum(GetC(_self6306, "w", ref _ic6319[3246])) * ToNum(GetC(_self6306, "w", ref _ic6319[3247]))) * (ToNum(t_6313) - ToNum(GetC(_self6306, "v", ref _ic6319[3248])))) - (((2D * ToNum(GetC(_self6306, "z", ref _ic6319[3249]))) * ToNum(GetC(_self6306, "w", ref _ic6319[3250]))) * ToNum(GetC(_self6306, "d", ref _ic6319[3251])))) * h_6316))), ref _ic6319[3252]);
OpSetC(_self6306, "v", 0, ((V)((ToNum(GetC(_self6306, "d", ref _ic6319[3253])) * h_6316))), ref _ic6319[3254]);
i_6317++;
}
}
return GetC(_self6306, "v", ref _ic6319[3255]);
return default;
}, 2, "step", false)).V;
ellS_22 = Fn((V _arrowThis6332, int _argc6320, V cx_6326, V cy_6327, V rx_6328, V ry_6329, V[] _rest6321) => {
MC[] _mc6358 = _mc;
double k_6333 = 0;
double c_6334 = 0;
double s_6335 = 0;
V P_6336 = default;
V @out_6337 = default;
V rot_6330 = default;
V n_6331 = default;
rot_6330 = (_argc6320 > 4 ? _rest6321[0] : V.Undef);
n_6331 = (_argc6320 > 5 ? _rest6321[1] : V.Undef);
n_6331 = (n_6331 is var _t6338 && Truthy(_t6338) ? _t6338 : ((V)(8D)));
k_6333 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6331)))));
c_6334 = FdLibm.Cos((ToNum((rot_6330 is var _t6339 && Truthy(_t6339) ? _t6339 : ((V)(0D)))) * D2R_11));
s_6335 = FdLibm.Sin((ToNum((rot_6330 is var _t6340 && Truthy(_t6340) ? _t6340 : ((V)(0D)))) * D2R_11));
P_6336 = FnTup((V _arrowThis6349, int _argc6341, V x_6347, V y_6348, V _a6345, V _a6346, V[] _rest6342) => {
return new Tup(((V)((ToNum(Add(cx_6326, ((V)((ToNum(x_6347) * c_6334))))) - (ToNum(y_6348) * s_6335)))), Add(Add(cy_6327, ((V)((ToNum(x_6347) * s_6335)))), ((V)((ToNum(y_6348) * c_6334)))));
}, 2, "", true);
@out_6337 = Arr(Lit(ref _sh[171], _ln[171], ((V)("M")), Arr(Call(P_6336, V.Undef, rx_6328, ((V)(0D))))));
{
double i_6350 = 0;
i_6350 = 0D;
while (true) {
if (!(Lt(((V)(i_6350)), n_6331))) break;
double a0_6352 = 0;
double a1_6353 = 0;
double c0_6354 = 0;
double s0_6355 = 0;
double c1_6356 = 0;
double s1_6357 = 0;
a0_6352 = ((i_6350 / ToNum(n_6331)) * TAU_12);
a1_6353 = (((i_6350 + 1D) / ToNum(n_6331)) * TAU_12);
c0_6354 = FdLibm.Cos(a0_6352);
s0_6355 = FdLibm.Sin(a0_6352);
c1_6356 = FdLibm.Cos(a1_6353);
s1_6357 = FdLibm.Sin(a1_6353);
PushC(@out_6337, ref _mc6358[738], Lit(ref _sh[172], _ln[172], ((V)("C")), Arr(Call(P_6336, V.Undef, ((V)((ToNum(rx_6328) * (c0_6354 - (k_6333 * s0_6355))))), ((V)((ToNum(ry_6329) * (s0_6355 + (k_6333 * c0_6354)))))), Call(P_6336, V.Undef, ((V)((ToNum(rx_6328) * (c1_6356 + (k_6333 * s1_6357))))), ((V)((ToNum(ry_6329) * (s1_6357 - (k_6333 * c1_6356)))))), Call(P_6336, V.Undef, ((V)((ToNum(rx_6328) * c1_6356))), ((V)((ToNum(ry_6329) * s1_6357)))))));
i_6350++;
}
}
PushC(@out_6337, ref _mc6358[739], Lit(ref _sh[173], _ln[173], ((V)("Z"))));
return @out_6337;
return default;
}, 6, "", true);
ELB_23 = Arr();
ellS1_24 = Fn((V _arrowThis6371, int _argc6359, V cx_6365, V cy_6366, V rx_6367, V ry_6368, V[] _rest6360) => {
MC[] _mc6381 = _mc;
IC[] _ic6384 = _ic;
V B_6372 = default;
double k_6373 = 0;
double c_6374 = 0;
double s_6375 = 0;
double y0_6376 = 0;
V q_6377 = default;
V rot_6369 = default;
V n_6370 = default;
rot_6369 = (_argc6359 > 4 ? _rest6360[0] : V.Undef);
n_6370 = (_argc6359 > 5 ? _rest6360[1] : V.Undef);
n_6370 = (n_6370 is var _t6378 && Truthy(_t6378) ? _t6378 : ((V)(8D)));
B_6372 = GetK(ELB_23, n_6370);
if (!(Truthy(B_6372))) {
B_6372 = Arr(Lit(ref _sh[174], _ln[174], ((V)("M")), Arr(Arr(((V)(0D)), ((V)(0D))))));
{
double i_6379 = 0;
i_6379 = 0D;
while (true) {
if (!(Lt(((V)(i_6379)), n_6370))) break;
PushC(B_6372, ref _mc6381[740], Lit(ref _sh[175], _ln[175], ((V)("C")), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D))))));
i_6379++;
}
}
PushC(B_6372, ref _mc6381[741], Lit(ref _sh[176], _ln[176], ((V)("Z"))));
SetK(ELB_23, n_6370, B_6372);
}
k_6373 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6370)))));
c_6374 = FdLibm.Cos((ToNum((rot_6369 is var _t6382 && Truthy(_t6382) ? _t6382 : ((V)(0D)))) * D2R_11));
s_6375 = FdLibm.Sin((ToNum((rot_6369 is var _t6383 && Truthy(_t6383) ? _t6383 : ((V)(0D)))) * D2R_11));
y0_6376 = 0D;
q_6377 = GetI(GetC(GetI(B_6372, 0), "p", ref _ic6384[3256]), 0);
SetIdx(q_6377, 0D, ((V)((ToNum(Add(cx_6365, ((V)((ToNum(rx_6367) * c_6374))))) - (y0_6376 * s_6375)))));
SetIdx(q_6377, 1D, Add(Add(cy_6366, ((V)((ToNum(rx_6367) * s_6375)))), ((V)((y0_6376 * c_6374)))));
{
double i_6385 = 0;
i_6385 = 0D;
while (true) {
if (!(Lt(((V)(i_6385)), n_6370))) break;
double a0_6387 = 0;
double a1_6388 = 0;
double c0_6389 = 0;
double s0_6390 = 0;
double c1_6391 = 0;
double s1_6392 = 0;
V p_6393 = default;
double x1_6394 = 0;
double y1_6395 = 0;
double x2_6396 = 0;
double y2_6397 = 0;
double x3_6398 = 0;
double y3_6399 = 0;
a0_6387 = ((i_6385 / ToNum(n_6370)) * TAU_12);
a1_6388 = (((i_6385 + 1D) / ToNum(n_6370)) * TAU_12);
c0_6389 = FdLibm.Cos(a0_6387);
s0_6390 = FdLibm.Sin(a0_6387);
c1_6391 = FdLibm.Cos(a1_6388);
s1_6392 = FdLibm.Sin(a1_6388);
p_6393 = GetC(GetIdx(B_6372, (i_6385 + 1D)), "p", ref _ic6384[3257]);
x1_6394 = (ToNum(rx_6367) * (c0_6389 - (k_6373 * s0_6390)));
y1_6395 = (ToNum(ry_6368) * (s0_6390 + (k_6373 * c0_6389)));
x2_6396 = (ToNum(rx_6367) * (c1_6391 + (k_6373 * s1_6392)));
y2_6397 = (ToNum(ry_6368) * (s1_6392 - (k_6373 * c1_6391)));
x3_6398 = (ToNum(rx_6367) * c1_6391);
y3_6399 = (ToNum(ry_6368) * s1_6392);
q_6377 = GetI(p_6393, 0);
SetIdx(q_6377, 0D, ((V)((ToNum(Add(cx_6365, ((V)((x1_6394 * c_6374))))) - (y1_6395 * s_6375)))));
SetIdx(q_6377, 1D, Add(Add(cy_6366, ((V)((x1_6394 * s_6375)))), ((V)((y1_6395 * c_6374)))));
q_6377 = GetI(p_6393, 1);
SetIdx(q_6377, 0D, ((V)((ToNum(Add(cx_6365, ((V)((x2_6396 * c_6374))))) - (y2_6397 * s_6375)))));
SetIdx(q_6377, 1D, Add(Add(cy_6366, ((V)((x2_6396 * s_6375)))), ((V)((y2_6397 * c_6374)))));
q_6377 = GetI(p_6393, 2);
SetIdx(q_6377, 0D, ((V)((ToNum(Add(cx_6365, ((V)((x3_6398 * c_6374))))) - (y3_6399 * s_6375)))));
SetIdx(q_6377, 1D, Add(Add(cy_6366, ((V)((x3_6398 * s_6375)))), ((V)((y3_6399 * c_6374)))));
i_6385++;
}
}
return B_6372;
return default;
}, 6, "", true);
furRing_25 = Fn((V _arrowThis6408, int _argc6400, V d_6406, V E_6407, V _a6404, V _a6405, V[] _rest6401) => {
MC[] _mc6425 = _mc;
IC[] _ic6435 = _ic;
V n_6409 = default;
V cx_6410 = default;
V cy_6411 = default;
V rx_6412 = default;
V ry0_6413 = default;
V ry_6414 = default;
V v_6415 = default;
V pol_6416 = default;
V V_6417 = default;
V Pk_6418 = default;
V p0_6419 = default;
V wrap_6420 = default;
V Vs_6421 = default;
V vfn_6422 = default;
V T_6423 = default;
V T2_6424 = default;
n_6409 = GetLen((InvokeC(d_6406, "match", ref _mc6425[742], NewRegExp(RX8, "Q", "g")) is var _t6426 && Truthy(_t6426) ? _t6426 : Arr()));
if (Truthy(((LtN(n_6409, 8D) ? V.True : V.False) is var _t6427 && Truthy(_t6427) ? _t6427 : InvokeC(NewRegExp(RX10, "[CLAHVS]", "i"), "test", ref _mc6425[744], InvokeC(d_6406, "replace", ref _mc6425[743], NewRegExp(RX9, "[MQZ]", "g"), ((V)(""))))))) {
return V.Null;
}
{ V _t6428 = E_6407;
{ V _t6429 = ListOf(_t6428);
{ V _t6430 = GetIdx(_t6429, 0D);
cx_6410 = _t6430; }
{ V _t6431 = GetIdx(_t6429, 1D);
cy_6411 = _t6431; }
{ V _t6432 = GetIdx(_t6429, 2D);
rx_6412 = _t6432; }
{ V _t6433 = GetIdx(_t6429, 3D);
ry0_6413 = _t6433; }
} }
ry_6414 = (ry0_6413 is var _t6434 && Truthy(_t6434) ? _t6434 : rx_6412);
v_6415 = InvokeC((InvokeC(d_6406, "match", ref _mc6425[745], NewRegExp(RX11, "-?\\d+\\.?\\d*", "g")) is var _t6436 && Truthy(_t6436) ? _t6436 : Arr()), "map", ref _mc6425[746], GV("Number", ref _ic6435[3258]));
pol_6416 = FnTup((V _arrowThis6445, int _argc6437, V x_6443, V y_6444, V _a6441, V _a6442, V[] _rest6438) => {
return new Tup(((V)(FdLibm.Atan2(((ToNum(x_6443) - ToNum(cx_6410)) / ToNum(rx_6412)), ((-(ToNum(y_6444) - ToNum(cy_6411))) / ToNum(ry_6414))))), ((V)(Hypot(((ToNum(x_6443) - ToNum(cx_6410)) / ToNum(rx_6412)), ((ToNum(y_6444) - ToNum(cy_6411)) / ToNum(ry_6414))))));
}, 2, "", true);
V_6417 = Arr();
Pk_6418 = Arr();
p0_6419 = Arr(GetI(v_6415, 0), GetI(v_6415, 1));
{
double k_6446 = 0;
k_6446 = 2D;
while (true) {
if (!(Lt(((V)((k_6446 + 3D))), GetLen(v_6415)))) break;
Tup c_6448 = default;
V p1_6449 = default;
V best_6450 = default;
c_6448 = new Tup(GetIdx(v_6415, k_6446), GetIdx(v_6415, (k_6446 + 1D)));
p1_6449 = Arr(GetIdx(v_6415, (k_6446 + 2D)), GetIdx(v_6415, (k_6446 + 3D)));
PushC(V_6417, ref _mc6425[747], Call(pol_6416, V.Undef, GetI(p0_6419, 0), GetI(p0_6419, 1)));
best_6450 = V.Null;
{
double i_6451 = 0;
i_6451 = 1D;
while (true) {
if (!((i_6451 < 20D))) break;
double t_6453 = 0;
double u_6454 = 0;
V q_6455 = default;
t_6453 = (i_6451 / 20D);
u_6454 = (1D - t_6453);
q_6455 = Call(pol_6416, V.Undef, ((V)(((((u_6454 * u_6454) * ToNum(GetI(p0_6419, 0))) + (((2D * u_6454) * t_6453) * ToNum(c_6448.Get(0)))) + ((t_6453 * t_6453) * ToNum(GetI(p1_6449, 0)))))), ((V)(((((u_6454 * u_6454) * ToNum(GetI(p0_6419, 1))) + (((2D * u_6454) * t_6453) * ToNum(c_6448.Get(1)))) + ((t_6453 * t_6453) * ToNum(GetI(p1_6449, 1)))))));
if ((!(Truthy(best_6450)) || Gt(GetI(q_6455, 1), GetI(best_6450, 1)))) {
best_6450 = q_6455;
}
i_6451++;
}
}
PushC(Pk_6418, ref _mc6425[748], best_6450);
p0_6419 = p1_6449;
k_6446 = (k_6446 + 4D);
}
}
wrap_6420 = Fn((V _arrowThis6463, int _argc6456, V a_6462, V _a6459, V _a6460, V _a6461, V[] _rest6457) => {
return ((V)(FdLibm.Atan2(FdLibm.Sin(ToNum(a_6462)), FdLibm.Cos(ToNum(a_6462)))));
}, 1, "", true);
Vs_6421 = InvokeC(InvokeC(V_6417, "slice", ref _mc6425[749]), "sort", ref _mc6425[750], Fn((V _arrowThis6472, int _argc6464, V a_6470, V b_6471, V _a6468, V _a6469, V[] _rest6465) => {
return ((V)((ToNum(GetI(a_6470, 0)) - ToNum(GetI(b_6471, 0)))));
}, 2, "", true));
vfn_6422 = Fn((V _arrowThis6480, int _argc6473, V th_6479, V _a6476, V _a6477, V _a6478, V[] _rest6474) => {
th_6479 = ((V)(H6481(ToNum(th_6479))));
{
double i_6482 = 0;
i_6482 = 0D;
while (true) {
if (!(Lt(((V)(i_6482)), GetLen(Vs_6421)))) break;
V a_6484 = default;
V b_6485 = default;
double span_6486 = 0;
double o_6487 = 0;
a_6484 = GetIdx(Vs_6421, i_6482);
b_6485 = GetIdx(Vs_6421, ((i_6482 + 1D) % ToNum(GetLen(Vs_6421))));
span_6486 = H6481((ToNum(GetI(b_6485, 0)) - ToNum(GetI(a_6484, 0))));
if ((span_6486 <= 0D)) {
span_6486 = (span_6486 + TAU_12);
}
o_6487 = H6481((ToNum(th_6479) - ToNum(GetI(a_6484, 0))));
if ((o_6487 < 0D)) {
o_6487 = (o_6487 + TAU_12);
}
if ((o_6487 <= span_6486)) {
return Add(GetI(a_6484, 1), ((V)((((ToNum(GetI(b_6485, 1)) - ToNum(GetI(a_6484, 1))) * o_6487) / span_6486))));
}
i_6482++;
}
}
return GetI(GetI(Vs_6421, 0), 1);
return default;
}, 1, "", true);
T_6423 = InvokeC(Pk_6418, "map", ref _mc6425[751], Fn((V _arrowThis6496, int _argc6488, V q_6494, V i_6495, V _a6492, V _a6493, V[] _rest6489) => {
V pv_6497 = default;
V nx_6498 = default;
double dl_6499 = 0;
double vv_6500 = 0;
double lo_6501 = 0;
V hi_6502 = default;
double r_6503 = 0;
pv_6497 = GetIdx(Pk_6418, (ToNum(Add(((V)((ToNum(i_6495) - 1D))), n_6409)) % ToNum(n_6409)));
nx_6498 = GetIdx(Pk_6418, (ToNum(Add(i_6495, ((V)(1D)))) % ToNum(n_6409)));
dl_6499 = ((System.Math.Abs(H6481((ToNum(GetI(q_6494, 0)) - ToNum(GetI(pv_6497, 0))))) + System.Math.Abs(H6481((ToNum(GetI(nx_6498, 0)) - ToNum(GetI(q_6494, 0)))))) / 4D);
vv_6500 = (ToNum(Add(Call(vfn_6422, V.Undef, ((V)((ToNum(GetI(q_6494, 0)) - dl_6499)))), Call(vfn_6422, V.Undef, Add(GetI(q_6494, 0), ((V)(dl_6499)))))) / 2D);
lo_6501 = 0.001;
hi_6502 = GetI(q_6494, 1);
{
double it_6504 = 0;
it_6504 = 0D;
while (true) {
if (!((it_6504 < 40D))) break;
double r_6506 = 0;
double D0_6507 = 0;
double f_6508 = 0;
r_6506 = (ToNum(Add(((V)(lo_6501)), hi_6502)) / 2D);
D0_6507 = (ToNum(GetI(q_6494, 1)) - r_6506);
f_6508 = (((D0_6507 * FdLibm.Cos(dl_6499)) + System.Math.Sqrt(Max(0D, ((r_6506 * r_6506) - (((D0_6507 * D0_6507) * FdLibm.Sin(dl_6499)) * FdLibm.Sin(dl_6499)))))) - vv_6500);
if ((f_6508 > 0D)) {
hi_6502 = ((V)(r_6506));
} else {
lo_6501 = r_6506;
}
it_6504++;
}
}
r_6503 = (ToNum(Add(((V)(lo_6501)), hi_6502)) / 2D);
return Lit(ref _sh[177], _ln[177], GetI(q_6494, 0), ((V)((ToNum(GetI(q_6494, 1)) - r_6503))), ((V)(r_6503)));
return default;
}, 2, "", true));
T2_6424 = InvokeC(T_6423, "map", ref _mc6425[752], Fn((V _arrowThis6517, int _argc6509, V t_6515, V i_6516, V _a6513, V _a6514, V[] _rest6510) => {
IC[] _ic6519 = _ic;
V u_6518 = default;
u_6518 = GetIdx(T_6423, (ToNum(Add(i_6516, ((V)(1D)))) % ToNum(n_6409)));
return Lit(ref _sh[178], _ln[178], Add(GetC(t_6515, "th", ref _ic6519[3259]), ((V)((H6481((ToNum(GetC(u_6518, "th", ref _ic6519[3260])) - ToNum(GetC(t_6515, "th", ref _ic6519[3261])))) / 2D)))), ((V)((ToNum(Add(GetC(t_6515, "D", ref _ic6519[3262]), GetC(u_6518, "D", ref _ic6519[3263]))) / 2D))), ((V)((ToNum(Add(GetC(t_6515, "r", ref _ic6519[3264]), GetC(u_6518, "r", ref _ic6519[3265]))) / 2D))));
return default;
}, 2, "", true));
return Lit(ref _sh[179], _ln[179], Arr(Arr(((V)((System.Math.PI / 2D))), T_6423), Arr(((V)(0D)), T_6423), Arr(((V)((System.Math.PI / 4D))), T2_6424), Arr(((V)(((3D * System.Math.PI) / 4D))), T2_6424)), cx_6410, cy_6411, rx_6412, ry_6414, vfn_6422, n_6409);
return default;
}, 2, "", true);
furPts_26 = Fn((V _arrowThis6528, int _argc6520, V F_6526, V yaw_6527, V _a6524, V _a6525, V[] _rest6521) => {
MC[] _mc6559 = _mc;
IC[] _ic6558 = _ic;
double M_6529 = 0;
V @out_6530 = default;
V C_6531 = default;
M_6529 = 168D;
@out_6530 = Arr();
C_6531 = Arr();
InvokeC(GetC(F_6526, "R", ref _ic6558[3271]), "forEach", ref _mc6559[755], Fn((V _arrowThis6543, int _argc6532, V _a6534, V _a6535, V _a6536, V _a6537, V[] _rest6533) => {
MC[] _mc6557 = _mc;
double xs_6544 = 0;
V l0_6540 = default;
V T_6542 = default;
{ V _t6538 = ListOf(_a6534);
{ V _t6539 = GetIdx(_t6538, 0D);
l0_6540 = _t6539; }
{ V _t6541 = GetIdx(_t6538, 1D);
T_6542 = _t6541; }
}
xs_6544 = FdLibm.Sin(ToNum(Add(l0_6540, yaw_6527)));
InvokeC(T_6542, "forEach", ref _mc6557[754], Fn((V _arrowThis6552, int _argc6545, V t_6551, V _a6548, V _a6549, V _a6550, V[] _rest6546) => {
MC[] _mc6556 = _mc;
IC[] _ic6555 = _ic;
double x_6553 = 0;
double y_6554 = 0;
x_6553 = ((FdLibm.Sin(ToNum(GetC(t_6551, "th", ref _ic6555[3266]))) * ToNum(GetC(t_6551, "D", ref _ic6555[3267]))) * xs_6544);
y_6554 = (FdLibm.Cos(ToNum(GetC(t_6551, "th", ref _ic6555[3268]))) * ToNum(GetC(t_6551, "D", ref _ic6555[3269])));
PushC(C_6531, ref _mc6556[753], Lit(ref _sh[180], _ln[180], ((V)(Hypot(x_6553, y_6554))), ((V)(FdLibm.Atan2(x_6553, y_6554))), GetC(t_6551, "r", ref _ic6555[3270])));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
{
double i_6560 = 0;
i_6560 = 0D;
while (true) {
if (!((i_6560 < M_6529))) break;
double th_6562 = 0;
double rho_6563 = 0;
th_6562 = ((i_6560 / M_6529) * TAU_12);
rho_6563 = (ToNum(InvokeC(F_6526, "vfn", ref _mc6559[756], ((V)(th_6562)))) * 0.995);
{
foreach (V _k6564 in new JsIter(C_6531)) {
V q_6565 = default;
q_6565 = _k6564;
double dl_6566 = 0;
double sn_6567 = 0;
dl_6566 = (th_6562 - ToNum(GetC(q_6565, "ph", ref _ic6558[3272])));
sn_6567 = (ToNum(GetC(q_6565, "s", ref _ic6558[3273])) * FdLibm.Sin(dl_6566));
if ((Lt(((V)(System.Math.Abs(sn_6567))), GetC(q_6565, "r", ref _ic6558[3274])) && (FdLibm.Cos(dl_6566) > 0D))) {
double e_6568 = 0;
e_6568 = ((ToNum(GetC(q_6565, "s", ref _ic6558[3275])) * FdLibm.Cos(dl_6566)) + System.Math.Sqrt(((ToNum(GetC(q_6565, "r", ref _ic6558[3276])) * ToNum(GetC(q_6565, "r", ref _ic6558[3277]))) - (sn_6567 * sn_6567))));
if ((e_6568 > rho_6563)) {
rho_6563 = e_6568;
}
}
}
}
PushC(@out_6530, ref _mc6559[757], Arr(Add(GetC(F_6526, "cx", ref _ic6558[3278]), ((V)(((ToNum(GetC(F_6526, "rx", ref _ic6558[3279])) * rho_6563) * FdLibm.Sin(th_6562))))), ((V)((ToNum(GetC(F_6526, "cy", ref _ic6558[3280])) - ((ToNum(GetC(F_6526, "ry", ref _ic6558[3281])) * rho_6563) * FdLibm.Cos(th_6562)))))));
i_6560++;
}
}
return @out_6530;
return default;
}, 2, "", true);
toD_27 = Fn((V _arrowThis6577, int _argc6569, V segs_6575, V F_6576, V _a6573, V _a6574, V[] _rest6570) => {
IC[] _ic6581 = _ic;
JsStrBuf s_6578 = null;
s_6578 = JsStrBuf.Local("");
{
foreach (V _k6579 in new JsIter(segs_6575)) {
V g_6580 = default;
g_6580 = _k6579;
if (SEqS(GetC(g_6580, "c", ref _ic6581[3282]), "Z")) {
s_6578.S("Z");
continue;
}
s_6578.V(GetC(g_6580, "c", ref _ic6581[3283]));
{
foreach (V _k6582 in new JsIter(GetC(g_6580, "p", ref _ic6581[3284]))) {
V p_6583 = default;
p_6583 = _k6582;
Tup q_6584 = default;
q_6584 = CallT(F_6576, V.Undef, GetI(p_6583, 0), GetI(p_6583, 1));
s_6578.N(H400(ToNum(q_6584.Get(0)))).S(" ").N(H400(ToNum(q_6584.Get(1)))).S(" ");
}
}
}
}
return ((V)(s_6578.Str));
return default;
}, 2, "", true);
smoothD_28 = Fn((V _arrowThis6592, int _argc6585, V P_6591, V _a6588, V _a6589, V _a6590, V[] _rest6586) => {
JsStrBuf s_6593 = null;
s_6593 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H400(ToNum(GetI(GetI(P_6591, 0), 0)))).S(" ").N(H400(ToNum(GetI(GetI(P_6591, 0), 1)))).End());
{
double i_6594 = 0;
i_6594 = 0D;
while (true) {
if (!((i_6594 < (ToNum(GetLen(P_6591)) - 1D)))) break;
V p0_6596 = default;
V p1_6597 = default;
V p2_6598 = default;
V p3_6599 = default;
p0_6596 = (GetIdx(P_6591, (i_6594 - 1D)) is var _t6600 && Truthy(_t6600) ? _t6600 : GetIdx(P_6591, i_6594));
p1_6597 = GetIdx(P_6591, i_6594);
p2_6598 = GetIdx(P_6591, (i_6594 + 1D));
p3_6599 = (GetIdx(P_6591, (i_6594 + 2D)) is var _t6601 && Truthy(_t6601) ? _t6601 : p2_6598);
s_6593.S(" C").N(H400(ToNum(Add(GetI(p1_6597, 0), ((V)(((ToNum(GetI(p2_6598, 0)) - ToNum(GetI(p0_6596, 0))) / 6D))))))).S(" ").N(H400(ToNum(Add(GetI(p1_6597, 1), ((V)(((ToNum(GetI(p2_6598, 1)) - ToNum(GetI(p0_6596, 1))) / 6D))))))).S(" ").N(H400((ToNum(GetI(p2_6598, 0)) - ((ToNum(GetI(p3_6599, 0)) - ToNum(GetI(p1_6597, 0))) / 6D)))).S(" ").N(H400((ToNum(GetI(p2_6598, 1)) - ((ToNum(GetI(p3_6599, 1)) - ToNum(GetI(p1_6597, 1))) / 6D)))).S(" ").N(H400(ToNum(GetI(p2_6598, 0)))).S(" ").N(H400(ToNum(GetI(p2_6598, 1))));
i_6594++;
}
}
return ((V)(s_6593.Str));
return default;
}, 1, "", true);
flat_29 = Fn((V _arrowThis6610, int _argc6602, V segs_6608, V n_6609, V _a6606, V _a6607, V[] _rest6603) => {
MC[] _mc6616 = _mc;
IC[] _ic6615 = _ic;
V @out_6611 = default;
V p_6612 = default;
@out_6611 = Arr();
p_6612 = V.Null;
{
foreach (V _k6613 in new JsIter(segs_6608)) {
V g_6614 = default;
g_6614 = _k6613;
if ((SEqS(GetC(g_6614, "c", ref _ic6615[3285]), "M") || SEqS(GetC(g_6614, "c", ref _ic6615[3286]), "L"))) {
p_6612 = GetI(GetC(g_6614, "p", ref _ic6615[3287]), 0);
PushC(@out_6611, ref _mc6616[758], p_6612);
} else {
if (SEqS(GetC(g_6614, "c", ref _ic6615[3288]), "Q")) {
V a_6617 = default;
V b_6618 = default;
{ V _t6619 = GetC(g_6614, "p", ref _ic6615[3289]);
{ V _t6620 = ListOf(_t6619);
{ V _t6621 = GetIdx(_t6620, 0D);
a_6617 = _t6621; }
{ V _t6622 = GetIdx(_t6620, 1D);
b_6618 = _t6622; }
} }
{
double i_6623 = 0;
i_6623 = 1D;
while (true) {
if (!(Le(((V)(i_6623)), n_6609))) break;
double t_6625 = 0;
double m_6626 = 0;
t_6625 = (i_6623 / ToNum(n_6609));
m_6626 = (1D - t_6625);
PushC(@out_6611, ref _mc6616[759], Arr(((V)(((((m_6626 * m_6626) * ToNum(GetI(p_6612, 0))) + (((2D * m_6626) * t_6625) * ToNum(GetI(a_6617, 0)))) + ((t_6625 * t_6625) * ToNum(GetI(b_6618, 0)))))), ((V)(((((m_6626 * m_6626) * ToNum(GetI(p_6612, 1))) + (((2D * m_6626) * t_6625) * ToNum(GetI(a_6617, 1)))) + ((t_6625 * t_6625) * ToNum(GetI(b_6618, 1))))))));
i_6623++;
}
}
p_6612 = b_6618;
} else {
if (SEqS(GetC(g_6614, "c", ref _ic6615[3290]), "C")) {
V a_6627 = default;
V b_6628 = default;
V c_6629 = default;
{ V _t6630 = GetC(g_6614, "p", ref _ic6615[3291]);
{ V _t6631 = ListOf(_t6630);
{ V _t6632 = GetIdx(_t6631, 0D);
a_6627 = _t6632; }
{ V _t6633 = GetIdx(_t6631, 1D);
b_6628 = _t6633; }
{ V _t6634 = GetIdx(_t6631, 2D);
c_6629 = _t6634; }
} }
{
double i_6635 = 0;
i_6635 = 1D;
while (true) {
if (!(Le(((V)(i_6635)), n_6609))) break;
double t_6637 = 0;
double m_6638 = 0;
t_6637 = (i_6635 / ToNum(n_6609));
m_6638 = (1D - t_6637);
PushC(@out_6611, ref _mc6616[760], Arr(((V)(((((((m_6638 * m_6638) * m_6638) * ToNum(GetI(p_6612, 0))) + ((((3D * m_6638) * m_6638) * t_6637) * ToNum(GetI(a_6627, 0)))) + ((((3D * m_6638) * t_6637) * t_6637) * ToNum(GetI(b_6628, 0)))) + (((t_6637 * t_6637) * t_6637) * ToNum(GetI(c_6629, 0)))))), ((V)(((((((m_6638 * m_6638) * m_6638) * ToNum(GetI(p_6612, 1))) + ((((3D * m_6638) * m_6638) * t_6637) * ToNum(GetI(a_6627, 1)))) + ((((3D * m_6638) * t_6637) * t_6637) * ToNum(GetI(b_6628, 1)))) + (((t_6637 * t_6637) * t_6637) * ToNum(GetI(c_6629, 1))))))));
i_6635++;
}
}
p_6612 = c_6629;
}
}
}
}
}
return @out_6611;
return default;
}, 2, "", true);
hull_30 = Fn(Natives.HullFn, 1, "hull", true);
closedD_31 = Fn((V _arrowThis6646, int _argc6639, V P_6645, V _a6642, V _a6643, V _a6644, V[] _rest6640) => {
V n_6647 = default;
JsStrBuf s_6648 = null;
n_6647 = GetLen(P_6645);
if (LtN(n_6647, 3D)) {
return ((V)(""));
}
s_6648 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H400(ToNum(GetI(GetI(P_6645, 0), 0)))).S(" ").N(H400(ToNum(GetI(GetI(P_6645, 0), 1)))).End());
{
double i_6649 = 0;
i_6649 = 0D;
while (true) {
if (!(Lt(((V)(i_6649)), n_6647))) break;
V p0_6651 = default;
V p1_6652 = default;
V p2_6653 = default;
V p3_6654 = default;
p0_6651 = GetIdx(P_6645, (ToNum(Add(((V)((i_6649 - 1D))), n_6647)) % ToNum(n_6647)));
p1_6652 = GetIdx(P_6645, i_6649);
p2_6653 = GetIdx(P_6645, ((i_6649 + 1D) % ToNum(n_6647)));
p3_6654 = GetIdx(P_6645, ((i_6649 + 2D) % ToNum(n_6647)));
s_6648.S(" C").N(H400(ToNum(Add(GetI(p1_6652, 0), ((V)(((ToNum(GetI(p2_6653, 0)) - ToNum(GetI(p0_6651, 0))) / 6D))))))).S(" ").N(H400(ToNum(Add(GetI(p1_6652, 1), ((V)(((ToNum(GetI(p2_6653, 1)) - ToNum(GetI(p0_6651, 1))) / 6D))))))).S(" ").N(H400((ToNum(GetI(p2_6653, 0)) - ((ToNum(GetI(p3_6654, 0)) - ToNum(GetI(p1_6652, 0))) / 6D)))).S(" ").N(H400((ToNum(GetI(p2_6653, 1)) - ((ToNum(GetI(p3_6654, 1)) - ToNum(GetI(p1_6652, 1))) / 6D)))).S(" ").N(H400(ToNum(GetI(p2_6653, 0)))).S(" ").N(H400(ToNum(GetI(p2_6653, 1))));
i_6649++;
}
}
return ((V)(string.Concat(s_6648.Str, "Z")));
return default;
}, 1, "", true);
ellAx_32 = Fn((V _arrowThis6664, int _argc6655, V cx_6661, V cy_6662, V A_6663, V _a6660, V[] _rest6656) => {
double a_6665 = 0;
double b_6666 = 0;
double c_6667 = 0;
double tr_6668 = 0;
double df_6669 = 0;
a_6665 = 0D;
b_6666 = 0D;
c_6667 = 0D;
{
foreach (V _k6670 in new JsIter(A_6663)) {
V v_6671 = default;
v_6671 = _k6670;
a_6665 = (a_6665 + (ToNum(GetI(v_6671, 0)) * ToNum(GetI(v_6671, 0))));
b_6666 = (b_6666 + (ToNum(GetI(v_6671, 0)) * ToNum(GetI(v_6671, 1))));
c_6667 = (c_6667 + (ToNum(GetI(v_6671, 1)) * ToNum(GetI(v_6671, 1))));
}
}
tr_6668 = ((a_6665 + c_6667) / 2D);
df_6669 = System.Math.Sqrt(Max(0D, ((((a_6665 - c_6667) * (a_6665 - c_6667)) / 4D) + (b_6666 * b_6666))));
return Call(ellS_22, V.Undef, cx_6661, cy_6662, ((V)(System.Math.Sqrt((tr_6668 + df_6669)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_6668 - df_6669))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_6666), (a_6665 - c_6667))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
ellAx1_33 = Fn((V _arrowThis6681, int _argc6672, V cx_6678, V cy_6679, V A_6680, V _a6677, V[] _rest6673) => {
double a_6682 = 0;
double b_6683 = 0;
double c_6684 = 0;
double tr_6685 = 0;
double df_6686 = 0;
a_6682 = 0D;
b_6683 = 0D;
c_6684 = 0D;
{
double i_6687 = 0;
i_6687 = 0D;
while (true) {
if (!(Lt(((V)(i_6687)), GetLen(A_6680)))) break;
V v_6689 = default;
v_6689 = GetIdx(A_6680, i_6687);
a_6682 = (a_6682 + (ToNum(GetI(v_6689, 0)) * ToNum(GetI(v_6689, 0))));
b_6683 = (b_6683 + (ToNum(GetI(v_6689, 0)) * ToNum(GetI(v_6689, 1))));
c_6684 = (c_6684 + (ToNum(GetI(v_6689, 1)) * ToNum(GetI(v_6689, 1))));
i_6687++;
}
}
tr_6685 = ((a_6682 + c_6684) / 2D);
df_6686 = System.Math.Sqrt(Max(0D, ((((a_6682 - c_6684) * (a_6682 - c_6684)) / 4D) + (b_6683 * b_6683))));
return Call(ellS1_24, V.Undef, cx_6678, cy_6679, ((V)(System.Math.Sqrt((tr_6685 + df_6686)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_6685 - df_6686))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_6683), (a_6682 - c_6684))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
earSec_34 = Fn((V _arrowThis6698, int _argc6690, V e_6696, V poly_6697, V _a6694, V _a6695, V[] _rest6691) => {
MC[] _mc6726 = _mc;
IC[] _ic6710 = _ic;
V px_6699 = default;
V py_6700 = default;
V ux_6701 = default;
V uy_6702 = default;
double nx_6703 = 0;
V ny_6704 = default;
V A_6705 = default;
V amax_6706 = default;
double amin_6707 = 0;
V secs_6708 = default;
{ V _t6709 = GetC(e_6696, "pivot", ref _ic6710[3292]);
{ V _t6711 = ListOf(_t6709);
{ V _t6712 = GetIdx(_t6711, 0D);
px_6699 = _t6712; }
{ V _t6713 = GetIdx(_t6711, 1D);
py_6700 = _t6713; }
} }
ux_6701 = GetC(e_6696, "ux", ref _ic6710[3293]);
uy_6702 = GetC(e_6696, "uy", ref _ic6710[3294]);
nx_6703 = (-ToNum(uy_6702));
ny_6704 = ux_6701;
A_6705 = InvokeC(poly_6697, "map", ref _mc6726[761], FnTup((V _arrowThis6725, int _argc6714, V _a6716, V _a6717, V _a6718, V _a6719, V[] _rest6715) => {
V x_6722 = default;
V y_6724 = default;
{ V _t6720 = ListOf(_a6716);
{ V _t6721 = GetIdx(_t6720, 0D);
x_6722 = _t6721; }
{ V _t6723 = GetIdx(_t6720, 1D);
y_6724 = _t6723; }
}
return new Tup(((V)((((ToNum(x_6722) - ToNum(px_6699)) * ToNum(ux_6701)) + ((ToNum(y_6724) - ToNum(py_6700)) * ToNum(uy_6702))))), ((V)((((ToNum(x_6722) - ToNum(px_6699)) * nx_6703) + ((ToNum(y_6724) - ToNum(py_6700)) * ToNum(ny_6704))))));
}, 1, "", true));
amax_6706 = InvokeSpread(GV("Math", ref _ic6710[3295]), "max", new ArrBuilder().Spread(InvokeC(A_6705, "map", ref _mc6726[762], Fn((V _arrowThis6734, int _argc6727, V a_6733, V _a6730, V _a6731, V _a6732, V[] _rest6728) => {
return GetI(a_6733, 0);
}, 1, "", true))).V);
amin_6707 = Max(ToNum(InvokeSpread(GV("Math", ref _ic6710[3296]), "min", new ArrBuilder().Spread(InvokeC(A_6705, "map", ref _mc6726[763], Fn((V _arrowThis6742, int _argc6735, V a_6741, V _a6738, V _a6739, V _a6740, V[] _rest6736) => {
return GetI(a_6741, 0);
}, 1, "", true))).V)), (-4D));
secs_6708 = Arr();
{
double i_6743 = 0;
i_6743 = 0D;
while (true) {
if (!((i_6743 <= 13D))) break;
double a_6745 = 0;
double lo_6746 = 0;
double hi_6747 = 0;
double hw_6748 = 0;
double tc_6749 = 0;
double s_6750 = 0;
a_6745 = (amin_6707 + ((((ToNum(amax_6706) - amin_6707) - 0.5) * i_6743) / 13D));
lo_6746 = 1000000000D;
hi_6747 = (-1000000000D);
{
double j_6751 = 0;
j_6751 = 0D;
while (true) {
if (!(Lt(((V)(j_6751)), GetLen(A_6705)))) break;
V p_6753 = default;
V q_6754 = default;
p_6753 = GetIdx(A_6705, j_6751);
q_6754 = GetIdx(A_6705, ((j_6751 + 1D) % ToNum(GetLen(A_6705))));
if (((((ToNum(GetI(p_6753, 0)) - a_6745) * (ToNum(GetI(q_6754, 0)) - a_6745)) <= 0D) && !SEq(GetI(p_6753, 0), GetI(q_6754, 0)))) {
V t_6755 = default;
t_6755 = Add(GetI(p_6753, 1), ((V)((((ToNum(GetI(q_6754, 1)) - ToNum(GetI(p_6753, 1))) * (a_6745 - ToNum(GetI(p_6753, 0)))) / (ToNum(GetI(q_6754, 0)) - ToNum(GetI(p_6753, 0)))))));
lo_6746 = Min(lo_6746, ToNum(t_6755));
hi_6747 = Max(hi_6747, ToNum(t_6755));
}
j_6751++;
}
}
if ((lo_6746 > hi_6747)) {
goto _cont6744;
}
hw_6748 = Max(0.8, ((hi_6747 - lo_6746) / 2D));
tc_6749 = ((hi_6747 + lo_6746) / 2D);
s_6750 = H396((a_6745 / ToNum(amax_6706)), 0D, 1D);
PushC(secs_6708, ref _mc6726[764], Lit(ref _sh[181], _ln[181], ((V)(s_6750)), Add(Add(px_6699, ((V)((a_6745 * ToNum(ux_6701))))), ((V)((tc_6749 * nx_6703)))), Add(Add(py_6700, ((V)((a_6745 * ToNum(uy_6702))))), ((V)((tc_6749 * ToNum(ny_6704))))), ((V)(hw_6748)), ((V)(Max(0.8, ((hw_6748 * 0.55) * (0.3 + (0.7 * H394(((s_6750 - 0.1) / 0.4))))))))));
_cont6744: ;
i_6743++;
}
}
return Lit(ref _sh[182], _ln[182], secs_6708, amax_6706, ((V)(nx_6703)), ny_6704);
return default;
}, 2, "", true);
mk_35 = Fn((V _arrowThis6765, int _argc6756, V tag_6762, V at_6763, V par_6764, V _a6761, V[] _rest6757) => {
MC[] _mc6768 = _mc;
IC[] _ic6767 = _ic;
V e_6766 = default;
e_6766 = InvokeC(GV("document", ref _ic6767[3297]), "createElementNS", ref _mc6768[765], NS_10, tag_6762);
{
foreach (V _k6769 in ForInKeys(at_6763)) {
V k_6770 = default;
k_6770 = _k6769;
InvokeC(e_6766, "setAttribute", ref _mc6768[766], k_6770, GetK(at_6763, k_6770));
}
}
if (Truthy(par_6764)) {
InvokeC(par_6764, "appendChild", ref _mc6768[767], e_6766);
}
return e_6766;
return default;
}, 3, "", true);
star4_36 = Fn((V _arrowThis6780, int _argc6771, V x_6777, V y_6778, V r_6779, V _a6776, V[] _rest6772) => {
return ((V)(JsStrBuf.Begin().S("M").N(H400(ToNum(x_6777))).S(" ").N(H400((ToNum(y_6778) - ToNum(r_6779)))).S(" Q").N(H400(ToNum(x_6777))).S(" ").N(H400(ToNum(y_6778))).S(" ").N(H400(ToNum(Add(x_6777, r_6779)))).S(" ").N(H400(ToNum(y_6778))).S(" Q").N(H400(ToNum(x_6777))).S(" ").N(H400(ToNum(y_6778))).S(" ").N(H400(ToNum(x_6777))).S(" ").N(H400(ToNum(Add(y_6778, r_6779)))).S(" Q").N(H400(ToNum(x_6777))).S(" ").N(H400(ToNum(y_6778))).S(" ").N(H400((ToNum(x_6777) - ToNum(r_6779)))).S(" ").N(H400(ToNum(y_6778))).S(" Q").N(H400(ToNum(x_6777))).S(" ").N(H400(ToNum(y_6778))).S(" ").N(H400(ToNum(x_6777))).S(" ").N(H400((ToNum(y_6778) - ToNum(r_6779)))).S("Z").End()));
}, 3, "", true);
DEFS_37 = Lit(ref _sh[189], _ln[189], Lit(ref _sh[188], _ln[188], ((V)(95.5)), ((V)(17D)), Arr(((V)(50D)), ((V)(46D)), ((V)(29D))), Arr(((V)(50D)), ((V)(73D))), Lit(ref _sh[183], _ln[183], ((V)("#e59a58")), ((V)("#ffb8c6")), ((V)("#ffb3c1")), ((V)("#fff1e2")), ((V)("#e8798f")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("#a86a3a")), ((V)("#e08e48")), ((V)("#f0aa6a")), Arr(((V)("#ffe4c0")), ((V)("#f8b77a")), ((V)("#d98a4a")))), Arr(((V)(50D)), ((V)(78D)), ((V)(22D)), ((V)(13D))), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Lit(ref _sh[184], _ln[184], ((V)((-1D))), Arr(((V)(34D)), ((V)(30D))), Arr(((V)(26D)), ((V)(9D))), ((V)("M22 36 Q20 8 30 10 Q38 14 46 24 Z")), ((V)("M28 28 Q28 16 32 16 Q36 18 40 24 Z"))), Lit(ref _sh[185], _ln[185], ((V)(1D)), Arr(((V)(66D)), ((V)(30D))), Arr(((V)(74D)), ((V)(9D))), ((V)("M78 36 Q80 8 70 10 Q62 14 54 24 Z")), ((V)("M72 28 Q72 16 68 16 Q64 18 60 24 Z")))), Arr(Lit(ref _sh[186], _ln[186], ((V)((-1D))), Arr(((V)(30.6)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)(20D))), Arr(((V)(33.2)), ((V)(68.6)))), Lit(ref _sh[187], _ln[187], ((V)(1D)), Arr(((V)(69.4)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)((-20D)))), Arr(((V)(66.8)), ((V)(68.6))))), Arr(Arr(((V)(52D)), ((V)(86D))), Arr(((V)(74D)), ((V)(92D))), Arr(((V)(92D)), ((V)(82D))), Arr(((V)(88D)), ((V)(66D)))), Arr(Arr(((V)(38D)), ((V)(47D))), Arr(((V)(62D)), ((V)(47D)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(81D)), ((V)((-18D)))), Arr(((V)(51D)), ((V)(90D)), ((V)((-35D)))), Arr(((V)(80D)), ((V)(94D)), ((V)((-36D)))), Arr(((V)(90D)), ((V)(71D)), ((V)((-26D))))), Arr(((V)("M36 55 Q27 52.5 18 52")), ((V)("M36 58 Q27 58.5 18 60")), ((V)("M64 55 Q73 52.5 82 52")), ((V)("M64 58 Q73 58.5 82 60"))), ((V)("M44 18 L45 24 M56 18 L55 24")), ((V)("M43 21 L44 28 M50 19 L50 27 M57 21 L56 28"))));
SetC(DEFS_37, "biscuit", NewObj(33).Put("G", ((V)(95.5))).Put("top", ((V)(16D))).Put("head", Arr(((V)(50D)), ((V)(44D)), ((V)(28D)))).Put("neck", Arr(((V)(50D)), ((V)(71D)))).Put("c", Lit(ref _sh[190], _ln[190], ((V)("#e8a45a")), ((V)("#e2a056")), ((V)("#7a4a2a")), ((V)("#c98a50")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#efae62")), Arr(((V)("#ffe2b8")), ((V)("#f2b56c")), ((V)("#d48a3e"))), Arr(((V)("#c98a50")), ((V)("#a8693a")), ((V)("#7c4724"))), ((V)("#ffe2b8")))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("#fff3e0")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[191], _ln[191], ((V)((-1D))), (true ? V.True : V.False), Arr(((V)(19D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)(14D))), Arr(((V)(27D)), ((V)(30D))), Arr(((V)(15D)), ((V)(58D))), ((V)("M28 26 Q14 22 10 36 Q8 52 18 60 Q24 62 26 54 Q26 40 32 32Z"))), Lit(ref _sh[192], _ln[192], ((V)(1D)), (true ? V.True : V.False), Arr(((V)(81D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)((-14D)))), Arr(((V)(73D)), ((V)(30D))), Arr(((V)(85D)), ((V)(58D))), ((V)("M72 26 Q86 22 90 36 Q92 52 82 60 Q76 62 74 54 Q74 40 68 32Z"))))).Put("arms", Arr(Lit(ref _sh[193], _ln[193], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[194], _ln[194], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("tailW", ((V)(6D))).Put("tailRoot", Arr(Arr(((V)(62D)), ((V)(86D))), Arr(((V)(67D)), ((V)(83D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51D)), ((V)(79D)), ((V)((-31D)))), Arr(((V)(60D)), ((V)(74D)), ((V)((-34D)))), Arr(((V)(71D)), ((V)(62D)), ((V)((-27D)))))).Put("tailWag", ((V)(1.7))).Put("tailK", ((V)(8D))).Put("tailTaper", Arr(((V)(0.86)), ((V)(0.36)))).Put("tailShade", ((V)("#c9873f"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("faceExtra", Arr(Lit(ref _sh[195], _ln[195], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[196], _ln[196], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)("M44 22 Q50 18 56 22"))).Put("collar", Lit(ref _sh[198], _ln[198], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#ff6f86")), Lit(ref _sh[197], _ln[197], ((V)(64D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#c8445d")), ((V)("#ff9cb0"))))).Put("tag", Lit(ref _sh[199], _ln[199], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#ffd84a")))).V, ref _ic6171[3298]);
SetC(DEFS_37, "waffles", NewObj(34).Put("G", ((V)(95.5))).Put("top", ((V)(15D))).Put("head", Arr(((V)(50D)), ((V)(46D)), ((V)(30D)), ((V)(26.5)))).Put("neck", Arr(((V)(50D)), ((V)(72D)))).Put("c", Lit(ref _sh[200], _ln[200], ((V)("#e8953e")), ((V)("#e0903c")), ((V)("#fff1de")), ((V)("#ffd29a")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#eda052")), Arr(((V)("#ffd29a")), ((V)("#e8953e")), ((V)("#b86424"))), ((V)("#ffd29a")))).Put("grads", Lit(ref _sh[201], _ln[201], Arr(Arr(((V)("0")), ((V)("#fffaf2"))), Arr(((V)("0.6")), ((V)("#fff1de"))), Arr(((V)("1")), ((V)("#f0d9b8")))))).Put("headD", ((V)("M50 20 Q57.38 14.9 61.86 21.98 Q71 19.63 71.92 27.62 Q81.44 28.38 78.64 36.05 Q87.08 39.81 81 46 Q87.08 52.19 78.64 55.95 Q81.44 63.62 71.92 64.38 Q71 72.37 61.86 70.02 Q57.38 77.1 50 72 Q42.62 77.1 38.14 70.02 Q29 72.37 28.08 64.38 Q18.56 63.62 21.36 55.95 Q12.92 52.19 19 46 Q12.92 39.81 21.36 36.05 Q18.56 28.38 28.08 27.62 Q29 19.63 38.14 21.98 Q42.62 14.9 50 20Z"))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("url(#wcr)")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[202], _ln[202], ((V)((-1D))), Arr(((V)(33D)), ((V)(34D))), Arr(((V)(28D)), ((V)(7D))), ((V)("M24 40 Q18 14 28 6 Q40 14 42 34Z"))), Lit(ref _sh[203], _ln[203], ((V)(1D)), Arr(((V)(67D)), ((V)(34D))), Arr(((V)(72D)), ((V)(7D))), ((V)("M76 40 Q82 14 72 6 Q60 14 58 34Z"))))).Put("arms", Arr(Lit(ref _sh[204], _ln[204], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[205], _ln[205], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(50D)), ((V)(79D)), ((V)((-22.5)))), Arr(((V)(51D)), ((V)(77D)), ((V)((-25.5)))), Arr(((V)(52.5)), ((V)(74D)), ((V)((-26.5)))))).Put("tailWag", ((V)(1.9))).Put("tailK", ((V)(8.5))).Put("tailTaper", Arr(((V)(0.92)), ((V)(0.78)))).Put("tailShade", ((V)("#b86424"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("tufts", Arr(Lit(ref _sh[206], _ln[206], Arr(((V)(26D)), ((V)(58D))), ((V)("M26 49 Q29.06 46.57 30.5 50.21 Q34.37 49.63 33.79 53.5 Q37.43 54.94 35 58 Q37.43 61.06 33.79 62.5 Q34.37 66.37 30.5 65.79 Q29.06 69.43 26 67 Q22.94 69.43 21.5 65.79 Q17.63 66.37 18.21 62.5 Q14.57 61.06 17 58 Q14.57 54.94 18.21 53.5 Q17.63 49.63 21.5 50.21 Q22.94 46.57 26 49Z"))), Lit(ref _sh[207], _ln[207], Arr(((V)(74D)), ((V)(58D))), ((V)("M74 49 Q77.06 46.57 78.5 50.21 Q82.37 49.63 81.79 53.5 Q85.43 54.94 83 58 Q85.43 61.06 81.79 62.5 Q82.37 66.37 78.5 65.79 Q77.06 69.43 74 67 Q70.94 69.43 69.5 65.79 Q65.63 66.37 66.21 62.5 Q62.57 61.06 65 58 Q62.57 54.94 66.21 53.5 Q65.63 49.63 69.5 50.21 Q70.94 46.57 74 49Z"))))).Put("faceExtra", Arr(Lit(ref _sh[208], _ln[208], ((V)("M50 30 Q54.77 28.38 57 30.8 Q63.02 30.42 62.12 33 Q67.79 33.96 64 36 Q67.79 38.04 62.12 39 Q63.02 41.58 57 41.2 Q54.77 43.62 50 42 Q45.23 43.62 43 41.2 Q36.98 41.58 37.88 39 Q32.21 38.04 36 36 Q32.21 33.96 37.88 33 Q36.98 30.42 43 30.8 Q45.23 28.38 50 30Z")), ((V)("url(#wcr)")), ((V)(0.85))), Lit(ref _sh[209], _ln[209], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[210], _ln[210], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))), Lit(ref _sh[211], _ln[211], ((V)("M47.5 61 Q50 67 52.5 61Z")), ((V)("#ff7f96"))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)(""))).Put("collar", Lit(ref _sh[213], _ln[213], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#b86424")), Lit(ref _sh[212], _ln[212], ((V)(66D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#7e3f12")), ((V)("#d9894a")), ((V)("#f2c48c"))))).Put("tag", Lit(ref _sh[214], _ln[214], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#fff8ee")), Arr(((V)("#ffffff")), ((V)("#efece6")), ((V)("#b3ada2")), ((V)("#8a8478"))))).V, ref _ic6171[3299]);
SetC(DEFS_37, "truffle", Lit(ref _sh[224], _ln[224], ((V)(95.5)), ((V)(21D)), Arr(((V)(50D)), ((V)(47D)), ((V)(30D)), ((V)(26D))), Arr(((V)(50D)), ((V)(72D))), Lit(ref _sh[215], _ln[215], ((V)("#f095ad")), ((V)("#f4a3b8")), ((V)("#d9718f")), ((V)("#f59ab2")), ((V)("#ff9fb6")), ((V)("#b8506e")), ((V)("#ff7f9a")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#ffb3c6")), Arr(((V)("#ffe6ec")), ((V)("#ffb8c8")), ((V)("#ee8aa6")))), Lit(ref _sh[216], _ln[216], Arr(Arr(((V)("0")), ((V)("#fff6f8"))), Arr(((V)("0.6")), ((V)("#ffe2ea"))), Arr(((V)("1")), ((V)("#f7c3d1"))))), Arr(((V)(50D)), ((V)(77D)), ((V)(23D)), ((V)(15.5))), Arr(((V)(50D)), ((V)(80D)), ((V)(14D)), ((V)(10D)), ((V)("url(#pcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Arr(((V)(0D)), ((V)(3.2)), ((V)(5.6)), ((V)(1.6)))), Arr(Lit(ref _sh[217], _ln[217], ((V)((-1D))), Arr(((V)(32D)), ((V)(30D))), Arr(((V)(27D)), ((V)(13.5))), ((V)("M25 33 Q16 16 28 13 Q38 16 39 27 Z")), ((V)("M27 28 Q22 18 29 17 Q35 19 35 26 Z"))), Lit(ref _sh[218], _ln[218], ((V)(1D)), Arr(((V)(68D)), ((V)(30D))), Arr(((V)(73D)), ((V)(13.5))), ((V)("M75 33 Q84 16 72 13 Q62 16 61 27 Z")), ((V)("M73 28 Q78 18 71 17 Q65 19 65 26 Z")))), Arr(Lit(ref _sh[219], _ln[219], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[220], _ln[220], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3))))), Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D)))), Arr(Arr(((V)(37D)), ((V)(43.5))), Arr(((V)(63D)), ((V)(43.5)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51.5)), ((V)(79D)), ((V)((-24D)))), Arr(((V)(58D)), ((V)(77D)), ((V)((-28D)))), Arr(((V)(66D)), ((V)(76D)), ((V)((-27D)))), Arr(((V)(73D)), ((V)(75D)), ((V)((-24D)))), Arr(((V)(78D)), ((V)(72D)), ((V)((-21D)))), Arr(((V)(79.5)), ((V)(68.5)), ((V)((-19.5)))), Arr(((V)(77D)), ((V)(66.5)), ((V)((-19.5)))), Arr(((V)(74.5)), ((V)(68D)), ((V)((-20.5)))), Arr(((V)(75.5)), ((V)(71D)), ((V)((-21.5)))), Arr(((V)(78D)), ((V)(71.5)), ((V)((-21D))))), ((V)(1.3)), ((V)(2.1)), Arr(((V)(1D)), ((V)(0.78))), ((V)("#d9718f")), Arr(((V)(50D)), ((V)(56D)), ((V)(10D)), ((V)(7D))), V.Null, Arr(((V)(50D)), ((V)(64.6)), ((V)(4.6))), Arr(Arr(((V)(27D)), ((V)(54D))), Arr(((V)(73D)), ((V)(54D)))), Arr(Lit(ref _sh[221], _ln[221], ((V)("M44.60 56.00 C44.60 54.62 45.36 53.50 46.30 53.50 C47.24 53.50 48.00 54.62 48.00 56.00 C48.00 57.38 47.24 58.50 46.30 58.50 C45.36 58.50 44.60 57.38 44.60 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[222], _ln[222], ((V)("M52.00 56.00 C52.00 54.62 52.76 53.50 53.70 53.50 C54.64 53.50 55.40 54.62 55.40 56.00 C55.40 57.38 54.64 58.50 53.70 58.50 C52.76 58.50 52.00 57.38 52.00 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[223], _ln[223], ((V)("M44.50 52.60 C44.50 51.99 45.84 51.50 47.50 51.50 C49.16 51.50 50.50 51.99 50.50 52.60 C50.50 53.21 49.16 53.70 47.50 53.70 C45.84 53.70 44.50 53.21 44.50 52.60Z")), ((V)("#ffffff")), ((V)(0.45)))), Arr(), ((V)("")), ((V)(""))), ref _ic6171[3300]);
SetC(DEFS_37, "ribbit", Lit(ref _sh[237], _ln[237], ((V)(95.5)), ((V)(19D)), Arr(((V)(50D)), ((V)(46D)), ((V)(34D)), ((V)(27D))), Arr(((V)(50D)), ((V)(70D))), Lit(ref _sh[225], _ln[225], ((V)("#b9e88e")), ((V)("#9fdb66")), ((V)("#fff2b8")), ((V)("#3f7a26")), ((V)("#ff4f86")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#9fdb66")), Arr(((V)("#ecffc6")), ((V)("#9fdb66")), ((V)("#5fa63a")))), Lit(ref _sh[226], _ln[226], Arr(Arr(((V)("0")), ((V)("#fffbe2"))), Arr(((V)("0.6")), ((V)("#fff2b8"))), Arr(((V)("1")), ((V)("#f2dc8c"))))), Arr(((V)(50D)), ((V)(78D)), ((V)(23D)), ((V)(15D))), Arr(((V)(50D)), ((V)(81D)), ((V)(15D)), ((V)(10D)), ((V)("url(#fcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(34D)), ((V)(90D))), Arr(((V)(66D)), ((V)(90D)))), Arr(((V)(10.5)), ((V)(5D)), ((V)(8D))), Arr(Arr(((V)((-5D))), ((V)(3.2)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(0D)), ((V)(4D)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(5D)), ((V)(3.2)), ((V)(2.3)), ((V)(2.1)))), Arr(Lit(ref _sh[227], _ln[227], Arr(((V)(33D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M21.00 31.00 C21.00 24.37 26.37 19.00 33.00 19.00 C39.63 19.00 45.00 24.37 45.00 31.00 C45.00 37.63 39.63 43.00 33.00 43.00 C26.37 43.00 21.00 37.63 21.00 31.00Z")), ((V)("url(#g)"))), Lit(ref _sh[228], _ln[228], Arr(((V)(67D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M55.00 31.00 C55.00 24.37 60.37 19.00 67.00 19.00 C73.63 19.00 79.00 24.37 79.00 31.00 C79.00 37.63 73.63 43.00 67.00 43.00 C60.37 43.00 55.00 37.63 55.00 31.00Z")), ((V)("url(#g)")))), (true ? V.True : V.False), Arr(), Arr(Lit(ref _sh[229], _ln[229], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)(15D))), Arr(((V)(33.1)), ((V)(69.5)))), Lit(ref _sh[230], _ln[230], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(66.9)), ((V)(69.5))))), Arr(Arr(((V)(33.5)), ((V)(32D))), Arr(((V)(66.5)), ((V)(32D)))), ((V)(5.6)), V.Null, V.Null, Arr(((V)(50D)), ((V)(52.4)), ((V)(3.8))), Arr(Arr(((V)(26D)), ((V)(56D))), Arr(((V)(74D)), ((V)(56D)))), Arr(Lit(ref _sh[231], _ln[231], ((V)("M41.80 37.00 C41.80 35.78 42.78 34.80 44.00 34.80 C45.22 34.80 46.20 35.78 46.20 37.00 C46.20 38.22 45.22 39.20 44.00 39.20 C42.78 39.20 41.80 38.22 41.80 37.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[232], _ln[232], ((V)("M55.40 38.50 C55.40 37.62 56.12 36.90 57.00 36.90 C57.88 36.90 58.60 37.62 58.60 38.50 C58.60 39.38 57.88 40.10 57.00 40.10 C56.12 40.10 55.40 39.38 55.40 38.50Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[233], _ln[233], ((V)("M21.20 48.00 C21.20 47.01 22.01 46.20 23.00 46.20 C23.99 46.20 24.80 47.01 24.80 48.00 C24.80 48.99 23.99 49.80 23.00 49.80 C22.01 49.80 21.20 48.99 21.20 48.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[234], _ln[234], ((V)("M75.00 47.00 C75.00 45.90 75.90 45.00 77.00 45.00 C78.10 45.00 79.00 45.90 79.00 47.00 C79.00 48.10 78.10 49.00 77.00 49.00 C75.90 49.00 75.00 48.10 75.00 47.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[235], _ln[235], ((V)("M45.60 47.00 C45.60 46.50 46.00 46.10 46.50 46.10 C47.00 46.10 47.40 46.50 47.40 47.00 C47.40 47.50 47.00 47.90 46.50 47.90 C46.00 47.90 45.60 47.50 45.60 47.00Z")), ((V)("#3f7a26"))), Lit(ref _sh[236], _ln[236], ((V)("M52.60 47.00 C52.60 46.50 53.00 46.10 53.50 46.10 C54.00 46.10 54.40 46.50 54.40 47.00 C54.40 47.50 54.00 47.90 53.50 47.90 C53.00 47.90 52.60 47.50 52.60 47.00Z")), ((V)("#3f7a26")))), Arr(), ((V)("")), ((V)(""))), ref _ic6171[3301]);
REST_38 = NewObj(54).Put("sblur", ((V)(0D))).Put("x", ((V)(0D))).Put("lift", ((V)(0D))).Put("tilt", ((V)(0D))).Put("sq", ((V)(0D))).Put("lean", ((V)(0D))).Put("bend", ((V)(0D))).Put("spin", ((V)(0D))).Put("turn", ((V)(0D))).Put("hyaw", ((V)(0D))).Put("twist", ((V)(0D))).Put("pitch", ((V)(0D))).Put("htilt", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("earL", ((V)(0D))).Put("earR", ((V)(0D))).Put("wag", ((V)(0D))).Put("curl", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).Put("close", ((V)(0D))).Put("sl", ((V)(0D))).Put("winkL", ((V)(0D))).Put("winkR", ((V)(0D))).Put("hap", ((V)(0D))).Put("wide", ((V)(0D))).Put("smile", ((V)(0D))).Put("open", ((V)(0D))).Put("mw", ((V)(1D))).Put("frown", ((V)(0D))).Put("blush", ((V)(0D))).Put("hLx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hLz", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hRy", ((V)(0D))).Put("hRz", ((V)(0D))).Put("puff", ((V)(0D))).Put("tongue", ((V)(0D))).Put("sqz", ((V)(0D))).Put("cross", ((V)(0D))).Put("teary", ((V)(0D))).Put("red", ((V)(0D))).Put("green", ((V)(0D))).Put("sit", ((V)(0D))).Put("bristle", ((V)(0D))).Put("dbb", ((V)(0D))).Put("dbh", ((V)(0D))).Put("dbs", ((V)(0D))).Put("wsk", ((V)(0D))).Put("noArm", ((V)(0D))).V;
AR_39 = Fn((V _arrowThis6788, int _argc6781, V K_6787, V _a6784, V _a6785, V _a6786, V[] _rest6782) => {
return Lit(ref _sh[238], _ln[238], K_6787, K_6787);
}, 1, "", true);
ER_40 = Fn((V _arrowThis6796, int _argc6789, V K_6795, V _a6792, V _a6793, V _a6794, V[] _rest6790) => {
return Lit(ref _sh[239], _ln[239], K_6795, K_6795);
}, 1, "", true);
STATES_41 = Lit(ref _sh[250], _ln[250], Lit(ref _sh[241], _ln[241], ((V)(8400D)), (true ? V.True : V.False), Lit(ref _sh[240], _ln[240], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(4200D)), ((V)(0.012)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(0.9)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.9))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(1.4)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-1.4))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(9D)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-9D))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(5200D)), ((V)(0D))), Arr(((V)(5280D)), ((V)((-9D))), ((V)("o"))), Arr(((V)(5420D)), ((V)(4D)), ((V)("io"))), Arr(((V)(5600D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[243], _ln[243], ((V)(6000D)), Arr(Arr(((V)(1950D)), ((V)("blink"))), Arr(((V)(4500D)), ((V)("blink")))), Lit(ref _sh[242], _ln[242], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-1D))), ((V)("o"))), Arr(((V)(1700D)), ((V)((-1D)))), Arr(((V)(1880D)), ((V)(1D)), ((V)("io"))), Arr(((V)(3200D)), ((V)(1D))), Arr(((V)(3380D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(0D))), Arr(((V)(3580D)), ((V)((-1D))), ((V)("o"))), Arr(((V)(4400D)), ((V)((-1D)))), Arr(((V)(4580D)), ((V)(0.8)), ((V)("io"))), Arr(((V)(5200D)), ((V)(0.8))), Arr(((V)(5400D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(850D)), ((V)((-0.97))), ((V)("io"))), Arr(((V)(1050D)), ((V)((-0.9))), ((V)("io"))), Arr(((V)(1950D)), ((V)((-0.9)))), Arr(((V)(2550D)), ((V)(0.97)), ((V)("io"))), Arr(((V)(2750D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(3300D)), ((V)(0.9))), Arr(((V)(3750D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(3950D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(3450D)), ((V)(0D))), Arr(((V)(3950D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(4450D)), ((V)(0.7))), Arr(((V)(4950D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(5250D)), ((V)((-0.5)))), Arr(((V)(5800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(900D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(1950D)), ((V)((-4D)))), Arr(((V)(2600D)), ((V)(4D)), ((V)("io"))), Arr(((V)(3300D)), ((V)(4D))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0D))), Arr(((V)(950D)), ((V)((-1.5))), ((V)("io"))), Arr(((V)(1950D)), ((V)((-1.5)))), Arr(((V)(2650D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(3300D)), ((V)(1.5))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(3450D)), ((V)(0D))), Arr(((V)(3950D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4450D)), ((V)((-0.04)))), Arr(((V)(4950D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(5250D)), ((V)(0.03))), Arr(((V)(5800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(850D)), ((V)(10D)), ((V)("io"))), Arr(((V)(1950D)), ((V)(10D))), Arr(((V)(2550D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1950D)), ((V)(0D))), Arr(((V)(2550D)), ((V)(10D)), ((V)("io"))), Arr(((V)(3300D)), ((V)(10D))), Arr(((V)(3750D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0D))), Arr(((V)(550D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(750D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D))), Arr(((V)(2200D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3350D)), ((V)(0D))), Arr(((V)(3550D)), ((V)(1.6)), ((V)("o"))), Arr(((V)(3750D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0D))), Arr(((V)(700D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2150D)), ((V)(0D))), Arr(((V)(2350D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(2550D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3500D)), ((V)(0D))), Arr(((V)(3700D)), ((V)(1.6)), ((V)("o"))), Arr(((V)(3900D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[244], _ln[244], ((V)(5400D)), ((V)(1800D)), NewObj(8).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)((-0.05))), ((V)("o"))), Arr(((V)(480D)), ((V)(0.38)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.4)), ((V)("l"))), Arr(((V)(1030D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(1180D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(1340D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(1520D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.85)), ((V)("o"))), Arr(((V)(920D)), ((V)(0.85))), Arr(((V)(1040D)), ((V)(0D)), ((V)("o"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(1D)), ((V)("o"))), Arr(((V)(1500D)), ((V)(1D))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0.45)), ((V)("o"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(980D)), ((V)(0D))), Arr(((V)(1110D)), ((V)(3.5)), ((V)("o"))), Arr(((V)(1240D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_39, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(18D)), ((V)("io"))), Arr(((V)(900D)), ((V)(20D))), Arr(((V)(1050D)), ((V)((-4D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_40, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(12D)), ((V)("io"))), Arr(((V)(900D)), ((V)(14D))), Arr(((V)(1050D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(1000D)), ((V)(0.6))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[245], _ln[245], ((V)(5400D)), Arr(Arr(((V)(1750D)), ((V)("blink"))), Arr(((V)(4450D)), ((V)("blink")))), NewObj(7).Put("spin", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-25D))), ((V)("io"))), Arr(((V)(1450D)), ((V)(375D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(360D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(360D))), Arr(((V)(3200D)), ((V)(335D)), ((V)("io"))), Arr(((V)(4150D)), ((V)(735D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(720D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(900D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3600D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(700D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(1250D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(1600D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(3400D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(3950D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(4300D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(550D)), ((V)(0D))), Arr(((V)(850D)), ((V)(4D)), ((V)("o"))), Arr(((V)(1200D)), ((V)(4D))), Arr(((V)(1450D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3250D)), ((V)(0D))), Arr(((V)(3550D)), ((V)(4D)), ((V)("o"))), Arr(((V)(3900D)), ((V)(4D))), Arr(((V)(4150D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_39, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(750D)), ((V)(35D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(35D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(3450D)), ((V)(35D)), ((V)("o"))), Arr(((V)(4000D)), ((V)(35D))), Arr(((V)(4200D)), ((V)(0D)), ((V)("io")))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(1700D)), ((V)(0.7))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(4400D)), ((V)(0.7))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(1D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(1D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(1D))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[246], _ln[246], ((V)(5700D)), ((V)(1900D)), NewObj(7).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0.24)), ((V)("io"))), Arr(((V)(410D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(640D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(780D)), ((V)((-0.12))), ((V)("i"))), Arr(((V)(820D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(960D)), ((V)((-0.07))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.035)), ((V)("io"))), Arr(((V)(1260D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)(0D))), Arr(((V)(620D)), ((V)(18D)), ((V)("o"))), Arr(((V)(820D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_39, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(460D)), ((V)(38D)), ((V)("o"))), Arr(((V)(700D)), ((V)(26D)), ((V)("io"))), Arr(((V)(830D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_40, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(450D)), ((V)(10D)), ((V)("o"))), Arr(((V)(650D)), ((V)(2D)), ((V)("io"))), Arr(((V)(830D)), ((V)(12D)), ((V)("o"))), Arr(((V)(1000D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io")))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(450D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(850D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(500D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(820D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(430D)), ((V)(0D)), ((V)("io"))), Arr(((V)(800D)), ((V)(0D))), Arr(((V)(840D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[247], _ln[247], ((V)(7200D)), ((V)(2400D)), NewObj(10).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(270D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(600D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(640D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(760D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(860D)), ((V)(0.18)), ((V)("io"))), Arr(((V)(930D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(1140D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(1260D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(1300D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(1440D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)(13D)), ((V)("o"))), Arr(((V)(640D)), ((V)(0D)), ((V)("i"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(13D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("i"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-7D))), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(7D)), ((V)("io"))), Arr(((V)(1360D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(720D)), ((V)(4D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(3D)), ((V)("io"))), Arr(((V)(1380D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_39, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(330D)), ((V)(48D)), ((V)("o"))), Arr(((V)(640D)), ((V)(40D))), Arr(((V)(700D)), ((V)(24D)), ((V)("io"))), Arr(((V)(860D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(990D)), ((V)(48D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(40D))), Arr(((V)(1400D)), ((V)(24D)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io")))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(16D)), ((V)("io"))), Arr(((V)(600D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(900D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(1500D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1800D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(2100D)), ((V)(10D)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.5))))).Put("ly", Arr(Arr(((V)(0D)), ((V)((-0.3)))))).V), Lit(ref _sh[248], _ln[248], ((V)(5200D)), Arr(Arr(((V)(2400D)), ((V)("blink2")))), NewObj(14).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0.16)), ((V)("o"))), Arr(((V)(380D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(700D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(900D)), ((V)(0.12)), ((V)("o"))), Arr(((V)(1050D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)(0.1)), ((V)("o"))), Arr(((V)(3900D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(4200D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(4350D)), ((V)(0.08)), ((V)("o"))), Arr(((V)(4550D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(560D)), ((V)(9D)), ((V)("o"))), Arr(((V)(880D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3820D)), ((V)(0D))), Arr(((V)(4020D)), ((V)(6D)), ((V)("o"))), Arr(((V)(4300D)), ((V)(0D)), ((V)("i"))))).Put("x", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(880D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(2500D)), ((V)((-7D)))), Arr(((V)(3300D)), ((V)(0D)), ((V)("io"))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-5D))), ((V)("o"))), Arr(((V)(880D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1100D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(900D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io"))))).Put("wide", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(340D)), ((V)(1D)), ((V)("o"))), Arr(((V)(2300D)), ((V)(1D))), Arr(((V)(2700D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.3))), Arr(((V)(3800D)), ((V)(1D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(1D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.7)), ((V)("o"))), Arr(((V)(1900D)), ((V)(0.65))), Arr(((V)(2300D)), ((V)(0.15)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.1))), Arr(((V)(3800D)), ((V)(0.65)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.55))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(280D)), ((V)(1D))), Arr(((V)(360D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(2300D)), ((V)(0.6))), Arr(((V)(2700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(1D))), Arr(((V)(3800D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.6))), Arr(((V)(4900D)), ((V)(1D)), ((V)("io"))))).Spread(Call(AR_39, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)(34D)), ((V)("o"))), Arr(((V)(1900D)), ((V)(30D))), Arr(((V)(2400D)), ((V)(8D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(8D))), Arr(((V)(3800D)), ((V)(34D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(30D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_40, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-12D))), ((V)("o"))), Arr(((V)(1700D)), ((V)((-10D)))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)((-10D))), ((V)("o"))), Arr(((V)(4500D)), ((V)((-8D)))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Put("lx", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2500D)), ((V)(0D))), Arr(((V)(2650D)), ((V)((-0.9))), ((V)("o"))), Arr(((V)(3000D)), ((V)((-0.9)))), Arr(((V)(3150D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(3550D)), ((V)(0.9))), Arr(((V)(3700D)), ((V)(0D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2550D)), ((V)(0D))), Arr(((V)(2900D)), ((V)((-0.35))), ((V)("io"))), Arr(((V)(3100D)), ((V)((-0.35)))), Arr(((V)(3450D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(3600D)), ((V)(0.35))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.25)), ((V)("o"))), Arr(((V)(1500D)), ((V)(0.2))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(2000D)), ((V)(0.6))), Arr(((V)(2600D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[249], _ln[249], ((V)(9000D)), (true ? V.True : V.False), Arr(Arr(((V)(8550D)), ((V)("blink2")))), NewObj(10).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.9))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(1D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(1100D)), ((V)((-0.08)))), Arr(((V)(1500D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(2800D)), ((V)(0.05))), Arr(((V)(4100D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(5400D)), ((V)(0.03)), ((V)("s"))), Arr(((V)(6700D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(8000D)), ((V)(0.05)), ((V)("s"))), Arr(((V)(8250D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(8500D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(8800D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_39, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(36D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(36D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io")))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(2300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(2800D)), ((V)(1D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(1D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("o"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.4))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2800D)), ((V)((-0.4))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.4)))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(7D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(7D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_40, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(8D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(8D))), Arr(((V)(8300D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io")))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(8200D)), ((V)(0.3))), Arr(((V)(8400D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3400D)), ((V)((-0.3))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.3)))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io"))))).V));
RELEASE_42 = Lit(ref _sh[251], _ln[251], ((V)(1000D)), NewObj(5).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(3D)), ((V)("o"))), Arr(((V)(270D)), ((V)(0D)), ((V)("i"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(700D)), ((V)(0.8))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_40, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(300D)), ((V)(6D)), ((V)("io"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io")))))).V);
POKE_43 = Fn((V _arrowThis6804, int _argc6797, V s_6803, V _a6800, V _a6801, V _a6802, V[] _rest6798) => {
return Lit(ref _sh[253], _ln[253], ((V)(1100D)), Lit(ref _sh[252], _ln[252], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)((4D * ToNum(s_6803)))), ((V)("o"))), Arr(((V)(300D)), ((V)(((-1.6) * ToNum(s_6803)))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(40D)), ((V)(1D)), ((V)("o"))), Arr(((V)(170D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(850D)), ((V)(0.3))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)(0.06)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(380D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(580D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(680D)), ((V)((-0.01))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))))));
}, 1, "", true);
HYAW_44 = New(GV("Set", ref _ic6171[3302]), Arr());
SOFT_45 = New(GV("Set", ref _ic6171[3303]), Arr(((V)("mittens")), ((V)("biscuit")), ((V)("prickle")), ((V)("nibbles")), ((V)("quill")), ((V)("poppy")), ((V)("duchess")), ((V)("mamapaws")), ((V)("waffles")), ((V)("truffle")), ((V)("ribbit"))));
DENT_47 = Lit(ref _sh[255], _ln[255], ((V)(600D)), Lit(ref _sh[254], _ln[254], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(50D)), ((V)(0.05)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(360D)), ((V)(0D)), ((V)("io"))))));
PRE_52 = Lit(ref _sh[279], _ln[279], Lit(ref _sh[256], _ln[256], ((V)(3D)), ((V)(9D)), ((V)((-6D))), ((V)(90D)), ((V)(650D)), Arr(((V)(0.5)), ((V)(0.9))), Arr(((V)("#d9a35a")), ((V)("#b77a3a")), ((V)("#f0c890"))), ((V)("dot"))), Lit(ref _sh[257], _ln[257], ((V)(5D)), ((V)(20D)), ((V)((-16D))), ((V)(80D)), ((V)(750D)), Arr(((V)(0.7)), ((V)(1.2))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[258], _ln[258], ((V)(8D)), ((V)(28D)), ((V)((-28D))), ((V)(95D)), ((V)(820D)), Arr(((V)(0.8)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[259], _ln[259], ((V)(1D)), ((V)(0.6)), ((V)(3D)), ((V)(16D)), ((V)(1150D)), Arr(((V)(1D)), ((V)(1.2))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[260], _ln[260], ((V)(2D)), ((V)(5D)), ((V)(24D)), ((V)((-15D))), ((V)(75D)), ((V)(760D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop")), ((V)(1D))), Lit(ref _sh[261], _ln[261], ((V)(2D)), ((V)(7D)), ((V)((-9D))), ((V)((-3D))), ((V)(1700D)), Arr(((V)(1.2)), ((V)(2.6))), ((V)("bubble"))), Lit(ref _sh[262], _ln[262], ((V)(1D)), ((V)(3D)), ((V)(7D)), ((V)((-6D))), ((V)((-1.5))), ((V)(2600D)), Arr(((V)(3.6)), ((V)(4.6))), ((V)("bubble")), ((V)(1D))), Lit(ref _sh[263], _ln[263], ((V)(4D)), ((V)(16D)), ((V)((-6D))), ((V)(0D)), ((V)(700D)), Arr(((V)(1.4)), ((V)(2.4))), Arr(((V)("#fff3a0")), ((V)("#ffffff"))), ((V)("star"))), Lit(ref _sh[264], _ln[264], ((V)(1D)), ((V)(7D)), ((V)((-12D))), ((V)((-2D))), ((V)(1300D)), Arr(((V)(0.8)), ((V)(1.1))), ((V)("heart"))), Lit(ref _sh[265], _ln[265], ((V)(1D)), ((V)(7D)), ((V)((-7D))), ((V)((-1D))), ((V)(1900D)), Arr(((V)(1D)), ((V)(1.3))), Arr(((V)("#8fae55")), ((V)("#a3c266"))), ((V)("wave"))), Lit(ref _sh[266], _ln[266], ((V)(2D)), ((V)(3D)), ((V)((-13D))), ((V)((-4D))), ((V)(900D)), Arr(((V)(1.6)), ((V)(2.6))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[267], _ln[267], ((V)(2D)), ((V)(9D)), ((V)((-3D))), ((V)(0D)), ((V)(1300D)), Arr(((V)(1.6)), ((V)(2.8))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[268], _ln[268], ((V)(1D)), ((V)(2D)), ((V)(20D)), ((V)((-10D))), ((V)(70D)), ((V)(800D)), Arr(((V)(0.7)), ((V)(0.8))), Arr(((V)("#2a1a30"))), ((V)("seed")), ((V)(1D))), Lit(ref _sh[269], _ln[269], ((V)(9D)), ((V)(20D)), ((V)(2D)), ((V)(18D)), ((V)(620D)), Arr(((V)(0.5)), ((V)(1D))), Arr(((V)("#d6f2fc")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[270], _ln[270], ((V)(1D)), ((V)(9D)), ((V)((-11D))), ((V)((-2D))), ((V)(1400D)), Arr(((V)(1D)), ((V)(1D))), Arr(((V)("#8f3cf2")), ((V)("#ff5cc6")), ((V)("#2f7fd6"))), ((V)("note"))), Lit(ref _sh[271], _ln[271], ((V)(1D)), ((V)(0D)), ((V)(2D)), ((V)(20D)), ((V)(900D)), Arr(((V)(1.1)), ((V)(1.1))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[272], _ln[272], ((V)(1D)), ((V)(0D)), ((V)(2.2)), ((V)((-24D))), ((V)(120D)), ((V)(3600D)), Arr(((V)(1D)), ((V)(1.15))), ((V)("duck")), ((V)(1D)), ((V)(1D))), Lit(ref _sh[273], _ln[273], ((V)(3D)), ((V)(8D)), ((V)((-2D))), ((V)(5D)), ((V)(1500D)), Arr(((V)(0.35)), ((V)(0.75))), Arr(((V)("#fff1d6")), ((V)("#d2b6f4")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[274], _ln[274], ((V)(4D)), ((V)(22D)), ((V)((-22D))), ((V)(90D)), ((V)(950D)), Arr(((V)(0.7)), ((V)(0.9))), Arr(((V)("#ffd84a")), ((V)("#7cc8ff")), ((V)("#9be38a")), ((V)("#ffffff")), ((V)("#ff5cc6"))), ((V)("seed"))), Lit(ref _sh[275], _ln[275], ((V)(3D)), ((V)(10D)), ((V)(2D)), ((V)(70D)), ((V)(900D)), Arr(((V)(0.45)), ((V)(0.75))), Arr(((V)("#ffffff")), ((V)("#f2f0ff")), ((V)("#fffbe6"))), ((V)("dot"))), Lit(ref _sh[276], _ln[276], ((V)(3D)), ((V)(14D)), ((V)((-15D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#e8352a")), ((V)("#ff5a4a")), ((V)("#c8241c"))), ((V)("drop"))), Lit(ref _sh[277], _ln[277], ((V)(4D)), ((V)(18D)), ((V)((-20D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.8)), ((V)(1.3))), Arr(((V)("#8a5a3a")), ((V)("#b07a52"))), ((V)("drop"))), Lit(ref _sh[278], _ln[278], ((V)(1D)), ((V)(3D)), ((V)(26D)), ((V)((-3D))), ((V)(0D)), ((V)(1000D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#9ad8cc")), ((V)("#7cc8ff"))), ((V)("wisp")), ((V)(1D))));
DUCK_57 = ((V)("<ellipse cx=\"0.2\" cy=\"-2\" rx=\"3.5\" ry=\"2.3\" fill=\"#e9a512\"/><ellipse cx=\"-0.2\" cy=\"-2.4\" rx=\"3.1\" ry=\"1.9\" fill=\"#ffd43b\"/><path d=\"M-3 -2.6 L-4.5 -4.2 L-2.4 -3.5Z\" fill=\"#ffd43b\"/><path d=\"M-1.6 -2.6 Q0 -1.2 1.4 -2.6\" stroke=\"#e9a512\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"1.95\" cy=\"-4.85\" r=\"1.85\" fill=\"#e9a512\"/><circle cx=\"1.8\" cy=\"-5\" r=\"1.75\" fill=\"#ffd43b\"/><ellipse cx=\"3.7\" cy=\"-4.6\" rx=\"1.05\" ry=\"0.5\" fill=\"#ff8a2a\"/><circle cx=\"2.4\" cy=\"-5.4\" r=\"0.36\" fill=\"#2a1a30\"/><ellipse cx=\"1.1\" cy=\"-5.8\" rx=\"0.6\" ry=\"0.35\" fill=\"#fff8d0\"/><ellipse cx=\"-1.2\" cy=\"-3.3\" rx=\"1\" ry=\"0.4\" fill=\"#fff8d0\" opacity=\"0.8\"/>"));
bub_58 = Fn((V _arrowThis6815, int _argc6805, V x_6811, V y_6812, V r_6813, V op_6814, V[] _rest6806) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N(H400(ToNum(x_6811))).S("\" cy=\"").N(H400(ToNum(y_6812))).S("\" r=\"").N(H400(ToNum(r_6813))).S("\" fill=\"#ffffff\" stroke=\"#cfe8f4\" stroke-width=\"0.35\" opacity=\"").N(H400(ToNum(op_6814))).S("\"/><circle cx=\"").N(H400((ToNum(x_6811) - (ToNum(r_6813) * 0.35)))).S("\" cy=\"").N(H400((ToNum(y_6812) - (ToNum(r_6813) * 0.38)))).S("\" r=\"").N(H400((ToNum(r_6813) * 0.26))).S("\" fill=\"#eaf7ff\" opacity=\"").N(H400(ToNum(op_6814))).S("\"/>").End()));
}, 4, "", true);
blinkC_61 = Fn((V _arrowThis6823, int _argc6816, V t_6822, V _a6819, V _a6820, V _a6821, V[] _rest6817) => {
MC[] _mc6824 = _mc;
return (LtN(t_6822, 0D) ? ((V)(0D)) : (LtN(t_6822, 75D) ? InvokeC(EZ_18, "i", ref _mc6824[768], ((V)((ToNum(t_6822) / 75D)))) : ((V)((LtN(t_6822, 105D) ? 1D : (LtN(t_6822, 240D) ? (1D - ToNum(InvokeC(EZ_18, "o", ref _mc6824[769], ((V)(((ToNum(t_6822) - 105D) / 135D)))))) : 0D))))));
}, 1, "", true);
FX_64 = NewObj(3).Put("sleep", Fn((V _self6825, int _argc6826, V I_6832, V t_6833, V _a6830, V _a6831, V[] _rest6827) => {
IC[] _ic6838 = _ic;
JsStrBuf h_6834 = null;
V x0_6835 = default;
V y0_6836 = default;
if (_self6825.IsNullish) _self6825 = GlobalV;
if ((LtN(t_6833, 2900D) || GtN(t_6833, 8150D))) {
return ((V)(""));
}
h_6834 = JsStrBuf.Local("");
{ V _t6837 = GetC(I_6832, "topW", ref _ic6838[3304]);
{ V _t6839 = ListOf(_t6837);
{ V _t6840 = GetIdx(_t6839, 0D);
x0_6835 = _t6840; }
{ V _t6841 = GetIdx(_t6839, 1D);
y0_6836 = _t6841; }
} }
{
double i_6842 = 0;
i_6842 = 0D;
while (true) {
if (!((i_6842 < 3D))) break;
double u_6844 = 0;
V x_6845 = default;
double y_6846 = 0;
u_6844 = ((((ToNum(t_6833) - 2900D) / 2600D) + (i_6842 / 3D)) % 1D);
x_6845 = Add(Add(Add(x0_6835, ((V)(16D))), ((V)((u_6844 * 14D)))), ((V)((FdLibm.Sin((u_6844 * TAU_12)) * 2D))));
y_6846 = (ToNum(Add(y0_6836, ((V)(4D)))) - (u_6844 * 22D));
h_6834.S("<text x=\"").N(H400(ToNum(x_6845))).S("\" y=\"").N(H400(y_6846)).S("\" font-family=\"Fredoka,sans-serif\" font-weight=\"700\" font-size=\"").N(H400((5D + (u_6844 * 5D)))).S("\" fill=\"#8f3cf2\" stroke=\"#ffffff\" stroke-width=\"0.6\" paint-order=\"stroke\" opacity=\"").N(H400(FdLibm.Sin((System.Math.PI * u_6844)))).S("\">z</text>");
i_6842++;
}
}
return ((V)(h_6834.Str));
return default;
}, 2, "sleep", false)).Put("happy", Fn((V _self6847, int _argc6848, V I_6854, V t_6855, V _a6852, V _a6853, V[] _rest6849) => {
JsStrBuf h_6856 = null;
if (_self6847.IsNullish) _self6847 = GlobalV;
h_6856 = JsStrBuf.Local("");
{
double i_6857 = 0;
i_6857 = 0D;
while (true) {
if (!((i_6857 < 8D))) break;
double a_6859 = 0;
double u_6860 = 0;
double r_6861 = 0;
a_6859 = (((i_6857 / 8D) * TAU_12) + (i_6857 * 0.7));
u_6860 = (((ToNum(t_6855) / 900D) + (i_6857 / 8D)) % 1D);
r_6861 = (36D * (0.55 + (0.45 * u_6860)));
h_6856.S("<path d=\"").V(Call(star4_36, V.Undef, ((V)((50D + (FdLibm.Cos(a_6859) * r_6861)))), ((V)((52D + ((FdLibm.Sin(a_6859) * r_6861) * 0.8)))), ((V)((1.2 + (2.2 * FdLibm.Sin((System.Math.PI * u_6860)))))))).S("\" fill=\"").S((NumTruthy((i_6857 % 2D)) ? "#fff3a0" : "#ffffff")).S("\" opacity=\"").N(H400(FdLibm.Sin((System.Math.PI * u_6860)))).S("\"/>");
i_6857++;
}
}
return ((V)(h_6856.Str));
return default;
}, 2, "happy", false)).Put("surprised", Fn((V _self6862, int _argc6863, V I_6869, V t_6870, V _a6867, V _a6868, V[] _rest6864) => {
MC[] _mc6895 = _mc;
IC[] _ic6877 = _ic;
double u_6871 = 0;
V x0_6872 = default;
V y0_6873 = default;
double a_6874 = 0;
JsStrBuf h_6875 = null;
if (_self6862.IsNullish) _self6862 = GlobalV;
u_6871 = H396(((ToNum(t_6870) - 300D) / 700D), 0D, 1D);
if (((u_6871 <= 0D) || (u_6871 >= 1D))) {
return ((V)(""));
}
{ V _t6876 = GetC(I_6869, "topW", ref _ic6877[3305]);
{ V _t6878 = ListOf(_t6876);
{ V _t6879 = GetIdx(_t6878, 0D);
x0_6872 = _t6879; }
{ V _t6880 = GetIdx(_t6878, 1D);
y0_6873 = _t6880; }
} }
a_6874 = FdLibm.Sin((System.Math.PI * u_6871));
h_6875 = new JsStrBuf("");
InvokeC(Arr(((V)((-34D))), ((V)(0D)), ((V)(34D))), "forEach", ref _mc6895[770], Fn((V _arrowThis6888, int _argc6881, V d_6887, V _a6884, V _a6885, V _a6886, V[] _rest6882) => {
double r_6889 = 0;
double s_6890 = 0;
V x1_6891 = default;
double y1_6892 = 0;
V x2_6893 = default;
double y2_6894 = 0;
r_6889 = (ToNum(d_6887) * D2R_11);
s_6890 = (6D + (u_6871 * 4D));
x1_6891 = Add(x0_6872, ((V)((FdLibm.Sin(r_6889) * s_6890))));
y1_6892 = ((ToNum(y0_6873) - 3D) - (FdLibm.Cos(r_6889) * s_6890));
x2_6893 = Add(x0_6872, ((V)((FdLibm.Sin(r_6889) * (s_6890 + 5D)))));
y2_6894 = ((ToNum(y0_6873) - 3D) - (FdLibm.Cos(r_6889) * (s_6890 + 5D)));
h_6875.S("<path d=\"M").N(H400(ToNum(x1_6891))).S(" ").N(H400(y1_6892)).S(" L").N(H400(ToNum(x2_6893))).S(" ").N(H400(y2_6894)).S("\" stroke=\"#8f3cf2\" stroke-width=\"1.6\" stroke-linecap=\"round\" opacity=\"").N(H400(a_6874)).S("\"/>");
return default;
}, 1, "", true));
return ((V)(h_6875.Str));
return default;
}, 2, "surprised", false)).V;
ALL_68 = New(GV("Set", ref _ic6171[3306]));
raf_69 = ((V)(0D));
last_70 = ((V)(0D));
UID_71 = 0D;
kick_73 = Fn((V _arrowThis6902, int _argc6896, V _a6898, V _a6899, V _a6900, V _a6901, V[] _rest6897) => {
IC[] _ic6903 = _ic;
if (!(Truthy(raf_69))) {
last_70 = ((V)(0D));
raf_69 = Call(GV("requestAnimationFrame", ref _ic6903[3307]), V.Undef, loop_72);
}
return default;
}, 0, "", true);
Call(GV("setInterval", ref _ic6171[3314]), V.Undef, Fn((V _arrowThis6922, int _argc6916, V _a6918, V _a6919, V _a6920, V _a6921, V[] _rest6917) => {
MC[] _mc6924 = _mc;
IC[] _ic6923 = _ic;
V n_6911 = default;
n_6911 = InvokeC(GV("performance", ref _ic6923[3311]), "now", ref _mc6924[772]);
if (Truthy((GetC(ALL_68, "size", ref _ic6923[3312]) is var _t6925 && !Truthy(_t6925) ? _t6925 : (((ToNum(n_6911) - ToNum(last_70)) > 80D) ? V.True : V.False)))) {
V r_6915 = default;
r_6915 = raf_69;
raf_69 = ((V)(0D));
if (Truthy(r_6915)) {
Call(GV("cancelAnimationFrame", ref _ic6923[3313]), V.Undef, r_6915);
}
Call(loop_72, V.Undef, n_6911);
}
return default;
}, 0, "", true), ((V)(50D)));
LPARTS_74 = Arr(Arr(((V)("mane")), ((V)(40D))), Arr(((V)("tail")), ((V)(16D)), ((V)("tube"))), Arr(((V)("body")), ((V)(36D))), Arr(((V)("earL")), ((V)(18D)), ((V)("tube"))), Arr(((V)("earR")), ((V)(18D)), ((V)("tube"))), Arr(((V)("head")), ((V)(40D))), Arr(((V)("armL")), ((V)(16D))), Arr(((V)("armR")), ((V)(16D))), Arr(((V)("footL")), ((V)(13D))), Arr(((V)("footR")), ((V)(13D))));
LOCC_75 = Lit(ref _sh[280], _ln[280], Arr(Arr(((V)("head")), ((V)(0.75))), Arr(((V)("armL")), ((V)(0.6))), Arr(((V)("armR")), ((V)(0.6)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.6)))));
LRECT_76 = ((V)("M-90 -110H190V210H-90Z "));
LOOK0_77 = Lit(ref _sh[281], _ln[281], Arr(((V)(0.75)), ((V)(0.55))), ((V)(0.5)), ((V)(0.42)), ((V)("#fff4dc")), ((V)(1.05)), ((V)(0D)), ((V)(1D)));
MODES_78 = NewObj(4).Put("1", Lit(ref _sh[282], _ln[282], ((V)(0D)))).Put("2", Lit(ref _sh[283], _ln[283], ((V)(0.7)), ((V)("#4a3a2e")))).Put("3", Lit(ref _sh[284], _ln[284], ((V)(1.05)), ((V)("#4a3a2e")))).Put("4", Lit(ref _sh[285], _ln[285], ((V)(1.05)), V.Null)).V;
LOOK_79 = 4D;
rgbP_80 = FnTup((V _arrowThis6933, int _argc6926, V c_6932, V _a6929, V _a6930, V _a6931, V[] _rest6927) => {
MC[] _mc6938 = _mc;
V m_6934 = default;
V h_6935 = default;
V x_6936 = default;
m_6934 = InvokeC(((V)(ToStrS((c_6932 is var _t6937 && Truthy(_t6937) ? _t6937 : ((V)("")))))), "match", ref _mc6938[773], NewRegExp(RX12, "rgba?\\(([\\d.]+),\\s*([\\d.]+),\\s*([\\d.]+)", ""));
if (Truthy(m_6934)) {
return new Tup(((V)(ToNum(GetI(m_6934, 1)))), ((V)(ToNum(GetI(m_6934, 2)))), ((V)(ToNum(GetI(m_6934, 3)))));
}
h_6935 = InvokeC(((V)(ToStrS((c_6932 is var _t6939 && Truthy(_t6939) ? _t6939 : ((V)("")))))), "match", ref _mc6938[774], NewRegExp(RX13, "^#([\\da-f]{3}|[\\da-f]{6})$", "i"));
if (!(Truthy(h_6935))) {
return Tup.Of(V.Null);
}
x_6936 = GetI(h_6935, 1);
if (SEqN(GetLen(x_6936), 3D)) {
x_6936 = InvokeC(x_6936, "replace", ref _mc6938[775], NewRegExp(RX14, ".", "g"), ((V)("$&$&")));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(2D)), ((V)(4D))), "map", ref _mc6938[777], Fn((V _arrowThis6947, int _argc6940, V i_6946, V _a6943, V _a6944, V _a6945, V[] _rest6941) => {
MC[] _mc6948 = _mc;
return ((V)(ParseInt(InvokeC(x_6936, "slice", ref _mc6948[776], i_6946, Add(i_6946, ((V)(2D)))), ((V)(16D)))));
}, 1, "", true)));
return default;
}, 1, "", true);
lineOf_84 = Fn((V _arrowThis6956, int _argc6949, V c_6955, V _a6952, V _a6953, V _a6954, V[] _rest6950) => {
V h_6957 = default;
V s_6958 = default;
V l_6959 = default;
{ Tup _t6960 = CallT(hsl_82, V.Undef, c_6955).Listed();
h_6957 = _t6960.Get(0);
s_6958 = _t6960.Get(1);
l_6959 = _t6960.Get(2);
}
if (LtN(s_6958, 0.1)) {
h_6957 = (LtN(s_6958, 0.03) ? ((V)(0.08)) : h_6957);
s_6958 = ((V)(0.22));
}
return Call(hex_83, V.Undef, Arr(h_6957, ((V)(Min(1D, ((ToNum(s_6958) * 1.12) + 0.06)))), ((V)(Max(0.1, Min(0.42, (ToNum(l_6959) * 0.42)))))));
return default;
}, 1, "", true);
shadeOf_85 = Fn((V _arrowThis6968, int _argc6961, V c_6967, V _a6964, V _a6965, V _a6966, V[] _rest6962) => {
V h_6969 = default;
V s_6970 = default;
V l_6971 = default;
{ Tup _t6972 = CallT(hsl_82, V.Undef, c_6967).Listed();
h_6969 = _t6972.Get(0);
s_6970 = _t6972.Get(1);
l_6971 = _t6972.Get(2);
}
return Call(hex_83, V.Undef, Arr(h_6969, ((V)(Min(1D, ((ToNum(s_6970) * 1.05) + 0.05)))), ((V)((ToNum(l_6971) * 0.55)))));
return default;
}, 1, "", true);
mixHex_86 = Fn((V _arrowThis6982, int _argc6973, V a_6979, V b_6980, V t_6981, V _a6978, V[] _rest6974) => {
MC[] _mc6994 = _mc;
V A_6983 = default;
V B_6984 = default;
A_6983 = Call(rgbP_80, V.Undef, a_6979);
B_6984 = Call(rgbP_80, V.Undef, b_6980);
return Call(hex_83, V.Undef, Call(hsl_82, V.Undef, InvokeC(A_6983, "map", ref _mc6994[778], Fn((V _arrowThis6993, int _argc6985, V v_6991, V i_6992, V _a6989, V _a6990, V[] _rest6986) => {
return Add(v_6991, ((V)(((ToNum(GetK(B_6984, i_6992)) - ToNum(v_6991)) * ToNum(t_6981)))));
}, 2, "", true))));
return default;
}, 3, "", true);
FACE_88 = New(GV("Map", ref _ic6171[3315]));
SVGNS_93 = ((V)("http://www.w3.org/2000/svg"));
FIDGETS_99 = Arr();
FIDK_100 = NewObj(0).V;
PRESS_101 = NewObj(0).V;
REL_102 = NewObj(0).V;
SetC(GV("window", ref _ic6171[3321]), "RiveRig", Lit(ref _sh[286], _ln[286], ((V)(2D)), Fn((V _arrowThis7002, int _argc6995, V m_7001, V _a6998, V _a6999, V _a7000, V[] _rest6996) => {
MC[] _mc7015 = _mc;
LOOK_79 = (SEq(m_7001, (true ? V.True : V.False)) ? 4D : (SEq(m_7001, (false ? V.True : V.False)) ? 0D : Max(0D, Min(4D, ((double)(ToInt32(ToNum(m_7001)) | ToInt32(0D)))))));
InvokeC(ALL_68, "forEach", ref _mc7015[780], Fn((V _arrowThis7010, int _argc7003, V I_7009, V _a7006, V _a7007, V _a7008, V[] _rest7004) => {
MC[] _mc7012 = _mc;
IC[] _ic7011 = _ic;
Call(applyLook_89, V.Undef, I_7009);
try {
Call(tick_62, V.Undef, I_7009, InvokeC(GV("performance", ref _ic7011[3316]), "now", ref _mc7012[779]), ((V)(0.016)));
} catch (System.Exception _ex7013) {
V e_7014 = default;
e_7014 = Caught(_ex7013);

}
return default;
}, 1, "", true));
return default;
}, 1, "setLook", true), Fn((V _arrowThis7022, int _argc7016, V _a7018, V _a7019, V _a7020, V _a7021, V[] _rest7017) => {
return ((V)(LOOK_79));
}, 0, "look", true), lineOf_84, HYAW_44, SOFT_45, DEFS_37, mount_98, STATES_41, REST_38, FIDGETS_99, FIDK_100, PRESS_101, REL_102, PRE_52, EZ_18, kv_19, r2_14, star4_36, clamp_13, SM_16, Fn((V _arrowThis7030, int _argc7023, V o_7029, V _a7026, V _a7027, V _a7028, V[] _rest7024) => {
return Object_assign(STATES_41, o_7029);
}, 1, "add", true), emit_54, Fn((V _arrowThis7038, int _argc7031, V I_7037, V _a7034, V _a7035, V _a7036, V[] _rest7032) => {
MC[] _mc7040 = _mc;
IC[] _ic7039 = _ic;
try {
Call(tick_62, V.Undef, I_7037, InvokeC(GV("performance", ref _ic7039[3317]), "now", ref _mc7040[781]), ((V)(0.016)));
} catch (System.Exception _ex7041) {
V e_7042 = default;
e_7042 = Caught(_ex7041);
if (!(Truthy(GetC(I_7037, "err", ref _ic7039[3318])))) {
SetC(I_7037, "err", ((V)(1D)), ref _ic7039[3319]);
InvokeC(GV("console", ref _ic7039[3320]), "error", ref _mc7040[782], ((V)("RiveRig")), e_7042);
}
}
return default;
}, 1, "tick1", true)), ref _ic6171[3322]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
