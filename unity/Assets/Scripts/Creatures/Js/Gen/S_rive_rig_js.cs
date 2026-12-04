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
        static double H2268(double a_2269, double b_2270, double t_2271) { return (a_2269 + ((b_2270 - a_2269) * t_2271)); }
        // hs (rive-rig.js:936), called directly
        static double H3665(double i_3638) { return ((((FdLibm.Sin(((i_3638 * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D); }
        // wrap (rive-rig.js:66), called directly
        static double H6480(double a_6461) { return FdLibm.Atan2(FdLibm.Sin(a_6461), FdLibm.Cos(a_6461)); }
        // clamp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_clamp(double p0, double p1, double p2) => H396(p0, p1, p2);
        // SM, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_SM(double p0) => H394(p0);
        // r2, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_r2(double p0) => H400(p0);
        // lerp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_lerp(double p0, double p1, double p2) => H2268(p0, p1, p2);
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
_ic = NewIC(3322);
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
IC[] _ic6170 = _ic;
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
InvokeC(GetC(R_945, "arms", ref _ic1027[995]), "forEach", ref _mc1258[142], Fn((V _arrowThis1696, int _argc1688, V a_1694, V i_1695, V _a1692, V _a1693, V[] _rest1689) => {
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
Call(set_1003, V.Undef, GetK(GetC(E_946, "armT", ref _ic1735[993]), i_1695), ((V)("opacity")), ((V)(H400(H394(((len_1719 - 7.5) / 5D))))));
SetK(GetC(I_941, "W", ref _ic1735[994]), ((V)((Truthy(Lf_1697) ? "pawL" : "pawR"))), Pw_1726);
return default;
}, 2, "", true));
}
{
V b_1765 = default;
double wa_1766 = 0;
double cu_1767 = 0;
double dnk_1768 = 0;
V T3_1769 = default;
V sp3_1770 = default;
double tw_1771 = 0;
b_1765 = GetI(GetC(R_945, "tail", ref _ic1027[996]), 0);
wa_1766 = (ToNum(GetC(P_942, "wag", ref _ic1027[997])) * D2R_11);
cu_1767 = ((ToNum(GetC(P_942, "curl", ref _ic1027[998])) * 40D) * D2R_11);
dnk_1768 = ((SEqS(GetC(I_941, "key", ref _ic1027[1000]), "mittens") || SEqS(GetC(I_941, "key", ref _ic1027[1001]), "duchess")) ? (H396((ToNum((GetC(P_942, "wd", ref _ic1027[999]) is var _t1772 && Truthy(_t1772) ? _t1772 : ((V)(0D)))) * 1.6), 0D, 1D) * 1.4) : 0D);
T3_1769 = (!(!(Truthy(GetC(D_944, "tail3", ref _ic1027[1002])))) ? V.True : V.False);
sp3_1770 = InvokeC(GetC(R_945, "tail", ref _ic1027[1004]), "map", ref _mc1258[143], FnTup((V _arrowThis1788, int _argc1773, V _a1775, V _a1776, V _a1777, V _a1778, V[] _rest1774) => {
IC[] _ic1802 = _ic;
double th_1789 = 0;
double c_1790 = 0;
double sn_1791 = 0;
double vx_1792 = 0;
double vy_1793 = 0;
double X_1794 = 0;
V Y_1795 = default;
V Z_1796 = default;
V x_1781 = default;
V y_1783 = default;
V s_1785 = default;
V z_1787 = default;
{ V _t1779 = ListOf(_a1775);
{ V _t1780 = GetIdx(_t1779, 0D);
x_1781 = _t1780; }
{ V _t1782 = GetIdx(_t1779, 1D);
y_1783 = _t1782; }
{ V _t1784 = GetIdx(_t1779, 2D);
s_1785 = _t1784; }
{ V _t1786 = GetIdx(_t1779, 3D);
z_1787 = _t1786; }
}
th_1789 = ((((Truthy(T3_1769) ? (wa_1766 * 0.3) : wa_1766) * Pow(ToNum(s_1785), 1.2)) - (cu_1767 * Pow(ToNum(s_1785), 1.6))) + (dnk_1768 * Pow(ToNum(s_1785), 1.1)));
c_1790 = FdLibm.Cos(th_1789);
sn_1791 = FdLibm.Sin(th_1789);
vx_1792 = (ToNum(x_1781) - ToNum(GetI(b_1765, 0)));
vy_1793 = (ToNum(y_1783) - ToNum(GetI(b_1765, 1)));
X_1794 = (ToNum(Add(GetI(b_1765, 0), ((V)((vx_1792 * c_1790))))) - (vy_1793 * sn_1791));
Y_1795 = Add(Add(GetI(b_1765, 1), ((V)((vx_1792 * sn_1791)))), ((V)((vy_1793 * c_1790))));
Z_1796 = z_1787;
if (Truthy(T3_1769)) {
double ty_1797 = 0;
double cw_1798 = 0;
double sw_1799 = 0;
double ux_1800 = 0;
double uz_1801 = 0;
ty_1797 = ((wa_1766 * ToNum((GetC(D_944, "tailWag", ref _ic1802[1003]) is var _t1803 && Truthy(_t1803) ? _t1803 : ((V)(1.3))))) * Pow(ToNum(s_1785), 1.1));
cw_1798 = FdLibm.Cos(ty_1797);
sw_1799 = FdLibm.Sin(ty_1797);
ux_1800 = (X_1794 - ToNum(GetI(b_1765, 0)));
uz_1801 = (ToNum(Z_1796) - ToNum(GetI(b_1765, 3)));
X_1794 = (ToNum(Add(GetI(b_1765, 0), ((V)((ux_1800 * cw_1798))))) - (uz_1801 * sw_1799));
Z_1796 = Add(Add(GetI(b_1765, 3), ((V)((ux_1800 * sw_1799)))), ((V)((uz_1801 * cw_1798))));
}
return CallT(byw_1001, V.Undef, ((V)(X_1794)), Y_1795, Z_1796);
return default;
}, 1, "", true));
tw_1771 = (ToNum((GetC(D_944, "tailK", ref _ic1027[1005]) is var _t1804 && Truthy(_t1804) ? _t1804 : ((V)(7D)))) * System.Math.Sqrt(((1D + (sq_975 * 0.5)) * sy_976)));
Call(set_1003, V.Undef, GetC(E_946, "tail", ref _ic1027[1006]), ((V)("d")), Call(smoothD_28, V.Undef, sp3_1770));
Call(set_1003, V.Undef, GetC(E_946, "tail", ref _ic1027[1007]), ((V)("stroke-width")), ((V)(H400(((tw_1771 * ToNum((GetC(D_944, "tailW", ref _ic1027[1008]) is var _t1805 && Truthy(_t1805) ? _t1805 : ((V)(7D))))) / 7D)))));
Call(set_1003, V.Undef, GetC(E_946, "tailH", ref _ic1027[1009]), ((V)("d")), Call(smoothD_28, V.Undef, InvokeC(InvokeC(sp3_1770, "slice", ref _mc1258[144], ((V)(0D)), ((V)((-1D)))), "map", ref _mc1258[145], FnTup((V _arrowThis1813, int _argc1806, V p_1812, V _a1809, V _a1810, V _a1811, V[] _rest1807) => {
return new Tup(((V)((ToNum(GetI(p_1812, 0)) - (tw_1771 * 0.16)))), ((V)((ToNum(GetI(p_1812, 1)) - (tw_1771 * 0.18)))));
}, 1, "", true))));
Call(set_1003, V.Undef, GetC(E_946, "tailH", ref _ic1027[1010]), ((V)("stroke-width")), ((V)(H400((((tw_1771 * ToNum((GetC(D_944, "tailW", ref _ic1027[1011]) is var _t1814 && Truthy(_t1814) ? _t1814 : ((V)(7D))))) / 7D) * ToNum((GetC(D_944, "tailHLW", ref _ic1027[1012]) is var _t1815 && Truthy(_t1815) ? _t1815 : ((V)(0.3)))))))));
if (Truthy(GetC(E_946, "tailF", ref _ic1027[1013]))) {
V wb_1816 = default;
V wt_1817 = default;
V n_1818 = default;
V hwAt_1819 = default;
V NR_1820 = default;
double dn_1821 = 0;
V L_1822 = default;
V Rr_1823 = default;
V tp_1824 = default;
V tq_1825 = default;
double ux_1826 = 0;
double uy_1827 = 0;
V ul_1828 = default;
V hT_1829 = default;
V cap_1830 = default;
V s0_1831 = default;
V s1_1832 = default;
double vx0_1833 = 0;
double vy0_1834 = 0;
V vl0_1835 = default;
V h0_1836 = default;
double nx0_1837 = 0;
double ny0_1838 = 0;
V @base_1839 = default;
V fd_1840 = default;
V mid_1841 = default;
V Rx_1842 = default;
{ V _t1843 = GetC(D_944, "tailTaper", ref _ic1027[1014]);
{ V _t1844 = ListOf(_t1843);
{ V _t1845 = GetIdx(_t1844, 0D);
wb_1816 = _t1845; }
{ V _t1846 = GetIdx(_t1844, 1D);
wt_1817 = _t1846; }
} }
n_1818 = GetLen(sp3_1770);
hwAt_1819 = Fn((V _arrowThis1854, int _argc1847, V i_1853, V _a1850, V _a1851, V _a1852, V[] _rest1848) => {
return ((V)(((tw_1771 * ToNum(Add(wb_1816, ((V)(((ToNum(wt_1817) - ToNum(wb_1816)) * Pow((ToNum(i_1853) / (ToNum(n_1818) - 1D)), 0.85))))))) * (1D + (0.14 * (1D - H394(((ToNum(i_1853) / (ToNum(n_1818) - 1D)) / 0.3))))))));
}, 1, "", true);
NR_1820 = InvokeC(sp3_1770, "map", ref _mc1258[146], FnTup((V _arrowThis1863, int _argc1855, V p_1861, V i_1862, V _a1859, V _a1860, V[] _rest1856) => {
V a_1864 = default;
V b_1865 = default;
double dx_1866 = 0;
double dy_1867 = 0;
V l_1868 = default;
a_1864 = GetIdx(sp3_1770, Max(0D, (ToNum(i_1862) - 1D)));
b_1865 = GetIdx(sp3_1770, Min((ToNum(n_1818) - 1D), ToNum(Add(i_1862, ((V)(1D))))));
dx_1866 = (ToNum(GetI(b_1865, 0)) - ToNum(GetI(a_1864, 0)));
dy_1867 = (ToNum(GetI(b_1865, 1)) - ToNum(GetI(a_1864, 1)));
l_1868 = (((V)(Hypot(dx_1866, dy_1867))) is var _t1869 && Truthy(_t1869) ? _t1869 : ((V)(1D)));
return new Tup(((V)(((-dy_1867) / ToNum(l_1868)))), ((V)((dx_1866 / ToNum(l_1868)))));
return default;
}, 2, "", true));
dn_1821 = (GeN(InvokeC(NR_1820, "reduce", ref _mc1258[147], Fn((V _arrowThis1878, int _argc1870, V q_1876, V v_1877, V _a1874, V _a1875, V[] _rest1871) => {
return Add(q_1876, GetI(v_1877, 1));
}, 2, "", true), ((V)(0D))), 0D) ? 1D : (-1D));
L_1822 = InvokeC(sp3_1770, "map", ref _mc1258[148], FnTup((V _arrowThis1887, int _argc1879, V p_1885, V i_1886, V _a1883, V _a1884, V[] _rest1880) => {
return new Tup(((V)((ToNum(GetI(p_1885, 0)) - ((ToNum(GetI(GetK(NR_1820, i_1886), 0)) * ToNum(Call(hwAt_1819, V.Undef, i_1886))) * dn_1821)))), ((V)((ToNum(GetI(p_1885, 1)) - ((ToNum(GetI(GetK(NR_1820, i_1886), 1)) * ToNum(Call(hwAt_1819, V.Undef, i_1886))) * dn_1821)))));
}, 2, "", true));
Rr_1823 = InvokeC(sp3_1770, "map", ref _mc1258[149], FnTup((V _arrowThis1896, int _argc1888, V p_1894, V i_1895, V _a1892, V _a1893, V[] _rest1889) => {
return new Tup(Add(GetI(p_1894, 0), ((V)(((ToNum(GetI(GetK(NR_1820, i_1895), 0)) * ToNum(Call(hwAt_1819, V.Undef, i_1895))) * dn_1821)))), Add(GetI(p_1894, 1), ((V)(((ToNum(GetI(GetK(NR_1820, i_1895), 1)) * ToNum(Call(hwAt_1819, V.Undef, i_1895))) * dn_1821)))));
}, 2, "", true));
tp_1824 = GetIdx(sp3_1770, (ToNum(n_1818) - 1D));
tq_1825 = GetIdx(sp3_1770, (ToNum(n_1818) - 2D));
ux_1826 = (ToNum(GetI(tp_1824, 0)) - ToNum(GetI(tq_1825, 0)));
uy_1827 = (ToNum(GetI(tp_1824, 1)) - ToNum(GetI(tq_1825, 1)));
ul_1828 = (((V)(Hypot(ux_1826, uy_1827))) is var _t1897 && Truthy(_t1897) ? _t1897 : ((V)(1D)));
hT_1829 = Call(hwAt_1819, V.Undef, ((V)((ToNum(n_1818) - 1D))));
cap_1830 = InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "map", ref _mc1258[150], FnTup((V _arrowThis1905, int _argc1898, V f_1904, V _a1901, V _a1902, V _a1903, V[] _rest1899) => {
double t_1906 = 0;
double nx_1907 = 0;
double ny_1908 = 0;
t_1906 = (ToNum(f_1904) * System.Math.PI);
nx_1907 = (ToNum(GetI(GetIdx(NR_1820, (ToNum(n_1818) - 1D)), 0)) * dn_1821);
ny_1908 = (ToNum(GetI(GetIdx(NR_1820, (ToNum(n_1818) - 1D)), 1)) * dn_1821);
return new Tup(Add(GetI(tp_1824, 0), ((V)(((((ux_1826 / ToNum(ul_1828)) * FdLibm.Sin(t_1906)) - (nx_1907 * FdLibm.Cos(t_1906))) * ToNum(hT_1829))))), Add(GetI(tp_1824, 1), ((V)(((((uy_1827 / ToNum(ul_1828)) * FdLibm.Sin(t_1906)) - (ny_1908 * FdLibm.Cos(t_1906))) * ToNum(hT_1829))))));
return default;
}, 1, "", true));
s0_1831 = GetI(sp3_1770, 0);
s1_1832 = GetI(sp3_1770, 2);
vx0_1833 = (ToNum(GetI(s1_1832, 0)) - ToNum(GetI(s0_1831, 0)));
vy0_1834 = (ToNum(GetI(s1_1832, 1)) - ToNum(GetI(s0_1831, 1)));
vl0_1835 = (((V)(Hypot(vx0_1833, vy0_1834))) is var _t1909 && Truthy(_t1909) ? _t1909 : ((V)(1D)));
h0_1836 = Call(hwAt_1819, V.Undef, ((V)(0D)));
nx0_1837 = (ToNum(GetI(GetI(NR_1820, 0), 0)) * dn_1821);
ny0_1838 = (ToNum(GetI(GetI(NR_1820, 0), 1)) * dn_1821);
@base_1839 = InvokeC(Arr(((V)(0.2)), ((V)(0.4)), ((V)(0.6)), ((V)(0.8))), "map", ref _mc1258[151], FnTup((V _arrowThis1917, int _argc1910, V f_1916, V _a1913, V _a1914, V _a1915, V[] _rest1911) => {
double t_1918 = 0;
t_1918 = (ToNum(f_1916) * System.Math.PI);
return new Tup(Add(GetI(s0_1831, 0), ((V)((((nx0_1837 * FdLibm.Cos(t_1918)) - (((vx0_1833 / ToNum(vl0_1835)) * FdLibm.Sin(t_1918)) * 0.55)) * ToNum(h0_1836))))), Add(GetI(s0_1831, 1), ((V)((((ny0_1838 * FdLibm.Cos(t_1918)) - (((vy0_1834 / ToNum(vl0_1835)) * FdLibm.Sin(t_1918)) * 0.55)) * ToNum(h0_1836))))));
return default;
}, 1, "", true));
fd_1840 = Call(closedD_31, V.Undef, InvokeC(L_1822, "concat", ref _mc1258[154], cap_1830, InvokeC(InvokeC(Rr_1823, "slice", ref _mc1258[152]), "reverse", ref _mc1258[153]), @base_1839));
Call(set_1003, V.Undef, GetC(E_946, "tailF", ref _ic1027[1015]), ((V)("d")), fd_1840);
Call(set_1003, V.Undef, GetC(E_946, "tailSC", ref _ic1027[1016]), ((V)("d")), fd_1840);
mid_1841 = InvokeC(sp3_1770, "map", ref _mc1258[155], FnTup((V _arrowThis1927, int _argc1919, V p_1925, V i_1926, V _a1923, V _a1924, V[] _rest1920) => {
return new Tup(Add(GetI(p_1925, 0), ((V)((((ToNum(GetI(GetK(NR_1820, i_1926), 0)) * ToNum(Call(hwAt_1819, V.Undef, i_1926))) * dn_1821) * 0.25)))), Add(GetI(p_1925, 1), ((V)((((ToNum(GetI(GetK(NR_1820, i_1926), 1)) * ToNum(Call(hwAt_1819, V.Undef, i_1926))) * dn_1821) * 0.25)))));
}, 2, "", true));
Rx_1842 = InvokeC(sp3_1770, "map", ref _mc1258[156], FnTup((V _arrowThis1936, int _argc1928, V p_1934, V i_1935, V _a1932, V _a1933, V[] _rest1929) => {
return new Tup(Add(GetI(p_1934, 0), ((V)((((ToNum(GetI(GetK(NR_1820, i_1935), 0)) * ToNum(Call(hwAt_1819, V.Undef, i_1935))) * dn_1821) * 1.5)))), Add(GetI(p_1934, 1), ((V)((((ToNum(GetI(GetK(NR_1820, i_1935), 1)) * ToNum(Call(hwAt_1819, V.Undef, i_1935))) * dn_1821) * 1.5)))));
}, 2, "", true));
Call(set_1003, V.Undef, GetC(E_946, "tailS", ref _ic1027[1017]), ((V)("d")), Call(closedD_31, V.Undef, InvokeC(InvokeC(mid_1841, "slice", ref _mc1258[159], ((V)(1D)), ((V)((ToNum(n_1818) - 1D)))), "concat", ref _mc1258[160], InvokeC(InvokeC(Rx_1842, "slice", ref _mc1258[157], ((V)(1D)), ((V)((ToNum(n_1818) - 1D)))), "reverse", ref _mc1258[158]))));
InvokeC(InvokeC(Arr(GetC(E_946, "tail", ref _ic1027[1021]), GetC(E_946, "tailH", ref _ic1027[1022])), "concat", ref _mc1258[161], GetC(E_946, "tailT", ref _ic1027[1020])), "forEach", ref _mc1258[162], Fn((V _arrowThis1944, int _argc1937, V e_1943, V _a1940, V _a1941, V _a1942, V[] _rest1938) => {
IC[] _ic1945 = _ic;
return SetC(GetC(e_1943, "style", ref _ic1945[1018]), "display", ((V)("none")), ref _ic1945[1019]);
}, 1, "", true));
}
if (Truthy(GetC(E_946, "tailT", ref _ic1027[1023]))) {
V r0_1946 = default;
V r1_1947 = default;
double dx_1948 = 0;
double dy_1949 = 0;
V dl_1950 = default;
InvokeC(Arr(Arr(((V)(1.55)), ((V)(6D))), Arr(((V)(1.25)), ((V)(10D)))), "forEach", ref _mc1258[164], Fn((V _arrowThis1963, int _argc1951, V _a1953, V i_1957, V _a1955, V _a1956, V[] _rest1952) => {
MC[] _mc1965 = _mc;
IC[] _ic1964 = _ic;
V k_1960 = default;
V n_1962 = default;
{ V _t1958 = ListOf(_a1953);
{ V _t1959 = GetIdx(_t1958, 0D);
k_1960 = _t1959; }
{ V _t1961 = GetIdx(_t1958, 1D);
n_1962 = _t1961; }
}
Call(set_1003, V.Undef, GetK(GetC(E_946, "tailT", ref _ic1964[1024]), i_1957), ((V)("d")), Call(smoothD_28, V.Undef, InvokeC(sp3_1770, "slice", ref _mc1965[163], ((V)(0D)), n_1962)));
Call(set_1003, V.Undef, GetK(GetC(E_946, "tailT", ref _ic1964[1025]), i_1957), ((V)("stroke-width")), ((V)(H400((tw_1771 * ToNum(k_1960))))));
return default;
}, 2, "", true));
r0_1946 = GetI(sp3_1770, 0);
r1_1947 = GetI(sp3_1770, 2);
dx_1948 = (ToNum(GetI(r1_1947, 0)) - ToNum(GetI(r0_1946, 0)));
dy_1949 = (ToNum(GetI(r1_1947, 1)) - ToNum(GetI(r0_1946, 1)));
dl_1950 = (((V)(Hypot(dx_1948, dy_1949))) is var _t1966 && Truthy(_t1966) ? _t1966 : ((V)(1D)));
Call(set_1003, V.Undef, GetC(E_946, "tailB", ref _ic1027[1026]), ((V)("cx")), ((V)(H400(ToNum(Add(GetI(r0_1946, 0), ((V)((((dx_1948 / ToNum(dl_1950)) * tw_1771) * 0.3)))))))));
Call(set_1003, V.Undef, GetC(E_946, "tailB", ref _ic1027[1027]), ((V)("cy")), ((V)(H400(ToNum(Add(GetI(r0_1946, 1), ((V)((((dy_1949 / ToNum(dl_1950)) * tw_1771) * 0.3)))))))));
Call(set_1003, V.Undef, GetC(E_946, "tailB", ref _ic1027[1028]), ((V)("rx")), ((V)(H400((tw_1771 * 1.12)))));
Call(set_1003, V.Undef, GetC(E_946, "tailB", ref _ic1027[1029]), ((V)("ry")), ((V)(H400((tw_1771 * 0.95)))));
Call(set_1003, V.Undef, GetC(E_946, "tailB", ref _ic1027[1030]), ((V)("opacity")), ((V)(H400(H394((((-0.15) - cyb_964) / 0.5))))));
}
if (Truthy(GetC(D_944, "tail", ref _ic1027[1031]))) {
SetC(keys_1009, "tail", (Truthy(T3_1769) ? Call(bywZ_1002, V.Undef, ((V)(64D)), ((V)((-22D)))) : Call(bywZ_1002, V.Undef, ((V)(66D)), ((V)((-12D))))), ref _ic1027[1032]);
}
SetC(keys_1009, "collar", ((V)(1.5)), ref _ic1027[1033]);
if (Truthy(GetC(D_944, "mane", ref _ic1027[1034]))) {
SetC(keys_1009, "mane", ((V)((-30D))), ref _ic1027[1035]);
SetC(keys_1009, "maneF", ((V)(1.3)), ref _ic1027[1036]);
if (Truthy(GetC(E_946, "coat", ref _ic1027[1037]))) {
SetC(keys_1009, "coatB", ((V)(0.6)), ref _ic1027[1038]);
}
}
if (Truthy(GetC(D_944, "pup", ref _ic1027[1039]))) {
SetC(keys_1009, "pup", ((V)(12D)), ref _ic1027[1040]);
}
SetC(GetC(I_941, "W", ref _ic1027[1041]), "tail", GetIdx(sp3_1770, (ToNum(GetLen(sp3_1770)) - 1D)), ref _ic1027[1042]);
}
MZ_1010 = (GetC(D_944, "muzzle", ref _ic1027[1043]) is var _t1967 && Truthy(_t1967) ? _t1967 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D))));
Call(set_1003, V.Undef, GetC(E_946, "muzzle", ref _ic1027[1044]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "muzzle", ref _ic1027[1045]), face_991));
Call(set_1003, V.Undef, GetC(E_946, "muzzle", ref _ic1027[1046]), ((V)("opacity")), ((V)(H400(ToNum(Call(zc_995, V.Undef, GetI(MZ_1010, 0), GetI(MZ_1010, 1)))))));
if (Truthy(GetC(E_946, "tufts", ref _ic1027[1047]))) {
InvokeC(GetC(D_944, "tufts", ref _ic1027[1066]), "forEach", ref _mc1258[170], Fn((V _arrowThis1976, int _argc1968, V T_1974, V i_1975, V _a1972, V _a1973, V[] _rest1969) => {
MC[] _mc2026 = _mc;
IC[] _ic2006 = _ic;
V cx_1977 = default;
V cy_1978 = default;
double dx_1979 = 0;
double dy_1980 = 0;
double q_1981 = 0;
double z0_1982 = 0;
double th0_1983 = 0;
double thN_1984 = 0;
double th_1985 = 0;
double fxs_1986 = 0;
double lf_1987 = 0;
Tup C0_1988 = default;
double hr2_1989 = 0;
double c2_1990 = 0;
double s2_1991 = 0;
double ct_1992 = 0;
V el_1993 = default;
V eb_1994 = default;
V TM_1995 = default;
V td_1996 = default;
Tup Hc_1997 = default;
double dC_1998 = 0;
V tr_1999 = default;
double f_2000 = 0;
double rho_2001 = 0;
double Rg_2002 = 0;
double ky_2003 = 0;
double o1_2004 = 0;
{ V _t2005 = GetC(T_1974, "c", ref _ic2006[1048]);
{ V _t2007 = ListOf(_t2005);
{ V _t2008 = GetIdx(_t2007, 0D);
cx_1977 = _t2008; }
{ V _t2009 = GetIdx(_t2007, 1D);
cy_1978 = _t2009; }
} }
dx_1979 = (ToNum(cx_1977) - ToNum(HX_949));
dy_1980 = (ToNum(cy_1978) - ToNum(HY_950));
q_1981 = ((1D - ((dx_1979 / ToNum(SR_952)) * (dx_1979 / ToNum(SR_952)))) - ((dy_1980 / ToNum(SRY_954)) * (dy_1980 / ToNum(SRY_954))));
z0_1982 = (ToNum(SR_952) * System.Math.Sqrt(Max(0.02, q_1981)));
th0_1983 = FdLibm.Atan2(dx_1979, z0_1982);
thN_1984 = (th0_1983 * 0.55);
th_1985 = (th0_1983 + yh_959);
fxs_1986 = ((0.64 + (0.36 * H396(FdLibm.Cos((thN_1984 + yh_959)), 0D, 1D))) / (0.64 + (0.36 * FdLibm.Cos(thN_1984))));
lf_1987 = (1D + (ToNum((GetC(T_1974, "lift", ref _ic2006[1049]) is var _t2010 && Truthy(_t2010) ? _t2010 : ((V)(0D)))) / ToNum(SR_952)));
C0_1988 = ((lf_1987 > 1D) ? CallT(sph_989, V.Undef, Add(HX_949, ((V)((dx_1979 * lf_1987)))), Add(HY_950, ((V)((dy_1980 * lf_1987)))), ((V)((z0_1982 * lf_1987)))) : CallT(sph_989, V.Undef, cx_1977, cy_1978));
hr2_1989 = ((ToNum(GetC(P_942, "htilt", ref _ic2006[1050])) * D2R_11) * 0.6);
c2_1990 = FdLibm.Cos(hr2_1989);
s2_1991 = FdLibm.Sin(hr2_1989);
ct_1992 = FdLibm.Cos(th_1985);
el_1993 = GetK(GetC(E_946, "tufts", ref _ic2006[1051]), i_1975);
eb_1994 = GetK(GetC(E_946, "tuftsB", ref _ic2006[1052]), i_1975);
TM_1995 = FnTup((V _arrowThis2019, int _argc2011, V x_2017, V y_2018, V _a2015, V _a2016, V[] _rest2012) => {
double lx_2020 = 0;
double ly_2021 = 0;
lx_2020 = ((ToNum(x_2017) - ToNum(cx_1977)) * fxs_1986);
ly_2021 = (ToNum(y_2018) - ToNum(cy_1978));
return new Tup(((V)((ToNum(Add(C0_1988.Get(0), ((V)((lx_2020 * c2_1990))))) - (ly_2021 * s2_1991)))), Add(Add(C0_1988.Get(1), ((V)((lx_2020 * s2_1991)))), ((V)((ly_2021 * c2_1990)))));
return default;
}, 2, "", true);
td_1996 = Call(toD_27, V.Undef, GetK(GetC(R_945, "tufts", ref _ic2006[1053]), i_1975), TM_1995);
Call(set_1003, V.Undef, el_1993, ((V)("d")), td_1996);
Call(set_1003, V.Undef, eb_1994, ((V)("d")), td_1996);
SetK((GetC(I_941, "tuftMap", ref _ic2006[1054]) is var _t2022 && Truthy(_t2022) ? _t2022 : SetC(I_941, "tuftMap", Arr(), ref _ic2006[1055])), i_1975, TM_1995);
if (Truthy((GetC(E_946, "tuftsW", ref _ic2006[1056]) is var _t2023 && !Truthy(_t2023) ? _t2023 : GetK(GetC(E_946, "tuftsW", ref _ic2006[1057]), i_1975)))) {
V Wt_2024 = default;
Wt_2024 = GetC(T_1974, "white", ref _ic2006[1058]);
Call(set_1003, V.Undef, GetK(GetC(E_946, "tuftsW", ref _ic2006[1059]), i_1975), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, Add(cx_1977, GetI(Wt_2024, 0)), Add(cy_1978, GetI(Wt_2024, 1)), GetI(Wt_2024, 2), GetI(Wt_2024, 2), ((V)(0D)), ((V)(10D))), TM_1995));
}
Hc_1997 = CallT(headT_987, V.Undef, HX_949, HY_950);
dC_1998 = Hypot((ToNum(C0_1988.Get(0)) - ToNum(Hc_1997.Get(0))), (ToNum(C0_1988.Get(1)) - ToNum(Hc_1997.Get(1))));
tr_1999 = (GetC(T_1974, "r", ref _ic2006[1060]) is var _t2025 && Truthy(_t2025) ? _t2025 : ((V)(9.5)));
f_2000 = H394(((0.26 - ct_1992) / 0.52));
rho_2001 = ((dC_1998 - ToNum(tr_1999)) + ((f_2000 * 2D) * ToNum(tr_1999)));
Rg_2002 = 60D;
ky_2003 = (ToNum(SRY_954) / ToNum(SR_952));
Call(set_1003, V.Undef, GetC(el_1993, "_g", ref _ic2006[1061]), ((V)("cx")), ((V)(H400(ToNum(Hc_1997.Get(0))))));
Call(set_1003, V.Undef, GetC(el_1993, "_g", ref _ic2006[1062]), ((V)("cy")), ((V)(H400(ToNum(Hc_1997.Get(1))))));
Call(set_1003, V.Undef, GetC(el_1993, "_g", ref _ic2006[1063]), ((V)("gradientTransform")), ((V)(JsStrBuf.Begin().S("translate(").N(H400(ToNum(Hc_1997.Get(0)))).S(" ").N(H400(ToNum(Hc_1997.Get(1)))).S(") scale(1 ").V(InvokeC(((V)(ky_2003)), "toFixed", ref _mc2026[165], ((V)(4D)))).S(") translate(").N(H400((-ToNum(Hc_1997.Get(0))))).S(" ").N(H400((-ToNum(Hc_1997.Get(1))))).S(")").End())));
o1_2004 = ((f_2000 > 0.001) ? H396((rho_2001 / Rg_2002), 0D, 1D) : 0D);
InvokeC(GetI(GetC(el_1993, "_s", ref _ic2006[1064]), 0), "setAttribute", ref _mc2026[167], ((V)("offset")), InvokeC(((V)(o1_2004)), "toFixed", ref _mc2026[166], ((V)(4D))));
InvokeC(GetI(GetC(el_1993, "_s", ref _ic2006[1065]), 1), "setAttribute", ref _mc2026[169], ((V)("offset")), InvokeC(((V)(((f_2000 > 0.001) ? H396(((rho_2001 + 1.8) / Rg_2002), 0D, 1D) : 0D))), "toFixed", ref _mc2026[168], ((V)(4D))));
Call(set_1003, V.Undef, el_1993, ((V)("opacity")), ((V)(1D)));
Call(set_1003, V.Undef, eb_1994, ((V)("opacity")), ((V)(H400(H394(((ct_1992 + 0.95) / 0.25))))));
return default;
}, 2, "", true));
}
InvokeC((GetC(E_946, "fx", ref _ic1027[1081]) is var _t2043 && Truthy(_t2043) ? _t2043 : Arr()), "forEach", ref _mc1258[171], Fn((V _arrowThis2035, int _argc2027, V el_2033, V i_2034, V _a2031, V _a2032, V[] _rest2028) => {
IC[] _ic2038 = _ic;
V fe_2036 = default;
V big_2037 = default;
fe_2036 = GetK(GetC(D_944, "faceExtra", ref _ic2038[1067]), i_2034);
big_2037 = (GetC(R_945, "fxBig", ref _ic2038[1068]) is var _t2039 && !Truthy(_t2039) ? _t2039 : GetK(GetC(R_945, "fxBig", ref _ic2038[1069]), i_2034));
Call(set_1003, V.Undef, el_2033, ((V)("d")), Call(toD_27, V.Undef, GetK(GetC(R_945, "fx", ref _ic2038[1070]), i_2034), (Truthy(GetC(fe_2036, "gloss", ref _ic2038[1073])) ? headT_987 : (Truthy(GetC(fe_2036, "hug", ref _ic2038[1072])) ? hugF_1000 : (Truthy((big_2037 is var _t2040 && !Truthy(_t2040) ? _t2040 : (!(Truthy(GetC(fe_2036, "sph", ref _ic2038[1071]))) ? V.True : V.False))) ? wrapF_993 : face_991)))));
Call(set_1003, V.Undef, el_2033, ((V)("opacity")), ((V)(H400((ToNum((GetC(fe_2036, "op", ref _ic2038[1074]) is var _t2041 && Truthy(_t2041) ? _t2041 : ((V)(1D)))) * ToNum((Truthy(GetC(fe_2036, "gloss", ref _ic2038[1080])) ? ((V)(1D)) : (Truthy(GetC(fe_2036, "hug", ref _ic2038[1079])) ? Call(zc_995, V.Undef, HX_949, GetI(GetK(GetC(R_945, "fxC", ref _ic2038[1075]), i_2034), 1)) : (Truthy((big_2037 is var _t2042 && !Truthy(_t2042) ? _t2042 : (!(Truthy(GetC(fe_2036, "sph", ref _ic2038[1078]))) ? V.True : V.False))) ? ((V)(1D)) : Call(zc_995, V.Undef, GetI(GetK(GetC(R_945, "fxC", ref _ic2038[1076]), i_2034), 0), GetI(GetK(GetC(R_945, "fxC", ref _ic2038[1077]), i_2034), 1)))))))))));
return default;
}, 2, "", true));
Call(set_1003, V.Undef, GetC(E_946, "stripes", ref _ic1027[1082]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "stripes", ref _ic1027[1083]), face_991));
Call(set_1003, V.Undef, GetC(E_946, "stripes", ref _ic1027[1084]), ((V)("opacity")), ((V)(H400(ToNum(Call(zc_995, V.Undef, ((V)(50D)), ((V)(21D))))))));
Call(set_1003, V.Undef, GetC(E_946, "back", ref _ic1027[1085]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "back", ref _ic1027[1086]), FnTup((V _arrowThis2052, int _argc2044, V x_2050, V y_2051, V _a2048, V _a2049, V[] _rest2045) => {
return CallT(sph_989, V.Undef, x_2050, y_2051, ((V)("b")));
}, 2, "", true)));
Call(set_1003, V.Undef, GetC(E_946, "back", ref _ic1027[1087]), ((V)("opacity")), ((V)(H400(ToNum(Call(zc_995, V.Undef, (Truthy(GetC(D_944, "backAt", ref _ic1027[1089])) ? GetI(GetC(D_944, "backAt", ref _ic1027[1088]), 0) : ((V)(50D))), (Truthy(GetC(D_944, "backAt", ref _ic1027[1091])) ? GetI(GetC(D_944, "backAt", ref _ic1027[1090]), 1) : ((V)(23D))), ((V)("b"))))))));
if (Truthy(GetC(E_946, "snout", ref _ic1027[1092]))) {
V S0_2053 = default;
V la_2054 = default;
V lb_2055 = default;
V lc_2056 = default;
double dx_2057 = 0;
double dy_2058 = 0;
double q_2059 = 0;
V z0_2060 = default;
V pv_2061 = default;
V dep_2062 = default;
Tup C_2063 = default;
V ux_2064 = default;
V A_2065 = default;
double sv_2066 = 0;
double svv_2067 = 0;
V N0_2068 = default;
V nz_2069 = default;
double ny_2070 = 0;
Tup NC_2071 = default;
V na_2072 = default;
V nb_2073 = default;
V nc_2074 = default;
Tup HC_2075 = default;
S0_2053 = GetC(D_944, "snout", ref _ic1027[1093]);
{ V _t2076 = GetC(S0_2053, "r", ref _ic1027[1094]);
{ V _t2077 = ListOf(_t2076);
{ V _t2078 = GetIdx(_t2077, 0D);
la_2054 = _t2078; }
{ V _t2079 = GetIdx(_t2077, 1D);
lb_2055 = _t2079; }
{ V _t2080 = GetIdx(_t2077, 2D);
lc_2056 = _t2080; }
} }
dx_2057 = (ToNum(GetI(GetC(S0_2053, "c", ref _ic1027[1095]), 0)) - ToNum(HX_949));
dy_2058 = (ToNum(GetI(GetC(S0_2053, "c", ref _ic1027[1096]), 1)) - ToNum(HY_950));
q_2059 = ((1D - Pow((dx_2057 / ToNum(SR_952)), 2D)) - Pow((dy_2058 / ToNum(SRY_954)), 2D));
z0_2060 = Add(((V)(((q_2059 > 0D) ? (ToNum(SR_952) * System.Math.Sqrt(q_2059)) : 0D))), (GetC(S0_2053, "out", ref _ic1027[1097]) is var _t2081 && Truthy(_t2081) ? _t2081 : ((V)(0D))));
pv_2061 = FnTup((V _arrowThis2091, int _argc2082, V x_2088, V y_2089, V z_2090, V _a2087, V[] _rest2083) => {
double z1_2092 = 0;
z1_2092 = (((-ToNum(x_2088)) * syh_967) + (ToNum(z_2090) * cyh_966));
return new Tup(((V)(((ToNum(x_2088) * cyh_966) + (ToNum(z_2090) * syh_967)))), ((V)(((ToNum(y_2089) * cp_968) - ((z1_2092 * sp_969) * KY_955)))));
return default;
}, 3, "", true);
dep_2062 = Fn((V _arrowThis2102, int _argc2093, V x_2099, V y_2100, V z_2101, V _a2098, V[] _rest2094) => {
double z1_2103 = 0;
z1_2103 = (((-ToNum(x_2099)) * syh_967) + (ToNum(z_2101) * cyh_966));
return ((V)((((ToNum(y_2100) * sp_969) / KY_955) + (z1_2103 * cp_968))));
return default;
}, 3, "", true);
C_2063 = CallT(pv_2061, V.Undef, ((V)(dx_2057)), ((V)(dy_2058)), z0_2060);
ux_2064 = (GetC(S0_2053, "tilt", ref _ic1027[1098]) is var _t2104 && Truthy(_t2104) ? _t2104 : ((V)(0D)));
A_2065 = Arr(Call(pv_2061, V.Undef, la_2054, ((V)(0D)), ((V)(0D))), Call(pv_2061, V.Undef, ((V)(0D)), lb_2055, ((V)(0D))), Call(pv_2061, V.Undef, ((V)(0D)), ((V)((ToNum(lb_2055) * ToNum(ux_2064)))), lc_2056));
sv_2066 = H394((ToNum(Add(Call(dep_2062, V.Undef, ((V)(dx_2057)), ((V)(dy_2058)), z0_2060), ((V)(5D)))) / 4.5));
svv_2067 = sv_2066;
if (Truthy(GetC(S0_2053, "occlude", ref _ic1027[1099]))) {
V bk_2105 = default;
bk_2105 = (LtN(Call(dep_2062, V.Undef, ((V)(dx_2057)), ((V)(dy_2058)), z0_2060), 0D) ? V.True : V.False);
svv_2067 = 1D;
if (!SEq(bk_2105, GetC(I_941, "snBk", ref _ic1027[1100]))) {
V els_2106 = default;
V hg_2107 = default;
SetC(I_941, "snBk", bk_2105, ref _ic1027[1101]);
els_2106 = InvokeC(Arr(GetC(E_946, "snoutJ", ref _ic1027[1103]), GetC(E_946, "snout", ref _ic1027[1104]), GetC(E_946, "snoutN", ref _ic1027[1105]), GetC(E_946, "snoutH", ref _ic1027[1106])), "filter", ref _mc1258[172], GV("Boolean", ref _ic1027[1102]));
hg_2107 = GetC(GetC(E_946, "skull", ref _ic1027[1107]), "parentNode", ref _ic1027[1108]);
if (Truthy((bk_2105 is var _t2108 && !Truthy(_t2108) ? _t2108 : (SEq(GetC(I_941, "snAnchor", ref _ic1027[1109]), V.Undef) ? V.True : V.False)))) {
SetC(I_941, "snAnchor", GetC(GetIdx(els_2106, (ToNum(GetLen(els_2106)) - 1D)), "nextSibling", ref _ic1027[1110]), ref _ic1027[1111]);
}
InvokeC(els_2106, "forEach", ref _mc1258[174], Fn((V _arrowThis2116, int _argc2109, V el_2115, V _a2112, V _a2113, V _a2114, V[] _rest2110) => {
MC[] _mc2119 = _mc;
IC[] _ic2117 = _ic;
return InvokeC(hg_2107, "insertBefore", ref _mc2119[173], el_2115, (Truthy(bk_2105) ? GetC(E_946, "skull", ref _ic2117[1112]) : (GetC(I_941, "snAnchor", ref _ic2117[1113]) is var _t2118 && Truthy(_t2118) ? _t2118 : V.Null)));
}, 1, "", true));
}
}
Call(set_1003, V.Undef, GetC(E_946, "snout", ref _ic1027[1114]), ((V)("d")), Call(toD_27, V.Undef, Call(ellAx1_33, V.Undef, Add(HX_949, C_2063.Get(0)), Add(HY_950, C_2063.Get(1)), A_2065), headT_987));
Call(set_1003, V.Undef, GetC(E_946, "snout", ref _ic1027[1115]), ((V)("opacity")), ((V)(H400(svv_2067))));
if (Truthy(GetC(E_946, "snoutJ", ref _ic1027[1116]))) {
V J_2120 = default;
V ja_2121 = default;
V jb_2122 = default;
V jc_2123 = default;
double op_2124 = 0;
Tup JC_2125 = default;
V jt_2126 = default;
J_2120 = GetC(S0_2053, "jaw", ref _ic1027[1117]);
{ V _t2127 = GetC(J_2120, "r", ref _ic1027[1118]);
{ V _t2128 = ListOf(_t2127);
{ V _t2129 = GetIdx(_t2128, 0D);
ja_2121 = _t2129; }
{ V _t2130 = GetIdx(_t2128, 1D);
jb_2122 = _t2130; }
{ V _t2131 = GetIdx(_t2128, 2D);
jc_2123 = _t2131; }
} }
op_2124 = H396(ToNum(GetC(P_942, "open", ref _ic1027[1119])), 0D, 1D);
JC_2125 = CallT(pv_2061, V.Undef, ((V)(dx_2057)), ((V)(((dy_2058 + (ToNum(lb_2055) * 0.62)) + (op_2124 * ToNum((GetC(J_2120, "drop", ref _ic1027[1120]) is var _t2132 && Truthy(_t2132) ? _t2132 : ((V)(2.2)))))))), ((V)(((ToNum(z0_2060) - (ToNum(lc_2056) * 0.08)) - (op_2124 * 0.6)))));
jt_2126 = Add((GetC(J_2120, "tilt", ref _ic1027[1121]) is var _t2133 && Truthy(_t2133) ? _t2133 : ((V)(0D))), ((V)((op_2124 * ToNum((GetC(J_2120, "tiltOpen", ref _ic1027[1122]) is var _t2134 && Truthy(_t2134) ? _t2134 : ((V)(0.5))))))));
Call(set_1003, V.Undef, GetC(E_946, "snoutJ", ref _ic1027[1123]), ((V)("d")), Call(toD_27, V.Undef, Call(ellAx1_33, V.Undef, Add(HX_949, JC_2125.Get(0)), Add(HY_950, JC_2125.Get(1)), Arr(Call(pv_2061, V.Undef, ja_2121, ((V)(0D)), ((V)(0D))), Call(pv_2061, V.Undef, ((V)(0D)), jb_2122, ((V)(0D))), Call(pv_2061, V.Undef, ((V)(0D)), ((V)((ToNum(jc_2123) * ToNum(jt_2126)))), jc_2123))), headT_987));
Call(set_1003, V.Undef, GetC(E_946, "snoutJ", ref _ic1027[1124]), ((V)("opacity")), ((V)(H400(svv_2067))));
}
N0_2068 = (GetC(S0_2053, "nose", ref _ic1027[1125]) is var _t2135 && Truthy(_t2135) ? _t2135 : Lit(ref _sh[17], _ln[17], Arr(((V)(2.5)), ((V)(2D)), ((V)(1.6)))));
nz_2069 = Add(z0_2060, ((V)((ToNum(lc_2056) * 0.9))));
ny_2070 = ((dy_2058 + ((ToNum(lb_2055) * ToNum(ux_2064)) * 0.9)) - (ToNum(lb_2055) * 0.12));
NC_2071 = CallT(pv_2061, V.Undef, ((V)(dx_2057)), ((V)(ny_2070)), nz_2069);
{ V _t2136 = GetC(N0_2068, "r", ref _ic1027[1126]);
{ V _t2137 = ListOf(_t2136);
{ V _t2138 = GetIdx(_t2137, 0D);
na_2072 = _t2138; }
{ V _t2139 = GetIdx(_t2137, 1D);
nb_2073 = _t2139; }
{ V _t2140 = GetIdx(_t2137, 2D);
nc_2074 = _t2140; }
} }
Call(set_1003, V.Undef, GetC(E_946, "snoutN", ref _ic1027[1127]), ((V)("d")), Call(toD_27, V.Undef, Call(ellAx1_33, V.Undef, Add(HX_949, NC_2071.Get(0)), Add(HY_950, NC_2071.Get(1)), Arr(Call(pv_2061, V.Undef, na_2072, ((V)(0D)), ((V)(0D))), Call(pv_2061, V.Undef, ((V)(0D)), nb_2073, ((V)(0D))), Call(pv_2061, V.Undef, ((V)(0D)), ((V)(0D)), nc_2074))), headT_987));
Call(set_1003, V.Undef, GetC(E_946, "snoutN", ref _ic1027[1128]), ((V)("opacity")), ((V)(H400(svv_2067))));
HC_2075 = CallT(pv_2061, V.Undef, ((V)((dx_2057 - (ToNum(na_2072) * 0.35)))), ((V)((ny_2070 - (ToNum(nb_2073) * 0.4)))), Add(nz_2069, ((V)((ToNum(nc_2074) * 0.6)))));
Call(set_1003, V.Undef, GetC(E_946, "snoutH", ref _ic1027[1129]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, Add(HX_949, HC_2075.Get(0)), Add(HY_950, HC_2075.Get(1)), ((V)((ToNum(na_2072) * 0.32))), ((V)((ToNum(nb_2073) * 0.26))), ((V)(0D)), ((V)(6D))), headT_987));
Call(set_1003, V.Undef, GetC(E_946, "snoutH", ref _ic1027[1130]), ((V)("opacity")), ((V)(H400((Truthy(GetC(S0_2053, "occlude", ref _ic1027[1132])) ? (Truthy(GetC(I_941, "snBk", ref _ic1027[1131])) ? 0D : (0.75 * H394((ToNum(Add(Call(dep_2062, V.Undef, ((V)(dx_2057)), ((V)(dy_2058)), z0_2060), ((V)(2D)))) / 4D)))) : (sv_2066 * 0.75))))));
SetC(GetC(I_941, "W", ref _ic1027[1133]), "nose", Call(headT_987, V.Undef, Add(HX_949, NC_2071.Get(0)), Add(HY_950, NC_2071.Get(1))), ref _ic1027[1134]);
}
NS0_1011 = (GetC(D_944, "nose", ref _ic1027[1135]) is var _t2141 && Truthy(_t2141) ? _t2141 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))));
Call(set_1003, V.Undef, GetC(E_946, "nose", ref _ic1027[1136]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "nose", ref _ic1027[1137]), face_991));
Call(set_1003, V.Undef, GetC(E_946, "nose", ref _ic1027[1138]), ((V)("opacity")), ((V)(H400(ToNum(Call(zc_995, V.Undef, GetI(NS0_1011, 0), GetI(NS0_1011, 1)))))));
if (Truthy(GetC(E_946, "noseHL", ref _ic1027[1139]))) {
Call(set_1003, V.Undef, GetC(E_946, "noseHL", ref _ic1027[1140]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "noseHL", ref _ic1027[1141]), face_991));
Call(set_1003, V.Undef, GetC(E_946, "noseHL", ref _ic1027[1142]), ((V)("opacity")), ((V)(H400((0.7 * ToNum(Call(zc_995, V.Undef, GetI(NS0_1011, 0), GetI(NS0_1011, 1))))))));
}
sm_1012 = H396(ToNum(GetC(P_942, "smile", ref _ic1027[1143])), 0D, 1D);
decal_1013 = Fn((V _arrowThis2151, int _argc2142, V F_2148, V cx_2149, V cy_2150, V _a2147, V[] _rest2143) => {
double e_2152 = 0;
double k_2153 = 0;
Tup C_2154 = default;
Tup a_2155 = default;
Tup b_2156 = default;
Tup c_2157 = default;
Tup d_2158 = default;
Tup h1_2159 = default;
Tup h2_2160 = default;
Tup h3_2161 = default;
Tup h4_2162 = default;
V mul_2163 = default;
V J_2164 = default;
V Hm_2165 = default;
V dt_2166 = default;
Tup m_2167 = default;
double e1_2168 = 0;
double f1_2169 = 0;
double g1_2170 = 0;
double k1_2171 = 0;
double q1_2172 = 0;
double q2_2173 = 0;
double a1_2174 = 0;
double a2_2175 = 0;
double th_2176 = 0;
double ph2_2177 = 0;
double s1_2178 = 0;
double s2_2179 = 0;
double cf_2180 = 0;
double sf_2181 = 0;
double ct_2182 = 0;
double st_2183 = 0;
Tup M_2184 = default;
e_2152 = 0.5;
k_2153 = (1D / (2D * e_2152));
C_2154 = CallT(F_2148, V.Undef, cx_2149, cy_2150);
a_2155 = CallT(F_2148, V.Undef, Add(cx_2149, ((V)(e_2152))), cy_2150);
b_2156 = CallT(F_2148, V.Undef, ((V)((ToNum(cx_2149) - e_2152))), cy_2150);
c_2157 = CallT(F_2148, V.Undef, cx_2149, Add(cy_2150, ((V)(e_2152))));
d_2158 = CallT(F_2148, V.Undef, cx_2149, ((V)((ToNum(cy_2150) - e_2152))));
h1_2159 = CallT(headT_987, V.Undef, Add(cx_2149, ((V)(e_2152))), cy_2150);
h2_2160 = CallT(headT_987, V.Undef, ((V)((ToNum(cx_2149) - e_2152))), cy_2150);
h3_2161 = CallT(headT_987, V.Undef, cx_2149, Add(cy_2150, ((V)(e_2152))));
h4_2162 = CallT(headT_987, V.Undef, cx_2149, ((V)((ToNum(cy_2150) - e_2152))));
mul_2163 = Fn((V _arrowThis2193, int _argc2185, V A_2191, V B_2192, V _a2189, V _a2190, V[] _rest2186) => {
return Arr(((V)(((ToNum(GetI(A_2191, 0)) * ToNum(GetI(B_2192, 0))) + (ToNum(GetI(A_2191, 1)) * ToNum(GetI(B_2192, 2)))))), ((V)(((ToNum(GetI(A_2191, 0)) * ToNum(GetI(B_2192, 1))) + (ToNum(GetI(A_2191, 1)) * ToNum(GetI(B_2192, 3)))))), ((V)(((ToNum(GetI(A_2191, 2)) * ToNum(GetI(B_2192, 0))) + (ToNum(GetI(A_2191, 3)) * ToNum(GetI(B_2192, 2)))))), ((V)(((ToNum(GetI(A_2191, 2)) * ToNum(GetI(B_2192, 1))) + (ToNum(GetI(A_2191, 3)) * ToNum(GetI(B_2192, 3)))))));
}, 2, "", true);
J_2164 = Arr(((V)(((ToNum(a_2155.Get(0)) - ToNum(b_2156.Get(0))) * k_2153))), ((V)(((ToNum(c_2157.Get(0)) - ToNum(d_2158.Get(0))) * k_2153))), ((V)(((ToNum(a_2155.Get(1)) - ToNum(b_2156.Get(1))) * k_2153))), ((V)(((ToNum(c_2157.Get(1)) - ToNum(d_2158.Get(1))) * k_2153))));
Hm_2165 = Arr(((V)(((ToNum(h1_2159.Get(0)) - ToNum(h2_2160.Get(0))) * k_2153))), ((V)(((ToNum(h3_2161.Get(0)) - ToNum(h4_2162.Get(0))) * k_2153))), ((V)(((ToNum(h1_2159.Get(1)) - ToNum(h2_2160.Get(1))) * k_2153))), ((V)(((ToNum(h3_2161.Get(1)) - ToNum(h4_2162.Get(1))) * k_2153))));
dt_2166 = (((V)(((ToNum(GetI(Hm_2165, 0)) * ToNum(GetI(Hm_2165, 3))) - (ToNum(GetI(Hm_2165, 1)) * ToNum(GetI(Hm_2165, 2)))))) is var _t2194 && Truthy(_t2194) ? _t2194 : ((V)(1D)));
m_2167 = CallT(mul_2163, V.Undef, Arr(((V)((ToNum(GetI(Hm_2165, 3)) / ToNum(dt_2166)))), ((V)(((-ToNum(GetI(Hm_2165, 1))) / ToNum(dt_2166)))), ((V)(((-ToNum(GetI(Hm_2165, 2))) / ToNum(dt_2166)))), ((V)((ToNum(GetI(Hm_2165, 0)) / ToNum(dt_2166))))), J_2164);
e1_2168 = (ToNum(Add(m_2167.Get(0), m_2167.Get(3))) / 2D);
f1_2169 = ((ToNum(m_2167.Get(0)) - ToNum(m_2167.Get(3))) / 2D);
g1_2170 = (ToNum(Add(m_2167.Get(2), m_2167.Get(1))) / 2D);
k1_2171 = ((ToNum(m_2167.Get(2)) - ToNum(m_2167.Get(1))) / 2D);
q1_2172 = Hypot(e1_2168, k1_2171);
q2_2173 = Hypot(f1_2169, g1_2170);
a1_2174 = FdLibm.Atan2(g1_2170, f1_2169);
a2_2175 = FdLibm.Atan2(k1_2171, e1_2168);
th_2176 = ((a2_2175 - a1_2174) / 2D);
ph2_2177 = ((a2_2175 + a1_2174) / 2D);
s1_2178 = Min((q1_2172 + q2_2173), 1D);
s2_2179 = (Sign((q1_2172 - q2_2173)) * Min(System.Math.Abs((q1_2172 - q2_2173)), 1D));
cf_2180 = FdLibm.Cos(ph2_2177);
sf_2181 = FdLibm.Sin(ph2_2177);
ct_2182 = FdLibm.Cos(th_2176);
st_2183 = FdLibm.Sin(th_2176);
M_2184 = CallT(mul_2163, V.Undef, Hm_2165, Call(mul_2163, V.Undef, Arr(((V)((cf_2180 * s1_2178))), ((V)(((-sf_2181) * s2_2179))), ((V)((sf_2181 * s1_2178))), ((V)((cf_2180 * s2_2179)))), Arr(((V)(ct_2182)), ((V)((-st_2183))), ((V)(st_2183)), ((V)(ct_2182)))));
return FnTup((V _arrowThis2203, int _argc2195, V x_2201, V y_2202, V _a2199, V _a2200, V[] _rest2196) => {
double u_2204 = 0;
double v_2205 = 0;
u_2204 = (ToNum(x_2201) - ToNum(cx_2149));
v_2205 = (ToNum(y_2202) - ToNum(cy_2150));
return new Tup(Add(Add(C_2154.Get(0), ((V)((ToNum(M_2184.Get(0)) * u_2204)))), ((V)((ToNum(M_2184.Get(1)) * v_2205)))), Add(Add(C_2154.Get(1), ((V)((ToNum(M_2184.Get(2)) * u_2204)))), ((V)((ToNum(M_2184.Get(3)) * v_2205)))));
return default;
}, 2, "", true);
return default;
}, 3, "", true);
CK_1014 = (GetC(D_944, "cheekR", ref _ic1027[1144]) is var _t2206 && Truthy(_t2206) ? _t2206 : Arr(((V)(4D)), ((V)(2.6))));
InvokeC((GetC(D_944, "cheeks", ref _ic1027[1150]) is var _t2223 && Truthy(_t2223) ? _t2223 : Arr(Arr(((V)(33D)), ((V)(56D))), Arr(((V)(67D)), ((V)(56D))))), "forEach", ref _mc1258[175], Fn((V _arrowThis2219, int _argc2207, V _a2209, V i_2213, V _a2211, V _a2212, V[] _rest2208) => {
IC[] _ic2222 = _ic;
double cy_2220 = 0;
double pk_2221 = 0;
V cx_2216 = default;
V cy0_2218 = default;
{ V _t2214 = ListOf(_a2209);
{ V _t2215 = GetIdx(_t2214, 0D);
cx_2216 = _t2215; }
{ V _t2217 = GetIdx(_t2214, 1D);
cy0_2218 = _t2217; }
}
cy_2220 = (ToNum(cy0_2218) - (sm_1012 * 0.6));
pk_2221 = (1D + (Max(0D, pf_1004) * 0.35));
Call(set_1003, V.Undef, GetK(GetC(E_946, "cheeks", ref _ic2222[1145]), i_2213), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, Add(cx_2216, ((V)((((Truthy(i_2213) ? 1D : (-1D)) * Max(0D, pf_1004)) * 1.2)))), ((V)(cy_2220)), ((V)(((ToNum(GetI(CK_1014, 0)) * (1D + (sm_1012 * 0.08))) * pk_2221))), ((V)((ToNum(GetI(CK_1014, 1)) * pk_2221))), ((V)(0D)), ((V)(8D))), (Truthy(GetC(D_944, "hugCheeks", ref _ic2222[1146])) ? Call(decal_1013, V.Undef, hugF_1000, cx_2216, ((V)(cy_2220))) : face_991)));
Call(set_1003, V.Undef, GetK(GetC(E_946, "cheeks", ref _ic2222[1147]), i_2213), ((V)("opacity")), ((V)(H400((H396((((0.5 + (H396(ToNum(GetC(P_942, "blush", ref _ic2222[1148])), 0D, 1D) * 0.45)) + (Max(0D, pf_1004) * 0.25)) + (rd_1007 * 0.3)), 0D, 1D) * ToNum(Call(zc_995, V.Undef, (Truthy(GetC(D_944, "hugCheeks", ref _ic2222[1149])) ? HX_949 : cx_2216), ((V)(cy_2220)))))))));
return default;
}, 2, "", true));
ox_1015 = (ToNum(GetC(P_942, "lx", ref _ic1027[1151])) * 2.6);
oy_1016 = (ToNum(GetC(P_942, "ly", ref _ic1027[1152])) * 2.2);
ws_1017 = (1D + (H396(ToNum(GetC(P_942, "wide", ref _ic1027[1153])), 0D, 1D) * 0.22));
h_1018 = H396(ToNum(GetC(P_942, "hap", ref _ic1027[1154])), 0D, 1D);
qz_1019 = H396(ToNum(GetC(P_942, "sqz", ref _ic1027[1155])), 0D, 1D);
cr_1020 = (H396(ToNum(GetC(P_942, "cross", ref _ic1027[1156])), 0D, 1D) * 1.8);
ty_1021 = H396(ToNum(GetC(P_942, "teary", ref _ic1027[1157])), 0D, 1D);
SetC(I_941, "eyeW", Arr(), ref _ic1027[1158]);
InvokeC(GetC(D_944, "eyes", ref _ic1027[1181]), "forEach", ref _mc1258[177], Fn((V _arrowThis2236, int _argc2224, V _a2226, V i_2230, V _a2228, V _a2229, V[] _rest2225) => {
MC[] _mc2272 = _mc;
IC[] _ic2250 = _ic;
double c_2237 = 0;
double dir_2238 = 0;
V cx_2239 = default;
double cy_2240 = 0;
double r_2241 = 0;
V o_2242 = default;
V face_2243 = default;
double sl_2244 = 0;
double @out_2245 = 0;
V eD_2246 = default;
double ha_2247 = 0;
double hk_2248 = 0;
double hd_2249 = 0;
V ex_2233 = default;
V ey_2235 = default;
{ V _t2231 = ListOf(_a2226);
{ V _t2232 = GetIdx(_t2231, 0D);
ex_2233 = _t2232; }
{ V _t2234 = GetIdx(_t2231, 1D);
ey_2235 = _t2234; }
}
c_2237 = (H396(Max(ToNum(GetC(P_942, "close", ref _ic2250[1159])), ToNum((Truthy(i_2230) ? GetC(P_942, "winkR", ref _ic2250[1160]) : GetC(P_942, "winkL", ref _ic2250[1161])))), 0D, 1D) * (1D - H394((h_1018 * 1.6))));
dir_2238 = (Truthy(i_2230) ? (-1D) : 1D);
cx_2239 = Add(Add(ex_2233, ((V)(ox_1015))), ((V)((dir_2238 * cr_1020))));
cy_2240 = (ToNum(Add(ey_2235, ((V)(oy_1016)))) - (h_1018 * 0.8));
r_2241 = (ToNum(GetC(D_944, "eyeR", ref _ic2250[1162])) * ws_1017);
o_2242 = GetK(GetC(E_946, "eyes", ref _ic2250[1163]), i_2230);
face_2243 = (Truthy(((GetC(D_944, "eyeDome", ref _ic2250[1165]) is var _t2251 && !Truthy(_t2251) ? _t2251 : GetC(I_941, "tuftMap", ref _ic2250[1166])) is var _t2252 && !Truthy(_t2252) ? _t2252 : GetK(GetC(I_941, "tuftMap", ref _ic2250[1167]), i_2230))) ? GetK(GetC(I_941, "tuftMap", ref _ic2250[1164]), i_2230) : face0_992);
sl_2244 = (H396(ToNum(GetC(P_942, "sl", ref _ic2250[1168])), 0D, 1D) * 0.32);
@out_2245 = (Truthy(i_2230) ? 1D : (-1D));
eD_2246 = Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, cx_2239, ((V)(cy_2240)), ((V)(r_2241)), ((V)(r_2241)), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis2261, int _argc2253, V x_2259, V y_2260, V _a2257, V _a2258, V[] _rest2254) => {
double dy_2262 = 0;
double ce_2263 = 0;
V X_2264 = default;
double Y_2265 = 0;
dy_2262 = (ToNum(y_2260) - cy_2240);
ce_2263 = H396((c_2237 + (sl_2244 * (0.5 + (((0.5 * @out_2245) * (ToNum(x_2259) - ToNum(cx_2239))) / r_2241)))), 0D, 1D);
X_2264 = x_2259;
Y_2265 = (cy_2240 + (dy_2262 * ((dy_2262 < 0D) ? (1D - (2D * ce_2263)) : (1D - (2D * h_1018)))));
if ((qz_1019 > 0D)) {
double cu_2266 = 0;
double u_2267 = 0;
cu_2266 = H396(((ToNum(x_2259) - ToNum(cx_2239)) / r_2241), (-1D), 1D);
u_2267 = ((dir_2238 > 0D) ? ((cu_2266 + 1D) / 2D) : ((1D - cu_2266) / 2D));
X_2264 = Call(lerp_15, V.Undef, X_2264, Add(cx_2239, ((V)(((dir_2238 * ((-0.8) + (u_2267 * 1.4))) * r_2241)))), ((V)(qz_1019)));
Y_2265 = H2268(Y_2265, (cy_2240 + (((Sign(dy_2262) * (1D - u_2267)) * 0.6) * r_2241)), qz_1019);
}
return CallT(face_2243, V.Undef, X_2264, ((V)(Y_2265)));
return default;
}, 2, "", true));
Call(set_1003, V.Undef, GetC(o_2242, "e", ref _ic2250[1169]), ((V)("d")), eD_2246);
Call(set_1003, V.Undef, GetC(o_2242, "clip", ref _ic2250[1170]), ((V)("d")), eD_2246);
Call(set_1003, V.Undef, GetC(o_2242, "e", ref _ic2250[1171]), ((V)("stroke-width")), ((V)(H400((1.3 * Max(H394(((c_2237 - 0.5) / 0.45)), H394(((h_1018 - 0.5) / 0.45)), H394((qz_1019 * 1.6))))))));
ha_2247 = (((1D - H394(((c_2237 - 0.4) / 0.25))) * (1D - H394(((h_1018 - 0.12) / 0.3)))) * (1D - H394((qz_1019 * 2.5))));
hk_2248 = (ws_1017 * (1D + (ty_1021 * 0.4)));
hd_2249 = ((c_2237 * r_2241) * 0.7);
Call(set_1003, V.Undef, GetC(o_2242, "h1", ref _ic2250[1172]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, ((V)((ToNum(cx_2239) - (1.7 * ws_1017)))), ((V)(((cy_2240 - (1.9 * ws_1017)) + hd_2249))), ((V)((1.8 * hk_2248))), ((V)((1.8 * hk_2248))), ((V)(0D)), ((V)(6D))), face_2243));
Call(set_1003, V.Undef, GetC(o_2242, "h2", ref _ic2250[1173]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, Add(cx_2239, ((V)((1.8 * ws_1017)))), ((V)((cy_2240 + (1.6 * ws_1017)))), ((V)((0.7 * hk_2248))), ((V)((0.7 * hk_2248))), ((V)(0D)), ((V)(6D))), face_2243));
Call(set_1003, V.Undef, GetC(o_2242, "tp", ref _ic2250[1174]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, cx_2239, ((V)((cy_2240 + (r_2241 * 0.8)))), ((V)(r_2241)), ((V)((r_2241 * 0.42))), ((V)(0D)), ((V)(8D))), face_2243));
Call(set_1003, V.Undef, GetC(o_2242, "tp", ref _ic2250[1175]), ((V)("opacity")), ((V)(H400((((ty_1021 * 0.85) * (1D - qz_1019)) * (1D - H394((c_2237 * 1.5))))))));
Call(set_1003, V.Undef, GetC(o_2242, "h1", ref _ic2250[1176]), ((V)("opacity")), ((V)(H400(ha_2247))));
Call(set_1003, V.Undef, GetC(o_2242, "h2", ref _ic2250[1177]), ((V)("opacity")), ((V)(H400((ha_2247 * 0.9)))));
Call(set_1003, V.Undef, GetC(o_2242, "g", ref _ic2250[1178]), ((V)("opacity")), ((V)(H400(ToNum(Call(zc_995, V.Undef, cx_2239, ((V)(cy_2240))))))));
PushC(GetC(I_941, "eyeW", ref _ic2250[1179]), ref _mc2272[176], Call(face_2243, V.Undef, cx_2239, ((V)(cy_2240))));
SetK(GetC(I_941, "W", ref _ic2250[1180]), ((V)((Truthy(i_2230) ? "eyeR" : "eyeL"))), Call(face_2243, V.Undef, cx_2239, ((V)(cy_2240))));
return default;
}, 2, "", true));
{
V MX0_2273 = default;
V MY0_2274 = default;
V MH0_2275 = default;
V mk0_2276 = default;
double op_2277 = 0;
double fr_2278 = 0;
double mw_2279 = 0;
double hw_2280 = 0;
V y0_2281 = default;
double d_2282 = 0;
double ym_2283 = 0;
V lip_2284 = default;
V mv_2285 = default;
double tg_2286 = 0;
{ V _t2287 = (GetC(D_944, "mouth", ref _ic1027[1182]) is var _t2288 && Truthy(_t2288) ? _t2288 : Arr(((V)(50D)), ((V)(58D)), ((V)(3.5))));
{ V _t2289 = ListOf(_t2287);
{ V _t2290 = GetIdx(_t2289, 0D);
MX0_2273 = _t2290; }
{ V _t2291 = GetIdx(_t2289, 1D);
MY0_2274 = _t2291; }
{ V _t2292 = GetIdx(_t2289, 2D);
MH0_2275 = _t2292; }
} }
mk0_2276 = (!GetC(D_944, "mouthD", ref _ic1027[1184]).IsNullish ? GetC(D_944, "mouthD", ref _ic1027[1183]) : ((V)((ToNum(MH0_2275) / 3.5))));
op_2277 = H396(ToNum(GetC(P_942, "open", ref _ic1027[1185])), 0D, 1D);
fr_2278 = H396(ToNum(GetC(P_942, "frown", ref _ic1027[1186])), 0D, 1D);
mw_2279 = (ToNum(GetC(P_942, "mw", ref _ic1027[1187])) * (1D + (sm_1012 * 0.12)));
hw_2280 = ((ToNum(MH0_2275) * mw_2279) * (1D + (op_2277 * 0.3)));
y0_2281 = Add(MY0_2274, ((V)(((((-sm_1012) * 0.5) + (fr_2278 * 1.3)) * ToNum(mk0_2276)))));
d_2282 = ((((2.3 * (1D + (sm_1012 * 0.45))) - (fr_2278 * 4D)) * (1D - (op_2277 * 0.55))) * ToNum(mk0_2276));
ym_2283 = (ToNum(MY0_2274) - ((fr_2278 * 0.2) * ToNum(mk0_2276)));
lip_2284 = ((V)((Truthy(GetC(D_944, "mouthOne", ref _ic1027[1188])) ? JsStrBuf.Begin().S("M").N(H400((ToNum(MX0_2273) - hw_2280))).S(" ").N(H400(ToNum(y0_2281))).S(" Q").N(H400(ToNum(MX0_2273))).S(" ").N(H400(ToNum(Add(y0_2281, ((V)((d_2282 * 2.2))))))).S(" ").N(H400(ToNum(Add(MX0_2273, ((V)(hw_2280)))))).S(" ").N(H400(ToNum(y0_2281))).End() : JsStrBuf.Begin().S("M").N(H400((ToNum(MX0_2273) - hw_2280))).S(" ").N(H400(ToNum(y0_2281))).S(" Q").N(H400((ToNum(MX0_2273) - (hw_2280 / 2D)))).S(" ").N(H400(ToNum(Add(y0_2281, ((V)(d_2282)))))).S(" ").N(H400(ToNum(MX0_2273))).S(" ").N(H400(ym_2283)).S(" Q").N(H400(ToNum(Add(MX0_2273, ((V)((hw_2280 / 2D))))))).S(" ").N(H400((ym_2283 + d_2282))).S(" ").N(H400(ToNum(Add(MX0_2273, ((V)(hw_2280)))))).S(" ").N(H400(ToNum(y0_2281))).End())));
mv_2285 = Call(zc_995, V.Undef, MX0_2273, MY0_2274);
Call(set_1003, V.Undef, GetC(E_946, "mouth", ref _ic1027[1189]), ((V)("d")), Call(toD_27, V.Undef, Call(parsePath_21, V.Undef, lip_2284), face_991));
Call(set_1003, V.Undef, GetC(E_946, "mouth", ref _ic1027[1190]), ((V)("opacity")), ((V)(H400(ToNum(mv_2285)))));
if ((op_2277 > 0.03)) {
Call(set_1003, V.Undef, GetC(E_946, "mopen", ref _ic1027[1191]), ((V)("d")), Call(toD_27, V.Undef, Call(parsePath_21, V.Undef, ((V)(JsStrBuf.Begin().V(lip_2284).S(" C").N(H400(ToNum(Add(MX0_2273, ((V)(hw_2280)))))).S(" ").N(H400(ToNum(Add(y0_2281, ((V)(((op_2277 * 8D) * ToNum(mk0_2276)))))))).S(" ").N(H400((ToNum(MX0_2273) - hw_2280))).S(" ").N(H400(ToNum(Add(y0_2281, ((V)(((op_2277 * 8D) * ToNum(mk0_2276)))))))).S(" ").N(H400((ToNum(MX0_2273) - hw_2280))).S(" ").N(H400(ToNum(y0_2281))).S("Z").End()))), face_991));
Call(set_1003, V.Undef, GetC(E_946, "tongue", ref _ic1027[1192]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, MX0_2273, Add(y0_2281, ((V)(((op_2277 * 4.2) * ToNum(mk0_2276))))), ((V)((((2.3 * op_2277) * mw_2279) * ToNum(mk0_2276)))), ((V)(((1.4 * op_2277) * ToNum(mk0_2276)))), ((V)(0D)), ((V)(8D))), face_991));
Call(set_1003, V.Undef, GetC(E_946, "mopen", ref _ic1027[1193]), ((V)("opacity")), ((V)(H400(ToNum(mv_2285)))));
Call(set_1003, V.Undef, GetC(E_946, "tongue", ref _ic1027[1194]), ((V)("opacity")), ((V)(H400(ToNum(mv_2285)))));
} else {
Call(set_1003, V.Undef, GetC(E_946, "mopen", ref _ic1027[1195]), ((V)("opacity")), ((V)(0D)));
Call(set_1003, V.Undef, GetC(E_946, "tongue", ref _ic1027[1196]), ((V)("opacity")), ((V)(0D)));
}
tg_2286 = H396(ToNum(GetC(P_942, "tongue", ref _ic1027[1197])), 0D, 1D);
Call(set_1003, V.Undef, GetC(E_946, "tout", ref _ic1027[1198]), ((V)("opacity")), ((V)(H400((ToNum(mv_2285) * H394((tg_2286 * 3D)))))));
if ((tg_2286 > 0.02)) {
Call(set_1003, V.Undef, GetC(E_946, "tout", ref _ic1027[1199]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, MX0_2273, Add(y0_2281, ((V)(((1.3 + (tg_2286 * 1.9)) * ToNum(mk0_2276))))), ((V)(((2.2 * (1D + (tg_2286 * 0.15))) * ToNum(mk0_2276)))), ((V)(((1D + (tg_2286 * 1.7)) * ToNum(mk0_2276)))), ((V)(0D)), ((V)(8D))), face_991));
}
}
{
V M0_2293 = default;
V N0_2294 = default;
M0_2293 = (GetC(D_944, "mouth", ref _ic1027[1200]) is var _t2295 && Truthy(_t2295) ? _t2295 : Arr(((V)(50D)), ((V)(58D))));
N0_2294 = (GetC(D_944, "nose", ref _ic1027[1201]) is var _t2296 && Truthy(_t2296) ? _t2296 : Arr(((V)(50D)), ((V)(54D))));
SetC(GetC(I_941, "W", ref _ic1027[1202]), "mouth", Call(face_991, V.Undef, GetI(M0_2293, 0), GetI(M0_2293, 1)), ref _ic1027[1203]);
if (!(Truthy(GetC(D_944, "snout", ref _ic1027[1204])))) {
SetC(GetC(I_941, "W", ref _ic1027[1205]), "nose", Call(face_991, V.Undef, GetI(N0_2294, 0), GetI(N0_2294, 1)), ref _ic1027[1206]);
}
}
SetC(GetC(I_941, "W", ref _ic1027[1207]), "body", Call(glob_981, V.Undef, ((V)(50D)), ((V)(78D))), ref _ic1027[1208]);
SetC(GetC(I_941, "W", ref _ic1027[1209]), "belly", Call(glob_981, V.Undef, ((V)(50D)), ((V)(83D))), ref _ic1027[1210]);
SetC(GetC(I_941, "W", ref _ic1027[1211]), "sideL", Call(glob_981, V.Undef, ((V)(30D)), ((V)(78D))), ref _ic1027[1212]);
SetC(GetC(I_941, "W", ref _ic1027[1213]), "sideR", Call(glob_981, V.Undef, ((V)(70D)), ((V)(78D))), ref _ic1027[1214]);
wk_1022 = H396(ToNum((GetC(P_942, "wsk", ref _ic1027[1215]) is var _t2297 && Truthy(_t2297) ? _t2297 : ((V)(0D)))), 0D, 1D);
wFold_1023 = Fn((V _arrowThis2306, int _argc2298, V w_2304, V sg_2305, V _a2302, V _a2303, V[] _rest2299) => {
MC[] _mc2337 = _mc;
IC[] _ic2312 = _ic;
V r0_2307 = default;
double a_2308 = 0;
double ca_2309 = 0;
double sa_2310 = 0;
double k_2311 = 0;
r0_2307 = GetI(GetC(GetI(w_2304, 0), "p", ref _ic2312[1216]), 0);
a_2308 = ((0.34 * wk_1022) * ToNum(sg_2305));
ca_2309 = FdLibm.Cos(a_2308);
sa_2310 = FdLibm.Sin(a_2308);
k_2311 = (1D - (0.5 * wk_1022));
return InvokeC(w_2304, "map", ref _mc2337[179], Fn((V _arrowThis2320, int _argc2313, V g_2319, V _a2316, V _a2317, V _a2318, V[] _rest2314) => {
MC[] _mc2336 = _mc;
IC[] _ic2321 = _ic;
return (SEqS(GetC(g_2319, "c", ref _ic2321[1219]), "Z") ? g_2319 : Lit(ref _sh[18], _ln[18], GetC(g_2319, "c", ref _ic2321[1217]), InvokeC(GetC(g_2319, "p", ref _ic2321[1218]), "map", ref _mc2336[178], FnTup((V _arrowThis2333, int _argc2322, V _a2324, V _a2325, V _a2326, V _a2327, V[] _rest2323) => {
double dx_2334 = 0;
double dy_2335 = 0;
V x_2330 = default;
V y_2332 = default;
{ V _t2328 = ListOf(_a2324);
{ V _t2329 = GetIdx(_t2328, 0D);
x_2330 = _t2329; }
{ V _t2331 = GetIdx(_t2328, 1D);
y_2332 = _t2331; }
}
dx_2334 = ((ToNum(x_2330) - ToNum(GetI(r0_2307, 0))) * k_2311);
dy_2335 = ((ToNum(y_2332) - ToNum(GetI(r0_2307, 1))) * k_2311);
return new Tup(((V)((ToNum(Add(GetI(r0_2307, 0), ((V)((dx_2334 * ca_2309))))) - (dy_2335 * sa_2310)))), Add(Add(GetI(r0_2307, 1), ((V)((dx_2334 * sa_2310)))), ((V)((dy_2335 * ca_2309)))));
return default;
}, 1, "", true))));
}, 1, "", true));
return default;
}, 2, "", true);
InvokeC(GetC(R_945, "wh", ref _ic1027[1222]), "forEach", ref _mc1258[180], Fn((V _arrowThis2346, int _argc2338, V w_2344, V i_2345, V _a2342, V _a2343, V[] _rest2339) => {
IC[] _ic2349 = _ic;
double sd_2347 = 0;
double far_2348 = 0;
sd_2347 = (LtN(i_2345, 2D) ? (-1D) : 1D);
far_2348 = (1D - H394((((syh_967 * sd_2347) - 0.06) / 0.22)));
Call(set_1003, V.Undef, GetK(GetC(E_946, "wh", ref _ic2349[1220]), i_2345), ((V)("d")), Call(toD_27, V.Undef, ((wk_1022 > 0.01) ? Call(wFold_1023, V.Undef, w_2344, ((V)(((SEqN(i_2345, 0D) || SEqN(i_2345, 3D)) ? 1D : (-1D))))) : w_2344), face_991));
Call(set_1003, V.Undef, GetK(GetC(E_946, "wh", ref _ic2349[1221]), i_2345), ((V)("opacity")), ((V)(H400(((0.8 * ToNum(Call(zc_995, V.Undef, ((V)((LtN(i_2345, 2D) ? 36D : 64D))), ((V)(56D))))) * far_2348)))));
return default;
}, 2, "", true));
if (Truthy((GetC(E_946, "spots3", ref _ic1027[1223]) is var _t2350 && !Truthy(_t2350) ? _t2350 : GetC(D_944, "body3", ref _ic1027[1224])))) {
V bx_2351 = default;
V by_2352 = default;
V bz_2353 = default;
V brx_2354 = default;
V bry_2355 = default;
V brz_2356 = default;
double t3_2357 = 0;
double c3_2358 = 0;
double s3_2359 = 0;
JsStrBuf dd_2360 = null;
{ V _t2361 = GetC(GetC(D_944, "body3", ref _ic1027[1225]), "c", ref _ic1027[1226]);
{ V _t2362 = ListOf(_t2361);
{ V _t2363 = GetIdx(_t2362, 0D);
bx_2351 = _t2363; }
{ V _t2364 = GetIdx(_t2362, 1D);
by_2352 = _t2364; }
{ V _t2365 = GetIdx(_t2362, 2D);
bz_2353 = _t2365; }
} }
{ V _t2366 = GetC(GetC(D_944, "body3", ref _ic1027[1227]), "r", ref _ic1027[1228]);
{ V _t2367 = ListOf(_t2366);
{ V _t2368 = GetIdx(_t2367, 0D);
brx_2354 = _t2368; }
{ V _t2369 = GetIdx(_t2367, 1D);
bry_2355 = _t2369; }
{ V _t2370 = GetIdx(_t2367, 2D);
brz_2356 = _t2370; }
} }
t3_2357 = (ToNum((GetC(GetC(D_944, "body3", ref _ic1027[1229]), "tilt", ref _ic1027[1230]) is var _t2371 && Truthy(_t2371) ? _t2371 : ((V)(0D)))) * D2R_11);
c3_2358 = FdLibm.Cos(t3_2357);
s3_2359 = FdLibm.Sin(t3_2357);
dd_2360 = new JsStrBuf("");
InvokeC(GetC(GetC(D_944, "spots3", ref _ic1027[1231]), "pts", ref _ic1027[1232]), "forEach", ref _mc1258[182], Fn((V _arrowThis2385, int _argc2372, V _a2374, V _a2375, V _a2376, V _a2377, V[] _rest2373) => {
MC[] _mc2418 = _mc;
double A_2386 = 0;
double B_2387 = 0;
double lx_2388 = 0;
double ly_2389 = 0;
double lz_2390 = 0;
double X_2391 = 0;
double Y_2392 = 0;
double Z_2393 = 0;
double nlx_2394 = 0;
double nly_2395 = 0;
double nlz_2396 = 0;
double NX_2397 = 0;
double NY_2398 = 0;
double NZ_2399 = 0;
V NL_2400 = default;
double fz_2401 = 0;
double sx_2402 = 0;
V sy_2403 = default;
double nxs_2404 = 0;
double nys_2405 = 0;
V nl_2406 = default;
double ux_2407 = 0;
double uy_2408 = 0;
double mn_2409 = 0;
V pts_2410 = default;
V a_2380 = default;
V b_2382 = default;
V r_2384 = default;
{ V _t2378 = ListOf(_a2374);
{ V _t2379 = GetIdx(_t2378, 0D);
a_2380 = _t2379; }
{ V _t2381 = GetIdx(_t2378, 1D);
b_2382 = _t2381; }
{ V _t2383 = GetIdx(_t2378, 2D);
r_2384 = _t2383; }
}
A_2386 = (ToNum(a_2380) * D2R_11);
B_2387 = (ToNum(b_2382) * D2R_11);
lx_2388 = ((ToNum(brx_2354) * FdLibm.Cos(B_2387)) * FdLibm.Sin(A_2386));
ly_2389 = ((-ToNum(bry_2355)) * FdLibm.Sin(B_2387));
lz_2390 = ((ToNum(brz_2356) * FdLibm.Cos(B_2387)) * FdLibm.Cos(A_2386));
X_2391 = lx_2388;
Y_2392 = ((ly_2389 * c3_2358) - (lz_2390 * s3_2359));
Z_2393 = ((ly_2389 * s3_2359) + (lz_2390 * c3_2358));
nlx_2394 = (lx_2388 / (ToNum(brx_2354) * ToNum(brx_2354)));
nly_2395 = (ly_2389 / (ToNum(bry_2355) * ToNum(bry_2355)));
nlz_2396 = (lz_2390 / (ToNum(brz_2356) * ToNum(brz_2356)));
NX_2397 = nlx_2394;
NY_2398 = ((nly_2395 * c3_2358) - (nlz_2396 * s3_2359));
NZ_2399 = ((nly_2395 * s3_2359) + (nlz_2396 * c3_2358));
NL_2400 = (((V)(Hypot(NX_2397, NY_2398, NZ_2399))) is var _t2411 && Truthy(_t2411) ? _t2411 : ((V)(1D)));
fz_2401 = ((((-NX_2397) * syb_965) + (NZ_2399 * cyb_964)) / ToNum(NL_2400));
if ((fz_2401 < 0.06)) {
return default;
}
sx_2402 = ((50D + ((ToNum(Add(bx_2351, ((V)(X_2391)))) - 50D) * cyb_964)) + (ToNum(Add(bz_2353, ((V)(Z_2393)))) * syb_965));
sy_2403 = Add(by_2352, ((V)(Y_2392)));
nxs_2404 = ((NX_2397 * cyb_964) + (NZ_2399 * syb_965));
nys_2405 = NY_2398;
nl_2406 = (((V)(Hypot(nxs_2404, nys_2405))) is var _t2412 && Truthy(_t2412) ? _t2412 : ((V)(1D)));
ux_2407 = (nxs_2404 / ToNum(nl_2406));
uy_2408 = (nys_2405 / ToNum(nl_2406));
mn_2409 = (ToNum(r_2384) * fz_2401);
pts_2410 = Arr();
{
double k_2413 = 0;
k_2413 = 0D;
while (true) {
if (!((k_2413 < 10D))) break;
double t_2415 = 0;
double c_2416 = 0;
double s_2417 = 0;
t_2415 = ((k_2413 / 10D) * TAU_12);
c_2416 = FdLibm.Cos(t_2415);
s_2417 = FdLibm.Sin(t_2415);
PushC(pts_2410, ref _mc2418[181], Call(glob_981, V.Undef, ((V)(((sx_2402 - ((uy_2408 * ToNum(r_2384)) * c_2416)) + ((ux_2407 * mn_2409) * s_2417)))), Add(Add(sy_2403, ((V)(((ux_2407 * ToNum(r_2384)) * c_2416)))), ((V)(((uy_2408 * mn_2409) * s_2417))))));
k_2413++;
}
}
dd_2360.V(Call(closedD_31, V.Undef, pts_2410));
return default;
}, 1, "", true));
Call(set_1003, V.Undef, GetC(E_946, "spots3", ref _ic1027[1233]), ((V)("d")), (((V)(dd_2360.Str)) is var _t2419 && Truthy(_t2419) ? _t2419 : ((V)("M0 0"))));
}
if (Truthy(((GetC(E_946, "belly", ref _ic1027[1234]) is var _t2420 && !Truthy(_t2420) ? _t2420 : GetC(D_944, "body3", ref _ic1027[1235])) is var _t2421 && !Truthy(_t2421) ? _t2421 : GetC(D_944, "belly", ref _ic1027[1236])))) {
V bx_2422 = default;
V by_2423 = default;
V bz_2424 = default;
V brx_2425 = default;
V bry_2426 = default;
V brz_2427 = default;
V bf_2428 = default;
{ V _t2429 = GetC(GetC(D_944, "body3", ref _ic1027[1237]), "c", ref _ic1027[1238]);
{ V _t2430 = ListOf(_t2429);
{ V _t2431 = GetIdx(_t2430, 0D);
bx_2422 = _t2431; }
{ V _t2432 = GetIdx(_t2430, 1D);
by_2423 = _t2432; }
{ V _t2433 = GetIdx(_t2430, 2D);
bz_2424 = _t2433; }
} }
{ V _t2434 = GetC(GetC(D_944, "body3", ref _ic1027[1239]), "r", ref _ic1027[1240]);
{ V _t2435 = ListOf(_t2434);
{ V _t2436 = GetIdx(_t2435, 0D);
brx_2425 = _t2436; }
{ V _t2437 = GetIdx(_t2435, 1D);
bry_2426 = _t2437; }
{ V _t2438 = GetIdx(_t2435, 2D);
brz_2427 = _t2438; }
} }
bf_2428 = FnTup((V _arrowThis2447, int _argc2439, V x_2445, V y_2446, V _a2443, V _a2444, V[] _rest2440) => {
double dx_2448 = 0;
double v_2449 = 0;
double cw_2450 = 0;
double w_2451 = 0;
double dd_2452 = 0;
double q_2453 = 0;
V z_2454 = default;
double rim_2455 = 0;
double Xc_2456 = 0;
dx_2448 = (ToNum(x_2445) - ToNum(bx_2422));
v_2449 = H396(((ToNum(y_2446) - ToNum(by_2423)) / ToNum(bry_2426)), (-0.98), 0.98);
cw_2450 = System.Math.Sqrt((1D - (v_2449 * v_2449)));
w_2451 = (ToNum(brx_2425) * cw_2450);
dd_2452 = (ToNum(brz_2427) * cw_2450);
q_2453 = (1D - ((dx_2448 / w_2451) * (dx_2448 / w_2451)));
z_2454 = Add(bz_2424, ((V)((dd_2452 * System.Math.Sqrt(Max(0D, q_2453))))));
rim_2455 = Hypot((w_2451 * cyb_964), (dd_2452 * syb_965));
Xc_2456 = (ToNum(bz_2424) * syb_965);
return CallT(glob_981, V.Undef, ((V)((50D + H396(((dx_2448 * cyb_964) + (ToNum(z_2454) * syb_965)), (Xc_2456 - rim_2455), (Xc_2456 + rim_2455))))), y_2446);
return default;
}, 2, "", true);
Call(set_1003, V.Undef, GetC(E_946, "belly", ref _ic1027[1241]), ((V)("d")), Call(closedD_31, V.Undef, InvokeC((GetC(R_945, "bellyP", ref _ic1027[1242]) is var _t2465 && Truthy(_t2465) ? _t2465 : SetC(R_945, "bellyP", InvokeC(Call(flat_29, V.Undef, GetC(R_945, "belly", ref _ic1027[1243]), ((V)(4D))), "slice", ref _mc1258[183], ((V)(0D)), ((V)((-1D)))), ref _ic1027[1244])), "map", ref _mc1258[184], FnTup((V _arrowThis2464, int _argc2457, V p_2463, V _a2460, V _a2461, V _a2462, V[] _rest2458) => {
return CallT(bf_2428, V.Undef, GetI(p_2463, 0), GetI(p_2463, 1));
}, 1, "", true))));
Call(set_1003, V.Undef, GetC(E_946, "belly", ref _ic1027[1245]), ((V)("opacity")), ((V)(H400(H394(((cyb_964 - 0.15) / 0.45))))));
} else {
if (Truthy(GetC(E_946, "belly", ref _ic1027[1246]))) {
if (Truthy((GetC(D_944, "bellyTurn", ref _ic1027[1247]) is var _t2466 && !Truthy(_t2466) ? _t2466 : GetC(D_944, "belly", ref _ic1027[1248])))) {
V BX_2467 = default;
V BY_2468 = default;
V BW_2469 = default;
V BH_2470 = default;
V bf_2471 = default;
{ V _t2472 = GetC(D_944, "body", ref _ic1027[1249]);
{ V _t2473 = ListOf(_t2472);
{ V _t2474 = GetIdx(_t2473, 0D);
BX_2467 = _t2474; }
{ V _t2475 = GetIdx(_t2473, 1D);
BY_2468 = _t2475; }
{ V _t2476 = GetIdx(_t2473, 2D);
BW_2469 = _t2476; }
{ V _t2477 = GetIdx(_t2473, 3D);
BH_2470 = _t2477; }
} }
bf_2471 = FnTup((V _arrowThis2486, int _argc2478, V x_2484, V y_2485, V _a2482, V _a2483, V[] _rest2479) => {
double dx_2487 = 0;
double v_2488 = 0;
double w_2489 = 0;
double wc_2490 = 0;
double q_2491 = 0;
double z_2492 = 0;
double X_2493 = 0;
dx_2487 = (ToNum(x_2484) - ToNum(BX_2467));
v_2488 = H396(((ToNum(y_2485) - ToNum(BY_2468)) / ToNum(BH_2470)), (-1D), 1D);
w_2489 = (ToNum(BW_2469) * System.Math.Sqrt((1D - (v_2488 * v_2488))));
wc_2490 = (ToNum(BW_2469) * System.Math.Sqrt((1D - ((v_2488 * v_2488) * 0.36))));
q_2491 = ((wc_2490 * wc_2490) - (dx_2487 * dx_2487));
z_2492 = ((q_2491 > 0D) ? System.Math.Sqrt(q_2491) : 0D);
X_2493 = ((dx_2487 * cyb_964) + (z_2492 * syb_965));
if (((((-dx_2487) * syb_965) + (z_2492 * cyb_964)) < 0D)) {
X_2493 = (((X_2493 < 0D) ? (-1D) : 1D) * wc_2490);
}
return CallT(glob_981, V.Undef, Add(BX_2467, ((V)(H396(X_2493, (-w_2489), w_2489)))), y_2485);
return default;
}, 2, "", true);
Call(set_1003, V.Undef, GetC(E_946, "belly", ref _ic1027[1250]), ((V)("d")), Call(closedD_31, V.Undef, InvokeC((GetC(R_945, "bellyP", ref _ic1027[1251]) is var _t2502 && Truthy(_t2502) ? _t2502 : SetC(R_945, "bellyP", InvokeC(Call(flat_29, V.Undef, GetC(R_945, "belly", ref _ic1027[1252]), ((V)(4D))), "slice", ref _mc1258[185], ((V)(0D)), ((V)((-1D)))), ref _ic1027[1253])), "map", ref _mc1258[186], FnTup((V _arrowThis2501, int _argc2494, V p_2500, V _a2497, V _a2498, V _a2499, V[] _rest2495) => {
return CallT(bf_2471, V.Undef, GetI(p_2500, 0), GetI(p_2500, 1));
}, 1, "", true))));
Call(set_1003, V.Undef, GetC(E_946, "belly", ref _ic1027[1254]), ((V)("opacity")), ((V)(H400(H394(((cyb_964 + 0.3) / 0.4))))));
} else {
Call(set_1003, V.Undef, GetC(E_946, "belly", ref _ic1027[1255]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "belly", ref _ic1027[1256]), glob_981));
}
}
}
if (Truthy(GetC(E_946, "coat", ref _ic1027[1257]))) {
V K_2503 = default;
V ed_2504 = default;
V ld_2505 = default;
V p2s_2506 = default;
double br_2507 = 0;
V LA_2508 = default;
double gl_2509 = 0;
V PJ_2510 = default;
V SM2_2511 = default;
JsStrBuf mB_2512 = null;
JsStrBuf mBF_2513 = null;
JsStrBuf mHF_2514 = null;
V LS_2515 = default;
V cS_2516 = default;
V f_2517 = default;
V put_2518 = default;
K_2503 = GetC(R_945, "coat", ref _ic1027[1258]);
ed_2504 = (GetC(I_941, "ed", ref _ic1027[1259]) is var _t2519 && Truthy(_t2519) ? _t2519 : ((V)(0D)));
ld_2505 = (GetC(I_941, "ld", ref _ic1027[1260]) is var _t2520 && Truthy(_t2520) ? _t2520 : ((V)(0D)));
p2s_2506 = Fn((V _arrowThis2528, int _argc2521, V q_2527, V _a2524, V _a2525, V _a2526, V[] _rest2522) => {
return ((V)(JsStrBuf.Begin().N(H400(ToNum(GetI(q_2527, 0)))).S(" ").N(H400(ToNum(GetI(q_2527, 1)))).End()));
}, 1, "", true);
br_2507 = H396(Max(ToNum((GetC(P_942, "bristle", ref _ic1027[1261]) is var _t2529 && Truthy(_t2529) ? _t2529 : ((V)(0D)))), (H396(ToNum(GetC(P_942, "wide", ref _ic1027[1262])), 0D, 1D) * 0.85), (H394((((-ToNum(GetC(P_942, "pitch", ref _ic1027[1263]))) - 0.3) / 0.25)) * H394(((sq_975 - 0.08) / 0.06)))), 0D, 1D);
LA_2508 = InvokeC(GetC(K_2503, "lay", ref _ic1027[1265]), "map", ref _mc1258[187], Fn((V _arrowThis2538, int _argc2530, V v_2536, V j_2537, V _a2534, V _a2535, V[] _rest2531) => {
IC[] _ic2539 = _ic;
return Add(v_2536, ((V)(((ToNum(GetK(GetC(K_2503, "layUp", ref _ic2539[1264]), j_2537)) - ToNum(v_2536)) * br_2507))));
}, 2, "", true));
gl_2509 = (1D + (br_2507 * 0.22));
PJ_2510 = FnTup((V _arrowThis2548, int _argc2540, V p_2546, V w_2547, V _a2544, V _a2545, V[] _rest2541) => {
V B_2549 = default;
V zb_2550 = default;
V A_2551 = default;
V za_2552 = default;
B_2549 = Call(byw_1001, V.Undef, GetI(p_2546, 0), GetI(p_2546, 1), GetI(p_2546, 2));
zb_2550 = Call(bywZ_1002, V.Undef, GetI(p_2546, 0), GetI(p_2546, 2));
if (LeN(w_2547, 0.002)) {
return new Tup(B_2549, zb_2550);
}
A_2551 = Call(sph_989, V.Undef, GetI(p_2546, 0), GetI(p_2546, 1), GetI(p_2546, 2));
za_2552 = Call(sphZ_990, V.Undef, GetI(p_2546, 0), GetI(p_2546, 1), GetI(p_2546, 2));
if (GeN(w_2547, 0.998)) {
return new Tup(A_2551, za_2552);
}
return new Tup(Arr(Add(GetI(B_2549, 0), ((V)(((ToNum(GetI(A_2551, 0)) - ToNum(GetI(B_2549, 0))) * ToNum(w_2547))))), Add(GetI(B_2549, 1), ((V)(((ToNum(GetI(A_2551, 1)) - ToNum(GetI(B_2549, 1))) * ToNum(w_2547)))))), Add(zb_2550, ((V)(((ToNum(za_2552) - ToNum(zb_2550)) * ToNum(w_2547))))));
return default;
}, 2, "", true);
SM2_2511 = InvokeC(GetC(K_2503, "mesh", ref _ic1027[1269]), "map", ref _mc1258[189], Fn((V _arrowThis2560, int _argc2553, V row_2559, V _a2556, V _a2557, V _a2558, V[] _rest2554) => {
MC[] _mc2573 = _mc;
return InvokeC(row_2559, "map", ref _mc2573[188], Fn((V _arrowThis2568, int _argc2561, V v_2567, V _a2564, V _a2565, V _a2566, V[] _rest2562) => {
IC[] _ic2572 = _ic;
V q_2569 = default;
V z_2570 = default;
{ Tup _t2571 = CallT(PJ_2510, V.Undef, GetC(v_2567, "p", ref _ic2572[1266]), GetC(v_2567, "w", ref _ic2572[1267])).Listed();
q_2569 = _t2571.Get(0);
z_2570 = _t2571.Get(1);
}
return Lit(ref _sh[19], _ln[19], q_2569, z_2570, GetC(v_2567, "w", ref _ic2572[1268]));
return default;
}, 1, "", true));
}, 1, "", true));
mB_2512 = JsStrBuf.Local("");
mBF_2513 = JsStrBuf.Local("");
mHF_2514 = JsStrBuf.Local("");
{
double r_2574 = 0;
r_2574 = 0D;
while (true) {
if (!((r_2574 < (ToNum(GetLen(SM2_2511)) - 1D)))) break;
{
double i_2576 = 0;
i_2576 = 0D;
while (true) {
if (!(Lt(((V)(i_2576)), GetLen(GetIdx(SM2_2511, r_2574))))) break;
double i2_2578 = 0;
V c_2579 = default;
V w_2580 = default;
double ar_2581 = 0;
V d_2582 = default;
i2_2578 = ((i_2576 + 1D) % ToNum(GetLen(GetIdx(SM2_2511, r_2574))));
c_2579 = Arr(GetIdx(GetIdx(SM2_2511, r_2574), i_2576), GetIdx(GetIdx(SM2_2511, r_2574), i2_2578), GetIdx(GetIdx(SM2_2511, (r_2574 + 1D)), i2_2578), GetIdx(GetIdx(SM2_2511, (r_2574 + 1D)), i_2576));
w_2580 = InvokeC(c_2579, "map", ref _mc1258[190], Fn((V _arrowThis2590, int _argc2583, V o_2589, V _a2586, V _a2587, V _a2588, V[] _rest2584) => {
IC[] _ic2591 = _ic;
return GetC(o_2589, "q", ref _ic2591[1270]);
}, 1, "", true));
ar_2581 = 0D;
{
double k_2592 = 0;
k_2592 = 0D;
while (true) {
if (!((k_2592 < 4D))) break;
V A_2594 = default;
V B_2595 = default;
A_2594 = GetIdx(w_2580, k_2592);
B_2595 = GetIdx(w_2580, ((k_2592 + 1D) % 4D));
ar_2581 = (ar_2581 + ((ToNum(GetI(A_2594, 0)) * ToNum(GetI(B_2595, 1))) - (ToNum(GetI(B_2595, 0)) * ToNum(GetI(A_2594, 1)))));
k_2592++;
}
}
if ((ar_2581 < 0D)) {
InvokeC(w_2580, "reverse", ref _mc1258[191]);
}
d_2582 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2580, "map", ref _mc1258[192], p2s_2506), "join", ref _mc1258[193], ((V)(" L")))).S("Z").End()));
if (((ToNum(Add(Add(Add(GetC(GetI(c_2579, 0), "z", ref _ic1027[1271]), GetC(GetI(c_2579, 1), "z", ref _ic1027[1272])), GetC(GetI(c_2579, 2), "z", ref _ic1027[1273])), GetC(GetI(c_2579, 3), "z", ref _ic1027[1274]))) / 4D) > 0D)) {
if (((ToNum(Add(Add(Add(GetC(GetI(c_2579, 0), "w", ref _ic1027[1275]), GetC(GetI(c_2579, 1), "w", ref _ic1027[1276])), GetC(GetI(c_2579, 2), "w", ref _ic1027[1277])), GetC(GetI(c_2579, 3), "w", ref _ic1027[1278]))) / 4D) > 0.5)) {
mHF_2514.V(d_2582);
} else {
mBF_2513.V(d_2582);
}
} else {
mB_2512.V(d_2582);
}
i_2576++;
}
}
r_2574++;
}
}
LS_2515 = Lit(ref _sh[20], _ln[20], Arr(), Arr(), Arr());
cS_2516 = CallT(PJ_2510, V.Undef, Arr(((V)(50D)), ((V)(62D)), ((V)(0D))), ((V)(0.5))).Get(0);
f_2517 = GetC(K_2503, "tipF", ref _ic1027[1279]);
InvokeC(GetC(K_2503, "sp", ref _ic1027[1292]), "forEach", ref _mc1258[197], Fn((V _arrowThis2603, int _argc2596, V s_2602, V _a2599, V _a2600, V _a2601, V[] _rest2597) => {
MC[] _mc2636 = _mc;
IC[] _ic2626 = _ic;
V ou_2604 = default;
V dv_2605 = default;
V dl_2606 = default;
double ln_2607 = 0;
V tip_2608 = default;
V A_2609 = default;
V zr_2610 = default;
V Tt_2611 = default;
V zt_2612 = default;
double k_2613 = 0;
double vx_2614 = 0;
double vy_2615 = 0;
double L_2616 = 0;
double nx_2617 = 0;
double ny_2618 = 0;
V w_2619 = default;
double wob_2620 = 0;
V T_2621 = default;
V B1_2622 = default;
V B2_2623 = default;
V d_2624 = default;
V dt_2625 = default;
ou_2604 = Add(GetI(LA_2508, 0), ((V)((ToNum(GetC(s_2602, "rim", ref _ic2626[1280])) * (1D - br_2507)))));
dv_2605 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2636[194], Fn((V _arrowThis2634, int _argc2627, V j_2633, V _a2630, V _a2631, V _a2632, V[] _rest2628) => {
IC[] _ic2635 = _ic;
return Add(((V)(((ToNum(GetK(GetC(s_2602, "n", ref _ic2635[1281]), j_2633)) * ToNum(ou_2604)) + (ToNum(GetK(GetC(s_2602, "e", ref _ic2635[1282]), j_2633)) * ToNum(GetI(LA_2508, 1)))))), (SEqN(j_2633, 1D) ? GetI(LA_2508, 2) : ((V)(0D))));
}, 1, "", true));
dl_2606 = (((V)(Hypot(ToNum(GetI(dv_2605, 0)), ToNum(GetI(dv_2605, 1)), ToNum(GetI(dv_2605, 2))))) is var _t2637 && Truthy(_t2637) ? _t2637 : ((V)(1D)));
ln_2607 = ((ToNum(GetC(s_2602, "len", ref _ic2626[1283])) * gl_2509) / ToNum(dl_2606));
tip_2608 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2636[195], Fn((V _arrowThis2645, int _argc2638, V j_2644, V _a2641, V _a2642, V _a2643, V[] _rest2639) => {
IC[] _ic2646 = _ic;
return Add(GetK(GetC(s_2602, "r", ref _ic2646[1284]), j_2644), ((V)((ToNum(GetK(dv_2605, j_2644)) * ln_2607))));
}, 1, "", true));
{ Tup _t2647 = CallT(PJ_2510, V.Undef, GetC(s_2602, "r", ref _ic2626[1285]), GetC(s_2602, "o", ref _ic2626[1286])).Listed();
A_2609 = _t2647.Get(0);
zr_2610 = _t2647.Get(1);
}
{ Tup _t2648 = CallT(PJ_2510, V.Undef, tip_2608, GetC(s_2602, "o", ref _ic2626[1287])).Listed();
Tt_2611 = _t2648.Get(0);
zt_2612 = _t2648.Get(1);
}
k_2613 = (ToNum(GetC(s_2602, "len", ref _ic2626[1288])) / 10D);
vx_2614 = (ToNum(GetI(Tt_2611, 0)) - ToNum(GetI(A_2609, 0)));
vy_2615 = (ToNum(GetI(Tt_2611, 1)) - ToNum(GetI(A_2609, 1)));
L_2616 = Hypot(vx_2614, vy_2615);
if ((L_2616 < 1.2)) {
double ox_2649 = 0;
double oy_2650 = 0;
V ol_2651 = default;
ox_2649 = (ToNum(GetI(A_2609, 0)) - ToNum(GetI(cS_2516, 0)));
oy_2650 = (ToNum(GetI(A_2609, 1)) - ToNum(GetI(cS_2516, 1)));
ol_2651 = (((V)(Hypot(ox_2649, oy_2650))) is var _t2652 && Truthy(_t2652) ? _t2652 : ((V)(1D)));
vx_2614 = ((ox_2649 / ToNum(ol_2651)) * 1.2);
vy_2615 = ((oy_2650 / ToNum(ol_2651)) * 1.2);
L_2616 = 1.2;
}
nx_2617 = ((-vy_2615) / L_2616);
ny_2618 = (vx_2614 / L_2616);
w_2619 = GetC(s_2602, "w", ref _ic2626[1289]);
wob_2620 = ((FdLibm.Sin(((ToNum(now_943) / 520D) + (ToNum(GetC(s_2602, "i", ref _ic2626[1290])) * 1.7))) * 0.2) * k_2613);
T_2621 = Arr(Add(Add(Add(GetI(A_2609, 0), ((V)(vx_2614))), ((V)(((ToNum(ed_2504) * 0.3) * k_2613)))), ((V)((nx_2617 * wob_2620)))), ((V)(((ToNum(Add(GetI(A_2609, 1), ((V)(vy_2615)))) - ((ToNum(ld_2505) * 0.25) * k_2613)) + (ny_2618 * wob_2620)))));
B1_2622 = Arr(Add(GetI(A_2609, 0), ((V)((nx_2617 * ToNum(w_2619))))), Add(GetI(A_2609, 1), ((V)((ny_2618 * ToNum(w_2619))))));
B2_2623 = Arr(((V)((ToNum(GetI(A_2609, 0)) - (nx_2617 * ToNum(w_2619))))), ((V)((ToNum(GetI(A_2609, 1)) - (ny_2618 * ToNum(w_2619))))));
d_2624 = ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2506, V.Undef, B1_2622)).S(" L").V(Call(p2s_2506, V.Undef, T_2621)).S(" L").V(Call(p2s_2506, V.Undef, B2_2623)).End()));
dt_2625 = ((V)((Truthy(f_2517) ? JsStrBuf.Begin().S("M").V(Call(p2s_2506, V.Undef, Arr(Add(GetI(B1_2622, 0), ((V)(((ToNum(GetI(T_2621, 0)) - ToNum(GetI(B1_2622, 0))) * ToNum(f_2517))))), Add(GetI(B1_2622, 1), ((V)(((ToNum(GetI(T_2621, 1)) - ToNum(GetI(B1_2622, 1))) * ToNum(f_2517)))))))).S(" L").V(Call(p2s_2506, V.Undef, T_2621)).S(" L").V(Call(p2s_2506, V.Undef, Arr(Add(GetI(B2_2623, 0), ((V)(((ToNum(GetI(T_2621, 0)) - ToNum(GetI(B2_2623, 0))) * ToNum(f_2517))))), Add(GetI(B2_2623, 1), ((V)(((ToNum(GetI(T_2621, 1)) - ToNum(GetI(B2_2623, 1))) * ToNum(f_2517)))))))).S("Z").End() : "")));
PushC(GetK(LS_2515, ((V)((GtN(zr_2610, (-1.5)) ? (GtN(GetC(s_2602, "o", ref _ic2626[1291]), 0.5) ? "headF" : "bodyF") : "back")))), ref _mc2636[196], Arr(((V)((ToNum(Add(zr_2610, zt_2612)) / 2D))), d_2624, dt_2625));
return default;
}, 1, "", true));
put_2518 = Fn((V _arrowThis2661, int _argc2653, V pool_2659, V list_2660, V _a2657, V _a2658, V[] _rest2654) => {
MC[] _mc2671 = _mc;
InvokeC(list_2660, "sort", ref _mc2671[198], Fn((V _arrowThis2670, int _argc2662, V a_2668, V b_2669, V _a2666, V _a2667, V[] _rest2663) => {
return ((V)((ToNum(GetI(a_2668, 0)) - ToNum(GetI(b_2669, 0)))));
}, 2, "", true));
InvokeC(pool_2659, "forEach", ref _mc2671[199], Fn((V _arrowThis2680, int _argc2672, V el_2678, V i_2679, V _a2676, V _a2677, V[] _rest2673) => {
IC[] _ic2684 = _ic;
V v_2681 = default;
V d_2682 = default;
V dt_2683 = default;
v_2681 = GetK(list_2660, i_2679);
d_2682 = (Truthy(v_2681) ? GetI(v_2681, 1) : ((V)("")));
dt_2683 = (Truthy(v_2681) ? GetI(v_2681, 2) : ((V)("")));
if (!SEq(GetC(el_2678, "_d", ref _ic2684[1293]), d_2682)) {
SetC(el_2678, "_d", d_2682, ref _ic2684[1294]);
Call(set_1003, V.Undef, GetC(el_2678, "firstChild", ref _ic2684[1295]), ((V)("d")), d_2682);
}
if (!SEq(GetC(el_2678, "_t", ref _ic2684[1296]), dt_2683)) {
SetC(el_2678, "_t", dt_2683, ref _ic2684[1297]);
Call(set_1003, V.Undef, GetC(el_2678, "lastChild", ref _ic2684[1298]), ((V)("d")), dt_2683);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2518, V.Undef, GetC(GetC(E_946, "coat", ref _ic1027[1299]), "back", ref _ic1027[1300]), GetC(LS_2515, "back", ref _ic1027[1301]));
Call(put_2518, V.Undef, GetC(GetC(E_946, "coat", ref _ic1027[1302]), "bodyF", ref _ic1027[1303]), GetC(LS_2515, "bodyF", ref _ic1027[1304]));
Call(put_2518, V.Undef, GetC(GetC(E_946, "coat", ref _ic1027[1305]), "headF", ref _ic1027[1306]), GetC(LS_2515, "headF", ref _ic1027[1307]));
Call(set_1003, V.Undef, GetC(GetC(E_946, "coat", ref _ic1027[1308]), "mB", ref _ic1027[1309]), ((V)("d")), ((V)(mB_2512.Str)));
Call(set_1003, V.Undef, GetC(GetC(E_946, "coat", ref _ic1027[1310]), "mBF", ref _ic1027[1311]), ((V)("d")), ((V)(mBF_2513.Str)));
Call(set_1003, V.Undef, GetC(GetC(E_946, "coat", ref _ic1027[1312]), "mHF", ref _ic1027[1313]), ((V)("d")), ((V)(mHF_2514.Str)));
} else {
if (Truthy(GetC(E_946, "hog", ref _ic1027[1314]))) {
V K_2685 = default;
V ed_2686 = default;
V ld_2687 = default;
double grow_2688 = 0;
V BX0_2689 = default;
V BY0_2690 = default;
V BW0_2691 = default;
V BH0_2692 = default;
double BZ_2693 = 0;
V hw_2694 = default;
double dyw_2695 = 0;
V rot_2696 = default;
V fac_2697 = default;
V p2s_2698 = default;
V W2_2699 = default;
V surf_2700 = default;
V S_2701 = default;
V na_2702 = default;
JsStrBuf dB_2703 = null;
JsStrBuf dF_2704 = null;
V LS_2705 = default;
V put_2706 = default;
K_2685 = GetC(R_945, "hog", ref _ic1027[1315]);
ed_2686 = (GetC(I_941, "ed", ref _ic1027[1316]) is var _t2707 && Truthy(_t2707) ? _t2707 : ((V)(0D)));
ld_2687 = (GetC(I_941, "ld", ref _ic1027[1317]) is var _t2708 && Truthy(_t2708) ? _t2708 : ((V)(0D)));
grow_2688 = ((1D + (H396(ToNum(GetC(P_942, "wide", ref _ic1027[1318])), 0D, 1D) * 0.2)) + (Max(0D, sq_975) * 0.15));
{ V _t2709 = GetC(D_944, "body", ref _ic1027[1319]);
{ V _t2710 = ListOf(_t2709);
{ V _t2711 = GetIdx(_t2710, 0D);
BX0_2689 = _t2711; }
{ V _t2712 = GetIdx(_t2710, 1D);
BY0_2690 = _t2712; }
{ V _t2713 = GetIdx(_t2710, 2D);
BW0_2691 = _t2713; }
{ V _t2714 = GetIdx(_t2710, 3D);
BH0_2692 = _t2714; }
} }
BZ_2693 = (ToNum(BW0_2691) * 0.75);
hw_2694 = Fn((V _arrowThis2722, int _argc2715, V p_2721, V _a2718, V _a2719, V _a2720, V[] _rest2716) => {
return ((V)((H394(((60D - ToNum(GetI(p_2721, 1))) / 18D)) * H394((ToNum(Add(GetI(p_2721, 2), ((V)(26D)))) / 14D)))));
}, 1, "", true);
dyw_2695 = (yh_959 - yb_958);
rot_2696 = FnTup((V _arrowThis2731, int _argc2723, V p_2729, V w_2730, V _a2727, V _a2728, V[] _rest2724) => {
double a_2732 = 0;
double c_2733 = 0;
double s_2734 = 0;
double x_2735 = 0;
V y_2736 = default;
double z_2737 = 0;
if (!(Truthy(w_2730))) {
return new Tup(((V)(((50D + ((ToNum(GetI(p_2729, 0)) - 50D) * cyb_964)) + (ToNum(GetI(p_2729, 2)) * syb_965)))), GetI(p_2729, 1), ((V)((((-(ToNum(GetI(p_2729, 0)) - 50D)) * syb_965) + (ToNum(GetI(p_2729, 2)) * cyb_964)))));
}
a_2732 = (yb_958 + (dyw_2695 * ToNum(w_2730)));
c_2733 = FdLibm.Cos(a_2732);
s_2734 = FdLibm.Sin(a_2732);
x_2735 = ((50D + ((ToNum(GetI(p_2729, 0)) - 50D) * c_2733)) + (ToNum(GetI(p_2729, 2)) * s_2734));
y_2736 = GetI(p_2729, 1);
z_2737 = (((-(ToNum(GetI(p_2729, 0)) - 50D)) * s_2734) + (ToNum(GetI(p_2729, 2)) * c_2733));
if (NumTruthy(ph_963)) {
double pa_2738 = 0;
double cc_2739 = 0;
double ss_2740 = 0;
double dy_2741 = 0;
pa_2738 = (ph_963 * ToNum(w_2730));
cc_2739 = FdLibm.Cos(pa_2738);
ss_2740 = FdLibm.Sin(pa_2738);
dy_2741 = (ToNum(y_2736) - ToNum(HY_950));
y_2736 = ((V)((ToNum(Add(HY_950, ((V)((dy_2741 * cc_2739))))) - (z_2737 * ss_2740))));
z_2737 = ((dy_2741 * ss_2740) + (z_2737 * cc_2739));
}
return new Tup(((V)(x_2735)), y_2736, ((V)(z_2737)));
return default;
}, 2, "", true);
fac_2697 = Fn((V _arrowThis2750, int _argc2742, V n_2748, V w_2749, V _a2746, V _a2747, V[] _rest2743) => {
double a_2751 = 0;
if (!(Truthy(w_2749))) {
return ((V)((((-ToNum(GetI(n_2748, 0))) * syb_965) + (ToNum(GetI(n_2748, 2)) * cyb_964))));
}
a_2751 = (yb_958 + (dyw_2695 * ToNum(w_2749)));
return ((V)((((-ToNum(GetI(n_2748, 0))) * FdLibm.Sin(a_2751)) + (ToNum(GetI(n_2748, 2)) * FdLibm.Cos(a_2751)))));
return default;
}, 2, "", true);
p2s_2698 = Fn((V _arrowThis2759, int _argc2752, V q_2758, V _a2755, V _a2756, V _a2757, V[] _rest2753) => {
return ((V)(JsStrBuf.Begin().N(H400(ToNum(GetI(q_2758, 0)))).S(" ").N(H400(ToNum(GetI(q_2758, 1)))).End()));
}, 1, "", true);
if (!(Truthy(GetC(K_2685, "GW", ref _ic1027[1320])))) {
SetC(K_2685, "GW", InvokeC(GetC(K_2685, "G", ref _ic1027[1321]), "map", ref _mc1258[201], Fn((V _arrowThis2767, int _argc2760, V row_2766, V _a2763, V _a2764, V _a2765, V[] _rest2761) => {
MC[] _mc2768 = _mc;
return InvokeC(row_2766, "map", ref _mc2768[200], hw_2694);
}, 1, "", true)), ref _ic1027[1322]);
InvokeC(GetC(K_2685, "sp", ref _ic1027[1330]), "forEach", ref _mc1258[202], Fn((V _arrowThis2776, int _argc2769, V s_2775, V _a2772, V _a2773, V _a2774, V[] _rest2770) => {
IC[] _ic2777 = _ic;
SetC(s_2775, "hw", Call(hw_2694, V.Undef, Arr(((V)((ToNum(Add(GetI(GetC(s_2775, "b1", ref _ic2777[1323]), 0), GetI(GetC(s_2775, "b2", ref _ic2777[1324]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2775, "b1", ref _ic2777[1325]), 1), GetI(GetC(s_2775, "b2", ref _ic2777[1326]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2775, "b1", ref _ic2777[1327]), 2), GetI(GetC(s_2775, "b2", ref _ic2777[1328]), 2))) / 2D))))), ref _ic2777[1329]);
return default;
}, 1, "", true));
}
W2_2699 = FnTup((V _arrowThis2786, int _argc2778, V X_2784, V Y_2785, V _a2782, V _a2783, V[] _rest2779) => {
double w_2787 = 0;
V a_2788 = default;
Tup b_2789 = default;
w_2787 = H394(((ToNum(NY_957) - ToNum(Y_2785)) / 12D));
if ((w_2787 <= 0D)) {
return CallT(glob_981, V.Undef, X_2784, Y_2785);
}
a_2788 = Call(headT_987, V.Undef, X_2784, Y_2785);
if ((w_2787 >= 1D)) {
return Tup.Of(a_2788);
}
b_2789 = CallT(glob_981, V.Undef, X_2784, Y_2785);
return new Tup(Add(b_2789.Get(0), ((V)(((ToNum(GetI(a_2788, 0)) - ToNum(b_2789.Get(0))) * w_2787)))), Add(b_2789.Get(1), ((V)(((ToNum(GetI(a_2788, 1)) - ToNum(b_2789.Get(1))) * w_2787)))));
return default;
}, 2, "", true);
surf_2700 = Fn((V _arrowThis2798, int _argc2790, V X_2796, V Y_2797, V _a2794, V _a2795, V[] _rest2791) => {
double a_2799 = 0;
double b_2800 = 0;
a_2799 = ((1D - Pow(((ToNum(X_2796) - ToNum(HX_949)) / ToNum(SR_952)), 2D)) - Pow(((ToNum(Y_2797) - ToNum(HY_950)) / ToNum(SRY_954)), 2D));
b_2800 = ((1D - Pow(((ToNum(X_2796) - ToNum(BX0_2689)) / ToNum(BW0_2691)), 2D)) - Pow(((ToNum(Y_2797) - ToNum(BY0_2690)) / ToNum(BH0_2692)), 2D));
return ((V)(Max(((a_2799 > 0D) ? (ToNum(SR_952) * System.Math.Sqrt(a_2799)) : (-1000000000D)), ((b_2800 > 0D) ? (BZ_2693 * System.Math.Sqrt(b_2800)) : (-1000000000D)))));
return default;
}, 2, "", true);
S_2701 = InvokeC(GetC(K_2685, "G", ref _ic1027[1332]), "map", ref _mc1258[204], Fn((V _arrowThis2809, int _argc2801, V row_2807, V j_2808, V _a2805, V _a2806, V[] _rest2802) => {
MC[] _mc2821 = _mc;
return InvokeC(row_2807, "map", ref _mc2821[203], Fn((V _arrowThis2818, int _argc2810, V p_2816, V i_2817, V _a2814, V _a2815, V[] _rest2811) => {
IC[] _ic2820 = _ic;
V q_2819 = default;
q_2819 = Call(rot_2696, V.Undef, p_2816, GetK(GetK(GetC(K_2685, "GW", ref _ic2820[1331]), j_2808), i_2817));
return Lit(ref _sh[21], _ln[21], q_2819, Call(W2_2699, V.Undef, GetI(q_2819, 0), GetI(q_2819, 1)));
return default;
}, 2, "", true));
}, 2, "", true));
na_2702 = GetLen(GetC(K_2685, "A", ref _ic1027[1333]));
dB_2703 = JsStrBuf.Local("");
dF_2704 = JsStrBuf.Local("");
{
double j_2822 = 0;
j_2822 = 0D;
while (true) {
if (!((j_2822 < (ToNum(GetLen(GetC(K_2685, "B", ref _ic1027[1334]))) - 1D)))) break;
{
double i_2824 = 0;
i_2824 = 0D;
while (true) {
if (!(Lt(((V)(i_2824)), na_2702))) break;
double i2_2826 = 0;
V c_2827 = default;
V w_2828 = default;
double ar_2829 = 0;
V d_2830 = default;
i2_2826 = ((i_2824 + 1D) % ToNum(na_2702));
c_2827 = Arr(GetIdx(GetIdx(S_2701, j_2822), i_2824), GetIdx(GetIdx(S_2701, j_2822), i2_2826), GetIdx(GetIdx(S_2701, (j_2822 + 1D)), i2_2826), GetIdx(GetIdx(S_2701, (j_2822 + 1D)), i_2824));
w_2828 = InvokeC(c_2827, "map", ref _mc1258[205], Fn((V _arrowThis2838, int _argc2831, V o_2837, V _a2834, V _a2835, V _a2836, V[] _rest2832) => {
IC[] _ic2839 = _ic;
return GetC(o_2837, "w", ref _ic2839[1335]);
}, 1, "", true));
ar_2829 = 0D;
{
double k_2840 = 0;
k_2840 = 0D;
while (true) {
if (!((k_2840 < 4D))) break;
V a_2842 = default;
V b_2843 = default;
a_2842 = GetIdx(w_2828, k_2840);
b_2843 = GetIdx(w_2828, ((k_2840 + 1D) % 4D));
ar_2829 = (ar_2829 + ((ToNum(GetI(a_2842, 0)) * ToNum(GetI(b_2843, 1))) - (ToNum(GetI(b_2843, 0)) * ToNum(GetI(a_2842, 1)))));
k_2840++;
}
}
if ((ar_2829 < 0D)) {
InvokeC(w_2828, "reverse", ref _mc1258[206]);
}
d_2830 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2828, "map", ref _mc1258[207], p2s_2698), "join", ref _mc1258[208], ((V)(" L")))).S("Z").End()));
dB_2703.V(d_2830);
if (GtN(Call(fac_2697, V.Undef, GetIdx(GetIdx(GetC(K_2685, "QN", ref _ic1027[1336]), j_2822), i_2824), ((V)((ToNum(Add(GetIdx(GetIdx(GetC(K_2685, "GW", ref _ic1027[1337]), j_2822), i_2824), GetIdx(GetIdx(GetC(K_2685, "GW", ref _ic1027[1338]), (j_2822 + 1D)), ((i_2824 + 1D) % ToNum(na_2702))))) / 2D)))), 0.02)) {
double mx_2844 = 0;
double my_2845 = 0;
double mz_2846 = 0;
mx_2844 = (ToNum(Add(GetI(GetC(GetI(c_2827, 0), "q", ref _ic1027[1339]), 0), GetI(GetC(GetI(c_2827, 2), "q", ref _ic1027[1340]), 0))) / 2D);
my_2845 = (ToNum(Add(GetI(GetC(GetI(c_2827, 0), "q", ref _ic1027[1341]), 1), GetI(GetC(GetI(c_2827, 2), "q", ref _ic1027[1342]), 1))) / 2D);
mz_2846 = (ToNum(Add(Add(Add(GetI(GetC(GetI(c_2827, 0), "q", ref _ic1027[1343]), 2), GetI(GetC(GetI(c_2827, 1), "q", ref _ic1027[1344]), 2)), GetI(GetC(GetI(c_2827, 2), "q", ref _ic1027[1345]), 2)), GetI(GetC(GetI(c_2827, 3), "q", ref _ic1027[1346]), 2))) / 4D);
if ((mz_2846 > (ToNum(Call(surf_2700, V.Undef, ((V)(mx_2844)), ((V)(my_2845)))) - 1.5))) {
dF_2704.V(d_2830);
}
}
i_2824++;
}
}
j_2822++;
}
}
LS_2705 = Arr(Arr(), Arr(), Arr());
InvokeC(GetC(K_2685, "sp", ref _ic1027[1365]), "forEach", ref _mc1258[211], Fn((V _arrowThis2854, int _argc2847, V s_2853, V _a2850, V _a2851, V _a2852, V[] _rest2848) => {
MC[] _mc2883 = _mc;
IC[] _ic2873 = _ic;
V bc_2855 = default;
V t3_2856 = default;
Tup q1_2857 = default;
Tup q2_2858 = default;
Tup qt_2859 = default;
V f_2860 = default;
double k_2861 = 0;
double wob_2862 = 0;
V A1_2863 = default;
V A2_2864 = default;
Tup At_2865 = default;
double tx_2866 = 0;
double ty_2867 = 0;
V tl_2868 = default;
V Tp_2869 = default;
double vis_2870 = 0;
Tup qc_2871 = default;
V front_2872 = default;
bc_2855 = Arr(((V)((ToNum(Add(GetI(GetC(s_2853, "b1", ref _ic2873[1347]), 0), GetI(GetC(s_2853, "b2", ref _ic2873[1348]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2853, "b1", ref _ic2873[1349]), 1), GetI(GetC(s_2853, "b2", ref _ic2873[1350]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2853, "b1", ref _ic2873[1351]), 2), GetI(GetC(s_2853, "b2", ref _ic2873[1352]), 2))) / 2D))));
t3_2856 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2883[209], Fn((V _arrowThis2881, int _argc2874, V k_2880, V _a2877, V _a2878, V _a2879, V[] _rest2875) => {
IC[] _ic2882 = _ic;
return Add(GetK(bc_2855, k_2880), ((V)(((ToNum(GetK(GetC(s_2853, "t", ref _ic2882[1353]), k_2880)) - ToNum(GetK(bc_2855, k_2880))) * grow_2688))));
}, 1, "", true));
q1_2857 = CallT(rot_2696, V.Undef, GetC(s_2853, "b1", ref _ic2873[1354]), GetC(s_2853, "hw", ref _ic2873[1355]));
q2_2858 = CallT(rot_2696, V.Undef, GetC(s_2853, "b2", ref _ic2873[1356]), GetC(s_2853, "hw", ref _ic2873[1357]));
qt_2859 = CallT(rot_2696, V.Undef, t3_2856, GetC(s_2853, "hw", ref _ic2873[1358]));
f_2860 = Call(fac_2697, V.Undef, GetC(s_2853, "n", ref _ic2873[1359]), GetC(s_2853, "hw", ref _ic2873[1360]));
k_2861 = (ToNum(GetC(s_2853, "len", ref _ic2873[1361])) / 10D);
wob_2862 = ((FdLibm.Sin(((ToNum(now_943) / 520D) + (ToNum(GetC(s_2853, "i", ref _ic2873[1362])) * 1.7))) * 0.25) * k_2861);
A1_2863 = Call(W2_2699, V.Undef, q1_2857.Get(0), q1_2857.Get(1));
A2_2864 = Call(W2_2699, V.Undef, q2_2858.Get(0), q2_2858.Get(1));
At_2865 = CallT(W2_2699, V.Undef, qt_2859.Get(0), qt_2859.Get(1));
{
double mx_2884 = 0;
double my_2885 = 0;
double ax_2886 = 0;
double ay_2887 = 0;
V al_2888 = default;
double px_2889 = 0;
double py_2890 = 0;
double hx_2891 = 0;
double hy_2892 = 0;
double dp_2893 = 0;
double need_2894 = 0;
mx_2884 = (ToNum(Add(GetI(A1_2863, 0), GetI(A2_2864, 0))) / 2D);
my_2885 = (ToNum(Add(GetI(A1_2863, 1), GetI(A2_2864, 1))) / 2D);
ax_2886 = (ToNum(At_2865.Get(0)) - mx_2884);
ay_2887 = (ToNum(At_2865.Get(1)) - my_2885);
al_2888 = (((V)(Hypot(ax_2886, ay_2887))) is var _t2895 && Truthy(_t2895) ? _t2895 : ((V)(1D)));
px_2889 = ((-ay_2887) / ToNum(al_2888));
py_2890 = (ax_2886 / ToNum(al_2888));
hx_2891 = ((ToNum(GetI(A2_2864, 0)) - ToNum(GetI(A1_2863, 0))) / 2D);
hy_2892 = ((ToNum(GetI(A2_2864, 1)) - ToNum(GetI(A1_2863, 1))) / 2D);
dp_2893 = ((hx_2891 * px_2889) + (hy_2892 * py_2890));
need_2894 = ((ToNum(GetC(s_2853, "w", ref _ic2873[1363])) * 0.8) - System.Math.Abs(dp_2893));
if ((need_2894 > 0D)) {
double sg_2896 = 0;
double nx_2897 = 0;
double ny_2898 = 0;
sg_2896 = ((dp_2893 < 0D) ? (-1D) : 1D);
nx_2897 = (hx_2891 + ((px_2889 * need_2894) * sg_2896));
ny_2898 = (hy_2892 + ((py_2890 * need_2894) * sg_2896));
A1_2863 = Arr(((V)((mx_2884 - nx_2897))), ((V)((my_2885 - ny_2898))));
A2_2864 = Arr(((V)((mx_2884 + nx_2897))), ((V)((my_2885 + ny_2898))));
}
}
tx_2866 = (ToNum(GetI(A2_2864, 0)) - ToNum(GetI(A1_2863, 0)));
ty_2867 = (ToNum(GetI(A2_2864, 1)) - ToNum(GetI(A1_2863, 1)));
tl_2868 = (((V)(Hypot(tx_2866, ty_2867))) is var _t2899 && Truthy(_t2899) ? _t2899 : ((V)(1D)));
Tp_2869 = Arr(Add(Add(At_2865.Get(0), ((V)(((ToNum(ed_2686) * 0.35) * k_2861)))), ((V)(((tx_2866 / ToNum(tl_2868)) * wob_2862)))), ((V)(((ToNum(At_2865.Get(1)) - ((ToNum(ld_2687) * 0.3) * k_2861)) + ((ty_2867 / ToNum(tl_2868)) * wob_2862)))));
vis_2870 = (System.Math.Abs((((ToNum(GetI(Tp_2869, 0)) - ToNum(GetI(A1_2863, 0))) * ty_2867) - ((ToNum(GetI(Tp_2869, 1)) - ToNum(GetI(A1_2863, 1))) * tx_2866))) / (ToNum(tl_2868) * Max(1D, (ToNum(GetC(s_2853, "len", ref _ic2873[1364])) * grow_2688))));
qc_2871 = new Tup(((V)((ToNum(Add(q1_2857.Get(0), q2_2858.Get(0))) / 2D))), ((V)((ToNum(Add(q1_2857.Get(1), q2_2858.Get(1))) / 2D))), ((V)((ToNum(Add(q1_2857.Get(2), q2_2858.Get(2))) / 2D))));
front_2872 = ((GtN(f_2860, 0.1) && GtN(qc_2871.Get(2), (ToNum(Call(surf_2700, V.Undef, qc_2871.Get(0), qc_2871.Get(1))) - 1.5))) ? V.True : V.False);
PushC(GetIdx(LS_2705, (Truthy(front_2872) ? 2D : (LtN(f_2860, (-0.01)) ? 0D : 1D))), ref _mc2883[210], Arr(((V)((ToNum(Add(qc_2871.Get(2), qt_2859.Get(2))) / 2D))), ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2698, V.Undef, A1_2863)).S(" L").V(Call(p2s_2698, V.Undef, Tp_2869)).S(" L").V(Call(p2s_2698, V.Undef, A2_2864)).End())), ((V)(H400(H394((vis_2870 * 3D)))))));
return default;
}, 1, "", true));
put_2706 = Fn((V _arrowThis2908, int _argc2900, V pool_2906, V list_2907, V _a2904, V _a2905, V[] _rest2901) => {
MC[] _mc2918 = _mc;
InvokeC(list_2907, "sort", ref _mc2918[212], Fn((V _arrowThis2917, int _argc2909, V a_2915, V b_2916, V _a2913, V _a2914, V[] _rest2910) => {
return ((V)((ToNum(GetI(a_2915, 0)) - ToNum(GetI(b_2916, 0)))));
}, 2, "", true));
InvokeC(pool_2906, "forEach", ref _mc2918[213], Fn((V _arrowThis2927, int _argc2919, V el_2925, V i_2926, V _a2923, V _a2924, V[] _rest2920) => {
IC[] _ic2931 = _ic;
V v_2928 = default;
V d_2929 = default;
V o_2930 = default;
v_2928 = GetK(list_2907, i_2926);
d_2929 = (Truthy(v_2928) ? GetI(v_2928, 1) : ((V)("")));
o_2930 = (Truthy(v_2928) ? GetI(v_2928, 2) : ((V)(1D)));
if (!SEq(GetC(el_2925, "_d", ref _ic2931[1366]), d_2929)) {
SetC(el_2925, "_d", d_2929, ref _ic2931[1367]);
Call(set_1003, V.Undef, el_2925, ((V)("d")), d_2929);
}
if (!SEq(GetC(el_2925, "_o", ref _ic2931[1368]), o_2930)) {
SetC(el_2925, "_o", o_2930, ref _ic2931[1369]);
Call(set_1003, V.Undef, el_2925, ((V)("stroke-opacity")), o_2930);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2706, V.Undef, GetC(GetC(E_946, "hog", ref _ic1027[1370]), "pre", ref _ic1027[1371]), GetI(LS_2705, 0));
Call(put_2706, V.Undef, GetC(GetC(E_946, "hog", ref _ic1027[1372]), "post", ref _ic1027[1373]), GetI(LS_2705, 1));
Call(put_2706, V.Undef, GetC(GetC(E_946, "hog", ref _ic1027[1374]), "fs", ref _ic1027[1375]), GetI(LS_2705, 2));
Call(set_1003, V.Undef, GetC(GetC(E_946, "hog", ref _ic1027[1376]), "domeB", ref _ic1027[1377]), ((V)("d")), ((V)(dB_2703.Str)));
Call(set_1003, V.Undef, GetC(GetC(E_946, "hog", ref _ic1027[1378]), "domeF", ref _ic1027[1379]), ((V)("d")), ((V)(dF_2704.Str)));
} else {
if (Truthy((GetC(E_946, "mane", ref _ic1027[1380]) is var _t2932 && !Truthy(_t2932) ? _t2932 : GetC(R_945, "spk", ref _ic1027[1381])))) {
V K_2933 = default;
V cx0_2934 = default;
V cy0_2935 = default;
double grow_2936 = 0;
V tris_2937 = default;
double cY_2938 = 0;
double sY_2939 = 0;
V rot_2940 = default;
V pth_2941 = default;
K_2933 = GetC(R_945, "spk", ref _ic1027[1382]);
{ V _t2942 = GetC(K_2933, "C", ref _ic1027[1383]);
{ V _t2943 = ListOf(_t2942);
{ V _t2944 = GetIdx(_t2943, 0D);
cx0_2934 = _t2944; }
{ V _t2945 = GetIdx(_t2943, 1D);
cy0_2935 = _t2945; }
} }
grow_2936 = (1D + (H396(ToNum(GetC(P_942, "wide", ref _ic1027[1384])), 0D, 1D) * 0.12));
tris_2937 = Arr();
cY_2938 = FdLibm.Cos(yh_959);
sY_2939 = FdLibm.Sin(yh_959);
rot_2940 = FnTup((V _arrowThis2953, int _argc2946, V v_2952, V _a2949, V _a2950, V _a2951, V[] _rest2947) => {
double x1_2954 = 0;
double z0_2955 = 0;
x1_2954 = ((ToNum(GetI(v_2952, 0)) * cY_2938) + (ToNum(GetI(v_2952, 2)) * sY_2939));
z0_2955 = (((-ToNum(GetI(v_2952, 0))) * sY_2939) + (ToNum(GetI(v_2952, 2)) * cY_2938));
return new Tup(((V)(x1_2954)), ((V)(((ToNum(GetI(v_2952, 1)) * cp_968) - (z0_2955 * sp_969)))), ((V)(((ToNum(GetI(v_2952, 1)) * sp_969) + (z0_2955 * cp_968)))));
return default;
}, 1, "", true);
{
foreach (V _k2956 in new JsIter(GetC(K_2933, "list", ref _ic1027[1385]))) {
V q_2957 = default;
q_2957 = _k2956;
double sT_2958 = 0;
double ct2_2959 = 0;
double st2_2960 = 0;
Tup d_2961 = default;
Tup tg_2962 = default;
V pr_2963 = default;
sT_2958 = FdLibm.Sin(ToNum(GetC(q_2957, "th", ref _ic1027[1386])));
ct2_2959 = FdLibm.Cos(ToNum(GetC(q_2957, "t", ref _ic1027[1387])));
st2_2960 = FdLibm.Sin(ToNum(GetC(q_2957, "t", ref _ic1027[1388])));
d_2961 = CallT(rot_2940, V.Undef, Arr(((V)((sT_2958 * ct2_2959))), ((V)((sT_2958 * st2_2960))), ((V)((-FdLibm.Cos(ToNum(GetC(q_2957, "th", ref _ic1027[1389]))))))));
tg_2962 = CallT(rot_2940, V.Undef, (Truthy(GetC(q_2957, "th", ref _ic1027[1390])) ? Arr(((V)((-st2_2960))), ((V)(ct2_2959)), ((V)(0D))) : Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))));
pr_2963 = FnTup((V _arrowThis2972, int _argc2964, V rr_2970, V ww_2971, V _a2968, V _a2969, V[] _rest2965) => {
return CallT(headT_987, V.Undef, Add(Add(cx0_2934, ((V)((ToNum(d_2961.Get(0)) * ToNum(rr_2970))))), ((V)((ToNum(tg_2962.Get(0)) * ToNum(ww_2971))))), Add(Add(cy0_2935, ((V)((ToNum(d_2961.Get(1)) * ToNum(rr_2970))))), ((V)((ToNum(tg_2962.Get(1)) * ToNum(ww_2971))))));
}, 2, "", true);
PushC(tris_2937, ref _mc1258[214], Arr(d_2961.Get(2), Call(pr_2963, V.Undef, ((V)((ToNum(GetC(K_2933, "rb", ref _ic1027[1391])) * 0.9))), GetC(K_2933, "w", ref _ic1027[1392])), Call(pr_2963, V.Undef, ((V)((ToNum(GetC(K_2933, "rt", ref _ic1027[1393])) * grow_2936))), ((V)(0D))), Call(pr_2963, V.Undef, ((V)((ToNum(GetC(K_2933, "rb", ref _ic1027[1394])) * 0.9))), ((V)((-ToNum(GetC(K_2933, "w", ref _ic1027[1395]))))))));
}
}
InvokeC(tris_2937, "sort", ref _mc1258[215], Fn((V _arrowThis2981, int _argc2973, V a_2979, V b_2980, V _a2977, V _a2978, V[] _rest2974) => {
return ((V)((ToNum(GetI(a_2979, 0)) - ToNum(GetI(b_2980, 0)))));
}, 2, "", true));
pth_2941 = Fn((V _arrowThis2989, int _argc2982, V L_2988, V _a2985, V _a2986, V _a2987, V[] _rest2983) => {
MC[] _mc3006 = _mc;
return InvokeC(InvokeC(L_2988, "map", ref _mc3006[216], Fn((V _arrowThis3005, int _argc2990, V _a2992, V _a2993, V _a2994, V _a2995, V[] _rest2991) => {
V z_2998 = default;
V a_3000 = default;
V b_3002 = default;
V c_3004 = default;
{ V _t2996 = ListOf(_a2992);
{ V _t2997 = GetIdx(_t2996, 0D);
z_2998 = _t2997; }
{ V _t2999 = GetIdx(_t2996, 1D);
a_3000 = _t2999; }
{ V _t3001 = GetIdx(_t2996, 2D);
b_3002 = _t3001; }
{ V _t3003 = GetIdx(_t2996, 3D);
c_3004 = _t3003; }
}
return ((V)(JsStrBuf.Begin().S("M").N(H400(ToNum(GetI(a_3000, 0)))).S(" ").N(H400(ToNum(GetI(a_3000, 1)))).S(" L").N(H400(ToNum(GetI(b_3002, 0)))).S(" ").N(H400(ToNum(GetI(b_3002, 1)))).S(" L").N(H400(ToNum(GetI(c_3004, 0)))).S(" ").N(H400(ToNum(GetI(c_3004, 1)))).S("Z").End()));
}, 1, "", true)), "join", ref _mc3006[217], ((V)(" ")));
}, 1, "", true);
Call(set_1003, V.Undef, GetC(E_946, "mane", ref _ic1027[1396]), ((V)("d")), Call(pth_2941, V.Undef, InvokeC(tris_2937, "filter", ref _mc1258[218], Fn((V _arrowThis3014, int _argc3007, V t_3013, V _a3010, V _a3011, V _a3012, V[] _rest3008) => {
return (LtN(GetI(t_3013, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
if (Truthy(GetC(E_946, "maneF", ref _ic1027[1397]))) {
Call(set_1003, V.Undef, GetC(E_946, "maneF", ref _ic1027[1398]), ((V)("d")), Call(pth_2941, V.Undef, InvokeC(tris_2937, "filter", ref _mc1258[219], Fn((V _arrowThis3022, int _argc3015, V t_3021, V _a3018, V _a3019, V _a3020, V[] _rest3016) => {
return (GeN(GetI(t_3021, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
}
} else {
if (Truthy(GetC(E_946, "mane", ref _ic1027[1399]))) {
double k_3023 = 0;
double rp_3024 = 0;
double tt_3025 = 0;
V HC_3026 = default;
V T_3027 = default;
k_3023 = ((1D + (H396(ToNum(GetC(P_942, "wide", ref _ic1027[1400])), 0D, 1D) * 0.1)) + (Max(0D, sq_975) * 0.05));
rp_3024 = (0.025 + (H396(ToNum(GetC(P_942, "wide", ref _ic1027[1401])), 0D, 1D) * 0.05));
tt_3025 = (ToNum(now_943) / 260D);
HC_3026 = (GetC(GetC(D_944, "mane", ref _ic1027[1402]), "c", ref _ic1027[1403]) is var _t3028 && Truthy(_t3028) ? _t3028 : Arr(HX_949, HY_950));
T_3027 = (SEqS(GetC(GetC(D_944, "mane", ref _ic1027[1404]), "mode", ref _ic1027[1405]), "body") ? glob_981 : headT_987);
Call(set_1003, V.Undef, GetC(E_946, "mane", ref _ic1027[1406]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "mane", ref _ic1027[1407]), FnTup((V _arrowThis3037, int _argc3029, V x_3035, V y_3036, V _a3033, V _a3034, V[] _rest3030) => {
IC[] _ic3042 = _ic;
double dx_3038 = 0;
double dy_3039 = 0;
double th_3040 = 0;
double m_3041 = 0;
dx_3038 = (ToNum(x_3035) - ToNum(GetI(HC_3026, 0)));
dy_3039 = (ToNum(y_3036) - ToNum(GetI(HC_3026, 1)));
th_3040 = FdLibm.Atan2(dy_3039, dx_3038);
m_3041 = (k_3023 * (1D + ((rp_3024 * H396(ToNum(GetC(P_942, "wide", ref _ic3042[1408])), 0D, 1D)) * FdLibm.Sin((th_3040 * 7D)))));
return CallT(T_3027, V.Undef, Add(GetI(HC_3026, 0), ((V)((dx_3038 * m_3041)))), Add(GetI(HC_3026, 1), ((V)((dy_3039 * m_3041)))));
return default;
}, 2, "", true)));
}
}
}
}
InvokeC((GetC(E_946, "hx", ref _ic1027[1410]) is var _t3053 && Truthy(_t3053) ? _t3053 : Arr()), "forEach", ref _mc1258[220], Fn((V _arrowThis3051, int _argc3043, V el_3049, V i_3050, V _a3047, V _a3048, V[] _rest3044) => {
IC[] _ic3052 = _ic;
return Call(set_1003, V.Undef, el_3049, ((V)("d")), Call(toD_27, V.Undef, GetK(GetC(R_945, "hx", ref _ic3052[1409]), i_3050), wrapF_993));
}, 2, "", true));
if (Truthy(GetLen(GetC(E_946, "crown", ref _ic1027[1411])))) {
double ang_3054 = 0;
V bx_3055 = default;
V by_3056 = default;
double c_3057 = 0;
double sn_3058 = 0;
ang_3054 = (((((ToNum(GetC(P_942, "earR", ref _ic1027[1412])) - ToNum(GetC(P_942, "earL", ref _ic1027[1413]))) * 0.25) - (ToNum((GetC(I_941, "ed", ref _ic1027[1414]) is var _t3059 && Truthy(_t3059) ? _t3059 : ((V)(0D)))) * 2.5)) + (ToNum(GetC(P_942, "htilt", ref _ic1027[1415])) * 0.3)) * D2R_11);
{ V _t3060 = GetC(D_944, "crownBase", ref _ic1027[1416]);
{ V _t3061 = ListOf(_t3060);
{ V _t3062 = GetIdx(_t3061, 0D);
bx_3055 = _t3062; }
{ V _t3063 = GetIdx(_t3061, 1D);
by_3056 = _t3063; }
} }
c_3057 = FdLibm.Cos(ang_3054);
sn_3058 = FdLibm.Sin(ang_3054);
InvokeC(GetC(E_946, "crown", ref _ic1027[1421]), "forEach", ref _mc1258[221], Fn((V _arrowThis3072, int _argc3064, V el_3070, V i_3071, V _a3068, V _a3069, V[] _rest3065) => {
IC[] _ic3073 = _ic;
return Call(set_1003, V.Undef, el_3070, ((V)("d")), Call(toD_27, V.Undef, GetK(GetC(R_945, "crown", ref _ic3073[1417]), i_3071), FnTup((V _arrowThis3082, int _argc3074, V x_3080, V y_3081, V _a3078, V _a3079, V[] _rest3075) => {
IC[] _ic3085 = _ic;
double vx_3083 = 0;
double vy_3084 = 0;
vx_3083 = (ToNum(x_3080) - ToNum(bx_3055));
vy_3084 = (ToNum(y_3081) - ToNum(by_3056));
return CallT(sph_989, V.Undef, ((V)((ToNum(Add(bx_3055, ((V)((vx_3083 * c_3057))))) - (vy_3084 * sn_3058)))), Add(Add(Add(Add(by_3056, ((V)((vx_3083 * sn_3058)))), ((V)((vy_3084 * c_3057)))), ((V)((Min(0D, sq_975) * 2D)))), (GetC(D_944, "crownDy", ref _ic3085[1418]) is var _t3086 && Truthy(_t3086) ? _t3086 : ((V)(0D)))), (!GetC(D_944, "crownZ", ref _ic3085[1420]).IsNullish ? GetC(D_944, "crownZ", ref _ic3085[1419]) : ((V)((-3D)))));
return default;
}, 2, "", true)));
}, 2, "", true));
}
if (Truthy(GetLen(GetC(E_946, "pup", ref _ic1027[1422])))) {
V pcx_3087 = default;
V pcy_3088 = default;
V pr_3089 = default;
V BX_3090 = default;
V BY_3091 = default;
V BW_3092 = default;
V BH_3093 = default;
double t_3094 = 0;
double pdt_3095 = 0;
double pj_3096 = 0;
double fb_3097 = 0;
double td_3098 = 0;
double tl_3099 = 0;
double ca_3100 = 0;
double sa_3101 = 0;
double sq_3102 = 0;
double bl_3103 = 0;
{ V _t3104 = (GetC(D_944, "pupC", ref _ic1027[1423]) is var _t3105 && Truthy(_t3105) ? _t3105 : Arr(((V)(50D)), ((V)(71D)), ((V)(11D))));
{ V _t3106 = ListOf(_t3104);
{ V _t3107 = GetIdx(_t3106, 0D);
pcx_3087 = _t3107; }
{ V _t3108 = GetIdx(_t3106, 1D);
pcy_3088 = _t3108; }
{ V _t3109 = GetIdx(_t3106, 2D);
pr_3089 = _t3109; }
} }
{ V _t3110 = GetC(D_944, "body", ref _ic1027[1424]);
{ V _t3111 = ListOf(_t3110);
{ V _t3112 = GetIdx(_t3111, 0D);
BX_3090 = _t3112; }
{ V _t3113 = GetIdx(_t3111, 1D);
BY_3091 = _t3113; }
{ V _t3114 = GetIdx(_t3111, 2D);
BW_3092 = _t3114; }
{ V _t3115 = GetIdx(_t3111, 3D);
BH_3093 = _t3115; }
} }
t_3094 = (ToNum(now_943) / 1000D);
pdt_3095 = (Truthy(GetC(I_941, "pjT", ref _ic1027[1426])) ? Min(0.05, ((ToNum(now_943) - ToNum(GetC(I_941, "pjT", ref _ic1027[1425]))) / 1000D)) : 0.016);
SetC(I_941, "pjT", now_943, ref _ic1027[1427]);
SetC(I_941, "pj", Add((GetC(I_941, "pj", ref _ic1027[1428]) is var _t3116 && Truthy(_t3116) ? _t3116 : ((V)(0D))), ((V)((((Truthy(InvokeC(NewRegExp(RX4, "dance", ""), "test", ref _mc1258[222], GetC(GetC(I_941, "cur", ref _ic1027[1429]), "name", ref _ic1027[1430]))) ? 1D : 0D) - ToNum((GetC(I_941, "pj", ref _ic1027[1431]) is var _t3117 && Truthy(_t3117) ? _t3117 : ((V)(0D))))) * Min(1D, (pdt_3095 * 5D)))))), ref _ic1027[1432]);
pj_3096 = H394(ToNum(GetC(I_941, "pj", ref _ic1027[1433])));
fb_3097 = (ToNum(Add(pcy_3088, pr_3089)) - 1D);
td_3098 = ((((FdLibm.Sin((t_3094 * 1.3)) * 6D) * (1D - pj_3096)) + ((FdLibm.Sin(((t_3094 * System.Math.PI) * 2D)) * 9D) * pj_3096)) + (H396(ToNum((GetC(I_941, "ed", ref _ic1027[1434]) is var _t3118 && Truthy(_t3118) ? _t3118 : ((V)(0D)))), (-4D), 4D) * 2D));
tl_3099 = (td_3098 * D2R_11);
ca_3100 = FdLibm.Cos(tl_3099);
sa_3101 = FdLibm.Sin(tl_3099);
sq_3102 = ((((FdLibm.Sin((t_3094 * 2.6)) * 0.03) * (1D - pj_3096)) - ((H396(ToNum((GetC(P_942, "sq", ref _ic1027[1435]) is var _t3119 && Truthy(_t3119) ? _t3119 : ((V)(0D)))), (-0.3), 0.3) * 0.7) * pj_3096)) + (H396(ToNum((GetC(I_941, "ld", ref _ic1027[1436]) is var _t3120 && Truthy(_t3120) ? _t3120 : ((V)(0D)))), (-6D), 6D) * 0.008));
bl_3103 = (((ToNum(now_943) % 3400D) < 150D) ? 0.12 : 1D);
InvokeC(GetC(E_946, "pup", ref _ic1027[1467]), "forEach", ref _mc1258[223], Fn((V _arrowThis3129, int _argc3121, V el_3127, V i_3128, V _a3125, V _a3126, V[] _rest3122) => {
IC[] _ic3135 = _ic;
V h_3130 = default;
double ea_3131 = 0;
double ec_3132 = 0;
double es_3133 = 0;
double cs_3134 = 0;
h_3130 = GetK(GetC(D_944, "pup", ref _ic3135[1437]), i_3128);
ea_3131 = (Truthy(GetC(h_3130, "ear", ref _ic3135[1440])) ? ((((-ToNum(GetI(GetC(h_3130, "ear", ref _ic3135[1438]), 2))) * (((5D + ((FdLibm.Sin(((t_3094 * 2.6) - 0.9)) * 5D) * (1D - pj_3096))) + ((System.Math.Abs(FdLibm.Sin((((t_3094 * System.Math.PI) * 2D) - 0.6))) * 16D) * pj_3096)) + (H396(ToNum((GetC(I_941, "ld", ref _ic3135[1439]) is var _t3136 && Truthy(_t3136) ? _t3136 : ((V)(0D)))), (-6D), 6D) * 1.2))) * D2R_11) - ((td_3098 * 0.5) * D2R_11)) : 0D);
ec_3132 = FdLibm.Cos(ea_3131);
es_3133 = FdLibm.Sin(ea_3131);
cs_3134 = (Truthy(GetC(h_3130, "cheek", ref _ic3135[1441])) ? (1D + (pj_3096 * 0.18)) : 1D);
if (Truthy((((GetC(h_3130, "shine", ref _ic3135[1442]) is var _t3137 && Truthy(_t3137) ? _t3137 : GetC(h_3130, "mouthLine", ref _ic3135[1443])) is var _t3138 && Truthy(_t3138) ? _t3138 : GetC(h_3130, "joy", ref _ic3135[1444])) is var _t3139 && Truthy(_t3139) ? _t3139 : GetC(h_3130, "cheek", ref _ic3135[1445])))) {
Call(set_1003, V.Undef, el_3127, ((V)("opacity")), ((V)(H400((Truthy(GetC(h_3130, "joy", ref _ic3135[1449])) ? pj_3096 : (Truthy(GetC(h_3130, "cheek", ref _ic3135[1448])) ? Min(1D, ToNum(Add((GetC(h_3130, "op", ref _ic3135[1446]) is var _t3140 && Truthy(_t3140) ? _t3140 : ((V)(1D))), ((V)((pj_3096 * 0.4)))))) : (ToNum((GetC(h_3130, "op", ref _ic3135[1447]) is var _t3141 && Truthy(_t3141) ? _t3141 : ((V)(1D)))) * (1D - pj_3096))))))));
}
Call(set_1003, V.Undef, el_3127, ((V)("d")), Call(toD_27, V.Undef, GetK(GetC(R_945, "pup", ref _ic3135[1450]), i_3128), FnTup((V _arrowThis3150, int _argc3142, V x_3148, V y_3149, V _a3146, V _a3147, V[] _rest3143) => {
IC[] _ic3160 = _ic;
double u0_3151 = 0;
double v0_3152 = 0;
double zp_3153 = 0;
double p_3154 = 0;
double q_3155 = 0;
double dx_3156 = 0;
double v_3157 = 0;
double wc_3158 = 0;
double zb_3159 = 0;
if (Truthy(GetC(h_3130, "eye", ref _ic3160[1451]))) {
double dy_3161 = 0;
dy_3161 = (ToNum(y_3149) - ToNum(GetI(GetC(h_3130, "eye", ref _ic3160[1452]), 1)));
y_3149 = ((V)(((ToNum(GetI(GetC(h_3130, "eye", ref _ic3160[1453]), 1)) - (pj_3096 * 0.5)) + (dy_3161 * ((dy_3161 > 0D) ? (bl_3103 * (1D - (1.75 * pj_3096))) : bl_3103)))));
}
if (Truthy(GetC(h_3130, "joy", ref _ic3160[1454]))) {
y_3149 = Add(GetI(GetC(h_3130, "joy", ref _ic3160[1455]), 1), ((V)(((ToNum(y_3149) - ToNum(GetI(GetC(h_3130, "joy", ref _ic3160[1456]), 1))) * Max(0.05, pj_3096)))));
}
if (Truthy(GetC(h_3130, "cheek", ref _ic3160[1457]))) {
x_3148 = Add(GetI(GetC(h_3130, "cheek", ref _ic3160[1458]), 0), ((V)(((ToNum(x_3148) - ToNum(GetI(GetC(h_3130, "cheek", ref _ic3160[1459]), 0))) * cs_3134))));
y_3149 = Add(GetI(GetC(h_3130, "cheek", ref _ic3160[1460]), 1), ((V)(((ToNum(y_3149) - ToNum(GetI(GetC(h_3130, "cheek", ref _ic3160[1461]), 1))) * cs_3134))));
}
if (Truthy(GetC(h_3130, "ear", ref _ic3160[1462]))) {
double p_3162 = 0;
double q_3163 = 0;
p_3162 = (ToNum(x_3148) - ToNum(GetI(GetC(h_3130, "ear", ref _ic3160[1463]), 0)));
q_3163 = (ToNum(y_3149) - ToNum(GetI(GetC(h_3130, "ear", ref _ic3160[1464]), 1)));
x_3148 = ((V)((ToNum(Add(GetI(GetC(h_3130, "ear", ref _ic3160[1465]), 0), ((V)((p_3162 * ec_3132))))) - (q_3163 * es_3133))));
y_3149 = Add(Add(GetI(GetC(h_3130, "ear", ref _ic3160[1466]), 1), ((V)((p_3162 * es_3133)))), ((V)((q_3163 * ec_3132))));
}
u0_3151 = (ToNum(x_3148) - ToNum(pcx_3087));
v0_3152 = (ToNum(y_3149) - ToNum(pcy_3088));
zp_3153 = ((System.Math.Sqrt(Max(0D, (1D - (((u0_3151 * u0_3151) + (v0_3152 * v0_3152)) / (ToNum(pr_3089) * ToNum(pr_3089)))))) * ToNum(pr_3089)) * 0.5);
x_3148 = Add(pcx_3087, ((V)((u0_3151 * (1D - (sq_3102 * 0.5))))));
y_3149 = ((V)((fb_3097 + ((ToNum(y_3149) - fb_3097) * (1D + sq_3102)))));
p_3154 = (ToNum(x_3148) - ToNum(pcx_3087));
q_3155 = (ToNum(y_3149) - fb_3097);
x_3148 = ((V)((ToNum(Add(pcx_3087, ((V)((p_3154 * ca_3100))))) - (q_3155 * sa_3101))));
y_3149 = ((V)(((fb_3097 + (p_3154 * sa_3101)) + (q_3155 * ca_3100))));
dx_3156 = (ToNum(x_3148) - ToNum(BX_3090));
v_3157 = H396(((ToNum(y_3149) - ToNum(BY_3091)) / ToNum(BH_3093)), (-1D), 1D);
wc_3158 = (ToNum(BW_3092) * System.Math.Sqrt((1D - ((v_3157 * v_3157) * 0.36))));
zb_3159 = System.Math.Sqrt(Max(0D, ((wc_3158 * wc_3158) - (dx_3156 * dx_3156))));
return CallT(glob_981, V.Undef, Add(Add(BX_3090, ((V)((dx_3156 * cyb_964)))), ((V)(((zb_3159 + zp_3153) * syb_965)))), y_3149);
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
Call(set_1003, V.Undef, GetC(GetC(I_941, "pg", ref _ic1027[1468]), "pup", ref _ic1027[1469]), ((V)("opacity")), ((V)(H400(H394(((cyb_964 + 0.15) / 0.35))))));
}
if (Truthy(GetC(E_946, "cr", ref _ic1027[1470]))) {
V C_3164 = default;
V Q_3165 = default;
double N_3166 = 0;
V W_3167 = default;
V ty_3168 = default;
V keys2_3169 = default;
V RB_3170 = default;
V rS_3171 = default;
V pt_3172 = default;
V dep_3173 = default;
V P2_3174 = default;
V hx_3175 = default;
V cD_3176 = default;
V cB_3177 = default;
V cL_3178 = default;
V mix_3179 = default;
V vis_3180 = default;
double k0_3181 = 0;
V run_3182 = default;
V line_3183 = default;
Call(set_1003, V.Undef, GetI(GetC(GetC(E_946, "cr", ref _ic1027[1471]), "mk", ref _ic1027[1472]), 0), ((V)("d")), InvokeC(GetC(E_946, "body", ref _ic1027[1473]), "getAttribute", ref _mc1258[224], ((V)("d"))));
Call(set_1003, V.Undef, GetI(GetC(GetC(E_946, "cr", ref _ic1027[1474]), "mk", ref _ic1027[1475]), 1), ((V)("d")), skD_1006);
C_3164 = GetC(GetC(D_944, "collar", ref _ic1027[1476]), "ring", ref _ic1027[1477]);
Q_3165 = GetC(E_946, "cr", ref _ic1027[1478]);
N_3166 = 48D;
W_3167 = GetC(C_3164, "w", ref _ic1027[1479]);
ty_3168 = Fn((V _arrowThis3191, int _argc3184, V t_3190, V _a3187, V _a3188, V _a3189, V[] _rest3185) => {
IC[] _ic3193 = _ic;
double c_3192 = 0;
c_3192 = FdLibm.Cos(ToNum(t_3190));
return Add(GetC(C_3164, "ys", ref _ic3193[1480]), ((V)(((ToNum(((c_3192 >= 0D) ? GetC(C_3164, "af", ref _ic3193[1481]) : GetC(C_3164, "ab", ref _ic3193[1482]))) * c_3192) * c_3192))));
return default;
}, 1, "", true);
keys2_3169 = keys_1009;
SetC(keys2_3169, "collar", ((V)(1.5)), ref _ic1027[1483]);
RB_3170 = GetC(D_944, "body", ref _ic1027[1484]);
rS_3171 = Fn((V _arrowThis3201, int _argc3194, V y_3200, V _a3197, V _a3198, V _a3199, V[] _rest3195) => {
IC[] _ic3204 = _ic;
double a_3202 = 0;
double b_3203 = 0;
a_3202 = ((ToNum(y_3200) - ToNum(HY_950)) / ToNum(SRY_954));
b_3203 = ((ToNum(y_3200) - ToNum(GetI(RB_3170, 1))) / ToNum(GetI(RB_3170, 3)));
return Add(((V)(Max((((a_3202 * a_3202) < 1D) ? (ToNum(SR_952) * System.Math.Sqrt((1D - (a_3202 * a_3202)))) : 0D), (((b_3203 * b_3203) < 1D) ? (ToNum(GetI(RB_3170, 2)) * System.Math.Sqrt((1D - (b_3203 * b_3203)))) : 0D)))), (GetC(C_3164, "pad", ref _ic3204[1485]) is var _t3205 && Truthy(_t3205) ? _t3205 : ((V)(0.25))));
return default;
}, 1, "", true);
pt_3172 = FnTup((V _arrowThis3214, int _argc3206, V t_3212, V dy_3213, V _a3210, V _a3211, V[] _rest3207) => {
V y_3215 = default;
V r_3216 = default;
y_3215 = Add(Call(ty_3168, V.Undef, t_3212), dy_3213);
r_3216 = Call(rS_3171, V.Undef, y_3215);
return CallT(byw_1001, V.Undef, ((V)((50D + (ToNum(r_3216) * FdLibm.Sin(ToNum(t_3212)))))), y_3215, ((V)((ToNum(r_3216) * FdLibm.Cos(ToNum(t_3212))))));
return default;
}, 2, "", true);
dep_3173 = Fn((V _arrowThis3224, int _argc3217, V t_3223, V _a3220, V _a3221, V _a3222, V[] _rest3218) => {
IC[] _ic3225 = _ic;
return ((V)(((((-ToNum(GetC(C_3164, "rx", ref _ic3225[1486]))) * FdLibm.Sin(ToNum(t_3223))) * syb_965) + ((ToNum(GetC(C_3164, "rz", ref _ic3225[1487])) * FdLibm.Cos(ToNum(t_3223))) * cyb_964))));
}, 1, "", true);
P2_3174 = Fn((V _arrowThis3233, int _argc3226, V q_3232, V _a3229, V _a3230, V _a3231, V[] _rest3227) => {
return ((V)(JsStrBuf.Begin().N(H400(ToNum(GetI(q_3232, 0)))).S(" ").N(H400(ToNum(GetI(q_3232, 1)))).End()));
}, 1, "", true);
hx_3175 = FnTup((V _arrowThis3241, int _argc3234, V c_3240, V _a3237, V _a3238, V _a3239, V[] _rest3235) => {
MC[] _mc3242 = _mc;
return new Tup(((V)(ParseInt(InvokeC(c_3240, "slice", ref _mc3242[225], ((V)(1D)), ((V)(3D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3240, "slice", ref _mc3242[226], ((V)(3D)), ((V)(5D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3240, "slice", ref _mc3242[227], ((V)(5D)), ((V)(7D))), ((V)(16D))))));
}, 1, "", true);
cD_3176 = Call(hx_3175, V.Undef, GetC(C_3164, "dark", ref _ic1027[1488]));
cB_3177 = Call(hx_3175, V.Undef, GetC(GetC(D_944, "collar", ref _ic1027[1489]), "fill", ref _ic1027[1490]));
cL_3178 = Call(hx_3175, V.Undef, GetC(C_3164, "light", ref _ic1027[1491]));
mix_3179 = Fn((V _arrowThis3252, int _argc3243, V a_3249, V b_3250, V f_3251, V _a3248, V[] _rest3244) => {
MC[] _mc3262 = _mc;
return InvokeC(a_3249, "map", ref _mc3262[228], Fn((V _arrowThis3261, int _argc3253, V v_3259, V i_3260, V _a3257, V _a3258, V[] _rest3254) => {
return ((V)(Round(ToNum(Add(v_3259, ((V)(((ToNum(GetK(b_3250, i_3260)) - ToNum(v_3259)) * ToNum(f_3251)))))))));
}, 2, "", true));
}, 3, "", true);
vis_3180 = Arr();
{
double i_3263 = 0;
i_3263 = 0D;
while (true) {
if (!((i_3263 < N_3166))) break;
double t0_3265 = 0;
double t1_3266 = 0;
double tm_3267 = 0;
V seg_3268 = default;
double nx_3269 = 0;
double nz_3270 = 0;
double lam_3271 = 0;
V col_3272 = default;
V cs_3273 = default;
t0_3265 = ((i_3263 / N_3166) * TAU_12);
t1_3266 = (((i_3263 + 1D) / N_3166) * TAU_12);
tm_3267 = ((t0_3265 + t1_3266) / 2D);
seg_3268 = GetIdx(GetC(Q_3165, "segs", ref _ic1027[1492]), i_3263);
if (LeN(Call(dep_3173, V.Undef, ((V)(tm_3267))), 0D)) {
InvokeC(seg_3268, "setAttribute", ref _mc1258[229], ((V)("d")), ((V)("")));
goto _cont3264;
}
PushC(vis_3180, ref _mc1258[230], ((V)(i_3263)));
nx_3269 = ((FdLibm.Sin(tm_3267) * cyb_964) + (FdLibm.Cos(tm_3267) * syb_965));
nz_3270 = (((-FdLibm.Sin(tm_3267)) * syb_965) + (FdLibm.Cos(tm_3267) * cyb_964));
lam_3271 = H396(((((-0.42) * nx_3269) + (0.9 * nz_3270)) / 0.993), 0D, 1D);
col_3272 = ((lam_3271 < 0.6) ? Call(mix_3179, V.Undef, cD_3176, cB_3177, ((V)((lam_3271 / 0.6)))) : Call(mix_3179, V.Undef, cB_3177, cL_3178, ((V)((((lam_3271 - 0.6) / 0.4) * 0.45)))));
cs_3273 = ((V)(JsStrBuf.Begin().S("rgb(").V(InvokeC(col_3272, "join", ref _mc1258[231], ((V)(",")))).S(")").End()));
Call(set_1003, V.Undef, seg_3268, ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3172, V.Undef, ((V)(t0_3265)), ((V)(0D))), Call(pt_3172, V.Undef, ((V)(t1_3266)), ((V)(0D))), Call(pt_3172, V.Undef, ((V)(t1_3266)), W_3167), Call(pt_3172, V.Undef, ((V)(t0_3265)), W_3167)), "map", ref _mc1258[232], P2_3174), "join", ref _mc1258[233], ((V)("L")))).S("Z").End())));
Call(set_1003, V.Undef, seg_3268, ((V)("fill")), cs_3273);
Call(set_1003, V.Undef, seg_3268, ((V)("stroke")), cs_3273);
_cont3264: ;
i_3263++;
}
}
k0_3181 = 0D;
{
double j_3274 = 0;
j_3274 = 0D;
while (true) {
if (!(Lt(((V)(j_3274)), GetLen(vis_3180)))) break;
if (!SEqN(GetIdx(vis_3180, ((ToNum(Add(((V)(j_3274)), GetLen(vis_3180))) - 1D) % ToNum(GetLen(vis_3180)))), ((ToNum(Add(GetIdx(vis_3180, j_3274), ((V)(N_3166)))) - 1D) % N_3166))) {
k0_3181 = j_3274;
break;
}
j_3274++;
}
}
run_3182 = InvokeC(InvokeC(vis_3180, "slice", ref _mc1258[235], ((V)(k0_3181))), "concat", ref _mc1258[236], InvokeC(vis_3180, "slice", ref _mc1258[234], ((V)(0D)), ((V)(k0_3181))));
line_3183 = Fn((V _arrowThis3283, int _argc3276, V dy_3282, V _a3279, V _a3280, V _a3281, V[] _rest3277) => {
MC[] _mc3292 = _mc;
return ((V)((Truthy(GetLen(run_3182)) ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(run_3182, "map", ref _mc3292[237], Fn((V _arrowThis3291, int _argc3284, V i_3290, V _a3287, V _a3288, V _a3289, V[] _rest3285) => {
return Call(P2_3174, V.Undef, Call(pt_3172, V.Undef, ((V)(((ToNum(i_3290) / N_3166) * TAU_12))), dy_3282));
}, 1, "", true)), "concat", ref _mc3292[238], Arr(Call(P2_3174, V.Undef, Call(pt_3172, V.Undef, ((V)(((ToNum(Add(GetIdx(run_3182, (ToNum(GetLen(run_3182)) - 1D)), ((V)(1D)))) / N_3166) * TAU_12))), dy_3282)))), "join", ref _mc3292[239], ((V)("L")))).End() : "")));
}, 1, "", true);
Call(set_1003, V.Undef, GetC(Q_3165, "sh", ref _ic1027[1493]), ((V)("d")), Call(line_3183, V.Undef, Add(W_3167, ((V)(0.7)))));
Call(set_1003, V.Undef, GetC(Q_3165, "hl", ref _ic1027[1494]), ((V)("d")), Call(line_3183, V.Undef, ((V)(0.45))));
Call(set_1003, V.Undef, GetC(Q_3165, "lo", ref _ic1027[1495]), ((V)("d")), Call(line_3183, V.Undef, ((V)((ToNum(W_3167) - 0.35)))));
Call(set_1003, V.Undef, GetC(Q_3165, "st", ref _ic1027[1496]), ((V)("d")), Call(line_3183, V.Undef, ((V)((ToNum(W_3167) * 0.5)))));
{
V db_3293 = default;
double o_3294 = 0;
double d1_3295 = 0;
double d2_3296 = 0;
V Bq_3297 = default;
db_3293 = Call(dep_3173, V.Undef, ((V)(System.Math.PI)));
o_3294 = H394(((ToNum(db_3293) - 5D) / 5D));
d1_3295 = (2.4 / ToNum(GetC(C_3164, "rz", ref _ic1027[1497])));
d2_3296 = (1.25 / ToNum(GetC(C_3164, "rz", ref _ic1027[1498])));
Bq_3297 = Fn((V _arrowThis3307, int _argc3298, V a_3304, V y0_3305, V y1_3306, V _a3303, V[] _rest3299) => {
MC[] _mc3308 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3172, V.Undef, ((V)((System.Math.PI - ToNum(a_3304)))), y0_3305), Call(pt_3172, V.Undef, Add(((V)(System.Math.PI)), a_3304), y0_3305), Call(pt_3172, V.Undef, Add(((V)(System.Math.PI)), a_3304), y1_3306), Call(pt_3172, V.Undef, ((V)((System.Math.PI - ToNum(a_3304)))), y1_3306)), "map", ref _mc3308[240], P2_3174), "join", ref _mc3308[241], ((V)("L")))).S("Z").End()));
}, 3, "", true);
if ((o_3294 > 0.01)) {
Call(set_1003, V.Undef, GetC(Q_3165, "bk", ref _ic1027[1499]), ((V)("d")), Call(Bq_3297, V.Undef, ((V)(d1_3295)), ((V)((-0.9))), Add(W_3167, ((V)(0.9)))));
Call(set_1003, V.Undef, GetC(Q_3165, "bki", ref _ic1027[1500]), ((V)("d")), Call(Bq_3297, V.Undef, ((V)(d2_3296)), ((V)(0.25)), ((V)((ToNum(W_3167) - 0.25)))));
Call(set_1003, V.Undef, GetC(Q_3165, "bkp", ref _ic1027[1501]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(P2_3174, V.Undef, Call(pt_3172, V.Undef, ((V)((System.Math.PI - d2_3296))), ((V)((ToNum(W_3167) / 2D)))))).S("L").V(Call(P2_3174, V.Undef, Call(pt_3172, V.Undef, ((V)((System.Math.PI + (d1_3295 * 0.15)))), ((V)((ToNum(W_3167) / 2D)))))).End())));
} else {
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1258[242], Fn((V _arrowThis3316, int _argc3309, V k_3315, V _a3312, V _a3313, V _a3314, V[] _rest3310) => {
return Call(set_1003, V.Undef, GetK(Q_3165, k_3315), ((V)("d")), ((V)("")));
}, 1, "", true));
}
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1258[243], Fn((V _arrowThis3324, int _argc3317, V k_3323, V _a3320, V _a3321, V _a3322, V[] _rest3318) => {
return Call(set_1003, V.Undef, GetK(Q_3165, k_3323), ((V)("opacity")), ((V)(H400(o_3294))));
}, 1, "", true));
}
{
V T_3325 = default;
Tup A_3326 = default;
V df_3327 = default;
double o_3328 = 0;
V G2_3329 = default;
double dt_3330 = 0;
double vx_3331 = 0;
double vy_3332 = 0;
double ax_3333 = 0;
double ay_3334 = 0;
V Lh_3335 = default;
double g_3336 = 0;
V a_3337 = default;
Tup rc_3338 = default;
V tc_3339 = default;
double fx_3340 = 0;
V rot_3341 = default;
T_3325 = GetC(D_944, "tag", ref _ic1027[1502]);
A_3326 = CallT(pt_3172, V.Undef, ((V)(0D)), Add(W_3167, ((V)(0.2))));
df_3327 = Call(dep_3173, V.Undef, ((V)(0D)));
o_3328 = H394(((cyb_964 + 0.06) / 0.16));
G2_3329 = (GetC(I_941, "tgp", ref _ic1027[1503]) is var _t3342 && Truthy(_t3342) ? _t3342 : SetC(I_941, "tgp", Lit(ref _sh[22], _ln[22], ((V)(0D)), ((V)(0D)), A_3326.Get(0), A_3326.Get(1), ((V)(0D)), ((V)(0D)), now_943), ref _ic1027[1504]));
dt_3330 = H396(((ToNum(now_943) - ToNum(GetC(G2_3329, "t", ref _ic1027[1505]))) / 1000D), 0.001, 0.05);
vx_3331 = ((ToNum(A_3326.Get(0)) - ToNum(GetC(G2_3329, "x", ref _ic1027[1506]))) / dt_3330);
vy_3332 = ((ToNum(A_3326.Get(1)) - ToNum(GetC(G2_3329, "y", ref _ic1027[1507]))) / dt_3330);
ax_3333 = H396(((vx_3331 - ToNum(GetC(G2_3329, "vx", ref _ic1027[1508]))) / dt_3330), (-4000D), 4000D);
ay_3334 = H396(((vy_3332 - ToNum(GetC(G2_3329, "vy", ref _ic1027[1509]))) / dt_3330), (-4000D), 4000D);
Lh_3335 = Add(GetC(T_3325, "r", ref _ic1027[1510]), ((V)(1.7)));
g_3336 = 700D;
OpSetC(G2_3329, "v", 0, ((V)(((((((-(g_3336 - ay_3334)) / ToNum(Lh_3335)) * FdLibm.Sin(ToNum(GetC(G2_3329, "a", ref _ic1027[1511])))) - ((ax_3333 / ToNum(Lh_3335)) * FdLibm.Cos(ToNum(GetC(G2_3329, "a", ref _ic1027[1512]))))) - (3.2 * ToNum(GetC(G2_3329, "v", ref _ic1027[1513])))) * dt_3330))), ref _ic1027[1514]);
SetC(G2_3329, "a", ((V)(H396(ToNum(Add(GetC(G2_3329, "a", ref _ic1027[1515]), ((V)((ToNum(GetC(G2_3329, "v", ref _ic1027[1516])) * dt_3330))))), (-0.95), 0.95))), ref _ic1027[1517]);
SetC(G2_3329, "x", A_3326.Get(0), ref _ic1027[1518]);
SetC(G2_3329, "y", A_3326.Get(1), ref _ic1027[1519]);
SetC(G2_3329, "vx", ((V)(vx_3331)), ref _ic1027[1520]);
SetC(G2_3329, "vy", ((V)(vy_3332)), ref _ic1027[1521]);
SetC(G2_3329, "t", now_943, ref _ic1027[1522]);
a_3337 = Add(GetC(G2_3329, "a", ref _ic1027[1523]), ((V)((FdLibm.Sin((ToNum(now_943) / 900D)) * 0.035))));
rc_3338 = new Tup(Add(A_3326.Get(0), ((V)((FdLibm.Sin(ToNum(a_3337)) * 1.1)))), Add(A_3326.Get(1), ((V)((FdLibm.Cos(ToNum(a_3337)) * 1.1)))));
tc_3339 = Arr(Add(A_3326.Get(0), ((V)((FdLibm.Sin(ToNum(a_3337)) * ToNum(Lh_3335))))), Add(A_3326.Get(1), ((V)((FdLibm.Cos(ToNum(a_3337)) * ToNum(Lh_3335))))));
fx_3340 = (0.22 + (0.78 * System.Math.Abs(cyb_964)));
rot_3341 = ((V)(JsStrBuf.Begin().S("rotate(").N(H400(((-ToNum(a_3337)) / D2R_11))).S(" ").V(InvokeC(Call(P2_3174, V.Undef, tc_3339), "replace", ref _mc1258[244], ((V)(" ")), ((V)(" ")))).S(")").End()));
Call(set_1003, V.Undef, GetC(Q_3165, "rg", ref _ic1027[1524]), ((V)("cx")), ((V)(H400(ToNum(rc_3338.Get(0))))));
Call(set_1003, V.Undef, GetC(Q_3165, "rg", ref _ic1027[1525]), ((V)("cy")), ((V)(H400(ToNum(rc_3338.Get(1))))));
Call(set_1003, V.Undef, GetC(Q_3165, "rg", ref _ic1027[1526]), ((V)("rx")), ((V)(H400((1.05 * fx_3340)))));
Call(set_1003, V.Undef, GetC(Q_3165, "rg", ref _ic1027[1527]), ((V)("ry")), ((V)(1.05)));
InvokeC(Arr(Arr(GetC(Q_3165, "tg", ref _ic1027[1530]), ((V)(1D))), Arr(GetC(Q_3165, "ti", ref _ic1027[1531]), ((V)(0.62)))), "forEach", ref _mc1258[245], Fn((V _arrowThis3354, int _argc3343, V _a3345, V _a3346, V _a3347, V _a3348, V[] _rest3344) => {
IC[] _ic3355 = _ic;
V e_3351 = default;
V k_3353 = default;
{ V _t3349 = ListOf(_a3345);
{ V _t3350 = GetIdx(_t3349, 0D);
e_3351 = _t3350; }
{ V _t3352 = GetIdx(_t3349, 1D);
k_3353 = _t3352; }
}
Call(set_1003, V.Undef, e_3351, ((V)("cx")), ((V)(H400(ToNum(GetI(tc_3339, 0))))));
Call(set_1003, V.Undef, e_3351, ((V)("cy")), ((V)(H400(ToNum(GetI(tc_3339, 1))))));
Call(set_1003, V.Undef, e_3351, ((V)("rx")), ((V)(H400(((ToNum(GetC(T_3325, "r", ref _ic3355[1528])) * ToNum(k_3353)) * fx_3340)))));
Call(set_1003, V.Undef, e_3351, ((V)("ry")), ((V)(H400((ToNum(GetC(T_3325, "r", ref _ic3355[1529])) * ToNum(k_3353))))));
Call(set_1003, V.Undef, e_3351, ((V)("transform")), rot_3341);
return default;
}, 1, "", true));
Call(set_1003, V.Undef, GetC(Q_3165, "gl", ref _ic1027[1532]), ((V)("cx")), ((V)(H400((ToNum(GetI(tc_3339, 0)) - ((ToNum(GetC(T_3325, "r", ref _ic1027[1533])) * 0.38) * fx_3340))))));
Call(set_1003, V.Undef, GetC(Q_3165, "gl", ref _ic1027[1534]), ((V)("cy")), ((V)(H400((ToNum(GetI(tc_3339, 1)) - (ToNum(GetC(T_3325, "r", ref _ic1027[1535])) * 0.42))))));
Call(set_1003, V.Undef, GetC(Q_3165, "gl", ref _ic1027[1536]), ((V)("rx")), ((V)(H400(((ToNum(GetC(T_3325, "r", ref _ic1027[1537])) * 0.3) * fx_3340)))));
Call(set_1003, V.Undef, GetC(Q_3165, "gl", ref _ic1027[1538]), ((V)("ry")), ((V)(H400((ToNum(GetC(T_3325, "r", ref _ic1027[1539])) * 0.2)))));
Call(set_1003, V.Undef, GetC(Q_3165, "gl", ref _ic1027[1540]), ((V)("transform")), rot_3341);
InvokeC(Arr(GetC(Q_3165, "rg", ref _ic1027[1541]), GetC(Q_3165, "tg", ref _ic1027[1542]), GetC(Q_3165, "ti", ref _ic1027[1543])), "forEach", ref _mc1258[246], Fn((V _arrowThis3363, int _argc3356, V e_3362, V _a3359, V _a3360, V _a3361, V[] _rest3357) => {
return Call(set_1003, V.Undef, e_3362, ((V)("opacity")), ((V)(H400(o_3328))));
}, 1, "", true));
Call(set_1003, V.Undef, GetC(Q_3165, "gl", ref _ic1027[1544]), ((V)("opacity")), ((V)(H400((o_3328 * 0.75)))));
}
}
if (Truthy(GetC(E_946, "collar", ref _ic1027[1545]))) {
if (Truthy(GetC(GetC(D_944, "collar", ref _ic1027[1546]), "head", ref _ic1027[1547]))) {
V T_3364 = default;
double fa_3365 = 0;
double ca_3366 = 0;
double sa_3367 = 0;
double fl_3368 = 0;
T_3364 = (GetC(D_944, "tag", ref _ic1027[1548]) is var _t3369 && Truthy(_t3369) ? _t3369 : Lit(ref _sh[23], _ln[23], ((V)(50D)), ((V)(66D))));
fa_3365 = (((((((-ToNum((GetC(I_941, "ed", ref _ic1027[1549]) is var _t3370 && Truthy(_t3370) ? _t3370 : ((V)(0D))))) * 4D) + (ToNum(GetC(P_942, "lean", ref _ic1027[1550])) * 1.5)) + (ToNum(GetC(P_942, "htilt", ref _ic1027[1551])) * 0.4)) - (ToNum((GetC(I_941, "ld", ref _ic1027[1552]) is var _t3371 && Truthy(_t3371) ? _t3371 : ((V)(0D)))) * 1.2)) + (FdLibm.Sin((ToNum(now_943) / 520D)) * 2D)) * D2R_11);
ca_3366 = FdLibm.Cos(fa_3365);
sa_3367 = FdLibm.Sin(fa_3365);
fl_3368 = ((1D + (FdLibm.Sin((ToNum(now_943) / 430D)) * 0.05)) + (H396(ToNum((GetC(I_941, "ld", ref _ic1027[1553]) is var _t3372 && Truthy(_t3372) ? _t3372 : ((V)(0D)))), (-10D), 10D) * 0.012));
Call(set_1003, V.Undef, GetC(E_946, "collar", ref _ic1027[1554]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "collar", ref _ic1027[1555]), FnTup((V _arrowThis3381, int _argc3373, V x_3379, V y_3380, V _a3377, V _a3378, V[] _rest3374) => {
IC[] _ic3384 = _ic;
double u_3382 = 0;
double v_3383 = 0;
u_3382 = ((ToNum(x_3379) - ToNum(GetC(T_3364, "x", ref _ic3384[1556]))) * fl_3368);
v_3383 = (ToNum(y_3380) - ToNum(GetC(T_3364, "y", ref _ic3384[1557])));
return CallT(face_991, V.Undef, ((V)((ToNum(Add(GetC(T_3364, "x", ref _ic3384[1558]), ((V)((u_3382 * ca_3366))))) - (v_3383 * sa_3367)))), Add(Add(GetC(T_3364, "y", ref _ic3384[1559]), ((V)((u_3382 * sa_3367)))), ((V)((v_3383 * ca_3366)))));
return default;
}, 2, "", true)));
Call(set_1003, V.Undef, GetC(E_946, "collar", ref _ic1027[1560]), ((V)("opacity")), ((V)(H400(ToNum(Call(zc_995, V.Undef, GetC(T_3364, "x", ref _ic1027[1561]), GetC(T_3364, "y", ref _ic1027[1562])))))));
} else {
if (Truthy(GetC(GetC(D_944, "collar", ref _ic1027[1563]), "body", ref _ic1027[1564]))) {
V T_3385 = default;
V cz_3386 = default;
double fa_3387 = 0;
double ca_3388 = 0;
double sa_3389 = 0;
double fl_3390 = 0;
T_3385 = GetC(D_944, "tag", ref _ic1027[1565]);
cz_3386 = (GetC(GetC(D_944, "collar", ref _ic1027[1566]), "z", ref _ic1027[1567]) is var _t3391 && Truthy(_t3391) ? _t3391 : ((V)(14D)));
fa_3387 = ((((FdLibm.Sin((ToNum(now_943) / 520D)) * 3D) + (ToNum(GetC(P_942, "lean", ref _ic1027[1568])) * 1.5)) - (ToNum((GetC(I_941, "ld", ref _ic1027[1569]) is var _t3392 && Truthy(_t3392) ? _t3392 : ((V)(0D)))) * 1.2)) * D2R_11);
ca_3388 = FdLibm.Cos(fa_3387);
sa_3389 = FdLibm.Sin(fa_3387);
fl_3390 = (1D + (FdLibm.Sin((ToNum(now_943) / 430D)) * 0.05));
Call(set_1003, V.Undef, GetC(E_946, "collar", ref _ic1027[1570]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "collar", ref _ic1027[1571]), FnTup((V _arrowThis3401, int _argc3393, V x_3399, V y_3400, V _a3397, V _a3398, V[] _rest3394) => {
IC[] _ic3404 = _ic;
double u_3402 = 0;
double v_3403 = 0;
u_3402 = ((ToNum(x_3399) - ToNum(GetC(T_3385, "x", ref _ic3404[1572]))) * fl_3390);
v_3403 = (ToNum(y_3400) - ToNum(GetC(T_3385, "y", ref _ic3404[1573])));
return CallT(byw_1001, V.Undef, ((V)((ToNum(Add(GetC(T_3385, "x", ref _ic3404[1574]), ((V)((u_3402 * ca_3388))))) - (v_3403 * sa_3389)))), Add(Add(GetC(T_3385, "y", ref _ic3404[1575]), ((V)((u_3402 * sa_3389)))), ((V)((v_3403 * ca_3388)))), cz_3386);
return default;
}, 2, "", true)));
Call(set_1003, V.Undef, GetC(E_946, "collar", ref _ic1027[1576]), ((V)("opacity")), ((V)(H400(H394((ToNum(Call(bywZ_1002, V.Undef, GetC(T_3385, "x", ref _ic1027[1577]), cz_3386)) / 4D))))));
} else {
Call(set_1003, V.Undef, GetC(E_946, "collar", ref _ic1027[1578]), ((V)("d")), Call(toD_27, V.Undef, GetC(R_945, "collar", ref _ic1027[1579]), glob_981));
}
}
}
if (Truthy((GetC(E_946, "tag", ref _ic1027[1580]) is var _t3405 && !Truthy(_t3405) ? _t3405 : GetC(GetC(D_944, "collar", ref _ic1027[1581]), "head", ref _ic1027[1582])))) {
V T_3406 = default;
T_3406 = GetC(D_944, "tag", ref _ic1027[1583]);
Call(set_1003, V.Undef, GetC(E_946, "tag", ref _ic1027[1584]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, GetC(T_3406, "x", ref _ic1027[1585]), GetC(T_3406, "y", ref _ic1027[1586]), GetC(T_3406, "r", ref _ic1027[1587]), GetC(T_3406, "r", ref _ic1027[1588]), ((V)(0D)), ((V)(8D))), face_991));
Call(set_1003, V.Undef, GetC(E_946, "tag", ref _ic1027[1589]), ((V)("opacity")), ((V)(H400(ToNum(Call(zc_995, V.Undef, GetC(T_3406, "x", ref _ic1027[1590]), GetC(T_3406, "y", ref _ic1027[1591])))))));
} else {
if (Truthy((GetC(E_946, "tag", ref _ic1027[1592]) is var _t3407 && !Truthy(_t3407) ? _t3407 : GetC(GetC(D_944, "collar", ref _ic1027[1593]), "body", ref _ic1027[1594])))) {
V T_3408 = default;
V cz_3409 = default;
T_3408 = GetC(D_944, "tag", ref _ic1027[1595]);
cz_3409 = Add((GetC(GetC(D_944, "collar", ref _ic1027[1596]), "z", ref _ic1027[1597]) is var _t3410 && Truthy(_t3410) ? _t3410 : ((V)(14D))), ((V)(0.5)));
Call(set_1003, V.Undef, GetC(E_946, "tag", ref _ic1027[1598]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, GetC(T_3408, "x", ref _ic1027[1599]), GetC(T_3408, "y", ref _ic1027[1600]), GetC(T_3408, "r", ref _ic1027[1601]), GetC(T_3408, "r", ref _ic1027[1602]), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis3419, int _argc3411, V x_3417, V y_3418, V _a3415, V _a3416, V[] _rest3412) => {
return CallT(byw_1001, V.Undef, x_3417, y_3418, cz_3409);
}, 2, "", true)));
Call(set_1003, V.Undef, GetC(E_946, "tag", ref _ic1027[1603]), ((V)("opacity")), ((V)(H400(H394((ToNum(Call(bywZ_1002, V.Undef, GetC(T_3408, "x", ref _ic1027[1604]), cz_3409)) / 4D))))));
} else {
if (Truthy(GetC(E_946, "tag", ref _ic1027[1605]))) {
V T_3420 = default;
double sw_3421 = 0;
double cz_3422 = 0;
V tx_3423 = default;
V ty_3424 = default;
double X_3425 = 0;
T_3420 = GetC(D_944, "tag", ref _ic1027[1606]);
sw_3421 = ((((((-ToNum((GetC(I_941, "ed", ref _ic1027[1607]) is var _t3426 && Truthy(_t3426) ? _t3426 : ((V)(0D))))) * 6D) + (FdLibm.Sin((ToNum(now_943) / 360D)) * 4D)) + (ToNum(GetC(P_942, "lean", ref _ic1027[1608])) * 2D)) - (ToNum((GetC(I_941, "ld", ref _ic1027[1609]) is var _t3427 && Truthy(_t3427) ? _t3427 : ((V)(0D)))) * 1.5)) * D2R_11);
cz_3422 = 13D;
tx_3423 = Add(GetC(T_3420, "x", ref _ic1027[1610]), ((V)(((FdLibm.Sin(sw_3421) * ToNum(GetC(T_3420, "r", ref _ic1027[1611]))) * 1.2))));
ty_3424 = Add(GetC(T_3420, "y", ref _ic1027[1612]), ((V)(((FdLibm.Cos(sw_3421) - 1D) * ToNum(GetC(T_3420, "r", ref _ic1027[1613]))))));
X_3425 = ((50D + ((ToNum(tx_3423) - 50D) * cyb_964)) + (cz_3422 * syb_965));
Call(set_1003, V.Undef, GetC(E_946, "tag", ref _ic1027[1614]), ((V)("d")), Call(toD_27, V.Undef, Call(ellS1_24, V.Undef, ((V)(X_3425)), ty_3424, ((V)((ToNum(GetC(T_3420, "r", ref _ic1027[1615])) * (0.75 + (0.25 * System.Math.Abs(cyb_964)))))), GetC(T_3420, "r", ref _ic1027[1616]), ((V)(0D)), ((V)(8D))), glob_981));
Call(set_1003, V.Undef, GetC(E_946, "tag", ref _ic1027[1617]), ((V)("opacity")), ((V)(H400(H394(((((-(ToNum(tx_3423) - 50D)) * syb_965) + (cz_3422 * cyb_964)) / 4D))))));
}
}
}
SetC(I_941, "topW", Call(headT_987, V.Undef, ((V)(50D)), GetC(D_944, "top", ref _ic1027[1618])), ref _ic1027[1619]);
SetC(GetC(I_941, "W", ref _ic1027[1621]), "head", GetC(I_941, "topW", ref _ic1027[1620]), ref _ic1027[1622]);
gl_1024 = Max(0D, ToNum(GetC(P_942, "lift", ref _ic1027[1623])));
Call(set_1003, V.Undef, GetC(I_941, "shadow", ref _ic1027[1624]), ((V)("cx")), ((V)(H400(ToNum(Add(Add(((V)(50D)), GetC(P_942, "x", ref _ic1027[1625])), ((V)((ToNum(GetC(P_942, "lean", ref _ic1027[1626])) * 0.15)))))))));
Call(set_1003, V.Undef, GetC(I_941, "shadow", ref _ic1027[1627]), ((V)("cy")), ((V)(H400(ToNum(Add(G_947, ((V)(0.6))))))));
Call(set_1003, V.Undef, GetC(I_941, "shadow", ref _ic1027[1628]), ((V)("rx")), ((V)(H400(((25D * (1D + (sq_975 * 0.45))) * (1D - (gl_1024 / 70D)))))));
Call(set_1003, V.Undef, GetC(I_941, "shadow", ref _ic1027[1629]), ((V)("ry")), ((V)(H400((3.6 * (1D - (gl_1024 / 90D)))))));
Call(set_1003, V.Undef, GetC(I_941, "shadow", ref _ic1027[1630]), ((V)("opacity")), ((V)(H400((((0.2 * ToNum((Truthy((GetC(I_941, "lt", ref _ic1027[1634]) is var _t3429 && !Truthy(_t3429) ? _t3429 : GetC(GetC(I_941, "lt", ref _ic1027[1635]), "L", ref _ic1027[1636]))) ? (GetC(GetC(GetC(I_941, "lt", ref _ic1027[1631]), "L", ref _ic1027[1632]), "contact", ref _ic1027[1633]) is var _t3428 && Truthy(_t3428) ? _t3428 : ((V)(1D))) : ((V)(1D))))) * (1D - (gl_1024 / 50D))) * (1D - H396(ToNum((GetC(P_942, "dbb", ref _ic1027[1637]) is var _t3430 && Truthy(_t3430) ? _t3430 : ((V)(0D)))), 0D, 1D)))))));
if (Truthy(GetC(I_941, "lt", ref _ic1027[1638]))) {
Call(litTick_97, V.Undef, I_941, P_942, G_947, ((V)(sq_975)), ((V)(gl_1024)));
}
if (Truthy((GetC(I_941, "propArm", ref _ic1027[1639]) is var _t3431 && !Truthy(_t3431) ? _t3431 : (!GetK(keys_1009, GetC(I_941, "propArm", ref _ic1027[1640])).IsNullish ? V.True : V.False)))) {
SetC(keys_1009, "prop", Add(GetK(keys_1009, GetC(I_941, "propArm", ref _ic1027[1641])), (!GetC(I_941, "propK", ref _ic1027[1643]).IsNullish ? GetC(I_941, "propK", ref _ic1027[1642]) : ((V)(0.3)))), ref _ic1027[1644]);
}
order_1025 = InvokeC(Object_keys(keys_1009), "sort", ref _mc1258[247], Fn((V _arrowThis3440, int _argc3432, V a_3438, V b_3439, V _a3436, V _a3437, V[] _rest3433) => {
return ((V)((ToNum(GetK(keys_1009, a_3438)) - ToNum(GetK(keys_1009, b_3439)))));
}, 2, "", true));
os_1026 = InvokeC(order_1025, "join", ref _mc1258[248]);
if (!SEq(os_1026, GetC(I_941, "order", ref _ic1027[1645]))) {
SetC(I_941, "order", os_1026, ref _ic1027[1646]);
InvokeC(order_1025, "forEach", ref _mc1258[252], Fn((V _arrowThis3448, int _argc3441, V k_3447, V _a3444, V _a3445, V _a3446, V[] _rest3442) => {
MC[] _mc3454 = _mc;
IC[] _ic3451 = _ic;
V O_3449 = default;
V Q_3450 = default;
O_3449 = (((SEqS(k_3447, "tail") ? V.True : V.False) is var _t3452 && !Truthy(_t3452) ? _t3452 : GetC(I_941, "lt", ref _ic3451[1647])) is var _t3453 && !Truthy(_t3453) ? _t3453 : GetC(GetC(I_941, "lt", ref _ic3451[1648]), "tailOL", ref _ic3451[1649]));
if (Truthy(O_3449)) {
InvokeC(GetC(I_941, "root", ref _ic3451[1650]), "appendChild", ref _mc3454[249], O_3449);
}
InvokeC(GetC(I_941, "root", ref _ic3451[1652]), "appendChild", ref _mc3454[250], GetK(GetC(I_941, "pg", ref _ic3451[1651]), k_3447));
Q_3450 = (GetC(I_941, "lt", ref _ic3451[1653]) is var _t3455 && !Truthy(_t3455) ? _t3455 : GetK(GetC(GetC(I_941, "lt", ref _ic3451[1654]), "part", ref _ic3451[1655]), k_3447));
if (Truthy(Q_3450)) {
InvokeC(GetC(I_941, "root", ref _ic3451[1657]), "appendChild", ref _mc3454[251], GetC(Q_3450, "g", ref _ic3451[1656]));
}
return default;
}, 1, "", true));
if (Truthy(GetC(I_941, "lt", ref _ic1027[1658]))) {
InvokeC(GetC(I_941, "root", ref _ic1027[1661]), "appendChild", ref _mc1258[253], GetC(GetC(I_941, "lt", ref _ic1027[1659]), "gm", ref _ic1027[1660]));
}
}
return default;
}, 3, "render", false);
coatBuild_66 = Fn((V _self3456, int _argc3457, V D_3463, V _a3460, V _a3461, V _a3462, V[] _rest3458) => {
MC[] _mc3631 = _mc;
IC[] _ic3504 = _ic;
V H_3464 = default;
V HX_3465 = default;
V HY_3466 = default;
V HR_3467 = default;
V SR_3468 = default;
V SRY_3469 = default;
V BX_3470 = default;
V BY_3471 = default;
V BW_3472 = default;
V BH_3473 = default;
double BZ_3474 = 0;
V SH_3475 = default;
V CX_3476 = default;
V CY_3477 = default;
V RX_3478 = default;
V RY_3479 = default;
V RZ_3480 = default;
V tab_3481 = default;
V hA_3482 = default;
V bA_3483 = default;
V dir_3484 = default;
V nrm_3485 = default;
V S_3486 = default;
V NY_3487 = default;
V NS_3488 = default;
V own_3489 = default;
V ang_3490 = default;
V cov_3491 = default;
V NA_3492 = default;
V NR_3493 = default;
double PM_3494 = 0;
V edge_3495 = default;
double zig_3496 = 0;
V mesh_3497 = default;
V hs_3498 = default;
V sp_3499 = default;
V n_3500 = default;
V L0_3501 = default;
V W0_3502 = default;
V nH_3503 = default;
if (_self3456.IsNullish) _self3456 = GlobalV;
H_3464 = GetC(GetC(GetC(D_3463, "mane", ref _ic3504[1662]), "hog", ref _ic3504[1663]), "coat", ref _ic3504[1664]);
{ V _t3505 = GetC(D_3463, "head", ref _ic3504[1665]);
{ V _t3506 = ListOf(_t3505);
{ V _t3507 = GetIdx(_t3506, 0D);
HX_3465 = _t3507; }
{ V _t3508 = GetIdx(_t3506, 1D);
HY_3466 = _t3508; }
{ V _t3509 = GetIdx(_t3506, 2D);
HR_3467 = _t3509; }
} }
SR_3468 = Add(HR_3467, ((V)(0.5)));
SRY_3469 = Add((GetI(GetC(D_3463, "head", ref _ic3504[1666]), 3) is var _t3510 && Truthy(_t3510) ? _t3510 : HR_3467), ((V)(0.5)));
{ V _t3511 = GetC(D_3463, "body", ref _ic3504[1667]);
{ V _t3512 = ListOf(_t3511);
{ V _t3513 = GetIdx(_t3512, 0D);
BX_3470 = _t3513; }
{ V _t3514 = GetIdx(_t3512, 1D);
BY_3471 = _t3514; }
{ V _t3515 = GetIdx(_t3512, 2D);
BW_3472 = _t3515; }
{ V _t3516 = GetIdx(_t3512, 3D);
BH_3473 = _t3516; }
} }
BZ_3474 = (ToNum(BW_3472) * 0.75);
SH_3475 = (GetC(H_3464, "shell", ref _ic3504[1668]) is var _t3517 && Truthy(_t3517) ? _t3517 : Lit(ref _sh[24], _ln[24], Arr(((V)(50D)), ((V)(62D))), Arr(((V)(27D)), ((V)(29D)), ((V)(26D)))));
{ V _t3518 = GetC(SH_3475, "c", ref _ic3504[1669]);
{ V _t3519 = ListOf(_t3518);
{ V _t3520 = GetIdx(_t3519, 0D);
CX_3476 = _t3520; }
{ V _t3521 = GetIdx(_t3519, 1D);
CY_3477 = _t3521; }
} }
{ V _t3522 = GetC(SH_3475, "r", ref _ic3504[1670]);
{ V _t3523 = ListOf(_t3522);
{ V _t3524 = GetIdx(_t3523, 0D);
RX_3478 = _t3524; }
{ V _t3525 = GetIdx(_t3523, 1D);
RY_3479 = _t3525; }
{ V _t3526 = GetIdx(_t3523, 2D);
RZ_3480 = _t3526; }
} }
tab_3481 = Fn((V _arrowThis3535, int _argc3527, V T_3533, V a_3534, V _a3531, V _a3532, V[] _rest3528) => {
if (Le(a_3534, GetI(GetI(T_3533, 0), 0))) {
return GetI(GetI(T_3533, 0), 1);
}
{
double i_3536 = 0;
i_3536 = 1D;
while (true) {
if (!(Lt(((V)(i_3536)), GetLen(T_3533)))) break;
if (Le(a_3534, GetI(GetIdx(T_3533, i_3536), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(T_3533, (i_3536 - 1D)), 1), GetI(GetIdx(T_3533, i_3536), 1), ((V)(((ToNum(a_3534) - ToNum(GetI(GetIdx(T_3533, (i_3536 - 1D)), 0))) / (ToNum(GetI(GetIdx(T_3533, i_3536), 0)) - ToNum(GetI(GetIdx(T_3533, (i_3536 - 1D)), 0)))))));
}
i_3536++;
}
}
return GetI(GetIdx(T_3533, (ToNum(GetLen(T_3533)) - 1D)), 1);
return default;
}, 2, "", true);
hA_3482 = (GetC(H_3464, "headEdge", ref _ic3504[1671]) is var _t3538 && Truthy(_t3538) ? _t3538 : Arr(Arr(((V)(0D)), ((V)(27D))), Arr(((V)(14D)), ((V)(34D))), Arr(((V)(40D)), ((V)(52D))), Arr(((V)(90D)), ((V)(84D))), Arr(((V)(130D)), ((V)(104D))), Arr(((V)(180D)), ((V)(98D)))));
bA_3483 = (GetC(H_3464, "bodyEdge", ref _ic3504[1672]) is var _t3539 && Truthy(_t3539) ? _t3539 : Arr(Arr(((V)(0D)), ((V)(55D))), Arr(((V)(90D)), ((V)(82D))), Arr(((V)(150D)), ((V)(112D))), Arr(((V)(180D)), ((V)(135D)))));
dir_3484 = FnTup((V _arrowThis3548, int _argc3540, V pa_3546, V ph_3547, V _a3544, V _a3545, V[] _rest3541) => {
return new Tup(((V)((FdLibm.Sin(ToNum(pa_3546)) * FdLibm.Sin(ToNum(ph_3547))))), ((V)(((-FdLibm.Sin(ToNum(pa_3546))) * FdLibm.Cos(ToNum(ph_3547))))), ((V)(FdLibm.Cos(ToNum(pa_3546)))));
}, 2, "", true);
nrm_3485 = FnTup((V _arrowThis3556, int _argc3549, V v_3555, V _a3552, V _a3553, V _a3554, V[] _rest3550) => {
V l_3557 = default;
l_3557 = (((V)(Hypot(ToNum(GetI(v_3555, 0)), ToNum(GetI(v_3555, 1)), ToNum(GetI(v_3555, 2))))) is var _t3558 && Truthy(_t3558) ? _t3558 : ((V)(1D)));
return new Tup(((V)((ToNum(GetI(v_3555, 0)) / ToNum(l_3557)))), ((V)((ToNum(GetI(v_3555, 1)) / ToNum(l_3557)))), ((V)((ToNum(GetI(v_3555, 2)) / ToNum(l_3557)))));
return default;
}, 1, "", true);
S_3486 = FnTup((V _arrowThis3567, int _argc3559, V u_3565, V k_3566, V _a3563, V _a3564, V[] _rest3560) => {
return new Tup(Add(CX_3476, ((V)(((ToNum(RX_3478) * ToNum(GetI(u_3565, 0))) * ToNum(k_3566))))), Add(CY_3477, ((V)(((ToNum(RY_3479) * ToNum(GetI(u_3565, 1))) * ToNum(k_3566))))), ((V)(((ToNum(RZ_3480) * ToNum(GetI(u_3565, 2))) * ToNum(k_3566)))));
}, 2, "", true);
NY_3487 = (GetC(H_3464, "neckY", ref _ic3504[1673]) is var _t3568 && Truthy(_t3568) ? _t3568 : ((V)(66D)));
NS_3488 = (GetC(H_3464, "neckSpan", ref _ic3504[1674]) is var _t3569 && Truthy(_t3569) ? _t3569 : ((V)(12D)));
own_3489 = Fn((V _arrowThis3577, int _argc3570, V p_3576, V _a3573, V _a3574, V _a3575, V[] _rest3571) => {
return ((V)(H394(((ToNum(Add(NY_3487, NS_3488)) - ToNum(GetI(p_3576, 1))) / ToNum(NS_3488)))));
}, 1, "", true);
ang_3490 = FnTup((V _arrowThis3587, int _argc3578, V x_3584, V y_3585, V z_3586, V _a3583, V[] _rest3579) => {
V l_3588 = default;
l_3588 = (((V)(Hypot(ToNum(x_3584), ToNum(y_3585), ToNum(z_3586)))) is var _t3589 && Truthy(_t3589) ? _t3589 : ((V)(1D)));
return new Tup(((V)((FdLibm.Acos(H396((ToNum(z_3586) / ToNum(l_3588)), (-1D), 1D)) / D2R_11))), ((V)((System.Math.Abs(FdLibm.Atan2(ToNum(x_3584), (-ToNum(y_3585)))) / D2R_11))));
return default;
}, 3, "", true);
cov_3491 = Fn((V _arrowThis3597, int _argc3590, V p_3596, V _a3593, V _a3594, V _a3595, V[] _rest3591) => {
V hpa_3598 = default;
V hph_3599 = default;
V bpa_3600 = default;
V bph_3601 = default;
V w_3602 = default;
{ Tup _t3603 = CallT(ang_3490, V.Undef, ((V)(((ToNum(GetI(p_3596, 0)) - ToNum(HX_3465)) / ToNum(SR_3468)))), ((V)(((ToNum(GetI(p_3596, 1)) - ToNum(HY_3466)) / ToNum(SRY_3469)))), ((V)((ToNum(GetI(p_3596, 2)) / ToNum(SR_3468))))).Listed();
hpa_3598 = _t3603.Get(0);
hph_3599 = _t3603.Get(1);
}
{ Tup _t3604 = CallT(ang_3490, V.Undef, ((V)(((ToNum(GetI(p_3596, 0)) - ToNum(BX_3470)) / ToNum(BW_3472)))), ((V)(((ToNum(GetI(p_3596, 1)) - ToNum(BY_3471)) / ToNum(BH_3473)))), ((V)((ToNum(GetI(p_3596, 2)) / BZ_3474)))).Listed();
bpa_3600 = _t3604.Get(0);
bph_3601 = _t3604.Get(1);
}
w_3602 = Call(own_3489, V.Undef, p_3596);
return ((V)(((ToNum(w_3602) * (ToNum(hpa_3598) - ToNum(Call(tab_3481, V.Undef, hA_3482, hph_3599)))) + ((1D - ToNum(w_3602)) * (ToNum(bpa_3600) - ToNum(Call(tab_3481, V.Undef, bA_3483, bph_3601)))))));
return default;
}, 1, "", true);
NA_3492 = (GetC(H_3464, "meshA", ref _ic3504[1675]) is var _t3605 && Truthy(_t3605) ? _t3605 : ((V)(44D)));
NR_3493 = (GetC(H_3464, "meshR", ref _ic3504[1676]) is var _t3606 && Truthy(_t3606) ? _t3606 : ((V)(8D)));
PM_3494 = (System.Math.PI * 0.985);
edge_3495 = Array_from(Lit(ref _sh[25], _ln[25], NA_3492), Fn((V _arrowThis3615, int _argc3607, V __3613, V i_3614, V _a3611, V _a3612, V[] _rest3608) => {
double ph_3616 = 0;
double lo_3617 = 0;
double hi_3618 = 0;
ph_3616 = ((ToNum(i_3614) / ToNum(NA_3492)) * TAU_12);
lo_3617 = 0D;
hi_3618 = PM_3494;
if (LeN(Call(cov_3491, V.Undef, Call(S_3486, V.Undef, Call(dir_3484, V.Undef, ((V)(hi_3618)), ((V)(ph_3616))), ((V)(1D)))), 0D)) {
return ((V)(hi_3618));
}
if (GtN(Call(cov_3491, V.Undef, Call(S_3486, V.Undef, Call(dir_3484, V.Undef, ((V)(lo_3617)), ((V)(ph_3616))), ((V)(1D)))), 0D)) {
return ((V)(lo_3617));
}
{
double k_3619 = 0;
k_3619 = 0D;
while (true) {
if (!((k_3619 < 24D))) break;
double m_3621 = 0;
m_3621 = ((lo_3617 + hi_3618) / 2D);
if (GtN(Call(cov_3491, V.Undef, Call(S_3486, V.Undef, Call(dir_3484, V.Undef, ((V)(m_3621)), ((V)(ph_3616))), ((V)(1D)))), 0D)) {
hi_3618 = m_3621;
} else {
lo_3617 = m_3621;
}
k_3619++;
}
}
return ((V)(hi_3618));
return default;
}, 2, "", true));
zig_3496 = (ToNum((!GetC(H_3464, "zig", ref _ic3504[1678]).IsNullish ? GetC(H_3464, "zig", ref _ic3504[1677]) : ((V)(7D)))) * D2R_11);
mesh_3497 = Arr();
{
double r_3622 = 0;
r_3622 = 0D;
while (true) {
if (!(Le(((V)(r_3622)), NR_3493))) break;
V row_3624 = default;
row_3624 = Arr();
{
double i_3625 = 0;
i_3625 = 0D;
while (true) {
if (!(Lt(((V)(i_3625)), NA_3492))) break;
double ph_3627 = 0;
V a0_3628 = default;
V a_3629 = default;
V p_3630 = default;
ph_3627 = ((i_3625 / ToNum(NA_3492)) * TAU_12);
a0_3628 = GetIdx(edge_3495, i_3625);
a_3629 = ((r_3622 == 0D) ? ((V)(Max(0D, (ToNum(a0_3628) - (NumTruthy((i_3625 % 2D)) ? 0D : zig_3496))))) : Add(a0_3628, ((V)((((PM_3494 - ToNum(a0_3628)) * r_3622) / ToNum(NR_3493))))));
p_3630 = Call(S_3486, V.Undef, Call(dir_3484, V.Undef, a_3629, ((V)(ph_3627))), ((V)(0.985)));
PushC(row_3624, ref _mc3631[254], Lit(ref _sh[26], _ln[26], p_3630, Call(own_3489, V.Undef, p_3630)));
i_3625++;
}
}
PushC(mesh_3497, ref _mc3631[255], row_3624);
r_3622++;
}
}
hs_3498 = Fn((V _arrowThis3639, int _argc3632, V i_3638, V _a3635, V _a3636, V _a3637, V[] _rest3633) => {
return ((V)(((((FdLibm.Sin(((ToNum(i_3638) * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D)));
}, 1, "", true);
sp_3499 = Arr();
n_3500 = (GetC(H_3464, "n", ref _ic3504[1679]) is var _t3640 && Truthy(_t3640) ? _t3640 : ((V)(300D)));
L0_3501 = (GetC(H_3464, "len", ref _ic3504[1680]) is var _t3641 && Truthy(_t3641) ? _t3641 : ((V)(9D)));
W0_3502 = (GetC(H_3464, "w", ref _ic3504[1681]) is var _t3642 && Truthy(_t3642) ? _t3642 : ((V)(3.4)));
{
double i_3643 = 0;
i_3643 = 0D;
while (true) {
if (!(Lt(((V)(i_3643)), n_3500))) break;
double y_3645 = 0;
double rr_3646 = 0;
double t_3647 = 0;
V u_3648 = default;
V root_3649 = default;
double pa_3650 = 0;
double ph_3651 = 0;
V nr_3652 = default;
V e_3653 = default;
y_3645 = (1D - ((2D * (i_3643 + 0.5)) / ToNum(n_3500)));
rr_3646 = System.Math.Sqrt((1D - (y_3645 * y_3645)));
t_3647 = (i_3643 * 2.399963);
u_3648 = Arr(((V)((rr_3646 * FdLibm.Cos(t_3647)))), ((V)(y_3645)), ((V)((rr_3646 * FdLibm.Sin(t_3647)))));
root_3649 = Call(S_3486, V.Undef, u_3648, ((V)(1D)));
if (LtN(Call(cov_3491, V.Undef, root_3649), 3D)) {
goto _cont3644;
}
pa_3650 = FdLibm.Acos(H396(ToNum(GetI(u_3648, 2)), (-1D), 1D));
ph_3651 = FdLibm.Atan2(ToNum(GetI(u_3648, 0)), (-ToNum(GetI(u_3648, 1))));
nr_3652 = Call(nrm_3485, V.Undef, Arr(((V)((ToNum(GetI(u_3648, 0)) / ToNum(RX_3478)))), ((V)((ToNum(GetI(u_3648, 1)) / ToNum(RY_3479)))), ((V)((ToNum(GetI(u_3648, 2)) / ToNum(RZ_3480))))));
e_3653 = Call(nrm_3485, V.Undef, Arr(((V)(((ToNum(RX_3478) * FdLibm.Cos(pa_3650)) * FdLibm.Sin(ph_3651)))), ((V)((((-ToNum(RY_3479)) * FdLibm.Cos(pa_3650)) * FdLibm.Cos(ph_3651)))), ((V)(((-ToNum(RZ_3480)) * FdLibm.Sin(pa_3650))))));
if (Truthy(GetC(H_3464, "comb", ref _ic3504[1682]))) {
V v_3654 = default;
double vn_3655 = 0;
v_3654 = Arr(((V)(0D)), Add(GetI(GetC(H_3464, "comb", ref _ic3504[1683]), 0), ((V)((ToNum(GetI(GetC(H_3464, "comb", ref _ic3504[1684]), 1)) * Max(0D, (-ToNum(GetI(nr_3652, 2)))))))), ((V)((-1D))));
vn_3655 = ((ToNum(GetI(v_3654, 1)) * ToNum(GetI(nr_3652, 1))) + (ToNum(GetI(v_3654, 2)) * ToNum(GetI(nr_3652, 2))));
e_3653 = InvokeC(v_3654, "map", ref _mc3631[256], Fn((V _arrowThis3664, int _argc3656, V x_3662, V j_3663, V _a3660, V _a3661, V[] _rest3657) => {
return ((V)((ToNum(x_3662) - (vn_3655 * ToNum(GetK(nr_3652, j_3663))))));
}, 2, "", true));
OpSetK(e_3653, ((V)(0D)), 2, ((V)((1D - (H394((ToNum(GetI(nr_3652, 1)) / 0.5)) * H394(((-ToNum(GetI(nr_3652, 2))) / 0.4)))))));
e_3653 = Call(nrm_3485, V.Undef, e_3653);
}
PushC(sp_3499, ref _mc3631[257], Lit(ref _sh[27], _ln[27], root_3649, nr_3652, e_3653, ((V)((ToNum(L0_3501) * (0.8 + (0.4 * H3665(i_3643)))))), W0_3502, Call(own_3489, V.Undef, root_3649), ((V)((ToNum((!GetC(H_3464, "rim", ref _ic3504[1686]).IsNullish ? GetC(H_3464, "rim", ref _ic3504[1685]) : ((V)(0.45)))) * Pow((1D - System.Math.Abs(ToNum(GetI(nr_3652, 2)))), 2D)))), GetLen(sp_3499)));
_cont3644: ;
i_3643++;
}
}
nH_3503 = GetLen(InvokeC(sp_3499, "filter", ref _mc3631[258], Fn((V _arrowThis3673, int _argc3666, V q_3672, V _a3669, V _a3670, V _a3671, V[] _rest3667) => {
IC[] _ic3674 = _ic;
return (GtN(GetC(q_3672, "o", ref _ic3674[1687]), 0.5) ? V.True : V.False);
}, 1, "", true)));
return Lit(ref _sh[28], _ln[28], mesh_3497, sp_3499, nH_3503, ((V)((ToNum(GetLen(sp_3499)) - ToNum(nH_3503)))), (!GetC(H_3464, "tipF", ref _ic3504[1689]).IsNullish ? GetC(H_3464, "tipF", ref _ic3504[1688]) : ((V)(0.62))), (GetC(H_3464, "lay", ref _ic3504[1690]) is var _t3675 && Truthy(_t3675) ? _t3675 : Arr(((V)(0.28)), ((V)(1D)), ((V)(0.22)))), (GetC(H_3464, "layUp", ref _ic3504[1691]) is var _t3676 && Truthy(_t3676) ? _t3676 : Arr(((V)(1.25)), ((V)(0.45)), ((V)(0D)))));
return default;
}, 1, "coatBuild", false);
hogBuild_67 = Fn((V _self3677, int _argc3678, V D_3684, V _a3681, V _a3682, V _a3683, V[] _rest3679) => {
MC[] _mc3715 = _mc;
IC[] _ic3713 = _ic;
V M_3685 = default;
V H_3686 = default;
V C_3687 = default;
V zc_3688 = default;
V RZ_3689 = default;
V P_3690 = default;
V ring_3691 = default;
V c0_3692 = default;
V c1_3693 = default;
V ang_3694 = default;
V rad_3695 = default;
V V_3696 = default;
V T_3697 = default;
V prof_3698 = default;
V rim_3699 = default;
V rv0_3700 = default;
V rt_3701 = default;
double aE_3702 = 0;
double yc_3703 = 0;
V rv_3704 = default;
V zr_3705 = default;
V sh_3706 = default;
V nrm_3707 = default;
V A_3708 = default;
V B_3709 = default;
V G_3710 = default;
V QN_3711 = default;
V sp_3712 = default;
if (_self3677.IsNullish) _self3677 = GlobalV;
M_3685 = GetC(D_3684, "mane", ref _ic3713[1692]);
H_3686 = GetC(M_3685, "hog", ref _ic3713[1693]);
C_3687 = GetC(M_3685, "c", ref _ic3713[1694]);
zc_3688 = (!GetC(H_3686, "z", ref _ic3713[1696]).IsNullish ? GetC(H_3686, "z", ref _ic3713[1695]) : ((V)((-5D))));
RZ_3689 = (GetC(H_3686, "rz", ref _ic3713[1697]) is var _t3714 && Truthy(_t3714) ? _t3714 : ((V)(30D)));
P_3690 = Call(flat_29, V.Undef, Call(parsePath_21, V.Undef, GetC(M_3685, "d", ref _ic3713[1698])), ((V)(1D)));
ring_3691 = InvokeC(P_3690, "slice", ref _mc3715[259], ((V)(1D)), ((V)((ToNum(GetLen(P_3690)) - 2D))));
c0_3692 = GetI(P_3690, 0);
c1_3693 = GetIdx(P_3690, (ToNum(GetLen(P_3690)) - 2D));
ang_3694 = Fn((V _arrowThis3723, int _argc3716, V p_3722, V _a3719, V _a3720, V _a3721, V[] _rest3717) => {
return ((V)(FdLibm.Atan2((ToNum(GetI(p_3722, 0)) - ToNum(GetI(C_3687, 0))), (ToNum(GetI(C_3687, 1)) - ToNum(GetI(p_3722, 1))))));
}, 1, "", true);
rad_3695 = Fn((V _arrowThis3731, int _argc3724, V p_3730, V _a3727, V _a3728, V _a3729, V[] _rest3725) => {
return ((V)(Hypot((ToNum(GetI(p_3730, 0)) - ToNum(GetI(C_3687, 0))), (ToNum(GetI(p_3730, 1)) - ToNum(GetI(C_3687, 1))))));
}, 1, "", true);
V_3696 = InvokeC(ring_3691, "filter", ref _mc3715[260], Fn((V _arrowThis3740, int _argc3732, V p_3738, V i_3739, V _a3736, V _a3737, V[] _rest3733) => {
return (((ToNum(i_3739) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true));
T_3697 = InvokeC(ring_3691, "filter", ref _mc3715[261], Fn((V _arrowThis3749, int _argc3741, V p_3747, V i_3748, V _a3745, V _a3746, V[] _rest3742) => {
return (((ToNum(i_3748) % 2D) == 1D) ? V.True : V.False);
}, 2, "", true));
prof_3698 = Fn((V _arrowThis3757, int _argc3750, V L_3756, V _a3753, V _a3754, V _a3755, V[] _rest3751) => {
MC[] _mc3776 = _mc;
V A_3758 = default;
A_3758 = InvokeC(InvokeC(L_3756, "map", ref _mc3776[262], FnTup((V _arrowThis3775, int _argc3768, V p_3774, V _a3771, V _a3772, V _a3773, V[] _rest3769) => {
return new Tup(Call(ang_3694, V.Undef, p_3774), Call(rad_3695, V.Undef, p_3774));
}, 1, "", true)), "sort", ref _mc3776[263], Fn((V _arrowThis3767, int _argc3759, V a_3765, V b_3766, V _a3763, V _a3764, V[] _rest3760) => {
return ((V)((ToNum(GetI(a_3765, 0)) - ToNum(GetI(b_3766, 0)))));
}, 2, "", true));
return Fn((V _arrowThis3784, int _argc3777, V a_3783, V _a3780, V _a3781, V _a3782, V[] _rest3778) => {
if (Le(a_3783, GetI(GetI(A_3758, 0), 0))) {
return GetI(GetI(A_3758, 0), 1);
}
{
double i_3785 = 0;
i_3785 = 1D;
while (true) {
if (!(Lt(((V)(i_3785)), GetLen(A_3758)))) break;
if (Le(a_3783, GetI(GetIdx(A_3758, i_3785), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(A_3758, (i_3785 - 1D)), 1), GetI(GetIdx(A_3758, i_3785), 1), ((V)(((ToNum(a_3783) - ToNum(GetI(GetIdx(A_3758, (i_3785 - 1D)), 0))) / (ToNum(GetI(GetIdx(A_3758, i_3785), 0)) - ToNum(GetI(GetIdx(A_3758, (i_3785 - 1D)), 0)))))));
}
i_3785++;
}
}
return GetI(GetIdx(A_3758, (ToNum(GetLen(A_3758)) - 1D)), 1);
return default;
}, 1, "", true);
return default;
}, 1, "", true);
rim_3699 = new ArrBuilder().Add(c0_3692).Spread(V_3696).Add(c1_3693).V;
rv0_3700 = Call(prof_3698, V.Undef, rim_3699);
rt_3701 = Call(prof_3698, V.Undef, T_3697);
aE_3702 = System.Math.Abs(ToNum(Call(ang_3694, V.Undef, c0_3692)));
yc_3703 = (ToNum(Add(GetI(c0_3692, 1), GetI(c1_3693, 1))) / 2D);
rv_3704 = Fn((V _arrowThis3794, int _argc3787, V a_3793, V _a3790, V _a3791, V _a3792, V[] _rest3788) => {
return ((System.Math.Abs(ToNum(a_3793)) <= aE_3702) ? Call(rv0_3700, V.Undef, a_3793) : ((V)(((yc_3703 - ToNum(GetI(C_3687, 1))) / Max(0.3, (-FdLibm.Cos(ToNum(a_3793))))))));
}, 1, "", true);
zr_3705 = Fn((V _arrowThis3802, int _argc3795, V a_3801, V _a3798, V _a3799, V _a3800, V[] _rest3796) => {
IC[] _ic3803 = _ic;
return ((V)((ToNum(Add(zc_3688, ((V)((ToNum((!GetC(H_3686, "zt", ref _ic3803[1700]).IsNullish ? GetC(H_3686, "zt", ref _ic3803[1699]) : ((V)(9D)))) * Max(0D, FdLibm.Cos(ToNum(a_3801)))))))) - (ToNum((!GetC(H_3686, "zb", ref _ic3803[1702]).IsNullish ? GetC(H_3686, "zb", ref _ic3803[1701]) : ((V)(6D)))) * Max(0D, (-FdLibm.Cos(ToNum(a_3801))))))));
}, 1, "", true);
sh_3706 = FnTup((V _arrowThis3814, int _argc3804, V a_3810, V b_3811, V r_3812, V rz_3813, V[] _rest3805) => {
return new Tup(Add(GetI(C_3687, 0), ((V)(((ToNum(r_3812) * FdLibm.Cos(ToNum(b_3811))) * FdLibm.Sin(ToNum(a_3810)))))), ((V)((ToNum(GetI(C_3687, 1)) - ((ToNum(r_3812) * FdLibm.Cos(ToNum(b_3811))) * FdLibm.Cos(ToNum(a_3810)))))), ((V)(((ToNum(zc_3688) - (ToNum(rz_3813) * FdLibm.Sin(ToNum(b_3811)))) + ((ToNum(Call(zr_3705, V.Undef, a_3810)) - ToNum(zc_3688)) * FdLibm.Cos(ToNum(b_3811)))))));
}, 4, "", true);
nrm_3707 = FnTup((V _arrowThis3823, int _argc3815, V a_3821, V b_3822, V _a3819, V _a3820, V[] _rest3816) => {
return new Tup(((V)((FdLibm.Cos(ToNum(b_3822)) * FdLibm.Sin(ToNum(a_3821))))), ((V)(((-FdLibm.Cos(ToNum(b_3822))) * FdLibm.Cos(ToNum(a_3821))))), ((V)((-FdLibm.Sin(ToNum(b_3822))))));
}, 2, "", true);
A_3708 = InvokeC(InvokeC(rim_3699, "map", ref _mc3715[265], ang_3694), "concat", ref _mc3715[266], InvokeC(Arr(((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _mc3715[264], Fn((V _arrowThis3831, int _argc3824, V k_3830, V _a3827, V _a3828, V _a3829, V[] _rest3825) => {
return ((V)((aE_3702 + ((ToNum(k_3830) * (TAU_12 - (2D * aE_3702))) / 4D))));
}, 1, "", true)));
B_3709 = InvokeC(Arr(((V)(0D)), ((V)(18D)), ((V)(36D)), ((V)(54D)), ((V)(72D)), ((V)(90D))), "map", ref _mc3715[267], Fn((V _arrowThis3839, int _argc3832, V d_3838, V _a3835, V _a3836, V _a3837, V[] _rest3833) => {
return ((V)((ToNum(d_3838) * D2R_11)));
}, 1, "", true));
G_3710 = InvokeC(B_3709, "map", ref _mc3715[269], Fn((V _arrowThis3847, int _argc3840, V b_3846, V _a3843, V _a3844, V _a3845, V[] _rest3841) => {
MC[] _mc3856 = _mc;
return InvokeC(A_3708, "map", ref _mc3856[268], FnTup((V _arrowThis3855, int _argc3848, V a_3854, V _a3851, V _a3852, V _a3853, V[] _rest3849) => {
return CallT(sh_3706, V.Undef, a_3854, b_3846, Call(rv_3704, V.Undef, a_3854), RZ_3689);
}, 1, "", true));
}, 1, "", true));
QN_3711 = InvokeC(InvokeC(B_3709, "slice", ref _mc3715[271], ((V)(0D)), ((V)((-1D)))), "map", ref _mc3715[272], Fn((V _arrowThis3865, int _argc3857, V b_3863, V j_3864, V _a3861, V _a3862, V[] _rest3858) => {
MC[] _mc3876 = _mc;
return InvokeC(A_3708, "map", ref _mc3876[270], FnTup((V _arrowThis3874, int _argc3866, V a_3872, V i_3873, V _a3870, V _a3871, V[] _rest3867) => {
V a2_3875 = default;
a2_3875 = GetIdx(A_3708, (ToNum(Add(i_3873, ((V)(1D)))) % ToNum(GetLen(A_3708))));
if (Lt(a2_3875, a_3872)) {
a2_3875 = Add(a2_3875, ((V)(TAU_12)));
}
return CallT(nrm_3707, V.Undef, ((V)((ToNum(Add(a_3872, a2_3875)) / 2D))), ((V)((ToNum(Add(b_3863, GetK(B_3709, Add(j_3864, ((V)(1D)))))) / 2D))));
return default;
}, 2, "", true));
}, 2, "", true));
sp_3712 = Arr();
{
double k_3877 = 0;
k_3877 = 0D;
while (true) {
if (!(Lt(((V)(k_3877)), GetLen(T_3697)))) break;
V b1_3879 = default;
V b2_3880 = default;
V t_3881 = default;
double len_3882 = 0;
b1_3879 = GetIdx(V_3696, k_3877);
b2_3880 = GetIdx(V_3696, (k_3877 + 1D));
t_3881 = GetIdx(T_3697, k_3877);
len_3882 = (ToNum(Call(rad_3695, V.Undef, t_3881)) - (ToNum(Add(Call(rad_3695, V.Undef, b1_3879), Call(rad_3695, V.Undef, b2_3880))) / 2D));
PushC(sp_3712, ref _mc3715[273], Lit(ref _sh[29], _ln[29], Arr(GetI(b1_3879, 0), GetI(b1_3879, 1), Call(zr_3705, V.Undef, Call(ang_3694, V.Undef, b1_3879))), Arr(GetI(b2_3880, 0), GetI(b2_3880, 1), Call(zr_3705, V.Undef, Call(ang_3694, V.Undef, b2_3880))), Arr(GetI(t_3881, 0), GetI(t_3881, 1), ((V)((ToNum(Call(zr_3705, V.Undef, Call(ang_3694, V.Undef, t_3881))) - (len_3882 * ToNum(Add((!GetC(H_3686, "tilt", ref _ic3713[1704]).IsNullish ? GetC(H_3686, "tilt", ref _ic3713[1703]) : ((V)(1D))), ((V)((0.8 * Max(0D, FdLibm.Cos(ToNum(Call(ang_3694, V.Undef, t_3881)))))))))))))), Call(nrm_3707, V.Undef, Call(ang_3694, V.Undef, t_3881), ((V)(0D))), ((V)(len_3882)), GetLen(sp_3712)));
k_3877++;
}
}
InvokeC((GetC(H_3686, "rows", ref _ic3713[1706]) is var _t3909 && Truthy(_t3909) ? _t3909 : Arr()), "forEach", ref _mc3715[275], Fn((V _arrowThis3896, int _argc3883, V _a3885, V _a3886, V _a3887, V _a3888, V[] _rest3884) => {
MC[] _mc3908 = _mc;
IC[] _ic3906 = _ic;
double b_3897 = 0;
V full_3898 = default;
double stp_3899 = 0;
double a0_3900 = 0;
V bd_3891 = default;
V m_3893 = default;
V am_3895 = default;
{ V _t3889 = ListOf(_a3885);
{ V _t3890 = GetIdx(_t3889, 0D);
bd_3891 = _t3890; }
{ V _t3892 = GetIdx(_t3889, 1D);
m_3893 = _t3892; }
{ V _t3894 = GetIdx(_t3889, 2D);
am_3895 = _t3894; }
}
b_3897 = (ToNum(bd_3891) * D2R_11);
full_3898 = (GeN(am_3895, 180D) ? V.True : V.False);
stp_3899 = (((Truthy(full_3898) ? 360D : (2D * ToNum(am_3895))) / ToNum(m_3893)) * D2R_11);
a0_3900 = (Truthy(full_3898) ? (-System.Math.PI) : ((-ToNum(am_3895)) * D2R_11));
{
double j_3901 = 0;
j_3901 = 0D;
while (true) {
if (!(Lt(((V)(j_3901)), m_3893))) break;
double a_3903 = 0;
double da_3904 = 0;
double len_3905 = 0;
a_3903 = (a0_3900 + ((j_3901 + 0.5) * stp_3899));
da_3904 = (stp_3899 / 2D);
len_3905 = Max(2D, ((ToNum(Call(rt_3701, V.Undef, ((V)(a_3903)))) - ToNum(Call(rv_3704, V.Undef, ((V)(a_3903))))) * ToNum((GetC(H_3686, "lk", ref _ic3906[1705]) is var _t3907 && Truthy(_t3907) ? _t3907 : ((V)(0.9))))));
PushC(sp_3712, ref _mc3908[274], Lit(ref _sh[30], _ln[30], Call(sh_3706, V.Undef, ((V)((a_3903 - da_3904))), ((V)(b_3897)), Call(rv_3704, V.Undef, ((V)((a_3903 - da_3904)))), RZ_3689), Call(sh_3706, V.Undef, ((V)((a_3903 + da_3904))), ((V)(b_3897)), Call(rv_3704, V.Undef, ((V)((a_3903 + da_3904)))), RZ_3689), Call(sh_3706, V.Undef, ((V)(a_3903)), ((V)(b_3897)), Add(Call(rv_3704, V.Undef, ((V)(a_3903))), ((V)(len_3905))), Add(RZ_3689, ((V)(len_3905)))), Call(nrm_3707, V.Undef, ((V)(a_3903)), ((V)(b_3897))), ((V)(len_3905)), GetLen(sp_3712)));
j_3901++;
}
}
return default;
}, 1, "", true));
return Lit(ref _sh[32], _ln[32], A_3708, B_3709, G_3710, QN_3711, InvokeC(sp_3712, "map", ref _mc3715[276], Fn((V _arrowThis3917, int _argc3910, V s_3916, V _a3913, V _a3914, V _a3915, V[] _rest3911) => {
IC[] _ic3918 = _ic;
return Object_assign(s_3916, Lit(ref _sh[31], _ln[31], ((V)((Hypot((ToNum(GetI(GetC(s_3916, "b2", ref _ic3918[1707]), 0)) - ToNum(GetI(GetC(s_3916, "b1", ref _ic3918[1708]), 0))), (ToNum(GetI(GetC(s_3916, "b2", ref _ic3918[1709]), 1)) - ToNum(GetI(GetC(s_3916, "b1", ref _ic3918[1710]), 1))), (ToNum(GetI(GetC(s_3916, "b2", ref _ic3918[1711]), 2)) - ToNum(GetI(GetC(s_3916, "b1", ref _ic3918[1712]), 2)))) / 2D)))));
}, 1, "", true)));
return default;
}, 1, "hogBuild", false);
loop_72 = Fn((V _self3919, int _argc3920, V now_3926, V _a3923, V _a3924, V _a3925, V[] _rest3921) => {
MC[] _mc3944 = _mc;
IC[] _ic3932 = _ic;
V SP_3927 = default;
V N_3928 = default;
double F_3929 = 0;
double j_3930 = 0;
V c0_3931 = default;
if (_self3919.IsNullish) _self3919 = GlobalV;
SP_3927 = GetC(GV("window", ref _ic3932[1713]), "SquishPerf", ref _ic3932[1714]);
if (Truthy((SP_3927 is var _t3933 && !Truthy(_t3933) ? _t3933 : GetC(SP_3927, "freeze", ref _ic3932[1715])))) {
V back_3934 = default;
if (Truthy(raf_69)) {
Call(GV("cancelAnimationFrame", ref _ic3932[1716]), V.Undef, raf_69);
}
raf_69 = ((V)(0D));
last_70 = now_3926;
Call(GV("clearTimeout", ref _ic3932[1719]), V.Undef, GetC(loop_72, "fz", ref _ic3932[1718]));
back_3934 = Fn((V _arrowThis3941, int _argc3935, V _a3937, V _a3938, V _a3939, V _a3940, V[] _rest3936) => {
IC[] _ic3942 = _ic;
if (Truthy(GetC(SP_3927, "freeze", ref _ic3942[1720]))) {
SetC(loop_72, "fz", Call(GV("setTimeout", ref _ic3942[1721]), V.Undef, back_3934, ((V)(120D))), ref _ic3942[1722]);
return default;
}
if (Truthy(((!(Truthy(raf_69)) ? V.True : V.False) is var _t3943 && !Truthy(_t3943) ? _t3943 : GetC(ALL_68, "size", ref _ic3942[1723])))) {
raf_69 = Call(GV("requestAnimationFrame", ref _ic3942[1724]), V.Undef, loop_72);
}
return default;
}, 0, "", true);
SetC(loop_72, "fz", Call(GV("setTimeout", ref _ic3932[1725]), V.Undef, back_3934, ((V)(120D))), ref _ic3932[1726]);
return default;
}
raf_69 = (Truthy(GetC(ALL_68, "size", ref _ic3932[1728])) ? Call(GV("requestAnimationFrame", ref _ic3932[1727]), V.Undef, loop_72) : ((V)(0D)));
N_3928 = (Truthy((SP_3927 is var _t3945 && !Truthy(_t3945) ? _t3945 : GetC(SP_3927, "rigStride", ref _ic3932[1729]))) ? InvokeC(SP_3927, "rigStride", ref _mc3944[277]) : ((V)(1D)));
F_3929 = ToNum(SetC(loop_72, "f", ((V)((ToNum(Add((GetC(loop_72, "f", ref _ic3932[1730]) is var _t3946 && Truthy(_t3946) ? _t3946 : ((V)(0D))), ((V)(1D)))) % 997920D))), ref _ic3932[1731]));
j_3930 = 0D;
last_70 = now_3926;
c0_3931 = InvokeC(GV("performance", ref _ic3932[1732]), "now", ref _mc3944[278]);
InvokeC(ALL_68, "forEach", ref _mc3944[281], Fn((V _arrowThis3954, int _argc3947, V I_3953, V _a3950, V _a3951, V _a3952, V[] _rest3948) => {
MC[] _mc3958 = _mc;
IC[] _ic3956 = _ic;
double dt_3955 = 0;
if (Truthy(GetC(I_3953, "sqHold", ref _ic3956[1733]))) {
return default;
}
if (NumTruthy(((j_3930++ + F_3929) % ToNum(N_3928)))) {
return default;
}
if (Truthy((GetC(I_3953, "key", ref _ic3956[1734]) is var _t3957 && !Truthy(_t3957) ? _t3957 : GetC(GV("window", ref _ic3956[1735]), "SquishLazy", ref _ic3956[1736])))) {
InvokeC(GetC(GV("window", ref _ic3956[1738]), "SquishLazy", ref _ic3956[1739]), "need", ref _mc3958[279], GetC(I_3953, "key", ref _ic3956[1737]));
}
dt_3955 = H396(((ToNum(now_3926) - ToNum((GetC(I_3953, "sqT", ref _ic3956[1740]) is var _t3959 && Truthy(_t3959) ? _t3959 : ((V)((ToNum(now_3926) - (16D * ToNum(N_3928)))))))) / 1000D), 0.001, (1D / 20D));
SetC(I_3953, "sqT", now_3926, ref _ic3956[1741]);
try {
Call(tick_62, V.Undef, I_3953, now_3926, ((V)(dt_3955)));
} catch (System.Exception _ex3960) {
V e_3961 = default;
e_3961 = Caught(_ex3960);
if (!(Truthy(GetC(I_3953, "err", ref _ic3956[1742])))) {
SetC(I_3953, "err", ((V)(1D)), ref _ic3956[1743]);
InvokeC(GV("console", ref _ic3956[1744]), "error", ref _mc3958[280], ((V)("RiveRig")), e_3961);
}
}
return default;
}, 1, "", true));
if (Truthy(((SP_3927 is var _t3962 && !Truthy(_t3962) ? _t3962 : GetC(SP_3927, "rigCost", ref _ic3932[1745])) is var _t3963 && !Truthy(_t3963) ? _t3963 : ((V)(j_3930))))) {
InvokeC(SP_3927, "rigCost", ref _mc3944[283], ((V)((ToNum(InvokeC(GV("performance", ref _ic3932[1746]), "now", ref _mc3944[282])) - ToNum(c0_3931)))), N_3928);
}
return default;
}, 1, "loop", false);
rgbOf_81 = FnTup((V _self3964, int _argc3965, V e_3971, V _a3968, V _a3969, V _a3970, V[] _rest3966) => {
MC[] _mc3976 = _mc;
IC[] _ic3974 = _ic;
if (_self3964.IsNullish) _self3964 = GlobalV;
try {
V f_3972 = default;
V m_3973 = default;
f_3972 = (GetC(Call(GV("getComputedStyle", ref _ic3974[1747]), V.Undef, e_3971), "fill", ref _ic3974[1748]) is var _t3975 && Truthy(_t3975) ? _t3975 : ((V)("")));
m_3973 = InvokeC(f_3972, "match", ref _mc3976[284], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_3973)) {
V svg_3977 = default;
V g_3978 = default;
V cs_3979 = default;
svg_3977 = GetC(e_3971, "ownerSVGElement", ref _ic3974[1749]);
g_3978 = (svg_3977 is var _t3980 && !Truthy(_t3980) ? _t3980 : InvokeC(svg_3977, "querySelector", ref _mc3976[285], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_3973, 1)).S("\"]").End()))));
{
double i_3981 = 0;
i_3981 = 0D;
while (true) {
if (!(Truthy(((((i_3981 < 3D) ? V.True : V.False) is var _t3983 && !Truthy(_t3983) ? _t3983 : g_3978) is var _t3984 && !Truthy(_t3984) ? _t3984 : (!(Truthy(InvokeC(g_3978, "querySelector", ref _mc3976[286], ((V)("stop"))))) ? V.True : V.False))))) break;
V hr_3985 = default;
hr_3985 = InvokeC(((InvokeC(g_3978, "getAttribute", ref _mc3976[287], ((V)("href"))) is var _t3986 && Truthy(_t3986) ? _t3986 : InvokeC(g_3978, "getAttribute", ref _mc3976[288], ((V)("xlink:href")))) is var _t3987 && Truthy(_t3987) ? _t3987 : ((V)(""))), "slice", ref _mc3976[289], ((V)(1D)));
g_3978 = (Truthy(hr_3985) ? InvokeC(svg_3977, "querySelector", ref _mc3976[290], ((V)(JsStrBuf.Begin().S("[id=\"").V(hr_3985).S("\"]").End()))) : V.Null);
i_3981++;
}
}
cs_3979 = (Truthy(g_3978) ? InvokeC(InvokeC(new ArrBuilder().Spread(InvokeC(g_3978, "querySelectorAll", ref _mc3976[291], ((V)("stop")))).V, "map", ref _mc3976[292], FnTup((V _arrowThis3995, int _argc3988, V s_3994, V _a3991, V _a3992, V _a3993, V[] _rest3989) => {
IC[] _ic3996 = _ic;
return CallT(rgbP_80, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic3996[1751]), V.Undef, s_3994), "stopColor", ref _ic3996[1752]));
}, 1, "", true)), "filter", ref _mc3976[293], GV("Boolean", ref _ic3974[1750])) : Arr());
if (!(Truthy(GetLen(cs_3979)))) {
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc3976[295], Fn((V _arrowThis4004, int _argc3997, V i_4003, V _a4000, V _a4001, V _a4002, V[] _rest3998) => {
MC[] _mc4014 = _mc;
return ((V)((ToNum(InvokeC(cs_3979, "reduce", ref _mc4014[294], Fn((V _arrowThis4013, int _argc4005, V a_4011, V c_4012, V _a4009, V _a4010, V[] _rest4006) => {
return Add(a_4011, GetK(c_4012, i_4003));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(cs_3979)))));
}, 1, "", true)));
}
return Tup.Of((Call(rgbP_80, V.Undef, f_3972) is var _t4015 && Truthy(_t4015) ? _t4015 : Arr(((V)(200D)), ((V)(140D)), ((V)(100D)))));
} catch (System.Exception _ex4016) {
V x_4017 = default;
x_4017 = Caught(_ex4016);
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return default;
}, 1, "rgbOf", false);
hsl_82 = FnTup((V _self4018, int _argc4019, V _a4021, V _a4022, V _a4023, V _a4024, V[] _rest4020) => {
double mx_4032 = 0;
double mn_4033 = 0;
double l_4034 = 0;
double h_4035 = 0;
double s_4036 = 0;
V r_4027 = default;
V g_4029 = default;
V b_4031 = default;
if (_self4018.IsNullish) _self4018 = GlobalV;
{ V _t4025 = ListOf(_a4021);
{ V _t4026 = GetIdx(_t4025, 0D);
r_4027 = _t4026; }
{ V _t4028 = GetIdx(_t4025, 1D);
g_4029 = _t4028; }
{ V _t4030 = GetIdx(_t4025, 2D);
b_4031 = _t4030; }
}
r_4027 = ((V)((ToNum(r_4027) / 255D)));
g_4029 = ((V)((ToNum(g_4029) / 255D)));
b_4031 = ((V)((ToNum(b_4031) / 255D)));
mx_4032 = Max(ToNum(r_4027), ToNum(g_4029), ToNum(b_4031));
mn_4033 = Min(ToNum(r_4027), ToNum(g_4029), ToNum(b_4031));
l_4034 = ((mx_4032 + mn_4033) / 2D);
h_4035 = 0D;
s_4036 = 0D;
if ((mx_4032 != mn_4033)) {
double d_4037 = 0;
d_4037 = (mx_4032 - mn_4033);
s_4036 = ((l_4034 > 0.5) ? (d_4037 / ((2D - mx_4032) - mn_4033)) : (d_4037 / (mx_4032 + mn_4033)));
h_4035 = (SEqN(r_4027, mx_4032) ? (((ToNum(g_4029) - ToNum(b_4031)) / d_4037) + (Lt(g_4029, b_4031) ? 6D : 0D)) : (SEqN(g_4029, mx_4032) ? (((ToNum(b_4031) - ToNum(r_4027)) / d_4037) + 2D) : (((ToNum(r_4027) - ToNum(g_4029)) / d_4037) + 4D)));
h_4035 = (h_4035 / 6D);
}
return new Tup(((V)(h_4035)), ((V)(s_4036)), ((V)(l_4034)));
return default;
}, 1, "hsl", false);
hex_83 = Fn((V _self4038, int _argc4039, V _a4041, V _a4042, V _a4043, V _a4044, V[] _rest4040) => {
MC[] _mc4072 = _mc;
V f_4052 = default;
V h_4047 = default;
V s_4049 = default;
V l_4051 = default;
if (_self4038.IsNullish) _self4038 = GlobalV;
{ V _t4045 = ListOf(_a4041);
{ V _t4046 = GetIdx(_t4045, 0D);
h_4047 = _t4046; }
{ V _t4048 = GetIdx(_t4045, 1D);
s_4049 = _t4048; }
{ V _t4050 = GetIdx(_t4045, 2D);
l_4051 = _t4050; }
}
f_4052 = Fn((V _arrowThis4060, int _argc4053, V n_4059, V _a4056, V _a4057, V _a4058, V[] _rest4054) => {
double k_4061 = 0;
double a_4062 = 0;
k_4061 = (ToNum(Add(n_4059, ((V)((ToNum(h_4047) * 12D))))) % 12D);
a_4062 = (ToNum(s_4049) * Min(ToNum(l_4051), (1D - ToNum(l_4051))));
return ((V)(Round((255D * (ToNum(l_4051) - (a_4062 * Max((-1D), Min((k_4061 - 3D), (9D - k_4061), 1D))))))));
return default;
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(Arr(Call(f_4052, V.Undef, ((V)(0D))), Call(f_4052, V.Undef, ((V)(8D))), Call(f_4052, V.Undef, ((V)(4D)))), "map", ref _mc4072[298], Fn((V _arrowThis4070, int _argc4063, V v_4069, V _a4066, V _a4067, V _a4068, V[] _rest4064) => {
MC[] _mc4071 = _mc;
return InvokeC(InvokeC(v_4069, "toString", ref _mc4071[296], ((V)(16D))), "padStart", ref _mc4071[297], ((V)(2D)), ((V)("0")));
}, 1, "", true)), "join", ref _mc4072[299], ((V)("")))).End()));
return default;
}, 1, "hex", false);
lightSrc_87 = Fn((V _self4073, int _argc4074, V I_4080, V k_4081, V _a4078, V _a4079, V[] _rest4075) => {
MC[] _mc4100 = _mc;
IC[] _ic4083 = _ic;
V E_4082 = default;
if (_self4073.IsNullish) _self4073 = GlobalV;
E_4082 = (GetC(I_4080, "E", ref _ic4083[1753]) is var _t4084 && Truthy(_t4084) ? _t4084 : NewObj(0).V);
if (SEqS(k_4081, "head")) {
return GetC(E_4082, "skull", ref _ic4083[1754]);
}
if (SEqS(k_4081, "body")) {
return GetC(E_4082, "body", ref _ic4083[1755]);
}
if (SEqS(k_4081, "mane")) {
return GetC(E_4082, "mane", ref _ic4083[1756]);
}
if (SEqS(k_4081, "tail")) {
return GetC(E_4082, "tailF", ref _ic4083[1757]);
}
if ((SEqS(k_4081, "armL") || SEqS(k_4081, "armR"))) {
return (GetC(E_4082, "arms", ref _ic4083[1758]) is var _t4085 && !Truthy(_t4085) ? _t4085 : GetIdx(GetC(E_4082, "arms", ref _ic4083[1759]), (SEqS(k_4081, "armL") ? 0D : 1D)));
}
if ((SEqS(k_4081, "footL") || SEqS(k_4081, "footR"))) {
return ((GetC(E_4082, "feet", ref _ic4083[1760]) is var _t4086 && !Truthy(_t4086) ? _t4086 : GetIdx(GetC(E_4082, "feet", ref _ic4083[1761]), (SEqS(k_4081, "footL") ? 0D : 1D))) is var _t4087 && !Truthy(_t4087) ? _t4087 : GetC(GetIdx(GetC(E_4082, "feet", ref _ic4083[1762]), (SEqS(k_4081, "footL") ? 0D : 1D)), "f", ref _ic4083[1763]));
}
if ((SEqS(k_4081, "earL") || SEqS(k_4081, "earR"))) {
V e_4088 = default;
e_4088 = InvokeC((GetC(E_4082, "ears", ref _ic4083[1768]) is var _t4099 && Truthy(_t4099) ? _t4099 : Arr()), "find", ref _mc4100[300], Fn((V _arrowThis4096, int _argc4089, V x_4095, V _a4092, V _a4093, V _a4094, V[] _rest4090) => {
IC[] _ic4097 = _ic;
return (GetC(x_4095, "o", ref _ic4097[1764]) is var _t4098 && !Truthy(_t4098) ? _t4098 : (SEq(GetC(GetC(x_4095, "o", ref _ic4097[1765]), "parentNode", ref _ic4097[1766]), GetK(GetC(I_4080, "pg", ref _ic4097[1767]), k_4081)) ? V.True : V.False));
}, 1, "", true));
return (e_4088 is var _t4101 && !Truthy(_t4101) ? _t4101 : GetC(e_4088, "o", ref _ic4083[1769]));
}
return V.Null;
return default;
}, 2, "lightSrc", false);
applyLook_89 = Fn((V _self4102, int _argc4103, V I_4109, V _a4106, V _a4107, V _a4108, V[] _rest4104) => {
MC[] _mc4117 = _mc;
IC[] _ic4112 = _ic;
V LK_4110 = default;
V L_4111 = default;
if (_self4102.IsNullish) _self4102 = GlobalV;
LK_4110 = (!GetC(I_4109, "lookM", ref _ic4112[1771]).IsNullish ? GetC(I_4109, "lookM", ref _ic4112[1770]) : ((V)(LOOK_79)));
L_4111 = (Truthy(LK_4110) ? Object_assign(NewObj(0).V, (GetC(I_4109, "sceneL", ref _ic4112[1772]) is var _t4113 && Truthy(_t4113) ? _t4113 : LOOK0_77), (GetK(MODES_78, LK_4110) is var _t4114 && Truthy(_t4114) ? _t4114 : NewObj(0).V)) : V.Null);
if (Truthy((L_4111 is var _t4115 && !Truthy(_t4115) ? _t4115 : (SEq(GetC(L_4111, "lineC", ref _ic4112[1773]), V.Null) ? V.True : V.False)))) {
Delete(L_4111, "lineC");
}
if (Truthy(((L_4111 is var _t4116 && !Truthy(_t4116) ? _t4116 : (GetC(L_4111, "face", ref _ic4112[1774]).IsNullish ? V.True : V.False)) is var _t4118 && !Truthy(_t4118) ? _t4118 : InvokeC(FACE_88, "has", ref _mc4117[301], GetC(I_4109, "key", ref _ic4112[1775]))))) {
SetC(L_4111, "face", InvokeC(FACE_88, "get", ref _mc4117[302], GetC(I_4109, "key", ref _ic4112[1776])), ref _ic4112[1777]);
}
SetC(I_4109, "curL", L_4111, ref _ic4112[1778]);
if (Truthy(GetC(I_4109, "root", ref _ic4112[1779]))) {
Call(setLight_96, V.Undef, I_4109, L_4111);
}
SetC(I_4109, "olDirty", ((V)(1D)), ref _ic4112[1780]);
return default;
}, 1, "applyLook", false);
faceLines_90 = Fn((V _self4119, int _argc4120, V I_4126, V L_4127, V _a4124, V _a4125, V[] _rest4121) => {
MC[] _mc4156 = _mc;
IC[] _ic4132 = _ic;
V E_4128 = default;
V fw_4129 = default;
V NS_4130 = default;
V one_4131 = default;
if (_self4119.IsNullish) _self4119 = GlobalV;
E_4128 = (GetC(I_4126, "E", ref _ic4132[1781]) is var _t4133 && Truthy(_t4133) ? _t4133 : NewObj(0).V);
fw_4129 = ((L_4127 is var _t4134 && !Truthy(_t4134) ? _t4134 : GetC(L_4127, "face", ref _ic4132[1782])) is var _t4135 && Truthy(_t4135) ? _t4135 : ((V)(0D)));
NS_4130 = ((V)("http://www.w3.org/2000/svg"));
SetC(I_4126, "faceW", fw_4129, ref _ic4132[1783]);
one_4131 = Fn((V _arrowThis4144, int _argc4136, V e_4142, V w_4143, V _a4140, V _a4141, V[] _rest4137) => {
MC[] _mc4145 = _mc;
if (!(Truthy(e_4142))) {
return default;
}
if (Truthy(fw_4129)) {
InvokeC(e_4142, "setAttribute", ref _mc4145[303], ((V)("stroke")), Call(lineOf_84, V.Undef, Call(rgbOf_81, V.Undef, e_4142)));
InvokeC(e_4142, "setAttribute", ref _mc4145[304], ((V)("stroke-width")), ((V)(H400(ToNum(w_4143)))));
InvokeC(e_4142, "setAttribute", ref _mc4145[305], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4142, "setAttribute", ref _mc4145[306], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4145[308], Fn((V _arrowThis4153, int _argc4146, V a_4152, V _a4149, V _a4150, V _a4151, V[] _rest4147) => {
MC[] _mc4154 = _mc;
return InvokeC(e_4142, "removeAttribute", ref _mc4154[307], a_4152);
}, 1, "", true));
}
return default;
}, 2, "", true);
Call(one_4131, V.Undef, GetC(E_4128, "nose", ref _ic4132[1784]), ((V)((ToNum(fw_4129) * 1.7))));
Call(one_4131, V.Undef, GetC(E_4128, "mopen", ref _ic4132[1785]), ((V)((ToNum(fw_4129) * 1.7))));
if (Truthy(GetC(E_4128, "muzzle", ref _ic4132[1786]))) {
Call(one_4131, V.Undef, GetC(E_4128, "muzzle", ref _ic4132[1787]), ((V)((ToNum(fw_4129) * 1.6))));
if (Truthy(fw_4129)) {
InvokeC(GetC(E_4128, "muzzle", ref _ic4132[1790]), "setAttribute", ref _mc4156[309], ((V)("stroke")), Call(lineOf_84, V.Undef, Call(rgbOf_81, V.Undef, (GetC(E_4128, "skull", ref _ic4132[1788]) is var _t4155 && Truthy(_t4155) ? _t4155 : GetC(E_4128, "muzzle", ref _ic4132[1789])))));
InvokeC(GetC(E_4128, "muzzle", ref _ic4132[1791]), "setAttribute", ref _mc4156[310], ((V)("stroke-opacity")), ((V)("0.5")));
} else {
InvokeC(GetC(E_4128, "muzzle", ref _ic4132[1792]), "removeAttribute", ref _mc4156[311], ((V)("stroke-opacity")));
}
}
if (Truthy(GetC(E_4128, "mouth", ref _ic4132[1793]))) {
if (GetC(I_4126, "mouthW0", ref _ic4132[1794]).IsNullish) {
SetC(I_4126, "mouthW0", (InvokeC(GetC(E_4128, "mouth", ref _ic4132[1795]), "getAttribute", ref _mc4156[312], ((V)("stroke-width"))) is var _t4157 && Truthy(_t4157) ? _t4157 : ((V)("1.2"))), ref _ic4132[1796]);
}
InvokeC(GetC(E_4128, "mouth", ref _ic4132[1800]), "setAttribute", ref _mc4156[313], ((V)("stroke-width")), (Truthy(fw_4129) ? ((V)(H400(Max(ToNum(GetC(I_4126, "mouthW0", ref _ic4132[1797])), (ToNum(GetC(I_4126, "mouthW0", ref _ic4132[1798])) + (ToNum(fw_4129) * 0.55)))))) : GetC(I_4126, "mouthW0", ref _ic4132[1799])));
}
InvokeC((GetC(E_4128, "eyes", ref _ic4132[1814]) is var _t4182 && Truthy(_t4182) ? _t4182 : Arr()), "forEach", ref _mc4156[319], Fn((V _arrowThis4165, int _argc4158, V o_4164, V _a4161, V _a4162, V _a4163, V[] _rest4159) => {
MC[] _mc4168 = _mc;
IC[] _ic4166 = _ic;
if (!(Truthy(GetC(o_4164, "e", ref _ic4166[1801])))) {
return default;
}
if (Truthy(((!(Truthy(GetC(o_4164, "ring", ref _ic4166[1802]))) ? V.True : V.False) is var _t4167 && !Truthy(_t4167) ? _t4167 : fw_4129))) {
SetC(o_4164, "ring", InvokeC(GV("document", ref _ic4166[1803]), "createElementNS", ref _mc4168[314], NS_4130, ((V)("path"))), ref _ic4166[1804]);
InvokeC(Arr(((V)("fill")), ((V)("none")), ((V)("stroke-linecap")), ((V)("round")), ((V)("stroke-linejoin")), ((V)("round")), ((V)("pointer-events")), ((V)("none")), ((V)("data-lt")), ((V)("1"))), "reduce", ref _mc4168[316], Fn((V _arrowThis4179, int _argc4169, V k_4175, V v_4176, V i_4177, V a_4178, V[] _rest4170) => {
MC[] _mc4181 = _mc;
IC[] _ic4180 = _ic;
if (NumTruthy((ToNum(i_4177) % 2D))) {
InvokeC(GetC(o_4164, "ring", ref _ic4180[1805]), "setAttribute", ref _mc4181[315], GetIdx(a_4178, (ToNum(i_4177) - 1D)), v_4176);
}
return k_4175;
return default;
}, 4, "", true), ((V)(0D)));
InvokeC(GetC(o_4164, "e", ref _ic4166[1807]), "before", ref _mc4168[317], GetC(o_4164, "ring", ref _ic4166[1806]));
SetC(o_4164, "ringD", V.Null, ref _ic4166[1808]);
}
if (Truthy(GetC(o_4164, "ring", ref _ic4166[1809]))) {
SetC(GetC(GetC(o_4164, "ring", ref _ic4166[1810]), "style", ref _ic4166[1811]), "display", ((V)((Truthy(fw_4129) ? "" : "none"))), ref _ic4166[1812]);
InvokeC(GetC(o_4164, "ring", ref _ic4166[1813]), "setAttribute", ref _mc4168[318], ((V)("stroke")), ((V)("#1c1024")));
}
return default;
}, 1, "", true));
return default;
}, 2, "faceLines", false);
sqSvgPt_91 = Fn((V _self4183, int _argc4184, V e_4190, V x_4191, V y_4192, V _a4189, V[] _rest4185) => {
MC[] _mc4196 = _mc;
IC[] _ic4195 = _ic;
V s_4193 = default;
V q_4194 = default;
if (_self4183.IsNullish) _self4183 = GlobalV;
s_4193 = GetC(e_4190, "ownerSVGElement", ref _ic4195[1815]);
if ((!(Truthy(s_4193)) || !(Truthy(GetC(s_4193, "createSVGPoint", ref _ic4195[1816]))))) {
return New(GV("DOMPoint", ref _ic4195[1817]), x_4191, y_4192);
}
q_4194 = InvokeC(s_4193, "createSVGPoint", ref _mc4196[320]);
SetC(q_4194, "x", x_4191, ref _ic4195[1818]);
SetC(q_4194, "y", y_4192, ref _ic4195[1819]);
return q_4194;
return default;
}, 3, "sqSvgPt", false);
outlineEls_92 = Fn((V _self4197, int _argc4198, V I_4204, V _a4201, V _a4202, V _a4203, V[] _rest4199) => {
MC[] _mc4229 = _mc;
IC[] _ic4227 = _ic;
V root_4205 = default;
V els_4206 = default;
V info_4207 = default;
V all_4208 = default;
V late_4209 = default;
V tubes_4210 = default;
V filledT_4211 = default;
V rb_4212 = default;
double RA_4213 = 0;
V each_4214 = default;
V RSE_4215 = default;
V PART_4216 = default;
V roleOf_4217 = default;
V footOf_4218 = default;
V BE_4219 = default;
V fillA_4220 = default;
V @out_4221 = default;
V R0_4222 = default;
V rs_4223 = default;
V grp_4224 = default;
double ci_4225 = 0;
V tb_4226 = default;
if (_self4197.IsNullish) _self4197 = GlobalV;
root_4205 = (GetC(I_4204, "root", ref _ic4227[1820]) is var _t4228 && Truthy(_t4228) ? _t4228 : GetC(I_4204, "art", ref _ic4227[1821]));
if (((!(Truthy(root_4205)) || !(Truthy(GetC(root_4205, "getCTM", ref _ic4227[1822])))) || !(Truthy(InvokeC(root_4205, "getCTM", ref _mc4229[321]))))) {
return V.Null;
}
els_4206 = InvokeC(new ArrBuilder().Spread(InvokeC(root_4205, "querySelectorAll", ref _mc4229[323], ((V)("path,ellipse,circle,rect,polygon")))).V, "filter", ref _mc4229[324], Fn((V _arrowThis4237, int _argc4230, V e_4236, V _a4233, V _a4234, V _a4235, V[] _rest4231) => {
MC[] _mc4238 = _mc;
return (!(Truthy(InvokeC(e_4236, "closest", ref _mc4238[322], ((V)("defs,clipPath,mask,pattern,[data-lt]"))))) ? V.True : V.False);
}, 1, "", true));
info_4207 = Arr();
all_4208 = Arr();
late_4209 = Arr();
tubes_4210 = Arr();
filledT_4211 = New(GV("Set", ref _ic4227[1823]));
rb_4212 = InvokeC(root_4205, "getBoundingClientRect", ref _mc4229[325]);
RA_4213 = Max(1D, (ToNum(GetC(rb_4212, "width", ref _ic4227[1824])) * ToNum(GetC(rb_4212, "height", ref _ic4227[1825]))));
each_4214 = Arr();
RSE_4215 = Call(Fn((V _arrowThis4246, int _argc4239, V q_4245, V _a4242, V _a4243, V _a4244, V[] _rest4240) => {
IC[] _ic4247 = _ic;
return (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(q_4245, "a", ref _ic4247[1826])) * ToNum(GetC(q_4245, "d", ref _ic4247[1827]))) - (ToNum(GetC(q_4245, "b", ref _ic4247[1828])) * ToNum(GetC(q_4245, "c", ref _ic4247[1829])))))))) is var _t4248 && Truthy(_t4248) ? _t4248 : ((V)(1D)));
}, 1, "", true), V.Undef, InvokeC(root_4205, "getCTM", ref _mc4229[326]));
PART_4216 = New(GV("Set", ref _ic4227[1830]), Arr(((V)("head")), ((V)("arm")), ((V)("hand")), ((V)("foot")), ((V)("leg")), ((V)("wing")), ((V)("tail")), ((V)("earF")), ((V)("earP")), ((V)("pup"))));
roleOf_4217 = New(GV("Map", ref _ic4227[1831]));
InvokeC((GetC(I_4204, "items", ref _ic4227[1836]) is var _t4261 && Truthy(_t4261) ? _t4261 : Arr()), "forEach", ref _mc4229[330], Fn((V _arrowThis4256, int _argc4249, V q_4255, V _a4252, V _a4253, V _a4254, V[] _rest4250) => {
MC[] _mc4259 = _mc;
IC[] _ic4257 = _ic;
if (Truthy((q_4255 is var _t4258 && !Truthy(_t4258) ? _t4258 : GetC(q_4255, "e", ref _ic4257[1832])))) {
InvokeC(roleOf_4217, "set", ref _mc4259[329], GetC(q_4255, "e", ref _ic4257[1833]), (InvokeC(PART_4216, "has", ref _mc4259[327], GetC(q_4255, "role", ref _ic4257[1834])) is var _t4260 && Truthy(_t4260) ? _t4260 : InvokeC(PART_4216, "has", ref _mc4259[328], GetC(q_4255, "pet", ref _ic4257[1835]))));
}
return default;
}, 1, "", true));
footOf_4218 = New(GV("Map", ref _ic4227[1837]));
BE_4219 = ((!(Truthy(GetC(I_4204, "generic", ref _ic4227[1838]))) ? V.True : V.False) is var _t4262 && !Truthy(_t4262) ? _t4262 : GetC(I_4204, "E", ref _ic4227[1839]));
if (Truthy(BE_4219)) {
InvokeC(InvokeC(Arr(GetC(BE_4219, "skull", ref _ic4227[1843]), GetC(BE_4219, "tailF", ref _ic4227[1844])), "concat", ref _mc4229[333], (GetC(BE_4219, "arms", ref _ic4227[1840]) is var _t4272 && Truthy(_t4272) ? _t4272 : Arr()), InvokeC((GetC(BE_4219, "ears", ref _ic4227[1842]) is var _t4283 && Truthy(_t4283) ? _t4283 : Arr()), "map", ref _mc4229[332], Fn((V _arrowThis4280, int _argc4273, V x_4279, V _a4276, V _a4277, V _a4278, V[] _rest4274) => {
IC[] _ic4281 = _ic;
return (x_4279 is var _t4282 && !Truthy(_t4282) ? _t4282 : GetC(x_4279, "o", ref _ic4281[1841]));
}, 1, "", true))), "forEach", ref _mc4229[334], Fn((V _arrowThis4270, int _argc4263, V e_4269, V _a4266, V _a4267, V _a4268, V[] _rest4264) => {
MC[] _mc4271 = _mc;
if (Truthy(e_4269)) {
InvokeC(roleOf_4217, "set", ref _mc4271[331], e_4269, (true ? V.True : V.False));
}
return default;
}, 1, "", true));
InvokeC((GetC(BE_4219, "feet", ref _ic4227[1848]) is var _t4296 && Truthy(_t4296) ? _t4296 : Arr()), "forEach", ref _mc4229[337], Fn((V _arrowThis4292, int _argc4284, V f_4290, V i_4291, V _a4288, V _a4289, V[] _rest4285) => {
MC[] _mc4295 = _mc;
IC[] _ic4293 = _ic;
if (Truthy((f_4290 is var _t4294 && !Truthy(_t4294) ? _t4294 : GetC(f_4290, "f", ref _ic4293[1845])))) {
InvokeC(roleOf_4217, "set", ref _mc4295[335], GetC(f_4290, "f", ref _ic4293[1846]), (true ? V.True : V.False));
InvokeC(footOf_4218, "set", ref _mc4295[336], GetC(f_4290, "f", ref _ic4293[1847]), ((V)((Truthy(i_4291) ? "footR" : "footL"))));
}
return default;
}, 2, "", true));
if (Truthy(GetC(BE_4219, "collar", ref _ic4227[1849]))) {
InvokeC(roleOf_4217, "set", ref _mc4229[338], GetC(BE_4219, "collar", ref _ic4227[1850]), (true ? V.True : V.False));
}
}
fillA_4220 = Fn((V _arrowThis4305, int _argc4297, V e_4303, V cs_4304, V _a4301, V _a4302, V[] _rest4298) => {
MC[] _mc4310 = _mc;
IC[] _ic4308 = _ic;
double a_4306 = 0;
V m_4307 = default;
a_4306 = ToNum(GetC(cs_4304, "fillOpacity", ref _ic4308[1851]));
m_4307 = InvokeC((GetC(cs_4304, "fill", ref _ic4308[1852]) is var _t4309 && Truthy(_t4309) ? _t4309 : ((V)(""))), "match", ref _mc4310[339], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_4307)) {
V svg_4311 = default;
V g_4312 = default;
V st_4313 = default;
svg_4311 = GetC(e_4303, "ownerSVGElement", ref _ic4308[1853]);
g_4312 = (svg_4311 is var _t4314 && !Truthy(_t4314) ? _t4314 : InvokeC(svg_4311, "querySelector", ref _mc4310[340], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_4307, 1)).S("\"]").End()))));
st_4313 = (Truthy(g_4312) ? new ArrBuilder().Spread(InvokeC(g_4312, "querySelectorAll", ref _mc4310[341], ((V)("stop")))).V : Arr());
if (Truthy(GetLen(st_4313))) {
a_4306 = (a_4306 * (ToNum(InvokeC(st_4313, "reduce", ref _mc4310[342], Fn((V _arrowThis4323, int _argc4315, V t_4321, V x_4322, V _a4319, V _a4320, V[] _rest4316) => {
IC[] _ic4324 = _ic;
return Add(t_4321, ((V)(ToNum(GetC(Call(GV("getComputedStyle", ref _ic4324[1854]), V.Undef, x_4322), "stopOpacity", ref _ic4324[1855])))));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(st_4313))));
}
}
return ((V)(a_4306));
return default;
}, 2, "", true);
InvokeC(els_4206, "forEach", ref _mc4229[360], Fn((V _arrowThis4332, int _argc4325, V e_4331, V _a4328, V _a4329, V _a4330, V[] _rest4326) => {
MC[] _mc4348 = _mc;
IC[] _ic4344 = _ic;
V cs_4333 = default;
double op_4334 = 0;
V cl_4335 = default;
V a_4336 = default;
V hid_4337 = default;
V ctm_4338 = default;
double fa_4339 = 0;
V it_4340 = default;
V olg_4341 = default;
V ss_4342 = default;
V r_4343 = default;
cs_4333 = Call(GV("getComputedStyle", ref _ic4344[1856]), V.Undef, e_4331);
if ((!(Truthy(GetC(cs_4333, "fill", ref _ic4344[1857]))) || SEqS(GetC(cs_4333, "fill", ref _ic4344[1858]), "none"))) {
if (Truthy(((((((SEqS(GetC(e_4331, "tagName", ref _ic4344[1859]), "path") ? V.True : V.False) is var _t4345 && !Truthy(_t4345) ? _t4345 : GetC(cs_4333, "stroke", ref _ic4344[1860])) is var _t4346 && !Truthy(_t4346) ? _t4346 : (!SEqS(GetC(cs_4333, "stroke", ref _ic4344[1861]), "none") ? V.True : V.False)) is var _t4347 && !Truthy(_t4347) ? _t4347 : ((!(Truthy(GetC(cs_4333, "strokeDasharray", ref _ic4344[1862]))) || SEqS(GetC(cs_4333, "strokeDasharray", ref _ic4344[1863]), "none")) ? V.True : V.False)) is var _t4349 && !Truthy(_t4349) ? _t4349 : (!(Truthy(InvokeC(e_4331, "getAttribute", ref _mc4348[343], ((V)("clip-path"))))) ? V.True : V.False)) is var _t4350 && !Truthy(_t4350) ? _t4350 : (!(Truthy(InvokeC(e_4331, "getAttribute", ref _mc4348[344], ((V)("mask"))))) ? V.True : V.False)))) {
PushC(tubes_4210, ref _mc4348[345], e_4331);
}
return default;
}
if (SEqS(GetC(cs_4333, "visibility", ref _ic4344[1864]), "hidden")) {
return default;
}
op_4334 = (SEqS(GetC(cs_4333, "display", ref _ic4344[1866]), "none") ? 0D : ToNum(GetC(cs_4333, "opacity", ref _ic4344[1865])));
cl_4335 = (!(!(Truthy((InvokeC(e_4331, "getAttribute", ref _mc4348[346], ((V)("clip-path"))) is var _t4351 && Truthy(_t4351) ? _t4351 : InvokeC(e_4331, "getAttribute", ref _mc4348[347], ((V)("mask"))))))) ? V.True : V.False);
a_4336 = GetC(e_4331, "parentNode", ref _ic4344[1867]);
hid_4337 = (SEqS(GetC(cs_4333, "display", ref _ic4344[1868]), "none") ? V.True : V.False);
while (Truthy(((a_4336 is var _t4352 && !Truthy(_t4352) ? _t4352 : (!SEq(a_4336, root_4205) ? V.True : V.False)) is var _t4353 && !Truthy(_t4353) ? _t4353 : (SEqN(GetC(a_4336, "nodeType", ref _ic4344[1869]), 1D) ? V.True : V.False)))) {
V s2_4354 = default;
if (Truthy(((InvokeC(a_4336, "getAttribute", ref _mc4348[348], ((V)("clip-path"))) is var _t4355 && Truthy(_t4355) ? _t4355 : InvokeC(a_4336, "getAttribute", ref _mc4348[349], ((V)("mask")))) is var _t4358 && !Truthy(_t4358) ? _t4358 : (!(Truthy(((BE_4219 is var _t4356 && !Truthy(_t4356) ? _t4356 : InvokeC(roleOf_4217, "get", ref _mc4348[350], e_4331)) is var _t4357 && !Truthy(_t4357) ? _t4357 : (SEq(GetC(a_4336, "parentNode", ref _ic4344[1870]), root_4205) ? V.True : V.False)))) ? V.True : V.False)))) {
cl_4335 = (true ? V.True : V.False);
}
s2_4354 = Call(GV("getComputedStyle", ref _ic4344[1871]), V.Undef, a_4336);
if (SEqS(GetC(s2_4354, "display", ref _ic4344[1872]), "none")) {
hid_4337 = (true ? V.True : V.False);
break;
}
op_4334 = (op_4334 * ToNum(GetC(s2_4354, "opacity", ref _ic4344[1873])));
a_4336 = GetC(a_4336, "parentNode", ref _ic4344[1874]);
}
if (Truthy((hid_4337 is var _t4359 && Truthy(_t4359) ? _t4359 : ((op_4334 < 0.5) ? V.True : V.False)))) {
if (!(Truthy(cl_4335))) {
PushC(late_4209, ref _mc4348[351], e_4331);
}
return default;
}
ctm_4338 = InvokeC(e_4331, "getCTM", ref _mc4348[352]);
if (!(Truthy(ctm_4338))) {
return default;
}
fa_4339 = (ToNum(Call(fillA_4220, V.Undef, e_4331, cs_4333)) * op_4334);
it_4340 = Lit(ref _sh[33], _ln[33], e_4331, ctm_4338, InvokeC(ctm_4338, "inverse", ref _mc4348[353]), GetLen(all_4208));
if ((fa_4339 >= 0.35)) {
PushC(all_4208, ref _mc4348[354], it_4340);
}
olg_4341 = ((!(Truthy(cl_4335)) ? V.True : V.False) is var _t4360 && !Truthy(_t4360) ? _t4360 : InvokeC(e_4331, "closest", ref _mc4348[355], ((V)("[data-ol]"))));
if (Truthy((olg_4341 is var _t4361 && !Truthy(_t4361) ? _t4361 : ((fa_4339 >= 0.6) ? V.True : V.False)))) {
PushC(each_4214, ref _mc4348[357], Lit(ref _sh[34], _ln[34], e_4331, Call(rgbOf_81, V.Undef, e_4331), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(ctm_4338, "a", ref _ic4344[1875])) * ToNum(GetC(ctm_4338, "d", ref _ic4344[1876]))) - (ToNum(GetC(ctm_4338, "b", ref _ic4344[1877])) * ToNum(GetC(ctm_4338, "c", ref _ic4344[1878])))))) / ToNum(RSE_4215)))) is var _t4362 && Truthy(_t4362) ? _t4362 : ((V)(1D))), (true ? V.True : V.False), (((V)(ToNum(InvokeC(olg_4341, "getAttribute", ref _mc4348[356], ((V)("data-ol")))))) is var _t4363 && Truthy(_t4363) ? _t4363 : ((V)(1D)))));
return default;
}
ss_4342 = (((((!(Truthy(cl_4335)) && (fa_4339 >= 0.6)) ? V.True : V.False) is var _t4364 && !Truthy(_t4364) ? _t4364 : GetC(cs_4333, "stroke", ref _ic4344[1879])) is var _t4365 && !Truthy(_t4365) ? _t4365 : (!SEqS(GetC(cs_4333, "stroke", ref _ic4344[1880]), "none") ? V.True : V.False)) is var _t4366 && !Truthy(_t4366) ? _t4366 : (SEq(GetC(cs_4333, "stroke", ref _ic4344[1881]), GetC(cs_4333, "fill", ref _ic4344[1882])) ? V.True : V.False));
if (Truthy(ss_4342)) {
SetC(it_4340, "ss", ((V)(1D)), ref _ic4344[1883]);
}
if (Truthy(((cl_4335 is var _t4367 && Truthy(_t4367) ? _t4367 : ((fa_4339 < 0.6) ? V.True : V.False)) is var _t4370 && Truthy(_t4370) ? _t4370 : ((GetC(cs_4333, "stroke", ref _ic4344[1884]) is var _t4368 && !Truthy(_t4368) ? _t4368 : (!SEqS(GetC(cs_4333, "stroke", ref _ic4344[1885]), "none") ? V.True : V.False)) is var _t4369 && !Truthy(_t4369) ? _t4369 : (!(Truthy(ss_4342)) ? V.True : V.False))))) {
return default;
}
r_4343 = InvokeC(e_4331, "getBoundingClientRect", ref _mc4348[358]);
if (((ToNum(GetC(r_4343, "width", ref _ic4344[1886])) * ToNum(GetC(r_4343, "height", ref _ic4344[1887]))) < (RA_4213 * 0.004))) {
return default;
}
PushC(info_4207, ref _mc4348[359], it_4340);
return default;
}, 1, "", true));
@out_4221 = Arr();
R0_4222 = InvokeC(root_4205, "getCTM", ref _mc4229[361]);
rs_4223 = (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(R0_4222, "a", ref _ic4227[1888])) * ToNum(GetC(R0_4222, "d", ref _ic4227[1889]))) - (ToNum(GetC(R0_4222, "b", ref _ic4227[1890])) * ToNum(GetC(R0_4222, "c", ref _ic4227[1891])))))))) is var _t4371 && Truthy(_t4371) ? _t4371 : ((V)(1D)));
InvokeC(info_4207, "forEach", ref _mc4229[375], Fn((V _arrowThis4380, int _argc4372, V it_4378, V i_4379, V _a4376, V _a4377, V[] _rest4373) => {
MC[] _mc4389 = _mc;
IC[] _ic4388 = _ic;
V len_4381 = default;
V bb_4382 = default;
double N_4383 = 0;
double cov_4384 = 0;
V under_4385 = default;
V bx_4386 = default;
V by_4387 = default;
len_4381 = ((V)(0D));
bb_4382 = V.Null;
try {
len_4381 = InvokeC(GetC(it_4378, "e", ref _ic4388[1892]), "getTotalLength", ref _mc4389[362]);
bb_4382 = InvokeC(GetC(it_4378, "e", ref _ic4388[1893]), "getBBox", ref _mc4389[363]);
} catch (System.Exception _ex4390) {
V x_4391 = default;
x_4391 = Caught(_ex4390);

}
if ((!(Truthy(len_4381)) || !(Truthy(bb_4382)))) {
return default;
}
N_4383 = 28D;
cov_4384 = 0D;
under_4385 = InvokeC(all_4208, "slice", ref _mc4389[364], ((V)(0D)), GetC(it_4378, "idx", ref _ic4388[1894]));
bx_4386 = Add(GetC(bb_4382, "x", ref _ic4388[1895]), ((V)((ToNum(GetC(bb_4382, "width", ref _ic4388[1896])) / 2D))));
by_4387 = Add(GetC(bb_4382, "y", ref _ic4388[1897]), ((V)((ToNum(GetC(bb_4382, "height", ref _ic4388[1898])) / 2D))));
{
double j_4392 = 0;
j_4392 = 0D;
while (true) {
if (!((j_4392 < N_4383))) break;
V p0_4394 = default;
double vx_4395 = 0;
double vy_4396 = 0;
V vl_4397 = default;
double nd_4398 = 0;
V sp_4399 = default;
p0_4394 = InvokeC(GetC(it_4378, "e", ref _ic4388[1899]), "getPointAtLength", ref _mc4389[365], ((V)(((ToNum(len_4381) * (j_4392 + 0.5)) / N_4383))));
vx_4395 = (ToNum(bx_4386) - ToNum(GetC(p0_4394, "x", ref _ic4388[1900])));
vy_4396 = (ToNum(by_4387) - ToNum(GetC(p0_4394, "y", ref _ic4388[1901])));
vl_4397 = (((V)(Hypot(vx_4395, vy_4396))) is var _t4400 && Truthy(_t4400) ? _t4400 : ((V)(1D)));
nd_4398 = Min(1.2, (ToNum(vl_4397) * 0.5));
sp_4399 = InvokeC(New(GV("DOMPoint", ref _ic4388[1905]), Add(GetC(p0_4394, "x", ref _ic4388[1903]), ((V)(((vx_4395 / ToNum(vl_4397)) * nd_4398)))), Add(GetC(p0_4394, "y", ref _ic4388[1904]), ((V)(((vy_4396 / ToNum(vl_4397)) * nd_4398))))), "matrixTransform", ref _mc4389[366], GetC(it_4378, "ctm", ref _ic4388[1902]));
{
double k_4401 = 0;
k_4401 = 0D;
while (true) {
if (!(Lt(((V)(k_4401)), GetLen(under_4385)))) break;
V lp_4403 = default;
if (Truthy(((GetC(it_4378, "ss", ref _ic4388[1906]) is var _t4404 && !Truthy(_t4404) ? _t4404 : GetC(GetIdx(under_4385, k_4401), "ss", ref _ic4388[1907])) is var _t4405 && !Truthy(_t4405) ? _t4405 : (SEq(GetC(GetC(GetIdx(under_4385, k_4401), "e", ref _ic4388[1908]), "parentNode", ref _ic4388[1909]), GetC(GetC(it_4378, "e", ref _ic4388[1910]), "parentNode", ref _ic4388[1911])) ? V.True : V.False)))) {
goto _cont4402;
}
lp_4403 = InvokeC(sp_4399, "matrixTransform", ref _mc4389[367], GetC(GetIdx(under_4385, k_4401), "inv", ref _ic4388[1912]));
if (Truthy(InvokeC(GetC(GetIdx(under_4385, k_4401), "e", ref _ic4388[1916]), "isPointInFill", ref _mc4389[368], Call(sqSvgPt_91, V.Undef, GetC(GetIdx(under_4385, k_4401), "e", ref _ic4388[1913]), GetC(lp_4403, "x", ref _ic4388[1914]), GetC(lp_4403, "y", ref _ic4388[1915]))))) {
cov_4384++;
break;
}
_cont4402: ;
k_4401++;
}
}
j_4392++;
}
}
if (Truthy(GetC(it_4378, "ss", ref _ic4388[1917]))) {
if (Truthy(((((cov_4384 / N_4383) < 0.88) ? V.True : V.False) is var _t4406 && Truthy(_t4406) ? _t4406 : InvokeC(roleOf_4217, "get", ref _mc4389[369], GetC(it_4378, "e", ref _ic4388[1918]))))) {
PushC(tubes_4210, ref _mc4389[370], GetC(it_4378, "e", ref _ic4388[1919]));
InvokeC(filledT_4211, "add", ref _mc4389[371], GetC(it_4378, "e", ref _ic4388[1920]));
}
return default;
}
if (Truthy(((((cov_4384 / N_4383) < 0.88) ? V.True : V.False) is var _t4407 && Truthy(_t4407) ? _t4407 : InvokeC(roleOf_4217, "get", ref _mc4389[372], GetC(it_4378, "e", ref _ic4388[1921]))))) {
PushC(@out_4221, ref _mc4389[374], Lit(ref _sh[35], _ln[35], GetC(it_4378, "e", ref _ic4388[1922]), Call(rgbOf_81, V.Undef, GetC(it_4378, "e", ref _ic4388[1923])), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(GetC(it_4378, "ctm", ref _ic4388[1924]), "a", ref _ic4388[1925])) * ToNum(GetC(GetC(it_4378, "ctm", ref _ic4388[1926]), "d", ref _ic4388[1927]))) - (ToNum(GetC(GetC(it_4378, "ctm", ref _ic4388[1928]), "b", ref _ic4388[1929])) * ToNum(GetC(GetC(it_4378, "ctm", ref _ic4388[1930]), "c", ref _ic4388[1931])))))) / ToNum(rs_4223)))) is var _t4408 && Truthy(_t4408) ? _t4408 : ((V)(1D))), (((cov_4384 / N_4383) >= 0.88) ? V.True : V.False), InvokeC(footOf_4218, "get", ref _mc4389[373], GetC(it_4378, "e", ref _ic4388[1932]))));
}
return default;
}, 2, "", true));
grp_4224 = New(GV("Map", ref _ic4227[1933]));
InvokeC(@out_4221, "forEach", ref _mc4229[383], Fn((V _arrowThis4416, int _argc4409, V o_4415, V _a4412, V _a4413, V _a4414, V[] _rest4410) => {
MC[] _mc4420 = _mc;
IC[] _ic4418 = _ic;
V k_4417 = default;
k_4417 = ((V)(JsStrBuf.Begin().V(((GetC(GetC(o_4415, "e", ref _ic4418[1934]), "parentNode", ref _ic4418[1935]) is var _t4419 && !Truthy(_t4419) ? _t4419 : GetC(GetC(GetC(o_4415, "e", ref _ic4418[1936]), "parentNode", ref _ic4418[1937]), "__olk", ref _ic4418[1938])) is var _t4421 && Truthy(_t4421) ? _t4421 : SetC(GetC(GetC(o_4415, "e", ref _ic4418[1940]), "parentNode", ref _ic4418[1941]), "__olk", InvokeC(GV("Math", ref _ic4418[1939]), "random", ref _mc4420[376]), ref _ic4418[1942]))).S(":").V(InvokeC(InvokeC(GetC(o_4415, "col", ref _ic4418[1943]), "map", ref _mc4420[377], Fn((V _arrowThis4429, int _argc4422, V v_4428, V _a4425, V _a4426, V _a4427, V[] _rest4423) => {
return ((V)(Round((ToNum(v_4428) / 22D))));
}, 1, "", true)), "join", ref _mc4420[378], ((V)(",")))).End()));
PushC((InvokeC(grp_4224, "get", ref _mc4420[379], k_4417) is var _t4430 && Truthy(_t4430) ? _t4430 : InvokeC(InvokeC(grp_4224, "set", ref _mc4420[380], k_4417, Arr()), "get", ref _mc4420[381], k_4417)), ref _mc4420[382], o_4415);
return default;
}, 1, "", true));
ci_4225 = 0D;
InvokeC(grp_4224, "forEach", ref _mc4229[385], Fn((V _arrowThis4438, int _argc4431, V list_4437, V _a4434, V _a4435, V _a4436, V[] _rest4432) => {
MC[] _mc4448 = _mc;
if (GeN(GetLen(list_4437), 5D)) {
ci_4225++;
InvokeC(list_4437, "forEach", ref _mc4448[384], Fn((V _arrowThis4446, int _argc4439, V o_4445, V _a4442, V _a4443, V _a4444, V[] _rest4440) => {
IC[] _ic4447 = _ic;
SetC(o_4445, "cl", ((V)(ci_4225)), ref _ic4447[1944]);
return default;
}, 1, "", true));
}
return default;
}, 1, "", true));
InvokeC(each_4214, "forEach", ref _mc4229[387], Fn((V _arrowThis4456, int _argc4449, V o_4455, V _a4452, V _a4453, V _a4454, V[] _rest4450) => {
MC[] _mc4457 = _mc;
return PushC(@out_4221, ref _mc4457[386], o_4455);
}, 1, "", true));
tb_4226 = InvokeC(tubes_4210, "map", ref _mc4229[390], Fn((V _arrowThis4465, int _argc4458, V e_4464, V _a4461, V _a4462, V _a4463, V[] _rest4459) => {
MC[] _mc4470 = _mc;
IC[] _ic4469 = _ic;
V cs_4466 = default;
V c_4467 = default;
V fl_4468 = default;
cs_4466 = Call(GV("getComputedStyle", ref _ic4469[1945]), V.Undef, e_4464);
c_4467 = InvokeC(e_4464, "getCTM", ref _mc4470[388]);
fl_4468 = InvokeC(filledT_4211, "has", ref _mc4470[389], e_4464);
return Lit(ref _sh[36], _ln[36], e_4464, fl_4468, (((V)(ParseFloat(GetC(cs_4466, "strokeWidth", ref _ic4469[1946])))) is var _t4471 && Truthy(_t4471) ? _t4471 : ((V)((Truthy(fl_4468) ? 0D : 1D)))), (GetC(cs_4466, "strokeLinecap", ref _ic4469[1947]) is var _t4472 && Truthy(_t4472) ? _t4472 : ((V)("round"))), (GetC(cs_4466, "strokeLinejoin", ref _ic4469[1948]) is var _t4473 && Truthy(_t4473) ? _t4473 : ((V)("round"))), (Truthy(fl_4468) ? Call(rgbOf_81, V.Undef, e_4464) : (Call(rgbP_80, V.Undef, GetC(cs_4466, "stroke", ref _ic4469[1949])) is var _t4474 && Truthy(_t4474) ? _t4474 : Arr(((V)(180D)), ((V)(120D)), ((V)(80D))))), (Truthy(c_4467) ? (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(c_4467, "a", ref _ic4469[1950])) * ToNum(GetC(c_4467, "d", ref _ic4469[1951]))) - (ToNum(GetC(c_4467, "b", ref _ic4469[1952])) * ToNum(GetC(c_4467, "c", ref _ic4469[1953])))))) / ToNum(rs_4223)))) is var _t4475 && Truthy(_t4475) ? _t4475 : ((V)(1D))) : ((V)(1D))));
return default;
}, 1, "", true));
return Lit(ref _sh[37], _ln[37], @out_4221, late_4209, tb_4226);
return default;
}, 1, "outlineEls", false);
outline_94 = Fn((V _self4476, int _argc4477, V I_4483, V _a4480, V _a4481, V _a4482, V[] _rest4478) => {
MC[] _mc4529 = _mc;
IC[] _ic4487 = _ic;
V L_4484 = default;
V lw_4485 = default;
V stk_4486 = default;
if (_self4476.IsNullish) _self4476 = GlobalV;
if (Truthy((GetC(I_4483, "generic", ref _ic4487[1954]) is var _t4488 && !Truthy(_t4488) ? _t4488 : (!(Truthy(GetC(I_4483, "ready", ref _ic4487[1955]))) ? V.True : V.False)))) {
return default;
}
if ((!(Truthy(GetC(I_4483, "olEls", ref _ic4487[1956]))) && !(Truthy((GetC(I_4483, "curL", ref _ic4487[1957]) is var _t4489 && !Truthy(_t4489) ? _t4489 : GetC(GetC(I_4483, "curL", ref _ic4487[1958]), "line", ref _ic4487[1959])))))) {
SetC(I_4483, "olDirty", ((V)(0D)), ref _ic4487[1960]);
return default;
}
if (!(Truthy(GetC(I_4483, "olEls", ref _ic4487[1961])))) {
V r_4490 = default;
r_4490 = Call(outlineEls_92, V.Undef, I_4483);
if (!(Truthy(r_4490))) {
return default;
}
SetC(I_4483, "olEls", GetC(r_4490, "out", ref _ic4487[1962]), ref _ic4487[1963]);
SetC(I_4483, "olLate", GetC(r_4490, "late", ref _ic4487[1964]), ref _ic4487[1965]);
SetC(I_4483, "olTubes", GetC(r_4490, "tubes", ref _ic4487[1966]), ref _ic4487[1967]);
SetC(I_4483, "olN", ((V)(0D)), ref _ic4487[1968]);
}
L_4484 = GetC(I_4483, "curL", ref _ic4487[1969]);
lw_4485 = ((L_4484 is var _t4491 && !Truthy(_t4491) ? _t4491 : GetC(L_4484, "line", ref _ic4487[1970])) is var _t4492 && Truthy(_t4492) ? _t4492 : ((V)(0D)));
SetC(I_4483, "olDirty", ((V)(0D)), ref _ic4487[1971]);
if (!(Truthy(GetC(I_4483, "generic", ref _ic4487[1972])))) {
Call(faceLines_90, V.Undef, I_4483, L_4484);
}
InvokeC(GetC(I_4483, "olEls", ref _ic4487[2018]), "forEach", ref _mc4529[420], Fn((V _arrowThis4500, int _argc4493, V o_4499, V _a4496, V _a4497, V _a4498, V[] _rest4494) => {
MC[] _mc4505 = _mc;
IC[] _ic4502 = _ic;
V e_4501 = default;
e_4501 = GetC(o_4499, "e", ref _ic4502[1973]);
if (Truthy(GetC(o_4499, "cl", ref _ic4502[1974]))) {
V g_4503 = default;
g_4503 = GetK((GetC(I_4483, "olCl", ref _ic4502[1975]) is var _t4504 && Truthy(_t4504) ? _t4504 : SetC(I_4483, "olCl", NewObj(0).V, ref _ic4502[1976])), GetC(o_4499, "cl", ref _ic4502[1977]));
if (!(Truthy(g_4503))) {
g_4503 = SetK(GetC(I_4483, "olCl", ref _ic4502[1979]), GetC(o_4499, "cl", ref _ic4502[1980]), InvokeC(GV("document", ref _ic4502[1978]), "createElementNS", ref _mc4505[391], SVGNS_93, ((V)("g"))));
InvokeC(g_4503, "setAttribute", ref _mc4505[392], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4503, "setAttribute", ref _mc4505[393], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4501, "before", ref _mc4505[394], g_4503);
}
if (!(Truthy(GetC(o_4499, "use", ref _ic4502[1981])))) {
if (!(Truthy(GetC(e_4501, "id", ref _ic4502[1982])))) {
SetC(e_4501, "id", ((V)(JsStrBuf.Begin().S("olc").V((GetC(I_4483, "u", ref _ic4502[1983]) is var _t4506 && Truthy(_t4506) ? _t4506 : ((V)("")))).S("_").V(InvokeC(InvokeC(InvokeC(GV("Math", ref _ic4502[1984]), "random", ref _mc4505[395]), "toString", ref _mc4505[396], ((V)(36D))), "slice", ref _mc4505[397], ((V)(2D)), ((V)(8D)))).End())), ref _ic4502[1985]);
}
SetC(o_4499, "use", InvokeC(GV("document", ref _ic4502[1986]), "createElementNS", ref _mc4505[398], SVGNS_93, ((V)("use"))), ref _ic4502[1987]);
InvokeC(GetC(o_4499, "use", ref _ic4502[1989]), "setAttribute", ref _mc4505[399], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(e_4501, "id", ref _ic4502[1988])).End())));
InvokeC(g_4503, "appendChild", ref _mc4505[400], GetC(o_4499, "use", ref _ic4502[1990]));
}
SetC(GetC(g_4503, "style", ref _ic4502[1991]), "display", ((V)((Truthy(lw_4485) ? "" : "none"))), ref _ic4502[1992]);
if (Truthy(lw_4485)) {
InvokeC(g_4503, "setAttribute", ref _mc4505[401], ((V)("stroke")), (GetC(L_4484, "lineC", ref _ic4502[1993]) is var _t4507 && Truthy(_t4507) ? _t4507 : Call(lineOf_84, V.Undef, GetC(o_4499, "col", ref _ic4502[1994]))));
InvokeC(g_4503, "setAttribute", ref _mc4505[402], ((V)("stroke-width")), ((V)(H400(((ToNum(lw_4485) * 2D) / ToNum(GetC(o_4499, "sc", ref _ic4502[1995])))))));
InvokeC(g_4503, "setAttribute", ref _mc4505[403], ((V)("stroke-linejoin")), ((V)("round")));
}
return default;
}
if (Truthy(GetC(o_4499, "ft", ref _ic4502[1996]))) {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4505[405], Fn((V _arrowThis4515, int _argc4508, V a_4514, V _a4511, V _a4512, V _a4513, V[] _rest4509) => {
MC[] _mc4516 = _mc;
return InvokeC(e_4501, "removeAttribute", ref _mc4516[404], a_4514);
}, 1, "", true));
if (!(Truthy(GetC(o_4499, "fo", ref _ic4502[1997])))) {
SetC(o_4499, "fo", InvokeC(GV("document", ref _ic4502[1998]), "createElementNS", ref _mc4505[406], SVGNS_93, ((V)("path"))), ref _ic4502[1999]);
InvokeC(GetC(o_4499, "fo", ref _ic4502[2000]), "setAttribute", ref _mc4505[407], ((V)("fill")), ((V)("none")));
InvokeC(GetC(o_4499, "fo", ref _ic4502[2001]), "setAttribute", ref _mc4505[408], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(GetC(o_4499, "fo", ref _ic4502[2002]), "setAttribute", ref _mc4505[409], ((V)("data-lt")), ((V)(1D)));
InvokeC(GetC(o_4499, "fo", ref _ic4502[2003]), "setAttribute", ref _mc4505[410], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4501, "before", ref _mc4505[411], GetC(o_4499, "fo", ref _ic4502[2004]));
}
SetC(GetC(GetC(o_4499, "fo", ref _ic4502[2005]), "style", ref _ic4502[2006]), "display", ((V)((Truthy(lw_4485) ? "" : "none"))), ref _ic4502[2007]);
SetC(o_4499, "fd", V.Null, ref _ic4502[2008]);
if (Truthy(lw_4485)) {
InvokeC(GetC(o_4499, "fo", ref _ic4502[2011]), "setAttribute", ref _mc4505[412], ((V)("stroke")), (GetC(L_4484, "lineC", ref _ic4502[2009]) is var _t4517 && Truthy(_t4517) ? _t4517 : Call(lineOf_84, V.Undef, GetC(o_4499, "col", ref _ic4502[2010]))));
InvokeC(GetC(o_4499, "fo", ref _ic4502[2013]), "setAttribute", ref _mc4505[413], ((V)("stroke-width")), ((V)(H400(((ToNum(lw_4485) * 2D) / ToNum(GetC(o_4499, "sc", ref _ic4502[2012])))))));
}
return default;
}
if (Truthy(lw_4485)) {
InvokeC(e_4501, "setAttribute", ref _mc4505[414], ((V)("stroke")), (GetC(L_4484, "lineC", ref _ic4502[2014]) is var _t4518 && Truthy(_t4518) ? _t4518 : Call(lineOf_84, V.Undef, GetC(o_4499, "col", ref _ic4502[2015]))));
InvokeC(e_4501, "setAttribute", ref _mc4505[415], ((V)("stroke-width")), ((V)(H400((((ToNum(lw_4485) * 2D) * ToNum((GetC(o_4499, "k", ref _ic4502[2016]) is var _t4519 && Truthy(_t4519) ? _t4519 : ((V)(1D))))) / ToNum(GetC(o_4499, "sc", ref _ic4502[2017])))))));
InvokeC(e_4501, "setAttribute", ref _mc4505[416], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4501, "setAttribute", ref _mc4505[417], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4505[419], Fn((V _arrowThis4527, int _argc4520, V a_4526, V _a4523, V _a4524, V _a4525, V[] _rest4521) => {
MC[] _mc4528 = _mc;
return InvokeC(e_4501, "removeAttribute", ref _mc4528[418], a_4526);
}, 1, "", true));
}
return default;
}, 1, "", true));
if (Truthy(((!(Truthy(GetC(I_4483, "generic", ref _ic4487[2019]))) ? V.True : V.False) is var _t4530 && !Truthy(_t4530) ? _t4530 : GetC(I_4483, "E", ref _ic4487[2020])))) {
InvokeC((GetC(GetC(I_4483, "E", ref _ic4487[2022]), "ears", ref _ic4487[2023]) is var _t4551 && Truthy(_t4551) ? _t4551 : Arr()), "forEach", ref _mc4529[426], Fn((V _arrowThis4538, int _argc4531, V x_4537, V _a4534, V _a4535, V _a4536, V[] _rest4532) => {
MC[] _mc4550 = _mc;
IC[] _ic4548 = _ic;
return InvokeC((GetC(x_4537, "mk", ref _ic4548[2021]) is var _t4549 && Truthy(_t4549) ? _t4549 : Arr()), "forEach", ref _mc4550[425], Fn((V _arrowThis4546, int _argc4539, V m_4545, V _a4542, V _a4543, V _a4544, V[] _rest4540) => {
MC[] _mc4547 = _mc;
if (Truthy(lw_4485)) {
InvokeC(m_4545, "setAttribute", ref _mc4547[421], ((V)("stroke")), ((V)("#000")));
InvokeC(m_4545, "setAttribute", ref _mc4547[422], ((V)("stroke-width")), ((V)(H400((ToNum(lw_4485) * 2D)))));
InvokeC(m_4545, "setAttribute", ref _mc4547[423], ((V)("stroke-linejoin")), ((V)("round")));
} else {
InvokeC(m_4545, "removeAttribute", ref _mc4547[424], ((V)("stroke")));
}
return default;
}, 1, "", true));
}, 1, "", true));
}
stk_4486 = (GetC(I_4483, "olStk", ref _ic4487[2024]) is var _t4552 && Truthy(_t4552) ? _t4552 : SetC(I_4483, "olStk", New(GV("Map", ref _ic4487[2025])), ref _ic4487[2026]));
InvokeC((GetC(I_4483, "olTubes", ref _ic4487[2044]) is var _t4566 && Truthy(_t4566) ? _t4566 : Arr()), "forEach", ref _mc4529[440], Fn((V _arrowThis4560, int _argc4553, V t_4559, V _a4556, V _a4557, V _a4558, V[] _rest4554) => {
MC[] _mc4564 = _mc;
IC[] _ic4563 = _ic;
V par_4561 = default;
V S_4562 = default;
if (!(Truthy(GetC(t_4559, "fl", ref _ic4563[2027])))) {
return default;
}
par_4561 = GetC(GetC(t_4559, "e", ref _ic4563[2028]), "parentNode", ref _ic4563[2029]);
if (!(Truthy(par_4561))) {
return default;
}
S_4562 = InvokeC(stk_4486, "get", ref _mc4564[427], par_4561);
if (!(Truthy(S_4562))) {
V g_4565 = default;
g_4565 = GetC(par_4561, "__olTube", ref _ic4563[2030]);
if ((!(Truthy(g_4565)) || !SEq(GetC(g_4565, "parentNode", ref _ic4563[2031]), par_4561))) {
g_4565 = SetC(par_4561, "__olTube", InvokeC(GV("document", ref _ic4563[2032]), "createElementNS", ref _mc4564[428], SVGNS_93, ((V)("g"))), ref _ic4563[2033]);
InvokeC(g_4565, "setAttribute", ref _mc4564[429], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4565, "setAttribute", ref _mc4564[430], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4565, "setAttribute", ref _mc4564[431], ((V)("fill")), ((V)("none")));
InvokeC(par_4561, "insertBefore", ref _mc4564[432], g_4565, GetC(par_4561, "firstChild", ref _ic4563[2034]));
}
S_4562 = Lit(ref _sh[38], _ln[38], par_4561, Arr(), InvokeC(GV("document", ref _ic4563[2035]), "createElementNS", ref _mc4564[433], SVGNS_93, ((V)("path"))));
InvokeC(GetC(S_4562, "p", ref _ic4563[2036]), "setAttribute", ref _mc4564[434], ((V)("stroke-linecap")), ((V)("round")));
InvokeC(GetC(S_4562, "p", ref _ic4563[2037]), "setAttribute", ref _mc4564[435], ((V)("stroke-linejoin")), ((V)("round")));
SetC(GetC(GetC(S_4562, "p", ref _ic4563[2038]), "style", ref _ic4563[2039]), "display", ((V)("none")), ref _ic4563[2040]);
InvokeC(g_4565, "appendChild", ref _mc4564[436], GetC(S_4562, "p", ref _ic4563[2041]));
InvokeC(stk_4486, "set", ref _mc4564[437], par_4561, S_4562);
}
if (LtN(InvokeC(GetC(S_4562, "ts", ref _ic4563[2042]), "indexOf", ref _mc4564[438], t_4559), 0D)) {
PushC(GetC(S_4562, "ts", ref _ic4563[2043]), ref _mc4564[439], t_4559);
}
return default;
}, 1, "", true));
InvokeC(stk_4486, "forEach", ref _mc4529[442], Fn((V _arrowThis4574, int _argc4567, V S_4573, V _a4570, V _a4571, V _a4572, V[] _rest4568) => {
MC[] _mc4578 = _mc;
IC[] _ic4575 = _ic;
InvokeC(GetC(S_4573, "p", ref _ic4575[2048]), "setAttribute", ref _mc4578[441], ((V)("stroke")), ((L_4484 is var _t4576 && !Truthy(_t4576) ? _t4576 : GetC(L_4484, "lineC", ref _ic4575[2045])) is var _t4577 && Truthy(_t4577) ? _t4577 : Call(lineOf_84, V.Undef, GetC(GetI(GetC(S_4573, "ts", ref _ic4575[2046]), 0), "col", ref _ic4575[2047]))));
SetC(S_4573, "d", SetC(S_4573, "w", SetC(S_4573, "o", SetC(S_4573, "tr", V.Undef, ref _ic4575[2049]), ref _ic4575[2050]), ref _ic4575[2051]), ref _ic4575[2052]);
if (!(Truthy(lw_4485))) {
SetC(GetC(GetC(S_4573, "p", ref _ic4575[2053]), "style", ref _ic4575[2054]), "display", ((V)("none")), ref _ic4575[2055]);
}
return default;
}, 1, "", true));
InvokeC((GetC(I_4483, "olTubes", ref _ic4487[2086]) is var _t4594 && Truthy(_t4594) ? _t4594 : Arr()), "forEach", ref _mc4529[453], Fn((V _arrowThis4586, int _argc4579, V t_4585, V _a4582, V _a4583, V _a4584, V[] _rest4580) => {
MC[] _mc4591 = _mc;
IC[] _ic4588 = _ic;
V par_4587 = default;
par_4587 = GetC(GetC(t_4585, "e", ref _ic4588[2056]), "parentNode", ref _ic4588[2057]);
if (Truthy(((!(Truthy(par_4587)) ? V.True : V.False) is var _t4589 && Truthy(_t4589) ? _t4589 : GetC(t_4585, "fl", ref _ic4588[2058])))) {
return default;
}
if (!(Truthy(GetC(t_4585, "p", ref _ic4588[2059])))) {
V g_4590 = default;
g_4590 = GetC(par_4587, "__olTube", ref _ic4588[2060]);
if ((!(Truthy(g_4590)) || !SEq(GetC(g_4590, "parentNode", ref _ic4588[2061]), par_4587))) {
g_4590 = SetC(par_4587, "__olTube", InvokeC(GV("document", ref _ic4588[2062]), "createElementNS", ref _mc4591[443], SVGNS_93, ((V)("g"))), ref _ic4588[2063]);
InvokeC(g_4590, "setAttribute", ref _mc4591[444], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4590, "setAttribute", ref _mc4591[445], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4590, "setAttribute", ref _mc4591[446], ((V)("fill")), ((V)("none")));
InvokeC(par_4587, "insertBefore", ref _mc4591[447], g_4590, GetC(par_4587, "firstChild", ref _ic4588[2064]));
}
SetC(t_4585, "p", InvokeC(GV("document", ref _ic4588[2065]), "createElementNS", ref _mc4591[448], SVGNS_93, ((V)("path"))), ref _ic4588[2066]);
InvokeC(GetC(t_4585, "p", ref _ic4588[2068]), "setAttribute", ref _mc4591[449], ((V)("stroke-linecap")), GetC(t_4585, "cap", ref _ic4588[2067]));
InvokeC(GetC(t_4585, "p", ref _ic4588[2070]), "setAttribute", ref _mc4591[450], ((V)("stroke-linejoin")), GetC(t_4585, "join", ref _ic4588[2069]));
SetC(GetC(GetC(t_4585, "p", ref _ic4588[2071]), "style", ref _ic4588[2072]), "display", ((V)("none")), ref _ic4588[2073]);
InvokeC(g_4590, "appendChild", ref _mc4591[451], GetC(t_4585, "p", ref _ic4588[2074]));
SetC(t_4585, "d", SetC(t_4585, "w", SetC(t_4585, "o", SetC(t_4585, "tr", V.Null, ref _ic4588[2075]), ref _ic4588[2076]), ref _ic4588[2077]), ref _ic4588[2078]);
}
InvokeC(GetC(t_4585, "p", ref _ic4588[2081]), "setAttribute", ref _mc4591[452], ((V)("stroke")), ((L_4484 is var _t4592 && !Truthy(_t4592) ? _t4592 : GetC(L_4484, "lineC", ref _ic4588[2079])) is var _t4593 && Truthy(_t4593) ? _t4593 : Call(lineOf_84, V.Undef, GetC(t_4585, "col", ref _ic4588[2080]))));
SetC(t_4585, "w", V.Null, ref _ic4588[2082]);
if (!(Truthy(lw_4485))) {
SetC(GetC(GetC(t_4585, "p", ref _ic4588[2083]), "style", ref _ic4588[2084]), "display", ((V)("none")), ref _ic4588[2085]);
}
return default;
}, 1, "", true));
return default;
}, 1, "outline", false);
outlineTick_95 = Fn((V _self4595, int _argc4596, V I_4602, V _a4599, V _a4600, V _a4601, V[] _rest4597) => {
MC[] _mc4630 = _mc;
IC[] _ic4605 = _ic;
V L_4603 = default;
V lw_4604 = default;
if (_self4595.IsNullish) _self4595 = GlobalV;
L_4603 = GetC(I_4602, "curL", ref _ic4605[2087]);
lw_4604 = ((L_4603 is var _t4606 && !Truthy(_t4606) ? _t4606 : GetC(L_4603, "line", ref _ic4605[2088])) is var _t4607 && Truthy(_t4607) ? _t4607 : ((V)(0D)));
if ((!(Truthy(lw_4604)) || !(Truthy(GetC(I_4602, "olEls", ref _ic4605[2089]))))) {
return default;
}
if (!(Truthy(GetC(I_4602, "generic", ref _ic4605[2090])))) {
V pb_4608 = default;
pb_4608 = GetC(GetC(I_4602, "pg", ref _ic4605[2091]), "body", ref _ic4605[2092]);
InvokeC(GetC(I_4602, "olEls", ref _ic4605[2134]), "forEach", ref _mc4630[468], Fn((V _arrowThis4616, int _argc4609, V o_4615, V _a4612, V _a4613, V _a4614, V[] _rest4610) => {
MC[] _mc4623 = _mc;
IC[] _ic4621 = _ic;
V e_4617 = default;
V pf_4618 = default;
V vis_4619 = default;
V d_4620 = default;
if (!(Truthy(GetC(o_4615, "fo", ref _ic4621[2093])))) {
return default;
}
e_4617 = GetC(o_4615, "e", ref _ic4621[2094]);
pf_4618 = GetK(GetC(I_4602, "pg", ref _ic4621[2095]), GetC(o_4615, "ft", ref _ic4621[2096]));
vis_4619 = ((GetC(e_4617, "isConnected", ref _ic4621[2097]) is var _t4622 && !Truthy(_t4622) ? _t4622 : (!SEqS(GetC(GetC(e_4617, "style", ref _ic4621[2098]), "display", ref _ic4621[2099]), "none") ? V.True : V.False)) is var _t4624 && !Truthy(_t4624) ? _t4624 : (!SEqS(InvokeC(e_4617, "getAttribute", ref _mc4623[454], ((V)("opacity"))), "0") ? V.True : V.False));
if (!(Truthy(vis_4619))) {
if (!SEqS(GetC(GetC(GetC(o_4615, "fo", ref _ic4621[2100]), "style", ref _ic4621[2101]), "display", ref _ic4621[2102]), "none")) {
SetC(GetC(GetC(o_4615, "fo", ref _ic4621[2103]), "style", ref _ic4621[2104]), "display", ((V)("none")), ref _ic4621[2105]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(o_4615, "fo", ref _ic4621[2106]), "style", ref _ic4621[2107]), "display", ref _ic4621[2108]), "none")) {
SetC(GetC(GetC(o_4615, "fo", ref _ic4621[2109]), "style", ref _ic4621[2110]), "display", ((V)("")), ref _ic4621[2111]);
}
if (Truthy(((pb_4608 is var _t4625 && !Truthy(_t4625) ? _t4625 : pf_4618) is var _t4626 && !Truthy(_t4626) ? _t4626 : ((V)(((double)(ToInt32(ToNum(InvokeC(pb_4608, "compareDocumentPosition", ref _mc4623[455], pf_4618))) & ToInt32(4D)))))))) {
V g_4627 = default;
V po_4628 = default;
g_4627 = GetC(I_4602, "olFootG", ref _ic4621[2112]);
if ((!(Truthy(g_4627)) || !SEq(GetC(g_4627, "parentNode", ref _ic4621[2113]), pb_4608))) {
g_4627 = SetC(I_4602, "olFootG", InvokeC(GV("document", ref _ic4621[2114]), "createElementNS", ref _mc4623[456], SVGNS_93, ((V)("g"))), ref _ic4621[2115]);
InvokeC(g_4627, "setAttribute", ref _mc4623[457], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4627, "setAttribute", ref _mc4623[458], ((V)("pointer-events")), ((V)("none")));
}
if (!SEq(GetC(pb_4608, "firstChild", ref _ic4621[2116]), g_4627)) {
InvokeC(pb_4608, "insertBefore", ref _mc4623[459], g_4627, GetC(pb_4608, "firstChild", ref _ic4621[2117]));
}
if (!SEq(GetC(GetC(o_4615, "fo", ref _ic4621[2118]), "parentNode", ref _ic4621[2119]), g_4627)) {
InvokeC(g_4627, "appendChild", ref _mc4623[460], GetC(o_4615, "fo", ref _ic4621[2120]));
}
po_4628 = InvokeC(pf_4618, "getAttribute", ref _mc4623[461], ((V)("opacity")));
if (!SEq(GetC(o_4615, "po", ref _ic4621[2121]), po_4628)) {
SetC(o_4615, "po", po_4628, ref _ic4621[2122]);
if (po_4628.IsNullish) {
InvokeC(GetC(o_4615, "fo", ref _ic4621[2123]), "removeAttribute", ref _mc4623[462], ((V)("opacity")));
} else {
InvokeC(GetC(o_4615, "fo", ref _ic4621[2124]), "setAttribute", ref _mc4623[463], ((V)("opacity")), po_4628);
}
}
} else {
if (!SEq(GetC(GetC(o_4615, "fo", ref _ic4621[2125]), "nextSibling", ref _ic4621[2126]), e_4617)) {
InvokeC(e_4617, "before", ref _mc4623[464], GetC(o_4615, "fo", ref _ic4621[2127]));
}
if (!GetC(o_4615, "po", ref _ic4621[2128]).IsNullish) {
SetC(o_4615, "po", V.Null, ref _ic4621[2129]);
InvokeC(GetC(o_4615, "fo", ref _ic4621[2130]), "removeAttribute", ref _mc4623[465], ((V)("opacity")));
}
}
d_4620 = (InvokeC(e_4617, "getAttribute", ref _mc4623[466], ((V)("d"))) is var _t4629 && Truthy(_t4629) ? _t4629 : ((V)("")));
if (!SEq(GetC(o_4615, "fd", ref _ic4621[2131]), d_4620)) {
SetC(o_4615, "fd", d_4620, ref _ic4621[2132]);
InvokeC(GetC(o_4615, "fo", ref _ic4621[2133]), "setAttribute", ref _mc4623[467], ((V)("d")), d_4620);
}
return default;
}, 1, "", true));
}
if (Truthy(GetC(I_4602, "olStk", ref _ic4605[2135]))) {
InvokeC(GetC(I_4602, "olStk", ref _ic4605[2178]), "forEach", ref _mc4630[480], Fn((V _arrowThis4638, int _argc4631, V S_4637, V _a4634, V _a4635, V _a4636, V[] _rest4632) => {
MC[] _mc4653 = _mc;
IC[] _ic4646 = _ic;
JsStrBuf d_4639 = null;
V w_4640 = default;
V o_4641 = default;
V tr_4642 = default;
double f_4643 = 0;
V g_4644 = default;
d_4639 = JsStrBuf.Local("");
w_4640 = ((V)(0D));
o_4641 = V.Null;
tr_4642 = V.Null;
f_4643 = 1D;
{
foreach (V _k4645 in new JsIter(GetC(S_4637, "ts", ref _ic4646[2136]))) {
V t_4647 = default;
t_4647 = _k4645;
V e_4648 = default;
V op_4649 = default;
V dd_4650 = default;
V swA_4651 = default;
V sw_4652 = default;
e_4648 = GetC(t_4647, "e", ref _ic4646[2137]);
if (((!(Truthy(GetC(e_4648, "isConnected", ref _ic4646[2138]))) || !SEq(GetC(e_4648, "parentNode", ref _ic4646[2139]), GetC(S_4637, "par", ref _ic4646[2140]))) || SEqS(GetC(GetC(e_4648, "style", ref _ic4646[2141]), "display", ref _ic4646[2142]), "none"))) {
continue;
}
op_4649 = InvokeC(e_4648, "getAttribute", ref _mc4653[469], ((V)("opacity")));
dd_4650 = InvokeC(e_4648, "getAttribute", ref _mc4653[470], ((V)("d")));
if ((SEqS(op_4649, "0") || !(Truthy(dd_4650)))) {
continue;
}
d_4639.V(dd_4650).S(" ");
swA_4651 = InvokeC(e_4648, "getAttribute", ref _mc4653[471], ((V)("stroke-width")));
sw_4652 = Add((!swA_4651.IsNullish ? ((V)(ParseFloat(swA_4651))) : GetC(t_4647, "sw0", ref _ic4646[2143])), ((V)(((2D * ToNum(lw_4604)) / ToNum(GetC(t_4647, "sc", ref _ic4646[2144]))))));
if (Gt(sw_4652, w_4640)) {
w_4640 = sw_4652;
}
if (NumTruthy(f_4643)) {
f_4643 = 0D;
o_4641 = op_4649;
tr_4642 = InvokeC(e_4648, "getAttribute", ref _mc4653[472], ((V)("transform")));
}
}
}
if (!(((d_4639.Str).Length != 0))) {
if (!SEqS(GetC(GetC(GetC(S_4637, "p", ref _ic4646[2145]), "style", ref _ic4646[2146]), "display", ref _ic4646[2147]), "none")) {
SetC(GetC(GetC(S_4637, "p", ref _ic4646[2148]), "style", ref _ic4646[2149]), "display", ((V)("none")), ref _ic4646[2150]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(S_4637, "p", ref _ic4646[2151]), "style", ref _ic4646[2152]), "display", ref _ic4646[2153]), "none")) {
SetC(GetC(GetC(S_4637, "p", ref _ic4646[2154]), "style", ref _ic4646[2155]), "display", ((V)("")), ref _ic4646[2156]);
}
g_4644 = GetC(GetC(S_4637, "p", ref _ic4646[2157]), "parentNode", ref _ic4646[2158]);
if (Truthy((g_4644 is var _t4654 && !Truthy(_t4654) ? _t4654 : (!SEq(GetC(GetC(S_4637, "par", ref _ic4646[2159]), "firstChild", ref _ic4646[2160]), g_4644) ? V.True : V.False)))) {
InvokeC(GetC(S_4637, "par", ref _ic4646[2163]), "insertBefore", ref _mc4653[473], g_4644, GetC(GetC(S_4637, "par", ref _ic4646[2161]), "firstChild", ref _ic4646[2162]));
}
if (!SEqS(GetC(S_4637, "d", ref _ic4646[2164]), d_4639.Str)) {
SetC(S_4637, "d", ((V)(d_4639.Str)), ref _ic4646[2165]);
InvokeC(GetC(S_4637, "p", ref _ic4646[2166]), "setAttribute", ref _mc4653[474], ((V)("d")), ((V)(d_4639.Str)));
}
w_4640 = ((V)(H400(ToNum(w_4640))));
if (!SEq(GetC(S_4637, "w", ref _ic4646[2167]), w_4640)) {
SetC(S_4637, "w", w_4640, ref _ic4646[2168]);
InvokeC(GetC(S_4637, "p", ref _ic4646[2169]), "setAttribute", ref _mc4653[475], ((V)("stroke-width")), w_4640);
}
if (!SEq(GetC(S_4637, "o", ref _ic4646[2170]), o_4641)) {
SetC(S_4637, "o", o_4641, ref _ic4646[2171]);
if (o_4641.IsNullish) {
InvokeC(GetC(S_4637, "p", ref _ic4646[2172]), "removeAttribute", ref _mc4653[476], ((V)("opacity")));
} else {
InvokeC(GetC(S_4637, "p", ref _ic4646[2173]), "setAttribute", ref _mc4653[477], ((V)("opacity")), o_4641);
}
}
if (!SEq(GetC(S_4637, "tr", ref _ic4646[2174]), tr_4642)) {
SetC(S_4637, "tr", tr_4642, ref _ic4646[2175]);
if (tr_4642.IsNullish) {
InvokeC(GetC(S_4637, "p", ref _ic4646[2176]), "removeAttribute", ref _mc4653[478], ((V)("transform")));
} else {
InvokeC(GetC(S_4637, "p", ref _ic4646[2177]), "setAttribute", ref _mc4653[479], ((V)("transform")), tr_4642);
}
}
return default;
}, 1, "", true));
}
InvokeC((GetC(I_4602, "olTubes", ref _ic4605[2233]) is var _t4678 && Truthy(_t4678) ? _t4678 : Arr()), "forEach", ref _mc4630[498], Fn((V _arrowThis4662, int _argc4655, V t_4661, V _a4658, V _a4659, V _a4660, V[] _rest4656) => {
MC[] _mc4672 = _mc;
IC[] _ic4671 = _ic;
V e_4663 = default;
V swA_4664 = default;
V sw_4665 = default;
V op_4666 = default;
V par_4667 = default;
V d_4668 = default;
double w_4669 = 0;
V tr_4670 = default;
if (!(Truthy(GetC(t_4661, "p", ref _ic4671[2179])))) {
return default;
}
e_4663 = GetC(t_4661, "e", ref _ic4671[2180]);
swA_4664 = InvokeC(e_4663, "getAttribute", ref _mc4672[481], ((V)("stroke-width")));
sw_4665 = (!swA_4664.IsNullish ? ((V)(ParseFloat(swA_4664))) : GetC(t_4661, "sw0", ref _ic4671[2181]));
op_4666 = InvokeC(e_4663, "getAttribute", ref _mc4672[482], ((V)("opacity")));
if ((((SEqS(GetC(GetC(e_4663, "style", ref _ic4671[2182]), "display", ref _ic4671[2183]), "none") || SEqS(op_4666, "0")) || !(Truthy((GetC(t_4661, "fl", ref _ic4671[2184]) is var _t4673 && Truthy(_t4673) ? _t4673 : (GeN(sw_4665, 3D) ? V.True : V.False))))) || !(Truthy(GetC(e_4663, "isConnected", ref _ic4671[2185]))))) {
if (!SEqS(GetC(GetC(GetC(t_4661, "p", ref _ic4671[2186]), "style", ref _ic4671[2187]), "display", ref _ic4671[2188]), "none")) {
SetC(GetC(GetC(t_4661, "p", ref _ic4671[2189]), "style", ref _ic4671[2190]), "display", ((V)("none")), ref _ic4671[2191]);
}
return default;
}
par_4667 = GetC(e_4663, "parentNode", ref _ic4671[2192]);
if (Truthy((GetC(GetC(t_4661, "p", ref _ic4671[2193]), "parentNode", ref _ic4671[2194]) is var _t4674 && !Truthy(_t4674) ? _t4674 : (!SEq(GetC(GetC(GetC(t_4661, "p", ref _ic4671[2195]), "parentNode", ref _ic4671[2196]), "parentNode", ref _ic4671[2197]), par_4667) ? V.True : V.False)))) {
V g_4675 = default;
g_4675 = GetC(par_4667, "__olTube", ref _ic4671[2198]);
if ((!(Truthy(g_4675)) || !SEq(GetC(g_4675, "parentNode", ref _ic4671[2199]), par_4667))) {
g_4675 = SetC(par_4667, "__olTube", InvokeC(GV("document", ref _ic4671[2200]), "createElementNS", ref _mc4672[483], SVGNS_93, ((V)("g"))), ref _ic4671[2201]);
InvokeC(g_4675, "setAttribute", ref _mc4672[484], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4675, "setAttribute", ref _mc4672[485], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4675, "setAttribute", ref _mc4672[486], ((V)("fill")), ((V)("none")));
InvokeC(par_4667, "insertBefore", ref _mc4672[487], g_4675, GetC(par_4667, "firstChild", ref _ic4671[2202]));
}
InvokeC(g_4675, "appendChild", ref _mc4672[488], GetC(t_4661, "p", ref _ic4671[2203]));
} else {
if (Truthy(((!SEq(GetC(par_4667, "firstChild", ref _ic4671[2204]), GetC(GetC(t_4661, "p", ref _ic4671[2205]), "parentNode", ref _ic4671[2206])) ? V.True : V.False) is var _t4676 && !Truthy(_t4676) ? _t4676 : GetC(GetC(t_4661, "p", ref _ic4671[2207]), "parentNode", ref _ic4671[2208])))) {
InvokeC(par_4667, "insertBefore", ref _mc4672[489], GetC(GetC(t_4661, "p", ref _ic4671[2209]), "parentNode", ref _ic4671[2210]), GetC(par_4667, "firstChild", ref _ic4671[2211]));
}
}
if (SEqS(GetC(GetC(GetC(t_4661, "p", ref _ic4671[2212]), "style", ref _ic4671[2213]), "display", ref _ic4671[2214]), "none")) {
SetC(GetC(GetC(t_4661, "p", ref _ic4671[2215]), "style", ref _ic4671[2216]), "display", ((V)("")), ref _ic4671[2217]);
}
d_4668 = (InvokeC(e_4663, "getAttribute", ref _mc4672[490], ((V)("d"))) is var _t4677 && Truthy(_t4677) ? _t4677 : ((V)("")));
if (!SEq(GetC(t_4661, "d", ref _ic4671[2218]), d_4668)) {
SetC(t_4661, "d", d_4668, ref _ic4671[2219]);
InvokeC(GetC(t_4661, "p", ref _ic4671[2220]), "setAttribute", ref _mc4672[491], ((V)("d")), d_4668);
}
w_4669 = H400(ToNum(Add(sw_4665, ((V)(((2D * ToNum(lw_4604)) / ToNum(GetC(t_4661, "sc", ref _ic4671[2221]))))))));
if (!SEqN(GetC(t_4661, "w", ref _ic4671[2222]), w_4669)) {
SetC(t_4661, "w", ((V)(w_4669)), ref _ic4671[2223]);
InvokeC(GetC(t_4661, "p", ref _ic4671[2224]), "setAttribute", ref _mc4672[492], ((V)("stroke-width")), ((V)(w_4669)));
}
if (!SEq(GetC(t_4661, "o", ref _ic4671[2225]), op_4666)) {
SetC(t_4661, "o", op_4666, ref _ic4671[2226]);
if (op_4666.IsNullish) {
InvokeC(GetC(t_4661, "p", ref _ic4671[2227]), "removeAttribute", ref _mc4672[493], ((V)("opacity")));
} else {
InvokeC(GetC(t_4661, "p", ref _ic4671[2228]), "setAttribute", ref _mc4672[494], ((V)("opacity")), op_4666);
}
}
tr_4670 = InvokeC(e_4663, "getAttribute", ref _mc4672[495], ((V)("transform")));
if (!SEq(GetC(t_4661, "tr", ref _ic4671[2229]), tr_4670)) {
SetC(t_4661, "tr", tr_4670, ref _ic4671[2230]);
if (tr_4670.IsNullish) {
InvokeC(GetC(t_4661, "p", ref _ic4671[2231]), "removeAttribute", ref _mc4672[496], ((V)("transform")));
} else {
InvokeC(GetC(t_4661, "p", ref _ic4671[2232]), "setAttribute", ref _mc4672[497], ((V)("transform")), tr_4670);
}
}
return default;
}, 1, "", true));
if (Truthy(((GetC(I_4602, "olLate", ref _ic4605[2234]) is var _t4679 && !Truthy(_t4679) ? _t4679 : GetLen(GetC(I_4602, "olLate", ref _ic4605[2235]))) is var _t4680 && !Truthy(_t4680) ? _t4680 : (((IncM(I_4602, "olN", 1D, true) % 20D) == 0D) ? V.True : V.False)))) {
V root_4681 = default;
V seen_4682 = default;
root_4681 = (GetC(I_4602, "root", ref _ic4605[2236]) is var _t4683 && Truthy(_t4683) ? _t4683 : GetC(I_4602, "art", ref _ic4605[2237]));
seen_4682 = InvokeC(GetC(I_4602, "olLate", ref _ic4605[2244]), "some", ref _mc4630[499], Fn((V _arrowThis4691, int _argc4684, V e_4690, V _a4687, V _a4688, V _a4689, V[] _rest4685) => {
IC[] _ic4694 = _ic;
V a_4692 = default;
double op_4693 = 0;
if (!(Truthy(GetC(e_4690, "isConnected", ref _ic4694[2238])))) {
return (false ? V.True : V.False);
}
a_4692 = e_4690;
op_4693 = 1D;
while (Truthy(((a_4692 is var _t4695 && !Truthy(_t4695) ? _t4695 : (!SEq(a_4692, root_4681) ? V.True : V.False)) is var _t4696 && !Truthy(_t4696) ? _t4696 : (SEqN(GetC(a_4692, "nodeType", ref _ic4694[2239]), 1D) ? V.True : V.False)))) {
V s2_4697 = default;
s2_4697 = Call(GV("getComputedStyle", ref _ic4694[2240]), V.Undef, a_4692);
if (SEqS(GetC(s2_4697, "display", ref _ic4694[2241]), "none")) {
return (false ? V.True : V.False);
}
op_4693 = (op_4693 * ToNum(GetC(s2_4697, "opacity", ref _ic4694[2242])));
a_4692 = GetC(a_4692, "parentNode", ref _ic4694[2243]);
}
return ((op_4693 >= 0.6) ? V.True : V.False);
return default;
}, 1, "", true));
if (Truthy(seen_4682)) {
V r_4698 = default;
r_4698 = Call(outlineEls_92, V.Undef, I_4602);
if (Truthy(r_4698)) {
V have_4699 = default;
V tb_4700 = default;
have_4699 = New(GV("Set", ref _ic4605[2247]), InvokeC(GetC(I_4602, "olEls", ref _ic4605[2246]), "map", ref _mc4630[500], Fn((V _arrowThis4708, int _argc4701, V o_4707, V _a4704, V _a4705, V _a4706, V[] _rest4702) => {
IC[] _ic4709 = _ic;
return GetC(o_4707, "e", ref _ic4709[2245]);
}, 1, "", true)));
tb_4700 = New(GV("Set", ref _ic4605[2250]), InvokeC((GetC(I_4602, "olTubes", ref _ic4605[2249]) is var _t4719 && Truthy(_t4719) ? _t4719 : Arr()), "map", ref _mc4630[501], Fn((V _arrowThis4717, int _argc4710, V t_4716, V _a4713, V _a4714, V _a4715, V[] _rest4711) => {
IC[] _ic4718 = _ic;
return GetC(t_4716, "e", ref _ic4718[2248]);
}, 1, "", true)));
InvokeC(GetC(r_4698, "out", ref _ic4605[2253]), "forEach", ref _mc4630[504], Fn((V _arrowThis4727, int _argc4720, V o_4726, V _a4723, V _a4724, V _a4725, V[] _rest4721) => {
MC[] _mc4729 = _mc;
IC[] _ic4728 = _ic;
if (!(Truthy(InvokeC(have_4699, "has", ref _mc4729[502], GetC(o_4726, "e", ref _ic4728[2251]))))) {
PushC(GetC(I_4602, "olEls", ref _ic4728[2252]), ref _mc4729[503], o_4726);
}
return default;
}, 1, "", true));
InvokeC(GetC(r_4698, "tubes", ref _ic4605[2256]), "forEach", ref _mc4630[507], Fn((V _arrowThis4737, int _argc4730, V t_4736, V _a4733, V _a4734, V _a4735, V[] _rest4731) => {
MC[] _mc4739 = _mc;
IC[] _ic4738 = _ic;
if (!(Truthy(InvokeC(tb_4700, "has", ref _mc4739[505], GetC(t_4736, "e", ref _ic4738[2254]))))) {
PushC(GetC(I_4602, "olTubes", ref _ic4738[2255]), ref _mc4739[506], t_4736);
}
return default;
}, 1, "", true));
SetC(I_4602, "olLate", InvokeC(GetC(I_4602, "olLate", ref _ic4605[2258]), "filter", ref _mc4630[509], Fn((V _arrowThis4747, int _argc4740, V e_4746, V _a4743, V _a4744, V _a4745, V[] _rest4741) => {
MC[] _mc4749 = _mc;
IC[] _ic4748 = _ic;
return (GeN(InvokeC(GetC(r_4698, "late", ref _ic4748[2257]), "indexOf", ref _mc4749[508], e_4746), 0D) ? V.True : V.False);
}, 1, "", true)), ref _ic4605[2259]);
Call(outline_94, V.Undef, I_4602);
}
}
}
return default;
}, 1, "outlineTick", false);
setLight_96 = Fn((V _self4750, int _argc4751, V I_4757, V L_4758, V _a4755, V _a4756, V[] _rest4752) => {
MC[] _mc4776 = _mc;
IC[] _ic4774 = _ic;
V svg_4759 = default;
V u_4760 = default;
V NS_4761 = default;
V df_4762 = default;
V mkL_4763 = default;
V T_4764 = default;
V tintOn_4765 = default;
V st_4766 = default;
V ac_4767 = default;
V rc_4768 = default;
V sh_4769 = default;
V mix_4770 = default;
V d_4771 = default;
V n_4772 = default;
V oc_4773 = default;
if (_self4750.IsNullish) _self4750 = GlobalV;
svg_4759 = (GetC(I_4757, "root", ref _ic4774[2260]) is var _t4775 && !Truthy(_t4775) ? _t4775 : GetC(GetC(I_4757, "root", ref _ic4774[2261]), "ownerSVGElement", ref _ic4774[2262]));
if (!(Truthy(svg_4759))) {
return default;
}
u_4760 = GetC(I_4757, "u", ref _ic4774[2263]);
NS_4761 = ((V)("http://www.w3.org/2000/svg"));
df_4762 = InvokeC(svg_4759, "querySelector", ref _mc4776[510], ((V)("defs")));
mkL_4763 = Fn((V _arrowThis4786, int _argc4777, V tag_4783, V at_4784, V par_4785, V _a4782, V[] _rest4778) => {
MC[] _mc4789 = _mc;
IC[] _ic4788 = _ic;
V e_4787 = default;
e_4787 = InvokeC(GV("document", ref _ic4788[2264]), "createElementNS", ref _mc4789[511], NS_4761, tag_4783);
InvokeC(Object_keys(at_4784), "forEach", ref _mc4789[513], Fn((V _arrowThis4797, int _argc4790, V k_4796, V _a4793, V _a4794, V _a4795, V[] _rest4791) => {
MC[] _mc4798 = _mc;
return InvokeC(e_4787, "setAttribute", ref _mc4798[512], k_4796, GetK(at_4784, k_4796));
}, 1, "", true));
if (Truthy(par_4785)) {
InvokeC(par_4785, "appendChild", ref _mc4789[514], e_4787);
}
return e_4787;
return default;
}, 3, "", true);
if (!(Truthy(GetC(I_4757, "lt", ref _ic4774[2265])))) {
V R_4799 = default;
V gm_4800 = default;
V tint_4801 = default;
V cast_4802 = default;
V part_4803 = default;
V E0_4804 = default;
V tailOL_4805 = default;
V wg0_4806 = default;
V whOL_4807 = default;
V WHISK_4808 = default;
if (!(Truthy(L_4758))) {
return default;
}
InvokeC(Object_keys(GetC(I_4757, "pg", ref _ic4774[2268])), "forEach", ref _mc4776[515], Fn((V _arrowThis4816, int _argc4809, V k_4815, V _a4812, V _a4813, V _a4814, V[] _rest4810) => {
IC[] _ic4817 = _ic;
SetC(GetK(GetC(I_4757, "pg", ref _ic4817[2266]), k_4815), "id", ((V)(JsStrBuf.Begin().S("pg").V(k_4815).V(u_4760).End())), ref _ic4817[2267]);
return default;
}, 1, "", true));
InvokeC(df_4762, "insertAdjacentHTML", ref _mc4776[518], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"lm").V(u_4760).S("\" maskUnits=\"userSpaceOnUse\" x=\"-12\" y=\"-25\" width=\"124\" height=\"128\" style=\"mask-type:alpha\">").V(InvokeC(InvokeC(Object_keys(GetC(I_4757, "pg", ref _ic4774[2269])), "map", ref _mc4776[516], Fn((V _arrowThis4825, int _argc4818, V k_4824, V _a4821, V _a4822, V _a4823, V[] _rest4819) => {
return ((V)(JsStrBuf.Begin().S("<use href=\"#pg").V(k_4824).V(u_4760).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc4776[517], ((V)("")))).S("</mask>").S("<linearGradient id=\"la").V(u_4760).S("\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" x2=\"0\"><stop offset=\"0\"/><stop offset=\"1\"/></linearGradient>").S("<radialGradient id=\"lhg").V(u_4760).S("\" r=\"0.42\"><stop offset=\"0\"/><stop offset=\"1\"/></radialGradient>").S("<radialGradient id=\"lc").V(u_4760).S("\"><stop offset=\"0\" stop-opacity=\"1\"/><stop offset=\"0.45\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-opacity=\"0\"/></radialGradient>").End())));
R_4799 = Lit(ref _sh[39], _ln[39], ((V)((-12D))), ((V)((-25D))), ((V)(124D)), ((V)(128D)));
gm_4800 = Call(mkL_4763, V.Undef, ((V)("g")), Lit(ref _sh[40], _ln[40], ((V)(JsStrBuf.Begin().S("url(#lm").V(u_4760).S(")").End())), ((V)(1D))));
SetC(GetC(gm_4800, "style", ref _ic4774[2270]), "mixBlendMode", ((V)("multiply")), ref _ic4774[2271]);
tint_4801 = Call(mkL_4763, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[41], _ln[41], ((V)("#ffffff"))), R_4799), gm_4800);
Call(mkL_4763, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[42], _ln[42], ((V)(JsStrBuf.Begin().S("url(#la").V(u_4760).S(")").End()))), R_4799), gm_4800);
cast_4802 = Call(mkL_4763, V.Undef, ((V)("ellipse")), Lit(ref _sh[43], _ln[43], ((V)(JsStrBuf.Begin().S("url(#lc").V(u_4760).S(")").End())), ((V)(1D))));
InvokeC(GetC(GetC(I_4757, "shadow", ref _ic4774[2273]), "parentNode", ref _ic4774[2274]), "insertBefore", ref _mc4776[519], cast_4802, GetC(I_4757, "shadow", ref _ic4774[2272]));
part_4803 = NewObj(0).V;
InvokeC(LPARTS_74, "forEach", ref _mc4776[531], Fn((V _arrowThis4839, int _argc4826, V _a4828, V _a4829, V _a4830, V _a4831, V[] _rest4827) => {
MC[] _mc4846 = _mc;
IC[] _ic4845 = _ic;
V src_4840 = default;
V g_4841 = default;
V tube_4842 = default;
V P_4843 = default;
V mA_4844 = default;
V k_4834 = default;
V size_4836 = default;
V mode_4838 = default;
{ V _t4832 = ListOf(_a4828);
{ V _t4833 = GetIdx(_t4832, 0D);
k_4834 = _t4833; }
{ V _t4835 = GetIdx(_t4832, 1D);
size_4836 = _t4835; }
{ V _t4837 = GetIdx(_t4832, 2D);
mode_4838 = _t4837; }
}
src_4840 = Call(lightSrc_87, V.Undef, I_4757, k_4834);
if ((!(Truthy(src_4840)) || !(Truthy(GetK(GetC(I_4757, "pg", ref _ic4845[2275]), k_4834))))) {
return default;
}
g_4841 = Call(mkL_4763, V.Undef, ((V)("g")), Lit(ref _sh[44], _ln[44], ((V)("none")), ((V)(1D))));
tube_4842 = (SEqS(mode_4838, "tube") ? V.True : V.False);
if (Truthy(tube_4842)) {
InvokeC(df_4762, "insertAdjacentHTML", ref _mc4846[520], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"ltc").V(k_4834).V(u_4760).S("\" clipPathUnits=\"userSpaceOnUse\"><path clip-rule=\"evenodd\"/></clipPath>").End())));
} else {
InvokeC(df_4762, "insertAdjacentHTML", ref _mc4846[521], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"lsg").V(k_4834).V(u_4760).S("\" r=\"0.78\"><stop offset=\"0.42\"/><stop offset=\"0.72\"/><stop offset=\"0.9\"/><stop offset=\"1\"/></radialGradient>").End())));
}
P_4843 = Lit(ref _sh[48], _ln[48], k_4834, size_4836, src_4840, g_4841, tube_4842, Arr(), Call(rgbOf_81, V.Undef, src_4840), (Truthy(tube_4842) ? V.Null : InvokeC(df_4762, "querySelector", ref _mc4846[522], ((V)(JsStrBuf.Begin().S("#lsg").V(k_4834).V(u_4760).End())))), Call(mkL_4763, V.Undef, ((V)("path")), (Truthy(tube_4842) ? Lit(ref _sh[45], _ln[45], ((V)(JsStrBuf.Begin().S("url(#ltc").V(k_4834).V(u_4760).S(")").End()))) : Lit(ref _sh[46], _ln[46], ((V)(JsStrBuf.Begin().S("url(#lsg").V(k_4834).V(u_4760).S(")").End())))), g_4841), (Truthy(tube_4842) ? V.Null : Call(mkL_4763, V.Undef, ((V)("path")), Lit(ref _sh[47], _ln[47], ((V)(JsStrBuf.Begin().S("url(#lhg").V(u_4760).S(")").End()))), g_4841)), (Truthy(tube_4842) ? InvokeC(df_4762, "querySelector", ref _mc4846[523], ((V)(JsStrBuf.Begin().S("#ltc").V(k_4834).V(u_4760).S(" path").End()))) : V.Null));
InvokeC((GetK(LOCC_75, k_4834) is var _t4863 && Truthy(_t4863) ? _t4863 : Arr()), "forEach", ref _mc4846[527], Fn((V _arrowThis4858, int _argc4847, V _a4849, V _a4850, V _a4851, V _a4852, V[] _rest4848) => {
MC[] _mc4861 = _mc;
IC[] _ic4862 = _ic;
V os_4859 = default;
V id_4860 = default;
V o_4855 = default;
V w_4857 = default;
{ V _t4853 = ListOf(_a4849);
{ V _t4854 = GetIdx(_t4853, 0D);
o_4855 = _t4854; }
{ V _t4856 = GetIdx(_t4853, 1D);
w_4857 = _t4856; }
}
os_4859 = Call(lightSrc_87, V.Undef, I_4757, o_4855);
if (!(Truthy(os_4859))) {
return default;
}
id_4860 = ((V)(JsStrBuf.Begin().S("lo").V(k_4834).V(o_4855).V(u_4760).End()));
InvokeC(df_4762, "insertAdjacentHTML", ref _mc4861[524], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"").V(id_4860).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
PushC(GetC(P_4843, "occ", ref _ic4862[2276]), ref _mc4861[526], Lit(ref _sh[50], _ln[50], o_4855, w_4857, os_4859, InvokeC(df_4762, "querySelector", ref _mc4861[525], ((V)(JsStrBuf.Begin().S("#").V(id_4860).S(" path").End()))), Call(mkL_4763, V.Undef, ((V)("path")), Lit(ref _sh[49], _ln[49], ((V)(JsStrBuf.Begin().S("url(#").V(id_4860).S(")").End()))), g_4841)));
return default;
}, 1, "", true));
mA_4844 = InvokeC(GetK(GetC(I_4757, "pg", ref _ic4845[2277]), k_4834), "getAttribute", ref _mc4846[528], ((V)("mask")));
if (Truthy(mA_4844)) {
InvokeC(g_4841, "setAttribute", ref _mc4846[529], ((V)("mask")), mA_4844);
}
SetK(part_4803, k_4834, P_4843);
InvokeC(GetK(GetC(I_4757, "pg", ref _ic4845[2278]), k_4834), "after", ref _mc4846[530], g_4841);
return default;
}, 1, "", true));
E0_4804 = (GetC(I_4757, "E", ref _ic4774[2279]) is var _t4864 && Truthy(_t4864) ? _t4864 : NewObj(0).V);
tailOL_4805 = V.Null;
if (Truthy(((GetC(E0_4804, "tail", ref _ic4774[2280]) is var _t4865 && !Truthy(_t4865) ? _t4865 : (!(Truthy(GetC(E0_4804, "tailF", ref _ic4774[2281]))) ? V.True : V.False)) is var _t4866 && !Truthy(_t4866) ? _t4866 : (!(Truthy(GetC(part_4803, "tail", ref _ic4774[2282]))) ? V.True : V.False)))) {
V g_4867 = default;
V mp_4868 = default;
V tc_4869 = default;
InvokeC(df_4762, "insertAdjacentHTML", ref _mc4776[532], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"ltm").V(u_4760).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"none\" stroke=\"#fff\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path fill=\"none\" stroke=\"#000\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></mask>").End())));
g_4867 = Call(mkL_4763, V.Undef, ((V)("g")), Lit(ref _sh[51], _ln[51], ((V)("none")), ((V)(1D))));
mp_4868 = InvokeC(df_4762, "querySelectorAll", ref _mc4776[533], ((V)(JsStrBuf.Begin().S("#ltm").V(u_4760).S(" path").End())));
tc_4869 = Arr(((V)(200D)), ((V)(140D)), ((V)(100D)));
try {
tc_4869 = (Call(rgbP_80, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic4774[2285]), V.Undef, GetC(E0_4804, "tail", ref _ic4774[2284])), "stroke", ref _ic4774[2286])) is var _t4870 && Truthy(_t4870) ? _t4870 : tc_4869);
} catch (System.Exception _ex4871) {
V x_4872 = default;
x_4872 = Caught(_ex4871);

}
SetC(part_4803, "tail", Lit(ref _sh[53], _ln[53], ((V)("tail")), ((V)(16D)), GetC(E0_4804, "tail", ref _ic4774[2287]), g_4867, Arr(), (true ? V.True : V.False), tc_4869, Call(mkL_4763, V.Undef, ((V)("path")), Lit(ref _sh[52], _ln[52], ((V)("none")), ((V)("round")), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#ltm").V(u_4760).S(")").End()))), g_4867), GetI(mp_4868, 0), GetI(mp_4868, 1)), ref _ic4774[2288]);
InvokeC(GetC(GetC(I_4757, "pg", ref _ic4774[2289]), "tail", ref _ic4774[2290]), "after", ref _mc4776[534], g_4867);
}
wg0_4806 = ((GetC(E0_4804, "wh", ref _ic4774[2291]) is var _t4873 && !Truthy(_t4873) ? _t4873 : GetI(GetC(E0_4804, "wh", ref _ic4774[2292]), 0)) is var _t4874 && !Truthy(_t4874) ? _t4874 : GetC(GetI(GetC(E0_4804, "wh", ref _ic4774[2293]), 0), "parentNode", ref _ic4774[2294]));
whOL_4807 = V.Null;
WHISK_4808 = (false ? V.True : V.False);
if (Truthy(((WHISK_4808 is var _t4875 && !Truthy(_t4875) ? _t4875 : wg0_4806) is var _t4877 && !Truthy(_t4877) ? _t4877 : (!SEqS((InvokeC(wg0_4806, "getAttribute", ref _mc4776[535], ((V)("stroke"))) is var _t4876 && Truthy(_t4876) ? _t4876 : ((V)("none"))), "none") ? V.True : V.False)))) {
V g_4878 = default;
g_4878 = Call(mkL_4763, V.Undef, ((V)("g")), Lit(ref _sh[54], _ln[54], ((V)("none")), ((V)("round")), ((V)("round")), ((V)("none")), ((V)(1D))));
InvokeC(wg0_4806, "before", ref _mc4776[536], g_4878);
whOL_4807 = Lit(ref _sh[55], _ln[55], g_4878, wg0_4806, InvokeC(wg0_4806, "getAttribute", ref _mc4776[537], ((V)("stroke"))), (((V)(ToNum(InvokeC(wg0_4806, "getAttribute", ref _mc4776[538], ((V)("stroke-width")))))) is var _t4879 && Truthy(_t4879) ? _t4879 : ((V)(0.9))), InvokeC(GetC(E0_4804, "wh", ref _ic4774[2295]), "map", ref _mc4776[539], Fn((V _arrowThis4886, int _argc4880, V _a4882, V _a4883, V _a4884, V _a4885, V[] _rest4881) => {
return Call(mkL_4763, V.Undef, ((V)("path")), NewObj(0).V, g_4878);
}, 0, "", true)));
}
InvokeC(GetC(I_4757, "root", ref _ic4774[2296]), "appendChild", ref _mc4776[540], gm_4800);
SetC(I_4757, "lt", Lit(ref _sh[56], _ln[56], gm_4800, tint_4801, cast_4802, part_4803, tailOL_4805, whOL_4807, InvokeC(df_4762, "querySelector", ref _mc4776[541], ((V)(JsStrBuf.Begin().S("#la").V(u_4760).End()))), InvokeC(df_4762, "querySelector", ref _mc4776[542], ((V)(JsStrBuf.Begin().S("#lhg").V(u_4760).End())))), ref _ic4774[2297]);
}
T_4764 = GetC(I_4757, "lt", ref _ic4774[2298]);
SetC(T_4764, "L", (L_4758 is var _t4887 && Truthy(_t4887) ? _t4887 : V.Null), ref _ic4774[2299]);
InvokeC(InvokeC(Arr(GetC(T_4764, "cast", ref _ic4774[2304])), "concat", ref _mc4776[544], InvokeC(Object_values(GetC(T_4764, "part", ref _ic4774[2303])), "map", ref _mc4776[543], Fn((V _arrowThis4904, int _argc4897, V P_4903, V _a4900, V _a4901, V _a4902, V[] _rest4898) => {
IC[] _ic4905 = _ic;
return GetC(P_4903, "g", ref _ic4905[2302]);
}, 1, "", true))), "forEach", ref _mc4776[545], Fn((V _arrowThis4895, int _argc4888, V e_4894, V _a4891, V _a4892, V _a4893, V[] _rest4889) => {
IC[] _ic4896 = _ic;
SetC(GetC(e_4894, "style", ref _ic4896[2300]), "display", ((V)((Truthy(L_4758) ? "" : "none"))), ref _ic4896[2301]);
return default;
}, 1, "", true));
InvokeC(GetC(I_4757, "shadow", ref _ic4774[2307]), "setAttribute", ref _mc4776[546], ((V)("fill")), (Truthy((L_4758 is var _t4906 && !Truthy(_t4906) ? _t4906 : GetC(L_4758, "castC", ref _ic4774[2306]))) ? GetC(L_4758, "castC", ref _ic4774[2305]) : ((V)("#6a1b9a"))));
if (!(Truthy(L_4758))) {
SetC(GetC(GetC(T_4764, "gm", ref _ic4774[2308]), "style", ref _ic4774[2309]), "display", ((V)("none")), ref _ic4774[2310]);
if (Truthy(GetC(T_4764, "tailOL", ref _ic4774[2311]))) {
SetC(GetC(GetC(T_4764, "tailOL", ref _ic4774[2312]), "style", ref _ic4774[2313]), "display", ((V)("none")), ref _ic4774[2314]);
}
if (Truthy(GetC(T_4764, "whOL", ref _ic4774[2315]))) {
SetC(GetC(GetC(GetC(T_4764, "whOL", ref _ic4774[2316]), "g", ref _ic4774[2317]), "style", ref _ic4774[2318]), "display", ((V)("none")), ref _ic4774[2319]);
InvokeC(GetC(GetC(T_4764, "whOL", ref _ic4774[2322]), "wg", ref _ic4774[2323]), "setAttribute", ref _mc4776[547], ((V)("stroke")), GetC(GetC(T_4764, "whOL", ref _ic4774[2320]), "c0", ref _ic4774[2321]));
}
return default;
}
tintOn_4765 = ((!(!(Truthy((GetC(L_4758, "tint", ref _ic4774[2324]) is var _t4907 && !Truthy(_t4907) ? _t4907 : (!(Truthy(InvokeC(NewRegExp(RX6, "^#f{6}$", "i"), "test", ref _mc4776[548], GetC(L_4758, "tint", ref _ic4774[2325])))) ? V.True : V.False))))) || GtN((GetC(L_4758, "ao", ref _ic4774[2326]) is var _t4908 && Truthy(_t4908) ? _t4908 : ((V)(0D))), 0D)) ? V.True : V.False);
SetC(GetC(GetC(T_4764, "gm", ref _ic4774[2327]), "style", ref _ic4774[2328]), "display", ((V)((Truthy(tintOn_4765) ? "" : "none"))), ref _ic4774[2329]);
st_4766 = Fn((V _arrowThis4917, int _argc4909, V g_4915, V cols_4916, V _a4913, V _a4914, V[] _rest4910) => {
MC[] _mc4929 = _mc;
IC[] _ic4928 = _ic;
return InvokeC(new ArrBuilder().Spread(GetC(g_4915, "children", ref _ic4928[2330])).V, "forEach", ref _mc4929[551], Fn((V _arrowThis4926, int _argc4918, V s_4924, V i_4925, V _a4922, V _a4923, V[] _rest4919) => {
MC[] _mc4927 = _mc;
InvokeC(s_4924, "setAttribute", ref _mc4927[549], ((V)("stop-color")), GetI(GetK(cols_4916, i_4925), 0));
InvokeC(s_4924, "setAttribute", ref _mc4927[550], ((V)("stop-opacity")), GetI(GetK(cols_4916, i_4925), 1));
return default;
}, 2, "", true));
}, 2, "", true);
ac_4767 = ((GetC(L_4758, "aoC", ref _ic4774[2331]) is var _t4930 && Truthy(_t4930) ? _t4930 : GetC(L_4758, "shC", ref _ic4774[2332])) is var _t4931 && Truthy(_t4931) ? _t4931 : ((V)("#5a2a48")));
rc_4768 = (GetC(L_4758, "rimC", ref _ic4774[2333]) is var _t4932 && Truthy(_t4932) ? _t4932 : ((V)("#fff3d2")));
sh_4769 = (GetC(L_4758, "sh", ref _ic4774[2335]).IsNullish ? ((V)(0.4)) : GetC(L_4758, "sh", ref _ic4774[2334]));
mix_4770 = (GetC(L_4758, "shMix", ref _ic4774[2337]).IsNullish ? ((V)(1D)) : GetC(L_4758, "shMix", ref _ic4774[2336]));
Call(st_4766, V.Undef, GetC(T_4764, "ga", ref _ic4774[2338]), Arr(Arr(ac_4767, ((V)(0D))), Arr(ac_4767, (GetC(L_4758, "ao", ref _ic4774[2339]) is var _t4933 && Truthy(_t4933) ? _t4933 : ((V)(0D))))));
InvokeC(GetC(T_4764, "tint", ref _ic4774[2341]), "setAttribute", ref _mc4776[552], ((V)("fill")), (GetC(L_4758, "tint", ref _ic4774[2340]) is var _t4934 && Truthy(_t4934) ? _t4934 : ((V)("#ffffff"))));
Call(st_4766, V.Undef, GetC(T_4764, "ghi", ref _ic4774[2342]), Arr(Arr(rc_4768, (GetC(L_4758, "rim", ref _ic4774[2343]) is var _t4935 && Truthy(_t4935) ? _t4935 : ((V)(0D)))), Arr(rc_4768, ((V)(0D)))));
InvokeC(new ArrBuilder().Spread(GetC(InvokeC(GetC(GetC(T_4764, "cast", ref _ic4774[2345]), "ownerSVGElement", ref _ic4774[2346]), "querySelector", ref _mc4776[554], ((V)(JsStrBuf.Begin().S("#lc").V(u_4760).End()))), "children", ref _ic4774[2347])).V, "forEach", ref _mc4776[555], Fn((V _arrowThis4943, int _argc4936, V s_4942, V _a4939, V _a4940, V _a4941, V[] _rest4937) => {
MC[] _mc4946 = _mc;
IC[] _ic4944 = _ic;
return InvokeC(s_4942, "setAttribute", ref _mc4946[553], ((V)("stop-color")), (GetC(L_4758, "castC", ref _ic4944[2344]) is var _t4945 && Truthy(_t4945) ? _t4945 : ((V)("#2a1a30"))));
}, 1, "", true));
d_4771 = (GetC(L_4758, "dir", ref _ic4774[2348]) is var _t4947 && Truthy(_t4947) ? _t4947 : Arr(((V)(0.7)), ((V)(0.6))));
n_4772 = (((V)(Hypot(ToNum(GetI(d_4771, 0)), ToNum(GetI(d_4771, 1))))) is var _t4948 && Truthy(_t4948) ? _t4948 : ((V)(1D)));
SetC(T_4764, "dx", ((V)((ToNum(GetI(d_4771, 0)) / ToNum(n_4772)))), ref _ic4774[2349]);
SetC(T_4764, "dy", ((V)((ToNum(GetI(d_4771, 1)) / ToNum(n_4772)))), ref _ic4774[2350]);
InvokeC(GetC(T_4764, "ghi", ref _ic4774[2352]), "setAttribute", ref _mc4776[556], ((V)("cx")), ((V)(H400((0.5 - (0.24 * ToNum(GetC(T_4764, "dx", ref _ic4774[2351]))))))));
InvokeC(GetC(T_4764, "ghi", ref _ic4774[2354]), "setAttribute", ref _mc4776[557], ((V)("cy")), ((V)(H400((0.42 - (0.24 * ToNum(GetC(T_4764, "dy", ref _ic4774[2353]))))))));
InvokeC(Object_values(GetC(T_4764, "part", ref _ic4774[2373])), "forEach", ref _mc4776[564], Fn((V _arrowThis4956, int _argc4949, V P_4955, V _a4952, V _a4953, V _a4954, V[] _rest4950) => {
MC[] _mc4959 = _mc;
IC[] _ic4958 = _ic;
V sc_4957 = default;
SetC(P_4955, "sc", (Truthy(GetC(L_4758, "shC", ref _ic4958[2358])) ? Call(mixHex_86, V.Undef, Call(shadeOf_85, V.Undef, GetC(P_4955, "col", ref _ic4958[2355])), GetC(L_4758, "shC", ref _ic4958[2356]), mix_4770) : Call(shadeOf_85, V.Undef, GetC(P_4955, "col", ref _ic4958[2357]))), ref _ic4958[2359]);
sc_4957 = GetC(P_4955, "sc", ref _ic4958[2360]);
if (Truthy(GetC(P_4955, "gs", ref _ic4958[2361]))) {
Call(st_4766, V.Undef, GetC(P_4955, "gs", ref _ic4958[2362]), Arr(Arr(sc_4957, ((V)(0D))), Arr(sc_4957, ((V)((ToNum(sh_4769) * 0.42)))), Arr(sc_4957, ((V)((ToNum(sh_4769) * 0.85)))), Arr(sc_4957, sh_4769)));
InvokeC(GetC(P_4955, "gs", ref _ic4958[2364]), "setAttribute", ref _mc4959[558], ((V)("cx")), ((V)(H400((0.5 - (0.2 * ToNum(GetC(T_4764, "dx", ref _ic4958[2363]))))))));
InvokeC(GetC(P_4955, "gs", ref _ic4958[2366]), "setAttribute", ref _mc4959[559], ((V)("cy")), ((V)(H400((0.5 - (0.2 * ToNum(GetC(T_4764, "dy", ref _ic4958[2365]))))))));
}
if (Truthy(GetC(P_4955, "tube", ref _ic4958[2367]))) {
InvokeC(GetC(P_4955, "sh", ref _ic4958[2368]), "setAttribute", ref _mc4959[560], ((V)("fill")), sc_4957);
InvokeC(GetC(P_4955, "sh", ref _ic4958[2369]), "setAttribute", ref _mc4959[561], ((V)("opacity")), ((V)(H400((ToNum(sh_4769) * 0.8)))));
}
if (Truthy(GetC(P_4955, "st", ref _ic4958[2370]))) {
InvokeC(GetC(P_4955, "sh", ref _ic4958[2371]), "setAttribute", ref _mc4959[562], ((V)("stroke")), sc_4957);
InvokeC(GetC(P_4955, "sh", ref _ic4958[2372]), "setAttribute", ref _mc4959[563], ((V)("opacity")), ((V)(H400((ToNum(sh_4769) * 0.8)))));
}
return default;
}, 1, "", true));
oc_4773 = (GetC(L_4758, "occ", ref _ic4774[2375]).IsNullish ? sh_4769 : GetC(L_4758, "occ", ref _ic4774[2374]));
InvokeC(Object_values(GetC(T_4764, "part", ref _ic4774[2381])), "forEach", ref _mc4776[568], Fn((V _arrowThis4967, int _argc4960, V P_4966, V _a4963, V _a4964, V _a4965, V[] _rest4961) => {
MC[] _mc4979 = _mc;
IC[] _ic4978 = _ic;
return InvokeC(GetC(P_4966, "occ", ref _ic4978[2380]), "forEach", ref _mc4979[567], Fn((V _arrowThis4975, int _argc4968, V O_4974, V _a4971, V _a4972, V _a4973, V[] _rest4969) => {
MC[] _mc4977 = _mc;
IC[] _ic4976 = _ic;
InvokeC(GetC(O_4974, "e", ref _ic4976[2377]), "setAttribute", ref _mc4977[565], ((V)("fill")), GetC(P_4966, "sc", ref _ic4976[2376]));
InvokeC(GetC(O_4974, "e", ref _ic4976[2379]), "setAttribute", ref _mc4977[566], ((V)("opacity")), ((V)(H400(Min(0.9, ((ToNum(oc_4773) * ToNum(GetC(O_4974, "w", ref _ic4976[2378]))) * 1.3))))));
return default;
}, 1, "", true));
}, 1, "", true));
SetC(T_4764, "lw", (GetC(L_4758, "line", ref _ic4774[2382]) is var _t4980 && Truthy(_t4980) ? _t4980 : ((V)(0D))), ref _ic4774[2383]);
SetC(T_4764, "dirty", ((V)(1D)), ref _ic4774[2384]);
if (Truthy(GetC(T_4764, "whOL", ref _ic4774[2385]))) {
V W_4981 = default;
W_4981 = GetC(T_4764, "whOL", ref _ic4774[2386]);
SetC(GetC(GetC(W_4981, "g", ref _ic4774[2388]), "style", ref _ic4774[2389]), "display", ((V)((Truthy(GetC(T_4764, "lw", ref _ic4774[2387])) ? "" : "none"))), ref _ic4774[2390]);
InvokeC(GetC(W_4981, "wg", ref _ic4774[2394]), "setAttribute", ref _mc4776[569], ((V)("stroke")), (Truthy(GetC(T_4764, "lw", ref _ic4774[2393])) ? Call(mixHex_86, V.Undef, GetC(W_4981, "c0", ref _ic4774[2391]), ((V)("#ffffff")), ((V)(0.5))) : GetC(W_4981, "c0", ref _ic4774[2392])));
InvokeC(GetC(W_4981, "g", ref _ic4774[2400]), "setAttribute", ref _mc4776[570], ((V)("stroke")), (GetC(L_4758, "lineC", ref _ic4774[2395]) is var _t4984 && Truthy(_t4984) ? _t4984 : Call(lineOf_84, V.Undef, Call(rgbOf_81, V.Undef, ((GetC(I_4757, "E", ref _ic4774[2396]) is var _t4982 && !Truthy(_t4982) ? _t4982 : GetC(GetC(I_4757, "E", ref _ic4774[2397]), "skull", ref _ic4774[2398])) is var _t4983 && Truthy(_t4983) ? _t4983 : GetC(I_4757, "root", ref _ic4774[2399]))))));
InvokeC(GetC(W_4981, "g", ref _ic4774[2403]), "setAttribute", ref _mc4776[571], ((V)("stroke-width")), ((V)(H400(ToNum(Add(GetC(W_4981, "w0", ref _ic4774[2401]), ((V)((2D * Min(0.32, (ToNum(GetC(T_4764, "lw", ref _ic4774[2402])) * 0.3)))))))))));
InvokeC(GetC(W_4981, "ps", ref _ic4774[2406]), "forEach", ref _mc4776[572], Fn((V _arrowThis4992, int _argc4985, V q_4991, V _a4988, V _a4989, V _a4990, V[] _rest4986) => {
IC[] _ic4993 = _ic;
SetC(q_4991, "_d", V.Null, ref _ic4993[2404]);
SetC(q_4991, "_o", V.Null, ref _ic4993[2405]);
return default;
}, 1, "", true));
}
return default;
}, 2, "setLight", false);
litTick_97 = Fn((V _self4994, int _argc4995, V I_5001, V P_5002, V G_5003, V sq_5004, V[] _rest4996) => {
MC[] _mc5078 = _mc;
IC[] _ic5014 = _ic;
V T_5006 = default;
V L_5007 = default;
V S_5008 = default;
V cx_5009 = default;
V dx_5010 = default;
V dy_5011 = default;
double len_5012 = 0;
double off_5013 = 0;
V gl_5005 = default;
if (_self4994.IsNullish) _self4994 = GlobalV;
gl_5005 = (_argc4995 > 4 ? _rest4996[0] : V.Undef);
T_5006 = GetC(I_5001, "lt", ref _ic5014[2407]);
L_5007 = (T_5006 is var _t5015 && !Truthy(_t5015) ? _t5015 : GetC(T_5006, "L", ref _ic5014[2408]));
if (!(Truthy(L_5007))) {
return default;
}
S_5008 = Fn((V _arrowThis5025, int _argc5016, V e_5022, V a_5023, V v_5024, V _a5021, V[] _rest5017) => {
MC[] _mc5026 = _mc;
return InvokeC(e_5022, "setAttribute", ref _mc5026[573], a_5023, ((V)(H400(ToNum(v_5024)))));
}, 3, "", true);
cx_5009 = Add(Add(((V)(50D)), GetC(P_5002, "x", ref _ic5014[2409])), ((V)((ToNum(GetC(P_5002, "lean", ref _ic5014[2410])) * 0.1))));
dx_5010 = GetC(T_5006, "dx", ref _ic5014[2411]);
dy_5011 = GetC(T_5006, "dy", ref _ic5014[2412]);
if (!SEqS(GetC(GetC(GetC(T_5006, "gm", ref _ic5014[2413]), "style", ref _ic5014[2414]), "display", ref _ic5014[2415]), "none")) {
Call(S_5008, V.Undef, GetC(T_5006, "ga", ref _ic5014[2416]), ((V)("y1")), ((V)(((ToNum(G_5003) - 19D) - (ToNum(gl_5005) * 0.6)))));
Call(S_5008, V.Undef, GetC(T_5006, "ga", ref _ic5014[2417]), ((V)("y2")), ((V)((ToNum(Add(G_5003, ((V)(1D)))) - (ToNum(gl_5005) * 0.6)))));
}
InvokeC(Object_values(GetC(T_5006, "part", ref _ic5014[2504])), "forEach", ref _mc5078[599], Fn((V _arrowThis5034, int _argc5027, V Q_5033, V _a5030, V _a5031, V _a5032, V[] _rest5028) => {
MC[] _mc5043 = _mc;
IC[] _ic5042 = _ic;
V dd_5035 = default;
V vis_5036 = default;
V O_5037 = default;
V po_5038 = default;
V so_5039 = default;
double op_5040 = 0;
V fr_5041 = default;
dd_5035 = (InvokeC(GetC(Q_5033, "src", ref _ic5042[2418]), "getAttribute", ref _mc5043[574], ((V)("d"))) is var _t5044 && Truthy(_t5044) ? _t5044 : ((V)("")));
vis_5036 = ((dd_5035 is var _t5045 && !Truthy(_t5045) ? _t5045 : (!SEqS(GetC(GetC(GetC(Q_5033, "src", ref _ic5042[2419]), "style", ref _ic5042[2420]), "display", ref _ic5042[2421]), "none") ? V.True : V.False)) is var _t5046 && !Truthy(_t5046) ? _t5046 : (!SEqS(InvokeC(GetC(Q_5033, "src", ref _ic5042[2422]), "getAttribute", ref _mc5043[575], ((V)("opacity"))), "0") ? V.True : V.False));
O_5037 = (Truthy((GetC(Q_5033, "st", ref _ic5042[2424]) is var _t5047 && !Truthy(_t5047) ? _t5047 : GetC(T_5006, "lw", ref _ic5042[2425]))) ? GetC(T_5006, "tailOL", ref _ic5042[2423]) : V.Null);
if (!(Truthy(vis_5036))) {
if (!SEqS(GetC(GetC(GetC(Q_5033, "g", ref _ic5042[2426]), "style", ref _ic5042[2427]), "display", ref _ic5042[2428]), "none")) {
SetC(GetC(GetC(Q_5033, "g", ref _ic5042[2429]), "style", ref _ic5042[2430]), "display", ((V)("none")), ref _ic5042[2431]);
}
if (Truthy(O_5037)) {
SetC(GetC(O_5037, "style", ref _ic5042[2432]), "display", ((V)("none")), ref _ic5042[2433]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(Q_5033, "g", ref _ic5042[2434]), "style", ref _ic5042[2435]), "display", ref _ic5042[2436]), "none")) {
SetC(GetC(GetC(Q_5033, "g", ref _ic5042[2437]), "style", ref _ic5042[2438]), "display", ((V)("")), ref _ic5042[2439]);
}
if (!SEq(GetC(GetC(Q_5033, "g", ref _ic5042[2440]), "previousSibling", ref _ic5042[2441]), GetK(GetC(I_5001, "pg", ref _ic5042[2442]), GetC(Q_5033, "k", ref _ic5042[2443])))) {
InvokeC(GetK(GetC(I_5001, "pg", ref _ic5042[2445]), GetC(Q_5033, "k", ref _ic5042[2446])), "after", ref _mc5043[576], GetC(Q_5033, "g", ref _ic5042[2444]));
}
po_5038 = InvokeC(GetK(GetC(I_5001, "pg", ref _ic5042[2447]), GetC(Q_5033, "k", ref _ic5042[2448])), "getAttribute", ref _mc5043[577], ((V)("opacity")));
so_5039 = InvokeC(GetC(Q_5033, "src", ref _ic5042[2449]), "getAttribute", ref _mc5043[578], ((V)("opacity")));
op_5040 = ((po_5038.IsNullish ? 1D : ToNum(po_5038)) * (so_5039.IsNullish ? 1D : ToNum(so_5039)));
InvokeC(GetC(Q_5033, "g", ref _ic5042[2450]), "setAttribute", ref _mc5043[579], ((V)("opacity")), ((V)(H400(op_5040))));
if (Truthy(GetC(Q_5033, "st", ref _ic5042[2451]))) {
V tw_5048 = default;
V key_5049 = default;
double sw_5050 = 0;
double w_5051 = 0;
if (Truthy(O_5037)) {
if (SEqS(GetC(GetC(O_5037, "style", ref _ic5042[2452]), "display", ref _ic5042[2453]), "none")) {
SetC(GetC(O_5037, "style", ref _ic5042[2454]), "display", ((V)("")), ref _ic5042[2455]);
}
if (!SEq(GetC(O_5037, "nextSibling", ref _ic5042[2456]), GetC(GetC(I_5001, "pg", ref _ic5042[2457]), "tail", ref _ic5042[2458]))) {
InvokeC(GetC(GetC(I_5001, "pg", ref _ic5042[2459]), "tail", ref _ic5042[2460]), "before", ref _mc5043[580], O_5037);
}
InvokeC(O_5037, "setAttribute", ref _mc5043[581], ((V)("opacity")), ((V)(H400(op_5040))));
}
tw_5048 = (((V)(ToNum(InvokeC(GetC(Q_5033, "src", ref _ic5042[2461]), "getAttribute", ref _mc5043[582], ((V)("stroke-width")))))) is var _t5052 && Truthy(_t5052) ? _t5052 : ((V)(7D)));
key_5049 = Add(Add(dd_5035, tw_5048), GetC(T_5006, "lw", ref _ic5042[2462]));
if ((SEq(GetC(Q_5033, "d", ref _ic5042[2463]), key_5049) && !(Truthy(GetC(T_5006, "dirty", ref _ic5042[2464]))))) {
return default;
}
SetC(Q_5033, "d", key_5049, ref _ic5042[2465]);
sw_5050 = H400(ToNum(tw_5048));
w_5051 = (ToNum(tw_5048) * 0.36);
InvokeC(Arr(GetC(Q_5033, "sh", ref _ic5042[2466]), GetC(Q_5033, "mw", ref _ic5042[2467]), GetC(Q_5033, "mb", ref _ic5042[2468])), "forEach", ref _mc5043[585], Fn((V _arrowThis5060, int _argc5053, V e_5059, V _a5056, V _a5057, V _a5058, V[] _rest5054) => {
MC[] _mc5061 = _mc;
InvokeC(e_5059, "setAttribute", ref _mc5061[583], ((V)("d")), dd_5035);
InvokeC(e_5059, "setAttribute", ref _mc5061[584], ((V)("stroke-width")), ((V)(sw_5050)));
return default;
}, 1, "", true));
InvokeC(GetC(Q_5033, "mb", ref _ic5042[2469]), "setAttribute", ref _mc5043[586], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H400(((-ToNum(dx_5010)) * w_5051))).S(" ").N(H400(((-ToNum(dy_5011)) * w_5051))).S(")").End())));
if (Truthy(O_5037)) {
InvokeC(O_5037, "setAttribute", ref _mc5043[587], ((V)("d")), dd_5035);
InvokeC(O_5037, "setAttribute", ref _mc5043[588], ((V)("stroke-width")), ((V)(H400(ToNum(Add(tw_5048, ((V)((2D * ToNum(GetC(T_5006, "lw", ref _ic5042[2470])))))))))));
}
return default;
}
if (Truthy(((!SEq(GetC(Q_5033, "d", ref _ic5042[2471]), dd_5035) ? V.True : V.False) is var _t5062 && Truthy(_t5062) ? _t5062 : GetC(T_5006, "dirty", ref _ic5042[2472])))) {
SetC(Q_5033, "d", dd_5035, ref _ic5042[2473]);
InvokeC(GetC(Q_5033, "sh", ref _ic5042[2474]), "setAttribute", ref _mc5043[589], ((V)("d")), dd_5035);
if (Truthy(GetC(Q_5033, "hi", ref _ic5042[2475]))) {
InvokeC(GetC(Q_5033, "hi", ref _ic5042[2476]), "setAttribute", ref _mc5043[590], ((V)("d")), dd_5035);
}
if (Truthy(GetC(Q_5033, "tc", ref _ic5042[2477]))) {
double w_5063 = 0;
w_5063 = (ToNum(GetC(Q_5033, "size", ref _ic5042[2478])) * 0.22);
InvokeC(GetC(Q_5033, "tc", ref _ic5042[2479]), "setAttribute", ref _mc5043[591], ((V)("d")), Add(LRECT_76, dd_5035));
InvokeC(GetC(Q_5033, "tc", ref _ic5042[2480]), "setAttribute", ref _mc5043[592], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H400(((-ToNum(dx_5010)) * w_5063))).S(" ").N(H400(((-ToNum(dy_5011)) * w_5063))).S(")").End())));
}
}
fr_5041 = ((SEqS(GetI(GetC(Q_5033, "k", ref _ic5042[2481]), 0), "f") && !(!(NumTruthy(((double)(ToInt32(ToNum(InvokeC(GetC(GetC(I_5001, "pg", ref _ic5042[2484]), "body", ref _ic5042[2485]), "compareDocumentPosition", ref _mc5043[593], GetK(GetC(I_5001, "pg", ref _ic5042[2482]), GetC(Q_5033, "k", ref _ic5042[2483]))))) & ToInt32(4D))))))) ? V.True : V.False);
InvokeC(GetC(Q_5033, "occ", ref _ic5042[2503]), "forEach", ref _mc5043[598], Fn((V _arrowThis5071, int _argc5064, V O_5070, V _a5067, V _a5068, V _a5069, V[] _rest5065) => {
MC[] _mc5076 = _mc;
IC[] _ic5074 = _ic;
V od_5072 = default;
double k_5073 = 0;
if (SEqS(GetC(O_5070, "o", ref _ic5074[2486]), "body")) {
V dp_5075 = default;
dp_5075 = ((V)((Truthy(fr_5041) ? "none" : "")));
if (!SEq(GetC(GetC(GetC(O_5070, "e", ref _ic5074[2487]), "style", ref _ic5074[2488]), "display", ref _ic5074[2489]), dp_5075)) {
SetC(GetC(GetC(O_5070, "e", ref _ic5074[2490]), "style", ref _ic5074[2491]), "display", dp_5075, ref _ic5074[2492]);
}
}
od_5072 = (InvokeC(GetC(O_5070, "src", ref _ic5074[2493]), "getAttribute", ref _mc5076[594], ((V)("d"))) is var _t5077 && Truthy(_t5077) ? _t5077 : ((V)("")));
if (((SEq(GetC(O_5070, "d", ref _ic5074[2494]), od_5072) && SEq(GetC(O_5070, "dd", ref _ic5074[2495]), dd_5035)) && !(Truthy(GetC(T_5006, "dirty", ref _ic5074[2496]))))) {
return default;
}
SetC(O_5070, "d", od_5072, ref _ic5074[2497]);
SetC(O_5070, "dd", dd_5035, ref _ic5074[2498]);
InvokeC(GetC(O_5070, "e", ref _ic5074[2499]), "setAttribute", ref _mc5076[595], ((V)("d")), dd_5035);
InvokeC(GetC(O_5070, "c", ref _ic5074[2500]), "setAttribute", ref _mc5076[596], ((V)("d")), od_5072);
k_5073 = (SEqS(GetC(O_5070, "o", ref _ic5074[2501]), "body") ? 1.6 : 1D);
InvokeC(GetC(O_5070, "c", ref _ic5074[2502]), "setAttribute", ref _mc5076[597], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H400(((ToNum(dx_5010) * 2.2) * k_5073))).S(" ").N(H400(((2.6 + (Max(0D, ToNum(dy_5011)) * 1.8)) * k_5073))).S(")").End())));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
SetC(T_5006, "dirty", ((V)(0D)), ref _ic5014[2505]);
if (Truthy((GetC(T_5006, "whOL", ref _ic5014[2506]) is var _t5079 && !Truthy(_t5079) ? _t5079 : GetC(T_5006, "lw", ref _ic5014[2507])))) {
InvokeC(GetC(GetC(I_5001, "E", ref _ic5014[2514]), "wh", ref _ic5014[2515]), "forEach", ref _mc5078[604], Fn((V _arrowThis5088, int _argc5080, V w_5086, V i_5087, V _a5084, V _a5085, V[] _rest5081) => {
MC[] _mc5093 = _mc;
IC[] _ic5092 = _ic;
V q_5089 = default;
V d_5090 = default;
V o_5091 = default;
q_5089 = GetK(GetC(GetC(T_5006, "whOL", ref _ic5092[2508]), "ps", ref _ic5092[2509]), i_5087);
if (!(Truthy(q_5089))) {
return default;
}
d_5090 = (InvokeC(w_5086, "getAttribute", ref _mc5093[600], ((V)("d"))) is var _t5094 && Truthy(_t5094) ? _t5094 : ((V)("")));
o_5091 = InvokeC(w_5086, "getAttribute", ref _mc5093[601], ((V)("opacity")));
if (!SEq(GetC(q_5089, "_d", ref _ic5092[2510]), d_5090)) {
SetC(q_5089, "_d", d_5090, ref _ic5092[2511]);
InvokeC(q_5089, "setAttribute", ref _mc5093[602], ((V)("d")), d_5090);
}
if (!SEq(GetC(q_5089, "_o", ref _ic5092[2512]), o_5091)) {
SetC(q_5089, "_o", o_5091, ref _ic5092[2513]);
if (!o_5091.IsNullish) {
InvokeC(q_5089, "setAttribute", ref _mc5093[603], ((V)("opacity")), ((V)(H400(Min(1D, (ToNum(o_5091) / 0.8))))));
}
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(I_5001, "faceW", ref _ic5014[2516]))) {
InvokeC((GetC(GetC(I_5001, "E", ref _ic5014[2529]), "eyes", ref _ic5014[2530]) is var _t5111 && Truthy(_t5111) ? _t5111 : Arr()), "forEach", ref _mc5078[611], Fn((V _arrowThis5102, int _argc5095, V o_5101, V _a5098, V _a5099, V _a5100, V[] _rest5096) => {
MC[] _mc5108 = _mc;
IC[] _ic5107 = _ic;
V ed_5103 = default;
V sw_5104 = default;
double w_5105 = 0;
V op_5106 = default;
if (!(Truthy(GetC(o_5101, "ring", ref _ic5107[2517])))) {
return default;
}
ed_5103 = (InvokeC(GetC(o_5101, "e", ref _ic5107[2518]), "getAttribute", ref _mc5108[605], ((V)("d"))) is var _t5109 && Truthy(_t5109) ? _t5109 : ((V)("")));
sw_5104 = (((V)(ToNum(InvokeC(GetC(o_5101, "e", ref _ic5107[2519]), "getAttribute", ref _mc5108[606], ((V)("stroke-width")))))) is var _t5110 && Truthy(_t5110) ? _t5110 : ((V)(0D)));
w_5105 = H400(ToNum(Add(sw_5104, ((V)((ToNum(GetC(I_5001, "faceW", ref _ic5107[2520])) * 1.7))))));
op_5106 = InvokeC(GetC(o_5101, "e", ref _ic5107[2521]), "getAttribute", ref _mc5108[607], ((V)("opacity")));
if (!SEq(GetC(o_5101, "ringD", ref _ic5107[2522]), ed_5103)) {
SetC(o_5101, "ringD", ed_5103, ref _ic5107[2523]);
InvokeC(GetC(o_5101, "ring", ref _ic5107[2524]), "setAttribute", ref _mc5108[608], ((V)("d")), ed_5103);
}
if (!SEqN(GetC(o_5101, "ringW", ref _ic5107[2525]), w_5105)) {
SetC(o_5101, "ringW", ((V)(w_5105)), ref _ic5107[2526]);
InvokeC(GetC(o_5101, "ring", ref _ic5107[2527]), "setAttribute", ref _mc5108[609], ((V)("stroke-width")), ((V)(w_5105)));
}
if (!op_5106.IsNullish) {
InvokeC(GetC(o_5101, "ring", ref _ic5107[2528]), "setAttribute", ref _mc5108[610], ((V)("opacity")), op_5106);
}
return default;
}, 1, "", true));
}
len_5012 = (ToNum((GetC(L_5007, "castLen", ref _ic5014[2531]) is var _t5112 && Truthy(_t5112) ? _t5112 : ((V)(16D)))) * (1D - Min(1D, (ToNum(gl_5005) / 60D))));
off_5013 = ((ToNum(dx_5010) * len_5012) * 0.55);
Call(S_5008, V.Undef, GetC(T_5006, "cast", ref _ic5014[2532]), ((V)("cx")), Add(cx_5009, ((V)(off_5013))));
Call(S_5008, V.Undef, GetC(T_5006, "cast", ref _ic5014[2533]), ((V)("cy")), Add(Add(G_5003, ((V)(0.8))), ((V)((System.Math.Abs(ToNum(dy_5011)) * 0.6)))));
Call(S_5008, V.Undef, GetC(T_5006, "cast", ref _ic5014[2534]), ((V)("rx")), ((V)(((27D * (1D + (ToNum(sq_5004) * 0.45))) + (System.Math.Abs(off_5013) * 0.8)))));
Call(S_5008, V.Undef, GetC(T_5006, "cast", ref _ic5014[2535]), ((V)("ry")), ((V)((6.2 * (1D - (ToNum(gl_5005) / 90D))))));
InvokeC(GetC(T_5006, "cast", ref _ic5014[2537]), "setAttribute", ref _mc5078[612], ((V)("opacity")), ((V)(H400((ToNum((GetC(L_5007, "cast", ref _ic5014[2536]) is var _t5113 && Truthy(_t5113) ? _t5113 : ((V)(0D)))) * Max(0D, (1D - (ToNum(gl_5005) / 45D))))))));
return default;
}, 5, "litTick", false);
mount_98 = Fn((V _self5114, int _argc5115, V host_5121, V key_5122, V opts_5123, V _a5120, V[] _rest5116) => {
MC[] _mc5138 = _mc;
IC[] _ic5133 = _ic;
V ak0_5124 = default;
V D_5125 = default;
V u_5126 = default;
V now_5127 = default;
V I_5128 = default;
V wrap_5129 = default;
V svg_5130 = default;
V loc_5131 = default;
V up_5132 = default;
if (_self5114.IsNullish) _self5114 = GlobalV;
ak0_5124 = key_5122;
key_5122 = ((GetC(GV("window", ref _ic5133[2538]), "SQ_ALIAS", ref _ic5133[2539]) is var _t5134 && !Truthy(_t5134) ? _t5134 : GetK(GetC(GV("window", ref _ic5133[2540]), "SQ_ALIAS", ref _ic5133[2541]), key_5122)) is var _t5135 && Truthy(_t5135) ? _t5135 : key_5122);
opts_5123 = (opts_5123 is var _t5136 && Truthy(_t5136) ? _t5136 : NewObj(0).V);
D_5125 = (GetK(DEFS_37, key_5122) is var _t5137 && Truthy(_t5137) ? _t5137 : GetC(DEFS_37, "mittens", ref _ic5133[2542]));
u_5126 = ((V)(JsStrBuf.Begin().S("rv").N(++UID_71).End()));
now_5127 = InvokeC(GV("performance", ref _ic5133[2543]), "now", ref _mc5138[613]);
I_5128 = NewObj(33).Put("D", D_5125).Put("lookM", (!GetC(opts_5123, "look", ref _ic5133[2545]).IsNullish ? ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(GetC(opts_5123, "look", ref _ic5133[2544]))) | ToInt32(0D))))))) : V.Null)).Put("onState", GetC(opts_5123, "onState", ref _ic5133[2546])).Put("cur", Lit(ref _sh[57], _ln[57], ((V)("idle")), now_5127)).Put("prev", V.Null).Put("shots", Arr()).Put("press", (false ? V.True : V.False)).Put("spinOff", ((V)(0D))).Put("ptr", V.Null).Put("gl", Arr(((V)(0D)), ((V)(0D)))).Put("glAt", Add(now_5127, ((V)(1200D)))).Put("blinkT", ((V)((-1000000000D)))).Put("blinkAt", Add(now_5127, ((V)(1500D)))).Put("dbl", (false ? V.True : V.False)).Put("hs", ((V)(0D))).Put("lastSpin", V.Null).Put("queue", Arr()).Put("ctr", NewObj(0).V).Put("ctT", NewObj(0).V).Put("emL", NewObj(0).V).Put("parts", Arr()).Put("fidgets", (!SEq(GetC(opts_5123, "fidgets", ref _ic5133[2547]), (false ? V.True : V.False)) ? V.True : V.False)).Put("ak", ak0_5124).Put("flw", New(Fol_20, ((V)(1D)), ((V)(8D)))).Put("fex", New(Fol_20, ((V)(0D)), ((V)(22D)))).Put("fey", New(Fol_20, ((V)(0D)), ((V)(22D)))).Put("fhx", New(Fol_20, ((V)(0D)), ((V)(6.5)))).Put("fhy", New(Fol_20, ((V)(0D)), ((V)(6.5)))).Put("fp", New(Fol_20, ((V)(0D)), ((V)(14D)))).Put("fs", New(Fol_20, ((V)(0D)), ((V)(18D)), ((V)(0.55)))).Put("fx", New(Fol_20, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fl", New(Fol_20, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fsp", New(Fol_20, ((V)(0D)), ((V)(7D)), ((V)(0.7)))).V;
wrap_5129 = InvokeC(GV("document", ref _ic5133[2548]), "createElement", ref _mc5138[614], ((V)("div")));
SetC(GetC(wrap_5129, "style", ref _ic5133[2549]), "cssText", ((V)("position:relative;width:100%;height:100%;touch-action:none;cursor:pointer;user-select:none;-webkit-user-select:none;will-change:opacity;")), ref _ic5133[2550]);
SetC(host_5121, "innerHTML", ((V)("")), ref _ic5133[2551]);
InvokeC(host_5121, "appendChild", ref _mc5138[615], wrap_5129);
svg_5130 = Call(mk_35, V.Undef, ((V)("svg")), Lit(ref _sh[58], _ln[58], ((V)("0 0 100 100")), ((V)("100%")), ((V)("100%"))));
SetC(GetC(svg_5130, "style", ref _ic5133[2552]), "cssText", ((V)("position:absolute;inset:0;overflow:visible;pointer-events:none;")), ref _ic5133[2553]);
InvokeC(wrap_5129, "appendChild", ref _mc5138[616], svg_5130);
if (Truthy(((!(Truthy(GetK(DEFS_37, key_5122))) ? V.True : V.False) is var _t5139 && !Truthy(_t5139) ? _t5139 : GetC(GV("window", ref _ic5133[2554]), "RiveGeneric", ref _ic5133[2555])))) {
SetC(I_5128, "generic", (true ? V.True : V.False), ref _ic5133[2556]);
SetC(I_5128, "key", key_5122, ref _ic5133[2557]);
SetC(I_5128, "u", u_5126, ref _ic5133[2558]);
InvokeC(GetC(GV("window", ref _ic5133[2559]), "RiveGeneric", ref _ic5133[2560]), "build", ref _mc5138[617], I_5128, svg_5130, key_5122, Lit(ref _sh[59], _ln[59], mk_35, ellS_22, ellS1_24, ellAx1_33, toD_27, parsePath_21, ellAx_32, smoothD_28, SM_16, clamp_13, lerp_15, r2_14, ((V)(D2R_11)), ((V)(TAU_12)), Fol_20, earSec_34, flat_29, hull_30, closedD_31));
} else {
V g_5140 = default;
V FUR_5141 = default;
V CF_5142 = default;
V pg_5143 = default;
V E_5144 = default;
V face_5145 = default;
V wg_5146 = default;
V t0_5147 = default;
V t1_5148 = default;
V t2_5149 = default;
V t3_5150 = default;
V cub_5151 = default;
SetC(I_5128, "key", key_5122, ref _ic5133[2561]);
g_5140 = GetC(GetC(D_5125, "c", ref _ic5133[2562]), "g", ref _ic5133[2563]);
SetC(Call(mk_35, V.Undef, ((V)("defs")), NewObj(0).V, svg_5130), "innerHTML", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"g").V(u_5126).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(g_5140, 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(g_5140, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(g_5140, 2)).S("\"/></radialGradient>").S((Truthy(GetC(GetC(D_5125, "c", ref _ic5133[2570]), "ge", ref _ic5133[2571])) ? JsStrBuf.Begin().S("<radialGradient id=\"ge").V(u_5126).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(GetC(GetC(D_5125, "c", ref _ic5133[2564]), "ge", ref _ic5133[2565]), 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(GetC(GetC(D_5125, "c", ref _ic5133[2566]), "ge", ref _ic5133[2567]), 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(GetC(GetC(D_5125, "c", ref _ic5133[2568]), "ge", ref _ic5133[2569]), 2)).S("\"/></radialGradient>").End() : "")).S("<radialGradient id=\"ey").V(u_5126).S("\" cx=\"35%\" cy=\"30%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#6b5470\"/><stop offset=\"1\" stop-color=\"#2a1a30\"/></radialGradient>").S("<filter id=\"ft").V(u_5126).S("\" x=\"-15%\" y=\"-15%\" width=\"130%\" height=\"130%\">").V(Call(fabricFx_9, V.Undef)).S("<feComposite in2=\"SourceGraphic\" operator=\"in\"/><feBlend in=\"SourceGraphic\" mode=\"multiply\"/></filter>").S("<clipPath id=\"fc").V(u_5126).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5138[618], Fn((V _arrowThis5159, int _argc5152, V i_5158, V _a5155, V _a5156, V _a5157, V[] _rest5153) => {
return ((V)(JsStrBuf.Begin().S("<clipPath id=\"fk").V(i_5158).V(u_5126).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ek").V(i_5158).V(u_5126).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End()));
}, 1, "", true)), "join", ref _mc5138[619], ((V)("")))).S("<clipPath id=\"ec0").V(u_5126).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ec1").V(u_5126).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())), ref _ic5133[2572]);
if (Truthy(((SEqS(key_5122, "mittens") ? V.True : V.False) is var _t5160 && !Truthy(_t5160) ? _t5160 : GetC(D_5125, "arms", ref _ic5133[2573])))) {
SetC(I_5128, "hkx", ((V)((System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_5125, "arms", ref _ic5133[2574]), 0), "e", ref _ic5133[2575]), 0)))) / 18D))), ref _ic5133[2576]);
}
if (Truthy((((((!SEqS(key_5122, "mittens") && !(Truthy(GetC(D_5125, "mittensFrame", ref _ic5133[2577])))) ? V.True : V.False) is var _t5161 && !Truthy(_t5161) ? _t5161 : GetC(D_5125, "mouth", ref _ic5133[2578])) is var _t5162 && !Truthy(_t5162) ? _t5162 : GetC(D_5125, "eyes", ref _ic5133[2579])) is var _t5163 && !Truthy(_t5163) ? _t5163 : GetC(D_5125, "arms", ref _ic5133[2580])))) {
double pawY_5164 = 0;
V pawX_5165 = default;
V MY_5166 = default;
V CY_5167 = default;
V pl_5168 = default;
double kx_5169 = 0;
double mxk_5170 = 0;
pawY_5164 = (ToNum(Add(GetI(GetC(GetI(GetC(D_5125, "arms", ref _ic5133[2581]), 0), "e", ref _ic5133[2582]), 1), GetI(GetC(GetI(GetC(D_5125, "arms", ref _ic5133[2583]), 1), "e", ref _ic5133[2584]), 1))) / 2D);
pawX_5165 = GetI(GetC(GetI(GetC(D_5125, "arms", ref _ic5133[2585]), 0), "e", ref _ic5133[2586]), 0);
MY_5166 = Arr(((V)(17D)), ((V)(47D)), ((V)(58D)), ((V)(76D)), ((V)(95.5)));
CY_5167 = InvokeC(Arr(GetC(D_5125, "top", ref _ic5133[2587]), GetI(GetI(GetC(D_5125, "eyes", ref _ic5133[2588]), 0), 1), GetI(GetC(D_5125, "mouth", ref _ic5133[2589]), 1), ((V)(pawY_5164)), GetC(D_5125, "G", ref _ic5133[2590])), "map", ref _mc5138[620], Fn((V _arrowThis5180, int _argc5171, V v_5177, V i_5178, V a2_5179, V _a5176, V[] _rest5172) => {
return (Truthy((i_5178 is var _t5181 && !Truthy(_t5181) ? _t5181 : (Le(v_5177, GetIdx(a2_5179, (ToNum(i_5178) - 1D))) ? V.True : V.False))) ? Add(GetIdx(a2_5179, (ToNum(i_5178) - 1D)), ((V)(1D))) : v_5177);
}, 3, "", true));
pl_5168 = Fn((V _arrowThis5191, int _argc5182, V A_5188, V B_5189, V v_5190, V _a5187, V[] _rest5183) => {
{
double i_5192 = 0;
i_5192 = 1D;
while (true) {
if (!(Lt(((V)(i_5192)), GetLen(A_5188)))) break;
if ((Le(v_5190, GetIdx(A_5188, i_5192)) || (i_5192 == (ToNum(GetLen(A_5188)) - 1D)))) {
return Add(GetIdx(B_5189, (i_5192 - 1D)), ((V)((((ToNum(v_5190) - ToNum(GetIdx(A_5188, (i_5192 - 1D)))) * (ToNum(GetIdx(B_5189, i_5192)) - ToNum(GetIdx(B_5189, (i_5192 - 1D))))) / (ToNum(GetIdx(A_5188, i_5192)) - ToNum(GetIdx(A_5188, (i_5192 - 1D))))))));
}
i_5192++;
}
}
return default;
}, 3, "", true);
kx_5169 = Max(0.5, (System.Math.Abs((50D - ToNum(pawX_5165))) / 18D));
mxk_5170 = ((System.Math.Abs((50D - ToNum(GetI(GetC(D_5125, "mouth", ref _ic5133[2591]), 0)))) < 1D) ? 1D : 1D);
SetC(I_5128, "mapHand", FnTup((V _arrowThis5202, int _argc5194, V inX_5200, V hy_5201, V _a5198, V _a5199, V[] _rest5195) => {
return new Tup(((V)((ToNum(inX_5200) * kx_5169))), ((V)((ToNum(Call(pl_5168, V.Undef, MY_5166, CY_5167, Add(((V)(76D)), hy_5201))) - pawY_5164))));
}, 2, "", true), ref _ic5133[2592]);
SetC(I_5128, "foodK", ((V)(Max(0.05, Min(1.5, ((pawY_5164 - ToNum(GetI(GetC(D_5125, "mouth", ref _ic5133[2593]), 1))) / 18D))))), ref _ic5133[2594]);
SetC(I_5128, "toM", FnTup((V _arrowThis5211, int _argc5203, V x_5209, V y_5210, V _a5207, V _a5208, V[] _rest5204) => {
IC[] _ic5212 = _ic;
return new Tup(((V)((50D + (((ToNum(x_5209) - ToNum(GetI(GetC(D_5125, "head", ref _ic5212[2595]), 0))) / ToNum(GetI(GetC(D_5125, "head", ref _ic5212[2596]), 2))) * 29D)))), Call(pl_5168, V.Undef, CY_5167, MY_5166, y_5210));
}, 2, "", true), ref _ic5133[2597]);
SetC(I_5128, "fromM", FnTup((V _arrowThis5221, int _argc5213, V x_5219, V y_5220, V _a5217, V _a5218, V[] _rest5214) => {
IC[] _ic5222 = _ic;
return new Tup(Add(GetI(GetC(D_5125, "head", ref _ic5222[2598]), 0), ((V)((((ToNum(x_5219) - 50D) / 29D) * ToNum(GetI(GetC(D_5125, "head", ref _ic5222[2599]), 2)))))), Call(pl_5168, V.Undef, MY_5166, CY_5167, y_5220));
}, 2, "", true), ref _ic5133[2600]);
}
FUR_5141 = ((V)(JsStrBuf.Begin().S("url(#g").V(u_5126).S(")").End()));
CF_5142 = Fn((V _arrowThis5230, int _argc5223, V f_5229, V _a5226, V _a5227, V _a5228, V[] _rest5224) => {
MC[] _mc5231 = _mc;
return (Truthy(f_5229) ? InvokeC(((V)(ToStrS(f_5229))), "replace", ref _mc5231[621], NewRegExp(RX7, "url\\(#([^)]+)\\)", ""), ((V)(JsStrBuf.Begin().S("url(#$1").V(u_5126).S(")").End()))) : FUR_5141);
}, 1, "", true);
InvokeC(InvokeC(svg_5130, "querySelector", ref _mc5138[622], ((V)("defs"))), "insertAdjacentHTML", ref _mc5138[623], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"phz").V(u_5126).S("\"><stop offset=\"0\" stop-color=\"#cbcac7\" stop-opacity=\"0.85\"/><stop offset=\"0.5\" stop-color=\"#d3d2cf\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#d9d8d5\" stop-opacity=\"0\"/></radialGradient>").End())));
if (Truthy(GetC(D_5125, "grads", ref _ic5133[2601]))) {
InvokeC(InvokeC(svg_5130, "querySelector", ref _mc5138[628], ((V)("defs"))), "insertAdjacentHTML", ref _mc5138[629], ((V)("beforeend")), InvokeC(InvokeC(Object_keys(GetC(D_5125, "grads", ref _ic5133[2603])), "map", ref _mc5138[626], Fn((V _arrowThis5239, int _argc5232, V id_5238, V _a5235, V _a5236, V _a5237, V[] _rest5233) => {
MC[] _mc5253 = _mc;
IC[] _ic5252 = _ic;
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_5238).V(u_5126).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\">").V(InvokeC(InvokeC(GetK(GetC(D_5125, "grads", ref _ic5252[2602]), id_5238), "map", ref _mc5253[624], Fn((V _arrowThis5251, int _argc5240, V _a5242, V _a5243, V _a5244, V _a5245, V[] _rest5241) => {
V o_5248 = default;
V c_5250 = default;
{ V _t5246 = ListOf(_a5242);
{ V _t5247 = GetIdx(_t5246, 0D);
o_5248 = _t5247; }
{ V _t5249 = GetIdx(_t5246, 1D);
c_5250 = _t5249; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5248).S("\" stop-color=\"").V(c_5250).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5253[625], ((V)("")))).S("</radialGradient>").End()));
}, 1, "", true)), "join", ref _mc5138[627], ((V)(""))));
}
if (Truthy((GetC(D_5125, "mane", ref _ic5133[2604]) is var _t5254 && !Truthy(_t5254) ? _t5254 : GetC(GetC(D_5125, "mane", ref _ic5133[2605]), "hog", ref _ic5133[2606])))) {
V gs_5255 = default;
gs_5255 = ((GetC(D_5125, "grads", ref _ic5133[2607]) is var _t5257 && !Truthy(_t5257) ? _t5257 : GetK(GetC(D_5125, "grads", ref _ic5133[2608]), GetI((InvokeC(((V)(ToStrS(GetC(GetC(D_5125, "mane", ref _ic5133[2609]), "fill", ref _ic5133[2610])))), "match", ref _mc5138[630], NewRegExp(RX7, "url\\(#([^)]+)\\)", "")) is var _t5256 && Truthy(_t5256) ? _t5256 : Arr()), 1))) is var _t5258 && Truthy(_t5258) ? _t5258 : Arr(Arr(((V)("0")), ((V)("#a8794e"))), Arr(((V)("1")), ((V)("#5a3a22")))));
InvokeC(InvokeC(svg_5130, "querySelector", ref _mc5138[633], ((V)("defs"))), "insertAdjacentHTML", ref _mc5138[634], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"hg").V(u_5126).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"40\" cy=\"38\" r=\"58\">").V(InvokeC(InvokeC(gs_5255, "map", ref _mc5138[631], Fn((V _arrowThis5270, int _argc5259, V _a5261, V _a5262, V _a5263, V _a5264, V[] _rest5260) => {
V o_5267 = default;
V c_5269 = default;
{ V _t5265 = ListOf(_a5261);
{ V _t5266 = GetIdx(_t5265, 0D);
o_5267 = _t5266; }
{ V _t5268 = GetIdx(_t5265, 1D);
c_5269 = _t5268; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5267).S("\" stop-color=\"").V(c_5269).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5138[632], ((V)("")))).S("</radialGradient>").End())));
}
SetC(I_5128, "shadow", Call(mk_35, V.Undef, ((V)("ellipse")), Lit(ref _sh[60], _ln[60], ((V)("#6a1b9a")), ((V)(0.2))), svg_5130), ref _ic5133[2611]);
SetC(I_5128, "root", Call(mk_35, V.Undef, ((V)("g")), Lit(ref _sh[61], _ln[61], ((V)(JsStrBuf.Begin().S("url(#ft").V(u_5126).S(")").End()))), svg_5130), ref _ic5133[2612]);
SetC(I_5128, "pg", NewObj(0).V, ref _ic5133[2613]);
SetC(I_5128, "u", u_5126, ref _ic5133[2614]);
InvokeC(Arr(((V)("mane")), ((V)("tail")), ((V)("footL")), ((V)("footR")), ((V)("body")), ((V)("coatB")), ((V)("earL")), ((V)("earR")), ((V)("head")), ((V)("maneF")), ((V)("collar")), ((V)("pup")), ((V)("prop")), ((V)("armL")), ((V)("armR"))), "forEach", ref _mc5138[635], Fn((V _arrowThis5278, int _argc5271, V k_5277, V _a5274, V _a5275, V _a5276, V[] _rest5272) => {
IC[] _ic5279 = _ic;
return SetK(GetC(I_5128, "pg", ref _ic5279[2616]), k_5277, Call(mk_35, V.Undef, ((V)("g")), NewObj(0).V, GetC(I_5128, "root", ref _ic5279[2615])));
}, 1, "", true));
pg_5143 = GetC(I_5128, "pg", ref _ic5133[2617]);
E_5144 = SetC(I_5128, "E", NewObj(0).V, ref _ic5133[2618]);
if (Truthy((GetC(D_5125, "collar", ref _ic5133[2619]) is var _t5280 && !Truthy(_t5280) ? _t5280 : GetC(GetC(D_5125, "collar", ref _ic5133[2620]), "ring", ref _ic5133[2621])))) {
V g_5281 = default;
V Q0_5282 = default;
V gb_5283 = default;
g_5281 = GetC(pg_5143, "collar", ref _ic5133[2622]);
InvokeC(InvokeC(svg_5130, "querySelector", ref _mc5138[636], ((V)("defs"))), "insertAdjacentHTML", ref _mc5138[637], ((V)("beforeend")), ((V)(JsStrBuf.Begin().V(Call(Fn((V _arrowThis5293, int _argc5286, V M_5292, V _a5289, V _a5290, V _a5291, V[] _rest5287) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tg").V(u_5126).S("\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(M_5292, 0)).S("\"/><stop offset=\"0.45\" stop-color=\"").V(GetI(M_5292, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(M_5292, 2)).S("\"/></radialGradient>").End()));
}, 1, "", true), V.Undef, ((GetC(D_5125, "tag", ref _ic5133[2623]) is var _t5284 && !Truthy(_t5284) ? _t5284 : GetC(GetC(D_5125, "tag", ref _ic5133[2624]), "metal", ref _ic5133[2625])) is var _t5285 && Truthy(_t5285) ? _t5285 : Arr(((V)("#fff7c4")), ((V)("#ffd84a")), ((V)("#c9921c")))))).S("<linearGradient id=\"bg").V(u_5126).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0a8\"/><stop offset=\"1\" stop-color=\"#c9921c\"/></linearGradient>").S("<filter id=\"csb").V(u_5126).S("\" x=\"-20%\" y=\"-50%\" width=\"140%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.7\"/></filter>").End())));
SetC(E_5144, "cr", Lit(ref _sh[75], _ln[75], Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[62], _ln[62], ((V)("none")), ((V)("#6a3d14")), ((V)(1.7)), ((V)(0.22)), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#csb").V(u_5126).S(")").End()))), g_5281), Array_from(Lit(ref _sh[63], _ln[63], ((V)(48D))), Fn((V _arrowThis5300, int _argc5294, V _a5296, V _a5297, V _a5298, V _a5299, V[] _rest5295) => {
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[64], _ln[64], ((V)(0.3)), ((V)("round"))), g_5281);
}, 0, "", true)), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[65], _ln[65], ((V)("none")), GetC(GetC(GetC(D_5125, "collar", ref _ic5133[2626]), "ring", ref _ic5133[2627]), "light", ref _ic5133[2628]), ((V)(0.6)), ((V)("round")), ((V)(0.85))), g_5281), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[66], _ln[66], ((V)("none")), GetC(GetC(GetC(D_5125, "collar", ref _ic5133[2629]), "ring", ref _ic5133[2630]), "dark", ref _ic5133[2631]), ((V)(0.55)), ((V)("round")), ((V)(0.7))), g_5281), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[67], _ln[67], ((V)("none")), (GetC(GetC(GetC(D_5125, "collar", ref _ic5133[2632]), "ring", ref _ic5133[2633]), "stitch", ref _ic5133[2634]) is var _t5301 && Truthy(_t5301) ? _t5301 : ((V)("#ffd6df"))), ((V)(0.32)), ((V)("0.9 0.75")), ((V)("round")), ((V)(0.8))), g_5281), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[68], _ln[68], ((V)(JsStrBuf.Begin().S("url(#bg").V(u_5126).S(")").End())), ((V)("#a8761a")), ((V)(0.35))), g_5281), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[69], _ln[69], GetC(GetC(GetC(D_5125, "collar", ref _ic5133[2635]), "ring", ref _ic5133[2636]), "dark", ref _ic5133[2637])), g_5281), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[70], _ln[70], ((V)("none")), ((V)("#c9921c")), ((V)(0.6)), ((V)("round"))), g_5281), Call(mk_35, V.Undef, ((V)("ellipse")), Lit(ref _sh[71], _ln[71], ((V)("none")), (((GetC(D_5125, "tag", ref _ic5133[2638]) is var _t5302 && !Truthy(_t5302) ? _t5302 : GetC(GetC(D_5125, "tag", ref _ic5133[2639]), "metal", ref _ic5133[2640])) is var _t5303 && !Truthy(_t5303) ? _t5303 : GetI(GetC(GetC(D_5125, "tag", ref _ic5133[2641]), "metal", ref _ic5133[2642]), 3)) is var _t5304 && Truthy(_t5304) ? _t5304 : ((V)("#c9921c"))), ((V)(0.55))), g_5281), Call(mk_35, V.Undef, ((V)("ellipse")), Lit(ref _sh[72], _ln[72], ((V)(JsStrBuf.Begin().S("url(#tg").V(u_5126).S(")").End())), (((GetC(D_5125, "tag", ref _ic5133[2643]) is var _t5305 && !Truthy(_t5305) ? _t5305 : GetC(GetC(D_5125, "tag", ref _ic5133[2644]), "metal", ref _ic5133[2645])) is var _t5306 && !Truthy(_t5306) ? _t5306 : GetI(GetC(GetC(D_5125, "tag", ref _ic5133[2646]), "metal", ref _ic5133[2647]), 3)) is var _t5307 && Truthy(_t5307) ? _t5307 : ((V)("#b07d14"))), ((V)(0.45))), g_5281), Call(mk_35, V.Undef, ((V)("ellipse")), Lit(ref _sh[73], _ln[73], ((V)("none")), (((GetC(D_5125, "tag", ref _ic5133[2648]) is var _t5308 && !Truthy(_t5308) ? _t5308 : GetC(GetC(D_5125, "tag", ref _ic5133[2649]), "metal", ref _ic5133[2650])) is var _t5309 && !Truthy(_t5309) ? _t5309 : GetI(GetC(GetC(D_5125, "tag", ref _ic5133[2651]), "metal", ref _ic5133[2652]), 2)) is var _t5310 && Truthy(_t5310) ? _t5310 : ((V)("#e8b52c"))), ((V)(0.35))), g_5281), Call(mk_35, V.Undef, ((V)("ellipse")), Lit(ref _sh[74], _ln[74], ((V)("#ffffff")), ((V)(0.75))), g_5281)), ref _ic5133[2653]);
InvokeC(InvokeC(svg_5130, "querySelector", ref _mc5138[638], ((V)("defs"))), "insertAdjacentHTML", ref _mc5138[639], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"cm").V(u_5126).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"#fff\"/><path fill=\"#fff\"/></mask>").End())));
Q0_5282 = GetC(E_5144, "cr", ref _ic5133[2654]);
gb_5283 = Call(mk_35, V.Undef, ((V)("g")), Lit(ref _sh[76], _ln[76], ((V)(JsStrBuf.Begin().S("url(#cm").V(u_5126).S(")").End()))), g_5281);
InvokeC(g_5281, "insertBefore", ref _mc5138[640], gb_5283, GetC(g_5281, "firstChild", ref _ic5133[2655]));
InvokeC(InvokeC(Arr(GetC(Q0_5282, "sh", ref _ic5133[2663])), "concat", ref _mc5138[642], GetC(Q0_5282, "segs", ref _ic5133[2656]), Arr(GetC(Q0_5282, "hl", ref _ic5133[2657]), GetC(Q0_5282, "lo", ref _ic5133[2658]), GetC(Q0_5282, "st", ref _ic5133[2659]), GetC(Q0_5282, "bk", ref _ic5133[2660]), GetC(Q0_5282, "bki", ref _ic5133[2661]), GetC(Q0_5282, "bkp", ref _ic5133[2662]))), "forEach", ref _mc5138[643], Fn((V _arrowThis5318, int _argc5311, V e_5317, V _a5314, V _a5315, V _a5316, V[] _rest5312) => {
MC[] _mc5319 = _mc;
return InvokeC(gb_5283, "appendChild", ref _mc5319[641], e_5317);
}, 1, "", true));
SetC(Q0_5282, "mk", new ArrBuilder().Spread(InvokeC(svg_5130, "querySelectorAll", ref _mc5138[644], ((V)(JsStrBuf.Begin().S("#cm").V(u_5126).S(" path").End())))).V, ref _ic5133[2664]);
} else {
if (Truthy(GetC(D_5125, "collar", ref _ic5133[2665]))) {
SetC(E_5144, "collar", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[77], _ln[77], GetC(GetC(D_5125, "collar", ref _ic5133[2666]), "fill", ref _ic5133[2667])), GetC(pg_5143, "collar", ref _ic5133[2668])), ref _ic5133[2669]);
SetC(E_5144, "tag", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[78], _ln[78], GetC(GetC(D_5125, "tag", ref _ic5133[2670]), "fill", ref _ic5133[2671]), ((V)("#ffffff")), ((V)(0.8))), GetC(pg_5143, "collar", ref _ic5133[2672])), ref _ic5133[2673]);
}
}
if (Truthy(GetC(D_5125, "tail3", ref _ic5133[2674]))) {
InvokeC(InvokeC(svg_5130, "querySelector", ref _mc5138[645], ((V)("defs"))), "insertAdjacentHTML", ref _mc5138[646], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tb").V(u_5126).S("\"><stop offset=\"0\" stop-color=\"").V((GetC(GetC(D_5125, "c", ref _ic5133[2675]), "tailB", ref _ic5133[2676]) is var _t5320 && Truthy(_t5320) ? _t5320 : ((V)("#eba264")))).S("\"/><stop offset=\"0.55\" stop-color=\"").V((GetC(GetC(D_5125, "c", ref _ic5133[2677]), "tailB", ref _ic5133[2678]) is var _t5321 && Truthy(_t5321) ? _t5321 : ((V)("#eba264")))).S("\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"").V((GetC(GetC(D_5125, "c", ref _ic5133[2679]), "tailB", ref _ic5133[2680]) is var _t5322 && Truthy(_t5322) ? _t5322 : ((V)("#eba264")))).S("\" stop-opacity=\"0\"/></radialGradient>").End())));
SetC(E_5144, "tailT", InvokeC(Arr(((V)(1.55)), ((V)(1.25))), "map", ref _mc5138[647], Fn((V _arrowThis5329, int _argc5323, V _a5325, V _a5326, V _a5327, V _a5328, V[] _rest5324) => {
IC[] _ic5330 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[79], _ln[79], ((V)("none")), GetC(GetC(D_5125, "c", ref _ic5330[2681]), "tail", ref _ic5330[2682]), ((V)("round")), ((V)("round"))), GetC(pg_5143, "tail", ref _ic5330[2683]));
}, 0, "", true)), ref _ic5133[2684]);
if (Truthy(GetC(D_5125, "tailTaper", ref _ic5133[2685]))) {
SetC(E_5144, "tailF", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[80], _ln[80], GetC(GetC(D_5125, "c", ref _ic5133[2686]), "tail", ref _ic5133[2687])), GetC(pg_5143, "tail", ref _ic5133[2688])), ref _ic5133[2689]);
InvokeC(InvokeC(svg_5130, "querySelector", ref _mc5138[648], ((V)("defs"))), "insertAdjacentHTML", ref _mc5138[649], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<filter id=\"tsb").V(u_5126).S("\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.9\"/></filter>").End())));
SetC(E_5144, "tailS", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[81], _ln[81], (GetC(D_5125, "tailShade", ref _ic5133[2690]) is var _t5331 && Truthy(_t5331) ? _t5331 : ((V)("#c9873f"))), ((V)(0.38)), ((V)(JsStrBuf.Begin().S("url(#tsb").V(u_5126).S(")").End())), ((V)(JsStrBuf.Begin().S("url(#tsc").V(u_5126).S(")").End()))), GetC(pg_5143, "tail", ref _ic5133[2691])), ref _ic5133[2692]);
InvokeC(InvokeC(svg_5130, "querySelector", ref _mc5138[650], ((V)("defs"))), "insertAdjacentHTML", ref _mc5138[651], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"tsc").V(u_5126).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
SetC(E_5144, "tailSC", InvokeC(svg_5130, "querySelector", ref _mc5138[652], ((V)(JsStrBuf.Begin().S("#tsc").V(u_5126).S(" path").End()))), ref _ic5133[2693]);
}
}
SetC(E_5144, "tail", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[82], _ln[82], ((V)("none")), GetC(GetC(D_5125, "c", ref _ic5133[2694]), "tail", ref _ic5133[2695]), ((V)(7D)), ((V)("round")), ((V)("round"))), GetC(pg_5143, "tail", ref _ic5133[2696])), ref _ic5133[2697]);
SetC(E_5144, "tailH", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], ((V)("none")), (GetC(GetC(D_5125, "c", ref _ic5133[2698]), "tailHL", ref _ic5133[2699]) is var _t5332 && Truthy(_t5332) ? _t5332 : ((V)("#ffd2a3"))), ((V)(2D)), ((V)("round")), ((V)(0.55))), GetC(pg_5143, "tail", ref _ic5133[2700])), ref _ic5133[2701]);
if (Truthy(GetC(D_5125, "tail3", ref _ic5133[2702]))) {
SetC(E_5144, "tailB", Call(mk_35, V.Undef, ((V)("ellipse")), Lit(ref _sh[84], _ln[84], ((V)(JsStrBuf.Begin().S("url(#tb").V(u_5126).S(")").End()))), GetC(pg_5143, "tail", ref _ic5133[2703])), ref _ic5133[2704]);
}
SetC(E_5144, "feet", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5138[654], Fn((V _arrowThis5340, int _argc5333, V i_5339, V _a5336, V _a5337, V _a5338, V[] _rest5334) => {
MC[] _mc5346 = _mc;
IC[] _ic5343 = _ic;
V p_5341 = default;
V lg_5342 = default;
p_5341 = GetK(pg_5143, ((V)((Truthy(i_5339) ? "footR" : "footL"))));
lg_5342 = (Truthy((GetC(D_5125, "web", ref _ic5343[2710]) is var _t5345 && !Truthy(_t5345) ? _t5345 : GetC(GetC(D_5125, "web", ref _ic5343[2711]), "leg", ref _ic5343[2712]))) ? Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[85], _ln[85], ((V)("none")), Call(CF_5142, V.Undef, (GetC(GetC(GetC(D_5125, "web", ref _ic5343[2705]), "leg", ref _ic5343[2706]), "fill", ref _ic5343[2707]) is var _t5344 && Truthy(_t5344) ? _t5344 : GetC(GetC(D_5125, "c", ref _ic5343[2708]), "foot", ref _ic5343[2709]))), ((V)("round"))), p_5341) : V.Null);
return Lit(ref _sh[88], _ln[88], lg_5342, Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[86], _ln[86], Call(CF_5142, V.Undef, GetC(GetC(D_5125, "c", ref _ic5343[2713]), "foot", ref _ic5343[2714]))), p_5341), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[87], _ln[87], GetC(GetC(D_5125, "c", ref _ic5343[2715]), "pad", ref _ic5343[2716]), ((V)(0.9)), ((V)(JsStrBuf.Begin().S("url(#fk").V(i_5339).V(u_5126).S(")").End()))), p_5341), InvokeC(svg_5130, "querySelector", ref _mc5346[653], ((V)(JsStrBuf.Begin().S("#fk").V(i_5339).V(u_5126).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5133[2717]);
if (Truthy(GetC(D_5125, "mane", ref _ic5133[2718]))) {
V ma_5347 = default;
ma_5347 = Lit(ref _sh[89], _ln[89], Call(CF_5142, V.Undef, GetC(GetC(D_5125, "mane", ref _ic5133[2719]), "fill", ref _ic5133[2720])), (Truthy(GetC(GetC(D_5125, "mane", ref _ic5133[2723]), "stroke", ref _ic5133[2724])) ? Call(CF_5142, V.Undef, GetC(GetC(D_5125, "mane", ref _ic5133[2721]), "stroke", ref _ic5133[2722])) : ((V)("none"))), (GetC(GetC(D_5125, "mane", ref _ic5133[2725]), "sw", ref _ic5133[2726]) is var _t5348 && Truthy(_t5348) ? _t5348 : ((V)(0D))), ((V)("round")));
SetC(E_5144, "mane", Call(mk_35, V.Undef, ((V)("path")), ma_5347, GetC(pg_5143, "mane", ref _ic5133[2727])), ref _ic5133[2728]);
if (Truthy(GetC(GetC(D_5125, "mane", ref _ic5133[2729]), "spiky", ref _ic5133[2730]))) {
SetC(E_5144, "maneF", Call(mk_35, V.Undef, ((V)("path")), ma_5347, GetC(pg_5143, "maneF", ref _ic5133[2731])), ref _ic5133[2732]);
}
}
SetC(E_5144, "body", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[90], _ln[90], Call(CF_5142, V.Undef, GetC(GetC(D_5125, "c", ref _ic5133[2733]), "body", ref _ic5133[2734]))), GetC(pg_5143, "body", ref _ic5133[2735])), ref _ic5133[2736]);
if (Truthy(GetC(D_5125, "hideBody", ref _ic5133[2737]))) {
SetC(GetC(GetC(E_5144, "body", ref _ic5133[2738]), "style", ref _ic5133[2739]), "display", ((V)("none")), ref _ic5133[2740]);
}
if (Truthy((GetC(D_5125, "belly", ref _ic5133[2741]) is var _t5349 && Truthy(_t5349) ? _t5349 : GetC(D_5125, "bellyD", ref _ic5133[2742])))) {
SetC(E_5144, "belly", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[91], _ln[91], Call(CF_5142, V.Undef, (Truthy(GetC(D_5125, "bellyD", ref _ic5133[2746])) ? GetC(GetC(D_5125, "bellyD", ref _ic5133[2743]), "fill", ref _ic5133[2744]) : GetI(GetC(D_5125, "belly", ref _ic5133[2745]), 4)))), GetC(pg_5143, "body", ref _ic5133[2747])), ref _ic5133[2748]);
}
SetC(E_5144, "bodyG", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[92], _ln[92], ((V)("#93b84a")), ((V)(0D))), GetC(pg_5143, "body", ref _ic5133[2749])), ref _ic5133[2750]);
if (Truthy(GetC(D_5125, "neck3", ref _ic5133[2751]))) {
SetC(E_5144, "neck3", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[93], _ln[93], Call(CF_5142, V.Undef, (GetC(GetC(D_5125, "neck3", ref _ic5133[2752]), "fill", ref _ic5133[2753]) is var _t5350 && Truthy(_t5350) ? _t5350 : GetC(GetC(D_5125, "c", ref _ic5133[2754]), "body", ref _ic5133[2755])))), GetC(pg_5143, "body", ref _ic5133[2756])), ref _ic5133[2757]);
InvokeC(GetC(pg_5143, "body", ref _ic5133[2760]), "insertBefore", ref _mc5138[655], GetC(E_5144, "neck3", ref _ic5133[2758]), GetC(E_5144, "body", ref _ic5133[2759]));
}
if (Truthy(GetC(D_5125, "lumps", ref _ic5133[2761]))) {
SetC(E_5144, "lumps", InvokeC(GetC(D_5125, "lumps", ref _ic5133[2766]), "map", ref _mc5138[656], Fn((V _arrowThis5358, int _argc5351, V L_5357, V _a5354, V _a5355, V _a5356, V[] _rest5352) => {
IC[] _ic5359 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[94], _ln[94], Call(CF_5142, V.Undef, (GetC(L_5357, "fill", ref _ic5359[2762]) is var _t5360 && Truthy(_t5360) ? _t5360 : GetC(GetC(D_5125, "c", ref _ic5359[2763]), "body", ref _ic5359[2764])))), GetC(pg_5143, "body", ref _ic5359[2765]));
}, 1, "", true)), ref _ic5133[2767]);
}
if (Truthy((GetC(D_5125, "spots3", ref _ic5133[2768]) is var _t5361 && !Truthy(_t5361) ? _t5361 : GetC(D_5125, "body3", ref _ic5133[2769])))) {
SetC(E_5144, "spots3", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], Call(CF_5142, V.Undef, (GetC(GetC(D_5125, "spots3", ref _ic5133[2770]), "fill", ref _ic5133[2771]) is var _t5362 && Truthy(_t5362) ? _t5362 : ((V)("#5a3a1e")))), (!GetC(GetC(D_5125, "spots3", ref _ic5133[2774]), "op", ref _ic5133[2775]).IsNullish ? GetC(GetC(D_5125, "spots3", ref _ic5133[2772]), "op", ref _ic5133[2773]) : ((V)(1D)))), GetC(pg_5143, "body", ref _ic5133[2776])), ref _ic5133[2777]);
}
SetC(E_5144, "ears", InvokeC(GetC(D_5125, "ears", ref _ic5133[2787]), "map", ref _mc5138[658], Fn((V _arrowThis5371, int _argc5363, V ed_5369, V i_5370, V _a5367, V _a5368, V[] _rest5364) => {
MC[] _mc5376 = _mc;
IC[] _ic5373 = _ic;
V p_5372 = default;
p_5372 = GetK(pg_5143, ((V)((GtN(GetC(ed_5369, "side", ref _ic5373[2778]), 0D) ? "earR" : "earL"))));
return Lit(ref _sh[98], _ln[98], Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[96], _ln[96], (Truthy(GetC(ed_5369, "fill", ref _ic5373[2782])) ? Call(CF_5142, V.Undef, GetC(ed_5369, "fill", ref _ic5373[2779])) : (Truthy(GetC(GetC(D_5125, "c", ref _ic5373[2780]), "ge", ref _ic5373[2781])) ? ((V)(JsStrBuf.Begin().S("url(#ge").V(u_5126).S(")").End())) : FUR_5141))), p_5372), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], Call(CF_5142, V.Undef, (GetC(ed_5369, "innerFill", ref _ic5373[2783]) is var _t5374 && Truthy(_t5374) ? _t5374 : GetC(GetC(D_5125, "c", ref _ic5373[2784]), "inner", ref _ic5373[2785]))), (GetC(ed_5369, "innerOp", ref _ic5373[2786]) is var _t5375 && Truthy(_t5375) ? _t5375 : ((V)(0.8))), ((V)(JsStrBuf.Begin().S("url(#ek").V(i_5370).V(u_5126).S(")").End()))), p_5372), InvokeC(svg_5130, "querySelector", ref _mc5376[657], ((V)(JsStrBuf.Begin().S("#ek").V(i_5370).V(u_5126).S(" path").End()))));
return default;
}, 2, "", true)), ref _ic5133[2788]);
InvokeC(GetC(D_5125, "ears", ref _ic5133[2793]), "forEach", ref _mc5138[661], Fn((V _arrowThis5385, int _argc5377, V ed_5383, V i_5384, V _a5381, V _a5382, V[] _rest5378) => {
MC[] _mc5388 = _mc;
IC[] _ic5387 = _ic;
V m_5386 = default;
if (!(Truthy(GetC(ed_5383, "lobe", ref _ic5387[2789])))) {
return default;
}
m_5386 = Call(mk_35, V.Undef, ((V)("mask")), Lit(ref _sh[99], _ln[99], ((V)(JsStrBuf.Begin().S("em").V(i_5384).V(u_5126).End())), ((V)("userSpaceOnUse")), ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D))), InvokeC(svg_5130, "querySelector", ref _mc5388[659], ((V)("defs"))));
Call(mk_35, V.Undef, ((V)("rect")), Lit(ref _sh[100], _ln[100], ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D)), ((V)("#fff"))), m_5386);
SetC(GetK(GetC(E_5144, "ears", ref _ic5387[2790]), i_5384), "mk", Arr(Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[101], _ln[101], ((V)("#000"))), m_5386), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[102], _ln[102], ((V)("#000"))), m_5386)), ref _ic5387[2791]);
InvokeC(GetK(pg_5143, ((V)((GtN(GetC(ed_5383, "side", ref _ic5387[2792]), 0D) ? "earR" : "earL")))), "setAttribute", ref _mc5388[660], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#em").V(i_5384).V(u_5126).S(")").End())));
return default;
}, 2, "", true));
if (Truthy(GetC(D_5125, "tufts", ref _ic5133[2794]))) {
SetC(E_5144, "tuftB", Call(mk_35, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5143, "head", ref _ic5133[2795])), ref _ic5133[2796]);
}
SetC(E_5144, "skull", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[103], _ln[103], Call(CF_5142, V.Undef, GetC(GetC(D_5125, "c", ref _ic5133[2797]), "head", ref _ic5133[2798]))), GetC(pg_5143, "head", ref _ic5133[2799])), ref _ic5133[2800]);
SetC(E_5144, "hx", InvokeC((GetC(D_5125, "headExtra", ref _ic5133[2804]) is var _t5399 && Truthy(_t5399) ? _t5399 : Arr()), "map", ref _mc5138[662], Fn((V _arrowThis5396, int _argc5389, V h_5395, V _a5392, V _a5393, V _a5394, V[] _rest5390) => {
IC[] _ic5397 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[104], _ln[104], Call(CF_5142, V.Undef, GetC(h_5395, "fill", ref _ic5397[2801])), (GetC(h_5395, "op", ref _ic5397[2802]) is var _t5398 && Truthy(_t5398) ? _t5398 : ((V)(1D)))), GetC(pg_5143, "head", ref _ic5397[2803]));
}, 1, "", true)), ref _ic5133[2805]);
if (Truthy(GetC(D_5125, "crest", ref _ic5133[2806]))) {
SetC(E_5144, "crest", InvokeC(GetC(D_5125, "crest", ref _ic5133[2811]), "map", ref _mc5138[663], Fn((V _arrowThis5407, int _argc5400, V c_5406, V _a5403, V _a5404, V _a5405, V[] _rest5401) => {
IC[] _ic5408 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[105], _ln[105], Call(CF_5142, V.Undef, (GetC(c_5406, "fill", ref _ic5408[2807]) is var _t5409 && Truthy(_t5409) ? _t5409 : GetC(GetC(D_5125, "c", ref _ic5408[2808]), "inner", ref _ic5408[2809])))), GetC(pg_5143, "earL", ref _ic5408[2810]));
}, 1, "", true)), ref _ic5133[2812]);
}
if (Truthy(GetC(D_5125, "tufts", ref _ic5133[2813]))) {
SetC(E_5144, "tuftF", Call(mk_35, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5143, "head", ref _ic5133[2814])), ref _ic5133[2815]);
SetC(E_5144, "tuftG", InvokeC(GetC(D_5125, "tufts", ref _ic5133[2817]), "map", ref _mc5138[664], Fn((V _arrowThis5416, int _argc5410, V _a5412, V _a5413, V _a5414, V _a5415, V[] _rest5411) => {
IC[] _ic5417 = _ic;
return Call(mk_35, V.Undef, ((V)("g")), NewObj(0).V, GetC(E_5144, "tuftF", ref _ic5417[2816]));
}, 0, "", true)), ref _ic5133[2818]);
SetC(E_5144, "tufts", InvokeC(GetC(D_5125, "tufts", ref _ic5133[2821]), "map", ref _mc5138[665], Fn((V _arrowThis5426, int _argc5418, V t_5424, V i_5425, V _a5422, V _a5423, V[] _rest5419) => {
IC[] _ic5427 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[106], _ln[106], Call(CF_5142, V.Undef, (GetC(t_5424, "fill", ref _ic5427[2819]) is var _t5428 && Truthy(_t5428) ? _t5428 : ((V)("url(#wcr)"))))), GetK(GetC(E_5144, "tuftG", ref _ic5427[2820]), i_5425));
}, 2, "", true)), ref _ic5133[2822]);
SetC(E_5144, "tuftsB", InvokeC(GetC(D_5125, "tufts", ref _ic5133[2825]), "map", ref _mc5138[666], Fn((V _arrowThis5436, int _argc5429, V t_5435, V _a5432, V _a5433, V _a5434, V[] _rest5430) => {
IC[] _ic5437 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[107], _ln[107], Call(CF_5142, V.Undef, (GetC(t_5435, "fill", ref _ic5437[2823]) is var _t5438 && Truthy(_t5438) ? _t5438 : ((V)("url(#wcr)"))))), GetC(E_5144, "tuftB", ref _ic5437[2824]));
}, 1, "", true)), ref _ic5133[2826]);
SetC(E_5144, "tuftsW", InvokeC(GetC(D_5125, "tufts", ref _ic5133[2830]), "map", ref _mc5138[667], Fn((V _arrowThis5447, int _argc5439, V t_5445, V i_5446, V _a5443, V _a5444, V[] _rest5440) => {
IC[] _ic5448 = _ic;
return (Truthy(GetC(t_5445, "white", ref _ic5448[2829])) ? Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], (GetI(GetC(t_5445, "white", ref _ic5448[2827]), 3) is var _t5449 && Truthy(_t5449) ? _t5449 : ((V)("#fffef4")))), GetK(GetC(E_5144, "tuftG", ref _ic5448[2828]), i_5446)) : V.Null);
}, 2, "", true)), ref _ic5133[2831]);
InvokeC(InvokeC(svg_5130, "querySelector", ref _mc5138[670], ((V)("defs"))), "insertAdjacentHTML", ref _mc5138[671], ((V)("beforeend")), InvokeC(InvokeC(GetC(D_5125, "tufts", ref _ic5133[2832]), "map", ref _mc5138[668], Fn((V _arrowThis5458, int _argc5450, V t_5456, V i_5457, V _a5454, V _a5455, V[] _rest5451) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tfg").V(i_5457).V(u_5126).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"50\" cy=\"46\" r=\"60\"><stop offset=\"0\" stop-color=\"#000\"/><stop offset=\"0\" stop-color=\"#fff\"/></radialGradient>").S("<mask id=\"tfm").V(i_5457).V(u_5126).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><rect x=\"-60\" y=\"-60\" width=\"220\" height=\"220\" fill=\"url(#tfg").V(i_5457).V(u_5126).S(")\"/></mask>").End()));
}, 2, "", true)), "join", ref _mc5138[669], ((V)(""))));
InvokeC(GetC(E_5144, "tufts", ref _ic5133[2836]), "forEach", ref _mc5138[675], Fn((V _arrowThis5467, int _argc5459, V el_5465, V i_5466, V _a5463, V _a5464, V[] _rest5460) => {
MC[] _mc5470 = _mc;
IC[] _ic5469 = _ic;
V gq_5468 = default;
InvokeC(GetK(GetC(E_5144, "tuftG", ref _ic5469[2833]), i_5466), "setAttribute", ref _mc5470[672], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#tfm").V(i_5466).V(u_5126).S(")").End())));
gq_5468 = InvokeC(svg_5130, "querySelector", ref _mc5470[673], ((V)(JsStrBuf.Begin().S("#tfg").V(i_5466).V(u_5126).End())));
SetC(el_5465, "_g", gq_5468, ref _ic5469[2834]);
SetC(el_5465, "_s", InvokeC(gq_5468, "querySelectorAll", ref _mc5470[674], ((V)("stop"))), ref _ic5469[2835]);
return default;
}, 2, "", true));
}
face_5145 = Call(mk_35, V.Undef, ((V)("g")), Lit(ref _sh[109], _ln[109], ((V)(JsStrBuf.Begin().S("url(#fc").V(u_5126).S(")").End()))), GetC(pg_5143, "head", ref _ic5133[2837]));
SetC(E_5144, "muzzle", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[110], _ln[110], GetC(GetC(D_5125, "c", ref _ic5133[2838]), "muzzle", ref _ic5133[2839])), face_5145), ref _ic5133[2840]);
InvokeC((GetC(E_5144, "hx", ref _ic5133[2842]) is var _t5481 && Truthy(_t5481) ? _t5481 : Arr()), "forEach", ref _mc5138[677], Fn((V _arrowThis5478, int _argc5471, V el_5477, V _a5474, V _a5475, V _a5476, V[] _rest5472) => {
MC[] _mc5480 = _mc;
IC[] _ic5479 = _ic;
return InvokeC(face_5145, "insertBefore", ref _mc5480[676], el_5477, GetC(E_5144, "muzzle", ref _ic5479[2841]));
}, 1, "", true));
SetC(E_5144, "tintR", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[111], _ln[111], ((V)("#ff4040")), ((V)(0D))), face_5145), ref _ic5133[2843]);
SetC(E_5144, "tintG", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[112], _ln[112], ((V)("#93b84a")), ((V)(0D))), face_5145), ref _ic5133[2844]);
SetC(E_5144, "stripes", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[113], _ln[113], ((V)("none")), GetC(GetC(D_5125, "c", ref _ic5133[2845]), "stripe", ref _ic5133[2846]), ((V)(2D)), ((V)("round"))), face_5145), ref _ic5133[2847]);
SetC(E_5144, "back", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[114], _ln[114], ((V)("none")), GetC(GetC(D_5125, "c", ref _ic5133[2848]), "stripe", ref _ic5133[2849]), (GetC(D_5125, "backW", ref _ic5133[2850]) is var _t5482 && Truthy(_t5482) ? _t5482 : ((V)(2.2))), ((V)("round"))), face_5145), ref _ic5133[2851]);
SetC(E_5144, "fx", InvokeC((GetC(D_5125, "faceExtra", ref _ic5133[2859]) is var _t5496 && Truthy(_t5496) ? _t5496 : Arr()), "map", ref _mc5138[678], Fn((V _arrowThis5490, int _argc5483, V fe_5489, V _a5486, V _a5487, V _a5488, V[] _rest5484) => {
IC[] _ic5491 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), (Truthy((GetC(fe_5489, "stroke", ref _ic5491[2857]) is var _t5495 && !Truthy(_t5495) ? _t5495 : (!(Truthy(GetC(fe_5489, "fill", ref _ic5491[2858]))) ? V.True : V.False))) ? Lit(ref _sh[115], _ln[115], ((V)("none")), GetC(fe_5489, "stroke", ref _ic5491[2852]), (GetC(fe_5489, "sw", ref _ic5491[2853]) is var _t5492 && Truthy(_t5492) ? _t5492 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[116], _ln[116], Call(CF_5142, V.Undef, GetC(fe_5489, "fill", ref _ic5491[2854])), (GetC(fe_5489, "stroke", ref _ic5491[2855]) is var _t5493 && Truthy(_t5493) ? _t5493 : ((V)("none"))), (GetC(fe_5489, "sw", ref _ic5491[2856]) is var _t5494 && Truthy(_t5494) ? _t5494 : ((V)(0D))))), face_5145);
}, 1, "", true)), ref _ic5133[2860]);
SetC(E_5144, "nose", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[117], _ln[117], GetC(GetC(D_5125, "c", ref _ic5133[2861]), "nose", ref _ic5133[2862])), face_5145), ref _ic5133[2863]);
if (Truthy(GetC(D_5125, "noseHL", ref _ic5133[2864]))) {
SetC(E_5144, "noseHL", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[118], _ln[118], ((V)("#ffffff"))), face_5145), ref _ic5133[2865]);
}
SetC(E_5144, "cheeks", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5138[679], Fn((V _arrowThis5503, int _argc5497, V _a5499, V _a5500, V _a5501, V _a5502, V[] _rest5498) => {
IC[] _ic5504 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], GetC(GetC(D_5125, "c", ref _ic5504[2866]), "cheek", ref _ic5504[2867])), face_5145);
}, 0, "", true)), ref _ic5133[2868]);
SetC(E_5144, "eyes", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5138[681], Fn((V _arrowThis5512, int _argc5505, V i_5511, V _a5508, V _a5509, V _a5510, V[] _rest5506) => {
MC[] _mc5516 = _mc;
V gg_5513 = default;
V e_5514 = default;
V hg_5515 = default;
gg_5513 = Call(mk_35, V.Undef, ((V)("g")), NewObj(0).V, face_5145);
e_5514 = Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[120], _ln[120], ((V)(JsStrBuf.Begin().S("url(#ey").V(u_5126).S(")").End())), ((V)("#2a1a30")), ((V)("round")), ((V)("round"))), gg_5513);
hg_5515 = Call(mk_35, V.Undef, ((V)("g")), Lit(ref _sh[121], _ln[121], ((V)(JsStrBuf.Begin().S("url(#ec").V(i_5511).V(u_5126).S(")").End()))), gg_5513);
return Lit(ref _sh[125], _ln[125], gg_5513, e_5514, Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[122], _ln[122], ((V)("#a8dcff")), ((V)(0D))), hg_5515), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[123], _ln[123], ((V)("#fff"))), hg_5515), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[124], _ln[124], ((V)("#fff"))), hg_5515), InvokeC(svg_5130, "querySelector", ref _mc5516[680], ((V)(JsStrBuf.Begin().S("#ec").V(i_5511).V(u_5126).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5133[2869]);
if (Truthy((GetC(D_5125, "eyeDome", ref _ic5133[2870]) is var _t5517 && !Truthy(_t5517) ? _t5517 : GetC(E_5144, "tuftG", ref _ic5133[2871])))) {
InvokeC(GetC(E_5144, "eyes", ref _ic5133[2875]), "forEach", ref _mc5138[683], Fn((V _arrowThis5526, int _argc5518, V o_5524, V i_5525, V _a5522, V _a5523, V[] _rest5519) => {
MC[] _mc5528 = _mc;
IC[] _ic5527 = _ic;
if (Truthy(GetK(GetC(E_5144, "tuftG", ref _ic5527[2872]), i_5525))) {
InvokeC(GetK(GetC(E_5144, "tuftG", ref _ic5527[2874]), i_5525), "appendChild", ref _mc5528[682], GetC(o_5524, "g", ref _ic5527[2873]));
}
return default;
}, 2, "", true));
}
SetC(E_5144, "mopen", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[126], _ln[126], ((V)("#7a2a40"))), face_5145), ref _ic5133[2876]);
SetC(E_5144, "tongue", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[127], _ln[127], ((V)("#ff8fa3"))), face_5145), ref _ic5133[2877]);
SetC(E_5144, "mouth", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[128], _ln[128], ((V)("none")), GetC(GetC(D_5125, "c", ref _ic5133[2878]), "mouth", ref _ic5133[2879]), ((V)(1.2)), ((V)("round")), ((V)("round"))), face_5145), ref _ic5133[2880]);
SetC(E_5144, "tout", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[129], _ln[129], ((V)("#ff7f9a")), ((V)("#e0607e")), ((V)(0.3)), ((V)(0D))), face_5145), ref _ic5133[2881]);
wg_5146 = Call(mk_35, V.Undef, ((V)("g")), Lit(ref _sh[130], _ln[130], ((V)("none")), GetC(GetC(D_5125, "c", ref _ic5133[2882]), "whisker", ref _ic5133[2883]), ((V)(0.9)), ((V)("round"))), GetC(pg_5143, "head", ref _ic5133[2884]));
SetC(E_5144, "wh", InvokeC(GetC(D_5125, "whiskers", ref _ic5133[2885]), "map", ref _mc5138[684], Fn((V _arrowThis5535, int _argc5529, V _a5531, V _a5532, V _a5533, V _a5534, V[] _rest5530) => {
return Call(mk_35, V.Undef, ((V)("path")), NewObj(0).V, wg_5146);
}, 0, "", true)), ref _ic5133[2886]);
if (Truthy(GetC(D_5125, "snout", ref _ic5133[2887]))) {
if (Truthy(GetC(GetC(D_5125, "snout", ref _ic5133[2888]), "jaw", ref _ic5133[2889]))) {
SetC(E_5144, "snoutJ", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], Call(CF_5142, V.Undef, ((GetC(GetC(GetC(D_5125, "snout", ref _ic5133[2890]), "jaw", ref _ic5133[2891]), "fill", ref _ic5133[2892]) is var _t5536 && Truthy(_t5536) ? _t5536 : GetC(GetC(D_5125, "snout", ref _ic5133[2893]), "fill", ref _ic5133[2894])) is var _t5537 && Truthy(_t5537) ? _t5537 : GetC(GetC(D_5125, "c", ref _ic5133[2895]), "muzzle", ref _ic5133[2896]))), (GetC(GetC(D_5125, "snout", ref _ic5133[2897]), "stroke", ref _ic5133[2898]) is var _t5538 && Truthy(_t5538) ? _t5538 : ((V)("none"))), (GetC(GetC(D_5125, "snout", ref _ic5133[2899]), "sw", ref _ic5133[2900]) is var _t5539 && Truthy(_t5539) ? _t5539 : ((V)(0D)))), GetC(pg_5143, "head", ref _ic5133[2901])), ref _ic5133[2902]);
}
SetC(E_5144, "snout", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[132], _ln[132], Call(CF_5142, V.Undef, (GetC(GetC(D_5125, "snout", ref _ic5133[2903]), "fill", ref _ic5133[2904]) is var _t5540 && Truthy(_t5540) ? _t5540 : GetC(GetC(D_5125, "c", ref _ic5133[2905]), "muzzle", ref _ic5133[2906]))), (GetC(GetC(D_5125, "snout", ref _ic5133[2907]), "stroke", ref _ic5133[2908]) is var _t5541 && Truthy(_t5541) ? _t5541 : ((V)("none"))), (GetC(GetC(D_5125, "snout", ref _ic5133[2909]), "sw", ref _ic5133[2910]) is var _t5542 && Truthy(_t5542) ? _t5542 : ((V)(0D)))), GetC(pg_5143, "head", ref _ic5133[2911])), ref _ic5133[2912]);
SetC(E_5144, "snoutN", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[133], _ln[133], Call(CF_5142, V.Undef, ((GetC(GetC(D_5125, "snout", ref _ic5133[2913]), "nose", ref _ic5133[2914]) is var _t5543 && !Truthy(_t5543) ? _t5543 : GetC(GetC(GetC(D_5125, "snout", ref _ic5133[2915]), "nose", ref _ic5133[2916]), "fill", ref _ic5133[2917])) is var _t5544 && Truthy(_t5544) ? _t5544 : ((V)("#3a2340"))))), GetC(pg_5143, "head", ref _ic5133[2918])), ref _ic5133[2919]);
SetC(E_5144, "snoutH", Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[134], _ln[134], ((V)("#ffffff"))), GetC(pg_5143, "head", ref _ic5133[2920])), ref _ic5133[2921]);
}
SetC(E_5144, "armT", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5138[685], Fn((V _arrowThis5552, int _argc5545, V i_5551, V _a5548, V _a5549, V _a5550, V[] _rest5546) => {
IC[] _ic5553 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[135], _ln[135], ((V)("none")), GetC(GetC(D_5125, "c", ref _ic5553[2922]), "arm", ref _ic5553[2923]), ((V)("round")), ((V)(0D))), GetK(pg_5143, ((V)((Truthy(i_5551) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5133[2924]);
SetC(E_5144, "arms", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5138[686], Fn((V _arrowThis5561, int _argc5554, V i_5560, V _a5557, V _a5558, V _a5559, V[] _rest5555) => {
IC[] _ic5562 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[136], _ln[136], Call(CF_5142, V.Undef, GetC(GetC(D_5125, "c", ref _ic5562[2925]), "armFill", ref _ic5562[2926]))), GetK(pg_5143, ((V)((Truthy(i_5560) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5133[2927]);
if (Truthy((GetC(D_5125, "wing", ref _ic5133[2928]) is var _t5563 && !Truthy(_t5563) ? _t5563 : GetC(GetC(D_5125, "wing", ref _ic5133[2929]), "f", ref _ic5133[2930])))) {
SetC(E_5144, "wingF", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5138[687], Fn((V _arrowThis5571, int _argc5564, V i_5570, V _a5567, V _a5568, V _a5569, V[] _rest5565) => {
IC[] _ic5572 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[137], _ln[137], ((V)("none")), (GetC(GetC(D_5125, "wing", ref _ic5572[2931]), "fc", ref _ic5572[2932]) is var _t5573 && Truthy(_t5573) ? _t5573 : ((V)("#e8b43a"))), (GetC(GetC(D_5125, "wing", ref _ic5572[2933]), "sw", ref _ic5572[2934]) is var _t5574 && Truthy(_t5574) ? _t5574 : ((V)(0.5))), ((V)("round"))), GetK(pg_5143, ((V)((Truthy(i_5570) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5133[2935]);
}
SetC(E_5144, "crown", InvokeC((GetC(D_5125, "crown", ref _ic5133[2940]) is var _t5586 && Truthy(_t5586) ? _t5586 : Arr()), "map", ref _mc5138[688], Fn((V _arrowThis5582, int _argc5575, V h_5581, V _a5578, V _a5579, V _a5580, V[] _rest5576) => {
IC[] _ic5583 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[138], _ln[138], Call(CF_5142, V.Undef, GetC(h_5581, "fill", ref _ic5583[2936])), (GetC(h_5581, "stroke", ref _ic5583[2937]) is var _t5584 && Truthy(_t5584) ? _t5584 : ((V)("none"))), (GetC(h_5581, "sw", ref _ic5583[2938]) is var _t5585 && Truthy(_t5585) ? _t5585 : ((V)(0D)))), GetC(pg_5143, "head", ref _ic5583[2939]));
}, 1, "", true)), ref _ic5133[2941]);
SetC(E_5144, "pup", InvokeC((GetC(D_5125, "pup", ref _ic5133[2949]) is var _t5599 && Truthy(_t5599) ? _t5599 : Arr()), "map", ref _mc5138[689], Fn((V _arrowThis5594, int _argc5587, V h_5593, V _a5590, V _a5591, V _a5592, V[] _rest5588) => {
IC[] _ic5595 = _ic;
return Call(mk_35, V.Undef, ((V)("path")), (Truthy((GetC(h_5593, "stroke", ref _ic5595[2946]) is var _t5598 && !Truthy(_t5598) ? _t5598 : (!(Truthy(GetC(h_5593, "fill", ref _ic5595[2947]))) ? V.True : V.False))) ? Lit(ref _sh[139], _ln[139], ((V)("none")), GetC(h_5593, "stroke", ref _ic5595[2942]), (GetC(h_5593, "sw", ref _ic5595[2943]) is var _t5596 && Truthy(_t5596) ? _t5596 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[140], _ln[140], Call(CF_5142, V.Undef, GetC(h_5593, "fill", ref _ic5595[2944])), (GetC(h_5593, "op", ref _ic5595[2945]) is var _t5597 && Truthy(_t5597) ? _t5597 : ((V)(1D))))), GetC(pg_5143, "pup", ref _ic5595[2948]));
}, 1, "", true)), ref _ic5133[2950]);
if (!(Truthy(GetC(D_5125, "tail", ref _ic5133[2951])))) {
SetC(GetC(GetC(pg_5143, "tail", ref _ic5133[2952]), "style", ref _ic5133[2953]), "display", ((V)("none")), ref _ic5133[2954]);
}
if (SEq(GetC(D_5125, "muzzle", ref _ic5133[2955]), V.Null)) {
SetC(GetC(GetC(E_5144, "muzzle", ref _ic5133[2956]), "style", ref _ic5133[2957]), "display", ((V)("none")), ref _ic5133[2958]);
}
if (SEq(GetC(D_5125, "nose", ref _ic5133[2959]), V.Null)) {
SetC(GetC(GetC(E_5144, "nose", ref _ic5133[2960]), "style", ref _ic5133[2961]), "display", ((V)("none")), ref _ic5133[2962]);
}
SetC(E_5144, "clip", InvokeC(svg_5130, "querySelector", ref _mc5138[690], ((V)(JsStrBuf.Begin().S("#fc").V(u_5126).S(" path").End()))), ref _ic5133[2963]);
SetC(I_5128, "fxG", Call(mk_35, V.Undef, ((V)("g")), NewObj(0).V, svg_5130), ref _ic5133[2964]);
{ V _t5600 = (GetC(D_5125, "tail", ref _ic5133[2965]) is var _t5601 && Truthy(_t5601) ? _t5601 : Arr(Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D)))));
{ V _t5602 = ListOf(_t5600);
{ V _t5603 = GetIdx(_t5602, 0D);
t0_5147 = _t5603; }
{ V _t5604 = GetIdx(_t5602, 1D);
t1_5148 = _t5604; }
{ V _t5605 = GetIdx(_t5602, 2D);
t2_5149 = _t5605; }
{ V _t5606 = GetIdx(_t5602, 3D);
t3_5150 = _t5606; }
} }
cub_5151 = Fn((V _arrowThis5618, int _argc5607, V a_5613, V b_5614, V c_5615, V d_5616, V[] _rest5608) => {
double m_5619 = 0;
V t_5617 = default;
t_5617 = (_argc5607 > 4 ? _rest5608[0] : V.Undef);
m_5619 = (1D - ToNum(t_5617));
return ((V)(((((((m_5619 * m_5619) * m_5619) * ToNum(a_5613)) + ((((3D * m_5619) * m_5619) * ToNum(t_5617)) * ToNum(b_5614))) + ((((3D * m_5619) * ToNum(t_5617)) * ToNum(t_5617)) * ToNum(c_5615))) + (((ToNum(t_5617) * ToNum(t_5617)) * ToNum(t_5617)) * ToNum(d_5616)))));
return default;
}, 5, "", true);
SetC(I_5128, "furH", (Truthy(GetC(D_5125, "headD", ref _ic5133[2968])) ? Call(furRing_25, V.Undef, GetC(D_5125, "headD", ref _ic5133[2966]), GetC(D_5125, "head", ref _ic5133[2967])) : V.Null), ref _ic5133[2969]);
SetC(I_5128, "furB", (Truthy((GetC(D_5125, "bodyD", ref _ic5133[2972]) is var _t5620 && !Truthy(_t5620) ? _t5620 : (!(Truthy(GetC(D_5125, "body3", ref _ic5133[2973]))) ? V.True : V.False))) ? Call(furRing_25, V.Undef, GetC(D_5125, "bodyD", ref _ic5133[2970]), GetC(D_5125, "body", ref _ic5133[2971])) : V.Null), ref _ic5133[2974]);
SetC(I_5128, "RG", Lit(ref _sh[150], _ln[150], (Truthy(GetC(D_5125, "bodyD", ref _ic5133[2980])) ? Call(parsePath_21, V.Undef, GetC(D_5125, "bodyD", ref _ic5133[2975])) : Call(ellS_22, V.Undef, GetI(GetC(D_5125, "body", ref _ic5133[2976]), 0), GetI(GetC(D_5125, "body", ref _ic5133[2977]), 1), GetI(GetC(D_5125, "body", ref _ic5133[2978]), 2), GetI(GetC(D_5125, "body", ref _ic5133[2979]), 3), ((V)(0D)), ((V)(16D)))), (Truthy(GetC(D_5125, "headD", ref _ic5133[2987])) ? Call(parsePath_21, V.Undef, GetC(D_5125, "headD", ref _ic5133[2981])) : Call(ellS_22, V.Undef, GetI(GetC(D_5125, "head", ref _ic5133[2982]), 0), GetI(GetC(D_5125, "head", ref _ic5133[2983]), 1), GetI(GetC(D_5125, "head", ref _ic5133[2984]), 2), (GetI(GetC(D_5125, "head", ref _ic5133[2985]), 3) is var _t5621 && Truthy(_t5621) ? _t5621 : GetI(GetC(D_5125, "head", ref _ic5133[2986]), 2)), ((V)(0D)), ((V)(16D)))), (SEq(GetC(D_5125, "muzzle", ref _ic5133[2989]), V.Null) ? Arr() : CallSpread(ellS_22, V.Undef, new ArrBuilder().Spread(InvokeC((GetC(D_5125, "muzzle", ref _ic5133[2988]) is var _t5622 && Truthy(_t5622) ? _t5622 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D)))), "slice", ref _mc5138[691], ((V)(0D)), ((V)(4D)))).Add(((V)(0D))).Add(((V)(12D))).V)), (Truthy(GetC(D_5125, "mane", ref _ic5133[2992])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5125, "mane", ref _ic5133[2990]), "d", ref _ic5133[2991])) : V.Null), (Truthy((GetC(D_5125, "mane", ref _ic5133[2999]) is var _t5720 && !Truthy(_t5720) ? _t5720 : GetC(GetC(D_5125, "mane", ref _ic5133[3000]), "spiky", ref _ic5133[3001]))) ? Call(Fn((V _arrowThis5629, int _argc5623, V _a5625, V _a5626, V _a5627, V _a5628, V[] _rest5624) => {
MC[] _mc5650 = _mc;
IC[] _ic5640 = _ic;
V C_5630 = default;
V P_5631 = default;
double avg_5632 = 0;
V tips_5633 = default;
V vals_5634 = default;
double rt_5635 = 0;
double rb_5636 = 0;
V n_5637 = default;
V th_5638 = default;
V list_5639 = default;
C_5630 = (GetC(GetC(D_5125, "mane", ref _ic5640[2993]), "c", ref _ic5640[2994]) is var _t5641 && Truthy(_t5641) ? _t5641 : Arr(GetI(GetC(D_5125, "head", ref _ic5640[2995]), 0), GetI(GetC(D_5125, "head", ref _ic5640[2996]), 1)));
P_5631 = InvokeC(Call(flat_29, V.Undef, Call(parsePath_21, V.Undef, GetC(GetC(D_5125, "mane", ref _ic5640[2997]), "d", ref _ic5640[2998])), ((V)(1D))), "map", ref _mc5650[692], FnTup((V _arrowThis5649, int _argc5642, V p_5648, V _a5645, V _a5646, V _a5647, V[] _rest5643) => {
return new Tup(((V)(FdLibm.Atan2((ToNum(GetI(p_5648, 1)) - ToNum(GetI(C_5630, 1))), (ToNum(GetI(p_5648, 0)) - ToNum(GetI(C_5630, 0)))))), ((V)(Hypot((ToNum(GetI(p_5648, 0)) - ToNum(GetI(C_5630, 0))), (ToNum(GetI(p_5648, 1)) - ToNum(GetI(C_5630, 1)))))));
}, 1, "", true));
avg_5632 = (ToNum(InvokeC(P_5631, "reduce", ref _mc5650[693], Fn((V _arrowThis5659, int _argc5651, V a_5657, V q_5658, V _a5655, V _a5656, V[] _rest5652) => {
return Add(a_5657, GetI(q_5658, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_5631)));
tips_5633 = InvokeC(P_5631, "filter", ref _mc5650[694], Fn((V _arrowThis5667, int _argc5660, V q_5666, V _a5663, V _a5664, V _a5665, V[] _rest5661) => {
return (GtN(GetI(q_5666, 1), avg_5632) ? V.True : V.False);
}, 1, "", true));
vals_5634 = InvokeC(P_5631, "filter", ref _mc5650[695], Fn((V _arrowThis5675, int _argc5668, V q_5674, V _a5671, V _a5672, V _a5673, V[] _rest5669) => {
return (LeN(GetI(q_5674, 1), avg_5632) ? V.True : V.False);
}, 1, "", true));
rt_5635 = (ToNum(InvokeC(tips_5633, "reduce", ref _mc5650[696], Fn((V _arrowThis5684, int _argc5676, V a_5682, V q_5683, V _a5680, V _a5681, V[] _rest5677) => {
return Add(a_5682, GetI(q_5683, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(tips_5633)));
rb_5636 = (ToNum(InvokeC(vals_5634, "reduce", ref _mc5650[697], Fn((V _arrowThis5693, int _argc5685, V a_5691, V q_5692, V _a5689, V _a5690, V[] _rest5686) => {
return Add(a_5691, GetI(q_5692, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(vals_5634)));
n_5637 = GetLen(tips_5633);
th_5638 = InvokeC(tips_5633, "map", ref _mc5650[698], Fn((V _arrowThis5701, int _argc5694, V q_5700, V _a5697, V _a5698, V _a5699, V[] _rest5695) => {
return GetI(q_5700, 0);
}, 1, "", true));
list_5639 = Arr();
InvokeC(Arr(Arr(((V)(90D)), ((V)(1D)), ((V)(0D))), Arr(((V)(58D)), ((V)(0.8)), ((V)(0.5))), Arr(((V)(28D)), ((V)(0.45)), ((V)(0D)))), "forEach", ref _mc5650[700], Fn((V _arrowThis5715, int _argc5702, V _a5704, V _a5705, V _a5706, V _a5707, V[] _rest5703) => {
MC[] _mc5719 = _mc;
double m_5716 = 0;
V tq_5710 = default;
V f_5712 = default;
V off_5714 = default;
{ V _t5708 = ListOf(_a5704);
{ V _t5709 = GetIdx(_t5708, 0D);
tq_5710 = _t5709; }
{ V _t5711 = GetIdx(_t5708, 1D);
f_5712 = _t5711; }
{ V _t5713 = GetIdx(_t5708, 2D);
off_5714 = _t5713; }
}
m_5716 = Max(3D, Round((ToNum(n_5637) * ToNum(f_5712))));
{
double k_5717 = 0;
k_5717 = 0D;
while (true) {
if (!((k_5717 < m_5716))) break;
PushC(list_5639, ref _mc5719[699], Lit(ref _sh[141], _ln[141], ((V)((ToNum(tq_5710) * D2R_11))), Add(((V)(((ToNum(Add(((V)(k_5717)), off_5714)) / m_5716) * TAU_12))), (SEqN(f_5712, 1D) ? GetI(th_5638, 0) : ((V)(0D))))));
k_5717++;
}
}
return default;
}, 1, "", true));
PushC(list_5639, ref _mc5650[701], Lit(ref _sh[142], _ln[142], ((V)(0D)), ((V)(0D))));
return Lit(ref _sh[143], _ln[143], C_5630, ((V)(rt_5635)), ((V)(rb_5636)), ((V)(((rb_5636 * FdLibm.Sin((System.Math.PI / ToNum(n_5637)))) * 1.05))), list_5639);
return default;
}, 0, "", true), V.Undef) : V.Null), InvokeC((GetC(D_5125, "headExtra", ref _ic5133[3003]) is var _t5730 && Truthy(_t5730) ? _t5730 : Arr()), "map", ref _mc5138[702], Fn((V _arrowThis5728, int _argc5721, V h_5727, V _a5724, V _a5725, V _a5726, V[] _rest5722) => {
IC[] _ic5729 = _ic;
return Call(parsePath_21, V.Undef, GetC(h_5727, "d", ref _ic5729[3002]));
}, 1, "", true)), InvokeC((GetC(D_5125, "crown", ref _ic5133[3005]) is var _t5740 && Truthy(_t5740) ? _t5740 : Arr()), "map", ref _mc5138[703], Fn((V _arrowThis5738, int _argc5731, V h_5737, V _a5734, V _a5735, V _a5736, V[] _rest5732) => {
IC[] _ic5739 = _ic;
return Call(parsePath_21, V.Undef, GetC(h_5737, "d", ref _ic5739[3004]));
}, 1, "", true)), InvokeC((GetC(D_5125, "pup", ref _ic5133[3007]) is var _t5750 && Truthy(_t5750) ? _t5750 : Arr()), "map", ref _mc5138[704], Fn((V _arrowThis5748, int _argc5741, V h_5747, V _a5744, V _a5745, V _a5746, V[] _rest5742) => {
IC[] _ic5749 = _ic;
return Call(parsePath_21, V.Undef, GetC(h_5747, "d", ref _ic5749[3006]));
}, 1, "", true)), (SEq(GetC(D_5125, "nose", ref _ic5133[3009]), V.Null) ? Arr() : CallSpread(ellS_22, V.Undef, new ArrBuilder().Spread((GetC(D_5125, "nose", ref _ic5133[3008]) is var _t5751 && Truthy(_t5751) ? _t5751 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))))).Add(((V)(0D))).Add(((V)(8D))).V)), (Truthy(GetC(D_5125, "noseHL", ref _ic5133[3011])) ? CallSpread(ellS_22, V.Undef, new ArrBuilder().Spread(GetC(D_5125, "noseHL", ref _ic5133[3010])).Add(((V)(0D))).Add(((V)(6D))).V) : V.Null), (Truthy(GetC(D_5125, "bellyD", ref _ic5133[3019])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5125, "bellyD", ref _ic5133[3012]), "d", ref _ic5133[3013])) : (Truthy(GetC(D_5125, "belly", ref _ic5133[3018])) ? Call(ellS_22, V.Undef, GetI(GetC(D_5125, "belly", ref _ic5133[3014]), 0), GetI(GetC(D_5125, "belly", ref _ic5133[3015]), 1), GetI(GetC(D_5125, "belly", ref _ic5133[3016]), 2), GetI(GetC(D_5125, "belly", ref _ic5133[3017]), 3), ((V)(0D)), ((V)(12D))) : V.Null)), (Truthy(GetC(D_5125, "collar", ref _ic5133[3022])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5125, "collar", ref _ic5133[3020]), "d", ref _ic5133[3021])) : V.Null), InvokeC((GetC(D_5125, "faceExtra", ref _ic5133[3024]) is var _t5761 && Truthy(_t5761) ? _t5761 : Arr()), "map", ref _mc5138[705], Fn((V _arrowThis5759, int _argc5752, V fe_5758, V _a5755, V _a5756, V _a5757, V[] _rest5753) => {
IC[] _ic5760 = _ic;
return Call(parsePath_21, V.Undef, GetC(fe_5758, "d", ref _ic5760[3023]));
}, 1, "", true)), InvokeC((GetC(D_5125, "faceExtra", ref _ic5133[3032]) is var _t5796 && Truthy(_t5796) ? _t5796 : Arr()), "map", ref _mc5138[708], Fn((V _arrowThis5769, int _argc5762, V fe_5768, V _a5765, V _a5766, V _a5767, V[] _rest5763) => {
MC[] _mc5786 = _mc;
IC[] _ic5785 = _ic;
V P_5770 = default;
V hx_5771 = default;
V hy_5772 = default;
V rx_5773 = default;
V ry_5774 = default;
P_5770 = InvokeC(Call(parsePath_21, V.Undef, GetC(fe_5768, "d", ref _ic5785[3026])), "flatMap", ref _mc5786[706], Fn((V _arrowThis5782, int _argc5775, V g_5781, V _a5778, V _a5779, V _a5780, V[] _rest5776) => {
IC[] _ic5783 = _ic;
return (GetC(g_5781, "p", ref _ic5783[3025]) is var _t5784 && Truthy(_t5784) ? _t5784 : Arr());
}, 1, "", true));
hx_5771 = GetI(GetC(D_5125, "head", ref _ic5785[3027]), 0);
hy_5772 = GetI(GetC(D_5125, "head", ref _ic5785[3028]), 1);
rx_5773 = GetI(GetC(D_5125, "head", ref _ic5785[3029]), 2);
ry_5774 = (GetI(GetC(D_5125, "head", ref _ic5785[3030]), 3) is var _t5787 && Truthy(_t5787) ? _t5787 : GetI(GetC(D_5125, "head", ref _ic5785[3031]), 2));
return InvokeC(P_5770, "some", ref _mc5786[707], Fn((V _arrowThis5795, int _argc5788, V p_5794, V _a5791, V _a5792, V _a5793, V[] _rest5789) => {
return (((Pow(((ToNum(GetI(p_5794, 0)) - ToNum(hx_5771)) / ToNum(rx_5773)), 2D) + Pow(((ToNum(GetI(p_5794, 1)) - ToNum(hy_5772)) / ToNum(ry_5774)), 2D)) > 0.8) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true)), InvokeC((GetC(D_5125, "faceExtra", ref _ic5133[3035]) is var _t5836 && Truthy(_t5836) ? _t5836 : Arr()), "map", ref _mc5138[712], FnTup((V _arrowThis5804, int _argc5797, V fe_5803, V _a5800, V _a5801, V _a5802, V[] _rest5798) => {
MC[] _mc5817 = _mc;
IC[] _ic5816 = _ic;
V P_5805 = default;
P_5805 = InvokeC(Call(parsePath_21, V.Undef, GetC(fe_5803, "d", ref _ic5816[3034])), "flatMap", ref _mc5817[709], Fn((V _arrowThis5813, int _argc5806, V g_5812, V _a5809, V _a5810, V _a5811, V[] _rest5807) => {
IC[] _ic5814 = _ic;
return (GetC(g_5812, "p", ref _ic5814[3033]) is var _t5815 && Truthy(_t5815) ? _t5815 : Arr());
}, 1, "", true));
return new Tup(((V)((ToNum(InvokeC(P_5805, "reduce", ref _mc5817[710], Fn((V _arrowThis5826, int _argc5818, V a_5824, V p_5825, V _a5822, V _a5823, V[] _rest5819) => {
return Add(a_5824, GetI(p_5825, 0));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_5805))))), ((V)((ToNum(InvokeC(P_5805, "reduce", ref _mc5817[711], Fn((V _arrowThis5835, int _argc5827, V a_5833, V p_5834, V _a5831, V _a5832, V[] _rest5828) => {
return Add(a_5833, GetI(p_5834, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_5805))))));
return default;
}, 1, "", true)), InvokeC(GetC(D_5125, "feet", ref _ic5133[3036]), "map", ref _mc5138[713], Fn((V _arrowThis5848, int _argc5837, V _a5839, V _a5840, V _a5841, V _a5842, V[] _rest5838) => {
V x_5845 = default;
V y_5847 = default;
{ V _t5843 = ListOf(_a5839);
{ V _t5844 = GetIdx(_t5843, 0D);
x_5845 = _t5844; }
{ V _t5846 = GetIdx(_t5843, 1D);
y_5847 = _t5846; }
}
return Lit(ref _sh[144], _ln[144], x_5845, y_5847);
}, 1, "", true)), (Truthy(GetC(D_5125, "web", ref _ic5133[3039])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5125, "web", ref _ic5133[3037]), "d", ref _ic5133[3038])) : V.Null), (Truthy(GetC(D_5125, "wing", ref _ic5133[3042])) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5125, "wing", ref _ic5133[3040]), "d", ref _ic5133[3041])) : V.Null), (Truthy((GetC(D_5125, "wing", ref _ic5133[3045]) is var _t5849 && !Truthy(_t5849) ? _t5849 : GetC(GetC(D_5125, "wing", ref _ic5133[3046]), "f", ref _ic5133[3047]))) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5125, "wing", ref _ic5133[3043]), "f", ref _ic5133[3044])) : V.Null), (Truthy((GetC(D_5125, "web", ref _ic5133[3050]) is var _t5850 && !Truthy(_t5850) ? _t5850 : GetC(GetC(D_5125, "web", ref _ic5133[3051]), "toes", ref _ic5133[3052]))) ? Call(parsePath_21, V.Undef, GetC(GetC(D_5125, "web", ref _ic5133[3048]), "toes", ref _ic5133[3049])) : V.Null), InvokeC(GetC(D_5125, "ears", ref _ic5133[3062]), "map", ref _mc5138[714], Fn((V _arrowThis5858, int _argc5851, V e_5857, V _a5854, V _a5855, V _a5856, V[] _rest5852) => {
IC[] _ic5863 = _ic;
double vx_5859 = 0;
double vy_5860 = 0;
double len_5861 = 0;
V q_5862 = default;
vx_5859 = (ToNum(GetI(GetC(e_5857, "tip", ref _ic5863[3053]), 0)) - ToNum(GetI(GetC(e_5857, "pivot", ref _ic5863[3054]), 0)));
vy_5860 = (ToNum(GetI(GetC(e_5857, "tip", ref _ic5863[3055]), 1)) - ToNum(GetI(GetC(e_5857, "pivot", ref _ic5863[3056]), 1)));
len_5861 = Hypot(vx_5859, vy_5860);
q_5862 = Object_assign(NewObj(0).V, e_5857, Lit(ref _sh[145], _ln[145], Call(parsePath_21, V.Undef, GetC(e_5857, "d", ref _ic5863[3057])), (Truthy(GetC(e_5857, "inner", ref _ic5863[3059])) ? Call(parsePath_21, V.Undef, GetC(e_5857, "inner", ref _ic5863[3058])) : V.Null), ((V)((vx_5859 / len_5861))), ((V)((vy_5860 / len_5861))), ((V)(len_5861))));
SetC(q_5862, "S", Call(earSec_34, V.Undef, q_5862, Call(flat_29, V.Undef, GetC(q_5862, "o", ref _ic5863[3060]), ((V)(14D)))), ref _ic5863[3061]);
return q_5862;
return default;
}, 1, "", true)), InvokeC(GetC(D_5125, "arms", ref _ic5133[3068]), "map", ref _mc5138[715], Fn((V _arrowThis5871, int _argc5864, V a_5870, V _a5867, V _a5868, V _a5869, V[] _rest5865) => {
IC[] _ic5872 = _ic;
return Object_assign(NewObj(0).V, a_5870, Lit(ref _sh[146], _ln[146], Call(ellS_22, V.Undef, GetI(GetC(a_5870, "e", ref _ic5872[3063]), 0), GetI(GetC(a_5870, "e", ref _ic5872[3064]), 1), GetI(GetC(a_5870, "e", ref _ic5872[3065]), 2), GetI(GetC(a_5870, "e", ref _ic5872[3066]), 3), GetI(GetC(a_5870, "e", ref _ic5872[3067]), 4), ((V)(8D)))));
}, 1, "", true)), (Truthy((GetC(D_5125, "tail3", ref _ic5133[3072]) is var _t5945 && !Truthy(_t5945) ? _t5945 : (GtN(GetLen(GetC(D_5125, "tail3", ref _ic5133[3073])), 4D) ? V.True : V.False))) ? Call(Fn((V _arrowThis5879, int _argc5873, V _a5875, V _a5876, V _a5877, V _a5878, V[] _rest5874) => {
IC[] _ic5884 = _ic;
V Q_5880 = default;
double m_5881 = 0;
double n_5882 = 0;
V cr_5883 = default;
Q_5880 = GetC(D_5125, "tail3", ref _ic5884[3069]);
m_5881 = (ToNum(GetLen(Q_5880)) - 1D);
n_5882 = (m_5881 * 4D);
cr_5883 = Fn((V _arrowThis5896, int _argc5885, V p0_5891, V p1_5892, V p2_5893, V p3_5894, V[] _rest5886) => {
V t_5895 = default;
t_5895 = (_argc5885 > 4 ? _rest5886[0] : V.Undef);
return ((V)((0.5 * ((((2D * ToNum(p1_5892)) + ((ToNum(p2_5893) - ToNum(p0_5891)) * ToNum(t_5895))) + ((((((2D * ToNum(p0_5891)) - (5D * ToNum(p1_5892))) + (4D * ToNum(p2_5893))) - ToNum(p3_5894)) * ToNum(t_5895)) * ToNum(t_5895))) + (((ToNum(Add(((V)((((3D * ToNum(p1_5892)) - ToNum(p0_5891)) - (3D * ToNum(p2_5893))))), p3_5894)) * ToNum(t_5895)) * ToNum(t_5895)) * ToNum(t_5895))))));
}, 5, "", true);
return Array_from(Lit(ref _sh[147], _ln[147], ((V)((n_5882 + 1D)))), Fn((V _arrowThis5905, int _argc5897, V __5903, V i_5904, V _a5901, V _a5902, V[] _rest5898) => {
double u_5906 = 0;
double j_5907 = 0;
double t_5908 = 0;
V A_5909 = default;
V B_5910 = default;
V C_5911 = default;
V E2_5912 = default;
u_5906 = Min((ToNum(i_5904) / 4D), (m_5881 - 0.000001));
j_5907 = System.Math.Floor(u_5906);
t_5908 = (u_5906 - j_5907);
A_5909 = GetIdx(Q_5880, Max(0D, (j_5907 - 1D)));
B_5910 = GetIdx(Q_5880, j_5907);
C_5911 = GetIdx(Q_5880, (j_5907 + 1D));
E2_5912 = GetIdx(Q_5880, Min(m_5881, (j_5907 + 2D)));
return Arr(Call(cr_5883, V.Undef, GetI(A_5909, 0), GetI(B_5910, 0), GetI(C_5911, 0), GetI(E2_5912, 0), ((V)(t_5908))), Call(cr_5883, V.Undef, GetI(A_5909, 1), GetI(B_5910, 1), GetI(C_5911, 1), GetI(E2_5912, 1), ((V)(t_5908))), ((V)((ToNum(i_5904) / n_5882))), Call(cr_5883, V.Undef, GetI(A_5909, 2), GetI(B_5910, 2), GetI(C_5911, 2), GetI(E2_5912, 2), ((V)(t_5908))));
return default;
}, 2, "", true));
return default;
}, 0, "", true), V.Undef) : (Truthy(GetC(D_5125, "tail3", ref _ic5133[3071])) ? Array_from(Lit(ref _sh[148], _ln[148], ((V)(16D))), Fn((V _arrowThis5921, int _argc5913, V __5919, V i_5920, V _a5917, V _a5918, V[] _rest5914) => {
IC[] _ic5928 = _ic;
double s_5922 = 0;
V a_5923 = default;
V b_5924 = default;
V c_5925 = default;
V d_5926 = default;
s_5922 = (ToNum(i_5920) / 15D);
{ V _t5927 = GetC(D_5125, "tail3", ref _ic5928[3070]);
{ V _t5929 = ListOf(_t5927);
{ V _t5930 = GetIdx(_t5929, 0D);
a_5923 = _t5930; }
{ V _t5931 = GetIdx(_t5929, 1D);
b_5924 = _t5931; }
{ V _t5932 = GetIdx(_t5929, 2D);
c_5925 = _t5932; }
{ V _t5933 = GetIdx(_t5929, 3D);
d_5926 = _t5933; }
} }
return Arr(Call(cub_5151, V.Undef, GetI(a_5923, 0), GetI(b_5924, 0), GetI(c_5925, 0), GetI(d_5926, 0), ((V)(s_5922))), Call(cub_5151, V.Undef, GetI(a_5923, 1), GetI(b_5924, 1), GetI(c_5925, 1), GetI(d_5926, 1), ((V)(s_5922))), ((V)(s_5922)), Call(cub_5151, V.Undef, GetI(a_5923, 2), GetI(b_5924, 2), GetI(c_5925, 2), GetI(d_5926, 2), ((V)(s_5922))));
return default;
}, 2, "", true)) : Array_from(Lit(ref _sh[149], _ln[149], ((V)(14D))), Fn((V _arrowThis5942, int _argc5934, V __5940, V i_5941, V _a5938, V _a5939, V[] _rest5935) => {
double s_5943 = 0;
double ins_5944 = 0;
s_5943 = (ToNum(i_5941) / 13D);
ins_5944 = ((1D - H394((s_5943 / 0.18))) * 3.2);
return Arr(((V)((ToNum(Call(cub_5151, V.Undef, GetI(t0_5147, 0), GetI(t1_5148, 0), GetI(t2_5149, 0), GetI(t3_5150, 0), ((V)(s_5943)))) - ins_5944))), Add(Call(cub_5151, V.Undef, GetI(t0_5147, 1), GetI(t1_5148, 1), GetI(t2_5149, 1), GetI(t3_5150, 1), ((V)(s_5943))), ((V)((ins_5944 * 0.25)))), ((V)(s_5943)), ((V)(((-9D) - (9D * Pow(s_5943, 0.9))))));
return default;
}, 2, "", true)))), Call(parsePath_21, V.Undef, GetC(D_5125, "stripes", ref _ic5133[3074])), Call(parsePath_21, V.Undef, GetC(D_5125, "back", ref _ic5133[3075])), InvokeC(GetC(D_5125, "whiskers", ref _ic5133[3076]), "map", ref _mc5138[716], parsePath_21), InvokeC((GetC(D_5125, "tufts", ref _ic5133[3078]) is var _t5955 && Truthy(_t5955) ? _t5955 : Arr()), "map", ref _mc5138[717], Fn((V _arrowThis5953, int _argc5946, V t_5952, V _a5949, V _a5950, V _a5951, V[] _rest5947) => {
IC[] _ic5954 = _ic;
return Call(parsePath_21, V.Undef, GetC(t_5952, "d", ref _ic5954[3077]));
}, 1, "", true)), InvokeC((GetC(D_5125, "crest", ref _ic5133[3080]) is var _t5965 && Truthy(_t5965) ? _t5965 : Arr()), "map", ref _mc5138[718], Fn((V _arrowThis5963, int _argc5956, V c_5962, V _a5959, V _a5960, V _a5961, V[] _rest5957) => {
IC[] _ic5964 = _ic;
return Call(parsePath_21, V.Undef, GetC(c_5962, "d", ref _ic5964[3079]));
}, 1, "", true))), ref _ic5133[3081]);
if (Truthy(((GetC(D_5125, "mane", ref _ic5133[3082]) is var _t5966 && !Truthy(_t5966) ? _t5966 : GetC(GetC(D_5125, "mane", ref _ic5133[3083]), "hog", ref _ic5133[3084])) is var _t5967 && !Truthy(_t5967) ? _t5967 : GetC(GetC(GetC(D_5125, "mane", ref _ic5133[3085]), "hog", ref _ic5133[3086]), "coat", ref _ic5133[3087])))) {
V K_5968 = default;
V CT_5969 = default;
V HF_5970 = default;
V sa_5971 = default;
V pool_5972 = default;
V mB_5973 = default;
V back_5974 = default;
V mBF_5975 = default;
V bodyF_5976 = default;
V mHF_5977 = default;
V headF_5978 = default;
K_5968 = SetC(GetC(I_5128, "RG", ref _ic5133[3088]), "coat", Call(coatBuild_66, V.Undef, D_5125), ref _ic5133[3089]);
CT_5969 = GetC(GetC(GetC(D_5125, "mane", ref _ic5133[3090]), "hog", ref _ic5133[3091]), "coat", ref _ic5133[3092]);
HF_5970 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5126).S(")").End()));
sa_5971 = Lit(ref _sh[151], _ln[151], HF_5970, ((GetC(CT_5969, "stroke", ref _ic5133[3093]) is var _t5979 && Truthy(_t5979) ? _t5979 : GetC(GetC(D_5125, "mane", ref _ic5133[3094]), "stroke", ref _ic5133[3095])) is var _t5980 && Truthy(_t5980) ? _t5980 : ((V)("none"))), (!GetC(CT_5969, "sw", ref _ic5133[3099]).IsNullish ? GetC(CT_5969, "sw", ref _ic5133[3096]) : (GetC(GetC(D_5125, "mane", ref _ic5133[3097]), "sw", ref _ic5133[3098]) is var _t5981 && Truthy(_t5981) ? _t5981 : ((V)(0D)))), ((V)("round")), ((V)("round")));
pool_5972 = Fn((V _arrowThis5990, int _argc5982, V par_5988, V n_5989, V _a5986, V _a5987, V[] _rest5983) => {
return Array_from(Lit(ref _sh[152], _ln[152], n_5989), Fn((V _arrowThis5997, int _argc5991, V _a5993, V _a5994, V _a5995, V _a5996, V[] _rest5992) => {
IC[] _ic5999 = _ic;
V g_5998 = default;
g_5998 = Call(mk_35, V.Undef, ((V)("g")), NewObj(0).V, par_5988);
Call(mk_35, V.Undef, ((V)("path")), sa_5971, g_5998);
Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[153], _ln[153], (GetC(CT_5969, "tip", ref _ic5999[3100]) is var _t6000 && Truthy(_t6000) ? _t6000 : ((V)("#f3e2c4"))), ((V)("none"))), g_5998);
return g_5998;
return default;
}, 0, "", true));
}, 2, "", true);
SetC(GetC(GetC(E_5144, "mane", ref _ic5133[3101]), "style", ref _ic5133[3102]), "display", ((V)("none")), ref _ic5133[3103]);
mB_5973 = Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[154], _ln[154], HF_5970), GetC(pg_5143, "mane", ref _ic5133[3104]));
back_5974 = Call(pool_5972, V.Undef, GetC(pg_5143, "mane", ref _ic5133[3105]), GetLen(GetC(K_5968, "sp", ref _ic5133[3106])));
mBF_5975 = Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[155], _ln[155], HF_5970), GetC(pg_5143, "coatB", ref _ic5133[3107]));
bodyF_5976 = Call(pool_5972, V.Undef, GetC(pg_5143, "coatB", ref _ic5133[3108]), GetC(K_5968, "nB", ref _ic5133[3109]));
mHF_5977 = Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[156], _ln[156], HF_5970), GetC(pg_5143, "maneF", ref _ic5133[3110]));
headF_5978 = Call(pool_5972, V.Undef, GetC(pg_5143, "maneF", ref _ic5133[3111]), GetC(K_5968, "nH", ref _ic5133[3112]));
SetC(E_5144, "coat", Lit(ref _sh[157], _ln[157], mB_5973, back_5974, mBF_5975, bodyF_5976, mHF_5977, headF_5978), ref _ic5133[3113]);
} else {
if (Truthy((GetC(D_5125, "mane", ref _ic5133[3114]) is var _t6001 && !Truthy(_t6001) ? _t6001 : GetC(GetC(D_5125, "mane", ref _ic5133[3115]), "hog", ref _ic5133[3116])))) {
V n_6002 = default;
V HF_6003 = default;
V sa_6004 = default;
V pool_6005 = default;
SetC(GetC(I_5128, "RG", ref _ic5133[3117]), "hog", Call(hogBuild_67, V.Undef, D_5125), ref _ic5133[3118]);
n_6002 = GetLen(GetC(GetC(GetC(I_5128, "RG", ref _ic5133[3119]), "hog", ref _ic5133[3120]), "sp", ref _ic5133[3121]));
HF_6003 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5126).S(")").End()));
sa_6004 = Lit(ref _sh[158], _ln[158], HF_6003, (GetC(GetC(D_5125, "mane", ref _ic5133[3122]), "stroke", ref _ic5133[3123]) is var _t6006 && Truthy(_t6006) ? _t6006 : ((V)("none"))), (GetC(GetC(D_5125, "mane", ref _ic5133[3124]), "sw", ref _ic5133[3125]) is var _t6007 && Truthy(_t6007) ? _t6007 : ((V)(0D))), ((V)("round")), ((V)("round")));
pool_6005 = Fn((V _arrowThis6015, int _argc6008, V par_6014, V _a6011, V _a6012, V _a6013, V[] _rest6009) => {
return Array_from(Lit(ref _sh[159], _ln[159], n_6002), Fn((V _arrowThis6022, int _argc6016, V _a6018, V _a6019, V _a6020, V _a6021, V[] _rest6017) => {
return Call(mk_35, V.Undef, ((V)("path")), sa_6004, par_6014);
}, 0, "", true));
}, 1, "", true);
SetC(GetC(GetC(E_5144, "mane", ref _ic5133[3126]), "style", ref _ic5133[3127]), "display", ((V)("none")), ref _ic5133[3128]);
SetC(E_5144, "hog", Lit(ref _sh[162], _ln[162], Call(pool_6005, V.Undef, GetC(pg_5143, "mane", ref _ic5133[3129])), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[160], _ln[160], HF_6003), GetC(pg_5143, "mane", ref _ic5133[3130])), Call(pool_6005, V.Undef, GetC(pg_5143, "mane", ref _ic5133[3131])), Call(mk_35, V.Undef, ((V)("path")), Lit(ref _sh[161], _ln[161], HF_6003), GetC(pg_5143, "maneF", ref _ic5133[3132])), Call(pool_6005, V.Undef, GetC(pg_5143, "maneF", ref _ic5133[3133]))), ref _ic5133[3134]);
}
}
}
loc_5131 = Fn((V _arrowThis6030, int _argc6023, V e_6029, V _a6026, V _a6027, V _a6028, V[] _rest6024) => {
MC[] _mc6032 = _mc;
IC[] _ic6033 = _ic;
V r_6031 = default;
r_6031 = InvokeC(wrap_5129, "getBoundingClientRect", ref _mc6032[719]);
return Lit(ref _sh[163], _ln[163], r_6031, ((V)((((ToNum(GetC(e_6029, "clientX", ref _ic6033[3135])) - ToNum(GetC(r_6031, "left", ref _ic6033[3136]))) / ToNum(GetC(r_6031, "width", ref _ic6033[3137]))) * 100D))), ((V)((((ToNum(GetC(e_6029, "clientY", ref _ic6033[3138])) - ToNum(GetC(r_6031, "top", ref _ic6033[3139]))) / ToNum(GetC(r_6031, "height", ref _ic6033[3140]))) * 100D))));
return default;
}, 1, "", true);
InvokeC(wrap_5129, "addEventListener", ref _mc5138[720], ((V)("pointermove")), Fn((V _arrowThis6041, int _argc6034, V e_6040, V _a6037, V _a6038, V _a6039, V[] _rest6035) => {
IC[] _ic6043 = _ic;
V p_6042 = default;
p_6042 = Call(loc_5131, V.Undef, e_6040);
SetC(I_5128, "ptr", Lit(ref _sh[164], _ln[164], ((V)(H396(((ToNum(GetC(p_6042, "x", ref _ic6043[3141])) - 50D) / 42D), (-1D), 1D))), ((V)(H396(((ToNum(GetC(p_6042, "y", ref _ic6043[3142])) - 46D) / 42D), (-1D), 1D)))), ref _ic6043[3143]);
if (Truthy(GetC(I_5128, "down", ref _ic6043[3144]))) {
double dx_6044 = 0;
dx_6044 = (ToNum(GetC(e_6040, "clientX", ref _ic6043[3145])) - ToNum(GetC(GetC(I_5128, "down", ref _ic6043[3146]), "cx", ref _ic6043[3147])));
if (((!(Truthy(GetC(I_5128, "drag", ref _ic6043[3148]))) && !(Truthy(GetC(I_5128, "press", ref _ic6043[3149])))) && (System.Math.Abs(dx_6044) > 10D))) {
SetC(I_5128, "drag", (true ? V.True : V.False), ref _ic6043[3150]);
Call(GV("clearTimeout", ref _ic6043[3153]), V.Undef, GetC(I_5128, "ht", ref _ic6043[3152]));
SetC(I_5128, "spinTw", V.Null, ref _ic6043[3154]);
SetC(I_5128, "spin0", GetC(I_5128, "spinOff", ref _ic6043[3155]), ref _ic6043[3156]);
}
if (Truthy(GetC(I_5128, "drag", ref _ic6043[3157]))) {
SetC(I_5128, "spinOff", Add(GetC(I_5128, "spin0", ref _ic6043[3158]), ((V)(((dx_6044 / ToNum(GetC(GetC(p_6042, "r", ref _ic6043[3159]), "width", ref _ic6043[3160]))) * 360D)))), ref _ic6043[3161]);
}
}
return default;
}, 1, "", true));
InvokeC(wrap_5129, "addEventListener", ref _mc5138[721], ((V)("pointerleave")), Fn((V _arrowThis6051, int _argc6045, V _a6047, V _a6048, V _a6049, V _a6050, V[] _rest6046) => {
IC[] _ic6052 = _ic;
SetC(I_5128, "ptr", V.Null, ref _ic6052[3162]);
return default;
}, 0, "", true));
InvokeC(wrap_5129, "addEventListener", ref _mc5138[726], ((V)("pointerdown")), Fn((V _arrowThis6060, int _argc6053, V e_6059, V _a6056, V _a6057, V _a6058, V[] _rest6054) => {
MC[] _mc6064 = _mc;
IC[] _ic6063 = _ic;
V p_6061 = default;
V n_6062 = default;
try {
InvokeC(wrap_5129, "setPointerCapture", ref _mc6064[722], GetC(e_6059, "pointerId", ref _ic6063[3163]));
} catch (System.Exception _ex6065) {
V x_6066 = default;
x_6066 = Caught(_ex6065);

}
p_6061 = Call(loc_5131, V.Undef, e_6059);
n_6062 = InvokeC(GV("performance", ref _ic6063[3164]), "now", ref _mc6064[723]);
if (!SEqS(GetC(GetC(I_5128, "cur", ref _ic6063[3165]), "name", ref _ic6063[3166]), "idle")) {
Call(setState_48, V.Undef, I_5128, ((V)("idle")), n_6062);
}
SetC(I_5128, "down", Lit(ref _sh[165], _ln[165], GetC(e_6059, "clientX", ref _ic6063[3167]), GetC(p_6061, "x", ref _ic6063[3168]), GetC(p_6061, "y", ref _ic6063[3169])), ref _ic6063[3170]);
SetC(I_5128, "drag", (false ? V.True : V.False), ref _ic6063[3171]);
Call(GV("clearTimeout", ref _ic6063[3174]), V.Undef, GetC(I_5128, "ht", ref _ic6063[3173]));
SetC(I_5128, "ht", Call(GV("setTimeout", ref _ic6063[3185]), V.Undef, Fn((V _arrowThis6083, int _argc6077, V _a6079, V _a6080, V _a6081, V _a6082, V[] _rest6078) => {
MC[] _mc6086 = _mc;
IC[] _ic6084 = _ic;
if (Truthy((GetC(I_5128, "down", ref _ic6084[3180]) is var _t6085 && !Truthy(_t6085) ? _t6085 : (!(Truthy(GetC(I_5128, "drag", ref _ic6084[3181]))) ? V.True : V.False)))) {
SetC(I_5128, "press", (true ? V.True : V.False), ref _ic6084[3182]);
SetC(I_5128, "pressT", InvokeC(GV("performance", ref _ic6084[3183]), "now", ref _mc6086[725]), ref _ic6084[3184]);
}
return default;
}, 0, "", true), ((V)(170D))), ref _ic6063[3186]);
return default;
}, 1, "", true));
up_5132 = Fn((V _arrowThis6093, int _argc6087, V _a6089, V _a6090, V _a6091, V _a6092, V[] _rest6088) => {
MC[] _mc6096 = _mc;
IC[] _ic6095 = _ic;
V n_6094 = default;
if (!(Truthy(GetC(I_5128, "down", ref _ic6095[3187])))) {
return default;
}
Call(GV("clearTimeout", ref _ic6095[3190]), V.Undef, GetC(I_5128, "ht", ref _ic6095[3189]));
n_6094 = InvokeC(GV("performance", ref _ic6095[3191]), "now", ref _mc6096[727]);
if (Truthy(GetC(I_5128, "drag", ref _ic6095[3192]))) {
SetC(I_5128, "spinTw", Lit(ref _sh[166], _ln[166], GetC(I_5128, "spinOff", ref _ic6095[3193]), ((V)((Round((ToNum(GetC(I_5128, "spinOff", ref _ic6095[3194])) / 360D)) * 360D))), n_6094, ((V)(650D))), ref _ic6095[3195]);
} else {
if (Truthy(GetC(I_5128, "press", ref _ic6095[3196]))) {
V RS_6097 = default;
SetC(I_5128, "press", (false ? V.True : V.False), ref _ic6095[3197]);
RS_6097 = ((GetC(I_5128, "key", ref _ic6095[3198]) is var _t6098 && !Truthy(_t6098) ? _t6098 : GetK(REL_102, GetC(I_5128, "key", ref _ic6095[3199]))) is var _t6099 && Truthy(_t6099) ? _t6099 : RELEASE_42);
PushC(GetC(I_5128, "shots", ref _ic6095[3200]), ref _mc6096[728], Lit(ref _sh[167], _ln[167], RS_6097, n_6094));
InvokeC((GetC(RS_6097, "em", ref _ic6095[3201]) is var _t6108 && Truthy(_t6108) ? _t6108 : Arr()), "forEach", ref _mc6096[729], Fn((V _arrowThis6107, int _argc6100, V m_6106, V _a6103, V _a6104, V _a6105, V[] _rest6101) => {
return Call(emit_54, V.Undef, I_5128, GetI(m_6106, 0), GetI(m_6106, 1), GetI(m_6106, 2));
}, 1, "", true));
} else {
V nm_6109 = default;
nm_6109 = ((V)(JsStrBuf.Begin().S("poke_").V(Call(region_51, V.Undef, I_5128, GetC(GetC(I_5128, "down", ref _ic6095[3202]), "x", ref _ic6095[3203]), GetC(GetC(I_5128, "down", ref _ic6095[3204]), "y", ref _ic6095[3205]))).End()));
PushC(GetC(I_5128, "shots", ref _ic6095[3210]), ref _mc6096[730], Lit(ref _sh[168], _ln[168], DENT_47, n_6094, GetC(GetC(I_5128, "down", ref _ic6095[3206]), "x", ref _ic6095[3207]), GetC(GetC(I_5128, "down", ref _ic6095[3208]), "y", ref _ic6095[3209])));
if (Truthy(GetK(STATES_41, nm_6109))) {
V tp_6110 = default;
tp_6110 = GetC(GetK(STATES_41, nm_6109), "tap", ref _ic6095[3211]);
SetC(GetK(STATES_41, nm_6109), "tap", V.Null, ref _ic6095[3212]);
Call(setState_48, V.Undef, I_5128, nm_6109, n_6094);
SetC(GetK(STATES_41, nm_6109), "tap", tp_6110, ref _ic6095[3213]);
} else {
Call(poke_50, V.Undef, I_5128, GetC(GetC(I_5128, "down", ref _ic6095[3214]), "x", ref _ic6095[3215]), GetC(GetC(I_5128, "down", ref _ic6095[3216]), "y", ref _ic6095[3217]), n_6094);
}
}
}
SetC(I_5128, "down", V.Null, ref _ic6095[3218]);
SetC(I_5128, "drag", (false ? V.True : V.False), ref _ic6095[3219]);
return default;
}, 0, "", true);
InvokeC(wrap_5129, "addEventListener", ref _mc5138[731], ((V)("pointerup")), up_5132);
InvokeC(wrap_5129, "addEventListener", ref _mc5138[732], ((V)("pointercancel")), up_5132);
InvokeC(ALL_68, "add", ref _mc5138[733], I_5128);
Call(applyLook_89, V.Undef, I_5128);
Call(kick_73, V.Undef);
Call(tick_62, V.Undef, I_5128, now_5127, ((V)(0.016)));
return SetC(GetC(GV("window", ref _ic5133[3236]), "RiveRig", ref _ic5133[3237]), "_last", NewObj(7).Put("play", Fn((V _arrowThis6118, int _argc6111, V n_6117, V _a6114, V _a6115, V _a6116, V[] _rest6112) => {
MC[] _mc6120 = _mc;
IC[] _ic6119 = _ic;
return Call(setState_48, V.Undef, I_5128, n_6117, InvokeC(GV("performance", ref _ic6119[3220]), "now", ref _mc6120[734]));
}, 1, "play", true)).Put("ext", Fn((V _arrowThis6128, int _argc6121, V o_6127, V _a6124, V _a6125, V _a6126, V[] _rest6122) => {
IC[] _ic6129 = _ic;
SetC(I_5128, "ext", o_6127, ref _ic6129[3221]);
return default;
}, 1, "ext", true)).Put("light", Fn((V _arrowThis6137, int _argc6130, V L_6136, V _a6133, V _a6134, V _a6135, V[] _rest6131) => {
MC[] _mc6140 = _mc;
IC[] _ic6139 = _ic;
SetC(I_5128, "sceneL", (L_6136 is var _t6138 && Truthy(_t6138) ? _t6138 : V.Null), ref _ic6139[3222]);
Call(applyLook_89, V.Undef, I_5128);
Call(tick_62, V.Undef, I_5128, InvokeC(GV("performance", ref _ic6139[3223]), "now", ref _mc6140[735]), ((V)(0.016)));
return default;
}, 1, "light", true)).Put("destroy", Fn((V _arrowThis6147, int _argc6141, V _a6143, V _a6144, V _a6145, V _a6146, V[] _rest6142) => {
MC[] _mc6148 = _mc;
IC[] _ic6149 = _ic;
InvokeC(ALL_68, "delete", ref _mc6148[736], I_5128);
Call(GV("clearTimeout", ref _ic6149[3226]), V.Undef, GetC(I_5128, "ht", ref _ic6149[3225]));
SetC(host_5121, "innerHTML", ((V)("")), ref _ic6149[3227]);
return default;
}, 0, "destroy", true)).Put("_pose", Fn((V _arrowThis6158, int _argc6150, V name_6156, V t_6157, V _a6154, V _a6155, V[] _rest6151) => {
MC[] _mc6161 = _mc;
IC[] _ic6160 = _ic;
V n_6159 = default;
n_6159 = InvokeC(GV("performance", ref _ic6160[3228]), "now", ref _mc6161[737]);
SetC(I_5128, "cur", Lit(ref _sh[169], _ln[169], name_6156, ((V)((ToNum(n_6159) - ToNum(t_6157))))), ref _ic6160[3229]);
SetC(I_5128, "prev", V.Null, ref _ic6160[3230]);
SetC(I_5128, "shots", Arr(), ref _ic6160[3231]);
SetC(GetC(I_5128, "flw", ref _ic6160[3232]), "v", ((V)(0D)), ref _ic6160[3233]);
Call(tick_62, V.Undef, I_5128, n_6159, ((V)(0.016)));
return default;
}, 2, "_pose", true)).Getter("state", Fn((V _self6162, int _argc6163, V _a6165, V _a6166, V _a6167, V _a6168, V[] _rest6164) => {
IC[] _ic6169 = _ic;
if (_self6162.IsNullish) _self6162 = GlobalV;
return GetC(GetC(I_5128, "cur", ref _ic6169[3234]), "name", ref _ic6169[3235]);
return default;
}, 0, "state", false)).Put("_I", I_5128).V, ref _ic5133[3238]);
return default;
}, 3, "mount", false);
if (Truthy(GetC(GV("window", ref _ic6170[3239]), "RiveRig", ref _ic6170[3240]))) {
return default;
}
FAB_8 = V.Null;
NS_10 = ((V)("http://www.w3.org/2000/svg"));
D2R_11 = (System.Math.PI / 180D);
TAU_12 = (System.Math.PI * 2D);
clamp_13 = KnownFn(Fn((V _arrowThis6177, int _argc6171, V v_399, V a_397, V b_398, V _a6176, V[] _rest6172) => {
return ((V)(Max(ToNum(a_397), Min(ToNum(b_398), ToNum(v_399)))));
}, 3, "", true), 1);
r2_14 = KnownFn(Fn((V _arrowThis6184, int _argc6178, V n_401, V _a6181, V _a6182, V _a6183, V[] _rest6179) => {
return ((V)((Round((ToNum(n_401) * 100D)) / 100D)));
}, 1, "", true), 3);
lerp_15 = KnownFn(Fn((V _arrowThis6191, int _argc6185, V a_2269, V b_2270, V t_2271, V _a6190, V[] _rest6186) => {
return Add(a_2269, ((V)(((ToNum(b_2270) - ToNum(a_2269)) * ToNum(t_2271)))));
}, 3, "", true), 4);
SM_16 = KnownFn(Fn((V _arrowThis6198, int _argc6192, V x_395, V _a6195, V _a6196, V _a6197, V[] _rest6193) => {
x_395 = ((V)(H396(ToNum(x_395), 0D, 1D)));
return ((V)(((ToNum(x_395) * ToNum(x_395)) * (3D - (2D * ToNum(x_395))))));
return default;
}, 1, "", true), 2);
bez_17 = Fn((V _arrowThis6209, int _argc6199, V x1_6205, V y1_6206, V x2_6207, V y2_6208, V[] _rest6200) => {
double cx_6210 = 0;
double bx_6211 = 0;
double ax_6212 = 0;
double cy_6213 = 0;
double by_6214 = 0;
double ay_6215 = 0;
V X_6216 = default;
V dX_6217 = default;
V Y_6218 = default;
cx_6210 = (3D * ToNum(x1_6205));
bx_6211 = ((3D * (ToNum(x2_6207) - ToNum(x1_6205))) - cx_6210);
ax_6212 = ((1D - cx_6210) - bx_6211);
cy_6213 = (3D * ToNum(y1_6206));
by_6214 = ((3D * (ToNum(y2_6208) - ToNum(y1_6206))) - cy_6213);
ay_6215 = ((1D - cy_6213) - by_6214);
X_6216 = Fn((V _arrowThis6226, int _argc6219, V t_6225, V _a6222, V _a6223, V _a6224, V[] _rest6220) => {
return ((V)((((((ax_6212 * ToNum(t_6225)) + bx_6211) * ToNum(t_6225)) + cx_6210) * ToNum(t_6225))));
}, 1, "", true);
dX_6217 = Fn((V _arrowThis6234, int _argc6227, V t_6233, V _a6230, V _a6231, V _a6232, V[] _rest6228) => {
return ((V)((((((3D * ax_6212) * ToNum(t_6233)) + (2D * bx_6211)) * ToNum(t_6233)) + cx_6210)));
}, 1, "", true);
Y_6218 = Fn((V _arrowThis6242, int _argc6235, V t_6241, V _a6238, V _a6239, V _a6240, V[] _rest6236) => {
return ((V)((((((ay_6215 * ToNum(t_6241)) + by_6214) * ToNum(t_6241)) + cy_6213) * ToNum(t_6241))));
}, 1, "", true);
return Fn((V _arrowThis6250, int _argc6243, V x_6249, V _a6246, V _a6247, V _a6248, V[] _rest6244) => {
V t_6251 = default;
if (LeN(x_6249, 0D)) {
return ((V)(0D));
}
if (GeN(x_6249, 1D)) {
return ((V)(1D));
}
t_6251 = x_6249;
{
double i_6252 = 0;
i_6252 = 0D;
while (true) {
if (!((i_6252 < 8D))) break;
V d_6254 = default;
d_6254 = Call(dX_6217, V.Undef, t_6251);
if ((System.Math.Abs(ToNum(d_6254)) < 0.00001)) {
break;
}
t_6251 = ((V)(H396((ToNum(t_6251) - ((ToNum(Call(X_6216, V.Undef, t_6251)) - ToNum(x_6249)) / ToNum(d_6254))), 0D, 1D)));
i_6252++;
}
}
return Call(Y_6218, V.Undef, t_6251);
return default;
}, 1, "", true);
return default;
}, 4, "", true);
EZ_18 = Lit(ref _sh[170], _ln[170], Fn((V _arrowThis6262, int _argc6255, V x_6261, V _a6258, V _a6259, V _a6260, V[] _rest6256) => {
return x_6261;
}, 1, "l", true), Call(bez_17, V.Undef, ((V)(0.45)), ((V)(0D)), ((V)(0.55)), ((V)(1D))), Call(bez_17, V.Undef, ((V)(0.37)), ((V)(0D)), ((V)(0.63)), ((V)(1D))), Fn((V _arrowThis6270, int _argc6263, V x_6269, V _a6266, V _a6267, V _a6268, V[] _rest6264) => {
return ((V)((1D - Pow((1D - ToNum(x_6269)), 2.4))));
}, 1, "o", true), Fn((V _arrowThis6278, int _argc6271, V x_6277, V _a6274, V _a6275, V _a6276, V[] _rest6272) => {
return ((V)(Pow(ToNum(x_6277), 2.2)));
}, 1, "i", true), Call(bez_17, V.Undef, ((V)(0.34)), ((V)(1.45)), ((V)(0.64)), ((V)(1D))));
kv_19 = Fn((V _arrowThis6287, int _argc6279, V K_6285, V t_6286, V _a6283, V _a6284, V[] _rest6280) => {
if (Le(t_6286, GetI(GetI(K_6285, 0), 0))) {
return GetI(GetI(K_6285, 0), 1);
}
{
double i_6288 = 0;
i_6288 = 1D;
while (true) {
if (!(Lt(((V)(i_6288)), GetLen(K_6285)))) break;
V b_6290 = default;
b_6290 = GetIdx(K_6285, i_6288);
if (Le(t_6286, GetI(b_6290, 0))) {
V a_6291 = default;
a_6291 = GetIdx(K_6285, (i_6288 - 1D));
return Add(GetI(a_6291, 1), ((V)(((ToNum(GetI(b_6290, 1)) - ToNum(GetI(a_6291, 1))) * ToNum(InvokeK(EZ_18, (GetI(b_6290, 2) is var _t6292 && Truthy(_t6292) ? _t6292 : ((V)("io"))), ((V)(((ToNum(t_6286) - ToNum(GetI(a_6291, 0))) / Max(1D, (ToNum(GetI(b_6290, 0)) - ToNum(GetI(a_6291, 0)))))))))))));
}
i_6288++;
}
}
return GetI(GetIdx(K_6285, (ToNum(GetLen(K_6285)) - 1D)), 1);
return default;
}, 2, "", true);
Fol_20 = ClassOf(Fn((V _self6293, int _argc6294, V v_6300, V w_6301, V z_6302, V _a6299, V[] _rest6295) => {
IC[] _ic6304 = _ic;
if (_self6293.IsNullish) _self6293 = GlobalV;
SetC(_self6293, "v", (v_6300 is var _t6303 && Truthy(_t6303) ? _t6303 : ((V)(0D))), ref _ic6304[3241]);
SetC(_self6293, "d", ((V)(0D)), ref _ic6304[3242]);
SetC(_self6293, "w", w_6301, ref _ic6304[3243]);
SetC(_self6293, "z", (z_6302.IsNullish ? ((V)(1D)) : z_6302), ref _ic6304[3244]);
return default;
}, 3, "Fol", false)).Method("step", Fn((V _self6305, int _argc6306, V t_6312, V dt_6313, V _a6310, V _a6311, V[] _rest6307) => {
IC[] _ic6318 = _ic;
double n_6314 = 0;
double h_6315 = 0;
if (_self6305.IsNullish) _self6305 = GlobalV;
n_6314 = Max(1D, System.Math.Ceiling((ToNum(dt_6313) / 0.006)));
h_6315 = (ToNum(dt_6313) / n_6314);
{
double i_6316 = 0;
i_6316 = 0D;
while (true) {
if (!((i_6316 < n_6314))) break;
OpSetC(_self6305, "d", 0, ((V)(((((ToNum(GetC(_self6305, "w", ref _ic6318[3245])) * ToNum(GetC(_self6305, "w", ref _ic6318[3246]))) * (ToNum(t_6312) - ToNum(GetC(_self6305, "v", ref _ic6318[3247])))) - (((2D * ToNum(GetC(_self6305, "z", ref _ic6318[3248]))) * ToNum(GetC(_self6305, "w", ref _ic6318[3249]))) * ToNum(GetC(_self6305, "d", ref _ic6318[3250])))) * h_6315))), ref _ic6318[3251]);
OpSetC(_self6305, "v", 0, ((V)((ToNum(GetC(_self6305, "d", ref _ic6318[3252])) * h_6315))), ref _ic6318[3253]);
i_6316++;
}
}
return GetC(_self6305, "v", ref _ic6318[3254]);
return default;
}, 2, "step", false)).V;
ellS_22 = Fn((V _arrowThis6331, int _argc6319, V cx_6325, V cy_6326, V rx_6327, V ry_6328, V[] _rest6320) => {
MC[] _mc6357 = _mc;
double k_6332 = 0;
double c_6333 = 0;
double s_6334 = 0;
V P_6335 = default;
V @out_6336 = default;
V rot_6329 = default;
V n_6330 = default;
rot_6329 = (_argc6319 > 4 ? _rest6320[0] : V.Undef);
n_6330 = (_argc6319 > 5 ? _rest6320[1] : V.Undef);
n_6330 = (n_6330 is var _t6337 && Truthy(_t6337) ? _t6337 : ((V)(8D)));
k_6332 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6330)))));
c_6333 = FdLibm.Cos((ToNum((rot_6329 is var _t6338 && Truthy(_t6338) ? _t6338 : ((V)(0D)))) * D2R_11));
s_6334 = FdLibm.Sin((ToNum((rot_6329 is var _t6339 && Truthy(_t6339) ? _t6339 : ((V)(0D)))) * D2R_11));
P_6335 = FnTup((V _arrowThis6348, int _argc6340, V x_6346, V y_6347, V _a6344, V _a6345, V[] _rest6341) => {
return new Tup(((V)((ToNum(Add(cx_6325, ((V)((ToNum(x_6346) * c_6333))))) - (ToNum(y_6347) * s_6334)))), Add(Add(cy_6326, ((V)((ToNum(x_6346) * s_6334)))), ((V)((ToNum(y_6347) * c_6333)))));
}, 2, "", true);
@out_6336 = Arr(Lit(ref _sh[171], _ln[171], ((V)("M")), Arr(Call(P_6335, V.Undef, rx_6327, ((V)(0D))))));
{
double i_6349 = 0;
i_6349 = 0D;
while (true) {
if (!(Lt(((V)(i_6349)), n_6330))) break;
double a0_6351 = 0;
double a1_6352 = 0;
double c0_6353 = 0;
double s0_6354 = 0;
double c1_6355 = 0;
double s1_6356 = 0;
a0_6351 = ((i_6349 / ToNum(n_6330)) * TAU_12);
a1_6352 = (((i_6349 + 1D) / ToNum(n_6330)) * TAU_12);
c0_6353 = FdLibm.Cos(a0_6351);
s0_6354 = FdLibm.Sin(a0_6351);
c1_6355 = FdLibm.Cos(a1_6352);
s1_6356 = FdLibm.Sin(a1_6352);
PushC(@out_6336, ref _mc6357[738], Lit(ref _sh[172], _ln[172], ((V)("C")), Arr(Call(P_6335, V.Undef, ((V)((ToNum(rx_6327) * (c0_6353 - (k_6332 * s0_6354))))), ((V)((ToNum(ry_6328) * (s0_6354 + (k_6332 * c0_6353)))))), Call(P_6335, V.Undef, ((V)((ToNum(rx_6327) * (c1_6355 + (k_6332 * s1_6356))))), ((V)((ToNum(ry_6328) * (s1_6356 - (k_6332 * c1_6355)))))), Call(P_6335, V.Undef, ((V)((ToNum(rx_6327) * c1_6355))), ((V)((ToNum(ry_6328) * s1_6356)))))));
i_6349++;
}
}
PushC(@out_6336, ref _mc6357[739], Lit(ref _sh[173], _ln[173], ((V)("Z"))));
return @out_6336;
return default;
}, 6, "", true);
ELB_23 = Arr();
ellS1_24 = Fn((V _arrowThis6370, int _argc6358, V cx_6364, V cy_6365, V rx_6366, V ry_6367, V[] _rest6359) => {
MC[] _mc6380 = _mc;
IC[] _ic6383 = _ic;
V B_6371 = default;
double k_6372 = 0;
double c_6373 = 0;
double s_6374 = 0;
double y0_6375 = 0;
V q_6376 = default;
V rot_6368 = default;
V n_6369 = default;
rot_6368 = (_argc6358 > 4 ? _rest6359[0] : V.Undef);
n_6369 = (_argc6358 > 5 ? _rest6359[1] : V.Undef);
n_6369 = (n_6369 is var _t6377 && Truthy(_t6377) ? _t6377 : ((V)(8D)));
B_6371 = GetK(ELB_23, n_6369);
if (!(Truthy(B_6371))) {
B_6371 = Arr(Lit(ref _sh[174], _ln[174], ((V)("M")), Arr(Arr(((V)(0D)), ((V)(0D))))));
{
double i_6378 = 0;
i_6378 = 0D;
while (true) {
if (!(Lt(((V)(i_6378)), n_6369))) break;
PushC(B_6371, ref _mc6380[740], Lit(ref _sh[175], _ln[175], ((V)("C")), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D))))));
i_6378++;
}
}
PushC(B_6371, ref _mc6380[741], Lit(ref _sh[176], _ln[176], ((V)("Z"))));
SetK(ELB_23, n_6369, B_6371);
}
k_6372 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6369)))));
c_6373 = FdLibm.Cos((ToNum((rot_6368 is var _t6381 && Truthy(_t6381) ? _t6381 : ((V)(0D)))) * D2R_11));
s_6374 = FdLibm.Sin((ToNum((rot_6368 is var _t6382 && Truthy(_t6382) ? _t6382 : ((V)(0D)))) * D2R_11));
y0_6375 = 0D;
q_6376 = GetI(GetC(GetI(B_6371, 0), "p", ref _ic6383[3255]), 0);
SetIdx(q_6376, 0D, ((V)((ToNum(Add(cx_6364, ((V)((ToNum(rx_6366) * c_6373))))) - (y0_6375 * s_6374)))));
SetIdx(q_6376, 1D, Add(Add(cy_6365, ((V)((ToNum(rx_6366) * s_6374)))), ((V)((y0_6375 * c_6373)))));
{
double i_6384 = 0;
i_6384 = 0D;
while (true) {
if (!(Lt(((V)(i_6384)), n_6369))) break;
double a0_6386 = 0;
double a1_6387 = 0;
double c0_6388 = 0;
double s0_6389 = 0;
double c1_6390 = 0;
double s1_6391 = 0;
V p_6392 = default;
double x1_6393 = 0;
double y1_6394 = 0;
double x2_6395 = 0;
double y2_6396 = 0;
double x3_6397 = 0;
double y3_6398 = 0;
a0_6386 = ((i_6384 / ToNum(n_6369)) * TAU_12);
a1_6387 = (((i_6384 + 1D) / ToNum(n_6369)) * TAU_12);
c0_6388 = FdLibm.Cos(a0_6386);
s0_6389 = FdLibm.Sin(a0_6386);
c1_6390 = FdLibm.Cos(a1_6387);
s1_6391 = FdLibm.Sin(a1_6387);
p_6392 = GetC(GetIdx(B_6371, (i_6384 + 1D)), "p", ref _ic6383[3256]);
x1_6393 = (ToNum(rx_6366) * (c0_6388 - (k_6372 * s0_6389)));
y1_6394 = (ToNum(ry_6367) * (s0_6389 + (k_6372 * c0_6388)));
x2_6395 = (ToNum(rx_6366) * (c1_6390 + (k_6372 * s1_6391)));
y2_6396 = (ToNum(ry_6367) * (s1_6391 - (k_6372 * c1_6390)));
x3_6397 = (ToNum(rx_6366) * c1_6390);
y3_6398 = (ToNum(ry_6367) * s1_6391);
q_6376 = GetI(p_6392, 0);
SetIdx(q_6376, 0D, ((V)((ToNum(Add(cx_6364, ((V)((x1_6393 * c_6373))))) - (y1_6394 * s_6374)))));
SetIdx(q_6376, 1D, Add(Add(cy_6365, ((V)((x1_6393 * s_6374)))), ((V)((y1_6394 * c_6373)))));
q_6376 = GetI(p_6392, 1);
SetIdx(q_6376, 0D, ((V)((ToNum(Add(cx_6364, ((V)((x2_6395 * c_6373))))) - (y2_6396 * s_6374)))));
SetIdx(q_6376, 1D, Add(Add(cy_6365, ((V)((x2_6395 * s_6374)))), ((V)((y2_6396 * c_6373)))));
q_6376 = GetI(p_6392, 2);
SetIdx(q_6376, 0D, ((V)((ToNum(Add(cx_6364, ((V)((x3_6397 * c_6373))))) - (y3_6398 * s_6374)))));
SetIdx(q_6376, 1D, Add(Add(cy_6365, ((V)((x3_6397 * s_6374)))), ((V)((y3_6398 * c_6373)))));
i_6384++;
}
}
return B_6371;
return default;
}, 6, "", true);
furRing_25 = Fn((V _arrowThis6407, int _argc6399, V d_6405, V E_6406, V _a6403, V _a6404, V[] _rest6400) => {
MC[] _mc6424 = _mc;
IC[] _ic6434 = _ic;
V n_6408 = default;
V cx_6409 = default;
V cy_6410 = default;
V rx_6411 = default;
V ry0_6412 = default;
V ry_6413 = default;
V v_6414 = default;
V pol_6415 = default;
V V_6416 = default;
V Pk_6417 = default;
V p0_6418 = default;
V wrap_6419 = default;
V Vs_6420 = default;
V vfn_6421 = default;
V T_6422 = default;
V T2_6423 = default;
n_6408 = GetLen((InvokeC(d_6405, "match", ref _mc6424[742], NewRegExp(RX8, "Q", "g")) is var _t6425 && Truthy(_t6425) ? _t6425 : Arr()));
if (Truthy(((LtN(n_6408, 8D) ? V.True : V.False) is var _t6426 && Truthy(_t6426) ? _t6426 : InvokeC(NewRegExp(RX10, "[CLAHVS]", "i"), "test", ref _mc6424[744], InvokeC(d_6405, "replace", ref _mc6424[743], NewRegExp(RX9, "[MQZ]", "g"), ((V)(""))))))) {
return V.Null;
}
{ V _t6427 = E_6406;
{ V _t6428 = ListOf(_t6427);
{ V _t6429 = GetIdx(_t6428, 0D);
cx_6409 = _t6429; }
{ V _t6430 = GetIdx(_t6428, 1D);
cy_6410 = _t6430; }
{ V _t6431 = GetIdx(_t6428, 2D);
rx_6411 = _t6431; }
{ V _t6432 = GetIdx(_t6428, 3D);
ry0_6412 = _t6432; }
} }
ry_6413 = (ry0_6412 is var _t6433 && Truthy(_t6433) ? _t6433 : rx_6411);
v_6414 = InvokeC((InvokeC(d_6405, "match", ref _mc6424[745], NewRegExp(RX11, "-?\\d+\\.?\\d*", "g")) is var _t6435 && Truthy(_t6435) ? _t6435 : Arr()), "map", ref _mc6424[746], GV("Number", ref _ic6434[3257]));
pol_6415 = FnTup((V _arrowThis6444, int _argc6436, V x_6442, V y_6443, V _a6440, V _a6441, V[] _rest6437) => {
return new Tup(((V)(FdLibm.Atan2(((ToNum(x_6442) - ToNum(cx_6409)) / ToNum(rx_6411)), ((-(ToNum(y_6443) - ToNum(cy_6410))) / ToNum(ry_6413))))), ((V)(Hypot(((ToNum(x_6442) - ToNum(cx_6409)) / ToNum(rx_6411)), ((ToNum(y_6443) - ToNum(cy_6410)) / ToNum(ry_6413))))));
}, 2, "", true);
V_6416 = Arr();
Pk_6417 = Arr();
p0_6418 = Arr(GetI(v_6414, 0), GetI(v_6414, 1));
{
double k_6445 = 0;
k_6445 = 2D;
while (true) {
if (!(Lt(((V)((k_6445 + 3D))), GetLen(v_6414)))) break;
Tup c_6447 = default;
V p1_6448 = default;
V best_6449 = default;
c_6447 = new Tup(GetIdx(v_6414, k_6445), GetIdx(v_6414, (k_6445 + 1D)));
p1_6448 = Arr(GetIdx(v_6414, (k_6445 + 2D)), GetIdx(v_6414, (k_6445 + 3D)));
PushC(V_6416, ref _mc6424[747], Call(pol_6415, V.Undef, GetI(p0_6418, 0), GetI(p0_6418, 1)));
best_6449 = V.Null;
{
double i_6450 = 0;
i_6450 = 1D;
while (true) {
if (!((i_6450 < 20D))) break;
double t_6452 = 0;
double u_6453 = 0;
V q_6454 = default;
t_6452 = (i_6450 / 20D);
u_6453 = (1D - t_6452);
q_6454 = Call(pol_6415, V.Undef, ((V)(((((u_6453 * u_6453) * ToNum(GetI(p0_6418, 0))) + (((2D * u_6453) * t_6452) * ToNum(c_6447.Get(0)))) + ((t_6452 * t_6452) * ToNum(GetI(p1_6448, 0)))))), ((V)(((((u_6453 * u_6453) * ToNum(GetI(p0_6418, 1))) + (((2D * u_6453) * t_6452) * ToNum(c_6447.Get(1)))) + ((t_6452 * t_6452) * ToNum(GetI(p1_6448, 1)))))));
if ((!(Truthy(best_6449)) || Gt(GetI(q_6454, 1), GetI(best_6449, 1)))) {
best_6449 = q_6454;
}
i_6450++;
}
}
PushC(Pk_6417, ref _mc6424[748], best_6449);
p0_6418 = p1_6448;
k_6445 = (k_6445 + 4D);
}
}
wrap_6419 = Fn((V _arrowThis6462, int _argc6455, V a_6461, V _a6458, V _a6459, V _a6460, V[] _rest6456) => {
return ((V)(FdLibm.Atan2(FdLibm.Sin(ToNum(a_6461)), FdLibm.Cos(ToNum(a_6461)))));
}, 1, "", true);
Vs_6420 = InvokeC(InvokeC(V_6416, "slice", ref _mc6424[749]), "sort", ref _mc6424[750], Fn((V _arrowThis6471, int _argc6463, V a_6469, V b_6470, V _a6467, V _a6468, V[] _rest6464) => {
return ((V)((ToNum(GetI(a_6469, 0)) - ToNum(GetI(b_6470, 0)))));
}, 2, "", true));
vfn_6421 = Fn((V _arrowThis6479, int _argc6472, V th_6478, V _a6475, V _a6476, V _a6477, V[] _rest6473) => {
th_6478 = ((V)(H6480(ToNum(th_6478))));
{
double i_6481 = 0;
i_6481 = 0D;
while (true) {
if (!(Lt(((V)(i_6481)), GetLen(Vs_6420)))) break;
V a_6483 = default;
V b_6484 = default;
double span_6485 = 0;
double o_6486 = 0;
a_6483 = GetIdx(Vs_6420, i_6481);
b_6484 = GetIdx(Vs_6420, ((i_6481 + 1D) % ToNum(GetLen(Vs_6420))));
span_6485 = H6480((ToNum(GetI(b_6484, 0)) - ToNum(GetI(a_6483, 0))));
if ((span_6485 <= 0D)) {
span_6485 = (span_6485 + TAU_12);
}
o_6486 = H6480((ToNum(th_6478) - ToNum(GetI(a_6483, 0))));
if ((o_6486 < 0D)) {
o_6486 = (o_6486 + TAU_12);
}
if ((o_6486 <= span_6485)) {
return Add(GetI(a_6483, 1), ((V)((((ToNum(GetI(b_6484, 1)) - ToNum(GetI(a_6483, 1))) * o_6486) / span_6485))));
}
i_6481++;
}
}
return GetI(GetI(Vs_6420, 0), 1);
return default;
}, 1, "", true);
T_6422 = InvokeC(Pk_6417, "map", ref _mc6424[751], Fn((V _arrowThis6495, int _argc6487, V q_6493, V i_6494, V _a6491, V _a6492, V[] _rest6488) => {
V pv_6496 = default;
V nx_6497 = default;
double dl_6498 = 0;
double vv_6499 = 0;
double lo_6500 = 0;
V hi_6501 = default;
double r_6502 = 0;
pv_6496 = GetIdx(Pk_6417, (ToNum(Add(((V)((ToNum(i_6494) - 1D))), n_6408)) % ToNum(n_6408)));
nx_6497 = GetIdx(Pk_6417, (ToNum(Add(i_6494, ((V)(1D)))) % ToNum(n_6408)));
dl_6498 = ((System.Math.Abs(H6480((ToNum(GetI(q_6493, 0)) - ToNum(GetI(pv_6496, 0))))) + System.Math.Abs(H6480((ToNum(GetI(nx_6497, 0)) - ToNum(GetI(q_6493, 0)))))) / 4D);
vv_6499 = (ToNum(Add(Call(vfn_6421, V.Undef, ((V)((ToNum(GetI(q_6493, 0)) - dl_6498)))), Call(vfn_6421, V.Undef, Add(GetI(q_6493, 0), ((V)(dl_6498)))))) / 2D);
lo_6500 = 0.001;
hi_6501 = GetI(q_6493, 1);
{
double it_6503 = 0;
it_6503 = 0D;
while (true) {
if (!((it_6503 < 40D))) break;
double r_6505 = 0;
double D0_6506 = 0;
double f_6507 = 0;
r_6505 = (ToNum(Add(((V)(lo_6500)), hi_6501)) / 2D);
D0_6506 = (ToNum(GetI(q_6493, 1)) - r_6505);
f_6507 = (((D0_6506 * FdLibm.Cos(dl_6498)) + System.Math.Sqrt(Max(0D, ((r_6505 * r_6505) - (((D0_6506 * D0_6506) * FdLibm.Sin(dl_6498)) * FdLibm.Sin(dl_6498)))))) - vv_6499);
if ((f_6507 > 0D)) {
hi_6501 = ((V)(r_6505));
} else {
lo_6500 = r_6505;
}
it_6503++;
}
}
r_6502 = (ToNum(Add(((V)(lo_6500)), hi_6501)) / 2D);
return Lit(ref _sh[177], _ln[177], GetI(q_6493, 0), ((V)((ToNum(GetI(q_6493, 1)) - r_6502))), ((V)(r_6502)));
return default;
}, 2, "", true));
T2_6423 = InvokeC(T_6422, "map", ref _mc6424[752], Fn((V _arrowThis6516, int _argc6508, V t_6514, V i_6515, V _a6512, V _a6513, V[] _rest6509) => {
IC[] _ic6518 = _ic;
V u_6517 = default;
u_6517 = GetIdx(T_6422, (ToNum(Add(i_6515, ((V)(1D)))) % ToNum(n_6408)));
return Lit(ref _sh[178], _ln[178], Add(GetC(t_6514, "th", ref _ic6518[3258]), ((V)((H6480((ToNum(GetC(u_6517, "th", ref _ic6518[3259])) - ToNum(GetC(t_6514, "th", ref _ic6518[3260])))) / 2D)))), ((V)((ToNum(Add(GetC(t_6514, "D", ref _ic6518[3261]), GetC(u_6517, "D", ref _ic6518[3262]))) / 2D))), ((V)((ToNum(Add(GetC(t_6514, "r", ref _ic6518[3263]), GetC(u_6517, "r", ref _ic6518[3264]))) / 2D))));
return default;
}, 2, "", true));
return Lit(ref _sh[179], _ln[179], Arr(Arr(((V)((System.Math.PI / 2D))), T_6422), Arr(((V)(0D)), T_6422), Arr(((V)((System.Math.PI / 4D))), T2_6423), Arr(((V)(((3D * System.Math.PI) / 4D))), T2_6423)), cx_6409, cy_6410, rx_6411, ry_6413, vfn_6421, n_6408);
return default;
}, 2, "", true);
furPts_26 = Fn((V _arrowThis6527, int _argc6519, V F_6525, V yaw_6526, V _a6523, V _a6524, V[] _rest6520) => {
MC[] _mc6558 = _mc;
IC[] _ic6557 = _ic;
double M_6528 = 0;
V @out_6529 = default;
V C_6530 = default;
M_6528 = 168D;
@out_6529 = Arr();
C_6530 = Arr();
InvokeC(GetC(F_6525, "R", ref _ic6557[3270]), "forEach", ref _mc6558[755], Fn((V _arrowThis6542, int _argc6531, V _a6533, V _a6534, V _a6535, V _a6536, V[] _rest6532) => {
MC[] _mc6556 = _mc;
double xs_6543 = 0;
V l0_6539 = default;
V T_6541 = default;
{ V _t6537 = ListOf(_a6533);
{ V _t6538 = GetIdx(_t6537, 0D);
l0_6539 = _t6538; }
{ V _t6540 = GetIdx(_t6537, 1D);
T_6541 = _t6540; }
}
xs_6543 = FdLibm.Sin(ToNum(Add(l0_6539, yaw_6526)));
InvokeC(T_6541, "forEach", ref _mc6556[754], Fn((V _arrowThis6551, int _argc6544, V t_6550, V _a6547, V _a6548, V _a6549, V[] _rest6545) => {
MC[] _mc6555 = _mc;
IC[] _ic6554 = _ic;
double x_6552 = 0;
double y_6553 = 0;
x_6552 = ((FdLibm.Sin(ToNum(GetC(t_6550, "th", ref _ic6554[3265]))) * ToNum(GetC(t_6550, "D", ref _ic6554[3266]))) * xs_6543);
y_6553 = (FdLibm.Cos(ToNum(GetC(t_6550, "th", ref _ic6554[3267]))) * ToNum(GetC(t_6550, "D", ref _ic6554[3268])));
PushC(C_6530, ref _mc6555[753], Lit(ref _sh[180], _ln[180], ((V)(Hypot(x_6552, y_6553))), ((V)(FdLibm.Atan2(x_6552, y_6553))), GetC(t_6550, "r", ref _ic6554[3269])));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
{
double i_6559 = 0;
i_6559 = 0D;
while (true) {
if (!((i_6559 < M_6528))) break;
double th_6561 = 0;
double rho_6562 = 0;
th_6561 = ((i_6559 / M_6528) * TAU_12);
rho_6562 = (ToNum(InvokeC(F_6525, "vfn", ref _mc6558[756], ((V)(th_6561)))) * 0.995);
{
foreach (V _k6563 in new JsIter(C_6530)) {
V q_6564 = default;
q_6564 = _k6563;
double dl_6565 = 0;
double sn_6566 = 0;
dl_6565 = (th_6561 - ToNum(GetC(q_6564, "ph", ref _ic6557[3271])));
sn_6566 = (ToNum(GetC(q_6564, "s", ref _ic6557[3272])) * FdLibm.Sin(dl_6565));
if ((Lt(((V)(System.Math.Abs(sn_6566))), GetC(q_6564, "r", ref _ic6557[3273])) && (FdLibm.Cos(dl_6565) > 0D))) {
double e_6567 = 0;
e_6567 = ((ToNum(GetC(q_6564, "s", ref _ic6557[3274])) * FdLibm.Cos(dl_6565)) + System.Math.Sqrt(((ToNum(GetC(q_6564, "r", ref _ic6557[3275])) * ToNum(GetC(q_6564, "r", ref _ic6557[3276]))) - (sn_6566 * sn_6566))));
if ((e_6567 > rho_6562)) {
rho_6562 = e_6567;
}
}
}
}
PushC(@out_6529, ref _mc6558[757], Arr(Add(GetC(F_6525, "cx", ref _ic6557[3277]), ((V)(((ToNum(GetC(F_6525, "rx", ref _ic6557[3278])) * rho_6562) * FdLibm.Sin(th_6561))))), ((V)((ToNum(GetC(F_6525, "cy", ref _ic6557[3279])) - ((ToNum(GetC(F_6525, "ry", ref _ic6557[3280])) * rho_6562) * FdLibm.Cos(th_6561)))))));
i_6559++;
}
}
return @out_6529;
return default;
}, 2, "", true);
toD_27 = Fn((V _arrowThis6576, int _argc6568, V segs_6574, V F_6575, V _a6572, V _a6573, V[] _rest6569) => {
IC[] _ic6580 = _ic;
JsStrBuf s_6577 = null;
s_6577 = JsStrBuf.Local("");
{
foreach (V _k6578 in new JsIter(segs_6574)) {
V g_6579 = default;
g_6579 = _k6578;
if (SEqS(GetC(g_6579, "c", ref _ic6580[3281]), "Z")) {
s_6577.S("Z");
continue;
}
s_6577.V(GetC(g_6579, "c", ref _ic6580[3282]));
{
foreach (V _k6581 in new JsIter(GetC(g_6579, "p", ref _ic6580[3283]))) {
V p_6582 = default;
p_6582 = _k6581;
Tup q_6583 = default;
q_6583 = CallT(F_6575, V.Undef, GetI(p_6582, 0), GetI(p_6582, 1));
s_6577.N(H400(ToNum(q_6583.Get(0)))).S(" ").N(H400(ToNum(q_6583.Get(1)))).S(" ");
}
}
}
}
return ((V)(s_6577.Str));
return default;
}, 2, "", true);
smoothD_28 = Fn((V _arrowThis6591, int _argc6584, V P_6590, V _a6587, V _a6588, V _a6589, V[] _rest6585) => {
JsStrBuf s_6592 = null;
s_6592 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H400(ToNum(GetI(GetI(P_6590, 0), 0)))).S(" ").N(H400(ToNum(GetI(GetI(P_6590, 0), 1)))).End());
{
double i_6593 = 0;
i_6593 = 0D;
while (true) {
if (!((i_6593 < (ToNum(GetLen(P_6590)) - 1D)))) break;
V p0_6595 = default;
V p1_6596 = default;
V p2_6597 = default;
V p3_6598 = default;
p0_6595 = (GetIdx(P_6590, (i_6593 - 1D)) is var _t6599 && Truthy(_t6599) ? _t6599 : GetIdx(P_6590, i_6593));
p1_6596 = GetIdx(P_6590, i_6593);
p2_6597 = GetIdx(P_6590, (i_6593 + 1D));
p3_6598 = (GetIdx(P_6590, (i_6593 + 2D)) is var _t6600 && Truthy(_t6600) ? _t6600 : p2_6597);
s_6592.S(" C").N(H400(ToNum(Add(GetI(p1_6596, 0), ((V)(((ToNum(GetI(p2_6597, 0)) - ToNum(GetI(p0_6595, 0))) / 6D))))))).S(" ").N(H400(ToNum(Add(GetI(p1_6596, 1), ((V)(((ToNum(GetI(p2_6597, 1)) - ToNum(GetI(p0_6595, 1))) / 6D))))))).S(" ").N(H400((ToNum(GetI(p2_6597, 0)) - ((ToNum(GetI(p3_6598, 0)) - ToNum(GetI(p1_6596, 0))) / 6D)))).S(" ").N(H400((ToNum(GetI(p2_6597, 1)) - ((ToNum(GetI(p3_6598, 1)) - ToNum(GetI(p1_6596, 1))) / 6D)))).S(" ").N(H400(ToNum(GetI(p2_6597, 0)))).S(" ").N(H400(ToNum(GetI(p2_6597, 1))));
i_6593++;
}
}
return ((V)(s_6592.Str));
return default;
}, 1, "", true);
flat_29 = Fn((V _arrowThis6609, int _argc6601, V segs_6607, V n_6608, V _a6605, V _a6606, V[] _rest6602) => {
MC[] _mc6615 = _mc;
IC[] _ic6614 = _ic;
V @out_6610 = default;
V p_6611 = default;
@out_6610 = Arr();
p_6611 = V.Null;
{
foreach (V _k6612 in new JsIter(segs_6607)) {
V g_6613 = default;
g_6613 = _k6612;
if ((SEqS(GetC(g_6613, "c", ref _ic6614[3284]), "M") || SEqS(GetC(g_6613, "c", ref _ic6614[3285]), "L"))) {
p_6611 = GetI(GetC(g_6613, "p", ref _ic6614[3286]), 0);
PushC(@out_6610, ref _mc6615[758], p_6611);
} else {
if (SEqS(GetC(g_6613, "c", ref _ic6614[3287]), "Q")) {
V a_6616 = default;
V b_6617 = default;
{ V _t6618 = GetC(g_6613, "p", ref _ic6614[3288]);
{ V _t6619 = ListOf(_t6618);
{ V _t6620 = GetIdx(_t6619, 0D);
a_6616 = _t6620; }
{ V _t6621 = GetIdx(_t6619, 1D);
b_6617 = _t6621; }
} }
{
double i_6622 = 0;
i_6622 = 1D;
while (true) {
if (!(Le(((V)(i_6622)), n_6608))) break;
double t_6624 = 0;
double m_6625 = 0;
t_6624 = (i_6622 / ToNum(n_6608));
m_6625 = (1D - t_6624);
PushC(@out_6610, ref _mc6615[759], Arr(((V)(((((m_6625 * m_6625) * ToNum(GetI(p_6611, 0))) + (((2D * m_6625) * t_6624) * ToNum(GetI(a_6616, 0)))) + ((t_6624 * t_6624) * ToNum(GetI(b_6617, 0)))))), ((V)(((((m_6625 * m_6625) * ToNum(GetI(p_6611, 1))) + (((2D * m_6625) * t_6624) * ToNum(GetI(a_6616, 1)))) + ((t_6624 * t_6624) * ToNum(GetI(b_6617, 1))))))));
i_6622++;
}
}
p_6611 = b_6617;
} else {
if (SEqS(GetC(g_6613, "c", ref _ic6614[3289]), "C")) {
V a_6626 = default;
V b_6627 = default;
V c_6628 = default;
{ V _t6629 = GetC(g_6613, "p", ref _ic6614[3290]);
{ V _t6630 = ListOf(_t6629);
{ V _t6631 = GetIdx(_t6630, 0D);
a_6626 = _t6631; }
{ V _t6632 = GetIdx(_t6630, 1D);
b_6627 = _t6632; }
{ V _t6633 = GetIdx(_t6630, 2D);
c_6628 = _t6633; }
} }
{
double i_6634 = 0;
i_6634 = 1D;
while (true) {
if (!(Le(((V)(i_6634)), n_6608))) break;
double t_6636 = 0;
double m_6637 = 0;
t_6636 = (i_6634 / ToNum(n_6608));
m_6637 = (1D - t_6636);
PushC(@out_6610, ref _mc6615[760], Arr(((V)(((((((m_6637 * m_6637) * m_6637) * ToNum(GetI(p_6611, 0))) + ((((3D * m_6637) * m_6637) * t_6636) * ToNum(GetI(a_6626, 0)))) + ((((3D * m_6637) * t_6636) * t_6636) * ToNum(GetI(b_6627, 0)))) + (((t_6636 * t_6636) * t_6636) * ToNum(GetI(c_6628, 0)))))), ((V)(((((((m_6637 * m_6637) * m_6637) * ToNum(GetI(p_6611, 1))) + ((((3D * m_6637) * m_6637) * t_6636) * ToNum(GetI(a_6626, 1)))) + ((((3D * m_6637) * t_6636) * t_6636) * ToNum(GetI(b_6627, 1)))) + (((t_6636 * t_6636) * t_6636) * ToNum(GetI(c_6628, 1))))))));
i_6634++;
}
}
p_6611 = c_6628;
}
}
}
}
}
return @out_6610;
return default;
}, 2, "", true);
hull_30 = Fn(Natives.HullFn, 1, "hull", true);
closedD_31 = Fn((V _arrowThis6645, int _argc6638, V P_6644, V _a6641, V _a6642, V _a6643, V[] _rest6639) => {
V n_6646 = default;
JsStrBuf s_6647 = null;
n_6646 = GetLen(P_6644);
if (LtN(n_6646, 3D)) {
return ((V)(""));
}
s_6647 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H400(ToNum(GetI(GetI(P_6644, 0), 0)))).S(" ").N(H400(ToNum(GetI(GetI(P_6644, 0), 1)))).End());
{
double i_6648 = 0;
i_6648 = 0D;
while (true) {
if (!(Lt(((V)(i_6648)), n_6646))) break;
V p0_6650 = default;
V p1_6651 = default;
V p2_6652 = default;
V p3_6653 = default;
p0_6650 = GetIdx(P_6644, (ToNum(Add(((V)((i_6648 - 1D))), n_6646)) % ToNum(n_6646)));
p1_6651 = GetIdx(P_6644, i_6648);
p2_6652 = GetIdx(P_6644, ((i_6648 + 1D) % ToNum(n_6646)));
p3_6653 = GetIdx(P_6644, ((i_6648 + 2D) % ToNum(n_6646)));
s_6647.S(" C").N(H400(ToNum(Add(GetI(p1_6651, 0), ((V)(((ToNum(GetI(p2_6652, 0)) - ToNum(GetI(p0_6650, 0))) / 6D))))))).S(" ").N(H400(ToNum(Add(GetI(p1_6651, 1), ((V)(((ToNum(GetI(p2_6652, 1)) - ToNum(GetI(p0_6650, 1))) / 6D))))))).S(" ").N(H400((ToNum(GetI(p2_6652, 0)) - ((ToNum(GetI(p3_6653, 0)) - ToNum(GetI(p1_6651, 0))) / 6D)))).S(" ").N(H400((ToNum(GetI(p2_6652, 1)) - ((ToNum(GetI(p3_6653, 1)) - ToNum(GetI(p1_6651, 1))) / 6D)))).S(" ").N(H400(ToNum(GetI(p2_6652, 0)))).S(" ").N(H400(ToNum(GetI(p2_6652, 1))));
i_6648++;
}
}
return ((V)(string.Concat(s_6647.Str, "Z")));
return default;
}, 1, "", true);
ellAx_32 = Fn((V _arrowThis6663, int _argc6654, V cx_6660, V cy_6661, V A_6662, V _a6659, V[] _rest6655) => {
double a_6664 = 0;
double b_6665 = 0;
double c_6666 = 0;
double tr_6667 = 0;
double df_6668 = 0;
a_6664 = 0D;
b_6665 = 0D;
c_6666 = 0D;
{
foreach (V _k6669 in new JsIter(A_6662)) {
V v_6670 = default;
v_6670 = _k6669;
a_6664 = (a_6664 + (ToNum(GetI(v_6670, 0)) * ToNum(GetI(v_6670, 0))));
b_6665 = (b_6665 + (ToNum(GetI(v_6670, 0)) * ToNum(GetI(v_6670, 1))));
c_6666 = (c_6666 + (ToNum(GetI(v_6670, 1)) * ToNum(GetI(v_6670, 1))));
}
}
tr_6667 = ((a_6664 + c_6666) / 2D);
df_6668 = System.Math.Sqrt(Max(0D, ((((a_6664 - c_6666) * (a_6664 - c_6666)) / 4D) + (b_6665 * b_6665))));
return Call(ellS_22, V.Undef, cx_6660, cy_6661, ((V)(System.Math.Sqrt((tr_6667 + df_6668)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_6667 - df_6668))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_6665), (a_6664 - c_6666))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
ellAx1_33 = Fn((V _arrowThis6680, int _argc6671, V cx_6677, V cy_6678, V A_6679, V _a6676, V[] _rest6672) => {
double a_6681 = 0;
double b_6682 = 0;
double c_6683 = 0;
double tr_6684 = 0;
double df_6685 = 0;
a_6681 = 0D;
b_6682 = 0D;
c_6683 = 0D;
{
double i_6686 = 0;
i_6686 = 0D;
while (true) {
if (!(Lt(((V)(i_6686)), GetLen(A_6679)))) break;
V v_6688 = default;
v_6688 = GetIdx(A_6679, i_6686);
a_6681 = (a_6681 + (ToNum(GetI(v_6688, 0)) * ToNum(GetI(v_6688, 0))));
b_6682 = (b_6682 + (ToNum(GetI(v_6688, 0)) * ToNum(GetI(v_6688, 1))));
c_6683 = (c_6683 + (ToNum(GetI(v_6688, 1)) * ToNum(GetI(v_6688, 1))));
i_6686++;
}
}
tr_6684 = ((a_6681 + c_6683) / 2D);
df_6685 = System.Math.Sqrt(Max(0D, ((((a_6681 - c_6683) * (a_6681 - c_6683)) / 4D) + (b_6682 * b_6682))));
return Call(ellS1_24, V.Undef, cx_6677, cy_6678, ((V)(System.Math.Sqrt((tr_6684 + df_6685)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_6684 - df_6685))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_6682), (a_6681 - c_6683))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
earSec_34 = Fn((V _arrowThis6697, int _argc6689, V e_6695, V poly_6696, V _a6693, V _a6694, V[] _rest6690) => {
MC[] _mc6725 = _mc;
IC[] _ic6709 = _ic;
V px_6698 = default;
V py_6699 = default;
V ux_6700 = default;
V uy_6701 = default;
double nx_6702 = 0;
V ny_6703 = default;
V A_6704 = default;
V amax_6705 = default;
double amin_6706 = 0;
V secs_6707 = default;
{ V _t6708 = GetC(e_6695, "pivot", ref _ic6709[3291]);
{ V _t6710 = ListOf(_t6708);
{ V _t6711 = GetIdx(_t6710, 0D);
px_6698 = _t6711; }
{ V _t6712 = GetIdx(_t6710, 1D);
py_6699 = _t6712; }
} }
ux_6700 = GetC(e_6695, "ux", ref _ic6709[3292]);
uy_6701 = GetC(e_6695, "uy", ref _ic6709[3293]);
nx_6702 = (-ToNum(uy_6701));
ny_6703 = ux_6700;
A_6704 = InvokeC(poly_6696, "map", ref _mc6725[761], FnTup((V _arrowThis6724, int _argc6713, V _a6715, V _a6716, V _a6717, V _a6718, V[] _rest6714) => {
V x_6721 = default;
V y_6723 = default;
{ V _t6719 = ListOf(_a6715);
{ V _t6720 = GetIdx(_t6719, 0D);
x_6721 = _t6720; }
{ V _t6722 = GetIdx(_t6719, 1D);
y_6723 = _t6722; }
}
return new Tup(((V)((((ToNum(x_6721) - ToNum(px_6698)) * ToNum(ux_6700)) + ((ToNum(y_6723) - ToNum(py_6699)) * ToNum(uy_6701))))), ((V)((((ToNum(x_6721) - ToNum(px_6698)) * nx_6702) + ((ToNum(y_6723) - ToNum(py_6699)) * ToNum(ny_6703))))));
}, 1, "", true));
amax_6705 = InvokeSpread(GV("Math", ref _ic6709[3294]), "max", new ArrBuilder().Spread(InvokeC(A_6704, "map", ref _mc6725[762], Fn((V _arrowThis6733, int _argc6726, V a_6732, V _a6729, V _a6730, V _a6731, V[] _rest6727) => {
return GetI(a_6732, 0);
}, 1, "", true))).V);
amin_6706 = Max(ToNum(InvokeSpread(GV("Math", ref _ic6709[3295]), "min", new ArrBuilder().Spread(InvokeC(A_6704, "map", ref _mc6725[763], Fn((V _arrowThis6741, int _argc6734, V a_6740, V _a6737, V _a6738, V _a6739, V[] _rest6735) => {
return GetI(a_6740, 0);
}, 1, "", true))).V)), (-4D));
secs_6707 = Arr();
{
double i_6742 = 0;
i_6742 = 0D;
while (true) {
if (!((i_6742 <= 13D))) break;
double a_6744 = 0;
double lo_6745 = 0;
double hi_6746 = 0;
double hw_6747 = 0;
double tc_6748 = 0;
double s_6749 = 0;
a_6744 = (amin_6706 + ((((ToNum(amax_6705) - amin_6706) - 0.5) * i_6742) / 13D));
lo_6745 = 1000000000D;
hi_6746 = (-1000000000D);
{
double j_6750 = 0;
j_6750 = 0D;
while (true) {
if (!(Lt(((V)(j_6750)), GetLen(A_6704)))) break;
V p_6752 = default;
V q_6753 = default;
p_6752 = GetIdx(A_6704, j_6750);
q_6753 = GetIdx(A_6704, ((j_6750 + 1D) % ToNum(GetLen(A_6704))));
if (((((ToNum(GetI(p_6752, 0)) - a_6744) * (ToNum(GetI(q_6753, 0)) - a_6744)) <= 0D) && !SEq(GetI(p_6752, 0), GetI(q_6753, 0)))) {
V t_6754 = default;
t_6754 = Add(GetI(p_6752, 1), ((V)((((ToNum(GetI(q_6753, 1)) - ToNum(GetI(p_6752, 1))) * (a_6744 - ToNum(GetI(p_6752, 0)))) / (ToNum(GetI(q_6753, 0)) - ToNum(GetI(p_6752, 0)))))));
lo_6745 = Min(lo_6745, ToNum(t_6754));
hi_6746 = Max(hi_6746, ToNum(t_6754));
}
j_6750++;
}
}
if ((lo_6745 > hi_6746)) {
goto _cont6743;
}
hw_6747 = Max(0.8, ((hi_6746 - lo_6745) / 2D));
tc_6748 = ((hi_6746 + lo_6745) / 2D);
s_6749 = H396((a_6744 / ToNum(amax_6705)), 0D, 1D);
PushC(secs_6707, ref _mc6725[764], Lit(ref _sh[181], _ln[181], ((V)(s_6749)), Add(Add(px_6698, ((V)((a_6744 * ToNum(ux_6700))))), ((V)((tc_6748 * nx_6702)))), Add(Add(py_6699, ((V)((a_6744 * ToNum(uy_6701))))), ((V)((tc_6748 * ToNum(ny_6703))))), ((V)(hw_6747)), ((V)(Max(0.8, ((hw_6747 * 0.55) * (0.3 + (0.7 * H394(((s_6749 - 0.1) / 0.4))))))))));
_cont6743: ;
i_6742++;
}
}
return Lit(ref _sh[182], _ln[182], secs_6707, amax_6705, ((V)(nx_6702)), ny_6703);
return default;
}, 2, "", true);
mk_35 = Fn((V _arrowThis6764, int _argc6755, V tag_6761, V at_6762, V par_6763, V _a6760, V[] _rest6756) => {
MC[] _mc6767 = _mc;
IC[] _ic6766 = _ic;
V e_6765 = default;
e_6765 = InvokeC(GV("document", ref _ic6766[3296]), "createElementNS", ref _mc6767[765], NS_10, tag_6761);
{
foreach (V _k6768 in ForInKeys(at_6762)) {
V k_6769 = default;
k_6769 = _k6768;
InvokeC(e_6765, "setAttribute", ref _mc6767[766], k_6769, GetK(at_6762, k_6769));
}
}
if (Truthy(par_6763)) {
InvokeC(par_6763, "appendChild", ref _mc6767[767], e_6765);
}
return e_6765;
return default;
}, 3, "", true);
star4_36 = Fn((V _arrowThis6779, int _argc6770, V x_6776, V y_6777, V r_6778, V _a6775, V[] _rest6771) => {
return ((V)(JsStrBuf.Begin().S("M").N(H400(ToNum(x_6776))).S(" ").N(H400((ToNum(y_6777) - ToNum(r_6778)))).S(" Q").N(H400(ToNum(x_6776))).S(" ").N(H400(ToNum(y_6777))).S(" ").N(H400(ToNum(Add(x_6776, r_6778)))).S(" ").N(H400(ToNum(y_6777))).S(" Q").N(H400(ToNum(x_6776))).S(" ").N(H400(ToNum(y_6777))).S(" ").N(H400(ToNum(x_6776))).S(" ").N(H400(ToNum(Add(y_6777, r_6778)))).S(" Q").N(H400(ToNum(x_6776))).S(" ").N(H400(ToNum(y_6777))).S(" ").N(H400((ToNum(x_6776) - ToNum(r_6778)))).S(" ").N(H400(ToNum(y_6777))).S(" Q").N(H400(ToNum(x_6776))).S(" ").N(H400(ToNum(y_6777))).S(" ").N(H400(ToNum(x_6776))).S(" ").N(H400((ToNum(y_6777) - ToNum(r_6778)))).S("Z").End()));
}, 3, "", true);
DEFS_37 = Lit(ref _sh[189], _ln[189], Lit(ref _sh[188], _ln[188], ((V)(95.5)), ((V)(17D)), Arr(((V)(50D)), ((V)(46D)), ((V)(29D))), Arr(((V)(50D)), ((V)(73D))), Lit(ref _sh[183], _ln[183], ((V)("#e59a58")), ((V)("#ffb8c6")), ((V)("#ffb3c1")), ((V)("#fff1e2")), ((V)("#e8798f")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("#a86a3a")), ((V)("#e08e48")), ((V)("#f0aa6a")), Arr(((V)("#ffe4c0")), ((V)("#f8b77a")), ((V)("#d98a4a")))), Arr(((V)(50D)), ((V)(78D)), ((V)(22D)), ((V)(13D))), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Lit(ref _sh[184], _ln[184], ((V)((-1D))), Arr(((V)(34D)), ((V)(30D))), Arr(((V)(26D)), ((V)(9D))), ((V)("M22 36 Q20 8 30 10 Q38 14 46 24 Z")), ((V)("M28 28 Q28 16 32 16 Q36 18 40 24 Z"))), Lit(ref _sh[185], _ln[185], ((V)(1D)), Arr(((V)(66D)), ((V)(30D))), Arr(((V)(74D)), ((V)(9D))), ((V)("M78 36 Q80 8 70 10 Q62 14 54 24 Z")), ((V)("M72 28 Q72 16 68 16 Q64 18 60 24 Z")))), Arr(Lit(ref _sh[186], _ln[186], ((V)((-1D))), Arr(((V)(30.6)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)(20D))), Arr(((V)(33.2)), ((V)(68.6)))), Lit(ref _sh[187], _ln[187], ((V)(1D)), Arr(((V)(69.4)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)((-20D)))), Arr(((V)(66.8)), ((V)(68.6))))), Arr(Arr(((V)(52D)), ((V)(86D))), Arr(((V)(74D)), ((V)(92D))), Arr(((V)(92D)), ((V)(82D))), Arr(((V)(88D)), ((V)(66D)))), Arr(Arr(((V)(38D)), ((V)(47D))), Arr(((V)(62D)), ((V)(47D)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(81D)), ((V)((-18D)))), Arr(((V)(51D)), ((V)(90D)), ((V)((-35D)))), Arr(((V)(80D)), ((V)(94D)), ((V)((-36D)))), Arr(((V)(90D)), ((V)(71D)), ((V)((-26D))))), Arr(((V)("M36 55 Q27 52.5 18 52")), ((V)("M36 58 Q27 58.5 18 60")), ((V)("M64 55 Q73 52.5 82 52")), ((V)("M64 58 Q73 58.5 82 60"))), ((V)("M44 18 L45 24 M56 18 L55 24")), ((V)("M43 21 L44 28 M50 19 L50 27 M57 21 L56 28"))));
SetC(DEFS_37, "biscuit", NewObj(33).Put("G", ((V)(95.5))).Put("top", ((V)(16D))).Put("head", Arr(((V)(50D)), ((V)(44D)), ((V)(28D)))).Put("neck", Arr(((V)(50D)), ((V)(71D)))).Put("c", Lit(ref _sh[190], _ln[190], ((V)("#e8a45a")), ((V)("#e2a056")), ((V)("#7a4a2a")), ((V)("#c98a50")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#efae62")), Arr(((V)("#ffe2b8")), ((V)("#f2b56c")), ((V)("#d48a3e"))), Arr(((V)("#c98a50")), ((V)("#a8693a")), ((V)("#7c4724"))), ((V)("#ffe2b8")))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("#fff3e0")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[191], _ln[191], ((V)((-1D))), (true ? V.True : V.False), Arr(((V)(19D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)(14D))), Arr(((V)(27D)), ((V)(30D))), Arr(((V)(15D)), ((V)(58D))), ((V)("M28 26 Q14 22 10 36 Q8 52 18 60 Q24 62 26 54 Q26 40 32 32Z"))), Lit(ref _sh[192], _ln[192], ((V)(1D)), (true ? V.True : V.False), Arr(((V)(81D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)((-14D)))), Arr(((V)(73D)), ((V)(30D))), Arr(((V)(85D)), ((V)(58D))), ((V)("M72 26 Q86 22 90 36 Q92 52 82 60 Q76 62 74 54 Q74 40 68 32Z"))))).Put("arms", Arr(Lit(ref _sh[193], _ln[193], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[194], _ln[194], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("tailW", ((V)(6D))).Put("tailRoot", Arr(Arr(((V)(62D)), ((V)(86D))), Arr(((V)(67D)), ((V)(83D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51D)), ((V)(79D)), ((V)((-31D)))), Arr(((V)(60D)), ((V)(74D)), ((V)((-34D)))), Arr(((V)(71D)), ((V)(62D)), ((V)((-27D)))))).Put("tailWag", ((V)(1.7))).Put("tailK", ((V)(8D))).Put("tailTaper", Arr(((V)(0.86)), ((V)(0.36)))).Put("tailShade", ((V)("#c9873f"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("faceExtra", Arr(Lit(ref _sh[195], _ln[195], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[196], _ln[196], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)("M44 22 Q50 18 56 22"))).Put("collar", Lit(ref _sh[198], _ln[198], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#ff6f86")), Lit(ref _sh[197], _ln[197], ((V)(64D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#c8445d")), ((V)("#ff9cb0"))))).Put("tag", Lit(ref _sh[199], _ln[199], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#ffd84a")))).V, ref _ic6170[3297]);
SetC(DEFS_37, "waffles", NewObj(34).Put("G", ((V)(95.5))).Put("top", ((V)(15D))).Put("head", Arr(((V)(50D)), ((V)(46D)), ((V)(30D)), ((V)(26.5)))).Put("neck", Arr(((V)(50D)), ((V)(72D)))).Put("c", Lit(ref _sh[200], _ln[200], ((V)("#e8953e")), ((V)("#e0903c")), ((V)("#fff1de")), ((V)("#ffd29a")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#eda052")), Arr(((V)("#ffd29a")), ((V)("#e8953e")), ((V)("#b86424"))), ((V)("#ffd29a")))).Put("grads", Lit(ref _sh[201], _ln[201], Arr(Arr(((V)("0")), ((V)("#fffaf2"))), Arr(((V)("0.6")), ((V)("#fff1de"))), Arr(((V)("1")), ((V)("#f0d9b8")))))).Put("headD", ((V)("M50 20 Q57.38 14.9 61.86 21.98 Q71 19.63 71.92 27.62 Q81.44 28.38 78.64 36.05 Q87.08 39.81 81 46 Q87.08 52.19 78.64 55.95 Q81.44 63.62 71.92 64.38 Q71 72.37 61.86 70.02 Q57.38 77.1 50 72 Q42.62 77.1 38.14 70.02 Q29 72.37 28.08 64.38 Q18.56 63.62 21.36 55.95 Q12.92 52.19 19 46 Q12.92 39.81 21.36 36.05 Q18.56 28.38 28.08 27.62 Q29 19.63 38.14 21.98 Q42.62 14.9 50 20Z"))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("url(#wcr)")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[202], _ln[202], ((V)((-1D))), Arr(((V)(33D)), ((V)(34D))), Arr(((V)(28D)), ((V)(7D))), ((V)("M24 40 Q18 14 28 6 Q40 14 42 34Z"))), Lit(ref _sh[203], _ln[203], ((V)(1D)), Arr(((V)(67D)), ((V)(34D))), Arr(((V)(72D)), ((V)(7D))), ((V)("M76 40 Q82 14 72 6 Q60 14 58 34Z"))))).Put("arms", Arr(Lit(ref _sh[204], _ln[204], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[205], _ln[205], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(50D)), ((V)(79D)), ((V)((-22.5)))), Arr(((V)(51D)), ((V)(77D)), ((V)((-25.5)))), Arr(((V)(52.5)), ((V)(74D)), ((V)((-26.5)))))).Put("tailWag", ((V)(1.9))).Put("tailK", ((V)(8.5))).Put("tailTaper", Arr(((V)(0.92)), ((V)(0.78)))).Put("tailShade", ((V)("#b86424"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("tufts", Arr(Lit(ref _sh[206], _ln[206], Arr(((V)(26D)), ((V)(58D))), ((V)("M26 49 Q29.06 46.57 30.5 50.21 Q34.37 49.63 33.79 53.5 Q37.43 54.94 35 58 Q37.43 61.06 33.79 62.5 Q34.37 66.37 30.5 65.79 Q29.06 69.43 26 67 Q22.94 69.43 21.5 65.79 Q17.63 66.37 18.21 62.5 Q14.57 61.06 17 58 Q14.57 54.94 18.21 53.5 Q17.63 49.63 21.5 50.21 Q22.94 46.57 26 49Z"))), Lit(ref _sh[207], _ln[207], Arr(((V)(74D)), ((V)(58D))), ((V)("M74 49 Q77.06 46.57 78.5 50.21 Q82.37 49.63 81.79 53.5 Q85.43 54.94 83 58 Q85.43 61.06 81.79 62.5 Q82.37 66.37 78.5 65.79 Q77.06 69.43 74 67 Q70.94 69.43 69.5 65.79 Q65.63 66.37 66.21 62.5 Q62.57 61.06 65 58 Q62.57 54.94 66.21 53.5 Q65.63 49.63 69.5 50.21 Q70.94 46.57 74 49Z"))))).Put("faceExtra", Arr(Lit(ref _sh[208], _ln[208], ((V)("M50 30 Q54.77 28.38 57 30.8 Q63.02 30.42 62.12 33 Q67.79 33.96 64 36 Q67.79 38.04 62.12 39 Q63.02 41.58 57 41.2 Q54.77 43.62 50 42 Q45.23 43.62 43 41.2 Q36.98 41.58 37.88 39 Q32.21 38.04 36 36 Q32.21 33.96 37.88 33 Q36.98 30.42 43 30.8 Q45.23 28.38 50 30Z")), ((V)("url(#wcr)")), ((V)(0.85))), Lit(ref _sh[209], _ln[209], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[210], _ln[210], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))), Lit(ref _sh[211], _ln[211], ((V)("M47.5 61 Q50 67 52.5 61Z")), ((V)("#ff7f96"))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)(""))).Put("collar", Lit(ref _sh[213], _ln[213], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#b86424")), Lit(ref _sh[212], _ln[212], ((V)(66D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#7e3f12")), ((V)("#d9894a")), ((V)("#f2c48c"))))).Put("tag", Lit(ref _sh[214], _ln[214], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#fff8ee")), Arr(((V)("#ffffff")), ((V)("#efece6")), ((V)("#b3ada2")), ((V)("#8a8478"))))).V, ref _ic6170[3298]);
SetC(DEFS_37, "truffle", Lit(ref _sh[224], _ln[224], ((V)(95.5)), ((V)(21D)), Arr(((V)(50D)), ((V)(47D)), ((V)(30D)), ((V)(26D))), Arr(((V)(50D)), ((V)(72D))), Lit(ref _sh[215], _ln[215], ((V)("#f095ad")), ((V)("#f4a3b8")), ((V)("#d9718f")), ((V)("#f59ab2")), ((V)("#ff9fb6")), ((V)("#b8506e")), ((V)("#ff7f9a")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#ffb3c6")), Arr(((V)("#ffe6ec")), ((V)("#ffb8c8")), ((V)("#ee8aa6")))), Lit(ref _sh[216], _ln[216], Arr(Arr(((V)("0")), ((V)("#fff6f8"))), Arr(((V)("0.6")), ((V)("#ffe2ea"))), Arr(((V)("1")), ((V)("#f7c3d1"))))), Arr(((V)(50D)), ((V)(77D)), ((V)(23D)), ((V)(15.5))), Arr(((V)(50D)), ((V)(80D)), ((V)(14D)), ((V)(10D)), ((V)("url(#pcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Arr(((V)(0D)), ((V)(3.2)), ((V)(5.6)), ((V)(1.6)))), Arr(Lit(ref _sh[217], _ln[217], ((V)((-1D))), Arr(((V)(32D)), ((V)(30D))), Arr(((V)(27D)), ((V)(13.5))), ((V)("M25 33 Q16 16 28 13 Q38 16 39 27 Z")), ((V)("M27 28 Q22 18 29 17 Q35 19 35 26 Z"))), Lit(ref _sh[218], _ln[218], ((V)(1D)), Arr(((V)(68D)), ((V)(30D))), Arr(((V)(73D)), ((V)(13.5))), ((V)("M75 33 Q84 16 72 13 Q62 16 61 27 Z")), ((V)("M73 28 Q78 18 71 17 Q65 19 65 26 Z")))), Arr(Lit(ref _sh[219], _ln[219], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[220], _ln[220], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3))))), Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D)))), Arr(Arr(((V)(37D)), ((V)(43.5))), Arr(((V)(63D)), ((V)(43.5)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51.5)), ((V)(79D)), ((V)((-24D)))), Arr(((V)(58D)), ((V)(77D)), ((V)((-28D)))), Arr(((V)(66D)), ((V)(76D)), ((V)((-27D)))), Arr(((V)(73D)), ((V)(75D)), ((V)((-24D)))), Arr(((V)(78D)), ((V)(72D)), ((V)((-21D)))), Arr(((V)(79.5)), ((V)(68.5)), ((V)((-19.5)))), Arr(((V)(77D)), ((V)(66.5)), ((V)((-19.5)))), Arr(((V)(74.5)), ((V)(68D)), ((V)((-20.5)))), Arr(((V)(75.5)), ((V)(71D)), ((V)((-21.5)))), Arr(((V)(78D)), ((V)(71.5)), ((V)((-21D))))), ((V)(1.3)), ((V)(2.1)), Arr(((V)(1D)), ((V)(0.78))), ((V)("#d9718f")), Arr(((V)(50D)), ((V)(56D)), ((V)(10D)), ((V)(7D))), V.Null, Arr(((V)(50D)), ((V)(64.6)), ((V)(4.6))), Arr(Arr(((V)(27D)), ((V)(54D))), Arr(((V)(73D)), ((V)(54D)))), Arr(Lit(ref _sh[221], _ln[221], ((V)("M44.60 56.00 C44.60 54.62 45.36 53.50 46.30 53.50 C47.24 53.50 48.00 54.62 48.00 56.00 C48.00 57.38 47.24 58.50 46.30 58.50 C45.36 58.50 44.60 57.38 44.60 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[222], _ln[222], ((V)("M52.00 56.00 C52.00 54.62 52.76 53.50 53.70 53.50 C54.64 53.50 55.40 54.62 55.40 56.00 C55.40 57.38 54.64 58.50 53.70 58.50 C52.76 58.50 52.00 57.38 52.00 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[223], _ln[223], ((V)("M44.50 52.60 C44.50 51.99 45.84 51.50 47.50 51.50 C49.16 51.50 50.50 51.99 50.50 52.60 C50.50 53.21 49.16 53.70 47.50 53.70 C45.84 53.70 44.50 53.21 44.50 52.60Z")), ((V)("#ffffff")), ((V)(0.45)))), Arr(), ((V)("")), ((V)(""))), ref _ic6170[3299]);
SetC(DEFS_37, "ribbit", Lit(ref _sh[237], _ln[237], ((V)(95.5)), ((V)(19D)), Arr(((V)(50D)), ((V)(46D)), ((V)(34D)), ((V)(27D))), Arr(((V)(50D)), ((V)(70D))), Lit(ref _sh[225], _ln[225], ((V)("#b9e88e")), ((V)("#9fdb66")), ((V)("#fff2b8")), ((V)("#3f7a26")), ((V)("#ff4f86")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#9fdb66")), Arr(((V)("#ecffc6")), ((V)("#9fdb66")), ((V)("#5fa63a")))), Lit(ref _sh[226], _ln[226], Arr(Arr(((V)("0")), ((V)("#fffbe2"))), Arr(((V)("0.6")), ((V)("#fff2b8"))), Arr(((V)("1")), ((V)("#f2dc8c"))))), Arr(((V)(50D)), ((V)(78D)), ((V)(23D)), ((V)(15D))), Arr(((V)(50D)), ((V)(81D)), ((V)(15D)), ((V)(10D)), ((V)("url(#fcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(34D)), ((V)(90D))), Arr(((V)(66D)), ((V)(90D)))), Arr(((V)(10.5)), ((V)(5D)), ((V)(8D))), Arr(Arr(((V)((-5D))), ((V)(3.2)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(0D)), ((V)(4D)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(5D)), ((V)(3.2)), ((V)(2.3)), ((V)(2.1)))), Arr(Lit(ref _sh[227], _ln[227], Arr(((V)(33D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M21.00 31.00 C21.00 24.37 26.37 19.00 33.00 19.00 C39.63 19.00 45.00 24.37 45.00 31.00 C45.00 37.63 39.63 43.00 33.00 43.00 C26.37 43.00 21.00 37.63 21.00 31.00Z")), ((V)("url(#g)"))), Lit(ref _sh[228], _ln[228], Arr(((V)(67D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M55.00 31.00 C55.00 24.37 60.37 19.00 67.00 19.00 C73.63 19.00 79.00 24.37 79.00 31.00 C79.00 37.63 73.63 43.00 67.00 43.00 C60.37 43.00 55.00 37.63 55.00 31.00Z")), ((V)("url(#g)")))), (true ? V.True : V.False), Arr(), Arr(Lit(ref _sh[229], _ln[229], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)(15D))), Arr(((V)(33.1)), ((V)(69.5)))), Lit(ref _sh[230], _ln[230], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(66.9)), ((V)(69.5))))), Arr(Arr(((V)(33.5)), ((V)(32D))), Arr(((V)(66.5)), ((V)(32D)))), ((V)(5.6)), V.Null, V.Null, Arr(((V)(50D)), ((V)(52.4)), ((V)(3.8))), Arr(Arr(((V)(26D)), ((V)(56D))), Arr(((V)(74D)), ((V)(56D)))), Arr(Lit(ref _sh[231], _ln[231], ((V)("M41.80 37.00 C41.80 35.78 42.78 34.80 44.00 34.80 C45.22 34.80 46.20 35.78 46.20 37.00 C46.20 38.22 45.22 39.20 44.00 39.20 C42.78 39.20 41.80 38.22 41.80 37.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[232], _ln[232], ((V)("M55.40 38.50 C55.40 37.62 56.12 36.90 57.00 36.90 C57.88 36.90 58.60 37.62 58.60 38.50 C58.60 39.38 57.88 40.10 57.00 40.10 C56.12 40.10 55.40 39.38 55.40 38.50Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[233], _ln[233], ((V)("M21.20 48.00 C21.20 47.01 22.01 46.20 23.00 46.20 C23.99 46.20 24.80 47.01 24.80 48.00 C24.80 48.99 23.99 49.80 23.00 49.80 C22.01 49.80 21.20 48.99 21.20 48.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[234], _ln[234], ((V)("M75.00 47.00 C75.00 45.90 75.90 45.00 77.00 45.00 C78.10 45.00 79.00 45.90 79.00 47.00 C79.00 48.10 78.10 49.00 77.00 49.00 C75.90 49.00 75.00 48.10 75.00 47.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[235], _ln[235], ((V)("M45.60 47.00 C45.60 46.50 46.00 46.10 46.50 46.10 C47.00 46.10 47.40 46.50 47.40 47.00 C47.40 47.50 47.00 47.90 46.50 47.90 C46.00 47.90 45.60 47.50 45.60 47.00Z")), ((V)("#3f7a26"))), Lit(ref _sh[236], _ln[236], ((V)("M52.60 47.00 C52.60 46.50 53.00 46.10 53.50 46.10 C54.00 46.10 54.40 46.50 54.40 47.00 C54.40 47.50 54.00 47.90 53.50 47.90 C53.00 47.90 52.60 47.50 52.60 47.00Z")), ((V)("#3f7a26")))), Arr(), ((V)("")), ((V)(""))), ref _ic6170[3300]);
REST_38 = NewObj(53).Put("sblur", ((V)(0D))).Put("x", ((V)(0D))).Put("lift", ((V)(0D))).Put("tilt", ((V)(0D))).Put("sq", ((V)(0D))).Put("lean", ((V)(0D))).Put("bend", ((V)(0D))).Put("spin", ((V)(0D))).Put("turn", ((V)(0D))).Put("hyaw", ((V)(0D))).Put("twist", ((V)(0D))).Put("pitch", ((V)(0D))).Put("htilt", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("earL", ((V)(0D))).Put("earR", ((V)(0D))).Put("wag", ((V)(0D))).Put("curl", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).Put("close", ((V)(0D))).Put("sl", ((V)(0D))).Put("winkL", ((V)(0D))).Put("winkR", ((V)(0D))).Put("hap", ((V)(0D))).Put("wide", ((V)(0D))).Put("smile", ((V)(0D))).Put("open", ((V)(0D))).Put("mw", ((V)(1D))).Put("frown", ((V)(0D))).Put("blush", ((V)(0D))).Put("hLx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hLz", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hRy", ((V)(0D))).Put("hRz", ((V)(0D))).Put("puff", ((V)(0D))).Put("tongue", ((V)(0D))).Put("sqz", ((V)(0D))).Put("cross", ((V)(0D))).Put("teary", ((V)(0D))).Put("red", ((V)(0D))).Put("green", ((V)(0D))).Put("sit", ((V)(0D))).Put("bristle", ((V)(0D))).Put("dbb", ((V)(0D))).Put("dbh", ((V)(0D))).Put("dbs", ((V)(0D))).Put("wsk", ((V)(0D))).V;
AR_39 = Fn((V _arrowThis6787, int _argc6780, V K_6786, V _a6783, V _a6784, V _a6785, V[] _rest6781) => {
return Lit(ref _sh[238], _ln[238], K_6786, K_6786);
}, 1, "", true);
ER_40 = Fn((V _arrowThis6795, int _argc6788, V K_6794, V _a6791, V _a6792, V _a6793, V[] _rest6789) => {
return Lit(ref _sh[239], _ln[239], K_6794, K_6794);
}, 1, "", true);
STATES_41 = Lit(ref _sh[250], _ln[250], Lit(ref _sh[241], _ln[241], ((V)(8400D)), (true ? V.True : V.False), Lit(ref _sh[240], _ln[240], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(4200D)), ((V)(0.012)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(0.9)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.9))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(1.4)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-1.4))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(9D)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-9D))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(5200D)), ((V)(0D))), Arr(((V)(5280D)), ((V)((-9D))), ((V)("o"))), Arr(((V)(5420D)), ((V)(4D)), ((V)("io"))), Arr(((V)(5600D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[243], _ln[243], ((V)(6000D)), Arr(Arr(((V)(1950D)), ((V)("blink"))), Arr(((V)(4500D)), ((V)("blink")))), Lit(ref _sh[242], _ln[242], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-1D))), ((V)("o"))), Arr(((V)(1700D)), ((V)((-1D)))), Arr(((V)(1880D)), ((V)(1D)), ((V)("io"))), Arr(((V)(3200D)), ((V)(1D))), Arr(((V)(3380D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(0D))), Arr(((V)(3580D)), ((V)((-1D))), ((V)("o"))), Arr(((V)(4400D)), ((V)((-1D)))), Arr(((V)(4580D)), ((V)(0.8)), ((V)("io"))), Arr(((V)(5200D)), ((V)(0.8))), Arr(((V)(5400D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(850D)), ((V)((-0.97))), ((V)("io"))), Arr(((V)(1050D)), ((V)((-0.9))), ((V)("io"))), Arr(((V)(1950D)), ((V)((-0.9)))), Arr(((V)(2550D)), ((V)(0.97)), ((V)("io"))), Arr(((V)(2750D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(3300D)), ((V)(0.9))), Arr(((V)(3750D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(3950D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(3450D)), ((V)(0D))), Arr(((V)(3950D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(4450D)), ((V)(0.7))), Arr(((V)(4950D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(5250D)), ((V)((-0.5)))), Arr(((V)(5800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(900D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(1950D)), ((V)((-4D)))), Arr(((V)(2600D)), ((V)(4D)), ((V)("io"))), Arr(((V)(3300D)), ((V)(4D))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0D))), Arr(((V)(950D)), ((V)((-1.5))), ((V)("io"))), Arr(((V)(1950D)), ((V)((-1.5)))), Arr(((V)(2650D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(3300D)), ((V)(1.5))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(3450D)), ((V)(0D))), Arr(((V)(3950D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4450D)), ((V)((-0.04)))), Arr(((V)(4950D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(5250D)), ((V)(0.03))), Arr(((V)(5800D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(850D)), ((V)(10D)), ((V)("io"))), Arr(((V)(1950D)), ((V)(10D))), Arr(((V)(2550D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1950D)), ((V)(0D))), Arr(((V)(2550D)), ((V)(10D)), ((V)("io"))), Arr(((V)(3300D)), ((V)(10D))), Arr(((V)(3750D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0D))), Arr(((V)(550D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(750D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0D))), Arr(((V)(2200D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3350D)), ((V)(0D))), Arr(((V)(3550D)), ((V)(1.6)), ((V)("o"))), Arr(((V)(3750D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0D))), Arr(((V)(700D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2150D)), ((V)(0D))), Arr(((V)(2350D)), ((V)(2.2)), ((V)("o"))), Arr(((V)(2550D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3500D)), ((V)(0D))), Arr(((V)(3700D)), ((V)(1.6)), ((V)("o"))), Arr(((V)(3900D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[244], _ln[244], ((V)(5400D)), ((V)(1800D)), NewObj(8).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)((-0.05))), ((V)("o"))), Arr(((V)(480D)), ((V)(0.38)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.4)), ((V)("l"))), Arr(((V)(1030D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(1180D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(1340D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(1520D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.85)), ((V)("o"))), Arr(((V)(920D)), ((V)(0.85))), Arr(((V)(1040D)), ((V)(0D)), ((V)("o"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(1D)), ((V)("o"))), Arr(((V)(1500D)), ((V)(1D))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0.45)), ((V)("o"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(980D)), ((V)(0D))), Arr(((V)(1110D)), ((V)(3.5)), ((V)("o"))), Arr(((V)(1240D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_39, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(18D)), ((V)("io"))), Arr(((V)(900D)), ((V)(20D))), Arr(((V)(1050D)), ((V)((-4D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_40, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(12D)), ((V)("io"))), Arr(((V)(900D)), ((V)(14D))), Arr(((V)(1050D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(1000D)), ((V)(0.6))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[245], _ln[245], ((V)(5400D)), Arr(Arr(((V)(1750D)), ((V)("blink"))), Arr(((V)(4450D)), ((V)("blink")))), NewObj(7).Put("spin", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-25D))), ((V)("io"))), Arr(((V)(1450D)), ((V)(375D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(360D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(360D))), Arr(((V)(3200D)), ((V)(335D)), ((V)("io"))), Arr(((V)(4150D)), ((V)(735D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(720D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(900D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3600D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(700D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(1250D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(1600D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(3400D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(3950D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(4300D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(550D)), ((V)(0D))), Arr(((V)(850D)), ((V)(4D)), ((V)("o"))), Arr(((V)(1200D)), ((V)(4D))), Arr(((V)(1450D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3250D)), ((V)(0D))), Arr(((V)(3550D)), ((V)(4D)), ((V)("o"))), Arr(((V)(3900D)), ((V)(4D))), Arr(((V)(4150D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_39, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(750D)), ((V)(35D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(35D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(3450D)), ((V)(35D)), ((V)("o"))), Arr(((V)(4000D)), ((V)(35D))), Arr(((V)(4200D)), ((V)(0D)), ((V)("io")))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(1700D)), ((V)(0.7))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(4400D)), ((V)(0.7))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(1D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(1D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(1D))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[246], _ln[246], ((V)(5700D)), ((V)(1900D)), NewObj(7).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0.24)), ((V)("io"))), Arr(((V)(410D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(640D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(780D)), ((V)((-0.12))), ((V)("i"))), Arr(((V)(820D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(960D)), ((V)((-0.07))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.035)), ((V)("io"))), Arr(((V)(1260D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)(0D))), Arr(((V)(620D)), ((V)(18D)), ((V)("o"))), Arr(((V)(820D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_39, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(460D)), ((V)(38D)), ((V)("o"))), Arr(((V)(700D)), ((V)(26D)), ((V)("io"))), Arr(((V)(830D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_40, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(450D)), ((V)(10D)), ((V)("o"))), Arr(((V)(650D)), ((V)(2D)), ((V)("io"))), Arr(((V)(830D)), ((V)(12D)), ((V)("o"))), Arr(((V)(1000D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io")))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(450D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(850D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(500D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(820D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(430D)), ((V)(0D)), ((V)("io"))), Arr(((V)(800D)), ((V)(0D))), Arr(((V)(840D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[247], _ln[247], ((V)(7200D)), ((V)(2400D)), NewObj(10).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(270D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(600D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(640D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(760D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(860D)), ((V)(0.18)), ((V)("io"))), Arr(((V)(930D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(1140D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(1260D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(1300D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(1440D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)(13D)), ((V)("o"))), Arr(((V)(640D)), ((V)(0D)), ((V)("i"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(13D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("i"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-7D))), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(7D)), ((V)("io"))), Arr(((V)(1360D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(720D)), ((V)(4D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(3D)), ((V)("io"))), Arr(((V)(1380D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_39, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(330D)), ((V)(48D)), ((V)("o"))), Arr(((V)(640D)), ((V)(40D))), Arr(((V)(700D)), ((V)(24D)), ((V)("io"))), Arr(((V)(860D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(990D)), ((V)(48D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(40D))), Arr(((V)(1400D)), ((V)(24D)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io")))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(16D)), ((V)("io"))), Arr(((V)(600D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(900D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(1500D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1800D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(2100D)), ((V)(10D)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.5))))).Put("ly", Arr(Arr(((V)(0D)), ((V)((-0.3)))))).V), Lit(ref _sh[248], _ln[248], ((V)(5200D)), Arr(Arr(((V)(2400D)), ((V)("blink2")))), NewObj(14).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0.16)), ((V)("o"))), Arr(((V)(380D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(700D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(900D)), ((V)(0.12)), ((V)("o"))), Arr(((V)(1050D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)(0.1)), ((V)("o"))), Arr(((V)(3900D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(4200D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(4350D)), ((V)(0.08)), ((V)("o"))), Arr(((V)(4550D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(560D)), ((V)(9D)), ((V)("o"))), Arr(((V)(880D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3820D)), ((V)(0D))), Arr(((V)(4020D)), ((V)(6D)), ((V)("o"))), Arr(((V)(4300D)), ((V)(0D)), ((V)("i"))))).Put("x", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(880D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(2500D)), ((V)((-7D)))), Arr(((V)(3300D)), ((V)(0D)), ((V)("io"))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-5D))), ((V)("o"))), Arr(((V)(880D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1100D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(900D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io"))))).Put("wide", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(340D)), ((V)(1D)), ((V)("o"))), Arr(((V)(2300D)), ((V)(1D))), Arr(((V)(2700D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.3))), Arr(((V)(3800D)), ((V)(1D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(1D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.7)), ((V)("o"))), Arr(((V)(1900D)), ((V)(0.65))), Arr(((V)(2300D)), ((V)(0.15)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.1))), Arr(((V)(3800D)), ((V)(0.65)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.55))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(280D)), ((V)(1D))), Arr(((V)(360D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(2300D)), ((V)(0.6))), Arr(((V)(2700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(1D))), Arr(((V)(3800D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.6))), Arr(((V)(4900D)), ((V)(1D)), ((V)("io"))))).Spread(Call(AR_39, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)(34D)), ((V)("o"))), Arr(((V)(1900D)), ((V)(30D))), Arr(((V)(2400D)), ((V)(8D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(8D))), Arr(((V)(3800D)), ((V)(34D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(30D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_40, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-12D))), ((V)("o"))), Arr(((V)(1700D)), ((V)((-10D)))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)((-10D))), ((V)("o"))), Arr(((V)(4500D)), ((V)((-8D)))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Put("lx", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2500D)), ((V)(0D))), Arr(((V)(2650D)), ((V)((-0.9))), ((V)("o"))), Arr(((V)(3000D)), ((V)((-0.9)))), Arr(((V)(3150D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(3550D)), ((V)(0.9))), Arr(((V)(3700D)), ((V)(0D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2550D)), ((V)(0D))), Arr(((V)(2900D)), ((V)((-0.35))), ((V)("io"))), Arr(((V)(3100D)), ((V)((-0.35)))), Arr(((V)(3450D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(3600D)), ((V)(0.35))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.25)), ((V)("o"))), Arr(((V)(1500D)), ((V)(0.2))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(2000D)), ((V)(0.6))), Arr(((V)(2600D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[249], _ln[249], ((V)(9000D)), (true ? V.True : V.False), Arr(Arr(((V)(8550D)), ((V)("blink2")))), NewObj(10).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.9))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(1D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(1100D)), ((V)((-0.08)))), Arr(((V)(1500D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(2800D)), ((V)(0.05))), Arr(((V)(4100D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(5400D)), ((V)(0.03)), ((V)("s"))), Arr(((V)(6700D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(8000D)), ((V)(0.05)), ((V)("s"))), Arr(((V)(8250D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(8500D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(8800D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_39, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(36D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(36D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io")))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(2300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(2800D)), ((V)(1D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(1D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("o"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.4))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2800D)), ((V)((-0.4))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.4)))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(7D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(7D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_40, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(8D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(8D))), Arr(((V)(8300D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io")))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(8200D)), ((V)(0.3))), Arr(((V)(8400D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3400D)), ((V)((-0.3))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.3)))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io"))))).V));
RELEASE_42 = Lit(ref _sh[251], _ln[251], ((V)(1000D)), NewObj(5).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(3D)), ((V)("o"))), Arr(((V)(270D)), ((V)(0D)), ((V)("i"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(700D)), ((V)(0.8))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_40, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(300D)), ((V)(6D)), ((V)("io"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io")))))).V);
POKE_43 = Fn((V _arrowThis6803, int _argc6796, V s_6802, V _a6799, V _a6800, V _a6801, V[] _rest6797) => {
return Lit(ref _sh[253], _ln[253], ((V)(1100D)), Lit(ref _sh[252], _ln[252], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)((4D * ToNum(s_6802)))), ((V)("o"))), Arr(((V)(300D)), ((V)(((-1.6) * ToNum(s_6802)))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(40D)), ((V)(1D)), ((V)("o"))), Arr(((V)(170D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(850D)), ((V)(0.3))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)(0.06)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(380D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(580D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(680D)), ((V)((-0.01))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))))));
}, 1, "", true);
HYAW_44 = New(GV("Set", ref _ic6170[3301]), Arr());
SOFT_45 = New(GV("Set", ref _ic6170[3302]), Arr(((V)("mittens")), ((V)("biscuit")), ((V)("prickle")), ((V)("nibbles")), ((V)("quill")), ((V)("poppy")), ((V)("duchess")), ((V)("mamapaws")), ((V)("waffles")), ((V)("truffle")), ((V)("ribbit"))));
DENT_47 = Lit(ref _sh[255], _ln[255], ((V)(600D)), Lit(ref _sh[254], _ln[254], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(50D)), ((V)(0.05)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(360D)), ((V)(0D)), ((V)("io"))))));
PRE_52 = Lit(ref _sh[279], _ln[279], Lit(ref _sh[256], _ln[256], ((V)(3D)), ((V)(9D)), ((V)((-6D))), ((V)(90D)), ((V)(650D)), Arr(((V)(0.5)), ((V)(0.9))), Arr(((V)("#d9a35a")), ((V)("#b77a3a")), ((V)("#f0c890"))), ((V)("dot"))), Lit(ref _sh[257], _ln[257], ((V)(5D)), ((V)(20D)), ((V)((-16D))), ((V)(80D)), ((V)(750D)), Arr(((V)(0.7)), ((V)(1.2))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[258], _ln[258], ((V)(8D)), ((V)(28D)), ((V)((-28D))), ((V)(95D)), ((V)(820D)), Arr(((V)(0.8)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[259], _ln[259], ((V)(1D)), ((V)(0.6)), ((V)(3D)), ((V)(16D)), ((V)(1150D)), Arr(((V)(1D)), ((V)(1.2))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[260], _ln[260], ((V)(2D)), ((V)(5D)), ((V)(24D)), ((V)((-15D))), ((V)(75D)), ((V)(760D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop")), ((V)(1D))), Lit(ref _sh[261], _ln[261], ((V)(2D)), ((V)(7D)), ((V)((-9D))), ((V)((-3D))), ((V)(1700D)), Arr(((V)(1.2)), ((V)(2.6))), ((V)("bubble"))), Lit(ref _sh[262], _ln[262], ((V)(1D)), ((V)(3D)), ((V)(7D)), ((V)((-6D))), ((V)((-1.5))), ((V)(2600D)), Arr(((V)(3.6)), ((V)(4.6))), ((V)("bubble")), ((V)(1D))), Lit(ref _sh[263], _ln[263], ((V)(4D)), ((V)(16D)), ((V)((-6D))), ((V)(0D)), ((V)(700D)), Arr(((V)(1.4)), ((V)(2.4))), Arr(((V)("#fff3a0")), ((V)("#ffffff"))), ((V)("star"))), Lit(ref _sh[264], _ln[264], ((V)(1D)), ((V)(7D)), ((V)((-12D))), ((V)((-2D))), ((V)(1300D)), Arr(((V)(0.8)), ((V)(1.1))), ((V)("heart"))), Lit(ref _sh[265], _ln[265], ((V)(1D)), ((V)(7D)), ((V)((-7D))), ((V)((-1D))), ((V)(1900D)), Arr(((V)(1D)), ((V)(1.3))), Arr(((V)("#8fae55")), ((V)("#a3c266"))), ((V)("wave"))), Lit(ref _sh[266], _ln[266], ((V)(2D)), ((V)(3D)), ((V)((-13D))), ((V)((-4D))), ((V)(900D)), Arr(((V)(1.6)), ((V)(2.6))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[267], _ln[267], ((V)(2D)), ((V)(9D)), ((V)((-3D))), ((V)(0D)), ((V)(1300D)), Arr(((V)(1.6)), ((V)(2.8))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[268], _ln[268], ((V)(1D)), ((V)(2D)), ((V)(20D)), ((V)((-10D))), ((V)(70D)), ((V)(800D)), Arr(((V)(0.7)), ((V)(0.8))), Arr(((V)("#2a1a30"))), ((V)("seed")), ((V)(1D))), Lit(ref _sh[269], _ln[269], ((V)(9D)), ((V)(20D)), ((V)(2D)), ((V)(18D)), ((V)(620D)), Arr(((V)(0.5)), ((V)(1D))), Arr(((V)("#d6f2fc")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[270], _ln[270], ((V)(1D)), ((V)(9D)), ((V)((-11D))), ((V)((-2D))), ((V)(1400D)), Arr(((V)(1D)), ((V)(1D))), Arr(((V)("#8f3cf2")), ((V)("#ff5cc6")), ((V)("#2f7fd6"))), ((V)("note"))), Lit(ref _sh[271], _ln[271], ((V)(1D)), ((V)(0D)), ((V)(2D)), ((V)(20D)), ((V)(900D)), Arr(((V)(1.1)), ((V)(1.1))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[272], _ln[272], ((V)(1D)), ((V)(0D)), ((V)(2.2)), ((V)((-24D))), ((V)(120D)), ((V)(3600D)), Arr(((V)(1D)), ((V)(1.15))), ((V)("duck")), ((V)(1D)), ((V)(1D))), Lit(ref _sh[273], _ln[273], ((V)(3D)), ((V)(8D)), ((V)((-2D))), ((V)(5D)), ((V)(1500D)), Arr(((V)(0.35)), ((V)(0.75))), Arr(((V)("#fff1d6")), ((V)("#d2b6f4")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[274], _ln[274], ((V)(4D)), ((V)(22D)), ((V)((-22D))), ((V)(90D)), ((V)(950D)), Arr(((V)(0.7)), ((V)(0.9))), Arr(((V)("#ffd84a")), ((V)("#7cc8ff")), ((V)("#9be38a")), ((V)("#ffffff")), ((V)("#ff5cc6"))), ((V)("seed"))), Lit(ref _sh[275], _ln[275], ((V)(3D)), ((V)(10D)), ((V)(2D)), ((V)(70D)), ((V)(900D)), Arr(((V)(0.45)), ((V)(0.75))), Arr(((V)("#ffffff")), ((V)("#f2f0ff")), ((V)("#fffbe6"))), ((V)("dot"))), Lit(ref _sh[276], _ln[276], ((V)(3D)), ((V)(14D)), ((V)((-15D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#e8352a")), ((V)("#ff5a4a")), ((V)("#c8241c"))), ((V)("drop"))), Lit(ref _sh[277], _ln[277], ((V)(4D)), ((V)(18D)), ((V)((-20D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.8)), ((V)(1.3))), Arr(((V)("#8a5a3a")), ((V)("#b07a52"))), ((V)("drop"))), Lit(ref _sh[278], _ln[278], ((V)(1D)), ((V)(3D)), ((V)(26D)), ((V)((-3D))), ((V)(0D)), ((V)(1000D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#9ad8cc")), ((V)("#7cc8ff"))), ((V)("wisp")), ((V)(1D))));
DUCK_57 = ((V)("<ellipse cx=\"0.2\" cy=\"-2\" rx=\"3.5\" ry=\"2.3\" fill=\"#e9a512\"/><ellipse cx=\"-0.2\" cy=\"-2.4\" rx=\"3.1\" ry=\"1.9\" fill=\"#ffd43b\"/><path d=\"M-3 -2.6 L-4.5 -4.2 L-2.4 -3.5Z\" fill=\"#ffd43b\"/><path d=\"M-1.6 -2.6 Q0 -1.2 1.4 -2.6\" stroke=\"#e9a512\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"1.95\" cy=\"-4.85\" r=\"1.85\" fill=\"#e9a512\"/><circle cx=\"1.8\" cy=\"-5\" r=\"1.75\" fill=\"#ffd43b\"/><ellipse cx=\"3.7\" cy=\"-4.6\" rx=\"1.05\" ry=\"0.5\" fill=\"#ff8a2a\"/><circle cx=\"2.4\" cy=\"-5.4\" r=\"0.36\" fill=\"#2a1a30\"/><ellipse cx=\"1.1\" cy=\"-5.8\" rx=\"0.6\" ry=\"0.35\" fill=\"#fff8d0\"/><ellipse cx=\"-1.2\" cy=\"-3.3\" rx=\"1\" ry=\"0.4\" fill=\"#fff8d0\" opacity=\"0.8\"/>"));
bub_58 = Fn((V _arrowThis6814, int _argc6804, V x_6810, V y_6811, V r_6812, V op_6813, V[] _rest6805) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N(H400(ToNum(x_6810))).S("\" cy=\"").N(H400(ToNum(y_6811))).S("\" r=\"").N(H400(ToNum(r_6812))).S("\" fill=\"#ffffff\" stroke=\"#cfe8f4\" stroke-width=\"0.35\" opacity=\"").N(H400(ToNum(op_6813))).S("\"/><circle cx=\"").N(H400((ToNum(x_6810) - (ToNum(r_6812) * 0.35)))).S("\" cy=\"").N(H400((ToNum(y_6811) - (ToNum(r_6812) * 0.38)))).S("\" r=\"").N(H400((ToNum(r_6812) * 0.26))).S("\" fill=\"#eaf7ff\" opacity=\"").N(H400(ToNum(op_6813))).S("\"/>").End()));
}, 4, "", true);
blinkC_61 = Fn((V _arrowThis6822, int _argc6815, V t_6821, V _a6818, V _a6819, V _a6820, V[] _rest6816) => {
MC[] _mc6823 = _mc;
return (LtN(t_6821, 0D) ? ((V)(0D)) : (LtN(t_6821, 75D) ? InvokeC(EZ_18, "i", ref _mc6823[768], ((V)((ToNum(t_6821) / 75D)))) : ((V)((LtN(t_6821, 105D) ? 1D : (LtN(t_6821, 240D) ? (1D - ToNum(InvokeC(EZ_18, "o", ref _mc6823[769], ((V)(((ToNum(t_6821) - 105D) / 135D)))))) : 0D))))));
}, 1, "", true);
FX_64 = NewObj(3).Put("sleep", Fn((V _self6824, int _argc6825, V I_6831, V t_6832, V _a6829, V _a6830, V[] _rest6826) => {
IC[] _ic6837 = _ic;
JsStrBuf h_6833 = null;
V x0_6834 = default;
V y0_6835 = default;
if (_self6824.IsNullish) _self6824 = GlobalV;
if ((LtN(t_6832, 2900D) || GtN(t_6832, 8150D))) {
return ((V)(""));
}
h_6833 = JsStrBuf.Local("");
{ V _t6836 = GetC(I_6831, "topW", ref _ic6837[3303]);
{ V _t6838 = ListOf(_t6836);
{ V _t6839 = GetIdx(_t6838, 0D);
x0_6834 = _t6839; }
{ V _t6840 = GetIdx(_t6838, 1D);
y0_6835 = _t6840; }
} }
{
double i_6841 = 0;
i_6841 = 0D;
while (true) {
if (!((i_6841 < 3D))) break;
double u_6843 = 0;
V x_6844 = default;
double y_6845 = 0;
u_6843 = ((((ToNum(t_6832) - 2900D) / 2600D) + (i_6841 / 3D)) % 1D);
x_6844 = Add(Add(Add(x0_6834, ((V)(16D))), ((V)((u_6843 * 14D)))), ((V)((FdLibm.Sin((u_6843 * TAU_12)) * 2D))));
y_6845 = (ToNum(Add(y0_6835, ((V)(4D)))) - (u_6843 * 22D));
h_6833.S("<text x=\"").N(H400(ToNum(x_6844))).S("\" y=\"").N(H400(y_6845)).S("\" font-family=\"Fredoka,sans-serif\" font-weight=\"700\" font-size=\"").N(H400((5D + (u_6843 * 5D)))).S("\" fill=\"#8f3cf2\" stroke=\"#ffffff\" stroke-width=\"0.6\" paint-order=\"stroke\" opacity=\"").N(H400(FdLibm.Sin((System.Math.PI * u_6843)))).S("\">z</text>");
i_6841++;
}
}
return ((V)(h_6833.Str));
return default;
}, 2, "sleep", false)).Put("happy", Fn((V _self6846, int _argc6847, V I_6853, V t_6854, V _a6851, V _a6852, V[] _rest6848) => {
JsStrBuf h_6855 = null;
if (_self6846.IsNullish) _self6846 = GlobalV;
h_6855 = JsStrBuf.Local("");
{
double i_6856 = 0;
i_6856 = 0D;
while (true) {
if (!((i_6856 < 8D))) break;
double a_6858 = 0;
double u_6859 = 0;
double r_6860 = 0;
a_6858 = (((i_6856 / 8D) * TAU_12) + (i_6856 * 0.7));
u_6859 = (((ToNum(t_6854) / 900D) + (i_6856 / 8D)) % 1D);
r_6860 = (36D * (0.55 + (0.45 * u_6859)));
h_6855.S("<path d=\"").V(Call(star4_36, V.Undef, ((V)((50D + (FdLibm.Cos(a_6858) * r_6860)))), ((V)((52D + ((FdLibm.Sin(a_6858) * r_6860) * 0.8)))), ((V)((1.2 + (2.2 * FdLibm.Sin((System.Math.PI * u_6859)))))))).S("\" fill=\"").S((NumTruthy((i_6856 % 2D)) ? "#fff3a0" : "#ffffff")).S("\" opacity=\"").N(H400(FdLibm.Sin((System.Math.PI * u_6859)))).S("\"/>");
i_6856++;
}
}
return ((V)(h_6855.Str));
return default;
}, 2, "happy", false)).Put("surprised", Fn((V _self6861, int _argc6862, V I_6868, V t_6869, V _a6866, V _a6867, V[] _rest6863) => {
MC[] _mc6894 = _mc;
IC[] _ic6876 = _ic;
double u_6870 = 0;
V x0_6871 = default;
V y0_6872 = default;
double a_6873 = 0;
JsStrBuf h_6874 = null;
if (_self6861.IsNullish) _self6861 = GlobalV;
u_6870 = H396(((ToNum(t_6869) - 300D) / 700D), 0D, 1D);
if (((u_6870 <= 0D) || (u_6870 >= 1D))) {
return ((V)(""));
}
{ V _t6875 = GetC(I_6868, "topW", ref _ic6876[3304]);
{ V _t6877 = ListOf(_t6875);
{ V _t6878 = GetIdx(_t6877, 0D);
x0_6871 = _t6878; }
{ V _t6879 = GetIdx(_t6877, 1D);
y0_6872 = _t6879; }
} }
a_6873 = FdLibm.Sin((System.Math.PI * u_6870));
h_6874 = new JsStrBuf("");
InvokeC(Arr(((V)((-34D))), ((V)(0D)), ((V)(34D))), "forEach", ref _mc6894[770], Fn((V _arrowThis6887, int _argc6880, V d_6886, V _a6883, V _a6884, V _a6885, V[] _rest6881) => {
double r_6888 = 0;
double s_6889 = 0;
V x1_6890 = default;
double y1_6891 = 0;
V x2_6892 = default;
double y2_6893 = 0;
r_6888 = (ToNum(d_6886) * D2R_11);
s_6889 = (6D + (u_6870 * 4D));
x1_6890 = Add(x0_6871, ((V)((FdLibm.Sin(r_6888) * s_6889))));
y1_6891 = ((ToNum(y0_6872) - 3D) - (FdLibm.Cos(r_6888) * s_6889));
x2_6892 = Add(x0_6871, ((V)((FdLibm.Sin(r_6888) * (s_6889 + 5D)))));
y2_6893 = ((ToNum(y0_6872) - 3D) - (FdLibm.Cos(r_6888) * (s_6889 + 5D)));
h_6874.S("<path d=\"M").N(H400(ToNum(x1_6890))).S(" ").N(H400(y1_6891)).S(" L").N(H400(ToNum(x2_6892))).S(" ").N(H400(y2_6893)).S("\" stroke=\"#8f3cf2\" stroke-width=\"1.6\" stroke-linecap=\"round\" opacity=\"").N(H400(a_6873)).S("\"/>");
return default;
}, 1, "", true));
return ((V)(h_6874.Str));
return default;
}, 2, "surprised", false)).V;
ALL_68 = New(GV("Set", ref _ic6170[3305]));
raf_69 = ((V)(0D));
last_70 = ((V)(0D));
UID_71 = 0D;
kick_73 = Fn((V _arrowThis6901, int _argc6895, V _a6897, V _a6898, V _a6899, V _a6900, V[] _rest6896) => {
IC[] _ic6902 = _ic;
if (!(Truthy(raf_69))) {
last_70 = ((V)(0D));
raf_69 = Call(GV("requestAnimationFrame", ref _ic6902[3306]), V.Undef, loop_72);
}
return default;
}, 0, "", true);
Call(GV("setInterval", ref _ic6170[3313]), V.Undef, Fn((V _arrowThis6921, int _argc6915, V _a6917, V _a6918, V _a6919, V _a6920, V[] _rest6916) => {
MC[] _mc6923 = _mc;
IC[] _ic6922 = _ic;
V n_6910 = default;
n_6910 = InvokeC(GV("performance", ref _ic6922[3310]), "now", ref _mc6923[772]);
if (Truthy((GetC(ALL_68, "size", ref _ic6922[3311]) is var _t6924 && !Truthy(_t6924) ? _t6924 : (((ToNum(n_6910) - ToNum(last_70)) > 80D) ? V.True : V.False)))) {
V r_6914 = default;
r_6914 = raf_69;
raf_69 = ((V)(0D));
if (Truthy(r_6914)) {
Call(GV("cancelAnimationFrame", ref _ic6922[3312]), V.Undef, r_6914);
}
Call(loop_72, V.Undef, n_6910);
}
return default;
}, 0, "", true), ((V)(50D)));
LPARTS_74 = Arr(Arr(((V)("mane")), ((V)(40D))), Arr(((V)("tail")), ((V)(16D)), ((V)("tube"))), Arr(((V)("body")), ((V)(36D))), Arr(((V)("earL")), ((V)(18D)), ((V)("tube"))), Arr(((V)("earR")), ((V)(18D)), ((V)("tube"))), Arr(((V)("head")), ((V)(40D))), Arr(((V)("armL")), ((V)(16D))), Arr(((V)("armR")), ((V)(16D))), Arr(((V)("footL")), ((V)(13D))), Arr(((V)("footR")), ((V)(13D))));
LOCC_75 = Lit(ref _sh[280], _ln[280], Arr(Arr(((V)("head")), ((V)(0.75))), Arr(((V)("armL")), ((V)(0.6))), Arr(((V)("armR")), ((V)(0.6)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.6)))));
LRECT_76 = ((V)("M-90 -110H190V210H-90Z "));
LOOK0_77 = Lit(ref _sh[281], _ln[281], Arr(((V)(0.75)), ((V)(0.55))), ((V)(0.5)), ((V)(0.42)), ((V)("#fff4dc")), ((V)(1.05)), ((V)(0D)), ((V)(1D)));
MODES_78 = NewObj(4).Put("1", Lit(ref _sh[282], _ln[282], ((V)(0D)))).Put("2", Lit(ref _sh[283], _ln[283], ((V)(0.7)), ((V)("#4a3a2e")))).Put("3", Lit(ref _sh[284], _ln[284], ((V)(1.05)), ((V)("#4a3a2e")))).Put("4", Lit(ref _sh[285], _ln[285], ((V)(1.05)), V.Null)).V;
LOOK_79 = 4D;
rgbP_80 = FnTup((V _arrowThis6932, int _argc6925, V c_6931, V _a6928, V _a6929, V _a6930, V[] _rest6926) => {
MC[] _mc6937 = _mc;
V m_6933 = default;
V h_6934 = default;
V x_6935 = default;
m_6933 = InvokeC(((V)(ToStrS((c_6931 is var _t6936 && Truthy(_t6936) ? _t6936 : ((V)("")))))), "match", ref _mc6937[773], NewRegExp(RX12, "rgba?\\(([\\d.]+),\\s*([\\d.]+),\\s*([\\d.]+)", ""));
if (Truthy(m_6933)) {
return new Tup(((V)(ToNum(GetI(m_6933, 1)))), ((V)(ToNum(GetI(m_6933, 2)))), ((V)(ToNum(GetI(m_6933, 3)))));
}
h_6934 = InvokeC(((V)(ToStrS((c_6931 is var _t6938 && Truthy(_t6938) ? _t6938 : ((V)("")))))), "match", ref _mc6937[774], NewRegExp(RX13, "^#([\\da-f]{3}|[\\da-f]{6})$", "i"));
if (!(Truthy(h_6934))) {
return Tup.Of(V.Null);
}
x_6935 = GetI(h_6934, 1);
if (SEqN(GetLen(x_6935), 3D)) {
x_6935 = InvokeC(x_6935, "replace", ref _mc6937[775], NewRegExp(RX14, ".", "g"), ((V)("$&$&")));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(2D)), ((V)(4D))), "map", ref _mc6937[777], Fn((V _arrowThis6946, int _argc6939, V i_6945, V _a6942, V _a6943, V _a6944, V[] _rest6940) => {
MC[] _mc6947 = _mc;
return ((V)(ParseInt(InvokeC(x_6935, "slice", ref _mc6947[776], i_6945, Add(i_6945, ((V)(2D)))), ((V)(16D)))));
}, 1, "", true)));
return default;
}, 1, "", true);
lineOf_84 = Fn((V _arrowThis6955, int _argc6948, V c_6954, V _a6951, V _a6952, V _a6953, V[] _rest6949) => {
V h_6956 = default;
V s_6957 = default;
V l_6958 = default;
{ Tup _t6959 = CallT(hsl_82, V.Undef, c_6954).Listed();
h_6956 = _t6959.Get(0);
s_6957 = _t6959.Get(1);
l_6958 = _t6959.Get(2);
}
if (LtN(s_6957, 0.1)) {
h_6956 = (LtN(s_6957, 0.03) ? ((V)(0.08)) : h_6956);
s_6957 = ((V)(0.22));
}
return Call(hex_83, V.Undef, Arr(h_6956, ((V)(Min(1D, ((ToNum(s_6957) * 1.12) + 0.06)))), ((V)(Max(0.1, Min(0.42, (ToNum(l_6958) * 0.42)))))));
return default;
}, 1, "", true);
shadeOf_85 = Fn((V _arrowThis6967, int _argc6960, V c_6966, V _a6963, V _a6964, V _a6965, V[] _rest6961) => {
V h_6968 = default;
V s_6969 = default;
V l_6970 = default;
{ Tup _t6971 = CallT(hsl_82, V.Undef, c_6966).Listed();
h_6968 = _t6971.Get(0);
s_6969 = _t6971.Get(1);
l_6970 = _t6971.Get(2);
}
return Call(hex_83, V.Undef, Arr(h_6968, ((V)(Min(1D, ((ToNum(s_6969) * 1.05) + 0.05)))), ((V)((ToNum(l_6970) * 0.55)))));
return default;
}, 1, "", true);
mixHex_86 = Fn((V _arrowThis6981, int _argc6972, V a_6978, V b_6979, V t_6980, V _a6977, V[] _rest6973) => {
MC[] _mc6993 = _mc;
V A_6982 = default;
V B_6983 = default;
A_6982 = Call(rgbP_80, V.Undef, a_6978);
B_6983 = Call(rgbP_80, V.Undef, b_6979);
return Call(hex_83, V.Undef, Call(hsl_82, V.Undef, InvokeC(A_6982, "map", ref _mc6993[778], Fn((V _arrowThis6992, int _argc6984, V v_6990, V i_6991, V _a6988, V _a6989, V[] _rest6985) => {
return Add(v_6990, ((V)(((ToNum(GetK(B_6983, i_6991)) - ToNum(v_6990)) * ToNum(t_6980)))));
}, 2, "", true))));
return default;
}, 3, "", true);
FACE_88 = New(GV("Map", ref _ic6170[3314]));
SVGNS_93 = ((V)("http://www.w3.org/2000/svg"));
FIDGETS_99 = Arr();
FIDK_100 = NewObj(0).V;
PRESS_101 = NewObj(0).V;
REL_102 = NewObj(0).V;
SetC(GV("window", ref _ic6170[3320]), "RiveRig", Lit(ref _sh[286], _ln[286], ((V)(2D)), Fn((V _arrowThis7001, int _argc6994, V m_7000, V _a6997, V _a6998, V _a6999, V[] _rest6995) => {
MC[] _mc7014 = _mc;
LOOK_79 = (SEq(m_7000, (true ? V.True : V.False)) ? 4D : (SEq(m_7000, (false ? V.True : V.False)) ? 0D : Max(0D, Min(4D, ((double)(ToInt32(ToNum(m_7000)) | ToInt32(0D)))))));
InvokeC(ALL_68, "forEach", ref _mc7014[780], Fn((V _arrowThis7009, int _argc7002, V I_7008, V _a7005, V _a7006, V _a7007, V[] _rest7003) => {
MC[] _mc7011 = _mc;
IC[] _ic7010 = _ic;
Call(applyLook_89, V.Undef, I_7008);
try {
Call(tick_62, V.Undef, I_7008, InvokeC(GV("performance", ref _ic7010[3315]), "now", ref _mc7011[779]), ((V)(0.016)));
} catch (System.Exception _ex7012) {
V e_7013 = default;
e_7013 = Caught(_ex7012);

}
return default;
}, 1, "", true));
return default;
}, 1, "setLook", true), Fn((V _arrowThis7021, int _argc7015, V _a7017, V _a7018, V _a7019, V _a7020, V[] _rest7016) => {
return ((V)(LOOK_79));
}, 0, "look", true), lineOf_84, HYAW_44, SOFT_45, DEFS_37, mount_98, STATES_41, REST_38, FIDGETS_99, FIDK_100, PRESS_101, REL_102, PRE_52, EZ_18, kv_19, r2_14, star4_36, clamp_13, SM_16, Fn((V _arrowThis7029, int _argc7022, V o_7028, V _a7025, V _a7026, V _a7027, V[] _rest7023) => {
return Object_assign(STATES_41, o_7028);
}, 1, "add", true), emit_54, Fn((V _arrowThis7037, int _argc7030, V I_7036, V _a7033, V _a7034, V _a7035, V[] _rest7031) => {
MC[] _mc7039 = _mc;
IC[] _ic7038 = _ic;
try {
Call(tick_62, V.Undef, I_7036, InvokeC(GV("performance", ref _ic7038[3316]), "now", ref _mc7039[781]), ((V)(0.016)));
} catch (System.Exception _ex7040) {
V e_7041 = default;
e_7041 = Caught(_ex7040);
if (!(Truthy(GetC(I_7036, "err", ref _ic7038[3317])))) {
SetC(I_7036, "err", ((V)(1D)), ref _ic7038[3318]);
InvokeC(GV("console", ref _ic7038[3319]), "error", ref _mc7039[782], ((V)("RiveRig")), e_7041);
}
}
return default;
}, 1, "tick1", true)), ref _ic6170[3321]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
