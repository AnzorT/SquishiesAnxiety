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
        // vis (rive-rig.js:676), called directly
        static double H1285(double z_1273) { return H417(((z_1273 - 1.5) / 6D)); }
        // lerp (rive-rig.js:20), called directly
        static double H2452(double a_2453, double b_2454, double t_2455) { return (a_2453 + ((b_2454 - a_2453) * t_2455)); }
        // hs (rive-rig.js:1100), called directly
        static double H3945(double i_3918) { return ((((FdLibm.Sin(((i_3918 * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D); }
        // wrap (rive-rig.js:84), called directly
        static double H6820(double a_6801) { return FdLibm.Atan2(FdLibm.Sin(a_6801), FdLibm.Cos(a_6801)); }
        // clamp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_clamp(double p0, double p1, double p2) => H419(p0, p1, p2);
        // SM, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_SM(double p0) => H417(p0);
        // r2, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_r2(double p0) => H423(p0);
        // lerp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_lerp(double p0, double p1, double p2) => H2452(p0, p1, p2);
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
_ic = NewIC(3635);
_mc = NewMC(820);
_sh = new Shape[295];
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
new string[] { "frozen" },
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
new string[] { "eyeL", "eyeR", "nose", "earL", "earR", "tail", "footL", "footR" },
new string[] { "eyeL", "eyeR", "nose", "earL", "earR", "tail", "footL", "footR" },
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
IC[] _ic6486 = _ic;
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
MC[] _mc861 = _mc;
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
if (Truthy((((GetC(st_813, "hold", ref _ic841[315]) is var _t842 && !Truthy(_t842) ? _t842 : GetC(I_809, "holdOn", ref _ic841[316])) is var _t843 && !Truthy(_t843) ? _t843 : GetI(GetC(st_813, "hold", ref _ic841[317]), 2)) is var _t844 && !Truthy(_t844) ? _t844 : (Gt(t_814, GetI(GetC(st_813, "hold", ref _ic841[318]), 2)) ? V.True : V.False)))) {
V mn_845 = default;
V ms_846 = default;
mn_845 = ((V)(JsStrBuf.Begin().V(GetC(GetC(I_809, "cur", ref _ic841[319]), "name", ref _ic841[320])).S("_mad").End()));
ms_846 = (GetC(I_809, "key", ref _ic841[321]) is var _t847 && !Truthy(_t847) ? _t847 : GetK(STATES_46, ((V)(JsStrBuf.Begin().V(mn_845).S("@").V(GetC(I_809, "key", ref _ic841[322])).End()))));
if (Truthy((ms_846 is var _t848 && !Truthy(_t848) ? _t848 : (!GetC(ms_846, "breakAt", ref _ic841[323]).IsNullish ? V.True : V.False)))) {
V pa_849 = default;
pa_849 = GetC(I_809, "prsAt", ref _ic841[324]);
Call(setState_53, V.Undef, I_809, mn_845, now_810);
SetC(I_809, "prev", Lit(ref _sh[11], _ln[11], GetC(I_809, "lastP", ref _ic841[325])), ref _ic841[326]);
SetC(I_809, "bd", ((V)(160D)), ref _ic841[327]);
SetC(GetC(I_809, "cur", ref _ic841[329]), "t0", ((V)((ToNum(now_810) - ToNum(GetC(ms_846, "breakAt", ref _ic841[328]))))), ref _ic841[330]);
SetC(I_809, "prsAt", pa_849, ref _ic841[331]);
InvokeC((GetC(ms_846, "ev", ref _ic841[334]) is var _t860 && Truthy(_t860) ? _t860 : Arr()), "forEach", ref _mc861[67], Fn((V _arrowThis858, int _argc850, V e_856, V i_857, V _a854, V _a855, V[] _rest851) => {
IC[] _ic859 = _ic;
if (Lt(GetI(e_856, 0), GetC(ms_846, "breakAt", ref _ic859[332]))) {
SetK(GetC(I_809, "evF", ref _ic859[333]), i_857, ((V)(1D)));
}
return default;
}, 2, "", true));
SetC(I_809, "evC", ((V)(0D)), ref _ic841[335]);
SetC(I_809, "holdOn", (false ? V.True : V.False), ref _ic841[336]);
SetC(I_809, "holdBroke", (true ? V.True : V.False), ref _ic841[337]);
st_813 = ms_846;
t_814 = GetC(ms_846, "breakAt", ref _ic841[338]);
}
}
if (Truthy(((GetC(st_813, "hold", ref _ic841[339]) is var _t862 && !Truthy(_t862) ? _t862 : GetC(I_809, "holdOn", ref _ic841[340])) is var _t863 && !Truthy(_t863) ? _t863 : (Gt(t_814, GetI(GetC(st_813, "hold", ref _ic841[341]), 0)) ? V.True : V.False)))) {
V A_864 = default;
double L_865 = 0;
double c_866 = 0;
A_864 = GetI(GetC(st_813, "hold", ref _ic841[342]), 0);
L_865 = (ToNum(GetI(GetC(st_813, "hold", ref _ic841[343]), 1)) - ToNum(A_864));
c_866 = System.Math.Floor(((ToNum(t_814) - ToNum(A_864)) / L_865));
t_814 = Add(A_864, ((V)(((ToNum(t_814) - ToNum(A_864)) % L_865))));
if (!SEqN(GetC(I_809, "hcy", ref _ic841[344]), c_866)) {
SetC(I_809, "hcy", ((V)(c_866)), ref _ic841[345]);
InvokeC((GetC(st_813, "ev", ref _ic841[347]) is var _t877 && Truthy(_t877) ? _t877 : Arr()), "forEach", ref _mc861[68], Fn((V _arrowThis875, int _argc867, V e_873, V i_874, V _a871, V _a872, V[] _rest868) => {
IC[] _ic876 = _ic;
if ((Ge(GetI(e_873, 0), A_864) && Lt(GetI(e_873, 0), Add(A_864, ((V)(L_865)))))) {
DeleteK(GetC(I_809, "evF", ref _ic876[346]), i_874);
}
return default;
}, 2, "", true));
SetC(I_809, "emL", NewObj(0).V, ref _ic841[348]);
}
}
if (Truthy((GetC(st_813, "dur", ref _ic841[349]) is var _t878 && !Truthy(_t878) ? _t878 : (Ge(t_814, GetC(st_813, "dur", ref _ic841[350])) ? V.True : V.False)))) {
Call(setState_53, V.Undef, I_809, (Truthy(GetLen(GetC(I_809, "queue", ref _ic841[353]))) ? InvokeC(GetC(I_809, "queue", ref _ic841[351]), "shift", ref _mc861[69]) : (GetC(st_813, "next", ref _ic841[352]) is var _t879 && Truthy(_t879) ? _t879 : ((V)("idle")))), now_810, (true ? V.True : V.False));
st_813 = Call(SO_812, V.Undef, GetC(GetC(I_809, "cur", ref _ic841[354]), "name", ref _ic841[355]));
t_814 = ((V)(0D));
}
FL_815 = (Truthy(GetC(GV("window", ref _ic841[365]), "SquishConfig", ref _ic841[366])) ? InvokeC(GetC(GV("window", ref _ic841[360]), "SquishConfig", ref _ic841[361]), "filter", ref _mc861[70], GetC(I_809, "ak", ref _ic841[356]), (((GetC(I_809, "hfid", ref _ic841[357]) is var _t880 && !Truthy(_t880) ? _t880 : GetC(I_809, "key", ref _ic841[358])) is var _t881 && !Truthy(_t881) ? _t881 : GetK(FIDK_108, GetC(I_809, "key", ref _ic841[359]))) is var _t882 && Truthy(_t882) ? _t882 : FIDGETS_107)) : (((GetC(I_809, "hfid", ref _ic841[362]) is var _t883 && !Truthy(_t883) ? _t883 : GetC(I_809, "key", ref _ic841[363])) is var _t884 && !Truthy(_t884) ? _t884 : GetK(FIDK_108, GetC(I_809, "key", ref _ic841[364]))) is var _t885 && Truthy(_t885) ? _t885 : FIDGETS_107));
if (Truthy((((((SEqS(GetC(GetC(I_809, "cur", ref _ic841[367]), "name", ref _ic841[368]), "idle") ? V.True : V.False) is var _t886 && !Truthy(_t886) ? _t886 : GetC(I_809, "fidgets", ref _ic841[369])) is var _t887 && !Truthy(_t887) ? _t887 : (!(Truthy(GetC(I_809, "press", ref _ic841[370]))) ? V.True : V.False)) is var _t888 && !Truthy(_t888) ? _t888 : (!(Truthy(GetC(I_809, "down", ref _ic841[371]))) ? V.True : V.False)) is var _t889 && !Truthy(_t889) ? _t889 : GetLen(FL_815)))) {
if (!(Truthy(GetC(I_809, "fidAt", ref _ic841[372])))) {
SetC(I_809, "fidAt", Add(now_810, ((V)((Truthy(GetC(I_809, "hfid", ref _ic841[375])) ? (3200D + (ToNum(InvokeC(GV("Math", ref _ic841[373]), "random", ref _mc861[71])) * 3600D)) : (4200D + (ToNum(InvokeC(GV("Math", ref _ic841[374]), "random", ref _mc861[72])) * 4200D)))))), ref _ic841[376]);
} else {
if (Gt(now_810, GetC(I_809, "fidAt", ref _ic841[377]))) {
V f_890 = default;
SetC(I_809, "fidAt", ((V)(0D)), ref _ic841[378]);
f_890 = V.Undef;
do {
f_890 = GetIdx(FL_815, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic841[379]), "random", ref _mc861[73])) * ToNum(GetLen(FL_815)))));
} while ((GtN(GetLen(FL_815), 1D) && SEq(f_890, GetC(I_809, "lastFid", ref _ic841[380]))));
SetC(I_809, "lastFid", f_890, ref _ic841[381]);
Call(setState_53, V.Undef, I_809, f_890, now_810, (true ? V.True : V.False));
st_813 = Call(SO_812, V.Undef, f_890);
t_814 = ((V)(0D));
}
}
} else {
if (!SEqS(GetC(GetC(I_809, "cur", ref _ic841[382]), "name", ref _ic841[383]), "idle")) {
SetC(I_809, "fidAt", ((V)(0D)), ref _ic841[384]);
}
}
if (Truthy(GetC(st_813, "emit", ref _ic841[385]))) {
V tl_891 = default;
tl_891 = (Truthy(GetC(st_813, "loop", ref _ic841[387])) ? ((V)((ToNum(t_814) % ToNum(GetC(st_813, "loop", ref _ic841[386]))))) : t_814);
InvokeC(GetC(st_813, "emit", ref _ic841[390]), "forEach", ref _mc861[74], Fn((V _arrowThis900, int _argc892, V m_898, V i_899, V _a896, V _a897, V[] _rest893) => {
IC[] _ic901 = _ic;
if (((Ge(tl_891, GetI(m_898, 0)) && Le(tl_891, GetI(m_898, 1))) && Ge(((V)((ToNum(now_810) - ToNum((GetK(GetC(I_809, "emL", ref _ic901[388]), i_899) is var _t902 && Truthy(_t902) ? _t902 : ((V)(0D))))))), GetI(m_898, 2)))) {
SetK(GetC(I_809, "emL", ref _ic901[389]), i_899, now_810);
Call(emit_59, V.Undef, I_809, GetI(m_898, 3), GetI(m_898, 4), GetI(m_898, 5));
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(st_813, "ev", ref _ic841[391]))) {
double c_903 = 0;
V tl_904 = default;
c_903 = (Truthy(GetC(st_813, "loop", ref _ic841[393])) ? System.Math.Floor((ToNum(t_814) / ToNum(GetC(st_813, "loop", ref _ic841[392])))) : 0D);
tl_904 = (Truthy(GetC(st_813, "loop", ref _ic841[395])) ? ((V)((ToNum(t_814) % ToNum(GetC(st_813, "loop", ref _ic841[394]))))) : t_814);
if (!SEqN(GetC(I_809, "evC", ref _ic841[396]), c_903)) {
SetC(I_809, "evC", ((V)(c_903)), ref _ic841[397]);
SetC(I_809, "evF", NewObj(0).V, ref _ic841[398]);
}
InvokeC(GetC(st_813, "ev", ref _ic841[401]), "forEach", ref _mc861[75], Fn((V _arrowThis913, int _argc905, V e_911, V i_912, V _a909, V _a910, V[] _rest906) => {
IC[] _ic914 = _ic;
if ((Ge(tl_904, GetI(e_911, 0)) && !(Truthy(GetK(GetC(I_809, "evF", ref _ic914[399]), i_912))))) {
SetK(GetC(I_809, "evF", ref _ic914[400]), i_912, ((V)(1D)));
Call(fire_54, V.Undef, I_809, e_911, now_810);
}
return default;
}, 2, "", true));
}
P_816 = Call(poseAt_51, V.Undef, GetC(GetC(I_809, "cur", ref _ic841[402]), "name", ref _ic841[403]), t_814, GetC(I_809, "key", ref _ic841[404]));
if (Truthy(GetC(I_809, "prev", ref _ic841[405]))) {
V w_915 = default;
w_915 = InvokeC(EZ_23, "io", ref _mc861[76], ((V)(H419(((ToNum(now_810) - ToNum(GetC(I_809, "bt0", ref _ic841[406]))) / ToNum(GetC(I_809, "bd", ref _ic841[407]))), 0D, 1D))));
if (GeN(w_915, 1D)) {
SetC(I_809, "prev", V.Null, ref _ic841[408]);
} else {
V Q_916 = default;
Q_916 = (GetC(GetC(I_809, "prev", ref _ic841[409]), "frozen", ref _ic841[410]) is var _t917 && Truthy(_t917) ? _t917 : Call(poseAt_51, V.Undef, GetC(GetC(I_809, "prev", ref _ic841[411]), "name", ref _ic841[412]), ((V)((ToNum(now_810) - ToNum(GetC(GetC(I_809, "prev", ref _ic841[413]), "t0", ref _ic841[414]))))), GetC(I_809, "key", ref _ic841[415])));
{
foreach (V _k918 in ForInKeys(P_816)) {
V k_919 = default;
k_919 = _k918;
if (SEqS(k_919, "spin")) {
double d_920 = 0;
d_920 = (ToNum(GetC(P_816, "spin", ref _ic841[416])) - ToNum(GetC(Q_916, "spin", ref _ic841[417])));
d_920 = ((((d_920 % 360D) + 540D) % 360D) - 180D);
SetC(P_816, "spin", Add(GetC(Q_916, "spin", ref _ic841[418]), ((V)((d_920 * ToNum(w_915))))), ref _ic841[419]);
} else {
SetK(P_816, k_919, Call(lerp_15, V.Undef, (GetK(Q_916, k_919).IsNullish ? GetK(P_816, k_919) : GetK(Q_916, k_919)), GetK(P_816, k_919), w_915));
}
}
}
}
}
if (Truthy(GetC(I_809, "ext", ref _ic841[420]))) {
{
foreach (V _k921 in ForInKeys(GetC(I_809, "ext", ref _ic841[421]))) {
V k_922 = default;
k_922 = _k921;
SetK(P_816, k_922, Add((GetK(P_816, k_922) is var _t923 && Truthy(_t923) ? _t923 : ((V)(0D))), GetK(GetC(I_809, "ext", ref _ic841[422]), k_922)));
}
}
}
SetC(I_809, "lastP", Object_assign(NewObj(0).V, P_816), ref _ic841[423]);
InvokeC(GetC(I_809, "flw", ref _ic841[425]), "step", ref _mc861[77], ((V)((Truthy(GetC(st_813, "look", ref _ic841[424])) ? 1D : 0D))), dt_811);
lw_817 = H419(ToNum(GetC(GetC(I_809, "flw", ref _ic841[426]), "v", ref _ic841[427])), 0D, 1D);
tx_818 = ((V)(0D));
ty_819 = ((V)(0D));
if (Truthy(GetC(I_809, "ptr", ref _ic841[428]))) {
tx_818 = GetC(GetC(I_809, "ptr", ref _ic841[429]), "x", ref _ic841[430]);
ty_819 = GetC(GetC(I_809, "ptr", ref _ic841[431]), "y", ref _ic841[432]);
} else {
if (Gt(now_810, GetC(I_809, "glAt", ref _ic841[433]))) {
V g_924 = default;
g_924 = (LtN(InvokeC(GV("Math", ref _ic841[436]), "random", ref _mc861[80]), 0.3) ? Arr(((V)(0D)), ((V)(0D))) : Arr(((V)((((ToNum(InvokeC(GV("Math", ref _ic841[434]), "random", ref _mc861[78])) * 2D) - 1D) * 0.9))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic841[435]), "random", ref _mc861[79])) - 0.5) * 0.7)))));
if (((System.Math.Abs((ToNum(GetI(g_924, 0)) - ToNum(GetI(GetC(I_809, "gl", ref _ic841[437]), 0)))) > 0.9) && ((ToNum(now_810) - ToNum(GetC(I_809, "blinkT", ref _ic841[438]))) > 800D))) {
SetC(I_809, "blinkT", Add(now_810, ((V)(60D))), ref _ic841[439]);
SetC(I_809, "dbl", (false ? V.True : V.False), ref _ic841[440]);
}
SetC(I_809, "gl", g_924, ref _ic841[441]);
SetC(I_809, "glAt", Add(Add(now_810, ((V)(1400D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic841[442]), "random", ref _mc861[81])) * 2600D)))), ref _ic841[443]);
}
tx_818 = GetI(GetC(I_809, "gl", ref _ic841[444]), 0);
ty_819 = GetI(GetC(I_809, "gl", ref _ic841[445]), 1);
}
InvokeC(GetC(I_809, "fex", ref _ic841[446]), "step", ref _mc861[82], tx_818, dt_811);
InvokeC(GetC(I_809, "fey", ref _ic841[447]), "step", ref _mc861[83], ty_819, dt_811);
InvokeC(GetC(I_809, "fhx", ref _ic841[448]), "step", ref _mc861[84], tx_818, dt_811);
InvokeC(GetC(I_809, "fhy", ref _ic841[449]), "step", ref _mc861[85], ty_819, dt_811);
if (Truthy(InvokeC(HYAW_49, "has", ref _mc861[86], GetC(I_809, "key", ref _ic841[450])))) {
OpSetC(P_816, "hyaw", 0, ((V)(((ToNum(GetC(GetC(I_809, "fhx", ref _ic841[451]), "v", ref _ic841[452])) * 0.62) * lw_817))), ref _ic841[453]);
OpSetC(P_816, "turn", 0, ((V)(((ToNum(GetC(GetC(I_809, "fhx", ref _ic841[454]), "v", ref _ic841[455])) * 0.06) * lw_817))), ref _ic841[456]);
} else {
OpSetC(P_816, "turn", 0, ((V)(((ToNum(GetC(GetC(I_809, "fhx", ref _ic841[457]), "v", ref _ic841[458])) * 0.6) * lw_817))), ref _ic841[459]);
}
OpSetC(P_816, "lx", 0, ((V)((ToNum(GetC(GetC(I_809, "fex", ref _ic841[460]), "v", ref _ic841[461])) * lw_817))), ref _ic841[462]);
OpSetC(P_816, "ly", 0, ((V)((ToNum(GetC(GetC(I_809, "fey", ref _ic841[463]), "v", ref _ic841[464])) * lw_817))), ref _ic841[465]);
OpSetC(P_816, "pitch", 1, ((V)(((ToNum(GetC(GetC(I_809, "fhy", ref _ic841[466]), "v", ref _ic841[467])) * 0.35) * lw_817))), ref _ic841[468]);
OpSetC(P_816, "htilt", 0, ((V)(((ToNum(GetC(GetC(I_809, "fhx", ref _ic841[469]), "v", ref _ic841[470])) * 2.5) * lw_817))), ref _ic841[471]);
if (Gt(now_810, GetC(I_809, "blinkAt", ref _ic841[472]))) {
SetC(I_809, "blinkT", now_810, ref _ic841[473]);
SetC(I_809, "dbl", (LtN(InvokeC(GV("Math", ref _ic841[474]), "random", ref _mc861[87]), 0.2) ? V.True : V.False), ref _ic841[475]);
SetC(I_809, "blinkAt", Add(Add(now_810, ((V)(2200D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic841[476]), "random", ref _mc861[88])) * 3200D)))), ref _ic841[477]);
}
if (!(Truthy(GetC(st_813, "noBlink", ref _ic841[478])))) {
V b_925 = default;
b_925 = Call(blinkC_66, V.Undef, ((V)((ToNum(now_810) - ToNum(GetC(I_809, "blinkT", ref _ic841[479]))))));
if (Truthy(GetC(I_809, "dbl", ref _ic841[480]))) {
b_925 = ((V)(Max(ToNum(b_925), ToNum(Call(blinkC_66, V.Undef, ((V)(((ToNum(now_810) - ToNum(GetC(I_809, "blinkT", ref _ic841[481]))) - 260D))))))));
}
SetC(P_816, "close", ((V)(Max(ToNum(GetC(P_816, "close", ref _ic841[482])), ToNum(b_925)))), ref _ic841[483]);
}
sqz0_820 = ((GetC(I_809, "press", ref _ic841[484]) is var _t926 && !Truthy(_t926) ? _t926 : (!(Truthy(GetC(I_809, "holdOn", ref _ic841[485]))) ? V.True : V.False)) is var _t927 && !Truthy(_t927) ? _t927 : (!(Truthy(GetC(I_809, "holdBroke", ref _ic841[486]))) ? V.True : V.False));
SetC(GetC(I_809, "fp", ref _ic841[487]), "w", ((V)((Truthy(sqz0_820) ? 14D : 28D))), ref _ic841[488]);
InvokeC(GetC(I_809, "fp", ref _ic841[489]), "step", ref _mc861[89], ((V)((Truthy(sqz0_820) ? 1D : 0D))), dt_811);
pv_821 = H419(ToNum(GetC(GetC(I_809, "fp", ref _ic841[490]), "v", ref _ic841[491])), 0D, 1.05);
ht_822 = (Truthy(sqz0_820) ? (ToNum(now_810) - ToNum(GetC(I_809, "pressT", ref _ic841[492]))) : 0D);
if ((pv_821 > 0.001)) {
V PR_928 = default;
OpSetC(P_816, "sq", 0, ((V)((pv_821 * (0.34 + (0.06 * H419((ht_822 / 2000D), 0D, 1D)))))), ref _ic841[493]);
SetC(P_816, "hap", ((V)(Max(ToNum(GetC(P_816, "hap", ref _ic841[494])), (pv_821 * 0.85)))), ref _ic841[495]);
OpSetC(P_816, "armL", 0, ((V)((pv_821 * 22D))), ref _ic841[496]);
OpSetC(P_816, "armR", 0, ((V)((pv_821 * 22D))), ref _ic841[497]);
OpSetC(P_816, "earL", 0, ((V)((pv_821 * 14D))), ref _ic841[498]);
OpSetC(P_816, "earR", 0, ((V)((pv_821 * 14D))), ref _ic841[499]);
SetC(P_816, "blush", ((V)(Max(ToNum(GetC(P_816, "blush", ref _ic841[500])), (pv_821 * H419(((ht_822 - 400D) / 900D), 0D, 1D))))), ref _ic841[501]);
if ((ht_822 > 1300D)) {
OpSetC(P_816, "x", 0, ((V)(((FdLibm.Sin((ToNum(now_810) / 24D)) * 0.22) * pv_821))), ref _ic841[502]);
}
PR_928 = (GetC(I_809, "key", ref _ic841[503]) is var _t929 && !Truthy(_t929) ? _t929 : GetK(PRESS_109, GetC(I_809, "key", ref _ic841[504])));
if (Truthy(PR_928)) {
{
foreach (V _k930 in ForInKeys(PR_928)) {
V k_931 = default;
k_931 = _k930;
OpSetK(P_816, k_931, 0, ((V)((pv_821 * ToNum(GetK(PR_928, k_931))))));
}
}
}
}
SetC(I_809, "dent", V.Null, ref _ic841[505]);
SetC(I_809, "shots", InvokeC(GetC(I_809, "shots", ref _ic841[516]), "filter", ref _mc861[90], Fn((V _arrowThis939, int _argc932, V s_938, V _a935, V _a936, V _a937, V[] _rest933) => {
IC[] _ic941 = _ic;
double u_940 = 0;
u_940 = (ToNum(now_810) - ToNum(GetC(s_938, "t0", ref _ic941[506])));
if (Gt(((V)(u_940)), GetC(GetC(s_938, "S", ref _ic941[507]), "dur", ref _ic941[508]))) {
return (false ? V.True : V.False);
}
{
foreach (V _k942 in ForInKeys(GetC(GetC(s_938, "S", ref _ic941[509]), "k", ref _ic941[510]))) {
V k_943 = default;
k_943 = _k942;
V v_944 = default;
v_944 = Call(kv_24, V.Undef, GetK(GetC(GetC(s_938, "S", ref _ic941[511]), "k", ref _ic941[512]), k_943), ((V)(u_940)));
if (SEqS(k_943, "dent")) {
SetC(I_809, "dent", Lit(ref _sh[12], _ln[12], GetC(s_938, "x", ref _ic941[513]), GetC(s_938, "y", ref _ic941[514]), v_944), ref _ic941[515]);
} else {
OpSetK(P_816, k_943, 0, v_944);
}
}
}
return (true ? V.True : V.False);
return default;
}, 1, "", true)), ref _ic841[517]);
if (Truthy((((GtN(GetC(P_816, "prs", ref _ic841[518]), 0.01) ? V.True : V.False) is var _t945 && !Truthy(_t945) ? _t945 : GetC(I_809, "prsAt", ref _ic841[519])) is var _t946 && !Truthy(_t946) ? _t946 : ((!(Truthy(GetC(I_809, "dent", ref _ic841[520]))) || Lt(GetC(GetC(I_809, "dent", ref _ic841[521]), "a", ref _ic841[522]), GetC(P_816, "prs", ref _ic841[523]))) ? V.True : V.False)))) {
SetC(I_809, "dent", Lit(ref _sh[13], _ln[13], GetI(GetC(I_809, "prsAt", ref _ic841[524]), 0), GetI(GetC(I_809, "prsAt", ref _ic841[525]), 1), GetC(P_816, "prs", ref _ic841[526]), ((V)(1.7))), ref _ic841[527]);
}
if (Truthy(GetC(I_809, "spinTw", ref _ic841[528]))) {
double u_947 = 0;
u_947 = H419(((ToNum(now_810) - ToNum(GetC(GetC(I_809, "spinTw", ref _ic841[529]), "t0", ref _ic841[530]))) / ToNum(GetC(GetC(I_809, "spinTw", ref _ic841[531]), "d", ref _ic841[532]))), 0D, 1D);
SetC(I_809, "spinOff", Call(lerp_15, V.Undef, GetC(GetC(I_809, "spinTw", ref _ic841[537]), "from", ref _ic841[538]), GetC(GetC(I_809, "spinTw", ref _ic841[539]), "to", ref _ic841[540]), InvokeC(EZ_23, "bk", ref _mc861[92], ((V)(u_947)))), ref _ic841[541]);
if ((u_947 >= 1D)) {
SetC(I_809, "spinOff", ((V)((ToNum(GetC(GetC(I_809, "spinTw", ref _ic841[542]), "to", ref _ic841[543])) % 360D))), ref _ic841[544]);
SetC(I_809, "spinTw", V.Null, ref _ic841[545]);
}
}
OpSetC(P_816, "spin", 0, GetC(I_809, "spinOff", ref _ic841[546]), ref _ic841[547]);
InvokeC(GetC(I_809, "fs", ref _ic841[549]), "step", ref _mc861[93], GetC(P_816, "sq", ref _ic841[548]), dt_811);
SetC(I_809, "hs", ((V)(H419(((ToNum(GetC(GetC(I_809, "fs", ref _ic841[550]), "v", ref _ic841[551])) - ToNum(GetC(P_816, "sq", ref _ic841[552]))) * 0.55), (-0.12), 0.12))), ref _ic841[553]);
hx_823 = Add(Add(Add(GetC(P_816, "x", ref _ic841[554]), GetC(P_816, "lean", ref _ic841[555])), ((V)((ToNum(GetC(P_816, "tilt", ref _ic841[556])) * 0.9)))), ((V)((ToNum(GetC(P_816, "htilt", ref _ic841[557])) * 0.4))));
InvokeC(GetC(I_809, "fx", ref _ic841[558]), "step", ref _mc861[94], hx_823, dt_811);
ed_824 = H419((ToNum(GetC(GetC(I_809, "fx", ref _ic841[559]), "v", ref _ic841[560])) - ToNum(hx_823)), (-8D), 8D);
InvokeC(GetC(I_809, "fl", ref _ic841[562]), "step", ref _mc861[95], GetC(P_816, "lift", ref _ic841[561]), dt_811);
ld_825 = H419((ToNum(GetC(GetC(I_809, "fl", ref _ic841[563]), "v", ref _ic841[564])) - ToNum(GetC(P_816, "lift", ref _ic841[565]))), (-10D), 10D);
SetC(I_809, "ld", ((V)(ld_825)), ref _ic841[566]);
if (!GetC(I_809, "lastSpin", ref _ic841[567]).IsNullish) {
double dd_948 = 0;
dd_948 = (ToNum(GetC(P_816, "spin", ref _ic841[568])) - ToNum(GetC(I_809, "lastSpin", ref _ic841[569])));
if ((System.Math.Abs(dd_948) > 180D)) {
OpSetC(GetC(I_809, "fsp", ref _ic841[570]), "v", 0, ((V)((Round((dd_948 / 360D)) * 360D))), ref _ic841[571]);
}
}
SetC(I_809, "lastSpin", GetC(P_816, "spin", ref _ic841[572]), ref _ic841[573]);
InvokeC(GetC(I_809, "fsp", ref _ic841[575]), "step", ref _mc861[96], GetC(P_816, "spin", ref _ic841[574]), dt_811);
sd_826 = H419((ToNum(GetC(GetC(I_809, "fsp", ref _ic841[576]), "v", ref _ic841[577])) - ToNum(GetC(P_816, "spin", ref _ic841[578]))), (-40D), 40D);
if (Truthy(GetC(st_813, "whip", ref _ic841[579]))) {
V SB_949 = default;
SB_949 = GetC(I_809, "spb", ref _ic841[580]);
if (Truthy(SB_949)) {
SetC(GetC(SB_949, "f", ref _ic841[582]), "v", GetC(P_816, "spin", ref _ic841[581]), ref _ic841[583]);
SetC(GetC(SB_949, "f", ref _ic841[584]), "d", ((V)(0D)), ref _ic841[585]);
SetC(SB_949, "last", GetC(P_816, "spin", ref _ic841[586]), ref _ic841[587]);
SetC(GetC(SB_949, "w", ref _ic841[588]), "v", ((V)(0D)), ref _ic841[589]);
SetC(GetC(SB_949, "w", ref _ic841[590]), "d", ((V)(0D)), ref _ic841[591]);
SetC(GetC(SB_949, "wl", ref _ic841[592]), "v", ((V)(0D)), ref _ic841[593]);
SetC(GetC(SB_949, "wl", ref _ic841[594]), "d", ((V)(0D)), ref _ic841[595]);
}
SetC(I_809, "spTw", ((V)(0D)), ref _ic841[596]);
SetC(I_809, "spF", ((V)(0D)), ref _ic841[597]);
} else {
V SB_950 = default;
double dd_951 = 0;
double tw_952 = 0;
double om_953 = 0;
double f_954 = 0;
SB_950 = (GetC(I_809, "spb", ref _ic841[598]) is var _t955 && Truthy(_t955) ? _t955 : SetC(I_809, "spb", Lit(ref _sh[14], _ln[14], New(Fol_25, GetC(P_816, "spin", ref _ic841[599]), ((V)(7.5)), ((V)(0.42))), New(Fol_25, ((V)(0D)), ((V)(10D)), ((V)(0.75))), New(Fol_25, ((V)(0D)), ((V)(6D)), ((V)(0.55))), GetC(P_816, "spin", ref _ic841[600])), ref _ic841[601]));
dd_951 = (ToNum(GetC(P_816, "spin", ref _ic841[602])) - ToNum(GetC(SB_950, "last", ref _ic841[603])));
if ((System.Math.Abs(dd_951) > 180D)) {
double k_956 = 0;
k_956 = (Round((dd_951 / 360D)) * 360D);
OpSetC(GetC(SB_950, "f", ref _ic841[604]), "v", 0, ((V)(k_956)), ref _ic841[605]);
dd_951 = (dd_951 - k_956);
}
SetC(SB_950, "last", GetC(P_816, "spin", ref _ic841[606]), ref _ic841[607]);
InvokeC(GetC(SB_950, "f", ref _ic841[609]), "step", ref _mc861[97], GetC(P_816, "spin", ref _ic841[608]), dt_811);
tw_952 = H419((ToNum(GetC(GetC(SB_950, "f", ref _ic841[610]), "v", ref _ic841[611])) - ToNum(GetC(P_816, "spin", ref _ic841[612]))), (-40D), 40D);
om_953 = (GtN(dt_811, 0.002) ? (System.Math.Abs(dd_951) / ToNum(dt_811)) : 0D);
InvokeC(GetC(SB_950, "w", ref _ic841[613]), "step", ref _mc861[98], ((V)(H419((om_953 / 540D), 0D, 1D))), dt_811);
f_954 = H419(ToNum(GetC(GetC(SB_950, "w", ref _ic841[614]), "v", ref _ic841[615])), 0D, 1D);
InvokeC(GetC(SB_950, "wl", ref _ic841[616]), "step", ref _mc861[99], ((V)(f_954)), dt_811);
SetC(I_809, "spTw", ((V)(((tw_952 * 0.9) * D2R_11))), ref _ic841[617]);
SetC(I_809, "spF", ((V)(f_954)), ref _ic841[618]);
if (!(Truthy(GetC(I_809, "generic", ref _ic841[619])))) {
SetC(P_816, "twist", Add((GetC(P_816, "twist", ref _ic841[620]) is var _t957 && Truthy(_t957) ? _t957 : ((V)(0D))), ((V)(((tw_952 * 0.9) / 40D)))), ref _ic841[621]);
}
OpSetC(P_816, "sq", 0, ((V)((((-0.045) * f_954) + H419(((ToNum(GetC(GetC(SB_950, "wl", ref _ic841[622]), "v", ref _ic841[623])) - f_954) * 0.14), (-0.03), 0.05)))), ref _ic841[624]);
OpSetC(P_816, "lift", 0, ((V)((1.5 * f_954))), ref _ic841[625]);
OpSetC(P_816, "armL", 0, ((V)((18D * f_954))), ref _ic841[626]);
OpSetC(P_816, "armR", 0, ((V)((18D * f_954))), ref _ic841[627]);
}
SetC(I_809, "ed", ((V)(ed_824)), ref _ic841[628]);
OpSetC(P_816, "earL", 0, ((V)(H419((((-ed_824) * 2D) - (ld_825 * 1.3)), (-22D), 22D))), ref _ic841[629]);
OpSetC(P_816, "earR", 0, ((V)(H419(((ed_824 * 2D) - (ld_825 * 1.3)), (-22D), 22D))), ref _ic841[630]);
OpSetC(P_816, "wag", 0, ((V)(H419(((sd_826 * 0.5) - (ed_824 * 3D)), (-30D), 30D))), ref _ic841[631]);
if (Truthy(InvokeC(SOFT_50, "has", ref _mc861[100], GetC(I_809, "key", ref _ic841[632])))) {
V J_958 = default;
V g_959 = default;
V tx_960 = default;
V ty_961 = default;
V M_962 = default;
V lx_963 = default;
double yw_964 = 0;
double spd_965 = 0;
V sg_966 = default;
J_958 = (GetC(I_809, "jel", ref _ic841[633]) is var _t967 && Truthy(_t967) ? _t967 : SetC(I_809, "jel", Lit(ref _sh[15], _ln[15], New(Fol_25, ((V)(0D)), ((V)(7D)), ((V)(0.3))), New(Fol_25, ((V)(0D)), ((V)(8D)), ((V)(0.36)))), ref _ic841[634]));
g_959 = (GetC(st_813, "soft", ref _ic841[635]) is var _t968 && Truthy(_t968) ? _t968 : ((V)(1D)));
tx_960 = Add(Add(Add(Add(GetC(P_816, "x", ref _ic841[636]), ((V)((ToNum(GetC(P_816, "tilt", ref _ic841[637])) * 0.9)))), ((V)((ToNum(GetC(P_816, "turn", ref _ic841[638])) * 5D)))), ((V)((ToNum(GetC(P_816, "bend", ref _ic841[639])) * 0.3)))), GetC(P_816, "lean", ref _ic841[640]));
ty_961 = GetC(P_816, "lift", ref _ic841[641]);
OpSetC(P_816, "bend", 0, ((V)(H419((((ToNum(GetC(GetC(J_958, "x", ref _ic841[642]), "v", ref _ic841[643])) - ToNum(tx_960)) * 2.6) * ToNum(g_959)), (-16D), 16D))), ref _ic841[644]);
OpSetC(P_816, "sq", 0, ((V)(H419((((ToNum(GetC(GetC(J_958, "y", ref _ic841[645]), "v", ref _ic841[646])) - ToNum(ty_961)) * 0.008) * ToNum(g_959)), (-0.06), 0.06))), ref _ic841[647]);
M_962 = (GetC(I_809, "mot", ref _ic841[648]) is var _t969 && Truthy(_t969) ? _t969 : SetC(I_809, "mot", Lit(ref _sh[16], _ln[16], V.Null, ((V)(0D)), ((V)(0D)), New(Fol_25, ((V)(0D)), ((V)(15D)), ((V)(1D))), New(Fol_25, ((V)(0D)), ((V)(15D)), ((V)(1D)))), ref _ic841[649]));
lx_963 = Add(Add(Add(GetC(P_816, "x", ref _ic841[650]), ((V)((ToNum(GetC(P_816, "tilt", ref _ic841[651])) * 0.9)))), GetC(P_816, "lean", ref _ic841[652])), ((V)((ToNum(GetC(P_816, "bend", ref _ic841[653])) * 0.35))));
yw_964 = (ToNum(Add(Add(GetC(P_816, "turn", ref _ic841[654]), GetC(P_816, "hyaw", ref _ic841[655])), GetC(P_816, "twist", ref _ic841[656]))) * 40D);
if ((!GetC(M_962, "lx", ref _ic841[657]).IsNullish && GtN(dt_811, 0.002))) {
InvokeC(GetC(M_962, "vx", ref _ic841[660]), "step", ref _mc861[101], ((V)((((ToNum(lx_963) - ToNum(GetC(M_962, "lx", ref _ic841[658]))) / ToNum(dt_811)) + ((((yw_964 - ToNum(GetC(M_962, "yw", ref _ic841[659]))) * D2R_11) / ToNum(dt_811)) * 4D)))), dt_811);
InvokeC(GetC(M_962, "vy", ref _ic841[663]), "step", ref _mc861[102], ((V)((((-(ToNum(GetC(P_816, "lift", ref _ic841[661])) - ToNum(GetC(M_962, "ly", ref _ic841[662])))) / ToNum(dt_811)) * 0.45))), dt_811);
}
SetC(M_962, "lx", lx_963, ref _ic841[664]);
SetC(M_962, "ly", GetC(P_816, "lift", ref _ic841[665]), ref _ic841[666]);
SetC(M_962, "yw", ((V)(yw_964)), ref _ic841[667]);
spd_965 = Hypot(ToNum(GetC(GetC(M_962, "vx", ref _ic841[668]), "v", ref _ic841[669])), ToNum(GetC(GetC(M_962, "vy", ref _ic841[670]), "v", ref _ic841[671])));
sg_966 = (!GetC(st_813, "stretch", ref _ic841[673]).IsNullish ? GetC(st_813, "stretch", ref _ic841[672]) : ((V)(1D)));
SetC(I_809, "ms", ((spd_965 > 2D) ? Lit(ref _sh[17], _ln[17], ((V)(H419(((spd_965 * 0.0034) * ToNum(sg_966)), 0D, (0.26 * Max(1D, (ToNum(sg_966) * 0.8)))))), ((V)((ToNum(GetC(GetC(M_962, "vx", ref _ic841[674]), "v", ref _ic841[675])) / spd_965))), ((V)((ToNum(GetC(GetC(M_962, "vy", ref _ic841[676]), "v", ref _ic841[677])) / spd_965)))) : V.Null), ref _ic841[678]);
} else {
SetC(I_809, "ms", V.Null, ref _ic841[679]);
}
if (Truthy((GetC(P_816, "sk", ref _ic841[680]) is var _t970 && Truthy(_t970) ? _t970 : GetC(P_816, "dv", ref _ic841[681])))) {
OpSetC(P_816, "lift", 1, Add((GetC(P_816, "sk", ref _ic841[682]) is var _t971 && Truthy(_t971) ? _t971 : ((V)(0D))), ((V)((ToNum((GetC(P_816, "dv", ref _ic841[683]) is var _t972 && Truthy(_t972) ? _t972 : ((V)(0D)))) * 30D)))), ref _ic841[684]);
}
{
V lf_973 = default;
double tw_974 = 0;
double airB_975 = 0;
double air_976 = 0;
V jk_977 = default;
V jm_978 = default;
double nsT_979 = 0;
V nsv_980 = default;
lf_973 = (((V)(ToNum(GetC(P_816, "lift", ref _ic841[685])))) is var _t981 && Truthy(_t981) ? _t981 : ((V)(0D)));
tw_974 = ((((ToNum(Add((((V)(ToNum(GetC(P_816, "tilt", ref _ic841[686])))) is var _t982 && Truthy(_t982) ? _t982 : ((V)(0D))), ((V)(180D)))) % 360D) + 360D) % 360D) - 180D);
airB_975 = (H417(H419(((ToNum(lf_973) - 1.5) / 7D), 0D, 1D)) * (1D - H419(ToNum((((V)(ToNum(GetC(P_816, "sit", ref _ic841[687])))) is var _t983 && Truthy(_t983) ? _t983 : ((V)(0D)))), 0D, 1D)));
air_976 = (airB_975 * (1D - H417(((System.Math.Abs(tw_974) - 25D) / 20D))));
jk_977 = ((V)(JsStrBuf.Begin().V(GetC(GetC(I_809, "cur", ref _ic841[688]), "name", ref _ic841[689])).S("@").V((GetC(I_809, "key", ref _ic841[690]) is var _t984 && Truthy(_t984) ? _t984 : ((V)("")))).End()));
jm_978 = GetK(JUMPY_21, jk_977);
if (jm_978.IsNullish) {
double lo_985 = 0;
double hi_986 = 0;
double sd_987 = 0;
lo_985 = 1000000000D;
hi_986 = (-1000000000D);
sd_987 = Min(8000D, ToNum(((GetC(st_813, "dur", ref _ic841[691]) is var _t988 && Truthy(_t988) ? _t988 : GetC(st_813, "loop", ref _ic841[692])) is var _t989 && Truthy(_t989) ? _t989 : ((V)(3000D)))));
{
double u_990 = 0;
u_990 = 0D;
while (true) {
if (!((u_990 <= sd_987))) break;
V v_992 = default;
v_992 = (((V)(ToNum(GetC(Call(poseAt_51, V.Undef, GetC(GetC(I_809, "cur", ref _ic841[693]), "name", ref _ic841[694]), ((V)(u_990)), GetC(I_809, "key", ref _ic841[695])), "lift", ref _ic841[696])))) is var _t993 && Truthy(_t993) ? _t993 : ((V)(0D)));
lo_985 = Min(lo_985, ToNum(v_992));
hi_986 = Max(hi_986, ToNum(v_992));
u_990 = (u_990 + 50D);
}
}
jm_978 = SetK(JUMPY_21, jk_977, ((V)((hi_986 - lo_985))));
}
nsT_979 = Max((GeN(jm_978, 1.5) ? 1D : 0D), (H417(((ToNum(lf_973) - 0.3) / 1D)) * (1D - H419(ToNum((((V)(ToNum(GetC(P_816, "sit", ref _ic841[697])))) is var _t994 && Truthy(_t994) ? _t994 : ((V)(0D)))), 0D, 1D))));
nsv_980 = (GetC(I_809, "airNS", ref _ic841[698]) is var _t995 && Truthy(_t995) ? _t995 : ((V)(0D)));
SetC(I_809, "airNS", ((V)((Gt(((V)(nsT_979)), nsv_980) ? (GeN(jm_978, 1.5) ? nsT_979 : Min(nsT_979, ToNum(Add(nsv_980, ((V)((ToNum(dt_811) * 20D))))))) : Max(nsT_979, (ToNum(nsv_980) - (ToNum(dt_811) * 4D)))))), ref _ic841[699]);
SetC(I_809, "noStr", ((V)(((ARMX_20 < 0D) ? 1D : ((ARMX_20 > 0D) ? 0D : (Truthy(Call(noStrOf_19, V.Undef, GetC(GetC(I_809, "cur", ref _ic841[702]), "name", ref _ic841[703]))) ? Min(1D, ToNum(Add((GetC(I_809, "noStr", ref _ic841[700]) is var _t996 && Truthy(_t996) ? _t996 : ((V)(0D))), ((V)((ToNum(dt_811) * 8D)))))) : Max(0D, (ToNum((GetC(I_809, "noStr", ref _ic841[701]) is var _t997 && Truthy(_t997) ? _t997 : ((V)(0D)))) - (ToNum(dt_811) * 4D)))))))), ref _ic841[704]);
if (((air_976 > 0.002) && (System.Math.Abs(tw_974) > 0.3))) {
double T_998 = 0;
double a_999 = 0;
V hiR_1000 = default;
V kH_1001 = default;
V kL_1002 = default;
V h0_1003 = default;
V l0_1004 = default;
double k_1005 = 0;
double top_1006 = 0;
T_998 = (H419((tw_974 / 9D), (-1.2), 1.2) * air_976);
a_999 = System.Math.Abs(T_998);
hiR_1000 = ((T_998 < 0D) ? V.True : V.False);
kH_1001 = ((V)((Truthy(hiR_1000) ? "armR" : "armL")));
kL_1002 = ((V)((Truthy(hiR_1000) ? "armL" : "armR")));
h0_1003 = (((V)(ToNum(GetK(P_816, kH_1001)))) is var _t1007 && Truthy(_t1007) ? _t1007 : ((V)(0D)));
l0_1004 = (((V)(ToNum(GetK(P_816, kL_1002)))) is var _t1008 && Truthy(_t1008) ? _t1008 : ((V)(0D)));
k_1005 = Min(1D, (a_999 * 1.25));
top_1006 = ((!(Truthy(GetC(I_809, "generic", ref _ic841[705]))) && !(Truthy((GetC(I_809, "RG", ref _ic841[706]) is var _t1009 && !Truthy(_t1009) ? _t1009 : GetC(GetC(I_809, "RG", ref _ic841[707]), "wing", ref _ic841[708]))))) ? 125D : 130D);
if (LtN(h0_1003, top_1006)) {
SetK(P_816, kH_1001, Add(h0_1003, ((V)(((top_1006 - ToNum(h0_1003)) * k_1005)))));
}
SetK(P_816, kL_1002, Add(l0_1004, ((V)((8D * a_999)))));
SetK(P_816, ((V)((Truthy(hiR_1000) ? "footR" : "footL"))), Add((((V)(ToNum(GetK(P_816, ((V)((Truthy(hiR_1000) ? "footR" : "footL"))))))) is var _t1010 && Truthy(_t1010) ? _t1010 : ((V)(0D))), ((V)((3.6 * a_999)))));
SetK(P_816, ((V)((Truthy(hiR_1000) ? "footL" : "footR"))), Add((((V)(ToNum(GetK(P_816, ((V)((Truthy(hiR_1000) ? "footL" : "footR"))))))) is var _t1011 && Truthy(_t1011) ? _t1011 : ((V)(0D))), ((V)((0.6 * a_999)))));
}
}
SetC(I_809, "propZ", GetC(st_813, "propZ", ref _ic841[709]), ref _ic841[710]);
if (Truthy(GetC(I_809, "generic", ref _ic841[711]))) {
if (!(Truthy(GetC(I_809, "ready", ref _ic841[712])))) {
return default;
}
InvokeC(I_809, "render", ref _mc861[103], I_809, P_816, now_810);
} else {
Call(render_70, V.Undef, I_809, P_816, now_810);
}
if (Truthy(GetC(I_809, "olDirty", ref _ic841[713]))) {
Call(outline_102, V.Undef, I_809);
}
if (Truthy(GetC(I_809, "olEls", ref _ic841[714]))) {
Call(outlineTick_103, V.Undef, I_809);
}
tt_827 = (ToNum(now_810) - ToNum(GetC(GetC(I_809, "cur", ref _ic841[715]), "t0", ref _ic841[716])));
fx_828 = (GetC(st_813, "fx", ref _ic841[717]) is var _t1012 && Truthy(_t1012) ? _t1012 : GetK(FX_69, GetC(GetC(I_809, "cur", ref _ic841[718]), "name", ref _ic841[719])));
pr_829 = (Truthy(GetC(st_813, "prop", ref _ic841[721])) ? InvokeC(st_813, "prop", ref _mc861[104], I_809, ((V)(tt_827))) : (Truthy(GetC(I_809, "propFn", ref _ic841[720])) ? InvokeC(I_809, "propFn", ref _mc861[105], I_809, now_810) : ((V)(""))));
if (Truthy((pr_829 is var _t1013 && Truthy(_t1013) ? _t1013 : GetC(I_809, "propOn", ref _ic841[722])))) {
SetC(GetC(GetC(I_809, "pg", ref _ic841[723]), "prop", ref _ic841[724]), "innerHTML", pr_829, ref _ic841[725]);
SetC(I_809, "propOn", (!(!(Truthy(pr_829))) ? V.True : V.False), ref _ic841[726]);
}
SetC(GetC(I_809, "fxG", ref _ic841[727]), "innerHTML", Add(Add(Add(Add(Call(drawParts_60, V.Undef, I_809, dt_811), (Truthy(fx_828) ? Call(fx_828, V.Undef, I_809, ((V)(tt_827))) : ((V)("")))), Call(water_65, V.Undef, I_809, P_816, now_810)), Call(dustBath_64, V.Undef, I_809, P_816, now_810)), Call(whipFx_68, V.Undef, I_809, P_816)), ref _ic841[728]);
return default;
}, 3, "tick", false);
whipFx_68 = Fn((V _self1014, int _argc1015, V I_1021, V P_1022, V _a1019, V _a1020, V[] _rest1016) => {
MC[] _mc1034 = _mc;
IC[] _ic1025 = _ic;
double s_1023 = 0;
V R_1024 = default;
if (_self1014.IsNullish) _self1014 = GlobalV;
s_1023 = H419(ToNum((((V)(ToNum(GetC(P_1022, "sblur", ref _ic1025[729])))) is var _t1026 && Truthy(_t1026) ? _t1026 : ((V)(0D)))), 0D, 1.5);
R_1024 = (GetC(I_1021, "root", ref _ic1025[730]) is var _t1027 && Truthy(_t1027) ? _t1027 : GetC(I_1021, "art", ref _ic1025[731]));
if (!(Truthy(R_1024))) {
return ((V)(""));
}
if (((s_1023 > 0.02) && !(Truthy(GetC(I_1021, "mbW", ref _ic1025[732]))))) {
V svg_1028 = default;
V NS_1029 = default;
V df_1030 = default;
V f_1031 = default;
V b_1032 = default;
V W_1033 = default;
svg_1028 = GetC(R_1024, "ownerSVGElement", ref _ic1025[733]);
NS_1029 = ((V)("http://www.w3.org/2000/svg"));
df_1030 = (InvokeC(svg_1028, "querySelector", ref _mc1034[106], ((V)("defs"))) is var _t1035 && Truthy(_t1035) ? _t1035 : InvokeC(svg_1028, "insertBefore", ref _mc1034[108], InvokeC(GV("document", ref _ic1025[734]), "createElementNS", ref _mc1034[107], NS_1029, ((V)("defs"))), GetC(svg_1028, "firstChild", ref _ic1025[735])));
f_1031 = InvokeC(GV("document", ref _ic1025[736]), "createElementNS", ref _mc1034[109], NS_1029, ((V)("filter")));
b_1032 = InvokeC(GV("document", ref _ic1025[737]), "createElementNS", ref _mc1034[110], NS_1029, ((V)("feGaussianBlur")));
W_1033 = InvokeC(GV("document", ref _ic1025[738]), "createElementNS", ref _mc1034[111], NS_1029, ((V)("g")));
InvokeC(f_1031, "setAttribute", ref _mc1034[112], ((V)("id")), ((V)(JsStrBuf.Begin().S("mbl").V(GetC(I_1021, "u", ref _ic1025[739])).End())));
InvokeC(f_1031, "setAttribute", ref _mc1034[113], ((V)("x")), ((V)("-40%")));
InvokeC(f_1031, "setAttribute", ref _mc1034[114], ((V)("y")), ((V)("-10%")));
InvokeC(f_1031, "setAttribute", ref _mc1034[115], ((V)("width")), ((V)("180%")));
InvokeC(f_1031, "setAttribute", ref _mc1034[116], ((V)("height")), ((V)("120%")));
InvokeC(b_1032, "setAttribute", ref _mc1034[117], ((V)("in")), ((V)("SourceGraphic")));
InvokeC(b_1032, "setAttribute", ref _mc1034[118], ((V)("stdDeviation")), ((V)("0 0")));
InvokeC(f_1031, "appendChild", ref _mc1034[119], b_1032);
InvokeC(df_1030, "appendChild", ref _mc1034[120], f_1031);
InvokeC(GetC(R_1024, "parentNode", ref _ic1025[740]), "insertBefore", ref _mc1034[121], W_1033, R_1024);
InvokeC(W_1033, "appendChild", ref _mc1034[122], R_1024);
SetC(I_1021, "mbW", W_1033, ref _ic1025[741]);
SetC(I_1021, "mbF", b_1032, ref _ic1025[742]);
}
if (!(Truthy(GetC(I_1021, "mbW", ref _ic1025[743])))) {
return ((V)(""));
}
if ((s_1023 <= 0.02)) {
if (Truthy(GetC(I_1021, "mbOn", ref _ic1025[744]))) {
InvokeC(GetC(I_1021, "mbW", ref _ic1025[745]), "removeAttribute", ref _mc1034[123], ((V)("filter")));
SetC(I_1021, "mbOn", (false ? V.True : V.False), ref _ic1025[746]);
}
return ((V)(""));
}
InvokeC(GetC(I_1021, "mbF", ref _ic1025[747]), "setAttribute", ref _mc1034[124], ((V)("stdDeviation")), ((V)(JsStrBuf.Begin().N(H423((s_1023 * 3.4))).S(" 0").End())));
if (!(Truthy(GetC(I_1021, "mbOn", ref _ic1025[748])))) {
InvokeC(GetC(I_1021, "mbW", ref _ic1025[750]), "setAttribute", ref _mc1034[125], ((V)("filter")), ((V)(JsStrBuf.Begin().S("url(#mbl").V(GetC(I_1021, "u", ref _ic1025[749])).S(")").End())));
SetC(I_1021, "mbOn", (true ? V.True : V.False), ref _ic1025[751]);
}
return ((V)(""));
return default;
}, 2, "whipFx", false);
render_70 = Fn((V _self1036, int _argc1037, V I_1043, V P_1044, V now_1045, V _a1042, V[] _rest1038) => {
MC[] _mc1364 = _mc;
IC[] _ic1131 = _ic;
V D_1046 = default;
V R_1047 = default;
V E_1048 = default;
V G_1049 = default;
double Hh_1050 = 0;
V HX_1051 = default;
V HY_1052 = default;
V HR_1053 = default;
V SR_1054 = default;
V HRY_1055 = default;
V SRY_1056 = default;
double KY_1057 = 0;
V NX_1058 = default;
V NY_1059 = default;
double yb_1060 = 0;
double yh_1061 = 0;
double ya_1062 = 0;
double cya_1063 = 0;
double sya_1064 = 0;
double ph_1065 = 0;
double cyb_1066 = 0;
double syb_1067 = 0;
double cyh_1068 = 0;
double syh_1069 = 0;
double cp_1070 = 0;
double sp_1071 = 0;
double bnd_1072 = 0;
double HN_1073 = 0;
V MS_1074 = default;
V MAx_1075 = default;
double MAy_1076 = 0;
double sq_1077 = 0;
double sy_1078 = 0;
double tr_1079 = 0;
double ct_1080 = 0;
double stt_1081 = 0;
V dn_1082 = default;
V glob_1083 = default;
V hs_1084 = default;
double hr_1085 = 0;
double chr_1086 = 0;
double shr_1087 = 0;
double hyo_1088 = 0;
V headT_1089 = default;
V sz_1090 = default;
V sph_1091 = default;
V sphZ_1092 = default;
V face_1093 = default;
V face0_1094 = default;
V wrapF_1095 = default;
V vis_1096 = default;
V zc_1097 = default;
double yw_1098 = 0;
double hY_1099 = 0;
double hw_1100 = 0;
double HP_1101 = 0;
V hugF_1102 = default;
V byw_1103 = default;
V bywZ_1104 = default;
V set_1105 = default;
double pf_1106 = 0;
V hF_1107 = default;
V skD_1108 = default;
double rd_1109 = 0;
double gr_1110 = 0;
V keys_1111 = default;
V LSK_1112 = default;
V KIN_1113 = default;
V MZ_1114 = default;
V NS0_1115 = default;
double sm_1116 = 0;
V decal_1117 = default;
V CK_1118 = default;
double ox_1119 = 0;
double oy_1120 = 0;
double ws_1121 = 0;
double h_1122 = 0;
double qz_1123 = 0;
double cr_1124 = 0;
double ty_1125 = 0;
double wk_1126 = 0;
V wFold_1127 = default;
double gl_1128 = 0;
V order_1129 = default;
V os_1130 = default;
if (_self1036.IsNullish) _self1036 = GlobalV;
D_1046 = GetC(I_1043, "D", ref _ic1131[752]);
R_1047 = GetC(I_1043, "RG", ref _ic1131[753]);
E_1048 = GetC(I_1043, "E", ref _ic1131[754]);
G_1049 = GetC(D_1046, "G", ref _ic1131[755]);
Hh_1050 = (ToNum(G_1049) - ToNum(GetC(D_1046, "top", ref _ic1131[756])));
{ V _t1132 = GetC(D_1046, "head", ref _ic1131[757]);
{ V _t1133 = ListOf(_t1132);
{ V _t1134 = GetIdx(_t1133, 0D);
HX_1051 = _t1134; }
{ V _t1135 = GetIdx(_t1133, 1D);
HY_1052 = _t1135; }
{ V _t1136 = GetIdx(_t1133, 2D);
HR_1053 = _t1136; }
} }
SR_1054 = Add(HR_1053, ((V)(0.5)));
HRY_1055 = (GetI(GetC(D_1046, "head", ref _ic1131[758]), 3) is var _t1137 && Truthy(_t1137) ? _t1137 : HR_1053);
SRY_1056 = Add(HRY_1055, ((V)(0.5)));
KY_1057 = (ToNum(SRY_1056) / ToNum(SR_1054));
{ V _t1138 = GetC(D_1046, "neck", ref _ic1131[759]);
{ V _t1139 = ListOf(_t1138);
{ V _t1140 = GetIdx(_t1139, 0D);
NX_1058 = _t1140; }
{ V _t1141 = GetIdx(_t1139, 1D);
NY_1059 = _t1141; }
} }
yb_1060 = (ToNum(Add(GetC(P_1044, "spin", ref _ic1131[760]), ((V)((ToNum(GetC(P_1044, "turn", ref _ic1131[761])) * 40D))))) * D2R_11);
yh_1061 = (yb_1060 + ((ToNum(Add((GetC(P_1044, "hyaw", ref _ic1131[762]) is var _t1142 && Truthy(_t1142) ? _t1142 : ((V)(0D))), (GetC(P_1044, "twist", ref _ic1131[763]) is var _t1143 && Truthy(_t1143) ? _t1143 : ((V)(0D))))) * 40D) * D2R_11));
ya_1062 = (yb_1060 + (((ToNum((GetC(P_1044, "twist", ref _ic1131[764]) is var _t1144 && Truthy(_t1144) ? _t1144 : ((V)(0D)))) * 24D) + (Truthy(GetC(D_1046, "hideBody", ref _ic1131[766])) ? (ToNum((GetC(P_1044, "hyaw", ref _ic1131[765]) is var _t1145 && Truthy(_t1145) ? _t1145 : ((V)(0D)))) * 40D) : 0D)) * D2R_11));
cya_1063 = FdLibm.Cos(ya_1062);
sya_1064 = FdLibm.Sin(ya_1062);
ph_1065 = ((ToNum(GetC(P_1044, "pitch", ref _ic1131[767])) * 22D) * D2R_11);
cyb_1066 = FdLibm.Cos(yb_1060);
syb_1067 = FdLibm.Sin(yb_1060);
cyh_1068 = FdLibm.Cos(yh_1061);
syh_1069 = FdLibm.Sin(yh_1061);
cp_1070 = FdLibm.Cos(ph_1065);
sp_1071 = FdLibm.Sin(ph_1065);
bnd_1072 = (H419(ToNum((GetC(P_1044, "bend", ref _ic1131[768]) is var _t1146 && Truthy(_t1146) ? _t1146 : ((V)(0D)))), (-32D), 32D) * D2R_11);
HN_1073 = Max(8D, ((ToNum(G_1049) - ToNum(GetI(GetC(D_1046, "neck", ref _ic1131[769]), 1))) + 2D));
MS_1074 = (Truthy((GetC(I_1043, "ms", ref _ic1131[771]) is var _t1147 && !Truthy(_t1147) ? _t1147 : (GtN(GetC(GetC(I_1043, "ms", ref _ic1131[772]), "s", ref _ic1131[773]), 0.004) ? V.True : V.False))) ? GetC(I_1043, "ms", ref _ic1131[770]) : V.Null);
MAx_1075 = Add(((V)(50D)), GetC(P_1044, "x", ref _ic1131[774]));
MAy_1076 = ((ToNum(G_1049) - ToNum(GetC(P_1044, "lift", ref _ic1131[775]))) - ((ToNum(G_1049) - ToNum(GetI(GetC(D_1046, "head", ref _ic1131[776]), 1))) * (1D - H419(ToNum(GetC(P_1044, "sq", ref _ic1131[777])), (-0.25), 0.45))));
sq_1077 = H419(ToNum(GetC(P_1044, "sq", ref _ic1131[778])), (-0.25), 0.45);
sy_1078 = (1D - sq_1077);
tr_1079 = (ToNum(GetC(P_1044, "tilt", ref _ic1131[779])) * D2R_11);
ct_1080 = FdLibm.Cos(tr_1079);
stt_1081 = FdLibm.Sin(tr_1079);
dn_1082 = (Truthy((GetC(I_1043, "dent", ref _ic1131[781]) is var _t1148 && !Truthy(_t1148) ? _t1148 : (GtN(GetC(GetC(I_1043, "dent", ref _ic1131[782]), "a", ref _ic1131[783]), 0.01) ? V.True : V.False))) ? GetC(I_1043, "dent", ref _ic1131[780]) : V.Null);
glob_1083 = FnTup((V _arrowThis1157, int _argc1149, V x_1155, V y_1156, V _a1153, V _a1154, V[] _rest1150) => {
IC[] _ic1169 = _ic;
double u_1158 = 0;
double kx_1159 = 0;
double X0_1160 = 0;
double h_1161 = 0;
double X_1162 = 0;
double Y_1163 = 0;
V gx_1164 = default;
double gy_1165 = 0;
if (Truthy(dn_1082)) {
double ddx_1166 = 0;
double ddy_1167 = 0;
double g_1168 = 0;
ddx_1166 = (ToNum(x_1155) - ToNum(GetC(dn_1082, "x", ref _ic1169[784])));
ddy_1167 = (ToNum(y_1156) - ToNum(GetC(dn_1082, "y", ref _ic1169[785])));
g_1168 = FdLibm.Exp(((-((ddx_1166 * ddx_1166) + (ddy_1167 * ddy_1167))) / (90D * ToNum((GetC(dn_1082, "w", ref _ic1169[786]) is var _t1170 && Truthy(_t1170) ? _t1170 : ((V)(1D)))))));
if ((g_1168 > 0.01)) {
double vx_1171 = 0;
double vy_1172 = 0;
V L_1173 = default;
vx_1171 = (50D - ToNum(GetC(dn_1082, "x", ref _ic1169[787])));
vy_1172 = (60D - ToNum(GetC(dn_1082, "y", ref _ic1169[788])));
L_1173 = (((V)(Hypot(vx_1171, vy_1172))) is var _t1174 && Truthy(_t1174) ? _t1174 : ((V)(1D)));
x_1155 = Add(x_1155, ((V)(((((vx_1171 / ToNum(L_1173)) * ToNum(GetC(dn_1082, "a", ref _ic1169[789]))) * 4.5) * g_1168))));
y_1156 = Add(y_1156, ((V)(((((vy_1172 / ToNum(L_1173)) * ToNum(GetC(dn_1082, "a", ref _ic1169[790]))) * 4.5) * g_1168))));
}
}
u_1158 = H419(((ToNum(G_1049) - ToNum(y_1156)) / Hh_1050), 0D, 1D);
kx_1159 = (1D + (sq_1077 * (0.45 + (((0.6 * 4D) * u_1158) * (1D - u_1158)))));
X0_1160 = (((ToNum(x_1155) - 50D) * kx_1159) + (ToNum(GetC(P_1044, "lean", ref _ic1169[791])) * Pow(u_1158, 1.5)));
h_1161 = ((ToNum(G_1049) - ToNum(y_1156)) * sy_1078);
X_1162 = X0_1160;
Y_1163 = (-h_1161);
if (NumTruthy(bnd_1072)) {
double hn_1175 = 0;
double c_1176 = 0;
hn_1175 = (HN_1073 * sy_1078);
c_1176 = (bnd_1072 / hn_1175);
if ((h_1161 <= hn_1175)) {
double a_1177 = 0;
a_1177 = (c_1176 * h_1161);
X_1162 = (((1D - FdLibm.Cos(a_1177)) / c_1176) + (X0_1160 * FdLibm.Cos(a_1177)));
Y_1163 = (-((FdLibm.Sin(a_1177) / c_1176) - (X0_1160 * FdLibm.Sin(a_1177))));
} else {
double dh_1178 = 0;
double cb_1179 = 0;
double sb_1180 = 0;
dh_1178 = (h_1161 - hn_1175);
cb_1179 = FdLibm.Cos(bnd_1072);
sb_1180 = FdLibm.Sin(bnd_1072);
X_1162 = ((((1D - cb_1179) / c_1176) + (X0_1160 * cb_1179)) + (dh_1178 * sb_1180));
Y_1163 = (-(((sb_1180 / c_1176) - (X0_1160 * sb_1180)) + (dh_1178 * cb_1179)));
}
}
gx_1164 = Add(((V)(((50D + (X_1162 * ct_1080)) - (Y_1163 * stt_1081)))), GetC(P_1044, "x", ref _ic1169[792]));
gy_1165 = (ToNum(Add(Add(G_1049, ((V)((X_1162 * stt_1081)))), ((V)((Y_1163 * ct_1080))))) - ToNum(GetC(P_1044, "lift", ref _ic1169[793])));
if (Truthy(MS_1074)) {
double w_1181 = 0;
double k_1182 = 0;
double dx_1183 = 0;
double dy_1184 = 0;
double al_1185 = 0;
double pe_1186 = 0;
w_1181 = H417((u_1158 * 1.5));
k_1182 = (1D + (ToNum(GetC(MS_1074, "s", ref _ic1169[794])) * w_1181));
dx_1183 = (ToNum(gx_1164) - ToNum(MAx_1075));
dy_1184 = (gy_1165 - MAy_1076);
al_1185 = (((dx_1183 * ToNum(GetC(MS_1074, "c", ref _ic1169[795]))) + (dy_1184 * ToNum(GetC(MS_1074, "n", ref _ic1169[796])))) * k_1182);
pe_1186 = ((((-dx_1183) * ToNum(GetC(MS_1074, "n", ref _ic1169[797]))) + (dy_1184 * ToNum(GetC(MS_1074, "c", ref _ic1169[798])))) / k_1182);
gx_1164 = ((V)((ToNum(Add(MAx_1075, ((V)((al_1185 * ToNum(GetC(MS_1074, "c", ref _ic1169[799]))))))) - (pe_1186 * ToNum(GetC(MS_1074, "n", ref _ic1169[800]))))));
gy_1165 = ((MAy_1076 + (al_1185 * ToNum(GetC(MS_1074, "n", ref _ic1169[801])))) + (pe_1186 * ToNum(GetC(MS_1074, "c", ref _ic1169[802]))));
}
return new Tup(gx_1164, ((V)(gy_1165)));
return default;
}, 2, "", true);
hs_1084 = GetC(I_1043, "hs", ref _ic1131[803]);
hr_1085 = (ToNum(GetC(P_1044, "htilt", ref _ic1131[804])) * D2R_11);
chr_1086 = FdLibm.Cos(hr_1085);
shr_1087 = FdLibm.Sin(hr_1085);
hyo_1088 = ((-ToNum(GetC(P_1044, "pitch", ref _ic1131[805]))) * 1.1);
headT_1089 = FnTup((V _arrowThis1195, int _argc1187, V x_1193, V y_1194, V _a1191, V _a1192, V[] _rest1188) => {
double dx_1196 = 0;
double dy_1197 = 0;
x_1193 = ((V)((50D + ((ToNum(x_1193) - 50D) * (1D + (ToNum(hs_1084) * 0.6))))));
y_1194 = ((V)(((ToNum(NY_1059) - ((ToNum(NY_1059) - ToNum(y_1194)) * (1D - ToNum(hs_1084)))) + hyo_1088)));
dx_1196 = (ToNum(x_1193) - ToNum(NX_1058));
dy_1197 = (ToNum(y_1194) - ToNum(NY_1059));
return CallT(glob_1083, V.Undef, ((V)((ToNum(Add(NX_1058, ((V)((dx_1196 * chr_1086))))) - (dy_1197 * shr_1087)))), Add(Add(NY_1059, ((V)((dx_1196 * shr_1087)))), ((V)((dy_1197 * chr_1086)))));
return default;
}, 2, "", true);
sz_1090 = Fn((V _arrowThis1207, int _argc1198, V dx_1204, V dy_1205, V zm_1206, V _a1203, V[] _rest1199) => {
double q_1208 = 0;
double z_1209 = 0;
if (string.Equals(Typeof(zm_1206), "number")) {
return zm_1206;
}
q_1208 = ((1D - ((ToNum(dx_1204) / ToNum(SR_1054)) * (ToNum(dx_1204) / ToNum(SR_1054)))) - ((ToNum(dy_1205) / ToNum(SRY_1056)) * (ToNum(dy_1205) / ToNum(SRY_1056))));
z_1209 = ((q_1208 > 0D) ? (ToNum(SR_1054) * System.Math.Sqrt(q_1208)) : 0D);
return ((V)((SEqS(zm_1206, "b") ? (-z_1209) : z_1209)));
return default;
}, 3, "", true);
sph_1091 = FnTup((V _arrowThis1219, int _argc1210, V x_1216, V y_1217, V zm_1218, V _a1215, V[] _rest1211) => {
double dx_1220 = 0;
double dy_1221 = 0;
V z_1222 = default;
double x1_1223 = 0;
double z1_1224 = 0;
double X_1225 = 0;
double Y_1226 = 0;
dx_1220 = (ToNum(x_1216) - ToNum(HX_1051));
dy_1221 = (ToNum(y_1217) - ToNum(HY_1052));
z_1222 = Call(sz_1090, V.Undef, ((V)(dx_1220)), ((V)(dy_1221)), zm_1218);
x1_1223 = ((dx_1220 * cyh_1068) + (ToNum(z_1222) * syh_1069));
z1_1224 = (((-dx_1220) * syh_1069) + (ToNum(z_1222) * cyh_1068));
X_1225 = x1_1223;
Y_1226 = ((dy_1221 * cp_1070) - ((z1_1224 * sp_1071) * KY_1057));
if ((SEq(zm_1218, V.Undef) && ((((dy_1221 * sp_1071) / KY_1057) + (z1_1224 * cp_1070)) < 0D))) {
V nr_1227 = default;
nr_1227 = (((V)(Hypot((X_1225 / ToNum(SR_1054)), (Y_1226 / ToNum(SRY_1056))))) is var _t1228 && Truthy(_t1228) ? _t1228 : ((V)(1D)));
X_1225 = (X_1225 / ToNum(nr_1227));
Y_1226 = (Y_1226 / ToNum(nr_1227));
}
return CallT(headT_1089, V.Undef, Add(HX_1051, ((V)(X_1225))), Add(HY_1052, ((V)(Y_1226))));
return default;
}, 3, "", true);
sphZ_1092 = Fn((V _arrowThis1238, int _argc1229, V x_1235, V y_1236, V zm_1237, V _a1234, V[] _rest1230) => {
double dx_1239 = 0;
double dy_1240 = 0;
V z_1241 = default;
double z1_1242 = 0;
dx_1239 = (ToNum(x_1235) - ToNum(HX_1051));
dy_1240 = (ToNum(y_1236) - ToNum(HY_1052));
z_1241 = Call(sz_1090, V.Undef, ((V)(dx_1239)), ((V)(dy_1240)), zm_1237);
z1_1242 = (((-dx_1239) * syh_1069) + (ToNum(z_1241) * cyh_1068));
return ((V)((((dy_1240 * sp_1071) / KY_1057) + (z1_1242 * cp_1070))));
return default;
}, 3, "", true);
face_1093 = FnTup((V _arrowThis1251, int _argc1243, V x_1249, V y_1250, V _a1247, V _a1248, V[] _rest1244) => {
return CallT(sph_1091, V.Undef, x_1249, y_1250);
}, 2, "", true);
face0_1094 = face_1093;
wrapF_1095 = FnTup((V _arrowThis1260, int _argc1252, V x_1258, V y_1259, V _a1256, V _a1257, V[] _rest1253) => {
double dx_1261 = 0;
double dy_1262 = 0;
double q_1263 = 0;
double w_1264 = 0;
Tup a_1265 = default;
Tup b_1266 = default;
dx_1261 = (ToNum(x_1258) - ToNum(HX_1051));
dy_1262 = (ToNum(y_1259) - ToNum(HY_1052));
q_1263 = ((1D - ((dx_1261 / ToNum(SR_1054)) * (dx_1261 / ToNum(SR_1054)))) - ((dy_1262 / ToNum(SRY_1056)) * (dy_1262 / ToNum(SRY_1056))));
w_1264 = H417(((q_1263 - 0.04) / 0.32));
if ((w_1264 >= 1D)) {
return CallT(sph_1091, V.Undef, x_1258, y_1259);
}
a_1265 = CallT(sph_1091, V.Undef, x_1258, y_1259);
b_1266 = CallT(headT_1089, V.Undef, x_1258, y_1259);
return new Tup(Add(b_1266.Get(0), ((V)(((ToNum(a_1265.Get(0)) - ToNum(b_1266.Get(0))) * w_1264)))), Add(b_1266.Get(1), ((V)(((ToNum(a_1265.Get(1)) - ToNum(b_1266.Get(1))) * w_1264)))));
return default;
}, 2, "", true);
vis_1096 = Fn((V _arrowThis1274, int _argc1267, V z_1273, V _a1270, V _a1271, V _a1272, V[] _rest1268) => {
return ((V)(H417(((ToNum(z_1273) - 1.5) / 6D))));
}, 1, "", true);
zc_1097 = Fn((V _arrowThis1284, int _argc1275, V x_1281, V y_1282, V zm_1283, V _a1280, V[] _rest1276) => {
return ((V)(H1285(ToNum(Call(sphZ_1092, V.Undef, x_1281, y_1282, zm_1283)))));
}, 3, "", true);
yw_1098 = (((((yh_1061 / D2R_11) % 360D) + 540D) % 360D) - 180D);
hY_1099 = (H419(yw_1098, (-85D), 85D) * D2R_11);
hw_1100 = (1D - H417(((System.Math.Abs(yw_1098) - 45D) / 40D)));
HP_1101 = (System.Math.PI / 2D);
hugF_1102 = FnTup((V _arrowThis1294, int _argc1286, V x_1292, V y_1293, V _a1290, V _a1291, V[] _rest1287) => {
double dx_1295 = 0;
double dy_1296 = 0;
V z_1297 = default;
double r_1298 = 0;
double th_1299 = 0;
double t2_1300 = 0;
double z1_1301 = 0;
V b_1302 = default;
Tup a_1303 = default;
dx_1295 = (ToNum(x_1292) - ToNum(HX_1051));
dy_1296 = (ToNum(y_1293) - ToNum(HY_1052));
z_1297 = Call(sz_1090, V.Undef, ((V)(dx_1295)), ((V)(dy_1296)));
r_1298 = Hypot(dx_1295, ToNum(z_1297));
th_1299 = FdLibm.Atan2(dx_1295, ToNum(z_1297));
t2_1300 = ((th_1299 < 0D) ? ((-HP_1101) + (((th_1299 + HP_1101) * (HP_1101 + hY_1099)) / HP_1101)) : (hY_1099 + ((th_1299 * (HP_1101 - hY_1099)) / HP_1101)));
z1_1301 = (r_1298 * FdLibm.Cos(t2_1300));
b_1302 = Call(headT_1089, V.Undef, Add(HX_1051, ((V)((r_1298 * FdLibm.Sin(t2_1300))))), ((V)((ToNum(Add(HY_1052, ((V)((dy_1296 * cp_1070))))) - ((z1_1301 * sp_1071) * KY_1057)))));
if ((hw_1100 >= 1D)) {
return Tup.Of(b_1302);
}
a_1303 = CallT(wrapF_1095, V.Undef, x_1292, y_1293);
return new Tup(Add(a_1303.Get(0), ((V)(((ToNum(GetI(b_1302, 0)) - ToNum(a_1303.Get(0))) * hw_1100)))), Add(a_1303.Get(1), ((V)(((ToNum(GetI(b_1302, 1)) - ToNum(a_1303.Get(1))) * hw_1100)))));
return default;
}, 2, "", true);
byw_1103 = FnTup((V _arrowThis1313, int _argc1304, V x_1310, V y_1311, V z_1312, V _a1309, V[] _rest1305) => {
return CallT(glob_1083, V.Undef, ((V)(((50D + ((ToNum(x_1310) - 50D) * cyb_1066)) + (ToNum(z_1312) * syb_1067)))), y_1311);
}, 3, "", true);
bywZ_1104 = Fn((V _arrowThis1322, int _argc1314, V x_1320, V z_1321, V _a1318, V _a1319, V[] _rest1315) => {
return ((V)((((-(ToNum(x_1320) - 50D)) * syb_1067) + (ToNum(z_1321) * cyb_1066))));
}, 2, "", true);
set_1105 = Fn((V _arrowThis1332, int _argc1323, V e_1329, V a_1330, V v_1331, V _a1328, V[] _rest1324) => {
MC[] _mc1333 = _mc;
return InvokeC(e_1329, "setAttribute", ref _mc1333[126], a_1330, v_1331);
}, 3, "", true);
if (Truthy(GetC(D_1046, "body3", ref _ic1131[806]))) {
V B3_1334 = default;
V bx_1335 = default;
V by_1336 = default;
V bz_1337 = default;
V brx_1338 = default;
V bry_1339 = default;
V brz_1340 = default;
double t3_1341 = 0;
double c3_1342 = 0;
double s3_1343 = 0;
B3_1334 = GetC(D_1046, "body3", ref _ic1131[807]);
{ V _t1344 = GetC(B3_1334, "c", ref _ic1131[808]);
{ V _t1345 = ListOf(_t1344);
{ V _t1346 = GetIdx(_t1345, 0D);
bx_1335 = _t1346; }
{ V _t1347 = GetIdx(_t1345, 1D);
by_1336 = _t1347; }
{ V _t1348 = GetIdx(_t1345, 2D);
bz_1337 = _t1348; }
} }
{ V _t1349 = GetC(B3_1334, "r", ref _ic1131[809]);
{ V _t1350 = ListOf(_t1349);
{ V _t1351 = GetIdx(_t1350, 0D);
brx_1338 = _t1351; }
{ V _t1352 = GetIdx(_t1350, 1D);
bry_1339 = _t1352; }
{ V _t1353 = GetIdx(_t1350, 2D);
brz_1340 = _t1353; }
} }
t3_1341 = (ToNum((GetC(B3_1334, "tilt", ref _ic1131[810]) is var _t1354 && Truthy(_t1354) ? _t1354 : ((V)(0D)))) * D2R_11);
c3_1342 = FdLibm.Cos(t3_1341);
s3_1343 = FdLibm.Sin(t3_1341);
Call(set_1105, V.Undef, GetC(E_1048, "body", ref _ic1131[811]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + ((ToNum(bx_1335) - 50D) * cyb_1066)) + (ToNum(bz_1337) * syb_1067)))), by_1336, Arr(Arr(((V)((ToNum(brx_1338) * cyb_1066))), ((V)(0D))), Arr(((V)(((ToNum(bry_1339) * s3_1343) * syb_1067))), ((V)((ToNum(bry_1339) * c3_1342)))), Arr(((V)(((ToNum(brz_1340) * c3_1342) * syb_1067))), ((V)(((-ToNum(brz_1340)) * s3_1343)))))), glob_1083));
} else {
if (Truthy(GetC(I_1043, "furB", ref _ic1131[812]))) {
Call(set_1105, V.Undef, GetC(E_1048, "body", ref _ic1131[813]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(furPts_31, V.Undef, GetC(I_1043, "furB", ref _ic1131[814]), ((V)(yb_1060))), "map", ref _mc1364[127], Fn((V _arrowThis1362, int _argc1355, V p_1361, V _a1358, V _a1359, V _a1360, V[] _rest1356) => {
Tup q_1363 = default;
q_1363 = CallT(glob_1083, V.Undef, GetI(p_1361, 0), GetI(p_1361, 1));
return ((V)(JsStrBuf.Begin().N(H423(ToNum(q_1363.Get(0)))).S(" ").N(H423(ToNum(q_1363.Get(1)))).End()));
return default;
}, 1, "", true)), "join", ref _mc1364[128], ((V)("L")))).S("Z").End())));
} else {
Call(set_1105, V.Undef, GetC(E_1048, "body", ref _ic1131[815]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1047, "body", ref _ic1131[816]), glob_1083));
}
}
if (Truthy(GetC(E_1048, "lumps", ref _ic1131[817]))) {
double dB_1365 = 0;
dB_1365 = (ToNum((Truthy(GetC(D_1046, "body3", ref _ic1131[820])) ? GetI(GetC(GetC(D_1046, "body3", ref _ic1131[818]), "c", ref _ic1131[819]), 2) : ((V)(0D)))) * cyb_1066);
InvokeC(GetC(D_1046, "lumps", ref _ic1131[830]), "forEach", ref _mc1364[130], Fn((V _arrowThis1374, int _argc1366, V L_1372, V i_1373, V _a1370, V _a1371, V[] _rest1367) => {
MC[] _mc1394 = _mc;
IC[] _ic1384 = _ic;
V lx_1375 = default;
V ly_1376 = default;
V lz_1377 = default;
V lrx_1378 = default;
V lry_1379 = default;
V lrz_1380 = default;
V el_1381 = default;
V fr_1382 = default;
{ V _t1383 = GetC(L_1372, "c", ref _ic1384[821]);
{ V _t1385 = ListOf(_t1383);
{ V _t1386 = GetIdx(_t1385, 0D);
lx_1375 = _t1386; }
{ V _t1387 = GetIdx(_t1385, 1D);
ly_1376 = _t1387; }
{ V _t1388 = GetIdx(_t1385, 2D);
lz_1377 = _t1388; }
} }
{ V _t1389 = GetC(L_1372, "r", ref _ic1384[822]);
{ V _t1390 = ListOf(_t1389);
{ V _t1391 = GetIdx(_t1390, 0D);
lrx_1378 = _t1391; }
{ V _t1392 = GetIdx(_t1390, 1D);
lry_1379 = _t1392; }
{ V _t1393 = GetIdx(_t1390, 2D);
lrz_1380 = _t1393; }
} }
el_1381 = GetK(GetC(E_1048, "lumps", ref _ic1384[823]), i_1373);
fr_1382 = (((((-(ToNum(lx_1375) - 50D)) * syb_1067) + (ToNum(lz_1377) * cyb_1066)) > dB_1365) ? V.True : V.False);
Call(set_1105, V.Undef, el_1381, ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + ((ToNum(lx_1375) - 50D) * cyb_1066)) + (ToNum(lz_1377) * syb_1067)))), ly_1376, Arr(Arr(((V)((ToNum(lrx_1378) * cyb_1066))), ((V)(0D))), Arr(((V)(0D)), lry_1379), Arr(((V)((ToNum(lrz_1380) * syb_1067))), ((V)(0D))))), glob_1083));
if (!SEq(fr_1382, GetC(el_1381, "__fr", ref _ic1384[824]))) {
SetC(el_1381, "__fr", fr_1382, ref _ic1384[825]);
InvokeC(GetC(el_1381, "parentNode", ref _ic1384[829]), "insertBefore", ref _mc1394[129], el_1381, (Truthy(fr_1382) ? GetC(GetC(E_1048, "body", ref _ic1384[826]), "nextSibling", ref _ic1384[827]) : GetC(E_1048, "body", ref _ic1384[828])));
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(E_1048, "neck3", ref _ic1131[831]))) {
V N3_1395 = default;
V nx_1396 = default;
V ny_1397 = default;
V nz_1398 = default;
V nrx_1399 = default;
V nry_1400 = default;
V nrz_1401 = default;
N3_1395 = GetC(D_1046, "neck3", ref _ic1131[832]);
{ V _t1402 = GetC(N3_1395, "c", ref _ic1131[833]);
{ V _t1403 = ListOf(_t1402);
{ V _t1404 = GetIdx(_t1403, 0D);
nx_1396 = _t1404; }
{ V _t1405 = GetIdx(_t1403, 1D);
ny_1397 = _t1405; }
{ V _t1406 = GetIdx(_t1403, 2D);
nz_1398 = _t1406; }
} }
{ V _t1407 = GetC(N3_1395, "r", ref _ic1131[834]);
{ V _t1408 = ListOf(_t1407);
{ V _t1409 = GetIdx(_t1408, 0D);
nrx_1399 = _t1409; }
{ V _t1410 = GetIdx(_t1408, 1D);
nry_1400 = _t1410; }
{ V _t1411 = GetIdx(_t1408, 2D);
nrz_1401 = _t1411; }
} }
Call(set_1105, V.Undef, GetC(E_1048, "neck3", ref _ic1131[835]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + ((ToNum(nx_1396) - 50D) * cyb_1066)) + (ToNum(nz_1398) * syb_1067)))), ny_1397, Arr(Arr(((V)((ToNum(nrx_1399) * cyb_1066))), ((V)(0D))), Arr(((V)(0D)), nry_1400), Arr(((V)((ToNum(nrz_1401) * syb_1067))), ((V)(0D))))), glob_1083));
}
pf_1106 = H419(ToNum(GetC(P_1044, "puff", ref _ic1131[836])), (-0.5), 1.2);
hF_1107 = (NumTruthy(pf_1106) ? FnTup((V _arrowThis1420, int _argc1412, V x_1418, V y_1419, V _a1416, V _a1417, V[] _rest1413) => {
double dy_1421 = 0;
double g_1422 = 0;
dy_1421 = (ToNum(y_1419) - 58D);
g_1422 = FdLibm.Exp((((-dy_1421) * dy_1421) / 80D));
return CallT(headT_1089, V.Undef, Add(x_1418, ((V)((((((LtN(x_1418, 50D) ? (-1D) : 1D) * pf_1106) * 3.2) * g_1422) * H419((System.Math.Abs((ToNum(x_1418) - 50D)) / 20D), 0D, 1D))))), y_1419);
return default;
}, 2, "", true) : headT_1089);
skD_1108 = (Truthy(GetC(I_1043, "furH", ref _ic1131[839])) ? ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(furPts_31, V.Undef, GetC(I_1043, "furH", ref _ic1131[837]), ((V)(yh_1061))), "map", ref _mc1364[131], Fn((V _arrowThis1430, int _argc1423, V p_1429, V _a1426, V _a1427, V _a1428, V[] _rest1424) => {
Tup q_1431 = default;
q_1431 = CallT(hF_1107, V.Undef, GetI(p_1429, 0), GetI(p_1429, 1));
return ((V)(JsStrBuf.Begin().N(H423(ToNum(q_1431.Get(0)))).S(" ").N(H423(ToNum(q_1431.Get(1)))).End()));
return default;
}, 1, "", true)), "join", ref _mc1364[132], ((V)("L")))).S("Z").End())) : Call(toD_32, V.Undef, GetC(R_1047, "skull", ref _ic1131[838]), hF_1107));
Call(set_1105, V.Undef, GetC(E_1048, "skull", ref _ic1131[840]), ((V)("d")), skD_1108);
Call(set_1105, V.Undef, GetC(E_1048, "clip", ref _ic1131[841]), ((V)("d")), skD_1108);
rd_1109 = H419(ToNum(GetC(P_1044, "red", ref _ic1131[842])), 0D, 1D);
gr_1110 = H419(ToNum(GetC(P_1044, "green", ref _ic1131[843])), 0D, 1D);
Call(set_1105, V.Undef, GetC(E_1048, "tintR", ref _ic1131[844]), ((V)("d")), skD_1108);
Call(set_1105, V.Undef, GetC(E_1048, "tintR", ref _ic1131[845]), ((V)("opacity")), ((V)(H423((rd_1109 * 0.34)))));
Call(set_1105, V.Undef, GetC(E_1048, "tintG", ref _ic1131[846]), ((V)("d")), skD_1108);
Call(set_1105, V.Undef, GetC(E_1048, "tintG", ref _ic1131[847]), ((V)("opacity")), ((V)(H423((gr_1110 * 0.26)))));
if ((gr_1110 > 0.01)) {
Call(set_1105, V.Undef, GetC(E_1048, "bodyG", ref _ic1131[848]), ((V)("d")), InvokeC(GetC(E_1048, "body", ref _ic1131[849]), "getAttribute", ref _mc1364[133], ((V)("d"))));
}
Call(set_1105, V.Undef, GetC(E_1048, "bodyG", ref _ic1131[850]), ((V)("opacity")), ((V)(H423((gr_1110 * 0.26)))));
keys_1111 = Lit(ref _sh[18], _ln[18], ((V)(0D)), ((V)(1D)), ((V)(1.5)), (!GetC(I_1043, "propZ", ref _ic1131[852]).IsNullish ? GetC(I_1043, "propZ", ref _ic1131[851]) : ((V)(5D))));
SetC(I_1043, "W", NewObj(0).V, ref _ic1131[853]);
LSK_1112 = (!GetC(D_1046, "sideK", ref _ic1131[855]).IsNullish ? GetC(D_1046, "sideK", ref _ic1131[854]) : ((V)(0.3)));
InvokeC(GetC(R_1047, "feet", ref _ic1131[909]), "forEach", ref _mc1364[136], Fn((V _arrowThis1440, int _argc1432, V f_1438, V i_1439, V _a1436, V _a1437, V[] _rest1433) => {
MC[] _mc1497 = _mc;
IC[] _ic1450 = _ic;
double st_1441 = 0;
double cy_1442 = 0;
V z_1443 = default;
double X_1444 = 0;
double fsd_1445 = 0;
V FS0_1446 = default;
Tup FS_1447 = default;
V fd_1448 = default;
V zp_1449 = default;
st_1441 = H419(ToNum((((V)(ToNum(GetC(P_1044, "sit", ref _ic1450[856])))) is var _t1451 && Truthy(_t1451) ? _t1451 : ((V)(0D)))), 0D, 1D);
cy_1442 = ((ToNum(GetC(f_1438, "y", ref _ic1450[857])) - ToNum((Truthy(i_1439) ? GetC(P_1044, "footR", ref _ic1450[858]) : GetC(P_1044, "footL", ref _ic1450[859])))) + (st_1441 * 4.6));
z_1443 = Add((!GetC(D_1046, "footZ", ref _ic1450[861]).IsNullish ? GetC(D_1046, "footZ", ref _ic1450[860]) : ((V)(8D))), ((V)((st_1441 * 7D))));
X_1444 = ((50D + (((ToNum(GetC(f_1438, "x", ref _ic1450[862])) - 50D) * (1D + (st_1441 * 0.3))) * cyb_1066)) + ((ToNum(z_1443) - (ToNum((!GetC(D_1046, "footZ", ref _ic1450[864]).IsNullish ? GetC(D_1046, "footZ", ref _ic1450[863]) : ((V)(8D)))) * (1D - ToNum(LSK_1112)))) * syb_1067));
fsd_1445 = (LtN(GetC(f_1438, "x", ref _ic1450[865]), 50D) ? 1D : (-1D));
if (Truthy(GetC(D_1046, "web", ref _ic1450[866]))) {
V W_1452 = default;
V kk_1453 = default;
double ao_1454 = 0;
double co_1455 = 0;
double so_1456 = 0;
double bx0_1457 = 0;
double d0_1458 = 0;
V mp_1459 = default;
V fd_1460 = default;
W_1452 = GetC(D_1046, "web", ref _ic1450[867]);
kk_1453 = (GetC(W_1452, "k", ref _ic1450[868]) is var _t1461 && Truthy(_t1461) ? _t1461 : ((V)(0.32)));
ao_1454 = ((ToNum((GetC(W_1452, "out", ref _ic1450[869]) is var _t1462 && Truthy(_t1462) ? _t1462 : ((V)(0D)))) * D2R_11) * (LtN(GetC(f_1438, "x", ref _ic1450[870]), 50D) ? (-1D) : 1D));
co_1455 = FdLibm.Cos(ao_1454);
so_1456 = FdLibm.Sin(ao_1454);
bx0_1457 = (50D + ((ToNum(GetC(f_1438, "x", ref _ic1450[871])) - 50D) * (1D + (st_1441 * 0.3))));
d0_1458 = (((-(bx0_1457 - 50D)) * syb_1067) + (ToNum(z_1443) * cyb_1066));
mp_1459 = FnTup((V _arrowThis1471, int _argc1463, V u_1469, V v_1470, V _a1467, V _a1468, V[] _rest1464) => {
double wx_1472 = 0;
double wz_1473 = 0;
wx_1472 = ((bx0_1457 + (ToNum(u_1469) * co_1455)) + (ToNum(v_1470) * so_1456));
wz_1473 = ((ToNum(z_1443) - (ToNum(u_1469) * so_1456)) + (ToNum(v_1470) * co_1455));
return CallT(glob_1083, V.Undef, ((V)(((50D + ((wx_1472 - 50D) * cyb_1066)) + (wz_1473 * syb_1067)))), ((V)((cy_1442 + (ToNum(kk_1453) * ((((-(wx_1472 - 50D)) * syb_1067) + (wz_1473 * cyb_1066)) - d0_1458))))));
return default;
}, 2, "", true);
fd_1460 = Call(toD_32, V.Undef, GetC(R_1047, "web", ref _ic1450[872]), mp_1459);
Call(set_1105, V.Undef, GetC(GetK(GetC(E_1048, "feet", ref _ic1450[873]), i_1439), "f", ref _ic1450[874]), ((V)("d")), fd_1460);
Call(set_1105, V.Undef, GetC(GetK(GetC(E_1048, "feet", ref _ic1450[875]), i_1439), "clip", ref _ic1450[876]), ((V)("d")), fd_1460);
Call(set_1105, V.Undef, GetC(GetK(GetC(E_1048, "feet", ref _ic1450[877]), i_1439), "p", ref _ic1450[878]), ((V)("d")), (Truthy(GetC(R_1047, "webT", ref _ic1450[880])) ? Call(toD_32, V.Undef, GetC(R_1047, "webT", ref _ic1450[879]), mp_1459) : ((V)(""))));
if (Truthy(GetC(GetK(GetC(E_1048, "feet", ref _ic1450[881]), i_1439), "leg", ref _ic1450[882]))) {
V L_1474 = default;
Tup h0_1475 = default;
Tup top_1476 = default;
L_1474 = GetC(W_1452, "leg", ref _ic1450[883]);
h0_1475 = CallT(mp_1459, V.Undef, ((V)(0D)), ((V)(0.6)));
top_1476 = CallT(glob_1083, V.Undef, ((V)(X_1444)), ((V)(Min((cy_1442 - 1D), ToNum(Add(GetC(L_1474, "top", ref _ic1450[884]), ((V)(((cy_1442 - ToNum(GetC(f_1438, "y", ref _ic1450[885]))) * 0.4)))))))));
Call(set_1105, V.Undef, GetC(GetK(GetC(E_1048, "feet", ref _ic1450[886]), i_1439), "leg", ref _ic1450[887]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H423(ToNum(h0_1475.Get(0)))).S(" ").N(H423(ToNum(h0_1475.Get(1)))).S(" L").N(H423(ToNum(top_1476.Get(0)))).S(" ").N(H423(ToNum(top_1476.Get(1)))).End())));
Call(set_1105, V.Undef, GetC(GetK(GetC(E_1048, "feet", ref _ic1450[888]), i_1439), "leg", ref _ic1450[889]), ((V)("stroke-width")), ((V)(H423((ToNum((GetC(L_1474, "w", ref _ic1450[890]) is var _t1477 && Truthy(_t1477) ? _t1477 : ((V)(3D)))) * System.Math.Sqrt(sy_1078))))));
}
SetK(keys_1111, ((V)((Truthy(i_1439) ? "footR" : "footL"))), Add(((V)(d0_1458)), (!GetC(D_1046, "footK", ref _ic1450[892]).IsNullish ? GetC(D_1046, "footK", ref _ic1450[891]) : ((V)((-10D))))));
SetK(GetC(I_1043, "W", ref _ic1450[893]), ((V)((Truthy(i_1439) ? "footR" : "footL"))), Call(glob_1083, V.Undef, ((V)(X_1444)), ((V)(cy_1442))));
return default;
}
FS0_1446 = (GetC(D_1046, "footS", ref _ic1450[894]) is var _t1478 && Truthy(_t1478) ? _t1478 : Arr(((V)(9D)), ((V)(5.5)), ((V)(8D))));
FS_1447 = new Tup(((V)((ToNum(GetI(FS0_1446, 0)) * (1D + (st_1441 * 0.06))))), ((V)((ToNum(GetI(FS0_1446, 1)) * (1D + (st_1441 * 0.75))))), GetI(FS0_1446, 2));
fd_1448 = Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(X_1444)), ((V)(cy_1442)), Arr(Arr(((V)((ToNum(FS_1447.Get(0)) * cyb_1066))), ((V)(0D))), Arr(((V)(((((fsd_1445 * st_1441) * ToNum(FS_1447.Get(1))) * 0.28) * cyb_1066))), FS_1447.Get(1)), Arr(((V)((ToNum(FS_1447.Get(2)) * syb_1067))), ((V)(0D))))), glob_1083);
Call(set_1105, V.Undef, GetC(GetK(GetC(E_1048, "feet", ref _ic1450[895]), i_1439), "f", ref _ic1450[896]), ((V)("d")), fd_1448);
Call(set_1105, V.Undef, GetC(GetK(GetC(E_1048, "feet", ref _ic1450[897]), i_1439), "clip", ref _ic1450[898]), ((V)("d")), fd_1448);
zp_1449 = Add(z_1443, ((V)(7.5)));
Call(set_1105, V.Undef, GetC(GetK(GetC(E_1048, "feet", ref _ic1450[899]), i_1439), "p", ref _ic1450[900]), ((V)("d")), InvokeC(InvokeC((GetC(D_1046, "pads", ref _ic1450[902]) is var _t1496 && Truthy(_t1496) ? _t1496 : Arr(Arr(((V)(0D)), ((V)(1D)), ((V)(5D)), ((V)(2.8))))), "map", ref _mc1497[134], Fn((V _arrowThis1494, int _argc1479, V _a1481, V _a1482, V _a1483, V _a1484, V[] _rest1480) => {
IC[] _ic1495 = _ic;
V dx_1487 = default;
V dy_1489 = default;
V rx_1491 = default;
V ry_1493 = default;
{ V _t1485 = ListOf(_a1481);
{ V _t1486 = GetIdx(_t1485, 0D);
dx_1487 = _t1486; }
{ V _t1488 = GetIdx(_t1485, 1D);
dy_1489 = _t1488; }
{ V _t1490 = GetIdx(_t1485, 2D);
rx_1491 = _t1490; }
{ V _t1492 = GetIdx(_t1485, 3D);
ry_1493 = _t1492; }
}
return Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + (((ToNum(Add(((V)(((ToNum(GetC(f_1438, "x", ref _ic1495[901])) * (1D + (st_1441 * 0.3))) - (st_1441 * 15D)))), dx_1487)) - (((fsd_1445 * st_1441) * ToNum(dy_1489)) * 0.28)) - 50D) * cyb_1066)) + (ToNum(zp_1449) * syb_1067)))), ((V)(((cy_1442 + (ToNum(dy_1489) * (1D + (st_1441 * 0.75)))) - (st_1441 * 0.8)))), Arr(Arr(((V)((ToNum(rx_1491) * cyb_1066))), ((V)(0D))), Arr(((V)(0D)), ((V)((ToNum(ry_1493) * (1D + (st_1441 * 0.6)))))))), glob_1083);
}, 1, "", true)), "join", ref _mc1497[135], ((V)(" "))));
Call(set_1105, V.Undef, GetC(GetK(GetC(E_1048, "feet", ref _ic1450[903]), i_1439), "p", ref _ic1450[904]), ((V)("opacity")), ((V)(H423((0.9 * H417((cyb_1066 * 3D)))))));
SetK(keys_1111, ((V)((Truthy(i_1439) ? "footR" : "footL"))), Add(((V)((((-(ToNum(GetC(f_1438, "x", ref _ic1450[905])) - 50D)) * syb_1067) + (ToNum(z_1443) * cyb_1066)))), (!GetC(D_1046, "footK", ref _ic1450[907]).IsNullish ? GetC(D_1046, "footK", ref _ic1450[906]) : ((V)((-10D))))));
SetK(GetC(I_1043, "W", ref _ic1450[908]), ((V)((Truthy(i_1439) ? "footR" : "footL"))), Call(glob_1083, V.Undef, ((V)(X_1444)), ((V)(cy_1442))));
return default;
}, 2, "", true));
if (Truthy(GetC(E_1048, "crest", ref _ic1131[910]))) {
InvokeC(GetC(D_1046, "crest", ref _ic1131[919]), "forEach", ref _mc1364[137], Fn((V _arrowThis1506, int _argc1498, V C_1504, V i_1505, V _a1502, V _a1503, V[] _rest1499) => {
IC[] _ic1515 = _ic;
double a_1507 = 0;
double ca_1508 = 0;
double sa_1509 = 0;
V u0_1510 = default;
V v0_1511 = default;
double tu_1512 = 0;
double st_1513 = 0;
double ct_1514 = 0;
a_1507 = (((ToNum(Add((GetC(P_1044, "earL", ref _ic1515[911]) is var _t1516 && Truthy(_t1516) ? _t1516 : ((V)(0D))), (GetC(P_1044, "earR", ref _ic1515[912]) is var _t1517 && Truthy(_t1517) ? _t1517 : ((V)(0D))))) / 2D) * ToNum((!GetC(C_1504, "k", ref _ic1515[914]).IsNullish ? GetC(C_1504, "k", ref _ic1515[913]) : ((V)(1D))))) * D2R_11);
ca_1508 = FdLibm.Cos(a_1507);
sa_1509 = FdLibm.Sin(a_1507);
{ V _t1518 = GetC(C_1504, "root", ref _ic1515[915]);
{ V _t1519 = ListOf(_t1518);
{ V _t1520 = GetIdx(_t1519, 0D);
u0_1510 = _t1520; }
{ V _t1521 = GetIdx(_t1519, 1D);
v0_1511 = _t1521; }
} }
tu_1512 = (ToNum((GetC(C_1504, "turn", ref _ic1515[916]) is var _t1522 && Truthy(_t1522) ? _t1522 : ((V)(0D)))) * D2R_11);
st_1513 = FdLibm.Sin(tu_1512);
ct_1514 = FdLibm.Cos(tu_1512);
Call(set_1105, V.Undef, GetK(GetC(E_1048, "crest", ref _ic1515[917]), i_1505), ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1047, "crest", ref _ic1515[918]), i_1505), FnTup((V _arrowThis1531, int _argc1523, V u_1529, V v_1530, V _a1527, V _a1528, V[] _rest1524) => {
double du_1532 = 0;
double dv_1533 = 0;
double U_1534 = 0;
V V_1535 = default;
du_1532 = (ToNum(u_1529) - ToNum(u0_1510));
dv_1533 = (ToNum(v_1530) - ToNum(v0_1511));
U_1534 = (ToNum(Add(u0_1510, ((V)((du_1532 * ca_1508))))) - (dv_1533 * sa_1509));
V_1535 = Add(Add(v0_1511, ((V)((du_1532 * sa_1509)))), ((V)((dv_1533 * ca_1508))));
return CallT(sph_1091, V.Undef, Add(HX_1051, ((V)((U_1534 * st_1513)))), V_1535, ((V)(((-U_1534) * ct_1514))));
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
}
InvokeC(GetC(R_1047, "ears", ref _ic1131[1016]), "forEach", ref _mc1364[143], Fn((V _arrowThis1544, int _argc1536, V e_1542, V i_1543, V _a1540, V _a1541, V[] _rest1537) => {
MC[] _mc1619 = _mc;
IC[] _ic1558 = _ic;
double a_1545 = 0;
V px_1546 = default;
V py_1547 = default;
V S_1548 = default;
V pts_1549 = default;
V EP_1550 = default;
double lim_1551 = 0;
V zm_1552 = default;
V bend_1553 = default;
V ed_1554 = default;
V hdAt_1555 = default;
V tq_1556 = default;
Tup tb_1557 = default;
a_1545 = (ToNum((Truthy(GetC(e_1542, "flop", ref _ic1558[926])) ? ((V)((ToNum((LtN(GetC(e_1542, "side", ref _ic1558[922]), 0D) ? GetC(P_1044, "earL", ref _ic1558[920]) : ((V)((-ToNum(GetC(P_1044, "earR", ref _ic1558[921]))))))) * 0.9))) : (LtN(GetC(e_1542, "side", ref _ic1558[925]), 0D) ? ((V)((-ToNum(GetC(P_1044, "earL", ref _ic1558[923]))))) : GetC(P_1044, "earR", ref _ic1558[924])))) * D2R_11);
{ V _t1559 = GetC(e_1542, "pivot", ref _ic1558[927]);
{ V _t1560 = ListOf(_t1559);
{ V _t1561 = GetIdx(_t1560, 0D);
px_1546 = _t1561; }
{ V _t1562 = GetIdx(_t1560, 1D);
py_1547 = _t1562; }
} }
S_1548 = GetC(e_1542, "S", ref _ic1558[928]);
pts_1549 = (Truthy(GetC(e_1542, "__pt", ref _ic1558[933])) ? Seq(SetC(GetC(e_1542, "__pt", ref _ic1558[929]), "length", ((V)(0D)), ref _ic1558[930]), GetC(e_1542, "__pt", ref _ic1558[931])) : SetC(e_1542, "__pt", Arr(), ref _ic1558[932]));
EP_1550 = (GetC(e_1542, "__pp", ref _ic1558[934]) is var _t1563 && Truthy(_t1563) ? _t1563 : SetC(e_1542, "__pp", Arr(), ref _ic1558[935]));
lim_1551 = ((ToNum(SR_1054) * ToNum(SR_1054)) * 0.81);
if (Truthy(GetC(e_1542, "lobe", ref _ic1558[936]))) {
V lx_1564 = default;
V ly_1565 = default;
V la_1566 = default;
V lb_1567 = default;
V lc_1568 = default;
V lz_1569 = default;
V lr_1570 = default;
double ca_1571 = 0;
double sa_1572 = 0;
double vx_1573 = 0;
double vy_1574 = 0;
double cx_1575 = 0;
V cy_1576 = default;
double rr_1577 = 0;
double cr_1578 = 0;
double sr_1579 = 0;
V pv_1580 = default;
Tup C_1581 = default;
V ld_1582 = default;
double bk_1583 = 0;
V msh_1584 = default;
{ V _t1585 = GetC(e_1542, "lobe", ref _ic1558[937]);
{ V _t1586 = ListOf(_t1585);
{ V _t1587 = GetIdx(_t1586, 0D);
lx_1564 = _t1587; }
{ V _t1588 = GetIdx(_t1586, 1D);
ly_1565 = _t1588; }
{ V _t1589 = GetIdx(_t1586, 2D);
la_1566 = _t1589; }
{ V _t1590 = GetIdx(_t1586, 3D);
lb_1567 = _t1590; }
{ V _t1591 = GetIdx(_t1586, 4D);
lc_1568 = _t1591; }
{ V _t1592 = GetIdx(_t1586, 5D);
lz_1569 = _t1592; }
{ V _t1593 = GetIdx(_t1586, 6D);
lr_1570 = _t1593; }
} }
ca_1571 = FdLibm.Cos(a_1545);
sa_1572 = FdLibm.Sin(a_1545);
vx_1573 = (ToNum(lx_1564) - ToNum(px_1546));
vy_1574 = (ToNum(ly_1565) - ToNum(py_1547));
cx_1575 = (ToNum(Add(px_1546, ((V)((vx_1573 * ca_1571))))) - (vy_1574 * sa_1572));
cy_1576 = Add(Add(py_1547, ((V)((vx_1573 * sa_1572)))), ((V)((vy_1574 * ca_1571))));
rr_1577 = ((ToNum((lr_1570 is var _t1594 && Truthy(_t1594) ? _t1594 : ((V)(0D)))) * D2R_11) + a_1545);
cr_1578 = FdLibm.Cos(rr_1577);
sr_1579 = FdLibm.Sin(rr_1577);
pv_1580 = FnTup((V _arrowThis1604, int _argc1595, V x_1601, V y_1602, V z_1603, V _a1600, V[] _rest1596) => {
double z1_1605 = 0;
z1_1605 = (((-ToNum(x_1601)) * syh_1069) + (ToNum(z_1603) * cyh_1068));
return new Tup(((V)(((ToNum(x_1601) * cyh_1068) + (ToNum(z_1603) * syh_1069)))), ((V)(((ToNum(y_1602) * cp_1070) - ((z1_1605 * sp_1071) * KY_1057)))));
return default;
}, 3, "", true);
C_1581 = CallT(pv_1580, V.Undef, ((V)((cx_1575 - ToNum(HX_1051)))), ((V)((ToNum(cy_1576) - ToNum(HY_1052)))), (lz_1569 is var _t1606 && Truthy(_t1606) ? _t1606 : ((V)(0D))));
ld_1582 = Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_1051, C_1581.Get(0)), Add(HY_1052, C_1581.Get(1)), Arr(Call(pv_1580, V.Undef, ((V)((ToNum(la_1566) * cr_1578))), ((V)((ToNum(la_1566) * sr_1579))), ((V)(0D))), Call(pv_1580, V.Undef, ((V)(((-ToNum(lb_1567)) * sr_1579))), ((V)((ToNum(lb_1567) * cr_1578))), ((V)(0D))), Call(pv_1580, V.Undef, ((V)(0D)), ((V)(0D)), lc_1568))), headT_1089);
Call(set_1105, V.Undef, GetC(GetK(GetC(E_1048, "ears", ref _ic1558[938]), i_1543), "o", ref _ic1558[939]), ((V)("d")), ld_1582);
Call(set_1105, V.Undef, GetC(GetK(GetC(E_1048, "ears", ref _ic1558[940]), i_1543), "clip", ref _ic1558[941]), ((V)("d")), ld_1582);
Call(set_1105, V.Undef, GetC(GetK(GetC(E_1048, "ears", ref _ic1558[942]), i_1543), "n", ref _ic1558[943]), ((V)("opacity")), ((V)(0D)));
bk_1583 = (1D - H417(((((-ToNum(GetC(e_1542, "side", ref _ic1558[944]))) * syh_1069) - 0.2) / 0.35)));
msh_1584 = ((V)(JsStrBuf.Begin().S("translate(").N(H423((((((-ToNum(GetC(e_1542, "side", ref _ic1558[945]))) * ((cyh_1068 < 0D) ? (-1D) : 1D)) * (1D - bk_1583)) * 2D) * ToNum(Add(la_1566, lb_1567))))).S(" 0)").End()));
InvokeC((GetC(GetK(GetC(E_1048, "ears", ref _ic1558[947]), i_1543), "mk", ref _ic1558[948]) is var _t1618 && Truthy(_t1618) ? _t1618 : Arr()), "forEach", ref _mc1619[139], Fn((V _arrowThis1615, int _argc1607, V m_1613, V j_1614, V _a1611, V _a1612, V[] _rest1608) => {
MC[] _mc1617 = _mc;
IC[] _ic1616 = _ic;
Call(set_1105, V.Undef, m_1613, ((V)("d")), (Truthy(j_1614) ? InvokeC(GetC(E_1048, "body", ref _ic1616[946]), "getAttribute", ref _mc1617[138], ((V)("d"))) : skD_1108));
Call(set_1105, V.Undef, m_1613, ((V)("transform")), msh_1584);
return default;
}, 2, "", true));
SetK(keys_1111, ((V)((Truthy(i_1543) ? "earR" : "earL"))), ((V)(2.5)));
SetK(GetC(I_1043, "W", ref _ic1558[949]), ((V)((Truthy(i_1543) ? "earR" : "earL"))), Call(headT_1089, V.Undef, Add(HX_1051, C_1581.Get(0)), Add(Add(HY_1052, C_1581.Get(1)), ((V)((ToNum(lb_1567) * 0.8))))));
return default;
}
zm_1552 = Fn((V _arrowThis1628, int _argc1620, V x_1626, V y_1627, V _a1624, V _a1625, V[] _rest1621) => {
IC[] _ic1632 = _ic;
double dx_1629 = 0;
double dy_1630 = 0;
double q_1631 = 0;
dx_1629 = (ToNum(x_1626) - ToNum(HX_1051));
dy_1630 = (ToNum(y_1627) - ToNum(HY_1052));
q_1631 = ((1D - ((dx_1629 / ToNum(SR_1054)) * (dx_1629 / ToNum(SR_1054)))) - ((dy_1630 / ToNum(SRY_1056)) * (dy_1630 / ToNum(SRY_1056))));
return ((V)((Truthy(GetC(e_1542, "flop", ref _ic1632[950])) ? ((q_1631 > 0D) ? ((0.12 * ToNum(SR_1054)) * System.Math.Sqrt(q_1631)) : 1D) : ((q_1631 > 0D) ? (((-0.35) * ToNum(SR_1054)) * System.Math.Sqrt(q_1631)) : 0D))));
return default;
}, 2, "", true);
bend_1553 = FnTup((V _arrowThis1642, int _argc1633, V x_1639, V y_1640, V w_1641, V _a1638, V[] _rest1634) => {
double vx_1643 = 0;
double vy_1644 = 0;
double c_1645 = 0;
double s_1646 = 0;
vx_1643 = (ToNum(x_1639) - ToNum(px_1546));
vy_1644 = (ToNum(y_1640) - ToNum(py_1547));
c_1645 = FdLibm.Cos((a_1545 * ToNum(w_1641)));
s_1646 = FdLibm.Sin((a_1545 * ToNum(w_1641)));
return new Tup(((V)((ToNum(Add(px_1546, ((V)((vx_1643 * c_1645))))) - (vy_1644 * s_1646)))), Add(Add(py_1547, ((V)((vx_1643 * s_1646)))), ((V)((vy_1644 * c_1645)))));
return default;
}, 3, "", true);
{
foreach (V _k1647 in new JsIter(GetC(S_1548, "secs", ref _ic1558[951]))) {
V q_1648 = default;
q_1648 = _k1647;
double w_1649 = 0;
double c_1650 = 0;
double s_1651 = 0;
double nx_1652 = 0;
double ny_1653 = 0;
V cx_1654 = default;
V cy_1655 = default;
w_1649 = Pow(ToNum(GetC(q_1648, "s", ref _ic1558[952])), 1.3);
c_1650 = FdLibm.Cos((a_1545 * w_1649));
s_1651 = FdLibm.Sin((a_1545 * w_1649));
nx_1652 = ((ToNum(GetC(S_1548, "nx", ref _ic1558[953])) * c_1650) - (ToNum(GetC(S_1548, "ny", ref _ic1558[954])) * s_1651));
ny_1653 = ((ToNum(GetC(S_1548, "nx", ref _ic1558[955])) * s_1651) + (ToNum(GetC(S_1548, "ny", ref _ic1558[956])) * c_1650));
{ Tup _t1656 = CallT(bend_1553, V.Undef, GetC(q_1648, "cx", ref _ic1558[957]), GetC(q_1648, "cy", ref _ic1558[958]), ((V)(w_1649))).Listed();
cx_1654 = _t1656.Get(0);
cy_1655 = _t1656.Get(1);
}
{
double k_1657 = 0;
k_1657 = 0D;
while (true) {
if (!((k_1657 < 14D))) break;
double f_1659 = 0;
double cf_1660 = 0;
V X_1661 = default;
V Y_1662 = default;
double Z_1663 = 0;
double dx_1664 = 0;
double dy_1665 = 0;
f_1659 = ((k_1657 / 14D) * TAU_12);
cf_1660 = FdLibm.Cos(f_1659);
X_1661 = Add(cx_1654, ((V)(((nx_1652 * ToNum(GetC(q_1648, "hw", ref _ic1558[959]))) * cf_1660))));
Y_1662 = Add(cy_1655, ((V)(((ny_1653 * ToNum(GetC(q_1648, "hw", ref _ic1558[960]))) * cf_1660))));
if (!(Truthy(GetC(e_1542, "flop", ref _ic1558[961])))) {
double wr_1666 = 0;
wr_1666 = (1D - H417(((ToNum(GetC(q_1648, "s", ref _ic1558[962])) - 0.08) / 0.3)));
if ((wr_1666 > 0D)) {
double dx0_1667 = 0;
double dy0_1668 = 0;
double rr_1669 = 0;
dx0_1667 = (ToNum(X_1661) - ToNum(HX_1051));
dy0_1668 = (ToNum(Y_1662) - ToNum(HY_1052));
rr_1669 = Hypot((dx0_1667 / ToNum(SR_1054)), (dy0_1668 / ToNum(SRY_1056)));
if ((rr_1669 > 0.94)) {
double r1_1670 = 0;
r1_1670 = (0.94 + ((rr_1669 - 0.94) * (1D - wr_1666)));
X_1661 = Add(HX_1051, ((V)(((dx0_1667 * r1_1670) / rr_1669))));
Y_1662 = Add(HY_1052, ((V)(((dy0_1668 * r1_1670) / rr_1669))));
}
}
}
Z_1663 = ((ToNum(Call(zm_1552, V.Undef, X_1661, Y_1662)) - (ToNum(GetC(q_1648, "hd", ref _ic1558[963])) * 0.15)) + (ToNum(GetC(q_1648, "hd", ref _ic1558[964])) * FdLibm.Sin(f_1659)));
dx_1664 = (ToNum(X_1661) - ToNum(HX_1051));
dy_1665 = (ToNum(Y_1662) - ToNum(HY_1052));
if (Truthy((GetC(e_1542, "flop", ref _ic1558[965]) is var _t1671 && Truthy(_t1671) ? _t1671 : ((((((dx_1664 / ToNum(SR_1054)) * (dx_1664 / ToNum(SR_1054))) + ((dy_1665 / ToNum(SRY_1056)) * (dy_1665 / ToNum(SRY_1056)))) + ((Z_1663 / ToNum(SR_1054)) * (Z_1663 / ToNum(SR_1054)))) >= 0.81) ? V.True : V.False)))) {
V sx_1672 = default;
V sy_1673 = default;
V j_1674 = default;
V q_1675 = default;
{ Tup _t1676 = CallT(sph_1091, V.Undef, X_1661, Y_1662, ((V)(Z_1663))).Listed();
sx_1672 = _t1676.Get(0);
sy_1673 = _t1676.Get(1);
}
j_1674 = GetLen(pts_1549);
q_1675 = GetK(EP_1550, j_1674);
if (!(Truthy(q_1675))) {
SetK(EP_1550, j_1674, (q_1675 = Arr(((V)(0D)), ((V)(0D)))));
}
SetIdx(q_1675, 0D, sx_1672);
SetIdx(q_1675, 1D, sy_1673);
PushC(pts_1549, ref _mc1619[140], q_1675);
}
k_1657++;
}
}
}
}
ed_1554 = Call(closedD_36, V.Undef, Call(hull_35, V.Undef, pts_1549));
Call(set_1105, V.Undef, GetC(GetK(GetC(E_1048, "ears", ref _ic1558[966]), i_1543), "o", ref _ic1558[967]), ((V)("d")), ed_1554);
Call(set_1105, V.Undef, GetC(GetK(GetC(E_1048, "ears", ref _ic1558[968]), i_1543), "clip", ref _ic1558[969]), ((V)("d")), ed_1554);
hdAt_1555 = Fn((V _arrowThis1684, int _argc1677, V s_1683, V _a1680, V _a1681, V _a1682, V[] _rest1678) => {
IC[] _ic1690 = _ic;
V L_1685 = default;
double j_1686 = 0;
V A_1687 = default;
V B_1688 = default;
double u_1689 = 0;
L_1685 = GetC(S_1548, "secs", ref _ic1690[970]);
j_1686 = 0D;
while (((j_1686 < (ToNum(GetLen(L_1685)) - 2D)) && Lt(GetC(GetIdx(L_1685, (j_1686 + 1D)), "s", ref _ic1690[971]), s_1683))) {
j_1686++;
}
A_1687 = GetIdx(L_1685, j_1686);
B_1688 = (GetIdx(L_1685, (j_1686 + 1D)) is var _t1691 && Truthy(_t1691) ? _t1691 : A_1687);
u_1689 = (Gt(GetC(B_1688, "s", ref _ic1690[975]), GetC(A_1687, "s", ref _ic1690[976])) ? H419(((ToNum(s_1683) - ToNum(GetC(A_1687, "s", ref _ic1690[972]))) / (ToNum(GetC(B_1688, "s", ref _ic1690[973])) - ToNum(GetC(A_1687, "s", ref _ic1690[974])))), 0D, 1D) : 0D);
return Call(lerp_15, V.Undef, GetC(A_1687, "hd", ref _ic1690[979]), GetC(B_1688, "hd", ref _ic1690[980]), ((V)(u_1689)));
return default;
}, 1, "", true);
if (Truthy(GetC(e_1542, "n", ref _ic1558[981]))) {
Call(set_1105, V.Undef, GetC(GetK(GetC(E_1048, "ears", ref _ic1558[982]), i_1543), "n", ref _ic1558[983]), ((V)("d")), Call(toD_32, V.Undef, GetC(e_1542, "n", ref _ic1558[984]), FnTup((V _arrowThis1700, int _argc1692, V x_1698, V y_1699, V _a1696, V _a1697, V[] _rest1693) => {
IC[] _ic1705 = _ic;
double s_1701 = 0;
V hd_1702 = default;
V bx_1703 = default;
V by_1704 = default;
s_1701 = H419(((((ToNum(x_1698) - ToNum(px_1546)) * ToNum(GetC(e_1542, "ux", ref _ic1705[985]))) + ((ToNum(y_1699) - ToNum(py_1547)) * ToNum(GetC(e_1542, "uy", ref _ic1705[986])))) / ToNum(GetC(S_1548, "amax", ref _ic1705[987]))), 0D, 1D);
hd_1702 = Call(hdAt_1555, V.Undef, ((V)(s_1701)));
{ Tup _t1706 = CallT(bend_1553, V.Undef, x_1698, y_1699, ((V)(Pow(s_1701, 1.3)))).Listed();
bx_1703 = _t1706.Get(0);
by_1704 = _t1706.Get(1);
}
return CallT(sph_1091, V.Undef, bx_1703, by_1704, ((V)(((ToNum(Call(zm_1552, V.Undef, bx_1703, by_1704)) - (ToNum(hd_1702) * 0.15)) + (ToNum(hd_1702) * 0.85)))));
return default;
}, 2, "", true)));
}
Call(set_1105, V.Undef, GetC(GetK(GetC(E_1048, "ears", ref _ic1558[988]), i_1543), "n", ref _ic1558[989]), ((V)("opacity")), ((V)(H423((0.8 * H417(((cyh_1068 * cp_1070) * 3D)))))));
SetK(keys_1111, ((V)((Truthy(i_1543) ? "earR" : "earL"))), (Truthy(GetC(e_1542, "behind", ref _ic1558[991])) ? ((V)((-99D))) : Add(Call(sphZ_1092, V.Undef, px_1546, py_1547, Call(zm_1552, V.Undef, px_1546, py_1547)), ((V)((Truthy(GetC(e_1542, "flop", ref _ic1558[990])) ? 2.5 : 1D))))));
if (Truthy((((GetC(D_1046, "earSlide", ref _ic1558[992]) is var _t1707 && !Truthy(_t1707) ? _t1707 : GetC(GetK(GetC(E_1048, "ears", ref _ic1558[993]), i_1543), "mk", ref _ic1558[994])) is var _t1708 && !Truthy(_t1708) ? _t1708 : (!(Truthy(GetC(e_1542, "flop", ref _ic1558[995]))) ? V.True : V.False)) is var _t1709 && !Truthy(_t1709) ? _t1709 : (!(Truthy(GetC(e_1542, "behind", ref _ic1558[996]))) ? V.True : V.False)))) {
V dz_1710 = default;
double bk_1711 = 0;
Tup P0_1712 = default;
Tup HC_1713 = default;
double vx_1714 = 0;
double vy_1715 = 0;
V vl_1716 = default;
double dd_1717 = 0;
dz_1710 = Call(sphZ_1092, V.Undef, px_1546, py_1547, Call(zm_1552, V.Undef, px_1546, py_1547));
bk_1711 = (1D - H417((ToNum(Add(dz_1710, ((V)(2D)))) / 12D)));
P0_1712 = CallT(sph_1091, V.Undef, px_1546, py_1547, Call(zm_1552, V.Undef, px_1546, py_1547));
HC_1713 = CallT(headT_1089, V.Undef, HX_1051, HY_1052);
vx_1714 = (ToNum(HC_1713.Get(0)) - ToNum(P0_1712.Get(0)));
vy_1715 = (ToNum(HC_1713.Get(1)) - ToNum(P0_1712.Get(1)));
vl_1716 = (((V)(Hypot(vx_1714, vy_1715))) is var _t1718 && Truthy(_t1718) ? _t1718 : ((V)(1D)));
dd_1717 = (((1D - bk_1711) * 2.2) * ToNum(GetC(S_1548, "amax", ref _ic1558[997])));
InvokeC(GetC(GetK(GetC(E_1048, "ears", ref _ic1558[999]), i_1543), "mk", ref _ic1558[1000]), "forEach", ref _mc1619[142], Fn((V _arrowThis1727, int _argc1719, V m_1725, V j_1726, V _a1723, V _a1724, V[] _rest1720) => {
MC[] _mc1729 = _mc;
IC[] _ic1728 = _ic;
Call(set_1105, V.Undef, m_1725, ((V)("d")), (Truthy(j_1726) ? InvokeC(GetC(E_1048, "body", ref _ic1728[998]), "getAttribute", ref _mc1729[141], ((V)("d"))) : skD_1108));
Call(set_1105, V.Undef, m_1725, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(((vx_1714 / ToNum(vl_1716)) * dd_1717))).S(" ").N(H423(((vy_1715 / ToNum(vl_1716)) * dd_1717))).S(")").End())));
Call(set_1105, V.Undef, m_1725, ((V)("stroke-opacity")), ((V)(H423((1D - H417((dd_1717 / 2D)))))));
return default;
}, 2, "", true));
SetK(keys_1111, ((V)((Truthy(i_1543) ? "earR" : "earL"))), ((V)(2.5)));
}
if (Truthy((GetC(D_1046, "earK", ref _ic1558[1001]) is var _t1730 && !Truthy(_t1730) ? _t1730 : (!(Truthy(GetC(e_1542, "behind", ref _ic1558[1002]))) ? V.True : V.False)))) {
V k_1731 = default;
double hf_1732 = 0;
k_1731 = Add(GetK(keys_1111, ((V)((Truthy(i_1543) ? "earR" : "earL")))), GetC(D_1046, "earK", ref _ic1558[1003]));
hf_1732 = (cyh_1068 * cp_1070);
if (!GetC(D_1046, "earF", ref _ic1558[1004]).IsNullish) {
if (Truthy(GetC(I_1043, "eBk", ref _ic1558[1005]))) {
if (Gt(((V)(hf_1732)), Add(GetC(D_1046, "earF", ref _ic1558[1006]), ((V)(0.05))))) {
SetC(I_1043, "eBk", ((V)(0D)), ref _ic1558[1007]);
}
} else {
if ((hf_1732 < (ToNum(GetC(D_1046, "earF", ref _ic1558[1008])) - 0.05))) {
SetC(I_1043, "eBk", ((V)(1D)), ref _ic1558[1009]);
}
}
}
SetK(keys_1111, ((V)((Truthy(i_1543) ? "earR" : "earL"))), ((GtN(k_1731, 1.35) && !(Truthy(GetC(I_1043, "eBk", ref _ic1558[1010])))) ? k_1731 : ((V)((-40D)))));
}
tq_1556 = GetIdx(GetC(S_1548, "secs", ref _ic1558[1011]), (ToNum(GetLen(GetC(S_1548, "secs", ref _ic1558[1012]))) - 1D));
tb_1557 = CallT(bend_1553, V.Undef, GetC(tq_1556, "cx", ref _ic1558[1013]), GetC(tq_1556, "cy", ref _ic1558[1014]), ((V)(1D)));
SetK(GetC(I_1043, "W", ref _ic1558[1015]), ((V)((Truthy(i_1543) ? "earR" : "earL"))), Call(sph_1091, V.Undef, tb_1557.Get(0), tb_1557.Get(1), ((V)(0D))));
return default;
}, 2, "", true));
KIN_1113 = Fn((V _arrowThis1741, int _argc1733, V X_1739, V Y_1740, V _a1737, V _a1738, V[] _rest1734) => {
IC[] _ic1746 = _ic;
double e_1742 = 0;
V a_1743 = default;
double m_1744 = 0;
V d_1745 = default;
e_1742 = (1D - ToNum((GetC(I_1043, "noStr", ref _ic1746[1017]) is var _t1747 && Truthy(_t1747) ? _t1747 : ((V)(0D)))));
if ((e_1742 < 0.01)) {
return X_1739;
}
a_1743 = CallT(glob_1083, V.Undef, X_1739, Y_1740).Get(0);
m_1744 = 11D;
if ((GeN(a_1743, m_1744) && LeN(a_1743, (100D - m_1744)))) {
return X_1739;
}
d_1745 = (((V)((ToNum(CallT(glob_1083, V.Undef, Add(X_1739, ((V)(1D))), Y_1740).Get(0)) - ToNum(a_1743)))) is var _t1748 && Truthy(_t1748) ? _t1748 : ((V)(1D)));
return Add(X_1739, ((V)(((e_1742 * ((LtN(a_1743, m_1744) ? m_1744 : (100D - m_1744)) - ToNum(a_1743))) / ToNum(d_1745)))));
return default;
}, 2, "", true);
if (Truthy(GetC(D_1046, "wing", ref _ic1131[1018]))) {
InvokeC(GetC(R_1047, "arms", ref _ic1131[1045]), "forEach", ref _mc1364[144], Fn((V _arrowThis1757, int _argc1749, V a_1755, V i_1756, V _a1753, V _a1754, V[] _rest1750) => {
IC[] _ic1783 = _ic;
V WG_1758 = default;
V sd_1759 = default;
V Lf_1760 = default;
double av_1761 = 0;
double o_1762 = 0;
double co_1763 = 0;
double so_1764 = 0;
double om_1765 = 0;
double lm_1766 = 0;
double cw_1767 = 0;
double sw_1768 = 0;
double cl_1769 = 0;
double sl_1770 = 0;
V ro_1771 = default;
V ry0_1772 = default;
V rz0_1773 = default;
double xr_1774 = 0;
V rot_1775 = default;
V W3_1776 = default;
V P3_1777 = default;
Tup Nv_1778 = default;
double nd_1779 = 0;
Tup C_1780 = default;
double dC_1781 = 0;
V bz0_1782 = default;
WG_1758 = GetC(D_1046, "wing", ref _ic1783[1019]);
sd_1759 = GetC(a_1755, "side", ref _ic1783[1020]);
Lf_1760 = (LtN(sd_1759, 0D) ? V.True : V.False);
av_1761 = H419((ToNum((Truthy(Lf_1760) ? GetC(P_1044, "armL", ref _ic1783[1021]) : GetC(P_1044, "armR", ref _ic1783[1022]))) - (ToNum((Truthy(Lf_1760) ? GetC(P_1044, "hLy", ref _ic1783[1023]) : GetC(P_1044, "hRy", ref _ic1783[1024]))) * 2D)), (-40D), 170D);
o_1762 = (ToNum((GetC(WG_1758, "out", ref _ic1783[1025]) is var _t1784 && Truthy(_t1784) ? _t1784 : ((V)(0D)))) * D2R_11);
co_1763 = FdLibm.Cos(o_1762);
so_1764 = FdLibm.Sin(o_1762);
om_1765 = (ToNum(Add((GetC(WG_1758, "rest", ref _ic1783[1026]) is var _t1785 && Truthy(_t1785) ? _t1785 : ((V)(0D))), ((V)(((90D - ToNum((GetC(WG_1758, "rest", ref _ic1783[1027]) is var _t1786 && Truthy(_t1786) ? _t1786 : ((V)(0D))))) * H417((av_1761 / 60D))))))) * D2R_11);
lm_1766 = (((av_1761 > 30D) ? ((av_1761 - 30D) * 0.9) : ((av_1761 < 0D) ? (av_1761 * 0.4) : 0D)) * D2R_11);
cw_1767 = FdLibm.Cos(om_1765);
sw_1768 = FdLibm.Sin(om_1765);
cl_1769 = FdLibm.Cos(lm_1766);
sl_1770 = FdLibm.Sin(lm_1766);
{ V _t1787 = GetC(WG_1758, "root", ref _ic1783[1028]);
{ V _t1788 = ListOf(_t1787);
{ V _t1789 = GetIdx(_t1788, 0D);
ro_1771 = _t1789; }
{ V _t1790 = GetIdx(_t1788, 1D);
ry0_1772 = _t1790; }
{ V _t1791 = GetIdx(_t1788, 2D);
rz0_1773 = _t1791; }
} }
xr_1774 = ((50D + (ToNum(sd_1759) * ToNum(Add(ro_1771, (!GetC(D_1046, "armGap", ref _ic1783[1030]).IsNullish ? GetC(D_1046, "armGap", ref _ic1783[1029]) : ((V)((-1D)))))))) + (ToNum((Truthy(Lf_1760) ? GetC(P_1044, "hLx", ref _ic1783[1031]) : ((V)((-ToNum(GetC(P_1044, "hRx", ref _ic1783[1032]))))))) * 0.3));
rot_1775 = FnTup((V _arrowThis1801, int _argc1792, V x0_1798, V y0_1799, V z0_1800, V _a1797, V[] _rest1793) => {
double x1_1802 = 0;
double z1_1803 = 0;
x1_1802 = ((ToNum(x0_1798) * cw_1767) - ((ToNum(sd_1759) * ToNum(z0_1800)) * sw_1768));
z1_1803 = (((ToNum(sd_1759) * ToNum(x0_1798)) * sw_1768) + (ToNum(z0_1800) * cw_1767));
return new Tup(((V)(((x1_1802 * cl_1769) + ((ToNum(sd_1759) * ToNum(y0_1799)) * sl_1770)))), ((V)(((((-ToNum(sd_1759)) * x1_1802) * sl_1770) + (ToNum(y0_1799) * cl_1769)))), ((V)(z1_1803)));
return default;
}, 3, "", true);
W3_1776 = FnTup((V _arrowThis1813, int _argc1804, V A_1810, V B_1811, V bu_1812, V _a1809, V[] _rest1805) => {
V x_1814 = default;
V y_1815 = default;
V z_1816 = default;
{ Tup _t1817 = CallT(rot_1775, V.Undef, ((V)((ToNum(sd_1759) * ((ToNum(B_1811) * so_1764) + (ToNum(bu_1812) * co_1763))))), ((V)(((ToNum(B_1811) * co_1763) - (ToNum(bu_1812) * so_1764)))), ((V)((-ToNum(A_1810))))).Listed();
x_1814 = _t1817.Get(0);
y_1815 = _t1817.Get(1);
z_1816 = _t1817.Get(2);
}
return new Tup(Add(((V)(xr_1774)), x_1814), Add(ry0_1772, y_1815), Add(rz0_1773, z_1816));
return default;
}, 3, "", true);
P3_1777 = FnTup((V _arrowThis1826, int _argc1818, V A_1824, V B_1825, V _a1822, V _a1823, V[] _rest1819) => {
IC[] _ic1831 = _ic;
V x_1827 = default;
V y_1828 = default;
V z_1829 = default;
{ Tup _t1830 = CallT(W3_1776, V.Undef, A_1824, B_1825, ((V)((ToNum((GetC(WG_1758, "bulge", ref _ic1831[1033]) is var _t1832 && Truthy(_t1832) ? _t1832 : ((V)(0D)))) * Max(0D, ((1D - Pow(((ToNum(A_1824) - 10D) / 12D), 2D)) - Pow(((ToNum(B_1825) - 3D) / 7D), 2D))))))).Listed();
x_1827 = _t1830.Get(0);
y_1828 = _t1830.Get(1);
z_1829 = _t1830.Get(2);
}
return CallT(glob_1083, V.Undef, ((V)(((50D + ((ToNum(x_1827) - 50D) * cya_1063)) + (ToNum(z_1829) * sya_1064)))), y_1828);
return default;
}, 2, "", true);
Nv_1778 = CallT(rot_1775, V.Undef, ((V)((ToNum(sd_1759) * co_1763))), ((V)((-so_1764))), ((V)(0D)));
nd_1779 = (((-ToNum(Nv_1778.Get(0))) * sya_1064) + (ToNum(Nv_1778.Get(2)) * cya_1063));
C_1780 = CallT(W3_1776, V.Undef, ((V)(10D)), ((V)(3D)), ((V)(0D)));
dC_1781 = (((-(ToNum(C_1780.Get(0)) - 50D)) * sya_1064) + (ToNum(C_1780.Get(2)) * cya_1063));
bz0_1782 = (Truthy(GetC(D_1046, "body3", ref _ic1783[1036])) ? GetI(GetC(GetC(D_1046, "body3", ref _ic1783[1034]), "c", ref _ic1783[1035]), 2) : ((V)(0D)));
Call(set_1105, V.Undef, GetK(GetC(E_1048, "arms", ref _ic1783[1037]), i_1756), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1047, "wing", ref _ic1783[1038]), P3_1777));
if (Truthy(GetC(E_1048, "wingF", ref _ic1783[1039]))) {
Call(set_1105, V.Undef, GetK(GetC(E_1048, "wingF", ref _ic1783[1040]), i_1756), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1047, "wingF", ref _ic1783[1041]), P3_1777));
Call(set_1105, V.Undef, GetK(GetC(E_1048, "wingF", ref _ic1783[1042]), i_1756), ((V)("opacity")), ((V)(H423((0.8 * H417(((System.Math.Abs(nd_1779) * 3D) - 0.3)))))));
}
Call(set_1105, V.Undef, GetK(GetC(E_1048, "armT", ref _ic1783[1043]), i_1756), ((V)("opacity")), ((V)(0D)));
SetK(keys_1111, ((V)((Truthy(i_1756) ? "armR" : "armL"))), ((V)((dC_1781 - (ToNum(bz0_1782) * cya_1063)))));
SetK(GetC(I_1043, "W", ref _ic1783[1044]), ((V)((Truthy(Lf_1760) ? "pawL" : "pawR"))), Call(P3_1777, V.Undef, ((V)(19D)), ((V)(4D))));
return default;
}, 2, "", true));
} else {
InvokeC(GetC(R_1047, "arms", ref _ic1131[1119]), "forEach", ref _mc1364[147], Fn((V _arrowThis1841, int _argc1833, V a_1839, V i_1840, V _a1837, V _a1838, V[] _rest1834) => {
MC[] _mc1888 = _mc;
IC[] _ic1882 = _ic;
V Lf_1842 = default;
V av_1843 = default;
double @base_1844 = 0;
double wr_1845 = 0;
double ang_1846 = 0;
double c_1847 = 0;
double s_1848 = 0;
V px_1849 = default;
V py_1850 = default;
double vx_1851 = 0;
double vy_1852 = 0;
V mhx_1853 = default;
V mhy_1854 = default;
V hy_1855 = default;
V hz_1856 = default;
V cx_1857 = default;
V cy_1858 = default;
V z_1859 = default;
double gx_1860 = 0;
double sx_1861 = 0;
V sy0_1862 = default;
double ddx_1863 = 0;
double ddy_1864 = 0;
double len_1865 = 0;
double nsA_1866 = 0;
double r0_1867 = 0;
double c0_1868 = 0;
double s0_1869 = 0;
V ax_1870 = default;
V PX_1871 = default;
Tup Sw_1872 = default;
V Pw_1873 = default;
double mx_1874 = 0;
double my_1875 = 0;
double tx_1876 = 0;
double ty_1877 = 0;
V tl_1878 = default;
double nx_1879 = 0;
double ny_1880 = 0;
double bu_1881 = 0;
Lf_1842 = (LtN(GetC(a_1839, "side", ref _ic1882[1046]), 0D) ? V.True : V.False);
av_1843 = (Truthy(Lf_1842) ? GetC(P_1044, "armL", ref _ic1882[1047]) : GetC(P_1044, "armR", ref _ic1882[1048]));
@base_1844 = (Truthy(Lf_1842) ? 20D : (-20D));
wr_1845 = H417((System.Math.Abs(ToNum(av_1843)) / 45D));
ang_1846 = (ToNum(Add((Truthy(Lf_1842) ? GetC(P_1044, "armL", ref _ic1882[1049]) : ((V)((-ToNum(GetC(P_1044, "armR", ref _ic1882[1050])))))), ((V)(((@base_1844 - ToNum(GetI(GetC(a_1839, "e", ref _ic1882[1051]), 4))) * wr_1845))))) * D2R_11);
c_1847 = FdLibm.Cos(ang_1846);
s_1848 = FdLibm.Sin(ang_1846);
{ V _t1883 = GetC(a_1839, "pivot", ref _ic1882[1052]);
{ V _t1884 = ListOf(_t1883);
{ V _t1885 = GetIdx(_t1884, 0D);
px_1849 = _t1885; }
{ V _t1886 = GetIdx(_t1884, 1D);
py_1850 = _t1886; }
} }
vx_1851 = (ToNum(GetI(GetC(a_1839, "e", ref _ic1882[1053]), 0)) - ToNum(px_1849));
vy_1852 = (ToNum(GetI(GetC(a_1839, "e", ref _ic1882[1054]), 1)) - ToNum(py_1850));
{ Tup _t1887 = (Truthy(GetC(I_1043, "mapHand", ref _ic1882[1055])) ? Tup.Of(InvokeC(I_1043, "mapHand", ref _mc1888[145], (Truthy(Lf_1842) ? GetC(P_1044, "hLx", ref _ic1882[1056]) : ((V)((-ToNum(GetC(P_1044, "hRx", ref _ic1882[1057])))))), (Truthy(Lf_1842) ? GetC(P_1044, "hLy", ref _ic1882[1058]) : GetC(P_1044, "hRy", ref _ic1882[1059])))) : new Tup(((V)((ToNum((Truthy(Lf_1842) ? GetC(P_1044, "hLx", ref _ic1882[1060]) : ((V)((-ToNum(GetC(P_1044, "hRx", ref _ic1882[1061]))))))) * ToNum((GetC(I_1043, "hkx", ref _ic1882[1062]) is var _t1889 && Truthy(_t1889) ? _t1889 : ((V)(1D))))))), (Truthy(Lf_1842) ? GetC(P_1044, "hLy", ref _ic1882[1063]) : GetC(P_1044, "hRy", ref _ic1882[1064])))).Listed();
mhx_1853 = _t1887.Get(0);
mhy_1854 = _t1887.Get(1);
}
hy_1855 = mhy_1854;
hz_1856 = (Truthy(Lf_1842) ? GetC(P_1044, "hLz", ref _ic1882[1065]) : GetC(P_1044, "hRz", ref _ic1882[1066]));
cx_1857 = Add(Add(Add(Add(((V)((ToNum(Add(px_1849, ((V)((vx_1851 * c_1847))))) - (vy_1852 * s_1848)))), (Truthy(Lf_1842) ? mhx_1853 : ((V)((-ToNum(mhx_1853)))))), ((V)((ToNum((GetC(I_1043, "ed", ref _ic1882[1067]) is var _t1890 && Truthy(_t1890) ? _t1890 : ((V)(0D)))) * 0.35)))), ((V)((Truthy(GetC(I_1043, "mapHand", ref _ic1882[1069])) ? ((ToNum(GetC(a_1839, "side", ref _ic1882[1068])) * 7D) * wr_1845) : 0D)))), ((V)(((ToNum(GetC(a_1839, "side", ref _ic1882[1070])) * ToNum((!GetC(D_1046, "armGap", ref _ic1882[1072]).IsNullish ? GetC(D_1046, "armGap", ref _ic1882[1071]) : ((V)((-1D)))))) * (1D - H417((Max(0D, ToNum(mhx_1853)) / 8D)))))));
cy_1858 = Add(Add(Add(py_1850, ((V)((vx_1851 * s_1848)))), ((V)((vy_1852 * c_1847)))), hy_1855);
z_1859 = Add(Add((!GetC(D_1046, "armZ", ref _ic1882[1074]).IsNullish ? GetC(D_1046, "armZ", ref _ic1882[1073]) : ((V)(9D))), hz_1856), ((V)((Max(0D, (-ToNum(hy_1855))) * 0.25))));
gx_1860 = ((ToNum(GetC(a_1839, "side", ref _ic1882[1075])) * ToNum((!GetC(D_1046, "armGap", ref _ic1882[1077]).IsNullish ? GetC(D_1046, "armGap", ref _ic1882[1076]) : ((V)((-1D)))))) * (1D - H417((Max(0D, ToNum(mhx_1853)) / 8D))));
sx_1861 = (ToNum(px_1849) - (ToNum(GetC(a_1839, "side", ref _ic1882[1078])) * 1.2));
sy0_1862 = Add(py_1850, ((V)(1.5)));
ddx_1863 = ((ToNum(cx_1857) - gx_1860) - sx_1861);
ddy_1864 = (ToNum(cy_1858) - ToNum(sy0_1862));
len_1865 = Hypot(ddx_1863, ddy_1864);
nsA_1866 = ((ARMX_20 > 0D) ? 0D : Max(ToNum((GetC(I_1043, "airNS", ref _ic1882[1079]) is var _t1891 && Truthy(_t1891) ? _t1891 : ((V)(0D)))), ToNum((GetC(I_1043, "noStr", ref _ic1882[1080]) is var _t1892 && Truthy(_t1892) ? _t1892 : ((V)(0D))))));
if (((nsA_1866 > 0.001) && (len_1865 > 8D))) {
double f_1893 = 0;
f_1893 = ((len_1865 + ((8D - len_1865) * nsA_1866)) / len_1865);
ddx_1863 = (ddx_1863 * f_1893);
ddy_1864 = (ddy_1864 * f_1893);
len_1865 = (len_1865 * f_1893);
cx_1857 = ((V)(((sx_1861 + ddx_1863) + gx_1860)));
cy_1858 = Add(sy0_1862, ((V)(ddy_1864)));
}
r0_1867 = ((ToNum(GetI(GetC(a_1839, "e", ref _ic1882[1081]), 4)) * D2R_11) + ang_1846);
if ((len_1865 > 9D)) {
double want_1894 = 0;
double df_1895 = 0;
want_1894 = (FdLibm.Atan2(ddy_1864, ddx_1863) - (System.Math.PI / 2D));
df_1895 = (want_1894 - r0_1867);
df_1895 = ((((df_1895 % TAU_12) + (TAU_12 * 1.5)) % TAU_12) - System.Math.PI);
r0_1867 = (r0_1867 + (df_1895 * H417(((len_1865 - 9D) / 8D))));
}
c0_1868 = FdLibm.Cos(r0_1867);
s0_1869 = FdLibm.Sin(r0_1867);
ax_1870 = InvokeC(Arr(Arr(((V)((ToNum(GetI(GetC(a_1839, "e", ref _ic1882[1082]), 2)) * c0_1868))), ((V)((ToNum(GetI(GetC(a_1839, "e", ref _ic1882[1083]), 2)) * s0_1869))), ((V)(0D))), Arr(((V)(((-ToNum(GetI(GetC(a_1839, "e", ref _ic1882[1084]), 3))) * s0_1869))), ((V)((ToNum(GetI(GetC(a_1839, "e", ref _ic1882[1085]), 3)) * c0_1868))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), (GetC(D_1046, "armD", ref _ic1882[1086]) is var _t1910 && Truthy(_t1910) ? _t1910 : ((V)(6.5))))), "map", ref _mc1888[146], FnTup((V _arrowThis1909, int _argc1896, V _a1898, V _a1899, V _a1900, V _a1901, V[] _rest1897) => {
V x_1904 = default;
V y_1906 = default;
V zz_1908 = default;
{ V _t1902 = ListOf(_a1898);
{ V _t1903 = GetIdx(_t1902, 0D);
x_1904 = _t1903; }
{ V _t1905 = GetIdx(_t1902, 1D);
y_1906 = _t1905; }
{ V _t1907 = GetIdx(_t1902, 2D);
zz_1908 = _t1907; }
}
return new Tup(((V)(((ToNum(x_1904) * cya_1063) + (ToNum(zz_1908) * sya_1064)))), y_1906);
}, 1, "", true));
PX_1871 = Call(KIN_1113, V.Undef, ((V)(((50D + ((ToNum(cx_1857) - 50D) * cya_1063)) + ((ToNum(z_1859) - (ToNum((!GetC(D_1046, "armZ", ref _ic1882[1088]).IsNullish ? GetC(D_1046, "armZ", ref _ic1882[1087]) : ((V)(9D)))) * (1D - ToNum(LSK_1112)))) * sya_1064)))), cy_1858);
Call(set_1105, V.Undef, GetK(GetC(E_1048, "arms", ref _ic1882[1089]), i_1840), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, PX_1871, cy_1858, ax_1870), glob_1083));
SetK(keys_1111, ((V)((Truthy(i_1840) ? "armR" : "armL"))), ((V)((((-(ToNum(cx_1857) - 50D)) * sya_1064) + (ToNum(z_1859) * cya_1063)))));
if (!GetC(D_1046, "armCut", ref _ic1882[1090]).IsNullish) {
double rf_1911 = 0;
V ab_1912 = default;
V bk_1913 = default;
rf_1911 = (((-(ToNum(GetI(GetC(a_1839, "e", ref _ic1882[1091]), 0)) - 50D)) * sya_1064) + (ToNum((!GetC(D_1046, "armZ", ref _ic1882[1093]).IsNullish ? GetC(D_1046, "armZ", ref _ic1882[1092]) : ((V)(9D)))) * cya_1063));
ab_1912 = (GetC(I_1043, "aBk", ref _ic1882[1094]) is var _t1914 && Truthy(_t1914) ? _t1914 : SetC(I_1043, "aBk", Arr(((V)(0D)), ((V)(0D))), ref _ic1882[1095]));
bk_1913 = ((GetC(D_1046, "armCutBack", ref _ic1882[1096]).IsNullish || Lt(((V)(cya_1063)), GetC(D_1046, "armCutBack", ref _ic1882[1097]))) ? V.True : V.False);
if (Truthy(GetK(ab_1912, i_1840))) {
if ((Gt(((V)(rf_1911)), Add(GetC(D_1046, "armCut", ref _ic1882[1098]), ((V)(0.6)))) || !(Truthy(bk_1913)))) {
SetK(ab_1912, i_1840, ((V)(0D)));
}
} else {
if (Truthy((bk_1913 is var _t1915 && !Truthy(_t1915) ? _t1915 : ((rf_1911 < (ToNum(GetC(D_1046, "armCut", ref _ic1882[1099])) - 0.6)) ? V.True : V.False)))) {
SetK(ab_1912, i_1840, ((V)(1D)));
}
}
if (Truthy(GetK(ab_1912, i_1840))) {
SetK(keys_1111, ((V)((Truthy(i_1840) ? "armR" : "armL"))), ((V)(Min(ToNum(GetK(keys_1111, ((V)((Truthy(i_1840) ? "armR" : "armL"))))), ToNum((!GetC(D_1046, "armCutZ", ref _ic1882[1101]).IsNullish ? GetC(D_1046, "armCutZ", ref _ic1882[1100]) : ((V)(0.3))))))));
}
}
if (Truthy(GetC(D_1046, "armOcc", ref _ic1882[1102]))) {
V bd_1916 = default;
V brx_1917 = default;
V bry_1918 = default;
double brz_1919 = 0;
V hd_1920 = default;
double vb_1921 = 0;
double px0_1922 = 0;
double zsB_1923 = 0;
double zsH_1924 = 0;
V ze_1925 = default;
double uu_1926 = 0;
double dd_1927 = 0;
double sf_1928 = 0;
V AV_1929 = default;
V AK_1930 = default;
bd_1916 = GetC(D_1046, "body", ref _ic1882[1103]);
brx_1917 = GetI(bd_1916, 2);
bry_1918 = GetI(bd_1916, 3);
brz_1919 = (ToNum(brx_1917) * ToNum((GetC(D_1046, "bodyRz", ref _ic1882[1104]) is var _t1931 && Truthy(_t1931) ? _t1931 : ((V)(0.85)))));
hd_1920 = GetC(D_1046, "head", ref _ic1882[1105]);
vb_1921 = (ToNum(cy_1858) - ToNum(GetI(bd_1916, 1)));
px0_1922 = (ToNum(cx_1857) - 50D);
zsB_1923 = (brz_1919 * System.Math.Sqrt(Max(0D, ((1D - ((px0_1922 / ToNum(brx_1917)) * (px0_1922 / ToNum(brx_1917)))) - ((vb_1921 / ToNum(bry_1918)) * (vb_1921 / ToNum(bry_1918)))))));
zsH_1924 = (Truthy(hd_1920) ? (ToNum(GetI(hd_1920, 2)) * System.Math.Sqrt(Max(0D, ((1D - ((px0_1922 / ToNum(GetI(hd_1920, 2))) * (px0_1922 / ToNum(GetI(hd_1920, 2))))) - (((ToNum(cy_1858) - ToNum(GetI(hd_1920, 1))) / ToNum((GetI(hd_1920, 3) is var _t1932 && Truthy(_t1932) ? _t1932 : GetI(hd_1920, 2)))) * ((ToNum(cy_1858) - ToNum(GetI(hd_1920, 1))) / ToNum((GetI(hd_1920, 3) is var _t1933 && Truthy(_t1933) ? _t1933 : GetI(hd_1920, 2))))))))) : 0D);
ze_1925 = (GeN(z_1859, 0D) ? ((V)(Max(ToNum(z_1859), (zsB_1923 + 2D), (zsH_1924 + 2D)))) : z_1859);
uu_1926 = ((px0_1922 * cya_1063) + (ToNum(ze_1925) * sya_1064));
dd_1927 = (((-px0_1922) * sya_1064) + (ToNum(ze_1925) * cya_1063));
sf_1928 = (brz_1919 * System.Math.Sqrt(Max(0D, ((1D - ((uu_1926 / ToNum(brx_1917)) * (uu_1926 / ToNum(brx_1917)))) - ((vb_1921 / ToNum(bry_1918)) * (vb_1921 / ToNum(bry_1918)))))));
if (Truthy(hd_1920)) {
V hr_1934 = default;
V hry_1935 = default;
double vh_1936 = 0;
hr_1934 = GetI(hd_1920, 2);
hry_1935 = (GetI(hd_1920, 3) is var _t1937 && Truthy(_t1937) ? _t1937 : hr_1934);
vh_1936 = (ToNum(cy_1858) - ToNum(GetI(hd_1920, 1)));
sf_1928 = Max(sf_1928, (ToNum(hr_1934) * System.Math.Sqrt(Max(0D, ((1D - ((uu_1926 / ToNum(hr_1934)) * (uu_1926 / ToNum(hr_1934)))) - ((vh_1936 / ToNum(hry_1935)) * (vh_1936 / ToNum(hry_1935))))))));
}
AV_1929 = (GetC(I_1043, "armVis", ref _ic1882[1106]) is var _t1938 && Truthy(_t1938) ? _t1938 : SetC(I_1043, "armVis", Arr(((V)(1D)), ((V)(1D))), ref _ic1882[1107]));
AK_1930 = (GetC(I_1043, "armKO", ref _ic1882[1108]) is var _t1939 && Truthy(_t1939) ? _t1939 : SetC(I_1043, "armKO", Arr(((V)(0D)), ((V)(0D))), ref _ic1882[1109]));
SetK(AV_1929, i_1840, ((V)(H417((((dd_1927 - sf_1928) + 1.5) / 3D)))));
SetK(AK_1930, i_1840, GetK(keys_1111, ((V)((Truthy(i_1840) ? "armR" : "armL")))));
if (LtN(GetK(AV_1929, i_1840), 0.999)) {
SetK(keys_1111, ((V)((Truthy(i_1840) ? "armR" : "armL"))), ((V)(((-0.6) - (ToNum(i_1840) * 0.01)))));
}
}
Sw_1872 = CallT(glob_1083, V.Undef, ((V)(((50D + (((sx_1861 + (ToNum(GetC(a_1839, "side", ref _ic1882[1110])) * ToNum((!GetC(D_1046, "tubeOut", ref _ic1882[1112]).IsNullish ? GetC(D_1046, "tubeOut", ref _ic1882[1111]) : ((V)(3D)))))) - 50D) * cya_1063)) + (4D * sya_1064)))), sy0_1862);
Pw_1873 = Call(glob_1083, V.Undef, PX_1871, cy_1858);
mx_1874 = (ToNum(Add(Sw_1872.Get(0), GetI(Pw_1873, 0))) / 2D);
my_1875 = (ToNum(Add(Sw_1872.Get(1), GetI(Pw_1873, 1))) / 2D);
tx_1876 = (ToNum(GetI(Pw_1873, 0)) - ToNum(Sw_1872.Get(0)));
ty_1877 = (ToNum(GetI(Pw_1873, 1)) - ToNum(Sw_1872.Get(1)));
tl_1878 = (((V)(Hypot(tx_1876, ty_1877))) is var _t1940 && Truthy(_t1940) ? _t1940 : ((V)(1D)));
nx_1879 = ((-ty_1877) / ToNum(tl_1878));
ny_1880 = (tx_1876 / ToNum(tl_1878));
if (((nx_1879 * ToNum(GetC(a_1839, "side", ref _ic1882[1113]))) < 0D)) {
nx_1879 = (-nx_1879);
ny_1880 = (-ny_1880);
}
bu_1881 = (Max(0D, (ToNum(tl_1878) - 10D)) * 0.18);
Call(set_1105, V.Undef, GetK(GetC(E_1048, "armT", ref _ic1882[1114]), i_1840), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H423(ToNum(Sw_1872.Get(0)))).S(" ").N(H423(ToNum(Sw_1872.Get(1)))).S(" Q").N(H423((mx_1874 + (nx_1879 * bu_1881)))).S(" ").N(H423((my_1875 + (ny_1880 * bu_1881)))).S(" ").N(H423(ToNum(GetI(Pw_1873, 0)))).S(" ").N(H423(ToNum(GetI(Pw_1873, 1)))).End())));
Call(set_1105, V.Undef, GetK(GetC(E_1048, "armT", ref _ic1882[1115]), i_1840), ((V)("stroke-width")), ((V)(H423((9.5 * System.Math.Sqrt(((1D + (sq_1077 * 0.4)) * sy_1078)))))));
Call(set_1105, V.Undef, GetK(GetC(E_1048, "armT", ref _ic1882[1116]), i_1840), ((V)("opacity")), ((V)(H423((H417(((len_1865 - 8D) / 2.5)) * (1D - H419(ToNum((GetC(P_1044, "noArm", ref _ic1882[1117]) is var _t1941 && Truthy(_t1941) ? _t1941 : ((V)(0D)))), 0D, 1D)))))));
SetK(GetC(I_1043, "W", ref _ic1882[1118]), ((V)((Truthy(Lf_1842) ? "pawL" : "pawR"))), Pw_1873);
return default;
}, 2, "", true));
}
{
V b_1942 = default;
double wa_1943 = 0;
double cu_1944 = 0;
double dnk_1945 = 0;
V T3_1946 = default;
V sp3_1947 = default;
double tw_1948 = 0;
b_1942 = GetI(GetC(R_1047, "tail", ref _ic1131[1120]), 0);
wa_1943 = (ToNum(GetC(P_1044, "wag", ref _ic1131[1121])) * D2R_11);
cu_1944 = ((ToNum(GetC(P_1044, "curl", ref _ic1131[1122])) * 40D) * D2R_11);
dnk_1945 = ((SEqS(GetC(I_1043, "key", ref _ic1131[1124]), "mittens") || SEqS(GetC(I_1043, "key", ref _ic1131[1125]), "duchess")) ? (H419((ToNum((GetC(P_1044, "wd", ref _ic1131[1123]) is var _t1949 && Truthy(_t1949) ? _t1949 : ((V)(0D)))) * 1.6), 0D, 1D) * 1.4) : 0D);
T3_1946 = (!(!(Truthy(GetC(D_1046, "tail3", ref _ic1131[1126])))) ? V.True : V.False);
sp3_1947 = InvokeC(GetC(R_1047, "tail", ref _ic1131[1128]), "map", ref _mc1364[148], FnTup((V _arrowThis1965, int _argc1950, V _a1952, V _a1953, V _a1954, V _a1955, V[] _rest1951) => {
IC[] _ic1979 = _ic;
double th_1966 = 0;
double c_1967 = 0;
double sn_1968 = 0;
double vx_1969 = 0;
double vy_1970 = 0;
double X_1971 = 0;
V Y_1972 = default;
V Z_1973 = default;
V x_1958 = default;
V y_1960 = default;
V s_1962 = default;
V z_1964 = default;
{ V _t1956 = ListOf(_a1952);
{ V _t1957 = GetIdx(_t1956, 0D);
x_1958 = _t1957; }
{ V _t1959 = GetIdx(_t1956, 1D);
y_1960 = _t1959; }
{ V _t1961 = GetIdx(_t1956, 2D);
s_1962 = _t1961; }
{ V _t1963 = GetIdx(_t1956, 3D);
z_1964 = _t1963; }
}
th_1966 = ((((Truthy(T3_1946) ? (wa_1943 * 0.3) : wa_1943) * Pow(ToNum(s_1962), 1.2)) - (cu_1944 * Pow(ToNum(s_1962), 1.6))) + (dnk_1945 * Pow(ToNum(s_1962), 1.1)));
c_1967 = FdLibm.Cos(th_1966);
sn_1968 = FdLibm.Sin(th_1966);
vx_1969 = (ToNum(x_1958) - ToNum(GetI(b_1942, 0)));
vy_1970 = (ToNum(y_1960) - ToNum(GetI(b_1942, 1)));
X_1971 = (ToNum(Add(GetI(b_1942, 0), ((V)((vx_1969 * c_1967))))) - (vy_1970 * sn_1968));
Y_1972 = Add(Add(GetI(b_1942, 1), ((V)((vx_1969 * sn_1968)))), ((V)((vy_1970 * c_1967))));
Z_1973 = z_1964;
if (Truthy(T3_1946)) {
double ty_1974 = 0;
double cw_1975 = 0;
double sw_1976 = 0;
double ux_1977 = 0;
double uz_1978 = 0;
ty_1974 = ((wa_1943 * ToNum((GetC(D_1046, "tailWag", ref _ic1979[1127]) is var _t1980 && Truthy(_t1980) ? _t1980 : ((V)(1.3))))) * Pow(ToNum(s_1962), 1.1));
cw_1975 = FdLibm.Cos(ty_1974);
sw_1976 = FdLibm.Sin(ty_1974);
ux_1977 = (X_1971 - ToNum(GetI(b_1942, 0)));
uz_1978 = (ToNum(Z_1973) - ToNum(GetI(b_1942, 3)));
X_1971 = (ToNum(Add(GetI(b_1942, 0), ((V)((ux_1977 * cw_1975))))) - (uz_1978 * sw_1976));
Z_1973 = Add(Add(GetI(b_1942, 3), ((V)((ux_1977 * sw_1976)))), ((V)((uz_1978 * cw_1975))));
}
return CallT(byw_1103, V.Undef, ((V)(X_1971)), Y_1972, Z_1973);
return default;
}, 1, "", true));
tw_1948 = (ToNum((GetC(D_1046, "tailK", ref _ic1131[1129]) is var _t1981 && Truthy(_t1981) ? _t1981 : ((V)(7D)))) * System.Math.Sqrt(((1D + (sq_1077 * 0.5)) * sy_1078)));
Call(set_1105, V.Undef, GetC(E_1048, "tail", ref _ic1131[1130]), ((V)("d")), Call(smoothD_33, V.Undef, sp3_1947));
Call(set_1105, V.Undef, GetC(E_1048, "tailH", ref _ic1131[1131]), ((V)("d")), Call(smoothD_33, V.Undef, InvokeC(InvokeC(sp3_1947, "slice", ref _mc1364[149], ((V)(0D)), ((V)((-1D)))), "map", ref _mc1364[150], FnTup((V _arrowThis1989, int _argc1982, V p_1988, V _a1985, V _a1986, V _a1987, V[] _rest1983) => {
return new Tup(((V)((ToNum(GetI(p_1988, 0)) - (tw_1948 * 0.16)))), ((V)((ToNum(GetI(p_1988, 1)) - (tw_1948 * 0.18)))));
}, 1, "", true))));
Call(set_1105, V.Undef, GetC(E_1048, "tailH", ref _ic1131[1132]), ((V)("stroke-width")), ((V)(H423((((tw_1948 * ToNum((GetC(D_1046, "tailW", ref _ic1131[1133]) is var _t1990 && Truthy(_t1990) ? _t1990 : ((V)(7D))))) / 7D) * ToNum((GetC(D_1046, "tailHLW", ref _ic1131[1134]) is var _t1991 && Truthy(_t1991) ? _t1991 : ((V)(0.3)))))))));
if (Truthy(GetC(E_1048, "tailF", ref _ic1131[1135]))) {
V wb_1992 = default;
V wt_1993 = default;
V n_1994 = default;
V hwAt_1995 = default;
V NR_1996 = default;
double dn_1997 = 0;
V L_1998 = default;
V Rr_1999 = default;
V tp_2000 = default;
V tq_2001 = default;
double ux_2002 = 0;
double uy_2003 = 0;
V ul_2004 = default;
V hT_2005 = default;
V cap_2006 = default;
V s0_2007 = default;
V s1_2008 = default;
double vx0_2009 = 0;
double vy0_2010 = 0;
V vl0_2011 = default;
V h0_2012 = default;
double nx0_2013 = 0;
double ny0_2014 = 0;
V @base_2015 = default;
V fd_2016 = default;
V mid_2017 = default;
V Rx_2018 = default;
{ V _t2019 = GetC(D_1046, "tailTaper", ref _ic1131[1136]);
{ V _t2020 = ListOf(_t2019);
{ V _t2021 = GetIdx(_t2020, 0D);
wb_1992 = _t2021; }
{ V _t2022 = GetIdx(_t2020, 1D);
wt_1993 = _t2022; }
} }
n_1994 = GetLen(sp3_1947);
hwAt_1995 = Fn((V _arrowThis2030, int _argc2023, V i_2029, V _a2026, V _a2027, V _a2028, V[] _rest2024) => {
return ((V)(((tw_1948 * ToNum(Add(wb_1992, ((V)(((ToNum(wt_1993) - ToNum(wb_1992)) * Pow((ToNum(i_2029) / (ToNum(n_1994) - 1D)), 0.85))))))) * (1D + (0.14 * (1D - H417(((ToNum(i_2029) / (ToNum(n_1994) - 1D)) / 0.3))))))));
}, 1, "", true);
NR_1996 = InvokeC(sp3_1947, "map", ref _mc1364[151], FnTup((V _arrowThis2039, int _argc2031, V p_2037, V i_2038, V _a2035, V _a2036, V[] _rest2032) => {
V a_2040 = default;
V b_2041 = default;
double dx_2042 = 0;
double dy_2043 = 0;
V l_2044 = default;
a_2040 = GetIdx(sp3_1947, Max(0D, (ToNum(i_2038) - 1D)));
b_2041 = GetIdx(sp3_1947, Min((ToNum(n_1994) - 1D), ToNum(Add(i_2038, ((V)(1D))))));
dx_2042 = (ToNum(GetI(b_2041, 0)) - ToNum(GetI(a_2040, 0)));
dy_2043 = (ToNum(GetI(b_2041, 1)) - ToNum(GetI(a_2040, 1)));
l_2044 = (((V)(Hypot(dx_2042, dy_2043))) is var _t2045 && Truthy(_t2045) ? _t2045 : ((V)(1D)));
return new Tup(((V)(((-dy_2043) / ToNum(l_2044)))), ((V)((dx_2042 / ToNum(l_2044)))));
return default;
}, 2, "", true));
dn_1997 = (GeN(InvokeC(NR_1996, "reduce", ref _mc1364[152], Fn((V _arrowThis2054, int _argc2046, V q_2052, V v_2053, V _a2050, V _a2051, V[] _rest2047) => {
return Add(q_2052, GetI(v_2053, 1));
}, 2, "", true), ((V)(0D))), 0D) ? 1D : (-1D));
L_1998 = InvokeC(sp3_1947, "map", ref _mc1364[153], FnTup((V _arrowThis2063, int _argc2055, V p_2061, V i_2062, V _a2059, V _a2060, V[] _rest2056) => {
return new Tup(((V)((ToNum(GetI(p_2061, 0)) - ((ToNum(GetI(GetK(NR_1996, i_2062), 0)) * ToNum(Call(hwAt_1995, V.Undef, i_2062))) * dn_1997)))), ((V)((ToNum(GetI(p_2061, 1)) - ((ToNum(GetI(GetK(NR_1996, i_2062), 1)) * ToNum(Call(hwAt_1995, V.Undef, i_2062))) * dn_1997)))));
}, 2, "", true));
Rr_1999 = InvokeC(sp3_1947, "map", ref _mc1364[154], FnTup((V _arrowThis2072, int _argc2064, V p_2070, V i_2071, V _a2068, V _a2069, V[] _rest2065) => {
return new Tup(Add(GetI(p_2070, 0), ((V)(((ToNum(GetI(GetK(NR_1996, i_2071), 0)) * ToNum(Call(hwAt_1995, V.Undef, i_2071))) * dn_1997)))), Add(GetI(p_2070, 1), ((V)(((ToNum(GetI(GetK(NR_1996, i_2071), 1)) * ToNum(Call(hwAt_1995, V.Undef, i_2071))) * dn_1997)))));
}, 2, "", true));
tp_2000 = GetIdx(sp3_1947, (ToNum(n_1994) - 1D));
tq_2001 = GetIdx(sp3_1947, (ToNum(n_1994) - 2D));
ux_2002 = (ToNum(GetI(tp_2000, 0)) - ToNum(GetI(tq_2001, 0)));
uy_2003 = (ToNum(GetI(tp_2000, 1)) - ToNum(GetI(tq_2001, 1)));
ul_2004 = (((V)(Hypot(ux_2002, uy_2003))) is var _t2073 && Truthy(_t2073) ? _t2073 : ((V)(1D)));
hT_2005 = Call(hwAt_1995, V.Undef, ((V)((ToNum(n_1994) - 1D))));
cap_2006 = InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "map", ref _mc1364[155], FnTup((V _arrowThis2081, int _argc2074, V f_2080, V _a2077, V _a2078, V _a2079, V[] _rest2075) => {
double t_2082 = 0;
double nx_2083 = 0;
double ny_2084 = 0;
t_2082 = (ToNum(f_2080) * System.Math.PI);
nx_2083 = (ToNum(GetI(GetIdx(NR_1996, (ToNum(n_1994) - 1D)), 0)) * dn_1997);
ny_2084 = (ToNum(GetI(GetIdx(NR_1996, (ToNum(n_1994) - 1D)), 1)) * dn_1997);
return new Tup(Add(GetI(tp_2000, 0), ((V)(((((ux_2002 / ToNum(ul_2004)) * FdLibm.Sin(t_2082)) - (nx_2083 * FdLibm.Cos(t_2082))) * ToNum(hT_2005))))), Add(GetI(tp_2000, 1), ((V)(((((uy_2003 / ToNum(ul_2004)) * FdLibm.Sin(t_2082)) - (ny_2084 * FdLibm.Cos(t_2082))) * ToNum(hT_2005))))));
return default;
}, 1, "", true));
s0_2007 = GetI(sp3_1947, 0);
s1_2008 = GetI(sp3_1947, 2);
vx0_2009 = (ToNum(GetI(s1_2008, 0)) - ToNum(GetI(s0_2007, 0)));
vy0_2010 = (ToNum(GetI(s1_2008, 1)) - ToNum(GetI(s0_2007, 1)));
vl0_2011 = (((V)(Hypot(vx0_2009, vy0_2010))) is var _t2085 && Truthy(_t2085) ? _t2085 : ((V)(1D)));
h0_2012 = Call(hwAt_1995, V.Undef, ((V)(0D)));
nx0_2013 = (ToNum(GetI(GetI(NR_1996, 0), 0)) * dn_1997);
ny0_2014 = (ToNum(GetI(GetI(NR_1996, 0), 1)) * dn_1997);
@base_2015 = InvokeC(Arr(((V)(0.2)), ((V)(0.4)), ((V)(0.6)), ((V)(0.8))), "map", ref _mc1364[156], FnTup((V _arrowThis2093, int _argc2086, V f_2092, V _a2089, V _a2090, V _a2091, V[] _rest2087) => {
double t_2094 = 0;
t_2094 = (ToNum(f_2092) * System.Math.PI);
return new Tup(Add(GetI(s0_2007, 0), ((V)((((nx0_2013 * FdLibm.Cos(t_2094)) - (((vx0_2009 / ToNum(vl0_2011)) * FdLibm.Sin(t_2094)) * 0.55)) * ToNum(h0_2012))))), Add(GetI(s0_2007, 1), ((V)((((ny0_2014 * FdLibm.Cos(t_2094)) - (((vy0_2010 / ToNum(vl0_2011)) * FdLibm.Sin(t_2094)) * 0.55)) * ToNum(h0_2012))))));
return default;
}, 1, "", true));
fd_2016 = Call(closedD_36, V.Undef, InvokeC(L_1998, "concat", ref _mc1364[159], cap_2006, InvokeC(InvokeC(Rr_1999, "slice", ref _mc1364[157]), "reverse", ref _mc1364[158]), @base_2015));
Call(set_1105, V.Undef, GetC(E_1048, "tailF", ref _ic1131[1137]), ((V)("d")), fd_2016);
Call(set_1105, V.Undef, GetC(E_1048, "tailSC", ref _ic1131[1138]), ((V)("d")), fd_2016);
mid_2017 = InvokeC(sp3_1947, "map", ref _mc1364[160], FnTup((V _arrowThis2103, int _argc2095, V p_2101, V i_2102, V _a2099, V _a2100, V[] _rest2096) => {
return new Tup(Add(GetI(p_2101, 0), ((V)((((ToNum(GetI(GetK(NR_1996, i_2102), 0)) * ToNum(Call(hwAt_1995, V.Undef, i_2102))) * dn_1997) * 0.25)))), Add(GetI(p_2101, 1), ((V)((((ToNum(GetI(GetK(NR_1996, i_2102), 1)) * ToNum(Call(hwAt_1995, V.Undef, i_2102))) * dn_1997) * 0.25)))));
}, 2, "", true));
Rx_2018 = InvokeC(sp3_1947, "map", ref _mc1364[161], FnTup((V _arrowThis2112, int _argc2104, V p_2110, V i_2111, V _a2108, V _a2109, V[] _rest2105) => {
return new Tup(Add(GetI(p_2110, 0), ((V)((((ToNum(GetI(GetK(NR_1996, i_2111), 0)) * ToNum(Call(hwAt_1995, V.Undef, i_2111))) * dn_1997) * 1.5)))), Add(GetI(p_2110, 1), ((V)((((ToNum(GetI(GetK(NR_1996, i_2111), 1)) * ToNum(Call(hwAt_1995, V.Undef, i_2111))) * dn_1997) * 1.5)))));
}, 2, "", true));
Call(set_1105, V.Undef, GetC(E_1048, "tailS", ref _ic1131[1139]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC(InvokeC(mid_2017, "slice", ref _mc1364[164], ((V)(1D)), ((V)((ToNum(n_1994) - 1D)))), "concat", ref _mc1364[165], InvokeC(InvokeC(Rx_2018, "slice", ref _mc1364[162], ((V)(1D)), ((V)((ToNum(n_1994) - 1D)))), "reverse", ref _mc1364[163]))));
InvokeC(InvokeC(Arr(GetC(E_1048, "tail", ref _ic1131[1143]), GetC(E_1048, "tailH", ref _ic1131[1144])), "concat", ref _mc1364[166], GetC(E_1048, "tailT", ref _ic1131[1142])), "forEach", ref _mc1364[167], Fn((V _arrowThis2120, int _argc2113, V e_2119, V _a2116, V _a2117, V _a2118, V[] _rest2114) => {
IC[] _ic2121 = _ic;
return SetC(GetC(e_2119, "style", ref _ic2121[1140]), "display", ((V)("none")), ref _ic2121[1141]);
}, 1, "", true));
}
if (Truthy(GetC(E_1048, "tailT", ref _ic1131[1145]))) {
V r0_2122 = default;
V r1_2123 = default;
double dx_2124 = 0;
double dy_2125 = 0;
V dl_2126 = default;
if (!(Truthy(T3_1946))) {
InvokeC(Arr(Arr(((V)(1.55)), ((V)(6D))), Arr(((V)(1.25)), ((V)(10D)))), "forEach", ref _mc1364[169], Fn((V _arrowThis2139, int _argc2127, V _a2129, V i_2133, V _a2131, V _a2132, V[] _rest2128) => {
MC[] _mc2141 = _mc;
IC[] _ic2140 = _ic;
V k_2136 = default;
V n_2138 = default;
{ V _t2134 = ListOf(_a2129);
{ V _t2135 = GetIdx(_t2134, 0D);
k_2136 = _t2135; }
{ V _t2137 = GetIdx(_t2134, 1D);
n_2138 = _t2137; }
}
Call(set_1105, V.Undef, GetK(GetC(E_1048, "tailT", ref _ic2140[1146]), i_2133), ((V)("d")), Call(smoothD_33, V.Undef, InvokeC(sp3_1947, "slice", ref _mc2141[168], ((V)(0D)), n_2138)));
Call(set_1105, V.Undef, GetK(GetC(E_1048, "tailT", ref _ic2140[1147]), i_2133), ((V)("stroke-width")), ((V)(H423((tw_1948 * ToNum(k_2136))))));
return default;
}, 2, "", true));
} else {
InvokeC(GetC(E_1048, "tailT", ref _ic1131[1148]), "forEach", ref _mc1364[170], Fn((V _arrowThis2149, int _argc2142, V e_2148, V _a2145, V _a2146, V _a2147, V[] _rest2143) => {
return Call(set_1105, V.Undef, e_2148, ((V)("opacity")), ((V)(0D)));
}, 1, "", true));
}
r0_2122 = GetI(sp3_1947, 0);
r1_2123 = GetI(sp3_1947, 2);
dx_2124 = (ToNum(GetI(r1_2123, 0)) - ToNum(GetI(r0_2122, 0)));
dy_2125 = (ToNum(GetI(r1_2123, 1)) - ToNum(GetI(r0_2122, 1)));
dl_2126 = (((V)(Hypot(dx_2124, dy_2125))) is var _t2150 && Truthy(_t2150) ? _t2150 : ((V)(1D)));
Call(set_1105, V.Undef, GetC(E_1048, "tailB", ref _ic1131[1149]), ((V)("cx")), ((V)(H423(ToNum(Add(GetI(r0_2122, 0), ((V)((((dx_2124 / ToNum(dl_2126)) * tw_1948) * 0.3)))))))));
Call(set_1105, V.Undef, GetC(E_1048, "tailB", ref _ic1131[1150]), ((V)("cy")), ((V)(H423(ToNum(Add(GetI(r0_2122, 1), ((V)((((dy_2125 / ToNum(dl_2126)) * tw_1948) * 0.3)))))))));
Call(set_1105, V.Undef, GetC(E_1048, "tailB", ref _ic1131[1151]), ((V)("rx")), ((V)(H423((tw_1948 * 1.12)))));
Call(set_1105, V.Undef, GetC(E_1048, "tailB", ref _ic1131[1152]), ((V)("ry")), ((V)(H423((tw_1948 * 0.95)))));
Call(set_1105, V.Undef, GetC(E_1048, "tailB", ref _ic1131[1153]), ((V)("opacity")), ((V)((Truthy(T3_1946) ? 0D : H423(H417((((-0.15) - cyb_1066) / 0.5)))))));
}
if (Truthy(GetC(D_1046, "tail", ref _ic1131[1154]))) {
SetC(keys_1111, "tail", (Truthy(T3_1946) ? Call(bywZ_1104, V.Undef, ((V)(64D)), ((V)((-22D)))) : Call(bywZ_1104, V.Undef, ((V)(66D)), ((V)((-12D))))), ref _ic1131[1155]);
}
SetC(keys_1111, "collar", ((V)(1.5)), ref _ic1131[1156]);
if (Truthy(GetC(D_1046, "mane", ref _ic1131[1157]))) {
SetC(keys_1111, "mane", ((V)((-30D))), ref _ic1131[1158]);
SetC(keys_1111, "maneF", ((V)(1.3)), ref _ic1131[1159]);
if (Truthy(GetC(E_1048, "coat", ref _ic1131[1160]))) {
SetC(keys_1111, "coatB", ((V)(0.6)), ref _ic1131[1161]);
}
}
if (Truthy(GetC(D_1046, "pup", ref _ic1131[1162]))) {
SetC(keys_1111, "pup", ((V)(12D)), ref _ic1131[1163]);
}
SetC(GetC(I_1043, "W", ref _ic1131[1164]), "tail", GetIdx(sp3_1947, (ToNum(GetLen(sp3_1947)) - 1D)), ref _ic1131[1165]);
}
MZ_1114 = (GetC(D_1046, "muzzle", ref _ic1131[1166]) is var _t2151 && Truthy(_t2151) ? _t2151 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D))));
Call(set_1105, V.Undef, GetC(E_1048, "muzzle", ref _ic1131[1167]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1047, "muzzle", ref _ic1131[1168]), face_1093));
Call(set_1105, V.Undef, GetC(E_1048, "muzzle", ref _ic1131[1169]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1097, V.Undef, GetI(MZ_1114, 0), GetI(MZ_1114, 1)))))));
if (Truthy(GetC(E_1048, "tufts", ref _ic1131[1170]))) {
InvokeC(GetC(D_1046, "tufts", ref _ic1131[1189]), "forEach", ref _mc1364[176], Fn((V _arrowThis2160, int _argc2152, V T_2158, V i_2159, V _a2156, V _a2157, V[] _rest2153) => {
MC[] _mc2210 = _mc;
IC[] _ic2190 = _ic;
V cx_2161 = default;
V cy_2162 = default;
double dx_2163 = 0;
double dy_2164 = 0;
double q_2165 = 0;
double z0_2166 = 0;
double th0_2167 = 0;
double thN_2168 = 0;
double th_2169 = 0;
double fxs_2170 = 0;
double lf_2171 = 0;
Tup C0_2172 = default;
double hr2_2173 = 0;
double c2_2174 = 0;
double s2_2175 = 0;
double ct_2176 = 0;
V el_2177 = default;
V eb_2178 = default;
V TM_2179 = default;
V td_2180 = default;
Tup Hc_2181 = default;
double dC_2182 = 0;
V tr_2183 = default;
double f_2184 = 0;
double rho_2185 = 0;
double Rg_2186 = 0;
double ky_2187 = 0;
double o1_2188 = 0;
{ V _t2189 = GetC(T_2158, "c", ref _ic2190[1171]);
{ V _t2191 = ListOf(_t2189);
{ V _t2192 = GetIdx(_t2191, 0D);
cx_2161 = _t2192; }
{ V _t2193 = GetIdx(_t2191, 1D);
cy_2162 = _t2193; }
} }
dx_2163 = (ToNum(cx_2161) - ToNum(HX_1051));
dy_2164 = (ToNum(cy_2162) - ToNum(HY_1052));
q_2165 = ((1D - ((dx_2163 / ToNum(SR_1054)) * (dx_2163 / ToNum(SR_1054)))) - ((dy_2164 / ToNum(SRY_1056)) * (dy_2164 / ToNum(SRY_1056))));
z0_2166 = (ToNum(SR_1054) * System.Math.Sqrt(Max(0.02, q_2165)));
th0_2167 = FdLibm.Atan2(dx_2163, z0_2166);
thN_2168 = (th0_2167 * 0.55);
th_2169 = (th0_2167 + yh_1061);
fxs_2170 = ((0.64 + (0.36 * H419(FdLibm.Cos((thN_2168 + yh_1061)), 0D, 1D))) / (0.64 + (0.36 * FdLibm.Cos(thN_2168))));
lf_2171 = (1D + (ToNum((GetC(T_2158, "lift", ref _ic2190[1172]) is var _t2194 && Truthy(_t2194) ? _t2194 : ((V)(0D)))) / ToNum(SR_1054)));
C0_2172 = ((lf_2171 > 1D) ? CallT(sph_1091, V.Undef, Add(HX_1051, ((V)((dx_2163 * lf_2171)))), Add(HY_1052, ((V)((dy_2164 * lf_2171)))), ((V)((z0_2166 * lf_2171)))) : CallT(sph_1091, V.Undef, cx_2161, cy_2162));
hr2_2173 = ((ToNum(GetC(P_1044, "htilt", ref _ic2190[1173])) * D2R_11) * 0.6);
c2_2174 = FdLibm.Cos(hr2_2173);
s2_2175 = FdLibm.Sin(hr2_2173);
ct_2176 = FdLibm.Cos(th_2169);
el_2177 = GetK(GetC(E_1048, "tufts", ref _ic2190[1174]), i_2159);
eb_2178 = GetK(GetC(E_1048, "tuftsB", ref _ic2190[1175]), i_2159);
TM_2179 = FnTup((V _arrowThis2203, int _argc2195, V x_2201, V y_2202, V _a2199, V _a2200, V[] _rest2196) => {
double lx_2204 = 0;
double ly_2205 = 0;
lx_2204 = ((ToNum(x_2201) - ToNum(cx_2161)) * fxs_2170);
ly_2205 = (ToNum(y_2202) - ToNum(cy_2162));
return new Tup(((V)((ToNum(Add(C0_2172.Get(0), ((V)((lx_2204 * c2_2174))))) - (ly_2205 * s2_2175)))), Add(Add(C0_2172.Get(1), ((V)((lx_2204 * s2_2175)))), ((V)((ly_2205 * c2_2174)))));
return default;
}, 2, "", true);
td_2180 = Call(toD_32, V.Undef, GetK(GetC(R_1047, "tufts", ref _ic2190[1176]), i_2159), TM_2179);
Call(set_1105, V.Undef, el_2177, ((V)("d")), td_2180);
Call(set_1105, V.Undef, eb_2178, ((V)("d")), td_2180);
SetK((GetC(I_1043, "tuftMap", ref _ic2190[1177]) is var _t2206 && Truthy(_t2206) ? _t2206 : SetC(I_1043, "tuftMap", Arr(), ref _ic2190[1178])), i_2159, TM_2179);
if (Truthy((GetC(E_1048, "tuftsW", ref _ic2190[1179]) is var _t2207 && !Truthy(_t2207) ? _t2207 : GetK(GetC(E_1048, "tuftsW", ref _ic2190[1180]), i_2159)))) {
V Wt_2208 = default;
Wt_2208 = GetC(T_2158, "white", ref _ic2190[1181]);
Call(set_1105, V.Undef, GetK(GetC(E_1048, "tuftsW", ref _ic2190[1182]), i_2159), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2161, GetI(Wt_2208, 0)), Add(cy_2162, GetI(Wt_2208, 1)), GetI(Wt_2208, 2), GetI(Wt_2208, 2), ((V)(0D)), ((V)(10D))), TM_2179));
}
Hc_2181 = CallT(headT_1089, V.Undef, HX_1051, HY_1052);
dC_2182 = Hypot((ToNum(C0_2172.Get(0)) - ToNum(Hc_2181.Get(0))), (ToNum(C0_2172.Get(1)) - ToNum(Hc_2181.Get(1))));
tr_2183 = (GetC(T_2158, "r", ref _ic2190[1183]) is var _t2209 && Truthy(_t2209) ? _t2209 : ((V)(9.5)));
f_2184 = H417(((0.26 - ct_2176) / 0.52));
rho_2185 = ((dC_2182 - ToNum(tr_2183)) + ((f_2184 * 2D) * ToNum(tr_2183)));
Rg_2186 = 60D;
ky_2187 = (ToNum(SRY_1056) / ToNum(SR_1054));
Call(set_1105, V.Undef, GetC(el_2177, "_g", ref _ic2190[1184]), ((V)("cx")), ((V)(H423(ToNum(Hc_2181.Get(0))))));
Call(set_1105, V.Undef, GetC(el_2177, "_g", ref _ic2190[1185]), ((V)("cy")), ((V)(H423(ToNum(Hc_2181.Get(1))))));
Call(set_1105, V.Undef, GetC(el_2177, "_g", ref _ic2190[1186]), ((V)("gradientTransform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(ToNum(Hc_2181.Get(0)))).S(" ").N(H423(ToNum(Hc_2181.Get(1)))).S(") scale(1 ").V(InvokeC(((V)(ky_2187)), "toFixed", ref _mc2210[171], ((V)(4D)))).S(") translate(").N(H423((-ToNum(Hc_2181.Get(0))))).S(" ").N(H423((-ToNum(Hc_2181.Get(1))))).S(")").End())));
o1_2188 = ((f_2184 > 0.001) ? H419((rho_2185 / Rg_2186), 0D, 1D) : 0D);
InvokeC(GetI(GetC(el_2177, "_s", ref _ic2190[1187]), 0), "setAttribute", ref _mc2210[173], ((V)("offset")), InvokeC(((V)(o1_2188)), "toFixed", ref _mc2210[172], ((V)(4D))));
InvokeC(GetI(GetC(el_2177, "_s", ref _ic2190[1188]), 1), "setAttribute", ref _mc2210[175], ((V)("offset")), InvokeC(((V)(((f_2184 > 0.001) ? H419(((rho_2185 + 1.8) / Rg_2186), 0D, 1D) : 0D))), "toFixed", ref _mc2210[174], ((V)(4D))));
Call(set_1105, V.Undef, el_2177, ((V)("opacity")), ((V)(1D)));
Call(set_1105, V.Undef, eb_2178, ((V)("opacity")), ((V)(H423(H417(((ct_2176 + 0.95) / 0.25))))));
return default;
}, 2, "", true));
}
InvokeC((GetC(E_1048, "fx", ref _ic1131[1204]) is var _t2227 && Truthy(_t2227) ? _t2227 : Arr()), "forEach", ref _mc1364[177], Fn((V _arrowThis2219, int _argc2211, V el_2217, V i_2218, V _a2215, V _a2216, V[] _rest2212) => {
IC[] _ic2222 = _ic;
V fe_2220 = default;
V big_2221 = default;
fe_2220 = GetK(GetC(D_1046, "faceExtra", ref _ic2222[1190]), i_2218);
big_2221 = (GetC(R_1047, "fxBig", ref _ic2222[1191]) is var _t2223 && !Truthy(_t2223) ? _t2223 : GetK(GetC(R_1047, "fxBig", ref _ic2222[1192]), i_2218));
Call(set_1105, V.Undef, el_2217, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1047, "fx", ref _ic2222[1193]), i_2218), (Truthy(GetC(fe_2220, "gloss", ref _ic2222[1196])) ? headT_1089 : (Truthy(GetC(fe_2220, "hug", ref _ic2222[1195])) ? hugF_1102 : (Truthy((big_2221 is var _t2224 && !Truthy(_t2224) ? _t2224 : (!(Truthy(GetC(fe_2220, "sph", ref _ic2222[1194]))) ? V.True : V.False))) ? wrapF_1095 : face_1093)))));
Call(set_1105, V.Undef, el_2217, ((V)("opacity")), ((V)(H423((ToNum((GetC(fe_2220, "op", ref _ic2222[1197]) is var _t2225 && Truthy(_t2225) ? _t2225 : ((V)(1D)))) * ToNum((Truthy(GetC(fe_2220, "gloss", ref _ic2222[1203])) ? ((V)(1D)) : (Truthy(GetC(fe_2220, "hug", ref _ic2222[1202])) ? Call(zc_1097, V.Undef, HX_1051, GetI(GetK(GetC(R_1047, "fxC", ref _ic2222[1198]), i_2218), 1)) : (Truthy((big_2221 is var _t2226 && !Truthy(_t2226) ? _t2226 : (!(Truthy(GetC(fe_2220, "sph", ref _ic2222[1201]))) ? V.True : V.False))) ? ((V)(1D)) : Call(zc_1097, V.Undef, GetI(GetK(GetC(R_1047, "fxC", ref _ic2222[1199]), i_2218), 0), GetI(GetK(GetC(R_1047, "fxC", ref _ic2222[1200]), i_2218), 1)))))))))));
return default;
}, 2, "", true));
Call(set_1105, V.Undef, GetC(E_1048, "stripes", ref _ic1131[1205]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1047, "stripes", ref _ic1131[1206]), face_1093));
Call(set_1105, V.Undef, GetC(E_1048, "stripes", ref _ic1131[1207]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1097, V.Undef, ((V)(50D)), ((V)(21D))))))));
Call(set_1105, V.Undef, GetC(E_1048, "back", ref _ic1131[1208]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1047, "back", ref _ic1131[1209]), FnTup((V _arrowThis2236, int _argc2228, V x_2234, V y_2235, V _a2232, V _a2233, V[] _rest2229) => {
return CallT(sph_1091, V.Undef, x_2234, y_2235, ((V)("b")));
}, 2, "", true)));
Call(set_1105, V.Undef, GetC(E_1048, "back", ref _ic1131[1210]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1097, V.Undef, (Truthy(GetC(D_1046, "backAt", ref _ic1131[1212])) ? GetI(GetC(D_1046, "backAt", ref _ic1131[1211]), 0) : ((V)(50D))), (Truthy(GetC(D_1046, "backAt", ref _ic1131[1214])) ? GetI(GetC(D_1046, "backAt", ref _ic1131[1213]), 1) : ((V)(23D))), ((V)("b"))))))));
if (Truthy(GetC(E_1048, "snout", ref _ic1131[1215]))) {
V S0_2237 = default;
V la_2238 = default;
V lb_2239 = default;
V lc_2240 = default;
double dx_2241 = 0;
double dy_2242 = 0;
double q_2243 = 0;
V z0_2244 = default;
V pv_2245 = default;
V dep_2246 = default;
Tup C_2247 = default;
V ux_2248 = default;
V A_2249 = default;
double sv_2250 = 0;
double svv_2251 = 0;
V N0_2252 = default;
V nz_2253 = default;
double ny_2254 = 0;
Tup NC_2255 = default;
V na_2256 = default;
V nb_2257 = default;
V nc_2258 = default;
Tup HC_2259 = default;
S0_2237 = GetC(D_1046, "snout", ref _ic1131[1216]);
{ V _t2260 = GetC(S0_2237, "r", ref _ic1131[1217]);
{ V _t2261 = ListOf(_t2260);
{ V _t2262 = GetIdx(_t2261, 0D);
la_2238 = _t2262; }
{ V _t2263 = GetIdx(_t2261, 1D);
lb_2239 = _t2263; }
{ V _t2264 = GetIdx(_t2261, 2D);
lc_2240 = _t2264; }
} }
dx_2241 = (ToNum(GetI(GetC(S0_2237, "c", ref _ic1131[1218]), 0)) - ToNum(HX_1051));
dy_2242 = (ToNum(GetI(GetC(S0_2237, "c", ref _ic1131[1219]), 1)) - ToNum(HY_1052));
q_2243 = ((1D - Pow((dx_2241 / ToNum(SR_1054)), 2D)) - Pow((dy_2242 / ToNum(SRY_1056)), 2D));
z0_2244 = Add(((V)(((q_2243 > 0D) ? (ToNum(SR_1054) * System.Math.Sqrt(q_2243)) : 0D))), (GetC(S0_2237, "out", ref _ic1131[1220]) is var _t2265 && Truthy(_t2265) ? _t2265 : ((V)(0D))));
pv_2245 = FnTup((V _arrowThis2275, int _argc2266, V x_2272, V y_2273, V z_2274, V _a2271, V[] _rest2267) => {
double z1_2276 = 0;
z1_2276 = (((-ToNum(x_2272)) * syh_1069) + (ToNum(z_2274) * cyh_1068));
return new Tup(((V)(((ToNum(x_2272) * cyh_1068) + (ToNum(z_2274) * syh_1069)))), ((V)(((ToNum(y_2273) * cp_1070) - ((z1_2276 * sp_1071) * KY_1057)))));
return default;
}, 3, "", true);
dep_2246 = Fn((V _arrowThis2286, int _argc2277, V x_2283, V y_2284, V z_2285, V _a2282, V[] _rest2278) => {
double z1_2287 = 0;
z1_2287 = (((-ToNum(x_2283)) * syh_1069) + (ToNum(z_2285) * cyh_1068));
return ((V)((((ToNum(y_2284) * sp_1071) / KY_1057) + (z1_2287 * cp_1070))));
return default;
}, 3, "", true);
C_2247 = CallT(pv_2245, V.Undef, ((V)(dx_2241)), ((V)(dy_2242)), z0_2244);
ux_2248 = (GetC(S0_2237, "tilt", ref _ic1131[1221]) is var _t2288 && Truthy(_t2288) ? _t2288 : ((V)(0D)));
A_2249 = Arr(Call(pv_2245, V.Undef, la_2238, ((V)(0D)), ((V)(0D))), Call(pv_2245, V.Undef, ((V)(0D)), lb_2239, ((V)(0D))), Call(pv_2245, V.Undef, ((V)(0D)), ((V)((ToNum(lb_2239) * ToNum(ux_2248)))), lc_2240));
sv_2250 = H417((ToNum(Add(Call(dep_2246, V.Undef, ((V)(dx_2241)), ((V)(dy_2242)), z0_2244), ((V)(5D)))) / 4.5));
svv_2251 = sv_2250;
if (Truthy(GetC(S0_2237, "occlude", ref _ic1131[1222]))) {
V bk_2289 = default;
bk_2289 = (LtN(Call(dep_2246, V.Undef, ((V)(dx_2241)), ((V)(dy_2242)), z0_2244), 0D) ? V.True : V.False);
svv_2251 = 1D;
if (!SEq(bk_2289, GetC(I_1043, "snBk", ref _ic1131[1223]))) {
V els_2290 = default;
V hg_2291 = default;
SetC(I_1043, "snBk", bk_2289, ref _ic1131[1224]);
els_2290 = InvokeC(Arr(GetC(E_1048, "snoutJ", ref _ic1131[1226]), GetC(E_1048, "snout", ref _ic1131[1227]), GetC(E_1048, "snoutN", ref _ic1131[1228]), GetC(E_1048, "snoutH", ref _ic1131[1229])), "filter", ref _mc1364[178], GV("Boolean", ref _ic1131[1225]));
hg_2291 = GetC(GetC(E_1048, "skull", ref _ic1131[1230]), "parentNode", ref _ic1131[1231]);
if (Truthy((bk_2289 is var _t2292 && !Truthy(_t2292) ? _t2292 : (SEq(GetC(I_1043, "snAnchor", ref _ic1131[1232]), V.Undef) ? V.True : V.False)))) {
SetC(I_1043, "snAnchor", GetC(GetIdx(els_2290, (ToNum(GetLen(els_2290)) - 1D)), "nextSibling", ref _ic1131[1233]), ref _ic1131[1234]);
}
InvokeC(els_2290, "forEach", ref _mc1364[180], Fn((V _arrowThis2300, int _argc2293, V el_2299, V _a2296, V _a2297, V _a2298, V[] _rest2294) => {
MC[] _mc2303 = _mc;
IC[] _ic2301 = _ic;
return InvokeC(hg_2291, "insertBefore", ref _mc2303[179], el_2299, (Truthy(bk_2289) ? GetC(E_1048, "skull", ref _ic2301[1235]) : (GetC(I_1043, "snAnchor", ref _ic2301[1236]) is var _t2302 && Truthy(_t2302) ? _t2302 : V.Null)));
}, 1, "", true));
}
}
Call(set_1105, V.Undef, GetC(E_1048, "snout", ref _ic1131[1237]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_1051, C_2247.Get(0)), Add(HY_1052, C_2247.Get(1)), A_2249), headT_1089));
Call(set_1105, V.Undef, GetC(E_1048, "snout", ref _ic1131[1238]), ((V)("opacity")), ((V)(H423(svv_2251))));
if (Truthy(GetC(E_1048, "snoutJ", ref _ic1131[1239]))) {
V J_2304 = default;
V ja_2305 = default;
V jb_2306 = default;
V jc_2307 = default;
double op_2308 = 0;
Tup JC_2309 = default;
V jt_2310 = default;
J_2304 = GetC(S0_2237, "jaw", ref _ic1131[1240]);
{ V _t2311 = GetC(J_2304, "r", ref _ic1131[1241]);
{ V _t2312 = ListOf(_t2311);
{ V _t2313 = GetIdx(_t2312, 0D);
ja_2305 = _t2313; }
{ V _t2314 = GetIdx(_t2312, 1D);
jb_2306 = _t2314; }
{ V _t2315 = GetIdx(_t2312, 2D);
jc_2307 = _t2315; }
} }
op_2308 = H419(ToNum(GetC(P_1044, "open", ref _ic1131[1242])), 0D, 1D);
JC_2309 = CallT(pv_2245, V.Undef, ((V)(dx_2241)), ((V)(((dy_2242 + (ToNum(lb_2239) * 0.62)) + (op_2308 * ToNum((GetC(J_2304, "drop", ref _ic1131[1243]) is var _t2316 && Truthy(_t2316) ? _t2316 : ((V)(2.2)))))))), ((V)(((ToNum(z0_2244) - (ToNum(lc_2240) * 0.08)) - (op_2308 * 0.6)))));
jt_2310 = Add((GetC(J_2304, "tilt", ref _ic1131[1244]) is var _t2317 && Truthy(_t2317) ? _t2317 : ((V)(0D))), ((V)((op_2308 * ToNum((GetC(J_2304, "tiltOpen", ref _ic1131[1245]) is var _t2318 && Truthy(_t2318) ? _t2318 : ((V)(0.5))))))));
Call(set_1105, V.Undef, GetC(E_1048, "snoutJ", ref _ic1131[1246]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_1051, JC_2309.Get(0)), Add(HY_1052, JC_2309.Get(1)), Arr(Call(pv_2245, V.Undef, ja_2305, ((V)(0D)), ((V)(0D))), Call(pv_2245, V.Undef, ((V)(0D)), jb_2306, ((V)(0D))), Call(pv_2245, V.Undef, ((V)(0D)), ((V)((ToNum(jc_2307) * ToNum(jt_2310)))), jc_2307))), headT_1089));
Call(set_1105, V.Undef, GetC(E_1048, "snoutJ", ref _ic1131[1247]), ((V)("opacity")), ((V)(H423(svv_2251))));
}
N0_2252 = (GetC(S0_2237, "nose", ref _ic1131[1248]) is var _t2319 && Truthy(_t2319) ? _t2319 : Lit(ref _sh[19], _ln[19], Arr(((V)(2.5)), ((V)(2D)), ((V)(1.6)))));
nz_2253 = Add(z0_2244, ((V)((ToNum(lc_2240) * 0.9))));
ny_2254 = ((dy_2242 + ((ToNum(lb_2239) * ToNum(ux_2248)) * 0.9)) - (ToNum(lb_2239) * 0.12));
NC_2255 = CallT(pv_2245, V.Undef, ((V)(dx_2241)), ((V)(ny_2254)), nz_2253);
{ V _t2320 = GetC(N0_2252, "r", ref _ic1131[1249]);
{ V _t2321 = ListOf(_t2320);
{ V _t2322 = GetIdx(_t2321, 0D);
na_2256 = _t2322; }
{ V _t2323 = GetIdx(_t2321, 1D);
nb_2257 = _t2323; }
{ V _t2324 = GetIdx(_t2321, 2D);
nc_2258 = _t2324; }
} }
Call(set_1105, V.Undef, GetC(E_1048, "snoutN", ref _ic1131[1250]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_1051, NC_2255.Get(0)), Add(HY_1052, NC_2255.Get(1)), Arr(Call(pv_2245, V.Undef, na_2256, ((V)(0D)), ((V)(0D))), Call(pv_2245, V.Undef, ((V)(0D)), nb_2257, ((V)(0D))), Call(pv_2245, V.Undef, ((V)(0D)), ((V)(0D)), nc_2258))), headT_1089));
Call(set_1105, V.Undef, GetC(E_1048, "snoutN", ref _ic1131[1251]), ((V)("opacity")), ((V)(H423(svv_2251))));
HC_2259 = CallT(pv_2245, V.Undef, ((V)((dx_2241 - (ToNum(na_2256) * 0.35)))), ((V)((ny_2254 - (ToNum(nb_2257) * 0.4)))), Add(nz_2253, ((V)((ToNum(nc_2258) * 0.6)))));
Call(set_1105, V.Undef, GetC(E_1048, "snoutH", ref _ic1131[1252]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(HX_1051, HC_2259.Get(0)), Add(HY_1052, HC_2259.Get(1)), ((V)((ToNum(na_2256) * 0.32))), ((V)((ToNum(nb_2257) * 0.26))), ((V)(0D)), ((V)(6D))), headT_1089));
Call(set_1105, V.Undef, GetC(E_1048, "snoutH", ref _ic1131[1253]), ((V)("opacity")), ((V)(H423((Truthy(GetC(S0_2237, "occlude", ref _ic1131[1255])) ? (Truthy(GetC(I_1043, "snBk", ref _ic1131[1254])) ? 0D : (0.75 * H417((ToNum(Add(Call(dep_2246, V.Undef, ((V)(dx_2241)), ((V)(dy_2242)), z0_2244), ((V)(2D)))) / 4D)))) : (sv_2250 * 0.75))))));
SetC(GetC(I_1043, "W", ref _ic1131[1256]), "nose", Call(headT_1089, V.Undef, Add(HX_1051, NC_2255.Get(0)), Add(HY_1052, NC_2255.Get(1))), ref _ic1131[1257]);
}
NS0_1115 = (GetC(D_1046, "nose", ref _ic1131[1258]) is var _t2325 && Truthy(_t2325) ? _t2325 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))));
Call(set_1105, V.Undef, GetC(E_1048, "nose", ref _ic1131[1259]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1047, "nose", ref _ic1131[1260]), face_1093));
Call(set_1105, V.Undef, GetC(E_1048, "nose", ref _ic1131[1261]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1097, V.Undef, GetI(NS0_1115, 0), GetI(NS0_1115, 1)))))));
if (Truthy(GetC(E_1048, "noseHL", ref _ic1131[1262]))) {
Call(set_1105, V.Undef, GetC(E_1048, "noseHL", ref _ic1131[1263]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1047, "noseHL", ref _ic1131[1264]), face_1093));
Call(set_1105, V.Undef, GetC(E_1048, "noseHL", ref _ic1131[1265]), ((V)("opacity")), ((V)(H423((0.7 * ToNum(Call(zc_1097, V.Undef, GetI(NS0_1115, 0), GetI(NS0_1115, 1))))))));
}
sm_1116 = H419(ToNum(GetC(P_1044, "smile", ref _ic1131[1266])), 0D, 1D);
decal_1117 = Fn((V _arrowThis2335, int _argc2326, V F_2332, V cx_2333, V cy_2334, V _a2331, V[] _rest2327) => {
double e_2336 = 0;
double k_2337 = 0;
Tup C_2338 = default;
Tup a_2339 = default;
Tup b_2340 = default;
Tup c_2341 = default;
Tup d_2342 = default;
Tup h1_2343 = default;
Tup h2_2344 = default;
Tup h3_2345 = default;
Tup h4_2346 = default;
V mul_2347 = default;
V J_2348 = default;
V Hm_2349 = default;
V dt_2350 = default;
Tup m_2351 = default;
double e1_2352 = 0;
double f1_2353 = 0;
double g1_2354 = 0;
double k1_2355 = 0;
double q1_2356 = 0;
double q2_2357 = 0;
double a1_2358 = 0;
double a2_2359 = 0;
double th_2360 = 0;
double ph2_2361 = 0;
double s1_2362 = 0;
double s2_2363 = 0;
double cf_2364 = 0;
double sf_2365 = 0;
double ct_2366 = 0;
double st_2367 = 0;
Tup M_2368 = default;
e_2336 = 0.5;
k_2337 = (1D / (2D * e_2336));
C_2338 = CallT(F_2332, V.Undef, cx_2333, cy_2334);
a_2339 = CallT(F_2332, V.Undef, Add(cx_2333, ((V)(e_2336))), cy_2334);
b_2340 = CallT(F_2332, V.Undef, ((V)((ToNum(cx_2333) - e_2336))), cy_2334);
c_2341 = CallT(F_2332, V.Undef, cx_2333, Add(cy_2334, ((V)(e_2336))));
d_2342 = CallT(F_2332, V.Undef, cx_2333, ((V)((ToNum(cy_2334) - e_2336))));
h1_2343 = CallT(headT_1089, V.Undef, Add(cx_2333, ((V)(e_2336))), cy_2334);
h2_2344 = CallT(headT_1089, V.Undef, ((V)((ToNum(cx_2333) - e_2336))), cy_2334);
h3_2345 = CallT(headT_1089, V.Undef, cx_2333, Add(cy_2334, ((V)(e_2336))));
h4_2346 = CallT(headT_1089, V.Undef, cx_2333, ((V)((ToNum(cy_2334) - e_2336))));
mul_2347 = Fn((V _arrowThis2377, int _argc2369, V A_2375, V B_2376, V _a2373, V _a2374, V[] _rest2370) => {
return Arr(((V)(((ToNum(GetI(A_2375, 0)) * ToNum(GetI(B_2376, 0))) + (ToNum(GetI(A_2375, 1)) * ToNum(GetI(B_2376, 2)))))), ((V)(((ToNum(GetI(A_2375, 0)) * ToNum(GetI(B_2376, 1))) + (ToNum(GetI(A_2375, 1)) * ToNum(GetI(B_2376, 3)))))), ((V)(((ToNum(GetI(A_2375, 2)) * ToNum(GetI(B_2376, 0))) + (ToNum(GetI(A_2375, 3)) * ToNum(GetI(B_2376, 2)))))), ((V)(((ToNum(GetI(A_2375, 2)) * ToNum(GetI(B_2376, 1))) + (ToNum(GetI(A_2375, 3)) * ToNum(GetI(B_2376, 3)))))));
}, 2, "", true);
J_2348 = Arr(((V)(((ToNum(a_2339.Get(0)) - ToNum(b_2340.Get(0))) * k_2337))), ((V)(((ToNum(c_2341.Get(0)) - ToNum(d_2342.Get(0))) * k_2337))), ((V)(((ToNum(a_2339.Get(1)) - ToNum(b_2340.Get(1))) * k_2337))), ((V)(((ToNum(c_2341.Get(1)) - ToNum(d_2342.Get(1))) * k_2337))));
Hm_2349 = Arr(((V)(((ToNum(h1_2343.Get(0)) - ToNum(h2_2344.Get(0))) * k_2337))), ((V)(((ToNum(h3_2345.Get(0)) - ToNum(h4_2346.Get(0))) * k_2337))), ((V)(((ToNum(h1_2343.Get(1)) - ToNum(h2_2344.Get(1))) * k_2337))), ((V)(((ToNum(h3_2345.Get(1)) - ToNum(h4_2346.Get(1))) * k_2337))));
dt_2350 = (((V)(((ToNum(GetI(Hm_2349, 0)) * ToNum(GetI(Hm_2349, 3))) - (ToNum(GetI(Hm_2349, 1)) * ToNum(GetI(Hm_2349, 2)))))) is var _t2378 && Truthy(_t2378) ? _t2378 : ((V)(1D)));
m_2351 = CallT(mul_2347, V.Undef, Arr(((V)((ToNum(GetI(Hm_2349, 3)) / ToNum(dt_2350)))), ((V)(((-ToNum(GetI(Hm_2349, 1))) / ToNum(dt_2350)))), ((V)(((-ToNum(GetI(Hm_2349, 2))) / ToNum(dt_2350)))), ((V)((ToNum(GetI(Hm_2349, 0)) / ToNum(dt_2350))))), J_2348);
e1_2352 = (ToNum(Add(m_2351.Get(0), m_2351.Get(3))) / 2D);
f1_2353 = ((ToNum(m_2351.Get(0)) - ToNum(m_2351.Get(3))) / 2D);
g1_2354 = (ToNum(Add(m_2351.Get(2), m_2351.Get(1))) / 2D);
k1_2355 = ((ToNum(m_2351.Get(2)) - ToNum(m_2351.Get(1))) / 2D);
q1_2356 = Hypot(e1_2352, k1_2355);
q2_2357 = Hypot(f1_2353, g1_2354);
a1_2358 = FdLibm.Atan2(g1_2354, f1_2353);
a2_2359 = FdLibm.Atan2(k1_2355, e1_2352);
th_2360 = ((a2_2359 - a1_2358) / 2D);
ph2_2361 = ((a2_2359 + a1_2358) / 2D);
s1_2362 = Min((q1_2356 + q2_2357), 1D);
s2_2363 = (Sign((q1_2356 - q2_2357)) * Min(System.Math.Abs((q1_2356 - q2_2357)), 1D));
cf_2364 = FdLibm.Cos(ph2_2361);
sf_2365 = FdLibm.Sin(ph2_2361);
ct_2366 = FdLibm.Cos(th_2360);
st_2367 = FdLibm.Sin(th_2360);
M_2368 = CallT(mul_2347, V.Undef, Hm_2349, Call(mul_2347, V.Undef, Arr(((V)((cf_2364 * s1_2362))), ((V)(((-sf_2365) * s2_2363))), ((V)((sf_2365 * s1_2362))), ((V)((cf_2364 * s2_2363)))), Arr(((V)(ct_2366)), ((V)((-st_2367))), ((V)(st_2367)), ((V)(ct_2366)))));
return FnTup((V _arrowThis2387, int _argc2379, V x_2385, V y_2386, V _a2383, V _a2384, V[] _rest2380) => {
double u_2388 = 0;
double v_2389 = 0;
u_2388 = (ToNum(x_2385) - ToNum(cx_2333));
v_2389 = (ToNum(y_2386) - ToNum(cy_2334));
return new Tup(Add(Add(C_2338.Get(0), ((V)((ToNum(M_2368.Get(0)) * u_2388)))), ((V)((ToNum(M_2368.Get(1)) * v_2389)))), Add(Add(C_2338.Get(1), ((V)((ToNum(M_2368.Get(2)) * u_2388)))), ((V)((ToNum(M_2368.Get(3)) * v_2389)))));
return default;
}, 2, "", true);
return default;
}, 3, "", true);
CK_1118 = (GetC(D_1046, "cheekR", ref _ic1131[1267]) is var _t2390 && Truthy(_t2390) ? _t2390 : Arr(((V)(4D)), ((V)(2.6))));
InvokeC((GetC(D_1046, "cheeks", ref _ic1131[1273]) is var _t2407 && Truthy(_t2407) ? _t2407 : Arr(Arr(((V)(33D)), ((V)(56D))), Arr(((V)(67D)), ((V)(56D))))), "forEach", ref _mc1364[181], Fn((V _arrowThis2403, int _argc2391, V _a2393, V i_2397, V _a2395, V _a2396, V[] _rest2392) => {
IC[] _ic2406 = _ic;
double cy_2404 = 0;
double pk_2405 = 0;
V cx_2400 = default;
V cy0_2402 = default;
{ V _t2398 = ListOf(_a2393);
{ V _t2399 = GetIdx(_t2398, 0D);
cx_2400 = _t2399; }
{ V _t2401 = GetIdx(_t2398, 1D);
cy0_2402 = _t2401; }
}
cy_2404 = (ToNum(cy0_2402) - (sm_1116 * 0.6));
pk_2405 = (1D + (Max(0D, pf_1106) * 0.35));
Call(set_1105, V.Undef, GetK(GetC(E_1048, "cheeks", ref _ic2406[1268]), i_2397), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2400, ((V)((((Truthy(i_2397) ? 1D : (-1D)) * Max(0D, pf_1106)) * 1.2)))), ((V)(cy_2404)), ((V)(((ToNum(GetI(CK_1118, 0)) * (1D + (sm_1116 * 0.08))) * pk_2405))), ((V)((ToNum(GetI(CK_1118, 1)) * pk_2405))), ((V)(0D)), ((V)(8D))), (Truthy(GetC(D_1046, "hugCheeks", ref _ic2406[1269])) ? Call(decal_1117, V.Undef, hugF_1102, cx_2400, ((V)(cy_2404))) : face_1093)));
Call(set_1105, V.Undef, GetK(GetC(E_1048, "cheeks", ref _ic2406[1270]), i_2397), ((V)("opacity")), ((V)(H423((H419((((0.5 + (H419(ToNum(GetC(P_1044, "blush", ref _ic2406[1271])), 0D, 1D) * 0.45)) + (Max(0D, pf_1106) * 0.25)) + (rd_1109 * 0.3)), 0D, 1D) * ToNum(Call(zc_1097, V.Undef, (Truthy(GetC(D_1046, "hugCheeks", ref _ic2406[1272])) ? HX_1051 : cx_2400), ((V)(cy_2404)))))))));
return default;
}, 2, "", true));
ox_1119 = (ToNum(GetC(P_1044, "lx", ref _ic1131[1274])) * 2.6);
oy_1120 = (ToNum(GetC(P_1044, "ly", ref _ic1131[1275])) * 2.2);
ws_1121 = (1D + (H419(ToNum(GetC(P_1044, "wide", ref _ic1131[1276])), 0D, 1D) * 0.22));
h_1122 = H419(ToNum(GetC(P_1044, "hap", ref _ic1131[1277])), 0D, 1D);
qz_1123 = H419(ToNum(GetC(P_1044, "sqz", ref _ic1131[1278])), 0D, 1D);
cr_1124 = (H419(ToNum(GetC(P_1044, "cross", ref _ic1131[1279])), 0D, 1D) * 1.8);
ty_1125 = H419(ToNum(GetC(P_1044, "teary", ref _ic1131[1280])), 0D, 1D);
SetC(I_1043, "eyeW", Arr(), ref _ic1131[1281]);
InvokeC(GetC(D_1046, "eyes", ref _ic1131[1304]), "forEach", ref _mc1364[183], Fn((V _arrowThis2420, int _argc2408, V _a2410, V i_2414, V _a2412, V _a2413, V[] _rest2409) => {
MC[] _mc2456 = _mc;
IC[] _ic2434 = _ic;
double c_2421 = 0;
double dir_2422 = 0;
V cx_2423 = default;
double cy_2424 = 0;
double r_2425 = 0;
V o_2426 = default;
V face_2427 = default;
double sl_2428 = 0;
double @out_2429 = 0;
V eD_2430 = default;
double ha_2431 = 0;
double hk_2432 = 0;
double hd_2433 = 0;
V ex_2417 = default;
V ey_2419 = default;
{ V _t2415 = ListOf(_a2410);
{ V _t2416 = GetIdx(_t2415, 0D);
ex_2417 = _t2416; }
{ V _t2418 = GetIdx(_t2415, 1D);
ey_2419 = _t2418; }
}
c_2421 = (H419(Max(ToNum(GetC(P_1044, "close", ref _ic2434[1282])), ToNum((Truthy(i_2414) ? GetC(P_1044, "winkR", ref _ic2434[1283]) : GetC(P_1044, "winkL", ref _ic2434[1284])))), 0D, 1D) * (1D - H417((h_1122 * 1.6))));
dir_2422 = (Truthy(i_2414) ? (-1D) : 1D);
cx_2423 = Add(Add(ex_2417, ((V)(ox_1119))), ((V)((dir_2422 * cr_1124))));
cy_2424 = (ToNum(Add(ey_2419, ((V)(oy_1120)))) - (h_1122 * 0.8));
r_2425 = (ToNum(GetC(D_1046, "eyeR", ref _ic2434[1285])) * ws_1121);
o_2426 = GetK(GetC(E_1048, "eyes", ref _ic2434[1286]), i_2414);
face_2427 = (Truthy(((GetC(D_1046, "eyeDome", ref _ic2434[1288]) is var _t2435 && !Truthy(_t2435) ? _t2435 : GetC(I_1043, "tuftMap", ref _ic2434[1289])) is var _t2436 && !Truthy(_t2436) ? _t2436 : GetK(GetC(I_1043, "tuftMap", ref _ic2434[1290]), i_2414))) ? GetK(GetC(I_1043, "tuftMap", ref _ic2434[1287]), i_2414) : face0_1094);
sl_2428 = (H419(ToNum(GetC(P_1044, "sl", ref _ic2434[1291])), (-1D), 1D) * 0.32);
@out_2429 = (Truthy(i_2414) ? 1D : (-1D));
eD_2430 = Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, cx_2423, ((V)(cy_2424)), ((V)(r_2425)), ((V)(r_2425)), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis2445, int _argc2437, V x_2443, V y_2444, V _a2441, V _a2442, V[] _rest2438) => {
double dy_2446 = 0;
double ce_2447 = 0;
V X_2448 = default;
double Y_2449 = 0;
dy_2446 = (ToNum(y_2444) - cy_2424);
ce_2447 = H419((c_2421 + ((sl_2428 >= 0D) ? (sl_2428 * (0.5 + (((0.5 * @out_2429) * (ToNum(x_2443) - ToNum(cx_2423))) / r_2425))) : (((-sl_2428) * 1.25) * (0.5 - (((0.5 * @out_2429) * (ToNum(x_2443) - ToNum(cx_2423))) / r_2425))))), 0D, 1D);
X_2448 = x_2443;
Y_2449 = (cy_2424 + (dy_2446 * ((dy_2446 < 0D) ? (1D - (2D * ce_2447)) : (1D - (2D * h_1122)))));
if ((qz_1123 > 0D)) {
double cu_2450 = 0;
double u_2451 = 0;
cu_2450 = H419(((ToNum(x_2443) - ToNum(cx_2423)) / r_2425), (-1D), 1D);
u_2451 = ((dir_2422 > 0D) ? ((cu_2450 + 1D) / 2D) : ((1D - cu_2450) / 2D));
X_2448 = Call(lerp_15, V.Undef, X_2448, Add(cx_2423, ((V)(((dir_2422 * ((-0.8) + (u_2451 * 1.4))) * r_2425)))), ((V)(qz_1123)));
Y_2449 = H2452(Y_2449, (cy_2424 + (((Sign(dy_2446) * (1D - u_2451)) * 0.6) * r_2425)), qz_1123);
}
return CallT(face_2427, V.Undef, X_2448, ((V)(Y_2449)));
return default;
}, 2, "", true));
Call(set_1105, V.Undef, GetC(o_2426, "e", ref _ic2434[1292]), ((V)("d")), eD_2430);
Call(set_1105, V.Undef, GetC(o_2426, "clip", ref _ic2434[1293]), ((V)("d")), eD_2430);
Call(set_1105, V.Undef, GetC(o_2426, "e", ref _ic2434[1294]), ((V)("stroke-width")), ((V)(H423((1.3 * Max(H417(((c_2421 - 0.5) / 0.45)), H417(((h_1122 - 0.5) / 0.45)), H417((qz_1123 * 1.6))))))));
ha_2431 = (((1D - H417(((c_2421 - 0.4) / 0.25))) * (1D - H417(((h_1122 - 0.12) / 0.3)))) * (1D - H417((qz_1123 * 2.5))));
hk_2432 = (ws_1121 * (1D + (ty_1125 * 0.4)));
hd_2433 = ((c_2421 * r_2425) * 0.7);
Call(set_1105, V.Undef, GetC(o_2426, "h1", ref _ic2434[1295]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, ((V)((ToNum(cx_2423) - (1.7 * ws_1121)))), ((V)(((cy_2424 - (1.9 * ws_1121)) + hd_2433))), ((V)((1.8 * hk_2432))), ((V)((1.8 * hk_2432))), ((V)(0D)), ((V)(6D))), face_2427));
Call(set_1105, V.Undef, GetC(o_2426, "h2", ref _ic2434[1296]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2423, ((V)((1.8 * ws_1121)))), ((V)((cy_2424 + (1.6 * ws_1121)))), ((V)((0.7 * hk_2432))), ((V)((0.7 * hk_2432))), ((V)(0D)), ((V)(6D))), face_2427));
Call(set_1105, V.Undef, GetC(o_2426, "tp", ref _ic2434[1297]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, cx_2423, ((V)((cy_2424 + (r_2425 * 0.8)))), ((V)(r_2425)), ((V)((r_2425 * 0.42))), ((V)(0D)), ((V)(8D))), face_2427));
Call(set_1105, V.Undef, GetC(o_2426, "tp", ref _ic2434[1298]), ((V)("opacity")), ((V)(H423((((ty_1125 * 0.85) * (1D - qz_1123)) * (1D - H417((c_2421 * 1.5))))))));
Call(set_1105, V.Undef, GetC(o_2426, "h1", ref _ic2434[1299]), ((V)("opacity")), ((V)(H423(ha_2431))));
Call(set_1105, V.Undef, GetC(o_2426, "h2", ref _ic2434[1300]), ((V)("opacity")), ((V)(H423((ha_2431 * 0.9)))));
Call(set_1105, V.Undef, GetC(o_2426, "g", ref _ic2434[1301]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1097, V.Undef, cx_2423, ((V)(cy_2424))))))));
PushC(GetC(I_1043, "eyeW", ref _ic2434[1302]), ref _mc2456[182], Call(face_2427, V.Undef, cx_2423, ((V)(cy_2424))));
SetK(GetC(I_1043, "W", ref _ic2434[1303]), ((V)((Truthy(i_2414) ? "eyeR" : "eyeL"))), Call(face_2427, V.Undef, cx_2423, ((V)(cy_2424))));
return default;
}, 2, "", true));
{
V MX0_2457 = default;
V MY0_2458 = default;
V MH0_2459 = default;
V mk0_2460 = default;
double op_2461 = 0;
double fr_2462 = 0;
double mw_2463 = 0;
double hw_2464 = 0;
V y0_2465 = default;
double d_2466 = 0;
double ym_2467 = 0;
V lip_2468 = default;
V mv_2469 = default;
double tg_2470 = 0;
{ V _t2471 = (GetC(D_1046, "mouth", ref _ic1131[1305]) is var _t2472 && Truthy(_t2472) ? _t2472 : Arr(((V)(50D)), ((V)(58D)), ((V)(3.5))));
{ V _t2473 = ListOf(_t2471);
{ V _t2474 = GetIdx(_t2473, 0D);
MX0_2457 = _t2474; }
{ V _t2475 = GetIdx(_t2473, 1D);
MY0_2458 = _t2475; }
{ V _t2476 = GetIdx(_t2473, 2D);
MH0_2459 = _t2476; }
} }
mk0_2460 = (!GetC(D_1046, "mouthD", ref _ic1131[1307]).IsNullish ? GetC(D_1046, "mouthD", ref _ic1131[1306]) : ((V)((ToNum(MH0_2459) / 3.5))));
op_2461 = H419(ToNum(GetC(P_1044, "open", ref _ic1131[1308])), 0D, 1D);
fr_2462 = H419(ToNum(GetC(P_1044, "frown", ref _ic1131[1309])), 0D, 1D);
mw_2463 = (ToNum(GetC(P_1044, "mw", ref _ic1131[1310])) * (1D + (sm_1116 * 0.12)));
hw_2464 = ((ToNum(MH0_2459) * mw_2463) * (1D + (op_2461 * 0.3)));
y0_2465 = Add(MY0_2458, ((V)(((((-sm_1116) * 0.5) + (fr_2462 * 1.3)) * ToNum(mk0_2460)))));
d_2466 = ((((2.3 * (1D + (sm_1116 * 0.45))) - (fr_2462 * 4D)) * (1D - (op_2461 * 0.55))) * ToNum(mk0_2460));
ym_2467 = (ToNum(MY0_2458) - ((fr_2462 * 0.2) * ToNum(mk0_2460)));
lip_2468 = ((V)((Truthy(GetC(D_1046, "mouthOne", ref _ic1131[1311])) ? JsStrBuf.Begin().S("M").N(H423((ToNum(MX0_2457) - hw_2464))).S(" ").N(H423(ToNum(y0_2465))).S(" Q").N(H423(ToNum(MX0_2457))).S(" ").N(H423(ToNum(Add(y0_2465, ((V)((d_2466 * 2.2))))))).S(" ").N(H423(ToNum(Add(MX0_2457, ((V)(hw_2464)))))).S(" ").N(H423(ToNum(y0_2465))).End() : JsStrBuf.Begin().S("M").N(H423((ToNum(MX0_2457) - hw_2464))).S(" ").N(H423(ToNum(y0_2465))).S(" Q").N(H423((ToNum(MX0_2457) - (hw_2464 / 2D)))).S(" ").N(H423(ToNum(Add(y0_2465, ((V)(d_2466)))))).S(" ").N(H423(ToNum(MX0_2457))).S(" ").N(H423(ym_2467)).S(" Q").N(H423(ToNum(Add(MX0_2457, ((V)((hw_2464 / 2D))))))).S(" ").N(H423((ym_2467 + d_2466))).S(" ").N(H423(ToNum(Add(MX0_2457, ((V)(hw_2464)))))).S(" ").N(H423(ToNum(y0_2465))).End())));
mv_2469 = Call(zc_1097, V.Undef, MX0_2457, MY0_2458);
Call(set_1105, V.Undef, GetC(E_1048, "mouth", ref _ic1131[1312]), ((V)("d")), Call(toD_32, V.Undef, Call(parsePath_26, V.Undef, lip_2468), face_1093));
Call(set_1105, V.Undef, GetC(E_1048, "mouth", ref _ic1131[1313]), ((V)("opacity")), ((V)(H423(ToNum(mv_2469)))));
if ((op_2461 > 0.03)) {
Call(set_1105, V.Undef, GetC(E_1048, "mopen", ref _ic1131[1314]), ((V)("d")), Call(toD_32, V.Undef, Call(parsePath_26, V.Undef, ((V)(JsStrBuf.Begin().V(lip_2468).S(" C").N(H423(ToNum(Add(MX0_2457, ((V)(hw_2464)))))).S(" ").N(H423(ToNum(Add(y0_2465, ((V)(((op_2461 * 8D) * ToNum(mk0_2460)))))))).S(" ").N(H423((ToNum(MX0_2457) - hw_2464))).S(" ").N(H423(ToNum(Add(y0_2465, ((V)(((op_2461 * 8D) * ToNum(mk0_2460)))))))).S(" ").N(H423((ToNum(MX0_2457) - hw_2464))).S(" ").N(H423(ToNum(y0_2465))).S("Z").End()))), face_1093));
Call(set_1105, V.Undef, GetC(E_1048, "tongue", ref _ic1131[1315]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, MX0_2457, Add(y0_2465, ((V)(((op_2461 * 4.2) * ToNum(mk0_2460))))), ((V)((((2.3 * op_2461) * mw_2463) * ToNum(mk0_2460)))), ((V)(((1.4 * op_2461) * ToNum(mk0_2460)))), ((V)(0D)), ((V)(8D))), face_1093));
Call(set_1105, V.Undef, GetC(E_1048, "mopen", ref _ic1131[1316]), ((V)("opacity")), ((V)(H423(ToNum(mv_2469)))));
Call(set_1105, V.Undef, GetC(E_1048, "tongue", ref _ic1131[1317]), ((V)("opacity")), ((V)(H423(ToNum(mv_2469)))));
} else {
Call(set_1105, V.Undef, GetC(E_1048, "mopen", ref _ic1131[1318]), ((V)("opacity")), ((V)(0D)));
Call(set_1105, V.Undef, GetC(E_1048, "tongue", ref _ic1131[1319]), ((V)("opacity")), ((V)(0D)));
}
tg_2470 = H419(ToNum(GetC(P_1044, "tongue", ref _ic1131[1320])), 0D, 1D);
Call(set_1105, V.Undef, GetC(E_1048, "tout", ref _ic1131[1321]), ((V)("opacity")), ((V)(H423((ToNum(mv_2469) * H417((tg_2470 * 3D)))))));
if ((tg_2470 > 0.02)) {
Call(set_1105, V.Undef, GetC(E_1048, "tout", ref _ic1131[1322]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, MX0_2457, Add(y0_2465, ((V)(((1.3 + (tg_2470 * 1.9)) * ToNum(mk0_2460))))), ((V)(((2.2 * (1D + (tg_2470 * 0.15))) * ToNum(mk0_2460)))), ((V)(((1D + (tg_2470 * 1.7)) * ToNum(mk0_2460)))), ((V)(0D)), ((V)(8D))), face_1093));
}
}
{
V M0_2477 = default;
V N0_2478 = default;
M0_2477 = (GetC(D_1046, "mouth", ref _ic1131[1323]) is var _t2479 && Truthy(_t2479) ? _t2479 : Arr(((V)(50D)), ((V)(58D))));
N0_2478 = (GetC(D_1046, "nose", ref _ic1131[1324]) is var _t2480 && Truthy(_t2480) ? _t2480 : Arr(((V)(50D)), ((V)(54D))));
SetC(GetC(I_1043, "W", ref _ic1131[1325]), "mouth", Call(face_1093, V.Undef, GetI(M0_2477, 0), GetI(M0_2477, 1)), ref _ic1131[1326]);
if (!(Truthy(GetC(D_1046, "snout", ref _ic1131[1327])))) {
SetC(GetC(I_1043, "W", ref _ic1131[1328]), "nose", Call(face_1093, V.Undef, GetI(N0_2478, 0), GetI(N0_2478, 1)), ref _ic1131[1329]);
}
}
SetC(GetC(I_1043, "W", ref _ic1131[1330]), "body", Call(glob_1083, V.Undef, ((V)(50D)), ((V)(78D))), ref _ic1131[1331]);
SetC(GetC(I_1043, "W", ref _ic1131[1332]), "belly", Call(glob_1083, V.Undef, ((V)(50D)), ((V)(83D))), ref _ic1131[1333]);
SetC(GetC(I_1043, "W", ref _ic1131[1334]), "sideL", Call(glob_1083, V.Undef, ((V)(30D)), ((V)(78D))), ref _ic1131[1335]);
SetC(GetC(I_1043, "W", ref _ic1131[1336]), "sideR", Call(glob_1083, V.Undef, ((V)(70D)), ((V)(78D))), ref _ic1131[1337]);
wk_1126 = H419(ToNum((GetC(P_1044, "wsk", ref _ic1131[1338]) is var _t2481 && Truthy(_t2481) ? _t2481 : ((V)(0D)))), 0D, 1D);
wFold_1127 = Fn((V _arrowThis2490, int _argc2482, V w_2488, V sg_2489, V _a2486, V _a2487, V[] _rest2483) => {
MC[] _mc2521 = _mc;
IC[] _ic2496 = _ic;
V r0_2491 = default;
double a_2492 = 0;
double ca_2493 = 0;
double sa_2494 = 0;
double k_2495 = 0;
r0_2491 = GetI(GetC(GetI(w_2488, 0), "p", ref _ic2496[1339]), 0);
a_2492 = ((0.34 * wk_1126) * ToNum(sg_2489));
ca_2493 = FdLibm.Cos(a_2492);
sa_2494 = FdLibm.Sin(a_2492);
k_2495 = (1D - (0.5 * wk_1126));
return InvokeC(w_2488, "map", ref _mc2521[185], Fn((V _arrowThis2504, int _argc2497, V g_2503, V _a2500, V _a2501, V _a2502, V[] _rest2498) => {
MC[] _mc2520 = _mc;
IC[] _ic2505 = _ic;
return (SEqS(GetC(g_2503, "c", ref _ic2505[1342]), "Z") ? g_2503 : Lit(ref _sh[20], _ln[20], GetC(g_2503, "c", ref _ic2505[1340]), InvokeC(GetC(g_2503, "p", ref _ic2505[1341]), "map", ref _mc2520[184], FnTup((V _arrowThis2517, int _argc2506, V _a2508, V _a2509, V _a2510, V _a2511, V[] _rest2507) => {
double dx_2518 = 0;
double dy_2519 = 0;
V x_2514 = default;
V y_2516 = default;
{ V _t2512 = ListOf(_a2508);
{ V _t2513 = GetIdx(_t2512, 0D);
x_2514 = _t2513; }
{ V _t2515 = GetIdx(_t2512, 1D);
y_2516 = _t2515; }
}
dx_2518 = ((ToNum(x_2514) - ToNum(GetI(r0_2491, 0))) * k_2495);
dy_2519 = ((ToNum(y_2516) - ToNum(GetI(r0_2491, 1))) * k_2495);
return new Tup(((V)((ToNum(Add(GetI(r0_2491, 0), ((V)((dx_2518 * ca_2493))))) - (dy_2519 * sa_2494)))), Add(Add(GetI(r0_2491, 1), ((V)((dx_2518 * sa_2494)))), ((V)((dy_2519 * ca_2493)))));
return default;
}, 1, "", true))));
}, 1, "", true));
return default;
}, 2, "", true);
InvokeC(GetC(R_1047, "wh", ref _ic1131[1345]), "forEach", ref _mc1364[186], Fn((V _arrowThis2530, int _argc2522, V w_2528, V i_2529, V _a2526, V _a2527, V[] _rest2523) => {
IC[] _ic2533 = _ic;
double sd_2531 = 0;
double far_2532 = 0;
sd_2531 = (LtN(i_2529, 2D) ? (-1D) : 1D);
far_2532 = (1D - H417((((syh_1069 * sd_2531) - 0.06) / 0.22)));
Call(set_1105, V.Undef, GetK(GetC(E_1048, "wh", ref _ic2533[1343]), i_2529), ((V)("d")), Call(toD_32, V.Undef, ((wk_1126 > 0.01) ? Call(wFold_1127, V.Undef, w_2528, ((V)(((SEqN(i_2529, 0D) || SEqN(i_2529, 3D)) ? 1D : (-1D))))) : w_2528), face_1093));
Call(set_1105, V.Undef, GetK(GetC(E_1048, "wh", ref _ic2533[1344]), i_2529), ((V)("opacity")), ((V)(H423(((0.8 * ToNum(Call(zc_1097, V.Undef, ((V)((LtN(i_2529, 2D) ? 36D : 64D))), ((V)(56D))))) * far_2532)))));
return default;
}, 2, "", true));
if (Truthy((GetC(E_1048, "spots3", ref _ic1131[1346]) is var _t2534 && !Truthy(_t2534) ? _t2534 : GetC(D_1046, "body3", ref _ic1131[1347])))) {
V bx_2535 = default;
V by_2536 = default;
V bz_2537 = default;
V brx_2538 = default;
V bry_2539 = default;
V brz_2540 = default;
double t3_2541 = 0;
double c3_2542 = 0;
double s3_2543 = 0;
JsStrBuf dd_2544 = null;
{ V _t2545 = GetC(GetC(D_1046, "body3", ref _ic1131[1348]), "c", ref _ic1131[1349]);
{ V _t2546 = ListOf(_t2545);
{ V _t2547 = GetIdx(_t2546, 0D);
bx_2535 = _t2547; }
{ V _t2548 = GetIdx(_t2546, 1D);
by_2536 = _t2548; }
{ V _t2549 = GetIdx(_t2546, 2D);
bz_2537 = _t2549; }
} }
{ V _t2550 = GetC(GetC(D_1046, "body3", ref _ic1131[1350]), "r", ref _ic1131[1351]);
{ V _t2551 = ListOf(_t2550);
{ V _t2552 = GetIdx(_t2551, 0D);
brx_2538 = _t2552; }
{ V _t2553 = GetIdx(_t2551, 1D);
bry_2539 = _t2553; }
{ V _t2554 = GetIdx(_t2551, 2D);
brz_2540 = _t2554; }
} }
t3_2541 = (ToNum((GetC(GetC(D_1046, "body3", ref _ic1131[1352]), "tilt", ref _ic1131[1353]) is var _t2555 && Truthy(_t2555) ? _t2555 : ((V)(0D)))) * D2R_11);
c3_2542 = FdLibm.Cos(t3_2541);
s3_2543 = FdLibm.Sin(t3_2541);
dd_2544 = new JsStrBuf("");
InvokeC(GetC(GetC(D_1046, "spots3", ref _ic1131[1354]), "pts", ref _ic1131[1355]), "forEach", ref _mc1364[188], Fn((V _arrowThis2569, int _argc2556, V _a2558, V _a2559, V _a2560, V _a2561, V[] _rest2557) => {
MC[] _mc2602 = _mc;
double A_2570 = 0;
double B_2571 = 0;
double lx_2572 = 0;
double ly_2573 = 0;
double lz_2574 = 0;
double X_2575 = 0;
double Y_2576 = 0;
double Z_2577 = 0;
double nlx_2578 = 0;
double nly_2579 = 0;
double nlz_2580 = 0;
double NX_2581 = 0;
double NY_2582 = 0;
double NZ_2583 = 0;
V NL_2584 = default;
double fz_2585 = 0;
double sx_2586 = 0;
V sy_2587 = default;
double nxs_2588 = 0;
double nys_2589 = 0;
V nl_2590 = default;
double ux_2591 = 0;
double uy_2592 = 0;
double mn_2593 = 0;
V pts_2594 = default;
V a_2564 = default;
V b_2566 = default;
V r_2568 = default;
{ V _t2562 = ListOf(_a2558);
{ V _t2563 = GetIdx(_t2562, 0D);
a_2564 = _t2563; }
{ V _t2565 = GetIdx(_t2562, 1D);
b_2566 = _t2565; }
{ V _t2567 = GetIdx(_t2562, 2D);
r_2568 = _t2567; }
}
A_2570 = (ToNum(a_2564) * D2R_11);
B_2571 = (ToNum(b_2566) * D2R_11);
lx_2572 = ((ToNum(brx_2538) * FdLibm.Cos(B_2571)) * FdLibm.Sin(A_2570));
ly_2573 = ((-ToNum(bry_2539)) * FdLibm.Sin(B_2571));
lz_2574 = ((ToNum(brz_2540) * FdLibm.Cos(B_2571)) * FdLibm.Cos(A_2570));
X_2575 = lx_2572;
Y_2576 = ((ly_2573 * c3_2542) - (lz_2574 * s3_2543));
Z_2577 = ((ly_2573 * s3_2543) + (lz_2574 * c3_2542));
nlx_2578 = (lx_2572 / (ToNum(brx_2538) * ToNum(brx_2538)));
nly_2579 = (ly_2573 / (ToNum(bry_2539) * ToNum(bry_2539)));
nlz_2580 = (lz_2574 / (ToNum(brz_2540) * ToNum(brz_2540)));
NX_2581 = nlx_2578;
NY_2582 = ((nly_2579 * c3_2542) - (nlz_2580 * s3_2543));
NZ_2583 = ((nly_2579 * s3_2543) + (nlz_2580 * c3_2542));
NL_2584 = (((V)(Hypot(NX_2581, NY_2582, NZ_2583))) is var _t2595 && Truthy(_t2595) ? _t2595 : ((V)(1D)));
fz_2585 = ((((-NX_2581) * syb_1067) + (NZ_2583 * cyb_1066)) / ToNum(NL_2584));
if ((fz_2585 < 0.06)) {
return default;
}
sx_2586 = ((50D + ((ToNum(Add(bx_2535, ((V)(X_2575)))) - 50D) * cyb_1066)) + (ToNum(Add(bz_2537, ((V)(Z_2577)))) * syb_1067));
sy_2587 = Add(by_2536, ((V)(Y_2576)));
nxs_2588 = ((NX_2581 * cyb_1066) + (NZ_2583 * syb_1067));
nys_2589 = NY_2582;
nl_2590 = (((V)(Hypot(nxs_2588, nys_2589))) is var _t2596 && Truthy(_t2596) ? _t2596 : ((V)(1D)));
ux_2591 = (nxs_2588 / ToNum(nl_2590));
uy_2592 = (nys_2589 / ToNum(nl_2590));
mn_2593 = (ToNum(r_2568) * fz_2585);
pts_2594 = Arr();
{
double k_2597 = 0;
k_2597 = 0D;
while (true) {
if (!((k_2597 < 10D))) break;
double t_2599 = 0;
double c_2600 = 0;
double s_2601 = 0;
t_2599 = ((k_2597 / 10D) * TAU_12);
c_2600 = FdLibm.Cos(t_2599);
s_2601 = FdLibm.Sin(t_2599);
PushC(pts_2594, ref _mc2602[187], Call(glob_1083, V.Undef, ((V)(((sx_2586 - ((uy_2592 * ToNum(r_2568)) * c_2600)) + ((ux_2591 * mn_2593) * s_2601)))), Add(Add(sy_2587, ((V)(((ux_2591 * ToNum(r_2568)) * c_2600)))), ((V)(((uy_2592 * mn_2593) * s_2601))))));
k_2597++;
}
}
dd_2544.V(Call(closedD_36, V.Undef, pts_2594));
return default;
}, 1, "", true));
Call(set_1105, V.Undef, GetC(E_1048, "spots3", ref _ic1131[1356]), ((V)("d")), (((V)(dd_2544.Str)) is var _t2603 && Truthy(_t2603) ? _t2603 : ((V)("M0 0"))));
}
if (Truthy(((GetC(E_1048, "belly", ref _ic1131[1357]) is var _t2604 && !Truthy(_t2604) ? _t2604 : GetC(D_1046, "body3", ref _ic1131[1358])) is var _t2605 && !Truthy(_t2605) ? _t2605 : GetC(D_1046, "belly", ref _ic1131[1359])))) {
V bx_2606 = default;
V by_2607 = default;
V bz_2608 = default;
V brx_2609 = default;
V bry_2610 = default;
V brz_2611 = default;
V bf_2612 = default;
{ V _t2613 = GetC(GetC(D_1046, "body3", ref _ic1131[1360]), "c", ref _ic1131[1361]);
{ V _t2614 = ListOf(_t2613);
{ V _t2615 = GetIdx(_t2614, 0D);
bx_2606 = _t2615; }
{ V _t2616 = GetIdx(_t2614, 1D);
by_2607 = _t2616; }
{ V _t2617 = GetIdx(_t2614, 2D);
bz_2608 = _t2617; }
} }
{ V _t2618 = GetC(GetC(D_1046, "body3", ref _ic1131[1362]), "r", ref _ic1131[1363]);
{ V _t2619 = ListOf(_t2618);
{ V _t2620 = GetIdx(_t2619, 0D);
brx_2609 = _t2620; }
{ V _t2621 = GetIdx(_t2619, 1D);
bry_2610 = _t2621; }
{ V _t2622 = GetIdx(_t2619, 2D);
brz_2611 = _t2622; }
} }
bf_2612 = FnTup((V _arrowThis2631, int _argc2623, V x_2629, V y_2630, V _a2627, V _a2628, V[] _rest2624) => {
double dx_2632 = 0;
double v_2633 = 0;
double cw_2634 = 0;
double w_2635 = 0;
double dd_2636 = 0;
double q_2637 = 0;
V z_2638 = default;
double rim_2639 = 0;
double Xc_2640 = 0;
dx_2632 = (ToNum(x_2629) - ToNum(bx_2606));
v_2633 = H419(((ToNum(y_2630) - ToNum(by_2607)) / ToNum(bry_2610)), (-0.98), 0.98);
cw_2634 = System.Math.Sqrt((1D - (v_2633 * v_2633)));
w_2635 = (ToNum(brx_2609) * cw_2634);
dd_2636 = (ToNum(brz_2611) * cw_2634);
q_2637 = (1D - ((dx_2632 / w_2635) * (dx_2632 / w_2635)));
z_2638 = Add(bz_2608, ((V)((dd_2636 * System.Math.Sqrt(Max(0D, q_2637))))));
rim_2639 = Hypot((w_2635 * cyb_1066), (dd_2636 * syb_1067));
Xc_2640 = (ToNum(bz_2608) * syb_1067);
return CallT(glob_1083, V.Undef, ((V)((50D + H419(((dx_2632 * cyb_1066) + (ToNum(z_2638) * syb_1067)), (Xc_2640 - rim_2639), (Xc_2640 + rim_2639))))), y_2630);
return default;
}, 2, "", true);
Call(set_1105, V.Undef, GetC(E_1048, "belly", ref _ic1131[1364]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC((GetC(R_1047, "bellyP", ref _ic1131[1365]) is var _t2649 && Truthy(_t2649) ? _t2649 : SetC(R_1047, "bellyP", InvokeC(Call(flat_34, V.Undef, GetC(R_1047, "belly", ref _ic1131[1366]), ((V)(4D))), "slice", ref _mc1364[189], ((V)(0D)), ((V)((-1D)))), ref _ic1131[1367])), "map", ref _mc1364[190], FnTup((V _arrowThis2648, int _argc2641, V p_2647, V _a2644, V _a2645, V _a2646, V[] _rest2642) => {
return CallT(bf_2612, V.Undef, GetI(p_2647, 0), GetI(p_2647, 1));
}, 1, "", true))));
Call(set_1105, V.Undef, GetC(E_1048, "belly", ref _ic1131[1368]), ((V)("opacity")), ((V)(H423(H417(((cyb_1066 - 0.15) / 0.45))))));
} else {
if (Truthy(GetC(E_1048, "belly", ref _ic1131[1369]))) {
if (Truthy((GetC(D_1046, "bellyTurn", ref _ic1131[1370]) is var _t2650 && !Truthy(_t2650) ? _t2650 : GetC(D_1046, "belly", ref _ic1131[1371])))) {
V BX_2651 = default;
V BY_2652 = default;
V BW_2653 = default;
V BH_2654 = default;
V bf_2655 = default;
{ V _t2656 = GetC(D_1046, "body", ref _ic1131[1372]);
{ V _t2657 = ListOf(_t2656);
{ V _t2658 = GetIdx(_t2657, 0D);
BX_2651 = _t2658; }
{ V _t2659 = GetIdx(_t2657, 1D);
BY_2652 = _t2659; }
{ V _t2660 = GetIdx(_t2657, 2D);
BW_2653 = _t2660; }
{ V _t2661 = GetIdx(_t2657, 3D);
BH_2654 = _t2661; }
} }
bf_2655 = FnTup((V _arrowThis2670, int _argc2662, V x_2668, V y_2669, V _a2666, V _a2667, V[] _rest2663) => {
double dx_2671 = 0;
double v_2672 = 0;
double w_2673 = 0;
double wc_2674 = 0;
double q_2675 = 0;
double z_2676 = 0;
double X_2677 = 0;
dx_2671 = (ToNum(x_2668) - ToNum(BX_2651));
v_2672 = H419(((ToNum(y_2669) - ToNum(BY_2652)) / ToNum(BH_2654)), (-1D), 1D);
w_2673 = (ToNum(BW_2653) * System.Math.Sqrt((1D - (v_2672 * v_2672))));
wc_2674 = (ToNum(BW_2653) * System.Math.Sqrt((1D - ((v_2672 * v_2672) * 0.36))));
q_2675 = ((wc_2674 * wc_2674) - (dx_2671 * dx_2671));
z_2676 = ((q_2675 > 0D) ? System.Math.Sqrt(q_2675) : 0D);
X_2677 = ((dx_2671 * cyb_1066) + (z_2676 * syb_1067));
if (((((-dx_2671) * syb_1067) + (z_2676 * cyb_1066)) < 0D)) {
X_2677 = (((X_2677 < 0D) ? (-1D) : 1D) * wc_2674);
}
return CallT(glob_1083, V.Undef, Add(BX_2651, ((V)(H419(X_2677, (-w_2673), w_2673)))), y_2669);
return default;
}, 2, "", true);
Call(set_1105, V.Undef, GetC(E_1048, "belly", ref _ic1131[1373]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC((GetC(R_1047, "bellyP", ref _ic1131[1374]) is var _t2686 && Truthy(_t2686) ? _t2686 : SetC(R_1047, "bellyP", InvokeC(Call(flat_34, V.Undef, GetC(R_1047, "belly", ref _ic1131[1375]), ((V)(4D))), "slice", ref _mc1364[191], ((V)(0D)), ((V)((-1D)))), ref _ic1131[1376])), "map", ref _mc1364[192], FnTup((V _arrowThis2685, int _argc2678, V p_2684, V _a2681, V _a2682, V _a2683, V[] _rest2679) => {
return CallT(bf_2655, V.Undef, GetI(p_2684, 0), GetI(p_2684, 1));
}, 1, "", true))));
Call(set_1105, V.Undef, GetC(E_1048, "belly", ref _ic1131[1377]), ((V)("opacity")), ((V)(H423(H417(((cyb_1066 + 0.3) / 0.4))))));
} else {
Call(set_1105, V.Undef, GetC(E_1048, "belly", ref _ic1131[1378]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1047, "belly", ref _ic1131[1379]), glob_1083));
}
}
}
if (Truthy(GetC(E_1048, "coat", ref _ic1131[1380]))) {
V K_2687 = default;
V ed_2688 = default;
V ld_2689 = default;
V p2s_2690 = default;
double br_2691 = 0;
V LA_2692 = default;
double gl_2693 = 0;
V PJ_2694 = default;
V SM2_2695 = default;
JsStrBuf mB_2696 = null;
JsStrBuf mBF_2697 = null;
JsStrBuf mHF_2698 = null;
V LS_2699 = default;
V cS_2700 = default;
V f_2701 = default;
V put_2702 = default;
K_2687 = GetC(R_1047, "coat", ref _ic1131[1381]);
ed_2688 = (GetC(I_1043, "ed", ref _ic1131[1382]) is var _t2703 && Truthy(_t2703) ? _t2703 : ((V)(0D)));
ld_2689 = (GetC(I_1043, "ld", ref _ic1131[1383]) is var _t2704 && Truthy(_t2704) ? _t2704 : ((V)(0D)));
p2s_2690 = Fn((V _arrowThis2712, int _argc2705, V q_2711, V _a2708, V _a2709, V _a2710, V[] _rest2706) => {
return ((V)(JsStrBuf.Begin().N(H423(ToNum(GetI(q_2711, 0)))).S(" ").N(H423(ToNum(GetI(q_2711, 1)))).End()));
}, 1, "", true);
br_2691 = H419(Max(ToNum((GetC(P_1044, "bristle", ref _ic1131[1384]) is var _t2713 && Truthy(_t2713) ? _t2713 : ((V)(0D)))), (H419(ToNum(GetC(P_1044, "wide", ref _ic1131[1385])), 0D, 1D) * 0.85), (H417((((-ToNum(GetC(P_1044, "pitch", ref _ic1131[1386]))) - 0.3) / 0.25)) * H417(((sq_1077 - 0.08) / 0.06)))), 0D, 1D);
LA_2692 = InvokeC(GetC(K_2687, "lay", ref _ic1131[1388]), "map", ref _mc1364[193], Fn((V _arrowThis2722, int _argc2714, V v_2720, V j_2721, V _a2718, V _a2719, V[] _rest2715) => {
IC[] _ic2723 = _ic;
return Add(v_2720, ((V)(((ToNum(GetK(GetC(K_2687, "layUp", ref _ic2723[1387]), j_2721)) - ToNum(v_2720)) * br_2691))));
}, 2, "", true));
gl_2693 = (1D + (br_2691 * 0.22));
PJ_2694 = FnTup((V _arrowThis2732, int _argc2724, V p_2730, V w_2731, V _a2728, V _a2729, V[] _rest2725) => {
V B_2733 = default;
V zb_2734 = default;
V A_2735 = default;
V za_2736 = default;
B_2733 = Call(byw_1103, V.Undef, GetI(p_2730, 0), GetI(p_2730, 1), GetI(p_2730, 2));
zb_2734 = Call(bywZ_1104, V.Undef, GetI(p_2730, 0), GetI(p_2730, 2));
if (LeN(w_2731, 0.002)) {
return new Tup(B_2733, zb_2734);
}
A_2735 = Call(sph_1091, V.Undef, GetI(p_2730, 0), GetI(p_2730, 1), GetI(p_2730, 2));
za_2736 = Call(sphZ_1092, V.Undef, GetI(p_2730, 0), GetI(p_2730, 1), GetI(p_2730, 2));
if (GeN(w_2731, 0.998)) {
return new Tup(A_2735, za_2736);
}
return new Tup(Arr(Add(GetI(B_2733, 0), ((V)(((ToNum(GetI(A_2735, 0)) - ToNum(GetI(B_2733, 0))) * ToNum(w_2731))))), Add(GetI(B_2733, 1), ((V)(((ToNum(GetI(A_2735, 1)) - ToNum(GetI(B_2733, 1))) * ToNum(w_2731)))))), Add(zb_2734, ((V)(((ToNum(za_2736) - ToNum(zb_2734)) * ToNum(w_2731))))));
return default;
}, 2, "", true);
SM2_2695 = InvokeC(GetC(K_2687, "mesh", ref _ic1131[1392]), "map", ref _mc1364[195], Fn((V _arrowThis2744, int _argc2737, V row_2743, V _a2740, V _a2741, V _a2742, V[] _rest2738) => {
MC[] _mc2757 = _mc;
return InvokeC(row_2743, "map", ref _mc2757[194], Fn((V _arrowThis2752, int _argc2745, V v_2751, V _a2748, V _a2749, V _a2750, V[] _rest2746) => {
IC[] _ic2756 = _ic;
V q_2753 = default;
V z_2754 = default;
{ Tup _t2755 = CallT(PJ_2694, V.Undef, GetC(v_2751, "p", ref _ic2756[1389]), GetC(v_2751, "w", ref _ic2756[1390])).Listed();
q_2753 = _t2755.Get(0);
z_2754 = _t2755.Get(1);
}
return Lit(ref _sh[21], _ln[21], q_2753, z_2754, GetC(v_2751, "w", ref _ic2756[1391]));
return default;
}, 1, "", true));
}, 1, "", true));
mB_2696 = JsStrBuf.Local("");
mBF_2697 = JsStrBuf.Local("");
mHF_2698 = JsStrBuf.Local("");
{
double r_2758 = 0;
r_2758 = 0D;
while (true) {
if (!((r_2758 < (ToNum(GetLen(SM2_2695)) - 1D)))) break;
{
double i_2760 = 0;
i_2760 = 0D;
while (true) {
if (!(Lt(((V)(i_2760)), GetLen(GetIdx(SM2_2695, r_2758))))) break;
double i2_2762 = 0;
V c_2763 = default;
V w_2764 = default;
double ar_2765 = 0;
V d_2766 = default;
i2_2762 = ((i_2760 + 1D) % ToNum(GetLen(GetIdx(SM2_2695, r_2758))));
c_2763 = Arr(GetIdx(GetIdx(SM2_2695, r_2758), i_2760), GetIdx(GetIdx(SM2_2695, r_2758), i2_2762), GetIdx(GetIdx(SM2_2695, (r_2758 + 1D)), i2_2762), GetIdx(GetIdx(SM2_2695, (r_2758 + 1D)), i_2760));
w_2764 = InvokeC(c_2763, "map", ref _mc1364[196], Fn((V _arrowThis2774, int _argc2767, V o_2773, V _a2770, V _a2771, V _a2772, V[] _rest2768) => {
IC[] _ic2775 = _ic;
return GetC(o_2773, "q", ref _ic2775[1393]);
}, 1, "", true));
ar_2765 = 0D;
{
double k_2776 = 0;
k_2776 = 0D;
while (true) {
if (!((k_2776 < 4D))) break;
V A_2778 = default;
V B_2779 = default;
A_2778 = GetIdx(w_2764, k_2776);
B_2779 = GetIdx(w_2764, ((k_2776 + 1D) % 4D));
ar_2765 = (ar_2765 + ((ToNum(GetI(A_2778, 0)) * ToNum(GetI(B_2779, 1))) - (ToNum(GetI(B_2779, 0)) * ToNum(GetI(A_2778, 1)))));
k_2776++;
}
}
if ((ar_2765 < 0D)) {
InvokeC(w_2764, "reverse", ref _mc1364[197]);
}
d_2766 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2764, "map", ref _mc1364[198], p2s_2690), "join", ref _mc1364[199], ((V)(" L")))).S("Z").End()));
if (((ToNum(Add(Add(Add(GetC(GetI(c_2763, 0), "z", ref _ic1131[1394]), GetC(GetI(c_2763, 1), "z", ref _ic1131[1395])), GetC(GetI(c_2763, 2), "z", ref _ic1131[1396])), GetC(GetI(c_2763, 3), "z", ref _ic1131[1397]))) / 4D) > 0D)) {
if (((ToNum(Add(Add(Add(GetC(GetI(c_2763, 0), "w", ref _ic1131[1398]), GetC(GetI(c_2763, 1), "w", ref _ic1131[1399])), GetC(GetI(c_2763, 2), "w", ref _ic1131[1400])), GetC(GetI(c_2763, 3), "w", ref _ic1131[1401]))) / 4D) > 0.5)) {
mHF_2698.V(d_2766);
} else {
mBF_2697.V(d_2766);
}
} else {
mB_2696.V(d_2766);
}
i_2760++;
}
}
r_2758++;
}
}
LS_2699 = Lit(ref _sh[22], _ln[22], Arr(), Arr(), Arr());
cS_2700 = CallT(PJ_2694, V.Undef, Arr(((V)(50D)), ((V)(62D)), ((V)(0D))), ((V)(0.5))).Get(0);
f_2701 = GetC(K_2687, "tipF", ref _ic1131[1402]);
InvokeC(GetC(K_2687, "sp", ref _ic1131[1415]), "forEach", ref _mc1364[203], Fn((V _arrowThis2787, int _argc2780, V s_2786, V _a2783, V _a2784, V _a2785, V[] _rest2781) => {
MC[] _mc2820 = _mc;
IC[] _ic2810 = _ic;
V ou_2788 = default;
V dv_2789 = default;
V dl_2790 = default;
double ln_2791 = 0;
V tip_2792 = default;
V A_2793 = default;
V zr_2794 = default;
V Tt_2795 = default;
V zt_2796 = default;
double k_2797 = 0;
double vx_2798 = 0;
double vy_2799 = 0;
double L_2800 = 0;
double nx_2801 = 0;
double ny_2802 = 0;
V w_2803 = default;
double wob_2804 = 0;
V T_2805 = default;
V B1_2806 = default;
V B2_2807 = default;
V d_2808 = default;
V dt_2809 = default;
ou_2788 = Add(GetI(LA_2692, 0), ((V)((ToNum(GetC(s_2786, "rim", ref _ic2810[1403])) * (1D - br_2691)))));
dv_2789 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2820[200], Fn((V _arrowThis2818, int _argc2811, V j_2817, V _a2814, V _a2815, V _a2816, V[] _rest2812) => {
IC[] _ic2819 = _ic;
return Add(((V)(((ToNum(GetK(GetC(s_2786, "n", ref _ic2819[1404]), j_2817)) * ToNum(ou_2788)) + (ToNum(GetK(GetC(s_2786, "e", ref _ic2819[1405]), j_2817)) * ToNum(GetI(LA_2692, 1)))))), (SEqN(j_2817, 1D) ? GetI(LA_2692, 2) : ((V)(0D))));
}, 1, "", true));
dl_2790 = (((V)(Hypot(ToNum(GetI(dv_2789, 0)), ToNum(GetI(dv_2789, 1)), ToNum(GetI(dv_2789, 2))))) is var _t2821 && Truthy(_t2821) ? _t2821 : ((V)(1D)));
ln_2791 = ((ToNum(GetC(s_2786, "len", ref _ic2810[1406])) * gl_2693) / ToNum(dl_2790));
tip_2792 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2820[201], Fn((V _arrowThis2829, int _argc2822, V j_2828, V _a2825, V _a2826, V _a2827, V[] _rest2823) => {
IC[] _ic2830 = _ic;
return Add(GetK(GetC(s_2786, "r", ref _ic2830[1407]), j_2828), ((V)((ToNum(GetK(dv_2789, j_2828)) * ln_2791))));
}, 1, "", true));
{ Tup _t2831 = CallT(PJ_2694, V.Undef, GetC(s_2786, "r", ref _ic2810[1408]), GetC(s_2786, "o", ref _ic2810[1409])).Listed();
A_2793 = _t2831.Get(0);
zr_2794 = _t2831.Get(1);
}
{ Tup _t2832 = CallT(PJ_2694, V.Undef, tip_2792, GetC(s_2786, "o", ref _ic2810[1410])).Listed();
Tt_2795 = _t2832.Get(0);
zt_2796 = _t2832.Get(1);
}
k_2797 = (ToNum(GetC(s_2786, "len", ref _ic2810[1411])) / 10D);
vx_2798 = (ToNum(GetI(Tt_2795, 0)) - ToNum(GetI(A_2793, 0)));
vy_2799 = (ToNum(GetI(Tt_2795, 1)) - ToNum(GetI(A_2793, 1)));
L_2800 = Hypot(vx_2798, vy_2799);
if ((L_2800 < 1.2)) {
double ox_2833 = 0;
double oy_2834 = 0;
V ol_2835 = default;
ox_2833 = (ToNum(GetI(A_2793, 0)) - ToNum(GetI(cS_2700, 0)));
oy_2834 = (ToNum(GetI(A_2793, 1)) - ToNum(GetI(cS_2700, 1)));
ol_2835 = (((V)(Hypot(ox_2833, oy_2834))) is var _t2836 && Truthy(_t2836) ? _t2836 : ((V)(1D)));
vx_2798 = ((ox_2833 / ToNum(ol_2835)) * 1.2);
vy_2799 = ((oy_2834 / ToNum(ol_2835)) * 1.2);
L_2800 = 1.2;
}
nx_2801 = ((-vy_2799) / L_2800);
ny_2802 = (vx_2798 / L_2800);
w_2803 = GetC(s_2786, "w", ref _ic2810[1412]);
wob_2804 = ((FdLibm.Sin(((ToNum(now_1045) / 520D) + (ToNum(GetC(s_2786, "i", ref _ic2810[1413])) * 1.7))) * 0.2) * k_2797);
T_2805 = Arr(Add(Add(Add(GetI(A_2793, 0), ((V)(vx_2798))), ((V)(((ToNum(ed_2688) * 0.3) * k_2797)))), ((V)((nx_2801 * wob_2804)))), ((V)(((ToNum(Add(GetI(A_2793, 1), ((V)(vy_2799)))) - ((ToNum(ld_2689) * 0.25) * k_2797)) + (ny_2802 * wob_2804)))));
B1_2806 = Arr(Add(GetI(A_2793, 0), ((V)((nx_2801 * ToNum(w_2803))))), Add(GetI(A_2793, 1), ((V)((ny_2802 * ToNum(w_2803))))));
B2_2807 = Arr(((V)((ToNum(GetI(A_2793, 0)) - (nx_2801 * ToNum(w_2803))))), ((V)((ToNum(GetI(A_2793, 1)) - (ny_2802 * ToNum(w_2803))))));
d_2808 = ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2690, V.Undef, B1_2806)).S(" L").V(Call(p2s_2690, V.Undef, T_2805)).S(" L").V(Call(p2s_2690, V.Undef, B2_2807)).End()));
dt_2809 = ((V)((Truthy(f_2701) ? JsStrBuf.Begin().S("M").V(Call(p2s_2690, V.Undef, Arr(Add(GetI(B1_2806, 0), ((V)(((ToNum(GetI(T_2805, 0)) - ToNum(GetI(B1_2806, 0))) * ToNum(f_2701))))), Add(GetI(B1_2806, 1), ((V)(((ToNum(GetI(T_2805, 1)) - ToNum(GetI(B1_2806, 1))) * ToNum(f_2701)))))))).S(" L").V(Call(p2s_2690, V.Undef, T_2805)).S(" L").V(Call(p2s_2690, V.Undef, Arr(Add(GetI(B2_2807, 0), ((V)(((ToNum(GetI(T_2805, 0)) - ToNum(GetI(B2_2807, 0))) * ToNum(f_2701))))), Add(GetI(B2_2807, 1), ((V)(((ToNum(GetI(T_2805, 1)) - ToNum(GetI(B2_2807, 1))) * ToNum(f_2701)))))))).S("Z").End() : "")));
PushC(GetK(LS_2699, ((V)((GtN(zr_2794, (-1.5)) ? (GtN(GetC(s_2786, "o", ref _ic2810[1414]), 0.5) ? "headF" : "bodyF") : "back")))), ref _mc2820[202], Arr(((V)((ToNum(Add(zr_2794, zt_2796)) / 2D))), d_2808, dt_2809));
return default;
}, 1, "", true));
put_2702 = Fn((V _arrowThis2845, int _argc2837, V pool_2843, V list_2844, V _a2841, V _a2842, V[] _rest2838) => {
MC[] _mc2855 = _mc;
InvokeC(list_2844, "sort", ref _mc2855[204], Fn((V _arrowThis2854, int _argc2846, V a_2852, V b_2853, V _a2850, V _a2851, V[] _rest2847) => {
return ((V)((ToNum(GetI(a_2852, 0)) - ToNum(GetI(b_2853, 0)))));
}, 2, "", true));
InvokeC(pool_2843, "forEach", ref _mc2855[205], Fn((V _arrowThis2864, int _argc2856, V el_2862, V i_2863, V _a2860, V _a2861, V[] _rest2857) => {
IC[] _ic2868 = _ic;
V v_2865 = default;
V d_2866 = default;
V dt_2867 = default;
v_2865 = GetK(list_2844, i_2863);
d_2866 = (Truthy(v_2865) ? GetI(v_2865, 1) : ((V)("")));
dt_2867 = (Truthy(v_2865) ? GetI(v_2865, 2) : ((V)("")));
if (!SEq(GetC(el_2862, "_d", ref _ic2868[1416]), d_2866)) {
SetC(el_2862, "_d", d_2866, ref _ic2868[1417]);
Call(set_1105, V.Undef, GetC(el_2862, "firstChild", ref _ic2868[1418]), ((V)("d")), d_2866);
}
if (!SEq(GetC(el_2862, "_t", ref _ic2868[1419]), dt_2867)) {
SetC(el_2862, "_t", dt_2867, ref _ic2868[1420]);
Call(set_1105, V.Undef, GetC(el_2862, "lastChild", ref _ic2868[1421]), ((V)("d")), dt_2867);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2702, V.Undef, GetC(GetC(E_1048, "coat", ref _ic1131[1422]), "back", ref _ic1131[1423]), GetC(LS_2699, "back", ref _ic1131[1424]));
Call(put_2702, V.Undef, GetC(GetC(E_1048, "coat", ref _ic1131[1425]), "bodyF", ref _ic1131[1426]), GetC(LS_2699, "bodyF", ref _ic1131[1427]));
Call(put_2702, V.Undef, GetC(GetC(E_1048, "coat", ref _ic1131[1428]), "headF", ref _ic1131[1429]), GetC(LS_2699, "headF", ref _ic1131[1430]));
Call(set_1105, V.Undef, GetC(GetC(E_1048, "coat", ref _ic1131[1431]), "mB", ref _ic1131[1432]), ((V)("d")), ((V)(mB_2696.Str)));
Call(set_1105, V.Undef, GetC(GetC(E_1048, "coat", ref _ic1131[1433]), "mBF", ref _ic1131[1434]), ((V)("d")), ((V)(mBF_2697.Str)));
Call(set_1105, V.Undef, GetC(GetC(E_1048, "coat", ref _ic1131[1435]), "mHF", ref _ic1131[1436]), ((V)("d")), ((V)(mHF_2698.Str)));
} else {
if (Truthy(GetC(E_1048, "hog", ref _ic1131[1437]))) {
V K_2869 = default;
V ed_2870 = default;
V ld_2871 = default;
double grow_2872 = 0;
V BX0_2873 = default;
V BY0_2874 = default;
V BW0_2875 = default;
V BH0_2876 = default;
double BZ_2877 = 0;
V hw_2878 = default;
double dyw_2879 = 0;
V rot_2880 = default;
V fac_2881 = default;
V p2s_2882 = default;
V W2_2883 = default;
V surf_2884 = default;
V S_2885 = default;
V na_2886 = default;
JsStrBuf dB_2887 = null;
JsStrBuf dF_2888 = null;
V LS_2889 = default;
V put_2890 = default;
K_2869 = GetC(R_1047, "hog", ref _ic1131[1438]);
ed_2870 = (GetC(I_1043, "ed", ref _ic1131[1439]) is var _t2891 && Truthy(_t2891) ? _t2891 : ((V)(0D)));
ld_2871 = (GetC(I_1043, "ld", ref _ic1131[1440]) is var _t2892 && Truthy(_t2892) ? _t2892 : ((V)(0D)));
grow_2872 = ((1D + (H419(ToNum(GetC(P_1044, "wide", ref _ic1131[1441])), 0D, 1D) * 0.2)) + (Max(0D, sq_1077) * 0.15));
{ V _t2893 = GetC(D_1046, "body", ref _ic1131[1442]);
{ V _t2894 = ListOf(_t2893);
{ V _t2895 = GetIdx(_t2894, 0D);
BX0_2873 = _t2895; }
{ V _t2896 = GetIdx(_t2894, 1D);
BY0_2874 = _t2896; }
{ V _t2897 = GetIdx(_t2894, 2D);
BW0_2875 = _t2897; }
{ V _t2898 = GetIdx(_t2894, 3D);
BH0_2876 = _t2898; }
} }
BZ_2877 = (ToNum(BW0_2875) * 0.75);
hw_2878 = Fn((V _arrowThis2906, int _argc2899, V p_2905, V _a2902, V _a2903, V _a2904, V[] _rest2900) => {
return ((V)((H417(((60D - ToNum(GetI(p_2905, 1))) / 18D)) * H417((ToNum(Add(GetI(p_2905, 2), ((V)(26D)))) / 14D)))));
}, 1, "", true);
dyw_2879 = (yh_1061 - yb_1060);
rot_2880 = FnTup((V _arrowThis2915, int _argc2907, V p_2913, V w_2914, V _a2911, V _a2912, V[] _rest2908) => {
double a_2916 = 0;
double c_2917 = 0;
double s_2918 = 0;
double x_2919 = 0;
V y_2920 = default;
double z_2921 = 0;
if (!(Truthy(w_2914))) {
return new Tup(((V)(((50D + ((ToNum(GetI(p_2913, 0)) - 50D) * cyb_1066)) + (ToNum(GetI(p_2913, 2)) * syb_1067)))), GetI(p_2913, 1), ((V)((((-(ToNum(GetI(p_2913, 0)) - 50D)) * syb_1067) + (ToNum(GetI(p_2913, 2)) * cyb_1066)))));
}
a_2916 = (yb_1060 + (dyw_2879 * ToNum(w_2914)));
c_2917 = FdLibm.Cos(a_2916);
s_2918 = FdLibm.Sin(a_2916);
x_2919 = ((50D + ((ToNum(GetI(p_2913, 0)) - 50D) * c_2917)) + (ToNum(GetI(p_2913, 2)) * s_2918));
y_2920 = GetI(p_2913, 1);
z_2921 = (((-(ToNum(GetI(p_2913, 0)) - 50D)) * s_2918) + (ToNum(GetI(p_2913, 2)) * c_2917));
if (NumTruthy(ph_1065)) {
double pa_2922 = 0;
double cc_2923 = 0;
double ss_2924 = 0;
double dy_2925 = 0;
pa_2922 = (ph_1065 * ToNum(w_2914));
cc_2923 = FdLibm.Cos(pa_2922);
ss_2924 = FdLibm.Sin(pa_2922);
dy_2925 = (ToNum(y_2920) - ToNum(HY_1052));
y_2920 = ((V)((ToNum(Add(HY_1052, ((V)((dy_2925 * cc_2923))))) - (z_2921 * ss_2924))));
z_2921 = ((dy_2925 * ss_2924) + (z_2921 * cc_2923));
}
return new Tup(((V)(x_2919)), y_2920, ((V)(z_2921)));
return default;
}, 2, "", true);
fac_2881 = Fn((V _arrowThis2934, int _argc2926, V n_2932, V w_2933, V _a2930, V _a2931, V[] _rest2927) => {
double a_2935 = 0;
if (!(Truthy(w_2933))) {
return ((V)((((-ToNum(GetI(n_2932, 0))) * syb_1067) + (ToNum(GetI(n_2932, 2)) * cyb_1066))));
}
a_2935 = (yb_1060 + (dyw_2879 * ToNum(w_2933)));
return ((V)((((-ToNum(GetI(n_2932, 0))) * FdLibm.Sin(a_2935)) + (ToNum(GetI(n_2932, 2)) * FdLibm.Cos(a_2935)))));
return default;
}, 2, "", true);
p2s_2882 = Fn((V _arrowThis2943, int _argc2936, V q_2942, V _a2939, V _a2940, V _a2941, V[] _rest2937) => {
return ((V)(JsStrBuf.Begin().N(H423(ToNum(GetI(q_2942, 0)))).S(" ").N(H423(ToNum(GetI(q_2942, 1)))).End()));
}, 1, "", true);
if (!(Truthy(GetC(K_2869, "GW", ref _ic1131[1443])))) {
SetC(K_2869, "GW", InvokeC(GetC(K_2869, "G", ref _ic1131[1444]), "map", ref _mc1364[207], Fn((V _arrowThis2951, int _argc2944, V row_2950, V _a2947, V _a2948, V _a2949, V[] _rest2945) => {
MC[] _mc2952 = _mc;
return InvokeC(row_2950, "map", ref _mc2952[206], hw_2878);
}, 1, "", true)), ref _ic1131[1445]);
InvokeC(GetC(K_2869, "sp", ref _ic1131[1453]), "forEach", ref _mc1364[208], Fn((V _arrowThis2960, int _argc2953, V s_2959, V _a2956, V _a2957, V _a2958, V[] _rest2954) => {
IC[] _ic2961 = _ic;
SetC(s_2959, "hw", Call(hw_2878, V.Undef, Arr(((V)((ToNum(Add(GetI(GetC(s_2959, "b1", ref _ic2961[1446]), 0), GetI(GetC(s_2959, "b2", ref _ic2961[1447]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2959, "b1", ref _ic2961[1448]), 1), GetI(GetC(s_2959, "b2", ref _ic2961[1449]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2959, "b1", ref _ic2961[1450]), 2), GetI(GetC(s_2959, "b2", ref _ic2961[1451]), 2))) / 2D))))), ref _ic2961[1452]);
return default;
}, 1, "", true));
}
W2_2883 = FnTup((V _arrowThis2970, int _argc2962, V X_2968, V Y_2969, V _a2966, V _a2967, V[] _rest2963) => {
double w_2971 = 0;
V a_2972 = default;
Tup b_2973 = default;
w_2971 = H417(((ToNum(NY_1059) - ToNum(Y_2969)) / 12D));
if ((w_2971 <= 0D)) {
return CallT(glob_1083, V.Undef, X_2968, Y_2969);
}
a_2972 = Call(headT_1089, V.Undef, X_2968, Y_2969);
if ((w_2971 >= 1D)) {
return Tup.Of(a_2972);
}
b_2973 = CallT(glob_1083, V.Undef, X_2968, Y_2969);
return new Tup(Add(b_2973.Get(0), ((V)(((ToNum(GetI(a_2972, 0)) - ToNum(b_2973.Get(0))) * w_2971)))), Add(b_2973.Get(1), ((V)(((ToNum(GetI(a_2972, 1)) - ToNum(b_2973.Get(1))) * w_2971)))));
return default;
}, 2, "", true);
surf_2884 = Fn((V _arrowThis2982, int _argc2974, V X_2980, V Y_2981, V _a2978, V _a2979, V[] _rest2975) => {
double a_2983 = 0;
double b_2984 = 0;
a_2983 = ((1D - Pow(((ToNum(X_2980) - ToNum(HX_1051)) / ToNum(SR_1054)), 2D)) - Pow(((ToNum(Y_2981) - ToNum(HY_1052)) / ToNum(SRY_1056)), 2D));
b_2984 = ((1D - Pow(((ToNum(X_2980) - ToNum(BX0_2873)) / ToNum(BW0_2875)), 2D)) - Pow(((ToNum(Y_2981) - ToNum(BY0_2874)) / ToNum(BH0_2876)), 2D));
return ((V)(Max(((a_2983 > 0D) ? (ToNum(SR_1054) * System.Math.Sqrt(a_2983)) : (-1000000000D)), ((b_2984 > 0D) ? (BZ_2877 * System.Math.Sqrt(b_2984)) : (-1000000000D)))));
return default;
}, 2, "", true);
S_2885 = InvokeC(GetC(K_2869, "G", ref _ic1131[1455]), "map", ref _mc1364[210], Fn((V _arrowThis2993, int _argc2985, V row_2991, V j_2992, V _a2989, V _a2990, V[] _rest2986) => {
MC[] _mc3005 = _mc;
return InvokeC(row_2991, "map", ref _mc3005[209], Fn((V _arrowThis3002, int _argc2994, V p_3000, V i_3001, V _a2998, V _a2999, V[] _rest2995) => {
IC[] _ic3004 = _ic;
V q_3003 = default;
q_3003 = Call(rot_2880, V.Undef, p_3000, GetK(GetK(GetC(K_2869, "GW", ref _ic3004[1454]), j_2992), i_3001));
return Lit(ref _sh[23], _ln[23], q_3003, Call(W2_2883, V.Undef, GetI(q_3003, 0), GetI(q_3003, 1)));
return default;
}, 2, "", true));
}, 2, "", true));
na_2886 = GetLen(GetC(K_2869, "A", ref _ic1131[1456]));
dB_2887 = JsStrBuf.Local("");
dF_2888 = JsStrBuf.Local("");
{
double j_3006 = 0;
j_3006 = 0D;
while (true) {
if (!((j_3006 < (ToNum(GetLen(GetC(K_2869, "B", ref _ic1131[1457]))) - 1D)))) break;
{
double i_3008 = 0;
i_3008 = 0D;
while (true) {
if (!(Lt(((V)(i_3008)), na_2886))) break;
double i2_3010 = 0;
V c_3011 = default;
V w_3012 = default;
double ar_3013 = 0;
V d_3014 = default;
i2_3010 = ((i_3008 + 1D) % ToNum(na_2886));
c_3011 = Arr(GetIdx(GetIdx(S_2885, j_3006), i_3008), GetIdx(GetIdx(S_2885, j_3006), i2_3010), GetIdx(GetIdx(S_2885, (j_3006 + 1D)), i2_3010), GetIdx(GetIdx(S_2885, (j_3006 + 1D)), i_3008));
w_3012 = InvokeC(c_3011, "map", ref _mc1364[211], Fn((V _arrowThis3022, int _argc3015, V o_3021, V _a3018, V _a3019, V _a3020, V[] _rest3016) => {
IC[] _ic3023 = _ic;
return GetC(o_3021, "w", ref _ic3023[1458]);
}, 1, "", true));
ar_3013 = 0D;
{
double k_3024 = 0;
k_3024 = 0D;
while (true) {
if (!((k_3024 < 4D))) break;
V a_3026 = default;
V b_3027 = default;
a_3026 = GetIdx(w_3012, k_3024);
b_3027 = GetIdx(w_3012, ((k_3024 + 1D) % 4D));
ar_3013 = (ar_3013 + ((ToNum(GetI(a_3026, 0)) * ToNum(GetI(b_3027, 1))) - (ToNum(GetI(b_3027, 0)) * ToNum(GetI(a_3026, 1)))));
k_3024++;
}
}
if ((ar_3013 < 0D)) {
InvokeC(w_3012, "reverse", ref _mc1364[212]);
}
d_3014 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_3012, "map", ref _mc1364[213], p2s_2882), "join", ref _mc1364[214], ((V)(" L")))).S("Z").End()));
dB_2887.V(d_3014);
if (GtN(Call(fac_2881, V.Undef, GetIdx(GetIdx(GetC(K_2869, "QN", ref _ic1131[1459]), j_3006), i_3008), ((V)((ToNum(Add(GetIdx(GetIdx(GetC(K_2869, "GW", ref _ic1131[1460]), j_3006), i_3008), GetIdx(GetIdx(GetC(K_2869, "GW", ref _ic1131[1461]), (j_3006 + 1D)), ((i_3008 + 1D) % ToNum(na_2886))))) / 2D)))), 0.02)) {
double mx_3028 = 0;
double my_3029 = 0;
double mz_3030 = 0;
mx_3028 = (ToNum(Add(GetI(GetC(GetI(c_3011, 0), "q", ref _ic1131[1462]), 0), GetI(GetC(GetI(c_3011, 2), "q", ref _ic1131[1463]), 0))) / 2D);
my_3029 = (ToNum(Add(GetI(GetC(GetI(c_3011, 0), "q", ref _ic1131[1464]), 1), GetI(GetC(GetI(c_3011, 2), "q", ref _ic1131[1465]), 1))) / 2D);
mz_3030 = (ToNum(Add(Add(Add(GetI(GetC(GetI(c_3011, 0), "q", ref _ic1131[1466]), 2), GetI(GetC(GetI(c_3011, 1), "q", ref _ic1131[1467]), 2)), GetI(GetC(GetI(c_3011, 2), "q", ref _ic1131[1468]), 2)), GetI(GetC(GetI(c_3011, 3), "q", ref _ic1131[1469]), 2))) / 4D);
if ((mz_3030 > (ToNum(Call(surf_2884, V.Undef, ((V)(mx_3028)), ((V)(my_3029)))) - 1.5))) {
dF_2888.V(d_3014);
}
}
i_3008++;
}
}
j_3006++;
}
}
LS_2889 = Arr(Arr(), Arr(), Arr());
InvokeC(GetC(K_2869, "sp", ref _ic1131[1488]), "forEach", ref _mc1364[217], Fn((V _arrowThis3038, int _argc3031, V s_3037, V _a3034, V _a3035, V _a3036, V[] _rest3032) => {
MC[] _mc3067 = _mc;
IC[] _ic3057 = _ic;
V bc_3039 = default;
V t3_3040 = default;
Tup q1_3041 = default;
Tup q2_3042 = default;
Tup qt_3043 = default;
V f_3044 = default;
double k_3045 = 0;
double wob_3046 = 0;
V A1_3047 = default;
V A2_3048 = default;
Tup At_3049 = default;
double tx_3050 = 0;
double ty_3051 = 0;
V tl_3052 = default;
V Tp_3053 = default;
double vis_3054 = 0;
Tup qc_3055 = default;
V front_3056 = default;
bc_3039 = Arr(((V)((ToNum(Add(GetI(GetC(s_3037, "b1", ref _ic3057[1470]), 0), GetI(GetC(s_3037, "b2", ref _ic3057[1471]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_3037, "b1", ref _ic3057[1472]), 1), GetI(GetC(s_3037, "b2", ref _ic3057[1473]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_3037, "b1", ref _ic3057[1474]), 2), GetI(GetC(s_3037, "b2", ref _ic3057[1475]), 2))) / 2D))));
t3_3040 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc3067[215], Fn((V _arrowThis3065, int _argc3058, V k_3064, V _a3061, V _a3062, V _a3063, V[] _rest3059) => {
IC[] _ic3066 = _ic;
return Add(GetK(bc_3039, k_3064), ((V)(((ToNum(GetK(GetC(s_3037, "t", ref _ic3066[1476]), k_3064)) - ToNum(GetK(bc_3039, k_3064))) * grow_2872))));
}, 1, "", true));
q1_3041 = CallT(rot_2880, V.Undef, GetC(s_3037, "b1", ref _ic3057[1477]), GetC(s_3037, "hw", ref _ic3057[1478]));
q2_3042 = CallT(rot_2880, V.Undef, GetC(s_3037, "b2", ref _ic3057[1479]), GetC(s_3037, "hw", ref _ic3057[1480]));
qt_3043 = CallT(rot_2880, V.Undef, t3_3040, GetC(s_3037, "hw", ref _ic3057[1481]));
f_3044 = Call(fac_2881, V.Undef, GetC(s_3037, "n", ref _ic3057[1482]), GetC(s_3037, "hw", ref _ic3057[1483]));
k_3045 = (ToNum(GetC(s_3037, "len", ref _ic3057[1484])) / 10D);
wob_3046 = ((FdLibm.Sin(((ToNum(now_1045) / 520D) + (ToNum(GetC(s_3037, "i", ref _ic3057[1485])) * 1.7))) * 0.25) * k_3045);
A1_3047 = Call(W2_2883, V.Undef, q1_3041.Get(0), q1_3041.Get(1));
A2_3048 = Call(W2_2883, V.Undef, q2_3042.Get(0), q2_3042.Get(1));
At_3049 = CallT(W2_2883, V.Undef, qt_3043.Get(0), qt_3043.Get(1));
{
double mx_3068 = 0;
double my_3069 = 0;
double ax_3070 = 0;
double ay_3071 = 0;
V al_3072 = default;
double px_3073 = 0;
double py_3074 = 0;
double hx_3075 = 0;
double hy_3076 = 0;
double dp_3077 = 0;
double need_3078 = 0;
mx_3068 = (ToNum(Add(GetI(A1_3047, 0), GetI(A2_3048, 0))) / 2D);
my_3069 = (ToNum(Add(GetI(A1_3047, 1), GetI(A2_3048, 1))) / 2D);
ax_3070 = (ToNum(At_3049.Get(0)) - mx_3068);
ay_3071 = (ToNum(At_3049.Get(1)) - my_3069);
al_3072 = (((V)(Hypot(ax_3070, ay_3071))) is var _t3079 && Truthy(_t3079) ? _t3079 : ((V)(1D)));
px_3073 = ((-ay_3071) / ToNum(al_3072));
py_3074 = (ax_3070 / ToNum(al_3072));
hx_3075 = ((ToNum(GetI(A2_3048, 0)) - ToNum(GetI(A1_3047, 0))) / 2D);
hy_3076 = ((ToNum(GetI(A2_3048, 1)) - ToNum(GetI(A1_3047, 1))) / 2D);
dp_3077 = ((hx_3075 * px_3073) + (hy_3076 * py_3074));
need_3078 = ((ToNum(GetC(s_3037, "w", ref _ic3057[1486])) * 0.8) - System.Math.Abs(dp_3077));
if ((need_3078 > 0D)) {
double sg_3080 = 0;
double nx_3081 = 0;
double ny_3082 = 0;
sg_3080 = ((dp_3077 < 0D) ? (-1D) : 1D);
nx_3081 = (hx_3075 + ((px_3073 * need_3078) * sg_3080));
ny_3082 = (hy_3076 + ((py_3074 * need_3078) * sg_3080));
A1_3047 = Arr(((V)((mx_3068 - nx_3081))), ((V)((my_3069 - ny_3082))));
A2_3048 = Arr(((V)((mx_3068 + nx_3081))), ((V)((my_3069 + ny_3082))));
}
}
tx_3050 = (ToNum(GetI(A2_3048, 0)) - ToNum(GetI(A1_3047, 0)));
ty_3051 = (ToNum(GetI(A2_3048, 1)) - ToNum(GetI(A1_3047, 1)));
tl_3052 = (((V)(Hypot(tx_3050, ty_3051))) is var _t3083 && Truthy(_t3083) ? _t3083 : ((V)(1D)));
Tp_3053 = Arr(Add(Add(At_3049.Get(0), ((V)(((ToNum(ed_2870) * 0.35) * k_3045)))), ((V)(((tx_3050 / ToNum(tl_3052)) * wob_3046)))), ((V)(((ToNum(At_3049.Get(1)) - ((ToNum(ld_2871) * 0.3) * k_3045)) + ((ty_3051 / ToNum(tl_3052)) * wob_3046)))));
vis_3054 = (System.Math.Abs((((ToNum(GetI(Tp_3053, 0)) - ToNum(GetI(A1_3047, 0))) * ty_3051) - ((ToNum(GetI(Tp_3053, 1)) - ToNum(GetI(A1_3047, 1))) * tx_3050))) / (ToNum(tl_3052) * Max(1D, (ToNum(GetC(s_3037, "len", ref _ic3057[1487])) * grow_2872))));
qc_3055 = new Tup(((V)((ToNum(Add(q1_3041.Get(0), q2_3042.Get(0))) / 2D))), ((V)((ToNum(Add(q1_3041.Get(1), q2_3042.Get(1))) / 2D))), ((V)((ToNum(Add(q1_3041.Get(2), q2_3042.Get(2))) / 2D))));
front_3056 = ((GtN(f_3044, 0.1) && GtN(qc_3055.Get(2), (ToNum(Call(surf_2884, V.Undef, qc_3055.Get(0), qc_3055.Get(1))) - 1.5))) ? V.True : V.False);
PushC(GetIdx(LS_2889, (Truthy(front_3056) ? 2D : (LtN(f_3044, (-0.01)) ? 0D : 1D))), ref _mc3067[216], Arr(((V)((ToNum(Add(qc_3055.Get(2), qt_3043.Get(2))) / 2D))), ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2882, V.Undef, A1_3047)).S(" L").V(Call(p2s_2882, V.Undef, Tp_3053)).S(" L").V(Call(p2s_2882, V.Undef, A2_3048)).End())), ((V)(H423(H417((vis_3054 * 3D)))))));
return default;
}, 1, "", true));
put_2890 = Fn((V _arrowThis3092, int _argc3084, V pool_3090, V list_3091, V _a3088, V _a3089, V[] _rest3085) => {
MC[] _mc3102 = _mc;
InvokeC(list_3091, "sort", ref _mc3102[218], Fn((V _arrowThis3101, int _argc3093, V a_3099, V b_3100, V _a3097, V _a3098, V[] _rest3094) => {
return ((V)((ToNum(GetI(a_3099, 0)) - ToNum(GetI(b_3100, 0)))));
}, 2, "", true));
InvokeC(pool_3090, "forEach", ref _mc3102[219], Fn((V _arrowThis3111, int _argc3103, V el_3109, V i_3110, V _a3107, V _a3108, V[] _rest3104) => {
IC[] _ic3115 = _ic;
V v_3112 = default;
V d_3113 = default;
V o_3114 = default;
v_3112 = GetK(list_3091, i_3110);
d_3113 = (Truthy(v_3112) ? GetI(v_3112, 1) : ((V)("")));
o_3114 = (Truthy(v_3112) ? GetI(v_3112, 2) : ((V)(1D)));
if (!SEq(GetC(el_3109, "_d", ref _ic3115[1489]), d_3113)) {
SetC(el_3109, "_d", d_3113, ref _ic3115[1490]);
Call(set_1105, V.Undef, el_3109, ((V)("d")), d_3113);
}
if (!SEq(GetC(el_3109, "_o", ref _ic3115[1491]), o_3114)) {
SetC(el_3109, "_o", o_3114, ref _ic3115[1492]);
Call(set_1105, V.Undef, el_3109, ((V)("stroke-opacity")), o_3114);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2890, V.Undef, GetC(GetC(E_1048, "hog", ref _ic1131[1493]), "pre", ref _ic1131[1494]), GetI(LS_2889, 0));
Call(put_2890, V.Undef, GetC(GetC(E_1048, "hog", ref _ic1131[1495]), "post", ref _ic1131[1496]), GetI(LS_2889, 1));
Call(put_2890, V.Undef, GetC(GetC(E_1048, "hog", ref _ic1131[1497]), "fs", ref _ic1131[1498]), GetI(LS_2889, 2));
Call(set_1105, V.Undef, GetC(GetC(E_1048, "hog", ref _ic1131[1499]), "domeB", ref _ic1131[1500]), ((V)("d")), ((V)(dB_2887.Str)));
Call(set_1105, V.Undef, GetC(GetC(E_1048, "hog", ref _ic1131[1501]), "domeF", ref _ic1131[1502]), ((V)("d")), ((V)(dF_2888.Str)));
} else {
if (Truthy((GetC(E_1048, "mane", ref _ic1131[1503]) is var _t3116 && !Truthy(_t3116) ? _t3116 : GetC(R_1047, "spk", ref _ic1131[1504])))) {
V K_3117 = default;
V cx0_3118 = default;
V cy0_3119 = default;
double grow_3120 = 0;
V tris_3121 = default;
double cY_3122 = 0;
double sY_3123 = 0;
V rot_3124 = default;
V pth_3125 = default;
K_3117 = GetC(R_1047, "spk", ref _ic1131[1505]);
{ V _t3126 = GetC(K_3117, "C", ref _ic1131[1506]);
{ V _t3127 = ListOf(_t3126);
{ V _t3128 = GetIdx(_t3127, 0D);
cx0_3118 = _t3128; }
{ V _t3129 = GetIdx(_t3127, 1D);
cy0_3119 = _t3129; }
} }
grow_3120 = (1D + (H419(ToNum(GetC(P_1044, "wide", ref _ic1131[1507])), 0D, 1D) * 0.12));
tris_3121 = Arr();
cY_3122 = FdLibm.Cos(yh_1061);
sY_3123 = FdLibm.Sin(yh_1061);
rot_3124 = FnTup((V _arrowThis3137, int _argc3130, V v_3136, V _a3133, V _a3134, V _a3135, V[] _rest3131) => {
double x1_3138 = 0;
double z0_3139 = 0;
x1_3138 = ((ToNum(GetI(v_3136, 0)) * cY_3122) + (ToNum(GetI(v_3136, 2)) * sY_3123));
z0_3139 = (((-ToNum(GetI(v_3136, 0))) * sY_3123) + (ToNum(GetI(v_3136, 2)) * cY_3122));
return new Tup(((V)(x1_3138)), ((V)(((ToNum(GetI(v_3136, 1)) * cp_1070) - (z0_3139 * sp_1071)))), ((V)(((ToNum(GetI(v_3136, 1)) * sp_1071) + (z0_3139 * cp_1070)))));
return default;
}, 1, "", true);
{
foreach (V _k3140 in new JsIter(GetC(K_3117, "list", ref _ic1131[1508]))) {
V q_3141 = default;
q_3141 = _k3140;
double sT_3142 = 0;
double ct2_3143 = 0;
double st2_3144 = 0;
Tup d_3145 = default;
Tup tg_3146 = default;
V pr_3147 = default;
sT_3142 = FdLibm.Sin(ToNum(GetC(q_3141, "th", ref _ic1131[1509])));
ct2_3143 = FdLibm.Cos(ToNum(GetC(q_3141, "t", ref _ic1131[1510])));
st2_3144 = FdLibm.Sin(ToNum(GetC(q_3141, "t", ref _ic1131[1511])));
d_3145 = CallT(rot_3124, V.Undef, Arr(((V)((sT_3142 * ct2_3143))), ((V)((sT_3142 * st2_3144))), ((V)((-FdLibm.Cos(ToNum(GetC(q_3141, "th", ref _ic1131[1512]))))))));
tg_3146 = CallT(rot_3124, V.Undef, (Truthy(GetC(q_3141, "th", ref _ic1131[1513])) ? Arr(((V)((-st2_3144))), ((V)(ct2_3143)), ((V)(0D))) : Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))));
pr_3147 = FnTup((V _arrowThis3156, int _argc3148, V rr_3154, V ww_3155, V _a3152, V _a3153, V[] _rest3149) => {
return CallT(headT_1089, V.Undef, Add(Add(cx0_3118, ((V)((ToNum(d_3145.Get(0)) * ToNum(rr_3154))))), ((V)((ToNum(tg_3146.Get(0)) * ToNum(ww_3155))))), Add(Add(cy0_3119, ((V)((ToNum(d_3145.Get(1)) * ToNum(rr_3154))))), ((V)((ToNum(tg_3146.Get(1)) * ToNum(ww_3155))))));
}, 2, "", true);
PushC(tris_3121, ref _mc1364[220], Arr(d_3145.Get(2), Call(pr_3147, V.Undef, ((V)((ToNum(GetC(K_3117, "rb", ref _ic1131[1514])) * 0.9))), GetC(K_3117, "w", ref _ic1131[1515])), Call(pr_3147, V.Undef, ((V)((ToNum(GetC(K_3117, "rt", ref _ic1131[1516])) * grow_3120))), ((V)(0D))), Call(pr_3147, V.Undef, ((V)((ToNum(GetC(K_3117, "rb", ref _ic1131[1517])) * 0.9))), ((V)((-ToNum(GetC(K_3117, "w", ref _ic1131[1518]))))))));
}
}
InvokeC(tris_3121, "sort", ref _mc1364[221], Fn((V _arrowThis3165, int _argc3157, V a_3163, V b_3164, V _a3161, V _a3162, V[] _rest3158) => {
return ((V)((ToNum(GetI(a_3163, 0)) - ToNum(GetI(b_3164, 0)))));
}, 2, "", true));
pth_3125 = Fn((V _arrowThis3173, int _argc3166, V L_3172, V _a3169, V _a3170, V _a3171, V[] _rest3167) => {
MC[] _mc3190 = _mc;
return InvokeC(InvokeC(L_3172, "map", ref _mc3190[222], Fn((V _arrowThis3189, int _argc3174, V _a3176, V _a3177, V _a3178, V _a3179, V[] _rest3175) => {
V z_3182 = default;
V a_3184 = default;
V b_3186 = default;
V c_3188 = default;
{ V _t3180 = ListOf(_a3176);
{ V _t3181 = GetIdx(_t3180, 0D);
z_3182 = _t3181; }
{ V _t3183 = GetIdx(_t3180, 1D);
a_3184 = _t3183; }
{ V _t3185 = GetIdx(_t3180, 2D);
b_3186 = _t3185; }
{ V _t3187 = GetIdx(_t3180, 3D);
c_3188 = _t3187; }
}
return ((V)(JsStrBuf.Begin().S("M").N(H423(ToNum(GetI(a_3184, 0)))).S(" ").N(H423(ToNum(GetI(a_3184, 1)))).S(" L").N(H423(ToNum(GetI(b_3186, 0)))).S(" ").N(H423(ToNum(GetI(b_3186, 1)))).S(" L").N(H423(ToNum(GetI(c_3188, 0)))).S(" ").N(H423(ToNum(GetI(c_3188, 1)))).S("Z").End()));
}, 1, "", true)), "join", ref _mc3190[223], ((V)(" ")));
}, 1, "", true);
Call(set_1105, V.Undef, GetC(E_1048, "mane", ref _ic1131[1519]), ((V)("d")), Call(pth_3125, V.Undef, InvokeC(tris_3121, "filter", ref _mc1364[224], Fn((V _arrowThis3198, int _argc3191, V t_3197, V _a3194, V _a3195, V _a3196, V[] _rest3192) => {
return (LtN(GetI(t_3197, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
if (Truthy(GetC(E_1048, "maneF", ref _ic1131[1520]))) {
Call(set_1105, V.Undef, GetC(E_1048, "maneF", ref _ic1131[1521]), ((V)("d")), Call(pth_3125, V.Undef, InvokeC(tris_3121, "filter", ref _mc1364[225], Fn((V _arrowThis3206, int _argc3199, V t_3205, V _a3202, V _a3203, V _a3204, V[] _rest3200) => {
return (GeN(GetI(t_3205, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
}
} else {
if (Truthy(GetC(E_1048, "mane", ref _ic1131[1522]))) {
double k_3207 = 0;
double rp_3208 = 0;
double tt_3209 = 0;
V HC_3210 = default;
V T_3211 = default;
k_3207 = ((1D + (H419(ToNum(GetC(P_1044, "wide", ref _ic1131[1523])), 0D, 1D) * 0.1)) + (Max(0D, sq_1077) * 0.05));
rp_3208 = (0.025 + (H419(ToNum(GetC(P_1044, "wide", ref _ic1131[1524])), 0D, 1D) * 0.05));
tt_3209 = (ToNum(now_1045) / 260D);
HC_3210 = (GetC(GetC(D_1046, "mane", ref _ic1131[1525]), "c", ref _ic1131[1526]) is var _t3212 && Truthy(_t3212) ? _t3212 : Arr(HX_1051, HY_1052));
T_3211 = (SEqS(GetC(GetC(D_1046, "mane", ref _ic1131[1527]), "mode", ref _ic1131[1528]), "body") ? glob_1083 : headT_1089);
Call(set_1105, V.Undef, GetC(E_1048, "mane", ref _ic1131[1529]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1047, "mane", ref _ic1131[1530]), FnTup((V _arrowThis3221, int _argc3213, V x_3219, V y_3220, V _a3217, V _a3218, V[] _rest3214) => {
IC[] _ic3226 = _ic;
double dx_3222 = 0;
double dy_3223 = 0;
double th_3224 = 0;
double m_3225 = 0;
dx_3222 = (ToNum(x_3219) - ToNum(GetI(HC_3210, 0)));
dy_3223 = (ToNum(y_3220) - ToNum(GetI(HC_3210, 1)));
th_3224 = FdLibm.Atan2(dy_3223, dx_3222);
m_3225 = (k_3207 * (1D + ((rp_3208 * H419(ToNum(GetC(P_1044, "wide", ref _ic3226[1531])), 0D, 1D)) * FdLibm.Sin((th_3224 * 7D)))));
return CallT(T_3211, V.Undef, Add(GetI(HC_3210, 0), ((V)((dx_3222 * m_3225)))), Add(GetI(HC_3210, 1), ((V)((dy_3223 * m_3225)))));
return default;
}, 2, "", true)));
}
}
}
}
InvokeC((GetC(E_1048, "hx", ref _ic1131[1533]) is var _t3237 && Truthy(_t3237) ? _t3237 : Arr()), "forEach", ref _mc1364[226], Fn((V _arrowThis3235, int _argc3227, V el_3233, V i_3234, V _a3231, V _a3232, V[] _rest3228) => {
IC[] _ic3236 = _ic;
return Call(set_1105, V.Undef, el_3233, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1047, "hx", ref _ic3236[1532]), i_3234), wrapF_1095));
}, 2, "", true));
if (Truthy(GetLen(GetC(E_1048, "crown", ref _ic1131[1534])))) {
double ang_3238 = 0;
V bx_3239 = default;
V by_3240 = default;
double c_3241 = 0;
double sn_3242 = 0;
ang_3238 = (((((ToNum(GetC(P_1044, "earR", ref _ic1131[1535])) - ToNum(GetC(P_1044, "earL", ref _ic1131[1536]))) * 0.25) - (ToNum((GetC(I_1043, "ed", ref _ic1131[1537]) is var _t3243 && Truthy(_t3243) ? _t3243 : ((V)(0D)))) * 2.5)) + (ToNum(GetC(P_1044, "htilt", ref _ic1131[1538])) * 0.3)) * D2R_11);
{ V _t3244 = GetC(D_1046, "crownBase", ref _ic1131[1539]);
{ V _t3245 = ListOf(_t3244);
{ V _t3246 = GetIdx(_t3245, 0D);
bx_3239 = _t3246; }
{ V _t3247 = GetIdx(_t3245, 1D);
by_3240 = _t3247; }
} }
c_3241 = FdLibm.Cos(ang_3238);
sn_3242 = FdLibm.Sin(ang_3238);
InvokeC(GetC(E_1048, "crown", ref _ic1131[1544]), "forEach", ref _mc1364[227], Fn((V _arrowThis3256, int _argc3248, V el_3254, V i_3255, V _a3252, V _a3253, V[] _rest3249) => {
IC[] _ic3257 = _ic;
return Call(set_1105, V.Undef, el_3254, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1047, "crown", ref _ic3257[1540]), i_3255), FnTup((V _arrowThis3266, int _argc3258, V x_3264, V y_3265, V _a3262, V _a3263, V[] _rest3259) => {
IC[] _ic3269 = _ic;
double vx_3267 = 0;
double vy_3268 = 0;
vx_3267 = (ToNum(x_3264) - ToNum(bx_3239));
vy_3268 = (ToNum(y_3265) - ToNum(by_3240));
return CallT(sph_1091, V.Undef, ((V)((ToNum(Add(bx_3239, ((V)((vx_3267 * c_3241))))) - (vy_3268 * sn_3242)))), Add(Add(Add(Add(by_3240, ((V)((vx_3267 * sn_3242)))), ((V)((vy_3268 * c_3241)))), ((V)((Min(0D, sq_1077) * 2D)))), (GetC(D_1046, "crownDy", ref _ic3269[1541]) is var _t3270 && Truthy(_t3270) ? _t3270 : ((V)(0D)))), (!GetC(D_1046, "crownZ", ref _ic3269[1543]).IsNullish ? GetC(D_1046, "crownZ", ref _ic3269[1542]) : ((V)((-3D)))));
return default;
}, 2, "", true)));
}, 2, "", true));
}
if (Truthy(GetLen(GetC(E_1048, "pup", ref _ic1131[1545])))) {
V pcx_3271 = default;
V pcy_3272 = default;
V pr_3273 = default;
V BX_3274 = default;
V BY_3275 = default;
V BW_3276 = default;
V BH_3277 = default;
double t_3278 = 0;
double pdt_3279 = 0;
double pj_3280 = 0;
double fb_3281 = 0;
double td_3282 = 0;
double tl_3283 = 0;
double ca_3284 = 0;
double sa_3285 = 0;
double sq_3286 = 0;
double bl_3287 = 0;
{ V _t3288 = (GetC(D_1046, "pupC", ref _ic1131[1546]) is var _t3289 && Truthy(_t3289) ? _t3289 : Arr(((V)(50D)), ((V)(71D)), ((V)(11D))));
{ V _t3290 = ListOf(_t3288);
{ V _t3291 = GetIdx(_t3290, 0D);
pcx_3271 = _t3291; }
{ V _t3292 = GetIdx(_t3290, 1D);
pcy_3272 = _t3292; }
{ V _t3293 = GetIdx(_t3290, 2D);
pr_3273 = _t3293; }
} }
{ V _t3294 = GetC(D_1046, "body", ref _ic1131[1547]);
{ V _t3295 = ListOf(_t3294);
{ V _t3296 = GetIdx(_t3295, 0D);
BX_3274 = _t3296; }
{ V _t3297 = GetIdx(_t3295, 1D);
BY_3275 = _t3297; }
{ V _t3298 = GetIdx(_t3295, 2D);
BW_3276 = _t3298; }
{ V _t3299 = GetIdx(_t3295, 3D);
BH_3277 = _t3299; }
} }
t_3278 = (ToNum(now_1045) / 1000D);
pdt_3279 = (Truthy(GetC(I_1043, "pjT", ref _ic1131[1549])) ? Min(0.05, ((ToNum(now_1045) - ToNum(GetC(I_1043, "pjT", ref _ic1131[1548]))) / 1000D)) : 0.016);
SetC(I_1043, "pjT", now_1045, ref _ic1131[1550]);
SetC(I_1043, "pj", Add((GetC(I_1043, "pj", ref _ic1131[1551]) is var _t3300 && Truthy(_t3300) ? _t3300 : ((V)(0D))), ((V)((((Truthy(InvokeC(NewRegExp(RX4, "dance", ""), "test", ref _mc1364[228], GetC(GetC(I_1043, "cur", ref _ic1131[1552]), "name", ref _ic1131[1553]))) ? 1D : 0D) - ToNum((GetC(I_1043, "pj", ref _ic1131[1554]) is var _t3301 && Truthy(_t3301) ? _t3301 : ((V)(0D))))) * Min(1D, (pdt_3279 * 5D)))))), ref _ic1131[1555]);
pj_3280 = H417(ToNum(GetC(I_1043, "pj", ref _ic1131[1556])));
fb_3281 = (ToNum(Add(pcy_3272, pr_3273)) - 1D);
td_3282 = ((((FdLibm.Sin((t_3278 * 1.3)) * 6D) * (1D - pj_3280)) + ((FdLibm.Sin(((t_3278 * System.Math.PI) * 2D)) * 9D) * pj_3280)) + (H419(ToNum((GetC(I_1043, "ed", ref _ic1131[1557]) is var _t3302 && Truthy(_t3302) ? _t3302 : ((V)(0D)))), (-4D), 4D) * 2D));
tl_3283 = (td_3282 * D2R_11);
ca_3284 = FdLibm.Cos(tl_3283);
sa_3285 = FdLibm.Sin(tl_3283);
sq_3286 = ((((FdLibm.Sin((t_3278 * 2.6)) * 0.03) * (1D - pj_3280)) - ((H419(ToNum((GetC(P_1044, "sq", ref _ic1131[1558]) is var _t3303 && Truthy(_t3303) ? _t3303 : ((V)(0D)))), (-0.3), 0.3) * 0.7) * pj_3280)) + (H419(ToNum((GetC(I_1043, "ld", ref _ic1131[1559]) is var _t3304 && Truthy(_t3304) ? _t3304 : ((V)(0D)))), (-6D), 6D) * 0.008));
bl_3287 = (((ToNum(now_1045) % 3400D) < 150D) ? 0.12 : 1D);
InvokeC(GetC(E_1048, "pup", ref _ic1131[1590]), "forEach", ref _mc1364[229], Fn((V _arrowThis3313, int _argc3305, V el_3311, V i_3312, V _a3309, V _a3310, V[] _rest3306) => {
IC[] _ic3319 = _ic;
V h_3314 = default;
double ea_3315 = 0;
double ec_3316 = 0;
double es_3317 = 0;
double cs_3318 = 0;
h_3314 = GetK(GetC(D_1046, "pup", ref _ic3319[1560]), i_3312);
ea_3315 = (Truthy(GetC(h_3314, "ear", ref _ic3319[1563])) ? ((((-ToNum(GetI(GetC(h_3314, "ear", ref _ic3319[1561]), 2))) * (((5D + ((FdLibm.Sin(((t_3278 * 2.6) - 0.9)) * 5D) * (1D - pj_3280))) + ((System.Math.Abs(FdLibm.Sin((((t_3278 * System.Math.PI) * 2D) - 0.6))) * 16D) * pj_3280)) + (H419(ToNum((GetC(I_1043, "ld", ref _ic3319[1562]) is var _t3320 && Truthy(_t3320) ? _t3320 : ((V)(0D)))), (-6D), 6D) * 1.2))) * D2R_11) - ((td_3282 * 0.5) * D2R_11)) : 0D);
ec_3316 = FdLibm.Cos(ea_3315);
es_3317 = FdLibm.Sin(ea_3315);
cs_3318 = (Truthy(GetC(h_3314, "cheek", ref _ic3319[1564])) ? (1D + (pj_3280 * 0.18)) : 1D);
if (Truthy((((GetC(h_3314, "shine", ref _ic3319[1565]) is var _t3321 && Truthy(_t3321) ? _t3321 : GetC(h_3314, "mouthLine", ref _ic3319[1566])) is var _t3322 && Truthy(_t3322) ? _t3322 : GetC(h_3314, "joy", ref _ic3319[1567])) is var _t3323 && Truthy(_t3323) ? _t3323 : GetC(h_3314, "cheek", ref _ic3319[1568])))) {
Call(set_1105, V.Undef, el_3311, ((V)("opacity")), ((V)(H423((Truthy(GetC(h_3314, "joy", ref _ic3319[1572])) ? pj_3280 : (Truthy(GetC(h_3314, "cheek", ref _ic3319[1571])) ? Min(1D, ToNum(Add((GetC(h_3314, "op", ref _ic3319[1569]) is var _t3324 && Truthy(_t3324) ? _t3324 : ((V)(1D))), ((V)((pj_3280 * 0.4)))))) : (ToNum((GetC(h_3314, "op", ref _ic3319[1570]) is var _t3325 && Truthy(_t3325) ? _t3325 : ((V)(1D)))) * (1D - pj_3280))))))));
}
Call(set_1105, V.Undef, el_3311, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1047, "pup", ref _ic3319[1573]), i_3312), FnTup((V _arrowThis3334, int _argc3326, V x_3332, V y_3333, V _a3330, V _a3331, V[] _rest3327) => {
IC[] _ic3344 = _ic;
double u0_3335 = 0;
double v0_3336 = 0;
double zp_3337 = 0;
double p_3338 = 0;
double q_3339 = 0;
double dx_3340 = 0;
double v_3341 = 0;
double wc_3342 = 0;
double zb_3343 = 0;
if (Truthy(GetC(h_3314, "eye", ref _ic3344[1574]))) {
double dy_3345 = 0;
dy_3345 = (ToNum(y_3333) - ToNum(GetI(GetC(h_3314, "eye", ref _ic3344[1575]), 1)));
y_3333 = ((V)(((ToNum(GetI(GetC(h_3314, "eye", ref _ic3344[1576]), 1)) - (pj_3280 * 0.5)) + (dy_3345 * ((dy_3345 > 0D) ? (bl_3287 * (1D - (1.75 * pj_3280))) : bl_3287)))));
}
if (Truthy(GetC(h_3314, "joy", ref _ic3344[1577]))) {
y_3333 = Add(GetI(GetC(h_3314, "joy", ref _ic3344[1578]), 1), ((V)(((ToNum(y_3333) - ToNum(GetI(GetC(h_3314, "joy", ref _ic3344[1579]), 1))) * Max(0.05, pj_3280)))));
}
if (Truthy(GetC(h_3314, "cheek", ref _ic3344[1580]))) {
x_3332 = Add(GetI(GetC(h_3314, "cheek", ref _ic3344[1581]), 0), ((V)(((ToNum(x_3332) - ToNum(GetI(GetC(h_3314, "cheek", ref _ic3344[1582]), 0))) * cs_3318))));
y_3333 = Add(GetI(GetC(h_3314, "cheek", ref _ic3344[1583]), 1), ((V)(((ToNum(y_3333) - ToNum(GetI(GetC(h_3314, "cheek", ref _ic3344[1584]), 1))) * cs_3318))));
}
if (Truthy(GetC(h_3314, "ear", ref _ic3344[1585]))) {
double p_3346 = 0;
double q_3347 = 0;
p_3346 = (ToNum(x_3332) - ToNum(GetI(GetC(h_3314, "ear", ref _ic3344[1586]), 0)));
q_3347 = (ToNum(y_3333) - ToNum(GetI(GetC(h_3314, "ear", ref _ic3344[1587]), 1)));
x_3332 = ((V)((ToNum(Add(GetI(GetC(h_3314, "ear", ref _ic3344[1588]), 0), ((V)((p_3346 * ec_3316))))) - (q_3347 * es_3317))));
y_3333 = Add(Add(GetI(GetC(h_3314, "ear", ref _ic3344[1589]), 1), ((V)((p_3346 * es_3317)))), ((V)((q_3347 * ec_3316))));
}
u0_3335 = (ToNum(x_3332) - ToNum(pcx_3271));
v0_3336 = (ToNum(y_3333) - ToNum(pcy_3272));
zp_3337 = ((System.Math.Sqrt(Max(0D, (1D - (((u0_3335 * u0_3335) + (v0_3336 * v0_3336)) / (ToNum(pr_3273) * ToNum(pr_3273)))))) * ToNum(pr_3273)) * 0.5);
x_3332 = Add(pcx_3271, ((V)((u0_3335 * (1D - (sq_3286 * 0.5))))));
y_3333 = ((V)((fb_3281 + ((ToNum(y_3333) - fb_3281) * (1D + sq_3286)))));
p_3338 = (ToNum(x_3332) - ToNum(pcx_3271));
q_3339 = (ToNum(y_3333) - fb_3281);
x_3332 = ((V)((ToNum(Add(pcx_3271, ((V)((p_3338 * ca_3284))))) - (q_3339 * sa_3285))));
y_3333 = ((V)(((fb_3281 + (p_3338 * sa_3285)) + (q_3339 * ca_3284))));
dx_3340 = (ToNum(x_3332) - ToNum(BX_3274));
v_3341 = H419(((ToNum(y_3333) - ToNum(BY_3275)) / ToNum(BH_3277)), (-1D), 1D);
wc_3342 = (ToNum(BW_3276) * System.Math.Sqrt((1D - ((v_3341 * v_3341) * 0.36))));
zb_3343 = System.Math.Sqrt(Max(0D, ((wc_3342 * wc_3342) - (dx_3340 * dx_3340))));
return CallT(glob_1083, V.Undef, Add(Add(BX_3274, ((V)((dx_3340 * cyb_1066)))), ((V)(((zb_3343 + zp_3337) * syb_1067)))), y_3333);
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
Call(set_1105, V.Undef, GetC(GetC(I_1043, "pg", ref _ic1131[1591]), "pup", ref _ic1131[1592]), ((V)("opacity")), ((V)(H423(H417(((cyb_1066 + 0.15) / 0.35))))));
}
if (Truthy(GetC(E_1048, "cr", ref _ic1131[1593]))) {
V C_3348 = default;
V Q_3349 = default;
double N_3350 = 0;
V W_3351 = default;
V ty_3352 = default;
V keys2_3353 = default;
V RB_3354 = default;
V rS_3355 = default;
V pt_3356 = default;
V dep_3357 = default;
V P2_3358 = default;
V hx_3359 = default;
V cD_3360 = default;
V cB_3361 = default;
V cL_3362 = default;
V mix_3363 = default;
V vis_3364 = default;
double k0_3365 = 0;
V run_3366 = default;
V line_3367 = default;
Call(set_1105, V.Undef, GetI(GetC(GetC(E_1048, "cr", ref _ic1131[1594]), "mk", ref _ic1131[1595]), 0), ((V)("d")), InvokeC(GetC(E_1048, "body", ref _ic1131[1596]), "getAttribute", ref _mc1364[230], ((V)("d"))));
Call(set_1105, V.Undef, GetI(GetC(GetC(E_1048, "cr", ref _ic1131[1597]), "mk", ref _ic1131[1598]), 1), ((V)("d")), skD_1108);
C_3348 = GetC(GetC(D_1046, "collar", ref _ic1131[1599]), "ring", ref _ic1131[1600]);
Q_3349 = GetC(E_1048, "cr", ref _ic1131[1601]);
N_3350 = 48D;
W_3351 = GetC(C_3348, "w", ref _ic1131[1602]);
ty_3352 = Fn((V _arrowThis3375, int _argc3368, V t_3374, V _a3371, V _a3372, V _a3373, V[] _rest3369) => {
IC[] _ic3377 = _ic;
double c_3376 = 0;
c_3376 = FdLibm.Cos(ToNum(t_3374));
return Add(GetC(C_3348, "ys", ref _ic3377[1603]), ((V)(((ToNum(((c_3376 >= 0D) ? GetC(C_3348, "af", ref _ic3377[1604]) : GetC(C_3348, "ab", ref _ic3377[1605]))) * c_3376) * c_3376))));
return default;
}, 1, "", true);
keys2_3353 = keys_1111;
SetC(keys2_3353, "collar", ((V)(1.5)), ref _ic1131[1606]);
RB_3354 = GetC(D_1046, "body", ref _ic1131[1607]);
rS_3355 = Fn((V _arrowThis3385, int _argc3378, V y_3384, V _a3381, V _a3382, V _a3383, V[] _rest3379) => {
IC[] _ic3388 = _ic;
double a_3386 = 0;
double b_3387 = 0;
a_3386 = ((ToNum(y_3384) - ToNum(HY_1052)) / ToNum(SRY_1056));
b_3387 = ((ToNum(y_3384) - ToNum(GetI(RB_3354, 1))) / ToNum(GetI(RB_3354, 3)));
return Add(((V)(Max((((a_3386 * a_3386) < 1D) ? (ToNum(SR_1054) * System.Math.Sqrt((1D - (a_3386 * a_3386)))) : 0D), (((b_3387 * b_3387) < 1D) ? (ToNum(GetI(RB_3354, 2)) * System.Math.Sqrt((1D - (b_3387 * b_3387)))) : 0D)))), (GetC(C_3348, "pad", ref _ic3388[1608]) is var _t3389 && Truthy(_t3389) ? _t3389 : ((V)(0.25))));
return default;
}, 1, "", true);
pt_3356 = FnTup((V _arrowThis3398, int _argc3390, V t_3396, V dy_3397, V _a3394, V _a3395, V[] _rest3391) => {
V y_3399 = default;
V r_3400 = default;
y_3399 = Add(Call(ty_3352, V.Undef, t_3396), dy_3397);
r_3400 = Call(rS_3355, V.Undef, y_3399);
return CallT(byw_1103, V.Undef, ((V)((50D + (ToNum(r_3400) * FdLibm.Sin(ToNum(t_3396)))))), y_3399, ((V)((ToNum(r_3400) * FdLibm.Cos(ToNum(t_3396))))));
return default;
}, 2, "", true);
dep_3357 = Fn((V _arrowThis3408, int _argc3401, V t_3407, V _a3404, V _a3405, V _a3406, V[] _rest3402) => {
IC[] _ic3409 = _ic;
return ((V)(((((-ToNum(GetC(C_3348, "rx", ref _ic3409[1609]))) * FdLibm.Sin(ToNum(t_3407))) * syb_1067) + ((ToNum(GetC(C_3348, "rz", ref _ic3409[1610])) * FdLibm.Cos(ToNum(t_3407))) * cyb_1066))));
}, 1, "", true);
P2_3358 = Fn((V _arrowThis3417, int _argc3410, V q_3416, V _a3413, V _a3414, V _a3415, V[] _rest3411) => {
return ((V)(JsStrBuf.Begin().N(H423(ToNum(GetI(q_3416, 0)))).S(" ").N(H423(ToNum(GetI(q_3416, 1)))).End()));
}, 1, "", true);
hx_3359 = FnTup((V _arrowThis3425, int _argc3418, V c_3424, V _a3421, V _a3422, V _a3423, V[] _rest3419) => {
MC[] _mc3426 = _mc;
return new Tup(((V)(ParseInt(InvokeC(c_3424, "slice", ref _mc3426[231], ((V)(1D)), ((V)(3D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3424, "slice", ref _mc3426[232], ((V)(3D)), ((V)(5D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3424, "slice", ref _mc3426[233], ((V)(5D)), ((V)(7D))), ((V)(16D))))));
}, 1, "", true);
cD_3360 = Call(hx_3359, V.Undef, GetC(C_3348, "dark", ref _ic1131[1611]));
cB_3361 = Call(hx_3359, V.Undef, GetC(GetC(D_1046, "collar", ref _ic1131[1612]), "fill", ref _ic1131[1613]));
cL_3362 = Call(hx_3359, V.Undef, GetC(C_3348, "light", ref _ic1131[1614]));
mix_3363 = Fn((V _arrowThis3436, int _argc3427, V a_3433, V b_3434, V f_3435, V _a3432, V[] _rest3428) => {
MC[] _mc3446 = _mc;
return InvokeC(a_3433, "map", ref _mc3446[234], Fn((V _arrowThis3445, int _argc3437, V v_3443, V i_3444, V _a3441, V _a3442, V[] _rest3438) => {
return ((V)(Round(ToNum(Add(v_3443, ((V)(((ToNum(GetK(b_3434, i_3444)) - ToNum(v_3443)) * ToNum(f_3435)))))))));
}, 2, "", true));
}, 3, "", true);
vis_3364 = Arr();
{
double i_3447 = 0;
i_3447 = 0D;
while (true) {
if (!((i_3447 < N_3350))) break;
double t0_3449 = 0;
double t1_3450 = 0;
double tm_3451 = 0;
V seg_3452 = default;
double nx_3453 = 0;
double nz_3454 = 0;
double lam_3455 = 0;
V col_3456 = default;
V cs_3457 = default;
t0_3449 = ((i_3447 / N_3350) * TAU_12);
t1_3450 = (((i_3447 + 1D) / N_3350) * TAU_12);
tm_3451 = ((t0_3449 + t1_3450) / 2D);
seg_3452 = GetIdx(GetC(Q_3349, "segs", ref _ic1131[1615]), i_3447);
if (LeN(Call(dep_3357, V.Undef, ((V)(tm_3451))), 0D)) {
InvokeC(seg_3452, "setAttribute", ref _mc1364[235], ((V)("d")), ((V)("")));
goto _cont3448;
}
PushC(vis_3364, ref _mc1364[236], ((V)(i_3447)));
nx_3453 = ((FdLibm.Sin(tm_3451) * cyb_1066) + (FdLibm.Cos(tm_3451) * syb_1067));
nz_3454 = (((-FdLibm.Sin(tm_3451)) * syb_1067) + (FdLibm.Cos(tm_3451) * cyb_1066));
lam_3455 = H419(((((-0.42) * nx_3453) + (0.9 * nz_3454)) / 0.993), 0D, 1D);
col_3456 = ((lam_3455 < 0.6) ? Call(mix_3363, V.Undef, cD_3360, cB_3361, ((V)((lam_3455 / 0.6)))) : Call(mix_3363, V.Undef, cB_3361, cL_3362, ((V)((((lam_3455 - 0.6) / 0.4) * 0.45)))));
cs_3457 = ((V)(JsStrBuf.Begin().S("rgb(").V(InvokeC(col_3456, "join", ref _mc1364[237], ((V)(",")))).S(")").End()));
Call(set_1105, V.Undef, seg_3452, ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3356, V.Undef, ((V)(t0_3449)), ((V)(0D))), Call(pt_3356, V.Undef, ((V)(t1_3450)), ((V)(0D))), Call(pt_3356, V.Undef, ((V)(t1_3450)), W_3351), Call(pt_3356, V.Undef, ((V)(t0_3449)), W_3351)), "map", ref _mc1364[238], P2_3358), "join", ref _mc1364[239], ((V)("L")))).S("Z").End())));
Call(set_1105, V.Undef, seg_3452, ((V)("fill")), cs_3457);
Call(set_1105, V.Undef, seg_3452, ((V)("stroke")), cs_3457);
_cont3448: ;
i_3447++;
}
}
k0_3365 = 0D;
{
double j_3458 = 0;
j_3458 = 0D;
while (true) {
if (!(Lt(((V)(j_3458)), GetLen(vis_3364)))) break;
if (!SEqN(GetIdx(vis_3364, ((ToNum(Add(((V)(j_3458)), GetLen(vis_3364))) - 1D) % ToNum(GetLen(vis_3364)))), ((ToNum(Add(GetIdx(vis_3364, j_3458), ((V)(N_3350)))) - 1D) % N_3350))) {
k0_3365 = j_3458;
break;
}
j_3458++;
}
}
run_3366 = InvokeC(InvokeC(vis_3364, "slice", ref _mc1364[241], ((V)(k0_3365))), "concat", ref _mc1364[242], InvokeC(vis_3364, "slice", ref _mc1364[240], ((V)(0D)), ((V)(k0_3365))));
line_3367 = Fn((V _arrowThis3467, int _argc3460, V dy_3466, V _a3463, V _a3464, V _a3465, V[] _rest3461) => {
MC[] _mc3476 = _mc;
return ((V)((Truthy(GetLen(run_3366)) ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(run_3366, "map", ref _mc3476[243], Fn((V _arrowThis3475, int _argc3468, V i_3474, V _a3471, V _a3472, V _a3473, V[] _rest3469) => {
return Call(P2_3358, V.Undef, Call(pt_3356, V.Undef, ((V)(((ToNum(i_3474) / N_3350) * TAU_12))), dy_3466));
}, 1, "", true)), "concat", ref _mc3476[244], Arr(Call(P2_3358, V.Undef, Call(pt_3356, V.Undef, ((V)(((ToNum(Add(GetIdx(run_3366, (ToNum(GetLen(run_3366)) - 1D)), ((V)(1D)))) / N_3350) * TAU_12))), dy_3466)))), "join", ref _mc3476[245], ((V)("L")))).End() : "")));
}, 1, "", true);
Call(set_1105, V.Undef, GetC(Q_3349, "sh", ref _ic1131[1616]), ((V)("d")), Call(line_3367, V.Undef, Add(W_3351, ((V)(0.7)))));
Call(set_1105, V.Undef, GetC(Q_3349, "hl", ref _ic1131[1617]), ((V)("d")), Call(line_3367, V.Undef, ((V)(0.45))));
Call(set_1105, V.Undef, GetC(Q_3349, "lo", ref _ic1131[1618]), ((V)("d")), Call(line_3367, V.Undef, ((V)((ToNum(W_3351) - 0.35)))));
Call(set_1105, V.Undef, GetC(Q_3349, "st", ref _ic1131[1619]), ((V)("d")), Call(line_3367, V.Undef, ((V)((ToNum(W_3351) * 0.5)))));
{
V db_3477 = default;
double o_3478 = 0;
double d1_3479 = 0;
double d2_3480 = 0;
V Bq_3481 = default;
db_3477 = Call(dep_3357, V.Undef, ((V)(System.Math.PI)));
o_3478 = H417(((ToNum(db_3477) - 5D) / 5D));
d1_3479 = (2.4 / ToNum(GetC(C_3348, "rz", ref _ic1131[1620])));
d2_3480 = (1.25 / ToNum(GetC(C_3348, "rz", ref _ic1131[1621])));
Bq_3481 = Fn((V _arrowThis3491, int _argc3482, V a_3488, V y0_3489, V y1_3490, V _a3487, V[] _rest3483) => {
MC[] _mc3492 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3356, V.Undef, ((V)((System.Math.PI - ToNum(a_3488)))), y0_3489), Call(pt_3356, V.Undef, Add(((V)(System.Math.PI)), a_3488), y0_3489), Call(pt_3356, V.Undef, Add(((V)(System.Math.PI)), a_3488), y1_3490), Call(pt_3356, V.Undef, ((V)((System.Math.PI - ToNum(a_3488)))), y1_3490)), "map", ref _mc3492[246], P2_3358), "join", ref _mc3492[247], ((V)("L")))).S("Z").End()));
}, 3, "", true);
if ((o_3478 > 0.01)) {
Call(set_1105, V.Undef, GetC(Q_3349, "bk", ref _ic1131[1622]), ((V)("d")), Call(Bq_3481, V.Undef, ((V)(d1_3479)), ((V)((-0.9))), Add(W_3351, ((V)(0.9)))));
Call(set_1105, V.Undef, GetC(Q_3349, "bki", ref _ic1131[1623]), ((V)("d")), Call(Bq_3481, V.Undef, ((V)(d2_3480)), ((V)(0.25)), ((V)((ToNum(W_3351) - 0.25)))));
Call(set_1105, V.Undef, GetC(Q_3349, "bkp", ref _ic1131[1624]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(P2_3358, V.Undef, Call(pt_3356, V.Undef, ((V)((System.Math.PI - d2_3480))), ((V)((ToNum(W_3351) / 2D)))))).S("L").V(Call(P2_3358, V.Undef, Call(pt_3356, V.Undef, ((V)((System.Math.PI + (d1_3479 * 0.15)))), ((V)((ToNum(W_3351) / 2D)))))).End())));
} else {
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1364[248], Fn((V _arrowThis3500, int _argc3493, V k_3499, V _a3496, V _a3497, V _a3498, V[] _rest3494) => {
return Call(set_1105, V.Undef, GetK(Q_3349, k_3499), ((V)("d")), ((V)("")));
}, 1, "", true));
}
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1364[249], Fn((V _arrowThis3508, int _argc3501, V k_3507, V _a3504, V _a3505, V _a3506, V[] _rest3502) => {
return Call(set_1105, V.Undef, GetK(Q_3349, k_3507), ((V)("opacity")), ((V)(H423(o_3478))));
}, 1, "", true));
}
{
V T_3509 = default;
Tup A_3510 = default;
V df_3511 = default;
double o_3512 = 0;
V G2_3513 = default;
double dt_3514 = 0;
double vx_3515 = 0;
double vy_3516 = 0;
double ax_3517 = 0;
double ay_3518 = 0;
V Lh_3519 = default;
double g_3520 = 0;
V a_3521 = default;
Tup rc_3522 = default;
V tc_3523 = default;
double fx_3524 = 0;
V rot_3525 = default;
T_3509 = GetC(D_1046, "tag", ref _ic1131[1625]);
A_3510 = CallT(pt_3356, V.Undef, ((V)(0D)), Add(W_3351, ((V)(0.2))));
df_3511 = Call(dep_3357, V.Undef, ((V)(0D)));
o_3512 = H417(((cyb_1066 + 0.06) / 0.16));
G2_3513 = (GetC(I_1043, "tgp", ref _ic1131[1626]) is var _t3526 && Truthy(_t3526) ? _t3526 : SetC(I_1043, "tgp", Lit(ref _sh[24], _ln[24], ((V)(0D)), ((V)(0D)), A_3510.Get(0), A_3510.Get(1), ((V)(0D)), ((V)(0D)), now_1045), ref _ic1131[1627]));
dt_3514 = H419(((ToNum(now_1045) - ToNum(GetC(G2_3513, "t", ref _ic1131[1628]))) / 1000D), 0.001, 0.05);
vx_3515 = ((ToNum(A_3510.Get(0)) - ToNum(GetC(G2_3513, "x", ref _ic1131[1629]))) / dt_3514);
vy_3516 = ((ToNum(A_3510.Get(1)) - ToNum(GetC(G2_3513, "y", ref _ic1131[1630]))) / dt_3514);
ax_3517 = H419(((vx_3515 - ToNum(GetC(G2_3513, "vx", ref _ic1131[1631]))) / dt_3514), (-4000D), 4000D);
ay_3518 = H419(((vy_3516 - ToNum(GetC(G2_3513, "vy", ref _ic1131[1632]))) / dt_3514), (-4000D), 4000D);
Lh_3519 = Add(GetC(T_3509, "r", ref _ic1131[1633]), ((V)(1.7)));
g_3520 = 700D;
OpSetC(G2_3513, "v", 0, ((V)(((((((-(g_3520 - ay_3518)) / ToNum(Lh_3519)) * FdLibm.Sin(ToNum(GetC(G2_3513, "a", ref _ic1131[1634])))) - ((ax_3517 / ToNum(Lh_3519)) * FdLibm.Cos(ToNum(GetC(G2_3513, "a", ref _ic1131[1635]))))) - (3.2 * ToNum(GetC(G2_3513, "v", ref _ic1131[1636])))) * dt_3514))), ref _ic1131[1637]);
SetC(G2_3513, "a", ((V)(H419(ToNum(Add(GetC(G2_3513, "a", ref _ic1131[1638]), ((V)((ToNum(GetC(G2_3513, "v", ref _ic1131[1639])) * dt_3514))))), (-0.95), 0.95))), ref _ic1131[1640]);
SetC(G2_3513, "x", A_3510.Get(0), ref _ic1131[1641]);
SetC(G2_3513, "y", A_3510.Get(1), ref _ic1131[1642]);
SetC(G2_3513, "vx", ((V)(vx_3515)), ref _ic1131[1643]);
SetC(G2_3513, "vy", ((V)(vy_3516)), ref _ic1131[1644]);
SetC(G2_3513, "t", now_1045, ref _ic1131[1645]);
a_3521 = Add(GetC(G2_3513, "a", ref _ic1131[1646]), ((V)((FdLibm.Sin((ToNum(now_1045) / 900D)) * 0.035))));
rc_3522 = new Tup(Add(A_3510.Get(0), ((V)((FdLibm.Sin(ToNum(a_3521)) * 1.1)))), Add(A_3510.Get(1), ((V)((FdLibm.Cos(ToNum(a_3521)) * 1.1)))));
tc_3523 = Arr(Add(A_3510.Get(0), ((V)((FdLibm.Sin(ToNum(a_3521)) * ToNum(Lh_3519))))), Add(A_3510.Get(1), ((V)((FdLibm.Cos(ToNum(a_3521)) * ToNum(Lh_3519))))));
fx_3524 = (0.22 + (0.78 * System.Math.Abs(cyb_1066)));
rot_3525 = ((V)(JsStrBuf.Begin().S("rotate(").N(H423(((-ToNum(a_3521)) / D2R_11))).S(" ").V(InvokeC(Call(P2_3358, V.Undef, tc_3523), "replace", ref _mc1364[250], ((V)(" ")), ((V)(" ")))).S(")").End()));
Call(set_1105, V.Undef, GetC(Q_3349, "rg", ref _ic1131[1647]), ((V)("cx")), ((V)(H423(ToNum(rc_3522.Get(0))))));
Call(set_1105, V.Undef, GetC(Q_3349, "rg", ref _ic1131[1648]), ((V)("cy")), ((V)(H423(ToNum(rc_3522.Get(1))))));
Call(set_1105, V.Undef, GetC(Q_3349, "rg", ref _ic1131[1649]), ((V)("rx")), ((V)(H423((1.05 * fx_3524)))));
Call(set_1105, V.Undef, GetC(Q_3349, "rg", ref _ic1131[1650]), ((V)("ry")), ((V)(1.05)));
InvokeC(Arr(Arr(GetC(Q_3349, "tg", ref _ic1131[1653]), ((V)(1D))), Arr(GetC(Q_3349, "ti", ref _ic1131[1654]), ((V)(0.62)))), "forEach", ref _mc1364[251], Fn((V _arrowThis3538, int _argc3527, V _a3529, V _a3530, V _a3531, V _a3532, V[] _rest3528) => {
IC[] _ic3539 = _ic;
V e_3535 = default;
V k_3537 = default;
{ V _t3533 = ListOf(_a3529);
{ V _t3534 = GetIdx(_t3533, 0D);
e_3535 = _t3534; }
{ V _t3536 = GetIdx(_t3533, 1D);
k_3537 = _t3536; }
}
Call(set_1105, V.Undef, e_3535, ((V)("cx")), ((V)(H423(ToNum(GetI(tc_3523, 0))))));
Call(set_1105, V.Undef, e_3535, ((V)("cy")), ((V)(H423(ToNum(GetI(tc_3523, 1))))));
Call(set_1105, V.Undef, e_3535, ((V)("rx")), ((V)(H423(((ToNum(GetC(T_3509, "r", ref _ic3539[1651])) * ToNum(k_3537)) * fx_3524)))));
Call(set_1105, V.Undef, e_3535, ((V)("ry")), ((V)(H423((ToNum(GetC(T_3509, "r", ref _ic3539[1652])) * ToNum(k_3537))))));
Call(set_1105, V.Undef, e_3535, ((V)("transform")), rot_3525);
return default;
}, 1, "", true));
Call(set_1105, V.Undef, GetC(Q_3349, "gl", ref _ic1131[1655]), ((V)("cx")), ((V)(H423((ToNum(GetI(tc_3523, 0)) - ((ToNum(GetC(T_3509, "r", ref _ic1131[1656])) * 0.38) * fx_3524))))));
Call(set_1105, V.Undef, GetC(Q_3349, "gl", ref _ic1131[1657]), ((V)("cy")), ((V)(H423((ToNum(GetI(tc_3523, 1)) - (ToNum(GetC(T_3509, "r", ref _ic1131[1658])) * 0.42))))));
Call(set_1105, V.Undef, GetC(Q_3349, "gl", ref _ic1131[1659]), ((V)("rx")), ((V)(H423(((ToNum(GetC(T_3509, "r", ref _ic1131[1660])) * 0.3) * fx_3524)))));
Call(set_1105, V.Undef, GetC(Q_3349, "gl", ref _ic1131[1661]), ((V)("ry")), ((V)(H423((ToNum(GetC(T_3509, "r", ref _ic1131[1662])) * 0.2)))));
Call(set_1105, V.Undef, GetC(Q_3349, "gl", ref _ic1131[1663]), ((V)("transform")), rot_3525);
InvokeC(Arr(GetC(Q_3349, "rg", ref _ic1131[1664]), GetC(Q_3349, "tg", ref _ic1131[1665]), GetC(Q_3349, "ti", ref _ic1131[1666])), "forEach", ref _mc1364[252], Fn((V _arrowThis3547, int _argc3540, V e_3546, V _a3543, V _a3544, V _a3545, V[] _rest3541) => {
return Call(set_1105, V.Undef, e_3546, ((V)("opacity")), ((V)(H423(o_3512))));
}, 1, "", true));
Call(set_1105, V.Undef, GetC(Q_3349, "gl", ref _ic1131[1667]), ((V)("opacity")), ((V)(H423((o_3512 * 0.75)))));
}
}
if (Truthy(GetC(E_1048, "collar", ref _ic1131[1668]))) {
if (Truthy(GetC(GetC(D_1046, "collar", ref _ic1131[1669]), "head", ref _ic1131[1670]))) {
V T_3548 = default;
double fa_3549 = 0;
double ca_3550 = 0;
double sa_3551 = 0;
double fl_3552 = 0;
T_3548 = (GetC(D_1046, "tag", ref _ic1131[1671]) is var _t3553 && Truthy(_t3553) ? _t3553 : Lit(ref _sh[25], _ln[25], ((V)(50D)), ((V)(66D))));
fa_3549 = (((((((-ToNum((GetC(I_1043, "ed", ref _ic1131[1672]) is var _t3554 && Truthy(_t3554) ? _t3554 : ((V)(0D))))) * 4D) + (ToNum(GetC(P_1044, "lean", ref _ic1131[1673])) * 1.5)) + (ToNum(GetC(P_1044, "htilt", ref _ic1131[1674])) * 0.4)) - (ToNum((GetC(I_1043, "ld", ref _ic1131[1675]) is var _t3555 && Truthy(_t3555) ? _t3555 : ((V)(0D)))) * 1.2)) + (FdLibm.Sin((ToNum(now_1045) / 520D)) * 2D)) * D2R_11);
ca_3550 = FdLibm.Cos(fa_3549);
sa_3551 = FdLibm.Sin(fa_3549);
fl_3552 = ((1D + (FdLibm.Sin((ToNum(now_1045) / 430D)) * 0.05)) + (H419(ToNum((GetC(I_1043, "ld", ref _ic1131[1676]) is var _t3556 && Truthy(_t3556) ? _t3556 : ((V)(0D)))), (-10D), 10D) * 0.012));
Call(set_1105, V.Undef, GetC(E_1048, "collar", ref _ic1131[1677]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1047, "collar", ref _ic1131[1678]), FnTup((V _arrowThis3565, int _argc3557, V x_3563, V y_3564, V _a3561, V _a3562, V[] _rest3558) => {
IC[] _ic3568 = _ic;
double u_3566 = 0;
double v_3567 = 0;
u_3566 = ((ToNum(x_3563) - ToNum(GetC(T_3548, "x", ref _ic3568[1679]))) * fl_3552);
v_3567 = (ToNum(y_3564) - ToNum(GetC(T_3548, "y", ref _ic3568[1680])));
return CallT(face_1093, V.Undef, ((V)((ToNum(Add(GetC(T_3548, "x", ref _ic3568[1681]), ((V)((u_3566 * ca_3550))))) - (v_3567 * sa_3551)))), Add(Add(GetC(T_3548, "y", ref _ic3568[1682]), ((V)((u_3566 * sa_3551)))), ((V)((v_3567 * ca_3550)))));
return default;
}, 2, "", true)));
Call(set_1105, V.Undef, GetC(E_1048, "collar", ref _ic1131[1683]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1097, V.Undef, GetC(T_3548, "x", ref _ic1131[1684]), GetC(T_3548, "y", ref _ic1131[1685])))))));
} else {
if (Truthy(GetC(GetC(D_1046, "collar", ref _ic1131[1686]), "body", ref _ic1131[1687]))) {
V T_3569 = default;
V cz_3570 = default;
double fa_3571 = 0;
double ca_3572 = 0;
double sa_3573 = 0;
double fl_3574 = 0;
T_3569 = GetC(D_1046, "tag", ref _ic1131[1688]);
cz_3570 = (GetC(GetC(D_1046, "collar", ref _ic1131[1689]), "z", ref _ic1131[1690]) is var _t3575 && Truthy(_t3575) ? _t3575 : ((V)(14D)));
fa_3571 = ((((FdLibm.Sin((ToNum(now_1045) / 520D)) * 3D) + (ToNum(GetC(P_1044, "lean", ref _ic1131[1691])) * 1.5)) - (ToNum((GetC(I_1043, "ld", ref _ic1131[1692]) is var _t3576 && Truthy(_t3576) ? _t3576 : ((V)(0D)))) * 1.2)) * D2R_11);
ca_3572 = FdLibm.Cos(fa_3571);
sa_3573 = FdLibm.Sin(fa_3571);
fl_3574 = (1D + (FdLibm.Sin((ToNum(now_1045) / 430D)) * 0.05));
Call(set_1105, V.Undef, GetC(E_1048, "collar", ref _ic1131[1693]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1047, "collar", ref _ic1131[1694]), FnTup((V _arrowThis3585, int _argc3577, V x_3583, V y_3584, V _a3581, V _a3582, V[] _rest3578) => {
IC[] _ic3588 = _ic;
double u_3586 = 0;
double v_3587 = 0;
u_3586 = ((ToNum(x_3583) - ToNum(GetC(T_3569, "x", ref _ic3588[1695]))) * fl_3574);
v_3587 = (ToNum(y_3584) - ToNum(GetC(T_3569, "y", ref _ic3588[1696])));
return CallT(byw_1103, V.Undef, ((V)((ToNum(Add(GetC(T_3569, "x", ref _ic3588[1697]), ((V)((u_3586 * ca_3572))))) - (v_3587 * sa_3573)))), Add(Add(GetC(T_3569, "y", ref _ic3588[1698]), ((V)((u_3586 * sa_3573)))), ((V)((v_3587 * ca_3572)))), cz_3570);
return default;
}, 2, "", true)));
Call(set_1105, V.Undef, GetC(E_1048, "collar", ref _ic1131[1699]), ((V)("opacity")), ((V)(H423(H417((ToNum(Call(bywZ_1104, V.Undef, GetC(T_3569, "x", ref _ic1131[1700]), cz_3570)) / 4D))))));
} else {
Call(set_1105, V.Undef, GetC(E_1048, "collar", ref _ic1131[1701]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1047, "collar", ref _ic1131[1702]), glob_1083));
}
}
}
if (Truthy((GetC(E_1048, "tag", ref _ic1131[1703]) is var _t3589 && !Truthy(_t3589) ? _t3589 : GetC(GetC(D_1046, "collar", ref _ic1131[1704]), "head", ref _ic1131[1705])))) {
V T_3590 = default;
T_3590 = GetC(D_1046, "tag", ref _ic1131[1706]);
Call(set_1105, V.Undef, GetC(E_1048, "tag", ref _ic1131[1707]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, GetC(T_3590, "x", ref _ic1131[1708]), GetC(T_3590, "y", ref _ic1131[1709]), GetC(T_3590, "r", ref _ic1131[1710]), GetC(T_3590, "r", ref _ic1131[1711]), ((V)(0D)), ((V)(8D))), face_1093));
Call(set_1105, V.Undef, GetC(E_1048, "tag", ref _ic1131[1712]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1097, V.Undef, GetC(T_3590, "x", ref _ic1131[1713]), GetC(T_3590, "y", ref _ic1131[1714])))))));
} else {
if (Truthy((GetC(E_1048, "tag", ref _ic1131[1715]) is var _t3591 && !Truthy(_t3591) ? _t3591 : GetC(GetC(D_1046, "collar", ref _ic1131[1716]), "body", ref _ic1131[1717])))) {
V T_3592 = default;
V cz_3593 = default;
T_3592 = GetC(D_1046, "tag", ref _ic1131[1718]);
cz_3593 = Add((GetC(GetC(D_1046, "collar", ref _ic1131[1719]), "z", ref _ic1131[1720]) is var _t3594 && Truthy(_t3594) ? _t3594 : ((V)(14D))), ((V)(0.5)));
Call(set_1105, V.Undef, GetC(E_1048, "tag", ref _ic1131[1721]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, GetC(T_3592, "x", ref _ic1131[1722]), GetC(T_3592, "y", ref _ic1131[1723]), GetC(T_3592, "r", ref _ic1131[1724]), GetC(T_3592, "r", ref _ic1131[1725]), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis3603, int _argc3595, V x_3601, V y_3602, V _a3599, V _a3600, V[] _rest3596) => {
return CallT(byw_1103, V.Undef, x_3601, y_3602, cz_3593);
}, 2, "", true)));
Call(set_1105, V.Undef, GetC(E_1048, "tag", ref _ic1131[1726]), ((V)("opacity")), ((V)(H423(H417((ToNum(Call(bywZ_1104, V.Undef, GetC(T_3592, "x", ref _ic1131[1727]), cz_3593)) / 4D))))));
} else {
if (Truthy(GetC(E_1048, "tag", ref _ic1131[1728]))) {
V T_3604 = default;
double sw_3605 = 0;
double cz_3606 = 0;
V tx_3607 = default;
V ty_3608 = default;
double X_3609 = 0;
T_3604 = GetC(D_1046, "tag", ref _ic1131[1729]);
sw_3605 = ((((((-ToNum((GetC(I_1043, "ed", ref _ic1131[1730]) is var _t3610 && Truthy(_t3610) ? _t3610 : ((V)(0D))))) * 6D) + (FdLibm.Sin((ToNum(now_1045) / 360D)) * 4D)) + (ToNum(GetC(P_1044, "lean", ref _ic1131[1731])) * 2D)) - (ToNum((GetC(I_1043, "ld", ref _ic1131[1732]) is var _t3611 && Truthy(_t3611) ? _t3611 : ((V)(0D)))) * 1.5)) * D2R_11);
cz_3606 = 13D;
tx_3607 = Add(GetC(T_3604, "x", ref _ic1131[1733]), ((V)(((FdLibm.Sin(sw_3605) * ToNum(GetC(T_3604, "r", ref _ic1131[1734]))) * 1.2))));
ty_3608 = Add(GetC(T_3604, "y", ref _ic1131[1735]), ((V)(((FdLibm.Cos(sw_3605) - 1D) * ToNum(GetC(T_3604, "r", ref _ic1131[1736]))))));
X_3609 = ((50D + ((ToNum(tx_3607) - 50D) * cyb_1066)) + (cz_3606 * syb_1067));
Call(set_1105, V.Undef, GetC(E_1048, "tag", ref _ic1131[1737]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, ((V)(X_3609)), ty_3608, ((V)((ToNum(GetC(T_3604, "r", ref _ic1131[1738])) * (0.75 + (0.25 * System.Math.Abs(cyb_1066)))))), GetC(T_3604, "r", ref _ic1131[1739]), ((V)(0D)), ((V)(8D))), glob_1083));
Call(set_1105, V.Undef, GetC(E_1048, "tag", ref _ic1131[1740]), ((V)("opacity")), ((V)(H423(H417(((((-(ToNum(tx_3607) - 50D)) * syb_1067) + (cz_3606 * cyb_1066)) / 4D))))));
}
}
}
SetC(I_1043, "topW", Call(headT_1089, V.Undef, ((V)(50D)), GetC(D_1046, "top", ref _ic1131[1741])), ref _ic1131[1742]);
SetC(GetC(I_1043, "W", ref _ic1131[1744]), "head", GetC(I_1043, "topW", ref _ic1131[1743]), ref _ic1131[1745]);
gl_1128 = Max(0D, ToNum(GetC(P_1044, "lift", ref _ic1131[1746])));
Call(set_1105, V.Undef, GetC(I_1043, "shadow", ref _ic1131[1747]), ((V)("cx")), ((V)(H423(ToNum(Add(Add(((V)(50D)), GetC(P_1044, "x", ref _ic1131[1748])), ((V)((ToNum(GetC(P_1044, "lean", ref _ic1131[1749])) * 0.15)))))))));
Call(set_1105, V.Undef, GetC(I_1043, "shadow", ref _ic1131[1750]), ((V)("cy")), ((V)(H423(ToNum(Add(G_1049, ((V)(0.6))))))));
Call(set_1105, V.Undef, GetC(I_1043, "shadow", ref _ic1131[1751]), ((V)("rx")), ((V)(H423(((25D * (1D + (sq_1077 * 0.45))) * (1D - (gl_1128 / 70D)))))));
Call(set_1105, V.Undef, GetC(I_1043, "shadow", ref _ic1131[1752]), ((V)("ry")), ((V)(H423((3.6 * (1D - (gl_1128 / 90D)))))));
Call(set_1105, V.Undef, GetC(I_1043, "shadow", ref _ic1131[1753]), ((V)("opacity")), ((V)(H423((((0.2 * ToNum((Truthy((GetC(I_1043, "lt", ref _ic1131[1757]) is var _t3613 && !Truthy(_t3613) ? _t3613 : GetC(GetC(I_1043, "lt", ref _ic1131[1758]), "L", ref _ic1131[1759]))) ? (GetC(GetC(GetC(I_1043, "lt", ref _ic1131[1754]), "L", ref _ic1131[1755]), "contact", ref _ic1131[1756]) is var _t3612 && Truthy(_t3612) ? _t3612 : ((V)(1D))) : ((V)(1D))))) * (1D - (gl_1128 / 50D))) * (1D - H419(ToNum((GetC(P_1044, "dbb", ref _ic1131[1760]) is var _t3614 && Truthy(_t3614) ? _t3614 : ((V)(0D)))), 0D, 1D)))))));
if (Truthy(GetC(I_1043, "lt", ref _ic1131[1761]))) {
Call(litTick_105, V.Undef, I_1043, P_1044, G_1049, ((V)(sq_1077)), ((V)(gl_1128)));
}
if (Truthy((GetC(I_1043, "propArm", ref _ic1131[1762]) is var _t3615 && !Truthy(_t3615) ? _t3615 : (!GetK(keys_1111, GetC(I_1043, "propArm", ref _ic1131[1763])).IsNullish ? V.True : V.False)))) {
SetC(keys_1111, "prop", Add(GetK(keys_1111, GetC(I_1043, "propArm", ref _ic1131[1764])), (!GetC(I_1043, "propK", ref _ic1131[1766]).IsNullish ? GetC(I_1043, "propK", ref _ic1131[1765]) : ((V)(0.3)))), ref _ic1131[1767]);
}
if (Truthy((GetC(D_1046, "tailFade", ref _ic1131[1768]) is var _t3616 && !Truthy(_t3616) ? _t3616 : (!GetC(keys_1111, "tail", ref _ic1131[1769]).IsNullish ? V.True : V.False)))) {
V tk_3617 = default;
tk_3617 = GetC(keys_1111, "tail", ref _ic1131[1770]);
SetC(I_1043, "tailVis", ((V)(H417((ToNum(Add(tk_3617, ((V)(3D)))) / 8D)))), ref _ic1131[1771]);
SetC(I_1043, "tailKO", ((V)(Max(ToNum(tk_3617), 1.6))), ref _ic1131[1772]);
if ((GtN(GetC(I_1043, "tailVis", ref _ic1131[1773]), 0.001) && LtN(GetC(I_1043, "tailVis", ref _ic1131[1774]), 0.999))) {
SetC(keys_1111, "tail", ((V)(Min(ToNum(tk_3617), (-0.6)))), ref _ic1131[1775]);
}
}
order_1129 = InvokeC(Object_keys(keys_1111), "sort", ref _mc1364[253], Fn((V _arrowThis3626, int _argc3618, V a_3624, V b_3625, V _a3622, V _a3623, V[] _rest3619) => {
return ((V)((ToNum(GetK(keys_1111, a_3624)) - ToNum(GetK(keys_1111, b_3625)))));
}, 2, "", true));
os_1130 = InvokeC(order_1129, "join", ref _mc1364[254]);
if (!SEq(os_1130, GetC(I_1043, "order", ref _ic1131[1776]))) {
SetC(I_1043, "order", os_1130, ref _ic1131[1777]);
InvokeC(order_1129, "forEach", ref _mc1364[258], Fn((V _arrowThis3634, int _argc3627, V k_3633, V _a3630, V _a3631, V _a3632, V[] _rest3628) => {
MC[] _mc3640 = _mc;
IC[] _ic3637 = _ic;
V O_3635 = default;
V Q_3636 = default;
O_3635 = (((SEqS(k_3633, "tail") ? V.True : V.False) is var _t3638 && !Truthy(_t3638) ? _t3638 : GetC(I_1043, "lt", ref _ic3637[1778])) is var _t3639 && !Truthy(_t3639) ? _t3639 : GetC(GetC(I_1043, "lt", ref _ic3637[1779]), "tailOL", ref _ic3637[1780]));
if (Truthy(O_3635)) {
InvokeC(GetC(I_1043, "root", ref _ic3637[1781]), "appendChild", ref _mc3640[255], O_3635);
}
InvokeC(GetC(I_1043, "root", ref _ic3637[1783]), "appendChild", ref _mc3640[256], GetK(GetC(I_1043, "pg", ref _ic3637[1782]), k_3633));
Q_3636 = (GetC(I_1043, "lt", ref _ic3637[1784]) is var _t3641 && !Truthy(_t3641) ? _t3641 : GetK(GetC(GetC(I_1043, "lt", ref _ic3637[1785]), "part", ref _ic3637[1786]), k_3633));
if (Truthy(Q_3636)) {
InvokeC(GetC(I_1043, "root", ref _ic3637[1788]), "appendChild", ref _mc3640[257], GetC(Q_3636, "g", ref _ic3637[1787]));
}
return default;
}, 1, "", true));
if (Truthy(GetC(I_1043, "lt", ref _ic1131[1789]))) {
InvokeC(GetC(I_1043, "root", ref _ic1131[1792]), "appendChild", ref _mc1364[259], GetC(GetC(I_1043, "lt", ref _ic1131[1790]), "gm", ref _ic1131[1791]));
}
}
if (Truthy((GetC(D_1046, "armOcc", ref _ic1131[1793]) is var _t3642 && !Truthy(_t3642) ? _t3642 : GetC(I_1043, "armVis", ref _ic1131[1794])))) {
Call(armOccTick_73, V.Undef, I_1043, keys_1111, order_1129);
}
if (Truthy((GetC(D_1046, "tailFade", ref _ic1131[1795]) is var _t3643 && !Truthy(_t3643) ? _t3643 : (!GetC(I_1043, "tailVis", ref _ic1131[1796]).IsNullish ? V.True : V.False)))) {
Call(tailOccTick_72, V.Undef, I_1043, keys_1111, order_1129);
}
return default;
}, 3, "render", false);
tailOccTick_72 = Fn((V _self3644, int _argc3645, V I_3651, V keys_3652, V order_3653, V _a3650, V[] _rest3646) => {
MC[] _mc3676 = _mc;
IC[] _ic3660 = _ic;
V NS_3654 = default;
V XL_3655 = default;
V v_3656 = default;
V c_3657 = default;
V nx_3658 = default;
double o_3659 = 0;
if (_self3644.IsNullish) _self3644 = GlobalV;
NS_3654 = ((V)("http://www.w3.org/2000/svg"));
XL_3655 = ((V)("http://www.w3.org/1999/xlink"));
v_3656 = GetC(I_3651, "tailVis", ref _ic3660[1797]);
c_3657 = GetC(I_3651, "tailC", ref _ic3660[1798]);
if (!(Truthy(c_3657))) {
V mkU_3661 = default;
V g_3662 = default;
V O_3663 = default;
V Q_3664 = default;
mkU_3661 = Fn((V _arrowThis3672, int _argc3665, V el_3671, V _a3668, V _a3669, V _a3670, V[] _rest3666) => {
MC[] _mc3675 = _mc;
IC[] _ic3674 = _ic;
V e_3673 = default;
if (!(Truthy(GetC(el_3671, "id", ref _ic3674[1799])))) {
SetC(el_3671, "id", ((V)(JsStrBuf.Begin().S("ao").S("tail").V(GetC(I_3651, "u", ref _ic3674[1800])).S("_").N(++AOID_71).End())), ref _ic3674[1801]);
}
e_3673 = InvokeC(GV("document", ref _ic3674[1802]), "createElementNS", ref _mc3675[260], NS_3654, ((V)("use")));
InvokeC(e_3673, "setAttribute", ref _mc3675[261], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3671, "id", ref _ic3674[1803])).End())));
InvokeC(e_3673, "setAttributeNS", ref _mc3675[262], XL_3655, ((V)("xlink:href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3671, "id", ref _ic3674[1804])).End())));
return e_3673;
return default;
}, 1, "", true);
g_3662 = InvokeC(GV("document", ref _ic3660[1805]), "createElementNS", ref _mc3676[263], NS_3654, ((V)("g")));
SetC(GetC(g_3662, "style", ref _ic3660[1806]), "pointerEvents", ((V)("none")), ref _ic3660[1807]);
O_3663 = (GetC(I_3651, "lt", ref _ic3660[1808]) is var _t3677 && !Truthy(_t3677) ? _t3677 : GetC(GetC(I_3651, "lt", ref _ic3660[1809]), "tailOL", ref _ic3660[1810]));
Q_3664 = (GetC(I_3651, "lt", ref _ic3660[1811]) is var _t3678 && !Truthy(_t3678) ? _t3678 : GetC(GetC(GetC(I_3651, "lt", ref _ic3660[1812]), "part", ref _ic3660[1813]), "tail", ref _ic3660[1814]));
if (Truthy(O_3663)) {
InvokeC(g_3662, "appendChild", ref _mc3676[264], Call(mkU_3661, V.Undef, O_3663));
}
InvokeC(g_3662, "appendChild", ref _mc3676[265], Call(mkU_3661, V.Undef, GetC(GetC(I_3651, "pg", ref _ic3660[1815]), "tail", ref _ic3660[1816])));
if (Truthy(Q_3664)) {
InvokeC(g_3662, "appendChild", ref _mc3676[266], Call(mkU_3661, V.Undef, GetC(Q_3664, "g", ref _ic3660[1817])));
}
c_3657 = SetC(I_3651, "tailC", Lit(ref _sh[26], _ln[26], g_3662, ((V)((-1D)))), ref _ic3660[1818]);
}
if ((LeN(v_3656, 0.001) || GeN(v_3656, 0.999))) {
if (!SEqN(GetC(c_3657, "o", ref _ic3660[1819]), 0D)) {
SetC(c_3657, "o", ((V)(0D)), ref _ic3660[1820]);
SetC(GetC(GetC(c_3657, "g", ref _ic3660[1821]), "style", ref _ic3660[1822]), "display", ((V)("none")), ref _ic3660[1823]);
}
return default;
}
nx_3658 = V.Null;
{
foreach (V _k3679 in new JsIter(order_3653)) {
V n_3680 = default;
n_3680 = _k3679;
if ((!SEqS(n_3680, "tail") && Gt(GetK(keys_3652, n_3680), GetC(I_3651, "tailKO", ref _ic3660[1824])))) {
nx_3658 = GetK(GetC(I_3651, "pg", ref _ic3660[1825]), n_3680);
break;
}
}
}
if (Truthy(((!(Truthy(nx_3658)) ? V.True : V.False) is var _t3681 && !Truthy(_t3681) ? _t3681 : GetC(I_3651, "lt", ref _ic3660[1826])))) {
nx_3658 = GetC(GetC(I_3651, "lt", ref _ic3660[1827]), "gm", ref _ic3660[1828]);
}
if ((!SEq(GetC(GetC(c_3657, "g", ref _ic3660[1829]), "nextSibling", ref _ic3660[1830]), nx_3658) || !SEq(GetC(GetC(c_3657, "g", ref _ic3660[1831]), "parentNode", ref _ic3660[1832]), GetC(I_3651, "root", ref _ic3660[1833])))) {
InvokeC(GetC(I_3651, "root", ref _ic3660[1835]), "insertBefore", ref _mc3676[267], GetC(c_3657, "g", ref _ic3660[1834]), nx_3658);
}
o_3659 = (Round((ToNum(v_3656) * 100D)) / 100D);
if (!SEqN(GetC(c_3657, "o", ref _ic3660[1836]), o_3659)) {
SetC(c_3657, "o", ((V)(o_3659)), ref _ic3660[1837]);
SetC(GetC(GetC(c_3657, "g", ref _ic3660[1838]), "style", ref _ic3660[1839]), "display", ((V)("")), ref _ic3660[1840]);
InvokeC(GetC(c_3657, "g", ref _ic3660[1841]), "setAttribute", ref _mc3676[268], ((V)("opacity")), ((V)(o_3659)));
}
return default;
}, 3, "tailOccTick", false);
armOccTick_73 = Fn((V _self3682, int _argc3683, V I_3689, V keys_3690, V order_3691, V _a3688, V[] _rest3684) => {
MC[] _mc3735 = _mc;
V NS_3692 = default;
V XL_3693 = default;
if (_self3682.IsNullish) _self3682 = GlobalV;
NS_3692 = ((V)("http://www.w3.org/2000/svg"));
XL_3693 = ((V)("http://www.w3.org/1999/xlink"));
InvokeC(Arr(((V)("armL")), ((V)("armR"))), "forEach", ref _mc3735[276], Fn((V _arrowThis3702, int _argc3694, V k_3700, V i_3701, V _a3698, V _a3699, V[] _rest3695) => {
MC[] _mc3734 = _mc;
IC[] _ic3709 = _ic;
V v_3703 = default;
V C_3704 = default;
V c_3705 = default;
V ko_3706 = default;
V nx_3707 = default;
double o_3708 = 0;
v_3703 = GetK(GetC(I_3689, "armVis", ref _ic3709[1842]), i_3701);
C_3704 = (GetC(I_3689, "armC", ref _ic3709[1843]) is var _t3710 && Truthy(_t3710) ? _t3710 : SetC(I_3689, "armC", NewObj(0).V, ref _ic3709[1844]));
c_3705 = GetK(C_3704, k_3700);
if (!(Truthy(c_3705))) {
V mkU_3711 = default;
V Q_3712 = default;
mkU_3711 = Fn((V _arrowThis3720, int _argc3713, V el_3719, V _a3716, V _a3717, V _a3718, V[] _rest3714) => {
MC[] _mc3723 = _mc;
IC[] _ic3722 = _ic;
V e_3721 = default;
if (!(Truthy(GetC(el_3719, "id", ref _ic3722[1845])))) {
SetC(el_3719, "id", ((V)(JsStrBuf.Begin().S("ao").V(k_3700).V(GetC(I_3689, "u", ref _ic3722[1846])).S("_").N(++AOID_71).End())), ref _ic3722[1847]);
}
e_3721 = InvokeC(GV("document", ref _ic3722[1848]), "createElementNS", ref _mc3723[269], NS_3692, ((V)("use")));
InvokeC(e_3721, "setAttribute", ref _mc3723[270], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3719, "id", ref _ic3722[1849])).End())));
InvokeC(e_3721, "setAttributeNS", ref _mc3723[271], XL_3693, ((V)("xlink:href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3719, "id", ref _ic3722[1850])).End())));
SetC(GetC(e_3721, "style", ref _ic3722[1851]), "pointerEvents", ((V)("none")), ref _ic3722[1852]);
return e_3721;
return default;
}, 1, "", true);
Q_3712 = (GetC(I_3689, "lt", ref _ic3709[1853]) is var _t3724 && !Truthy(_t3724) ? _t3724 : GetK(GetC(GetC(I_3689, "lt", ref _ic3709[1854]), "part", ref _ic3709[1855]), k_3700));
c_3705 = SetK(C_3704, k_3700, Lit(ref _sh[27], _ln[27], Call(mkU_3711, V.Undef, GetK(GetC(I_3689, "pg", ref _ic3709[1856]), k_3700)), (Truthy(Q_3712) ? Call(mkU_3711, V.Undef, GetC(Q_3712, "g", ref _ic3709[1857])) : V.Null), ((V)((-1D)))));
}
if (GeN(v_3703, 0.999)) {
if (!SEqN(GetC(c_3705, "o", ref _ic3709[1858]), 0D)) {
SetC(c_3705, "o", ((V)(0D)), ref _ic3709[1859]);
SetC(GetC(GetC(c_3705, "a", ref _ic3709[1860]), "style", ref _ic3709[1861]), "display", ((V)("none")), ref _ic3709[1862]);
if (Truthy(GetC(c_3705, "q", ref _ic3709[1863]))) {
SetC(GetC(GetC(c_3705, "q", ref _ic3709[1864]), "style", ref _ic3709[1865]), "display", ((V)("none")), ref _ic3709[1866]);
}
}
return default;
}
ko_3706 = GetK(GetC(I_3689, "armKO", ref _ic3709[1867]), i_3701);
nx_3707 = V.Null;
{
foreach (V _k3725 in new JsIter(order_3691)) {
V n_3726 = default;
n_3726 = _k3725;
if ((!SEq(n_3726, k_3700) && Gt(GetK(keys_3690, n_3726), ko_3706))) {
nx_3707 = ((((SEqS(n_3726, "tail") ? V.True : V.False) is var _t3727 && !Truthy(_t3727) ? _t3727 : GetC(I_3689, "lt", ref _ic3709[1868])) is var _t3728 && !Truthy(_t3728) ? _t3728 : GetC(GetC(I_3689, "lt", ref _ic3709[1869]), "tailOL", ref _ic3709[1870])) is var _t3729 && Truthy(_t3729) ? _t3729 : GetK(GetC(I_3689, "pg", ref _ic3709[1871]), n_3726));
break;
}
}
}
if (Truthy(((!(Truthy(nx_3707)) ? V.True : V.False) is var _t3730 && !Truthy(_t3730) ? _t3730 : GetC(I_3689, "lt", ref _ic3709[1872])))) {
nx_3707 = GetC(GetC(I_3689, "lt", ref _ic3709[1873]), "gm", ref _ic3709[1874]);
}
if (Truthy(((!SEq(GetC(GetC(c_3705, "a", ref _ic3709[1875]), "nextSibling", ref _ic3709[1876]), (GetC(c_3705, "q", ref _ic3709[1877]) is var _t3731 && Truthy(_t3731) ? _t3731 : nx_3707)) ? V.True : V.False) is var _t3733 && Truthy(_t3733) ? _t3733 : (GetC(c_3705, "q", ref _ic3709[1878]) is var _t3732 && !Truthy(_t3732) ? _t3732 : (!SEq(GetC(GetC(c_3705, "q", ref _ic3709[1879]), "nextSibling", ref _ic3709[1880]), nx_3707) ? V.True : V.False))))) {
InvokeC(GetC(I_3689, "root", ref _ic3709[1882]), "insertBefore", ref _mc3734[272], GetC(c_3705, "a", ref _ic3709[1881]), nx_3707);
if (Truthy(GetC(c_3705, "q", ref _ic3709[1883]))) {
InvokeC(GetC(I_3689, "root", ref _ic3709[1885]), "insertBefore", ref _mc3734[273], GetC(c_3705, "q", ref _ic3709[1884]), nx_3707);
}
}
o_3708 = (Round((ToNum(v_3703) * 100D)) / 100D);
if (!SEqN(GetC(c_3705, "o", ref _ic3709[1886]), o_3708)) {
SetC(c_3705, "o", ((V)(o_3708)), ref _ic3709[1887]);
SetC(GetC(GetC(c_3705, "a", ref _ic3709[1888]), "style", ref _ic3709[1889]), "display", ((V)("")), ref _ic3709[1890]);
InvokeC(GetC(c_3705, "a", ref _ic3709[1891]), "setAttribute", ref _mc3734[274], ((V)("opacity")), ((V)(o_3708)));
if (Truthy(GetC(c_3705, "q", ref _ic3709[1892]))) {
SetC(GetC(GetC(c_3705, "q", ref _ic3709[1893]), "style", ref _ic3709[1894]), "display", ((V)("")), ref _ic3709[1895]);
InvokeC(GetC(c_3705, "q", ref _ic3709[1896]), "setAttribute", ref _mc3734[275], ((V)("opacity")), ((V)(o_3708)));
}
}
return default;
}, 2, "", true));
return default;
}, 3, "armOccTick", false);
coatBuild_74 = Fn((V _self3736, int _argc3737, V D_3743, V _a3740, V _a3741, V _a3742, V[] _rest3738) => {
MC[] _mc3911 = _mc;
IC[] _ic3784 = _ic;
V H_3744 = default;
V HX_3745 = default;
V HY_3746 = default;
V HR_3747 = default;
V SR_3748 = default;
V SRY_3749 = default;
V BX_3750 = default;
V BY_3751 = default;
V BW_3752 = default;
V BH_3753 = default;
double BZ_3754 = 0;
V SH_3755 = default;
V CX_3756 = default;
V CY_3757 = default;
V RX_3758 = default;
V RY_3759 = default;
V RZ_3760 = default;
V tab_3761 = default;
V hA_3762 = default;
V bA_3763 = default;
V dir_3764 = default;
V nrm_3765 = default;
V S_3766 = default;
V NY_3767 = default;
V NS_3768 = default;
V own_3769 = default;
V ang_3770 = default;
V cov_3771 = default;
V NA_3772 = default;
V NR_3773 = default;
double PM_3774 = 0;
V edge_3775 = default;
double zig_3776 = 0;
V mesh_3777 = default;
V hs_3778 = default;
V sp_3779 = default;
V n_3780 = default;
V L0_3781 = default;
V W0_3782 = default;
V nH_3783 = default;
if (_self3736.IsNullish) _self3736 = GlobalV;
H_3744 = GetC(GetC(GetC(D_3743, "mane", ref _ic3784[1897]), "hog", ref _ic3784[1898]), "coat", ref _ic3784[1899]);
{ V _t3785 = GetC(D_3743, "head", ref _ic3784[1900]);
{ V _t3786 = ListOf(_t3785);
{ V _t3787 = GetIdx(_t3786, 0D);
HX_3745 = _t3787; }
{ V _t3788 = GetIdx(_t3786, 1D);
HY_3746 = _t3788; }
{ V _t3789 = GetIdx(_t3786, 2D);
HR_3747 = _t3789; }
} }
SR_3748 = Add(HR_3747, ((V)(0.5)));
SRY_3749 = Add((GetI(GetC(D_3743, "head", ref _ic3784[1901]), 3) is var _t3790 && Truthy(_t3790) ? _t3790 : HR_3747), ((V)(0.5)));
{ V _t3791 = GetC(D_3743, "body", ref _ic3784[1902]);
{ V _t3792 = ListOf(_t3791);
{ V _t3793 = GetIdx(_t3792, 0D);
BX_3750 = _t3793; }
{ V _t3794 = GetIdx(_t3792, 1D);
BY_3751 = _t3794; }
{ V _t3795 = GetIdx(_t3792, 2D);
BW_3752 = _t3795; }
{ V _t3796 = GetIdx(_t3792, 3D);
BH_3753 = _t3796; }
} }
BZ_3754 = (ToNum(BW_3752) * 0.75);
SH_3755 = (GetC(H_3744, "shell", ref _ic3784[1903]) is var _t3797 && Truthy(_t3797) ? _t3797 : Lit(ref _sh[28], _ln[28], Arr(((V)(50D)), ((V)(62D))), Arr(((V)(27D)), ((V)(29D)), ((V)(26D)))));
{ V _t3798 = GetC(SH_3755, "c", ref _ic3784[1904]);
{ V _t3799 = ListOf(_t3798);
{ V _t3800 = GetIdx(_t3799, 0D);
CX_3756 = _t3800; }
{ V _t3801 = GetIdx(_t3799, 1D);
CY_3757 = _t3801; }
} }
{ V _t3802 = GetC(SH_3755, "r", ref _ic3784[1905]);
{ V _t3803 = ListOf(_t3802);
{ V _t3804 = GetIdx(_t3803, 0D);
RX_3758 = _t3804; }
{ V _t3805 = GetIdx(_t3803, 1D);
RY_3759 = _t3805; }
{ V _t3806 = GetIdx(_t3803, 2D);
RZ_3760 = _t3806; }
} }
tab_3761 = Fn((V _arrowThis3815, int _argc3807, V T_3813, V a_3814, V _a3811, V _a3812, V[] _rest3808) => {
if (Le(a_3814, GetI(GetI(T_3813, 0), 0))) {
return GetI(GetI(T_3813, 0), 1);
}
{
double i_3816 = 0;
i_3816 = 1D;
while (true) {
if (!(Lt(((V)(i_3816)), GetLen(T_3813)))) break;
if (Le(a_3814, GetI(GetIdx(T_3813, i_3816), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(T_3813, (i_3816 - 1D)), 1), GetI(GetIdx(T_3813, i_3816), 1), ((V)(((ToNum(a_3814) - ToNum(GetI(GetIdx(T_3813, (i_3816 - 1D)), 0))) / (ToNum(GetI(GetIdx(T_3813, i_3816), 0)) - ToNum(GetI(GetIdx(T_3813, (i_3816 - 1D)), 0)))))));
}
i_3816++;
}
}
return GetI(GetIdx(T_3813, (ToNum(GetLen(T_3813)) - 1D)), 1);
return default;
}, 2, "", true);
hA_3762 = (GetC(H_3744, "headEdge", ref _ic3784[1906]) is var _t3818 && Truthy(_t3818) ? _t3818 : Arr(Arr(((V)(0D)), ((V)(27D))), Arr(((V)(14D)), ((V)(34D))), Arr(((V)(40D)), ((V)(52D))), Arr(((V)(90D)), ((V)(84D))), Arr(((V)(130D)), ((V)(104D))), Arr(((V)(180D)), ((V)(98D)))));
bA_3763 = (GetC(H_3744, "bodyEdge", ref _ic3784[1907]) is var _t3819 && Truthy(_t3819) ? _t3819 : Arr(Arr(((V)(0D)), ((V)(55D))), Arr(((V)(90D)), ((V)(82D))), Arr(((V)(150D)), ((V)(112D))), Arr(((V)(180D)), ((V)(135D)))));
dir_3764 = FnTup((V _arrowThis3828, int _argc3820, V pa_3826, V ph_3827, V _a3824, V _a3825, V[] _rest3821) => {
return new Tup(((V)((FdLibm.Sin(ToNum(pa_3826)) * FdLibm.Sin(ToNum(ph_3827))))), ((V)(((-FdLibm.Sin(ToNum(pa_3826))) * FdLibm.Cos(ToNum(ph_3827))))), ((V)(FdLibm.Cos(ToNum(pa_3826)))));
}, 2, "", true);
nrm_3765 = FnTup((V _arrowThis3836, int _argc3829, V v_3835, V _a3832, V _a3833, V _a3834, V[] _rest3830) => {
V l_3837 = default;
l_3837 = (((V)(Hypot(ToNum(GetI(v_3835, 0)), ToNum(GetI(v_3835, 1)), ToNum(GetI(v_3835, 2))))) is var _t3838 && Truthy(_t3838) ? _t3838 : ((V)(1D)));
return new Tup(((V)((ToNum(GetI(v_3835, 0)) / ToNum(l_3837)))), ((V)((ToNum(GetI(v_3835, 1)) / ToNum(l_3837)))), ((V)((ToNum(GetI(v_3835, 2)) / ToNum(l_3837)))));
return default;
}, 1, "", true);
S_3766 = FnTup((V _arrowThis3847, int _argc3839, V u_3845, V k_3846, V _a3843, V _a3844, V[] _rest3840) => {
return new Tup(Add(CX_3756, ((V)(((ToNum(RX_3758) * ToNum(GetI(u_3845, 0))) * ToNum(k_3846))))), Add(CY_3757, ((V)(((ToNum(RY_3759) * ToNum(GetI(u_3845, 1))) * ToNum(k_3846))))), ((V)(((ToNum(RZ_3760) * ToNum(GetI(u_3845, 2))) * ToNum(k_3846)))));
}, 2, "", true);
NY_3767 = (GetC(H_3744, "neckY", ref _ic3784[1908]) is var _t3848 && Truthy(_t3848) ? _t3848 : ((V)(66D)));
NS_3768 = (GetC(H_3744, "neckSpan", ref _ic3784[1909]) is var _t3849 && Truthy(_t3849) ? _t3849 : ((V)(12D)));
own_3769 = Fn((V _arrowThis3857, int _argc3850, V p_3856, V _a3853, V _a3854, V _a3855, V[] _rest3851) => {
return ((V)(H417(((ToNum(Add(NY_3767, NS_3768)) - ToNum(GetI(p_3856, 1))) / ToNum(NS_3768)))));
}, 1, "", true);
ang_3770 = FnTup((V _arrowThis3867, int _argc3858, V x_3864, V y_3865, V z_3866, V _a3863, V[] _rest3859) => {
V l_3868 = default;
l_3868 = (((V)(Hypot(ToNum(x_3864), ToNum(y_3865), ToNum(z_3866)))) is var _t3869 && Truthy(_t3869) ? _t3869 : ((V)(1D)));
return new Tup(((V)((FdLibm.Acos(H419((ToNum(z_3866) / ToNum(l_3868)), (-1D), 1D)) / D2R_11))), ((V)((System.Math.Abs(FdLibm.Atan2(ToNum(x_3864), (-ToNum(y_3865)))) / D2R_11))));
return default;
}, 3, "", true);
cov_3771 = Fn((V _arrowThis3877, int _argc3870, V p_3876, V _a3873, V _a3874, V _a3875, V[] _rest3871) => {
V hpa_3878 = default;
V hph_3879 = default;
V bpa_3880 = default;
V bph_3881 = default;
V w_3882 = default;
{ Tup _t3883 = CallT(ang_3770, V.Undef, ((V)(((ToNum(GetI(p_3876, 0)) - ToNum(HX_3745)) / ToNum(SR_3748)))), ((V)(((ToNum(GetI(p_3876, 1)) - ToNum(HY_3746)) / ToNum(SRY_3749)))), ((V)((ToNum(GetI(p_3876, 2)) / ToNum(SR_3748))))).Listed();
hpa_3878 = _t3883.Get(0);
hph_3879 = _t3883.Get(1);
}
{ Tup _t3884 = CallT(ang_3770, V.Undef, ((V)(((ToNum(GetI(p_3876, 0)) - ToNum(BX_3750)) / ToNum(BW_3752)))), ((V)(((ToNum(GetI(p_3876, 1)) - ToNum(BY_3751)) / ToNum(BH_3753)))), ((V)((ToNum(GetI(p_3876, 2)) / BZ_3754)))).Listed();
bpa_3880 = _t3884.Get(0);
bph_3881 = _t3884.Get(1);
}
w_3882 = Call(own_3769, V.Undef, p_3876);
return ((V)(((ToNum(w_3882) * (ToNum(hpa_3878) - ToNum(Call(tab_3761, V.Undef, hA_3762, hph_3879)))) + ((1D - ToNum(w_3882)) * (ToNum(bpa_3880) - ToNum(Call(tab_3761, V.Undef, bA_3763, bph_3881)))))));
return default;
}, 1, "", true);
NA_3772 = (GetC(H_3744, "meshA", ref _ic3784[1910]) is var _t3885 && Truthy(_t3885) ? _t3885 : ((V)(44D)));
NR_3773 = (GetC(H_3744, "meshR", ref _ic3784[1911]) is var _t3886 && Truthy(_t3886) ? _t3886 : ((V)(8D)));
PM_3774 = (System.Math.PI * 0.985);
edge_3775 = Array_from(Lit(ref _sh[29], _ln[29], NA_3772), Fn((V _arrowThis3895, int _argc3887, V __3893, V i_3894, V _a3891, V _a3892, V[] _rest3888) => {
double ph_3896 = 0;
double lo_3897 = 0;
double hi_3898 = 0;
ph_3896 = ((ToNum(i_3894) / ToNum(NA_3772)) * TAU_12);
lo_3897 = 0D;
hi_3898 = PM_3774;
if (LeN(Call(cov_3771, V.Undef, Call(S_3766, V.Undef, Call(dir_3764, V.Undef, ((V)(hi_3898)), ((V)(ph_3896))), ((V)(1D)))), 0D)) {
return ((V)(hi_3898));
}
if (GtN(Call(cov_3771, V.Undef, Call(S_3766, V.Undef, Call(dir_3764, V.Undef, ((V)(lo_3897)), ((V)(ph_3896))), ((V)(1D)))), 0D)) {
return ((V)(lo_3897));
}
{
double k_3899 = 0;
k_3899 = 0D;
while (true) {
if (!((k_3899 < 24D))) break;
double m_3901 = 0;
m_3901 = ((lo_3897 + hi_3898) / 2D);
if (GtN(Call(cov_3771, V.Undef, Call(S_3766, V.Undef, Call(dir_3764, V.Undef, ((V)(m_3901)), ((V)(ph_3896))), ((V)(1D)))), 0D)) {
hi_3898 = m_3901;
} else {
lo_3897 = m_3901;
}
k_3899++;
}
}
return ((V)(hi_3898));
return default;
}, 2, "", true));
zig_3776 = (ToNum((!GetC(H_3744, "zig", ref _ic3784[1913]).IsNullish ? GetC(H_3744, "zig", ref _ic3784[1912]) : ((V)(7D)))) * D2R_11);
mesh_3777 = Arr();
{
double r_3902 = 0;
r_3902 = 0D;
while (true) {
if (!(Le(((V)(r_3902)), NR_3773))) break;
V row_3904 = default;
row_3904 = Arr();
{
double i_3905 = 0;
i_3905 = 0D;
while (true) {
if (!(Lt(((V)(i_3905)), NA_3772))) break;
double ph_3907 = 0;
V a0_3908 = default;
V a_3909 = default;
V p_3910 = default;
ph_3907 = ((i_3905 / ToNum(NA_3772)) * TAU_12);
a0_3908 = GetIdx(edge_3775, i_3905);
a_3909 = ((r_3902 == 0D) ? ((V)(Max(0D, (ToNum(a0_3908) - (NumTruthy((i_3905 % 2D)) ? 0D : zig_3776))))) : Add(a0_3908, ((V)((((PM_3774 - ToNum(a0_3908)) * r_3902) / ToNum(NR_3773))))));
p_3910 = Call(S_3766, V.Undef, Call(dir_3764, V.Undef, a_3909, ((V)(ph_3907))), ((V)(0.985)));
PushC(row_3904, ref _mc3911[277], Lit(ref _sh[30], _ln[30], p_3910, Call(own_3769, V.Undef, p_3910)));
i_3905++;
}
}
PushC(mesh_3777, ref _mc3911[278], row_3904);
r_3902++;
}
}
hs_3778 = Fn((V _arrowThis3919, int _argc3912, V i_3918, V _a3915, V _a3916, V _a3917, V[] _rest3913) => {
return ((V)(((((FdLibm.Sin(((ToNum(i_3918) * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D)));
}, 1, "", true);
sp_3779 = Arr();
n_3780 = (GetC(H_3744, "n", ref _ic3784[1914]) is var _t3920 && Truthy(_t3920) ? _t3920 : ((V)(300D)));
L0_3781 = (GetC(H_3744, "len", ref _ic3784[1915]) is var _t3921 && Truthy(_t3921) ? _t3921 : ((V)(9D)));
W0_3782 = (GetC(H_3744, "w", ref _ic3784[1916]) is var _t3922 && Truthy(_t3922) ? _t3922 : ((V)(3.4)));
{
double i_3923 = 0;
i_3923 = 0D;
while (true) {
if (!(Lt(((V)(i_3923)), n_3780))) break;
double y_3925 = 0;
double rr_3926 = 0;
double t_3927 = 0;
V u_3928 = default;
V root_3929 = default;
double pa_3930 = 0;
double ph_3931 = 0;
V nr_3932 = default;
V e_3933 = default;
y_3925 = (1D - ((2D * (i_3923 + 0.5)) / ToNum(n_3780)));
rr_3926 = System.Math.Sqrt((1D - (y_3925 * y_3925)));
t_3927 = (i_3923 * 2.399963);
u_3928 = Arr(((V)((rr_3926 * FdLibm.Cos(t_3927)))), ((V)(y_3925)), ((V)((rr_3926 * FdLibm.Sin(t_3927)))));
root_3929 = Call(S_3766, V.Undef, u_3928, ((V)(1D)));
if (LtN(Call(cov_3771, V.Undef, root_3929), 3D)) {
goto _cont3924;
}
pa_3930 = FdLibm.Acos(H419(ToNum(GetI(u_3928, 2)), (-1D), 1D));
ph_3931 = FdLibm.Atan2(ToNum(GetI(u_3928, 0)), (-ToNum(GetI(u_3928, 1))));
nr_3932 = Call(nrm_3765, V.Undef, Arr(((V)((ToNum(GetI(u_3928, 0)) / ToNum(RX_3758)))), ((V)((ToNum(GetI(u_3928, 1)) / ToNum(RY_3759)))), ((V)((ToNum(GetI(u_3928, 2)) / ToNum(RZ_3760))))));
e_3933 = Call(nrm_3765, V.Undef, Arr(((V)(((ToNum(RX_3758) * FdLibm.Cos(pa_3930)) * FdLibm.Sin(ph_3931)))), ((V)((((-ToNum(RY_3759)) * FdLibm.Cos(pa_3930)) * FdLibm.Cos(ph_3931)))), ((V)(((-ToNum(RZ_3760)) * FdLibm.Sin(pa_3930))))));
if (Truthy(GetC(H_3744, "comb", ref _ic3784[1917]))) {
V v_3934 = default;
double vn_3935 = 0;
v_3934 = Arr(((V)(0D)), Add(GetI(GetC(H_3744, "comb", ref _ic3784[1918]), 0), ((V)((ToNum(GetI(GetC(H_3744, "comb", ref _ic3784[1919]), 1)) * Max(0D, (-ToNum(GetI(nr_3932, 2)))))))), ((V)((-1D))));
vn_3935 = ((ToNum(GetI(v_3934, 1)) * ToNum(GetI(nr_3932, 1))) + (ToNum(GetI(v_3934, 2)) * ToNum(GetI(nr_3932, 2))));
e_3933 = InvokeC(v_3934, "map", ref _mc3911[279], Fn((V _arrowThis3944, int _argc3936, V x_3942, V j_3943, V _a3940, V _a3941, V[] _rest3937) => {
return ((V)((ToNum(x_3942) - (vn_3935 * ToNum(GetK(nr_3932, j_3943))))));
}, 2, "", true));
OpSetK(e_3933, ((V)(0D)), 2, ((V)((1D - (H417((ToNum(GetI(nr_3932, 1)) / 0.5)) * H417(((-ToNum(GetI(nr_3932, 2))) / 0.4)))))));
e_3933 = Call(nrm_3765, V.Undef, e_3933);
}
PushC(sp_3779, ref _mc3911[280], Lit(ref _sh[31], _ln[31], root_3929, nr_3932, e_3933, ((V)((ToNum(L0_3781) * (0.8 + (0.4 * H3945(i_3923)))))), W0_3782, Call(own_3769, V.Undef, root_3929), ((V)((ToNum((!GetC(H_3744, "rim", ref _ic3784[1921]).IsNullish ? GetC(H_3744, "rim", ref _ic3784[1920]) : ((V)(0.45)))) * Pow((1D - System.Math.Abs(ToNum(GetI(nr_3932, 2)))), 2D)))), GetLen(sp_3779)));
_cont3924: ;
i_3923++;
}
}
nH_3783 = GetLen(InvokeC(sp_3779, "filter", ref _mc3911[281], Fn((V _arrowThis3953, int _argc3946, V q_3952, V _a3949, V _a3950, V _a3951, V[] _rest3947) => {
IC[] _ic3954 = _ic;
return (GtN(GetC(q_3952, "o", ref _ic3954[1922]), 0.5) ? V.True : V.False);
}, 1, "", true)));
return Lit(ref _sh[32], _ln[32], mesh_3777, sp_3779, nH_3783, ((V)((ToNum(GetLen(sp_3779)) - ToNum(nH_3783)))), (!GetC(H_3744, "tipF", ref _ic3784[1924]).IsNullish ? GetC(H_3744, "tipF", ref _ic3784[1923]) : ((V)(0.62))), (GetC(H_3744, "lay", ref _ic3784[1925]) is var _t3955 && Truthy(_t3955) ? _t3955 : Arr(((V)(0.28)), ((V)(1D)), ((V)(0.22)))), (GetC(H_3744, "layUp", ref _ic3784[1926]) is var _t3956 && Truthy(_t3956) ? _t3956 : Arr(((V)(1.25)), ((V)(0.45)), ((V)(0D)))));
return default;
}, 1, "coatBuild", false);
hogBuild_75 = Fn((V _self3957, int _argc3958, V D_3964, V _a3961, V _a3962, V _a3963, V[] _rest3959) => {
MC[] _mc3995 = _mc;
IC[] _ic3993 = _ic;
V M_3965 = default;
V H_3966 = default;
V C_3967 = default;
V zc_3968 = default;
V RZ_3969 = default;
V P_3970 = default;
V ring_3971 = default;
V c0_3972 = default;
V c1_3973 = default;
V ang_3974 = default;
V rad_3975 = default;
V V_3976 = default;
V T_3977 = default;
V prof_3978 = default;
V rim_3979 = default;
V rv0_3980 = default;
V rt_3981 = default;
double aE_3982 = 0;
double yc_3983 = 0;
V rv_3984 = default;
V zr_3985 = default;
V sh_3986 = default;
V nrm_3987 = default;
V A_3988 = default;
V B_3989 = default;
V G_3990 = default;
V QN_3991 = default;
V sp_3992 = default;
if (_self3957.IsNullish) _self3957 = GlobalV;
M_3965 = GetC(D_3964, "mane", ref _ic3993[1927]);
H_3966 = GetC(M_3965, "hog", ref _ic3993[1928]);
C_3967 = GetC(M_3965, "c", ref _ic3993[1929]);
zc_3968 = (!GetC(H_3966, "z", ref _ic3993[1931]).IsNullish ? GetC(H_3966, "z", ref _ic3993[1930]) : ((V)((-5D))));
RZ_3969 = (GetC(H_3966, "rz", ref _ic3993[1932]) is var _t3994 && Truthy(_t3994) ? _t3994 : ((V)(30D)));
P_3970 = Call(flat_34, V.Undef, Call(parsePath_26, V.Undef, GetC(M_3965, "d", ref _ic3993[1933])), ((V)(1D)));
ring_3971 = InvokeC(P_3970, "slice", ref _mc3995[282], ((V)(1D)), ((V)((ToNum(GetLen(P_3970)) - 2D))));
c0_3972 = GetI(P_3970, 0);
c1_3973 = GetIdx(P_3970, (ToNum(GetLen(P_3970)) - 2D));
ang_3974 = Fn((V _arrowThis4003, int _argc3996, V p_4002, V _a3999, V _a4000, V _a4001, V[] _rest3997) => {
return ((V)(FdLibm.Atan2((ToNum(GetI(p_4002, 0)) - ToNum(GetI(C_3967, 0))), (ToNum(GetI(C_3967, 1)) - ToNum(GetI(p_4002, 1))))));
}, 1, "", true);
rad_3975 = Fn((V _arrowThis4011, int _argc4004, V p_4010, V _a4007, V _a4008, V _a4009, V[] _rest4005) => {
return ((V)(Hypot((ToNum(GetI(p_4010, 0)) - ToNum(GetI(C_3967, 0))), (ToNum(GetI(p_4010, 1)) - ToNum(GetI(C_3967, 1))))));
}, 1, "", true);
V_3976 = InvokeC(ring_3971, "filter", ref _mc3995[283], Fn((V _arrowThis4020, int _argc4012, V p_4018, V i_4019, V _a4016, V _a4017, V[] _rest4013) => {
return (((ToNum(i_4019) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true));
T_3977 = InvokeC(ring_3971, "filter", ref _mc3995[284], Fn((V _arrowThis4029, int _argc4021, V p_4027, V i_4028, V _a4025, V _a4026, V[] _rest4022) => {
return (((ToNum(i_4028) % 2D) == 1D) ? V.True : V.False);
}, 2, "", true));
prof_3978 = Fn((V _arrowThis4037, int _argc4030, V L_4036, V _a4033, V _a4034, V _a4035, V[] _rest4031) => {
MC[] _mc4056 = _mc;
V A_4038 = default;
A_4038 = InvokeC(InvokeC(L_4036, "map", ref _mc4056[285], FnTup((V _arrowThis4055, int _argc4048, V p_4054, V _a4051, V _a4052, V _a4053, V[] _rest4049) => {
return new Tup(Call(ang_3974, V.Undef, p_4054), Call(rad_3975, V.Undef, p_4054));
}, 1, "", true)), "sort", ref _mc4056[286], Fn((V _arrowThis4047, int _argc4039, V a_4045, V b_4046, V _a4043, V _a4044, V[] _rest4040) => {
return ((V)((ToNum(GetI(a_4045, 0)) - ToNum(GetI(b_4046, 0)))));
}, 2, "", true));
return Fn((V _arrowThis4064, int _argc4057, V a_4063, V _a4060, V _a4061, V _a4062, V[] _rest4058) => {
if (Le(a_4063, GetI(GetI(A_4038, 0), 0))) {
return GetI(GetI(A_4038, 0), 1);
}
{
double i_4065 = 0;
i_4065 = 1D;
while (true) {
if (!(Lt(((V)(i_4065)), GetLen(A_4038)))) break;
if (Le(a_4063, GetI(GetIdx(A_4038, i_4065), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(A_4038, (i_4065 - 1D)), 1), GetI(GetIdx(A_4038, i_4065), 1), ((V)(((ToNum(a_4063) - ToNum(GetI(GetIdx(A_4038, (i_4065 - 1D)), 0))) / (ToNum(GetI(GetIdx(A_4038, i_4065), 0)) - ToNum(GetI(GetIdx(A_4038, (i_4065 - 1D)), 0)))))));
}
i_4065++;
}
}
return GetI(GetIdx(A_4038, (ToNum(GetLen(A_4038)) - 1D)), 1);
return default;
}, 1, "", true);
return default;
}, 1, "", true);
rim_3979 = new ArrBuilder().Add(c0_3972).Spread(V_3976).Add(c1_3973).V;
rv0_3980 = Call(prof_3978, V.Undef, rim_3979);
rt_3981 = Call(prof_3978, V.Undef, T_3977);
aE_3982 = System.Math.Abs(ToNum(Call(ang_3974, V.Undef, c0_3972)));
yc_3983 = (ToNum(Add(GetI(c0_3972, 1), GetI(c1_3973, 1))) / 2D);
rv_3984 = Fn((V _arrowThis4074, int _argc4067, V a_4073, V _a4070, V _a4071, V _a4072, V[] _rest4068) => {
return ((System.Math.Abs(ToNum(a_4073)) <= aE_3982) ? Call(rv0_3980, V.Undef, a_4073) : ((V)(((yc_3983 - ToNum(GetI(C_3967, 1))) / Max(0.3, (-FdLibm.Cos(ToNum(a_4073))))))));
}, 1, "", true);
zr_3985 = Fn((V _arrowThis4082, int _argc4075, V a_4081, V _a4078, V _a4079, V _a4080, V[] _rest4076) => {
IC[] _ic4083 = _ic;
return ((V)((ToNum(Add(zc_3968, ((V)((ToNum((!GetC(H_3966, "zt", ref _ic4083[1935]).IsNullish ? GetC(H_3966, "zt", ref _ic4083[1934]) : ((V)(9D)))) * Max(0D, FdLibm.Cos(ToNum(a_4081)))))))) - (ToNum((!GetC(H_3966, "zb", ref _ic4083[1937]).IsNullish ? GetC(H_3966, "zb", ref _ic4083[1936]) : ((V)(6D)))) * Max(0D, (-FdLibm.Cos(ToNum(a_4081))))))));
}, 1, "", true);
sh_3986 = FnTup((V _arrowThis4094, int _argc4084, V a_4090, V b_4091, V r_4092, V rz_4093, V[] _rest4085) => {
return new Tup(Add(GetI(C_3967, 0), ((V)(((ToNum(r_4092) * FdLibm.Cos(ToNum(b_4091))) * FdLibm.Sin(ToNum(a_4090)))))), ((V)((ToNum(GetI(C_3967, 1)) - ((ToNum(r_4092) * FdLibm.Cos(ToNum(b_4091))) * FdLibm.Cos(ToNum(a_4090)))))), ((V)(((ToNum(zc_3968) - (ToNum(rz_4093) * FdLibm.Sin(ToNum(b_4091)))) + ((ToNum(Call(zr_3985, V.Undef, a_4090)) - ToNum(zc_3968)) * FdLibm.Cos(ToNum(b_4091)))))));
}, 4, "", true);
nrm_3987 = FnTup((V _arrowThis4103, int _argc4095, V a_4101, V b_4102, V _a4099, V _a4100, V[] _rest4096) => {
return new Tup(((V)((FdLibm.Cos(ToNum(b_4102)) * FdLibm.Sin(ToNum(a_4101))))), ((V)(((-FdLibm.Cos(ToNum(b_4102))) * FdLibm.Cos(ToNum(a_4101))))), ((V)((-FdLibm.Sin(ToNum(b_4102))))));
}, 2, "", true);
A_3988 = InvokeC(InvokeC(rim_3979, "map", ref _mc3995[288], ang_3974), "concat", ref _mc3995[289], InvokeC(Arr(((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _mc3995[287], Fn((V _arrowThis4111, int _argc4104, V k_4110, V _a4107, V _a4108, V _a4109, V[] _rest4105) => {
return ((V)((aE_3982 + ((ToNum(k_4110) * (TAU_12 - (2D * aE_3982))) / 4D))));
}, 1, "", true)));
B_3989 = InvokeC(Arr(((V)(0D)), ((V)(18D)), ((V)(36D)), ((V)(54D)), ((V)(72D)), ((V)(90D))), "map", ref _mc3995[290], Fn((V _arrowThis4119, int _argc4112, V d_4118, V _a4115, V _a4116, V _a4117, V[] _rest4113) => {
return ((V)((ToNum(d_4118) * D2R_11)));
}, 1, "", true));
G_3990 = InvokeC(B_3989, "map", ref _mc3995[292], Fn((V _arrowThis4127, int _argc4120, V b_4126, V _a4123, V _a4124, V _a4125, V[] _rest4121) => {
MC[] _mc4136 = _mc;
return InvokeC(A_3988, "map", ref _mc4136[291], FnTup((V _arrowThis4135, int _argc4128, V a_4134, V _a4131, V _a4132, V _a4133, V[] _rest4129) => {
return CallT(sh_3986, V.Undef, a_4134, b_4126, Call(rv_3984, V.Undef, a_4134), RZ_3969);
}, 1, "", true));
}, 1, "", true));
QN_3991 = InvokeC(InvokeC(B_3989, "slice", ref _mc3995[294], ((V)(0D)), ((V)((-1D)))), "map", ref _mc3995[295], Fn((V _arrowThis4145, int _argc4137, V b_4143, V j_4144, V _a4141, V _a4142, V[] _rest4138) => {
MC[] _mc4156 = _mc;
return InvokeC(A_3988, "map", ref _mc4156[293], FnTup((V _arrowThis4154, int _argc4146, V a_4152, V i_4153, V _a4150, V _a4151, V[] _rest4147) => {
V a2_4155 = default;
a2_4155 = GetIdx(A_3988, (ToNum(Add(i_4153, ((V)(1D)))) % ToNum(GetLen(A_3988))));
if (Lt(a2_4155, a_4152)) {
a2_4155 = Add(a2_4155, ((V)(TAU_12)));
}
return CallT(nrm_3987, V.Undef, ((V)((ToNum(Add(a_4152, a2_4155)) / 2D))), ((V)((ToNum(Add(b_4143, GetK(B_3989, Add(j_4144, ((V)(1D)))))) / 2D))));
return default;
}, 2, "", true));
}, 2, "", true));
sp_3992 = Arr();
{
double k_4157 = 0;
k_4157 = 0D;
while (true) {
if (!(Lt(((V)(k_4157)), GetLen(T_3977)))) break;
V b1_4159 = default;
V b2_4160 = default;
V t_4161 = default;
double len_4162 = 0;
b1_4159 = GetIdx(V_3976, k_4157);
b2_4160 = GetIdx(V_3976, (k_4157 + 1D));
t_4161 = GetIdx(T_3977, k_4157);
len_4162 = (ToNum(Call(rad_3975, V.Undef, t_4161)) - (ToNum(Add(Call(rad_3975, V.Undef, b1_4159), Call(rad_3975, V.Undef, b2_4160))) / 2D));
PushC(sp_3992, ref _mc3995[296], Lit(ref _sh[33], _ln[33], Arr(GetI(b1_4159, 0), GetI(b1_4159, 1), Call(zr_3985, V.Undef, Call(ang_3974, V.Undef, b1_4159))), Arr(GetI(b2_4160, 0), GetI(b2_4160, 1), Call(zr_3985, V.Undef, Call(ang_3974, V.Undef, b2_4160))), Arr(GetI(t_4161, 0), GetI(t_4161, 1), ((V)((ToNum(Call(zr_3985, V.Undef, Call(ang_3974, V.Undef, t_4161))) - (len_4162 * ToNum(Add((!GetC(H_3966, "tilt", ref _ic3993[1939]).IsNullish ? GetC(H_3966, "tilt", ref _ic3993[1938]) : ((V)(1D))), ((V)((0.8 * Max(0D, FdLibm.Cos(ToNum(Call(ang_3974, V.Undef, t_4161)))))))))))))), Call(nrm_3987, V.Undef, Call(ang_3974, V.Undef, t_4161), ((V)(0D))), ((V)(len_4162)), GetLen(sp_3992)));
k_4157++;
}
}
InvokeC((GetC(H_3966, "rows", ref _ic3993[1941]) is var _t4189 && Truthy(_t4189) ? _t4189 : Arr()), "forEach", ref _mc3995[298], Fn((V _arrowThis4176, int _argc4163, V _a4165, V _a4166, V _a4167, V _a4168, V[] _rest4164) => {
MC[] _mc4188 = _mc;
IC[] _ic4186 = _ic;
double b_4177 = 0;
V full_4178 = default;
double stp_4179 = 0;
double a0_4180 = 0;
V bd_4171 = default;
V m_4173 = default;
V am_4175 = default;
{ V _t4169 = ListOf(_a4165);
{ V _t4170 = GetIdx(_t4169, 0D);
bd_4171 = _t4170; }
{ V _t4172 = GetIdx(_t4169, 1D);
m_4173 = _t4172; }
{ V _t4174 = GetIdx(_t4169, 2D);
am_4175 = _t4174; }
}
b_4177 = (ToNum(bd_4171) * D2R_11);
full_4178 = (GeN(am_4175, 180D) ? V.True : V.False);
stp_4179 = (((Truthy(full_4178) ? 360D : (2D * ToNum(am_4175))) / ToNum(m_4173)) * D2R_11);
a0_4180 = (Truthy(full_4178) ? (-System.Math.PI) : ((-ToNum(am_4175)) * D2R_11));
{
double j_4181 = 0;
j_4181 = 0D;
while (true) {
if (!(Lt(((V)(j_4181)), m_4173))) break;
double a_4183 = 0;
double da_4184 = 0;
double len_4185 = 0;
a_4183 = (a0_4180 + ((j_4181 + 0.5) * stp_4179));
da_4184 = (stp_4179 / 2D);
len_4185 = Max(2D, ((ToNum(Call(rt_3981, V.Undef, ((V)(a_4183)))) - ToNum(Call(rv_3984, V.Undef, ((V)(a_4183))))) * ToNum((GetC(H_3966, "lk", ref _ic4186[1940]) is var _t4187 && Truthy(_t4187) ? _t4187 : ((V)(0.9))))));
PushC(sp_3992, ref _mc4188[297], Lit(ref _sh[34], _ln[34], Call(sh_3986, V.Undef, ((V)((a_4183 - da_4184))), ((V)(b_4177)), Call(rv_3984, V.Undef, ((V)((a_4183 - da_4184)))), RZ_3969), Call(sh_3986, V.Undef, ((V)((a_4183 + da_4184))), ((V)(b_4177)), Call(rv_3984, V.Undef, ((V)((a_4183 + da_4184)))), RZ_3969), Call(sh_3986, V.Undef, ((V)(a_4183)), ((V)(b_4177)), Add(Call(rv_3984, V.Undef, ((V)(a_4183))), ((V)(len_4185))), Add(RZ_3969, ((V)(len_4185)))), Call(nrm_3987, V.Undef, ((V)(a_4183)), ((V)(b_4177))), ((V)(len_4185)), GetLen(sp_3992)));
j_4181++;
}
}
return default;
}, 1, "", true));
return Lit(ref _sh[36], _ln[36], A_3988, B_3989, G_3990, QN_3991, InvokeC(sp_3992, "map", ref _mc3995[299], Fn((V _arrowThis4197, int _argc4190, V s_4196, V _a4193, V _a4194, V _a4195, V[] _rest4191) => {
IC[] _ic4198 = _ic;
return Object_assign(s_4196, Lit(ref _sh[35], _ln[35], ((V)((Hypot((ToNum(GetI(GetC(s_4196, "b2", ref _ic4198[1942]), 0)) - ToNum(GetI(GetC(s_4196, "b1", ref _ic4198[1943]), 0))), (ToNum(GetI(GetC(s_4196, "b2", ref _ic4198[1944]), 1)) - ToNum(GetI(GetC(s_4196, "b1", ref _ic4198[1945]), 1))), (ToNum(GetI(GetC(s_4196, "b2", ref _ic4198[1946]), 2)) - ToNum(GetI(GetC(s_4196, "b1", ref _ic4198[1947]), 2)))) / 2D)))));
}, 1, "", true)));
return default;
}, 1, "hogBuild", false);
loop_80 = Fn((V _self4199, int _argc4200, V now_4206, V _a4203, V _a4204, V _a4205, V[] _rest4201) => {
MC[] _mc4224 = _mc;
IC[] _ic4212 = _ic;
V SP_4207 = default;
V N_4208 = default;
double F_4209 = 0;
double j_4210 = 0;
V c0_4211 = default;
if (_self4199.IsNullish) _self4199 = GlobalV;
SP_4207 = GetC(GV("window", ref _ic4212[1948]), "SquishPerf", ref _ic4212[1949]);
if (Truthy((SP_4207 is var _t4213 && !Truthy(_t4213) ? _t4213 : GetC(SP_4207, "freeze", ref _ic4212[1950])))) {
V back_4214 = default;
if (Truthy(raf_77)) {
Call(GV("cancelAnimationFrame", ref _ic4212[1951]), V.Undef, raf_77);
}
raf_77 = ((V)(0D));
last_78 = now_4206;
Call(GV("clearTimeout", ref _ic4212[1954]), V.Undef, GetC(loop_80, "fz", ref _ic4212[1953]));
back_4214 = Fn((V _arrowThis4221, int _argc4215, V _a4217, V _a4218, V _a4219, V _a4220, V[] _rest4216) => {
IC[] _ic4222 = _ic;
if (Truthy(GetC(SP_4207, "freeze", ref _ic4222[1955]))) {
SetC(loop_80, "fz", Call(GV("setTimeout", ref _ic4222[1956]), V.Undef, back_4214, ((V)(120D))), ref _ic4222[1957]);
return default;
}
if (Truthy(((!(Truthy(raf_77)) ? V.True : V.False) is var _t4223 && !Truthy(_t4223) ? _t4223 : GetC(ALL_76, "size", ref _ic4222[1958])))) {
raf_77 = Call(GV("requestAnimationFrame", ref _ic4222[1959]), V.Undef, loop_80);
}
return default;
}, 0, "", true);
SetC(loop_80, "fz", Call(GV("setTimeout", ref _ic4212[1960]), V.Undef, back_4214, ((V)(120D))), ref _ic4212[1961]);
return default;
}
raf_77 = (Truthy(GetC(ALL_76, "size", ref _ic4212[1963])) ? Call(GV("requestAnimationFrame", ref _ic4212[1962]), V.Undef, loop_80) : ((V)(0D)));
N_4208 = (Truthy((SP_4207 is var _t4225 && !Truthy(_t4225) ? _t4225 : GetC(SP_4207, "rigStride", ref _ic4212[1964]))) ? InvokeC(SP_4207, "rigStride", ref _mc4224[300]) : ((V)(1D)));
F_4209 = ToNum(SetC(loop_80, "f", ((V)((ToNum(Add((GetC(loop_80, "f", ref _ic4212[1965]) is var _t4226 && Truthy(_t4226) ? _t4226 : ((V)(0D))), ((V)(1D)))) % 997920D))), ref _ic4212[1966]));
j_4210 = 0D;
last_78 = now_4206;
c0_4211 = InvokeC(GV("performance", ref _ic4212[1967]), "now", ref _mc4224[301]);
InvokeC(ALL_76, "forEach", ref _mc4224[304], Fn((V _arrowThis4234, int _argc4227, V I_4233, V _a4230, V _a4231, V _a4232, V[] _rest4228) => {
MC[] _mc4238 = _mc;
IC[] _ic4236 = _ic;
double dt_4235 = 0;
if (Truthy(GetC(I_4233, "sqHold", ref _ic4236[1968]))) {
return default;
}
if (NumTruthy(((j_4210++ + F_4209) % ToNum(N_4208)))) {
return default;
}
if (Truthy((GetC(I_4233, "key", ref _ic4236[1969]) is var _t4237 && !Truthy(_t4237) ? _t4237 : GetC(GV("window", ref _ic4236[1970]), "SquishLazy", ref _ic4236[1971])))) {
InvokeC(GetC(GV("window", ref _ic4236[1973]), "SquishLazy", ref _ic4236[1974]), "need", ref _mc4238[302], GetC(I_4233, "key", ref _ic4236[1972]));
}
dt_4235 = H419(((ToNum(now_4206) - ToNum((GetC(I_4233, "sqT", ref _ic4236[1975]) is var _t4239 && Truthy(_t4239) ? _t4239 : ((V)((ToNum(now_4206) - (16D * ToNum(N_4208)))))))) / 1000D), 0.001, (1D / 20D));
SetC(I_4233, "sqT", now_4206, ref _ic4236[1976]);
try {
Call(tick_67, V.Undef, I_4233, now_4206, ((V)(dt_4235)));
} catch (System.Exception _ex4240) {
V e_4241 = default;
e_4241 = Caught(_ex4240);
if (!(Truthy(GetC(I_4233, "err", ref _ic4236[1977])))) {
SetC(I_4233, "err", ((V)(1D)), ref _ic4236[1978]);
InvokeC(GV("console", ref _ic4236[1979]), "error", ref _mc4238[303], ((V)("RiveRig")), e_4241);
}
}
return default;
}, 1, "", true));
if (Truthy(((SP_4207 is var _t4242 && !Truthy(_t4242) ? _t4242 : GetC(SP_4207, "rigCost", ref _ic4212[1980])) is var _t4243 && !Truthy(_t4243) ? _t4243 : ((V)(j_4210))))) {
InvokeC(SP_4207, "rigCost", ref _mc4224[306], ((V)((ToNum(InvokeC(GV("performance", ref _ic4212[1981]), "now", ref _mc4224[305])) - ToNum(c0_4211)))), N_4208);
}
return default;
}, 1, "loop", false);
rgbOf_89 = FnTup((V _self4244, int _argc4245, V e_4251, V _a4248, V _a4249, V _a4250, V[] _rest4246) => {
MC[] _mc4256 = _mc;
IC[] _ic4254 = _ic;
if (_self4244.IsNullish) _self4244 = GlobalV;
try {
V f_4252 = default;
V m_4253 = default;
f_4252 = (GetC(Call(GV("getComputedStyle", ref _ic4254[1982]), V.Undef, e_4251), "fill", ref _ic4254[1983]) is var _t4255 && Truthy(_t4255) ? _t4255 : ((V)("")));
m_4253 = InvokeC(f_4252, "match", ref _mc4256[307], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_4253)) {
V svg_4257 = default;
V g_4258 = default;
V cs_4259 = default;
svg_4257 = GetC(e_4251, "ownerSVGElement", ref _ic4254[1984]);
g_4258 = (svg_4257 is var _t4260 && !Truthy(_t4260) ? _t4260 : InvokeC(svg_4257, "querySelector", ref _mc4256[308], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_4253, 1)).S("\"]").End()))));
{
double i_4261 = 0;
i_4261 = 0D;
while (true) {
if (!(Truthy(((((i_4261 < 3D) ? V.True : V.False) is var _t4263 && !Truthy(_t4263) ? _t4263 : g_4258) is var _t4264 && !Truthy(_t4264) ? _t4264 : (!(Truthy(InvokeC(g_4258, "querySelector", ref _mc4256[309], ((V)("stop"))))) ? V.True : V.False))))) break;
V hr_4265 = default;
hr_4265 = InvokeC(((InvokeC(g_4258, "getAttribute", ref _mc4256[310], ((V)("href"))) is var _t4266 && Truthy(_t4266) ? _t4266 : InvokeC(g_4258, "getAttribute", ref _mc4256[311], ((V)("xlink:href")))) is var _t4267 && Truthy(_t4267) ? _t4267 : ((V)(""))), "slice", ref _mc4256[312], ((V)(1D)));
g_4258 = (Truthy(hr_4265) ? InvokeC(svg_4257, "querySelector", ref _mc4256[313], ((V)(JsStrBuf.Begin().S("[id=\"").V(hr_4265).S("\"]").End()))) : V.Null);
i_4261++;
}
}
cs_4259 = (Truthy(g_4258) ? InvokeC(InvokeC(new ArrBuilder().Spread(InvokeC(g_4258, "querySelectorAll", ref _mc4256[314], ((V)("stop")))).V, "map", ref _mc4256[315], FnTup((V _arrowThis4275, int _argc4268, V s_4274, V _a4271, V _a4272, V _a4273, V[] _rest4269) => {
IC[] _ic4276 = _ic;
return CallT(rgbP_88, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic4276[1986]), V.Undef, s_4274), "stopColor", ref _ic4276[1987]));
}, 1, "", true)), "filter", ref _mc4256[316], GV("Boolean", ref _ic4254[1985])) : Arr());
if (!(Truthy(GetLen(cs_4259)))) {
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc4256[318], Fn((V _arrowThis4284, int _argc4277, V i_4283, V _a4280, V _a4281, V _a4282, V[] _rest4278) => {
MC[] _mc4294 = _mc;
return ((V)((ToNum(InvokeC(cs_4259, "reduce", ref _mc4294[317], Fn((V _arrowThis4293, int _argc4285, V a_4291, V c_4292, V _a4289, V _a4290, V[] _rest4286) => {
return Add(a_4291, GetK(c_4292, i_4283));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(cs_4259)))));
}, 1, "", true)));
}
return Tup.Of((Call(rgbP_88, V.Undef, f_4252) is var _t4295 && Truthy(_t4295) ? _t4295 : Arr(((V)(200D)), ((V)(140D)), ((V)(100D)))));
} catch (System.Exception _ex4296) {
V x_4297 = default;
x_4297 = Caught(_ex4296);
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return default;
}, 1, "rgbOf", false);
hsl_90 = FnTup((V _self4298, int _argc4299, V _a4301, V _a4302, V _a4303, V _a4304, V[] _rest4300) => {
double mx_4312 = 0;
double mn_4313 = 0;
double l_4314 = 0;
double h_4315 = 0;
double s_4316 = 0;
V r_4307 = default;
V g_4309 = default;
V b_4311 = default;
if (_self4298.IsNullish) _self4298 = GlobalV;
{ V _t4305 = ListOf(_a4301);
{ V _t4306 = GetIdx(_t4305, 0D);
r_4307 = _t4306; }
{ V _t4308 = GetIdx(_t4305, 1D);
g_4309 = _t4308; }
{ V _t4310 = GetIdx(_t4305, 2D);
b_4311 = _t4310; }
}
r_4307 = ((V)((ToNum(r_4307) / 255D)));
g_4309 = ((V)((ToNum(g_4309) / 255D)));
b_4311 = ((V)((ToNum(b_4311) / 255D)));
mx_4312 = Max(ToNum(r_4307), ToNum(g_4309), ToNum(b_4311));
mn_4313 = Min(ToNum(r_4307), ToNum(g_4309), ToNum(b_4311));
l_4314 = ((mx_4312 + mn_4313) / 2D);
h_4315 = 0D;
s_4316 = 0D;
if ((mx_4312 != mn_4313)) {
double d_4317 = 0;
d_4317 = (mx_4312 - mn_4313);
s_4316 = ((l_4314 > 0.5) ? (d_4317 / ((2D - mx_4312) - mn_4313)) : (d_4317 / (mx_4312 + mn_4313)));
h_4315 = (SEqN(r_4307, mx_4312) ? (((ToNum(g_4309) - ToNum(b_4311)) / d_4317) + (Lt(g_4309, b_4311) ? 6D : 0D)) : (SEqN(g_4309, mx_4312) ? (((ToNum(b_4311) - ToNum(r_4307)) / d_4317) + 2D) : (((ToNum(r_4307) - ToNum(g_4309)) / d_4317) + 4D)));
h_4315 = (h_4315 / 6D);
}
return new Tup(((V)(h_4315)), ((V)(s_4316)), ((V)(l_4314)));
return default;
}, 1, "hsl", false);
hex_91 = Fn((V _self4318, int _argc4319, V _a4321, V _a4322, V _a4323, V _a4324, V[] _rest4320) => {
MC[] _mc4352 = _mc;
V f_4332 = default;
V h_4327 = default;
V s_4329 = default;
V l_4331 = default;
if (_self4318.IsNullish) _self4318 = GlobalV;
{ V _t4325 = ListOf(_a4321);
{ V _t4326 = GetIdx(_t4325, 0D);
h_4327 = _t4326; }
{ V _t4328 = GetIdx(_t4325, 1D);
s_4329 = _t4328; }
{ V _t4330 = GetIdx(_t4325, 2D);
l_4331 = _t4330; }
}
f_4332 = Fn((V _arrowThis4340, int _argc4333, V n_4339, V _a4336, V _a4337, V _a4338, V[] _rest4334) => {
double k_4341 = 0;
double a_4342 = 0;
k_4341 = (ToNum(Add(n_4339, ((V)((ToNum(h_4327) * 12D))))) % 12D);
a_4342 = (ToNum(s_4329) * Min(ToNum(l_4331), (1D - ToNum(l_4331))));
return ((V)(Round((255D * (ToNum(l_4331) - (a_4342 * Max((-1D), Min((k_4341 - 3D), (9D - k_4341), 1D))))))));
return default;
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(Arr(Call(f_4332, V.Undef, ((V)(0D))), Call(f_4332, V.Undef, ((V)(8D))), Call(f_4332, V.Undef, ((V)(4D)))), "map", ref _mc4352[321], Fn((V _arrowThis4350, int _argc4343, V v_4349, V _a4346, V _a4347, V _a4348, V[] _rest4344) => {
MC[] _mc4351 = _mc;
return InvokeC(InvokeC(v_4349, "toString", ref _mc4351[319], ((V)(16D))), "padStart", ref _mc4351[320], ((V)(2D)), ((V)("0")));
}, 1, "", true)), "join", ref _mc4352[322], ((V)("")))).End()));
return default;
}, 1, "hex", false);
lightSrc_95 = Fn((V _self4353, int _argc4354, V I_4360, V k_4361, V _a4358, V _a4359, V[] _rest4355) => {
MC[] _mc4380 = _mc;
IC[] _ic4363 = _ic;
V E_4362 = default;
if (_self4353.IsNullish) _self4353 = GlobalV;
E_4362 = (GetC(I_4360, "E", ref _ic4363[1988]) is var _t4364 && Truthy(_t4364) ? _t4364 : NewObj(0).V);
if (SEqS(k_4361, "head")) {
return GetC(E_4362, "skull", ref _ic4363[1989]);
}
if (SEqS(k_4361, "body")) {
return GetC(E_4362, "body", ref _ic4363[1990]);
}
if (SEqS(k_4361, "mane")) {
return GetC(E_4362, "mane", ref _ic4363[1991]);
}
if (SEqS(k_4361, "tail")) {
return GetC(E_4362, "tailF", ref _ic4363[1992]);
}
if ((SEqS(k_4361, "armL") || SEqS(k_4361, "armR"))) {
return (GetC(E_4362, "arms", ref _ic4363[1993]) is var _t4365 && !Truthy(_t4365) ? _t4365 : GetIdx(GetC(E_4362, "arms", ref _ic4363[1994]), (SEqS(k_4361, "armL") ? 0D : 1D)));
}
if ((SEqS(k_4361, "footL") || SEqS(k_4361, "footR"))) {
return ((GetC(E_4362, "feet", ref _ic4363[1995]) is var _t4366 && !Truthy(_t4366) ? _t4366 : GetIdx(GetC(E_4362, "feet", ref _ic4363[1996]), (SEqS(k_4361, "footL") ? 0D : 1D))) is var _t4367 && !Truthy(_t4367) ? _t4367 : GetC(GetIdx(GetC(E_4362, "feet", ref _ic4363[1997]), (SEqS(k_4361, "footL") ? 0D : 1D)), "f", ref _ic4363[1998]));
}
if ((SEqS(k_4361, "earL") || SEqS(k_4361, "earR"))) {
V e_4368 = default;
e_4368 = InvokeC((GetC(E_4362, "ears", ref _ic4363[2003]) is var _t4379 && Truthy(_t4379) ? _t4379 : Arr()), "find", ref _mc4380[323], Fn((V _arrowThis4376, int _argc4369, V x_4375, V _a4372, V _a4373, V _a4374, V[] _rest4370) => {
IC[] _ic4377 = _ic;
return (GetC(x_4375, "o", ref _ic4377[1999]) is var _t4378 && !Truthy(_t4378) ? _t4378 : (SEq(GetC(GetC(x_4375, "o", ref _ic4377[2000]), "parentNode", ref _ic4377[2001]), GetK(GetC(I_4360, "pg", ref _ic4377[2002]), k_4361)) ? V.True : V.False));
}, 1, "", true));
return (e_4368 is var _t4381 && !Truthy(_t4381) ? _t4381 : GetC(e_4368, "o", ref _ic4363[2004]));
}
return V.Null;
return default;
}, 2, "lightSrc", false);
applyLook_97 = Fn((V _self4382, int _argc4383, V I_4389, V _a4386, V _a4387, V _a4388, V[] _rest4384) => {
MC[] _mc4397 = _mc;
IC[] _ic4392 = _ic;
V LK_4390 = default;
V L_4391 = default;
if (_self4382.IsNullish) _self4382 = GlobalV;
LK_4390 = (!GetC(I_4389, "lookM", ref _ic4392[2006]).IsNullish ? GetC(I_4389, "lookM", ref _ic4392[2005]) : ((V)(LOOK_87)));
L_4391 = (Truthy(LK_4390) ? Object_assign(NewObj(0).V, (GetC(I_4389, "sceneL", ref _ic4392[2007]) is var _t4393 && Truthy(_t4393) ? _t4393 : LOOK0_85), (GetK(MODES_86, LK_4390) is var _t4394 && Truthy(_t4394) ? _t4394 : NewObj(0).V)) : V.Null);
if (Truthy((L_4391 is var _t4395 && !Truthy(_t4395) ? _t4395 : (SEq(GetC(L_4391, "lineC", ref _ic4392[2008]), V.Null) ? V.True : V.False)))) {
Delete(L_4391, "lineC");
}
if (Truthy(((L_4391 is var _t4396 && !Truthy(_t4396) ? _t4396 : (GetC(L_4391, "face", ref _ic4392[2009]).IsNullish ? V.True : V.False)) is var _t4398 && !Truthy(_t4398) ? _t4398 : InvokeC(FACE_96, "has", ref _mc4397[324], GetC(I_4389, "key", ref _ic4392[2010]))))) {
SetC(L_4391, "face", InvokeC(FACE_96, "get", ref _mc4397[325], GetC(I_4389, "key", ref _ic4392[2011])), ref _ic4392[2012]);
}
SetC(I_4389, "curL", L_4391, ref _ic4392[2013]);
if (Truthy(GetC(I_4389, "root", ref _ic4392[2014]))) {
Call(setLight_104, V.Undef, I_4389, L_4391);
}
SetC(I_4389, "olDirty", ((V)(1D)), ref _ic4392[2015]);
return default;
}, 1, "applyLook", false);
faceLines_98 = Fn((V _self4399, int _argc4400, V I_4406, V L_4407, V _a4404, V _a4405, V[] _rest4401) => {
MC[] _mc4436 = _mc;
IC[] _ic4412 = _ic;
V E_4408 = default;
V fw_4409 = default;
V NS_4410 = default;
V one_4411 = default;
if (_self4399.IsNullish) _self4399 = GlobalV;
E_4408 = (GetC(I_4406, "E", ref _ic4412[2016]) is var _t4413 && Truthy(_t4413) ? _t4413 : NewObj(0).V);
fw_4409 = ((L_4407 is var _t4414 && !Truthy(_t4414) ? _t4414 : GetC(L_4407, "face", ref _ic4412[2017])) is var _t4415 && Truthy(_t4415) ? _t4415 : ((V)(0D)));
NS_4410 = ((V)("http://www.w3.org/2000/svg"));
SetC(I_4406, "faceW", fw_4409, ref _ic4412[2018]);
one_4411 = Fn((V _arrowThis4424, int _argc4416, V e_4422, V w_4423, V _a4420, V _a4421, V[] _rest4417) => {
MC[] _mc4425 = _mc;
if (!(Truthy(e_4422))) {
return default;
}
if (Truthy(fw_4409)) {
InvokeC(e_4422, "setAttribute", ref _mc4425[326], ((V)("stroke")), Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, e_4422)));
InvokeC(e_4422, "setAttribute", ref _mc4425[327], ((V)("stroke-width")), ((V)(H423(ToNum(w_4423)))));
InvokeC(e_4422, "setAttribute", ref _mc4425[328], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4422, "setAttribute", ref _mc4425[329], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4425[331], Fn((V _arrowThis4433, int _argc4426, V a_4432, V _a4429, V _a4430, V _a4431, V[] _rest4427) => {
MC[] _mc4434 = _mc;
return InvokeC(e_4422, "removeAttribute", ref _mc4434[330], a_4432);
}, 1, "", true));
}
return default;
}, 2, "", true);
Call(one_4411, V.Undef, GetC(E_4408, "nose", ref _ic4412[2019]), ((V)((ToNum(fw_4409) * 1.7))));
Call(one_4411, V.Undef, GetC(E_4408, "mopen", ref _ic4412[2020]), ((V)((ToNum(fw_4409) * 1.7))));
if (Truthy(GetC(E_4408, "muzzle", ref _ic4412[2021]))) {
Call(one_4411, V.Undef, GetC(E_4408, "muzzle", ref _ic4412[2022]), ((V)((ToNum(fw_4409) * 1.6))));
if (Truthy(fw_4409)) {
InvokeC(GetC(E_4408, "muzzle", ref _ic4412[2025]), "setAttribute", ref _mc4436[332], ((V)("stroke")), Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, (GetC(E_4408, "skull", ref _ic4412[2023]) is var _t4435 && Truthy(_t4435) ? _t4435 : GetC(E_4408, "muzzle", ref _ic4412[2024])))));
InvokeC(GetC(E_4408, "muzzle", ref _ic4412[2026]), "setAttribute", ref _mc4436[333], ((V)("stroke-opacity")), ((V)("0.5")));
} else {
InvokeC(GetC(E_4408, "muzzle", ref _ic4412[2027]), "removeAttribute", ref _mc4436[334], ((V)("stroke-opacity")));
}
}
if (Truthy(GetC(E_4408, "mouth", ref _ic4412[2028]))) {
if (GetC(I_4406, "mouthW0", ref _ic4412[2029]).IsNullish) {
SetC(I_4406, "mouthW0", (InvokeC(GetC(E_4408, "mouth", ref _ic4412[2030]), "getAttribute", ref _mc4436[335], ((V)("stroke-width"))) is var _t4437 && Truthy(_t4437) ? _t4437 : ((V)("1.2"))), ref _ic4412[2031]);
}
InvokeC(GetC(E_4408, "mouth", ref _ic4412[2035]), "setAttribute", ref _mc4436[336], ((V)("stroke-width")), (Truthy(fw_4409) ? ((V)(H423(Max(ToNum(GetC(I_4406, "mouthW0", ref _ic4412[2032])), (ToNum(GetC(I_4406, "mouthW0", ref _ic4412[2033])) + (ToNum(fw_4409) * 0.55)))))) : GetC(I_4406, "mouthW0", ref _ic4412[2034])));
}
InvokeC((GetC(E_4408, "eyes", ref _ic4412[2049]) is var _t4462 && Truthy(_t4462) ? _t4462 : Arr()), "forEach", ref _mc4436[342], Fn((V _arrowThis4445, int _argc4438, V o_4444, V _a4441, V _a4442, V _a4443, V[] _rest4439) => {
MC[] _mc4448 = _mc;
IC[] _ic4446 = _ic;
if (!(Truthy(GetC(o_4444, "e", ref _ic4446[2036])))) {
return default;
}
if (Truthy(((!(Truthy(GetC(o_4444, "ring", ref _ic4446[2037]))) ? V.True : V.False) is var _t4447 && !Truthy(_t4447) ? _t4447 : fw_4409))) {
SetC(o_4444, "ring", InvokeC(GV("document", ref _ic4446[2038]), "createElementNS", ref _mc4448[337], NS_4410, ((V)("path"))), ref _ic4446[2039]);
InvokeC(Arr(((V)("fill")), ((V)("none")), ((V)("stroke-linecap")), ((V)("round")), ((V)("stroke-linejoin")), ((V)("round")), ((V)("pointer-events")), ((V)("none")), ((V)("data-lt")), ((V)("1"))), "reduce", ref _mc4448[339], Fn((V _arrowThis4459, int _argc4449, V k_4455, V v_4456, V i_4457, V a_4458, V[] _rest4450) => {
MC[] _mc4461 = _mc;
IC[] _ic4460 = _ic;
if (NumTruthy((ToNum(i_4457) % 2D))) {
InvokeC(GetC(o_4444, "ring", ref _ic4460[2040]), "setAttribute", ref _mc4461[338], GetIdx(a_4458, (ToNum(i_4457) - 1D)), v_4456);
}
return k_4455;
return default;
}, 4, "", true), ((V)(0D)));
InvokeC(GetC(o_4444, "e", ref _ic4446[2042]), "before", ref _mc4448[340], GetC(o_4444, "ring", ref _ic4446[2041]));
SetC(o_4444, "ringD", V.Null, ref _ic4446[2043]);
}
if (Truthy(GetC(o_4444, "ring", ref _ic4446[2044]))) {
SetC(GetC(GetC(o_4444, "ring", ref _ic4446[2045]), "style", ref _ic4446[2046]), "display", ((V)((Truthy(fw_4409) ? "" : "none"))), ref _ic4446[2047]);
InvokeC(GetC(o_4444, "ring", ref _ic4446[2048]), "setAttribute", ref _mc4448[341], ((V)("stroke")), ((V)("#1c1024")));
}
return default;
}, 1, "", true));
return default;
}, 2, "faceLines", false);
sqSvgPt_99 = Fn((V _self4463, int _argc4464, V e_4470, V x_4471, V y_4472, V _a4469, V[] _rest4465) => {
MC[] _mc4476 = _mc;
IC[] _ic4475 = _ic;
V s_4473 = default;
V q_4474 = default;
if (_self4463.IsNullish) _self4463 = GlobalV;
s_4473 = GetC(e_4470, "ownerSVGElement", ref _ic4475[2050]);
if ((!(Truthy(s_4473)) || !(Truthy(GetC(s_4473, "createSVGPoint", ref _ic4475[2051]))))) {
return New(GV("DOMPoint", ref _ic4475[2052]), x_4471, y_4472);
}
q_4474 = InvokeC(s_4473, "createSVGPoint", ref _mc4476[343]);
SetC(q_4474, "x", x_4471, ref _ic4475[2053]);
SetC(q_4474, "y", y_4472, ref _ic4475[2054]);
return q_4474;
return default;
}, 3, "sqSvgPt", false);
outlineEls_100 = Fn((V _self4477, int _argc4478, V I_4484, V _a4481, V _a4482, V _a4483, V[] _rest4479) => {
MC[] _mc4509 = _mc;
IC[] _ic4507 = _ic;
V root_4485 = default;
V els_4486 = default;
V info_4487 = default;
V all_4488 = default;
V late_4489 = default;
V tubes_4490 = default;
V filledT_4491 = default;
V rb_4492 = default;
double RA_4493 = 0;
V each_4494 = default;
V RSE_4495 = default;
V PART_4496 = default;
V roleOf_4497 = default;
V footOf_4498 = default;
V BE_4499 = default;
V fillA_4500 = default;
V @out_4501 = default;
V R0_4502 = default;
V rs_4503 = default;
V grp_4504 = default;
double ci_4505 = 0;
V tb_4506 = default;
if (_self4477.IsNullish) _self4477 = GlobalV;
root_4485 = (GetC(I_4484, "root", ref _ic4507[2055]) is var _t4508 && Truthy(_t4508) ? _t4508 : GetC(I_4484, "art", ref _ic4507[2056]));
if (((!(Truthy(root_4485)) || !(Truthy(GetC(root_4485, "getCTM", ref _ic4507[2057])))) || !(Truthy(InvokeC(root_4485, "getCTM", ref _mc4509[344]))))) {
return V.Null;
}
els_4486 = InvokeC(new ArrBuilder().Spread(InvokeC(root_4485, "querySelectorAll", ref _mc4509[346], ((V)("path,ellipse,circle,rect,polygon")))).V, "filter", ref _mc4509[347], Fn((V _arrowThis4517, int _argc4510, V e_4516, V _a4513, V _a4514, V _a4515, V[] _rest4511) => {
MC[] _mc4518 = _mc;
return (!(Truthy(InvokeC(e_4516, "closest", ref _mc4518[345], ((V)("defs,clipPath,mask,pattern,[data-lt],[data-nol]"))))) ? V.True : V.False);
}, 1, "", true));
info_4487 = Arr();
all_4488 = Arr();
late_4489 = Arr();
tubes_4490 = Arr();
filledT_4491 = New(GV("Set", ref _ic4507[2058]));
rb_4492 = InvokeC(root_4485, "getBoundingClientRect", ref _mc4509[348]);
RA_4493 = Max(1D, (ToNum(GetC(rb_4492, "width", ref _ic4507[2059])) * ToNum(GetC(rb_4492, "height", ref _ic4507[2060]))));
each_4494 = Arr();
RSE_4495 = Call(Fn((V _arrowThis4526, int _argc4519, V q_4525, V _a4522, V _a4523, V _a4524, V[] _rest4520) => {
IC[] _ic4527 = _ic;
return (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(q_4525, "a", ref _ic4527[2061])) * ToNum(GetC(q_4525, "d", ref _ic4527[2062]))) - (ToNum(GetC(q_4525, "b", ref _ic4527[2063])) * ToNum(GetC(q_4525, "c", ref _ic4527[2064])))))))) is var _t4528 && Truthy(_t4528) ? _t4528 : ((V)(1D)));
}, 1, "", true), V.Undef, InvokeC(root_4485, "getCTM", ref _mc4509[349]));
PART_4496 = New(GV("Set", ref _ic4507[2065]), Arr(((V)("head")), ((V)("arm")), ((V)("hand")), ((V)("foot")), ((V)("leg")), ((V)("wing")), ((V)("tail")), ((V)("earF")), ((V)("earP")), ((V)("pup"))));
roleOf_4497 = New(GV("Map", ref _ic4507[2066]));
InvokeC((GetC(I_4484, "items", ref _ic4507[2071]) is var _t4541 && Truthy(_t4541) ? _t4541 : Arr()), "forEach", ref _mc4509[353], Fn((V _arrowThis4536, int _argc4529, V q_4535, V _a4532, V _a4533, V _a4534, V[] _rest4530) => {
MC[] _mc4539 = _mc;
IC[] _ic4537 = _ic;
if (Truthy((q_4535 is var _t4538 && !Truthy(_t4538) ? _t4538 : GetC(q_4535, "e", ref _ic4537[2067])))) {
InvokeC(roleOf_4497, "set", ref _mc4539[352], GetC(q_4535, "e", ref _ic4537[2068]), (InvokeC(PART_4496, "has", ref _mc4539[350], GetC(q_4535, "role", ref _ic4537[2069])) is var _t4540 && Truthy(_t4540) ? _t4540 : InvokeC(PART_4496, "has", ref _mc4539[351], GetC(q_4535, "pet", ref _ic4537[2070]))));
}
return default;
}, 1, "", true));
footOf_4498 = New(GV("Map", ref _ic4507[2072]));
BE_4499 = ((!(Truthy(GetC(I_4484, "generic", ref _ic4507[2073]))) ? V.True : V.False) is var _t4542 && !Truthy(_t4542) ? _t4542 : GetC(I_4484, "E", ref _ic4507[2074]));
if (Truthy(BE_4499)) {
InvokeC(InvokeC(Arr(GetC(BE_4499, "skull", ref _ic4507[2078]), GetC(BE_4499, "tailF", ref _ic4507[2079])), "concat", ref _mc4509[356], (GetC(BE_4499, "arms", ref _ic4507[2075]) is var _t4552 && Truthy(_t4552) ? _t4552 : Arr()), InvokeC((GetC(BE_4499, "ears", ref _ic4507[2077]) is var _t4563 && Truthy(_t4563) ? _t4563 : Arr()), "map", ref _mc4509[355], Fn((V _arrowThis4560, int _argc4553, V x_4559, V _a4556, V _a4557, V _a4558, V[] _rest4554) => {
IC[] _ic4561 = _ic;
return (x_4559 is var _t4562 && !Truthy(_t4562) ? _t4562 : GetC(x_4559, "o", ref _ic4561[2076]));
}, 1, "", true))), "forEach", ref _mc4509[357], Fn((V _arrowThis4550, int _argc4543, V e_4549, V _a4546, V _a4547, V _a4548, V[] _rest4544) => {
MC[] _mc4551 = _mc;
if (Truthy(e_4549)) {
InvokeC(roleOf_4497, "set", ref _mc4551[354], e_4549, (true ? V.True : V.False));
}
return default;
}, 1, "", true));
InvokeC((GetC(BE_4499, "feet", ref _ic4507[2083]) is var _t4576 && Truthy(_t4576) ? _t4576 : Arr()), "forEach", ref _mc4509[360], Fn((V _arrowThis4572, int _argc4564, V f_4570, V i_4571, V _a4568, V _a4569, V[] _rest4565) => {
MC[] _mc4575 = _mc;
IC[] _ic4573 = _ic;
if (Truthy((f_4570 is var _t4574 && !Truthy(_t4574) ? _t4574 : GetC(f_4570, "f", ref _ic4573[2080])))) {
InvokeC(roleOf_4497, "set", ref _mc4575[358], GetC(f_4570, "f", ref _ic4573[2081]), (true ? V.True : V.False));
InvokeC(footOf_4498, "set", ref _mc4575[359], GetC(f_4570, "f", ref _ic4573[2082]), ((V)((Truthy(i_4571) ? "footR" : "footL"))));
}
return default;
}, 2, "", true));
if (Truthy(GetC(BE_4499, "collar", ref _ic4507[2084]))) {
InvokeC(roleOf_4497, "set", ref _mc4509[361], GetC(BE_4499, "collar", ref _ic4507[2085]), (true ? V.True : V.False));
}
}
fillA_4500 = Fn((V _arrowThis4585, int _argc4577, V e_4583, V cs_4584, V _a4581, V _a4582, V[] _rest4578) => {
MC[] _mc4590 = _mc;
IC[] _ic4588 = _ic;
double a_4586 = 0;
V m_4587 = default;
a_4586 = ToNum(GetC(cs_4584, "fillOpacity", ref _ic4588[2086]));
m_4587 = InvokeC((GetC(cs_4584, "fill", ref _ic4588[2087]) is var _t4589 && Truthy(_t4589) ? _t4589 : ((V)(""))), "match", ref _mc4590[362], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_4587)) {
V svg_4591 = default;
V g_4592 = default;
V st_4593 = default;
svg_4591 = GetC(e_4583, "ownerSVGElement", ref _ic4588[2088]);
g_4592 = (svg_4591 is var _t4594 && !Truthy(_t4594) ? _t4594 : InvokeC(svg_4591, "querySelector", ref _mc4590[363], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_4587, 1)).S("\"]").End()))));
st_4593 = (Truthy(g_4592) ? new ArrBuilder().Spread(InvokeC(g_4592, "querySelectorAll", ref _mc4590[364], ((V)("stop")))).V : Arr());
if (Truthy(GetLen(st_4593))) {
a_4586 = (a_4586 * (ToNum(InvokeC(st_4593, "reduce", ref _mc4590[365], Fn((V _arrowThis4603, int _argc4595, V t_4601, V x_4602, V _a4599, V _a4600, V[] _rest4596) => {
IC[] _ic4604 = _ic;
return Add(t_4601, ((V)(ToNum(GetC(Call(GV("getComputedStyle", ref _ic4604[2089]), V.Undef, x_4602), "stopOpacity", ref _ic4604[2090])))));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(st_4593))));
}
}
return ((V)(a_4586));
return default;
}, 2, "", true);
InvokeC(els_4486, "forEach", ref _mc4509[386], Fn((V _arrowThis4612, int _argc4605, V e_4611, V _a4608, V _a4609, V _a4610, V[] _rest4606) => {
MC[] _mc4628 = _mc;
IC[] _ic4624 = _ic;
V cs_4613 = default;
double op_4614 = 0;
V cl_4615 = default;
V a_4616 = default;
V hid_4617 = default;
V ctm_4618 = default;
double fa_4619 = 0;
V it_4620 = default;
V olg_4621 = default;
V ss_4622 = default;
V r_4623 = default;
cs_4613 = Call(GV("getComputedStyle", ref _ic4624[2091]), V.Undef, e_4611);
if ((!(Truthy(GetC(cs_4613, "fill", ref _ic4624[2092]))) || SEqS(GetC(cs_4613, "fill", ref _ic4624[2093]), "none"))) {
if (Truthy(((((((SEqS(GetC(e_4611, "tagName", ref _ic4624[2094]), "path") ? V.True : V.False) is var _t4625 && !Truthy(_t4625) ? _t4625 : GetC(cs_4613, "stroke", ref _ic4624[2095])) is var _t4626 && !Truthy(_t4626) ? _t4626 : (!SEqS(GetC(cs_4613, "stroke", ref _ic4624[2096]), "none") ? V.True : V.False)) is var _t4627 && !Truthy(_t4627) ? _t4627 : ((!(Truthy(GetC(cs_4613, "strokeDasharray", ref _ic4624[2097]))) || SEqS(GetC(cs_4613, "strokeDasharray", ref _ic4624[2098]), "none")) ? V.True : V.False)) is var _t4629 && !Truthy(_t4629) ? _t4629 : (!(Truthy(InvokeC(e_4611, "getAttribute", ref _mc4628[366], ((V)("clip-path"))))) ? V.True : V.False)) is var _t4630 && !Truthy(_t4630) ? _t4630 : (!(Truthy(InvokeC(e_4611, "getAttribute", ref _mc4628[367], ((V)("mask"))))) ? V.True : V.False)))) {
PushC(tubes_4490, ref _mc4628[368], e_4611);
}
return default;
}
if (SEqS(GetC(cs_4613, "visibility", ref _ic4624[2099]), "hidden")) {
return default;
}
op_4614 = (SEqS(GetC(cs_4613, "display", ref _ic4624[2101]), "none") ? 0D : ToNum(GetC(cs_4613, "opacity", ref _ic4624[2100])));
cl_4615 = (!(!(Truthy((InvokeC(e_4611, "getAttribute", ref _mc4628[369], ((V)("clip-path"))) is var _t4631 && Truthy(_t4631) ? _t4631 : InvokeC(e_4611, "getAttribute", ref _mc4628[370], ((V)("mask"))))))) ? V.True : V.False);
a_4616 = GetC(e_4611, "parentNode", ref _ic4624[2102]);
hid_4617 = (SEqS(GetC(cs_4613, "display", ref _ic4624[2103]), "none") ? V.True : V.False);
while (Truthy(((a_4616 is var _t4632 && !Truthy(_t4632) ? _t4632 : (!SEq(a_4616, root_4485) ? V.True : V.False)) is var _t4633 && !Truthy(_t4633) ? _t4633 : (SEqN(GetC(a_4616, "nodeType", ref _ic4624[2104]), 1D) ? V.True : V.False)))) {
V s2_4634 = default;
if (Truthy((((InvokeC(a_4616, "getAttribute", ref _mc4628[371], ((V)("clip-path"))) is var _t4635 && Truthy(_t4635) ? _t4635 : InvokeC(a_4616, "getAttribute", ref _mc4628[372], ((V)("mask")))) is var _t4638 && !Truthy(_t4638) ? _t4638 : (!(Truthy(((BE_4499 is var _t4636 && !Truthy(_t4636) ? _t4636 : InvokeC(roleOf_4497, "get", ref _mc4628[373], e_4611)) is var _t4637 && !Truthy(_t4637) ? _t4637 : (SEq(GetC(a_4616, "parentNode", ref _ic4624[2105]), root_4485) ? V.True : V.False)))) ? V.True : V.False)) is var _t4640 && !Truthy(_t4640) ? _t4640 : (!(Truthy((InvokeC(roleOf_4497, "get", ref _mc4628[374], e_4611) is var _t4639 && !Truthy(_t4639) ? _t4639 : InvokeC(a_4616, "hasAttribute", ref _mc4628[375], ((V)("data-olm")))))) ? V.True : V.False)))) {
cl_4615 = (true ? V.True : V.False);
}
s2_4634 = Call(GV("getComputedStyle", ref _ic4624[2106]), V.Undef, a_4616);
if (SEqS(GetC(s2_4634, "display", ref _ic4624[2107]), "none")) {
hid_4617 = (true ? V.True : V.False);
break;
}
op_4614 = (op_4614 * ToNum(GetC(s2_4634, "opacity", ref _ic4624[2108])));
a_4616 = GetC(a_4616, "parentNode", ref _ic4624[2109]);
}
if (Truthy((hid_4617 is var _t4641 && Truthy(_t4641) ? _t4641 : ((op_4614 < 0.5) ? V.True : V.False)))) {
if (!(Truthy(cl_4615))) {
PushC(late_4489, ref _mc4628[376], e_4611);
}
return default;
}
ctm_4618 = InvokeC(e_4611, "getCTM", ref _mc4628[377]);
if (!(Truthy(ctm_4618))) {
return default;
}
fa_4619 = (ToNum(Call(fillA_4500, V.Undef, e_4611, cs_4613)) * op_4614);
it_4620 = Lit(ref _sh[37], _ln[37], e_4611, ctm_4618, InvokeC(ctm_4618, "inverse", ref _mc4628[378]), GetLen(all_4488));
if ((fa_4619 >= 0.35)) {
PushC(all_4488, ref _mc4628[379], it_4620);
}
olg_4621 = ((!(Truthy(cl_4615)) ? V.True : V.False) is var _t4642 && !Truthy(_t4642) ? _t4642 : InvokeC(e_4611, "closest", ref _mc4628[380], ((V)("[data-ol]"))));
if (Truthy((olg_4621 is var _t4643 && !Truthy(_t4643) ? _t4643 : ((fa_4619 >= 0.6) ? V.True : V.False)))) {
PushC(each_4494, ref _mc4628[383], Lit(ref _sh[38], _ln[38], e_4611, (Call(rgbP_88, V.Undef, InvokeC(olg_4621, "getAttribute", ref _mc4628[381], ((V)("data-olc")))) is var _t4644 && Truthy(_t4644) ? _t4644 : Call(rgbOf_89, V.Undef, e_4611)), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(ctm_4618, "a", ref _ic4624[2110])) * ToNum(GetC(ctm_4618, "d", ref _ic4624[2111]))) - (ToNum(GetC(ctm_4618, "b", ref _ic4624[2112])) * ToNum(GetC(ctm_4618, "c", ref _ic4624[2113])))))) / ToNum(RSE_4495)))) is var _t4645 && Truthy(_t4645) ? _t4645 : ((V)(1D))), (true ? V.True : V.False), (((V)(ToNum(InvokeC(olg_4621, "getAttribute", ref _mc4628[382], ((V)("data-ol")))))) is var _t4646 && Truthy(_t4646) ? _t4646 : ((V)(1D)))));
return default;
}
ss_4622 = (((((!(Truthy(cl_4615)) && (fa_4619 >= 0.6)) ? V.True : V.False) is var _t4647 && !Truthy(_t4647) ? _t4647 : GetC(cs_4613, "stroke", ref _ic4624[2114])) is var _t4648 && !Truthy(_t4648) ? _t4648 : (!SEqS(GetC(cs_4613, "stroke", ref _ic4624[2115]), "none") ? V.True : V.False)) is var _t4649 && !Truthy(_t4649) ? _t4649 : (SEq(GetC(cs_4613, "stroke", ref _ic4624[2116]), GetC(cs_4613, "fill", ref _ic4624[2117])) ? V.True : V.False));
if (Truthy(ss_4622)) {
SetC(it_4620, "ss", ((V)(1D)), ref _ic4624[2118]);
}
if (Truthy(((cl_4615 is var _t4650 && Truthy(_t4650) ? _t4650 : ((fa_4619 < 0.6) ? V.True : V.False)) is var _t4653 && Truthy(_t4653) ? _t4653 : ((GetC(cs_4613, "stroke", ref _ic4624[2119]) is var _t4651 && !Truthy(_t4651) ? _t4651 : (!SEqS(GetC(cs_4613, "stroke", ref _ic4624[2120]), "none") ? V.True : V.False)) is var _t4652 && !Truthy(_t4652) ? _t4652 : (!(Truthy(ss_4622)) ? V.True : V.False))))) {
return default;
}
r_4623 = InvokeC(e_4611, "getBoundingClientRect", ref _mc4628[384]);
if (((ToNum(GetC(r_4623, "width", ref _ic4624[2121])) * ToNum(GetC(r_4623, "height", ref _ic4624[2122]))) < (RA_4493 * 0.004))) {
return default;
}
PushC(info_4487, ref _mc4628[385], it_4620);
return default;
}, 1, "", true));
@out_4501 = Arr();
R0_4502 = InvokeC(root_4485, "getCTM", ref _mc4509[387]);
rs_4503 = (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(R0_4502, "a", ref _ic4507[2123])) * ToNum(GetC(R0_4502, "d", ref _ic4507[2124]))) - (ToNum(GetC(R0_4502, "b", ref _ic4507[2125])) * ToNum(GetC(R0_4502, "c", ref _ic4507[2126])))))))) is var _t4654 && Truthy(_t4654) ? _t4654 : ((V)(1D)));
InvokeC(info_4487, "forEach", ref _mc4509[401], Fn((V _arrowThis4663, int _argc4655, V it_4661, V i_4662, V _a4659, V _a4660, V[] _rest4656) => {
MC[] _mc4672 = _mc;
IC[] _ic4671 = _ic;
V len_4664 = default;
V bb_4665 = default;
double N_4666 = 0;
double cov_4667 = 0;
V under_4668 = default;
V bx_4669 = default;
V by_4670 = default;
len_4664 = ((V)(0D));
bb_4665 = V.Null;
try {
len_4664 = InvokeC(GetC(it_4661, "e", ref _ic4671[2127]), "getTotalLength", ref _mc4672[388]);
bb_4665 = InvokeC(GetC(it_4661, "e", ref _ic4671[2128]), "getBBox", ref _mc4672[389]);
} catch (System.Exception _ex4673) {
V x_4674 = default;
x_4674 = Caught(_ex4673);

}
if ((!(Truthy(len_4664)) || !(Truthy(bb_4665)))) {
return default;
}
N_4666 = 28D;
cov_4667 = 0D;
under_4668 = InvokeC(all_4488, "slice", ref _mc4672[390], ((V)(0D)), GetC(it_4661, "idx", ref _ic4671[2129]));
bx_4669 = Add(GetC(bb_4665, "x", ref _ic4671[2130]), ((V)((ToNum(GetC(bb_4665, "width", ref _ic4671[2131])) / 2D))));
by_4670 = Add(GetC(bb_4665, "y", ref _ic4671[2132]), ((V)((ToNum(GetC(bb_4665, "height", ref _ic4671[2133])) / 2D))));
{
double j_4675 = 0;
j_4675 = 0D;
while (true) {
if (!((j_4675 < N_4666))) break;
V p0_4677 = default;
double vx_4678 = 0;
double vy_4679 = 0;
V vl_4680 = default;
double nd_4681 = 0;
V sp_4682 = default;
p0_4677 = InvokeC(GetC(it_4661, "e", ref _ic4671[2134]), "getPointAtLength", ref _mc4672[391], ((V)(((ToNum(len_4664) * (j_4675 + 0.5)) / N_4666))));
vx_4678 = (ToNum(bx_4669) - ToNum(GetC(p0_4677, "x", ref _ic4671[2135])));
vy_4679 = (ToNum(by_4670) - ToNum(GetC(p0_4677, "y", ref _ic4671[2136])));
vl_4680 = (((V)(Hypot(vx_4678, vy_4679))) is var _t4683 && Truthy(_t4683) ? _t4683 : ((V)(1D)));
nd_4681 = Min(1.2, (ToNum(vl_4680) * 0.5));
sp_4682 = InvokeC(New(GV("DOMPoint", ref _ic4671[2140]), Add(GetC(p0_4677, "x", ref _ic4671[2138]), ((V)(((vx_4678 / ToNum(vl_4680)) * nd_4681)))), Add(GetC(p0_4677, "y", ref _ic4671[2139]), ((V)(((vy_4679 / ToNum(vl_4680)) * nd_4681))))), "matrixTransform", ref _mc4672[392], GetC(it_4661, "ctm", ref _ic4671[2137]));
{
double k_4684 = 0;
k_4684 = 0D;
while (true) {
if (!(Lt(((V)(k_4684)), GetLen(under_4668)))) break;
V lp_4686 = default;
if (Truthy(((GetC(it_4661, "ss", ref _ic4671[2141]) is var _t4687 && !Truthy(_t4687) ? _t4687 : GetC(GetIdx(under_4668, k_4684), "ss", ref _ic4671[2142])) is var _t4688 && !Truthy(_t4688) ? _t4688 : (SEq(GetC(GetC(GetIdx(under_4668, k_4684), "e", ref _ic4671[2143]), "parentNode", ref _ic4671[2144]), GetC(GetC(it_4661, "e", ref _ic4671[2145]), "parentNode", ref _ic4671[2146])) ? V.True : V.False)))) {
goto _cont4685;
}
lp_4686 = InvokeC(sp_4682, "matrixTransform", ref _mc4672[393], GetC(GetIdx(under_4668, k_4684), "inv", ref _ic4671[2147]));
if (Truthy(InvokeC(GetC(GetIdx(under_4668, k_4684), "e", ref _ic4671[2151]), "isPointInFill", ref _mc4672[394], Call(sqSvgPt_99, V.Undef, GetC(GetIdx(under_4668, k_4684), "e", ref _ic4671[2148]), GetC(lp_4686, "x", ref _ic4671[2149]), GetC(lp_4686, "y", ref _ic4671[2150]))))) {
cov_4667++;
break;
}
_cont4685: ;
k_4684++;
}
}
j_4675++;
}
}
if (Truthy(GetC(it_4661, "ss", ref _ic4671[2152]))) {
if (Truthy(((((cov_4667 / N_4666) < 0.88) ? V.True : V.False) is var _t4689 && Truthy(_t4689) ? _t4689 : InvokeC(roleOf_4497, "get", ref _mc4672[395], GetC(it_4661, "e", ref _ic4671[2153]))))) {
PushC(tubes_4490, ref _mc4672[396], GetC(it_4661, "e", ref _ic4671[2154]));
InvokeC(filledT_4491, "add", ref _mc4672[397], GetC(it_4661, "e", ref _ic4671[2155]));
}
return default;
}
if (Truthy(((((cov_4667 / N_4666) < 0.88) ? V.True : V.False) is var _t4690 && Truthy(_t4690) ? _t4690 : InvokeC(roleOf_4497, "get", ref _mc4672[398], GetC(it_4661, "e", ref _ic4671[2156]))))) {
PushC(@out_4501, ref _mc4672[400], Lit(ref _sh[39], _ln[39], GetC(it_4661, "e", ref _ic4671[2157]), Call(rgbOf_89, V.Undef, GetC(it_4661, "e", ref _ic4671[2158])), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(GetC(it_4661, "ctm", ref _ic4671[2159]), "a", ref _ic4671[2160])) * ToNum(GetC(GetC(it_4661, "ctm", ref _ic4671[2161]), "d", ref _ic4671[2162]))) - (ToNum(GetC(GetC(it_4661, "ctm", ref _ic4671[2163]), "b", ref _ic4671[2164])) * ToNum(GetC(GetC(it_4661, "ctm", ref _ic4671[2165]), "c", ref _ic4671[2166])))))) / ToNum(rs_4503)))) is var _t4691 && Truthy(_t4691) ? _t4691 : ((V)(1D))), (((cov_4667 / N_4666) >= 0.88) ? V.True : V.False), InvokeC(footOf_4498, "get", ref _mc4672[399], GetC(it_4661, "e", ref _ic4671[2167]))));
}
return default;
}, 2, "", true));
grp_4504 = New(GV("Map", ref _ic4507[2168]));
InvokeC(@out_4501, "forEach", ref _mc4509[409], Fn((V _arrowThis4699, int _argc4692, V o_4698, V _a4695, V _a4696, V _a4697, V[] _rest4693) => {
MC[] _mc4703 = _mc;
IC[] _ic4701 = _ic;
V k_4700 = default;
k_4700 = ((V)(JsStrBuf.Begin().V(((GetC(GetC(o_4698, "e", ref _ic4701[2169]), "parentNode", ref _ic4701[2170]) is var _t4702 && !Truthy(_t4702) ? _t4702 : GetC(GetC(GetC(o_4698, "e", ref _ic4701[2171]), "parentNode", ref _ic4701[2172]), "__olk", ref _ic4701[2173])) is var _t4704 && Truthy(_t4704) ? _t4704 : SetC(GetC(GetC(o_4698, "e", ref _ic4701[2175]), "parentNode", ref _ic4701[2176]), "__olk", InvokeC(GV("Math", ref _ic4701[2174]), "random", ref _mc4703[402]), ref _ic4701[2177]))).S(":").V(InvokeC(InvokeC(GetC(o_4698, "col", ref _ic4701[2178]), "map", ref _mc4703[403], Fn((V _arrowThis4712, int _argc4705, V v_4711, V _a4708, V _a4709, V _a4710, V[] _rest4706) => {
return ((V)(Round((ToNum(v_4711) / 22D))));
}, 1, "", true)), "join", ref _mc4703[404], ((V)(",")))).End()));
PushC((InvokeC(grp_4504, "get", ref _mc4703[405], k_4700) is var _t4713 && Truthy(_t4713) ? _t4713 : InvokeC(InvokeC(grp_4504, "set", ref _mc4703[406], k_4700, Arr()), "get", ref _mc4703[407], k_4700)), ref _mc4703[408], o_4698);
return default;
}, 1, "", true));
ci_4505 = 0D;
InvokeC(grp_4504, "forEach", ref _mc4509[411], Fn((V _arrowThis4721, int _argc4714, V list_4720, V _a4717, V _a4718, V _a4719, V[] _rest4715) => {
MC[] _mc4731 = _mc;
if (GeN(GetLen(list_4720), 5D)) {
ci_4505++;
InvokeC(list_4720, "forEach", ref _mc4731[410], Fn((V _arrowThis4729, int _argc4722, V o_4728, V _a4725, V _a4726, V _a4727, V[] _rest4723) => {
IC[] _ic4730 = _ic;
SetC(o_4728, "cl", ((V)(ci_4505)), ref _ic4730[2179]);
return default;
}, 1, "", true));
}
return default;
}, 1, "", true));
InvokeC(each_4494, "forEach", ref _mc4509[413], Fn((V _arrowThis4739, int _argc4732, V o_4738, V _a4735, V _a4736, V _a4737, V[] _rest4733) => {
MC[] _mc4740 = _mc;
return PushC(@out_4501, ref _mc4740[412], o_4738);
}, 1, "", true));
tb_4506 = InvokeC(tubes_4490, "map", ref _mc4509[416], Fn((V _arrowThis4748, int _argc4741, V e_4747, V _a4744, V _a4745, V _a4746, V[] _rest4742) => {
MC[] _mc4753 = _mc;
IC[] _ic4752 = _ic;
V cs_4749 = default;
V c_4750 = default;
V fl_4751 = default;
cs_4749 = Call(GV("getComputedStyle", ref _ic4752[2180]), V.Undef, e_4747);
c_4750 = InvokeC(e_4747, "getCTM", ref _mc4753[414]);
fl_4751 = InvokeC(filledT_4491, "has", ref _mc4753[415], e_4747);
return Lit(ref _sh[40], _ln[40], e_4747, fl_4751, (((V)(ParseFloat(GetC(cs_4749, "strokeWidth", ref _ic4752[2181])))) is var _t4754 && Truthy(_t4754) ? _t4754 : ((V)((Truthy(fl_4751) ? 0D : 1D)))), (GetC(cs_4749, "strokeLinecap", ref _ic4752[2182]) is var _t4755 && Truthy(_t4755) ? _t4755 : ((V)("round"))), (GetC(cs_4749, "strokeLinejoin", ref _ic4752[2183]) is var _t4756 && Truthy(_t4756) ? _t4756 : ((V)("round"))), (Truthy(fl_4751) ? Call(rgbOf_89, V.Undef, e_4747) : (Call(rgbP_88, V.Undef, GetC(cs_4749, "stroke", ref _ic4752[2184])) is var _t4757 && Truthy(_t4757) ? _t4757 : Arr(((V)(180D)), ((V)(120D)), ((V)(80D))))), (Truthy(c_4750) ? (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(c_4750, "a", ref _ic4752[2185])) * ToNum(GetC(c_4750, "d", ref _ic4752[2186]))) - (ToNum(GetC(c_4750, "b", ref _ic4752[2187])) * ToNum(GetC(c_4750, "c", ref _ic4752[2188])))))) / ToNum(rs_4503)))) is var _t4758 && Truthy(_t4758) ? _t4758 : ((V)(1D))) : ((V)(1D))));
return default;
}, 1, "", true));
return Lit(ref _sh[41], _ln[41], @out_4501, late_4489, tb_4506);
return default;
}, 1, "outlineEls", false);
outline_102 = Fn((V _self4759, int _argc4760, V I_4766, V _a4763, V _a4764, V _a4765, V[] _rest4761) => {
MC[] _mc4812 = _mc;
IC[] _ic4770 = _ic;
V L_4767 = default;
V lw_4768 = default;
V stk_4769 = default;
if (_self4759.IsNullish) _self4759 = GlobalV;
if (Truthy((GetC(I_4766, "generic", ref _ic4770[2189]) is var _t4771 && !Truthy(_t4771) ? _t4771 : (!(Truthy(GetC(I_4766, "ready", ref _ic4770[2190]))) ? V.True : V.False)))) {
return default;
}
if ((!(Truthy(GetC(I_4766, "olEls", ref _ic4770[2191]))) && !(Truthy((GetC(I_4766, "curL", ref _ic4770[2192]) is var _t4772 && !Truthy(_t4772) ? _t4772 : GetC(GetC(I_4766, "curL", ref _ic4770[2193]), "line", ref _ic4770[2194])))))) {
SetC(I_4766, "olDirty", ((V)(0D)), ref _ic4770[2195]);
return default;
}
if (!(Truthy(GetC(I_4766, "olEls", ref _ic4770[2196])))) {
V r_4773 = default;
r_4773 = Call(outlineEls_100, V.Undef, I_4766);
if (!(Truthy(r_4773))) {
return default;
}
SetC(I_4766, "olEls", GetC(r_4773, "out", ref _ic4770[2197]), ref _ic4770[2198]);
SetC(I_4766, "olLate", GetC(r_4773, "late", ref _ic4770[2199]), ref _ic4770[2200]);
SetC(I_4766, "olTubes", GetC(r_4773, "tubes", ref _ic4770[2201]), ref _ic4770[2202]);
SetC(I_4766, "olN", ((V)(0D)), ref _ic4770[2203]);
}
L_4767 = GetC(I_4766, "curL", ref _ic4770[2204]);
lw_4768 = ((L_4767 is var _t4774 && !Truthy(_t4774) ? _t4774 : GetC(L_4767, "line", ref _ic4770[2205])) is var _t4775 && Truthy(_t4775) ? _t4775 : ((V)(0D)));
SetC(I_4766, "olDirty", ((V)(0D)), ref _ic4770[2206]);
if (!(Truthy(GetC(I_4766, "generic", ref _ic4770[2207])))) {
Call(faceLines_98, V.Undef, I_4766, L_4767);
}
InvokeC(GetC(I_4766, "olEls", ref _ic4770[2253]), "forEach", ref _mc4812[446], Fn((V _arrowThis4783, int _argc4776, V o_4782, V _a4779, V _a4780, V _a4781, V[] _rest4777) => {
MC[] _mc4788 = _mc;
IC[] _ic4785 = _ic;
V e_4784 = default;
e_4784 = GetC(o_4782, "e", ref _ic4785[2208]);
if (Truthy(GetC(o_4782, "cl", ref _ic4785[2209]))) {
V g_4786 = default;
g_4786 = GetK((GetC(I_4766, "olCl", ref _ic4785[2210]) is var _t4787 && Truthy(_t4787) ? _t4787 : SetC(I_4766, "olCl", NewObj(0).V, ref _ic4785[2211])), GetC(o_4782, "cl", ref _ic4785[2212]));
if (!(Truthy(g_4786))) {
g_4786 = SetK(GetC(I_4766, "olCl", ref _ic4785[2214]), GetC(o_4782, "cl", ref _ic4785[2215]), InvokeC(GV("document", ref _ic4785[2213]), "createElementNS", ref _mc4788[417], SVGNS_101, ((V)("g"))));
InvokeC(g_4786, "setAttribute", ref _mc4788[418], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4786, "setAttribute", ref _mc4788[419], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4784, "before", ref _mc4788[420], g_4786);
}
if (!(Truthy(GetC(o_4782, "use", ref _ic4785[2216])))) {
if (!(Truthy(GetC(e_4784, "id", ref _ic4785[2217])))) {
SetC(e_4784, "id", ((V)(JsStrBuf.Begin().S("olc").V((GetC(I_4766, "u", ref _ic4785[2218]) is var _t4789 && Truthy(_t4789) ? _t4789 : ((V)("")))).S("_").V(InvokeC(InvokeC(InvokeC(GV("Math", ref _ic4785[2219]), "random", ref _mc4788[421]), "toString", ref _mc4788[422], ((V)(36D))), "slice", ref _mc4788[423], ((V)(2D)), ((V)(8D)))).End())), ref _ic4785[2220]);
}
SetC(o_4782, "use", InvokeC(GV("document", ref _ic4785[2221]), "createElementNS", ref _mc4788[424], SVGNS_101, ((V)("use"))), ref _ic4785[2222]);
InvokeC(GetC(o_4782, "use", ref _ic4785[2224]), "setAttribute", ref _mc4788[425], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(e_4784, "id", ref _ic4785[2223])).End())));
InvokeC(g_4786, "appendChild", ref _mc4788[426], GetC(o_4782, "use", ref _ic4785[2225]));
}
SetC(GetC(g_4786, "style", ref _ic4785[2226]), "display", ((V)((Truthy(lw_4768) ? "" : "none"))), ref _ic4785[2227]);
if (Truthy(lw_4768)) {
InvokeC(g_4786, "setAttribute", ref _mc4788[427], ((V)("stroke")), (GetC(L_4767, "lineC", ref _ic4785[2228]) is var _t4790 && Truthy(_t4790) ? _t4790 : Call(lineOf_92, V.Undef, GetC(o_4782, "col", ref _ic4785[2229]))));
InvokeC(g_4786, "setAttribute", ref _mc4788[428], ((V)("stroke-width")), ((V)(H423(((ToNum(lw_4768) * 2D) / ToNum(GetC(o_4782, "sc", ref _ic4785[2230])))))));
InvokeC(g_4786, "setAttribute", ref _mc4788[429], ((V)("stroke-linejoin")), ((V)("round")));
}
return default;
}
if (Truthy(GetC(o_4782, "ft", ref _ic4785[2231]))) {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4788[431], Fn((V _arrowThis4798, int _argc4791, V a_4797, V _a4794, V _a4795, V _a4796, V[] _rest4792) => {
MC[] _mc4799 = _mc;
return InvokeC(e_4784, "removeAttribute", ref _mc4799[430], a_4797);
}, 1, "", true));
if (!(Truthy(GetC(o_4782, "fo", ref _ic4785[2232])))) {
SetC(o_4782, "fo", InvokeC(GV("document", ref _ic4785[2233]), "createElementNS", ref _mc4788[432], SVGNS_101, ((V)("path"))), ref _ic4785[2234]);
InvokeC(GetC(o_4782, "fo", ref _ic4785[2235]), "setAttribute", ref _mc4788[433], ((V)("fill")), ((V)("none")));
InvokeC(GetC(o_4782, "fo", ref _ic4785[2236]), "setAttribute", ref _mc4788[434], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(GetC(o_4782, "fo", ref _ic4785[2237]), "setAttribute", ref _mc4788[435], ((V)("data-lt")), ((V)(1D)));
InvokeC(GetC(o_4782, "fo", ref _ic4785[2238]), "setAttribute", ref _mc4788[436], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4784, "before", ref _mc4788[437], GetC(o_4782, "fo", ref _ic4785[2239]));
}
SetC(GetC(GetC(o_4782, "fo", ref _ic4785[2240]), "style", ref _ic4785[2241]), "display", ((V)((Truthy(lw_4768) ? "" : "none"))), ref _ic4785[2242]);
SetC(o_4782, "fd", V.Null, ref _ic4785[2243]);
if (Truthy(lw_4768)) {
InvokeC(GetC(o_4782, "fo", ref _ic4785[2246]), "setAttribute", ref _mc4788[438], ((V)("stroke")), (GetC(L_4767, "lineC", ref _ic4785[2244]) is var _t4800 && Truthy(_t4800) ? _t4800 : Call(lineOf_92, V.Undef, GetC(o_4782, "col", ref _ic4785[2245]))));
InvokeC(GetC(o_4782, "fo", ref _ic4785[2248]), "setAttribute", ref _mc4788[439], ((V)("stroke-width")), ((V)(H423(((ToNum(lw_4768) * 2D) / ToNum(GetC(o_4782, "sc", ref _ic4785[2247])))))));
}
return default;
}
if (Truthy(lw_4768)) {
InvokeC(e_4784, "setAttribute", ref _mc4788[440], ((V)("stroke")), (GetC(L_4767, "lineC", ref _ic4785[2249]) is var _t4801 && Truthy(_t4801) ? _t4801 : Call(lineOf_92, V.Undef, GetC(o_4782, "col", ref _ic4785[2250]))));
InvokeC(e_4784, "setAttribute", ref _mc4788[441], ((V)("stroke-width")), ((V)(H423((((ToNum(lw_4768) * 2D) * ToNum((GetC(o_4782, "k", ref _ic4785[2251]) is var _t4802 && Truthy(_t4802) ? _t4802 : ((V)(1D))))) / ToNum(GetC(o_4782, "sc", ref _ic4785[2252])))))));
InvokeC(e_4784, "setAttribute", ref _mc4788[442], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4784, "setAttribute", ref _mc4788[443], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4788[445], Fn((V _arrowThis4810, int _argc4803, V a_4809, V _a4806, V _a4807, V _a4808, V[] _rest4804) => {
MC[] _mc4811 = _mc;
return InvokeC(e_4784, "removeAttribute", ref _mc4811[444], a_4809);
}, 1, "", true));
}
return default;
}, 1, "", true));
if (Truthy(((!(Truthy(GetC(I_4766, "generic", ref _ic4770[2254]))) ? V.True : V.False) is var _t4813 && !Truthy(_t4813) ? _t4813 : GetC(I_4766, "E", ref _ic4770[2255])))) {
InvokeC((GetC(GetC(I_4766, "E", ref _ic4770[2257]), "ears", ref _ic4770[2258]) is var _t4834 && Truthy(_t4834) ? _t4834 : Arr()), "forEach", ref _mc4812[452], Fn((V _arrowThis4821, int _argc4814, V x_4820, V _a4817, V _a4818, V _a4819, V[] _rest4815) => {
MC[] _mc4833 = _mc;
IC[] _ic4831 = _ic;
return InvokeC((GetC(x_4820, "mk", ref _ic4831[2256]) is var _t4832 && Truthy(_t4832) ? _t4832 : Arr()), "forEach", ref _mc4833[451], Fn((V _arrowThis4829, int _argc4822, V m_4828, V _a4825, V _a4826, V _a4827, V[] _rest4823) => {
MC[] _mc4830 = _mc;
if (Truthy(lw_4768)) {
InvokeC(m_4828, "setAttribute", ref _mc4830[447], ((V)("stroke")), ((V)("#000")));
InvokeC(m_4828, "setAttribute", ref _mc4830[448], ((V)("stroke-width")), ((V)(H423((ToNum(lw_4768) * 2D)))));
InvokeC(m_4828, "setAttribute", ref _mc4830[449], ((V)("stroke-linejoin")), ((V)("round")));
} else {
InvokeC(m_4828, "removeAttribute", ref _mc4830[450], ((V)("stroke")));
}
return default;
}, 1, "", true));
}, 1, "", true));
}
stk_4769 = (GetC(I_4766, "olStk", ref _ic4770[2259]) is var _t4835 && Truthy(_t4835) ? _t4835 : SetC(I_4766, "olStk", New(GV("Map", ref _ic4770[2260])), ref _ic4770[2261]));
InvokeC((GetC(I_4766, "olTubes", ref _ic4770[2279]) is var _t4849 && Truthy(_t4849) ? _t4849 : Arr()), "forEach", ref _mc4812[466], Fn((V _arrowThis4843, int _argc4836, V t_4842, V _a4839, V _a4840, V _a4841, V[] _rest4837) => {
MC[] _mc4847 = _mc;
IC[] _ic4846 = _ic;
V par_4844 = default;
V S_4845 = default;
if (!(Truthy(GetC(t_4842, "fl", ref _ic4846[2262])))) {
return default;
}
par_4844 = GetC(GetC(t_4842, "e", ref _ic4846[2263]), "parentNode", ref _ic4846[2264]);
if (!(Truthy(par_4844))) {
return default;
}
S_4845 = InvokeC(stk_4769, "get", ref _mc4847[453], par_4844);
if (!(Truthy(S_4845))) {
V g_4848 = default;
g_4848 = GetC(par_4844, "__olTube", ref _ic4846[2265]);
if ((!(Truthy(g_4848)) || !SEq(GetC(g_4848, "parentNode", ref _ic4846[2266]), par_4844))) {
g_4848 = SetC(par_4844, "__olTube", InvokeC(GV("document", ref _ic4846[2267]), "createElementNS", ref _mc4847[454], SVGNS_101, ((V)("g"))), ref _ic4846[2268]);
InvokeC(g_4848, "setAttribute", ref _mc4847[455], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4848, "setAttribute", ref _mc4847[456], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4848, "setAttribute", ref _mc4847[457], ((V)("fill")), ((V)("none")));
InvokeC(par_4844, "insertBefore", ref _mc4847[458], g_4848, GetC(par_4844, "firstChild", ref _ic4846[2269]));
}
S_4845 = Lit(ref _sh[42], _ln[42], par_4844, Arr(), InvokeC(GV("document", ref _ic4846[2270]), "createElementNS", ref _mc4847[459], SVGNS_101, ((V)("path"))));
InvokeC(GetC(S_4845, "p", ref _ic4846[2271]), "setAttribute", ref _mc4847[460], ((V)("stroke-linecap")), ((V)("round")));
InvokeC(GetC(S_4845, "p", ref _ic4846[2272]), "setAttribute", ref _mc4847[461], ((V)("stroke-linejoin")), ((V)("round")));
SetC(GetC(GetC(S_4845, "p", ref _ic4846[2273]), "style", ref _ic4846[2274]), "display", ((V)("none")), ref _ic4846[2275]);
InvokeC(g_4848, "appendChild", ref _mc4847[462], GetC(S_4845, "p", ref _ic4846[2276]));
InvokeC(stk_4769, "set", ref _mc4847[463], par_4844, S_4845);
}
if (LtN(InvokeC(GetC(S_4845, "ts", ref _ic4846[2277]), "indexOf", ref _mc4847[464], t_4842), 0D)) {
PushC(GetC(S_4845, "ts", ref _ic4846[2278]), ref _mc4847[465], t_4842);
}
return default;
}, 1, "", true));
InvokeC(stk_4769, "forEach", ref _mc4812[468], Fn((V _arrowThis4857, int _argc4850, V S_4856, V _a4853, V _a4854, V _a4855, V[] _rest4851) => {
MC[] _mc4861 = _mc;
IC[] _ic4858 = _ic;
InvokeC(GetC(S_4856, "p", ref _ic4858[2283]), "setAttribute", ref _mc4861[467], ((V)("stroke")), ((L_4767 is var _t4859 && !Truthy(_t4859) ? _t4859 : GetC(L_4767, "lineC", ref _ic4858[2280])) is var _t4860 && Truthy(_t4860) ? _t4860 : Call(lineOf_92, V.Undef, GetC(GetI(GetC(S_4856, "ts", ref _ic4858[2281]), 0), "col", ref _ic4858[2282]))));
SetC(S_4856, "d", SetC(S_4856, "w", SetC(S_4856, "o", SetC(S_4856, "tr", V.Undef, ref _ic4858[2284]), ref _ic4858[2285]), ref _ic4858[2286]), ref _ic4858[2287]);
if (!(Truthy(lw_4768))) {
SetC(GetC(GetC(S_4856, "p", ref _ic4858[2288]), "style", ref _ic4858[2289]), "display", ((V)("none")), ref _ic4858[2290]);
}
return default;
}, 1, "", true));
InvokeC((GetC(I_4766, "olTubes", ref _ic4770[2321]) is var _t4877 && Truthy(_t4877) ? _t4877 : Arr()), "forEach", ref _mc4812[479], Fn((V _arrowThis4869, int _argc4862, V t_4868, V _a4865, V _a4866, V _a4867, V[] _rest4863) => {
MC[] _mc4874 = _mc;
IC[] _ic4871 = _ic;
V par_4870 = default;
par_4870 = GetC(GetC(t_4868, "e", ref _ic4871[2291]), "parentNode", ref _ic4871[2292]);
if (Truthy(((!(Truthy(par_4870)) ? V.True : V.False) is var _t4872 && Truthy(_t4872) ? _t4872 : GetC(t_4868, "fl", ref _ic4871[2293])))) {
return default;
}
if (!(Truthy(GetC(t_4868, "p", ref _ic4871[2294])))) {
V g_4873 = default;
g_4873 = GetC(par_4870, "__olTube", ref _ic4871[2295]);
if ((!(Truthy(g_4873)) || !SEq(GetC(g_4873, "parentNode", ref _ic4871[2296]), par_4870))) {
g_4873 = SetC(par_4870, "__olTube", InvokeC(GV("document", ref _ic4871[2297]), "createElementNS", ref _mc4874[469], SVGNS_101, ((V)("g"))), ref _ic4871[2298]);
InvokeC(g_4873, "setAttribute", ref _mc4874[470], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4873, "setAttribute", ref _mc4874[471], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4873, "setAttribute", ref _mc4874[472], ((V)("fill")), ((V)("none")));
InvokeC(par_4870, "insertBefore", ref _mc4874[473], g_4873, GetC(par_4870, "firstChild", ref _ic4871[2299]));
}
SetC(t_4868, "p", InvokeC(GV("document", ref _ic4871[2300]), "createElementNS", ref _mc4874[474], SVGNS_101, ((V)("path"))), ref _ic4871[2301]);
InvokeC(GetC(t_4868, "p", ref _ic4871[2303]), "setAttribute", ref _mc4874[475], ((V)("stroke-linecap")), GetC(t_4868, "cap", ref _ic4871[2302]));
InvokeC(GetC(t_4868, "p", ref _ic4871[2305]), "setAttribute", ref _mc4874[476], ((V)("stroke-linejoin")), GetC(t_4868, "join", ref _ic4871[2304]));
SetC(GetC(GetC(t_4868, "p", ref _ic4871[2306]), "style", ref _ic4871[2307]), "display", ((V)("none")), ref _ic4871[2308]);
InvokeC(g_4873, "appendChild", ref _mc4874[477], GetC(t_4868, "p", ref _ic4871[2309]));
SetC(t_4868, "d", SetC(t_4868, "w", SetC(t_4868, "o", SetC(t_4868, "tr", V.Null, ref _ic4871[2310]), ref _ic4871[2311]), ref _ic4871[2312]), ref _ic4871[2313]);
}
InvokeC(GetC(t_4868, "p", ref _ic4871[2316]), "setAttribute", ref _mc4874[478], ((V)("stroke")), ((L_4767 is var _t4875 && !Truthy(_t4875) ? _t4875 : GetC(L_4767, "lineC", ref _ic4871[2314])) is var _t4876 && Truthy(_t4876) ? _t4876 : Call(lineOf_92, V.Undef, GetC(t_4868, "col", ref _ic4871[2315]))));
SetC(t_4868, "w", V.Null, ref _ic4871[2317]);
if (!(Truthy(lw_4768))) {
SetC(GetC(GetC(t_4868, "p", ref _ic4871[2318]), "style", ref _ic4871[2319]), "display", ((V)("none")), ref _ic4871[2320]);
}
return default;
}, 1, "", true));
return default;
}, 1, "outline", false);
outlineTick_103 = Fn((V _self4878, int _argc4879, V I_4885, V _a4882, V _a4883, V _a4884, V[] _rest4880) => {
MC[] _mc4913 = _mc;
IC[] _ic4888 = _ic;
V L_4886 = default;
V lw_4887 = default;
if (_self4878.IsNullish) _self4878 = GlobalV;
L_4886 = GetC(I_4885, "curL", ref _ic4888[2322]);
lw_4887 = ((L_4886 is var _t4889 && !Truthy(_t4889) ? _t4889 : GetC(L_4886, "line", ref _ic4888[2323])) is var _t4890 && Truthy(_t4890) ? _t4890 : ((V)(0D)));
if ((!(Truthy(lw_4887)) || !(Truthy(GetC(I_4885, "olEls", ref _ic4888[2324]))))) {
return default;
}
if (!(Truthy(GetC(I_4885, "generic", ref _ic4888[2325])))) {
V pb_4891 = default;
pb_4891 = GetC(GetC(I_4885, "pg", ref _ic4888[2326]), "body", ref _ic4888[2327]);
InvokeC(GetC(I_4885, "olEls", ref _ic4888[2369]), "forEach", ref _mc4913[494], Fn((V _arrowThis4899, int _argc4892, V o_4898, V _a4895, V _a4896, V _a4897, V[] _rest4893) => {
MC[] _mc4906 = _mc;
IC[] _ic4904 = _ic;
V e_4900 = default;
V pf_4901 = default;
V vis_4902 = default;
V d_4903 = default;
if (!(Truthy(GetC(o_4898, "fo", ref _ic4904[2328])))) {
return default;
}
e_4900 = GetC(o_4898, "e", ref _ic4904[2329]);
pf_4901 = GetK(GetC(I_4885, "pg", ref _ic4904[2330]), GetC(o_4898, "ft", ref _ic4904[2331]));
vis_4902 = ((GetC(e_4900, "isConnected", ref _ic4904[2332]) is var _t4905 && !Truthy(_t4905) ? _t4905 : (!SEqS(GetC(GetC(e_4900, "style", ref _ic4904[2333]), "display", ref _ic4904[2334]), "none") ? V.True : V.False)) is var _t4907 && !Truthy(_t4907) ? _t4907 : (!SEqS(InvokeC(e_4900, "getAttribute", ref _mc4906[480], ((V)("opacity"))), "0") ? V.True : V.False));
if (!(Truthy(vis_4902))) {
if (!SEqS(GetC(GetC(GetC(o_4898, "fo", ref _ic4904[2335]), "style", ref _ic4904[2336]), "display", ref _ic4904[2337]), "none")) {
SetC(GetC(GetC(o_4898, "fo", ref _ic4904[2338]), "style", ref _ic4904[2339]), "display", ((V)("none")), ref _ic4904[2340]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(o_4898, "fo", ref _ic4904[2341]), "style", ref _ic4904[2342]), "display", ref _ic4904[2343]), "none")) {
SetC(GetC(GetC(o_4898, "fo", ref _ic4904[2344]), "style", ref _ic4904[2345]), "display", ((V)("")), ref _ic4904[2346]);
}
if (Truthy(((pb_4891 is var _t4908 && !Truthy(_t4908) ? _t4908 : pf_4901) is var _t4909 && !Truthy(_t4909) ? _t4909 : ((V)(((double)(ToInt32(ToNum(InvokeC(pb_4891, "compareDocumentPosition", ref _mc4906[481], pf_4901))) & ToInt32(4D)))))))) {
V g_4910 = default;
V po_4911 = default;
g_4910 = GetC(I_4885, "olFootG", ref _ic4904[2347]);
if ((!(Truthy(g_4910)) || !SEq(GetC(g_4910, "parentNode", ref _ic4904[2348]), pb_4891))) {
g_4910 = SetC(I_4885, "olFootG", InvokeC(GV("document", ref _ic4904[2349]), "createElementNS", ref _mc4906[482], SVGNS_101, ((V)("g"))), ref _ic4904[2350]);
InvokeC(g_4910, "setAttribute", ref _mc4906[483], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4910, "setAttribute", ref _mc4906[484], ((V)("pointer-events")), ((V)("none")));
}
if (!SEq(GetC(pb_4891, "firstChild", ref _ic4904[2351]), g_4910)) {
InvokeC(pb_4891, "insertBefore", ref _mc4906[485], g_4910, GetC(pb_4891, "firstChild", ref _ic4904[2352]));
}
if (!SEq(GetC(GetC(o_4898, "fo", ref _ic4904[2353]), "parentNode", ref _ic4904[2354]), g_4910)) {
InvokeC(g_4910, "appendChild", ref _mc4906[486], GetC(o_4898, "fo", ref _ic4904[2355]));
}
po_4911 = InvokeC(pf_4901, "getAttribute", ref _mc4906[487], ((V)("opacity")));
if (!SEq(GetC(o_4898, "po", ref _ic4904[2356]), po_4911)) {
SetC(o_4898, "po", po_4911, ref _ic4904[2357]);
if (po_4911.IsNullish) {
InvokeC(GetC(o_4898, "fo", ref _ic4904[2358]), "removeAttribute", ref _mc4906[488], ((V)("opacity")));
} else {
InvokeC(GetC(o_4898, "fo", ref _ic4904[2359]), "setAttribute", ref _mc4906[489], ((V)("opacity")), po_4911);
}
}
} else {
if (!SEq(GetC(GetC(o_4898, "fo", ref _ic4904[2360]), "nextSibling", ref _ic4904[2361]), e_4900)) {
InvokeC(e_4900, "before", ref _mc4906[490], GetC(o_4898, "fo", ref _ic4904[2362]));
}
if (!GetC(o_4898, "po", ref _ic4904[2363]).IsNullish) {
SetC(o_4898, "po", V.Null, ref _ic4904[2364]);
InvokeC(GetC(o_4898, "fo", ref _ic4904[2365]), "removeAttribute", ref _mc4906[491], ((V)("opacity")));
}
}
d_4903 = (InvokeC(e_4900, "getAttribute", ref _mc4906[492], ((V)("d"))) is var _t4912 && Truthy(_t4912) ? _t4912 : ((V)("")));
if (!SEq(GetC(o_4898, "fd", ref _ic4904[2366]), d_4903)) {
SetC(o_4898, "fd", d_4903, ref _ic4904[2367]);
InvokeC(GetC(o_4898, "fo", ref _ic4904[2368]), "setAttribute", ref _mc4906[493], ((V)("d")), d_4903);
}
return default;
}, 1, "", true));
}
if (Truthy(GetC(I_4885, "olStk", ref _ic4888[2370]))) {
InvokeC(GetC(I_4885, "olStk", ref _ic4888[2413]), "forEach", ref _mc4913[507], Fn((V _arrowThis4921, int _argc4914, V S_4920, V _a4917, V _a4918, V _a4919, V[] _rest4915) => {
MC[] _mc4936 = _mc;
IC[] _ic4929 = _ic;
JsStrBuf d_4922 = null;
V w_4923 = default;
V o_4924 = default;
V tr_4925 = default;
double f_4926 = 0;
V g_4927 = default;
d_4922 = JsStrBuf.Local("");
w_4923 = ((V)(0D));
o_4924 = V.Null;
tr_4925 = V.Null;
f_4926 = 1D;
{
foreach (V _k4928 in new JsIter(GetC(S_4920, "ts", ref _ic4929[2371]))) {
V t_4930 = default;
t_4930 = _k4928;
V e_4931 = default;
V op_4932 = default;
V dd_4933 = default;
V swA_4934 = default;
V sw_4935 = default;
e_4931 = GetC(t_4930, "e", ref _ic4929[2372]);
if (((!(Truthy(GetC(e_4931, "isConnected", ref _ic4929[2373]))) || !SEq(GetC(e_4931, "parentNode", ref _ic4929[2374]), GetC(S_4920, "par", ref _ic4929[2375]))) || SEqS(GetC(GetC(e_4931, "style", ref _ic4929[2376]), "display", ref _ic4929[2377]), "none"))) {
continue;
}
op_4932 = InvokeC(e_4931, "getAttribute", ref _mc4936[495], ((V)("opacity")));
dd_4933 = (InvokeC(e_4931, "getAttribute", ref _mc4936[496], ((V)("data-old"))) is var _t4937 && Truthy(_t4937) ? _t4937 : InvokeC(e_4931, "getAttribute", ref _mc4936[497], ((V)("d"))));
if ((SEqS(op_4932, "0") || !(Truthy(dd_4933)))) {
continue;
}
d_4922.V(dd_4933).S(" ");
swA_4934 = InvokeC(e_4931, "getAttribute", ref _mc4936[498], ((V)("stroke-width")));
sw_4935 = Add((!swA_4934.IsNullish ? ((V)(ParseFloat(swA_4934))) : GetC(t_4930, "sw0", ref _ic4929[2378])), ((V)(((2D * ToNum(lw_4887)) / ToNum(GetC(t_4930, "sc", ref _ic4929[2379]))))));
if (Gt(sw_4935, w_4923)) {
w_4923 = sw_4935;
}
if (NumTruthy(f_4926)) {
f_4926 = 0D;
o_4924 = op_4932;
tr_4925 = InvokeC(e_4931, "getAttribute", ref _mc4936[499], ((V)("transform")));
}
}
}
if (!(((d_4922.Str).Length != 0))) {
if (!SEqS(GetC(GetC(GetC(S_4920, "p", ref _ic4929[2380]), "style", ref _ic4929[2381]), "display", ref _ic4929[2382]), "none")) {
SetC(GetC(GetC(S_4920, "p", ref _ic4929[2383]), "style", ref _ic4929[2384]), "display", ((V)("none")), ref _ic4929[2385]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(S_4920, "p", ref _ic4929[2386]), "style", ref _ic4929[2387]), "display", ref _ic4929[2388]), "none")) {
SetC(GetC(GetC(S_4920, "p", ref _ic4929[2389]), "style", ref _ic4929[2390]), "display", ((V)("")), ref _ic4929[2391]);
}
g_4927 = GetC(GetC(S_4920, "p", ref _ic4929[2392]), "parentNode", ref _ic4929[2393]);
if (Truthy((g_4927 is var _t4938 && !Truthy(_t4938) ? _t4938 : (!SEq(GetC(GetC(S_4920, "par", ref _ic4929[2394]), "firstChild", ref _ic4929[2395]), g_4927) ? V.True : V.False)))) {
InvokeC(GetC(S_4920, "par", ref _ic4929[2398]), "insertBefore", ref _mc4936[500], g_4927, GetC(GetC(S_4920, "par", ref _ic4929[2396]), "firstChild", ref _ic4929[2397]));
}
if (!SEqS(GetC(S_4920, "d", ref _ic4929[2399]), d_4922.Str)) {
SetC(S_4920, "d", ((V)(d_4922.Str)), ref _ic4929[2400]);
InvokeC(GetC(S_4920, "p", ref _ic4929[2401]), "setAttribute", ref _mc4936[501], ((V)("d")), ((V)(d_4922.Str)));
}
w_4923 = ((V)(H423(ToNum(w_4923))));
if (!SEq(GetC(S_4920, "w", ref _ic4929[2402]), w_4923)) {
SetC(S_4920, "w", w_4923, ref _ic4929[2403]);
InvokeC(GetC(S_4920, "p", ref _ic4929[2404]), "setAttribute", ref _mc4936[502], ((V)("stroke-width")), w_4923);
}
if (!SEq(GetC(S_4920, "o", ref _ic4929[2405]), o_4924)) {
SetC(S_4920, "o", o_4924, ref _ic4929[2406]);
if (o_4924.IsNullish) {
InvokeC(GetC(S_4920, "p", ref _ic4929[2407]), "removeAttribute", ref _mc4936[503], ((V)("opacity")));
} else {
InvokeC(GetC(S_4920, "p", ref _ic4929[2408]), "setAttribute", ref _mc4936[504], ((V)("opacity")), o_4924);
}
}
if (!SEq(GetC(S_4920, "tr", ref _ic4929[2409]), tr_4925)) {
SetC(S_4920, "tr", tr_4925, ref _ic4929[2410]);
if (tr_4925.IsNullish) {
InvokeC(GetC(S_4920, "p", ref _ic4929[2411]), "removeAttribute", ref _mc4936[505], ((V)("transform")));
} else {
InvokeC(GetC(S_4920, "p", ref _ic4929[2412]), "setAttribute", ref _mc4936[506], ((V)("transform")), tr_4925);
}
}
return default;
}, 1, "", true));
}
InvokeC((GetC(I_4885, "olTubes", ref _ic4888[2472]) is var _t4963 && Truthy(_t4963) ? _t4963 : Arr()), "forEach", ref _mc4913[528], Fn((V _arrowThis4946, int _argc4939, V t_4945, V _a4942, V _a4943, V _a4944, V[] _rest4940) => {
MC[] _mc4956 = _mc;
IC[] _ic4955 = _ic;
V e_4947 = default;
V swA_4948 = default;
V sw_4949 = default;
V op_4950 = default;
V par_4951 = default;
V d_4952 = default;
double w_4953 = 0;
V tr_4954 = default;
if (!(Truthy(GetC(t_4945, "p", ref _ic4955[2414])))) {
return default;
}
e_4947 = GetC(t_4945, "e", ref _ic4955[2415]);
swA_4948 = InvokeC(e_4947, "getAttribute", ref _mc4956[508], ((V)("stroke-width")));
sw_4949 = (!swA_4948.IsNullish ? ((V)(ParseFloat(swA_4948))) : GetC(t_4945, "sw0", ref _ic4955[2416]));
op_4950 = InvokeC(e_4947, "getAttribute", ref _mc4956[509], ((V)("opacity")));
if ((((SEqS(GetC(GetC(e_4947, "style", ref _ic4955[2417]), "display", ref _ic4955[2418]), "none") || SEqS(op_4950, "0")) || !(Truthy((GetC(t_4945, "fl", ref _ic4955[2419]) is var _t4957 && Truthy(_t4957) ? _t4957 : (GeN(sw_4949, 3D) ? V.True : V.False))))) || !(Truthy(GetC(e_4947, "isConnected", ref _ic4955[2420]))))) {
if (!SEqS(GetC(GetC(GetC(t_4945, "p", ref _ic4955[2421]), "style", ref _ic4955[2422]), "display", ref _ic4955[2423]), "none")) {
SetC(GetC(GetC(t_4945, "p", ref _ic4955[2424]), "style", ref _ic4955[2425]), "display", ((V)("none")), ref _ic4955[2426]);
}
return default;
}
par_4951 = GetC(e_4947, "parentNode", ref _ic4955[2427]);
if (Truthy((GetC(GetC(t_4945, "p", ref _ic4955[2428]), "parentNode", ref _ic4955[2429]) is var _t4958 && !Truthy(_t4958) ? _t4958 : (!SEq(GetC(GetC(GetC(t_4945, "p", ref _ic4955[2430]), "parentNode", ref _ic4955[2431]), "parentNode", ref _ic4955[2432]), par_4951) ? V.True : V.False)))) {
V g_4959 = default;
g_4959 = GetC(par_4951, "__olTube", ref _ic4955[2433]);
if ((!(Truthy(g_4959)) || !SEq(GetC(g_4959, "parentNode", ref _ic4955[2434]), par_4951))) {
g_4959 = SetC(par_4951, "__olTube", InvokeC(GV("document", ref _ic4955[2435]), "createElementNS", ref _mc4956[510], SVGNS_101, ((V)("g"))), ref _ic4955[2436]);
InvokeC(g_4959, "setAttribute", ref _mc4956[511], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4959, "setAttribute", ref _mc4956[512], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4959, "setAttribute", ref _mc4956[513], ((V)("fill")), ((V)("none")));
InvokeC(par_4951, "insertBefore", ref _mc4956[514], g_4959, GetC(par_4951, "firstChild", ref _ic4955[2437]));
}
InvokeC(g_4959, "appendChild", ref _mc4956[515], GetC(t_4945, "p", ref _ic4955[2438]));
} else {
if (Truthy(((!SEq(GetC(par_4951, "firstChild", ref _ic4955[2439]), GetC(GetC(t_4945, "p", ref _ic4955[2440]), "parentNode", ref _ic4955[2441])) ? V.True : V.False) is var _t4960 && !Truthy(_t4960) ? _t4960 : GetC(GetC(t_4945, "p", ref _ic4955[2442]), "parentNode", ref _ic4955[2443])))) {
InvokeC(par_4951, "insertBefore", ref _mc4956[516], GetC(GetC(t_4945, "p", ref _ic4955[2444]), "parentNode", ref _ic4955[2445]), GetC(par_4951, "firstChild", ref _ic4955[2446]));
}
}
if (SEqS(GetC(GetC(GetC(t_4945, "p", ref _ic4955[2447]), "style", ref _ic4955[2448]), "display", ref _ic4955[2449]), "none")) {
SetC(GetC(GetC(t_4945, "p", ref _ic4955[2450]), "style", ref _ic4955[2451]), "display", ((V)("")), ref _ic4955[2452]);
}
if (!SEq(GetC(t_4945, "op", ref _ic4955[2453]), op_4950)) {
SetC(t_4945, "op", op_4950, ref _ic4955[2454]);
if (op_4950.IsNullish) {
InvokeC(GetC(t_4945, "p", ref _ic4955[2455]), "removeAttribute", ref _mc4956[517], ((V)("opacity")));
} else {
InvokeC(GetC(t_4945, "p", ref _ic4955[2456]), "setAttribute", ref _mc4956[518], ((V)("opacity")), op_4950);
}
}
d_4952 = ((InvokeC(e_4947, "getAttribute", ref _mc4956[519], ((V)("data-old"))) is var _t4961 && Truthy(_t4961) ? _t4961 : InvokeC(e_4947, "getAttribute", ref _mc4956[520], ((V)("d")))) is var _t4962 && Truthy(_t4962) ? _t4962 : ((V)("")));
if (!SEq(GetC(t_4945, "d", ref _ic4955[2457]), d_4952)) {
SetC(t_4945, "d", d_4952, ref _ic4955[2458]);
InvokeC(GetC(t_4945, "p", ref _ic4955[2459]), "setAttribute", ref _mc4956[521], ((V)("d")), d_4952);
}
w_4953 = H423(ToNum(Add(sw_4949, ((V)(((2D * ToNum(lw_4887)) / ToNum(GetC(t_4945, "sc", ref _ic4955[2460]))))))));
if (!SEqN(GetC(t_4945, "w", ref _ic4955[2461]), w_4953)) {
SetC(t_4945, "w", ((V)(w_4953)), ref _ic4955[2462]);
InvokeC(GetC(t_4945, "p", ref _ic4955[2463]), "setAttribute", ref _mc4956[522], ((V)("stroke-width")), ((V)(w_4953)));
}
if (!SEq(GetC(t_4945, "o", ref _ic4955[2464]), op_4950)) {
SetC(t_4945, "o", op_4950, ref _ic4955[2465]);
if (op_4950.IsNullish) {
InvokeC(GetC(t_4945, "p", ref _ic4955[2466]), "removeAttribute", ref _mc4956[523], ((V)("opacity")));
} else {
InvokeC(GetC(t_4945, "p", ref _ic4955[2467]), "setAttribute", ref _mc4956[524], ((V)("opacity")), op_4950);
}
}
tr_4954 = InvokeC(e_4947, "getAttribute", ref _mc4956[525], ((V)("transform")));
if (!SEq(GetC(t_4945, "tr", ref _ic4955[2468]), tr_4954)) {
SetC(t_4945, "tr", tr_4954, ref _ic4955[2469]);
if (tr_4954.IsNullish) {
InvokeC(GetC(t_4945, "p", ref _ic4955[2470]), "removeAttribute", ref _mc4956[526], ((V)("transform")));
} else {
InvokeC(GetC(t_4945, "p", ref _ic4955[2471]), "setAttribute", ref _mc4956[527], ((V)("transform")), tr_4954);
}
}
return default;
}, 1, "", true));
if (Truthy(((GetC(I_4885, "olLate", ref _ic4888[2473]) is var _t4964 && !Truthy(_t4964) ? _t4964 : GetLen(GetC(I_4885, "olLate", ref _ic4888[2474]))) is var _t4965 && !Truthy(_t4965) ? _t4965 : (((IncM(I_4885, "olN", 1D, true) % 20D) == 0D) ? V.True : V.False)))) {
V root_4966 = default;
V seen_4967 = default;
root_4966 = (GetC(I_4885, "root", ref _ic4888[2475]) is var _t4968 && Truthy(_t4968) ? _t4968 : GetC(I_4885, "art", ref _ic4888[2476]));
seen_4967 = InvokeC(GetC(I_4885, "olLate", ref _ic4888[2483]), "some", ref _mc4913[529], Fn((V _arrowThis4976, int _argc4969, V e_4975, V _a4972, V _a4973, V _a4974, V[] _rest4970) => {
IC[] _ic4979 = _ic;
V a_4977 = default;
double op_4978 = 0;
if (!(Truthy(GetC(e_4975, "isConnected", ref _ic4979[2477])))) {
return (false ? V.True : V.False);
}
a_4977 = e_4975;
op_4978 = 1D;
while (Truthy(((a_4977 is var _t4980 && !Truthy(_t4980) ? _t4980 : (!SEq(a_4977, root_4966) ? V.True : V.False)) is var _t4981 && !Truthy(_t4981) ? _t4981 : (SEqN(GetC(a_4977, "nodeType", ref _ic4979[2478]), 1D) ? V.True : V.False)))) {
V s2_4982 = default;
s2_4982 = Call(GV("getComputedStyle", ref _ic4979[2479]), V.Undef, a_4977);
if (SEqS(GetC(s2_4982, "display", ref _ic4979[2480]), "none")) {
return (false ? V.True : V.False);
}
op_4978 = (op_4978 * ToNum(GetC(s2_4982, "opacity", ref _ic4979[2481])));
a_4977 = GetC(a_4977, "parentNode", ref _ic4979[2482]);
}
return ((op_4978 >= 0.6) ? V.True : V.False);
return default;
}, 1, "", true));
if (Truthy(seen_4967)) {
V r_4983 = default;
r_4983 = Call(outlineEls_100, V.Undef, I_4885);
if (Truthy(r_4983)) {
V have_4984 = default;
V tb_4985 = default;
have_4984 = New(GV("Set", ref _ic4888[2486]), InvokeC(GetC(I_4885, "olEls", ref _ic4888[2485]), "map", ref _mc4913[530], Fn((V _arrowThis4993, int _argc4986, V o_4992, V _a4989, V _a4990, V _a4991, V[] _rest4987) => {
IC[] _ic4994 = _ic;
return GetC(o_4992, "e", ref _ic4994[2484]);
}, 1, "", true)));
tb_4985 = New(GV("Set", ref _ic4888[2489]), InvokeC((GetC(I_4885, "olTubes", ref _ic4888[2488]) is var _t5004 && Truthy(_t5004) ? _t5004 : Arr()), "map", ref _mc4913[531], Fn((V _arrowThis5002, int _argc4995, V t_5001, V _a4998, V _a4999, V _a5000, V[] _rest4996) => {
IC[] _ic5003 = _ic;
return GetC(t_5001, "e", ref _ic5003[2487]);
}, 1, "", true)));
InvokeC(GetC(r_4983, "out", ref _ic4888[2492]), "forEach", ref _mc4913[534], Fn((V _arrowThis5012, int _argc5005, V o_5011, V _a5008, V _a5009, V _a5010, V[] _rest5006) => {
MC[] _mc5014 = _mc;
IC[] _ic5013 = _ic;
if (!(Truthy(InvokeC(have_4984, "has", ref _mc5014[532], GetC(o_5011, "e", ref _ic5013[2490]))))) {
PushC(GetC(I_4885, "olEls", ref _ic5013[2491]), ref _mc5014[533], o_5011);
}
return default;
}, 1, "", true));
InvokeC(GetC(r_4983, "tubes", ref _ic4888[2495]), "forEach", ref _mc4913[537], Fn((V _arrowThis5022, int _argc5015, V t_5021, V _a5018, V _a5019, V _a5020, V[] _rest5016) => {
MC[] _mc5024 = _mc;
IC[] _ic5023 = _ic;
if (!(Truthy(InvokeC(tb_4985, "has", ref _mc5024[535], GetC(t_5021, "e", ref _ic5023[2493]))))) {
PushC(GetC(I_4885, "olTubes", ref _ic5023[2494]), ref _mc5024[536], t_5021);
}
return default;
}, 1, "", true));
SetC(I_4885, "olLate", InvokeC(GetC(I_4885, "olLate", ref _ic4888[2497]), "filter", ref _mc4913[539], Fn((V _arrowThis5032, int _argc5025, V e_5031, V _a5028, V _a5029, V _a5030, V[] _rest5026) => {
MC[] _mc5034 = _mc;
IC[] _ic5033 = _ic;
return (GeN(InvokeC(GetC(r_4983, "late", ref _ic5033[2496]), "indexOf", ref _mc5034[538], e_5031), 0D) ? V.True : V.False);
}, 1, "", true)), ref _ic4888[2498]);
Call(outline_102, V.Undef, I_4885);
}
}
}
return default;
}, 1, "outlineTick", false);
setLight_104 = Fn((V _self5035, int _argc5036, V I_5042, V L_5043, V _a5040, V _a5041, V[] _rest5037) => {
MC[] _mc5061 = _mc;
IC[] _ic5059 = _ic;
V svg_5044 = default;
V u_5045 = default;
V NS_5046 = default;
V df_5047 = default;
V mkL_5048 = default;
V T_5049 = default;
V tintOn_5050 = default;
V st_5051 = default;
V ac_5052 = default;
V rc_5053 = default;
V sh_5054 = default;
V mix_5055 = default;
V d_5056 = default;
V n_5057 = default;
V oc_5058 = default;
if (_self5035.IsNullish) _self5035 = GlobalV;
svg_5044 = (GetC(I_5042, "root", ref _ic5059[2499]) is var _t5060 && !Truthy(_t5060) ? _t5060 : GetC(GetC(I_5042, "root", ref _ic5059[2500]), "ownerSVGElement", ref _ic5059[2501]));
if (!(Truthy(svg_5044))) {
return default;
}
u_5045 = GetC(I_5042, "u", ref _ic5059[2502]);
NS_5046 = ((V)("http://www.w3.org/2000/svg"));
df_5047 = InvokeC(svg_5044, "querySelector", ref _mc5061[540], ((V)("defs")));
mkL_5048 = Fn((V _arrowThis5071, int _argc5062, V tag_5068, V at_5069, V par_5070, V _a5067, V[] _rest5063) => {
MC[] _mc5074 = _mc;
IC[] _ic5073 = _ic;
V e_5072 = default;
e_5072 = InvokeC(GV("document", ref _ic5073[2503]), "createElementNS", ref _mc5074[541], NS_5046, tag_5068);
InvokeC(Object_keys(at_5069), "forEach", ref _mc5074[543], Fn((V _arrowThis5082, int _argc5075, V k_5081, V _a5078, V _a5079, V _a5080, V[] _rest5076) => {
MC[] _mc5083 = _mc;
return InvokeC(e_5072, "setAttribute", ref _mc5083[542], k_5081, GetK(at_5069, k_5081));
}, 1, "", true));
if (Truthy(par_5070)) {
InvokeC(par_5070, "appendChild", ref _mc5074[544], e_5072);
}
return e_5072;
return default;
}, 3, "", true);
if (!(Truthy(GetC(I_5042, "lt", ref _ic5059[2504])))) {
V R_5084 = default;
V gm_5085 = default;
V tint_5086 = default;
V cast_5087 = default;
V part_5088 = default;
V E0_5089 = default;
V tailOL_5090 = default;
V wg0_5091 = default;
V whOL_5092 = default;
V WHISK_5093 = default;
if (!(Truthy(L_5043))) {
return default;
}
InvokeC(Object_keys(GetC(I_5042, "pg", ref _ic5059[2507])), "forEach", ref _mc5061[545], Fn((V _arrowThis5101, int _argc5094, V k_5100, V _a5097, V _a5098, V _a5099, V[] _rest5095) => {
IC[] _ic5102 = _ic;
SetC(GetK(GetC(I_5042, "pg", ref _ic5102[2505]), k_5100), "id", ((V)(JsStrBuf.Begin().S("pg").V(k_5100).V(u_5045).End())), ref _ic5102[2506]);
return default;
}, 1, "", true));
InvokeC(df_5047, "insertAdjacentHTML", ref _mc5061[548], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"lm").V(u_5045).S("\" maskUnits=\"userSpaceOnUse\" x=\"-12\" y=\"-25\" width=\"124\" height=\"128\" style=\"mask-type:alpha\">").V(InvokeC(InvokeC(Object_keys(GetC(I_5042, "pg", ref _ic5059[2508])), "map", ref _mc5061[546], Fn((V _arrowThis5110, int _argc5103, V k_5109, V _a5106, V _a5107, V _a5108, V[] _rest5104) => {
return ((V)(JsStrBuf.Begin().S("<use href=\"#pg").V(k_5109).V(u_5045).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5061[547], ((V)("")))).S("</mask>").S("<linearGradient id=\"la").V(u_5045).S("\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" x2=\"0\"><stop offset=\"0\"/><stop offset=\"1\"/></linearGradient>").S("<radialGradient id=\"lhg").V(u_5045).S("\" r=\"0.42\"><stop offset=\"0\"/><stop offset=\"1\"/></radialGradient>").S("<radialGradient id=\"lc").V(u_5045).S("\"><stop offset=\"0\" stop-opacity=\"1\"/><stop offset=\"0.45\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-opacity=\"0\"/></radialGradient>").End())));
R_5084 = Lit(ref _sh[43], _ln[43], ((V)((-12D))), ((V)((-25D))), ((V)(124D)), ((V)(128D)));
gm_5085 = Call(mkL_5048, V.Undef, ((V)("g")), Lit(ref _sh[44], _ln[44], ((V)(JsStrBuf.Begin().S("url(#lm").V(u_5045).S(")").End())), ((V)(1D))));
SetC(GetC(gm_5085, "style", ref _ic5059[2509]), "mixBlendMode", ((V)("multiply")), ref _ic5059[2510]);
tint_5086 = Call(mkL_5048, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[45], _ln[45], ((V)("#ffffff"))), R_5084), gm_5085);
Call(mkL_5048, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[46], _ln[46], ((V)(JsStrBuf.Begin().S("url(#la").V(u_5045).S(")").End()))), R_5084), gm_5085);
cast_5087 = Call(mkL_5048, V.Undef, ((V)("ellipse")), Lit(ref _sh[47], _ln[47], ((V)(JsStrBuf.Begin().S("url(#lc").V(u_5045).S(")").End())), ((V)(1D))));
InvokeC(GetC(GetC(I_5042, "shadow", ref _ic5059[2512]), "parentNode", ref _ic5059[2513]), "insertBefore", ref _mc5061[549], cast_5087, GetC(I_5042, "shadow", ref _ic5059[2511]));
part_5088 = NewObj(0).V;
InvokeC(LPARTS_82, "forEach", ref _mc5061[561], Fn((V _arrowThis5124, int _argc5111, V _a5113, V _a5114, V _a5115, V _a5116, V[] _rest5112) => {
MC[] _mc5131 = _mc;
IC[] _ic5130 = _ic;
V src_5125 = default;
V g_5126 = default;
V tube_5127 = default;
V P_5128 = default;
V mA_5129 = default;
V k_5119 = default;
V size_5121 = default;
V mode_5123 = default;
{ V _t5117 = ListOf(_a5113);
{ V _t5118 = GetIdx(_t5117, 0D);
k_5119 = _t5118; }
{ V _t5120 = GetIdx(_t5117, 1D);
size_5121 = _t5120; }
{ V _t5122 = GetIdx(_t5117, 2D);
mode_5123 = _t5122; }
}
src_5125 = Call(lightSrc_95, V.Undef, I_5042, k_5119);
if ((!(Truthy(src_5125)) || !(Truthy(GetK(GetC(I_5042, "pg", ref _ic5130[2514]), k_5119))))) {
return default;
}
g_5126 = Call(mkL_5048, V.Undef, ((V)("g")), Lit(ref _sh[48], _ln[48], ((V)("none")), ((V)(1D))));
tube_5127 = (SEqS(mode_5123, "tube") ? V.True : V.False);
if (Truthy(tube_5127)) {
InvokeC(df_5047, "insertAdjacentHTML", ref _mc5131[550], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"ltc").V(k_5119).V(u_5045).S("\" clipPathUnits=\"userSpaceOnUse\"><path clip-rule=\"evenodd\"/></clipPath>").End())));
} else {
InvokeC(df_5047, "insertAdjacentHTML", ref _mc5131[551], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"lsg").V(k_5119).V(u_5045).S("\" r=\"0.78\"><stop offset=\"0.42\"/><stop offset=\"0.72\"/><stop offset=\"0.9\"/><stop offset=\"1\"/></radialGradient>").End())));
}
P_5128 = Lit(ref _sh[52], _ln[52], k_5119, size_5121, src_5125, g_5126, tube_5127, Arr(), Call(rgbOf_89, V.Undef, src_5125), (Truthy(tube_5127) ? V.Null : InvokeC(df_5047, "querySelector", ref _mc5131[552], ((V)(JsStrBuf.Begin().S("#lsg").V(k_5119).V(u_5045).End())))), Call(mkL_5048, V.Undef, ((V)("path")), (Truthy(tube_5127) ? Lit(ref _sh[49], _ln[49], ((V)(JsStrBuf.Begin().S("url(#ltc").V(k_5119).V(u_5045).S(")").End()))) : Lit(ref _sh[50], _ln[50], ((V)(JsStrBuf.Begin().S("url(#lsg").V(k_5119).V(u_5045).S(")").End())))), g_5126), (Truthy(tube_5127) ? V.Null : Call(mkL_5048, V.Undef, ((V)("path")), Lit(ref _sh[51], _ln[51], ((V)(JsStrBuf.Begin().S("url(#lhg").V(u_5045).S(")").End()))), g_5126)), (Truthy(tube_5127) ? InvokeC(df_5047, "querySelector", ref _mc5131[553], ((V)(JsStrBuf.Begin().S("#ltc").V(k_5119).V(u_5045).S(" path").End()))) : V.Null));
InvokeC((GetK(LOCC_83, k_5119) is var _t5148 && Truthy(_t5148) ? _t5148 : Arr()), "forEach", ref _mc5131[557], Fn((V _arrowThis5143, int _argc5132, V _a5134, V _a5135, V _a5136, V _a5137, V[] _rest5133) => {
MC[] _mc5146 = _mc;
IC[] _ic5147 = _ic;
V os_5144 = default;
V id_5145 = default;
V o_5140 = default;
V w_5142 = default;
{ V _t5138 = ListOf(_a5134);
{ V _t5139 = GetIdx(_t5138, 0D);
o_5140 = _t5139; }
{ V _t5141 = GetIdx(_t5138, 1D);
w_5142 = _t5141; }
}
os_5144 = Call(lightSrc_95, V.Undef, I_5042, o_5140);
if (!(Truthy(os_5144))) {
return default;
}
id_5145 = ((V)(JsStrBuf.Begin().S("lo").V(k_5119).V(o_5140).V(u_5045).End()));
InvokeC(df_5047, "insertAdjacentHTML", ref _mc5146[554], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"").V(id_5145).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
PushC(GetC(P_5128, "occ", ref _ic5147[2515]), ref _mc5146[556], Lit(ref _sh[54], _ln[54], o_5140, w_5142, os_5144, InvokeC(df_5047, "querySelector", ref _mc5146[555], ((V)(JsStrBuf.Begin().S("#").V(id_5145).S(" path").End()))), Call(mkL_5048, V.Undef, ((V)("path")), Lit(ref _sh[53], _ln[53], ((V)(JsStrBuf.Begin().S("url(#").V(id_5145).S(")").End()))), g_5126)));
return default;
}, 1, "", true));
mA_5129 = InvokeC(GetK(GetC(I_5042, "pg", ref _ic5130[2516]), k_5119), "getAttribute", ref _mc5131[558], ((V)("mask")));
if (Truthy(mA_5129)) {
InvokeC(g_5126, "setAttribute", ref _mc5131[559], ((V)("mask")), mA_5129);
}
SetK(part_5088, k_5119, P_5128);
InvokeC(GetK(GetC(I_5042, "pg", ref _ic5130[2517]), k_5119), "after", ref _mc5131[560], g_5126);
return default;
}, 1, "", true));
E0_5089 = (GetC(I_5042, "E", ref _ic5059[2518]) is var _t5149 && Truthy(_t5149) ? _t5149 : NewObj(0).V);
tailOL_5090 = V.Null;
if (Truthy(((GetC(E0_5089, "tail", ref _ic5059[2519]) is var _t5150 && !Truthy(_t5150) ? _t5150 : (!(Truthy(GetC(E0_5089, "tailF", ref _ic5059[2520]))) ? V.True : V.False)) is var _t5151 && !Truthy(_t5151) ? _t5151 : (!(Truthy(GetC(part_5088, "tail", ref _ic5059[2521]))) ? V.True : V.False)))) {
V g_5152 = default;
V mp_5153 = default;
V tc_5154 = default;
InvokeC(df_5047, "insertAdjacentHTML", ref _mc5061[562], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"ltm").V(u_5045).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"none\" stroke=\"#fff\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path fill=\"none\" stroke=\"#000\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></mask>").End())));
g_5152 = Call(mkL_5048, V.Undef, ((V)("g")), Lit(ref _sh[55], _ln[55], ((V)("none")), ((V)(1D))));
mp_5153 = InvokeC(df_5047, "querySelectorAll", ref _mc5061[563], ((V)(JsStrBuf.Begin().S("#ltm").V(u_5045).S(" path").End())));
tc_5154 = Arr(((V)(200D)), ((V)(140D)), ((V)(100D)));
try {
tc_5154 = (Call(rgbP_88, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic5059[2524]), V.Undef, GetC(E0_5089, "tail", ref _ic5059[2523])), "stroke", ref _ic5059[2525])) is var _t5155 && Truthy(_t5155) ? _t5155 : tc_5154);
} catch (System.Exception _ex5156) {
V x_5157 = default;
x_5157 = Caught(_ex5156);

}
SetC(part_5088, "tail", Lit(ref _sh[57], _ln[57], ((V)("tail")), ((V)(16D)), GetC(E0_5089, "tail", ref _ic5059[2526]), g_5152, Arr(), (true ? V.True : V.False), tc_5154, Call(mkL_5048, V.Undef, ((V)("path")), Lit(ref _sh[56], _ln[56], ((V)("none")), ((V)("round")), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#ltm").V(u_5045).S(")").End()))), g_5152), GetI(mp_5153, 0), GetI(mp_5153, 1)), ref _ic5059[2527]);
InvokeC(GetC(GetC(I_5042, "pg", ref _ic5059[2528]), "tail", ref _ic5059[2529]), "after", ref _mc5061[564], g_5152);
}
wg0_5091 = ((GetC(E0_5089, "wh", ref _ic5059[2530]) is var _t5158 && !Truthy(_t5158) ? _t5158 : GetI(GetC(E0_5089, "wh", ref _ic5059[2531]), 0)) is var _t5159 && !Truthy(_t5159) ? _t5159 : GetC(GetI(GetC(E0_5089, "wh", ref _ic5059[2532]), 0), "parentNode", ref _ic5059[2533]));
whOL_5092 = V.Null;
WHISK_5093 = (false ? V.True : V.False);
if (Truthy(((WHISK_5093 is var _t5160 && !Truthy(_t5160) ? _t5160 : wg0_5091) is var _t5162 && !Truthy(_t5162) ? _t5162 : (!SEqS((InvokeC(wg0_5091, "getAttribute", ref _mc5061[565], ((V)("stroke"))) is var _t5161 && Truthy(_t5161) ? _t5161 : ((V)("none"))), "none") ? V.True : V.False)))) {
V g_5163 = default;
g_5163 = Call(mkL_5048, V.Undef, ((V)("g")), Lit(ref _sh[58], _ln[58], ((V)("none")), ((V)("round")), ((V)("round")), ((V)("none")), ((V)(1D))));
InvokeC(wg0_5091, "before", ref _mc5061[566], g_5163);
whOL_5092 = Lit(ref _sh[59], _ln[59], g_5163, wg0_5091, InvokeC(wg0_5091, "getAttribute", ref _mc5061[567], ((V)("stroke"))), (((V)(ToNum(InvokeC(wg0_5091, "getAttribute", ref _mc5061[568], ((V)("stroke-width")))))) is var _t5164 && Truthy(_t5164) ? _t5164 : ((V)(0.9))), InvokeC(GetC(E0_5089, "wh", ref _ic5059[2534]), "map", ref _mc5061[569], Fn((V _arrowThis5171, int _argc5165, V _a5167, V _a5168, V _a5169, V _a5170, V[] _rest5166) => {
return Call(mkL_5048, V.Undef, ((V)("path")), NewObj(0).V, g_5163);
}, 0, "", true)));
}
InvokeC(GetC(I_5042, "root", ref _ic5059[2535]), "appendChild", ref _mc5061[570], gm_5085);
SetC(I_5042, "lt", Lit(ref _sh[60], _ln[60], gm_5085, tint_5086, cast_5087, part_5088, tailOL_5090, whOL_5092, InvokeC(df_5047, "querySelector", ref _mc5061[571], ((V)(JsStrBuf.Begin().S("#la").V(u_5045).End()))), InvokeC(df_5047, "querySelector", ref _mc5061[572], ((V)(JsStrBuf.Begin().S("#lhg").V(u_5045).End())))), ref _ic5059[2536]);
}
T_5049 = GetC(I_5042, "lt", ref _ic5059[2537]);
SetC(T_5049, "L", (L_5043 is var _t5172 && Truthy(_t5172) ? _t5172 : V.Null), ref _ic5059[2538]);
InvokeC(InvokeC(Arr(GetC(T_5049, "cast", ref _ic5059[2543])), "concat", ref _mc5061[574], InvokeC(Object_values(GetC(T_5049, "part", ref _ic5059[2542])), "map", ref _mc5061[573], Fn((V _arrowThis5189, int _argc5182, V P_5188, V _a5185, V _a5186, V _a5187, V[] _rest5183) => {
IC[] _ic5190 = _ic;
return GetC(P_5188, "g", ref _ic5190[2541]);
}, 1, "", true))), "forEach", ref _mc5061[575], Fn((V _arrowThis5180, int _argc5173, V e_5179, V _a5176, V _a5177, V _a5178, V[] _rest5174) => {
IC[] _ic5181 = _ic;
SetC(GetC(e_5179, "style", ref _ic5181[2539]), "display", ((V)((Truthy(L_5043) ? "" : "none"))), ref _ic5181[2540]);
return default;
}, 1, "", true));
InvokeC(GetC(I_5042, "shadow", ref _ic5059[2546]), "setAttribute", ref _mc5061[576], ((V)("fill")), (Truthy((L_5043 is var _t5191 && !Truthy(_t5191) ? _t5191 : GetC(L_5043, "castC", ref _ic5059[2545]))) ? GetC(L_5043, "castC", ref _ic5059[2544]) : ((V)("#6a1b9a"))));
if (!(Truthy(L_5043))) {
SetC(GetC(GetC(T_5049, "gm", ref _ic5059[2547]), "style", ref _ic5059[2548]), "display", ((V)("none")), ref _ic5059[2549]);
if (Truthy(GetC(T_5049, "tailOL", ref _ic5059[2550]))) {
SetC(GetC(GetC(T_5049, "tailOL", ref _ic5059[2551]), "style", ref _ic5059[2552]), "display", ((V)("none")), ref _ic5059[2553]);
}
if (Truthy(GetC(T_5049, "whOL", ref _ic5059[2554]))) {
SetC(GetC(GetC(GetC(T_5049, "whOL", ref _ic5059[2555]), "g", ref _ic5059[2556]), "style", ref _ic5059[2557]), "display", ((V)("none")), ref _ic5059[2558]);
InvokeC(GetC(GetC(T_5049, "whOL", ref _ic5059[2561]), "wg", ref _ic5059[2562]), "setAttribute", ref _mc5061[577], ((V)("stroke")), GetC(GetC(T_5049, "whOL", ref _ic5059[2559]), "c0", ref _ic5059[2560]));
}
return default;
}
tintOn_5050 = ((!(!(Truthy((GetC(L_5043, "tint", ref _ic5059[2563]) is var _t5192 && !Truthy(_t5192) ? _t5192 : (!(Truthy(InvokeC(NewRegExp(RX6, "^#f{6}$", "i"), "test", ref _mc5061[578], GetC(L_5043, "tint", ref _ic5059[2564])))) ? V.True : V.False))))) || GtN((GetC(L_5043, "ao", ref _ic5059[2565]) is var _t5193 && Truthy(_t5193) ? _t5193 : ((V)(0D))), 0D)) ? V.True : V.False);
SetC(GetC(GetC(T_5049, "gm", ref _ic5059[2566]), "style", ref _ic5059[2567]), "display", ((V)((Truthy(tintOn_5050) ? "" : "none"))), ref _ic5059[2568]);
st_5051 = Fn((V _arrowThis5202, int _argc5194, V g_5200, V cols_5201, V _a5198, V _a5199, V[] _rest5195) => {
MC[] _mc5214 = _mc;
IC[] _ic5213 = _ic;
return InvokeC(new ArrBuilder().Spread(GetC(g_5200, "children", ref _ic5213[2569])).V, "forEach", ref _mc5214[581], Fn((V _arrowThis5211, int _argc5203, V s_5209, V i_5210, V _a5207, V _a5208, V[] _rest5204) => {
MC[] _mc5212 = _mc;
InvokeC(s_5209, "setAttribute", ref _mc5212[579], ((V)("stop-color")), GetI(GetK(cols_5201, i_5210), 0));
InvokeC(s_5209, "setAttribute", ref _mc5212[580], ((V)("stop-opacity")), GetI(GetK(cols_5201, i_5210), 1));
return default;
}, 2, "", true));
}, 2, "", true);
ac_5052 = ((GetC(L_5043, "aoC", ref _ic5059[2570]) is var _t5215 && Truthy(_t5215) ? _t5215 : GetC(L_5043, "shC", ref _ic5059[2571])) is var _t5216 && Truthy(_t5216) ? _t5216 : ((V)("#5a2a48")));
rc_5053 = (GetC(L_5043, "rimC", ref _ic5059[2572]) is var _t5217 && Truthy(_t5217) ? _t5217 : ((V)("#fff3d2")));
sh_5054 = (GetC(L_5043, "sh", ref _ic5059[2574]).IsNullish ? ((V)(0.4)) : GetC(L_5043, "sh", ref _ic5059[2573]));
mix_5055 = (GetC(L_5043, "shMix", ref _ic5059[2576]).IsNullish ? ((V)(1D)) : GetC(L_5043, "shMix", ref _ic5059[2575]));
Call(st_5051, V.Undef, GetC(T_5049, "ga", ref _ic5059[2577]), Arr(Arr(ac_5052, ((V)(0D))), Arr(ac_5052, (GetC(L_5043, "ao", ref _ic5059[2578]) is var _t5218 && Truthy(_t5218) ? _t5218 : ((V)(0D))))));
InvokeC(GetC(T_5049, "tint", ref _ic5059[2580]), "setAttribute", ref _mc5061[582], ((V)("fill")), (GetC(L_5043, "tint", ref _ic5059[2579]) is var _t5219 && Truthy(_t5219) ? _t5219 : ((V)("#ffffff"))));
Call(st_5051, V.Undef, GetC(T_5049, "ghi", ref _ic5059[2581]), Arr(Arr(rc_5053, (GetC(L_5043, "rim", ref _ic5059[2582]) is var _t5220 && Truthy(_t5220) ? _t5220 : ((V)(0D)))), Arr(rc_5053, ((V)(0D)))));
InvokeC(new ArrBuilder().Spread(GetC(InvokeC(GetC(GetC(T_5049, "cast", ref _ic5059[2584]), "ownerSVGElement", ref _ic5059[2585]), "querySelector", ref _mc5061[584], ((V)(JsStrBuf.Begin().S("#lc").V(u_5045).End()))), "children", ref _ic5059[2586])).V, "forEach", ref _mc5061[585], Fn((V _arrowThis5228, int _argc5221, V s_5227, V _a5224, V _a5225, V _a5226, V[] _rest5222) => {
MC[] _mc5231 = _mc;
IC[] _ic5229 = _ic;
return InvokeC(s_5227, "setAttribute", ref _mc5231[583], ((V)("stop-color")), (GetC(L_5043, "castC", ref _ic5229[2583]) is var _t5230 && Truthy(_t5230) ? _t5230 : ((V)("#2a1a30"))));
}, 1, "", true));
d_5056 = (GetC(L_5043, "dir", ref _ic5059[2587]) is var _t5232 && Truthy(_t5232) ? _t5232 : Arr(((V)(0.7)), ((V)(0.6))));
n_5057 = (((V)(Hypot(ToNum(GetI(d_5056, 0)), ToNum(GetI(d_5056, 1))))) is var _t5233 && Truthy(_t5233) ? _t5233 : ((V)(1D)));
SetC(T_5049, "dx", ((V)((ToNum(GetI(d_5056, 0)) / ToNum(n_5057)))), ref _ic5059[2588]);
SetC(T_5049, "dy", ((V)((ToNum(GetI(d_5056, 1)) / ToNum(n_5057)))), ref _ic5059[2589]);
InvokeC(GetC(T_5049, "ghi", ref _ic5059[2591]), "setAttribute", ref _mc5061[586], ((V)("cx")), ((V)(H423((0.5 - (0.24 * ToNum(GetC(T_5049, "dx", ref _ic5059[2590]))))))));
InvokeC(GetC(T_5049, "ghi", ref _ic5059[2593]), "setAttribute", ref _mc5061[587], ((V)("cy")), ((V)(H423((0.42 - (0.24 * ToNum(GetC(T_5049, "dy", ref _ic5059[2592]))))))));
InvokeC(Object_values(GetC(T_5049, "part", ref _ic5059[2612])), "forEach", ref _mc5061[594], Fn((V _arrowThis5241, int _argc5234, V P_5240, V _a5237, V _a5238, V _a5239, V[] _rest5235) => {
MC[] _mc5244 = _mc;
IC[] _ic5243 = _ic;
V sc_5242 = default;
SetC(P_5240, "sc", (Truthy(GetC(L_5043, "shC", ref _ic5243[2597])) ? Call(mixHex_94, V.Undef, Call(shadeOf_93, V.Undef, GetC(P_5240, "col", ref _ic5243[2594])), GetC(L_5043, "shC", ref _ic5243[2595]), mix_5055) : Call(shadeOf_93, V.Undef, GetC(P_5240, "col", ref _ic5243[2596]))), ref _ic5243[2598]);
sc_5242 = GetC(P_5240, "sc", ref _ic5243[2599]);
if (Truthy(GetC(P_5240, "gs", ref _ic5243[2600]))) {
Call(st_5051, V.Undef, GetC(P_5240, "gs", ref _ic5243[2601]), Arr(Arr(sc_5242, ((V)(0D))), Arr(sc_5242, ((V)((ToNum(sh_5054) * 0.42)))), Arr(sc_5242, ((V)((ToNum(sh_5054) * 0.85)))), Arr(sc_5242, sh_5054)));
InvokeC(GetC(P_5240, "gs", ref _ic5243[2603]), "setAttribute", ref _mc5244[588], ((V)("cx")), ((V)(H423((0.5 - (0.2 * ToNum(GetC(T_5049, "dx", ref _ic5243[2602]))))))));
InvokeC(GetC(P_5240, "gs", ref _ic5243[2605]), "setAttribute", ref _mc5244[589], ((V)("cy")), ((V)(H423((0.5 - (0.2 * ToNum(GetC(T_5049, "dy", ref _ic5243[2604]))))))));
}
if (Truthy(GetC(P_5240, "tube", ref _ic5243[2606]))) {
InvokeC(GetC(P_5240, "sh", ref _ic5243[2607]), "setAttribute", ref _mc5244[590], ((V)("fill")), sc_5242);
InvokeC(GetC(P_5240, "sh", ref _ic5243[2608]), "setAttribute", ref _mc5244[591], ((V)("opacity")), ((V)(H423((ToNum(sh_5054) * 0.8)))));
}
if (Truthy(GetC(P_5240, "st", ref _ic5243[2609]))) {
InvokeC(GetC(P_5240, "sh", ref _ic5243[2610]), "setAttribute", ref _mc5244[592], ((V)("stroke")), sc_5242);
InvokeC(GetC(P_5240, "sh", ref _ic5243[2611]), "setAttribute", ref _mc5244[593], ((V)("opacity")), ((V)(H423((ToNum(sh_5054) * 0.8)))));
}
return default;
}, 1, "", true));
oc_5058 = (GetC(L_5043, "occ", ref _ic5059[2614]).IsNullish ? sh_5054 : GetC(L_5043, "occ", ref _ic5059[2613]));
InvokeC(Object_values(GetC(T_5049, "part", ref _ic5059[2620])), "forEach", ref _mc5061[598], Fn((V _arrowThis5252, int _argc5245, V P_5251, V _a5248, V _a5249, V _a5250, V[] _rest5246) => {
MC[] _mc5264 = _mc;
IC[] _ic5263 = _ic;
return InvokeC(GetC(P_5251, "occ", ref _ic5263[2619]), "forEach", ref _mc5264[597], Fn((V _arrowThis5260, int _argc5253, V O_5259, V _a5256, V _a5257, V _a5258, V[] _rest5254) => {
MC[] _mc5262 = _mc;
IC[] _ic5261 = _ic;
InvokeC(GetC(O_5259, "e", ref _ic5261[2616]), "setAttribute", ref _mc5262[595], ((V)("fill")), GetC(P_5251, "sc", ref _ic5261[2615]));
InvokeC(GetC(O_5259, "e", ref _ic5261[2618]), "setAttribute", ref _mc5262[596], ((V)("opacity")), ((V)(H423(Min(0.9, ((ToNum(oc_5058) * ToNum(GetC(O_5259, "w", ref _ic5261[2617]))) * 1.3))))));
return default;
}, 1, "", true));
}, 1, "", true));
SetC(T_5049, "lw", (GetC(L_5043, "line", ref _ic5059[2621]) is var _t5265 && Truthy(_t5265) ? _t5265 : ((V)(0D))), ref _ic5059[2622]);
SetC(T_5049, "dirty", ((V)(1D)), ref _ic5059[2623]);
if (Truthy(GetC(T_5049, "whOL", ref _ic5059[2624]))) {
V W_5266 = default;
W_5266 = GetC(T_5049, "whOL", ref _ic5059[2625]);
SetC(GetC(GetC(W_5266, "g", ref _ic5059[2627]), "style", ref _ic5059[2628]), "display", ((V)((Truthy(GetC(T_5049, "lw", ref _ic5059[2626])) ? "" : "none"))), ref _ic5059[2629]);
InvokeC(GetC(W_5266, "wg", ref _ic5059[2633]), "setAttribute", ref _mc5061[599], ((V)("stroke")), (Truthy(GetC(T_5049, "lw", ref _ic5059[2632])) ? Call(mixHex_94, V.Undef, GetC(W_5266, "c0", ref _ic5059[2630]), ((V)("#ffffff")), ((V)(0.5))) : GetC(W_5266, "c0", ref _ic5059[2631])));
InvokeC(GetC(W_5266, "g", ref _ic5059[2639]), "setAttribute", ref _mc5061[600], ((V)("stroke")), (GetC(L_5043, "lineC", ref _ic5059[2634]) is var _t5269 && Truthy(_t5269) ? _t5269 : Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, ((GetC(I_5042, "E", ref _ic5059[2635]) is var _t5267 && !Truthy(_t5267) ? _t5267 : GetC(GetC(I_5042, "E", ref _ic5059[2636]), "skull", ref _ic5059[2637])) is var _t5268 && Truthy(_t5268) ? _t5268 : GetC(I_5042, "root", ref _ic5059[2638]))))));
InvokeC(GetC(W_5266, "g", ref _ic5059[2642]), "setAttribute", ref _mc5061[601], ((V)("stroke-width")), ((V)(H423(ToNum(Add(GetC(W_5266, "w0", ref _ic5059[2640]), ((V)((2D * Min(0.32, (ToNum(GetC(T_5049, "lw", ref _ic5059[2641])) * 0.3)))))))))));
InvokeC(GetC(W_5266, "ps", ref _ic5059[2645]), "forEach", ref _mc5061[602], Fn((V _arrowThis5277, int _argc5270, V q_5276, V _a5273, V _a5274, V _a5275, V[] _rest5271) => {
IC[] _ic5278 = _ic;
SetC(q_5276, "_d", V.Null, ref _ic5278[2643]);
SetC(q_5276, "_o", V.Null, ref _ic5278[2644]);
return default;
}, 1, "", true));
}
return default;
}, 2, "setLight", false);
litTick_105 = Fn((V _self5279, int _argc5280, V I_5286, V P_5287, V G_5288, V sq_5289, V[] _rest5281) => {
MC[] _mc5366 = _mc;
IC[] _ic5299 = _ic;
V T_5291 = default;
V L_5292 = default;
V S_5293 = default;
V cx_5294 = default;
V dx_5295 = default;
V dy_5296 = default;
double len_5297 = 0;
double off_5298 = 0;
V gl_5290 = default;
if (_self5279.IsNullish) _self5279 = GlobalV;
gl_5290 = (_argc5280 > 4 ? _rest5281[0] : V.Undef);
T_5291 = GetC(I_5286, "lt", ref _ic5299[2646]);
L_5292 = (T_5291 is var _t5300 && !Truthy(_t5300) ? _t5300 : GetC(T_5291, "L", ref _ic5299[2647]));
if (!(Truthy(L_5292))) {
return default;
}
S_5293 = Fn((V _arrowThis5310, int _argc5301, V e_5307, V a_5308, V v_5309, V _a5306, V[] _rest5302) => {
MC[] _mc5311 = _mc;
return InvokeC(e_5307, "setAttribute", ref _mc5311[603], a_5308, ((V)(H423(ToNum(v_5309)))));
}, 3, "", true);
cx_5294 = Add(Add(((V)(50D)), GetC(P_5287, "x", ref _ic5299[2648])), ((V)((ToNum(GetC(P_5287, "lean", ref _ic5299[2649])) * 0.1))));
dx_5295 = GetC(T_5291, "dx", ref _ic5299[2650]);
dy_5296 = GetC(T_5291, "dy", ref _ic5299[2651]);
if (!SEqS(GetC(GetC(GetC(T_5291, "gm", ref _ic5299[2652]), "style", ref _ic5299[2653]), "display", ref _ic5299[2654]), "none")) {
Call(S_5293, V.Undef, GetC(T_5291, "ga", ref _ic5299[2655]), ((V)("y1")), ((V)(((ToNum(G_5288) - 19D) - (ToNum(gl_5290) * 0.6)))));
Call(S_5293, V.Undef, GetC(T_5291, "ga", ref _ic5299[2656]), ((V)("y2")), ((V)((ToNum(Add(G_5288, ((V)(1D)))) - (ToNum(gl_5290) * 0.6)))));
}
InvokeC(Object_values(GetC(T_5291, "part", ref _ic5299[2757])), "forEach", ref _mc5366[631], Fn((V _arrowThis5319, int _argc5312, V Q_5318, V _a5315, V _a5316, V _a5317, V[] _rest5313) => {
MC[] _mc5328 = _mc;
IC[] _ic5327 = _ic;
V dd_5320 = default;
V vis_5321 = default;
V O_5322 = default;
V po_5323 = default;
V so_5324 = default;
double op_5325 = 0;
V fr_5326 = default;
dd_5320 = (InvokeC(GetC(Q_5318, "src", ref _ic5327[2657]), "getAttribute", ref _mc5328[604], ((V)("d"))) is var _t5329 && Truthy(_t5329) ? _t5329 : ((V)("")));
vis_5321 = ((dd_5320 is var _t5330 && !Truthy(_t5330) ? _t5330 : (!SEqS(GetC(GetC(GetC(Q_5318, "src", ref _ic5327[2658]), "style", ref _ic5327[2659]), "display", ref _ic5327[2660]), "none") ? V.True : V.False)) is var _t5331 && !Truthy(_t5331) ? _t5331 : (!SEqS(InvokeC(GetC(Q_5318, "src", ref _ic5327[2661]), "getAttribute", ref _mc5328[605], ((V)("opacity"))), "0") ? V.True : V.False));
O_5322 = (Truthy((GetC(Q_5318, "st", ref _ic5327[2663]) is var _t5332 && !Truthy(_t5332) ? _t5332 : GetC(T_5291, "lw", ref _ic5327[2664]))) ? GetC(T_5291, "tailOL", ref _ic5327[2662]) : V.Null);
if (!(Truthy(vis_5321))) {
if (!SEqS(GetC(GetC(GetC(Q_5318, "g", ref _ic5327[2665]), "style", ref _ic5327[2666]), "display", ref _ic5327[2667]), "none")) {
SetC(GetC(GetC(Q_5318, "g", ref _ic5327[2668]), "style", ref _ic5327[2669]), "display", ((V)("none")), ref _ic5327[2670]);
}
if (Truthy(O_5322)) {
SetC(GetC(O_5322, "style", ref _ic5327[2671]), "display", ((V)("none")), ref _ic5327[2672]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(Q_5318, "g", ref _ic5327[2673]), "style", ref _ic5327[2674]), "display", ref _ic5327[2675]), "none")) {
SetC(GetC(GetC(Q_5318, "g", ref _ic5327[2676]), "style", ref _ic5327[2677]), "display", ((V)("")), ref _ic5327[2678]);
}
if (!SEq(GetC(GetC(Q_5318, "g", ref _ic5327[2679]), "previousSibling", ref _ic5327[2680]), GetK(GetC(I_5286, "pg", ref _ic5327[2681]), GetC(Q_5318, "k", ref _ic5327[2682])))) {
InvokeC(GetK(GetC(I_5286, "pg", ref _ic5327[2684]), GetC(Q_5318, "k", ref _ic5327[2685])), "after", ref _mc5328[606], GetC(Q_5318, "g", ref _ic5327[2683]));
}
po_5323 = InvokeC(GetK(GetC(I_5286, "pg", ref _ic5327[2686]), GetC(Q_5318, "k", ref _ic5327[2687])), "getAttribute", ref _mc5328[607], ((V)("opacity")));
so_5324 = InvokeC(GetC(Q_5318, "src", ref _ic5327[2688]), "getAttribute", ref _mc5328[608], ((V)("opacity")));
op_5325 = ((po_5323.IsNullish ? 1D : ToNum(po_5323)) * (so_5324.IsNullish ? 1D : ToNum(so_5324)));
InvokeC(GetC(Q_5318, "g", ref _ic5327[2689]), "setAttribute", ref _mc5328[609], ((V)("opacity")), ((V)(H423(op_5325))));
if (Truthy(GetC(Q_5318, "st", ref _ic5327[2690]))) {
V tw_5333 = default;
V key_5334 = default;
double sw_5335 = 0;
double w_5336 = 0;
if (Truthy(O_5322)) {
if (SEqS(GetC(GetC(O_5322, "style", ref _ic5327[2691]), "display", ref _ic5327[2692]), "none")) {
SetC(GetC(O_5322, "style", ref _ic5327[2693]), "display", ((V)("")), ref _ic5327[2694]);
}
if (!SEq(GetC(O_5322, "nextSibling", ref _ic5327[2695]), GetC(GetC(I_5286, "pg", ref _ic5327[2696]), "tail", ref _ic5327[2697]))) {
InvokeC(GetC(GetC(I_5286, "pg", ref _ic5327[2698]), "tail", ref _ic5327[2699]), "before", ref _mc5328[610], O_5322);
}
InvokeC(O_5322, "setAttribute", ref _mc5328[611], ((V)("opacity")), ((V)(H423(op_5325))));
}
tw_5333 = (((V)(ToNum(InvokeC(GetC(Q_5318, "src", ref _ic5327[2700]), "getAttribute", ref _mc5328[612], ((V)("stroke-width")))))) is var _t5337 && Truthy(_t5337) ? _t5337 : ((V)(7D)));
key_5334 = Add(Add(dd_5320, tw_5333), GetC(T_5291, "lw", ref _ic5327[2701]));
if ((SEq(GetC(Q_5318, "d", ref _ic5327[2702]), key_5334) && !(Truthy(GetC(T_5291, "dirty", ref _ic5327[2703]))))) {
return default;
}
SetC(Q_5318, "d", key_5334, ref _ic5327[2704]);
sw_5335 = H423(ToNum(tw_5333));
w_5336 = (ToNum(tw_5333) * 0.36);
InvokeC(Arr(GetC(Q_5318, "sh", ref _ic5327[2705]), GetC(Q_5318, "mw", ref _ic5327[2706]), GetC(Q_5318, "mb", ref _ic5327[2707])), "forEach", ref _mc5328[615], Fn((V _arrowThis5345, int _argc5338, V e_5344, V _a5341, V _a5342, V _a5343, V[] _rest5339) => {
MC[] _mc5346 = _mc;
InvokeC(e_5344, "setAttribute", ref _mc5346[613], ((V)("d")), dd_5320);
InvokeC(e_5344, "setAttribute", ref _mc5346[614], ((V)("stroke-width")), ((V)(sw_5335)));
return default;
}, 1, "", true));
InvokeC(GetC(Q_5318, "mb", ref _ic5327[2708]), "setAttribute", ref _mc5328[616], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(((-ToNum(dx_5295)) * w_5336))).S(" ").N(H423(((-ToNum(dy_5296)) * w_5336))).S(")").End())));
if (Truthy(O_5322)) {
InvokeC(O_5322, "setAttribute", ref _mc5328[618], ((V)("d")), (InvokeC(GetC(Q_5318, "src", ref _ic5327[2709]), "getAttribute", ref _mc5328[617], ((V)("data-old"))) is var _t5347 && Truthy(_t5347) ? _t5347 : dd_5320));
InvokeC(O_5322, "setAttribute", ref _mc5328[619], ((V)("stroke-width")), ((V)(H423(ToNum(Add(tw_5333, ((V)((2D * ToNum(GetC(T_5291, "lw", ref _ic5327[2710])))))))))));
}
return default;
}
if (Truthy(((!SEq(GetC(Q_5318, "d", ref _ic5327[2711]), dd_5320) ? V.True : V.False) is var _t5348 && Truthy(_t5348) ? _t5348 : GetC(T_5291, "dirty", ref _ic5327[2712])))) {
SetC(Q_5318, "d", dd_5320, ref _ic5327[2713]);
InvokeC(GetC(Q_5318, "sh", ref _ic5327[2714]), "setAttribute", ref _mc5328[620], ((V)("d")), dd_5320);
if (Truthy(GetC(Q_5318, "hi", ref _ic5327[2715]))) {
InvokeC(GetC(Q_5318, "hi", ref _ic5327[2716]), "setAttribute", ref _mc5328[621], ((V)("d")), dd_5320);
}
if (Truthy(GetC(Q_5318, "tc", ref _ic5327[2717]))) {
double w_5349 = 0;
w_5349 = (ToNum(GetC(Q_5318, "size", ref _ic5327[2718])) * 0.22);
InvokeC(GetC(Q_5318, "tc", ref _ic5327[2719]), "setAttribute", ref _mc5328[622], ((V)("d")), Add(LRECT_84, dd_5320));
InvokeC(GetC(Q_5318, "tc", ref _ic5327[2720]), "setAttribute", ref _mc5328[623], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(((-ToNum(dx_5295)) * w_5349))).S(" ").N(H423(((-ToNum(dy_5296)) * w_5349))).S(")").End())));
}
}
fr_5326 = ((SEqS(GetI(GetC(Q_5318, "k", ref _ic5327[2721]), 0), "f") && !(!(NumTruthy(((double)(ToInt32(ToNum(InvokeC(GetC(GetC(I_5286, "pg", ref _ic5327[2724]), "body", ref _ic5327[2725]), "compareDocumentPosition", ref _mc5328[624], GetK(GetC(I_5286, "pg", ref _ic5327[2722]), GetC(Q_5318, "k", ref _ic5327[2723]))))) & ToInt32(4D))))))) ? V.True : V.False);
InvokeC(GetC(Q_5318, "occ", ref _ic5327[2756]), "forEach", ref _mc5328[630], Fn((V _arrowThis5357, int _argc5350, V O_5356, V _a5353, V _a5354, V _a5355, V[] _rest5351) => {
MC[] _mc5364 = _mc;
IC[] _ic5360 = _ic;
V od_5358 = default;
double k_5359 = 0;
if (SEqS(GetC(O_5356, "o", ref _ic5360[2726]), "body")) {
V dp_5361 = default;
dp_5361 = ((V)((Truthy(fr_5326) ? "none" : "")));
if (!SEq(GetC(GetC(GetC(O_5356, "e", ref _ic5360[2727]), "style", ref _ic5360[2728]), "display", ref _ic5360[2729]), dp_5361)) {
SetC(GetC(GetC(O_5356, "e", ref _ic5360[2730]), "style", ref _ic5360[2731]), "display", dp_5361, ref _ic5360[2732]);
}
} else {
if (Truthy(((SEqS(GetI(GetC(O_5356, "o", ref _ic5360[2733]), 0), "a") ? V.True : V.False) is var _t5362 && !Truthy(_t5362) ? _t5362 : GetK(GetC(I_5286, "pg", ref _ic5360[2734]), GetC(O_5356, "o", ref _ic5360[2735]))))) {
V dp_5363 = default;
dp_5363 = ((V)((NumTruthy(((double)(ToInt32(ToNum(InvokeC(GetK(GetC(I_5286, "pg", ref _ic5360[2738]), GetC(Q_5318, "k", ref _ic5360[2739])), "compareDocumentPosition", ref _mc5364[625], GetK(GetC(I_5286, "pg", ref _ic5360[2736]), GetC(O_5356, "o", ref _ic5360[2737]))))) & ToInt32(4D)))) ? "" : "none")));
if (!SEq(GetC(GetC(GetC(O_5356, "e", ref _ic5360[2740]), "style", ref _ic5360[2741]), "display", ref _ic5360[2742]), dp_5363)) {
SetC(GetC(GetC(O_5356, "e", ref _ic5360[2743]), "style", ref _ic5360[2744]), "display", dp_5363, ref _ic5360[2745]);
}
}
}
od_5358 = (InvokeC(GetC(O_5356, "src", ref _ic5360[2746]), "getAttribute", ref _mc5364[626], ((V)("d"))) is var _t5365 && Truthy(_t5365) ? _t5365 : ((V)("")));
if (((SEq(GetC(O_5356, "d", ref _ic5360[2747]), od_5358) && SEq(GetC(O_5356, "dd", ref _ic5360[2748]), dd_5320)) && !(Truthy(GetC(T_5291, "dirty", ref _ic5360[2749]))))) {
return default;
}
SetC(O_5356, "d", od_5358, ref _ic5360[2750]);
SetC(O_5356, "dd", dd_5320, ref _ic5360[2751]);
InvokeC(GetC(O_5356, "e", ref _ic5360[2752]), "setAttribute", ref _mc5364[627], ((V)("d")), dd_5320);
InvokeC(GetC(O_5356, "c", ref _ic5360[2753]), "setAttribute", ref _mc5364[628], ((V)("d")), od_5358);
k_5359 = (SEqS(GetC(O_5356, "o", ref _ic5360[2754]), "body") ? 1.6 : 1D);
InvokeC(GetC(O_5356, "c", ref _ic5360[2755]), "setAttribute", ref _mc5364[629], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(((ToNum(dx_5295) * 2.2) * k_5359))).S(" ").N(H423(((2.6 + (Max(0D, ToNum(dy_5296)) * 1.8)) * k_5359))).S(")").End())));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
SetC(T_5291, "dirty", ((V)(0D)), ref _ic5299[2758]);
if (Truthy((GetC(T_5291, "whOL", ref _ic5299[2759]) is var _t5367 && !Truthy(_t5367) ? _t5367 : GetC(T_5291, "lw", ref _ic5299[2760])))) {
InvokeC(GetC(GetC(I_5286, "E", ref _ic5299[2767]), "wh", ref _ic5299[2768]), "forEach", ref _mc5366[636], Fn((V _arrowThis5376, int _argc5368, V w_5374, V i_5375, V _a5372, V _a5373, V[] _rest5369) => {
MC[] _mc5381 = _mc;
IC[] _ic5380 = _ic;
V q_5377 = default;
V d_5378 = default;
V o_5379 = default;
q_5377 = GetK(GetC(GetC(T_5291, "whOL", ref _ic5380[2761]), "ps", ref _ic5380[2762]), i_5375);
if (!(Truthy(q_5377))) {
return default;
}
d_5378 = (InvokeC(w_5374, "getAttribute", ref _mc5381[632], ((V)("d"))) is var _t5382 && Truthy(_t5382) ? _t5382 : ((V)("")));
o_5379 = InvokeC(w_5374, "getAttribute", ref _mc5381[633], ((V)("opacity")));
if (!SEq(GetC(q_5377, "_d", ref _ic5380[2763]), d_5378)) {
SetC(q_5377, "_d", d_5378, ref _ic5380[2764]);
InvokeC(q_5377, "setAttribute", ref _mc5381[634], ((V)("d")), d_5378);
}
if (!SEq(GetC(q_5377, "_o", ref _ic5380[2765]), o_5379)) {
SetC(q_5377, "_o", o_5379, ref _ic5380[2766]);
if (!o_5379.IsNullish) {
InvokeC(q_5377, "setAttribute", ref _mc5381[635], ((V)("opacity")), ((V)(H423(Min(1D, (ToNum(o_5379) / 0.8))))));
}
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(I_5286, "faceW", ref _ic5299[2769]))) {
InvokeC((GetC(GetC(I_5286, "E", ref _ic5299[2782]), "eyes", ref _ic5299[2783]) is var _t5399 && Truthy(_t5399) ? _t5399 : Arr()), "forEach", ref _mc5366[643], Fn((V _arrowThis5390, int _argc5383, V o_5389, V _a5386, V _a5387, V _a5388, V[] _rest5384) => {
MC[] _mc5396 = _mc;
IC[] _ic5395 = _ic;
V ed_5391 = default;
V sw_5392 = default;
double w_5393 = 0;
V op_5394 = default;
if (!(Truthy(GetC(o_5389, "ring", ref _ic5395[2770])))) {
return default;
}
ed_5391 = (InvokeC(GetC(o_5389, "e", ref _ic5395[2771]), "getAttribute", ref _mc5396[637], ((V)("d"))) is var _t5397 && Truthy(_t5397) ? _t5397 : ((V)("")));
sw_5392 = (((V)(ToNum(InvokeC(GetC(o_5389, "e", ref _ic5395[2772]), "getAttribute", ref _mc5396[638], ((V)("stroke-width")))))) is var _t5398 && Truthy(_t5398) ? _t5398 : ((V)(0D)));
w_5393 = H423(ToNum(Add(sw_5392, ((V)((ToNum(GetC(I_5286, "faceW", ref _ic5395[2773])) * 1.7))))));
op_5394 = InvokeC(GetC(o_5389, "e", ref _ic5395[2774]), "getAttribute", ref _mc5396[639], ((V)("opacity")));
if (!SEq(GetC(o_5389, "ringD", ref _ic5395[2775]), ed_5391)) {
SetC(o_5389, "ringD", ed_5391, ref _ic5395[2776]);
InvokeC(GetC(o_5389, "ring", ref _ic5395[2777]), "setAttribute", ref _mc5396[640], ((V)("d")), ed_5391);
}
if (!SEqN(GetC(o_5389, "ringW", ref _ic5395[2778]), w_5393)) {
SetC(o_5389, "ringW", ((V)(w_5393)), ref _ic5395[2779]);
InvokeC(GetC(o_5389, "ring", ref _ic5395[2780]), "setAttribute", ref _mc5396[641], ((V)("stroke-width")), ((V)(w_5393)));
}
if (!op_5394.IsNullish) {
InvokeC(GetC(o_5389, "ring", ref _ic5395[2781]), "setAttribute", ref _mc5396[642], ((V)("opacity")), op_5394);
}
return default;
}, 1, "", true));
}
len_5297 = (ToNum((GetC(L_5292, "castLen", ref _ic5299[2784]) is var _t5400 && Truthy(_t5400) ? _t5400 : ((V)(16D)))) * (1D - Min(1D, (ToNum(gl_5290) / 60D))));
off_5298 = ((ToNum(dx_5295) * len_5297) * 0.55);
Call(S_5293, V.Undef, GetC(T_5291, "cast", ref _ic5299[2785]), ((V)("cx")), Add(cx_5294, ((V)(off_5298))));
Call(S_5293, V.Undef, GetC(T_5291, "cast", ref _ic5299[2786]), ((V)("cy")), Add(Add(G_5288, ((V)(0.8))), ((V)((System.Math.Abs(ToNum(dy_5296)) * 0.6)))));
Call(S_5293, V.Undef, GetC(T_5291, "cast", ref _ic5299[2787]), ((V)("rx")), ((V)(((27D * (1D + (ToNum(sq_5289) * 0.45))) + (System.Math.Abs(off_5298) * 0.8)))));
Call(S_5293, V.Undef, GetC(T_5291, "cast", ref _ic5299[2788]), ((V)("ry")), ((V)((6.2 * (1D - (ToNum(gl_5290) / 90D))))));
InvokeC(GetC(T_5291, "cast", ref _ic5299[2790]), "setAttribute", ref _mc5366[644], ((V)("opacity")), ((V)(H423((ToNum((GetC(L_5292, "cast", ref _ic5299[2789]) is var _t5401 && Truthy(_t5401) ? _t5401 : ((V)(0D)))) * Max(0D, (1D - (ToNum(gl_5290) / 45D))))))));
return default;
}, 5, "litTick", false);
mount_106 = Fn((V _self5402, int _argc5403, V host_5409, V key_5410, V opts_5411, V _a5408, V[] _rest5404) => {
MC[] _mc5426 = _mc;
IC[] _ic5421 = _ic;
V ak0_5412 = default;
V D_5413 = default;
V u_5414 = default;
V now_5415 = default;
V I_5416 = default;
V wrap_5417 = default;
V svg_5418 = default;
V loc_5419 = default;
V up_5420 = default;
if (_self5402.IsNullish) _self5402 = GlobalV;
ak0_5412 = key_5410;
key_5410 = ((GetC(GV("window", ref _ic5421[2791]), "SQ_ALIAS", ref _ic5421[2792]) is var _t5422 && !Truthy(_t5422) ? _t5422 : GetK(GetC(GV("window", ref _ic5421[2793]), "SQ_ALIAS", ref _ic5421[2794]), key_5410)) is var _t5423 && Truthy(_t5423) ? _t5423 : key_5410);
opts_5411 = (opts_5411 is var _t5424 && Truthy(_t5424) ? _t5424 : NewObj(0).V);
D_5413 = (GetK(DEFS_42, key_5410) is var _t5425 && Truthy(_t5425) ? _t5425 : GetC(DEFS_42, "mittens", ref _ic5421[2795]));
u_5414 = ((V)(JsStrBuf.Begin().S("rv").N(++UID_79).End()));
now_5415 = InvokeC(GV("performance", ref _ic5421[2796]), "now", ref _mc5426[645]);
I_5416 = NewObj(33).Put("D", D_5413).Put("lookM", (!GetC(opts_5411, "look", ref _ic5421[2798]).IsNullish ? ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(GetC(opts_5411, "look", ref _ic5421[2797]))) | ToInt32(0D))))))) : V.Null)).Put("onState", GetC(opts_5411, "onState", ref _ic5421[2799])).Put("cur", Lit(ref _sh[61], _ln[61], ((V)("idle")), now_5415)).Put("prev", V.Null).Put("shots", Arr()).Put("press", (false ? V.True : V.False)).Put("spinOff", ((V)(0D))).Put("ptr", V.Null).Put("gl", Arr(((V)(0D)), ((V)(0D)))).Put("glAt", Add(now_5415, ((V)(1200D)))).Put("blinkT", ((V)((-1000000000D)))).Put("blinkAt", Add(now_5415, ((V)(1500D)))).Put("dbl", (false ? V.True : V.False)).Put("hs", ((V)(0D))).Put("lastSpin", V.Null).Put("queue", Arr()).Put("ctr", NewObj(0).V).Put("ctT", NewObj(0).V).Put("emL", NewObj(0).V).Put("parts", Arr()).Put("fidgets", (!SEq(GetC(opts_5411, "fidgets", ref _ic5421[2800]), (false ? V.True : V.False)) ? V.True : V.False)).Put("ak", ak0_5412).Put("flw", New(Fol_25, ((V)(1D)), ((V)(8D)))).Put("fex", New(Fol_25, ((V)(0D)), ((V)(22D)))).Put("fey", New(Fol_25, ((V)(0D)), ((V)(22D)))).Put("fhx", New(Fol_25, ((V)(0D)), ((V)(6.5)))).Put("fhy", New(Fol_25, ((V)(0D)), ((V)(6.5)))).Put("fp", New(Fol_25, ((V)(0D)), ((V)(14D)))).Put("fs", New(Fol_25, ((V)(0D)), ((V)(18D)), ((V)(0.55)))).Put("fx", New(Fol_25, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fl", New(Fol_25, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fsp", New(Fol_25, ((V)(0D)), ((V)(7D)), ((V)(0.7)))).V;
wrap_5417 = InvokeC(GV("document", ref _ic5421[2801]), "createElement", ref _mc5426[646], ((V)("div")));
SetC(GetC(wrap_5417, "style", ref _ic5421[2802]), "cssText", ((V)("position:relative;width:100%;height:100%;touch-action:none;cursor:pointer;user-select:none;-webkit-user-select:none;will-change:opacity;")), ref _ic5421[2803]);
SetC(host_5409, "innerHTML", ((V)("")), ref _ic5421[2804]);
InvokeC(host_5409, "appendChild", ref _mc5426[647], wrap_5417);
svg_5418 = Call(mk_40, V.Undef, ((V)("svg")), Lit(ref _sh[62], _ln[62], ((V)("0 0 100 100")), ((V)("100%")), ((V)("100%"))));
SetC(GetC(svg_5418, "style", ref _ic5421[2805]), "cssText", ((V)("position:absolute;inset:0;overflow:visible;pointer-events:none;")), ref _ic5421[2806]);
InvokeC(wrap_5417, "appendChild", ref _mc5426[648], svg_5418);
if (Truthy(((!(Truthy(GetK(DEFS_42, key_5410))) ? V.True : V.False) is var _t5427 && !Truthy(_t5427) ? _t5427 : GetC(GV("window", ref _ic5421[2807]), "RiveGeneric", ref _ic5421[2808])))) {
SetC(I_5416, "generic", (true ? V.True : V.False), ref _ic5421[2809]);
SetC(I_5416, "key", key_5410, ref _ic5421[2810]);
SetC(I_5416, "u", u_5414, ref _ic5421[2811]);
InvokeC(GetC(GV("window", ref _ic5421[2812]), "RiveGeneric", ref _ic5421[2813]), "build", ref _mc5426[649], I_5416, svg_5418, key_5410, Lit(ref _sh[63], _ln[63], mk_40, ellS_27, ellS1_29, ellAx1_38, toD_32, parsePath_26, ellAx_37, smoothD_33, SM_16, clamp_13, lerp_15, r2_14, ((V)(D2R_11)), ((V)(TAU_12)), Fol_25, earSec_39, flat_34, hull_35, closedD_36));
} else {
V g_5428 = default;
V FUR_5429 = default;
V CF_5430 = default;
V pg_5431 = default;
V E_5432 = default;
V face_5433 = default;
V wg_5434 = default;
V t0_5435 = default;
V t1_5436 = default;
V t2_5437 = default;
V t3_5438 = default;
V cub_5439 = default;
SetC(I_5416, "key", key_5410, ref _ic5421[2814]);
g_5428 = GetC(GetC(D_5413, "c", ref _ic5421[2815]), "g", ref _ic5421[2816]);
SetC(Call(mk_40, V.Undef, ((V)("defs")), NewObj(0).V, svg_5418), "innerHTML", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"g").V(u_5414).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(g_5428, 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(g_5428, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(g_5428, 2)).S("\"/></radialGradient>").S((Truthy(GetC(GetC(D_5413, "c", ref _ic5421[2823]), "ge", ref _ic5421[2824])) ? JsStrBuf.Begin().S("<radialGradient id=\"ge").V(u_5414).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(GetC(GetC(D_5413, "c", ref _ic5421[2817]), "ge", ref _ic5421[2818]), 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(GetC(GetC(D_5413, "c", ref _ic5421[2819]), "ge", ref _ic5421[2820]), 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(GetC(GetC(D_5413, "c", ref _ic5421[2821]), "ge", ref _ic5421[2822]), 2)).S("\"/></radialGradient>").End() : "")).S("<radialGradient id=\"ey").V(u_5414).S("\" cx=\"35%\" cy=\"30%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#6b5470\"/><stop offset=\"1\" stop-color=\"#2a1a30\"/></radialGradient>").S("<filter id=\"ft").V(u_5414).S("\" x=\"-15%\" y=\"-15%\" width=\"130%\" height=\"130%\">").V(Call(fabricFx_9, V.Undef)).S("<feComposite in2=\"SourceGraphic\" operator=\"in\"/><feBlend in=\"SourceGraphic\" mode=\"multiply\"/></filter>").S("<clipPath id=\"fc").V(u_5414).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5426[650], Fn((V _arrowThis5447, int _argc5440, V i_5446, V _a5443, V _a5444, V _a5445, V[] _rest5441) => {
return ((V)(JsStrBuf.Begin().S("<clipPath id=\"fk").V(i_5446).V(u_5414).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ek").V(i_5446).V(u_5414).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End()));
}, 1, "", true)), "join", ref _mc5426[651], ((V)("")))).S("<clipPath id=\"ec0").V(u_5414).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ec1").V(u_5414).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())), ref _ic5421[2825]);
if (Truthy(((SEqS(key_5410, "mittens") ? V.True : V.False) is var _t5448 && !Truthy(_t5448) ? _t5448 : GetC(D_5413, "arms", ref _ic5421[2826])))) {
SetC(I_5416, "hkx", ((V)((System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_5413, "arms", ref _ic5421[2827]), 0), "e", ref _ic5421[2828]), 0)))) / 18D))), ref _ic5421[2829]);
}
if (Truthy((((((!SEqS(key_5410, "mittens") && !(Truthy(GetC(D_5413, "mittensFrame", ref _ic5421[2830])))) ? V.True : V.False) is var _t5449 && !Truthy(_t5449) ? _t5449 : GetC(D_5413, "mouth", ref _ic5421[2831])) is var _t5450 && !Truthy(_t5450) ? _t5450 : GetC(D_5413, "eyes", ref _ic5421[2832])) is var _t5451 && !Truthy(_t5451) ? _t5451 : GetC(D_5413, "arms", ref _ic5421[2833])))) {
double pawY_5452 = 0;
V pawX_5453 = default;
V MY_5454 = default;
V CY_5455 = default;
V pl_5456 = default;
double kx_5457 = 0;
double mxk_5458 = 0;
pawY_5452 = (ToNum(Add(GetI(GetC(GetI(GetC(D_5413, "arms", ref _ic5421[2834]), 0), "e", ref _ic5421[2835]), 1), GetI(GetC(GetI(GetC(D_5413, "arms", ref _ic5421[2836]), 1), "e", ref _ic5421[2837]), 1))) / 2D);
pawX_5453 = GetI(GetC(GetI(GetC(D_5413, "arms", ref _ic5421[2838]), 0), "e", ref _ic5421[2839]), 0);
MY_5454 = Arr(((V)(17D)), ((V)(47D)), ((V)(58D)), ((V)(76D)), ((V)(95.5)));
CY_5455 = InvokeC(Arr(GetC(D_5413, "top", ref _ic5421[2840]), GetI(GetI(GetC(D_5413, "eyes", ref _ic5421[2841]), 0), 1), GetI(GetC(D_5413, "mouth", ref _ic5421[2842]), 1), ((V)(pawY_5452)), GetC(D_5413, "G", ref _ic5421[2843])), "map", ref _mc5426[652], Fn((V _arrowThis5468, int _argc5459, V v_5465, V i_5466, V a2_5467, V _a5464, V[] _rest5460) => {
return (Truthy((i_5466 is var _t5469 && !Truthy(_t5469) ? _t5469 : (Le(v_5465, GetIdx(a2_5467, (ToNum(i_5466) - 1D))) ? V.True : V.False))) ? Add(GetIdx(a2_5467, (ToNum(i_5466) - 1D)), ((V)(1D))) : v_5465);
}, 3, "", true));
pl_5456 = Fn((V _arrowThis5479, int _argc5470, V A_5476, V B_5477, V v_5478, V _a5475, V[] _rest5471) => {
{
double i_5480 = 0;
i_5480 = 1D;
while (true) {
if (!(Lt(((V)(i_5480)), GetLen(A_5476)))) break;
if ((Le(v_5478, GetIdx(A_5476, i_5480)) || (i_5480 == (ToNum(GetLen(A_5476)) - 1D)))) {
return Add(GetIdx(B_5477, (i_5480 - 1D)), ((V)((((ToNum(v_5478) - ToNum(GetIdx(A_5476, (i_5480 - 1D)))) * (ToNum(GetIdx(B_5477, i_5480)) - ToNum(GetIdx(B_5477, (i_5480 - 1D))))) / (ToNum(GetIdx(A_5476, i_5480)) - ToNum(GetIdx(A_5476, (i_5480 - 1D))))))));
}
i_5480++;
}
}
return default;
}, 3, "", true);
kx_5457 = Max(0.5, (System.Math.Abs((50D - ToNum(pawX_5453))) / 18D));
mxk_5458 = ((System.Math.Abs((50D - ToNum(GetI(GetC(D_5413, "mouth", ref _ic5421[2844]), 0)))) < 1D) ? 1D : 1D);
SetC(I_5416, "mapHand", FnTup((V _arrowThis5490, int _argc5482, V inX_5488, V hy_5489, V _a5486, V _a5487, V[] _rest5483) => {
return new Tup(((V)((ToNum(inX_5488) * kx_5457))), ((V)((ToNum(Call(pl_5456, V.Undef, MY_5454, CY_5455, Add(((V)(76D)), hy_5489))) - pawY_5452))));
}, 2, "", true), ref _ic5421[2845]);
SetC(I_5416, "foodK", ((V)(Max(0.05, Min(1.5, ((pawY_5452 - ToNum(GetI(GetC(D_5413, "mouth", ref _ic5421[2846]), 1))) / 18D))))), ref _ic5421[2847]);
SetC(I_5416, "toM", FnTup((V _arrowThis5499, int _argc5491, V x_5497, V y_5498, V _a5495, V _a5496, V[] _rest5492) => {
IC[] _ic5500 = _ic;
return new Tup(((V)((50D + (((ToNum(x_5497) - ToNum(GetI(GetC(D_5413, "head", ref _ic5500[2848]), 0))) / ToNum(GetI(GetC(D_5413, "head", ref _ic5500[2849]), 2))) * 29D)))), Call(pl_5456, V.Undef, CY_5455, MY_5454, y_5498));
}, 2, "", true), ref _ic5421[2850]);
SetC(I_5416, "fromM", FnTup((V _arrowThis5509, int _argc5501, V x_5507, V y_5508, V _a5505, V _a5506, V[] _rest5502) => {
IC[] _ic5510 = _ic;
return new Tup(Add(GetI(GetC(D_5413, "head", ref _ic5510[2851]), 0), ((V)((((ToNum(x_5507) - 50D) / 29D) * ToNum(GetI(GetC(D_5413, "head", ref _ic5510[2852]), 2)))))), Call(pl_5456, V.Undef, MY_5454, CY_5455, y_5508));
}, 2, "", true), ref _ic5421[2853]);
}
FUR_5429 = ((V)(JsStrBuf.Begin().S("url(#g").V(u_5414).S(")").End()));
CF_5430 = Fn((V _arrowThis5518, int _argc5511, V f_5517, V _a5514, V _a5515, V _a5516, V[] _rest5512) => {
MC[] _mc5519 = _mc;
return (Truthy(f_5517) ? InvokeC(((V)(ToStrS(f_5517))), "replace", ref _mc5519[653], NewRegExp(RX7, "url\\(#([^)]+)\\)", ""), ((V)(JsStrBuf.Begin().S("url(#$1").V(u_5414).S(")").End()))) : FUR_5429);
}, 1, "", true);
InvokeC(InvokeC(svg_5418, "querySelector", ref _mc5426[654], ((V)("defs"))), "insertAdjacentHTML", ref _mc5426[655], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"phz").V(u_5414).S("\"><stop offset=\"0\" stop-color=\"#cbcac7\" stop-opacity=\"0.85\"/><stop offset=\"0.5\" stop-color=\"#d3d2cf\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#d9d8d5\" stop-opacity=\"0\"/></radialGradient>").End())));
if (Truthy(GetC(D_5413, "grads", ref _ic5421[2854]))) {
InvokeC(InvokeC(svg_5418, "querySelector", ref _mc5426[660], ((V)("defs"))), "insertAdjacentHTML", ref _mc5426[661], ((V)("beforeend")), InvokeC(InvokeC(Object_keys(GetC(D_5413, "grads", ref _ic5421[2856])), "map", ref _mc5426[658], Fn((V _arrowThis5527, int _argc5520, V id_5526, V _a5523, V _a5524, V _a5525, V[] _rest5521) => {
MC[] _mc5541 = _mc;
IC[] _ic5540 = _ic;
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_5526).V(u_5414).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\">").V(InvokeC(InvokeC(GetK(GetC(D_5413, "grads", ref _ic5540[2855]), id_5526), "map", ref _mc5541[656], Fn((V _arrowThis5539, int _argc5528, V _a5530, V _a5531, V _a5532, V _a5533, V[] _rest5529) => {
V o_5536 = default;
V c_5538 = default;
{ V _t5534 = ListOf(_a5530);
{ V _t5535 = GetIdx(_t5534, 0D);
o_5536 = _t5535; }
{ V _t5537 = GetIdx(_t5534, 1D);
c_5538 = _t5537; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5536).S("\" stop-color=\"").V(c_5538).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5541[657], ((V)("")))).S("</radialGradient>").End()));
}, 1, "", true)), "join", ref _mc5426[659], ((V)(""))));
}
if (Truthy((GetC(D_5413, "mane", ref _ic5421[2857]) is var _t5542 && !Truthy(_t5542) ? _t5542 : GetC(GetC(D_5413, "mane", ref _ic5421[2858]), "hog", ref _ic5421[2859])))) {
V gs_5543 = default;
gs_5543 = ((GetC(D_5413, "grads", ref _ic5421[2860]) is var _t5545 && !Truthy(_t5545) ? _t5545 : GetK(GetC(D_5413, "grads", ref _ic5421[2861]), GetI((InvokeC(((V)(ToStrS(GetC(GetC(D_5413, "mane", ref _ic5421[2862]), "fill", ref _ic5421[2863])))), "match", ref _mc5426[662], NewRegExp(RX7, "url\\(#([^)]+)\\)", "")) is var _t5544 && Truthy(_t5544) ? _t5544 : Arr()), 1))) is var _t5546 && Truthy(_t5546) ? _t5546 : Arr(Arr(((V)("0")), ((V)("#a8794e"))), Arr(((V)("1")), ((V)("#5a3a22")))));
InvokeC(InvokeC(svg_5418, "querySelector", ref _mc5426[665], ((V)("defs"))), "insertAdjacentHTML", ref _mc5426[666], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"hg").V(u_5414).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"40\" cy=\"38\" r=\"58\">").V(InvokeC(InvokeC(gs_5543, "map", ref _mc5426[663], Fn((V _arrowThis5558, int _argc5547, V _a5549, V _a5550, V _a5551, V _a5552, V[] _rest5548) => {
V o_5555 = default;
V c_5557 = default;
{ V _t5553 = ListOf(_a5549);
{ V _t5554 = GetIdx(_t5553, 0D);
o_5555 = _t5554; }
{ V _t5556 = GetIdx(_t5553, 1D);
c_5557 = _t5556; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5555).S("\" stop-color=\"").V(c_5557).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5426[664], ((V)("")))).S("</radialGradient>").End())));
}
SetC(I_5416, "shadow", Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[64], _ln[64], ((V)("#6a1b9a")), ((V)(0.2))), svg_5418), ref _ic5421[2864]);
SetC(I_5416, "root", Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[65], _ln[65], ((V)(JsStrBuf.Begin().S("url(#ft").V(u_5414).S(")").End()))), svg_5418), ref _ic5421[2865]);
SetC(I_5416, "pg", NewObj(0).V, ref _ic5421[2866]);
SetC(I_5416, "u", u_5414, ref _ic5421[2867]);
InvokeC(Arr(((V)("mane")), ((V)("tail")), ((V)("footL")), ((V)("footR")), ((V)("body")), ((V)("coatB")), ((V)("earL")), ((V)("earR")), ((V)("head")), ((V)("maneF")), ((V)("collar")), ((V)("pup")), ((V)("prop")), ((V)("armL")), ((V)("armR"))), "forEach", ref _mc5426[667], Fn((V _arrowThis5566, int _argc5559, V k_5565, V _a5562, V _a5563, V _a5564, V[] _rest5560) => {
IC[] _ic5567 = _ic;
return SetK(GetC(I_5416, "pg", ref _ic5567[2869]), k_5565, Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(I_5416, "root", ref _ic5567[2868])));
}, 1, "", true));
pg_5431 = GetC(I_5416, "pg", ref _ic5421[2870]);
E_5432 = SetC(I_5416, "E", NewObj(0).V, ref _ic5421[2871]);
if (Truthy((GetC(D_5413, "collar", ref _ic5421[2872]) is var _t5568 && !Truthy(_t5568) ? _t5568 : GetC(GetC(D_5413, "collar", ref _ic5421[2873]), "ring", ref _ic5421[2874])))) {
V g_5569 = default;
V Q0_5570 = default;
V gb_5571 = default;
g_5569 = GetC(pg_5431, "collar", ref _ic5421[2875]);
InvokeC(InvokeC(svg_5418, "querySelector", ref _mc5426[668], ((V)("defs"))), "insertAdjacentHTML", ref _mc5426[669], ((V)("beforeend")), ((V)(JsStrBuf.Begin().V(Call(Fn((V _arrowThis5581, int _argc5574, V M_5580, V _a5577, V _a5578, V _a5579, V[] _rest5575) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tg").V(u_5414).S("\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(M_5580, 0)).S("\"/><stop offset=\"0.45\" stop-color=\"").V(GetI(M_5580, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(M_5580, 2)).S("\"/></radialGradient>").End()));
}, 1, "", true), V.Undef, ((GetC(D_5413, "tag", ref _ic5421[2876]) is var _t5572 && !Truthy(_t5572) ? _t5572 : GetC(GetC(D_5413, "tag", ref _ic5421[2877]), "metal", ref _ic5421[2878])) is var _t5573 && Truthy(_t5573) ? _t5573 : Arr(((V)("#fff7c4")), ((V)("#ffd84a")), ((V)("#c9921c")))))).S("<linearGradient id=\"bg").V(u_5414).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0a8\"/><stop offset=\"1\" stop-color=\"#c9921c\"/></linearGradient>").S("<filter id=\"csb").V(u_5414).S("\" x=\"-20%\" y=\"-50%\" width=\"140%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.7\"/></filter>").End())));
SetC(E_5432, "cr", Lit(ref _sh[79], _ln[79], Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[66], _ln[66], ((V)("none")), ((V)("#6a3d14")), ((V)(1.7)), ((V)(0.22)), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#csb").V(u_5414).S(")").End()))), g_5569), Array_from(Lit(ref _sh[67], _ln[67], ((V)(48D))), Fn((V _arrowThis5588, int _argc5582, V _a5584, V _a5585, V _a5586, V _a5587, V[] _rest5583) => {
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[68], _ln[68], ((V)(0.3)), ((V)("round"))), g_5569);
}, 0, "", true)), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[69], _ln[69], ((V)("none")), GetC(GetC(GetC(D_5413, "collar", ref _ic5421[2879]), "ring", ref _ic5421[2880]), "light", ref _ic5421[2881]), ((V)(0.6)), ((V)("round")), ((V)(0.85))), g_5569), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[70], _ln[70], ((V)("none")), GetC(GetC(GetC(D_5413, "collar", ref _ic5421[2882]), "ring", ref _ic5421[2883]), "dark", ref _ic5421[2884]), ((V)(0.55)), ((V)("round")), ((V)(0.7))), g_5569), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[71], _ln[71], ((V)("none")), (GetC(GetC(GetC(D_5413, "collar", ref _ic5421[2885]), "ring", ref _ic5421[2886]), "stitch", ref _ic5421[2887]) is var _t5589 && Truthy(_t5589) ? _t5589 : ((V)("#ffd6df"))), ((V)(0.32)), ((V)("0.9 0.75")), ((V)("round")), ((V)(0.8))), g_5569), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[72], _ln[72], ((V)(JsStrBuf.Begin().S("url(#bg").V(u_5414).S(")").End())), ((V)("#a8761a")), ((V)(0.35))), g_5569), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[73], _ln[73], GetC(GetC(GetC(D_5413, "collar", ref _ic5421[2888]), "ring", ref _ic5421[2889]), "dark", ref _ic5421[2890])), g_5569), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[74], _ln[74], ((V)("none")), ((V)("#c9921c")), ((V)(0.6)), ((V)("round"))), g_5569), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[75], _ln[75], ((V)("none")), (((GetC(D_5413, "tag", ref _ic5421[2891]) is var _t5590 && !Truthy(_t5590) ? _t5590 : GetC(GetC(D_5413, "tag", ref _ic5421[2892]), "metal", ref _ic5421[2893])) is var _t5591 && !Truthy(_t5591) ? _t5591 : GetI(GetC(GetC(D_5413, "tag", ref _ic5421[2894]), "metal", ref _ic5421[2895]), 3)) is var _t5592 && Truthy(_t5592) ? _t5592 : ((V)("#c9921c"))), ((V)(0.55))), g_5569), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[76], _ln[76], ((V)(JsStrBuf.Begin().S("url(#tg").V(u_5414).S(")").End())), (((GetC(D_5413, "tag", ref _ic5421[2896]) is var _t5593 && !Truthy(_t5593) ? _t5593 : GetC(GetC(D_5413, "tag", ref _ic5421[2897]), "metal", ref _ic5421[2898])) is var _t5594 && !Truthy(_t5594) ? _t5594 : GetI(GetC(GetC(D_5413, "tag", ref _ic5421[2899]), "metal", ref _ic5421[2900]), 3)) is var _t5595 && Truthy(_t5595) ? _t5595 : ((V)("#b07d14"))), ((V)(0.45))), g_5569), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[77], _ln[77], ((V)("none")), (((GetC(D_5413, "tag", ref _ic5421[2901]) is var _t5596 && !Truthy(_t5596) ? _t5596 : GetC(GetC(D_5413, "tag", ref _ic5421[2902]), "metal", ref _ic5421[2903])) is var _t5597 && !Truthy(_t5597) ? _t5597 : GetI(GetC(GetC(D_5413, "tag", ref _ic5421[2904]), "metal", ref _ic5421[2905]), 2)) is var _t5598 && Truthy(_t5598) ? _t5598 : ((V)("#e8b52c"))), ((V)(0.35))), g_5569), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[78], _ln[78], ((V)("#ffffff")), ((V)(0.75))), g_5569)), ref _ic5421[2906]);
InvokeC(InvokeC(svg_5418, "querySelector", ref _mc5426[670], ((V)("defs"))), "insertAdjacentHTML", ref _mc5426[671], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"cm").V(u_5414).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"#fff\"/><path fill=\"#fff\"/></mask>").End())));
Q0_5570 = GetC(E_5432, "cr", ref _ic5421[2907]);
gb_5571 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[80], _ln[80], ((V)(JsStrBuf.Begin().S("url(#cm").V(u_5414).S(")").End()))), g_5569);
InvokeC(g_5569, "insertBefore", ref _mc5426[672], gb_5571, GetC(g_5569, "firstChild", ref _ic5421[2908]));
InvokeC(InvokeC(Arr(GetC(Q0_5570, "sh", ref _ic5421[2916])), "concat", ref _mc5426[674], GetC(Q0_5570, "segs", ref _ic5421[2909]), Arr(GetC(Q0_5570, "hl", ref _ic5421[2910]), GetC(Q0_5570, "lo", ref _ic5421[2911]), GetC(Q0_5570, "st", ref _ic5421[2912]), GetC(Q0_5570, "bk", ref _ic5421[2913]), GetC(Q0_5570, "bki", ref _ic5421[2914]), GetC(Q0_5570, "bkp", ref _ic5421[2915]))), "forEach", ref _mc5426[675], Fn((V _arrowThis5606, int _argc5599, V e_5605, V _a5602, V _a5603, V _a5604, V[] _rest5600) => {
MC[] _mc5607 = _mc;
return InvokeC(gb_5571, "appendChild", ref _mc5607[673], e_5605);
}, 1, "", true));
SetC(Q0_5570, "mk", new ArrBuilder().Spread(InvokeC(svg_5418, "querySelectorAll", ref _mc5426[676], ((V)(JsStrBuf.Begin().S("#cm").V(u_5414).S(" path").End())))).V, ref _ic5421[2917]);
} else {
if (Truthy(GetC(D_5413, "collar", ref _ic5421[2918]))) {
SetC(E_5432, "collar", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[81], _ln[81], GetC(GetC(D_5413, "collar", ref _ic5421[2919]), "fill", ref _ic5421[2920])), GetC(pg_5431, "collar", ref _ic5421[2921])), ref _ic5421[2922]);
SetC(E_5432, "tag", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[82], _ln[82], GetC(GetC(D_5413, "tag", ref _ic5421[2923]), "fill", ref _ic5421[2924]), ((V)("#ffffff")), ((V)(0.8))), GetC(pg_5431, "collar", ref _ic5421[2925])), ref _ic5421[2926]);
}
}
if (Truthy(GetC(D_5413, "tail3", ref _ic5421[2927]))) {
InvokeC(InvokeC(svg_5418, "querySelector", ref _mc5426[677], ((V)("defs"))), "insertAdjacentHTML", ref _mc5426[678], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tb").V(u_5414).S("\"><stop offset=\"0\" stop-color=\"").V((GetC(GetC(D_5413, "c", ref _ic5421[2928]), "tailB", ref _ic5421[2929]) is var _t5608 && Truthy(_t5608) ? _t5608 : ((V)("#eba264")))).S("\"/><stop offset=\"0.55\" stop-color=\"").V((GetC(GetC(D_5413, "c", ref _ic5421[2930]), "tailB", ref _ic5421[2931]) is var _t5609 && Truthy(_t5609) ? _t5609 : ((V)("#eba264")))).S("\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"").V((GetC(GetC(D_5413, "c", ref _ic5421[2932]), "tailB", ref _ic5421[2933]) is var _t5610 && Truthy(_t5610) ? _t5610 : ((V)("#eba264")))).S("\" stop-opacity=\"0\"/></radialGradient>").End())));
SetC(E_5432, "tailT", InvokeC(Arr(((V)(1.55)), ((V)(1.25))), "map", ref _mc5426[679], Fn((V _arrowThis5617, int _argc5611, V _a5613, V _a5614, V _a5615, V _a5616, V[] _rest5612) => {
IC[] _ic5618 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], ((V)("none")), GetC(GetC(D_5413, "c", ref _ic5618[2934]), "tail", ref _ic5618[2935]), ((V)("round")), ((V)("round"))), GetC(pg_5431, "tail", ref _ic5618[2936]));
}, 0, "", true)), ref _ic5421[2937]);
if (Truthy(GetC(D_5413, "tailTaper", ref _ic5421[2938]))) {
SetC(E_5432, "tailF", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[84], _ln[84], GetC(GetC(D_5413, "c", ref _ic5421[2939]), "tail", ref _ic5421[2940])), GetC(pg_5431, "tail", ref _ic5421[2941])), ref _ic5421[2942]);
InvokeC(InvokeC(svg_5418, "querySelector", ref _mc5426[680], ((V)("defs"))), "insertAdjacentHTML", ref _mc5426[681], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<filter id=\"tsb").V(u_5414).S("\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.9\"/></filter>").End())));
SetC(E_5432, "tailS", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[85], _ln[85], (GetC(D_5413, "tailShade", ref _ic5421[2943]) is var _t5619 && Truthy(_t5619) ? _t5619 : ((V)("#c9873f"))), ((V)(0.38)), ((V)(JsStrBuf.Begin().S("url(#tsb").V(u_5414).S(")").End())), ((V)(JsStrBuf.Begin().S("url(#tsc").V(u_5414).S(")").End()))), GetC(pg_5431, "tail", ref _ic5421[2944])), ref _ic5421[2945]);
InvokeC(InvokeC(svg_5418, "querySelector", ref _mc5426[682], ((V)("defs"))), "insertAdjacentHTML", ref _mc5426[683], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"tsc").V(u_5414).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
SetC(E_5432, "tailSC", InvokeC(svg_5418, "querySelector", ref _mc5426[684], ((V)(JsStrBuf.Begin().S("#tsc").V(u_5414).S(" path").End()))), ref _ic5421[2946]);
}
}
SetC(E_5432, "tail", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[86], _ln[86], ((V)("none")), GetC(GetC(D_5413, "c", ref _ic5421[2947]), "tail", ref _ic5421[2948]), ((V)(7D)), ((V)("round")), ((V)("round"))), GetC(pg_5431, "tail", ref _ic5421[2949])), ref _ic5421[2950]);
SetC(E_5432, "tailH", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[87], _ln[87], ((V)("none")), (GetC(GetC(D_5413, "c", ref _ic5421[2951]), "tailHL", ref _ic5421[2952]) is var _t5620 && Truthy(_t5620) ? _t5620 : ((V)("#ffd2a3"))), ((V)(2D)), ((V)("round")), ((V)(0.55)), ((V)(1D))), GetC(pg_5431, "tail", ref _ic5421[2953])), ref _ic5421[2954]);
if (Truthy(GetC(D_5413, "tail3", ref _ic5421[2955]))) {
SetC(E_5432, "tailB", Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[88], _ln[88], ((V)(JsStrBuf.Begin().S("url(#tb").V(u_5414).S(")").End())), ((V)(1D))), GetC(pg_5431, "tail", ref _ic5421[2956])), ref _ic5421[2957]);
}
SetC(E_5432, "feet", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5426[686], Fn((V _arrowThis5628, int _argc5621, V i_5627, V _a5624, V _a5625, V _a5626, V[] _rest5622) => {
MC[] _mc5634 = _mc;
IC[] _ic5631 = _ic;
V p_5629 = default;
V lg_5630 = default;
p_5629 = GetK(pg_5431, ((V)((Truthy(i_5627) ? "footR" : "footL"))));
lg_5630 = (Truthy((GetC(D_5413, "web", ref _ic5631[2963]) is var _t5633 && !Truthy(_t5633) ? _t5633 : GetC(GetC(D_5413, "web", ref _ic5631[2964]), "leg", ref _ic5631[2965]))) ? Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[89], _ln[89], ((V)("none")), Call(CF_5430, V.Undef, (GetC(GetC(GetC(D_5413, "web", ref _ic5631[2958]), "leg", ref _ic5631[2959]), "fill", ref _ic5631[2960]) is var _t5632 && Truthy(_t5632) ? _t5632 : GetC(GetC(D_5413, "c", ref _ic5631[2961]), "foot", ref _ic5631[2962]))), ((V)("round"))), p_5629) : V.Null);
return Lit(ref _sh[92], _ln[92], lg_5630, Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[90], _ln[90], Call(CF_5430, V.Undef, GetC(GetC(D_5413, "c", ref _ic5631[2966]), "foot", ref _ic5631[2967]))), p_5629), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[91], _ln[91], GetC(GetC(D_5413, "c", ref _ic5631[2968]), "pad", ref _ic5631[2969]), ((V)(0.9)), ((V)(JsStrBuf.Begin().S("url(#fk").V(i_5627).V(u_5414).S(")").End()))), p_5629), InvokeC(svg_5418, "querySelector", ref _mc5634[685], ((V)(JsStrBuf.Begin().S("#fk").V(i_5627).V(u_5414).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5421[2970]);
if (Truthy(GetC(D_5413, "mane", ref _ic5421[2971]))) {
V ma_5635 = default;
ma_5635 = Lit(ref _sh[93], _ln[93], Call(CF_5430, V.Undef, GetC(GetC(D_5413, "mane", ref _ic5421[2972]), "fill", ref _ic5421[2973])), (Truthy(GetC(GetC(D_5413, "mane", ref _ic5421[2976]), "stroke", ref _ic5421[2977])) ? Call(CF_5430, V.Undef, GetC(GetC(D_5413, "mane", ref _ic5421[2974]), "stroke", ref _ic5421[2975])) : ((V)("none"))), (GetC(GetC(D_5413, "mane", ref _ic5421[2978]), "sw", ref _ic5421[2979]) is var _t5636 && Truthy(_t5636) ? _t5636 : ((V)(0D))), ((V)("round")));
SetC(E_5432, "mane", Call(mk_40, V.Undef, ((V)("path")), ma_5635, GetC(pg_5431, "mane", ref _ic5421[2980])), ref _ic5421[2981]);
if (Truthy(GetC(GetC(D_5413, "mane", ref _ic5421[2982]), "spiky", ref _ic5421[2983]))) {
SetC(E_5432, "maneF", Call(mk_40, V.Undef, ((V)("path")), ma_5635, GetC(pg_5431, "maneF", ref _ic5421[2984])), ref _ic5421[2985]);
}
}
SetC(E_5432, "body", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[94], _ln[94], Call(CF_5430, V.Undef, GetC(GetC(D_5413, "c", ref _ic5421[2986]), "body", ref _ic5421[2987]))), GetC(pg_5431, "body", ref _ic5421[2988])), ref _ic5421[2989]);
if (Truthy(GetC(D_5413, "hideBody", ref _ic5421[2990]))) {
SetC(GetC(GetC(E_5432, "body", ref _ic5421[2991]), "style", ref _ic5421[2992]), "display", ((V)("none")), ref _ic5421[2993]);
}
if (Truthy((GetC(D_5413, "belly", ref _ic5421[2994]) is var _t5637 && Truthy(_t5637) ? _t5637 : GetC(D_5413, "bellyD", ref _ic5421[2995])))) {
SetC(E_5432, "belly", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], Call(CF_5430, V.Undef, (Truthy(GetC(D_5413, "bellyD", ref _ic5421[2999])) ? GetC(GetC(D_5413, "bellyD", ref _ic5421[2996]), "fill", ref _ic5421[2997]) : GetI(GetC(D_5413, "belly", ref _ic5421[2998]), 4)))), GetC(pg_5431, "body", ref _ic5421[3000])), ref _ic5421[3001]);
}
SetC(E_5432, "bodyG", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[96], _ln[96], ((V)("#93b84a")), ((V)(0D))), GetC(pg_5431, "body", ref _ic5421[3002])), ref _ic5421[3003]);
if (Truthy(GetC(D_5413, "neck3", ref _ic5421[3004]))) {
SetC(E_5432, "neck3", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], Call(CF_5430, V.Undef, (GetC(GetC(D_5413, "neck3", ref _ic5421[3005]), "fill", ref _ic5421[3006]) is var _t5638 && Truthy(_t5638) ? _t5638 : GetC(GetC(D_5413, "c", ref _ic5421[3007]), "body", ref _ic5421[3008])))), GetC(pg_5431, "body", ref _ic5421[3009])), ref _ic5421[3010]);
InvokeC(GetC(pg_5431, "body", ref _ic5421[3013]), "insertBefore", ref _mc5426[687], GetC(E_5432, "neck3", ref _ic5421[3011]), GetC(E_5432, "body", ref _ic5421[3012]));
}
if (Truthy(GetC(D_5413, "lumps", ref _ic5421[3014]))) {
SetC(E_5432, "lumps", InvokeC(GetC(D_5413, "lumps", ref _ic5421[3019]), "map", ref _mc5426[688], Fn((V _arrowThis5646, int _argc5639, V L_5645, V _a5642, V _a5643, V _a5644, V[] _rest5640) => {
IC[] _ic5647 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[98], _ln[98], Call(CF_5430, V.Undef, (GetC(L_5645, "fill", ref _ic5647[3015]) is var _t5648 && Truthy(_t5648) ? _t5648 : GetC(GetC(D_5413, "c", ref _ic5647[3016]), "body", ref _ic5647[3017])))), GetC(pg_5431, "body", ref _ic5647[3018]));
}, 1, "", true)), ref _ic5421[3020]);
}
if (Truthy((GetC(D_5413, "spots3", ref _ic5421[3021]) is var _t5649 && !Truthy(_t5649) ? _t5649 : GetC(D_5413, "body3", ref _ic5421[3022])))) {
SetC(E_5432, "spots3", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[99], _ln[99], Call(CF_5430, V.Undef, (GetC(GetC(D_5413, "spots3", ref _ic5421[3023]), "fill", ref _ic5421[3024]) is var _t5650 && Truthy(_t5650) ? _t5650 : ((V)("#5a3a1e")))), (!GetC(GetC(D_5413, "spots3", ref _ic5421[3027]), "op", ref _ic5421[3028]).IsNullish ? GetC(GetC(D_5413, "spots3", ref _ic5421[3025]), "op", ref _ic5421[3026]) : ((V)(1D)))), GetC(pg_5431, "body", ref _ic5421[3029])), ref _ic5421[3030]);
}
SetC(E_5432, "ears", InvokeC(GetC(D_5413, "ears", ref _ic5421[3040]), "map", ref _mc5426[690], Fn((V _arrowThis5659, int _argc5651, V ed_5657, V i_5658, V _a5655, V _a5656, V[] _rest5652) => {
MC[] _mc5664 = _mc;
IC[] _ic5661 = _ic;
V p_5660 = default;
p_5660 = GetK(pg_5431, ((V)((GtN(GetC(ed_5657, "side", ref _ic5661[3031]), 0D) ? "earR" : "earL"))));
return Lit(ref _sh[102], _ln[102], Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[100], _ln[100], (Truthy(GetC(ed_5657, "fill", ref _ic5661[3035])) ? Call(CF_5430, V.Undef, GetC(ed_5657, "fill", ref _ic5661[3032])) : (Truthy(GetC(GetC(D_5413, "c", ref _ic5661[3033]), "ge", ref _ic5661[3034])) ? ((V)(JsStrBuf.Begin().S("url(#ge").V(u_5414).S(")").End())) : FUR_5429))), p_5660), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[101], _ln[101], Call(CF_5430, V.Undef, (GetC(ed_5657, "innerFill", ref _ic5661[3036]) is var _t5662 && Truthy(_t5662) ? _t5662 : GetC(GetC(D_5413, "c", ref _ic5661[3037]), "inner", ref _ic5661[3038]))), (GetC(ed_5657, "innerOp", ref _ic5661[3039]) is var _t5663 && Truthy(_t5663) ? _t5663 : ((V)(0.8))), ((V)(JsStrBuf.Begin().S("url(#ek").V(i_5658).V(u_5414).S(")").End()))), p_5660), InvokeC(svg_5418, "querySelector", ref _mc5664[689], ((V)(JsStrBuf.Begin().S("#ek").V(i_5658).V(u_5414).S(" path").End()))));
return default;
}, 2, "", true)), ref _ic5421[3041]);
InvokeC(GetC(D_5413, "ears", ref _ic5421[3049]), "forEach", ref _mc5426[693], Fn((V _arrowThis5673, int _argc5665, V ed_5671, V i_5672, V _a5669, V _a5670, V[] _rest5666) => {
MC[] _mc5678 = _mc;
IC[] _ic5675 = _ic;
V m_5674 = default;
if ((!(Truthy(GetC(ed_5671, "lobe", ref _ic5675[3042]))) && !(Truthy(((GetC(D_5413, "earSlide", ref _ic5675[3043]) is var _t5676 && !Truthy(_t5676) ? _t5676 : (!(Truthy(GetC(ed_5671, "flop", ref _ic5675[3044]))) ? V.True : V.False)) is var _t5677 && !Truthy(_t5677) ? _t5677 : (!(Truthy(GetC(ed_5671, "behind", ref _ic5675[3045]))) ? V.True : V.False)))))) {
return default;
}
m_5674 = Call(mk_40, V.Undef, ((V)("mask")), Lit(ref _sh[103], _ln[103], ((V)(JsStrBuf.Begin().S("em").V(i_5672).V(u_5414).End())), ((V)("userSpaceOnUse")), ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D))), InvokeC(svg_5418, "querySelector", ref _mc5678[691], ((V)("defs"))));
Call(mk_40, V.Undef, ((V)("rect")), Lit(ref _sh[104], _ln[104], ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D)), ((V)("#fff"))), m_5674);
SetC(GetK(GetC(E_5432, "ears", ref _ic5675[3046]), i_5672), "mk", Arr(Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[105], _ln[105], ((V)("#000"))), m_5674), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[106], _ln[106], ((V)("#000"))), m_5674)), ref _ic5675[3047]);
InvokeC(GetK(pg_5431, ((V)((GtN(GetC(ed_5671, "side", ref _ic5675[3048]), 0D) ? "earR" : "earL")))), "setAttribute", ref _mc5678[692], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#em").V(i_5672).V(u_5414).S(")").End())));
return default;
}, 2, "", true));
if (Truthy(GetC(D_5413, "tufts", ref _ic5421[3050]))) {
SetC(E_5432, "tuftB", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5431, "head", ref _ic5421[3051])), ref _ic5421[3052]);
}
SetC(E_5432, "skull", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[107], _ln[107], Call(CF_5430, V.Undef, GetC(GetC(D_5413, "c", ref _ic5421[3053]), "head", ref _ic5421[3054]))), GetC(pg_5431, "head", ref _ic5421[3055])), ref _ic5421[3056]);
SetC(E_5432, "hx", InvokeC((GetC(D_5413, "headExtra", ref _ic5421[3060]) is var _t5689 && Truthy(_t5689) ? _t5689 : Arr()), "map", ref _mc5426[694], Fn((V _arrowThis5686, int _argc5679, V h_5685, V _a5682, V _a5683, V _a5684, V[] _rest5680) => {
IC[] _ic5687 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], Call(CF_5430, V.Undef, GetC(h_5685, "fill", ref _ic5687[3057])), (GetC(h_5685, "op", ref _ic5687[3058]) is var _t5688 && Truthy(_t5688) ? _t5688 : ((V)(1D)))), GetC(pg_5431, "head", ref _ic5687[3059]));
}, 1, "", true)), ref _ic5421[3061]);
if (Truthy(GetC(D_5413, "crest", ref _ic5421[3062]))) {
SetC(E_5432, "crest", InvokeC(GetC(D_5413, "crest", ref _ic5421[3067]), "map", ref _mc5426[695], Fn((V _arrowThis5697, int _argc5690, V c_5696, V _a5693, V _a5694, V _a5695, V[] _rest5691) => {
IC[] _ic5698 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[109], _ln[109], Call(CF_5430, V.Undef, (GetC(c_5696, "fill", ref _ic5698[3063]) is var _t5699 && Truthy(_t5699) ? _t5699 : GetC(GetC(D_5413, "c", ref _ic5698[3064]), "inner", ref _ic5698[3065])))), GetC(pg_5431, "earL", ref _ic5698[3066]));
}, 1, "", true)), ref _ic5421[3068]);
}
if (Truthy(GetC(D_5413, "tufts", ref _ic5421[3069]))) {
SetC(E_5432, "tuftF", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5431, "head", ref _ic5421[3070])), ref _ic5421[3071]);
SetC(E_5432, "tuftG", InvokeC(GetC(D_5413, "tufts", ref _ic5421[3073]), "map", ref _mc5426[696], Fn((V _arrowThis5706, int _argc5700, V _a5702, V _a5703, V _a5704, V _a5705, V[] _rest5701) => {
IC[] _ic5707 = _ic;
return Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(E_5432, "tuftF", ref _ic5707[3072]));
}, 0, "", true)), ref _ic5421[3074]);
SetC(E_5432, "tufts", InvokeC(GetC(D_5413, "tufts", ref _ic5421[3077]), "map", ref _mc5426[697], Fn((V _arrowThis5716, int _argc5708, V t_5714, V i_5715, V _a5712, V _a5713, V[] _rest5709) => {
IC[] _ic5717 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[110], _ln[110], Call(CF_5430, V.Undef, (GetC(t_5714, "fill", ref _ic5717[3075]) is var _t5718 && Truthy(_t5718) ? _t5718 : ((V)("url(#wcr)"))))), GetK(GetC(E_5432, "tuftG", ref _ic5717[3076]), i_5715));
}, 2, "", true)), ref _ic5421[3078]);
SetC(E_5432, "tuftsB", InvokeC(GetC(D_5413, "tufts", ref _ic5421[3081]), "map", ref _mc5426[698], Fn((V _arrowThis5726, int _argc5719, V t_5725, V _a5722, V _a5723, V _a5724, V[] _rest5720) => {
IC[] _ic5727 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[111], _ln[111], Call(CF_5430, V.Undef, (GetC(t_5725, "fill", ref _ic5727[3079]) is var _t5728 && Truthy(_t5728) ? _t5728 : ((V)("url(#wcr)"))))), GetC(E_5432, "tuftB", ref _ic5727[3080]));
}, 1, "", true)), ref _ic5421[3082]);
SetC(E_5432, "tuftsW", InvokeC(GetC(D_5413, "tufts", ref _ic5421[3086]), "map", ref _mc5426[699], Fn((V _arrowThis5737, int _argc5729, V t_5735, V i_5736, V _a5733, V _a5734, V[] _rest5730) => {
IC[] _ic5738 = _ic;
return (Truthy(GetC(t_5735, "white", ref _ic5738[3085])) ? Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[112], _ln[112], (GetI(GetC(t_5735, "white", ref _ic5738[3083]), 3) is var _t5739 && Truthy(_t5739) ? _t5739 : ((V)("#fffef4")))), GetK(GetC(E_5432, "tuftG", ref _ic5738[3084]), i_5736)) : V.Null);
}, 2, "", true)), ref _ic5421[3087]);
InvokeC(InvokeC(svg_5418, "querySelector", ref _mc5426[702], ((V)("defs"))), "insertAdjacentHTML", ref _mc5426[703], ((V)("beforeend")), InvokeC(InvokeC(GetC(D_5413, "tufts", ref _ic5421[3088]), "map", ref _mc5426[700], Fn((V _arrowThis5748, int _argc5740, V t_5746, V i_5747, V _a5744, V _a5745, V[] _rest5741) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tfg").V(i_5747).V(u_5414).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"50\" cy=\"46\" r=\"60\"><stop offset=\"0\" stop-color=\"#000\"/><stop offset=\"0\" stop-color=\"#fff\"/></radialGradient>").S("<mask id=\"tfm").V(i_5747).V(u_5414).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><rect x=\"-60\" y=\"-60\" width=\"220\" height=\"220\" fill=\"url(#tfg").V(i_5747).V(u_5414).S(")\"/></mask>").End()));
}, 2, "", true)), "join", ref _mc5426[701], ((V)(""))));
InvokeC(GetC(E_5432, "tufts", ref _ic5421[3092]), "forEach", ref _mc5426[707], Fn((V _arrowThis5757, int _argc5749, V el_5755, V i_5756, V _a5753, V _a5754, V[] _rest5750) => {
MC[] _mc5760 = _mc;
IC[] _ic5759 = _ic;
V gq_5758 = default;
InvokeC(GetK(GetC(E_5432, "tuftG", ref _ic5759[3089]), i_5756), "setAttribute", ref _mc5760[704], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#tfm").V(i_5756).V(u_5414).S(")").End())));
gq_5758 = InvokeC(svg_5418, "querySelector", ref _mc5760[705], ((V)(JsStrBuf.Begin().S("#tfg").V(i_5756).V(u_5414).End())));
SetC(el_5755, "_g", gq_5758, ref _ic5759[3090]);
SetC(el_5755, "_s", InvokeC(gq_5758, "querySelectorAll", ref _mc5760[706], ((V)("stop"))), ref _ic5759[3091]);
return default;
}, 2, "", true));
}
face_5433 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[113], _ln[113], ((V)(JsStrBuf.Begin().S("url(#fc").V(u_5414).S(")").End()))), GetC(pg_5431, "head", ref _ic5421[3093]));
SetC(E_5432, "muzzle", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[114], _ln[114], GetC(GetC(D_5413, "c", ref _ic5421[3094]), "muzzle", ref _ic5421[3095])), face_5433), ref _ic5421[3096]);
InvokeC((GetC(E_5432, "hx", ref _ic5421[3098]) is var _t5771 && Truthy(_t5771) ? _t5771 : Arr()), "forEach", ref _mc5426[709], Fn((V _arrowThis5768, int _argc5761, V el_5767, V _a5764, V _a5765, V _a5766, V[] _rest5762) => {
MC[] _mc5770 = _mc;
IC[] _ic5769 = _ic;
return InvokeC(face_5433, "insertBefore", ref _mc5770[708], el_5767, GetC(E_5432, "muzzle", ref _ic5769[3097]));
}, 1, "", true));
SetC(E_5432, "tintR", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[115], _ln[115], ((V)("#ff4040")), ((V)(0D))), face_5433), ref _ic5421[3099]);
SetC(E_5432, "tintG", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[116], _ln[116], ((V)("#93b84a")), ((V)(0D))), face_5433), ref _ic5421[3100]);
SetC(E_5432, "stripes", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[117], _ln[117], ((V)("none")), GetC(GetC(D_5413, "c", ref _ic5421[3101]), "stripe", ref _ic5421[3102]), ((V)(2D)), ((V)("round"))), face_5433), ref _ic5421[3103]);
SetC(E_5432, "back", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[118], _ln[118], ((V)("none")), GetC(GetC(D_5413, "c", ref _ic5421[3104]), "stripe", ref _ic5421[3105]), (GetC(D_5413, "backW", ref _ic5421[3106]) is var _t5772 && Truthy(_t5772) ? _t5772 : ((V)(2.2))), ((V)("round"))), face_5433), ref _ic5421[3107]);
SetC(E_5432, "fx", InvokeC((GetC(D_5413, "faceExtra", ref _ic5421[3115]) is var _t5786 && Truthy(_t5786) ? _t5786 : Arr()), "map", ref _mc5426[710], Fn((V _arrowThis5780, int _argc5773, V fe_5779, V _a5776, V _a5777, V _a5778, V[] _rest5774) => {
IC[] _ic5781 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), (Truthy((GetC(fe_5779, "stroke", ref _ic5781[3113]) is var _t5785 && !Truthy(_t5785) ? _t5785 : (!(Truthy(GetC(fe_5779, "fill", ref _ic5781[3114]))) ? V.True : V.False))) ? Lit(ref _sh[119], _ln[119], ((V)("none")), GetC(fe_5779, "stroke", ref _ic5781[3108]), (GetC(fe_5779, "sw", ref _ic5781[3109]) is var _t5782 && Truthy(_t5782) ? _t5782 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[120], _ln[120], Call(CF_5430, V.Undef, GetC(fe_5779, "fill", ref _ic5781[3110])), (GetC(fe_5779, "stroke", ref _ic5781[3111]) is var _t5783 && Truthy(_t5783) ? _t5783 : ((V)("none"))), (GetC(fe_5779, "sw", ref _ic5781[3112]) is var _t5784 && Truthy(_t5784) ? _t5784 : ((V)(0D))))), face_5433);
}, 1, "", true)), ref _ic5421[3116]);
SetC(E_5432, "nose", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[121], _ln[121], GetC(GetC(D_5413, "c", ref _ic5421[3117]), "nose", ref _ic5421[3118])), face_5433), ref _ic5421[3119]);
if (Truthy(GetC(D_5413, "noseHL", ref _ic5421[3120]))) {
SetC(E_5432, "noseHL", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[122], _ln[122], ((V)("#ffffff"))), face_5433), ref _ic5421[3121]);
}
SetC(E_5432, "cheeks", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5426[711], Fn((V _arrowThis5793, int _argc5787, V _a5789, V _a5790, V _a5791, V _a5792, V[] _rest5788) => {
IC[] _ic5794 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[123], _ln[123], GetC(GetC(D_5413, "c", ref _ic5794[3122]), "cheek", ref _ic5794[3123])), face_5433);
}, 0, "", true)), ref _ic5421[3124]);
SetC(E_5432, "eyes", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5426[713], Fn((V _arrowThis5802, int _argc5795, V i_5801, V _a5798, V _a5799, V _a5800, V[] _rest5796) => {
MC[] _mc5806 = _mc;
V gg_5803 = default;
V e_5804 = default;
V hg_5805 = default;
gg_5803 = Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, face_5433);
e_5804 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[124], _ln[124], ((V)(JsStrBuf.Begin().S("url(#ey").V(u_5414).S(")").End())), ((V)("#2a1a30")), ((V)("round")), ((V)("round"))), gg_5803);
hg_5805 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[125], _ln[125], ((V)(JsStrBuf.Begin().S("url(#ec").V(i_5801).V(u_5414).S(")").End()))), gg_5803);
return Lit(ref _sh[129], _ln[129], gg_5803, e_5804, Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[126], _ln[126], ((V)("#a8dcff")), ((V)(0D))), hg_5805), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[127], _ln[127], ((V)("#fff"))), hg_5805), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[128], _ln[128], ((V)("#fff"))), hg_5805), InvokeC(svg_5418, "querySelector", ref _mc5806[712], ((V)(JsStrBuf.Begin().S("#ec").V(i_5801).V(u_5414).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5421[3125]);
if (Truthy((GetC(D_5413, "eyeDome", ref _ic5421[3126]) is var _t5807 && !Truthy(_t5807) ? _t5807 : GetC(E_5432, "tuftG", ref _ic5421[3127])))) {
InvokeC(GetC(E_5432, "eyes", ref _ic5421[3131]), "forEach", ref _mc5426[715], Fn((V _arrowThis5816, int _argc5808, V o_5814, V i_5815, V _a5812, V _a5813, V[] _rest5809) => {
MC[] _mc5818 = _mc;
IC[] _ic5817 = _ic;
if (Truthy(GetK(GetC(E_5432, "tuftG", ref _ic5817[3128]), i_5815))) {
InvokeC(GetK(GetC(E_5432, "tuftG", ref _ic5817[3130]), i_5815), "appendChild", ref _mc5818[714], GetC(o_5814, "g", ref _ic5817[3129]));
}
return default;
}, 2, "", true));
}
SetC(E_5432, "mopen", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[130], _ln[130], ((V)("#7a2a40"))), face_5433), ref _ic5421[3132]);
SetC(E_5432, "tongue", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], ((V)("#ff8fa3"))), face_5433), ref _ic5421[3133]);
SetC(E_5432, "mouth", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[132], _ln[132], ((V)("none")), GetC(GetC(D_5413, "c", ref _ic5421[3134]), "mouth", ref _ic5421[3135]), ((V)(1.2)), ((V)("round")), ((V)("round"))), face_5433), ref _ic5421[3136]);
SetC(E_5432, "tout", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[133], _ln[133], ((V)("#ff7f9a")), ((V)("#e0607e")), ((V)(0.3)), ((V)(0D))), face_5433), ref _ic5421[3137]);
wg_5434 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[134], _ln[134], ((V)("none")), GetC(GetC(D_5413, "c", ref _ic5421[3138]), "whisker", ref _ic5421[3139]), ((V)(0.9)), ((V)("round"))), GetC(pg_5431, "head", ref _ic5421[3140]));
SetC(E_5432, "wh", InvokeC(GetC(D_5413, "whiskers", ref _ic5421[3141]), "map", ref _mc5426[716], Fn((V _arrowThis5825, int _argc5819, V _a5821, V _a5822, V _a5823, V _a5824, V[] _rest5820) => {
return Call(mk_40, V.Undef, ((V)("path")), NewObj(0).V, wg_5434);
}, 0, "", true)), ref _ic5421[3142]);
if (Truthy(GetC(D_5413, "snout", ref _ic5421[3143]))) {
if (Truthy(GetC(GetC(D_5413, "snout", ref _ic5421[3144]), "jaw", ref _ic5421[3145]))) {
SetC(E_5432, "snoutJ", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[135], _ln[135], Call(CF_5430, V.Undef, ((GetC(GetC(GetC(D_5413, "snout", ref _ic5421[3146]), "jaw", ref _ic5421[3147]), "fill", ref _ic5421[3148]) is var _t5826 && Truthy(_t5826) ? _t5826 : GetC(GetC(D_5413, "snout", ref _ic5421[3149]), "fill", ref _ic5421[3150])) is var _t5827 && Truthy(_t5827) ? _t5827 : GetC(GetC(D_5413, "c", ref _ic5421[3151]), "muzzle", ref _ic5421[3152]))), (GetC(GetC(D_5413, "snout", ref _ic5421[3153]), "stroke", ref _ic5421[3154]) is var _t5828 && Truthy(_t5828) ? _t5828 : ((V)("none"))), (GetC(GetC(D_5413, "snout", ref _ic5421[3155]), "sw", ref _ic5421[3156]) is var _t5829 && Truthy(_t5829) ? _t5829 : ((V)(0D)))), GetC(pg_5431, "head", ref _ic5421[3157])), ref _ic5421[3158]);
}
SetC(E_5432, "snout", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[136], _ln[136], Call(CF_5430, V.Undef, (GetC(GetC(D_5413, "snout", ref _ic5421[3159]), "fill", ref _ic5421[3160]) is var _t5830 && Truthy(_t5830) ? _t5830 : GetC(GetC(D_5413, "c", ref _ic5421[3161]), "muzzle", ref _ic5421[3162]))), (GetC(GetC(D_5413, "snout", ref _ic5421[3163]), "stroke", ref _ic5421[3164]) is var _t5831 && Truthy(_t5831) ? _t5831 : ((V)("none"))), (GetC(GetC(D_5413, "snout", ref _ic5421[3165]), "sw", ref _ic5421[3166]) is var _t5832 && Truthy(_t5832) ? _t5832 : ((V)(0D)))), GetC(pg_5431, "head", ref _ic5421[3167])), ref _ic5421[3168]);
SetC(E_5432, "snoutN", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[137], _ln[137], Call(CF_5430, V.Undef, ((GetC(GetC(D_5413, "snout", ref _ic5421[3169]), "nose", ref _ic5421[3170]) is var _t5833 && !Truthy(_t5833) ? _t5833 : GetC(GetC(GetC(D_5413, "snout", ref _ic5421[3171]), "nose", ref _ic5421[3172]), "fill", ref _ic5421[3173])) is var _t5834 && Truthy(_t5834) ? _t5834 : ((V)("#3a2340"))))), GetC(pg_5431, "head", ref _ic5421[3174])), ref _ic5421[3175]);
SetC(E_5432, "snoutH", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[138], _ln[138], ((V)("#ffffff"))), GetC(pg_5431, "head", ref _ic5421[3176])), ref _ic5421[3177]);
}
SetC(E_5432, "armT", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5426[717], Fn((V _arrowThis5842, int _argc5835, V i_5841, V _a5838, V _a5839, V _a5840, V[] _rest5836) => {
IC[] _ic5843 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[139], _ln[139], ((V)("none")), GetC(GetC(D_5413, "c", ref _ic5843[3178]), "arm", ref _ic5843[3179]), ((V)("round")), ((V)(0D))), GetK(pg_5431, ((V)((Truthy(i_5841) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5421[3180]);
SetC(E_5432, "arms", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5426[718], Fn((V _arrowThis5851, int _argc5844, V i_5850, V _a5847, V _a5848, V _a5849, V[] _rest5845) => {
IC[] _ic5852 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[140], _ln[140], Call(CF_5430, V.Undef, GetC(GetC(D_5413, "c", ref _ic5852[3181]), "armFill", ref _ic5852[3182]))), GetK(pg_5431, ((V)((Truthy(i_5850) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5421[3183]);
if (Truthy((GetC(D_5413, "wing", ref _ic5421[3184]) is var _t5853 && !Truthy(_t5853) ? _t5853 : GetC(GetC(D_5413, "wing", ref _ic5421[3185]), "f", ref _ic5421[3186])))) {
SetC(E_5432, "wingF", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5426[719], Fn((V _arrowThis5861, int _argc5854, V i_5860, V _a5857, V _a5858, V _a5859, V[] _rest5855) => {
IC[] _ic5862 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[141], _ln[141], ((V)("none")), (GetC(GetC(D_5413, "wing", ref _ic5862[3187]), "fc", ref _ic5862[3188]) is var _t5863 && Truthy(_t5863) ? _t5863 : ((V)("#e8b43a"))), (GetC(GetC(D_5413, "wing", ref _ic5862[3189]), "sw", ref _ic5862[3190]) is var _t5864 && Truthy(_t5864) ? _t5864 : ((V)(0.5))), ((V)("round"))), GetK(pg_5431, ((V)((Truthy(i_5860) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5421[3191]);
}
SetC(E_5432, "crown", InvokeC((GetC(D_5413, "crown", ref _ic5421[3196]) is var _t5876 && Truthy(_t5876) ? _t5876 : Arr()), "map", ref _mc5426[720], Fn((V _arrowThis5872, int _argc5865, V h_5871, V _a5868, V _a5869, V _a5870, V[] _rest5866) => {
IC[] _ic5873 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[142], _ln[142], Call(CF_5430, V.Undef, GetC(h_5871, "fill", ref _ic5873[3192])), (GetC(h_5871, "stroke", ref _ic5873[3193]) is var _t5874 && Truthy(_t5874) ? _t5874 : ((V)("none"))), (GetC(h_5871, "sw", ref _ic5873[3194]) is var _t5875 && Truthy(_t5875) ? _t5875 : ((V)(0D)))), GetC(pg_5431, "head", ref _ic5873[3195]));
}, 1, "", true)), ref _ic5421[3197]);
SetC(E_5432, "pup", InvokeC((GetC(D_5413, "pup", ref _ic5421[3205]) is var _t5889 && Truthy(_t5889) ? _t5889 : Arr()), "map", ref _mc5426[721], Fn((V _arrowThis5884, int _argc5877, V h_5883, V _a5880, V _a5881, V _a5882, V[] _rest5878) => {
IC[] _ic5885 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), (Truthy((GetC(h_5883, "stroke", ref _ic5885[3202]) is var _t5888 && !Truthy(_t5888) ? _t5888 : (!(Truthy(GetC(h_5883, "fill", ref _ic5885[3203]))) ? V.True : V.False))) ? Lit(ref _sh[143], _ln[143], ((V)("none")), GetC(h_5883, "stroke", ref _ic5885[3198]), (GetC(h_5883, "sw", ref _ic5885[3199]) is var _t5886 && Truthy(_t5886) ? _t5886 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[144], _ln[144], Call(CF_5430, V.Undef, GetC(h_5883, "fill", ref _ic5885[3200])), (GetC(h_5883, "op", ref _ic5885[3201]) is var _t5887 && Truthy(_t5887) ? _t5887 : ((V)(1D))))), GetC(pg_5431, "pup", ref _ic5885[3204]));
}, 1, "", true)), ref _ic5421[3206]);
if (!(Truthy(GetC(D_5413, "tail", ref _ic5421[3207])))) {
SetC(GetC(GetC(pg_5431, "tail", ref _ic5421[3208]), "style", ref _ic5421[3209]), "display", ((V)("none")), ref _ic5421[3210]);
}
if (SEq(GetC(D_5413, "muzzle", ref _ic5421[3211]), V.Null)) {
SetC(GetC(GetC(E_5432, "muzzle", ref _ic5421[3212]), "style", ref _ic5421[3213]), "display", ((V)("none")), ref _ic5421[3214]);
}
if (SEq(GetC(D_5413, "nose", ref _ic5421[3215]), V.Null)) {
SetC(GetC(GetC(E_5432, "nose", ref _ic5421[3216]), "style", ref _ic5421[3217]), "display", ((V)("none")), ref _ic5421[3218]);
}
SetC(E_5432, "clip", InvokeC(svg_5418, "querySelector", ref _mc5426[722], ((V)(JsStrBuf.Begin().S("#fc").V(u_5414).S(" path").End()))), ref _ic5421[3219]);
SetC(I_5416, "fxG", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, svg_5418), ref _ic5421[3220]);
{ V _t5890 = (GetC(D_5413, "tail", ref _ic5421[3221]) is var _t5891 && Truthy(_t5891) ? _t5891 : Arr(Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D)))));
{ V _t5892 = ListOf(_t5890);
{ V _t5893 = GetIdx(_t5892, 0D);
t0_5435 = _t5893; }
{ V _t5894 = GetIdx(_t5892, 1D);
t1_5436 = _t5894; }
{ V _t5895 = GetIdx(_t5892, 2D);
t2_5437 = _t5895; }
{ V _t5896 = GetIdx(_t5892, 3D);
t3_5438 = _t5896; }
} }
cub_5439 = Fn((V _arrowThis5908, int _argc5897, V a_5903, V b_5904, V c_5905, V d_5906, V[] _rest5898) => {
double m_5909 = 0;
V t_5907 = default;
t_5907 = (_argc5897 > 4 ? _rest5898[0] : V.Undef);
m_5909 = (1D - ToNum(t_5907));
return ((V)(((((((m_5909 * m_5909) * m_5909) * ToNum(a_5903)) + ((((3D * m_5909) * m_5909) * ToNum(t_5907)) * ToNum(b_5904))) + ((((3D * m_5909) * ToNum(t_5907)) * ToNum(t_5907)) * ToNum(c_5905))) + (((ToNum(t_5907) * ToNum(t_5907)) * ToNum(t_5907)) * ToNum(d_5906)))));
return default;
}, 5, "", true);
SetC(I_5416, "furH", (Truthy(GetC(D_5413, "headD", ref _ic5421[3224])) ? Call(furRing_30, V.Undef, GetC(D_5413, "headD", ref _ic5421[3222]), GetC(D_5413, "head", ref _ic5421[3223])) : V.Null), ref _ic5421[3225]);
SetC(I_5416, "furB", (Truthy((GetC(D_5413, "bodyD", ref _ic5421[3228]) is var _t5910 && !Truthy(_t5910) ? _t5910 : (!(Truthy(GetC(D_5413, "body3", ref _ic5421[3229]))) ? V.True : V.False))) ? Call(furRing_30, V.Undef, GetC(D_5413, "bodyD", ref _ic5421[3226]), GetC(D_5413, "body", ref _ic5421[3227])) : V.Null), ref _ic5421[3230]);
SetC(I_5416, "RG", Lit(ref _sh[154], _ln[154], (Truthy(GetC(D_5413, "bodyD", ref _ic5421[3236])) ? Call(parsePath_26, V.Undef, GetC(D_5413, "bodyD", ref _ic5421[3231])) : Call(ellS_27, V.Undef, GetI(GetC(D_5413, "body", ref _ic5421[3232]), 0), GetI(GetC(D_5413, "body", ref _ic5421[3233]), 1), GetI(GetC(D_5413, "body", ref _ic5421[3234]), 2), GetI(GetC(D_5413, "body", ref _ic5421[3235]), 3), ((V)(0D)), ((V)(16D)))), (Truthy(GetC(D_5413, "headD", ref _ic5421[3243])) ? Call(parsePath_26, V.Undef, GetC(D_5413, "headD", ref _ic5421[3237])) : Call(ellS_27, V.Undef, GetI(GetC(D_5413, "head", ref _ic5421[3238]), 0), GetI(GetC(D_5413, "head", ref _ic5421[3239]), 1), GetI(GetC(D_5413, "head", ref _ic5421[3240]), 2), (GetI(GetC(D_5413, "head", ref _ic5421[3241]), 3) is var _t5911 && Truthy(_t5911) ? _t5911 : GetI(GetC(D_5413, "head", ref _ic5421[3242]), 2)), ((V)(0D)), ((V)(16D)))), (SEq(GetC(D_5413, "muzzle", ref _ic5421[3245]), V.Null) ? Arr() : CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread(InvokeC((GetC(D_5413, "muzzle", ref _ic5421[3244]) is var _t5912 && Truthy(_t5912) ? _t5912 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D)))), "slice", ref _mc5426[723], ((V)(0D)), ((V)(4D)))).Add(((V)(0D))).Add(((V)(12D))).V)), (Truthy(GetC(D_5413, "mane", ref _ic5421[3248])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5413, "mane", ref _ic5421[3246]), "d", ref _ic5421[3247])) : V.Null), (Truthy((GetC(D_5413, "mane", ref _ic5421[3255]) is var _t6010 && !Truthy(_t6010) ? _t6010 : GetC(GetC(D_5413, "mane", ref _ic5421[3256]), "spiky", ref _ic5421[3257]))) ? Call(Fn((V _arrowThis5919, int _argc5913, V _a5915, V _a5916, V _a5917, V _a5918, V[] _rest5914) => {
MC[] _mc5940 = _mc;
IC[] _ic5930 = _ic;
V C_5920 = default;
V P_5921 = default;
double avg_5922 = 0;
V tips_5923 = default;
V vals_5924 = default;
double rt_5925 = 0;
double rb_5926 = 0;
V n_5927 = default;
V th_5928 = default;
V list_5929 = default;
C_5920 = (GetC(GetC(D_5413, "mane", ref _ic5930[3249]), "c", ref _ic5930[3250]) is var _t5931 && Truthy(_t5931) ? _t5931 : Arr(GetI(GetC(D_5413, "head", ref _ic5930[3251]), 0), GetI(GetC(D_5413, "head", ref _ic5930[3252]), 1)));
P_5921 = InvokeC(Call(flat_34, V.Undef, Call(parsePath_26, V.Undef, GetC(GetC(D_5413, "mane", ref _ic5930[3253]), "d", ref _ic5930[3254])), ((V)(1D))), "map", ref _mc5940[724], FnTup((V _arrowThis5939, int _argc5932, V p_5938, V _a5935, V _a5936, V _a5937, V[] _rest5933) => {
return new Tup(((V)(FdLibm.Atan2((ToNum(GetI(p_5938, 1)) - ToNum(GetI(C_5920, 1))), (ToNum(GetI(p_5938, 0)) - ToNum(GetI(C_5920, 0)))))), ((V)(Hypot((ToNum(GetI(p_5938, 0)) - ToNum(GetI(C_5920, 0))), (ToNum(GetI(p_5938, 1)) - ToNum(GetI(C_5920, 1)))))));
}, 1, "", true));
avg_5922 = (ToNum(InvokeC(P_5921, "reduce", ref _mc5940[725], Fn((V _arrowThis5949, int _argc5941, V a_5947, V q_5948, V _a5945, V _a5946, V[] _rest5942) => {
return Add(a_5947, GetI(q_5948, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_5921)));
tips_5923 = InvokeC(P_5921, "filter", ref _mc5940[726], Fn((V _arrowThis5957, int _argc5950, V q_5956, V _a5953, V _a5954, V _a5955, V[] _rest5951) => {
return (GtN(GetI(q_5956, 1), avg_5922) ? V.True : V.False);
}, 1, "", true));
vals_5924 = InvokeC(P_5921, "filter", ref _mc5940[727], Fn((V _arrowThis5965, int _argc5958, V q_5964, V _a5961, V _a5962, V _a5963, V[] _rest5959) => {
return (LeN(GetI(q_5964, 1), avg_5922) ? V.True : V.False);
}, 1, "", true));
rt_5925 = (ToNum(InvokeC(tips_5923, "reduce", ref _mc5940[728], Fn((V _arrowThis5974, int _argc5966, V a_5972, V q_5973, V _a5970, V _a5971, V[] _rest5967) => {
return Add(a_5972, GetI(q_5973, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(tips_5923)));
rb_5926 = (ToNum(InvokeC(vals_5924, "reduce", ref _mc5940[729], Fn((V _arrowThis5983, int _argc5975, V a_5981, V q_5982, V _a5979, V _a5980, V[] _rest5976) => {
return Add(a_5981, GetI(q_5982, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(vals_5924)));
n_5927 = GetLen(tips_5923);
th_5928 = InvokeC(tips_5923, "map", ref _mc5940[730], Fn((V _arrowThis5991, int _argc5984, V q_5990, V _a5987, V _a5988, V _a5989, V[] _rest5985) => {
return GetI(q_5990, 0);
}, 1, "", true));
list_5929 = Arr();
InvokeC(Arr(Arr(((V)(90D)), ((V)(1D)), ((V)(0D))), Arr(((V)(58D)), ((V)(0.8)), ((V)(0.5))), Arr(((V)(28D)), ((V)(0.45)), ((V)(0D)))), "forEach", ref _mc5940[732], Fn((V _arrowThis6005, int _argc5992, V _a5994, V _a5995, V _a5996, V _a5997, V[] _rest5993) => {
MC[] _mc6009 = _mc;
double m_6006 = 0;
V tq_6000 = default;
V f_6002 = default;
V off_6004 = default;
{ V _t5998 = ListOf(_a5994);
{ V _t5999 = GetIdx(_t5998, 0D);
tq_6000 = _t5999; }
{ V _t6001 = GetIdx(_t5998, 1D);
f_6002 = _t6001; }
{ V _t6003 = GetIdx(_t5998, 2D);
off_6004 = _t6003; }
}
m_6006 = Max(3D, Round((ToNum(n_5927) * ToNum(f_6002))));
{
double k_6007 = 0;
k_6007 = 0D;
while (true) {
if (!((k_6007 < m_6006))) break;
PushC(list_5929, ref _mc6009[731], Lit(ref _sh[145], _ln[145], ((V)((ToNum(tq_6000) * D2R_11))), Add(((V)(((ToNum(Add(((V)(k_6007)), off_6004)) / m_6006) * TAU_12))), (SEqN(f_6002, 1D) ? GetI(th_5928, 0) : ((V)(0D))))));
k_6007++;
}
}
return default;
}, 1, "", true));
PushC(list_5929, ref _mc5940[733], Lit(ref _sh[146], _ln[146], ((V)(0D)), ((V)(0D))));
return Lit(ref _sh[147], _ln[147], C_5920, ((V)(rt_5925)), ((V)(rb_5926)), ((V)(((rb_5926 * FdLibm.Sin((System.Math.PI / ToNum(n_5927)))) * 1.05))), list_5929);
return default;
}, 0, "", true), V.Undef) : V.Null), InvokeC((GetC(D_5413, "headExtra", ref _ic5421[3259]) is var _t6020 && Truthy(_t6020) ? _t6020 : Arr()), "map", ref _mc5426[734], Fn((V _arrowThis6018, int _argc6011, V h_6017, V _a6014, V _a6015, V _a6016, V[] _rest6012) => {
IC[] _ic6019 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_6017, "d", ref _ic6019[3258]));
}, 1, "", true)), InvokeC((GetC(D_5413, "crown", ref _ic5421[3261]) is var _t6030 && Truthy(_t6030) ? _t6030 : Arr()), "map", ref _mc5426[735], Fn((V _arrowThis6028, int _argc6021, V h_6027, V _a6024, V _a6025, V _a6026, V[] _rest6022) => {
IC[] _ic6029 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_6027, "d", ref _ic6029[3260]));
}, 1, "", true)), InvokeC((GetC(D_5413, "pup", ref _ic5421[3263]) is var _t6040 && Truthy(_t6040) ? _t6040 : Arr()), "map", ref _mc5426[736], Fn((V _arrowThis6038, int _argc6031, V h_6037, V _a6034, V _a6035, V _a6036, V[] _rest6032) => {
IC[] _ic6039 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_6037, "d", ref _ic6039[3262]));
}, 1, "", true)), (SEq(GetC(D_5413, "nose", ref _ic5421[3265]), V.Null) ? Arr() : CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread((GetC(D_5413, "nose", ref _ic5421[3264]) is var _t6041 && Truthy(_t6041) ? _t6041 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))))).Add(((V)(0D))).Add(((V)(8D))).V)), (Truthy(GetC(D_5413, "noseHL", ref _ic5421[3267])) ? CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread(GetC(D_5413, "noseHL", ref _ic5421[3266])).Add(((V)(0D))).Add(((V)(6D))).V) : V.Null), (Truthy(GetC(D_5413, "bellyD", ref _ic5421[3275])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5413, "bellyD", ref _ic5421[3268]), "d", ref _ic5421[3269])) : (Truthy(GetC(D_5413, "belly", ref _ic5421[3274])) ? Call(ellS_27, V.Undef, GetI(GetC(D_5413, "belly", ref _ic5421[3270]), 0), GetI(GetC(D_5413, "belly", ref _ic5421[3271]), 1), GetI(GetC(D_5413, "belly", ref _ic5421[3272]), 2), GetI(GetC(D_5413, "belly", ref _ic5421[3273]), 3), ((V)(0D)), ((V)(12D))) : V.Null)), (Truthy(GetC(D_5413, "collar", ref _ic5421[3278])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5413, "collar", ref _ic5421[3276]), "d", ref _ic5421[3277])) : V.Null), InvokeC((GetC(D_5413, "faceExtra", ref _ic5421[3280]) is var _t6051 && Truthy(_t6051) ? _t6051 : Arr()), "map", ref _mc5426[737], Fn((V _arrowThis6049, int _argc6042, V fe_6048, V _a6045, V _a6046, V _a6047, V[] _rest6043) => {
IC[] _ic6050 = _ic;
return Call(parsePath_26, V.Undef, GetC(fe_6048, "d", ref _ic6050[3279]));
}, 1, "", true)), InvokeC((GetC(D_5413, "faceExtra", ref _ic5421[3288]) is var _t6086 && Truthy(_t6086) ? _t6086 : Arr()), "map", ref _mc5426[740], Fn((V _arrowThis6059, int _argc6052, V fe_6058, V _a6055, V _a6056, V _a6057, V[] _rest6053) => {
MC[] _mc6076 = _mc;
IC[] _ic6075 = _ic;
V P_6060 = default;
V hx_6061 = default;
V hy_6062 = default;
V rx_6063 = default;
V ry_6064 = default;
P_6060 = InvokeC(Call(parsePath_26, V.Undef, GetC(fe_6058, "d", ref _ic6075[3282])), "flatMap", ref _mc6076[738], Fn((V _arrowThis6072, int _argc6065, V g_6071, V _a6068, V _a6069, V _a6070, V[] _rest6066) => {
IC[] _ic6073 = _ic;
return (GetC(g_6071, "p", ref _ic6073[3281]) is var _t6074 && Truthy(_t6074) ? _t6074 : Arr());
}, 1, "", true));
hx_6061 = GetI(GetC(D_5413, "head", ref _ic6075[3283]), 0);
hy_6062 = GetI(GetC(D_5413, "head", ref _ic6075[3284]), 1);
rx_6063 = GetI(GetC(D_5413, "head", ref _ic6075[3285]), 2);
ry_6064 = (GetI(GetC(D_5413, "head", ref _ic6075[3286]), 3) is var _t6077 && Truthy(_t6077) ? _t6077 : GetI(GetC(D_5413, "head", ref _ic6075[3287]), 2));
return InvokeC(P_6060, "some", ref _mc6076[739], Fn((V _arrowThis6085, int _argc6078, V p_6084, V _a6081, V _a6082, V _a6083, V[] _rest6079) => {
return (((Pow(((ToNum(GetI(p_6084, 0)) - ToNum(hx_6061)) / ToNum(rx_6063)), 2D) + Pow(((ToNum(GetI(p_6084, 1)) - ToNum(hy_6062)) / ToNum(ry_6064)), 2D)) > 0.8) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true)), InvokeC((GetC(D_5413, "faceExtra", ref _ic5421[3291]) is var _t6126 && Truthy(_t6126) ? _t6126 : Arr()), "map", ref _mc5426[744], FnTup((V _arrowThis6094, int _argc6087, V fe_6093, V _a6090, V _a6091, V _a6092, V[] _rest6088) => {
MC[] _mc6107 = _mc;
IC[] _ic6106 = _ic;
V P_6095 = default;
P_6095 = InvokeC(Call(parsePath_26, V.Undef, GetC(fe_6093, "d", ref _ic6106[3290])), "flatMap", ref _mc6107[741], Fn((V _arrowThis6103, int _argc6096, V g_6102, V _a6099, V _a6100, V _a6101, V[] _rest6097) => {
IC[] _ic6104 = _ic;
return (GetC(g_6102, "p", ref _ic6104[3289]) is var _t6105 && Truthy(_t6105) ? _t6105 : Arr());
}, 1, "", true));
return new Tup(((V)((ToNum(InvokeC(P_6095, "reduce", ref _mc6107[742], Fn((V _arrowThis6116, int _argc6108, V a_6114, V p_6115, V _a6112, V _a6113, V[] _rest6109) => {
return Add(a_6114, GetI(p_6115, 0));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_6095))))), ((V)((ToNum(InvokeC(P_6095, "reduce", ref _mc6107[743], Fn((V _arrowThis6125, int _argc6117, V a_6123, V p_6124, V _a6121, V _a6122, V[] _rest6118) => {
return Add(a_6123, GetI(p_6124, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_6095))))));
return default;
}, 1, "", true)), InvokeC(GetC(D_5413, "feet", ref _ic5421[3292]), "map", ref _mc5426[745], Fn((V _arrowThis6138, int _argc6127, V _a6129, V _a6130, V _a6131, V _a6132, V[] _rest6128) => {
V x_6135 = default;
V y_6137 = default;
{ V _t6133 = ListOf(_a6129);
{ V _t6134 = GetIdx(_t6133, 0D);
x_6135 = _t6134; }
{ V _t6136 = GetIdx(_t6133, 1D);
y_6137 = _t6136; }
}
return Lit(ref _sh[148], _ln[148], x_6135, y_6137);
}, 1, "", true)), (Truthy(GetC(D_5413, "web", ref _ic5421[3295])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5413, "web", ref _ic5421[3293]), "d", ref _ic5421[3294])) : V.Null), (Truthy(GetC(D_5413, "wing", ref _ic5421[3298])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5413, "wing", ref _ic5421[3296]), "d", ref _ic5421[3297])) : V.Null), (Truthy((GetC(D_5413, "wing", ref _ic5421[3301]) is var _t6139 && !Truthy(_t6139) ? _t6139 : GetC(GetC(D_5413, "wing", ref _ic5421[3302]), "f", ref _ic5421[3303]))) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5413, "wing", ref _ic5421[3299]), "f", ref _ic5421[3300])) : V.Null), (Truthy((GetC(D_5413, "web", ref _ic5421[3306]) is var _t6140 && !Truthy(_t6140) ? _t6140 : GetC(GetC(D_5413, "web", ref _ic5421[3307]), "toes", ref _ic5421[3308]))) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5413, "web", ref _ic5421[3304]), "toes", ref _ic5421[3305])) : V.Null), InvokeC(GetC(D_5413, "ears", ref _ic5421[3318]), "map", ref _mc5426[746], Fn((V _arrowThis6148, int _argc6141, V e_6147, V _a6144, V _a6145, V _a6146, V[] _rest6142) => {
IC[] _ic6153 = _ic;
double vx_6149 = 0;
double vy_6150 = 0;
double len_6151 = 0;
V q_6152 = default;
vx_6149 = (ToNum(GetI(GetC(e_6147, "tip", ref _ic6153[3309]), 0)) - ToNum(GetI(GetC(e_6147, "pivot", ref _ic6153[3310]), 0)));
vy_6150 = (ToNum(GetI(GetC(e_6147, "tip", ref _ic6153[3311]), 1)) - ToNum(GetI(GetC(e_6147, "pivot", ref _ic6153[3312]), 1)));
len_6151 = Hypot(vx_6149, vy_6150);
q_6152 = Object_assign(NewObj(0).V, e_6147, Lit(ref _sh[149], _ln[149], Call(parsePath_26, V.Undef, GetC(e_6147, "d", ref _ic6153[3313])), (Truthy(GetC(e_6147, "inner", ref _ic6153[3315])) ? Call(parsePath_26, V.Undef, GetC(e_6147, "inner", ref _ic6153[3314])) : V.Null), ((V)((vx_6149 / len_6151))), ((V)((vy_6150 / len_6151))), ((V)(len_6151))));
SetC(q_6152, "S", Call(earSec_39, V.Undef, q_6152, Call(flat_34, V.Undef, GetC(q_6152, "o", ref _ic6153[3316]), ((V)(14D)))), ref _ic6153[3317]);
return q_6152;
return default;
}, 1, "", true)), InvokeC(GetC(D_5413, "arms", ref _ic5421[3324]), "map", ref _mc5426[747], Fn((V _arrowThis6161, int _argc6154, V a_6160, V _a6157, V _a6158, V _a6159, V[] _rest6155) => {
IC[] _ic6162 = _ic;
return Object_assign(NewObj(0).V, a_6160, Lit(ref _sh[150], _ln[150], Call(ellS_27, V.Undef, GetI(GetC(a_6160, "e", ref _ic6162[3319]), 0), GetI(GetC(a_6160, "e", ref _ic6162[3320]), 1), GetI(GetC(a_6160, "e", ref _ic6162[3321]), 2), GetI(GetC(a_6160, "e", ref _ic6162[3322]), 3), GetI(GetC(a_6160, "e", ref _ic6162[3323]), 4), ((V)(8D)))));
}, 1, "", true)), (Truthy((GetC(D_5413, "tail3", ref _ic5421[3328]) is var _t6235 && !Truthy(_t6235) ? _t6235 : (GtN(GetLen(GetC(D_5413, "tail3", ref _ic5421[3329])), 4D) ? V.True : V.False))) ? Call(Fn((V _arrowThis6169, int _argc6163, V _a6165, V _a6166, V _a6167, V _a6168, V[] _rest6164) => {
IC[] _ic6174 = _ic;
V Q_6170 = default;
double m_6171 = 0;
double n_6172 = 0;
V cr_6173 = default;
Q_6170 = GetC(D_5413, "tail3", ref _ic6174[3325]);
m_6171 = (ToNum(GetLen(Q_6170)) - 1D);
n_6172 = (m_6171 * 4D);
cr_6173 = Fn((V _arrowThis6186, int _argc6175, V p0_6181, V p1_6182, V p2_6183, V p3_6184, V[] _rest6176) => {
V t_6185 = default;
t_6185 = (_argc6175 > 4 ? _rest6176[0] : V.Undef);
return ((V)((0.5 * ((((2D * ToNum(p1_6182)) + ((ToNum(p2_6183) - ToNum(p0_6181)) * ToNum(t_6185))) + ((((((2D * ToNum(p0_6181)) - (5D * ToNum(p1_6182))) + (4D * ToNum(p2_6183))) - ToNum(p3_6184)) * ToNum(t_6185)) * ToNum(t_6185))) + (((ToNum(Add(((V)((((3D * ToNum(p1_6182)) - ToNum(p0_6181)) - (3D * ToNum(p2_6183))))), p3_6184)) * ToNum(t_6185)) * ToNum(t_6185)) * ToNum(t_6185))))));
}, 5, "", true);
return Array_from(Lit(ref _sh[151], _ln[151], ((V)((n_6172 + 1D)))), Fn((V _arrowThis6195, int _argc6187, V __6193, V i_6194, V _a6191, V _a6192, V[] _rest6188) => {
double u_6196 = 0;
double j_6197 = 0;
double t_6198 = 0;
V A_6199 = default;
V B_6200 = default;
V C_6201 = default;
V E2_6202 = default;
u_6196 = Min((ToNum(i_6194) / 4D), (m_6171 - 0.000001));
j_6197 = System.Math.Floor(u_6196);
t_6198 = (u_6196 - j_6197);
A_6199 = GetIdx(Q_6170, Max(0D, (j_6197 - 1D)));
B_6200 = GetIdx(Q_6170, j_6197);
C_6201 = GetIdx(Q_6170, (j_6197 + 1D));
E2_6202 = GetIdx(Q_6170, Min(m_6171, (j_6197 + 2D)));
return Arr(Call(cr_6173, V.Undef, GetI(A_6199, 0), GetI(B_6200, 0), GetI(C_6201, 0), GetI(E2_6202, 0), ((V)(t_6198))), Call(cr_6173, V.Undef, GetI(A_6199, 1), GetI(B_6200, 1), GetI(C_6201, 1), GetI(E2_6202, 1), ((V)(t_6198))), ((V)((ToNum(i_6194) / n_6172))), Call(cr_6173, V.Undef, GetI(A_6199, 2), GetI(B_6200, 2), GetI(C_6201, 2), GetI(E2_6202, 2), ((V)(t_6198))));
return default;
}, 2, "", true));
return default;
}, 0, "", true), V.Undef) : (Truthy(GetC(D_5413, "tail3", ref _ic5421[3327])) ? Array_from(Lit(ref _sh[152], _ln[152], ((V)(16D))), Fn((V _arrowThis6211, int _argc6203, V __6209, V i_6210, V _a6207, V _a6208, V[] _rest6204) => {
IC[] _ic6218 = _ic;
double s_6212 = 0;
V a_6213 = default;
V b_6214 = default;
V c_6215 = default;
V d_6216 = default;
s_6212 = (ToNum(i_6210) / 15D);
{ V _t6217 = GetC(D_5413, "tail3", ref _ic6218[3326]);
{ V _t6219 = ListOf(_t6217);
{ V _t6220 = GetIdx(_t6219, 0D);
a_6213 = _t6220; }
{ V _t6221 = GetIdx(_t6219, 1D);
b_6214 = _t6221; }
{ V _t6222 = GetIdx(_t6219, 2D);
c_6215 = _t6222; }
{ V _t6223 = GetIdx(_t6219, 3D);
d_6216 = _t6223; }
} }
return Arr(Call(cub_5439, V.Undef, GetI(a_6213, 0), GetI(b_6214, 0), GetI(c_6215, 0), GetI(d_6216, 0), ((V)(s_6212))), Call(cub_5439, V.Undef, GetI(a_6213, 1), GetI(b_6214, 1), GetI(c_6215, 1), GetI(d_6216, 1), ((V)(s_6212))), ((V)(s_6212)), Call(cub_5439, V.Undef, GetI(a_6213, 2), GetI(b_6214, 2), GetI(c_6215, 2), GetI(d_6216, 2), ((V)(s_6212))));
return default;
}, 2, "", true)) : Array_from(Lit(ref _sh[153], _ln[153], ((V)(14D))), Fn((V _arrowThis6232, int _argc6224, V __6230, V i_6231, V _a6228, V _a6229, V[] _rest6225) => {
double s_6233 = 0;
double ins_6234 = 0;
s_6233 = (ToNum(i_6231) / 13D);
ins_6234 = ((1D - H417((s_6233 / 0.18))) * 3.2);
return Arr(((V)((ToNum(Call(cub_5439, V.Undef, GetI(t0_5435, 0), GetI(t1_5436, 0), GetI(t2_5437, 0), GetI(t3_5438, 0), ((V)(s_6233)))) - ins_6234))), Add(Call(cub_5439, V.Undef, GetI(t0_5435, 1), GetI(t1_5436, 1), GetI(t2_5437, 1), GetI(t3_5438, 1), ((V)(s_6233))), ((V)((ins_6234 * 0.25)))), ((V)(s_6233)), ((V)(((-9D) - (9D * Pow(s_6233, 0.9))))));
return default;
}, 2, "", true)))), Call(parsePath_26, V.Undef, GetC(D_5413, "stripes", ref _ic5421[3330])), Call(parsePath_26, V.Undef, GetC(D_5413, "back", ref _ic5421[3331])), InvokeC(GetC(D_5413, "whiskers", ref _ic5421[3332]), "map", ref _mc5426[748], parsePath_26), InvokeC((GetC(D_5413, "tufts", ref _ic5421[3334]) is var _t6245 && Truthy(_t6245) ? _t6245 : Arr()), "map", ref _mc5426[749], Fn((V _arrowThis6243, int _argc6236, V t_6242, V _a6239, V _a6240, V _a6241, V[] _rest6237) => {
IC[] _ic6244 = _ic;
return Call(parsePath_26, V.Undef, GetC(t_6242, "d", ref _ic6244[3333]));
}, 1, "", true)), InvokeC((GetC(D_5413, "crest", ref _ic5421[3336]) is var _t6255 && Truthy(_t6255) ? _t6255 : Arr()), "map", ref _mc5426[750], Fn((V _arrowThis6253, int _argc6246, V c_6252, V _a6249, V _a6250, V _a6251, V[] _rest6247) => {
IC[] _ic6254 = _ic;
return Call(parsePath_26, V.Undef, GetC(c_6252, "d", ref _ic6254[3335]));
}, 1, "", true))), ref _ic5421[3337]);
if (Truthy(((GetC(D_5413, "mane", ref _ic5421[3338]) is var _t6256 && !Truthy(_t6256) ? _t6256 : GetC(GetC(D_5413, "mane", ref _ic5421[3339]), "hog", ref _ic5421[3340])) is var _t6257 && !Truthy(_t6257) ? _t6257 : GetC(GetC(GetC(D_5413, "mane", ref _ic5421[3341]), "hog", ref _ic5421[3342]), "coat", ref _ic5421[3343])))) {
V K_6258 = default;
V CT_6259 = default;
V HF_6260 = default;
V sa_6261 = default;
V pool_6262 = default;
V mB_6263 = default;
V back_6264 = default;
V mBF_6265 = default;
V bodyF_6266 = default;
V mHF_6267 = default;
V headF_6268 = default;
K_6258 = SetC(GetC(I_5416, "RG", ref _ic5421[3344]), "coat", Call(coatBuild_74, V.Undef, D_5413), ref _ic5421[3345]);
CT_6259 = GetC(GetC(GetC(D_5413, "mane", ref _ic5421[3346]), "hog", ref _ic5421[3347]), "coat", ref _ic5421[3348]);
HF_6260 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5414).S(")").End()));
sa_6261 = Lit(ref _sh[155], _ln[155], HF_6260, ((GetC(CT_6259, "stroke", ref _ic5421[3349]) is var _t6269 && Truthy(_t6269) ? _t6269 : GetC(GetC(D_5413, "mane", ref _ic5421[3350]), "stroke", ref _ic5421[3351])) is var _t6270 && Truthy(_t6270) ? _t6270 : ((V)("none"))), (!GetC(CT_6259, "sw", ref _ic5421[3355]).IsNullish ? GetC(CT_6259, "sw", ref _ic5421[3352]) : (GetC(GetC(D_5413, "mane", ref _ic5421[3353]), "sw", ref _ic5421[3354]) is var _t6271 && Truthy(_t6271) ? _t6271 : ((V)(0D)))), ((V)("round")), ((V)("round")));
pool_6262 = Fn((V _arrowThis6280, int _argc6272, V par_6278, V n_6279, V _a6276, V _a6277, V[] _rest6273) => {
return Array_from(Lit(ref _sh[156], _ln[156], n_6279), Fn((V _arrowThis6287, int _argc6281, V _a6283, V _a6284, V _a6285, V _a6286, V[] _rest6282) => {
IC[] _ic6289 = _ic;
V g_6288 = default;
g_6288 = Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, par_6278);
Call(mk_40, V.Undef, ((V)("path")), sa_6261, g_6288);
Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[157], _ln[157], (GetC(CT_6259, "tip", ref _ic6289[3356]) is var _t6290 && Truthy(_t6290) ? _t6290 : ((V)("#f3e2c4"))), ((V)("none"))), g_6288);
return g_6288;
return default;
}, 0, "", true));
}, 2, "", true);
SetC(GetC(GetC(E_5432, "mane", ref _ic5421[3357]), "style", ref _ic5421[3358]), "display", ((V)("none")), ref _ic5421[3359]);
mB_6263 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[158], _ln[158], HF_6260), GetC(pg_5431, "mane", ref _ic5421[3360]));
back_6264 = Call(pool_6262, V.Undef, GetC(pg_5431, "mane", ref _ic5421[3361]), GetLen(GetC(K_6258, "sp", ref _ic5421[3362])));
mBF_6265 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[159], _ln[159], HF_6260), GetC(pg_5431, "coatB", ref _ic5421[3363]));
bodyF_6266 = Call(pool_6262, V.Undef, GetC(pg_5431, "coatB", ref _ic5421[3364]), GetC(K_6258, "nB", ref _ic5421[3365]));
mHF_6267 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[160], _ln[160], HF_6260), GetC(pg_5431, "maneF", ref _ic5421[3366]));
headF_6268 = Call(pool_6262, V.Undef, GetC(pg_5431, "maneF", ref _ic5421[3367]), GetC(K_6258, "nH", ref _ic5421[3368]));
SetC(E_5432, "coat", Lit(ref _sh[161], _ln[161], mB_6263, back_6264, mBF_6265, bodyF_6266, mHF_6267, headF_6268), ref _ic5421[3369]);
} else {
if (Truthy((GetC(D_5413, "mane", ref _ic5421[3370]) is var _t6291 && !Truthy(_t6291) ? _t6291 : GetC(GetC(D_5413, "mane", ref _ic5421[3371]), "hog", ref _ic5421[3372])))) {
V n_6292 = default;
V HF_6293 = default;
V sa_6294 = default;
V pool_6295 = default;
SetC(GetC(I_5416, "RG", ref _ic5421[3373]), "hog", Call(hogBuild_75, V.Undef, D_5413), ref _ic5421[3374]);
n_6292 = GetLen(GetC(GetC(GetC(I_5416, "RG", ref _ic5421[3375]), "hog", ref _ic5421[3376]), "sp", ref _ic5421[3377]));
HF_6293 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5414).S(")").End()));
sa_6294 = Lit(ref _sh[162], _ln[162], HF_6293, (GetC(GetC(D_5413, "mane", ref _ic5421[3378]), "stroke", ref _ic5421[3379]) is var _t6296 && Truthy(_t6296) ? _t6296 : ((V)("none"))), (GetC(GetC(D_5413, "mane", ref _ic5421[3380]), "sw", ref _ic5421[3381]) is var _t6297 && Truthy(_t6297) ? _t6297 : ((V)(0D))), ((V)("round")), ((V)("round")));
pool_6295 = Fn((V _arrowThis6305, int _argc6298, V par_6304, V _a6301, V _a6302, V _a6303, V[] _rest6299) => {
return Array_from(Lit(ref _sh[163], _ln[163], n_6292), Fn((V _arrowThis6312, int _argc6306, V _a6308, V _a6309, V _a6310, V _a6311, V[] _rest6307) => {
return Call(mk_40, V.Undef, ((V)("path")), sa_6294, par_6304);
}, 0, "", true));
}, 1, "", true);
SetC(GetC(GetC(E_5432, "mane", ref _ic5421[3382]), "style", ref _ic5421[3383]), "display", ((V)("none")), ref _ic5421[3384]);
SetC(E_5432, "hog", Lit(ref _sh[166], _ln[166], Call(pool_6295, V.Undef, GetC(pg_5431, "mane", ref _ic5421[3385])), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[164], _ln[164], HF_6293), GetC(pg_5431, "mane", ref _ic5421[3386])), Call(pool_6295, V.Undef, GetC(pg_5431, "mane", ref _ic5421[3387])), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[165], _ln[165], HF_6293), GetC(pg_5431, "maneF", ref _ic5421[3388])), Call(pool_6295, V.Undef, GetC(pg_5431, "maneF", ref _ic5421[3389]))), ref _ic5421[3390]);
}
}
}
loc_5419 = Fn((V _arrowThis6320, int _argc6313, V e_6319, V _a6316, V _a6317, V _a6318, V[] _rest6314) => {
MC[] _mc6322 = _mc;
IC[] _ic6323 = _ic;
V r_6321 = default;
r_6321 = InvokeC(wrap_5417, "getBoundingClientRect", ref _mc6322[751]);
return Lit(ref _sh[167], _ln[167], r_6321, ((V)((((ToNum(GetC(e_6319, "clientX", ref _ic6323[3391])) - ToNum(GetC(r_6321, "left", ref _ic6323[3392]))) / ToNum(GetC(r_6321, "width", ref _ic6323[3393]))) * 100D))), ((V)((((ToNum(GetC(e_6319, "clientY", ref _ic6323[3394])) - ToNum(GetC(r_6321, "top", ref _ic6323[3395]))) / ToNum(GetC(r_6321, "height", ref _ic6323[3396]))) * 100D))));
return default;
}, 1, "", true);
InvokeC(wrap_5417, "addEventListener", ref _mc5426[752], ((V)("pointermove")), Fn((V _arrowThis6331, int _argc6324, V e_6330, V _a6327, V _a6328, V _a6329, V[] _rest6325) => {
IC[] _ic6333 = _ic;
V p_6332 = default;
p_6332 = Call(loc_5419, V.Undef, e_6330);
SetC(I_5416, "ptr", Lit(ref _sh[168], _ln[168], ((V)(H419(((ToNum(GetC(p_6332, "x", ref _ic6333[3397])) - 50D) / 42D), (-1D), 1D))), ((V)(H419(((ToNum(GetC(p_6332, "y", ref _ic6333[3398])) - 46D) / 42D), (-1D), 1D)))), ref _ic6333[3399]);
if (Truthy(GetC(I_5416, "down", ref _ic6333[3400]))) {
double dx_6334 = 0;
dx_6334 = (ToNum(GetC(e_6330, "clientX", ref _ic6333[3401])) - ToNum(GetC(GetC(I_5416, "down", ref _ic6333[3402]), "cx", ref _ic6333[3403])));
if (((!(Truthy(GetC(I_5416, "drag", ref _ic6333[3404]))) && !(Truthy(GetC(I_5416, "press", ref _ic6333[3405])))) && (System.Math.Abs(dx_6334) > 10D))) {
SetC(I_5416, "drag", (true ? V.True : V.False), ref _ic6333[3406]);
Call(GV("clearTimeout", ref _ic6333[3409]), V.Undef, GetC(I_5416, "ht", ref _ic6333[3408]));
SetC(I_5416, "spinTw", V.Null, ref _ic6333[3410]);
SetC(I_5416, "spin0", GetC(I_5416, "spinOff", ref _ic6333[3411]), ref _ic6333[3412]);
}
if (Truthy(GetC(I_5416, "drag", ref _ic6333[3413]))) {
SetC(I_5416, "spinOff", Add(GetC(I_5416, "spin0", ref _ic6333[3414]), ((V)(((dx_6334 / ToNum(GetC(GetC(p_6332, "r", ref _ic6333[3415]), "width", ref _ic6333[3416]))) * 360D)))), ref _ic6333[3417]);
}
}
return default;
}, 1, "", true));
InvokeC(wrap_5417, "addEventListener", ref _mc5426[753], ((V)("pointerleave")), Fn((V _arrowThis6341, int _argc6335, V _a6337, V _a6338, V _a6339, V _a6340, V[] _rest6336) => {
IC[] _ic6342 = _ic;
SetC(I_5416, "ptr", V.Null, ref _ic6342[3418]);
return default;
}, 0, "", true));
InvokeC(wrap_5417, "addEventListener", ref _mc5426[758], ((V)("pointerdown")), Fn((V _arrowThis6350, int _argc6343, V e_6349, V _a6346, V _a6347, V _a6348, V[] _rest6344) => {
MC[] _mc6354 = _mc;
IC[] _ic6353 = _ic;
V p_6351 = default;
V n_6352 = default;
try {
InvokeC(wrap_5417, "setPointerCapture", ref _mc6354[754], GetC(e_6349, "pointerId", ref _ic6353[3419]));
} catch (System.Exception _ex6355) {
V x_6356 = default;
x_6356 = Caught(_ex6355);

}
p_6351 = Call(loc_5419, V.Undef, e_6349);
n_6352 = InvokeC(GV("performance", ref _ic6353[3420]), "now", ref _mc6354[755]);
if (!SEqS(GetC(GetC(I_5416, "cur", ref _ic6353[3421]), "name", ref _ic6353[3422]), "idle")) {
Call(setState_53, V.Undef, I_5416, ((V)("idle")), n_6352);
}
SetC(I_5416, "down", Lit(ref _sh[169], _ln[169], GetC(e_6349, "clientX", ref _ic6353[3423]), GetC(p_6351, "x", ref _ic6353[3424]), GetC(p_6351, "y", ref _ic6353[3425])), ref _ic6353[3426]);
SetC(I_5416, "drag", (false ? V.True : V.False), ref _ic6353[3427]);
SetC(I_5416, "holdBroke", (false ? V.True : V.False), ref _ic6353[3428]);
Call(GV("clearTimeout", ref _ic6353[3431]), V.Undef, GetC(I_5416, "ht", ref _ic6353[3430]));
SetC(I_5416, "ht", Call(GV("setTimeout", ref _ic6353[3472]), V.Undef, Fn((V _arrowThis6379, int _argc6373, V _a6375, V _a6376, V _a6377, V _a6378, V[] _rest6374) => {
MC[] _mc6382 = _mc;
IC[] _ic6380 = _ic;
if (Truthy((GetC(I_5416, "down", ref _ic6380[3452]) is var _t6381 && !Truthy(_t6381) ? _t6381 : (!(Truthy(GetC(I_5416, "drag", ref _ic6380[3453]))) ? V.True : V.False)))) {
V rg_6366 = default;
V HF_6367 = default;
JsStrBuf hn_6368 = null;
SetC(I_5416, "press", (true ? V.True : V.False), ref _ic6380[3454]);
SetC(I_5416, "pressT", InvokeC(GV("performance", ref _ic6380[3455]), "now", ref _mc6382[757]), ref _ic6380[3456]);
rg_6366 = Call(region_56, V.Undef, I_5416, GetC(GetC(I_5416, "down", ref _ic6380[3457]), "x", ref _ic6380[3458]), GetC(GetC(I_5416, "down", ref _ic6380[3459]), "y", ref _ic6380[3460]));
HF_6367 = Lit(ref _sh[171], _ln[171], ((V)("cheekL")), ((V)("cheekR")), ((V)("head")), ((V)("head")), ((V)("head")), ((V)("sideR")), ((V)("sideL")), ((V)("sideR")));
hn_6368 = JsStrBuf.Local(JsStrBuf.Begin().S("hold_").V(rg_6366).End());
if (Truthy(((GetC(I_5416, "key", ref _ic6380[3461]) is var _t6383 && !Truthy(_t6383) ? _t6383 : (!(Truthy(GetK(STATES_46, ((V)(JsStrBuf.Begin().S(hn_6368.Str).S("@").V(GetC(I_5416, "key", ref _ic6380[3462])).End()))))) ? V.True : V.False)) is var _t6384 && !Truthy(_t6384) ? _t6384 : GetK(HF_6367, rg_6366)))) {
hn_6368.Set(JsStrBuf.Begin().S("hold_").V(GetK(HF_6367, rg_6366)).End());
}
if (Truthy((GetC(I_5416, "key", ref _ic6380[3463]) is var _t6385 && !Truthy(_t6385) ? _t6385 : GetK(STATES_46, ((V)(JsStrBuf.Begin().S(hn_6368.Str).S("@").V(GetC(I_5416, "key", ref _ic6380[3464])).End())))))) {
Call(setState_53, V.Undef, I_5416, ((V)(hn_6368.Str)), GetC(I_5416, "pressT", ref _ic6380[3465]));
SetC(I_5416, "holdOn", (true ? V.True : V.False), ref _ic6380[3466]);
SetC(I_5416, "prsAt", Arr(GetC(GetC(I_5416, "down", ref _ic6380[3467]), "x", ref _ic6380[3468]), GetC(GetC(I_5416, "down", ref _ic6380[3469]), "y", ref _ic6380[3470])), ref _ic6380[3471]);
}
}
return default;
}, 0, "", true), ((V)(170D))), ref _ic6353[3473]);
return default;
}, 1, "", true));
up_5420 = Fn((V _arrowThis6392, int _argc6386, V _a6388, V _a6389, V _a6390, V _a6391, V[] _rest6387) => {
MC[] _mc6395 = _mc;
IC[] _ic6394 = _ic;
V n_6393 = default;
if (!(Truthy(GetC(I_5416, "down", ref _ic6394[3474])))) {
return default;
}
Call(GV("clearTimeout", ref _ic6394[3477]), V.Undef, GetC(I_5416, "ht", ref _ic6394[3476]));
n_6393 = InvokeC(GV("performance", ref _ic6394[3478]), "now", ref _mc6395[759]);
if (Truthy(GetC(I_5416, "drag", ref _ic6394[3479]))) {
SetC(I_5416, "spinTw", Lit(ref _sh[172], _ln[172], GetC(I_5416, "spinOff", ref _ic6394[3480]), ((V)((Round((ToNum(GetC(I_5416, "spinOff", ref _ic6394[3481])) / 360D)) * 360D))), n_6393, ((V)(650D))), ref _ic6394[3482]);
} else {
if (Truthy((GetC(I_5416, "press", ref _ic6394[3483]) is var _t6396 && !Truthy(_t6396) ? _t6396 : GetC(I_5416, "holdBroke", ref _ic6394[3484])))) {
SetC(I_5416, "press", (false ? V.True : V.False), ref _ic6394[3485]);
SetC(I_5416, "holdBroke", (false ? V.True : V.False), ref _ic6394[3486]);
} else {
if (Truthy((GetC(I_5416, "press", ref _ic6394[3487]) is var _t6397 && !Truthy(_t6397) ? _t6397 : GetC(I_5416, "holdOn", ref _ic6394[3488])))) {
V st_6398 = default;
SetC(I_5416, "press", (false ? V.True : V.False), ref _ic6394[3489]);
SetC(I_5416, "holdOn", (false ? V.True : V.False), ref _ic6394[3490]);
st_6398 = ((GetC(I_5416, "key", ref _ic6394[3491]) is var _t6399 && !Truthy(_t6399) ? _t6399 : GetK(STATES_46, ((V)(JsStrBuf.Begin().V(GetC(GetC(I_5416, "cur", ref _ic6394[3492]), "name", ref _ic6394[3493])).S("@").V(GetC(I_5416, "key", ref _ic6394[3494])).End())))) is var _t6400 && Truthy(_t6400) ? _t6400 : GetK(STATES_46, GetC(GetC(I_5416, "cur", ref _ic6394[3495]), "name", ref _ic6394[3496])));
if (Truthy((st_6398 is var _t6401 && !Truthy(_t6401) ? _t6401 : GetC(st_6398, "hold", ref _ic6394[3497])))) {
SetC(I_5416, "prev", Lit(ref _sh[173], _ln[173], GetC(I_5416, "lastP", ref _ic6394[3498])), ref _ic6394[3499]);
SetC(I_5416, "bt0", n_6393, ref _ic6394[3500]);
SetC(I_5416, "bd", ((V)(160D)), ref _ic6394[3501]);
SetC(GetC(I_5416, "cur", ref _ic6394[3503]), "t0", ((V)((ToNum(n_6393) - ToNum(GetI(GetC(st_6398, "hold", ref _ic6394[3502]), 1))))), ref _ic6394[3504]);
InvokeC((GetC(st_6398, "ev", ref _ic6394[3507]) is var _t6412 && Truthy(_t6412) ? _t6412 : Arr()), "forEach", ref _mc6395[760], Fn((V _arrowThis6410, int _argc6402, V e_6408, V i_6409, V _a6406, V _a6407, V[] _rest6403) => {
IC[] _ic6411 = _ic;
if (Lt(GetI(e_6408, 0), GetI(GetC(st_6398, "hold", ref _ic6411[3505]), 1))) {
SetK(GetC(I_5416, "evF", ref _ic6411[3506]), i_6409, ((V)(1D)));
}
return default;
}, 2, "", true));
SetC(I_5416, "emL", NewObj(0).V, ref _ic6394[3508]);
}
} else {
if (Truthy(GetC(I_5416, "press", ref _ic6394[3509]))) {
V RS_6413 = default;
SetC(I_5416, "press", (false ? V.True : V.False), ref _ic6394[3510]);
RS_6413 = ((GetC(I_5416, "key", ref _ic6394[3511]) is var _t6414 && !Truthy(_t6414) ? _t6414 : GetK(REL_110, GetC(I_5416, "key", ref _ic6394[3512]))) is var _t6415 && Truthy(_t6415) ? _t6415 : RELEASE_47);
PushC(GetC(I_5416, "shots", ref _ic6394[3513]), ref _mc6395[761], Lit(ref _sh[174], _ln[174], RS_6413, n_6393));
InvokeC((GetC(RS_6413, "em", ref _ic6394[3514]) is var _t6424 && Truthy(_t6424) ? _t6424 : Arr()), "forEach", ref _mc6395[762], Fn((V _arrowThis6423, int _argc6416, V m_6422, V _a6419, V _a6420, V _a6421, V[] _rest6417) => {
return Call(emit_59, V.Undef, I_5416, GetI(m_6422, 0), GetI(m_6422, 1), GetI(m_6422, 2));
}, 1, "", true));
} else {
V nm_6425 = default;
nm_6425 = ((V)(JsStrBuf.Begin().S("poke_").V(Call(region_56, V.Undef, I_5416, GetC(GetC(I_5416, "down", ref _ic6394[3515]), "x", ref _ic6394[3516]), GetC(GetC(I_5416, "down", ref _ic6394[3517]), "y", ref _ic6394[3518]))).End()));
PushC(GetC(I_5416, "shots", ref _ic6394[3523]), ref _mc6395[763], Lit(ref _sh[175], _ln[175], DENT_52, n_6393, GetC(GetC(I_5416, "down", ref _ic6394[3519]), "x", ref _ic6394[3520]), GetC(GetC(I_5416, "down", ref _ic6394[3521]), "y", ref _ic6394[3522])));
if (Truthy(GetK(STATES_46, nm_6425))) {
V tp_6426 = default;
tp_6426 = GetC(GetK(STATES_46, nm_6425), "tap", ref _ic6394[3524]);
SetC(GetK(STATES_46, nm_6425), "tap", V.Null, ref _ic6394[3525]);
Call(setState_53, V.Undef, I_5416, nm_6425, n_6393);
SetC(GetK(STATES_46, nm_6425), "tap", tp_6426, ref _ic6394[3526]);
} else {
Call(poke_55, V.Undef, I_5416, GetC(GetC(I_5416, "down", ref _ic6394[3527]), "x", ref _ic6394[3528]), GetC(GetC(I_5416, "down", ref _ic6394[3529]), "y", ref _ic6394[3530]), n_6393);
}
}
}
}
}
SetC(I_5416, "down", V.Null, ref _ic6394[3531]);
SetC(I_5416, "drag", (false ? V.True : V.False), ref _ic6394[3532]);
return default;
}, 0, "", true);
InvokeC(wrap_5417, "addEventListener", ref _mc5426[764], ((V)("pointerup")), up_5420);
InvokeC(wrap_5417, "addEventListener", ref _mc5426[765], ((V)("pointercancel")), up_5420);
InvokeC(ALL_76, "add", ref _mc5426[766], I_5416);
Call(applyLook_97, V.Undef, I_5416);
Call(kick_81, V.Undef);
Call(tick_67, V.Undef, I_5416, now_5415, ((V)(0.016)));
return SetC(GetC(GV("window", ref _ic5421[3549]), "RiveRig", ref _ic5421[3550]), "_last", NewObj(7).Put("play", Fn((V _arrowThis6434, int _argc6427, V n_6433, V _a6430, V _a6431, V _a6432, V[] _rest6428) => {
MC[] _mc6436 = _mc;
IC[] _ic6435 = _ic;
return Call(setState_53, V.Undef, I_5416, n_6433, InvokeC(GV("performance", ref _ic6435[3533]), "now", ref _mc6436[767]));
}, 1, "play", true)).Put("ext", Fn((V _arrowThis6444, int _argc6437, V o_6443, V _a6440, V _a6441, V _a6442, V[] _rest6438) => {
IC[] _ic6445 = _ic;
SetC(I_5416, "ext", o_6443, ref _ic6445[3534]);
return default;
}, 1, "ext", true)).Put("light", Fn((V _arrowThis6453, int _argc6446, V L_6452, V _a6449, V _a6450, V _a6451, V[] _rest6447) => {
MC[] _mc6456 = _mc;
IC[] _ic6455 = _ic;
SetC(I_5416, "sceneL", (L_6452 is var _t6454 && Truthy(_t6454) ? _t6454 : V.Null), ref _ic6455[3535]);
Call(applyLook_97, V.Undef, I_5416);
Call(tick_67, V.Undef, I_5416, InvokeC(GV("performance", ref _ic6455[3536]), "now", ref _mc6456[768]), ((V)(0.016)));
return default;
}, 1, "light", true)).Put("destroy", Fn((V _arrowThis6463, int _argc6457, V _a6459, V _a6460, V _a6461, V _a6462, V[] _rest6458) => {
MC[] _mc6464 = _mc;
IC[] _ic6465 = _ic;
InvokeC(ALL_76, "delete", ref _mc6464[769], I_5416);
Call(GV("clearTimeout", ref _ic6465[3539]), V.Undef, GetC(I_5416, "ht", ref _ic6465[3538]));
SetC(host_5409, "innerHTML", ((V)("")), ref _ic6465[3540]);
return default;
}, 0, "destroy", true)).Put("_pose", Fn((V _arrowThis6474, int _argc6466, V name_6472, V t_6473, V _a6470, V _a6471, V[] _rest6467) => {
MC[] _mc6477 = _mc;
IC[] _ic6476 = _ic;
V n_6475 = default;
n_6475 = InvokeC(GV("performance", ref _ic6476[3541]), "now", ref _mc6477[770]);
SetC(I_5416, "cur", Lit(ref _sh[176], _ln[176], name_6472, ((V)((ToNum(n_6475) - ToNum(t_6473))))), ref _ic6476[3542]);
SetC(I_5416, "prev", V.Null, ref _ic6476[3543]);
SetC(I_5416, "shots", Arr(), ref _ic6476[3544]);
SetC(GetC(I_5416, "flw", ref _ic6476[3545]), "v", ((V)(0D)), ref _ic6476[3546]);
Call(tick_67, V.Undef, I_5416, n_6475, ((V)(0.016)));
return default;
}, 2, "_pose", true)).Getter("state", Fn((V _self6478, int _argc6479, V _a6481, V _a6482, V _a6483, V _a6484, V[] _rest6480) => {
IC[] _ic6485 = _ic;
if (_self6478.IsNullish) _self6478 = GlobalV;
return GetC(GetC(I_5416, "cur", ref _ic6485[3547]), "name", ref _ic6485[3548]);
return default;
}, 0, "state", false)).Put("_I", I_5416).V, ref _ic5421[3551]);
return default;
}, 3, "mount", false);
if (Truthy(GetC(GV("window", ref _ic6486[3552]), "RiveRig", ref _ic6486[3553]))) {
return default;
}
FAB_8 = V.Null;
NS_10 = ((V)("http://www.w3.org/2000/svg"));
D2R_11 = (System.Math.PI / 180D);
TAU_12 = (System.Math.PI * 2D);
clamp_13 = KnownFn(Fn((V _arrowThis6493, int _argc6487, V v_422, V a_420, V b_421, V _a6492, V[] _rest6488) => {
return ((V)(Max(ToNum(a_420), Min(ToNum(b_421), ToNum(v_422)))));
}, 3, "", true), 1);
r2_14 = KnownFn(Fn((V _arrowThis6500, int _argc6494, V n_424, V _a6497, V _a6498, V _a6499, V[] _rest6495) => {
return ((V)((Round((ToNum(n_424) * 100D)) / 100D)));
}, 1, "", true), 3);
lerp_15 = KnownFn(Fn((V _arrowThis6507, int _argc6501, V a_2453, V b_2454, V t_2455, V _a6506, V[] _rest6502) => {
return Add(a_2453, ((V)(((ToNum(b_2454) - ToNum(a_2453)) * ToNum(t_2455)))));
}, 3, "", true), 4);
SM_16 = KnownFn(Fn((V _arrowThis6514, int _argc6508, V x_418, V _a6511, V _a6512, V _a6513, V[] _rest6509) => {
x_418 = ((V)(H419(ToNum(x_418), 0D, 1D)));
return ((V)(((ToNum(x_418) * ToNum(x_418)) * (3D - (2D * ToNum(x_418))))));
return default;
}, 1, "", true), 2);
XBATH_OFF_17 = Lit(ref _sh[177], _ln[177], ((V)(1D)), ((V)(1D)), ((V)(1D)));
extOn_18 = Fn((V _arrowThis6522, int _argc6515, V n0_6521, V _a6518, V _a6519, V _a6520, V[] _rest6516) => {
MC[] _mc6525 = _mc;
V n_6523 = default;
n_6523 = GetI(InvokeC(((V)(ToStrS((n0_6521 is var _t6524 && Truthy(_t6524) ? _t6524 : ((V)("")))))), "split", ref _mc6525[771], ((V)("@"))), 0);
return ((!(!(Truthy(n_6523))) ? V.True : V.False) is var _t6530 && !Truthy(_t6530) ? _t6530 : ((InvokeC(NewRegExp(RX8, "^(poke|hold)(_|$)", ""), "test", ref _mc6525[772], n_6523) is var _t6527 && Truthy(_t6527) ? _t6527 : (InvokeC(NewRegExp(RX9, "^bath_", ""), "test", ref _mc6525[773], n_6523) is var _t6526 && !Truthy(_t6526) ? _t6526 : (!(Truthy(GetK(XBATH_OFF_17, n_6523))) ? V.True : V.False))) is var _t6529 && Truthy(_t6529) ? _t6529 : (InvokeC(NewRegExp(RX10, "^hf\\d+$", ""), "test", ref _mc6525[774], n_6523) is var _t6528 && !Truthy(_t6528) ? _t6528 : (!SEqS(n_6523, "hf3") ? V.True : V.False))));
return default;
}, 1, "", true);
noStrOf_19 = Fn((V _arrowThis6538, int _argc6531, V n_6537, V _a6534, V _a6535, V _a6536, V[] _rest6532) => {
return (!(Truthy(Call(extOn_18, V.Undef, n_6537))) ? V.True : V.False);
}, 1, "", true);
ARMX_20 = 0D;
JUMPY_21 = NewObj(0).V;
bez_22 = Fn((V _arrowThis6549, int _argc6539, V x1_6545, V y1_6546, V x2_6547, V y2_6548, V[] _rest6540) => {
double cx_6550 = 0;
double bx_6551 = 0;
double ax_6552 = 0;
double cy_6553 = 0;
double by_6554 = 0;
double ay_6555 = 0;
V X_6556 = default;
V dX_6557 = default;
V Y_6558 = default;
cx_6550 = (3D * ToNum(x1_6545));
bx_6551 = ((3D * (ToNum(x2_6547) - ToNum(x1_6545))) - cx_6550);
ax_6552 = ((1D - cx_6550) - bx_6551);
cy_6553 = (3D * ToNum(y1_6546));
by_6554 = ((3D * (ToNum(y2_6548) - ToNum(y1_6546))) - cy_6553);
ay_6555 = ((1D - cy_6553) - by_6554);
X_6556 = Fn((V _arrowThis6566, int _argc6559, V t_6565, V _a6562, V _a6563, V _a6564, V[] _rest6560) => {
return ((V)((((((ax_6552 * ToNum(t_6565)) + bx_6551) * ToNum(t_6565)) + cx_6550) * ToNum(t_6565))));
}, 1, "", true);
dX_6557 = Fn((V _arrowThis6574, int _argc6567, V t_6573, V _a6570, V _a6571, V _a6572, V[] _rest6568) => {
return ((V)((((((3D * ax_6552) * ToNum(t_6573)) + (2D * bx_6551)) * ToNum(t_6573)) + cx_6550)));
}, 1, "", true);
Y_6558 = Fn((V _arrowThis6582, int _argc6575, V t_6581, V _a6578, V _a6579, V _a6580, V[] _rest6576) => {
return ((V)((((((ay_6555 * ToNum(t_6581)) + by_6554) * ToNum(t_6581)) + cy_6553) * ToNum(t_6581))));
}, 1, "", true);
return Fn((V _arrowThis6590, int _argc6583, V x_6589, V _a6586, V _a6587, V _a6588, V[] _rest6584) => {
V t_6591 = default;
if (LeN(x_6589, 0D)) {
return ((V)(0D));
}
if (GeN(x_6589, 1D)) {
return ((V)(1D));
}
t_6591 = x_6589;
{
double i_6592 = 0;
i_6592 = 0D;
while (true) {
if (!((i_6592 < 8D))) break;
V d_6594 = default;
d_6594 = Call(dX_6557, V.Undef, t_6591);
if ((System.Math.Abs(ToNum(d_6594)) < 0.00001)) {
break;
}
t_6591 = ((V)(H419((ToNum(t_6591) - ((ToNum(Call(X_6556, V.Undef, t_6591)) - ToNum(x_6589)) / ToNum(d_6594))), 0D, 1D)));
i_6592++;
}
}
return Call(Y_6558, V.Undef, t_6591);
return default;
}, 1, "", true);
return default;
}, 4, "", true);
EZ_23 = Lit(ref _sh[178], _ln[178], Fn((V _arrowThis6602, int _argc6595, V x_6601, V _a6598, V _a6599, V _a6600, V[] _rest6596) => {
return x_6601;
}, 1, "l", true), Call(bez_22, V.Undef, ((V)(0.45)), ((V)(0D)), ((V)(0.55)), ((V)(1D))), Call(bez_22, V.Undef, ((V)(0.37)), ((V)(0D)), ((V)(0.63)), ((V)(1D))), Fn((V _arrowThis6610, int _argc6603, V x_6609, V _a6606, V _a6607, V _a6608, V[] _rest6604) => {
return ((V)((1D - Pow((1D - ToNum(x_6609)), 2.4))));
}, 1, "o", true), Fn((V _arrowThis6618, int _argc6611, V x_6617, V _a6614, V _a6615, V _a6616, V[] _rest6612) => {
return ((V)(Pow(ToNum(x_6617), 2.2)));
}, 1, "i", true), Call(bez_22, V.Undef, ((V)(0.34)), ((V)(1.45)), ((V)(0.64)), ((V)(1D))));
kv_24 = Fn((V _arrowThis6627, int _argc6619, V K_6625, V t_6626, V _a6623, V _a6624, V[] _rest6620) => {
if (Le(t_6626, GetI(GetI(K_6625, 0), 0))) {
return GetI(GetI(K_6625, 0), 1);
}
{
double i_6628 = 0;
i_6628 = 1D;
while (true) {
if (!(Lt(((V)(i_6628)), GetLen(K_6625)))) break;
V b_6630 = default;
b_6630 = GetIdx(K_6625, i_6628);
if (Le(t_6626, GetI(b_6630, 0))) {
V a_6631 = default;
a_6631 = GetIdx(K_6625, (i_6628 - 1D));
return Add(GetI(a_6631, 1), ((V)(((ToNum(GetI(b_6630, 1)) - ToNum(GetI(a_6631, 1))) * ToNum(InvokeK(EZ_23, (GetI(b_6630, 2) is var _t6632 && Truthy(_t6632) ? _t6632 : ((V)("io"))), ((V)(((ToNum(t_6626) - ToNum(GetI(a_6631, 0))) / Max(1D, (ToNum(GetI(b_6630, 0)) - ToNum(GetI(a_6631, 0)))))))))))));
}
i_6628++;
}
}
return GetI(GetIdx(K_6625, (ToNum(GetLen(K_6625)) - 1D)), 1);
return default;
}, 2, "", true);
Fol_25 = ClassOf(Fn((V _self6633, int _argc6634, V v_6640, V w_6641, V z_6642, V _a6639, V[] _rest6635) => {
IC[] _ic6644 = _ic;
if (_self6633.IsNullish) _self6633 = GlobalV;
SetC(_self6633, "v", (v_6640 is var _t6643 && Truthy(_t6643) ? _t6643 : ((V)(0D))), ref _ic6644[3554]);
SetC(_self6633, "d", ((V)(0D)), ref _ic6644[3555]);
SetC(_self6633, "w", w_6641, ref _ic6644[3556]);
SetC(_self6633, "z", (z_6642.IsNullish ? ((V)(1D)) : z_6642), ref _ic6644[3557]);
return default;
}, 3, "Fol", false)).Method("step", Fn((V _self6645, int _argc6646, V t_6652, V dt_6653, V _a6650, V _a6651, V[] _rest6647) => {
IC[] _ic6658 = _ic;
double n_6654 = 0;
double h_6655 = 0;
if (_self6645.IsNullish) _self6645 = GlobalV;
n_6654 = Max(1D, System.Math.Ceiling((ToNum(dt_6653) / 0.006)));
h_6655 = (ToNum(dt_6653) / n_6654);
{
double i_6656 = 0;
i_6656 = 0D;
while (true) {
if (!((i_6656 < n_6654))) break;
OpSetC(_self6645, "d", 0, ((V)(((((ToNum(GetC(_self6645, "w", ref _ic6658[3558])) * ToNum(GetC(_self6645, "w", ref _ic6658[3559]))) * (ToNum(t_6652) - ToNum(GetC(_self6645, "v", ref _ic6658[3560])))) - (((2D * ToNum(GetC(_self6645, "z", ref _ic6658[3561]))) * ToNum(GetC(_self6645, "w", ref _ic6658[3562]))) * ToNum(GetC(_self6645, "d", ref _ic6658[3563])))) * h_6655))), ref _ic6658[3564]);
OpSetC(_self6645, "v", 0, ((V)((ToNum(GetC(_self6645, "d", ref _ic6658[3565])) * h_6655))), ref _ic6658[3566]);
i_6656++;
}
}
return GetC(_self6645, "v", ref _ic6658[3567]);
return default;
}, 2, "step", false)).V;
ellS_27 = Fn((V _arrowThis6671, int _argc6659, V cx_6665, V cy_6666, V rx_6667, V ry_6668, V[] _rest6660) => {
MC[] _mc6697 = _mc;
double k_6672 = 0;
double c_6673 = 0;
double s_6674 = 0;
V P_6675 = default;
V @out_6676 = default;
V rot_6669 = default;
V n_6670 = default;
rot_6669 = (_argc6659 > 4 ? _rest6660[0] : V.Undef);
n_6670 = (_argc6659 > 5 ? _rest6660[1] : V.Undef);
n_6670 = (n_6670 is var _t6677 && Truthy(_t6677) ? _t6677 : ((V)(8D)));
k_6672 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6670)))));
c_6673 = FdLibm.Cos((ToNum((rot_6669 is var _t6678 && Truthy(_t6678) ? _t6678 : ((V)(0D)))) * D2R_11));
s_6674 = FdLibm.Sin((ToNum((rot_6669 is var _t6679 && Truthy(_t6679) ? _t6679 : ((V)(0D)))) * D2R_11));
P_6675 = FnTup((V _arrowThis6688, int _argc6680, V x_6686, V y_6687, V _a6684, V _a6685, V[] _rest6681) => {
return new Tup(((V)((ToNum(Add(cx_6665, ((V)((ToNum(x_6686) * c_6673))))) - (ToNum(y_6687) * s_6674)))), Add(Add(cy_6666, ((V)((ToNum(x_6686) * s_6674)))), ((V)((ToNum(y_6687) * c_6673)))));
}, 2, "", true);
@out_6676 = Arr(Lit(ref _sh[179], _ln[179], ((V)("M")), Arr(Call(P_6675, V.Undef, rx_6667, ((V)(0D))))));
{
double i_6689 = 0;
i_6689 = 0D;
while (true) {
if (!(Lt(((V)(i_6689)), n_6670))) break;
double a0_6691 = 0;
double a1_6692 = 0;
double c0_6693 = 0;
double s0_6694 = 0;
double c1_6695 = 0;
double s1_6696 = 0;
a0_6691 = ((i_6689 / ToNum(n_6670)) * TAU_12);
a1_6692 = (((i_6689 + 1D) / ToNum(n_6670)) * TAU_12);
c0_6693 = FdLibm.Cos(a0_6691);
s0_6694 = FdLibm.Sin(a0_6691);
c1_6695 = FdLibm.Cos(a1_6692);
s1_6696 = FdLibm.Sin(a1_6692);
PushC(@out_6676, ref _mc6697[775], Lit(ref _sh[180], _ln[180], ((V)("C")), Arr(Call(P_6675, V.Undef, ((V)((ToNum(rx_6667) * (c0_6693 - (k_6672 * s0_6694))))), ((V)((ToNum(ry_6668) * (s0_6694 + (k_6672 * c0_6693)))))), Call(P_6675, V.Undef, ((V)((ToNum(rx_6667) * (c1_6695 + (k_6672 * s1_6696))))), ((V)((ToNum(ry_6668) * (s1_6696 - (k_6672 * c1_6695)))))), Call(P_6675, V.Undef, ((V)((ToNum(rx_6667) * c1_6695))), ((V)((ToNum(ry_6668) * s1_6696)))))));
i_6689++;
}
}
PushC(@out_6676, ref _mc6697[776], Lit(ref _sh[181], _ln[181], ((V)("Z"))));
return @out_6676;
return default;
}, 6, "", true);
ELB_28 = Arr();
ellS1_29 = Fn((V _arrowThis6710, int _argc6698, V cx_6704, V cy_6705, V rx_6706, V ry_6707, V[] _rest6699) => {
MC[] _mc6720 = _mc;
IC[] _ic6723 = _ic;
V B_6711 = default;
double k_6712 = 0;
double c_6713 = 0;
double s_6714 = 0;
double y0_6715 = 0;
V q_6716 = default;
V rot_6708 = default;
V n_6709 = default;
rot_6708 = (_argc6698 > 4 ? _rest6699[0] : V.Undef);
n_6709 = (_argc6698 > 5 ? _rest6699[1] : V.Undef);
n_6709 = (n_6709 is var _t6717 && Truthy(_t6717) ? _t6717 : ((V)(8D)));
B_6711 = GetK(ELB_28, n_6709);
if (!(Truthy(B_6711))) {
B_6711 = Arr(Lit(ref _sh[182], _ln[182], ((V)("M")), Arr(Arr(((V)(0D)), ((V)(0D))))));
{
double i_6718 = 0;
i_6718 = 0D;
while (true) {
if (!(Lt(((V)(i_6718)), n_6709))) break;
PushC(B_6711, ref _mc6720[777], Lit(ref _sh[183], _ln[183], ((V)("C")), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D))))));
i_6718++;
}
}
PushC(B_6711, ref _mc6720[778], Lit(ref _sh[184], _ln[184], ((V)("Z"))));
SetK(ELB_28, n_6709, B_6711);
}
k_6712 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6709)))));
c_6713 = FdLibm.Cos((ToNum((rot_6708 is var _t6721 && Truthy(_t6721) ? _t6721 : ((V)(0D)))) * D2R_11));
s_6714 = FdLibm.Sin((ToNum((rot_6708 is var _t6722 && Truthy(_t6722) ? _t6722 : ((V)(0D)))) * D2R_11));
y0_6715 = 0D;
q_6716 = GetI(GetC(GetI(B_6711, 0), "p", ref _ic6723[3568]), 0);
SetIdx(q_6716, 0D, ((V)((ToNum(Add(cx_6704, ((V)((ToNum(rx_6706) * c_6713))))) - (y0_6715 * s_6714)))));
SetIdx(q_6716, 1D, Add(Add(cy_6705, ((V)((ToNum(rx_6706) * s_6714)))), ((V)((y0_6715 * c_6713)))));
{
double i_6724 = 0;
i_6724 = 0D;
while (true) {
if (!(Lt(((V)(i_6724)), n_6709))) break;
double a0_6726 = 0;
double a1_6727 = 0;
double c0_6728 = 0;
double s0_6729 = 0;
double c1_6730 = 0;
double s1_6731 = 0;
V p_6732 = default;
double x1_6733 = 0;
double y1_6734 = 0;
double x2_6735 = 0;
double y2_6736 = 0;
double x3_6737 = 0;
double y3_6738 = 0;
a0_6726 = ((i_6724 / ToNum(n_6709)) * TAU_12);
a1_6727 = (((i_6724 + 1D) / ToNum(n_6709)) * TAU_12);
c0_6728 = FdLibm.Cos(a0_6726);
s0_6729 = FdLibm.Sin(a0_6726);
c1_6730 = FdLibm.Cos(a1_6727);
s1_6731 = FdLibm.Sin(a1_6727);
p_6732 = GetC(GetIdx(B_6711, (i_6724 + 1D)), "p", ref _ic6723[3569]);
x1_6733 = (ToNum(rx_6706) * (c0_6728 - (k_6712 * s0_6729)));
y1_6734 = (ToNum(ry_6707) * (s0_6729 + (k_6712 * c0_6728)));
x2_6735 = (ToNum(rx_6706) * (c1_6730 + (k_6712 * s1_6731)));
y2_6736 = (ToNum(ry_6707) * (s1_6731 - (k_6712 * c1_6730)));
x3_6737 = (ToNum(rx_6706) * c1_6730);
y3_6738 = (ToNum(ry_6707) * s1_6731);
q_6716 = GetI(p_6732, 0);
SetIdx(q_6716, 0D, ((V)((ToNum(Add(cx_6704, ((V)((x1_6733 * c_6713))))) - (y1_6734 * s_6714)))));
SetIdx(q_6716, 1D, Add(Add(cy_6705, ((V)((x1_6733 * s_6714)))), ((V)((y1_6734 * c_6713)))));
q_6716 = GetI(p_6732, 1);
SetIdx(q_6716, 0D, ((V)((ToNum(Add(cx_6704, ((V)((x2_6735 * c_6713))))) - (y2_6736 * s_6714)))));
SetIdx(q_6716, 1D, Add(Add(cy_6705, ((V)((x2_6735 * s_6714)))), ((V)((y2_6736 * c_6713)))));
q_6716 = GetI(p_6732, 2);
SetIdx(q_6716, 0D, ((V)((ToNum(Add(cx_6704, ((V)((x3_6737 * c_6713))))) - (y3_6738 * s_6714)))));
SetIdx(q_6716, 1D, Add(Add(cy_6705, ((V)((x3_6737 * s_6714)))), ((V)((y3_6738 * c_6713)))));
i_6724++;
}
}
return B_6711;
return default;
}, 6, "", true);
furRing_30 = Fn((V _arrowThis6747, int _argc6739, V d_6745, V E_6746, V _a6743, V _a6744, V[] _rest6740) => {
MC[] _mc6764 = _mc;
IC[] _ic6774 = _ic;
V n_6748 = default;
V cx_6749 = default;
V cy_6750 = default;
V rx_6751 = default;
V ry0_6752 = default;
V ry_6753 = default;
V v_6754 = default;
V pol_6755 = default;
V V_6756 = default;
V Pk_6757 = default;
V p0_6758 = default;
V wrap_6759 = default;
V Vs_6760 = default;
V vfn_6761 = default;
V T_6762 = default;
V T2_6763 = default;
n_6748 = GetLen((InvokeC(d_6745, "match", ref _mc6764[779], NewRegExp(RX11, "Q", "g")) is var _t6765 && Truthy(_t6765) ? _t6765 : Arr()));
if (Truthy(((LtN(n_6748, 8D) ? V.True : V.False) is var _t6766 && Truthy(_t6766) ? _t6766 : InvokeC(NewRegExp(RX13, "[CLAHVS]", "i"), "test", ref _mc6764[781], InvokeC(d_6745, "replace", ref _mc6764[780], NewRegExp(RX12, "[MQZ]", "g"), ((V)(""))))))) {
return V.Null;
}
{ V _t6767 = E_6746;
{ V _t6768 = ListOf(_t6767);
{ V _t6769 = GetIdx(_t6768, 0D);
cx_6749 = _t6769; }
{ V _t6770 = GetIdx(_t6768, 1D);
cy_6750 = _t6770; }
{ V _t6771 = GetIdx(_t6768, 2D);
rx_6751 = _t6771; }
{ V _t6772 = GetIdx(_t6768, 3D);
ry0_6752 = _t6772; }
} }
ry_6753 = (ry0_6752 is var _t6773 && Truthy(_t6773) ? _t6773 : rx_6751);
v_6754 = InvokeC((InvokeC(d_6745, "match", ref _mc6764[782], NewRegExp(RX14, "-?\\d+\\.?\\d*", "g")) is var _t6775 && Truthy(_t6775) ? _t6775 : Arr()), "map", ref _mc6764[783], GV("Number", ref _ic6774[3570]));
pol_6755 = FnTup((V _arrowThis6784, int _argc6776, V x_6782, V y_6783, V _a6780, V _a6781, V[] _rest6777) => {
return new Tup(((V)(FdLibm.Atan2(((ToNum(x_6782) - ToNum(cx_6749)) / ToNum(rx_6751)), ((-(ToNum(y_6783) - ToNum(cy_6750))) / ToNum(ry_6753))))), ((V)(Hypot(((ToNum(x_6782) - ToNum(cx_6749)) / ToNum(rx_6751)), ((ToNum(y_6783) - ToNum(cy_6750)) / ToNum(ry_6753))))));
}, 2, "", true);
V_6756 = Arr();
Pk_6757 = Arr();
p0_6758 = Arr(GetI(v_6754, 0), GetI(v_6754, 1));
{
double k_6785 = 0;
k_6785 = 2D;
while (true) {
if (!(Lt(((V)((k_6785 + 3D))), GetLen(v_6754)))) break;
Tup c_6787 = default;
V p1_6788 = default;
V best_6789 = default;
c_6787 = new Tup(GetIdx(v_6754, k_6785), GetIdx(v_6754, (k_6785 + 1D)));
p1_6788 = Arr(GetIdx(v_6754, (k_6785 + 2D)), GetIdx(v_6754, (k_6785 + 3D)));
PushC(V_6756, ref _mc6764[784], Call(pol_6755, V.Undef, GetI(p0_6758, 0), GetI(p0_6758, 1)));
best_6789 = V.Null;
{
double i_6790 = 0;
i_6790 = 1D;
while (true) {
if (!((i_6790 < 20D))) break;
double t_6792 = 0;
double u_6793 = 0;
V q_6794 = default;
t_6792 = (i_6790 / 20D);
u_6793 = (1D - t_6792);
q_6794 = Call(pol_6755, V.Undef, ((V)(((((u_6793 * u_6793) * ToNum(GetI(p0_6758, 0))) + (((2D * u_6793) * t_6792) * ToNum(c_6787.Get(0)))) + ((t_6792 * t_6792) * ToNum(GetI(p1_6788, 0)))))), ((V)(((((u_6793 * u_6793) * ToNum(GetI(p0_6758, 1))) + (((2D * u_6793) * t_6792) * ToNum(c_6787.Get(1)))) + ((t_6792 * t_6792) * ToNum(GetI(p1_6788, 1)))))));
if ((!(Truthy(best_6789)) || Gt(GetI(q_6794, 1), GetI(best_6789, 1)))) {
best_6789 = q_6794;
}
i_6790++;
}
}
PushC(Pk_6757, ref _mc6764[785], best_6789);
p0_6758 = p1_6788;
k_6785 = (k_6785 + 4D);
}
}
wrap_6759 = Fn((V _arrowThis6802, int _argc6795, V a_6801, V _a6798, V _a6799, V _a6800, V[] _rest6796) => {
return ((V)(FdLibm.Atan2(FdLibm.Sin(ToNum(a_6801)), FdLibm.Cos(ToNum(a_6801)))));
}, 1, "", true);
Vs_6760 = InvokeC(InvokeC(V_6756, "slice", ref _mc6764[786]), "sort", ref _mc6764[787], Fn((V _arrowThis6811, int _argc6803, V a_6809, V b_6810, V _a6807, V _a6808, V[] _rest6804) => {
return ((V)((ToNum(GetI(a_6809, 0)) - ToNum(GetI(b_6810, 0)))));
}, 2, "", true));
vfn_6761 = Fn((V _arrowThis6819, int _argc6812, V th_6818, V _a6815, V _a6816, V _a6817, V[] _rest6813) => {
th_6818 = ((V)(H6820(ToNum(th_6818))));
{
double i_6821 = 0;
i_6821 = 0D;
while (true) {
if (!(Lt(((V)(i_6821)), GetLen(Vs_6760)))) break;
V a_6823 = default;
V b_6824 = default;
double span_6825 = 0;
double o_6826 = 0;
a_6823 = GetIdx(Vs_6760, i_6821);
b_6824 = GetIdx(Vs_6760, ((i_6821 + 1D) % ToNum(GetLen(Vs_6760))));
span_6825 = H6820((ToNum(GetI(b_6824, 0)) - ToNum(GetI(a_6823, 0))));
if ((span_6825 <= 0D)) {
span_6825 = (span_6825 + TAU_12);
}
o_6826 = H6820((ToNum(th_6818) - ToNum(GetI(a_6823, 0))));
if ((o_6826 < 0D)) {
o_6826 = (o_6826 + TAU_12);
}
if ((o_6826 <= span_6825)) {
return Add(GetI(a_6823, 1), ((V)((((ToNum(GetI(b_6824, 1)) - ToNum(GetI(a_6823, 1))) * o_6826) / span_6825))));
}
i_6821++;
}
}
return GetI(GetI(Vs_6760, 0), 1);
return default;
}, 1, "", true);
T_6762 = InvokeC(Pk_6757, "map", ref _mc6764[788], Fn((V _arrowThis6835, int _argc6827, V q_6833, V i_6834, V _a6831, V _a6832, V[] _rest6828) => {
V pv_6836 = default;
V nx_6837 = default;
double dl_6838 = 0;
double vv_6839 = 0;
double lo_6840 = 0;
V hi_6841 = default;
double r_6842 = 0;
pv_6836 = GetIdx(Pk_6757, (ToNum(Add(((V)((ToNum(i_6834) - 1D))), n_6748)) % ToNum(n_6748)));
nx_6837 = GetIdx(Pk_6757, (ToNum(Add(i_6834, ((V)(1D)))) % ToNum(n_6748)));
dl_6838 = ((System.Math.Abs(H6820((ToNum(GetI(q_6833, 0)) - ToNum(GetI(pv_6836, 0))))) + System.Math.Abs(H6820((ToNum(GetI(nx_6837, 0)) - ToNum(GetI(q_6833, 0)))))) / 4D);
vv_6839 = (ToNum(Add(Call(vfn_6761, V.Undef, ((V)((ToNum(GetI(q_6833, 0)) - dl_6838)))), Call(vfn_6761, V.Undef, Add(GetI(q_6833, 0), ((V)(dl_6838)))))) / 2D);
lo_6840 = 0.001;
hi_6841 = GetI(q_6833, 1);
{
double it_6843 = 0;
it_6843 = 0D;
while (true) {
if (!((it_6843 < 40D))) break;
double r_6845 = 0;
double D0_6846 = 0;
double f_6847 = 0;
r_6845 = (ToNum(Add(((V)(lo_6840)), hi_6841)) / 2D);
D0_6846 = (ToNum(GetI(q_6833, 1)) - r_6845);
f_6847 = (((D0_6846 * FdLibm.Cos(dl_6838)) + System.Math.Sqrt(Max(0D, ((r_6845 * r_6845) - (((D0_6846 * D0_6846) * FdLibm.Sin(dl_6838)) * FdLibm.Sin(dl_6838)))))) - vv_6839);
if ((f_6847 > 0D)) {
hi_6841 = ((V)(r_6845));
} else {
lo_6840 = r_6845;
}
it_6843++;
}
}
r_6842 = (ToNum(Add(((V)(lo_6840)), hi_6841)) / 2D);
return Lit(ref _sh[185], _ln[185], GetI(q_6833, 0), ((V)((ToNum(GetI(q_6833, 1)) - r_6842))), ((V)(r_6842)));
return default;
}, 2, "", true));
T2_6763 = InvokeC(T_6762, "map", ref _mc6764[789], Fn((V _arrowThis6856, int _argc6848, V t_6854, V i_6855, V _a6852, V _a6853, V[] _rest6849) => {
IC[] _ic6858 = _ic;
V u_6857 = default;
u_6857 = GetIdx(T_6762, (ToNum(Add(i_6855, ((V)(1D)))) % ToNum(n_6748)));
return Lit(ref _sh[186], _ln[186], Add(GetC(t_6854, "th", ref _ic6858[3571]), ((V)((H6820((ToNum(GetC(u_6857, "th", ref _ic6858[3572])) - ToNum(GetC(t_6854, "th", ref _ic6858[3573])))) / 2D)))), ((V)((ToNum(Add(GetC(t_6854, "D", ref _ic6858[3574]), GetC(u_6857, "D", ref _ic6858[3575]))) / 2D))), ((V)((ToNum(Add(GetC(t_6854, "r", ref _ic6858[3576]), GetC(u_6857, "r", ref _ic6858[3577]))) / 2D))));
return default;
}, 2, "", true));
return Lit(ref _sh[187], _ln[187], Arr(Arr(((V)((System.Math.PI / 2D))), T_6762), Arr(((V)(0D)), T_6762), Arr(((V)((System.Math.PI / 4D))), T2_6763), Arr(((V)(((3D * System.Math.PI) / 4D))), T2_6763)), cx_6749, cy_6750, rx_6751, ry_6753, vfn_6761, n_6748);
return default;
}, 2, "", true);
furPts_31 = Fn((V _arrowThis6867, int _argc6859, V F_6865, V yaw_6866, V _a6863, V _a6864, V[] _rest6860) => {
MC[] _mc6898 = _mc;
IC[] _ic6897 = _ic;
double M_6868 = 0;
V @out_6869 = default;
V C_6870 = default;
M_6868 = 168D;
@out_6869 = Arr();
C_6870 = Arr();
InvokeC(GetC(F_6865, "R", ref _ic6897[3583]), "forEach", ref _mc6898[792], Fn((V _arrowThis6882, int _argc6871, V _a6873, V _a6874, V _a6875, V _a6876, V[] _rest6872) => {
MC[] _mc6896 = _mc;
double xs_6883 = 0;
V l0_6879 = default;
V T_6881 = default;
{ V _t6877 = ListOf(_a6873);
{ V _t6878 = GetIdx(_t6877, 0D);
l0_6879 = _t6878; }
{ V _t6880 = GetIdx(_t6877, 1D);
T_6881 = _t6880; }
}
xs_6883 = FdLibm.Sin(ToNum(Add(l0_6879, yaw_6866)));
InvokeC(T_6881, "forEach", ref _mc6896[791], Fn((V _arrowThis6891, int _argc6884, V t_6890, V _a6887, V _a6888, V _a6889, V[] _rest6885) => {
MC[] _mc6895 = _mc;
IC[] _ic6894 = _ic;
double x_6892 = 0;
double y_6893 = 0;
x_6892 = ((FdLibm.Sin(ToNum(GetC(t_6890, "th", ref _ic6894[3578]))) * ToNum(GetC(t_6890, "D", ref _ic6894[3579]))) * xs_6883);
y_6893 = (FdLibm.Cos(ToNum(GetC(t_6890, "th", ref _ic6894[3580]))) * ToNum(GetC(t_6890, "D", ref _ic6894[3581])));
PushC(C_6870, ref _mc6895[790], Lit(ref _sh[188], _ln[188], ((V)(Hypot(x_6892, y_6893))), ((V)(FdLibm.Atan2(x_6892, y_6893))), GetC(t_6890, "r", ref _ic6894[3582])));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
{
double i_6899 = 0;
i_6899 = 0D;
while (true) {
if (!((i_6899 < M_6868))) break;
double th_6901 = 0;
double rho_6902 = 0;
th_6901 = ((i_6899 / M_6868) * TAU_12);
rho_6902 = (ToNum(InvokeC(F_6865, "vfn", ref _mc6898[793], ((V)(th_6901)))) * 0.995);
{
foreach (V _k6903 in new JsIter(C_6870)) {
V q_6904 = default;
q_6904 = _k6903;
double dl_6905 = 0;
double sn_6906 = 0;
dl_6905 = (th_6901 - ToNum(GetC(q_6904, "ph", ref _ic6897[3584])));
sn_6906 = (ToNum(GetC(q_6904, "s", ref _ic6897[3585])) * FdLibm.Sin(dl_6905));
if ((Lt(((V)(System.Math.Abs(sn_6906))), GetC(q_6904, "r", ref _ic6897[3586])) && (FdLibm.Cos(dl_6905) > 0D))) {
double e_6907 = 0;
e_6907 = ((ToNum(GetC(q_6904, "s", ref _ic6897[3587])) * FdLibm.Cos(dl_6905)) + System.Math.Sqrt(((ToNum(GetC(q_6904, "r", ref _ic6897[3588])) * ToNum(GetC(q_6904, "r", ref _ic6897[3589]))) - (sn_6906 * sn_6906))));
if ((e_6907 > rho_6902)) {
rho_6902 = e_6907;
}
}
}
}
PushC(@out_6869, ref _mc6898[794], Arr(Add(GetC(F_6865, "cx", ref _ic6897[3590]), ((V)(((ToNum(GetC(F_6865, "rx", ref _ic6897[3591])) * rho_6902) * FdLibm.Sin(th_6901))))), ((V)((ToNum(GetC(F_6865, "cy", ref _ic6897[3592])) - ((ToNum(GetC(F_6865, "ry", ref _ic6897[3593])) * rho_6902) * FdLibm.Cos(th_6901)))))));
i_6899++;
}
}
return @out_6869;
return default;
}, 2, "", true);
toD_32 = Fn((V _arrowThis6916, int _argc6908, V segs_6914, V F_6915, V _a6912, V _a6913, V[] _rest6909) => {
IC[] _ic6920 = _ic;
JsStrBuf s_6917 = null;
s_6917 = JsStrBuf.Local("");
{
foreach (V _k6918 in new JsIter(segs_6914)) {
V g_6919 = default;
g_6919 = _k6918;
if (SEqS(GetC(g_6919, "c", ref _ic6920[3594]), "Z")) {
s_6917.S("Z");
continue;
}
s_6917.V(GetC(g_6919, "c", ref _ic6920[3595]));
{
foreach (V _k6921 in new JsIter(GetC(g_6919, "p", ref _ic6920[3596]))) {
V p_6922 = default;
p_6922 = _k6921;
Tup q_6923 = default;
q_6923 = CallT(F_6915, V.Undef, GetI(p_6922, 0), GetI(p_6922, 1));
s_6917.N(H423(ToNum(q_6923.Get(0)))).S(" ").N(H423(ToNum(q_6923.Get(1)))).S(" ");
}
}
}
}
return ((V)(s_6917.Str));
return default;
}, 2, "", true);
smoothD_33 = Fn((V _arrowThis6931, int _argc6924, V P_6930, V _a6927, V _a6928, V _a6929, V[] _rest6925) => {
JsStrBuf s_6932 = null;
s_6932 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H423(ToNum(GetI(GetI(P_6930, 0), 0)))).S(" ").N(H423(ToNum(GetI(GetI(P_6930, 0), 1)))).End());
{
double i_6933 = 0;
i_6933 = 0D;
while (true) {
if (!((i_6933 < (ToNum(GetLen(P_6930)) - 1D)))) break;
V p0_6935 = default;
V p1_6936 = default;
V p2_6937 = default;
V p3_6938 = default;
p0_6935 = (GetIdx(P_6930, (i_6933 - 1D)) is var _t6939 && Truthy(_t6939) ? _t6939 : GetIdx(P_6930, i_6933));
p1_6936 = GetIdx(P_6930, i_6933);
p2_6937 = GetIdx(P_6930, (i_6933 + 1D));
p3_6938 = (GetIdx(P_6930, (i_6933 + 2D)) is var _t6940 && Truthy(_t6940) ? _t6940 : p2_6937);
s_6932.S(" C").N(H423(ToNum(Add(GetI(p1_6936, 0), ((V)(((ToNum(GetI(p2_6937, 0)) - ToNum(GetI(p0_6935, 0))) / 6D))))))).S(" ").N(H423(ToNum(Add(GetI(p1_6936, 1), ((V)(((ToNum(GetI(p2_6937, 1)) - ToNum(GetI(p0_6935, 1))) / 6D))))))).S(" ").N(H423((ToNum(GetI(p2_6937, 0)) - ((ToNum(GetI(p3_6938, 0)) - ToNum(GetI(p1_6936, 0))) / 6D)))).S(" ").N(H423((ToNum(GetI(p2_6937, 1)) - ((ToNum(GetI(p3_6938, 1)) - ToNum(GetI(p1_6936, 1))) / 6D)))).S(" ").N(H423(ToNum(GetI(p2_6937, 0)))).S(" ").N(H423(ToNum(GetI(p2_6937, 1))));
i_6933++;
}
}
return ((V)(s_6932.Str));
return default;
}, 1, "", true);
flat_34 = Fn((V _arrowThis6949, int _argc6941, V segs_6947, V n_6948, V _a6945, V _a6946, V[] _rest6942) => {
MC[] _mc6955 = _mc;
IC[] _ic6954 = _ic;
V @out_6950 = default;
V p_6951 = default;
@out_6950 = Arr();
p_6951 = V.Null;
{
foreach (V _k6952 in new JsIter(segs_6947)) {
V g_6953 = default;
g_6953 = _k6952;
if ((SEqS(GetC(g_6953, "c", ref _ic6954[3597]), "M") || SEqS(GetC(g_6953, "c", ref _ic6954[3598]), "L"))) {
p_6951 = GetI(GetC(g_6953, "p", ref _ic6954[3599]), 0);
PushC(@out_6950, ref _mc6955[795], p_6951);
} else {
if (SEqS(GetC(g_6953, "c", ref _ic6954[3600]), "Q")) {
V a_6956 = default;
V b_6957 = default;
{ V _t6958 = GetC(g_6953, "p", ref _ic6954[3601]);
{ V _t6959 = ListOf(_t6958);
{ V _t6960 = GetIdx(_t6959, 0D);
a_6956 = _t6960; }
{ V _t6961 = GetIdx(_t6959, 1D);
b_6957 = _t6961; }
} }
{
double i_6962 = 0;
i_6962 = 1D;
while (true) {
if (!(Le(((V)(i_6962)), n_6948))) break;
double t_6964 = 0;
double m_6965 = 0;
t_6964 = (i_6962 / ToNum(n_6948));
m_6965 = (1D - t_6964);
PushC(@out_6950, ref _mc6955[796], Arr(((V)(((((m_6965 * m_6965) * ToNum(GetI(p_6951, 0))) + (((2D * m_6965) * t_6964) * ToNum(GetI(a_6956, 0)))) + ((t_6964 * t_6964) * ToNum(GetI(b_6957, 0)))))), ((V)(((((m_6965 * m_6965) * ToNum(GetI(p_6951, 1))) + (((2D * m_6965) * t_6964) * ToNum(GetI(a_6956, 1)))) + ((t_6964 * t_6964) * ToNum(GetI(b_6957, 1))))))));
i_6962++;
}
}
p_6951 = b_6957;
} else {
if (SEqS(GetC(g_6953, "c", ref _ic6954[3602]), "C")) {
V a_6966 = default;
V b_6967 = default;
V c_6968 = default;
{ V _t6969 = GetC(g_6953, "p", ref _ic6954[3603]);
{ V _t6970 = ListOf(_t6969);
{ V _t6971 = GetIdx(_t6970, 0D);
a_6966 = _t6971; }
{ V _t6972 = GetIdx(_t6970, 1D);
b_6967 = _t6972; }
{ V _t6973 = GetIdx(_t6970, 2D);
c_6968 = _t6973; }
} }
{
double i_6974 = 0;
i_6974 = 1D;
while (true) {
if (!(Le(((V)(i_6974)), n_6948))) break;
double t_6976 = 0;
double m_6977 = 0;
t_6976 = (i_6974 / ToNum(n_6948));
m_6977 = (1D - t_6976);
PushC(@out_6950, ref _mc6955[797], Arr(((V)(((((((m_6977 * m_6977) * m_6977) * ToNum(GetI(p_6951, 0))) + ((((3D * m_6977) * m_6977) * t_6976) * ToNum(GetI(a_6966, 0)))) + ((((3D * m_6977) * t_6976) * t_6976) * ToNum(GetI(b_6967, 0)))) + (((t_6976 * t_6976) * t_6976) * ToNum(GetI(c_6968, 0)))))), ((V)(((((((m_6977 * m_6977) * m_6977) * ToNum(GetI(p_6951, 1))) + ((((3D * m_6977) * m_6977) * t_6976) * ToNum(GetI(a_6966, 1)))) + ((((3D * m_6977) * t_6976) * t_6976) * ToNum(GetI(b_6967, 1)))) + (((t_6976 * t_6976) * t_6976) * ToNum(GetI(c_6968, 1))))))));
i_6974++;
}
}
p_6951 = c_6968;
}
}
}
}
}
return @out_6950;
return default;
}, 2, "", true);
hull_35 = Fn(Natives.HullFn, 1, "hull", true);
closedD_36 = Fn((V _arrowThis6985, int _argc6978, V P_6984, V _a6981, V _a6982, V _a6983, V[] _rest6979) => {
V n_6986 = default;
JsStrBuf s_6987 = null;
n_6986 = GetLen(P_6984);
if (LtN(n_6986, 3D)) {
return ((V)(""));
}
s_6987 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H423(ToNum(GetI(GetI(P_6984, 0), 0)))).S(" ").N(H423(ToNum(GetI(GetI(P_6984, 0), 1)))).End());
{
double i_6988 = 0;
i_6988 = 0D;
while (true) {
if (!(Lt(((V)(i_6988)), n_6986))) break;
V p0_6990 = default;
V p1_6991 = default;
V p2_6992 = default;
V p3_6993 = default;
p0_6990 = GetIdx(P_6984, (ToNum(Add(((V)((i_6988 - 1D))), n_6986)) % ToNum(n_6986)));
p1_6991 = GetIdx(P_6984, i_6988);
p2_6992 = GetIdx(P_6984, ((i_6988 + 1D) % ToNum(n_6986)));
p3_6993 = GetIdx(P_6984, ((i_6988 + 2D) % ToNum(n_6986)));
s_6987.S(" C").N(H423(ToNum(Add(GetI(p1_6991, 0), ((V)(((ToNum(GetI(p2_6992, 0)) - ToNum(GetI(p0_6990, 0))) / 6D))))))).S(" ").N(H423(ToNum(Add(GetI(p1_6991, 1), ((V)(((ToNum(GetI(p2_6992, 1)) - ToNum(GetI(p0_6990, 1))) / 6D))))))).S(" ").N(H423((ToNum(GetI(p2_6992, 0)) - ((ToNum(GetI(p3_6993, 0)) - ToNum(GetI(p1_6991, 0))) / 6D)))).S(" ").N(H423((ToNum(GetI(p2_6992, 1)) - ((ToNum(GetI(p3_6993, 1)) - ToNum(GetI(p1_6991, 1))) / 6D)))).S(" ").N(H423(ToNum(GetI(p2_6992, 0)))).S(" ").N(H423(ToNum(GetI(p2_6992, 1))));
i_6988++;
}
}
return ((V)(string.Concat(s_6987.Str, "Z")));
return default;
}, 1, "", true);
ellAx_37 = Fn((V _arrowThis7003, int _argc6994, V cx_7000, V cy_7001, V A_7002, V _a6999, V[] _rest6995) => {
double a_7004 = 0;
double b_7005 = 0;
double c_7006 = 0;
double tr_7007 = 0;
double df_7008 = 0;
a_7004 = 0D;
b_7005 = 0D;
c_7006 = 0D;
{
foreach (V _k7009 in new JsIter(A_7002)) {
V v_7010 = default;
v_7010 = _k7009;
a_7004 = (a_7004 + (ToNum(GetI(v_7010, 0)) * ToNum(GetI(v_7010, 0))));
b_7005 = (b_7005 + (ToNum(GetI(v_7010, 0)) * ToNum(GetI(v_7010, 1))));
c_7006 = (c_7006 + (ToNum(GetI(v_7010, 1)) * ToNum(GetI(v_7010, 1))));
}
}
tr_7007 = ((a_7004 + c_7006) / 2D);
df_7008 = System.Math.Sqrt(Max(0D, ((((a_7004 - c_7006) * (a_7004 - c_7006)) / 4D) + (b_7005 * b_7005))));
return Call(ellS_27, V.Undef, cx_7000, cy_7001, ((V)(System.Math.Sqrt((tr_7007 + df_7008)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_7007 - df_7008))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_7005), (a_7004 - c_7006))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
ellAx1_38 = Fn((V _arrowThis7020, int _argc7011, V cx_7017, V cy_7018, V A_7019, V _a7016, V[] _rest7012) => {
double a_7021 = 0;
double b_7022 = 0;
double c_7023 = 0;
double tr_7024 = 0;
double df_7025 = 0;
a_7021 = 0D;
b_7022 = 0D;
c_7023 = 0D;
{
double i_7026 = 0;
i_7026 = 0D;
while (true) {
if (!(Lt(((V)(i_7026)), GetLen(A_7019)))) break;
V v_7028 = default;
v_7028 = GetIdx(A_7019, i_7026);
a_7021 = (a_7021 + (ToNum(GetI(v_7028, 0)) * ToNum(GetI(v_7028, 0))));
b_7022 = (b_7022 + (ToNum(GetI(v_7028, 0)) * ToNum(GetI(v_7028, 1))));
c_7023 = (c_7023 + (ToNum(GetI(v_7028, 1)) * ToNum(GetI(v_7028, 1))));
i_7026++;
}
}
tr_7024 = ((a_7021 + c_7023) / 2D);
df_7025 = System.Math.Sqrt(Max(0D, ((((a_7021 - c_7023) * (a_7021 - c_7023)) / 4D) + (b_7022 * b_7022))));
return Call(ellS1_29, V.Undef, cx_7017, cy_7018, ((V)(System.Math.Sqrt((tr_7024 + df_7025)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_7024 - df_7025))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_7022), (a_7021 - c_7023))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
earSec_39 = Fn((V _arrowThis7037, int _argc7029, V e_7035, V poly_7036, V _a7033, V _a7034, V[] _rest7030) => {
MC[] _mc7065 = _mc;
IC[] _ic7049 = _ic;
V px_7038 = default;
V py_7039 = default;
V ux_7040 = default;
V uy_7041 = default;
double nx_7042 = 0;
V ny_7043 = default;
V A_7044 = default;
V amax_7045 = default;
double amin_7046 = 0;
V secs_7047 = default;
{ V _t7048 = GetC(e_7035, "pivot", ref _ic7049[3604]);
{ V _t7050 = ListOf(_t7048);
{ V _t7051 = GetIdx(_t7050, 0D);
px_7038 = _t7051; }
{ V _t7052 = GetIdx(_t7050, 1D);
py_7039 = _t7052; }
} }
ux_7040 = GetC(e_7035, "ux", ref _ic7049[3605]);
uy_7041 = GetC(e_7035, "uy", ref _ic7049[3606]);
nx_7042 = (-ToNum(uy_7041));
ny_7043 = ux_7040;
A_7044 = InvokeC(poly_7036, "map", ref _mc7065[798], FnTup((V _arrowThis7064, int _argc7053, V _a7055, V _a7056, V _a7057, V _a7058, V[] _rest7054) => {
V x_7061 = default;
V y_7063 = default;
{ V _t7059 = ListOf(_a7055);
{ V _t7060 = GetIdx(_t7059, 0D);
x_7061 = _t7060; }
{ V _t7062 = GetIdx(_t7059, 1D);
y_7063 = _t7062; }
}
return new Tup(((V)((((ToNum(x_7061) - ToNum(px_7038)) * ToNum(ux_7040)) + ((ToNum(y_7063) - ToNum(py_7039)) * ToNum(uy_7041))))), ((V)((((ToNum(x_7061) - ToNum(px_7038)) * nx_7042) + ((ToNum(y_7063) - ToNum(py_7039)) * ToNum(ny_7043))))));
}, 1, "", true));
amax_7045 = InvokeSpread(GV("Math", ref _ic7049[3607]), "max", new ArrBuilder().Spread(InvokeC(A_7044, "map", ref _mc7065[799], Fn((V _arrowThis7073, int _argc7066, V a_7072, V _a7069, V _a7070, V _a7071, V[] _rest7067) => {
return GetI(a_7072, 0);
}, 1, "", true))).V);
amin_7046 = Max(ToNum(InvokeSpread(GV("Math", ref _ic7049[3608]), "min", new ArrBuilder().Spread(InvokeC(A_7044, "map", ref _mc7065[800], Fn((V _arrowThis7081, int _argc7074, V a_7080, V _a7077, V _a7078, V _a7079, V[] _rest7075) => {
return GetI(a_7080, 0);
}, 1, "", true))).V)), (-4D));
secs_7047 = Arr();
{
double i_7082 = 0;
i_7082 = 0D;
while (true) {
if (!((i_7082 <= 13D))) break;
double a_7084 = 0;
double lo_7085 = 0;
double hi_7086 = 0;
double hw_7087 = 0;
double tc_7088 = 0;
double s_7089 = 0;
a_7084 = (amin_7046 + ((((ToNum(amax_7045) - amin_7046) - 0.5) * i_7082) / 13D));
lo_7085 = 1000000000D;
hi_7086 = (-1000000000D);
{
double j_7090 = 0;
j_7090 = 0D;
while (true) {
if (!(Lt(((V)(j_7090)), GetLen(A_7044)))) break;
V p_7092 = default;
V q_7093 = default;
p_7092 = GetIdx(A_7044, j_7090);
q_7093 = GetIdx(A_7044, ((j_7090 + 1D) % ToNum(GetLen(A_7044))));
if (((((ToNum(GetI(p_7092, 0)) - a_7084) * (ToNum(GetI(q_7093, 0)) - a_7084)) <= 0D) && !SEq(GetI(p_7092, 0), GetI(q_7093, 0)))) {
V t_7094 = default;
t_7094 = Add(GetI(p_7092, 1), ((V)((((ToNum(GetI(q_7093, 1)) - ToNum(GetI(p_7092, 1))) * (a_7084 - ToNum(GetI(p_7092, 0)))) / (ToNum(GetI(q_7093, 0)) - ToNum(GetI(p_7092, 0)))))));
lo_7085 = Min(lo_7085, ToNum(t_7094));
hi_7086 = Max(hi_7086, ToNum(t_7094));
}
j_7090++;
}
}
if ((lo_7085 > hi_7086)) {
goto _cont7083;
}
hw_7087 = Max(0.8, ((hi_7086 - lo_7085) / 2D));
tc_7088 = ((hi_7086 + lo_7085) / 2D);
s_7089 = H419((a_7084 / ToNum(amax_7045)), 0D, 1D);
PushC(secs_7047, ref _mc7065[801], Lit(ref _sh[189], _ln[189], ((V)(s_7089)), Add(Add(px_7038, ((V)((a_7084 * ToNum(ux_7040))))), ((V)((tc_7088 * nx_7042)))), Add(Add(py_7039, ((V)((a_7084 * ToNum(uy_7041))))), ((V)((tc_7088 * ToNum(ny_7043))))), ((V)(hw_7087)), ((V)(Max(0.8, ((hw_7087 * 0.55) * (0.3 + (0.7 * H417(((s_7089 - 0.1) / 0.4))))))))));
_cont7083: ;
i_7082++;
}
}
return Lit(ref _sh[190], _ln[190], secs_7047, amax_7045, ((V)(nx_7042)), ny_7043);
return default;
}, 2, "", true);
mk_40 = Fn((V _arrowThis7104, int _argc7095, V tag_7101, V at_7102, V par_7103, V _a7100, V[] _rest7096) => {
MC[] _mc7107 = _mc;
IC[] _ic7106 = _ic;
V e_7105 = default;
e_7105 = InvokeC(GV("document", ref _ic7106[3609]), "createElementNS", ref _mc7107[802], NS_10, tag_7101);
{
foreach (V _k7108 in ForInKeys(at_7102)) {
V k_7109 = default;
k_7109 = _k7108;
InvokeC(e_7105, "setAttribute", ref _mc7107[803], k_7109, GetK(at_7102, k_7109));
}
}
if (Truthy(par_7103)) {
InvokeC(par_7103, "appendChild", ref _mc7107[804], e_7105);
}
return e_7105;
return default;
}, 3, "", true);
star4_41 = Fn((V _arrowThis7119, int _argc7110, V x_7116, V y_7117, V r_7118, V _a7115, V[] _rest7111) => {
return ((V)(JsStrBuf.Begin().S("M").N(H423(ToNum(x_7116))).S(" ").N(H423((ToNum(y_7117) - ToNum(r_7118)))).S(" Q").N(H423(ToNum(x_7116))).S(" ").N(H423(ToNum(y_7117))).S(" ").N(H423(ToNum(Add(x_7116, r_7118)))).S(" ").N(H423(ToNum(y_7117))).S(" Q").N(H423(ToNum(x_7116))).S(" ").N(H423(ToNum(y_7117))).S(" ").N(H423(ToNum(x_7116))).S(" ").N(H423(ToNum(Add(y_7117, r_7118)))).S(" Q").N(H423(ToNum(x_7116))).S(" ").N(H423(ToNum(y_7117))).S(" ").N(H423((ToNum(x_7116) - ToNum(r_7118)))).S(" ").N(H423(ToNum(y_7117))).S(" Q").N(H423(ToNum(x_7116))).S(" ").N(H423(ToNum(y_7117))).S(" ").N(H423(ToNum(x_7116))).S(" ").N(H423((ToNum(y_7117) - ToNum(r_7118)))).S("Z").End()));
}, 3, "", true);
DEFS_42 = Lit(ref _sh[197], _ln[197], Lit(ref _sh[196], _ln[196], ((V)(95.5)), ((V)(17D)), Arr(((V)(50D)), ((V)(46D)), ((V)(29D))), Arr(((V)(50D)), ((V)(73D))), Lit(ref _sh[191], _ln[191], ((V)("#e59a58")), ((V)("#ffb8c6")), ((V)("#ffb3c1")), ((V)("#fff1e2")), ((V)("#e8798f")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("#a86a3a")), ((V)("#e08e48")), ((V)("#f0aa6a")), Arr(((V)("#ffe4c0")), ((V)("#f8b77a")), ((V)("#d98a4a")))), Arr(((V)(50D)), ((V)(78D)), ((V)(22D)), ((V)(13D))), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Lit(ref _sh[192], _ln[192], ((V)((-1D))), Arr(((V)(34D)), ((V)(30D))), Arr(((V)(26D)), ((V)(9D))), ((V)("M22 36 Q20 8 30 10 Q38 14 46 24 Z")), ((V)("M28 28 Q28 16 32 16 Q36 18 40 24 Z"))), Lit(ref _sh[193], _ln[193], ((V)(1D)), Arr(((V)(66D)), ((V)(30D))), Arr(((V)(74D)), ((V)(9D))), ((V)("M78 36 Q80 8 70 10 Q62 14 54 24 Z")), ((V)("M72 28 Q72 16 68 16 Q64 18 60 24 Z")))), Arr(Lit(ref _sh[194], _ln[194], ((V)((-1D))), Arr(((V)(30.6)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)(20D))), Arr(((V)(33.2)), ((V)(68.6)))), Lit(ref _sh[195], _ln[195], ((V)(1D)), Arr(((V)(69.4)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)((-20D)))), Arr(((V)(66.8)), ((V)(68.6))))), Arr(Arr(((V)(52D)), ((V)(86D))), Arr(((V)(74D)), ((V)(92D))), Arr(((V)(92D)), ((V)(82D))), Arr(((V)(88D)), ((V)(66D)))), Arr(Arr(((V)(38D)), ((V)(47D))), Arr(((V)(62D)), ((V)(47D)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(81D)), ((V)((-18D)))), Arr(((V)(51D)), ((V)(90D)), ((V)((-35D)))), Arr(((V)(80D)), ((V)(94D)), ((V)((-36D)))), Arr(((V)(90D)), ((V)(71D)), ((V)((-26D))))), ((V)(4.6)), (true ? V.True : V.False), ((V)(13D)), ((V)((-20D))), (true ? V.True : V.False), (true ? V.True : V.False), ((V)(4D)), Arr(((V)("M36 55 Q27 52.5 18 52")), ((V)("M36 58 Q27 58.5 18 60")), ((V)("M64 55 Q73 52.5 82 52")), ((V)("M64 58 Q73 58.5 82 60"))), ((V)("M44 18 L45 24 M56 18 L55 24")), ((V)("M43 21 L44 28 M50 19 L50 27 M57 21 L56 28"))));
SetC(DEFS_42, "biscuit", NewObj(33).Put("G", ((V)(95.5))).Put("top", ((V)(16D))).Put("head", Arr(((V)(50D)), ((V)(44D)), ((V)(28D)))).Put("neck", Arr(((V)(50D)), ((V)(71D)))).Put("c", Lit(ref _sh[198], _ln[198], ((V)("#e8a45a")), ((V)("#e2a056")), ((V)("#7a4a2a")), ((V)("#c98a50")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#efae62")), Arr(((V)("#ffe2b8")), ((V)("#f2b56c")), ((V)("#d48a3e"))), Arr(((V)("#c98a50")), ((V)("#a8693a")), ((V)("#7c4724"))), ((V)("#ffe2b8")))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("#fff3e0")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[199], _ln[199], ((V)((-1D))), (true ? V.True : V.False), Arr(((V)(19D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)(14D))), Arr(((V)(27D)), ((V)(30D))), Arr(((V)(15D)), ((V)(58D))), ((V)("M28 26 Q14 22 10 36 Q8 52 18 60 Q24 62 26 54 Q26 40 32 32Z"))), Lit(ref _sh[200], _ln[200], ((V)(1D)), (true ? V.True : V.False), Arr(((V)(81D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)((-14D)))), Arr(((V)(73D)), ((V)(30D))), Arr(((V)(85D)), ((V)(58D))), ((V)("M72 26 Q86 22 90 36 Q92 52 82 60 Q76 62 74 54 Q74 40 68 32Z"))))).Put("arms", Arr(Lit(ref _sh[201], _ln[201], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[202], _ln[202], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("tailW", ((V)(6D))).Put("tailRoot", Arr(Arr(((V)(62D)), ((V)(86D))), Arr(((V)(67D)), ((V)(83D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51D)), ((V)(79D)), ((V)((-31D)))), Arr(((V)(60D)), ((V)(74D)), ((V)((-34D)))), Arr(((V)(71D)), ((V)(62D)), ((V)((-27D)))))).Put("tailWag", ((V)(1.7))).Put("tailK", ((V)(8D))).Put("tailTaper", Arr(((V)(0.86)), ((V)(0.36)))).Put("tailShade", ((V)("#c9873f"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("faceExtra", Arr(Lit(ref _sh[203], _ln[203], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[204], _ln[204], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)("M44 22 Q50 18 56 22"))).Put("collar", Lit(ref _sh[206], _ln[206], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#ff6f86")), Lit(ref _sh[205], _ln[205], ((V)(64D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#c8445d")), ((V)("#ff9cb0"))))).Put("tag", Lit(ref _sh[207], _ln[207], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#ffd84a")))).V, ref _ic6486[3610]);
SetC(DEFS_42, "waffles", NewObj(34).Put("G", ((V)(95.5))).Put("top", ((V)(15D))).Put("head", Arr(((V)(50D)), ((V)(46D)), ((V)(30D)), ((V)(26.5)))).Put("neck", Arr(((V)(50D)), ((V)(72D)))).Put("c", Lit(ref _sh[208], _ln[208], ((V)("#e8953e")), ((V)("#e0903c")), ((V)("#fff1de")), ((V)("#ffd29a")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#eda052")), Arr(((V)("#ffd29a")), ((V)("#e8953e")), ((V)("#b86424"))), ((V)("#ffd29a")))).Put("grads", Lit(ref _sh[209], _ln[209], Arr(Arr(((V)("0")), ((V)("#fffaf2"))), Arr(((V)("0.6")), ((V)("#fff1de"))), Arr(((V)("1")), ((V)("#f0d9b8")))))).Put("headD", ((V)("M50 20 Q57.38 14.9 61.86 21.98 Q71 19.63 71.92 27.62 Q81.44 28.38 78.64 36.05 Q87.08 39.81 81 46 Q87.08 52.19 78.64 55.95 Q81.44 63.62 71.92 64.38 Q71 72.37 61.86 70.02 Q57.38 77.1 50 72 Q42.62 77.1 38.14 70.02 Q29 72.37 28.08 64.38 Q18.56 63.62 21.36 55.95 Q12.92 52.19 19 46 Q12.92 39.81 21.36 36.05 Q18.56 28.38 28.08 27.62 Q29 19.63 38.14 21.98 Q42.62 14.9 50 20Z"))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("url(#wcr)")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[210], _ln[210], ((V)((-1D))), Arr(((V)(33D)), ((V)(34D))), Arr(((V)(28D)), ((V)(7D))), ((V)("M24 40 Q18 14 28 6 Q40 14 42 34Z"))), Lit(ref _sh[211], _ln[211], ((V)(1D)), Arr(((V)(67D)), ((V)(34D))), Arr(((V)(72D)), ((V)(7D))), ((V)("M76 40 Q82 14 72 6 Q60 14 58 34Z"))))).Put("arms", Arr(Lit(ref _sh[212], _ln[212], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[213], _ln[213], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(50D)), ((V)(79D)), ((V)((-22.5)))), Arr(((V)(51D)), ((V)(77D)), ((V)((-25.5)))), Arr(((V)(52.5)), ((V)(74D)), ((V)((-26.5)))))).Put("tailWag", ((V)(1.9))).Put("tailK", ((V)(8.5))).Put("tailTaper", Arr(((V)(0.92)), ((V)(0.78)))).Put("tailShade", ((V)("#b86424"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("tufts", Arr(Lit(ref _sh[214], _ln[214], Arr(((V)(26D)), ((V)(58D))), ((V)("M26 49 Q29.06 46.57 30.5 50.21 Q34.37 49.63 33.79 53.5 Q37.43 54.94 35 58 Q37.43 61.06 33.79 62.5 Q34.37 66.37 30.5 65.79 Q29.06 69.43 26 67 Q22.94 69.43 21.5 65.79 Q17.63 66.37 18.21 62.5 Q14.57 61.06 17 58 Q14.57 54.94 18.21 53.5 Q17.63 49.63 21.5 50.21 Q22.94 46.57 26 49Z"))), Lit(ref _sh[215], _ln[215], Arr(((V)(74D)), ((V)(58D))), ((V)("M74 49 Q77.06 46.57 78.5 50.21 Q82.37 49.63 81.79 53.5 Q85.43 54.94 83 58 Q85.43 61.06 81.79 62.5 Q82.37 66.37 78.5 65.79 Q77.06 69.43 74 67 Q70.94 69.43 69.5 65.79 Q65.63 66.37 66.21 62.5 Q62.57 61.06 65 58 Q62.57 54.94 66.21 53.5 Q65.63 49.63 69.5 50.21 Q70.94 46.57 74 49Z"))))).Put("faceExtra", Arr(Lit(ref _sh[216], _ln[216], ((V)("M50 30 Q54.77 28.38 57 30.8 Q63.02 30.42 62.12 33 Q67.79 33.96 64 36 Q67.79 38.04 62.12 39 Q63.02 41.58 57 41.2 Q54.77 43.62 50 42 Q45.23 43.62 43 41.2 Q36.98 41.58 37.88 39 Q32.21 38.04 36 36 Q32.21 33.96 37.88 33 Q36.98 30.42 43 30.8 Q45.23 28.38 50 30Z")), ((V)("url(#wcr)")), ((V)(0.85))), Lit(ref _sh[217], _ln[217], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[218], _ln[218], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))), Lit(ref _sh[219], _ln[219], ((V)("M47.5 61 Q50 67 52.5 61Z")), ((V)("#ff7f96"))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)(""))).Put("collar", Lit(ref _sh[221], _ln[221], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#b86424")), Lit(ref _sh[220], _ln[220], ((V)(66D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#7e3f12")), ((V)("#d9894a")), ((V)("#f2c48c"))))).Put("tag", Lit(ref _sh[222], _ln[222], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#fff8ee")), Arr(((V)("#ffffff")), ((V)("#efece6")), ((V)("#b3ada2")), ((V)("#8a8478"))))).V, ref _ic6486[3611]);
SetC(DEFS_42, "truffle", Lit(ref _sh[232], _ln[232], ((V)(95.5)), ((V)(21D)), Arr(((V)(50D)), ((V)(47D)), ((V)(30D)), ((V)(26D))), Arr(((V)(50D)), ((V)(72D))), Lit(ref _sh[223], _ln[223], ((V)("#f095ad")), ((V)("#f4a3b8")), ((V)("#d9718f")), ((V)("#f59ab2")), ((V)("#ff9fb6")), ((V)("#b8506e")), ((V)("#ff7f9a")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#ffb3c6")), Arr(((V)("#ffe6ec")), ((V)("#ffb8c8")), ((V)("#ee8aa6")))), Lit(ref _sh[224], _ln[224], Arr(Arr(((V)("0")), ((V)("#fff6f8"))), Arr(((V)("0.6")), ((V)("#ffe2ea"))), Arr(((V)("1")), ((V)("#f7c3d1"))))), Arr(((V)(50D)), ((V)(77D)), ((V)(23D)), ((V)(15.5))), Arr(((V)(50D)), ((V)(80D)), ((V)(14D)), ((V)(10D)), ((V)("url(#pcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Arr(((V)(0D)), ((V)(3.2)), ((V)(5.6)), ((V)(1.6)))), Arr(Lit(ref _sh[225], _ln[225], ((V)((-1D))), Arr(((V)(32D)), ((V)(30D))), Arr(((V)(27D)), ((V)(13.5))), ((V)("M25 33 Q16 16 28 13 Q38 16 39 27 Z")), ((V)("M27 28 Q22 18 29 17 Q35 19 35 26 Z"))), Lit(ref _sh[226], _ln[226], ((V)(1D)), Arr(((V)(68D)), ((V)(30D))), Arr(((V)(73D)), ((V)(13.5))), ((V)("M75 33 Q84 16 72 13 Q62 16 61 27 Z")), ((V)("M73 28 Q78 18 71 17 Q65 19 65 26 Z")))), Arr(Lit(ref _sh[227], _ln[227], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[228], _ln[228], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3))))), Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D)))), Arr(Arr(((V)(37D)), ((V)(43.5))), Arr(((V)(63D)), ((V)(43.5)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51.5)), ((V)(79D)), ((V)((-24D)))), Arr(((V)(58D)), ((V)(77D)), ((V)((-28D)))), Arr(((V)(66D)), ((V)(76D)), ((V)((-27D)))), Arr(((V)(73D)), ((V)(75D)), ((V)((-24D)))), Arr(((V)(78D)), ((V)(72D)), ((V)((-21D)))), Arr(((V)(79.5)), ((V)(68.5)), ((V)((-19.5)))), Arr(((V)(77D)), ((V)(66.5)), ((V)((-19.5)))), Arr(((V)(74.5)), ((V)(68D)), ((V)((-20.5)))), Arr(((V)(75.5)), ((V)(71D)), ((V)((-21.5)))), Arr(((V)(78D)), ((V)(71.5)), ((V)((-21D))))), ((V)(1.3)), ((V)(2.1)), Arr(((V)(1D)), ((V)(0.78))), ((V)("#d9718f")), Arr(((V)(50D)), ((V)(56D)), ((V)(10D)), ((V)(7D))), V.Null, Arr(((V)(50D)), ((V)(64.6)), ((V)(4.6))), Arr(Arr(((V)(27D)), ((V)(54D))), Arr(((V)(73D)), ((V)(54D)))), Arr(Lit(ref _sh[229], _ln[229], ((V)("M44.60 56.00 C44.60 54.62 45.36 53.50 46.30 53.50 C47.24 53.50 48.00 54.62 48.00 56.00 C48.00 57.38 47.24 58.50 46.30 58.50 C45.36 58.50 44.60 57.38 44.60 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[230], _ln[230], ((V)("M52.00 56.00 C52.00 54.62 52.76 53.50 53.70 53.50 C54.64 53.50 55.40 54.62 55.40 56.00 C55.40 57.38 54.64 58.50 53.70 58.50 C52.76 58.50 52.00 57.38 52.00 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[231], _ln[231], ((V)("M44.50 52.60 C44.50 51.99 45.84 51.50 47.50 51.50 C49.16 51.50 50.50 51.99 50.50 52.60 C50.50 53.21 49.16 53.70 47.50 53.70 C45.84 53.70 44.50 53.21 44.50 52.60Z")), ((V)("#ffffff")), ((V)(0.45)))), Arr(), ((V)("")), ((V)(""))), ref _ic6486[3612]);
SetC(DEFS_42, "ribbit", Lit(ref _sh[245], _ln[245], ((V)(95.5)), ((V)(19D)), Arr(((V)(50D)), ((V)(46D)), ((V)(34D)), ((V)(27D))), Arr(((V)(50D)), ((V)(70D))), Lit(ref _sh[233], _ln[233], ((V)("#b9e88e")), ((V)("#9fdb66")), ((V)("#fff2b8")), ((V)("#3f7a26")), ((V)("#ff4f86")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#9fdb66")), Arr(((V)("#ecffc6")), ((V)("#9fdb66")), ((V)("#5fa63a")))), Lit(ref _sh[234], _ln[234], Arr(Arr(((V)("0")), ((V)("#fffbe2"))), Arr(((V)("0.6")), ((V)("#fff2b8"))), Arr(((V)("1")), ((V)("#f2dc8c"))))), Arr(((V)(50D)), ((V)(78D)), ((V)(23D)), ((V)(15D))), Arr(((V)(50D)), ((V)(81D)), ((V)(15D)), ((V)(10D)), ((V)("url(#fcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(34D)), ((V)(90D))), Arr(((V)(66D)), ((V)(90D)))), Arr(((V)(10.5)), ((V)(5D)), ((V)(8D))), Arr(Arr(((V)((-5D))), ((V)(3.2)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(0D)), ((V)(4D)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(5D)), ((V)(3.2)), ((V)(2.3)), ((V)(2.1)))), Arr(Lit(ref _sh[235], _ln[235], Arr(((V)(33D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M21.00 31.00 C21.00 24.37 26.37 19.00 33.00 19.00 C39.63 19.00 45.00 24.37 45.00 31.00 C45.00 37.63 39.63 43.00 33.00 43.00 C26.37 43.00 21.00 37.63 21.00 31.00Z")), ((V)("url(#g)"))), Lit(ref _sh[236], _ln[236], Arr(((V)(67D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M55.00 31.00 C55.00 24.37 60.37 19.00 67.00 19.00 C73.63 19.00 79.00 24.37 79.00 31.00 C79.00 37.63 73.63 43.00 67.00 43.00 C60.37 43.00 55.00 37.63 55.00 31.00Z")), ((V)("url(#g)")))), (true ? V.True : V.False), Arr(), Arr(Lit(ref _sh[237], _ln[237], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)(15D))), Arr(((V)(33.1)), ((V)(69.5)))), Lit(ref _sh[238], _ln[238], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(66.9)), ((V)(69.5))))), Arr(Arr(((V)(33.5)), ((V)(32D))), Arr(((V)(66.5)), ((V)(32D)))), ((V)(5.6)), V.Null, V.Null, Arr(((V)(50D)), ((V)(52.4)), ((V)(3.8))), Arr(Arr(((V)(26D)), ((V)(56D))), Arr(((V)(74D)), ((V)(56D)))), Arr(Lit(ref _sh[239], _ln[239], ((V)("M41.80 37.00 C41.80 35.78 42.78 34.80 44.00 34.80 C45.22 34.80 46.20 35.78 46.20 37.00 C46.20 38.22 45.22 39.20 44.00 39.20 C42.78 39.20 41.80 38.22 41.80 37.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[240], _ln[240], ((V)("M55.40 38.50 C55.40 37.62 56.12 36.90 57.00 36.90 C57.88 36.90 58.60 37.62 58.60 38.50 C58.60 39.38 57.88 40.10 57.00 40.10 C56.12 40.10 55.40 39.38 55.40 38.50Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[241], _ln[241], ((V)("M21.20 48.00 C21.20 47.01 22.01 46.20 23.00 46.20 C23.99 46.20 24.80 47.01 24.80 48.00 C24.80 48.99 23.99 49.80 23.00 49.80 C22.01 49.80 21.20 48.99 21.20 48.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[242], _ln[242], ((V)("M75.00 47.00 C75.00 45.90 75.90 45.00 77.00 45.00 C78.10 45.00 79.00 45.90 79.00 47.00 C79.00 48.10 78.10 49.00 77.00 49.00 C75.90 49.00 75.00 48.10 75.00 47.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[243], _ln[243], ((V)("M45.60 47.00 C45.60 46.50 46.00 46.10 46.50 46.10 C47.00 46.10 47.40 46.50 47.40 47.00 C47.40 47.50 47.00 47.90 46.50 47.90 C46.00 47.90 45.60 47.50 45.60 47.00Z")), ((V)("#3f7a26"))), Lit(ref _sh[244], _ln[244], ((V)("M52.60 47.00 C52.60 46.50 53.00 46.10 53.50 46.10 C54.00 46.10 54.40 46.50 54.40 47.00 C54.40 47.50 54.00 47.90 53.50 47.90 C53.00 47.90 52.60 47.50 52.60 47.00Z")), ((V)("#3f7a26")))), Arr(), ((V)("")), ((V)(""))), ref _ic6486[3613]);
REST_43 = NewObj(55).Put("sblur", ((V)(0D))).Put("x", ((V)(0D))).Put("lift", ((V)(0D))).Put("tilt", ((V)(0D))).Put("sq", ((V)(0D))).Put("lean", ((V)(0D))).Put("bend", ((V)(0D))).Put("spin", ((V)(0D))).Put("turn", ((V)(0D))).Put("hyaw", ((V)(0D))).Put("twist", ((V)(0D))).Put("pitch", ((V)(0D))).Put("htilt", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("earL", ((V)(0D))).Put("earR", ((V)(0D))).Put("wag", ((V)(0D))).Put("curl", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).Put("close", ((V)(0D))).Put("sl", ((V)(0D))).Put("winkL", ((V)(0D))).Put("winkR", ((V)(0D))).Put("hap", ((V)(0D))).Put("wide", ((V)(0D))).Put("smile", ((V)(0D))).Put("open", ((V)(0D))).Put("mw", ((V)(1D))).Put("frown", ((V)(0D))).Put("blush", ((V)(0D))).Put("hLx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hLz", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hRy", ((V)(0D))).Put("hRz", ((V)(0D))).Put("puff", ((V)(0D))).Put("tongue", ((V)(0D))).Put("sqz", ((V)(0D))).Put("cross", ((V)(0D))).Put("teary", ((V)(0D))).Put("red", ((V)(0D))).Put("green", ((V)(0D))).Put("sit", ((V)(0D))).Put("bristle", ((V)(0D))).Put("dbb", ((V)(0D))).Put("dbh", ((V)(0D))).Put("dbs", ((V)(0D))).Put("wsk", ((V)(0D))).Put("prs", ((V)(0D))).Put("noArm", ((V)(0D))).V;
AR_44 = Fn((V _arrowThis7127, int _argc7120, V K_7126, V _a7123, V _a7124, V _a7125, V[] _rest7121) => {
return Lit(ref _sh[246], _ln[246], K_7126, K_7126);
}, 1, "", true);
ER_45 = Fn((V _arrowThis7135, int _argc7128, V K_7134, V _a7131, V _a7132, V _a7133, V[] _rest7129) => {
return Lit(ref _sh[247], _ln[247], K_7134, K_7134);
}, 1, "", true);
STATES_46 = Lit(ref _sh[258], _ln[258], Lit(ref _sh[249], _ln[249], ((V)(8400D)), (true ? V.True : V.False), Lit(ref _sh[248], _ln[248], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(4200D)), ((V)(0.012)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(0.9)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.9))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(1.4)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-1.4))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(9D)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-9D))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(5200D)), ((V)(0D))), Arr(((V)(5280D)), ((V)((-9D))), ((V)("o"))), Arr(((V)(5420D)), ((V)(4D)), ((V)("io"))), Arr(((V)(5600D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[251], _ln[251], ((V)(6590D)), ((V)(0.4)), ((V)(0D)), Arr(Arr(((V)(1080D)), ((V)("blink"))), Arr(((V)(3740D)), ((V)("blink"))), Arr(((V)(5350D)), ((V)("blink")))), Lit(ref _sh[250], _ln[250], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)((-0.85))), ((V)("o"))), Arr(((V)(420D)), ((V)((-0.85))), ((V)("l"))), Arr(((V)(580D)), ((V)(0.85)), ((V)("o"))), Arr(((V)(880D)), ((V)(0.85)), ((V)("l"))), Arr(((V)(1080D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1780D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1940D)), ((V)((-0.8))), ((V)("o"))), Arr(((V)(2240D)), ((V)((-0.8))), ((V)("l"))), Arr(((V)(3740D)), ((V)(0.8)), ((V)("io"))), Arr(((V)(3990D)), ((V)(0.8)), ((V)("l"))), Arr(((V)(4190D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1780D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1940D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(2240D)), ((V)((-0.6))), ((V)("l"))), Arr(((V)(3740D)), ((V)((-0.55))), ((V)("io"))), Arr(((V)(3990D)), ((V)((-0.55))), ((V)("l"))), Arr(((V)(4190D)), ((V)(0.8)), ((V)("io"))), Arr(((V)(4890D)), ((V)(0.8)), ((V)("l"))), Arr(((V)(5090D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)(9D)), ((V)("io"))), Arr(((V)(1880D)), ((V)(9D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5350D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(5850D)), ((V)((-8D))), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(1880D)), ((V)((-6D))), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4050D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4500D)), ((V)(3D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(3D)), ((V)("l"))), Arr(((V)(5350D)), ((V)(4D)), ((V)("io"))), Arr(((V)(5850D)), ((V)(4D)), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)(4D)), ((V)("io"))), Arr(((V)(1880D)), ((V)(4D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4050D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4500D)), ((V)(3D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(3D)), ((V)("l"))), Arr(((V)(5350D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(5850D)), ((V)((-6D))), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1880D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2300D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(3050D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3800D)), ((V)(0.5)), ((V)("o"))), Arr(((V)(4050D)), ((V)(0.5)), ((V)("l"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1880D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0.06)), ((V)("io"))), Arr(((V)(3050D)), ((V)(0.12)), ((V)("i"))), Arr(((V)(3800D)), ((V)(0.06)), ((V)("o"))), Arr(((V)(4050D)), ((V)(0.06)), ((V)("l"))), Arr(((V)(4500D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(4950D)), ((V)((-0.2))), ((V)("l"))), Arr(((V)(5350D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(4950D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5350D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0.6)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-0.22))), ((V)("io"))), Arr(((V)(4000D)), ((V)(0.22)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(4000D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)(10D)), ((V)("io"))), Arr(((V)(4000D)), ((V)((-10D))), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1150D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1550D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(1950D)), ((V)(1.5)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-3.3))), ((V)("io"))), Arr(((V)(4000D)), ((V)(3.3)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(5000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5450D)), ((V)((-1.5))), ((V)("io"))), Arr(((V)(5950D)), ((V)((-1.5))), ((V)("l"))), Arr(((V)(6350D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2560D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(4060D)), ((V)(2D)), ((V)("io"))), Arr(((V)(4660D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2560D)), ((V)(2D)), ((V)("io"))), Arr(((V)(4060D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(4660D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2060D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(4000D)), ((V)(6D)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2060D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)(6D)), ((V)("io"))), Arr(((V)(4000D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(4100D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4550D)), ((V)(0.025)), ((V)("io"))), Arr(((V)(5000D)), ((V)(0.025)), ((V)("l"))), Arr(((V)(5400D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[252], _ln[252], ((V)(5400D)), ((V)(1800D)), NewObj(8).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)((-0.05))), ((V)("o"))), Arr(((V)(480D)), ((V)(0.38)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.4)), ((V)("l"))), Arr(((V)(1030D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(1180D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(1340D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(1520D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.85)), ((V)("o"))), Arr(((V)(920D)), ((V)(0.85))), Arr(((V)(1040D)), ((V)(0D)), ((V)("o"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(1D)), ((V)("o"))), Arr(((V)(1500D)), ((V)(1D))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0.45)), ((V)("o"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(980D)), ((V)(0D))), Arr(((V)(1110D)), ((V)(3.5)), ((V)("o"))), Arr(((V)(1240D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(18D)), ((V)("io"))), Arr(((V)(900D)), ((V)(20D))), Arr(((V)(1050D)), ((V)((-4D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(12D)), ((V)("io"))), Arr(((V)(900D)), ((V)(14D))), Arr(((V)(1050D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(1000D)), ((V)(0.6))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[253], _ln[253], ((V)(5400D)), Arr(Arr(((V)(1750D)), ((V)("blink"))), Arr(((V)(4450D)), ((V)("blink")))), NewObj(7).Put("spin", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-25D))), ((V)("io"))), Arr(((V)(1450D)), ((V)(375D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(360D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(360D))), Arr(((V)(3200D)), ((V)(335D)), ((V)("io"))), Arr(((V)(4150D)), ((V)(735D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(720D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(900D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3600D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(700D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(1250D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(1600D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(3400D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(3950D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(4300D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(550D)), ((V)(0D))), Arr(((V)(850D)), ((V)(4D)), ((V)("o"))), Arr(((V)(1200D)), ((V)(4D))), Arr(((V)(1450D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3250D)), ((V)(0D))), Arr(((V)(3550D)), ((V)(4D)), ((V)("o"))), Arr(((V)(3900D)), ((V)(4D))), Arr(((V)(4150D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(750D)), ((V)(35D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(35D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(3450D)), ((V)(35D)), ((V)("o"))), Arr(((V)(4000D)), ((V)(35D))), Arr(((V)(4200D)), ((V)(0D)), ((V)("io")))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(1700D)), ((V)(0.7))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(4400D)), ((V)(0.7))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(1D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(1D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(1D))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[254], _ln[254], ((V)(5700D)), ((V)(1900D)), NewObj(7).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0.24)), ((V)("io"))), Arr(((V)(410D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(640D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(780D)), ((V)((-0.12))), ((V)("i"))), Arr(((V)(820D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(960D)), ((V)((-0.07))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.035)), ((V)("io"))), Arr(((V)(1260D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)(0D))), Arr(((V)(620D)), ((V)(18D)), ((V)("o"))), Arr(((V)(820D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(460D)), ((V)(38D)), ((V)("o"))), Arr(((V)(700D)), ((V)(26D)), ((V)("io"))), Arr(((V)(830D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(450D)), ((V)(10D)), ((V)("o"))), Arr(((V)(650D)), ((V)(2D)), ((V)("io"))), Arr(((V)(830D)), ((V)(12D)), ((V)("o"))), Arr(((V)(1000D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io")))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(450D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(850D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(500D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(820D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(430D)), ((V)(0D)), ((V)("io"))), Arr(((V)(800D)), ((V)(0D))), Arr(((V)(840D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[255], _ln[255], ((V)(7200D)), ((V)(2400D)), NewObj(10).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(270D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(600D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(640D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(760D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(860D)), ((V)(0.18)), ((V)("io"))), Arr(((V)(930D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(1140D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(1260D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(1300D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(1440D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)(13D)), ((V)("o"))), Arr(((V)(640D)), ((V)(0D)), ((V)("i"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(13D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("i"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-7D))), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(7D)), ((V)("io"))), Arr(((V)(1360D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(720D)), ((V)(4D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(3D)), ((V)("io"))), Arr(((V)(1380D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(330D)), ((V)(48D)), ((V)("o"))), Arr(((V)(640D)), ((V)(40D))), Arr(((V)(700D)), ((V)(24D)), ((V)("io"))), Arr(((V)(860D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(990D)), ((V)(48D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(40D))), Arr(((V)(1400D)), ((V)(24D)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io")))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(16D)), ((V)("io"))), Arr(((V)(600D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(900D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(1500D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1800D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(2100D)), ((V)(10D)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.5))))).Put("ly", Arr(Arr(((V)(0D)), ((V)((-0.3)))))).V), Lit(ref _sh[256], _ln[256], ((V)(5200D)), Arr(Arr(((V)(2400D)), ((V)("blink2")))), NewObj(14).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0.16)), ((V)("o"))), Arr(((V)(380D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(700D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(900D)), ((V)(0.12)), ((V)("o"))), Arr(((V)(1050D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)(0.1)), ((V)("o"))), Arr(((V)(3900D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(4200D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(4350D)), ((V)(0.08)), ((V)("o"))), Arr(((V)(4550D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(560D)), ((V)(9D)), ((V)("o"))), Arr(((V)(880D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3820D)), ((V)(0D))), Arr(((V)(4020D)), ((V)(6D)), ((V)("o"))), Arr(((V)(4300D)), ((V)(0D)), ((V)("i"))))).Put("x", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(880D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(2500D)), ((V)((-7D)))), Arr(((V)(3300D)), ((V)(0D)), ((V)("io"))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-5D))), ((V)("o"))), Arr(((V)(880D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1100D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(900D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io"))))).Put("wide", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(340D)), ((V)(1D)), ((V)("o"))), Arr(((V)(2300D)), ((V)(1D))), Arr(((V)(2700D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.3))), Arr(((V)(3800D)), ((V)(1D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(1D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.7)), ((V)("o"))), Arr(((V)(1900D)), ((V)(0.65))), Arr(((V)(2300D)), ((V)(0.15)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.1))), Arr(((V)(3800D)), ((V)(0.65)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.55))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(280D)), ((V)(1D))), Arr(((V)(360D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(2300D)), ((V)(0.6))), Arr(((V)(2700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(1D))), Arr(((V)(3800D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.6))), Arr(((V)(4900D)), ((V)(1D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)(34D)), ((V)("o"))), Arr(((V)(1900D)), ((V)(30D))), Arr(((V)(2400D)), ((V)(8D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(8D))), Arr(((V)(3800D)), ((V)(34D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(30D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-12D))), ((V)("o"))), Arr(((V)(1700D)), ((V)((-10D)))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)((-10D))), ((V)("o"))), Arr(((V)(4500D)), ((V)((-8D)))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Put("lx", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2500D)), ((V)(0D))), Arr(((V)(2650D)), ((V)((-0.9))), ((V)("o"))), Arr(((V)(3000D)), ((V)((-0.9)))), Arr(((V)(3150D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(3550D)), ((V)(0.9))), Arr(((V)(3700D)), ((V)(0D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2550D)), ((V)(0D))), Arr(((V)(2900D)), ((V)((-0.35))), ((V)("io"))), Arr(((V)(3100D)), ((V)((-0.35)))), Arr(((V)(3450D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(3600D)), ((V)(0.35))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.25)), ((V)("o"))), Arr(((V)(1500D)), ((V)(0.2))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(2000D)), ((V)(0.6))), Arr(((V)(2600D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[257], _ln[257], ((V)(9000D)), (true ? V.True : V.False), Arr(Arr(((V)(8550D)), ((V)("blink2")))), NewObj(10).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.9))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(1D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(1100D)), ((V)((-0.08)))), Arr(((V)(1500D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(2800D)), ((V)(0.05))), Arr(((V)(4100D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(5400D)), ((V)(0.03)), ((V)("s"))), Arr(((V)(6700D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(8000D)), ((V)(0.05)), ((V)("s"))), Arr(((V)(8250D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(8500D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(8800D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(36D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(36D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io")))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(2300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(2800D)), ((V)(1D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(1D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("o"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.4))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2800D)), ((V)((-0.4))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.4)))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(7D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(7D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(8D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(8D))), Arr(((V)(8300D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io")))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(8200D)), ((V)(0.3))), Arr(((V)(8400D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3400D)), ((V)((-0.3))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.3)))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io"))))).V));
RELEASE_47 = Lit(ref _sh[259], _ln[259], ((V)(1000D)), NewObj(5).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(3D)), ((V)("o"))), Arr(((V)(270D)), ((V)(0D)), ((V)("i"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(700D)), ((V)(0.8))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(300D)), ((V)(6D)), ((V)("io"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io")))))).V);
POKE_48 = Fn((V _arrowThis7143, int _argc7136, V s_7142, V _a7139, V _a7140, V _a7141, V[] _rest7137) => {
return Lit(ref _sh[261], _ln[261], ((V)(1100D)), Lit(ref _sh[260], _ln[260], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)((4D * ToNum(s_7142)))), ((V)("o"))), Arr(((V)(300D)), ((V)(((-1.6) * ToNum(s_7142)))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(40D)), ((V)(1D)), ((V)("o"))), Arr(((V)(170D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(850D)), ((V)(0.3))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)(0.06)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(380D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(580D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(680D)), ((V)((-0.01))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))))));
}, 1, "", true);
HYAW_49 = New(GV("Set", ref _ic6486[3614]), Arr());
SOFT_50 = New(GV("Set", ref _ic6486[3615]), Arr(((V)("mittens")), ((V)("biscuit")), ((V)("prickle")), ((V)("nibbles")), ((V)("quill")), ((V)("poppy")), ((V)("duchess")), ((V)("mamapaws")), ((V)("waffles")), ((V)("truffle")), ((V)("ribbit"))));
DENT_52 = Lit(ref _sh[263], _ln[263], ((V)(600D)), Lit(ref _sh[262], _ln[262], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(50D)), ((V)(0.05)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(360D)), ((V)(0D)), ((V)("io"))))));
PRE_57 = Lit(ref _sh[287], _ln[287], Lit(ref _sh[264], _ln[264], ((V)(3D)), ((V)(9D)), ((V)((-6D))), ((V)(90D)), ((V)(650D)), Arr(((V)(0.5)), ((V)(0.9))), Arr(((V)("#d9a35a")), ((V)("#b77a3a")), ((V)("#f0c890"))), ((V)("dot"))), Lit(ref _sh[265], _ln[265], ((V)(5D)), ((V)(20D)), ((V)((-16D))), ((V)(80D)), ((V)(750D)), Arr(((V)(0.7)), ((V)(1.2))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[266], _ln[266], ((V)(8D)), ((V)(28D)), ((V)((-28D))), ((V)(95D)), ((V)(820D)), Arr(((V)(0.8)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[267], _ln[267], ((V)(1D)), ((V)(0.6)), ((V)(3D)), ((V)(16D)), ((V)(1150D)), Arr(((V)(1D)), ((V)(1.2))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[268], _ln[268], ((V)(2D)), ((V)(5D)), ((V)(24D)), ((V)((-15D))), ((V)(75D)), ((V)(760D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop")), ((V)(1D))), Lit(ref _sh[269], _ln[269], ((V)(2D)), ((V)(7D)), ((V)((-9D))), ((V)((-3D))), ((V)(1700D)), Arr(((V)(1.2)), ((V)(2.6))), ((V)("bubble"))), Lit(ref _sh[270], _ln[270], ((V)(1D)), ((V)(3D)), ((V)(7D)), ((V)((-6D))), ((V)((-1.5))), ((V)(2600D)), Arr(((V)(3.6)), ((V)(4.6))), ((V)("bubble")), ((V)(1D))), Lit(ref _sh[271], _ln[271], ((V)(4D)), ((V)(16D)), ((V)((-6D))), ((V)(0D)), ((V)(700D)), Arr(((V)(1.4)), ((V)(2.4))), Arr(((V)("#fff3a0")), ((V)("#ffffff"))), ((V)("star"))), Lit(ref _sh[272], _ln[272], ((V)(1D)), ((V)(7D)), ((V)((-12D))), ((V)((-2D))), ((V)(1300D)), Arr(((V)(0.8)), ((V)(1.1))), ((V)("heart"))), Lit(ref _sh[273], _ln[273], ((V)(1D)), ((V)(7D)), ((V)((-7D))), ((V)((-1D))), ((V)(1900D)), Arr(((V)(1D)), ((V)(1.3))), Arr(((V)("#8fae55")), ((V)("#a3c266"))), ((V)("wave"))), Lit(ref _sh[274], _ln[274], ((V)(2D)), ((V)(3D)), ((V)((-13D))), ((V)((-4D))), ((V)(900D)), Arr(((V)(1.6)), ((V)(2.6))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[275], _ln[275], ((V)(2D)), ((V)(9D)), ((V)((-3D))), ((V)(0D)), ((V)(1300D)), Arr(((V)(1.6)), ((V)(2.8))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[276], _ln[276], ((V)(1D)), ((V)(2D)), ((V)(20D)), ((V)((-10D))), ((V)(70D)), ((V)(800D)), Arr(((V)(0.7)), ((V)(0.8))), Arr(((V)("#2a1a30"))), ((V)("seed")), ((V)(1D))), Lit(ref _sh[277], _ln[277], ((V)(9D)), ((V)(20D)), ((V)(2D)), ((V)(18D)), ((V)(620D)), Arr(((V)(0.5)), ((V)(1D))), Arr(((V)("#d6f2fc")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[278], _ln[278], ((V)(1D)), ((V)(9D)), ((V)((-11D))), ((V)((-2D))), ((V)(1400D)), Arr(((V)(1D)), ((V)(1D))), Arr(((V)("#8f3cf2")), ((V)("#ff5cc6")), ((V)("#2f7fd6"))), ((V)("note"))), Lit(ref _sh[279], _ln[279], ((V)(1D)), ((V)(0D)), ((V)(2D)), ((V)(20D)), ((V)(900D)), Arr(((V)(1.1)), ((V)(1.1))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[280], _ln[280], ((V)(1D)), ((V)(0D)), ((V)(2.2)), ((V)((-24D))), ((V)(120D)), ((V)(3600D)), Arr(((V)(1D)), ((V)(1.15))), ((V)("duck")), ((V)(1D)), ((V)(1D))), Lit(ref _sh[281], _ln[281], ((V)(3D)), ((V)(8D)), ((V)((-2D))), ((V)(5D)), ((V)(1500D)), Arr(((V)(0.35)), ((V)(0.75))), Arr(((V)("#fff1d6")), ((V)("#d2b6f4")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[282], _ln[282], ((V)(4D)), ((V)(22D)), ((V)((-22D))), ((V)(90D)), ((V)(950D)), Arr(((V)(0.7)), ((V)(0.9))), Arr(((V)("#ffd84a")), ((V)("#7cc8ff")), ((V)("#9be38a")), ((V)("#ffffff")), ((V)("#ff5cc6"))), ((V)("seed"))), Lit(ref _sh[283], _ln[283], ((V)(3D)), ((V)(10D)), ((V)(2D)), ((V)(70D)), ((V)(900D)), Arr(((V)(0.45)), ((V)(0.75))), Arr(((V)("#ffffff")), ((V)("#f2f0ff")), ((V)("#fffbe6"))), ((V)("dot"))), Lit(ref _sh[284], _ln[284], ((V)(3D)), ((V)(14D)), ((V)((-15D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#e8352a")), ((V)("#ff5a4a")), ((V)("#c8241c"))), ((V)("drop"))), Lit(ref _sh[285], _ln[285], ((V)(4D)), ((V)(18D)), ((V)((-20D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.8)), ((V)(1.3))), Arr(((V)("#8a5a3a")), ((V)("#b07a52"))), ((V)("drop"))), Lit(ref _sh[286], _ln[286], ((V)(1D)), ((V)(3D)), ((V)(26D)), ((V)((-3D))), ((V)(0D)), ((V)(1000D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#9ad8cc")), ((V)("#7cc8ff"))), ((V)("wisp")), ((V)(1D))));
DUCK_62 = ((V)("<ellipse cx=\"0.2\" cy=\"-2\" rx=\"3.5\" ry=\"2.3\" fill=\"#e9a512\"/><ellipse cx=\"-0.2\" cy=\"-2.4\" rx=\"3.1\" ry=\"1.9\" fill=\"#ffd43b\"/><path d=\"M-3 -2.6 L-4.5 -4.2 L-2.4 -3.5Z\" fill=\"#ffd43b\"/><path d=\"M-1.6 -2.6 Q0 -1.2 1.4 -2.6\" stroke=\"#e9a512\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"1.95\" cy=\"-4.85\" r=\"1.85\" fill=\"#e9a512\"/><circle cx=\"1.8\" cy=\"-5\" r=\"1.75\" fill=\"#ffd43b\"/><ellipse cx=\"3.7\" cy=\"-4.6\" rx=\"1.05\" ry=\"0.5\" fill=\"#ff8a2a\"/><circle cx=\"2.4\" cy=\"-5.4\" r=\"0.36\" fill=\"#2a1a30\"/><ellipse cx=\"1.1\" cy=\"-5.8\" rx=\"0.6\" ry=\"0.35\" fill=\"#fff8d0\"/><ellipse cx=\"-1.2\" cy=\"-3.3\" rx=\"1\" ry=\"0.4\" fill=\"#fff8d0\" opacity=\"0.8\"/>"));
bub_63 = Fn((V _arrowThis7154, int _argc7144, V x_7150, V y_7151, V r_7152, V op_7153, V[] _rest7145) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N(H423(ToNum(x_7150))).S("\" cy=\"").N(H423(ToNum(y_7151))).S("\" r=\"").N(H423(ToNum(r_7152))).S("\" fill=\"#ffffff\" stroke=\"#cfe8f4\" stroke-width=\"0.35\" opacity=\"").N(H423(ToNum(op_7153))).S("\"/><circle cx=\"").N(H423((ToNum(x_7150) - (ToNum(r_7152) * 0.35)))).S("\" cy=\"").N(H423((ToNum(y_7151) - (ToNum(r_7152) * 0.38)))).S("\" r=\"").N(H423((ToNum(r_7152) * 0.26))).S("\" fill=\"#eaf7ff\" opacity=\"").N(H423(ToNum(op_7153))).S("\"/>").End()));
}, 4, "", true);
blinkC_66 = Fn((V _arrowThis7162, int _argc7155, V t_7161, V _a7158, V _a7159, V _a7160, V[] _rest7156) => {
MC[] _mc7163 = _mc;
return (LtN(t_7161, 0D) ? ((V)(0D)) : (LtN(t_7161, 75D) ? InvokeC(EZ_23, "i", ref _mc7163[805], ((V)((ToNum(t_7161) / 75D)))) : ((V)((LtN(t_7161, 105D) ? 1D : (LtN(t_7161, 240D) ? (1D - ToNum(InvokeC(EZ_23, "o", ref _mc7163[806], ((V)(((ToNum(t_7161) - 105D) / 135D)))))) : 0D))))));
}, 1, "", true);
FX_69 = NewObj(3).Put("sleep", Fn((V _self7164, int _argc7165, V I_7171, V t_7172, V _a7169, V _a7170, V[] _rest7166) => {
IC[] _ic7177 = _ic;
JsStrBuf h_7173 = null;
V x0_7174 = default;
V y0_7175 = default;
if (_self7164.IsNullish) _self7164 = GlobalV;
if ((LtN(t_7172, 2900D) || GtN(t_7172, 8150D))) {
return ((V)(""));
}
h_7173 = JsStrBuf.Local("");
{ V _t7176 = GetC(I_7171, "topW", ref _ic7177[3616]);
{ V _t7178 = ListOf(_t7176);
{ V _t7179 = GetIdx(_t7178, 0D);
x0_7174 = _t7179; }
{ V _t7180 = GetIdx(_t7178, 1D);
y0_7175 = _t7180; }
} }
{
double i_7181 = 0;
i_7181 = 0D;
while (true) {
if (!((i_7181 < 3D))) break;
double u_7183 = 0;
V x_7184 = default;
double y_7185 = 0;
u_7183 = ((((ToNum(t_7172) - 2900D) / 2600D) + (i_7181 / 3D)) % 1D);
x_7184 = Add(Add(Add(x0_7174, ((V)(16D))), ((V)((u_7183 * 14D)))), ((V)((FdLibm.Sin((u_7183 * TAU_12)) * 2D))));
y_7185 = (ToNum(Add(y0_7175, ((V)(4D)))) - (u_7183 * 22D));
h_7173.S("<text x=\"").N(H423(ToNum(x_7184))).S("\" y=\"").N(H423(y_7185)).S("\" font-family=\"Fredoka,sans-serif\" font-weight=\"700\" font-size=\"").N(H423((5D + (u_7183 * 5D)))).S("\" fill=\"#8f3cf2\" stroke=\"#ffffff\" stroke-width=\"0.6\" paint-order=\"stroke\" opacity=\"").N(H423(FdLibm.Sin((System.Math.PI * u_7183)))).S("\">z</text>");
i_7181++;
}
}
return ((V)(h_7173.Str));
return default;
}, 2, "sleep", false)).Put("happy", Fn((V _self7186, int _argc7187, V I_7193, V t_7194, V _a7191, V _a7192, V[] _rest7188) => {
JsStrBuf h_7195 = null;
if (_self7186.IsNullish) _self7186 = GlobalV;
h_7195 = JsStrBuf.Local("");
{
double i_7196 = 0;
i_7196 = 0D;
while (true) {
if (!((i_7196 < 8D))) break;
double a_7198 = 0;
double u_7199 = 0;
double r_7200 = 0;
a_7198 = (((i_7196 / 8D) * TAU_12) + (i_7196 * 0.7));
u_7199 = (((ToNum(t_7194) / 900D) + (i_7196 / 8D)) % 1D);
r_7200 = (36D * (0.55 + (0.45 * u_7199)));
h_7195.S("<path d=\"").V(Call(star4_41, V.Undef, ((V)((50D + (FdLibm.Cos(a_7198) * r_7200)))), ((V)((52D + ((FdLibm.Sin(a_7198) * r_7200) * 0.8)))), ((V)((1.2 + (2.2 * FdLibm.Sin((System.Math.PI * u_7199)))))))).S("\" fill=\"").S((NumTruthy((i_7196 % 2D)) ? "#fff3a0" : "#ffffff")).S("\" opacity=\"").N(H423(FdLibm.Sin((System.Math.PI * u_7199)))).S("\"/>");
i_7196++;
}
}
return ((V)(h_7195.Str));
return default;
}, 2, "happy", false)).Put("surprised", Fn((V _self7201, int _argc7202, V I_7208, V t_7209, V _a7206, V _a7207, V[] _rest7203) => {
MC[] _mc7234 = _mc;
IC[] _ic7216 = _ic;
double u_7210 = 0;
V x0_7211 = default;
V y0_7212 = default;
double a_7213 = 0;
JsStrBuf h_7214 = null;
if (_self7201.IsNullish) _self7201 = GlobalV;
u_7210 = H419(((ToNum(t_7209) - 300D) / 700D), 0D, 1D);
if (((u_7210 <= 0D) || (u_7210 >= 1D))) {
return ((V)(""));
}
{ V _t7215 = GetC(I_7208, "topW", ref _ic7216[3617]);
{ V _t7217 = ListOf(_t7215);
{ V _t7218 = GetIdx(_t7217, 0D);
x0_7211 = _t7218; }
{ V _t7219 = GetIdx(_t7217, 1D);
y0_7212 = _t7219; }
} }
a_7213 = FdLibm.Sin((System.Math.PI * u_7210));
h_7214 = new JsStrBuf("");
InvokeC(Arr(((V)((-34D))), ((V)(0D)), ((V)(34D))), "forEach", ref _mc7234[807], Fn((V _arrowThis7227, int _argc7220, V d_7226, V _a7223, V _a7224, V _a7225, V[] _rest7221) => {
double r_7228 = 0;
double s_7229 = 0;
V x1_7230 = default;
double y1_7231 = 0;
V x2_7232 = default;
double y2_7233 = 0;
r_7228 = (ToNum(d_7226) * D2R_11);
s_7229 = (6D + (u_7210 * 4D));
x1_7230 = Add(x0_7211, ((V)((FdLibm.Sin(r_7228) * s_7229))));
y1_7231 = ((ToNum(y0_7212) - 3D) - (FdLibm.Cos(r_7228) * s_7229));
x2_7232 = Add(x0_7211, ((V)((FdLibm.Sin(r_7228) * (s_7229 + 5D)))));
y2_7233 = ((ToNum(y0_7212) - 3D) - (FdLibm.Cos(r_7228) * (s_7229 + 5D)));
h_7214.S("<path d=\"M").N(H423(ToNum(x1_7230))).S(" ").N(H423(y1_7231)).S(" L").N(H423(ToNum(x2_7232))).S(" ").N(H423(y2_7233)).S("\" stroke=\"#8f3cf2\" stroke-width=\"1.6\" stroke-linecap=\"round\" opacity=\"").N(H423(a_7213)).S("\"/>");
return default;
}, 1, "", true));
return ((V)(h_7214.Str));
return default;
}, 2, "surprised", false)).V;
AOID_71 = 0D;
ALL_76 = New(GV("Set", ref _ic6486[3618]));
raf_77 = ((V)(0D));
last_78 = ((V)(0D));
UID_79 = 0D;
kick_81 = Fn((V _arrowThis7241, int _argc7235, V _a7237, V _a7238, V _a7239, V _a7240, V[] _rest7236) => {
IC[] _ic7242 = _ic;
if (!(Truthy(raf_77))) {
last_78 = ((V)(0D));
raf_77 = Call(GV("requestAnimationFrame", ref _ic7242[3619]), V.Undef, loop_80);
}
return default;
}, 0, "", true);
Call(GV("setInterval", ref _ic6486[3626]), V.Undef, Fn((V _arrowThis7261, int _argc7255, V _a7257, V _a7258, V _a7259, V _a7260, V[] _rest7256) => {
MC[] _mc7263 = _mc;
IC[] _ic7262 = _ic;
V n_7250 = default;
n_7250 = InvokeC(GV("performance", ref _ic7262[3623]), "now", ref _mc7263[809]);
if (Truthy((GetC(ALL_76, "size", ref _ic7262[3624]) is var _t7264 && !Truthy(_t7264) ? _t7264 : (((ToNum(n_7250) - ToNum(last_78)) > 80D) ? V.True : V.False)))) {
V r_7254 = default;
r_7254 = raf_77;
raf_77 = ((V)(0D));
if (Truthy(r_7254)) {
Call(GV("cancelAnimationFrame", ref _ic7262[3625]), V.Undef, r_7254);
}
Call(loop_80, V.Undef, n_7250);
}
return default;
}, 0, "", true), ((V)(50D)));
LPARTS_82 = Arr(Arr(((V)("mane")), ((V)(40D))), Arr(((V)("tail")), ((V)(16D)), ((V)("tube"))), Arr(((V)("body")), ((V)(36D))), Arr(((V)("earL")), ((V)(18D)), ((V)("tube"))), Arr(((V)("earR")), ((V)(18D)), ((V)("tube"))), Arr(((V)("head")), ((V)(40D))), Arr(((V)("armL")), ((V)(16D))), Arr(((V)("armR")), ((V)(16D))), Arr(((V)("footL")), ((V)(13D))), Arr(((V)("footR")), ((V)(13D))));
LOCC_83 = Lit(ref _sh[288], _ln[288], Arr(Arr(((V)("head")), ((V)(0.75))), Arr(((V)("armL")), ((V)(0.6))), Arr(((V)("armR")), ((V)(0.6)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.6)))));
LRECT_84 = ((V)("M-90 -110H190V210H-90Z "));
LOOK0_85 = Lit(ref _sh[289], _ln[289], Arr(((V)(0.75)), ((V)(0.55))), ((V)(0.5)), ((V)(0.42)), ((V)("#fff4dc")), ((V)(1.05)), ((V)(0D)), ((V)(1D)));
MODES_86 = NewObj(4).Put("1", Lit(ref _sh[290], _ln[290], ((V)(0D)))).Put("2", Lit(ref _sh[291], _ln[291], ((V)(0.7)), ((V)("#4a3a2e")))).Put("3", Lit(ref _sh[292], _ln[292], ((V)(1.05)), ((V)("#4a3a2e")))).Put("4", Lit(ref _sh[293], _ln[293], ((V)(1.05)), V.Null)).V;
LOOK_87 = 4D;
rgbP_88 = FnTup((V _arrowThis7272, int _argc7265, V c_7271, V _a7268, V _a7269, V _a7270, V[] _rest7266) => {
MC[] _mc7277 = _mc;
V m_7273 = default;
V h_7274 = default;
V x_7275 = default;
m_7273 = InvokeC(((V)(ToStrS((c_7271 is var _t7276 && Truthy(_t7276) ? _t7276 : ((V)("")))))), "match", ref _mc7277[810], NewRegExp(RX15, "rgba?\\(([\\d.]+),\\s*([\\d.]+),\\s*([\\d.]+)", ""));
if (Truthy(m_7273)) {
return new Tup(((V)(ToNum(GetI(m_7273, 1)))), ((V)(ToNum(GetI(m_7273, 2)))), ((V)(ToNum(GetI(m_7273, 3)))));
}
h_7274 = InvokeC(((V)(ToStrS((c_7271 is var _t7278 && Truthy(_t7278) ? _t7278 : ((V)("")))))), "match", ref _mc7277[811], NewRegExp(RX16, "^#([\\da-f]{3}|[\\da-f]{6})$", "i"));
if (!(Truthy(h_7274))) {
return Tup.Of(V.Null);
}
x_7275 = GetI(h_7274, 1);
if (SEqN(GetLen(x_7275), 3D)) {
x_7275 = InvokeC(x_7275, "replace", ref _mc7277[812], NewRegExp(RX17, ".", "g"), ((V)("$&$&")));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(2D)), ((V)(4D))), "map", ref _mc7277[814], Fn((V _arrowThis7286, int _argc7279, V i_7285, V _a7282, V _a7283, V _a7284, V[] _rest7280) => {
MC[] _mc7287 = _mc;
return ((V)(ParseInt(InvokeC(x_7275, "slice", ref _mc7287[813], i_7285, Add(i_7285, ((V)(2D)))), ((V)(16D)))));
}, 1, "", true)));
return default;
}, 1, "", true);
lineOf_92 = Fn((V _arrowThis7295, int _argc7288, V c_7294, V _a7291, V _a7292, V _a7293, V[] _rest7289) => {
V h_7296 = default;
V s_7297 = default;
V l_7298 = default;
{ Tup _t7299 = CallT(hsl_90, V.Undef, c_7294).Listed();
h_7296 = _t7299.Get(0);
s_7297 = _t7299.Get(1);
l_7298 = _t7299.Get(2);
}
if (LtN(s_7297, 0.1)) {
h_7296 = (LtN(s_7297, 0.03) ? ((V)(0.08)) : h_7296);
s_7297 = ((V)(0.22));
}
return Call(hex_91, V.Undef, Arr(h_7296, ((V)(Min(1D, ((ToNum(s_7297) * 1.12) + 0.06)))), ((V)(Max(0.1, Min(0.42, (ToNum(l_7298) * 0.42)))))));
return default;
}, 1, "", true);
shadeOf_93 = Fn((V _arrowThis7307, int _argc7300, V c_7306, V _a7303, V _a7304, V _a7305, V[] _rest7301) => {
V h_7308 = default;
V s_7309 = default;
V l_7310 = default;
{ Tup _t7311 = CallT(hsl_90, V.Undef, c_7306).Listed();
h_7308 = _t7311.Get(0);
s_7309 = _t7311.Get(1);
l_7310 = _t7311.Get(2);
}
return Call(hex_91, V.Undef, Arr(h_7308, ((V)(Min(1D, ((ToNum(s_7309) * 1.05) + 0.05)))), ((V)((ToNum(l_7310) * 0.55)))));
return default;
}, 1, "", true);
mixHex_94 = Fn((V _arrowThis7321, int _argc7312, V a_7318, V b_7319, V t_7320, V _a7317, V[] _rest7313) => {
MC[] _mc7333 = _mc;
V A_7322 = default;
V B_7323 = default;
A_7322 = Call(rgbP_88, V.Undef, a_7318);
B_7323 = Call(rgbP_88, V.Undef, b_7319);
return Call(hex_91, V.Undef, Call(hsl_90, V.Undef, InvokeC(A_7322, "map", ref _mc7333[815], Fn((V _arrowThis7332, int _argc7324, V v_7330, V i_7331, V _a7328, V _a7329, V[] _rest7325) => {
return Add(v_7330, ((V)(((ToNum(GetK(B_7323, i_7331)) - ToNum(v_7330)) * ToNum(t_7320)))));
}, 2, "", true))));
return default;
}, 3, "", true);
FACE_96 = New(GV("Map", ref _ic6486[3627]));
SVGNS_101 = ((V)("http://www.w3.org/2000/svg"));
FIDGETS_107 = Arr();
FIDK_108 = NewObj(0).V;
PRESS_109 = NewObj(0).V;
REL_110 = NewObj(0).V;
SetC(GV("window", ref _ic6486[3633]), "RiveRig", Lit(ref _sh[294], _ln[294], ((V)(2D)), extOn_18, Fn((V _arrowThis7341, int _argc7334, V m_7340, V _a7337, V _a7338, V _a7339, V[] _rest7335) => {
ARMX_20 = (GtN(m_7340, 0D) ? 1D : (LtN(m_7340, 0D) ? (-1D) : 0D));
return default;
}, 1, "setArmExt", true), Fn((V _arrowThis7348, int _argc7342, V _a7344, V _a7345, V _a7346, V _a7347, V[] _rest7343) => {
return ((V)(ARMX_20));
}, 0, "armExt", true), Fn((V _arrowThis7356, int _argc7349, V m_7355, V _a7352, V _a7353, V _a7354, V[] _rest7350) => {
MC[] _mc7369 = _mc;
LOOK_87 = (SEq(m_7355, (true ? V.True : V.False)) ? 4D : (SEq(m_7355, (false ? V.True : V.False)) ? 0D : Max(0D, Min(4D, ((double)(ToInt32(ToNum(m_7355)) | ToInt32(0D)))))));
InvokeC(ALL_76, "forEach", ref _mc7369[817], Fn((V _arrowThis7364, int _argc7357, V I_7363, V _a7360, V _a7361, V _a7362, V[] _rest7358) => {
MC[] _mc7366 = _mc;
IC[] _ic7365 = _ic;
Call(applyLook_97, V.Undef, I_7363);
try {
Call(tick_67, V.Undef, I_7363, InvokeC(GV("performance", ref _ic7365[3628]), "now", ref _mc7366[816]), ((V)(0.016)));
} catch (System.Exception _ex7367) {
V e_7368 = default;
e_7368 = Caught(_ex7367);

}
return default;
}, 1, "", true));
return default;
}, 1, "setLook", true), Fn((V _arrowThis7376, int _argc7370, V _a7372, V _a7373, V _a7374, V _a7375, V[] _rest7371) => {
return ((V)(LOOK_87));
}, 0, "look", true), lineOf_92, HYAW_49, SOFT_50, DEFS_42, mount_106, STATES_46, REST_43, FIDGETS_107, FIDK_108, PRESS_109, REL_110, PRE_57, EZ_23, kv_24, r2_14, star4_41, clamp_13, SM_16, Fn((V _arrowThis7384, int _argc7377, V o_7383, V _a7380, V _a7381, V _a7382, V[] _rest7378) => {
return Object_assign(STATES_46, o_7383);
}, 1, "add", true), emit_59, Fn((V _arrowThis7392, int _argc7385, V I_7391, V _a7388, V _a7389, V _a7390, V[] _rest7386) => {
MC[] _mc7394 = _mc;
IC[] _ic7393 = _ic;
try {
Call(tick_67, V.Undef, I_7391, InvokeC(GV("performance", ref _ic7393[3629]), "now", ref _mc7394[818]), ((V)(0.016)));
} catch (System.Exception _ex7395) {
V e_7396 = default;
e_7396 = Caught(_ex7395);
if (!(Truthy(GetC(I_7391, "err", ref _ic7393[3630])))) {
SetC(I_7391, "err", ((V)(1D)), ref _ic7393[3631]);
InvokeC(GV("console", ref _ic7393[3632]), "error", ref _mc7394[819], ((V)("RiveRig")), e_7396);
}
}
return default;
}, 1, "tick1", true)), ref _ic6486[3634]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
