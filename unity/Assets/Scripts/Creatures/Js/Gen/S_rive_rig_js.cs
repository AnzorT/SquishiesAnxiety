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
        static System.Text.RegularExpressions.Regex RX15;
        static System.Text.RegularExpressions.Regex RX16;
        static System.Text.RegularExpressions.Regex RX17;
        // sm (rive-rig.js:11), called directly
        static double H179(double t_159) { return ((t_159 * t_159) * (3D - (2D * t_159))); }
        // clamp (rive-rig.js:20), called directly
        static double H419(double v_422, double a_420, double b_421) { return Max(a_420, Min(b_421, v_422)); }
        // SM (rive-rig.js:21), called directly
        static double H417(double x_418) { x_418 = H419(x_418, 0D, 1D); return ((x_418 * x_418) * (3D - (2D * x_418))); }
        // r2 (rive-rig.js:20), called directly
        static double H423(double n_424) { return (Round((n_424 * 100D)) / 100D); }
        // vis (rive-rig.js:671), called directly
        static double H1264(double z_1252) { return H417(((z_1252 - 1.5) / 6D)); }
        // lerp (rive-rig.js:20), called directly
        static double H2415(double a_2416, double b_2417, double t_2418) { return (a_2416 + ((b_2417 - a_2416) * t_2418)); }
        // hs (rive-rig.js:1091), called directly
        static double H3908(double i_3881) { return ((((FdLibm.Sin(((i_3881 * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D); }
        // wrap (rive-rig.js:84), called directly
        static double H6776(double a_6757) { return FdLibm.Atan2(FdLibm.Sin(a_6757), FdLibm.Cos(a_6757)); }
        // clamp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_clamp(double p0, double p1, double p2) => H419(p0, p1, p2);
        // SM, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_SM(double p0) => H417(p0);
        // r2, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_r2(double p0) => H423(p0);
        // lerp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_lerp(double p0, double p1, double p2) => H2415(p0, p1, p2);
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
RX8 = JsRegExp.Compile("^(poke|hold)(_|$)", "");
RX9 = JsRegExp.Compile("^bath_", "");
RX10 = JsRegExp.Compile("^hf\\d+$", "");
RX11 = JsRegExp.Compile("Q", "g");
RX12 = JsRegExp.Compile("[MQZ]", "g");
RX13 = JsRegExp.Compile("[CLAHVS]", "i");
RX14 = JsRegExp.Compile("-?\\d+\\.?\\d*", "g");
RX15 = JsRegExp.Compile("rgba?\\(([\\d.]+),\\s*([\\d.]+),\\s*([\\d.]+)", "");
RX16 = JsRegExp.Compile("^#([\\da-f]{3}|[\\da-f]{6})$", "i");
RX17 = JsRegExp.Compile(".", "g");
_ic = NewIC(3600);
_mc = NewMC(819);
_sh = new Shape[292];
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
new string[] { "x", "y", "a", "w" },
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
new string[] { "g", "o" },
new string[] { "a", "q", "o" },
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
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity", "data-nol" },
new string[] { "fill", "data-nol" },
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
new string[] { "frozen" },
new string[] { "S", "t0" },
new string[] { "S", "t0", "x", "y" },
new string[] { "name", "t0" },
new string[] { "bath_duck", "bath_bubbles", "bath_sauna" },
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
new string[] { "G", "top", "head", "neck", "c", "body", "feet", "ears", "arms", "tail", "eyes", "eyeR", "tail3", "tailK", "armOcc", "armZ", "footK", "earSlide", "tailFade", "armGap", "whiskers", "stripes", "back" },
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
new string[] { "lx", "ly", "htilt", "earL", "earR", "hyaw", "pitch", "smile", "twist", "turn", "wag", "bend", "hLz", "hRz", "armL", "armR", "sq" },
new string[] { "dur", "soft", "stretch", "ev", "k" },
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
new string[] { "v", "extOn", "setArmExt", "armExt", "setLook", "look", "lineOf", "HYAW", "SOFT", "DEFS", "mount", "STATES", "REST", "FIDGETS", "FIDK", "PRESS", "REL", "PRE", "EZ", "kv", "r2", "star4", "clamp", "SM", "add", "emit", "tick1" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic6442 = _ic;
V FAB_8 = default;
V fabricFx_9 = default;
V NS_10 = default;
double D2R_11 = 0;
double TAU_12 = 0;
V clamp_13 = default;
V r2_14 = default;
V lerp_15 = default;
V SM_16 = default;
V XBATH_OFF_17 = default;
V extOn_18 = default;
V noStrOf_19 = default;
double ARMX_20 = 0;
V JUMPY_21 = default;
V bez_22 = default;
V EZ_23 = default;
V kv_24 = default;
V Fol_25 = default;
V parsePath_26 = default;
V ellS_27 = default;
V ELB_28 = default;
V ellS1_29 = default;
V furRing_30 = default;
V furPts_31 = default;
V toD_32 = default;
V smoothD_33 = default;
V flat_34 = default;
V hull_35 = default;
V closedD_36 = default;
V ellAx_37 = default;
V ellAx1_38 = default;
V earSec_39 = default;
V mk_40 = default;
V star4_41 = default;
V DEFS_42 = default;
V REST_43 = default;
V AR_44 = default;
V ER_45 = default;
V STATES_46 = default;
V RELEASE_47 = default;
V POKE_48 = default;
V HYAW_49 = default;
V SOFT_50 = default;
V poseAt_51 = default;
V DENT_52 = default;
V setState_53 = default;
V fire_54 = default;
V poke_55 = default;
V region_56 = default;
V PRE_57 = default;
V where_58 = default;
V emit_59 = default;
V drawParts_60 = default;
V wPrep_61 = default;
V DUCK_62 = default;
V bub_63 = default;
V dustBath_64 = default;
V water_65 = default;
V blinkC_66 = default;
V tick_67 = default;
V whipFx_68 = default;
V FX_69 = default;
V render_70 = default;
double AOID_71 = 0;
V tailOccTick_72 = default;
V armOccTick_73 = default;
V coatBuild_74 = default;
V hogBuild_75 = default;
V ALL_76 = default;
V raf_77 = default;
V last_78 = default;
double UID_79 = 0;
V loop_80 = default;
V kick_81 = default;
V LPARTS_82 = default;
V LOCC_83 = default;
V LRECT_84 = default;
V LOOK0_85 = default;
V MODES_86 = default;
double LOOK_87 = 0;
V rgbP_88 = default;
V rgbOf_89 = default;
V hsl_90 = default;
V hex_91 = default;
V lineOf_92 = default;
V shadeOf_93 = default;
V mixHex_94 = default;
V lightSrc_95 = default;
V FACE_96 = default;
V applyLook_97 = default;
V faceLines_98 = default;
V sqSvgPt_99 = default;
V outlineEls_100 = default;
V SVGNS_101 = default;
V outline_102 = default;
V outlineTick_103 = default;
V setLight_104 = default;
V litTick_105 = default;
V mount_106 = default;
V FIDGETS_107 = default;
V FIDK_108 = default;
V PRESS_109 = default;
V REL_110 = default;
if (_self1.IsNullish) _self1 = GlobalV;
fabricFx_9 = Fn((V _self111, int _argc112, V _a114, V _a115, V _a116, V _a117, V[] _rest113) => {
MC[] _mc131 = _mc;
IC[] _ic130 = _ic;
if (_self111.IsNullish) _self111 = GlobalV;
if (SEq(FAB_8, V.Null)) {
FAB_8 = ((V)(""));
try {
double S_118 = 0;
V cv_119 = default;
V x_120 = default;
V im_121 = default;
double sd_122 = 0;
V rnd_123 = default;
V oct_124 = default;
V o1_125 = default;
V o2_126 = default;
double B_127 = 0;
V cb_128 = default;
V xb_129 = default;
S_118 = 128D;
cv_119 = InvokeC(GV("document", ref _ic130[0]), "createElement", ref _mc131[0], ((V)("canvas")));
SetC(cv_119, "width", SetC(cv_119, "height", ((V)(S_118)), ref _ic130[1]), ref _ic130[2]);
x_120 = InvokeC(cv_119, "getContext", ref _mc131[1], ((V)("2d")));
im_121 = InvokeC(x_120, "createImageData", ref _mc131[2], ((V)(S_118)), ((V)(S_118)));
sd_122 = 7D;
rnd_123 = Fn((V _arrowThis138, int _argc132, V _a134, V _a135, V _a136, V _a137, V[] _rest133) => {
return ((V)(((sd_122 = ((sd_122 * 16807D) % 2147483647D)) / 2147483647D)));
}, 0, "", true);
oct_124 = Fn((V _arrowThis146, int _argc139, V n_145, V _a142, V _a143, V _a144, V[] _rest140) => {
MC[] _mc152 = _mc;
V g_147 = default;
double c_148 = 0;
V sm_149 = default;
g_147 = Arr();
{
double i_150 = 0;
i_150 = 0D;
while (true) {
if (!((i_150 < (ToNum(n_145) * ToNum(n_145))))) break;
PushC(g_147, ref _mc152[3], Call(rnd_123, V.Undef));
i_150++;
}
}
c_148 = (S_118 / ToNum(n_145));
sm_149 = Fn((V _arrowThis160, int _argc153, V t_159, V _a156, V _a157, V _a158, V[] _rest154) => {
return ((V)(((ToNum(t_159) * ToNum(t_159)) * (3D - (2D * ToNum(t_159))))));
}, 1, "", true);
return Fn((V _arrowThis169, int _argc161, V px_167, V py_168, V _a165, V _a166, V[] _rest162) => {
double gx_170 = 0;
double gy_171 = 0;
double x0_172 = 0;
double y0_173 = 0;
double fx_174 = 0;
double fy_175 = 0;
V a_176 = default;
V t_177 = default;
V b_178 = default;
gx_170 = (ToNum(px_167) / c_148);
gy_171 = (ToNum(py_168) / c_148);
x0_172 = System.Math.Floor(gx_170);
y0_173 = System.Math.Floor(gy_171);
fx_174 = H179((gx_170 - x0_172));
fy_175 = H179((gy_171 - y0_173));
a_176 = Fn((V _arrowThis188, int _argc180, V i_186, V j_187, V _a184, V _a185, V[] _rest181) => {
return GetIdx(g_147, (((ToNum(Add(((V)((ToNum(j_187) % ToNum(n_145)))), n_145)) % ToNum(n_145)) * ToNum(n_145)) + (ToNum(Add(((V)((ToNum(i_186) % ToNum(n_145)))), n_145)) % ToNum(n_145))));
}, 2, "", true);
t_177 = Add(Call(a_176, V.Undef, ((V)(x0_172)), ((V)(y0_173))), ((V)(((ToNum(Call(a_176, V.Undef, ((V)((x0_172 + 1D))), ((V)(y0_173)))) - ToNum(Call(a_176, V.Undef, ((V)(x0_172)), ((V)(y0_173))))) * fx_174))));
b_178 = Add(Call(a_176, V.Undef, ((V)(x0_172)), ((V)((y0_173 + 1D)))), ((V)(((ToNum(Call(a_176, V.Undef, ((V)((x0_172 + 1D))), ((V)((y0_173 + 1D))))) - ToNum(Call(a_176, V.Undef, ((V)(x0_172)), ((V)((y0_173 + 1D)))))) * fx_174))));
return Add(t_177, ((V)(((ToNum(b_178) - ToNum(t_177)) * fy_175))));
return default;
}, 2, "", true);
return default;
}, 1, "", true);
o1_125 = Call(oct_124, V.Undef, ((V)(32D)));
o2_126 = Call(oct_124, V.Undef, ((V)(64D)));
{
double y_189 = 0;
y_189 = 0D;
while (true) {
if (!((y_189 < S_118))) break;
{
double X_191 = 0;
X_191 = 0D;
while (true) {
if (!((X_191 < S_118))) break;
double v_193 = 0;
double k_194 = 0;
v_193 = (ToNum(Add(Call(o1_125, V.Undef, ((V)(X_191)), ((V)(y_189))), Call(o2_126, V.Undef, ((V)(X_191)), ((V)(y_189))))) / 2D);
k_194 = (((y_189 * S_118) + X_191) * 4D);
SetIdx(GetC(im_121, "data", ref _ic130[3]), (k_194 + 3D), ((V)(Round(((0.2 * 255D) * v_193)))));
X_191++;
}
}
y_189++;
}
}
InvokeC(x_120, "putImageData", ref _mc131[4], im_121, ((V)(0D)), ((V)(0D)));
B_127 = 1024D;
cb_128 = InvokeC(GV("document", ref _ic130[4]), "createElement", ref _mc131[5], ((V)("canvas")));
SetC(cb_128, "width", SetC(cb_128, "height", ((V)(B_127)), ref _ic130[5]), ref _ic130[6]);
xb_129 = InvokeC(cb_128, "getContext", ref _mc131[6], ((V)("2d")));
SetC(xb_129, "fillStyle", InvokeC(xb_129, "createPattern", ref _mc131[7], cv_119, ((V)("repeat"))), ref _ic130[7]);
InvokeC(xb_129, "fillRect", ref _mc131[8], ((V)(0D)), ((V)(0D)), ((V)(B_127)), ((V)(B_127)));
FAB_8 = InvokeC(cb_128, "toDataURL", ref _mc131[9], ((V)("image/png")));
} catch (System.Exception _ex195) {
V e_196 = default;
e_196 = Caught(_ex195);
FAB_8 = ((V)(""));
}
}
return ((V)((Truthy(FAB_8) ? JsStrBuf.Begin().S("<feImage href=\"").V(FAB_8).S("\" x=\"-30\" y=\"-30\" width=\"160\" height=\"160\" preserveAspectRatio=\"none\"/>").End() : "<feFlood flood-opacity=\"0\"/>")));
return default;
}, 0, "fabricFx", false);
parsePath_26 = Fn((V _self197, int _argc198, V d_204, V _a201, V _a202, V _a203, V[] _rest199) => {
MC[] _mc214 = _mc;
V tk_205 = default;
double i_206 = 0;
V cmd_207 = default;
V x_208 = default;
V y_209 = default;
V sx_210 = default;
V sy_211 = default;
V @out_212 = default;
V n_213 = default;
if (_self197.IsNullish) _self197 = GlobalV;
tk_205 = (InvokeC(d_204, "match", ref _mc214[10], NewRegExp(RX0, "[a-zA-Z]|-?\\d*\\.?\\d+(?:e-?\\d+)?", "g")) is var _t215 && Truthy(_t215) ? _t215 : Arr());
i_206 = 0D;
cmd_207 = ((V)(""));
x_208 = ((V)(0D));
y_209 = ((V)(0D));
sx_210 = ((V)(0D));
sy_211 = ((V)(0D));
@out_212 = Arr();
n_213 = Fn((V _arrowThis222, int _argc216, V _a218, V _a219, V _a220, V _a221, V[] _rest217) => {
return ((V)(ToNum(GetIdx(tk_205, i_206++))));
}, 0, "", true);
while (Lt(((V)(i_206)), GetLen(tk_205))) {
V C_223 = default;
V rel_224 = default;
V ox_225 = default;
V oy_226 = default;
if (Truthy(InvokeC(NewRegExp(RX1, "[a-zA-Z]", ""), "test", ref _mc214[11], GetIdx(tk_205, i_206)))) {
cmd_207 = GetIdx(tk_205, i_206++);
}
C_223 = InvokeC(cmd_207, "toUpperCase", ref _mc214[12]);
rel_224 = (!SEq(cmd_207, C_223) ? V.True : V.False);
ox_225 = (Truthy(rel_224) ? x_208 : ((V)(0D)));
oy_226 = (Truthy(rel_224) ? y_209 : ((V)(0D)));
if (SEqS(C_223, "Z")) {
PushC(@out_212, ref _mc214[13], Lit(ref _sh[0], _ln[0], ((V)("Z"))));
x_208 = sx_210;
y_209 = sy_211;
continue;
}
if ((SEqS(C_223, "M") || SEqS(C_223, "L"))) {
V p_227 = default;
p_227 = Arr(Add(ox_225, Call(n_213, V.Undef)), Add(oy_226, Call(n_213, V.Undef)));
PushC(@out_212, ref _mc214[14], Lit(ref _sh[1], _ln[1], C_223, Arr(p_227)));
{ V _t228 = p_227;
{ V _t229 = ListOf(_t228);
{ V _t230 = GetIdx(_t229, 0D);
x_208 = _t230; }
{ V _t231 = GetIdx(_t229, 1D);
y_209 = _t231; }
} }
if (SEqS(C_223, "M")) {
sx_210 = x_208;
sy_211 = y_209;
cmd_207 = ((V)((Truthy(rel_224) ? "l" : "L")));
}
} else {
if (SEqS(C_223, "Q")) {
V a_232 = default;
V b_233 = default;
a_232 = Arr(Add(ox_225, Call(n_213, V.Undef)), Add(oy_226, Call(n_213, V.Undef)));
b_233 = Arr(Add(ox_225, Call(n_213, V.Undef)), Add(oy_226, Call(n_213, V.Undef)));
PushC(@out_212, ref _mc214[15], Lit(ref _sh[2], _ln[2], ((V)("Q")), Arr(a_232, b_233)));
{ V _t234 = b_233;
{ V _t235 = ListOf(_t234);
{ V _t236 = GetIdx(_t235, 0D);
x_208 = _t236; }
{ V _t237 = GetIdx(_t235, 1D);
y_209 = _t237; }
} }
} else {
if (SEqS(C_223, "C")) {
V a_238 = default;
V b_239 = default;
V c_240 = default;
a_238 = Arr(Add(ox_225, Call(n_213, V.Undef)), Add(oy_226, Call(n_213, V.Undef)));
b_239 = Arr(Add(ox_225, Call(n_213, V.Undef)), Add(oy_226, Call(n_213, V.Undef)));
c_240 = Arr(Add(ox_225, Call(n_213, V.Undef)), Add(oy_226, Call(n_213, V.Undef)));
PushC(@out_212, ref _mc214[16], Lit(ref _sh[3], _ln[3], ((V)("C")), Arr(a_238, b_239, c_240)));
{ V _t241 = c_240;
{ V _t242 = ListOf(_t241);
{ V _t243 = GetIdx(_t242, 0D);
x_208 = _t243; }
{ V _t244 = GetIdx(_t242, 1D);
y_209 = _t244; }
} }
} else {
i_206++;
}
}
}
}
return @out_212;
return default;
}, 1, "parsePath", false);
poseAt_51 = Fn((V _self245, int _argc246, V name_252, V t_253, V key_254, V _a251, V[] _rest247) => {
MC[] _mc261 = _mc;
IC[] _ic259 = _ic;
V st_255 = default;
V P_256 = default;
V id_257 = default;
double tl_258 = 0;
if (_self245.IsNullish) _self245 = GlobalV;
if (Truthy((key_254 is var _t260 && !Truthy(_t260) ? _t260 : GetC(GV("window", ref _ic259[8]), "SquishLazy", ref _ic259[9])))) {
InvokeC(GetC(GV("window", ref _ic259[10]), "SquishLazy", ref _ic259[11]), "need", ref _mc261[17], key_254);
}
st_255 = ((key_254 is var _t262 && !Truthy(_t262) ? _t262 : GetK(STATES_46, ((V)(JsStrBuf.Begin().V(name_252).S("@").V(key_254).End())))) is var _t263 && Truthy(_t263) ? _t263 : GetK(STATES_46, name_252));
P_256 = Object_assign(NewObj(0).V, REST_43);
id_257 = GetC(STATES_46, "idle", ref _ic259[12]);
if (!SEqS(name_252, "idle")) {
double ti_264 = 0;
ti_264 = (ToNum(t_253) % ToNum(GetC(id_257, "loop", ref _ic259[13])));
{
foreach (V _k265 in ForInKeys(GetC(id_257, "k", ref _ic259[14]))) {
V k_266 = default;
k_266 = _k265;
SetK(P_256, k_266, Call(kv_24, V.Undef, GetK(GetC(id_257, "k", ref _ic259[15]), k_266), ((V)(ti_264))));
}
}
}
tl_258 = (Truthy(GetC(st_255, "loop", ref _ic259[18])) ? (ToNum(t_253) % ToNum(GetC(st_255, "loop", ref _ic259[16]))) : Min(ToNum(t_253), ToNum((GetC(st_255, "dur", ref _ic259[17]) is var _t267 && Truthy(_t267) ? _t267 : t_253))));
{
foreach (V _k268 in ForInKeys(GetC(st_255, "k", ref _ic259[19]))) {
V k_269 = default;
k_269 = _k268;
SetK(P_256, k_269, Call(kv_24, V.Undef, GetK(GetC(st_255, "k", ref _ic259[20]), k_269), ((V)(tl_258))));
}
}
if (Truthy(GetC(st_255, "breathe", ref _ic259[21]))) {
V bk_270 = default;
bk_270 = GetC(st_255, "breathe", ref _ic259[22]);
OpSetC(P_256, "sq", 0, ((V)(((FdLibm.Sin((ToNum(t_253) / 640D)) * 0.013) * ToNum(bk_270)))), ref _ic259[23]);
OpSetC(P_256, "lean", 0, ((V)(((FdLibm.Sin((ToNum(t_253) / 1350D)) * 0.4) * ToNum(bk_270)))), ref _ic259[24]);
OpSetC(P_256, "htilt", 0, ((V)(((FdLibm.Sin(((ToNum(t_253) / 1900D) + 1D)) * 0.8) * ToNum(bk_270)))), ref _ic259[25]);
}
return P_256;
return default;
}, 3, "poseAt", false);
setState_53 = Fn((V _self271, int _argc272, V I_278, V name_279, V now_280, V keepQ_281, V[] _rest273) => {
MC[] _mc296 = _mc;
IC[] _ic295 = _ic;
V KS_282 = default;
V st_283 = default;
if (_self271.IsNullish) _self271 = GlobalV;
KS_282 = Fn((V _arrowThis291, int _argc284, V n_290, V _a287, V _a288, V _a289, V[] _rest285) => {
IC[] _ic292 = _ic;
return (GetK(STATES_46, n_290) is var _t294 && Truthy(_t294) ? _t294 : (GetC(I_278, "key", ref _ic292[26]) is var _t293 && !Truthy(_t293) ? _t293 : GetK(STATES_46, ((V)(JsStrBuf.Begin().V(n_290).S("@").V(GetC(I_278, "key", ref _ic292[27])).End())))));
}, 1, "", true);
if (!(Truthy(Call(KS_282, V.Undef, name_279)))) {
name_279 = ((V)("idle"));
}
if (Truthy(GetC(GV("window", ref _ic295[28]), "SquishConfig", ref _ic295[29]))) {
name_279 = InvokeC(GetC(GV("window", ref _ic295[31]), "SquishConfig", ref _ic295[32]), "gateState", ref _mc296[18], GetC(I_278, "ak", ref _ic295[30]), name_279, STATES_46);
}
if (!(Truthy(keepQ_281))) {
SetC(I_278, "queue", Arr(), ref _ic295[33]);
}
if (Truthy(GetC(Call(KS_282, V.Undef, name_279), "seq", ref _ic295[34]))) {
SetC(I_278, "queue", InvokeC(GetC(Call(KS_282, V.Undef, name_279), "seq", ref _ic295[35]), "slice", ref _mc296[19], ((V)(1D))), ref _ic295[36]);
name_279 = GetI(GetC(Call(KS_282, V.Undef, name_279), "seq", ref _ic295[37]), 0);
if (!(Truthy(Call(KS_282, V.Undef, name_279)))) {
name_279 = ((V)("idle"));
}
if (Truthy(GetC(GV("window", ref _ic295[38]), "SquishConfig", ref _ic295[39]))) {
name_279 = InvokeC(GetC(GV("window", ref _ic295[41]), "SquishConfig", ref _ic295[42]), "gateState", ref _mc296[20], GetC(I_278, "ak", ref _ic295[40]), name_279, STATES_46);
}
}
SetC(I_278, "prev", (Truthy(GetC(I_278, "prev", ref _ic295[48])) ? Lit(ref _sh[4], _ln[4], GetC(I_278, "lastP", ref _ic295[43])) : Lit(ref _sh[5], _ln[5], GetC(GetC(I_278, "cur", ref _ic295[44]), "name", ref _ic295[45]), GetC(GetC(I_278, "cur", ref _ic295[46]), "t0", ref _ic295[47]))), ref _ic295[49]);
SetC(I_278, "cur", Lit(ref _sh[6], _ln[6], name_279, now_280), ref _ic295[50]);
SetC(I_278, "bt0", now_280, ref _ic295[51]);
SetC(I_278, "bd", (GetC(Call(KS_282, V.Undef, name_279), "blend", ref _ic295[52]) is var _t297 && Truthy(_t297) ? _t297 : ((V)(280D))), ref _ic295[53]);
SetC(I_278, "evC", ((V)((-1D))), ref _ic295[54]);
SetC(I_278, "evF", NewObj(0).V, ref _ic295[55]);
SetC(I_278, "ctr", NewObj(0).V, ref _ic295[56]);
SetC(I_278, "ctT", NewObj(0).V, ref _ic295[57]);
SetC(I_278, "emL", NewObj(0).V, ref _ic295[58]);
SetC(I_278, "hcy", ((V)(0D)), ref _ic295[59]);
{
V hs_298 = default;
hs_298 = ((GetC(I_278, "key", ref _ic295[60]) is var _t299 && !Truthy(_t299) ? _t299 : GetK(STATES_46, ((V)(JsStrBuf.Begin().V(name_279).S("@").V(GetC(I_278, "key", ref _ic295[61])).End())))) is var _t300 && Truthy(_t300) ? _t300 : GetK(STATES_46, name_279));
if (Truthy(GetC(hs_298, "press", ref _ic295[62]))) {
SetC(I_278, "prsAt", (Truthy(GetC(I_278, "fromM", ref _ic295[66])) ? InvokeC(I_278, "fromM", ref _mc296[21], GetI(GetC(hs_298, "press", ref _ic295[63]), 0), GetI(GetC(hs_298, "press", ref _ic295[64]), 1)) : GetC(hs_298, "press", ref _ic295[65])), ref _ic295[67]);
}
}
st_283 = Call(KS_282, V.Undef, name_279);
if (Truthy(GetC(st_283, "tap", ref _ic295[68]))) {
V tp_301 = default;
tp_301 = (Truthy(GetC(I_278, "fromM", ref _ic295[72])) ? InvokeC(I_278, "fromM", ref _mc296[22], GetI(GetC(st_283, "tap", ref _ic295[69]), 0), GetI(GetC(st_283, "tap", ref _ic295[70]), 1)) : GetC(st_283, "tap", ref _ic295[71]));
PushC(GetC(I_278, "shots", ref _ic295[73]), ref _mc296[23], Lit(ref _sh[7], _ln[7], DENT_52, now_280, GetI(tp_301, 0), GetI(tp_301, 1)));
}
if (Truthy(GetC(I_278, "onState", ref _ic295[74]))) {
InvokeC(I_278, "onState", ref _mc296[24], name_279);
}
return default;
}, 4, "setState", false);
fire_54 = Fn((V _self302, int _argc303, V I_309, V e_310, V now_311, V _a308, V[] _rest304) => {
IC[] _ic314 = _ic;
V n_312 = default;
V st_313 = default;
if (_self302.IsNullish) _self302 = GlobalV;
n_312 = GetI(e_310, 1);
SetK(GetC(I_309, "ctr", ref _ic314[76]), n_312, Add((GetK(GetC(I_309, "ctr", ref _ic314[75]), n_312) is var _t315 && Truthy(_t315) ? _t315 : ((V)(0D))), ((V)(1D))));
SetK(GetC(I_309, "ctT", ref _ic314[77]), n_312, now_311);
if ((SEqS(n_312, "blink") || SEqS(n_312, "blink2"))) {
SetC(I_309, "blinkT", now_311, ref _ic314[78]);
SetC(I_309, "dbl", (SEqS(n_312, "blink2") ? V.True : V.False), ref _ic314[79]);
SetC(I_309, "blinkAt", Add(now_311, ((V)(2600D))), ref _ic314[80]);
} else {
if (SEqS(n_312, "poke")) {
Call(poke_55, V.Undef, I_309, GetI(e_310, 2), GetI(e_310, 3), now_311);
} else {
if (SEqS(n_312, "emit")) {
Call(emit_59, V.Undef, I_309, GetI(e_310, 2), GetI(e_310, 3), GetI(e_310, 4));
}
}
}
st_313 = GetK(STATES_46, GetC(GetC(I_309, "cur", ref _ic314[81]), "name", ref _ic314[82]));
if (Truthy((GetC(st_313, "on", ref _ic314[83]) is var _t316 && !Truthy(_t316) ? _t316 : GetK(GetC(st_313, "on", ref _ic314[84]), n_312)))) {
InvokeK(GetC(st_313, "on", ref _ic314[85]), n_312, I_309, e_310, now_311);
}
return default;
}, 3, "fire", false);
poke_55 = Fn((V _self317, int _argc318, V I_324, V x_325, V y_326, V now_327, V[] _rest319) => {
MC[] _mc329 = _mc;
IC[] _ic328 = _ic;
if (_self317.IsNullish) _self317 = GlobalV;
PushC(GetC(I_324, "shots", ref _ic328[86]), ref _mc329[25], Lit(ref _sh[8], _ln[8], Call(POKE_48, V.Undef, ((V)((LtN(x_325, 50D) ? 1D : (-1D))))), now_327, x_325, y_326));
return default;
}, 4, "poke", false);
region_56 = Fn((V _self330, int _argc331, V I_337, V x_338, V y_339, V _a336, V[] _rest332) => {
MC[] _mc347 = _mc;
IC[] _ic344 = _ic;
V P_340 = default;
double dx_341 = 0;
double dh_342 = 0;
V L_343 = default;
if (_self330.IsNullish) _self330 = GlobalV;
P_340 = (GetC(I_337, "lastP", ref _ic344[87]) is var _t345 && Truthy(_t345) ? _t345 : REST_43);
x_338 = ((V)((ToNum(x_338) - ToNum(GetC(P_340, "x", ref _ic344[88])))));
y_339 = Add(y_339, GetC(P_340, "lift", ref _ic344[89]));
if (Truthy(GetC(I_337, "toM", ref _ic344[90]))) {
{ V _t346 = InvokeC(I_337, "toM", ref _mc347[26], x_338, y_339);
{ V _t348 = ListOf(_t346);
{ V _t349 = GetIdx(_t348, 0D);
x_338 = _t349; }
{ V _t350 = GetIdx(_t348, 1D);
y_339 = _t350; }
} }
}
dx_341 = (ToNum(x_338) - 50D);
dh_342 = Hypot(dx_341, (ToNum(y_339) - 46D));
L_343 = ((dx_341 < 0D) ? V.True : V.False);
if (((GtN(x_338, 74D) && GtN(y_339, 56D)) && LtN(y_339, 92D))) {
return ((V)("tail"));
}
if (GtN(y_339, 87D)) {
return ((V)((Truthy(L_343) ? "footL" : "footR")));
}
if ((LtN(y_339, 30D) && (System.Math.Abs(dx_341) > 9D))) {
return ((V)((Truthy(L_343) ? "earL" : "earR")));
}
if ((GeN(y_339, 70D) && (System.Math.Abs(dx_341) < 13D))) {
return ((V)("belly"));
}
if ((GeN(y_339, 64D) && (System.Math.Abs(dx_341) >= 13D))) {
return ((V)((Truthy(L_343) ? "sideL" : "sideR")));
}
if ((dh_342 < 31D)) {
if (LtN(y_339, 38D)) {
return ((V)("head"));
}
if ((((System.Math.Abs(dx_341) < 6D) && GeN(y_339, 50D)) && LtN(y_339, 62D))) {
return ((V)("nose"));
}
if (((GeN(y_339, 40D) && LtN(y_339, 52D)) && (System.Math.Abs((System.Math.Abs(dx_341) - 12D)) < 6D))) {
return ((V)((Truthy(L_343) ? "eyeL" : "eyeR")));
}
if (LtN(y_339, 50D)) {
return ((V)("head"));
}
return ((V)((Truthy(L_343) ? "cheekL" : "cheekR")));
}
return ((V)((Truthy(L_343) ? "sideL" : "sideR")));
return default;
}, 3, "region", false);
where_58 = FnTup((V _self351, int _argc352, V I_358, V w_359, V _a356, V _a357, V[] _rest353) => {
MC[] _mc365 = _mc;
IC[] _ic362 = _ic;
V p_360 = default;
double sd_361 = 0;
if (_self351.IsNullish) _self351 = GlobalV;
if (w_359.IsArr) {
return new Tup(GetI(w_359, 0), GetI(w_359, 1), ((V)((LtN(GetI(w_359, 0), 50D) ? (-1D) : 1D))));
}
p_360 = ((GetC(I_358, "W", ref _ic362[91]) is var _t363 && !Truthy(_t363) ? _t363 : GetK(GetC(I_358, "W", ref _ic362[92]), w_359)) is var _t364 && Truthy(_t364) ? _t364 : Arr(((V)(50D)), ((V)(50D))));
sd_361 = (Truthy(InvokeC(NewRegExp(RX3, "L$", ""), "test", ref _mc365[28], w_359)) ? (-1D) : (Truthy((InvokeC(NewRegExp(RX2, "R$", ""), "test", ref _mc365[27], w_359) is var _t366 && Truthy(_t366) ? _t366 : (SEqS(w_359, "tail") ? V.True : V.False))) ? 1D : 0D));
return new Tup(GetI(p_360, 0), GetI(p_360, 1), ((V)(sd_361)));
return default;
}, 2, "where", false);
emit_59 = Fn((V _self367, int _argc368, V I_374, V name_375, V w_376, V n_377, V[] _rest369) => {
MC[] _mc390 = _mc;
IC[] _ic383 = _ic;
V q_378 = default;
V x_379 = default;
V y_380 = default;
V sd_381 = default;
if (_self367.IsNullish) _self367 = GlobalV;
q_378 = GetK(PRE_57, name_375);
if (!(Truthy(q_378))) {
return default;
}
{ Tup _t382 = CallT(where_58, V.Undef, I_374, w_376).Listed();
x_379 = _t382.Get(0);
y_380 = _t382.Get(1);
sd_381 = _t382.Get(2);
}
n_377 = (n_377 is var _t384 && Truthy(_t384) ? _t384 : GetC(q_378, "n", ref _ic383[93]));
{
double i_385 = 0;
i_385 = 0D;
while (true) {
if (!((Lt(((V)(i_385)), n_377) && LtN(GetLen(GetC(I_374, "parts", ref _ic383[94])), 140D)))) break;
double a_387 = 0;
double m_388 = 0;
V side_389 = default;
a_387 = (ToNum(InvokeC(GV("Math", ref _ic383[95]), "random", ref _mc390[29])) * TAU_12);
m_388 = (ToNum(InvokeC(GV("Math", ref _ic383[96]), "random", ref _mc390[30])) * ToNum(GetC(q_378, "sp", ref _ic383[97])));
side_389 = (Truthy(GetC(q_378, "out", ref _ic383[99])) ? (sd_381 is var _t391 && Truthy(_t391) ? _t391 : ((V)((LtN(InvokeC(GV("Math", ref _ic383[98]), "random", ref _mc390[31]), 0.5) ? (-1D) : 1D)))) : ((V)(1D)));
PushC(GetC(I_374, "parts", ref _ic383[116]), ref _mc390[36], Lit(ref _sh[9], _ln[9], Add(x_379, ((V)((FdLibm.Cos(a_387) * 0.6)))), Add(y_380, ((V)((FdLibm.Sin(a_387) * 0.6)))), ((V)(((ToNum((GetC(q_378, "vx", ref _ic383[100]) is var _t392 && Truthy(_t392) ? _t392 : ((V)(0D)))) * ToNum(side_389)) + (FdLibm.Cos(a_387) * m_388)))), Add((GetC(q_378, "vy", ref _ic383[101]) is var _t393 && Truthy(_t393) ? _t393 : ((V)(0D))), ((V)(((FdLibm.Sin(a_387) * m_388) * 0.7)))), GetC(q_378, "g", ref _ic383[102]), ((V)((ToNum(GetC(q_378, "life", ref _ic383[103])) * (0.8 + (ToNum(InvokeC(GV("Math", ref _ic383[104]), "random", ref _mc390[32])) * 0.4))))), ((V)(0D)), Add(GetI(GetC(q_378, "r", ref _ic383[105]), 0), ((V)((ToNum(InvokeC(GV("Math", ref _ic383[106]), "random", ref _mc390[33])) * (ToNum(GetI(GetC(q_378, "r", ref _ic383[107]), 1)) - ToNum(GetI(GetC(q_378, "r", ref _ic383[108]), 0))))))), (Truthy(GetC(q_378, "col", ref _ic383[112])) ? GetIdx(GetC(q_378, "col", ref _ic383[109]), System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic383[110]), "random", ref _mc390[34])) * ToNum(GetLen(GetC(q_378, "col", ref _ic383[111])))))) : ((V)("#fff"))), GetC(q_378, "kind", ref _ic383[113]), ((V)((ToNum(InvokeC(GV("Math", ref _ic383[114]), "random", ref _mc390[35])) * TAU_12))), (Truthy(GetC(q_378, "hop", ref _ic383[115])) ? y_380 : V.Null)));
i_385++;
}
}
return default;
}, 4, "emit", false);
drawParts_60 = Fn((V _self394, int _argc395, V I_401, V dt_402, V _a399, V _a400, V[] _rest396) => {
MC[] _mc436 = _mc;
IC[] _ic435 = _ic;
JsStrBuf h_403 = null;
if (_self394.IsNullish) _self394 = GlobalV;
h_403 = new JsStrBuf("");
SetC(I_401, "parts", InvokeC(GetC(I_401, "parts", ref _ic435[212]), "filter", ref _mc436[38], Fn((V _arrowThis411, int _argc404, V p_410, V _a407, V _a408, V _a409, V[] _rest405) => {
MC[] _mc416 = _mc;
IC[] _ic415 = _ic;
double u_412 = 0;
double op_413 = 0;
V tr_414 = default;
OpSetC(p_410, "age", 0, ((V)((ToNum(dt_402) * 1000D))), ref _ic415[117]);
if (Gt(GetC(p_410, "age", ref _ic415[118]), GetC(p_410, "life", ref _ic415[119]))) {
return (false ? V.True : V.False);
}
OpSetC(p_410, "vy", 0, ((V)((ToNum(GetC(p_410, "g", ref _ic415[120])) * ToNum(dt_402)))), ref _ic415[121]);
OpSetC(p_410, "x", 0, ((V)((ToNum(GetC(p_410, "vx", ref _ic415[122])) * ToNum(dt_402)))), ref _ic415[123]);
OpSetC(p_410, "y", 0, ((V)((ToNum(GetC(p_410, "vy", ref _ic415[124])) * ToNum(dt_402)))), ref _ic415[125]);
if (((!GetC(p_410, "gy", ref _ic415[126]).IsNullish && Gt(GetC(p_410, "y", ref _ic415[127]), GetC(p_410, "gy", ref _ic415[128]))) && GtN(GetC(p_410, "vy", ref _ic415[129]), 0D))) {
SetC(p_410, "y", GetC(p_410, "gy", ref _ic415[130]), ref _ic415[131]);
SetC(p_410, "vy", ((V)(((-24D) * (0.85 + (ToNum(InvokeC(GV("Math", ref _ic415[132]), "random", ref _mc416[37])) * 0.3))))), ref _ic415[133]);
SetC(p_410, "land", GetC(p_410, "age", ref _ic415[134]), ref _ic415[135]);
}
u_412 = (ToNum(GetC(p_410, "age", ref _ic415[136])) / ToNum(GetC(p_410, "life", ref _ic415[137])));
op_413 = H423((Min(1D, (u_412 * 8D)) * (1D - H417(((u_412 - 0.7) / 0.3)))));
tr_414 = ((V)(JsStrBuf.Begin().S("translate(").N(H423(ToNum(GetC(p_410, "x", ref _ic415[138])))).S(" ").N(H423(ToNum(GetC(p_410, "y", ref _ic415[139])))).S(")").End()));
if (SEqS(GetC(p_410, "kind", ref _ic415[140]), "dot")) {
h_403.S("<circle cx=\"").N(H423(ToNum(GetC(p_410, "x", ref _ic415[141])))).S("\" cy=\"").N(H423(ToNum(GetC(p_410, "y", ref _ic415[142])))).S("\" r=\"").N(H423(ToNum(GetC(p_410, "r", ref _ic415[143])))).S("\" fill=\"").V(GetC(p_410, "col", ref _ic415[144])).S("\" opacity=\"").N(op_413).S("\"/>");
} else {
if (SEqS(GetC(p_410, "kind", ref _ic415[145]), "drop")) {
h_403.S("<path transform=\"").V(tr_414).S(" rotate(").N(H423((FdLibm.Atan2((-ToNum(GetC(p_410, "vx", ref _ic415[146]))), ToNum(GetC(p_410, "vy", ref _ic415[147]))) / D2R_11))).S(") scale(").N(H423(ToNum(GetC(p_410, "r", ref _ic415[148])))).S(")\" d=\"M0 -2 Q1.4 0.4 0 1.3 Q-1.4 0.4 0 -2Z\" fill=\"").V(GetC(p_410, "col", ref _ic415[149])).S("\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"").N(op_413).S("\"/>");
} else {
if (SEqS(GetC(p_410, "kind", ref _ic415[150]), "bubble")) {
double pop_425 = 0;
double rr_426 = 0;
pop_425 = H417(((u_412 - 0.88) / 0.12));
rr_426 = (ToNum(GetC(p_410, "r", ref _ic415[151])) * (1D + (pop_425 * 0.4)));
h_403.S("<g opacity=\"").N(H423((op_413 * (1D - pop_425)))).S("\"><circle cx=\"").N(H423(ToNum(Add(GetC(p_410, "x", ref _ic415[152]), ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_410, "age", ref _ic415[153])) / 300D))), GetC(p_410, "ph", ref _ic415[154])))) * 1.2))))))).S("\" cy=\"").N(H423(ToNum(GetC(p_410, "y", ref _ic415[155])))).S("\" r=\"").N(H423(rr_426)).S("\" fill=\"rgba(215,240,255,0.35)\" stroke=\"#ffffff\" stroke-width=\"0.45\"/><circle cx=\"").N(H423((ToNum(GetC(p_410, "x", ref _ic415[156])) - (rr_426 * 0.35)))).S("\" cy=\"").N(H423((ToNum(GetC(p_410, "y", ref _ic415[157])) - (rr_426 * 0.35)))).S("\" r=\"").N(H423((rr_426 * 0.22))).S("\" fill=\"#ffffff\"/></g>");
} else {
if (SEqS(GetC(p_410, "kind", ref _ic415[158]), "star")) {
h_403.S("<path d=\"").V(Call(star4_41, V.Undef, GetC(p_410, "x", ref _ic415[159]), GetC(p_410, "y", ref _ic415[160]), ((V)((ToNum(GetC(p_410, "r", ref _ic415[161])) * (0.6 + (0.6 * FdLibm.Sin((System.Math.PI * u_412))))))))).S("\" fill=\"").V(GetC(p_410, "col", ref _ic415[162])).S("\" opacity=\"").N(op_413).S("\"/>");
} else {
if (SEqS(GetC(p_410, "kind", ref _ic415[163]), "heart")) {
h_403.S("<path transform=\"").V(tr_414).S(" scale(").N(H423((ToNum(GetC(p_410, "r", ref _ic415[164])) * (0.8 + (u_412 * 0.5))))).S(")\" d=\"M0 2.6 C-4.6 -0.6 -3.4 -5.6 0 -3 C3.4 -5.6 4.6 -0.6 0 2.6Z\" fill=\"#ff5c9e\" stroke=\"#ffffff\" stroke-width=\"0.5\" opacity=\"").N(op_413).S("\"/>");
} else {
if (SEqS(GetC(p_410, "kind", ref _ic415[165]), "wave")) {
double w_427 = 0;
w_427 = (FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_410, "age", ref _ic415[166])) / 260D))), GetC(p_410, "ph", ref _ic415[167])))) * 1.2);
h_403.S("<path transform=\"").V(tr_414).S(" scale(").N(H423(ToNum(GetC(p_410, "r", ref _ic415[168])))).S(")\" d=\"M0 0 q").N(H423(((-1.6) + w_427))).S(" -2 0 -4 q").N(H423((1.6 + w_427))).S(" -2 0 -4\" stroke=\"").V(GetC(p_410, "col", ref _ic415[169])).S("\" stroke-width=\"1.1\" fill=\"none\" stroke-linecap=\"round\" opacity=\"").N(H423((op_413 * 0.9))).S("\"/>");
} else {
if (SEqS(GetC(p_410, "kind", ref _ic415[170]), "wisp")) {
double s_428 = 0;
double dr_429 = 0;
s_428 = (ToNum(GetC(p_410, "r", ref _ic415[171])) * (0.8 + (u_412 * 0.6)));
dr_429 = (LtN(GetC(p_410, "vx", ref _ic415[172]), 0D) ? (-1D) : 1D);
h_403.S("<path transform=\"").V(tr_414).S(" scale(").N(H423((dr_429 * s_428))).S(" ").N(H423(s_428)).S(")\" d=\"M-5 0 Q-2 -1.6 1 0 T5 -0.6 Q7 -1.6 6 -3 Q4.6 -3.6 4.6 -2.2\" stroke=\"").V(GetC(p_410, "col", ref _ic415[173])).S("\" stroke-width=\"").N(H423((0.9 / s_428))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"").N(H423((op_413 * 0.9))).S("\"/>");
} else {
if (SEqS(GetC(p_410, "kind", ref _ic415[174]), "leaf")) {
double sw_430 = 0;
sw_430 = FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_410, "age", ref _ic415[175])) / 260D))), GetC(p_410, "ph", ref _ic415[176]))));
h_403.S("<path transform=\"translate(").N(H423(ToNum(Add(GetC(p_410, "x", ref _ic415[177]), ((V)((sw_430 * 2.2))))))).S(" ").N(H423(ToNum(GetC(p_410, "y", ref _ic415[178])))).S(") rotate(").N(H423(((ToNum(GetC(p_410, "ph", ref _ic415[179])) * 57D) + (sw_430 * 55D)))).S(") scale(").N(H423(ToNum(GetC(p_410, "r", ref _ic415[180])))).S(")\" d=\"M0 -2.6 Q1.8 -0.8 0.3 2.3 L0 2.9 L-0.3 2.3 Q-1.8 -0.8 0 -2.6Z\" fill=\"").V(GetC(p_410, "col", ref _ic415[181])).S("\" stroke=\"#ffffff\" stroke-width=\"0.25\" opacity=\"").N(op_413).S("\"/>");
} else {
if (SEqS(GetC(p_410, "kind", ref _ic415[182]), "duck")) {
double sq_431 = 0;
double wd_432 = 0;
double dr_433 = 0;
double s_434 = 0;
sq_431 = ((!GetC(p_410, "land", ref _ic415[185]).IsNullish && ((ToNum(GetC(p_410, "age", ref _ic415[186])) - ToNum(GetC(p_410, "land", ref _ic415[187]))) < 140D)) ? (1D - H417(((ToNum(GetC(p_410, "age", ref _ic415[183])) - ToNum(GetC(p_410, "land", ref _ic415[184]))) / 140D))) : 0D);
wd_432 = (FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_410, "age", ref _ic415[188])) / 110D))), GetC(p_410, "ph", ref _ic415[189])))) * 14D);
dr_433 = (LtN(GetC(p_410, "vx", ref _ic415[190]), 0D) ? (-1D) : 1D);
s_434 = (ToNum(GetC(p_410, "r", ref _ic415[191])) * 1.5);
h_403.S("<g transform=\"").V(tr_414).S(" scale(").N(H423(((dr_433 * s_434) * (1D + (sq_431 * 0.18))))).S(" ").N(H423((s_434 * (1D - (sq_431 * 0.22))))).S(") rotate(").N(H423(wd_432)).S(")\" opacity=\"").N(op_413).S("\"><ellipse cx=\"0.2\" cy=\"-2\" rx=\"3.5\" ry=\"2.3\" fill=\"#e9a512\"/><ellipse cx=\"-0.2\" cy=\"-2.4\" rx=\"3.1\" ry=\"1.9\" fill=\"#ffd43b\"/><path d=\"M-3 -2.6 L-4.5 -4.2 L-2.4 -3.5Z\" fill=\"#ffd43b\"/><path d=\"M-1.6 -2.6 Q0 -1.2 1.4 -2.6\" stroke=\"#e9a512\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"1.95\" cy=\"-4.85\" r=\"1.85\" fill=\"#e9a512\"/><circle cx=\"1.8\" cy=\"-5\" r=\"1.75\" fill=\"#ffd43b\"/><ellipse cx=\"3.7\" cy=\"-4.6\" rx=\"1.05\" ry=\"0.5\" fill=\"#ff8a2a\"/><circle cx=\"2.4\" cy=\"-5.4\" r=\"0.36\" fill=\"#2a1a30\"/><ellipse cx=\"1.1\" cy=\"-5.8\" rx=\"0.6\" ry=\"0.35\" fill=\"#fff8d0\"/><ellipse cx=\"-1.2\" cy=\"-3.3\" rx=\"1\" ry=\"0.4\" fill=\"#fff8d0\" opacity=\"0.8\"/></g>");
} else {
if (SEqS(GetC(p_410, "kind", ref _ic415[192]), "haze")) {
h_403.S("<circle cx=\"").N(H423(ToNum(GetC(p_410, "x", ref _ic415[193])))).S("\" cy=\"").N(H423(ToNum(GetC(p_410, "y", ref _ic415[194])))).S("\" r=\"").N(H423((ToNum(GetC(p_410, "r", ref _ic415[195])) * (0.8 + (u_412 * 1.1))))).S("\" fill=\"url(#phz").V(GetC(I_401, "u", ref _ic415[196])).S(")\" opacity=\"").N(op_413).S("\"/>");
} else {
if (SEqS(GetC(p_410, "kind", ref _ic415[197]), "puff")) {
h_403.S("<circle cx=\"").N(H423(ToNum(GetC(p_410, "x", ref _ic415[198])))).S("\" cy=\"").N(H423(ToNum(GetC(p_410, "y", ref _ic415[199])))).S("\" r=\"").N(H423((ToNum(GetC(p_410, "r", ref _ic415[200])) * (0.7 + (u_412 * 0.8))))).S("\" fill=\"").V(GetC(p_410, "col", ref _ic415[201])).S("\" opacity=\"").N(H423((op_413 * 0.85))).S("\"/>");
} else {
if (SEqS(GetC(p_410, "kind", ref _ic415[202]), "seed")) {
h_403.S("<ellipse cx=\"").N(H423(ToNum(GetC(p_410, "x", ref _ic415[203])))).S("\" cy=\"").N(H423(ToNum(GetC(p_410, "y", ref _ic415[204])))).S("\" rx=\"").N(H423((ToNum(GetC(p_410, "r", ref _ic415[205])) * 0.7))).S("\" ry=\"").N(H423(ToNum(GetC(p_410, "r", ref _ic415[206])))).S("\" fill=\"").V(GetC(p_410, "col", ref _ic415[207])).S("\" opacity=\"").N(op_413).S("\"/>");
} else {
if (SEqS(GetC(p_410, "kind", ref _ic415[208]), "note")) {
h_403.S("<g transform=\"").V(tr_414).S(" rotate(").N(H423((FdLibm.Sin((ToNum(GetC(p_410, "age", ref _ic415[209])) / 200D)) * 12D))).S(")\" opacity=\"").N(op_413).S("\"><ellipse cx=\"0\" cy=\"0\" rx=\"1.5\" ry=\"1.1\" fill=\"").V(GetC(p_410, "col", ref _ic415[210])).S("\" transform=\"rotate(-20)\"/><path d=\"M1.3 -0.3 L1.3 -5 Q3 -4.2 3.3 -2.6\" stroke=\"").V(GetC(p_410, "col", ref _ic415[211])).S("\" stroke-width=\"0.8\" fill=\"none\" stroke-linecap=\"round\"/></g>");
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
}, 1, "", true)), ref _ic435[213]);
return ((V)(h_403.Str));
return default;
}, 2, "drawParts", false);
wPrep_61 = Fn((V _self437, int _argc438, V I_444, V _a441, V _a442, V _a443, V[] _rest439) => {
MC[] _mc466 = _mc;
IC[] _ic454 = _ic;
V fx_445 = default;
V par_446 = default;
V NS_447 = default;
V mkE_448 = default;
V df_449 = default;
V cp_450 = default;
V rc_451 = default;
V b_452 = default;
V g_453 = default;
if (_self437.IsNullish) _self437 = GlobalV;
fx_445 = GetC(I_444, "fxG", ref _ic454[214]);
par_446 = (fx_445 is var _t455 && !Truthy(_t455) ? _t455 : GetC(fx_445, "parentNode", ref _ic454[215]));
if (!(Truthy(par_446))) {
return V.Null;
}
NS_447 = ((V)("http://www.w3.org/2000/svg"));
mkE_448 = Fn((V _arrowThis463, int _argc456, V n_462, V _a459, V _a460, V _a461, V[] _rest457) => {
MC[] _mc465 = _mc;
IC[] _ic464 = _ic;
return InvokeC(GV("document", ref _ic464[216]), "createElementNS", ref _mc465[39], NS_447, n_462);
}, 1, "", true);
df_449 = Call(mkE_448, V.Undef, ((V)("defs")));
cp_450 = Call(mkE_448, V.Undef, ((V)("clipPath")));
rc_451 = Call(mkE_448, V.Undef, ((V)("rect")));
InvokeC(cp_450, "setAttribute", ref _mc466[40], ((V)("id")), ((V)(JsStrBuf.Begin().S("wcl").V(GetC(I_444, "u", ref _ic454[217])).End())));
InvokeC(cp_450, "setAttribute", ref _mc466[41], ((V)("clipPathUnits")), ((V)("userSpaceOnUse")));
InvokeC(rc_451, "setAttribute", ref _mc466[42], ((V)("x")), ((V)((-300D))));
InvokeC(rc_451, "setAttribute", ref _mc466[43], ((V)("y")), ((V)((-400D))));
InvokeC(rc_451, "setAttribute", ref _mc466[44], ((V)("width")), ((V)(700D)));
InvokeC(rc_451, "setAttribute", ref _mc466[45], ((V)("height")), ((V)(500D)));
InvokeC(cp_450, "appendChild", ref _mc466[46], rc_451);
InvokeC(df_449, "appendChild", ref _mc466[47], cp_450);
InvokeC(par_446, "insertBefore", ref _mc466[48], df_449, GetC(par_446, "firstChild", ref _ic454[218]));
b_452 = Call(mkE_448, V.Undef, ((V)("g")));
g_453 = Call(mkE_448, V.Undef, ((V)("g")));
InvokeC(new ArrBuilder().Spread(GetC(par_446, "childNodes", ref _ic454[220])).V, "forEach", ref _mc466[50], Fn((V _arrowThis474, int _argc467, V n_473, V _a470, V _a471, V _a472, V[] _rest468) => {
MC[] _mc476 = _mc;
IC[] _ic475 = _ic;
if (((SEq(n_473, fx_445) || SEq(n_473, df_449)) || SEqS(GetC(n_473, "nodeName", ref _ic475[219]), "defs"))) {
return default;
}
InvokeC(g_453, "appendChild", ref _mc476[49], n_473);
return default;
}, 1, "", true));
InvokeC(par_446, "insertBefore", ref _mc466[51], g_453, fx_445);
InvokeC(par_446, "insertBefore", ref _mc466[52], b_452, g_453);
return Lit(ref _sh[10], _ln[10], g_453, b_452, rc_451, (false ? V.True : V.False), V.Null, V.Null, V.Null);
return default;
}, 1, "wPrep", false);
dustBath_64 = Fn((V _self477, int _argc478, V I_484, V P_485, V now_486, V _a483, V[] _rest479) => {
MC[] _mc523 = _mc;
IC[] _ic519 = _ic;
double s_487 = 0;
double hz_488 = 0;
V u_489 = default;
double cx_490 = 0;
double rx_491 = 0;
double ry_492 = 0;
double rim_493 = 0;
double wh_494 = 0;
double brx_495 = 0;
double bry_496 = 0;
double by_497 = 0;
double al_498 = 0;
double T_499 = 0;
V arc_500 = default;
V lvl_501 = default;
V blob_502 = default;
double sy_503 = 0;
double srx_504 = 0;
double sry_505 = 0;
JsStrBuf sp_506 = null;
JsStrBuf gr_507 = null;
JsStrBuf hzB_508 = null;
JsStrBuf hzF_509 = null;
JsStrBuf st_510 = null;
V hy_511 = default;
V ha_512 = default;
V hb_513 = default;
V hy2_514 = default;
V ha2_515 = default;
V hb2_516 = default;
JsStrBuf heap_517 = null;
double dk_518 = 0;
if (_self477.IsNullish) _self477 = GlobalV;
s_487 = H419(ToNum((GetC(P_485, "dbb", ref _ic519[221]) is var _t520 && Truthy(_t520) ? _t520 : ((V)(0D)))), 0D, 1.3);
hz_488 = (H419(ToNum((GetC(P_485, "dbh", ref _ic519[222]) is var _t521 && Truthy(_t521) ? _t521 : ((V)(0D)))), 0D, 1D) * H419(s_487, 0D, 1D));
if ((s_487 < 0.02)) {
if (Truthy((GetC(I_484, "dbG", ref _ic519[223]) is var _t522 && !Truthy(_t522) ? _t522 : GetC(I_484, "dbOn", ref _ic519[224])))) {
SetC(GetC(I_484, "dbG", ref _ic519[225]), "innerHTML", ((V)("")), ref _ic519[226]);
SetC(I_484, "dbOn", (false ? V.True : V.False), ref _ic519[227]);
InvokeC(GetC(I_484, "root", ref _ic519[228]), "removeAttribute", ref _mc523[53], ((V)("clip-path")));
}
return ((V)(""));
}
if (!(Truthy(GetC(I_484, "dbG", ref _ic519[229])))) {
SetC(I_484, "dbG", InvokeC(GV("document", ref _ic519[230]), "createElementNS", ref _mc523[54], ((V)("http://www.w3.org/2000/svg")), ((V)("g"))), ref _ic519[231]);
InvokeC(GetC(GetC(I_484, "root", ref _ic519[234]), "parentNode", ref _ic519[235]), "insertBefore", ref _mc523[55], GetC(I_484, "dbG", ref _ic519[232]), GetC(I_484, "root", ref _ic519[233]));
}
u_489 = GetC(I_484, "u", ref _ic519[236]);
cx_490 = 50D;
rx_491 = (46D * s_487);
ry_492 = (11.5 * s_487);
rim_493 = (79D + (9D * (1D - Min(1D, s_487))));
wh_494 = (11D * s_487);
brx_495 = (rx_491 * 0.94);
bry_496 = (ry_492 * 0.94);
by_497 = (rim_493 + wh_494);
al_498 = H423(H419((s_487 * 3D), 0D, 1D));
T_499 = (ToNum((now_486 is var _t524 && Truthy(_t524) ? _t524 : ((V)(0D)))) / 1000D);
arc_500 = Fn((V _arrowThis535, int _argc525, V y_531, V a_532, V b_533, V up_534, V[] _rest526) => {
return ((V)(JsStrBuf.Begin().S("M").N(H423((cx_490 - ToNum(a_532)))).S(" ").N(H423(ToNum(y_531))).S("A").N(H423(ToNum(a_532))).S(" ").N(H423(ToNum(b_533))).S(" 0 0 ").N((Truthy(up_534) ? 1D : 0D)).S(" ").N(H423(ToNum(Add(((V)(cx_490)), a_532)))).S(" ").N(H423(ToNum(y_531))).End()));
}, 4, "", true);
lvl_501 = FnTup((V _arrowThis543, int _argc536, V f_542, V _a539, V _a540, V _a541, V[] _rest537) => {
return new Tup(((V)((rim_493 + (wh_494 * ToNum(f_542))))), ((V)((rx_491 + ((brx_495 - rx_491) * ToNum(f_542))))), ((V)((ry_492 + ((bry_496 - ry_492) * ToNum(f_542))))));
}, 1, "", true);
blob_502 = Fn((V _arrowThis554, int _argc544, V x_550, V y_551, V r_552, V o_553, V[] _rest545) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N(H423(ToNum(x_550))).S("\" cy=\"").N(H423(ToNum(y_551))).S("\" r=\"").N(H423(ToNum(r_552))).S("\" fill=\"url(#dbh").V(u_489).S(")\" opacity=\"").N(H423(ToNum(o_553))).S("\"/>").End()));
}, 4, "", true);
sy_503 = (rim_493 + (3D * s_487));
srx_504 = (rx_491 - (2.6 * s_487));
sry_505 = (ry_492 - (0.6 * s_487));
sp_506 = JsStrBuf.Local("");
{
double i_555 = 0;
i_555 = 0D;
while (true) {
if (!((i_555 < 26D))) break;
double a_557 = 0;
double rr_558 = 0;
a_557 = (i_555 * 2.4);
rr_558 = (((0.15 + (((i_555 * 7D) % 10D) / 11.5)) * srx_504) * 0.92);
sp_506.S("<circle cx=\"").N(H423((cx_490 + (FdLibm.Cos(a_557) * rr_558)))).S("\" cy=\"").N(H423((sy_503 + ((((FdLibm.Sin(a_557) * rr_558) * sry_505) / srx_504) * 0.85)))).S("\" r=\"").N(H423(((0.3 + ((i_555 % 3D) * 0.12)) * s_487))).S("\" fill=\"").S((NumTruthy((i_555 % 2D)) ? "#bdb2a2" : "#fbf8f3")).S("\" opacity=\"0.6\"/>");
i_555++;
}
}
gr_507 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-24D))), ((V)((-2.5))), ((V)(9D)), ((V)(0.9))), Arr(((V)((-6D))), ((V)(1.2)), ((V)(12D)), ((V)(1.1))), Arr(((V)(17D)), ((V)((-1.4))), ((V)(10D)), ((V)(0.8))), Arr(((V)(29D)), ((V)(2.6)), ((V)(7D)), ((V)(0.7))), Arr(((V)((-31D))), ((V)(3.2)), ((V)(6D)), ((V)(0.6)))), "forEach", ref _mc523[56], Fn((V _arrowThis574, int _argc559, V _a561, V _a562, V _a563, V _a564, V[] _rest560) => {
double x_575 = 0;
double y_576 = 0;
double ww_577 = 0;
V dx_567 = default;
V dy_569 = default;
V w_571 = default;
V b_573 = default;
{ V _t565 = ListOf(_a561);
{ V _t566 = GetIdx(_t565, 0D);
dx_567 = _t566; }
{ V _t568 = GetIdx(_t565, 1D);
dy_569 = _t568; }
{ V _t570 = GetIdx(_t565, 2D);
w_571 = _t570; }
{ V _t572 = GetIdx(_t565, 3D);
b_573 = _t572; }
}
x_575 = (cx_490 + (ToNum(dx_567) * s_487));
y_576 = (sy_503 + (ToNum(dy_569) * s_487));
ww_577 = (ToNum(w_571) * s_487);
gr_507.S("<path d=\"M").N(H423((x_575 - ww_577))).S(" ").N(H423(y_576)).S("Q").N(H423(x_575)).S(" ").N(H423((y_576 + ((ToNum(b_573) * 1.6) * s_487)))).S(" ").N(H423((x_575 + ww_577))).S(" ").N(H423(y_576)).S("\" stroke=\"#c3b8a8\" stroke-width=\"").N(H423((0.7 * s_487))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.55\"/><path d=\"M").N(H423((x_575 - (ww_577 * 0.9)))).S(" ").N(H423((y_576 - (0.6 * s_487)))).S("Q").N(H423(x_575)).S(" ").N(H423(((y_576 + ((ToNum(b_573) * 1.6) * s_487)) - (0.6 * s_487)))).S(" ").N(H423((x_575 + (ww_577 * 0.9)))).S(" ").N(H423((y_576 - (0.6 * s_487)))).S("\" stroke=\"#fdfbf8\" stroke-width=\"").N(H423((0.5 * s_487))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
return default;
}, 1, "", true));
hzB_508 = JsStrBuf.Local("");
hzF_509 = JsStrBuf.Local("");
if ((hz_488 > 0.01)) {
{
double i_578 = 0;
i_578 = 0D;
while (true) {
if (!((i_578 < 6D))) break;
double x_580 = 0;
double y_581 = 0;
double r_582 = 0;
x_580 = ((cx_490 + (((-34D) + (i_578 * 13.6)) * s_487)) + (FdLibm.Sin(((T_499 * 0.8) + (i_578 * 1.7))) * 3.5));
y_581 = (((rim_493 - 7D) - ((i_578 % 2D) * 6D)) + (FdLibm.Sin(((T_499 * 1.1) + (i_578 * 2.3))) * 2.2));
r_582 = ((12D + (((i_578 * 5D) % 3D) * 3.5)) * (0.9 + (0.1 * FdLibm.Sin(((T_499 * 1.6) + i_578)))));
hzB_508.V(Call(blob_502, V.Undef, ((V)(x_580)), ((V)(y_581)), ((V)(r_582)), ((V)((hz_488 * 0.85)))));
if (((i_578 % 2D) == 0D)) {
hzF_509.V(Call(blob_502, V.Undef, ((V)((x_580 + 3D))), ((V)((y_581 + 6D))), ((V)((r_582 * 0.85))), ((V)((hz_488 * 0.18)))));
}
i_578++;
}
}
}
if ((hz_488 > 0.01)) {
{
double i_583 = 0;
i_583 = 0D;
while (true) {
if (!((i_583 < 4D))) break;
hzF_509.V(Call(blob_502, V.Undef, ((V)(((cx_490 + (((-30D) + (i_583 * 20D)) * s_487)) + (FdLibm.Sin(((T_499 * 1.3) + (i_583 * 2.1))) * 3D)))), ((V)(((rim_493 + 2D) + (FdLibm.Sin(((T_499 * 1.7) + i_583)) * 1.5)))), ((V)((8D + ((i_583 % 2D) * 3D)))), ((V)((hz_488 * 0.2)))));
i_583++;
}
}
}
SetC(GetC(I_484, "dbG", ref _ic519[237]), "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"dbw").V(u_489).S("\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#a5763e\"/><stop offset=\"0.16\" stop-color=\"#d6a967\"/><stop offset=\"0.4\" stop-color=\"#f0cf98\"/><stop offset=\"0.62\" stop-color=\"#e5bc7e\"/><stop offset=\"0.86\" stop-color=\"#c49352\"/><stop offset=\"1\" stop-color=\"#9a6c37\"/></linearGradient>").S("<linearGradient id=\"dbi").V(u_489).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e4bd84\"/><stop offset=\"1\" stop-color=\"#b08048\"/></linearGradient>").S("<radialGradient id=\"dbs").V(u_489).S("\" cx=\"42%\" cy=\"35%\" r=\"72%\"><stop offset=\"0\" stop-color=\"#f6f3ee\"/><stop offset=\"0.7\" stop-color=\"#e3dbcf\"/><stop offset=\"1\" stop-color=\"#cdc2b2\"/></radialGradient>").S("<radialGradient id=\"dbh").V(u_489).S("\"><stop offset=\"0\" stop-color=\"#c9c8c6\" stop-opacity=\"0.9\"/><stop offset=\"0.55\" stop-color=\"#d2d1cf\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#d8d7d5\" stop-opacity=\"0\"/></radialGradient>").S("<clipPath id=\"dbk").V(u_489).S("\" clipPathUnits=\"userSpaceOnUse\"><path d=\"M-200 -300L300 -300L300 300L").N(H423((cx_490 + brx_495))).S(" 300L").N(H423((cx_490 + brx_495))).S(" ").N(H423(by_497)).S("A").N(H423(brx_495)).S(" ").N(H423(bry_496)).S(" 0 0 1 ").N(H423((cx_490 - brx_495))).S(" ").N(H423(by_497)).S("L").N(H423((cx_490 - brx_495))).S(" 300L-200 300Z\"/></clipPath>").S("<clipPath id=\"dbc").V(u_489).S("\"><ellipse cx=\"").N(cx_490).S("\" cy=\"").N(H423(rim_493)).S("\" rx=\"").N(H423((rx_491 - 0.4))).S("\" ry=\"").N(H423((ry_492 - 0.3))).S("\"/></clipPath></defs>").S("<g opacity=\"").N(al_498).S("\"><ellipse cx=\"").N(cx_490).S("\" cy=\"").N(H423((by_497 + 0.8))).S("\" rx=\"").N(H423((brx_495 * 1.04))).S("\" ry=\"").N(H423((bry_496 * 0.95))).S("\" fill=\"#6d4f9a\" opacity=\"0.17\"/>").S("<ellipse cx=\"").N(cx_490).S("\" cy=\"").N(H423(rim_493)).S("\" rx=\"").N(H423(rx_491)).S("\" ry=\"").N(H423(ry_492)).S("\" fill=\"url(#dbi").V(u_489).S(")\"/>").S("<g clip-path=\"url(#dbc").V(u_489).S(")\"><ellipse cx=\"").N(cx_490).S("\" cy=\"").N(H423((sy_503 + (0.5 * s_487)))).S("\" rx=\"").N(H423((srx_504 + 0.8))).S("\" ry=\"").N(H423((sry_505 + 0.6))).S("\" fill=\"#8d6232\" opacity=\"0.35\"/>").S("<ellipse cx=\"").N(cx_490).S("\" cy=\"").N(H423(sy_503)).S("\" rx=\"").N(H423(srx_504)).S("\" ry=\"").N(H423(sry_505)).S("\" fill=\"url(#dbs").V(u_489).S(")\"/>").S(gr_507.Str).S(sp_506.Str).S("</g>").S("<path d=\"").V(Call(arc_500, V.Undef, ((V)(rim_493)), ((V)(rx_491)), ((V)(ry_492)), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#f6dfb4\" stroke-width=\"").N(H423((1.9 * s_487))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"").V(Call(arc_500, V.Undef, ((V)((rim_493 + (0.35 * s_487)))), ((V)((rx_491 - (1.1 * s_487)))), ((V)((ry_492 - (0.7 * s_487)))), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#a87a42\" stroke-width=\"").N(H423((0.45 * s_487))).S("\" opacity=\"0.55\"/>").S(hzB_508.Str).S("</g>").End())), ref _ic519[238]);
if (!(Truthy(GetC(I_484, "dbOn", ref _ic519[239])))) {
InvokeC(GetC(I_484, "root", ref _ic519[240]), "setAttribute", ref _mc523[57], ((V)("clip-path")), ((V)(JsStrBuf.Begin().S("url(#dbk").V(u_489).S(")").End())));
}
SetC(I_484, "dbOn", (true ? V.True : V.False), ref _ic519[241]);
st_510 = JsStrBuf.Local("");
{
double a_585 = 0;
a_585 = (-72D);
while (true) {
if (!((a_585 <= 72D))) break;
double q_587 = 0;
double x0_588 = 0;
double y0_589 = 0;
double x1_590 = 0;
double y1_591 = 0;
q_587 = (a_585 * D2R_11);
x0_588 = (cx_490 + (rx_491 * FdLibm.Sin(q_587)));
y0_589 = (rim_493 + (ry_492 * FdLibm.Cos(q_587)));
x1_590 = (cx_490 + (brx_495 * FdLibm.Sin(q_587)));
y1_591 = (by_497 + (bry_496 * FdLibm.Cos(q_587)));
st_510.S("<path d=\"M").N(H423(x0_588)).S(" ").N(H423((y0_589 + 1D))).S("L").N(H423(x1_590)).S(" ").N(H423(y1_591)).S("\" stroke=\"#9c6d38\" stroke-width=\"").N(H423((0.35 * s_487))).S("\" opacity=\"0.38\"/>");
a_585 = (a_585 + 12D);
}
}
{ Tup _t592 = CallT(lvl_501, V.Undef, ((V)(0.66))).Listed();
hy_511 = _t592.Get(0);
ha_512 = _t592.Get(1);
hb_513 = _t592.Get(2);
}
{ Tup _t593 = CallT(lvl_501, V.Undef, ((V)((0.66 + (1.5 / Max(1D, wh_494)))))).Listed();
hy2_514 = _t593.Get(0);
ha2_515 = _t593.Get(1);
hb2_516 = _t593.Get(2);
}
heap_517 = JsStrBuf.Local("");
dk_518 = (H419(ToNum((GetC(P_485, "dbs", ref _ic519[242]) is var _t594 && Truthy(_t594) ? _t594 : ((V)(0D)))), 0D, 1D) * Min(1D, s_487));
if ((dk_518 > 0.01)) {
double N_595 = 0;
double x0_596 = 0;
double x1_597 = 0;
V rf_598 = default;
double mv_599 = 0;
JsStrBuf top_600 = null;
V pts_601 = default;
JsStrBuf gn_602 = null;
N_595 = 22D;
x0_596 = (cx_490 - (41D * s_487));
x1_597 = (cx_490 + (41D * s_487));
rf_598 = Fn((V _arrowThis610, int _argc603, V x_609, V _a606, V _a607, V _a608, V[] _rest604) => {
return ((V)((rim_493 + (ry_492 * System.Math.Sqrt(Max(0D, (1D - (((ToNum(x_609) - cx_490) / rx_491) * ((ToNum(x_609) - cx_490) / rx_491)))))))));
}, 1, "", true);
mv_599 = hz_488;
top_600 = new JsStrBuf("");
pts_601 = Arr();
{
double i_611 = 0;
i_611 = 0D;
while (true) {
if (!((i_611 <= N_595))) break;
double q_613 = 0;
double x_614 = 0;
double e_615 = 0;
double lump_616 = 0;
q_613 = (i_611 / N_595);
x_614 = (x0_596 + ((x1_597 - x0_596) * q_613));
e_615 = Pow(FdLibm.Sin((System.Math.PI * q_613)), 0.55);
lump_616 = ((1D + (0.22 * FdLibm.Sin((((q_613 * 19D) + 1.3) + ((T_499 * 5D) * mv_599))))) + (0.12 * FdLibm.Sin(((q_613 * 41D) + ((T_499 * 8D) * mv_599)))));
PushC(pts_601, ref _mc523[58], Arr(((V)(x_614)), ((V)((ToNum(Call(rf_598, V.Undef, ((V)(x_614)))) - ((((dk_518 * 5.5) * s_487) * e_615) * lump_616))))));
i_611++;
}
}
InvokeC(pts_601, "forEach", ref _mc523[59], Fn((V _arrowThis625, int _argc617, V p_623, V i_624, V _a621, V _a622, V[] _rest618) => {
top_600.S((Truthy(i_624) ? "L" : "M")).N(H423(ToNum(GetI(p_623, 0)))).S(" ").N(H423(ToNum(GetI(p_623, 1))));
return default;
}, 2, "", true));
gn_602 = JsStrBuf.Local("");
{
double i_626 = 0;
i_626 = 2D;
while (true) {
if (!((i_626 < (N_595 - 1D)))) break;
V p_628 = default;
p_628 = GetIdx(pts_601, i_626);
gn_602.S("<circle cx=\"").N(H423(ToNum(Add(GetI(p_628, 0), ((V)((FdLibm.Sin((i_626 * 3.7)) * 1.2))))))).S("\" cy=\"").N(H423(ToNum(Add(Add(GetI(p_628, 1), ((V)(1.4))), ((V)(((i_626 % 3D) * 0.7))))))).S("\" r=\"").N(H423((0.32 * s_487))).S("\" fill=\"").S((NumTruthy((i_626 % 4D)) ? "#b9b0a3" : "#fbf9f5")).S("\" opacity=\"0.7\"/>");
i_626 = (i_626 + 2D);
}
}
heap_517.Set(JsStrBuf.Begin().S("<g opacity=\"").N(H423((al_498 * Min(1D, (dk_518 * 2.5))))).S("\"><path d=\"").S(top_600.Str).S("L").N(H423(x1_597)).S(" ").N(H423((by_497 + 4D))).S("L").N(H423(x0_596)).S(" ").N(H423((by_497 + 4D))).S("Z\" fill=\"url(#dbs").V(u_489).S(")\"/>").S("<path d=\"").S(top_600.Str).S("\" fill=\"none\" stroke=\"#a99f91\" stroke-width=\"").N(H423((1.2 * s_487))).S("\" stroke-linejoin=\"round\" opacity=\"0.35\" transform=\"translate(0 -0.5)\"/>").S("<path d=\"").S(top_600.Str).S("\" fill=\"none\" stroke=\"#fcfaf6\" stroke-width=\"").N(H423((0.6 * s_487))).S("\" stroke-linejoin=\"round\" opacity=\"0.9\" transform=\"translate(0 0.45)\"/>").S(gn_602.Str).S("</g>").End());
}
return ((V)(JsStrBuf.Begin().S(heap_517.Str).S("<g opacity=\"").N(al_498).S("\"><path d=\"").V(Call(arc_500, V.Undef, ((V)(rim_493)), ((V)(rx_491)), ((V)(ry_492)), ((V)(0D)))).S("L").N(H423((cx_490 + brx_495))).S(" ").N(H423(by_497)).S("A").N(H423(brx_495)).S(" ").N(H423(bry_496)).S(" 0 0 1 ").N(H423((cx_490 - brx_495))).S(" ").N(H423(by_497)).S("Z\" fill=\"url(#dbw").V(u_489).S(")\"/>").S(st_510.Str).S("<path d=\"").V(Call(arc_500, V.Undef, hy_511, ha_512, hb_513, ((V)(0D)))).S("L").N(H423(ToNum(Add(((V)(cx_490)), ha2_515)))).S(" ").N(H423(ToNum(hy2_514))).S("A").N(H423(ToNum(ha2_515))).S(" ").N(H423(ToNum(hb2_516))).S(" 0 0 1 ").N(H423((cx_490 - ToNum(ha2_515)))).S(" ").N(H423(ToNum(hy2_514))).S("Z\" fill=\"#9b6c3a\" opacity=\"0.8\"/>").S("<path d=\"").V(Call(arc_500, V.Undef, hy_511, ha_512, hb_513, ((V)(0D)))).S("\" fill=\"none\" stroke=\"#e8c58e\" stroke-width=\"").N(H423((0.4 * s_487))).S("\" opacity=\"0.8\"/>").S("<path d=\"").V(Call(arc_500, V.Undef, ((V)((rim_493 + (0.9 * s_487)))), ((V)((rx_491 - 0.1))), ((V)(ry_492)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#a97b43\" stroke-width=\"").N(H423((0.6 * s_487))).S("\" opacity=\"0.6\"/>").S("<path d=\"").V(Call(arc_500, V.Undef, ((V)(rim_493)), ((V)(rx_491)), ((V)(ry_492)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#f8e4bf\" stroke-width=\"").N(H423((1.9 * s_487))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").N(H423((cx_490 - (rx_491 * 0.5)))).S(" ").N(H423(((rim_493 + (ry_492 * 0.86)) - 0.25))).S("Q").N(H423((cx_490 - (rx_491 * 0.2)))).S(" ").N(H423(((rim_493 + ry_492) + 0.05))).S(" ").N(H423((cx_490 + (rx_491 * 0.05)))).S(" ").N(H423(((rim_493 + (ry_492 * 0.99)) - 0.25))).S("\" stroke=\"#ffffff\" stroke-width=\"").N(H423((0.6 * s_487))).S("\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.65\"/>").S("<path d=\"M").N(H423((cx_490 - (brx_495 * 0.62)))).S(" ").N(H423((by_497 + (bry_496 * 0.6)))).S("Q").N(H423((cx_490 - (brx_495 * 0.3)))).S(" ").N(H423((by_497 + (bry_496 * 0.86)))).S(" ").N(H423((cx_490 - (brx_495 * 0.05)))).S(" ").N(H423((by_497 + (bry_496 * 0.86)))).S("\" stroke=\"#fff3da\" stroke-width=\"").N(H423((0.9 * s_487))).S("\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.35\"/>").S(hzF_509.Str).S("</g>").End()));
return default;
}, 3, "dustBath", false);
water_65 = Fn((V _self629, int _argc630, V I_636, V P_637, V now_638, V _a635, V[] _rest631) => {
MC[] _mc684 = _mc;
IC[] _ic662 = _ic;
double wd_639 = 0;
V on_640 = default;
V sh_641 = default;
V stm_642 = default;
V wet_643 = default;
V fh_644 = default;
V spg_645 = default;
V C_646 = default;
V W_647 = default;
V ok_648 = default;
double T_649 = 0;
V M_650 = default;
V m0_651 = default;
V sl_652 = default;
V sr_653 = default;
double hw0_654 = 0;
V cx0_655 = default;
JsStrBuf back_656 = null;
JsStrBuf h_657 = null;
double Y_658 = 0;
V cx_659 = default;
V hw_660 = default;
Tup HD_661 = default;
if (_self629.IsNullish) _self629 = GlobalV;
wd_639 = H419(ToNum((GetC(P_637, "wd", ref _ic662[243]) is var _t663 && Truthy(_t663) ? _t663 : ((V)(0D)))), 0D, 1.2);
on_640 = ((wd_639 > 0.02) ? V.True : V.False);
sh_641 = (GetC(P_637, "shw", ref _ic662[244]) is var _t664 && Truthy(_t664) ? _t664 : ((V)(0D)));
stm_642 = (GetC(P_637, "stm", ref _ic662[245]) is var _t665 && Truthy(_t665) ? _t665 : ((V)(0D)));
wet_643 = (GetC(P_637, "wet", ref _ic662[246]) is var _t666 && Truthy(_t666) ? _t666 : ((V)(0D)));
fh_644 = (GetC(P_637, "fh", ref _ic662[247]) is var _t667 && Truthy(_t667) ? _t667 : ((V)(0D)));
spg_645 = (GetC(P_637, "spg", ref _ic662[248]) is var _t668 && Truthy(_t668) ? _t668 : ((V)(0D)));
if (((((((!(Truthy(on_640)) && LtN(sh_641, 0.02)) && LtN(stm_642, 0.02)) && LtN(wet_643, 0.02)) && LtN(fh_644, 0.02)) && LtN(spg_645, 0.02)) && !(Truthy((GetC(I_636, "wc", ref _ic662[249]) is var _t669 && !Truthy(_t669) ? _t669 : GetC(GetC(I_636, "wc", ref _ic662[250]), "on", ref _ic662[251])))))) {
return ((V)(""));
}
if (Truthy((on_640 is var _t670 && !Truthy(_t670) ? _t670 : (!(Truthy(GetC(I_636, "wc", ref _ic662[252]))) ? V.True : V.False)))) {
SetC(I_636, "wc", Call(wPrep_61, V.Undef, I_636), ref _ic662[253]);
}
C_646 = GetC(I_636, "wc", ref _ic662[254]);
W_647 = (GetC(I_636, "W", ref _ic662[255]) is var _t671 && Truthy(_t671) ? _t671 : NewObj(0).V);
ok_648 = Fn((V _arrowThis679, int _argc672, V p_678, V _a675, V _a676, V _a677, V[] _rest673) => {
return ((p_678 is var _t680 && !Truthy(_t680) ? _t680 : (IsFiniteV(GetI(p_678, 0)) ? V.True : V.False)) is var _t681 && !Truthy(_t681) ? _t681 : (IsFiniteV(GetI(p_678, 1)) ? V.True : V.False));
}, 1, "", true);
T_649 = (ToNum(now_638) / 1000D);
M_650 = (Truthy(Call(ok_648, V.Undef, GetC(W_647, "mouth", ref _ic662[259]))) ? GetC(W_647, "mouth", ref _ic662[256]) : (Truthy(Call(ok_648, V.Undef, GetC(W_647, "nose", ref _ic662[258]))) ? GetC(W_647, "nose", ref _ic662[257]) : V.Null));
m0_651 = Add((Truthy(M_650) ? GetI(M_650, 1) : ((V)(58D))), GetC(P_637, "lift", ref _ic662[260]));
sl_652 = GetC(W_647, "sideL", ref _ic662[261]);
sr_653 = GetC(W_647, "sideR", ref _ic662[262]);
hw0_654 = (Truthy((Call(ok_648, V.Undef, sl_652) is var _t682 && !Truthy(_t682) ? _t682 : Call(ok_648, V.Undef, sr_653))) ? ((System.Math.Abs((ToNum(GetI(sr_653, 0)) - ToNum(GetI(sl_652, 0)))) * 0.56) + 4D) : 22D);
cx0_655 = (Truthy(Call(ok_648, V.Undef, GetC(W_647, "body", ref _ic662[265]))) ? GetI(GetC(W_647, "body", ref _ic662[263]), 0) : Add(((V)(50D)), GetC(P_637, "x", ref _ic662[264])));
back_656 = JsStrBuf.Local("");
h_657 = new JsStrBuf("");
Y_658 = 0D;
cx_659 = cx0_655;
hw_660 = ((V)(H419(hw0_654, 14D, 38D)));
if (Truthy(C_646)) {
SetC(C_646, "m0", (GetC(C_646, "m0", ref _ic662[268]).IsNullish ? m0_651 : Add(GetC(C_646, "m0", ref _ic662[266]), ((V)(((ToNum(m0_651) - ToNum(GetC(C_646, "m0", ref _ic662[267]))) * 0.05))))), ref _ic662[269]);
SetC(C_646, "cx", (GetC(C_646, "cx", ref _ic662[272]).IsNullish ? cx0_655 : Add(GetC(C_646, "cx", ref _ic662[270]), ((V)(((ToNum(cx0_655) - ToNum(GetC(C_646, "cx", ref _ic662[271]))) * 0.2))))), ref _ic662[273]);
SetC(C_646, "hw", (GetC(C_646, "hw", ref _ic662[276]).IsNullish ? hw_660 : Add(GetC(C_646, "hw", ref _ic662[274]), ((V)(((ToNum(hw_660) - ToNum(GetC(C_646, "hw", ref _ic662[275]))) * 0.1))))), ref _ic662[277]);
cx_659 = GetC(C_646, "cx", ref _ic662[278]);
hw_660 = GetC(C_646, "hw", ref _ic662[279]);
}
if (Truthy((C_646 is var _t683 && !Truthy(_t683) ? _t683 : (!SEq(on_640, GetC(C_646, "on", ref _ic662[280])) ? V.True : V.False)))) {
SetC(C_646, "on", on_640, ref _ic662[281]);
if (Truthy(on_640)) {
InvokeC(GetC(C_646, "g", ref _ic662[283]), "setAttribute", ref _mc684[60], ((V)("clip-path")), ((V)(JsStrBuf.Begin().S("url(#wcl").V(GetC(I_636, "u", ref _ic662[282])).S(")").End())));
} else {
InvokeC(GetC(C_646, "g", ref _ic662[284]), "removeAttribute", ref _mc684[61], ((V)("clip-path")));
SetC(GetC(C_646, "b", ref _ic662[285]), "innerHTML", ((V)("")), ref _ic662[286]);
}
}
if (Truthy((on_640 is var _t685 && !Truthy(_t685) ? _t685 : C_646))) {
double G0_686 = 0;
V top_687 = default;
V rx_688 = default;
double ry_689 = 0;
V half_690 = default;
double fm_691 = 0;
double dk_692 = 0;
G0_686 = 96D;
top_687 = Add(Add(GetC(C_646, "m0", ref _ic662[287]), (GetC(P_637, "sk", ref _ic662[288]) is var _t693 && Truthy(_t693) ? _t693 : ((V)(0D)))), ((V)(5D)));
Y_658 = (G0_686 - (Min(wd_639, 1D) * (G0_686 - ToNum(top_687))));
InvokeC(GetC(C_646, "rc", ref _ic662[289]), "setAttribute", ref _mc684[62], ((V)("height")), ((V)(H423(((400D + Y_658) + 1.2)))));
rx_688 = Add(hw_660, ((V)(6D)));
ry_689 = Max(2.6, (ToNum(rx_688) * 0.19));
half_690 = Fn((V _arrowThis704, int _argc694, V y_700, V rxx_701, V ryy_702, V up_703, V[] _rest695) => {
return ((V)(JsStrBuf.Begin().S("M").N(H423((ToNum(cx_659) - ToNum(rxx_701)))).S(" ").N(H423(ToNum(y_700))).S("A").N(H423(ToNum(rxx_701))).S(" ").N(H423(ToNum(ryy_702))).S(" 0 0 ").N((Truthy(up_703) ? 1D : 0D)).S(" ").N(H423(ToNum(Add(cx_659, rxx_701)))).S(" ").N(H423(ToNum(y_700))).End()));
}, 4, "", true);
back_656.S("<path d=\"").V(Call(half_690, V.Undef, ((V)(Y_658)), rx_688, ((V)(ry_689)), ((V)(1D)))).S("Z\" fill=\"#8fd0ee\" opacity=\"0.55\"/><path d=\"").V(Call(half_690, V.Undef, ((V)(Y_658)), rx_688, ((V)(ry_689)), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.7\"/>");
h_657.S("<path d=\"").V(Call(half_690, V.Undef, ((V)(Y_658)), rx_688, ((V)(ry_689)), ((V)(0D)))).S("Z\" fill=\"#7cc6ea\" opacity=\"0.62\"/><path d=\"").V(Call(half_690, V.Undef, ((V)((Y_658 + 0.2))), ((V)((ToNum(rx_688) - 0.6))), ((V)((ry_689 * 0.86))), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.9\" stroke-linecap=\"round\" opacity=\"0.85\"/>");
h_657.S("<path d=\"M").N(H423(((ToNum(cx_659) - ToNum(hw_660)) + 1.5))).S(" ").N(H423((Y_658 + 0.3))).S("Q").N(H423(ToNum(cx_659))).S(" ").N(H423((Y_658 + 2.2))).S(" ").N(H423((ToNum(Add(cx_659, hw_660)) - 1.5))).S(" ").N(H423((Y_658 + 0.3))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.1\" stroke-linecap=\"round\" opacity=\"0.9\"/>");
{
double i_705 = 0;
i_705 = 0D;
while (true) {
if (!((i_705 < 2D))) break;
double u_707 = 0;
double k_708 = 0;
double op_709 = 0;
u_707 = (((T_649 / 1.8) + (i_705 / 2D)) % 1D);
k_708 = (1D + (u_707 * 0.55));
op_709 = H423(((1D - u_707) * 0.6));
back_656.S("<path d=\"").V(Call(half_690, V.Undef, ((V)(Y_658)), ((V)((ToNum(rx_688) * k_708))), ((V)((ry_689 * k_708))), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.55\" opacity=\"").N(op_709).S("\"/>");
h_657.S("<path d=\"").V(Call(half_690, V.Undef, ((V)(Y_658)), ((V)((ToNum(rx_688) * k_708))), ((V)((ry_689 * k_708))), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.55\" opacity=\"").N(op_709).S("\"/>");
i_705++;
}
}
fm_691 = H419(ToNum((GetC(P_637, "fm", ref _ic662[290]) is var _t710 && Truthy(_t710) ? _t710 : ((V)(0D)))), 0D, 1.4);
if ((fm_691 > 0.02)) {
double N_711 = 0;
N_711 = 24D;
{
double i_712 = 0;
i_712 = 0D;
while (true) {
if (!((i_712 < N_711))) break;
double a_714 = 0;
V rr_715 = default;
V x_716 = default;
double y_717 = 0;
double r_718 = 0;
V s_719 = default;
a_714 = (((i_712 / N_711) * TAU_12) + (FdLibm.Sin(((T_649 * 0.6) + i_712)) * 0.05));
rr_715 = Add(Add(hw_660, ((V)(0.5))), ((V)((((i_712 * 7D) % 5D) * 1.1))));
x_716 = Add(cx_659, ((V)((FdLibm.Cos(a_714) * ToNum(rr_715)))));
y_717 = (Y_658 + ((FdLibm.Sin(a_714) * ry_689) * 0.95));
r_718 = (((2.1 + (((i_712 * 5D) % 4D) * 0.6)) * fm_691) * (0.9 + (0.1 * FdLibm.Sin(((T_649 * 2.2) + (i_712 * 1.7))))));
s_719 = Call(bub_63, V.Undef, x_716, ((V)((y_717 - (r_718 * 0.4)))), ((V)(r_718)), ((V)(Min(1D, fm_691))));
if ((FdLibm.Sin(a_714) < 0D)) {
back_656.V(s_719);
} else {
h_657.V(s_719);
}
i_712++;
}
}
InvokeC(Arr(Arr(((V)((-1.06))), ((V)(0.4)), ((V)(3.6))), Arr(((V)((-0.9))), ((V)(0.8)), ((V)(2.6))), Arr(((V)(1.1)), ((V)(0.3)), ((V)(3.2))), Arr(((V)(0.85)), ((V)(0.85)), ((V)(2.8))), Arr(((V)((-0.45))), ((V)(1.05)), ((V)(2.4))), Arr(((V)(0.2)), ((V)(1.15)), ((V)(2.2))), Arr(((V)(1.28)), ((V)((-0.3))), ((V)(2.4))), Arr(((V)((-1.25))), ((V)((-0.25))), ((V)(2.6)))), "forEach", ref _mc684[63], Fn((V _arrowThis734, int _argc720, V _a722, V i_726, V _a724, V _a725, V[] _rest721) => {
V fx_729 = default;
V fy_731 = default;
V r_733 = default;
{ V _t727 = ListOf(_a722);
{ V _t728 = GetIdx(_t727, 0D);
fx_729 = _t728; }
{ V _t730 = GetIdx(_t727, 1D);
fy_731 = _t730; }
{ V _t732 = GetIdx(_t727, 2D);
r_733 = _t732; }
}
h_657.V(Call(bub_63, V.Undef, Add(cx_659, ((V)((ToNum(fx_729) * ToNum(rx_688))))), ((V)(((Y_658 + (ToNum(fy_731) * ry_689)) - 1D))), ((V)(((ToNum(r_733) * fm_691) * (0.92 + (0.08 * FdLibm.Sin(ToNum(Add(((V)((T_649 * 1.9))), i_726)))))))), ((V)(Min(1D, fm_691)))));
return default;
}, 2, "", true));
}
dk_692 = H419(ToNum((GetC(P_637, "dk", ref _ic662[291]) is var _t735 && Truthy(_t735) ? _t735 : ((V)(0D)))), 0D, 1D);
if ((dk_692 > 0.02)) {
V dx_736 = default;
double dy_737 = 0;
double s_738 = 0;
dx_736 = Add(cx_659, ((V)((ToNum(rx_688) * ToNum(Add(((V)(0.62)), (GetC(P_637, "dkx", ref _ic662[292]) is var _t739 && Truthy(_t739) ? _t739 : ((V)(0D)))))))));
dy_737 = (((Y_658 + (ry_689 * 0.75)) + (FdLibm.Sin((T_649 * 2.4)) * 0.6)) + ((1D - dk_692) * 5D));
s_738 = (1.8 * dk_692);
h_657.S("<g transform=\"translate(").N(H423(ToNum(dx_736))).S(" ").N(H423(dy_737)).S(") rotate(").N(H423((FdLibm.Sin((T_649 * 1.7)) * 6D))).S(") scale(").N(H423((-s_738))).S(" ").N(H423(s_738)).S(")\" opacity=\"").N(H423(dk_692)).S("\">").V(DUCK_62).S("</g>");
}
if (GtN((GetC(P_637, "dv", ref _ic662[293]) is var _t740 && Truthy(_t740) ? _t740 : ((V)(0D))), 0.3)) {
{
double i_741 = 0;
i_741 = 0D;
while (true) {
if (!((i_741 < 3D))) break;
double u_743 = 0;
u_743 = (((T_649 * 1.4) + (i_741 / 3D)) % 1D);
h_657.V(Call(bub_63, V.Undef, Add(cx_659, ((V)((FdLibm.Sin(((i_741 * 2.1) + T_649)) * 4D)))), ((V)(((Y_658 - 1D) - (u_743 * 3D)))), ((V)((0.9 + (u_743 * 0.8)))), ((V)(((1D - u_743) * 0.9)))));
i_741++;
}
}
}
}
if (Truthy(C_646)) {
SetC(GetC(C_646, "b", ref _ic662[294]), "innerHTML", ((V)(back_656.Str)), ref _ic662[295]);
}
HD_661 = (Truthy(Call(ok_648, V.Undef, GetC(W_647, "head", ref _ic662[296]))) ? Tup.Of(GetC(W_647, "head", ref _ic662[297])) : (Truthy(Call(ok_648, V.Undef, GetC(I_636, "topW", ref _ic662[298]))) ? Tup.Of(GetC(I_636, "topW", ref _ic662[299])) : new Tup(Add(((V)(50D)), GetC(P_637, "x", ref _ic662[300])), ((V)(20D)))));
if (GtN(fh_644, 0.02)) {
double k_744 = 0;
k_744 = Min(ToNum(fh_644), 1.8);
InvokeC(Arr(Arr(((V)(0D)), ((V)((-2D))), ((V)(4D))), Arr(((V)((-4.2))), ((V)(0.3)), ((V)(3D))), Arr(((V)(4D)), ((V)((-0.1))), ((V)(3.2))), Arr(((V)((-1.9))), ((V)((-5.4))), ((V)(2.8))), Arr(((V)(2.2)), ((V)((-5D))), ((V)(2.5))), Arr(((V)(0.2)), ((V)((-8.4))), ((V)((2.3 * Max(0D, (k_744 - 0.6)))))), Arr(((V)((-0.6))), ((V)((-11D))), ((V)((1.6 * Max(0D, (k_744 - 1.1))))))), "forEach", ref _mc684[64], Fn((V _arrowThis759, int _argc745, V _a747, V i_751, V _a749, V _a750, V[] _rest746) => {
V x_754 = default;
V y_756 = default;
V r_758 = default;
{ V _t752 = ListOf(_a747);
{ V _t753 = GetIdx(_t752, 0D);
x_754 = _t753; }
{ V _t755 = GetIdx(_t752, 1D);
y_756 = _t755; }
{ V _t757 = GetIdx(_t752, 2D);
r_758 = _t757; }
}
if (GtN(r_758, 0.1)) {
h_657.V(Call(bub_63, V.Undef, Add(HD_661.Get(0), ((V)((ToNum(x_754) * Min(1D, k_744))))), Add(Add(Add(HD_661.Get(1), ((V)(1.4))), ((V)((ToNum(y_756) * k_744)))), ((V)((FdLibm.Sin(ToNum(Add(((V)((T_649 * 2D))), i_751))) * 0.3)))), ((V)(((ToNum(r_758) * Min(1D, k_744)) * (0.94 + (0.06 * FdLibm.Sin(ToNum(Add(((V)((T_649 * 3D))), i_751)))))))), ((V)(Min(1D, (ToNum(fh_644) * 1.4))))));
}
return default;
}, 2, "", true));
}
if (Truthy((((GtN(spg_645, 0.02) ? V.True : V.False) is var _t760 && !Truthy(_t760) ? _t760 : Call(ok_648, V.Undef, GetC(W_647, "pawR", ref _ic662[301]))) is var _t761 && !Truthy(_t761) ? _t761 : ((!(Truthy(on_640)) || LtN(GetI(GetC(W_647, "pawR", ref _ic662[302]), 1), (Y_658 + 1.5))) ? V.True : V.False)))) {
V x_762 = default;
V y_763 = default;
double s_764 = 0;
{ V _t765 = GetC(W_647, "pawR", ref _ic662[303]);
{ V _t766 = ListOf(_t765);
{ V _t767 = GetIdx(_t766, 0D);
x_762 = _t767; }
{ V _t768 = GetIdx(_t766, 1D);
y_763 = _t768; }
} }
s_764 = Min(1D, ToNum(spg_645));
h_657.S("<g transform=\"translate(").N(H423(ToNum(x_762))).S(" ").N(H423((ToNum(y_763) - 1.4))).S(") rotate(").N(H423(((-14D) + (FdLibm.Sin((T_649 * 9D)) * 6D)))).S(") scale(").N(H423(s_764)).S(")\"><rect x=\"-3.6\" y=\"-2.5\" width=\"7.2\" height=\"5\" rx=\"1.6\" fill=\"#ffd04a\" stroke=\"#e0a21e\" stroke-width=\"0.4\"/><rect x=\"-3.6\" y=\"1\" width=\"7.2\" height=\"1.5\" rx=\"0.7\" fill=\"#7cc35a\"/><circle cx=\"-1.6\" cy=\"-0.6\" r=\"0.5\" fill=\"#e0a21e\"/><circle cx=\"1.2\" cy=\"-1.3\" r=\"0.45\" fill=\"#e0a21e\"/><circle cx=\"0.4\" cy=\"0.2\" r=\"0.35\" fill=\"#e0a21e\"/>").V(Call(bub_63, V.Undef, ((V)(2.6)), ((V)((-2.8))), ((V)((1.2 * s_764))), ((V)(s_764)))).S("</g>");
}
if (GtN(sh_641, 0.02)) {
double n_769 = 0;
double Yb_770 = 0;
double hr_771 = 0;
n_769 = 13D;
Yb_770 = (Truthy(on_640) ? Y_658 : 95D);
hr_771 = Max(9D, (ToNum(hw_660) * 0.62));
{
double i_772 = 0;
i_772 = 0D;
while (true) {
if (!((i_772 < n_769))) break;
double x_774 = 0;
V inside_775 = default;
V yb_776 = default;
double L_777 = 0;
x_774 = ((((ToNum(cx_659) - ToNum(hw_660)) - 4D) + (((i_772 + 0.5) * ((2D * ToNum(hw_660)) + 8D)) / n_769)) + (FdLibm.Sin((i_772 * 3.1)) * 0.8));
inside_775 = ((System.Math.Abs((x_774 - ToNum(cx_659))) < hr_771) ? V.True : V.False);
yb_776 = (Truthy(inside_775) ? Add(Add(HD_661.Get(1), ((V)(2D))), ((V)((Pow(((x_774 - ToNum(cx_659)) / hr_771), 2D) * 8D)))) : ((V)(Yb_770)));
L_777 = (7D + ((i_772 % 3D) * 2D));
{
double j_778 = 0;
j_778 = 0D;
while (true) {
if (!((j_778 < 3D))) break;
double yy_780 = 0;
double y2_781 = 0;
yy_780 = ((-26D) + ((((T_649 * 95D) + (i_772 * 23D)) + (j_778 * 31D)) % ToNum(Add(yb_776, ((V)(26D))))));
y2_781 = Min(ToNum(yb_776), (yy_780 + L_777));
if ((y2_781 > yy_780)) {
h_657.S("<path d=\"M").N(H423(x_774)).S(" ").N(H423(yy_780)).S("L").N(H423((x_774 - 0.5))).S(" ").N(H423(y2_781)).S("\" stroke=\"#5fb8ea\" stroke-width=\"1.25\" stroke-linecap=\"round\" opacity=\"").N(H423((0.8 * ToNum(sh_641)))).S("\"/><path d=\"M").N(H423((x_774 - 0.2))).S(" ").N(H423(yy_780)).S("L").N(H423((x_774 - 0.6))).S(" ").N(H423(y2_781)).S("\" stroke=\"#ffffff\" stroke-width=\"0.45\" stroke-linecap=\"round\" opacity=\"").N(H423((0.9 * ToNum(sh_641)))).S("\"/>");
}
j_778++;
}
}
if (Truthy((inside_775 is var _t782 && !Truthy(_t782) ? _t782 : ((V)((i_772 % 2D)))))) {
double u_783 = 0;
u_783 = (((T_649 * 3D) + (i_772 * 0.37)) % 1D);
h_657.S("<circle cx=\"").N(H423((x_774 + (((Lt(((V)(x_774)), cx_659) ? (-1D) : 1D) * u_783) * 4D)))).S("\" cy=\"").N(H423((ToNum(yb_776) - (FdLibm.Sin((u_783 * System.Math.PI)) * 3D)))).S("\" r=\"0.55\" fill=\"#bfe8ff\" opacity=\"").N(H423(((1D - u_783) * ToNum(sh_641)))).S("\"/>");
}
i_772++;
}
}
}
if (GtN(stm_642, 0.02)) {
{
double i_784 = 0;
i_784 = 0D;
while (true) {
if (!((i_784 < 5D))) break;
double u_786 = 0;
V x_787 = default;
double y_788 = 0;
u_786 = (((T_649 / 3.2) + (i_784 / 5D)) % 1D);
x_787 = Add(Add(cx_659, ((V)((((i_784 - 2D) * ToNum(hw_660)) * 0.42)))), ((V)((FdLibm.Sin((T_649 + i_784)) * 3D))));
y_788 = ((Truthy(on_640) ? Y_658 : 70D) - (u_786 * 46D));
h_657.S("<circle cx=\"").N(H423(ToNum(x_787))).S("\" cy=\"").N(H423(y_788)).S("\" r=\"").N(H423((3D + (u_786 * 6D)))).S("\" fill=\"#ffffff\" opacity=\"").N(H423(((FdLibm.Sin((System.Math.PI * u_786)) * 0.32) * Min(1D, ToNum(stm_642))))).S("\"/>");
i_784++;
}
}
}
if (GtN(wet_643, 0.02)) {
V src_789 = default;
src_789 = InvokeC(Arr(GetC(W_647, "sideL", ref _ic662[304]), GetC(W_647, "sideR", ref _ic662[305]), M_650, GetC(W_647, "belly", ref _ic662[306]), (Truthy(Call(ok_648, V.Undef, GetC(W_647, "earL", ref _ic662[308]))) ? GetC(W_647, "earL", ref _ic662[307]) : V.Null)), "filter", ref _mc684[65], ok_648);
InvokeC(src_789, "forEach", ref _mc684[66], Fn((V _arrowThis798, int _argc790, V p_796, V i_797, V _a794, V _a795, V[] _rest791) => {
double u_799 = 0;
V y_800 = default;
u_799 = (((T_649 / 0.95) + (ToNum(i_797) * 0.29)) % 1D);
y_800 = Add(Add(GetI(p_796, 1), ((V)(2D))), ((V)((u_799 * 13D))));
if (Truthy((on_640 is var _t801 && !Truthy(_t801) ? _t801 : (GtN(y_800, Y_658) ? V.True : V.False)))) {
return default;
}
h_657.S("<path transform=\"translate(").N(H423(ToNum(Add(GetI(p_796, 0), ((V)(((NumTruthy((ToNum(i_797) % 2D)) ? 1D : (-1D)) * 1.2))))))).S(" ").N(H423(ToNum(y_800))).S(") scale(").N(H423((0.9 * Min(1D, ToNum(wet_643))))).S(")\" d=\"M0 -2 Q1.4 0.4 0 1.3 Q-1.4 0.4 0 -2Z\" fill=\"#8fd3ff\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"").N(H423(((1D - u_799) * Min(1D, ToNum(wet_643))))).S("\"/>");
return default;
}, 2, "", true));
}
return ((V)(h_657.Str));
return default;
}, 3, "water", false);
tick_67 = Fn((V _self802, int _argc803, V I_809, V now_810, V dt_811, V _a808, V[] _rest804) => {
MC[] _mc858 = _mc;
IC[] _ic841 = _ic;
V SO_812 = default;
V st_813 = default;
V t_814 = default;
V FL_815 = default;
V P_816 = default;
double lw_817 = 0;
V tx_818 = default;
V ty_819 = default;
V sqz0_820 = default;
double pv_821 = 0;
double ht_822 = 0;
V hx_823 = default;
double ed_824 = 0;
double ld_825 = 0;
double sd_826 = 0;
double tt_827 = 0;
V fx_828 = default;
V pr_829 = default;
if (_self802.IsNullish) _self802 = GlobalV;
SO_812 = Fn((V _arrowThis837, int _argc830, V n_836, V _a833, V _a834, V _a835, V[] _rest831) => {
IC[] _ic838 = _ic;
return ((GetC(I_809, "key", ref _ic838[309]) is var _t839 && !Truthy(_t839) ? _t839 : GetK(STATES_46, ((V)(JsStrBuf.Begin().V(n_836).S("@").V(GetC(I_809, "key", ref _ic838[310])).End())))) is var _t840 && Truthy(_t840) ? _t840 : GetK(STATES_46, n_836));
}, 1, "", true);
st_813 = Call(SO_812, V.Undef, GetC(GetC(I_809, "cur", ref _ic841[311]), "name", ref _ic841[312]));
t_814 = ((V)((ToNum(now_810) - ToNum(GetC(GetC(I_809, "cur", ref _ic841[313]), "t0", ref _ic841[314])))));
if (Truthy(((GetC(st_813, "hold", ref _ic841[315]) is var _t842 && !Truthy(_t842) ? _t842 : GetC(I_809, "holdOn", ref _ic841[316])) is var _t843 && !Truthy(_t843) ? _t843 : (Gt(t_814, GetI(GetC(st_813, "hold", ref _ic841[317]), 0)) ? V.True : V.False)))) {
V A_844 = default;
double L_845 = 0;
double c_846 = 0;
A_844 = GetI(GetC(st_813, "hold", ref _ic841[318]), 0);
L_845 = (ToNum(GetI(GetC(st_813, "hold", ref _ic841[319]), 1)) - ToNum(A_844));
c_846 = System.Math.Floor(((ToNum(t_814) - ToNum(A_844)) / L_845));
t_814 = Add(A_844, ((V)(((ToNum(t_814) - ToNum(A_844)) % L_845))));
if (!SEqN(GetC(I_809, "hcy", ref _ic841[320]), c_846)) {
SetC(I_809, "hcy", ((V)(c_846)), ref _ic841[321]);
InvokeC((GetC(st_813, "ev", ref _ic841[323]) is var _t857 && Truthy(_t857) ? _t857 : Arr()), "forEach", ref _mc858[67], Fn((V _arrowThis855, int _argc847, V e_853, V i_854, V _a851, V _a852, V[] _rest848) => {
IC[] _ic856 = _ic;
if ((Ge(GetI(e_853, 0), A_844) && Lt(GetI(e_853, 0), Add(A_844, ((V)(L_845)))))) {
DeleteK(GetC(I_809, "evF", ref _ic856[322]), i_854);
}
return default;
}, 2, "", true));
SetC(I_809, "emL", NewObj(0).V, ref _ic841[324]);
}
}
if (Truthy((GetC(st_813, "dur", ref _ic841[325]) is var _t859 && !Truthy(_t859) ? _t859 : (Ge(t_814, GetC(st_813, "dur", ref _ic841[326])) ? V.True : V.False)))) {
Call(setState_53, V.Undef, I_809, (Truthy(GetLen(GetC(I_809, "queue", ref _ic841[329]))) ? InvokeC(GetC(I_809, "queue", ref _ic841[327]), "shift", ref _mc858[68]) : (GetC(st_813, "next", ref _ic841[328]) is var _t860 && Truthy(_t860) ? _t860 : ((V)("idle")))), now_810, (true ? V.True : V.False));
st_813 = Call(SO_812, V.Undef, GetC(GetC(I_809, "cur", ref _ic841[330]), "name", ref _ic841[331]));
t_814 = ((V)(0D));
}
FL_815 = (Truthy(GetC(GV("window", ref _ic841[341]), "SquishConfig", ref _ic841[342])) ? InvokeC(GetC(GV("window", ref _ic841[336]), "SquishConfig", ref _ic841[337]), "filter", ref _mc858[69], GetC(I_809, "ak", ref _ic841[332]), (((GetC(I_809, "hfid", ref _ic841[333]) is var _t861 && !Truthy(_t861) ? _t861 : GetC(I_809, "key", ref _ic841[334])) is var _t862 && !Truthy(_t862) ? _t862 : GetK(FIDK_108, GetC(I_809, "key", ref _ic841[335]))) is var _t863 && Truthy(_t863) ? _t863 : FIDGETS_107)) : (((GetC(I_809, "hfid", ref _ic841[338]) is var _t864 && !Truthy(_t864) ? _t864 : GetC(I_809, "key", ref _ic841[339])) is var _t865 && !Truthy(_t865) ? _t865 : GetK(FIDK_108, GetC(I_809, "key", ref _ic841[340]))) is var _t866 && Truthy(_t866) ? _t866 : FIDGETS_107));
if (Truthy((((((SEqS(GetC(GetC(I_809, "cur", ref _ic841[343]), "name", ref _ic841[344]), "idle") ? V.True : V.False) is var _t867 && !Truthy(_t867) ? _t867 : GetC(I_809, "fidgets", ref _ic841[345])) is var _t868 && !Truthy(_t868) ? _t868 : (!(Truthy(GetC(I_809, "press", ref _ic841[346]))) ? V.True : V.False)) is var _t869 && !Truthy(_t869) ? _t869 : (!(Truthy(GetC(I_809, "down", ref _ic841[347]))) ? V.True : V.False)) is var _t870 && !Truthy(_t870) ? _t870 : GetLen(FL_815)))) {
if (!(Truthy(GetC(I_809, "fidAt", ref _ic841[348])))) {
SetC(I_809, "fidAt", Add(now_810, ((V)((Truthy(GetC(I_809, "hfid", ref _ic841[351])) ? (3200D + (ToNum(InvokeC(GV("Math", ref _ic841[349]), "random", ref _mc858[70])) * 3600D)) : (4200D + (ToNum(InvokeC(GV("Math", ref _ic841[350]), "random", ref _mc858[71])) * 4200D)))))), ref _ic841[352]);
} else {
if (Gt(now_810, GetC(I_809, "fidAt", ref _ic841[353]))) {
V f_871 = default;
SetC(I_809, "fidAt", ((V)(0D)), ref _ic841[354]);
f_871 = V.Undef;
do {
f_871 = GetIdx(FL_815, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic841[355]), "random", ref _mc858[72])) * ToNum(GetLen(FL_815)))));
} while ((GtN(GetLen(FL_815), 1D) && SEq(f_871, GetC(I_809, "lastFid", ref _ic841[356]))));
SetC(I_809, "lastFid", f_871, ref _ic841[357]);
Call(setState_53, V.Undef, I_809, f_871, now_810, (true ? V.True : V.False));
st_813 = Call(SO_812, V.Undef, f_871);
t_814 = ((V)(0D));
}
}
} else {
if (!SEqS(GetC(GetC(I_809, "cur", ref _ic841[358]), "name", ref _ic841[359]), "idle")) {
SetC(I_809, "fidAt", ((V)(0D)), ref _ic841[360]);
}
}
if (Truthy(GetC(st_813, "emit", ref _ic841[361]))) {
V tl_872 = default;
tl_872 = (Truthy(GetC(st_813, "loop", ref _ic841[363])) ? ((V)((ToNum(t_814) % ToNum(GetC(st_813, "loop", ref _ic841[362]))))) : t_814);
InvokeC(GetC(st_813, "emit", ref _ic841[366]), "forEach", ref _mc858[73], Fn((V _arrowThis881, int _argc873, V m_879, V i_880, V _a877, V _a878, V[] _rest874) => {
IC[] _ic882 = _ic;
if (((Ge(tl_872, GetI(m_879, 0)) && Le(tl_872, GetI(m_879, 1))) && Ge(((V)((ToNum(now_810) - ToNum((GetK(GetC(I_809, "emL", ref _ic882[364]), i_880) is var _t883 && Truthy(_t883) ? _t883 : ((V)(0D))))))), GetI(m_879, 2)))) {
SetK(GetC(I_809, "emL", ref _ic882[365]), i_880, now_810);
Call(emit_59, V.Undef, I_809, GetI(m_879, 3), GetI(m_879, 4), GetI(m_879, 5));
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(st_813, "ev", ref _ic841[367]))) {
double c_884 = 0;
V tl_885 = default;
c_884 = (Truthy(GetC(st_813, "loop", ref _ic841[369])) ? System.Math.Floor((ToNum(t_814) / ToNum(GetC(st_813, "loop", ref _ic841[368])))) : 0D);
tl_885 = (Truthy(GetC(st_813, "loop", ref _ic841[371])) ? ((V)((ToNum(t_814) % ToNum(GetC(st_813, "loop", ref _ic841[370]))))) : t_814);
if (!SEqN(GetC(I_809, "evC", ref _ic841[372]), c_884)) {
SetC(I_809, "evC", ((V)(c_884)), ref _ic841[373]);
SetC(I_809, "evF", NewObj(0).V, ref _ic841[374]);
}
InvokeC(GetC(st_813, "ev", ref _ic841[377]), "forEach", ref _mc858[74], Fn((V _arrowThis894, int _argc886, V e_892, V i_893, V _a890, V _a891, V[] _rest887) => {
IC[] _ic895 = _ic;
if ((Ge(tl_885, GetI(e_892, 0)) && !(Truthy(GetK(GetC(I_809, "evF", ref _ic895[375]), i_893))))) {
SetK(GetC(I_809, "evF", ref _ic895[376]), i_893, ((V)(1D)));
Call(fire_54, V.Undef, I_809, e_892, now_810);
}
return default;
}, 2, "", true));
}
P_816 = Call(poseAt_51, V.Undef, GetC(GetC(I_809, "cur", ref _ic841[378]), "name", ref _ic841[379]), t_814, GetC(I_809, "key", ref _ic841[380]));
if (Truthy(GetC(I_809, "prev", ref _ic841[381]))) {
V w_896 = default;
w_896 = InvokeC(EZ_23, "io", ref _mc858[75], ((V)(H419(((ToNum(now_810) - ToNum(GetC(I_809, "bt0", ref _ic841[382]))) / ToNum(GetC(I_809, "bd", ref _ic841[383]))), 0D, 1D))));
if (GeN(w_896, 1D)) {
SetC(I_809, "prev", V.Null, ref _ic841[384]);
} else {
V Q_897 = default;
Q_897 = (GetC(GetC(I_809, "prev", ref _ic841[385]), "frozen", ref _ic841[386]) is var _t898 && Truthy(_t898) ? _t898 : Call(poseAt_51, V.Undef, GetC(GetC(I_809, "prev", ref _ic841[387]), "name", ref _ic841[388]), ((V)((ToNum(now_810) - ToNum(GetC(GetC(I_809, "prev", ref _ic841[389]), "t0", ref _ic841[390]))))), GetC(I_809, "key", ref _ic841[391])));
{
foreach (V _k899 in ForInKeys(P_816)) {
V k_900 = default;
k_900 = _k899;
if (SEqS(k_900, "spin")) {
double d_901 = 0;
d_901 = (ToNum(GetC(P_816, "spin", ref _ic841[392])) - ToNum(GetC(Q_897, "spin", ref _ic841[393])));
d_901 = ((((d_901 % 360D) + 540D) % 360D) - 180D);
SetC(P_816, "spin", Add(GetC(Q_897, "spin", ref _ic841[394]), ((V)((d_901 * ToNum(w_896))))), ref _ic841[395]);
} else {
SetK(P_816, k_900, Call(lerp_15, V.Undef, (GetK(Q_897, k_900).IsNullish ? GetK(P_816, k_900) : GetK(Q_897, k_900)), GetK(P_816, k_900), w_896));
}
}
}
}
}
if (Truthy(GetC(I_809, "ext", ref _ic841[396]))) {
{
foreach (V _k902 in ForInKeys(GetC(I_809, "ext", ref _ic841[397]))) {
V k_903 = default;
k_903 = _k902;
SetK(P_816, k_903, Add((GetK(P_816, k_903) is var _t904 && Truthy(_t904) ? _t904 : ((V)(0D))), GetK(GetC(I_809, "ext", ref _ic841[398]), k_903)));
}
}
}
SetC(I_809, "lastP", Object_assign(NewObj(0).V, P_816), ref _ic841[399]);
InvokeC(GetC(I_809, "flw", ref _ic841[401]), "step", ref _mc858[76], ((V)((Truthy(GetC(st_813, "look", ref _ic841[400])) ? 1D : 0D))), dt_811);
lw_817 = H419(ToNum(GetC(GetC(I_809, "flw", ref _ic841[402]), "v", ref _ic841[403])), 0D, 1D);
tx_818 = ((V)(0D));
ty_819 = ((V)(0D));
if (Truthy(GetC(I_809, "ptr", ref _ic841[404]))) {
tx_818 = GetC(GetC(I_809, "ptr", ref _ic841[405]), "x", ref _ic841[406]);
ty_819 = GetC(GetC(I_809, "ptr", ref _ic841[407]), "y", ref _ic841[408]);
} else {
if (Gt(now_810, GetC(I_809, "glAt", ref _ic841[409]))) {
V g_905 = default;
g_905 = (LtN(InvokeC(GV("Math", ref _ic841[412]), "random", ref _mc858[79]), 0.3) ? Arr(((V)(0D)), ((V)(0D))) : Arr(((V)((((ToNum(InvokeC(GV("Math", ref _ic841[410]), "random", ref _mc858[77])) * 2D) - 1D) * 0.9))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic841[411]), "random", ref _mc858[78])) - 0.5) * 0.7)))));
if (((System.Math.Abs((ToNum(GetI(g_905, 0)) - ToNum(GetI(GetC(I_809, "gl", ref _ic841[413]), 0)))) > 0.9) && ((ToNum(now_810) - ToNum(GetC(I_809, "blinkT", ref _ic841[414]))) > 800D))) {
SetC(I_809, "blinkT", Add(now_810, ((V)(60D))), ref _ic841[415]);
SetC(I_809, "dbl", (false ? V.True : V.False), ref _ic841[416]);
}
SetC(I_809, "gl", g_905, ref _ic841[417]);
SetC(I_809, "glAt", Add(Add(now_810, ((V)(1400D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic841[418]), "random", ref _mc858[80])) * 2600D)))), ref _ic841[419]);
}
tx_818 = GetI(GetC(I_809, "gl", ref _ic841[420]), 0);
ty_819 = GetI(GetC(I_809, "gl", ref _ic841[421]), 1);
}
InvokeC(GetC(I_809, "fex", ref _ic841[422]), "step", ref _mc858[81], tx_818, dt_811);
InvokeC(GetC(I_809, "fey", ref _ic841[423]), "step", ref _mc858[82], ty_819, dt_811);
InvokeC(GetC(I_809, "fhx", ref _ic841[424]), "step", ref _mc858[83], tx_818, dt_811);
InvokeC(GetC(I_809, "fhy", ref _ic841[425]), "step", ref _mc858[84], ty_819, dt_811);
if (Truthy(InvokeC(HYAW_49, "has", ref _mc858[85], GetC(I_809, "key", ref _ic841[426])))) {
OpSetC(P_816, "hyaw", 0, ((V)(((ToNum(GetC(GetC(I_809, "fhx", ref _ic841[427]), "v", ref _ic841[428])) * 0.62) * lw_817))), ref _ic841[429]);
OpSetC(P_816, "turn", 0, ((V)(((ToNum(GetC(GetC(I_809, "fhx", ref _ic841[430]), "v", ref _ic841[431])) * 0.06) * lw_817))), ref _ic841[432]);
} else {
OpSetC(P_816, "turn", 0, ((V)(((ToNum(GetC(GetC(I_809, "fhx", ref _ic841[433]), "v", ref _ic841[434])) * 0.6) * lw_817))), ref _ic841[435]);
}
OpSetC(P_816, "lx", 0, ((V)((ToNum(GetC(GetC(I_809, "fex", ref _ic841[436]), "v", ref _ic841[437])) * lw_817))), ref _ic841[438]);
OpSetC(P_816, "ly", 0, ((V)((ToNum(GetC(GetC(I_809, "fey", ref _ic841[439]), "v", ref _ic841[440])) * lw_817))), ref _ic841[441]);
OpSetC(P_816, "pitch", 1, ((V)(((ToNum(GetC(GetC(I_809, "fhy", ref _ic841[442]), "v", ref _ic841[443])) * 0.35) * lw_817))), ref _ic841[444]);
OpSetC(P_816, "htilt", 0, ((V)(((ToNum(GetC(GetC(I_809, "fhx", ref _ic841[445]), "v", ref _ic841[446])) * 2.5) * lw_817))), ref _ic841[447]);
if (Gt(now_810, GetC(I_809, "blinkAt", ref _ic841[448]))) {
SetC(I_809, "blinkT", now_810, ref _ic841[449]);
SetC(I_809, "dbl", (LtN(InvokeC(GV("Math", ref _ic841[450]), "random", ref _mc858[86]), 0.2) ? V.True : V.False), ref _ic841[451]);
SetC(I_809, "blinkAt", Add(Add(now_810, ((V)(2200D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic841[452]), "random", ref _mc858[87])) * 3200D)))), ref _ic841[453]);
}
if (!(Truthy(GetC(st_813, "noBlink", ref _ic841[454])))) {
V b_906 = default;
b_906 = Call(blinkC_66, V.Undef, ((V)((ToNum(now_810) - ToNum(GetC(I_809, "blinkT", ref _ic841[455]))))));
if (Truthy(GetC(I_809, "dbl", ref _ic841[456]))) {
b_906 = ((V)(Max(ToNum(b_906), ToNum(Call(blinkC_66, V.Undef, ((V)(((ToNum(now_810) - ToNum(GetC(I_809, "blinkT", ref _ic841[457]))) - 260D))))))));
}
SetC(P_816, "close", ((V)(Max(ToNum(GetC(P_816, "close", ref _ic841[458])), ToNum(b_906)))), ref _ic841[459]);
}
sqz0_820 = (GetC(I_809, "press", ref _ic841[460]) is var _t907 && !Truthy(_t907) ? _t907 : (!(Truthy(GetC(I_809, "holdOn", ref _ic841[461]))) ? V.True : V.False));
SetC(GetC(I_809, "fp", ref _ic841[462]), "w", ((V)((Truthy(sqz0_820) ? 14D : 28D))), ref _ic841[463]);
InvokeC(GetC(I_809, "fp", ref _ic841[464]), "step", ref _mc858[88], ((V)((Truthy(sqz0_820) ? 1D : 0D))), dt_811);
pv_821 = H419(ToNum(GetC(GetC(I_809, "fp", ref _ic841[465]), "v", ref _ic841[466])), 0D, 1.05);
ht_822 = (Truthy(sqz0_820) ? (ToNum(now_810) - ToNum(GetC(I_809, "pressT", ref _ic841[467]))) : 0D);
if ((pv_821 > 0.001)) {
V PR_908 = default;
OpSetC(P_816, "sq", 0, ((V)((pv_821 * (0.34 + (0.06 * H419((ht_822 / 2000D), 0D, 1D)))))), ref _ic841[468]);
SetC(P_816, "hap", ((V)(Max(ToNum(GetC(P_816, "hap", ref _ic841[469])), (pv_821 * 0.85)))), ref _ic841[470]);
OpSetC(P_816, "armL", 0, ((V)((pv_821 * 22D))), ref _ic841[471]);
OpSetC(P_816, "armR", 0, ((V)((pv_821 * 22D))), ref _ic841[472]);
OpSetC(P_816, "earL", 0, ((V)((pv_821 * 14D))), ref _ic841[473]);
OpSetC(P_816, "earR", 0, ((V)((pv_821 * 14D))), ref _ic841[474]);
SetC(P_816, "blush", ((V)(Max(ToNum(GetC(P_816, "blush", ref _ic841[475])), (pv_821 * H419(((ht_822 - 400D) / 900D), 0D, 1D))))), ref _ic841[476]);
if ((ht_822 > 1300D)) {
OpSetC(P_816, "x", 0, ((V)(((FdLibm.Sin((ToNum(now_810) / 24D)) * 0.22) * pv_821))), ref _ic841[477]);
}
PR_908 = (GetC(I_809, "key", ref _ic841[478]) is var _t909 && !Truthy(_t909) ? _t909 : GetK(PRESS_109, GetC(I_809, "key", ref _ic841[479])));
if (Truthy(PR_908)) {
{
foreach (V _k910 in ForInKeys(PR_908)) {
V k_911 = default;
k_911 = _k910;
OpSetK(P_816, k_911, 0, ((V)((pv_821 * ToNum(GetK(PR_908, k_911))))));
}
}
}
}
SetC(I_809, "dent", V.Null, ref _ic841[480]);
SetC(I_809, "shots", InvokeC(GetC(I_809, "shots", ref _ic841[491]), "filter", ref _mc858[89], Fn((V _arrowThis919, int _argc912, V s_918, V _a915, V _a916, V _a917, V[] _rest913) => {
IC[] _ic921 = _ic;
double u_920 = 0;
u_920 = (ToNum(now_810) - ToNum(GetC(s_918, "t0", ref _ic921[481])));
if (Gt(((V)(u_920)), GetC(GetC(s_918, "S", ref _ic921[482]), "dur", ref _ic921[483]))) {
return (false ? V.True : V.False);
}
{
foreach (V _k922 in ForInKeys(GetC(GetC(s_918, "S", ref _ic921[484]), "k", ref _ic921[485]))) {
V k_923 = default;
k_923 = _k922;
V v_924 = default;
v_924 = Call(kv_24, V.Undef, GetK(GetC(GetC(s_918, "S", ref _ic921[486]), "k", ref _ic921[487]), k_923), ((V)(u_920)));
if (SEqS(k_923, "dent")) {
SetC(I_809, "dent", Lit(ref _sh[11], _ln[11], GetC(s_918, "x", ref _ic921[488]), GetC(s_918, "y", ref _ic921[489]), v_924), ref _ic921[490]);
} else {
OpSetK(P_816, k_923, 0, v_924);
}
}
}
return (true ? V.True : V.False);
return default;
}, 1, "", true)), ref _ic841[492]);
if (Truthy((((GtN(GetC(P_816, "prs", ref _ic841[493]), 0.01) ? V.True : V.False) is var _t925 && !Truthy(_t925) ? _t925 : GetC(I_809, "prsAt", ref _ic841[494])) is var _t926 && !Truthy(_t926) ? _t926 : ((!(Truthy(GetC(I_809, "dent", ref _ic841[495]))) || Lt(GetC(GetC(I_809, "dent", ref _ic841[496]), "a", ref _ic841[497]), GetC(P_816, "prs", ref _ic841[498]))) ? V.True : V.False)))) {
SetC(I_809, "dent", Lit(ref _sh[12], _ln[12], GetI(GetC(I_809, "prsAt", ref _ic841[499]), 0), GetI(GetC(I_809, "prsAt", ref _ic841[500]), 1), GetC(P_816, "prs", ref _ic841[501]), ((V)(1.7))), ref _ic841[502]);
}
if (Truthy(GetC(I_809, "spinTw", ref _ic841[503]))) {
double u_927 = 0;
u_927 = H419(((ToNum(now_810) - ToNum(GetC(GetC(I_809, "spinTw", ref _ic841[504]), "t0", ref _ic841[505]))) / ToNum(GetC(GetC(I_809, "spinTw", ref _ic841[506]), "d", ref _ic841[507]))), 0D, 1D);
SetC(I_809, "spinOff", Call(lerp_15, V.Undef, GetC(GetC(I_809, "spinTw", ref _ic841[512]), "from", ref _ic841[513]), GetC(GetC(I_809, "spinTw", ref _ic841[514]), "to", ref _ic841[515]), InvokeC(EZ_23, "bk", ref _mc858[91], ((V)(u_927)))), ref _ic841[516]);
if ((u_927 >= 1D)) {
SetC(I_809, "spinOff", ((V)((ToNum(GetC(GetC(I_809, "spinTw", ref _ic841[517]), "to", ref _ic841[518])) % 360D))), ref _ic841[519]);
SetC(I_809, "spinTw", V.Null, ref _ic841[520]);
}
}
OpSetC(P_816, "spin", 0, GetC(I_809, "spinOff", ref _ic841[521]), ref _ic841[522]);
InvokeC(GetC(I_809, "fs", ref _ic841[524]), "step", ref _mc858[92], GetC(P_816, "sq", ref _ic841[523]), dt_811);
SetC(I_809, "hs", ((V)(H419(((ToNum(GetC(GetC(I_809, "fs", ref _ic841[525]), "v", ref _ic841[526])) - ToNum(GetC(P_816, "sq", ref _ic841[527]))) * 0.55), (-0.12), 0.12))), ref _ic841[528]);
hx_823 = Add(Add(Add(GetC(P_816, "x", ref _ic841[529]), GetC(P_816, "lean", ref _ic841[530])), ((V)((ToNum(GetC(P_816, "tilt", ref _ic841[531])) * 0.9)))), ((V)((ToNum(GetC(P_816, "htilt", ref _ic841[532])) * 0.4))));
InvokeC(GetC(I_809, "fx", ref _ic841[533]), "step", ref _mc858[93], hx_823, dt_811);
ed_824 = H419((ToNum(GetC(GetC(I_809, "fx", ref _ic841[534]), "v", ref _ic841[535])) - ToNum(hx_823)), (-8D), 8D);
InvokeC(GetC(I_809, "fl", ref _ic841[537]), "step", ref _mc858[94], GetC(P_816, "lift", ref _ic841[536]), dt_811);
ld_825 = H419((ToNum(GetC(GetC(I_809, "fl", ref _ic841[538]), "v", ref _ic841[539])) - ToNum(GetC(P_816, "lift", ref _ic841[540]))), (-10D), 10D);
SetC(I_809, "ld", ((V)(ld_825)), ref _ic841[541]);
if (!GetC(I_809, "lastSpin", ref _ic841[542]).IsNullish) {
double dd_928 = 0;
dd_928 = (ToNum(GetC(P_816, "spin", ref _ic841[543])) - ToNum(GetC(I_809, "lastSpin", ref _ic841[544])));
if ((System.Math.Abs(dd_928) > 180D)) {
OpSetC(GetC(I_809, "fsp", ref _ic841[545]), "v", 0, ((V)((Round((dd_928 / 360D)) * 360D))), ref _ic841[546]);
}
}
SetC(I_809, "lastSpin", GetC(P_816, "spin", ref _ic841[547]), ref _ic841[548]);
InvokeC(GetC(I_809, "fsp", ref _ic841[550]), "step", ref _mc858[95], GetC(P_816, "spin", ref _ic841[549]), dt_811);
sd_826 = H419((ToNum(GetC(GetC(I_809, "fsp", ref _ic841[551]), "v", ref _ic841[552])) - ToNum(GetC(P_816, "spin", ref _ic841[553]))), (-40D), 40D);
if (Truthy(GetC(st_813, "whip", ref _ic841[554]))) {
V SB_929 = default;
SB_929 = GetC(I_809, "spb", ref _ic841[555]);
if (Truthy(SB_929)) {
SetC(GetC(SB_929, "f", ref _ic841[557]), "v", GetC(P_816, "spin", ref _ic841[556]), ref _ic841[558]);
SetC(GetC(SB_929, "f", ref _ic841[559]), "d", ((V)(0D)), ref _ic841[560]);
SetC(SB_929, "last", GetC(P_816, "spin", ref _ic841[561]), ref _ic841[562]);
SetC(GetC(SB_929, "w", ref _ic841[563]), "v", ((V)(0D)), ref _ic841[564]);
SetC(GetC(SB_929, "w", ref _ic841[565]), "d", ((V)(0D)), ref _ic841[566]);
SetC(GetC(SB_929, "wl", ref _ic841[567]), "v", ((V)(0D)), ref _ic841[568]);
SetC(GetC(SB_929, "wl", ref _ic841[569]), "d", ((V)(0D)), ref _ic841[570]);
}
SetC(I_809, "spTw", ((V)(0D)), ref _ic841[571]);
SetC(I_809, "spF", ((V)(0D)), ref _ic841[572]);
} else {
V SB_930 = default;
double dd_931 = 0;
double tw_932 = 0;
double om_933 = 0;
double f_934 = 0;
SB_930 = (GetC(I_809, "spb", ref _ic841[573]) is var _t935 && Truthy(_t935) ? _t935 : SetC(I_809, "spb", Lit(ref _sh[13], _ln[13], New(Fol_25, GetC(P_816, "spin", ref _ic841[574]), ((V)(7.5)), ((V)(0.42))), New(Fol_25, ((V)(0D)), ((V)(10D)), ((V)(0.75))), New(Fol_25, ((V)(0D)), ((V)(6D)), ((V)(0.55))), GetC(P_816, "spin", ref _ic841[575])), ref _ic841[576]));
dd_931 = (ToNum(GetC(P_816, "spin", ref _ic841[577])) - ToNum(GetC(SB_930, "last", ref _ic841[578])));
if ((System.Math.Abs(dd_931) > 180D)) {
double k_936 = 0;
k_936 = (Round((dd_931 / 360D)) * 360D);
OpSetC(GetC(SB_930, "f", ref _ic841[579]), "v", 0, ((V)(k_936)), ref _ic841[580]);
dd_931 = (dd_931 - k_936);
}
SetC(SB_930, "last", GetC(P_816, "spin", ref _ic841[581]), ref _ic841[582]);
InvokeC(GetC(SB_930, "f", ref _ic841[584]), "step", ref _mc858[96], GetC(P_816, "spin", ref _ic841[583]), dt_811);
tw_932 = H419((ToNum(GetC(GetC(SB_930, "f", ref _ic841[585]), "v", ref _ic841[586])) - ToNum(GetC(P_816, "spin", ref _ic841[587]))), (-40D), 40D);
om_933 = (GtN(dt_811, 0.002) ? (System.Math.Abs(dd_931) / ToNum(dt_811)) : 0D);
InvokeC(GetC(SB_930, "w", ref _ic841[588]), "step", ref _mc858[97], ((V)(H419((om_933 / 540D), 0D, 1D))), dt_811);
f_934 = H419(ToNum(GetC(GetC(SB_930, "w", ref _ic841[589]), "v", ref _ic841[590])), 0D, 1D);
InvokeC(GetC(SB_930, "wl", ref _ic841[591]), "step", ref _mc858[98], ((V)(f_934)), dt_811);
SetC(I_809, "spTw", ((V)(((tw_932 * 0.9) * D2R_11))), ref _ic841[592]);
SetC(I_809, "spF", ((V)(f_934)), ref _ic841[593]);
if (!(Truthy(GetC(I_809, "generic", ref _ic841[594])))) {
SetC(P_816, "twist", Add((GetC(P_816, "twist", ref _ic841[595]) is var _t937 && Truthy(_t937) ? _t937 : ((V)(0D))), ((V)(((tw_932 * 0.9) / 40D)))), ref _ic841[596]);
}
OpSetC(P_816, "sq", 0, ((V)((((-0.045) * f_934) + H419(((ToNum(GetC(GetC(SB_930, "wl", ref _ic841[597]), "v", ref _ic841[598])) - f_934) * 0.14), (-0.03), 0.05)))), ref _ic841[599]);
OpSetC(P_816, "lift", 0, ((V)((1.5 * f_934))), ref _ic841[600]);
OpSetC(P_816, "armL", 0, ((V)((18D * f_934))), ref _ic841[601]);
OpSetC(P_816, "armR", 0, ((V)((18D * f_934))), ref _ic841[602]);
}
SetC(I_809, "ed", ((V)(ed_824)), ref _ic841[603]);
OpSetC(P_816, "earL", 0, ((V)(H419((((-ed_824) * 2D) - (ld_825 * 1.3)), (-22D), 22D))), ref _ic841[604]);
OpSetC(P_816, "earR", 0, ((V)(H419(((ed_824 * 2D) - (ld_825 * 1.3)), (-22D), 22D))), ref _ic841[605]);
OpSetC(P_816, "wag", 0, ((V)(H419(((sd_826 * 0.5) - (ed_824 * 3D)), (-30D), 30D))), ref _ic841[606]);
if (Truthy(InvokeC(SOFT_50, "has", ref _mc858[99], GetC(I_809, "key", ref _ic841[607])))) {
V J_938 = default;
V g_939 = default;
V tx_940 = default;
V ty_941 = default;
V M_942 = default;
V lx_943 = default;
double yw_944 = 0;
double spd_945 = 0;
V sg_946 = default;
J_938 = (GetC(I_809, "jel", ref _ic841[608]) is var _t947 && Truthy(_t947) ? _t947 : SetC(I_809, "jel", Lit(ref _sh[14], _ln[14], New(Fol_25, ((V)(0D)), ((V)(7D)), ((V)(0.3))), New(Fol_25, ((V)(0D)), ((V)(8D)), ((V)(0.36)))), ref _ic841[609]));
g_939 = (GetC(st_813, "soft", ref _ic841[610]) is var _t948 && Truthy(_t948) ? _t948 : ((V)(1D)));
tx_940 = Add(Add(Add(Add(GetC(P_816, "x", ref _ic841[611]), ((V)((ToNum(GetC(P_816, "tilt", ref _ic841[612])) * 0.9)))), ((V)((ToNum(GetC(P_816, "turn", ref _ic841[613])) * 5D)))), ((V)((ToNum(GetC(P_816, "bend", ref _ic841[614])) * 0.3)))), GetC(P_816, "lean", ref _ic841[615]));
ty_941 = GetC(P_816, "lift", ref _ic841[616]);
OpSetC(P_816, "bend", 0, ((V)(H419((((ToNum(GetC(GetC(J_938, "x", ref _ic841[617]), "v", ref _ic841[618])) - ToNum(tx_940)) * 2.6) * ToNum(g_939)), (-16D), 16D))), ref _ic841[619]);
OpSetC(P_816, "sq", 0, ((V)(H419((((ToNum(GetC(GetC(J_938, "y", ref _ic841[620]), "v", ref _ic841[621])) - ToNum(ty_941)) * 0.008) * ToNum(g_939)), (-0.06), 0.06))), ref _ic841[622]);
M_942 = (GetC(I_809, "mot", ref _ic841[623]) is var _t949 && Truthy(_t949) ? _t949 : SetC(I_809, "mot", Lit(ref _sh[15], _ln[15], V.Null, ((V)(0D)), ((V)(0D)), New(Fol_25, ((V)(0D)), ((V)(15D)), ((V)(1D))), New(Fol_25, ((V)(0D)), ((V)(15D)), ((V)(1D)))), ref _ic841[624]));
lx_943 = Add(Add(Add(GetC(P_816, "x", ref _ic841[625]), ((V)((ToNum(GetC(P_816, "tilt", ref _ic841[626])) * 0.9)))), GetC(P_816, "lean", ref _ic841[627])), ((V)((ToNum(GetC(P_816, "bend", ref _ic841[628])) * 0.35))));
yw_944 = (ToNum(Add(Add(GetC(P_816, "turn", ref _ic841[629]), GetC(P_816, "hyaw", ref _ic841[630])), GetC(P_816, "twist", ref _ic841[631]))) * 40D);
if ((!GetC(M_942, "lx", ref _ic841[632]).IsNullish && GtN(dt_811, 0.002))) {
InvokeC(GetC(M_942, "vx", ref _ic841[635]), "step", ref _mc858[100], ((V)((((ToNum(lx_943) - ToNum(GetC(M_942, "lx", ref _ic841[633]))) / ToNum(dt_811)) + ((((yw_944 - ToNum(GetC(M_942, "yw", ref _ic841[634]))) * D2R_11) / ToNum(dt_811)) * 4D)))), dt_811);
InvokeC(GetC(M_942, "vy", ref _ic841[638]), "step", ref _mc858[101], ((V)((((-(ToNum(GetC(P_816, "lift", ref _ic841[636])) - ToNum(GetC(M_942, "ly", ref _ic841[637])))) / ToNum(dt_811)) * 0.45))), dt_811);
}
SetC(M_942, "lx", lx_943, ref _ic841[639]);
SetC(M_942, "ly", GetC(P_816, "lift", ref _ic841[640]), ref _ic841[641]);
SetC(M_942, "yw", ((V)(yw_944)), ref _ic841[642]);
spd_945 = Hypot(ToNum(GetC(GetC(M_942, "vx", ref _ic841[643]), "v", ref _ic841[644])), ToNum(GetC(GetC(M_942, "vy", ref _ic841[645]), "v", ref _ic841[646])));
sg_946 = (!GetC(st_813, "stretch", ref _ic841[648]).IsNullish ? GetC(st_813, "stretch", ref _ic841[647]) : ((V)(1D)));
SetC(I_809, "ms", ((spd_945 > 2D) ? Lit(ref _sh[16], _ln[16], ((V)(H419(((spd_945 * 0.0034) * ToNum(sg_946)), 0D, (0.26 * Max(1D, (ToNum(sg_946) * 0.8)))))), ((V)((ToNum(GetC(GetC(M_942, "vx", ref _ic841[649]), "v", ref _ic841[650])) / spd_945))), ((V)((ToNum(GetC(GetC(M_942, "vy", ref _ic841[651]), "v", ref _ic841[652])) / spd_945)))) : V.Null), ref _ic841[653]);
} else {
SetC(I_809, "ms", V.Null, ref _ic841[654]);
}
if (Truthy((GetC(P_816, "sk", ref _ic841[655]) is var _t950 && Truthy(_t950) ? _t950 : GetC(P_816, "dv", ref _ic841[656])))) {
OpSetC(P_816, "lift", 1, Add((GetC(P_816, "sk", ref _ic841[657]) is var _t951 && Truthy(_t951) ? _t951 : ((V)(0D))), ((V)((ToNum((GetC(P_816, "dv", ref _ic841[658]) is var _t952 && Truthy(_t952) ? _t952 : ((V)(0D)))) * 30D)))), ref _ic841[659]);
}
{
V lf_953 = default;
double tw_954 = 0;
double airB_955 = 0;
double air_956 = 0;
V jk_957 = default;
V jm_958 = default;
double nsT_959 = 0;
V nsv_960 = default;
lf_953 = (((V)(ToNum(GetC(P_816, "lift", ref _ic841[660])))) is var _t961 && Truthy(_t961) ? _t961 : ((V)(0D)));
tw_954 = ((((ToNum(Add((((V)(ToNum(GetC(P_816, "tilt", ref _ic841[661])))) is var _t962 && Truthy(_t962) ? _t962 : ((V)(0D))), ((V)(180D)))) % 360D) + 360D) % 360D) - 180D);
airB_955 = (H417(H419(((ToNum(lf_953) - 1.5) / 7D), 0D, 1D)) * (1D - H419(ToNum((((V)(ToNum(GetC(P_816, "sit", ref _ic841[662])))) is var _t963 && Truthy(_t963) ? _t963 : ((V)(0D)))), 0D, 1D)));
air_956 = (airB_955 * (1D - H417(((System.Math.Abs(tw_954) - 25D) / 20D))));
jk_957 = ((V)(JsStrBuf.Begin().V(GetC(GetC(I_809, "cur", ref _ic841[663]), "name", ref _ic841[664])).S("@").V((GetC(I_809, "key", ref _ic841[665]) is var _t964 && Truthy(_t964) ? _t964 : ((V)("")))).End()));
jm_958 = GetK(JUMPY_21, jk_957);
if (jm_958.IsNullish) {
double lo_965 = 0;
double hi_966 = 0;
double sd_967 = 0;
lo_965 = 1000000000D;
hi_966 = (-1000000000D);
sd_967 = Min(8000D, ToNum(((GetC(st_813, "dur", ref _ic841[666]) is var _t968 && Truthy(_t968) ? _t968 : GetC(st_813, "loop", ref _ic841[667])) is var _t969 && Truthy(_t969) ? _t969 : ((V)(3000D)))));
{
double u_970 = 0;
u_970 = 0D;
while (true) {
if (!((u_970 <= sd_967))) break;
V v_972 = default;
v_972 = (((V)(ToNum(GetC(Call(poseAt_51, V.Undef, GetC(GetC(I_809, "cur", ref _ic841[668]), "name", ref _ic841[669]), ((V)(u_970)), GetC(I_809, "key", ref _ic841[670])), "lift", ref _ic841[671])))) is var _t973 && Truthy(_t973) ? _t973 : ((V)(0D)));
lo_965 = Min(lo_965, ToNum(v_972));
hi_966 = Max(hi_966, ToNum(v_972));
u_970 = (u_970 + 50D);
}
}
jm_958 = SetK(JUMPY_21, jk_957, ((V)((hi_966 - lo_965))));
}
nsT_959 = Max((GeN(jm_958, 1.5) ? 1D : 0D), (H417(((ToNum(lf_953) - 0.3) / 1D)) * (1D - H419(ToNum((((V)(ToNum(GetC(P_816, "sit", ref _ic841[672])))) is var _t974 && Truthy(_t974) ? _t974 : ((V)(0D)))), 0D, 1D))));
nsv_960 = (GetC(I_809, "airNS", ref _ic841[673]) is var _t975 && Truthy(_t975) ? _t975 : ((V)(0D)));
SetC(I_809, "airNS", ((V)((Gt(((V)(nsT_959)), nsv_960) ? (GeN(jm_958, 1.5) ? nsT_959 : Min(nsT_959, ToNum(Add(nsv_960, ((V)((ToNum(dt_811) * 20D))))))) : Max(nsT_959, (ToNum(nsv_960) - (ToNum(dt_811) * 4D)))))), ref _ic841[674]);
SetC(I_809, "noStr", ((V)(((ARMX_20 < 0D) ? 1D : ((ARMX_20 > 0D) ? 0D : (Truthy(Call(noStrOf_19, V.Undef, GetC(GetC(I_809, "cur", ref _ic841[677]), "name", ref _ic841[678]))) ? Min(1D, ToNum(Add((GetC(I_809, "noStr", ref _ic841[675]) is var _t976 && Truthy(_t976) ? _t976 : ((V)(0D))), ((V)((ToNum(dt_811) * 8D)))))) : Max(0D, (ToNum((GetC(I_809, "noStr", ref _ic841[676]) is var _t977 && Truthy(_t977) ? _t977 : ((V)(0D)))) - (ToNum(dt_811) * 4D)))))))), ref _ic841[679]);
if (((air_956 > 0.002) && (System.Math.Abs(tw_954) > 0.3))) {
double T_978 = 0;
double a_979 = 0;
V hiR_980 = default;
V kH_981 = default;
V kL_982 = default;
V h0_983 = default;
V l0_984 = default;
double k_985 = 0;
double top_986 = 0;
T_978 = (H419((tw_954 / 9D), (-1.2), 1.2) * air_956);
a_979 = System.Math.Abs(T_978);
hiR_980 = ((T_978 < 0D) ? V.True : V.False);
kH_981 = ((V)((Truthy(hiR_980) ? "armR" : "armL")));
kL_982 = ((V)((Truthy(hiR_980) ? "armL" : "armR")));
h0_983 = (((V)(ToNum(GetK(P_816, kH_981)))) is var _t987 && Truthy(_t987) ? _t987 : ((V)(0D)));
l0_984 = (((V)(ToNum(GetK(P_816, kL_982)))) is var _t988 && Truthy(_t988) ? _t988 : ((V)(0D)));
k_985 = Min(1D, (a_979 * 1.25));
top_986 = ((!(Truthy(GetC(I_809, "generic", ref _ic841[680]))) && !(Truthy((GetC(I_809, "RG", ref _ic841[681]) is var _t989 && !Truthy(_t989) ? _t989 : GetC(GetC(I_809, "RG", ref _ic841[682]), "wing", ref _ic841[683]))))) ? 125D : 130D);
if (LtN(h0_983, top_986)) {
SetK(P_816, kH_981, Add(h0_983, ((V)(((top_986 - ToNum(h0_983)) * k_985)))));
}
SetK(P_816, kL_982, Add(l0_984, ((V)((8D * a_979)))));
SetK(P_816, ((V)((Truthy(hiR_980) ? "footR" : "footL"))), Add((((V)(ToNum(GetK(P_816, ((V)((Truthy(hiR_980) ? "footR" : "footL"))))))) is var _t990 && Truthy(_t990) ? _t990 : ((V)(0D))), ((V)((3.6 * a_979)))));
SetK(P_816, ((V)((Truthy(hiR_980) ? "footL" : "footR"))), Add((((V)(ToNum(GetK(P_816, ((V)((Truthy(hiR_980) ? "footL" : "footR"))))))) is var _t991 && Truthy(_t991) ? _t991 : ((V)(0D))), ((V)((0.6 * a_979)))));
}
}
SetC(I_809, "propZ", GetC(st_813, "propZ", ref _ic841[684]), ref _ic841[685]);
if (Truthy(GetC(I_809, "generic", ref _ic841[686]))) {
if (!(Truthy(GetC(I_809, "ready", ref _ic841[687])))) {
return default;
}
InvokeC(I_809, "render", ref _mc858[102], I_809, P_816, now_810);
} else {
Call(render_70, V.Undef, I_809, P_816, now_810);
}
if (Truthy(GetC(I_809, "olDirty", ref _ic841[688]))) {
Call(outline_102, V.Undef, I_809);
}
if (Truthy(GetC(I_809, "olEls", ref _ic841[689]))) {
Call(outlineTick_103, V.Undef, I_809);
}
tt_827 = (ToNum(now_810) - ToNum(GetC(GetC(I_809, "cur", ref _ic841[690]), "t0", ref _ic841[691])));
fx_828 = (GetC(st_813, "fx", ref _ic841[692]) is var _t992 && Truthy(_t992) ? _t992 : GetK(FX_69, GetC(GetC(I_809, "cur", ref _ic841[693]), "name", ref _ic841[694])));
pr_829 = (Truthy(GetC(st_813, "prop", ref _ic841[696])) ? InvokeC(st_813, "prop", ref _mc858[103], I_809, ((V)(tt_827))) : (Truthy(GetC(I_809, "propFn", ref _ic841[695])) ? InvokeC(I_809, "propFn", ref _mc858[104], I_809, now_810) : ((V)(""))));
if (Truthy((pr_829 is var _t993 && Truthy(_t993) ? _t993 : GetC(I_809, "propOn", ref _ic841[697])))) {
SetC(GetC(GetC(I_809, "pg", ref _ic841[698]), "prop", ref _ic841[699]), "innerHTML", pr_829, ref _ic841[700]);
SetC(I_809, "propOn", (!(!(Truthy(pr_829))) ? V.True : V.False), ref _ic841[701]);
}
SetC(GetC(I_809, "fxG", ref _ic841[702]), "innerHTML", Add(Add(Add(Add(Call(drawParts_60, V.Undef, I_809, dt_811), (Truthy(fx_828) ? Call(fx_828, V.Undef, I_809, ((V)(tt_827))) : ((V)("")))), Call(water_65, V.Undef, I_809, P_816, now_810)), Call(dustBath_64, V.Undef, I_809, P_816, now_810)), Call(whipFx_68, V.Undef, I_809, P_816)), ref _ic841[703]);
return default;
}, 3, "tick", false);
whipFx_68 = Fn((V _self994, int _argc995, V I_1001, V P_1002, V _a999, V _a1000, V[] _rest996) => {
MC[] _mc1014 = _mc;
IC[] _ic1005 = _ic;
double s_1003 = 0;
V R_1004 = default;
if (_self994.IsNullish) _self994 = GlobalV;
s_1003 = H419(ToNum((((V)(ToNum(GetC(P_1002, "sblur", ref _ic1005[704])))) is var _t1006 && Truthy(_t1006) ? _t1006 : ((V)(0D)))), 0D, 1.5);
R_1004 = (GetC(I_1001, "root", ref _ic1005[705]) is var _t1007 && Truthy(_t1007) ? _t1007 : GetC(I_1001, "art", ref _ic1005[706]));
if (!(Truthy(R_1004))) {
return ((V)(""));
}
if (((s_1003 > 0.02) && !(Truthy(GetC(I_1001, "mbW", ref _ic1005[707]))))) {
V svg_1008 = default;
V NS_1009 = default;
V df_1010 = default;
V f_1011 = default;
V b_1012 = default;
V W_1013 = default;
svg_1008 = GetC(R_1004, "ownerSVGElement", ref _ic1005[708]);
NS_1009 = ((V)("http://www.w3.org/2000/svg"));
df_1010 = (InvokeC(svg_1008, "querySelector", ref _mc1014[105], ((V)("defs"))) is var _t1015 && Truthy(_t1015) ? _t1015 : InvokeC(svg_1008, "insertBefore", ref _mc1014[107], InvokeC(GV("document", ref _ic1005[709]), "createElementNS", ref _mc1014[106], NS_1009, ((V)("defs"))), GetC(svg_1008, "firstChild", ref _ic1005[710])));
f_1011 = InvokeC(GV("document", ref _ic1005[711]), "createElementNS", ref _mc1014[108], NS_1009, ((V)("filter")));
b_1012 = InvokeC(GV("document", ref _ic1005[712]), "createElementNS", ref _mc1014[109], NS_1009, ((V)("feGaussianBlur")));
W_1013 = InvokeC(GV("document", ref _ic1005[713]), "createElementNS", ref _mc1014[110], NS_1009, ((V)("g")));
InvokeC(f_1011, "setAttribute", ref _mc1014[111], ((V)("id")), ((V)(JsStrBuf.Begin().S("mbl").V(GetC(I_1001, "u", ref _ic1005[714])).End())));
InvokeC(f_1011, "setAttribute", ref _mc1014[112], ((V)("x")), ((V)("-40%")));
InvokeC(f_1011, "setAttribute", ref _mc1014[113], ((V)("y")), ((V)("-10%")));
InvokeC(f_1011, "setAttribute", ref _mc1014[114], ((V)("width")), ((V)("180%")));
InvokeC(f_1011, "setAttribute", ref _mc1014[115], ((V)("height")), ((V)("120%")));
InvokeC(b_1012, "setAttribute", ref _mc1014[116], ((V)("in")), ((V)("SourceGraphic")));
InvokeC(b_1012, "setAttribute", ref _mc1014[117], ((V)("stdDeviation")), ((V)("0 0")));
InvokeC(f_1011, "appendChild", ref _mc1014[118], b_1012);
InvokeC(df_1010, "appendChild", ref _mc1014[119], f_1011);
InvokeC(GetC(R_1004, "parentNode", ref _ic1005[715]), "insertBefore", ref _mc1014[120], W_1013, R_1004);
InvokeC(W_1013, "appendChild", ref _mc1014[121], R_1004);
SetC(I_1001, "mbW", W_1013, ref _ic1005[716]);
SetC(I_1001, "mbF", b_1012, ref _ic1005[717]);
}
if (!(Truthy(GetC(I_1001, "mbW", ref _ic1005[718])))) {
return ((V)(""));
}
if ((s_1003 <= 0.02)) {
if (Truthy(GetC(I_1001, "mbOn", ref _ic1005[719]))) {
InvokeC(GetC(I_1001, "mbW", ref _ic1005[720]), "removeAttribute", ref _mc1014[122], ((V)("filter")));
SetC(I_1001, "mbOn", (false ? V.True : V.False), ref _ic1005[721]);
}
return ((V)(""));
}
InvokeC(GetC(I_1001, "mbF", ref _ic1005[722]), "setAttribute", ref _mc1014[123], ((V)("stdDeviation")), ((V)(JsStrBuf.Begin().N(H423((s_1003 * 3.4))).S(" 0").End())));
if (!(Truthy(GetC(I_1001, "mbOn", ref _ic1005[723])))) {
InvokeC(GetC(I_1001, "mbW", ref _ic1005[725]), "setAttribute", ref _mc1014[124], ((V)("filter")), ((V)(JsStrBuf.Begin().S("url(#mbl").V(GetC(I_1001, "u", ref _ic1005[724])).S(")").End())));
SetC(I_1001, "mbOn", (true ? V.True : V.False), ref _ic1005[726]);
}
return ((V)(""));
return default;
}, 2, "whipFx", false);
render_70 = Fn((V _self1016, int _argc1017, V I_1023, V P_1024, V now_1025, V _a1022, V[] _rest1018) => {
MC[] _mc1343 = _mc;
IC[] _ic1110 = _ic;
V D_1026 = default;
V R_1027 = default;
V E_1028 = default;
V G_1029 = default;
double Hh_1030 = 0;
V HX_1031 = default;
V HY_1032 = default;
V HR_1033 = default;
V SR_1034 = default;
V HRY_1035 = default;
V SRY_1036 = default;
double KY_1037 = 0;
V NX_1038 = default;
V NY_1039 = default;
double yb_1040 = 0;
double yh_1041 = 0;
double ya_1042 = 0;
double cya_1043 = 0;
double sya_1044 = 0;
double ph_1045 = 0;
double cyb_1046 = 0;
double syb_1047 = 0;
double cyh_1048 = 0;
double syh_1049 = 0;
double cp_1050 = 0;
double sp_1051 = 0;
double bnd_1052 = 0;
double HN_1053 = 0;
V MS_1054 = default;
V MAx_1055 = default;
double MAy_1056 = 0;
double sq_1057 = 0;
double sy_1058 = 0;
double tr_1059 = 0;
double ct_1060 = 0;
double stt_1061 = 0;
V dn_1062 = default;
V glob_1063 = default;
V hs_1064 = default;
double hr_1065 = 0;
double chr_1066 = 0;
double shr_1067 = 0;
double hyo_1068 = 0;
V headT_1069 = default;
V sz_1070 = default;
V sph_1071 = default;
V sphZ_1072 = default;
V face_1073 = default;
V face0_1074 = default;
V wrapF_1075 = default;
V vis_1076 = default;
V zc_1077 = default;
double yw_1078 = 0;
double hY_1079 = 0;
double hw_1080 = 0;
double HP_1081 = 0;
V hugF_1082 = default;
V byw_1083 = default;
V bywZ_1084 = default;
V set_1085 = default;
double pf_1086 = 0;
V hF_1087 = default;
V skD_1088 = default;
double rd_1089 = 0;
double gr_1090 = 0;
V keys_1091 = default;
V LSK_1092 = default;
V MZ_1093 = default;
V NS0_1094 = default;
double sm_1095 = 0;
V decal_1096 = default;
V CK_1097 = default;
double ox_1098 = 0;
double oy_1099 = 0;
double ws_1100 = 0;
double h_1101 = 0;
double qz_1102 = 0;
double cr_1103 = 0;
double ty_1104 = 0;
double wk_1105 = 0;
V wFold_1106 = default;
double gl_1107 = 0;
V order_1108 = default;
V os_1109 = default;
if (_self1016.IsNullish) _self1016 = GlobalV;
D_1026 = GetC(I_1023, "D", ref _ic1110[727]);
R_1027 = GetC(I_1023, "RG", ref _ic1110[728]);
E_1028 = GetC(I_1023, "E", ref _ic1110[729]);
G_1029 = GetC(D_1026, "G", ref _ic1110[730]);
Hh_1030 = (ToNum(G_1029) - ToNum(GetC(D_1026, "top", ref _ic1110[731])));
{ V _t1111 = GetC(D_1026, "head", ref _ic1110[732]);
{ V _t1112 = ListOf(_t1111);
{ V _t1113 = GetIdx(_t1112, 0D);
HX_1031 = _t1113; }
{ V _t1114 = GetIdx(_t1112, 1D);
HY_1032 = _t1114; }
{ V _t1115 = GetIdx(_t1112, 2D);
HR_1033 = _t1115; }
} }
SR_1034 = Add(HR_1033, ((V)(0.5)));
HRY_1035 = (GetI(GetC(D_1026, "head", ref _ic1110[733]), 3) is var _t1116 && Truthy(_t1116) ? _t1116 : HR_1033);
SRY_1036 = Add(HRY_1035, ((V)(0.5)));
KY_1037 = (ToNum(SRY_1036) / ToNum(SR_1034));
{ V _t1117 = GetC(D_1026, "neck", ref _ic1110[734]);
{ V _t1118 = ListOf(_t1117);
{ V _t1119 = GetIdx(_t1118, 0D);
NX_1038 = _t1119; }
{ V _t1120 = GetIdx(_t1118, 1D);
NY_1039 = _t1120; }
} }
yb_1040 = (ToNum(Add(GetC(P_1024, "spin", ref _ic1110[735]), ((V)((ToNum(GetC(P_1024, "turn", ref _ic1110[736])) * 40D))))) * D2R_11);
yh_1041 = (yb_1040 + ((ToNum(Add((GetC(P_1024, "hyaw", ref _ic1110[737]) is var _t1121 && Truthy(_t1121) ? _t1121 : ((V)(0D))), (GetC(P_1024, "twist", ref _ic1110[738]) is var _t1122 && Truthy(_t1122) ? _t1122 : ((V)(0D))))) * 40D) * D2R_11));
ya_1042 = (yb_1040 + (((ToNum((GetC(P_1024, "twist", ref _ic1110[739]) is var _t1123 && Truthy(_t1123) ? _t1123 : ((V)(0D)))) * 24D) + (Truthy(GetC(D_1026, "hideBody", ref _ic1110[741])) ? (ToNum((GetC(P_1024, "hyaw", ref _ic1110[740]) is var _t1124 && Truthy(_t1124) ? _t1124 : ((V)(0D)))) * 40D) : 0D)) * D2R_11));
cya_1043 = FdLibm.Cos(ya_1042);
sya_1044 = FdLibm.Sin(ya_1042);
ph_1045 = ((ToNum(GetC(P_1024, "pitch", ref _ic1110[742])) * 22D) * D2R_11);
cyb_1046 = FdLibm.Cos(yb_1040);
syb_1047 = FdLibm.Sin(yb_1040);
cyh_1048 = FdLibm.Cos(yh_1041);
syh_1049 = FdLibm.Sin(yh_1041);
cp_1050 = FdLibm.Cos(ph_1045);
sp_1051 = FdLibm.Sin(ph_1045);
bnd_1052 = (H419(ToNum((GetC(P_1024, "bend", ref _ic1110[743]) is var _t1125 && Truthy(_t1125) ? _t1125 : ((V)(0D)))), (-32D), 32D) * D2R_11);
HN_1053 = Max(8D, ((ToNum(G_1029) - ToNum(GetI(GetC(D_1026, "neck", ref _ic1110[744]), 1))) + 2D));
MS_1054 = (Truthy((GetC(I_1023, "ms", ref _ic1110[746]) is var _t1126 && !Truthy(_t1126) ? _t1126 : (GtN(GetC(GetC(I_1023, "ms", ref _ic1110[747]), "s", ref _ic1110[748]), 0.004) ? V.True : V.False))) ? GetC(I_1023, "ms", ref _ic1110[745]) : V.Null);
MAx_1055 = Add(((V)(50D)), GetC(P_1024, "x", ref _ic1110[749]));
MAy_1056 = ((ToNum(G_1029) - ToNum(GetC(P_1024, "lift", ref _ic1110[750]))) - ((ToNum(G_1029) - ToNum(GetI(GetC(D_1026, "head", ref _ic1110[751]), 1))) * (1D - H419(ToNum(GetC(P_1024, "sq", ref _ic1110[752])), (-0.25), 0.45))));
sq_1057 = H419(ToNum(GetC(P_1024, "sq", ref _ic1110[753])), (-0.25), 0.45);
sy_1058 = (1D - sq_1057);
tr_1059 = (ToNum(GetC(P_1024, "tilt", ref _ic1110[754])) * D2R_11);
ct_1060 = FdLibm.Cos(tr_1059);
stt_1061 = FdLibm.Sin(tr_1059);
dn_1062 = (Truthy((GetC(I_1023, "dent", ref _ic1110[756]) is var _t1127 && !Truthy(_t1127) ? _t1127 : (GtN(GetC(GetC(I_1023, "dent", ref _ic1110[757]), "a", ref _ic1110[758]), 0.01) ? V.True : V.False))) ? GetC(I_1023, "dent", ref _ic1110[755]) : V.Null);
glob_1063 = FnTup((V _arrowThis1136, int _argc1128, V x_1134, V y_1135, V _a1132, V _a1133, V[] _rest1129) => {
IC[] _ic1148 = _ic;
double u_1137 = 0;
double kx_1138 = 0;
double X0_1139 = 0;
double h_1140 = 0;
double X_1141 = 0;
double Y_1142 = 0;
V gx_1143 = default;
double gy_1144 = 0;
if (Truthy(dn_1062)) {
double ddx_1145 = 0;
double ddy_1146 = 0;
double g_1147 = 0;
ddx_1145 = (ToNum(x_1134) - ToNum(GetC(dn_1062, "x", ref _ic1148[759])));
ddy_1146 = (ToNum(y_1135) - ToNum(GetC(dn_1062, "y", ref _ic1148[760])));
g_1147 = FdLibm.Exp(((-((ddx_1145 * ddx_1145) + (ddy_1146 * ddy_1146))) / (90D * ToNum((GetC(dn_1062, "w", ref _ic1148[761]) is var _t1149 && Truthy(_t1149) ? _t1149 : ((V)(1D)))))));
if ((g_1147 > 0.01)) {
double vx_1150 = 0;
double vy_1151 = 0;
V L_1152 = default;
vx_1150 = (50D - ToNum(GetC(dn_1062, "x", ref _ic1148[762])));
vy_1151 = (60D - ToNum(GetC(dn_1062, "y", ref _ic1148[763])));
L_1152 = (((V)(Hypot(vx_1150, vy_1151))) is var _t1153 && Truthy(_t1153) ? _t1153 : ((V)(1D)));
x_1134 = Add(x_1134, ((V)(((((vx_1150 / ToNum(L_1152)) * ToNum(GetC(dn_1062, "a", ref _ic1148[764]))) * 4.5) * g_1147))));
y_1135 = Add(y_1135, ((V)(((((vy_1151 / ToNum(L_1152)) * ToNum(GetC(dn_1062, "a", ref _ic1148[765]))) * 4.5) * g_1147))));
}
}
u_1137 = H419(((ToNum(G_1029) - ToNum(y_1135)) / Hh_1030), 0D, 1D);
kx_1138 = (1D + (sq_1057 * (0.45 + (((0.6 * 4D) * u_1137) * (1D - u_1137)))));
X0_1139 = (((ToNum(x_1134) - 50D) * kx_1138) + (ToNum(GetC(P_1024, "lean", ref _ic1148[766])) * Pow(u_1137, 1.5)));
h_1140 = ((ToNum(G_1029) - ToNum(y_1135)) * sy_1058);
X_1141 = X0_1139;
Y_1142 = (-h_1140);
if (NumTruthy(bnd_1052)) {
double hn_1154 = 0;
double c_1155 = 0;
hn_1154 = (HN_1053 * sy_1058);
c_1155 = (bnd_1052 / hn_1154);
if ((h_1140 <= hn_1154)) {
double a_1156 = 0;
a_1156 = (c_1155 * h_1140);
X_1141 = (((1D - FdLibm.Cos(a_1156)) / c_1155) + (X0_1139 * FdLibm.Cos(a_1156)));
Y_1142 = (-((FdLibm.Sin(a_1156) / c_1155) - (X0_1139 * FdLibm.Sin(a_1156))));
} else {
double dh_1157 = 0;
double cb_1158 = 0;
double sb_1159 = 0;
dh_1157 = (h_1140 - hn_1154);
cb_1158 = FdLibm.Cos(bnd_1052);
sb_1159 = FdLibm.Sin(bnd_1052);
X_1141 = ((((1D - cb_1158) / c_1155) + (X0_1139 * cb_1158)) + (dh_1157 * sb_1159));
Y_1142 = (-(((sb_1159 / c_1155) - (X0_1139 * sb_1159)) + (dh_1157 * cb_1158)));
}
}
gx_1143 = Add(((V)(((50D + (X_1141 * ct_1060)) - (Y_1142 * stt_1061)))), GetC(P_1024, "x", ref _ic1148[767]));
gy_1144 = (ToNum(Add(Add(G_1029, ((V)((X_1141 * stt_1061)))), ((V)((Y_1142 * ct_1060))))) - ToNum(GetC(P_1024, "lift", ref _ic1148[768])));
if (Truthy(MS_1054)) {
double w_1160 = 0;
double k_1161 = 0;
double dx_1162 = 0;
double dy_1163 = 0;
double al_1164 = 0;
double pe_1165 = 0;
w_1160 = H417((u_1137 * 1.5));
k_1161 = (1D + (ToNum(GetC(MS_1054, "s", ref _ic1148[769])) * w_1160));
dx_1162 = (ToNum(gx_1143) - ToNum(MAx_1055));
dy_1163 = (gy_1144 - MAy_1056);
al_1164 = (((dx_1162 * ToNum(GetC(MS_1054, "c", ref _ic1148[770]))) + (dy_1163 * ToNum(GetC(MS_1054, "n", ref _ic1148[771])))) * k_1161);
pe_1165 = ((((-dx_1162) * ToNum(GetC(MS_1054, "n", ref _ic1148[772]))) + (dy_1163 * ToNum(GetC(MS_1054, "c", ref _ic1148[773])))) / k_1161);
gx_1143 = ((V)((ToNum(Add(MAx_1055, ((V)((al_1164 * ToNum(GetC(MS_1054, "c", ref _ic1148[774]))))))) - (pe_1165 * ToNum(GetC(MS_1054, "n", ref _ic1148[775]))))));
gy_1144 = ((MAy_1056 + (al_1164 * ToNum(GetC(MS_1054, "n", ref _ic1148[776])))) + (pe_1165 * ToNum(GetC(MS_1054, "c", ref _ic1148[777]))));
}
return new Tup(gx_1143, ((V)(gy_1144)));
return default;
}, 2, "", true);
hs_1064 = GetC(I_1023, "hs", ref _ic1110[778]);
hr_1065 = (ToNum(GetC(P_1024, "htilt", ref _ic1110[779])) * D2R_11);
chr_1066 = FdLibm.Cos(hr_1065);
shr_1067 = FdLibm.Sin(hr_1065);
hyo_1068 = ((-ToNum(GetC(P_1024, "pitch", ref _ic1110[780]))) * 1.1);
headT_1069 = FnTup((V _arrowThis1174, int _argc1166, V x_1172, V y_1173, V _a1170, V _a1171, V[] _rest1167) => {
double dx_1175 = 0;
double dy_1176 = 0;
x_1172 = ((V)((50D + ((ToNum(x_1172) - 50D) * (1D + (ToNum(hs_1064) * 0.6))))));
y_1173 = ((V)(((ToNum(NY_1039) - ((ToNum(NY_1039) - ToNum(y_1173)) * (1D - ToNum(hs_1064)))) + hyo_1068)));
dx_1175 = (ToNum(x_1172) - ToNum(NX_1038));
dy_1176 = (ToNum(y_1173) - ToNum(NY_1039));
return CallT(glob_1063, V.Undef, ((V)((ToNum(Add(NX_1038, ((V)((dx_1175 * chr_1066))))) - (dy_1176 * shr_1067)))), Add(Add(NY_1039, ((V)((dx_1175 * shr_1067)))), ((V)((dy_1176 * chr_1066)))));
return default;
}, 2, "", true);
sz_1070 = Fn((V _arrowThis1186, int _argc1177, V dx_1183, V dy_1184, V zm_1185, V _a1182, V[] _rest1178) => {
double q_1187 = 0;
double z_1188 = 0;
if (string.Equals(Typeof(zm_1185), "number")) {
return zm_1185;
}
q_1187 = ((1D - ((ToNum(dx_1183) / ToNum(SR_1034)) * (ToNum(dx_1183) / ToNum(SR_1034)))) - ((ToNum(dy_1184) / ToNum(SRY_1036)) * (ToNum(dy_1184) / ToNum(SRY_1036))));
z_1188 = ((q_1187 > 0D) ? (ToNum(SR_1034) * System.Math.Sqrt(q_1187)) : 0D);
return ((V)((SEqS(zm_1185, "b") ? (-z_1188) : z_1188)));
return default;
}, 3, "", true);
sph_1071 = FnTup((V _arrowThis1198, int _argc1189, V x_1195, V y_1196, V zm_1197, V _a1194, V[] _rest1190) => {
double dx_1199 = 0;
double dy_1200 = 0;
V z_1201 = default;
double x1_1202 = 0;
double z1_1203 = 0;
double X_1204 = 0;
double Y_1205 = 0;
dx_1199 = (ToNum(x_1195) - ToNum(HX_1031));
dy_1200 = (ToNum(y_1196) - ToNum(HY_1032));
z_1201 = Call(sz_1070, V.Undef, ((V)(dx_1199)), ((V)(dy_1200)), zm_1197);
x1_1202 = ((dx_1199 * cyh_1048) + (ToNum(z_1201) * syh_1049));
z1_1203 = (((-dx_1199) * syh_1049) + (ToNum(z_1201) * cyh_1048));
X_1204 = x1_1202;
Y_1205 = ((dy_1200 * cp_1050) - ((z1_1203 * sp_1051) * KY_1037));
if ((SEq(zm_1197, V.Undef) && ((((dy_1200 * sp_1051) / KY_1037) + (z1_1203 * cp_1050)) < 0D))) {
V nr_1206 = default;
nr_1206 = (((V)(Hypot((X_1204 / ToNum(SR_1034)), (Y_1205 / ToNum(SRY_1036))))) is var _t1207 && Truthy(_t1207) ? _t1207 : ((V)(1D)));
X_1204 = (X_1204 / ToNum(nr_1206));
Y_1205 = (Y_1205 / ToNum(nr_1206));
}
return CallT(headT_1069, V.Undef, Add(HX_1031, ((V)(X_1204))), Add(HY_1032, ((V)(Y_1205))));
return default;
}, 3, "", true);
sphZ_1072 = Fn((V _arrowThis1217, int _argc1208, V x_1214, V y_1215, V zm_1216, V _a1213, V[] _rest1209) => {
double dx_1218 = 0;
double dy_1219 = 0;
V z_1220 = default;
double z1_1221 = 0;
dx_1218 = (ToNum(x_1214) - ToNum(HX_1031));
dy_1219 = (ToNum(y_1215) - ToNum(HY_1032));
z_1220 = Call(sz_1070, V.Undef, ((V)(dx_1218)), ((V)(dy_1219)), zm_1216);
z1_1221 = (((-dx_1218) * syh_1049) + (ToNum(z_1220) * cyh_1048));
return ((V)((((dy_1219 * sp_1051) / KY_1037) + (z1_1221 * cp_1050))));
return default;
}, 3, "", true);
face_1073 = FnTup((V _arrowThis1230, int _argc1222, V x_1228, V y_1229, V _a1226, V _a1227, V[] _rest1223) => {
return CallT(sph_1071, V.Undef, x_1228, y_1229);
}, 2, "", true);
face0_1074 = face_1073;
wrapF_1075 = FnTup((V _arrowThis1239, int _argc1231, V x_1237, V y_1238, V _a1235, V _a1236, V[] _rest1232) => {
double dx_1240 = 0;
double dy_1241 = 0;
double q_1242 = 0;
double w_1243 = 0;
Tup a_1244 = default;
Tup b_1245 = default;
dx_1240 = (ToNum(x_1237) - ToNum(HX_1031));
dy_1241 = (ToNum(y_1238) - ToNum(HY_1032));
q_1242 = ((1D - ((dx_1240 / ToNum(SR_1034)) * (dx_1240 / ToNum(SR_1034)))) - ((dy_1241 / ToNum(SRY_1036)) * (dy_1241 / ToNum(SRY_1036))));
w_1243 = H417(((q_1242 - 0.04) / 0.32));
if ((w_1243 >= 1D)) {
return CallT(sph_1071, V.Undef, x_1237, y_1238);
}
a_1244 = CallT(sph_1071, V.Undef, x_1237, y_1238);
b_1245 = CallT(headT_1069, V.Undef, x_1237, y_1238);
return new Tup(Add(b_1245.Get(0), ((V)(((ToNum(a_1244.Get(0)) - ToNum(b_1245.Get(0))) * w_1243)))), Add(b_1245.Get(1), ((V)(((ToNum(a_1244.Get(1)) - ToNum(b_1245.Get(1))) * w_1243)))));
return default;
}, 2, "", true);
vis_1076 = Fn((V _arrowThis1253, int _argc1246, V z_1252, V _a1249, V _a1250, V _a1251, V[] _rest1247) => {
return ((V)(H417(((ToNum(z_1252) - 1.5) / 6D))));
}, 1, "", true);
zc_1077 = Fn((V _arrowThis1263, int _argc1254, V x_1260, V y_1261, V zm_1262, V _a1259, V[] _rest1255) => {
return ((V)(H1264(ToNum(Call(sphZ_1072, V.Undef, x_1260, y_1261, zm_1262)))));
}, 3, "", true);
yw_1078 = (((((yh_1041 / D2R_11) % 360D) + 540D) % 360D) - 180D);
hY_1079 = (H419(yw_1078, (-85D), 85D) * D2R_11);
hw_1080 = (1D - H417(((System.Math.Abs(yw_1078) - 45D) / 40D)));
HP_1081 = (System.Math.PI / 2D);
hugF_1082 = FnTup((V _arrowThis1273, int _argc1265, V x_1271, V y_1272, V _a1269, V _a1270, V[] _rest1266) => {
double dx_1274 = 0;
double dy_1275 = 0;
V z_1276 = default;
double r_1277 = 0;
double th_1278 = 0;
double t2_1279 = 0;
double z1_1280 = 0;
V b_1281 = default;
Tup a_1282 = default;
dx_1274 = (ToNum(x_1271) - ToNum(HX_1031));
dy_1275 = (ToNum(y_1272) - ToNum(HY_1032));
z_1276 = Call(sz_1070, V.Undef, ((V)(dx_1274)), ((V)(dy_1275)));
r_1277 = Hypot(dx_1274, ToNum(z_1276));
th_1278 = FdLibm.Atan2(dx_1274, ToNum(z_1276));
t2_1279 = ((th_1278 < 0D) ? ((-HP_1081) + (((th_1278 + HP_1081) * (HP_1081 + hY_1079)) / HP_1081)) : (hY_1079 + ((th_1278 * (HP_1081 - hY_1079)) / HP_1081)));
z1_1280 = (r_1277 * FdLibm.Cos(t2_1279));
b_1281 = Call(headT_1069, V.Undef, Add(HX_1031, ((V)((r_1277 * FdLibm.Sin(t2_1279))))), ((V)((ToNum(Add(HY_1032, ((V)((dy_1275 * cp_1050))))) - ((z1_1280 * sp_1051) * KY_1037)))));
if ((hw_1080 >= 1D)) {
return Tup.Of(b_1281);
}
a_1282 = CallT(wrapF_1075, V.Undef, x_1271, y_1272);
return new Tup(Add(a_1282.Get(0), ((V)(((ToNum(GetI(b_1281, 0)) - ToNum(a_1282.Get(0))) * hw_1080)))), Add(a_1282.Get(1), ((V)(((ToNum(GetI(b_1281, 1)) - ToNum(a_1282.Get(1))) * hw_1080)))));
return default;
}, 2, "", true);
byw_1083 = FnTup((V _arrowThis1292, int _argc1283, V x_1289, V y_1290, V z_1291, V _a1288, V[] _rest1284) => {
return CallT(glob_1063, V.Undef, ((V)(((50D + ((ToNum(x_1289) - 50D) * cyb_1046)) + (ToNum(z_1291) * syb_1047)))), y_1290);
}, 3, "", true);
bywZ_1084 = Fn((V _arrowThis1301, int _argc1293, V x_1299, V z_1300, V _a1297, V _a1298, V[] _rest1294) => {
return ((V)((((-(ToNum(x_1299) - 50D)) * syb_1047) + (ToNum(z_1300) * cyb_1046))));
}, 2, "", true);
set_1085 = Fn((V _arrowThis1311, int _argc1302, V e_1308, V a_1309, V v_1310, V _a1307, V[] _rest1303) => {
MC[] _mc1312 = _mc;
return InvokeC(e_1308, "setAttribute", ref _mc1312[125], a_1309, v_1310);
}, 3, "", true);
if (Truthy(GetC(D_1026, "body3", ref _ic1110[781]))) {
V B3_1313 = default;
V bx_1314 = default;
V by_1315 = default;
V bz_1316 = default;
V brx_1317 = default;
V bry_1318 = default;
V brz_1319 = default;
double t3_1320 = 0;
double c3_1321 = 0;
double s3_1322 = 0;
B3_1313 = GetC(D_1026, "body3", ref _ic1110[782]);
{ V _t1323 = GetC(B3_1313, "c", ref _ic1110[783]);
{ V _t1324 = ListOf(_t1323);
{ V _t1325 = GetIdx(_t1324, 0D);
bx_1314 = _t1325; }
{ V _t1326 = GetIdx(_t1324, 1D);
by_1315 = _t1326; }
{ V _t1327 = GetIdx(_t1324, 2D);
bz_1316 = _t1327; }
} }
{ V _t1328 = GetC(B3_1313, "r", ref _ic1110[784]);
{ V _t1329 = ListOf(_t1328);
{ V _t1330 = GetIdx(_t1329, 0D);
brx_1317 = _t1330; }
{ V _t1331 = GetIdx(_t1329, 1D);
bry_1318 = _t1331; }
{ V _t1332 = GetIdx(_t1329, 2D);
brz_1319 = _t1332; }
} }
t3_1320 = (ToNum((GetC(B3_1313, "tilt", ref _ic1110[785]) is var _t1333 && Truthy(_t1333) ? _t1333 : ((V)(0D)))) * D2R_11);
c3_1321 = FdLibm.Cos(t3_1320);
s3_1322 = FdLibm.Sin(t3_1320);
Call(set_1085, V.Undef, GetC(E_1028, "body", ref _ic1110[786]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + ((ToNum(bx_1314) - 50D) * cyb_1046)) + (ToNum(bz_1316) * syb_1047)))), by_1315, Arr(Arr(((V)((ToNum(brx_1317) * cyb_1046))), ((V)(0D))), Arr(((V)(((ToNum(bry_1318) * s3_1322) * syb_1047))), ((V)((ToNum(bry_1318) * c3_1321)))), Arr(((V)(((ToNum(brz_1319) * c3_1321) * syb_1047))), ((V)(((-ToNum(brz_1319)) * s3_1322)))))), glob_1063));
} else {
if (Truthy(GetC(I_1023, "furB", ref _ic1110[787]))) {
Call(set_1085, V.Undef, GetC(E_1028, "body", ref _ic1110[788]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(furPts_31, V.Undef, GetC(I_1023, "furB", ref _ic1110[789]), ((V)(yb_1040))), "map", ref _mc1343[126], Fn((V _arrowThis1341, int _argc1334, V p_1340, V _a1337, V _a1338, V _a1339, V[] _rest1335) => {
Tup q_1342 = default;
q_1342 = CallT(glob_1063, V.Undef, GetI(p_1340, 0), GetI(p_1340, 1));
return ((V)(JsStrBuf.Begin().N(H423(ToNum(q_1342.Get(0)))).S(" ").N(H423(ToNum(q_1342.Get(1)))).End()));
return default;
}, 1, "", true)), "join", ref _mc1343[127], ((V)("L")))).S("Z").End())));
} else {
Call(set_1085, V.Undef, GetC(E_1028, "body", ref _ic1110[790]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1027, "body", ref _ic1110[791]), glob_1063));
}
}
if (Truthy(GetC(E_1028, "lumps", ref _ic1110[792]))) {
double dB_1344 = 0;
dB_1344 = (ToNum((Truthy(GetC(D_1026, "body3", ref _ic1110[795])) ? GetI(GetC(GetC(D_1026, "body3", ref _ic1110[793]), "c", ref _ic1110[794]), 2) : ((V)(0D)))) * cyb_1046);
InvokeC(GetC(D_1026, "lumps", ref _ic1110[805]), "forEach", ref _mc1343[129], Fn((V _arrowThis1353, int _argc1345, V L_1351, V i_1352, V _a1349, V _a1350, V[] _rest1346) => {
MC[] _mc1373 = _mc;
IC[] _ic1363 = _ic;
V lx_1354 = default;
V ly_1355 = default;
V lz_1356 = default;
V lrx_1357 = default;
V lry_1358 = default;
V lrz_1359 = default;
V el_1360 = default;
V fr_1361 = default;
{ V _t1362 = GetC(L_1351, "c", ref _ic1363[796]);
{ V _t1364 = ListOf(_t1362);
{ V _t1365 = GetIdx(_t1364, 0D);
lx_1354 = _t1365; }
{ V _t1366 = GetIdx(_t1364, 1D);
ly_1355 = _t1366; }
{ V _t1367 = GetIdx(_t1364, 2D);
lz_1356 = _t1367; }
} }
{ V _t1368 = GetC(L_1351, "r", ref _ic1363[797]);
{ V _t1369 = ListOf(_t1368);
{ V _t1370 = GetIdx(_t1369, 0D);
lrx_1357 = _t1370; }
{ V _t1371 = GetIdx(_t1369, 1D);
lry_1358 = _t1371; }
{ V _t1372 = GetIdx(_t1369, 2D);
lrz_1359 = _t1372; }
} }
el_1360 = GetK(GetC(E_1028, "lumps", ref _ic1363[798]), i_1352);
fr_1361 = (((((-(ToNum(lx_1354) - 50D)) * syb_1047) + (ToNum(lz_1356) * cyb_1046)) > dB_1344) ? V.True : V.False);
Call(set_1085, V.Undef, el_1360, ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + ((ToNum(lx_1354) - 50D) * cyb_1046)) + (ToNum(lz_1356) * syb_1047)))), ly_1355, Arr(Arr(((V)((ToNum(lrx_1357) * cyb_1046))), ((V)(0D))), Arr(((V)(0D)), lry_1358), Arr(((V)((ToNum(lrz_1359) * syb_1047))), ((V)(0D))))), glob_1063));
if (!SEq(fr_1361, GetC(el_1360, "__fr", ref _ic1363[799]))) {
SetC(el_1360, "__fr", fr_1361, ref _ic1363[800]);
InvokeC(GetC(el_1360, "parentNode", ref _ic1363[804]), "insertBefore", ref _mc1373[128], el_1360, (Truthy(fr_1361) ? GetC(GetC(E_1028, "body", ref _ic1363[801]), "nextSibling", ref _ic1363[802]) : GetC(E_1028, "body", ref _ic1363[803])));
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(E_1028, "neck3", ref _ic1110[806]))) {
V N3_1374 = default;
V nx_1375 = default;
V ny_1376 = default;
V nz_1377 = default;
V nrx_1378 = default;
V nry_1379 = default;
V nrz_1380 = default;
N3_1374 = GetC(D_1026, "neck3", ref _ic1110[807]);
{ V _t1381 = GetC(N3_1374, "c", ref _ic1110[808]);
{ V _t1382 = ListOf(_t1381);
{ V _t1383 = GetIdx(_t1382, 0D);
nx_1375 = _t1383; }
{ V _t1384 = GetIdx(_t1382, 1D);
ny_1376 = _t1384; }
{ V _t1385 = GetIdx(_t1382, 2D);
nz_1377 = _t1385; }
} }
{ V _t1386 = GetC(N3_1374, "r", ref _ic1110[809]);
{ V _t1387 = ListOf(_t1386);
{ V _t1388 = GetIdx(_t1387, 0D);
nrx_1378 = _t1388; }
{ V _t1389 = GetIdx(_t1387, 1D);
nry_1379 = _t1389; }
{ V _t1390 = GetIdx(_t1387, 2D);
nrz_1380 = _t1390; }
} }
Call(set_1085, V.Undef, GetC(E_1028, "neck3", ref _ic1110[810]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + ((ToNum(nx_1375) - 50D) * cyb_1046)) + (ToNum(nz_1377) * syb_1047)))), ny_1376, Arr(Arr(((V)((ToNum(nrx_1378) * cyb_1046))), ((V)(0D))), Arr(((V)(0D)), nry_1379), Arr(((V)((ToNum(nrz_1380) * syb_1047))), ((V)(0D))))), glob_1063));
}
pf_1086 = H419(ToNum(GetC(P_1024, "puff", ref _ic1110[811])), (-0.5), 1.2);
hF_1087 = (NumTruthy(pf_1086) ? FnTup((V _arrowThis1399, int _argc1391, V x_1397, V y_1398, V _a1395, V _a1396, V[] _rest1392) => {
double dy_1400 = 0;
double g_1401 = 0;
dy_1400 = (ToNum(y_1398) - 58D);
g_1401 = FdLibm.Exp((((-dy_1400) * dy_1400) / 80D));
return CallT(headT_1069, V.Undef, Add(x_1397, ((V)((((((LtN(x_1397, 50D) ? (-1D) : 1D) * pf_1086) * 3.2) * g_1401) * H419((System.Math.Abs((ToNum(x_1397) - 50D)) / 20D), 0D, 1D))))), y_1398);
return default;
}, 2, "", true) : headT_1069);
skD_1088 = (Truthy(GetC(I_1023, "furH", ref _ic1110[814])) ? ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(furPts_31, V.Undef, GetC(I_1023, "furH", ref _ic1110[812]), ((V)(yh_1041))), "map", ref _mc1343[130], Fn((V _arrowThis1409, int _argc1402, V p_1408, V _a1405, V _a1406, V _a1407, V[] _rest1403) => {
Tup q_1410 = default;
q_1410 = CallT(hF_1087, V.Undef, GetI(p_1408, 0), GetI(p_1408, 1));
return ((V)(JsStrBuf.Begin().N(H423(ToNum(q_1410.Get(0)))).S(" ").N(H423(ToNum(q_1410.Get(1)))).End()));
return default;
}, 1, "", true)), "join", ref _mc1343[131], ((V)("L")))).S("Z").End())) : Call(toD_32, V.Undef, GetC(R_1027, "skull", ref _ic1110[813]), hF_1087));
Call(set_1085, V.Undef, GetC(E_1028, "skull", ref _ic1110[815]), ((V)("d")), skD_1088);
Call(set_1085, V.Undef, GetC(E_1028, "clip", ref _ic1110[816]), ((V)("d")), skD_1088);
rd_1089 = H419(ToNum(GetC(P_1024, "red", ref _ic1110[817])), 0D, 1D);
gr_1090 = H419(ToNum(GetC(P_1024, "green", ref _ic1110[818])), 0D, 1D);
Call(set_1085, V.Undef, GetC(E_1028, "tintR", ref _ic1110[819]), ((V)("d")), skD_1088);
Call(set_1085, V.Undef, GetC(E_1028, "tintR", ref _ic1110[820]), ((V)("opacity")), ((V)(H423((rd_1089 * 0.34)))));
Call(set_1085, V.Undef, GetC(E_1028, "tintG", ref _ic1110[821]), ((V)("d")), skD_1088);
Call(set_1085, V.Undef, GetC(E_1028, "tintG", ref _ic1110[822]), ((V)("opacity")), ((V)(H423((gr_1090 * 0.26)))));
if ((gr_1090 > 0.01)) {
Call(set_1085, V.Undef, GetC(E_1028, "bodyG", ref _ic1110[823]), ((V)("d")), InvokeC(GetC(E_1028, "body", ref _ic1110[824]), "getAttribute", ref _mc1343[132], ((V)("d"))));
}
Call(set_1085, V.Undef, GetC(E_1028, "bodyG", ref _ic1110[825]), ((V)("opacity")), ((V)(H423((gr_1090 * 0.26)))));
keys_1091 = Lit(ref _sh[17], _ln[17], ((V)(0D)), ((V)(1D)), ((V)(1.5)), (!GetC(I_1023, "propZ", ref _ic1110[827]).IsNullish ? GetC(I_1023, "propZ", ref _ic1110[826]) : ((V)(5D))));
SetC(I_1023, "W", NewObj(0).V, ref _ic1110[828]);
LSK_1092 = (!GetC(D_1026, "sideK", ref _ic1110[830]).IsNullish ? GetC(D_1026, "sideK", ref _ic1110[829]) : ((V)(0.3)));
InvokeC(GetC(R_1027, "feet", ref _ic1110[884]), "forEach", ref _mc1343[135], Fn((V _arrowThis1419, int _argc1411, V f_1417, V i_1418, V _a1415, V _a1416, V[] _rest1412) => {
MC[] _mc1476 = _mc;
IC[] _ic1429 = _ic;
double st_1420 = 0;
double cy_1421 = 0;
V z_1422 = default;
double X_1423 = 0;
double fsd_1424 = 0;
V FS0_1425 = default;
Tup FS_1426 = default;
V fd_1427 = default;
V zp_1428 = default;
st_1420 = H419(ToNum((((V)(ToNum(GetC(P_1024, "sit", ref _ic1429[831])))) is var _t1430 && Truthy(_t1430) ? _t1430 : ((V)(0D)))), 0D, 1D);
cy_1421 = ((ToNum(GetC(f_1417, "y", ref _ic1429[832])) - ToNum((Truthy(i_1418) ? GetC(P_1024, "footR", ref _ic1429[833]) : GetC(P_1024, "footL", ref _ic1429[834])))) + (st_1420 * 4.6));
z_1422 = Add((!GetC(D_1026, "footZ", ref _ic1429[836]).IsNullish ? GetC(D_1026, "footZ", ref _ic1429[835]) : ((V)(8D))), ((V)((st_1420 * 7D))));
X_1423 = ((50D + (((ToNum(GetC(f_1417, "x", ref _ic1429[837])) - 50D) * (1D + (st_1420 * 0.3))) * cyb_1046)) + ((ToNum(z_1422) - (ToNum((!GetC(D_1026, "footZ", ref _ic1429[839]).IsNullish ? GetC(D_1026, "footZ", ref _ic1429[838]) : ((V)(8D)))) * (1D - ToNum(LSK_1092)))) * syb_1047));
fsd_1424 = (LtN(GetC(f_1417, "x", ref _ic1429[840]), 50D) ? 1D : (-1D));
if (Truthy(GetC(D_1026, "web", ref _ic1429[841]))) {
V W_1431 = default;
V kk_1432 = default;
double ao_1433 = 0;
double co_1434 = 0;
double so_1435 = 0;
double bx0_1436 = 0;
double d0_1437 = 0;
V mp_1438 = default;
V fd_1439 = default;
W_1431 = GetC(D_1026, "web", ref _ic1429[842]);
kk_1432 = (GetC(W_1431, "k", ref _ic1429[843]) is var _t1440 && Truthy(_t1440) ? _t1440 : ((V)(0.32)));
ao_1433 = ((ToNum((GetC(W_1431, "out", ref _ic1429[844]) is var _t1441 && Truthy(_t1441) ? _t1441 : ((V)(0D)))) * D2R_11) * (LtN(GetC(f_1417, "x", ref _ic1429[845]), 50D) ? (-1D) : 1D));
co_1434 = FdLibm.Cos(ao_1433);
so_1435 = FdLibm.Sin(ao_1433);
bx0_1436 = (50D + ((ToNum(GetC(f_1417, "x", ref _ic1429[846])) - 50D) * (1D + (st_1420 * 0.3))));
d0_1437 = (((-(bx0_1436 - 50D)) * syb_1047) + (ToNum(z_1422) * cyb_1046));
mp_1438 = FnTup((V _arrowThis1450, int _argc1442, V u_1448, V v_1449, V _a1446, V _a1447, V[] _rest1443) => {
double wx_1451 = 0;
double wz_1452 = 0;
wx_1451 = ((bx0_1436 + (ToNum(u_1448) * co_1434)) + (ToNum(v_1449) * so_1435));
wz_1452 = ((ToNum(z_1422) - (ToNum(u_1448) * so_1435)) + (ToNum(v_1449) * co_1434));
return CallT(glob_1063, V.Undef, ((V)(((50D + ((wx_1451 - 50D) * cyb_1046)) + (wz_1452 * syb_1047)))), ((V)((cy_1421 + (ToNum(kk_1432) * ((((-(wx_1451 - 50D)) * syb_1047) + (wz_1452 * cyb_1046)) - d0_1437))))));
return default;
}, 2, "", true);
fd_1439 = Call(toD_32, V.Undef, GetC(R_1027, "web", ref _ic1429[847]), mp_1438);
Call(set_1085, V.Undef, GetC(GetK(GetC(E_1028, "feet", ref _ic1429[848]), i_1418), "f", ref _ic1429[849]), ((V)("d")), fd_1439);
Call(set_1085, V.Undef, GetC(GetK(GetC(E_1028, "feet", ref _ic1429[850]), i_1418), "clip", ref _ic1429[851]), ((V)("d")), fd_1439);
Call(set_1085, V.Undef, GetC(GetK(GetC(E_1028, "feet", ref _ic1429[852]), i_1418), "p", ref _ic1429[853]), ((V)("d")), (Truthy(GetC(R_1027, "webT", ref _ic1429[855])) ? Call(toD_32, V.Undef, GetC(R_1027, "webT", ref _ic1429[854]), mp_1438) : ((V)(""))));
if (Truthy(GetC(GetK(GetC(E_1028, "feet", ref _ic1429[856]), i_1418), "leg", ref _ic1429[857]))) {
V L_1453 = default;
Tup h0_1454 = default;
Tup top_1455 = default;
L_1453 = GetC(W_1431, "leg", ref _ic1429[858]);
h0_1454 = CallT(mp_1438, V.Undef, ((V)(0D)), ((V)(0.6)));
top_1455 = CallT(glob_1063, V.Undef, ((V)(X_1423)), ((V)(Min((cy_1421 - 1D), ToNum(Add(GetC(L_1453, "top", ref _ic1429[859]), ((V)(((cy_1421 - ToNum(GetC(f_1417, "y", ref _ic1429[860]))) * 0.4)))))))));
Call(set_1085, V.Undef, GetC(GetK(GetC(E_1028, "feet", ref _ic1429[861]), i_1418), "leg", ref _ic1429[862]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H423(ToNum(h0_1454.Get(0)))).S(" ").N(H423(ToNum(h0_1454.Get(1)))).S(" L").N(H423(ToNum(top_1455.Get(0)))).S(" ").N(H423(ToNum(top_1455.Get(1)))).End())));
Call(set_1085, V.Undef, GetC(GetK(GetC(E_1028, "feet", ref _ic1429[863]), i_1418), "leg", ref _ic1429[864]), ((V)("stroke-width")), ((V)(H423((ToNum((GetC(L_1453, "w", ref _ic1429[865]) is var _t1456 && Truthy(_t1456) ? _t1456 : ((V)(3D)))) * System.Math.Sqrt(sy_1058))))));
}
SetK(keys_1091, ((V)((Truthy(i_1418) ? "footR" : "footL"))), Add(((V)(d0_1437)), (!GetC(D_1026, "footK", ref _ic1429[867]).IsNullish ? GetC(D_1026, "footK", ref _ic1429[866]) : ((V)((-10D))))));
SetK(GetC(I_1023, "W", ref _ic1429[868]), ((V)((Truthy(i_1418) ? "footR" : "footL"))), Call(glob_1063, V.Undef, ((V)(X_1423)), ((V)(cy_1421))));
return default;
}
FS0_1425 = (GetC(D_1026, "footS", ref _ic1429[869]) is var _t1457 && Truthy(_t1457) ? _t1457 : Arr(((V)(9D)), ((V)(5.5)), ((V)(8D))));
FS_1426 = new Tup(((V)((ToNum(GetI(FS0_1425, 0)) * (1D + (st_1420 * 0.06))))), ((V)((ToNum(GetI(FS0_1425, 1)) * (1D + (st_1420 * 0.75))))), GetI(FS0_1425, 2));
fd_1427 = Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(X_1423)), ((V)(cy_1421)), Arr(Arr(((V)((ToNum(FS_1426.Get(0)) * cyb_1046))), ((V)(0D))), Arr(((V)(((((fsd_1424 * st_1420) * ToNum(FS_1426.Get(1))) * 0.28) * cyb_1046))), FS_1426.Get(1)), Arr(((V)((ToNum(FS_1426.Get(2)) * syb_1047))), ((V)(0D))))), glob_1063);
Call(set_1085, V.Undef, GetC(GetK(GetC(E_1028, "feet", ref _ic1429[870]), i_1418), "f", ref _ic1429[871]), ((V)("d")), fd_1427);
Call(set_1085, V.Undef, GetC(GetK(GetC(E_1028, "feet", ref _ic1429[872]), i_1418), "clip", ref _ic1429[873]), ((V)("d")), fd_1427);
zp_1428 = Add(z_1422, ((V)(7.5)));
Call(set_1085, V.Undef, GetC(GetK(GetC(E_1028, "feet", ref _ic1429[874]), i_1418), "p", ref _ic1429[875]), ((V)("d")), InvokeC(InvokeC((GetC(D_1026, "pads", ref _ic1429[877]) is var _t1475 && Truthy(_t1475) ? _t1475 : Arr(Arr(((V)(0D)), ((V)(1D)), ((V)(5D)), ((V)(2.8))))), "map", ref _mc1476[133], Fn((V _arrowThis1473, int _argc1458, V _a1460, V _a1461, V _a1462, V _a1463, V[] _rest1459) => {
IC[] _ic1474 = _ic;
V dx_1466 = default;
V dy_1468 = default;
V rx_1470 = default;
V ry_1472 = default;
{ V _t1464 = ListOf(_a1460);
{ V _t1465 = GetIdx(_t1464, 0D);
dx_1466 = _t1465; }
{ V _t1467 = GetIdx(_t1464, 1D);
dy_1468 = _t1467; }
{ V _t1469 = GetIdx(_t1464, 2D);
rx_1470 = _t1469; }
{ V _t1471 = GetIdx(_t1464, 3D);
ry_1472 = _t1471; }
}
return Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + (((ToNum(Add(((V)(((ToNum(GetC(f_1417, "x", ref _ic1474[876])) * (1D + (st_1420 * 0.3))) - (st_1420 * 15D)))), dx_1466)) - (((fsd_1424 * st_1420) * ToNum(dy_1468)) * 0.28)) - 50D) * cyb_1046)) + (ToNum(zp_1428) * syb_1047)))), ((V)(((cy_1421 + (ToNum(dy_1468) * (1D + (st_1420 * 0.75)))) - (st_1420 * 0.8)))), Arr(Arr(((V)((ToNum(rx_1470) * cyb_1046))), ((V)(0D))), Arr(((V)(0D)), ((V)((ToNum(ry_1472) * (1D + (st_1420 * 0.6)))))))), glob_1063);
}, 1, "", true)), "join", ref _mc1476[134], ((V)(" "))));
Call(set_1085, V.Undef, GetC(GetK(GetC(E_1028, "feet", ref _ic1429[878]), i_1418), "p", ref _ic1429[879]), ((V)("opacity")), ((V)(H423((0.9 * H417((cyb_1046 * 3D)))))));
SetK(keys_1091, ((V)((Truthy(i_1418) ? "footR" : "footL"))), Add(((V)((((-(ToNum(GetC(f_1417, "x", ref _ic1429[880])) - 50D)) * syb_1047) + (ToNum(z_1422) * cyb_1046)))), (!GetC(D_1026, "footK", ref _ic1429[882]).IsNullish ? GetC(D_1026, "footK", ref _ic1429[881]) : ((V)((-10D))))));
SetK(GetC(I_1023, "W", ref _ic1429[883]), ((V)((Truthy(i_1418) ? "footR" : "footL"))), Call(glob_1063, V.Undef, ((V)(X_1423)), ((V)(cy_1421))));
return default;
}, 2, "", true));
if (Truthy(GetC(E_1028, "crest", ref _ic1110[885]))) {
InvokeC(GetC(D_1026, "crest", ref _ic1110[894]), "forEach", ref _mc1343[136], Fn((V _arrowThis1485, int _argc1477, V C_1483, V i_1484, V _a1481, V _a1482, V[] _rest1478) => {
IC[] _ic1494 = _ic;
double a_1486 = 0;
double ca_1487 = 0;
double sa_1488 = 0;
V u0_1489 = default;
V v0_1490 = default;
double tu_1491 = 0;
double st_1492 = 0;
double ct_1493 = 0;
a_1486 = (((ToNum(Add((GetC(P_1024, "earL", ref _ic1494[886]) is var _t1495 && Truthy(_t1495) ? _t1495 : ((V)(0D))), (GetC(P_1024, "earR", ref _ic1494[887]) is var _t1496 && Truthy(_t1496) ? _t1496 : ((V)(0D))))) / 2D) * ToNum((!GetC(C_1483, "k", ref _ic1494[889]).IsNullish ? GetC(C_1483, "k", ref _ic1494[888]) : ((V)(1D))))) * D2R_11);
ca_1487 = FdLibm.Cos(a_1486);
sa_1488 = FdLibm.Sin(a_1486);
{ V _t1497 = GetC(C_1483, "root", ref _ic1494[890]);
{ V _t1498 = ListOf(_t1497);
{ V _t1499 = GetIdx(_t1498, 0D);
u0_1489 = _t1499; }
{ V _t1500 = GetIdx(_t1498, 1D);
v0_1490 = _t1500; }
} }
tu_1491 = (ToNum((GetC(C_1483, "turn", ref _ic1494[891]) is var _t1501 && Truthy(_t1501) ? _t1501 : ((V)(0D)))) * D2R_11);
st_1492 = FdLibm.Sin(tu_1491);
ct_1493 = FdLibm.Cos(tu_1491);
Call(set_1085, V.Undef, GetK(GetC(E_1028, "crest", ref _ic1494[892]), i_1484), ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1027, "crest", ref _ic1494[893]), i_1484), FnTup((V _arrowThis1510, int _argc1502, V u_1508, V v_1509, V _a1506, V _a1507, V[] _rest1503) => {
double du_1511 = 0;
double dv_1512 = 0;
double U_1513 = 0;
V V_1514 = default;
du_1511 = (ToNum(u_1508) - ToNum(u0_1489));
dv_1512 = (ToNum(v_1509) - ToNum(v0_1490));
U_1513 = (ToNum(Add(u0_1489, ((V)((du_1511 * ca_1487))))) - (dv_1512 * sa_1488));
V_1514 = Add(Add(v0_1490, ((V)((du_1511 * sa_1488)))), ((V)((dv_1512 * ca_1487))));
return CallT(sph_1071, V.Undef, Add(HX_1031, ((V)((U_1513 * st_1492)))), V_1514, ((V)(((-U_1513) * ct_1493))));
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
}
InvokeC(GetC(R_1027, "ears", ref _ic1110[991]), "forEach", ref _mc1343[142], Fn((V _arrowThis1523, int _argc1515, V e_1521, V i_1522, V _a1519, V _a1520, V[] _rest1516) => {
MC[] _mc1598 = _mc;
IC[] _ic1537 = _ic;
double a_1524 = 0;
V px_1525 = default;
V py_1526 = default;
V S_1527 = default;
V pts_1528 = default;
V EP_1529 = default;
double lim_1530 = 0;
V zm_1531 = default;
V bend_1532 = default;
V ed_1533 = default;
V hdAt_1534 = default;
V tq_1535 = default;
Tup tb_1536 = default;
a_1524 = (ToNum((Truthy(GetC(e_1521, "flop", ref _ic1537[901])) ? ((V)((ToNum((LtN(GetC(e_1521, "side", ref _ic1537[897]), 0D) ? GetC(P_1024, "earL", ref _ic1537[895]) : ((V)((-ToNum(GetC(P_1024, "earR", ref _ic1537[896]))))))) * 0.9))) : (LtN(GetC(e_1521, "side", ref _ic1537[900]), 0D) ? ((V)((-ToNum(GetC(P_1024, "earL", ref _ic1537[898]))))) : GetC(P_1024, "earR", ref _ic1537[899])))) * D2R_11);
{ V _t1538 = GetC(e_1521, "pivot", ref _ic1537[902]);
{ V _t1539 = ListOf(_t1538);
{ V _t1540 = GetIdx(_t1539, 0D);
px_1525 = _t1540; }
{ V _t1541 = GetIdx(_t1539, 1D);
py_1526 = _t1541; }
} }
S_1527 = GetC(e_1521, "S", ref _ic1537[903]);
pts_1528 = (Truthy(GetC(e_1521, "__pt", ref _ic1537[908])) ? Seq(SetC(GetC(e_1521, "__pt", ref _ic1537[904]), "length", ((V)(0D)), ref _ic1537[905]), GetC(e_1521, "__pt", ref _ic1537[906])) : SetC(e_1521, "__pt", Arr(), ref _ic1537[907]));
EP_1529 = (GetC(e_1521, "__pp", ref _ic1537[909]) is var _t1542 && Truthy(_t1542) ? _t1542 : SetC(e_1521, "__pp", Arr(), ref _ic1537[910]));
lim_1530 = ((ToNum(SR_1034) * ToNum(SR_1034)) * 0.81);
if (Truthy(GetC(e_1521, "lobe", ref _ic1537[911]))) {
V lx_1543 = default;
V ly_1544 = default;
V la_1545 = default;
V lb_1546 = default;
V lc_1547 = default;
V lz_1548 = default;
V lr_1549 = default;
double ca_1550 = 0;
double sa_1551 = 0;
double vx_1552 = 0;
double vy_1553 = 0;
double cx_1554 = 0;
V cy_1555 = default;
double rr_1556 = 0;
double cr_1557 = 0;
double sr_1558 = 0;
V pv_1559 = default;
Tup C_1560 = default;
V ld_1561 = default;
double bk_1562 = 0;
V msh_1563 = default;
{ V _t1564 = GetC(e_1521, "lobe", ref _ic1537[912]);
{ V _t1565 = ListOf(_t1564);
{ V _t1566 = GetIdx(_t1565, 0D);
lx_1543 = _t1566; }
{ V _t1567 = GetIdx(_t1565, 1D);
ly_1544 = _t1567; }
{ V _t1568 = GetIdx(_t1565, 2D);
la_1545 = _t1568; }
{ V _t1569 = GetIdx(_t1565, 3D);
lb_1546 = _t1569; }
{ V _t1570 = GetIdx(_t1565, 4D);
lc_1547 = _t1570; }
{ V _t1571 = GetIdx(_t1565, 5D);
lz_1548 = _t1571; }
{ V _t1572 = GetIdx(_t1565, 6D);
lr_1549 = _t1572; }
} }
ca_1550 = FdLibm.Cos(a_1524);
sa_1551 = FdLibm.Sin(a_1524);
vx_1552 = (ToNum(lx_1543) - ToNum(px_1525));
vy_1553 = (ToNum(ly_1544) - ToNum(py_1526));
cx_1554 = (ToNum(Add(px_1525, ((V)((vx_1552 * ca_1550))))) - (vy_1553 * sa_1551));
cy_1555 = Add(Add(py_1526, ((V)((vx_1552 * sa_1551)))), ((V)((vy_1553 * ca_1550))));
rr_1556 = ((ToNum((lr_1549 is var _t1573 && Truthy(_t1573) ? _t1573 : ((V)(0D)))) * D2R_11) + a_1524);
cr_1557 = FdLibm.Cos(rr_1556);
sr_1558 = FdLibm.Sin(rr_1556);
pv_1559 = FnTup((V _arrowThis1583, int _argc1574, V x_1580, V y_1581, V z_1582, V _a1579, V[] _rest1575) => {
double z1_1584 = 0;
z1_1584 = (((-ToNum(x_1580)) * syh_1049) + (ToNum(z_1582) * cyh_1048));
return new Tup(((V)(((ToNum(x_1580) * cyh_1048) + (ToNum(z_1582) * syh_1049)))), ((V)(((ToNum(y_1581) * cp_1050) - ((z1_1584 * sp_1051) * KY_1037)))));
return default;
}, 3, "", true);
C_1560 = CallT(pv_1559, V.Undef, ((V)((cx_1554 - ToNum(HX_1031)))), ((V)((ToNum(cy_1555) - ToNum(HY_1032)))), (lz_1548 is var _t1585 && Truthy(_t1585) ? _t1585 : ((V)(0D))));
ld_1561 = Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_1031, C_1560.Get(0)), Add(HY_1032, C_1560.Get(1)), Arr(Call(pv_1559, V.Undef, ((V)((ToNum(la_1545) * cr_1557))), ((V)((ToNum(la_1545) * sr_1558))), ((V)(0D))), Call(pv_1559, V.Undef, ((V)(((-ToNum(lb_1546)) * sr_1558))), ((V)((ToNum(lb_1546) * cr_1557))), ((V)(0D))), Call(pv_1559, V.Undef, ((V)(0D)), ((V)(0D)), lc_1547))), headT_1069);
Call(set_1085, V.Undef, GetC(GetK(GetC(E_1028, "ears", ref _ic1537[913]), i_1522), "o", ref _ic1537[914]), ((V)("d")), ld_1561);
Call(set_1085, V.Undef, GetC(GetK(GetC(E_1028, "ears", ref _ic1537[915]), i_1522), "clip", ref _ic1537[916]), ((V)("d")), ld_1561);
Call(set_1085, V.Undef, GetC(GetK(GetC(E_1028, "ears", ref _ic1537[917]), i_1522), "n", ref _ic1537[918]), ((V)("opacity")), ((V)(0D)));
bk_1562 = (1D - H417(((((-ToNum(GetC(e_1521, "side", ref _ic1537[919]))) * syh_1049) - 0.2) / 0.35)));
msh_1563 = ((V)(JsStrBuf.Begin().S("translate(").N(H423((((((-ToNum(GetC(e_1521, "side", ref _ic1537[920]))) * ((cyh_1048 < 0D) ? (-1D) : 1D)) * (1D - bk_1562)) * 2D) * ToNum(Add(la_1545, lb_1546))))).S(" 0)").End()));
InvokeC((GetC(GetK(GetC(E_1028, "ears", ref _ic1537[922]), i_1522), "mk", ref _ic1537[923]) is var _t1597 && Truthy(_t1597) ? _t1597 : Arr()), "forEach", ref _mc1598[138], Fn((V _arrowThis1594, int _argc1586, V m_1592, V j_1593, V _a1590, V _a1591, V[] _rest1587) => {
MC[] _mc1596 = _mc;
IC[] _ic1595 = _ic;
Call(set_1085, V.Undef, m_1592, ((V)("d")), (Truthy(j_1593) ? InvokeC(GetC(E_1028, "body", ref _ic1595[921]), "getAttribute", ref _mc1596[137], ((V)("d"))) : skD_1088));
Call(set_1085, V.Undef, m_1592, ((V)("transform")), msh_1563);
return default;
}, 2, "", true));
SetK(keys_1091, ((V)((Truthy(i_1522) ? "earR" : "earL"))), ((V)(2.5)));
SetK(GetC(I_1023, "W", ref _ic1537[924]), ((V)((Truthy(i_1522) ? "earR" : "earL"))), Call(headT_1069, V.Undef, Add(HX_1031, C_1560.Get(0)), Add(Add(HY_1032, C_1560.Get(1)), ((V)((ToNum(lb_1546) * 0.8))))));
return default;
}
zm_1531 = Fn((V _arrowThis1607, int _argc1599, V x_1605, V y_1606, V _a1603, V _a1604, V[] _rest1600) => {
IC[] _ic1611 = _ic;
double dx_1608 = 0;
double dy_1609 = 0;
double q_1610 = 0;
dx_1608 = (ToNum(x_1605) - ToNum(HX_1031));
dy_1609 = (ToNum(y_1606) - ToNum(HY_1032));
q_1610 = ((1D - ((dx_1608 / ToNum(SR_1034)) * (dx_1608 / ToNum(SR_1034)))) - ((dy_1609 / ToNum(SRY_1036)) * (dy_1609 / ToNum(SRY_1036))));
return ((V)((Truthy(GetC(e_1521, "flop", ref _ic1611[925])) ? ((q_1610 > 0D) ? ((0.12 * ToNum(SR_1034)) * System.Math.Sqrt(q_1610)) : 1D) : ((q_1610 > 0D) ? (((-0.35) * ToNum(SR_1034)) * System.Math.Sqrt(q_1610)) : 0D))));
return default;
}, 2, "", true);
bend_1532 = FnTup((V _arrowThis1621, int _argc1612, V x_1618, V y_1619, V w_1620, V _a1617, V[] _rest1613) => {
double vx_1622 = 0;
double vy_1623 = 0;
double c_1624 = 0;
double s_1625 = 0;
vx_1622 = (ToNum(x_1618) - ToNum(px_1525));
vy_1623 = (ToNum(y_1619) - ToNum(py_1526));
c_1624 = FdLibm.Cos((a_1524 * ToNum(w_1620)));
s_1625 = FdLibm.Sin((a_1524 * ToNum(w_1620)));
return new Tup(((V)((ToNum(Add(px_1525, ((V)((vx_1622 * c_1624))))) - (vy_1623 * s_1625)))), Add(Add(py_1526, ((V)((vx_1622 * s_1625)))), ((V)((vy_1623 * c_1624)))));
return default;
}, 3, "", true);
{
foreach (V _k1626 in new JsIter(GetC(S_1527, "secs", ref _ic1537[926]))) {
V q_1627 = default;
q_1627 = _k1626;
double w_1628 = 0;
double c_1629 = 0;
double s_1630 = 0;
double nx_1631 = 0;
double ny_1632 = 0;
V cx_1633 = default;
V cy_1634 = default;
w_1628 = Pow(ToNum(GetC(q_1627, "s", ref _ic1537[927])), 1.3);
c_1629 = FdLibm.Cos((a_1524 * w_1628));
s_1630 = FdLibm.Sin((a_1524 * w_1628));
nx_1631 = ((ToNum(GetC(S_1527, "nx", ref _ic1537[928])) * c_1629) - (ToNum(GetC(S_1527, "ny", ref _ic1537[929])) * s_1630));
ny_1632 = ((ToNum(GetC(S_1527, "nx", ref _ic1537[930])) * s_1630) + (ToNum(GetC(S_1527, "ny", ref _ic1537[931])) * c_1629));
{ Tup _t1635 = CallT(bend_1532, V.Undef, GetC(q_1627, "cx", ref _ic1537[932]), GetC(q_1627, "cy", ref _ic1537[933]), ((V)(w_1628))).Listed();
cx_1633 = _t1635.Get(0);
cy_1634 = _t1635.Get(1);
}
{
double k_1636 = 0;
k_1636 = 0D;
while (true) {
if (!((k_1636 < 14D))) break;
double f_1638 = 0;
double cf_1639 = 0;
V X_1640 = default;
V Y_1641 = default;
double Z_1642 = 0;
double dx_1643 = 0;
double dy_1644 = 0;
f_1638 = ((k_1636 / 14D) * TAU_12);
cf_1639 = FdLibm.Cos(f_1638);
X_1640 = Add(cx_1633, ((V)(((nx_1631 * ToNum(GetC(q_1627, "hw", ref _ic1537[934]))) * cf_1639))));
Y_1641 = Add(cy_1634, ((V)(((ny_1632 * ToNum(GetC(q_1627, "hw", ref _ic1537[935]))) * cf_1639))));
if (!(Truthy(GetC(e_1521, "flop", ref _ic1537[936])))) {
double wr_1645 = 0;
wr_1645 = (1D - H417(((ToNum(GetC(q_1627, "s", ref _ic1537[937])) - 0.08) / 0.3)));
if ((wr_1645 > 0D)) {
double dx0_1646 = 0;
double dy0_1647 = 0;
double rr_1648 = 0;
dx0_1646 = (ToNum(X_1640) - ToNum(HX_1031));
dy0_1647 = (ToNum(Y_1641) - ToNum(HY_1032));
rr_1648 = Hypot((dx0_1646 / ToNum(SR_1034)), (dy0_1647 / ToNum(SRY_1036)));
if ((rr_1648 > 0.94)) {
double r1_1649 = 0;
r1_1649 = (0.94 + ((rr_1648 - 0.94) * (1D - wr_1645)));
X_1640 = Add(HX_1031, ((V)(((dx0_1646 * r1_1649) / rr_1648))));
Y_1641 = Add(HY_1032, ((V)(((dy0_1647 * r1_1649) / rr_1648))));
}
}
}
Z_1642 = ((ToNum(Call(zm_1531, V.Undef, X_1640, Y_1641)) - (ToNum(GetC(q_1627, "hd", ref _ic1537[938])) * 0.15)) + (ToNum(GetC(q_1627, "hd", ref _ic1537[939])) * FdLibm.Sin(f_1638)));
dx_1643 = (ToNum(X_1640) - ToNum(HX_1031));
dy_1644 = (ToNum(Y_1641) - ToNum(HY_1032));
if (Truthy((GetC(e_1521, "flop", ref _ic1537[940]) is var _t1650 && Truthy(_t1650) ? _t1650 : ((((((dx_1643 / ToNum(SR_1034)) * (dx_1643 / ToNum(SR_1034))) + ((dy_1644 / ToNum(SRY_1036)) * (dy_1644 / ToNum(SRY_1036)))) + ((Z_1642 / ToNum(SR_1034)) * (Z_1642 / ToNum(SR_1034)))) >= 0.81) ? V.True : V.False)))) {
V sx_1651 = default;
V sy_1652 = default;
V j_1653 = default;
V q_1654 = default;
{ Tup _t1655 = CallT(sph_1071, V.Undef, X_1640, Y_1641, ((V)(Z_1642))).Listed();
sx_1651 = _t1655.Get(0);
sy_1652 = _t1655.Get(1);
}
j_1653 = GetLen(pts_1528);
q_1654 = GetK(EP_1529, j_1653);
if (!(Truthy(q_1654))) {
SetK(EP_1529, j_1653, (q_1654 = Arr(((V)(0D)), ((V)(0D)))));
}
SetIdx(q_1654, 0D, sx_1651);
SetIdx(q_1654, 1D, sy_1652);
PushC(pts_1528, ref _mc1598[139], q_1654);
}
k_1636++;
}
}
}
}
ed_1533 = Call(closedD_36, V.Undef, Call(hull_35, V.Undef, pts_1528));
Call(set_1085, V.Undef, GetC(GetK(GetC(E_1028, "ears", ref _ic1537[941]), i_1522), "o", ref _ic1537[942]), ((V)("d")), ed_1533);
Call(set_1085, V.Undef, GetC(GetK(GetC(E_1028, "ears", ref _ic1537[943]), i_1522), "clip", ref _ic1537[944]), ((V)("d")), ed_1533);
hdAt_1534 = Fn((V _arrowThis1663, int _argc1656, V s_1662, V _a1659, V _a1660, V _a1661, V[] _rest1657) => {
IC[] _ic1669 = _ic;
V L_1664 = default;
double j_1665 = 0;
V A_1666 = default;
V B_1667 = default;
double u_1668 = 0;
L_1664 = GetC(S_1527, "secs", ref _ic1669[945]);
j_1665 = 0D;
while (((j_1665 < (ToNum(GetLen(L_1664)) - 2D)) && Lt(GetC(GetIdx(L_1664, (j_1665 + 1D)), "s", ref _ic1669[946]), s_1662))) {
j_1665++;
}
A_1666 = GetIdx(L_1664, j_1665);
B_1667 = (GetIdx(L_1664, (j_1665 + 1D)) is var _t1670 && Truthy(_t1670) ? _t1670 : A_1666);
u_1668 = (Gt(GetC(B_1667, "s", ref _ic1669[950]), GetC(A_1666, "s", ref _ic1669[951])) ? H419(((ToNum(s_1662) - ToNum(GetC(A_1666, "s", ref _ic1669[947]))) / (ToNum(GetC(B_1667, "s", ref _ic1669[948])) - ToNum(GetC(A_1666, "s", ref _ic1669[949])))), 0D, 1D) : 0D);
return Call(lerp_15, V.Undef, GetC(A_1666, "hd", ref _ic1669[954]), GetC(B_1667, "hd", ref _ic1669[955]), ((V)(u_1668)));
return default;
}, 1, "", true);
if (Truthy(GetC(e_1521, "n", ref _ic1537[956]))) {
Call(set_1085, V.Undef, GetC(GetK(GetC(E_1028, "ears", ref _ic1537[957]), i_1522), "n", ref _ic1537[958]), ((V)("d")), Call(toD_32, V.Undef, GetC(e_1521, "n", ref _ic1537[959]), FnTup((V _arrowThis1679, int _argc1671, V x_1677, V y_1678, V _a1675, V _a1676, V[] _rest1672) => {
IC[] _ic1684 = _ic;
double s_1680 = 0;
V hd_1681 = default;
V bx_1682 = default;
V by_1683 = default;
s_1680 = H419(((((ToNum(x_1677) - ToNum(px_1525)) * ToNum(GetC(e_1521, "ux", ref _ic1684[960]))) + ((ToNum(y_1678) - ToNum(py_1526)) * ToNum(GetC(e_1521, "uy", ref _ic1684[961])))) / ToNum(GetC(S_1527, "amax", ref _ic1684[962]))), 0D, 1D);
hd_1681 = Call(hdAt_1534, V.Undef, ((V)(s_1680)));
{ Tup _t1685 = CallT(bend_1532, V.Undef, x_1677, y_1678, ((V)(Pow(s_1680, 1.3)))).Listed();
bx_1682 = _t1685.Get(0);
by_1683 = _t1685.Get(1);
}
return CallT(sph_1071, V.Undef, bx_1682, by_1683, ((V)(((ToNum(Call(zm_1531, V.Undef, bx_1682, by_1683)) - (ToNum(hd_1681) * 0.15)) + (ToNum(hd_1681) * 0.85)))));
return default;
}, 2, "", true)));
}
Call(set_1085, V.Undef, GetC(GetK(GetC(E_1028, "ears", ref _ic1537[963]), i_1522), "n", ref _ic1537[964]), ((V)("opacity")), ((V)(H423((0.8 * H417(((cyh_1048 * cp_1050) * 3D)))))));
SetK(keys_1091, ((V)((Truthy(i_1522) ? "earR" : "earL"))), (Truthy(GetC(e_1521, "behind", ref _ic1537[966])) ? ((V)((-99D))) : Add(Call(sphZ_1072, V.Undef, px_1525, py_1526, Call(zm_1531, V.Undef, px_1525, py_1526)), ((V)((Truthy(GetC(e_1521, "flop", ref _ic1537[965])) ? 2.5 : 1D))))));
if (Truthy((((GetC(D_1026, "earSlide", ref _ic1537[967]) is var _t1686 && !Truthy(_t1686) ? _t1686 : GetC(GetK(GetC(E_1028, "ears", ref _ic1537[968]), i_1522), "mk", ref _ic1537[969])) is var _t1687 && !Truthy(_t1687) ? _t1687 : (!(Truthy(GetC(e_1521, "flop", ref _ic1537[970]))) ? V.True : V.False)) is var _t1688 && !Truthy(_t1688) ? _t1688 : (!(Truthy(GetC(e_1521, "behind", ref _ic1537[971]))) ? V.True : V.False)))) {
V dz_1689 = default;
double bk_1690 = 0;
Tup P0_1691 = default;
Tup HC_1692 = default;
double vx_1693 = 0;
double vy_1694 = 0;
V vl_1695 = default;
double dd_1696 = 0;
dz_1689 = Call(sphZ_1072, V.Undef, px_1525, py_1526, Call(zm_1531, V.Undef, px_1525, py_1526));
bk_1690 = (1D - H417((ToNum(Add(dz_1689, ((V)(2D)))) / 12D)));
P0_1691 = CallT(sph_1071, V.Undef, px_1525, py_1526, Call(zm_1531, V.Undef, px_1525, py_1526));
HC_1692 = CallT(headT_1069, V.Undef, HX_1031, HY_1032);
vx_1693 = (ToNum(HC_1692.Get(0)) - ToNum(P0_1691.Get(0)));
vy_1694 = (ToNum(HC_1692.Get(1)) - ToNum(P0_1691.Get(1)));
vl_1695 = (((V)(Hypot(vx_1693, vy_1694))) is var _t1697 && Truthy(_t1697) ? _t1697 : ((V)(1D)));
dd_1696 = (((1D - bk_1690) * 2.2) * ToNum(GetC(S_1527, "amax", ref _ic1537[972])));
InvokeC(GetC(GetK(GetC(E_1028, "ears", ref _ic1537[974]), i_1522), "mk", ref _ic1537[975]), "forEach", ref _mc1598[141], Fn((V _arrowThis1706, int _argc1698, V m_1704, V j_1705, V _a1702, V _a1703, V[] _rest1699) => {
MC[] _mc1708 = _mc;
IC[] _ic1707 = _ic;
Call(set_1085, V.Undef, m_1704, ((V)("d")), (Truthy(j_1705) ? InvokeC(GetC(E_1028, "body", ref _ic1707[973]), "getAttribute", ref _mc1708[140], ((V)("d"))) : skD_1088));
Call(set_1085, V.Undef, m_1704, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(((vx_1693 / ToNum(vl_1695)) * dd_1696))).S(" ").N(H423(((vy_1694 / ToNum(vl_1695)) * dd_1696))).S(")").End())));
Call(set_1085, V.Undef, m_1704, ((V)("stroke-opacity")), ((V)(H423((1D - H417((dd_1696 / 2D)))))));
return default;
}, 2, "", true));
SetK(keys_1091, ((V)((Truthy(i_1522) ? "earR" : "earL"))), ((V)(2.5)));
}
if (Truthy((GetC(D_1026, "earK", ref _ic1537[976]) is var _t1709 && !Truthy(_t1709) ? _t1709 : (!(Truthy(GetC(e_1521, "behind", ref _ic1537[977]))) ? V.True : V.False)))) {
V k_1710 = default;
double hf_1711 = 0;
k_1710 = Add(GetK(keys_1091, ((V)((Truthy(i_1522) ? "earR" : "earL")))), GetC(D_1026, "earK", ref _ic1537[978]));
hf_1711 = (cyh_1048 * cp_1050);
if (!GetC(D_1026, "earF", ref _ic1537[979]).IsNullish) {
if (Truthy(GetC(I_1023, "eBk", ref _ic1537[980]))) {
if (Gt(((V)(hf_1711)), Add(GetC(D_1026, "earF", ref _ic1537[981]), ((V)(0.05))))) {
SetC(I_1023, "eBk", ((V)(0D)), ref _ic1537[982]);
}
} else {
if ((hf_1711 < (ToNum(GetC(D_1026, "earF", ref _ic1537[983])) - 0.05))) {
SetC(I_1023, "eBk", ((V)(1D)), ref _ic1537[984]);
}
}
}
SetK(keys_1091, ((V)((Truthy(i_1522) ? "earR" : "earL"))), ((GtN(k_1710, 1.35) && !(Truthy(GetC(I_1023, "eBk", ref _ic1537[985])))) ? k_1710 : ((V)((-40D)))));
}
tq_1535 = GetIdx(GetC(S_1527, "secs", ref _ic1537[986]), (ToNum(GetLen(GetC(S_1527, "secs", ref _ic1537[987]))) - 1D));
tb_1536 = CallT(bend_1532, V.Undef, GetC(tq_1535, "cx", ref _ic1537[988]), GetC(tq_1535, "cy", ref _ic1537[989]), ((V)(1D)));
SetK(GetC(I_1023, "W", ref _ic1537[990]), ((V)((Truthy(i_1522) ? "earR" : "earL"))), Call(sph_1071, V.Undef, tb_1536.Get(0), tb_1536.Get(1), ((V)(0D))));
return default;
}, 2, "", true));
if (Truthy(GetC(D_1026, "wing", ref _ic1110[992]))) {
InvokeC(GetC(R_1027, "arms", ref _ic1110[1019]), "forEach", ref _mc1343[143], Fn((V _arrowThis1720, int _argc1712, V a_1718, V i_1719, V _a1716, V _a1717, V[] _rest1713) => {
IC[] _ic1746 = _ic;
V WG_1721 = default;
V sd_1722 = default;
V Lf_1723 = default;
double av_1724 = 0;
double o_1725 = 0;
double co_1726 = 0;
double so_1727 = 0;
double om_1728 = 0;
double lm_1729 = 0;
double cw_1730 = 0;
double sw_1731 = 0;
double cl_1732 = 0;
double sl_1733 = 0;
V ro_1734 = default;
V ry0_1735 = default;
V rz0_1736 = default;
double xr_1737 = 0;
V rot_1738 = default;
V W3_1739 = default;
V P3_1740 = default;
Tup Nv_1741 = default;
double nd_1742 = 0;
Tup C_1743 = default;
double dC_1744 = 0;
V bz0_1745 = default;
WG_1721 = GetC(D_1026, "wing", ref _ic1746[993]);
sd_1722 = GetC(a_1718, "side", ref _ic1746[994]);
Lf_1723 = (LtN(sd_1722, 0D) ? V.True : V.False);
av_1724 = H419((ToNum((Truthy(Lf_1723) ? GetC(P_1024, "armL", ref _ic1746[995]) : GetC(P_1024, "armR", ref _ic1746[996]))) - (ToNum((Truthy(Lf_1723) ? GetC(P_1024, "hLy", ref _ic1746[997]) : GetC(P_1024, "hRy", ref _ic1746[998]))) * 2D)), (-40D), 170D);
o_1725 = (ToNum((GetC(WG_1721, "out", ref _ic1746[999]) is var _t1747 && Truthy(_t1747) ? _t1747 : ((V)(0D)))) * D2R_11);
co_1726 = FdLibm.Cos(o_1725);
so_1727 = FdLibm.Sin(o_1725);
om_1728 = (ToNum(Add((GetC(WG_1721, "rest", ref _ic1746[1000]) is var _t1748 && Truthy(_t1748) ? _t1748 : ((V)(0D))), ((V)(((90D - ToNum((GetC(WG_1721, "rest", ref _ic1746[1001]) is var _t1749 && Truthy(_t1749) ? _t1749 : ((V)(0D))))) * H417((av_1724 / 60D))))))) * D2R_11);
lm_1729 = (((av_1724 > 30D) ? ((av_1724 - 30D) * 0.9) : ((av_1724 < 0D) ? (av_1724 * 0.4) : 0D)) * D2R_11);
cw_1730 = FdLibm.Cos(om_1728);
sw_1731 = FdLibm.Sin(om_1728);
cl_1732 = FdLibm.Cos(lm_1729);
sl_1733 = FdLibm.Sin(lm_1729);
{ V _t1750 = GetC(WG_1721, "root", ref _ic1746[1002]);
{ V _t1751 = ListOf(_t1750);
{ V _t1752 = GetIdx(_t1751, 0D);
ro_1734 = _t1752; }
{ V _t1753 = GetIdx(_t1751, 1D);
ry0_1735 = _t1753; }
{ V _t1754 = GetIdx(_t1751, 2D);
rz0_1736 = _t1754; }
} }
xr_1737 = ((50D + (ToNum(sd_1722) * ToNum(Add(ro_1734, (!GetC(D_1026, "armGap", ref _ic1746[1004]).IsNullish ? GetC(D_1026, "armGap", ref _ic1746[1003]) : ((V)((-1D)))))))) + (ToNum((Truthy(Lf_1723) ? GetC(P_1024, "hLx", ref _ic1746[1005]) : ((V)((-ToNum(GetC(P_1024, "hRx", ref _ic1746[1006]))))))) * 0.3));
rot_1738 = FnTup((V _arrowThis1764, int _argc1755, V x0_1761, V y0_1762, V z0_1763, V _a1760, V[] _rest1756) => {
double x1_1765 = 0;
double z1_1766 = 0;
x1_1765 = ((ToNum(x0_1761) * cw_1730) - ((ToNum(sd_1722) * ToNum(z0_1763)) * sw_1731));
z1_1766 = (((ToNum(sd_1722) * ToNum(x0_1761)) * sw_1731) + (ToNum(z0_1763) * cw_1730));
return new Tup(((V)(((x1_1765 * cl_1732) + ((ToNum(sd_1722) * ToNum(y0_1762)) * sl_1733)))), ((V)(((((-ToNum(sd_1722)) * x1_1765) * sl_1733) + (ToNum(y0_1762) * cl_1732)))), ((V)(z1_1766)));
return default;
}, 3, "", true);
W3_1739 = FnTup((V _arrowThis1776, int _argc1767, V A_1773, V B_1774, V bu_1775, V _a1772, V[] _rest1768) => {
V x_1777 = default;
V y_1778 = default;
V z_1779 = default;
{ Tup _t1780 = CallT(rot_1738, V.Undef, ((V)((ToNum(sd_1722) * ((ToNum(B_1774) * so_1727) + (ToNum(bu_1775) * co_1726))))), ((V)(((ToNum(B_1774) * co_1726) - (ToNum(bu_1775) * so_1727)))), ((V)((-ToNum(A_1773))))).Listed();
x_1777 = _t1780.Get(0);
y_1778 = _t1780.Get(1);
z_1779 = _t1780.Get(2);
}
return new Tup(Add(((V)(xr_1737)), x_1777), Add(ry0_1735, y_1778), Add(rz0_1736, z_1779));
return default;
}, 3, "", true);
P3_1740 = FnTup((V _arrowThis1789, int _argc1781, V A_1787, V B_1788, V _a1785, V _a1786, V[] _rest1782) => {
IC[] _ic1794 = _ic;
V x_1790 = default;
V y_1791 = default;
V z_1792 = default;
{ Tup _t1793 = CallT(W3_1739, V.Undef, A_1787, B_1788, ((V)((ToNum((GetC(WG_1721, "bulge", ref _ic1794[1007]) is var _t1795 && Truthy(_t1795) ? _t1795 : ((V)(0D)))) * Max(0D, ((1D - Pow(((ToNum(A_1787) - 10D) / 12D), 2D)) - Pow(((ToNum(B_1788) - 3D) / 7D), 2D))))))).Listed();
x_1790 = _t1793.Get(0);
y_1791 = _t1793.Get(1);
z_1792 = _t1793.Get(2);
}
return CallT(glob_1063, V.Undef, ((V)(((50D + ((ToNum(x_1790) - 50D) * cya_1043)) + (ToNum(z_1792) * sya_1044)))), y_1791);
return default;
}, 2, "", true);
Nv_1741 = CallT(rot_1738, V.Undef, ((V)((ToNum(sd_1722) * co_1726))), ((V)((-so_1727))), ((V)(0D)));
nd_1742 = (((-ToNum(Nv_1741.Get(0))) * sya_1044) + (ToNum(Nv_1741.Get(2)) * cya_1043));
C_1743 = CallT(W3_1739, V.Undef, ((V)(10D)), ((V)(3D)), ((V)(0D)));
dC_1744 = (((-(ToNum(C_1743.Get(0)) - 50D)) * sya_1044) + (ToNum(C_1743.Get(2)) * cya_1043));
bz0_1745 = (Truthy(GetC(D_1026, "body3", ref _ic1746[1010])) ? GetI(GetC(GetC(D_1026, "body3", ref _ic1746[1008]), "c", ref _ic1746[1009]), 2) : ((V)(0D)));
Call(set_1085, V.Undef, GetK(GetC(E_1028, "arms", ref _ic1746[1011]), i_1719), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1027, "wing", ref _ic1746[1012]), P3_1740));
if (Truthy(GetC(E_1028, "wingF", ref _ic1746[1013]))) {
Call(set_1085, V.Undef, GetK(GetC(E_1028, "wingF", ref _ic1746[1014]), i_1719), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1027, "wingF", ref _ic1746[1015]), P3_1740));
Call(set_1085, V.Undef, GetK(GetC(E_1028, "wingF", ref _ic1746[1016]), i_1719), ((V)("opacity")), ((V)(H423((0.8 * H417(((System.Math.Abs(nd_1742) * 3D) - 0.3)))))));
}
Call(set_1085, V.Undef, GetK(GetC(E_1028, "armT", ref _ic1746[1017]), i_1719), ((V)("opacity")), ((V)(0D)));
SetK(keys_1091, ((V)((Truthy(i_1719) ? "armR" : "armL"))), ((V)((dC_1744 - (ToNum(bz0_1745) * cya_1043)))));
SetK(GetC(I_1023, "W", ref _ic1746[1018]), ((V)((Truthy(Lf_1723) ? "pawL" : "pawR"))), Call(P3_1740, V.Undef, ((V)(19D)), ((V)(4D))));
return default;
}, 2, "", true));
} else {
InvokeC(GetC(R_1027, "arms", ref _ic1110[1093]), "forEach", ref _mc1343[146], Fn((V _arrowThis1804, int _argc1796, V a_1802, V i_1803, V _a1800, V _a1801, V[] _rest1797) => {
MC[] _mc1851 = _mc;
IC[] _ic1845 = _ic;
V Lf_1805 = default;
V av_1806 = default;
double @base_1807 = 0;
double wr_1808 = 0;
double ang_1809 = 0;
double c_1810 = 0;
double s_1811 = 0;
V px_1812 = default;
V py_1813 = default;
double vx_1814 = 0;
double vy_1815 = 0;
V mhx_1816 = default;
V mhy_1817 = default;
V hy_1818 = default;
V hz_1819 = default;
V cx_1820 = default;
V cy_1821 = default;
V z_1822 = default;
double gx_1823 = 0;
double sx_1824 = 0;
V sy0_1825 = default;
double ddx_1826 = 0;
double ddy_1827 = 0;
double len_1828 = 0;
double nsA_1829 = 0;
double r0_1830 = 0;
double c0_1831 = 0;
double s0_1832 = 0;
V ax_1833 = default;
double PX_1834 = 0;
Tup Sw_1835 = default;
V Pw_1836 = default;
double mx_1837 = 0;
double my_1838 = 0;
double tx_1839 = 0;
double ty_1840 = 0;
V tl_1841 = default;
double nx_1842 = 0;
double ny_1843 = 0;
double bu_1844 = 0;
Lf_1805 = (LtN(GetC(a_1802, "side", ref _ic1845[1020]), 0D) ? V.True : V.False);
av_1806 = (Truthy(Lf_1805) ? GetC(P_1024, "armL", ref _ic1845[1021]) : GetC(P_1024, "armR", ref _ic1845[1022]));
@base_1807 = (Truthy(Lf_1805) ? 20D : (-20D));
wr_1808 = H417((System.Math.Abs(ToNum(av_1806)) / 45D));
ang_1809 = (ToNum(Add((Truthy(Lf_1805) ? GetC(P_1024, "armL", ref _ic1845[1023]) : ((V)((-ToNum(GetC(P_1024, "armR", ref _ic1845[1024])))))), ((V)(((@base_1807 - ToNum(GetI(GetC(a_1802, "e", ref _ic1845[1025]), 4))) * wr_1808))))) * D2R_11);
c_1810 = FdLibm.Cos(ang_1809);
s_1811 = FdLibm.Sin(ang_1809);
{ V _t1846 = GetC(a_1802, "pivot", ref _ic1845[1026]);
{ V _t1847 = ListOf(_t1846);
{ V _t1848 = GetIdx(_t1847, 0D);
px_1812 = _t1848; }
{ V _t1849 = GetIdx(_t1847, 1D);
py_1813 = _t1849; }
} }
vx_1814 = (ToNum(GetI(GetC(a_1802, "e", ref _ic1845[1027]), 0)) - ToNum(px_1812));
vy_1815 = (ToNum(GetI(GetC(a_1802, "e", ref _ic1845[1028]), 1)) - ToNum(py_1813));
{ Tup _t1850 = (Truthy(GetC(I_1023, "mapHand", ref _ic1845[1029])) ? Tup.Of(InvokeC(I_1023, "mapHand", ref _mc1851[144], (Truthy(Lf_1805) ? GetC(P_1024, "hLx", ref _ic1845[1030]) : ((V)((-ToNum(GetC(P_1024, "hRx", ref _ic1845[1031])))))), (Truthy(Lf_1805) ? GetC(P_1024, "hLy", ref _ic1845[1032]) : GetC(P_1024, "hRy", ref _ic1845[1033])))) : new Tup(((V)((ToNum((Truthy(Lf_1805) ? GetC(P_1024, "hLx", ref _ic1845[1034]) : ((V)((-ToNum(GetC(P_1024, "hRx", ref _ic1845[1035]))))))) * ToNum((GetC(I_1023, "hkx", ref _ic1845[1036]) is var _t1852 && Truthy(_t1852) ? _t1852 : ((V)(1D))))))), (Truthy(Lf_1805) ? GetC(P_1024, "hLy", ref _ic1845[1037]) : GetC(P_1024, "hRy", ref _ic1845[1038])))).Listed();
mhx_1816 = _t1850.Get(0);
mhy_1817 = _t1850.Get(1);
}
hy_1818 = mhy_1817;
hz_1819 = (Truthy(Lf_1805) ? GetC(P_1024, "hLz", ref _ic1845[1039]) : GetC(P_1024, "hRz", ref _ic1845[1040]));
cx_1820 = Add(Add(Add(Add(((V)((ToNum(Add(px_1812, ((V)((vx_1814 * c_1810))))) - (vy_1815 * s_1811)))), (Truthy(Lf_1805) ? mhx_1816 : ((V)((-ToNum(mhx_1816)))))), ((V)((ToNum((GetC(I_1023, "ed", ref _ic1845[1041]) is var _t1853 && Truthy(_t1853) ? _t1853 : ((V)(0D)))) * 0.35)))), ((V)((Truthy(GetC(I_1023, "mapHand", ref _ic1845[1043])) ? ((ToNum(GetC(a_1802, "side", ref _ic1845[1042])) * 7D) * wr_1808) : 0D)))), ((V)(((ToNum(GetC(a_1802, "side", ref _ic1845[1044])) * ToNum((!GetC(D_1026, "armGap", ref _ic1845[1046]).IsNullish ? GetC(D_1026, "armGap", ref _ic1845[1045]) : ((V)((-1D)))))) * (1D - H417((Max(0D, ToNum(mhx_1816)) / 8D)))))));
cy_1821 = Add(Add(Add(py_1813, ((V)((vx_1814 * s_1811)))), ((V)((vy_1815 * c_1810)))), hy_1818);
z_1822 = Add(Add((!GetC(D_1026, "armZ", ref _ic1845[1048]).IsNullish ? GetC(D_1026, "armZ", ref _ic1845[1047]) : ((V)(9D))), hz_1819), ((V)((Max(0D, (-ToNum(hy_1818))) * 0.25))));
gx_1823 = ((ToNum(GetC(a_1802, "side", ref _ic1845[1049])) * ToNum((!GetC(D_1026, "armGap", ref _ic1845[1051]).IsNullish ? GetC(D_1026, "armGap", ref _ic1845[1050]) : ((V)((-1D)))))) * (1D - H417((Max(0D, ToNum(mhx_1816)) / 8D))));
sx_1824 = (ToNum(px_1812) - (ToNum(GetC(a_1802, "side", ref _ic1845[1052])) * 1.2));
sy0_1825 = Add(py_1813, ((V)(1.5)));
ddx_1826 = ((ToNum(cx_1820) - gx_1823) - sx_1824);
ddy_1827 = (ToNum(cy_1821) - ToNum(sy0_1825));
len_1828 = Hypot(ddx_1826, ddy_1827);
nsA_1829 = ((ARMX_20 > 0D) ? 0D : Max(ToNum((GetC(I_1023, "airNS", ref _ic1845[1053]) is var _t1854 && Truthy(_t1854) ? _t1854 : ((V)(0D)))), ToNum((GetC(I_1023, "noStr", ref _ic1845[1054]) is var _t1855 && Truthy(_t1855) ? _t1855 : ((V)(0D))))));
if (((nsA_1829 > 0.001) && (len_1828 > 8D))) {
double f_1856 = 0;
f_1856 = ((len_1828 + ((8D - len_1828) * nsA_1829)) / len_1828);
ddx_1826 = (ddx_1826 * f_1856);
ddy_1827 = (ddy_1827 * f_1856);
len_1828 = (len_1828 * f_1856);
cx_1820 = ((V)(((sx_1824 + ddx_1826) + gx_1823)));
cy_1821 = Add(sy0_1825, ((V)(ddy_1827)));
}
r0_1830 = ((ToNum(GetI(GetC(a_1802, "e", ref _ic1845[1055]), 4)) * D2R_11) + ang_1809);
if ((len_1828 > 9D)) {
double want_1857 = 0;
double df_1858 = 0;
want_1857 = (FdLibm.Atan2(ddy_1827, ddx_1826) - (System.Math.PI / 2D));
df_1858 = (want_1857 - r0_1830);
df_1858 = ((((df_1858 % TAU_12) + (TAU_12 * 1.5)) % TAU_12) - System.Math.PI);
r0_1830 = (r0_1830 + (df_1858 * H417(((len_1828 - 9D) / 8D))));
}
c0_1831 = FdLibm.Cos(r0_1830);
s0_1832 = FdLibm.Sin(r0_1830);
ax_1833 = InvokeC(Arr(Arr(((V)((ToNum(GetI(GetC(a_1802, "e", ref _ic1845[1056]), 2)) * c0_1831))), ((V)((ToNum(GetI(GetC(a_1802, "e", ref _ic1845[1057]), 2)) * s0_1832))), ((V)(0D))), Arr(((V)(((-ToNum(GetI(GetC(a_1802, "e", ref _ic1845[1058]), 3))) * s0_1832))), ((V)((ToNum(GetI(GetC(a_1802, "e", ref _ic1845[1059]), 3)) * c0_1831))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), (GetC(D_1026, "armD", ref _ic1845[1060]) is var _t1873 && Truthy(_t1873) ? _t1873 : ((V)(6.5))))), "map", ref _mc1851[145], FnTup((V _arrowThis1872, int _argc1859, V _a1861, V _a1862, V _a1863, V _a1864, V[] _rest1860) => {
V x_1867 = default;
V y_1869 = default;
V zz_1871 = default;
{ V _t1865 = ListOf(_a1861);
{ V _t1866 = GetIdx(_t1865, 0D);
x_1867 = _t1866; }
{ V _t1868 = GetIdx(_t1865, 1D);
y_1869 = _t1868; }
{ V _t1870 = GetIdx(_t1865, 2D);
zz_1871 = _t1870; }
}
return new Tup(((V)(((ToNum(x_1867) * cya_1043) + (ToNum(zz_1871) * sya_1044)))), y_1869);
}, 1, "", true));
PX_1834 = ((50D + ((ToNum(cx_1820) - 50D) * cya_1043)) + ((ToNum(z_1822) - (ToNum((!GetC(D_1026, "armZ", ref _ic1845[1062]).IsNullish ? GetC(D_1026, "armZ", ref _ic1845[1061]) : ((V)(9D)))) * (1D - ToNum(LSK_1092)))) * sya_1044));
Call(set_1085, V.Undef, GetK(GetC(E_1028, "arms", ref _ic1845[1063]), i_1803), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(PX_1834)), cy_1821, ax_1833), glob_1063));
SetK(keys_1091, ((V)((Truthy(i_1803) ? "armR" : "armL"))), ((V)((((-(ToNum(cx_1820) - 50D)) * sya_1044) + (ToNum(z_1822) * cya_1043)))));
if (!GetC(D_1026, "armCut", ref _ic1845[1064]).IsNullish) {
double rf_1874 = 0;
V ab_1875 = default;
V bk_1876 = default;
rf_1874 = (((-(ToNum(GetI(GetC(a_1802, "e", ref _ic1845[1065]), 0)) - 50D)) * sya_1044) + (ToNum((!GetC(D_1026, "armZ", ref _ic1845[1067]).IsNullish ? GetC(D_1026, "armZ", ref _ic1845[1066]) : ((V)(9D)))) * cya_1043));
ab_1875 = (GetC(I_1023, "aBk", ref _ic1845[1068]) is var _t1877 && Truthy(_t1877) ? _t1877 : SetC(I_1023, "aBk", Arr(((V)(0D)), ((V)(0D))), ref _ic1845[1069]));
bk_1876 = ((GetC(D_1026, "armCutBack", ref _ic1845[1070]).IsNullish || Lt(((V)(cya_1043)), GetC(D_1026, "armCutBack", ref _ic1845[1071]))) ? V.True : V.False);
if (Truthy(GetK(ab_1875, i_1803))) {
if ((Gt(((V)(rf_1874)), Add(GetC(D_1026, "armCut", ref _ic1845[1072]), ((V)(0.6)))) || !(Truthy(bk_1876)))) {
SetK(ab_1875, i_1803, ((V)(0D)));
}
} else {
if (Truthy((bk_1876 is var _t1878 && !Truthy(_t1878) ? _t1878 : ((rf_1874 < (ToNum(GetC(D_1026, "armCut", ref _ic1845[1073])) - 0.6)) ? V.True : V.False)))) {
SetK(ab_1875, i_1803, ((V)(1D)));
}
}
if (Truthy(GetK(ab_1875, i_1803))) {
SetK(keys_1091, ((V)((Truthy(i_1803) ? "armR" : "armL"))), ((V)(Min(ToNum(GetK(keys_1091, ((V)((Truthy(i_1803) ? "armR" : "armL"))))), ToNum((!GetC(D_1026, "armCutZ", ref _ic1845[1075]).IsNullish ? GetC(D_1026, "armCutZ", ref _ic1845[1074]) : ((V)(0.3))))))));
}
}
if (Truthy(GetC(D_1026, "armOcc", ref _ic1845[1076]))) {
V bd_1879 = default;
V brx_1880 = default;
V bry_1881 = default;
double brz_1882 = 0;
V hd_1883 = default;
double vb_1884 = 0;
double px0_1885 = 0;
double zsB_1886 = 0;
double zsH_1887 = 0;
V ze_1888 = default;
double uu_1889 = 0;
double dd_1890 = 0;
double sf_1891 = 0;
V AV_1892 = default;
V AK_1893 = default;
bd_1879 = GetC(D_1026, "body", ref _ic1845[1077]);
brx_1880 = GetI(bd_1879, 2);
bry_1881 = GetI(bd_1879, 3);
brz_1882 = (ToNum(brx_1880) * ToNum((GetC(D_1026, "bodyRz", ref _ic1845[1078]) is var _t1894 && Truthy(_t1894) ? _t1894 : ((V)(0.85)))));
hd_1883 = GetC(D_1026, "head", ref _ic1845[1079]);
vb_1884 = (ToNum(cy_1821) - ToNum(GetI(bd_1879, 1)));
px0_1885 = (ToNum(cx_1820) - 50D);
zsB_1886 = (brz_1882 * System.Math.Sqrt(Max(0D, ((1D - ((px0_1885 / ToNum(brx_1880)) * (px0_1885 / ToNum(brx_1880)))) - ((vb_1884 / ToNum(bry_1881)) * (vb_1884 / ToNum(bry_1881)))))));
zsH_1887 = (Truthy(hd_1883) ? (ToNum(GetI(hd_1883, 2)) * System.Math.Sqrt(Max(0D, ((1D - ((px0_1885 / ToNum(GetI(hd_1883, 2))) * (px0_1885 / ToNum(GetI(hd_1883, 2))))) - (((ToNum(cy_1821) - ToNum(GetI(hd_1883, 1))) / ToNum((GetI(hd_1883, 3) is var _t1895 && Truthy(_t1895) ? _t1895 : GetI(hd_1883, 2)))) * ((ToNum(cy_1821) - ToNum(GetI(hd_1883, 1))) / ToNum((GetI(hd_1883, 3) is var _t1896 && Truthy(_t1896) ? _t1896 : GetI(hd_1883, 2))))))))) : 0D);
ze_1888 = (GeN(z_1822, 0D) ? ((V)(Max(ToNum(z_1822), (zsB_1886 + 2D), (zsH_1887 + 2D)))) : z_1822);
uu_1889 = ((px0_1885 * cya_1043) + (ToNum(ze_1888) * sya_1044));
dd_1890 = (((-px0_1885) * sya_1044) + (ToNum(ze_1888) * cya_1043));
sf_1891 = (brz_1882 * System.Math.Sqrt(Max(0D, ((1D - ((uu_1889 / ToNum(brx_1880)) * (uu_1889 / ToNum(brx_1880)))) - ((vb_1884 / ToNum(bry_1881)) * (vb_1884 / ToNum(bry_1881)))))));
if (Truthy(hd_1883)) {
V hr_1897 = default;
V hry_1898 = default;
double vh_1899 = 0;
hr_1897 = GetI(hd_1883, 2);
hry_1898 = (GetI(hd_1883, 3) is var _t1900 && Truthy(_t1900) ? _t1900 : hr_1897);
vh_1899 = (ToNum(cy_1821) - ToNum(GetI(hd_1883, 1)));
sf_1891 = Max(sf_1891, (ToNum(hr_1897) * System.Math.Sqrt(Max(0D, ((1D - ((uu_1889 / ToNum(hr_1897)) * (uu_1889 / ToNum(hr_1897)))) - ((vh_1899 / ToNum(hry_1898)) * (vh_1899 / ToNum(hry_1898))))))));
}
AV_1892 = (GetC(I_1023, "armVis", ref _ic1845[1080]) is var _t1901 && Truthy(_t1901) ? _t1901 : SetC(I_1023, "armVis", Arr(((V)(1D)), ((V)(1D))), ref _ic1845[1081]));
AK_1893 = (GetC(I_1023, "armKO", ref _ic1845[1082]) is var _t1902 && Truthy(_t1902) ? _t1902 : SetC(I_1023, "armKO", Arr(((V)(0D)), ((V)(0D))), ref _ic1845[1083]));
SetK(AV_1892, i_1803, ((V)(H417((((dd_1890 - sf_1891) + 1.5) / 3D)))));
SetK(AK_1893, i_1803, GetK(keys_1091, ((V)((Truthy(i_1803) ? "armR" : "armL")))));
if (LtN(GetK(AV_1892, i_1803), 0.999)) {
SetK(keys_1091, ((V)((Truthy(i_1803) ? "armR" : "armL"))), ((V)(((-0.6) - (ToNum(i_1803) * 0.01)))));
}
}
Sw_1835 = CallT(glob_1063, V.Undef, ((V)(((50D + (((sx_1824 + (ToNum(GetC(a_1802, "side", ref _ic1845[1084])) * ToNum((!GetC(D_1026, "tubeOut", ref _ic1845[1086]).IsNullish ? GetC(D_1026, "tubeOut", ref _ic1845[1085]) : ((V)(3D)))))) - 50D) * cya_1043)) + (4D * sya_1044)))), sy0_1825);
Pw_1836 = Call(glob_1063, V.Undef, ((V)(PX_1834)), cy_1821);
mx_1837 = (ToNum(Add(Sw_1835.Get(0), GetI(Pw_1836, 0))) / 2D);
my_1838 = (ToNum(Add(Sw_1835.Get(1), GetI(Pw_1836, 1))) / 2D);
tx_1839 = (ToNum(GetI(Pw_1836, 0)) - ToNum(Sw_1835.Get(0)));
ty_1840 = (ToNum(GetI(Pw_1836, 1)) - ToNum(Sw_1835.Get(1)));
tl_1841 = (((V)(Hypot(tx_1839, ty_1840))) is var _t1903 && Truthy(_t1903) ? _t1903 : ((V)(1D)));
nx_1842 = ((-ty_1840) / ToNum(tl_1841));
ny_1843 = (tx_1839 / ToNum(tl_1841));
if (((nx_1842 * ToNum(GetC(a_1802, "side", ref _ic1845[1087]))) < 0D)) {
nx_1842 = (-nx_1842);
ny_1843 = (-ny_1843);
}
bu_1844 = (Max(0D, (ToNum(tl_1841) - 10D)) * 0.18);
Call(set_1085, V.Undef, GetK(GetC(E_1028, "armT", ref _ic1845[1088]), i_1803), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H423(ToNum(Sw_1835.Get(0)))).S(" ").N(H423(ToNum(Sw_1835.Get(1)))).S(" Q").N(H423((mx_1837 + (nx_1842 * bu_1844)))).S(" ").N(H423((my_1838 + (ny_1843 * bu_1844)))).S(" ").N(H423(ToNum(GetI(Pw_1836, 0)))).S(" ").N(H423(ToNum(GetI(Pw_1836, 1)))).End())));
Call(set_1085, V.Undef, GetK(GetC(E_1028, "armT", ref _ic1845[1089]), i_1803), ((V)("stroke-width")), ((V)(H423((9.5 * System.Math.Sqrt(((1D + (sq_1057 * 0.4)) * sy_1058)))))));
Call(set_1085, V.Undef, GetK(GetC(E_1028, "armT", ref _ic1845[1090]), i_1803), ((V)("opacity")), ((V)(H423((H417(((len_1828 - 8D) / 2.5)) * (1D - H419(ToNum((GetC(P_1024, "noArm", ref _ic1845[1091]) is var _t1904 && Truthy(_t1904) ? _t1904 : ((V)(0D)))), 0D, 1D)))))));
SetK(GetC(I_1023, "W", ref _ic1845[1092]), ((V)((Truthy(Lf_1805) ? "pawL" : "pawR"))), Pw_1836);
return default;
}, 2, "", true));
}
{
V b_1905 = default;
double wa_1906 = 0;
double cu_1907 = 0;
double dnk_1908 = 0;
V T3_1909 = default;
V sp3_1910 = default;
double tw_1911 = 0;
b_1905 = GetI(GetC(R_1027, "tail", ref _ic1110[1094]), 0);
wa_1906 = (ToNum(GetC(P_1024, "wag", ref _ic1110[1095])) * D2R_11);
cu_1907 = ((ToNum(GetC(P_1024, "curl", ref _ic1110[1096])) * 40D) * D2R_11);
dnk_1908 = ((SEqS(GetC(I_1023, "key", ref _ic1110[1098]), "mittens") || SEqS(GetC(I_1023, "key", ref _ic1110[1099]), "duchess")) ? (H419((ToNum((GetC(P_1024, "wd", ref _ic1110[1097]) is var _t1912 && Truthy(_t1912) ? _t1912 : ((V)(0D)))) * 1.6), 0D, 1D) * 1.4) : 0D);
T3_1909 = (!(!(Truthy(GetC(D_1026, "tail3", ref _ic1110[1100])))) ? V.True : V.False);
sp3_1910 = InvokeC(GetC(R_1027, "tail", ref _ic1110[1102]), "map", ref _mc1343[147], FnTup((V _arrowThis1928, int _argc1913, V _a1915, V _a1916, V _a1917, V _a1918, V[] _rest1914) => {
IC[] _ic1942 = _ic;
double th_1929 = 0;
double c_1930 = 0;
double sn_1931 = 0;
double vx_1932 = 0;
double vy_1933 = 0;
double X_1934 = 0;
V Y_1935 = default;
V Z_1936 = default;
V x_1921 = default;
V y_1923 = default;
V s_1925 = default;
V z_1927 = default;
{ V _t1919 = ListOf(_a1915);
{ V _t1920 = GetIdx(_t1919, 0D);
x_1921 = _t1920; }
{ V _t1922 = GetIdx(_t1919, 1D);
y_1923 = _t1922; }
{ V _t1924 = GetIdx(_t1919, 2D);
s_1925 = _t1924; }
{ V _t1926 = GetIdx(_t1919, 3D);
z_1927 = _t1926; }
}
th_1929 = ((((Truthy(T3_1909) ? (wa_1906 * 0.3) : wa_1906) * Pow(ToNum(s_1925), 1.2)) - (cu_1907 * Pow(ToNum(s_1925), 1.6))) + (dnk_1908 * Pow(ToNum(s_1925), 1.1)));
c_1930 = FdLibm.Cos(th_1929);
sn_1931 = FdLibm.Sin(th_1929);
vx_1932 = (ToNum(x_1921) - ToNum(GetI(b_1905, 0)));
vy_1933 = (ToNum(y_1923) - ToNum(GetI(b_1905, 1)));
X_1934 = (ToNum(Add(GetI(b_1905, 0), ((V)((vx_1932 * c_1930))))) - (vy_1933 * sn_1931));
Y_1935 = Add(Add(GetI(b_1905, 1), ((V)((vx_1932 * sn_1931)))), ((V)((vy_1933 * c_1930))));
Z_1936 = z_1927;
if (Truthy(T3_1909)) {
double ty_1937 = 0;
double cw_1938 = 0;
double sw_1939 = 0;
double ux_1940 = 0;
double uz_1941 = 0;
ty_1937 = ((wa_1906 * ToNum((GetC(D_1026, "tailWag", ref _ic1942[1101]) is var _t1943 && Truthy(_t1943) ? _t1943 : ((V)(1.3))))) * Pow(ToNum(s_1925), 1.1));
cw_1938 = FdLibm.Cos(ty_1937);
sw_1939 = FdLibm.Sin(ty_1937);
ux_1940 = (X_1934 - ToNum(GetI(b_1905, 0)));
uz_1941 = (ToNum(Z_1936) - ToNum(GetI(b_1905, 3)));
X_1934 = (ToNum(Add(GetI(b_1905, 0), ((V)((ux_1940 * cw_1938))))) - (uz_1941 * sw_1939));
Z_1936 = Add(Add(GetI(b_1905, 3), ((V)((ux_1940 * sw_1939)))), ((V)((uz_1941 * cw_1938))));
}
return CallT(byw_1083, V.Undef, ((V)(X_1934)), Y_1935, Z_1936);
return default;
}, 1, "", true));
tw_1911 = (ToNum((GetC(D_1026, "tailK", ref _ic1110[1103]) is var _t1944 && Truthy(_t1944) ? _t1944 : ((V)(7D)))) * System.Math.Sqrt(((1D + (sq_1057 * 0.5)) * sy_1058)));
Call(set_1085, V.Undef, GetC(E_1028, "tail", ref _ic1110[1104]), ((V)("d")), Call(smoothD_33, V.Undef, sp3_1910));
Call(set_1085, V.Undef, GetC(E_1028, "tailH", ref _ic1110[1105]), ((V)("d")), Call(smoothD_33, V.Undef, InvokeC(InvokeC(sp3_1910, "slice", ref _mc1343[148], ((V)(0D)), ((V)((-1D)))), "map", ref _mc1343[149], FnTup((V _arrowThis1952, int _argc1945, V p_1951, V _a1948, V _a1949, V _a1950, V[] _rest1946) => {
return new Tup(((V)((ToNum(GetI(p_1951, 0)) - (tw_1911 * 0.16)))), ((V)((ToNum(GetI(p_1951, 1)) - (tw_1911 * 0.18)))));
}, 1, "", true))));
Call(set_1085, V.Undef, GetC(E_1028, "tailH", ref _ic1110[1106]), ((V)("stroke-width")), ((V)(H423((((tw_1911 * ToNum((GetC(D_1026, "tailW", ref _ic1110[1107]) is var _t1953 && Truthy(_t1953) ? _t1953 : ((V)(7D))))) / 7D) * ToNum((GetC(D_1026, "tailHLW", ref _ic1110[1108]) is var _t1954 && Truthy(_t1954) ? _t1954 : ((V)(0.3)))))))));
if (Truthy(GetC(E_1028, "tailF", ref _ic1110[1109]))) {
V wb_1955 = default;
V wt_1956 = default;
V n_1957 = default;
V hwAt_1958 = default;
V NR_1959 = default;
double dn_1960 = 0;
V L_1961 = default;
V Rr_1962 = default;
V tp_1963 = default;
V tq_1964 = default;
double ux_1965 = 0;
double uy_1966 = 0;
V ul_1967 = default;
V hT_1968 = default;
V cap_1969 = default;
V s0_1970 = default;
V s1_1971 = default;
double vx0_1972 = 0;
double vy0_1973 = 0;
V vl0_1974 = default;
V h0_1975 = default;
double nx0_1976 = 0;
double ny0_1977 = 0;
V @base_1978 = default;
V fd_1979 = default;
V mid_1980 = default;
V Rx_1981 = default;
{ V _t1982 = GetC(D_1026, "tailTaper", ref _ic1110[1110]);
{ V _t1983 = ListOf(_t1982);
{ V _t1984 = GetIdx(_t1983, 0D);
wb_1955 = _t1984; }
{ V _t1985 = GetIdx(_t1983, 1D);
wt_1956 = _t1985; }
} }
n_1957 = GetLen(sp3_1910);
hwAt_1958 = Fn((V _arrowThis1993, int _argc1986, V i_1992, V _a1989, V _a1990, V _a1991, V[] _rest1987) => {
return ((V)(((tw_1911 * ToNum(Add(wb_1955, ((V)(((ToNum(wt_1956) - ToNum(wb_1955)) * Pow((ToNum(i_1992) / (ToNum(n_1957) - 1D)), 0.85))))))) * (1D + (0.14 * (1D - H417(((ToNum(i_1992) / (ToNum(n_1957) - 1D)) / 0.3))))))));
}, 1, "", true);
NR_1959 = InvokeC(sp3_1910, "map", ref _mc1343[150], FnTup((V _arrowThis2002, int _argc1994, V p_2000, V i_2001, V _a1998, V _a1999, V[] _rest1995) => {
V a_2003 = default;
V b_2004 = default;
double dx_2005 = 0;
double dy_2006 = 0;
V l_2007 = default;
a_2003 = GetIdx(sp3_1910, Max(0D, (ToNum(i_2001) - 1D)));
b_2004 = GetIdx(sp3_1910, Min((ToNum(n_1957) - 1D), ToNum(Add(i_2001, ((V)(1D))))));
dx_2005 = (ToNum(GetI(b_2004, 0)) - ToNum(GetI(a_2003, 0)));
dy_2006 = (ToNum(GetI(b_2004, 1)) - ToNum(GetI(a_2003, 1)));
l_2007 = (((V)(Hypot(dx_2005, dy_2006))) is var _t2008 && Truthy(_t2008) ? _t2008 : ((V)(1D)));
return new Tup(((V)(((-dy_2006) / ToNum(l_2007)))), ((V)((dx_2005 / ToNum(l_2007)))));
return default;
}, 2, "", true));
dn_1960 = (GeN(InvokeC(NR_1959, "reduce", ref _mc1343[151], Fn((V _arrowThis2017, int _argc2009, V q_2015, V v_2016, V _a2013, V _a2014, V[] _rest2010) => {
return Add(q_2015, GetI(v_2016, 1));
}, 2, "", true), ((V)(0D))), 0D) ? 1D : (-1D));
L_1961 = InvokeC(sp3_1910, "map", ref _mc1343[152], FnTup((V _arrowThis2026, int _argc2018, V p_2024, V i_2025, V _a2022, V _a2023, V[] _rest2019) => {
return new Tup(((V)((ToNum(GetI(p_2024, 0)) - ((ToNum(GetI(GetK(NR_1959, i_2025), 0)) * ToNum(Call(hwAt_1958, V.Undef, i_2025))) * dn_1960)))), ((V)((ToNum(GetI(p_2024, 1)) - ((ToNum(GetI(GetK(NR_1959, i_2025), 1)) * ToNum(Call(hwAt_1958, V.Undef, i_2025))) * dn_1960)))));
}, 2, "", true));
Rr_1962 = InvokeC(sp3_1910, "map", ref _mc1343[153], FnTup((V _arrowThis2035, int _argc2027, V p_2033, V i_2034, V _a2031, V _a2032, V[] _rest2028) => {
return new Tup(Add(GetI(p_2033, 0), ((V)(((ToNum(GetI(GetK(NR_1959, i_2034), 0)) * ToNum(Call(hwAt_1958, V.Undef, i_2034))) * dn_1960)))), Add(GetI(p_2033, 1), ((V)(((ToNum(GetI(GetK(NR_1959, i_2034), 1)) * ToNum(Call(hwAt_1958, V.Undef, i_2034))) * dn_1960)))));
}, 2, "", true));
tp_1963 = GetIdx(sp3_1910, (ToNum(n_1957) - 1D));
tq_1964 = GetIdx(sp3_1910, (ToNum(n_1957) - 2D));
ux_1965 = (ToNum(GetI(tp_1963, 0)) - ToNum(GetI(tq_1964, 0)));
uy_1966 = (ToNum(GetI(tp_1963, 1)) - ToNum(GetI(tq_1964, 1)));
ul_1967 = (((V)(Hypot(ux_1965, uy_1966))) is var _t2036 && Truthy(_t2036) ? _t2036 : ((V)(1D)));
hT_1968 = Call(hwAt_1958, V.Undef, ((V)((ToNum(n_1957) - 1D))));
cap_1969 = InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "map", ref _mc1343[154], FnTup((V _arrowThis2044, int _argc2037, V f_2043, V _a2040, V _a2041, V _a2042, V[] _rest2038) => {
double t_2045 = 0;
double nx_2046 = 0;
double ny_2047 = 0;
t_2045 = (ToNum(f_2043) * System.Math.PI);
nx_2046 = (ToNum(GetI(GetIdx(NR_1959, (ToNum(n_1957) - 1D)), 0)) * dn_1960);
ny_2047 = (ToNum(GetI(GetIdx(NR_1959, (ToNum(n_1957) - 1D)), 1)) * dn_1960);
return new Tup(Add(GetI(tp_1963, 0), ((V)(((((ux_1965 / ToNum(ul_1967)) * FdLibm.Sin(t_2045)) - (nx_2046 * FdLibm.Cos(t_2045))) * ToNum(hT_1968))))), Add(GetI(tp_1963, 1), ((V)(((((uy_1966 / ToNum(ul_1967)) * FdLibm.Sin(t_2045)) - (ny_2047 * FdLibm.Cos(t_2045))) * ToNum(hT_1968))))));
return default;
}, 1, "", true));
s0_1970 = GetI(sp3_1910, 0);
s1_1971 = GetI(sp3_1910, 2);
vx0_1972 = (ToNum(GetI(s1_1971, 0)) - ToNum(GetI(s0_1970, 0)));
vy0_1973 = (ToNum(GetI(s1_1971, 1)) - ToNum(GetI(s0_1970, 1)));
vl0_1974 = (((V)(Hypot(vx0_1972, vy0_1973))) is var _t2048 && Truthy(_t2048) ? _t2048 : ((V)(1D)));
h0_1975 = Call(hwAt_1958, V.Undef, ((V)(0D)));
nx0_1976 = (ToNum(GetI(GetI(NR_1959, 0), 0)) * dn_1960);
ny0_1977 = (ToNum(GetI(GetI(NR_1959, 0), 1)) * dn_1960);
@base_1978 = InvokeC(Arr(((V)(0.2)), ((V)(0.4)), ((V)(0.6)), ((V)(0.8))), "map", ref _mc1343[155], FnTup((V _arrowThis2056, int _argc2049, V f_2055, V _a2052, V _a2053, V _a2054, V[] _rest2050) => {
double t_2057 = 0;
t_2057 = (ToNum(f_2055) * System.Math.PI);
return new Tup(Add(GetI(s0_1970, 0), ((V)((((nx0_1976 * FdLibm.Cos(t_2057)) - (((vx0_1972 / ToNum(vl0_1974)) * FdLibm.Sin(t_2057)) * 0.55)) * ToNum(h0_1975))))), Add(GetI(s0_1970, 1), ((V)((((ny0_1977 * FdLibm.Cos(t_2057)) - (((vy0_1973 / ToNum(vl0_1974)) * FdLibm.Sin(t_2057)) * 0.55)) * ToNum(h0_1975))))));
return default;
}, 1, "", true));
fd_1979 = Call(closedD_36, V.Undef, InvokeC(L_1961, "concat", ref _mc1343[158], cap_1969, InvokeC(InvokeC(Rr_1962, "slice", ref _mc1343[156]), "reverse", ref _mc1343[157]), @base_1978));
Call(set_1085, V.Undef, GetC(E_1028, "tailF", ref _ic1110[1111]), ((V)("d")), fd_1979);
Call(set_1085, V.Undef, GetC(E_1028, "tailSC", ref _ic1110[1112]), ((V)("d")), fd_1979);
mid_1980 = InvokeC(sp3_1910, "map", ref _mc1343[159], FnTup((V _arrowThis2066, int _argc2058, V p_2064, V i_2065, V _a2062, V _a2063, V[] _rest2059) => {
return new Tup(Add(GetI(p_2064, 0), ((V)((((ToNum(GetI(GetK(NR_1959, i_2065), 0)) * ToNum(Call(hwAt_1958, V.Undef, i_2065))) * dn_1960) * 0.25)))), Add(GetI(p_2064, 1), ((V)((((ToNum(GetI(GetK(NR_1959, i_2065), 1)) * ToNum(Call(hwAt_1958, V.Undef, i_2065))) * dn_1960) * 0.25)))));
}, 2, "", true));
Rx_1981 = InvokeC(sp3_1910, "map", ref _mc1343[160], FnTup((V _arrowThis2075, int _argc2067, V p_2073, V i_2074, V _a2071, V _a2072, V[] _rest2068) => {
return new Tup(Add(GetI(p_2073, 0), ((V)((((ToNum(GetI(GetK(NR_1959, i_2074), 0)) * ToNum(Call(hwAt_1958, V.Undef, i_2074))) * dn_1960) * 1.5)))), Add(GetI(p_2073, 1), ((V)((((ToNum(GetI(GetK(NR_1959, i_2074), 1)) * ToNum(Call(hwAt_1958, V.Undef, i_2074))) * dn_1960) * 1.5)))));
}, 2, "", true));
Call(set_1085, V.Undef, GetC(E_1028, "tailS", ref _ic1110[1113]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC(InvokeC(mid_1980, "slice", ref _mc1343[163], ((V)(1D)), ((V)((ToNum(n_1957) - 1D)))), "concat", ref _mc1343[164], InvokeC(InvokeC(Rx_1981, "slice", ref _mc1343[161], ((V)(1D)), ((V)((ToNum(n_1957) - 1D)))), "reverse", ref _mc1343[162]))));
InvokeC(InvokeC(Arr(GetC(E_1028, "tail", ref _ic1110[1117]), GetC(E_1028, "tailH", ref _ic1110[1118])), "concat", ref _mc1343[165], GetC(E_1028, "tailT", ref _ic1110[1116])), "forEach", ref _mc1343[166], Fn((V _arrowThis2083, int _argc2076, V e_2082, V _a2079, V _a2080, V _a2081, V[] _rest2077) => {
IC[] _ic2084 = _ic;
return SetC(GetC(e_2082, "style", ref _ic2084[1114]), "display", ((V)("none")), ref _ic2084[1115]);
}, 1, "", true));
}
if (Truthy(GetC(E_1028, "tailT", ref _ic1110[1119]))) {
V r0_2085 = default;
V r1_2086 = default;
double dx_2087 = 0;
double dy_2088 = 0;
V dl_2089 = default;
if (!(Truthy(T3_1909))) {
InvokeC(Arr(Arr(((V)(1.55)), ((V)(6D))), Arr(((V)(1.25)), ((V)(10D)))), "forEach", ref _mc1343[168], Fn((V _arrowThis2102, int _argc2090, V _a2092, V i_2096, V _a2094, V _a2095, V[] _rest2091) => {
MC[] _mc2104 = _mc;
IC[] _ic2103 = _ic;
V k_2099 = default;
V n_2101 = default;
{ V _t2097 = ListOf(_a2092);
{ V _t2098 = GetIdx(_t2097, 0D);
k_2099 = _t2098; }
{ V _t2100 = GetIdx(_t2097, 1D);
n_2101 = _t2100; }
}
Call(set_1085, V.Undef, GetK(GetC(E_1028, "tailT", ref _ic2103[1120]), i_2096), ((V)("d")), Call(smoothD_33, V.Undef, InvokeC(sp3_1910, "slice", ref _mc2104[167], ((V)(0D)), n_2101)));
Call(set_1085, V.Undef, GetK(GetC(E_1028, "tailT", ref _ic2103[1121]), i_2096), ((V)("stroke-width")), ((V)(H423((tw_1911 * ToNum(k_2099))))));
return default;
}, 2, "", true));
} else {
InvokeC(GetC(E_1028, "tailT", ref _ic1110[1122]), "forEach", ref _mc1343[169], Fn((V _arrowThis2112, int _argc2105, V e_2111, V _a2108, V _a2109, V _a2110, V[] _rest2106) => {
return Call(set_1085, V.Undef, e_2111, ((V)("opacity")), ((V)(0D)));
}, 1, "", true));
}
r0_2085 = GetI(sp3_1910, 0);
r1_2086 = GetI(sp3_1910, 2);
dx_2087 = (ToNum(GetI(r1_2086, 0)) - ToNum(GetI(r0_2085, 0)));
dy_2088 = (ToNum(GetI(r1_2086, 1)) - ToNum(GetI(r0_2085, 1)));
dl_2089 = (((V)(Hypot(dx_2087, dy_2088))) is var _t2113 && Truthy(_t2113) ? _t2113 : ((V)(1D)));
Call(set_1085, V.Undef, GetC(E_1028, "tailB", ref _ic1110[1123]), ((V)("cx")), ((V)(H423(ToNum(Add(GetI(r0_2085, 0), ((V)((((dx_2087 / ToNum(dl_2089)) * tw_1911) * 0.3)))))))));
Call(set_1085, V.Undef, GetC(E_1028, "tailB", ref _ic1110[1124]), ((V)("cy")), ((V)(H423(ToNum(Add(GetI(r0_2085, 1), ((V)((((dy_2088 / ToNum(dl_2089)) * tw_1911) * 0.3)))))))));
Call(set_1085, V.Undef, GetC(E_1028, "tailB", ref _ic1110[1125]), ((V)("rx")), ((V)(H423((tw_1911 * 1.12)))));
Call(set_1085, V.Undef, GetC(E_1028, "tailB", ref _ic1110[1126]), ((V)("ry")), ((V)(H423((tw_1911 * 0.95)))));
Call(set_1085, V.Undef, GetC(E_1028, "tailB", ref _ic1110[1127]), ((V)("opacity")), ((V)((Truthy(T3_1909) ? 0D : H423(H417((((-0.15) - cyb_1046) / 0.5)))))));
}
if (Truthy(GetC(D_1026, "tail", ref _ic1110[1128]))) {
SetC(keys_1091, "tail", (Truthy(T3_1909) ? Call(bywZ_1084, V.Undef, ((V)(64D)), ((V)((-22D)))) : Call(bywZ_1084, V.Undef, ((V)(66D)), ((V)((-12D))))), ref _ic1110[1129]);
}
SetC(keys_1091, "collar", ((V)(1.5)), ref _ic1110[1130]);
if (Truthy(GetC(D_1026, "mane", ref _ic1110[1131]))) {
SetC(keys_1091, "mane", ((V)((-30D))), ref _ic1110[1132]);
SetC(keys_1091, "maneF", ((V)(1.3)), ref _ic1110[1133]);
if (Truthy(GetC(E_1028, "coat", ref _ic1110[1134]))) {
SetC(keys_1091, "coatB", ((V)(0.6)), ref _ic1110[1135]);
}
}
if (Truthy(GetC(D_1026, "pup", ref _ic1110[1136]))) {
SetC(keys_1091, "pup", ((V)(12D)), ref _ic1110[1137]);
}
SetC(GetC(I_1023, "W", ref _ic1110[1138]), "tail", GetIdx(sp3_1910, (ToNum(GetLen(sp3_1910)) - 1D)), ref _ic1110[1139]);
}
MZ_1093 = (GetC(D_1026, "muzzle", ref _ic1110[1140]) is var _t2114 && Truthy(_t2114) ? _t2114 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D))));
Call(set_1085, V.Undef, GetC(E_1028, "muzzle", ref _ic1110[1141]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1027, "muzzle", ref _ic1110[1142]), face_1073));
Call(set_1085, V.Undef, GetC(E_1028, "muzzle", ref _ic1110[1143]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1077, V.Undef, GetI(MZ_1093, 0), GetI(MZ_1093, 1)))))));
if (Truthy(GetC(E_1028, "tufts", ref _ic1110[1144]))) {
InvokeC(GetC(D_1026, "tufts", ref _ic1110[1163]), "forEach", ref _mc1343[175], Fn((V _arrowThis2123, int _argc2115, V T_2121, V i_2122, V _a2119, V _a2120, V[] _rest2116) => {
MC[] _mc2173 = _mc;
IC[] _ic2153 = _ic;
V cx_2124 = default;
V cy_2125 = default;
double dx_2126 = 0;
double dy_2127 = 0;
double q_2128 = 0;
double z0_2129 = 0;
double th0_2130 = 0;
double thN_2131 = 0;
double th_2132 = 0;
double fxs_2133 = 0;
double lf_2134 = 0;
Tup C0_2135 = default;
double hr2_2136 = 0;
double c2_2137 = 0;
double s2_2138 = 0;
double ct_2139 = 0;
V el_2140 = default;
V eb_2141 = default;
V TM_2142 = default;
V td_2143 = default;
Tup Hc_2144 = default;
double dC_2145 = 0;
V tr_2146 = default;
double f_2147 = 0;
double rho_2148 = 0;
double Rg_2149 = 0;
double ky_2150 = 0;
double o1_2151 = 0;
{ V _t2152 = GetC(T_2121, "c", ref _ic2153[1145]);
{ V _t2154 = ListOf(_t2152);
{ V _t2155 = GetIdx(_t2154, 0D);
cx_2124 = _t2155; }
{ V _t2156 = GetIdx(_t2154, 1D);
cy_2125 = _t2156; }
} }
dx_2126 = (ToNum(cx_2124) - ToNum(HX_1031));
dy_2127 = (ToNum(cy_2125) - ToNum(HY_1032));
q_2128 = ((1D - ((dx_2126 / ToNum(SR_1034)) * (dx_2126 / ToNum(SR_1034)))) - ((dy_2127 / ToNum(SRY_1036)) * (dy_2127 / ToNum(SRY_1036))));
z0_2129 = (ToNum(SR_1034) * System.Math.Sqrt(Max(0.02, q_2128)));
th0_2130 = FdLibm.Atan2(dx_2126, z0_2129);
thN_2131 = (th0_2130 * 0.55);
th_2132 = (th0_2130 + yh_1041);
fxs_2133 = ((0.64 + (0.36 * H419(FdLibm.Cos((thN_2131 + yh_1041)), 0D, 1D))) / (0.64 + (0.36 * FdLibm.Cos(thN_2131))));
lf_2134 = (1D + (ToNum((GetC(T_2121, "lift", ref _ic2153[1146]) is var _t2157 && Truthy(_t2157) ? _t2157 : ((V)(0D)))) / ToNum(SR_1034)));
C0_2135 = ((lf_2134 > 1D) ? CallT(sph_1071, V.Undef, Add(HX_1031, ((V)((dx_2126 * lf_2134)))), Add(HY_1032, ((V)((dy_2127 * lf_2134)))), ((V)((z0_2129 * lf_2134)))) : CallT(sph_1071, V.Undef, cx_2124, cy_2125));
hr2_2136 = ((ToNum(GetC(P_1024, "htilt", ref _ic2153[1147])) * D2R_11) * 0.6);
c2_2137 = FdLibm.Cos(hr2_2136);
s2_2138 = FdLibm.Sin(hr2_2136);
ct_2139 = FdLibm.Cos(th_2132);
el_2140 = GetK(GetC(E_1028, "tufts", ref _ic2153[1148]), i_2122);
eb_2141 = GetK(GetC(E_1028, "tuftsB", ref _ic2153[1149]), i_2122);
TM_2142 = FnTup((V _arrowThis2166, int _argc2158, V x_2164, V y_2165, V _a2162, V _a2163, V[] _rest2159) => {
double lx_2167 = 0;
double ly_2168 = 0;
lx_2167 = ((ToNum(x_2164) - ToNum(cx_2124)) * fxs_2133);
ly_2168 = (ToNum(y_2165) - ToNum(cy_2125));
return new Tup(((V)((ToNum(Add(C0_2135.Get(0), ((V)((lx_2167 * c2_2137))))) - (ly_2168 * s2_2138)))), Add(Add(C0_2135.Get(1), ((V)((lx_2167 * s2_2138)))), ((V)((ly_2168 * c2_2137)))));
return default;
}, 2, "", true);
td_2143 = Call(toD_32, V.Undef, GetK(GetC(R_1027, "tufts", ref _ic2153[1150]), i_2122), TM_2142);
Call(set_1085, V.Undef, el_2140, ((V)("d")), td_2143);
Call(set_1085, V.Undef, eb_2141, ((V)("d")), td_2143);
SetK((GetC(I_1023, "tuftMap", ref _ic2153[1151]) is var _t2169 && Truthy(_t2169) ? _t2169 : SetC(I_1023, "tuftMap", Arr(), ref _ic2153[1152])), i_2122, TM_2142);
if (Truthy((GetC(E_1028, "tuftsW", ref _ic2153[1153]) is var _t2170 && !Truthy(_t2170) ? _t2170 : GetK(GetC(E_1028, "tuftsW", ref _ic2153[1154]), i_2122)))) {
V Wt_2171 = default;
Wt_2171 = GetC(T_2121, "white", ref _ic2153[1155]);
Call(set_1085, V.Undef, GetK(GetC(E_1028, "tuftsW", ref _ic2153[1156]), i_2122), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2124, GetI(Wt_2171, 0)), Add(cy_2125, GetI(Wt_2171, 1)), GetI(Wt_2171, 2), GetI(Wt_2171, 2), ((V)(0D)), ((V)(10D))), TM_2142));
}
Hc_2144 = CallT(headT_1069, V.Undef, HX_1031, HY_1032);
dC_2145 = Hypot((ToNum(C0_2135.Get(0)) - ToNum(Hc_2144.Get(0))), (ToNum(C0_2135.Get(1)) - ToNum(Hc_2144.Get(1))));
tr_2146 = (GetC(T_2121, "r", ref _ic2153[1157]) is var _t2172 && Truthy(_t2172) ? _t2172 : ((V)(9.5)));
f_2147 = H417(((0.26 - ct_2139) / 0.52));
rho_2148 = ((dC_2145 - ToNum(tr_2146)) + ((f_2147 * 2D) * ToNum(tr_2146)));
Rg_2149 = 60D;
ky_2150 = (ToNum(SRY_1036) / ToNum(SR_1034));
Call(set_1085, V.Undef, GetC(el_2140, "_g", ref _ic2153[1158]), ((V)("cx")), ((V)(H423(ToNum(Hc_2144.Get(0))))));
Call(set_1085, V.Undef, GetC(el_2140, "_g", ref _ic2153[1159]), ((V)("cy")), ((V)(H423(ToNum(Hc_2144.Get(1))))));
Call(set_1085, V.Undef, GetC(el_2140, "_g", ref _ic2153[1160]), ((V)("gradientTransform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(ToNum(Hc_2144.Get(0)))).S(" ").N(H423(ToNum(Hc_2144.Get(1)))).S(") scale(1 ").V(InvokeC(((V)(ky_2150)), "toFixed", ref _mc2173[170], ((V)(4D)))).S(") translate(").N(H423((-ToNum(Hc_2144.Get(0))))).S(" ").N(H423((-ToNum(Hc_2144.Get(1))))).S(")").End())));
o1_2151 = ((f_2147 > 0.001) ? H419((rho_2148 / Rg_2149), 0D, 1D) : 0D);
InvokeC(GetI(GetC(el_2140, "_s", ref _ic2153[1161]), 0), "setAttribute", ref _mc2173[172], ((V)("offset")), InvokeC(((V)(o1_2151)), "toFixed", ref _mc2173[171], ((V)(4D))));
InvokeC(GetI(GetC(el_2140, "_s", ref _ic2153[1162]), 1), "setAttribute", ref _mc2173[174], ((V)("offset")), InvokeC(((V)(((f_2147 > 0.001) ? H419(((rho_2148 + 1.8) / Rg_2149), 0D, 1D) : 0D))), "toFixed", ref _mc2173[173], ((V)(4D))));
Call(set_1085, V.Undef, el_2140, ((V)("opacity")), ((V)(1D)));
Call(set_1085, V.Undef, eb_2141, ((V)("opacity")), ((V)(H423(H417(((ct_2139 + 0.95) / 0.25))))));
return default;
}, 2, "", true));
}
InvokeC((GetC(E_1028, "fx", ref _ic1110[1178]) is var _t2190 && Truthy(_t2190) ? _t2190 : Arr()), "forEach", ref _mc1343[176], Fn((V _arrowThis2182, int _argc2174, V el_2180, V i_2181, V _a2178, V _a2179, V[] _rest2175) => {
IC[] _ic2185 = _ic;
V fe_2183 = default;
V big_2184 = default;
fe_2183 = GetK(GetC(D_1026, "faceExtra", ref _ic2185[1164]), i_2181);
big_2184 = (GetC(R_1027, "fxBig", ref _ic2185[1165]) is var _t2186 && !Truthy(_t2186) ? _t2186 : GetK(GetC(R_1027, "fxBig", ref _ic2185[1166]), i_2181));
Call(set_1085, V.Undef, el_2180, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1027, "fx", ref _ic2185[1167]), i_2181), (Truthy(GetC(fe_2183, "gloss", ref _ic2185[1170])) ? headT_1069 : (Truthy(GetC(fe_2183, "hug", ref _ic2185[1169])) ? hugF_1082 : (Truthy((big_2184 is var _t2187 && !Truthy(_t2187) ? _t2187 : (!(Truthy(GetC(fe_2183, "sph", ref _ic2185[1168]))) ? V.True : V.False))) ? wrapF_1075 : face_1073)))));
Call(set_1085, V.Undef, el_2180, ((V)("opacity")), ((V)(H423((ToNum((GetC(fe_2183, "op", ref _ic2185[1171]) is var _t2188 && Truthy(_t2188) ? _t2188 : ((V)(1D)))) * ToNum((Truthy(GetC(fe_2183, "gloss", ref _ic2185[1177])) ? ((V)(1D)) : (Truthy(GetC(fe_2183, "hug", ref _ic2185[1176])) ? Call(zc_1077, V.Undef, HX_1031, GetI(GetK(GetC(R_1027, "fxC", ref _ic2185[1172]), i_2181), 1)) : (Truthy((big_2184 is var _t2189 && !Truthy(_t2189) ? _t2189 : (!(Truthy(GetC(fe_2183, "sph", ref _ic2185[1175]))) ? V.True : V.False))) ? ((V)(1D)) : Call(zc_1077, V.Undef, GetI(GetK(GetC(R_1027, "fxC", ref _ic2185[1173]), i_2181), 0), GetI(GetK(GetC(R_1027, "fxC", ref _ic2185[1174]), i_2181), 1)))))))))));
return default;
}, 2, "", true));
Call(set_1085, V.Undef, GetC(E_1028, "stripes", ref _ic1110[1179]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1027, "stripes", ref _ic1110[1180]), face_1073));
Call(set_1085, V.Undef, GetC(E_1028, "stripes", ref _ic1110[1181]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1077, V.Undef, ((V)(50D)), ((V)(21D))))))));
Call(set_1085, V.Undef, GetC(E_1028, "back", ref _ic1110[1182]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1027, "back", ref _ic1110[1183]), FnTup((V _arrowThis2199, int _argc2191, V x_2197, V y_2198, V _a2195, V _a2196, V[] _rest2192) => {
return CallT(sph_1071, V.Undef, x_2197, y_2198, ((V)("b")));
}, 2, "", true)));
Call(set_1085, V.Undef, GetC(E_1028, "back", ref _ic1110[1184]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1077, V.Undef, (Truthy(GetC(D_1026, "backAt", ref _ic1110[1186])) ? GetI(GetC(D_1026, "backAt", ref _ic1110[1185]), 0) : ((V)(50D))), (Truthy(GetC(D_1026, "backAt", ref _ic1110[1188])) ? GetI(GetC(D_1026, "backAt", ref _ic1110[1187]), 1) : ((V)(23D))), ((V)("b"))))))));
if (Truthy(GetC(E_1028, "snout", ref _ic1110[1189]))) {
V S0_2200 = default;
V la_2201 = default;
V lb_2202 = default;
V lc_2203 = default;
double dx_2204 = 0;
double dy_2205 = 0;
double q_2206 = 0;
V z0_2207 = default;
V pv_2208 = default;
V dep_2209 = default;
Tup C_2210 = default;
V ux_2211 = default;
V A_2212 = default;
double sv_2213 = 0;
double svv_2214 = 0;
V N0_2215 = default;
V nz_2216 = default;
double ny_2217 = 0;
Tup NC_2218 = default;
V na_2219 = default;
V nb_2220 = default;
V nc_2221 = default;
Tup HC_2222 = default;
S0_2200 = GetC(D_1026, "snout", ref _ic1110[1190]);
{ V _t2223 = GetC(S0_2200, "r", ref _ic1110[1191]);
{ V _t2224 = ListOf(_t2223);
{ V _t2225 = GetIdx(_t2224, 0D);
la_2201 = _t2225; }
{ V _t2226 = GetIdx(_t2224, 1D);
lb_2202 = _t2226; }
{ V _t2227 = GetIdx(_t2224, 2D);
lc_2203 = _t2227; }
} }
dx_2204 = (ToNum(GetI(GetC(S0_2200, "c", ref _ic1110[1192]), 0)) - ToNum(HX_1031));
dy_2205 = (ToNum(GetI(GetC(S0_2200, "c", ref _ic1110[1193]), 1)) - ToNum(HY_1032));
q_2206 = ((1D - Pow((dx_2204 / ToNum(SR_1034)), 2D)) - Pow((dy_2205 / ToNum(SRY_1036)), 2D));
z0_2207 = Add(((V)(((q_2206 > 0D) ? (ToNum(SR_1034) * System.Math.Sqrt(q_2206)) : 0D))), (GetC(S0_2200, "out", ref _ic1110[1194]) is var _t2228 && Truthy(_t2228) ? _t2228 : ((V)(0D))));
pv_2208 = FnTup((V _arrowThis2238, int _argc2229, V x_2235, V y_2236, V z_2237, V _a2234, V[] _rest2230) => {
double z1_2239 = 0;
z1_2239 = (((-ToNum(x_2235)) * syh_1049) + (ToNum(z_2237) * cyh_1048));
return new Tup(((V)(((ToNum(x_2235) * cyh_1048) + (ToNum(z_2237) * syh_1049)))), ((V)(((ToNum(y_2236) * cp_1050) - ((z1_2239 * sp_1051) * KY_1037)))));
return default;
}, 3, "", true);
dep_2209 = Fn((V _arrowThis2249, int _argc2240, V x_2246, V y_2247, V z_2248, V _a2245, V[] _rest2241) => {
double z1_2250 = 0;
z1_2250 = (((-ToNum(x_2246)) * syh_1049) + (ToNum(z_2248) * cyh_1048));
return ((V)((((ToNum(y_2247) * sp_1051) / KY_1037) + (z1_2250 * cp_1050))));
return default;
}, 3, "", true);
C_2210 = CallT(pv_2208, V.Undef, ((V)(dx_2204)), ((V)(dy_2205)), z0_2207);
ux_2211 = (GetC(S0_2200, "tilt", ref _ic1110[1195]) is var _t2251 && Truthy(_t2251) ? _t2251 : ((V)(0D)));
A_2212 = Arr(Call(pv_2208, V.Undef, la_2201, ((V)(0D)), ((V)(0D))), Call(pv_2208, V.Undef, ((V)(0D)), lb_2202, ((V)(0D))), Call(pv_2208, V.Undef, ((V)(0D)), ((V)((ToNum(lb_2202) * ToNum(ux_2211)))), lc_2203));
sv_2213 = H417((ToNum(Add(Call(dep_2209, V.Undef, ((V)(dx_2204)), ((V)(dy_2205)), z0_2207), ((V)(5D)))) / 4.5));
svv_2214 = sv_2213;
if (Truthy(GetC(S0_2200, "occlude", ref _ic1110[1196]))) {
V bk_2252 = default;
bk_2252 = (LtN(Call(dep_2209, V.Undef, ((V)(dx_2204)), ((V)(dy_2205)), z0_2207), 0D) ? V.True : V.False);
svv_2214 = 1D;
if (!SEq(bk_2252, GetC(I_1023, "snBk", ref _ic1110[1197]))) {
V els_2253 = default;
V hg_2254 = default;
SetC(I_1023, "snBk", bk_2252, ref _ic1110[1198]);
els_2253 = InvokeC(Arr(GetC(E_1028, "snoutJ", ref _ic1110[1200]), GetC(E_1028, "snout", ref _ic1110[1201]), GetC(E_1028, "snoutN", ref _ic1110[1202]), GetC(E_1028, "snoutH", ref _ic1110[1203])), "filter", ref _mc1343[177], GV("Boolean", ref _ic1110[1199]));
hg_2254 = GetC(GetC(E_1028, "skull", ref _ic1110[1204]), "parentNode", ref _ic1110[1205]);
if (Truthy((bk_2252 is var _t2255 && !Truthy(_t2255) ? _t2255 : (SEq(GetC(I_1023, "snAnchor", ref _ic1110[1206]), V.Undef) ? V.True : V.False)))) {
SetC(I_1023, "snAnchor", GetC(GetIdx(els_2253, (ToNum(GetLen(els_2253)) - 1D)), "nextSibling", ref _ic1110[1207]), ref _ic1110[1208]);
}
InvokeC(els_2253, "forEach", ref _mc1343[179], Fn((V _arrowThis2263, int _argc2256, V el_2262, V _a2259, V _a2260, V _a2261, V[] _rest2257) => {
MC[] _mc2266 = _mc;
IC[] _ic2264 = _ic;
return InvokeC(hg_2254, "insertBefore", ref _mc2266[178], el_2262, (Truthy(bk_2252) ? GetC(E_1028, "skull", ref _ic2264[1209]) : (GetC(I_1023, "snAnchor", ref _ic2264[1210]) is var _t2265 && Truthy(_t2265) ? _t2265 : V.Null)));
}, 1, "", true));
}
}
Call(set_1085, V.Undef, GetC(E_1028, "snout", ref _ic1110[1211]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_1031, C_2210.Get(0)), Add(HY_1032, C_2210.Get(1)), A_2212), headT_1069));
Call(set_1085, V.Undef, GetC(E_1028, "snout", ref _ic1110[1212]), ((V)("opacity")), ((V)(H423(svv_2214))));
if (Truthy(GetC(E_1028, "snoutJ", ref _ic1110[1213]))) {
V J_2267 = default;
V ja_2268 = default;
V jb_2269 = default;
V jc_2270 = default;
double op_2271 = 0;
Tup JC_2272 = default;
V jt_2273 = default;
J_2267 = GetC(S0_2200, "jaw", ref _ic1110[1214]);
{ V _t2274 = GetC(J_2267, "r", ref _ic1110[1215]);
{ V _t2275 = ListOf(_t2274);
{ V _t2276 = GetIdx(_t2275, 0D);
ja_2268 = _t2276; }
{ V _t2277 = GetIdx(_t2275, 1D);
jb_2269 = _t2277; }
{ V _t2278 = GetIdx(_t2275, 2D);
jc_2270 = _t2278; }
} }
op_2271 = H419(ToNum(GetC(P_1024, "open", ref _ic1110[1216])), 0D, 1D);
JC_2272 = CallT(pv_2208, V.Undef, ((V)(dx_2204)), ((V)(((dy_2205 + (ToNum(lb_2202) * 0.62)) + (op_2271 * ToNum((GetC(J_2267, "drop", ref _ic1110[1217]) is var _t2279 && Truthy(_t2279) ? _t2279 : ((V)(2.2)))))))), ((V)(((ToNum(z0_2207) - (ToNum(lc_2203) * 0.08)) - (op_2271 * 0.6)))));
jt_2273 = Add((GetC(J_2267, "tilt", ref _ic1110[1218]) is var _t2280 && Truthy(_t2280) ? _t2280 : ((V)(0D))), ((V)((op_2271 * ToNum((GetC(J_2267, "tiltOpen", ref _ic1110[1219]) is var _t2281 && Truthy(_t2281) ? _t2281 : ((V)(0.5))))))));
Call(set_1085, V.Undef, GetC(E_1028, "snoutJ", ref _ic1110[1220]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_1031, JC_2272.Get(0)), Add(HY_1032, JC_2272.Get(1)), Arr(Call(pv_2208, V.Undef, ja_2268, ((V)(0D)), ((V)(0D))), Call(pv_2208, V.Undef, ((V)(0D)), jb_2269, ((V)(0D))), Call(pv_2208, V.Undef, ((V)(0D)), ((V)((ToNum(jc_2270) * ToNum(jt_2273)))), jc_2270))), headT_1069));
Call(set_1085, V.Undef, GetC(E_1028, "snoutJ", ref _ic1110[1221]), ((V)("opacity")), ((V)(H423(svv_2214))));
}
N0_2215 = (GetC(S0_2200, "nose", ref _ic1110[1222]) is var _t2282 && Truthy(_t2282) ? _t2282 : Lit(ref _sh[18], _ln[18], Arr(((V)(2.5)), ((V)(2D)), ((V)(1.6)))));
nz_2216 = Add(z0_2207, ((V)((ToNum(lc_2203) * 0.9))));
ny_2217 = ((dy_2205 + ((ToNum(lb_2202) * ToNum(ux_2211)) * 0.9)) - (ToNum(lb_2202) * 0.12));
NC_2218 = CallT(pv_2208, V.Undef, ((V)(dx_2204)), ((V)(ny_2217)), nz_2216);
{ V _t2283 = GetC(N0_2215, "r", ref _ic1110[1223]);
{ V _t2284 = ListOf(_t2283);
{ V _t2285 = GetIdx(_t2284, 0D);
na_2219 = _t2285; }
{ V _t2286 = GetIdx(_t2284, 1D);
nb_2220 = _t2286; }
{ V _t2287 = GetIdx(_t2284, 2D);
nc_2221 = _t2287; }
} }
Call(set_1085, V.Undef, GetC(E_1028, "snoutN", ref _ic1110[1224]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_1031, NC_2218.Get(0)), Add(HY_1032, NC_2218.Get(1)), Arr(Call(pv_2208, V.Undef, na_2219, ((V)(0D)), ((V)(0D))), Call(pv_2208, V.Undef, ((V)(0D)), nb_2220, ((V)(0D))), Call(pv_2208, V.Undef, ((V)(0D)), ((V)(0D)), nc_2221))), headT_1069));
Call(set_1085, V.Undef, GetC(E_1028, "snoutN", ref _ic1110[1225]), ((V)("opacity")), ((V)(H423(svv_2214))));
HC_2222 = CallT(pv_2208, V.Undef, ((V)((dx_2204 - (ToNum(na_2219) * 0.35)))), ((V)((ny_2217 - (ToNum(nb_2220) * 0.4)))), Add(nz_2216, ((V)((ToNum(nc_2221) * 0.6)))));
Call(set_1085, V.Undef, GetC(E_1028, "snoutH", ref _ic1110[1226]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(HX_1031, HC_2222.Get(0)), Add(HY_1032, HC_2222.Get(1)), ((V)((ToNum(na_2219) * 0.32))), ((V)((ToNum(nb_2220) * 0.26))), ((V)(0D)), ((V)(6D))), headT_1069));
Call(set_1085, V.Undef, GetC(E_1028, "snoutH", ref _ic1110[1227]), ((V)("opacity")), ((V)(H423((Truthy(GetC(S0_2200, "occlude", ref _ic1110[1229])) ? (Truthy(GetC(I_1023, "snBk", ref _ic1110[1228])) ? 0D : (0.75 * H417((ToNum(Add(Call(dep_2209, V.Undef, ((V)(dx_2204)), ((V)(dy_2205)), z0_2207), ((V)(2D)))) / 4D)))) : (sv_2213 * 0.75))))));
SetC(GetC(I_1023, "W", ref _ic1110[1230]), "nose", Call(headT_1069, V.Undef, Add(HX_1031, NC_2218.Get(0)), Add(HY_1032, NC_2218.Get(1))), ref _ic1110[1231]);
}
NS0_1094 = (GetC(D_1026, "nose", ref _ic1110[1232]) is var _t2288 && Truthy(_t2288) ? _t2288 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))));
Call(set_1085, V.Undef, GetC(E_1028, "nose", ref _ic1110[1233]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1027, "nose", ref _ic1110[1234]), face_1073));
Call(set_1085, V.Undef, GetC(E_1028, "nose", ref _ic1110[1235]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1077, V.Undef, GetI(NS0_1094, 0), GetI(NS0_1094, 1)))))));
if (Truthy(GetC(E_1028, "noseHL", ref _ic1110[1236]))) {
Call(set_1085, V.Undef, GetC(E_1028, "noseHL", ref _ic1110[1237]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1027, "noseHL", ref _ic1110[1238]), face_1073));
Call(set_1085, V.Undef, GetC(E_1028, "noseHL", ref _ic1110[1239]), ((V)("opacity")), ((V)(H423((0.7 * ToNum(Call(zc_1077, V.Undef, GetI(NS0_1094, 0), GetI(NS0_1094, 1))))))));
}
sm_1095 = H419(ToNum(GetC(P_1024, "smile", ref _ic1110[1240])), 0D, 1D);
decal_1096 = Fn((V _arrowThis2298, int _argc2289, V F_2295, V cx_2296, V cy_2297, V _a2294, V[] _rest2290) => {
double e_2299 = 0;
double k_2300 = 0;
Tup C_2301 = default;
Tup a_2302 = default;
Tup b_2303 = default;
Tup c_2304 = default;
Tup d_2305 = default;
Tup h1_2306 = default;
Tup h2_2307 = default;
Tup h3_2308 = default;
Tup h4_2309 = default;
V mul_2310 = default;
V J_2311 = default;
V Hm_2312 = default;
V dt_2313 = default;
Tup m_2314 = default;
double e1_2315 = 0;
double f1_2316 = 0;
double g1_2317 = 0;
double k1_2318 = 0;
double q1_2319 = 0;
double q2_2320 = 0;
double a1_2321 = 0;
double a2_2322 = 0;
double th_2323 = 0;
double ph2_2324 = 0;
double s1_2325 = 0;
double s2_2326 = 0;
double cf_2327 = 0;
double sf_2328 = 0;
double ct_2329 = 0;
double st_2330 = 0;
Tup M_2331 = default;
e_2299 = 0.5;
k_2300 = (1D / (2D * e_2299));
C_2301 = CallT(F_2295, V.Undef, cx_2296, cy_2297);
a_2302 = CallT(F_2295, V.Undef, Add(cx_2296, ((V)(e_2299))), cy_2297);
b_2303 = CallT(F_2295, V.Undef, ((V)((ToNum(cx_2296) - e_2299))), cy_2297);
c_2304 = CallT(F_2295, V.Undef, cx_2296, Add(cy_2297, ((V)(e_2299))));
d_2305 = CallT(F_2295, V.Undef, cx_2296, ((V)((ToNum(cy_2297) - e_2299))));
h1_2306 = CallT(headT_1069, V.Undef, Add(cx_2296, ((V)(e_2299))), cy_2297);
h2_2307 = CallT(headT_1069, V.Undef, ((V)((ToNum(cx_2296) - e_2299))), cy_2297);
h3_2308 = CallT(headT_1069, V.Undef, cx_2296, Add(cy_2297, ((V)(e_2299))));
h4_2309 = CallT(headT_1069, V.Undef, cx_2296, ((V)((ToNum(cy_2297) - e_2299))));
mul_2310 = Fn((V _arrowThis2340, int _argc2332, V A_2338, V B_2339, V _a2336, V _a2337, V[] _rest2333) => {
return Arr(((V)(((ToNum(GetI(A_2338, 0)) * ToNum(GetI(B_2339, 0))) + (ToNum(GetI(A_2338, 1)) * ToNum(GetI(B_2339, 2)))))), ((V)(((ToNum(GetI(A_2338, 0)) * ToNum(GetI(B_2339, 1))) + (ToNum(GetI(A_2338, 1)) * ToNum(GetI(B_2339, 3)))))), ((V)(((ToNum(GetI(A_2338, 2)) * ToNum(GetI(B_2339, 0))) + (ToNum(GetI(A_2338, 3)) * ToNum(GetI(B_2339, 2)))))), ((V)(((ToNum(GetI(A_2338, 2)) * ToNum(GetI(B_2339, 1))) + (ToNum(GetI(A_2338, 3)) * ToNum(GetI(B_2339, 3)))))));
}, 2, "", true);
J_2311 = Arr(((V)(((ToNum(a_2302.Get(0)) - ToNum(b_2303.Get(0))) * k_2300))), ((V)(((ToNum(c_2304.Get(0)) - ToNum(d_2305.Get(0))) * k_2300))), ((V)(((ToNum(a_2302.Get(1)) - ToNum(b_2303.Get(1))) * k_2300))), ((V)(((ToNum(c_2304.Get(1)) - ToNum(d_2305.Get(1))) * k_2300))));
Hm_2312 = Arr(((V)(((ToNum(h1_2306.Get(0)) - ToNum(h2_2307.Get(0))) * k_2300))), ((V)(((ToNum(h3_2308.Get(0)) - ToNum(h4_2309.Get(0))) * k_2300))), ((V)(((ToNum(h1_2306.Get(1)) - ToNum(h2_2307.Get(1))) * k_2300))), ((V)(((ToNum(h3_2308.Get(1)) - ToNum(h4_2309.Get(1))) * k_2300))));
dt_2313 = (((V)(((ToNum(GetI(Hm_2312, 0)) * ToNum(GetI(Hm_2312, 3))) - (ToNum(GetI(Hm_2312, 1)) * ToNum(GetI(Hm_2312, 2)))))) is var _t2341 && Truthy(_t2341) ? _t2341 : ((V)(1D)));
m_2314 = CallT(mul_2310, V.Undef, Arr(((V)((ToNum(GetI(Hm_2312, 3)) / ToNum(dt_2313)))), ((V)(((-ToNum(GetI(Hm_2312, 1))) / ToNum(dt_2313)))), ((V)(((-ToNum(GetI(Hm_2312, 2))) / ToNum(dt_2313)))), ((V)((ToNum(GetI(Hm_2312, 0)) / ToNum(dt_2313))))), J_2311);
e1_2315 = (ToNum(Add(m_2314.Get(0), m_2314.Get(3))) / 2D);
f1_2316 = ((ToNum(m_2314.Get(0)) - ToNum(m_2314.Get(3))) / 2D);
g1_2317 = (ToNum(Add(m_2314.Get(2), m_2314.Get(1))) / 2D);
k1_2318 = ((ToNum(m_2314.Get(2)) - ToNum(m_2314.Get(1))) / 2D);
q1_2319 = Hypot(e1_2315, k1_2318);
q2_2320 = Hypot(f1_2316, g1_2317);
a1_2321 = FdLibm.Atan2(g1_2317, f1_2316);
a2_2322 = FdLibm.Atan2(k1_2318, e1_2315);
th_2323 = ((a2_2322 - a1_2321) / 2D);
ph2_2324 = ((a2_2322 + a1_2321) / 2D);
s1_2325 = Min((q1_2319 + q2_2320), 1D);
s2_2326 = (Sign((q1_2319 - q2_2320)) * Min(System.Math.Abs((q1_2319 - q2_2320)), 1D));
cf_2327 = FdLibm.Cos(ph2_2324);
sf_2328 = FdLibm.Sin(ph2_2324);
ct_2329 = FdLibm.Cos(th_2323);
st_2330 = FdLibm.Sin(th_2323);
M_2331 = CallT(mul_2310, V.Undef, Hm_2312, Call(mul_2310, V.Undef, Arr(((V)((cf_2327 * s1_2325))), ((V)(((-sf_2328) * s2_2326))), ((V)((sf_2328 * s1_2325))), ((V)((cf_2327 * s2_2326)))), Arr(((V)(ct_2329)), ((V)((-st_2330))), ((V)(st_2330)), ((V)(ct_2329)))));
return FnTup((V _arrowThis2350, int _argc2342, V x_2348, V y_2349, V _a2346, V _a2347, V[] _rest2343) => {
double u_2351 = 0;
double v_2352 = 0;
u_2351 = (ToNum(x_2348) - ToNum(cx_2296));
v_2352 = (ToNum(y_2349) - ToNum(cy_2297));
return new Tup(Add(Add(C_2301.Get(0), ((V)((ToNum(M_2331.Get(0)) * u_2351)))), ((V)((ToNum(M_2331.Get(1)) * v_2352)))), Add(Add(C_2301.Get(1), ((V)((ToNum(M_2331.Get(2)) * u_2351)))), ((V)((ToNum(M_2331.Get(3)) * v_2352)))));
return default;
}, 2, "", true);
return default;
}, 3, "", true);
CK_1097 = (GetC(D_1026, "cheekR", ref _ic1110[1241]) is var _t2353 && Truthy(_t2353) ? _t2353 : Arr(((V)(4D)), ((V)(2.6))));
InvokeC((GetC(D_1026, "cheeks", ref _ic1110[1247]) is var _t2370 && Truthy(_t2370) ? _t2370 : Arr(Arr(((V)(33D)), ((V)(56D))), Arr(((V)(67D)), ((V)(56D))))), "forEach", ref _mc1343[180], Fn((V _arrowThis2366, int _argc2354, V _a2356, V i_2360, V _a2358, V _a2359, V[] _rest2355) => {
IC[] _ic2369 = _ic;
double cy_2367 = 0;
double pk_2368 = 0;
V cx_2363 = default;
V cy0_2365 = default;
{ V _t2361 = ListOf(_a2356);
{ V _t2362 = GetIdx(_t2361, 0D);
cx_2363 = _t2362; }
{ V _t2364 = GetIdx(_t2361, 1D);
cy0_2365 = _t2364; }
}
cy_2367 = (ToNum(cy0_2365) - (sm_1095 * 0.6));
pk_2368 = (1D + (Max(0D, pf_1086) * 0.35));
Call(set_1085, V.Undef, GetK(GetC(E_1028, "cheeks", ref _ic2369[1242]), i_2360), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2363, ((V)((((Truthy(i_2360) ? 1D : (-1D)) * Max(0D, pf_1086)) * 1.2)))), ((V)(cy_2367)), ((V)(((ToNum(GetI(CK_1097, 0)) * (1D + (sm_1095 * 0.08))) * pk_2368))), ((V)((ToNum(GetI(CK_1097, 1)) * pk_2368))), ((V)(0D)), ((V)(8D))), (Truthy(GetC(D_1026, "hugCheeks", ref _ic2369[1243])) ? Call(decal_1096, V.Undef, hugF_1082, cx_2363, ((V)(cy_2367))) : face_1073)));
Call(set_1085, V.Undef, GetK(GetC(E_1028, "cheeks", ref _ic2369[1244]), i_2360), ((V)("opacity")), ((V)(H423((H419((((0.5 + (H419(ToNum(GetC(P_1024, "blush", ref _ic2369[1245])), 0D, 1D) * 0.45)) + (Max(0D, pf_1086) * 0.25)) + (rd_1089 * 0.3)), 0D, 1D) * ToNum(Call(zc_1077, V.Undef, (Truthy(GetC(D_1026, "hugCheeks", ref _ic2369[1246])) ? HX_1031 : cx_2363), ((V)(cy_2367)))))))));
return default;
}, 2, "", true));
ox_1098 = (ToNum(GetC(P_1024, "lx", ref _ic1110[1248])) * 2.6);
oy_1099 = (ToNum(GetC(P_1024, "ly", ref _ic1110[1249])) * 2.2);
ws_1100 = (1D + (H419(ToNum(GetC(P_1024, "wide", ref _ic1110[1250])), 0D, 1D) * 0.22));
h_1101 = H419(ToNum(GetC(P_1024, "hap", ref _ic1110[1251])), 0D, 1D);
qz_1102 = H419(ToNum(GetC(P_1024, "sqz", ref _ic1110[1252])), 0D, 1D);
cr_1103 = (H419(ToNum(GetC(P_1024, "cross", ref _ic1110[1253])), 0D, 1D) * 1.8);
ty_1104 = H419(ToNum(GetC(P_1024, "teary", ref _ic1110[1254])), 0D, 1D);
SetC(I_1023, "eyeW", Arr(), ref _ic1110[1255]);
InvokeC(GetC(D_1026, "eyes", ref _ic1110[1278]), "forEach", ref _mc1343[182], Fn((V _arrowThis2383, int _argc2371, V _a2373, V i_2377, V _a2375, V _a2376, V[] _rest2372) => {
MC[] _mc2419 = _mc;
IC[] _ic2397 = _ic;
double c_2384 = 0;
double dir_2385 = 0;
V cx_2386 = default;
double cy_2387 = 0;
double r_2388 = 0;
V o_2389 = default;
V face_2390 = default;
double sl_2391 = 0;
double @out_2392 = 0;
V eD_2393 = default;
double ha_2394 = 0;
double hk_2395 = 0;
double hd_2396 = 0;
V ex_2380 = default;
V ey_2382 = default;
{ V _t2378 = ListOf(_a2373);
{ V _t2379 = GetIdx(_t2378, 0D);
ex_2380 = _t2379; }
{ V _t2381 = GetIdx(_t2378, 1D);
ey_2382 = _t2381; }
}
c_2384 = (H419(Max(ToNum(GetC(P_1024, "close", ref _ic2397[1256])), ToNum((Truthy(i_2377) ? GetC(P_1024, "winkR", ref _ic2397[1257]) : GetC(P_1024, "winkL", ref _ic2397[1258])))), 0D, 1D) * (1D - H417((h_1101 * 1.6))));
dir_2385 = (Truthy(i_2377) ? (-1D) : 1D);
cx_2386 = Add(Add(ex_2380, ((V)(ox_1098))), ((V)((dir_2385 * cr_1103))));
cy_2387 = (ToNum(Add(ey_2382, ((V)(oy_1099)))) - (h_1101 * 0.8));
r_2388 = (ToNum(GetC(D_1026, "eyeR", ref _ic2397[1259])) * ws_1100);
o_2389 = GetK(GetC(E_1028, "eyes", ref _ic2397[1260]), i_2377);
face_2390 = (Truthy(((GetC(D_1026, "eyeDome", ref _ic2397[1262]) is var _t2398 && !Truthy(_t2398) ? _t2398 : GetC(I_1023, "tuftMap", ref _ic2397[1263])) is var _t2399 && !Truthy(_t2399) ? _t2399 : GetK(GetC(I_1023, "tuftMap", ref _ic2397[1264]), i_2377))) ? GetK(GetC(I_1023, "tuftMap", ref _ic2397[1261]), i_2377) : face0_1074);
sl_2391 = (H419(ToNum(GetC(P_1024, "sl", ref _ic2397[1265])), 0D, 1D) * 0.32);
@out_2392 = (Truthy(i_2377) ? 1D : (-1D));
eD_2393 = Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, cx_2386, ((V)(cy_2387)), ((V)(r_2388)), ((V)(r_2388)), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis2408, int _argc2400, V x_2406, V y_2407, V _a2404, V _a2405, V[] _rest2401) => {
double dy_2409 = 0;
double ce_2410 = 0;
V X_2411 = default;
double Y_2412 = 0;
dy_2409 = (ToNum(y_2407) - cy_2387);
ce_2410 = H419((c_2384 + (sl_2391 * (0.5 + (((0.5 * @out_2392) * (ToNum(x_2406) - ToNum(cx_2386))) / r_2388)))), 0D, 1D);
X_2411 = x_2406;
Y_2412 = (cy_2387 + (dy_2409 * ((dy_2409 < 0D) ? (1D - (2D * ce_2410)) : (1D - (2D * h_1101)))));
if ((qz_1102 > 0D)) {
double cu_2413 = 0;
double u_2414 = 0;
cu_2413 = H419(((ToNum(x_2406) - ToNum(cx_2386)) / r_2388), (-1D), 1D);
u_2414 = ((dir_2385 > 0D) ? ((cu_2413 + 1D) / 2D) : ((1D - cu_2413) / 2D));
X_2411 = Call(lerp_15, V.Undef, X_2411, Add(cx_2386, ((V)(((dir_2385 * ((-0.8) + (u_2414 * 1.4))) * r_2388)))), ((V)(qz_1102)));
Y_2412 = H2415(Y_2412, (cy_2387 + (((Sign(dy_2409) * (1D - u_2414)) * 0.6) * r_2388)), qz_1102);
}
return CallT(face_2390, V.Undef, X_2411, ((V)(Y_2412)));
return default;
}, 2, "", true));
Call(set_1085, V.Undef, GetC(o_2389, "e", ref _ic2397[1266]), ((V)("d")), eD_2393);
Call(set_1085, V.Undef, GetC(o_2389, "clip", ref _ic2397[1267]), ((V)("d")), eD_2393);
Call(set_1085, V.Undef, GetC(o_2389, "e", ref _ic2397[1268]), ((V)("stroke-width")), ((V)(H423((1.3 * Max(H417(((c_2384 - 0.5) / 0.45)), H417(((h_1101 - 0.5) / 0.45)), H417((qz_1102 * 1.6))))))));
ha_2394 = (((1D - H417(((c_2384 - 0.4) / 0.25))) * (1D - H417(((h_1101 - 0.12) / 0.3)))) * (1D - H417((qz_1102 * 2.5))));
hk_2395 = (ws_1100 * (1D + (ty_1104 * 0.4)));
hd_2396 = ((c_2384 * r_2388) * 0.7);
Call(set_1085, V.Undef, GetC(o_2389, "h1", ref _ic2397[1269]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, ((V)((ToNum(cx_2386) - (1.7 * ws_1100)))), ((V)(((cy_2387 - (1.9 * ws_1100)) + hd_2396))), ((V)((1.8 * hk_2395))), ((V)((1.8 * hk_2395))), ((V)(0D)), ((V)(6D))), face_2390));
Call(set_1085, V.Undef, GetC(o_2389, "h2", ref _ic2397[1270]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2386, ((V)((1.8 * ws_1100)))), ((V)((cy_2387 + (1.6 * ws_1100)))), ((V)((0.7 * hk_2395))), ((V)((0.7 * hk_2395))), ((V)(0D)), ((V)(6D))), face_2390));
Call(set_1085, V.Undef, GetC(o_2389, "tp", ref _ic2397[1271]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, cx_2386, ((V)((cy_2387 + (r_2388 * 0.8)))), ((V)(r_2388)), ((V)((r_2388 * 0.42))), ((V)(0D)), ((V)(8D))), face_2390));
Call(set_1085, V.Undef, GetC(o_2389, "tp", ref _ic2397[1272]), ((V)("opacity")), ((V)(H423((((ty_1104 * 0.85) * (1D - qz_1102)) * (1D - H417((c_2384 * 1.5))))))));
Call(set_1085, V.Undef, GetC(o_2389, "h1", ref _ic2397[1273]), ((V)("opacity")), ((V)(H423(ha_2394))));
Call(set_1085, V.Undef, GetC(o_2389, "h2", ref _ic2397[1274]), ((V)("opacity")), ((V)(H423((ha_2394 * 0.9)))));
Call(set_1085, V.Undef, GetC(o_2389, "g", ref _ic2397[1275]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1077, V.Undef, cx_2386, ((V)(cy_2387))))))));
PushC(GetC(I_1023, "eyeW", ref _ic2397[1276]), ref _mc2419[181], Call(face_2390, V.Undef, cx_2386, ((V)(cy_2387))));
SetK(GetC(I_1023, "W", ref _ic2397[1277]), ((V)((Truthy(i_2377) ? "eyeR" : "eyeL"))), Call(face_2390, V.Undef, cx_2386, ((V)(cy_2387))));
return default;
}, 2, "", true));
{
V MX0_2420 = default;
V MY0_2421 = default;
V MH0_2422 = default;
V mk0_2423 = default;
double op_2424 = 0;
double fr_2425 = 0;
double mw_2426 = 0;
double hw_2427 = 0;
V y0_2428 = default;
double d_2429 = 0;
double ym_2430 = 0;
V lip_2431 = default;
V mv_2432 = default;
double tg_2433 = 0;
{ V _t2434 = (GetC(D_1026, "mouth", ref _ic1110[1279]) is var _t2435 && Truthy(_t2435) ? _t2435 : Arr(((V)(50D)), ((V)(58D)), ((V)(3.5))));
{ V _t2436 = ListOf(_t2434);
{ V _t2437 = GetIdx(_t2436, 0D);
MX0_2420 = _t2437; }
{ V _t2438 = GetIdx(_t2436, 1D);
MY0_2421 = _t2438; }
{ V _t2439 = GetIdx(_t2436, 2D);
MH0_2422 = _t2439; }
} }
mk0_2423 = (!GetC(D_1026, "mouthD", ref _ic1110[1281]).IsNullish ? GetC(D_1026, "mouthD", ref _ic1110[1280]) : ((V)((ToNum(MH0_2422) / 3.5))));
op_2424 = H419(ToNum(GetC(P_1024, "open", ref _ic1110[1282])), 0D, 1D);
fr_2425 = H419(ToNum(GetC(P_1024, "frown", ref _ic1110[1283])), 0D, 1D);
mw_2426 = (ToNum(GetC(P_1024, "mw", ref _ic1110[1284])) * (1D + (sm_1095 * 0.12)));
hw_2427 = ((ToNum(MH0_2422) * mw_2426) * (1D + (op_2424 * 0.3)));
y0_2428 = Add(MY0_2421, ((V)(((((-sm_1095) * 0.5) + (fr_2425 * 1.3)) * ToNum(mk0_2423)))));
d_2429 = ((((2.3 * (1D + (sm_1095 * 0.45))) - (fr_2425 * 4D)) * (1D - (op_2424 * 0.55))) * ToNum(mk0_2423));
ym_2430 = (ToNum(MY0_2421) - ((fr_2425 * 0.2) * ToNum(mk0_2423)));
lip_2431 = ((V)((Truthy(GetC(D_1026, "mouthOne", ref _ic1110[1285])) ? JsStrBuf.Begin().S("M").N(H423((ToNum(MX0_2420) - hw_2427))).S(" ").N(H423(ToNum(y0_2428))).S(" Q").N(H423(ToNum(MX0_2420))).S(" ").N(H423(ToNum(Add(y0_2428, ((V)((d_2429 * 2.2))))))).S(" ").N(H423(ToNum(Add(MX0_2420, ((V)(hw_2427)))))).S(" ").N(H423(ToNum(y0_2428))).End() : JsStrBuf.Begin().S("M").N(H423((ToNum(MX0_2420) - hw_2427))).S(" ").N(H423(ToNum(y0_2428))).S(" Q").N(H423((ToNum(MX0_2420) - (hw_2427 / 2D)))).S(" ").N(H423(ToNum(Add(y0_2428, ((V)(d_2429)))))).S(" ").N(H423(ToNum(MX0_2420))).S(" ").N(H423(ym_2430)).S(" Q").N(H423(ToNum(Add(MX0_2420, ((V)((hw_2427 / 2D))))))).S(" ").N(H423((ym_2430 + d_2429))).S(" ").N(H423(ToNum(Add(MX0_2420, ((V)(hw_2427)))))).S(" ").N(H423(ToNum(y0_2428))).End())));
mv_2432 = Call(zc_1077, V.Undef, MX0_2420, MY0_2421);
Call(set_1085, V.Undef, GetC(E_1028, "mouth", ref _ic1110[1286]), ((V)("d")), Call(toD_32, V.Undef, Call(parsePath_26, V.Undef, lip_2431), face_1073));
Call(set_1085, V.Undef, GetC(E_1028, "mouth", ref _ic1110[1287]), ((V)("opacity")), ((V)(H423(ToNum(mv_2432)))));
if ((op_2424 > 0.03)) {
Call(set_1085, V.Undef, GetC(E_1028, "mopen", ref _ic1110[1288]), ((V)("d")), Call(toD_32, V.Undef, Call(parsePath_26, V.Undef, ((V)(JsStrBuf.Begin().V(lip_2431).S(" C").N(H423(ToNum(Add(MX0_2420, ((V)(hw_2427)))))).S(" ").N(H423(ToNum(Add(y0_2428, ((V)(((op_2424 * 8D) * ToNum(mk0_2423)))))))).S(" ").N(H423((ToNum(MX0_2420) - hw_2427))).S(" ").N(H423(ToNum(Add(y0_2428, ((V)(((op_2424 * 8D) * ToNum(mk0_2423)))))))).S(" ").N(H423((ToNum(MX0_2420) - hw_2427))).S(" ").N(H423(ToNum(y0_2428))).S("Z").End()))), face_1073));
Call(set_1085, V.Undef, GetC(E_1028, "tongue", ref _ic1110[1289]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, MX0_2420, Add(y0_2428, ((V)(((op_2424 * 4.2) * ToNum(mk0_2423))))), ((V)((((2.3 * op_2424) * mw_2426) * ToNum(mk0_2423)))), ((V)(((1.4 * op_2424) * ToNum(mk0_2423)))), ((V)(0D)), ((V)(8D))), face_1073));
Call(set_1085, V.Undef, GetC(E_1028, "mopen", ref _ic1110[1290]), ((V)("opacity")), ((V)(H423(ToNum(mv_2432)))));
Call(set_1085, V.Undef, GetC(E_1028, "tongue", ref _ic1110[1291]), ((V)("opacity")), ((V)(H423(ToNum(mv_2432)))));
} else {
Call(set_1085, V.Undef, GetC(E_1028, "mopen", ref _ic1110[1292]), ((V)("opacity")), ((V)(0D)));
Call(set_1085, V.Undef, GetC(E_1028, "tongue", ref _ic1110[1293]), ((V)("opacity")), ((V)(0D)));
}
tg_2433 = H419(ToNum(GetC(P_1024, "tongue", ref _ic1110[1294])), 0D, 1D);
Call(set_1085, V.Undef, GetC(E_1028, "tout", ref _ic1110[1295]), ((V)("opacity")), ((V)(H423((ToNum(mv_2432) * H417((tg_2433 * 3D)))))));
if ((tg_2433 > 0.02)) {
Call(set_1085, V.Undef, GetC(E_1028, "tout", ref _ic1110[1296]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, MX0_2420, Add(y0_2428, ((V)(((1.3 + (tg_2433 * 1.9)) * ToNum(mk0_2423))))), ((V)(((2.2 * (1D + (tg_2433 * 0.15))) * ToNum(mk0_2423)))), ((V)(((1D + (tg_2433 * 1.7)) * ToNum(mk0_2423)))), ((V)(0D)), ((V)(8D))), face_1073));
}
}
{
V M0_2440 = default;
V N0_2441 = default;
M0_2440 = (GetC(D_1026, "mouth", ref _ic1110[1297]) is var _t2442 && Truthy(_t2442) ? _t2442 : Arr(((V)(50D)), ((V)(58D))));
N0_2441 = (GetC(D_1026, "nose", ref _ic1110[1298]) is var _t2443 && Truthy(_t2443) ? _t2443 : Arr(((V)(50D)), ((V)(54D))));
SetC(GetC(I_1023, "W", ref _ic1110[1299]), "mouth", Call(face_1073, V.Undef, GetI(M0_2440, 0), GetI(M0_2440, 1)), ref _ic1110[1300]);
if (!(Truthy(GetC(D_1026, "snout", ref _ic1110[1301])))) {
SetC(GetC(I_1023, "W", ref _ic1110[1302]), "nose", Call(face_1073, V.Undef, GetI(N0_2441, 0), GetI(N0_2441, 1)), ref _ic1110[1303]);
}
}
SetC(GetC(I_1023, "W", ref _ic1110[1304]), "body", Call(glob_1063, V.Undef, ((V)(50D)), ((V)(78D))), ref _ic1110[1305]);
SetC(GetC(I_1023, "W", ref _ic1110[1306]), "belly", Call(glob_1063, V.Undef, ((V)(50D)), ((V)(83D))), ref _ic1110[1307]);
SetC(GetC(I_1023, "W", ref _ic1110[1308]), "sideL", Call(glob_1063, V.Undef, ((V)(30D)), ((V)(78D))), ref _ic1110[1309]);
SetC(GetC(I_1023, "W", ref _ic1110[1310]), "sideR", Call(glob_1063, V.Undef, ((V)(70D)), ((V)(78D))), ref _ic1110[1311]);
wk_1105 = H419(ToNum((GetC(P_1024, "wsk", ref _ic1110[1312]) is var _t2444 && Truthy(_t2444) ? _t2444 : ((V)(0D)))), 0D, 1D);
wFold_1106 = Fn((V _arrowThis2453, int _argc2445, V w_2451, V sg_2452, V _a2449, V _a2450, V[] _rest2446) => {
MC[] _mc2484 = _mc;
IC[] _ic2459 = _ic;
V r0_2454 = default;
double a_2455 = 0;
double ca_2456 = 0;
double sa_2457 = 0;
double k_2458 = 0;
r0_2454 = GetI(GetC(GetI(w_2451, 0), "p", ref _ic2459[1313]), 0);
a_2455 = ((0.34 * wk_1105) * ToNum(sg_2452));
ca_2456 = FdLibm.Cos(a_2455);
sa_2457 = FdLibm.Sin(a_2455);
k_2458 = (1D - (0.5 * wk_1105));
return InvokeC(w_2451, "map", ref _mc2484[184], Fn((V _arrowThis2467, int _argc2460, V g_2466, V _a2463, V _a2464, V _a2465, V[] _rest2461) => {
MC[] _mc2483 = _mc;
IC[] _ic2468 = _ic;
return (SEqS(GetC(g_2466, "c", ref _ic2468[1316]), "Z") ? g_2466 : Lit(ref _sh[19], _ln[19], GetC(g_2466, "c", ref _ic2468[1314]), InvokeC(GetC(g_2466, "p", ref _ic2468[1315]), "map", ref _mc2483[183], FnTup((V _arrowThis2480, int _argc2469, V _a2471, V _a2472, V _a2473, V _a2474, V[] _rest2470) => {
double dx_2481 = 0;
double dy_2482 = 0;
V x_2477 = default;
V y_2479 = default;
{ V _t2475 = ListOf(_a2471);
{ V _t2476 = GetIdx(_t2475, 0D);
x_2477 = _t2476; }
{ V _t2478 = GetIdx(_t2475, 1D);
y_2479 = _t2478; }
}
dx_2481 = ((ToNum(x_2477) - ToNum(GetI(r0_2454, 0))) * k_2458);
dy_2482 = ((ToNum(y_2479) - ToNum(GetI(r0_2454, 1))) * k_2458);
return new Tup(((V)((ToNum(Add(GetI(r0_2454, 0), ((V)((dx_2481 * ca_2456))))) - (dy_2482 * sa_2457)))), Add(Add(GetI(r0_2454, 1), ((V)((dx_2481 * sa_2457)))), ((V)((dy_2482 * ca_2456)))));
return default;
}, 1, "", true))));
}, 1, "", true));
return default;
}, 2, "", true);
InvokeC(GetC(R_1027, "wh", ref _ic1110[1319]), "forEach", ref _mc1343[185], Fn((V _arrowThis2493, int _argc2485, V w_2491, V i_2492, V _a2489, V _a2490, V[] _rest2486) => {
IC[] _ic2496 = _ic;
double sd_2494 = 0;
double far_2495 = 0;
sd_2494 = (LtN(i_2492, 2D) ? (-1D) : 1D);
far_2495 = (1D - H417((((syh_1049 * sd_2494) - 0.06) / 0.22)));
Call(set_1085, V.Undef, GetK(GetC(E_1028, "wh", ref _ic2496[1317]), i_2492), ((V)("d")), Call(toD_32, V.Undef, ((wk_1105 > 0.01) ? Call(wFold_1106, V.Undef, w_2491, ((V)(((SEqN(i_2492, 0D) || SEqN(i_2492, 3D)) ? 1D : (-1D))))) : w_2491), face_1073));
Call(set_1085, V.Undef, GetK(GetC(E_1028, "wh", ref _ic2496[1318]), i_2492), ((V)("opacity")), ((V)(H423(((0.8 * ToNum(Call(zc_1077, V.Undef, ((V)((LtN(i_2492, 2D) ? 36D : 64D))), ((V)(56D))))) * far_2495)))));
return default;
}, 2, "", true));
if (Truthy((GetC(E_1028, "spots3", ref _ic1110[1320]) is var _t2497 && !Truthy(_t2497) ? _t2497 : GetC(D_1026, "body3", ref _ic1110[1321])))) {
V bx_2498 = default;
V by_2499 = default;
V bz_2500 = default;
V brx_2501 = default;
V bry_2502 = default;
V brz_2503 = default;
double t3_2504 = 0;
double c3_2505 = 0;
double s3_2506 = 0;
JsStrBuf dd_2507 = null;
{ V _t2508 = GetC(GetC(D_1026, "body3", ref _ic1110[1322]), "c", ref _ic1110[1323]);
{ V _t2509 = ListOf(_t2508);
{ V _t2510 = GetIdx(_t2509, 0D);
bx_2498 = _t2510; }
{ V _t2511 = GetIdx(_t2509, 1D);
by_2499 = _t2511; }
{ V _t2512 = GetIdx(_t2509, 2D);
bz_2500 = _t2512; }
} }
{ V _t2513 = GetC(GetC(D_1026, "body3", ref _ic1110[1324]), "r", ref _ic1110[1325]);
{ V _t2514 = ListOf(_t2513);
{ V _t2515 = GetIdx(_t2514, 0D);
brx_2501 = _t2515; }
{ V _t2516 = GetIdx(_t2514, 1D);
bry_2502 = _t2516; }
{ V _t2517 = GetIdx(_t2514, 2D);
brz_2503 = _t2517; }
} }
t3_2504 = (ToNum((GetC(GetC(D_1026, "body3", ref _ic1110[1326]), "tilt", ref _ic1110[1327]) is var _t2518 && Truthy(_t2518) ? _t2518 : ((V)(0D)))) * D2R_11);
c3_2505 = FdLibm.Cos(t3_2504);
s3_2506 = FdLibm.Sin(t3_2504);
dd_2507 = new JsStrBuf("");
InvokeC(GetC(GetC(D_1026, "spots3", ref _ic1110[1328]), "pts", ref _ic1110[1329]), "forEach", ref _mc1343[187], Fn((V _arrowThis2532, int _argc2519, V _a2521, V _a2522, V _a2523, V _a2524, V[] _rest2520) => {
MC[] _mc2565 = _mc;
double A_2533 = 0;
double B_2534 = 0;
double lx_2535 = 0;
double ly_2536 = 0;
double lz_2537 = 0;
double X_2538 = 0;
double Y_2539 = 0;
double Z_2540 = 0;
double nlx_2541 = 0;
double nly_2542 = 0;
double nlz_2543 = 0;
double NX_2544 = 0;
double NY_2545 = 0;
double NZ_2546 = 0;
V NL_2547 = default;
double fz_2548 = 0;
double sx_2549 = 0;
V sy_2550 = default;
double nxs_2551 = 0;
double nys_2552 = 0;
V nl_2553 = default;
double ux_2554 = 0;
double uy_2555 = 0;
double mn_2556 = 0;
V pts_2557 = default;
V a_2527 = default;
V b_2529 = default;
V r_2531 = default;
{ V _t2525 = ListOf(_a2521);
{ V _t2526 = GetIdx(_t2525, 0D);
a_2527 = _t2526; }
{ V _t2528 = GetIdx(_t2525, 1D);
b_2529 = _t2528; }
{ V _t2530 = GetIdx(_t2525, 2D);
r_2531 = _t2530; }
}
A_2533 = (ToNum(a_2527) * D2R_11);
B_2534 = (ToNum(b_2529) * D2R_11);
lx_2535 = ((ToNum(brx_2501) * FdLibm.Cos(B_2534)) * FdLibm.Sin(A_2533));
ly_2536 = ((-ToNum(bry_2502)) * FdLibm.Sin(B_2534));
lz_2537 = ((ToNum(brz_2503) * FdLibm.Cos(B_2534)) * FdLibm.Cos(A_2533));
X_2538 = lx_2535;
Y_2539 = ((ly_2536 * c3_2505) - (lz_2537 * s3_2506));
Z_2540 = ((ly_2536 * s3_2506) + (lz_2537 * c3_2505));
nlx_2541 = (lx_2535 / (ToNum(brx_2501) * ToNum(brx_2501)));
nly_2542 = (ly_2536 / (ToNum(bry_2502) * ToNum(bry_2502)));
nlz_2543 = (lz_2537 / (ToNum(brz_2503) * ToNum(brz_2503)));
NX_2544 = nlx_2541;
NY_2545 = ((nly_2542 * c3_2505) - (nlz_2543 * s3_2506));
NZ_2546 = ((nly_2542 * s3_2506) + (nlz_2543 * c3_2505));
NL_2547 = (((V)(Hypot(NX_2544, NY_2545, NZ_2546))) is var _t2558 && Truthy(_t2558) ? _t2558 : ((V)(1D)));
fz_2548 = ((((-NX_2544) * syb_1047) + (NZ_2546 * cyb_1046)) / ToNum(NL_2547));
if ((fz_2548 < 0.06)) {
return default;
}
sx_2549 = ((50D + ((ToNum(Add(bx_2498, ((V)(X_2538)))) - 50D) * cyb_1046)) + (ToNum(Add(bz_2500, ((V)(Z_2540)))) * syb_1047));
sy_2550 = Add(by_2499, ((V)(Y_2539)));
nxs_2551 = ((NX_2544 * cyb_1046) + (NZ_2546 * syb_1047));
nys_2552 = NY_2545;
nl_2553 = (((V)(Hypot(nxs_2551, nys_2552))) is var _t2559 && Truthy(_t2559) ? _t2559 : ((V)(1D)));
ux_2554 = (nxs_2551 / ToNum(nl_2553));
uy_2555 = (nys_2552 / ToNum(nl_2553));
mn_2556 = (ToNum(r_2531) * fz_2548);
pts_2557 = Arr();
{
double k_2560 = 0;
k_2560 = 0D;
while (true) {
if (!((k_2560 < 10D))) break;
double t_2562 = 0;
double c_2563 = 0;
double s_2564 = 0;
t_2562 = ((k_2560 / 10D) * TAU_12);
c_2563 = FdLibm.Cos(t_2562);
s_2564 = FdLibm.Sin(t_2562);
PushC(pts_2557, ref _mc2565[186], Call(glob_1063, V.Undef, ((V)(((sx_2549 - ((uy_2555 * ToNum(r_2531)) * c_2563)) + ((ux_2554 * mn_2556) * s_2564)))), Add(Add(sy_2550, ((V)(((ux_2554 * ToNum(r_2531)) * c_2563)))), ((V)(((uy_2555 * mn_2556) * s_2564))))));
k_2560++;
}
}
dd_2507.V(Call(closedD_36, V.Undef, pts_2557));
return default;
}, 1, "", true));
Call(set_1085, V.Undef, GetC(E_1028, "spots3", ref _ic1110[1330]), ((V)("d")), (((V)(dd_2507.Str)) is var _t2566 && Truthy(_t2566) ? _t2566 : ((V)("M0 0"))));
}
if (Truthy(((GetC(E_1028, "belly", ref _ic1110[1331]) is var _t2567 && !Truthy(_t2567) ? _t2567 : GetC(D_1026, "body3", ref _ic1110[1332])) is var _t2568 && !Truthy(_t2568) ? _t2568 : GetC(D_1026, "belly", ref _ic1110[1333])))) {
V bx_2569 = default;
V by_2570 = default;
V bz_2571 = default;
V brx_2572 = default;
V bry_2573 = default;
V brz_2574 = default;
V bf_2575 = default;
{ V _t2576 = GetC(GetC(D_1026, "body3", ref _ic1110[1334]), "c", ref _ic1110[1335]);
{ V _t2577 = ListOf(_t2576);
{ V _t2578 = GetIdx(_t2577, 0D);
bx_2569 = _t2578; }
{ V _t2579 = GetIdx(_t2577, 1D);
by_2570 = _t2579; }
{ V _t2580 = GetIdx(_t2577, 2D);
bz_2571 = _t2580; }
} }
{ V _t2581 = GetC(GetC(D_1026, "body3", ref _ic1110[1336]), "r", ref _ic1110[1337]);
{ V _t2582 = ListOf(_t2581);
{ V _t2583 = GetIdx(_t2582, 0D);
brx_2572 = _t2583; }
{ V _t2584 = GetIdx(_t2582, 1D);
bry_2573 = _t2584; }
{ V _t2585 = GetIdx(_t2582, 2D);
brz_2574 = _t2585; }
} }
bf_2575 = FnTup((V _arrowThis2594, int _argc2586, V x_2592, V y_2593, V _a2590, V _a2591, V[] _rest2587) => {
double dx_2595 = 0;
double v_2596 = 0;
double cw_2597 = 0;
double w_2598 = 0;
double dd_2599 = 0;
double q_2600 = 0;
V z_2601 = default;
double rim_2602 = 0;
double Xc_2603 = 0;
dx_2595 = (ToNum(x_2592) - ToNum(bx_2569));
v_2596 = H419(((ToNum(y_2593) - ToNum(by_2570)) / ToNum(bry_2573)), (-0.98), 0.98);
cw_2597 = System.Math.Sqrt((1D - (v_2596 * v_2596)));
w_2598 = (ToNum(brx_2572) * cw_2597);
dd_2599 = (ToNum(brz_2574) * cw_2597);
q_2600 = (1D - ((dx_2595 / w_2598) * (dx_2595 / w_2598)));
z_2601 = Add(bz_2571, ((V)((dd_2599 * System.Math.Sqrt(Max(0D, q_2600))))));
rim_2602 = Hypot((w_2598 * cyb_1046), (dd_2599 * syb_1047));
Xc_2603 = (ToNum(bz_2571) * syb_1047);
return CallT(glob_1063, V.Undef, ((V)((50D + H419(((dx_2595 * cyb_1046) + (ToNum(z_2601) * syb_1047)), (Xc_2603 - rim_2602), (Xc_2603 + rim_2602))))), y_2593);
return default;
}, 2, "", true);
Call(set_1085, V.Undef, GetC(E_1028, "belly", ref _ic1110[1338]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC((GetC(R_1027, "bellyP", ref _ic1110[1339]) is var _t2612 && Truthy(_t2612) ? _t2612 : SetC(R_1027, "bellyP", InvokeC(Call(flat_34, V.Undef, GetC(R_1027, "belly", ref _ic1110[1340]), ((V)(4D))), "slice", ref _mc1343[188], ((V)(0D)), ((V)((-1D)))), ref _ic1110[1341])), "map", ref _mc1343[189], FnTup((V _arrowThis2611, int _argc2604, V p_2610, V _a2607, V _a2608, V _a2609, V[] _rest2605) => {
return CallT(bf_2575, V.Undef, GetI(p_2610, 0), GetI(p_2610, 1));
}, 1, "", true))));
Call(set_1085, V.Undef, GetC(E_1028, "belly", ref _ic1110[1342]), ((V)("opacity")), ((V)(H423(H417(((cyb_1046 - 0.15) / 0.45))))));
} else {
if (Truthy(GetC(E_1028, "belly", ref _ic1110[1343]))) {
if (Truthy((GetC(D_1026, "bellyTurn", ref _ic1110[1344]) is var _t2613 && !Truthy(_t2613) ? _t2613 : GetC(D_1026, "belly", ref _ic1110[1345])))) {
V BX_2614 = default;
V BY_2615 = default;
V BW_2616 = default;
V BH_2617 = default;
V bf_2618 = default;
{ V _t2619 = GetC(D_1026, "body", ref _ic1110[1346]);
{ V _t2620 = ListOf(_t2619);
{ V _t2621 = GetIdx(_t2620, 0D);
BX_2614 = _t2621; }
{ V _t2622 = GetIdx(_t2620, 1D);
BY_2615 = _t2622; }
{ V _t2623 = GetIdx(_t2620, 2D);
BW_2616 = _t2623; }
{ V _t2624 = GetIdx(_t2620, 3D);
BH_2617 = _t2624; }
} }
bf_2618 = FnTup((V _arrowThis2633, int _argc2625, V x_2631, V y_2632, V _a2629, V _a2630, V[] _rest2626) => {
double dx_2634 = 0;
double v_2635 = 0;
double w_2636 = 0;
double wc_2637 = 0;
double q_2638 = 0;
double z_2639 = 0;
double X_2640 = 0;
dx_2634 = (ToNum(x_2631) - ToNum(BX_2614));
v_2635 = H419(((ToNum(y_2632) - ToNum(BY_2615)) / ToNum(BH_2617)), (-1D), 1D);
w_2636 = (ToNum(BW_2616) * System.Math.Sqrt((1D - (v_2635 * v_2635))));
wc_2637 = (ToNum(BW_2616) * System.Math.Sqrt((1D - ((v_2635 * v_2635) * 0.36))));
q_2638 = ((wc_2637 * wc_2637) - (dx_2634 * dx_2634));
z_2639 = ((q_2638 > 0D) ? System.Math.Sqrt(q_2638) : 0D);
X_2640 = ((dx_2634 * cyb_1046) + (z_2639 * syb_1047));
if (((((-dx_2634) * syb_1047) + (z_2639 * cyb_1046)) < 0D)) {
X_2640 = (((X_2640 < 0D) ? (-1D) : 1D) * wc_2637);
}
return CallT(glob_1063, V.Undef, Add(BX_2614, ((V)(H419(X_2640, (-w_2636), w_2636)))), y_2632);
return default;
}, 2, "", true);
Call(set_1085, V.Undef, GetC(E_1028, "belly", ref _ic1110[1347]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC((GetC(R_1027, "bellyP", ref _ic1110[1348]) is var _t2649 && Truthy(_t2649) ? _t2649 : SetC(R_1027, "bellyP", InvokeC(Call(flat_34, V.Undef, GetC(R_1027, "belly", ref _ic1110[1349]), ((V)(4D))), "slice", ref _mc1343[190], ((V)(0D)), ((V)((-1D)))), ref _ic1110[1350])), "map", ref _mc1343[191], FnTup((V _arrowThis2648, int _argc2641, V p_2647, V _a2644, V _a2645, V _a2646, V[] _rest2642) => {
return CallT(bf_2618, V.Undef, GetI(p_2647, 0), GetI(p_2647, 1));
}, 1, "", true))));
Call(set_1085, V.Undef, GetC(E_1028, "belly", ref _ic1110[1351]), ((V)("opacity")), ((V)(H423(H417(((cyb_1046 + 0.3) / 0.4))))));
} else {
Call(set_1085, V.Undef, GetC(E_1028, "belly", ref _ic1110[1352]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1027, "belly", ref _ic1110[1353]), glob_1063));
}
}
}
if (Truthy(GetC(E_1028, "coat", ref _ic1110[1354]))) {
V K_2650 = default;
V ed_2651 = default;
V ld_2652 = default;
V p2s_2653 = default;
double br_2654 = 0;
V LA_2655 = default;
double gl_2656 = 0;
V PJ_2657 = default;
V SM2_2658 = default;
JsStrBuf mB_2659 = null;
JsStrBuf mBF_2660 = null;
JsStrBuf mHF_2661 = null;
V LS_2662 = default;
V cS_2663 = default;
V f_2664 = default;
V put_2665 = default;
K_2650 = GetC(R_1027, "coat", ref _ic1110[1355]);
ed_2651 = (GetC(I_1023, "ed", ref _ic1110[1356]) is var _t2666 && Truthy(_t2666) ? _t2666 : ((V)(0D)));
ld_2652 = (GetC(I_1023, "ld", ref _ic1110[1357]) is var _t2667 && Truthy(_t2667) ? _t2667 : ((V)(0D)));
p2s_2653 = Fn((V _arrowThis2675, int _argc2668, V q_2674, V _a2671, V _a2672, V _a2673, V[] _rest2669) => {
return ((V)(JsStrBuf.Begin().N(H423(ToNum(GetI(q_2674, 0)))).S(" ").N(H423(ToNum(GetI(q_2674, 1)))).End()));
}, 1, "", true);
br_2654 = H419(Max(ToNum((GetC(P_1024, "bristle", ref _ic1110[1358]) is var _t2676 && Truthy(_t2676) ? _t2676 : ((V)(0D)))), (H419(ToNum(GetC(P_1024, "wide", ref _ic1110[1359])), 0D, 1D) * 0.85), (H417((((-ToNum(GetC(P_1024, "pitch", ref _ic1110[1360]))) - 0.3) / 0.25)) * H417(((sq_1057 - 0.08) / 0.06)))), 0D, 1D);
LA_2655 = InvokeC(GetC(K_2650, "lay", ref _ic1110[1362]), "map", ref _mc1343[192], Fn((V _arrowThis2685, int _argc2677, V v_2683, V j_2684, V _a2681, V _a2682, V[] _rest2678) => {
IC[] _ic2686 = _ic;
return Add(v_2683, ((V)(((ToNum(GetK(GetC(K_2650, "layUp", ref _ic2686[1361]), j_2684)) - ToNum(v_2683)) * br_2654))));
}, 2, "", true));
gl_2656 = (1D + (br_2654 * 0.22));
PJ_2657 = FnTup((V _arrowThis2695, int _argc2687, V p_2693, V w_2694, V _a2691, V _a2692, V[] _rest2688) => {
V B_2696 = default;
V zb_2697 = default;
V A_2698 = default;
V za_2699 = default;
B_2696 = Call(byw_1083, V.Undef, GetI(p_2693, 0), GetI(p_2693, 1), GetI(p_2693, 2));
zb_2697 = Call(bywZ_1084, V.Undef, GetI(p_2693, 0), GetI(p_2693, 2));
if (LeN(w_2694, 0.002)) {
return new Tup(B_2696, zb_2697);
}
A_2698 = Call(sph_1071, V.Undef, GetI(p_2693, 0), GetI(p_2693, 1), GetI(p_2693, 2));
za_2699 = Call(sphZ_1072, V.Undef, GetI(p_2693, 0), GetI(p_2693, 1), GetI(p_2693, 2));
if (GeN(w_2694, 0.998)) {
return new Tup(A_2698, za_2699);
}
return new Tup(Arr(Add(GetI(B_2696, 0), ((V)(((ToNum(GetI(A_2698, 0)) - ToNum(GetI(B_2696, 0))) * ToNum(w_2694))))), Add(GetI(B_2696, 1), ((V)(((ToNum(GetI(A_2698, 1)) - ToNum(GetI(B_2696, 1))) * ToNum(w_2694)))))), Add(zb_2697, ((V)(((ToNum(za_2699) - ToNum(zb_2697)) * ToNum(w_2694))))));
return default;
}, 2, "", true);
SM2_2658 = InvokeC(GetC(K_2650, "mesh", ref _ic1110[1366]), "map", ref _mc1343[194], Fn((V _arrowThis2707, int _argc2700, V row_2706, V _a2703, V _a2704, V _a2705, V[] _rest2701) => {
MC[] _mc2720 = _mc;
return InvokeC(row_2706, "map", ref _mc2720[193], Fn((V _arrowThis2715, int _argc2708, V v_2714, V _a2711, V _a2712, V _a2713, V[] _rest2709) => {
IC[] _ic2719 = _ic;
V q_2716 = default;
V z_2717 = default;
{ Tup _t2718 = CallT(PJ_2657, V.Undef, GetC(v_2714, "p", ref _ic2719[1363]), GetC(v_2714, "w", ref _ic2719[1364])).Listed();
q_2716 = _t2718.Get(0);
z_2717 = _t2718.Get(1);
}
return Lit(ref _sh[20], _ln[20], q_2716, z_2717, GetC(v_2714, "w", ref _ic2719[1365]));
return default;
}, 1, "", true));
}, 1, "", true));
mB_2659 = JsStrBuf.Local("");
mBF_2660 = JsStrBuf.Local("");
mHF_2661 = JsStrBuf.Local("");
{
double r_2721 = 0;
r_2721 = 0D;
while (true) {
if (!((r_2721 < (ToNum(GetLen(SM2_2658)) - 1D)))) break;
{
double i_2723 = 0;
i_2723 = 0D;
while (true) {
if (!(Lt(((V)(i_2723)), GetLen(GetIdx(SM2_2658, r_2721))))) break;
double i2_2725 = 0;
V c_2726 = default;
V w_2727 = default;
double ar_2728 = 0;
V d_2729 = default;
i2_2725 = ((i_2723 + 1D) % ToNum(GetLen(GetIdx(SM2_2658, r_2721))));
c_2726 = Arr(GetIdx(GetIdx(SM2_2658, r_2721), i_2723), GetIdx(GetIdx(SM2_2658, r_2721), i2_2725), GetIdx(GetIdx(SM2_2658, (r_2721 + 1D)), i2_2725), GetIdx(GetIdx(SM2_2658, (r_2721 + 1D)), i_2723));
w_2727 = InvokeC(c_2726, "map", ref _mc1343[195], Fn((V _arrowThis2737, int _argc2730, V o_2736, V _a2733, V _a2734, V _a2735, V[] _rest2731) => {
IC[] _ic2738 = _ic;
return GetC(o_2736, "q", ref _ic2738[1367]);
}, 1, "", true));
ar_2728 = 0D;
{
double k_2739 = 0;
k_2739 = 0D;
while (true) {
if (!((k_2739 < 4D))) break;
V A_2741 = default;
V B_2742 = default;
A_2741 = GetIdx(w_2727, k_2739);
B_2742 = GetIdx(w_2727, ((k_2739 + 1D) % 4D));
ar_2728 = (ar_2728 + ((ToNum(GetI(A_2741, 0)) * ToNum(GetI(B_2742, 1))) - (ToNum(GetI(B_2742, 0)) * ToNum(GetI(A_2741, 1)))));
k_2739++;
}
}
if ((ar_2728 < 0D)) {
InvokeC(w_2727, "reverse", ref _mc1343[196]);
}
d_2729 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2727, "map", ref _mc1343[197], p2s_2653), "join", ref _mc1343[198], ((V)(" L")))).S("Z").End()));
if (((ToNum(Add(Add(Add(GetC(GetI(c_2726, 0), "z", ref _ic1110[1368]), GetC(GetI(c_2726, 1), "z", ref _ic1110[1369])), GetC(GetI(c_2726, 2), "z", ref _ic1110[1370])), GetC(GetI(c_2726, 3), "z", ref _ic1110[1371]))) / 4D) > 0D)) {
if (((ToNum(Add(Add(Add(GetC(GetI(c_2726, 0), "w", ref _ic1110[1372]), GetC(GetI(c_2726, 1), "w", ref _ic1110[1373])), GetC(GetI(c_2726, 2), "w", ref _ic1110[1374])), GetC(GetI(c_2726, 3), "w", ref _ic1110[1375]))) / 4D) > 0.5)) {
mHF_2661.V(d_2729);
} else {
mBF_2660.V(d_2729);
}
} else {
mB_2659.V(d_2729);
}
i_2723++;
}
}
r_2721++;
}
}
LS_2662 = Lit(ref _sh[21], _ln[21], Arr(), Arr(), Arr());
cS_2663 = CallT(PJ_2657, V.Undef, Arr(((V)(50D)), ((V)(62D)), ((V)(0D))), ((V)(0.5))).Get(0);
f_2664 = GetC(K_2650, "tipF", ref _ic1110[1376]);
InvokeC(GetC(K_2650, "sp", ref _ic1110[1389]), "forEach", ref _mc1343[202], Fn((V _arrowThis2750, int _argc2743, V s_2749, V _a2746, V _a2747, V _a2748, V[] _rest2744) => {
MC[] _mc2783 = _mc;
IC[] _ic2773 = _ic;
V ou_2751 = default;
V dv_2752 = default;
V dl_2753 = default;
double ln_2754 = 0;
V tip_2755 = default;
V A_2756 = default;
V zr_2757 = default;
V Tt_2758 = default;
V zt_2759 = default;
double k_2760 = 0;
double vx_2761 = 0;
double vy_2762 = 0;
double L_2763 = 0;
double nx_2764 = 0;
double ny_2765 = 0;
V w_2766 = default;
double wob_2767 = 0;
V T_2768 = default;
V B1_2769 = default;
V B2_2770 = default;
V d_2771 = default;
V dt_2772 = default;
ou_2751 = Add(GetI(LA_2655, 0), ((V)((ToNum(GetC(s_2749, "rim", ref _ic2773[1377])) * (1D - br_2654)))));
dv_2752 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2783[199], Fn((V _arrowThis2781, int _argc2774, V j_2780, V _a2777, V _a2778, V _a2779, V[] _rest2775) => {
IC[] _ic2782 = _ic;
return Add(((V)(((ToNum(GetK(GetC(s_2749, "n", ref _ic2782[1378]), j_2780)) * ToNum(ou_2751)) + (ToNum(GetK(GetC(s_2749, "e", ref _ic2782[1379]), j_2780)) * ToNum(GetI(LA_2655, 1)))))), (SEqN(j_2780, 1D) ? GetI(LA_2655, 2) : ((V)(0D))));
}, 1, "", true));
dl_2753 = (((V)(Hypot(ToNum(GetI(dv_2752, 0)), ToNum(GetI(dv_2752, 1)), ToNum(GetI(dv_2752, 2))))) is var _t2784 && Truthy(_t2784) ? _t2784 : ((V)(1D)));
ln_2754 = ((ToNum(GetC(s_2749, "len", ref _ic2773[1380])) * gl_2656) / ToNum(dl_2753));
tip_2755 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2783[200], Fn((V _arrowThis2792, int _argc2785, V j_2791, V _a2788, V _a2789, V _a2790, V[] _rest2786) => {
IC[] _ic2793 = _ic;
return Add(GetK(GetC(s_2749, "r", ref _ic2793[1381]), j_2791), ((V)((ToNum(GetK(dv_2752, j_2791)) * ln_2754))));
}, 1, "", true));
{ Tup _t2794 = CallT(PJ_2657, V.Undef, GetC(s_2749, "r", ref _ic2773[1382]), GetC(s_2749, "o", ref _ic2773[1383])).Listed();
A_2756 = _t2794.Get(0);
zr_2757 = _t2794.Get(1);
}
{ Tup _t2795 = CallT(PJ_2657, V.Undef, tip_2755, GetC(s_2749, "o", ref _ic2773[1384])).Listed();
Tt_2758 = _t2795.Get(0);
zt_2759 = _t2795.Get(1);
}
k_2760 = (ToNum(GetC(s_2749, "len", ref _ic2773[1385])) / 10D);
vx_2761 = (ToNum(GetI(Tt_2758, 0)) - ToNum(GetI(A_2756, 0)));
vy_2762 = (ToNum(GetI(Tt_2758, 1)) - ToNum(GetI(A_2756, 1)));
L_2763 = Hypot(vx_2761, vy_2762);
if ((L_2763 < 1.2)) {
double ox_2796 = 0;
double oy_2797 = 0;
V ol_2798 = default;
ox_2796 = (ToNum(GetI(A_2756, 0)) - ToNum(GetI(cS_2663, 0)));
oy_2797 = (ToNum(GetI(A_2756, 1)) - ToNum(GetI(cS_2663, 1)));
ol_2798 = (((V)(Hypot(ox_2796, oy_2797))) is var _t2799 && Truthy(_t2799) ? _t2799 : ((V)(1D)));
vx_2761 = ((ox_2796 / ToNum(ol_2798)) * 1.2);
vy_2762 = ((oy_2797 / ToNum(ol_2798)) * 1.2);
L_2763 = 1.2;
}
nx_2764 = ((-vy_2762) / L_2763);
ny_2765 = (vx_2761 / L_2763);
w_2766 = GetC(s_2749, "w", ref _ic2773[1386]);
wob_2767 = ((FdLibm.Sin(((ToNum(now_1025) / 520D) + (ToNum(GetC(s_2749, "i", ref _ic2773[1387])) * 1.7))) * 0.2) * k_2760);
T_2768 = Arr(Add(Add(Add(GetI(A_2756, 0), ((V)(vx_2761))), ((V)(((ToNum(ed_2651) * 0.3) * k_2760)))), ((V)((nx_2764 * wob_2767)))), ((V)(((ToNum(Add(GetI(A_2756, 1), ((V)(vy_2762)))) - ((ToNum(ld_2652) * 0.25) * k_2760)) + (ny_2765 * wob_2767)))));
B1_2769 = Arr(Add(GetI(A_2756, 0), ((V)((nx_2764 * ToNum(w_2766))))), Add(GetI(A_2756, 1), ((V)((ny_2765 * ToNum(w_2766))))));
B2_2770 = Arr(((V)((ToNum(GetI(A_2756, 0)) - (nx_2764 * ToNum(w_2766))))), ((V)((ToNum(GetI(A_2756, 1)) - (ny_2765 * ToNum(w_2766))))));
d_2771 = ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2653, V.Undef, B1_2769)).S(" L").V(Call(p2s_2653, V.Undef, T_2768)).S(" L").V(Call(p2s_2653, V.Undef, B2_2770)).End()));
dt_2772 = ((V)((Truthy(f_2664) ? JsStrBuf.Begin().S("M").V(Call(p2s_2653, V.Undef, Arr(Add(GetI(B1_2769, 0), ((V)(((ToNum(GetI(T_2768, 0)) - ToNum(GetI(B1_2769, 0))) * ToNum(f_2664))))), Add(GetI(B1_2769, 1), ((V)(((ToNum(GetI(T_2768, 1)) - ToNum(GetI(B1_2769, 1))) * ToNum(f_2664)))))))).S(" L").V(Call(p2s_2653, V.Undef, T_2768)).S(" L").V(Call(p2s_2653, V.Undef, Arr(Add(GetI(B2_2770, 0), ((V)(((ToNum(GetI(T_2768, 0)) - ToNum(GetI(B2_2770, 0))) * ToNum(f_2664))))), Add(GetI(B2_2770, 1), ((V)(((ToNum(GetI(T_2768, 1)) - ToNum(GetI(B2_2770, 1))) * ToNum(f_2664)))))))).S("Z").End() : "")));
PushC(GetK(LS_2662, ((V)((GtN(zr_2757, (-1.5)) ? (GtN(GetC(s_2749, "o", ref _ic2773[1388]), 0.5) ? "headF" : "bodyF") : "back")))), ref _mc2783[201], Arr(((V)((ToNum(Add(zr_2757, zt_2759)) / 2D))), d_2771, dt_2772));
return default;
}, 1, "", true));
put_2665 = Fn((V _arrowThis2808, int _argc2800, V pool_2806, V list_2807, V _a2804, V _a2805, V[] _rest2801) => {
MC[] _mc2818 = _mc;
InvokeC(list_2807, "sort", ref _mc2818[203], Fn((V _arrowThis2817, int _argc2809, V a_2815, V b_2816, V _a2813, V _a2814, V[] _rest2810) => {
return ((V)((ToNum(GetI(a_2815, 0)) - ToNum(GetI(b_2816, 0)))));
}, 2, "", true));
InvokeC(pool_2806, "forEach", ref _mc2818[204], Fn((V _arrowThis2827, int _argc2819, V el_2825, V i_2826, V _a2823, V _a2824, V[] _rest2820) => {
IC[] _ic2831 = _ic;
V v_2828 = default;
V d_2829 = default;
V dt_2830 = default;
v_2828 = GetK(list_2807, i_2826);
d_2829 = (Truthy(v_2828) ? GetI(v_2828, 1) : ((V)("")));
dt_2830 = (Truthy(v_2828) ? GetI(v_2828, 2) : ((V)("")));
if (!SEq(GetC(el_2825, "_d", ref _ic2831[1390]), d_2829)) {
SetC(el_2825, "_d", d_2829, ref _ic2831[1391]);
Call(set_1085, V.Undef, GetC(el_2825, "firstChild", ref _ic2831[1392]), ((V)("d")), d_2829);
}
if (!SEq(GetC(el_2825, "_t", ref _ic2831[1393]), dt_2830)) {
SetC(el_2825, "_t", dt_2830, ref _ic2831[1394]);
Call(set_1085, V.Undef, GetC(el_2825, "lastChild", ref _ic2831[1395]), ((V)("d")), dt_2830);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2665, V.Undef, GetC(GetC(E_1028, "coat", ref _ic1110[1396]), "back", ref _ic1110[1397]), GetC(LS_2662, "back", ref _ic1110[1398]));
Call(put_2665, V.Undef, GetC(GetC(E_1028, "coat", ref _ic1110[1399]), "bodyF", ref _ic1110[1400]), GetC(LS_2662, "bodyF", ref _ic1110[1401]));
Call(put_2665, V.Undef, GetC(GetC(E_1028, "coat", ref _ic1110[1402]), "headF", ref _ic1110[1403]), GetC(LS_2662, "headF", ref _ic1110[1404]));
Call(set_1085, V.Undef, GetC(GetC(E_1028, "coat", ref _ic1110[1405]), "mB", ref _ic1110[1406]), ((V)("d")), ((V)(mB_2659.Str)));
Call(set_1085, V.Undef, GetC(GetC(E_1028, "coat", ref _ic1110[1407]), "mBF", ref _ic1110[1408]), ((V)("d")), ((V)(mBF_2660.Str)));
Call(set_1085, V.Undef, GetC(GetC(E_1028, "coat", ref _ic1110[1409]), "mHF", ref _ic1110[1410]), ((V)("d")), ((V)(mHF_2661.Str)));
} else {
if (Truthy(GetC(E_1028, "hog", ref _ic1110[1411]))) {
V K_2832 = default;
V ed_2833 = default;
V ld_2834 = default;
double grow_2835 = 0;
V BX0_2836 = default;
V BY0_2837 = default;
V BW0_2838 = default;
V BH0_2839 = default;
double BZ_2840 = 0;
V hw_2841 = default;
double dyw_2842 = 0;
V rot_2843 = default;
V fac_2844 = default;
V p2s_2845 = default;
V W2_2846 = default;
V surf_2847 = default;
V S_2848 = default;
V na_2849 = default;
JsStrBuf dB_2850 = null;
JsStrBuf dF_2851 = null;
V LS_2852 = default;
V put_2853 = default;
K_2832 = GetC(R_1027, "hog", ref _ic1110[1412]);
ed_2833 = (GetC(I_1023, "ed", ref _ic1110[1413]) is var _t2854 && Truthy(_t2854) ? _t2854 : ((V)(0D)));
ld_2834 = (GetC(I_1023, "ld", ref _ic1110[1414]) is var _t2855 && Truthy(_t2855) ? _t2855 : ((V)(0D)));
grow_2835 = ((1D + (H419(ToNum(GetC(P_1024, "wide", ref _ic1110[1415])), 0D, 1D) * 0.2)) + (Max(0D, sq_1057) * 0.15));
{ V _t2856 = GetC(D_1026, "body", ref _ic1110[1416]);
{ V _t2857 = ListOf(_t2856);
{ V _t2858 = GetIdx(_t2857, 0D);
BX0_2836 = _t2858; }
{ V _t2859 = GetIdx(_t2857, 1D);
BY0_2837 = _t2859; }
{ V _t2860 = GetIdx(_t2857, 2D);
BW0_2838 = _t2860; }
{ V _t2861 = GetIdx(_t2857, 3D);
BH0_2839 = _t2861; }
} }
BZ_2840 = (ToNum(BW0_2838) * 0.75);
hw_2841 = Fn((V _arrowThis2869, int _argc2862, V p_2868, V _a2865, V _a2866, V _a2867, V[] _rest2863) => {
return ((V)((H417(((60D - ToNum(GetI(p_2868, 1))) / 18D)) * H417((ToNum(Add(GetI(p_2868, 2), ((V)(26D)))) / 14D)))));
}, 1, "", true);
dyw_2842 = (yh_1041 - yb_1040);
rot_2843 = FnTup((V _arrowThis2878, int _argc2870, V p_2876, V w_2877, V _a2874, V _a2875, V[] _rest2871) => {
double a_2879 = 0;
double c_2880 = 0;
double s_2881 = 0;
double x_2882 = 0;
V y_2883 = default;
double z_2884 = 0;
if (!(Truthy(w_2877))) {
return new Tup(((V)(((50D + ((ToNum(GetI(p_2876, 0)) - 50D) * cyb_1046)) + (ToNum(GetI(p_2876, 2)) * syb_1047)))), GetI(p_2876, 1), ((V)((((-(ToNum(GetI(p_2876, 0)) - 50D)) * syb_1047) + (ToNum(GetI(p_2876, 2)) * cyb_1046)))));
}
a_2879 = (yb_1040 + (dyw_2842 * ToNum(w_2877)));
c_2880 = FdLibm.Cos(a_2879);
s_2881 = FdLibm.Sin(a_2879);
x_2882 = ((50D + ((ToNum(GetI(p_2876, 0)) - 50D) * c_2880)) + (ToNum(GetI(p_2876, 2)) * s_2881));
y_2883 = GetI(p_2876, 1);
z_2884 = (((-(ToNum(GetI(p_2876, 0)) - 50D)) * s_2881) + (ToNum(GetI(p_2876, 2)) * c_2880));
if (NumTruthy(ph_1045)) {
double pa_2885 = 0;
double cc_2886 = 0;
double ss_2887 = 0;
double dy_2888 = 0;
pa_2885 = (ph_1045 * ToNum(w_2877));
cc_2886 = FdLibm.Cos(pa_2885);
ss_2887 = FdLibm.Sin(pa_2885);
dy_2888 = (ToNum(y_2883) - ToNum(HY_1032));
y_2883 = ((V)((ToNum(Add(HY_1032, ((V)((dy_2888 * cc_2886))))) - (z_2884 * ss_2887))));
z_2884 = ((dy_2888 * ss_2887) + (z_2884 * cc_2886));
}
return new Tup(((V)(x_2882)), y_2883, ((V)(z_2884)));
return default;
}, 2, "", true);
fac_2844 = Fn((V _arrowThis2897, int _argc2889, V n_2895, V w_2896, V _a2893, V _a2894, V[] _rest2890) => {
double a_2898 = 0;
if (!(Truthy(w_2896))) {
return ((V)((((-ToNum(GetI(n_2895, 0))) * syb_1047) + (ToNum(GetI(n_2895, 2)) * cyb_1046))));
}
a_2898 = (yb_1040 + (dyw_2842 * ToNum(w_2896)));
return ((V)((((-ToNum(GetI(n_2895, 0))) * FdLibm.Sin(a_2898)) + (ToNum(GetI(n_2895, 2)) * FdLibm.Cos(a_2898)))));
return default;
}, 2, "", true);
p2s_2845 = Fn((V _arrowThis2906, int _argc2899, V q_2905, V _a2902, V _a2903, V _a2904, V[] _rest2900) => {
return ((V)(JsStrBuf.Begin().N(H423(ToNum(GetI(q_2905, 0)))).S(" ").N(H423(ToNum(GetI(q_2905, 1)))).End()));
}, 1, "", true);
if (!(Truthy(GetC(K_2832, "GW", ref _ic1110[1417])))) {
SetC(K_2832, "GW", InvokeC(GetC(K_2832, "G", ref _ic1110[1418]), "map", ref _mc1343[206], Fn((V _arrowThis2914, int _argc2907, V row_2913, V _a2910, V _a2911, V _a2912, V[] _rest2908) => {
MC[] _mc2915 = _mc;
return InvokeC(row_2913, "map", ref _mc2915[205], hw_2841);
}, 1, "", true)), ref _ic1110[1419]);
InvokeC(GetC(K_2832, "sp", ref _ic1110[1427]), "forEach", ref _mc1343[207], Fn((V _arrowThis2923, int _argc2916, V s_2922, V _a2919, V _a2920, V _a2921, V[] _rest2917) => {
IC[] _ic2924 = _ic;
SetC(s_2922, "hw", Call(hw_2841, V.Undef, Arr(((V)((ToNum(Add(GetI(GetC(s_2922, "b1", ref _ic2924[1420]), 0), GetI(GetC(s_2922, "b2", ref _ic2924[1421]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2922, "b1", ref _ic2924[1422]), 1), GetI(GetC(s_2922, "b2", ref _ic2924[1423]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2922, "b1", ref _ic2924[1424]), 2), GetI(GetC(s_2922, "b2", ref _ic2924[1425]), 2))) / 2D))))), ref _ic2924[1426]);
return default;
}, 1, "", true));
}
W2_2846 = FnTup((V _arrowThis2933, int _argc2925, V X_2931, V Y_2932, V _a2929, V _a2930, V[] _rest2926) => {
double w_2934 = 0;
V a_2935 = default;
Tup b_2936 = default;
w_2934 = H417(((ToNum(NY_1039) - ToNum(Y_2932)) / 12D));
if ((w_2934 <= 0D)) {
return CallT(glob_1063, V.Undef, X_2931, Y_2932);
}
a_2935 = Call(headT_1069, V.Undef, X_2931, Y_2932);
if ((w_2934 >= 1D)) {
return Tup.Of(a_2935);
}
b_2936 = CallT(glob_1063, V.Undef, X_2931, Y_2932);
return new Tup(Add(b_2936.Get(0), ((V)(((ToNum(GetI(a_2935, 0)) - ToNum(b_2936.Get(0))) * w_2934)))), Add(b_2936.Get(1), ((V)(((ToNum(GetI(a_2935, 1)) - ToNum(b_2936.Get(1))) * w_2934)))));
return default;
}, 2, "", true);
surf_2847 = Fn((V _arrowThis2945, int _argc2937, V X_2943, V Y_2944, V _a2941, V _a2942, V[] _rest2938) => {
double a_2946 = 0;
double b_2947 = 0;
a_2946 = ((1D - Pow(((ToNum(X_2943) - ToNum(HX_1031)) / ToNum(SR_1034)), 2D)) - Pow(((ToNum(Y_2944) - ToNum(HY_1032)) / ToNum(SRY_1036)), 2D));
b_2947 = ((1D - Pow(((ToNum(X_2943) - ToNum(BX0_2836)) / ToNum(BW0_2838)), 2D)) - Pow(((ToNum(Y_2944) - ToNum(BY0_2837)) / ToNum(BH0_2839)), 2D));
return ((V)(Max(((a_2946 > 0D) ? (ToNum(SR_1034) * System.Math.Sqrt(a_2946)) : (-1000000000D)), ((b_2947 > 0D) ? (BZ_2840 * System.Math.Sqrt(b_2947)) : (-1000000000D)))));
return default;
}, 2, "", true);
S_2848 = InvokeC(GetC(K_2832, "G", ref _ic1110[1429]), "map", ref _mc1343[209], Fn((V _arrowThis2956, int _argc2948, V row_2954, V j_2955, V _a2952, V _a2953, V[] _rest2949) => {
MC[] _mc2968 = _mc;
return InvokeC(row_2954, "map", ref _mc2968[208], Fn((V _arrowThis2965, int _argc2957, V p_2963, V i_2964, V _a2961, V _a2962, V[] _rest2958) => {
IC[] _ic2967 = _ic;
V q_2966 = default;
q_2966 = Call(rot_2843, V.Undef, p_2963, GetK(GetK(GetC(K_2832, "GW", ref _ic2967[1428]), j_2955), i_2964));
return Lit(ref _sh[22], _ln[22], q_2966, Call(W2_2846, V.Undef, GetI(q_2966, 0), GetI(q_2966, 1)));
return default;
}, 2, "", true));
}, 2, "", true));
na_2849 = GetLen(GetC(K_2832, "A", ref _ic1110[1430]));
dB_2850 = JsStrBuf.Local("");
dF_2851 = JsStrBuf.Local("");
{
double j_2969 = 0;
j_2969 = 0D;
while (true) {
if (!((j_2969 < (ToNum(GetLen(GetC(K_2832, "B", ref _ic1110[1431]))) - 1D)))) break;
{
double i_2971 = 0;
i_2971 = 0D;
while (true) {
if (!(Lt(((V)(i_2971)), na_2849))) break;
double i2_2973 = 0;
V c_2974 = default;
V w_2975 = default;
double ar_2976 = 0;
V d_2977 = default;
i2_2973 = ((i_2971 + 1D) % ToNum(na_2849));
c_2974 = Arr(GetIdx(GetIdx(S_2848, j_2969), i_2971), GetIdx(GetIdx(S_2848, j_2969), i2_2973), GetIdx(GetIdx(S_2848, (j_2969 + 1D)), i2_2973), GetIdx(GetIdx(S_2848, (j_2969 + 1D)), i_2971));
w_2975 = InvokeC(c_2974, "map", ref _mc1343[210], Fn((V _arrowThis2985, int _argc2978, V o_2984, V _a2981, V _a2982, V _a2983, V[] _rest2979) => {
IC[] _ic2986 = _ic;
return GetC(o_2984, "w", ref _ic2986[1432]);
}, 1, "", true));
ar_2976 = 0D;
{
double k_2987 = 0;
k_2987 = 0D;
while (true) {
if (!((k_2987 < 4D))) break;
V a_2989 = default;
V b_2990 = default;
a_2989 = GetIdx(w_2975, k_2987);
b_2990 = GetIdx(w_2975, ((k_2987 + 1D) % 4D));
ar_2976 = (ar_2976 + ((ToNum(GetI(a_2989, 0)) * ToNum(GetI(b_2990, 1))) - (ToNum(GetI(b_2990, 0)) * ToNum(GetI(a_2989, 1)))));
k_2987++;
}
}
if ((ar_2976 < 0D)) {
InvokeC(w_2975, "reverse", ref _mc1343[211]);
}
d_2977 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2975, "map", ref _mc1343[212], p2s_2845), "join", ref _mc1343[213], ((V)(" L")))).S("Z").End()));
dB_2850.V(d_2977);
if (GtN(Call(fac_2844, V.Undef, GetIdx(GetIdx(GetC(K_2832, "QN", ref _ic1110[1433]), j_2969), i_2971), ((V)((ToNum(Add(GetIdx(GetIdx(GetC(K_2832, "GW", ref _ic1110[1434]), j_2969), i_2971), GetIdx(GetIdx(GetC(K_2832, "GW", ref _ic1110[1435]), (j_2969 + 1D)), ((i_2971 + 1D) % ToNum(na_2849))))) / 2D)))), 0.02)) {
double mx_2991 = 0;
double my_2992 = 0;
double mz_2993 = 0;
mx_2991 = (ToNum(Add(GetI(GetC(GetI(c_2974, 0), "q", ref _ic1110[1436]), 0), GetI(GetC(GetI(c_2974, 2), "q", ref _ic1110[1437]), 0))) / 2D);
my_2992 = (ToNum(Add(GetI(GetC(GetI(c_2974, 0), "q", ref _ic1110[1438]), 1), GetI(GetC(GetI(c_2974, 2), "q", ref _ic1110[1439]), 1))) / 2D);
mz_2993 = (ToNum(Add(Add(Add(GetI(GetC(GetI(c_2974, 0), "q", ref _ic1110[1440]), 2), GetI(GetC(GetI(c_2974, 1), "q", ref _ic1110[1441]), 2)), GetI(GetC(GetI(c_2974, 2), "q", ref _ic1110[1442]), 2)), GetI(GetC(GetI(c_2974, 3), "q", ref _ic1110[1443]), 2))) / 4D);
if ((mz_2993 > (ToNum(Call(surf_2847, V.Undef, ((V)(mx_2991)), ((V)(my_2992)))) - 1.5))) {
dF_2851.V(d_2977);
}
}
i_2971++;
}
}
j_2969++;
}
}
LS_2852 = Arr(Arr(), Arr(), Arr());
InvokeC(GetC(K_2832, "sp", ref _ic1110[1462]), "forEach", ref _mc1343[216], Fn((V _arrowThis3001, int _argc2994, V s_3000, V _a2997, V _a2998, V _a2999, V[] _rest2995) => {
MC[] _mc3030 = _mc;
IC[] _ic3020 = _ic;
V bc_3002 = default;
V t3_3003 = default;
Tup q1_3004 = default;
Tup q2_3005 = default;
Tup qt_3006 = default;
V f_3007 = default;
double k_3008 = 0;
double wob_3009 = 0;
V A1_3010 = default;
V A2_3011 = default;
Tup At_3012 = default;
double tx_3013 = 0;
double ty_3014 = 0;
V tl_3015 = default;
V Tp_3016 = default;
double vis_3017 = 0;
Tup qc_3018 = default;
V front_3019 = default;
bc_3002 = Arr(((V)((ToNum(Add(GetI(GetC(s_3000, "b1", ref _ic3020[1444]), 0), GetI(GetC(s_3000, "b2", ref _ic3020[1445]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_3000, "b1", ref _ic3020[1446]), 1), GetI(GetC(s_3000, "b2", ref _ic3020[1447]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_3000, "b1", ref _ic3020[1448]), 2), GetI(GetC(s_3000, "b2", ref _ic3020[1449]), 2))) / 2D))));
t3_3003 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc3030[214], Fn((V _arrowThis3028, int _argc3021, V k_3027, V _a3024, V _a3025, V _a3026, V[] _rest3022) => {
IC[] _ic3029 = _ic;
return Add(GetK(bc_3002, k_3027), ((V)(((ToNum(GetK(GetC(s_3000, "t", ref _ic3029[1450]), k_3027)) - ToNum(GetK(bc_3002, k_3027))) * grow_2835))));
}, 1, "", true));
q1_3004 = CallT(rot_2843, V.Undef, GetC(s_3000, "b1", ref _ic3020[1451]), GetC(s_3000, "hw", ref _ic3020[1452]));
q2_3005 = CallT(rot_2843, V.Undef, GetC(s_3000, "b2", ref _ic3020[1453]), GetC(s_3000, "hw", ref _ic3020[1454]));
qt_3006 = CallT(rot_2843, V.Undef, t3_3003, GetC(s_3000, "hw", ref _ic3020[1455]));
f_3007 = Call(fac_2844, V.Undef, GetC(s_3000, "n", ref _ic3020[1456]), GetC(s_3000, "hw", ref _ic3020[1457]));
k_3008 = (ToNum(GetC(s_3000, "len", ref _ic3020[1458])) / 10D);
wob_3009 = ((FdLibm.Sin(((ToNum(now_1025) / 520D) + (ToNum(GetC(s_3000, "i", ref _ic3020[1459])) * 1.7))) * 0.25) * k_3008);
A1_3010 = Call(W2_2846, V.Undef, q1_3004.Get(0), q1_3004.Get(1));
A2_3011 = Call(W2_2846, V.Undef, q2_3005.Get(0), q2_3005.Get(1));
At_3012 = CallT(W2_2846, V.Undef, qt_3006.Get(0), qt_3006.Get(1));
{
double mx_3031 = 0;
double my_3032 = 0;
double ax_3033 = 0;
double ay_3034 = 0;
V al_3035 = default;
double px_3036 = 0;
double py_3037 = 0;
double hx_3038 = 0;
double hy_3039 = 0;
double dp_3040 = 0;
double need_3041 = 0;
mx_3031 = (ToNum(Add(GetI(A1_3010, 0), GetI(A2_3011, 0))) / 2D);
my_3032 = (ToNum(Add(GetI(A1_3010, 1), GetI(A2_3011, 1))) / 2D);
ax_3033 = (ToNum(At_3012.Get(0)) - mx_3031);
ay_3034 = (ToNum(At_3012.Get(1)) - my_3032);
al_3035 = (((V)(Hypot(ax_3033, ay_3034))) is var _t3042 && Truthy(_t3042) ? _t3042 : ((V)(1D)));
px_3036 = ((-ay_3034) / ToNum(al_3035));
py_3037 = (ax_3033 / ToNum(al_3035));
hx_3038 = ((ToNum(GetI(A2_3011, 0)) - ToNum(GetI(A1_3010, 0))) / 2D);
hy_3039 = ((ToNum(GetI(A2_3011, 1)) - ToNum(GetI(A1_3010, 1))) / 2D);
dp_3040 = ((hx_3038 * px_3036) + (hy_3039 * py_3037));
need_3041 = ((ToNum(GetC(s_3000, "w", ref _ic3020[1460])) * 0.8) - System.Math.Abs(dp_3040));
if ((need_3041 > 0D)) {
double sg_3043 = 0;
double nx_3044 = 0;
double ny_3045 = 0;
sg_3043 = ((dp_3040 < 0D) ? (-1D) : 1D);
nx_3044 = (hx_3038 + ((px_3036 * need_3041) * sg_3043));
ny_3045 = (hy_3039 + ((py_3037 * need_3041) * sg_3043));
A1_3010 = Arr(((V)((mx_3031 - nx_3044))), ((V)((my_3032 - ny_3045))));
A2_3011 = Arr(((V)((mx_3031 + nx_3044))), ((V)((my_3032 + ny_3045))));
}
}
tx_3013 = (ToNum(GetI(A2_3011, 0)) - ToNum(GetI(A1_3010, 0)));
ty_3014 = (ToNum(GetI(A2_3011, 1)) - ToNum(GetI(A1_3010, 1)));
tl_3015 = (((V)(Hypot(tx_3013, ty_3014))) is var _t3046 && Truthy(_t3046) ? _t3046 : ((V)(1D)));
Tp_3016 = Arr(Add(Add(At_3012.Get(0), ((V)(((ToNum(ed_2833) * 0.35) * k_3008)))), ((V)(((tx_3013 / ToNum(tl_3015)) * wob_3009)))), ((V)(((ToNum(At_3012.Get(1)) - ((ToNum(ld_2834) * 0.3) * k_3008)) + ((ty_3014 / ToNum(tl_3015)) * wob_3009)))));
vis_3017 = (System.Math.Abs((((ToNum(GetI(Tp_3016, 0)) - ToNum(GetI(A1_3010, 0))) * ty_3014) - ((ToNum(GetI(Tp_3016, 1)) - ToNum(GetI(A1_3010, 1))) * tx_3013))) / (ToNum(tl_3015) * Max(1D, (ToNum(GetC(s_3000, "len", ref _ic3020[1461])) * grow_2835))));
qc_3018 = new Tup(((V)((ToNum(Add(q1_3004.Get(0), q2_3005.Get(0))) / 2D))), ((V)((ToNum(Add(q1_3004.Get(1), q2_3005.Get(1))) / 2D))), ((V)((ToNum(Add(q1_3004.Get(2), q2_3005.Get(2))) / 2D))));
front_3019 = ((GtN(f_3007, 0.1) && GtN(qc_3018.Get(2), (ToNum(Call(surf_2847, V.Undef, qc_3018.Get(0), qc_3018.Get(1))) - 1.5))) ? V.True : V.False);
PushC(GetIdx(LS_2852, (Truthy(front_3019) ? 2D : (LtN(f_3007, (-0.01)) ? 0D : 1D))), ref _mc3030[215], Arr(((V)((ToNum(Add(qc_3018.Get(2), qt_3006.Get(2))) / 2D))), ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2845, V.Undef, A1_3010)).S(" L").V(Call(p2s_2845, V.Undef, Tp_3016)).S(" L").V(Call(p2s_2845, V.Undef, A2_3011)).End())), ((V)(H423(H417((vis_3017 * 3D)))))));
return default;
}, 1, "", true));
put_2853 = Fn((V _arrowThis3055, int _argc3047, V pool_3053, V list_3054, V _a3051, V _a3052, V[] _rest3048) => {
MC[] _mc3065 = _mc;
InvokeC(list_3054, "sort", ref _mc3065[217], Fn((V _arrowThis3064, int _argc3056, V a_3062, V b_3063, V _a3060, V _a3061, V[] _rest3057) => {
return ((V)((ToNum(GetI(a_3062, 0)) - ToNum(GetI(b_3063, 0)))));
}, 2, "", true));
InvokeC(pool_3053, "forEach", ref _mc3065[218], Fn((V _arrowThis3074, int _argc3066, V el_3072, V i_3073, V _a3070, V _a3071, V[] _rest3067) => {
IC[] _ic3078 = _ic;
V v_3075 = default;
V d_3076 = default;
V o_3077 = default;
v_3075 = GetK(list_3054, i_3073);
d_3076 = (Truthy(v_3075) ? GetI(v_3075, 1) : ((V)("")));
o_3077 = (Truthy(v_3075) ? GetI(v_3075, 2) : ((V)(1D)));
if (!SEq(GetC(el_3072, "_d", ref _ic3078[1463]), d_3076)) {
SetC(el_3072, "_d", d_3076, ref _ic3078[1464]);
Call(set_1085, V.Undef, el_3072, ((V)("d")), d_3076);
}
if (!SEq(GetC(el_3072, "_o", ref _ic3078[1465]), o_3077)) {
SetC(el_3072, "_o", o_3077, ref _ic3078[1466]);
Call(set_1085, V.Undef, el_3072, ((V)("stroke-opacity")), o_3077);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2853, V.Undef, GetC(GetC(E_1028, "hog", ref _ic1110[1467]), "pre", ref _ic1110[1468]), GetI(LS_2852, 0));
Call(put_2853, V.Undef, GetC(GetC(E_1028, "hog", ref _ic1110[1469]), "post", ref _ic1110[1470]), GetI(LS_2852, 1));
Call(put_2853, V.Undef, GetC(GetC(E_1028, "hog", ref _ic1110[1471]), "fs", ref _ic1110[1472]), GetI(LS_2852, 2));
Call(set_1085, V.Undef, GetC(GetC(E_1028, "hog", ref _ic1110[1473]), "domeB", ref _ic1110[1474]), ((V)("d")), ((V)(dB_2850.Str)));
Call(set_1085, V.Undef, GetC(GetC(E_1028, "hog", ref _ic1110[1475]), "domeF", ref _ic1110[1476]), ((V)("d")), ((V)(dF_2851.Str)));
} else {
if (Truthy((GetC(E_1028, "mane", ref _ic1110[1477]) is var _t3079 && !Truthy(_t3079) ? _t3079 : GetC(R_1027, "spk", ref _ic1110[1478])))) {
V K_3080 = default;
V cx0_3081 = default;
V cy0_3082 = default;
double grow_3083 = 0;
V tris_3084 = default;
double cY_3085 = 0;
double sY_3086 = 0;
V rot_3087 = default;
V pth_3088 = default;
K_3080 = GetC(R_1027, "spk", ref _ic1110[1479]);
{ V _t3089 = GetC(K_3080, "C", ref _ic1110[1480]);
{ V _t3090 = ListOf(_t3089);
{ V _t3091 = GetIdx(_t3090, 0D);
cx0_3081 = _t3091; }
{ V _t3092 = GetIdx(_t3090, 1D);
cy0_3082 = _t3092; }
} }
grow_3083 = (1D + (H419(ToNum(GetC(P_1024, "wide", ref _ic1110[1481])), 0D, 1D) * 0.12));
tris_3084 = Arr();
cY_3085 = FdLibm.Cos(yh_1041);
sY_3086 = FdLibm.Sin(yh_1041);
rot_3087 = FnTup((V _arrowThis3100, int _argc3093, V v_3099, V _a3096, V _a3097, V _a3098, V[] _rest3094) => {
double x1_3101 = 0;
double z0_3102 = 0;
x1_3101 = ((ToNum(GetI(v_3099, 0)) * cY_3085) + (ToNum(GetI(v_3099, 2)) * sY_3086));
z0_3102 = (((-ToNum(GetI(v_3099, 0))) * sY_3086) + (ToNum(GetI(v_3099, 2)) * cY_3085));
return new Tup(((V)(x1_3101)), ((V)(((ToNum(GetI(v_3099, 1)) * cp_1050) - (z0_3102 * sp_1051)))), ((V)(((ToNum(GetI(v_3099, 1)) * sp_1051) + (z0_3102 * cp_1050)))));
return default;
}, 1, "", true);
{
foreach (V _k3103 in new JsIter(GetC(K_3080, "list", ref _ic1110[1482]))) {
V q_3104 = default;
q_3104 = _k3103;
double sT_3105 = 0;
double ct2_3106 = 0;
double st2_3107 = 0;
Tup d_3108 = default;
Tup tg_3109 = default;
V pr_3110 = default;
sT_3105 = FdLibm.Sin(ToNum(GetC(q_3104, "th", ref _ic1110[1483])));
ct2_3106 = FdLibm.Cos(ToNum(GetC(q_3104, "t", ref _ic1110[1484])));
st2_3107 = FdLibm.Sin(ToNum(GetC(q_3104, "t", ref _ic1110[1485])));
d_3108 = CallT(rot_3087, V.Undef, Arr(((V)((sT_3105 * ct2_3106))), ((V)((sT_3105 * st2_3107))), ((V)((-FdLibm.Cos(ToNum(GetC(q_3104, "th", ref _ic1110[1486]))))))));
tg_3109 = CallT(rot_3087, V.Undef, (Truthy(GetC(q_3104, "th", ref _ic1110[1487])) ? Arr(((V)((-st2_3107))), ((V)(ct2_3106)), ((V)(0D))) : Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))));
pr_3110 = FnTup((V _arrowThis3119, int _argc3111, V rr_3117, V ww_3118, V _a3115, V _a3116, V[] _rest3112) => {
return CallT(headT_1069, V.Undef, Add(Add(cx0_3081, ((V)((ToNum(d_3108.Get(0)) * ToNum(rr_3117))))), ((V)((ToNum(tg_3109.Get(0)) * ToNum(ww_3118))))), Add(Add(cy0_3082, ((V)((ToNum(d_3108.Get(1)) * ToNum(rr_3117))))), ((V)((ToNum(tg_3109.Get(1)) * ToNum(ww_3118))))));
}, 2, "", true);
PushC(tris_3084, ref _mc1343[219], Arr(d_3108.Get(2), Call(pr_3110, V.Undef, ((V)((ToNum(GetC(K_3080, "rb", ref _ic1110[1488])) * 0.9))), GetC(K_3080, "w", ref _ic1110[1489])), Call(pr_3110, V.Undef, ((V)((ToNum(GetC(K_3080, "rt", ref _ic1110[1490])) * grow_3083))), ((V)(0D))), Call(pr_3110, V.Undef, ((V)((ToNum(GetC(K_3080, "rb", ref _ic1110[1491])) * 0.9))), ((V)((-ToNum(GetC(K_3080, "w", ref _ic1110[1492]))))))));
}
}
InvokeC(tris_3084, "sort", ref _mc1343[220], Fn((V _arrowThis3128, int _argc3120, V a_3126, V b_3127, V _a3124, V _a3125, V[] _rest3121) => {
return ((V)((ToNum(GetI(a_3126, 0)) - ToNum(GetI(b_3127, 0)))));
}, 2, "", true));
pth_3088 = Fn((V _arrowThis3136, int _argc3129, V L_3135, V _a3132, V _a3133, V _a3134, V[] _rest3130) => {
MC[] _mc3153 = _mc;
return InvokeC(InvokeC(L_3135, "map", ref _mc3153[221], Fn((V _arrowThis3152, int _argc3137, V _a3139, V _a3140, V _a3141, V _a3142, V[] _rest3138) => {
V z_3145 = default;
V a_3147 = default;
V b_3149 = default;
V c_3151 = default;
{ V _t3143 = ListOf(_a3139);
{ V _t3144 = GetIdx(_t3143, 0D);
z_3145 = _t3144; }
{ V _t3146 = GetIdx(_t3143, 1D);
a_3147 = _t3146; }
{ V _t3148 = GetIdx(_t3143, 2D);
b_3149 = _t3148; }
{ V _t3150 = GetIdx(_t3143, 3D);
c_3151 = _t3150; }
}
return ((V)(JsStrBuf.Begin().S("M").N(H423(ToNum(GetI(a_3147, 0)))).S(" ").N(H423(ToNum(GetI(a_3147, 1)))).S(" L").N(H423(ToNum(GetI(b_3149, 0)))).S(" ").N(H423(ToNum(GetI(b_3149, 1)))).S(" L").N(H423(ToNum(GetI(c_3151, 0)))).S(" ").N(H423(ToNum(GetI(c_3151, 1)))).S("Z").End()));
}, 1, "", true)), "join", ref _mc3153[222], ((V)(" ")));
}, 1, "", true);
Call(set_1085, V.Undef, GetC(E_1028, "mane", ref _ic1110[1493]), ((V)("d")), Call(pth_3088, V.Undef, InvokeC(tris_3084, "filter", ref _mc1343[223], Fn((V _arrowThis3161, int _argc3154, V t_3160, V _a3157, V _a3158, V _a3159, V[] _rest3155) => {
return (LtN(GetI(t_3160, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
if (Truthy(GetC(E_1028, "maneF", ref _ic1110[1494]))) {
Call(set_1085, V.Undef, GetC(E_1028, "maneF", ref _ic1110[1495]), ((V)("d")), Call(pth_3088, V.Undef, InvokeC(tris_3084, "filter", ref _mc1343[224], Fn((V _arrowThis3169, int _argc3162, V t_3168, V _a3165, V _a3166, V _a3167, V[] _rest3163) => {
return (GeN(GetI(t_3168, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
}
} else {
if (Truthy(GetC(E_1028, "mane", ref _ic1110[1496]))) {
double k_3170 = 0;
double rp_3171 = 0;
double tt_3172 = 0;
V HC_3173 = default;
V T_3174 = default;
k_3170 = ((1D + (H419(ToNum(GetC(P_1024, "wide", ref _ic1110[1497])), 0D, 1D) * 0.1)) + (Max(0D, sq_1057) * 0.05));
rp_3171 = (0.025 + (H419(ToNum(GetC(P_1024, "wide", ref _ic1110[1498])), 0D, 1D) * 0.05));
tt_3172 = (ToNum(now_1025) / 260D);
HC_3173 = (GetC(GetC(D_1026, "mane", ref _ic1110[1499]), "c", ref _ic1110[1500]) is var _t3175 && Truthy(_t3175) ? _t3175 : Arr(HX_1031, HY_1032));
T_3174 = (SEqS(GetC(GetC(D_1026, "mane", ref _ic1110[1501]), "mode", ref _ic1110[1502]), "body") ? glob_1063 : headT_1069);
Call(set_1085, V.Undef, GetC(E_1028, "mane", ref _ic1110[1503]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1027, "mane", ref _ic1110[1504]), FnTup((V _arrowThis3184, int _argc3176, V x_3182, V y_3183, V _a3180, V _a3181, V[] _rest3177) => {
IC[] _ic3189 = _ic;
double dx_3185 = 0;
double dy_3186 = 0;
double th_3187 = 0;
double m_3188 = 0;
dx_3185 = (ToNum(x_3182) - ToNum(GetI(HC_3173, 0)));
dy_3186 = (ToNum(y_3183) - ToNum(GetI(HC_3173, 1)));
th_3187 = FdLibm.Atan2(dy_3186, dx_3185);
m_3188 = (k_3170 * (1D + ((rp_3171 * H419(ToNum(GetC(P_1024, "wide", ref _ic3189[1505])), 0D, 1D)) * FdLibm.Sin((th_3187 * 7D)))));
return CallT(T_3174, V.Undef, Add(GetI(HC_3173, 0), ((V)((dx_3185 * m_3188)))), Add(GetI(HC_3173, 1), ((V)((dy_3186 * m_3188)))));
return default;
}, 2, "", true)));
}
}
}
}
InvokeC((GetC(E_1028, "hx", ref _ic1110[1507]) is var _t3200 && Truthy(_t3200) ? _t3200 : Arr()), "forEach", ref _mc1343[225], Fn((V _arrowThis3198, int _argc3190, V el_3196, V i_3197, V _a3194, V _a3195, V[] _rest3191) => {
IC[] _ic3199 = _ic;
return Call(set_1085, V.Undef, el_3196, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1027, "hx", ref _ic3199[1506]), i_3197), wrapF_1075));
}, 2, "", true));
if (Truthy(GetLen(GetC(E_1028, "crown", ref _ic1110[1508])))) {
double ang_3201 = 0;
V bx_3202 = default;
V by_3203 = default;
double c_3204 = 0;
double sn_3205 = 0;
ang_3201 = (((((ToNum(GetC(P_1024, "earR", ref _ic1110[1509])) - ToNum(GetC(P_1024, "earL", ref _ic1110[1510]))) * 0.25) - (ToNum((GetC(I_1023, "ed", ref _ic1110[1511]) is var _t3206 && Truthy(_t3206) ? _t3206 : ((V)(0D)))) * 2.5)) + (ToNum(GetC(P_1024, "htilt", ref _ic1110[1512])) * 0.3)) * D2R_11);
{ V _t3207 = GetC(D_1026, "crownBase", ref _ic1110[1513]);
{ V _t3208 = ListOf(_t3207);
{ V _t3209 = GetIdx(_t3208, 0D);
bx_3202 = _t3209; }
{ V _t3210 = GetIdx(_t3208, 1D);
by_3203 = _t3210; }
} }
c_3204 = FdLibm.Cos(ang_3201);
sn_3205 = FdLibm.Sin(ang_3201);
InvokeC(GetC(E_1028, "crown", ref _ic1110[1518]), "forEach", ref _mc1343[226], Fn((V _arrowThis3219, int _argc3211, V el_3217, V i_3218, V _a3215, V _a3216, V[] _rest3212) => {
IC[] _ic3220 = _ic;
return Call(set_1085, V.Undef, el_3217, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1027, "crown", ref _ic3220[1514]), i_3218), FnTup((V _arrowThis3229, int _argc3221, V x_3227, V y_3228, V _a3225, V _a3226, V[] _rest3222) => {
IC[] _ic3232 = _ic;
double vx_3230 = 0;
double vy_3231 = 0;
vx_3230 = (ToNum(x_3227) - ToNum(bx_3202));
vy_3231 = (ToNum(y_3228) - ToNum(by_3203));
return CallT(sph_1071, V.Undef, ((V)((ToNum(Add(bx_3202, ((V)((vx_3230 * c_3204))))) - (vy_3231 * sn_3205)))), Add(Add(Add(Add(by_3203, ((V)((vx_3230 * sn_3205)))), ((V)((vy_3231 * c_3204)))), ((V)((Min(0D, sq_1057) * 2D)))), (GetC(D_1026, "crownDy", ref _ic3232[1515]) is var _t3233 && Truthy(_t3233) ? _t3233 : ((V)(0D)))), (!GetC(D_1026, "crownZ", ref _ic3232[1517]).IsNullish ? GetC(D_1026, "crownZ", ref _ic3232[1516]) : ((V)((-3D)))));
return default;
}, 2, "", true)));
}, 2, "", true));
}
if (Truthy(GetLen(GetC(E_1028, "pup", ref _ic1110[1519])))) {
V pcx_3234 = default;
V pcy_3235 = default;
V pr_3236 = default;
V BX_3237 = default;
V BY_3238 = default;
V BW_3239 = default;
V BH_3240 = default;
double t_3241 = 0;
double pdt_3242 = 0;
double pj_3243 = 0;
double fb_3244 = 0;
double td_3245 = 0;
double tl_3246 = 0;
double ca_3247 = 0;
double sa_3248 = 0;
double sq_3249 = 0;
double bl_3250 = 0;
{ V _t3251 = (GetC(D_1026, "pupC", ref _ic1110[1520]) is var _t3252 && Truthy(_t3252) ? _t3252 : Arr(((V)(50D)), ((V)(71D)), ((V)(11D))));
{ V _t3253 = ListOf(_t3251);
{ V _t3254 = GetIdx(_t3253, 0D);
pcx_3234 = _t3254; }
{ V _t3255 = GetIdx(_t3253, 1D);
pcy_3235 = _t3255; }
{ V _t3256 = GetIdx(_t3253, 2D);
pr_3236 = _t3256; }
} }
{ V _t3257 = GetC(D_1026, "body", ref _ic1110[1521]);
{ V _t3258 = ListOf(_t3257);
{ V _t3259 = GetIdx(_t3258, 0D);
BX_3237 = _t3259; }
{ V _t3260 = GetIdx(_t3258, 1D);
BY_3238 = _t3260; }
{ V _t3261 = GetIdx(_t3258, 2D);
BW_3239 = _t3261; }
{ V _t3262 = GetIdx(_t3258, 3D);
BH_3240 = _t3262; }
} }
t_3241 = (ToNum(now_1025) / 1000D);
pdt_3242 = (Truthy(GetC(I_1023, "pjT", ref _ic1110[1523])) ? Min(0.05, ((ToNum(now_1025) - ToNum(GetC(I_1023, "pjT", ref _ic1110[1522]))) / 1000D)) : 0.016);
SetC(I_1023, "pjT", now_1025, ref _ic1110[1524]);
SetC(I_1023, "pj", Add((GetC(I_1023, "pj", ref _ic1110[1525]) is var _t3263 && Truthy(_t3263) ? _t3263 : ((V)(0D))), ((V)((((Truthy(InvokeC(NewRegExp(RX4, "dance", ""), "test", ref _mc1343[227], GetC(GetC(I_1023, "cur", ref _ic1110[1526]), "name", ref _ic1110[1527]))) ? 1D : 0D) - ToNum((GetC(I_1023, "pj", ref _ic1110[1528]) is var _t3264 && Truthy(_t3264) ? _t3264 : ((V)(0D))))) * Min(1D, (pdt_3242 * 5D)))))), ref _ic1110[1529]);
pj_3243 = H417(ToNum(GetC(I_1023, "pj", ref _ic1110[1530])));
fb_3244 = (ToNum(Add(pcy_3235, pr_3236)) - 1D);
td_3245 = ((((FdLibm.Sin((t_3241 * 1.3)) * 6D) * (1D - pj_3243)) + ((FdLibm.Sin(((t_3241 * System.Math.PI) * 2D)) * 9D) * pj_3243)) + (H419(ToNum((GetC(I_1023, "ed", ref _ic1110[1531]) is var _t3265 && Truthy(_t3265) ? _t3265 : ((V)(0D)))), (-4D), 4D) * 2D));
tl_3246 = (td_3245 * D2R_11);
ca_3247 = FdLibm.Cos(tl_3246);
sa_3248 = FdLibm.Sin(tl_3246);
sq_3249 = ((((FdLibm.Sin((t_3241 * 2.6)) * 0.03) * (1D - pj_3243)) - ((H419(ToNum((GetC(P_1024, "sq", ref _ic1110[1532]) is var _t3266 && Truthy(_t3266) ? _t3266 : ((V)(0D)))), (-0.3), 0.3) * 0.7) * pj_3243)) + (H419(ToNum((GetC(I_1023, "ld", ref _ic1110[1533]) is var _t3267 && Truthy(_t3267) ? _t3267 : ((V)(0D)))), (-6D), 6D) * 0.008));
bl_3250 = (((ToNum(now_1025) % 3400D) < 150D) ? 0.12 : 1D);
InvokeC(GetC(E_1028, "pup", ref _ic1110[1564]), "forEach", ref _mc1343[228], Fn((V _arrowThis3276, int _argc3268, V el_3274, V i_3275, V _a3272, V _a3273, V[] _rest3269) => {
IC[] _ic3282 = _ic;
V h_3277 = default;
double ea_3278 = 0;
double ec_3279 = 0;
double es_3280 = 0;
double cs_3281 = 0;
h_3277 = GetK(GetC(D_1026, "pup", ref _ic3282[1534]), i_3275);
ea_3278 = (Truthy(GetC(h_3277, "ear", ref _ic3282[1537])) ? ((((-ToNum(GetI(GetC(h_3277, "ear", ref _ic3282[1535]), 2))) * (((5D + ((FdLibm.Sin(((t_3241 * 2.6) - 0.9)) * 5D) * (1D - pj_3243))) + ((System.Math.Abs(FdLibm.Sin((((t_3241 * System.Math.PI) * 2D) - 0.6))) * 16D) * pj_3243)) + (H419(ToNum((GetC(I_1023, "ld", ref _ic3282[1536]) is var _t3283 && Truthy(_t3283) ? _t3283 : ((V)(0D)))), (-6D), 6D) * 1.2))) * D2R_11) - ((td_3245 * 0.5) * D2R_11)) : 0D);
ec_3279 = FdLibm.Cos(ea_3278);
es_3280 = FdLibm.Sin(ea_3278);
cs_3281 = (Truthy(GetC(h_3277, "cheek", ref _ic3282[1538])) ? (1D + (pj_3243 * 0.18)) : 1D);
if (Truthy((((GetC(h_3277, "shine", ref _ic3282[1539]) is var _t3284 && Truthy(_t3284) ? _t3284 : GetC(h_3277, "mouthLine", ref _ic3282[1540])) is var _t3285 && Truthy(_t3285) ? _t3285 : GetC(h_3277, "joy", ref _ic3282[1541])) is var _t3286 && Truthy(_t3286) ? _t3286 : GetC(h_3277, "cheek", ref _ic3282[1542])))) {
Call(set_1085, V.Undef, el_3274, ((V)("opacity")), ((V)(H423((Truthy(GetC(h_3277, "joy", ref _ic3282[1546])) ? pj_3243 : (Truthy(GetC(h_3277, "cheek", ref _ic3282[1545])) ? Min(1D, ToNum(Add((GetC(h_3277, "op", ref _ic3282[1543]) is var _t3287 && Truthy(_t3287) ? _t3287 : ((V)(1D))), ((V)((pj_3243 * 0.4)))))) : (ToNum((GetC(h_3277, "op", ref _ic3282[1544]) is var _t3288 && Truthy(_t3288) ? _t3288 : ((V)(1D)))) * (1D - pj_3243))))))));
}
Call(set_1085, V.Undef, el_3274, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1027, "pup", ref _ic3282[1547]), i_3275), FnTup((V _arrowThis3297, int _argc3289, V x_3295, V y_3296, V _a3293, V _a3294, V[] _rest3290) => {
IC[] _ic3307 = _ic;
double u0_3298 = 0;
double v0_3299 = 0;
double zp_3300 = 0;
double p_3301 = 0;
double q_3302 = 0;
double dx_3303 = 0;
double v_3304 = 0;
double wc_3305 = 0;
double zb_3306 = 0;
if (Truthy(GetC(h_3277, "eye", ref _ic3307[1548]))) {
double dy_3308 = 0;
dy_3308 = (ToNum(y_3296) - ToNum(GetI(GetC(h_3277, "eye", ref _ic3307[1549]), 1)));
y_3296 = ((V)(((ToNum(GetI(GetC(h_3277, "eye", ref _ic3307[1550]), 1)) - (pj_3243 * 0.5)) + (dy_3308 * ((dy_3308 > 0D) ? (bl_3250 * (1D - (1.75 * pj_3243))) : bl_3250)))));
}
if (Truthy(GetC(h_3277, "joy", ref _ic3307[1551]))) {
y_3296 = Add(GetI(GetC(h_3277, "joy", ref _ic3307[1552]), 1), ((V)(((ToNum(y_3296) - ToNum(GetI(GetC(h_3277, "joy", ref _ic3307[1553]), 1))) * Max(0.05, pj_3243)))));
}
if (Truthy(GetC(h_3277, "cheek", ref _ic3307[1554]))) {
x_3295 = Add(GetI(GetC(h_3277, "cheek", ref _ic3307[1555]), 0), ((V)(((ToNum(x_3295) - ToNum(GetI(GetC(h_3277, "cheek", ref _ic3307[1556]), 0))) * cs_3281))));
y_3296 = Add(GetI(GetC(h_3277, "cheek", ref _ic3307[1557]), 1), ((V)(((ToNum(y_3296) - ToNum(GetI(GetC(h_3277, "cheek", ref _ic3307[1558]), 1))) * cs_3281))));
}
if (Truthy(GetC(h_3277, "ear", ref _ic3307[1559]))) {
double p_3309 = 0;
double q_3310 = 0;
p_3309 = (ToNum(x_3295) - ToNum(GetI(GetC(h_3277, "ear", ref _ic3307[1560]), 0)));
q_3310 = (ToNum(y_3296) - ToNum(GetI(GetC(h_3277, "ear", ref _ic3307[1561]), 1)));
x_3295 = ((V)((ToNum(Add(GetI(GetC(h_3277, "ear", ref _ic3307[1562]), 0), ((V)((p_3309 * ec_3279))))) - (q_3310 * es_3280))));
y_3296 = Add(Add(GetI(GetC(h_3277, "ear", ref _ic3307[1563]), 1), ((V)((p_3309 * es_3280)))), ((V)((q_3310 * ec_3279))));
}
u0_3298 = (ToNum(x_3295) - ToNum(pcx_3234));
v0_3299 = (ToNum(y_3296) - ToNum(pcy_3235));
zp_3300 = ((System.Math.Sqrt(Max(0D, (1D - (((u0_3298 * u0_3298) + (v0_3299 * v0_3299)) / (ToNum(pr_3236) * ToNum(pr_3236)))))) * ToNum(pr_3236)) * 0.5);
x_3295 = Add(pcx_3234, ((V)((u0_3298 * (1D - (sq_3249 * 0.5))))));
y_3296 = ((V)((fb_3244 + ((ToNum(y_3296) - fb_3244) * (1D + sq_3249)))));
p_3301 = (ToNum(x_3295) - ToNum(pcx_3234));
q_3302 = (ToNum(y_3296) - fb_3244);
x_3295 = ((V)((ToNum(Add(pcx_3234, ((V)((p_3301 * ca_3247))))) - (q_3302 * sa_3248))));
y_3296 = ((V)(((fb_3244 + (p_3301 * sa_3248)) + (q_3302 * ca_3247))));
dx_3303 = (ToNum(x_3295) - ToNum(BX_3237));
v_3304 = H419(((ToNum(y_3296) - ToNum(BY_3238)) / ToNum(BH_3240)), (-1D), 1D);
wc_3305 = (ToNum(BW_3239) * System.Math.Sqrt((1D - ((v_3304 * v_3304) * 0.36))));
zb_3306 = System.Math.Sqrt(Max(0D, ((wc_3305 * wc_3305) - (dx_3303 * dx_3303))));
return CallT(glob_1063, V.Undef, Add(Add(BX_3237, ((V)((dx_3303 * cyb_1046)))), ((V)(((zb_3306 + zp_3300) * syb_1047)))), y_3296);
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
Call(set_1085, V.Undef, GetC(GetC(I_1023, "pg", ref _ic1110[1565]), "pup", ref _ic1110[1566]), ((V)("opacity")), ((V)(H423(H417(((cyb_1046 + 0.15) / 0.35))))));
}
if (Truthy(GetC(E_1028, "cr", ref _ic1110[1567]))) {
V C_3311 = default;
V Q_3312 = default;
double N_3313 = 0;
V W_3314 = default;
V ty_3315 = default;
V keys2_3316 = default;
V RB_3317 = default;
V rS_3318 = default;
V pt_3319 = default;
V dep_3320 = default;
V P2_3321 = default;
V hx_3322 = default;
V cD_3323 = default;
V cB_3324 = default;
V cL_3325 = default;
V mix_3326 = default;
V vis_3327 = default;
double k0_3328 = 0;
V run_3329 = default;
V line_3330 = default;
Call(set_1085, V.Undef, GetI(GetC(GetC(E_1028, "cr", ref _ic1110[1568]), "mk", ref _ic1110[1569]), 0), ((V)("d")), InvokeC(GetC(E_1028, "body", ref _ic1110[1570]), "getAttribute", ref _mc1343[229], ((V)("d"))));
Call(set_1085, V.Undef, GetI(GetC(GetC(E_1028, "cr", ref _ic1110[1571]), "mk", ref _ic1110[1572]), 1), ((V)("d")), skD_1088);
C_3311 = GetC(GetC(D_1026, "collar", ref _ic1110[1573]), "ring", ref _ic1110[1574]);
Q_3312 = GetC(E_1028, "cr", ref _ic1110[1575]);
N_3313 = 48D;
W_3314 = GetC(C_3311, "w", ref _ic1110[1576]);
ty_3315 = Fn((V _arrowThis3338, int _argc3331, V t_3337, V _a3334, V _a3335, V _a3336, V[] _rest3332) => {
IC[] _ic3340 = _ic;
double c_3339 = 0;
c_3339 = FdLibm.Cos(ToNum(t_3337));
return Add(GetC(C_3311, "ys", ref _ic3340[1577]), ((V)(((ToNum(((c_3339 >= 0D) ? GetC(C_3311, "af", ref _ic3340[1578]) : GetC(C_3311, "ab", ref _ic3340[1579]))) * c_3339) * c_3339))));
return default;
}, 1, "", true);
keys2_3316 = keys_1091;
SetC(keys2_3316, "collar", ((V)(1.5)), ref _ic1110[1580]);
RB_3317 = GetC(D_1026, "body", ref _ic1110[1581]);
rS_3318 = Fn((V _arrowThis3348, int _argc3341, V y_3347, V _a3344, V _a3345, V _a3346, V[] _rest3342) => {
IC[] _ic3351 = _ic;
double a_3349 = 0;
double b_3350 = 0;
a_3349 = ((ToNum(y_3347) - ToNum(HY_1032)) / ToNum(SRY_1036));
b_3350 = ((ToNum(y_3347) - ToNum(GetI(RB_3317, 1))) / ToNum(GetI(RB_3317, 3)));
return Add(((V)(Max((((a_3349 * a_3349) < 1D) ? (ToNum(SR_1034) * System.Math.Sqrt((1D - (a_3349 * a_3349)))) : 0D), (((b_3350 * b_3350) < 1D) ? (ToNum(GetI(RB_3317, 2)) * System.Math.Sqrt((1D - (b_3350 * b_3350)))) : 0D)))), (GetC(C_3311, "pad", ref _ic3351[1582]) is var _t3352 && Truthy(_t3352) ? _t3352 : ((V)(0.25))));
return default;
}, 1, "", true);
pt_3319 = FnTup((V _arrowThis3361, int _argc3353, V t_3359, V dy_3360, V _a3357, V _a3358, V[] _rest3354) => {
V y_3362 = default;
V r_3363 = default;
y_3362 = Add(Call(ty_3315, V.Undef, t_3359), dy_3360);
r_3363 = Call(rS_3318, V.Undef, y_3362);
return CallT(byw_1083, V.Undef, ((V)((50D + (ToNum(r_3363) * FdLibm.Sin(ToNum(t_3359)))))), y_3362, ((V)((ToNum(r_3363) * FdLibm.Cos(ToNum(t_3359))))));
return default;
}, 2, "", true);
dep_3320 = Fn((V _arrowThis3371, int _argc3364, V t_3370, V _a3367, V _a3368, V _a3369, V[] _rest3365) => {
IC[] _ic3372 = _ic;
return ((V)(((((-ToNum(GetC(C_3311, "rx", ref _ic3372[1583]))) * FdLibm.Sin(ToNum(t_3370))) * syb_1047) + ((ToNum(GetC(C_3311, "rz", ref _ic3372[1584])) * FdLibm.Cos(ToNum(t_3370))) * cyb_1046))));
}, 1, "", true);
P2_3321 = Fn((V _arrowThis3380, int _argc3373, V q_3379, V _a3376, V _a3377, V _a3378, V[] _rest3374) => {
return ((V)(JsStrBuf.Begin().N(H423(ToNum(GetI(q_3379, 0)))).S(" ").N(H423(ToNum(GetI(q_3379, 1)))).End()));
}, 1, "", true);
hx_3322 = FnTup((V _arrowThis3388, int _argc3381, V c_3387, V _a3384, V _a3385, V _a3386, V[] _rest3382) => {
MC[] _mc3389 = _mc;
return new Tup(((V)(ParseInt(InvokeC(c_3387, "slice", ref _mc3389[230], ((V)(1D)), ((V)(3D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3387, "slice", ref _mc3389[231], ((V)(3D)), ((V)(5D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3387, "slice", ref _mc3389[232], ((V)(5D)), ((V)(7D))), ((V)(16D))))));
}, 1, "", true);
cD_3323 = Call(hx_3322, V.Undef, GetC(C_3311, "dark", ref _ic1110[1585]));
cB_3324 = Call(hx_3322, V.Undef, GetC(GetC(D_1026, "collar", ref _ic1110[1586]), "fill", ref _ic1110[1587]));
cL_3325 = Call(hx_3322, V.Undef, GetC(C_3311, "light", ref _ic1110[1588]));
mix_3326 = Fn((V _arrowThis3399, int _argc3390, V a_3396, V b_3397, V f_3398, V _a3395, V[] _rest3391) => {
MC[] _mc3409 = _mc;
return InvokeC(a_3396, "map", ref _mc3409[233], Fn((V _arrowThis3408, int _argc3400, V v_3406, V i_3407, V _a3404, V _a3405, V[] _rest3401) => {
return ((V)(Round(ToNum(Add(v_3406, ((V)(((ToNum(GetK(b_3397, i_3407)) - ToNum(v_3406)) * ToNum(f_3398)))))))));
}, 2, "", true));
}, 3, "", true);
vis_3327 = Arr();
{
double i_3410 = 0;
i_3410 = 0D;
while (true) {
if (!((i_3410 < N_3313))) break;
double t0_3412 = 0;
double t1_3413 = 0;
double tm_3414 = 0;
V seg_3415 = default;
double nx_3416 = 0;
double nz_3417 = 0;
double lam_3418 = 0;
V col_3419 = default;
V cs_3420 = default;
t0_3412 = ((i_3410 / N_3313) * TAU_12);
t1_3413 = (((i_3410 + 1D) / N_3313) * TAU_12);
tm_3414 = ((t0_3412 + t1_3413) / 2D);
seg_3415 = GetIdx(GetC(Q_3312, "segs", ref _ic1110[1589]), i_3410);
if (LeN(Call(dep_3320, V.Undef, ((V)(tm_3414))), 0D)) {
InvokeC(seg_3415, "setAttribute", ref _mc1343[234], ((V)("d")), ((V)("")));
goto _cont3411;
}
PushC(vis_3327, ref _mc1343[235], ((V)(i_3410)));
nx_3416 = ((FdLibm.Sin(tm_3414) * cyb_1046) + (FdLibm.Cos(tm_3414) * syb_1047));
nz_3417 = (((-FdLibm.Sin(tm_3414)) * syb_1047) + (FdLibm.Cos(tm_3414) * cyb_1046));
lam_3418 = H419(((((-0.42) * nx_3416) + (0.9 * nz_3417)) / 0.993), 0D, 1D);
col_3419 = ((lam_3418 < 0.6) ? Call(mix_3326, V.Undef, cD_3323, cB_3324, ((V)((lam_3418 / 0.6)))) : Call(mix_3326, V.Undef, cB_3324, cL_3325, ((V)((((lam_3418 - 0.6) / 0.4) * 0.45)))));
cs_3420 = ((V)(JsStrBuf.Begin().S("rgb(").V(InvokeC(col_3419, "join", ref _mc1343[236], ((V)(",")))).S(")").End()));
Call(set_1085, V.Undef, seg_3415, ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3319, V.Undef, ((V)(t0_3412)), ((V)(0D))), Call(pt_3319, V.Undef, ((V)(t1_3413)), ((V)(0D))), Call(pt_3319, V.Undef, ((V)(t1_3413)), W_3314), Call(pt_3319, V.Undef, ((V)(t0_3412)), W_3314)), "map", ref _mc1343[237], P2_3321), "join", ref _mc1343[238], ((V)("L")))).S("Z").End())));
Call(set_1085, V.Undef, seg_3415, ((V)("fill")), cs_3420);
Call(set_1085, V.Undef, seg_3415, ((V)("stroke")), cs_3420);
_cont3411: ;
i_3410++;
}
}
k0_3328 = 0D;
{
double j_3421 = 0;
j_3421 = 0D;
while (true) {
if (!(Lt(((V)(j_3421)), GetLen(vis_3327)))) break;
if (!SEqN(GetIdx(vis_3327, ((ToNum(Add(((V)(j_3421)), GetLen(vis_3327))) - 1D) % ToNum(GetLen(vis_3327)))), ((ToNum(Add(GetIdx(vis_3327, j_3421), ((V)(N_3313)))) - 1D) % N_3313))) {
k0_3328 = j_3421;
break;
}
j_3421++;
}
}
run_3329 = InvokeC(InvokeC(vis_3327, "slice", ref _mc1343[240], ((V)(k0_3328))), "concat", ref _mc1343[241], InvokeC(vis_3327, "slice", ref _mc1343[239], ((V)(0D)), ((V)(k0_3328))));
line_3330 = Fn((V _arrowThis3430, int _argc3423, V dy_3429, V _a3426, V _a3427, V _a3428, V[] _rest3424) => {
MC[] _mc3439 = _mc;
return ((V)((Truthy(GetLen(run_3329)) ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(run_3329, "map", ref _mc3439[242], Fn((V _arrowThis3438, int _argc3431, V i_3437, V _a3434, V _a3435, V _a3436, V[] _rest3432) => {
return Call(P2_3321, V.Undef, Call(pt_3319, V.Undef, ((V)(((ToNum(i_3437) / N_3313) * TAU_12))), dy_3429));
}, 1, "", true)), "concat", ref _mc3439[243], Arr(Call(P2_3321, V.Undef, Call(pt_3319, V.Undef, ((V)(((ToNum(Add(GetIdx(run_3329, (ToNum(GetLen(run_3329)) - 1D)), ((V)(1D)))) / N_3313) * TAU_12))), dy_3429)))), "join", ref _mc3439[244], ((V)("L")))).End() : "")));
}, 1, "", true);
Call(set_1085, V.Undef, GetC(Q_3312, "sh", ref _ic1110[1590]), ((V)("d")), Call(line_3330, V.Undef, Add(W_3314, ((V)(0.7)))));
Call(set_1085, V.Undef, GetC(Q_3312, "hl", ref _ic1110[1591]), ((V)("d")), Call(line_3330, V.Undef, ((V)(0.45))));
Call(set_1085, V.Undef, GetC(Q_3312, "lo", ref _ic1110[1592]), ((V)("d")), Call(line_3330, V.Undef, ((V)((ToNum(W_3314) - 0.35)))));
Call(set_1085, V.Undef, GetC(Q_3312, "st", ref _ic1110[1593]), ((V)("d")), Call(line_3330, V.Undef, ((V)((ToNum(W_3314) * 0.5)))));
{
V db_3440 = default;
double o_3441 = 0;
double d1_3442 = 0;
double d2_3443 = 0;
V Bq_3444 = default;
db_3440 = Call(dep_3320, V.Undef, ((V)(System.Math.PI)));
o_3441 = H417(((ToNum(db_3440) - 5D) / 5D));
d1_3442 = (2.4 / ToNum(GetC(C_3311, "rz", ref _ic1110[1594])));
d2_3443 = (1.25 / ToNum(GetC(C_3311, "rz", ref _ic1110[1595])));
Bq_3444 = Fn((V _arrowThis3454, int _argc3445, V a_3451, V y0_3452, V y1_3453, V _a3450, V[] _rest3446) => {
MC[] _mc3455 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3319, V.Undef, ((V)((System.Math.PI - ToNum(a_3451)))), y0_3452), Call(pt_3319, V.Undef, Add(((V)(System.Math.PI)), a_3451), y0_3452), Call(pt_3319, V.Undef, Add(((V)(System.Math.PI)), a_3451), y1_3453), Call(pt_3319, V.Undef, ((V)((System.Math.PI - ToNum(a_3451)))), y1_3453)), "map", ref _mc3455[245], P2_3321), "join", ref _mc3455[246], ((V)("L")))).S("Z").End()));
}, 3, "", true);
if ((o_3441 > 0.01)) {
Call(set_1085, V.Undef, GetC(Q_3312, "bk", ref _ic1110[1596]), ((V)("d")), Call(Bq_3444, V.Undef, ((V)(d1_3442)), ((V)((-0.9))), Add(W_3314, ((V)(0.9)))));
Call(set_1085, V.Undef, GetC(Q_3312, "bki", ref _ic1110[1597]), ((V)("d")), Call(Bq_3444, V.Undef, ((V)(d2_3443)), ((V)(0.25)), ((V)((ToNum(W_3314) - 0.25)))));
Call(set_1085, V.Undef, GetC(Q_3312, "bkp", ref _ic1110[1598]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(P2_3321, V.Undef, Call(pt_3319, V.Undef, ((V)((System.Math.PI - d2_3443))), ((V)((ToNum(W_3314) / 2D)))))).S("L").V(Call(P2_3321, V.Undef, Call(pt_3319, V.Undef, ((V)((System.Math.PI + (d1_3442 * 0.15)))), ((V)((ToNum(W_3314) / 2D)))))).End())));
} else {
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1343[247], Fn((V _arrowThis3463, int _argc3456, V k_3462, V _a3459, V _a3460, V _a3461, V[] _rest3457) => {
return Call(set_1085, V.Undef, GetK(Q_3312, k_3462), ((V)("d")), ((V)("")));
}, 1, "", true));
}
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1343[248], Fn((V _arrowThis3471, int _argc3464, V k_3470, V _a3467, V _a3468, V _a3469, V[] _rest3465) => {
return Call(set_1085, V.Undef, GetK(Q_3312, k_3470), ((V)("opacity")), ((V)(H423(o_3441))));
}, 1, "", true));
}
{
V T_3472 = default;
Tup A_3473 = default;
V df_3474 = default;
double o_3475 = 0;
V G2_3476 = default;
double dt_3477 = 0;
double vx_3478 = 0;
double vy_3479 = 0;
double ax_3480 = 0;
double ay_3481 = 0;
V Lh_3482 = default;
double g_3483 = 0;
V a_3484 = default;
Tup rc_3485 = default;
V tc_3486 = default;
double fx_3487 = 0;
V rot_3488 = default;
T_3472 = GetC(D_1026, "tag", ref _ic1110[1599]);
A_3473 = CallT(pt_3319, V.Undef, ((V)(0D)), Add(W_3314, ((V)(0.2))));
df_3474 = Call(dep_3320, V.Undef, ((V)(0D)));
o_3475 = H417(((cyb_1046 + 0.06) / 0.16));
G2_3476 = (GetC(I_1023, "tgp", ref _ic1110[1600]) is var _t3489 && Truthy(_t3489) ? _t3489 : SetC(I_1023, "tgp", Lit(ref _sh[23], _ln[23], ((V)(0D)), ((V)(0D)), A_3473.Get(0), A_3473.Get(1), ((V)(0D)), ((V)(0D)), now_1025), ref _ic1110[1601]));
dt_3477 = H419(((ToNum(now_1025) - ToNum(GetC(G2_3476, "t", ref _ic1110[1602]))) / 1000D), 0.001, 0.05);
vx_3478 = ((ToNum(A_3473.Get(0)) - ToNum(GetC(G2_3476, "x", ref _ic1110[1603]))) / dt_3477);
vy_3479 = ((ToNum(A_3473.Get(1)) - ToNum(GetC(G2_3476, "y", ref _ic1110[1604]))) / dt_3477);
ax_3480 = H419(((vx_3478 - ToNum(GetC(G2_3476, "vx", ref _ic1110[1605]))) / dt_3477), (-4000D), 4000D);
ay_3481 = H419(((vy_3479 - ToNum(GetC(G2_3476, "vy", ref _ic1110[1606]))) / dt_3477), (-4000D), 4000D);
Lh_3482 = Add(GetC(T_3472, "r", ref _ic1110[1607]), ((V)(1.7)));
g_3483 = 700D;
OpSetC(G2_3476, "v", 0, ((V)(((((((-(g_3483 - ay_3481)) / ToNum(Lh_3482)) * FdLibm.Sin(ToNum(GetC(G2_3476, "a", ref _ic1110[1608])))) - ((ax_3480 / ToNum(Lh_3482)) * FdLibm.Cos(ToNum(GetC(G2_3476, "a", ref _ic1110[1609]))))) - (3.2 * ToNum(GetC(G2_3476, "v", ref _ic1110[1610])))) * dt_3477))), ref _ic1110[1611]);
SetC(G2_3476, "a", ((V)(H419(ToNum(Add(GetC(G2_3476, "a", ref _ic1110[1612]), ((V)((ToNum(GetC(G2_3476, "v", ref _ic1110[1613])) * dt_3477))))), (-0.95), 0.95))), ref _ic1110[1614]);
SetC(G2_3476, "x", A_3473.Get(0), ref _ic1110[1615]);
SetC(G2_3476, "y", A_3473.Get(1), ref _ic1110[1616]);
SetC(G2_3476, "vx", ((V)(vx_3478)), ref _ic1110[1617]);
SetC(G2_3476, "vy", ((V)(vy_3479)), ref _ic1110[1618]);
SetC(G2_3476, "t", now_1025, ref _ic1110[1619]);
a_3484 = Add(GetC(G2_3476, "a", ref _ic1110[1620]), ((V)((FdLibm.Sin((ToNum(now_1025) / 900D)) * 0.035))));
rc_3485 = new Tup(Add(A_3473.Get(0), ((V)((FdLibm.Sin(ToNum(a_3484)) * 1.1)))), Add(A_3473.Get(1), ((V)((FdLibm.Cos(ToNum(a_3484)) * 1.1)))));
tc_3486 = Arr(Add(A_3473.Get(0), ((V)((FdLibm.Sin(ToNum(a_3484)) * ToNum(Lh_3482))))), Add(A_3473.Get(1), ((V)((FdLibm.Cos(ToNum(a_3484)) * ToNum(Lh_3482))))));
fx_3487 = (0.22 + (0.78 * System.Math.Abs(cyb_1046)));
rot_3488 = ((V)(JsStrBuf.Begin().S("rotate(").N(H423(((-ToNum(a_3484)) / D2R_11))).S(" ").V(InvokeC(Call(P2_3321, V.Undef, tc_3486), "replace", ref _mc1343[249], ((V)(" ")), ((V)(" ")))).S(")").End()));
Call(set_1085, V.Undef, GetC(Q_3312, "rg", ref _ic1110[1621]), ((V)("cx")), ((V)(H423(ToNum(rc_3485.Get(0))))));
Call(set_1085, V.Undef, GetC(Q_3312, "rg", ref _ic1110[1622]), ((V)("cy")), ((V)(H423(ToNum(rc_3485.Get(1))))));
Call(set_1085, V.Undef, GetC(Q_3312, "rg", ref _ic1110[1623]), ((V)("rx")), ((V)(H423((1.05 * fx_3487)))));
Call(set_1085, V.Undef, GetC(Q_3312, "rg", ref _ic1110[1624]), ((V)("ry")), ((V)(1.05)));
InvokeC(Arr(Arr(GetC(Q_3312, "tg", ref _ic1110[1627]), ((V)(1D))), Arr(GetC(Q_3312, "ti", ref _ic1110[1628]), ((V)(0.62)))), "forEach", ref _mc1343[250], Fn((V _arrowThis3501, int _argc3490, V _a3492, V _a3493, V _a3494, V _a3495, V[] _rest3491) => {
IC[] _ic3502 = _ic;
V e_3498 = default;
V k_3500 = default;
{ V _t3496 = ListOf(_a3492);
{ V _t3497 = GetIdx(_t3496, 0D);
e_3498 = _t3497; }
{ V _t3499 = GetIdx(_t3496, 1D);
k_3500 = _t3499; }
}
Call(set_1085, V.Undef, e_3498, ((V)("cx")), ((V)(H423(ToNum(GetI(tc_3486, 0))))));
Call(set_1085, V.Undef, e_3498, ((V)("cy")), ((V)(H423(ToNum(GetI(tc_3486, 1))))));
Call(set_1085, V.Undef, e_3498, ((V)("rx")), ((V)(H423(((ToNum(GetC(T_3472, "r", ref _ic3502[1625])) * ToNum(k_3500)) * fx_3487)))));
Call(set_1085, V.Undef, e_3498, ((V)("ry")), ((V)(H423((ToNum(GetC(T_3472, "r", ref _ic3502[1626])) * ToNum(k_3500))))));
Call(set_1085, V.Undef, e_3498, ((V)("transform")), rot_3488);
return default;
}, 1, "", true));
Call(set_1085, V.Undef, GetC(Q_3312, "gl", ref _ic1110[1629]), ((V)("cx")), ((V)(H423((ToNum(GetI(tc_3486, 0)) - ((ToNum(GetC(T_3472, "r", ref _ic1110[1630])) * 0.38) * fx_3487))))));
Call(set_1085, V.Undef, GetC(Q_3312, "gl", ref _ic1110[1631]), ((V)("cy")), ((V)(H423((ToNum(GetI(tc_3486, 1)) - (ToNum(GetC(T_3472, "r", ref _ic1110[1632])) * 0.42))))));
Call(set_1085, V.Undef, GetC(Q_3312, "gl", ref _ic1110[1633]), ((V)("rx")), ((V)(H423(((ToNum(GetC(T_3472, "r", ref _ic1110[1634])) * 0.3) * fx_3487)))));
Call(set_1085, V.Undef, GetC(Q_3312, "gl", ref _ic1110[1635]), ((V)("ry")), ((V)(H423((ToNum(GetC(T_3472, "r", ref _ic1110[1636])) * 0.2)))));
Call(set_1085, V.Undef, GetC(Q_3312, "gl", ref _ic1110[1637]), ((V)("transform")), rot_3488);
InvokeC(Arr(GetC(Q_3312, "rg", ref _ic1110[1638]), GetC(Q_3312, "tg", ref _ic1110[1639]), GetC(Q_3312, "ti", ref _ic1110[1640])), "forEach", ref _mc1343[251], Fn((V _arrowThis3510, int _argc3503, V e_3509, V _a3506, V _a3507, V _a3508, V[] _rest3504) => {
return Call(set_1085, V.Undef, e_3509, ((V)("opacity")), ((V)(H423(o_3475))));
}, 1, "", true));
Call(set_1085, V.Undef, GetC(Q_3312, "gl", ref _ic1110[1641]), ((V)("opacity")), ((V)(H423((o_3475 * 0.75)))));
}
}
if (Truthy(GetC(E_1028, "collar", ref _ic1110[1642]))) {
if (Truthy(GetC(GetC(D_1026, "collar", ref _ic1110[1643]), "head", ref _ic1110[1644]))) {
V T_3511 = default;
double fa_3512 = 0;
double ca_3513 = 0;
double sa_3514 = 0;
double fl_3515 = 0;
T_3511 = (GetC(D_1026, "tag", ref _ic1110[1645]) is var _t3516 && Truthy(_t3516) ? _t3516 : Lit(ref _sh[24], _ln[24], ((V)(50D)), ((V)(66D))));
fa_3512 = (((((((-ToNum((GetC(I_1023, "ed", ref _ic1110[1646]) is var _t3517 && Truthy(_t3517) ? _t3517 : ((V)(0D))))) * 4D) + (ToNum(GetC(P_1024, "lean", ref _ic1110[1647])) * 1.5)) + (ToNum(GetC(P_1024, "htilt", ref _ic1110[1648])) * 0.4)) - (ToNum((GetC(I_1023, "ld", ref _ic1110[1649]) is var _t3518 && Truthy(_t3518) ? _t3518 : ((V)(0D)))) * 1.2)) + (FdLibm.Sin((ToNum(now_1025) / 520D)) * 2D)) * D2R_11);
ca_3513 = FdLibm.Cos(fa_3512);
sa_3514 = FdLibm.Sin(fa_3512);
fl_3515 = ((1D + (FdLibm.Sin((ToNum(now_1025) / 430D)) * 0.05)) + (H419(ToNum((GetC(I_1023, "ld", ref _ic1110[1650]) is var _t3519 && Truthy(_t3519) ? _t3519 : ((V)(0D)))), (-10D), 10D) * 0.012));
Call(set_1085, V.Undef, GetC(E_1028, "collar", ref _ic1110[1651]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1027, "collar", ref _ic1110[1652]), FnTup((V _arrowThis3528, int _argc3520, V x_3526, V y_3527, V _a3524, V _a3525, V[] _rest3521) => {
IC[] _ic3531 = _ic;
double u_3529 = 0;
double v_3530 = 0;
u_3529 = ((ToNum(x_3526) - ToNum(GetC(T_3511, "x", ref _ic3531[1653]))) * fl_3515);
v_3530 = (ToNum(y_3527) - ToNum(GetC(T_3511, "y", ref _ic3531[1654])));
return CallT(face_1073, V.Undef, ((V)((ToNum(Add(GetC(T_3511, "x", ref _ic3531[1655]), ((V)((u_3529 * ca_3513))))) - (v_3530 * sa_3514)))), Add(Add(GetC(T_3511, "y", ref _ic3531[1656]), ((V)((u_3529 * sa_3514)))), ((V)((v_3530 * ca_3513)))));
return default;
}, 2, "", true)));
Call(set_1085, V.Undef, GetC(E_1028, "collar", ref _ic1110[1657]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1077, V.Undef, GetC(T_3511, "x", ref _ic1110[1658]), GetC(T_3511, "y", ref _ic1110[1659])))))));
} else {
if (Truthy(GetC(GetC(D_1026, "collar", ref _ic1110[1660]), "body", ref _ic1110[1661]))) {
V T_3532 = default;
V cz_3533 = default;
double fa_3534 = 0;
double ca_3535 = 0;
double sa_3536 = 0;
double fl_3537 = 0;
T_3532 = GetC(D_1026, "tag", ref _ic1110[1662]);
cz_3533 = (GetC(GetC(D_1026, "collar", ref _ic1110[1663]), "z", ref _ic1110[1664]) is var _t3538 && Truthy(_t3538) ? _t3538 : ((V)(14D)));
fa_3534 = ((((FdLibm.Sin((ToNum(now_1025) / 520D)) * 3D) + (ToNum(GetC(P_1024, "lean", ref _ic1110[1665])) * 1.5)) - (ToNum((GetC(I_1023, "ld", ref _ic1110[1666]) is var _t3539 && Truthy(_t3539) ? _t3539 : ((V)(0D)))) * 1.2)) * D2R_11);
ca_3535 = FdLibm.Cos(fa_3534);
sa_3536 = FdLibm.Sin(fa_3534);
fl_3537 = (1D + (FdLibm.Sin((ToNum(now_1025) / 430D)) * 0.05));
Call(set_1085, V.Undef, GetC(E_1028, "collar", ref _ic1110[1667]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1027, "collar", ref _ic1110[1668]), FnTup((V _arrowThis3548, int _argc3540, V x_3546, V y_3547, V _a3544, V _a3545, V[] _rest3541) => {
IC[] _ic3551 = _ic;
double u_3549 = 0;
double v_3550 = 0;
u_3549 = ((ToNum(x_3546) - ToNum(GetC(T_3532, "x", ref _ic3551[1669]))) * fl_3537);
v_3550 = (ToNum(y_3547) - ToNum(GetC(T_3532, "y", ref _ic3551[1670])));
return CallT(byw_1083, V.Undef, ((V)((ToNum(Add(GetC(T_3532, "x", ref _ic3551[1671]), ((V)((u_3549 * ca_3535))))) - (v_3550 * sa_3536)))), Add(Add(GetC(T_3532, "y", ref _ic3551[1672]), ((V)((u_3549 * sa_3536)))), ((V)((v_3550 * ca_3535)))), cz_3533);
return default;
}, 2, "", true)));
Call(set_1085, V.Undef, GetC(E_1028, "collar", ref _ic1110[1673]), ((V)("opacity")), ((V)(H423(H417((ToNum(Call(bywZ_1084, V.Undef, GetC(T_3532, "x", ref _ic1110[1674]), cz_3533)) / 4D))))));
} else {
Call(set_1085, V.Undef, GetC(E_1028, "collar", ref _ic1110[1675]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1027, "collar", ref _ic1110[1676]), glob_1063));
}
}
}
if (Truthy((GetC(E_1028, "tag", ref _ic1110[1677]) is var _t3552 && !Truthy(_t3552) ? _t3552 : GetC(GetC(D_1026, "collar", ref _ic1110[1678]), "head", ref _ic1110[1679])))) {
V T_3553 = default;
T_3553 = GetC(D_1026, "tag", ref _ic1110[1680]);
Call(set_1085, V.Undef, GetC(E_1028, "tag", ref _ic1110[1681]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, GetC(T_3553, "x", ref _ic1110[1682]), GetC(T_3553, "y", ref _ic1110[1683]), GetC(T_3553, "r", ref _ic1110[1684]), GetC(T_3553, "r", ref _ic1110[1685]), ((V)(0D)), ((V)(8D))), face_1073));
Call(set_1085, V.Undef, GetC(E_1028, "tag", ref _ic1110[1686]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1077, V.Undef, GetC(T_3553, "x", ref _ic1110[1687]), GetC(T_3553, "y", ref _ic1110[1688])))))));
} else {
if (Truthy((GetC(E_1028, "tag", ref _ic1110[1689]) is var _t3554 && !Truthy(_t3554) ? _t3554 : GetC(GetC(D_1026, "collar", ref _ic1110[1690]), "body", ref _ic1110[1691])))) {
V T_3555 = default;
V cz_3556 = default;
T_3555 = GetC(D_1026, "tag", ref _ic1110[1692]);
cz_3556 = Add((GetC(GetC(D_1026, "collar", ref _ic1110[1693]), "z", ref _ic1110[1694]) is var _t3557 && Truthy(_t3557) ? _t3557 : ((V)(14D))), ((V)(0.5)));
Call(set_1085, V.Undef, GetC(E_1028, "tag", ref _ic1110[1695]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, GetC(T_3555, "x", ref _ic1110[1696]), GetC(T_3555, "y", ref _ic1110[1697]), GetC(T_3555, "r", ref _ic1110[1698]), GetC(T_3555, "r", ref _ic1110[1699]), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis3566, int _argc3558, V x_3564, V y_3565, V _a3562, V _a3563, V[] _rest3559) => {
return CallT(byw_1083, V.Undef, x_3564, y_3565, cz_3556);
}, 2, "", true)));
Call(set_1085, V.Undef, GetC(E_1028, "tag", ref _ic1110[1700]), ((V)("opacity")), ((V)(H423(H417((ToNum(Call(bywZ_1084, V.Undef, GetC(T_3555, "x", ref _ic1110[1701]), cz_3556)) / 4D))))));
} else {
if (Truthy(GetC(E_1028, "tag", ref _ic1110[1702]))) {
V T_3567 = default;
double sw_3568 = 0;
double cz_3569 = 0;
V tx_3570 = default;
V ty_3571 = default;
double X_3572 = 0;
T_3567 = GetC(D_1026, "tag", ref _ic1110[1703]);
sw_3568 = ((((((-ToNum((GetC(I_1023, "ed", ref _ic1110[1704]) is var _t3573 && Truthy(_t3573) ? _t3573 : ((V)(0D))))) * 6D) + (FdLibm.Sin((ToNum(now_1025) / 360D)) * 4D)) + (ToNum(GetC(P_1024, "lean", ref _ic1110[1705])) * 2D)) - (ToNum((GetC(I_1023, "ld", ref _ic1110[1706]) is var _t3574 && Truthy(_t3574) ? _t3574 : ((V)(0D)))) * 1.5)) * D2R_11);
cz_3569 = 13D;
tx_3570 = Add(GetC(T_3567, "x", ref _ic1110[1707]), ((V)(((FdLibm.Sin(sw_3568) * ToNum(GetC(T_3567, "r", ref _ic1110[1708]))) * 1.2))));
ty_3571 = Add(GetC(T_3567, "y", ref _ic1110[1709]), ((V)(((FdLibm.Cos(sw_3568) - 1D) * ToNum(GetC(T_3567, "r", ref _ic1110[1710]))))));
X_3572 = ((50D + ((ToNum(tx_3570) - 50D) * cyb_1046)) + (cz_3569 * syb_1047));
Call(set_1085, V.Undef, GetC(E_1028, "tag", ref _ic1110[1711]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, ((V)(X_3572)), ty_3571, ((V)((ToNum(GetC(T_3567, "r", ref _ic1110[1712])) * (0.75 + (0.25 * System.Math.Abs(cyb_1046)))))), GetC(T_3567, "r", ref _ic1110[1713]), ((V)(0D)), ((V)(8D))), glob_1063));
Call(set_1085, V.Undef, GetC(E_1028, "tag", ref _ic1110[1714]), ((V)("opacity")), ((V)(H423(H417(((((-(ToNum(tx_3570) - 50D)) * syb_1047) + (cz_3569 * cyb_1046)) / 4D))))));
}
}
}
SetC(I_1023, "topW", Call(headT_1069, V.Undef, ((V)(50D)), GetC(D_1026, "top", ref _ic1110[1715])), ref _ic1110[1716]);
SetC(GetC(I_1023, "W", ref _ic1110[1718]), "head", GetC(I_1023, "topW", ref _ic1110[1717]), ref _ic1110[1719]);
gl_1107 = Max(0D, ToNum(GetC(P_1024, "lift", ref _ic1110[1720])));
Call(set_1085, V.Undef, GetC(I_1023, "shadow", ref _ic1110[1721]), ((V)("cx")), ((V)(H423(ToNum(Add(Add(((V)(50D)), GetC(P_1024, "x", ref _ic1110[1722])), ((V)((ToNum(GetC(P_1024, "lean", ref _ic1110[1723])) * 0.15)))))))));
Call(set_1085, V.Undef, GetC(I_1023, "shadow", ref _ic1110[1724]), ((V)("cy")), ((V)(H423(ToNum(Add(G_1029, ((V)(0.6))))))));
Call(set_1085, V.Undef, GetC(I_1023, "shadow", ref _ic1110[1725]), ((V)("rx")), ((V)(H423(((25D * (1D + (sq_1057 * 0.45))) * (1D - (gl_1107 / 70D)))))));
Call(set_1085, V.Undef, GetC(I_1023, "shadow", ref _ic1110[1726]), ((V)("ry")), ((V)(H423((3.6 * (1D - (gl_1107 / 90D)))))));
Call(set_1085, V.Undef, GetC(I_1023, "shadow", ref _ic1110[1727]), ((V)("opacity")), ((V)(H423((((0.2 * ToNum((Truthy((GetC(I_1023, "lt", ref _ic1110[1731]) is var _t3576 && !Truthy(_t3576) ? _t3576 : GetC(GetC(I_1023, "lt", ref _ic1110[1732]), "L", ref _ic1110[1733]))) ? (GetC(GetC(GetC(I_1023, "lt", ref _ic1110[1728]), "L", ref _ic1110[1729]), "contact", ref _ic1110[1730]) is var _t3575 && Truthy(_t3575) ? _t3575 : ((V)(1D))) : ((V)(1D))))) * (1D - (gl_1107 / 50D))) * (1D - H419(ToNum((GetC(P_1024, "dbb", ref _ic1110[1734]) is var _t3577 && Truthy(_t3577) ? _t3577 : ((V)(0D)))), 0D, 1D)))))));
if (Truthy(GetC(I_1023, "lt", ref _ic1110[1735]))) {
Call(litTick_105, V.Undef, I_1023, P_1024, G_1029, ((V)(sq_1057)), ((V)(gl_1107)));
}
if (Truthy((GetC(I_1023, "propArm", ref _ic1110[1736]) is var _t3578 && !Truthy(_t3578) ? _t3578 : (!GetK(keys_1091, GetC(I_1023, "propArm", ref _ic1110[1737])).IsNullish ? V.True : V.False)))) {
SetC(keys_1091, "prop", Add(GetK(keys_1091, GetC(I_1023, "propArm", ref _ic1110[1738])), (!GetC(I_1023, "propK", ref _ic1110[1740]).IsNullish ? GetC(I_1023, "propK", ref _ic1110[1739]) : ((V)(0.3)))), ref _ic1110[1741]);
}
if (Truthy((GetC(D_1026, "tailFade", ref _ic1110[1742]) is var _t3579 && !Truthy(_t3579) ? _t3579 : (!GetC(keys_1091, "tail", ref _ic1110[1743]).IsNullish ? V.True : V.False)))) {
V tk_3580 = default;
tk_3580 = GetC(keys_1091, "tail", ref _ic1110[1744]);
SetC(I_1023, "tailVis", ((V)(H417((ToNum(Add(tk_3580, ((V)(3D)))) / 8D)))), ref _ic1110[1745]);
SetC(I_1023, "tailKO", ((V)(Max(ToNum(tk_3580), 1.6))), ref _ic1110[1746]);
if ((GtN(GetC(I_1023, "tailVis", ref _ic1110[1747]), 0.001) && LtN(GetC(I_1023, "tailVis", ref _ic1110[1748]), 0.999))) {
SetC(keys_1091, "tail", ((V)(Min(ToNum(tk_3580), (-0.6)))), ref _ic1110[1749]);
}
}
order_1108 = InvokeC(Object_keys(keys_1091), "sort", ref _mc1343[252], Fn((V _arrowThis3589, int _argc3581, V a_3587, V b_3588, V _a3585, V _a3586, V[] _rest3582) => {
return ((V)((ToNum(GetK(keys_1091, a_3587)) - ToNum(GetK(keys_1091, b_3588)))));
}, 2, "", true));
os_1109 = InvokeC(order_1108, "join", ref _mc1343[253]);
if (!SEq(os_1109, GetC(I_1023, "order", ref _ic1110[1750]))) {
SetC(I_1023, "order", os_1109, ref _ic1110[1751]);
InvokeC(order_1108, "forEach", ref _mc1343[257], Fn((V _arrowThis3597, int _argc3590, V k_3596, V _a3593, V _a3594, V _a3595, V[] _rest3591) => {
MC[] _mc3603 = _mc;
IC[] _ic3600 = _ic;
V O_3598 = default;
V Q_3599 = default;
O_3598 = (((SEqS(k_3596, "tail") ? V.True : V.False) is var _t3601 && !Truthy(_t3601) ? _t3601 : GetC(I_1023, "lt", ref _ic3600[1752])) is var _t3602 && !Truthy(_t3602) ? _t3602 : GetC(GetC(I_1023, "lt", ref _ic3600[1753]), "tailOL", ref _ic3600[1754]));
if (Truthy(O_3598)) {
InvokeC(GetC(I_1023, "root", ref _ic3600[1755]), "appendChild", ref _mc3603[254], O_3598);
}
InvokeC(GetC(I_1023, "root", ref _ic3600[1757]), "appendChild", ref _mc3603[255], GetK(GetC(I_1023, "pg", ref _ic3600[1756]), k_3596));
Q_3599 = (GetC(I_1023, "lt", ref _ic3600[1758]) is var _t3604 && !Truthy(_t3604) ? _t3604 : GetK(GetC(GetC(I_1023, "lt", ref _ic3600[1759]), "part", ref _ic3600[1760]), k_3596));
if (Truthy(Q_3599)) {
InvokeC(GetC(I_1023, "root", ref _ic3600[1762]), "appendChild", ref _mc3603[256], GetC(Q_3599, "g", ref _ic3600[1761]));
}
return default;
}, 1, "", true));
if (Truthy(GetC(I_1023, "lt", ref _ic1110[1763]))) {
InvokeC(GetC(I_1023, "root", ref _ic1110[1766]), "appendChild", ref _mc1343[258], GetC(GetC(I_1023, "lt", ref _ic1110[1764]), "gm", ref _ic1110[1765]));
}
}
if (Truthy((GetC(D_1026, "armOcc", ref _ic1110[1767]) is var _t3605 && !Truthy(_t3605) ? _t3605 : GetC(I_1023, "armVis", ref _ic1110[1768])))) {
Call(armOccTick_73, V.Undef, I_1023, keys_1091, order_1108);
}
if (Truthy((GetC(D_1026, "tailFade", ref _ic1110[1769]) is var _t3606 && !Truthy(_t3606) ? _t3606 : (!GetC(I_1023, "tailVis", ref _ic1110[1770]).IsNullish ? V.True : V.False)))) {
Call(tailOccTick_72, V.Undef, I_1023, keys_1091, order_1108);
}
return default;
}, 3, "render", false);
tailOccTick_72 = Fn((V _self3607, int _argc3608, V I_3614, V keys_3615, V order_3616, V _a3613, V[] _rest3609) => {
MC[] _mc3639 = _mc;
IC[] _ic3623 = _ic;
V NS_3617 = default;
V XL_3618 = default;
V v_3619 = default;
V c_3620 = default;
V nx_3621 = default;
double o_3622 = 0;
if (_self3607.IsNullish) _self3607 = GlobalV;
NS_3617 = ((V)("http://www.w3.org/2000/svg"));
XL_3618 = ((V)("http://www.w3.org/1999/xlink"));
v_3619 = GetC(I_3614, "tailVis", ref _ic3623[1771]);
c_3620 = GetC(I_3614, "tailC", ref _ic3623[1772]);
if (!(Truthy(c_3620))) {
V mkU_3624 = default;
V g_3625 = default;
V O_3626 = default;
V Q_3627 = default;
mkU_3624 = Fn((V _arrowThis3635, int _argc3628, V el_3634, V _a3631, V _a3632, V _a3633, V[] _rest3629) => {
MC[] _mc3638 = _mc;
IC[] _ic3637 = _ic;
V e_3636 = default;
if (!(Truthy(GetC(el_3634, "id", ref _ic3637[1773])))) {
SetC(el_3634, "id", ((V)(JsStrBuf.Begin().S("ao").S("tail").V(GetC(I_3614, "u", ref _ic3637[1774])).S("_").N(++AOID_71).End())), ref _ic3637[1775]);
}
e_3636 = InvokeC(GV("document", ref _ic3637[1776]), "createElementNS", ref _mc3638[259], NS_3617, ((V)("use")));
InvokeC(e_3636, "setAttribute", ref _mc3638[260], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3634, "id", ref _ic3637[1777])).End())));
InvokeC(e_3636, "setAttributeNS", ref _mc3638[261], XL_3618, ((V)("xlink:href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3634, "id", ref _ic3637[1778])).End())));
return e_3636;
return default;
}, 1, "", true);
g_3625 = InvokeC(GV("document", ref _ic3623[1779]), "createElementNS", ref _mc3639[262], NS_3617, ((V)("g")));
SetC(GetC(g_3625, "style", ref _ic3623[1780]), "pointerEvents", ((V)("none")), ref _ic3623[1781]);
O_3626 = (GetC(I_3614, "lt", ref _ic3623[1782]) is var _t3640 && !Truthy(_t3640) ? _t3640 : GetC(GetC(I_3614, "lt", ref _ic3623[1783]), "tailOL", ref _ic3623[1784]));
Q_3627 = (GetC(I_3614, "lt", ref _ic3623[1785]) is var _t3641 && !Truthy(_t3641) ? _t3641 : GetC(GetC(GetC(I_3614, "lt", ref _ic3623[1786]), "part", ref _ic3623[1787]), "tail", ref _ic3623[1788]));
if (Truthy(O_3626)) {
InvokeC(g_3625, "appendChild", ref _mc3639[263], Call(mkU_3624, V.Undef, O_3626));
}
InvokeC(g_3625, "appendChild", ref _mc3639[264], Call(mkU_3624, V.Undef, GetC(GetC(I_3614, "pg", ref _ic3623[1789]), "tail", ref _ic3623[1790])));
if (Truthy(Q_3627)) {
InvokeC(g_3625, "appendChild", ref _mc3639[265], Call(mkU_3624, V.Undef, GetC(Q_3627, "g", ref _ic3623[1791])));
}
c_3620 = SetC(I_3614, "tailC", Lit(ref _sh[25], _ln[25], g_3625, ((V)((-1D)))), ref _ic3623[1792]);
}
if ((LeN(v_3619, 0.001) || GeN(v_3619, 0.999))) {
if (!SEqN(GetC(c_3620, "o", ref _ic3623[1793]), 0D)) {
SetC(c_3620, "o", ((V)(0D)), ref _ic3623[1794]);
SetC(GetC(GetC(c_3620, "g", ref _ic3623[1795]), "style", ref _ic3623[1796]), "display", ((V)("none")), ref _ic3623[1797]);
}
return default;
}
nx_3621 = V.Null;
{
foreach (V _k3642 in new JsIter(order_3616)) {
V n_3643 = default;
n_3643 = _k3642;
if ((!SEqS(n_3643, "tail") && Gt(GetK(keys_3615, n_3643), GetC(I_3614, "tailKO", ref _ic3623[1798])))) {
nx_3621 = GetK(GetC(I_3614, "pg", ref _ic3623[1799]), n_3643);
break;
}
}
}
if (Truthy(((!(Truthy(nx_3621)) ? V.True : V.False) is var _t3644 && !Truthy(_t3644) ? _t3644 : GetC(I_3614, "lt", ref _ic3623[1800])))) {
nx_3621 = GetC(GetC(I_3614, "lt", ref _ic3623[1801]), "gm", ref _ic3623[1802]);
}
if ((!SEq(GetC(GetC(c_3620, "g", ref _ic3623[1803]), "nextSibling", ref _ic3623[1804]), nx_3621) || !SEq(GetC(GetC(c_3620, "g", ref _ic3623[1805]), "parentNode", ref _ic3623[1806]), GetC(I_3614, "root", ref _ic3623[1807])))) {
InvokeC(GetC(I_3614, "root", ref _ic3623[1809]), "insertBefore", ref _mc3639[266], GetC(c_3620, "g", ref _ic3623[1808]), nx_3621);
}
o_3622 = (Round((ToNum(v_3619) * 100D)) / 100D);
if (!SEqN(GetC(c_3620, "o", ref _ic3623[1810]), o_3622)) {
SetC(c_3620, "o", ((V)(o_3622)), ref _ic3623[1811]);
SetC(GetC(GetC(c_3620, "g", ref _ic3623[1812]), "style", ref _ic3623[1813]), "display", ((V)("")), ref _ic3623[1814]);
InvokeC(GetC(c_3620, "g", ref _ic3623[1815]), "setAttribute", ref _mc3639[267], ((V)("opacity")), ((V)(o_3622)));
}
return default;
}, 3, "tailOccTick", false);
armOccTick_73 = Fn((V _self3645, int _argc3646, V I_3652, V keys_3653, V order_3654, V _a3651, V[] _rest3647) => {
MC[] _mc3698 = _mc;
V NS_3655 = default;
V XL_3656 = default;
if (_self3645.IsNullish) _self3645 = GlobalV;
NS_3655 = ((V)("http://www.w3.org/2000/svg"));
XL_3656 = ((V)("http://www.w3.org/1999/xlink"));
InvokeC(Arr(((V)("armL")), ((V)("armR"))), "forEach", ref _mc3698[275], Fn((V _arrowThis3665, int _argc3657, V k_3663, V i_3664, V _a3661, V _a3662, V[] _rest3658) => {
MC[] _mc3697 = _mc;
IC[] _ic3672 = _ic;
V v_3666 = default;
V C_3667 = default;
V c_3668 = default;
V ko_3669 = default;
V nx_3670 = default;
double o_3671 = 0;
v_3666 = GetK(GetC(I_3652, "armVis", ref _ic3672[1816]), i_3664);
C_3667 = (GetC(I_3652, "armC", ref _ic3672[1817]) is var _t3673 && Truthy(_t3673) ? _t3673 : SetC(I_3652, "armC", NewObj(0).V, ref _ic3672[1818]));
c_3668 = GetK(C_3667, k_3663);
if (!(Truthy(c_3668))) {
V mkU_3674 = default;
V Q_3675 = default;
mkU_3674 = Fn((V _arrowThis3683, int _argc3676, V el_3682, V _a3679, V _a3680, V _a3681, V[] _rest3677) => {
MC[] _mc3686 = _mc;
IC[] _ic3685 = _ic;
V e_3684 = default;
if (!(Truthy(GetC(el_3682, "id", ref _ic3685[1819])))) {
SetC(el_3682, "id", ((V)(JsStrBuf.Begin().S("ao").V(k_3663).V(GetC(I_3652, "u", ref _ic3685[1820])).S("_").N(++AOID_71).End())), ref _ic3685[1821]);
}
e_3684 = InvokeC(GV("document", ref _ic3685[1822]), "createElementNS", ref _mc3686[268], NS_3655, ((V)("use")));
InvokeC(e_3684, "setAttribute", ref _mc3686[269], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3682, "id", ref _ic3685[1823])).End())));
InvokeC(e_3684, "setAttributeNS", ref _mc3686[270], XL_3656, ((V)("xlink:href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3682, "id", ref _ic3685[1824])).End())));
SetC(GetC(e_3684, "style", ref _ic3685[1825]), "pointerEvents", ((V)("none")), ref _ic3685[1826]);
return e_3684;
return default;
}, 1, "", true);
Q_3675 = (GetC(I_3652, "lt", ref _ic3672[1827]) is var _t3687 && !Truthy(_t3687) ? _t3687 : GetK(GetC(GetC(I_3652, "lt", ref _ic3672[1828]), "part", ref _ic3672[1829]), k_3663));
c_3668 = SetK(C_3667, k_3663, Lit(ref _sh[26], _ln[26], Call(mkU_3674, V.Undef, GetK(GetC(I_3652, "pg", ref _ic3672[1830]), k_3663)), (Truthy(Q_3675) ? Call(mkU_3674, V.Undef, GetC(Q_3675, "g", ref _ic3672[1831])) : V.Null), ((V)((-1D)))));
}
if (GeN(v_3666, 0.999)) {
if (!SEqN(GetC(c_3668, "o", ref _ic3672[1832]), 0D)) {
SetC(c_3668, "o", ((V)(0D)), ref _ic3672[1833]);
SetC(GetC(GetC(c_3668, "a", ref _ic3672[1834]), "style", ref _ic3672[1835]), "display", ((V)("none")), ref _ic3672[1836]);
if (Truthy(GetC(c_3668, "q", ref _ic3672[1837]))) {
SetC(GetC(GetC(c_3668, "q", ref _ic3672[1838]), "style", ref _ic3672[1839]), "display", ((V)("none")), ref _ic3672[1840]);
}
}
return default;
}
ko_3669 = GetK(GetC(I_3652, "armKO", ref _ic3672[1841]), i_3664);
nx_3670 = V.Null;
{
foreach (V _k3688 in new JsIter(order_3654)) {
V n_3689 = default;
n_3689 = _k3688;
if ((!SEq(n_3689, k_3663) && Gt(GetK(keys_3653, n_3689), ko_3669))) {
nx_3670 = ((((SEqS(n_3689, "tail") ? V.True : V.False) is var _t3690 && !Truthy(_t3690) ? _t3690 : GetC(I_3652, "lt", ref _ic3672[1842])) is var _t3691 && !Truthy(_t3691) ? _t3691 : GetC(GetC(I_3652, "lt", ref _ic3672[1843]), "tailOL", ref _ic3672[1844])) is var _t3692 && Truthy(_t3692) ? _t3692 : GetK(GetC(I_3652, "pg", ref _ic3672[1845]), n_3689));
break;
}
}
}
if (Truthy(((!(Truthy(nx_3670)) ? V.True : V.False) is var _t3693 && !Truthy(_t3693) ? _t3693 : GetC(I_3652, "lt", ref _ic3672[1846])))) {
nx_3670 = GetC(GetC(I_3652, "lt", ref _ic3672[1847]), "gm", ref _ic3672[1848]);
}
if (Truthy(((!SEq(GetC(GetC(c_3668, "a", ref _ic3672[1849]), "nextSibling", ref _ic3672[1850]), (GetC(c_3668, "q", ref _ic3672[1851]) is var _t3694 && Truthy(_t3694) ? _t3694 : nx_3670)) ? V.True : V.False) is var _t3696 && Truthy(_t3696) ? _t3696 : (GetC(c_3668, "q", ref _ic3672[1852]) is var _t3695 && !Truthy(_t3695) ? _t3695 : (!SEq(GetC(GetC(c_3668, "q", ref _ic3672[1853]), "nextSibling", ref _ic3672[1854]), nx_3670) ? V.True : V.False))))) {
InvokeC(GetC(I_3652, "root", ref _ic3672[1856]), "insertBefore", ref _mc3697[271], GetC(c_3668, "a", ref _ic3672[1855]), nx_3670);
if (Truthy(GetC(c_3668, "q", ref _ic3672[1857]))) {
InvokeC(GetC(I_3652, "root", ref _ic3672[1859]), "insertBefore", ref _mc3697[272], GetC(c_3668, "q", ref _ic3672[1858]), nx_3670);
}
}
o_3671 = (Round((ToNum(v_3666) * 100D)) / 100D);
if (!SEqN(GetC(c_3668, "o", ref _ic3672[1860]), o_3671)) {
SetC(c_3668, "o", ((V)(o_3671)), ref _ic3672[1861]);
SetC(GetC(GetC(c_3668, "a", ref _ic3672[1862]), "style", ref _ic3672[1863]), "display", ((V)("")), ref _ic3672[1864]);
InvokeC(GetC(c_3668, "a", ref _ic3672[1865]), "setAttribute", ref _mc3697[273], ((V)("opacity")), ((V)(o_3671)));
if (Truthy(GetC(c_3668, "q", ref _ic3672[1866]))) {
SetC(GetC(GetC(c_3668, "q", ref _ic3672[1867]), "style", ref _ic3672[1868]), "display", ((V)("")), ref _ic3672[1869]);
InvokeC(GetC(c_3668, "q", ref _ic3672[1870]), "setAttribute", ref _mc3697[274], ((V)("opacity")), ((V)(o_3671)));
}
}
return default;
}, 2, "", true));
return default;
}, 3, "armOccTick", false);
coatBuild_74 = Fn((V _self3699, int _argc3700, V D_3706, V _a3703, V _a3704, V _a3705, V[] _rest3701) => {
MC[] _mc3874 = _mc;
IC[] _ic3747 = _ic;
V H_3707 = default;
V HX_3708 = default;
V HY_3709 = default;
V HR_3710 = default;
V SR_3711 = default;
V SRY_3712 = default;
V BX_3713 = default;
V BY_3714 = default;
V BW_3715 = default;
V BH_3716 = default;
double BZ_3717 = 0;
V SH_3718 = default;
V CX_3719 = default;
V CY_3720 = default;
V RX_3721 = default;
V RY_3722 = default;
V RZ_3723 = default;
V tab_3724 = default;
V hA_3725 = default;
V bA_3726 = default;
V dir_3727 = default;
V nrm_3728 = default;
V S_3729 = default;
V NY_3730 = default;
V NS_3731 = default;
V own_3732 = default;
V ang_3733 = default;
V cov_3734 = default;
V NA_3735 = default;
V NR_3736 = default;
double PM_3737 = 0;
V edge_3738 = default;
double zig_3739 = 0;
V mesh_3740 = default;
V hs_3741 = default;
V sp_3742 = default;
V n_3743 = default;
V L0_3744 = default;
V W0_3745 = default;
V nH_3746 = default;
if (_self3699.IsNullish) _self3699 = GlobalV;
H_3707 = GetC(GetC(GetC(D_3706, "mane", ref _ic3747[1871]), "hog", ref _ic3747[1872]), "coat", ref _ic3747[1873]);
{ V _t3748 = GetC(D_3706, "head", ref _ic3747[1874]);
{ V _t3749 = ListOf(_t3748);
{ V _t3750 = GetIdx(_t3749, 0D);
HX_3708 = _t3750; }
{ V _t3751 = GetIdx(_t3749, 1D);
HY_3709 = _t3751; }
{ V _t3752 = GetIdx(_t3749, 2D);
HR_3710 = _t3752; }
} }
SR_3711 = Add(HR_3710, ((V)(0.5)));
SRY_3712 = Add((GetI(GetC(D_3706, "head", ref _ic3747[1875]), 3) is var _t3753 && Truthy(_t3753) ? _t3753 : HR_3710), ((V)(0.5)));
{ V _t3754 = GetC(D_3706, "body", ref _ic3747[1876]);
{ V _t3755 = ListOf(_t3754);
{ V _t3756 = GetIdx(_t3755, 0D);
BX_3713 = _t3756; }
{ V _t3757 = GetIdx(_t3755, 1D);
BY_3714 = _t3757; }
{ V _t3758 = GetIdx(_t3755, 2D);
BW_3715 = _t3758; }
{ V _t3759 = GetIdx(_t3755, 3D);
BH_3716 = _t3759; }
} }
BZ_3717 = (ToNum(BW_3715) * 0.75);
SH_3718 = (GetC(H_3707, "shell", ref _ic3747[1877]) is var _t3760 && Truthy(_t3760) ? _t3760 : Lit(ref _sh[27], _ln[27], Arr(((V)(50D)), ((V)(62D))), Arr(((V)(27D)), ((V)(29D)), ((V)(26D)))));
{ V _t3761 = GetC(SH_3718, "c", ref _ic3747[1878]);
{ V _t3762 = ListOf(_t3761);
{ V _t3763 = GetIdx(_t3762, 0D);
CX_3719 = _t3763; }
{ V _t3764 = GetIdx(_t3762, 1D);
CY_3720 = _t3764; }
} }
{ V _t3765 = GetC(SH_3718, "r", ref _ic3747[1879]);
{ V _t3766 = ListOf(_t3765);
{ V _t3767 = GetIdx(_t3766, 0D);
RX_3721 = _t3767; }
{ V _t3768 = GetIdx(_t3766, 1D);
RY_3722 = _t3768; }
{ V _t3769 = GetIdx(_t3766, 2D);
RZ_3723 = _t3769; }
} }
tab_3724 = Fn((V _arrowThis3778, int _argc3770, V T_3776, V a_3777, V _a3774, V _a3775, V[] _rest3771) => {
if (Le(a_3777, GetI(GetI(T_3776, 0), 0))) {
return GetI(GetI(T_3776, 0), 1);
}
{
double i_3779 = 0;
i_3779 = 1D;
while (true) {
if (!(Lt(((V)(i_3779)), GetLen(T_3776)))) break;
if (Le(a_3777, GetI(GetIdx(T_3776, i_3779), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(T_3776, (i_3779 - 1D)), 1), GetI(GetIdx(T_3776, i_3779), 1), ((V)(((ToNum(a_3777) - ToNum(GetI(GetIdx(T_3776, (i_3779 - 1D)), 0))) / (ToNum(GetI(GetIdx(T_3776, i_3779), 0)) - ToNum(GetI(GetIdx(T_3776, (i_3779 - 1D)), 0)))))));
}
i_3779++;
}
}
return GetI(GetIdx(T_3776, (ToNum(GetLen(T_3776)) - 1D)), 1);
return default;
}, 2, "", true);
hA_3725 = (GetC(H_3707, "headEdge", ref _ic3747[1880]) is var _t3781 && Truthy(_t3781) ? _t3781 : Arr(Arr(((V)(0D)), ((V)(27D))), Arr(((V)(14D)), ((V)(34D))), Arr(((V)(40D)), ((V)(52D))), Arr(((V)(90D)), ((V)(84D))), Arr(((V)(130D)), ((V)(104D))), Arr(((V)(180D)), ((V)(98D)))));
bA_3726 = (GetC(H_3707, "bodyEdge", ref _ic3747[1881]) is var _t3782 && Truthy(_t3782) ? _t3782 : Arr(Arr(((V)(0D)), ((V)(55D))), Arr(((V)(90D)), ((V)(82D))), Arr(((V)(150D)), ((V)(112D))), Arr(((V)(180D)), ((V)(135D)))));
dir_3727 = FnTup((V _arrowThis3791, int _argc3783, V pa_3789, V ph_3790, V _a3787, V _a3788, V[] _rest3784) => {
return new Tup(((V)((FdLibm.Sin(ToNum(pa_3789)) * FdLibm.Sin(ToNum(ph_3790))))), ((V)(((-FdLibm.Sin(ToNum(pa_3789))) * FdLibm.Cos(ToNum(ph_3790))))), ((V)(FdLibm.Cos(ToNum(pa_3789)))));
}, 2, "", true);
nrm_3728 = FnTup((V _arrowThis3799, int _argc3792, V v_3798, V _a3795, V _a3796, V _a3797, V[] _rest3793) => {
V l_3800 = default;
l_3800 = (((V)(Hypot(ToNum(GetI(v_3798, 0)), ToNum(GetI(v_3798, 1)), ToNum(GetI(v_3798, 2))))) is var _t3801 && Truthy(_t3801) ? _t3801 : ((V)(1D)));
return new Tup(((V)((ToNum(GetI(v_3798, 0)) / ToNum(l_3800)))), ((V)((ToNum(GetI(v_3798, 1)) / ToNum(l_3800)))), ((V)((ToNum(GetI(v_3798, 2)) / ToNum(l_3800)))));
return default;
}, 1, "", true);
S_3729 = FnTup((V _arrowThis3810, int _argc3802, V u_3808, V k_3809, V _a3806, V _a3807, V[] _rest3803) => {
return new Tup(Add(CX_3719, ((V)(((ToNum(RX_3721) * ToNum(GetI(u_3808, 0))) * ToNum(k_3809))))), Add(CY_3720, ((V)(((ToNum(RY_3722) * ToNum(GetI(u_3808, 1))) * ToNum(k_3809))))), ((V)(((ToNum(RZ_3723) * ToNum(GetI(u_3808, 2))) * ToNum(k_3809)))));
}, 2, "", true);
NY_3730 = (GetC(H_3707, "neckY", ref _ic3747[1882]) is var _t3811 && Truthy(_t3811) ? _t3811 : ((V)(66D)));
NS_3731 = (GetC(H_3707, "neckSpan", ref _ic3747[1883]) is var _t3812 && Truthy(_t3812) ? _t3812 : ((V)(12D)));
own_3732 = Fn((V _arrowThis3820, int _argc3813, V p_3819, V _a3816, V _a3817, V _a3818, V[] _rest3814) => {
return ((V)(H417(((ToNum(Add(NY_3730, NS_3731)) - ToNum(GetI(p_3819, 1))) / ToNum(NS_3731)))));
}, 1, "", true);
ang_3733 = FnTup((V _arrowThis3830, int _argc3821, V x_3827, V y_3828, V z_3829, V _a3826, V[] _rest3822) => {
V l_3831 = default;
l_3831 = (((V)(Hypot(ToNum(x_3827), ToNum(y_3828), ToNum(z_3829)))) is var _t3832 && Truthy(_t3832) ? _t3832 : ((V)(1D)));
return new Tup(((V)((FdLibm.Acos(H419((ToNum(z_3829) / ToNum(l_3831)), (-1D), 1D)) / D2R_11))), ((V)((System.Math.Abs(FdLibm.Atan2(ToNum(x_3827), (-ToNum(y_3828)))) / D2R_11))));
return default;
}, 3, "", true);
cov_3734 = Fn((V _arrowThis3840, int _argc3833, V p_3839, V _a3836, V _a3837, V _a3838, V[] _rest3834) => {
V hpa_3841 = default;
V hph_3842 = default;
V bpa_3843 = default;
V bph_3844 = default;
V w_3845 = default;
{ Tup _t3846 = CallT(ang_3733, V.Undef, ((V)(((ToNum(GetI(p_3839, 0)) - ToNum(HX_3708)) / ToNum(SR_3711)))), ((V)(((ToNum(GetI(p_3839, 1)) - ToNum(HY_3709)) / ToNum(SRY_3712)))), ((V)((ToNum(GetI(p_3839, 2)) / ToNum(SR_3711))))).Listed();
hpa_3841 = _t3846.Get(0);
hph_3842 = _t3846.Get(1);
}
{ Tup _t3847 = CallT(ang_3733, V.Undef, ((V)(((ToNum(GetI(p_3839, 0)) - ToNum(BX_3713)) / ToNum(BW_3715)))), ((V)(((ToNum(GetI(p_3839, 1)) - ToNum(BY_3714)) / ToNum(BH_3716)))), ((V)((ToNum(GetI(p_3839, 2)) / BZ_3717)))).Listed();
bpa_3843 = _t3847.Get(0);
bph_3844 = _t3847.Get(1);
}
w_3845 = Call(own_3732, V.Undef, p_3839);
return ((V)(((ToNum(w_3845) * (ToNum(hpa_3841) - ToNum(Call(tab_3724, V.Undef, hA_3725, hph_3842)))) + ((1D - ToNum(w_3845)) * (ToNum(bpa_3843) - ToNum(Call(tab_3724, V.Undef, bA_3726, bph_3844)))))));
return default;
}, 1, "", true);
NA_3735 = (GetC(H_3707, "meshA", ref _ic3747[1884]) is var _t3848 && Truthy(_t3848) ? _t3848 : ((V)(44D)));
NR_3736 = (GetC(H_3707, "meshR", ref _ic3747[1885]) is var _t3849 && Truthy(_t3849) ? _t3849 : ((V)(8D)));
PM_3737 = (System.Math.PI * 0.985);
edge_3738 = Array_from(Lit(ref _sh[28], _ln[28], NA_3735), Fn((V _arrowThis3858, int _argc3850, V __3856, V i_3857, V _a3854, V _a3855, V[] _rest3851) => {
double ph_3859 = 0;
double lo_3860 = 0;
double hi_3861 = 0;
ph_3859 = ((ToNum(i_3857) / ToNum(NA_3735)) * TAU_12);
lo_3860 = 0D;
hi_3861 = PM_3737;
if (LeN(Call(cov_3734, V.Undef, Call(S_3729, V.Undef, Call(dir_3727, V.Undef, ((V)(hi_3861)), ((V)(ph_3859))), ((V)(1D)))), 0D)) {
return ((V)(hi_3861));
}
if (GtN(Call(cov_3734, V.Undef, Call(S_3729, V.Undef, Call(dir_3727, V.Undef, ((V)(lo_3860)), ((V)(ph_3859))), ((V)(1D)))), 0D)) {
return ((V)(lo_3860));
}
{
double k_3862 = 0;
k_3862 = 0D;
while (true) {
if (!((k_3862 < 24D))) break;
double m_3864 = 0;
m_3864 = ((lo_3860 + hi_3861) / 2D);
if (GtN(Call(cov_3734, V.Undef, Call(S_3729, V.Undef, Call(dir_3727, V.Undef, ((V)(m_3864)), ((V)(ph_3859))), ((V)(1D)))), 0D)) {
hi_3861 = m_3864;
} else {
lo_3860 = m_3864;
}
k_3862++;
}
}
return ((V)(hi_3861));
return default;
}, 2, "", true));
zig_3739 = (ToNum((!GetC(H_3707, "zig", ref _ic3747[1887]).IsNullish ? GetC(H_3707, "zig", ref _ic3747[1886]) : ((V)(7D)))) * D2R_11);
mesh_3740 = Arr();
{
double r_3865 = 0;
r_3865 = 0D;
while (true) {
if (!(Le(((V)(r_3865)), NR_3736))) break;
V row_3867 = default;
row_3867 = Arr();
{
double i_3868 = 0;
i_3868 = 0D;
while (true) {
if (!(Lt(((V)(i_3868)), NA_3735))) break;
double ph_3870 = 0;
V a0_3871 = default;
V a_3872 = default;
V p_3873 = default;
ph_3870 = ((i_3868 / ToNum(NA_3735)) * TAU_12);
a0_3871 = GetIdx(edge_3738, i_3868);
a_3872 = ((r_3865 == 0D) ? ((V)(Max(0D, (ToNum(a0_3871) - (NumTruthy((i_3868 % 2D)) ? 0D : zig_3739))))) : Add(a0_3871, ((V)((((PM_3737 - ToNum(a0_3871)) * r_3865) / ToNum(NR_3736))))));
p_3873 = Call(S_3729, V.Undef, Call(dir_3727, V.Undef, a_3872, ((V)(ph_3870))), ((V)(0.985)));
PushC(row_3867, ref _mc3874[276], Lit(ref _sh[29], _ln[29], p_3873, Call(own_3732, V.Undef, p_3873)));
i_3868++;
}
}
PushC(mesh_3740, ref _mc3874[277], row_3867);
r_3865++;
}
}
hs_3741 = Fn((V _arrowThis3882, int _argc3875, V i_3881, V _a3878, V _a3879, V _a3880, V[] _rest3876) => {
return ((V)(((((FdLibm.Sin(((ToNum(i_3881) * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D)));
}, 1, "", true);
sp_3742 = Arr();
n_3743 = (GetC(H_3707, "n", ref _ic3747[1888]) is var _t3883 && Truthy(_t3883) ? _t3883 : ((V)(300D)));
L0_3744 = (GetC(H_3707, "len", ref _ic3747[1889]) is var _t3884 && Truthy(_t3884) ? _t3884 : ((V)(9D)));
W0_3745 = (GetC(H_3707, "w", ref _ic3747[1890]) is var _t3885 && Truthy(_t3885) ? _t3885 : ((V)(3.4)));
{
double i_3886 = 0;
i_3886 = 0D;
while (true) {
if (!(Lt(((V)(i_3886)), n_3743))) break;
double y_3888 = 0;
double rr_3889 = 0;
double t_3890 = 0;
V u_3891 = default;
V root_3892 = default;
double pa_3893 = 0;
double ph_3894 = 0;
V nr_3895 = default;
V e_3896 = default;
y_3888 = (1D - ((2D * (i_3886 + 0.5)) / ToNum(n_3743)));
rr_3889 = System.Math.Sqrt((1D - (y_3888 * y_3888)));
t_3890 = (i_3886 * 2.399963);
u_3891 = Arr(((V)((rr_3889 * FdLibm.Cos(t_3890)))), ((V)(y_3888)), ((V)((rr_3889 * FdLibm.Sin(t_3890)))));
root_3892 = Call(S_3729, V.Undef, u_3891, ((V)(1D)));
if (LtN(Call(cov_3734, V.Undef, root_3892), 3D)) {
goto _cont3887;
}
pa_3893 = FdLibm.Acos(H419(ToNum(GetI(u_3891, 2)), (-1D), 1D));
ph_3894 = FdLibm.Atan2(ToNum(GetI(u_3891, 0)), (-ToNum(GetI(u_3891, 1))));
nr_3895 = Call(nrm_3728, V.Undef, Arr(((V)((ToNum(GetI(u_3891, 0)) / ToNum(RX_3721)))), ((V)((ToNum(GetI(u_3891, 1)) / ToNum(RY_3722)))), ((V)((ToNum(GetI(u_3891, 2)) / ToNum(RZ_3723))))));
e_3896 = Call(nrm_3728, V.Undef, Arr(((V)(((ToNum(RX_3721) * FdLibm.Cos(pa_3893)) * FdLibm.Sin(ph_3894)))), ((V)((((-ToNum(RY_3722)) * FdLibm.Cos(pa_3893)) * FdLibm.Cos(ph_3894)))), ((V)(((-ToNum(RZ_3723)) * FdLibm.Sin(pa_3893))))));
if (Truthy(GetC(H_3707, "comb", ref _ic3747[1891]))) {
V v_3897 = default;
double vn_3898 = 0;
v_3897 = Arr(((V)(0D)), Add(GetI(GetC(H_3707, "comb", ref _ic3747[1892]), 0), ((V)((ToNum(GetI(GetC(H_3707, "comb", ref _ic3747[1893]), 1)) * Max(0D, (-ToNum(GetI(nr_3895, 2)))))))), ((V)((-1D))));
vn_3898 = ((ToNum(GetI(v_3897, 1)) * ToNum(GetI(nr_3895, 1))) + (ToNum(GetI(v_3897, 2)) * ToNum(GetI(nr_3895, 2))));
e_3896 = InvokeC(v_3897, "map", ref _mc3874[278], Fn((V _arrowThis3907, int _argc3899, V x_3905, V j_3906, V _a3903, V _a3904, V[] _rest3900) => {
return ((V)((ToNum(x_3905) - (vn_3898 * ToNum(GetK(nr_3895, j_3906))))));
}, 2, "", true));
OpSetK(e_3896, ((V)(0D)), 2, ((V)((1D - (H417((ToNum(GetI(nr_3895, 1)) / 0.5)) * H417(((-ToNum(GetI(nr_3895, 2))) / 0.4)))))));
e_3896 = Call(nrm_3728, V.Undef, e_3896);
}
PushC(sp_3742, ref _mc3874[279], Lit(ref _sh[30], _ln[30], root_3892, nr_3895, e_3896, ((V)((ToNum(L0_3744) * (0.8 + (0.4 * H3908(i_3886)))))), W0_3745, Call(own_3732, V.Undef, root_3892), ((V)((ToNum((!GetC(H_3707, "rim", ref _ic3747[1895]).IsNullish ? GetC(H_3707, "rim", ref _ic3747[1894]) : ((V)(0.45)))) * Pow((1D - System.Math.Abs(ToNum(GetI(nr_3895, 2)))), 2D)))), GetLen(sp_3742)));
_cont3887: ;
i_3886++;
}
}
nH_3746 = GetLen(InvokeC(sp_3742, "filter", ref _mc3874[280], Fn((V _arrowThis3916, int _argc3909, V q_3915, V _a3912, V _a3913, V _a3914, V[] _rest3910) => {
IC[] _ic3917 = _ic;
return (GtN(GetC(q_3915, "o", ref _ic3917[1896]), 0.5) ? V.True : V.False);
}, 1, "", true)));
return Lit(ref _sh[31], _ln[31], mesh_3740, sp_3742, nH_3746, ((V)((ToNum(GetLen(sp_3742)) - ToNum(nH_3746)))), (!GetC(H_3707, "tipF", ref _ic3747[1898]).IsNullish ? GetC(H_3707, "tipF", ref _ic3747[1897]) : ((V)(0.62))), (GetC(H_3707, "lay", ref _ic3747[1899]) is var _t3918 && Truthy(_t3918) ? _t3918 : Arr(((V)(0.28)), ((V)(1D)), ((V)(0.22)))), (GetC(H_3707, "layUp", ref _ic3747[1900]) is var _t3919 && Truthy(_t3919) ? _t3919 : Arr(((V)(1.25)), ((V)(0.45)), ((V)(0D)))));
return default;
}, 1, "coatBuild", false);
hogBuild_75 = Fn((V _self3920, int _argc3921, V D_3927, V _a3924, V _a3925, V _a3926, V[] _rest3922) => {
MC[] _mc3958 = _mc;
IC[] _ic3956 = _ic;
V M_3928 = default;
V H_3929 = default;
V C_3930 = default;
V zc_3931 = default;
V RZ_3932 = default;
V P_3933 = default;
V ring_3934 = default;
V c0_3935 = default;
V c1_3936 = default;
V ang_3937 = default;
V rad_3938 = default;
V V_3939 = default;
V T_3940 = default;
V prof_3941 = default;
V rim_3942 = default;
V rv0_3943 = default;
V rt_3944 = default;
double aE_3945 = 0;
double yc_3946 = 0;
V rv_3947 = default;
V zr_3948 = default;
V sh_3949 = default;
V nrm_3950 = default;
V A_3951 = default;
V B_3952 = default;
V G_3953 = default;
V QN_3954 = default;
V sp_3955 = default;
if (_self3920.IsNullish) _self3920 = GlobalV;
M_3928 = GetC(D_3927, "mane", ref _ic3956[1901]);
H_3929 = GetC(M_3928, "hog", ref _ic3956[1902]);
C_3930 = GetC(M_3928, "c", ref _ic3956[1903]);
zc_3931 = (!GetC(H_3929, "z", ref _ic3956[1905]).IsNullish ? GetC(H_3929, "z", ref _ic3956[1904]) : ((V)((-5D))));
RZ_3932 = (GetC(H_3929, "rz", ref _ic3956[1906]) is var _t3957 && Truthy(_t3957) ? _t3957 : ((V)(30D)));
P_3933 = Call(flat_34, V.Undef, Call(parsePath_26, V.Undef, GetC(M_3928, "d", ref _ic3956[1907])), ((V)(1D)));
ring_3934 = InvokeC(P_3933, "slice", ref _mc3958[281], ((V)(1D)), ((V)((ToNum(GetLen(P_3933)) - 2D))));
c0_3935 = GetI(P_3933, 0);
c1_3936 = GetIdx(P_3933, (ToNum(GetLen(P_3933)) - 2D));
ang_3937 = Fn((V _arrowThis3966, int _argc3959, V p_3965, V _a3962, V _a3963, V _a3964, V[] _rest3960) => {
return ((V)(FdLibm.Atan2((ToNum(GetI(p_3965, 0)) - ToNum(GetI(C_3930, 0))), (ToNum(GetI(C_3930, 1)) - ToNum(GetI(p_3965, 1))))));
}, 1, "", true);
rad_3938 = Fn((V _arrowThis3974, int _argc3967, V p_3973, V _a3970, V _a3971, V _a3972, V[] _rest3968) => {
return ((V)(Hypot((ToNum(GetI(p_3973, 0)) - ToNum(GetI(C_3930, 0))), (ToNum(GetI(p_3973, 1)) - ToNum(GetI(C_3930, 1))))));
}, 1, "", true);
V_3939 = InvokeC(ring_3934, "filter", ref _mc3958[282], Fn((V _arrowThis3983, int _argc3975, V p_3981, V i_3982, V _a3979, V _a3980, V[] _rest3976) => {
return (((ToNum(i_3982) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true));
T_3940 = InvokeC(ring_3934, "filter", ref _mc3958[283], Fn((V _arrowThis3992, int _argc3984, V p_3990, V i_3991, V _a3988, V _a3989, V[] _rest3985) => {
return (((ToNum(i_3991) % 2D) == 1D) ? V.True : V.False);
}, 2, "", true));
prof_3941 = Fn((V _arrowThis4000, int _argc3993, V L_3999, V _a3996, V _a3997, V _a3998, V[] _rest3994) => {
MC[] _mc4019 = _mc;
V A_4001 = default;
A_4001 = InvokeC(InvokeC(L_3999, "map", ref _mc4019[284], FnTup((V _arrowThis4018, int _argc4011, V p_4017, V _a4014, V _a4015, V _a4016, V[] _rest4012) => {
return new Tup(Call(ang_3937, V.Undef, p_4017), Call(rad_3938, V.Undef, p_4017));
}, 1, "", true)), "sort", ref _mc4019[285], Fn((V _arrowThis4010, int _argc4002, V a_4008, V b_4009, V _a4006, V _a4007, V[] _rest4003) => {
return ((V)((ToNum(GetI(a_4008, 0)) - ToNum(GetI(b_4009, 0)))));
}, 2, "", true));
return Fn((V _arrowThis4027, int _argc4020, V a_4026, V _a4023, V _a4024, V _a4025, V[] _rest4021) => {
if (Le(a_4026, GetI(GetI(A_4001, 0), 0))) {
return GetI(GetI(A_4001, 0), 1);
}
{
double i_4028 = 0;
i_4028 = 1D;
while (true) {
if (!(Lt(((V)(i_4028)), GetLen(A_4001)))) break;
if (Le(a_4026, GetI(GetIdx(A_4001, i_4028), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(A_4001, (i_4028 - 1D)), 1), GetI(GetIdx(A_4001, i_4028), 1), ((V)(((ToNum(a_4026) - ToNum(GetI(GetIdx(A_4001, (i_4028 - 1D)), 0))) / (ToNum(GetI(GetIdx(A_4001, i_4028), 0)) - ToNum(GetI(GetIdx(A_4001, (i_4028 - 1D)), 0)))))));
}
i_4028++;
}
}
return GetI(GetIdx(A_4001, (ToNum(GetLen(A_4001)) - 1D)), 1);
return default;
}, 1, "", true);
return default;
}, 1, "", true);
rim_3942 = new ArrBuilder().Add(c0_3935).Spread(V_3939).Add(c1_3936).V;
rv0_3943 = Call(prof_3941, V.Undef, rim_3942);
rt_3944 = Call(prof_3941, V.Undef, T_3940);
aE_3945 = System.Math.Abs(ToNum(Call(ang_3937, V.Undef, c0_3935)));
yc_3946 = (ToNum(Add(GetI(c0_3935, 1), GetI(c1_3936, 1))) / 2D);
rv_3947 = Fn((V _arrowThis4037, int _argc4030, V a_4036, V _a4033, V _a4034, V _a4035, V[] _rest4031) => {
return ((System.Math.Abs(ToNum(a_4036)) <= aE_3945) ? Call(rv0_3943, V.Undef, a_4036) : ((V)(((yc_3946 - ToNum(GetI(C_3930, 1))) / Max(0.3, (-FdLibm.Cos(ToNum(a_4036))))))));
}, 1, "", true);
zr_3948 = Fn((V _arrowThis4045, int _argc4038, V a_4044, V _a4041, V _a4042, V _a4043, V[] _rest4039) => {
IC[] _ic4046 = _ic;
return ((V)((ToNum(Add(zc_3931, ((V)((ToNum((!GetC(H_3929, "zt", ref _ic4046[1909]).IsNullish ? GetC(H_3929, "zt", ref _ic4046[1908]) : ((V)(9D)))) * Max(0D, FdLibm.Cos(ToNum(a_4044)))))))) - (ToNum((!GetC(H_3929, "zb", ref _ic4046[1911]).IsNullish ? GetC(H_3929, "zb", ref _ic4046[1910]) : ((V)(6D)))) * Max(0D, (-FdLibm.Cos(ToNum(a_4044))))))));
}, 1, "", true);
sh_3949 = FnTup((V _arrowThis4057, int _argc4047, V a_4053, V b_4054, V r_4055, V rz_4056, V[] _rest4048) => {
return new Tup(Add(GetI(C_3930, 0), ((V)(((ToNum(r_4055) * FdLibm.Cos(ToNum(b_4054))) * FdLibm.Sin(ToNum(a_4053)))))), ((V)((ToNum(GetI(C_3930, 1)) - ((ToNum(r_4055) * FdLibm.Cos(ToNum(b_4054))) * FdLibm.Cos(ToNum(a_4053)))))), ((V)(((ToNum(zc_3931) - (ToNum(rz_4056) * FdLibm.Sin(ToNum(b_4054)))) + ((ToNum(Call(zr_3948, V.Undef, a_4053)) - ToNum(zc_3931)) * FdLibm.Cos(ToNum(b_4054)))))));
}, 4, "", true);
nrm_3950 = FnTup((V _arrowThis4066, int _argc4058, V a_4064, V b_4065, V _a4062, V _a4063, V[] _rest4059) => {
return new Tup(((V)((FdLibm.Cos(ToNum(b_4065)) * FdLibm.Sin(ToNum(a_4064))))), ((V)(((-FdLibm.Cos(ToNum(b_4065))) * FdLibm.Cos(ToNum(a_4064))))), ((V)((-FdLibm.Sin(ToNum(b_4065))))));
}, 2, "", true);
A_3951 = InvokeC(InvokeC(rim_3942, "map", ref _mc3958[287], ang_3937), "concat", ref _mc3958[288], InvokeC(Arr(((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _mc3958[286], Fn((V _arrowThis4074, int _argc4067, V k_4073, V _a4070, V _a4071, V _a4072, V[] _rest4068) => {
return ((V)((aE_3945 + ((ToNum(k_4073) * (TAU_12 - (2D * aE_3945))) / 4D))));
}, 1, "", true)));
B_3952 = InvokeC(Arr(((V)(0D)), ((V)(18D)), ((V)(36D)), ((V)(54D)), ((V)(72D)), ((V)(90D))), "map", ref _mc3958[289], Fn((V _arrowThis4082, int _argc4075, V d_4081, V _a4078, V _a4079, V _a4080, V[] _rest4076) => {
return ((V)((ToNum(d_4081) * D2R_11)));
}, 1, "", true));
G_3953 = InvokeC(B_3952, "map", ref _mc3958[291], Fn((V _arrowThis4090, int _argc4083, V b_4089, V _a4086, V _a4087, V _a4088, V[] _rest4084) => {
MC[] _mc4099 = _mc;
return InvokeC(A_3951, "map", ref _mc4099[290], FnTup((V _arrowThis4098, int _argc4091, V a_4097, V _a4094, V _a4095, V _a4096, V[] _rest4092) => {
return CallT(sh_3949, V.Undef, a_4097, b_4089, Call(rv_3947, V.Undef, a_4097), RZ_3932);
}, 1, "", true));
}, 1, "", true));
QN_3954 = InvokeC(InvokeC(B_3952, "slice", ref _mc3958[293], ((V)(0D)), ((V)((-1D)))), "map", ref _mc3958[294], Fn((V _arrowThis4108, int _argc4100, V b_4106, V j_4107, V _a4104, V _a4105, V[] _rest4101) => {
MC[] _mc4119 = _mc;
return InvokeC(A_3951, "map", ref _mc4119[292], FnTup((V _arrowThis4117, int _argc4109, V a_4115, V i_4116, V _a4113, V _a4114, V[] _rest4110) => {
V a2_4118 = default;
a2_4118 = GetIdx(A_3951, (ToNum(Add(i_4116, ((V)(1D)))) % ToNum(GetLen(A_3951))));
if (Lt(a2_4118, a_4115)) {
a2_4118 = Add(a2_4118, ((V)(TAU_12)));
}
return CallT(nrm_3950, V.Undef, ((V)((ToNum(Add(a_4115, a2_4118)) / 2D))), ((V)((ToNum(Add(b_4106, GetK(B_3952, Add(j_4107, ((V)(1D)))))) / 2D))));
return default;
}, 2, "", true));
}, 2, "", true));
sp_3955 = Arr();
{
double k_4120 = 0;
k_4120 = 0D;
while (true) {
if (!(Lt(((V)(k_4120)), GetLen(T_3940)))) break;
V b1_4122 = default;
V b2_4123 = default;
V t_4124 = default;
double len_4125 = 0;
b1_4122 = GetIdx(V_3939, k_4120);
b2_4123 = GetIdx(V_3939, (k_4120 + 1D));
t_4124 = GetIdx(T_3940, k_4120);
len_4125 = (ToNum(Call(rad_3938, V.Undef, t_4124)) - (ToNum(Add(Call(rad_3938, V.Undef, b1_4122), Call(rad_3938, V.Undef, b2_4123))) / 2D));
PushC(sp_3955, ref _mc3958[295], Lit(ref _sh[32], _ln[32], Arr(GetI(b1_4122, 0), GetI(b1_4122, 1), Call(zr_3948, V.Undef, Call(ang_3937, V.Undef, b1_4122))), Arr(GetI(b2_4123, 0), GetI(b2_4123, 1), Call(zr_3948, V.Undef, Call(ang_3937, V.Undef, b2_4123))), Arr(GetI(t_4124, 0), GetI(t_4124, 1), ((V)((ToNum(Call(zr_3948, V.Undef, Call(ang_3937, V.Undef, t_4124))) - (len_4125 * ToNum(Add((!GetC(H_3929, "tilt", ref _ic3956[1913]).IsNullish ? GetC(H_3929, "tilt", ref _ic3956[1912]) : ((V)(1D))), ((V)((0.8 * Max(0D, FdLibm.Cos(ToNum(Call(ang_3937, V.Undef, t_4124)))))))))))))), Call(nrm_3950, V.Undef, Call(ang_3937, V.Undef, t_4124), ((V)(0D))), ((V)(len_4125)), GetLen(sp_3955)));
k_4120++;
}
}
InvokeC((GetC(H_3929, "rows", ref _ic3956[1915]) is var _t4152 && Truthy(_t4152) ? _t4152 : Arr()), "forEach", ref _mc3958[297], Fn((V _arrowThis4139, int _argc4126, V _a4128, V _a4129, V _a4130, V _a4131, V[] _rest4127) => {
MC[] _mc4151 = _mc;
IC[] _ic4149 = _ic;
double b_4140 = 0;
V full_4141 = default;
double stp_4142 = 0;
double a0_4143 = 0;
V bd_4134 = default;
V m_4136 = default;
V am_4138 = default;
{ V _t4132 = ListOf(_a4128);
{ V _t4133 = GetIdx(_t4132, 0D);
bd_4134 = _t4133; }
{ V _t4135 = GetIdx(_t4132, 1D);
m_4136 = _t4135; }
{ V _t4137 = GetIdx(_t4132, 2D);
am_4138 = _t4137; }
}
b_4140 = (ToNum(bd_4134) * D2R_11);
full_4141 = (GeN(am_4138, 180D) ? V.True : V.False);
stp_4142 = (((Truthy(full_4141) ? 360D : (2D * ToNum(am_4138))) / ToNum(m_4136)) * D2R_11);
a0_4143 = (Truthy(full_4141) ? (-System.Math.PI) : ((-ToNum(am_4138)) * D2R_11));
{
double j_4144 = 0;
j_4144 = 0D;
while (true) {
if (!(Lt(((V)(j_4144)), m_4136))) break;
double a_4146 = 0;
double da_4147 = 0;
double len_4148 = 0;
a_4146 = (a0_4143 + ((j_4144 + 0.5) * stp_4142));
da_4147 = (stp_4142 / 2D);
len_4148 = Max(2D, ((ToNum(Call(rt_3944, V.Undef, ((V)(a_4146)))) - ToNum(Call(rv_3947, V.Undef, ((V)(a_4146))))) * ToNum((GetC(H_3929, "lk", ref _ic4149[1914]) is var _t4150 && Truthy(_t4150) ? _t4150 : ((V)(0.9))))));
PushC(sp_3955, ref _mc4151[296], Lit(ref _sh[33], _ln[33], Call(sh_3949, V.Undef, ((V)((a_4146 - da_4147))), ((V)(b_4140)), Call(rv_3947, V.Undef, ((V)((a_4146 - da_4147)))), RZ_3932), Call(sh_3949, V.Undef, ((V)((a_4146 + da_4147))), ((V)(b_4140)), Call(rv_3947, V.Undef, ((V)((a_4146 + da_4147)))), RZ_3932), Call(sh_3949, V.Undef, ((V)(a_4146)), ((V)(b_4140)), Add(Call(rv_3947, V.Undef, ((V)(a_4146))), ((V)(len_4148))), Add(RZ_3932, ((V)(len_4148)))), Call(nrm_3950, V.Undef, ((V)(a_4146)), ((V)(b_4140))), ((V)(len_4148)), GetLen(sp_3955)));
j_4144++;
}
}
return default;
}, 1, "", true));
return Lit(ref _sh[35], _ln[35], A_3951, B_3952, G_3953, QN_3954, InvokeC(sp_3955, "map", ref _mc3958[298], Fn((V _arrowThis4160, int _argc4153, V s_4159, V _a4156, V _a4157, V _a4158, V[] _rest4154) => {
IC[] _ic4161 = _ic;
return Object_assign(s_4159, Lit(ref _sh[34], _ln[34], ((V)((Hypot((ToNum(GetI(GetC(s_4159, "b2", ref _ic4161[1916]), 0)) - ToNum(GetI(GetC(s_4159, "b1", ref _ic4161[1917]), 0))), (ToNum(GetI(GetC(s_4159, "b2", ref _ic4161[1918]), 1)) - ToNum(GetI(GetC(s_4159, "b1", ref _ic4161[1919]), 1))), (ToNum(GetI(GetC(s_4159, "b2", ref _ic4161[1920]), 2)) - ToNum(GetI(GetC(s_4159, "b1", ref _ic4161[1921]), 2)))) / 2D)))));
}, 1, "", true)));
return default;
}, 1, "hogBuild", false);
loop_80 = Fn((V _self4162, int _argc4163, V now_4169, V _a4166, V _a4167, V _a4168, V[] _rest4164) => {
MC[] _mc4187 = _mc;
IC[] _ic4175 = _ic;
V SP_4170 = default;
V N_4171 = default;
double F_4172 = 0;
double j_4173 = 0;
V c0_4174 = default;
if (_self4162.IsNullish) _self4162 = GlobalV;
SP_4170 = GetC(GV("window", ref _ic4175[1922]), "SquishPerf", ref _ic4175[1923]);
if (Truthy((SP_4170 is var _t4176 && !Truthy(_t4176) ? _t4176 : GetC(SP_4170, "freeze", ref _ic4175[1924])))) {
V back_4177 = default;
if (Truthy(raf_77)) {
Call(GV("cancelAnimationFrame", ref _ic4175[1925]), V.Undef, raf_77);
}
raf_77 = ((V)(0D));
last_78 = now_4169;
Call(GV("clearTimeout", ref _ic4175[1928]), V.Undef, GetC(loop_80, "fz", ref _ic4175[1927]));
back_4177 = Fn((V _arrowThis4184, int _argc4178, V _a4180, V _a4181, V _a4182, V _a4183, V[] _rest4179) => {
IC[] _ic4185 = _ic;
if (Truthy(GetC(SP_4170, "freeze", ref _ic4185[1929]))) {
SetC(loop_80, "fz", Call(GV("setTimeout", ref _ic4185[1930]), V.Undef, back_4177, ((V)(120D))), ref _ic4185[1931]);
return default;
}
if (Truthy(((!(Truthy(raf_77)) ? V.True : V.False) is var _t4186 && !Truthy(_t4186) ? _t4186 : GetC(ALL_76, "size", ref _ic4185[1932])))) {
raf_77 = Call(GV("requestAnimationFrame", ref _ic4185[1933]), V.Undef, loop_80);
}
return default;
}, 0, "", true);
SetC(loop_80, "fz", Call(GV("setTimeout", ref _ic4175[1934]), V.Undef, back_4177, ((V)(120D))), ref _ic4175[1935]);
return default;
}
raf_77 = (Truthy(GetC(ALL_76, "size", ref _ic4175[1937])) ? Call(GV("requestAnimationFrame", ref _ic4175[1936]), V.Undef, loop_80) : ((V)(0D)));
N_4171 = (Truthy((SP_4170 is var _t4188 && !Truthy(_t4188) ? _t4188 : GetC(SP_4170, "rigStride", ref _ic4175[1938]))) ? InvokeC(SP_4170, "rigStride", ref _mc4187[299]) : ((V)(1D)));
F_4172 = ToNum(SetC(loop_80, "f", ((V)((ToNum(Add((GetC(loop_80, "f", ref _ic4175[1939]) is var _t4189 && Truthy(_t4189) ? _t4189 : ((V)(0D))), ((V)(1D)))) % 997920D))), ref _ic4175[1940]));
j_4173 = 0D;
last_78 = now_4169;
c0_4174 = InvokeC(GV("performance", ref _ic4175[1941]), "now", ref _mc4187[300]);
InvokeC(ALL_76, "forEach", ref _mc4187[303], Fn((V _arrowThis4197, int _argc4190, V I_4196, V _a4193, V _a4194, V _a4195, V[] _rest4191) => {
MC[] _mc4201 = _mc;
IC[] _ic4199 = _ic;
double dt_4198 = 0;
if (Truthy(GetC(I_4196, "sqHold", ref _ic4199[1942]))) {
return default;
}
if (NumTruthy(((j_4173++ + F_4172) % ToNum(N_4171)))) {
return default;
}
if (Truthy((GetC(I_4196, "key", ref _ic4199[1943]) is var _t4200 && !Truthy(_t4200) ? _t4200 : GetC(GV("window", ref _ic4199[1944]), "SquishLazy", ref _ic4199[1945])))) {
InvokeC(GetC(GV("window", ref _ic4199[1947]), "SquishLazy", ref _ic4199[1948]), "need", ref _mc4201[301], GetC(I_4196, "key", ref _ic4199[1946]));
}
dt_4198 = H419(((ToNum(now_4169) - ToNum((GetC(I_4196, "sqT", ref _ic4199[1949]) is var _t4202 && Truthy(_t4202) ? _t4202 : ((V)((ToNum(now_4169) - (16D * ToNum(N_4171)))))))) / 1000D), 0.001, (1D / 20D));
SetC(I_4196, "sqT", now_4169, ref _ic4199[1950]);
try {
Call(tick_67, V.Undef, I_4196, now_4169, ((V)(dt_4198)));
} catch (System.Exception _ex4203) {
V e_4204 = default;
e_4204 = Caught(_ex4203);
if (!(Truthy(GetC(I_4196, "err", ref _ic4199[1951])))) {
SetC(I_4196, "err", ((V)(1D)), ref _ic4199[1952]);
InvokeC(GV("console", ref _ic4199[1953]), "error", ref _mc4201[302], ((V)("RiveRig")), e_4204);
}
}
return default;
}, 1, "", true));
if (Truthy(((SP_4170 is var _t4205 && !Truthy(_t4205) ? _t4205 : GetC(SP_4170, "rigCost", ref _ic4175[1954])) is var _t4206 && !Truthy(_t4206) ? _t4206 : ((V)(j_4173))))) {
InvokeC(SP_4170, "rigCost", ref _mc4187[305], ((V)((ToNum(InvokeC(GV("performance", ref _ic4175[1955]), "now", ref _mc4187[304])) - ToNum(c0_4174)))), N_4171);
}
return default;
}, 1, "loop", false);
rgbOf_89 = FnTup((V _self4207, int _argc4208, V e_4214, V _a4211, V _a4212, V _a4213, V[] _rest4209) => {
MC[] _mc4219 = _mc;
IC[] _ic4217 = _ic;
if (_self4207.IsNullish) _self4207 = GlobalV;
try {
V f_4215 = default;
V m_4216 = default;
f_4215 = (GetC(Call(GV("getComputedStyle", ref _ic4217[1956]), V.Undef, e_4214), "fill", ref _ic4217[1957]) is var _t4218 && Truthy(_t4218) ? _t4218 : ((V)("")));
m_4216 = InvokeC(f_4215, "match", ref _mc4219[306], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_4216)) {
V svg_4220 = default;
V g_4221 = default;
V cs_4222 = default;
svg_4220 = GetC(e_4214, "ownerSVGElement", ref _ic4217[1958]);
g_4221 = (svg_4220 is var _t4223 && !Truthy(_t4223) ? _t4223 : InvokeC(svg_4220, "querySelector", ref _mc4219[307], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_4216, 1)).S("\"]").End()))));
{
double i_4224 = 0;
i_4224 = 0D;
while (true) {
if (!(Truthy(((((i_4224 < 3D) ? V.True : V.False) is var _t4226 && !Truthy(_t4226) ? _t4226 : g_4221) is var _t4227 && !Truthy(_t4227) ? _t4227 : (!(Truthy(InvokeC(g_4221, "querySelector", ref _mc4219[308], ((V)("stop"))))) ? V.True : V.False))))) break;
V hr_4228 = default;
hr_4228 = InvokeC(((InvokeC(g_4221, "getAttribute", ref _mc4219[309], ((V)("href"))) is var _t4229 && Truthy(_t4229) ? _t4229 : InvokeC(g_4221, "getAttribute", ref _mc4219[310], ((V)("xlink:href")))) is var _t4230 && Truthy(_t4230) ? _t4230 : ((V)(""))), "slice", ref _mc4219[311], ((V)(1D)));
g_4221 = (Truthy(hr_4228) ? InvokeC(svg_4220, "querySelector", ref _mc4219[312], ((V)(JsStrBuf.Begin().S("[id=\"").V(hr_4228).S("\"]").End()))) : V.Null);
i_4224++;
}
}
cs_4222 = (Truthy(g_4221) ? InvokeC(InvokeC(new ArrBuilder().Spread(InvokeC(g_4221, "querySelectorAll", ref _mc4219[313], ((V)("stop")))).V, "map", ref _mc4219[314], FnTup((V _arrowThis4238, int _argc4231, V s_4237, V _a4234, V _a4235, V _a4236, V[] _rest4232) => {
IC[] _ic4239 = _ic;
return CallT(rgbP_88, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic4239[1960]), V.Undef, s_4237), "stopColor", ref _ic4239[1961]));
}, 1, "", true)), "filter", ref _mc4219[315], GV("Boolean", ref _ic4217[1959])) : Arr());
if (!(Truthy(GetLen(cs_4222)))) {
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc4219[317], Fn((V _arrowThis4247, int _argc4240, V i_4246, V _a4243, V _a4244, V _a4245, V[] _rest4241) => {
MC[] _mc4257 = _mc;
return ((V)((ToNum(InvokeC(cs_4222, "reduce", ref _mc4257[316], Fn((V _arrowThis4256, int _argc4248, V a_4254, V c_4255, V _a4252, V _a4253, V[] _rest4249) => {
return Add(a_4254, GetK(c_4255, i_4246));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(cs_4222)))));
}, 1, "", true)));
}
return Tup.Of((Call(rgbP_88, V.Undef, f_4215) is var _t4258 && Truthy(_t4258) ? _t4258 : Arr(((V)(200D)), ((V)(140D)), ((V)(100D)))));
} catch (System.Exception _ex4259) {
V x_4260 = default;
x_4260 = Caught(_ex4259);
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return default;
}, 1, "rgbOf", false);
hsl_90 = FnTup((V _self4261, int _argc4262, V _a4264, V _a4265, V _a4266, V _a4267, V[] _rest4263) => {
double mx_4275 = 0;
double mn_4276 = 0;
double l_4277 = 0;
double h_4278 = 0;
double s_4279 = 0;
V r_4270 = default;
V g_4272 = default;
V b_4274 = default;
if (_self4261.IsNullish) _self4261 = GlobalV;
{ V _t4268 = ListOf(_a4264);
{ V _t4269 = GetIdx(_t4268, 0D);
r_4270 = _t4269; }
{ V _t4271 = GetIdx(_t4268, 1D);
g_4272 = _t4271; }
{ V _t4273 = GetIdx(_t4268, 2D);
b_4274 = _t4273; }
}
r_4270 = ((V)((ToNum(r_4270) / 255D)));
g_4272 = ((V)((ToNum(g_4272) / 255D)));
b_4274 = ((V)((ToNum(b_4274) / 255D)));
mx_4275 = Max(ToNum(r_4270), ToNum(g_4272), ToNum(b_4274));
mn_4276 = Min(ToNum(r_4270), ToNum(g_4272), ToNum(b_4274));
l_4277 = ((mx_4275 + mn_4276) / 2D);
h_4278 = 0D;
s_4279 = 0D;
if ((mx_4275 != mn_4276)) {
double d_4280 = 0;
d_4280 = (mx_4275 - mn_4276);
s_4279 = ((l_4277 > 0.5) ? (d_4280 / ((2D - mx_4275) - mn_4276)) : (d_4280 / (mx_4275 + mn_4276)));
h_4278 = (SEqN(r_4270, mx_4275) ? (((ToNum(g_4272) - ToNum(b_4274)) / d_4280) + (Lt(g_4272, b_4274) ? 6D : 0D)) : (SEqN(g_4272, mx_4275) ? (((ToNum(b_4274) - ToNum(r_4270)) / d_4280) + 2D) : (((ToNum(r_4270) - ToNum(g_4272)) / d_4280) + 4D)));
h_4278 = (h_4278 / 6D);
}
return new Tup(((V)(h_4278)), ((V)(s_4279)), ((V)(l_4277)));
return default;
}, 1, "hsl", false);
hex_91 = Fn((V _self4281, int _argc4282, V _a4284, V _a4285, V _a4286, V _a4287, V[] _rest4283) => {
MC[] _mc4315 = _mc;
V f_4295 = default;
V h_4290 = default;
V s_4292 = default;
V l_4294 = default;
if (_self4281.IsNullish) _self4281 = GlobalV;
{ V _t4288 = ListOf(_a4284);
{ V _t4289 = GetIdx(_t4288, 0D);
h_4290 = _t4289; }
{ V _t4291 = GetIdx(_t4288, 1D);
s_4292 = _t4291; }
{ V _t4293 = GetIdx(_t4288, 2D);
l_4294 = _t4293; }
}
f_4295 = Fn((V _arrowThis4303, int _argc4296, V n_4302, V _a4299, V _a4300, V _a4301, V[] _rest4297) => {
double k_4304 = 0;
double a_4305 = 0;
k_4304 = (ToNum(Add(n_4302, ((V)((ToNum(h_4290) * 12D))))) % 12D);
a_4305 = (ToNum(s_4292) * Min(ToNum(l_4294), (1D - ToNum(l_4294))));
return ((V)(Round((255D * (ToNum(l_4294) - (a_4305 * Max((-1D), Min((k_4304 - 3D), (9D - k_4304), 1D))))))));
return default;
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(Arr(Call(f_4295, V.Undef, ((V)(0D))), Call(f_4295, V.Undef, ((V)(8D))), Call(f_4295, V.Undef, ((V)(4D)))), "map", ref _mc4315[320], Fn((V _arrowThis4313, int _argc4306, V v_4312, V _a4309, V _a4310, V _a4311, V[] _rest4307) => {
MC[] _mc4314 = _mc;
return InvokeC(InvokeC(v_4312, "toString", ref _mc4314[318], ((V)(16D))), "padStart", ref _mc4314[319], ((V)(2D)), ((V)("0")));
}, 1, "", true)), "join", ref _mc4315[321], ((V)("")))).End()));
return default;
}, 1, "hex", false);
lightSrc_95 = Fn((V _self4316, int _argc4317, V I_4323, V k_4324, V _a4321, V _a4322, V[] _rest4318) => {
MC[] _mc4343 = _mc;
IC[] _ic4326 = _ic;
V E_4325 = default;
if (_self4316.IsNullish) _self4316 = GlobalV;
E_4325 = (GetC(I_4323, "E", ref _ic4326[1962]) is var _t4327 && Truthy(_t4327) ? _t4327 : NewObj(0).V);
if (SEqS(k_4324, "head")) {
return GetC(E_4325, "skull", ref _ic4326[1963]);
}
if (SEqS(k_4324, "body")) {
return GetC(E_4325, "body", ref _ic4326[1964]);
}
if (SEqS(k_4324, "mane")) {
return GetC(E_4325, "mane", ref _ic4326[1965]);
}
if (SEqS(k_4324, "tail")) {
return GetC(E_4325, "tailF", ref _ic4326[1966]);
}
if ((SEqS(k_4324, "armL") || SEqS(k_4324, "armR"))) {
return (GetC(E_4325, "arms", ref _ic4326[1967]) is var _t4328 && !Truthy(_t4328) ? _t4328 : GetIdx(GetC(E_4325, "arms", ref _ic4326[1968]), (SEqS(k_4324, "armL") ? 0D : 1D)));
}
if ((SEqS(k_4324, "footL") || SEqS(k_4324, "footR"))) {
return ((GetC(E_4325, "feet", ref _ic4326[1969]) is var _t4329 && !Truthy(_t4329) ? _t4329 : GetIdx(GetC(E_4325, "feet", ref _ic4326[1970]), (SEqS(k_4324, "footL") ? 0D : 1D))) is var _t4330 && !Truthy(_t4330) ? _t4330 : GetC(GetIdx(GetC(E_4325, "feet", ref _ic4326[1971]), (SEqS(k_4324, "footL") ? 0D : 1D)), "f", ref _ic4326[1972]));
}
if ((SEqS(k_4324, "earL") || SEqS(k_4324, "earR"))) {
V e_4331 = default;
e_4331 = InvokeC((GetC(E_4325, "ears", ref _ic4326[1977]) is var _t4342 && Truthy(_t4342) ? _t4342 : Arr()), "find", ref _mc4343[322], Fn((V _arrowThis4339, int _argc4332, V x_4338, V _a4335, V _a4336, V _a4337, V[] _rest4333) => {
IC[] _ic4340 = _ic;
return (GetC(x_4338, "o", ref _ic4340[1973]) is var _t4341 && !Truthy(_t4341) ? _t4341 : (SEq(GetC(GetC(x_4338, "o", ref _ic4340[1974]), "parentNode", ref _ic4340[1975]), GetK(GetC(I_4323, "pg", ref _ic4340[1976]), k_4324)) ? V.True : V.False));
}, 1, "", true));
return (e_4331 is var _t4344 && !Truthy(_t4344) ? _t4344 : GetC(e_4331, "o", ref _ic4326[1978]));
}
return V.Null;
return default;
}, 2, "lightSrc", false);
applyLook_97 = Fn((V _self4345, int _argc4346, V I_4352, V _a4349, V _a4350, V _a4351, V[] _rest4347) => {
MC[] _mc4360 = _mc;
IC[] _ic4355 = _ic;
V LK_4353 = default;
V L_4354 = default;
if (_self4345.IsNullish) _self4345 = GlobalV;
LK_4353 = (!GetC(I_4352, "lookM", ref _ic4355[1980]).IsNullish ? GetC(I_4352, "lookM", ref _ic4355[1979]) : ((V)(LOOK_87)));
L_4354 = (Truthy(LK_4353) ? Object_assign(NewObj(0).V, (GetC(I_4352, "sceneL", ref _ic4355[1981]) is var _t4356 && Truthy(_t4356) ? _t4356 : LOOK0_85), (GetK(MODES_86, LK_4353) is var _t4357 && Truthy(_t4357) ? _t4357 : NewObj(0).V)) : V.Null);
if (Truthy((L_4354 is var _t4358 && !Truthy(_t4358) ? _t4358 : (SEq(GetC(L_4354, "lineC", ref _ic4355[1982]), V.Null) ? V.True : V.False)))) {
Delete(L_4354, "lineC");
}
if (Truthy(((L_4354 is var _t4359 && !Truthy(_t4359) ? _t4359 : (GetC(L_4354, "face", ref _ic4355[1983]).IsNullish ? V.True : V.False)) is var _t4361 && !Truthy(_t4361) ? _t4361 : InvokeC(FACE_96, "has", ref _mc4360[323], GetC(I_4352, "key", ref _ic4355[1984]))))) {
SetC(L_4354, "face", InvokeC(FACE_96, "get", ref _mc4360[324], GetC(I_4352, "key", ref _ic4355[1985])), ref _ic4355[1986]);
}
SetC(I_4352, "curL", L_4354, ref _ic4355[1987]);
if (Truthy(GetC(I_4352, "root", ref _ic4355[1988]))) {
Call(setLight_104, V.Undef, I_4352, L_4354);
}
SetC(I_4352, "olDirty", ((V)(1D)), ref _ic4355[1989]);
return default;
}, 1, "applyLook", false);
faceLines_98 = Fn((V _self4362, int _argc4363, V I_4369, V L_4370, V _a4367, V _a4368, V[] _rest4364) => {
MC[] _mc4399 = _mc;
IC[] _ic4375 = _ic;
V E_4371 = default;
V fw_4372 = default;
V NS_4373 = default;
V one_4374 = default;
if (_self4362.IsNullish) _self4362 = GlobalV;
E_4371 = (GetC(I_4369, "E", ref _ic4375[1990]) is var _t4376 && Truthy(_t4376) ? _t4376 : NewObj(0).V);
fw_4372 = ((L_4370 is var _t4377 && !Truthy(_t4377) ? _t4377 : GetC(L_4370, "face", ref _ic4375[1991])) is var _t4378 && Truthy(_t4378) ? _t4378 : ((V)(0D)));
NS_4373 = ((V)("http://www.w3.org/2000/svg"));
SetC(I_4369, "faceW", fw_4372, ref _ic4375[1992]);
one_4374 = Fn((V _arrowThis4387, int _argc4379, V e_4385, V w_4386, V _a4383, V _a4384, V[] _rest4380) => {
MC[] _mc4388 = _mc;
if (!(Truthy(e_4385))) {
return default;
}
if (Truthy(fw_4372)) {
InvokeC(e_4385, "setAttribute", ref _mc4388[325], ((V)("stroke")), Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, e_4385)));
InvokeC(e_4385, "setAttribute", ref _mc4388[326], ((V)("stroke-width")), ((V)(H423(ToNum(w_4386)))));
InvokeC(e_4385, "setAttribute", ref _mc4388[327], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4385, "setAttribute", ref _mc4388[328], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4388[330], Fn((V _arrowThis4396, int _argc4389, V a_4395, V _a4392, V _a4393, V _a4394, V[] _rest4390) => {
MC[] _mc4397 = _mc;
return InvokeC(e_4385, "removeAttribute", ref _mc4397[329], a_4395);
}, 1, "", true));
}
return default;
}, 2, "", true);
Call(one_4374, V.Undef, GetC(E_4371, "nose", ref _ic4375[1993]), ((V)((ToNum(fw_4372) * 1.7))));
Call(one_4374, V.Undef, GetC(E_4371, "mopen", ref _ic4375[1994]), ((V)((ToNum(fw_4372) * 1.7))));
if (Truthy(GetC(E_4371, "muzzle", ref _ic4375[1995]))) {
Call(one_4374, V.Undef, GetC(E_4371, "muzzle", ref _ic4375[1996]), ((V)((ToNum(fw_4372) * 1.6))));
if (Truthy(fw_4372)) {
InvokeC(GetC(E_4371, "muzzle", ref _ic4375[1999]), "setAttribute", ref _mc4399[331], ((V)("stroke")), Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, (GetC(E_4371, "skull", ref _ic4375[1997]) is var _t4398 && Truthy(_t4398) ? _t4398 : GetC(E_4371, "muzzle", ref _ic4375[1998])))));
InvokeC(GetC(E_4371, "muzzle", ref _ic4375[2000]), "setAttribute", ref _mc4399[332], ((V)("stroke-opacity")), ((V)("0.5")));
} else {
InvokeC(GetC(E_4371, "muzzle", ref _ic4375[2001]), "removeAttribute", ref _mc4399[333], ((V)("stroke-opacity")));
}
}
if (Truthy(GetC(E_4371, "mouth", ref _ic4375[2002]))) {
if (GetC(I_4369, "mouthW0", ref _ic4375[2003]).IsNullish) {
SetC(I_4369, "mouthW0", (InvokeC(GetC(E_4371, "mouth", ref _ic4375[2004]), "getAttribute", ref _mc4399[334], ((V)("stroke-width"))) is var _t4400 && Truthy(_t4400) ? _t4400 : ((V)("1.2"))), ref _ic4375[2005]);
}
InvokeC(GetC(E_4371, "mouth", ref _ic4375[2009]), "setAttribute", ref _mc4399[335], ((V)("stroke-width")), (Truthy(fw_4372) ? ((V)(H423(Max(ToNum(GetC(I_4369, "mouthW0", ref _ic4375[2006])), (ToNum(GetC(I_4369, "mouthW0", ref _ic4375[2007])) + (ToNum(fw_4372) * 0.55)))))) : GetC(I_4369, "mouthW0", ref _ic4375[2008])));
}
InvokeC((GetC(E_4371, "eyes", ref _ic4375[2023]) is var _t4425 && Truthy(_t4425) ? _t4425 : Arr()), "forEach", ref _mc4399[341], Fn((V _arrowThis4408, int _argc4401, V o_4407, V _a4404, V _a4405, V _a4406, V[] _rest4402) => {
MC[] _mc4411 = _mc;
IC[] _ic4409 = _ic;
if (!(Truthy(GetC(o_4407, "e", ref _ic4409[2010])))) {
return default;
}
if (Truthy(((!(Truthy(GetC(o_4407, "ring", ref _ic4409[2011]))) ? V.True : V.False) is var _t4410 && !Truthy(_t4410) ? _t4410 : fw_4372))) {
SetC(o_4407, "ring", InvokeC(GV("document", ref _ic4409[2012]), "createElementNS", ref _mc4411[336], NS_4373, ((V)("path"))), ref _ic4409[2013]);
InvokeC(Arr(((V)("fill")), ((V)("none")), ((V)("stroke-linecap")), ((V)("round")), ((V)("stroke-linejoin")), ((V)("round")), ((V)("pointer-events")), ((V)("none")), ((V)("data-lt")), ((V)("1"))), "reduce", ref _mc4411[338], Fn((V _arrowThis4422, int _argc4412, V k_4418, V v_4419, V i_4420, V a_4421, V[] _rest4413) => {
MC[] _mc4424 = _mc;
IC[] _ic4423 = _ic;
if (NumTruthy((ToNum(i_4420) % 2D))) {
InvokeC(GetC(o_4407, "ring", ref _ic4423[2014]), "setAttribute", ref _mc4424[337], GetIdx(a_4421, (ToNum(i_4420) - 1D)), v_4419);
}
return k_4418;
return default;
}, 4, "", true), ((V)(0D)));
InvokeC(GetC(o_4407, "e", ref _ic4409[2016]), "before", ref _mc4411[339], GetC(o_4407, "ring", ref _ic4409[2015]));
SetC(o_4407, "ringD", V.Null, ref _ic4409[2017]);
}
if (Truthy(GetC(o_4407, "ring", ref _ic4409[2018]))) {
SetC(GetC(GetC(o_4407, "ring", ref _ic4409[2019]), "style", ref _ic4409[2020]), "display", ((V)((Truthy(fw_4372) ? "" : "none"))), ref _ic4409[2021]);
InvokeC(GetC(o_4407, "ring", ref _ic4409[2022]), "setAttribute", ref _mc4411[340], ((V)("stroke")), ((V)("#1c1024")));
}
return default;
}, 1, "", true));
return default;
}, 2, "faceLines", false);
sqSvgPt_99 = Fn((V _self4426, int _argc4427, V e_4433, V x_4434, V y_4435, V _a4432, V[] _rest4428) => {
MC[] _mc4439 = _mc;
IC[] _ic4438 = _ic;
V s_4436 = default;
V q_4437 = default;
if (_self4426.IsNullish) _self4426 = GlobalV;
s_4436 = GetC(e_4433, "ownerSVGElement", ref _ic4438[2024]);
if ((!(Truthy(s_4436)) || !(Truthy(GetC(s_4436, "createSVGPoint", ref _ic4438[2025]))))) {
return New(GV("DOMPoint", ref _ic4438[2026]), x_4434, y_4435);
}
q_4437 = InvokeC(s_4436, "createSVGPoint", ref _mc4439[342]);
SetC(q_4437, "x", x_4434, ref _ic4438[2027]);
SetC(q_4437, "y", y_4435, ref _ic4438[2028]);
return q_4437;
return default;
}, 3, "sqSvgPt", false);
outlineEls_100 = Fn((V _self4440, int _argc4441, V I_4447, V _a4444, V _a4445, V _a4446, V[] _rest4442) => {
MC[] _mc4472 = _mc;
IC[] _ic4470 = _ic;
V root_4448 = default;
V els_4449 = default;
V info_4450 = default;
V all_4451 = default;
V late_4452 = default;
V tubes_4453 = default;
V filledT_4454 = default;
V rb_4455 = default;
double RA_4456 = 0;
V each_4457 = default;
V RSE_4458 = default;
V PART_4459 = default;
V roleOf_4460 = default;
V footOf_4461 = default;
V BE_4462 = default;
V fillA_4463 = default;
V @out_4464 = default;
V R0_4465 = default;
V rs_4466 = default;
V grp_4467 = default;
double ci_4468 = 0;
V tb_4469 = default;
if (_self4440.IsNullish) _self4440 = GlobalV;
root_4448 = (GetC(I_4447, "root", ref _ic4470[2029]) is var _t4471 && Truthy(_t4471) ? _t4471 : GetC(I_4447, "art", ref _ic4470[2030]));
if (((!(Truthy(root_4448)) || !(Truthy(GetC(root_4448, "getCTM", ref _ic4470[2031])))) || !(Truthy(InvokeC(root_4448, "getCTM", ref _mc4472[343]))))) {
return V.Null;
}
els_4449 = InvokeC(new ArrBuilder().Spread(InvokeC(root_4448, "querySelectorAll", ref _mc4472[345], ((V)("path,ellipse,circle,rect,polygon")))).V, "filter", ref _mc4472[346], Fn((V _arrowThis4480, int _argc4473, V e_4479, V _a4476, V _a4477, V _a4478, V[] _rest4474) => {
MC[] _mc4481 = _mc;
return (!(Truthy(InvokeC(e_4479, "closest", ref _mc4481[344], ((V)("defs,clipPath,mask,pattern,[data-lt],[data-nol]"))))) ? V.True : V.False);
}, 1, "", true));
info_4450 = Arr();
all_4451 = Arr();
late_4452 = Arr();
tubes_4453 = Arr();
filledT_4454 = New(GV("Set", ref _ic4470[2032]));
rb_4455 = InvokeC(root_4448, "getBoundingClientRect", ref _mc4472[347]);
RA_4456 = Max(1D, (ToNum(GetC(rb_4455, "width", ref _ic4470[2033])) * ToNum(GetC(rb_4455, "height", ref _ic4470[2034]))));
each_4457 = Arr();
RSE_4458 = Call(Fn((V _arrowThis4489, int _argc4482, V q_4488, V _a4485, V _a4486, V _a4487, V[] _rest4483) => {
IC[] _ic4490 = _ic;
return (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(q_4488, "a", ref _ic4490[2035])) * ToNum(GetC(q_4488, "d", ref _ic4490[2036]))) - (ToNum(GetC(q_4488, "b", ref _ic4490[2037])) * ToNum(GetC(q_4488, "c", ref _ic4490[2038])))))))) is var _t4491 && Truthy(_t4491) ? _t4491 : ((V)(1D)));
}, 1, "", true), V.Undef, InvokeC(root_4448, "getCTM", ref _mc4472[348]));
PART_4459 = New(GV("Set", ref _ic4470[2039]), Arr(((V)("head")), ((V)("arm")), ((V)("hand")), ((V)("foot")), ((V)("leg")), ((V)("wing")), ((V)("tail")), ((V)("earF")), ((V)("earP")), ((V)("pup"))));
roleOf_4460 = New(GV("Map", ref _ic4470[2040]));
InvokeC((GetC(I_4447, "items", ref _ic4470[2045]) is var _t4504 && Truthy(_t4504) ? _t4504 : Arr()), "forEach", ref _mc4472[352], Fn((V _arrowThis4499, int _argc4492, V q_4498, V _a4495, V _a4496, V _a4497, V[] _rest4493) => {
MC[] _mc4502 = _mc;
IC[] _ic4500 = _ic;
if (Truthy((q_4498 is var _t4501 && !Truthy(_t4501) ? _t4501 : GetC(q_4498, "e", ref _ic4500[2041])))) {
InvokeC(roleOf_4460, "set", ref _mc4502[351], GetC(q_4498, "e", ref _ic4500[2042]), (InvokeC(PART_4459, "has", ref _mc4502[349], GetC(q_4498, "role", ref _ic4500[2043])) is var _t4503 && Truthy(_t4503) ? _t4503 : InvokeC(PART_4459, "has", ref _mc4502[350], GetC(q_4498, "pet", ref _ic4500[2044]))));
}
return default;
}, 1, "", true));
footOf_4461 = New(GV("Map", ref _ic4470[2046]));
BE_4462 = ((!(Truthy(GetC(I_4447, "generic", ref _ic4470[2047]))) ? V.True : V.False) is var _t4505 && !Truthy(_t4505) ? _t4505 : GetC(I_4447, "E", ref _ic4470[2048]));
if (Truthy(BE_4462)) {
InvokeC(InvokeC(Arr(GetC(BE_4462, "skull", ref _ic4470[2052]), GetC(BE_4462, "tailF", ref _ic4470[2053])), "concat", ref _mc4472[355], (GetC(BE_4462, "arms", ref _ic4470[2049]) is var _t4515 && Truthy(_t4515) ? _t4515 : Arr()), InvokeC((GetC(BE_4462, "ears", ref _ic4470[2051]) is var _t4526 && Truthy(_t4526) ? _t4526 : Arr()), "map", ref _mc4472[354], Fn((V _arrowThis4523, int _argc4516, V x_4522, V _a4519, V _a4520, V _a4521, V[] _rest4517) => {
IC[] _ic4524 = _ic;
return (x_4522 is var _t4525 && !Truthy(_t4525) ? _t4525 : GetC(x_4522, "o", ref _ic4524[2050]));
}, 1, "", true))), "forEach", ref _mc4472[356], Fn((V _arrowThis4513, int _argc4506, V e_4512, V _a4509, V _a4510, V _a4511, V[] _rest4507) => {
MC[] _mc4514 = _mc;
if (Truthy(e_4512)) {
InvokeC(roleOf_4460, "set", ref _mc4514[353], e_4512, (true ? V.True : V.False));
}
return default;
}, 1, "", true));
InvokeC((GetC(BE_4462, "feet", ref _ic4470[2057]) is var _t4539 && Truthy(_t4539) ? _t4539 : Arr()), "forEach", ref _mc4472[359], Fn((V _arrowThis4535, int _argc4527, V f_4533, V i_4534, V _a4531, V _a4532, V[] _rest4528) => {
MC[] _mc4538 = _mc;
IC[] _ic4536 = _ic;
if (Truthy((f_4533 is var _t4537 && !Truthy(_t4537) ? _t4537 : GetC(f_4533, "f", ref _ic4536[2054])))) {
InvokeC(roleOf_4460, "set", ref _mc4538[357], GetC(f_4533, "f", ref _ic4536[2055]), (true ? V.True : V.False));
InvokeC(footOf_4461, "set", ref _mc4538[358], GetC(f_4533, "f", ref _ic4536[2056]), ((V)((Truthy(i_4534) ? "footR" : "footL"))));
}
return default;
}, 2, "", true));
if (Truthy(GetC(BE_4462, "collar", ref _ic4470[2058]))) {
InvokeC(roleOf_4460, "set", ref _mc4472[360], GetC(BE_4462, "collar", ref _ic4470[2059]), (true ? V.True : V.False));
}
}
fillA_4463 = Fn((V _arrowThis4548, int _argc4540, V e_4546, V cs_4547, V _a4544, V _a4545, V[] _rest4541) => {
MC[] _mc4553 = _mc;
IC[] _ic4551 = _ic;
double a_4549 = 0;
V m_4550 = default;
a_4549 = ToNum(GetC(cs_4547, "fillOpacity", ref _ic4551[2060]));
m_4550 = InvokeC((GetC(cs_4547, "fill", ref _ic4551[2061]) is var _t4552 && Truthy(_t4552) ? _t4552 : ((V)(""))), "match", ref _mc4553[361], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_4550)) {
V svg_4554 = default;
V g_4555 = default;
V st_4556 = default;
svg_4554 = GetC(e_4546, "ownerSVGElement", ref _ic4551[2062]);
g_4555 = (svg_4554 is var _t4557 && !Truthy(_t4557) ? _t4557 : InvokeC(svg_4554, "querySelector", ref _mc4553[362], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_4550, 1)).S("\"]").End()))));
st_4556 = (Truthy(g_4555) ? new ArrBuilder().Spread(InvokeC(g_4555, "querySelectorAll", ref _mc4553[363], ((V)("stop")))).V : Arr());
if (Truthy(GetLen(st_4556))) {
a_4549 = (a_4549 * (ToNum(InvokeC(st_4556, "reduce", ref _mc4553[364], Fn((V _arrowThis4566, int _argc4558, V t_4564, V x_4565, V _a4562, V _a4563, V[] _rest4559) => {
IC[] _ic4567 = _ic;
return Add(t_4564, ((V)(ToNum(GetC(Call(GV("getComputedStyle", ref _ic4567[2063]), V.Undef, x_4565), "stopOpacity", ref _ic4567[2064])))));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(st_4556))));
}
}
return ((V)(a_4549));
return default;
}, 2, "", true);
InvokeC(els_4449, "forEach", ref _mc4472[385], Fn((V _arrowThis4575, int _argc4568, V e_4574, V _a4571, V _a4572, V _a4573, V[] _rest4569) => {
MC[] _mc4591 = _mc;
IC[] _ic4587 = _ic;
V cs_4576 = default;
double op_4577 = 0;
V cl_4578 = default;
V a_4579 = default;
V hid_4580 = default;
V ctm_4581 = default;
double fa_4582 = 0;
V it_4583 = default;
V olg_4584 = default;
V ss_4585 = default;
V r_4586 = default;
cs_4576 = Call(GV("getComputedStyle", ref _ic4587[2065]), V.Undef, e_4574);
if ((!(Truthy(GetC(cs_4576, "fill", ref _ic4587[2066]))) || SEqS(GetC(cs_4576, "fill", ref _ic4587[2067]), "none"))) {
if (Truthy(((((((SEqS(GetC(e_4574, "tagName", ref _ic4587[2068]), "path") ? V.True : V.False) is var _t4588 && !Truthy(_t4588) ? _t4588 : GetC(cs_4576, "stroke", ref _ic4587[2069])) is var _t4589 && !Truthy(_t4589) ? _t4589 : (!SEqS(GetC(cs_4576, "stroke", ref _ic4587[2070]), "none") ? V.True : V.False)) is var _t4590 && !Truthy(_t4590) ? _t4590 : ((!(Truthy(GetC(cs_4576, "strokeDasharray", ref _ic4587[2071]))) || SEqS(GetC(cs_4576, "strokeDasharray", ref _ic4587[2072]), "none")) ? V.True : V.False)) is var _t4592 && !Truthy(_t4592) ? _t4592 : (!(Truthy(InvokeC(e_4574, "getAttribute", ref _mc4591[365], ((V)("clip-path"))))) ? V.True : V.False)) is var _t4593 && !Truthy(_t4593) ? _t4593 : (!(Truthy(InvokeC(e_4574, "getAttribute", ref _mc4591[366], ((V)("mask"))))) ? V.True : V.False)))) {
PushC(tubes_4453, ref _mc4591[367], e_4574);
}
return default;
}
if (SEqS(GetC(cs_4576, "visibility", ref _ic4587[2073]), "hidden")) {
return default;
}
op_4577 = (SEqS(GetC(cs_4576, "display", ref _ic4587[2075]), "none") ? 0D : ToNum(GetC(cs_4576, "opacity", ref _ic4587[2074])));
cl_4578 = (!(!(Truthy((InvokeC(e_4574, "getAttribute", ref _mc4591[368], ((V)("clip-path"))) is var _t4594 && Truthy(_t4594) ? _t4594 : InvokeC(e_4574, "getAttribute", ref _mc4591[369], ((V)("mask"))))))) ? V.True : V.False);
a_4579 = GetC(e_4574, "parentNode", ref _ic4587[2076]);
hid_4580 = (SEqS(GetC(cs_4576, "display", ref _ic4587[2077]), "none") ? V.True : V.False);
while (Truthy(((a_4579 is var _t4595 && !Truthy(_t4595) ? _t4595 : (!SEq(a_4579, root_4448) ? V.True : V.False)) is var _t4596 && !Truthy(_t4596) ? _t4596 : (SEqN(GetC(a_4579, "nodeType", ref _ic4587[2078]), 1D) ? V.True : V.False)))) {
V s2_4597 = default;
if (Truthy((((InvokeC(a_4579, "getAttribute", ref _mc4591[370], ((V)("clip-path"))) is var _t4598 && Truthy(_t4598) ? _t4598 : InvokeC(a_4579, "getAttribute", ref _mc4591[371], ((V)("mask")))) is var _t4601 && !Truthy(_t4601) ? _t4601 : (!(Truthy(((BE_4462 is var _t4599 && !Truthy(_t4599) ? _t4599 : InvokeC(roleOf_4460, "get", ref _mc4591[372], e_4574)) is var _t4600 && !Truthy(_t4600) ? _t4600 : (SEq(GetC(a_4579, "parentNode", ref _ic4587[2079]), root_4448) ? V.True : V.False)))) ? V.True : V.False)) is var _t4603 && !Truthy(_t4603) ? _t4603 : (!(Truthy((InvokeC(roleOf_4460, "get", ref _mc4591[373], e_4574) is var _t4602 && !Truthy(_t4602) ? _t4602 : InvokeC(a_4579, "hasAttribute", ref _mc4591[374], ((V)("data-olm")))))) ? V.True : V.False)))) {
cl_4578 = (true ? V.True : V.False);
}
s2_4597 = Call(GV("getComputedStyle", ref _ic4587[2080]), V.Undef, a_4579);
if (SEqS(GetC(s2_4597, "display", ref _ic4587[2081]), "none")) {
hid_4580 = (true ? V.True : V.False);
break;
}
op_4577 = (op_4577 * ToNum(GetC(s2_4597, "opacity", ref _ic4587[2082])));
a_4579 = GetC(a_4579, "parentNode", ref _ic4587[2083]);
}
if (Truthy((hid_4580 is var _t4604 && Truthy(_t4604) ? _t4604 : ((op_4577 < 0.5) ? V.True : V.False)))) {
if (!(Truthy(cl_4578))) {
PushC(late_4452, ref _mc4591[375], e_4574);
}
return default;
}
ctm_4581 = InvokeC(e_4574, "getCTM", ref _mc4591[376]);
if (!(Truthy(ctm_4581))) {
return default;
}
fa_4582 = (ToNum(Call(fillA_4463, V.Undef, e_4574, cs_4576)) * op_4577);
it_4583 = Lit(ref _sh[36], _ln[36], e_4574, ctm_4581, InvokeC(ctm_4581, "inverse", ref _mc4591[377]), GetLen(all_4451));
if ((fa_4582 >= 0.35)) {
PushC(all_4451, ref _mc4591[378], it_4583);
}
olg_4584 = ((!(Truthy(cl_4578)) ? V.True : V.False) is var _t4605 && !Truthy(_t4605) ? _t4605 : InvokeC(e_4574, "closest", ref _mc4591[379], ((V)("[data-ol]"))));
if (Truthy((olg_4584 is var _t4606 && !Truthy(_t4606) ? _t4606 : ((fa_4582 >= 0.6) ? V.True : V.False)))) {
PushC(each_4457, ref _mc4591[382], Lit(ref _sh[37], _ln[37], e_4574, (Call(rgbP_88, V.Undef, InvokeC(olg_4584, "getAttribute", ref _mc4591[380], ((V)("data-olc")))) is var _t4607 && Truthy(_t4607) ? _t4607 : Call(rgbOf_89, V.Undef, e_4574)), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(ctm_4581, "a", ref _ic4587[2084])) * ToNum(GetC(ctm_4581, "d", ref _ic4587[2085]))) - (ToNum(GetC(ctm_4581, "b", ref _ic4587[2086])) * ToNum(GetC(ctm_4581, "c", ref _ic4587[2087])))))) / ToNum(RSE_4458)))) is var _t4608 && Truthy(_t4608) ? _t4608 : ((V)(1D))), (true ? V.True : V.False), (((V)(ToNum(InvokeC(olg_4584, "getAttribute", ref _mc4591[381], ((V)("data-ol")))))) is var _t4609 && Truthy(_t4609) ? _t4609 : ((V)(1D)))));
return default;
}
ss_4585 = (((((!(Truthy(cl_4578)) && (fa_4582 >= 0.6)) ? V.True : V.False) is var _t4610 && !Truthy(_t4610) ? _t4610 : GetC(cs_4576, "stroke", ref _ic4587[2088])) is var _t4611 && !Truthy(_t4611) ? _t4611 : (!SEqS(GetC(cs_4576, "stroke", ref _ic4587[2089]), "none") ? V.True : V.False)) is var _t4612 && !Truthy(_t4612) ? _t4612 : (SEq(GetC(cs_4576, "stroke", ref _ic4587[2090]), GetC(cs_4576, "fill", ref _ic4587[2091])) ? V.True : V.False));
if (Truthy(ss_4585)) {
SetC(it_4583, "ss", ((V)(1D)), ref _ic4587[2092]);
}
if (Truthy(((cl_4578 is var _t4613 && Truthy(_t4613) ? _t4613 : ((fa_4582 < 0.6) ? V.True : V.False)) is var _t4616 && Truthy(_t4616) ? _t4616 : ((GetC(cs_4576, "stroke", ref _ic4587[2093]) is var _t4614 && !Truthy(_t4614) ? _t4614 : (!SEqS(GetC(cs_4576, "stroke", ref _ic4587[2094]), "none") ? V.True : V.False)) is var _t4615 && !Truthy(_t4615) ? _t4615 : (!(Truthy(ss_4585)) ? V.True : V.False))))) {
return default;
}
r_4586 = InvokeC(e_4574, "getBoundingClientRect", ref _mc4591[383]);
if (((ToNum(GetC(r_4586, "width", ref _ic4587[2095])) * ToNum(GetC(r_4586, "height", ref _ic4587[2096]))) < (RA_4456 * 0.004))) {
return default;
}
PushC(info_4450, ref _mc4591[384], it_4583);
return default;
}, 1, "", true));
@out_4464 = Arr();
R0_4465 = InvokeC(root_4448, "getCTM", ref _mc4472[386]);
rs_4466 = (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(R0_4465, "a", ref _ic4470[2097])) * ToNum(GetC(R0_4465, "d", ref _ic4470[2098]))) - (ToNum(GetC(R0_4465, "b", ref _ic4470[2099])) * ToNum(GetC(R0_4465, "c", ref _ic4470[2100])))))))) is var _t4617 && Truthy(_t4617) ? _t4617 : ((V)(1D)));
InvokeC(info_4450, "forEach", ref _mc4472[400], Fn((V _arrowThis4626, int _argc4618, V it_4624, V i_4625, V _a4622, V _a4623, V[] _rest4619) => {
MC[] _mc4635 = _mc;
IC[] _ic4634 = _ic;
V len_4627 = default;
V bb_4628 = default;
double N_4629 = 0;
double cov_4630 = 0;
V under_4631 = default;
V bx_4632 = default;
V by_4633 = default;
len_4627 = ((V)(0D));
bb_4628 = V.Null;
try {
len_4627 = InvokeC(GetC(it_4624, "e", ref _ic4634[2101]), "getTotalLength", ref _mc4635[387]);
bb_4628 = InvokeC(GetC(it_4624, "e", ref _ic4634[2102]), "getBBox", ref _mc4635[388]);
} catch (System.Exception _ex4636) {
V x_4637 = default;
x_4637 = Caught(_ex4636);

}
if ((!(Truthy(len_4627)) || !(Truthy(bb_4628)))) {
return default;
}
N_4629 = 28D;
cov_4630 = 0D;
under_4631 = InvokeC(all_4451, "slice", ref _mc4635[389], ((V)(0D)), GetC(it_4624, "idx", ref _ic4634[2103]));
bx_4632 = Add(GetC(bb_4628, "x", ref _ic4634[2104]), ((V)((ToNum(GetC(bb_4628, "width", ref _ic4634[2105])) / 2D))));
by_4633 = Add(GetC(bb_4628, "y", ref _ic4634[2106]), ((V)((ToNum(GetC(bb_4628, "height", ref _ic4634[2107])) / 2D))));
{
double j_4638 = 0;
j_4638 = 0D;
while (true) {
if (!((j_4638 < N_4629))) break;
V p0_4640 = default;
double vx_4641 = 0;
double vy_4642 = 0;
V vl_4643 = default;
double nd_4644 = 0;
V sp_4645 = default;
p0_4640 = InvokeC(GetC(it_4624, "e", ref _ic4634[2108]), "getPointAtLength", ref _mc4635[390], ((V)(((ToNum(len_4627) * (j_4638 + 0.5)) / N_4629))));
vx_4641 = (ToNum(bx_4632) - ToNum(GetC(p0_4640, "x", ref _ic4634[2109])));
vy_4642 = (ToNum(by_4633) - ToNum(GetC(p0_4640, "y", ref _ic4634[2110])));
vl_4643 = (((V)(Hypot(vx_4641, vy_4642))) is var _t4646 && Truthy(_t4646) ? _t4646 : ((V)(1D)));
nd_4644 = Min(1.2, (ToNum(vl_4643) * 0.5));
sp_4645 = InvokeC(New(GV("DOMPoint", ref _ic4634[2114]), Add(GetC(p0_4640, "x", ref _ic4634[2112]), ((V)(((vx_4641 / ToNum(vl_4643)) * nd_4644)))), Add(GetC(p0_4640, "y", ref _ic4634[2113]), ((V)(((vy_4642 / ToNum(vl_4643)) * nd_4644))))), "matrixTransform", ref _mc4635[391], GetC(it_4624, "ctm", ref _ic4634[2111]));
{
double k_4647 = 0;
k_4647 = 0D;
while (true) {
if (!(Lt(((V)(k_4647)), GetLen(under_4631)))) break;
V lp_4649 = default;
if (Truthy(((GetC(it_4624, "ss", ref _ic4634[2115]) is var _t4650 && !Truthy(_t4650) ? _t4650 : GetC(GetIdx(under_4631, k_4647), "ss", ref _ic4634[2116])) is var _t4651 && !Truthy(_t4651) ? _t4651 : (SEq(GetC(GetC(GetIdx(under_4631, k_4647), "e", ref _ic4634[2117]), "parentNode", ref _ic4634[2118]), GetC(GetC(it_4624, "e", ref _ic4634[2119]), "parentNode", ref _ic4634[2120])) ? V.True : V.False)))) {
goto _cont4648;
}
lp_4649 = InvokeC(sp_4645, "matrixTransform", ref _mc4635[392], GetC(GetIdx(under_4631, k_4647), "inv", ref _ic4634[2121]));
if (Truthy(InvokeC(GetC(GetIdx(under_4631, k_4647), "e", ref _ic4634[2125]), "isPointInFill", ref _mc4635[393], Call(sqSvgPt_99, V.Undef, GetC(GetIdx(under_4631, k_4647), "e", ref _ic4634[2122]), GetC(lp_4649, "x", ref _ic4634[2123]), GetC(lp_4649, "y", ref _ic4634[2124]))))) {
cov_4630++;
break;
}
_cont4648: ;
k_4647++;
}
}
j_4638++;
}
}
if (Truthy(GetC(it_4624, "ss", ref _ic4634[2126]))) {
if (Truthy(((((cov_4630 / N_4629) < 0.88) ? V.True : V.False) is var _t4652 && Truthy(_t4652) ? _t4652 : InvokeC(roleOf_4460, "get", ref _mc4635[394], GetC(it_4624, "e", ref _ic4634[2127]))))) {
PushC(tubes_4453, ref _mc4635[395], GetC(it_4624, "e", ref _ic4634[2128]));
InvokeC(filledT_4454, "add", ref _mc4635[396], GetC(it_4624, "e", ref _ic4634[2129]));
}
return default;
}
if (Truthy(((((cov_4630 / N_4629) < 0.88) ? V.True : V.False) is var _t4653 && Truthy(_t4653) ? _t4653 : InvokeC(roleOf_4460, "get", ref _mc4635[397], GetC(it_4624, "e", ref _ic4634[2130]))))) {
PushC(@out_4464, ref _mc4635[399], Lit(ref _sh[38], _ln[38], GetC(it_4624, "e", ref _ic4634[2131]), Call(rgbOf_89, V.Undef, GetC(it_4624, "e", ref _ic4634[2132])), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(GetC(it_4624, "ctm", ref _ic4634[2133]), "a", ref _ic4634[2134])) * ToNum(GetC(GetC(it_4624, "ctm", ref _ic4634[2135]), "d", ref _ic4634[2136]))) - (ToNum(GetC(GetC(it_4624, "ctm", ref _ic4634[2137]), "b", ref _ic4634[2138])) * ToNum(GetC(GetC(it_4624, "ctm", ref _ic4634[2139]), "c", ref _ic4634[2140])))))) / ToNum(rs_4466)))) is var _t4654 && Truthy(_t4654) ? _t4654 : ((V)(1D))), (((cov_4630 / N_4629) >= 0.88) ? V.True : V.False), InvokeC(footOf_4461, "get", ref _mc4635[398], GetC(it_4624, "e", ref _ic4634[2141]))));
}
return default;
}, 2, "", true));
grp_4467 = New(GV("Map", ref _ic4470[2142]));
InvokeC(@out_4464, "forEach", ref _mc4472[408], Fn((V _arrowThis4662, int _argc4655, V o_4661, V _a4658, V _a4659, V _a4660, V[] _rest4656) => {
MC[] _mc4666 = _mc;
IC[] _ic4664 = _ic;
V k_4663 = default;
k_4663 = ((V)(JsStrBuf.Begin().V(((GetC(GetC(o_4661, "e", ref _ic4664[2143]), "parentNode", ref _ic4664[2144]) is var _t4665 && !Truthy(_t4665) ? _t4665 : GetC(GetC(GetC(o_4661, "e", ref _ic4664[2145]), "parentNode", ref _ic4664[2146]), "__olk", ref _ic4664[2147])) is var _t4667 && Truthy(_t4667) ? _t4667 : SetC(GetC(GetC(o_4661, "e", ref _ic4664[2149]), "parentNode", ref _ic4664[2150]), "__olk", InvokeC(GV("Math", ref _ic4664[2148]), "random", ref _mc4666[401]), ref _ic4664[2151]))).S(":").V(InvokeC(InvokeC(GetC(o_4661, "col", ref _ic4664[2152]), "map", ref _mc4666[402], Fn((V _arrowThis4675, int _argc4668, V v_4674, V _a4671, V _a4672, V _a4673, V[] _rest4669) => {
return ((V)(Round((ToNum(v_4674) / 22D))));
}, 1, "", true)), "join", ref _mc4666[403], ((V)(",")))).End()));
PushC((InvokeC(grp_4467, "get", ref _mc4666[404], k_4663) is var _t4676 && Truthy(_t4676) ? _t4676 : InvokeC(InvokeC(grp_4467, "set", ref _mc4666[405], k_4663, Arr()), "get", ref _mc4666[406], k_4663)), ref _mc4666[407], o_4661);
return default;
}, 1, "", true));
ci_4468 = 0D;
InvokeC(grp_4467, "forEach", ref _mc4472[410], Fn((V _arrowThis4684, int _argc4677, V list_4683, V _a4680, V _a4681, V _a4682, V[] _rest4678) => {
MC[] _mc4694 = _mc;
if (GeN(GetLen(list_4683), 5D)) {
ci_4468++;
InvokeC(list_4683, "forEach", ref _mc4694[409], Fn((V _arrowThis4692, int _argc4685, V o_4691, V _a4688, V _a4689, V _a4690, V[] _rest4686) => {
IC[] _ic4693 = _ic;
SetC(o_4691, "cl", ((V)(ci_4468)), ref _ic4693[2153]);
return default;
}, 1, "", true));
}
return default;
}, 1, "", true));
InvokeC(each_4457, "forEach", ref _mc4472[412], Fn((V _arrowThis4702, int _argc4695, V o_4701, V _a4698, V _a4699, V _a4700, V[] _rest4696) => {
MC[] _mc4703 = _mc;
return PushC(@out_4464, ref _mc4703[411], o_4701);
}, 1, "", true));
tb_4469 = InvokeC(tubes_4453, "map", ref _mc4472[415], Fn((V _arrowThis4711, int _argc4704, V e_4710, V _a4707, V _a4708, V _a4709, V[] _rest4705) => {
MC[] _mc4716 = _mc;
IC[] _ic4715 = _ic;
V cs_4712 = default;
V c_4713 = default;
V fl_4714 = default;
cs_4712 = Call(GV("getComputedStyle", ref _ic4715[2154]), V.Undef, e_4710);
c_4713 = InvokeC(e_4710, "getCTM", ref _mc4716[413]);
fl_4714 = InvokeC(filledT_4454, "has", ref _mc4716[414], e_4710);
return Lit(ref _sh[39], _ln[39], e_4710, fl_4714, (((V)(ParseFloat(GetC(cs_4712, "strokeWidth", ref _ic4715[2155])))) is var _t4717 && Truthy(_t4717) ? _t4717 : ((V)((Truthy(fl_4714) ? 0D : 1D)))), (GetC(cs_4712, "strokeLinecap", ref _ic4715[2156]) is var _t4718 && Truthy(_t4718) ? _t4718 : ((V)("round"))), (GetC(cs_4712, "strokeLinejoin", ref _ic4715[2157]) is var _t4719 && Truthy(_t4719) ? _t4719 : ((V)("round"))), (Truthy(fl_4714) ? Call(rgbOf_89, V.Undef, e_4710) : (Call(rgbP_88, V.Undef, GetC(cs_4712, "stroke", ref _ic4715[2158])) is var _t4720 && Truthy(_t4720) ? _t4720 : Arr(((V)(180D)), ((V)(120D)), ((V)(80D))))), (Truthy(c_4713) ? (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(c_4713, "a", ref _ic4715[2159])) * ToNum(GetC(c_4713, "d", ref _ic4715[2160]))) - (ToNum(GetC(c_4713, "b", ref _ic4715[2161])) * ToNum(GetC(c_4713, "c", ref _ic4715[2162])))))) / ToNum(rs_4466)))) is var _t4721 && Truthy(_t4721) ? _t4721 : ((V)(1D))) : ((V)(1D))));
return default;
}, 1, "", true));
return Lit(ref _sh[40], _ln[40], @out_4464, late_4452, tb_4469);
return default;
}, 1, "outlineEls", false);
outline_102 = Fn((V _self4722, int _argc4723, V I_4729, V _a4726, V _a4727, V _a4728, V[] _rest4724) => {
MC[] _mc4775 = _mc;
IC[] _ic4733 = _ic;
V L_4730 = default;
V lw_4731 = default;
V stk_4732 = default;
if (_self4722.IsNullish) _self4722 = GlobalV;
if (Truthy((GetC(I_4729, "generic", ref _ic4733[2163]) is var _t4734 && !Truthy(_t4734) ? _t4734 : (!(Truthy(GetC(I_4729, "ready", ref _ic4733[2164]))) ? V.True : V.False)))) {
return default;
}
if ((!(Truthy(GetC(I_4729, "olEls", ref _ic4733[2165]))) && !(Truthy((GetC(I_4729, "curL", ref _ic4733[2166]) is var _t4735 && !Truthy(_t4735) ? _t4735 : GetC(GetC(I_4729, "curL", ref _ic4733[2167]), "line", ref _ic4733[2168])))))) {
SetC(I_4729, "olDirty", ((V)(0D)), ref _ic4733[2169]);
return default;
}
if (!(Truthy(GetC(I_4729, "olEls", ref _ic4733[2170])))) {
V r_4736 = default;
r_4736 = Call(outlineEls_100, V.Undef, I_4729);
if (!(Truthy(r_4736))) {
return default;
}
SetC(I_4729, "olEls", GetC(r_4736, "out", ref _ic4733[2171]), ref _ic4733[2172]);
SetC(I_4729, "olLate", GetC(r_4736, "late", ref _ic4733[2173]), ref _ic4733[2174]);
SetC(I_4729, "olTubes", GetC(r_4736, "tubes", ref _ic4733[2175]), ref _ic4733[2176]);
SetC(I_4729, "olN", ((V)(0D)), ref _ic4733[2177]);
}
L_4730 = GetC(I_4729, "curL", ref _ic4733[2178]);
lw_4731 = ((L_4730 is var _t4737 && !Truthy(_t4737) ? _t4737 : GetC(L_4730, "line", ref _ic4733[2179])) is var _t4738 && Truthy(_t4738) ? _t4738 : ((V)(0D)));
SetC(I_4729, "olDirty", ((V)(0D)), ref _ic4733[2180]);
if (!(Truthy(GetC(I_4729, "generic", ref _ic4733[2181])))) {
Call(faceLines_98, V.Undef, I_4729, L_4730);
}
InvokeC(GetC(I_4729, "olEls", ref _ic4733[2227]), "forEach", ref _mc4775[445], Fn((V _arrowThis4746, int _argc4739, V o_4745, V _a4742, V _a4743, V _a4744, V[] _rest4740) => {
MC[] _mc4751 = _mc;
IC[] _ic4748 = _ic;
V e_4747 = default;
e_4747 = GetC(o_4745, "e", ref _ic4748[2182]);
if (Truthy(GetC(o_4745, "cl", ref _ic4748[2183]))) {
V g_4749 = default;
g_4749 = GetK((GetC(I_4729, "olCl", ref _ic4748[2184]) is var _t4750 && Truthy(_t4750) ? _t4750 : SetC(I_4729, "olCl", NewObj(0).V, ref _ic4748[2185])), GetC(o_4745, "cl", ref _ic4748[2186]));
if (!(Truthy(g_4749))) {
g_4749 = SetK(GetC(I_4729, "olCl", ref _ic4748[2188]), GetC(o_4745, "cl", ref _ic4748[2189]), InvokeC(GV("document", ref _ic4748[2187]), "createElementNS", ref _mc4751[416], SVGNS_101, ((V)("g"))));
InvokeC(g_4749, "setAttribute", ref _mc4751[417], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4749, "setAttribute", ref _mc4751[418], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4747, "before", ref _mc4751[419], g_4749);
}
if (!(Truthy(GetC(o_4745, "use", ref _ic4748[2190])))) {
if (!(Truthy(GetC(e_4747, "id", ref _ic4748[2191])))) {
SetC(e_4747, "id", ((V)(JsStrBuf.Begin().S("olc").V((GetC(I_4729, "u", ref _ic4748[2192]) is var _t4752 && Truthy(_t4752) ? _t4752 : ((V)("")))).S("_").V(InvokeC(InvokeC(InvokeC(GV("Math", ref _ic4748[2193]), "random", ref _mc4751[420]), "toString", ref _mc4751[421], ((V)(36D))), "slice", ref _mc4751[422], ((V)(2D)), ((V)(8D)))).End())), ref _ic4748[2194]);
}
SetC(o_4745, "use", InvokeC(GV("document", ref _ic4748[2195]), "createElementNS", ref _mc4751[423], SVGNS_101, ((V)("use"))), ref _ic4748[2196]);
InvokeC(GetC(o_4745, "use", ref _ic4748[2198]), "setAttribute", ref _mc4751[424], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(e_4747, "id", ref _ic4748[2197])).End())));
InvokeC(g_4749, "appendChild", ref _mc4751[425], GetC(o_4745, "use", ref _ic4748[2199]));
}
SetC(GetC(g_4749, "style", ref _ic4748[2200]), "display", ((V)((Truthy(lw_4731) ? "" : "none"))), ref _ic4748[2201]);
if (Truthy(lw_4731)) {
InvokeC(g_4749, "setAttribute", ref _mc4751[426], ((V)("stroke")), (GetC(L_4730, "lineC", ref _ic4748[2202]) is var _t4753 && Truthy(_t4753) ? _t4753 : Call(lineOf_92, V.Undef, GetC(o_4745, "col", ref _ic4748[2203]))));
InvokeC(g_4749, "setAttribute", ref _mc4751[427], ((V)("stroke-width")), ((V)(H423(((ToNum(lw_4731) * 2D) / ToNum(GetC(o_4745, "sc", ref _ic4748[2204])))))));
InvokeC(g_4749, "setAttribute", ref _mc4751[428], ((V)("stroke-linejoin")), ((V)("round")));
}
return default;
}
if (Truthy(GetC(o_4745, "ft", ref _ic4748[2205]))) {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4751[430], Fn((V _arrowThis4761, int _argc4754, V a_4760, V _a4757, V _a4758, V _a4759, V[] _rest4755) => {
MC[] _mc4762 = _mc;
return InvokeC(e_4747, "removeAttribute", ref _mc4762[429], a_4760);
}, 1, "", true));
if (!(Truthy(GetC(o_4745, "fo", ref _ic4748[2206])))) {
SetC(o_4745, "fo", InvokeC(GV("document", ref _ic4748[2207]), "createElementNS", ref _mc4751[431], SVGNS_101, ((V)("path"))), ref _ic4748[2208]);
InvokeC(GetC(o_4745, "fo", ref _ic4748[2209]), "setAttribute", ref _mc4751[432], ((V)("fill")), ((V)("none")));
InvokeC(GetC(o_4745, "fo", ref _ic4748[2210]), "setAttribute", ref _mc4751[433], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(GetC(o_4745, "fo", ref _ic4748[2211]), "setAttribute", ref _mc4751[434], ((V)("data-lt")), ((V)(1D)));
InvokeC(GetC(o_4745, "fo", ref _ic4748[2212]), "setAttribute", ref _mc4751[435], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4747, "before", ref _mc4751[436], GetC(o_4745, "fo", ref _ic4748[2213]));
}
SetC(GetC(GetC(o_4745, "fo", ref _ic4748[2214]), "style", ref _ic4748[2215]), "display", ((V)((Truthy(lw_4731) ? "" : "none"))), ref _ic4748[2216]);
SetC(o_4745, "fd", V.Null, ref _ic4748[2217]);
if (Truthy(lw_4731)) {
InvokeC(GetC(o_4745, "fo", ref _ic4748[2220]), "setAttribute", ref _mc4751[437], ((V)("stroke")), (GetC(L_4730, "lineC", ref _ic4748[2218]) is var _t4763 && Truthy(_t4763) ? _t4763 : Call(lineOf_92, V.Undef, GetC(o_4745, "col", ref _ic4748[2219]))));
InvokeC(GetC(o_4745, "fo", ref _ic4748[2222]), "setAttribute", ref _mc4751[438], ((V)("stroke-width")), ((V)(H423(((ToNum(lw_4731) * 2D) / ToNum(GetC(o_4745, "sc", ref _ic4748[2221])))))));
}
return default;
}
if (Truthy(lw_4731)) {
InvokeC(e_4747, "setAttribute", ref _mc4751[439], ((V)("stroke")), (GetC(L_4730, "lineC", ref _ic4748[2223]) is var _t4764 && Truthy(_t4764) ? _t4764 : Call(lineOf_92, V.Undef, GetC(o_4745, "col", ref _ic4748[2224]))));
InvokeC(e_4747, "setAttribute", ref _mc4751[440], ((V)("stroke-width")), ((V)(H423((((ToNum(lw_4731) * 2D) * ToNum((GetC(o_4745, "k", ref _ic4748[2225]) is var _t4765 && Truthy(_t4765) ? _t4765 : ((V)(1D))))) / ToNum(GetC(o_4745, "sc", ref _ic4748[2226])))))));
InvokeC(e_4747, "setAttribute", ref _mc4751[441], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4747, "setAttribute", ref _mc4751[442], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4751[444], Fn((V _arrowThis4773, int _argc4766, V a_4772, V _a4769, V _a4770, V _a4771, V[] _rest4767) => {
MC[] _mc4774 = _mc;
return InvokeC(e_4747, "removeAttribute", ref _mc4774[443], a_4772);
}, 1, "", true));
}
return default;
}, 1, "", true));
if (Truthy(((!(Truthy(GetC(I_4729, "generic", ref _ic4733[2228]))) ? V.True : V.False) is var _t4776 && !Truthy(_t4776) ? _t4776 : GetC(I_4729, "E", ref _ic4733[2229])))) {
InvokeC((GetC(GetC(I_4729, "E", ref _ic4733[2231]), "ears", ref _ic4733[2232]) is var _t4797 && Truthy(_t4797) ? _t4797 : Arr()), "forEach", ref _mc4775[451], Fn((V _arrowThis4784, int _argc4777, V x_4783, V _a4780, V _a4781, V _a4782, V[] _rest4778) => {
MC[] _mc4796 = _mc;
IC[] _ic4794 = _ic;
return InvokeC((GetC(x_4783, "mk", ref _ic4794[2230]) is var _t4795 && Truthy(_t4795) ? _t4795 : Arr()), "forEach", ref _mc4796[450], Fn((V _arrowThis4792, int _argc4785, V m_4791, V _a4788, V _a4789, V _a4790, V[] _rest4786) => {
MC[] _mc4793 = _mc;
if (Truthy(lw_4731)) {
InvokeC(m_4791, "setAttribute", ref _mc4793[446], ((V)("stroke")), ((V)("#000")));
InvokeC(m_4791, "setAttribute", ref _mc4793[447], ((V)("stroke-width")), ((V)(H423((ToNum(lw_4731) * 2D)))));
InvokeC(m_4791, "setAttribute", ref _mc4793[448], ((V)("stroke-linejoin")), ((V)("round")));
} else {
InvokeC(m_4791, "removeAttribute", ref _mc4793[449], ((V)("stroke")));
}
return default;
}, 1, "", true));
}, 1, "", true));
}
stk_4732 = (GetC(I_4729, "olStk", ref _ic4733[2233]) is var _t4798 && Truthy(_t4798) ? _t4798 : SetC(I_4729, "olStk", New(GV("Map", ref _ic4733[2234])), ref _ic4733[2235]));
InvokeC((GetC(I_4729, "olTubes", ref _ic4733[2253]) is var _t4812 && Truthy(_t4812) ? _t4812 : Arr()), "forEach", ref _mc4775[465], Fn((V _arrowThis4806, int _argc4799, V t_4805, V _a4802, V _a4803, V _a4804, V[] _rest4800) => {
MC[] _mc4810 = _mc;
IC[] _ic4809 = _ic;
V par_4807 = default;
V S_4808 = default;
if (!(Truthy(GetC(t_4805, "fl", ref _ic4809[2236])))) {
return default;
}
par_4807 = GetC(GetC(t_4805, "e", ref _ic4809[2237]), "parentNode", ref _ic4809[2238]);
if (!(Truthy(par_4807))) {
return default;
}
S_4808 = InvokeC(stk_4732, "get", ref _mc4810[452], par_4807);
if (!(Truthy(S_4808))) {
V g_4811 = default;
g_4811 = GetC(par_4807, "__olTube", ref _ic4809[2239]);
if ((!(Truthy(g_4811)) || !SEq(GetC(g_4811, "parentNode", ref _ic4809[2240]), par_4807))) {
g_4811 = SetC(par_4807, "__olTube", InvokeC(GV("document", ref _ic4809[2241]), "createElementNS", ref _mc4810[453], SVGNS_101, ((V)("g"))), ref _ic4809[2242]);
InvokeC(g_4811, "setAttribute", ref _mc4810[454], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4811, "setAttribute", ref _mc4810[455], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4811, "setAttribute", ref _mc4810[456], ((V)("fill")), ((V)("none")));
InvokeC(par_4807, "insertBefore", ref _mc4810[457], g_4811, GetC(par_4807, "firstChild", ref _ic4809[2243]));
}
S_4808 = Lit(ref _sh[41], _ln[41], par_4807, Arr(), InvokeC(GV("document", ref _ic4809[2244]), "createElementNS", ref _mc4810[458], SVGNS_101, ((V)("path"))));
InvokeC(GetC(S_4808, "p", ref _ic4809[2245]), "setAttribute", ref _mc4810[459], ((V)("stroke-linecap")), ((V)("round")));
InvokeC(GetC(S_4808, "p", ref _ic4809[2246]), "setAttribute", ref _mc4810[460], ((V)("stroke-linejoin")), ((V)("round")));
SetC(GetC(GetC(S_4808, "p", ref _ic4809[2247]), "style", ref _ic4809[2248]), "display", ((V)("none")), ref _ic4809[2249]);
InvokeC(g_4811, "appendChild", ref _mc4810[461], GetC(S_4808, "p", ref _ic4809[2250]));
InvokeC(stk_4732, "set", ref _mc4810[462], par_4807, S_4808);
}
if (LtN(InvokeC(GetC(S_4808, "ts", ref _ic4809[2251]), "indexOf", ref _mc4810[463], t_4805), 0D)) {
PushC(GetC(S_4808, "ts", ref _ic4809[2252]), ref _mc4810[464], t_4805);
}
return default;
}, 1, "", true));
InvokeC(stk_4732, "forEach", ref _mc4775[467], Fn((V _arrowThis4820, int _argc4813, V S_4819, V _a4816, V _a4817, V _a4818, V[] _rest4814) => {
MC[] _mc4824 = _mc;
IC[] _ic4821 = _ic;
InvokeC(GetC(S_4819, "p", ref _ic4821[2257]), "setAttribute", ref _mc4824[466], ((V)("stroke")), ((L_4730 is var _t4822 && !Truthy(_t4822) ? _t4822 : GetC(L_4730, "lineC", ref _ic4821[2254])) is var _t4823 && Truthy(_t4823) ? _t4823 : Call(lineOf_92, V.Undef, GetC(GetI(GetC(S_4819, "ts", ref _ic4821[2255]), 0), "col", ref _ic4821[2256]))));
SetC(S_4819, "d", SetC(S_4819, "w", SetC(S_4819, "o", SetC(S_4819, "tr", V.Undef, ref _ic4821[2258]), ref _ic4821[2259]), ref _ic4821[2260]), ref _ic4821[2261]);
if (!(Truthy(lw_4731))) {
SetC(GetC(GetC(S_4819, "p", ref _ic4821[2262]), "style", ref _ic4821[2263]), "display", ((V)("none")), ref _ic4821[2264]);
}
return default;
}, 1, "", true));
InvokeC((GetC(I_4729, "olTubes", ref _ic4733[2295]) is var _t4840 && Truthy(_t4840) ? _t4840 : Arr()), "forEach", ref _mc4775[478], Fn((V _arrowThis4832, int _argc4825, V t_4831, V _a4828, V _a4829, V _a4830, V[] _rest4826) => {
MC[] _mc4837 = _mc;
IC[] _ic4834 = _ic;
V par_4833 = default;
par_4833 = GetC(GetC(t_4831, "e", ref _ic4834[2265]), "parentNode", ref _ic4834[2266]);
if (Truthy(((!(Truthy(par_4833)) ? V.True : V.False) is var _t4835 && Truthy(_t4835) ? _t4835 : GetC(t_4831, "fl", ref _ic4834[2267])))) {
return default;
}
if (!(Truthy(GetC(t_4831, "p", ref _ic4834[2268])))) {
V g_4836 = default;
g_4836 = GetC(par_4833, "__olTube", ref _ic4834[2269]);
if ((!(Truthy(g_4836)) || !SEq(GetC(g_4836, "parentNode", ref _ic4834[2270]), par_4833))) {
g_4836 = SetC(par_4833, "__olTube", InvokeC(GV("document", ref _ic4834[2271]), "createElementNS", ref _mc4837[468], SVGNS_101, ((V)("g"))), ref _ic4834[2272]);
InvokeC(g_4836, "setAttribute", ref _mc4837[469], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4836, "setAttribute", ref _mc4837[470], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4836, "setAttribute", ref _mc4837[471], ((V)("fill")), ((V)("none")));
InvokeC(par_4833, "insertBefore", ref _mc4837[472], g_4836, GetC(par_4833, "firstChild", ref _ic4834[2273]));
}
SetC(t_4831, "p", InvokeC(GV("document", ref _ic4834[2274]), "createElementNS", ref _mc4837[473], SVGNS_101, ((V)("path"))), ref _ic4834[2275]);
InvokeC(GetC(t_4831, "p", ref _ic4834[2277]), "setAttribute", ref _mc4837[474], ((V)("stroke-linecap")), GetC(t_4831, "cap", ref _ic4834[2276]));
InvokeC(GetC(t_4831, "p", ref _ic4834[2279]), "setAttribute", ref _mc4837[475], ((V)("stroke-linejoin")), GetC(t_4831, "join", ref _ic4834[2278]));
SetC(GetC(GetC(t_4831, "p", ref _ic4834[2280]), "style", ref _ic4834[2281]), "display", ((V)("none")), ref _ic4834[2282]);
InvokeC(g_4836, "appendChild", ref _mc4837[476], GetC(t_4831, "p", ref _ic4834[2283]));
SetC(t_4831, "d", SetC(t_4831, "w", SetC(t_4831, "o", SetC(t_4831, "tr", V.Null, ref _ic4834[2284]), ref _ic4834[2285]), ref _ic4834[2286]), ref _ic4834[2287]);
}
InvokeC(GetC(t_4831, "p", ref _ic4834[2290]), "setAttribute", ref _mc4837[477], ((V)("stroke")), ((L_4730 is var _t4838 && !Truthy(_t4838) ? _t4838 : GetC(L_4730, "lineC", ref _ic4834[2288])) is var _t4839 && Truthy(_t4839) ? _t4839 : Call(lineOf_92, V.Undef, GetC(t_4831, "col", ref _ic4834[2289]))));
SetC(t_4831, "w", V.Null, ref _ic4834[2291]);
if (!(Truthy(lw_4731))) {
SetC(GetC(GetC(t_4831, "p", ref _ic4834[2292]), "style", ref _ic4834[2293]), "display", ((V)("none")), ref _ic4834[2294]);
}
return default;
}, 1, "", true));
return default;
}, 1, "outline", false);
outlineTick_103 = Fn((V _self4841, int _argc4842, V I_4848, V _a4845, V _a4846, V _a4847, V[] _rest4843) => {
MC[] _mc4876 = _mc;
IC[] _ic4851 = _ic;
V L_4849 = default;
V lw_4850 = default;
if (_self4841.IsNullish) _self4841 = GlobalV;
L_4849 = GetC(I_4848, "curL", ref _ic4851[2296]);
lw_4850 = ((L_4849 is var _t4852 && !Truthy(_t4852) ? _t4852 : GetC(L_4849, "line", ref _ic4851[2297])) is var _t4853 && Truthy(_t4853) ? _t4853 : ((V)(0D)));
if ((!(Truthy(lw_4850)) || !(Truthy(GetC(I_4848, "olEls", ref _ic4851[2298]))))) {
return default;
}
if (!(Truthy(GetC(I_4848, "generic", ref _ic4851[2299])))) {
V pb_4854 = default;
pb_4854 = GetC(GetC(I_4848, "pg", ref _ic4851[2300]), "body", ref _ic4851[2301]);
InvokeC(GetC(I_4848, "olEls", ref _ic4851[2343]), "forEach", ref _mc4876[493], Fn((V _arrowThis4862, int _argc4855, V o_4861, V _a4858, V _a4859, V _a4860, V[] _rest4856) => {
MC[] _mc4869 = _mc;
IC[] _ic4867 = _ic;
V e_4863 = default;
V pf_4864 = default;
V vis_4865 = default;
V d_4866 = default;
if (!(Truthy(GetC(o_4861, "fo", ref _ic4867[2302])))) {
return default;
}
e_4863 = GetC(o_4861, "e", ref _ic4867[2303]);
pf_4864 = GetK(GetC(I_4848, "pg", ref _ic4867[2304]), GetC(o_4861, "ft", ref _ic4867[2305]));
vis_4865 = ((GetC(e_4863, "isConnected", ref _ic4867[2306]) is var _t4868 && !Truthy(_t4868) ? _t4868 : (!SEqS(GetC(GetC(e_4863, "style", ref _ic4867[2307]), "display", ref _ic4867[2308]), "none") ? V.True : V.False)) is var _t4870 && !Truthy(_t4870) ? _t4870 : (!SEqS(InvokeC(e_4863, "getAttribute", ref _mc4869[479], ((V)("opacity"))), "0") ? V.True : V.False));
if (!(Truthy(vis_4865))) {
if (!SEqS(GetC(GetC(GetC(o_4861, "fo", ref _ic4867[2309]), "style", ref _ic4867[2310]), "display", ref _ic4867[2311]), "none")) {
SetC(GetC(GetC(o_4861, "fo", ref _ic4867[2312]), "style", ref _ic4867[2313]), "display", ((V)("none")), ref _ic4867[2314]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(o_4861, "fo", ref _ic4867[2315]), "style", ref _ic4867[2316]), "display", ref _ic4867[2317]), "none")) {
SetC(GetC(GetC(o_4861, "fo", ref _ic4867[2318]), "style", ref _ic4867[2319]), "display", ((V)("")), ref _ic4867[2320]);
}
if (Truthy(((pb_4854 is var _t4871 && !Truthy(_t4871) ? _t4871 : pf_4864) is var _t4872 && !Truthy(_t4872) ? _t4872 : ((V)(((double)(ToInt32(ToNum(InvokeC(pb_4854, "compareDocumentPosition", ref _mc4869[480], pf_4864))) & ToInt32(4D)))))))) {
V g_4873 = default;
V po_4874 = default;
g_4873 = GetC(I_4848, "olFootG", ref _ic4867[2321]);
if ((!(Truthy(g_4873)) || !SEq(GetC(g_4873, "parentNode", ref _ic4867[2322]), pb_4854))) {
g_4873 = SetC(I_4848, "olFootG", InvokeC(GV("document", ref _ic4867[2323]), "createElementNS", ref _mc4869[481], SVGNS_101, ((V)("g"))), ref _ic4867[2324]);
InvokeC(g_4873, "setAttribute", ref _mc4869[482], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4873, "setAttribute", ref _mc4869[483], ((V)("pointer-events")), ((V)("none")));
}
if (!SEq(GetC(pb_4854, "firstChild", ref _ic4867[2325]), g_4873)) {
InvokeC(pb_4854, "insertBefore", ref _mc4869[484], g_4873, GetC(pb_4854, "firstChild", ref _ic4867[2326]));
}
if (!SEq(GetC(GetC(o_4861, "fo", ref _ic4867[2327]), "parentNode", ref _ic4867[2328]), g_4873)) {
InvokeC(g_4873, "appendChild", ref _mc4869[485], GetC(o_4861, "fo", ref _ic4867[2329]));
}
po_4874 = InvokeC(pf_4864, "getAttribute", ref _mc4869[486], ((V)("opacity")));
if (!SEq(GetC(o_4861, "po", ref _ic4867[2330]), po_4874)) {
SetC(o_4861, "po", po_4874, ref _ic4867[2331]);
if (po_4874.IsNullish) {
InvokeC(GetC(o_4861, "fo", ref _ic4867[2332]), "removeAttribute", ref _mc4869[487], ((V)("opacity")));
} else {
InvokeC(GetC(o_4861, "fo", ref _ic4867[2333]), "setAttribute", ref _mc4869[488], ((V)("opacity")), po_4874);
}
}
} else {
if (!SEq(GetC(GetC(o_4861, "fo", ref _ic4867[2334]), "nextSibling", ref _ic4867[2335]), e_4863)) {
InvokeC(e_4863, "before", ref _mc4869[489], GetC(o_4861, "fo", ref _ic4867[2336]));
}
if (!GetC(o_4861, "po", ref _ic4867[2337]).IsNullish) {
SetC(o_4861, "po", V.Null, ref _ic4867[2338]);
InvokeC(GetC(o_4861, "fo", ref _ic4867[2339]), "removeAttribute", ref _mc4869[490], ((V)("opacity")));
}
}
d_4866 = (InvokeC(e_4863, "getAttribute", ref _mc4869[491], ((V)("d"))) is var _t4875 && Truthy(_t4875) ? _t4875 : ((V)("")));
if (!SEq(GetC(o_4861, "fd", ref _ic4867[2340]), d_4866)) {
SetC(o_4861, "fd", d_4866, ref _ic4867[2341]);
InvokeC(GetC(o_4861, "fo", ref _ic4867[2342]), "setAttribute", ref _mc4869[492], ((V)("d")), d_4866);
}
return default;
}, 1, "", true));
}
if (Truthy(GetC(I_4848, "olStk", ref _ic4851[2344]))) {
InvokeC(GetC(I_4848, "olStk", ref _ic4851[2387]), "forEach", ref _mc4876[506], Fn((V _arrowThis4884, int _argc4877, V S_4883, V _a4880, V _a4881, V _a4882, V[] _rest4878) => {
MC[] _mc4899 = _mc;
IC[] _ic4892 = _ic;
JsStrBuf d_4885 = null;
V w_4886 = default;
V o_4887 = default;
V tr_4888 = default;
double f_4889 = 0;
V g_4890 = default;
d_4885 = JsStrBuf.Local("");
w_4886 = ((V)(0D));
o_4887 = V.Null;
tr_4888 = V.Null;
f_4889 = 1D;
{
foreach (V _k4891 in new JsIter(GetC(S_4883, "ts", ref _ic4892[2345]))) {
V t_4893 = default;
t_4893 = _k4891;
V e_4894 = default;
V op_4895 = default;
V dd_4896 = default;
V swA_4897 = default;
V sw_4898 = default;
e_4894 = GetC(t_4893, "e", ref _ic4892[2346]);
if (((!(Truthy(GetC(e_4894, "isConnected", ref _ic4892[2347]))) || !SEq(GetC(e_4894, "parentNode", ref _ic4892[2348]), GetC(S_4883, "par", ref _ic4892[2349]))) || SEqS(GetC(GetC(e_4894, "style", ref _ic4892[2350]), "display", ref _ic4892[2351]), "none"))) {
continue;
}
op_4895 = InvokeC(e_4894, "getAttribute", ref _mc4899[494], ((V)("opacity")));
dd_4896 = (InvokeC(e_4894, "getAttribute", ref _mc4899[495], ((V)("data-old"))) is var _t4900 && Truthy(_t4900) ? _t4900 : InvokeC(e_4894, "getAttribute", ref _mc4899[496], ((V)("d"))));
if ((SEqS(op_4895, "0") || !(Truthy(dd_4896)))) {
continue;
}
d_4885.V(dd_4896).S(" ");
swA_4897 = InvokeC(e_4894, "getAttribute", ref _mc4899[497], ((V)("stroke-width")));
sw_4898 = Add((!swA_4897.IsNullish ? ((V)(ParseFloat(swA_4897))) : GetC(t_4893, "sw0", ref _ic4892[2352])), ((V)(((2D * ToNum(lw_4850)) / ToNum(GetC(t_4893, "sc", ref _ic4892[2353]))))));
if (Gt(sw_4898, w_4886)) {
w_4886 = sw_4898;
}
if (NumTruthy(f_4889)) {
f_4889 = 0D;
o_4887 = op_4895;
tr_4888 = InvokeC(e_4894, "getAttribute", ref _mc4899[498], ((V)("transform")));
}
}
}
if (!(((d_4885.Str).Length != 0))) {
if (!SEqS(GetC(GetC(GetC(S_4883, "p", ref _ic4892[2354]), "style", ref _ic4892[2355]), "display", ref _ic4892[2356]), "none")) {
SetC(GetC(GetC(S_4883, "p", ref _ic4892[2357]), "style", ref _ic4892[2358]), "display", ((V)("none")), ref _ic4892[2359]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(S_4883, "p", ref _ic4892[2360]), "style", ref _ic4892[2361]), "display", ref _ic4892[2362]), "none")) {
SetC(GetC(GetC(S_4883, "p", ref _ic4892[2363]), "style", ref _ic4892[2364]), "display", ((V)("")), ref _ic4892[2365]);
}
g_4890 = GetC(GetC(S_4883, "p", ref _ic4892[2366]), "parentNode", ref _ic4892[2367]);
if (Truthy((g_4890 is var _t4901 && !Truthy(_t4901) ? _t4901 : (!SEq(GetC(GetC(S_4883, "par", ref _ic4892[2368]), "firstChild", ref _ic4892[2369]), g_4890) ? V.True : V.False)))) {
InvokeC(GetC(S_4883, "par", ref _ic4892[2372]), "insertBefore", ref _mc4899[499], g_4890, GetC(GetC(S_4883, "par", ref _ic4892[2370]), "firstChild", ref _ic4892[2371]));
}
if (!SEqS(GetC(S_4883, "d", ref _ic4892[2373]), d_4885.Str)) {
SetC(S_4883, "d", ((V)(d_4885.Str)), ref _ic4892[2374]);
InvokeC(GetC(S_4883, "p", ref _ic4892[2375]), "setAttribute", ref _mc4899[500], ((V)("d")), ((V)(d_4885.Str)));
}
w_4886 = ((V)(H423(ToNum(w_4886))));
if (!SEq(GetC(S_4883, "w", ref _ic4892[2376]), w_4886)) {
SetC(S_4883, "w", w_4886, ref _ic4892[2377]);
InvokeC(GetC(S_4883, "p", ref _ic4892[2378]), "setAttribute", ref _mc4899[501], ((V)("stroke-width")), w_4886);
}
if (!SEq(GetC(S_4883, "o", ref _ic4892[2379]), o_4887)) {
SetC(S_4883, "o", o_4887, ref _ic4892[2380]);
if (o_4887.IsNullish) {
InvokeC(GetC(S_4883, "p", ref _ic4892[2381]), "removeAttribute", ref _mc4899[502], ((V)("opacity")));
} else {
InvokeC(GetC(S_4883, "p", ref _ic4892[2382]), "setAttribute", ref _mc4899[503], ((V)("opacity")), o_4887);
}
}
if (!SEq(GetC(S_4883, "tr", ref _ic4892[2383]), tr_4888)) {
SetC(S_4883, "tr", tr_4888, ref _ic4892[2384]);
if (tr_4888.IsNullish) {
InvokeC(GetC(S_4883, "p", ref _ic4892[2385]), "removeAttribute", ref _mc4899[504], ((V)("transform")));
} else {
InvokeC(GetC(S_4883, "p", ref _ic4892[2386]), "setAttribute", ref _mc4899[505], ((V)("transform")), tr_4888);
}
}
return default;
}, 1, "", true));
}
InvokeC((GetC(I_4848, "olTubes", ref _ic4851[2446]) is var _t4926 && Truthy(_t4926) ? _t4926 : Arr()), "forEach", ref _mc4876[527], Fn((V _arrowThis4909, int _argc4902, V t_4908, V _a4905, V _a4906, V _a4907, V[] _rest4903) => {
MC[] _mc4919 = _mc;
IC[] _ic4918 = _ic;
V e_4910 = default;
V swA_4911 = default;
V sw_4912 = default;
V op_4913 = default;
V par_4914 = default;
V d_4915 = default;
double w_4916 = 0;
V tr_4917 = default;
if (!(Truthy(GetC(t_4908, "p", ref _ic4918[2388])))) {
return default;
}
e_4910 = GetC(t_4908, "e", ref _ic4918[2389]);
swA_4911 = InvokeC(e_4910, "getAttribute", ref _mc4919[507], ((V)("stroke-width")));
sw_4912 = (!swA_4911.IsNullish ? ((V)(ParseFloat(swA_4911))) : GetC(t_4908, "sw0", ref _ic4918[2390]));
op_4913 = InvokeC(e_4910, "getAttribute", ref _mc4919[508], ((V)("opacity")));
if ((((SEqS(GetC(GetC(e_4910, "style", ref _ic4918[2391]), "display", ref _ic4918[2392]), "none") || SEqS(op_4913, "0")) || !(Truthy((GetC(t_4908, "fl", ref _ic4918[2393]) is var _t4920 && Truthy(_t4920) ? _t4920 : (GeN(sw_4912, 3D) ? V.True : V.False))))) || !(Truthy(GetC(e_4910, "isConnected", ref _ic4918[2394]))))) {
if (!SEqS(GetC(GetC(GetC(t_4908, "p", ref _ic4918[2395]), "style", ref _ic4918[2396]), "display", ref _ic4918[2397]), "none")) {
SetC(GetC(GetC(t_4908, "p", ref _ic4918[2398]), "style", ref _ic4918[2399]), "display", ((V)("none")), ref _ic4918[2400]);
}
return default;
}
par_4914 = GetC(e_4910, "parentNode", ref _ic4918[2401]);
if (Truthy((GetC(GetC(t_4908, "p", ref _ic4918[2402]), "parentNode", ref _ic4918[2403]) is var _t4921 && !Truthy(_t4921) ? _t4921 : (!SEq(GetC(GetC(GetC(t_4908, "p", ref _ic4918[2404]), "parentNode", ref _ic4918[2405]), "parentNode", ref _ic4918[2406]), par_4914) ? V.True : V.False)))) {
V g_4922 = default;
g_4922 = GetC(par_4914, "__olTube", ref _ic4918[2407]);
if ((!(Truthy(g_4922)) || !SEq(GetC(g_4922, "parentNode", ref _ic4918[2408]), par_4914))) {
g_4922 = SetC(par_4914, "__olTube", InvokeC(GV("document", ref _ic4918[2409]), "createElementNS", ref _mc4919[509], SVGNS_101, ((V)("g"))), ref _ic4918[2410]);
InvokeC(g_4922, "setAttribute", ref _mc4919[510], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4922, "setAttribute", ref _mc4919[511], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4922, "setAttribute", ref _mc4919[512], ((V)("fill")), ((V)("none")));
InvokeC(par_4914, "insertBefore", ref _mc4919[513], g_4922, GetC(par_4914, "firstChild", ref _ic4918[2411]));
}
InvokeC(g_4922, "appendChild", ref _mc4919[514], GetC(t_4908, "p", ref _ic4918[2412]));
} else {
if (Truthy(((!SEq(GetC(par_4914, "firstChild", ref _ic4918[2413]), GetC(GetC(t_4908, "p", ref _ic4918[2414]), "parentNode", ref _ic4918[2415])) ? V.True : V.False) is var _t4923 && !Truthy(_t4923) ? _t4923 : GetC(GetC(t_4908, "p", ref _ic4918[2416]), "parentNode", ref _ic4918[2417])))) {
InvokeC(par_4914, "insertBefore", ref _mc4919[515], GetC(GetC(t_4908, "p", ref _ic4918[2418]), "parentNode", ref _ic4918[2419]), GetC(par_4914, "firstChild", ref _ic4918[2420]));
}
}
if (SEqS(GetC(GetC(GetC(t_4908, "p", ref _ic4918[2421]), "style", ref _ic4918[2422]), "display", ref _ic4918[2423]), "none")) {
SetC(GetC(GetC(t_4908, "p", ref _ic4918[2424]), "style", ref _ic4918[2425]), "display", ((V)("")), ref _ic4918[2426]);
}
if (!SEq(GetC(t_4908, "op", ref _ic4918[2427]), op_4913)) {
SetC(t_4908, "op", op_4913, ref _ic4918[2428]);
if (op_4913.IsNullish) {
InvokeC(GetC(t_4908, "p", ref _ic4918[2429]), "removeAttribute", ref _mc4919[516], ((V)("opacity")));
} else {
InvokeC(GetC(t_4908, "p", ref _ic4918[2430]), "setAttribute", ref _mc4919[517], ((V)("opacity")), op_4913);
}
}
d_4915 = ((InvokeC(e_4910, "getAttribute", ref _mc4919[518], ((V)("data-old"))) is var _t4924 && Truthy(_t4924) ? _t4924 : InvokeC(e_4910, "getAttribute", ref _mc4919[519], ((V)("d")))) is var _t4925 && Truthy(_t4925) ? _t4925 : ((V)("")));
if (!SEq(GetC(t_4908, "d", ref _ic4918[2431]), d_4915)) {
SetC(t_4908, "d", d_4915, ref _ic4918[2432]);
InvokeC(GetC(t_4908, "p", ref _ic4918[2433]), "setAttribute", ref _mc4919[520], ((V)("d")), d_4915);
}
w_4916 = H423(ToNum(Add(sw_4912, ((V)(((2D * ToNum(lw_4850)) / ToNum(GetC(t_4908, "sc", ref _ic4918[2434]))))))));
if (!SEqN(GetC(t_4908, "w", ref _ic4918[2435]), w_4916)) {
SetC(t_4908, "w", ((V)(w_4916)), ref _ic4918[2436]);
InvokeC(GetC(t_4908, "p", ref _ic4918[2437]), "setAttribute", ref _mc4919[521], ((V)("stroke-width")), ((V)(w_4916)));
}
if (!SEq(GetC(t_4908, "o", ref _ic4918[2438]), op_4913)) {
SetC(t_4908, "o", op_4913, ref _ic4918[2439]);
if (op_4913.IsNullish) {
InvokeC(GetC(t_4908, "p", ref _ic4918[2440]), "removeAttribute", ref _mc4919[522], ((V)("opacity")));
} else {
InvokeC(GetC(t_4908, "p", ref _ic4918[2441]), "setAttribute", ref _mc4919[523], ((V)("opacity")), op_4913);
}
}
tr_4917 = InvokeC(e_4910, "getAttribute", ref _mc4919[524], ((V)("transform")));
if (!SEq(GetC(t_4908, "tr", ref _ic4918[2442]), tr_4917)) {
SetC(t_4908, "tr", tr_4917, ref _ic4918[2443]);
if (tr_4917.IsNullish) {
InvokeC(GetC(t_4908, "p", ref _ic4918[2444]), "removeAttribute", ref _mc4919[525], ((V)("transform")));
} else {
InvokeC(GetC(t_4908, "p", ref _ic4918[2445]), "setAttribute", ref _mc4919[526], ((V)("transform")), tr_4917);
}
}
return default;
}, 1, "", true));
if (Truthy(((GetC(I_4848, "olLate", ref _ic4851[2447]) is var _t4927 && !Truthy(_t4927) ? _t4927 : GetLen(GetC(I_4848, "olLate", ref _ic4851[2448]))) is var _t4928 && !Truthy(_t4928) ? _t4928 : (((IncM(I_4848, "olN", 1D, true) % 20D) == 0D) ? V.True : V.False)))) {
V root_4929 = default;
V seen_4930 = default;
root_4929 = (GetC(I_4848, "root", ref _ic4851[2449]) is var _t4931 && Truthy(_t4931) ? _t4931 : GetC(I_4848, "art", ref _ic4851[2450]));
seen_4930 = InvokeC(GetC(I_4848, "olLate", ref _ic4851[2457]), "some", ref _mc4876[528], Fn((V _arrowThis4939, int _argc4932, V e_4938, V _a4935, V _a4936, V _a4937, V[] _rest4933) => {
IC[] _ic4942 = _ic;
V a_4940 = default;
double op_4941 = 0;
if (!(Truthy(GetC(e_4938, "isConnected", ref _ic4942[2451])))) {
return (false ? V.True : V.False);
}
a_4940 = e_4938;
op_4941 = 1D;
while (Truthy(((a_4940 is var _t4943 && !Truthy(_t4943) ? _t4943 : (!SEq(a_4940, root_4929) ? V.True : V.False)) is var _t4944 && !Truthy(_t4944) ? _t4944 : (SEqN(GetC(a_4940, "nodeType", ref _ic4942[2452]), 1D) ? V.True : V.False)))) {
V s2_4945 = default;
s2_4945 = Call(GV("getComputedStyle", ref _ic4942[2453]), V.Undef, a_4940);
if (SEqS(GetC(s2_4945, "display", ref _ic4942[2454]), "none")) {
return (false ? V.True : V.False);
}
op_4941 = (op_4941 * ToNum(GetC(s2_4945, "opacity", ref _ic4942[2455])));
a_4940 = GetC(a_4940, "parentNode", ref _ic4942[2456]);
}
return ((op_4941 >= 0.6) ? V.True : V.False);
return default;
}, 1, "", true));
if (Truthy(seen_4930)) {
V r_4946 = default;
r_4946 = Call(outlineEls_100, V.Undef, I_4848);
if (Truthy(r_4946)) {
V have_4947 = default;
V tb_4948 = default;
have_4947 = New(GV("Set", ref _ic4851[2460]), InvokeC(GetC(I_4848, "olEls", ref _ic4851[2459]), "map", ref _mc4876[529], Fn((V _arrowThis4956, int _argc4949, V o_4955, V _a4952, V _a4953, V _a4954, V[] _rest4950) => {
IC[] _ic4957 = _ic;
return GetC(o_4955, "e", ref _ic4957[2458]);
}, 1, "", true)));
tb_4948 = New(GV("Set", ref _ic4851[2463]), InvokeC((GetC(I_4848, "olTubes", ref _ic4851[2462]) is var _t4967 && Truthy(_t4967) ? _t4967 : Arr()), "map", ref _mc4876[530], Fn((V _arrowThis4965, int _argc4958, V t_4964, V _a4961, V _a4962, V _a4963, V[] _rest4959) => {
IC[] _ic4966 = _ic;
return GetC(t_4964, "e", ref _ic4966[2461]);
}, 1, "", true)));
InvokeC(GetC(r_4946, "out", ref _ic4851[2466]), "forEach", ref _mc4876[533], Fn((V _arrowThis4975, int _argc4968, V o_4974, V _a4971, V _a4972, V _a4973, V[] _rest4969) => {
MC[] _mc4977 = _mc;
IC[] _ic4976 = _ic;
if (!(Truthy(InvokeC(have_4947, "has", ref _mc4977[531], GetC(o_4974, "e", ref _ic4976[2464]))))) {
PushC(GetC(I_4848, "olEls", ref _ic4976[2465]), ref _mc4977[532], o_4974);
}
return default;
}, 1, "", true));
InvokeC(GetC(r_4946, "tubes", ref _ic4851[2469]), "forEach", ref _mc4876[536], Fn((V _arrowThis4985, int _argc4978, V t_4984, V _a4981, V _a4982, V _a4983, V[] _rest4979) => {
MC[] _mc4987 = _mc;
IC[] _ic4986 = _ic;
if (!(Truthy(InvokeC(tb_4948, "has", ref _mc4987[534], GetC(t_4984, "e", ref _ic4986[2467]))))) {
PushC(GetC(I_4848, "olTubes", ref _ic4986[2468]), ref _mc4987[535], t_4984);
}
return default;
}, 1, "", true));
SetC(I_4848, "olLate", InvokeC(GetC(I_4848, "olLate", ref _ic4851[2471]), "filter", ref _mc4876[538], Fn((V _arrowThis4995, int _argc4988, V e_4994, V _a4991, V _a4992, V _a4993, V[] _rest4989) => {
MC[] _mc4997 = _mc;
IC[] _ic4996 = _ic;
return (GeN(InvokeC(GetC(r_4946, "late", ref _ic4996[2470]), "indexOf", ref _mc4997[537], e_4994), 0D) ? V.True : V.False);
}, 1, "", true)), ref _ic4851[2472]);
Call(outline_102, V.Undef, I_4848);
}
}
}
return default;
}, 1, "outlineTick", false);
setLight_104 = Fn((V _self4998, int _argc4999, V I_5005, V L_5006, V _a5003, V _a5004, V[] _rest5000) => {
MC[] _mc5024 = _mc;
IC[] _ic5022 = _ic;
V svg_5007 = default;
V u_5008 = default;
V NS_5009 = default;
V df_5010 = default;
V mkL_5011 = default;
V T_5012 = default;
V tintOn_5013 = default;
V st_5014 = default;
V ac_5015 = default;
V rc_5016 = default;
V sh_5017 = default;
V mix_5018 = default;
V d_5019 = default;
V n_5020 = default;
V oc_5021 = default;
if (_self4998.IsNullish) _self4998 = GlobalV;
svg_5007 = (GetC(I_5005, "root", ref _ic5022[2473]) is var _t5023 && !Truthy(_t5023) ? _t5023 : GetC(GetC(I_5005, "root", ref _ic5022[2474]), "ownerSVGElement", ref _ic5022[2475]));
if (!(Truthy(svg_5007))) {
return default;
}
u_5008 = GetC(I_5005, "u", ref _ic5022[2476]);
NS_5009 = ((V)("http://www.w3.org/2000/svg"));
df_5010 = InvokeC(svg_5007, "querySelector", ref _mc5024[539], ((V)("defs")));
mkL_5011 = Fn((V _arrowThis5034, int _argc5025, V tag_5031, V at_5032, V par_5033, V _a5030, V[] _rest5026) => {
MC[] _mc5037 = _mc;
IC[] _ic5036 = _ic;
V e_5035 = default;
e_5035 = InvokeC(GV("document", ref _ic5036[2477]), "createElementNS", ref _mc5037[540], NS_5009, tag_5031);
InvokeC(Object_keys(at_5032), "forEach", ref _mc5037[542], Fn((V _arrowThis5045, int _argc5038, V k_5044, V _a5041, V _a5042, V _a5043, V[] _rest5039) => {
MC[] _mc5046 = _mc;
return InvokeC(e_5035, "setAttribute", ref _mc5046[541], k_5044, GetK(at_5032, k_5044));
}, 1, "", true));
if (Truthy(par_5033)) {
InvokeC(par_5033, "appendChild", ref _mc5037[543], e_5035);
}
return e_5035;
return default;
}, 3, "", true);
if (!(Truthy(GetC(I_5005, "lt", ref _ic5022[2478])))) {
V R_5047 = default;
V gm_5048 = default;
V tint_5049 = default;
V cast_5050 = default;
V part_5051 = default;
V E0_5052 = default;
V tailOL_5053 = default;
V wg0_5054 = default;
V whOL_5055 = default;
V WHISK_5056 = default;
if (!(Truthy(L_5006))) {
return default;
}
InvokeC(Object_keys(GetC(I_5005, "pg", ref _ic5022[2481])), "forEach", ref _mc5024[544], Fn((V _arrowThis5064, int _argc5057, V k_5063, V _a5060, V _a5061, V _a5062, V[] _rest5058) => {
IC[] _ic5065 = _ic;
SetC(GetK(GetC(I_5005, "pg", ref _ic5065[2479]), k_5063), "id", ((V)(JsStrBuf.Begin().S("pg").V(k_5063).V(u_5008).End())), ref _ic5065[2480]);
return default;
}, 1, "", true));
InvokeC(df_5010, "insertAdjacentHTML", ref _mc5024[547], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"lm").V(u_5008).S("\" maskUnits=\"userSpaceOnUse\" x=\"-12\" y=\"-25\" width=\"124\" height=\"128\" style=\"mask-type:alpha\">").V(InvokeC(InvokeC(Object_keys(GetC(I_5005, "pg", ref _ic5022[2482])), "map", ref _mc5024[545], Fn((V _arrowThis5073, int _argc5066, V k_5072, V _a5069, V _a5070, V _a5071, V[] _rest5067) => {
return ((V)(JsStrBuf.Begin().S("<use href=\"#pg").V(k_5072).V(u_5008).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5024[546], ((V)("")))).S("</mask>").S("<linearGradient id=\"la").V(u_5008).S("\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" x2=\"0\"><stop offset=\"0\"/><stop offset=\"1\"/></linearGradient>").S("<radialGradient id=\"lhg").V(u_5008).S("\" r=\"0.42\"><stop offset=\"0\"/><stop offset=\"1\"/></radialGradient>").S("<radialGradient id=\"lc").V(u_5008).S("\"><stop offset=\"0\" stop-opacity=\"1\"/><stop offset=\"0.45\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-opacity=\"0\"/></radialGradient>").End())));
R_5047 = Lit(ref _sh[42], _ln[42], ((V)((-12D))), ((V)((-25D))), ((V)(124D)), ((V)(128D)));
gm_5048 = Call(mkL_5011, V.Undef, ((V)("g")), Lit(ref _sh[43], _ln[43], ((V)(JsStrBuf.Begin().S("url(#lm").V(u_5008).S(")").End())), ((V)(1D))));
SetC(GetC(gm_5048, "style", ref _ic5022[2483]), "mixBlendMode", ((V)("multiply")), ref _ic5022[2484]);
tint_5049 = Call(mkL_5011, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[44], _ln[44], ((V)("#ffffff"))), R_5047), gm_5048);
Call(mkL_5011, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[45], _ln[45], ((V)(JsStrBuf.Begin().S("url(#la").V(u_5008).S(")").End()))), R_5047), gm_5048);
cast_5050 = Call(mkL_5011, V.Undef, ((V)("ellipse")), Lit(ref _sh[46], _ln[46], ((V)(JsStrBuf.Begin().S("url(#lc").V(u_5008).S(")").End())), ((V)(1D))));
InvokeC(GetC(GetC(I_5005, "shadow", ref _ic5022[2486]), "parentNode", ref _ic5022[2487]), "insertBefore", ref _mc5024[548], cast_5050, GetC(I_5005, "shadow", ref _ic5022[2485]));
part_5051 = NewObj(0).V;
InvokeC(LPARTS_82, "forEach", ref _mc5024[560], Fn((V _arrowThis5087, int _argc5074, V _a5076, V _a5077, V _a5078, V _a5079, V[] _rest5075) => {
MC[] _mc5094 = _mc;
IC[] _ic5093 = _ic;
V src_5088 = default;
V g_5089 = default;
V tube_5090 = default;
V P_5091 = default;
V mA_5092 = default;
V k_5082 = default;
V size_5084 = default;
V mode_5086 = default;
{ V _t5080 = ListOf(_a5076);
{ V _t5081 = GetIdx(_t5080, 0D);
k_5082 = _t5081; }
{ V _t5083 = GetIdx(_t5080, 1D);
size_5084 = _t5083; }
{ V _t5085 = GetIdx(_t5080, 2D);
mode_5086 = _t5085; }
}
src_5088 = Call(lightSrc_95, V.Undef, I_5005, k_5082);
if ((!(Truthy(src_5088)) || !(Truthy(GetK(GetC(I_5005, "pg", ref _ic5093[2488]), k_5082))))) {
return default;
}
g_5089 = Call(mkL_5011, V.Undef, ((V)("g")), Lit(ref _sh[47], _ln[47], ((V)("none")), ((V)(1D))));
tube_5090 = (SEqS(mode_5086, "tube") ? V.True : V.False);
if (Truthy(tube_5090)) {
InvokeC(df_5010, "insertAdjacentHTML", ref _mc5094[549], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"ltc").V(k_5082).V(u_5008).S("\" clipPathUnits=\"userSpaceOnUse\"><path clip-rule=\"evenodd\"/></clipPath>").End())));
} else {
InvokeC(df_5010, "insertAdjacentHTML", ref _mc5094[550], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"lsg").V(k_5082).V(u_5008).S("\" r=\"0.78\"><stop offset=\"0.42\"/><stop offset=\"0.72\"/><stop offset=\"0.9\"/><stop offset=\"1\"/></radialGradient>").End())));
}
P_5091 = Lit(ref _sh[51], _ln[51], k_5082, size_5084, src_5088, g_5089, tube_5090, Arr(), Call(rgbOf_89, V.Undef, src_5088), (Truthy(tube_5090) ? V.Null : InvokeC(df_5010, "querySelector", ref _mc5094[551], ((V)(JsStrBuf.Begin().S("#lsg").V(k_5082).V(u_5008).End())))), Call(mkL_5011, V.Undef, ((V)("path")), (Truthy(tube_5090) ? Lit(ref _sh[48], _ln[48], ((V)(JsStrBuf.Begin().S("url(#ltc").V(k_5082).V(u_5008).S(")").End()))) : Lit(ref _sh[49], _ln[49], ((V)(JsStrBuf.Begin().S("url(#lsg").V(k_5082).V(u_5008).S(")").End())))), g_5089), (Truthy(tube_5090) ? V.Null : Call(mkL_5011, V.Undef, ((V)("path")), Lit(ref _sh[50], _ln[50], ((V)(JsStrBuf.Begin().S("url(#lhg").V(u_5008).S(")").End()))), g_5089)), (Truthy(tube_5090) ? InvokeC(df_5010, "querySelector", ref _mc5094[552], ((V)(JsStrBuf.Begin().S("#ltc").V(k_5082).V(u_5008).S(" path").End()))) : V.Null));
InvokeC((GetK(LOCC_83, k_5082) is var _t5111 && Truthy(_t5111) ? _t5111 : Arr()), "forEach", ref _mc5094[556], Fn((V _arrowThis5106, int _argc5095, V _a5097, V _a5098, V _a5099, V _a5100, V[] _rest5096) => {
MC[] _mc5109 = _mc;
IC[] _ic5110 = _ic;
V os_5107 = default;
V id_5108 = default;
V o_5103 = default;
V w_5105 = default;
{ V _t5101 = ListOf(_a5097);
{ V _t5102 = GetIdx(_t5101, 0D);
o_5103 = _t5102; }
{ V _t5104 = GetIdx(_t5101, 1D);
w_5105 = _t5104; }
}
os_5107 = Call(lightSrc_95, V.Undef, I_5005, o_5103);
if (!(Truthy(os_5107))) {
return default;
}
id_5108 = ((V)(JsStrBuf.Begin().S("lo").V(k_5082).V(o_5103).V(u_5008).End()));
InvokeC(df_5010, "insertAdjacentHTML", ref _mc5109[553], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"").V(id_5108).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
PushC(GetC(P_5091, "occ", ref _ic5110[2489]), ref _mc5109[555], Lit(ref _sh[53], _ln[53], o_5103, w_5105, os_5107, InvokeC(df_5010, "querySelector", ref _mc5109[554], ((V)(JsStrBuf.Begin().S("#").V(id_5108).S(" path").End()))), Call(mkL_5011, V.Undef, ((V)("path")), Lit(ref _sh[52], _ln[52], ((V)(JsStrBuf.Begin().S("url(#").V(id_5108).S(")").End()))), g_5089)));
return default;
}, 1, "", true));
mA_5092 = InvokeC(GetK(GetC(I_5005, "pg", ref _ic5093[2490]), k_5082), "getAttribute", ref _mc5094[557], ((V)("mask")));
if (Truthy(mA_5092)) {
InvokeC(g_5089, "setAttribute", ref _mc5094[558], ((V)("mask")), mA_5092);
}
SetK(part_5051, k_5082, P_5091);
InvokeC(GetK(GetC(I_5005, "pg", ref _ic5093[2491]), k_5082), "after", ref _mc5094[559], g_5089);
return default;
}, 1, "", true));
E0_5052 = (GetC(I_5005, "E", ref _ic5022[2492]) is var _t5112 && Truthy(_t5112) ? _t5112 : NewObj(0).V);
tailOL_5053 = V.Null;
if (Truthy(((GetC(E0_5052, "tail", ref _ic5022[2493]) is var _t5113 && !Truthy(_t5113) ? _t5113 : (!(Truthy(GetC(E0_5052, "tailF", ref _ic5022[2494]))) ? V.True : V.False)) is var _t5114 && !Truthy(_t5114) ? _t5114 : (!(Truthy(GetC(part_5051, "tail", ref _ic5022[2495]))) ? V.True : V.False)))) {
V g_5115 = default;
V mp_5116 = default;
V tc_5117 = default;
InvokeC(df_5010, "insertAdjacentHTML", ref _mc5024[561], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"ltm").V(u_5008).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"none\" stroke=\"#fff\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path fill=\"none\" stroke=\"#000\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></mask>").End())));
g_5115 = Call(mkL_5011, V.Undef, ((V)("g")), Lit(ref _sh[54], _ln[54], ((V)("none")), ((V)(1D))));
mp_5116 = InvokeC(df_5010, "querySelectorAll", ref _mc5024[562], ((V)(JsStrBuf.Begin().S("#ltm").V(u_5008).S(" path").End())));
tc_5117 = Arr(((V)(200D)), ((V)(140D)), ((V)(100D)));
try {
tc_5117 = (Call(rgbP_88, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic5022[2498]), V.Undef, GetC(E0_5052, "tail", ref _ic5022[2497])), "stroke", ref _ic5022[2499])) is var _t5118 && Truthy(_t5118) ? _t5118 : tc_5117);
} catch (System.Exception _ex5119) {
V x_5120 = default;
x_5120 = Caught(_ex5119);

}
SetC(part_5051, "tail", Lit(ref _sh[56], _ln[56], ((V)("tail")), ((V)(16D)), GetC(E0_5052, "tail", ref _ic5022[2500]), g_5115, Arr(), (true ? V.True : V.False), tc_5117, Call(mkL_5011, V.Undef, ((V)("path")), Lit(ref _sh[55], _ln[55], ((V)("none")), ((V)("round")), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#ltm").V(u_5008).S(")").End()))), g_5115), GetI(mp_5116, 0), GetI(mp_5116, 1)), ref _ic5022[2501]);
InvokeC(GetC(GetC(I_5005, "pg", ref _ic5022[2502]), "tail", ref _ic5022[2503]), "after", ref _mc5024[563], g_5115);
}
wg0_5054 = ((GetC(E0_5052, "wh", ref _ic5022[2504]) is var _t5121 && !Truthy(_t5121) ? _t5121 : GetI(GetC(E0_5052, "wh", ref _ic5022[2505]), 0)) is var _t5122 && !Truthy(_t5122) ? _t5122 : GetC(GetI(GetC(E0_5052, "wh", ref _ic5022[2506]), 0), "parentNode", ref _ic5022[2507]));
whOL_5055 = V.Null;
WHISK_5056 = (false ? V.True : V.False);
if (Truthy(((WHISK_5056 is var _t5123 && !Truthy(_t5123) ? _t5123 : wg0_5054) is var _t5125 && !Truthy(_t5125) ? _t5125 : (!SEqS((InvokeC(wg0_5054, "getAttribute", ref _mc5024[564], ((V)("stroke"))) is var _t5124 && Truthy(_t5124) ? _t5124 : ((V)("none"))), "none") ? V.True : V.False)))) {
V g_5126 = default;
g_5126 = Call(mkL_5011, V.Undef, ((V)("g")), Lit(ref _sh[57], _ln[57], ((V)("none")), ((V)("round")), ((V)("round")), ((V)("none")), ((V)(1D))));
InvokeC(wg0_5054, "before", ref _mc5024[565], g_5126);
whOL_5055 = Lit(ref _sh[58], _ln[58], g_5126, wg0_5054, InvokeC(wg0_5054, "getAttribute", ref _mc5024[566], ((V)("stroke"))), (((V)(ToNum(InvokeC(wg0_5054, "getAttribute", ref _mc5024[567], ((V)("stroke-width")))))) is var _t5127 && Truthy(_t5127) ? _t5127 : ((V)(0.9))), InvokeC(GetC(E0_5052, "wh", ref _ic5022[2508]), "map", ref _mc5024[568], Fn((V _arrowThis5134, int _argc5128, V _a5130, V _a5131, V _a5132, V _a5133, V[] _rest5129) => {
return Call(mkL_5011, V.Undef, ((V)("path")), NewObj(0).V, g_5126);
}, 0, "", true)));
}
InvokeC(GetC(I_5005, "root", ref _ic5022[2509]), "appendChild", ref _mc5024[569], gm_5048);
SetC(I_5005, "lt", Lit(ref _sh[59], _ln[59], gm_5048, tint_5049, cast_5050, part_5051, tailOL_5053, whOL_5055, InvokeC(df_5010, "querySelector", ref _mc5024[570], ((V)(JsStrBuf.Begin().S("#la").V(u_5008).End()))), InvokeC(df_5010, "querySelector", ref _mc5024[571], ((V)(JsStrBuf.Begin().S("#lhg").V(u_5008).End())))), ref _ic5022[2510]);
}
T_5012 = GetC(I_5005, "lt", ref _ic5022[2511]);
SetC(T_5012, "L", (L_5006 is var _t5135 && Truthy(_t5135) ? _t5135 : V.Null), ref _ic5022[2512]);
InvokeC(InvokeC(Arr(GetC(T_5012, "cast", ref _ic5022[2517])), "concat", ref _mc5024[573], InvokeC(Object_values(GetC(T_5012, "part", ref _ic5022[2516])), "map", ref _mc5024[572], Fn((V _arrowThis5152, int _argc5145, V P_5151, V _a5148, V _a5149, V _a5150, V[] _rest5146) => {
IC[] _ic5153 = _ic;
return GetC(P_5151, "g", ref _ic5153[2515]);
}, 1, "", true))), "forEach", ref _mc5024[574], Fn((V _arrowThis5143, int _argc5136, V e_5142, V _a5139, V _a5140, V _a5141, V[] _rest5137) => {
IC[] _ic5144 = _ic;
SetC(GetC(e_5142, "style", ref _ic5144[2513]), "display", ((V)((Truthy(L_5006) ? "" : "none"))), ref _ic5144[2514]);
return default;
}, 1, "", true));
InvokeC(GetC(I_5005, "shadow", ref _ic5022[2520]), "setAttribute", ref _mc5024[575], ((V)("fill")), (Truthy((L_5006 is var _t5154 && !Truthy(_t5154) ? _t5154 : GetC(L_5006, "castC", ref _ic5022[2519]))) ? GetC(L_5006, "castC", ref _ic5022[2518]) : ((V)("#6a1b9a"))));
if (!(Truthy(L_5006))) {
SetC(GetC(GetC(T_5012, "gm", ref _ic5022[2521]), "style", ref _ic5022[2522]), "display", ((V)("none")), ref _ic5022[2523]);
if (Truthy(GetC(T_5012, "tailOL", ref _ic5022[2524]))) {
SetC(GetC(GetC(T_5012, "tailOL", ref _ic5022[2525]), "style", ref _ic5022[2526]), "display", ((V)("none")), ref _ic5022[2527]);
}
if (Truthy(GetC(T_5012, "whOL", ref _ic5022[2528]))) {
SetC(GetC(GetC(GetC(T_5012, "whOL", ref _ic5022[2529]), "g", ref _ic5022[2530]), "style", ref _ic5022[2531]), "display", ((V)("none")), ref _ic5022[2532]);
InvokeC(GetC(GetC(T_5012, "whOL", ref _ic5022[2535]), "wg", ref _ic5022[2536]), "setAttribute", ref _mc5024[576], ((V)("stroke")), GetC(GetC(T_5012, "whOL", ref _ic5022[2533]), "c0", ref _ic5022[2534]));
}
return default;
}
tintOn_5013 = ((!(!(Truthy((GetC(L_5006, "tint", ref _ic5022[2537]) is var _t5155 && !Truthy(_t5155) ? _t5155 : (!(Truthy(InvokeC(NewRegExp(RX6, "^#f{6}$", "i"), "test", ref _mc5024[577], GetC(L_5006, "tint", ref _ic5022[2538])))) ? V.True : V.False))))) || GtN((GetC(L_5006, "ao", ref _ic5022[2539]) is var _t5156 && Truthy(_t5156) ? _t5156 : ((V)(0D))), 0D)) ? V.True : V.False);
SetC(GetC(GetC(T_5012, "gm", ref _ic5022[2540]), "style", ref _ic5022[2541]), "display", ((V)((Truthy(tintOn_5013) ? "" : "none"))), ref _ic5022[2542]);
st_5014 = Fn((V _arrowThis5165, int _argc5157, V g_5163, V cols_5164, V _a5161, V _a5162, V[] _rest5158) => {
MC[] _mc5177 = _mc;
IC[] _ic5176 = _ic;
return InvokeC(new ArrBuilder().Spread(GetC(g_5163, "children", ref _ic5176[2543])).V, "forEach", ref _mc5177[580], Fn((V _arrowThis5174, int _argc5166, V s_5172, V i_5173, V _a5170, V _a5171, V[] _rest5167) => {
MC[] _mc5175 = _mc;
InvokeC(s_5172, "setAttribute", ref _mc5175[578], ((V)("stop-color")), GetI(GetK(cols_5164, i_5173), 0));
InvokeC(s_5172, "setAttribute", ref _mc5175[579], ((V)("stop-opacity")), GetI(GetK(cols_5164, i_5173), 1));
return default;
}, 2, "", true));
}, 2, "", true);
ac_5015 = ((GetC(L_5006, "aoC", ref _ic5022[2544]) is var _t5178 && Truthy(_t5178) ? _t5178 : GetC(L_5006, "shC", ref _ic5022[2545])) is var _t5179 && Truthy(_t5179) ? _t5179 : ((V)("#5a2a48")));
rc_5016 = (GetC(L_5006, "rimC", ref _ic5022[2546]) is var _t5180 && Truthy(_t5180) ? _t5180 : ((V)("#fff3d2")));
sh_5017 = (GetC(L_5006, "sh", ref _ic5022[2548]).IsNullish ? ((V)(0.4)) : GetC(L_5006, "sh", ref _ic5022[2547]));
mix_5018 = (GetC(L_5006, "shMix", ref _ic5022[2550]).IsNullish ? ((V)(1D)) : GetC(L_5006, "shMix", ref _ic5022[2549]));
Call(st_5014, V.Undef, GetC(T_5012, "ga", ref _ic5022[2551]), Arr(Arr(ac_5015, ((V)(0D))), Arr(ac_5015, (GetC(L_5006, "ao", ref _ic5022[2552]) is var _t5181 && Truthy(_t5181) ? _t5181 : ((V)(0D))))));
InvokeC(GetC(T_5012, "tint", ref _ic5022[2554]), "setAttribute", ref _mc5024[581], ((V)("fill")), (GetC(L_5006, "tint", ref _ic5022[2553]) is var _t5182 && Truthy(_t5182) ? _t5182 : ((V)("#ffffff"))));
Call(st_5014, V.Undef, GetC(T_5012, "ghi", ref _ic5022[2555]), Arr(Arr(rc_5016, (GetC(L_5006, "rim", ref _ic5022[2556]) is var _t5183 && Truthy(_t5183) ? _t5183 : ((V)(0D)))), Arr(rc_5016, ((V)(0D)))));
InvokeC(new ArrBuilder().Spread(GetC(InvokeC(GetC(GetC(T_5012, "cast", ref _ic5022[2558]), "ownerSVGElement", ref _ic5022[2559]), "querySelector", ref _mc5024[583], ((V)(JsStrBuf.Begin().S("#lc").V(u_5008).End()))), "children", ref _ic5022[2560])).V, "forEach", ref _mc5024[584], Fn((V _arrowThis5191, int _argc5184, V s_5190, V _a5187, V _a5188, V _a5189, V[] _rest5185) => {
MC[] _mc5194 = _mc;
IC[] _ic5192 = _ic;
return InvokeC(s_5190, "setAttribute", ref _mc5194[582], ((V)("stop-color")), (GetC(L_5006, "castC", ref _ic5192[2557]) is var _t5193 && Truthy(_t5193) ? _t5193 : ((V)("#2a1a30"))));
}, 1, "", true));
d_5019 = (GetC(L_5006, "dir", ref _ic5022[2561]) is var _t5195 && Truthy(_t5195) ? _t5195 : Arr(((V)(0.7)), ((V)(0.6))));
n_5020 = (((V)(Hypot(ToNum(GetI(d_5019, 0)), ToNum(GetI(d_5019, 1))))) is var _t5196 && Truthy(_t5196) ? _t5196 : ((V)(1D)));
SetC(T_5012, "dx", ((V)((ToNum(GetI(d_5019, 0)) / ToNum(n_5020)))), ref _ic5022[2562]);
SetC(T_5012, "dy", ((V)((ToNum(GetI(d_5019, 1)) / ToNum(n_5020)))), ref _ic5022[2563]);
InvokeC(GetC(T_5012, "ghi", ref _ic5022[2565]), "setAttribute", ref _mc5024[585], ((V)("cx")), ((V)(H423((0.5 - (0.24 * ToNum(GetC(T_5012, "dx", ref _ic5022[2564]))))))));
InvokeC(GetC(T_5012, "ghi", ref _ic5022[2567]), "setAttribute", ref _mc5024[586], ((V)("cy")), ((V)(H423((0.42 - (0.24 * ToNum(GetC(T_5012, "dy", ref _ic5022[2566]))))))));
InvokeC(Object_values(GetC(T_5012, "part", ref _ic5022[2586])), "forEach", ref _mc5024[593], Fn((V _arrowThis5204, int _argc5197, V P_5203, V _a5200, V _a5201, V _a5202, V[] _rest5198) => {
MC[] _mc5207 = _mc;
IC[] _ic5206 = _ic;
V sc_5205 = default;
SetC(P_5203, "sc", (Truthy(GetC(L_5006, "shC", ref _ic5206[2571])) ? Call(mixHex_94, V.Undef, Call(shadeOf_93, V.Undef, GetC(P_5203, "col", ref _ic5206[2568])), GetC(L_5006, "shC", ref _ic5206[2569]), mix_5018) : Call(shadeOf_93, V.Undef, GetC(P_5203, "col", ref _ic5206[2570]))), ref _ic5206[2572]);
sc_5205 = GetC(P_5203, "sc", ref _ic5206[2573]);
if (Truthy(GetC(P_5203, "gs", ref _ic5206[2574]))) {
Call(st_5014, V.Undef, GetC(P_5203, "gs", ref _ic5206[2575]), Arr(Arr(sc_5205, ((V)(0D))), Arr(sc_5205, ((V)((ToNum(sh_5017) * 0.42)))), Arr(sc_5205, ((V)((ToNum(sh_5017) * 0.85)))), Arr(sc_5205, sh_5017)));
InvokeC(GetC(P_5203, "gs", ref _ic5206[2577]), "setAttribute", ref _mc5207[587], ((V)("cx")), ((V)(H423((0.5 - (0.2 * ToNum(GetC(T_5012, "dx", ref _ic5206[2576]))))))));
InvokeC(GetC(P_5203, "gs", ref _ic5206[2579]), "setAttribute", ref _mc5207[588], ((V)("cy")), ((V)(H423((0.5 - (0.2 * ToNum(GetC(T_5012, "dy", ref _ic5206[2578]))))))));
}
if (Truthy(GetC(P_5203, "tube", ref _ic5206[2580]))) {
InvokeC(GetC(P_5203, "sh", ref _ic5206[2581]), "setAttribute", ref _mc5207[589], ((V)("fill")), sc_5205);
InvokeC(GetC(P_5203, "sh", ref _ic5206[2582]), "setAttribute", ref _mc5207[590], ((V)("opacity")), ((V)(H423((ToNum(sh_5017) * 0.8)))));
}
if (Truthy(GetC(P_5203, "st", ref _ic5206[2583]))) {
InvokeC(GetC(P_5203, "sh", ref _ic5206[2584]), "setAttribute", ref _mc5207[591], ((V)("stroke")), sc_5205);
InvokeC(GetC(P_5203, "sh", ref _ic5206[2585]), "setAttribute", ref _mc5207[592], ((V)("opacity")), ((V)(H423((ToNum(sh_5017) * 0.8)))));
}
return default;
}, 1, "", true));
oc_5021 = (GetC(L_5006, "occ", ref _ic5022[2588]).IsNullish ? sh_5017 : GetC(L_5006, "occ", ref _ic5022[2587]));
InvokeC(Object_values(GetC(T_5012, "part", ref _ic5022[2594])), "forEach", ref _mc5024[597], Fn((V _arrowThis5215, int _argc5208, V P_5214, V _a5211, V _a5212, V _a5213, V[] _rest5209) => {
MC[] _mc5227 = _mc;
IC[] _ic5226 = _ic;
return InvokeC(GetC(P_5214, "occ", ref _ic5226[2593]), "forEach", ref _mc5227[596], Fn((V _arrowThis5223, int _argc5216, V O_5222, V _a5219, V _a5220, V _a5221, V[] _rest5217) => {
MC[] _mc5225 = _mc;
IC[] _ic5224 = _ic;
InvokeC(GetC(O_5222, "e", ref _ic5224[2590]), "setAttribute", ref _mc5225[594], ((V)("fill")), GetC(P_5214, "sc", ref _ic5224[2589]));
InvokeC(GetC(O_5222, "e", ref _ic5224[2592]), "setAttribute", ref _mc5225[595], ((V)("opacity")), ((V)(H423(Min(0.9, ((ToNum(oc_5021) * ToNum(GetC(O_5222, "w", ref _ic5224[2591]))) * 1.3))))));
return default;
}, 1, "", true));
}, 1, "", true));
SetC(T_5012, "lw", (GetC(L_5006, "line", ref _ic5022[2595]) is var _t5228 && Truthy(_t5228) ? _t5228 : ((V)(0D))), ref _ic5022[2596]);
SetC(T_5012, "dirty", ((V)(1D)), ref _ic5022[2597]);
if (Truthy(GetC(T_5012, "whOL", ref _ic5022[2598]))) {
V W_5229 = default;
W_5229 = GetC(T_5012, "whOL", ref _ic5022[2599]);
SetC(GetC(GetC(W_5229, "g", ref _ic5022[2601]), "style", ref _ic5022[2602]), "display", ((V)((Truthy(GetC(T_5012, "lw", ref _ic5022[2600])) ? "" : "none"))), ref _ic5022[2603]);
InvokeC(GetC(W_5229, "wg", ref _ic5022[2607]), "setAttribute", ref _mc5024[598], ((V)("stroke")), (Truthy(GetC(T_5012, "lw", ref _ic5022[2606])) ? Call(mixHex_94, V.Undef, GetC(W_5229, "c0", ref _ic5022[2604]), ((V)("#ffffff")), ((V)(0.5))) : GetC(W_5229, "c0", ref _ic5022[2605])));
InvokeC(GetC(W_5229, "g", ref _ic5022[2613]), "setAttribute", ref _mc5024[599], ((V)("stroke")), (GetC(L_5006, "lineC", ref _ic5022[2608]) is var _t5232 && Truthy(_t5232) ? _t5232 : Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, ((GetC(I_5005, "E", ref _ic5022[2609]) is var _t5230 && !Truthy(_t5230) ? _t5230 : GetC(GetC(I_5005, "E", ref _ic5022[2610]), "skull", ref _ic5022[2611])) is var _t5231 && Truthy(_t5231) ? _t5231 : GetC(I_5005, "root", ref _ic5022[2612]))))));
InvokeC(GetC(W_5229, "g", ref _ic5022[2616]), "setAttribute", ref _mc5024[600], ((V)("stroke-width")), ((V)(H423(ToNum(Add(GetC(W_5229, "w0", ref _ic5022[2614]), ((V)((2D * Min(0.32, (ToNum(GetC(T_5012, "lw", ref _ic5022[2615])) * 0.3)))))))))));
InvokeC(GetC(W_5229, "ps", ref _ic5022[2619]), "forEach", ref _mc5024[601], Fn((V _arrowThis5240, int _argc5233, V q_5239, V _a5236, V _a5237, V _a5238, V[] _rest5234) => {
IC[] _ic5241 = _ic;
SetC(q_5239, "_d", V.Null, ref _ic5241[2617]);
SetC(q_5239, "_o", V.Null, ref _ic5241[2618]);
return default;
}, 1, "", true));
}
return default;
}, 2, "setLight", false);
litTick_105 = Fn((V _self5242, int _argc5243, V I_5249, V P_5250, V G_5251, V sq_5252, V[] _rest5244) => {
MC[] _mc5329 = _mc;
IC[] _ic5262 = _ic;
V T_5254 = default;
V L_5255 = default;
V S_5256 = default;
V cx_5257 = default;
V dx_5258 = default;
V dy_5259 = default;
double len_5260 = 0;
double off_5261 = 0;
V gl_5253 = default;
if (_self5242.IsNullish) _self5242 = GlobalV;
gl_5253 = (_argc5243 > 4 ? _rest5244[0] : V.Undef);
T_5254 = GetC(I_5249, "lt", ref _ic5262[2620]);
L_5255 = (T_5254 is var _t5263 && !Truthy(_t5263) ? _t5263 : GetC(T_5254, "L", ref _ic5262[2621]));
if (!(Truthy(L_5255))) {
return default;
}
S_5256 = Fn((V _arrowThis5273, int _argc5264, V e_5270, V a_5271, V v_5272, V _a5269, V[] _rest5265) => {
MC[] _mc5274 = _mc;
return InvokeC(e_5270, "setAttribute", ref _mc5274[602], a_5271, ((V)(H423(ToNum(v_5272)))));
}, 3, "", true);
cx_5257 = Add(Add(((V)(50D)), GetC(P_5250, "x", ref _ic5262[2622])), ((V)((ToNum(GetC(P_5250, "lean", ref _ic5262[2623])) * 0.1))));
dx_5258 = GetC(T_5254, "dx", ref _ic5262[2624]);
dy_5259 = GetC(T_5254, "dy", ref _ic5262[2625]);
if (!SEqS(GetC(GetC(GetC(T_5254, "gm", ref _ic5262[2626]), "style", ref _ic5262[2627]), "display", ref _ic5262[2628]), "none")) {
Call(S_5256, V.Undef, GetC(T_5254, "ga", ref _ic5262[2629]), ((V)("y1")), ((V)(((ToNum(G_5251) - 19D) - (ToNum(gl_5253) * 0.6)))));
Call(S_5256, V.Undef, GetC(T_5254, "ga", ref _ic5262[2630]), ((V)("y2")), ((V)((ToNum(Add(G_5251, ((V)(1D)))) - (ToNum(gl_5253) * 0.6)))));
}
InvokeC(Object_values(GetC(T_5254, "part", ref _ic5262[2731])), "forEach", ref _mc5329[630], Fn((V _arrowThis5282, int _argc5275, V Q_5281, V _a5278, V _a5279, V _a5280, V[] _rest5276) => {
MC[] _mc5291 = _mc;
IC[] _ic5290 = _ic;
V dd_5283 = default;
V vis_5284 = default;
V O_5285 = default;
V po_5286 = default;
V so_5287 = default;
double op_5288 = 0;
V fr_5289 = default;
dd_5283 = (InvokeC(GetC(Q_5281, "src", ref _ic5290[2631]), "getAttribute", ref _mc5291[603], ((V)("d"))) is var _t5292 && Truthy(_t5292) ? _t5292 : ((V)("")));
vis_5284 = ((dd_5283 is var _t5293 && !Truthy(_t5293) ? _t5293 : (!SEqS(GetC(GetC(GetC(Q_5281, "src", ref _ic5290[2632]), "style", ref _ic5290[2633]), "display", ref _ic5290[2634]), "none") ? V.True : V.False)) is var _t5294 && !Truthy(_t5294) ? _t5294 : (!SEqS(InvokeC(GetC(Q_5281, "src", ref _ic5290[2635]), "getAttribute", ref _mc5291[604], ((V)("opacity"))), "0") ? V.True : V.False));
O_5285 = (Truthy((GetC(Q_5281, "st", ref _ic5290[2637]) is var _t5295 && !Truthy(_t5295) ? _t5295 : GetC(T_5254, "lw", ref _ic5290[2638]))) ? GetC(T_5254, "tailOL", ref _ic5290[2636]) : V.Null);
if (!(Truthy(vis_5284))) {
if (!SEqS(GetC(GetC(GetC(Q_5281, "g", ref _ic5290[2639]), "style", ref _ic5290[2640]), "display", ref _ic5290[2641]), "none")) {
SetC(GetC(GetC(Q_5281, "g", ref _ic5290[2642]), "style", ref _ic5290[2643]), "display", ((V)("none")), ref _ic5290[2644]);
}
if (Truthy(O_5285)) {
SetC(GetC(O_5285, "style", ref _ic5290[2645]), "display", ((V)("none")), ref _ic5290[2646]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(Q_5281, "g", ref _ic5290[2647]), "style", ref _ic5290[2648]), "display", ref _ic5290[2649]), "none")) {
SetC(GetC(GetC(Q_5281, "g", ref _ic5290[2650]), "style", ref _ic5290[2651]), "display", ((V)("")), ref _ic5290[2652]);
}
if (!SEq(GetC(GetC(Q_5281, "g", ref _ic5290[2653]), "previousSibling", ref _ic5290[2654]), GetK(GetC(I_5249, "pg", ref _ic5290[2655]), GetC(Q_5281, "k", ref _ic5290[2656])))) {
InvokeC(GetK(GetC(I_5249, "pg", ref _ic5290[2658]), GetC(Q_5281, "k", ref _ic5290[2659])), "after", ref _mc5291[605], GetC(Q_5281, "g", ref _ic5290[2657]));
}
po_5286 = InvokeC(GetK(GetC(I_5249, "pg", ref _ic5290[2660]), GetC(Q_5281, "k", ref _ic5290[2661])), "getAttribute", ref _mc5291[606], ((V)("opacity")));
so_5287 = InvokeC(GetC(Q_5281, "src", ref _ic5290[2662]), "getAttribute", ref _mc5291[607], ((V)("opacity")));
op_5288 = ((po_5286.IsNullish ? 1D : ToNum(po_5286)) * (so_5287.IsNullish ? 1D : ToNum(so_5287)));
InvokeC(GetC(Q_5281, "g", ref _ic5290[2663]), "setAttribute", ref _mc5291[608], ((V)("opacity")), ((V)(H423(op_5288))));
if (Truthy(GetC(Q_5281, "st", ref _ic5290[2664]))) {
V tw_5296 = default;
V key_5297 = default;
double sw_5298 = 0;
double w_5299 = 0;
if (Truthy(O_5285)) {
if (SEqS(GetC(GetC(O_5285, "style", ref _ic5290[2665]), "display", ref _ic5290[2666]), "none")) {
SetC(GetC(O_5285, "style", ref _ic5290[2667]), "display", ((V)("")), ref _ic5290[2668]);
}
if (!SEq(GetC(O_5285, "nextSibling", ref _ic5290[2669]), GetC(GetC(I_5249, "pg", ref _ic5290[2670]), "tail", ref _ic5290[2671]))) {
InvokeC(GetC(GetC(I_5249, "pg", ref _ic5290[2672]), "tail", ref _ic5290[2673]), "before", ref _mc5291[609], O_5285);
}
InvokeC(O_5285, "setAttribute", ref _mc5291[610], ((V)("opacity")), ((V)(H423(op_5288))));
}
tw_5296 = (((V)(ToNum(InvokeC(GetC(Q_5281, "src", ref _ic5290[2674]), "getAttribute", ref _mc5291[611], ((V)("stroke-width")))))) is var _t5300 && Truthy(_t5300) ? _t5300 : ((V)(7D)));
key_5297 = Add(Add(dd_5283, tw_5296), GetC(T_5254, "lw", ref _ic5290[2675]));
if ((SEq(GetC(Q_5281, "d", ref _ic5290[2676]), key_5297) && !(Truthy(GetC(T_5254, "dirty", ref _ic5290[2677]))))) {
return default;
}
SetC(Q_5281, "d", key_5297, ref _ic5290[2678]);
sw_5298 = H423(ToNum(tw_5296));
w_5299 = (ToNum(tw_5296) * 0.36);
InvokeC(Arr(GetC(Q_5281, "sh", ref _ic5290[2679]), GetC(Q_5281, "mw", ref _ic5290[2680]), GetC(Q_5281, "mb", ref _ic5290[2681])), "forEach", ref _mc5291[614], Fn((V _arrowThis5308, int _argc5301, V e_5307, V _a5304, V _a5305, V _a5306, V[] _rest5302) => {
MC[] _mc5309 = _mc;
InvokeC(e_5307, "setAttribute", ref _mc5309[612], ((V)("d")), dd_5283);
InvokeC(e_5307, "setAttribute", ref _mc5309[613], ((V)("stroke-width")), ((V)(sw_5298)));
return default;
}, 1, "", true));
InvokeC(GetC(Q_5281, "mb", ref _ic5290[2682]), "setAttribute", ref _mc5291[615], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(((-ToNum(dx_5258)) * w_5299))).S(" ").N(H423(((-ToNum(dy_5259)) * w_5299))).S(")").End())));
if (Truthy(O_5285)) {
InvokeC(O_5285, "setAttribute", ref _mc5291[617], ((V)("d")), (InvokeC(GetC(Q_5281, "src", ref _ic5290[2683]), "getAttribute", ref _mc5291[616], ((V)("data-old"))) is var _t5310 && Truthy(_t5310) ? _t5310 : dd_5283));
InvokeC(O_5285, "setAttribute", ref _mc5291[618], ((V)("stroke-width")), ((V)(H423(ToNum(Add(tw_5296, ((V)((2D * ToNum(GetC(T_5254, "lw", ref _ic5290[2684])))))))))));
}
return default;
}
if (Truthy(((!SEq(GetC(Q_5281, "d", ref _ic5290[2685]), dd_5283) ? V.True : V.False) is var _t5311 && Truthy(_t5311) ? _t5311 : GetC(T_5254, "dirty", ref _ic5290[2686])))) {
SetC(Q_5281, "d", dd_5283, ref _ic5290[2687]);
InvokeC(GetC(Q_5281, "sh", ref _ic5290[2688]), "setAttribute", ref _mc5291[619], ((V)("d")), dd_5283);
if (Truthy(GetC(Q_5281, "hi", ref _ic5290[2689]))) {
InvokeC(GetC(Q_5281, "hi", ref _ic5290[2690]), "setAttribute", ref _mc5291[620], ((V)("d")), dd_5283);
}
if (Truthy(GetC(Q_5281, "tc", ref _ic5290[2691]))) {
double w_5312 = 0;
w_5312 = (ToNum(GetC(Q_5281, "size", ref _ic5290[2692])) * 0.22);
InvokeC(GetC(Q_5281, "tc", ref _ic5290[2693]), "setAttribute", ref _mc5291[621], ((V)("d")), Add(LRECT_84, dd_5283));
InvokeC(GetC(Q_5281, "tc", ref _ic5290[2694]), "setAttribute", ref _mc5291[622], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(((-ToNum(dx_5258)) * w_5312))).S(" ").N(H423(((-ToNum(dy_5259)) * w_5312))).S(")").End())));
}
}
fr_5289 = ((SEqS(GetI(GetC(Q_5281, "k", ref _ic5290[2695]), 0), "f") && !(!(NumTruthy(((double)(ToInt32(ToNum(InvokeC(GetC(GetC(I_5249, "pg", ref _ic5290[2698]), "body", ref _ic5290[2699]), "compareDocumentPosition", ref _mc5291[623], GetK(GetC(I_5249, "pg", ref _ic5290[2696]), GetC(Q_5281, "k", ref _ic5290[2697]))))) & ToInt32(4D))))))) ? V.True : V.False);
InvokeC(GetC(Q_5281, "occ", ref _ic5290[2730]), "forEach", ref _mc5291[629], Fn((V _arrowThis5320, int _argc5313, V O_5319, V _a5316, V _a5317, V _a5318, V[] _rest5314) => {
MC[] _mc5327 = _mc;
IC[] _ic5323 = _ic;
V od_5321 = default;
double k_5322 = 0;
if (SEqS(GetC(O_5319, "o", ref _ic5323[2700]), "body")) {
V dp_5324 = default;
dp_5324 = ((V)((Truthy(fr_5289) ? "none" : "")));
if (!SEq(GetC(GetC(GetC(O_5319, "e", ref _ic5323[2701]), "style", ref _ic5323[2702]), "display", ref _ic5323[2703]), dp_5324)) {
SetC(GetC(GetC(O_5319, "e", ref _ic5323[2704]), "style", ref _ic5323[2705]), "display", dp_5324, ref _ic5323[2706]);
}
} else {
if (Truthy(((SEqS(GetI(GetC(O_5319, "o", ref _ic5323[2707]), 0), "a") ? V.True : V.False) is var _t5325 && !Truthy(_t5325) ? _t5325 : GetK(GetC(I_5249, "pg", ref _ic5323[2708]), GetC(O_5319, "o", ref _ic5323[2709]))))) {
V dp_5326 = default;
dp_5326 = ((V)((NumTruthy(((double)(ToInt32(ToNum(InvokeC(GetK(GetC(I_5249, "pg", ref _ic5323[2712]), GetC(Q_5281, "k", ref _ic5323[2713])), "compareDocumentPosition", ref _mc5327[624], GetK(GetC(I_5249, "pg", ref _ic5323[2710]), GetC(O_5319, "o", ref _ic5323[2711]))))) & ToInt32(4D)))) ? "" : "none")));
if (!SEq(GetC(GetC(GetC(O_5319, "e", ref _ic5323[2714]), "style", ref _ic5323[2715]), "display", ref _ic5323[2716]), dp_5326)) {
SetC(GetC(GetC(O_5319, "e", ref _ic5323[2717]), "style", ref _ic5323[2718]), "display", dp_5326, ref _ic5323[2719]);
}
}
}
od_5321 = (InvokeC(GetC(O_5319, "src", ref _ic5323[2720]), "getAttribute", ref _mc5327[625], ((V)("d"))) is var _t5328 && Truthy(_t5328) ? _t5328 : ((V)("")));
if (((SEq(GetC(O_5319, "d", ref _ic5323[2721]), od_5321) && SEq(GetC(O_5319, "dd", ref _ic5323[2722]), dd_5283)) && !(Truthy(GetC(T_5254, "dirty", ref _ic5323[2723]))))) {
return default;
}
SetC(O_5319, "d", od_5321, ref _ic5323[2724]);
SetC(O_5319, "dd", dd_5283, ref _ic5323[2725]);
InvokeC(GetC(O_5319, "e", ref _ic5323[2726]), "setAttribute", ref _mc5327[626], ((V)("d")), dd_5283);
InvokeC(GetC(O_5319, "c", ref _ic5323[2727]), "setAttribute", ref _mc5327[627], ((V)("d")), od_5321);
k_5322 = (SEqS(GetC(O_5319, "o", ref _ic5323[2728]), "body") ? 1.6 : 1D);
InvokeC(GetC(O_5319, "c", ref _ic5323[2729]), "setAttribute", ref _mc5327[628], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(((ToNum(dx_5258) * 2.2) * k_5322))).S(" ").N(H423(((2.6 + (Max(0D, ToNum(dy_5259)) * 1.8)) * k_5322))).S(")").End())));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
SetC(T_5254, "dirty", ((V)(0D)), ref _ic5262[2732]);
if (Truthy((GetC(T_5254, "whOL", ref _ic5262[2733]) is var _t5330 && !Truthy(_t5330) ? _t5330 : GetC(T_5254, "lw", ref _ic5262[2734])))) {
InvokeC(GetC(GetC(I_5249, "E", ref _ic5262[2741]), "wh", ref _ic5262[2742]), "forEach", ref _mc5329[635], Fn((V _arrowThis5339, int _argc5331, V w_5337, V i_5338, V _a5335, V _a5336, V[] _rest5332) => {
MC[] _mc5344 = _mc;
IC[] _ic5343 = _ic;
V q_5340 = default;
V d_5341 = default;
V o_5342 = default;
q_5340 = GetK(GetC(GetC(T_5254, "whOL", ref _ic5343[2735]), "ps", ref _ic5343[2736]), i_5338);
if (!(Truthy(q_5340))) {
return default;
}
d_5341 = (InvokeC(w_5337, "getAttribute", ref _mc5344[631], ((V)("d"))) is var _t5345 && Truthy(_t5345) ? _t5345 : ((V)("")));
o_5342 = InvokeC(w_5337, "getAttribute", ref _mc5344[632], ((V)("opacity")));
if (!SEq(GetC(q_5340, "_d", ref _ic5343[2737]), d_5341)) {
SetC(q_5340, "_d", d_5341, ref _ic5343[2738]);
InvokeC(q_5340, "setAttribute", ref _mc5344[633], ((V)("d")), d_5341);
}
if (!SEq(GetC(q_5340, "_o", ref _ic5343[2739]), o_5342)) {
SetC(q_5340, "_o", o_5342, ref _ic5343[2740]);
if (!o_5342.IsNullish) {
InvokeC(q_5340, "setAttribute", ref _mc5344[634], ((V)("opacity")), ((V)(H423(Min(1D, (ToNum(o_5342) / 0.8))))));
}
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(I_5249, "faceW", ref _ic5262[2743]))) {
InvokeC((GetC(GetC(I_5249, "E", ref _ic5262[2756]), "eyes", ref _ic5262[2757]) is var _t5362 && Truthy(_t5362) ? _t5362 : Arr()), "forEach", ref _mc5329[642], Fn((V _arrowThis5353, int _argc5346, V o_5352, V _a5349, V _a5350, V _a5351, V[] _rest5347) => {
MC[] _mc5359 = _mc;
IC[] _ic5358 = _ic;
V ed_5354 = default;
V sw_5355 = default;
double w_5356 = 0;
V op_5357 = default;
if (!(Truthy(GetC(o_5352, "ring", ref _ic5358[2744])))) {
return default;
}
ed_5354 = (InvokeC(GetC(o_5352, "e", ref _ic5358[2745]), "getAttribute", ref _mc5359[636], ((V)("d"))) is var _t5360 && Truthy(_t5360) ? _t5360 : ((V)("")));
sw_5355 = (((V)(ToNum(InvokeC(GetC(o_5352, "e", ref _ic5358[2746]), "getAttribute", ref _mc5359[637], ((V)("stroke-width")))))) is var _t5361 && Truthy(_t5361) ? _t5361 : ((V)(0D)));
w_5356 = H423(ToNum(Add(sw_5355, ((V)((ToNum(GetC(I_5249, "faceW", ref _ic5358[2747])) * 1.7))))));
op_5357 = InvokeC(GetC(o_5352, "e", ref _ic5358[2748]), "getAttribute", ref _mc5359[638], ((V)("opacity")));
if (!SEq(GetC(o_5352, "ringD", ref _ic5358[2749]), ed_5354)) {
SetC(o_5352, "ringD", ed_5354, ref _ic5358[2750]);
InvokeC(GetC(o_5352, "ring", ref _ic5358[2751]), "setAttribute", ref _mc5359[639], ((V)("d")), ed_5354);
}
if (!SEqN(GetC(o_5352, "ringW", ref _ic5358[2752]), w_5356)) {
SetC(o_5352, "ringW", ((V)(w_5356)), ref _ic5358[2753]);
InvokeC(GetC(o_5352, "ring", ref _ic5358[2754]), "setAttribute", ref _mc5359[640], ((V)("stroke-width")), ((V)(w_5356)));
}
if (!op_5357.IsNullish) {
InvokeC(GetC(o_5352, "ring", ref _ic5358[2755]), "setAttribute", ref _mc5359[641], ((V)("opacity")), op_5357);
}
return default;
}, 1, "", true));
}
len_5260 = (ToNum((GetC(L_5255, "castLen", ref _ic5262[2758]) is var _t5363 && Truthy(_t5363) ? _t5363 : ((V)(16D)))) * (1D - Min(1D, (ToNum(gl_5253) / 60D))));
off_5261 = ((ToNum(dx_5258) * len_5260) * 0.55);
Call(S_5256, V.Undef, GetC(T_5254, "cast", ref _ic5262[2759]), ((V)("cx")), Add(cx_5257, ((V)(off_5261))));
Call(S_5256, V.Undef, GetC(T_5254, "cast", ref _ic5262[2760]), ((V)("cy")), Add(Add(G_5251, ((V)(0.8))), ((V)((System.Math.Abs(ToNum(dy_5259)) * 0.6)))));
Call(S_5256, V.Undef, GetC(T_5254, "cast", ref _ic5262[2761]), ((V)("rx")), ((V)(((27D * (1D + (ToNum(sq_5252) * 0.45))) + (System.Math.Abs(off_5261) * 0.8)))));
Call(S_5256, V.Undef, GetC(T_5254, "cast", ref _ic5262[2762]), ((V)("ry")), ((V)((6.2 * (1D - (ToNum(gl_5253) / 90D))))));
InvokeC(GetC(T_5254, "cast", ref _ic5262[2764]), "setAttribute", ref _mc5329[643], ((V)("opacity")), ((V)(H423((ToNum((GetC(L_5255, "cast", ref _ic5262[2763]) is var _t5364 && Truthy(_t5364) ? _t5364 : ((V)(0D)))) * Max(0D, (1D - (ToNum(gl_5253) / 45D))))))));
return default;
}, 5, "litTick", false);
mount_106 = Fn((V _self5365, int _argc5366, V host_5372, V key_5373, V opts_5374, V _a5371, V[] _rest5367) => {
MC[] _mc5389 = _mc;
IC[] _ic5384 = _ic;
V ak0_5375 = default;
V D_5376 = default;
V u_5377 = default;
V now_5378 = default;
V I_5379 = default;
V wrap_5380 = default;
V svg_5381 = default;
V loc_5382 = default;
V up_5383 = default;
if (_self5365.IsNullish) _self5365 = GlobalV;
ak0_5375 = key_5373;
key_5373 = ((GetC(GV("window", ref _ic5384[2765]), "SQ_ALIAS", ref _ic5384[2766]) is var _t5385 && !Truthy(_t5385) ? _t5385 : GetK(GetC(GV("window", ref _ic5384[2767]), "SQ_ALIAS", ref _ic5384[2768]), key_5373)) is var _t5386 && Truthy(_t5386) ? _t5386 : key_5373);
opts_5374 = (opts_5374 is var _t5387 && Truthy(_t5387) ? _t5387 : NewObj(0).V);
D_5376 = (GetK(DEFS_42, key_5373) is var _t5388 && Truthy(_t5388) ? _t5388 : GetC(DEFS_42, "mittens", ref _ic5384[2769]));
u_5377 = ((V)(JsStrBuf.Begin().S("rv").N(++UID_79).End()));
now_5378 = InvokeC(GV("performance", ref _ic5384[2770]), "now", ref _mc5389[644]);
I_5379 = NewObj(33).Put("D", D_5376).Put("lookM", (!GetC(opts_5374, "look", ref _ic5384[2772]).IsNullish ? ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(GetC(opts_5374, "look", ref _ic5384[2771]))) | ToInt32(0D))))))) : V.Null)).Put("onState", GetC(opts_5374, "onState", ref _ic5384[2773])).Put("cur", Lit(ref _sh[60], _ln[60], ((V)("idle")), now_5378)).Put("prev", V.Null).Put("shots", Arr()).Put("press", (false ? V.True : V.False)).Put("spinOff", ((V)(0D))).Put("ptr", V.Null).Put("gl", Arr(((V)(0D)), ((V)(0D)))).Put("glAt", Add(now_5378, ((V)(1200D)))).Put("blinkT", ((V)((-1000000000D)))).Put("blinkAt", Add(now_5378, ((V)(1500D)))).Put("dbl", (false ? V.True : V.False)).Put("hs", ((V)(0D))).Put("lastSpin", V.Null).Put("queue", Arr()).Put("ctr", NewObj(0).V).Put("ctT", NewObj(0).V).Put("emL", NewObj(0).V).Put("parts", Arr()).Put("fidgets", (!SEq(GetC(opts_5374, "fidgets", ref _ic5384[2774]), (false ? V.True : V.False)) ? V.True : V.False)).Put("ak", ak0_5375).Put("flw", New(Fol_25, ((V)(1D)), ((V)(8D)))).Put("fex", New(Fol_25, ((V)(0D)), ((V)(22D)))).Put("fey", New(Fol_25, ((V)(0D)), ((V)(22D)))).Put("fhx", New(Fol_25, ((V)(0D)), ((V)(6.5)))).Put("fhy", New(Fol_25, ((V)(0D)), ((V)(6.5)))).Put("fp", New(Fol_25, ((V)(0D)), ((V)(14D)))).Put("fs", New(Fol_25, ((V)(0D)), ((V)(18D)), ((V)(0.55)))).Put("fx", New(Fol_25, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fl", New(Fol_25, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fsp", New(Fol_25, ((V)(0D)), ((V)(7D)), ((V)(0.7)))).V;
wrap_5380 = InvokeC(GV("document", ref _ic5384[2775]), "createElement", ref _mc5389[645], ((V)("div")));
SetC(GetC(wrap_5380, "style", ref _ic5384[2776]), "cssText", ((V)("position:relative;width:100%;height:100%;touch-action:none;cursor:pointer;user-select:none;-webkit-user-select:none;will-change:opacity;")), ref _ic5384[2777]);
SetC(host_5372, "innerHTML", ((V)("")), ref _ic5384[2778]);
InvokeC(host_5372, "appendChild", ref _mc5389[646], wrap_5380);
svg_5381 = Call(mk_40, V.Undef, ((V)("svg")), Lit(ref _sh[61], _ln[61], ((V)("0 0 100 100")), ((V)("100%")), ((V)("100%"))));
SetC(GetC(svg_5381, "style", ref _ic5384[2779]), "cssText", ((V)("position:absolute;inset:0;overflow:visible;pointer-events:none;")), ref _ic5384[2780]);
InvokeC(wrap_5380, "appendChild", ref _mc5389[647], svg_5381);
if (Truthy(((!(Truthy(GetK(DEFS_42, key_5373))) ? V.True : V.False) is var _t5390 && !Truthy(_t5390) ? _t5390 : GetC(GV("window", ref _ic5384[2781]), "RiveGeneric", ref _ic5384[2782])))) {
SetC(I_5379, "generic", (true ? V.True : V.False), ref _ic5384[2783]);
SetC(I_5379, "key", key_5373, ref _ic5384[2784]);
SetC(I_5379, "u", u_5377, ref _ic5384[2785]);
InvokeC(GetC(GV("window", ref _ic5384[2786]), "RiveGeneric", ref _ic5384[2787]), "build", ref _mc5389[648], I_5379, svg_5381, key_5373, Lit(ref _sh[62], _ln[62], mk_40, ellS_27, ellS1_29, ellAx1_38, toD_32, parsePath_26, ellAx_37, smoothD_33, SM_16, clamp_13, lerp_15, r2_14, ((V)(D2R_11)), ((V)(TAU_12)), Fol_25, earSec_39, flat_34, hull_35, closedD_36));
} else {
V g_5391 = default;
V FUR_5392 = default;
V CF_5393 = default;
V pg_5394 = default;
V E_5395 = default;
V face_5396 = default;
V wg_5397 = default;
V t0_5398 = default;
V t1_5399 = default;
V t2_5400 = default;
V t3_5401 = default;
V cub_5402 = default;
SetC(I_5379, "key", key_5373, ref _ic5384[2788]);
g_5391 = GetC(GetC(D_5376, "c", ref _ic5384[2789]), "g", ref _ic5384[2790]);
SetC(Call(mk_40, V.Undef, ((V)("defs")), NewObj(0).V, svg_5381), "innerHTML", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"g").V(u_5377).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(g_5391, 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(g_5391, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(g_5391, 2)).S("\"/></radialGradient>").S((Truthy(GetC(GetC(D_5376, "c", ref _ic5384[2797]), "ge", ref _ic5384[2798])) ? JsStrBuf.Begin().S("<radialGradient id=\"ge").V(u_5377).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(GetC(GetC(D_5376, "c", ref _ic5384[2791]), "ge", ref _ic5384[2792]), 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(GetC(GetC(D_5376, "c", ref _ic5384[2793]), "ge", ref _ic5384[2794]), 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(GetC(GetC(D_5376, "c", ref _ic5384[2795]), "ge", ref _ic5384[2796]), 2)).S("\"/></radialGradient>").End() : "")).S("<radialGradient id=\"ey").V(u_5377).S("\" cx=\"35%\" cy=\"30%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#6b5470\"/><stop offset=\"1\" stop-color=\"#2a1a30\"/></radialGradient>").S("<filter id=\"ft").V(u_5377).S("\" x=\"-15%\" y=\"-15%\" width=\"130%\" height=\"130%\">").V(Call(fabricFx_9, V.Undef)).S("<feComposite in2=\"SourceGraphic\" operator=\"in\"/><feBlend in=\"SourceGraphic\" mode=\"multiply\"/></filter>").S("<clipPath id=\"fc").V(u_5377).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5389[649], Fn((V _arrowThis5410, int _argc5403, V i_5409, V _a5406, V _a5407, V _a5408, V[] _rest5404) => {
return ((V)(JsStrBuf.Begin().S("<clipPath id=\"fk").V(i_5409).V(u_5377).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ek").V(i_5409).V(u_5377).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End()));
}, 1, "", true)), "join", ref _mc5389[650], ((V)("")))).S("<clipPath id=\"ec0").V(u_5377).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ec1").V(u_5377).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())), ref _ic5384[2799]);
if (Truthy(((SEqS(key_5373, "mittens") ? V.True : V.False) is var _t5411 && !Truthy(_t5411) ? _t5411 : GetC(D_5376, "arms", ref _ic5384[2800])))) {
SetC(I_5379, "hkx", ((V)((System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_5376, "arms", ref _ic5384[2801]), 0), "e", ref _ic5384[2802]), 0)))) / 18D))), ref _ic5384[2803]);
}
if (Truthy((((((!SEqS(key_5373, "mittens") && !(Truthy(GetC(D_5376, "mittensFrame", ref _ic5384[2804])))) ? V.True : V.False) is var _t5412 && !Truthy(_t5412) ? _t5412 : GetC(D_5376, "mouth", ref _ic5384[2805])) is var _t5413 && !Truthy(_t5413) ? _t5413 : GetC(D_5376, "eyes", ref _ic5384[2806])) is var _t5414 && !Truthy(_t5414) ? _t5414 : GetC(D_5376, "arms", ref _ic5384[2807])))) {
double pawY_5415 = 0;
V pawX_5416 = default;
V MY_5417 = default;
V CY_5418 = default;
V pl_5419 = default;
double kx_5420 = 0;
double mxk_5421 = 0;
pawY_5415 = (ToNum(Add(GetI(GetC(GetI(GetC(D_5376, "arms", ref _ic5384[2808]), 0), "e", ref _ic5384[2809]), 1), GetI(GetC(GetI(GetC(D_5376, "arms", ref _ic5384[2810]), 1), "e", ref _ic5384[2811]), 1))) / 2D);
pawX_5416 = GetI(GetC(GetI(GetC(D_5376, "arms", ref _ic5384[2812]), 0), "e", ref _ic5384[2813]), 0);
MY_5417 = Arr(((V)(17D)), ((V)(47D)), ((V)(58D)), ((V)(76D)), ((V)(95.5)));
CY_5418 = InvokeC(Arr(GetC(D_5376, "top", ref _ic5384[2814]), GetI(GetI(GetC(D_5376, "eyes", ref _ic5384[2815]), 0), 1), GetI(GetC(D_5376, "mouth", ref _ic5384[2816]), 1), ((V)(pawY_5415)), GetC(D_5376, "G", ref _ic5384[2817])), "map", ref _mc5389[651], Fn((V _arrowThis5431, int _argc5422, V v_5428, V i_5429, V a2_5430, V _a5427, V[] _rest5423) => {
return (Truthy((i_5429 is var _t5432 && !Truthy(_t5432) ? _t5432 : (Le(v_5428, GetIdx(a2_5430, (ToNum(i_5429) - 1D))) ? V.True : V.False))) ? Add(GetIdx(a2_5430, (ToNum(i_5429) - 1D)), ((V)(1D))) : v_5428);
}, 3, "", true));
pl_5419 = Fn((V _arrowThis5442, int _argc5433, V A_5439, V B_5440, V v_5441, V _a5438, V[] _rest5434) => {
{
double i_5443 = 0;
i_5443 = 1D;
while (true) {
if (!(Lt(((V)(i_5443)), GetLen(A_5439)))) break;
if ((Le(v_5441, GetIdx(A_5439, i_5443)) || (i_5443 == (ToNum(GetLen(A_5439)) - 1D)))) {
return Add(GetIdx(B_5440, (i_5443 - 1D)), ((V)((((ToNum(v_5441) - ToNum(GetIdx(A_5439, (i_5443 - 1D)))) * (ToNum(GetIdx(B_5440, i_5443)) - ToNum(GetIdx(B_5440, (i_5443 - 1D))))) / (ToNum(GetIdx(A_5439, i_5443)) - ToNum(GetIdx(A_5439, (i_5443 - 1D))))))));
}
i_5443++;
}
}
return default;
}, 3, "", true);
kx_5420 = Max(0.5, (System.Math.Abs((50D - ToNum(pawX_5416))) / 18D));
mxk_5421 = ((System.Math.Abs((50D - ToNum(GetI(GetC(D_5376, "mouth", ref _ic5384[2818]), 0)))) < 1D) ? 1D : 1D);
SetC(I_5379, "mapHand", FnTup((V _arrowThis5453, int _argc5445, V inX_5451, V hy_5452, V _a5449, V _a5450, V[] _rest5446) => {
return new Tup(((V)((ToNum(inX_5451) * kx_5420))), ((V)((ToNum(Call(pl_5419, V.Undef, MY_5417, CY_5418, Add(((V)(76D)), hy_5452))) - pawY_5415))));
}, 2, "", true), ref _ic5384[2819]);
SetC(I_5379, "foodK", ((V)(Max(0.05, Min(1.5, ((pawY_5415 - ToNum(GetI(GetC(D_5376, "mouth", ref _ic5384[2820]), 1))) / 18D))))), ref _ic5384[2821]);
SetC(I_5379, "toM", FnTup((V _arrowThis5462, int _argc5454, V x_5460, V y_5461, V _a5458, V _a5459, V[] _rest5455) => {
IC[] _ic5463 = _ic;
return new Tup(((V)((50D + (((ToNum(x_5460) - ToNum(GetI(GetC(D_5376, "head", ref _ic5463[2822]), 0))) / ToNum(GetI(GetC(D_5376, "head", ref _ic5463[2823]), 2))) * 29D)))), Call(pl_5419, V.Undef, CY_5418, MY_5417, y_5461));
}, 2, "", true), ref _ic5384[2824]);
SetC(I_5379, "fromM", FnTup((V _arrowThis5472, int _argc5464, V x_5470, V y_5471, V _a5468, V _a5469, V[] _rest5465) => {
IC[] _ic5473 = _ic;
return new Tup(Add(GetI(GetC(D_5376, "head", ref _ic5473[2825]), 0), ((V)((((ToNum(x_5470) - 50D) / 29D) * ToNum(GetI(GetC(D_5376, "head", ref _ic5473[2826]), 2)))))), Call(pl_5419, V.Undef, MY_5417, CY_5418, y_5471));
}, 2, "", true), ref _ic5384[2827]);
}
FUR_5392 = ((V)(JsStrBuf.Begin().S("url(#g").V(u_5377).S(")").End()));
CF_5393 = Fn((V _arrowThis5481, int _argc5474, V f_5480, V _a5477, V _a5478, V _a5479, V[] _rest5475) => {
MC[] _mc5482 = _mc;
return (Truthy(f_5480) ? InvokeC(((V)(ToStrS(f_5480))), "replace", ref _mc5482[652], NewRegExp(RX7, "url\\(#([^)]+)\\)", ""), ((V)(JsStrBuf.Begin().S("url(#$1").V(u_5377).S(")").End()))) : FUR_5392);
}, 1, "", true);
InvokeC(InvokeC(svg_5381, "querySelector", ref _mc5389[653], ((V)("defs"))), "insertAdjacentHTML", ref _mc5389[654], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"phz").V(u_5377).S("\"><stop offset=\"0\" stop-color=\"#cbcac7\" stop-opacity=\"0.85\"/><stop offset=\"0.5\" stop-color=\"#d3d2cf\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#d9d8d5\" stop-opacity=\"0\"/></radialGradient>").End())));
if (Truthy(GetC(D_5376, "grads", ref _ic5384[2828]))) {
InvokeC(InvokeC(svg_5381, "querySelector", ref _mc5389[659], ((V)("defs"))), "insertAdjacentHTML", ref _mc5389[660], ((V)("beforeend")), InvokeC(InvokeC(Object_keys(GetC(D_5376, "grads", ref _ic5384[2830])), "map", ref _mc5389[657], Fn((V _arrowThis5490, int _argc5483, V id_5489, V _a5486, V _a5487, V _a5488, V[] _rest5484) => {
MC[] _mc5504 = _mc;
IC[] _ic5503 = _ic;
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_5489).V(u_5377).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\">").V(InvokeC(InvokeC(GetK(GetC(D_5376, "grads", ref _ic5503[2829]), id_5489), "map", ref _mc5504[655], Fn((V _arrowThis5502, int _argc5491, V _a5493, V _a5494, V _a5495, V _a5496, V[] _rest5492) => {
V o_5499 = default;
V c_5501 = default;
{ V _t5497 = ListOf(_a5493);
{ V _t5498 = GetIdx(_t5497, 0D);
o_5499 = _t5498; }
{ V _t5500 = GetIdx(_t5497, 1D);
c_5501 = _t5500; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5499).S("\" stop-color=\"").V(c_5501).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5504[656], ((V)("")))).S("</radialGradient>").End()));
}, 1, "", true)), "join", ref _mc5389[658], ((V)(""))));
}
if (Truthy((GetC(D_5376, "mane", ref _ic5384[2831]) is var _t5505 && !Truthy(_t5505) ? _t5505 : GetC(GetC(D_5376, "mane", ref _ic5384[2832]), "hog", ref _ic5384[2833])))) {
V gs_5506 = default;
gs_5506 = ((GetC(D_5376, "grads", ref _ic5384[2834]) is var _t5508 && !Truthy(_t5508) ? _t5508 : GetK(GetC(D_5376, "grads", ref _ic5384[2835]), GetI((InvokeC(((V)(ToStrS(GetC(GetC(D_5376, "mane", ref _ic5384[2836]), "fill", ref _ic5384[2837])))), "match", ref _mc5389[661], NewRegExp(RX7, "url\\(#([^)]+)\\)", "")) is var _t5507 && Truthy(_t5507) ? _t5507 : Arr()), 1))) is var _t5509 && Truthy(_t5509) ? _t5509 : Arr(Arr(((V)("0")), ((V)("#a8794e"))), Arr(((V)("1")), ((V)("#5a3a22")))));
InvokeC(InvokeC(svg_5381, "querySelector", ref _mc5389[664], ((V)("defs"))), "insertAdjacentHTML", ref _mc5389[665], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"hg").V(u_5377).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"40\" cy=\"38\" r=\"58\">").V(InvokeC(InvokeC(gs_5506, "map", ref _mc5389[662], Fn((V _arrowThis5521, int _argc5510, V _a5512, V _a5513, V _a5514, V _a5515, V[] _rest5511) => {
V o_5518 = default;
V c_5520 = default;
{ V _t5516 = ListOf(_a5512);
{ V _t5517 = GetIdx(_t5516, 0D);
o_5518 = _t5517; }
{ V _t5519 = GetIdx(_t5516, 1D);
c_5520 = _t5519; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5518).S("\" stop-color=\"").V(c_5520).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5389[663], ((V)("")))).S("</radialGradient>").End())));
}
SetC(I_5379, "shadow", Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[63], _ln[63], ((V)("#6a1b9a")), ((V)(0.2))), svg_5381), ref _ic5384[2838]);
SetC(I_5379, "root", Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[64], _ln[64], ((V)(JsStrBuf.Begin().S("url(#ft").V(u_5377).S(")").End()))), svg_5381), ref _ic5384[2839]);
SetC(I_5379, "pg", NewObj(0).V, ref _ic5384[2840]);
SetC(I_5379, "u", u_5377, ref _ic5384[2841]);
InvokeC(Arr(((V)("mane")), ((V)("tail")), ((V)("footL")), ((V)("footR")), ((V)("body")), ((V)("coatB")), ((V)("earL")), ((V)("earR")), ((V)("head")), ((V)("maneF")), ((V)("collar")), ((V)("pup")), ((V)("prop")), ((V)("armL")), ((V)("armR"))), "forEach", ref _mc5389[666], Fn((V _arrowThis5529, int _argc5522, V k_5528, V _a5525, V _a5526, V _a5527, V[] _rest5523) => {
IC[] _ic5530 = _ic;
return SetK(GetC(I_5379, "pg", ref _ic5530[2843]), k_5528, Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(I_5379, "root", ref _ic5530[2842])));
}, 1, "", true));
pg_5394 = GetC(I_5379, "pg", ref _ic5384[2844]);
E_5395 = SetC(I_5379, "E", NewObj(0).V, ref _ic5384[2845]);
if (Truthy((GetC(D_5376, "collar", ref _ic5384[2846]) is var _t5531 && !Truthy(_t5531) ? _t5531 : GetC(GetC(D_5376, "collar", ref _ic5384[2847]), "ring", ref _ic5384[2848])))) {
V g_5532 = default;
V Q0_5533 = default;
V gb_5534 = default;
g_5532 = GetC(pg_5394, "collar", ref _ic5384[2849]);
InvokeC(InvokeC(svg_5381, "querySelector", ref _mc5389[667], ((V)("defs"))), "insertAdjacentHTML", ref _mc5389[668], ((V)("beforeend")), ((V)(JsStrBuf.Begin().V(Call(Fn((V _arrowThis5544, int _argc5537, V M_5543, V _a5540, V _a5541, V _a5542, V[] _rest5538) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tg").V(u_5377).S("\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(M_5543, 0)).S("\"/><stop offset=\"0.45\" stop-color=\"").V(GetI(M_5543, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(M_5543, 2)).S("\"/></radialGradient>").End()));
}, 1, "", true), V.Undef, ((GetC(D_5376, "tag", ref _ic5384[2850]) is var _t5535 && !Truthy(_t5535) ? _t5535 : GetC(GetC(D_5376, "tag", ref _ic5384[2851]), "metal", ref _ic5384[2852])) is var _t5536 && Truthy(_t5536) ? _t5536 : Arr(((V)("#fff7c4")), ((V)("#ffd84a")), ((V)("#c9921c")))))).S("<linearGradient id=\"bg").V(u_5377).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0a8\"/><stop offset=\"1\" stop-color=\"#c9921c\"/></linearGradient>").S("<filter id=\"csb").V(u_5377).S("\" x=\"-20%\" y=\"-50%\" width=\"140%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.7\"/></filter>").End())));
SetC(E_5395, "cr", Lit(ref _sh[78], _ln[78], Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[65], _ln[65], ((V)("none")), ((V)("#6a3d14")), ((V)(1.7)), ((V)(0.22)), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#csb").V(u_5377).S(")").End()))), g_5532), Array_from(Lit(ref _sh[66], _ln[66], ((V)(48D))), Fn((V _arrowThis5551, int _argc5545, V _a5547, V _a5548, V _a5549, V _a5550, V[] _rest5546) => {
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[67], _ln[67], ((V)(0.3)), ((V)("round"))), g_5532);
}, 0, "", true)), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[68], _ln[68], ((V)("none")), GetC(GetC(GetC(D_5376, "collar", ref _ic5384[2853]), "ring", ref _ic5384[2854]), "light", ref _ic5384[2855]), ((V)(0.6)), ((V)("round")), ((V)(0.85))), g_5532), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[69], _ln[69], ((V)("none")), GetC(GetC(GetC(D_5376, "collar", ref _ic5384[2856]), "ring", ref _ic5384[2857]), "dark", ref _ic5384[2858]), ((V)(0.55)), ((V)("round")), ((V)(0.7))), g_5532), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[70], _ln[70], ((V)("none")), (GetC(GetC(GetC(D_5376, "collar", ref _ic5384[2859]), "ring", ref _ic5384[2860]), "stitch", ref _ic5384[2861]) is var _t5552 && Truthy(_t5552) ? _t5552 : ((V)("#ffd6df"))), ((V)(0.32)), ((V)("0.9 0.75")), ((V)("round")), ((V)(0.8))), g_5532), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[71], _ln[71], ((V)(JsStrBuf.Begin().S("url(#bg").V(u_5377).S(")").End())), ((V)("#a8761a")), ((V)(0.35))), g_5532), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[72], _ln[72], GetC(GetC(GetC(D_5376, "collar", ref _ic5384[2862]), "ring", ref _ic5384[2863]), "dark", ref _ic5384[2864])), g_5532), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[73], _ln[73], ((V)("none")), ((V)("#c9921c")), ((V)(0.6)), ((V)("round"))), g_5532), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[74], _ln[74], ((V)("none")), (((GetC(D_5376, "tag", ref _ic5384[2865]) is var _t5553 && !Truthy(_t5553) ? _t5553 : GetC(GetC(D_5376, "tag", ref _ic5384[2866]), "metal", ref _ic5384[2867])) is var _t5554 && !Truthy(_t5554) ? _t5554 : GetI(GetC(GetC(D_5376, "tag", ref _ic5384[2868]), "metal", ref _ic5384[2869]), 3)) is var _t5555 && Truthy(_t5555) ? _t5555 : ((V)("#c9921c"))), ((V)(0.55))), g_5532), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[75], _ln[75], ((V)(JsStrBuf.Begin().S("url(#tg").V(u_5377).S(")").End())), (((GetC(D_5376, "tag", ref _ic5384[2870]) is var _t5556 && !Truthy(_t5556) ? _t5556 : GetC(GetC(D_5376, "tag", ref _ic5384[2871]), "metal", ref _ic5384[2872])) is var _t5557 && !Truthy(_t5557) ? _t5557 : GetI(GetC(GetC(D_5376, "tag", ref _ic5384[2873]), "metal", ref _ic5384[2874]), 3)) is var _t5558 && Truthy(_t5558) ? _t5558 : ((V)("#b07d14"))), ((V)(0.45))), g_5532), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[76], _ln[76], ((V)("none")), (((GetC(D_5376, "tag", ref _ic5384[2875]) is var _t5559 && !Truthy(_t5559) ? _t5559 : GetC(GetC(D_5376, "tag", ref _ic5384[2876]), "metal", ref _ic5384[2877])) is var _t5560 && !Truthy(_t5560) ? _t5560 : GetI(GetC(GetC(D_5376, "tag", ref _ic5384[2878]), "metal", ref _ic5384[2879]), 2)) is var _t5561 && Truthy(_t5561) ? _t5561 : ((V)("#e8b52c"))), ((V)(0.35))), g_5532), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[77], _ln[77], ((V)("#ffffff")), ((V)(0.75))), g_5532)), ref _ic5384[2880]);
InvokeC(InvokeC(svg_5381, "querySelector", ref _mc5389[669], ((V)("defs"))), "insertAdjacentHTML", ref _mc5389[670], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"cm").V(u_5377).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"#fff\"/><path fill=\"#fff\"/></mask>").End())));
Q0_5533 = GetC(E_5395, "cr", ref _ic5384[2881]);
gb_5534 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[79], _ln[79], ((V)(JsStrBuf.Begin().S("url(#cm").V(u_5377).S(")").End()))), g_5532);
InvokeC(g_5532, "insertBefore", ref _mc5389[671], gb_5534, GetC(g_5532, "firstChild", ref _ic5384[2882]));
InvokeC(InvokeC(Arr(GetC(Q0_5533, "sh", ref _ic5384[2890])), "concat", ref _mc5389[673], GetC(Q0_5533, "segs", ref _ic5384[2883]), Arr(GetC(Q0_5533, "hl", ref _ic5384[2884]), GetC(Q0_5533, "lo", ref _ic5384[2885]), GetC(Q0_5533, "st", ref _ic5384[2886]), GetC(Q0_5533, "bk", ref _ic5384[2887]), GetC(Q0_5533, "bki", ref _ic5384[2888]), GetC(Q0_5533, "bkp", ref _ic5384[2889]))), "forEach", ref _mc5389[674], Fn((V _arrowThis5569, int _argc5562, V e_5568, V _a5565, V _a5566, V _a5567, V[] _rest5563) => {
MC[] _mc5570 = _mc;
return InvokeC(gb_5534, "appendChild", ref _mc5570[672], e_5568);
}, 1, "", true));
SetC(Q0_5533, "mk", new ArrBuilder().Spread(InvokeC(svg_5381, "querySelectorAll", ref _mc5389[675], ((V)(JsStrBuf.Begin().S("#cm").V(u_5377).S(" path").End())))).V, ref _ic5384[2891]);
} else {
if (Truthy(GetC(D_5376, "collar", ref _ic5384[2892]))) {
SetC(E_5395, "collar", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[80], _ln[80], GetC(GetC(D_5376, "collar", ref _ic5384[2893]), "fill", ref _ic5384[2894])), GetC(pg_5394, "collar", ref _ic5384[2895])), ref _ic5384[2896]);
SetC(E_5395, "tag", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[81], _ln[81], GetC(GetC(D_5376, "tag", ref _ic5384[2897]), "fill", ref _ic5384[2898]), ((V)("#ffffff")), ((V)(0.8))), GetC(pg_5394, "collar", ref _ic5384[2899])), ref _ic5384[2900]);
}
}
if (Truthy(GetC(D_5376, "tail3", ref _ic5384[2901]))) {
InvokeC(InvokeC(svg_5381, "querySelector", ref _mc5389[676], ((V)("defs"))), "insertAdjacentHTML", ref _mc5389[677], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tb").V(u_5377).S("\"><stop offset=\"0\" stop-color=\"").V((GetC(GetC(D_5376, "c", ref _ic5384[2902]), "tailB", ref _ic5384[2903]) is var _t5571 && Truthy(_t5571) ? _t5571 : ((V)("#eba264")))).S("\"/><stop offset=\"0.55\" stop-color=\"").V((GetC(GetC(D_5376, "c", ref _ic5384[2904]), "tailB", ref _ic5384[2905]) is var _t5572 && Truthy(_t5572) ? _t5572 : ((V)("#eba264")))).S("\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"").V((GetC(GetC(D_5376, "c", ref _ic5384[2906]), "tailB", ref _ic5384[2907]) is var _t5573 && Truthy(_t5573) ? _t5573 : ((V)("#eba264")))).S("\" stop-opacity=\"0\"/></radialGradient>").End())));
SetC(E_5395, "tailT", InvokeC(Arr(((V)(1.55)), ((V)(1.25))), "map", ref _mc5389[678], Fn((V _arrowThis5580, int _argc5574, V _a5576, V _a5577, V _a5578, V _a5579, V[] _rest5575) => {
IC[] _ic5581 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[82], _ln[82], ((V)("none")), GetC(GetC(D_5376, "c", ref _ic5581[2908]), "tail", ref _ic5581[2909]), ((V)("round")), ((V)("round"))), GetC(pg_5394, "tail", ref _ic5581[2910]));
}, 0, "", true)), ref _ic5384[2911]);
if (Truthy(GetC(D_5376, "tailTaper", ref _ic5384[2912]))) {
SetC(E_5395, "tailF", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], GetC(GetC(D_5376, "c", ref _ic5384[2913]), "tail", ref _ic5384[2914])), GetC(pg_5394, "tail", ref _ic5384[2915])), ref _ic5384[2916]);
InvokeC(InvokeC(svg_5381, "querySelector", ref _mc5389[679], ((V)("defs"))), "insertAdjacentHTML", ref _mc5389[680], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<filter id=\"tsb").V(u_5377).S("\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.9\"/></filter>").End())));
SetC(E_5395, "tailS", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[84], _ln[84], (GetC(D_5376, "tailShade", ref _ic5384[2917]) is var _t5582 && Truthy(_t5582) ? _t5582 : ((V)("#c9873f"))), ((V)(0.38)), ((V)(JsStrBuf.Begin().S("url(#tsb").V(u_5377).S(")").End())), ((V)(JsStrBuf.Begin().S("url(#tsc").V(u_5377).S(")").End()))), GetC(pg_5394, "tail", ref _ic5384[2918])), ref _ic5384[2919]);
InvokeC(InvokeC(svg_5381, "querySelector", ref _mc5389[681], ((V)("defs"))), "insertAdjacentHTML", ref _mc5389[682], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"tsc").V(u_5377).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
SetC(E_5395, "tailSC", InvokeC(svg_5381, "querySelector", ref _mc5389[683], ((V)(JsStrBuf.Begin().S("#tsc").V(u_5377).S(" path").End()))), ref _ic5384[2920]);
}
}
SetC(E_5395, "tail", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[85], _ln[85], ((V)("none")), GetC(GetC(D_5376, "c", ref _ic5384[2921]), "tail", ref _ic5384[2922]), ((V)(7D)), ((V)("round")), ((V)("round"))), GetC(pg_5394, "tail", ref _ic5384[2923])), ref _ic5384[2924]);
SetC(E_5395, "tailH", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[86], _ln[86], ((V)("none")), (GetC(GetC(D_5376, "c", ref _ic5384[2925]), "tailHL", ref _ic5384[2926]) is var _t5583 && Truthy(_t5583) ? _t5583 : ((V)("#ffd2a3"))), ((V)(2D)), ((V)("round")), ((V)(0.55)), ((V)(1D))), GetC(pg_5394, "tail", ref _ic5384[2927])), ref _ic5384[2928]);
if (Truthy(GetC(D_5376, "tail3", ref _ic5384[2929]))) {
SetC(E_5395, "tailB", Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[87], _ln[87], ((V)(JsStrBuf.Begin().S("url(#tb").V(u_5377).S(")").End())), ((V)(1D))), GetC(pg_5394, "tail", ref _ic5384[2930])), ref _ic5384[2931]);
}
SetC(E_5395, "feet", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5389[685], Fn((V _arrowThis5591, int _argc5584, V i_5590, V _a5587, V _a5588, V _a5589, V[] _rest5585) => {
MC[] _mc5597 = _mc;
IC[] _ic5594 = _ic;
V p_5592 = default;
V lg_5593 = default;
p_5592 = GetK(pg_5394, ((V)((Truthy(i_5590) ? "footR" : "footL"))));
lg_5593 = (Truthy((GetC(D_5376, "web", ref _ic5594[2937]) is var _t5596 && !Truthy(_t5596) ? _t5596 : GetC(GetC(D_5376, "web", ref _ic5594[2938]), "leg", ref _ic5594[2939]))) ? Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[88], _ln[88], ((V)("none")), Call(CF_5393, V.Undef, (GetC(GetC(GetC(D_5376, "web", ref _ic5594[2932]), "leg", ref _ic5594[2933]), "fill", ref _ic5594[2934]) is var _t5595 && Truthy(_t5595) ? _t5595 : GetC(GetC(D_5376, "c", ref _ic5594[2935]), "foot", ref _ic5594[2936]))), ((V)("round"))), p_5592) : V.Null);
return Lit(ref _sh[91], _ln[91], lg_5593, Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[89], _ln[89], Call(CF_5393, V.Undef, GetC(GetC(D_5376, "c", ref _ic5594[2940]), "foot", ref _ic5594[2941]))), p_5592), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[90], _ln[90], GetC(GetC(D_5376, "c", ref _ic5594[2942]), "pad", ref _ic5594[2943]), ((V)(0.9)), ((V)(JsStrBuf.Begin().S("url(#fk").V(i_5590).V(u_5377).S(")").End()))), p_5592), InvokeC(svg_5381, "querySelector", ref _mc5597[684], ((V)(JsStrBuf.Begin().S("#fk").V(i_5590).V(u_5377).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5384[2944]);
if (Truthy(GetC(D_5376, "mane", ref _ic5384[2945]))) {
V ma_5598 = default;
ma_5598 = Lit(ref _sh[92], _ln[92], Call(CF_5393, V.Undef, GetC(GetC(D_5376, "mane", ref _ic5384[2946]), "fill", ref _ic5384[2947])), (Truthy(GetC(GetC(D_5376, "mane", ref _ic5384[2950]), "stroke", ref _ic5384[2951])) ? Call(CF_5393, V.Undef, GetC(GetC(D_5376, "mane", ref _ic5384[2948]), "stroke", ref _ic5384[2949])) : ((V)("none"))), (GetC(GetC(D_5376, "mane", ref _ic5384[2952]), "sw", ref _ic5384[2953]) is var _t5599 && Truthy(_t5599) ? _t5599 : ((V)(0D))), ((V)("round")));
SetC(E_5395, "mane", Call(mk_40, V.Undef, ((V)("path")), ma_5598, GetC(pg_5394, "mane", ref _ic5384[2954])), ref _ic5384[2955]);
if (Truthy(GetC(GetC(D_5376, "mane", ref _ic5384[2956]), "spiky", ref _ic5384[2957]))) {
SetC(E_5395, "maneF", Call(mk_40, V.Undef, ((V)("path")), ma_5598, GetC(pg_5394, "maneF", ref _ic5384[2958])), ref _ic5384[2959]);
}
}
SetC(E_5395, "body", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[93], _ln[93], Call(CF_5393, V.Undef, GetC(GetC(D_5376, "c", ref _ic5384[2960]), "body", ref _ic5384[2961]))), GetC(pg_5394, "body", ref _ic5384[2962])), ref _ic5384[2963]);
if (Truthy(GetC(D_5376, "hideBody", ref _ic5384[2964]))) {
SetC(GetC(GetC(E_5395, "body", ref _ic5384[2965]), "style", ref _ic5384[2966]), "display", ((V)("none")), ref _ic5384[2967]);
}
if (Truthy((GetC(D_5376, "belly", ref _ic5384[2968]) is var _t5600 && Truthy(_t5600) ? _t5600 : GetC(D_5376, "bellyD", ref _ic5384[2969])))) {
SetC(E_5395, "belly", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[94], _ln[94], Call(CF_5393, V.Undef, (Truthy(GetC(D_5376, "bellyD", ref _ic5384[2973])) ? GetC(GetC(D_5376, "bellyD", ref _ic5384[2970]), "fill", ref _ic5384[2971]) : GetI(GetC(D_5376, "belly", ref _ic5384[2972]), 4)))), GetC(pg_5394, "body", ref _ic5384[2974])), ref _ic5384[2975]);
}
SetC(E_5395, "bodyG", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], ((V)("#93b84a")), ((V)(0D))), GetC(pg_5394, "body", ref _ic5384[2976])), ref _ic5384[2977]);
if (Truthy(GetC(D_5376, "neck3", ref _ic5384[2978]))) {
SetC(E_5395, "neck3", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[96], _ln[96], Call(CF_5393, V.Undef, (GetC(GetC(D_5376, "neck3", ref _ic5384[2979]), "fill", ref _ic5384[2980]) is var _t5601 && Truthy(_t5601) ? _t5601 : GetC(GetC(D_5376, "c", ref _ic5384[2981]), "body", ref _ic5384[2982])))), GetC(pg_5394, "body", ref _ic5384[2983])), ref _ic5384[2984]);
InvokeC(GetC(pg_5394, "body", ref _ic5384[2987]), "insertBefore", ref _mc5389[686], GetC(E_5395, "neck3", ref _ic5384[2985]), GetC(E_5395, "body", ref _ic5384[2986]));
}
if (Truthy(GetC(D_5376, "lumps", ref _ic5384[2988]))) {
SetC(E_5395, "lumps", InvokeC(GetC(D_5376, "lumps", ref _ic5384[2993]), "map", ref _mc5389[687], Fn((V _arrowThis5609, int _argc5602, V L_5608, V _a5605, V _a5606, V _a5607, V[] _rest5603) => {
IC[] _ic5610 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], Call(CF_5393, V.Undef, (GetC(L_5608, "fill", ref _ic5610[2989]) is var _t5611 && Truthy(_t5611) ? _t5611 : GetC(GetC(D_5376, "c", ref _ic5610[2990]), "body", ref _ic5610[2991])))), GetC(pg_5394, "body", ref _ic5610[2992]));
}, 1, "", true)), ref _ic5384[2994]);
}
if (Truthy((GetC(D_5376, "spots3", ref _ic5384[2995]) is var _t5612 && !Truthy(_t5612) ? _t5612 : GetC(D_5376, "body3", ref _ic5384[2996])))) {
SetC(E_5395, "spots3", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[98], _ln[98], Call(CF_5393, V.Undef, (GetC(GetC(D_5376, "spots3", ref _ic5384[2997]), "fill", ref _ic5384[2998]) is var _t5613 && Truthy(_t5613) ? _t5613 : ((V)("#5a3a1e")))), (!GetC(GetC(D_5376, "spots3", ref _ic5384[3001]), "op", ref _ic5384[3002]).IsNullish ? GetC(GetC(D_5376, "spots3", ref _ic5384[2999]), "op", ref _ic5384[3000]) : ((V)(1D)))), GetC(pg_5394, "body", ref _ic5384[3003])), ref _ic5384[3004]);
}
SetC(E_5395, "ears", InvokeC(GetC(D_5376, "ears", ref _ic5384[3014]), "map", ref _mc5389[689], Fn((V _arrowThis5622, int _argc5614, V ed_5620, V i_5621, V _a5618, V _a5619, V[] _rest5615) => {
MC[] _mc5627 = _mc;
IC[] _ic5624 = _ic;
V p_5623 = default;
p_5623 = GetK(pg_5394, ((V)((GtN(GetC(ed_5620, "side", ref _ic5624[3005]), 0D) ? "earR" : "earL"))));
return Lit(ref _sh[101], _ln[101], Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[99], _ln[99], (Truthy(GetC(ed_5620, "fill", ref _ic5624[3009])) ? Call(CF_5393, V.Undef, GetC(ed_5620, "fill", ref _ic5624[3006])) : (Truthy(GetC(GetC(D_5376, "c", ref _ic5624[3007]), "ge", ref _ic5624[3008])) ? ((V)(JsStrBuf.Begin().S("url(#ge").V(u_5377).S(")").End())) : FUR_5392))), p_5623), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[100], _ln[100], Call(CF_5393, V.Undef, (GetC(ed_5620, "innerFill", ref _ic5624[3010]) is var _t5625 && Truthy(_t5625) ? _t5625 : GetC(GetC(D_5376, "c", ref _ic5624[3011]), "inner", ref _ic5624[3012]))), (GetC(ed_5620, "innerOp", ref _ic5624[3013]) is var _t5626 && Truthy(_t5626) ? _t5626 : ((V)(0.8))), ((V)(JsStrBuf.Begin().S("url(#ek").V(i_5621).V(u_5377).S(")").End()))), p_5623), InvokeC(svg_5381, "querySelector", ref _mc5627[688], ((V)(JsStrBuf.Begin().S("#ek").V(i_5621).V(u_5377).S(" path").End()))));
return default;
}, 2, "", true)), ref _ic5384[3015]);
InvokeC(GetC(D_5376, "ears", ref _ic5384[3023]), "forEach", ref _mc5389[692], Fn((V _arrowThis5636, int _argc5628, V ed_5634, V i_5635, V _a5632, V _a5633, V[] _rest5629) => {
MC[] _mc5641 = _mc;
IC[] _ic5638 = _ic;
V m_5637 = default;
if ((!(Truthy(GetC(ed_5634, "lobe", ref _ic5638[3016]))) && !(Truthy(((GetC(D_5376, "earSlide", ref _ic5638[3017]) is var _t5639 && !Truthy(_t5639) ? _t5639 : (!(Truthy(GetC(ed_5634, "flop", ref _ic5638[3018]))) ? V.True : V.False)) is var _t5640 && !Truthy(_t5640) ? _t5640 : (!(Truthy(GetC(ed_5634, "behind", ref _ic5638[3019]))) ? V.True : V.False)))))) {
return default;
}
m_5637 = Call(mk_40, V.Undef, ((V)("mask")), Lit(ref _sh[102], _ln[102], ((V)(JsStrBuf.Begin().S("em").V(i_5635).V(u_5377).End())), ((V)("userSpaceOnUse")), ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D))), InvokeC(svg_5381, "querySelector", ref _mc5641[690], ((V)("defs"))));
Call(mk_40, V.Undef, ((V)("rect")), Lit(ref _sh[103], _ln[103], ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D)), ((V)("#fff"))), m_5637);
SetC(GetK(GetC(E_5395, "ears", ref _ic5638[3020]), i_5635), "mk", Arr(Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[104], _ln[104], ((V)("#000"))), m_5637), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[105], _ln[105], ((V)("#000"))), m_5637)), ref _ic5638[3021]);
InvokeC(GetK(pg_5394, ((V)((GtN(GetC(ed_5634, "side", ref _ic5638[3022]), 0D) ? "earR" : "earL")))), "setAttribute", ref _mc5641[691], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#em").V(i_5635).V(u_5377).S(")").End())));
return default;
}, 2, "", true));
if (Truthy(GetC(D_5376, "tufts", ref _ic5384[3024]))) {
SetC(E_5395, "tuftB", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5394, "head", ref _ic5384[3025])), ref _ic5384[3026]);
}
SetC(E_5395, "skull", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[106], _ln[106], Call(CF_5393, V.Undef, GetC(GetC(D_5376, "c", ref _ic5384[3027]), "head", ref _ic5384[3028]))), GetC(pg_5394, "head", ref _ic5384[3029])), ref _ic5384[3030]);
SetC(E_5395, "hx", InvokeC((GetC(D_5376, "headExtra", ref _ic5384[3034]) is var _t5652 && Truthy(_t5652) ? _t5652 : Arr()), "map", ref _mc5389[693], Fn((V _arrowThis5649, int _argc5642, V h_5648, V _a5645, V _a5646, V _a5647, V[] _rest5643) => {
IC[] _ic5650 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[107], _ln[107], Call(CF_5393, V.Undef, GetC(h_5648, "fill", ref _ic5650[3031])), (GetC(h_5648, "op", ref _ic5650[3032]) is var _t5651 && Truthy(_t5651) ? _t5651 : ((V)(1D)))), GetC(pg_5394, "head", ref _ic5650[3033]));
}, 1, "", true)), ref _ic5384[3035]);
if (Truthy(GetC(D_5376, "crest", ref _ic5384[3036]))) {
SetC(E_5395, "crest", InvokeC(GetC(D_5376, "crest", ref _ic5384[3041]), "map", ref _mc5389[694], Fn((V _arrowThis5660, int _argc5653, V c_5659, V _a5656, V _a5657, V _a5658, V[] _rest5654) => {
IC[] _ic5661 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], Call(CF_5393, V.Undef, (GetC(c_5659, "fill", ref _ic5661[3037]) is var _t5662 && Truthy(_t5662) ? _t5662 : GetC(GetC(D_5376, "c", ref _ic5661[3038]), "inner", ref _ic5661[3039])))), GetC(pg_5394, "earL", ref _ic5661[3040]));
}, 1, "", true)), ref _ic5384[3042]);
}
if (Truthy(GetC(D_5376, "tufts", ref _ic5384[3043]))) {
SetC(E_5395, "tuftF", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5394, "head", ref _ic5384[3044])), ref _ic5384[3045]);
SetC(E_5395, "tuftG", InvokeC(GetC(D_5376, "tufts", ref _ic5384[3047]), "map", ref _mc5389[695], Fn((V _arrowThis5669, int _argc5663, V _a5665, V _a5666, V _a5667, V _a5668, V[] _rest5664) => {
IC[] _ic5670 = _ic;
return Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(E_5395, "tuftF", ref _ic5670[3046]));
}, 0, "", true)), ref _ic5384[3048]);
SetC(E_5395, "tufts", InvokeC(GetC(D_5376, "tufts", ref _ic5384[3051]), "map", ref _mc5389[696], Fn((V _arrowThis5679, int _argc5671, V t_5677, V i_5678, V _a5675, V _a5676, V[] _rest5672) => {
IC[] _ic5680 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[109], _ln[109], Call(CF_5393, V.Undef, (GetC(t_5677, "fill", ref _ic5680[3049]) is var _t5681 && Truthy(_t5681) ? _t5681 : ((V)("url(#wcr)"))))), GetK(GetC(E_5395, "tuftG", ref _ic5680[3050]), i_5678));
}, 2, "", true)), ref _ic5384[3052]);
SetC(E_5395, "tuftsB", InvokeC(GetC(D_5376, "tufts", ref _ic5384[3055]), "map", ref _mc5389[697], Fn((V _arrowThis5689, int _argc5682, V t_5688, V _a5685, V _a5686, V _a5687, V[] _rest5683) => {
IC[] _ic5690 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[110], _ln[110], Call(CF_5393, V.Undef, (GetC(t_5688, "fill", ref _ic5690[3053]) is var _t5691 && Truthy(_t5691) ? _t5691 : ((V)("url(#wcr)"))))), GetC(E_5395, "tuftB", ref _ic5690[3054]));
}, 1, "", true)), ref _ic5384[3056]);
SetC(E_5395, "tuftsW", InvokeC(GetC(D_5376, "tufts", ref _ic5384[3060]), "map", ref _mc5389[698], Fn((V _arrowThis5700, int _argc5692, V t_5698, V i_5699, V _a5696, V _a5697, V[] _rest5693) => {
IC[] _ic5701 = _ic;
return (Truthy(GetC(t_5698, "white", ref _ic5701[3059])) ? Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[111], _ln[111], (GetI(GetC(t_5698, "white", ref _ic5701[3057]), 3) is var _t5702 && Truthy(_t5702) ? _t5702 : ((V)("#fffef4")))), GetK(GetC(E_5395, "tuftG", ref _ic5701[3058]), i_5699)) : V.Null);
}, 2, "", true)), ref _ic5384[3061]);
InvokeC(InvokeC(svg_5381, "querySelector", ref _mc5389[701], ((V)("defs"))), "insertAdjacentHTML", ref _mc5389[702], ((V)("beforeend")), InvokeC(InvokeC(GetC(D_5376, "tufts", ref _ic5384[3062]), "map", ref _mc5389[699], Fn((V _arrowThis5711, int _argc5703, V t_5709, V i_5710, V _a5707, V _a5708, V[] _rest5704) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tfg").V(i_5710).V(u_5377).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"50\" cy=\"46\" r=\"60\"><stop offset=\"0\" stop-color=\"#000\"/><stop offset=\"0\" stop-color=\"#fff\"/></radialGradient>").S("<mask id=\"tfm").V(i_5710).V(u_5377).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><rect x=\"-60\" y=\"-60\" width=\"220\" height=\"220\" fill=\"url(#tfg").V(i_5710).V(u_5377).S(")\"/></mask>").End()));
}, 2, "", true)), "join", ref _mc5389[700], ((V)(""))));
InvokeC(GetC(E_5395, "tufts", ref _ic5384[3066]), "forEach", ref _mc5389[706], Fn((V _arrowThis5720, int _argc5712, V el_5718, V i_5719, V _a5716, V _a5717, V[] _rest5713) => {
MC[] _mc5723 = _mc;
IC[] _ic5722 = _ic;
V gq_5721 = default;
InvokeC(GetK(GetC(E_5395, "tuftG", ref _ic5722[3063]), i_5719), "setAttribute", ref _mc5723[703], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#tfm").V(i_5719).V(u_5377).S(")").End())));
gq_5721 = InvokeC(svg_5381, "querySelector", ref _mc5723[704], ((V)(JsStrBuf.Begin().S("#tfg").V(i_5719).V(u_5377).End())));
SetC(el_5718, "_g", gq_5721, ref _ic5722[3064]);
SetC(el_5718, "_s", InvokeC(gq_5721, "querySelectorAll", ref _mc5723[705], ((V)("stop"))), ref _ic5722[3065]);
return default;
}, 2, "", true));
}
face_5396 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[112], _ln[112], ((V)(JsStrBuf.Begin().S("url(#fc").V(u_5377).S(")").End()))), GetC(pg_5394, "head", ref _ic5384[3067]));
SetC(E_5395, "muzzle", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[113], _ln[113], GetC(GetC(D_5376, "c", ref _ic5384[3068]), "muzzle", ref _ic5384[3069])), face_5396), ref _ic5384[3070]);
InvokeC((GetC(E_5395, "hx", ref _ic5384[3072]) is var _t5734 && Truthy(_t5734) ? _t5734 : Arr()), "forEach", ref _mc5389[708], Fn((V _arrowThis5731, int _argc5724, V el_5730, V _a5727, V _a5728, V _a5729, V[] _rest5725) => {
MC[] _mc5733 = _mc;
IC[] _ic5732 = _ic;
return InvokeC(face_5396, "insertBefore", ref _mc5733[707], el_5730, GetC(E_5395, "muzzle", ref _ic5732[3071]));
}, 1, "", true));
SetC(E_5395, "tintR", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[114], _ln[114], ((V)("#ff4040")), ((V)(0D))), face_5396), ref _ic5384[3073]);
SetC(E_5395, "tintG", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[115], _ln[115], ((V)("#93b84a")), ((V)(0D))), face_5396), ref _ic5384[3074]);
SetC(E_5395, "stripes", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[116], _ln[116], ((V)("none")), GetC(GetC(D_5376, "c", ref _ic5384[3075]), "stripe", ref _ic5384[3076]), ((V)(2D)), ((V)("round"))), face_5396), ref _ic5384[3077]);
SetC(E_5395, "back", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[117], _ln[117], ((V)("none")), GetC(GetC(D_5376, "c", ref _ic5384[3078]), "stripe", ref _ic5384[3079]), (GetC(D_5376, "backW", ref _ic5384[3080]) is var _t5735 && Truthy(_t5735) ? _t5735 : ((V)(2.2))), ((V)("round"))), face_5396), ref _ic5384[3081]);
SetC(E_5395, "fx", InvokeC((GetC(D_5376, "faceExtra", ref _ic5384[3089]) is var _t5749 && Truthy(_t5749) ? _t5749 : Arr()), "map", ref _mc5389[709], Fn((V _arrowThis5743, int _argc5736, V fe_5742, V _a5739, V _a5740, V _a5741, V[] _rest5737) => {
IC[] _ic5744 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), (Truthy((GetC(fe_5742, "stroke", ref _ic5744[3087]) is var _t5748 && !Truthy(_t5748) ? _t5748 : (!(Truthy(GetC(fe_5742, "fill", ref _ic5744[3088]))) ? V.True : V.False))) ? Lit(ref _sh[118], _ln[118], ((V)("none")), GetC(fe_5742, "stroke", ref _ic5744[3082]), (GetC(fe_5742, "sw", ref _ic5744[3083]) is var _t5745 && Truthy(_t5745) ? _t5745 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[119], _ln[119], Call(CF_5393, V.Undef, GetC(fe_5742, "fill", ref _ic5744[3084])), (GetC(fe_5742, "stroke", ref _ic5744[3085]) is var _t5746 && Truthy(_t5746) ? _t5746 : ((V)("none"))), (GetC(fe_5742, "sw", ref _ic5744[3086]) is var _t5747 && Truthy(_t5747) ? _t5747 : ((V)(0D))))), face_5396);
}, 1, "", true)), ref _ic5384[3090]);
SetC(E_5395, "nose", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[120], _ln[120], GetC(GetC(D_5376, "c", ref _ic5384[3091]), "nose", ref _ic5384[3092])), face_5396), ref _ic5384[3093]);
if (Truthy(GetC(D_5376, "noseHL", ref _ic5384[3094]))) {
SetC(E_5395, "noseHL", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[121], _ln[121], ((V)("#ffffff"))), face_5396), ref _ic5384[3095]);
}
SetC(E_5395, "cheeks", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5389[710], Fn((V _arrowThis5756, int _argc5750, V _a5752, V _a5753, V _a5754, V _a5755, V[] _rest5751) => {
IC[] _ic5757 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[122], _ln[122], GetC(GetC(D_5376, "c", ref _ic5757[3096]), "cheek", ref _ic5757[3097])), face_5396);
}, 0, "", true)), ref _ic5384[3098]);
SetC(E_5395, "eyes", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5389[712], Fn((V _arrowThis5765, int _argc5758, V i_5764, V _a5761, V _a5762, V _a5763, V[] _rest5759) => {
MC[] _mc5769 = _mc;
V gg_5766 = default;
V e_5767 = default;
V hg_5768 = default;
gg_5766 = Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, face_5396);
e_5767 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[123], _ln[123], ((V)(JsStrBuf.Begin().S("url(#ey").V(u_5377).S(")").End())), ((V)("#2a1a30")), ((V)("round")), ((V)("round"))), gg_5766);
hg_5768 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[124], _ln[124], ((V)(JsStrBuf.Begin().S("url(#ec").V(i_5764).V(u_5377).S(")").End()))), gg_5766);
return Lit(ref _sh[128], _ln[128], gg_5766, e_5767, Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[125], _ln[125], ((V)("#a8dcff")), ((V)(0D))), hg_5768), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[126], _ln[126], ((V)("#fff"))), hg_5768), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[127], _ln[127], ((V)("#fff"))), hg_5768), InvokeC(svg_5381, "querySelector", ref _mc5769[711], ((V)(JsStrBuf.Begin().S("#ec").V(i_5764).V(u_5377).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5384[3099]);
if (Truthy((GetC(D_5376, "eyeDome", ref _ic5384[3100]) is var _t5770 && !Truthy(_t5770) ? _t5770 : GetC(E_5395, "tuftG", ref _ic5384[3101])))) {
InvokeC(GetC(E_5395, "eyes", ref _ic5384[3105]), "forEach", ref _mc5389[714], Fn((V _arrowThis5779, int _argc5771, V o_5777, V i_5778, V _a5775, V _a5776, V[] _rest5772) => {
MC[] _mc5781 = _mc;
IC[] _ic5780 = _ic;
if (Truthy(GetK(GetC(E_5395, "tuftG", ref _ic5780[3102]), i_5778))) {
InvokeC(GetK(GetC(E_5395, "tuftG", ref _ic5780[3104]), i_5778), "appendChild", ref _mc5781[713], GetC(o_5777, "g", ref _ic5780[3103]));
}
return default;
}, 2, "", true));
}
SetC(E_5395, "mopen", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[129], _ln[129], ((V)("#7a2a40"))), face_5396), ref _ic5384[3106]);
SetC(E_5395, "tongue", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[130], _ln[130], ((V)("#ff8fa3"))), face_5396), ref _ic5384[3107]);
SetC(E_5395, "mouth", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], ((V)("none")), GetC(GetC(D_5376, "c", ref _ic5384[3108]), "mouth", ref _ic5384[3109]), ((V)(1.2)), ((V)("round")), ((V)("round"))), face_5396), ref _ic5384[3110]);
SetC(E_5395, "tout", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[132], _ln[132], ((V)("#ff7f9a")), ((V)("#e0607e")), ((V)(0.3)), ((V)(0D))), face_5396), ref _ic5384[3111]);
wg_5397 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[133], _ln[133], ((V)("none")), GetC(GetC(D_5376, "c", ref _ic5384[3112]), "whisker", ref _ic5384[3113]), ((V)(0.9)), ((V)("round"))), GetC(pg_5394, "head", ref _ic5384[3114]));
SetC(E_5395, "wh", InvokeC(GetC(D_5376, "whiskers", ref _ic5384[3115]), "map", ref _mc5389[715], Fn((V _arrowThis5788, int _argc5782, V _a5784, V _a5785, V _a5786, V _a5787, V[] _rest5783) => {
return Call(mk_40, V.Undef, ((V)("path")), NewObj(0).V, wg_5397);
}, 0, "", true)), ref _ic5384[3116]);
if (Truthy(GetC(D_5376, "snout", ref _ic5384[3117]))) {
if (Truthy(GetC(GetC(D_5376, "snout", ref _ic5384[3118]), "jaw", ref _ic5384[3119]))) {
SetC(E_5395, "snoutJ", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[134], _ln[134], Call(CF_5393, V.Undef, ((GetC(GetC(GetC(D_5376, "snout", ref _ic5384[3120]), "jaw", ref _ic5384[3121]), "fill", ref _ic5384[3122]) is var _t5789 && Truthy(_t5789) ? _t5789 : GetC(GetC(D_5376, "snout", ref _ic5384[3123]), "fill", ref _ic5384[3124])) is var _t5790 && Truthy(_t5790) ? _t5790 : GetC(GetC(D_5376, "c", ref _ic5384[3125]), "muzzle", ref _ic5384[3126]))), (GetC(GetC(D_5376, "snout", ref _ic5384[3127]), "stroke", ref _ic5384[3128]) is var _t5791 && Truthy(_t5791) ? _t5791 : ((V)("none"))), (GetC(GetC(D_5376, "snout", ref _ic5384[3129]), "sw", ref _ic5384[3130]) is var _t5792 && Truthy(_t5792) ? _t5792 : ((V)(0D)))), GetC(pg_5394, "head", ref _ic5384[3131])), ref _ic5384[3132]);
}
SetC(E_5395, "snout", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[135], _ln[135], Call(CF_5393, V.Undef, (GetC(GetC(D_5376, "snout", ref _ic5384[3133]), "fill", ref _ic5384[3134]) is var _t5793 && Truthy(_t5793) ? _t5793 : GetC(GetC(D_5376, "c", ref _ic5384[3135]), "muzzle", ref _ic5384[3136]))), (GetC(GetC(D_5376, "snout", ref _ic5384[3137]), "stroke", ref _ic5384[3138]) is var _t5794 && Truthy(_t5794) ? _t5794 : ((V)("none"))), (GetC(GetC(D_5376, "snout", ref _ic5384[3139]), "sw", ref _ic5384[3140]) is var _t5795 && Truthy(_t5795) ? _t5795 : ((V)(0D)))), GetC(pg_5394, "head", ref _ic5384[3141])), ref _ic5384[3142]);
SetC(E_5395, "snoutN", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[136], _ln[136], Call(CF_5393, V.Undef, ((GetC(GetC(D_5376, "snout", ref _ic5384[3143]), "nose", ref _ic5384[3144]) is var _t5796 && !Truthy(_t5796) ? _t5796 : GetC(GetC(GetC(D_5376, "snout", ref _ic5384[3145]), "nose", ref _ic5384[3146]), "fill", ref _ic5384[3147])) is var _t5797 && Truthy(_t5797) ? _t5797 : ((V)("#3a2340"))))), GetC(pg_5394, "head", ref _ic5384[3148])), ref _ic5384[3149]);
SetC(E_5395, "snoutH", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[137], _ln[137], ((V)("#ffffff"))), GetC(pg_5394, "head", ref _ic5384[3150])), ref _ic5384[3151]);
}
SetC(E_5395, "armT", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5389[716], Fn((V _arrowThis5805, int _argc5798, V i_5804, V _a5801, V _a5802, V _a5803, V[] _rest5799) => {
IC[] _ic5806 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[138], _ln[138], ((V)("none")), GetC(GetC(D_5376, "c", ref _ic5806[3152]), "arm", ref _ic5806[3153]), ((V)("round")), ((V)(0D))), GetK(pg_5394, ((V)((Truthy(i_5804) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5384[3154]);
SetC(E_5395, "arms", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5389[717], Fn((V _arrowThis5814, int _argc5807, V i_5813, V _a5810, V _a5811, V _a5812, V[] _rest5808) => {
IC[] _ic5815 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[139], _ln[139], Call(CF_5393, V.Undef, GetC(GetC(D_5376, "c", ref _ic5815[3155]), "armFill", ref _ic5815[3156]))), GetK(pg_5394, ((V)((Truthy(i_5813) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5384[3157]);
if (Truthy((GetC(D_5376, "wing", ref _ic5384[3158]) is var _t5816 && !Truthy(_t5816) ? _t5816 : GetC(GetC(D_5376, "wing", ref _ic5384[3159]), "f", ref _ic5384[3160])))) {
SetC(E_5395, "wingF", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5389[718], Fn((V _arrowThis5824, int _argc5817, V i_5823, V _a5820, V _a5821, V _a5822, V[] _rest5818) => {
IC[] _ic5825 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[140], _ln[140], ((V)("none")), (GetC(GetC(D_5376, "wing", ref _ic5825[3161]), "fc", ref _ic5825[3162]) is var _t5826 && Truthy(_t5826) ? _t5826 : ((V)("#e8b43a"))), (GetC(GetC(D_5376, "wing", ref _ic5825[3163]), "sw", ref _ic5825[3164]) is var _t5827 && Truthy(_t5827) ? _t5827 : ((V)(0.5))), ((V)("round"))), GetK(pg_5394, ((V)((Truthy(i_5823) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5384[3165]);
}
SetC(E_5395, "crown", InvokeC((GetC(D_5376, "crown", ref _ic5384[3170]) is var _t5839 && Truthy(_t5839) ? _t5839 : Arr()), "map", ref _mc5389[719], Fn((V _arrowThis5835, int _argc5828, V h_5834, V _a5831, V _a5832, V _a5833, V[] _rest5829) => {
IC[] _ic5836 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[141], _ln[141], Call(CF_5393, V.Undef, GetC(h_5834, "fill", ref _ic5836[3166])), (GetC(h_5834, "stroke", ref _ic5836[3167]) is var _t5837 && Truthy(_t5837) ? _t5837 : ((V)("none"))), (GetC(h_5834, "sw", ref _ic5836[3168]) is var _t5838 && Truthy(_t5838) ? _t5838 : ((V)(0D)))), GetC(pg_5394, "head", ref _ic5836[3169]));
}, 1, "", true)), ref _ic5384[3171]);
SetC(E_5395, "pup", InvokeC((GetC(D_5376, "pup", ref _ic5384[3179]) is var _t5852 && Truthy(_t5852) ? _t5852 : Arr()), "map", ref _mc5389[720], Fn((V _arrowThis5847, int _argc5840, V h_5846, V _a5843, V _a5844, V _a5845, V[] _rest5841) => {
IC[] _ic5848 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), (Truthy((GetC(h_5846, "stroke", ref _ic5848[3176]) is var _t5851 && !Truthy(_t5851) ? _t5851 : (!(Truthy(GetC(h_5846, "fill", ref _ic5848[3177]))) ? V.True : V.False))) ? Lit(ref _sh[142], _ln[142], ((V)("none")), GetC(h_5846, "stroke", ref _ic5848[3172]), (GetC(h_5846, "sw", ref _ic5848[3173]) is var _t5849 && Truthy(_t5849) ? _t5849 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[143], _ln[143], Call(CF_5393, V.Undef, GetC(h_5846, "fill", ref _ic5848[3174])), (GetC(h_5846, "op", ref _ic5848[3175]) is var _t5850 && Truthy(_t5850) ? _t5850 : ((V)(1D))))), GetC(pg_5394, "pup", ref _ic5848[3178]));
}, 1, "", true)), ref _ic5384[3180]);
if (!(Truthy(GetC(D_5376, "tail", ref _ic5384[3181])))) {
SetC(GetC(GetC(pg_5394, "tail", ref _ic5384[3182]), "style", ref _ic5384[3183]), "display", ((V)("none")), ref _ic5384[3184]);
}
if (SEq(GetC(D_5376, "muzzle", ref _ic5384[3185]), V.Null)) {
SetC(GetC(GetC(E_5395, "muzzle", ref _ic5384[3186]), "style", ref _ic5384[3187]), "display", ((V)("none")), ref _ic5384[3188]);
}
if (SEq(GetC(D_5376, "nose", ref _ic5384[3189]), V.Null)) {
SetC(GetC(GetC(E_5395, "nose", ref _ic5384[3190]), "style", ref _ic5384[3191]), "display", ((V)("none")), ref _ic5384[3192]);
}
SetC(E_5395, "clip", InvokeC(svg_5381, "querySelector", ref _mc5389[721], ((V)(JsStrBuf.Begin().S("#fc").V(u_5377).S(" path").End()))), ref _ic5384[3193]);
SetC(I_5379, "fxG", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, svg_5381), ref _ic5384[3194]);
{ V _t5853 = (GetC(D_5376, "tail", ref _ic5384[3195]) is var _t5854 && Truthy(_t5854) ? _t5854 : Arr(Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D)))));
{ V _t5855 = ListOf(_t5853);
{ V _t5856 = GetIdx(_t5855, 0D);
t0_5398 = _t5856; }
{ V _t5857 = GetIdx(_t5855, 1D);
t1_5399 = _t5857; }
{ V _t5858 = GetIdx(_t5855, 2D);
t2_5400 = _t5858; }
{ V _t5859 = GetIdx(_t5855, 3D);
t3_5401 = _t5859; }
} }
cub_5402 = Fn((V _arrowThis5871, int _argc5860, V a_5866, V b_5867, V c_5868, V d_5869, V[] _rest5861) => {
double m_5872 = 0;
V t_5870 = default;
t_5870 = (_argc5860 > 4 ? _rest5861[0] : V.Undef);
m_5872 = (1D - ToNum(t_5870));
return ((V)(((((((m_5872 * m_5872) * m_5872) * ToNum(a_5866)) + ((((3D * m_5872) * m_5872) * ToNum(t_5870)) * ToNum(b_5867))) + ((((3D * m_5872) * ToNum(t_5870)) * ToNum(t_5870)) * ToNum(c_5868))) + (((ToNum(t_5870) * ToNum(t_5870)) * ToNum(t_5870)) * ToNum(d_5869)))));
return default;
}, 5, "", true);
SetC(I_5379, "furH", (Truthy(GetC(D_5376, "headD", ref _ic5384[3198])) ? Call(furRing_30, V.Undef, GetC(D_5376, "headD", ref _ic5384[3196]), GetC(D_5376, "head", ref _ic5384[3197])) : V.Null), ref _ic5384[3199]);
SetC(I_5379, "furB", (Truthy((GetC(D_5376, "bodyD", ref _ic5384[3202]) is var _t5873 && !Truthy(_t5873) ? _t5873 : (!(Truthy(GetC(D_5376, "body3", ref _ic5384[3203]))) ? V.True : V.False))) ? Call(furRing_30, V.Undef, GetC(D_5376, "bodyD", ref _ic5384[3200]), GetC(D_5376, "body", ref _ic5384[3201])) : V.Null), ref _ic5384[3204]);
SetC(I_5379, "RG", Lit(ref _sh[153], _ln[153], (Truthy(GetC(D_5376, "bodyD", ref _ic5384[3210])) ? Call(parsePath_26, V.Undef, GetC(D_5376, "bodyD", ref _ic5384[3205])) : Call(ellS_27, V.Undef, GetI(GetC(D_5376, "body", ref _ic5384[3206]), 0), GetI(GetC(D_5376, "body", ref _ic5384[3207]), 1), GetI(GetC(D_5376, "body", ref _ic5384[3208]), 2), GetI(GetC(D_5376, "body", ref _ic5384[3209]), 3), ((V)(0D)), ((V)(16D)))), (Truthy(GetC(D_5376, "headD", ref _ic5384[3217])) ? Call(parsePath_26, V.Undef, GetC(D_5376, "headD", ref _ic5384[3211])) : Call(ellS_27, V.Undef, GetI(GetC(D_5376, "head", ref _ic5384[3212]), 0), GetI(GetC(D_5376, "head", ref _ic5384[3213]), 1), GetI(GetC(D_5376, "head", ref _ic5384[3214]), 2), (GetI(GetC(D_5376, "head", ref _ic5384[3215]), 3) is var _t5874 && Truthy(_t5874) ? _t5874 : GetI(GetC(D_5376, "head", ref _ic5384[3216]), 2)), ((V)(0D)), ((V)(16D)))), (SEq(GetC(D_5376, "muzzle", ref _ic5384[3219]), V.Null) ? Arr() : CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread(InvokeC((GetC(D_5376, "muzzle", ref _ic5384[3218]) is var _t5875 && Truthy(_t5875) ? _t5875 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D)))), "slice", ref _mc5389[722], ((V)(0D)), ((V)(4D)))).Add(((V)(0D))).Add(((V)(12D))).V)), (Truthy(GetC(D_5376, "mane", ref _ic5384[3222])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5376, "mane", ref _ic5384[3220]), "d", ref _ic5384[3221])) : V.Null), (Truthy((GetC(D_5376, "mane", ref _ic5384[3229]) is var _t5973 && !Truthy(_t5973) ? _t5973 : GetC(GetC(D_5376, "mane", ref _ic5384[3230]), "spiky", ref _ic5384[3231]))) ? Call(Fn((V _arrowThis5882, int _argc5876, V _a5878, V _a5879, V _a5880, V _a5881, V[] _rest5877) => {
MC[] _mc5903 = _mc;
IC[] _ic5893 = _ic;
V C_5883 = default;
V P_5884 = default;
double avg_5885 = 0;
V tips_5886 = default;
V vals_5887 = default;
double rt_5888 = 0;
double rb_5889 = 0;
V n_5890 = default;
V th_5891 = default;
V list_5892 = default;
C_5883 = (GetC(GetC(D_5376, "mane", ref _ic5893[3223]), "c", ref _ic5893[3224]) is var _t5894 && Truthy(_t5894) ? _t5894 : Arr(GetI(GetC(D_5376, "head", ref _ic5893[3225]), 0), GetI(GetC(D_5376, "head", ref _ic5893[3226]), 1)));
P_5884 = InvokeC(Call(flat_34, V.Undef, Call(parsePath_26, V.Undef, GetC(GetC(D_5376, "mane", ref _ic5893[3227]), "d", ref _ic5893[3228])), ((V)(1D))), "map", ref _mc5903[723], FnTup((V _arrowThis5902, int _argc5895, V p_5901, V _a5898, V _a5899, V _a5900, V[] _rest5896) => {
return new Tup(((V)(FdLibm.Atan2((ToNum(GetI(p_5901, 1)) - ToNum(GetI(C_5883, 1))), (ToNum(GetI(p_5901, 0)) - ToNum(GetI(C_5883, 0)))))), ((V)(Hypot((ToNum(GetI(p_5901, 0)) - ToNum(GetI(C_5883, 0))), (ToNum(GetI(p_5901, 1)) - ToNum(GetI(C_5883, 1)))))));
}, 1, "", true));
avg_5885 = (ToNum(InvokeC(P_5884, "reduce", ref _mc5903[724], Fn((V _arrowThis5912, int _argc5904, V a_5910, V q_5911, V _a5908, V _a5909, V[] _rest5905) => {
return Add(a_5910, GetI(q_5911, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_5884)));
tips_5886 = InvokeC(P_5884, "filter", ref _mc5903[725], Fn((V _arrowThis5920, int _argc5913, V q_5919, V _a5916, V _a5917, V _a5918, V[] _rest5914) => {
return (GtN(GetI(q_5919, 1), avg_5885) ? V.True : V.False);
}, 1, "", true));
vals_5887 = InvokeC(P_5884, "filter", ref _mc5903[726], Fn((V _arrowThis5928, int _argc5921, V q_5927, V _a5924, V _a5925, V _a5926, V[] _rest5922) => {
return (LeN(GetI(q_5927, 1), avg_5885) ? V.True : V.False);
}, 1, "", true));
rt_5888 = (ToNum(InvokeC(tips_5886, "reduce", ref _mc5903[727], Fn((V _arrowThis5937, int _argc5929, V a_5935, V q_5936, V _a5933, V _a5934, V[] _rest5930) => {
return Add(a_5935, GetI(q_5936, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(tips_5886)));
rb_5889 = (ToNum(InvokeC(vals_5887, "reduce", ref _mc5903[728], Fn((V _arrowThis5946, int _argc5938, V a_5944, V q_5945, V _a5942, V _a5943, V[] _rest5939) => {
return Add(a_5944, GetI(q_5945, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(vals_5887)));
n_5890 = GetLen(tips_5886);
th_5891 = InvokeC(tips_5886, "map", ref _mc5903[729], Fn((V _arrowThis5954, int _argc5947, V q_5953, V _a5950, V _a5951, V _a5952, V[] _rest5948) => {
return GetI(q_5953, 0);
}, 1, "", true));
list_5892 = Arr();
InvokeC(Arr(Arr(((V)(90D)), ((V)(1D)), ((V)(0D))), Arr(((V)(58D)), ((V)(0.8)), ((V)(0.5))), Arr(((V)(28D)), ((V)(0.45)), ((V)(0D)))), "forEach", ref _mc5903[731], Fn((V _arrowThis5968, int _argc5955, V _a5957, V _a5958, V _a5959, V _a5960, V[] _rest5956) => {
MC[] _mc5972 = _mc;
double m_5969 = 0;
V tq_5963 = default;
V f_5965 = default;
V off_5967 = default;
{ V _t5961 = ListOf(_a5957);
{ V _t5962 = GetIdx(_t5961, 0D);
tq_5963 = _t5962; }
{ V _t5964 = GetIdx(_t5961, 1D);
f_5965 = _t5964; }
{ V _t5966 = GetIdx(_t5961, 2D);
off_5967 = _t5966; }
}
m_5969 = Max(3D, Round((ToNum(n_5890) * ToNum(f_5965))));
{
double k_5970 = 0;
k_5970 = 0D;
while (true) {
if (!((k_5970 < m_5969))) break;
PushC(list_5892, ref _mc5972[730], Lit(ref _sh[144], _ln[144], ((V)((ToNum(tq_5963) * D2R_11))), Add(((V)(((ToNum(Add(((V)(k_5970)), off_5967)) / m_5969) * TAU_12))), (SEqN(f_5965, 1D) ? GetI(th_5891, 0) : ((V)(0D))))));
k_5970++;
}
}
return default;
}, 1, "", true));
PushC(list_5892, ref _mc5903[732], Lit(ref _sh[145], _ln[145], ((V)(0D)), ((V)(0D))));
return Lit(ref _sh[146], _ln[146], C_5883, ((V)(rt_5888)), ((V)(rb_5889)), ((V)(((rb_5889 * FdLibm.Sin((System.Math.PI / ToNum(n_5890)))) * 1.05))), list_5892);
return default;
}, 0, "", true), V.Undef) : V.Null), InvokeC((GetC(D_5376, "headExtra", ref _ic5384[3233]) is var _t5983 && Truthy(_t5983) ? _t5983 : Arr()), "map", ref _mc5389[733], Fn((V _arrowThis5981, int _argc5974, V h_5980, V _a5977, V _a5978, V _a5979, V[] _rest5975) => {
IC[] _ic5982 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_5980, "d", ref _ic5982[3232]));
}, 1, "", true)), InvokeC((GetC(D_5376, "crown", ref _ic5384[3235]) is var _t5993 && Truthy(_t5993) ? _t5993 : Arr()), "map", ref _mc5389[734], Fn((V _arrowThis5991, int _argc5984, V h_5990, V _a5987, V _a5988, V _a5989, V[] _rest5985) => {
IC[] _ic5992 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_5990, "d", ref _ic5992[3234]));
}, 1, "", true)), InvokeC((GetC(D_5376, "pup", ref _ic5384[3237]) is var _t6003 && Truthy(_t6003) ? _t6003 : Arr()), "map", ref _mc5389[735], Fn((V _arrowThis6001, int _argc5994, V h_6000, V _a5997, V _a5998, V _a5999, V[] _rest5995) => {
IC[] _ic6002 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_6000, "d", ref _ic6002[3236]));
}, 1, "", true)), (SEq(GetC(D_5376, "nose", ref _ic5384[3239]), V.Null) ? Arr() : CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread((GetC(D_5376, "nose", ref _ic5384[3238]) is var _t6004 && Truthy(_t6004) ? _t6004 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))))).Add(((V)(0D))).Add(((V)(8D))).V)), (Truthy(GetC(D_5376, "noseHL", ref _ic5384[3241])) ? CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread(GetC(D_5376, "noseHL", ref _ic5384[3240])).Add(((V)(0D))).Add(((V)(6D))).V) : V.Null), (Truthy(GetC(D_5376, "bellyD", ref _ic5384[3249])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5376, "bellyD", ref _ic5384[3242]), "d", ref _ic5384[3243])) : (Truthy(GetC(D_5376, "belly", ref _ic5384[3248])) ? Call(ellS_27, V.Undef, GetI(GetC(D_5376, "belly", ref _ic5384[3244]), 0), GetI(GetC(D_5376, "belly", ref _ic5384[3245]), 1), GetI(GetC(D_5376, "belly", ref _ic5384[3246]), 2), GetI(GetC(D_5376, "belly", ref _ic5384[3247]), 3), ((V)(0D)), ((V)(12D))) : V.Null)), (Truthy(GetC(D_5376, "collar", ref _ic5384[3252])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5376, "collar", ref _ic5384[3250]), "d", ref _ic5384[3251])) : V.Null), InvokeC((GetC(D_5376, "faceExtra", ref _ic5384[3254]) is var _t6014 && Truthy(_t6014) ? _t6014 : Arr()), "map", ref _mc5389[736], Fn((V _arrowThis6012, int _argc6005, V fe_6011, V _a6008, V _a6009, V _a6010, V[] _rest6006) => {
IC[] _ic6013 = _ic;
return Call(parsePath_26, V.Undef, GetC(fe_6011, "d", ref _ic6013[3253]));
}, 1, "", true)), InvokeC((GetC(D_5376, "faceExtra", ref _ic5384[3262]) is var _t6049 && Truthy(_t6049) ? _t6049 : Arr()), "map", ref _mc5389[739], Fn((V _arrowThis6022, int _argc6015, V fe_6021, V _a6018, V _a6019, V _a6020, V[] _rest6016) => {
MC[] _mc6039 = _mc;
IC[] _ic6038 = _ic;
V P_6023 = default;
V hx_6024 = default;
V hy_6025 = default;
V rx_6026 = default;
V ry_6027 = default;
P_6023 = InvokeC(Call(parsePath_26, V.Undef, GetC(fe_6021, "d", ref _ic6038[3256])), "flatMap", ref _mc6039[737], Fn((V _arrowThis6035, int _argc6028, V g_6034, V _a6031, V _a6032, V _a6033, V[] _rest6029) => {
IC[] _ic6036 = _ic;
return (GetC(g_6034, "p", ref _ic6036[3255]) is var _t6037 && Truthy(_t6037) ? _t6037 : Arr());
}, 1, "", true));
hx_6024 = GetI(GetC(D_5376, "head", ref _ic6038[3257]), 0);
hy_6025 = GetI(GetC(D_5376, "head", ref _ic6038[3258]), 1);
rx_6026 = GetI(GetC(D_5376, "head", ref _ic6038[3259]), 2);
ry_6027 = (GetI(GetC(D_5376, "head", ref _ic6038[3260]), 3) is var _t6040 && Truthy(_t6040) ? _t6040 : GetI(GetC(D_5376, "head", ref _ic6038[3261]), 2));
return InvokeC(P_6023, "some", ref _mc6039[738], Fn((V _arrowThis6048, int _argc6041, V p_6047, V _a6044, V _a6045, V _a6046, V[] _rest6042) => {
return (((Pow(((ToNum(GetI(p_6047, 0)) - ToNum(hx_6024)) / ToNum(rx_6026)), 2D) + Pow(((ToNum(GetI(p_6047, 1)) - ToNum(hy_6025)) / ToNum(ry_6027)), 2D)) > 0.8) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true)), InvokeC((GetC(D_5376, "faceExtra", ref _ic5384[3265]) is var _t6089 && Truthy(_t6089) ? _t6089 : Arr()), "map", ref _mc5389[743], FnTup((V _arrowThis6057, int _argc6050, V fe_6056, V _a6053, V _a6054, V _a6055, V[] _rest6051) => {
MC[] _mc6070 = _mc;
IC[] _ic6069 = _ic;
V P_6058 = default;
P_6058 = InvokeC(Call(parsePath_26, V.Undef, GetC(fe_6056, "d", ref _ic6069[3264])), "flatMap", ref _mc6070[740], Fn((V _arrowThis6066, int _argc6059, V g_6065, V _a6062, V _a6063, V _a6064, V[] _rest6060) => {
IC[] _ic6067 = _ic;
return (GetC(g_6065, "p", ref _ic6067[3263]) is var _t6068 && Truthy(_t6068) ? _t6068 : Arr());
}, 1, "", true));
return new Tup(((V)((ToNum(InvokeC(P_6058, "reduce", ref _mc6070[741], Fn((V _arrowThis6079, int _argc6071, V a_6077, V p_6078, V _a6075, V _a6076, V[] _rest6072) => {
return Add(a_6077, GetI(p_6078, 0));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_6058))))), ((V)((ToNum(InvokeC(P_6058, "reduce", ref _mc6070[742], Fn((V _arrowThis6088, int _argc6080, V a_6086, V p_6087, V _a6084, V _a6085, V[] _rest6081) => {
return Add(a_6086, GetI(p_6087, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_6058))))));
return default;
}, 1, "", true)), InvokeC(GetC(D_5376, "feet", ref _ic5384[3266]), "map", ref _mc5389[744], Fn((V _arrowThis6101, int _argc6090, V _a6092, V _a6093, V _a6094, V _a6095, V[] _rest6091) => {
V x_6098 = default;
V y_6100 = default;
{ V _t6096 = ListOf(_a6092);
{ V _t6097 = GetIdx(_t6096, 0D);
x_6098 = _t6097; }
{ V _t6099 = GetIdx(_t6096, 1D);
y_6100 = _t6099; }
}
return Lit(ref _sh[147], _ln[147], x_6098, y_6100);
}, 1, "", true)), (Truthy(GetC(D_5376, "web", ref _ic5384[3269])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5376, "web", ref _ic5384[3267]), "d", ref _ic5384[3268])) : V.Null), (Truthy(GetC(D_5376, "wing", ref _ic5384[3272])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5376, "wing", ref _ic5384[3270]), "d", ref _ic5384[3271])) : V.Null), (Truthy((GetC(D_5376, "wing", ref _ic5384[3275]) is var _t6102 && !Truthy(_t6102) ? _t6102 : GetC(GetC(D_5376, "wing", ref _ic5384[3276]), "f", ref _ic5384[3277]))) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5376, "wing", ref _ic5384[3273]), "f", ref _ic5384[3274])) : V.Null), (Truthy((GetC(D_5376, "web", ref _ic5384[3280]) is var _t6103 && !Truthy(_t6103) ? _t6103 : GetC(GetC(D_5376, "web", ref _ic5384[3281]), "toes", ref _ic5384[3282]))) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5376, "web", ref _ic5384[3278]), "toes", ref _ic5384[3279])) : V.Null), InvokeC(GetC(D_5376, "ears", ref _ic5384[3292]), "map", ref _mc5389[745], Fn((V _arrowThis6111, int _argc6104, V e_6110, V _a6107, V _a6108, V _a6109, V[] _rest6105) => {
IC[] _ic6116 = _ic;
double vx_6112 = 0;
double vy_6113 = 0;
double len_6114 = 0;
V q_6115 = default;
vx_6112 = (ToNum(GetI(GetC(e_6110, "tip", ref _ic6116[3283]), 0)) - ToNum(GetI(GetC(e_6110, "pivot", ref _ic6116[3284]), 0)));
vy_6113 = (ToNum(GetI(GetC(e_6110, "tip", ref _ic6116[3285]), 1)) - ToNum(GetI(GetC(e_6110, "pivot", ref _ic6116[3286]), 1)));
len_6114 = Hypot(vx_6112, vy_6113);
q_6115 = Object_assign(NewObj(0).V, e_6110, Lit(ref _sh[148], _ln[148], Call(parsePath_26, V.Undef, GetC(e_6110, "d", ref _ic6116[3287])), (Truthy(GetC(e_6110, "inner", ref _ic6116[3289])) ? Call(parsePath_26, V.Undef, GetC(e_6110, "inner", ref _ic6116[3288])) : V.Null), ((V)((vx_6112 / len_6114))), ((V)((vy_6113 / len_6114))), ((V)(len_6114))));
SetC(q_6115, "S", Call(earSec_39, V.Undef, q_6115, Call(flat_34, V.Undef, GetC(q_6115, "o", ref _ic6116[3290]), ((V)(14D)))), ref _ic6116[3291]);
return q_6115;
return default;
}, 1, "", true)), InvokeC(GetC(D_5376, "arms", ref _ic5384[3298]), "map", ref _mc5389[746], Fn((V _arrowThis6124, int _argc6117, V a_6123, V _a6120, V _a6121, V _a6122, V[] _rest6118) => {
IC[] _ic6125 = _ic;
return Object_assign(NewObj(0).V, a_6123, Lit(ref _sh[149], _ln[149], Call(ellS_27, V.Undef, GetI(GetC(a_6123, "e", ref _ic6125[3293]), 0), GetI(GetC(a_6123, "e", ref _ic6125[3294]), 1), GetI(GetC(a_6123, "e", ref _ic6125[3295]), 2), GetI(GetC(a_6123, "e", ref _ic6125[3296]), 3), GetI(GetC(a_6123, "e", ref _ic6125[3297]), 4), ((V)(8D)))));
}, 1, "", true)), (Truthy((GetC(D_5376, "tail3", ref _ic5384[3302]) is var _t6198 && !Truthy(_t6198) ? _t6198 : (GtN(GetLen(GetC(D_5376, "tail3", ref _ic5384[3303])), 4D) ? V.True : V.False))) ? Call(Fn((V _arrowThis6132, int _argc6126, V _a6128, V _a6129, V _a6130, V _a6131, V[] _rest6127) => {
IC[] _ic6137 = _ic;
V Q_6133 = default;
double m_6134 = 0;
double n_6135 = 0;
V cr_6136 = default;
Q_6133 = GetC(D_5376, "tail3", ref _ic6137[3299]);
m_6134 = (ToNum(GetLen(Q_6133)) - 1D);
n_6135 = (m_6134 * 4D);
cr_6136 = Fn((V _arrowThis6149, int _argc6138, V p0_6144, V p1_6145, V p2_6146, V p3_6147, V[] _rest6139) => {
V t_6148 = default;
t_6148 = (_argc6138 > 4 ? _rest6139[0] : V.Undef);
return ((V)((0.5 * ((((2D * ToNum(p1_6145)) + ((ToNum(p2_6146) - ToNum(p0_6144)) * ToNum(t_6148))) + ((((((2D * ToNum(p0_6144)) - (5D * ToNum(p1_6145))) + (4D * ToNum(p2_6146))) - ToNum(p3_6147)) * ToNum(t_6148)) * ToNum(t_6148))) + (((ToNum(Add(((V)((((3D * ToNum(p1_6145)) - ToNum(p0_6144)) - (3D * ToNum(p2_6146))))), p3_6147)) * ToNum(t_6148)) * ToNum(t_6148)) * ToNum(t_6148))))));
}, 5, "", true);
return Array_from(Lit(ref _sh[150], _ln[150], ((V)((n_6135 + 1D)))), Fn((V _arrowThis6158, int _argc6150, V __6156, V i_6157, V _a6154, V _a6155, V[] _rest6151) => {
double u_6159 = 0;
double j_6160 = 0;
double t_6161 = 0;
V A_6162 = default;
V B_6163 = default;
V C_6164 = default;
V E2_6165 = default;
u_6159 = Min((ToNum(i_6157) / 4D), (m_6134 - 0.000001));
j_6160 = System.Math.Floor(u_6159);
t_6161 = (u_6159 - j_6160);
A_6162 = GetIdx(Q_6133, Max(0D, (j_6160 - 1D)));
B_6163 = GetIdx(Q_6133, j_6160);
C_6164 = GetIdx(Q_6133, (j_6160 + 1D));
E2_6165 = GetIdx(Q_6133, Min(m_6134, (j_6160 + 2D)));
return Arr(Call(cr_6136, V.Undef, GetI(A_6162, 0), GetI(B_6163, 0), GetI(C_6164, 0), GetI(E2_6165, 0), ((V)(t_6161))), Call(cr_6136, V.Undef, GetI(A_6162, 1), GetI(B_6163, 1), GetI(C_6164, 1), GetI(E2_6165, 1), ((V)(t_6161))), ((V)((ToNum(i_6157) / n_6135))), Call(cr_6136, V.Undef, GetI(A_6162, 2), GetI(B_6163, 2), GetI(C_6164, 2), GetI(E2_6165, 2), ((V)(t_6161))));
return default;
}, 2, "", true));
return default;
}, 0, "", true), V.Undef) : (Truthy(GetC(D_5376, "tail3", ref _ic5384[3301])) ? Array_from(Lit(ref _sh[151], _ln[151], ((V)(16D))), Fn((V _arrowThis6174, int _argc6166, V __6172, V i_6173, V _a6170, V _a6171, V[] _rest6167) => {
IC[] _ic6181 = _ic;
double s_6175 = 0;
V a_6176 = default;
V b_6177 = default;
V c_6178 = default;
V d_6179 = default;
s_6175 = (ToNum(i_6173) / 15D);
{ V _t6180 = GetC(D_5376, "tail3", ref _ic6181[3300]);
{ V _t6182 = ListOf(_t6180);
{ V _t6183 = GetIdx(_t6182, 0D);
a_6176 = _t6183; }
{ V _t6184 = GetIdx(_t6182, 1D);
b_6177 = _t6184; }
{ V _t6185 = GetIdx(_t6182, 2D);
c_6178 = _t6185; }
{ V _t6186 = GetIdx(_t6182, 3D);
d_6179 = _t6186; }
} }
return Arr(Call(cub_5402, V.Undef, GetI(a_6176, 0), GetI(b_6177, 0), GetI(c_6178, 0), GetI(d_6179, 0), ((V)(s_6175))), Call(cub_5402, V.Undef, GetI(a_6176, 1), GetI(b_6177, 1), GetI(c_6178, 1), GetI(d_6179, 1), ((V)(s_6175))), ((V)(s_6175)), Call(cub_5402, V.Undef, GetI(a_6176, 2), GetI(b_6177, 2), GetI(c_6178, 2), GetI(d_6179, 2), ((V)(s_6175))));
return default;
}, 2, "", true)) : Array_from(Lit(ref _sh[152], _ln[152], ((V)(14D))), Fn((V _arrowThis6195, int _argc6187, V __6193, V i_6194, V _a6191, V _a6192, V[] _rest6188) => {
double s_6196 = 0;
double ins_6197 = 0;
s_6196 = (ToNum(i_6194) / 13D);
ins_6197 = ((1D - H417((s_6196 / 0.18))) * 3.2);
return Arr(((V)((ToNum(Call(cub_5402, V.Undef, GetI(t0_5398, 0), GetI(t1_5399, 0), GetI(t2_5400, 0), GetI(t3_5401, 0), ((V)(s_6196)))) - ins_6197))), Add(Call(cub_5402, V.Undef, GetI(t0_5398, 1), GetI(t1_5399, 1), GetI(t2_5400, 1), GetI(t3_5401, 1), ((V)(s_6196))), ((V)((ins_6197 * 0.25)))), ((V)(s_6196)), ((V)(((-9D) - (9D * Pow(s_6196, 0.9))))));
return default;
}, 2, "", true)))), Call(parsePath_26, V.Undef, GetC(D_5376, "stripes", ref _ic5384[3304])), Call(parsePath_26, V.Undef, GetC(D_5376, "back", ref _ic5384[3305])), InvokeC(GetC(D_5376, "whiskers", ref _ic5384[3306]), "map", ref _mc5389[747], parsePath_26), InvokeC((GetC(D_5376, "tufts", ref _ic5384[3308]) is var _t6208 && Truthy(_t6208) ? _t6208 : Arr()), "map", ref _mc5389[748], Fn((V _arrowThis6206, int _argc6199, V t_6205, V _a6202, V _a6203, V _a6204, V[] _rest6200) => {
IC[] _ic6207 = _ic;
return Call(parsePath_26, V.Undef, GetC(t_6205, "d", ref _ic6207[3307]));
}, 1, "", true)), InvokeC((GetC(D_5376, "crest", ref _ic5384[3310]) is var _t6218 && Truthy(_t6218) ? _t6218 : Arr()), "map", ref _mc5389[749], Fn((V _arrowThis6216, int _argc6209, V c_6215, V _a6212, V _a6213, V _a6214, V[] _rest6210) => {
IC[] _ic6217 = _ic;
return Call(parsePath_26, V.Undef, GetC(c_6215, "d", ref _ic6217[3309]));
}, 1, "", true))), ref _ic5384[3311]);
if (Truthy(((GetC(D_5376, "mane", ref _ic5384[3312]) is var _t6219 && !Truthy(_t6219) ? _t6219 : GetC(GetC(D_5376, "mane", ref _ic5384[3313]), "hog", ref _ic5384[3314])) is var _t6220 && !Truthy(_t6220) ? _t6220 : GetC(GetC(GetC(D_5376, "mane", ref _ic5384[3315]), "hog", ref _ic5384[3316]), "coat", ref _ic5384[3317])))) {
V K_6221 = default;
V CT_6222 = default;
V HF_6223 = default;
V sa_6224 = default;
V pool_6225 = default;
V mB_6226 = default;
V back_6227 = default;
V mBF_6228 = default;
V bodyF_6229 = default;
V mHF_6230 = default;
V headF_6231 = default;
K_6221 = SetC(GetC(I_5379, "RG", ref _ic5384[3318]), "coat", Call(coatBuild_74, V.Undef, D_5376), ref _ic5384[3319]);
CT_6222 = GetC(GetC(GetC(D_5376, "mane", ref _ic5384[3320]), "hog", ref _ic5384[3321]), "coat", ref _ic5384[3322]);
HF_6223 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5377).S(")").End()));
sa_6224 = Lit(ref _sh[154], _ln[154], HF_6223, ((GetC(CT_6222, "stroke", ref _ic5384[3323]) is var _t6232 && Truthy(_t6232) ? _t6232 : GetC(GetC(D_5376, "mane", ref _ic5384[3324]), "stroke", ref _ic5384[3325])) is var _t6233 && Truthy(_t6233) ? _t6233 : ((V)("none"))), (!GetC(CT_6222, "sw", ref _ic5384[3329]).IsNullish ? GetC(CT_6222, "sw", ref _ic5384[3326]) : (GetC(GetC(D_5376, "mane", ref _ic5384[3327]), "sw", ref _ic5384[3328]) is var _t6234 && Truthy(_t6234) ? _t6234 : ((V)(0D)))), ((V)("round")), ((V)("round")));
pool_6225 = Fn((V _arrowThis6243, int _argc6235, V par_6241, V n_6242, V _a6239, V _a6240, V[] _rest6236) => {
return Array_from(Lit(ref _sh[155], _ln[155], n_6242), Fn((V _arrowThis6250, int _argc6244, V _a6246, V _a6247, V _a6248, V _a6249, V[] _rest6245) => {
IC[] _ic6252 = _ic;
V g_6251 = default;
g_6251 = Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, par_6241);
Call(mk_40, V.Undef, ((V)("path")), sa_6224, g_6251);
Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[156], _ln[156], (GetC(CT_6222, "tip", ref _ic6252[3330]) is var _t6253 && Truthy(_t6253) ? _t6253 : ((V)("#f3e2c4"))), ((V)("none"))), g_6251);
return g_6251;
return default;
}, 0, "", true));
}, 2, "", true);
SetC(GetC(GetC(E_5395, "mane", ref _ic5384[3331]), "style", ref _ic5384[3332]), "display", ((V)("none")), ref _ic5384[3333]);
mB_6226 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[157], _ln[157], HF_6223), GetC(pg_5394, "mane", ref _ic5384[3334]));
back_6227 = Call(pool_6225, V.Undef, GetC(pg_5394, "mane", ref _ic5384[3335]), GetLen(GetC(K_6221, "sp", ref _ic5384[3336])));
mBF_6228 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[158], _ln[158], HF_6223), GetC(pg_5394, "coatB", ref _ic5384[3337]));
bodyF_6229 = Call(pool_6225, V.Undef, GetC(pg_5394, "coatB", ref _ic5384[3338]), GetC(K_6221, "nB", ref _ic5384[3339]));
mHF_6230 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[159], _ln[159], HF_6223), GetC(pg_5394, "maneF", ref _ic5384[3340]));
headF_6231 = Call(pool_6225, V.Undef, GetC(pg_5394, "maneF", ref _ic5384[3341]), GetC(K_6221, "nH", ref _ic5384[3342]));
SetC(E_5395, "coat", Lit(ref _sh[160], _ln[160], mB_6226, back_6227, mBF_6228, bodyF_6229, mHF_6230, headF_6231), ref _ic5384[3343]);
} else {
if (Truthy((GetC(D_5376, "mane", ref _ic5384[3344]) is var _t6254 && !Truthy(_t6254) ? _t6254 : GetC(GetC(D_5376, "mane", ref _ic5384[3345]), "hog", ref _ic5384[3346])))) {
V n_6255 = default;
V HF_6256 = default;
V sa_6257 = default;
V pool_6258 = default;
SetC(GetC(I_5379, "RG", ref _ic5384[3347]), "hog", Call(hogBuild_75, V.Undef, D_5376), ref _ic5384[3348]);
n_6255 = GetLen(GetC(GetC(GetC(I_5379, "RG", ref _ic5384[3349]), "hog", ref _ic5384[3350]), "sp", ref _ic5384[3351]));
HF_6256 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5377).S(")").End()));
sa_6257 = Lit(ref _sh[161], _ln[161], HF_6256, (GetC(GetC(D_5376, "mane", ref _ic5384[3352]), "stroke", ref _ic5384[3353]) is var _t6259 && Truthy(_t6259) ? _t6259 : ((V)("none"))), (GetC(GetC(D_5376, "mane", ref _ic5384[3354]), "sw", ref _ic5384[3355]) is var _t6260 && Truthy(_t6260) ? _t6260 : ((V)(0D))), ((V)("round")), ((V)("round")));
pool_6258 = Fn((V _arrowThis6268, int _argc6261, V par_6267, V _a6264, V _a6265, V _a6266, V[] _rest6262) => {
return Array_from(Lit(ref _sh[162], _ln[162], n_6255), Fn((V _arrowThis6275, int _argc6269, V _a6271, V _a6272, V _a6273, V _a6274, V[] _rest6270) => {
return Call(mk_40, V.Undef, ((V)("path")), sa_6257, par_6267);
}, 0, "", true));
}, 1, "", true);
SetC(GetC(GetC(E_5395, "mane", ref _ic5384[3356]), "style", ref _ic5384[3357]), "display", ((V)("none")), ref _ic5384[3358]);
SetC(E_5395, "hog", Lit(ref _sh[165], _ln[165], Call(pool_6258, V.Undef, GetC(pg_5394, "mane", ref _ic5384[3359])), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[163], _ln[163], HF_6256), GetC(pg_5394, "mane", ref _ic5384[3360])), Call(pool_6258, V.Undef, GetC(pg_5394, "mane", ref _ic5384[3361])), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[164], _ln[164], HF_6256), GetC(pg_5394, "maneF", ref _ic5384[3362])), Call(pool_6258, V.Undef, GetC(pg_5394, "maneF", ref _ic5384[3363]))), ref _ic5384[3364]);
}
}
}
loc_5382 = Fn((V _arrowThis6283, int _argc6276, V e_6282, V _a6279, V _a6280, V _a6281, V[] _rest6277) => {
MC[] _mc6285 = _mc;
IC[] _ic6286 = _ic;
V r_6284 = default;
r_6284 = InvokeC(wrap_5380, "getBoundingClientRect", ref _mc6285[750]);
return Lit(ref _sh[166], _ln[166], r_6284, ((V)((((ToNum(GetC(e_6282, "clientX", ref _ic6286[3365])) - ToNum(GetC(r_6284, "left", ref _ic6286[3366]))) / ToNum(GetC(r_6284, "width", ref _ic6286[3367]))) * 100D))), ((V)((((ToNum(GetC(e_6282, "clientY", ref _ic6286[3368])) - ToNum(GetC(r_6284, "top", ref _ic6286[3369]))) / ToNum(GetC(r_6284, "height", ref _ic6286[3370]))) * 100D))));
return default;
}, 1, "", true);
InvokeC(wrap_5380, "addEventListener", ref _mc5389[751], ((V)("pointermove")), Fn((V _arrowThis6294, int _argc6287, V e_6293, V _a6290, V _a6291, V _a6292, V[] _rest6288) => {
IC[] _ic6296 = _ic;
V p_6295 = default;
p_6295 = Call(loc_5382, V.Undef, e_6293);
SetC(I_5379, "ptr", Lit(ref _sh[167], _ln[167], ((V)(H419(((ToNum(GetC(p_6295, "x", ref _ic6296[3371])) - 50D) / 42D), (-1D), 1D))), ((V)(H419(((ToNum(GetC(p_6295, "y", ref _ic6296[3372])) - 46D) / 42D), (-1D), 1D)))), ref _ic6296[3373]);
if (Truthy(GetC(I_5379, "down", ref _ic6296[3374]))) {
double dx_6297 = 0;
dx_6297 = (ToNum(GetC(e_6293, "clientX", ref _ic6296[3375])) - ToNum(GetC(GetC(I_5379, "down", ref _ic6296[3376]), "cx", ref _ic6296[3377])));
if (((!(Truthy(GetC(I_5379, "drag", ref _ic6296[3378]))) && !(Truthy(GetC(I_5379, "press", ref _ic6296[3379])))) && (System.Math.Abs(dx_6297) > 10D))) {
SetC(I_5379, "drag", (true ? V.True : V.False), ref _ic6296[3380]);
Call(GV("clearTimeout", ref _ic6296[3383]), V.Undef, GetC(I_5379, "ht", ref _ic6296[3382]));
SetC(I_5379, "spinTw", V.Null, ref _ic6296[3384]);
SetC(I_5379, "spin0", GetC(I_5379, "spinOff", ref _ic6296[3385]), ref _ic6296[3386]);
}
if (Truthy(GetC(I_5379, "drag", ref _ic6296[3387]))) {
SetC(I_5379, "spinOff", Add(GetC(I_5379, "spin0", ref _ic6296[3388]), ((V)(((dx_6297 / ToNum(GetC(GetC(p_6295, "r", ref _ic6296[3389]), "width", ref _ic6296[3390]))) * 360D)))), ref _ic6296[3391]);
}
}
return default;
}, 1, "", true));
InvokeC(wrap_5380, "addEventListener", ref _mc5389[752], ((V)("pointerleave")), Fn((V _arrowThis6304, int _argc6298, V _a6300, V _a6301, V _a6302, V _a6303, V[] _rest6299) => {
IC[] _ic6305 = _ic;
SetC(I_5379, "ptr", V.Null, ref _ic6305[3392]);
return default;
}, 0, "", true));
InvokeC(wrap_5380, "addEventListener", ref _mc5389[757], ((V)("pointerdown")), Fn((V _arrowThis6313, int _argc6306, V e_6312, V _a6309, V _a6310, V _a6311, V[] _rest6307) => {
MC[] _mc6317 = _mc;
IC[] _ic6316 = _ic;
V p_6314 = default;
V n_6315 = default;
try {
InvokeC(wrap_5380, "setPointerCapture", ref _mc6317[753], GetC(e_6312, "pointerId", ref _ic6316[3393]));
} catch (System.Exception _ex6318) {
V x_6319 = default;
x_6319 = Caught(_ex6318);

}
p_6314 = Call(loc_5382, V.Undef, e_6312);
n_6315 = InvokeC(GV("performance", ref _ic6316[3394]), "now", ref _mc6317[754]);
if (!SEqS(GetC(GetC(I_5379, "cur", ref _ic6316[3395]), "name", ref _ic6316[3396]), "idle")) {
Call(setState_53, V.Undef, I_5379, ((V)("idle")), n_6315);
}
SetC(I_5379, "down", Lit(ref _sh[168], _ln[168], GetC(e_6312, "clientX", ref _ic6316[3397]), GetC(p_6314, "x", ref _ic6316[3398]), GetC(p_6314, "y", ref _ic6316[3399])), ref _ic6316[3400]);
SetC(I_5379, "drag", (false ? V.True : V.False), ref _ic6316[3401]);
Call(GV("clearTimeout", ref _ic6316[3404]), V.Undef, GetC(I_5379, "ht", ref _ic6316[3403]));
SetC(I_5379, "ht", Call(GV("setTimeout", ref _ic6316[3441]), V.Undef, Fn((V _arrowThis6338, int _argc6332, V _a6334, V _a6335, V _a6336, V _a6337, V[] _rest6333) => {
MC[] _mc6341 = _mc;
IC[] _ic6339 = _ic;
if (Truthy((GetC(I_5379, "down", ref _ic6339[3423]) is var _t6340 && !Truthy(_t6340) ? _t6340 : (!(Truthy(GetC(I_5379, "drag", ref _ic6339[3424]))) ? V.True : V.False)))) {
V hn_6329 = default;
SetC(I_5379, "press", (true ? V.True : V.False), ref _ic6339[3425]);
SetC(I_5379, "pressT", InvokeC(GV("performance", ref _ic6339[3426]), "now", ref _mc6341[756]), ref _ic6339[3427]);
hn_6329 = ((V)(JsStrBuf.Begin().S("hold_").V(Call(region_56, V.Undef, I_5379, GetC(GetC(I_5379, "down", ref _ic6339[3428]), "x", ref _ic6339[3429]), GetC(GetC(I_5379, "down", ref _ic6339[3430]), "y", ref _ic6339[3431]))).End()));
if (Truthy((GetC(I_5379, "key", ref _ic6339[3432]) is var _t6342 && !Truthy(_t6342) ? _t6342 : GetK(STATES_46, ((V)(JsStrBuf.Begin().V(hn_6329).S("@").V(GetC(I_5379, "key", ref _ic6339[3433])).End())))))) {
Call(setState_53, V.Undef, I_5379, hn_6329, GetC(I_5379, "pressT", ref _ic6339[3434]));
SetC(I_5379, "holdOn", (true ? V.True : V.False), ref _ic6339[3435]);
SetC(I_5379, "prsAt", Arr(GetC(GetC(I_5379, "down", ref _ic6339[3436]), "x", ref _ic6339[3437]), GetC(GetC(I_5379, "down", ref _ic6339[3438]), "y", ref _ic6339[3439])), ref _ic6339[3440]);
}
}
return default;
}, 0, "", true), ((V)(170D))), ref _ic6316[3442]);
return default;
}, 1, "", true));
up_5383 = Fn((V _arrowThis6349, int _argc6343, V _a6345, V _a6346, V _a6347, V _a6348, V[] _rest6344) => {
MC[] _mc6352 = _mc;
IC[] _ic6351 = _ic;
V n_6350 = default;
if (!(Truthy(GetC(I_5379, "down", ref _ic6351[3443])))) {
return default;
}
Call(GV("clearTimeout", ref _ic6351[3446]), V.Undef, GetC(I_5379, "ht", ref _ic6351[3445]));
n_6350 = InvokeC(GV("performance", ref _ic6351[3447]), "now", ref _mc6352[758]);
if (Truthy(GetC(I_5379, "drag", ref _ic6351[3448]))) {
SetC(I_5379, "spinTw", Lit(ref _sh[169], _ln[169], GetC(I_5379, "spinOff", ref _ic6351[3449]), ((V)((Round((ToNum(GetC(I_5379, "spinOff", ref _ic6351[3450])) / 360D)) * 360D))), n_6350, ((V)(650D))), ref _ic6351[3451]);
} else {
if (Truthy((GetC(I_5379, "press", ref _ic6351[3452]) is var _t6353 && !Truthy(_t6353) ? _t6353 : GetC(I_5379, "holdOn", ref _ic6351[3453])))) {
V st_6354 = default;
SetC(I_5379, "press", (false ? V.True : V.False), ref _ic6351[3454]);
SetC(I_5379, "holdOn", (false ? V.True : V.False), ref _ic6351[3455]);
st_6354 = ((GetC(I_5379, "key", ref _ic6351[3456]) is var _t6355 && !Truthy(_t6355) ? _t6355 : GetK(STATES_46, ((V)(JsStrBuf.Begin().V(GetC(GetC(I_5379, "cur", ref _ic6351[3457]), "name", ref _ic6351[3458])).S("@").V(GetC(I_5379, "key", ref _ic6351[3459])).End())))) is var _t6356 && Truthy(_t6356) ? _t6356 : GetK(STATES_46, GetC(GetC(I_5379, "cur", ref _ic6351[3460]), "name", ref _ic6351[3461])));
if (Truthy((st_6354 is var _t6357 && !Truthy(_t6357) ? _t6357 : GetC(st_6354, "hold", ref _ic6351[3462])))) {
SetC(I_5379, "prev", Lit(ref _sh[170], _ln[170], GetC(I_5379, "lastP", ref _ic6351[3463])), ref _ic6351[3464]);
SetC(I_5379, "bt0", n_6350, ref _ic6351[3465]);
SetC(I_5379, "bd", ((V)(160D)), ref _ic6351[3466]);
SetC(GetC(I_5379, "cur", ref _ic6351[3468]), "t0", ((V)((ToNum(n_6350) - ToNum(GetI(GetC(st_6354, "hold", ref _ic6351[3467]), 1))))), ref _ic6351[3469]);
InvokeC((GetC(st_6354, "ev", ref _ic6351[3472]) is var _t6368 && Truthy(_t6368) ? _t6368 : Arr()), "forEach", ref _mc6352[759], Fn((V _arrowThis6366, int _argc6358, V e_6364, V i_6365, V _a6362, V _a6363, V[] _rest6359) => {
IC[] _ic6367 = _ic;
if (Lt(GetI(e_6364, 0), GetI(GetC(st_6354, "hold", ref _ic6367[3470]), 1))) {
SetK(GetC(I_5379, "evF", ref _ic6367[3471]), i_6365, ((V)(1D)));
}
return default;
}, 2, "", true));
SetC(I_5379, "emL", NewObj(0).V, ref _ic6351[3473]);
}
} else {
if (Truthy(GetC(I_5379, "press", ref _ic6351[3474]))) {
V RS_6369 = default;
SetC(I_5379, "press", (false ? V.True : V.False), ref _ic6351[3475]);
RS_6369 = ((GetC(I_5379, "key", ref _ic6351[3476]) is var _t6370 && !Truthy(_t6370) ? _t6370 : GetK(REL_110, GetC(I_5379, "key", ref _ic6351[3477]))) is var _t6371 && Truthy(_t6371) ? _t6371 : RELEASE_47);
PushC(GetC(I_5379, "shots", ref _ic6351[3478]), ref _mc6352[760], Lit(ref _sh[171], _ln[171], RS_6369, n_6350));
InvokeC((GetC(RS_6369, "em", ref _ic6351[3479]) is var _t6380 && Truthy(_t6380) ? _t6380 : Arr()), "forEach", ref _mc6352[761], Fn((V _arrowThis6379, int _argc6372, V m_6378, V _a6375, V _a6376, V _a6377, V[] _rest6373) => {
return Call(emit_59, V.Undef, I_5379, GetI(m_6378, 0), GetI(m_6378, 1), GetI(m_6378, 2));
}, 1, "", true));
} else {
V nm_6381 = default;
nm_6381 = ((V)(JsStrBuf.Begin().S("poke_").V(Call(region_56, V.Undef, I_5379, GetC(GetC(I_5379, "down", ref _ic6351[3480]), "x", ref _ic6351[3481]), GetC(GetC(I_5379, "down", ref _ic6351[3482]), "y", ref _ic6351[3483]))).End()));
PushC(GetC(I_5379, "shots", ref _ic6351[3488]), ref _mc6352[762], Lit(ref _sh[172], _ln[172], DENT_52, n_6350, GetC(GetC(I_5379, "down", ref _ic6351[3484]), "x", ref _ic6351[3485]), GetC(GetC(I_5379, "down", ref _ic6351[3486]), "y", ref _ic6351[3487])));
if (Truthy(GetK(STATES_46, nm_6381))) {
V tp_6382 = default;
tp_6382 = GetC(GetK(STATES_46, nm_6381), "tap", ref _ic6351[3489]);
SetC(GetK(STATES_46, nm_6381), "tap", V.Null, ref _ic6351[3490]);
Call(setState_53, V.Undef, I_5379, nm_6381, n_6350);
SetC(GetK(STATES_46, nm_6381), "tap", tp_6382, ref _ic6351[3491]);
} else {
Call(poke_55, V.Undef, I_5379, GetC(GetC(I_5379, "down", ref _ic6351[3492]), "x", ref _ic6351[3493]), GetC(GetC(I_5379, "down", ref _ic6351[3494]), "y", ref _ic6351[3495]), n_6350);
}
}
}
}
SetC(I_5379, "down", V.Null, ref _ic6351[3496]);
SetC(I_5379, "drag", (false ? V.True : V.False), ref _ic6351[3497]);
return default;
}, 0, "", true);
InvokeC(wrap_5380, "addEventListener", ref _mc5389[763], ((V)("pointerup")), up_5383);
InvokeC(wrap_5380, "addEventListener", ref _mc5389[764], ((V)("pointercancel")), up_5383);
InvokeC(ALL_76, "add", ref _mc5389[765], I_5379);
Call(applyLook_97, V.Undef, I_5379);
Call(kick_81, V.Undef);
Call(tick_67, V.Undef, I_5379, now_5378, ((V)(0.016)));
return SetC(GetC(GV("window", ref _ic5384[3514]), "RiveRig", ref _ic5384[3515]), "_last", NewObj(7).Put("play", Fn((V _arrowThis6390, int _argc6383, V n_6389, V _a6386, V _a6387, V _a6388, V[] _rest6384) => {
MC[] _mc6392 = _mc;
IC[] _ic6391 = _ic;
return Call(setState_53, V.Undef, I_5379, n_6389, InvokeC(GV("performance", ref _ic6391[3498]), "now", ref _mc6392[766]));
}, 1, "play", true)).Put("ext", Fn((V _arrowThis6400, int _argc6393, V o_6399, V _a6396, V _a6397, V _a6398, V[] _rest6394) => {
IC[] _ic6401 = _ic;
SetC(I_5379, "ext", o_6399, ref _ic6401[3499]);
return default;
}, 1, "ext", true)).Put("light", Fn((V _arrowThis6409, int _argc6402, V L_6408, V _a6405, V _a6406, V _a6407, V[] _rest6403) => {
MC[] _mc6412 = _mc;
IC[] _ic6411 = _ic;
SetC(I_5379, "sceneL", (L_6408 is var _t6410 && Truthy(_t6410) ? _t6410 : V.Null), ref _ic6411[3500]);
Call(applyLook_97, V.Undef, I_5379);
Call(tick_67, V.Undef, I_5379, InvokeC(GV("performance", ref _ic6411[3501]), "now", ref _mc6412[767]), ((V)(0.016)));
return default;
}, 1, "light", true)).Put("destroy", Fn((V _arrowThis6419, int _argc6413, V _a6415, V _a6416, V _a6417, V _a6418, V[] _rest6414) => {
MC[] _mc6420 = _mc;
IC[] _ic6421 = _ic;
InvokeC(ALL_76, "delete", ref _mc6420[768], I_5379);
Call(GV("clearTimeout", ref _ic6421[3504]), V.Undef, GetC(I_5379, "ht", ref _ic6421[3503]));
SetC(host_5372, "innerHTML", ((V)("")), ref _ic6421[3505]);
return default;
}, 0, "destroy", true)).Put("_pose", Fn((V _arrowThis6430, int _argc6422, V name_6428, V t_6429, V _a6426, V _a6427, V[] _rest6423) => {
MC[] _mc6433 = _mc;
IC[] _ic6432 = _ic;
V n_6431 = default;
n_6431 = InvokeC(GV("performance", ref _ic6432[3506]), "now", ref _mc6433[769]);
SetC(I_5379, "cur", Lit(ref _sh[173], _ln[173], name_6428, ((V)((ToNum(n_6431) - ToNum(t_6429))))), ref _ic6432[3507]);
SetC(I_5379, "prev", V.Null, ref _ic6432[3508]);
SetC(I_5379, "shots", Arr(), ref _ic6432[3509]);
SetC(GetC(I_5379, "flw", ref _ic6432[3510]), "v", ((V)(0D)), ref _ic6432[3511]);
Call(tick_67, V.Undef, I_5379, n_6431, ((V)(0.016)));
return default;
}, 2, "_pose", true)).Getter("state", Fn((V _self6434, int _argc6435, V _a6437, V _a6438, V _a6439, V _a6440, V[] _rest6436) => {
IC[] _ic6441 = _ic;
if (_self6434.IsNullish) _self6434 = GlobalV;
return GetC(GetC(I_5379, "cur", ref _ic6441[3512]), "name", ref _ic6441[3513]);
return default;
}, 0, "state", false)).Put("_I", I_5379).V, ref _ic5384[3516]);
return default;
}, 3, "mount", false);
if (Truthy(GetC(GV("window", ref _ic6442[3517]), "RiveRig", ref _ic6442[3518]))) {
return default;
}
FAB_8 = V.Null;
NS_10 = ((V)("http://www.w3.org/2000/svg"));
D2R_11 = (System.Math.PI / 180D);
TAU_12 = (System.Math.PI * 2D);
clamp_13 = KnownFn(Fn((V _arrowThis6449, int _argc6443, V v_422, V a_420, V b_421, V _a6448, V[] _rest6444) => {
return ((V)(Max(ToNum(a_420), Min(ToNum(b_421), ToNum(v_422)))));
}, 3, "", true), 1);
r2_14 = KnownFn(Fn((V _arrowThis6456, int _argc6450, V n_424, V _a6453, V _a6454, V _a6455, V[] _rest6451) => {
return ((V)((Round((ToNum(n_424) * 100D)) / 100D)));
}, 1, "", true), 3);
lerp_15 = KnownFn(Fn((V _arrowThis6463, int _argc6457, V a_2416, V b_2417, V t_2418, V _a6462, V[] _rest6458) => {
return Add(a_2416, ((V)(((ToNum(b_2417) - ToNum(a_2416)) * ToNum(t_2418)))));
}, 3, "", true), 4);
SM_16 = KnownFn(Fn((V _arrowThis6470, int _argc6464, V x_418, V _a6467, V _a6468, V _a6469, V[] _rest6465) => {
x_418 = ((V)(H419(ToNum(x_418), 0D, 1D)));
return ((V)(((ToNum(x_418) * ToNum(x_418)) * (3D - (2D * ToNum(x_418))))));
return default;
}, 1, "", true), 2);
XBATH_OFF_17 = Lit(ref _sh[174], _ln[174], ((V)(1D)), ((V)(1D)), ((V)(1D)));
extOn_18 = Fn((V _arrowThis6478, int _argc6471, V n0_6477, V _a6474, V _a6475, V _a6476, V[] _rest6472) => {
MC[] _mc6481 = _mc;
V n_6479 = default;
n_6479 = GetI(InvokeC(((V)(ToStrS((n0_6477 is var _t6480 && Truthy(_t6480) ? _t6480 : ((V)("")))))), "split", ref _mc6481[770], ((V)("@"))), 0);
return ((!(!(Truthy(n_6479))) ? V.True : V.False) is var _t6486 && !Truthy(_t6486) ? _t6486 : ((InvokeC(NewRegExp(RX8, "^(poke|hold)(_|$)", ""), "test", ref _mc6481[771], n_6479) is var _t6483 && Truthy(_t6483) ? _t6483 : (InvokeC(NewRegExp(RX9, "^bath_", ""), "test", ref _mc6481[772], n_6479) is var _t6482 && !Truthy(_t6482) ? _t6482 : (!(Truthy(GetK(XBATH_OFF_17, n_6479))) ? V.True : V.False))) is var _t6485 && Truthy(_t6485) ? _t6485 : (InvokeC(NewRegExp(RX10, "^hf\\d+$", ""), "test", ref _mc6481[773], n_6479) is var _t6484 && !Truthy(_t6484) ? _t6484 : (!SEqS(n_6479, "hf3") ? V.True : V.False))));
return default;
}, 1, "", true);
noStrOf_19 = Fn((V _arrowThis6494, int _argc6487, V n_6493, V _a6490, V _a6491, V _a6492, V[] _rest6488) => {
return (!(Truthy(Call(extOn_18, V.Undef, n_6493))) ? V.True : V.False);
}, 1, "", true);
ARMX_20 = 0D;
JUMPY_21 = NewObj(0).V;
bez_22 = Fn((V _arrowThis6505, int _argc6495, V x1_6501, V y1_6502, V x2_6503, V y2_6504, V[] _rest6496) => {
double cx_6506 = 0;
double bx_6507 = 0;
double ax_6508 = 0;
double cy_6509 = 0;
double by_6510 = 0;
double ay_6511 = 0;
V X_6512 = default;
V dX_6513 = default;
V Y_6514 = default;
cx_6506 = (3D * ToNum(x1_6501));
bx_6507 = ((3D * (ToNum(x2_6503) - ToNum(x1_6501))) - cx_6506);
ax_6508 = ((1D - cx_6506) - bx_6507);
cy_6509 = (3D * ToNum(y1_6502));
by_6510 = ((3D * (ToNum(y2_6504) - ToNum(y1_6502))) - cy_6509);
ay_6511 = ((1D - cy_6509) - by_6510);
X_6512 = Fn((V _arrowThis6522, int _argc6515, V t_6521, V _a6518, V _a6519, V _a6520, V[] _rest6516) => {
return ((V)((((((ax_6508 * ToNum(t_6521)) + bx_6507) * ToNum(t_6521)) + cx_6506) * ToNum(t_6521))));
}, 1, "", true);
dX_6513 = Fn((V _arrowThis6530, int _argc6523, V t_6529, V _a6526, V _a6527, V _a6528, V[] _rest6524) => {
return ((V)((((((3D * ax_6508) * ToNum(t_6529)) + (2D * bx_6507)) * ToNum(t_6529)) + cx_6506)));
}, 1, "", true);
Y_6514 = Fn((V _arrowThis6538, int _argc6531, V t_6537, V _a6534, V _a6535, V _a6536, V[] _rest6532) => {
return ((V)((((((ay_6511 * ToNum(t_6537)) + by_6510) * ToNum(t_6537)) + cy_6509) * ToNum(t_6537))));
}, 1, "", true);
return Fn((V _arrowThis6546, int _argc6539, V x_6545, V _a6542, V _a6543, V _a6544, V[] _rest6540) => {
V t_6547 = default;
if (LeN(x_6545, 0D)) {
return ((V)(0D));
}
if (GeN(x_6545, 1D)) {
return ((V)(1D));
}
t_6547 = x_6545;
{
double i_6548 = 0;
i_6548 = 0D;
while (true) {
if (!((i_6548 < 8D))) break;
V d_6550 = default;
d_6550 = Call(dX_6513, V.Undef, t_6547);
if ((System.Math.Abs(ToNum(d_6550)) < 0.00001)) {
break;
}
t_6547 = ((V)(H419((ToNum(t_6547) - ((ToNum(Call(X_6512, V.Undef, t_6547)) - ToNum(x_6545)) / ToNum(d_6550))), 0D, 1D)));
i_6548++;
}
}
return Call(Y_6514, V.Undef, t_6547);
return default;
}, 1, "", true);
return default;
}, 4, "", true);
EZ_23 = Lit(ref _sh[175], _ln[175], Fn((V _arrowThis6558, int _argc6551, V x_6557, V _a6554, V _a6555, V _a6556, V[] _rest6552) => {
return x_6557;
}, 1, "l", true), Call(bez_22, V.Undef, ((V)(0.45)), ((V)(0D)), ((V)(0.55)), ((V)(1D))), Call(bez_22, V.Undef, ((V)(0.37)), ((V)(0D)), ((V)(0.63)), ((V)(1D))), Fn((V _arrowThis6566, int _argc6559, V x_6565, V _a6562, V _a6563, V _a6564, V[] _rest6560) => {
return ((V)((1D - Pow((1D - ToNum(x_6565)), 2.4))));
}, 1, "o", true), Fn((V _arrowThis6574, int _argc6567, V x_6573, V _a6570, V _a6571, V _a6572, V[] _rest6568) => {
return ((V)(Pow(ToNum(x_6573), 2.2)));
}, 1, "i", true), Call(bez_22, V.Undef, ((V)(0.34)), ((V)(1.45)), ((V)(0.64)), ((V)(1D))));
kv_24 = Fn((V _arrowThis6583, int _argc6575, V K_6581, V t_6582, V _a6579, V _a6580, V[] _rest6576) => {
if (Le(t_6582, GetI(GetI(K_6581, 0), 0))) {
return GetI(GetI(K_6581, 0), 1);
}
{
double i_6584 = 0;
i_6584 = 1D;
while (true) {
if (!(Lt(((V)(i_6584)), GetLen(K_6581)))) break;
V b_6586 = default;
b_6586 = GetIdx(K_6581, i_6584);
if (Le(t_6582, GetI(b_6586, 0))) {
V a_6587 = default;
a_6587 = GetIdx(K_6581, (i_6584 - 1D));
return Add(GetI(a_6587, 1), ((V)(((ToNum(GetI(b_6586, 1)) - ToNum(GetI(a_6587, 1))) * ToNum(InvokeK(EZ_23, (GetI(b_6586, 2) is var _t6588 && Truthy(_t6588) ? _t6588 : ((V)("io"))), ((V)(((ToNum(t_6582) - ToNum(GetI(a_6587, 0))) / Max(1D, (ToNum(GetI(b_6586, 0)) - ToNum(GetI(a_6587, 0)))))))))))));
}
i_6584++;
}
}
return GetI(GetIdx(K_6581, (ToNum(GetLen(K_6581)) - 1D)), 1);
return default;
}, 2, "", true);
Fol_25 = ClassOf(Fn((V _self6589, int _argc6590, V v_6596, V w_6597, V z_6598, V _a6595, V[] _rest6591) => {
IC[] _ic6600 = _ic;
if (_self6589.IsNullish) _self6589 = GlobalV;
SetC(_self6589, "v", (v_6596 is var _t6599 && Truthy(_t6599) ? _t6599 : ((V)(0D))), ref _ic6600[3519]);
SetC(_self6589, "d", ((V)(0D)), ref _ic6600[3520]);
SetC(_self6589, "w", w_6597, ref _ic6600[3521]);
SetC(_self6589, "z", (z_6598.IsNullish ? ((V)(1D)) : z_6598), ref _ic6600[3522]);
return default;
}, 3, "Fol", false)).Method("step", Fn((V _self6601, int _argc6602, V t_6608, V dt_6609, V _a6606, V _a6607, V[] _rest6603) => {
IC[] _ic6614 = _ic;
double n_6610 = 0;
double h_6611 = 0;
if (_self6601.IsNullish) _self6601 = GlobalV;
n_6610 = Max(1D, System.Math.Ceiling((ToNum(dt_6609) / 0.006)));
h_6611 = (ToNum(dt_6609) / n_6610);
{
double i_6612 = 0;
i_6612 = 0D;
while (true) {
if (!((i_6612 < n_6610))) break;
OpSetC(_self6601, "d", 0, ((V)(((((ToNum(GetC(_self6601, "w", ref _ic6614[3523])) * ToNum(GetC(_self6601, "w", ref _ic6614[3524]))) * (ToNum(t_6608) - ToNum(GetC(_self6601, "v", ref _ic6614[3525])))) - (((2D * ToNum(GetC(_self6601, "z", ref _ic6614[3526]))) * ToNum(GetC(_self6601, "w", ref _ic6614[3527]))) * ToNum(GetC(_self6601, "d", ref _ic6614[3528])))) * h_6611))), ref _ic6614[3529]);
OpSetC(_self6601, "v", 0, ((V)((ToNum(GetC(_self6601, "d", ref _ic6614[3530])) * h_6611))), ref _ic6614[3531]);
i_6612++;
}
}
return GetC(_self6601, "v", ref _ic6614[3532]);
return default;
}, 2, "step", false)).V;
ellS_27 = Fn((V _arrowThis6627, int _argc6615, V cx_6621, V cy_6622, V rx_6623, V ry_6624, V[] _rest6616) => {
MC[] _mc6653 = _mc;
double k_6628 = 0;
double c_6629 = 0;
double s_6630 = 0;
V P_6631 = default;
V @out_6632 = default;
V rot_6625 = default;
V n_6626 = default;
rot_6625 = (_argc6615 > 4 ? _rest6616[0] : V.Undef);
n_6626 = (_argc6615 > 5 ? _rest6616[1] : V.Undef);
n_6626 = (n_6626 is var _t6633 && Truthy(_t6633) ? _t6633 : ((V)(8D)));
k_6628 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6626)))));
c_6629 = FdLibm.Cos((ToNum((rot_6625 is var _t6634 && Truthy(_t6634) ? _t6634 : ((V)(0D)))) * D2R_11));
s_6630 = FdLibm.Sin((ToNum((rot_6625 is var _t6635 && Truthy(_t6635) ? _t6635 : ((V)(0D)))) * D2R_11));
P_6631 = FnTup((V _arrowThis6644, int _argc6636, V x_6642, V y_6643, V _a6640, V _a6641, V[] _rest6637) => {
return new Tup(((V)((ToNum(Add(cx_6621, ((V)((ToNum(x_6642) * c_6629))))) - (ToNum(y_6643) * s_6630)))), Add(Add(cy_6622, ((V)((ToNum(x_6642) * s_6630)))), ((V)((ToNum(y_6643) * c_6629)))));
}, 2, "", true);
@out_6632 = Arr(Lit(ref _sh[176], _ln[176], ((V)("M")), Arr(Call(P_6631, V.Undef, rx_6623, ((V)(0D))))));
{
double i_6645 = 0;
i_6645 = 0D;
while (true) {
if (!(Lt(((V)(i_6645)), n_6626))) break;
double a0_6647 = 0;
double a1_6648 = 0;
double c0_6649 = 0;
double s0_6650 = 0;
double c1_6651 = 0;
double s1_6652 = 0;
a0_6647 = ((i_6645 / ToNum(n_6626)) * TAU_12);
a1_6648 = (((i_6645 + 1D) / ToNum(n_6626)) * TAU_12);
c0_6649 = FdLibm.Cos(a0_6647);
s0_6650 = FdLibm.Sin(a0_6647);
c1_6651 = FdLibm.Cos(a1_6648);
s1_6652 = FdLibm.Sin(a1_6648);
PushC(@out_6632, ref _mc6653[774], Lit(ref _sh[177], _ln[177], ((V)("C")), Arr(Call(P_6631, V.Undef, ((V)((ToNum(rx_6623) * (c0_6649 - (k_6628 * s0_6650))))), ((V)((ToNum(ry_6624) * (s0_6650 + (k_6628 * c0_6649)))))), Call(P_6631, V.Undef, ((V)((ToNum(rx_6623) * (c1_6651 + (k_6628 * s1_6652))))), ((V)((ToNum(ry_6624) * (s1_6652 - (k_6628 * c1_6651)))))), Call(P_6631, V.Undef, ((V)((ToNum(rx_6623) * c1_6651))), ((V)((ToNum(ry_6624) * s1_6652)))))));
i_6645++;
}
}
PushC(@out_6632, ref _mc6653[775], Lit(ref _sh[178], _ln[178], ((V)("Z"))));
return @out_6632;
return default;
}, 6, "", true);
ELB_28 = Arr();
ellS1_29 = Fn((V _arrowThis6666, int _argc6654, V cx_6660, V cy_6661, V rx_6662, V ry_6663, V[] _rest6655) => {
MC[] _mc6676 = _mc;
IC[] _ic6679 = _ic;
V B_6667 = default;
double k_6668 = 0;
double c_6669 = 0;
double s_6670 = 0;
double y0_6671 = 0;
V q_6672 = default;
V rot_6664 = default;
V n_6665 = default;
rot_6664 = (_argc6654 > 4 ? _rest6655[0] : V.Undef);
n_6665 = (_argc6654 > 5 ? _rest6655[1] : V.Undef);
n_6665 = (n_6665 is var _t6673 && Truthy(_t6673) ? _t6673 : ((V)(8D)));
B_6667 = GetK(ELB_28, n_6665);
if (!(Truthy(B_6667))) {
B_6667 = Arr(Lit(ref _sh[179], _ln[179], ((V)("M")), Arr(Arr(((V)(0D)), ((V)(0D))))));
{
double i_6674 = 0;
i_6674 = 0D;
while (true) {
if (!(Lt(((V)(i_6674)), n_6665))) break;
PushC(B_6667, ref _mc6676[776], Lit(ref _sh[180], _ln[180], ((V)("C")), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D))))));
i_6674++;
}
}
PushC(B_6667, ref _mc6676[777], Lit(ref _sh[181], _ln[181], ((V)("Z"))));
SetK(ELB_28, n_6665, B_6667);
}
k_6668 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6665)))));
c_6669 = FdLibm.Cos((ToNum((rot_6664 is var _t6677 && Truthy(_t6677) ? _t6677 : ((V)(0D)))) * D2R_11));
s_6670 = FdLibm.Sin((ToNum((rot_6664 is var _t6678 && Truthy(_t6678) ? _t6678 : ((V)(0D)))) * D2R_11));
y0_6671 = 0D;
q_6672 = GetI(GetC(GetI(B_6667, 0), "p", ref _ic6679[3533]), 0);
SetIdx(q_6672, 0D, ((V)((ToNum(Add(cx_6660, ((V)((ToNum(rx_6662) * c_6669))))) - (y0_6671 * s_6670)))));
SetIdx(q_6672, 1D, Add(Add(cy_6661, ((V)((ToNum(rx_6662) * s_6670)))), ((V)((y0_6671 * c_6669)))));
{
double i_6680 = 0;
i_6680 = 0D;
while (true) {
if (!(Lt(((V)(i_6680)), n_6665))) break;
double a0_6682 = 0;
double a1_6683 = 0;
double c0_6684 = 0;
double s0_6685 = 0;
double c1_6686 = 0;
double s1_6687 = 0;
V p_6688 = default;
double x1_6689 = 0;
double y1_6690 = 0;
double x2_6691 = 0;
double y2_6692 = 0;
double x3_6693 = 0;
double y3_6694 = 0;
a0_6682 = ((i_6680 / ToNum(n_6665)) * TAU_12);
a1_6683 = (((i_6680 + 1D) / ToNum(n_6665)) * TAU_12);
c0_6684 = FdLibm.Cos(a0_6682);
s0_6685 = FdLibm.Sin(a0_6682);
c1_6686 = FdLibm.Cos(a1_6683);
s1_6687 = FdLibm.Sin(a1_6683);
p_6688 = GetC(GetIdx(B_6667, (i_6680 + 1D)), "p", ref _ic6679[3534]);
x1_6689 = (ToNum(rx_6662) * (c0_6684 - (k_6668 * s0_6685)));
y1_6690 = (ToNum(ry_6663) * (s0_6685 + (k_6668 * c0_6684)));
x2_6691 = (ToNum(rx_6662) * (c1_6686 + (k_6668 * s1_6687)));
y2_6692 = (ToNum(ry_6663) * (s1_6687 - (k_6668 * c1_6686)));
x3_6693 = (ToNum(rx_6662) * c1_6686);
y3_6694 = (ToNum(ry_6663) * s1_6687);
q_6672 = GetI(p_6688, 0);
SetIdx(q_6672, 0D, ((V)((ToNum(Add(cx_6660, ((V)((x1_6689 * c_6669))))) - (y1_6690 * s_6670)))));
SetIdx(q_6672, 1D, Add(Add(cy_6661, ((V)((x1_6689 * s_6670)))), ((V)((y1_6690 * c_6669)))));
q_6672 = GetI(p_6688, 1);
SetIdx(q_6672, 0D, ((V)((ToNum(Add(cx_6660, ((V)((x2_6691 * c_6669))))) - (y2_6692 * s_6670)))));
SetIdx(q_6672, 1D, Add(Add(cy_6661, ((V)((x2_6691 * s_6670)))), ((V)((y2_6692 * c_6669)))));
q_6672 = GetI(p_6688, 2);
SetIdx(q_6672, 0D, ((V)((ToNum(Add(cx_6660, ((V)((x3_6693 * c_6669))))) - (y3_6694 * s_6670)))));
SetIdx(q_6672, 1D, Add(Add(cy_6661, ((V)((x3_6693 * s_6670)))), ((V)((y3_6694 * c_6669)))));
i_6680++;
}
}
return B_6667;
return default;
}, 6, "", true);
furRing_30 = Fn((V _arrowThis6703, int _argc6695, V d_6701, V E_6702, V _a6699, V _a6700, V[] _rest6696) => {
MC[] _mc6720 = _mc;
IC[] _ic6730 = _ic;
V n_6704 = default;
V cx_6705 = default;
V cy_6706 = default;
V rx_6707 = default;
V ry0_6708 = default;
V ry_6709 = default;
V v_6710 = default;
V pol_6711 = default;
V V_6712 = default;
V Pk_6713 = default;
V p0_6714 = default;
V wrap_6715 = default;
V Vs_6716 = default;
V vfn_6717 = default;
V T_6718 = default;
V T2_6719 = default;
n_6704 = GetLen((InvokeC(d_6701, "match", ref _mc6720[778], NewRegExp(RX11, "Q", "g")) is var _t6721 && Truthy(_t6721) ? _t6721 : Arr()));
if (Truthy(((LtN(n_6704, 8D) ? V.True : V.False) is var _t6722 && Truthy(_t6722) ? _t6722 : InvokeC(NewRegExp(RX13, "[CLAHVS]", "i"), "test", ref _mc6720[780], InvokeC(d_6701, "replace", ref _mc6720[779], NewRegExp(RX12, "[MQZ]", "g"), ((V)(""))))))) {
return V.Null;
}
{ V _t6723 = E_6702;
{ V _t6724 = ListOf(_t6723);
{ V _t6725 = GetIdx(_t6724, 0D);
cx_6705 = _t6725; }
{ V _t6726 = GetIdx(_t6724, 1D);
cy_6706 = _t6726; }
{ V _t6727 = GetIdx(_t6724, 2D);
rx_6707 = _t6727; }
{ V _t6728 = GetIdx(_t6724, 3D);
ry0_6708 = _t6728; }
} }
ry_6709 = (ry0_6708 is var _t6729 && Truthy(_t6729) ? _t6729 : rx_6707);
v_6710 = InvokeC((InvokeC(d_6701, "match", ref _mc6720[781], NewRegExp(RX14, "-?\\d+\\.?\\d*", "g")) is var _t6731 && Truthy(_t6731) ? _t6731 : Arr()), "map", ref _mc6720[782], GV("Number", ref _ic6730[3535]));
pol_6711 = FnTup((V _arrowThis6740, int _argc6732, V x_6738, V y_6739, V _a6736, V _a6737, V[] _rest6733) => {
return new Tup(((V)(FdLibm.Atan2(((ToNum(x_6738) - ToNum(cx_6705)) / ToNum(rx_6707)), ((-(ToNum(y_6739) - ToNum(cy_6706))) / ToNum(ry_6709))))), ((V)(Hypot(((ToNum(x_6738) - ToNum(cx_6705)) / ToNum(rx_6707)), ((ToNum(y_6739) - ToNum(cy_6706)) / ToNum(ry_6709))))));
}, 2, "", true);
V_6712 = Arr();
Pk_6713 = Arr();
p0_6714 = Arr(GetI(v_6710, 0), GetI(v_6710, 1));
{
double k_6741 = 0;
k_6741 = 2D;
while (true) {
if (!(Lt(((V)((k_6741 + 3D))), GetLen(v_6710)))) break;
Tup c_6743 = default;
V p1_6744 = default;
V best_6745 = default;
c_6743 = new Tup(GetIdx(v_6710, k_6741), GetIdx(v_6710, (k_6741 + 1D)));
p1_6744 = Arr(GetIdx(v_6710, (k_6741 + 2D)), GetIdx(v_6710, (k_6741 + 3D)));
PushC(V_6712, ref _mc6720[783], Call(pol_6711, V.Undef, GetI(p0_6714, 0), GetI(p0_6714, 1)));
best_6745 = V.Null;
{
double i_6746 = 0;
i_6746 = 1D;
while (true) {
if (!((i_6746 < 20D))) break;
double t_6748 = 0;
double u_6749 = 0;
V q_6750 = default;
t_6748 = (i_6746 / 20D);
u_6749 = (1D - t_6748);
q_6750 = Call(pol_6711, V.Undef, ((V)(((((u_6749 * u_6749) * ToNum(GetI(p0_6714, 0))) + (((2D * u_6749) * t_6748) * ToNum(c_6743.Get(0)))) + ((t_6748 * t_6748) * ToNum(GetI(p1_6744, 0)))))), ((V)(((((u_6749 * u_6749) * ToNum(GetI(p0_6714, 1))) + (((2D * u_6749) * t_6748) * ToNum(c_6743.Get(1)))) + ((t_6748 * t_6748) * ToNum(GetI(p1_6744, 1)))))));
if ((!(Truthy(best_6745)) || Gt(GetI(q_6750, 1), GetI(best_6745, 1)))) {
best_6745 = q_6750;
}
i_6746++;
}
}
PushC(Pk_6713, ref _mc6720[784], best_6745);
p0_6714 = p1_6744;
k_6741 = (k_6741 + 4D);
}
}
wrap_6715 = Fn((V _arrowThis6758, int _argc6751, V a_6757, V _a6754, V _a6755, V _a6756, V[] _rest6752) => {
return ((V)(FdLibm.Atan2(FdLibm.Sin(ToNum(a_6757)), FdLibm.Cos(ToNum(a_6757)))));
}, 1, "", true);
Vs_6716 = InvokeC(InvokeC(V_6712, "slice", ref _mc6720[785]), "sort", ref _mc6720[786], Fn((V _arrowThis6767, int _argc6759, V a_6765, V b_6766, V _a6763, V _a6764, V[] _rest6760) => {
return ((V)((ToNum(GetI(a_6765, 0)) - ToNum(GetI(b_6766, 0)))));
}, 2, "", true));
vfn_6717 = Fn((V _arrowThis6775, int _argc6768, V th_6774, V _a6771, V _a6772, V _a6773, V[] _rest6769) => {
th_6774 = ((V)(H6776(ToNum(th_6774))));
{
double i_6777 = 0;
i_6777 = 0D;
while (true) {
if (!(Lt(((V)(i_6777)), GetLen(Vs_6716)))) break;
V a_6779 = default;
V b_6780 = default;
double span_6781 = 0;
double o_6782 = 0;
a_6779 = GetIdx(Vs_6716, i_6777);
b_6780 = GetIdx(Vs_6716, ((i_6777 + 1D) % ToNum(GetLen(Vs_6716))));
span_6781 = H6776((ToNum(GetI(b_6780, 0)) - ToNum(GetI(a_6779, 0))));
if ((span_6781 <= 0D)) {
span_6781 = (span_6781 + TAU_12);
}
o_6782 = H6776((ToNum(th_6774) - ToNum(GetI(a_6779, 0))));
if ((o_6782 < 0D)) {
o_6782 = (o_6782 + TAU_12);
}
if ((o_6782 <= span_6781)) {
return Add(GetI(a_6779, 1), ((V)((((ToNum(GetI(b_6780, 1)) - ToNum(GetI(a_6779, 1))) * o_6782) / span_6781))));
}
i_6777++;
}
}
return GetI(GetI(Vs_6716, 0), 1);
return default;
}, 1, "", true);
T_6718 = InvokeC(Pk_6713, "map", ref _mc6720[787], Fn((V _arrowThis6791, int _argc6783, V q_6789, V i_6790, V _a6787, V _a6788, V[] _rest6784) => {
V pv_6792 = default;
V nx_6793 = default;
double dl_6794 = 0;
double vv_6795 = 0;
double lo_6796 = 0;
V hi_6797 = default;
double r_6798 = 0;
pv_6792 = GetIdx(Pk_6713, (ToNum(Add(((V)((ToNum(i_6790) - 1D))), n_6704)) % ToNum(n_6704)));
nx_6793 = GetIdx(Pk_6713, (ToNum(Add(i_6790, ((V)(1D)))) % ToNum(n_6704)));
dl_6794 = ((System.Math.Abs(H6776((ToNum(GetI(q_6789, 0)) - ToNum(GetI(pv_6792, 0))))) + System.Math.Abs(H6776((ToNum(GetI(nx_6793, 0)) - ToNum(GetI(q_6789, 0)))))) / 4D);
vv_6795 = (ToNum(Add(Call(vfn_6717, V.Undef, ((V)((ToNum(GetI(q_6789, 0)) - dl_6794)))), Call(vfn_6717, V.Undef, Add(GetI(q_6789, 0), ((V)(dl_6794)))))) / 2D);
lo_6796 = 0.001;
hi_6797 = GetI(q_6789, 1);
{
double it_6799 = 0;
it_6799 = 0D;
while (true) {
if (!((it_6799 < 40D))) break;
double r_6801 = 0;
double D0_6802 = 0;
double f_6803 = 0;
r_6801 = (ToNum(Add(((V)(lo_6796)), hi_6797)) / 2D);
D0_6802 = (ToNum(GetI(q_6789, 1)) - r_6801);
f_6803 = (((D0_6802 * FdLibm.Cos(dl_6794)) + System.Math.Sqrt(Max(0D, ((r_6801 * r_6801) - (((D0_6802 * D0_6802) * FdLibm.Sin(dl_6794)) * FdLibm.Sin(dl_6794)))))) - vv_6795);
if ((f_6803 > 0D)) {
hi_6797 = ((V)(r_6801));
} else {
lo_6796 = r_6801;
}
it_6799++;
}
}
r_6798 = (ToNum(Add(((V)(lo_6796)), hi_6797)) / 2D);
return Lit(ref _sh[182], _ln[182], GetI(q_6789, 0), ((V)((ToNum(GetI(q_6789, 1)) - r_6798))), ((V)(r_6798)));
return default;
}, 2, "", true));
T2_6719 = InvokeC(T_6718, "map", ref _mc6720[788], Fn((V _arrowThis6812, int _argc6804, V t_6810, V i_6811, V _a6808, V _a6809, V[] _rest6805) => {
IC[] _ic6814 = _ic;
V u_6813 = default;
u_6813 = GetIdx(T_6718, (ToNum(Add(i_6811, ((V)(1D)))) % ToNum(n_6704)));
return Lit(ref _sh[183], _ln[183], Add(GetC(t_6810, "th", ref _ic6814[3536]), ((V)((H6776((ToNum(GetC(u_6813, "th", ref _ic6814[3537])) - ToNum(GetC(t_6810, "th", ref _ic6814[3538])))) / 2D)))), ((V)((ToNum(Add(GetC(t_6810, "D", ref _ic6814[3539]), GetC(u_6813, "D", ref _ic6814[3540]))) / 2D))), ((V)((ToNum(Add(GetC(t_6810, "r", ref _ic6814[3541]), GetC(u_6813, "r", ref _ic6814[3542]))) / 2D))));
return default;
}, 2, "", true));
return Lit(ref _sh[184], _ln[184], Arr(Arr(((V)((System.Math.PI / 2D))), T_6718), Arr(((V)(0D)), T_6718), Arr(((V)((System.Math.PI / 4D))), T2_6719), Arr(((V)(((3D * System.Math.PI) / 4D))), T2_6719)), cx_6705, cy_6706, rx_6707, ry_6709, vfn_6717, n_6704);
return default;
}, 2, "", true);
furPts_31 = Fn((V _arrowThis6823, int _argc6815, V F_6821, V yaw_6822, V _a6819, V _a6820, V[] _rest6816) => {
MC[] _mc6854 = _mc;
IC[] _ic6853 = _ic;
double M_6824 = 0;
V @out_6825 = default;
V C_6826 = default;
M_6824 = 168D;
@out_6825 = Arr();
C_6826 = Arr();
InvokeC(GetC(F_6821, "R", ref _ic6853[3548]), "forEach", ref _mc6854[791], Fn((V _arrowThis6838, int _argc6827, V _a6829, V _a6830, V _a6831, V _a6832, V[] _rest6828) => {
MC[] _mc6852 = _mc;
double xs_6839 = 0;
V l0_6835 = default;
V T_6837 = default;
{ V _t6833 = ListOf(_a6829);
{ V _t6834 = GetIdx(_t6833, 0D);
l0_6835 = _t6834; }
{ V _t6836 = GetIdx(_t6833, 1D);
T_6837 = _t6836; }
}
xs_6839 = FdLibm.Sin(ToNum(Add(l0_6835, yaw_6822)));
InvokeC(T_6837, "forEach", ref _mc6852[790], Fn((V _arrowThis6847, int _argc6840, V t_6846, V _a6843, V _a6844, V _a6845, V[] _rest6841) => {
MC[] _mc6851 = _mc;
IC[] _ic6850 = _ic;
double x_6848 = 0;
double y_6849 = 0;
x_6848 = ((FdLibm.Sin(ToNum(GetC(t_6846, "th", ref _ic6850[3543]))) * ToNum(GetC(t_6846, "D", ref _ic6850[3544]))) * xs_6839);
y_6849 = (FdLibm.Cos(ToNum(GetC(t_6846, "th", ref _ic6850[3545]))) * ToNum(GetC(t_6846, "D", ref _ic6850[3546])));
PushC(C_6826, ref _mc6851[789], Lit(ref _sh[185], _ln[185], ((V)(Hypot(x_6848, y_6849))), ((V)(FdLibm.Atan2(x_6848, y_6849))), GetC(t_6846, "r", ref _ic6850[3547])));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
{
double i_6855 = 0;
i_6855 = 0D;
while (true) {
if (!((i_6855 < M_6824))) break;
double th_6857 = 0;
double rho_6858 = 0;
th_6857 = ((i_6855 / M_6824) * TAU_12);
rho_6858 = (ToNum(InvokeC(F_6821, "vfn", ref _mc6854[792], ((V)(th_6857)))) * 0.995);
{
foreach (V _k6859 in new JsIter(C_6826)) {
V q_6860 = default;
q_6860 = _k6859;
double dl_6861 = 0;
double sn_6862 = 0;
dl_6861 = (th_6857 - ToNum(GetC(q_6860, "ph", ref _ic6853[3549])));
sn_6862 = (ToNum(GetC(q_6860, "s", ref _ic6853[3550])) * FdLibm.Sin(dl_6861));
if ((Lt(((V)(System.Math.Abs(sn_6862))), GetC(q_6860, "r", ref _ic6853[3551])) && (FdLibm.Cos(dl_6861) > 0D))) {
double e_6863 = 0;
e_6863 = ((ToNum(GetC(q_6860, "s", ref _ic6853[3552])) * FdLibm.Cos(dl_6861)) + System.Math.Sqrt(((ToNum(GetC(q_6860, "r", ref _ic6853[3553])) * ToNum(GetC(q_6860, "r", ref _ic6853[3554]))) - (sn_6862 * sn_6862))));
if ((e_6863 > rho_6858)) {
rho_6858 = e_6863;
}
}
}
}
PushC(@out_6825, ref _mc6854[793], Arr(Add(GetC(F_6821, "cx", ref _ic6853[3555]), ((V)(((ToNum(GetC(F_6821, "rx", ref _ic6853[3556])) * rho_6858) * FdLibm.Sin(th_6857))))), ((V)((ToNum(GetC(F_6821, "cy", ref _ic6853[3557])) - ((ToNum(GetC(F_6821, "ry", ref _ic6853[3558])) * rho_6858) * FdLibm.Cos(th_6857)))))));
i_6855++;
}
}
return @out_6825;
return default;
}, 2, "", true);
toD_32 = Fn((V _arrowThis6872, int _argc6864, V segs_6870, V F_6871, V _a6868, V _a6869, V[] _rest6865) => {
IC[] _ic6876 = _ic;
JsStrBuf s_6873 = null;
s_6873 = JsStrBuf.Local("");
{
foreach (V _k6874 in new JsIter(segs_6870)) {
V g_6875 = default;
g_6875 = _k6874;
if (SEqS(GetC(g_6875, "c", ref _ic6876[3559]), "Z")) {
s_6873.S("Z");
continue;
}
s_6873.V(GetC(g_6875, "c", ref _ic6876[3560]));
{
foreach (V _k6877 in new JsIter(GetC(g_6875, "p", ref _ic6876[3561]))) {
V p_6878 = default;
p_6878 = _k6877;
Tup q_6879 = default;
q_6879 = CallT(F_6871, V.Undef, GetI(p_6878, 0), GetI(p_6878, 1));
s_6873.N(H423(ToNum(q_6879.Get(0)))).S(" ").N(H423(ToNum(q_6879.Get(1)))).S(" ");
}
}
}
}
return ((V)(s_6873.Str));
return default;
}, 2, "", true);
smoothD_33 = Fn((V _arrowThis6887, int _argc6880, V P_6886, V _a6883, V _a6884, V _a6885, V[] _rest6881) => {
JsStrBuf s_6888 = null;
s_6888 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H423(ToNum(GetI(GetI(P_6886, 0), 0)))).S(" ").N(H423(ToNum(GetI(GetI(P_6886, 0), 1)))).End());
{
double i_6889 = 0;
i_6889 = 0D;
while (true) {
if (!((i_6889 < (ToNum(GetLen(P_6886)) - 1D)))) break;
V p0_6891 = default;
V p1_6892 = default;
V p2_6893 = default;
V p3_6894 = default;
p0_6891 = (GetIdx(P_6886, (i_6889 - 1D)) is var _t6895 && Truthy(_t6895) ? _t6895 : GetIdx(P_6886, i_6889));
p1_6892 = GetIdx(P_6886, i_6889);
p2_6893 = GetIdx(P_6886, (i_6889 + 1D));
p3_6894 = (GetIdx(P_6886, (i_6889 + 2D)) is var _t6896 && Truthy(_t6896) ? _t6896 : p2_6893);
s_6888.S(" C").N(H423(ToNum(Add(GetI(p1_6892, 0), ((V)(((ToNum(GetI(p2_6893, 0)) - ToNum(GetI(p0_6891, 0))) / 6D))))))).S(" ").N(H423(ToNum(Add(GetI(p1_6892, 1), ((V)(((ToNum(GetI(p2_6893, 1)) - ToNum(GetI(p0_6891, 1))) / 6D))))))).S(" ").N(H423((ToNum(GetI(p2_6893, 0)) - ((ToNum(GetI(p3_6894, 0)) - ToNum(GetI(p1_6892, 0))) / 6D)))).S(" ").N(H423((ToNum(GetI(p2_6893, 1)) - ((ToNum(GetI(p3_6894, 1)) - ToNum(GetI(p1_6892, 1))) / 6D)))).S(" ").N(H423(ToNum(GetI(p2_6893, 0)))).S(" ").N(H423(ToNum(GetI(p2_6893, 1))));
i_6889++;
}
}
return ((V)(s_6888.Str));
return default;
}, 1, "", true);
flat_34 = Fn((V _arrowThis6905, int _argc6897, V segs_6903, V n_6904, V _a6901, V _a6902, V[] _rest6898) => {
MC[] _mc6911 = _mc;
IC[] _ic6910 = _ic;
V @out_6906 = default;
V p_6907 = default;
@out_6906 = Arr();
p_6907 = V.Null;
{
foreach (V _k6908 in new JsIter(segs_6903)) {
V g_6909 = default;
g_6909 = _k6908;
if ((SEqS(GetC(g_6909, "c", ref _ic6910[3562]), "M") || SEqS(GetC(g_6909, "c", ref _ic6910[3563]), "L"))) {
p_6907 = GetI(GetC(g_6909, "p", ref _ic6910[3564]), 0);
PushC(@out_6906, ref _mc6911[794], p_6907);
} else {
if (SEqS(GetC(g_6909, "c", ref _ic6910[3565]), "Q")) {
V a_6912 = default;
V b_6913 = default;
{ V _t6914 = GetC(g_6909, "p", ref _ic6910[3566]);
{ V _t6915 = ListOf(_t6914);
{ V _t6916 = GetIdx(_t6915, 0D);
a_6912 = _t6916; }
{ V _t6917 = GetIdx(_t6915, 1D);
b_6913 = _t6917; }
} }
{
double i_6918 = 0;
i_6918 = 1D;
while (true) {
if (!(Le(((V)(i_6918)), n_6904))) break;
double t_6920 = 0;
double m_6921 = 0;
t_6920 = (i_6918 / ToNum(n_6904));
m_6921 = (1D - t_6920);
PushC(@out_6906, ref _mc6911[795], Arr(((V)(((((m_6921 * m_6921) * ToNum(GetI(p_6907, 0))) + (((2D * m_6921) * t_6920) * ToNum(GetI(a_6912, 0)))) + ((t_6920 * t_6920) * ToNum(GetI(b_6913, 0)))))), ((V)(((((m_6921 * m_6921) * ToNum(GetI(p_6907, 1))) + (((2D * m_6921) * t_6920) * ToNum(GetI(a_6912, 1)))) + ((t_6920 * t_6920) * ToNum(GetI(b_6913, 1))))))));
i_6918++;
}
}
p_6907 = b_6913;
} else {
if (SEqS(GetC(g_6909, "c", ref _ic6910[3567]), "C")) {
V a_6922 = default;
V b_6923 = default;
V c_6924 = default;
{ V _t6925 = GetC(g_6909, "p", ref _ic6910[3568]);
{ V _t6926 = ListOf(_t6925);
{ V _t6927 = GetIdx(_t6926, 0D);
a_6922 = _t6927; }
{ V _t6928 = GetIdx(_t6926, 1D);
b_6923 = _t6928; }
{ V _t6929 = GetIdx(_t6926, 2D);
c_6924 = _t6929; }
} }
{
double i_6930 = 0;
i_6930 = 1D;
while (true) {
if (!(Le(((V)(i_6930)), n_6904))) break;
double t_6932 = 0;
double m_6933 = 0;
t_6932 = (i_6930 / ToNum(n_6904));
m_6933 = (1D - t_6932);
PushC(@out_6906, ref _mc6911[796], Arr(((V)(((((((m_6933 * m_6933) * m_6933) * ToNum(GetI(p_6907, 0))) + ((((3D * m_6933) * m_6933) * t_6932) * ToNum(GetI(a_6922, 0)))) + ((((3D * m_6933) * t_6932) * t_6932) * ToNum(GetI(b_6923, 0)))) + (((t_6932 * t_6932) * t_6932) * ToNum(GetI(c_6924, 0)))))), ((V)(((((((m_6933 * m_6933) * m_6933) * ToNum(GetI(p_6907, 1))) + ((((3D * m_6933) * m_6933) * t_6932) * ToNum(GetI(a_6922, 1)))) + ((((3D * m_6933) * t_6932) * t_6932) * ToNum(GetI(b_6923, 1)))) + (((t_6932 * t_6932) * t_6932) * ToNum(GetI(c_6924, 1))))))));
i_6930++;
}
}
p_6907 = c_6924;
}
}
}
}
}
return @out_6906;
return default;
}, 2, "", true);
hull_35 = Fn(Natives.HullFn, 1, "hull", true);
closedD_36 = Fn((V _arrowThis6941, int _argc6934, V P_6940, V _a6937, V _a6938, V _a6939, V[] _rest6935) => {
V n_6942 = default;
JsStrBuf s_6943 = null;
n_6942 = GetLen(P_6940);
if (LtN(n_6942, 3D)) {
return ((V)(""));
}
s_6943 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H423(ToNum(GetI(GetI(P_6940, 0), 0)))).S(" ").N(H423(ToNum(GetI(GetI(P_6940, 0), 1)))).End());
{
double i_6944 = 0;
i_6944 = 0D;
while (true) {
if (!(Lt(((V)(i_6944)), n_6942))) break;
V p0_6946 = default;
V p1_6947 = default;
V p2_6948 = default;
V p3_6949 = default;
p0_6946 = GetIdx(P_6940, (ToNum(Add(((V)((i_6944 - 1D))), n_6942)) % ToNum(n_6942)));
p1_6947 = GetIdx(P_6940, i_6944);
p2_6948 = GetIdx(P_6940, ((i_6944 + 1D) % ToNum(n_6942)));
p3_6949 = GetIdx(P_6940, ((i_6944 + 2D) % ToNum(n_6942)));
s_6943.S(" C").N(H423(ToNum(Add(GetI(p1_6947, 0), ((V)(((ToNum(GetI(p2_6948, 0)) - ToNum(GetI(p0_6946, 0))) / 6D))))))).S(" ").N(H423(ToNum(Add(GetI(p1_6947, 1), ((V)(((ToNum(GetI(p2_6948, 1)) - ToNum(GetI(p0_6946, 1))) / 6D))))))).S(" ").N(H423((ToNum(GetI(p2_6948, 0)) - ((ToNum(GetI(p3_6949, 0)) - ToNum(GetI(p1_6947, 0))) / 6D)))).S(" ").N(H423((ToNum(GetI(p2_6948, 1)) - ((ToNum(GetI(p3_6949, 1)) - ToNum(GetI(p1_6947, 1))) / 6D)))).S(" ").N(H423(ToNum(GetI(p2_6948, 0)))).S(" ").N(H423(ToNum(GetI(p2_6948, 1))));
i_6944++;
}
}
return ((V)(string.Concat(s_6943.Str, "Z")));
return default;
}, 1, "", true);
ellAx_37 = Fn((V _arrowThis6959, int _argc6950, V cx_6956, V cy_6957, V A_6958, V _a6955, V[] _rest6951) => {
double a_6960 = 0;
double b_6961 = 0;
double c_6962 = 0;
double tr_6963 = 0;
double df_6964 = 0;
a_6960 = 0D;
b_6961 = 0D;
c_6962 = 0D;
{
foreach (V _k6965 in new JsIter(A_6958)) {
V v_6966 = default;
v_6966 = _k6965;
a_6960 = (a_6960 + (ToNum(GetI(v_6966, 0)) * ToNum(GetI(v_6966, 0))));
b_6961 = (b_6961 + (ToNum(GetI(v_6966, 0)) * ToNum(GetI(v_6966, 1))));
c_6962 = (c_6962 + (ToNum(GetI(v_6966, 1)) * ToNum(GetI(v_6966, 1))));
}
}
tr_6963 = ((a_6960 + c_6962) / 2D);
df_6964 = System.Math.Sqrt(Max(0D, ((((a_6960 - c_6962) * (a_6960 - c_6962)) / 4D) + (b_6961 * b_6961))));
return Call(ellS_27, V.Undef, cx_6956, cy_6957, ((V)(System.Math.Sqrt((tr_6963 + df_6964)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_6963 - df_6964))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_6961), (a_6960 - c_6962))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
ellAx1_38 = Fn((V _arrowThis6976, int _argc6967, V cx_6973, V cy_6974, V A_6975, V _a6972, V[] _rest6968) => {
double a_6977 = 0;
double b_6978 = 0;
double c_6979 = 0;
double tr_6980 = 0;
double df_6981 = 0;
a_6977 = 0D;
b_6978 = 0D;
c_6979 = 0D;
{
double i_6982 = 0;
i_6982 = 0D;
while (true) {
if (!(Lt(((V)(i_6982)), GetLen(A_6975)))) break;
V v_6984 = default;
v_6984 = GetIdx(A_6975, i_6982);
a_6977 = (a_6977 + (ToNum(GetI(v_6984, 0)) * ToNum(GetI(v_6984, 0))));
b_6978 = (b_6978 + (ToNum(GetI(v_6984, 0)) * ToNum(GetI(v_6984, 1))));
c_6979 = (c_6979 + (ToNum(GetI(v_6984, 1)) * ToNum(GetI(v_6984, 1))));
i_6982++;
}
}
tr_6980 = ((a_6977 + c_6979) / 2D);
df_6981 = System.Math.Sqrt(Max(0D, ((((a_6977 - c_6979) * (a_6977 - c_6979)) / 4D) + (b_6978 * b_6978))));
return Call(ellS1_29, V.Undef, cx_6973, cy_6974, ((V)(System.Math.Sqrt((tr_6980 + df_6981)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_6980 - df_6981))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_6978), (a_6977 - c_6979))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
earSec_39 = Fn((V _arrowThis6993, int _argc6985, V e_6991, V poly_6992, V _a6989, V _a6990, V[] _rest6986) => {
MC[] _mc7021 = _mc;
IC[] _ic7005 = _ic;
V px_6994 = default;
V py_6995 = default;
V ux_6996 = default;
V uy_6997 = default;
double nx_6998 = 0;
V ny_6999 = default;
V A_7000 = default;
V amax_7001 = default;
double amin_7002 = 0;
V secs_7003 = default;
{ V _t7004 = GetC(e_6991, "pivot", ref _ic7005[3569]);
{ V _t7006 = ListOf(_t7004);
{ V _t7007 = GetIdx(_t7006, 0D);
px_6994 = _t7007; }
{ V _t7008 = GetIdx(_t7006, 1D);
py_6995 = _t7008; }
} }
ux_6996 = GetC(e_6991, "ux", ref _ic7005[3570]);
uy_6997 = GetC(e_6991, "uy", ref _ic7005[3571]);
nx_6998 = (-ToNum(uy_6997));
ny_6999 = ux_6996;
A_7000 = InvokeC(poly_6992, "map", ref _mc7021[797], FnTup((V _arrowThis7020, int _argc7009, V _a7011, V _a7012, V _a7013, V _a7014, V[] _rest7010) => {
V x_7017 = default;
V y_7019 = default;
{ V _t7015 = ListOf(_a7011);
{ V _t7016 = GetIdx(_t7015, 0D);
x_7017 = _t7016; }
{ V _t7018 = GetIdx(_t7015, 1D);
y_7019 = _t7018; }
}
return new Tup(((V)((((ToNum(x_7017) - ToNum(px_6994)) * ToNum(ux_6996)) + ((ToNum(y_7019) - ToNum(py_6995)) * ToNum(uy_6997))))), ((V)((((ToNum(x_7017) - ToNum(px_6994)) * nx_6998) + ((ToNum(y_7019) - ToNum(py_6995)) * ToNum(ny_6999))))));
}, 1, "", true));
amax_7001 = InvokeSpread(GV("Math", ref _ic7005[3572]), "max", new ArrBuilder().Spread(InvokeC(A_7000, "map", ref _mc7021[798], Fn((V _arrowThis7029, int _argc7022, V a_7028, V _a7025, V _a7026, V _a7027, V[] _rest7023) => {
return GetI(a_7028, 0);
}, 1, "", true))).V);
amin_7002 = Max(ToNum(InvokeSpread(GV("Math", ref _ic7005[3573]), "min", new ArrBuilder().Spread(InvokeC(A_7000, "map", ref _mc7021[799], Fn((V _arrowThis7037, int _argc7030, V a_7036, V _a7033, V _a7034, V _a7035, V[] _rest7031) => {
return GetI(a_7036, 0);
}, 1, "", true))).V)), (-4D));
secs_7003 = Arr();
{
double i_7038 = 0;
i_7038 = 0D;
while (true) {
if (!((i_7038 <= 13D))) break;
double a_7040 = 0;
double lo_7041 = 0;
double hi_7042 = 0;
double hw_7043 = 0;
double tc_7044 = 0;
double s_7045 = 0;
a_7040 = (amin_7002 + ((((ToNum(amax_7001) - amin_7002) - 0.5) * i_7038) / 13D));
lo_7041 = 1000000000D;
hi_7042 = (-1000000000D);
{
double j_7046 = 0;
j_7046 = 0D;
while (true) {
if (!(Lt(((V)(j_7046)), GetLen(A_7000)))) break;
V p_7048 = default;
V q_7049 = default;
p_7048 = GetIdx(A_7000, j_7046);
q_7049 = GetIdx(A_7000, ((j_7046 + 1D) % ToNum(GetLen(A_7000))));
if (((((ToNum(GetI(p_7048, 0)) - a_7040) * (ToNum(GetI(q_7049, 0)) - a_7040)) <= 0D) && !SEq(GetI(p_7048, 0), GetI(q_7049, 0)))) {
V t_7050 = default;
t_7050 = Add(GetI(p_7048, 1), ((V)((((ToNum(GetI(q_7049, 1)) - ToNum(GetI(p_7048, 1))) * (a_7040 - ToNum(GetI(p_7048, 0)))) / (ToNum(GetI(q_7049, 0)) - ToNum(GetI(p_7048, 0)))))));
lo_7041 = Min(lo_7041, ToNum(t_7050));
hi_7042 = Max(hi_7042, ToNum(t_7050));
}
j_7046++;
}
}
if ((lo_7041 > hi_7042)) {
goto _cont7039;
}
hw_7043 = Max(0.8, ((hi_7042 - lo_7041) / 2D));
tc_7044 = ((hi_7042 + lo_7041) / 2D);
s_7045 = H419((a_7040 / ToNum(amax_7001)), 0D, 1D);
PushC(secs_7003, ref _mc7021[800], Lit(ref _sh[186], _ln[186], ((V)(s_7045)), Add(Add(px_6994, ((V)((a_7040 * ToNum(ux_6996))))), ((V)((tc_7044 * nx_6998)))), Add(Add(py_6995, ((V)((a_7040 * ToNum(uy_6997))))), ((V)((tc_7044 * ToNum(ny_6999))))), ((V)(hw_7043)), ((V)(Max(0.8, ((hw_7043 * 0.55) * (0.3 + (0.7 * H417(((s_7045 - 0.1) / 0.4))))))))));
_cont7039: ;
i_7038++;
}
}
return Lit(ref _sh[187], _ln[187], secs_7003, amax_7001, ((V)(nx_6998)), ny_6999);
return default;
}, 2, "", true);
mk_40 = Fn((V _arrowThis7060, int _argc7051, V tag_7057, V at_7058, V par_7059, V _a7056, V[] _rest7052) => {
MC[] _mc7063 = _mc;
IC[] _ic7062 = _ic;
V e_7061 = default;
e_7061 = InvokeC(GV("document", ref _ic7062[3574]), "createElementNS", ref _mc7063[801], NS_10, tag_7057);
{
foreach (V _k7064 in ForInKeys(at_7058)) {
V k_7065 = default;
k_7065 = _k7064;
InvokeC(e_7061, "setAttribute", ref _mc7063[802], k_7065, GetK(at_7058, k_7065));
}
}
if (Truthy(par_7059)) {
InvokeC(par_7059, "appendChild", ref _mc7063[803], e_7061);
}
return e_7061;
return default;
}, 3, "", true);
star4_41 = Fn((V _arrowThis7075, int _argc7066, V x_7072, V y_7073, V r_7074, V _a7071, V[] _rest7067) => {
return ((V)(JsStrBuf.Begin().S("M").N(H423(ToNum(x_7072))).S(" ").N(H423((ToNum(y_7073) - ToNum(r_7074)))).S(" Q").N(H423(ToNum(x_7072))).S(" ").N(H423(ToNum(y_7073))).S(" ").N(H423(ToNum(Add(x_7072, r_7074)))).S(" ").N(H423(ToNum(y_7073))).S(" Q").N(H423(ToNum(x_7072))).S(" ").N(H423(ToNum(y_7073))).S(" ").N(H423(ToNum(x_7072))).S(" ").N(H423(ToNum(Add(y_7073, r_7074)))).S(" Q").N(H423(ToNum(x_7072))).S(" ").N(H423(ToNum(y_7073))).S(" ").N(H423((ToNum(x_7072) - ToNum(r_7074)))).S(" ").N(H423(ToNum(y_7073))).S(" Q").N(H423(ToNum(x_7072))).S(" ").N(H423(ToNum(y_7073))).S(" ").N(H423(ToNum(x_7072))).S(" ").N(H423((ToNum(y_7073) - ToNum(r_7074)))).S("Z").End()));
}, 3, "", true);
DEFS_42 = Lit(ref _sh[194], _ln[194], Lit(ref _sh[193], _ln[193], ((V)(95.5)), ((V)(17D)), Arr(((V)(50D)), ((V)(46D)), ((V)(29D))), Arr(((V)(50D)), ((V)(73D))), Lit(ref _sh[188], _ln[188], ((V)("#e59a58")), ((V)("#ffb8c6")), ((V)("#ffb3c1")), ((V)("#fff1e2")), ((V)("#e8798f")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("#a86a3a")), ((V)("#e08e48")), ((V)("#f0aa6a")), Arr(((V)("#ffe4c0")), ((V)("#f8b77a")), ((V)("#d98a4a")))), Arr(((V)(50D)), ((V)(78D)), ((V)(22D)), ((V)(13D))), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Lit(ref _sh[189], _ln[189], ((V)((-1D))), Arr(((V)(34D)), ((V)(30D))), Arr(((V)(26D)), ((V)(9D))), ((V)("M22 36 Q20 8 30 10 Q38 14 46 24 Z")), ((V)("M28 28 Q28 16 32 16 Q36 18 40 24 Z"))), Lit(ref _sh[190], _ln[190], ((V)(1D)), Arr(((V)(66D)), ((V)(30D))), Arr(((V)(74D)), ((V)(9D))), ((V)("M78 36 Q80 8 70 10 Q62 14 54 24 Z")), ((V)("M72 28 Q72 16 68 16 Q64 18 60 24 Z")))), Arr(Lit(ref _sh[191], _ln[191], ((V)((-1D))), Arr(((V)(30.6)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)(20D))), Arr(((V)(33.2)), ((V)(68.6)))), Lit(ref _sh[192], _ln[192], ((V)(1D)), Arr(((V)(69.4)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)((-20D)))), Arr(((V)(66.8)), ((V)(68.6))))), Arr(Arr(((V)(52D)), ((V)(86D))), Arr(((V)(74D)), ((V)(92D))), Arr(((V)(92D)), ((V)(82D))), Arr(((V)(88D)), ((V)(66D)))), Arr(Arr(((V)(38D)), ((V)(47D))), Arr(((V)(62D)), ((V)(47D)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(81D)), ((V)((-18D)))), Arr(((V)(51D)), ((V)(90D)), ((V)((-35D)))), Arr(((V)(80D)), ((V)(94D)), ((V)((-36D)))), Arr(((V)(90D)), ((V)(71D)), ((V)((-26D))))), ((V)(4.6)), (true ? V.True : V.False), ((V)(13D)), ((V)((-20D))), (true ? V.True : V.False), (true ? V.True : V.False), ((V)(4D)), Arr(((V)("M36 55 Q27 52.5 18 52")), ((V)("M36 58 Q27 58.5 18 60")), ((V)("M64 55 Q73 52.5 82 52")), ((V)("M64 58 Q73 58.5 82 60"))), ((V)("M44 18 L45 24 M56 18 L55 24")), ((V)("M43 21 L44 28 M50 19 L50 27 M57 21 L56 28"))));
SetC(DEFS_42, "biscuit", NewObj(33).Put("G", ((V)(95.5))).Put("top", ((V)(16D))).Put("head", Arr(((V)(50D)), ((V)(44D)), ((V)(28D)))).Put("neck", Arr(((V)(50D)), ((V)(71D)))).Put("c", Lit(ref _sh[195], _ln[195], ((V)("#e8a45a")), ((V)("#e2a056")), ((V)("#7a4a2a")), ((V)("#c98a50")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#efae62")), Arr(((V)("#ffe2b8")), ((V)("#f2b56c")), ((V)("#d48a3e"))), Arr(((V)("#c98a50")), ((V)("#a8693a")), ((V)("#7c4724"))), ((V)("#ffe2b8")))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("#fff3e0")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[196], _ln[196], ((V)((-1D))), (true ? V.True : V.False), Arr(((V)(19D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)(14D))), Arr(((V)(27D)), ((V)(30D))), Arr(((V)(15D)), ((V)(58D))), ((V)("M28 26 Q14 22 10 36 Q8 52 18 60 Q24 62 26 54 Q26 40 32 32Z"))), Lit(ref _sh[197], _ln[197], ((V)(1D)), (true ? V.True : V.False), Arr(((V)(81D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)((-14D)))), Arr(((V)(73D)), ((V)(30D))), Arr(((V)(85D)), ((V)(58D))), ((V)("M72 26 Q86 22 90 36 Q92 52 82 60 Q76 62 74 54 Q74 40 68 32Z"))))).Put("arms", Arr(Lit(ref _sh[198], _ln[198], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[199], _ln[199], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("tailW", ((V)(6D))).Put("tailRoot", Arr(Arr(((V)(62D)), ((V)(86D))), Arr(((V)(67D)), ((V)(83D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51D)), ((V)(79D)), ((V)((-31D)))), Arr(((V)(60D)), ((V)(74D)), ((V)((-34D)))), Arr(((V)(71D)), ((V)(62D)), ((V)((-27D)))))).Put("tailWag", ((V)(1.7))).Put("tailK", ((V)(8D))).Put("tailTaper", Arr(((V)(0.86)), ((V)(0.36)))).Put("tailShade", ((V)("#c9873f"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("faceExtra", Arr(Lit(ref _sh[200], _ln[200], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[201], _ln[201], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)("M44 22 Q50 18 56 22"))).Put("collar", Lit(ref _sh[203], _ln[203], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#ff6f86")), Lit(ref _sh[202], _ln[202], ((V)(64D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#c8445d")), ((V)("#ff9cb0"))))).Put("tag", Lit(ref _sh[204], _ln[204], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#ffd84a")))).V, ref _ic6442[3575]);
SetC(DEFS_42, "waffles", NewObj(34).Put("G", ((V)(95.5))).Put("top", ((V)(15D))).Put("head", Arr(((V)(50D)), ((V)(46D)), ((V)(30D)), ((V)(26.5)))).Put("neck", Arr(((V)(50D)), ((V)(72D)))).Put("c", Lit(ref _sh[205], _ln[205], ((V)("#e8953e")), ((V)("#e0903c")), ((V)("#fff1de")), ((V)("#ffd29a")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#eda052")), Arr(((V)("#ffd29a")), ((V)("#e8953e")), ((V)("#b86424"))), ((V)("#ffd29a")))).Put("grads", Lit(ref _sh[206], _ln[206], Arr(Arr(((V)("0")), ((V)("#fffaf2"))), Arr(((V)("0.6")), ((V)("#fff1de"))), Arr(((V)("1")), ((V)("#f0d9b8")))))).Put("headD", ((V)("M50 20 Q57.38 14.9 61.86 21.98 Q71 19.63 71.92 27.62 Q81.44 28.38 78.64 36.05 Q87.08 39.81 81 46 Q87.08 52.19 78.64 55.95 Q81.44 63.62 71.92 64.38 Q71 72.37 61.86 70.02 Q57.38 77.1 50 72 Q42.62 77.1 38.14 70.02 Q29 72.37 28.08 64.38 Q18.56 63.62 21.36 55.95 Q12.92 52.19 19 46 Q12.92 39.81 21.36 36.05 Q18.56 28.38 28.08 27.62 Q29 19.63 38.14 21.98 Q42.62 14.9 50 20Z"))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("url(#wcr)")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[207], _ln[207], ((V)((-1D))), Arr(((V)(33D)), ((V)(34D))), Arr(((V)(28D)), ((V)(7D))), ((V)("M24 40 Q18 14 28 6 Q40 14 42 34Z"))), Lit(ref _sh[208], _ln[208], ((V)(1D)), Arr(((V)(67D)), ((V)(34D))), Arr(((V)(72D)), ((V)(7D))), ((V)("M76 40 Q82 14 72 6 Q60 14 58 34Z"))))).Put("arms", Arr(Lit(ref _sh[209], _ln[209], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[210], _ln[210], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(50D)), ((V)(79D)), ((V)((-22.5)))), Arr(((V)(51D)), ((V)(77D)), ((V)((-25.5)))), Arr(((V)(52.5)), ((V)(74D)), ((V)((-26.5)))))).Put("tailWag", ((V)(1.9))).Put("tailK", ((V)(8.5))).Put("tailTaper", Arr(((V)(0.92)), ((V)(0.78)))).Put("tailShade", ((V)("#b86424"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("tufts", Arr(Lit(ref _sh[211], _ln[211], Arr(((V)(26D)), ((V)(58D))), ((V)("M26 49 Q29.06 46.57 30.5 50.21 Q34.37 49.63 33.79 53.5 Q37.43 54.94 35 58 Q37.43 61.06 33.79 62.5 Q34.37 66.37 30.5 65.79 Q29.06 69.43 26 67 Q22.94 69.43 21.5 65.79 Q17.63 66.37 18.21 62.5 Q14.57 61.06 17 58 Q14.57 54.94 18.21 53.5 Q17.63 49.63 21.5 50.21 Q22.94 46.57 26 49Z"))), Lit(ref _sh[212], _ln[212], Arr(((V)(74D)), ((V)(58D))), ((V)("M74 49 Q77.06 46.57 78.5 50.21 Q82.37 49.63 81.79 53.5 Q85.43 54.94 83 58 Q85.43 61.06 81.79 62.5 Q82.37 66.37 78.5 65.79 Q77.06 69.43 74 67 Q70.94 69.43 69.5 65.79 Q65.63 66.37 66.21 62.5 Q62.57 61.06 65 58 Q62.57 54.94 66.21 53.5 Q65.63 49.63 69.5 50.21 Q70.94 46.57 74 49Z"))))).Put("faceExtra", Arr(Lit(ref _sh[213], _ln[213], ((V)("M50 30 Q54.77 28.38 57 30.8 Q63.02 30.42 62.12 33 Q67.79 33.96 64 36 Q67.79 38.04 62.12 39 Q63.02 41.58 57 41.2 Q54.77 43.62 50 42 Q45.23 43.62 43 41.2 Q36.98 41.58 37.88 39 Q32.21 38.04 36 36 Q32.21 33.96 37.88 33 Q36.98 30.42 43 30.8 Q45.23 28.38 50 30Z")), ((V)("url(#wcr)")), ((V)(0.85))), Lit(ref _sh[214], _ln[214], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[215], _ln[215], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))), Lit(ref _sh[216], _ln[216], ((V)("M47.5 61 Q50 67 52.5 61Z")), ((V)("#ff7f96"))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)(""))).Put("collar", Lit(ref _sh[218], _ln[218], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#b86424")), Lit(ref _sh[217], _ln[217], ((V)(66D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#7e3f12")), ((V)("#d9894a")), ((V)("#f2c48c"))))).Put("tag", Lit(ref _sh[219], _ln[219], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#fff8ee")), Arr(((V)("#ffffff")), ((V)("#efece6")), ((V)("#b3ada2")), ((V)("#8a8478"))))).V, ref _ic6442[3576]);
SetC(DEFS_42, "truffle", Lit(ref _sh[229], _ln[229], ((V)(95.5)), ((V)(21D)), Arr(((V)(50D)), ((V)(47D)), ((V)(30D)), ((V)(26D))), Arr(((V)(50D)), ((V)(72D))), Lit(ref _sh[220], _ln[220], ((V)("#f095ad")), ((V)("#f4a3b8")), ((V)("#d9718f")), ((V)("#f59ab2")), ((V)("#ff9fb6")), ((V)("#b8506e")), ((V)("#ff7f9a")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#ffb3c6")), Arr(((V)("#ffe6ec")), ((V)("#ffb8c8")), ((V)("#ee8aa6")))), Lit(ref _sh[221], _ln[221], Arr(Arr(((V)("0")), ((V)("#fff6f8"))), Arr(((V)("0.6")), ((V)("#ffe2ea"))), Arr(((V)("1")), ((V)("#f7c3d1"))))), Arr(((V)(50D)), ((V)(77D)), ((V)(23D)), ((V)(15.5))), Arr(((V)(50D)), ((V)(80D)), ((V)(14D)), ((V)(10D)), ((V)("url(#pcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Arr(((V)(0D)), ((V)(3.2)), ((V)(5.6)), ((V)(1.6)))), Arr(Lit(ref _sh[222], _ln[222], ((V)((-1D))), Arr(((V)(32D)), ((V)(30D))), Arr(((V)(27D)), ((V)(13.5))), ((V)("M25 33 Q16 16 28 13 Q38 16 39 27 Z")), ((V)("M27 28 Q22 18 29 17 Q35 19 35 26 Z"))), Lit(ref _sh[223], _ln[223], ((V)(1D)), Arr(((V)(68D)), ((V)(30D))), Arr(((V)(73D)), ((V)(13.5))), ((V)("M75 33 Q84 16 72 13 Q62 16 61 27 Z")), ((V)("M73 28 Q78 18 71 17 Q65 19 65 26 Z")))), Arr(Lit(ref _sh[224], _ln[224], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[225], _ln[225], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3))))), Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D)))), Arr(Arr(((V)(37D)), ((V)(43.5))), Arr(((V)(63D)), ((V)(43.5)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51.5)), ((V)(79D)), ((V)((-24D)))), Arr(((V)(58D)), ((V)(77D)), ((V)((-28D)))), Arr(((V)(66D)), ((V)(76D)), ((V)((-27D)))), Arr(((V)(73D)), ((V)(75D)), ((V)((-24D)))), Arr(((V)(78D)), ((V)(72D)), ((V)((-21D)))), Arr(((V)(79.5)), ((V)(68.5)), ((V)((-19.5)))), Arr(((V)(77D)), ((V)(66.5)), ((V)((-19.5)))), Arr(((V)(74.5)), ((V)(68D)), ((V)((-20.5)))), Arr(((V)(75.5)), ((V)(71D)), ((V)((-21.5)))), Arr(((V)(78D)), ((V)(71.5)), ((V)((-21D))))), ((V)(1.3)), ((V)(2.1)), Arr(((V)(1D)), ((V)(0.78))), ((V)("#d9718f")), Arr(((V)(50D)), ((V)(56D)), ((V)(10D)), ((V)(7D))), V.Null, Arr(((V)(50D)), ((V)(64.6)), ((V)(4.6))), Arr(Arr(((V)(27D)), ((V)(54D))), Arr(((V)(73D)), ((V)(54D)))), Arr(Lit(ref _sh[226], _ln[226], ((V)("M44.60 56.00 C44.60 54.62 45.36 53.50 46.30 53.50 C47.24 53.50 48.00 54.62 48.00 56.00 C48.00 57.38 47.24 58.50 46.30 58.50 C45.36 58.50 44.60 57.38 44.60 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[227], _ln[227], ((V)("M52.00 56.00 C52.00 54.62 52.76 53.50 53.70 53.50 C54.64 53.50 55.40 54.62 55.40 56.00 C55.40 57.38 54.64 58.50 53.70 58.50 C52.76 58.50 52.00 57.38 52.00 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[228], _ln[228], ((V)("M44.50 52.60 C44.50 51.99 45.84 51.50 47.50 51.50 C49.16 51.50 50.50 51.99 50.50 52.60 C50.50 53.21 49.16 53.70 47.50 53.70 C45.84 53.70 44.50 53.21 44.50 52.60Z")), ((V)("#ffffff")), ((V)(0.45)))), Arr(), ((V)("")), ((V)(""))), ref _ic6442[3577]);
SetC(DEFS_42, "ribbit", Lit(ref _sh[242], _ln[242], ((V)(95.5)), ((V)(19D)), Arr(((V)(50D)), ((V)(46D)), ((V)(34D)), ((V)(27D))), Arr(((V)(50D)), ((V)(70D))), Lit(ref _sh[230], _ln[230], ((V)("#b9e88e")), ((V)("#9fdb66")), ((V)("#fff2b8")), ((V)("#3f7a26")), ((V)("#ff4f86")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#9fdb66")), Arr(((V)("#ecffc6")), ((V)("#9fdb66")), ((V)("#5fa63a")))), Lit(ref _sh[231], _ln[231], Arr(Arr(((V)("0")), ((V)("#fffbe2"))), Arr(((V)("0.6")), ((V)("#fff2b8"))), Arr(((V)("1")), ((V)("#f2dc8c"))))), Arr(((V)(50D)), ((V)(78D)), ((V)(23D)), ((V)(15D))), Arr(((V)(50D)), ((V)(81D)), ((V)(15D)), ((V)(10D)), ((V)("url(#fcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(34D)), ((V)(90D))), Arr(((V)(66D)), ((V)(90D)))), Arr(((V)(10.5)), ((V)(5D)), ((V)(8D))), Arr(Arr(((V)((-5D))), ((V)(3.2)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(0D)), ((V)(4D)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(5D)), ((V)(3.2)), ((V)(2.3)), ((V)(2.1)))), Arr(Lit(ref _sh[232], _ln[232], Arr(((V)(33D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M21.00 31.00 C21.00 24.37 26.37 19.00 33.00 19.00 C39.63 19.00 45.00 24.37 45.00 31.00 C45.00 37.63 39.63 43.00 33.00 43.00 C26.37 43.00 21.00 37.63 21.00 31.00Z")), ((V)("url(#g)"))), Lit(ref _sh[233], _ln[233], Arr(((V)(67D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M55.00 31.00 C55.00 24.37 60.37 19.00 67.00 19.00 C73.63 19.00 79.00 24.37 79.00 31.00 C79.00 37.63 73.63 43.00 67.00 43.00 C60.37 43.00 55.00 37.63 55.00 31.00Z")), ((V)("url(#g)")))), (true ? V.True : V.False), Arr(), Arr(Lit(ref _sh[234], _ln[234], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)(15D))), Arr(((V)(33.1)), ((V)(69.5)))), Lit(ref _sh[235], _ln[235], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(66.9)), ((V)(69.5))))), Arr(Arr(((V)(33.5)), ((V)(32D))), Arr(((V)(66.5)), ((V)(32D)))), ((V)(5.6)), V.Null, V.Null, Arr(((V)(50D)), ((V)(52.4)), ((V)(3.8))), Arr(Arr(((V)(26D)), ((V)(56D))), Arr(((V)(74D)), ((V)(56D)))), Arr(Lit(ref _sh[236], _ln[236], ((V)("M41.80 37.00 C41.80 35.78 42.78 34.80 44.00 34.80 C45.22 34.80 46.20 35.78 46.20 37.00 C46.20 38.22 45.22 39.20 44.00 39.20 C42.78 39.20 41.80 38.22 41.80 37.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[237], _ln[237], ((V)("M55.40 38.50 C55.40 37.62 56.12 36.90 57.00 36.90 C57.88 36.90 58.60 37.62 58.60 38.50 C58.60 39.38 57.88 40.10 57.00 40.10 C56.12 40.10 55.40 39.38 55.40 38.50Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[238], _ln[238], ((V)("M21.20 48.00 C21.20 47.01 22.01 46.20 23.00 46.20 C23.99 46.20 24.80 47.01 24.80 48.00 C24.80 48.99 23.99 49.80 23.00 49.80 C22.01 49.80 21.20 48.99 21.20 48.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[239], _ln[239], ((V)("M75.00 47.00 C75.00 45.90 75.90 45.00 77.00 45.00 C78.10 45.00 79.00 45.90 79.00 47.00 C79.00 48.10 78.10 49.00 77.00 49.00 C75.90 49.00 75.00 48.10 75.00 47.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[240], _ln[240], ((V)("M45.60 47.00 C45.60 46.50 46.00 46.10 46.50 46.10 C47.00 46.10 47.40 46.50 47.40 47.00 C47.40 47.50 47.00 47.90 46.50 47.90 C46.00 47.90 45.60 47.50 45.60 47.00Z")), ((V)("#3f7a26"))), Lit(ref _sh[241], _ln[241], ((V)("M52.60 47.00 C52.60 46.50 53.00 46.10 53.50 46.10 C54.00 46.10 54.40 46.50 54.40 47.00 C54.40 47.50 54.00 47.90 53.50 47.90 C53.00 47.90 52.60 47.50 52.60 47.00Z")), ((V)("#3f7a26")))), Arr(), ((V)("")), ((V)(""))), ref _ic6442[3578]);
REST_43 = NewObj(55).Put("sblur", ((V)(0D))).Put("x", ((V)(0D))).Put("lift", ((V)(0D))).Put("tilt", ((V)(0D))).Put("sq", ((V)(0D))).Put("lean", ((V)(0D))).Put("bend", ((V)(0D))).Put("spin", ((V)(0D))).Put("turn", ((V)(0D))).Put("hyaw", ((V)(0D))).Put("twist", ((V)(0D))).Put("pitch", ((V)(0D))).Put("htilt", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("earL", ((V)(0D))).Put("earR", ((V)(0D))).Put("wag", ((V)(0D))).Put("curl", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).Put("close", ((V)(0D))).Put("sl", ((V)(0D))).Put("winkL", ((V)(0D))).Put("winkR", ((V)(0D))).Put("hap", ((V)(0D))).Put("wide", ((V)(0D))).Put("smile", ((V)(0D))).Put("open", ((V)(0D))).Put("mw", ((V)(1D))).Put("frown", ((V)(0D))).Put("blush", ((V)(0D))).Put("hLx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hLz", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hRy", ((V)(0D))).Put("hRz", ((V)(0D))).Put("puff", ((V)(0D))).Put("tongue", ((V)(0D))).Put("sqz", ((V)(0D))).Put("cross", ((V)(0D))).Put("teary", ((V)(0D))).Put("red", ((V)(0D))).Put("green", ((V)(0D))).Put("sit", ((V)(0D))).Put("bristle", ((V)(0D))).Put("dbb", ((V)(0D))).Put("dbh", ((V)(0D))).Put("dbs", ((V)(0D))).Put("wsk", ((V)(0D))).Put("prs", ((V)(0D))).Put("noArm", ((V)(0D))).V;
AR_44 = Fn((V _arrowThis7083, int _argc7076, V K_7082, V _a7079, V _a7080, V _a7081, V[] _rest7077) => {
return Lit(ref _sh[243], _ln[243], K_7082, K_7082);
}, 1, "", true);
ER_45 = Fn((V _arrowThis7091, int _argc7084, V K_7090, V _a7087, V _a7088, V _a7089, V[] _rest7085) => {
return Lit(ref _sh[244], _ln[244], K_7090, K_7090);
}, 1, "", true);
STATES_46 = Lit(ref _sh[255], _ln[255], Lit(ref _sh[246], _ln[246], ((V)(8400D)), (true ? V.True : V.False), Lit(ref _sh[245], _ln[245], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(4200D)), ((V)(0.012)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(0.9)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.9))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(1.4)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-1.4))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(9D)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-9D))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(5200D)), ((V)(0D))), Arr(((V)(5280D)), ((V)((-9D))), ((V)("o"))), Arr(((V)(5420D)), ((V)(4D)), ((V)("io"))), Arr(((V)(5600D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[248], _ln[248], ((V)(6590D)), ((V)(0.4)), ((V)(0D)), Arr(Arr(((V)(1080D)), ((V)("blink"))), Arr(((V)(3740D)), ((V)("blink"))), Arr(((V)(5350D)), ((V)("blink")))), Lit(ref _sh[247], _ln[247], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)((-0.85))), ((V)("o"))), Arr(((V)(420D)), ((V)((-0.85))), ((V)("l"))), Arr(((V)(580D)), ((V)(0.85)), ((V)("o"))), Arr(((V)(880D)), ((V)(0.85)), ((V)("l"))), Arr(((V)(1080D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1780D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1940D)), ((V)((-0.8))), ((V)("o"))), Arr(((V)(2240D)), ((V)((-0.8))), ((V)("l"))), Arr(((V)(3740D)), ((V)(0.8)), ((V)("io"))), Arr(((V)(3990D)), ((V)(0.8)), ((V)("l"))), Arr(((V)(4190D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1780D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1940D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(2240D)), ((V)((-0.6))), ((V)("l"))), Arr(((V)(3740D)), ((V)((-0.55))), ((V)("io"))), Arr(((V)(3990D)), ((V)((-0.55))), ((V)("l"))), Arr(((V)(4190D)), ((V)(0.8)), ((V)("io"))), Arr(((V)(4890D)), ((V)(0.8)), ((V)("l"))), Arr(((V)(5090D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)(9D)), ((V)("io"))), Arr(((V)(1880D)), ((V)(9D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5350D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(5850D)), ((V)((-8D))), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(1880D)), ((V)((-6D))), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4050D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4500D)), ((V)(3D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(3D)), ((V)("l"))), Arr(((V)(5350D)), ((V)(4D)), ((V)("io"))), Arr(((V)(5850D)), ((V)(4D)), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)(4D)), ((V)("io"))), Arr(((V)(1880D)), ((V)(4D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4050D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4500D)), ((V)(3D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(3D)), ((V)("l"))), Arr(((V)(5350D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(5850D)), ((V)((-6D))), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1880D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2300D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(3050D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3800D)), ((V)(0.5)), ((V)("o"))), Arr(((V)(4050D)), ((V)(0.5)), ((V)("l"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1880D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0.06)), ((V)("io"))), Arr(((V)(3050D)), ((V)(0.12)), ((V)("i"))), Arr(((V)(3800D)), ((V)(0.06)), ((V)("o"))), Arr(((V)(4050D)), ((V)(0.06)), ((V)("l"))), Arr(((V)(4500D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(4950D)), ((V)((-0.2))), ((V)("l"))), Arr(((V)(5350D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(4950D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5350D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0.6)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-0.22))), ((V)("io"))), Arr(((V)(4000D)), ((V)(0.22)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(4000D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)(10D)), ((V)("io"))), Arr(((V)(4000D)), ((V)((-10D))), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1150D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1550D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(1950D)), ((V)(1.5)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-3.3))), ((V)("io"))), Arr(((V)(4000D)), ((V)(3.3)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(5000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5450D)), ((V)((-1.5))), ((V)("io"))), Arr(((V)(5950D)), ((V)((-1.5))), ((V)("l"))), Arr(((V)(6350D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2560D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(4060D)), ((V)(2D)), ((V)("io"))), Arr(((V)(4660D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2560D)), ((V)(2D)), ((V)("io"))), Arr(((V)(4060D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(4660D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2060D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(4000D)), ((V)(6D)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2060D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)(6D)), ((V)("io"))), Arr(((V)(4000D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(4100D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4550D)), ((V)(0.025)), ((V)("io"))), Arr(((V)(5000D)), ((V)(0.025)), ((V)("l"))), Arr(((V)(5400D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[249], _ln[249], ((V)(5400D)), ((V)(1800D)), NewObj(8).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)((-0.05))), ((V)("o"))), Arr(((V)(480D)), ((V)(0.38)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.4)), ((V)("l"))), Arr(((V)(1030D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(1180D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(1340D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(1520D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.85)), ((V)("o"))), Arr(((V)(920D)), ((V)(0.85))), Arr(((V)(1040D)), ((V)(0D)), ((V)("o"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(1D)), ((V)("o"))), Arr(((V)(1500D)), ((V)(1D))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0.45)), ((V)("o"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(980D)), ((V)(0D))), Arr(((V)(1110D)), ((V)(3.5)), ((V)("o"))), Arr(((V)(1240D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(18D)), ((V)("io"))), Arr(((V)(900D)), ((V)(20D))), Arr(((V)(1050D)), ((V)((-4D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(12D)), ((V)("io"))), Arr(((V)(900D)), ((V)(14D))), Arr(((V)(1050D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(1000D)), ((V)(0.6))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[250], _ln[250], ((V)(5400D)), Arr(Arr(((V)(1750D)), ((V)("blink"))), Arr(((V)(4450D)), ((V)("blink")))), NewObj(7).Put("spin", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-25D))), ((V)("io"))), Arr(((V)(1450D)), ((V)(375D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(360D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(360D))), Arr(((V)(3200D)), ((V)(335D)), ((V)("io"))), Arr(((V)(4150D)), ((V)(735D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(720D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(900D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3600D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(700D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(1250D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(1600D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(3400D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(3950D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(4300D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(550D)), ((V)(0D))), Arr(((V)(850D)), ((V)(4D)), ((V)("o"))), Arr(((V)(1200D)), ((V)(4D))), Arr(((V)(1450D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3250D)), ((V)(0D))), Arr(((V)(3550D)), ((V)(4D)), ((V)("o"))), Arr(((V)(3900D)), ((V)(4D))), Arr(((V)(4150D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(750D)), ((V)(35D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(35D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(3450D)), ((V)(35D)), ((V)("o"))), Arr(((V)(4000D)), ((V)(35D))), Arr(((V)(4200D)), ((V)(0D)), ((V)("io")))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(1700D)), ((V)(0.7))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(4400D)), ((V)(0.7))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(1D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(1D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(1D))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[251], _ln[251], ((V)(5700D)), ((V)(1900D)), NewObj(7).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0.24)), ((V)("io"))), Arr(((V)(410D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(640D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(780D)), ((V)((-0.12))), ((V)("i"))), Arr(((V)(820D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(960D)), ((V)((-0.07))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.035)), ((V)("io"))), Arr(((V)(1260D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)(0D))), Arr(((V)(620D)), ((V)(18D)), ((V)("o"))), Arr(((V)(820D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(460D)), ((V)(38D)), ((V)("o"))), Arr(((V)(700D)), ((V)(26D)), ((V)("io"))), Arr(((V)(830D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(450D)), ((V)(10D)), ((V)("o"))), Arr(((V)(650D)), ((V)(2D)), ((V)("io"))), Arr(((V)(830D)), ((V)(12D)), ((V)("o"))), Arr(((V)(1000D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io")))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(450D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(850D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(500D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(820D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(430D)), ((V)(0D)), ((V)("io"))), Arr(((V)(800D)), ((V)(0D))), Arr(((V)(840D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[252], _ln[252], ((V)(7200D)), ((V)(2400D)), NewObj(10).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(270D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(600D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(640D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(760D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(860D)), ((V)(0.18)), ((V)("io"))), Arr(((V)(930D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(1140D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(1260D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(1300D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(1440D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)(13D)), ((V)("o"))), Arr(((V)(640D)), ((V)(0D)), ((V)("i"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(13D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("i"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-7D))), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(7D)), ((V)("io"))), Arr(((V)(1360D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(720D)), ((V)(4D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(3D)), ((V)("io"))), Arr(((V)(1380D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(330D)), ((V)(48D)), ((V)("o"))), Arr(((V)(640D)), ((V)(40D))), Arr(((V)(700D)), ((V)(24D)), ((V)("io"))), Arr(((V)(860D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(990D)), ((V)(48D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(40D))), Arr(((V)(1400D)), ((V)(24D)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io")))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(16D)), ((V)("io"))), Arr(((V)(600D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(900D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(1500D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1800D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(2100D)), ((V)(10D)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.5))))).Put("ly", Arr(Arr(((V)(0D)), ((V)((-0.3)))))).V), Lit(ref _sh[253], _ln[253], ((V)(5200D)), Arr(Arr(((V)(2400D)), ((V)("blink2")))), NewObj(14).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0.16)), ((V)("o"))), Arr(((V)(380D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(700D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(900D)), ((V)(0.12)), ((V)("o"))), Arr(((V)(1050D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)(0.1)), ((V)("o"))), Arr(((V)(3900D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(4200D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(4350D)), ((V)(0.08)), ((V)("o"))), Arr(((V)(4550D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(560D)), ((V)(9D)), ((V)("o"))), Arr(((V)(880D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3820D)), ((V)(0D))), Arr(((V)(4020D)), ((V)(6D)), ((V)("o"))), Arr(((V)(4300D)), ((V)(0D)), ((V)("i"))))).Put("x", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(880D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(2500D)), ((V)((-7D)))), Arr(((V)(3300D)), ((V)(0D)), ((V)("io"))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-5D))), ((V)("o"))), Arr(((V)(880D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1100D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(900D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io"))))).Put("wide", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(340D)), ((V)(1D)), ((V)("o"))), Arr(((V)(2300D)), ((V)(1D))), Arr(((V)(2700D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.3))), Arr(((V)(3800D)), ((V)(1D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(1D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.7)), ((V)("o"))), Arr(((V)(1900D)), ((V)(0.65))), Arr(((V)(2300D)), ((V)(0.15)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.1))), Arr(((V)(3800D)), ((V)(0.65)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.55))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(280D)), ((V)(1D))), Arr(((V)(360D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(2300D)), ((V)(0.6))), Arr(((V)(2700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(1D))), Arr(((V)(3800D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.6))), Arr(((V)(4900D)), ((V)(1D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)(34D)), ((V)("o"))), Arr(((V)(1900D)), ((V)(30D))), Arr(((V)(2400D)), ((V)(8D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(8D))), Arr(((V)(3800D)), ((V)(34D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(30D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-12D))), ((V)("o"))), Arr(((V)(1700D)), ((V)((-10D)))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)((-10D))), ((V)("o"))), Arr(((V)(4500D)), ((V)((-8D)))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Put("lx", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2500D)), ((V)(0D))), Arr(((V)(2650D)), ((V)((-0.9))), ((V)("o"))), Arr(((V)(3000D)), ((V)((-0.9)))), Arr(((V)(3150D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(3550D)), ((V)(0.9))), Arr(((V)(3700D)), ((V)(0D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2550D)), ((V)(0D))), Arr(((V)(2900D)), ((V)((-0.35))), ((V)("io"))), Arr(((V)(3100D)), ((V)((-0.35)))), Arr(((V)(3450D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(3600D)), ((V)(0.35))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.25)), ((V)("o"))), Arr(((V)(1500D)), ((V)(0.2))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(2000D)), ((V)(0.6))), Arr(((V)(2600D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[254], _ln[254], ((V)(9000D)), (true ? V.True : V.False), Arr(Arr(((V)(8550D)), ((V)("blink2")))), NewObj(10).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.9))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(1D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(1100D)), ((V)((-0.08)))), Arr(((V)(1500D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(2800D)), ((V)(0.05))), Arr(((V)(4100D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(5400D)), ((V)(0.03)), ((V)("s"))), Arr(((V)(6700D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(8000D)), ((V)(0.05)), ((V)("s"))), Arr(((V)(8250D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(8500D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(8800D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(36D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(36D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io")))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(2300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(2800D)), ((V)(1D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(1D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("o"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.4))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2800D)), ((V)((-0.4))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.4)))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(7D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(7D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(8D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(8D))), Arr(((V)(8300D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io")))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(8200D)), ((V)(0.3))), Arr(((V)(8400D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3400D)), ((V)((-0.3))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.3)))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io"))))).V));
RELEASE_47 = Lit(ref _sh[256], _ln[256], ((V)(1000D)), NewObj(5).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(3D)), ((V)("o"))), Arr(((V)(270D)), ((V)(0D)), ((V)("i"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(700D)), ((V)(0.8))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(300D)), ((V)(6D)), ((V)("io"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io")))))).V);
POKE_48 = Fn((V _arrowThis7099, int _argc7092, V s_7098, V _a7095, V _a7096, V _a7097, V[] _rest7093) => {
return Lit(ref _sh[258], _ln[258], ((V)(1100D)), Lit(ref _sh[257], _ln[257], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)((4D * ToNum(s_7098)))), ((V)("o"))), Arr(((V)(300D)), ((V)(((-1.6) * ToNum(s_7098)))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(40D)), ((V)(1D)), ((V)("o"))), Arr(((V)(170D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(850D)), ((V)(0.3))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)(0.06)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(380D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(580D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(680D)), ((V)((-0.01))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))))));
}, 1, "", true);
HYAW_49 = New(GV("Set", ref _ic6442[3579]), Arr());
SOFT_50 = New(GV("Set", ref _ic6442[3580]), Arr(((V)("mittens")), ((V)("biscuit")), ((V)("prickle")), ((V)("nibbles")), ((V)("quill")), ((V)("poppy")), ((V)("duchess")), ((V)("mamapaws")), ((V)("waffles")), ((V)("truffle")), ((V)("ribbit"))));
DENT_52 = Lit(ref _sh[260], _ln[260], ((V)(600D)), Lit(ref _sh[259], _ln[259], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(50D)), ((V)(0.05)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(360D)), ((V)(0D)), ((V)("io"))))));
PRE_57 = Lit(ref _sh[284], _ln[284], Lit(ref _sh[261], _ln[261], ((V)(3D)), ((V)(9D)), ((V)((-6D))), ((V)(90D)), ((V)(650D)), Arr(((V)(0.5)), ((V)(0.9))), Arr(((V)("#d9a35a")), ((V)("#b77a3a")), ((V)("#f0c890"))), ((V)("dot"))), Lit(ref _sh[262], _ln[262], ((V)(5D)), ((V)(20D)), ((V)((-16D))), ((V)(80D)), ((V)(750D)), Arr(((V)(0.7)), ((V)(1.2))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[263], _ln[263], ((V)(8D)), ((V)(28D)), ((V)((-28D))), ((V)(95D)), ((V)(820D)), Arr(((V)(0.8)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[264], _ln[264], ((V)(1D)), ((V)(0.6)), ((V)(3D)), ((V)(16D)), ((V)(1150D)), Arr(((V)(1D)), ((V)(1.2))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[265], _ln[265], ((V)(2D)), ((V)(5D)), ((V)(24D)), ((V)((-15D))), ((V)(75D)), ((V)(760D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop")), ((V)(1D))), Lit(ref _sh[266], _ln[266], ((V)(2D)), ((V)(7D)), ((V)((-9D))), ((V)((-3D))), ((V)(1700D)), Arr(((V)(1.2)), ((V)(2.6))), ((V)("bubble"))), Lit(ref _sh[267], _ln[267], ((V)(1D)), ((V)(3D)), ((V)(7D)), ((V)((-6D))), ((V)((-1.5))), ((V)(2600D)), Arr(((V)(3.6)), ((V)(4.6))), ((V)("bubble")), ((V)(1D))), Lit(ref _sh[268], _ln[268], ((V)(4D)), ((V)(16D)), ((V)((-6D))), ((V)(0D)), ((V)(700D)), Arr(((V)(1.4)), ((V)(2.4))), Arr(((V)("#fff3a0")), ((V)("#ffffff"))), ((V)("star"))), Lit(ref _sh[269], _ln[269], ((V)(1D)), ((V)(7D)), ((V)((-12D))), ((V)((-2D))), ((V)(1300D)), Arr(((V)(0.8)), ((V)(1.1))), ((V)("heart"))), Lit(ref _sh[270], _ln[270], ((V)(1D)), ((V)(7D)), ((V)((-7D))), ((V)((-1D))), ((V)(1900D)), Arr(((V)(1D)), ((V)(1.3))), Arr(((V)("#8fae55")), ((V)("#a3c266"))), ((V)("wave"))), Lit(ref _sh[271], _ln[271], ((V)(2D)), ((V)(3D)), ((V)((-13D))), ((V)((-4D))), ((V)(900D)), Arr(((V)(1.6)), ((V)(2.6))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[272], _ln[272], ((V)(2D)), ((V)(9D)), ((V)((-3D))), ((V)(0D)), ((V)(1300D)), Arr(((V)(1.6)), ((V)(2.8))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[273], _ln[273], ((V)(1D)), ((V)(2D)), ((V)(20D)), ((V)((-10D))), ((V)(70D)), ((V)(800D)), Arr(((V)(0.7)), ((V)(0.8))), Arr(((V)("#2a1a30"))), ((V)("seed")), ((V)(1D))), Lit(ref _sh[274], _ln[274], ((V)(9D)), ((V)(20D)), ((V)(2D)), ((V)(18D)), ((V)(620D)), Arr(((V)(0.5)), ((V)(1D))), Arr(((V)("#d6f2fc")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[275], _ln[275], ((V)(1D)), ((V)(9D)), ((V)((-11D))), ((V)((-2D))), ((V)(1400D)), Arr(((V)(1D)), ((V)(1D))), Arr(((V)("#8f3cf2")), ((V)("#ff5cc6")), ((V)("#2f7fd6"))), ((V)("note"))), Lit(ref _sh[276], _ln[276], ((V)(1D)), ((V)(0D)), ((V)(2D)), ((V)(20D)), ((V)(900D)), Arr(((V)(1.1)), ((V)(1.1))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[277], _ln[277], ((V)(1D)), ((V)(0D)), ((V)(2.2)), ((V)((-24D))), ((V)(120D)), ((V)(3600D)), Arr(((V)(1D)), ((V)(1.15))), ((V)("duck")), ((V)(1D)), ((V)(1D))), Lit(ref _sh[278], _ln[278], ((V)(3D)), ((V)(8D)), ((V)((-2D))), ((V)(5D)), ((V)(1500D)), Arr(((V)(0.35)), ((V)(0.75))), Arr(((V)("#fff1d6")), ((V)("#d2b6f4")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[279], _ln[279], ((V)(4D)), ((V)(22D)), ((V)((-22D))), ((V)(90D)), ((V)(950D)), Arr(((V)(0.7)), ((V)(0.9))), Arr(((V)("#ffd84a")), ((V)("#7cc8ff")), ((V)("#9be38a")), ((V)("#ffffff")), ((V)("#ff5cc6"))), ((V)("seed"))), Lit(ref _sh[280], _ln[280], ((V)(3D)), ((V)(10D)), ((V)(2D)), ((V)(70D)), ((V)(900D)), Arr(((V)(0.45)), ((V)(0.75))), Arr(((V)("#ffffff")), ((V)("#f2f0ff")), ((V)("#fffbe6"))), ((V)("dot"))), Lit(ref _sh[281], _ln[281], ((V)(3D)), ((V)(14D)), ((V)((-15D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#e8352a")), ((V)("#ff5a4a")), ((V)("#c8241c"))), ((V)("drop"))), Lit(ref _sh[282], _ln[282], ((V)(4D)), ((V)(18D)), ((V)((-20D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.8)), ((V)(1.3))), Arr(((V)("#8a5a3a")), ((V)("#b07a52"))), ((V)("drop"))), Lit(ref _sh[283], _ln[283], ((V)(1D)), ((V)(3D)), ((V)(26D)), ((V)((-3D))), ((V)(0D)), ((V)(1000D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#9ad8cc")), ((V)("#7cc8ff"))), ((V)("wisp")), ((V)(1D))));
DUCK_62 = ((V)("<ellipse cx=\"0.2\" cy=\"-2\" rx=\"3.5\" ry=\"2.3\" fill=\"#e9a512\"/><ellipse cx=\"-0.2\" cy=\"-2.4\" rx=\"3.1\" ry=\"1.9\" fill=\"#ffd43b\"/><path d=\"M-3 -2.6 L-4.5 -4.2 L-2.4 -3.5Z\" fill=\"#ffd43b\"/><path d=\"M-1.6 -2.6 Q0 -1.2 1.4 -2.6\" stroke=\"#e9a512\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"1.95\" cy=\"-4.85\" r=\"1.85\" fill=\"#e9a512\"/><circle cx=\"1.8\" cy=\"-5\" r=\"1.75\" fill=\"#ffd43b\"/><ellipse cx=\"3.7\" cy=\"-4.6\" rx=\"1.05\" ry=\"0.5\" fill=\"#ff8a2a\"/><circle cx=\"2.4\" cy=\"-5.4\" r=\"0.36\" fill=\"#2a1a30\"/><ellipse cx=\"1.1\" cy=\"-5.8\" rx=\"0.6\" ry=\"0.35\" fill=\"#fff8d0\"/><ellipse cx=\"-1.2\" cy=\"-3.3\" rx=\"1\" ry=\"0.4\" fill=\"#fff8d0\" opacity=\"0.8\"/>"));
bub_63 = Fn((V _arrowThis7110, int _argc7100, V x_7106, V y_7107, V r_7108, V op_7109, V[] _rest7101) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N(H423(ToNum(x_7106))).S("\" cy=\"").N(H423(ToNum(y_7107))).S("\" r=\"").N(H423(ToNum(r_7108))).S("\" fill=\"#ffffff\" stroke=\"#cfe8f4\" stroke-width=\"0.35\" opacity=\"").N(H423(ToNum(op_7109))).S("\"/><circle cx=\"").N(H423((ToNum(x_7106) - (ToNum(r_7108) * 0.35)))).S("\" cy=\"").N(H423((ToNum(y_7107) - (ToNum(r_7108) * 0.38)))).S("\" r=\"").N(H423((ToNum(r_7108) * 0.26))).S("\" fill=\"#eaf7ff\" opacity=\"").N(H423(ToNum(op_7109))).S("\"/>").End()));
}, 4, "", true);
blinkC_66 = Fn((V _arrowThis7118, int _argc7111, V t_7117, V _a7114, V _a7115, V _a7116, V[] _rest7112) => {
MC[] _mc7119 = _mc;
return (LtN(t_7117, 0D) ? ((V)(0D)) : (LtN(t_7117, 75D) ? InvokeC(EZ_23, "i", ref _mc7119[804], ((V)((ToNum(t_7117) / 75D)))) : ((V)((LtN(t_7117, 105D) ? 1D : (LtN(t_7117, 240D) ? (1D - ToNum(InvokeC(EZ_23, "o", ref _mc7119[805], ((V)(((ToNum(t_7117) - 105D) / 135D)))))) : 0D))))));
}, 1, "", true);
FX_69 = NewObj(3).Put("sleep", Fn((V _self7120, int _argc7121, V I_7127, V t_7128, V _a7125, V _a7126, V[] _rest7122) => {
IC[] _ic7133 = _ic;
JsStrBuf h_7129 = null;
V x0_7130 = default;
V y0_7131 = default;
if (_self7120.IsNullish) _self7120 = GlobalV;
if ((LtN(t_7128, 2900D) || GtN(t_7128, 8150D))) {
return ((V)(""));
}
h_7129 = JsStrBuf.Local("");
{ V _t7132 = GetC(I_7127, "topW", ref _ic7133[3581]);
{ V _t7134 = ListOf(_t7132);
{ V _t7135 = GetIdx(_t7134, 0D);
x0_7130 = _t7135; }
{ V _t7136 = GetIdx(_t7134, 1D);
y0_7131 = _t7136; }
} }
{
double i_7137 = 0;
i_7137 = 0D;
while (true) {
if (!((i_7137 < 3D))) break;
double u_7139 = 0;
V x_7140 = default;
double y_7141 = 0;
u_7139 = ((((ToNum(t_7128) - 2900D) / 2600D) + (i_7137 / 3D)) % 1D);
x_7140 = Add(Add(Add(x0_7130, ((V)(16D))), ((V)((u_7139 * 14D)))), ((V)((FdLibm.Sin((u_7139 * TAU_12)) * 2D))));
y_7141 = (ToNum(Add(y0_7131, ((V)(4D)))) - (u_7139 * 22D));
h_7129.S("<text x=\"").N(H423(ToNum(x_7140))).S("\" y=\"").N(H423(y_7141)).S("\" font-family=\"Fredoka,sans-serif\" font-weight=\"700\" font-size=\"").N(H423((5D + (u_7139 * 5D)))).S("\" fill=\"#8f3cf2\" stroke=\"#ffffff\" stroke-width=\"0.6\" paint-order=\"stroke\" opacity=\"").N(H423(FdLibm.Sin((System.Math.PI * u_7139)))).S("\">z</text>");
i_7137++;
}
}
return ((V)(h_7129.Str));
return default;
}, 2, "sleep", false)).Put("happy", Fn((V _self7142, int _argc7143, V I_7149, V t_7150, V _a7147, V _a7148, V[] _rest7144) => {
JsStrBuf h_7151 = null;
if (_self7142.IsNullish) _self7142 = GlobalV;
h_7151 = JsStrBuf.Local("");
{
double i_7152 = 0;
i_7152 = 0D;
while (true) {
if (!((i_7152 < 8D))) break;
double a_7154 = 0;
double u_7155 = 0;
double r_7156 = 0;
a_7154 = (((i_7152 / 8D) * TAU_12) + (i_7152 * 0.7));
u_7155 = (((ToNum(t_7150) / 900D) + (i_7152 / 8D)) % 1D);
r_7156 = (36D * (0.55 + (0.45 * u_7155)));
h_7151.S("<path d=\"").V(Call(star4_41, V.Undef, ((V)((50D + (FdLibm.Cos(a_7154) * r_7156)))), ((V)((52D + ((FdLibm.Sin(a_7154) * r_7156) * 0.8)))), ((V)((1.2 + (2.2 * FdLibm.Sin((System.Math.PI * u_7155)))))))).S("\" fill=\"").S((NumTruthy((i_7152 % 2D)) ? "#fff3a0" : "#ffffff")).S("\" opacity=\"").N(H423(FdLibm.Sin((System.Math.PI * u_7155)))).S("\"/>");
i_7152++;
}
}
return ((V)(h_7151.Str));
return default;
}, 2, "happy", false)).Put("surprised", Fn((V _self7157, int _argc7158, V I_7164, V t_7165, V _a7162, V _a7163, V[] _rest7159) => {
MC[] _mc7190 = _mc;
IC[] _ic7172 = _ic;
double u_7166 = 0;
V x0_7167 = default;
V y0_7168 = default;
double a_7169 = 0;
JsStrBuf h_7170 = null;
if (_self7157.IsNullish) _self7157 = GlobalV;
u_7166 = H419(((ToNum(t_7165) - 300D) / 700D), 0D, 1D);
if (((u_7166 <= 0D) || (u_7166 >= 1D))) {
return ((V)(""));
}
{ V _t7171 = GetC(I_7164, "topW", ref _ic7172[3582]);
{ V _t7173 = ListOf(_t7171);
{ V _t7174 = GetIdx(_t7173, 0D);
x0_7167 = _t7174; }
{ V _t7175 = GetIdx(_t7173, 1D);
y0_7168 = _t7175; }
} }
a_7169 = FdLibm.Sin((System.Math.PI * u_7166));
h_7170 = new JsStrBuf("");
InvokeC(Arr(((V)((-34D))), ((V)(0D)), ((V)(34D))), "forEach", ref _mc7190[806], Fn((V _arrowThis7183, int _argc7176, V d_7182, V _a7179, V _a7180, V _a7181, V[] _rest7177) => {
double r_7184 = 0;
double s_7185 = 0;
V x1_7186 = default;
double y1_7187 = 0;
V x2_7188 = default;
double y2_7189 = 0;
r_7184 = (ToNum(d_7182) * D2R_11);
s_7185 = (6D + (u_7166 * 4D));
x1_7186 = Add(x0_7167, ((V)((FdLibm.Sin(r_7184) * s_7185))));
y1_7187 = ((ToNum(y0_7168) - 3D) - (FdLibm.Cos(r_7184) * s_7185));
x2_7188 = Add(x0_7167, ((V)((FdLibm.Sin(r_7184) * (s_7185 + 5D)))));
y2_7189 = ((ToNum(y0_7168) - 3D) - (FdLibm.Cos(r_7184) * (s_7185 + 5D)));
h_7170.S("<path d=\"M").N(H423(ToNum(x1_7186))).S(" ").N(H423(y1_7187)).S(" L").N(H423(ToNum(x2_7188))).S(" ").N(H423(y2_7189)).S("\" stroke=\"#8f3cf2\" stroke-width=\"1.6\" stroke-linecap=\"round\" opacity=\"").N(H423(a_7169)).S("\"/>");
return default;
}, 1, "", true));
return ((V)(h_7170.Str));
return default;
}, 2, "surprised", false)).V;
AOID_71 = 0D;
ALL_76 = New(GV("Set", ref _ic6442[3583]));
raf_77 = ((V)(0D));
last_78 = ((V)(0D));
UID_79 = 0D;
kick_81 = Fn((V _arrowThis7197, int _argc7191, V _a7193, V _a7194, V _a7195, V _a7196, V[] _rest7192) => {
IC[] _ic7198 = _ic;
if (!(Truthy(raf_77))) {
last_78 = ((V)(0D));
raf_77 = Call(GV("requestAnimationFrame", ref _ic7198[3584]), V.Undef, loop_80);
}
return default;
}, 0, "", true);
Call(GV("setInterval", ref _ic6442[3591]), V.Undef, Fn((V _arrowThis7217, int _argc7211, V _a7213, V _a7214, V _a7215, V _a7216, V[] _rest7212) => {
MC[] _mc7219 = _mc;
IC[] _ic7218 = _ic;
V n_7206 = default;
n_7206 = InvokeC(GV("performance", ref _ic7218[3588]), "now", ref _mc7219[808]);
if (Truthy((GetC(ALL_76, "size", ref _ic7218[3589]) is var _t7220 && !Truthy(_t7220) ? _t7220 : (((ToNum(n_7206) - ToNum(last_78)) > 80D) ? V.True : V.False)))) {
V r_7210 = default;
r_7210 = raf_77;
raf_77 = ((V)(0D));
if (Truthy(r_7210)) {
Call(GV("cancelAnimationFrame", ref _ic7218[3590]), V.Undef, r_7210);
}
Call(loop_80, V.Undef, n_7206);
}
return default;
}, 0, "", true), ((V)(50D)));
LPARTS_82 = Arr(Arr(((V)("mane")), ((V)(40D))), Arr(((V)("tail")), ((V)(16D)), ((V)("tube"))), Arr(((V)("body")), ((V)(36D))), Arr(((V)("earL")), ((V)(18D)), ((V)("tube"))), Arr(((V)("earR")), ((V)(18D)), ((V)("tube"))), Arr(((V)("head")), ((V)(40D))), Arr(((V)("armL")), ((V)(16D))), Arr(((V)("armR")), ((V)(16D))), Arr(((V)("footL")), ((V)(13D))), Arr(((V)("footR")), ((V)(13D))));
LOCC_83 = Lit(ref _sh[285], _ln[285], Arr(Arr(((V)("head")), ((V)(0.75))), Arr(((V)("armL")), ((V)(0.6))), Arr(((V)("armR")), ((V)(0.6)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.6)))));
LRECT_84 = ((V)("M-90 -110H190V210H-90Z "));
LOOK0_85 = Lit(ref _sh[286], _ln[286], Arr(((V)(0.75)), ((V)(0.55))), ((V)(0.5)), ((V)(0.42)), ((V)("#fff4dc")), ((V)(1.05)), ((V)(0D)), ((V)(1D)));
MODES_86 = NewObj(4).Put("1", Lit(ref _sh[287], _ln[287], ((V)(0D)))).Put("2", Lit(ref _sh[288], _ln[288], ((V)(0.7)), ((V)("#4a3a2e")))).Put("3", Lit(ref _sh[289], _ln[289], ((V)(1.05)), ((V)("#4a3a2e")))).Put("4", Lit(ref _sh[290], _ln[290], ((V)(1.05)), V.Null)).V;
LOOK_87 = 4D;
rgbP_88 = FnTup((V _arrowThis7228, int _argc7221, V c_7227, V _a7224, V _a7225, V _a7226, V[] _rest7222) => {
MC[] _mc7233 = _mc;
V m_7229 = default;
V h_7230 = default;
V x_7231 = default;
m_7229 = InvokeC(((V)(ToStrS((c_7227 is var _t7232 && Truthy(_t7232) ? _t7232 : ((V)("")))))), "match", ref _mc7233[809], NewRegExp(RX15, "rgba?\\(([\\d.]+),\\s*([\\d.]+),\\s*([\\d.]+)", ""));
if (Truthy(m_7229)) {
return new Tup(((V)(ToNum(GetI(m_7229, 1)))), ((V)(ToNum(GetI(m_7229, 2)))), ((V)(ToNum(GetI(m_7229, 3)))));
}
h_7230 = InvokeC(((V)(ToStrS((c_7227 is var _t7234 && Truthy(_t7234) ? _t7234 : ((V)("")))))), "match", ref _mc7233[810], NewRegExp(RX16, "^#([\\da-f]{3}|[\\da-f]{6})$", "i"));
if (!(Truthy(h_7230))) {
return Tup.Of(V.Null);
}
x_7231 = GetI(h_7230, 1);
if (SEqN(GetLen(x_7231), 3D)) {
x_7231 = InvokeC(x_7231, "replace", ref _mc7233[811], NewRegExp(RX17, ".", "g"), ((V)("$&$&")));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(2D)), ((V)(4D))), "map", ref _mc7233[813], Fn((V _arrowThis7242, int _argc7235, V i_7241, V _a7238, V _a7239, V _a7240, V[] _rest7236) => {
MC[] _mc7243 = _mc;
return ((V)(ParseInt(InvokeC(x_7231, "slice", ref _mc7243[812], i_7241, Add(i_7241, ((V)(2D)))), ((V)(16D)))));
}, 1, "", true)));
return default;
}, 1, "", true);
lineOf_92 = Fn((V _arrowThis7251, int _argc7244, V c_7250, V _a7247, V _a7248, V _a7249, V[] _rest7245) => {
V h_7252 = default;
V s_7253 = default;
V l_7254 = default;
{ Tup _t7255 = CallT(hsl_90, V.Undef, c_7250).Listed();
h_7252 = _t7255.Get(0);
s_7253 = _t7255.Get(1);
l_7254 = _t7255.Get(2);
}
if (LtN(s_7253, 0.1)) {
h_7252 = (LtN(s_7253, 0.03) ? ((V)(0.08)) : h_7252);
s_7253 = ((V)(0.22));
}
return Call(hex_91, V.Undef, Arr(h_7252, ((V)(Min(1D, ((ToNum(s_7253) * 1.12) + 0.06)))), ((V)(Max(0.1, Min(0.42, (ToNum(l_7254) * 0.42)))))));
return default;
}, 1, "", true);
shadeOf_93 = Fn((V _arrowThis7263, int _argc7256, V c_7262, V _a7259, V _a7260, V _a7261, V[] _rest7257) => {
V h_7264 = default;
V s_7265 = default;
V l_7266 = default;
{ Tup _t7267 = CallT(hsl_90, V.Undef, c_7262).Listed();
h_7264 = _t7267.Get(0);
s_7265 = _t7267.Get(1);
l_7266 = _t7267.Get(2);
}
return Call(hex_91, V.Undef, Arr(h_7264, ((V)(Min(1D, ((ToNum(s_7265) * 1.05) + 0.05)))), ((V)((ToNum(l_7266) * 0.55)))));
return default;
}, 1, "", true);
mixHex_94 = Fn((V _arrowThis7277, int _argc7268, V a_7274, V b_7275, V t_7276, V _a7273, V[] _rest7269) => {
MC[] _mc7289 = _mc;
V A_7278 = default;
V B_7279 = default;
A_7278 = Call(rgbP_88, V.Undef, a_7274);
B_7279 = Call(rgbP_88, V.Undef, b_7275);
return Call(hex_91, V.Undef, Call(hsl_90, V.Undef, InvokeC(A_7278, "map", ref _mc7289[814], Fn((V _arrowThis7288, int _argc7280, V v_7286, V i_7287, V _a7284, V _a7285, V[] _rest7281) => {
return Add(v_7286, ((V)(((ToNum(GetK(B_7279, i_7287)) - ToNum(v_7286)) * ToNum(t_7276)))));
}, 2, "", true))));
return default;
}, 3, "", true);
FACE_96 = New(GV("Map", ref _ic6442[3592]));
SVGNS_101 = ((V)("http://www.w3.org/2000/svg"));
FIDGETS_107 = Arr();
FIDK_108 = NewObj(0).V;
PRESS_109 = NewObj(0).V;
REL_110 = NewObj(0).V;
SetC(GV("window", ref _ic6442[3598]), "RiveRig", Lit(ref _sh[291], _ln[291], ((V)(2D)), extOn_18, Fn((V _arrowThis7297, int _argc7290, V m_7296, V _a7293, V _a7294, V _a7295, V[] _rest7291) => {
ARMX_20 = (GtN(m_7296, 0D) ? 1D : (LtN(m_7296, 0D) ? (-1D) : 0D));
return default;
}, 1, "setArmExt", true), Fn((V _arrowThis7304, int _argc7298, V _a7300, V _a7301, V _a7302, V _a7303, V[] _rest7299) => {
return ((V)(ARMX_20));
}, 0, "armExt", true), Fn((V _arrowThis7312, int _argc7305, V m_7311, V _a7308, V _a7309, V _a7310, V[] _rest7306) => {
MC[] _mc7325 = _mc;
LOOK_87 = (SEq(m_7311, (true ? V.True : V.False)) ? 4D : (SEq(m_7311, (false ? V.True : V.False)) ? 0D : Max(0D, Min(4D, ((double)(ToInt32(ToNum(m_7311)) | ToInt32(0D)))))));
InvokeC(ALL_76, "forEach", ref _mc7325[816], Fn((V _arrowThis7320, int _argc7313, V I_7319, V _a7316, V _a7317, V _a7318, V[] _rest7314) => {
MC[] _mc7322 = _mc;
IC[] _ic7321 = _ic;
Call(applyLook_97, V.Undef, I_7319);
try {
Call(tick_67, V.Undef, I_7319, InvokeC(GV("performance", ref _ic7321[3593]), "now", ref _mc7322[815]), ((V)(0.016)));
} catch (System.Exception _ex7323) {
V e_7324 = default;
e_7324 = Caught(_ex7323);

}
return default;
}, 1, "", true));
return default;
}, 1, "setLook", true), Fn((V _arrowThis7332, int _argc7326, V _a7328, V _a7329, V _a7330, V _a7331, V[] _rest7327) => {
return ((V)(LOOK_87));
}, 0, "look", true), lineOf_92, HYAW_49, SOFT_50, DEFS_42, mount_106, STATES_46, REST_43, FIDGETS_107, FIDK_108, PRESS_109, REL_110, PRE_57, EZ_23, kv_24, r2_14, star4_41, clamp_13, SM_16, Fn((V _arrowThis7340, int _argc7333, V o_7339, V _a7336, V _a7337, V _a7338, V[] _rest7334) => {
return Object_assign(STATES_46, o_7339);
}, 1, "add", true), emit_59, Fn((V _arrowThis7348, int _argc7341, V I_7347, V _a7344, V _a7345, V _a7346, V[] _rest7342) => {
MC[] _mc7350 = _mc;
IC[] _ic7349 = _ic;
try {
Call(tick_67, V.Undef, I_7347, InvokeC(GV("performance", ref _ic7349[3594]), "now", ref _mc7350[817]), ((V)(0.016)));
} catch (System.Exception _ex7351) {
V e_7352 = default;
e_7352 = Caught(_ex7351);
if (!(Truthy(GetC(I_7347, "err", ref _ic7349[3595])))) {
SetC(I_7347, "err", ((V)(1D)), ref _ic7349[3596]);
InvokeC(GV("console", ref _ic7349[3597]), "error", ref _mc7350[818], ((V)("RiveRig")), e_7352);
}
}
return default;
}, 1, "tick1", true)), ref _ic6442[3599]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
