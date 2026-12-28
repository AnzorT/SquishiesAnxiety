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
        // vis (rive-rig.js:683), called directly
        static double H1309(double z_1297) { return H417(((z_1297 - 1.5) / 6D)); }
        // lerp (rive-rig.js:20), called directly
        static double H2478(double a_2479, double b_2480, double t_2481) { return (a_2479 + ((b_2480 - a_2479) * t_2481)); }
        // hs (rive-rig.js:1107), called directly
        static double H3971(double i_3944) { return ((((FdLibm.Sin(((i_3944 * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D); }
        // wrap (rive-rig.js:84), called directly
        static double H6879(double a_6860) { return FdLibm.Atan2(FdLibm.Sin(a_6860), FdLibm.Cos(a_6860)); }
        // clamp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_clamp(double p0, double p1, double p2) => H419(p0, p1, p2);
        // SM, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_SM(double p0) => H417(p0);
        // r2, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_r2(double p0) => H423(p0);
        // lerp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_lerp(double p0, double p1, double p2) => H2478(p0, p1, p2);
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
_ic = NewIC(3700);
_mc = NewMC(822);
_sh = new Shape[298];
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
new string[] { "eyeL", "eyeR", "nose", "earL", "earR", "tail", "footL", "footR" },
new string[] { "r", "x", "y" },
new string[] { "x", "y" },
new string[] { "n", "at" },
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
IC[] _ic6545 = _ic;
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
if (Truthy((((GetC(I_809, "follow", ref _ic841[339]) is var _t862 && !Truthy(_t862) ? _t862 : GetC(I_809, "holdOn", ref _ic841[340])) is var _t863 && !Truthy(_t863) ? _t863 : GetC(I_809, "fPend", ref _ic841[341])) is var _t864 && !Truthy(_t864) ? _t864 : (((ToNum(now_810) - ToNum(GetC(GetC(I_809, "fPend", ref _ic841[342]), "at", ref _ic841[343]))) >= 90D) ? V.True : V.False)))) {
V hn_865 = default;
V ns_866 = default;
hn_865 = GetC(GetC(I_809, "fPend", ref _ic841[344]), "n", ref _ic841[345]);
ns_866 = Call(SO_812, V.Undef, hn_865);
SetC(I_809, "fPend", V.Null, ref _ic841[346]);
if (Truthy((ns_866 is var _t867 && !Truthy(_t867) ? _t867 : GetC(ns_866, "hold", ref _ic841[347])))) {
V A_868 = default;
double L_869 = 0;
double t0_870 = 0;
double tt_871 = 0;
V pa_872 = default;
double c_873 = 0;
V tw_874 = default;
A_868 = GetI(GetC(ns_866, "hold", ref _ic841[348]), 0);
L_869 = (ToNum(GetI(GetC(ns_866, "hold", ref _ic841[349]), 1)) - ToNum(A_868));
t0_870 = Min(ToNum(GetC(I_809, "pressT", ref _ic841[350])), (ToNum(now_810) - ToNum(A_868)));
tt_871 = (ToNum(now_810) - t0_870);
pa_872 = GetC(I_809, "prsAt", ref _ic841[351]);
Call(setState_53, V.Undef, I_809, hn_865, now_810);
SetC(I_809, "prev", Lit(ref _sh[12], _ln[12], GetC(I_809, "lastP", ref _ic841[352])), ref _ic841[353]);
SetC(I_809, "bd", ((V)(220D)), ref _ic841[354]);
SetC(GetC(I_809, "cur", ref _ic841[355]), "t0", ((V)(t0_870)), ref _ic841[356]);
SetC(I_809, "prsAt", pa_872, ref _ic841[357]);
SetC(I_809, "evC", ((V)(0D)), ref _ic841[358]);
c_873 = (Gt(((V)(tt_871)), A_868) ? System.Math.Floor(((tt_871 - ToNum(A_868)) / L_869)) : 0D);
tw_874 = (Gt(((V)(tt_871)), A_868) ? Add(A_868, ((V)(((tt_871 - ToNum(A_868)) % L_869)))) : ((V)(tt_871)));
SetC(I_809, "hcy", ((V)(c_873)), ref _ic841[359]);
InvokeC((GetC(ns_866, "ev", ref _ic841[361]) is var _t885 && Truthy(_t885) ? _t885 : Arr()), "forEach", ref _mc861[68], Fn((V _arrowThis883, int _argc875, V e_881, V i_882, V _a879, V _a880, V[] _rest876) => {
IC[] _ic884 = _ic;
if (Lt(GetI(e_881, 0), tw_874)) {
SetK(GetC(I_809, "evF", ref _ic884[360]), i_882, ((V)(1D)));
}
return default;
}, 2, "", true));
st_813 = ns_866;
t_814 = ((V)(tt_871));
}
}
if (Truthy(((GetC(st_813, "hold", ref _ic841[362]) is var _t886 && !Truthy(_t886) ? _t886 : GetC(I_809, "holdOn", ref _ic841[363])) is var _t887 && !Truthy(_t887) ? _t887 : (Gt(t_814, GetI(GetC(st_813, "hold", ref _ic841[364]), 0)) ? V.True : V.False)))) {
V A_888 = default;
double L_889 = 0;
double c_890 = 0;
A_888 = GetI(GetC(st_813, "hold", ref _ic841[365]), 0);
L_889 = (ToNum(GetI(GetC(st_813, "hold", ref _ic841[366]), 1)) - ToNum(A_888));
c_890 = System.Math.Floor(((ToNum(t_814) - ToNum(A_888)) / L_889));
t_814 = Add(A_888, ((V)(((ToNum(t_814) - ToNum(A_888)) % L_889))));
if (!SEqN(GetC(I_809, "hcy", ref _ic841[367]), c_890)) {
SetC(I_809, "hcy", ((V)(c_890)), ref _ic841[368]);
InvokeC((GetC(st_813, "ev", ref _ic841[370]) is var _t901 && Truthy(_t901) ? _t901 : Arr()), "forEach", ref _mc861[69], Fn((V _arrowThis899, int _argc891, V e_897, V i_898, V _a895, V _a896, V[] _rest892) => {
IC[] _ic900 = _ic;
if ((Ge(GetI(e_897, 0), A_888) && Lt(GetI(e_897, 0), Add(A_888, ((V)(L_889)))))) {
DeleteK(GetC(I_809, "evF", ref _ic900[369]), i_898);
}
return default;
}, 2, "", true));
SetC(I_809, "emL", NewObj(0).V, ref _ic841[371]);
}
}
if (Truthy((GetC(st_813, "dur", ref _ic841[372]) is var _t902 && !Truthy(_t902) ? _t902 : (Ge(t_814, GetC(st_813, "dur", ref _ic841[373])) ? V.True : V.False)))) {
Call(setState_53, V.Undef, I_809, (Truthy(GetLen(GetC(I_809, "queue", ref _ic841[376]))) ? InvokeC(GetC(I_809, "queue", ref _ic841[374]), "shift", ref _mc861[70]) : (GetC(st_813, "next", ref _ic841[375]) is var _t903 && Truthy(_t903) ? _t903 : ((V)("idle")))), now_810, (true ? V.True : V.False));
st_813 = Call(SO_812, V.Undef, GetC(GetC(I_809, "cur", ref _ic841[377]), "name", ref _ic841[378]));
t_814 = ((V)(0D));
}
FL_815 = (Truthy(GetC(GV("window", ref _ic841[388]), "SquishConfig", ref _ic841[389])) ? InvokeC(GetC(GV("window", ref _ic841[383]), "SquishConfig", ref _ic841[384]), "filter", ref _mc861[71], GetC(I_809, "ak", ref _ic841[379]), (((GetC(I_809, "hfid", ref _ic841[380]) is var _t904 && !Truthy(_t904) ? _t904 : GetC(I_809, "key", ref _ic841[381])) is var _t905 && !Truthy(_t905) ? _t905 : GetK(FIDK_108, GetC(I_809, "key", ref _ic841[382]))) is var _t906 && Truthy(_t906) ? _t906 : FIDGETS_107)) : (((GetC(I_809, "hfid", ref _ic841[385]) is var _t907 && !Truthy(_t907) ? _t907 : GetC(I_809, "key", ref _ic841[386])) is var _t908 && !Truthy(_t908) ? _t908 : GetK(FIDK_108, GetC(I_809, "key", ref _ic841[387]))) is var _t909 && Truthy(_t909) ? _t909 : FIDGETS_107));
if (Truthy((((((SEqS(GetC(GetC(I_809, "cur", ref _ic841[390]), "name", ref _ic841[391]), "idle") ? V.True : V.False) is var _t910 && !Truthy(_t910) ? _t910 : GetC(I_809, "fidgets", ref _ic841[392])) is var _t911 && !Truthy(_t911) ? _t911 : (!(Truthy(GetC(I_809, "press", ref _ic841[393]))) ? V.True : V.False)) is var _t912 && !Truthy(_t912) ? _t912 : (!(Truthy(GetC(I_809, "down", ref _ic841[394]))) ? V.True : V.False)) is var _t913 && !Truthy(_t913) ? _t913 : GetLen(FL_815)))) {
if (!(Truthy(GetC(I_809, "fidAt", ref _ic841[395])))) {
SetC(I_809, "fidAt", Add(now_810, ((V)((Truthy(GetC(I_809, "hfid", ref _ic841[398])) ? (3200D + (ToNum(InvokeC(GV("Math", ref _ic841[396]), "random", ref _mc861[72])) * 3600D)) : (4200D + (ToNum(InvokeC(GV("Math", ref _ic841[397]), "random", ref _mc861[73])) * 4200D)))))), ref _ic841[399]);
} else {
if (Gt(now_810, GetC(I_809, "fidAt", ref _ic841[400]))) {
V f_914 = default;
SetC(I_809, "fidAt", ((V)(0D)), ref _ic841[401]);
f_914 = V.Undef;
do {
f_914 = GetIdx(FL_815, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic841[402]), "random", ref _mc861[74])) * ToNum(GetLen(FL_815)))));
} while ((GtN(GetLen(FL_815), 1D) && SEq(f_914, GetC(I_809, "lastFid", ref _ic841[403]))));
SetC(I_809, "lastFid", f_914, ref _ic841[404]);
Call(setState_53, V.Undef, I_809, f_914, now_810, (true ? V.True : V.False));
st_813 = Call(SO_812, V.Undef, f_914);
t_814 = ((V)(0D));
}
}
} else {
if (!SEqS(GetC(GetC(I_809, "cur", ref _ic841[405]), "name", ref _ic841[406]), "idle")) {
SetC(I_809, "fidAt", ((V)(0D)), ref _ic841[407]);
}
}
if (Truthy(GetC(st_813, "emit", ref _ic841[408]))) {
V tl_915 = default;
tl_915 = (Truthy(GetC(st_813, "loop", ref _ic841[410])) ? ((V)((ToNum(t_814) % ToNum(GetC(st_813, "loop", ref _ic841[409]))))) : t_814);
InvokeC(GetC(st_813, "emit", ref _ic841[413]), "forEach", ref _mc861[75], Fn((V _arrowThis924, int _argc916, V m_922, V i_923, V _a920, V _a921, V[] _rest917) => {
IC[] _ic925 = _ic;
if (((Ge(tl_915, GetI(m_922, 0)) && Le(tl_915, GetI(m_922, 1))) && Ge(((V)((ToNum(now_810) - ToNum((GetK(GetC(I_809, "emL", ref _ic925[411]), i_923) is var _t926 && Truthy(_t926) ? _t926 : ((V)(0D))))))), GetI(m_922, 2)))) {
SetK(GetC(I_809, "emL", ref _ic925[412]), i_923, now_810);
Call(emit_59, V.Undef, I_809, GetI(m_922, 3), GetI(m_922, 4), GetI(m_922, 5));
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(st_813, "ev", ref _ic841[414]))) {
double c_927 = 0;
V tl_928 = default;
c_927 = (Truthy(GetC(st_813, "loop", ref _ic841[416])) ? System.Math.Floor((ToNum(t_814) / ToNum(GetC(st_813, "loop", ref _ic841[415])))) : 0D);
tl_928 = (Truthy(GetC(st_813, "loop", ref _ic841[418])) ? ((V)((ToNum(t_814) % ToNum(GetC(st_813, "loop", ref _ic841[417]))))) : t_814);
if (!SEqN(GetC(I_809, "evC", ref _ic841[419]), c_927)) {
SetC(I_809, "evC", ((V)(c_927)), ref _ic841[420]);
SetC(I_809, "evF", NewObj(0).V, ref _ic841[421]);
}
InvokeC(GetC(st_813, "ev", ref _ic841[424]), "forEach", ref _mc861[76], Fn((V _arrowThis937, int _argc929, V e_935, V i_936, V _a933, V _a934, V[] _rest930) => {
IC[] _ic938 = _ic;
if ((Ge(tl_928, GetI(e_935, 0)) && !(Truthy(GetK(GetC(I_809, "evF", ref _ic938[422]), i_936))))) {
SetK(GetC(I_809, "evF", ref _ic938[423]), i_936, ((V)(1D)));
Call(fire_54, V.Undef, I_809, e_935, now_810);
}
return default;
}, 2, "", true));
}
P_816 = Call(poseAt_51, V.Undef, GetC(GetC(I_809, "cur", ref _ic841[425]), "name", ref _ic841[426]), t_814, GetC(I_809, "key", ref _ic841[427]));
if (Truthy(GetC(I_809, "prev", ref _ic841[428]))) {
V w_939 = default;
w_939 = InvokeC(EZ_23, "io", ref _mc861[77], ((V)(H419(((ToNum(now_810) - ToNum(GetC(I_809, "bt0", ref _ic841[429]))) / ToNum(GetC(I_809, "bd", ref _ic841[430]))), 0D, 1D))));
if (GeN(w_939, 1D)) {
SetC(I_809, "prev", V.Null, ref _ic841[431]);
} else {
V Q_940 = default;
Q_940 = (GetC(GetC(I_809, "prev", ref _ic841[432]), "frozen", ref _ic841[433]) is var _t941 && Truthy(_t941) ? _t941 : Call(poseAt_51, V.Undef, GetC(GetC(I_809, "prev", ref _ic841[434]), "name", ref _ic841[435]), ((V)((ToNum(now_810) - ToNum(GetC(GetC(I_809, "prev", ref _ic841[436]), "t0", ref _ic841[437]))))), GetC(I_809, "key", ref _ic841[438])));
{
foreach (V _k942 in ForInKeys(P_816)) {
V k_943 = default;
k_943 = _k942;
if (SEqS(k_943, "spin")) {
double d_944 = 0;
d_944 = (ToNum(GetC(P_816, "spin", ref _ic841[439])) - ToNum(GetC(Q_940, "spin", ref _ic841[440])));
d_944 = ((((d_944 % 360D) + 540D) % 360D) - 180D);
SetC(P_816, "spin", Add(GetC(Q_940, "spin", ref _ic841[441]), ((V)((d_944 * ToNum(w_939))))), ref _ic841[442]);
} else {
SetK(P_816, k_943, Call(lerp_15, V.Undef, (GetK(Q_940, k_943).IsNullish ? GetK(P_816, k_943) : GetK(Q_940, k_943)), GetK(P_816, k_943), w_939));
}
}
}
}
}
if (Truthy(GetC(I_809, "ext", ref _ic841[443]))) {
{
foreach (V _k945 in ForInKeys(GetC(I_809, "ext", ref _ic841[444]))) {
V k_946 = default;
k_946 = _k945;
SetK(P_816, k_946, Add((GetK(P_816, k_946) is var _t947 && Truthy(_t947) ? _t947 : ((V)(0D))), GetK(GetC(I_809, "ext", ref _ic841[445]), k_946)));
}
}
}
SetC(I_809, "lastP", Object_assign(NewObj(0).V, P_816), ref _ic841[446]);
InvokeC(GetC(I_809, "flw", ref _ic841[448]), "step", ref _mc861[78], ((V)((Truthy(GetC(st_813, "look", ref _ic841[447])) ? 1D : 0D))), dt_811);
lw_817 = H419(ToNum(GetC(GetC(I_809, "flw", ref _ic841[449]), "v", ref _ic841[450])), 0D, 1D);
tx_818 = ((V)(0D));
ty_819 = ((V)(0D));
if (Truthy(GetC(I_809, "ptr", ref _ic841[451]))) {
tx_818 = GetC(GetC(I_809, "ptr", ref _ic841[452]), "x", ref _ic841[453]);
ty_819 = GetC(GetC(I_809, "ptr", ref _ic841[454]), "y", ref _ic841[455]);
} else {
if (Gt(now_810, GetC(I_809, "glAt", ref _ic841[456]))) {
V g_948 = default;
g_948 = (LtN(InvokeC(GV("Math", ref _ic841[459]), "random", ref _mc861[81]), 0.3) ? Arr(((V)(0D)), ((V)(0D))) : Arr(((V)((((ToNum(InvokeC(GV("Math", ref _ic841[457]), "random", ref _mc861[79])) * 2D) - 1D) * 0.9))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic841[458]), "random", ref _mc861[80])) - 0.5) * 0.7)))));
if (((System.Math.Abs((ToNum(GetI(g_948, 0)) - ToNum(GetI(GetC(I_809, "gl", ref _ic841[460]), 0)))) > 0.9) && ((ToNum(now_810) - ToNum(GetC(I_809, "blinkT", ref _ic841[461]))) > 800D))) {
SetC(I_809, "blinkT", Add(now_810, ((V)(60D))), ref _ic841[462]);
SetC(I_809, "dbl", (false ? V.True : V.False), ref _ic841[463]);
}
SetC(I_809, "gl", g_948, ref _ic841[464]);
SetC(I_809, "glAt", Add(Add(now_810, ((V)(1400D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic841[465]), "random", ref _mc861[82])) * 2600D)))), ref _ic841[466]);
}
tx_818 = GetI(GetC(I_809, "gl", ref _ic841[467]), 0);
ty_819 = GetI(GetC(I_809, "gl", ref _ic841[468]), 1);
}
InvokeC(GetC(I_809, "fex", ref _ic841[469]), "step", ref _mc861[83], tx_818, dt_811);
InvokeC(GetC(I_809, "fey", ref _ic841[470]), "step", ref _mc861[84], ty_819, dt_811);
InvokeC(GetC(I_809, "fhx", ref _ic841[471]), "step", ref _mc861[85], tx_818, dt_811);
InvokeC(GetC(I_809, "fhy", ref _ic841[472]), "step", ref _mc861[86], ty_819, dt_811);
if (Truthy(InvokeC(HYAW_49, "has", ref _mc861[87], GetC(I_809, "key", ref _ic841[473])))) {
OpSetC(P_816, "hyaw", 0, ((V)(((ToNum(GetC(GetC(I_809, "fhx", ref _ic841[474]), "v", ref _ic841[475])) * 0.62) * lw_817))), ref _ic841[476]);
OpSetC(P_816, "turn", 0, ((V)(((ToNum(GetC(GetC(I_809, "fhx", ref _ic841[477]), "v", ref _ic841[478])) * 0.06) * lw_817))), ref _ic841[479]);
} else {
OpSetC(P_816, "turn", 0, ((V)(((ToNum(GetC(GetC(I_809, "fhx", ref _ic841[480]), "v", ref _ic841[481])) * 0.6) * lw_817))), ref _ic841[482]);
}
OpSetC(P_816, "lx", 0, ((V)((ToNum(GetC(GetC(I_809, "fex", ref _ic841[483]), "v", ref _ic841[484])) * lw_817))), ref _ic841[485]);
OpSetC(P_816, "ly", 0, ((V)((ToNum(GetC(GetC(I_809, "fey", ref _ic841[486]), "v", ref _ic841[487])) * lw_817))), ref _ic841[488]);
OpSetC(P_816, "pitch", 1, ((V)(((ToNum(GetC(GetC(I_809, "fhy", ref _ic841[489]), "v", ref _ic841[490])) * 0.35) * lw_817))), ref _ic841[491]);
OpSetC(P_816, "htilt", 0, ((V)(((ToNum(GetC(GetC(I_809, "fhx", ref _ic841[492]), "v", ref _ic841[493])) * 2.5) * lw_817))), ref _ic841[494]);
if (Gt(now_810, GetC(I_809, "blinkAt", ref _ic841[495]))) {
SetC(I_809, "blinkT", now_810, ref _ic841[496]);
SetC(I_809, "dbl", (LtN(InvokeC(GV("Math", ref _ic841[497]), "random", ref _mc861[88]), 0.2) ? V.True : V.False), ref _ic841[498]);
SetC(I_809, "blinkAt", Add(Add(now_810, ((V)(2200D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic841[499]), "random", ref _mc861[89])) * 3200D)))), ref _ic841[500]);
}
if (!(Truthy(GetC(st_813, "noBlink", ref _ic841[501])))) {
V b_949 = default;
b_949 = Call(blinkC_66, V.Undef, ((V)((ToNum(now_810) - ToNum(GetC(I_809, "blinkT", ref _ic841[502]))))));
if (Truthy(GetC(I_809, "dbl", ref _ic841[503]))) {
b_949 = ((V)(Max(ToNum(b_949), ToNum(Call(blinkC_66, V.Undef, ((V)(((ToNum(now_810) - ToNum(GetC(I_809, "blinkT", ref _ic841[504]))) - 260D))))))));
}
SetC(P_816, "close", ((V)(Max(ToNum(GetC(P_816, "close", ref _ic841[505])), ToNum(b_949)))), ref _ic841[506]);
}
sqz0_820 = ((GetC(I_809, "press", ref _ic841[507]) is var _t950 && !Truthy(_t950) ? _t950 : (!(Truthy(GetC(I_809, "holdOn", ref _ic841[508]))) ? V.True : V.False)) is var _t951 && !Truthy(_t951) ? _t951 : (!(Truthy(GetC(I_809, "holdBroke", ref _ic841[509]))) ? V.True : V.False));
SetC(GetC(I_809, "fp", ref _ic841[510]), "w", ((V)((Truthy(sqz0_820) ? 14D : 28D))), ref _ic841[511]);
InvokeC(GetC(I_809, "fp", ref _ic841[512]), "step", ref _mc861[90], ((V)((Truthy(sqz0_820) ? 1D : 0D))), dt_811);
pv_821 = H419(ToNum(GetC(GetC(I_809, "fp", ref _ic841[513]), "v", ref _ic841[514])), 0D, 1.05);
ht_822 = (Truthy(sqz0_820) ? (ToNum(now_810) - ToNum(GetC(I_809, "pressT", ref _ic841[515]))) : 0D);
if ((pv_821 > 0.001)) {
V PR_952 = default;
OpSetC(P_816, "sq", 0, ((V)((pv_821 * (0.34 + (0.06 * H419((ht_822 / 2000D), 0D, 1D)))))), ref _ic841[516]);
SetC(P_816, "hap", ((V)(Max(ToNum(GetC(P_816, "hap", ref _ic841[517])), (pv_821 * 0.85)))), ref _ic841[518]);
OpSetC(P_816, "armL", 0, ((V)((pv_821 * 22D))), ref _ic841[519]);
OpSetC(P_816, "armR", 0, ((V)((pv_821 * 22D))), ref _ic841[520]);
OpSetC(P_816, "earL", 0, ((V)((pv_821 * 14D))), ref _ic841[521]);
OpSetC(P_816, "earR", 0, ((V)((pv_821 * 14D))), ref _ic841[522]);
SetC(P_816, "blush", ((V)(Max(ToNum(GetC(P_816, "blush", ref _ic841[523])), (pv_821 * H419(((ht_822 - 400D) / 900D), 0D, 1D))))), ref _ic841[524]);
if ((ht_822 > 1300D)) {
OpSetC(P_816, "x", 0, ((V)(((FdLibm.Sin((ToNum(now_810) / 24D)) * 0.22) * pv_821))), ref _ic841[525]);
}
PR_952 = (GetC(I_809, "key", ref _ic841[526]) is var _t953 && !Truthy(_t953) ? _t953 : GetK(PRESS_109, GetC(I_809, "key", ref _ic841[527])));
if (Truthy(PR_952)) {
{
foreach (V _k954 in ForInKeys(PR_952)) {
V k_955 = default;
k_955 = _k954;
OpSetK(P_816, k_955, 0, ((V)((pv_821 * ToNum(GetK(PR_952, k_955))))));
}
}
}
}
SetC(I_809, "dent", V.Null, ref _ic841[528]);
SetC(I_809, "shots", InvokeC(GetC(I_809, "shots", ref _ic841[539]), "filter", ref _mc861[91], Fn((V _arrowThis963, int _argc956, V s_962, V _a959, V _a960, V _a961, V[] _rest957) => {
IC[] _ic965 = _ic;
double u_964 = 0;
u_964 = (ToNum(now_810) - ToNum(GetC(s_962, "t0", ref _ic965[529])));
if (Gt(((V)(u_964)), GetC(GetC(s_962, "S", ref _ic965[530]), "dur", ref _ic965[531]))) {
return (false ? V.True : V.False);
}
{
foreach (V _k966 in ForInKeys(GetC(GetC(s_962, "S", ref _ic965[532]), "k", ref _ic965[533]))) {
V k_967 = default;
k_967 = _k966;
V v_968 = default;
v_968 = Call(kv_24, V.Undef, GetK(GetC(GetC(s_962, "S", ref _ic965[534]), "k", ref _ic965[535]), k_967), ((V)(u_964)));
if (SEqS(k_967, "dent")) {
SetC(I_809, "dent", Lit(ref _sh[13], _ln[13], GetC(s_962, "x", ref _ic965[536]), GetC(s_962, "y", ref _ic965[537]), v_968), ref _ic965[538]);
} else {
OpSetK(P_816, k_967, 0, v_968);
}
}
}
return (true ? V.True : V.False);
return default;
}, 1, "", true)), ref _ic841[540]);
if (Truthy((((GtN(GetC(P_816, "prs", ref _ic841[541]), 0.01) ? V.True : V.False) is var _t969 && !Truthy(_t969) ? _t969 : GetC(I_809, "prsAt", ref _ic841[542])) is var _t970 && !Truthy(_t970) ? _t970 : ((!(Truthy(GetC(I_809, "dent", ref _ic841[543]))) || Lt(GetC(GetC(I_809, "dent", ref _ic841[544]), "a", ref _ic841[545]), GetC(P_816, "prs", ref _ic841[546]))) ? V.True : V.False)))) {
SetC(I_809, "dent", Lit(ref _sh[14], _ln[14], GetI(GetC(I_809, "prsAt", ref _ic841[547]), 0), GetI(GetC(I_809, "prsAt", ref _ic841[548]), 1), GetC(P_816, "prs", ref _ic841[549]), ((V)(1.7))), ref _ic841[550]);
}
if (Truthy(GetC(I_809, "spinTw", ref _ic841[551]))) {
double u_971 = 0;
u_971 = H419(((ToNum(now_810) - ToNum(GetC(GetC(I_809, "spinTw", ref _ic841[552]), "t0", ref _ic841[553]))) / ToNum(GetC(GetC(I_809, "spinTw", ref _ic841[554]), "d", ref _ic841[555]))), 0D, 1D);
SetC(I_809, "spinOff", Call(lerp_15, V.Undef, GetC(GetC(I_809, "spinTw", ref _ic841[560]), "from", ref _ic841[561]), GetC(GetC(I_809, "spinTw", ref _ic841[562]), "to", ref _ic841[563]), InvokeC(EZ_23, "bk", ref _mc861[93], ((V)(u_971)))), ref _ic841[564]);
if ((u_971 >= 1D)) {
SetC(I_809, "spinOff", ((V)((ToNum(GetC(GetC(I_809, "spinTw", ref _ic841[565]), "to", ref _ic841[566])) % 360D))), ref _ic841[567]);
SetC(I_809, "spinTw", V.Null, ref _ic841[568]);
}
}
OpSetC(P_816, "spin", 0, GetC(I_809, "spinOff", ref _ic841[569]), ref _ic841[570]);
InvokeC(GetC(I_809, "fs", ref _ic841[572]), "step", ref _mc861[94], GetC(P_816, "sq", ref _ic841[571]), dt_811);
SetC(I_809, "hs", ((V)(H419(((ToNum(GetC(GetC(I_809, "fs", ref _ic841[573]), "v", ref _ic841[574])) - ToNum(GetC(P_816, "sq", ref _ic841[575]))) * 0.55), (-0.12), 0.12))), ref _ic841[576]);
hx_823 = Add(Add(Add(GetC(P_816, "x", ref _ic841[577]), GetC(P_816, "lean", ref _ic841[578])), ((V)((ToNum(GetC(P_816, "tilt", ref _ic841[579])) * 0.9)))), ((V)((ToNum(GetC(P_816, "htilt", ref _ic841[580])) * 0.4))));
InvokeC(GetC(I_809, "fx", ref _ic841[581]), "step", ref _mc861[95], hx_823, dt_811);
ed_824 = H419((ToNum(GetC(GetC(I_809, "fx", ref _ic841[582]), "v", ref _ic841[583])) - ToNum(hx_823)), (-8D), 8D);
InvokeC(GetC(I_809, "fl", ref _ic841[585]), "step", ref _mc861[96], GetC(P_816, "lift", ref _ic841[584]), dt_811);
ld_825 = H419((ToNum(GetC(GetC(I_809, "fl", ref _ic841[586]), "v", ref _ic841[587])) - ToNum(GetC(P_816, "lift", ref _ic841[588]))), (-10D), 10D);
SetC(I_809, "ld", ((V)(ld_825)), ref _ic841[589]);
if (!GetC(I_809, "lastSpin", ref _ic841[590]).IsNullish) {
double dd_972 = 0;
dd_972 = (ToNum(GetC(P_816, "spin", ref _ic841[591])) - ToNum(GetC(I_809, "lastSpin", ref _ic841[592])));
if ((System.Math.Abs(dd_972) > 180D)) {
OpSetC(GetC(I_809, "fsp", ref _ic841[593]), "v", 0, ((V)((Round((dd_972 / 360D)) * 360D))), ref _ic841[594]);
}
}
SetC(I_809, "lastSpin", GetC(P_816, "spin", ref _ic841[595]), ref _ic841[596]);
InvokeC(GetC(I_809, "fsp", ref _ic841[598]), "step", ref _mc861[97], GetC(P_816, "spin", ref _ic841[597]), dt_811);
sd_826 = H419((ToNum(GetC(GetC(I_809, "fsp", ref _ic841[599]), "v", ref _ic841[600])) - ToNum(GetC(P_816, "spin", ref _ic841[601]))), (-40D), 40D);
if (Truthy(GetC(st_813, "whip", ref _ic841[602]))) {
V SB_973 = default;
SB_973 = GetC(I_809, "spb", ref _ic841[603]);
if (Truthy(SB_973)) {
SetC(GetC(SB_973, "f", ref _ic841[605]), "v", GetC(P_816, "spin", ref _ic841[604]), ref _ic841[606]);
SetC(GetC(SB_973, "f", ref _ic841[607]), "d", ((V)(0D)), ref _ic841[608]);
SetC(SB_973, "last", GetC(P_816, "spin", ref _ic841[609]), ref _ic841[610]);
SetC(GetC(SB_973, "w", ref _ic841[611]), "v", ((V)(0D)), ref _ic841[612]);
SetC(GetC(SB_973, "w", ref _ic841[613]), "d", ((V)(0D)), ref _ic841[614]);
SetC(GetC(SB_973, "wl", ref _ic841[615]), "v", ((V)(0D)), ref _ic841[616]);
SetC(GetC(SB_973, "wl", ref _ic841[617]), "d", ((V)(0D)), ref _ic841[618]);
}
SetC(I_809, "spTw", ((V)(0D)), ref _ic841[619]);
SetC(I_809, "spF", ((V)(0D)), ref _ic841[620]);
} else {
V SB_974 = default;
double dd_975 = 0;
double tw_976 = 0;
double om_977 = 0;
double f_978 = 0;
SB_974 = (GetC(I_809, "spb", ref _ic841[621]) is var _t979 && Truthy(_t979) ? _t979 : SetC(I_809, "spb", Lit(ref _sh[15], _ln[15], New(Fol_25, GetC(P_816, "spin", ref _ic841[622]), ((V)(7.5)), ((V)(0.42))), New(Fol_25, ((V)(0D)), ((V)(10D)), ((V)(0.75))), New(Fol_25, ((V)(0D)), ((V)(6D)), ((V)(0.55))), GetC(P_816, "spin", ref _ic841[623])), ref _ic841[624]));
dd_975 = (ToNum(GetC(P_816, "spin", ref _ic841[625])) - ToNum(GetC(SB_974, "last", ref _ic841[626])));
if ((System.Math.Abs(dd_975) > 180D)) {
double k_980 = 0;
k_980 = (Round((dd_975 / 360D)) * 360D);
OpSetC(GetC(SB_974, "f", ref _ic841[627]), "v", 0, ((V)(k_980)), ref _ic841[628]);
dd_975 = (dd_975 - k_980);
}
SetC(SB_974, "last", GetC(P_816, "spin", ref _ic841[629]), ref _ic841[630]);
InvokeC(GetC(SB_974, "f", ref _ic841[632]), "step", ref _mc861[98], GetC(P_816, "spin", ref _ic841[631]), dt_811);
tw_976 = H419((ToNum(GetC(GetC(SB_974, "f", ref _ic841[633]), "v", ref _ic841[634])) - ToNum(GetC(P_816, "spin", ref _ic841[635]))), (-40D), 40D);
om_977 = (GtN(dt_811, 0.002) ? (System.Math.Abs(dd_975) / ToNum(dt_811)) : 0D);
InvokeC(GetC(SB_974, "w", ref _ic841[636]), "step", ref _mc861[99], ((V)(H419((om_977 / 540D), 0D, 1D))), dt_811);
f_978 = H419(ToNum(GetC(GetC(SB_974, "w", ref _ic841[637]), "v", ref _ic841[638])), 0D, 1D);
InvokeC(GetC(SB_974, "wl", ref _ic841[639]), "step", ref _mc861[100], ((V)(f_978)), dt_811);
SetC(I_809, "spTw", ((V)(((tw_976 * 0.9) * D2R_11))), ref _ic841[640]);
SetC(I_809, "spF", ((V)(f_978)), ref _ic841[641]);
if (!(Truthy(GetC(I_809, "generic", ref _ic841[642])))) {
SetC(P_816, "twist", Add((GetC(P_816, "twist", ref _ic841[643]) is var _t981 && Truthy(_t981) ? _t981 : ((V)(0D))), ((V)(((tw_976 * 0.9) / 40D)))), ref _ic841[644]);
}
OpSetC(P_816, "sq", 0, ((V)((((-0.045) * f_978) + H419(((ToNum(GetC(GetC(SB_974, "wl", ref _ic841[645]), "v", ref _ic841[646])) - f_978) * 0.14), (-0.03), 0.05)))), ref _ic841[647]);
OpSetC(P_816, "lift", 0, ((V)((1.5 * f_978))), ref _ic841[648]);
OpSetC(P_816, "armL", 0, ((V)((18D * f_978))), ref _ic841[649]);
OpSetC(P_816, "armR", 0, ((V)((18D * f_978))), ref _ic841[650]);
}
SetC(I_809, "ed", ((V)(ed_824)), ref _ic841[651]);
OpSetC(P_816, "earL", 0, ((V)(H419((((-ed_824) * 2D) - (ld_825 * 1.3)), (-22D), 22D))), ref _ic841[652]);
OpSetC(P_816, "earR", 0, ((V)(H419(((ed_824 * 2D) - (ld_825 * 1.3)), (-22D), 22D))), ref _ic841[653]);
OpSetC(P_816, "wag", 0, ((V)(H419(((sd_826 * 0.5) - (ed_824 * 3D)), (-30D), 30D))), ref _ic841[654]);
if (Truthy(InvokeC(SOFT_50, "has", ref _mc861[101], GetC(I_809, "key", ref _ic841[655])))) {
V J_982 = default;
V g_983 = default;
V tx_984 = default;
V ty_985 = default;
V M_986 = default;
V lx_987 = default;
double yw_988 = 0;
double spd_989 = 0;
V sg_990 = default;
J_982 = (GetC(I_809, "jel", ref _ic841[656]) is var _t991 && Truthy(_t991) ? _t991 : SetC(I_809, "jel", Lit(ref _sh[16], _ln[16], New(Fol_25, ((V)(0D)), ((V)(7D)), ((V)(0.3))), New(Fol_25, ((V)(0D)), ((V)(8D)), ((V)(0.36)))), ref _ic841[657]));
g_983 = (GetC(st_813, "soft", ref _ic841[658]) is var _t992 && Truthy(_t992) ? _t992 : ((V)(1D)));
tx_984 = Add(Add(Add(Add(GetC(P_816, "x", ref _ic841[659]), ((V)((ToNum(GetC(P_816, "tilt", ref _ic841[660])) * 0.9)))), ((V)((ToNum(GetC(P_816, "turn", ref _ic841[661])) * 5D)))), ((V)((ToNum(GetC(P_816, "bend", ref _ic841[662])) * 0.3)))), GetC(P_816, "lean", ref _ic841[663]));
ty_985 = GetC(P_816, "lift", ref _ic841[664]);
OpSetC(P_816, "bend", 0, ((V)(H419((((ToNum(GetC(GetC(J_982, "x", ref _ic841[665]), "v", ref _ic841[666])) - ToNum(tx_984)) * 2.6) * ToNum(g_983)), (-16D), 16D))), ref _ic841[667]);
OpSetC(P_816, "sq", 0, ((V)(H419((((ToNum(GetC(GetC(J_982, "y", ref _ic841[668]), "v", ref _ic841[669])) - ToNum(ty_985)) * 0.008) * ToNum(g_983)), (-0.06), 0.06))), ref _ic841[670]);
M_986 = (GetC(I_809, "mot", ref _ic841[671]) is var _t993 && Truthy(_t993) ? _t993 : SetC(I_809, "mot", Lit(ref _sh[17], _ln[17], V.Null, ((V)(0D)), ((V)(0D)), New(Fol_25, ((V)(0D)), ((V)(15D)), ((V)(1D))), New(Fol_25, ((V)(0D)), ((V)(15D)), ((V)(1D)))), ref _ic841[672]));
lx_987 = Add(Add(Add(GetC(P_816, "x", ref _ic841[673]), ((V)((ToNum(GetC(P_816, "tilt", ref _ic841[674])) * 0.9)))), GetC(P_816, "lean", ref _ic841[675])), ((V)((ToNum(GetC(P_816, "bend", ref _ic841[676])) * 0.35))));
yw_988 = (ToNum(Add(Add(GetC(P_816, "turn", ref _ic841[677]), GetC(P_816, "hyaw", ref _ic841[678])), GetC(P_816, "twist", ref _ic841[679]))) * 40D);
if ((!GetC(M_986, "lx", ref _ic841[680]).IsNullish && GtN(dt_811, 0.002))) {
InvokeC(GetC(M_986, "vx", ref _ic841[683]), "step", ref _mc861[102], ((V)((((ToNum(lx_987) - ToNum(GetC(M_986, "lx", ref _ic841[681]))) / ToNum(dt_811)) + ((((yw_988 - ToNum(GetC(M_986, "yw", ref _ic841[682]))) * D2R_11) / ToNum(dt_811)) * 4D)))), dt_811);
InvokeC(GetC(M_986, "vy", ref _ic841[686]), "step", ref _mc861[103], ((V)((((-(ToNum(GetC(P_816, "lift", ref _ic841[684])) - ToNum(GetC(M_986, "ly", ref _ic841[685])))) / ToNum(dt_811)) * 0.45))), dt_811);
}
SetC(M_986, "lx", lx_987, ref _ic841[687]);
SetC(M_986, "ly", GetC(P_816, "lift", ref _ic841[688]), ref _ic841[689]);
SetC(M_986, "yw", ((V)(yw_988)), ref _ic841[690]);
spd_989 = Hypot(ToNum(GetC(GetC(M_986, "vx", ref _ic841[691]), "v", ref _ic841[692])), ToNum(GetC(GetC(M_986, "vy", ref _ic841[693]), "v", ref _ic841[694])));
sg_990 = (!GetC(st_813, "stretch", ref _ic841[696]).IsNullish ? GetC(st_813, "stretch", ref _ic841[695]) : ((V)(1D)));
SetC(I_809, "ms", ((spd_989 > 2D) ? Lit(ref _sh[18], _ln[18], ((V)(H419(((spd_989 * 0.0034) * ToNum(sg_990)), 0D, (0.26 * Max(1D, (ToNum(sg_990) * 0.8)))))), ((V)((ToNum(GetC(GetC(M_986, "vx", ref _ic841[697]), "v", ref _ic841[698])) / spd_989))), ((V)((ToNum(GetC(GetC(M_986, "vy", ref _ic841[699]), "v", ref _ic841[700])) / spd_989)))) : V.Null), ref _ic841[701]);
} else {
SetC(I_809, "ms", V.Null, ref _ic841[702]);
}
if (Truthy((GetC(P_816, "sk", ref _ic841[703]) is var _t994 && Truthy(_t994) ? _t994 : GetC(P_816, "dv", ref _ic841[704])))) {
OpSetC(P_816, "lift", 1, Add((GetC(P_816, "sk", ref _ic841[705]) is var _t995 && Truthy(_t995) ? _t995 : ((V)(0D))), ((V)((ToNum((GetC(P_816, "dv", ref _ic841[706]) is var _t996 && Truthy(_t996) ? _t996 : ((V)(0D)))) * 30D)))), ref _ic841[707]);
}
{
V lf_997 = default;
double tw_998 = 0;
double airB_999 = 0;
double air_1000 = 0;
V jk_1001 = default;
V jm_1002 = default;
double nsT_1003 = 0;
V nsv_1004 = default;
lf_997 = (((V)(ToNum(GetC(P_816, "lift", ref _ic841[708])))) is var _t1005 && Truthy(_t1005) ? _t1005 : ((V)(0D)));
tw_998 = ((((ToNum(Add((((V)(ToNum(GetC(P_816, "tilt", ref _ic841[709])))) is var _t1006 && Truthy(_t1006) ? _t1006 : ((V)(0D))), ((V)(180D)))) % 360D) + 360D) % 360D) - 180D);
airB_999 = (H417(H419(((ToNum(lf_997) - 1.5) / 7D), 0D, 1D)) * (1D - H419(ToNum((((V)(ToNum(GetC(P_816, "sit", ref _ic841[710])))) is var _t1007 && Truthy(_t1007) ? _t1007 : ((V)(0D)))), 0D, 1D)));
air_1000 = (airB_999 * (1D - H417(((System.Math.Abs(tw_998) - 25D) / 20D))));
jk_1001 = ((V)(JsStrBuf.Begin().V(GetC(GetC(I_809, "cur", ref _ic841[711]), "name", ref _ic841[712])).S("@").V((GetC(I_809, "key", ref _ic841[713]) is var _t1008 && Truthy(_t1008) ? _t1008 : ((V)("")))).End()));
jm_1002 = GetK(JUMPY_21, jk_1001);
if (jm_1002.IsNullish) {
double lo_1009 = 0;
double hi_1010 = 0;
double sd_1011 = 0;
lo_1009 = 1000000000D;
hi_1010 = (-1000000000D);
sd_1011 = Min(8000D, ToNum(((GetC(st_813, "dur", ref _ic841[714]) is var _t1012 && Truthy(_t1012) ? _t1012 : GetC(st_813, "loop", ref _ic841[715])) is var _t1013 && Truthy(_t1013) ? _t1013 : ((V)(3000D)))));
{
double u_1014 = 0;
u_1014 = 0D;
while (true) {
if (!((u_1014 <= sd_1011))) break;
V v_1016 = default;
v_1016 = (((V)(ToNum(GetC(Call(poseAt_51, V.Undef, GetC(GetC(I_809, "cur", ref _ic841[716]), "name", ref _ic841[717]), ((V)(u_1014)), GetC(I_809, "key", ref _ic841[718])), "lift", ref _ic841[719])))) is var _t1017 && Truthy(_t1017) ? _t1017 : ((V)(0D)));
lo_1009 = Min(lo_1009, ToNum(v_1016));
hi_1010 = Max(hi_1010, ToNum(v_1016));
u_1014 = (u_1014 + 50D);
}
}
jm_1002 = SetK(JUMPY_21, jk_1001, ((V)((hi_1010 - lo_1009))));
}
nsT_1003 = Max((GeN(jm_1002, 1.5) ? 1D : 0D), (H417(((ToNum(lf_997) - 0.3) / 1D)) * (1D - H419(ToNum((((V)(ToNum(GetC(P_816, "sit", ref _ic841[720])))) is var _t1018 && Truthy(_t1018) ? _t1018 : ((V)(0D)))), 0D, 1D))));
nsv_1004 = (GetC(I_809, "airNS", ref _ic841[721]) is var _t1019 && Truthy(_t1019) ? _t1019 : ((V)(0D)));
SetC(I_809, "airNS", ((V)((Gt(((V)(nsT_1003)), nsv_1004) ? (GeN(jm_1002, 1.5) ? nsT_1003 : Min(nsT_1003, ToNum(Add(nsv_1004, ((V)((ToNum(dt_811) * 20D))))))) : Max(nsT_1003, (ToNum(nsv_1004) - (ToNum(dt_811) * 4D)))))), ref _ic841[722]);
SetC(I_809, "noStr", ((V)(((ARMX_20 < 0D) ? 1D : ((ARMX_20 > 0D) ? 0D : (Truthy(Call(noStrOf_19, V.Undef, GetC(GetC(I_809, "cur", ref _ic841[725]), "name", ref _ic841[726]))) ? Min(1D, ToNum(Add((GetC(I_809, "noStr", ref _ic841[723]) is var _t1020 && Truthy(_t1020) ? _t1020 : ((V)(0D))), ((V)((ToNum(dt_811) * 8D)))))) : Max(0D, (ToNum((GetC(I_809, "noStr", ref _ic841[724]) is var _t1021 && Truthy(_t1021) ? _t1021 : ((V)(0D)))) - (ToNum(dt_811) * 4D)))))))), ref _ic841[727]);
if (((air_1000 > 0.002) && (System.Math.Abs(tw_998) > 0.3))) {
double T_1022 = 0;
double a_1023 = 0;
V hiR_1024 = default;
V kH_1025 = default;
V kL_1026 = default;
V h0_1027 = default;
V l0_1028 = default;
double k_1029 = 0;
double top_1030 = 0;
T_1022 = (H419((tw_998 / 9D), (-1.2), 1.2) * air_1000);
a_1023 = System.Math.Abs(T_1022);
hiR_1024 = ((T_1022 < 0D) ? V.True : V.False);
kH_1025 = ((V)((Truthy(hiR_1024) ? "armR" : "armL")));
kL_1026 = ((V)((Truthy(hiR_1024) ? "armL" : "armR")));
h0_1027 = (((V)(ToNum(GetK(P_816, kH_1025)))) is var _t1031 && Truthy(_t1031) ? _t1031 : ((V)(0D)));
l0_1028 = (((V)(ToNum(GetK(P_816, kL_1026)))) is var _t1032 && Truthy(_t1032) ? _t1032 : ((V)(0D)));
k_1029 = Min(1D, (a_1023 * 1.25));
top_1030 = ((!(Truthy(GetC(I_809, "generic", ref _ic841[728]))) && !(Truthy((GetC(I_809, "RG", ref _ic841[729]) is var _t1033 && !Truthy(_t1033) ? _t1033 : GetC(GetC(I_809, "RG", ref _ic841[730]), "wing", ref _ic841[731]))))) ? 125D : 130D);
if (LtN(h0_1027, top_1030)) {
SetK(P_816, kH_1025, Add(h0_1027, ((V)(((top_1030 - ToNum(h0_1027)) * k_1029)))));
}
SetK(P_816, kL_1026, Add(l0_1028, ((V)((8D * a_1023)))));
SetK(P_816, ((V)((Truthy(hiR_1024) ? "footR" : "footL"))), Add((((V)(ToNum(GetK(P_816, ((V)((Truthy(hiR_1024) ? "footR" : "footL"))))))) is var _t1034 && Truthy(_t1034) ? _t1034 : ((V)(0D))), ((V)((3.6 * a_1023)))));
SetK(P_816, ((V)((Truthy(hiR_1024) ? "footL" : "footR"))), Add((((V)(ToNum(GetK(P_816, ((V)((Truthy(hiR_1024) ? "footL" : "footR"))))))) is var _t1035 && Truthy(_t1035) ? _t1035 : ((V)(0D))), ((V)((0.6 * a_1023)))));
}
}
SetC(I_809, "propZ", GetC(st_813, "propZ", ref _ic841[732]), ref _ic841[733]);
if (Truthy(GetC(I_809, "generic", ref _ic841[734]))) {
if (!(Truthy(GetC(I_809, "ready", ref _ic841[735])))) {
return default;
}
InvokeC(I_809, "render", ref _mc861[104], I_809, P_816, now_810);
} else {
Call(render_70, V.Undef, I_809, P_816, now_810);
}
if (Truthy(GetC(I_809, "olDirty", ref _ic841[736]))) {
Call(outline_102, V.Undef, I_809);
}
if (Truthy(GetC(I_809, "olEls", ref _ic841[737]))) {
Call(outlineTick_103, V.Undef, I_809);
}
tt_827 = (ToNum(now_810) - ToNum(GetC(GetC(I_809, "cur", ref _ic841[738]), "t0", ref _ic841[739])));
fx_828 = (GetC(st_813, "fx", ref _ic841[740]) is var _t1036 && Truthy(_t1036) ? _t1036 : GetK(FX_69, GetC(GetC(I_809, "cur", ref _ic841[741]), "name", ref _ic841[742])));
pr_829 = (Truthy(GetC(st_813, "prop", ref _ic841[744])) ? InvokeC(st_813, "prop", ref _mc861[105], I_809, ((V)(tt_827))) : (Truthy(GetC(I_809, "propFn", ref _ic841[743])) ? InvokeC(I_809, "propFn", ref _mc861[106], I_809, now_810) : ((V)(""))));
if (Truthy((pr_829 is var _t1037 && Truthy(_t1037) ? _t1037 : GetC(I_809, "propOn", ref _ic841[745])))) {
SetC(GetC(GetC(I_809, "pg", ref _ic841[746]), "prop", ref _ic841[747]), "innerHTML", pr_829, ref _ic841[748]);
SetC(I_809, "propOn", (!(!(Truthy(pr_829))) ? V.True : V.False), ref _ic841[749]);
}
SetC(GetC(I_809, "fxG", ref _ic841[750]), "innerHTML", Add(Add(Add(Add(Call(drawParts_60, V.Undef, I_809, dt_811), (Truthy(fx_828) ? Call(fx_828, V.Undef, I_809, ((V)(tt_827))) : ((V)("")))), Call(water_65, V.Undef, I_809, P_816, now_810)), Call(dustBath_64, V.Undef, I_809, P_816, now_810)), Call(whipFx_68, V.Undef, I_809, P_816)), ref _ic841[751]);
return default;
}, 3, "tick", false);
whipFx_68 = Fn((V _self1038, int _argc1039, V I_1045, V P_1046, V _a1043, V _a1044, V[] _rest1040) => {
MC[] _mc1058 = _mc;
IC[] _ic1049 = _ic;
double s_1047 = 0;
V R_1048 = default;
if (_self1038.IsNullish) _self1038 = GlobalV;
s_1047 = H419(ToNum((((V)(ToNum(GetC(P_1046, "sblur", ref _ic1049[752])))) is var _t1050 && Truthy(_t1050) ? _t1050 : ((V)(0D)))), 0D, 1.5);
R_1048 = (GetC(I_1045, "root", ref _ic1049[753]) is var _t1051 && Truthy(_t1051) ? _t1051 : GetC(I_1045, "art", ref _ic1049[754]));
if (!(Truthy(R_1048))) {
return ((V)(""));
}
if (((s_1047 > 0.02) && !(Truthy(GetC(I_1045, "mbW", ref _ic1049[755]))))) {
V svg_1052 = default;
V NS_1053 = default;
V df_1054 = default;
V f_1055 = default;
V b_1056 = default;
V W_1057 = default;
svg_1052 = GetC(R_1048, "ownerSVGElement", ref _ic1049[756]);
NS_1053 = ((V)("http://www.w3.org/2000/svg"));
df_1054 = (InvokeC(svg_1052, "querySelector", ref _mc1058[107], ((V)("defs"))) is var _t1059 && Truthy(_t1059) ? _t1059 : InvokeC(svg_1052, "insertBefore", ref _mc1058[109], InvokeC(GV("document", ref _ic1049[757]), "createElementNS", ref _mc1058[108], NS_1053, ((V)("defs"))), GetC(svg_1052, "firstChild", ref _ic1049[758])));
f_1055 = InvokeC(GV("document", ref _ic1049[759]), "createElementNS", ref _mc1058[110], NS_1053, ((V)("filter")));
b_1056 = InvokeC(GV("document", ref _ic1049[760]), "createElementNS", ref _mc1058[111], NS_1053, ((V)("feGaussianBlur")));
W_1057 = InvokeC(GV("document", ref _ic1049[761]), "createElementNS", ref _mc1058[112], NS_1053, ((V)("g")));
InvokeC(f_1055, "setAttribute", ref _mc1058[113], ((V)("id")), ((V)(JsStrBuf.Begin().S("mbl").V(GetC(I_1045, "u", ref _ic1049[762])).End())));
InvokeC(f_1055, "setAttribute", ref _mc1058[114], ((V)("x")), ((V)("-40%")));
InvokeC(f_1055, "setAttribute", ref _mc1058[115], ((V)("y")), ((V)("-10%")));
InvokeC(f_1055, "setAttribute", ref _mc1058[116], ((V)("width")), ((V)("180%")));
InvokeC(f_1055, "setAttribute", ref _mc1058[117], ((V)("height")), ((V)("120%")));
InvokeC(b_1056, "setAttribute", ref _mc1058[118], ((V)("in")), ((V)("SourceGraphic")));
InvokeC(b_1056, "setAttribute", ref _mc1058[119], ((V)("stdDeviation")), ((V)("0 0")));
InvokeC(f_1055, "appendChild", ref _mc1058[120], b_1056);
InvokeC(df_1054, "appendChild", ref _mc1058[121], f_1055);
InvokeC(GetC(R_1048, "parentNode", ref _ic1049[763]), "insertBefore", ref _mc1058[122], W_1057, R_1048);
InvokeC(W_1057, "appendChild", ref _mc1058[123], R_1048);
SetC(I_1045, "mbW", W_1057, ref _ic1049[764]);
SetC(I_1045, "mbF", b_1056, ref _ic1049[765]);
}
if (!(Truthy(GetC(I_1045, "mbW", ref _ic1049[766])))) {
return ((V)(""));
}
if ((s_1047 <= 0.02)) {
if (Truthy(GetC(I_1045, "mbOn", ref _ic1049[767]))) {
InvokeC(GetC(I_1045, "mbW", ref _ic1049[768]), "removeAttribute", ref _mc1058[124], ((V)("filter")));
SetC(I_1045, "mbOn", (false ? V.True : V.False), ref _ic1049[769]);
}
return ((V)(""));
}
InvokeC(GetC(I_1045, "mbF", ref _ic1049[770]), "setAttribute", ref _mc1058[125], ((V)("stdDeviation")), ((V)(JsStrBuf.Begin().N(H423((s_1047 * 3.4))).S(" 0").End())));
if (!(Truthy(GetC(I_1045, "mbOn", ref _ic1049[771])))) {
InvokeC(GetC(I_1045, "mbW", ref _ic1049[773]), "setAttribute", ref _mc1058[126], ((V)("filter")), ((V)(JsStrBuf.Begin().S("url(#mbl").V(GetC(I_1045, "u", ref _ic1049[772])).S(")").End())));
SetC(I_1045, "mbOn", (true ? V.True : V.False), ref _ic1049[774]);
}
return ((V)(""));
return default;
}, 2, "whipFx", false);
render_70 = Fn((V _self1060, int _argc1061, V I_1067, V P_1068, V now_1069, V _a1066, V[] _rest1062) => {
MC[] _mc1388 = _mc;
IC[] _ic1155 = _ic;
V D_1070 = default;
V R_1071 = default;
V E_1072 = default;
V G_1073 = default;
double Hh_1074 = 0;
V HX_1075 = default;
V HY_1076 = default;
V HR_1077 = default;
V SR_1078 = default;
V HRY_1079 = default;
V SRY_1080 = default;
double KY_1081 = 0;
V NX_1082 = default;
V NY_1083 = default;
double yb_1084 = 0;
double yh_1085 = 0;
double ya_1086 = 0;
double cya_1087 = 0;
double sya_1088 = 0;
double ph_1089 = 0;
double cyb_1090 = 0;
double syb_1091 = 0;
double cyh_1092 = 0;
double syh_1093 = 0;
double cp_1094 = 0;
double sp_1095 = 0;
double bnd_1096 = 0;
double HN_1097 = 0;
V MS_1098 = default;
V MAx_1099 = default;
double MAy_1100 = 0;
double sq_1101 = 0;
double sy_1102 = 0;
double tr_1103 = 0;
double ct_1104 = 0;
double stt_1105 = 0;
V dn_1106 = default;
V glob_1107 = default;
V hs_1108 = default;
double hr_1109 = 0;
double chr_1110 = 0;
double shr_1111 = 0;
double hyo_1112 = 0;
V headT_1113 = default;
V sz_1114 = default;
V sph_1115 = default;
V sphZ_1116 = default;
V face_1117 = default;
V face0_1118 = default;
V wrapF_1119 = default;
V vis_1120 = default;
V zc_1121 = default;
double yw_1122 = 0;
double hY_1123 = 0;
double hw_1124 = 0;
double HP_1125 = 0;
V hugF_1126 = default;
V byw_1127 = default;
V bywZ_1128 = default;
V set_1129 = default;
double pf_1130 = 0;
V hF_1131 = default;
V skD_1132 = default;
double rd_1133 = 0;
double gr_1134 = 0;
V keys_1135 = default;
V LSK_1136 = default;
V KIN_1137 = default;
V MZ_1138 = default;
V NS0_1139 = default;
double sm_1140 = 0;
V decal_1141 = default;
V CK_1142 = default;
double ox_1143 = 0;
double oy_1144 = 0;
double ws_1145 = 0;
double h_1146 = 0;
double qz_1147 = 0;
double cr_1148 = 0;
double ty_1149 = 0;
double wk_1150 = 0;
V wFold_1151 = default;
double gl_1152 = 0;
V order_1153 = default;
V os_1154 = default;
if (_self1060.IsNullish) _self1060 = GlobalV;
D_1070 = GetC(I_1067, "D", ref _ic1155[775]);
R_1071 = GetC(I_1067, "RG", ref _ic1155[776]);
E_1072 = GetC(I_1067, "E", ref _ic1155[777]);
G_1073 = GetC(D_1070, "G", ref _ic1155[778]);
Hh_1074 = (ToNum(G_1073) - ToNum(GetC(D_1070, "top", ref _ic1155[779])));
{ V _t1156 = GetC(D_1070, "head", ref _ic1155[780]);
{ V _t1157 = ListOf(_t1156);
{ V _t1158 = GetIdx(_t1157, 0D);
HX_1075 = _t1158; }
{ V _t1159 = GetIdx(_t1157, 1D);
HY_1076 = _t1159; }
{ V _t1160 = GetIdx(_t1157, 2D);
HR_1077 = _t1160; }
} }
SR_1078 = Add(HR_1077, ((V)(0.5)));
HRY_1079 = (GetI(GetC(D_1070, "head", ref _ic1155[781]), 3) is var _t1161 && Truthy(_t1161) ? _t1161 : HR_1077);
SRY_1080 = Add(HRY_1079, ((V)(0.5)));
KY_1081 = (ToNum(SRY_1080) / ToNum(SR_1078));
{ V _t1162 = GetC(D_1070, "neck", ref _ic1155[782]);
{ V _t1163 = ListOf(_t1162);
{ V _t1164 = GetIdx(_t1163, 0D);
NX_1082 = _t1164; }
{ V _t1165 = GetIdx(_t1163, 1D);
NY_1083 = _t1165; }
} }
yb_1084 = (ToNum(Add(GetC(P_1068, "spin", ref _ic1155[783]), ((V)((ToNum(GetC(P_1068, "turn", ref _ic1155[784])) * 40D))))) * D2R_11);
yh_1085 = (yb_1084 + ((ToNum(Add((GetC(P_1068, "hyaw", ref _ic1155[785]) is var _t1166 && Truthy(_t1166) ? _t1166 : ((V)(0D))), (GetC(P_1068, "twist", ref _ic1155[786]) is var _t1167 && Truthy(_t1167) ? _t1167 : ((V)(0D))))) * 40D) * D2R_11));
ya_1086 = (yb_1084 + (((ToNum((GetC(P_1068, "twist", ref _ic1155[787]) is var _t1168 && Truthy(_t1168) ? _t1168 : ((V)(0D)))) * 24D) + (Truthy(GetC(D_1070, "hideBody", ref _ic1155[789])) ? (ToNum((GetC(P_1068, "hyaw", ref _ic1155[788]) is var _t1169 && Truthy(_t1169) ? _t1169 : ((V)(0D)))) * 40D) : 0D)) * D2R_11));
cya_1087 = FdLibm.Cos(ya_1086);
sya_1088 = FdLibm.Sin(ya_1086);
ph_1089 = ((ToNum(GetC(P_1068, "pitch", ref _ic1155[790])) * 22D) * D2R_11);
cyb_1090 = FdLibm.Cos(yb_1084);
syb_1091 = FdLibm.Sin(yb_1084);
cyh_1092 = FdLibm.Cos(yh_1085);
syh_1093 = FdLibm.Sin(yh_1085);
cp_1094 = FdLibm.Cos(ph_1089);
sp_1095 = FdLibm.Sin(ph_1089);
bnd_1096 = (H419(ToNum((GetC(P_1068, "bend", ref _ic1155[791]) is var _t1170 && Truthy(_t1170) ? _t1170 : ((V)(0D)))), (-32D), 32D) * D2R_11);
HN_1097 = Max(8D, ((ToNum(G_1073) - ToNum(GetI(GetC(D_1070, "neck", ref _ic1155[792]), 1))) + 2D));
MS_1098 = (Truthy((GetC(I_1067, "ms", ref _ic1155[794]) is var _t1171 && !Truthy(_t1171) ? _t1171 : (GtN(GetC(GetC(I_1067, "ms", ref _ic1155[795]), "s", ref _ic1155[796]), 0.004) ? V.True : V.False))) ? GetC(I_1067, "ms", ref _ic1155[793]) : V.Null);
MAx_1099 = Add(((V)(50D)), GetC(P_1068, "x", ref _ic1155[797]));
MAy_1100 = ((ToNum(G_1073) - ToNum(GetC(P_1068, "lift", ref _ic1155[798]))) - ((ToNum(G_1073) - ToNum(GetI(GetC(D_1070, "head", ref _ic1155[799]), 1))) * (1D - H419(ToNum(GetC(P_1068, "sq", ref _ic1155[800])), (-0.25), 0.45))));
sq_1101 = H419(ToNum(GetC(P_1068, "sq", ref _ic1155[801])), (-0.25), 0.45);
sy_1102 = (1D - sq_1101);
tr_1103 = (ToNum(GetC(P_1068, "tilt", ref _ic1155[802])) * D2R_11);
ct_1104 = FdLibm.Cos(tr_1103);
stt_1105 = FdLibm.Sin(tr_1103);
dn_1106 = (Truthy((GetC(I_1067, "dent", ref _ic1155[804]) is var _t1172 && !Truthy(_t1172) ? _t1172 : (GtN(GetC(GetC(I_1067, "dent", ref _ic1155[805]), "a", ref _ic1155[806]), 0.01) ? V.True : V.False))) ? GetC(I_1067, "dent", ref _ic1155[803]) : V.Null);
glob_1107 = FnTup((V _arrowThis1181, int _argc1173, V x_1179, V y_1180, V _a1177, V _a1178, V[] _rest1174) => {
IC[] _ic1193 = _ic;
double u_1182 = 0;
double kx_1183 = 0;
double X0_1184 = 0;
double h_1185 = 0;
double X_1186 = 0;
double Y_1187 = 0;
V gx_1188 = default;
double gy_1189 = 0;
if (Truthy(dn_1106)) {
double ddx_1190 = 0;
double ddy_1191 = 0;
double g_1192 = 0;
ddx_1190 = (ToNum(x_1179) - ToNum(GetC(dn_1106, "x", ref _ic1193[807])));
ddy_1191 = (ToNum(y_1180) - ToNum(GetC(dn_1106, "y", ref _ic1193[808])));
g_1192 = FdLibm.Exp(((-((ddx_1190 * ddx_1190) + (ddy_1191 * ddy_1191))) / (90D * ToNum((GetC(dn_1106, "w", ref _ic1193[809]) is var _t1194 && Truthy(_t1194) ? _t1194 : ((V)(1D)))))));
if ((g_1192 > 0.01)) {
double vx_1195 = 0;
double vy_1196 = 0;
V L_1197 = default;
vx_1195 = (50D - ToNum(GetC(dn_1106, "x", ref _ic1193[810])));
vy_1196 = (60D - ToNum(GetC(dn_1106, "y", ref _ic1193[811])));
L_1197 = (((V)(Hypot(vx_1195, vy_1196))) is var _t1198 && Truthy(_t1198) ? _t1198 : ((V)(1D)));
x_1179 = Add(x_1179, ((V)(((((vx_1195 / ToNum(L_1197)) * ToNum(GetC(dn_1106, "a", ref _ic1193[812]))) * 4.5) * g_1192))));
y_1180 = Add(y_1180, ((V)(((((vy_1196 / ToNum(L_1197)) * ToNum(GetC(dn_1106, "a", ref _ic1193[813]))) * 4.5) * g_1192))));
}
}
u_1182 = H419(((ToNum(G_1073) - ToNum(y_1180)) / Hh_1074), 0D, 1D);
kx_1183 = (1D + (sq_1101 * (0.45 + (((0.6 * 4D) * u_1182) * (1D - u_1182)))));
X0_1184 = (((ToNum(x_1179) - 50D) * kx_1183) + (ToNum(GetC(P_1068, "lean", ref _ic1193[814])) * Pow(u_1182, 1.5)));
h_1185 = ((ToNum(G_1073) - ToNum(y_1180)) * sy_1102);
X_1186 = X0_1184;
Y_1187 = (-h_1185);
if (NumTruthy(bnd_1096)) {
double hn_1199 = 0;
double c_1200 = 0;
hn_1199 = (HN_1097 * sy_1102);
c_1200 = (bnd_1096 / hn_1199);
if ((h_1185 <= hn_1199)) {
double a_1201 = 0;
a_1201 = (c_1200 * h_1185);
X_1186 = (((1D - FdLibm.Cos(a_1201)) / c_1200) + (X0_1184 * FdLibm.Cos(a_1201)));
Y_1187 = (-((FdLibm.Sin(a_1201) / c_1200) - (X0_1184 * FdLibm.Sin(a_1201))));
} else {
double dh_1202 = 0;
double cb_1203 = 0;
double sb_1204 = 0;
dh_1202 = (h_1185 - hn_1199);
cb_1203 = FdLibm.Cos(bnd_1096);
sb_1204 = FdLibm.Sin(bnd_1096);
X_1186 = ((((1D - cb_1203) / c_1200) + (X0_1184 * cb_1203)) + (dh_1202 * sb_1204));
Y_1187 = (-(((sb_1204 / c_1200) - (X0_1184 * sb_1204)) + (dh_1202 * cb_1203)));
}
}
gx_1188 = Add(((V)(((50D + (X_1186 * ct_1104)) - (Y_1187 * stt_1105)))), GetC(P_1068, "x", ref _ic1193[815]));
gy_1189 = (ToNum(Add(Add(G_1073, ((V)((X_1186 * stt_1105)))), ((V)((Y_1187 * ct_1104))))) - ToNum(GetC(P_1068, "lift", ref _ic1193[816])));
if (Truthy(MS_1098)) {
double w_1205 = 0;
double k_1206 = 0;
double dx_1207 = 0;
double dy_1208 = 0;
double al_1209 = 0;
double pe_1210 = 0;
w_1205 = H417((u_1182 * 1.5));
k_1206 = (1D + (ToNum(GetC(MS_1098, "s", ref _ic1193[817])) * w_1205));
dx_1207 = (ToNum(gx_1188) - ToNum(MAx_1099));
dy_1208 = (gy_1189 - MAy_1100);
al_1209 = (((dx_1207 * ToNum(GetC(MS_1098, "c", ref _ic1193[818]))) + (dy_1208 * ToNum(GetC(MS_1098, "n", ref _ic1193[819])))) * k_1206);
pe_1210 = ((((-dx_1207) * ToNum(GetC(MS_1098, "n", ref _ic1193[820]))) + (dy_1208 * ToNum(GetC(MS_1098, "c", ref _ic1193[821])))) / k_1206);
gx_1188 = ((V)((ToNum(Add(MAx_1099, ((V)((al_1209 * ToNum(GetC(MS_1098, "c", ref _ic1193[822]))))))) - (pe_1210 * ToNum(GetC(MS_1098, "n", ref _ic1193[823]))))));
gy_1189 = ((MAy_1100 + (al_1209 * ToNum(GetC(MS_1098, "n", ref _ic1193[824])))) + (pe_1210 * ToNum(GetC(MS_1098, "c", ref _ic1193[825]))));
}
return new Tup(gx_1188, ((V)(gy_1189)));
return default;
}, 2, "", true);
hs_1108 = GetC(I_1067, "hs", ref _ic1155[826]);
hr_1109 = (ToNum(GetC(P_1068, "htilt", ref _ic1155[827])) * D2R_11);
chr_1110 = FdLibm.Cos(hr_1109);
shr_1111 = FdLibm.Sin(hr_1109);
hyo_1112 = ((-ToNum(GetC(P_1068, "pitch", ref _ic1155[828]))) * 1.1);
headT_1113 = FnTup((V _arrowThis1219, int _argc1211, V x_1217, V y_1218, V _a1215, V _a1216, V[] _rest1212) => {
double dx_1220 = 0;
double dy_1221 = 0;
x_1217 = ((V)((50D + ((ToNum(x_1217) - 50D) * (1D + (ToNum(hs_1108) * 0.6))))));
y_1218 = ((V)(((ToNum(NY_1083) - ((ToNum(NY_1083) - ToNum(y_1218)) * (1D - ToNum(hs_1108)))) + hyo_1112)));
dx_1220 = (ToNum(x_1217) - ToNum(NX_1082));
dy_1221 = (ToNum(y_1218) - ToNum(NY_1083));
return CallT(glob_1107, V.Undef, ((V)((ToNum(Add(NX_1082, ((V)((dx_1220 * chr_1110))))) - (dy_1221 * shr_1111)))), Add(Add(NY_1083, ((V)((dx_1220 * shr_1111)))), ((V)((dy_1221 * chr_1110)))));
return default;
}, 2, "", true);
sz_1114 = Fn((V _arrowThis1231, int _argc1222, V dx_1228, V dy_1229, V zm_1230, V _a1227, V[] _rest1223) => {
double q_1232 = 0;
double z_1233 = 0;
if (string.Equals(Typeof(zm_1230), "number")) {
return zm_1230;
}
q_1232 = ((1D - ((ToNum(dx_1228) / ToNum(SR_1078)) * (ToNum(dx_1228) / ToNum(SR_1078)))) - ((ToNum(dy_1229) / ToNum(SRY_1080)) * (ToNum(dy_1229) / ToNum(SRY_1080))));
z_1233 = ((q_1232 > 0D) ? (ToNum(SR_1078) * System.Math.Sqrt(q_1232)) : 0D);
return ((V)((SEqS(zm_1230, "b") ? (-z_1233) : z_1233)));
return default;
}, 3, "", true);
sph_1115 = FnTup((V _arrowThis1243, int _argc1234, V x_1240, V y_1241, V zm_1242, V _a1239, V[] _rest1235) => {
double dx_1244 = 0;
double dy_1245 = 0;
V z_1246 = default;
double x1_1247 = 0;
double z1_1248 = 0;
double X_1249 = 0;
double Y_1250 = 0;
dx_1244 = (ToNum(x_1240) - ToNum(HX_1075));
dy_1245 = (ToNum(y_1241) - ToNum(HY_1076));
z_1246 = Call(sz_1114, V.Undef, ((V)(dx_1244)), ((V)(dy_1245)), zm_1242);
x1_1247 = ((dx_1244 * cyh_1092) + (ToNum(z_1246) * syh_1093));
z1_1248 = (((-dx_1244) * syh_1093) + (ToNum(z_1246) * cyh_1092));
X_1249 = x1_1247;
Y_1250 = ((dy_1245 * cp_1094) - ((z1_1248 * sp_1095) * KY_1081));
if ((SEq(zm_1242, V.Undef) && ((((dy_1245 * sp_1095) / KY_1081) + (z1_1248 * cp_1094)) < 0D))) {
V nr_1251 = default;
nr_1251 = (((V)(Hypot((X_1249 / ToNum(SR_1078)), (Y_1250 / ToNum(SRY_1080))))) is var _t1252 && Truthy(_t1252) ? _t1252 : ((V)(1D)));
X_1249 = (X_1249 / ToNum(nr_1251));
Y_1250 = (Y_1250 / ToNum(nr_1251));
}
return CallT(headT_1113, V.Undef, Add(HX_1075, ((V)(X_1249))), Add(HY_1076, ((V)(Y_1250))));
return default;
}, 3, "", true);
sphZ_1116 = Fn((V _arrowThis1262, int _argc1253, V x_1259, V y_1260, V zm_1261, V _a1258, V[] _rest1254) => {
double dx_1263 = 0;
double dy_1264 = 0;
V z_1265 = default;
double z1_1266 = 0;
dx_1263 = (ToNum(x_1259) - ToNum(HX_1075));
dy_1264 = (ToNum(y_1260) - ToNum(HY_1076));
z_1265 = Call(sz_1114, V.Undef, ((V)(dx_1263)), ((V)(dy_1264)), zm_1261);
z1_1266 = (((-dx_1263) * syh_1093) + (ToNum(z_1265) * cyh_1092));
return ((V)((((dy_1264 * sp_1095) / KY_1081) + (z1_1266 * cp_1094))));
return default;
}, 3, "", true);
face_1117 = FnTup((V _arrowThis1275, int _argc1267, V x_1273, V y_1274, V _a1271, V _a1272, V[] _rest1268) => {
return CallT(sph_1115, V.Undef, x_1273, y_1274);
}, 2, "", true);
face0_1118 = face_1117;
wrapF_1119 = FnTup((V _arrowThis1284, int _argc1276, V x_1282, V y_1283, V _a1280, V _a1281, V[] _rest1277) => {
double dx_1285 = 0;
double dy_1286 = 0;
double q_1287 = 0;
double w_1288 = 0;
Tup a_1289 = default;
Tup b_1290 = default;
dx_1285 = (ToNum(x_1282) - ToNum(HX_1075));
dy_1286 = (ToNum(y_1283) - ToNum(HY_1076));
q_1287 = ((1D - ((dx_1285 / ToNum(SR_1078)) * (dx_1285 / ToNum(SR_1078)))) - ((dy_1286 / ToNum(SRY_1080)) * (dy_1286 / ToNum(SRY_1080))));
w_1288 = H417(((q_1287 - 0.04) / 0.32));
if ((w_1288 >= 1D)) {
return CallT(sph_1115, V.Undef, x_1282, y_1283);
}
a_1289 = CallT(sph_1115, V.Undef, x_1282, y_1283);
b_1290 = CallT(headT_1113, V.Undef, x_1282, y_1283);
return new Tup(Add(b_1290.Get(0), ((V)(((ToNum(a_1289.Get(0)) - ToNum(b_1290.Get(0))) * w_1288)))), Add(b_1290.Get(1), ((V)(((ToNum(a_1289.Get(1)) - ToNum(b_1290.Get(1))) * w_1288)))));
return default;
}, 2, "", true);
vis_1120 = Fn((V _arrowThis1298, int _argc1291, V z_1297, V _a1294, V _a1295, V _a1296, V[] _rest1292) => {
return ((V)(H417(((ToNum(z_1297) - 1.5) / 6D))));
}, 1, "", true);
zc_1121 = Fn((V _arrowThis1308, int _argc1299, V x_1305, V y_1306, V zm_1307, V _a1304, V[] _rest1300) => {
return ((V)(H1309(ToNum(Call(sphZ_1116, V.Undef, x_1305, y_1306, zm_1307)))));
}, 3, "", true);
yw_1122 = (((((yh_1085 / D2R_11) % 360D) + 540D) % 360D) - 180D);
hY_1123 = (H419(yw_1122, (-85D), 85D) * D2R_11);
hw_1124 = (1D - H417(((System.Math.Abs(yw_1122) - 45D) / 40D)));
HP_1125 = (System.Math.PI / 2D);
hugF_1126 = FnTup((V _arrowThis1318, int _argc1310, V x_1316, V y_1317, V _a1314, V _a1315, V[] _rest1311) => {
double dx_1319 = 0;
double dy_1320 = 0;
V z_1321 = default;
double r_1322 = 0;
double th_1323 = 0;
double t2_1324 = 0;
double z1_1325 = 0;
V b_1326 = default;
Tup a_1327 = default;
dx_1319 = (ToNum(x_1316) - ToNum(HX_1075));
dy_1320 = (ToNum(y_1317) - ToNum(HY_1076));
z_1321 = Call(sz_1114, V.Undef, ((V)(dx_1319)), ((V)(dy_1320)));
r_1322 = Hypot(dx_1319, ToNum(z_1321));
th_1323 = FdLibm.Atan2(dx_1319, ToNum(z_1321));
t2_1324 = ((th_1323 < 0D) ? ((-HP_1125) + (((th_1323 + HP_1125) * (HP_1125 + hY_1123)) / HP_1125)) : (hY_1123 + ((th_1323 * (HP_1125 - hY_1123)) / HP_1125)));
z1_1325 = (r_1322 * FdLibm.Cos(t2_1324));
b_1326 = Call(headT_1113, V.Undef, Add(HX_1075, ((V)((r_1322 * FdLibm.Sin(t2_1324))))), ((V)((ToNum(Add(HY_1076, ((V)((dy_1320 * cp_1094))))) - ((z1_1325 * sp_1095) * KY_1081)))));
if ((hw_1124 >= 1D)) {
return Tup.Of(b_1326);
}
a_1327 = CallT(wrapF_1119, V.Undef, x_1316, y_1317);
return new Tup(Add(a_1327.Get(0), ((V)(((ToNum(GetI(b_1326, 0)) - ToNum(a_1327.Get(0))) * hw_1124)))), Add(a_1327.Get(1), ((V)(((ToNum(GetI(b_1326, 1)) - ToNum(a_1327.Get(1))) * hw_1124)))));
return default;
}, 2, "", true);
byw_1127 = FnTup((V _arrowThis1337, int _argc1328, V x_1334, V y_1335, V z_1336, V _a1333, V[] _rest1329) => {
return CallT(glob_1107, V.Undef, ((V)(((50D + ((ToNum(x_1334) - 50D) * cyb_1090)) + (ToNum(z_1336) * syb_1091)))), y_1335);
}, 3, "", true);
bywZ_1128 = Fn((V _arrowThis1346, int _argc1338, V x_1344, V z_1345, V _a1342, V _a1343, V[] _rest1339) => {
return ((V)((((-(ToNum(x_1344) - 50D)) * syb_1091) + (ToNum(z_1345) * cyb_1090))));
}, 2, "", true);
set_1129 = Fn((V _arrowThis1356, int _argc1347, V e_1353, V a_1354, V v_1355, V _a1352, V[] _rest1348) => {
MC[] _mc1357 = _mc;
return InvokeC(e_1353, "setAttribute", ref _mc1357[127], a_1354, v_1355);
}, 3, "", true);
if (Truthy(GetC(D_1070, "body3", ref _ic1155[829]))) {
V B3_1358 = default;
V bx_1359 = default;
V by_1360 = default;
V bz_1361 = default;
V brx_1362 = default;
V bry_1363 = default;
V brz_1364 = default;
double t3_1365 = 0;
double c3_1366 = 0;
double s3_1367 = 0;
B3_1358 = GetC(D_1070, "body3", ref _ic1155[830]);
{ V _t1368 = GetC(B3_1358, "c", ref _ic1155[831]);
{ V _t1369 = ListOf(_t1368);
{ V _t1370 = GetIdx(_t1369, 0D);
bx_1359 = _t1370; }
{ V _t1371 = GetIdx(_t1369, 1D);
by_1360 = _t1371; }
{ V _t1372 = GetIdx(_t1369, 2D);
bz_1361 = _t1372; }
} }
{ V _t1373 = GetC(B3_1358, "r", ref _ic1155[832]);
{ V _t1374 = ListOf(_t1373);
{ V _t1375 = GetIdx(_t1374, 0D);
brx_1362 = _t1375; }
{ V _t1376 = GetIdx(_t1374, 1D);
bry_1363 = _t1376; }
{ V _t1377 = GetIdx(_t1374, 2D);
brz_1364 = _t1377; }
} }
t3_1365 = (ToNum((GetC(B3_1358, "tilt", ref _ic1155[833]) is var _t1378 && Truthy(_t1378) ? _t1378 : ((V)(0D)))) * D2R_11);
c3_1366 = FdLibm.Cos(t3_1365);
s3_1367 = FdLibm.Sin(t3_1365);
Call(set_1129, V.Undef, GetC(E_1072, "body", ref _ic1155[834]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + ((ToNum(bx_1359) - 50D) * cyb_1090)) + (ToNum(bz_1361) * syb_1091)))), by_1360, Arr(Arr(((V)((ToNum(brx_1362) * cyb_1090))), ((V)(0D))), Arr(((V)(((ToNum(bry_1363) * s3_1367) * syb_1091))), ((V)((ToNum(bry_1363) * c3_1366)))), Arr(((V)(((ToNum(brz_1364) * c3_1366) * syb_1091))), ((V)(((-ToNum(brz_1364)) * s3_1367)))))), glob_1107));
} else {
if (Truthy(GetC(I_1067, "furB", ref _ic1155[835]))) {
Call(set_1129, V.Undef, GetC(E_1072, "body", ref _ic1155[836]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(furPts_31, V.Undef, GetC(I_1067, "furB", ref _ic1155[837]), ((V)(yb_1084))), "map", ref _mc1388[128], Fn((V _arrowThis1386, int _argc1379, V p_1385, V _a1382, V _a1383, V _a1384, V[] _rest1380) => {
Tup q_1387 = default;
q_1387 = CallT(glob_1107, V.Undef, GetI(p_1385, 0), GetI(p_1385, 1));
return ((V)(JsStrBuf.Begin().N(H423(ToNum(q_1387.Get(0)))).S(" ").N(H423(ToNum(q_1387.Get(1)))).End()));
return default;
}, 1, "", true)), "join", ref _mc1388[129], ((V)("L")))).S("Z").End())));
} else {
Call(set_1129, V.Undef, GetC(E_1072, "body", ref _ic1155[838]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "body", ref _ic1155[839]), glob_1107));
}
}
if (Truthy(GetC(E_1072, "lumps", ref _ic1155[840]))) {
double dB_1389 = 0;
dB_1389 = (ToNum((Truthy(GetC(D_1070, "body3", ref _ic1155[843])) ? GetI(GetC(GetC(D_1070, "body3", ref _ic1155[841]), "c", ref _ic1155[842]), 2) : ((V)(0D)))) * cyb_1090);
InvokeC(GetC(D_1070, "lumps", ref _ic1155[853]), "forEach", ref _mc1388[131], Fn((V _arrowThis1398, int _argc1390, V L_1396, V i_1397, V _a1394, V _a1395, V[] _rest1391) => {
MC[] _mc1418 = _mc;
IC[] _ic1408 = _ic;
V lx_1399 = default;
V ly_1400 = default;
V lz_1401 = default;
V lrx_1402 = default;
V lry_1403 = default;
V lrz_1404 = default;
V el_1405 = default;
V fr_1406 = default;
{ V _t1407 = GetC(L_1396, "c", ref _ic1408[844]);
{ V _t1409 = ListOf(_t1407);
{ V _t1410 = GetIdx(_t1409, 0D);
lx_1399 = _t1410; }
{ V _t1411 = GetIdx(_t1409, 1D);
ly_1400 = _t1411; }
{ V _t1412 = GetIdx(_t1409, 2D);
lz_1401 = _t1412; }
} }
{ V _t1413 = GetC(L_1396, "r", ref _ic1408[845]);
{ V _t1414 = ListOf(_t1413);
{ V _t1415 = GetIdx(_t1414, 0D);
lrx_1402 = _t1415; }
{ V _t1416 = GetIdx(_t1414, 1D);
lry_1403 = _t1416; }
{ V _t1417 = GetIdx(_t1414, 2D);
lrz_1404 = _t1417; }
} }
el_1405 = GetK(GetC(E_1072, "lumps", ref _ic1408[846]), i_1397);
fr_1406 = (((((-(ToNum(lx_1399) - 50D)) * syb_1091) + (ToNum(lz_1401) * cyb_1090)) > dB_1389) ? V.True : V.False);
Call(set_1129, V.Undef, el_1405, ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + ((ToNum(lx_1399) - 50D) * cyb_1090)) + (ToNum(lz_1401) * syb_1091)))), ly_1400, Arr(Arr(((V)((ToNum(lrx_1402) * cyb_1090))), ((V)(0D))), Arr(((V)(0D)), lry_1403), Arr(((V)((ToNum(lrz_1404) * syb_1091))), ((V)(0D))))), glob_1107));
if (!SEq(fr_1406, GetC(el_1405, "__fr", ref _ic1408[847]))) {
SetC(el_1405, "__fr", fr_1406, ref _ic1408[848]);
InvokeC(GetC(el_1405, "parentNode", ref _ic1408[852]), "insertBefore", ref _mc1418[130], el_1405, (Truthy(fr_1406) ? GetC(GetC(E_1072, "body", ref _ic1408[849]), "nextSibling", ref _ic1408[850]) : GetC(E_1072, "body", ref _ic1408[851])));
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(E_1072, "neck3", ref _ic1155[854]))) {
V N3_1419 = default;
V nx_1420 = default;
V ny_1421 = default;
V nz_1422 = default;
V nrx_1423 = default;
V nry_1424 = default;
V nrz_1425 = default;
N3_1419 = GetC(D_1070, "neck3", ref _ic1155[855]);
{ V _t1426 = GetC(N3_1419, "c", ref _ic1155[856]);
{ V _t1427 = ListOf(_t1426);
{ V _t1428 = GetIdx(_t1427, 0D);
nx_1420 = _t1428; }
{ V _t1429 = GetIdx(_t1427, 1D);
ny_1421 = _t1429; }
{ V _t1430 = GetIdx(_t1427, 2D);
nz_1422 = _t1430; }
} }
{ V _t1431 = GetC(N3_1419, "r", ref _ic1155[857]);
{ V _t1432 = ListOf(_t1431);
{ V _t1433 = GetIdx(_t1432, 0D);
nrx_1423 = _t1433; }
{ V _t1434 = GetIdx(_t1432, 1D);
nry_1424 = _t1434; }
{ V _t1435 = GetIdx(_t1432, 2D);
nrz_1425 = _t1435; }
} }
Call(set_1129, V.Undef, GetC(E_1072, "neck3", ref _ic1155[858]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + ((ToNum(nx_1420) - 50D) * cyb_1090)) + (ToNum(nz_1422) * syb_1091)))), ny_1421, Arr(Arr(((V)((ToNum(nrx_1423) * cyb_1090))), ((V)(0D))), Arr(((V)(0D)), nry_1424), Arr(((V)((ToNum(nrz_1425) * syb_1091))), ((V)(0D))))), glob_1107));
}
pf_1130 = H419(ToNum(GetC(P_1068, "puff", ref _ic1155[859])), (-0.5), 1.2);
hF_1131 = (NumTruthy(pf_1130) ? FnTup((V _arrowThis1444, int _argc1436, V x_1442, V y_1443, V _a1440, V _a1441, V[] _rest1437) => {
double dy_1445 = 0;
double g_1446 = 0;
dy_1445 = (ToNum(y_1443) - 58D);
g_1446 = FdLibm.Exp((((-dy_1445) * dy_1445) / 80D));
return CallT(headT_1113, V.Undef, Add(x_1442, ((V)((((((LtN(x_1442, 50D) ? (-1D) : 1D) * pf_1130) * 3.2) * g_1446) * H419((System.Math.Abs((ToNum(x_1442) - 50D)) / 20D), 0D, 1D))))), y_1443);
return default;
}, 2, "", true) : headT_1113);
skD_1132 = (Truthy(GetC(I_1067, "furH", ref _ic1155[862])) ? ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(furPts_31, V.Undef, GetC(I_1067, "furH", ref _ic1155[860]), ((V)(yh_1085))), "map", ref _mc1388[132], Fn((V _arrowThis1454, int _argc1447, V p_1453, V _a1450, V _a1451, V _a1452, V[] _rest1448) => {
Tup q_1455 = default;
q_1455 = CallT(hF_1131, V.Undef, GetI(p_1453, 0), GetI(p_1453, 1));
return ((V)(JsStrBuf.Begin().N(H423(ToNum(q_1455.Get(0)))).S(" ").N(H423(ToNum(q_1455.Get(1)))).End()));
return default;
}, 1, "", true)), "join", ref _mc1388[133], ((V)("L")))).S("Z").End())) : Call(toD_32, V.Undef, GetC(R_1071, "skull", ref _ic1155[861]), hF_1131));
Call(set_1129, V.Undef, GetC(E_1072, "skull", ref _ic1155[863]), ((V)("d")), skD_1132);
Call(set_1129, V.Undef, GetC(E_1072, "clip", ref _ic1155[864]), ((V)("d")), skD_1132);
rd_1133 = H419(ToNum(GetC(P_1068, "red", ref _ic1155[865])), 0D, 1D);
gr_1134 = H419(ToNum(GetC(P_1068, "green", ref _ic1155[866])), 0D, 1D);
Call(set_1129, V.Undef, GetC(E_1072, "tintR", ref _ic1155[867]), ((V)("d")), skD_1132);
Call(set_1129, V.Undef, GetC(E_1072, "tintR", ref _ic1155[868]), ((V)("opacity")), ((V)(H423((rd_1133 * 0.34)))));
Call(set_1129, V.Undef, GetC(E_1072, "tintG", ref _ic1155[869]), ((V)("d")), skD_1132);
Call(set_1129, V.Undef, GetC(E_1072, "tintG", ref _ic1155[870]), ((V)("opacity")), ((V)(H423((gr_1134 * 0.26)))));
if ((gr_1134 > 0.01)) {
Call(set_1129, V.Undef, GetC(E_1072, "bodyG", ref _ic1155[871]), ((V)("d")), InvokeC(GetC(E_1072, "body", ref _ic1155[872]), "getAttribute", ref _mc1388[134], ((V)("d"))));
}
Call(set_1129, V.Undef, GetC(E_1072, "bodyG", ref _ic1155[873]), ((V)("opacity")), ((V)(H423((gr_1134 * 0.26)))));
keys_1135 = Lit(ref _sh[19], _ln[19], ((V)(0D)), ((V)(1D)), ((V)(1.5)), (!GetC(I_1067, "propZ", ref _ic1155[875]).IsNullish ? GetC(I_1067, "propZ", ref _ic1155[874]) : ((V)(5D))));
SetC(I_1067, "W", NewObj(0).V, ref _ic1155[876]);
LSK_1136 = (!GetC(D_1070, "sideK", ref _ic1155[878]).IsNullish ? GetC(D_1070, "sideK", ref _ic1155[877]) : ((V)(0.3)));
InvokeC(GetC(R_1071, "feet", ref _ic1155[934]), "forEach", ref _mc1388[137], Fn((V _arrowThis1464, int _argc1456, V f_1462, V i_1463, V _a1460, V _a1461, V[] _rest1457) => {
MC[] _mc1523 = _mc;
IC[] _ic1475 = _ic;
double st_1465 = 0;
double cy_1466 = 0;
V z_1467 = default;
V fo_1468 = default;
double X_1469 = 0;
double fsd_1470 = 0;
V FS0_1471 = default;
Tup FS_1472 = default;
V fd_1473 = default;
V zp_1474 = default;
st_1465 = H419(ToNum((((V)(ToNum(GetC(P_1068, "sit", ref _ic1475[879])))) is var _t1476 && Truthy(_t1476) ? _t1476 : ((V)(0D)))), 0D, 1D);
cy_1466 = ((ToNum(GetC(f_1462, "y", ref _ic1475[880])) - ToNum((Truthy(i_1463) ? GetC(P_1068, "footR", ref _ic1475[881]) : GetC(P_1068, "footL", ref _ic1475[882])))) + (st_1465 * 4.6));
z_1467 = Add((!GetC(D_1070, "footZ", ref _ic1475[884]).IsNullish ? GetC(D_1070, "footZ", ref _ic1475[883]) : ((V)(8D))), ((V)((st_1465 * 7D))));
fo_1468 = (((V)(ToNum((Truthy(i_1463) ? GetC(P_1068, "stR", ref _ic1475[885]) : GetC(P_1068, "stL", ref _ic1475[886]))))) is var _t1477 && Truthy(_t1477) ? _t1477 : ((V)(0D)));
X_1469 = (((50D + (((ToNum(GetC(f_1462, "x", ref _ic1475[887])) - 50D) * (1D + (st_1465 * 0.3))) * cyb_1090)) + (ToNum(fo_1468) * cyb_1090)) + ((ToNum(z_1467) - (ToNum((!GetC(D_1070, "footZ", ref _ic1475[889]).IsNullish ? GetC(D_1070, "footZ", ref _ic1475[888]) : ((V)(8D)))) * (1D - ToNum(LSK_1136)))) * syb_1091));
fsd_1470 = (LtN(GetC(f_1462, "x", ref _ic1475[890]), 50D) ? 1D : (-1D));
if (Truthy(GetC(D_1070, "web", ref _ic1475[891]))) {
V W_1478 = default;
V kk_1479 = default;
double ao_1480 = 0;
double co_1481 = 0;
double so_1482 = 0;
V bx0_1483 = default;
double d0_1484 = 0;
V mp_1485 = default;
V fd_1486 = default;
W_1478 = GetC(D_1070, "web", ref _ic1475[892]);
kk_1479 = (GetC(W_1478, "k", ref _ic1475[893]) is var _t1487 && Truthy(_t1487) ? _t1487 : ((V)(0.32)));
ao_1480 = ((ToNum((GetC(W_1478, "out", ref _ic1475[894]) is var _t1488 && Truthy(_t1488) ? _t1488 : ((V)(0D)))) * D2R_11) * (LtN(GetC(f_1462, "x", ref _ic1475[895]), 50D) ? (-1D) : 1D));
co_1481 = FdLibm.Cos(ao_1480);
so_1482 = FdLibm.Sin(ao_1480);
bx0_1483 = Add(((V)((50D + ((ToNum(GetC(f_1462, "x", ref _ic1475[896])) - 50D) * (1D + (st_1465 * 0.3)))))), fo_1468);
d0_1484 = (((-(ToNum(bx0_1483) - 50D)) * syb_1091) + (ToNum(z_1467) * cyb_1090));
mp_1485 = FnTup((V _arrowThis1497, int _argc1489, V u_1495, V v_1496, V _a1493, V _a1494, V[] _rest1490) => {
V wx_1498 = default;
double wz_1499 = 0;
wx_1498 = Add(Add(bx0_1483, ((V)((ToNum(u_1495) * co_1481)))), ((V)((ToNum(v_1496) * so_1482))));
wz_1499 = ((ToNum(z_1467) - (ToNum(u_1495) * so_1482)) + (ToNum(v_1496) * co_1481));
return CallT(glob_1107, V.Undef, ((V)(((50D + ((ToNum(wx_1498) - 50D) * cyb_1090)) + (wz_1499 * syb_1091)))), ((V)((cy_1466 + (ToNum(kk_1479) * ((((-(ToNum(wx_1498) - 50D)) * syb_1091) + (wz_1499 * cyb_1090)) - d0_1484))))));
return default;
}, 2, "", true);
fd_1486 = Call(toD_32, V.Undef, GetC(R_1071, "web", ref _ic1475[897]), mp_1485);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1475[898]), i_1463), "f", ref _ic1475[899]), ((V)("d")), fd_1486);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1475[900]), i_1463), "clip", ref _ic1475[901]), ((V)("d")), fd_1486);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1475[902]), i_1463), "p", ref _ic1475[903]), ((V)("d")), (Truthy(GetC(R_1071, "webT", ref _ic1475[905])) ? Call(toD_32, V.Undef, GetC(R_1071, "webT", ref _ic1475[904]), mp_1485) : ((V)(""))));
if (Truthy(GetC(GetK(GetC(E_1072, "feet", ref _ic1475[906]), i_1463), "leg", ref _ic1475[907]))) {
V L_1500 = default;
Tup h0_1501 = default;
Tup top_1502 = default;
L_1500 = GetC(W_1478, "leg", ref _ic1475[908]);
h0_1501 = CallT(mp_1485, V.Undef, ((V)(0D)), ((V)(0.6)));
top_1502 = CallT(glob_1107, V.Undef, ((V)(X_1469)), ((V)(Min((cy_1466 - 1D), ToNum(Add(GetC(L_1500, "top", ref _ic1475[909]), ((V)(((cy_1466 - ToNum(GetC(f_1462, "y", ref _ic1475[910]))) * 0.4)))))))));
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1475[911]), i_1463), "leg", ref _ic1475[912]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H423(ToNum(h0_1501.Get(0)))).S(" ").N(H423(ToNum(h0_1501.Get(1)))).S(" L").N(H423(ToNum(top_1502.Get(0)))).S(" ").N(H423(ToNum(top_1502.Get(1)))).End())));
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1475[913]), i_1463), "leg", ref _ic1475[914]), ((V)("stroke-width")), ((V)(H423((ToNum((GetC(L_1500, "w", ref _ic1475[915]) is var _t1503 && Truthy(_t1503) ? _t1503 : ((V)(3D)))) * System.Math.Sqrt(sy_1102))))));
}
SetK(keys_1135, ((V)((Truthy(i_1463) ? "footR" : "footL"))), Add(((V)(d0_1484)), (!GetC(D_1070, "footK", ref _ic1475[917]).IsNullish ? GetC(D_1070, "footK", ref _ic1475[916]) : ((V)((-10D))))));
SetK(GetC(I_1067, "W", ref _ic1475[918]), ((V)((Truthy(i_1463) ? "footR" : "footL"))), Call(glob_1107, V.Undef, ((V)(X_1469)), ((V)(cy_1466))));
return default;
}
FS0_1471 = (GetC(D_1070, "footS", ref _ic1475[919]) is var _t1504 && Truthy(_t1504) ? _t1504 : Arr(((V)(9D)), ((V)(5.5)), ((V)(8D))));
FS_1472 = new Tup(((V)((ToNum(GetI(FS0_1471, 0)) * (1D + (st_1465 * 0.06))))), ((V)((ToNum(GetI(FS0_1471, 1)) * (1D + (st_1465 * 0.75))))), GetI(FS0_1471, 2));
fd_1473 = Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(X_1469)), ((V)(cy_1466)), Arr(Arr(((V)((ToNum(FS_1472.Get(0)) * cyb_1090))), ((V)(0D))), Arr(((V)(((((fsd_1470 * st_1465) * ToNum(FS_1472.Get(1))) * 0.28) * cyb_1090))), FS_1472.Get(1)), Arr(((V)((ToNum(FS_1472.Get(2)) * syb_1091))), ((V)(0D))))), glob_1107);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1475[920]), i_1463), "f", ref _ic1475[921]), ((V)("d")), fd_1473);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1475[922]), i_1463), "clip", ref _ic1475[923]), ((V)("d")), fd_1473);
zp_1474 = Add(z_1467, ((V)(7.5)));
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1475[924]), i_1463), "p", ref _ic1475[925]), ((V)("d")), InvokeC(InvokeC((GetC(D_1070, "pads", ref _ic1475[927]) is var _t1522 && Truthy(_t1522) ? _t1522 : Arr(Arr(((V)(0D)), ((V)(1D)), ((V)(5D)), ((V)(2.8))))), "map", ref _mc1523[135], Fn((V _arrowThis1520, int _argc1505, V _a1507, V _a1508, V _a1509, V _a1510, V[] _rest1506) => {
IC[] _ic1521 = _ic;
V dx_1513 = default;
V dy_1515 = default;
V rx_1517 = default;
V ry_1519 = default;
{ V _t1511 = ListOf(_a1507);
{ V _t1512 = GetIdx(_t1511, 0D);
dx_1513 = _t1512; }
{ V _t1514 = GetIdx(_t1511, 1D);
dy_1515 = _t1514; }
{ V _t1516 = GetIdx(_t1511, 2D);
rx_1517 = _t1516; }
{ V _t1518 = GetIdx(_t1511, 3D);
ry_1519 = _t1518; }
}
return Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + (ToNum(Add(((V)(((ToNum(Add(((V)(((ToNum(GetC(f_1462, "x", ref _ic1521[926])) * (1D + (st_1465 * 0.3))) - (st_1465 * 15D)))), dx_1513)) - (((fsd_1470 * st_1465) * ToNum(dy_1515)) * 0.28)) - 50D))), fo_1468)) * cyb_1090)) + (ToNum(zp_1474) * syb_1091)))), ((V)(((cy_1466 + (ToNum(dy_1515) * (1D + (st_1465 * 0.75)))) - (st_1465 * 0.8)))), Arr(Arr(((V)((ToNum(rx_1517) * cyb_1090))), ((V)(0D))), Arr(((V)(0D)), ((V)((ToNum(ry_1519) * (1D + (st_1465 * 0.6)))))))), glob_1107);
}, 1, "", true)), "join", ref _mc1523[136], ((V)(" "))));
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1475[928]), i_1463), "p", ref _ic1475[929]), ((V)("opacity")), ((V)(H423((0.9 * H417((cyb_1090 * 3D)))))));
SetK(keys_1135, ((V)((Truthy(i_1463) ? "footR" : "footL"))), Add(((V)((((-(ToNum(GetC(f_1462, "x", ref _ic1475[930])) - 50D)) * syb_1091) + (ToNum(z_1467) * cyb_1090)))), (!GetC(D_1070, "footK", ref _ic1475[932]).IsNullish ? GetC(D_1070, "footK", ref _ic1475[931]) : ((V)((-10D))))));
SetK(GetC(I_1067, "W", ref _ic1475[933]), ((V)((Truthy(i_1463) ? "footR" : "footL"))), Call(glob_1107, V.Undef, ((V)(X_1469)), ((V)(cy_1466))));
return default;
}, 2, "", true));
if (Truthy(GetC(E_1072, "crest", ref _ic1155[935]))) {
InvokeC(GetC(D_1070, "crest", ref _ic1155[944]), "forEach", ref _mc1388[138], Fn((V _arrowThis1532, int _argc1524, V C_1530, V i_1531, V _a1528, V _a1529, V[] _rest1525) => {
IC[] _ic1541 = _ic;
double a_1533 = 0;
double ca_1534 = 0;
double sa_1535 = 0;
V u0_1536 = default;
V v0_1537 = default;
double tu_1538 = 0;
double st_1539 = 0;
double ct_1540 = 0;
a_1533 = (((ToNum(Add((GetC(P_1068, "earL", ref _ic1541[936]) is var _t1542 && Truthy(_t1542) ? _t1542 : ((V)(0D))), (GetC(P_1068, "earR", ref _ic1541[937]) is var _t1543 && Truthy(_t1543) ? _t1543 : ((V)(0D))))) / 2D) * ToNum((!GetC(C_1530, "k", ref _ic1541[939]).IsNullish ? GetC(C_1530, "k", ref _ic1541[938]) : ((V)(1D))))) * D2R_11);
ca_1534 = FdLibm.Cos(a_1533);
sa_1535 = FdLibm.Sin(a_1533);
{ V _t1544 = GetC(C_1530, "root", ref _ic1541[940]);
{ V _t1545 = ListOf(_t1544);
{ V _t1546 = GetIdx(_t1545, 0D);
u0_1536 = _t1546; }
{ V _t1547 = GetIdx(_t1545, 1D);
v0_1537 = _t1547; }
} }
tu_1538 = (ToNum((GetC(C_1530, "turn", ref _ic1541[941]) is var _t1548 && Truthy(_t1548) ? _t1548 : ((V)(0D)))) * D2R_11);
st_1539 = FdLibm.Sin(tu_1538);
ct_1540 = FdLibm.Cos(tu_1538);
Call(set_1129, V.Undef, GetK(GetC(E_1072, "crest", ref _ic1541[942]), i_1531), ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1071, "crest", ref _ic1541[943]), i_1531), FnTup((V _arrowThis1557, int _argc1549, V u_1555, V v_1556, V _a1553, V _a1554, V[] _rest1550) => {
double du_1558 = 0;
double dv_1559 = 0;
double U_1560 = 0;
V V_1561 = default;
du_1558 = (ToNum(u_1555) - ToNum(u0_1536));
dv_1559 = (ToNum(v_1556) - ToNum(v0_1537));
U_1560 = (ToNum(Add(u0_1536, ((V)((du_1558 * ca_1534))))) - (dv_1559 * sa_1535));
V_1561 = Add(Add(v0_1537, ((V)((du_1558 * sa_1535)))), ((V)((dv_1559 * ca_1534))));
return CallT(sph_1115, V.Undef, Add(HX_1075, ((V)((U_1560 * st_1539)))), V_1561, ((V)(((-U_1560) * ct_1540))));
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
}
InvokeC(GetC(R_1071, "ears", ref _ic1155[1041]), "forEach", ref _mc1388[144], Fn((V _arrowThis1570, int _argc1562, V e_1568, V i_1569, V _a1566, V _a1567, V[] _rest1563) => {
MC[] _mc1645 = _mc;
IC[] _ic1584 = _ic;
double a_1571 = 0;
V px_1572 = default;
V py_1573 = default;
V S_1574 = default;
V pts_1575 = default;
V EP_1576 = default;
double lim_1577 = 0;
V zm_1578 = default;
V bend_1579 = default;
V ed_1580 = default;
V hdAt_1581 = default;
V tq_1582 = default;
Tup tb_1583 = default;
a_1571 = (ToNum((Truthy(GetC(e_1568, "flop", ref _ic1584[951])) ? ((V)((ToNum((LtN(GetC(e_1568, "side", ref _ic1584[947]), 0D) ? GetC(P_1068, "earL", ref _ic1584[945]) : ((V)((-ToNum(GetC(P_1068, "earR", ref _ic1584[946]))))))) * 0.9))) : (LtN(GetC(e_1568, "side", ref _ic1584[950]), 0D) ? ((V)((-ToNum(GetC(P_1068, "earL", ref _ic1584[948]))))) : GetC(P_1068, "earR", ref _ic1584[949])))) * D2R_11);
{ V _t1585 = GetC(e_1568, "pivot", ref _ic1584[952]);
{ V _t1586 = ListOf(_t1585);
{ V _t1587 = GetIdx(_t1586, 0D);
px_1572 = _t1587; }
{ V _t1588 = GetIdx(_t1586, 1D);
py_1573 = _t1588; }
} }
S_1574 = GetC(e_1568, "S", ref _ic1584[953]);
pts_1575 = (Truthy(GetC(e_1568, "__pt", ref _ic1584[958])) ? Seq(SetC(GetC(e_1568, "__pt", ref _ic1584[954]), "length", ((V)(0D)), ref _ic1584[955]), GetC(e_1568, "__pt", ref _ic1584[956])) : SetC(e_1568, "__pt", Arr(), ref _ic1584[957]));
EP_1576 = (GetC(e_1568, "__pp", ref _ic1584[959]) is var _t1589 && Truthy(_t1589) ? _t1589 : SetC(e_1568, "__pp", Arr(), ref _ic1584[960]));
lim_1577 = ((ToNum(SR_1078) * ToNum(SR_1078)) * 0.81);
if (Truthy(GetC(e_1568, "lobe", ref _ic1584[961]))) {
V lx_1590 = default;
V ly_1591 = default;
V la_1592 = default;
V lb_1593 = default;
V lc_1594 = default;
V lz_1595 = default;
V lr_1596 = default;
double ca_1597 = 0;
double sa_1598 = 0;
double vx_1599 = 0;
double vy_1600 = 0;
double cx_1601 = 0;
V cy_1602 = default;
double rr_1603 = 0;
double cr_1604 = 0;
double sr_1605 = 0;
V pv_1606 = default;
Tup C_1607 = default;
V ld_1608 = default;
double bk_1609 = 0;
V msh_1610 = default;
{ V _t1611 = GetC(e_1568, "lobe", ref _ic1584[962]);
{ V _t1612 = ListOf(_t1611);
{ V _t1613 = GetIdx(_t1612, 0D);
lx_1590 = _t1613; }
{ V _t1614 = GetIdx(_t1612, 1D);
ly_1591 = _t1614; }
{ V _t1615 = GetIdx(_t1612, 2D);
la_1592 = _t1615; }
{ V _t1616 = GetIdx(_t1612, 3D);
lb_1593 = _t1616; }
{ V _t1617 = GetIdx(_t1612, 4D);
lc_1594 = _t1617; }
{ V _t1618 = GetIdx(_t1612, 5D);
lz_1595 = _t1618; }
{ V _t1619 = GetIdx(_t1612, 6D);
lr_1596 = _t1619; }
} }
ca_1597 = FdLibm.Cos(a_1571);
sa_1598 = FdLibm.Sin(a_1571);
vx_1599 = (ToNum(lx_1590) - ToNum(px_1572));
vy_1600 = (ToNum(ly_1591) - ToNum(py_1573));
cx_1601 = (ToNum(Add(px_1572, ((V)((vx_1599 * ca_1597))))) - (vy_1600 * sa_1598));
cy_1602 = Add(Add(py_1573, ((V)((vx_1599 * sa_1598)))), ((V)((vy_1600 * ca_1597))));
rr_1603 = ((ToNum((lr_1596 is var _t1620 && Truthy(_t1620) ? _t1620 : ((V)(0D)))) * D2R_11) + a_1571);
cr_1604 = FdLibm.Cos(rr_1603);
sr_1605 = FdLibm.Sin(rr_1603);
pv_1606 = FnTup((V _arrowThis1630, int _argc1621, V x_1627, V y_1628, V z_1629, V _a1626, V[] _rest1622) => {
double z1_1631 = 0;
z1_1631 = (((-ToNum(x_1627)) * syh_1093) + (ToNum(z_1629) * cyh_1092));
return new Tup(((V)(((ToNum(x_1627) * cyh_1092) + (ToNum(z_1629) * syh_1093)))), ((V)(((ToNum(y_1628) * cp_1094) - ((z1_1631 * sp_1095) * KY_1081)))));
return default;
}, 3, "", true);
C_1607 = CallT(pv_1606, V.Undef, ((V)((cx_1601 - ToNum(HX_1075)))), ((V)((ToNum(cy_1602) - ToNum(HY_1076)))), (lz_1595 is var _t1632 && Truthy(_t1632) ? _t1632 : ((V)(0D))));
ld_1608 = Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_1075, C_1607.Get(0)), Add(HY_1076, C_1607.Get(1)), Arr(Call(pv_1606, V.Undef, ((V)((ToNum(la_1592) * cr_1604))), ((V)((ToNum(la_1592) * sr_1605))), ((V)(0D))), Call(pv_1606, V.Undef, ((V)(((-ToNum(lb_1593)) * sr_1605))), ((V)((ToNum(lb_1593) * cr_1604))), ((V)(0D))), Call(pv_1606, V.Undef, ((V)(0D)), ((V)(0D)), lc_1594))), headT_1113);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "ears", ref _ic1584[963]), i_1569), "o", ref _ic1584[964]), ((V)("d")), ld_1608);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "ears", ref _ic1584[965]), i_1569), "clip", ref _ic1584[966]), ((V)("d")), ld_1608);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "ears", ref _ic1584[967]), i_1569), "n", ref _ic1584[968]), ((V)("opacity")), ((V)(0D)));
bk_1609 = (1D - H417(((((-ToNum(GetC(e_1568, "side", ref _ic1584[969]))) * syh_1093) - 0.2) / 0.35)));
msh_1610 = ((V)(JsStrBuf.Begin().S("translate(").N(H423((((((-ToNum(GetC(e_1568, "side", ref _ic1584[970]))) * ((cyh_1092 < 0D) ? (-1D) : 1D)) * (1D - bk_1609)) * 2D) * ToNum(Add(la_1592, lb_1593))))).S(" 0)").End()));
InvokeC((GetC(GetK(GetC(E_1072, "ears", ref _ic1584[972]), i_1569), "mk", ref _ic1584[973]) is var _t1644 && Truthy(_t1644) ? _t1644 : Arr()), "forEach", ref _mc1645[140], Fn((V _arrowThis1641, int _argc1633, V m_1639, V j_1640, V _a1637, V _a1638, V[] _rest1634) => {
MC[] _mc1643 = _mc;
IC[] _ic1642 = _ic;
Call(set_1129, V.Undef, m_1639, ((V)("d")), (Truthy(j_1640) ? InvokeC(GetC(E_1072, "body", ref _ic1642[971]), "getAttribute", ref _mc1643[139], ((V)("d"))) : skD_1132));
Call(set_1129, V.Undef, m_1639, ((V)("transform")), msh_1610);
return default;
}, 2, "", true));
SetK(keys_1135, ((V)((Truthy(i_1569) ? "earR" : "earL"))), ((V)(2.5)));
SetK(GetC(I_1067, "W", ref _ic1584[974]), ((V)((Truthy(i_1569) ? "earR" : "earL"))), Call(headT_1113, V.Undef, Add(HX_1075, C_1607.Get(0)), Add(Add(HY_1076, C_1607.Get(1)), ((V)((ToNum(lb_1593) * 0.8))))));
return default;
}
zm_1578 = Fn((V _arrowThis1654, int _argc1646, V x_1652, V y_1653, V _a1650, V _a1651, V[] _rest1647) => {
IC[] _ic1658 = _ic;
double dx_1655 = 0;
double dy_1656 = 0;
double q_1657 = 0;
dx_1655 = (ToNum(x_1652) - ToNum(HX_1075));
dy_1656 = (ToNum(y_1653) - ToNum(HY_1076));
q_1657 = ((1D - ((dx_1655 / ToNum(SR_1078)) * (dx_1655 / ToNum(SR_1078)))) - ((dy_1656 / ToNum(SRY_1080)) * (dy_1656 / ToNum(SRY_1080))));
return ((V)((Truthy(GetC(e_1568, "flop", ref _ic1658[975])) ? ((q_1657 > 0D) ? ((0.12 * ToNum(SR_1078)) * System.Math.Sqrt(q_1657)) : 1D) : ((q_1657 > 0D) ? (((-0.35) * ToNum(SR_1078)) * System.Math.Sqrt(q_1657)) : 0D))));
return default;
}, 2, "", true);
bend_1579 = FnTup((V _arrowThis1668, int _argc1659, V x_1665, V y_1666, V w_1667, V _a1664, V[] _rest1660) => {
double vx_1669 = 0;
double vy_1670 = 0;
double c_1671 = 0;
double s_1672 = 0;
vx_1669 = (ToNum(x_1665) - ToNum(px_1572));
vy_1670 = (ToNum(y_1666) - ToNum(py_1573));
c_1671 = FdLibm.Cos((a_1571 * ToNum(w_1667)));
s_1672 = FdLibm.Sin((a_1571 * ToNum(w_1667)));
return new Tup(((V)((ToNum(Add(px_1572, ((V)((vx_1669 * c_1671))))) - (vy_1670 * s_1672)))), Add(Add(py_1573, ((V)((vx_1669 * s_1672)))), ((V)((vy_1670 * c_1671)))));
return default;
}, 3, "", true);
{
foreach (V _k1673 in new JsIter(GetC(S_1574, "secs", ref _ic1584[976]))) {
V q_1674 = default;
q_1674 = _k1673;
double w_1675 = 0;
double c_1676 = 0;
double s_1677 = 0;
double nx_1678 = 0;
double ny_1679 = 0;
V cx_1680 = default;
V cy_1681 = default;
w_1675 = Pow(ToNum(GetC(q_1674, "s", ref _ic1584[977])), 1.3);
c_1676 = FdLibm.Cos((a_1571 * w_1675));
s_1677 = FdLibm.Sin((a_1571 * w_1675));
nx_1678 = ((ToNum(GetC(S_1574, "nx", ref _ic1584[978])) * c_1676) - (ToNum(GetC(S_1574, "ny", ref _ic1584[979])) * s_1677));
ny_1679 = ((ToNum(GetC(S_1574, "nx", ref _ic1584[980])) * s_1677) + (ToNum(GetC(S_1574, "ny", ref _ic1584[981])) * c_1676));
{ Tup _t1682 = CallT(bend_1579, V.Undef, GetC(q_1674, "cx", ref _ic1584[982]), GetC(q_1674, "cy", ref _ic1584[983]), ((V)(w_1675))).Listed();
cx_1680 = _t1682.Get(0);
cy_1681 = _t1682.Get(1);
}
{
double k_1683 = 0;
k_1683 = 0D;
while (true) {
if (!((k_1683 < 14D))) break;
double f_1685 = 0;
double cf_1686 = 0;
V X_1687 = default;
V Y_1688 = default;
double Z_1689 = 0;
double dx_1690 = 0;
double dy_1691 = 0;
f_1685 = ((k_1683 / 14D) * TAU_12);
cf_1686 = FdLibm.Cos(f_1685);
X_1687 = Add(cx_1680, ((V)(((nx_1678 * ToNum(GetC(q_1674, "hw", ref _ic1584[984]))) * cf_1686))));
Y_1688 = Add(cy_1681, ((V)(((ny_1679 * ToNum(GetC(q_1674, "hw", ref _ic1584[985]))) * cf_1686))));
if (!(Truthy(GetC(e_1568, "flop", ref _ic1584[986])))) {
double wr_1692 = 0;
wr_1692 = (1D - H417(((ToNum(GetC(q_1674, "s", ref _ic1584[987])) - 0.08) / 0.3)));
if ((wr_1692 > 0D)) {
double dx0_1693 = 0;
double dy0_1694 = 0;
double rr_1695 = 0;
dx0_1693 = (ToNum(X_1687) - ToNum(HX_1075));
dy0_1694 = (ToNum(Y_1688) - ToNum(HY_1076));
rr_1695 = Hypot((dx0_1693 / ToNum(SR_1078)), (dy0_1694 / ToNum(SRY_1080)));
if ((rr_1695 > 0.94)) {
double r1_1696 = 0;
r1_1696 = (0.94 + ((rr_1695 - 0.94) * (1D - wr_1692)));
X_1687 = Add(HX_1075, ((V)(((dx0_1693 * r1_1696) / rr_1695))));
Y_1688 = Add(HY_1076, ((V)(((dy0_1694 * r1_1696) / rr_1695))));
}
}
}
Z_1689 = ((ToNum(Call(zm_1578, V.Undef, X_1687, Y_1688)) - (ToNum(GetC(q_1674, "hd", ref _ic1584[988])) * 0.15)) + (ToNum(GetC(q_1674, "hd", ref _ic1584[989])) * FdLibm.Sin(f_1685)));
dx_1690 = (ToNum(X_1687) - ToNum(HX_1075));
dy_1691 = (ToNum(Y_1688) - ToNum(HY_1076));
if (Truthy((GetC(e_1568, "flop", ref _ic1584[990]) is var _t1697 && Truthy(_t1697) ? _t1697 : ((((((dx_1690 / ToNum(SR_1078)) * (dx_1690 / ToNum(SR_1078))) + ((dy_1691 / ToNum(SRY_1080)) * (dy_1691 / ToNum(SRY_1080)))) + ((Z_1689 / ToNum(SR_1078)) * (Z_1689 / ToNum(SR_1078)))) >= 0.81) ? V.True : V.False)))) {
V sx_1698 = default;
V sy_1699 = default;
V j_1700 = default;
V q_1701 = default;
{ Tup _t1702 = CallT(sph_1115, V.Undef, X_1687, Y_1688, ((V)(Z_1689))).Listed();
sx_1698 = _t1702.Get(0);
sy_1699 = _t1702.Get(1);
}
j_1700 = GetLen(pts_1575);
q_1701 = GetK(EP_1576, j_1700);
if (!(Truthy(q_1701))) {
SetK(EP_1576, j_1700, (q_1701 = Arr(((V)(0D)), ((V)(0D)))));
}
SetIdx(q_1701, 0D, sx_1698);
SetIdx(q_1701, 1D, sy_1699);
PushC(pts_1575, ref _mc1645[141], q_1701);
}
k_1683++;
}
}
}
}
ed_1580 = Call(closedD_36, V.Undef, Call(hull_35, V.Undef, pts_1575));
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "ears", ref _ic1584[991]), i_1569), "o", ref _ic1584[992]), ((V)("d")), ed_1580);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "ears", ref _ic1584[993]), i_1569), "clip", ref _ic1584[994]), ((V)("d")), ed_1580);
hdAt_1581 = Fn((V _arrowThis1710, int _argc1703, V s_1709, V _a1706, V _a1707, V _a1708, V[] _rest1704) => {
IC[] _ic1716 = _ic;
V L_1711 = default;
double j_1712 = 0;
V A_1713 = default;
V B_1714 = default;
double u_1715 = 0;
L_1711 = GetC(S_1574, "secs", ref _ic1716[995]);
j_1712 = 0D;
while (((j_1712 < (ToNum(GetLen(L_1711)) - 2D)) && Lt(GetC(GetIdx(L_1711, (j_1712 + 1D)), "s", ref _ic1716[996]), s_1709))) {
j_1712++;
}
A_1713 = GetIdx(L_1711, j_1712);
B_1714 = (GetIdx(L_1711, (j_1712 + 1D)) is var _t1717 && Truthy(_t1717) ? _t1717 : A_1713);
u_1715 = (Gt(GetC(B_1714, "s", ref _ic1716[1000]), GetC(A_1713, "s", ref _ic1716[1001])) ? H419(((ToNum(s_1709) - ToNum(GetC(A_1713, "s", ref _ic1716[997]))) / (ToNum(GetC(B_1714, "s", ref _ic1716[998])) - ToNum(GetC(A_1713, "s", ref _ic1716[999])))), 0D, 1D) : 0D);
return Call(lerp_15, V.Undef, GetC(A_1713, "hd", ref _ic1716[1004]), GetC(B_1714, "hd", ref _ic1716[1005]), ((V)(u_1715)));
return default;
}, 1, "", true);
if (Truthy(GetC(e_1568, "n", ref _ic1584[1006]))) {
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "ears", ref _ic1584[1007]), i_1569), "n", ref _ic1584[1008]), ((V)("d")), Call(toD_32, V.Undef, GetC(e_1568, "n", ref _ic1584[1009]), FnTup((V _arrowThis1726, int _argc1718, V x_1724, V y_1725, V _a1722, V _a1723, V[] _rest1719) => {
IC[] _ic1731 = _ic;
double s_1727 = 0;
V hd_1728 = default;
V bx_1729 = default;
V by_1730 = default;
s_1727 = H419(((((ToNum(x_1724) - ToNum(px_1572)) * ToNum(GetC(e_1568, "ux", ref _ic1731[1010]))) + ((ToNum(y_1725) - ToNum(py_1573)) * ToNum(GetC(e_1568, "uy", ref _ic1731[1011])))) / ToNum(GetC(S_1574, "amax", ref _ic1731[1012]))), 0D, 1D);
hd_1728 = Call(hdAt_1581, V.Undef, ((V)(s_1727)));
{ Tup _t1732 = CallT(bend_1579, V.Undef, x_1724, y_1725, ((V)(Pow(s_1727, 1.3)))).Listed();
bx_1729 = _t1732.Get(0);
by_1730 = _t1732.Get(1);
}
return CallT(sph_1115, V.Undef, bx_1729, by_1730, ((V)(((ToNum(Call(zm_1578, V.Undef, bx_1729, by_1730)) - (ToNum(hd_1728) * 0.15)) + (ToNum(hd_1728) * 0.85)))));
return default;
}, 2, "", true)));
}
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "ears", ref _ic1584[1013]), i_1569), "n", ref _ic1584[1014]), ((V)("opacity")), ((V)(H423((0.8 * H417(((cyh_1092 * cp_1094) * 3D)))))));
SetK(keys_1135, ((V)((Truthy(i_1569) ? "earR" : "earL"))), (Truthy(GetC(e_1568, "behind", ref _ic1584[1016])) ? ((V)((-99D))) : Add(Call(sphZ_1116, V.Undef, px_1572, py_1573, Call(zm_1578, V.Undef, px_1572, py_1573)), ((V)((Truthy(GetC(e_1568, "flop", ref _ic1584[1015])) ? 2.5 : 1D))))));
if (Truthy((((GetC(D_1070, "earSlide", ref _ic1584[1017]) is var _t1733 && !Truthy(_t1733) ? _t1733 : GetC(GetK(GetC(E_1072, "ears", ref _ic1584[1018]), i_1569), "mk", ref _ic1584[1019])) is var _t1734 && !Truthy(_t1734) ? _t1734 : (!(Truthy(GetC(e_1568, "flop", ref _ic1584[1020]))) ? V.True : V.False)) is var _t1735 && !Truthy(_t1735) ? _t1735 : (!(Truthy(GetC(e_1568, "behind", ref _ic1584[1021]))) ? V.True : V.False)))) {
V dz_1736 = default;
double bk_1737 = 0;
Tup P0_1738 = default;
Tup HC_1739 = default;
double vx_1740 = 0;
double vy_1741 = 0;
V vl_1742 = default;
double dd_1743 = 0;
dz_1736 = Call(sphZ_1116, V.Undef, px_1572, py_1573, Call(zm_1578, V.Undef, px_1572, py_1573));
bk_1737 = (1D - H417((ToNum(Add(dz_1736, ((V)(2D)))) / 12D)));
P0_1738 = CallT(sph_1115, V.Undef, px_1572, py_1573, Call(zm_1578, V.Undef, px_1572, py_1573));
HC_1739 = CallT(headT_1113, V.Undef, HX_1075, HY_1076);
vx_1740 = (ToNum(HC_1739.Get(0)) - ToNum(P0_1738.Get(0)));
vy_1741 = (ToNum(HC_1739.Get(1)) - ToNum(P0_1738.Get(1)));
vl_1742 = (((V)(Hypot(vx_1740, vy_1741))) is var _t1744 && Truthy(_t1744) ? _t1744 : ((V)(1D)));
dd_1743 = (((1D - bk_1737) * 2.2) * ToNum(GetC(S_1574, "amax", ref _ic1584[1022])));
InvokeC(GetC(GetK(GetC(E_1072, "ears", ref _ic1584[1024]), i_1569), "mk", ref _ic1584[1025]), "forEach", ref _mc1645[143], Fn((V _arrowThis1753, int _argc1745, V m_1751, V j_1752, V _a1749, V _a1750, V[] _rest1746) => {
MC[] _mc1755 = _mc;
IC[] _ic1754 = _ic;
Call(set_1129, V.Undef, m_1751, ((V)("d")), (Truthy(j_1752) ? InvokeC(GetC(E_1072, "body", ref _ic1754[1023]), "getAttribute", ref _mc1755[142], ((V)("d"))) : skD_1132));
Call(set_1129, V.Undef, m_1751, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(((vx_1740 / ToNum(vl_1742)) * dd_1743))).S(" ").N(H423(((vy_1741 / ToNum(vl_1742)) * dd_1743))).S(")").End())));
Call(set_1129, V.Undef, m_1751, ((V)("stroke-opacity")), ((V)(H423((1D - H417((dd_1743 / 2D)))))));
return default;
}, 2, "", true));
SetK(keys_1135, ((V)((Truthy(i_1569) ? "earR" : "earL"))), ((V)(2.5)));
}
if (Truthy((GetC(D_1070, "earK", ref _ic1584[1026]) is var _t1756 && !Truthy(_t1756) ? _t1756 : (!(Truthy(GetC(e_1568, "behind", ref _ic1584[1027]))) ? V.True : V.False)))) {
V k_1757 = default;
double hf_1758 = 0;
k_1757 = Add(GetK(keys_1135, ((V)((Truthy(i_1569) ? "earR" : "earL")))), GetC(D_1070, "earK", ref _ic1584[1028]));
hf_1758 = (cyh_1092 * cp_1094);
if (!GetC(D_1070, "earF", ref _ic1584[1029]).IsNullish) {
if (Truthy(GetC(I_1067, "eBk", ref _ic1584[1030]))) {
if (Gt(((V)(hf_1758)), Add(GetC(D_1070, "earF", ref _ic1584[1031]), ((V)(0.05))))) {
SetC(I_1067, "eBk", ((V)(0D)), ref _ic1584[1032]);
}
} else {
if ((hf_1758 < (ToNum(GetC(D_1070, "earF", ref _ic1584[1033])) - 0.05))) {
SetC(I_1067, "eBk", ((V)(1D)), ref _ic1584[1034]);
}
}
}
SetK(keys_1135, ((V)((Truthy(i_1569) ? "earR" : "earL"))), ((GtN(k_1757, 1.35) && !(Truthy(GetC(I_1067, "eBk", ref _ic1584[1035])))) ? k_1757 : ((V)((-40D)))));
}
tq_1582 = GetIdx(GetC(S_1574, "secs", ref _ic1584[1036]), (ToNum(GetLen(GetC(S_1574, "secs", ref _ic1584[1037]))) - 1D));
tb_1583 = CallT(bend_1579, V.Undef, GetC(tq_1582, "cx", ref _ic1584[1038]), GetC(tq_1582, "cy", ref _ic1584[1039]), ((V)(1D)));
SetK(GetC(I_1067, "W", ref _ic1584[1040]), ((V)((Truthy(i_1569) ? "earR" : "earL"))), Call(sph_1115, V.Undef, tb_1583.Get(0), tb_1583.Get(1), ((V)(0D))));
return default;
}, 2, "", true));
KIN_1137 = Fn((V _arrowThis1767, int _argc1759, V X_1765, V Y_1766, V _a1763, V _a1764, V[] _rest1760) => {
IC[] _ic1772 = _ic;
double e_1768 = 0;
V a_1769 = default;
double m_1770 = 0;
V d_1771 = default;
e_1768 = (1D - ToNum((GetC(I_1067, "noStr", ref _ic1772[1042]) is var _t1773 && Truthy(_t1773) ? _t1773 : ((V)(0D)))));
if ((e_1768 < 0.01)) {
return X_1765;
}
a_1769 = CallT(glob_1107, V.Undef, X_1765, Y_1766).Get(0);
m_1770 = 11D;
if ((GeN(a_1769, m_1770) && LeN(a_1769, (100D - m_1770)))) {
return X_1765;
}
d_1771 = (((V)((ToNum(CallT(glob_1107, V.Undef, Add(X_1765, ((V)(1D))), Y_1766).Get(0)) - ToNum(a_1769)))) is var _t1774 && Truthy(_t1774) ? _t1774 : ((V)(1D)));
return Add(X_1765, ((V)(((e_1768 * ((LtN(a_1769, m_1770) ? m_1770 : (100D - m_1770)) - ToNum(a_1769))) / ToNum(d_1771)))));
return default;
}, 2, "", true);
if (Truthy(GetC(D_1070, "wing", ref _ic1155[1043]))) {
InvokeC(GetC(R_1071, "arms", ref _ic1155[1070]), "forEach", ref _mc1388[145], Fn((V _arrowThis1783, int _argc1775, V a_1781, V i_1782, V _a1779, V _a1780, V[] _rest1776) => {
IC[] _ic1809 = _ic;
V WG_1784 = default;
V sd_1785 = default;
V Lf_1786 = default;
double av_1787 = 0;
double o_1788 = 0;
double co_1789 = 0;
double so_1790 = 0;
double om_1791 = 0;
double lm_1792 = 0;
double cw_1793 = 0;
double sw_1794 = 0;
double cl_1795 = 0;
double sl_1796 = 0;
V ro_1797 = default;
V ry0_1798 = default;
V rz0_1799 = default;
double xr_1800 = 0;
V rot_1801 = default;
V W3_1802 = default;
V P3_1803 = default;
Tup Nv_1804 = default;
double nd_1805 = 0;
Tup C_1806 = default;
double dC_1807 = 0;
V bz0_1808 = default;
WG_1784 = GetC(D_1070, "wing", ref _ic1809[1044]);
sd_1785 = GetC(a_1781, "side", ref _ic1809[1045]);
Lf_1786 = (LtN(sd_1785, 0D) ? V.True : V.False);
av_1787 = H419((ToNum((Truthy(Lf_1786) ? GetC(P_1068, "armL", ref _ic1809[1046]) : GetC(P_1068, "armR", ref _ic1809[1047]))) - (ToNum((Truthy(Lf_1786) ? GetC(P_1068, "hLy", ref _ic1809[1048]) : GetC(P_1068, "hRy", ref _ic1809[1049]))) * 2D)), (-40D), 170D);
o_1788 = (ToNum((GetC(WG_1784, "out", ref _ic1809[1050]) is var _t1810 && Truthy(_t1810) ? _t1810 : ((V)(0D)))) * D2R_11);
co_1789 = FdLibm.Cos(o_1788);
so_1790 = FdLibm.Sin(o_1788);
om_1791 = (ToNum(Add((GetC(WG_1784, "rest", ref _ic1809[1051]) is var _t1811 && Truthy(_t1811) ? _t1811 : ((V)(0D))), ((V)(((90D - ToNum((GetC(WG_1784, "rest", ref _ic1809[1052]) is var _t1812 && Truthy(_t1812) ? _t1812 : ((V)(0D))))) * H417((av_1787 / 60D))))))) * D2R_11);
lm_1792 = (((av_1787 > 30D) ? ((av_1787 - 30D) * 0.9) : ((av_1787 < 0D) ? (av_1787 * 0.4) : 0D)) * D2R_11);
cw_1793 = FdLibm.Cos(om_1791);
sw_1794 = FdLibm.Sin(om_1791);
cl_1795 = FdLibm.Cos(lm_1792);
sl_1796 = FdLibm.Sin(lm_1792);
{ V _t1813 = GetC(WG_1784, "root", ref _ic1809[1053]);
{ V _t1814 = ListOf(_t1813);
{ V _t1815 = GetIdx(_t1814, 0D);
ro_1797 = _t1815; }
{ V _t1816 = GetIdx(_t1814, 1D);
ry0_1798 = _t1816; }
{ V _t1817 = GetIdx(_t1814, 2D);
rz0_1799 = _t1817; }
} }
xr_1800 = ((50D + (ToNum(sd_1785) * ToNum(Add(ro_1797, (!GetC(D_1070, "armGap", ref _ic1809[1055]).IsNullish ? GetC(D_1070, "armGap", ref _ic1809[1054]) : ((V)((-1D)))))))) + (ToNum((Truthy(Lf_1786) ? GetC(P_1068, "hLx", ref _ic1809[1056]) : ((V)((-ToNum(GetC(P_1068, "hRx", ref _ic1809[1057]))))))) * 0.3));
rot_1801 = FnTup((V _arrowThis1827, int _argc1818, V x0_1824, V y0_1825, V z0_1826, V _a1823, V[] _rest1819) => {
double x1_1828 = 0;
double z1_1829 = 0;
x1_1828 = ((ToNum(x0_1824) * cw_1793) - ((ToNum(sd_1785) * ToNum(z0_1826)) * sw_1794));
z1_1829 = (((ToNum(sd_1785) * ToNum(x0_1824)) * sw_1794) + (ToNum(z0_1826) * cw_1793));
return new Tup(((V)(((x1_1828 * cl_1795) + ((ToNum(sd_1785) * ToNum(y0_1825)) * sl_1796)))), ((V)(((((-ToNum(sd_1785)) * x1_1828) * sl_1796) + (ToNum(y0_1825) * cl_1795)))), ((V)(z1_1829)));
return default;
}, 3, "", true);
W3_1802 = FnTup((V _arrowThis1839, int _argc1830, V A_1836, V B_1837, V bu_1838, V _a1835, V[] _rest1831) => {
V x_1840 = default;
V y_1841 = default;
V z_1842 = default;
{ Tup _t1843 = CallT(rot_1801, V.Undef, ((V)((ToNum(sd_1785) * ((ToNum(B_1837) * so_1790) + (ToNum(bu_1838) * co_1789))))), ((V)(((ToNum(B_1837) * co_1789) - (ToNum(bu_1838) * so_1790)))), ((V)((-ToNum(A_1836))))).Listed();
x_1840 = _t1843.Get(0);
y_1841 = _t1843.Get(1);
z_1842 = _t1843.Get(2);
}
return new Tup(Add(((V)(xr_1800)), x_1840), Add(ry0_1798, y_1841), Add(rz0_1799, z_1842));
return default;
}, 3, "", true);
P3_1803 = FnTup((V _arrowThis1852, int _argc1844, V A_1850, V B_1851, V _a1848, V _a1849, V[] _rest1845) => {
IC[] _ic1857 = _ic;
V x_1853 = default;
V y_1854 = default;
V z_1855 = default;
{ Tup _t1856 = CallT(W3_1802, V.Undef, A_1850, B_1851, ((V)((ToNum((GetC(WG_1784, "bulge", ref _ic1857[1058]) is var _t1858 && Truthy(_t1858) ? _t1858 : ((V)(0D)))) * Max(0D, ((1D - Pow(((ToNum(A_1850) - 10D) / 12D), 2D)) - Pow(((ToNum(B_1851) - 3D) / 7D), 2D))))))).Listed();
x_1853 = _t1856.Get(0);
y_1854 = _t1856.Get(1);
z_1855 = _t1856.Get(2);
}
return CallT(glob_1107, V.Undef, ((V)(((50D + ((ToNum(x_1853) - 50D) * cya_1087)) + (ToNum(z_1855) * sya_1088)))), y_1854);
return default;
}, 2, "", true);
Nv_1804 = CallT(rot_1801, V.Undef, ((V)((ToNum(sd_1785) * co_1789))), ((V)((-so_1790))), ((V)(0D)));
nd_1805 = (((-ToNum(Nv_1804.Get(0))) * sya_1088) + (ToNum(Nv_1804.Get(2)) * cya_1087));
C_1806 = CallT(W3_1802, V.Undef, ((V)(10D)), ((V)(3D)), ((V)(0D)));
dC_1807 = (((-(ToNum(C_1806.Get(0)) - 50D)) * sya_1088) + (ToNum(C_1806.Get(2)) * cya_1087));
bz0_1808 = (Truthy(GetC(D_1070, "body3", ref _ic1809[1061])) ? GetI(GetC(GetC(D_1070, "body3", ref _ic1809[1059]), "c", ref _ic1809[1060]), 2) : ((V)(0D)));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "arms", ref _ic1809[1062]), i_1782), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "wing", ref _ic1809[1063]), P3_1803));
if (Truthy(GetC(E_1072, "wingF", ref _ic1809[1064]))) {
Call(set_1129, V.Undef, GetK(GetC(E_1072, "wingF", ref _ic1809[1065]), i_1782), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "wingF", ref _ic1809[1066]), P3_1803));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "wingF", ref _ic1809[1067]), i_1782), ((V)("opacity")), ((V)(H423((0.8 * H417(((System.Math.Abs(nd_1805) * 3D) - 0.3)))))));
}
Call(set_1129, V.Undef, GetK(GetC(E_1072, "armT", ref _ic1809[1068]), i_1782), ((V)("opacity")), ((V)(0D)));
SetK(keys_1135, ((V)((Truthy(i_1782) ? "armR" : "armL"))), ((V)((dC_1807 - (ToNum(bz0_1808) * cya_1087)))));
SetK(GetC(I_1067, "W", ref _ic1809[1069]), ((V)((Truthy(Lf_1786) ? "pawL" : "pawR"))), Call(P3_1803, V.Undef, ((V)(19D)), ((V)(4D))));
return default;
}, 2, "", true));
} else {
InvokeC(GetC(R_1071, "arms", ref _ic1155[1144]), "forEach", ref _mc1388[148], Fn((V _arrowThis1867, int _argc1859, V a_1865, V i_1866, V _a1863, V _a1864, V[] _rest1860) => {
MC[] _mc1914 = _mc;
IC[] _ic1908 = _ic;
V Lf_1868 = default;
V av_1869 = default;
double @base_1870 = 0;
double wr_1871 = 0;
double ang_1872 = 0;
double c_1873 = 0;
double s_1874 = 0;
V px_1875 = default;
V py_1876 = default;
double vx_1877 = 0;
double vy_1878 = 0;
V mhx_1879 = default;
V mhy_1880 = default;
V hy_1881 = default;
V hz_1882 = default;
V cx_1883 = default;
V cy_1884 = default;
V z_1885 = default;
double gx_1886 = 0;
double sx_1887 = 0;
V sy0_1888 = default;
double ddx_1889 = 0;
double ddy_1890 = 0;
double len_1891 = 0;
double nsA_1892 = 0;
double r0_1893 = 0;
double c0_1894 = 0;
double s0_1895 = 0;
V ax_1896 = default;
V PX_1897 = default;
Tup Sw_1898 = default;
V Pw_1899 = default;
double mx_1900 = 0;
double my_1901 = 0;
double tx_1902 = 0;
double ty_1903 = 0;
V tl_1904 = default;
double nx_1905 = 0;
double ny_1906 = 0;
double bu_1907 = 0;
Lf_1868 = (LtN(GetC(a_1865, "side", ref _ic1908[1071]), 0D) ? V.True : V.False);
av_1869 = (Truthy(Lf_1868) ? GetC(P_1068, "armL", ref _ic1908[1072]) : GetC(P_1068, "armR", ref _ic1908[1073]));
@base_1870 = (Truthy(Lf_1868) ? 20D : (-20D));
wr_1871 = H417((System.Math.Abs(ToNum(av_1869)) / 45D));
ang_1872 = (ToNum(Add((Truthy(Lf_1868) ? GetC(P_1068, "armL", ref _ic1908[1074]) : ((V)((-ToNum(GetC(P_1068, "armR", ref _ic1908[1075])))))), ((V)(((@base_1870 - ToNum(GetI(GetC(a_1865, "e", ref _ic1908[1076]), 4))) * wr_1871))))) * D2R_11);
c_1873 = FdLibm.Cos(ang_1872);
s_1874 = FdLibm.Sin(ang_1872);
{ V _t1909 = GetC(a_1865, "pivot", ref _ic1908[1077]);
{ V _t1910 = ListOf(_t1909);
{ V _t1911 = GetIdx(_t1910, 0D);
px_1875 = _t1911; }
{ V _t1912 = GetIdx(_t1910, 1D);
py_1876 = _t1912; }
} }
vx_1877 = (ToNum(GetI(GetC(a_1865, "e", ref _ic1908[1078]), 0)) - ToNum(px_1875));
vy_1878 = (ToNum(GetI(GetC(a_1865, "e", ref _ic1908[1079]), 1)) - ToNum(py_1876));
{ Tup _t1913 = (Truthy(GetC(I_1067, "mapHand", ref _ic1908[1080])) ? Tup.Of(InvokeC(I_1067, "mapHand", ref _mc1914[146], (Truthy(Lf_1868) ? GetC(P_1068, "hLx", ref _ic1908[1081]) : ((V)((-ToNum(GetC(P_1068, "hRx", ref _ic1908[1082])))))), (Truthy(Lf_1868) ? GetC(P_1068, "hLy", ref _ic1908[1083]) : GetC(P_1068, "hRy", ref _ic1908[1084])))) : new Tup(((V)((ToNum((Truthy(Lf_1868) ? GetC(P_1068, "hLx", ref _ic1908[1085]) : ((V)((-ToNum(GetC(P_1068, "hRx", ref _ic1908[1086]))))))) * ToNum((GetC(I_1067, "hkx", ref _ic1908[1087]) is var _t1915 && Truthy(_t1915) ? _t1915 : ((V)(1D))))))), (Truthy(Lf_1868) ? GetC(P_1068, "hLy", ref _ic1908[1088]) : GetC(P_1068, "hRy", ref _ic1908[1089])))).Listed();
mhx_1879 = _t1913.Get(0);
mhy_1880 = _t1913.Get(1);
}
hy_1881 = mhy_1880;
hz_1882 = (Truthy(Lf_1868) ? GetC(P_1068, "hLz", ref _ic1908[1090]) : GetC(P_1068, "hRz", ref _ic1908[1091]));
cx_1883 = Add(Add(Add(Add(((V)((ToNum(Add(px_1875, ((V)((vx_1877 * c_1873))))) - (vy_1878 * s_1874)))), (Truthy(Lf_1868) ? mhx_1879 : ((V)((-ToNum(mhx_1879)))))), ((V)((ToNum((GetC(I_1067, "ed", ref _ic1908[1092]) is var _t1916 && Truthy(_t1916) ? _t1916 : ((V)(0D)))) * 0.35)))), ((V)((Truthy(GetC(I_1067, "mapHand", ref _ic1908[1094])) ? ((ToNum(GetC(a_1865, "side", ref _ic1908[1093])) * 7D) * wr_1871) : 0D)))), ((V)(((ToNum(GetC(a_1865, "side", ref _ic1908[1095])) * ToNum((!GetC(D_1070, "armGap", ref _ic1908[1097]).IsNullish ? GetC(D_1070, "armGap", ref _ic1908[1096]) : ((V)((-1D)))))) * (1D - H417((Max(0D, ToNum(mhx_1879)) / 8D)))))));
cy_1884 = Add(Add(Add(py_1876, ((V)((vx_1877 * s_1874)))), ((V)((vy_1878 * c_1873)))), hy_1881);
z_1885 = Add(Add((!GetC(D_1070, "armZ", ref _ic1908[1099]).IsNullish ? GetC(D_1070, "armZ", ref _ic1908[1098]) : ((V)(9D))), hz_1882), ((V)((Max(0D, (-ToNum(hy_1881))) * 0.25))));
gx_1886 = ((ToNum(GetC(a_1865, "side", ref _ic1908[1100])) * ToNum((!GetC(D_1070, "armGap", ref _ic1908[1102]).IsNullish ? GetC(D_1070, "armGap", ref _ic1908[1101]) : ((V)((-1D)))))) * (1D - H417((Max(0D, ToNum(mhx_1879)) / 8D))));
sx_1887 = (ToNum(px_1875) - (ToNum(GetC(a_1865, "side", ref _ic1908[1103])) * 1.2));
sy0_1888 = Add(py_1876, ((V)(1.5)));
ddx_1889 = ((ToNum(cx_1883) - gx_1886) - sx_1887);
ddy_1890 = (ToNum(cy_1884) - ToNum(sy0_1888));
len_1891 = Hypot(ddx_1889, ddy_1890);
nsA_1892 = ((ARMX_20 > 0D) ? 0D : Max(ToNum((GetC(I_1067, "airNS", ref _ic1908[1104]) is var _t1917 && Truthy(_t1917) ? _t1917 : ((V)(0D)))), ToNum((GetC(I_1067, "noStr", ref _ic1908[1105]) is var _t1918 && Truthy(_t1918) ? _t1918 : ((V)(0D))))));
if (((nsA_1892 > 0.001) && (len_1891 > 8D))) {
double f_1919 = 0;
f_1919 = ((len_1891 + ((8D - len_1891) * nsA_1892)) / len_1891);
ddx_1889 = (ddx_1889 * f_1919);
ddy_1890 = (ddy_1890 * f_1919);
len_1891 = (len_1891 * f_1919);
cx_1883 = ((V)(((sx_1887 + ddx_1889) + gx_1886)));
cy_1884 = Add(sy0_1888, ((V)(ddy_1890)));
}
r0_1893 = ((ToNum(GetI(GetC(a_1865, "e", ref _ic1908[1106]), 4)) * D2R_11) + ang_1872);
if ((len_1891 > 9D)) {
double want_1920 = 0;
double df_1921 = 0;
want_1920 = (FdLibm.Atan2(ddy_1890, ddx_1889) - (System.Math.PI / 2D));
df_1921 = (want_1920 - r0_1893);
df_1921 = ((((df_1921 % TAU_12) + (TAU_12 * 1.5)) % TAU_12) - System.Math.PI);
r0_1893 = (r0_1893 + (df_1921 * H417(((len_1891 - 9D) / 8D))));
}
c0_1894 = FdLibm.Cos(r0_1893);
s0_1895 = FdLibm.Sin(r0_1893);
ax_1896 = InvokeC(Arr(Arr(((V)((ToNum(GetI(GetC(a_1865, "e", ref _ic1908[1107]), 2)) * c0_1894))), ((V)((ToNum(GetI(GetC(a_1865, "e", ref _ic1908[1108]), 2)) * s0_1895))), ((V)(0D))), Arr(((V)(((-ToNum(GetI(GetC(a_1865, "e", ref _ic1908[1109]), 3))) * s0_1895))), ((V)((ToNum(GetI(GetC(a_1865, "e", ref _ic1908[1110]), 3)) * c0_1894))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), (GetC(D_1070, "armD", ref _ic1908[1111]) is var _t1936 && Truthy(_t1936) ? _t1936 : ((V)(6.5))))), "map", ref _mc1914[147], FnTup((V _arrowThis1935, int _argc1922, V _a1924, V _a1925, V _a1926, V _a1927, V[] _rest1923) => {
V x_1930 = default;
V y_1932 = default;
V zz_1934 = default;
{ V _t1928 = ListOf(_a1924);
{ V _t1929 = GetIdx(_t1928, 0D);
x_1930 = _t1929; }
{ V _t1931 = GetIdx(_t1928, 1D);
y_1932 = _t1931; }
{ V _t1933 = GetIdx(_t1928, 2D);
zz_1934 = _t1933; }
}
return new Tup(((V)(((ToNum(x_1930) * cya_1087) + (ToNum(zz_1934) * sya_1088)))), y_1932);
}, 1, "", true));
PX_1897 = Call(KIN_1137, V.Undef, ((V)(((50D + ((ToNum(cx_1883) - 50D) * cya_1087)) + ((ToNum(z_1885) - (ToNum((!GetC(D_1070, "armZ", ref _ic1908[1113]).IsNullish ? GetC(D_1070, "armZ", ref _ic1908[1112]) : ((V)(9D)))) * (1D - ToNum(LSK_1136)))) * sya_1088)))), cy_1884);
Call(set_1129, V.Undef, GetK(GetC(E_1072, "arms", ref _ic1908[1114]), i_1866), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, PX_1897, cy_1884, ax_1896), glob_1107));
SetK(keys_1135, ((V)((Truthy(i_1866) ? "armR" : "armL"))), ((V)((((-(ToNum(cx_1883) - 50D)) * sya_1088) + (ToNum(z_1885) * cya_1087)))));
if (!GetC(D_1070, "armCut", ref _ic1908[1115]).IsNullish) {
double rf_1937 = 0;
V ab_1938 = default;
V bk_1939 = default;
rf_1937 = (((-(ToNum(GetI(GetC(a_1865, "e", ref _ic1908[1116]), 0)) - 50D)) * sya_1088) + (ToNum((!GetC(D_1070, "armZ", ref _ic1908[1118]).IsNullish ? GetC(D_1070, "armZ", ref _ic1908[1117]) : ((V)(9D)))) * cya_1087));
ab_1938 = (GetC(I_1067, "aBk", ref _ic1908[1119]) is var _t1940 && Truthy(_t1940) ? _t1940 : SetC(I_1067, "aBk", Arr(((V)(0D)), ((V)(0D))), ref _ic1908[1120]));
bk_1939 = ((GetC(D_1070, "armCutBack", ref _ic1908[1121]).IsNullish || Lt(((V)(cya_1087)), GetC(D_1070, "armCutBack", ref _ic1908[1122]))) ? V.True : V.False);
if (Truthy(GetK(ab_1938, i_1866))) {
if ((Gt(((V)(rf_1937)), Add(GetC(D_1070, "armCut", ref _ic1908[1123]), ((V)(0.6)))) || !(Truthy(bk_1939)))) {
SetK(ab_1938, i_1866, ((V)(0D)));
}
} else {
if (Truthy((bk_1939 is var _t1941 && !Truthy(_t1941) ? _t1941 : ((rf_1937 < (ToNum(GetC(D_1070, "armCut", ref _ic1908[1124])) - 0.6)) ? V.True : V.False)))) {
SetK(ab_1938, i_1866, ((V)(1D)));
}
}
if (Truthy(GetK(ab_1938, i_1866))) {
SetK(keys_1135, ((V)((Truthy(i_1866) ? "armR" : "armL"))), ((V)(Min(ToNum(GetK(keys_1135, ((V)((Truthy(i_1866) ? "armR" : "armL"))))), ToNum((!GetC(D_1070, "armCutZ", ref _ic1908[1126]).IsNullish ? GetC(D_1070, "armCutZ", ref _ic1908[1125]) : ((V)(0.3))))))));
}
}
if (Truthy(GetC(D_1070, "armOcc", ref _ic1908[1127]))) {
V bd_1942 = default;
V brx_1943 = default;
V bry_1944 = default;
double brz_1945 = 0;
V hd_1946 = default;
double vb_1947 = 0;
double px0_1948 = 0;
double zsB_1949 = 0;
double zsH_1950 = 0;
V ze_1951 = default;
double uu_1952 = 0;
double dd_1953 = 0;
double sf_1954 = 0;
V AV_1955 = default;
V AK_1956 = default;
bd_1942 = GetC(D_1070, "body", ref _ic1908[1128]);
brx_1943 = GetI(bd_1942, 2);
bry_1944 = GetI(bd_1942, 3);
brz_1945 = (ToNum(brx_1943) * ToNum((GetC(D_1070, "bodyRz", ref _ic1908[1129]) is var _t1957 && Truthy(_t1957) ? _t1957 : ((V)(0.85)))));
hd_1946 = GetC(D_1070, "head", ref _ic1908[1130]);
vb_1947 = (ToNum(cy_1884) - ToNum(GetI(bd_1942, 1)));
px0_1948 = (ToNum(cx_1883) - 50D);
zsB_1949 = (brz_1945 * System.Math.Sqrt(Max(0D, ((1D - ((px0_1948 / ToNum(brx_1943)) * (px0_1948 / ToNum(brx_1943)))) - ((vb_1947 / ToNum(bry_1944)) * (vb_1947 / ToNum(bry_1944)))))));
zsH_1950 = (Truthy(hd_1946) ? (ToNum(GetI(hd_1946, 2)) * System.Math.Sqrt(Max(0D, ((1D - ((px0_1948 / ToNum(GetI(hd_1946, 2))) * (px0_1948 / ToNum(GetI(hd_1946, 2))))) - (((ToNum(cy_1884) - ToNum(GetI(hd_1946, 1))) / ToNum((GetI(hd_1946, 3) is var _t1958 && Truthy(_t1958) ? _t1958 : GetI(hd_1946, 2)))) * ((ToNum(cy_1884) - ToNum(GetI(hd_1946, 1))) / ToNum((GetI(hd_1946, 3) is var _t1959 && Truthy(_t1959) ? _t1959 : GetI(hd_1946, 2))))))))) : 0D);
ze_1951 = (GeN(z_1885, 0D) ? ((V)(Max(ToNum(z_1885), (zsB_1949 + 2D), (zsH_1950 + 2D)))) : z_1885);
uu_1952 = ((px0_1948 * cya_1087) + (ToNum(ze_1951) * sya_1088));
dd_1953 = (((-px0_1948) * sya_1088) + (ToNum(ze_1951) * cya_1087));
sf_1954 = (brz_1945 * System.Math.Sqrt(Max(0D, ((1D - ((uu_1952 / ToNum(brx_1943)) * (uu_1952 / ToNum(brx_1943)))) - ((vb_1947 / ToNum(bry_1944)) * (vb_1947 / ToNum(bry_1944)))))));
if (Truthy(hd_1946)) {
V hr_1960 = default;
V hry_1961 = default;
double vh_1962 = 0;
hr_1960 = GetI(hd_1946, 2);
hry_1961 = (GetI(hd_1946, 3) is var _t1963 && Truthy(_t1963) ? _t1963 : hr_1960);
vh_1962 = (ToNum(cy_1884) - ToNum(GetI(hd_1946, 1)));
sf_1954 = Max(sf_1954, (ToNum(hr_1960) * System.Math.Sqrt(Max(0D, ((1D - ((uu_1952 / ToNum(hr_1960)) * (uu_1952 / ToNum(hr_1960)))) - ((vh_1962 / ToNum(hry_1961)) * (vh_1962 / ToNum(hry_1961))))))));
}
AV_1955 = (GetC(I_1067, "armVis", ref _ic1908[1131]) is var _t1964 && Truthy(_t1964) ? _t1964 : SetC(I_1067, "armVis", Arr(((V)(1D)), ((V)(1D))), ref _ic1908[1132]));
AK_1956 = (GetC(I_1067, "armKO", ref _ic1908[1133]) is var _t1965 && Truthy(_t1965) ? _t1965 : SetC(I_1067, "armKO", Arr(((V)(0D)), ((V)(0D))), ref _ic1908[1134]));
SetK(AV_1955, i_1866, ((V)(H417((((dd_1953 - sf_1954) + 1.5) / 3D)))));
SetK(AK_1956, i_1866, GetK(keys_1135, ((V)((Truthy(i_1866) ? "armR" : "armL")))));
if (LtN(GetK(AV_1955, i_1866), 0.999)) {
SetK(keys_1135, ((V)((Truthy(i_1866) ? "armR" : "armL"))), ((V)(((-0.6) - (ToNum(i_1866) * 0.01)))));
}
}
Sw_1898 = CallT(glob_1107, V.Undef, ((V)(((50D + (((sx_1887 + (ToNum(GetC(a_1865, "side", ref _ic1908[1135])) * ToNum((!GetC(D_1070, "tubeOut", ref _ic1908[1137]).IsNullish ? GetC(D_1070, "tubeOut", ref _ic1908[1136]) : ((V)(3D)))))) - 50D) * cya_1087)) + (4D * sya_1088)))), sy0_1888);
Pw_1899 = Call(glob_1107, V.Undef, PX_1897, cy_1884);
mx_1900 = (ToNum(Add(Sw_1898.Get(0), GetI(Pw_1899, 0))) / 2D);
my_1901 = (ToNum(Add(Sw_1898.Get(1), GetI(Pw_1899, 1))) / 2D);
tx_1902 = (ToNum(GetI(Pw_1899, 0)) - ToNum(Sw_1898.Get(0)));
ty_1903 = (ToNum(GetI(Pw_1899, 1)) - ToNum(Sw_1898.Get(1)));
tl_1904 = (((V)(Hypot(tx_1902, ty_1903))) is var _t1966 && Truthy(_t1966) ? _t1966 : ((V)(1D)));
nx_1905 = ((-ty_1903) / ToNum(tl_1904));
ny_1906 = (tx_1902 / ToNum(tl_1904));
if (((nx_1905 * ToNum(GetC(a_1865, "side", ref _ic1908[1138]))) < 0D)) {
nx_1905 = (-nx_1905);
ny_1906 = (-ny_1906);
}
bu_1907 = (Max(0D, (ToNum(tl_1904) - 10D)) * 0.18);
Call(set_1129, V.Undef, GetK(GetC(E_1072, "armT", ref _ic1908[1139]), i_1866), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H423(ToNum(Sw_1898.Get(0)))).S(" ").N(H423(ToNum(Sw_1898.Get(1)))).S(" Q").N(H423((mx_1900 + (nx_1905 * bu_1907)))).S(" ").N(H423((my_1901 + (ny_1906 * bu_1907)))).S(" ").N(H423(ToNum(GetI(Pw_1899, 0)))).S(" ").N(H423(ToNum(GetI(Pw_1899, 1)))).End())));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "armT", ref _ic1908[1140]), i_1866), ((V)("stroke-width")), ((V)(H423((9.5 * System.Math.Sqrt(((1D + (sq_1101 * 0.4)) * sy_1102)))))));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "armT", ref _ic1908[1141]), i_1866), ((V)("opacity")), ((V)(H423((H417(((len_1891 - 8D) / 2.5)) * (1D - H419(ToNum((GetC(P_1068, "noArm", ref _ic1908[1142]) is var _t1967 && Truthy(_t1967) ? _t1967 : ((V)(0D)))), 0D, 1D)))))));
SetK(GetC(I_1067, "W", ref _ic1908[1143]), ((V)((Truthy(Lf_1868) ? "pawL" : "pawR"))), Pw_1899);
return default;
}, 2, "", true));
}
{
V b_1968 = default;
double wa_1969 = 0;
double cu_1970 = 0;
double dnk_1971 = 0;
V T3_1972 = default;
V sp3_1973 = default;
double tw_1974 = 0;
b_1968 = GetI(GetC(R_1071, "tail", ref _ic1155[1145]), 0);
wa_1969 = (ToNum(GetC(P_1068, "wag", ref _ic1155[1146])) * D2R_11);
cu_1970 = ((ToNum(GetC(P_1068, "curl", ref _ic1155[1147])) * 40D) * D2R_11);
dnk_1971 = ((SEqS(GetC(I_1067, "key", ref _ic1155[1149]), "mittens") || SEqS(GetC(I_1067, "key", ref _ic1155[1150]), "duchess")) ? (H419((ToNum((GetC(P_1068, "wd", ref _ic1155[1148]) is var _t1975 && Truthy(_t1975) ? _t1975 : ((V)(0D)))) * 1.6), 0D, 1D) * 1.4) : 0D);
T3_1972 = (!(!(Truthy(GetC(D_1070, "tail3", ref _ic1155[1151])))) ? V.True : V.False);
sp3_1973 = InvokeC(GetC(R_1071, "tail", ref _ic1155[1153]), "map", ref _mc1388[149], FnTup((V _arrowThis1991, int _argc1976, V _a1978, V _a1979, V _a1980, V _a1981, V[] _rest1977) => {
IC[] _ic2005 = _ic;
double th_1992 = 0;
double c_1993 = 0;
double sn_1994 = 0;
double vx_1995 = 0;
double vy_1996 = 0;
double X_1997 = 0;
V Y_1998 = default;
V Z_1999 = default;
V x_1984 = default;
V y_1986 = default;
V s_1988 = default;
V z_1990 = default;
{ V _t1982 = ListOf(_a1978);
{ V _t1983 = GetIdx(_t1982, 0D);
x_1984 = _t1983; }
{ V _t1985 = GetIdx(_t1982, 1D);
y_1986 = _t1985; }
{ V _t1987 = GetIdx(_t1982, 2D);
s_1988 = _t1987; }
{ V _t1989 = GetIdx(_t1982, 3D);
z_1990 = _t1989; }
}
th_1992 = ((((Truthy(T3_1972) ? (wa_1969 * 0.3) : wa_1969) * Pow(ToNum(s_1988), 1.2)) - (cu_1970 * Pow(ToNum(s_1988), 1.6))) + (dnk_1971 * Pow(ToNum(s_1988), 1.1)));
c_1993 = FdLibm.Cos(th_1992);
sn_1994 = FdLibm.Sin(th_1992);
vx_1995 = (ToNum(x_1984) - ToNum(GetI(b_1968, 0)));
vy_1996 = (ToNum(y_1986) - ToNum(GetI(b_1968, 1)));
X_1997 = (ToNum(Add(GetI(b_1968, 0), ((V)((vx_1995 * c_1993))))) - (vy_1996 * sn_1994));
Y_1998 = Add(Add(GetI(b_1968, 1), ((V)((vx_1995 * sn_1994)))), ((V)((vy_1996 * c_1993))));
Z_1999 = z_1990;
if (Truthy(T3_1972)) {
double ty_2000 = 0;
double cw_2001 = 0;
double sw_2002 = 0;
double ux_2003 = 0;
double uz_2004 = 0;
ty_2000 = ((wa_1969 * ToNum((GetC(D_1070, "tailWag", ref _ic2005[1152]) is var _t2006 && Truthy(_t2006) ? _t2006 : ((V)(1.3))))) * Pow(ToNum(s_1988), 1.1));
cw_2001 = FdLibm.Cos(ty_2000);
sw_2002 = FdLibm.Sin(ty_2000);
ux_2003 = (X_1997 - ToNum(GetI(b_1968, 0)));
uz_2004 = (ToNum(Z_1999) - ToNum(GetI(b_1968, 3)));
X_1997 = (ToNum(Add(GetI(b_1968, 0), ((V)((ux_2003 * cw_2001))))) - (uz_2004 * sw_2002));
Z_1999 = Add(Add(GetI(b_1968, 3), ((V)((ux_2003 * sw_2002)))), ((V)((uz_2004 * cw_2001))));
}
return CallT(byw_1127, V.Undef, ((V)(X_1997)), Y_1998, Z_1999);
return default;
}, 1, "", true));
tw_1974 = (ToNum((GetC(D_1070, "tailK", ref _ic1155[1154]) is var _t2007 && Truthy(_t2007) ? _t2007 : ((V)(7D)))) * System.Math.Sqrt(((1D + (sq_1101 * 0.5)) * sy_1102)));
Call(set_1129, V.Undef, GetC(E_1072, "tail", ref _ic1155[1155]), ((V)("d")), Call(smoothD_33, V.Undef, sp3_1973));
Call(set_1129, V.Undef, GetC(E_1072, "tailH", ref _ic1155[1156]), ((V)("d")), Call(smoothD_33, V.Undef, InvokeC(InvokeC(sp3_1973, "slice", ref _mc1388[150], ((V)(0D)), ((V)((-1D)))), "map", ref _mc1388[151], FnTup((V _arrowThis2015, int _argc2008, V p_2014, V _a2011, V _a2012, V _a2013, V[] _rest2009) => {
return new Tup(((V)((ToNum(GetI(p_2014, 0)) - (tw_1974 * 0.16)))), ((V)((ToNum(GetI(p_2014, 1)) - (tw_1974 * 0.18)))));
}, 1, "", true))));
Call(set_1129, V.Undef, GetC(E_1072, "tailH", ref _ic1155[1157]), ((V)("stroke-width")), ((V)(H423((((tw_1974 * ToNum((GetC(D_1070, "tailW", ref _ic1155[1158]) is var _t2016 && Truthy(_t2016) ? _t2016 : ((V)(7D))))) / 7D) * ToNum((GetC(D_1070, "tailHLW", ref _ic1155[1159]) is var _t2017 && Truthy(_t2017) ? _t2017 : ((V)(0.3)))))))));
if (Truthy(GetC(E_1072, "tailF", ref _ic1155[1160]))) {
V wb_2018 = default;
V wt_2019 = default;
V n_2020 = default;
V hwAt_2021 = default;
V NR_2022 = default;
double dn_2023 = 0;
V L_2024 = default;
V Rr_2025 = default;
V tp_2026 = default;
V tq_2027 = default;
double ux_2028 = 0;
double uy_2029 = 0;
V ul_2030 = default;
V hT_2031 = default;
V cap_2032 = default;
V s0_2033 = default;
V s1_2034 = default;
double vx0_2035 = 0;
double vy0_2036 = 0;
V vl0_2037 = default;
V h0_2038 = default;
double nx0_2039 = 0;
double ny0_2040 = 0;
V @base_2041 = default;
V fd_2042 = default;
V mid_2043 = default;
V Rx_2044 = default;
{ V _t2045 = GetC(D_1070, "tailTaper", ref _ic1155[1161]);
{ V _t2046 = ListOf(_t2045);
{ V _t2047 = GetIdx(_t2046, 0D);
wb_2018 = _t2047; }
{ V _t2048 = GetIdx(_t2046, 1D);
wt_2019 = _t2048; }
} }
n_2020 = GetLen(sp3_1973);
hwAt_2021 = Fn((V _arrowThis2056, int _argc2049, V i_2055, V _a2052, V _a2053, V _a2054, V[] _rest2050) => {
return ((V)(((tw_1974 * ToNum(Add(wb_2018, ((V)(((ToNum(wt_2019) - ToNum(wb_2018)) * Pow((ToNum(i_2055) / (ToNum(n_2020) - 1D)), 0.85))))))) * (1D + (0.14 * (1D - H417(((ToNum(i_2055) / (ToNum(n_2020) - 1D)) / 0.3))))))));
}, 1, "", true);
NR_2022 = InvokeC(sp3_1973, "map", ref _mc1388[152], FnTup((V _arrowThis2065, int _argc2057, V p_2063, V i_2064, V _a2061, V _a2062, V[] _rest2058) => {
V a_2066 = default;
V b_2067 = default;
double dx_2068 = 0;
double dy_2069 = 0;
V l_2070 = default;
a_2066 = GetIdx(sp3_1973, Max(0D, (ToNum(i_2064) - 1D)));
b_2067 = GetIdx(sp3_1973, Min((ToNum(n_2020) - 1D), ToNum(Add(i_2064, ((V)(1D))))));
dx_2068 = (ToNum(GetI(b_2067, 0)) - ToNum(GetI(a_2066, 0)));
dy_2069 = (ToNum(GetI(b_2067, 1)) - ToNum(GetI(a_2066, 1)));
l_2070 = (((V)(Hypot(dx_2068, dy_2069))) is var _t2071 && Truthy(_t2071) ? _t2071 : ((V)(1D)));
return new Tup(((V)(((-dy_2069) / ToNum(l_2070)))), ((V)((dx_2068 / ToNum(l_2070)))));
return default;
}, 2, "", true));
dn_2023 = (GeN(InvokeC(NR_2022, "reduce", ref _mc1388[153], Fn((V _arrowThis2080, int _argc2072, V q_2078, V v_2079, V _a2076, V _a2077, V[] _rest2073) => {
return Add(q_2078, GetI(v_2079, 1));
}, 2, "", true), ((V)(0D))), 0D) ? 1D : (-1D));
L_2024 = InvokeC(sp3_1973, "map", ref _mc1388[154], FnTup((V _arrowThis2089, int _argc2081, V p_2087, V i_2088, V _a2085, V _a2086, V[] _rest2082) => {
return new Tup(((V)((ToNum(GetI(p_2087, 0)) - ((ToNum(GetI(GetK(NR_2022, i_2088), 0)) * ToNum(Call(hwAt_2021, V.Undef, i_2088))) * dn_2023)))), ((V)((ToNum(GetI(p_2087, 1)) - ((ToNum(GetI(GetK(NR_2022, i_2088), 1)) * ToNum(Call(hwAt_2021, V.Undef, i_2088))) * dn_2023)))));
}, 2, "", true));
Rr_2025 = InvokeC(sp3_1973, "map", ref _mc1388[155], FnTup((V _arrowThis2098, int _argc2090, V p_2096, V i_2097, V _a2094, V _a2095, V[] _rest2091) => {
return new Tup(Add(GetI(p_2096, 0), ((V)(((ToNum(GetI(GetK(NR_2022, i_2097), 0)) * ToNum(Call(hwAt_2021, V.Undef, i_2097))) * dn_2023)))), Add(GetI(p_2096, 1), ((V)(((ToNum(GetI(GetK(NR_2022, i_2097), 1)) * ToNum(Call(hwAt_2021, V.Undef, i_2097))) * dn_2023)))));
}, 2, "", true));
tp_2026 = GetIdx(sp3_1973, (ToNum(n_2020) - 1D));
tq_2027 = GetIdx(sp3_1973, (ToNum(n_2020) - 2D));
ux_2028 = (ToNum(GetI(tp_2026, 0)) - ToNum(GetI(tq_2027, 0)));
uy_2029 = (ToNum(GetI(tp_2026, 1)) - ToNum(GetI(tq_2027, 1)));
ul_2030 = (((V)(Hypot(ux_2028, uy_2029))) is var _t2099 && Truthy(_t2099) ? _t2099 : ((V)(1D)));
hT_2031 = Call(hwAt_2021, V.Undef, ((V)((ToNum(n_2020) - 1D))));
cap_2032 = InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "map", ref _mc1388[156], FnTup((V _arrowThis2107, int _argc2100, V f_2106, V _a2103, V _a2104, V _a2105, V[] _rest2101) => {
double t_2108 = 0;
double nx_2109 = 0;
double ny_2110 = 0;
t_2108 = (ToNum(f_2106) * System.Math.PI);
nx_2109 = (ToNum(GetI(GetIdx(NR_2022, (ToNum(n_2020) - 1D)), 0)) * dn_2023);
ny_2110 = (ToNum(GetI(GetIdx(NR_2022, (ToNum(n_2020) - 1D)), 1)) * dn_2023);
return new Tup(Add(GetI(tp_2026, 0), ((V)(((((ux_2028 / ToNum(ul_2030)) * FdLibm.Sin(t_2108)) - (nx_2109 * FdLibm.Cos(t_2108))) * ToNum(hT_2031))))), Add(GetI(tp_2026, 1), ((V)(((((uy_2029 / ToNum(ul_2030)) * FdLibm.Sin(t_2108)) - (ny_2110 * FdLibm.Cos(t_2108))) * ToNum(hT_2031))))));
return default;
}, 1, "", true));
s0_2033 = GetI(sp3_1973, 0);
s1_2034 = GetI(sp3_1973, 2);
vx0_2035 = (ToNum(GetI(s1_2034, 0)) - ToNum(GetI(s0_2033, 0)));
vy0_2036 = (ToNum(GetI(s1_2034, 1)) - ToNum(GetI(s0_2033, 1)));
vl0_2037 = (((V)(Hypot(vx0_2035, vy0_2036))) is var _t2111 && Truthy(_t2111) ? _t2111 : ((V)(1D)));
h0_2038 = Call(hwAt_2021, V.Undef, ((V)(0D)));
nx0_2039 = (ToNum(GetI(GetI(NR_2022, 0), 0)) * dn_2023);
ny0_2040 = (ToNum(GetI(GetI(NR_2022, 0), 1)) * dn_2023);
@base_2041 = InvokeC(Arr(((V)(0.2)), ((V)(0.4)), ((V)(0.6)), ((V)(0.8))), "map", ref _mc1388[157], FnTup((V _arrowThis2119, int _argc2112, V f_2118, V _a2115, V _a2116, V _a2117, V[] _rest2113) => {
double t_2120 = 0;
t_2120 = (ToNum(f_2118) * System.Math.PI);
return new Tup(Add(GetI(s0_2033, 0), ((V)((((nx0_2039 * FdLibm.Cos(t_2120)) - (((vx0_2035 / ToNum(vl0_2037)) * FdLibm.Sin(t_2120)) * 0.55)) * ToNum(h0_2038))))), Add(GetI(s0_2033, 1), ((V)((((ny0_2040 * FdLibm.Cos(t_2120)) - (((vy0_2036 / ToNum(vl0_2037)) * FdLibm.Sin(t_2120)) * 0.55)) * ToNum(h0_2038))))));
return default;
}, 1, "", true));
fd_2042 = Call(closedD_36, V.Undef, InvokeC(L_2024, "concat", ref _mc1388[160], cap_2032, InvokeC(InvokeC(Rr_2025, "slice", ref _mc1388[158]), "reverse", ref _mc1388[159]), @base_2041));
Call(set_1129, V.Undef, GetC(E_1072, "tailF", ref _ic1155[1162]), ((V)("d")), fd_2042);
Call(set_1129, V.Undef, GetC(E_1072, "tailSC", ref _ic1155[1163]), ((V)("d")), fd_2042);
mid_2043 = InvokeC(sp3_1973, "map", ref _mc1388[161], FnTup((V _arrowThis2129, int _argc2121, V p_2127, V i_2128, V _a2125, V _a2126, V[] _rest2122) => {
return new Tup(Add(GetI(p_2127, 0), ((V)((((ToNum(GetI(GetK(NR_2022, i_2128), 0)) * ToNum(Call(hwAt_2021, V.Undef, i_2128))) * dn_2023) * 0.25)))), Add(GetI(p_2127, 1), ((V)((((ToNum(GetI(GetK(NR_2022, i_2128), 1)) * ToNum(Call(hwAt_2021, V.Undef, i_2128))) * dn_2023) * 0.25)))));
}, 2, "", true));
Rx_2044 = InvokeC(sp3_1973, "map", ref _mc1388[162], FnTup((V _arrowThis2138, int _argc2130, V p_2136, V i_2137, V _a2134, V _a2135, V[] _rest2131) => {
return new Tup(Add(GetI(p_2136, 0), ((V)((((ToNum(GetI(GetK(NR_2022, i_2137), 0)) * ToNum(Call(hwAt_2021, V.Undef, i_2137))) * dn_2023) * 1.5)))), Add(GetI(p_2136, 1), ((V)((((ToNum(GetI(GetK(NR_2022, i_2137), 1)) * ToNum(Call(hwAt_2021, V.Undef, i_2137))) * dn_2023) * 1.5)))));
}, 2, "", true));
Call(set_1129, V.Undef, GetC(E_1072, "tailS", ref _ic1155[1164]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC(InvokeC(mid_2043, "slice", ref _mc1388[165], ((V)(1D)), ((V)((ToNum(n_2020) - 1D)))), "concat", ref _mc1388[166], InvokeC(InvokeC(Rx_2044, "slice", ref _mc1388[163], ((V)(1D)), ((V)((ToNum(n_2020) - 1D)))), "reverse", ref _mc1388[164]))));
InvokeC(InvokeC(Arr(GetC(E_1072, "tail", ref _ic1155[1168]), GetC(E_1072, "tailH", ref _ic1155[1169])), "concat", ref _mc1388[167], GetC(E_1072, "tailT", ref _ic1155[1167])), "forEach", ref _mc1388[168], Fn((V _arrowThis2146, int _argc2139, V e_2145, V _a2142, V _a2143, V _a2144, V[] _rest2140) => {
IC[] _ic2147 = _ic;
return SetC(GetC(e_2145, "style", ref _ic2147[1165]), "display", ((V)("none")), ref _ic2147[1166]);
}, 1, "", true));
}
if (Truthy(GetC(E_1072, "tailT", ref _ic1155[1170]))) {
V r0_2148 = default;
V r1_2149 = default;
double dx_2150 = 0;
double dy_2151 = 0;
V dl_2152 = default;
if (!(Truthy(T3_1972))) {
InvokeC(Arr(Arr(((V)(1.55)), ((V)(6D))), Arr(((V)(1.25)), ((V)(10D)))), "forEach", ref _mc1388[170], Fn((V _arrowThis2165, int _argc2153, V _a2155, V i_2159, V _a2157, V _a2158, V[] _rest2154) => {
MC[] _mc2167 = _mc;
IC[] _ic2166 = _ic;
V k_2162 = default;
V n_2164 = default;
{ V _t2160 = ListOf(_a2155);
{ V _t2161 = GetIdx(_t2160, 0D);
k_2162 = _t2161; }
{ V _t2163 = GetIdx(_t2160, 1D);
n_2164 = _t2163; }
}
Call(set_1129, V.Undef, GetK(GetC(E_1072, "tailT", ref _ic2166[1171]), i_2159), ((V)("d")), Call(smoothD_33, V.Undef, InvokeC(sp3_1973, "slice", ref _mc2167[169], ((V)(0D)), n_2164)));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "tailT", ref _ic2166[1172]), i_2159), ((V)("stroke-width")), ((V)(H423((tw_1974 * ToNum(k_2162))))));
return default;
}, 2, "", true));
} else {
InvokeC(GetC(E_1072, "tailT", ref _ic1155[1173]), "forEach", ref _mc1388[171], Fn((V _arrowThis2175, int _argc2168, V e_2174, V _a2171, V _a2172, V _a2173, V[] _rest2169) => {
return Call(set_1129, V.Undef, e_2174, ((V)("opacity")), ((V)(0D)));
}, 1, "", true));
}
r0_2148 = GetI(sp3_1973, 0);
r1_2149 = GetI(sp3_1973, 2);
dx_2150 = (ToNum(GetI(r1_2149, 0)) - ToNum(GetI(r0_2148, 0)));
dy_2151 = (ToNum(GetI(r1_2149, 1)) - ToNum(GetI(r0_2148, 1)));
dl_2152 = (((V)(Hypot(dx_2150, dy_2151))) is var _t2176 && Truthy(_t2176) ? _t2176 : ((V)(1D)));
Call(set_1129, V.Undef, GetC(E_1072, "tailB", ref _ic1155[1174]), ((V)("cx")), ((V)(H423(ToNum(Add(GetI(r0_2148, 0), ((V)((((dx_2150 / ToNum(dl_2152)) * tw_1974) * 0.3)))))))));
Call(set_1129, V.Undef, GetC(E_1072, "tailB", ref _ic1155[1175]), ((V)("cy")), ((V)(H423(ToNum(Add(GetI(r0_2148, 1), ((V)((((dy_2151 / ToNum(dl_2152)) * tw_1974) * 0.3)))))))));
Call(set_1129, V.Undef, GetC(E_1072, "tailB", ref _ic1155[1176]), ((V)("rx")), ((V)(H423((tw_1974 * 1.12)))));
Call(set_1129, V.Undef, GetC(E_1072, "tailB", ref _ic1155[1177]), ((V)("ry")), ((V)(H423((tw_1974 * 0.95)))));
Call(set_1129, V.Undef, GetC(E_1072, "tailB", ref _ic1155[1178]), ((V)("opacity")), ((V)((Truthy(T3_1972) ? 0D : H423(H417((((-0.15) - cyb_1090) / 0.5)))))));
}
if (Truthy(GetC(D_1070, "tail", ref _ic1155[1179]))) {
SetC(keys_1135, "tail", (Truthy(T3_1972) ? Call(bywZ_1128, V.Undef, ((V)(64D)), ((V)((-22D)))) : Call(bywZ_1128, V.Undef, ((V)(66D)), ((V)((-12D))))), ref _ic1155[1180]);
}
SetC(keys_1135, "collar", ((V)(1.5)), ref _ic1155[1181]);
if (Truthy(GetC(D_1070, "mane", ref _ic1155[1182]))) {
SetC(keys_1135, "mane", ((V)((-30D))), ref _ic1155[1183]);
SetC(keys_1135, "maneF", ((V)(1.3)), ref _ic1155[1184]);
if (Truthy(GetC(E_1072, "coat", ref _ic1155[1185]))) {
SetC(keys_1135, "coatB", ((V)(0.6)), ref _ic1155[1186]);
}
}
if (Truthy(GetC(D_1070, "pup", ref _ic1155[1187]))) {
SetC(keys_1135, "pup", ((V)(12D)), ref _ic1155[1188]);
}
SetC(GetC(I_1067, "W", ref _ic1155[1189]), "tail", GetIdx(sp3_1973, (ToNum(GetLen(sp3_1973)) - 1D)), ref _ic1155[1190]);
}
MZ_1138 = (GetC(D_1070, "muzzle", ref _ic1155[1191]) is var _t2177 && Truthy(_t2177) ? _t2177 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D))));
Call(set_1129, V.Undef, GetC(E_1072, "muzzle", ref _ic1155[1192]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "muzzle", ref _ic1155[1193]), face_1117));
Call(set_1129, V.Undef, GetC(E_1072, "muzzle", ref _ic1155[1194]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1121, V.Undef, GetI(MZ_1138, 0), GetI(MZ_1138, 1)))))));
if (Truthy(GetC(E_1072, "tufts", ref _ic1155[1195]))) {
InvokeC(GetC(D_1070, "tufts", ref _ic1155[1214]), "forEach", ref _mc1388[177], Fn((V _arrowThis2186, int _argc2178, V T_2184, V i_2185, V _a2182, V _a2183, V[] _rest2179) => {
MC[] _mc2236 = _mc;
IC[] _ic2216 = _ic;
V cx_2187 = default;
V cy_2188 = default;
double dx_2189 = 0;
double dy_2190 = 0;
double q_2191 = 0;
double z0_2192 = 0;
double th0_2193 = 0;
double thN_2194 = 0;
double th_2195 = 0;
double fxs_2196 = 0;
double lf_2197 = 0;
Tup C0_2198 = default;
double hr2_2199 = 0;
double c2_2200 = 0;
double s2_2201 = 0;
double ct_2202 = 0;
V el_2203 = default;
V eb_2204 = default;
V TM_2205 = default;
V td_2206 = default;
Tup Hc_2207 = default;
double dC_2208 = 0;
V tr_2209 = default;
double f_2210 = 0;
double rho_2211 = 0;
double Rg_2212 = 0;
double ky_2213 = 0;
double o1_2214 = 0;
{ V _t2215 = GetC(T_2184, "c", ref _ic2216[1196]);
{ V _t2217 = ListOf(_t2215);
{ V _t2218 = GetIdx(_t2217, 0D);
cx_2187 = _t2218; }
{ V _t2219 = GetIdx(_t2217, 1D);
cy_2188 = _t2219; }
} }
dx_2189 = (ToNum(cx_2187) - ToNum(HX_1075));
dy_2190 = (ToNum(cy_2188) - ToNum(HY_1076));
q_2191 = ((1D - ((dx_2189 / ToNum(SR_1078)) * (dx_2189 / ToNum(SR_1078)))) - ((dy_2190 / ToNum(SRY_1080)) * (dy_2190 / ToNum(SRY_1080))));
z0_2192 = (ToNum(SR_1078) * System.Math.Sqrt(Max(0.02, q_2191)));
th0_2193 = FdLibm.Atan2(dx_2189, z0_2192);
thN_2194 = (th0_2193 * 0.55);
th_2195 = (th0_2193 + yh_1085);
fxs_2196 = ((0.64 + (0.36 * H419(FdLibm.Cos((thN_2194 + yh_1085)), 0D, 1D))) / (0.64 + (0.36 * FdLibm.Cos(thN_2194))));
lf_2197 = (1D + (ToNum((GetC(T_2184, "lift", ref _ic2216[1197]) is var _t2220 && Truthy(_t2220) ? _t2220 : ((V)(0D)))) / ToNum(SR_1078)));
C0_2198 = ((lf_2197 > 1D) ? CallT(sph_1115, V.Undef, Add(HX_1075, ((V)((dx_2189 * lf_2197)))), Add(HY_1076, ((V)((dy_2190 * lf_2197)))), ((V)((z0_2192 * lf_2197)))) : CallT(sph_1115, V.Undef, cx_2187, cy_2188));
hr2_2199 = ((ToNum(GetC(P_1068, "htilt", ref _ic2216[1198])) * D2R_11) * 0.6);
c2_2200 = FdLibm.Cos(hr2_2199);
s2_2201 = FdLibm.Sin(hr2_2199);
ct_2202 = FdLibm.Cos(th_2195);
el_2203 = GetK(GetC(E_1072, "tufts", ref _ic2216[1199]), i_2185);
eb_2204 = GetK(GetC(E_1072, "tuftsB", ref _ic2216[1200]), i_2185);
TM_2205 = FnTup((V _arrowThis2229, int _argc2221, V x_2227, V y_2228, V _a2225, V _a2226, V[] _rest2222) => {
double lx_2230 = 0;
double ly_2231 = 0;
lx_2230 = ((ToNum(x_2227) - ToNum(cx_2187)) * fxs_2196);
ly_2231 = (ToNum(y_2228) - ToNum(cy_2188));
return new Tup(((V)((ToNum(Add(C0_2198.Get(0), ((V)((lx_2230 * c2_2200))))) - (ly_2231 * s2_2201)))), Add(Add(C0_2198.Get(1), ((V)((lx_2230 * s2_2201)))), ((V)((ly_2231 * c2_2200)))));
return default;
}, 2, "", true);
td_2206 = Call(toD_32, V.Undef, GetK(GetC(R_1071, "tufts", ref _ic2216[1201]), i_2185), TM_2205);
Call(set_1129, V.Undef, el_2203, ((V)("d")), td_2206);
Call(set_1129, V.Undef, eb_2204, ((V)("d")), td_2206);
SetK((GetC(I_1067, "tuftMap", ref _ic2216[1202]) is var _t2232 && Truthy(_t2232) ? _t2232 : SetC(I_1067, "tuftMap", Arr(), ref _ic2216[1203])), i_2185, TM_2205);
if (Truthy((GetC(E_1072, "tuftsW", ref _ic2216[1204]) is var _t2233 && !Truthy(_t2233) ? _t2233 : GetK(GetC(E_1072, "tuftsW", ref _ic2216[1205]), i_2185)))) {
V Wt_2234 = default;
Wt_2234 = GetC(T_2184, "white", ref _ic2216[1206]);
Call(set_1129, V.Undef, GetK(GetC(E_1072, "tuftsW", ref _ic2216[1207]), i_2185), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2187, GetI(Wt_2234, 0)), Add(cy_2188, GetI(Wt_2234, 1)), GetI(Wt_2234, 2), GetI(Wt_2234, 2), ((V)(0D)), ((V)(10D))), TM_2205));
}
Hc_2207 = CallT(headT_1113, V.Undef, HX_1075, HY_1076);
dC_2208 = Hypot((ToNum(C0_2198.Get(0)) - ToNum(Hc_2207.Get(0))), (ToNum(C0_2198.Get(1)) - ToNum(Hc_2207.Get(1))));
tr_2209 = (GetC(T_2184, "r", ref _ic2216[1208]) is var _t2235 && Truthy(_t2235) ? _t2235 : ((V)(9.5)));
f_2210 = H417(((0.26 - ct_2202) / 0.52));
rho_2211 = ((dC_2208 - ToNum(tr_2209)) + ((f_2210 * 2D) * ToNum(tr_2209)));
Rg_2212 = 60D;
ky_2213 = (ToNum(SRY_1080) / ToNum(SR_1078));
Call(set_1129, V.Undef, GetC(el_2203, "_g", ref _ic2216[1209]), ((V)("cx")), ((V)(H423(ToNum(Hc_2207.Get(0))))));
Call(set_1129, V.Undef, GetC(el_2203, "_g", ref _ic2216[1210]), ((V)("cy")), ((V)(H423(ToNum(Hc_2207.Get(1))))));
Call(set_1129, V.Undef, GetC(el_2203, "_g", ref _ic2216[1211]), ((V)("gradientTransform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(ToNum(Hc_2207.Get(0)))).S(" ").N(H423(ToNum(Hc_2207.Get(1)))).S(") scale(1 ").V(InvokeC(((V)(ky_2213)), "toFixed", ref _mc2236[172], ((V)(4D)))).S(") translate(").N(H423((-ToNum(Hc_2207.Get(0))))).S(" ").N(H423((-ToNum(Hc_2207.Get(1))))).S(")").End())));
o1_2214 = ((f_2210 > 0.001) ? H419((rho_2211 / Rg_2212), 0D, 1D) : 0D);
InvokeC(GetI(GetC(el_2203, "_s", ref _ic2216[1212]), 0), "setAttribute", ref _mc2236[174], ((V)("offset")), InvokeC(((V)(o1_2214)), "toFixed", ref _mc2236[173], ((V)(4D))));
InvokeC(GetI(GetC(el_2203, "_s", ref _ic2216[1213]), 1), "setAttribute", ref _mc2236[176], ((V)("offset")), InvokeC(((V)(((f_2210 > 0.001) ? H419(((rho_2211 + 1.8) / Rg_2212), 0D, 1D) : 0D))), "toFixed", ref _mc2236[175], ((V)(4D))));
Call(set_1129, V.Undef, el_2203, ((V)("opacity")), ((V)(1D)));
Call(set_1129, V.Undef, eb_2204, ((V)("opacity")), ((V)(H423(H417(((ct_2202 + 0.95) / 0.25))))));
return default;
}, 2, "", true));
}
InvokeC((GetC(E_1072, "fx", ref _ic1155[1229]) is var _t2253 && Truthy(_t2253) ? _t2253 : Arr()), "forEach", ref _mc1388[178], Fn((V _arrowThis2245, int _argc2237, V el_2243, V i_2244, V _a2241, V _a2242, V[] _rest2238) => {
IC[] _ic2248 = _ic;
V fe_2246 = default;
V big_2247 = default;
fe_2246 = GetK(GetC(D_1070, "faceExtra", ref _ic2248[1215]), i_2244);
big_2247 = (GetC(R_1071, "fxBig", ref _ic2248[1216]) is var _t2249 && !Truthy(_t2249) ? _t2249 : GetK(GetC(R_1071, "fxBig", ref _ic2248[1217]), i_2244));
Call(set_1129, V.Undef, el_2243, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1071, "fx", ref _ic2248[1218]), i_2244), (Truthy(GetC(fe_2246, "gloss", ref _ic2248[1221])) ? headT_1113 : (Truthy(GetC(fe_2246, "hug", ref _ic2248[1220])) ? hugF_1126 : (Truthy((big_2247 is var _t2250 && !Truthy(_t2250) ? _t2250 : (!(Truthy(GetC(fe_2246, "sph", ref _ic2248[1219]))) ? V.True : V.False))) ? wrapF_1119 : face_1117)))));
Call(set_1129, V.Undef, el_2243, ((V)("opacity")), ((V)(H423((ToNum((GetC(fe_2246, "op", ref _ic2248[1222]) is var _t2251 && Truthy(_t2251) ? _t2251 : ((V)(1D)))) * ToNum((Truthy(GetC(fe_2246, "gloss", ref _ic2248[1228])) ? ((V)(1D)) : (Truthy(GetC(fe_2246, "hug", ref _ic2248[1227])) ? Call(zc_1121, V.Undef, HX_1075, GetI(GetK(GetC(R_1071, "fxC", ref _ic2248[1223]), i_2244), 1)) : (Truthy((big_2247 is var _t2252 && !Truthy(_t2252) ? _t2252 : (!(Truthy(GetC(fe_2246, "sph", ref _ic2248[1226]))) ? V.True : V.False))) ? ((V)(1D)) : Call(zc_1121, V.Undef, GetI(GetK(GetC(R_1071, "fxC", ref _ic2248[1224]), i_2244), 0), GetI(GetK(GetC(R_1071, "fxC", ref _ic2248[1225]), i_2244), 1)))))))))));
return default;
}, 2, "", true));
Call(set_1129, V.Undef, GetC(E_1072, "stripes", ref _ic1155[1230]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "stripes", ref _ic1155[1231]), face_1117));
Call(set_1129, V.Undef, GetC(E_1072, "stripes", ref _ic1155[1232]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1121, V.Undef, ((V)(50D)), ((V)(21D))))))));
Call(set_1129, V.Undef, GetC(E_1072, "back", ref _ic1155[1233]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "back", ref _ic1155[1234]), FnTup((V _arrowThis2262, int _argc2254, V x_2260, V y_2261, V _a2258, V _a2259, V[] _rest2255) => {
return CallT(sph_1115, V.Undef, x_2260, y_2261, ((V)("b")));
}, 2, "", true)));
Call(set_1129, V.Undef, GetC(E_1072, "back", ref _ic1155[1235]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1121, V.Undef, (Truthy(GetC(D_1070, "backAt", ref _ic1155[1237])) ? GetI(GetC(D_1070, "backAt", ref _ic1155[1236]), 0) : ((V)(50D))), (Truthy(GetC(D_1070, "backAt", ref _ic1155[1239])) ? GetI(GetC(D_1070, "backAt", ref _ic1155[1238]), 1) : ((V)(23D))), ((V)("b"))))))));
if (Truthy(GetC(E_1072, "snout", ref _ic1155[1240]))) {
V S0_2263 = default;
V la_2264 = default;
V lb_2265 = default;
V lc_2266 = default;
double dx_2267 = 0;
double dy_2268 = 0;
double q_2269 = 0;
V z0_2270 = default;
V pv_2271 = default;
V dep_2272 = default;
Tup C_2273 = default;
V ux_2274 = default;
V A_2275 = default;
double sv_2276 = 0;
double svv_2277 = 0;
V N0_2278 = default;
V nz_2279 = default;
double ny_2280 = 0;
Tup NC_2281 = default;
V na_2282 = default;
V nb_2283 = default;
V nc_2284 = default;
Tup HC_2285 = default;
S0_2263 = GetC(D_1070, "snout", ref _ic1155[1241]);
{ V _t2286 = GetC(S0_2263, "r", ref _ic1155[1242]);
{ V _t2287 = ListOf(_t2286);
{ V _t2288 = GetIdx(_t2287, 0D);
la_2264 = _t2288; }
{ V _t2289 = GetIdx(_t2287, 1D);
lb_2265 = _t2289; }
{ V _t2290 = GetIdx(_t2287, 2D);
lc_2266 = _t2290; }
} }
dx_2267 = (ToNum(GetI(GetC(S0_2263, "c", ref _ic1155[1243]), 0)) - ToNum(HX_1075));
dy_2268 = (ToNum(GetI(GetC(S0_2263, "c", ref _ic1155[1244]), 1)) - ToNum(HY_1076));
q_2269 = ((1D - Pow((dx_2267 / ToNum(SR_1078)), 2D)) - Pow((dy_2268 / ToNum(SRY_1080)), 2D));
z0_2270 = Add(((V)(((q_2269 > 0D) ? (ToNum(SR_1078) * System.Math.Sqrt(q_2269)) : 0D))), (GetC(S0_2263, "out", ref _ic1155[1245]) is var _t2291 && Truthy(_t2291) ? _t2291 : ((V)(0D))));
pv_2271 = FnTup((V _arrowThis2301, int _argc2292, V x_2298, V y_2299, V z_2300, V _a2297, V[] _rest2293) => {
double z1_2302 = 0;
z1_2302 = (((-ToNum(x_2298)) * syh_1093) + (ToNum(z_2300) * cyh_1092));
return new Tup(((V)(((ToNum(x_2298) * cyh_1092) + (ToNum(z_2300) * syh_1093)))), ((V)(((ToNum(y_2299) * cp_1094) - ((z1_2302 * sp_1095) * KY_1081)))));
return default;
}, 3, "", true);
dep_2272 = Fn((V _arrowThis2312, int _argc2303, V x_2309, V y_2310, V z_2311, V _a2308, V[] _rest2304) => {
double z1_2313 = 0;
z1_2313 = (((-ToNum(x_2309)) * syh_1093) + (ToNum(z_2311) * cyh_1092));
return ((V)((((ToNum(y_2310) * sp_1095) / KY_1081) + (z1_2313 * cp_1094))));
return default;
}, 3, "", true);
C_2273 = CallT(pv_2271, V.Undef, ((V)(dx_2267)), ((V)(dy_2268)), z0_2270);
ux_2274 = (GetC(S0_2263, "tilt", ref _ic1155[1246]) is var _t2314 && Truthy(_t2314) ? _t2314 : ((V)(0D)));
A_2275 = Arr(Call(pv_2271, V.Undef, la_2264, ((V)(0D)), ((V)(0D))), Call(pv_2271, V.Undef, ((V)(0D)), lb_2265, ((V)(0D))), Call(pv_2271, V.Undef, ((V)(0D)), ((V)((ToNum(lb_2265) * ToNum(ux_2274)))), lc_2266));
sv_2276 = H417((ToNum(Add(Call(dep_2272, V.Undef, ((V)(dx_2267)), ((V)(dy_2268)), z0_2270), ((V)(5D)))) / 4.5));
svv_2277 = sv_2276;
if (Truthy(GetC(S0_2263, "occlude", ref _ic1155[1247]))) {
V bk_2315 = default;
bk_2315 = (LtN(Call(dep_2272, V.Undef, ((V)(dx_2267)), ((V)(dy_2268)), z0_2270), 0D) ? V.True : V.False);
svv_2277 = 1D;
if (!SEq(bk_2315, GetC(I_1067, "snBk", ref _ic1155[1248]))) {
V els_2316 = default;
V hg_2317 = default;
SetC(I_1067, "snBk", bk_2315, ref _ic1155[1249]);
els_2316 = InvokeC(Arr(GetC(E_1072, "snoutJ", ref _ic1155[1251]), GetC(E_1072, "snout", ref _ic1155[1252]), GetC(E_1072, "snoutN", ref _ic1155[1253]), GetC(E_1072, "snoutH", ref _ic1155[1254])), "filter", ref _mc1388[179], GV("Boolean", ref _ic1155[1250]));
hg_2317 = GetC(GetC(E_1072, "skull", ref _ic1155[1255]), "parentNode", ref _ic1155[1256]);
if (Truthy((bk_2315 is var _t2318 && !Truthy(_t2318) ? _t2318 : (SEq(GetC(I_1067, "snAnchor", ref _ic1155[1257]), V.Undef) ? V.True : V.False)))) {
SetC(I_1067, "snAnchor", GetC(GetIdx(els_2316, (ToNum(GetLen(els_2316)) - 1D)), "nextSibling", ref _ic1155[1258]), ref _ic1155[1259]);
}
InvokeC(els_2316, "forEach", ref _mc1388[181], Fn((V _arrowThis2326, int _argc2319, V el_2325, V _a2322, V _a2323, V _a2324, V[] _rest2320) => {
MC[] _mc2329 = _mc;
IC[] _ic2327 = _ic;
return InvokeC(hg_2317, "insertBefore", ref _mc2329[180], el_2325, (Truthy(bk_2315) ? GetC(E_1072, "skull", ref _ic2327[1260]) : (GetC(I_1067, "snAnchor", ref _ic2327[1261]) is var _t2328 && Truthy(_t2328) ? _t2328 : V.Null)));
}, 1, "", true));
}
}
Call(set_1129, V.Undef, GetC(E_1072, "snout", ref _ic1155[1262]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_1075, C_2273.Get(0)), Add(HY_1076, C_2273.Get(1)), A_2275), headT_1113));
Call(set_1129, V.Undef, GetC(E_1072, "snout", ref _ic1155[1263]), ((V)("opacity")), ((V)(H423(svv_2277))));
if (Truthy(GetC(E_1072, "snoutJ", ref _ic1155[1264]))) {
V J_2330 = default;
V ja_2331 = default;
V jb_2332 = default;
V jc_2333 = default;
double op_2334 = 0;
Tup JC_2335 = default;
V jt_2336 = default;
J_2330 = GetC(S0_2263, "jaw", ref _ic1155[1265]);
{ V _t2337 = GetC(J_2330, "r", ref _ic1155[1266]);
{ V _t2338 = ListOf(_t2337);
{ V _t2339 = GetIdx(_t2338, 0D);
ja_2331 = _t2339; }
{ V _t2340 = GetIdx(_t2338, 1D);
jb_2332 = _t2340; }
{ V _t2341 = GetIdx(_t2338, 2D);
jc_2333 = _t2341; }
} }
op_2334 = H419(ToNum(GetC(P_1068, "open", ref _ic1155[1267])), 0D, 1D);
JC_2335 = CallT(pv_2271, V.Undef, ((V)(dx_2267)), ((V)(((dy_2268 + (ToNum(lb_2265) * 0.62)) + (op_2334 * ToNum((GetC(J_2330, "drop", ref _ic1155[1268]) is var _t2342 && Truthy(_t2342) ? _t2342 : ((V)(2.2)))))))), ((V)(((ToNum(z0_2270) - (ToNum(lc_2266) * 0.08)) - (op_2334 * 0.6)))));
jt_2336 = Add((GetC(J_2330, "tilt", ref _ic1155[1269]) is var _t2343 && Truthy(_t2343) ? _t2343 : ((V)(0D))), ((V)((op_2334 * ToNum((GetC(J_2330, "tiltOpen", ref _ic1155[1270]) is var _t2344 && Truthy(_t2344) ? _t2344 : ((V)(0.5))))))));
Call(set_1129, V.Undef, GetC(E_1072, "snoutJ", ref _ic1155[1271]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_1075, JC_2335.Get(0)), Add(HY_1076, JC_2335.Get(1)), Arr(Call(pv_2271, V.Undef, ja_2331, ((V)(0D)), ((V)(0D))), Call(pv_2271, V.Undef, ((V)(0D)), jb_2332, ((V)(0D))), Call(pv_2271, V.Undef, ((V)(0D)), ((V)((ToNum(jc_2333) * ToNum(jt_2336)))), jc_2333))), headT_1113));
Call(set_1129, V.Undef, GetC(E_1072, "snoutJ", ref _ic1155[1272]), ((V)("opacity")), ((V)(H423(svv_2277))));
}
N0_2278 = (GetC(S0_2263, "nose", ref _ic1155[1273]) is var _t2345 && Truthy(_t2345) ? _t2345 : Lit(ref _sh[20], _ln[20], Arr(((V)(2.5)), ((V)(2D)), ((V)(1.6)))));
nz_2279 = Add(z0_2270, ((V)((ToNum(lc_2266) * 0.9))));
ny_2280 = ((dy_2268 + ((ToNum(lb_2265) * ToNum(ux_2274)) * 0.9)) - (ToNum(lb_2265) * 0.12));
NC_2281 = CallT(pv_2271, V.Undef, ((V)(dx_2267)), ((V)(ny_2280)), nz_2279);
{ V _t2346 = GetC(N0_2278, "r", ref _ic1155[1274]);
{ V _t2347 = ListOf(_t2346);
{ V _t2348 = GetIdx(_t2347, 0D);
na_2282 = _t2348; }
{ V _t2349 = GetIdx(_t2347, 1D);
nb_2283 = _t2349; }
{ V _t2350 = GetIdx(_t2347, 2D);
nc_2284 = _t2350; }
} }
Call(set_1129, V.Undef, GetC(E_1072, "snoutN", ref _ic1155[1275]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_1075, NC_2281.Get(0)), Add(HY_1076, NC_2281.Get(1)), Arr(Call(pv_2271, V.Undef, na_2282, ((V)(0D)), ((V)(0D))), Call(pv_2271, V.Undef, ((V)(0D)), nb_2283, ((V)(0D))), Call(pv_2271, V.Undef, ((V)(0D)), ((V)(0D)), nc_2284))), headT_1113));
Call(set_1129, V.Undef, GetC(E_1072, "snoutN", ref _ic1155[1276]), ((V)("opacity")), ((V)(H423(svv_2277))));
HC_2285 = CallT(pv_2271, V.Undef, ((V)((dx_2267 - (ToNum(na_2282) * 0.35)))), ((V)((ny_2280 - (ToNum(nb_2283) * 0.4)))), Add(nz_2279, ((V)((ToNum(nc_2284) * 0.6)))));
Call(set_1129, V.Undef, GetC(E_1072, "snoutH", ref _ic1155[1277]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(HX_1075, HC_2285.Get(0)), Add(HY_1076, HC_2285.Get(1)), ((V)((ToNum(na_2282) * 0.32))), ((V)((ToNum(nb_2283) * 0.26))), ((V)(0D)), ((V)(6D))), headT_1113));
Call(set_1129, V.Undef, GetC(E_1072, "snoutH", ref _ic1155[1278]), ((V)("opacity")), ((V)(H423((Truthy(GetC(S0_2263, "occlude", ref _ic1155[1280])) ? (Truthy(GetC(I_1067, "snBk", ref _ic1155[1279])) ? 0D : (0.75 * H417((ToNum(Add(Call(dep_2272, V.Undef, ((V)(dx_2267)), ((V)(dy_2268)), z0_2270), ((V)(2D)))) / 4D)))) : (sv_2276 * 0.75))))));
SetC(GetC(I_1067, "W", ref _ic1155[1281]), "nose", Call(headT_1113, V.Undef, Add(HX_1075, NC_2281.Get(0)), Add(HY_1076, NC_2281.Get(1))), ref _ic1155[1282]);
}
NS0_1139 = (GetC(D_1070, "nose", ref _ic1155[1283]) is var _t2351 && Truthy(_t2351) ? _t2351 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))));
Call(set_1129, V.Undef, GetC(E_1072, "nose", ref _ic1155[1284]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "nose", ref _ic1155[1285]), face_1117));
Call(set_1129, V.Undef, GetC(E_1072, "nose", ref _ic1155[1286]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1121, V.Undef, GetI(NS0_1139, 0), GetI(NS0_1139, 1)))))));
if (Truthy(GetC(E_1072, "noseHL", ref _ic1155[1287]))) {
Call(set_1129, V.Undef, GetC(E_1072, "noseHL", ref _ic1155[1288]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "noseHL", ref _ic1155[1289]), face_1117));
Call(set_1129, V.Undef, GetC(E_1072, "noseHL", ref _ic1155[1290]), ((V)("opacity")), ((V)(H423((0.7 * ToNum(Call(zc_1121, V.Undef, GetI(NS0_1139, 0), GetI(NS0_1139, 1))))))));
}
sm_1140 = H419(ToNum(GetC(P_1068, "smile", ref _ic1155[1291])), 0D, 1D);
decal_1141 = Fn((V _arrowThis2361, int _argc2352, V F_2358, V cx_2359, V cy_2360, V _a2357, V[] _rest2353) => {
double e_2362 = 0;
double k_2363 = 0;
Tup C_2364 = default;
Tup a_2365 = default;
Tup b_2366 = default;
Tup c_2367 = default;
Tup d_2368 = default;
Tup h1_2369 = default;
Tup h2_2370 = default;
Tup h3_2371 = default;
Tup h4_2372 = default;
V mul_2373 = default;
V J_2374 = default;
V Hm_2375 = default;
V dt_2376 = default;
Tup m_2377 = default;
double e1_2378 = 0;
double f1_2379 = 0;
double g1_2380 = 0;
double k1_2381 = 0;
double q1_2382 = 0;
double q2_2383 = 0;
double a1_2384 = 0;
double a2_2385 = 0;
double th_2386 = 0;
double ph2_2387 = 0;
double s1_2388 = 0;
double s2_2389 = 0;
double cf_2390 = 0;
double sf_2391 = 0;
double ct_2392 = 0;
double st_2393 = 0;
Tup M_2394 = default;
e_2362 = 0.5;
k_2363 = (1D / (2D * e_2362));
C_2364 = CallT(F_2358, V.Undef, cx_2359, cy_2360);
a_2365 = CallT(F_2358, V.Undef, Add(cx_2359, ((V)(e_2362))), cy_2360);
b_2366 = CallT(F_2358, V.Undef, ((V)((ToNum(cx_2359) - e_2362))), cy_2360);
c_2367 = CallT(F_2358, V.Undef, cx_2359, Add(cy_2360, ((V)(e_2362))));
d_2368 = CallT(F_2358, V.Undef, cx_2359, ((V)((ToNum(cy_2360) - e_2362))));
h1_2369 = CallT(headT_1113, V.Undef, Add(cx_2359, ((V)(e_2362))), cy_2360);
h2_2370 = CallT(headT_1113, V.Undef, ((V)((ToNum(cx_2359) - e_2362))), cy_2360);
h3_2371 = CallT(headT_1113, V.Undef, cx_2359, Add(cy_2360, ((V)(e_2362))));
h4_2372 = CallT(headT_1113, V.Undef, cx_2359, ((V)((ToNum(cy_2360) - e_2362))));
mul_2373 = Fn((V _arrowThis2403, int _argc2395, V A_2401, V B_2402, V _a2399, V _a2400, V[] _rest2396) => {
return Arr(((V)(((ToNum(GetI(A_2401, 0)) * ToNum(GetI(B_2402, 0))) + (ToNum(GetI(A_2401, 1)) * ToNum(GetI(B_2402, 2)))))), ((V)(((ToNum(GetI(A_2401, 0)) * ToNum(GetI(B_2402, 1))) + (ToNum(GetI(A_2401, 1)) * ToNum(GetI(B_2402, 3)))))), ((V)(((ToNum(GetI(A_2401, 2)) * ToNum(GetI(B_2402, 0))) + (ToNum(GetI(A_2401, 3)) * ToNum(GetI(B_2402, 2)))))), ((V)(((ToNum(GetI(A_2401, 2)) * ToNum(GetI(B_2402, 1))) + (ToNum(GetI(A_2401, 3)) * ToNum(GetI(B_2402, 3)))))));
}, 2, "", true);
J_2374 = Arr(((V)(((ToNum(a_2365.Get(0)) - ToNum(b_2366.Get(0))) * k_2363))), ((V)(((ToNum(c_2367.Get(0)) - ToNum(d_2368.Get(0))) * k_2363))), ((V)(((ToNum(a_2365.Get(1)) - ToNum(b_2366.Get(1))) * k_2363))), ((V)(((ToNum(c_2367.Get(1)) - ToNum(d_2368.Get(1))) * k_2363))));
Hm_2375 = Arr(((V)(((ToNum(h1_2369.Get(0)) - ToNum(h2_2370.Get(0))) * k_2363))), ((V)(((ToNum(h3_2371.Get(0)) - ToNum(h4_2372.Get(0))) * k_2363))), ((V)(((ToNum(h1_2369.Get(1)) - ToNum(h2_2370.Get(1))) * k_2363))), ((V)(((ToNum(h3_2371.Get(1)) - ToNum(h4_2372.Get(1))) * k_2363))));
dt_2376 = (((V)(((ToNum(GetI(Hm_2375, 0)) * ToNum(GetI(Hm_2375, 3))) - (ToNum(GetI(Hm_2375, 1)) * ToNum(GetI(Hm_2375, 2)))))) is var _t2404 && Truthy(_t2404) ? _t2404 : ((V)(1D)));
m_2377 = CallT(mul_2373, V.Undef, Arr(((V)((ToNum(GetI(Hm_2375, 3)) / ToNum(dt_2376)))), ((V)(((-ToNum(GetI(Hm_2375, 1))) / ToNum(dt_2376)))), ((V)(((-ToNum(GetI(Hm_2375, 2))) / ToNum(dt_2376)))), ((V)((ToNum(GetI(Hm_2375, 0)) / ToNum(dt_2376))))), J_2374);
e1_2378 = (ToNum(Add(m_2377.Get(0), m_2377.Get(3))) / 2D);
f1_2379 = ((ToNum(m_2377.Get(0)) - ToNum(m_2377.Get(3))) / 2D);
g1_2380 = (ToNum(Add(m_2377.Get(2), m_2377.Get(1))) / 2D);
k1_2381 = ((ToNum(m_2377.Get(2)) - ToNum(m_2377.Get(1))) / 2D);
q1_2382 = Hypot(e1_2378, k1_2381);
q2_2383 = Hypot(f1_2379, g1_2380);
a1_2384 = FdLibm.Atan2(g1_2380, f1_2379);
a2_2385 = FdLibm.Atan2(k1_2381, e1_2378);
th_2386 = ((a2_2385 - a1_2384) / 2D);
ph2_2387 = ((a2_2385 + a1_2384) / 2D);
s1_2388 = Min((q1_2382 + q2_2383), 1D);
s2_2389 = (Sign((q1_2382 - q2_2383)) * Min(System.Math.Abs((q1_2382 - q2_2383)), 1D));
cf_2390 = FdLibm.Cos(ph2_2387);
sf_2391 = FdLibm.Sin(ph2_2387);
ct_2392 = FdLibm.Cos(th_2386);
st_2393 = FdLibm.Sin(th_2386);
M_2394 = CallT(mul_2373, V.Undef, Hm_2375, Call(mul_2373, V.Undef, Arr(((V)((cf_2390 * s1_2388))), ((V)(((-sf_2391) * s2_2389))), ((V)((sf_2391 * s1_2388))), ((V)((cf_2390 * s2_2389)))), Arr(((V)(ct_2392)), ((V)((-st_2393))), ((V)(st_2393)), ((V)(ct_2392)))));
return FnTup((V _arrowThis2413, int _argc2405, V x_2411, V y_2412, V _a2409, V _a2410, V[] _rest2406) => {
double u_2414 = 0;
double v_2415 = 0;
u_2414 = (ToNum(x_2411) - ToNum(cx_2359));
v_2415 = (ToNum(y_2412) - ToNum(cy_2360));
return new Tup(Add(Add(C_2364.Get(0), ((V)((ToNum(M_2394.Get(0)) * u_2414)))), ((V)((ToNum(M_2394.Get(1)) * v_2415)))), Add(Add(C_2364.Get(1), ((V)((ToNum(M_2394.Get(2)) * u_2414)))), ((V)((ToNum(M_2394.Get(3)) * v_2415)))));
return default;
}, 2, "", true);
return default;
}, 3, "", true);
CK_1142 = (GetC(D_1070, "cheekR", ref _ic1155[1292]) is var _t2416 && Truthy(_t2416) ? _t2416 : Arr(((V)(4D)), ((V)(2.6))));
InvokeC((GetC(D_1070, "cheeks", ref _ic1155[1298]) is var _t2433 && Truthy(_t2433) ? _t2433 : Arr(Arr(((V)(33D)), ((V)(56D))), Arr(((V)(67D)), ((V)(56D))))), "forEach", ref _mc1388[182], Fn((V _arrowThis2429, int _argc2417, V _a2419, V i_2423, V _a2421, V _a2422, V[] _rest2418) => {
IC[] _ic2432 = _ic;
double cy_2430 = 0;
double pk_2431 = 0;
V cx_2426 = default;
V cy0_2428 = default;
{ V _t2424 = ListOf(_a2419);
{ V _t2425 = GetIdx(_t2424, 0D);
cx_2426 = _t2425; }
{ V _t2427 = GetIdx(_t2424, 1D);
cy0_2428 = _t2427; }
}
cy_2430 = (ToNum(cy0_2428) - (sm_1140 * 0.6));
pk_2431 = (1D + (Max(0D, pf_1130) * 0.35));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "cheeks", ref _ic2432[1293]), i_2423), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2426, ((V)((((Truthy(i_2423) ? 1D : (-1D)) * Max(0D, pf_1130)) * 1.2)))), ((V)(cy_2430)), ((V)(((ToNum(GetI(CK_1142, 0)) * (1D + (sm_1140 * 0.08))) * pk_2431))), ((V)((ToNum(GetI(CK_1142, 1)) * pk_2431))), ((V)(0D)), ((V)(8D))), (Truthy(GetC(D_1070, "hugCheeks", ref _ic2432[1294])) ? Call(decal_1141, V.Undef, hugF_1126, cx_2426, ((V)(cy_2430))) : face_1117)));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "cheeks", ref _ic2432[1295]), i_2423), ((V)("opacity")), ((V)(H423((H419((((0.5 + (H419(ToNum(GetC(P_1068, "blush", ref _ic2432[1296])), 0D, 1D) * 0.45)) + (Max(0D, pf_1130) * 0.25)) + (rd_1133 * 0.3)), 0D, 1D) * ToNum(Call(zc_1121, V.Undef, (Truthy(GetC(D_1070, "hugCheeks", ref _ic2432[1297])) ? HX_1075 : cx_2426), ((V)(cy_2430)))))))));
return default;
}, 2, "", true));
ox_1143 = (ToNum(GetC(P_1068, "lx", ref _ic1155[1299])) * 2.6);
oy_1144 = (ToNum(GetC(P_1068, "ly", ref _ic1155[1300])) * 2.2);
ws_1145 = (1D + (H419(ToNum(GetC(P_1068, "wide", ref _ic1155[1301])), 0D, 1D) * 0.22));
h_1146 = H419(ToNum(GetC(P_1068, "hap", ref _ic1155[1302])), 0D, 1D);
qz_1147 = H419(ToNum(GetC(P_1068, "sqz", ref _ic1155[1303])), 0D, 1D);
cr_1148 = (H419(ToNum(GetC(P_1068, "cross", ref _ic1155[1304])), 0D, 1D) * 1.8);
ty_1149 = H419(ToNum(GetC(P_1068, "teary", ref _ic1155[1305])), 0D, 1D);
SetC(I_1067, "eyeW", Arr(), ref _ic1155[1306]);
InvokeC(GetC(D_1070, "eyes", ref _ic1155[1329]), "forEach", ref _mc1388[184], Fn((V _arrowThis2446, int _argc2434, V _a2436, V i_2440, V _a2438, V _a2439, V[] _rest2435) => {
MC[] _mc2482 = _mc;
IC[] _ic2460 = _ic;
double c_2447 = 0;
double dir_2448 = 0;
V cx_2449 = default;
double cy_2450 = 0;
double r_2451 = 0;
V o_2452 = default;
V face_2453 = default;
double sl_2454 = 0;
double @out_2455 = 0;
V eD_2456 = default;
double ha_2457 = 0;
double hk_2458 = 0;
double hd_2459 = 0;
V ex_2443 = default;
V ey_2445 = default;
{ V _t2441 = ListOf(_a2436);
{ V _t2442 = GetIdx(_t2441, 0D);
ex_2443 = _t2442; }
{ V _t2444 = GetIdx(_t2441, 1D);
ey_2445 = _t2444; }
}
c_2447 = (H419(Max(ToNum(GetC(P_1068, "close", ref _ic2460[1307])), ToNum((Truthy(i_2440) ? GetC(P_1068, "winkR", ref _ic2460[1308]) : GetC(P_1068, "winkL", ref _ic2460[1309])))), 0D, 1D) * (1D - H417((h_1146 * 1.6))));
dir_2448 = (Truthy(i_2440) ? (-1D) : 1D);
cx_2449 = Add(Add(ex_2443, ((V)(ox_1143))), ((V)((dir_2448 * cr_1148))));
cy_2450 = (ToNum(Add(ey_2445, ((V)(oy_1144)))) - (h_1146 * 0.8));
r_2451 = (ToNum(GetC(D_1070, "eyeR", ref _ic2460[1310])) * ws_1145);
o_2452 = GetK(GetC(E_1072, "eyes", ref _ic2460[1311]), i_2440);
face_2453 = (Truthy(((GetC(D_1070, "eyeDome", ref _ic2460[1313]) is var _t2461 && !Truthy(_t2461) ? _t2461 : GetC(I_1067, "tuftMap", ref _ic2460[1314])) is var _t2462 && !Truthy(_t2462) ? _t2462 : GetK(GetC(I_1067, "tuftMap", ref _ic2460[1315]), i_2440))) ? GetK(GetC(I_1067, "tuftMap", ref _ic2460[1312]), i_2440) : face0_1118);
sl_2454 = (H419(ToNum(GetC(P_1068, "sl", ref _ic2460[1316])), (-1D), 1D) * 0.32);
@out_2455 = (Truthy(i_2440) ? 1D : (-1D));
eD_2456 = Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, cx_2449, ((V)(cy_2450)), ((V)(r_2451)), ((V)(r_2451)), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis2471, int _argc2463, V x_2469, V y_2470, V _a2467, V _a2468, V[] _rest2464) => {
double dy_2472 = 0;
double ce_2473 = 0;
V X_2474 = default;
double Y_2475 = 0;
dy_2472 = (ToNum(y_2470) - cy_2450);
ce_2473 = H419((c_2447 + ((sl_2454 >= 0D) ? (sl_2454 * (0.5 + (((0.5 * @out_2455) * (ToNum(x_2469) - ToNum(cx_2449))) / r_2451))) : (((-sl_2454) * 1.25) * (0.5 - (((0.5 * @out_2455) * (ToNum(x_2469) - ToNum(cx_2449))) / r_2451))))), 0D, 1D);
X_2474 = x_2469;
Y_2475 = (cy_2450 + (dy_2472 * ((dy_2472 < 0D) ? (1D - (2D * ce_2473)) : (1D - (2D * h_1146)))));
if ((qz_1147 > 0D)) {
double cu_2476 = 0;
double u_2477 = 0;
cu_2476 = H419(((ToNum(x_2469) - ToNum(cx_2449)) / r_2451), (-1D), 1D);
u_2477 = ((dir_2448 > 0D) ? ((cu_2476 + 1D) / 2D) : ((1D - cu_2476) / 2D));
X_2474 = Call(lerp_15, V.Undef, X_2474, Add(cx_2449, ((V)(((dir_2448 * ((-0.8) + (u_2477 * 1.4))) * r_2451)))), ((V)(qz_1147)));
Y_2475 = H2478(Y_2475, (cy_2450 + (((Sign(dy_2472) * (1D - u_2477)) * 0.6) * r_2451)), qz_1147);
}
return CallT(face_2453, V.Undef, X_2474, ((V)(Y_2475)));
return default;
}, 2, "", true));
Call(set_1129, V.Undef, GetC(o_2452, "e", ref _ic2460[1317]), ((V)("d")), eD_2456);
Call(set_1129, V.Undef, GetC(o_2452, "clip", ref _ic2460[1318]), ((V)("d")), eD_2456);
Call(set_1129, V.Undef, GetC(o_2452, "e", ref _ic2460[1319]), ((V)("stroke-width")), ((V)(H423((1.3 * Max(H417(((c_2447 - 0.5) / 0.45)), H417(((h_1146 - 0.5) / 0.45)), H417((qz_1147 * 1.6))))))));
ha_2457 = (((1D - H417(((c_2447 - 0.4) / 0.25))) * (1D - H417(((h_1146 - 0.12) / 0.3)))) * (1D - H417((qz_1147 * 2.5))));
hk_2458 = (ws_1145 * (1D + (ty_1149 * 0.4)));
hd_2459 = ((c_2447 * r_2451) * 0.7);
Call(set_1129, V.Undef, GetC(o_2452, "h1", ref _ic2460[1320]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, ((V)((ToNum(cx_2449) - (1.7 * ws_1145)))), ((V)(((cy_2450 - (1.9 * ws_1145)) + hd_2459))), ((V)((1.8 * hk_2458))), ((V)((1.8 * hk_2458))), ((V)(0D)), ((V)(6D))), face_2453));
Call(set_1129, V.Undef, GetC(o_2452, "h2", ref _ic2460[1321]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2449, ((V)((1.8 * ws_1145)))), ((V)((cy_2450 + (1.6 * ws_1145)))), ((V)((0.7 * hk_2458))), ((V)((0.7 * hk_2458))), ((V)(0D)), ((V)(6D))), face_2453));
Call(set_1129, V.Undef, GetC(o_2452, "tp", ref _ic2460[1322]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, cx_2449, ((V)((cy_2450 + (r_2451 * 0.8)))), ((V)(r_2451)), ((V)((r_2451 * 0.42))), ((V)(0D)), ((V)(8D))), face_2453));
Call(set_1129, V.Undef, GetC(o_2452, "tp", ref _ic2460[1323]), ((V)("opacity")), ((V)(H423((((ty_1149 * 0.85) * (1D - qz_1147)) * (1D - H417((c_2447 * 1.5))))))));
Call(set_1129, V.Undef, GetC(o_2452, "h1", ref _ic2460[1324]), ((V)("opacity")), ((V)(H423(ha_2457))));
Call(set_1129, V.Undef, GetC(o_2452, "h2", ref _ic2460[1325]), ((V)("opacity")), ((V)(H423((ha_2457 * 0.9)))));
Call(set_1129, V.Undef, GetC(o_2452, "g", ref _ic2460[1326]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1121, V.Undef, cx_2449, ((V)(cy_2450))))))));
PushC(GetC(I_1067, "eyeW", ref _ic2460[1327]), ref _mc2482[183], Call(face_2453, V.Undef, cx_2449, ((V)(cy_2450))));
SetK(GetC(I_1067, "W", ref _ic2460[1328]), ((V)((Truthy(i_2440) ? "eyeR" : "eyeL"))), Call(face_2453, V.Undef, cx_2449, ((V)(cy_2450))));
return default;
}, 2, "", true));
{
V MX0_2483 = default;
V MY0_2484 = default;
V MH0_2485 = default;
V mk0_2486 = default;
double op_2487 = 0;
double fr_2488 = 0;
double mw_2489 = 0;
double hw_2490 = 0;
V y0_2491 = default;
double d_2492 = 0;
double ym_2493 = 0;
V lip_2494 = default;
V mv_2495 = default;
double tg_2496 = 0;
{ V _t2497 = (GetC(D_1070, "mouth", ref _ic1155[1330]) is var _t2498 && Truthy(_t2498) ? _t2498 : Arr(((V)(50D)), ((V)(58D)), ((V)(3.5))));
{ V _t2499 = ListOf(_t2497);
{ V _t2500 = GetIdx(_t2499, 0D);
MX0_2483 = _t2500; }
{ V _t2501 = GetIdx(_t2499, 1D);
MY0_2484 = _t2501; }
{ V _t2502 = GetIdx(_t2499, 2D);
MH0_2485 = _t2502; }
} }
mk0_2486 = (!GetC(D_1070, "mouthD", ref _ic1155[1332]).IsNullish ? GetC(D_1070, "mouthD", ref _ic1155[1331]) : ((V)((ToNum(MH0_2485) / 3.5))));
op_2487 = H419(ToNum(GetC(P_1068, "open", ref _ic1155[1333])), 0D, 1D);
fr_2488 = H419(ToNum(GetC(P_1068, "frown", ref _ic1155[1334])), 0D, 1D);
mw_2489 = (ToNum(GetC(P_1068, "mw", ref _ic1155[1335])) * (1D + (sm_1140 * 0.12)));
hw_2490 = ((ToNum(MH0_2485) * mw_2489) * (1D + (op_2487 * 0.3)));
y0_2491 = Add(MY0_2484, ((V)(((((-sm_1140) * 0.5) + (fr_2488 * 1.3)) * ToNum(mk0_2486)))));
d_2492 = ((((2.3 * (1D + (sm_1140 * 0.45))) - (fr_2488 * 4D)) * (1D - (op_2487 * 0.55))) * ToNum(mk0_2486));
ym_2493 = (ToNum(MY0_2484) - ((fr_2488 * 0.2) * ToNum(mk0_2486)));
lip_2494 = ((V)((Truthy(GetC(D_1070, "mouthOne", ref _ic1155[1336])) ? JsStrBuf.Begin().S("M").N(H423((ToNum(MX0_2483) - hw_2490))).S(" ").N(H423(ToNum(y0_2491))).S(" Q").N(H423(ToNum(MX0_2483))).S(" ").N(H423(ToNum(Add(y0_2491, ((V)((d_2492 * 2.2))))))).S(" ").N(H423(ToNum(Add(MX0_2483, ((V)(hw_2490)))))).S(" ").N(H423(ToNum(y0_2491))).End() : JsStrBuf.Begin().S("M").N(H423((ToNum(MX0_2483) - hw_2490))).S(" ").N(H423(ToNum(y0_2491))).S(" Q").N(H423((ToNum(MX0_2483) - (hw_2490 / 2D)))).S(" ").N(H423(ToNum(Add(y0_2491, ((V)(d_2492)))))).S(" ").N(H423(ToNum(MX0_2483))).S(" ").N(H423(ym_2493)).S(" Q").N(H423(ToNum(Add(MX0_2483, ((V)((hw_2490 / 2D))))))).S(" ").N(H423((ym_2493 + d_2492))).S(" ").N(H423(ToNum(Add(MX0_2483, ((V)(hw_2490)))))).S(" ").N(H423(ToNum(y0_2491))).End())));
mv_2495 = Call(zc_1121, V.Undef, MX0_2483, MY0_2484);
Call(set_1129, V.Undef, GetC(E_1072, "mouth", ref _ic1155[1337]), ((V)("d")), Call(toD_32, V.Undef, Call(parsePath_26, V.Undef, lip_2494), face_1117));
Call(set_1129, V.Undef, GetC(E_1072, "mouth", ref _ic1155[1338]), ((V)("opacity")), ((V)(H423(ToNum(mv_2495)))));
if ((op_2487 > 0.03)) {
Call(set_1129, V.Undef, GetC(E_1072, "mopen", ref _ic1155[1339]), ((V)("d")), Call(toD_32, V.Undef, Call(parsePath_26, V.Undef, ((V)(JsStrBuf.Begin().V(lip_2494).S(" C").N(H423(ToNum(Add(MX0_2483, ((V)(hw_2490)))))).S(" ").N(H423(ToNum(Add(y0_2491, ((V)(((op_2487 * 8D) * ToNum(mk0_2486)))))))).S(" ").N(H423((ToNum(MX0_2483) - hw_2490))).S(" ").N(H423(ToNum(Add(y0_2491, ((V)(((op_2487 * 8D) * ToNum(mk0_2486)))))))).S(" ").N(H423((ToNum(MX0_2483) - hw_2490))).S(" ").N(H423(ToNum(y0_2491))).S("Z").End()))), face_1117));
Call(set_1129, V.Undef, GetC(E_1072, "tongue", ref _ic1155[1340]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, MX0_2483, Add(y0_2491, ((V)(((op_2487 * 4.2) * ToNum(mk0_2486))))), ((V)((((2.3 * op_2487) * mw_2489) * ToNum(mk0_2486)))), ((V)(((1.4 * op_2487) * ToNum(mk0_2486)))), ((V)(0D)), ((V)(8D))), face_1117));
Call(set_1129, V.Undef, GetC(E_1072, "mopen", ref _ic1155[1341]), ((V)("opacity")), ((V)(H423(ToNum(mv_2495)))));
Call(set_1129, V.Undef, GetC(E_1072, "tongue", ref _ic1155[1342]), ((V)("opacity")), ((V)(H423(ToNum(mv_2495)))));
} else {
Call(set_1129, V.Undef, GetC(E_1072, "mopen", ref _ic1155[1343]), ((V)("opacity")), ((V)(0D)));
Call(set_1129, V.Undef, GetC(E_1072, "tongue", ref _ic1155[1344]), ((V)("opacity")), ((V)(0D)));
}
tg_2496 = H419(ToNum(GetC(P_1068, "tongue", ref _ic1155[1345])), 0D, 1D);
Call(set_1129, V.Undef, GetC(E_1072, "tout", ref _ic1155[1346]), ((V)("opacity")), ((V)(H423((ToNum(mv_2495) * H417((tg_2496 * 3D)))))));
if ((tg_2496 > 0.02)) {
Call(set_1129, V.Undef, GetC(E_1072, "tout", ref _ic1155[1347]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, MX0_2483, Add(y0_2491, ((V)(((1.3 + (tg_2496 * 1.9)) * ToNum(mk0_2486))))), ((V)(((2.2 * (1D + (tg_2496 * 0.15))) * ToNum(mk0_2486)))), ((V)(((1D + (tg_2496 * 1.7)) * ToNum(mk0_2486)))), ((V)(0D)), ((V)(8D))), face_1117));
}
}
{
V M0_2503 = default;
V N0_2504 = default;
M0_2503 = (GetC(D_1070, "mouth", ref _ic1155[1348]) is var _t2505 && Truthy(_t2505) ? _t2505 : Arr(((V)(50D)), ((V)(58D))));
N0_2504 = (GetC(D_1070, "nose", ref _ic1155[1349]) is var _t2506 && Truthy(_t2506) ? _t2506 : Arr(((V)(50D)), ((V)(54D))));
SetC(GetC(I_1067, "W", ref _ic1155[1350]), "mouth", Call(face_1117, V.Undef, GetI(M0_2503, 0), GetI(M0_2503, 1)), ref _ic1155[1351]);
if (!(Truthy(GetC(D_1070, "snout", ref _ic1155[1352])))) {
SetC(GetC(I_1067, "W", ref _ic1155[1353]), "nose", Call(face_1117, V.Undef, GetI(N0_2504, 0), GetI(N0_2504, 1)), ref _ic1155[1354]);
}
}
SetC(GetC(I_1067, "W", ref _ic1155[1355]), "body", Call(glob_1107, V.Undef, ((V)(50D)), ((V)(78D))), ref _ic1155[1356]);
SetC(GetC(I_1067, "W", ref _ic1155[1357]), "belly", Call(glob_1107, V.Undef, ((V)(50D)), ((V)(83D))), ref _ic1155[1358]);
SetC(GetC(I_1067, "W", ref _ic1155[1359]), "sideL", Call(glob_1107, V.Undef, ((V)(30D)), ((V)(78D))), ref _ic1155[1360]);
SetC(GetC(I_1067, "W", ref _ic1155[1361]), "sideR", Call(glob_1107, V.Undef, ((V)(70D)), ((V)(78D))), ref _ic1155[1362]);
wk_1150 = H419(ToNum((GetC(P_1068, "wsk", ref _ic1155[1363]) is var _t2507 && Truthy(_t2507) ? _t2507 : ((V)(0D)))), 0D, 1D);
wFold_1151 = Fn((V _arrowThis2516, int _argc2508, V w_2514, V sg_2515, V _a2512, V _a2513, V[] _rest2509) => {
MC[] _mc2547 = _mc;
IC[] _ic2522 = _ic;
V r0_2517 = default;
double a_2518 = 0;
double ca_2519 = 0;
double sa_2520 = 0;
double k_2521 = 0;
r0_2517 = GetI(GetC(GetI(w_2514, 0), "p", ref _ic2522[1364]), 0);
a_2518 = ((0.34 * wk_1150) * ToNum(sg_2515));
ca_2519 = FdLibm.Cos(a_2518);
sa_2520 = FdLibm.Sin(a_2518);
k_2521 = (1D - (0.5 * wk_1150));
return InvokeC(w_2514, "map", ref _mc2547[186], Fn((V _arrowThis2530, int _argc2523, V g_2529, V _a2526, V _a2527, V _a2528, V[] _rest2524) => {
MC[] _mc2546 = _mc;
IC[] _ic2531 = _ic;
return (SEqS(GetC(g_2529, "c", ref _ic2531[1367]), "Z") ? g_2529 : Lit(ref _sh[21], _ln[21], GetC(g_2529, "c", ref _ic2531[1365]), InvokeC(GetC(g_2529, "p", ref _ic2531[1366]), "map", ref _mc2546[185], FnTup((V _arrowThis2543, int _argc2532, V _a2534, V _a2535, V _a2536, V _a2537, V[] _rest2533) => {
double dx_2544 = 0;
double dy_2545 = 0;
V x_2540 = default;
V y_2542 = default;
{ V _t2538 = ListOf(_a2534);
{ V _t2539 = GetIdx(_t2538, 0D);
x_2540 = _t2539; }
{ V _t2541 = GetIdx(_t2538, 1D);
y_2542 = _t2541; }
}
dx_2544 = ((ToNum(x_2540) - ToNum(GetI(r0_2517, 0))) * k_2521);
dy_2545 = ((ToNum(y_2542) - ToNum(GetI(r0_2517, 1))) * k_2521);
return new Tup(((V)((ToNum(Add(GetI(r0_2517, 0), ((V)((dx_2544 * ca_2519))))) - (dy_2545 * sa_2520)))), Add(Add(GetI(r0_2517, 1), ((V)((dx_2544 * sa_2520)))), ((V)((dy_2545 * ca_2519)))));
return default;
}, 1, "", true))));
}, 1, "", true));
return default;
}, 2, "", true);
InvokeC(GetC(R_1071, "wh", ref _ic1155[1370]), "forEach", ref _mc1388[187], Fn((V _arrowThis2556, int _argc2548, V w_2554, V i_2555, V _a2552, V _a2553, V[] _rest2549) => {
IC[] _ic2559 = _ic;
double sd_2557 = 0;
double far_2558 = 0;
sd_2557 = (LtN(i_2555, 2D) ? (-1D) : 1D);
far_2558 = (1D - H417((((syh_1093 * sd_2557) - 0.06) / 0.22)));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "wh", ref _ic2559[1368]), i_2555), ((V)("d")), Call(toD_32, V.Undef, ((wk_1150 > 0.01) ? Call(wFold_1151, V.Undef, w_2554, ((V)(((SEqN(i_2555, 0D) || SEqN(i_2555, 3D)) ? 1D : (-1D))))) : w_2554), face_1117));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "wh", ref _ic2559[1369]), i_2555), ((V)("opacity")), ((V)(H423(((0.8 * ToNum(Call(zc_1121, V.Undef, ((V)((LtN(i_2555, 2D) ? 36D : 64D))), ((V)(56D))))) * far_2558)))));
return default;
}, 2, "", true));
if (Truthy((GetC(E_1072, "spots3", ref _ic1155[1371]) is var _t2560 && !Truthy(_t2560) ? _t2560 : GetC(D_1070, "body3", ref _ic1155[1372])))) {
V bx_2561 = default;
V by_2562 = default;
V bz_2563 = default;
V brx_2564 = default;
V bry_2565 = default;
V brz_2566 = default;
double t3_2567 = 0;
double c3_2568 = 0;
double s3_2569 = 0;
JsStrBuf dd_2570 = null;
{ V _t2571 = GetC(GetC(D_1070, "body3", ref _ic1155[1373]), "c", ref _ic1155[1374]);
{ V _t2572 = ListOf(_t2571);
{ V _t2573 = GetIdx(_t2572, 0D);
bx_2561 = _t2573; }
{ V _t2574 = GetIdx(_t2572, 1D);
by_2562 = _t2574; }
{ V _t2575 = GetIdx(_t2572, 2D);
bz_2563 = _t2575; }
} }
{ V _t2576 = GetC(GetC(D_1070, "body3", ref _ic1155[1375]), "r", ref _ic1155[1376]);
{ V _t2577 = ListOf(_t2576);
{ V _t2578 = GetIdx(_t2577, 0D);
brx_2564 = _t2578; }
{ V _t2579 = GetIdx(_t2577, 1D);
bry_2565 = _t2579; }
{ V _t2580 = GetIdx(_t2577, 2D);
brz_2566 = _t2580; }
} }
t3_2567 = (ToNum((GetC(GetC(D_1070, "body3", ref _ic1155[1377]), "tilt", ref _ic1155[1378]) is var _t2581 && Truthy(_t2581) ? _t2581 : ((V)(0D)))) * D2R_11);
c3_2568 = FdLibm.Cos(t3_2567);
s3_2569 = FdLibm.Sin(t3_2567);
dd_2570 = new JsStrBuf("");
InvokeC(GetC(GetC(D_1070, "spots3", ref _ic1155[1379]), "pts", ref _ic1155[1380]), "forEach", ref _mc1388[189], Fn((V _arrowThis2595, int _argc2582, V _a2584, V _a2585, V _a2586, V _a2587, V[] _rest2583) => {
MC[] _mc2628 = _mc;
double A_2596 = 0;
double B_2597 = 0;
double lx_2598 = 0;
double ly_2599 = 0;
double lz_2600 = 0;
double X_2601 = 0;
double Y_2602 = 0;
double Z_2603 = 0;
double nlx_2604 = 0;
double nly_2605 = 0;
double nlz_2606 = 0;
double NX_2607 = 0;
double NY_2608 = 0;
double NZ_2609 = 0;
V NL_2610 = default;
double fz_2611 = 0;
double sx_2612 = 0;
V sy_2613 = default;
double nxs_2614 = 0;
double nys_2615 = 0;
V nl_2616 = default;
double ux_2617 = 0;
double uy_2618 = 0;
double mn_2619 = 0;
V pts_2620 = default;
V a_2590 = default;
V b_2592 = default;
V r_2594 = default;
{ V _t2588 = ListOf(_a2584);
{ V _t2589 = GetIdx(_t2588, 0D);
a_2590 = _t2589; }
{ V _t2591 = GetIdx(_t2588, 1D);
b_2592 = _t2591; }
{ V _t2593 = GetIdx(_t2588, 2D);
r_2594 = _t2593; }
}
A_2596 = (ToNum(a_2590) * D2R_11);
B_2597 = (ToNum(b_2592) * D2R_11);
lx_2598 = ((ToNum(brx_2564) * FdLibm.Cos(B_2597)) * FdLibm.Sin(A_2596));
ly_2599 = ((-ToNum(bry_2565)) * FdLibm.Sin(B_2597));
lz_2600 = ((ToNum(brz_2566) * FdLibm.Cos(B_2597)) * FdLibm.Cos(A_2596));
X_2601 = lx_2598;
Y_2602 = ((ly_2599 * c3_2568) - (lz_2600 * s3_2569));
Z_2603 = ((ly_2599 * s3_2569) + (lz_2600 * c3_2568));
nlx_2604 = (lx_2598 / (ToNum(brx_2564) * ToNum(brx_2564)));
nly_2605 = (ly_2599 / (ToNum(bry_2565) * ToNum(bry_2565)));
nlz_2606 = (lz_2600 / (ToNum(brz_2566) * ToNum(brz_2566)));
NX_2607 = nlx_2604;
NY_2608 = ((nly_2605 * c3_2568) - (nlz_2606 * s3_2569));
NZ_2609 = ((nly_2605 * s3_2569) + (nlz_2606 * c3_2568));
NL_2610 = (((V)(Hypot(NX_2607, NY_2608, NZ_2609))) is var _t2621 && Truthy(_t2621) ? _t2621 : ((V)(1D)));
fz_2611 = ((((-NX_2607) * syb_1091) + (NZ_2609 * cyb_1090)) / ToNum(NL_2610));
if ((fz_2611 < 0.06)) {
return default;
}
sx_2612 = ((50D + ((ToNum(Add(bx_2561, ((V)(X_2601)))) - 50D) * cyb_1090)) + (ToNum(Add(bz_2563, ((V)(Z_2603)))) * syb_1091));
sy_2613 = Add(by_2562, ((V)(Y_2602)));
nxs_2614 = ((NX_2607 * cyb_1090) + (NZ_2609 * syb_1091));
nys_2615 = NY_2608;
nl_2616 = (((V)(Hypot(nxs_2614, nys_2615))) is var _t2622 && Truthy(_t2622) ? _t2622 : ((V)(1D)));
ux_2617 = (nxs_2614 / ToNum(nl_2616));
uy_2618 = (nys_2615 / ToNum(nl_2616));
mn_2619 = (ToNum(r_2594) * fz_2611);
pts_2620 = Arr();
{
double k_2623 = 0;
k_2623 = 0D;
while (true) {
if (!((k_2623 < 10D))) break;
double t_2625 = 0;
double c_2626 = 0;
double s_2627 = 0;
t_2625 = ((k_2623 / 10D) * TAU_12);
c_2626 = FdLibm.Cos(t_2625);
s_2627 = FdLibm.Sin(t_2625);
PushC(pts_2620, ref _mc2628[188], Call(glob_1107, V.Undef, ((V)(((sx_2612 - ((uy_2618 * ToNum(r_2594)) * c_2626)) + ((ux_2617 * mn_2619) * s_2627)))), Add(Add(sy_2613, ((V)(((ux_2617 * ToNum(r_2594)) * c_2626)))), ((V)(((uy_2618 * mn_2619) * s_2627))))));
k_2623++;
}
}
dd_2570.V(Call(closedD_36, V.Undef, pts_2620));
return default;
}, 1, "", true));
Call(set_1129, V.Undef, GetC(E_1072, "spots3", ref _ic1155[1381]), ((V)("d")), (((V)(dd_2570.Str)) is var _t2629 && Truthy(_t2629) ? _t2629 : ((V)("M0 0"))));
}
if (Truthy(((GetC(E_1072, "belly", ref _ic1155[1382]) is var _t2630 && !Truthy(_t2630) ? _t2630 : GetC(D_1070, "body3", ref _ic1155[1383])) is var _t2631 && !Truthy(_t2631) ? _t2631 : GetC(D_1070, "belly", ref _ic1155[1384])))) {
V bx_2632 = default;
V by_2633 = default;
V bz_2634 = default;
V brx_2635 = default;
V bry_2636 = default;
V brz_2637 = default;
V bf_2638 = default;
{ V _t2639 = GetC(GetC(D_1070, "body3", ref _ic1155[1385]), "c", ref _ic1155[1386]);
{ V _t2640 = ListOf(_t2639);
{ V _t2641 = GetIdx(_t2640, 0D);
bx_2632 = _t2641; }
{ V _t2642 = GetIdx(_t2640, 1D);
by_2633 = _t2642; }
{ V _t2643 = GetIdx(_t2640, 2D);
bz_2634 = _t2643; }
} }
{ V _t2644 = GetC(GetC(D_1070, "body3", ref _ic1155[1387]), "r", ref _ic1155[1388]);
{ V _t2645 = ListOf(_t2644);
{ V _t2646 = GetIdx(_t2645, 0D);
brx_2635 = _t2646; }
{ V _t2647 = GetIdx(_t2645, 1D);
bry_2636 = _t2647; }
{ V _t2648 = GetIdx(_t2645, 2D);
brz_2637 = _t2648; }
} }
bf_2638 = FnTup((V _arrowThis2657, int _argc2649, V x_2655, V y_2656, V _a2653, V _a2654, V[] _rest2650) => {
double dx_2658 = 0;
double v_2659 = 0;
double cw_2660 = 0;
double w_2661 = 0;
double dd_2662 = 0;
double q_2663 = 0;
V z_2664 = default;
double rim_2665 = 0;
double Xc_2666 = 0;
dx_2658 = (ToNum(x_2655) - ToNum(bx_2632));
v_2659 = H419(((ToNum(y_2656) - ToNum(by_2633)) / ToNum(bry_2636)), (-0.98), 0.98);
cw_2660 = System.Math.Sqrt((1D - (v_2659 * v_2659)));
w_2661 = (ToNum(brx_2635) * cw_2660);
dd_2662 = (ToNum(brz_2637) * cw_2660);
q_2663 = (1D - ((dx_2658 / w_2661) * (dx_2658 / w_2661)));
z_2664 = Add(bz_2634, ((V)((dd_2662 * System.Math.Sqrt(Max(0D, q_2663))))));
rim_2665 = Hypot((w_2661 * cyb_1090), (dd_2662 * syb_1091));
Xc_2666 = (ToNum(bz_2634) * syb_1091);
return CallT(glob_1107, V.Undef, ((V)((50D + H419(((dx_2658 * cyb_1090) + (ToNum(z_2664) * syb_1091)), (Xc_2666 - rim_2665), (Xc_2666 + rim_2665))))), y_2656);
return default;
}, 2, "", true);
Call(set_1129, V.Undef, GetC(E_1072, "belly", ref _ic1155[1389]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC((GetC(R_1071, "bellyP", ref _ic1155[1390]) is var _t2675 && Truthy(_t2675) ? _t2675 : SetC(R_1071, "bellyP", InvokeC(Call(flat_34, V.Undef, GetC(R_1071, "belly", ref _ic1155[1391]), ((V)(4D))), "slice", ref _mc1388[190], ((V)(0D)), ((V)((-1D)))), ref _ic1155[1392])), "map", ref _mc1388[191], FnTup((V _arrowThis2674, int _argc2667, V p_2673, V _a2670, V _a2671, V _a2672, V[] _rest2668) => {
return CallT(bf_2638, V.Undef, GetI(p_2673, 0), GetI(p_2673, 1));
}, 1, "", true))));
Call(set_1129, V.Undef, GetC(E_1072, "belly", ref _ic1155[1393]), ((V)("opacity")), ((V)(H423(H417(((cyb_1090 - 0.15) / 0.45))))));
} else {
if (Truthy(GetC(E_1072, "belly", ref _ic1155[1394]))) {
if (Truthy((GetC(D_1070, "bellyTurn", ref _ic1155[1395]) is var _t2676 && !Truthy(_t2676) ? _t2676 : GetC(D_1070, "belly", ref _ic1155[1396])))) {
V BX_2677 = default;
V BY_2678 = default;
V BW_2679 = default;
V BH_2680 = default;
V bf_2681 = default;
{ V _t2682 = GetC(D_1070, "body", ref _ic1155[1397]);
{ V _t2683 = ListOf(_t2682);
{ V _t2684 = GetIdx(_t2683, 0D);
BX_2677 = _t2684; }
{ V _t2685 = GetIdx(_t2683, 1D);
BY_2678 = _t2685; }
{ V _t2686 = GetIdx(_t2683, 2D);
BW_2679 = _t2686; }
{ V _t2687 = GetIdx(_t2683, 3D);
BH_2680 = _t2687; }
} }
bf_2681 = FnTup((V _arrowThis2696, int _argc2688, V x_2694, V y_2695, V _a2692, V _a2693, V[] _rest2689) => {
double dx_2697 = 0;
double v_2698 = 0;
double w_2699 = 0;
double wc_2700 = 0;
double q_2701 = 0;
double z_2702 = 0;
double X_2703 = 0;
dx_2697 = (ToNum(x_2694) - ToNum(BX_2677));
v_2698 = H419(((ToNum(y_2695) - ToNum(BY_2678)) / ToNum(BH_2680)), (-1D), 1D);
w_2699 = (ToNum(BW_2679) * System.Math.Sqrt((1D - (v_2698 * v_2698))));
wc_2700 = (ToNum(BW_2679) * System.Math.Sqrt((1D - ((v_2698 * v_2698) * 0.36))));
q_2701 = ((wc_2700 * wc_2700) - (dx_2697 * dx_2697));
z_2702 = ((q_2701 > 0D) ? System.Math.Sqrt(q_2701) : 0D);
X_2703 = ((dx_2697 * cyb_1090) + (z_2702 * syb_1091));
if (((((-dx_2697) * syb_1091) + (z_2702 * cyb_1090)) < 0D)) {
X_2703 = (((X_2703 < 0D) ? (-1D) : 1D) * wc_2700);
}
return CallT(glob_1107, V.Undef, Add(BX_2677, ((V)(H419(X_2703, (-w_2699), w_2699)))), y_2695);
return default;
}, 2, "", true);
Call(set_1129, V.Undef, GetC(E_1072, "belly", ref _ic1155[1398]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC((GetC(R_1071, "bellyP", ref _ic1155[1399]) is var _t2712 && Truthy(_t2712) ? _t2712 : SetC(R_1071, "bellyP", InvokeC(Call(flat_34, V.Undef, GetC(R_1071, "belly", ref _ic1155[1400]), ((V)(4D))), "slice", ref _mc1388[192], ((V)(0D)), ((V)((-1D)))), ref _ic1155[1401])), "map", ref _mc1388[193], FnTup((V _arrowThis2711, int _argc2704, V p_2710, V _a2707, V _a2708, V _a2709, V[] _rest2705) => {
return CallT(bf_2681, V.Undef, GetI(p_2710, 0), GetI(p_2710, 1));
}, 1, "", true))));
Call(set_1129, V.Undef, GetC(E_1072, "belly", ref _ic1155[1402]), ((V)("opacity")), ((V)(H423(H417(((cyb_1090 + 0.3) / 0.4))))));
} else {
Call(set_1129, V.Undef, GetC(E_1072, "belly", ref _ic1155[1403]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "belly", ref _ic1155[1404]), glob_1107));
}
}
}
if (Truthy(GetC(E_1072, "coat", ref _ic1155[1405]))) {
V K_2713 = default;
V ed_2714 = default;
V ld_2715 = default;
V p2s_2716 = default;
double br_2717 = 0;
V LA_2718 = default;
double gl_2719 = 0;
V PJ_2720 = default;
V SM2_2721 = default;
JsStrBuf mB_2722 = null;
JsStrBuf mBF_2723 = null;
JsStrBuf mHF_2724 = null;
V LS_2725 = default;
V cS_2726 = default;
V f_2727 = default;
V put_2728 = default;
K_2713 = GetC(R_1071, "coat", ref _ic1155[1406]);
ed_2714 = (GetC(I_1067, "ed", ref _ic1155[1407]) is var _t2729 && Truthy(_t2729) ? _t2729 : ((V)(0D)));
ld_2715 = (GetC(I_1067, "ld", ref _ic1155[1408]) is var _t2730 && Truthy(_t2730) ? _t2730 : ((V)(0D)));
p2s_2716 = Fn((V _arrowThis2738, int _argc2731, V q_2737, V _a2734, V _a2735, V _a2736, V[] _rest2732) => {
return ((V)(JsStrBuf.Begin().N(H423(ToNum(GetI(q_2737, 0)))).S(" ").N(H423(ToNum(GetI(q_2737, 1)))).End()));
}, 1, "", true);
br_2717 = H419(Max(ToNum((GetC(P_1068, "bristle", ref _ic1155[1409]) is var _t2739 && Truthy(_t2739) ? _t2739 : ((V)(0D)))), (H419(ToNum(GetC(P_1068, "wide", ref _ic1155[1410])), 0D, 1D) * 0.85), (H417((((-ToNum(GetC(P_1068, "pitch", ref _ic1155[1411]))) - 0.3) / 0.25)) * H417(((sq_1101 - 0.08) / 0.06)))), 0D, 1D);
LA_2718 = InvokeC(GetC(K_2713, "lay", ref _ic1155[1413]), "map", ref _mc1388[194], Fn((V _arrowThis2748, int _argc2740, V v_2746, V j_2747, V _a2744, V _a2745, V[] _rest2741) => {
IC[] _ic2749 = _ic;
return Add(v_2746, ((V)(((ToNum(GetK(GetC(K_2713, "layUp", ref _ic2749[1412]), j_2747)) - ToNum(v_2746)) * br_2717))));
}, 2, "", true));
gl_2719 = (1D + (br_2717 * 0.22));
PJ_2720 = FnTup((V _arrowThis2758, int _argc2750, V p_2756, V w_2757, V _a2754, V _a2755, V[] _rest2751) => {
V B_2759 = default;
V zb_2760 = default;
V A_2761 = default;
V za_2762 = default;
B_2759 = Call(byw_1127, V.Undef, GetI(p_2756, 0), GetI(p_2756, 1), GetI(p_2756, 2));
zb_2760 = Call(bywZ_1128, V.Undef, GetI(p_2756, 0), GetI(p_2756, 2));
if (LeN(w_2757, 0.002)) {
return new Tup(B_2759, zb_2760);
}
A_2761 = Call(sph_1115, V.Undef, GetI(p_2756, 0), GetI(p_2756, 1), GetI(p_2756, 2));
za_2762 = Call(sphZ_1116, V.Undef, GetI(p_2756, 0), GetI(p_2756, 1), GetI(p_2756, 2));
if (GeN(w_2757, 0.998)) {
return new Tup(A_2761, za_2762);
}
return new Tup(Arr(Add(GetI(B_2759, 0), ((V)(((ToNum(GetI(A_2761, 0)) - ToNum(GetI(B_2759, 0))) * ToNum(w_2757))))), Add(GetI(B_2759, 1), ((V)(((ToNum(GetI(A_2761, 1)) - ToNum(GetI(B_2759, 1))) * ToNum(w_2757)))))), Add(zb_2760, ((V)(((ToNum(za_2762) - ToNum(zb_2760)) * ToNum(w_2757))))));
return default;
}, 2, "", true);
SM2_2721 = InvokeC(GetC(K_2713, "mesh", ref _ic1155[1417]), "map", ref _mc1388[196], Fn((V _arrowThis2770, int _argc2763, V row_2769, V _a2766, V _a2767, V _a2768, V[] _rest2764) => {
MC[] _mc2783 = _mc;
return InvokeC(row_2769, "map", ref _mc2783[195], Fn((V _arrowThis2778, int _argc2771, V v_2777, V _a2774, V _a2775, V _a2776, V[] _rest2772) => {
IC[] _ic2782 = _ic;
V q_2779 = default;
V z_2780 = default;
{ Tup _t2781 = CallT(PJ_2720, V.Undef, GetC(v_2777, "p", ref _ic2782[1414]), GetC(v_2777, "w", ref _ic2782[1415])).Listed();
q_2779 = _t2781.Get(0);
z_2780 = _t2781.Get(1);
}
return Lit(ref _sh[22], _ln[22], q_2779, z_2780, GetC(v_2777, "w", ref _ic2782[1416]));
return default;
}, 1, "", true));
}, 1, "", true));
mB_2722 = JsStrBuf.Local("");
mBF_2723 = JsStrBuf.Local("");
mHF_2724 = JsStrBuf.Local("");
{
double r_2784 = 0;
r_2784 = 0D;
while (true) {
if (!((r_2784 < (ToNum(GetLen(SM2_2721)) - 1D)))) break;
{
double i_2786 = 0;
i_2786 = 0D;
while (true) {
if (!(Lt(((V)(i_2786)), GetLen(GetIdx(SM2_2721, r_2784))))) break;
double i2_2788 = 0;
V c_2789 = default;
V w_2790 = default;
double ar_2791 = 0;
V d_2792 = default;
i2_2788 = ((i_2786 + 1D) % ToNum(GetLen(GetIdx(SM2_2721, r_2784))));
c_2789 = Arr(GetIdx(GetIdx(SM2_2721, r_2784), i_2786), GetIdx(GetIdx(SM2_2721, r_2784), i2_2788), GetIdx(GetIdx(SM2_2721, (r_2784 + 1D)), i2_2788), GetIdx(GetIdx(SM2_2721, (r_2784 + 1D)), i_2786));
w_2790 = InvokeC(c_2789, "map", ref _mc1388[197], Fn((V _arrowThis2800, int _argc2793, V o_2799, V _a2796, V _a2797, V _a2798, V[] _rest2794) => {
IC[] _ic2801 = _ic;
return GetC(o_2799, "q", ref _ic2801[1418]);
}, 1, "", true));
ar_2791 = 0D;
{
double k_2802 = 0;
k_2802 = 0D;
while (true) {
if (!((k_2802 < 4D))) break;
V A_2804 = default;
V B_2805 = default;
A_2804 = GetIdx(w_2790, k_2802);
B_2805 = GetIdx(w_2790, ((k_2802 + 1D) % 4D));
ar_2791 = (ar_2791 + ((ToNum(GetI(A_2804, 0)) * ToNum(GetI(B_2805, 1))) - (ToNum(GetI(B_2805, 0)) * ToNum(GetI(A_2804, 1)))));
k_2802++;
}
}
if ((ar_2791 < 0D)) {
InvokeC(w_2790, "reverse", ref _mc1388[198]);
}
d_2792 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2790, "map", ref _mc1388[199], p2s_2716), "join", ref _mc1388[200], ((V)(" L")))).S("Z").End()));
if (((ToNum(Add(Add(Add(GetC(GetI(c_2789, 0), "z", ref _ic1155[1419]), GetC(GetI(c_2789, 1), "z", ref _ic1155[1420])), GetC(GetI(c_2789, 2), "z", ref _ic1155[1421])), GetC(GetI(c_2789, 3), "z", ref _ic1155[1422]))) / 4D) > 0D)) {
if (((ToNum(Add(Add(Add(GetC(GetI(c_2789, 0), "w", ref _ic1155[1423]), GetC(GetI(c_2789, 1), "w", ref _ic1155[1424])), GetC(GetI(c_2789, 2), "w", ref _ic1155[1425])), GetC(GetI(c_2789, 3), "w", ref _ic1155[1426]))) / 4D) > 0.5)) {
mHF_2724.V(d_2792);
} else {
mBF_2723.V(d_2792);
}
} else {
mB_2722.V(d_2792);
}
i_2786++;
}
}
r_2784++;
}
}
LS_2725 = Lit(ref _sh[23], _ln[23], Arr(), Arr(), Arr());
cS_2726 = CallT(PJ_2720, V.Undef, Arr(((V)(50D)), ((V)(62D)), ((V)(0D))), ((V)(0.5))).Get(0);
f_2727 = GetC(K_2713, "tipF", ref _ic1155[1427]);
InvokeC(GetC(K_2713, "sp", ref _ic1155[1440]), "forEach", ref _mc1388[204], Fn((V _arrowThis2813, int _argc2806, V s_2812, V _a2809, V _a2810, V _a2811, V[] _rest2807) => {
MC[] _mc2846 = _mc;
IC[] _ic2836 = _ic;
V ou_2814 = default;
V dv_2815 = default;
V dl_2816 = default;
double ln_2817 = 0;
V tip_2818 = default;
V A_2819 = default;
V zr_2820 = default;
V Tt_2821 = default;
V zt_2822 = default;
double k_2823 = 0;
double vx_2824 = 0;
double vy_2825 = 0;
double L_2826 = 0;
double nx_2827 = 0;
double ny_2828 = 0;
V w_2829 = default;
double wob_2830 = 0;
V T_2831 = default;
V B1_2832 = default;
V B2_2833 = default;
V d_2834 = default;
V dt_2835 = default;
ou_2814 = Add(GetI(LA_2718, 0), ((V)((ToNum(GetC(s_2812, "rim", ref _ic2836[1428])) * (1D - br_2717)))));
dv_2815 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2846[201], Fn((V _arrowThis2844, int _argc2837, V j_2843, V _a2840, V _a2841, V _a2842, V[] _rest2838) => {
IC[] _ic2845 = _ic;
return Add(((V)(((ToNum(GetK(GetC(s_2812, "n", ref _ic2845[1429]), j_2843)) * ToNum(ou_2814)) + (ToNum(GetK(GetC(s_2812, "e", ref _ic2845[1430]), j_2843)) * ToNum(GetI(LA_2718, 1)))))), (SEqN(j_2843, 1D) ? GetI(LA_2718, 2) : ((V)(0D))));
}, 1, "", true));
dl_2816 = (((V)(Hypot(ToNum(GetI(dv_2815, 0)), ToNum(GetI(dv_2815, 1)), ToNum(GetI(dv_2815, 2))))) is var _t2847 && Truthy(_t2847) ? _t2847 : ((V)(1D)));
ln_2817 = ((ToNum(GetC(s_2812, "len", ref _ic2836[1431])) * gl_2719) / ToNum(dl_2816));
tip_2818 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2846[202], Fn((V _arrowThis2855, int _argc2848, V j_2854, V _a2851, V _a2852, V _a2853, V[] _rest2849) => {
IC[] _ic2856 = _ic;
return Add(GetK(GetC(s_2812, "r", ref _ic2856[1432]), j_2854), ((V)((ToNum(GetK(dv_2815, j_2854)) * ln_2817))));
}, 1, "", true));
{ Tup _t2857 = CallT(PJ_2720, V.Undef, GetC(s_2812, "r", ref _ic2836[1433]), GetC(s_2812, "o", ref _ic2836[1434])).Listed();
A_2819 = _t2857.Get(0);
zr_2820 = _t2857.Get(1);
}
{ Tup _t2858 = CallT(PJ_2720, V.Undef, tip_2818, GetC(s_2812, "o", ref _ic2836[1435])).Listed();
Tt_2821 = _t2858.Get(0);
zt_2822 = _t2858.Get(1);
}
k_2823 = (ToNum(GetC(s_2812, "len", ref _ic2836[1436])) / 10D);
vx_2824 = (ToNum(GetI(Tt_2821, 0)) - ToNum(GetI(A_2819, 0)));
vy_2825 = (ToNum(GetI(Tt_2821, 1)) - ToNum(GetI(A_2819, 1)));
L_2826 = Hypot(vx_2824, vy_2825);
if ((L_2826 < 1.2)) {
double ox_2859 = 0;
double oy_2860 = 0;
V ol_2861 = default;
ox_2859 = (ToNum(GetI(A_2819, 0)) - ToNum(GetI(cS_2726, 0)));
oy_2860 = (ToNum(GetI(A_2819, 1)) - ToNum(GetI(cS_2726, 1)));
ol_2861 = (((V)(Hypot(ox_2859, oy_2860))) is var _t2862 && Truthy(_t2862) ? _t2862 : ((V)(1D)));
vx_2824 = ((ox_2859 / ToNum(ol_2861)) * 1.2);
vy_2825 = ((oy_2860 / ToNum(ol_2861)) * 1.2);
L_2826 = 1.2;
}
nx_2827 = ((-vy_2825) / L_2826);
ny_2828 = (vx_2824 / L_2826);
w_2829 = GetC(s_2812, "w", ref _ic2836[1437]);
wob_2830 = ((FdLibm.Sin(((ToNum(now_1069) / 520D) + (ToNum(GetC(s_2812, "i", ref _ic2836[1438])) * 1.7))) * 0.2) * k_2823);
T_2831 = Arr(Add(Add(Add(GetI(A_2819, 0), ((V)(vx_2824))), ((V)(((ToNum(ed_2714) * 0.3) * k_2823)))), ((V)((nx_2827 * wob_2830)))), ((V)(((ToNum(Add(GetI(A_2819, 1), ((V)(vy_2825)))) - ((ToNum(ld_2715) * 0.25) * k_2823)) + (ny_2828 * wob_2830)))));
B1_2832 = Arr(Add(GetI(A_2819, 0), ((V)((nx_2827 * ToNum(w_2829))))), Add(GetI(A_2819, 1), ((V)((ny_2828 * ToNum(w_2829))))));
B2_2833 = Arr(((V)((ToNum(GetI(A_2819, 0)) - (nx_2827 * ToNum(w_2829))))), ((V)((ToNum(GetI(A_2819, 1)) - (ny_2828 * ToNum(w_2829))))));
d_2834 = ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2716, V.Undef, B1_2832)).S(" L").V(Call(p2s_2716, V.Undef, T_2831)).S(" L").V(Call(p2s_2716, V.Undef, B2_2833)).End()));
dt_2835 = ((V)((Truthy(f_2727) ? JsStrBuf.Begin().S("M").V(Call(p2s_2716, V.Undef, Arr(Add(GetI(B1_2832, 0), ((V)(((ToNum(GetI(T_2831, 0)) - ToNum(GetI(B1_2832, 0))) * ToNum(f_2727))))), Add(GetI(B1_2832, 1), ((V)(((ToNum(GetI(T_2831, 1)) - ToNum(GetI(B1_2832, 1))) * ToNum(f_2727)))))))).S(" L").V(Call(p2s_2716, V.Undef, T_2831)).S(" L").V(Call(p2s_2716, V.Undef, Arr(Add(GetI(B2_2833, 0), ((V)(((ToNum(GetI(T_2831, 0)) - ToNum(GetI(B2_2833, 0))) * ToNum(f_2727))))), Add(GetI(B2_2833, 1), ((V)(((ToNum(GetI(T_2831, 1)) - ToNum(GetI(B2_2833, 1))) * ToNum(f_2727)))))))).S("Z").End() : "")));
PushC(GetK(LS_2725, ((V)((GtN(zr_2820, (-1.5)) ? (GtN(GetC(s_2812, "o", ref _ic2836[1439]), 0.5) ? "headF" : "bodyF") : "back")))), ref _mc2846[203], Arr(((V)((ToNum(Add(zr_2820, zt_2822)) / 2D))), d_2834, dt_2835));
return default;
}, 1, "", true));
put_2728 = Fn((V _arrowThis2871, int _argc2863, V pool_2869, V list_2870, V _a2867, V _a2868, V[] _rest2864) => {
MC[] _mc2881 = _mc;
InvokeC(list_2870, "sort", ref _mc2881[205], Fn((V _arrowThis2880, int _argc2872, V a_2878, V b_2879, V _a2876, V _a2877, V[] _rest2873) => {
return ((V)((ToNum(GetI(a_2878, 0)) - ToNum(GetI(b_2879, 0)))));
}, 2, "", true));
InvokeC(pool_2869, "forEach", ref _mc2881[206], Fn((V _arrowThis2890, int _argc2882, V el_2888, V i_2889, V _a2886, V _a2887, V[] _rest2883) => {
IC[] _ic2894 = _ic;
V v_2891 = default;
V d_2892 = default;
V dt_2893 = default;
v_2891 = GetK(list_2870, i_2889);
d_2892 = (Truthy(v_2891) ? GetI(v_2891, 1) : ((V)("")));
dt_2893 = (Truthy(v_2891) ? GetI(v_2891, 2) : ((V)("")));
if (!SEq(GetC(el_2888, "_d", ref _ic2894[1441]), d_2892)) {
SetC(el_2888, "_d", d_2892, ref _ic2894[1442]);
Call(set_1129, V.Undef, GetC(el_2888, "firstChild", ref _ic2894[1443]), ((V)("d")), d_2892);
}
if (!SEq(GetC(el_2888, "_t", ref _ic2894[1444]), dt_2893)) {
SetC(el_2888, "_t", dt_2893, ref _ic2894[1445]);
Call(set_1129, V.Undef, GetC(el_2888, "lastChild", ref _ic2894[1446]), ((V)("d")), dt_2893);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2728, V.Undef, GetC(GetC(E_1072, "coat", ref _ic1155[1447]), "back", ref _ic1155[1448]), GetC(LS_2725, "back", ref _ic1155[1449]));
Call(put_2728, V.Undef, GetC(GetC(E_1072, "coat", ref _ic1155[1450]), "bodyF", ref _ic1155[1451]), GetC(LS_2725, "bodyF", ref _ic1155[1452]));
Call(put_2728, V.Undef, GetC(GetC(E_1072, "coat", ref _ic1155[1453]), "headF", ref _ic1155[1454]), GetC(LS_2725, "headF", ref _ic1155[1455]));
Call(set_1129, V.Undef, GetC(GetC(E_1072, "coat", ref _ic1155[1456]), "mB", ref _ic1155[1457]), ((V)("d")), ((V)(mB_2722.Str)));
Call(set_1129, V.Undef, GetC(GetC(E_1072, "coat", ref _ic1155[1458]), "mBF", ref _ic1155[1459]), ((V)("d")), ((V)(mBF_2723.Str)));
Call(set_1129, V.Undef, GetC(GetC(E_1072, "coat", ref _ic1155[1460]), "mHF", ref _ic1155[1461]), ((V)("d")), ((V)(mHF_2724.Str)));
} else {
if (Truthy(GetC(E_1072, "hog", ref _ic1155[1462]))) {
V K_2895 = default;
V ed_2896 = default;
V ld_2897 = default;
double grow_2898 = 0;
V BX0_2899 = default;
V BY0_2900 = default;
V BW0_2901 = default;
V BH0_2902 = default;
double BZ_2903 = 0;
V hw_2904 = default;
double dyw_2905 = 0;
V rot_2906 = default;
V fac_2907 = default;
V p2s_2908 = default;
V W2_2909 = default;
V surf_2910 = default;
V S_2911 = default;
V na_2912 = default;
JsStrBuf dB_2913 = null;
JsStrBuf dF_2914 = null;
V LS_2915 = default;
V put_2916 = default;
K_2895 = GetC(R_1071, "hog", ref _ic1155[1463]);
ed_2896 = (GetC(I_1067, "ed", ref _ic1155[1464]) is var _t2917 && Truthy(_t2917) ? _t2917 : ((V)(0D)));
ld_2897 = (GetC(I_1067, "ld", ref _ic1155[1465]) is var _t2918 && Truthy(_t2918) ? _t2918 : ((V)(0D)));
grow_2898 = ((1D + (H419(ToNum(GetC(P_1068, "wide", ref _ic1155[1466])), 0D, 1D) * 0.2)) + (Max(0D, sq_1101) * 0.15));
{ V _t2919 = GetC(D_1070, "body", ref _ic1155[1467]);
{ V _t2920 = ListOf(_t2919);
{ V _t2921 = GetIdx(_t2920, 0D);
BX0_2899 = _t2921; }
{ V _t2922 = GetIdx(_t2920, 1D);
BY0_2900 = _t2922; }
{ V _t2923 = GetIdx(_t2920, 2D);
BW0_2901 = _t2923; }
{ V _t2924 = GetIdx(_t2920, 3D);
BH0_2902 = _t2924; }
} }
BZ_2903 = (ToNum(BW0_2901) * 0.75);
hw_2904 = Fn((V _arrowThis2932, int _argc2925, V p_2931, V _a2928, V _a2929, V _a2930, V[] _rest2926) => {
return ((V)((H417(((60D - ToNum(GetI(p_2931, 1))) / 18D)) * H417((ToNum(Add(GetI(p_2931, 2), ((V)(26D)))) / 14D)))));
}, 1, "", true);
dyw_2905 = (yh_1085 - yb_1084);
rot_2906 = FnTup((V _arrowThis2941, int _argc2933, V p_2939, V w_2940, V _a2937, V _a2938, V[] _rest2934) => {
double a_2942 = 0;
double c_2943 = 0;
double s_2944 = 0;
double x_2945 = 0;
V y_2946 = default;
double z_2947 = 0;
if (!(Truthy(w_2940))) {
return new Tup(((V)(((50D + ((ToNum(GetI(p_2939, 0)) - 50D) * cyb_1090)) + (ToNum(GetI(p_2939, 2)) * syb_1091)))), GetI(p_2939, 1), ((V)((((-(ToNum(GetI(p_2939, 0)) - 50D)) * syb_1091) + (ToNum(GetI(p_2939, 2)) * cyb_1090)))));
}
a_2942 = (yb_1084 + (dyw_2905 * ToNum(w_2940)));
c_2943 = FdLibm.Cos(a_2942);
s_2944 = FdLibm.Sin(a_2942);
x_2945 = ((50D + ((ToNum(GetI(p_2939, 0)) - 50D) * c_2943)) + (ToNum(GetI(p_2939, 2)) * s_2944));
y_2946 = GetI(p_2939, 1);
z_2947 = (((-(ToNum(GetI(p_2939, 0)) - 50D)) * s_2944) + (ToNum(GetI(p_2939, 2)) * c_2943));
if (NumTruthy(ph_1089)) {
double pa_2948 = 0;
double cc_2949 = 0;
double ss_2950 = 0;
double dy_2951 = 0;
pa_2948 = (ph_1089 * ToNum(w_2940));
cc_2949 = FdLibm.Cos(pa_2948);
ss_2950 = FdLibm.Sin(pa_2948);
dy_2951 = (ToNum(y_2946) - ToNum(HY_1076));
y_2946 = ((V)((ToNum(Add(HY_1076, ((V)((dy_2951 * cc_2949))))) - (z_2947 * ss_2950))));
z_2947 = ((dy_2951 * ss_2950) + (z_2947 * cc_2949));
}
return new Tup(((V)(x_2945)), y_2946, ((V)(z_2947)));
return default;
}, 2, "", true);
fac_2907 = Fn((V _arrowThis2960, int _argc2952, V n_2958, V w_2959, V _a2956, V _a2957, V[] _rest2953) => {
double a_2961 = 0;
if (!(Truthy(w_2959))) {
return ((V)((((-ToNum(GetI(n_2958, 0))) * syb_1091) + (ToNum(GetI(n_2958, 2)) * cyb_1090))));
}
a_2961 = (yb_1084 + (dyw_2905 * ToNum(w_2959)));
return ((V)((((-ToNum(GetI(n_2958, 0))) * FdLibm.Sin(a_2961)) + (ToNum(GetI(n_2958, 2)) * FdLibm.Cos(a_2961)))));
return default;
}, 2, "", true);
p2s_2908 = Fn((V _arrowThis2969, int _argc2962, V q_2968, V _a2965, V _a2966, V _a2967, V[] _rest2963) => {
return ((V)(JsStrBuf.Begin().N(H423(ToNum(GetI(q_2968, 0)))).S(" ").N(H423(ToNum(GetI(q_2968, 1)))).End()));
}, 1, "", true);
if (!(Truthy(GetC(K_2895, "GW", ref _ic1155[1468])))) {
SetC(K_2895, "GW", InvokeC(GetC(K_2895, "G", ref _ic1155[1469]), "map", ref _mc1388[208], Fn((V _arrowThis2977, int _argc2970, V row_2976, V _a2973, V _a2974, V _a2975, V[] _rest2971) => {
MC[] _mc2978 = _mc;
return InvokeC(row_2976, "map", ref _mc2978[207], hw_2904);
}, 1, "", true)), ref _ic1155[1470]);
InvokeC(GetC(K_2895, "sp", ref _ic1155[1478]), "forEach", ref _mc1388[209], Fn((V _arrowThis2986, int _argc2979, V s_2985, V _a2982, V _a2983, V _a2984, V[] _rest2980) => {
IC[] _ic2987 = _ic;
SetC(s_2985, "hw", Call(hw_2904, V.Undef, Arr(((V)((ToNum(Add(GetI(GetC(s_2985, "b1", ref _ic2987[1471]), 0), GetI(GetC(s_2985, "b2", ref _ic2987[1472]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2985, "b1", ref _ic2987[1473]), 1), GetI(GetC(s_2985, "b2", ref _ic2987[1474]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2985, "b1", ref _ic2987[1475]), 2), GetI(GetC(s_2985, "b2", ref _ic2987[1476]), 2))) / 2D))))), ref _ic2987[1477]);
return default;
}, 1, "", true));
}
W2_2909 = FnTup((V _arrowThis2996, int _argc2988, V X_2994, V Y_2995, V _a2992, V _a2993, V[] _rest2989) => {
double w_2997 = 0;
V a_2998 = default;
Tup b_2999 = default;
w_2997 = H417(((ToNum(NY_1083) - ToNum(Y_2995)) / 12D));
if ((w_2997 <= 0D)) {
return CallT(glob_1107, V.Undef, X_2994, Y_2995);
}
a_2998 = Call(headT_1113, V.Undef, X_2994, Y_2995);
if ((w_2997 >= 1D)) {
return Tup.Of(a_2998);
}
b_2999 = CallT(glob_1107, V.Undef, X_2994, Y_2995);
return new Tup(Add(b_2999.Get(0), ((V)(((ToNum(GetI(a_2998, 0)) - ToNum(b_2999.Get(0))) * w_2997)))), Add(b_2999.Get(1), ((V)(((ToNum(GetI(a_2998, 1)) - ToNum(b_2999.Get(1))) * w_2997)))));
return default;
}, 2, "", true);
surf_2910 = Fn((V _arrowThis3008, int _argc3000, V X_3006, V Y_3007, V _a3004, V _a3005, V[] _rest3001) => {
double a_3009 = 0;
double b_3010 = 0;
a_3009 = ((1D - Pow(((ToNum(X_3006) - ToNum(HX_1075)) / ToNum(SR_1078)), 2D)) - Pow(((ToNum(Y_3007) - ToNum(HY_1076)) / ToNum(SRY_1080)), 2D));
b_3010 = ((1D - Pow(((ToNum(X_3006) - ToNum(BX0_2899)) / ToNum(BW0_2901)), 2D)) - Pow(((ToNum(Y_3007) - ToNum(BY0_2900)) / ToNum(BH0_2902)), 2D));
return ((V)(Max(((a_3009 > 0D) ? (ToNum(SR_1078) * System.Math.Sqrt(a_3009)) : (-1000000000D)), ((b_3010 > 0D) ? (BZ_2903 * System.Math.Sqrt(b_3010)) : (-1000000000D)))));
return default;
}, 2, "", true);
S_2911 = InvokeC(GetC(K_2895, "G", ref _ic1155[1480]), "map", ref _mc1388[211], Fn((V _arrowThis3019, int _argc3011, V row_3017, V j_3018, V _a3015, V _a3016, V[] _rest3012) => {
MC[] _mc3031 = _mc;
return InvokeC(row_3017, "map", ref _mc3031[210], Fn((V _arrowThis3028, int _argc3020, V p_3026, V i_3027, V _a3024, V _a3025, V[] _rest3021) => {
IC[] _ic3030 = _ic;
V q_3029 = default;
q_3029 = Call(rot_2906, V.Undef, p_3026, GetK(GetK(GetC(K_2895, "GW", ref _ic3030[1479]), j_3018), i_3027));
return Lit(ref _sh[24], _ln[24], q_3029, Call(W2_2909, V.Undef, GetI(q_3029, 0), GetI(q_3029, 1)));
return default;
}, 2, "", true));
}, 2, "", true));
na_2912 = GetLen(GetC(K_2895, "A", ref _ic1155[1481]));
dB_2913 = JsStrBuf.Local("");
dF_2914 = JsStrBuf.Local("");
{
double j_3032 = 0;
j_3032 = 0D;
while (true) {
if (!((j_3032 < (ToNum(GetLen(GetC(K_2895, "B", ref _ic1155[1482]))) - 1D)))) break;
{
double i_3034 = 0;
i_3034 = 0D;
while (true) {
if (!(Lt(((V)(i_3034)), na_2912))) break;
double i2_3036 = 0;
V c_3037 = default;
V w_3038 = default;
double ar_3039 = 0;
V d_3040 = default;
i2_3036 = ((i_3034 + 1D) % ToNum(na_2912));
c_3037 = Arr(GetIdx(GetIdx(S_2911, j_3032), i_3034), GetIdx(GetIdx(S_2911, j_3032), i2_3036), GetIdx(GetIdx(S_2911, (j_3032 + 1D)), i2_3036), GetIdx(GetIdx(S_2911, (j_3032 + 1D)), i_3034));
w_3038 = InvokeC(c_3037, "map", ref _mc1388[212], Fn((V _arrowThis3048, int _argc3041, V o_3047, V _a3044, V _a3045, V _a3046, V[] _rest3042) => {
IC[] _ic3049 = _ic;
return GetC(o_3047, "w", ref _ic3049[1483]);
}, 1, "", true));
ar_3039 = 0D;
{
double k_3050 = 0;
k_3050 = 0D;
while (true) {
if (!((k_3050 < 4D))) break;
V a_3052 = default;
V b_3053 = default;
a_3052 = GetIdx(w_3038, k_3050);
b_3053 = GetIdx(w_3038, ((k_3050 + 1D) % 4D));
ar_3039 = (ar_3039 + ((ToNum(GetI(a_3052, 0)) * ToNum(GetI(b_3053, 1))) - (ToNum(GetI(b_3053, 0)) * ToNum(GetI(a_3052, 1)))));
k_3050++;
}
}
if ((ar_3039 < 0D)) {
InvokeC(w_3038, "reverse", ref _mc1388[213]);
}
d_3040 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_3038, "map", ref _mc1388[214], p2s_2908), "join", ref _mc1388[215], ((V)(" L")))).S("Z").End()));
dB_2913.V(d_3040);
if (GtN(Call(fac_2907, V.Undef, GetIdx(GetIdx(GetC(K_2895, "QN", ref _ic1155[1484]), j_3032), i_3034), ((V)((ToNum(Add(GetIdx(GetIdx(GetC(K_2895, "GW", ref _ic1155[1485]), j_3032), i_3034), GetIdx(GetIdx(GetC(K_2895, "GW", ref _ic1155[1486]), (j_3032 + 1D)), ((i_3034 + 1D) % ToNum(na_2912))))) / 2D)))), 0.02)) {
double mx_3054 = 0;
double my_3055 = 0;
double mz_3056 = 0;
mx_3054 = (ToNum(Add(GetI(GetC(GetI(c_3037, 0), "q", ref _ic1155[1487]), 0), GetI(GetC(GetI(c_3037, 2), "q", ref _ic1155[1488]), 0))) / 2D);
my_3055 = (ToNum(Add(GetI(GetC(GetI(c_3037, 0), "q", ref _ic1155[1489]), 1), GetI(GetC(GetI(c_3037, 2), "q", ref _ic1155[1490]), 1))) / 2D);
mz_3056 = (ToNum(Add(Add(Add(GetI(GetC(GetI(c_3037, 0), "q", ref _ic1155[1491]), 2), GetI(GetC(GetI(c_3037, 1), "q", ref _ic1155[1492]), 2)), GetI(GetC(GetI(c_3037, 2), "q", ref _ic1155[1493]), 2)), GetI(GetC(GetI(c_3037, 3), "q", ref _ic1155[1494]), 2))) / 4D);
if ((mz_3056 > (ToNum(Call(surf_2910, V.Undef, ((V)(mx_3054)), ((V)(my_3055)))) - 1.5))) {
dF_2914.V(d_3040);
}
}
i_3034++;
}
}
j_3032++;
}
}
LS_2915 = Arr(Arr(), Arr(), Arr());
InvokeC(GetC(K_2895, "sp", ref _ic1155[1513]), "forEach", ref _mc1388[218], Fn((V _arrowThis3064, int _argc3057, V s_3063, V _a3060, V _a3061, V _a3062, V[] _rest3058) => {
MC[] _mc3093 = _mc;
IC[] _ic3083 = _ic;
V bc_3065 = default;
V t3_3066 = default;
Tup q1_3067 = default;
Tup q2_3068 = default;
Tup qt_3069 = default;
V f_3070 = default;
double k_3071 = 0;
double wob_3072 = 0;
V A1_3073 = default;
V A2_3074 = default;
Tup At_3075 = default;
double tx_3076 = 0;
double ty_3077 = 0;
V tl_3078 = default;
V Tp_3079 = default;
double vis_3080 = 0;
Tup qc_3081 = default;
V front_3082 = default;
bc_3065 = Arr(((V)((ToNum(Add(GetI(GetC(s_3063, "b1", ref _ic3083[1495]), 0), GetI(GetC(s_3063, "b2", ref _ic3083[1496]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_3063, "b1", ref _ic3083[1497]), 1), GetI(GetC(s_3063, "b2", ref _ic3083[1498]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_3063, "b1", ref _ic3083[1499]), 2), GetI(GetC(s_3063, "b2", ref _ic3083[1500]), 2))) / 2D))));
t3_3066 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc3093[216], Fn((V _arrowThis3091, int _argc3084, V k_3090, V _a3087, V _a3088, V _a3089, V[] _rest3085) => {
IC[] _ic3092 = _ic;
return Add(GetK(bc_3065, k_3090), ((V)(((ToNum(GetK(GetC(s_3063, "t", ref _ic3092[1501]), k_3090)) - ToNum(GetK(bc_3065, k_3090))) * grow_2898))));
}, 1, "", true));
q1_3067 = CallT(rot_2906, V.Undef, GetC(s_3063, "b1", ref _ic3083[1502]), GetC(s_3063, "hw", ref _ic3083[1503]));
q2_3068 = CallT(rot_2906, V.Undef, GetC(s_3063, "b2", ref _ic3083[1504]), GetC(s_3063, "hw", ref _ic3083[1505]));
qt_3069 = CallT(rot_2906, V.Undef, t3_3066, GetC(s_3063, "hw", ref _ic3083[1506]));
f_3070 = Call(fac_2907, V.Undef, GetC(s_3063, "n", ref _ic3083[1507]), GetC(s_3063, "hw", ref _ic3083[1508]));
k_3071 = (ToNum(GetC(s_3063, "len", ref _ic3083[1509])) / 10D);
wob_3072 = ((FdLibm.Sin(((ToNum(now_1069) / 520D) + (ToNum(GetC(s_3063, "i", ref _ic3083[1510])) * 1.7))) * 0.25) * k_3071);
A1_3073 = Call(W2_2909, V.Undef, q1_3067.Get(0), q1_3067.Get(1));
A2_3074 = Call(W2_2909, V.Undef, q2_3068.Get(0), q2_3068.Get(1));
At_3075 = CallT(W2_2909, V.Undef, qt_3069.Get(0), qt_3069.Get(1));
{
double mx_3094 = 0;
double my_3095 = 0;
double ax_3096 = 0;
double ay_3097 = 0;
V al_3098 = default;
double px_3099 = 0;
double py_3100 = 0;
double hx_3101 = 0;
double hy_3102 = 0;
double dp_3103 = 0;
double need_3104 = 0;
mx_3094 = (ToNum(Add(GetI(A1_3073, 0), GetI(A2_3074, 0))) / 2D);
my_3095 = (ToNum(Add(GetI(A1_3073, 1), GetI(A2_3074, 1))) / 2D);
ax_3096 = (ToNum(At_3075.Get(0)) - mx_3094);
ay_3097 = (ToNum(At_3075.Get(1)) - my_3095);
al_3098 = (((V)(Hypot(ax_3096, ay_3097))) is var _t3105 && Truthy(_t3105) ? _t3105 : ((V)(1D)));
px_3099 = ((-ay_3097) / ToNum(al_3098));
py_3100 = (ax_3096 / ToNum(al_3098));
hx_3101 = ((ToNum(GetI(A2_3074, 0)) - ToNum(GetI(A1_3073, 0))) / 2D);
hy_3102 = ((ToNum(GetI(A2_3074, 1)) - ToNum(GetI(A1_3073, 1))) / 2D);
dp_3103 = ((hx_3101 * px_3099) + (hy_3102 * py_3100));
need_3104 = ((ToNum(GetC(s_3063, "w", ref _ic3083[1511])) * 0.8) - System.Math.Abs(dp_3103));
if ((need_3104 > 0D)) {
double sg_3106 = 0;
double nx_3107 = 0;
double ny_3108 = 0;
sg_3106 = ((dp_3103 < 0D) ? (-1D) : 1D);
nx_3107 = (hx_3101 + ((px_3099 * need_3104) * sg_3106));
ny_3108 = (hy_3102 + ((py_3100 * need_3104) * sg_3106));
A1_3073 = Arr(((V)((mx_3094 - nx_3107))), ((V)((my_3095 - ny_3108))));
A2_3074 = Arr(((V)((mx_3094 + nx_3107))), ((V)((my_3095 + ny_3108))));
}
}
tx_3076 = (ToNum(GetI(A2_3074, 0)) - ToNum(GetI(A1_3073, 0)));
ty_3077 = (ToNum(GetI(A2_3074, 1)) - ToNum(GetI(A1_3073, 1)));
tl_3078 = (((V)(Hypot(tx_3076, ty_3077))) is var _t3109 && Truthy(_t3109) ? _t3109 : ((V)(1D)));
Tp_3079 = Arr(Add(Add(At_3075.Get(0), ((V)(((ToNum(ed_2896) * 0.35) * k_3071)))), ((V)(((tx_3076 / ToNum(tl_3078)) * wob_3072)))), ((V)(((ToNum(At_3075.Get(1)) - ((ToNum(ld_2897) * 0.3) * k_3071)) + ((ty_3077 / ToNum(tl_3078)) * wob_3072)))));
vis_3080 = (System.Math.Abs((((ToNum(GetI(Tp_3079, 0)) - ToNum(GetI(A1_3073, 0))) * ty_3077) - ((ToNum(GetI(Tp_3079, 1)) - ToNum(GetI(A1_3073, 1))) * tx_3076))) / (ToNum(tl_3078) * Max(1D, (ToNum(GetC(s_3063, "len", ref _ic3083[1512])) * grow_2898))));
qc_3081 = new Tup(((V)((ToNum(Add(q1_3067.Get(0), q2_3068.Get(0))) / 2D))), ((V)((ToNum(Add(q1_3067.Get(1), q2_3068.Get(1))) / 2D))), ((V)((ToNum(Add(q1_3067.Get(2), q2_3068.Get(2))) / 2D))));
front_3082 = ((GtN(f_3070, 0.1) && GtN(qc_3081.Get(2), (ToNum(Call(surf_2910, V.Undef, qc_3081.Get(0), qc_3081.Get(1))) - 1.5))) ? V.True : V.False);
PushC(GetIdx(LS_2915, (Truthy(front_3082) ? 2D : (LtN(f_3070, (-0.01)) ? 0D : 1D))), ref _mc3093[217], Arr(((V)((ToNum(Add(qc_3081.Get(2), qt_3069.Get(2))) / 2D))), ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2908, V.Undef, A1_3073)).S(" L").V(Call(p2s_2908, V.Undef, Tp_3079)).S(" L").V(Call(p2s_2908, V.Undef, A2_3074)).End())), ((V)(H423(H417((vis_3080 * 3D)))))));
return default;
}, 1, "", true));
put_2916 = Fn((V _arrowThis3118, int _argc3110, V pool_3116, V list_3117, V _a3114, V _a3115, V[] _rest3111) => {
MC[] _mc3128 = _mc;
InvokeC(list_3117, "sort", ref _mc3128[219], Fn((V _arrowThis3127, int _argc3119, V a_3125, V b_3126, V _a3123, V _a3124, V[] _rest3120) => {
return ((V)((ToNum(GetI(a_3125, 0)) - ToNum(GetI(b_3126, 0)))));
}, 2, "", true));
InvokeC(pool_3116, "forEach", ref _mc3128[220], Fn((V _arrowThis3137, int _argc3129, V el_3135, V i_3136, V _a3133, V _a3134, V[] _rest3130) => {
IC[] _ic3141 = _ic;
V v_3138 = default;
V d_3139 = default;
V o_3140 = default;
v_3138 = GetK(list_3117, i_3136);
d_3139 = (Truthy(v_3138) ? GetI(v_3138, 1) : ((V)("")));
o_3140 = (Truthy(v_3138) ? GetI(v_3138, 2) : ((V)(1D)));
if (!SEq(GetC(el_3135, "_d", ref _ic3141[1514]), d_3139)) {
SetC(el_3135, "_d", d_3139, ref _ic3141[1515]);
Call(set_1129, V.Undef, el_3135, ((V)("d")), d_3139);
}
if (!SEq(GetC(el_3135, "_o", ref _ic3141[1516]), o_3140)) {
SetC(el_3135, "_o", o_3140, ref _ic3141[1517]);
Call(set_1129, V.Undef, el_3135, ((V)("stroke-opacity")), o_3140);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2916, V.Undef, GetC(GetC(E_1072, "hog", ref _ic1155[1518]), "pre", ref _ic1155[1519]), GetI(LS_2915, 0));
Call(put_2916, V.Undef, GetC(GetC(E_1072, "hog", ref _ic1155[1520]), "post", ref _ic1155[1521]), GetI(LS_2915, 1));
Call(put_2916, V.Undef, GetC(GetC(E_1072, "hog", ref _ic1155[1522]), "fs", ref _ic1155[1523]), GetI(LS_2915, 2));
Call(set_1129, V.Undef, GetC(GetC(E_1072, "hog", ref _ic1155[1524]), "domeB", ref _ic1155[1525]), ((V)("d")), ((V)(dB_2913.Str)));
Call(set_1129, V.Undef, GetC(GetC(E_1072, "hog", ref _ic1155[1526]), "domeF", ref _ic1155[1527]), ((V)("d")), ((V)(dF_2914.Str)));
} else {
if (Truthy((GetC(E_1072, "mane", ref _ic1155[1528]) is var _t3142 && !Truthy(_t3142) ? _t3142 : GetC(R_1071, "spk", ref _ic1155[1529])))) {
V K_3143 = default;
V cx0_3144 = default;
V cy0_3145 = default;
double grow_3146 = 0;
V tris_3147 = default;
double cY_3148 = 0;
double sY_3149 = 0;
V rot_3150 = default;
V pth_3151 = default;
K_3143 = GetC(R_1071, "spk", ref _ic1155[1530]);
{ V _t3152 = GetC(K_3143, "C", ref _ic1155[1531]);
{ V _t3153 = ListOf(_t3152);
{ V _t3154 = GetIdx(_t3153, 0D);
cx0_3144 = _t3154; }
{ V _t3155 = GetIdx(_t3153, 1D);
cy0_3145 = _t3155; }
} }
grow_3146 = (1D + (H419(ToNum(GetC(P_1068, "wide", ref _ic1155[1532])), 0D, 1D) * 0.12));
tris_3147 = Arr();
cY_3148 = FdLibm.Cos(yh_1085);
sY_3149 = FdLibm.Sin(yh_1085);
rot_3150 = FnTup((V _arrowThis3163, int _argc3156, V v_3162, V _a3159, V _a3160, V _a3161, V[] _rest3157) => {
double x1_3164 = 0;
double z0_3165 = 0;
x1_3164 = ((ToNum(GetI(v_3162, 0)) * cY_3148) + (ToNum(GetI(v_3162, 2)) * sY_3149));
z0_3165 = (((-ToNum(GetI(v_3162, 0))) * sY_3149) + (ToNum(GetI(v_3162, 2)) * cY_3148));
return new Tup(((V)(x1_3164)), ((V)(((ToNum(GetI(v_3162, 1)) * cp_1094) - (z0_3165 * sp_1095)))), ((V)(((ToNum(GetI(v_3162, 1)) * sp_1095) + (z0_3165 * cp_1094)))));
return default;
}, 1, "", true);
{
foreach (V _k3166 in new JsIter(GetC(K_3143, "list", ref _ic1155[1533]))) {
V q_3167 = default;
q_3167 = _k3166;
double sT_3168 = 0;
double ct2_3169 = 0;
double st2_3170 = 0;
Tup d_3171 = default;
Tup tg_3172 = default;
V pr_3173 = default;
sT_3168 = FdLibm.Sin(ToNum(GetC(q_3167, "th", ref _ic1155[1534])));
ct2_3169 = FdLibm.Cos(ToNum(GetC(q_3167, "t", ref _ic1155[1535])));
st2_3170 = FdLibm.Sin(ToNum(GetC(q_3167, "t", ref _ic1155[1536])));
d_3171 = CallT(rot_3150, V.Undef, Arr(((V)((sT_3168 * ct2_3169))), ((V)((sT_3168 * st2_3170))), ((V)((-FdLibm.Cos(ToNum(GetC(q_3167, "th", ref _ic1155[1537]))))))));
tg_3172 = CallT(rot_3150, V.Undef, (Truthy(GetC(q_3167, "th", ref _ic1155[1538])) ? Arr(((V)((-st2_3170))), ((V)(ct2_3169)), ((V)(0D))) : Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))));
pr_3173 = FnTup((V _arrowThis3182, int _argc3174, V rr_3180, V ww_3181, V _a3178, V _a3179, V[] _rest3175) => {
return CallT(headT_1113, V.Undef, Add(Add(cx0_3144, ((V)((ToNum(d_3171.Get(0)) * ToNum(rr_3180))))), ((V)((ToNum(tg_3172.Get(0)) * ToNum(ww_3181))))), Add(Add(cy0_3145, ((V)((ToNum(d_3171.Get(1)) * ToNum(rr_3180))))), ((V)((ToNum(tg_3172.Get(1)) * ToNum(ww_3181))))));
}, 2, "", true);
PushC(tris_3147, ref _mc1388[221], Arr(d_3171.Get(2), Call(pr_3173, V.Undef, ((V)((ToNum(GetC(K_3143, "rb", ref _ic1155[1539])) * 0.9))), GetC(K_3143, "w", ref _ic1155[1540])), Call(pr_3173, V.Undef, ((V)((ToNum(GetC(K_3143, "rt", ref _ic1155[1541])) * grow_3146))), ((V)(0D))), Call(pr_3173, V.Undef, ((V)((ToNum(GetC(K_3143, "rb", ref _ic1155[1542])) * 0.9))), ((V)((-ToNum(GetC(K_3143, "w", ref _ic1155[1543]))))))));
}
}
InvokeC(tris_3147, "sort", ref _mc1388[222], Fn((V _arrowThis3191, int _argc3183, V a_3189, V b_3190, V _a3187, V _a3188, V[] _rest3184) => {
return ((V)((ToNum(GetI(a_3189, 0)) - ToNum(GetI(b_3190, 0)))));
}, 2, "", true));
pth_3151 = Fn((V _arrowThis3199, int _argc3192, V L_3198, V _a3195, V _a3196, V _a3197, V[] _rest3193) => {
MC[] _mc3216 = _mc;
return InvokeC(InvokeC(L_3198, "map", ref _mc3216[223], Fn((V _arrowThis3215, int _argc3200, V _a3202, V _a3203, V _a3204, V _a3205, V[] _rest3201) => {
V z_3208 = default;
V a_3210 = default;
V b_3212 = default;
V c_3214 = default;
{ V _t3206 = ListOf(_a3202);
{ V _t3207 = GetIdx(_t3206, 0D);
z_3208 = _t3207; }
{ V _t3209 = GetIdx(_t3206, 1D);
a_3210 = _t3209; }
{ V _t3211 = GetIdx(_t3206, 2D);
b_3212 = _t3211; }
{ V _t3213 = GetIdx(_t3206, 3D);
c_3214 = _t3213; }
}
return ((V)(JsStrBuf.Begin().S("M").N(H423(ToNum(GetI(a_3210, 0)))).S(" ").N(H423(ToNum(GetI(a_3210, 1)))).S(" L").N(H423(ToNum(GetI(b_3212, 0)))).S(" ").N(H423(ToNum(GetI(b_3212, 1)))).S(" L").N(H423(ToNum(GetI(c_3214, 0)))).S(" ").N(H423(ToNum(GetI(c_3214, 1)))).S("Z").End()));
}, 1, "", true)), "join", ref _mc3216[224], ((V)(" ")));
}, 1, "", true);
Call(set_1129, V.Undef, GetC(E_1072, "mane", ref _ic1155[1544]), ((V)("d")), Call(pth_3151, V.Undef, InvokeC(tris_3147, "filter", ref _mc1388[225], Fn((V _arrowThis3224, int _argc3217, V t_3223, V _a3220, V _a3221, V _a3222, V[] _rest3218) => {
return (LtN(GetI(t_3223, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
if (Truthy(GetC(E_1072, "maneF", ref _ic1155[1545]))) {
Call(set_1129, V.Undef, GetC(E_1072, "maneF", ref _ic1155[1546]), ((V)("d")), Call(pth_3151, V.Undef, InvokeC(tris_3147, "filter", ref _mc1388[226], Fn((V _arrowThis3232, int _argc3225, V t_3231, V _a3228, V _a3229, V _a3230, V[] _rest3226) => {
return (GeN(GetI(t_3231, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
}
} else {
if (Truthy(GetC(E_1072, "mane", ref _ic1155[1547]))) {
double k_3233 = 0;
double rp_3234 = 0;
double tt_3235 = 0;
V HC_3236 = default;
V T_3237 = default;
k_3233 = ((1D + (H419(ToNum(GetC(P_1068, "wide", ref _ic1155[1548])), 0D, 1D) * 0.1)) + (Max(0D, sq_1101) * 0.05));
rp_3234 = (0.025 + (H419(ToNum(GetC(P_1068, "wide", ref _ic1155[1549])), 0D, 1D) * 0.05));
tt_3235 = (ToNum(now_1069) / 260D);
HC_3236 = (GetC(GetC(D_1070, "mane", ref _ic1155[1550]), "c", ref _ic1155[1551]) is var _t3238 && Truthy(_t3238) ? _t3238 : Arr(HX_1075, HY_1076));
T_3237 = (SEqS(GetC(GetC(D_1070, "mane", ref _ic1155[1552]), "mode", ref _ic1155[1553]), "body") ? glob_1107 : headT_1113);
Call(set_1129, V.Undef, GetC(E_1072, "mane", ref _ic1155[1554]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "mane", ref _ic1155[1555]), FnTup((V _arrowThis3247, int _argc3239, V x_3245, V y_3246, V _a3243, V _a3244, V[] _rest3240) => {
IC[] _ic3252 = _ic;
double dx_3248 = 0;
double dy_3249 = 0;
double th_3250 = 0;
double m_3251 = 0;
dx_3248 = (ToNum(x_3245) - ToNum(GetI(HC_3236, 0)));
dy_3249 = (ToNum(y_3246) - ToNum(GetI(HC_3236, 1)));
th_3250 = FdLibm.Atan2(dy_3249, dx_3248);
m_3251 = (k_3233 * (1D + ((rp_3234 * H419(ToNum(GetC(P_1068, "wide", ref _ic3252[1556])), 0D, 1D)) * FdLibm.Sin((th_3250 * 7D)))));
return CallT(T_3237, V.Undef, Add(GetI(HC_3236, 0), ((V)((dx_3248 * m_3251)))), Add(GetI(HC_3236, 1), ((V)((dy_3249 * m_3251)))));
return default;
}, 2, "", true)));
}
}
}
}
InvokeC((GetC(E_1072, "hx", ref _ic1155[1558]) is var _t3263 && Truthy(_t3263) ? _t3263 : Arr()), "forEach", ref _mc1388[227], Fn((V _arrowThis3261, int _argc3253, V el_3259, V i_3260, V _a3257, V _a3258, V[] _rest3254) => {
IC[] _ic3262 = _ic;
return Call(set_1129, V.Undef, el_3259, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1071, "hx", ref _ic3262[1557]), i_3260), wrapF_1119));
}, 2, "", true));
if (Truthy(GetLen(GetC(E_1072, "crown", ref _ic1155[1559])))) {
double ang_3264 = 0;
V bx_3265 = default;
V by_3266 = default;
double c_3267 = 0;
double sn_3268 = 0;
ang_3264 = (((((ToNum(GetC(P_1068, "earR", ref _ic1155[1560])) - ToNum(GetC(P_1068, "earL", ref _ic1155[1561]))) * 0.25) - (ToNum((GetC(I_1067, "ed", ref _ic1155[1562]) is var _t3269 && Truthy(_t3269) ? _t3269 : ((V)(0D)))) * 2.5)) + (ToNum(GetC(P_1068, "htilt", ref _ic1155[1563])) * 0.3)) * D2R_11);
{ V _t3270 = GetC(D_1070, "crownBase", ref _ic1155[1564]);
{ V _t3271 = ListOf(_t3270);
{ V _t3272 = GetIdx(_t3271, 0D);
bx_3265 = _t3272; }
{ V _t3273 = GetIdx(_t3271, 1D);
by_3266 = _t3273; }
} }
c_3267 = FdLibm.Cos(ang_3264);
sn_3268 = FdLibm.Sin(ang_3264);
InvokeC(GetC(E_1072, "crown", ref _ic1155[1569]), "forEach", ref _mc1388[228], Fn((V _arrowThis3282, int _argc3274, V el_3280, V i_3281, V _a3278, V _a3279, V[] _rest3275) => {
IC[] _ic3283 = _ic;
return Call(set_1129, V.Undef, el_3280, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1071, "crown", ref _ic3283[1565]), i_3281), FnTup((V _arrowThis3292, int _argc3284, V x_3290, V y_3291, V _a3288, V _a3289, V[] _rest3285) => {
IC[] _ic3295 = _ic;
double vx_3293 = 0;
double vy_3294 = 0;
vx_3293 = (ToNum(x_3290) - ToNum(bx_3265));
vy_3294 = (ToNum(y_3291) - ToNum(by_3266));
return CallT(sph_1115, V.Undef, ((V)((ToNum(Add(bx_3265, ((V)((vx_3293 * c_3267))))) - (vy_3294 * sn_3268)))), Add(Add(Add(Add(by_3266, ((V)((vx_3293 * sn_3268)))), ((V)((vy_3294 * c_3267)))), ((V)((Min(0D, sq_1101) * 2D)))), (GetC(D_1070, "crownDy", ref _ic3295[1566]) is var _t3296 && Truthy(_t3296) ? _t3296 : ((V)(0D)))), (!GetC(D_1070, "crownZ", ref _ic3295[1568]).IsNullish ? GetC(D_1070, "crownZ", ref _ic3295[1567]) : ((V)((-3D)))));
return default;
}, 2, "", true)));
}, 2, "", true));
}
if (Truthy(GetLen(GetC(E_1072, "pup", ref _ic1155[1570])))) {
V pcx_3297 = default;
V pcy_3298 = default;
V pr_3299 = default;
V BX_3300 = default;
V BY_3301 = default;
V BW_3302 = default;
V BH_3303 = default;
double t_3304 = 0;
double pdt_3305 = 0;
double pj_3306 = 0;
double fb_3307 = 0;
double td_3308 = 0;
double tl_3309 = 0;
double ca_3310 = 0;
double sa_3311 = 0;
double sq_3312 = 0;
double bl_3313 = 0;
{ V _t3314 = (GetC(D_1070, "pupC", ref _ic1155[1571]) is var _t3315 && Truthy(_t3315) ? _t3315 : Arr(((V)(50D)), ((V)(71D)), ((V)(11D))));
{ V _t3316 = ListOf(_t3314);
{ V _t3317 = GetIdx(_t3316, 0D);
pcx_3297 = _t3317; }
{ V _t3318 = GetIdx(_t3316, 1D);
pcy_3298 = _t3318; }
{ V _t3319 = GetIdx(_t3316, 2D);
pr_3299 = _t3319; }
} }
{ V _t3320 = GetC(D_1070, "body", ref _ic1155[1572]);
{ V _t3321 = ListOf(_t3320);
{ V _t3322 = GetIdx(_t3321, 0D);
BX_3300 = _t3322; }
{ V _t3323 = GetIdx(_t3321, 1D);
BY_3301 = _t3323; }
{ V _t3324 = GetIdx(_t3321, 2D);
BW_3302 = _t3324; }
{ V _t3325 = GetIdx(_t3321, 3D);
BH_3303 = _t3325; }
} }
t_3304 = (ToNum(now_1069) / 1000D);
pdt_3305 = (Truthy(GetC(I_1067, "pjT", ref _ic1155[1574])) ? Min(0.05, ((ToNum(now_1069) - ToNum(GetC(I_1067, "pjT", ref _ic1155[1573]))) / 1000D)) : 0.016);
SetC(I_1067, "pjT", now_1069, ref _ic1155[1575]);
SetC(I_1067, "pj", Add((GetC(I_1067, "pj", ref _ic1155[1576]) is var _t3326 && Truthy(_t3326) ? _t3326 : ((V)(0D))), ((V)((((Truthy(InvokeC(NewRegExp(RX4, "dance", ""), "test", ref _mc1388[229], GetC(GetC(I_1067, "cur", ref _ic1155[1577]), "name", ref _ic1155[1578]))) ? 1D : 0D) - ToNum((GetC(I_1067, "pj", ref _ic1155[1579]) is var _t3327 && Truthy(_t3327) ? _t3327 : ((V)(0D))))) * Min(1D, (pdt_3305 * 5D)))))), ref _ic1155[1580]);
pj_3306 = H417(ToNum(GetC(I_1067, "pj", ref _ic1155[1581])));
fb_3307 = (ToNum(Add(pcy_3298, pr_3299)) - 1D);
td_3308 = ((((FdLibm.Sin((t_3304 * 1.3)) * 6D) * (1D - pj_3306)) + ((FdLibm.Sin(((t_3304 * System.Math.PI) * 2D)) * 9D) * pj_3306)) + (H419(ToNum((GetC(I_1067, "ed", ref _ic1155[1582]) is var _t3328 && Truthy(_t3328) ? _t3328 : ((V)(0D)))), (-4D), 4D) * 2D));
tl_3309 = (td_3308 * D2R_11);
ca_3310 = FdLibm.Cos(tl_3309);
sa_3311 = FdLibm.Sin(tl_3309);
sq_3312 = ((((FdLibm.Sin((t_3304 * 2.6)) * 0.03) * (1D - pj_3306)) - ((H419(ToNum((GetC(P_1068, "sq", ref _ic1155[1583]) is var _t3329 && Truthy(_t3329) ? _t3329 : ((V)(0D)))), (-0.3), 0.3) * 0.7) * pj_3306)) + (H419(ToNum((GetC(I_1067, "ld", ref _ic1155[1584]) is var _t3330 && Truthy(_t3330) ? _t3330 : ((V)(0D)))), (-6D), 6D) * 0.008));
bl_3313 = (((ToNum(now_1069) % 3400D) < 150D) ? 0.12 : 1D);
InvokeC(GetC(E_1072, "pup", ref _ic1155[1615]), "forEach", ref _mc1388[230], Fn((V _arrowThis3339, int _argc3331, V el_3337, V i_3338, V _a3335, V _a3336, V[] _rest3332) => {
IC[] _ic3345 = _ic;
V h_3340 = default;
double ea_3341 = 0;
double ec_3342 = 0;
double es_3343 = 0;
double cs_3344 = 0;
h_3340 = GetK(GetC(D_1070, "pup", ref _ic3345[1585]), i_3338);
ea_3341 = (Truthy(GetC(h_3340, "ear", ref _ic3345[1588])) ? ((((-ToNum(GetI(GetC(h_3340, "ear", ref _ic3345[1586]), 2))) * (((5D + ((FdLibm.Sin(((t_3304 * 2.6) - 0.9)) * 5D) * (1D - pj_3306))) + ((System.Math.Abs(FdLibm.Sin((((t_3304 * System.Math.PI) * 2D) - 0.6))) * 16D) * pj_3306)) + (H419(ToNum((GetC(I_1067, "ld", ref _ic3345[1587]) is var _t3346 && Truthy(_t3346) ? _t3346 : ((V)(0D)))), (-6D), 6D) * 1.2))) * D2R_11) - ((td_3308 * 0.5) * D2R_11)) : 0D);
ec_3342 = FdLibm.Cos(ea_3341);
es_3343 = FdLibm.Sin(ea_3341);
cs_3344 = (Truthy(GetC(h_3340, "cheek", ref _ic3345[1589])) ? (1D + (pj_3306 * 0.18)) : 1D);
if (Truthy((((GetC(h_3340, "shine", ref _ic3345[1590]) is var _t3347 && Truthy(_t3347) ? _t3347 : GetC(h_3340, "mouthLine", ref _ic3345[1591])) is var _t3348 && Truthy(_t3348) ? _t3348 : GetC(h_3340, "joy", ref _ic3345[1592])) is var _t3349 && Truthy(_t3349) ? _t3349 : GetC(h_3340, "cheek", ref _ic3345[1593])))) {
Call(set_1129, V.Undef, el_3337, ((V)("opacity")), ((V)(H423((Truthy(GetC(h_3340, "joy", ref _ic3345[1597])) ? pj_3306 : (Truthy(GetC(h_3340, "cheek", ref _ic3345[1596])) ? Min(1D, ToNum(Add((GetC(h_3340, "op", ref _ic3345[1594]) is var _t3350 && Truthy(_t3350) ? _t3350 : ((V)(1D))), ((V)((pj_3306 * 0.4)))))) : (ToNum((GetC(h_3340, "op", ref _ic3345[1595]) is var _t3351 && Truthy(_t3351) ? _t3351 : ((V)(1D)))) * (1D - pj_3306))))))));
}
Call(set_1129, V.Undef, el_3337, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1071, "pup", ref _ic3345[1598]), i_3338), FnTup((V _arrowThis3360, int _argc3352, V x_3358, V y_3359, V _a3356, V _a3357, V[] _rest3353) => {
IC[] _ic3370 = _ic;
double u0_3361 = 0;
double v0_3362 = 0;
double zp_3363 = 0;
double p_3364 = 0;
double q_3365 = 0;
double dx_3366 = 0;
double v_3367 = 0;
double wc_3368 = 0;
double zb_3369 = 0;
if (Truthy(GetC(h_3340, "eye", ref _ic3370[1599]))) {
double dy_3371 = 0;
dy_3371 = (ToNum(y_3359) - ToNum(GetI(GetC(h_3340, "eye", ref _ic3370[1600]), 1)));
y_3359 = ((V)(((ToNum(GetI(GetC(h_3340, "eye", ref _ic3370[1601]), 1)) - (pj_3306 * 0.5)) + (dy_3371 * ((dy_3371 > 0D) ? (bl_3313 * (1D - (1.75 * pj_3306))) : bl_3313)))));
}
if (Truthy(GetC(h_3340, "joy", ref _ic3370[1602]))) {
y_3359 = Add(GetI(GetC(h_3340, "joy", ref _ic3370[1603]), 1), ((V)(((ToNum(y_3359) - ToNum(GetI(GetC(h_3340, "joy", ref _ic3370[1604]), 1))) * Max(0.05, pj_3306)))));
}
if (Truthy(GetC(h_3340, "cheek", ref _ic3370[1605]))) {
x_3358 = Add(GetI(GetC(h_3340, "cheek", ref _ic3370[1606]), 0), ((V)(((ToNum(x_3358) - ToNum(GetI(GetC(h_3340, "cheek", ref _ic3370[1607]), 0))) * cs_3344))));
y_3359 = Add(GetI(GetC(h_3340, "cheek", ref _ic3370[1608]), 1), ((V)(((ToNum(y_3359) - ToNum(GetI(GetC(h_3340, "cheek", ref _ic3370[1609]), 1))) * cs_3344))));
}
if (Truthy(GetC(h_3340, "ear", ref _ic3370[1610]))) {
double p_3372 = 0;
double q_3373 = 0;
p_3372 = (ToNum(x_3358) - ToNum(GetI(GetC(h_3340, "ear", ref _ic3370[1611]), 0)));
q_3373 = (ToNum(y_3359) - ToNum(GetI(GetC(h_3340, "ear", ref _ic3370[1612]), 1)));
x_3358 = ((V)((ToNum(Add(GetI(GetC(h_3340, "ear", ref _ic3370[1613]), 0), ((V)((p_3372 * ec_3342))))) - (q_3373 * es_3343))));
y_3359 = Add(Add(GetI(GetC(h_3340, "ear", ref _ic3370[1614]), 1), ((V)((p_3372 * es_3343)))), ((V)((q_3373 * ec_3342))));
}
u0_3361 = (ToNum(x_3358) - ToNum(pcx_3297));
v0_3362 = (ToNum(y_3359) - ToNum(pcy_3298));
zp_3363 = ((System.Math.Sqrt(Max(0D, (1D - (((u0_3361 * u0_3361) + (v0_3362 * v0_3362)) / (ToNum(pr_3299) * ToNum(pr_3299)))))) * ToNum(pr_3299)) * 0.5);
x_3358 = Add(pcx_3297, ((V)((u0_3361 * (1D - (sq_3312 * 0.5))))));
y_3359 = ((V)((fb_3307 + ((ToNum(y_3359) - fb_3307) * (1D + sq_3312)))));
p_3364 = (ToNum(x_3358) - ToNum(pcx_3297));
q_3365 = (ToNum(y_3359) - fb_3307);
x_3358 = ((V)((ToNum(Add(pcx_3297, ((V)((p_3364 * ca_3310))))) - (q_3365 * sa_3311))));
y_3359 = ((V)(((fb_3307 + (p_3364 * sa_3311)) + (q_3365 * ca_3310))));
dx_3366 = (ToNum(x_3358) - ToNum(BX_3300));
v_3367 = H419(((ToNum(y_3359) - ToNum(BY_3301)) / ToNum(BH_3303)), (-1D), 1D);
wc_3368 = (ToNum(BW_3302) * System.Math.Sqrt((1D - ((v_3367 * v_3367) * 0.36))));
zb_3369 = System.Math.Sqrt(Max(0D, ((wc_3368 * wc_3368) - (dx_3366 * dx_3366))));
return CallT(glob_1107, V.Undef, Add(Add(BX_3300, ((V)((dx_3366 * cyb_1090)))), ((V)(((zb_3369 + zp_3363) * syb_1091)))), y_3359);
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
Call(set_1129, V.Undef, GetC(GetC(I_1067, "pg", ref _ic1155[1616]), "pup", ref _ic1155[1617]), ((V)("opacity")), ((V)(H423(H417(((cyb_1090 + 0.15) / 0.35))))));
}
if (Truthy(GetC(E_1072, "cr", ref _ic1155[1618]))) {
V C_3374 = default;
V Q_3375 = default;
double N_3376 = 0;
V W_3377 = default;
V ty_3378 = default;
V keys2_3379 = default;
V RB_3380 = default;
V rS_3381 = default;
V pt_3382 = default;
V dep_3383 = default;
V P2_3384 = default;
V hx_3385 = default;
V cD_3386 = default;
V cB_3387 = default;
V cL_3388 = default;
V mix_3389 = default;
V vis_3390 = default;
double k0_3391 = 0;
V run_3392 = default;
V line_3393 = default;
Call(set_1129, V.Undef, GetI(GetC(GetC(E_1072, "cr", ref _ic1155[1619]), "mk", ref _ic1155[1620]), 0), ((V)("d")), InvokeC(GetC(E_1072, "body", ref _ic1155[1621]), "getAttribute", ref _mc1388[231], ((V)("d"))));
Call(set_1129, V.Undef, GetI(GetC(GetC(E_1072, "cr", ref _ic1155[1622]), "mk", ref _ic1155[1623]), 1), ((V)("d")), skD_1132);
C_3374 = GetC(GetC(D_1070, "collar", ref _ic1155[1624]), "ring", ref _ic1155[1625]);
Q_3375 = GetC(E_1072, "cr", ref _ic1155[1626]);
N_3376 = 48D;
W_3377 = GetC(C_3374, "w", ref _ic1155[1627]);
ty_3378 = Fn((V _arrowThis3401, int _argc3394, V t_3400, V _a3397, V _a3398, V _a3399, V[] _rest3395) => {
IC[] _ic3403 = _ic;
double c_3402 = 0;
c_3402 = FdLibm.Cos(ToNum(t_3400));
return Add(GetC(C_3374, "ys", ref _ic3403[1628]), ((V)(((ToNum(((c_3402 >= 0D) ? GetC(C_3374, "af", ref _ic3403[1629]) : GetC(C_3374, "ab", ref _ic3403[1630]))) * c_3402) * c_3402))));
return default;
}, 1, "", true);
keys2_3379 = keys_1135;
SetC(keys2_3379, "collar", ((V)(1.5)), ref _ic1155[1631]);
RB_3380 = GetC(D_1070, "body", ref _ic1155[1632]);
rS_3381 = Fn((V _arrowThis3411, int _argc3404, V y_3410, V _a3407, V _a3408, V _a3409, V[] _rest3405) => {
IC[] _ic3414 = _ic;
double a_3412 = 0;
double b_3413 = 0;
a_3412 = ((ToNum(y_3410) - ToNum(HY_1076)) / ToNum(SRY_1080));
b_3413 = ((ToNum(y_3410) - ToNum(GetI(RB_3380, 1))) / ToNum(GetI(RB_3380, 3)));
return Add(((V)(Max((((a_3412 * a_3412) < 1D) ? (ToNum(SR_1078) * System.Math.Sqrt((1D - (a_3412 * a_3412)))) : 0D), (((b_3413 * b_3413) < 1D) ? (ToNum(GetI(RB_3380, 2)) * System.Math.Sqrt((1D - (b_3413 * b_3413)))) : 0D)))), (GetC(C_3374, "pad", ref _ic3414[1633]) is var _t3415 && Truthy(_t3415) ? _t3415 : ((V)(0.25))));
return default;
}, 1, "", true);
pt_3382 = FnTup((V _arrowThis3424, int _argc3416, V t_3422, V dy_3423, V _a3420, V _a3421, V[] _rest3417) => {
V y_3425 = default;
V r_3426 = default;
y_3425 = Add(Call(ty_3378, V.Undef, t_3422), dy_3423);
r_3426 = Call(rS_3381, V.Undef, y_3425);
return CallT(byw_1127, V.Undef, ((V)((50D + (ToNum(r_3426) * FdLibm.Sin(ToNum(t_3422)))))), y_3425, ((V)((ToNum(r_3426) * FdLibm.Cos(ToNum(t_3422))))));
return default;
}, 2, "", true);
dep_3383 = Fn((V _arrowThis3434, int _argc3427, V t_3433, V _a3430, V _a3431, V _a3432, V[] _rest3428) => {
IC[] _ic3435 = _ic;
return ((V)(((((-ToNum(GetC(C_3374, "rx", ref _ic3435[1634]))) * FdLibm.Sin(ToNum(t_3433))) * syb_1091) + ((ToNum(GetC(C_3374, "rz", ref _ic3435[1635])) * FdLibm.Cos(ToNum(t_3433))) * cyb_1090))));
}, 1, "", true);
P2_3384 = Fn((V _arrowThis3443, int _argc3436, V q_3442, V _a3439, V _a3440, V _a3441, V[] _rest3437) => {
return ((V)(JsStrBuf.Begin().N(H423(ToNum(GetI(q_3442, 0)))).S(" ").N(H423(ToNum(GetI(q_3442, 1)))).End()));
}, 1, "", true);
hx_3385 = FnTup((V _arrowThis3451, int _argc3444, V c_3450, V _a3447, V _a3448, V _a3449, V[] _rest3445) => {
MC[] _mc3452 = _mc;
return new Tup(((V)(ParseInt(InvokeC(c_3450, "slice", ref _mc3452[232], ((V)(1D)), ((V)(3D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3450, "slice", ref _mc3452[233], ((V)(3D)), ((V)(5D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3450, "slice", ref _mc3452[234], ((V)(5D)), ((V)(7D))), ((V)(16D))))));
}, 1, "", true);
cD_3386 = Call(hx_3385, V.Undef, GetC(C_3374, "dark", ref _ic1155[1636]));
cB_3387 = Call(hx_3385, V.Undef, GetC(GetC(D_1070, "collar", ref _ic1155[1637]), "fill", ref _ic1155[1638]));
cL_3388 = Call(hx_3385, V.Undef, GetC(C_3374, "light", ref _ic1155[1639]));
mix_3389 = Fn((V _arrowThis3462, int _argc3453, V a_3459, V b_3460, V f_3461, V _a3458, V[] _rest3454) => {
MC[] _mc3472 = _mc;
return InvokeC(a_3459, "map", ref _mc3472[235], Fn((V _arrowThis3471, int _argc3463, V v_3469, V i_3470, V _a3467, V _a3468, V[] _rest3464) => {
return ((V)(Round(ToNum(Add(v_3469, ((V)(((ToNum(GetK(b_3460, i_3470)) - ToNum(v_3469)) * ToNum(f_3461)))))))));
}, 2, "", true));
}, 3, "", true);
vis_3390 = Arr();
{
double i_3473 = 0;
i_3473 = 0D;
while (true) {
if (!((i_3473 < N_3376))) break;
double t0_3475 = 0;
double t1_3476 = 0;
double tm_3477 = 0;
V seg_3478 = default;
double nx_3479 = 0;
double nz_3480 = 0;
double lam_3481 = 0;
V col_3482 = default;
V cs_3483 = default;
t0_3475 = ((i_3473 / N_3376) * TAU_12);
t1_3476 = (((i_3473 + 1D) / N_3376) * TAU_12);
tm_3477 = ((t0_3475 + t1_3476) / 2D);
seg_3478 = GetIdx(GetC(Q_3375, "segs", ref _ic1155[1640]), i_3473);
if (LeN(Call(dep_3383, V.Undef, ((V)(tm_3477))), 0D)) {
InvokeC(seg_3478, "setAttribute", ref _mc1388[236], ((V)("d")), ((V)("")));
goto _cont3474;
}
PushC(vis_3390, ref _mc1388[237], ((V)(i_3473)));
nx_3479 = ((FdLibm.Sin(tm_3477) * cyb_1090) + (FdLibm.Cos(tm_3477) * syb_1091));
nz_3480 = (((-FdLibm.Sin(tm_3477)) * syb_1091) + (FdLibm.Cos(tm_3477) * cyb_1090));
lam_3481 = H419(((((-0.42) * nx_3479) + (0.9 * nz_3480)) / 0.993), 0D, 1D);
col_3482 = ((lam_3481 < 0.6) ? Call(mix_3389, V.Undef, cD_3386, cB_3387, ((V)((lam_3481 / 0.6)))) : Call(mix_3389, V.Undef, cB_3387, cL_3388, ((V)((((lam_3481 - 0.6) / 0.4) * 0.45)))));
cs_3483 = ((V)(JsStrBuf.Begin().S("rgb(").V(InvokeC(col_3482, "join", ref _mc1388[238], ((V)(",")))).S(")").End()));
Call(set_1129, V.Undef, seg_3478, ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3382, V.Undef, ((V)(t0_3475)), ((V)(0D))), Call(pt_3382, V.Undef, ((V)(t1_3476)), ((V)(0D))), Call(pt_3382, V.Undef, ((V)(t1_3476)), W_3377), Call(pt_3382, V.Undef, ((V)(t0_3475)), W_3377)), "map", ref _mc1388[239], P2_3384), "join", ref _mc1388[240], ((V)("L")))).S("Z").End())));
Call(set_1129, V.Undef, seg_3478, ((V)("fill")), cs_3483);
Call(set_1129, V.Undef, seg_3478, ((V)("stroke")), cs_3483);
_cont3474: ;
i_3473++;
}
}
k0_3391 = 0D;
{
double j_3484 = 0;
j_3484 = 0D;
while (true) {
if (!(Lt(((V)(j_3484)), GetLen(vis_3390)))) break;
if (!SEqN(GetIdx(vis_3390, ((ToNum(Add(((V)(j_3484)), GetLen(vis_3390))) - 1D) % ToNum(GetLen(vis_3390)))), ((ToNum(Add(GetIdx(vis_3390, j_3484), ((V)(N_3376)))) - 1D) % N_3376))) {
k0_3391 = j_3484;
break;
}
j_3484++;
}
}
run_3392 = InvokeC(InvokeC(vis_3390, "slice", ref _mc1388[242], ((V)(k0_3391))), "concat", ref _mc1388[243], InvokeC(vis_3390, "slice", ref _mc1388[241], ((V)(0D)), ((V)(k0_3391))));
line_3393 = Fn((V _arrowThis3493, int _argc3486, V dy_3492, V _a3489, V _a3490, V _a3491, V[] _rest3487) => {
MC[] _mc3502 = _mc;
return ((V)((Truthy(GetLen(run_3392)) ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(run_3392, "map", ref _mc3502[244], Fn((V _arrowThis3501, int _argc3494, V i_3500, V _a3497, V _a3498, V _a3499, V[] _rest3495) => {
return Call(P2_3384, V.Undef, Call(pt_3382, V.Undef, ((V)(((ToNum(i_3500) / N_3376) * TAU_12))), dy_3492));
}, 1, "", true)), "concat", ref _mc3502[245], Arr(Call(P2_3384, V.Undef, Call(pt_3382, V.Undef, ((V)(((ToNum(Add(GetIdx(run_3392, (ToNum(GetLen(run_3392)) - 1D)), ((V)(1D)))) / N_3376) * TAU_12))), dy_3492)))), "join", ref _mc3502[246], ((V)("L")))).End() : "")));
}, 1, "", true);
Call(set_1129, V.Undef, GetC(Q_3375, "sh", ref _ic1155[1641]), ((V)("d")), Call(line_3393, V.Undef, Add(W_3377, ((V)(0.7)))));
Call(set_1129, V.Undef, GetC(Q_3375, "hl", ref _ic1155[1642]), ((V)("d")), Call(line_3393, V.Undef, ((V)(0.45))));
Call(set_1129, V.Undef, GetC(Q_3375, "lo", ref _ic1155[1643]), ((V)("d")), Call(line_3393, V.Undef, ((V)((ToNum(W_3377) - 0.35)))));
Call(set_1129, V.Undef, GetC(Q_3375, "st", ref _ic1155[1644]), ((V)("d")), Call(line_3393, V.Undef, ((V)((ToNum(W_3377) * 0.5)))));
{
V db_3503 = default;
double o_3504 = 0;
double d1_3505 = 0;
double d2_3506 = 0;
V Bq_3507 = default;
db_3503 = Call(dep_3383, V.Undef, ((V)(System.Math.PI)));
o_3504 = H417(((ToNum(db_3503) - 5D) / 5D));
d1_3505 = (2.4 / ToNum(GetC(C_3374, "rz", ref _ic1155[1645])));
d2_3506 = (1.25 / ToNum(GetC(C_3374, "rz", ref _ic1155[1646])));
Bq_3507 = Fn((V _arrowThis3517, int _argc3508, V a_3514, V y0_3515, V y1_3516, V _a3513, V[] _rest3509) => {
MC[] _mc3518 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3382, V.Undef, ((V)((System.Math.PI - ToNum(a_3514)))), y0_3515), Call(pt_3382, V.Undef, Add(((V)(System.Math.PI)), a_3514), y0_3515), Call(pt_3382, V.Undef, Add(((V)(System.Math.PI)), a_3514), y1_3516), Call(pt_3382, V.Undef, ((V)((System.Math.PI - ToNum(a_3514)))), y1_3516)), "map", ref _mc3518[247], P2_3384), "join", ref _mc3518[248], ((V)("L")))).S("Z").End()));
}, 3, "", true);
if ((o_3504 > 0.01)) {
Call(set_1129, V.Undef, GetC(Q_3375, "bk", ref _ic1155[1647]), ((V)("d")), Call(Bq_3507, V.Undef, ((V)(d1_3505)), ((V)((-0.9))), Add(W_3377, ((V)(0.9)))));
Call(set_1129, V.Undef, GetC(Q_3375, "bki", ref _ic1155[1648]), ((V)("d")), Call(Bq_3507, V.Undef, ((V)(d2_3506)), ((V)(0.25)), ((V)((ToNum(W_3377) - 0.25)))));
Call(set_1129, V.Undef, GetC(Q_3375, "bkp", ref _ic1155[1649]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(P2_3384, V.Undef, Call(pt_3382, V.Undef, ((V)((System.Math.PI - d2_3506))), ((V)((ToNum(W_3377) / 2D)))))).S("L").V(Call(P2_3384, V.Undef, Call(pt_3382, V.Undef, ((V)((System.Math.PI + (d1_3505 * 0.15)))), ((V)((ToNum(W_3377) / 2D)))))).End())));
} else {
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1388[249], Fn((V _arrowThis3526, int _argc3519, V k_3525, V _a3522, V _a3523, V _a3524, V[] _rest3520) => {
return Call(set_1129, V.Undef, GetK(Q_3375, k_3525), ((V)("d")), ((V)("")));
}, 1, "", true));
}
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1388[250], Fn((V _arrowThis3534, int _argc3527, V k_3533, V _a3530, V _a3531, V _a3532, V[] _rest3528) => {
return Call(set_1129, V.Undef, GetK(Q_3375, k_3533), ((V)("opacity")), ((V)(H423(o_3504))));
}, 1, "", true));
}
{
V T_3535 = default;
Tup A_3536 = default;
V df_3537 = default;
double o_3538 = 0;
V G2_3539 = default;
double dt_3540 = 0;
double vx_3541 = 0;
double vy_3542 = 0;
double ax_3543 = 0;
double ay_3544 = 0;
V Lh_3545 = default;
double g_3546 = 0;
V a_3547 = default;
Tup rc_3548 = default;
V tc_3549 = default;
double fx_3550 = 0;
V rot_3551 = default;
T_3535 = GetC(D_1070, "tag", ref _ic1155[1650]);
A_3536 = CallT(pt_3382, V.Undef, ((V)(0D)), Add(W_3377, ((V)(0.2))));
df_3537 = Call(dep_3383, V.Undef, ((V)(0D)));
o_3538 = H417(((cyb_1090 + 0.06) / 0.16));
G2_3539 = (GetC(I_1067, "tgp", ref _ic1155[1651]) is var _t3552 && Truthy(_t3552) ? _t3552 : SetC(I_1067, "tgp", Lit(ref _sh[25], _ln[25], ((V)(0D)), ((V)(0D)), A_3536.Get(0), A_3536.Get(1), ((V)(0D)), ((V)(0D)), now_1069), ref _ic1155[1652]));
dt_3540 = H419(((ToNum(now_1069) - ToNum(GetC(G2_3539, "t", ref _ic1155[1653]))) / 1000D), 0.001, 0.05);
vx_3541 = ((ToNum(A_3536.Get(0)) - ToNum(GetC(G2_3539, "x", ref _ic1155[1654]))) / dt_3540);
vy_3542 = ((ToNum(A_3536.Get(1)) - ToNum(GetC(G2_3539, "y", ref _ic1155[1655]))) / dt_3540);
ax_3543 = H419(((vx_3541 - ToNum(GetC(G2_3539, "vx", ref _ic1155[1656]))) / dt_3540), (-4000D), 4000D);
ay_3544 = H419(((vy_3542 - ToNum(GetC(G2_3539, "vy", ref _ic1155[1657]))) / dt_3540), (-4000D), 4000D);
Lh_3545 = Add(GetC(T_3535, "r", ref _ic1155[1658]), ((V)(1.7)));
g_3546 = 700D;
OpSetC(G2_3539, "v", 0, ((V)(((((((-(g_3546 - ay_3544)) / ToNum(Lh_3545)) * FdLibm.Sin(ToNum(GetC(G2_3539, "a", ref _ic1155[1659])))) - ((ax_3543 / ToNum(Lh_3545)) * FdLibm.Cos(ToNum(GetC(G2_3539, "a", ref _ic1155[1660]))))) - (3.2 * ToNum(GetC(G2_3539, "v", ref _ic1155[1661])))) * dt_3540))), ref _ic1155[1662]);
SetC(G2_3539, "a", ((V)(H419(ToNum(Add(GetC(G2_3539, "a", ref _ic1155[1663]), ((V)((ToNum(GetC(G2_3539, "v", ref _ic1155[1664])) * dt_3540))))), (-0.95), 0.95))), ref _ic1155[1665]);
SetC(G2_3539, "x", A_3536.Get(0), ref _ic1155[1666]);
SetC(G2_3539, "y", A_3536.Get(1), ref _ic1155[1667]);
SetC(G2_3539, "vx", ((V)(vx_3541)), ref _ic1155[1668]);
SetC(G2_3539, "vy", ((V)(vy_3542)), ref _ic1155[1669]);
SetC(G2_3539, "t", now_1069, ref _ic1155[1670]);
a_3547 = Add(GetC(G2_3539, "a", ref _ic1155[1671]), ((V)((FdLibm.Sin((ToNum(now_1069) / 900D)) * 0.035))));
rc_3548 = new Tup(Add(A_3536.Get(0), ((V)((FdLibm.Sin(ToNum(a_3547)) * 1.1)))), Add(A_3536.Get(1), ((V)((FdLibm.Cos(ToNum(a_3547)) * 1.1)))));
tc_3549 = Arr(Add(A_3536.Get(0), ((V)((FdLibm.Sin(ToNum(a_3547)) * ToNum(Lh_3545))))), Add(A_3536.Get(1), ((V)((FdLibm.Cos(ToNum(a_3547)) * ToNum(Lh_3545))))));
fx_3550 = (0.22 + (0.78 * System.Math.Abs(cyb_1090)));
rot_3551 = ((V)(JsStrBuf.Begin().S("rotate(").N(H423(((-ToNum(a_3547)) / D2R_11))).S(" ").V(InvokeC(Call(P2_3384, V.Undef, tc_3549), "replace", ref _mc1388[251], ((V)(" ")), ((V)(" ")))).S(")").End()));
Call(set_1129, V.Undef, GetC(Q_3375, "rg", ref _ic1155[1672]), ((V)("cx")), ((V)(H423(ToNum(rc_3548.Get(0))))));
Call(set_1129, V.Undef, GetC(Q_3375, "rg", ref _ic1155[1673]), ((V)("cy")), ((V)(H423(ToNum(rc_3548.Get(1))))));
Call(set_1129, V.Undef, GetC(Q_3375, "rg", ref _ic1155[1674]), ((V)("rx")), ((V)(H423((1.05 * fx_3550)))));
Call(set_1129, V.Undef, GetC(Q_3375, "rg", ref _ic1155[1675]), ((V)("ry")), ((V)(1.05)));
InvokeC(Arr(Arr(GetC(Q_3375, "tg", ref _ic1155[1678]), ((V)(1D))), Arr(GetC(Q_3375, "ti", ref _ic1155[1679]), ((V)(0.62)))), "forEach", ref _mc1388[252], Fn((V _arrowThis3564, int _argc3553, V _a3555, V _a3556, V _a3557, V _a3558, V[] _rest3554) => {
IC[] _ic3565 = _ic;
V e_3561 = default;
V k_3563 = default;
{ V _t3559 = ListOf(_a3555);
{ V _t3560 = GetIdx(_t3559, 0D);
e_3561 = _t3560; }
{ V _t3562 = GetIdx(_t3559, 1D);
k_3563 = _t3562; }
}
Call(set_1129, V.Undef, e_3561, ((V)("cx")), ((V)(H423(ToNum(GetI(tc_3549, 0))))));
Call(set_1129, V.Undef, e_3561, ((V)("cy")), ((V)(H423(ToNum(GetI(tc_3549, 1))))));
Call(set_1129, V.Undef, e_3561, ((V)("rx")), ((V)(H423(((ToNum(GetC(T_3535, "r", ref _ic3565[1676])) * ToNum(k_3563)) * fx_3550)))));
Call(set_1129, V.Undef, e_3561, ((V)("ry")), ((V)(H423((ToNum(GetC(T_3535, "r", ref _ic3565[1677])) * ToNum(k_3563))))));
Call(set_1129, V.Undef, e_3561, ((V)("transform")), rot_3551);
return default;
}, 1, "", true));
Call(set_1129, V.Undef, GetC(Q_3375, "gl", ref _ic1155[1680]), ((V)("cx")), ((V)(H423((ToNum(GetI(tc_3549, 0)) - ((ToNum(GetC(T_3535, "r", ref _ic1155[1681])) * 0.38) * fx_3550))))));
Call(set_1129, V.Undef, GetC(Q_3375, "gl", ref _ic1155[1682]), ((V)("cy")), ((V)(H423((ToNum(GetI(tc_3549, 1)) - (ToNum(GetC(T_3535, "r", ref _ic1155[1683])) * 0.42))))));
Call(set_1129, V.Undef, GetC(Q_3375, "gl", ref _ic1155[1684]), ((V)("rx")), ((V)(H423(((ToNum(GetC(T_3535, "r", ref _ic1155[1685])) * 0.3) * fx_3550)))));
Call(set_1129, V.Undef, GetC(Q_3375, "gl", ref _ic1155[1686]), ((V)("ry")), ((V)(H423((ToNum(GetC(T_3535, "r", ref _ic1155[1687])) * 0.2)))));
Call(set_1129, V.Undef, GetC(Q_3375, "gl", ref _ic1155[1688]), ((V)("transform")), rot_3551);
InvokeC(Arr(GetC(Q_3375, "rg", ref _ic1155[1689]), GetC(Q_3375, "tg", ref _ic1155[1690]), GetC(Q_3375, "ti", ref _ic1155[1691])), "forEach", ref _mc1388[253], Fn((V _arrowThis3573, int _argc3566, V e_3572, V _a3569, V _a3570, V _a3571, V[] _rest3567) => {
return Call(set_1129, V.Undef, e_3572, ((V)("opacity")), ((V)(H423(o_3538))));
}, 1, "", true));
Call(set_1129, V.Undef, GetC(Q_3375, "gl", ref _ic1155[1692]), ((V)("opacity")), ((V)(H423((o_3538 * 0.75)))));
}
}
if (Truthy(GetC(E_1072, "collar", ref _ic1155[1693]))) {
if (Truthy(GetC(GetC(D_1070, "collar", ref _ic1155[1694]), "head", ref _ic1155[1695]))) {
V T_3574 = default;
double fa_3575 = 0;
double ca_3576 = 0;
double sa_3577 = 0;
double fl_3578 = 0;
T_3574 = (GetC(D_1070, "tag", ref _ic1155[1696]) is var _t3579 && Truthy(_t3579) ? _t3579 : Lit(ref _sh[26], _ln[26], ((V)(50D)), ((V)(66D))));
fa_3575 = (((((((-ToNum((GetC(I_1067, "ed", ref _ic1155[1697]) is var _t3580 && Truthy(_t3580) ? _t3580 : ((V)(0D))))) * 4D) + (ToNum(GetC(P_1068, "lean", ref _ic1155[1698])) * 1.5)) + (ToNum(GetC(P_1068, "htilt", ref _ic1155[1699])) * 0.4)) - (ToNum((GetC(I_1067, "ld", ref _ic1155[1700]) is var _t3581 && Truthy(_t3581) ? _t3581 : ((V)(0D)))) * 1.2)) + (FdLibm.Sin((ToNum(now_1069) / 520D)) * 2D)) * D2R_11);
ca_3576 = FdLibm.Cos(fa_3575);
sa_3577 = FdLibm.Sin(fa_3575);
fl_3578 = ((1D + (FdLibm.Sin((ToNum(now_1069) / 430D)) * 0.05)) + (H419(ToNum((GetC(I_1067, "ld", ref _ic1155[1701]) is var _t3582 && Truthy(_t3582) ? _t3582 : ((V)(0D)))), (-10D), 10D) * 0.012));
Call(set_1129, V.Undef, GetC(E_1072, "collar", ref _ic1155[1702]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "collar", ref _ic1155[1703]), FnTup((V _arrowThis3591, int _argc3583, V x_3589, V y_3590, V _a3587, V _a3588, V[] _rest3584) => {
IC[] _ic3594 = _ic;
double u_3592 = 0;
double v_3593 = 0;
u_3592 = ((ToNum(x_3589) - ToNum(GetC(T_3574, "x", ref _ic3594[1704]))) * fl_3578);
v_3593 = (ToNum(y_3590) - ToNum(GetC(T_3574, "y", ref _ic3594[1705])));
return CallT(face_1117, V.Undef, ((V)((ToNum(Add(GetC(T_3574, "x", ref _ic3594[1706]), ((V)((u_3592 * ca_3576))))) - (v_3593 * sa_3577)))), Add(Add(GetC(T_3574, "y", ref _ic3594[1707]), ((V)((u_3592 * sa_3577)))), ((V)((v_3593 * ca_3576)))));
return default;
}, 2, "", true)));
Call(set_1129, V.Undef, GetC(E_1072, "collar", ref _ic1155[1708]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1121, V.Undef, GetC(T_3574, "x", ref _ic1155[1709]), GetC(T_3574, "y", ref _ic1155[1710])))))));
} else {
if (Truthy(GetC(GetC(D_1070, "collar", ref _ic1155[1711]), "body", ref _ic1155[1712]))) {
V T_3595 = default;
V cz_3596 = default;
double fa_3597 = 0;
double ca_3598 = 0;
double sa_3599 = 0;
double fl_3600 = 0;
T_3595 = GetC(D_1070, "tag", ref _ic1155[1713]);
cz_3596 = (GetC(GetC(D_1070, "collar", ref _ic1155[1714]), "z", ref _ic1155[1715]) is var _t3601 && Truthy(_t3601) ? _t3601 : ((V)(14D)));
fa_3597 = ((((FdLibm.Sin((ToNum(now_1069) / 520D)) * 3D) + (ToNum(GetC(P_1068, "lean", ref _ic1155[1716])) * 1.5)) - (ToNum((GetC(I_1067, "ld", ref _ic1155[1717]) is var _t3602 && Truthy(_t3602) ? _t3602 : ((V)(0D)))) * 1.2)) * D2R_11);
ca_3598 = FdLibm.Cos(fa_3597);
sa_3599 = FdLibm.Sin(fa_3597);
fl_3600 = (1D + (FdLibm.Sin((ToNum(now_1069) / 430D)) * 0.05));
Call(set_1129, V.Undef, GetC(E_1072, "collar", ref _ic1155[1718]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "collar", ref _ic1155[1719]), FnTup((V _arrowThis3611, int _argc3603, V x_3609, V y_3610, V _a3607, V _a3608, V[] _rest3604) => {
IC[] _ic3614 = _ic;
double u_3612 = 0;
double v_3613 = 0;
u_3612 = ((ToNum(x_3609) - ToNum(GetC(T_3595, "x", ref _ic3614[1720]))) * fl_3600);
v_3613 = (ToNum(y_3610) - ToNum(GetC(T_3595, "y", ref _ic3614[1721])));
return CallT(byw_1127, V.Undef, ((V)((ToNum(Add(GetC(T_3595, "x", ref _ic3614[1722]), ((V)((u_3612 * ca_3598))))) - (v_3613 * sa_3599)))), Add(Add(GetC(T_3595, "y", ref _ic3614[1723]), ((V)((u_3612 * sa_3599)))), ((V)((v_3613 * ca_3598)))), cz_3596);
return default;
}, 2, "", true)));
Call(set_1129, V.Undef, GetC(E_1072, "collar", ref _ic1155[1724]), ((V)("opacity")), ((V)(H423(H417((ToNum(Call(bywZ_1128, V.Undef, GetC(T_3595, "x", ref _ic1155[1725]), cz_3596)) / 4D))))));
} else {
Call(set_1129, V.Undef, GetC(E_1072, "collar", ref _ic1155[1726]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "collar", ref _ic1155[1727]), glob_1107));
}
}
}
if (Truthy((GetC(E_1072, "tag", ref _ic1155[1728]) is var _t3615 && !Truthy(_t3615) ? _t3615 : GetC(GetC(D_1070, "collar", ref _ic1155[1729]), "head", ref _ic1155[1730])))) {
V T_3616 = default;
T_3616 = GetC(D_1070, "tag", ref _ic1155[1731]);
Call(set_1129, V.Undef, GetC(E_1072, "tag", ref _ic1155[1732]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, GetC(T_3616, "x", ref _ic1155[1733]), GetC(T_3616, "y", ref _ic1155[1734]), GetC(T_3616, "r", ref _ic1155[1735]), GetC(T_3616, "r", ref _ic1155[1736]), ((V)(0D)), ((V)(8D))), face_1117));
Call(set_1129, V.Undef, GetC(E_1072, "tag", ref _ic1155[1737]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1121, V.Undef, GetC(T_3616, "x", ref _ic1155[1738]), GetC(T_3616, "y", ref _ic1155[1739])))))));
} else {
if (Truthy((GetC(E_1072, "tag", ref _ic1155[1740]) is var _t3617 && !Truthy(_t3617) ? _t3617 : GetC(GetC(D_1070, "collar", ref _ic1155[1741]), "body", ref _ic1155[1742])))) {
V T_3618 = default;
V cz_3619 = default;
T_3618 = GetC(D_1070, "tag", ref _ic1155[1743]);
cz_3619 = Add((GetC(GetC(D_1070, "collar", ref _ic1155[1744]), "z", ref _ic1155[1745]) is var _t3620 && Truthy(_t3620) ? _t3620 : ((V)(14D))), ((V)(0.5)));
Call(set_1129, V.Undef, GetC(E_1072, "tag", ref _ic1155[1746]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, GetC(T_3618, "x", ref _ic1155[1747]), GetC(T_3618, "y", ref _ic1155[1748]), GetC(T_3618, "r", ref _ic1155[1749]), GetC(T_3618, "r", ref _ic1155[1750]), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis3629, int _argc3621, V x_3627, V y_3628, V _a3625, V _a3626, V[] _rest3622) => {
return CallT(byw_1127, V.Undef, x_3627, y_3628, cz_3619);
}, 2, "", true)));
Call(set_1129, V.Undef, GetC(E_1072, "tag", ref _ic1155[1751]), ((V)("opacity")), ((V)(H423(H417((ToNum(Call(bywZ_1128, V.Undef, GetC(T_3618, "x", ref _ic1155[1752]), cz_3619)) / 4D))))));
} else {
if (Truthy(GetC(E_1072, "tag", ref _ic1155[1753]))) {
V T_3630 = default;
double sw_3631 = 0;
double cz_3632 = 0;
V tx_3633 = default;
V ty_3634 = default;
double X_3635 = 0;
T_3630 = GetC(D_1070, "tag", ref _ic1155[1754]);
sw_3631 = ((((((-ToNum((GetC(I_1067, "ed", ref _ic1155[1755]) is var _t3636 && Truthy(_t3636) ? _t3636 : ((V)(0D))))) * 6D) + (FdLibm.Sin((ToNum(now_1069) / 360D)) * 4D)) + (ToNum(GetC(P_1068, "lean", ref _ic1155[1756])) * 2D)) - (ToNum((GetC(I_1067, "ld", ref _ic1155[1757]) is var _t3637 && Truthy(_t3637) ? _t3637 : ((V)(0D)))) * 1.5)) * D2R_11);
cz_3632 = 13D;
tx_3633 = Add(GetC(T_3630, "x", ref _ic1155[1758]), ((V)(((FdLibm.Sin(sw_3631) * ToNum(GetC(T_3630, "r", ref _ic1155[1759]))) * 1.2))));
ty_3634 = Add(GetC(T_3630, "y", ref _ic1155[1760]), ((V)(((FdLibm.Cos(sw_3631) - 1D) * ToNum(GetC(T_3630, "r", ref _ic1155[1761]))))));
X_3635 = ((50D + ((ToNum(tx_3633) - 50D) * cyb_1090)) + (cz_3632 * syb_1091));
Call(set_1129, V.Undef, GetC(E_1072, "tag", ref _ic1155[1762]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, ((V)(X_3635)), ty_3634, ((V)((ToNum(GetC(T_3630, "r", ref _ic1155[1763])) * (0.75 + (0.25 * System.Math.Abs(cyb_1090)))))), GetC(T_3630, "r", ref _ic1155[1764]), ((V)(0D)), ((V)(8D))), glob_1107));
Call(set_1129, V.Undef, GetC(E_1072, "tag", ref _ic1155[1765]), ((V)("opacity")), ((V)(H423(H417(((((-(ToNum(tx_3633) - 50D)) * syb_1091) + (cz_3632 * cyb_1090)) / 4D))))));
}
}
}
SetC(I_1067, "topW", Call(headT_1113, V.Undef, ((V)(50D)), GetC(D_1070, "top", ref _ic1155[1766])), ref _ic1155[1767]);
SetC(GetC(I_1067, "W", ref _ic1155[1769]), "head", GetC(I_1067, "topW", ref _ic1155[1768]), ref _ic1155[1770]);
gl_1152 = Max(0D, ToNum(GetC(P_1068, "lift", ref _ic1155[1771])));
Call(set_1129, V.Undef, GetC(I_1067, "shadow", ref _ic1155[1772]), ((V)("cx")), ((V)(H423(ToNum(Add(Add(((V)(50D)), GetC(P_1068, "x", ref _ic1155[1773])), ((V)((ToNum(GetC(P_1068, "lean", ref _ic1155[1774])) * 0.15)))))))));
Call(set_1129, V.Undef, GetC(I_1067, "shadow", ref _ic1155[1775]), ((V)("cy")), ((V)(H423(ToNum(Add(G_1073, ((V)(0.6))))))));
Call(set_1129, V.Undef, GetC(I_1067, "shadow", ref _ic1155[1776]), ((V)("rx")), ((V)(H423(((25D * (1D + (sq_1101 * 0.45))) * (1D - (gl_1152 / 70D)))))));
Call(set_1129, V.Undef, GetC(I_1067, "shadow", ref _ic1155[1777]), ((V)("ry")), ((V)(H423((3.6 * (1D - (gl_1152 / 90D)))))));
Call(set_1129, V.Undef, GetC(I_1067, "shadow", ref _ic1155[1778]), ((V)("opacity")), ((V)(H423((((0.2 * ToNum((Truthy((GetC(I_1067, "lt", ref _ic1155[1782]) is var _t3639 && !Truthy(_t3639) ? _t3639 : GetC(GetC(I_1067, "lt", ref _ic1155[1783]), "L", ref _ic1155[1784]))) ? (GetC(GetC(GetC(I_1067, "lt", ref _ic1155[1779]), "L", ref _ic1155[1780]), "contact", ref _ic1155[1781]) is var _t3638 && Truthy(_t3638) ? _t3638 : ((V)(1D))) : ((V)(1D))))) * (1D - (gl_1152 / 50D))) * (1D - H419(ToNum((GetC(P_1068, "dbb", ref _ic1155[1785]) is var _t3640 && Truthy(_t3640) ? _t3640 : ((V)(0D)))), 0D, 1D)))))));
if (Truthy(GetC(I_1067, "lt", ref _ic1155[1786]))) {
Call(litTick_105, V.Undef, I_1067, P_1068, G_1073, ((V)(sq_1101)), ((V)(gl_1152)));
}
if (Truthy((GetC(I_1067, "propArm", ref _ic1155[1787]) is var _t3641 && !Truthy(_t3641) ? _t3641 : (!GetK(keys_1135, GetC(I_1067, "propArm", ref _ic1155[1788])).IsNullish ? V.True : V.False)))) {
SetC(keys_1135, "prop", Add(GetK(keys_1135, GetC(I_1067, "propArm", ref _ic1155[1789])), (!GetC(I_1067, "propK", ref _ic1155[1791]).IsNullish ? GetC(I_1067, "propK", ref _ic1155[1790]) : ((V)(0.3)))), ref _ic1155[1792]);
}
if (Truthy((GetC(D_1070, "tailFade", ref _ic1155[1793]) is var _t3642 && !Truthy(_t3642) ? _t3642 : (!GetC(keys_1135, "tail", ref _ic1155[1794]).IsNullish ? V.True : V.False)))) {
V tk_3643 = default;
tk_3643 = GetC(keys_1135, "tail", ref _ic1155[1795]);
SetC(I_1067, "tailVis", ((V)(H417((ToNum(Add(tk_3643, ((V)(3D)))) / 8D)))), ref _ic1155[1796]);
SetC(I_1067, "tailKO", ((V)(Max(ToNum(tk_3643), 1.6))), ref _ic1155[1797]);
if ((GtN(GetC(I_1067, "tailVis", ref _ic1155[1798]), 0.001) && LtN(GetC(I_1067, "tailVis", ref _ic1155[1799]), 0.999))) {
SetC(keys_1135, "tail", ((V)(Min(ToNum(tk_3643), (-0.6)))), ref _ic1155[1800]);
}
}
order_1153 = InvokeC(Object_keys(keys_1135), "sort", ref _mc1388[254], Fn((V _arrowThis3652, int _argc3644, V a_3650, V b_3651, V _a3648, V _a3649, V[] _rest3645) => {
return ((V)((ToNum(GetK(keys_1135, a_3650)) - ToNum(GetK(keys_1135, b_3651)))));
}, 2, "", true));
os_1154 = InvokeC(order_1153, "join", ref _mc1388[255]);
if (!SEq(os_1154, GetC(I_1067, "order", ref _ic1155[1801]))) {
SetC(I_1067, "order", os_1154, ref _ic1155[1802]);
InvokeC(order_1153, "forEach", ref _mc1388[259], Fn((V _arrowThis3660, int _argc3653, V k_3659, V _a3656, V _a3657, V _a3658, V[] _rest3654) => {
MC[] _mc3666 = _mc;
IC[] _ic3663 = _ic;
V O_3661 = default;
V Q_3662 = default;
O_3661 = (((SEqS(k_3659, "tail") ? V.True : V.False) is var _t3664 && !Truthy(_t3664) ? _t3664 : GetC(I_1067, "lt", ref _ic3663[1803])) is var _t3665 && !Truthy(_t3665) ? _t3665 : GetC(GetC(I_1067, "lt", ref _ic3663[1804]), "tailOL", ref _ic3663[1805]));
if (Truthy(O_3661)) {
InvokeC(GetC(I_1067, "root", ref _ic3663[1806]), "appendChild", ref _mc3666[256], O_3661);
}
InvokeC(GetC(I_1067, "root", ref _ic3663[1808]), "appendChild", ref _mc3666[257], GetK(GetC(I_1067, "pg", ref _ic3663[1807]), k_3659));
Q_3662 = (GetC(I_1067, "lt", ref _ic3663[1809]) is var _t3667 && !Truthy(_t3667) ? _t3667 : GetK(GetC(GetC(I_1067, "lt", ref _ic3663[1810]), "part", ref _ic3663[1811]), k_3659));
if (Truthy(Q_3662)) {
InvokeC(GetC(I_1067, "root", ref _ic3663[1813]), "appendChild", ref _mc3666[258], GetC(Q_3662, "g", ref _ic3663[1812]));
}
return default;
}, 1, "", true));
if (Truthy(GetC(I_1067, "lt", ref _ic1155[1814]))) {
InvokeC(GetC(I_1067, "root", ref _ic1155[1817]), "appendChild", ref _mc1388[260], GetC(GetC(I_1067, "lt", ref _ic1155[1815]), "gm", ref _ic1155[1816]));
}
}
if (Truthy((GetC(D_1070, "armOcc", ref _ic1155[1818]) is var _t3668 && !Truthy(_t3668) ? _t3668 : GetC(I_1067, "armVis", ref _ic1155[1819])))) {
Call(armOccTick_73, V.Undef, I_1067, keys_1135, order_1153);
}
if (Truthy((GetC(D_1070, "tailFade", ref _ic1155[1820]) is var _t3669 && !Truthy(_t3669) ? _t3669 : (!GetC(I_1067, "tailVis", ref _ic1155[1821]).IsNullish ? V.True : V.False)))) {
Call(tailOccTick_72, V.Undef, I_1067, keys_1135, order_1153);
}
return default;
}, 3, "render", false);
tailOccTick_72 = Fn((V _self3670, int _argc3671, V I_3677, V keys_3678, V order_3679, V _a3676, V[] _rest3672) => {
MC[] _mc3702 = _mc;
IC[] _ic3686 = _ic;
V NS_3680 = default;
V XL_3681 = default;
V v_3682 = default;
V c_3683 = default;
V nx_3684 = default;
double o_3685 = 0;
if (_self3670.IsNullish) _self3670 = GlobalV;
NS_3680 = ((V)("http://www.w3.org/2000/svg"));
XL_3681 = ((V)("http://www.w3.org/1999/xlink"));
v_3682 = GetC(I_3677, "tailVis", ref _ic3686[1822]);
c_3683 = GetC(I_3677, "tailC", ref _ic3686[1823]);
if (!(Truthy(c_3683))) {
V mkU_3687 = default;
V g_3688 = default;
V O_3689 = default;
V Q_3690 = default;
mkU_3687 = Fn((V _arrowThis3698, int _argc3691, V el_3697, V _a3694, V _a3695, V _a3696, V[] _rest3692) => {
MC[] _mc3701 = _mc;
IC[] _ic3700 = _ic;
V e_3699 = default;
if (!(Truthy(GetC(el_3697, "id", ref _ic3700[1824])))) {
SetC(el_3697, "id", ((V)(JsStrBuf.Begin().S("ao").S("tail").V(GetC(I_3677, "u", ref _ic3700[1825])).S("_").N(++AOID_71).End())), ref _ic3700[1826]);
}
e_3699 = InvokeC(GV("document", ref _ic3700[1827]), "createElementNS", ref _mc3701[261], NS_3680, ((V)("use")));
InvokeC(e_3699, "setAttribute", ref _mc3701[262], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3697, "id", ref _ic3700[1828])).End())));
InvokeC(e_3699, "setAttributeNS", ref _mc3701[263], XL_3681, ((V)("xlink:href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3697, "id", ref _ic3700[1829])).End())));
return e_3699;
return default;
}, 1, "", true);
g_3688 = InvokeC(GV("document", ref _ic3686[1830]), "createElementNS", ref _mc3702[264], NS_3680, ((V)("g")));
SetC(GetC(g_3688, "style", ref _ic3686[1831]), "pointerEvents", ((V)("none")), ref _ic3686[1832]);
O_3689 = (GetC(I_3677, "lt", ref _ic3686[1833]) is var _t3703 && !Truthy(_t3703) ? _t3703 : GetC(GetC(I_3677, "lt", ref _ic3686[1834]), "tailOL", ref _ic3686[1835]));
Q_3690 = (GetC(I_3677, "lt", ref _ic3686[1836]) is var _t3704 && !Truthy(_t3704) ? _t3704 : GetC(GetC(GetC(I_3677, "lt", ref _ic3686[1837]), "part", ref _ic3686[1838]), "tail", ref _ic3686[1839]));
if (Truthy(O_3689)) {
InvokeC(g_3688, "appendChild", ref _mc3702[265], Call(mkU_3687, V.Undef, O_3689));
}
InvokeC(g_3688, "appendChild", ref _mc3702[266], Call(mkU_3687, V.Undef, GetC(GetC(I_3677, "pg", ref _ic3686[1840]), "tail", ref _ic3686[1841])));
if (Truthy(Q_3690)) {
InvokeC(g_3688, "appendChild", ref _mc3702[267], Call(mkU_3687, V.Undef, GetC(Q_3690, "g", ref _ic3686[1842])));
}
c_3683 = SetC(I_3677, "tailC", Lit(ref _sh[27], _ln[27], g_3688, ((V)((-1D)))), ref _ic3686[1843]);
}
if ((LeN(v_3682, 0.001) || GeN(v_3682, 0.999))) {
if (!SEqN(GetC(c_3683, "o", ref _ic3686[1844]), 0D)) {
SetC(c_3683, "o", ((V)(0D)), ref _ic3686[1845]);
SetC(GetC(GetC(c_3683, "g", ref _ic3686[1846]), "style", ref _ic3686[1847]), "display", ((V)("none")), ref _ic3686[1848]);
}
return default;
}
nx_3684 = V.Null;
{
foreach (V _k3705 in new JsIter(order_3679)) {
V n_3706 = default;
n_3706 = _k3705;
if ((!SEqS(n_3706, "tail") && Gt(GetK(keys_3678, n_3706), GetC(I_3677, "tailKO", ref _ic3686[1849])))) {
nx_3684 = GetK(GetC(I_3677, "pg", ref _ic3686[1850]), n_3706);
break;
}
}
}
if (Truthy(((!(Truthy(nx_3684)) ? V.True : V.False) is var _t3707 && !Truthy(_t3707) ? _t3707 : GetC(I_3677, "lt", ref _ic3686[1851])))) {
nx_3684 = GetC(GetC(I_3677, "lt", ref _ic3686[1852]), "gm", ref _ic3686[1853]);
}
if ((!SEq(GetC(GetC(c_3683, "g", ref _ic3686[1854]), "nextSibling", ref _ic3686[1855]), nx_3684) || !SEq(GetC(GetC(c_3683, "g", ref _ic3686[1856]), "parentNode", ref _ic3686[1857]), GetC(I_3677, "root", ref _ic3686[1858])))) {
InvokeC(GetC(I_3677, "root", ref _ic3686[1860]), "insertBefore", ref _mc3702[268], GetC(c_3683, "g", ref _ic3686[1859]), nx_3684);
}
o_3685 = (Round((ToNum(v_3682) * 100D)) / 100D);
if (!SEqN(GetC(c_3683, "o", ref _ic3686[1861]), o_3685)) {
SetC(c_3683, "o", ((V)(o_3685)), ref _ic3686[1862]);
SetC(GetC(GetC(c_3683, "g", ref _ic3686[1863]), "style", ref _ic3686[1864]), "display", ((V)("")), ref _ic3686[1865]);
InvokeC(GetC(c_3683, "g", ref _ic3686[1866]), "setAttribute", ref _mc3702[269], ((V)("opacity")), ((V)(o_3685)));
}
return default;
}, 3, "tailOccTick", false);
armOccTick_73 = Fn((V _self3708, int _argc3709, V I_3715, V keys_3716, V order_3717, V _a3714, V[] _rest3710) => {
MC[] _mc3761 = _mc;
V NS_3718 = default;
V XL_3719 = default;
if (_self3708.IsNullish) _self3708 = GlobalV;
NS_3718 = ((V)("http://www.w3.org/2000/svg"));
XL_3719 = ((V)("http://www.w3.org/1999/xlink"));
InvokeC(Arr(((V)("armL")), ((V)("armR"))), "forEach", ref _mc3761[277], Fn((V _arrowThis3728, int _argc3720, V k_3726, V i_3727, V _a3724, V _a3725, V[] _rest3721) => {
MC[] _mc3760 = _mc;
IC[] _ic3735 = _ic;
V v_3729 = default;
V C_3730 = default;
V c_3731 = default;
V ko_3732 = default;
V nx_3733 = default;
double o_3734 = 0;
v_3729 = GetK(GetC(I_3715, "armVis", ref _ic3735[1867]), i_3727);
C_3730 = (GetC(I_3715, "armC", ref _ic3735[1868]) is var _t3736 && Truthy(_t3736) ? _t3736 : SetC(I_3715, "armC", NewObj(0).V, ref _ic3735[1869]));
c_3731 = GetK(C_3730, k_3726);
if (!(Truthy(c_3731))) {
V mkU_3737 = default;
V Q_3738 = default;
mkU_3737 = Fn((V _arrowThis3746, int _argc3739, V el_3745, V _a3742, V _a3743, V _a3744, V[] _rest3740) => {
MC[] _mc3749 = _mc;
IC[] _ic3748 = _ic;
V e_3747 = default;
if (!(Truthy(GetC(el_3745, "id", ref _ic3748[1870])))) {
SetC(el_3745, "id", ((V)(JsStrBuf.Begin().S("ao").V(k_3726).V(GetC(I_3715, "u", ref _ic3748[1871])).S("_").N(++AOID_71).End())), ref _ic3748[1872]);
}
e_3747 = InvokeC(GV("document", ref _ic3748[1873]), "createElementNS", ref _mc3749[270], NS_3718, ((V)("use")));
InvokeC(e_3747, "setAttribute", ref _mc3749[271], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3745, "id", ref _ic3748[1874])).End())));
InvokeC(e_3747, "setAttributeNS", ref _mc3749[272], XL_3719, ((V)("xlink:href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3745, "id", ref _ic3748[1875])).End())));
SetC(GetC(e_3747, "style", ref _ic3748[1876]), "pointerEvents", ((V)("none")), ref _ic3748[1877]);
return e_3747;
return default;
}, 1, "", true);
Q_3738 = (GetC(I_3715, "lt", ref _ic3735[1878]) is var _t3750 && !Truthy(_t3750) ? _t3750 : GetK(GetC(GetC(I_3715, "lt", ref _ic3735[1879]), "part", ref _ic3735[1880]), k_3726));
c_3731 = SetK(C_3730, k_3726, Lit(ref _sh[28], _ln[28], Call(mkU_3737, V.Undef, GetK(GetC(I_3715, "pg", ref _ic3735[1881]), k_3726)), (Truthy(Q_3738) ? Call(mkU_3737, V.Undef, GetC(Q_3738, "g", ref _ic3735[1882])) : V.Null), ((V)((-1D)))));
}
if (GeN(v_3729, 0.999)) {
if (!SEqN(GetC(c_3731, "o", ref _ic3735[1883]), 0D)) {
SetC(c_3731, "o", ((V)(0D)), ref _ic3735[1884]);
SetC(GetC(GetC(c_3731, "a", ref _ic3735[1885]), "style", ref _ic3735[1886]), "display", ((V)("none")), ref _ic3735[1887]);
if (Truthy(GetC(c_3731, "q", ref _ic3735[1888]))) {
SetC(GetC(GetC(c_3731, "q", ref _ic3735[1889]), "style", ref _ic3735[1890]), "display", ((V)("none")), ref _ic3735[1891]);
}
}
return default;
}
ko_3732 = GetK(GetC(I_3715, "armKO", ref _ic3735[1892]), i_3727);
nx_3733 = V.Null;
{
foreach (V _k3751 in new JsIter(order_3717)) {
V n_3752 = default;
n_3752 = _k3751;
if ((!SEq(n_3752, k_3726) && Gt(GetK(keys_3716, n_3752), ko_3732))) {
nx_3733 = ((((SEqS(n_3752, "tail") ? V.True : V.False) is var _t3753 && !Truthy(_t3753) ? _t3753 : GetC(I_3715, "lt", ref _ic3735[1893])) is var _t3754 && !Truthy(_t3754) ? _t3754 : GetC(GetC(I_3715, "lt", ref _ic3735[1894]), "tailOL", ref _ic3735[1895])) is var _t3755 && Truthy(_t3755) ? _t3755 : GetK(GetC(I_3715, "pg", ref _ic3735[1896]), n_3752));
break;
}
}
}
if (Truthy(((!(Truthy(nx_3733)) ? V.True : V.False) is var _t3756 && !Truthy(_t3756) ? _t3756 : GetC(I_3715, "lt", ref _ic3735[1897])))) {
nx_3733 = GetC(GetC(I_3715, "lt", ref _ic3735[1898]), "gm", ref _ic3735[1899]);
}
if (Truthy(((!SEq(GetC(GetC(c_3731, "a", ref _ic3735[1900]), "nextSibling", ref _ic3735[1901]), (GetC(c_3731, "q", ref _ic3735[1902]) is var _t3757 && Truthy(_t3757) ? _t3757 : nx_3733)) ? V.True : V.False) is var _t3759 && Truthy(_t3759) ? _t3759 : (GetC(c_3731, "q", ref _ic3735[1903]) is var _t3758 && !Truthy(_t3758) ? _t3758 : (!SEq(GetC(GetC(c_3731, "q", ref _ic3735[1904]), "nextSibling", ref _ic3735[1905]), nx_3733) ? V.True : V.False))))) {
InvokeC(GetC(I_3715, "root", ref _ic3735[1907]), "insertBefore", ref _mc3760[273], GetC(c_3731, "a", ref _ic3735[1906]), nx_3733);
if (Truthy(GetC(c_3731, "q", ref _ic3735[1908]))) {
InvokeC(GetC(I_3715, "root", ref _ic3735[1910]), "insertBefore", ref _mc3760[274], GetC(c_3731, "q", ref _ic3735[1909]), nx_3733);
}
}
o_3734 = (Round((ToNum(v_3729) * 100D)) / 100D);
if (!SEqN(GetC(c_3731, "o", ref _ic3735[1911]), o_3734)) {
SetC(c_3731, "o", ((V)(o_3734)), ref _ic3735[1912]);
SetC(GetC(GetC(c_3731, "a", ref _ic3735[1913]), "style", ref _ic3735[1914]), "display", ((V)("")), ref _ic3735[1915]);
InvokeC(GetC(c_3731, "a", ref _ic3735[1916]), "setAttribute", ref _mc3760[275], ((V)("opacity")), ((V)(o_3734)));
if (Truthy(GetC(c_3731, "q", ref _ic3735[1917]))) {
SetC(GetC(GetC(c_3731, "q", ref _ic3735[1918]), "style", ref _ic3735[1919]), "display", ((V)("")), ref _ic3735[1920]);
InvokeC(GetC(c_3731, "q", ref _ic3735[1921]), "setAttribute", ref _mc3760[276], ((V)("opacity")), ((V)(o_3734)));
}
}
return default;
}, 2, "", true));
return default;
}, 3, "armOccTick", false);
coatBuild_74 = Fn((V _self3762, int _argc3763, V D_3769, V _a3766, V _a3767, V _a3768, V[] _rest3764) => {
MC[] _mc3937 = _mc;
IC[] _ic3810 = _ic;
V H_3770 = default;
V HX_3771 = default;
V HY_3772 = default;
V HR_3773 = default;
V SR_3774 = default;
V SRY_3775 = default;
V BX_3776 = default;
V BY_3777 = default;
V BW_3778 = default;
V BH_3779 = default;
double BZ_3780 = 0;
V SH_3781 = default;
V CX_3782 = default;
V CY_3783 = default;
V RX_3784 = default;
V RY_3785 = default;
V RZ_3786 = default;
V tab_3787 = default;
V hA_3788 = default;
V bA_3789 = default;
V dir_3790 = default;
V nrm_3791 = default;
V S_3792 = default;
V NY_3793 = default;
V NS_3794 = default;
V own_3795 = default;
V ang_3796 = default;
V cov_3797 = default;
V NA_3798 = default;
V NR_3799 = default;
double PM_3800 = 0;
V edge_3801 = default;
double zig_3802 = 0;
V mesh_3803 = default;
V hs_3804 = default;
V sp_3805 = default;
V n_3806 = default;
V L0_3807 = default;
V W0_3808 = default;
V nH_3809 = default;
if (_self3762.IsNullish) _self3762 = GlobalV;
H_3770 = GetC(GetC(GetC(D_3769, "mane", ref _ic3810[1922]), "hog", ref _ic3810[1923]), "coat", ref _ic3810[1924]);
{ V _t3811 = GetC(D_3769, "head", ref _ic3810[1925]);
{ V _t3812 = ListOf(_t3811);
{ V _t3813 = GetIdx(_t3812, 0D);
HX_3771 = _t3813; }
{ V _t3814 = GetIdx(_t3812, 1D);
HY_3772 = _t3814; }
{ V _t3815 = GetIdx(_t3812, 2D);
HR_3773 = _t3815; }
} }
SR_3774 = Add(HR_3773, ((V)(0.5)));
SRY_3775 = Add((GetI(GetC(D_3769, "head", ref _ic3810[1926]), 3) is var _t3816 && Truthy(_t3816) ? _t3816 : HR_3773), ((V)(0.5)));
{ V _t3817 = GetC(D_3769, "body", ref _ic3810[1927]);
{ V _t3818 = ListOf(_t3817);
{ V _t3819 = GetIdx(_t3818, 0D);
BX_3776 = _t3819; }
{ V _t3820 = GetIdx(_t3818, 1D);
BY_3777 = _t3820; }
{ V _t3821 = GetIdx(_t3818, 2D);
BW_3778 = _t3821; }
{ V _t3822 = GetIdx(_t3818, 3D);
BH_3779 = _t3822; }
} }
BZ_3780 = (ToNum(BW_3778) * 0.75);
SH_3781 = (GetC(H_3770, "shell", ref _ic3810[1928]) is var _t3823 && Truthy(_t3823) ? _t3823 : Lit(ref _sh[29], _ln[29], Arr(((V)(50D)), ((V)(62D))), Arr(((V)(27D)), ((V)(29D)), ((V)(26D)))));
{ V _t3824 = GetC(SH_3781, "c", ref _ic3810[1929]);
{ V _t3825 = ListOf(_t3824);
{ V _t3826 = GetIdx(_t3825, 0D);
CX_3782 = _t3826; }
{ V _t3827 = GetIdx(_t3825, 1D);
CY_3783 = _t3827; }
} }
{ V _t3828 = GetC(SH_3781, "r", ref _ic3810[1930]);
{ V _t3829 = ListOf(_t3828);
{ V _t3830 = GetIdx(_t3829, 0D);
RX_3784 = _t3830; }
{ V _t3831 = GetIdx(_t3829, 1D);
RY_3785 = _t3831; }
{ V _t3832 = GetIdx(_t3829, 2D);
RZ_3786 = _t3832; }
} }
tab_3787 = Fn((V _arrowThis3841, int _argc3833, V T_3839, V a_3840, V _a3837, V _a3838, V[] _rest3834) => {
if (Le(a_3840, GetI(GetI(T_3839, 0), 0))) {
return GetI(GetI(T_3839, 0), 1);
}
{
double i_3842 = 0;
i_3842 = 1D;
while (true) {
if (!(Lt(((V)(i_3842)), GetLen(T_3839)))) break;
if (Le(a_3840, GetI(GetIdx(T_3839, i_3842), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(T_3839, (i_3842 - 1D)), 1), GetI(GetIdx(T_3839, i_3842), 1), ((V)(((ToNum(a_3840) - ToNum(GetI(GetIdx(T_3839, (i_3842 - 1D)), 0))) / (ToNum(GetI(GetIdx(T_3839, i_3842), 0)) - ToNum(GetI(GetIdx(T_3839, (i_3842 - 1D)), 0)))))));
}
i_3842++;
}
}
return GetI(GetIdx(T_3839, (ToNum(GetLen(T_3839)) - 1D)), 1);
return default;
}, 2, "", true);
hA_3788 = (GetC(H_3770, "headEdge", ref _ic3810[1931]) is var _t3844 && Truthy(_t3844) ? _t3844 : Arr(Arr(((V)(0D)), ((V)(27D))), Arr(((V)(14D)), ((V)(34D))), Arr(((V)(40D)), ((V)(52D))), Arr(((V)(90D)), ((V)(84D))), Arr(((V)(130D)), ((V)(104D))), Arr(((V)(180D)), ((V)(98D)))));
bA_3789 = (GetC(H_3770, "bodyEdge", ref _ic3810[1932]) is var _t3845 && Truthy(_t3845) ? _t3845 : Arr(Arr(((V)(0D)), ((V)(55D))), Arr(((V)(90D)), ((V)(82D))), Arr(((V)(150D)), ((V)(112D))), Arr(((V)(180D)), ((V)(135D)))));
dir_3790 = FnTup((V _arrowThis3854, int _argc3846, V pa_3852, V ph_3853, V _a3850, V _a3851, V[] _rest3847) => {
return new Tup(((V)((FdLibm.Sin(ToNum(pa_3852)) * FdLibm.Sin(ToNum(ph_3853))))), ((V)(((-FdLibm.Sin(ToNum(pa_3852))) * FdLibm.Cos(ToNum(ph_3853))))), ((V)(FdLibm.Cos(ToNum(pa_3852)))));
}, 2, "", true);
nrm_3791 = FnTup((V _arrowThis3862, int _argc3855, V v_3861, V _a3858, V _a3859, V _a3860, V[] _rest3856) => {
V l_3863 = default;
l_3863 = (((V)(Hypot(ToNum(GetI(v_3861, 0)), ToNum(GetI(v_3861, 1)), ToNum(GetI(v_3861, 2))))) is var _t3864 && Truthy(_t3864) ? _t3864 : ((V)(1D)));
return new Tup(((V)((ToNum(GetI(v_3861, 0)) / ToNum(l_3863)))), ((V)((ToNum(GetI(v_3861, 1)) / ToNum(l_3863)))), ((V)((ToNum(GetI(v_3861, 2)) / ToNum(l_3863)))));
return default;
}, 1, "", true);
S_3792 = FnTup((V _arrowThis3873, int _argc3865, V u_3871, V k_3872, V _a3869, V _a3870, V[] _rest3866) => {
return new Tup(Add(CX_3782, ((V)(((ToNum(RX_3784) * ToNum(GetI(u_3871, 0))) * ToNum(k_3872))))), Add(CY_3783, ((V)(((ToNum(RY_3785) * ToNum(GetI(u_3871, 1))) * ToNum(k_3872))))), ((V)(((ToNum(RZ_3786) * ToNum(GetI(u_3871, 2))) * ToNum(k_3872)))));
}, 2, "", true);
NY_3793 = (GetC(H_3770, "neckY", ref _ic3810[1933]) is var _t3874 && Truthy(_t3874) ? _t3874 : ((V)(66D)));
NS_3794 = (GetC(H_3770, "neckSpan", ref _ic3810[1934]) is var _t3875 && Truthy(_t3875) ? _t3875 : ((V)(12D)));
own_3795 = Fn((V _arrowThis3883, int _argc3876, V p_3882, V _a3879, V _a3880, V _a3881, V[] _rest3877) => {
return ((V)(H417(((ToNum(Add(NY_3793, NS_3794)) - ToNum(GetI(p_3882, 1))) / ToNum(NS_3794)))));
}, 1, "", true);
ang_3796 = FnTup((V _arrowThis3893, int _argc3884, V x_3890, V y_3891, V z_3892, V _a3889, V[] _rest3885) => {
V l_3894 = default;
l_3894 = (((V)(Hypot(ToNum(x_3890), ToNum(y_3891), ToNum(z_3892)))) is var _t3895 && Truthy(_t3895) ? _t3895 : ((V)(1D)));
return new Tup(((V)((FdLibm.Acos(H419((ToNum(z_3892) / ToNum(l_3894)), (-1D), 1D)) / D2R_11))), ((V)((System.Math.Abs(FdLibm.Atan2(ToNum(x_3890), (-ToNum(y_3891)))) / D2R_11))));
return default;
}, 3, "", true);
cov_3797 = Fn((V _arrowThis3903, int _argc3896, V p_3902, V _a3899, V _a3900, V _a3901, V[] _rest3897) => {
V hpa_3904 = default;
V hph_3905 = default;
V bpa_3906 = default;
V bph_3907 = default;
V w_3908 = default;
{ Tup _t3909 = CallT(ang_3796, V.Undef, ((V)(((ToNum(GetI(p_3902, 0)) - ToNum(HX_3771)) / ToNum(SR_3774)))), ((V)(((ToNum(GetI(p_3902, 1)) - ToNum(HY_3772)) / ToNum(SRY_3775)))), ((V)((ToNum(GetI(p_3902, 2)) / ToNum(SR_3774))))).Listed();
hpa_3904 = _t3909.Get(0);
hph_3905 = _t3909.Get(1);
}
{ Tup _t3910 = CallT(ang_3796, V.Undef, ((V)(((ToNum(GetI(p_3902, 0)) - ToNum(BX_3776)) / ToNum(BW_3778)))), ((V)(((ToNum(GetI(p_3902, 1)) - ToNum(BY_3777)) / ToNum(BH_3779)))), ((V)((ToNum(GetI(p_3902, 2)) / BZ_3780)))).Listed();
bpa_3906 = _t3910.Get(0);
bph_3907 = _t3910.Get(1);
}
w_3908 = Call(own_3795, V.Undef, p_3902);
return ((V)(((ToNum(w_3908) * (ToNum(hpa_3904) - ToNum(Call(tab_3787, V.Undef, hA_3788, hph_3905)))) + ((1D - ToNum(w_3908)) * (ToNum(bpa_3906) - ToNum(Call(tab_3787, V.Undef, bA_3789, bph_3907)))))));
return default;
}, 1, "", true);
NA_3798 = (GetC(H_3770, "meshA", ref _ic3810[1935]) is var _t3911 && Truthy(_t3911) ? _t3911 : ((V)(44D)));
NR_3799 = (GetC(H_3770, "meshR", ref _ic3810[1936]) is var _t3912 && Truthy(_t3912) ? _t3912 : ((V)(8D)));
PM_3800 = (System.Math.PI * 0.985);
edge_3801 = Array_from(Lit(ref _sh[30], _ln[30], NA_3798), Fn((V _arrowThis3921, int _argc3913, V __3919, V i_3920, V _a3917, V _a3918, V[] _rest3914) => {
double ph_3922 = 0;
double lo_3923 = 0;
double hi_3924 = 0;
ph_3922 = ((ToNum(i_3920) / ToNum(NA_3798)) * TAU_12);
lo_3923 = 0D;
hi_3924 = PM_3800;
if (LeN(Call(cov_3797, V.Undef, Call(S_3792, V.Undef, Call(dir_3790, V.Undef, ((V)(hi_3924)), ((V)(ph_3922))), ((V)(1D)))), 0D)) {
return ((V)(hi_3924));
}
if (GtN(Call(cov_3797, V.Undef, Call(S_3792, V.Undef, Call(dir_3790, V.Undef, ((V)(lo_3923)), ((V)(ph_3922))), ((V)(1D)))), 0D)) {
return ((V)(lo_3923));
}
{
double k_3925 = 0;
k_3925 = 0D;
while (true) {
if (!((k_3925 < 24D))) break;
double m_3927 = 0;
m_3927 = ((lo_3923 + hi_3924) / 2D);
if (GtN(Call(cov_3797, V.Undef, Call(S_3792, V.Undef, Call(dir_3790, V.Undef, ((V)(m_3927)), ((V)(ph_3922))), ((V)(1D)))), 0D)) {
hi_3924 = m_3927;
} else {
lo_3923 = m_3927;
}
k_3925++;
}
}
return ((V)(hi_3924));
return default;
}, 2, "", true));
zig_3802 = (ToNum((!GetC(H_3770, "zig", ref _ic3810[1938]).IsNullish ? GetC(H_3770, "zig", ref _ic3810[1937]) : ((V)(7D)))) * D2R_11);
mesh_3803 = Arr();
{
double r_3928 = 0;
r_3928 = 0D;
while (true) {
if (!(Le(((V)(r_3928)), NR_3799))) break;
V row_3930 = default;
row_3930 = Arr();
{
double i_3931 = 0;
i_3931 = 0D;
while (true) {
if (!(Lt(((V)(i_3931)), NA_3798))) break;
double ph_3933 = 0;
V a0_3934 = default;
V a_3935 = default;
V p_3936 = default;
ph_3933 = ((i_3931 / ToNum(NA_3798)) * TAU_12);
a0_3934 = GetIdx(edge_3801, i_3931);
a_3935 = ((r_3928 == 0D) ? ((V)(Max(0D, (ToNum(a0_3934) - (NumTruthy((i_3931 % 2D)) ? 0D : zig_3802))))) : Add(a0_3934, ((V)((((PM_3800 - ToNum(a0_3934)) * r_3928) / ToNum(NR_3799))))));
p_3936 = Call(S_3792, V.Undef, Call(dir_3790, V.Undef, a_3935, ((V)(ph_3933))), ((V)(0.985)));
PushC(row_3930, ref _mc3937[278], Lit(ref _sh[31], _ln[31], p_3936, Call(own_3795, V.Undef, p_3936)));
i_3931++;
}
}
PushC(mesh_3803, ref _mc3937[279], row_3930);
r_3928++;
}
}
hs_3804 = Fn((V _arrowThis3945, int _argc3938, V i_3944, V _a3941, V _a3942, V _a3943, V[] _rest3939) => {
return ((V)(((((FdLibm.Sin(((ToNum(i_3944) * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D)));
}, 1, "", true);
sp_3805 = Arr();
n_3806 = (GetC(H_3770, "n", ref _ic3810[1939]) is var _t3946 && Truthy(_t3946) ? _t3946 : ((V)(300D)));
L0_3807 = (GetC(H_3770, "len", ref _ic3810[1940]) is var _t3947 && Truthy(_t3947) ? _t3947 : ((V)(9D)));
W0_3808 = (GetC(H_3770, "w", ref _ic3810[1941]) is var _t3948 && Truthy(_t3948) ? _t3948 : ((V)(3.4)));
{
double i_3949 = 0;
i_3949 = 0D;
while (true) {
if (!(Lt(((V)(i_3949)), n_3806))) break;
double y_3951 = 0;
double rr_3952 = 0;
double t_3953 = 0;
V u_3954 = default;
V root_3955 = default;
double pa_3956 = 0;
double ph_3957 = 0;
V nr_3958 = default;
V e_3959 = default;
y_3951 = (1D - ((2D * (i_3949 + 0.5)) / ToNum(n_3806)));
rr_3952 = System.Math.Sqrt((1D - (y_3951 * y_3951)));
t_3953 = (i_3949 * 2.399963);
u_3954 = Arr(((V)((rr_3952 * FdLibm.Cos(t_3953)))), ((V)(y_3951)), ((V)((rr_3952 * FdLibm.Sin(t_3953)))));
root_3955 = Call(S_3792, V.Undef, u_3954, ((V)(1D)));
if (LtN(Call(cov_3797, V.Undef, root_3955), 3D)) {
goto _cont3950;
}
pa_3956 = FdLibm.Acos(H419(ToNum(GetI(u_3954, 2)), (-1D), 1D));
ph_3957 = FdLibm.Atan2(ToNum(GetI(u_3954, 0)), (-ToNum(GetI(u_3954, 1))));
nr_3958 = Call(nrm_3791, V.Undef, Arr(((V)((ToNum(GetI(u_3954, 0)) / ToNum(RX_3784)))), ((V)((ToNum(GetI(u_3954, 1)) / ToNum(RY_3785)))), ((V)((ToNum(GetI(u_3954, 2)) / ToNum(RZ_3786))))));
e_3959 = Call(nrm_3791, V.Undef, Arr(((V)(((ToNum(RX_3784) * FdLibm.Cos(pa_3956)) * FdLibm.Sin(ph_3957)))), ((V)((((-ToNum(RY_3785)) * FdLibm.Cos(pa_3956)) * FdLibm.Cos(ph_3957)))), ((V)(((-ToNum(RZ_3786)) * FdLibm.Sin(pa_3956))))));
if (Truthy(GetC(H_3770, "comb", ref _ic3810[1942]))) {
V v_3960 = default;
double vn_3961 = 0;
v_3960 = Arr(((V)(0D)), Add(GetI(GetC(H_3770, "comb", ref _ic3810[1943]), 0), ((V)((ToNum(GetI(GetC(H_3770, "comb", ref _ic3810[1944]), 1)) * Max(0D, (-ToNum(GetI(nr_3958, 2)))))))), ((V)((-1D))));
vn_3961 = ((ToNum(GetI(v_3960, 1)) * ToNum(GetI(nr_3958, 1))) + (ToNum(GetI(v_3960, 2)) * ToNum(GetI(nr_3958, 2))));
e_3959 = InvokeC(v_3960, "map", ref _mc3937[280], Fn((V _arrowThis3970, int _argc3962, V x_3968, V j_3969, V _a3966, V _a3967, V[] _rest3963) => {
return ((V)((ToNum(x_3968) - (vn_3961 * ToNum(GetK(nr_3958, j_3969))))));
}, 2, "", true));
OpSetK(e_3959, ((V)(0D)), 2, ((V)((1D - (H417((ToNum(GetI(nr_3958, 1)) / 0.5)) * H417(((-ToNum(GetI(nr_3958, 2))) / 0.4)))))));
e_3959 = Call(nrm_3791, V.Undef, e_3959);
}
PushC(sp_3805, ref _mc3937[281], Lit(ref _sh[32], _ln[32], root_3955, nr_3958, e_3959, ((V)((ToNum(L0_3807) * (0.8 + (0.4 * H3971(i_3949)))))), W0_3808, Call(own_3795, V.Undef, root_3955), ((V)((ToNum((!GetC(H_3770, "rim", ref _ic3810[1946]).IsNullish ? GetC(H_3770, "rim", ref _ic3810[1945]) : ((V)(0.45)))) * Pow((1D - System.Math.Abs(ToNum(GetI(nr_3958, 2)))), 2D)))), GetLen(sp_3805)));
_cont3950: ;
i_3949++;
}
}
nH_3809 = GetLen(InvokeC(sp_3805, "filter", ref _mc3937[282], Fn((V _arrowThis3979, int _argc3972, V q_3978, V _a3975, V _a3976, V _a3977, V[] _rest3973) => {
IC[] _ic3980 = _ic;
return (GtN(GetC(q_3978, "o", ref _ic3980[1947]), 0.5) ? V.True : V.False);
}, 1, "", true)));
return Lit(ref _sh[33], _ln[33], mesh_3803, sp_3805, nH_3809, ((V)((ToNum(GetLen(sp_3805)) - ToNum(nH_3809)))), (!GetC(H_3770, "tipF", ref _ic3810[1949]).IsNullish ? GetC(H_3770, "tipF", ref _ic3810[1948]) : ((V)(0.62))), (GetC(H_3770, "lay", ref _ic3810[1950]) is var _t3981 && Truthy(_t3981) ? _t3981 : Arr(((V)(0.28)), ((V)(1D)), ((V)(0.22)))), (GetC(H_3770, "layUp", ref _ic3810[1951]) is var _t3982 && Truthy(_t3982) ? _t3982 : Arr(((V)(1.25)), ((V)(0.45)), ((V)(0D)))));
return default;
}, 1, "coatBuild", false);
hogBuild_75 = Fn((V _self3983, int _argc3984, V D_3990, V _a3987, V _a3988, V _a3989, V[] _rest3985) => {
MC[] _mc4021 = _mc;
IC[] _ic4019 = _ic;
V M_3991 = default;
V H_3992 = default;
V C_3993 = default;
V zc_3994 = default;
V RZ_3995 = default;
V P_3996 = default;
V ring_3997 = default;
V c0_3998 = default;
V c1_3999 = default;
V ang_4000 = default;
V rad_4001 = default;
V V_4002 = default;
V T_4003 = default;
V prof_4004 = default;
V rim_4005 = default;
V rv0_4006 = default;
V rt_4007 = default;
double aE_4008 = 0;
double yc_4009 = 0;
V rv_4010 = default;
V zr_4011 = default;
V sh_4012 = default;
V nrm_4013 = default;
V A_4014 = default;
V B_4015 = default;
V G_4016 = default;
V QN_4017 = default;
V sp_4018 = default;
if (_self3983.IsNullish) _self3983 = GlobalV;
M_3991 = GetC(D_3990, "mane", ref _ic4019[1952]);
H_3992 = GetC(M_3991, "hog", ref _ic4019[1953]);
C_3993 = GetC(M_3991, "c", ref _ic4019[1954]);
zc_3994 = (!GetC(H_3992, "z", ref _ic4019[1956]).IsNullish ? GetC(H_3992, "z", ref _ic4019[1955]) : ((V)((-5D))));
RZ_3995 = (GetC(H_3992, "rz", ref _ic4019[1957]) is var _t4020 && Truthy(_t4020) ? _t4020 : ((V)(30D)));
P_3996 = Call(flat_34, V.Undef, Call(parsePath_26, V.Undef, GetC(M_3991, "d", ref _ic4019[1958])), ((V)(1D)));
ring_3997 = InvokeC(P_3996, "slice", ref _mc4021[283], ((V)(1D)), ((V)((ToNum(GetLen(P_3996)) - 2D))));
c0_3998 = GetI(P_3996, 0);
c1_3999 = GetIdx(P_3996, (ToNum(GetLen(P_3996)) - 2D));
ang_4000 = Fn((V _arrowThis4029, int _argc4022, V p_4028, V _a4025, V _a4026, V _a4027, V[] _rest4023) => {
return ((V)(FdLibm.Atan2((ToNum(GetI(p_4028, 0)) - ToNum(GetI(C_3993, 0))), (ToNum(GetI(C_3993, 1)) - ToNum(GetI(p_4028, 1))))));
}, 1, "", true);
rad_4001 = Fn((V _arrowThis4037, int _argc4030, V p_4036, V _a4033, V _a4034, V _a4035, V[] _rest4031) => {
return ((V)(Hypot((ToNum(GetI(p_4036, 0)) - ToNum(GetI(C_3993, 0))), (ToNum(GetI(p_4036, 1)) - ToNum(GetI(C_3993, 1))))));
}, 1, "", true);
V_4002 = InvokeC(ring_3997, "filter", ref _mc4021[284], Fn((V _arrowThis4046, int _argc4038, V p_4044, V i_4045, V _a4042, V _a4043, V[] _rest4039) => {
return (((ToNum(i_4045) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true));
T_4003 = InvokeC(ring_3997, "filter", ref _mc4021[285], Fn((V _arrowThis4055, int _argc4047, V p_4053, V i_4054, V _a4051, V _a4052, V[] _rest4048) => {
return (((ToNum(i_4054) % 2D) == 1D) ? V.True : V.False);
}, 2, "", true));
prof_4004 = Fn((V _arrowThis4063, int _argc4056, V L_4062, V _a4059, V _a4060, V _a4061, V[] _rest4057) => {
MC[] _mc4082 = _mc;
V A_4064 = default;
A_4064 = InvokeC(InvokeC(L_4062, "map", ref _mc4082[286], FnTup((V _arrowThis4081, int _argc4074, V p_4080, V _a4077, V _a4078, V _a4079, V[] _rest4075) => {
return new Tup(Call(ang_4000, V.Undef, p_4080), Call(rad_4001, V.Undef, p_4080));
}, 1, "", true)), "sort", ref _mc4082[287], Fn((V _arrowThis4073, int _argc4065, V a_4071, V b_4072, V _a4069, V _a4070, V[] _rest4066) => {
return ((V)((ToNum(GetI(a_4071, 0)) - ToNum(GetI(b_4072, 0)))));
}, 2, "", true));
return Fn((V _arrowThis4090, int _argc4083, V a_4089, V _a4086, V _a4087, V _a4088, V[] _rest4084) => {
if (Le(a_4089, GetI(GetI(A_4064, 0), 0))) {
return GetI(GetI(A_4064, 0), 1);
}
{
double i_4091 = 0;
i_4091 = 1D;
while (true) {
if (!(Lt(((V)(i_4091)), GetLen(A_4064)))) break;
if (Le(a_4089, GetI(GetIdx(A_4064, i_4091), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(A_4064, (i_4091 - 1D)), 1), GetI(GetIdx(A_4064, i_4091), 1), ((V)(((ToNum(a_4089) - ToNum(GetI(GetIdx(A_4064, (i_4091 - 1D)), 0))) / (ToNum(GetI(GetIdx(A_4064, i_4091), 0)) - ToNum(GetI(GetIdx(A_4064, (i_4091 - 1D)), 0)))))));
}
i_4091++;
}
}
return GetI(GetIdx(A_4064, (ToNum(GetLen(A_4064)) - 1D)), 1);
return default;
}, 1, "", true);
return default;
}, 1, "", true);
rim_4005 = new ArrBuilder().Add(c0_3998).Spread(V_4002).Add(c1_3999).V;
rv0_4006 = Call(prof_4004, V.Undef, rim_4005);
rt_4007 = Call(prof_4004, V.Undef, T_4003);
aE_4008 = System.Math.Abs(ToNum(Call(ang_4000, V.Undef, c0_3998)));
yc_4009 = (ToNum(Add(GetI(c0_3998, 1), GetI(c1_3999, 1))) / 2D);
rv_4010 = Fn((V _arrowThis4100, int _argc4093, V a_4099, V _a4096, V _a4097, V _a4098, V[] _rest4094) => {
return ((System.Math.Abs(ToNum(a_4099)) <= aE_4008) ? Call(rv0_4006, V.Undef, a_4099) : ((V)(((yc_4009 - ToNum(GetI(C_3993, 1))) / Max(0.3, (-FdLibm.Cos(ToNum(a_4099))))))));
}, 1, "", true);
zr_4011 = Fn((V _arrowThis4108, int _argc4101, V a_4107, V _a4104, V _a4105, V _a4106, V[] _rest4102) => {
IC[] _ic4109 = _ic;
return ((V)((ToNum(Add(zc_3994, ((V)((ToNum((!GetC(H_3992, "zt", ref _ic4109[1960]).IsNullish ? GetC(H_3992, "zt", ref _ic4109[1959]) : ((V)(9D)))) * Max(0D, FdLibm.Cos(ToNum(a_4107)))))))) - (ToNum((!GetC(H_3992, "zb", ref _ic4109[1962]).IsNullish ? GetC(H_3992, "zb", ref _ic4109[1961]) : ((V)(6D)))) * Max(0D, (-FdLibm.Cos(ToNum(a_4107))))))));
}, 1, "", true);
sh_4012 = FnTup((V _arrowThis4120, int _argc4110, V a_4116, V b_4117, V r_4118, V rz_4119, V[] _rest4111) => {
return new Tup(Add(GetI(C_3993, 0), ((V)(((ToNum(r_4118) * FdLibm.Cos(ToNum(b_4117))) * FdLibm.Sin(ToNum(a_4116)))))), ((V)((ToNum(GetI(C_3993, 1)) - ((ToNum(r_4118) * FdLibm.Cos(ToNum(b_4117))) * FdLibm.Cos(ToNum(a_4116)))))), ((V)(((ToNum(zc_3994) - (ToNum(rz_4119) * FdLibm.Sin(ToNum(b_4117)))) + ((ToNum(Call(zr_4011, V.Undef, a_4116)) - ToNum(zc_3994)) * FdLibm.Cos(ToNum(b_4117)))))));
}, 4, "", true);
nrm_4013 = FnTup((V _arrowThis4129, int _argc4121, V a_4127, V b_4128, V _a4125, V _a4126, V[] _rest4122) => {
return new Tup(((V)((FdLibm.Cos(ToNum(b_4128)) * FdLibm.Sin(ToNum(a_4127))))), ((V)(((-FdLibm.Cos(ToNum(b_4128))) * FdLibm.Cos(ToNum(a_4127))))), ((V)((-FdLibm.Sin(ToNum(b_4128))))));
}, 2, "", true);
A_4014 = InvokeC(InvokeC(rim_4005, "map", ref _mc4021[289], ang_4000), "concat", ref _mc4021[290], InvokeC(Arr(((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _mc4021[288], Fn((V _arrowThis4137, int _argc4130, V k_4136, V _a4133, V _a4134, V _a4135, V[] _rest4131) => {
return ((V)((aE_4008 + ((ToNum(k_4136) * (TAU_12 - (2D * aE_4008))) / 4D))));
}, 1, "", true)));
B_4015 = InvokeC(Arr(((V)(0D)), ((V)(18D)), ((V)(36D)), ((V)(54D)), ((V)(72D)), ((V)(90D))), "map", ref _mc4021[291], Fn((V _arrowThis4145, int _argc4138, V d_4144, V _a4141, V _a4142, V _a4143, V[] _rest4139) => {
return ((V)((ToNum(d_4144) * D2R_11)));
}, 1, "", true));
G_4016 = InvokeC(B_4015, "map", ref _mc4021[293], Fn((V _arrowThis4153, int _argc4146, V b_4152, V _a4149, V _a4150, V _a4151, V[] _rest4147) => {
MC[] _mc4162 = _mc;
return InvokeC(A_4014, "map", ref _mc4162[292], FnTup((V _arrowThis4161, int _argc4154, V a_4160, V _a4157, V _a4158, V _a4159, V[] _rest4155) => {
return CallT(sh_4012, V.Undef, a_4160, b_4152, Call(rv_4010, V.Undef, a_4160), RZ_3995);
}, 1, "", true));
}, 1, "", true));
QN_4017 = InvokeC(InvokeC(B_4015, "slice", ref _mc4021[295], ((V)(0D)), ((V)((-1D)))), "map", ref _mc4021[296], Fn((V _arrowThis4171, int _argc4163, V b_4169, V j_4170, V _a4167, V _a4168, V[] _rest4164) => {
MC[] _mc4182 = _mc;
return InvokeC(A_4014, "map", ref _mc4182[294], FnTup((V _arrowThis4180, int _argc4172, V a_4178, V i_4179, V _a4176, V _a4177, V[] _rest4173) => {
V a2_4181 = default;
a2_4181 = GetIdx(A_4014, (ToNum(Add(i_4179, ((V)(1D)))) % ToNum(GetLen(A_4014))));
if (Lt(a2_4181, a_4178)) {
a2_4181 = Add(a2_4181, ((V)(TAU_12)));
}
return CallT(nrm_4013, V.Undef, ((V)((ToNum(Add(a_4178, a2_4181)) / 2D))), ((V)((ToNum(Add(b_4169, GetK(B_4015, Add(j_4170, ((V)(1D)))))) / 2D))));
return default;
}, 2, "", true));
}, 2, "", true));
sp_4018 = Arr();
{
double k_4183 = 0;
k_4183 = 0D;
while (true) {
if (!(Lt(((V)(k_4183)), GetLen(T_4003)))) break;
V b1_4185 = default;
V b2_4186 = default;
V t_4187 = default;
double len_4188 = 0;
b1_4185 = GetIdx(V_4002, k_4183);
b2_4186 = GetIdx(V_4002, (k_4183 + 1D));
t_4187 = GetIdx(T_4003, k_4183);
len_4188 = (ToNum(Call(rad_4001, V.Undef, t_4187)) - (ToNum(Add(Call(rad_4001, V.Undef, b1_4185), Call(rad_4001, V.Undef, b2_4186))) / 2D));
PushC(sp_4018, ref _mc4021[297], Lit(ref _sh[34], _ln[34], Arr(GetI(b1_4185, 0), GetI(b1_4185, 1), Call(zr_4011, V.Undef, Call(ang_4000, V.Undef, b1_4185))), Arr(GetI(b2_4186, 0), GetI(b2_4186, 1), Call(zr_4011, V.Undef, Call(ang_4000, V.Undef, b2_4186))), Arr(GetI(t_4187, 0), GetI(t_4187, 1), ((V)((ToNum(Call(zr_4011, V.Undef, Call(ang_4000, V.Undef, t_4187))) - (len_4188 * ToNum(Add((!GetC(H_3992, "tilt", ref _ic4019[1964]).IsNullish ? GetC(H_3992, "tilt", ref _ic4019[1963]) : ((V)(1D))), ((V)((0.8 * Max(0D, FdLibm.Cos(ToNum(Call(ang_4000, V.Undef, t_4187)))))))))))))), Call(nrm_4013, V.Undef, Call(ang_4000, V.Undef, t_4187), ((V)(0D))), ((V)(len_4188)), GetLen(sp_4018)));
k_4183++;
}
}
InvokeC((GetC(H_3992, "rows", ref _ic4019[1966]) is var _t4215 && Truthy(_t4215) ? _t4215 : Arr()), "forEach", ref _mc4021[299], Fn((V _arrowThis4202, int _argc4189, V _a4191, V _a4192, V _a4193, V _a4194, V[] _rest4190) => {
MC[] _mc4214 = _mc;
IC[] _ic4212 = _ic;
double b_4203 = 0;
V full_4204 = default;
double stp_4205 = 0;
double a0_4206 = 0;
V bd_4197 = default;
V m_4199 = default;
V am_4201 = default;
{ V _t4195 = ListOf(_a4191);
{ V _t4196 = GetIdx(_t4195, 0D);
bd_4197 = _t4196; }
{ V _t4198 = GetIdx(_t4195, 1D);
m_4199 = _t4198; }
{ V _t4200 = GetIdx(_t4195, 2D);
am_4201 = _t4200; }
}
b_4203 = (ToNum(bd_4197) * D2R_11);
full_4204 = (GeN(am_4201, 180D) ? V.True : V.False);
stp_4205 = (((Truthy(full_4204) ? 360D : (2D * ToNum(am_4201))) / ToNum(m_4199)) * D2R_11);
a0_4206 = (Truthy(full_4204) ? (-System.Math.PI) : ((-ToNum(am_4201)) * D2R_11));
{
double j_4207 = 0;
j_4207 = 0D;
while (true) {
if (!(Lt(((V)(j_4207)), m_4199))) break;
double a_4209 = 0;
double da_4210 = 0;
double len_4211 = 0;
a_4209 = (a0_4206 + ((j_4207 + 0.5) * stp_4205));
da_4210 = (stp_4205 / 2D);
len_4211 = Max(2D, ((ToNum(Call(rt_4007, V.Undef, ((V)(a_4209)))) - ToNum(Call(rv_4010, V.Undef, ((V)(a_4209))))) * ToNum((GetC(H_3992, "lk", ref _ic4212[1965]) is var _t4213 && Truthy(_t4213) ? _t4213 : ((V)(0.9))))));
PushC(sp_4018, ref _mc4214[298], Lit(ref _sh[35], _ln[35], Call(sh_4012, V.Undef, ((V)((a_4209 - da_4210))), ((V)(b_4203)), Call(rv_4010, V.Undef, ((V)((a_4209 - da_4210)))), RZ_3995), Call(sh_4012, V.Undef, ((V)((a_4209 + da_4210))), ((V)(b_4203)), Call(rv_4010, V.Undef, ((V)((a_4209 + da_4210)))), RZ_3995), Call(sh_4012, V.Undef, ((V)(a_4209)), ((V)(b_4203)), Add(Call(rv_4010, V.Undef, ((V)(a_4209))), ((V)(len_4211))), Add(RZ_3995, ((V)(len_4211)))), Call(nrm_4013, V.Undef, ((V)(a_4209)), ((V)(b_4203))), ((V)(len_4211)), GetLen(sp_4018)));
j_4207++;
}
}
return default;
}, 1, "", true));
return Lit(ref _sh[37], _ln[37], A_4014, B_4015, G_4016, QN_4017, InvokeC(sp_4018, "map", ref _mc4021[300], Fn((V _arrowThis4223, int _argc4216, V s_4222, V _a4219, V _a4220, V _a4221, V[] _rest4217) => {
IC[] _ic4224 = _ic;
return Object_assign(s_4222, Lit(ref _sh[36], _ln[36], ((V)((Hypot((ToNum(GetI(GetC(s_4222, "b2", ref _ic4224[1967]), 0)) - ToNum(GetI(GetC(s_4222, "b1", ref _ic4224[1968]), 0))), (ToNum(GetI(GetC(s_4222, "b2", ref _ic4224[1969]), 1)) - ToNum(GetI(GetC(s_4222, "b1", ref _ic4224[1970]), 1))), (ToNum(GetI(GetC(s_4222, "b2", ref _ic4224[1971]), 2)) - ToNum(GetI(GetC(s_4222, "b1", ref _ic4224[1972]), 2)))) / 2D)))));
}, 1, "", true)));
return default;
}, 1, "hogBuild", false);
loop_80 = Fn((V _self4225, int _argc4226, V now_4232, V _a4229, V _a4230, V _a4231, V[] _rest4227) => {
MC[] _mc4250 = _mc;
IC[] _ic4238 = _ic;
V SP_4233 = default;
V N_4234 = default;
double F_4235 = 0;
double j_4236 = 0;
V c0_4237 = default;
if (_self4225.IsNullish) _self4225 = GlobalV;
SP_4233 = GetC(GV("window", ref _ic4238[1973]), "SquishPerf", ref _ic4238[1974]);
if (Truthy((SP_4233 is var _t4239 && !Truthy(_t4239) ? _t4239 : GetC(SP_4233, "freeze", ref _ic4238[1975])))) {
V back_4240 = default;
if (Truthy(raf_77)) {
Call(GV("cancelAnimationFrame", ref _ic4238[1976]), V.Undef, raf_77);
}
raf_77 = ((V)(0D));
last_78 = now_4232;
Call(GV("clearTimeout", ref _ic4238[1979]), V.Undef, GetC(loop_80, "fz", ref _ic4238[1978]));
back_4240 = Fn((V _arrowThis4247, int _argc4241, V _a4243, V _a4244, V _a4245, V _a4246, V[] _rest4242) => {
IC[] _ic4248 = _ic;
if (Truthy(GetC(SP_4233, "freeze", ref _ic4248[1980]))) {
SetC(loop_80, "fz", Call(GV("setTimeout", ref _ic4248[1981]), V.Undef, back_4240, ((V)(120D))), ref _ic4248[1982]);
return default;
}
if (Truthy(((!(Truthy(raf_77)) ? V.True : V.False) is var _t4249 && !Truthy(_t4249) ? _t4249 : GetC(ALL_76, "size", ref _ic4248[1983])))) {
raf_77 = Call(GV("requestAnimationFrame", ref _ic4248[1984]), V.Undef, loop_80);
}
return default;
}, 0, "", true);
SetC(loop_80, "fz", Call(GV("setTimeout", ref _ic4238[1985]), V.Undef, back_4240, ((V)(120D))), ref _ic4238[1986]);
return default;
}
raf_77 = (Truthy(GetC(ALL_76, "size", ref _ic4238[1988])) ? Call(GV("requestAnimationFrame", ref _ic4238[1987]), V.Undef, loop_80) : ((V)(0D)));
N_4234 = (Truthy((SP_4233 is var _t4251 && !Truthy(_t4251) ? _t4251 : GetC(SP_4233, "rigStride", ref _ic4238[1989]))) ? InvokeC(SP_4233, "rigStride", ref _mc4250[301]) : ((V)(1D)));
F_4235 = ToNum(SetC(loop_80, "f", ((V)((ToNum(Add((GetC(loop_80, "f", ref _ic4238[1990]) is var _t4252 && Truthy(_t4252) ? _t4252 : ((V)(0D))), ((V)(1D)))) % 997920D))), ref _ic4238[1991]));
j_4236 = 0D;
last_78 = now_4232;
c0_4237 = InvokeC(GV("performance", ref _ic4238[1992]), "now", ref _mc4250[302]);
InvokeC(ALL_76, "forEach", ref _mc4250[305], Fn((V _arrowThis4260, int _argc4253, V I_4259, V _a4256, V _a4257, V _a4258, V[] _rest4254) => {
MC[] _mc4265 = _mc;
IC[] _ic4262 = _ic;
double dt_4261 = 0;
if (Truthy(GetC(I_4259, "sqHold", ref _ic4262[1993]))) {
return default;
}
if (NumTruthy(((j_4236++ + F_4235) % ToNum(N_4234)))) {
return default;
}
if (Truthy(((GtN(GetC(I_4259, "sqEvery", ref _ic4262[1994]), 1D) ? V.True : V.False) is var _t4263 && !Truthy(_t4263) ? _t4263 : ((V)(((F_4235 + ((double)(ToInt32(ToNum(GetC(I_4259, "sqK", ref _ic4262[1995]))) | ToInt32(0D)))) % ToNum(GetC(I_4259, "sqEvery", ref _ic4262[1996])))))))) {
return default;
}
if (Truthy((GetC(I_4259, "key", ref _ic4262[1997]) is var _t4264 && !Truthy(_t4264) ? _t4264 : GetC(GV("window", ref _ic4262[1998]), "SquishLazy", ref _ic4262[1999])))) {
InvokeC(GetC(GV("window", ref _ic4262[2001]), "SquishLazy", ref _ic4262[2002]), "need", ref _mc4265[303], GetC(I_4259, "key", ref _ic4262[2000]));
}
dt_4261 = H419(((ToNum(now_4232) - ToNum((GetC(I_4259, "sqT", ref _ic4262[2003]) is var _t4266 && Truthy(_t4266) ? _t4266 : ((V)((ToNum(now_4232) - (16D * ToNum(N_4234)))))))) / 1000D), 0.001, (1D / 20D));
SetC(I_4259, "sqT", now_4232, ref _ic4262[2004]);
try {
Call(tick_67, V.Undef, I_4259, now_4232, ((V)(dt_4261)));
} catch (System.Exception _ex4267) {
V e_4268 = default;
e_4268 = Caught(_ex4267);
if (!(Truthy(GetC(I_4259, "err", ref _ic4262[2005])))) {
SetC(I_4259, "err", ((V)(1D)), ref _ic4262[2006]);
InvokeC(GV("console", ref _ic4262[2007]), "error", ref _mc4265[304], ((V)("RiveRig")), e_4268);
}
}
return default;
}, 1, "", true));
if (Truthy(((SP_4233 is var _t4269 && !Truthy(_t4269) ? _t4269 : GetC(SP_4233, "rigCost", ref _ic4238[2008])) is var _t4270 && !Truthy(_t4270) ? _t4270 : ((V)(j_4236))))) {
InvokeC(SP_4233, "rigCost", ref _mc4250[307], ((V)((ToNum(InvokeC(GV("performance", ref _ic4238[2009]), "now", ref _mc4250[306])) - ToNum(c0_4237)))), N_4234);
}
return default;
}, 1, "loop", false);
rgbOf_89 = FnTup((V _self4271, int _argc4272, V e_4278, V _a4275, V _a4276, V _a4277, V[] _rest4273) => {
MC[] _mc4283 = _mc;
IC[] _ic4281 = _ic;
if (_self4271.IsNullish) _self4271 = GlobalV;
try {
V f_4279 = default;
V m_4280 = default;
f_4279 = (GetC(Call(GV("getComputedStyle", ref _ic4281[2010]), V.Undef, e_4278), "fill", ref _ic4281[2011]) is var _t4282 && Truthy(_t4282) ? _t4282 : ((V)("")));
m_4280 = InvokeC(f_4279, "match", ref _mc4283[308], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_4280)) {
V svg_4284 = default;
V g_4285 = default;
V cs_4286 = default;
svg_4284 = GetC(e_4278, "ownerSVGElement", ref _ic4281[2012]);
g_4285 = (svg_4284 is var _t4287 && !Truthy(_t4287) ? _t4287 : InvokeC(svg_4284, "querySelector", ref _mc4283[309], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_4280, 1)).S("\"]").End()))));
{
double i_4288 = 0;
i_4288 = 0D;
while (true) {
if (!(Truthy(((((i_4288 < 3D) ? V.True : V.False) is var _t4290 && !Truthy(_t4290) ? _t4290 : g_4285) is var _t4291 && !Truthy(_t4291) ? _t4291 : (!(Truthy(InvokeC(g_4285, "querySelector", ref _mc4283[310], ((V)("stop"))))) ? V.True : V.False))))) break;
V hr_4292 = default;
hr_4292 = InvokeC(((InvokeC(g_4285, "getAttribute", ref _mc4283[311], ((V)("href"))) is var _t4293 && Truthy(_t4293) ? _t4293 : InvokeC(g_4285, "getAttribute", ref _mc4283[312], ((V)("xlink:href")))) is var _t4294 && Truthy(_t4294) ? _t4294 : ((V)(""))), "slice", ref _mc4283[313], ((V)(1D)));
g_4285 = (Truthy(hr_4292) ? InvokeC(svg_4284, "querySelector", ref _mc4283[314], ((V)(JsStrBuf.Begin().S("[id=\"").V(hr_4292).S("\"]").End()))) : V.Null);
i_4288++;
}
}
cs_4286 = (Truthy(g_4285) ? InvokeC(InvokeC(new ArrBuilder().Spread(InvokeC(g_4285, "querySelectorAll", ref _mc4283[315], ((V)("stop")))).V, "map", ref _mc4283[316], FnTup((V _arrowThis4302, int _argc4295, V s_4301, V _a4298, V _a4299, V _a4300, V[] _rest4296) => {
IC[] _ic4303 = _ic;
return CallT(rgbP_88, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic4303[2014]), V.Undef, s_4301), "stopColor", ref _ic4303[2015]));
}, 1, "", true)), "filter", ref _mc4283[317], GV("Boolean", ref _ic4281[2013])) : Arr());
if (!(Truthy(GetLen(cs_4286)))) {
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc4283[319], Fn((V _arrowThis4311, int _argc4304, V i_4310, V _a4307, V _a4308, V _a4309, V[] _rest4305) => {
MC[] _mc4321 = _mc;
return ((V)((ToNum(InvokeC(cs_4286, "reduce", ref _mc4321[318], Fn((V _arrowThis4320, int _argc4312, V a_4318, V c_4319, V _a4316, V _a4317, V[] _rest4313) => {
return Add(a_4318, GetK(c_4319, i_4310));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(cs_4286)))));
}, 1, "", true)));
}
return Tup.Of((Call(rgbP_88, V.Undef, f_4279) is var _t4322 && Truthy(_t4322) ? _t4322 : Arr(((V)(200D)), ((V)(140D)), ((V)(100D)))));
} catch (System.Exception _ex4323) {
V x_4324 = default;
x_4324 = Caught(_ex4323);
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return default;
}, 1, "rgbOf", false);
hsl_90 = FnTup((V _self4325, int _argc4326, V _a4328, V _a4329, V _a4330, V _a4331, V[] _rest4327) => {
double mx_4339 = 0;
double mn_4340 = 0;
double l_4341 = 0;
double h_4342 = 0;
double s_4343 = 0;
V r_4334 = default;
V g_4336 = default;
V b_4338 = default;
if (_self4325.IsNullish) _self4325 = GlobalV;
{ V _t4332 = ListOf(_a4328);
{ V _t4333 = GetIdx(_t4332, 0D);
r_4334 = _t4333; }
{ V _t4335 = GetIdx(_t4332, 1D);
g_4336 = _t4335; }
{ V _t4337 = GetIdx(_t4332, 2D);
b_4338 = _t4337; }
}
r_4334 = ((V)((ToNum(r_4334) / 255D)));
g_4336 = ((V)((ToNum(g_4336) / 255D)));
b_4338 = ((V)((ToNum(b_4338) / 255D)));
mx_4339 = Max(ToNum(r_4334), ToNum(g_4336), ToNum(b_4338));
mn_4340 = Min(ToNum(r_4334), ToNum(g_4336), ToNum(b_4338));
l_4341 = ((mx_4339 + mn_4340) / 2D);
h_4342 = 0D;
s_4343 = 0D;
if ((mx_4339 != mn_4340)) {
double d_4344 = 0;
d_4344 = (mx_4339 - mn_4340);
s_4343 = ((l_4341 > 0.5) ? (d_4344 / ((2D - mx_4339) - mn_4340)) : (d_4344 / (mx_4339 + mn_4340)));
h_4342 = (SEqN(r_4334, mx_4339) ? (((ToNum(g_4336) - ToNum(b_4338)) / d_4344) + (Lt(g_4336, b_4338) ? 6D : 0D)) : (SEqN(g_4336, mx_4339) ? (((ToNum(b_4338) - ToNum(r_4334)) / d_4344) + 2D) : (((ToNum(r_4334) - ToNum(g_4336)) / d_4344) + 4D)));
h_4342 = (h_4342 / 6D);
}
return new Tup(((V)(h_4342)), ((V)(s_4343)), ((V)(l_4341)));
return default;
}, 1, "hsl", false);
hex_91 = Fn((V _self4345, int _argc4346, V _a4348, V _a4349, V _a4350, V _a4351, V[] _rest4347) => {
MC[] _mc4379 = _mc;
V f_4359 = default;
V h_4354 = default;
V s_4356 = default;
V l_4358 = default;
if (_self4345.IsNullish) _self4345 = GlobalV;
{ V _t4352 = ListOf(_a4348);
{ V _t4353 = GetIdx(_t4352, 0D);
h_4354 = _t4353; }
{ V _t4355 = GetIdx(_t4352, 1D);
s_4356 = _t4355; }
{ V _t4357 = GetIdx(_t4352, 2D);
l_4358 = _t4357; }
}
f_4359 = Fn((V _arrowThis4367, int _argc4360, V n_4366, V _a4363, V _a4364, V _a4365, V[] _rest4361) => {
double k_4368 = 0;
double a_4369 = 0;
k_4368 = (ToNum(Add(n_4366, ((V)((ToNum(h_4354) * 12D))))) % 12D);
a_4369 = (ToNum(s_4356) * Min(ToNum(l_4358), (1D - ToNum(l_4358))));
return ((V)(Round((255D * (ToNum(l_4358) - (a_4369 * Max((-1D), Min((k_4368 - 3D), (9D - k_4368), 1D))))))));
return default;
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(Arr(Call(f_4359, V.Undef, ((V)(0D))), Call(f_4359, V.Undef, ((V)(8D))), Call(f_4359, V.Undef, ((V)(4D)))), "map", ref _mc4379[322], Fn((V _arrowThis4377, int _argc4370, V v_4376, V _a4373, V _a4374, V _a4375, V[] _rest4371) => {
MC[] _mc4378 = _mc;
return InvokeC(InvokeC(v_4376, "toString", ref _mc4378[320], ((V)(16D))), "padStart", ref _mc4378[321], ((V)(2D)), ((V)("0")));
}, 1, "", true)), "join", ref _mc4379[323], ((V)("")))).End()));
return default;
}, 1, "hex", false);
lightSrc_95 = Fn((V _self4380, int _argc4381, V I_4387, V k_4388, V _a4385, V _a4386, V[] _rest4382) => {
MC[] _mc4407 = _mc;
IC[] _ic4390 = _ic;
V E_4389 = default;
if (_self4380.IsNullish) _self4380 = GlobalV;
E_4389 = (GetC(I_4387, "E", ref _ic4390[2016]) is var _t4391 && Truthy(_t4391) ? _t4391 : NewObj(0).V);
if (SEqS(k_4388, "head")) {
return GetC(E_4389, "skull", ref _ic4390[2017]);
}
if (SEqS(k_4388, "body")) {
return GetC(E_4389, "body", ref _ic4390[2018]);
}
if (SEqS(k_4388, "mane")) {
return GetC(E_4389, "mane", ref _ic4390[2019]);
}
if (SEqS(k_4388, "tail")) {
return GetC(E_4389, "tailF", ref _ic4390[2020]);
}
if ((SEqS(k_4388, "armL") || SEqS(k_4388, "armR"))) {
return (GetC(E_4389, "arms", ref _ic4390[2021]) is var _t4392 && !Truthy(_t4392) ? _t4392 : GetIdx(GetC(E_4389, "arms", ref _ic4390[2022]), (SEqS(k_4388, "armL") ? 0D : 1D)));
}
if ((SEqS(k_4388, "footL") || SEqS(k_4388, "footR"))) {
return ((GetC(E_4389, "feet", ref _ic4390[2023]) is var _t4393 && !Truthy(_t4393) ? _t4393 : GetIdx(GetC(E_4389, "feet", ref _ic4390[2024]), (SEqS(k_4388, "footL") ? 0D : 1D))) is var _t4394 && !Truthy(_t4394) ? _t4394 : GetC(GetIdx(GetC(E_4389, "feet", ref _ic4390[2025]), (SEqS(k_4388, "footL") ? 0D : 1D)), "f", ref _ic4390[2026]));
}
if ((SEqS(k_4388, "earL") || SEqS(k_4388, "earR"))) {
V e_4395 = default;
e_4395 = InvokeC((GetC(E_4389, "ears", ref _ic4390[2031]) is var _t4406 && Truthy(_t4406) ? _t4406 : Arr()), "find", ref _mc4407[324], Fn((V _arrowThis4403, int _argc4396, V x_4402, V _a4399, V _a4400, V _a4401, V[] _rest4397) => {
IC[] _ic4404 = _ic;
return (GetC(x_4402, "o", ref _ic4404[2027]) is var _t4405 && !Truthy(_t4405) ? _t4405 : (SEq(GetC(GetC(x_4402, "o", ref _ic4404[2028]), "parentNode", ref _ic4404[2029]), GetK(GetC(I_4387, "pg", ref _ic4404[2030]), k_4388)) ? V.True : V.False));
}, 1, "", true));
return (e_4395 is var _t4408 && !Truthy(_t4408) ? _t4408 : GetC(e_4395, "o", ref _ic4390[2032]));
}
return V.Null;
return default;
}, 2, "lightSrc", false);
applyLook_97 = Fn((V _self4409, int _argc4410, V I_4416, V _a4413, V _a4414, V _a4415, V[] _rest4411) => {
MC[] _mc4424 = _mc;
IC[] _ic4419 = _ic;
V LK_4417 = default;
V L_4418 = default;
if (_self4409.IsNullish) _self4409 = GlobalV;
LK_4417 = (!GetC(I_4416, "lookM", ref _ic4419[2034]).IsNullish ? GetC(I_4416, "lookM", ref _ic4419[2033]) : ((V)(LOOK_87)));
L_4418 = (Truthy(LK_4417) ? Object_assign(NewObj(0).V, (GetC(I_4416, "sceneL", ref _ic4419[2035]) is var _t4420 && Truthy(_t4420) ? _t4420 : LOOK0_85), (GetK(MODES_86, LK_4417) is var _t4421 && Truthy(_t4421) ? _t4421 : NewObj(0).V)) : V.Null);
if (Truthy((L_4418 is var _t4422 && !Truthy(_t4422) ? _t4422 : (SEq(GetC(L_4418, "lineC", ref _ic4419[2036]), V.Null) ? V.True : V.False)))) {
Delete(L_4418, "lineC");
}
if (Truthy(((L_4418 is var _t4423 && !Truthy(_t4423) ? _t4423 : (GetC(L_4418, "face", ref _ic4419[2037]).IsNullish ? V.True : V.False)) is var _t4425 && !Truthy(_t4425) ? _t4425 : InvokeC(FACE_96, "has", ref _mc4424[325], GetC(I_4416, "key", ref _ic4419[2038]))))) {
SetC(L_4418, "face", InvokeC(FACE_96, "get", ref _mc4424[326], GetC(I_4416, "key", ref _ic4419[2039])), ref _ic4419[2040]);
}
SetC(I_4416, "curL", L_4418, ref _ic4419[2041]);
if (Truthy(GetC(I_4416, "root", ref _ic4419[2042]))) {
Call(setLight_104, V.Undef, I_4416, L_4418);
}
SetC(I_4416, "olDirty", ((V)(1D)), ref _ic4419[2043]);
return default;
}, 1, "applyLook", false);
faceLines_98 = Fn((V _self4426, int _argc4427, V I_4433, V L_4434, V _a4431, V _a4432, V[] _rest4428) => {
MC[] _mc4463 = _mc;
IC[] _ic4439 = _ic;
V E_4435 = default;
V fw_4436 = default;
V NS_4437 = default;
V one_4438 = default;
if (_self4426.IsNullish) _self4426 = GlobalV;
E_4435 = (GetC(I_4433, "E", ref _ic4439[2044]) is var _t4440 && Truthy(_t4440) ? _t4440 : NewObj(0).V);
fw_4436 = ((L_4434 is var _t4441 && !Truthy(_t4441) ? _t4441 : GetC(L_4434, "face", ref _ic4439[2045])) is var _t4442 && Truthy(_t4442) ? _t4442 : ((V)(0D)));
NS_4437 = ((V)("http://www.w3.org/2000/svg"));
SetC(I_4433, "faceW", fw_4436, ref _ic4439[2046]);
one_4438 = Fn((V _arrowThis4451, int _argc4443, V e_4449, V w_4450, V _a4447, V _a4448, V[] _rest4444) => {
MC[] _mc4452 = _mc;
if (!(Truthy(e_4449))) {
return default;
}
if (Truthy(fw_4436)) {
InvokeC(e_4449, "setAttribute", ref _mc4452[327], ((V)("stroke")), Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, e_4449)));
InvokeC(e_4449, "setAttribute", ref _mc4452[328], ((V)("stroke-width")), ((V)(H423(ToNum(w_4450)))));
InvokeC(e_4449, "setAttribute", ref _mc4452[329], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4449, "setAttribute", ref _mc4452[330], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4452[332], Fn((V _arrowThis4460, int _argc4453, V a_4459, V _a4456, V _a4457, V _a4458, V[] _rest4454) => {
MC[] _mc4461 = _mc;
return InvokeC(e_4449, "removeAttribute", ref _mc4461[331], a_4459);
}, 1, "", true));
}
return default;
}, 2, "", true);
Call(one_4438, V.Undef, GetC(E_4435, "nose", ref _ic4439[2047]), ((V)((ToNum(fw_4436) * 1.7))));
Call(one_4438, V.Undef, GetC(E_4435, "mopen", ref _ic4439[2048]), ((V)((ToNum(fw_4436) * 1.7))));
if (Truthy(GetC(E_4435, "muzzle", ref _ic4439[2049]))) {
Call(one_4438, V.Undef, GetC(E_4435, "muzzle", ref _ic4439[2050]), ((V)((ToNum(fw_4436) * 1.6))));
if (Truthy(fw_4436)) {
InvokeC(GetC(E_4435, "muzzle", ref _ic4439[2053]), "setAttribute", ref _mc4463[333], ((V)("stroke")), Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, (GetC(E_4435, "skull", ref _ic4439[2051]) is var _t4462 && Truthy(_t4462) ? _t4462 : GetC(E_4435, "muzzle", ref _ic4439[2052])))));
InvokeC(GetC(E_4435, "muzzle", ref _ic4439[2054]), "setAttribute", ref _mc4463[334], ((V)("stroke-opacity")), ((V)("0.5")));
} else {
InvokeC(GetC(E_4435, "muzzle", ref _ic4439[2055]), "removeAttribute", ref _mc4463[335], ((V)("stroke-opacity")));
}
}
if (Truthy(GetC(E_4435, "mouth", ref _ic4439[2056]))) {
if (GetC(I_4433, "mouthW0", ref _ic4439[2057]).IsNullish) {
SetC(I_4433, "mouthW0", (InvokeC(GetC(E_4435, "mouth", ref _ic4439[2058]), "getAttribute", ref _mc4463[336], ((V)("stroke-width"))) is var _t4464 && Truthy(_t4464) ? _t4464 : ((V)("1.2"))), ref _ic4439[2059]);
}
InvokeC(GetC(E_4435, "mouth", ref _ic4439[2063]), "setAttribute", ref _mc4463[337], ((V)("stroke-width")), (Truthy(fw_4436) ? ((V)(H423(Max(ToNum(GetC(I_4433, "mouthW0", ref _ic4439[2060])), (ToNum(GetC(I_4433, "mouthW0", ref _ic4439[2061])) + (ToNum(fw_4436) * 0.55)))))) : GetC(I_4433, "mouthW0", ref _ic4439[2062])));
}
InvokeC((GetC(E_4435, "eyes", ref _ic4439[2077]) is var _t4489 && Truthy(_t4489) ? _t4489 : Arr()), "forEach", ref _mc4463[343], Fn((V _arrowThis4472, int _argc4465, V o_4471, V _a4468, V _a4469, V _a4470, V[] _rest4466) => {
MC[] _mc4475 = _mc;
IC[] _ic4473 = _ic;
if (!(Truthy(GetC(o_4471, "e", ref _ic4473[2064])))) {
return default;
}
if (Truthy(((!(Truthy(GetC(o_4471, "ring", ref _ic4473[2065]))) ? V.True : V.False) is var _t4474 && !Truthy(_t4474) ? _t4474 : fw_4436))) {
SetC(o_4471, "ring", InvokeC(GV("document", ref _ic4473[2066]), "createElementNS", ref _mc4475[338], NS_4437, ((V)("path"))), ref _ic4473[2067]);
InvokeC(Arr(((V)("fill")), ((V)("none")), ((V)("stroke-linecap")), ((V)("round")), ((V)("stroke-linejoin")), ((V)("round")), ((V)("pointer-events")), ((V)("none")), ((V)("data-lt")), ((V)("1"))), "reduce", ref _mc4475[340], Fn((V _arrowThis4486, int _argc4476, V k_4482, V v_4483, V i_4484, V a_4485, V[] _rest4477) => {
MC[] _mc4488 = _mc;
IC[] _ic4487 = _ic;
if (NumTruthy((ToNum(i_4484) % 2D))) {
InvokeC(GetC(o_4471, "ring", ref _ic4487[2068]), "setAttribute", ref _mc4488[339], GetIdx(a_4485, (ToNum(i_4484) - 1D)), v_4483);
}
return k_4482;
return default;
}, 4, "", true), ((V)(0D)));
InvokeC(GetC(o_4471, "e", ref _ic4473[2070]), "before", ref _mc4475[341], GetC(o_4471, "ring", ref _ic4473[2069]));
SetC(o_4471, "ringD", V.Null, ref _ic4473[2071]);
}
if (Truthy(GetC(o_4471, "ring", ref _ic4473[2072]))) {
SetC(GetC(GetC(o_4471, "ring", ref _ic4473[2073]), "style", ref _ic4473[2074]), "display", ((V)((Truthy(fw_4436) ? "" : "none"))), ref _ic4473[2075]);
InvokeC(GetC(o_4471, "ring", ref _ic4473[2076]), "setAttribute", ref _mc4475[342], ((V)("stroke")), ((V)("#1c1024")));
}
return default;
}, 1, "", true));
return default;
}, 2, "faceLines", false);
sqSvgPt_99 = Fn((V _self4490, int _argc4491, V e_4497, V x_4498, V y_4499, V _a4496, V[] _rest4492) => {
MC[] _mc4503 = _mc;
IC[] _ic4502 = _ic;
V s_4500 = default;
V q_4501 = default;
if (_self4490.IsNullish) _self4490 = GlobalV;
s_4500 = GetC(e_4497, "ownerSVGElement", ref _ic4502[2078]);
if ((!(Truthy(s_4500)) || !(Truthy(GetC(s_4500, "createSVGPoint", ref _ic4502[2079]))))) {
return New(GV("DOMPoint", ref _ic4502[2080]), x_4498, y_4499);
}
q_4501 = InvokeC(s_4500, "createSVGPoint", ref _mc4503[344]);
SetC(q_4501, "x", x_4498, ref _ic4502[2081]);
SetC(q_4501, "y", y_4499, ref _ic4502[2082]);
return q_4501;
return default;
}, 3, "sqSvgPt", false);
outlineEls_100 = Fn((V _self4504, int _argc4505, V I_4511, V _a4508, V _a4509, V _a4510, V[] _rest4506) => {
MC[] _mc4536 = _mc;
IC[] _ic4534 = _ic;
V root_4512 = default;
V els_4513 = default;
V info_4514 = default;
V all_4515 = default;
V late_4516 = default;
V tubes_4517 = default;
V filledT_4518 = default;
V rb_4519 = default;
double RA_4520 = 0;
V each_4521 = default;
V RSE_4522 = default;
V PART_4523 = default;
V roleOf_4524 = default;
V footOf_4525 = default;
V BE_4526 = default;
V fillA_4527 = default;
V @out_4528 = default;
V R0_4529 = default;
V rs_4530 = default;
V grp_4531 = default;
double ci_4532 = 0;
V tb_4533 = default;
if (_self4504.IsNullish) _self4504 = GlobalV;
root_4512 = (GetC(I_4511, "root", ref _ic4534[2083]) is var _t4535 && Truthy(_t4535) ? _t4535 : GetC(I_4511, "art", ref _ic4534[2084]));
if (((!(Truthy(root_4512)) || !(Truthy(GetC(root_4512, "getCTM", ref _ic4534[2085])))) || !(Truthy(InvokeC(root_4512, "getCTM", ref _mc4536[345]))))) {
return V.Null;
}
els_4513 = InvokeC(new ArrBuilder().Spread(InvokeC(root_4512, "querySelectorAll", ref _mc4536[347], ((V)("path,ellipse,circle,rect,polygon")))).V, "filter", ref _mc4536[348], Fn((V _arrowThis4544, int _argc4537, V e_4543, V _a4540, V _a4541, V _a4542, V[] _rest4538) => {
MC[] _mc4545 = _mc;
return (!(Truthy(InvokeC(e_4543, "closest", ref _mc4545[346], ((V)("defs,clipPath,mask,pattern,[data-lt],[data-nol]"))))) ? V.True : V.False);
}, 1, "", true));
info_4514 = Arr();
all_4515 = Arr();
late_4516 = Arr();
tubes_4517 = Arr();
filledT_4518 = New(GV("Set", ref _ic4534[2086]));
rb_4519 = InvokeC(root_4512, "getBoundingClientRect", ref _mc4536[349]);
RA_4520 = Max(1D, (ToNum(GetC(rb_4519, "width", ref _ic4534[2087])) * ToNum(GetC(rb_4519, "height", ref _ic4534[2088]))));
each_4521 = Arr();
RSE_4522 = Call(Fn((V _arrowThis4553, int _argc4546, V q_4552, V _a4549, V _a4550, V _a4551, V[] _rest4547) => {
IC[] _ic4554 = _ic;
return (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(q_4552, "a", ref _ic4554[2089])) * ToNum(GetC(q_4552, "d", ref _ic4554[2090]))) - (ToNum(GetC(q_4552, "b", ref _ic4554[2091])) * ToNum(GetC(q_4552, "c", ref _ic4554[2092])))))))) is var _t4555 && Truthy(_t4555) ? _t4555 : ((V)(1D)));
}, 1, "", true), V.Undef, InvokeC(root_4512, "getCTM", ref _mc4536[350]));
PART_4523 = New(GV("Set", ref _ic4534[2093]), Arr(((V)("head")), ((V)("arm")), ((V)("hand")), ((V)("foot")), ((V)("leg")), ((V)("wing")), ((V)("tail")), ((V)("earF")), ((V)("earP")), ((V)("pup"))));
roleOf_4524 = New(GV("Map", ref _ic4534[2094]));
InvokeC((GetC(I_4511, "items", ref _ic4534[2099]) is var _t4568 && Truthy(_t4568) ? _t4568 : Arr()), "forEach", ref _mc4536[354], Fn((V _arrowThis4563, int _argc4556, V q_4562, V _a4559, V _a4560, V _a4561, V[] _rest4557) => {
MC[] _mc4566 = _mc;
IC[] _ic4564 = _ic;
if (Truthy((q_4562 is var _t4565 && !Truthy(_t4565) ? _t4565 : GetC(q_4562, "e", ref _ic4564[2095])))) {
InvokeC(roleOf_4524, "set", ref _mc4566[353], GetC(q_4562, "e", ref _ic4564[2096]), (InvokeC(PART_4523, "has", ref _mc4566[351], GetC(q_4562, "role", ref _ic4564[2097])) is var _t4567 && Truthy(_t4567) ? _t4567 : InvokeC(PART_4523, "has", ref _mc4566[352], GetC(q_4562, "pet", ref _ic4564[2098]))));
}
return default;
}, 1, "", true));
footOf_4525 = New(GV("Map", ref _ic4534[2100]));
BE_4526 = ((!(Truthy(GetC(I_4511, "generic", ref _ic4534[2101]))) ? V.True : V.False) is var _t4569 && !Truthy(_t4569) ? _t4569 : GetC(I_4511, "E", ref _ic4534[2102]));
if (Truthy(BE_4526)) {
InvokeC(InvokeC(Arr(GetC(BE_4526, "skull", ref _ic4534[2106]), GetC(BE_4526, "tailF", ref _ic4534[2107])), "concat", ref _mc4536[357], (GetC(BE_4526, "arms", ref _ic4534[2103]) is var _t4579 && Truthy(_t4579) ? _t4579 : Arr()), InvokeC((GetC(BE_4526, "ears", ref _ic4534[2105]) is var _t4590 && Truthy(_t4590) ? _t4590 : Arr()), "map", ref _mc4536[356], Fn((V _arrowThis4587, int _argc4580, V x_4586, V _a4583, V _a4584, V _a4585, V[] _rest4581) => {
IC[] _ic4588 = _ic;
return (x_4586 is var _t4589 && !Truthy(_t4589) ? _t4589 : GetC(x_4586, "o", ref _ic4588[2104]));
}, 1, "", true))), "forEach", ref _mc4536[358], Fn((V _arrowThis4577, int _argc4570, V e_4576, V _a4573, V _a4574, V _a4575, V[] _rest4571) => {
MC[] _mc4578 = _mc;
if (Truthy(e_4576)) {
InvokeC(roleOf_4524, "set", ref _mc4578[355], e_4576, (true ? V.True : V.False));
}
return default;
}, 1, "", true));
InvokeC((GetC(BE_4526, "feet", ref _ic4534[2111]) is var _t4603 && Truthy(_t4603) ? _t4603 : Arr()), "forEach", ref _mc4536[361], Fn((V _arrowThis4599, int _argc4591, V f_4597, V i_4598, V _a4595, V _a4596, V[] _rest4592) => {
MC[] _mc4602 = _mc;
IC[] _ic4600 = _ic;
if (Truthy((f_4597 is var _t4601 && !Truthy(_t4601) ? _t4601 : GetC(f_4597, "f", ref _ic4600[2108])))) {
InvokeC(roleOf_4524, "set", ref _mc4602[359], GetC(f_4597, "f", ref _ic4600[2109]), (true ? V.True : V.False));
InvokeC(footOf_4525, "set", ref _mc4602[360], GetC(f_4597, "f", ref _ic4600[2110]), ((V)((Truthy(i_4598) ? "footR" : "footL"))));
}
return default;
}, 2, "", true));
if (Truthy(GetC(BE_4526, "collar", ref _ic4534[2112]))) {
InvokeC(roleOf_4524, "set", ref _mc4536[362], GetC(BE_4526, "collar", ref _ic4534[2113]), (true ? V.True : V.False));
}
}
fillA_4527 = Fn((V _arrowThis4612, int _argc4604, V e_4610, V cs_4611, V _a4608, V _a4609, V[] _rest4605) => {
MC[] _mc4617 = _mc;
IC[] _ic4615 = _ic;
double a_4613 = 0;
V m_4614 = default;
a_4613 = ToNum(GetC(cs_4611, "fillOpacity", ref _ic4615[2114]));
m_4614 = InvokeC((GetC(cs_4611, "fill", ref _ic4615[2115]) is var _t4616 && Truthy(_t4616) ? _t4616 : ((V)(""))), "match", ref _mc4617[363], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_4614)) {
V svg_4618 = default;
V g_4619 = default;
V st_4620 = default;
svg_4618 = GetC(e_4610, "ownerSVGElement", ref _ic4615[2116]);
g_4619 = (svg_4618 is var _t4621 && !Truthy(_t4621) ? _t4621 : InvokeC(svg_4618, "querySelector", ref _mc4617[364], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_4614, 1)).S("\"]").End()))));
st_4620 = (Truthy(g_4619) ? new ArrBuilder().Spread(InvokeC(g_4619, "querySelectorAll", ref _mc4617[365], ((V)("stop")))).V : Arr());
if (Truthy(GetLen(st_4620))) {
a_4613 = (a_4613 * (ToNum(InvokeC(st_4620, "reduce", ref _mc4617[366], Fn((V _arrowThis4630, int _argc4622, V t_4628, V x_4629, V _a4626, V _a4627, V[] _rest4623) => {
IC[] _ic4631 = _ic;
return Add(t_4628, ((V)(ToNum(GetC(Call(GV("getComputedStyle", ref _ic4631[2117]), V.Undef, x_4629), "stopOpacity", ref _ic4631[2118])))));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(st_4620))));
}
}
return ((V)(a_4613));
return default;
}, 2, "", true);
InvokeC(els_4513, "forEach", ref _mc4536[387], Fn((V _arrowThis4639, int _argc4632, V e_4638, V _a4635, V _a4636, V _a4637, V[] _rest4633) => {
MC[] _mc4655 = _mc;
IC[] _ic4651 = _ic;
V cs_4640 = default;
double op_4641 = 0;
V cl_4642 = default;
V a_4643 = default;
V hid_4644 = default;
V ctm_4645 = default;
double fa_4646 = 0;
V it_4647 = default;
V olg_4648 = default;
V ss_4649 = default;
V r_4650 = default;
cs_4640 = Call(GV("getComputedStyle", ref _ic4651[2119]), V.Undef, e_4638);
if ((!(Truthy(GetC(cs_4640, "fill", ref _ic4651[2120]))) || SEqS(GetC(cs_4640, "fill", ref _ic4651[2121]), "none"))) {
if (Truthy(((((((SEqS(GetC(e_4638, "tagName", ref _ic4651[2122]), "path") ? V.True : V.False) is var _t4652 && !Truthy(_t4652) ? _t4652 : GetC(cs_4640, "stroke", ref _ic4651[2123])) is var _t4653 && !Truthy(_t4653) ? _t4653 : (!SEqS(GetC(cs_4640, "stroke", ref _ic4651[2124]), "none") ? V.True : V.False)) is var _t4654 && !Truthy(_t4654) ? _t4654 : ((!(Truthy(GetC(cs_4640, "strokeDasharray", ref _ic4651[2125]))) || SEqS(GetC(cs_4640, "strokeDasharray", ref _ic4651[2126]), "none")) ? V.True : V.False)) is var _t4656 && !Truthy(_t4656) ? _t4656 : (!(Truthy(InvokeC(e_4638, "getAttribute", ref _mc4655[367], ((V)("clip-path"))))) ? V.True : V.False)) is var _t4657 && !Truthy(_t4657) ? _t4657 : (!(Truthy(InvokeC(e_4638, "getAttribute", ref _mc4655[368], ((V)("mask"))))) ? V.True : V.False)))) {
PushC(tubes_4517, ref _mc4655[369], e_4638);
}
return default;
}
if (SEqS(GetC(cs_4640, "visibility", ref _ic4651[2127]), "hidden")) {
return default;
}
op_4641 = (SEqS(GetC(cs_4640, "display", ref _ic4651[2129]), "none") ? 0D : ToNum(GetC(cs_4640, "opacity", ref _ic4651[2128])));
cl_4642 = (!(!(Truthy((InvokeC(e_4638, "getAttribute", ref _mc4655[370], ((V)("clip-path"))) is var _t4658 && Truthy(_t4658) ? _t4658 : InvokeC(e_4638, "getAttribute", ref _mc4655[371], ((V)("mask"))))))) ? V.True : V.False);
a_4643 = GetC(e_4638, "parentNode", ref _ic4651[2130]);
hid_4644 = (SEqS(GetC(cs_4640, "display", ref _ic4651[2131]), "none") ? V.True : V.False);
while (Truthy(((a_4643 is var _t4659 && !Truthy(_t4659) ? _t4659 : (!SEq(a_4643, root_4512) ? V.True : V.False)) is var _t4660 && !Truthy(_t4660) ? _t4660 : (SEqN(GetC(a_4643, "nodeType", ref _ic4651[2132]), 1D) ? V.True : V.False)))) {
V s2_4661 = default;
if (Truthy((((InvokeC(a_4643, "getAttribute", ref _mc4655[372], ((V)("clip-path"))) is var _t4662 && Truthy(_t4662) ? _t4662 : InvokeC(a_4643, "getAttribute", ref _mc4655[373], ((V)("mask")))) is var _t4665 && !Truthy(_t4665) ? _t4665 : (!(Truthy(((BE_4526 is var _t4663 && !Truthy(_t4663) ? _t4663 : InvokeC(roleOf_4524, "get", ref _mc4655[374], e_4638)) is var _t4664 && !Truthy(_t4664) ? _t4664 : (SEq(GetC(a_4643, "parentNode", ref _ic4651[2133]), root_4512) ? V.True : V.False)))) ? V.True : V.False)) is var _t4667 && !Truthy(_t4667) ? _t4667 : (!(Truthy((InvokeC(roleOf_4524, "get", ref _mc4655[375], e_4638) is var _t4666 && !Truthy(_t4666) ? _t4666 : InvokeC(a_4643, "hasAttribute", ref _mc4655[376], ((V)("data-olm")))))) ? V.True : V.False)))) {
cl_4642 = (true ? V.True : V.False);
}
s2_4661 = Call(GV("getComputedStyle", ref _ic4651[2134]), V.Undef, a_4643);
if (SEqS(GetC(s2_4661, "display", ref _ic4651[2135]), "none")) {
hid_4644 = (true ? V.True : V.False);
break;
}
op_4641 = (op_4641 * ToNum(GetC(s2_4661, "opacity", ref _ic4651[2136])));
a_4643 = GetC(a_4643, "parentNode", ref _ic4651[2137]);
}
if (Truthy((hid_4644 is var _t4668 && Truthy(_t4668) ? _t4668 : ((op_4641 < 0.5) ? V.True : V.False)))) {
if (!(Truthy(cl_4642))) {
PushC(late_4516, ref _mc4655[377], e_4638);
}
return default;
}
ctm_4645 = InvokeC(e_4638, "getCTM", ref _mc4655[378]);
if (!(Truthy(ctm_4645))) {
return default;
}
fa_4646 = (ToNum(Call(fillA_4527, V.Undef, e_4638, cs_4640)) * op_4641);
it_4647 = Lit(ref _sh[38], _ln[38], e_4638, ctm_4645, InvokeC(ctm_4645, "inverse", ref _mc4655[379]), GetLen(all_4515));
if ((fa_4646 >= 0.35)) {
PushC(all_4515, ref _mc4655[380], it_4647);
}
olg_4648 = ((!(Truthy(cl_4642)) ? V.True : V.False) is var _t4669 && !Truthy(_t4669) ? _t4669 : InvokeC(e_4638, "closest", ref _mc4655[381], ((V)("[data-ol]"))));
if (Truthy((olg_4648 is var _t4670 && !Truthy(_t4670) ? _t4670 : ((fa_4646 >= 0.6) ? V.True : V.False)))) {
PushC(each_4521, ref _mc4655[384], Lit(ref _sh[39], _ln[39], e_4638, (Call(rgbP_88, V.Undef, InvokeC(olg_4648, "getAttribute", ref _mc4655[382], ((V)("data-olc")))) is var _t4671 && Truthy(_t4671) ? _t4671 : Call(rgbOf_89, V.Undef, e_4638)), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(ctm_4645, "a", ref _ic4651[2138])) * ToNum(GetC(ctm_4645, "d", ref _ic4651[2139]))) - (ToNum(GetC(ctm_4645, "b", ref _ic4651[2140])) * ToNum(GetC(ctm_4645, "c", ref _ic4651[2141])))))) / ToNum(RSE_4522)))) is var _t4672 && Truthy(_t4672) ? _t4672 : ((V)(1D))), (true ? V.True : V.False), (((V)(ToNum(InvokeC(olg_4648, "getAttribute", ref _mc4655[383], ((V)("data-ol")))))) is var _t4673 && Truthy(_t4673) ? _t4673 : ((V)(1D)))));
return default;
}
ss_4649 = (((((!(Truthy(cl_4642)) && (fa_4646 >= 0.6)) ? V.True : V.False) is var _t4674 && !Truthy(_t4674) ? _t4674 : GetC(cs_4640, "stroke", ref _ic4651[2142])) is var _t4675 && !Truthy(_t4675) ? _t4675 : (!SEqS(GetC(cs_4640, "stroke", ref _ic4651[2143]), "none") ? V.True : V.False)) is var _t4676 && !Truthy(_t4676) ? _t4676 : (SEq(GetC(cs_4640, "stroke", ref _ic4651[2144]), GetC(cs_4640, "fill", ref _ic4651[2145])) ? V.True : V.False));
if (Truthy(ss_4649)) {
SetC(it_4647, "ss", ((V)(1D)), ref _ic4651[2146]);
}
if (Truthy(((cl_4642 is var _t4677 && Truthy(_t4677) ? _t4677 : ((fa_4646 < 0.6) ? V.True : V.False)) is var _t4680 && Truthy(_t4680) ? _t4680 : ((GetC(cs_4640, "stroke", ref _ic4651[2147]) is var _t4678 && !Truthy(_t4678) ? _t4678 : (!SEqS(GetC(cs_4640, "stroke", ref _ic4651[2148]), "none") ? V.True : V.False)) is var _t4679 && !Truthy(_t4679) ? _t4679 : (!(Truthy(ss_4649)) ? V.True : V.False))))) {
return default;
}
r_4650 = InvokeC(e_4638, "getBoundingClientRect", ref _mc4655[385]);
if (((ToNum(GetC(r_4650, "width", ref _ic4651[2149])) * ToNum(GetC(r_4650, "height", ref _ic4651[2150]))) < (RA_4520 * 0.004))) {
return default;
}
PushC(info_4514, ref _mc4655[386], it_4647);
return default;
}, 1, "", true));
@out_4528 = Arr();
R0_4529 = InvokeC(root_4512, "getCTM", ref _mc4536[388]);
rs_4530 = (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(R0_4529, "a", ref _ic4534[2151])) * ToNum(GetC(R0_4529, "d", ref _ic4534[2152]))) - (ToNum(GetC(R0_4529, "b", ref _ic4534[2153])) * ToNum(GetC(R0_4529, "c", ref _ic4534[2154])))))))) is var _t4681 && Truthy(_t4681) ? _t4681 : ((V)(1D)));
InvokeC(info_4514, "forEach", ref _mc4536[402], Fn((V _arrowThis4690, int _argc4682, V it_4688, V i_4689, V _a4686, V _a4687, V[] _rest4683) => {
MC[] _mc4699 = _mc;
IC[] _ic4698 = _ic;
V len_4691 = default;
V bb_4692 = default;
double N_4693 = 0;
double cov_4694 = 0;
V under_4695 = default;
V bx_4696 = default;
V by_4697 = default;
len_4691 = ((V)(0D));
bb_4692 = V.Null;
try {
len_4691 = InvokeC(GetC(it_4688, "e", ref _ic4698[2155]), "getTotalLength", ref _mc4699[389]);
bb_4692 = InvokeC(GetC(it_4688, "e", ref _ic4698[2156]), "getBBox", ref _mc4699[390]);
} catch (System.Exception _ex4700) {
V x_4701 = default;
x_4701 = Caught(_ex4700);

}
if ((!(Truthy(len_4691)) || !(Truthy(bb_4692)))) {
return default;
}
N_4693 = 28D;
cov_4694 = 0D;
under_4695 = InvokeC(all_4515, "slice", ref _mc4699[391], ((V)(0D)), GetC(it_4688, "idx", ref _ic4698[2157]));
bx_4696 = Add(GetC(bb_4692, "x", ref _ic4698[2158]), ((V)((ToNum(GetC(bb_4692, "width", ref _ic4698[2159])) / 2D))));
by_4697 = Add(GetC(bb_4692, "y", ref _ic4698[2160]), ((V)((ToNum(GetC(bb_4692, "height", ref _ic4698[2161])) / 2D))));
{
double j_4702 = 0;
j_4702 = 0D;
while (true) {
if (!((j_4702 < N_4693))) break;
V p0_4704 = default;
double vx_4705 = 0;
double vy_4706 = 0;
V vl_4707 = default;
double nd_4708 = 0;
V sp_4709 = default;
p0_4704 = InvokeC(GetC(it_4688, "e", ref _ic4698[2162]), "getPointAtLength", ref _mc4699[392], ((V)(((ToNum(len_4691) * (j_4702 + 0.5)) / N_4693))));
vx_4705 = (ToNum(bx_4696) - ToNum(GetC(p0_4704, "x", ref _ic4698[2163])));
vy_4706 = (ToNum(by_4697) - ToNum(GetC(p0_4704, "y", ref _ic4698[2164])));
vl_4707 = (((V)(Hypot(vx_4705, vy_4706))) is var _t4710 && Truthy(_t4710) ? _t4710 : ((V)(1D)));
nd_4708 = Min(1.2, (ToNum(vl_4707) * 0.5));
sp_4709 = InvokeC(New(GV("DOMPoint", ref _ic4698[2168]), Add(GetC(p0_4704, "x", ref _ic4698[2166]), ((V)(((vx_4705 / ToNum(vl_4707)) * nd_4708)))), Add(GetC(p0_4704, "y", ref _ic4698[2167]), ((V)(((vy_4706 / ToNum(vl_4707)) * nd_4708))))), "matrixTransform", ref _mc4699[393], GetC(it_4688, "ctm", ref _ic4698[2165]));
{
double k_4711 = 0;
k_4711 = 0D;
while (true) {
if (!(Lt(((V)(k_4711)), GetLen(under_4695)))) break;
V lp_4713 = default;
if (Truthy(((GetC(it_4688, "ss", ref _ic4698[2169]) is var _t4714 && !Truthy(_t4714) ? _t4714 : GetC(GetIdx(under_4695, k_4711), "ss", ref _ic4698[2170])) is var _t4715 && !Truthy(_t4715) ? _t4715 : (SEq(GetC(GetC(GetIdx(under_4695, k_4711), "e", ref _ic4698[2171]), "parentNode", ref _ic4698[2172]), GetC(GetC(it_4688, "e", ref _ic4698[2173]), "parentNode", ref _ic4698[2174])) ? V.True : V.False)))) {
goto _cont4712;
}
lp_4713 = InvokeC(sp_4709, "matrixTransform", ref _mc4699[394], GetC(GetIdx(under_4695, k_4711), "inv", ref _ic4698[2175]));
if (Truthy(InvokeC(GetC(GetIdx(under_4695, k_4711), "e", ref _ic4698[2179]), "isPointInFill", ref _mc4699[395], Call(sqSvgPt_99, V.Undef, GetC(GetIdx(under_4695, k_4711), "e", ref _ic4698[2176]), GetC(lp_4713, "x", ref _ic4698[2177]), GetC(lp_4713, "y", ref _ic4698[2178]))))) {
cov_4694++;
break;
}
_cont4712: ;
k_4711++;
}
}
j_4702++;
}
}
if (Truthy(GetC(it_4688, "ss", ref _ic4698[2180]))) {
if (Truthy(((((cov_4694 / N_4693) < 0.88) ? V.True : V.False) is var _t4716 && Truthy(_t4716) ? _t4716 : InvokeC(roleOf_4524, "get", ref _mc4699[396], GetC(it_4688, "e", ref _ic4698[2181]))))) {
PushC(tubes_4517, ref _mc4699[397], GetC(it_4688, "e", ref _ic4698[2182]));
InvokeC(filledT_4518, "add", ref _mc4699[398], GetC(it_4688, "e", ref _ic4698[2183]));
}
return default;
}
if (Truthy(((((cov_4694 / N_4693) < 0.88) ? V.True : V.False) is var _t4717 && Truthy(_t4717) ? _t4717 : InvokeC(roleOf_4524, "get", ref _mc4699[399], GetC(it_4688, "e", ref _ic4698[2184]))))) {
PushC(@out_4528, ref _mc4699[401], Lit(ref _sh[40], _ln[40], GetC(it_4688, "e", ref _ic4698[2185]), Call(rgbOf_89, V.Undef, GetC(it_4688, "e", ref _ic4698[2186])), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(GetC(it_4688, "ctm", ref _ic4698[2187]), "a", ref _ic4698[2188])) * ToNum(GetC(GetC(it_4688, "ctm", ref _ic4698[2189]), "d", ref _ic4698[2190]))) - (ToNum(GetC(GetC(it_4688, "ctm", ref _ic4698[2191]), "b", ref _ic4698[2192])) * ToNum(GetC(GetC(it_4688, "ctm", ref _ic4698[2193]), "c", ref _ic4698[2194])))))) / ToNum(rs_4530)))) is var _t4718 && Truthy(_t4718) ? _t4718 : ((V)(1D))), (((cov_4694 / N_4693) >= 0.88) ? V.True : V.False), InvokeC(footOf_4525, "get", ref _mc4699[400], GetC(it_4688, "e", ref _ic4698[2195]))));
}
return default;
}, 2, "", true));
grp_4531 = New(GV("Map", ref _ic4534[2196]));
InvokeC(@out_4528, "forEach", ref _mc4536[410], Fn((V _arrowThis4726, int _argc4719, V o_4725, V _a4722, V _a4723, V _a4724, V[] _rest4720) => {
MC[] _mc4730 = _mc;
IC[] _ic4728 = _ic;
V k_4727 = default;
k_4727 = ((V)(JsStrBuf.Begin().V(((GetC(GetC(o_4725, "e", ref _ic4728[2197]), "parentNode", ref _ic4728[2198]) is var _t4729 && !Truthy(_t4729) ? _t4729 : GetC(GetC(GetC(o_4725, "e", ref _ic4728[2199]), "parentNode", ref _ic4728[2200]), "__olk", ref _ic4728[2201])) is var _t4731 && Truthy(_t4731) ? _t4731 : SetC(GetC(GetC(o_4725, "e", ref _ic4728[2203]), "parentNode", ref _ic4728[2204]), "__olk", InvokeC(GV("Math", ref _ic4728[2202]), "random", ref _mc4730[403]), ref _ic4728[2205]))).S(":").V(InvokeC(InvokeC(GetC(o_4725, "col", ref _ic4728[2206]), "map", ref _mc4730[404], Fn((V _arrowThis4739, int _argc4732, V v_4738, V _a4735, V _a4736, V _a4737, V[] _rest4733) => {
return ((V)(Round((ToNum(v_4738) / 22D))));
}, 1, "", true)), "join", ref _mc4730[405], ((V)(",")))).End()));
PushC((InvokeC(grp_4531, "get", ref _mc4730[406], k_4727) is var _t4740 && Truthy(_t4740) ? _t4740 : InvokeC(InvokeC(grp_4531, "set", ref _mc4730[407], k_4727, Arr()), "get", ref _mc4730[408], k_4727)), ref _mc4730[409], o_4725);
return default;
}, 1, "", true));
ci_4532 = 0D;
InvokeC(grp_4531, "forEach", ref _mc4536[412], Fn((V _arrowThis4748, int _argc4741, V list_4747, V _a4744, V _a4745, V _a4746, V[] _rest4742) => {
MC[] _mc4758 = _mc;
if (GeN(GetLen(list_4747), 5D)) {
ci_4532++;
InvokeC(list_4747, "forEach", ref _mc4758[411], Fn((V _arrowThis4756, int _argc4749, V o_4755, V _a4752, V _a4753, V _a4754, V[] _rest4750) => {
IC[] _ic4757 = _ic;
SetC(o_4755, "cl", ((V)(ci_4532)), ref _ic4757[2207]);
return default;
}, 1, "", true));
}
return default;
}, 1, "", true));
InvokeC(each_4521, "forEach", ref _mc4536[414], Fn((V _arrowThis4766, int _argc4759, V o_4765, V _a4762, V _a4763, V _a4764, V[] _rest4760) => {
MC[] _mc4767 = _mc;
return PushC(@out_4528, ref _mc4767[413], o_4765);
}, 1, "", true));
tb_4533 = InvokeC(tubes_4517, "map", ref _mc4536[417], Fn((V _arrowThis4775, int _argc4768, V e_4774, V _a4771, V _a4772, V _a4773, V[] _rest4769) => {
MC[] _mc4780 = _mc;
IC[] _ic4779 = _ic;
V cs_4776 = default;
V c_4777 = default;
V fl_4778 = default;
cs_4776 = Call(GV("getComputedStyle", ref _ic4779[2208]), V.Undef, e_4774);
c_4777 = InvokeC(e_4774, "getCTM", ref _mc4780[415]);
fl_4778 = InvokeC(filledT_4518, "has", ref _mc4780[416], e_4774);
return Lit(ref _sh[41], _ln[41], e_4774, fl_4778, (((V)(ParseFloat(GetC(cs_4776, "strokeWidth", ref _ic4779[2209])))) is var _t4781 && Truthy(_t4781) ? _t4781 : ((V)((Truthy(fl_4778) ? 0D : 1D)))), (GetC(cs_4776, "strokeLinecap", ref _ic4779[2210]) is var _t4782 && Truthy(_t4782) ? _t4782 : ((V)("round"))), (GetC(cs_4776, "strokeLinejoin", ref _ic4779[2211]) is var _t4783 && Truthy(_t4783) ? _t4783 : ((V)("round"))), (Truthy(fl_4778) ? Call(rgbOf_89, V.Undef, e_4774) : (Call(rgbP_88, V.Undef, GetC(cs_4776, "stroke", ref _ic4779[2212])) is var _t4784 && Truthy(_t4784) ? _t4784 : Arr(((V)(180D)), ((V)(120D)), ((V)(80D))))), (Truthy(c_4777) ? (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(c_4777, "a", ref _ic4779[2213])) * ToNum(GetC(c_4777, "d", ref _ic4779[2214]))) - (ToNum(GetC(c_4777, "b", ref _ic4779[2215])) * ToNum(GetC(c_4777, "c", ref _ic4779[2216])))))) / ToNum(rs_4530)))) is var _t4785 && Truthy(_t4785) ? _t4785 : ((V)(1D))) : ((V)(1D))));
return default;
}, 1, "", true));
return Lit(ref _sh[42], _ln[42], @out_4528, late_4516, tb_4533);
return default;
}, 1, "outlineEls", false);
outline_102 = Fn((V _self4786, int _argc4787, V I_4793, V _a4790, V _a4791, V _a4792, V[] _rest4788) => {
MC[] _mc4839 = _mc;
IC[] _ic4797 = _ic;
V L_4794 = default;
V lw_4795 = default;
V stk_4796 = default;
if (_self4786.IsNullish) _self4786 = GlobalV;
if (Truthy((GetC(I_4793, "generic", ref _ic4797[2217]) is var _t4798 && !Truthy(_t4798) ? _t4798 : (!(Truthy(GetC(I_4793, "ready", ref _ic4797[2218]))) ? V.True : V.False)))) {
return default;
}
if ((!(Truthy(GetC(I_4793, "olEls", ref _ic4797[2219]))) && !(Truthy((GetC(I_4793, "curL", ref _ic4797[2220]) is var _t4799 && !Truthy(_t4799) ? _t4799 : GetC(GetC(I_4793, "curL", ref _ic4797[2221]), "line", ref _ic4797[2222])))))) {
SetC(I_4793, "olDirty", ((V)(0D)), ref _ic4797[2223]);
return default;
}
if (!(Truthy(GetC(I_4793, "olEls", ref _ic4797[2224])))) {
V r_4800 = default;
r_4800 = Call(outlineEls_100, V.Undef, I_4793);
if (!(Truthy(r_4800))) {
return default;
}
SetC(I_4793, "olEls", GetC(r_4800, "out", ref _ic4797[2225]), ref _ic4797[2226]);
SetC(I_4793, "olLate", GetC(r_4800, "late", ref _ic4797[2227]), ref _ic4797[2228]);
SetC(I_4793, "olTubes", GetC(r_4800, "tubes", ref _ic4797[2229]), ref _ic4797[2230]);
SetC(I_4793, "olN", ((V)(0D)), ref _ic4797[2231]);
}
L_4794 = GetC(I_4793, "curL", ref _ic4797[2232]);
lw_4795 = ((L_4794 is var _t4801 && !Truthy(_t4801) ? _t4801 : GetC(L_4794, "line", ref _ic4797[2233])) is var _t4802 && Truthy(_t4802) ? _t4802 : ((V)(0D)));
SetC(I_4793, "olDirty", ((V)(0D)), ref _ic4797[2234]);
if (!(Truthy(GetC(I_4793, "generic", ref _ic4797[2235])))) {
Call(faceLines_98, V.Undef, I_4793, L_4794);
}
InvokeC(GetC(I_4793, "olEls", ref _ic4797[2281]), "forEach", ref _mc4839[447], Fn((V _arrowThis4810, int _argc4803, V o_4809, V _a4806, V _a4807, V _a4808, V[] _rest4804) => {
MC[] _mc4815 = _mc;
IC[] _ic4812 = _ic;
V e_4811 = default;
e_4811 = GetC(o_4809, "e", ref _ic4812[2236]);
if (Truthy(GetC(o_4809, "cl", ref _ic4812[2237]))) {
V g_4813 = default;
g_4813 = GetK((GetC(I_4793, "olCl", ref _ic4812[2238]) is var _t4814 && Truthy(_t4814) ? _t4814 : SetC(I_4793, "olCl", NewObj(0).V, ref _ic4812[2239])), GetC(o_4809, "cl", ref _ic4812[2240]));
if (!(Truthy(g_4813))) {
g_4813 = SetK(GetC(I_4793, "olCl", ref _ic4812[2242]), GetC(o_4809, "cl", ref _ic4812[2243]), InvokeC(GV("document", ref _ic4812[2241]), "createElementNS", ref _mc4815[418], SVGNS_101, ((V)("g"))));
InvokeC(g_4813, "setAttribute", ref _mc4815[419], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4813, "setAttribute", ref _mc4815[420], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4811, "before", ref _mc4815[421], g_4813);
}
if (!(Truthy(GetC(o_4809, "use", ref _ic4812[2244])))) {
if (!(Truthy(GetC(e_4811, "id", ref _ic4812[2245])))) {
SetC(e_4811, "id", ((V)(JsStrBuf.Begin().S("olc").V((GetC(I_4793, "u", ref _ic4812[2246]) is var _t4816 && Truthy(_t4816) ? _t4816 : ((V)("")))).S("_").V(InvokeC(InvokeC(InvokeC(GV("Math", ref _ic4812[2247]), "random", ref _mc4815[422]), "toString", ref _mc4815[423], ((V)(36D))), "slice", ref _mc4815[424], ((V)(2D)), ((V)(8D)))).End())), ref _ic4812[2248]);
}
SetC(o_4809, "use", InvokeC(GV("document", ref _ic4812[2249]), "createElementNS", ref _mc4815[425], SVGNS_101, ((V)("use"))), ref _ic4812[2250]);
InvokeC(GetC(o_4809, "use", ref _ic4812[2252]), "setAttribute", ref _mc4815[426], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(e_4811, "id", ref _ic4812[2251])).End())));
InvokeC(g_4813, "appendChild", ref _mc4815[427], GetC(o_4809, "use", ref _ic4812[2253]));
}
SetC(GetC(g_4813, "style", ref _ic4812[2254]), "display", ((V)((Truthy(lw_4795) ? "" : "none"))), ref _ic4812[2255]);
if (Truthy(lw_4795)) {
InvokeC(g_4813, "setAttribute", ref _mc4815[428], ((V)("stroke")), (GetC(L_4794, "lineC", ref _ic4812[2256]) is var _t4817 && Truthy(_t4817) ? _t4817 : Call(lineOf_92, V.Undef, GetC(o_4809, "col", ref _ic4812[2257]))));
InvokeC(g_4813, "setAttribute", ref _mc4815[429], ((V)("stroke-width")), ((V)(H423(((ToNum(lw_4795) * 2D) / ToNum(GetC(o_4809, "sc", ref _ic4812[2258])))))));
InvokeC(g_4813, "setAttribute", ref _mc4815[430], ((V)("stroke-linejoin")), ((V)("round")));
}
return default;
}
if (Truthy(GetC(o_4809, "ft", ref _ic4812[2259]))) {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4815[432], Fn((V _arrowThis4825, int _argc4818, V a_4824, V _a4821, V _a4822, V _a4823, V[] _rest4819) => {
MC[] _mc4826 = _mc;
return InvokeC(e_4811, "removeAttribute", ref _mc4826[431], a_4824);
}, 1, "", true));
if (!(Truthy(GetC(o_4809, "fo", ref _ic4812[2260])))) {
SetC(o_4809, "fo", InvokeC(GV("document", ref _ic4812[2261]), "createElementNS", ref _mc4815[433], SVGNS_101, ((V)("path"))), ref _ic4812[2262]);
InvokeC(GetC(o_4809, "fo", ref _ic4812[2263]), "setAttribute", ref _mc4815[434], ((V)("fill")), ((V)("none")));
InvokeC(GetC(o_4809, "fo", ref _ic4812[2264]), "setAttribute", ref _mc4815[435], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(GetC(o_4809, "fo", ref _ic4812[2265]), "setAttribute", ref _mc4815[436], ((V)("data-lt")), ((V)(1D)));
InvokeC(GetC(o_4809, "fo", ref _ic4812[2266]), "setAttribute", ref _mc4815[437], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4811, "before", ref _mc4815[438], GetC(o_4809, "fo", ref _ic4812[2267]));
}
SetC(GetC(GetC(o_4809, "fo", ref _ic4812[2268]), "style", ref _ic4812[2269]), "display", ((V)((Truthy(lw_4795) ? "" : "none"))), ref _ic4812[2270]);
SetC(o_4809, "fd", V.Null, ref _ic4812[2271]);
if (Truthy(lw_4795)) {
InvokeC(GetC(o_4809, "fo", ref _ic4812[2274]), "setAttribute", ref _mc4815[439], ((V)("stroke")), (GetC(L_4794, "lineC", ref _ic4812[2272]) is var _t4827 && Truthy(_t4827) ? _t4827 : Call(lineOf_92, V.Undef, GetC(o_4809, "col", ref _ic4812[2273]))));
InvokeC(GetC(o_4809, "fo", ref _ic4812[2276]), "setAttribute", ref _mc4815[440], ((V)("stroke-width")), ((V)(H423(((ToNum(lw_4795) * 2D) / ToNum(GetC(o_4809, "sc", ref _ic4812[2275])))))));
}
return default;
}
if (Truthy(lw_4795)) {
InvokeC(e_4811, "setAttribute", ref _mc4815[441], ((V)("stroke")), (GetC(L_4794, "lineC", ref _ic4812[2277]) is var _t4828 && Truthy(_t4828) ? _t4828 : Call(lineOf_92, V.Undef, GetC(o_4809, "col", ref _ic4812[2278]))));
InvokeC(e_4811, "setAttribute", ref _mc4815[442], ((V)("stroke-width")), ((V)(H423((((ToNum(lw_4795) * 2D) * ToNum((GetC(o_4809, "k", ref _ic4812[2279]) is var _t4829 && Truthy(_t4829) ? _t4829 : ((V)(1D))))) / ToNum(GetC(o_4809, "sc", ref _ic4812[2280])))))));
InvokeC(e_4811, "setAttribute", ref _mc4815[443], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4811, "setAttribute", ref _mc4815[444], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4815[446], Fn((V _arrowThis4837, int _argc4830, V a_4836, V _a4833, V _a4834, V _a4835, V[] _rest4831) => {
MC[] _mc4838 = _mc;
return InvokeC(e_4811, "removeAttribute", ref _mc4838[445], a_4836);
}, 1, "", true));
}
return default;
}, 1, "", true));
if (Truthy(((!(Truthy(GetC(I_4793, "generic", ref _ic4797[2282]))) ? V.True : V.False) is var _t4840 && !Truthy(_t4840) ? _t4840 : GetC(I_4793, "E", ref _ic4797[2283])))) {
InvokeC((GetC(GetC(I_4793, "E", ref _ic4797[2285]), "ears", ref _ic4797[2286]) is var _t4861 && Truthy(_t4861) ? _t4861 : Arr()), "forEach", ref _mc4839[453], Fn((V _arrowThis4848, int _argc4841, V x_4847, V _a4844, V _a4845, V _a4846, V[] _rest4842) => {
MC[] _mc4860 = _mc;
IC[] _ic4858 = _ic;
return InvokeC((GetC(x_4847, "mk", ref _ic4858[2284]) is var _t4859 && Truthy(_t4859) ? _t4859 : Arr()), "forEach", ref _mc4860[452], Fn((V _arrowThis4856, int _argc4849, V m_4855, V _a4852, V _a4853, V _a4854, V[] _rest4850) => {
MC[] _mc4857 = _mc;
if (Truthy(lw_4795)) {
InvokeC(m_4855, "setAttribute", ref _mc4857[448], ((V)("stroke")), ((V)("#000")));
InvokeC(m_4855, "setAttribute", ref _mc4857[449], ((V)("stroke-width")), ((V)(H423((ToNum(lw_4795) * 2D)))));
InvokeC(m_4855, "setAttribute", ref _mc4857[450], ((V)("stroke-linejoin")), ((V)("round")));
} else {
InvokeC(m_4855, "removeAttribute", ref _mc4857[451], ((V)("stroke")));
}
return default;
}, 1, "", true));
}, 1, "", true));
}
stk_4796 = (GetC(I_4793, "olStk", ref _ic4797[2287]) is var _t4862 && Truthy(_t4862) ? _t4862 : SetC(I_4793, "olStk", New(GV("Map", ref _ic4797[2288])), ref _ic4797[2289]));
InvokeC((GetC(I_4793, "olTubes", ref _ic4797[2307]) is var _t4876 && Truthy(_t4876) ? _t4876 : Arr()), "forEach", ref _mc4839[467], Fn((V _arrowThis4870, int _argc4863, V t_4869, V _a4866, V _a4867, V _a4868, V[] _rest4864) => {
MC[] _mc4874 = _mc;
IC[] _ic4873 = _ic;
V par_4871 = default;
V S_4872 = default;
if (!(Truthy(GetC(t_4869, "fl", ref _ic4873[2290])))) {
return default;
}
par_4871 = GetC(GetC(t_4869, "e", ref _ic4873[2291]), "parentNode", ref _ic4873[2292]);
if (!(Truthy(par_4871))) {
return default;
}
S_4872 = InvokeC(stk_4796, "get", ref _mc4874[454], par_4871);
if (!(Truthy(S_4872))) {
V g_4875 = default;
g_4875 = GetC(par_4871, "__olTube", ref _ic4873[2293]);
if ((!(Truthy(g_4875)) || !SEq(GetC(g_4875, "parentNode", ref _ic4873[2294]), par_4871))) {
g_4875 = SetC(par_4871, "__olTube", InvokeC(GV("document", ref _ic4873[2295]), "createElementNS", ref _mc4874[455], SVGNS_101, ((V)("g"))), ref _ic4873[2296]);
InvokeC(g_4875, "setAttribute", ref _mc4874[456], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4875, "setAttribute", ref _mc4874[457], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4875, "setAttribute", ref _mc4874[458], ((V)("fill")), ((V)("none")));
InvokeC(par_4871, "insertBefore", ref _mc4874[459], g_4875, GetC(par_4871, "firstChild", ref _ic4873[2297]));
}
S_4872 = Lit(ref _sh[43], _ln[43], par_4871, Arr(), InvokeC(GV("document", ref _ic4873[2298]), "createElementNS", ref _mc4874[460], SVGNS_101, ((V)("path"))));
InvokeC(GetC(S_4872, "p", ref _ic4873[2299]), "setAttribute", ref _mc4874[461], ((V)("stroke-linecap")), ((V)("round")));
InvokeC(GetC(S_4872, "p", ref _ic4873[2300]), "setAttribute", ref _mc4874[462], ((V)("stroke-linejoin")), ((V)("round")));
SetC(GetC(GetC(S_4872, "p", ref _ic4873[2301]), "style", ref _ic4873[2302]), "display", ((V)("none")), ref _ic4873[2303]);
InvokeC(g_4875, "appendChild", ref _mc4874[463], GetC(S_4872, "p", ref _ic4873[2304]));
InvokeC(stk_4796, "set", ref _mc4874[464], par_4871, S_4872);
}
if (LtN(InvokeC(GetC(S_4872, "ts", ref _ic4873[2305]), "indexOf", ref _mc4874[465], t_4869), 0D)) {
PushC(GetC(S_4872, "ts", ref _ic4873[2306]), ref _mc4874[466], t_4869);
}
return default;
}, 1, "", true));
InvokeC(stk_4796, "forEach", ref _mc4839[469], Fn((V _arrowThis4884, int _argc4877, V S_4883, V _a4880, V _a4881, V _a4882, V[] _rest4878) => {
MC[] _mc4888 = _mc;
IC[] _ic4885 = _ic;
InvokeC(GetC(S_4883, "p", ref _ic4885[2311]), "setAttribute", ref _mc4888[468], ((V)("stroke")), ((L_4794 is var _t4886 && !Truthy(_t4886) ? _t4886 : GetC(L_4794, "lineC", ref _ic4885[2308])) is var _t4887 && Truthy(_t4887) ? _t4887 : Call(lineOf_92, V.Undef, GetC(GetI(GetC(S_4883, "ts", ref _ic4885[2309]), 0), "col", ref _ic4885[2310]))));
SetC(S_4883, "d", SetC(S_4883, "w", SetC(S_4883, "o", SetC(S_4883, "tr", V.Undef, ref _ic4885[2312]), ref _ic4885[2313]), ref _ic4885[2314]), ref _ic4885[2315]);
if (!(Truthy(lw_4795))) {
SetC(GetC(GetC(S_4883, "p", ref _ic4885[2316]), "style", ref _ic4885[2317]), "display", ((V)("none")), ref _ic4885[2318]);
}
return default;
}, 1, "", true));
InvokeC((GetC(I_4793, "olTubes", ref _ic4797[2349]) is var _t4904 && Truthy(_t4904) ? _t4904 : Arr()), "forEach", ref _mc4839[480], Fn((V _arrowThis4896, int _argc4889, V t_4895, V _a4892, V _a4893, V _a4894, V[] _rest4890) => {
MC[] _mc4901 = _mc;
IC[] _ic4898 = _ic;
V par_4897 = default;
par_4897 = GetC(GetC(t_4895, "e", ref _ic4898[2319]), "parentNode", ref _ic4898[2320]);
if (Truthy(((!(Truthy(par_4897)) ? V.True : V.False) is var _t4899 && Truthy(_t4899) ? _t4899 : GetC(t_4895, "fl", ref _ic4898[2321])))) {
return default;
}
if (!(Truthy(GetC(t_4895, "p", ref _ic4898[2322])))) {
V g_4900 = default;
g_4900 = GetC(par_4897, "__olTube", ref _ic4898[2323]);
if ((!(Truthy(g_4900)) || !SEq(GetC(g_4900, "parentNode", ref _ic4898[2324]), par_4897))) {
g_4900 = SetC(par_4897, "__olTube", InvokeC(GV("document", ref _ic4898[2325]), "createElementNS", ref _mc4901[470], SVGNS_101, ((V)("g"))), ref _ic4898[2326]);
InvokeC(g_4900, "setAttribute", ref _mc4901[471], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4900, "setAttribute", ref _mc4901[472], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4900, "setAttribute", ref _mc4901[473], ((V)("fill")), ((V)("none")));
InvokeC(par_4897, "insertBefore", ref _mc4901[474], g_4900, GetC(par_4897, "firstChild", ref _ic4898[2327]));
}
SetC(t_4895, "p", InvokeC(GV("document", ref _ic4898[2328]), "createElementNS", ref _mc4901[475], SVGNS_101, ((V)("path"))), ref _ic4898[2329]);
InvokeC(GetC(t_4895, "p", ref _ic4898[2331]), "setAttribute", ref _mc4901[476], ((V)("stroke-linecap")), GetC(t_4895, "cap", ref _ic4898[2330]));
InvokeC(GetC(t_4895, "p", ref _ic4898[2333]), "setAttribute", ref _mc4901[477], ((V)("stroke-linejoin")), GetC(t_4895, "join", ref _ic4898[2332]));
SetC(GetC(GetC(t_4895, "p", ref _ic4898[2334]), "style", ref _ic4898[2335]), "display", ((V)("none")), ref _ic4898[2336]);
InvokeC(g_4900, "appendChild", ref _mc4901[478], GetC(t_4895, "p", ref _ic4898[2337]));
SetC(t_4895, "d", SetC(t_4895, "w", SetC(t_4895, "o", SetC(t_4895, "tr", V.Null, ref _ic4898[2338]), ref _ic4898[2339]), ref _ic4898[2340]), ref _ic4898[2341]);
}
InvokeC(GetC(t_4895, "p", ref _ic4898[2344]), "setAttribute", ref _mc4901[479], ((V)("stroke")), ((L_4794 is var _t4902 && !Truthy(_t4902) ? _t4902 : GetC(L_4794, "lineC", ref _ic4898[2342])) is var _t4903 && Truthy(_t4903) ? _t4903 : Call(lineOf_92, V.Undef, GetC(t_4895, "col", ref _ic4898[2343]))));
SetC(t_4895, "w", V.Null, ref _ic4898[2345]);
if (!(Truthy(lw_4795))) {
SetC(GetC(GetC(t_4895, "p", ref _ic4898[2346]), "style", ref _ic4898[2347]), "display", ((V)("none")), ref _ic4898[2348]);
}
return default;
}, 1, "", true));
return default;
}, 1, "outline", false);
outlineTick_103 = Fn((V _self4905, int _argc4906, V I_4912, V _a4909, V _a4910, V _a4911, V[] _rest4907) => {
MC[] _mc4940 = _mc;
IC[] _ic4915 = _ic;
V L_4913 = default;
V lw_4914 = default;
if (_self4905.IsNullish) _self4905 = GlobalV;
L_4913 = GetC(I_4912, "curL", ref _ic4915[2350]);
lw_4914 = ((L_4913 is var _t4916 && !Truthy(_t4916) ? _t4916 : GetC(L_4913, "line", ref _ic4915[2351])) is var _t4917 && Truthy(_t4917) ? _t4917 : ((V)(0D)));
if ((!(Truthy(lw_4914)) || !(Truthy(GetC(I_4912, "olEls", ref _ic4915[2352]))))) {
return default;
}
if (!(Truthy(GetC(I_4912, "generic", ref _ic4915[2353])))) {
V pb_4918 = default;
pb_4918 = GetC(GetC(I_4912, "pg", ref _ic4915[2354]), "body", ref _ic4915[2355]);
InvokeC(GetC(I_4912, "olEls", ref _ic4915[2397]), "forEach", ref _mc4940[495], Fn((V _arrowThis4926, int _argc4919, V o_4925, V _a4922, V _a4923, V _a4924, V[] _rest4920) => {
MC[] _mc4933 = _mc;
IC[] _ic4931 = _ic;
V e_4927 = default;
V pf_4928 = default;
V vis_4929 = default;
V d_4930 = default;
if (!(Truthy(GetC(o_4925, "fo", ref _ic4931[2356])))) {
return default;
}
e_4927 = GetC(o_4925, "e", ref _ic4931[2357]);
pf_4928 = GetK(GetC(I_4912, "pg", ref _ic4931[2358]), GetC(o_4925, "ft", ref _ic4931[2359]));
vis_4929 = ((GetC(e_4927, "isConnected", ref _ic4931[2360]) is var _t4932 && !Truthy(_t4932) ? _t4932 : (!SEqS(GetC(GetC(e_4927, "style", ref _ic4931[2361]), "display", ref _ic4931[2362]), "none") ? V.True : V.False)) is var _t4934 && !Truthy(_t4934) ? _t4934 : (!SEqS(InvokeC(e_4927, "getAttribute", ref _mc4933[481], ((V)("opacity"))), "0") ? V.True : V.False));
if (!(Truthy(vis_4929))) {
if (!SEqS(GetC(GetC(GetC(o_4925, "fo", ref _ic4931[2363]), "style", ref _ic4931[2364]), "display", ref _ic4931[2365]), "none")) {
SetC(GetC(GetC(o_4925, "fo", ref _ic4931[2366]), "style", ref _ic4931[2367]), "display", ((V)("none")), ref _ic4931[2368]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(o_4925, "fo", ref _ic4931[2369]), "style", ref _ic4931[2370]), "display", ref _ic4931[2371]), "none")) {
SetC(GetC(GetC(o_4925, "fo", ref _ic4931[2372]), "style", ref _ic4931[2373]), "display", ((V)("")), ref _ic4931[2374]);
}
if (Truthy(((pb_4918 is var _t4935 && !Truthy(_t4935) ? _t4935 : pf_4928) is var _t4936 && !Truthy(_t4936) ? _t4936 : ((V)(((double)(ToInt32(ToNum(InvokeC(pb_4918, "compareDocumentPosition", ref _mc4933[482], pf_4928))) & ToInt32(4D)))))))) {
V g_4937 = default;
V po_4938 = default;
g_4937 = GetC(I_4912, "olFootG", ref _ic4931[2375]);
if ((!(Truthy(g_4937)) || !SEq(GetC(g_4937, "parentNode", ref _ic4931[2376]), pb_4918))) {
g_4937 = SetC(I_4912, "olFootG", InvokeC(GV("document", ref _ic4931[2377]), "createElementNS", ref _mc4933[483], SVGNS_101, ((V)("g"))), ref _ic4931[2378]);
InvokeC(g_4937, "setAttribute", ref _mc4933[484], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4937, "setAttribute", ref _mc4933[485], ((V)("pointer-events")), ((V)("none")));
}
if (!SEq(GetC(pb_4918, "firstChild", ref _ic4931[2379]), g_4937)) {
InvokeC(pb_4918, "insertBefore", ref _mc4933[486], g_4937, GetC(pb_4918, "firstChild", ref _ic4931[2380]));
}
if (!SEq(GetC(GetC(o_4925, "fo", ref _ic4931[2381]), "parentNode", ref _ic4931[2382]), g_4937)) {
InvokeC(g_4937, "appendChild", ref _mc4933[487], GetC(o_4925, "fo", ref _ic4931[2383]));
}
po_4938 = InvokeC(pf_4928, "getAttribute", ref _mc4933[488], ((V)("opacity")));
if (!SEq(GetC(o_4925, "po", ref _ic4931[2384]), po_4938)) {
SetC(o_4925, "po", po_4938, ref _ic4931[2385]);
if (po_4938.IsNullish) {
InvokeC(GetC(o_4925, "fo", ref _ic4931[2386]), "removeAttribute", ref _mc4933[489], ((V)("opacity")));
} else {
InvokeC(GetC(o_4925, "fo", ref _ic4931[2387]), "setAttribute", ref _mc4933[490], ((V)("opacity")), po_4938);
}
}
} else {
if (!SEq(GetC(GetC(o_4925, "fo", ref _ic4931[2388]), "nextSibling", ref _ic4931[2389]), e_4927)) {
InvokeC(e_4927, "before", ref _mc4933[491], GetC(o_4925, "fo", ref _ic4931[2390]));
}
if (!GetC(o_4925, "po", ref _ic4931[2391]).IsNullish) {
SetC(o_4925, "po", V.Null, ref _ic4931[2392]);
InvokeC(GetC(o_4925, "fo", ref _ic4931[2393]), "removeAttribute", ref _mc4933[492], ((V)("opacity")));
}
}
d_4930 = (InvokeC(e_4927, "getAttribute", ref _mc4933[493], ((V)("d"))) is var _t4939 && Truthy(_t4939) ? _t4939 : ((V)("")));
if (!SEq(GetC(o_4925, "fd", ref _ic4931[2394]), d_4930)) {
SetC(o_4925, "fd", d_4930, ref _ic4931[2395]);
InvokeC(GetC(o_4925, "fo", ref _ic4931[2396]), "setAttribute", ref _mc4933[494], ((V)("d")), d_4930);
}
return default;
}, 1, "", true));
}
if (Truthy(GetC(I_4912, "olStk", ref _ic4915[2398]))) {
InvokeC(GetC(I_4912, "olStk", ref _ic4915[2441]), "forEach", ref _mc4940[508], Fn((V _arrowThis4948, int _argc4941, V S_4947, V _a4944, V _a4945, V _a4946, V[] _rest4942) => {
MC[] _mc4963 = _mc;
IC[] _ic4956 = _ic;
JsStrBuf d_4949 = null;
V w_4950 = default;
V o_4951 = default;
V tr_4952 = default;
double f_4953 = 0;
V g_4954 = default;
d_4949 = JsStrBuf.Local("");
w_4950 = ((V)(0D));
o_4951 = V.Null;
tr_4952 = V.Null;
f_4953 = 1D;
{
foreach (V _k4955 in new JsIter(GetC(S_4947, "ts", ref _ic4956[2399]))) {
V t_4957 = default;
t_4957 = _k4955;
V e_4958 = default;
V op_4959 = default;
V dd_4960 = default;
V swA_4961 = default;
V sw_4962 = default;
e_4958 = GetC(t_4957, "e", ref _ic4956[2400]);
if (((!(Truthy(GetC(e_4958, "isConnected", ref _ic4956[2401]))) || !SEq(GetC(e_4958, "parentNode", ref _ic4956[2402]), GetC(S_4947, "par", ref _ic4956[2403]))) || SEqS(GetC(GetC(e_4958, "style", ref _ic4956[2404]), "display", ref _ic4956[2405]), "none"))) {
continue;
}
op_4959 = InvokeC(e_4958, "getAttribute", ref _mc4963[496], ((V)("opacity")));
dd_4960 = (InvokeC(e_4958, "getAttribute", ref _mc4963[497], ((V)("data-old"))) is var _t4964 && Truthy(_t4964) ? _t4964 : InvokeC(e_4958, "getAttribute", ref _mc4963[498], ((V)("d"))));
if ((SEqS(op_4959, "0") || !(Truthy(dd_4960)))) {
continue;
}
d_4949.V(dd_4960).S(" ");
swA_4961 = InvokeC(e_4958, "getAttribute", ref _mc4963[499], ((V)("stroke-width")));
sw_4962 = Add((!swA_4961.IsNullish ? ((V)(ParseFloat(swA_4961))) : GetC(t_4957, "sw0", ref _ic4956[2406])), ((V)(((2D * ToNum(lw_4914)) / ToNum(GetC(t_4957, "sc", ref _ic4956[2407]))))));
if (Gt(sw_4962, w_4950)) {
w_4950 = sw_4962;
}
if (NumTruthy(f_4953)) {
f_4953 = 0D;
o_4951 = op_4959;
tr_4952 = InvokeC(e_4958, "getAttribute", ref _mc4963[500], ((V)("transform")));
}
}
}
if (!(((d_4949.Str).Length != 0))) {
if (!SEqS(GetC(GetC(GetC(S_4947, "p", ref _ic4956[2408]), "style", ref _ic4956[2409]), "display", ref _ic4956[2410]), "none")) {
SetC(GetC(GetC(S_4947, "p", ref _ic4956[2411]), "style", ref _ic4956[2412]), "display", ((V)("none")), ref _ic4956[2413]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(S_4947, "p", ref _ic4956[2414]), "style", ref _ic4956[2415]), "display", ref _ic4956[2416]), "none")) {
SetC(GetC(GetC(S_4947, "p", ref _ic4956[2417]), "style", ref _ic4956[2418]), "display", ((V)("")), ref _ic4956[2419]);
}
g_4954 = GetC(GetC(S_4947, "p", ref _ic4956[2420]), "parentNode", ref _ic4956[2421]);
if (Truthy((g_4954 is var _t4965 && !Truthy(_t4965) ? _t4965 : (!SEq(GetC(GetC(S_4947, "par", ref _ic4956[2422]), "firstChild", ref _ic4956[2423]), g_4954) ? V.True : V.False)))) {
InvokeC(GetC(S_4947, "par", ref _ic4956[2426]), "insertBefore", ref _mc4963[501], g_4954, GetC(GetC(S_4947, "par", ref _ic4956[2424]), "firstChild", ref _ic4956[2425]));
}
if (!SEqS(GetC(S_4947, "d", ref _ic4956[2427]), d_4949.Str)) {
SetC(S_4947, "d", ((V)(d_4949.Str)), ref _ic4956[2428]);
InvokeC(GetC(S_4947, "p", ref _ic4956[2429]), "setAttribute", ref _mc4963[502], ((V)("d")), ((V)(d_4949.Str)));
}
w_4950 = ((V)(H423(ToNum(w_4950))));
if (!SEq(GetC(S_4947, "w", ref _ic4956[2430]), w_4950)) {
SetC(S_4947, "w", w_4950, ref _ic4956[2431]);
InvokeC(GetC(S_4947, "p", ref _ic4956[2432]), "setAttribute", ref _mc4963[503], ((V)("stroke-width")), w_4950);
}
if (!SEq(GetC(S_4947, "o", ref _ic4956[2433]), o_4951)) {
SetC(S_4947, "o", o_4951, ref _ic4956[2434]);
if (o_4951.IsNullish) {
InvokeC(GetC(S_4947, "p", ref _ic4956[2435]), "removeAttribute", ref _mc4963[504], ((V)("opacity")));
} else {
InvokeC(GetC(S_4947, "p", ref _ic4956[2436]), "setAttribute", ref _mc4963[505], ((V)("opacity")), o_4951);
}
}
if (!SEq(GetC(S_4947, "tr", ref _ic4956[2437]), tr_4952)) {
SetC(S_4947, "tr", tr_4952, ref _ic4956[2438]);
if (tr_4952.IsNullish) {
InvokeC(GetC(S_4947, "p", ref _ic4956[2439]), "removeAttribute", ref _mc4963[506], ((V)("transform")));
} else {
InvokeC(GetC(S_4947, "p", ref _ic4956[2440]), "setAttribute", ref _mc4963[507], ((V)("transform")), tr_4952);
}
}
return default;
}, 1, "", true));
}
InvokeC((GetC(I_4912, "olTubes", ref _ic4915[2500]) is var _t4990 && Truthy(_t4990) ? _t4990 : Arr()), "forEach", ref _mc4940[529], Fn((V _arrowThis4973, int _argc4966, V t_4972, V _a4969, V _a4970, V _a4971, V[] _rest4967) => {
MC[] _mc4983 = _mc;
IC[] _ic4982 = _ic;
V e_4974 = default;
V swA_4975 = default;
V sw_4976 = default;
V op_4977 = default;
V par_4978 = default;
V d_4979 = default;
double w_4980 = 0;
V tr_4981 = default;
if (!(Truthy(GetC(t_4972, "p", ref _ic4982[2442])))) {
return default;
}
e_4974 = GetC(t_4972, "e", ref _ic4982[2443]);
swA_4975 = InvokeC(e_4974, "getAttribute", ref _mc4983[509], ((V)("stroke-width")));
sw_4976 = (!swA_4975.IsNullish ? ((V)(ParseFloat(swA_4975))) : GetC(t_4972, "sw0", ref _ic4982[2444]));
op_4977 = InvokeC(e_4974, "getAttribute", ref _mc4983[510], ((V)("opacity")));
if ((((SEqS(GetC(GetC(e_4974, "style", ref _ic4982[2445]), "display", ref _ic4982[2446]), "none") || SEqS(op_4977, "0")) || !(Truthy((GetC(t_4972, "fl", ref _ic4982[2447]) is var _t4984 && Truthy(_t4984) ? _t4984 : (GeN(sw_4976, 3D) ? V.True : V.False))))) || !(Truthy(GetC(e_4974, "isConnected", ref _ic4982[2448]))))) {
if (!SEqS(GetC(GetC(GetC(t_4972, "p", ref _ic4982[2449]), "style", ref _ic4982[2450]), "display", ref _ic4982[2451]), "none")) {
SetC(GetC(GetC(t_4972, "p", ref _ic4982[2452]), "style", ref _ic4982[2453]), "display", ((V)("none")), ref _ic4982[2454]);
}
return default;
}
par_4978 = GetC(e_4974, "parentNode", ref _ic4982[2455]);
if (Truthy((GetC(GetC(t_4972, "p", ref _ic4982[2456]), "parentNode", ref _ic4982[2457]) is var _t4985 && !Truthy(_t4985) ? _t4985 : (!SEq(GetC(GetC(GetC(t_4972, "p", ref _ic4982[2458]), "parentNode", ref _ic4982[2459]), "parentNode", ref _ic4982[2460]), par_4978) ? V.True : V.False)))) {
V g_4986 = default;
g_4986 = GetC(par_4978, "__olTube", ref _ic4982[2461]);
if ((!(Truthy(g_4986)) || !SEq(GetC(g_4986, "parentNode", ref _ic4982[2462]), par_4978))) {
g_4986 = SetC(par_4978, "__olTube", InvokeC(GV("document", ref _ic4982[2463]), "createElementNS", ref _mc4983[511], SVGNS_101, ((V)("g"))), ref _ic4982[2464]);
InvokeC(g_4986, "setAttribute", ref _mc4983[512], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4986, "setAttribute", ref _mc4983[513], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4986, "setAttribute", ref _mc4983[514], ((V)("fill")), ((V)("none")));
InvokeC(par_4978, "insertBefore", ref _mc4983[515], g_4986, GetC(par_4978, "firstChild", ref _ic4982[2465]));
}
InvokeC(g_4986, "appendChild", ref _mc4983[516], GetC(t_4972, "p", ref _ic4982[2466]));
} else {
if (Truthy(((!SEq(GetC(par_4978, "firstChild", ref _ic4982[2467]), GetC(GetC(t_4972, "p", ref _ic4982[2468]), "parentNode", ref _ic4982[2469])) ? V.True : V.False) is var _t4987 && !Truthy(_t4987) ? _t4987 : GetC(GetC(t_4972, "p", ref _ic4982[2470]), "parentNode", ref _ic4982[2471])))) {
InvokeC(par_4978, "insertBefore", ref _mc4983[517], GetC(GetC(t_4972, "p", ref _ic4982[2472]), "parentNode", ref _ic4982[2473]), GetC(par_4978, "firstChild", ref _ic4982[2474]));
}
}
if (SEqS(GetC(GetC(GetC(t_4972, "p", ref _ic4982[2475]), "style", ref _ic4982[2476]), "display", ref _ic4982[2477]), "none")) {
SetC(GetC(GetC(t_4972, "p", ref _ic4982[2478]), "style", ref _ic4982[2479]), "display", ((V)("")), ref _ic4982[2480]);
}
if (!SEq(GetC(t_4972, "op", ref _ic4982[2481]), op_4977)) {
SetC(t_4972, "op", op_4977, ref _ic4982[2482]);
if (op_4977.IsNullish) {
InvokeC(GetC(t_4972, "p", ref _ic4982[2483]), "removeAttribute", ref _mc4983[518], ((V)("opacity")));
} else {
InvokeC(GetC(t_4972, "p", ref _ic4982[2484]), "setAttribute", ref _mc4983[519], ((V)("opacity")), op_4977);
}
}
d_4979 = ((InvokeC(e_4974, "getAttribute", ref _mc4983[520], ((V)("data-old"))) is var _t4988 && Truthy(_t4988) ? _t4988 : InvokeC(e_4974, "getAttribute", ref _mc4983[521], ((V)("d")))) is var _t4989 && Truthy(_t4989) ? _t4989 : ((V)("")));
if (!SEq(GetC(t_4972, "d", ref _ic4982[2485]), d_4979)) {
SetC(t_4972, "d", d_4979, ref _ic4982[2486]);
InvokeC(GetC(t_4972, "p", ref _ic4982[2487]), "setAttribute", ref _mc4983[522], ((V)("d")), d_4979);
}
w_4980 = H423(ToNum(Add(sw_4976, ((V)(((2D * ToNum(lw_4914)) / ToNum(GetC(t_4972, "sc", ref _ic4982[2488]))))))));
if (!SEqN(GetC(t_4972, "w", ref _ic4982[2489]), w_4980)) {
SetC(t_4972, "w", ((V)(w_4980)), ref _ic4982[2490]);
InvokeC(GetC(t_4972, "p", ref _ic4982[2491]), "setAttribute", ref _mc4983[523], ((V)("stroke-width")), ((V)(w_4980)));
}
if (!SEq(GetC(t_4972, "o", ref _ic4982[2492]), op_4977)) {
SetC(t_4972, "o", op_4977, ref _ic4982[2493]);
if (op_4977.IsNullish) {
InvokeC(GetC(t_4972, "p", ref _ic4982[2494]), "removeAttribute", ref _mc4983[524], ((V)("opacity")));
} else {
InvokeC(GetC(t_4972, "p", ref _ic4982[2495]), "setAttribute", ref _mc4983[525], ((V)("opacity")), op_4977);
}
}
tr_4981 = InvokeC(e_4974, "getAttribute", ref _mc4983[526], ((V)("transform")));
if (!SEq(GetC(t_4972, "tr", ref _ic4982[2496]), tr_4981)) {
SetC(t_4972, "tr", tr_4981, ref _ic4982[2497]);
if (tr_4981.IsNullish) {
InvokeC(GetC(t_4972, "p", ref _ic4982[2498]), "removeAttribute", ref _mc4983[527], ((V)("transform")));
} else {
InvokeC(GetC(t_4972, "p", ref _ic4982[2499]), "setAttribute", ref _mc4983[528], ((V)("transform")), tr_4981);
}
}
return default;
}, 1, "", true));
if (Truthy(((GetC(I_4912, "olLate", ref _ic4915[2501]) is var _t4991 && !Truthy(_t4991) ? _t4991 : GetLen(GetC(I_4912, "olLate", ref _ic4915[2502]))) is var _t4992 && !Truthy(_t4992) ? _t4992 : (((IncM(I_4912, "olN", 1D, true) % 20D) == 0D) ? V.True : V.False)))) {
V root_4993 = default;
V seen_4994 = default;
root_4993 = (GetC(I_4912, "root", ref _ic4915[2503]) is var _t4995 && Truthy(_t4995) ? _t4995 : GetC(I_4912, "art", ref _ic4915[2504]));
seen_4994 = InvokeC(GetC(I_4912, "olLate", ref _ic4915[2511]), "some", ref _mc4940[530], Fn((V _arrowThis5003, int _argc4996, V e_5002, V _a4999, V _a5000, V _a5001, V[] _rest4997) => {
IC[] _ic5006 = _ic;
V a_5004 = default;
double op_5005 = 0;
if (!(Truthy(GetC(e_5002, "isConnected", ref _ic5006[2505])))) {
return (false ? V.True : V.False);
}
a_5004 = e_5002;
op_5005 = 1D;
while (Truthy(((a_5004 is var _t5007 && !Truthy(_t5007) ? _t5007 : (!SEq(a_5004, root_4993) ? V.True : V.False)) is var _t5008 && !Truthy(_t5008) ? _t5008 : (SEqN(GetC(a_5004, "nodeType", ref _ic5006[2506]), 1D) ? V.True : V.False)))) {
V s2_5009 = default;
s2_5009 = Call(GV("getComputedStyle", ref _ic5006[2507]), V.Undef, a_5004);
if (SEqS(GetC(s2_5009, "display", ref _ic5006[2508]), "none")) {
return (false ? V.True : V.False);
}
op_5005 = (op_5005 * ToNum(GetC(s2_5009, "opacity", ref _ic5006[2509])));
a_5004 = GetC(a_5004, "parentNode", ref _ic5006[2510]);
}
return ((op_5005 >= 0.6) ? V.True : V.False);
return default;
}, 1, "", true));
if (Truthy(seen_4994)) {
V r_5010 = default;
r_5010 = Call(outlineEls_100, V.Undef, I_4912);
if (Truthy(r_5010)) {
V have_5011 = default;
V tb_5012 = default;
have_5011 = New(GV("Set", ref _ic4915[2514]), InvokeC(GetC(I_4912, "olEls", ref _ic4915[2513]), "map", ref _mc4940[531], Fn((V _arrowThis5020, int _argc5013, V o_5019, V _a5016, V _a5017, V _a5018, V[] _rest5014) => {
IC[] _ic5021 = _ic;
return GetC(o_5019, "e", ref _ic5021[2512]);
}, 1, "", true)));
tb_5012 = New(GV("Set", ref _ic4915[2517]), InvokeC((GetC(I_4912, "olTubes", ref _ic4915[2516]) is var _t5031 && Truthy(_t5031) ? _t5031 : Arr()), "map", ref _mc4940[532], Fn((V _arrowThis5029, int _argc5022, V t_5028, V _a5025, V _a5026, V _a5027, V[] _rest5023) => {
IC[] _ic5030 = _ic;
return GetC(t_5028, "e", ref _ic5030[2515]);
}, 1, "", true)));
InvokeC(GetC(r_5010, "out", ref _ic4915[2520]), "forEach", ref _mc4940[535], Fn((V _arrowThis5039, int _argc5032, V o_5038, V _a5035, V _a5036, V _a5037, V[] _rest5033) => {
MC[] _mc5041 = _mc;
IC[] _ic5040 = _ic;
if (!(Truthy(InvokeC(have_5011, "has", ref _mc5041[533], GetC(o_5038, "e", ref _ic5040[2518]))))) {
PushC(GetC(I_4912, "olEls", ref _ic5040[2519]), ref _mc5041[534], o_5038);
}
return default;
}, 1, "", true));
InvokeC(GetC(r_5010, "tubes", ref _ic4915[2523]), "forEach", ref _mc4940[538], Fn((V _arrowThis5049, int _argc5042, V t_5048, V _a5045, V _a5046, V _a5047, V[] _rest5043) => {
MC[] _mc5051 = _mc;
IC[] _ic5050 = _ic;
if (!(Truthy(InvokeC(tb_5012, "has", ref _mc5051[536], GetC(t_5048, "e", ref _ic5050[2521]))))) {
PushC(GetC(I_4912, "olTubes", ref _ic5050[2522]), ref _mc5051[537], t_5048);
}
return default;
}, 1, "", true));
SetC(I_4912, "olLate", InvokeC(GetC(I_4912, "olLate", ref _ic4915[2525]), "filter", ref _mc4940[540], Fn((V _arrowThis5059, int _argc5052, V e_5058, V _a5055, V _a5056, V _a5057, V[] _rest5053) => {
MC[] _mc5061 = _mc;
IC[] _ic5060 = _ic;
return (GeN(InvokeC(GetC(r_5010, "late", ref _ic5060[2524]), "indexOf", ref _mc5061[539], e_5058), 0D) ? V.True : V.False);
}, 1, "", true)), ref _ic4915[2526]);
Call(outline_102, V.Undef, I_4912);
}
}
}
return default;
}, 1, "outlineTick", false);
setLight_104 = Fn((V _self5062, int _argc5063, V I_5069, V L_5070, V _a5067, V _a5068, V[] _rest5064) => {
MC[] _mc5088 = _mc;
IC[] _ic5086 = _ic;
V svg_5071 = default;
V u_5072 = default;
V NS_5073 = default;
V df_5074 = default;
V mkL_5075 = default;
V T_5076 = default;
V tintOn_5077 = default;
V st_5078 = default;
V ac_5079 = default;
V rc_5080 = default;
V sh_5081 = default;
V mix_5082 = default;
V d_5083 = default;
V n_5084 = default;
V oc_5085 = default;
if (_self5062.IsNullish) _self5062 = GlobalV;
svg_5071 = (GetC(I_5069, "root", ref _ic5086[2527]) is var _t5087 && !Truthy(_t5087) ? _t5087 : GetC(GetC(I_5069, "root", ref _ic5086[2528]), "ownerSVGElement", ref _ic5086[2529]));
if (!(Truthy(svg_5071))) {
return default;
}
u_5072 = GetC(I_5069, "u", ref _ic5086[2530]);
NS_5073 = ((V)("http://www.w3.org/2000/svg"));
df_5074 = InvokeC(svg_5071, "querySelector", ref _mc5088[541], ((V)("defs")));
mkL_5075 = Fn((V _arrowThis5098, int _argc5089, V tag_5095, V at_5096, V par_5097, V _a5094, V[] _rest5090) => {
MC[] _mc5101 = _mc;
IC[] _ic5100 = _ic;
V e_5099 = default;
e_5099 = InvokeC(GV("document", ref _ic5100[2531]), "createElementNS", ref _mc5101[542], NS_5073, tag_5095);
InvokeC(Object_keys(at_5096), "forEach", ref _mc5101[544], Fn((V _arrowThis5109, int _argc5102, V k_5108, V _a5105, V _a5106, V _a5107, V[] _rest5103) => {
MC[] _mc5110 = _mc;
return InvokeC(e_5099, "setAttribute", ref _mc5110[543], k_5108, GetK(at_5096, k_5108));
}, 1, "", true));
if (Truthy(par_5097)) {
InvokeC(par_5097, "appendChild", ref _mc5101[545], e_5099);
}
return e_5099;
return default;
}, 3, "", true);
if (!(Truthy(GetC(I_5069, "lt", ref _ic5086[2532])))) {
V R_5111 = default;
V gm_5112 = default;
V tint_5113 = default;
V cast_5114 = default;
V part_5115 = default;
V E0_5116 = default;
V tailOL_5117 = default;
V wg0_5118 = default;
V whOL_5119 = default;
V WHISK_5120 = default;
if (!(Truthy(L_5070))) {
return default;
}
InvokeC(Object_keys(GetC(I_5069, "pg", ref _ic5086[2535])), "forEach", ref _mc5088[546], Fn((V _arrowThis5128, int _argc5121, V k_5127, V _a5124, V _a5125, V _a5126, V[] _rest5122) => {
IC[] _ic5129 = _ic;
SetC(GetK(GetC(I_5069, "pg", ref _ic5129[2533]), k_5127), "id", ((V)(JsStrBuf.Begin().S("pg").V(k_5127).V(u_5072).End())), ref _ic5129[2534]);
return default;
}, 1, "", true));
InvokeC(df_5074, "insertAdjacentHTML", ref _mc5088[549], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"lm").V(u_5072).S("\" maskUnits=\"userSpaceOnUse\" x=\"-12\" y=\"-25\" width=\"124\" height=\"128\" style=\"mask-type:alpha\">").V(InvokeC(InvokeC(Object_keys(GetC(I_5069, "pg", ref _ic5086[2536])), "map", ref _mc5088[547], Fn((V _arrowThis5137, int _argc5130, V k_5136, V _a5133, V _a5134, V _a5135, V[] _rest5131) => {
return ((V)(JsStrBuf.Begin().S("<use href=\"#pg").V(k_5136).V(u_5072).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5088[548], ((V)("")))).S("</mask>").S("<linearGradient id=\"la").V(u_5072).S("\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" x2=\"0\"><stop offset=\"0\"/><stop offset=\"1\"/></linearGradient>").S("<radialGradient id=\"lhg").V(u_5072).S("\" r=\"0.42\"><stop offset=\"0\"/><stop offset=\"1\"/></radialGradient>").S("<radialGradient id=\"lc").V(u_5072).S("\"><stop offset=\"0\" stop-opacity=\"1\"/><stop offset=\"0.45\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-opacity=\"0\"/></radialGradient>").End())));
R_5111 = Lit(ref _sh[44], _ln[44], ((V)((-12D))), ((V)((-25D))), ((V)(124D)), ((V)(128D)));
gm_5112 = Call(mkL_5075, V.Undef, ((V)("g")), Lit(ref _sh[45], _ln[45], ((V)(JsStrBuf.Begin().S("url(#lm").V(u_5072).S(")").End())), ((V)(1D))));
SetC(GetC(gm_5112, "style", ref _ic5086[2537]), "mixBlendMode", ((V)("multiply")), ref _ic5086[2538]);
tint_5113 = Call(mkL_5075, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[46], _ln[46], ((V)("#ffffff"))), R_5111), gm_5112);
Call(mkL_5075, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[47], _ln[47], ((V)(JsStrBuf.Begin().S("url(#la").V(u_5072).S(")").End()))), R_5111), gm_5112);
cast_5114 = Call(mkL_5075, V.Undef, ((V)("ellipse")), Lit(ref _sh[48], _ln[48], ((V)(JsStrBuf.Begin().S("url(#lc").V(u_5072).S(")").End())), ((V)(1D))));
InvokeC(GetC(GetC(I_5069, "shadow", ref _ic5086[2540]), "parentNode", ref _ic5086[2541]), "insertBefore", ref _mc5088[550], cast_5114, GetC(I_5069, "shadow", ref _ic5086[2539]));
part_5115 = NewObj(0).V;
InvokeC(LPARTS_82, "forEach", ref _mc5088[562], Fn((V _arrowThis5151, int _argc5138, V _a5140, V _a5141, V _a5142, V _a5143, V[] _rest5139) => {
MC[] _mc5158 = _mc;
IC[] _ic5157 = _ic;
V src_5152 = default;
V g_5153 = default;
V tube_5154 = default;
V P_5155 = default;
V mA_5156 = default;
V k_5146 = default;
V size_5148 = default;
V mode_5150 = default;
{ V _t5144 = ListOf(_a5140);
{ V _t5145 = GetIdx(_t5144, 0D);
k_5146 = _t5145; }
{ V _t5147 = GetIdx(_t5144, 1D);
size_5148 = _t5147; }
{ V _t5149 = GetIdx(_t5144, 2D);
mode_5150 = _t5149; }
}
src_5152 = Call(lightSrc_95, V.Undef, I_5069, k_5146);
if ((!(Truthy(src_5152)) || !(Truthy(GetK(GetC(I_5069, "pg", ref _ic5157[2542]), k_5146))))) {
return default;
}
g_5153 = Call(mkL_5075, V.Undef, ((V)("g")), Lit(ref _sh[49], _ln[49], ((V)("none")), ((V)(1D))));
tube_5154 = (SEqS(mode_5150, "tube") ? V.True : V.False);
if (Truthy(tube_5154)) {
InvokeC(df_5074, "insertAdjacentHTML", ref _mc5158[551], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"ltc").V(k_5146).V(u_5072).S("\" clipPathUnits=\"userSpaceOnUse\"><path clip-rule=\"evenodd\"/></clipPath>").End())));
} else {
InvokeC(df_5074, "insertAdjacentHTML", ref _mc5158[552], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"lsg").V(k_5146).V(u_5072).S("\" r=\"0.78\"><stop offset=\"0.42\"/><stop offset=\"0.72\"/><stop offset=\"0.9\"/><stop offset=\"1\"/></radialGradient>").End())));
}
P_5155 = Lit(ref _sh[53], _ln[53], k_5146, size_5148, src_5152, g_5153, tube_5154, Arr(), Call(rgbOf_89, V.Undef, src_5152), (Truthy(tube_5154) ? V.Null : InvokeC(df_5074, "querySelector", ref _mc5158[553], ((V)(JsStrBuf.Begin().S("#lsg").V(k_5146).V(u_5072).End())))), Call(mkL_5075, V.Undef, ((V)("path")), (Truthy(tube_5154) ? Lit(ref _sh[50], _ln[50], ((V)(JsStrBuf.Begin().S("url(#ltc").V(k_5146).V(u_5072).S(")").End()))) : Lit(ref _sh[51], _ln[51], ((V)(JsStrBuf.Begin().S("url(#lsg").V(k_5146).V(u_5072).S(")").End())))), g_5153), (Truthy(tube_5154) ? V.Null : Call(mkL_5075, V.Undef, ((V)("path")), Lit(ref _sh[52], _ln[52], ((V)(JsStrBuf.Begin().S("url(#lhg").V(u_5072).S(")").End()))), g_5153)), (Truthy(tube_5154) ? InvokeC(df_5074, "querySelector", ref _mc5158[554], ((V)(JsStrBuf.Begin().S("#ltc").V(k_5146).V(u_5072).S(" path").End()))) : V.Null));
InvokeC((GetK(LOCC_83, k_5146) is var _t5175 && Truthy(_t5175) ? _t5175 : Arr()), "forEach", ref _mc5158[558], Fn((V _arrowThis5170, int _argc5159, V _a5161, V _a5162, V _a5163, V _a5164, V[] _rest5160) => {
MC[] _mc5173 = _mc;
IC[] _ic5174 = _ic;
V os_5171 = default;
V id_5172 = default;
V o_5167 = default;
V w_5169 = default;
{ V _t5165 = ListOf(_a5161);
{ V _t5166 = GetIdx(_t5165, 0D);
o_5167 = _t5166; }
{ V _t5168 = GetIdx(_t5165, 1D);
w_5169 = _t5168; }
}
os_5171 = Call(lightSrc_95, V.Undef, I_5069, o_5167);
if (!(Truthy(os_5171))) {
return default;
}
id_5172 = ((V)(JsStrBuf.Begin().S("lo").V(k_5146).V(o_5167).V(u_5072).End()));
InvokeC(df_5074, "insertAdjacentHTML", ref _mc5173[555], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"").V(id_5172).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
PushC(GetC(P_5155, "occ", ref _ic5174[2543]), ref _mc5173[557], Lit(ref _sh[55], _ln[55], o_5167, w_5169, os_5171, InvokeC(df_5074, "querySelector", ref _mc5173[556], ((V)(JsStrBuf.Begin().S("#").V(id_5172).S(" path").End()))), Call(mkL_5075, V.Undef, ((V)("path")), Lit(ref _sh[54], _ln[54], ((V)(JsStrBuf.Begin().S("url(#").V(id_5172).S(")").End()))), g_5153)));
return default;
}, 1, "", true));
mA_5156 = InvokeC(GetK(GetC(I_5069, "pg", ref _ic5157[2544]), k_5146), "getAttribute", ref _mc5158[559], ((V)("mask")));
if (Truthy(mA_5156)) {
InvokeC(g_5153, "setAttribute", ref _mc5158[560], ((V)("mask")), mA_5156);
}
SetK(part_5115, k_5146, P_5155);
InvokeC(GetK(GetC(I_5069, "pg", ref _ic5157[2545]), k_5146), "after", ref _mc5158[561], g_5153);
return default;
}, 1, "", true));
E0_5116 = (GetC(I_5069, "E", ref _ic5086[2546]) is var _t5176 && Truthy(_t5176) ? _t5176 : NewObj(0).V);
tailOL_5117 = V.Null;
if (Truthy(((GetC(E0_5116, "tail", ref _ic5086[2547]) is var _t5177 && !Truthy(_t5177) ? _t5177 : (!(Truthy(GetC(E0_5116, "tailF", ref _ic5086[2548]))) ? V.True : V.False)) is var _t5178 && !Truthy(_t5178) ? _t5178 : (!(Truthy(GetC(part_5115, "tail", ref _ic5086[2549]))) ? V.True : V.False)))) {
V g_5179 = default;
V mp_5180 = default;
V tc_5181 = default;
InvokeC(df_5074, "insertAdjacentHTML", ref _mc5088[563], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"ltm").V(u_5072).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"none\" stroke=\"#fff\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path fill=\"none\" stroke=\"#000\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></mask>").End())));
g_5179 = Call(mkL_5075, V.Undef, ((V)("g")), Lit(ref _sh[56], _ln[56], ((V)("none")), ((V)(1D))));
mp_5180 = InvokeC(df_5074, "querySelectorAll", ref _mc5088[564], ((V)(JsStrBuf.Begin().S("#ltm").V(u_5072).S(" path").End())));
tc_5181 = Arr(((V)(200D)), ((V)(140D)), ((V)(100D)));
try {
tc_5181 = (Call(rgbP_88, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic5086[2552]), V.Undef, GetC(E0_5116, "tail", ref _ic5086[2551])), "stroke", ref _ic5086[2553])) is var _t5182 && Truthy(_t5182) ? _t5182 : tc_5181);
} catch (System.Exception _ex5183) {
V x_5184 = default;
x_5184 = Caught(_ex5183);

}
SetC(part_5115, "tail", Lit(ref _sh[58], _ln[58], ((V)("tail")), ((V)(16D)), GetC(E0_5116, "tail", ref _ic5086[2554]), g_5179, Arr(), (true ? V.True : V.False), tc_5181, Call(mkL_5075, V.Undef, ((V)("path")), Lit(ref _sh[57], _ln[57], ((V)("none")), ((V)("round")), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#ltm").V(u_5072).S(")").End()))), g_5179), GetI(mp_5180, 0), GetI(mp_5180, 1)), ref _ic5086[2555]);
InvokeC(GetC(GetC(I_5069, "pg", ref _ic5086[2556]), "tail", ref _ic5086[2557]), "after", ref _mc5088[565], g_5179);
}
wg0_5118 = ((GetC(E0_5116, "wh", ref _ic5086[2558]) is var _t5185 && !Truthy(_t5185) ? _t5185 : GetI(GetC(E0_5116, "wh", ref _ic5086[2559]), 0)) is var _t5186 && !Truthy(_t5186) ? _t5186 : GetC(GetI(GetC(E0_5116, "wh", ref _ic5086[2560]), 0), "parentNode", ref _ic5086[2561]));
whOL_5119 = V.Null;
WHISK_5120 = (false ? V.True : V.False);
if (Truthy(((WHISK_5120 is var _t5187 && !Truthy(_t5187) ? _t5187 : wg0_5118) is var _t5189 && !Truthy(_t5189) ? _t5189 : (!SEqS((InvokeC(wg0_5118, "getAttribute", ref _mc5088[566], ((V)("stroke"))) is var _t5188 && Truthy(_t5188) ? _t5188 : ((V)("none"))), "none") ? V.True : V.False)))) {
V g_5190 = default;
g_5190 = Call(mkL_5075, V.Undef, ((V)("g")), Lit(ref _sh[59], _ln[59], ((V)("none")), ((V)("round")), ((V)("round")), ((V)("none")), ((V)(1D))));
InvokeC(wg0_5118, "before", ref _mc5088[567], g_5190);
whOL_5119 = Lit(ref _sh[60], _ln[60], g_5190, wg0_5118, InvokeC(wg0_5118, "getAttribute", ref _mc5088[568], ((V)("stroke"))), (((V)(ToNum(InvokeC(wg0_5118, "getAttribute", ref _mc5088[569], ((V)("stroke-width")))))) is var _t5191 && Truthy(_t5191) ? _t5191 : ((V)(0.9))), InvokeC(GetC(E0_5116, "wh", ref _ic5086[2562]), "map", ref _mc5088[570], Fn((V _arrowThis5198, int _argc5192, V _a5194, V _a5195, V _a5196, V _a5197, V[] _rest5193) => {
return Call(mkL_5075, V.Undef, ((V)("path")), NewObj(0).V, g_5190);
}, 0, "", true)));
}
InvokeC(GetC(I_5069, "root", ref _ic5086[2563]), "appendChild", ref _mc5088[571], gm_5112);
SetC(I_5069, "lt", Lit(ref _sh[61], _ln[61], gm_5112, tint_5113, cast_5114, part_5115, tailOL_5117, whOL_5119, InvokeC(df_5074, "querySelector", ref _mc5088[572], ((V)(JsStrBuf.Begin().S("#la").V(u_5072).End()))), InvokeC(df_5074, "querySelector", ref _mc5088[573], ((V)(JsStrBuf.Begin().S("#lhg").V(u_5072).End())))), ref _ic5086[2564]);
}
T_5076 = GetC(I_5069, "lt", ref _ic5086[2565]);
SetC(T_5076, "L", (L_5070 is var _t5199 && Truthy(_t5199) ? _t5199 : V.Null), ref _ic5086[2566]);
InvokeC(InvokeC(Arr(GetC(T_5076, "cast", ref _ic5086[2571])), "concat", ref _mc5088[575], InvokeC(Object_values(GetC(T_5076, "part", ref _ic5086[2570])), "map", ref _mc5088[574], Fn((V _arrowThis5216, int _argc5209, V P_5215, V _a5212, V _a5213, V _a5214, V[] _rest5210) => {
IC[] _ic5217 = _ic;
return GetC(P_5215, "g", ref _ic5217[2569]);
}, 1, "", true))), "forEach", ref _mc5088[576], Fn((V _arrowThis5207, int _argc5200, V e_5206, V _a5203, V _a5204, V _a5205, V[] _rest5201) => {
IC[] _ic5208 = _ic;
SetC(GetC(e_5206, "style", ref _ic5208[2567]), "display", ((V)((Truthy(L_5070) ? "" : "none"))), ref _ic5208[2568]);
return default;
}, 1, "", true));
InvokeC(GetC(I_5069, "shadow", ref _ic5086[2574]), "setAttribute", ref _mc5088[577], ((V)("fill")), (Truthy((L_5070 is var _t5218 && !Truthy(_t5218) ? _t5218 : GetC(L_5070, "castC", ref _ic5086[2573]))) ? GetC(L_5070, "castC", ref _ic5086[2572]) : ((V)("#6a1b9a"))));
if (!(Truthy(L_5070))) {
SetC(GetC(GetC(T_5076, "gm", ref _ic5086[2575]), "style", ref _ic5086[2576]), "display", ((V)("none")), ref _ic5086[2577]);
if (Truthy(GetC(T_5076, "tailOL", ref _ic5086[2578]))) {
SetC(GetC(GetC(T_5076, "tailOL", ref _ic5086[2579]), "style", ref _ic5086[2580]), "display", ((V)("none")), ref _ic5086[2581]);
}
if (Truthy(GetC(T_5076, "whOL", ref _ic5086[2582]))) {
SetC(GetC(GetC(GetC(T_5076, "whOL", ref _ic5086[2583]), "g", ref _ic5086[2584]), "style", ref _ic5086[2585]), "display", ((V)("none")), ref _ic5086[2586]);
InvokeC(GetC(GetC(T_5076, "whOL", ref _ic5086[2589]), "wg", ref _ic5086[2590]), "setAttribute", ref _mc5088[578], ((V)("stroke")), GetC(GetC(T_5076, "whOL", ref _ic5086[2587]), "c0", ref _ic5086[2588]));
}
return default;
}
tintOn_5077 = ((!(!(Truthy((GetC(L_5070, "tint", ref _ic5086[2591]) is var _t5219 && !Truthy(_t5219) ? _t5219 : (!(Truthy(InvokeC(NewRegExp(RX6, "^#f{6}$", "i"), "test", ref _mc5088[579], GetC(L_5070, "tint", ref _ic5086[2592])))) ? V.True : V.False))))) || GtN((GetC(L_5070, "ao", ref _ic5086[2593]) is var _t5220 && Truthy(_t5220) ? _t5220 : ((V)(0D))), 0D)) ? V.True : V.False);
SetC(GetC(GetC(T_5076, "gm", ref _ic5086[2594]), "style", ref _ic5086[2595]), "display", ((V)((Truthy(tintOn_5077) ? "" : "none"))), ref _ic5086[2596]);
st_5078 = Fn((V _arrowThis5229, int _argc5221, V g_5227, V cols_5228, V _a5225, V _a5226, V[] _rest5222) => {
MC[] _mc5241 = _mc;
IC[] _ic5240 = _ic;
return InvokeC(new ArrBuilder().Spread(GetC(g_5227, "children", ref _ic5240[2597])).V, "forEach", ref _mc5241[582], Fn((V _arrowThis5238, int _argc5230, V s_5236, V i_5237, V _a5234, V _a5235, V[] _rest5231) => {
MC[] _mc5239 = _mc;
InvokeC(s_5236, "setAttribute", ref _mc5239[580], ((V)("stop-color")), GetI(GetK(cols_5228, i_5237), 0));
InvokeC(s_5236, "setAttribute", ref _mc5239[581], ((V)("stop-opacity")), GetI(GetK(cols_5228, i_5237), 1));
return default;
}, 2, "", true));
}, 2, "", true);
ac_5079 = ((GetC(L_5070, "aoC", ref _ic5086[2598]) is var _t5242 && Truthy(_t5242) ? _t5242 : GetC(L_5070, "shC", ref _ic5086[2599])) is var _t5243 && Truthy(_t5243) ? _t5243 : ((V)("#5a2a48")));
rc_5080 = (GetC(L_5070, "rimC", ref _ic5086[2600]) is var _t5244 && Truthy(_t5244) ? _t5244 : ((V)("#fff3d2")));
sh_5081 = (GetC(L_5070, "sh", ref _ic5086[2602]).IsNullish ? ((V)(0.4)) : GetC(L_5070, "sh", ref _ic5086[2601]));
mix_5082 = (GetC(L_5070, "shMix", ref _ic5086[2604]).IsNullish ? ((V)(1D)) : GetC(L_5070, "shMix", ref _ic5086[2603]));
Call(st_5078, V.Undef, GetC(T_5076, "ga", ref _ic5086[2605]), Arr(Arr(ac_5079, ((V)(0D))), Arr(ac_5079, (GetC(L_5070, "ao", ref _ic5086[2606]) is var _t5245 && Truthy(_t5245) ? _t5245 : ((V)(0D))))));
InvokeC(GetC(T_5076, "tint", ref _ic5086[2608]), "setAttribute", ref _mc5088[583], ((V)("fill")), (GetC(L_5070, "tint", ref _ic5086[2607]) is var _t5246 && Truthy(_t5246) ? _t5246 : ((V)("#ffffff"))));
Call(st_5078, V.Undef, GetC(T_5076, "ghi", ref _ic5086[2609]), Arr(Arr(rc_5080, (GetC(L_5070, "rim", ref _ic5086[2610]) is var _t5247 && Truthy(_t5247) ? _t5247 : ((V)(0D)))), Arr(rc_5080, ((V)(0D)))));
InvokeC(new ArrBuilder().Spread(GetC(InvokeC(GetC(GetC(T_5076, "cast", ref _ic5086[2612]), "ownerSVGElement", ref _ic5086[2613]), "querySelector", ref _mc5088[585], ((V)(JsStrBuf.Begin().S("#lc").V(u_5072).End()))), "children", ref _ic5086[2614])).V, "forEach", ref _mc5088[586], Fn((V _arrowThis5255, int _argc5248, V s_5254, V _a5251, V _a5252, V _a5253, V[] _rest5249) => {
MC[] _mc5258 = _mc;
IC[] _ic5256 = _ic;
return InvokeC(s_5254, "setAttribute", ref _mc5258[584], ((V)("stop-color")), (GetC(L_5070, "castC", ref _ic5256[2611]) is var _t5257 && Truthy(_t5257) ? _t5257 : ((V)("#2a1a30"))));
}, 1, "", true));
d_5083 = (GetC(L_5070, "dir", ref _ic5086[2615]) is var _t5259 && Truthy(_t5259) ? _t5259 : Arr(((V)(0.7)), ((V)(0.6))));
n_5084 = (((V)(Hypot(ToNum(GetI(d_5083, 0)), ToNum(GetI(d_5083, 1))))) is var _t5260 && Truthy(_t5260) ? _t5260 : ((V)(1D)));
SetC(T_5076, "dx", ((V)((ToNum(GetI(d_5083, 0)) / ToNum(n_5084)))), ref _ic5086[2616]);
SetC(T_5076, "dy", ((V)((ToNum(GetI(d_5083, 1)) / ToNum(n_5084)))), ref _ic5086[2617]);
InvokeC(GetC(T_5076, "ghi", ref _ic5086[2619]), "setAttribute", ref _mc5088[587], ((V)("cx")), ((V)(H423((0.5 - (0.24 * ToNum(GetC(T_5076, "dx", ref _ic5086[2618]))))))));
InvokeC(GetC(T_5076, "ghi", ref _ic5086[2621]), "setAttribute", ref _mc5088[588], ((V)("cy")), ((V)(H423((0.42 - (0.24 * ToNum(GetC(T_5076, "dy", ref _ic5086[2620]))))))));
InvokeC(Object_values(GetC(T_5076, "part", ref _ic5086[2640])), "forEach", ref _mc5088[595], Fn((V _arrowThis5268, int _argc5261, V P_5267, V _a5264, V _a5265, V _a5266, V[] _rest5262) => {
MC[] _mc5271 = _mc;
IC[] _ic5270 = _ic;
V sc_5269 = default;
SetC(P_5267, "sc", (Truthy(GetC(L_5070, "shC", ref _ic5270[2625])) ? Call(mixHex_94, V.Undef, Call(shadeOf_93, V.Undef, GetC(P_5267, "col", ref _ic5270[2622])), GetC(L_5070, "shC", ref _ic5270[2623]), mix_5082) : Call(shadeOf_93, V.Undef, GetC(P_5267, "col", ref _ic5270[2624]))), ref _ic5270[2626]);
sc_5269 = GetC(P_5267, "sc", ref _ic5270[2627]);
if (Truthy(GetC(P_5267, "gs", ref _ic5270[2628]))) {
Call(st_5078, V.Undef, GetC(P_5267, "gs", ref _ic5270[2629]), Arr(Arr(sc_5269, ((V)(0D))), Arr(sc_5269, ((V)((ToNum(sh_5081) * 0.42)))), Arr(sc_5269, ((V)((ToNum(sh_5081) * 0.85)))), Arr(sc_5269, sh_5081)));
InvokeC(GetC(P_5267, "gs", ref _ic5270[2631]), "setAttribute", ref _mc5271[589], ((V)("cx")), ((V)(H423((0.5 - (0.2 * ToNum(GetC(T_5076, "dx", ref _ic5270[2630]))))))));
InvokeC(GetC(P_5267, "gs", ref _ic5270[2633]), "setAttribute", ref _mc5271[590], ((V)("cy")), ((V)(H423((0.5 - (0.2 * ToNum(GetC(T_5076, "dy", ref _ic5270[2632]))))))));
}
if (Truthy(GetC(P_5267, "tube", ref _ic5270[2634]))) {
InvokeC(GetC(P_5267, "sh", ref _ic5270[2635]), "setAttribute", ref _mc5271[591], ((V)("fill")), sc_5269);
InvokeC(GetC(P_5267, "sh", ref _ic5270[2636]), "setAttribute", ref _mc5271[592], ((V)("opacity")), ((V)(H423((ToNum(sh_5081) * 0.8)))));
}
if (Truthy(GetC(P_5267, "st", ref _ic5270[2637]))) {
InvokeC(GetC(P_5267, "sh", ref _ic5270[2638]), "setAttribute", ref _mc5271[593], ((V)("stroke")), sc_5269);
InvokeC(GetC(P_5267, "sh", ref _ic5270[2639]), "setAttribute", ref _mc5271[594], ((V)("opacity")), ((V)(H423((ToNum(sh_5081) * 0.8)))));
}
return default;
}, 1, "", true));
oc_5085 = (GetC(L_5070, "occ", ref _ic5086[2642]).IsNullish ? sh_5081 : GetC(L_5070, "occ", ref _ic5086[2641]));
InvokeC(Object_values(GetC(T_5076, "part", ref _ic5086[2648])), "forEach", ref _mc5088[599], Fn((V _arrowThis5279, int _argc5272, V P_5278, V _a5275, V _a5276, V _a5277, V[] _rest5273) => {
MC[] _mc5291 = _mc;
IC[] _ic5290 = _ic;
return InvokeC(GetC(P_5278, "occ", ref _ic5290[2647]), "forEach", ref _mc5291[598], Fn((V _arrowThis5287, int _argc5280, V O_5286, V _a5283, V _a5284, V _a5285, V[] _rest5281) => {
MC[] _mc5289 = _mc;
IC[] _ic5288 = _ic;
InvokeC(GetC(O_5286, "e", ref _ic5288[2644]), "setAttribute", ref _mc5289[596], ((V)("fill")), GetC(P_5278, "sc", ref _ic5288[2643]));
InvokeC(GetC(O_5286, "e", ref _ic5288[2646]), "setAttribute", ref _mc5289[597], ((V)("opacity")), ((V)(H423(Min(0.9, ((ToNum(oc_5085) * ToNum(GetC(O_5286, "w", ref _ic5288[2645]))) * 1.3))))));
return default;
}, 1, "", true));
}, 1, "", true));
SetC(T_5076, "lw", (GetC(L_5070, "line", ref _ic5086[2649]) is var _t5292 && Truthy(_t5292) ? _t5292 : ((V)(0D))), ref _ic5086[2650]);
SetC(T_5076, "dirty", ((V)(1D)), ref _ic5086[2651]);
if (Truthy(GetC(T_5076, "whOL", ref _ic5086[2652]))) {
V W_5293 = default;
W_5293 = GetC(T_5076, "whOL", ref _ic5086[2653]);
SetC(GetC(GetC(W_5293, "g", ref _ic5086[2655]), "style", ref _ic5086[2656]), "display", ((V)((Truthy(GetC(T_5076, "lw", ref _ic5086[2654])) ? "" : "none"))), ref _ic5086[2657]);
InvokeC(GetC(W_5293, "wg", ref _ic5086[2661]), "setAttribute", ref _mc5088[600], ((V)("stroke")), (Truthy(GetC(T_5076, "lw", ref _ic5086[2660])) ? Call(mixHex_94, V.Undef, GetC(W_5293, "c0", ref _ic5086[2658]), ((V)("#ffffff")), ((V)(0.5))) : GetC(W_5293, "c0", ref _ic5086[2659])));
InvokeC(GetC(W_5293, "g", ref _ic5086[2667]), "setAttribute", ref _mc5088[601], ((V)("stroke")), (GetC(L_5070, "lineC", ref _ic5086[2662]) is var _t5296 && Truthy(_t5296) ? _t5296 : Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, ((GetC(I_5069, "E", ref _ic5086[2663]) is var _t5294 && !Truthy(_t5294) ? _t5294 : GetC(GetC(I_5069, "E", ref _ic5086[2664]), "skull", ref _ic5086[2665])) is var _t5295 && Truthy(_t5295) ? _t5295 : GetC(I_5069, "root", ref _ic5086[2666]))))));
InvokeC(GetC(W_5293, "g", ref _ic5086[2670]), "setAttribute", ref _mc5088[602], ((V)("stroke-width")), ((V)(H423(ToNum(Add(GetC(W_5293, "w0", ref _ic5086[2668]), ((V)((2D * Min(0.32, (ToNum(GetC(T_5076, "lw", ref _ic5086[2669])) * 0.3)))))))))));
InvokeC(GetC(W_5293, "ps", ref _ic5086[2673]), "forEach", ref _mc5088[603], Fn((V _arrowThis5304, int _argc5297, V q_5303, V _a5300, V _a5301, V _a5302, V[] _rest5298) => {
IC[] _ic5305 = _ic;
SetC(q_5303, "_d", V.Null, ref _ic5305[2671]);
SetC(q_5303, "_o", V.Null, ref _ic5305[2672]);
return default;
}, 1, "", true));
}
return default;
}, 2, "setLight", false);
litTick_105 = Fn((V _self5306, int _argc5307, V I_5313, V P_5314, V G_5315, V sq_5316, V[] _rest5308) => {
MC[] _mc5393 = _mc;
IC[] _ic5326 = _ic;
V T_5318 = default;
V L_5319 = default;
V S_5320 = default;
V cx_5321 = default;
V dx_5322 = default;
V dy_5323 = default;
double len_5324 = 0;
double off_5325 = 0;
V gl_5317 = default;
if (_self5306.IsNullish) _self5306 = GlobalV;
gl_5317 = (_argc5307 > 4 ? _rest5308[0] : V.Undef);
T_5318 = GetC(I_5313, "lt", ref _ic5326[2674]);
L_5319 = (T_5318 is var _t5327 && !Truthy(_t5327) ? _t5327 : GetC(T_5318, "L", ref _ic5326[2675]));
if (!(Truthy(L_5319))) {
return default;
}
S_5320 = Fn((V _arrowThis5337, int _argc5328, V e_5334, V a_5335, V v_5336, V _a5333, V[] _rest5329) => {
MC[] _mc5338 = _mc;
return InvokeC(e_5334, "setAttribute", ref _mc5338[604], a_5335, ((V)(H423(ToNum(v_5336)))));
}, 3, "", true);
cx_5321 = Add(Add(((V)(50D)), GetC(P_5314, "x", ref _ic5326[2676])), ((V)((ToNum(GetC(P_5314, "lean", ref _ic5326[2677])) * 0.1))));
dx_5322 = GetC(T_5318, "dx", ref _ic5326[2678]);
dy_5323 = GetC(T_5318, "dy", ref _ic5326[2679]);
if (!SEqS(GetC(GetC(GetC(T_5318, "gm", ref _ic5326[2680]), "style", ref _ic5326[2681]), "display", ref _ic5326[2682]), "none")) {
Call(S_5320, V.Undef, GetC(T_5318, "ga", ref _ic5326[2683]), ((V)("y1")), ((V)(((ToNum(G_5315) - 19D) - (ToNum(gl_5317) * 0.6)))));
Call(S_5320, V.Undef, GetC(T_5318, "ga", ref _ic5326[2684]), ((V)("y2")), ((V)((ToNum(Add(G_5315, ((V)(1D)))) - (ToNum(gl_5317) * 0.6)))));
}
InvokeC(Object_values(GetC(T_5318, "part", ref _ic5326[2785])), "forEach", ref _mc5393[632], Fn((V _arrowThis5346, int _argc5339, V Q_5345, V _a5342, V _a5343, V _a5344, V[] _rest5340) => {
MC[] _mc5355 = _mc;
IC[] _ic5354 = _ic;
V dd_5347 = default;
V vis_5348 = default;
V O_5349 = default;
V po_5350 = default;
V so_5351 = default;
double op_5352 = 0;
V fr_5353 = default;
dd_5347 = (InvokeC(GetC(Q_5345, "src", ref _ic5354[2685]), "getAttribute", ref _mc5355[605], ((V)("d"))) is var _t5356 && Truthy(_t5356) ? _t5356 : ((V)("")));
vis_5348 = ((dd_5347 is var _t5357 && !Truthy(_t5357) ? _t5357 : (!SEqS(GetC(GetC(GetC(Q_5345, "src", ref _ic5354[2686]), "style", ref _ic5354[2687]), "display", ref _ic5354[2688]), "none") ? V.True : V.False)) is var _t5358 && !Truthy(_t5358) ? _t5358 : (!SEqS(InvokeC(GetC(Q_5345, "src", ref _ic5354[2689]), "getAttribute", ref _mc5355[606], ((V)("opacity"))), "0") ? V.True : V.False));
O_5349 = (Truthy((GetC(Q_5345, "st", ref _ic5354[2691]) is var _t5359 && !Truthy(_t5359) ? _t5359 : GetC(T_5318, "lw", ref _ic5354[2692]))) ? GetC(T_5318, "tailOL", ref _ic5354[2690]) : V.Null);
if (!(Truthy(vis_5348))) {
if (!SEqS(GetC(GetC(GetC(Q_5345, "g", ref _ic5354[2693]), "style", ref _ic5354[2694]), "display", ref _ic5354[2695]), "none")) {
SetC(GetC(GetC(Q_5345, "g", ref _ic5354[2696]), "style", ref _ic5354[2697]), "display", ((V)("none")), ref _ic5354[2698]);
}
if (Truthy(O_5349)) {
SetC(GetC(O_5349, "style", ref _ic5354[2699]), "display", ((V)("none")), ref _ic5354[2700]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(Q_5345, "g", ref _ic5354[2701]), "style", ref _ic5354[2702]), "display", ref _ic5354[2703]), "none")) {
SetC(GetC(GetC(Q_5345, "g", ref _ic5354[2704]), "style", ref _ic5354[2705]), "display", ((V)("")), ref _ic5354[2706]);
}
if (!SEq(GetC(GetC(Q_5345, "g", ref _ic5354[2707]), "previousSibling", ref _ic5354[2708]), GetK(GetC(I_5313, "pg", ref _ic5354[2709]), GetC(Q_5345, "k", ref _ic5354[2710])))) {
InvokeC(GetK(GetC(I_5313, "pg", ref _ic5354[2712]), GetC(Q_5345, "k", ref _ic5354[2713])), "after", ref _mc5355[607], GetC(Q_5345, "g", ref _ic5354[2711]));
}
po_5350 = InvokeC(GetK(GetC(I_5313, "pg", ref _ic5354[2714]), GetC(Q_5345, "k", ref _ic5354[2715])), "getAttribute", ref _mc5355[608], ((V)("opacity")));
so_5351 = InvokeC(GetC(Q_5345, "src", ref _ic5354[2716]), "getAttribute", ref _mc5355[609], ((V)("opacity")));
op_5352 = ((po_5350.IsNullish ? 1D : ToNum(po_5350)) * (so_5351.IsNullish ? 1D : ToNum(so_5351)));
InvokeC(GetC(Q_5345, "g", ref _ic5354[2717]), "setAttribute", ref _mc5355[610], ((V)("opacity")), ((V)(H423(op_5352))));
if (Truthy(GetC(Q_5345, "st", ref _ic5354[2718]))) {
V tw_5360 = default;
V key_5361 = default;
double sw_5362 = 0;
double w_5363 = 0;
if (Truthy(O_5349)) {
if (SEqS(GetC(GetC(O_5349, "style", ref _ic5354[2719]), "display", ref _ic5354[2720]), "none")) {
SetC(GetC(O_5349, "style", ref _ic5354[2721]), "display", ((V)("")), ref _ic5354[2722]);
}
if (!SEq(GetC(O_5349, "nextSibling", ref _ic5354[2723]), GetC(GetC(I_5313, "pg", ref _ic5354[2724]), "tail", ref _ic5354[2725]))) {
InvokeC(GetC(GetC(I_5313, "pg", ref _ic5354[2726]), "tail", ref _ic5354[2727]), "before", ref _mc5355[611], O_5349);
}
InvokeC(O_5349, "setAttribute", ref _mc5355[612], ((V)("opacity")), ((V)(H423(op_5352))));
}
tw_5360 = (((V)(ToNum(InvokeC(GetC(Q_5345, "src", ref _ic5354[2728]), "getAttribute", ref _mc5355[613], ((V)("stroke-width")))))) is var _t5364 && Truthy(_t5364) ? _t5364 : ((V)(7D)));
key_5361 = Add(Add(dd_5347, tw_5360), GetC(T_5318, "lw", ref _ic5354[2729]));
if ((SEq(GetC(Q_5345, "d", ref _ic5354[2730]), key_5361) && !(Truthy(GetC(T_5318, "dirty", ref _ic5354[2731]))))) {
return default;
}
SetC(Q_5345, "d", key_5361, ref _ic5354[2732]);
sw_5362 = H423(ToNum(tw_5360));
w_5363 = (ToNum(tw_5360) * 0.36);
InvokeC(Arr(GetC(Q_5345, "sh", ref _ic5354[2733]), GetC(Q_5345, "mw", ref _ic5354[2734]), GetC(Q_5345, "mb", ref _ic5354[2735])), "forEach", ref _mc5355[616], Fn((V _arrowThis5372, int _argc5365, V e_5371, V _a5368, V _a5369, V _a5370, V[] _rest5366) => {
MC[] _mc5373 = _mc;
InvokeC(e_5371, "setAttribute", ref _mc5373[614], ((V)("d")), dd_5347);
InvokeC(e_5371, "setAttribute", ref _mc5373[615], ((V)("stroke-width")), ((V)(sw_5362)));
return default;
}, 1, "", true));
InvokeC(GetC(Q_5345, "mb", ref _ic5354[2736]), "setAttribute", ref _mc5355[617], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(((-ToNum(dx_5322)) * w_5363))).S(" ").N(H423(((-ToNum(dy_5323)) * w_5363))).S(")").End())));
if (Truthy(O_5349)) {
InvokeC(O_5349, "setAttribute", ref _mc5355[619], ((V)("d")), (InvokeC(GetC(Q_5345, "src", ref _ic5354[2737]), "getAttribute", ref _mc5355[618], ((V)("data-old"))) is var _t5374 && Truthy(_t5374) ? _t5374 : dd_5347));
InvokeC(O_5349, "setAttribute", ref _mc5355[620], ((V)("stroke-width")), ((V)(H423(ToNum(Add(tw_5360, ((V)((2D * ToNum(GetC(T_5318, "lw", ref _ic5354[2738])))))))))));
}
return default;
}
if (Truthy(((!SEq(GetC(Q_5345, "d", ref _ic5354[2739]), dd_5347) ? V.True : V.False) is var _t5375 && Truthy(_t5375) ? _t5375 : GetC(T_5318, "dirty", ref _ic5354[2740])))) {
SetC(Q_5345, "d", dd_5347, ref _ic5354[2741]);
InvokeC(GetC(Q_5345, "sh", ref _ic5354[2742]), "setAttribute", ref _mc5355[621], ((V)("d")), dd_5347);
if (Truthy(GetC(Q_5345, "hi", ref _ic5354[2743]))) {
InvokeC(GetC(Q_5345, "hi", ref _ic5354[2744]), "setAttribute", ref _mc5355[622], ((V)("d")), dd_5347);
}
if (Truthy(GetC(Q_5345, "tc", ref _ic5354[2745]))) {
double w_5376 = 0;
w_5376 = (ToNum(GetC(Q_5345, "size", ref _ic5354[2746])) * 0.22);
InvokeC(GetC(Q_5345, "tc", ref _ic5354[2747]), "setAttribute", ref _mc5355[623], ((V)("d")), Add(LRECT_84, dd_5347));
InvokeC(GetC(Q_5345, "tc", ref _ic5354[2748]), "setAttribute", ref _mc5355[624], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(((-ToNum(dx_5322)) * w_5376))).S(" ").N(H423(((-ToNum(dy_5323)) * w_5376))).S(")").End())));
}
}
fr_5353 = ((SEqS(GetI(GetC(Q_5345, "k", ref _ic5354[2749]), 0), "f") && !(!(NumTruthy(((double)(ToInt32(ToNum(InvokeC(GetC(GetC(I_5313, "pg", ref _ic5354[2752]), "body", ref _ic5354[2753]), "compareDocumentPosition", ref _mc5355[625], GetK(GetC(I_5313, "pg", ref _ic5354[2750]), GetC(Q_5345, "k", ref _ic5354[2751]))))) & ToInt32(4D))))))) ? V.True : V.False);
InvokeC(GetC(Q_5345, "occ", ref _ic5354[2784]), "forEach", ref _mc5355[631], Fn((V _arrowThis5384, int _argc5377, V O_5383, V _a5380, V _a5381, V _a5382, V[] _rest5378) => {
MC[] _mc5391 = _mc;
IC[] _ic5387 = _ic;
V od_5385 = default;
double k_5386 = 0;
if (SEqS(GetC(O_5383, "o", ref _ic5387[2754]), "body")) {
V dp_5388 = default;
dp_5388 = ((V)((Truthy(fr_5353) ? "none" : "")));
if (!SEq(GetC(GetC(GetC(O_5383, "e", ref _ic5387[2755]), "style", ref _ic5387[2756]), "display", ref _ic5387[2757]), dp_5388)) {
SetC(GetC(GetC(O_5383, "e", ref _ic5387[2758]), "style", ref _ic5387[2759]), "display", dp_5388, ref _ic5387[2760]);
}
} else {
if (Truthy(((SEqS(GetI(GetC(O_5383, "o", ref _ic5387[2761]), 0), "a") ? V.True : V.False) is var _t5389 && !Truthy(_t5389) ? _t5389 : GetK(GetC(I_5313, "pg", ref _ic5387[2762]), GetC(O_5383, "o", ref _ic5387[2763]))))) {
V dp_5390 = default;
dp_5390 = ((V)((NumTruthy(((double)(ToInt32(ToNum(InvokeC(GetK(GetC(I_5313, "pg", ref _ic5387[2766]), GetC(Q_5345, "k", ref _ic5387[2767])), "compareDocumentPosition", ref _mc5391[626], GetK(GetC(I_5313, "pg", ref _ic5387[2764]), GetC(O_5383, "o", ref _ic5387[2765]))))) & ToInt32(4D)))) ? "" : "none")));
if (!SEq(GetC(GetC(GetC(O_5383, "e", ref _ic5387[2768]), "style", ref _ic5387[2769]), "display", ref _ic5387[2770]), dp_5390)) {
SetC(GetC(GetC(O_5383, "e", ref _ic5387[2771]), "style", ref _ic5387[2772]), "display", dp_5390, ref _ic5387[2773]);
}
}
}
od_5385 = (InvokeC(GetC(O_5383, "src", ref _ic5387[2774]), "getAttribute", ref _mc5391[627], ((V)("d"))) is var _t5392 && Truthy(_t5392) ? _t5392 : ((V)("")));
if (((SEq(GetC(O_5383, "d", ref _ic5387[2775]), od_5385) && SEq(GetC(O_5383, "dd", ref _ic5387[2776]), dd_5347)) && !(Truthy(GetC(T_5318, "dirty", ref _ic5387[2777]))))) {
return default;
}
SetC(O_5383, "d", od_5385, ref _ic5387[2778]);
SetC(O_5383, "dd", dd_5347, ref _ic5387[2779]);
InvokeC(GetC(O_5383, "e", ref _ic5387[2780]), "setAttribute", ref _mc5391[628], ((V)("d")), dd_5347);
InvokeC(GetC(O_5383, "c", ref _ic5387[2781]), "setAttribute", ref _mc5391[629], ((V)("d")), od_5385);
k_5386 = (SEqS(GetC(O_5383, "o", ref _ic5387[2782]), "body") ? 1.6 : 1D);
InvokeC(GetC(O_5383, "c", ref _ic5387[2783]), "setAttribute", ref _mc5391[630], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(((ToNum(dx_5322) * 2.2) * k_5386))).S(" ").N(H423(((2.6 + (Max(0D, ToNum(dy_5323)) * 1.8)) * k_5386))).S(")").End())));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
SetC(T_5318, "dirty", ((V)(0D)), ref _ic5326[2786]);
if (Truthy((GetC(T_5318, "whOL", ref _ic5326[2787]) is var _t5394 && !Truthy(_t5394) ? _t5394 : GetC(T_5318, "lw", ref _ic5326[2788])))) {
InvokeC(GetC(GetC(I_5313, "E", ref _ic5326[2795]), "wh", ref _ic5326[2796]), "forEach", ref _mc5393[637], Fn((V _arrowThis5403, int _argc5395, V w_5401, V i_5402, V _a5399, V _a5400, V[] _rest5396) => {
MC[] _mc5408 = _mc;
IC[] _ic5407 = _ic;
V q_5404 = default;
V d_5405 = default;
V o_5406 = default;
q_5404 = GetK(GetC(GetC(T_5318, "whOL", ref _ic5407[2789]), "ps", ref _ic5407[2790]), i_5402);
if (!(Truthy(q_5404))) {
return default;
}
d_5405 = (InvokeC(w_5401, "getAttribute", ref _mc5408[633], ((V)("d"))) is var _t5409 && Truthy(_t5409) ? _t5409 : ((V)("")));
o_5406 = InvokeC(w_5401, "getAttribute", ref _mc5408[634], ((V)("opacity")));
if (!SEq(GetC(q_5404, "_d", ref _ic5407[2791]), d_5405)) {
SetC(q_5404, "_d", d_5405, ref _ic5407[2792]);
InvokeC(q_5404, "setAttribute", ref _mc5408[635], ((V)("d")), d_5405);
}
if (!SEq(GetC(q_5404, "_o", ref _ic5407[2793]), o_5406)) {
SetC(q_5404, "_o", o_5406, ref _ic5407[2794]);
if (!o_5406.IsNullish) {
InvokeC(q_5404, "setAttribute", ref _mc5408[636], ((V)("opacity")), ((V)(H423(Min(1D, (ToNum(o_5406) / 0.8))))));
}
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(I_5313, "faceW", ref _ic5326[2797]))) {
InvokeC((GetC(GetC(I_5313, "E", ref _ic5326[2810]), "eyes", ref _ic5326[2811]) is var _t5426 && Truthy(_t5426) ? _t5426 : Arr()), "forEach", ref _mc5393[644], Fn((V _arrowThis5417, int _argc5410, V o_5416, V _a5413, V _a5414, V _a5415, V[] _rest5411) => {
MC[] _mc5423 = _mc;
IC[] _ic5422 = _ic;
V ed_5418 = default;
V sw_5419 = default;
double w_5420 = 0;
V op_5421 = default;
if (!(Truthy(GetC(o_5416, "ring", ref _ic5422[2798])))) {
return default;
}
ed_5418 = (InvokeC(GetC(o_5416, "e", ref _ic5422[2799]), "getAttribute", ref _mc5423[638], ((V)("d"))) is var _t5424 && Truthy(_t5424) ? _t5424 : ((V)("")));
sw_5419 = (((V)(ToNum(InvokeC(GetC(o_5416, "e", ref _ic5422[2800]), "getAttribute", ref _mc5423[639], ((V)("stroke-width")))))) is var _t5425 && Truthy(_t5425) ? _t5425 : ((V)(0D)));
w_5420 = H423(ToNum(Add(sw_5419, ((V)((ToNum(GetC(I_5313, "faceW", ref _ic5422[2801])) * 1.7))))));
op_5421 = InvokeC(GetC(o_5416, "e", ref _ic5422[2802]), "getAttribute", ref _mc5423[640], ((V)("opacity")));
if (!SEq(GetC(o_5416, "ringD", ref _ic5422[2803]), ed_5418)) {
SetC(o_5416, "ringD", ed_5418, ref _ic5422[2804]);
InvokeC(GetC(o_5416, "ring", ref _ic5422[2805]), "setAttribute", ref _mc5423[641], ((V)("d")), ed_5418);
}
if (!SEqN(GetC(o_5416, "ringW", ref _ic5422[2806]), w_5420)) {
SetC(o_5416, "ringW", ((V)(w_5420)), ref _ic5422[2807]);
InvokeC(GetC(o_5416, "ring", ref _ic5422[2808]), "setAttribute", ref _mc5423[642], ((V)("stroke-width")), ((V)(w_5420)));
}
if (!op_5421.IsNullish) {
InvokeC(GetC(o_5416, "ring", ref _ic5422[2809]), "setAttribute", ref _mc5423[643], ((V)("opacity")), op_5421);
}
return default;
}, 1, "", true));
}
len_5324 = (ToNum((GetC(L_5319, "castLen", ref _ic5326[2812]) is var _t5427 && Truthy(_t5427) ? _t5427 : ((V)(16D)))) * (1D - Min(1D, (ToNum(gl_5317) / 60D))));
off_5325 = ((ToNum(dx_5322) * len_5324) * 0.55);
Call(S_5320, V.Undef, GetC(T_5318, "cast", ref _ic5326[2813]), ((V)("cx")), Add(cx_5321, ((V)(off_5325))));
Call(S_5320, V.Undef, GetC(T_5318, "cast", ref _ic5326[2814]), ((V)("cy")), Add(Add(G_5315, ((V)(0.8))), ((V)((System.Math.Abs(ToNum(dy_5323)) * 0.6)))));
Call(S_5320, V.Undef, GetC(T_5318, "cast", ref _ic5326[2815]), ((V)("rx")), ((V)(((27D * (1D + (ToNum(sq_5316) * 0.45))) + (System.Math.Abs(off_5325) * 0.8)))));
Call(S_5320, V.Undef, GetC(T_5318, "cast", ref _ic5326[2816]), ((V)("ry")), ((V)((6.2 * (1D - (ToNum(gl_5317) / 90D))))));
InvokeC(GetC(T_5318, "cast", ref _ic5326[2818]), "setAttribute", ref _mc5393[645], ((V)("opacity")), ((V)(H423((ToNum((GetC(L_5319, "cast", ref _ic5326[2817]) is var _t5428 && Truthy(_t5428) ? _t5428 : ((V)(0D)))) * Max(0D, (1D - (ToNum(gl_5317) / 45D))))))));
return default;
}, 5, "litTick", false);
mount_106 = Fn((V _self5429, int _argc5430, V host_5436, V key_5437, V opts_5438, V _a5435, V[] _rest5431) => {
MC[] _mc5455 = _mc;
IC[] _ic5450 = _ic;
V ak0_5439 = default;
V D_5440 = default;
V u_5441 = default;
V now_5442 = default;
V I_5443 = default;
V wrap_5444 = default;
V svg_5445 = default;
V HFB_5446 = default;
V holdOf_5447 = default;
V loc_5448 = default;
V up_5449 = default;
if (_self5429.IsNullish) _self5429 = GlobalV;
ak0_5439 = key_5437;
key_5437 = ((GetC(GV("window", ref _ic5450[2819]), "SQ_ALIAS", ref _ic5450[2820]) is var _t5451 && !Truthy(_t5451) ? _t5451 : GetK(GetC(GV("window", ref _ic5450[2821]), "SQ_ALIAS", ref _ic5450[2822]), key_5437)) is var _t5452 && Truthy(_t5452) ? _t5452 : key_5437);
opts_5438 = (opts_5438 is var _t5453 && Truthy(_t5453) ? _t5453 : NewObj(0).V);
D_5440 = (GetK(DEFS_42, key_5437) is var _t5454 && Truthy(_t5454) ? _t5454 : GetC(DEFS_42, "mittens", ref _ic5450[2823]));
u_5441 = ((V)(JsStrBuf.Begin().S("rv").N(++UID_79).End()));
now_5442 = InvokeC(GV("performance", ref _ic5450[2824]), "now", ref _mc5455[646]);
I_5443 = NewObj(33).Put("D", D_5440).Put("lookM", (!GetC(opts_5438, "look", ref _ic5450[2826]).IsNullish ? ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(GetC(opts_5438, "look", ref _ic5450[2825]))) | ToInt32(0D))))))) : V.Null)).Put("onState", GetC(opts_5438, "onState", ref _ic5450[2827])).Put("cur", Lit(ref _sh[62], _ln[62], ((V)("idle")), now_5442)).Put("prev", V.Null).Put("shots", Arr()).Put("press", (false ? V.True : V.False)).Put("spinOff", ((V)(0D))).Put("ptr", V.Null).Put("gl", Arr(((V)(0D)), ((V)(0D)))).Put("glAt", Add(now_5442, ((V)(1200D)))).Put("blinkT", ((V)((-1000000000D)))).Put("blinkAt", Add(now_5442, ((V)(1500D)))).Put("dbl", (false ? V.True : V.False)).Put("hs", ((V)(0D))).Put("lastSpin", V.Null).Put("queue", Arr()).Put("ctr", NewObj(0).V).Put("ctT", NewObj(0).V).Put("emL", NewObj(0).V).Put("parts", Arr()).Put("fidgets", (!SEq(GetC(opts_5438, "fidgets", ref _ic5450[2828]), (false ? V.True : V.False)) ? V.True : V.False)).Put("ak", ak0_5439).Put("flw", New(Fol_25, ((V)(1D)), ((V)(8D)))).Put("fex", New(Fol_25, ((V)(0D)), ((V)(22D)))).Put("fey", New(Fol_25, ((V)(0D)), ((V)(22D)))).Put("fhx", New(Fol_25, ((V)(0D)), ((V)(6.5)))).Put("fhy", New(Fol_25, ((V)(0D)), ((V)(6.5)))).Put("fp", New(Fol_25, ((V)(0D)), ((V)(14D)))).Put("fs", New(Fol_25, ((V)(0D)), ((V)(18D)), ((V)(0.55)))).Put("fx", New(Fol_25, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fl", New(Fol_25, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fsp", New(Fol_25, ((V)(0D)), ((V)(7D)), ((V)(0.7)))).V;
wrap_5444 = InvokeC(GV("document", ref _ic5450[2829]), "createElement", ref _mc5455[647], ((V)("div")));
SetC(GetC(wrap_5444, "style", ref _ic5450[2830]), "cssText", ((V)("position:relative;width:100%;height:100%;touch-action:none;cursor:pointer;user-select:none;-webkit-user-select:none;will-change:opacity;")), ref _ic5450[2831]);
SetC(host_5436, "innerHTML", ((V)("")), ref _ic5450[2832]);
InvokeC(host_5436, "appendChild", ref _mc5455[648], wrap_5444);
svg_5445 = Call(mk_40, V.Undef, ((V)("svg")), Lit(ref _sh[63], _ln[63], ((V)("0 0 100 100")), ((V)("100%")), ((V)("100%"))));
SetC(GetC(svg_5445, "style", ref _ic5450[2833]), "cssText", ((V)("position:absolute;inset:0;overflow:visible;pointer-events:none;")), ref _ic5450[2834]);
InvokeC(wrap_5444, "appendChild", ref _mc5455[649], svg_5445);
if (Truthy(((!(Truthy(GetK(DEFS_42, key_5437))) ? V.True : V.False) is var _t5456 && !Truthy(_t5456) ? _t5456 : GetC(GV("window", ref _ic5450[2835]), "RiveGeneric", ref _ic5450[2836])))) {
SetC(I_5443, "generic", (true ? V.True : V.False), ref _ic5450[2837]);
SetC(I_5443, "key", key_5437, ref _ic5450[2838]);
SetC(I_5443, "u", u_5441, ref _ic5450[2839]);
InvokeC(GetC(GV("window", ref _ic5450[2840]), "RiveGeneric", ref _ic5450[2841]), "build", ref _mc5455[650], I_5443, svg_5445, key_5437, Lit(ref _sh[64], _ln[64], mk_40, ellS_27, ellS1_29, ellAx1_38, toD_32, parsePath_26, ellAx_37, smoothD_33, SM_16, clamp_13, lerp_15, r2_14, ((V)(D2R_11)), ((V)(TAU_12)), Fol_25, earSec_39, flat_34, hull_35, closedD_36));
} else {
V g_5457 = default;
V FUR_5458 = default;
V CF_5459 = default;
V pg_5460 = default;
V E_5461 = default;
V face_5462 = default;
V wg_5463 = default;
V t0_5464 = default;
V t1_5465 = default;
V t2_5466 = default;
V t3_5467 = default;
V cub_5468 = default;
SetC(I_5443, "key", key_5437, ref _ic5450[2842]);
g_5457 = GetC(GetC(D_5440, "c", ref _ic5450[2843]), "g", ref _ic5450[2844]);
SetC(Call(mk_40, V.Undef, ((V)("defs")), NewObj(0).V, svg_5445), "innerHTML", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"g").V(u_5441).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(g_5457, 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(g_5457, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(g_5457, 2)).S("\"/></radialGradient>").S((Truthy(GetC(GetC(D_5440, "c", ref _ic5450[2851]), "ge", ref _ic5450[2852])) ? JsStrBuf.Begin().S("<radialGradient id=\"ge").V(u_5441).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(GetC(GetC(D_5440, "c", ref _ic5450[2845]), "ge", ref _ic5450[2846]), 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(GetC(GetC(D_5440, "c", ref _ic5450[2847]), "ge", ref _ic5450[2848]), 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(GetC(GetC(D_5440, "c", ref _ic5450[2849]), "ge", ref _ic5450[2850]), 2)).S("\"/></radialGradient>").End() : "")).S("<radialGradient id=\"ey").V(u_5441).S("\" cx=\"35%\" cy=\"30%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#6b5470\"/><stop offset=\"1\" stop-color=\"#2a1a30\"/></radialGradient>").S("<filter id=\"ft").V(u_5441).S("\" x=\"-15%\" y=\"-15%\" width=\"130%\" height=\"130%\">").V(Call(fabricFx_9, V.Undef)).S("<feComposite in2=\"SourceGraphic\" operator=\"in\"/><feBlend in=\"SourceGraphic\" mode=\"multiply\"/></filter>").S("<clipPath id=\"fc").V(u_5441).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5455[651], Fn((V _arrowThis5476, int _argc5469, V i_5475, V _a5472, V _a5473, V _a5474, V[] _rest5470) => {
return ((V)(JsStrBuf.Begin().S("<clipPath id=\"fk").V(i_5475).V(u_5441).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ek").V(i_5475).V(u_5441).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End()));
}, 1, "", true)), "join", ref _mc5455[652], ((V)("")))).S("<clipPath id=\"ec0").V(u_5441).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ec1").V(u_5441).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())), ref _ic5450[2853]);
if (Truthy(((SEqS(key_5437, "mittens") ? V.True : V.False) is var _t5477 && !Truthy(_t5477) ? _t5477 : GetC(D_5440, "arms", ref _ic5450[2854])))) {
SetC(I_5443, "hkx", ((V)((System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_5440, "arms", ref _ic5450[2855]), 0), "e", ref _ic5450[2856]), 0)))) / 18D))), ref _ic5450[2857]);
}
if (Truthy((((((!SEqS(key_5437, "mittens") && !(Truthy(GetC(D_5440, "mittensFrame", ref _ic5450[2858])))) ? V.True : V.False) is var _t5478 && !Truthy(_t5478) ? _t5478 : GetC(D_5440, "mouth", ref _ic5450[2859])) is var _t5479 && !Truthy(_t5479) ? _t5479 : GetC(D_5440, "eyes", ref _ic5450[2860])) is var _t5480 && !Truthy(_t5480) ? _t5480 : GetC(D_5440, "arms", ref _ic5450[2861])))) {
double pawY_5481 = 0;
V pawX_5482 = default;
V MY_5483 = default;
V CY_5484 = default;
V pl_5485 = default;
double kx_5486 = 0;
double mxk_5487 = 0;
pawY_5481 = (ToNum(Add(GetI(GetC(GetI(GetC(D_5440, "arms", ref _ic5450[2862]), 0), "e", ref _ic5450[2863]), 1), GetI(GetC(GetI(GetC(D_5440, "arms", ref _ic5450[2864]), 1), "e", ref _ic5450[2865]), 1))) / 2D);
pawX_5482 = GetI(GetC(GetI(GetC(D_5440, "arms", ref _ic5450[2866]), 0), "e", ref _ic5450[2867]), 0);
MY_5483 = Arr(((V)(17D)), ((V)(47D)), ((V)(58D)), ((V)(76D)), ((V)(95.5)));
CY_5484 = InvokeC(Arr(GetC(D_5440, "top", ref _ic5450[2868]), GetI(GetI(GetC(D_5440, "eyes", ref _ic5450[2869]), 0), 1), GetI(GetC(D_5440, "mouth", ref _ic5450[2870]), 1), ((V)(pawY_5481)), GetC(D_5440, "G", ref _ic5450[2871])), "map", ref _mc5455[653], Fn((V _arrowThis5497, int _argc5488, V v_5494, V i_5495, V a2_5496, V _a5493, V[] _rest5489) => {
return (Truthy((i_5495 is var _t5498 && !Truthy(_t5498) ? _t5498 : (Le(v_5494, GetIdx(a2_5496, (ToNum(i_5495) - 1D))) ? V.True : V.False))) ? Add(GetIdx(a2_5496, (ToNum(i_5495) - 1D)), ((V)(1D))) : v_5494);
}, 3, "", true));
pl_5485 = Fn((V _arrowThis5508, int _argc5499, V A_5505, V B_5506, V v_5507, V _a5504, V[] _rest5500) => {
{
double i_5509 = 0;
i_5509 = 1D;
while (true) {
if (!(Lt(((V)(i_5509)), GetLen(A_5505)))) break;
if ((Le(v_5507, GetIdx(A_5505, i_5509)) || (i_5509 == (ToNum(GetLen(A_5505)) - 1D)))) {
return Add(GetIdx(B_5506, (i_5509 - 1D)), ((V)((((ToNum(v_5507) - ToNum(GetIdx(A_5505, (i_5509 - 1D)))) * (ToNum(GetIdx(B_5506, i_5509)) - ToNum(GetIdx(B_5506, (i_5509 - 1D))))) / (ToNum(GetIdx(A_5505, i_5509)) - ToNum(GetIdx(A_5505, (i_5509 - 1D))))))));
}
i_5509++;
}
}
return default;
}, 3, "", true);
kx_5486 = Max(0.5, (System.Math.Abs((50D - ToNum(pawX_5482))) / 18D));
mxk_5487 = ((System.Math.Abs((50D - ToNum(GetI(GetC(D_5440, "mouth", ref _ic5450[2872]), 0)))) < 1D) ? 1D : 1D);
SetC(I_5443, "mapHand", FnTup((V _arrowThis5519, int _argc5511, V inX_5517, V hy_5518, V _a5515, V _a5516, V[] _rest5512) => {
return new Tup(((V)((ToNum(inX_5517) * kx_5486))), ((V)((ToNum(Call(pl_5485, V.Undef, MY_5483, CY_5484, Add(((V)(76D)), hy_5518))) - pawY_5481))));
}, 2, "", true), ref _ic5450[2873]);
SetC(I_5443, "foodK", ((V)(Max(0.05, Min(1.5, ((pawY_5481 - ToNum(GetI(GetC(D_5440, "mouth", ref _ic5450[2874]), 1))) / 18D))))), ref _ic5450[2875]);
SetC(I_5443, "toM", FnTup((V _arrowThis5528, int _argc5520, V x_5526, V y_5527, V _a5524, V _a5525, V[] _rest5521) => {
IC[] _ic5529 = _ic;
return new Tup(((V)((50D + (((ToNum(x_5526) - ToNum(GetI(GetC(D_5440, "head", ref _ic5529[2876]), 0))) / ToNum(GetI(GetC(D_5440, "head", ref _ic5529[2877]), 2))) * 29D)))), Call(pl_5485, V.Undef, CY_5484, MY_5483, y_5527));
}, 2, "", true), ref _ic5450[2878]);
SetC(I_5443, "fromM", FnTup((V _arrowThis5538, int _argc5530, V x_5536, V y_5537, V _a5534, V _a5535, V[] _rest5531) => {
IC[] _ic5539 = _ic;
return new Tup(Add(GetI(GetC(D_5440, "head", ref _ic5539[2879]), 0), ((V)((((ToNum(x_5536) - 50D) / 29D) * ToNum(GetI(GetC(D_5440, "head", ref _ic5539[2880]), 2)))))), Call(pl_5485, V.Undef, MY_5483, CY_5484, y_5537));
}, 2, "", true), ref _ic5450[2881]);
}
FUR_5458 = ((V)(JsStrBuf.Begin().S("url(#g").V(u_5441).S(")").End()));
CF_5459 = Fn((V _arrowThis5547, int _argc5540, V f_5546, V _a5543, V _a5544, V _a5545, V[] _rest5541) => {
MC[] _mc5548 = _mc;
return (Truthy(f_5546) ? InvokeC(((V)(ToStrS(f_5546))), "replace", ref _mc5548[654], NewRegExp(RX7, "url\\(#([^)]+)\\)", ""), ((V)(JsStrBuf.Begin().S("url(#$1").V(u_5441).S(")").End()))) : FUR_5458);
}, 1, "", true);
InvokeC(InvokeC(svg_5445, "querySelector", ref _mc5455[655], ((V)("defs"))), "insertAdjacentHTML", ref _mc5455[656], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"phz").V(u_5441).S("\"><stop offset=\"0\" stop-color=\"#cbcac7\" stop-opacity=\"0.85\"/><stop offset=\"0.5\" stop-color=\"#d3d2cf\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#d9d8d5\" stop-opacity=\"0\"/></radialGradient>").End())));
if (Truthy(GetC(D_5440, "grads", ref _ic5450[2882]))) {
InvokeC(InvokeC(svg_5445, "querySelector", ref _mc5455[661], ((V)("defs"))), "insertAdjacentHTML", ref _mc5455[662], ((V)("beforeend")), InvokeC(InvokeC(Object_keys(GetC(D_5440, "grads", ref _ic5450[2884])), "map", ref _mc5455[659], Fn((V _arrowThis5556, int _argc5549, V id_5555, V _a5552, V _a5553, V _a5554, V[] _rest5550) => {
MC[] _mc5570 = _mc;
IC[] _ic5569 = _ic;
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_5555).V(u_5441).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\">").V(InvokeC(InvokeC(GetK(GetC(D_5440, "grads", ref _ic5569[2883]), id_5555), "map", ref _mc5570[657], Fn((V _arrowThis5568, int _argc5557, V _a5559, V _a5560, V _a5561, V _a5562, V[] _rest5558) => {
V o_5565 = default;
V c_5567 = default;
{ V _t5563 = ListOf(_a5559);
{ V _t5564 = GetIdx(_t5563, 0D);
o_5565 = _t5564; }
{ V _t5566 = GetIdx(_t5563, 1D);
c_5567 = _t5566; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5565).S("\" stop-color=\"").V(c_5567).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5570[658], ((V)("")))).S("</radialGradient>").End()));
}, 1, "", true)), "join", ref _mc5455[660], ((V)(""))));
}
if (Truthy((GetC(D_5440, "mane", ref _ic5450[2885]) is var _t5571 && !Truthy(_t5571) ? _t5571 : GetC(GetC(D_5440, "mane", ref _ic5450[2886]), "hog", ref _ic5450[2887])))) {
V gs_5572 = default;
gs_5572 = ((GetC(D_5440, "grads", ref _ic5450[2888]) is var _t5574 && !Truthy(_t5574) ? _t5574 : GetK(GetC(D_5440, "grads", ref _ic5450[2889]), GetI((InvokeC(((V)(ToStrS(GetC(GetC(D_5440, "mane", ref _ic5450[2890]), "fill", ref _ic5450[2891])))), "match", ref _mc5455[663], NewRegExp(RX7, "url\\(#([^)]+)\\)", "")) is var _t5573 && Truthy(_t5573) ? _t5573 : Arr()), 1))) is var _t5575 && Truthy(_t5575) ? _t5575 : Arr(Arr(((V)("0")), ((V)("#a8794e"))), Arr(((V)("1")), ((V)("#5a3a22")))));
InvokeC(InvokeC(svg_5445, "querySelector", ref _mc5455[666], ((V)("defs"))), "insertAdjacentHTML", ref _mc5455[667], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"hg").V(u_5441).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"40\" cy=\"38\" r=\"58\">").V(InvokeC(InvokeC(gs_5572, "map", ref _mc5455[664], Fn((V _arrowThis5587, int _argc5576, V _a5578, V _a5579, V _a5580, V _a5581, V[] _rest5577) => {
V o_5584 = default;
V c_5586 = default;
{ V _t5582 = ListOf(_a5578);
{ V _t5583 = GetIdx(_t5582, 0D);
o_5584 = _t5583; }
{ V _t5585 = GetIdx(_t5582, 1D);
c_5586 = _t5585; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5584).S("\" stop-color=\"").V(c_5586).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5455[665], ((V)("")))).S("</radialGradient>").End())));
}
SetC(I_5443, "shadow", Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[65], _ln[65], ((V)("#6a1b9a")), ((V)(0.2))), svg_5445), ref _ic5450[2892]);
SetC(I_5443, "root", Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[66], _ln[66], ((V)(JsStrBuf.Begin().S("url(#ft").V(u_5441).S(")").End()))), svg_5445), ref _ic5450[2893]);
SetC(I_5443, "pg", NewObj(0).V, ref _ic5450[2894]);
SetC(I_5443, "u", u_5441, ref _ic5450[2895]);
InvokeC(Arr(((V)("mane")), ((V)("tail")), ((V)("footL")), ((V)("footR")), ((V)("body")), ((V)("coatB")), ((V)("earL")), ((V)("earR")), ((V)("head")), ((V)("maneF")), ((V)("collar")), ((V)("pup")), ((V)("prop")), ((V)("armL")), ((V)("armR"))), "forEach", ref _mc5455[668], Fn((V _arrowThis5595, int _argc5588, V k_5594, V _a5591, V _a5592, V _a5593, V[] _rest5589) => {
IC[] _ic5596 = _ic;
return SetK(GetC(I_5443, "pg", ref _ic5596[2897]), k_5594, Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(I_5443, "root", ref _ic5596[2896])));
}, 1, "", true));
pg_5460 = GetC(I_5443, "pg", ref _ic5450[2898]);
E_5461 = SetC(I_5443, "E", NewObj(0).V, ref _ic5450[2899]);
if (Truthy((GetC(D_5440, "collar", ref _ic5450[2900]) is var _t5597 && !Truthy(_t5597) ? _t5597 : GetC(GetC(D_5440, "collar", ref _ic5450[2901]), "ring", ref _ic5450[2902])))) {
V g_5598 = default;
V Q0_5599 = default;
V gb_5600 = default;
g_5598 = GetC(pg_5460, "collar", ref _ic5450[2903]);
InvokeC(InvokeC(svg_5445, "querySelector", ref _mc5455[669], ((V)("defs"))), "insertAdjacentHTML", ref _mc5455[670], ((V)("beforeend")), ((V)(JsStrBuf.Begin().V(Call(Fn((V _arrowThis5610, int _argc5603, V M_5609, V _a5606, V _a5607, V _a5608, V[] _rest5604) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tg").V(u_5441).S("\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(M_5609, 0)).S("\"/><stop offset=\"0.45\" stop-color=\"").V(GetI(M_5609, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(M_5609, 2)).S("\"/></radialGradient>").End()));
}, 1, "", true), V.Undef, ((GetC(D_5440, "tag", ref _ic5450[2904]) is var _t5601 && !Truthy(_t5601) ? _t5601 : GetC(GetC(D_5440, "tag", ref _ic5450[2905]), "metal", ref _ic5450[2906])) is var _t5602 && Truthy(_t5602) ? _t5602 : Arr(((V)("#fff7c4")), ((V)("#ffd84a")), ((V)("#c9921c")))))).S("<linearGradient id=\"bg").V(u_5441).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0a8\"/><stop offset=\"1\" stop-color=\"#c9921c\"/></linearGradient>").S("<filter id=\"csb").V(u_5441).S("\" x=\"-20%\" y=\"-50%\" width=\"140%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.7\"/></filter>").End())));
SetC(E_5461, "cr", Lit(ref _sh[80], _ln[80], Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[67], _ln[67], ((V)("none")), ((V)("#6a3d14")), ((V)(1.7)), ((V)(0.22)), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#csb").V(u_5441).S(")").End()))), g_5598), Array_from(Lit(ref _sh[68], _ln[68], ((V)(48D))), Fn((V _arrowThis5617, int _argc5611, V _a5613, V _a5614, V _a5615, V _a5616, V[] _rest5612) => {
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[69], _ln[69], ((V)(0.3)), ((V)("round"))), g_5598);
}, 0, "", true)), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[70], _ln[70], ((V)("none")), GetC(GetC(GetC(D_5440, "collar", ref _ic5450[2907]), "ring", ref _ic5450[2908]), "light", ref _ic5450[2909]), ((V)(0.6)), ((V)("round")), ((V)(0.85))), g_5598), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[71], _ln[71], ((V)("none")), GetC(GetC(GetC(D_5440, "collar", ref _ic5450[2910]), "ring", ref _ic5450[2911]), "dark", ref _ic5450[2912]), ((V)(0.55)), ((V)("round")), ((V)(0.7))), g_5598), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[72], _ln[72], ((V)("none")), (GetC(GetC(GetC(D_5440, "collar", ref _ic5450[2913]), "ring", ref _ic5450[2914]), "stitch", ref _ic5450[2915]) is var _t5618 && Truthy(_t5618) ? _t5618 : ((V)("#ffd6df"))), ((V)(0.32)), ((V)("0.9 0.75")), ((V)("round")), ((V)(0.8))), g_5598), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[73], _ln[73], ((V)(JsStrBuf.Begin().S("url(#bg").V(u_5441).S(")").End())), ((V)("#a8761a")), ((V)(0.35))), g_5598), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[74], _ln[74], GetC(GetC(GetC(D_5440, "collar", ref _ic5450[2916]), "ring", ref _ic5450[2917]), "dark", ref _ic5450[2918])), g_5598), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[75], _ln[75], ((V)("none")), ((V)("#c9921c")), ((V)(0.6)), ((V)("round"))), g_5598), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[76], _ln[76], ((V)("none")), (((GetC(D_5440, "tag", ref _ic5450[2919]) is var _t5619 && !Truthy(_t5619) ? _t5619 : GetC(GetC(D_5440, "tag", ref _ic5450[2920]), "metal", ref _ic5450[2921])) is var _t5620 && !Truthy(_t5620) ? _t5620 : GetI(GetC(GetC(D_5440, "tag", ref _ic5450[2922]), "metal", ref _ic5450[2923]), 3)) is var _t5621 && Truthy(_t5621) ? _t5621 : ((V)("#c9921c"))), ((V)(0.55))), g_5598), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[77], _ln[77], ((V)(JsStrBuf.Begin().S("url(#tg").V(u_5441).S(")").End())), (((GetC(D_5440, "tag", ref _ic5450[2924]) is var _t5622 && !Truthy(_t5622) ? _t5622 : GetC(GetC(D_5440, "tag", ref _ic5450[2925]), "metal", ref _ic5450[2926])) is var _t5623 && !Truthy(_t5623) ? _t5623 : GetI(GetC(GetC(D_5440, "tag", ref _ic5450[2927]), "metal", ref _ic5450[2928]), 3)) is var _t5624 && Truthy(_t5624) ? _t5624 : ((V)("#b07d14"))), ((V)(0.45))), g_5598), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[78], _ln[78], ((V)("none")), (((GetC(D_5440, "tag", ref _ic5450[2929]) is var _t5625 && !Truthy(_t5625) ? _t5625 : GetC(GetC(D_5440, "tag", ref _ic5450[2930]), "metal", ref _ic5450[2931])) is var _t5626 && !Truthy(_t5626) ? _t5626 : GetI(GetC(GetC(D_5440, "tag", ref _ic5450[2932]), "metal", ref _ic5450[2933]), 2)) is var _t5627 && Truthy(_t5627) ? _t5627 : ((V)("#e8b52c"))), ((V)(0.35))), g_5598), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[79], _ln[79], ((V)("#ffffff")), ((V)(0.75))), g_5598)), ref _ic5450[2934]);
InvokeC(InvokeC(svg_5445, "querySelector", ref _mc5455[671], ((V)("defs"))), "insertAdjacentHTML", ref _mc5455[672], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"cm").V(u_5441).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"#fff\"/><path fill=\"#fff\"/></mask>").End())));
Q0_5599 = GetC(E_5461, "cr", ref _ic5450[2935]);
gb_5600 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[81], _ln[81], ((V)(JsStrBuf.Begin().S("url(#cm").V(u_5441).S(")").End()))), g_5598);
InvokeC(g_5598, "insertBefore", ref _mc5455[673], gb_5600, GetC(g_5598, "firstChild", ref _ic5450[2936]));
InvokeC(InvokeC(Arr(GetC(Q0_5599, "sh", ref _ic5450[2944])), "concat", ref _mc5455[675], GetC(Q0_5599, "segs", ref _ic5450[2937]), Arr(GetC(Q0_5599, "hl", ref _ic5450[2938]), GetC(Q0_5599, "lo", ref _ic5450[2939]), GetC(Q0_5599, "st", ref _ic5450[2940]), GetC(Q0_5599, "bk", ref _ic5450[2941]), GetC(Q0_5599, "bki", ref _ic5450[2942]), GetC(Q0_5599, "bkp", ref _ic5450[2943]))), "forEach", ref _mc5455[676], Fn((V _arrowThis5635, int _argc5628, V e_5634, V _a5631, V _a5632, V _a5633, V[] _rest5629) => {
MC[] _mc5636 = _mc;
return InvokeC(gb_5600, "appendChild", ref _mc5636[674], e_5634);
}, 1, "", true));
SetC(Q0_5599, "mk", new ArrBuilder().Spread(InvokeC(svg_5445, "querySelectorAll", ref _mc5455[677], ((V)(JsStrBuf.Begin().S("#cm").V(u_5441).S(" path").End())))).V, ref _ic5450[2945]);
} else {
if (Truthy(GetC(D_5440, "collar", ref _ic5450[2946]))) {
SetC(E_5461, "collar", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[82], _ln[82], GetC(GetC(D_5440, "collar", ref _ic5450[2947]), "fill", ref _ic5450[2948])), GetC(pg_5460, "collar", ref _ic5450[2949])), ref _ic5450[2950]);
SetC(E_5461, "tag", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], GetC(GetC(D_5440, "tag", ref _ic5450[2951]), "fill", ref _ic5450[2952]), ((V)("#ffffff")), ((V)(0.8))), GetC(pg_5460, "collar", ref _ic5450[2953])), ref _ic5450[2954]);
}
}
if (Truthy(GetC(D_5440, "tail3", ref _ic5450[2955]))) {
InvokeC(InvokeC(svg_5445, "querySelector", ref _mc5455[678], ((V)("defs"))), "insertAdjacentHTML", ref _mc5455[679], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tb").V(u_5441).S("\"><stop offset=\"0\" stop-color=\"").V((GetC(GetC(D_5440, "c", ref _ic5450[2956]), "tailB", ref _ic5450[2957]) is var _t5637 && Truthy(_t5637) ? _t5637 : ((V)("#eba264")))).S("\"/><stop offset=\"0.55\" stop-color=\"").V((GetC(GetC(D_5440, "c", ref _ic5450[2958]), "tailB", ref _ic5450[2959]) is var _t5638 && Truthy(_t5638) ? _t5638 : ((V)("#eba264")))).S("\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"").V((GetC(GetC(D_5440, "c", ref _ic5450[2960]), "tailB", ref _ic5450[2961]) is var _t5639 && Truthy(_t5639) ? _t5639 : ((V)("#eba264")))).S("\" stop-opacity=\"0\"/></radialGradient>").End())));
SetC(E_5461, "tailT", InvokeC(Arr(((V)(1.55)), ((V)(1.25))), "map", ref _mc5455[680], Fn((V _arrowThis5646, int _argc5640, V _a5642, V _a5643, V _a5644, V _a5645, V[] _rest5641) => {
IC[] _ic5647 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[84], _ln[84], ((V)("none")), GetC(GetC(D_5440, "c", ref _ic5647[2962]), "tail", ref _ic5647[2963]), ((V)("round")), ((V)("round"))), GetC(pg_5460, "tail", ref _ic5647[2964]));
}, 0, "", true)), ref _ic5450[2965]);
if (Truthy(GetC(D_5440, "tailTaper", ref _ic5450[2966]))) {
SetC(E_5461, "tailF", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[85], _ln[85], GetC(GetC(D_5440, "c", ref _ic5450[2967]), "tail", ref _ic5450[2968])), GetC(pg_5460, "tail", ref _ic5450[2969])), ref _ic5450[2970]);
InvokeC(InvokeC(svg_5445, "querySelector", ref _mc5455[681], ((V)("defs"))), "insertAdjacentHTML", ref _mc5455[682], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<filter id=\"tsb").V(u_5441).S("\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.9\"/></filter>").End())));
SetC(E_5461, "tailS", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[86], _ln[86], (GetC(D_5440, "tailShade", ref _ic5450[2971]) is var _t5648 && Truthy(_t5648) ? _t5648 : ((V)("#c9873f"))), ((V)(0.38)), ((V)(JsStrBuf.Begin().S("url(#tsb").V(u_5441).S(")").End())), ((V)(JsStrBuf.Begin().S("url(#tsc").V(u_5441).S(")").End()))), GetC(pg_5460, "tail", ref _ic5450[2972])), ref _ic5450[2973]);
InvokeC(InvokeC(svg_5445, "querySelector", ref _mc5455[683], ((V)("defs"))), "insertAdjacentHTML", ref _mc5455[684], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"tsc").V(u_5441).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
SetC(E_5461, "tailSC", InvokeC(svg_5445, "querySelector", ref _mc5455[685], ((V)(JsStrBuf.Begin().S("#tsc").V(u_5441).S(" path").End()))), ref _ic5450[2974]);
}
}
SetC(E_5461, "tail", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[87], _ln[87], ((V)("none")), GetC(GetC(D_5440, "c", ref _ic5450[2975]), "tail", ref _ic5450[2976]), ((V)(7D)), ((V)("round")), ((V)("round"))), GetC(pg_5460, "tail", ref _ic5450[2977])), ref _ic5450[2978]);
SetC(E_5461, "tailH", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[88], _ln[88], ((V)("none")), (GetC(GetC(D_5440, "c", ref _ic5450[2979]), "tailHL", ref _ic5450[2980]) is var _t5649 && Truthy(_t5649) ? _t5649 : ((V)("#ffd2a3"))), ((V)(2D)), ((V)("round")), ((V)(0.55)), ((V)(1D))), GetC(pg_5460, "tail", ref _ic5450[2981])), ref _ic5450[2982]);
if (Truthy(GetC(D_5440, "tail3", ref _ic5450[2983]))) {
SetC(E_5461, "tailB", Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[89], _ln[89], ((V)(JsStrBuf.Begin().S("url(#tb").V(u_5441).S(")").End())), ((V)(1D))), GetC(pg_5460, "tail", ref _ic5450[2984])), ref _ic5450[2985]);
}
SetC(E_5461, "feet", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5455[687], Fn((V _arrowThis5657, int _argc5650, V i_5656, V _a5653, V _a5654, V _a5655, V[] _rest5651) => {
MC[] _mc5663 = _mc;
IC[] _ic5660 = _ic;
V p_5658 = default;
V lg_5659 = default;
p_5658 = GetK(pg_5460, ((V)((Truthy(i_5656) ? "footR" : "footL"))));
lg_5659 = (Truthy((GetC(D_5440, "web", ref _ic5660[2991]) is var _t5662 && !Truthy(_t5662) ? _t5662 : GetC(GetC(D_5440, "web", ref _ic5660[2992]), "leg", ref _ic5660[2993]))) ? Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[90], _ln[90], ((V)("none")), Call(CF_5459, V.Undef, (GetC(GetC(GetC(D_5440, "web", ref _ic5660[2986]), "leg", ref _ic5660[2987]), "fill", ref _ic5660[2988]) is var _t5661 && Truthy(_t5661) ? _t5661 : GetC(GetC(D_5440, "c", ref _ic5660[2989]), "foot", ref _ic5660[2990]))), ((V)("round"))), p_5658) : V.Null);
return Lit(ref _sh[93], _ln[93], lg_5659, Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[91], _ln[91], Call(CF_5459, V.Undef, GetC(GetC(D_5440, "c", ref _ic5660[2994]), "foot", ref _ic5660[2995]))), p_5658), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[92], _ln[92], GetC(GetC(D_5440, "c", ref _ic5660[2996]), "pad", ref _ic5660[2997]), ((V)(0.9)), ((V)(JsStrBuf.Begin().S("url(#fk").V(i_5656).V(u_5441).S(")").End()))), p_5658), InvokeC(svg_5445, "querySelector", ref _mc5663[686], ((V)(JsStrBuf.Begin().S("#fk").V(i_5656).V(u_5441).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5450[2998]);
if (Truthy(GetC(D_5440, "mane", ref _ic5450[2999]))) {
V ma_5664 = default;
ma_5664 = Lit(ref _sh[94], _ln[94], Call(CF_5459, V.Undef, GetC(GetC(D_5440, "mane", ref _ic5450[3000]), "fill", ref _ic5450[3001])), (Truthy(GetC(GetC(D_5440, "mane", ref _ic5450[3004]), "stroke", ref _ic5450[3005])) ? Call(CF_5459, V.Undef, GetC(GetC(D_5440, "mane", ref _ic5450[3002]), "stroke", ref _ic5450[3003])) : ((V)("none"))), (GetC(GetC(D_5440, "mane", ref _ic5450[3006]), "sw", ref _ic5450[3007]) is var _t5665 && Truthy(_t5665) ? _t5665 : ((V)(0D))), ((V)("round")));
SetC(E_5461, "mane", Call(mk_40, V.Undef, ((V)("path")), ma_5664, GetC(pg_5460, "mane", ref _ic5450[3008])), ref _ic5450[3009]);
if (Truthy(GetC(GetC(D_5440, "mane", ref _ic5450[3010]), "spiky", ref _ic5450[3011]))) {
SetC(E_5461, "maneF", Call(mk_40, V.Undef, ((V)("path")), ma_5664, GetC(pg_5460, "maneF", ref _ic5450[3012])), ref _ic5450[3013]);
}
}
SetC(E_5461, "body", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], Call(CF_5459, V.Undef, GetC(GetC(D_5440, "c", ref _ic5450[3014]), "body", ref _ic5450[3015]))), GetC(pg_5460, "body", ref _ic5450[3016])), ref _ic5450[3017]);
if (Truthy(GetC(D_5440, "hideBody", ref _ic5450[3018]))) {
SetC(GetC(GetC(E_5461, "body", ref _ic5450[3019]), "style", ref _ic5450[3020]), "display", ((V)("none")), ref _ic5450[3021]);
}
if (Truthy((GetC(D_5440, "belly", ref _ic5450[3022]) is var _t5666 && Truthy(_t5666) ? _t5666 : GetC(D_5440, "bellyD", ref _ic5450[3023])))) {
SetC(E_5461, "belly", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[96], _ln[96], Call(CF_5459, V.Undef, (Truthy(GetC(D_5440, "bellyD", ref _ic5450[3027])) ? GetC(GetC(D_5440, "bellyD", ref _ic5450[3024]), "fill", ref _ic5450[3025]) : GetI(GetC(D_5440, "belly", ref _ic5450[3026]), 4)))), GetC(pg_5460, "body", ref _ic5450[3028])), ref _ic5450[3029]);
}
SetC(E_5461, "bodyG", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], ((V)("#93b84a")), ((V)(0D))), GetC(pg_5460, "body", ref _ic5450[3030])), ref _ic5450[3031]);
if (Truthy(GetC(D_5440, "neck3", ref _ic5450[3032]))) {
SetC(E_5461, "neck3", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[98], _ln[98], Call(CF_5459, V.Undef, (GetC(GetC(D_5440, "neck3", ref _ic5450[3033]), "fill", ref _ic5450[3034]) is var _t5667 && Truthy(_t5667) ? _t5667 : GetC(GetC(D_5440, "c", ref _ic5450[3035]), "body", ref _ic5450[3036])))), GetC(pg_5460, "body", ref _ic5450[3037])), ref _ic5450[3038]);
InvokeC(GetC(pg_5460, "body", ref _ic5450[3041]), "insertBefore", ref _mc5455[688], GetC(E_5461, "neck3", ref _ic5450[3039]), GetC(E_5461, "body", ref _ic5450[3040]));
}
if (Truthy(GetC(D_5440, "lumps", ref _ic5450[3042]))) {
SetC(E_5461, "lumps", InvokeC(GetC(D_5440, "lumps", ref _ic5450[3047]), "map", ref _mc5455[689], Fn((V _arrowThis5675, int _argc5668, V L_5674, V _a5671, V _a5672, V _a5673, V[] _rest5669) => {
IC[] _ic5676 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[99], _ln[99], Call(CF_5459, V.Undef, (GetC(L_5674, "fill", ref _ic5676[3043]) is var _t5677 && Truthy(_t5677) ? _t5677 : GetC(GetC(D_5440, "c", ref _ic5676[3044]), "body", ref _ic5676[3045])))), GetC(pg_5460, "body", ref _ic5676[3046]));
}, 1, "", true)), ref _ic5450[3048]);
}
if (Truthy((GetC(D_5440, "spots3", ref _ic5450[3049]) is var _t5678 && !Truthy(_t5678) ? _t5678 : GetC(D_5440, "body3", ref _ic5450[3050])))) {
SetC(E_5461, "spots3", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[100], _ln[100], Call(CF_5459, V.Undef, (GetC(GetC(D_5440, "spots3", ref _ic5450[3051]), "fill", ref _ic5450[3052]) is var _t5679 && Truthy(_t5679) ? _t5679 : ((V)("#5a3a1e")))), (!GetC(GetC(D_5440, "spots3", ref _ic5450[3055]), "op", ref _ic5450[3056]).IsNullish ? GetC(GetC(D_5440, "spots3", ref _ic5450[3053]), "op", ref _ic5450[3054]) : ((V)(1D)))), GetC(pg_5460, "body", ref _ic5450[3057])), ref _ic5450[3058]);
}
SetC(E_5461, "ears", InvokeC(GetC(D_5440, "ears", ref _ic5450[3068]), "map", ref _mc5455[691], Fn((V _arrowThis5688, int _argc5680, V ed_5686, V i_5687, V _a5684, V _a5685, V[] _rest5681) => {
MC[] _mc5693 = _mc;
IC[] _ic5690 = _ic;
V p_5689 = default;
p_5689 = GetK(pg_5460, ((V)((GtN(GetC(ed_5686, "side", ref _ic5690[3059]), 0D) ? "earR" : "earL"))));
return Lit(ref _sh[103], _ln[103], Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[101], _ln[101], (Truthy(GetC(ed_5686, "fill", ref _ic5690[3063])) ? Call(CF_5459, V.Undef, GetC(ed_5686, "fill", ref _ic5690[3060])) : (Truthy(GetC(GetC(D_5440, "c", ref _ic5690[3061]), "ge", ref _ic5690[3062])) ? ((V)(JsStrBuf.Begin().S("url(#ge").V(u_5441).S(")").End())) : FUR_5458))), p_5689), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[102], _ln[102], Call(CF_5459, V.Undef, (GetC(ed_5686, "innerFill", ref _ic5690[3064]) is var _t5691 && Truthy(_t5691) ? _t5691 : GetC(GetC(D_5440, "c", ref _ic5690[3065]), "inner", ref _ic5690[3066]))), (GetC(ed_5686, "innerOp", ref _ic5690[3067]) is var _t5692 && Truthy(_t5692) ? _t5692 : ((V)(0.8))), ((V)(JsStrBuf.Begin().S("url(#ek").V(i_5687).V(u_5441).S(")").End()))), p_5689), InvokeC(svg_5445, "querySelector", ref _mc5693[690], ((V)(JsStrBuf.Begin().S("#ek").V(i_5687).V(u_5441).S(" path").End()))));
return default;
}, 2, "", true)), ref _ic5450[3069]);
InvokeC(GetC(D_5440, "ears", ref _ic5450[3077]), "forEach", ref _mc5455[694], Fn((V _arrowThis5702, int _argc5694, V ed_5700, V i_5701, V _a5698, V _a5699, V[] _rest5695) => {
MC[] _mc5707 = _mc;
IC[] _ic5704 = _ic;
V m_5703 = default;
if ((!(Truthy(GetC(ed_5700, "lobe", ref _ic5704[3070]))) && !(Truthy(((GetC(D_5440, "earSlide", ref _ic5704[3071]) is var _t5705 && !Truthy(_t5705) ? _t5705 : (!(Truthy(GetC(ed_5700, "flop", ref _ic5704[3072]))) ? V.True : V.False)) is var _t5706 && !Truthy(_t5706) ? _t5706 : (!(Truthy(GetC(ed_5700, "behind", ref _ic5704[3073]))) ? V.True : V.False)))))) {
return default;
}
m_5703 = Call(mk_40, V.Undef, ((V)("mask")), Lit(ref _sh[104], _ln[104], ((V)(JsStrBuf.Begin().S("em").V(i_5701).V(u_5441).End())), ((V)("userSpaceOnUse")), ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D))), InvokeC(svg_5445, "querySelector", ref _mc5707[692], ((V)("defs"))));
Call(mk_40, V.Undef, ((V)("rect")), Lit(ref _sh[105], _ln[105], ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D)), ((V)("#fff"))), m_5703);
SetC(GetK(GetC(E_5461, "ears", ref _ic5704[3074]), i_5701), "mk", Arr(Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[106], _ln[106], ((V)("#000"))), m_5703), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[107], _ln[107], ((V)("#000"))), m_5703)), ref _ic5704[3075]);
InvokeC(GetK(pg_5460, ((V)((GtN(GetC(ed_5700, "side", ref _ic5704[3076]), 0D) ? "earR" : "earL")))), "setAttribute", ref _mc5707[693], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#em").V(i_5701).V(u_5441).S(")").End())));
return default;
}, 2, "", true));
if (Truthy(GetC(D_5440, "tufts", ref _ic5450[3078]))) {
SetC(E_5461, "tuftB", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5460, "head", ref _ic5450[3079])), ref _ic5450[3080]);
}
SetC(E_5461, "skull", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], Call(CF_5459, V.Undef, GetC(GetC(D_5440, "c", ref _ic5450[3081]), "head", ref _ic5450[3082]))), GetC(pg_5460, "head", ref _ic5450[3083])), ref _ic5450[3084]);
SetC(E_5461, "hx", InvokeC((GetC(D_5440, "headExtra", ref _ic5450[3088]) is var _t5718 && Truthy(_t5718) ? _t5718 : Arr()), "map", ref _mc5455[695], Fn((V _arrowThis5715, int _argc5708, V h_5714, V _a5711, V _a5712, V _a5713, V[] _rest5709) => {
IC[] _ic5716 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[109], _ln[109], Call(CF_5459, V.Undef, GetC(h_5714, "fill", ref _ic5716[3085])), (GetC(h_5714, "op", ref _ic5716[3086]) is var _t5717 && Truthy(_t5717) ? _t5717 : ((V)(1D)))), GetC(pg_5460, "head", ref _ic5716[3087]));
}, 1, "", true)), ref _ic5450[3089]);
if (Truthy(GetC(D_5440, "crest", ref _ic5450[3090]))) {
SetC(E_5461, "crest", InvokeC(GetC(D_5440, "crest", ref _ic5450[3095]), "map", ref _mc5455[696], Fn((V _arrowThis5726, int _argc5719, V c_5725, V _a5722, V _a5723, V _a5724, V[] _rest5720) => {
IC[] _ic5727 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[110], _ln[110], Call(CF_5459, V.Undef, (GetC(c_5725, "fill", ref _ic5727[3091]) is var _t5728 && Truthy(_t5728) ? _t5728 : GetC(GetC(D_5440, "c", ref _ic5727[3092]), "inner", ref _ic5727[3093])))), GetC(pg_5460, "earL", ref _ic5727[3094]));
}, 1, "", true)), ref _ic5450[3096]);
}
if (Truthy(GetC(D_5440, "tufts", ref _ic5450[3097]))) {
SetC(E_5461, "tuftF", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5460, "head", ref _ic5450[3098])), ref _ic5450[3099]);
SetC(E_5461, "tuftG", InvokeC(GetC(D_5440, "tufts", ref _ic5450[3101]), "map", ref _mc5455[697], Fn((V _arrowThis5735, int _argc5729, V _a5731, V _a5732, V _a5733, V _a5734, V[] _rest5730) => {
IC[] _ic5736 = _ic;
return Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(E_5461, "tuftF", ref _ic5736[3100]));
}, 0, "", true)), ref _ic5450[3102]);
SetC(E_5461, "tufts", InvokeC(GetC(D_5440, "tufts", ref _ic5450[3105]), "map", ref _mc5455[698], Fn((V _arrowThis5745, int _argc5737, V t_5743, V i_5744, V _a5741, V _a5742, V[] _rest5738) => {
IC[] _ic5746 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[111], _ln[111], Call(CF_5459, V.Undef, (GetC(t_5743, "fill", ref _ic5746[3103]) is var _t5747 && Truthy(_t5747) ? _t5747 : ((V)("url(#wcr)"))))), GetK(GetC(E_5461, "tuftG", ref _ic5746[3104]), i_5744));
}, 2, "", true)), ref _ic5450[3106]);
SetC(E_5461, "tuftsB", InvokeC(GetC(D_5440, "tufts", ref _ic5450[3109]), "map", ref _mc5455[699], Fn((V _arrowThis5755, int _argc5748, V t_5754, V _a5751, V _a5752, V _a5753, V[] _rest5749) => {
IC[] _ic5756 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[112], _ln[112], Call(CF_5459, V.Undef, (GetC(t_5754, "fill", ref _ic5756[3107]) is var _t5757 && Truthy(_t5757) ? _t5757 : ((V)("url(#wcr)"))))), GetC(E_5461, "tuftB", ref _ic5756[3108]));
}, 1, "", true)), ref _ic5450[3110]);
SetC(E_5461, "tuftsW", InvokeC(GetC(D_5440, "tufts", ref _ic5450[3114]), "map", ref _mc5455[700], Fn((V _arrowThis5766, int _argc5758, V t_5764, V i_5765, V _a5762, V _a5763, V[] _rest5759) => {
IC[] _ic5767 = _ic;
return (Truthy(GetC(t_5764, "white", ref _ic5767[3113])) ? Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[113], _ln[113], (GetI(GetC(t_5764, "white", ref _ic5767[3111]), 3) is var _t5768 && Truthy(_t5768) ? _t5768 : ((V)("#fffef4")))), GetK(GetC(E_5461, "tuftG", ref _ic5767[3112]), i_5765)) : V.Null);
}, 2, "", true)), ref _ic5450[3115]);
InvokeC(InvokeC(svg_5445, "querySelector", ref _mc5455[703], ((V)("defs"))), "insertAdjacentHTML", ref _mc5455[704], ((V)("beforeend")), InvokeC(InvokeC(GetC(D_5440, "tufts", ref _ic5450[3116]), "map", ref _mc5455[701], Fn((V _arrowThis5777, int _argc5769, V t_5775, V i_5776, V _a5773, V _a5774, V[] _rest5770) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tfg").V(i_5776).V(u_5441).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"50\" cy=\"46\" r=\"60\"><stop offset=\"0\" stop-color=\"#000\"/><stop offset=\"0\" stop-color=\"#fff\"/></radialGradient>").S("<mask id=\"tfm").V(i_5776).V(u_5441).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><rect x=\"-60\" y=\"-60\" width=\"220\" height=\"220\" fill=\"url(#tfg").V(i_5776).V(u_5441).S(")\"/></mask>").End()));
}, 2, "", true)), "join", ref _mc5455[702], ((V)(""))));
InvokeC(GetC(E_5461, "tufts", ref _ic5450[3120]), "forEach", ref _mc5455[708], Fn((V _arrowThis5786, int _argc5778, V el_5784, V i_5785, V _a5782, V _a5783, V[] _rest5779) => {
MC[] _mc5789 = _mc;
IC[] _ic5788 = _ic;
V gq_5787 = default;
InvokeC(GetK(GetC(E_5461, "tuftG", ref _ic5788[3117]), i_5785), "setAttribute", ref _mc5789[705], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#tfm").V(i_5785).V(u_5441).S(")").End())));
gq_5787 = InvokeC(svg_5445, "querySelector", ref _mc5789[706], ((V)(JsStrBuf.Begin().S("#tfg").V(i_5785).V(u_5441).End())));
SetC(el_5784, "_g", gq_5787, ref _ic5788[3118]);
SetC(el_5784, "_s", InvokeC(gq_5787, "querySelectorAll", ref _mc5789[707], ((V)("stop"))), ref _ic5788[3119]);
return default;
}, 2, "", true));
}
face_5462 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[114], _ln[114], ((V)(JsStrBuf.Begin().S("url(#fc").V(u_5441).S(")").End()))), GetC(pg_5460, "head", ref _ic5450[3121]));
SetC(E_5461, "muzzle", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[115], _ln[115], GetC(GetC(D_5440, "c", ref _ic5450[3122]), "muzzle", ref _ic5450[3123])), face_5462), ref _ic5450[3124]);
InvokeC((GetC(E_5461, "hx", ref _ic5450[3126]) is var _t5800 && Truthy(_t5800) ? _t5800 : Arr()), "forEach", ref _mc5455[710], Fn((V _arrowThis5797, int _argc5790, V el_5796, V _a5793, V _a5794, V _a5795, V[] _rest5791) => {
MC[] _mc5799 = _mc;
IC[] _ic5798 = _ic;
return InvokeC(face_5462, "insertBefore", ref _mc5799[709], el_5796, GetC(E_5461, "muzzle", ref _ic5798[3125]));
}, 1, "", true));
SetC(E_5461, "tintR", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[116], _ln[116], ((V)("#ff4040")), ((V)(0D))), face_5462), ref _ic5450[3127]);
SetC(E_5461, "tintG", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[117], _ln[117], ((V)("#93b84a")), ((V)(0D))), face_5462), ref _ic5450[3128]);
SetC(E_5461, "stripes", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[118], _ln[118], ((V)("none")), GetC(GetC(D_5440, "c", ref _ic5450[3129]), "stripe", ref _ic5450[3130]), ((V)(2D)), ((V)("round"))), face_5462), ref _ic5450[3131]);
SetC(E_5461, "back", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], ((V)("none")), GetC(GetC(D_5440, "c", ref _ic5450[3132]), "stripe", ref _ic5450[3133]), (GetC(D_5440, "backW", ref _ic5450[3134]) is var _t5801 && Truthy(_t5801) ? _t5801 : ((V)(2.2))), ((V)("round"))), face_5462), ref _ic5450[3135]);
SetC(E_5461, "fx", InvokeC((GetC(D_5440, "faceExtra", ref _ic5450[3143]) is var _t5815 && Truthy(_t5815) ? _t5815 : Arr()), "map", ref _mc5455[711], Fn((V _arrowThis5809, int _argc5802, V fe_5808, V _a5805, V _a5806, V _a5807, V[] _rest5803) => {
IC[] _ic5810 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), (Truthy((GetC(fe_5808, "stroke", ref _ic5810[3141]) is var _t5814 && !Truthy(_t5814) ? _t5814 : (!(Truthy(GetC(fe_5808, "fill", ref _ic5810[3142]))) ? V.True : V.False))) ? Lit(ref _sh[120], _ln[120], ((V)("none")), GetC(fe_5808, "stroke", ref _ic5810[3136]), (GetC(fe_5808, "sw", ref _ic5810[3137]) is var _t5811 && Truthy(_t5811) ? _t5811 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[121], _ln[121], Call(CF_5459, V.Undef, GetC(fe_5808, "fill", ref _ic5810[3138])), (GetC(fe_5808, "stroke", ref _ic5810[3139]) is var _t5812 && Truthy(_t5812) ? _t5812 : ((V)("none"))), (GetC(fe_5808, "sw", ref _ic5810[3140]) is var _t5813 && Truthy(_t5813) ? _t5813 : ((V)(0D))))), face_5462);
}, 1, "", true)), ref _ic5450[3144]);
SetC(E_5461, "nose", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[122], _ln[122], GetC(GetC(D_5440, "c", ref _ic5450[3145]), "nose", ref _ic5450[3146])), face_5462), ref _ic5450[3147]);
if (Truthy(GetC(D_5440, "noseHL", ref _ic5450[3148]))) {
SetC(E_5461, "noseHL", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[123], _ln[123], ((V)("#ffffff"))), face_5462), ref _ic5450[3149]);
}
SetC(E_5461, "cheeks", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5455[712], Fn((V _arrowThis5822, int _argc5816, V _a5818, V _a5819, V _a5820, V _a5821, V[] _rest5817) => {
IC[] _ic5823 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[124], _ln[124], GetC(GetC(D_5440, "c", ref _ic5823[3150]), "cheek", ref _ic5823[3151])), face_5462);
}, 0, "", true)), ref _ic5450[3152]);
SetC(E_5461, "eyes", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5455[714], Fn((V _arrowThis5831, int _argc5824, V i_5830, V _a5827, V _a5828, V _a5829, V[] _rest5825) => {
MC[] _mc5835 = _mc;
V gg_5832 = default;
V e_5833 = default;
V hg_5834 = default;
gg_5832 = Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, face_5462);
e_5833 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[125], _ln[125], ((V)(JsStrBuf.Begin().S("url(#ey").V(u_5441).S(")").End())), ((V)("#2a1a30")), ((V)("round")), ((V)("round"))), gg_5832);
hg_5834 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[126], _ln[126], ((V)(JsStrBuf.Begin().S("url(#ec").V(i_5830).V(u_5441).S(")").End()))), gg_5832);
return Lit(ref _sh[130], _ln[130], gg_5832, e_5833, Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[127], _ln[127], ((V)("#a8dcff")), ((V)(0D))), hg_5834), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[128], _ln[128], ((V)("#fff"))), hg_5834), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[129], _ln[129], ((V)("#fff"))), hg_5834), InvokeC(svg_5445, "querySelector", ref _mc5835[713], ((V)(JsStrBuf.Begin().S("#ec").V(i_5830).V(u_5441).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5450[3153]);
if (Truthy((GetC(D_5440, "eyeDome", ref _ic5450[3154]) is var _t5836 && !Truthy(_t5836) ? _t5836 : GetC(E_5461, "tuftG", ref _ic5450[3155])))) {
InvokeC(GetC(E_5461, "eyes", ref _ic5450[3159]), "forEach", ref _mc5455[716], Fn((V _arrowThis5845, int _argc5837, V o_5843, V i_5844, V _a5841, V _a5842, V[] _rest5838) => {
MC[] _mc5847 = _mc;
IC[] _ic5846 = _ic;
if (Truthy(GetK(GetC(E_5461, "tuftG", ref _ic5846[3156]), i_5844))) {
InvokeC(GetK(GetC(E_5461, "tuftG", ref _ic5846[3158]), i_5844), "appendChild", ref _mc5847[715], GetC(o_5843, "g", ref _ic5846[3157]));
}
return default;
}, 2, "", true));
}
SetC(E_5461, "mopen", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], ((V)("#7a2a40"))), face_5462), ref _ic5450[3160]);
SetC(E_5461, "tongue", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[132], _ln[132], ((V)("#ff8fa3"))), face_5462), ref _ic5450[3161]);
SetC(E_5461, "mouth", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[133], _ln[133], ((V)("none")), GetC(GetC(D_5440, "c", ref _ic5450[3162]), "mouth", ref _ic5450[3163]), ((V)(1.2)), ((V)("round")), ((V)("round"))), face_5462), ref _ic5450[3164]);
SetC(E_5461, "tout", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[134], _ln[134], ((V)("#ff7f9a")), ((V)("#e0607e")), ((V)(0.3)), ((V)(0D))), face_5462), ref _ic5450[3165]);
wg_5463 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[135], _ln[135], ((V)("none")), GetC(GetC(D_5440, "c", ref _ic5450[3166]), "whisker", ref _ic5450[3167]), ((V)(0.9)), ((V)("round"))), GetC(pg_5460, "head", ref _ic5450[3168]));
SetC(E_5461, "wh", InvokeC(GetC(D_5440, "whiskers", ref _ic5450[3169]), "map", ref _mc5455[717], Fn((V _arrowThis5854, int _argc5848, V _a5850, V _a5851, V _a5852, V _a5853, V[] _rest5849) => {
return Call(mk_40, V.Undef, ((V)("path")), NewObj(0).V, wg_5463);
}, 0, "", true)), ref _ic5450[3170]);
if (Truthy(GetC(D_5440, "snout", ref _ic5450[3171]))) {
if (Truthy(GetC(GetC(D_5440, "snout", ref _ic5450[3172]), "jaw", ref _ic5450[3173]))) {
SetC(E_5461, "snoutJ", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[136], _ln[136], Call(CF_5459, V.Undef, ((GetC(GetC(GetC(D_5440, "snout", ref _ic5450[3174]), "jaw", ref _ic5450[3175]), "fill", ref _ic5450[3176]) is var _t5855 && Truthy(_t5855) ? _t5855 : GetC(GetC(D_5440, "snout", ref _ic5450[3177]), "fill", ref _ic5450[3178])) is var _t5856 && Truthy(_t5856) ? _t5856 : GetC(GetC(D_5440, "c", ref _ic5450[3179]), "muzzle", ref _ic5450[3180]))), (GetC(GetC(D_5440, "snout", ref _ic5450[3181]), "stroke", ref _ic5450[3182]) is var _t5857 && Truthy(_t5857) ? _t5857 : ((V)("none"))), (GetC(GetC(D_5440, "snout", ref _ic5450[3183]), "sw", ref _ic5450[3184]) is var _t5858 && Truthy(_t5858) ? _t5858 : ((V)(0D)))), GetC(pg_5460, "head", ref _ic5450[3185])), ref _ic5450[3186]);
}
SetC(E_5461, "snout", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[137], _ln[137], Call(CF_5459, V.Undef, (GetC(GetC(D_5440, "snout", ref _ic5450[3187]), "fill", ref _ic5450[3188]) is var _t5859 && Truthy(_t5859) ? _t5859 : GetC(GetC(D_5440, "c", ref _ic5450[3189]), "muzzle", ref _ic5450[3190]))), (GetC(GetC(D_5440, "snout", ref _ic5450[3191]), "stroke", ref _ic5450[3192]) is var _t5860 && Truthy(_t5860) ? _t5860 : ((V)("none"))), (GetC(GetC(D_5440, "snout", ref _ic5450[3193]), "sw", ref _ic5450[3194]) is var _t5861 && Truthy(_t5861) ? _t5861 : ((V)(0D)))), GetC(pg_5460, "head", ref _ic5450[3195])), ref _ic5450[3196]);
SetC(E_5461, "snoutN", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[138], _ln[138], Call(CF_5459, V.Undef, ((GetC(GetC(D_5440, "snout", ref _ic5450[3197]), "nose", ref _ic5450[3198]) is var _t5862 && !Truthy(_t5862) ? _t5862 : GetC(GetC(GetC(D_5440, "snout", ref _ic5450[3199]), "nose", ref _ic5450[3200]), "fill", ref _ic5450[3201])) is var _t5863 && Truthy(_t5863) ? _t5863 : ((V)("#3a2340"))))), GetC(pg_5460, "head", ref _ic5450[3202])), ref _ic5450[3203]);
SetC(E_5461, "snoutH", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[139], _ln[139], ((V)("#ffffff"))), GetC(pg_5460, "head", ref _ic5450[3204])), ref _ic5450[3205]);
}
SetC(E_5461, "armT", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5455[718], Fn((V _arrowThis5871, int _argc5864, V i_5870, V _a5867, V _a5868, V _a5869, V[] _rest5865) => {
IC[] _ic5872 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[140], _ln[140], ((V)("none")), GetC(GetC(D_5440, "c", ref _ic5872[3206]), "arm", ref _ic5872[3207]), ((V)("round")), ((V)(0D))), GetK(pg_5460, ((V)((Truthy(i_5870) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5450[3208]);
SetC(E_5461, "arms", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5455[719], Fn((V _arrowThis5880, int _argc5873, V i_5879, V _a5876, V _a5877, V _a5878, V[] _rest5874) => {
IC[] _ic5881 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[141], _ln[141], Call(CF_5459, V.Undef, GetC(GetC(D_5440, "c", ref _ic5881[3209]), "armFill", ref _ic5881[3210]))), GetK(pg_5460, ((V)((Truthy(i_5879) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5450[3211]);
if (Truthy((GetC(D_5440, "wing", ref _ic5450[3212]) is var _t5882 && !Truthy(_t5882) ? _t5882 : GetC(GetC(D_5440, "wing", ref _ic5450[3213]), "f", ref _ic5450[3214])))) {
SetC(E_5461, "wingF", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5455[720], Fn((V _arrowThis5890, int _argc5883, V i_5889, V _a5886, V _a5887, V _a5888, V[] _rest5884) => {
IC[] _ic5891 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[142], _ln[142], ((V)("none")), (GetC(GetC(D_5440, "wing", ref _ic5891[3215]), "fc", ref _ic5891[3216]) is var _t5892 && Truthy(_t5892) ? _t5892 : ((V)("#e8b43a"))), (GetC(GetC(D_5440, "wing", ref _ic5891[3217]), "sw", ref _ic5891[3218]) is var _t5893 && Truthy(_t5893) ? _t5893 : ((V)(0.5))), ((V)("round"))), GetK(pg_5460, ((V)((Truthy(i_5889) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5450[3219]);
}
SetC(E_5461, "crown", InvokeC((GetC(D_5440, "crown", ref _ic5450[3224]) is var _t5905 && Truthy(_t5905) ? _t5905 : Arr()), "map", ref _mc5455[721], Fn((V _arrowThis5901, int _argc5894, V h_5900, V _a5897, V _a5898, V _a5899, V[] _rest5895) => {
IC[] _ic5902 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[143], _ln[143], Call(CF_5459, V.Undef, GetC(h_5900, "fill", ref _ic5902[3220])), (GetC(h_5900, "stroke", ref _ic5902[3221]) is var _t5903 && Truthy(_t5903) ? _t5903 : ((V)("none"))), (GetC(h_5900, "sw", ref _ic5902[3222]) is var _t5904 && Truthy(_t5904) ? _t5904 : ((V)(0D)))), GetC(pg_5460, "head", ref _ic5902[3223]));
}, 1, "", true)), ref _ic5450[3225]);
SetC(E_5461, "pup", InvokeC((GetC(D_5440, "pup", ref _ic5450[3233]) is var _t5918 && Truthy(_t5918) ? _t5918 : Arr()), "map", ref _mc5455[722], Fn((V _arrowThis5913, int _argc5906, V h_5912, V _a5909, V _a5910, V _a5911, V[] _rest5907) => {
IC[] _ic5914 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), (Truthy((GetC(h_5912, "stroke", ref _ic5914[3230]) is var _t5917 && !Truthy(_t5917) ? _t5917 : (!(Truthy(GetC(h_5912, "fill", ref _ic5914[3231]))) ? V.True : V.False))) ? Lit(ref _sh[144], _ln[144], ((V)("none")), GetC(h_5912, "stroke", ref _ic5914[3226]), (GetC(h_5912, "sw", ref _ic5914[3227]) is var _t5915 && Truthy(_t5915) ? _t5915 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[145], _ln[145], Call(CF_5459, V.Undef, GetC(h_5912, "fill", ref _ic5914[3228])), (GetC(h_5912, "op", ref _ic5914[3229]) is var _t5916 && Truthy(_t5916) ? _t5916 : ((V)(1D))))), GetC(pg_5460, "pup", ref _ic5914[3232]));
}, 1, "", true)), ref _ic5450[3234]);
if (!(Truthy(GetC(D_5440, "tail", ref _ic5450[3235])))) {
SetC(GetC(GetC(pg_5460, "tail", ref _ic5450[3236]), "style", ref _ic5450[3237]), "display", ((V)("none")), ref _ic5450[3238]);
}
if (SEq(GetC(D_5440, "muzzle", ref _ic5450[3239]), V.Null)) {
SetC(GetC(GetC(E_5461, "muzzle", ref _ic5450[3240]), "style", ref _ic5450[3241]), "display", ((V)("none")), ref _ic5450[3242]);
}
if (SEq(GetC(D_5440, "nose", ref _ic5450[3243]), V.Null)) {
SetC(GetC(GetC(E_5461, "nose", ref _ic5450[3244]), "style", ref _ic5450[3245]), "display", ((V)("none")), ref _ic5450[3246]);
}
SetC(E_5461, "clip", InvokeC(svg_5445, "querySelector", ref _mc5455[723], ((V)(JsStrBuf.Begin().S("#fc").V(u_5441).S(" path").End()))), ref _ic5450[3247]);
SetC(I_5443, "fxG", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, svg_5445), ref _ic5450[3248]);
{ V _t5919 = (GetC(D_5440, "tail", ref _ic5450[3249]) is var _t5920 && Truthy(_t5920) ? _t5920 : Arr(Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D)))));
{ V _t5921 = ListOf(_t5919);
{ V _t5922 = GetIdx(_t5921, 0D);
t0_5464 = _t5922; }
{ V _t5923 = GetIdx(_t5921, 1D);
t1_5465 = _t5923; }
{ V _t5924 = GetIdx(_t5921, 2D);
t2_5466 = _t5924; }
{ V _t5925 = GetIdx(_t5921, 3D);
t3_5467 = _t5925; }
} }
cub_5468 = Fn((V _arrowThis5937, int _argc5926, V a_5932, V b_5933, V c_5934, V d_5935, V[] _rest5927) => {
double m_5938 = 0;
V t_5936 = default;
t_5936 = (_argc5926 > 4 ? _rest5927[0] : V.Undef);
m_5938 = (1D - ToNum(t_5936));
return ((V)(((((((m_5938 * m_5938) * m_5938) * ToNum(a_5932)) + ((((3D * m_5938) * m_5938) * ToNum(t_5936)) * ToNum(b_5933))) + ((((3D * m_5938) * ToNum(t_5936)) * ToNum(t_5936)) * ToNum(c_5934))) + (((ToNum(t_5936) * ToNum(t_5936)) * ToNum(t_5936)) * ToNum(d_5935)))));
return default;
}, 5, "", true);
SetC(I_5443, "furH", (Truthy(GetC(D_5440, "headD", ref _ic5450[3252])) ? Call(furRing_30, V.Undef, GetC(D_5440, "headD", ref _ic5450[3250]), GetC(D_5440, "head", ref _ic5450[3251])) : V.Null), ref _ic5450[3253]);
SetC(I_5443, "furB", (Truthy((GetC(D_5440, "bodyD", ref _ic5450[3256]) is var _t5939 && !Truthy(_t5939) ? _t5939 : (!(Truthy(GetC(D_5440, "body3", ref _ic5450[3257]))) ? V.True : V.False))) ? Call(furRing_30, V.Undef, GetC(D_5440, "bodyD", ref _ic5450[3254]), GetC(D_5440, "body", ref _ic5450[3255])) : V.Null), ref _ic5450[3258]);
SetC(I_5443, "RG", Lit(ref _sh[155], _ln[155], (Truthy(GetC(D_5440, "bodyD", ref _ic5450[3264])) ? Call(parsePath_26, V.Undef, GetC(D_5440, "bodyD", ref _ic5450[3259])) : Call(ellS_27, V.Undef, GetI(GetC(D_5440, "body", ref _ic5450[3260]), 0), GetI(GetC(D_5440, "body", ref _ic5450[3261]), 1), GetI(GetC(D_5440, "body", ref _ic5450[3262]), 2), GetI(GetC(D_5440, "body", ref _ic5450[3263]), 3), ((V)(0D)), ((V)(16D)))), (Truthy(GetC(D_5440, "headD", ref _ic5450[3271])) ? Call(parsePath_26, V.Undef, GetC(D_5440, "headD", ref _ic5450[3265])) : Call(ellS_27, V.Undef, GetI(GetC(D_5440, "head", ref _ic5450[3266]), 0), GetI(GetC(D_5440, "head", ref _ic5450[3267]), 1), GetI(GetC(D_5440, "head", ref _ic5450[3268]), 2), (GetI(GetC(D_5440, "head", ref _ic5450[3269]), 3) is var _t5940 && Truthy(_t5940) ? _t5940 : GetI(GetC(D_5440, "head", ref _ic5450[3270]), 2)), ((V)(0D)), ((V)(16D)))), (SEq(GetC(D_5440, "muzzle", ref _ic5450[3273]), V.Null) ? Arr() : CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread(InvokeC((GetC(D_5440, "muzzle", ref _ic5450[3272]) is var _t5941 && Truthy(_t5941) ? _t5941 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D)))), "slice", ref _mc5455[724], ((V)(0D)), ((V)(4D)))).Add(((V)(0D))).Add(((V)(12D))).V)), (Truthy(GetC(D_5440, "mane", ref _ic5450[3276])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5440, "mane", ref _ic5450[3274]), "d", ref _ic5450[3275])) : V.Null), (Truthy((GetC(D_5440, "mane", ref _ic5450[3283]) is var _t6039 && !Truthy(_t6039) ? _t6039 : GetC(GetC(D_5440, "mane", ref _ic5450[3284]), "spiky", ref _ic5450[3285]))) ? Call(Fn((V _arrowThis5948, int _argc5942, V _a5944, V _a5945, V _a5946, V _a5947, V[] _rest5943) => {
MC[] _mc5969 = _mc;
IC[] _ic5959 = _ic;
V C_5949 = default;
V P_5950 = default;
double avg_5951 = 0;
V tips_5952 = default;
V vals_5953 = default;
double rt_5954 = 0;
double rb_5955 = 0;
V n_5956 = default;
V th_5957 = default;
V list_5958 = default;
C_5949 = (GetC(GetC(D_5440, "mane", ref _ic5959[3277]), "c", ref _ic5959[3278]) is var _t5960 && Truthy(_t5960) ? _t5960 : Arr(GetI(GetC(D_5440, "head", ref _ic5959[3279]), 0), GetI(GetC(D_5440, "head", ref _ic5959[3280]), 1)));
P_5950 = InvokeC(Call(flat_34, V.Undef, Call(parsePath_26, V.Undef, GetC(GetC(D_5440, "mane", ref _ic5959[3281]), "d", ref _ic5959[3282])), ((V)(1D))), "map", ref _mc5969[725], FnTup((V _arrowThis5968, int _argc5961, V p_5967, V _a5964, V _a5965, V _a5966, V[] _rest5962) => {
return new Tup(((V)(FdLibm.Atan2((ToNum(GetI(p_5967, 1)) - ToNum(GetI(C_5949, 1))), (ToNum(GetI(p_5967, 0)) - ToNum(GetI(C_5949, 0)))))), ((V)(Hypot((ToNum(GetI(p_5967, 0)) - ToNum(GetI(C_5949, 0))), (ToNum(GetI(p_5967, 1)) - ToNum(GetI(C_5949, 1)))))));
}, 1, "", true));
avg_5951 = (ToNum(InvokeC(P_5950, "reduce", ref _mc5969[726], Fn((V _arrowThis5978, int _argc5970, V a_5976, V q_5977, V _a5974, V _a5975, V[] _rest5971) => {
return Add(a_5976, GetI(q_5977, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_5950)));
tips_5952 = InvokeC(P_5950, "filter", ref _mc5969[727], Fn((V _arrowThis5986, int _argc5979, V q_5985, V _a5982, V _a5983, V _a5984, V[] _rest5980) => {
return (GtN(GetI(q_5985, 1), avg_5951) ? V.True : V.False);
}, 1, "", true));
vals_5953 = InvokeC(P_5950, "filter", ref _mc5969[728], Fn((V _arrowThis5994, int _argc5987, V q_5993, V _a5990, V _a5991, V _a5992, V[] _rest5988) => {
return (LeN(GetI(q_5993, 1), avg_5951) ? V.True : V.False);
}, 1, "", true));
rt_5954 = (ToNum(InvokeC(tips_5952, "reduce", ref _mc5969[729], Fn((V _arrowThis6003, int _argc5995, V a_6001, V q_6002, V _a5999, V _a6000, V[] _rest5996) => {
return Add(a_6001, GetI(q_6002, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(tips_5952)));
rb_5955 = (ToNum(InvokeC(vals_5953, "reduce", ref _mc5969[730], Fn((V _arrowThis6012, int _argc6004, V a_6010, V q_6011, V _a6008, V _a6009, V[] _rest6005) => {
return Add(a_6010, GetI(q_6011, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(vals_5953)));
n_5956 = GetLen(tips_5952);
th_5957 = InvokeC(tips_5952, "map", ref _mc5969[731], Fn((V _arrowThis6020, int _argc6013, V q_6019, V _a6016, V _a6017, V _a6018, V[] _rest6014) => {
return GetI(q_6019, 0);
}, 1, "", true));
list_5958 = Arr();
InvokeC(Arr(Arr(((V)(90D)), ((V)(1D)), ((V)(0D))), Arr(((V)(58D)), ((V)(0.8)), ((V)(0.5))), Arr(((V)(28D)), ((V)(0.45)), ((V)(0D)))), "forEach", ref _mc5969[733], Fn((V _arrowThis6034, int _argc6021, V _a6023, V _a6024, V _a6025, V _a6026, V[] _rest6022) => {
MC[] _mc6038 = _mc;
double m_6035 = 0;
V tq_6029 = default;
V f_6031 = default;
V off_6033 = default;
{ V _t6027 = ListOf(_a6023);
{ V _t6028 = GetIdx(_t6027, 0D);
tq_6029 = _t6028; }
{ V _t6030 = GetIdx(_t6027, 1D);
f_6031 = _t6030; }
{ V _t6032 = GetIdx(_t6027, 2D);
off_6033 = _t6032; }
}
m_6035 = Max(3D, Round((ToNum(n_5956) * ToNum(f_6031))));
{
double k_6036 = 0;
k_6036 = 0D;
while (true) {
if (!((k_6036 < m_6035))) break;
PushC(list_5958, ref _mc6038[732], Lit(ref _sh[146], _ln[146], ((V)((ToNum(tq_6029) * D2R_11))), Add(((V)(((ToNum(Add(((V)(k_6036)), off_6033)) / m_6035) * TAU_12))), (SEqN(f_6031, 1D) ? GetI(th_5957, 0) : ((V)(0D))))));
k_6036++;
}
}
return default;
}, 1, "", true));
PushC(list_5958, ref _mc5969[734], Lit(ref _sh[147], _ln[147], ((V)(0D)), ((V)(0D))));
return Lit(ref _sh[148], _ln[148], C_5949, ((V)(rt_5954)), ((V)(rb_5955)), ((V)(((rb_5955 * FdLibm.Sin((System.Math.PI / ToNum(n_5956)))) * 1.05))), list_5958);
return default;
}, 0, "", true), V.Undef) : V.Null), InvokeC((GetC(D_5440, "headExtra", ref _ic5450[3287]) is var _t6049 && Truthy(_t6049) ? _t6049 : Arr()), "map", ref _mc5455[735], Fn((V _arrowThis6047, int _argc6040, V h_6046, V _a6043, V _a6044, V _a6045, V[] _rest6041) => {
IC[] _ic6048 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_6046, "d", ref _ic6048[3286]));
}, 1, "", true)), InvokeC((GetC(D_5440, "crown", ref _ic5450[3289]) is var _t6059 && Truthy(_t6059) ? _t6059 : Arr()), "map", ref _mc5455[736], Fn((V _arrowThis6057, int _argc6050, V h_6056, V _a6053, V _a6054, V _a6055, V[] _rest6051) => {
IC[] _ic6058 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_6056, "d", ref _ic6058[3288]));
}, 1, "", true)), InvokeC((GetC(D_5440, "pup", ref _ic5450[3291]) is var _t6069 && Truthy(_t6069) ? _t6069 : Arr()), "map", ref _mc5455[737], Fn((V _arrowThis6067, int _argc6060, V h_6066, V _a6063, V _a6064, V _a6065, V[] _rest6061) => {
IC[] _ic6068 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_6066, "d", ref _ic6068[3290]));
}, 1, "", true)), (SEq(GetC(D_5440, "nose", ref _ic5450[3293]), V.Null) ? Arr() : CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread((GetC(D_5440, "nose", ref _ic5450[3292]) is var _t6070 && Truthy(_t6070) ? _t6070 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))))).Add(((V)(0D))).Add(((V)(8D))).V)), (Truthy(GetC(D_5440, "noseHL", ref _ic5450[3295])) ? CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread(GetC(D_5440, "noseHL", ref _ic5450[3294])).Add(((V)(0D))).Add(((V)(6D))).V) : V.Null), (Truthy(GetC(D_5440, "bellyD", ref _ic5450[3303])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5440, "bellyD", ref _ic5450[3296]), "d", ref _ic5450[3297])) : (Truthy(GetC(D_5440, "belly", ref _ic5450[3302])) ? Call(ellS_27, V.Undef, GetI(GetC(D_5440, "belly", ref _ic5450[3298]), 0), GetI(GetC(D_5440, "belly", ref _ic5450[3299]), 1), GetI(GetC(D_5440, "belly", ref _ic5450[3300]), 2), GetI(GetC(D_5440, "belly", ref _ic5450[3301]), 3), ((V)(0D)), ((V)(12D))) : V.Null)), (Truthy(GetC(D_5440, "collar", ref _ic5450[3306])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5440, "collar", ref _ic5450[3304]), "d", ref _ic5450[3305])) : V.Null), InvokeC((GetC(D_5440, "faceExtra", ref _ic5450[3308]) is var _t6080 && Truthy(_t6080) ? _t6080 : Arr()), "map", ref _mc5455[738], Fn((V _arrowThis6078, int _argc6071, V fe_6077, V _a6074, V _a6075, V _a6076, V[] _rest6072) => {
IC[] _ic6079 = _ic;
return Call(parsePath_26, V.Undef, GetC(fe_6077, "d", ref _ic6079[3307]));
}, 1, "", true)), InvokeC((GetC(D_5440, "faceExtra", ref _ic5450[3316]) is var _t6115 && Truthy(_t6115) ? _t6115 : Arr()), "map", ref _mc5455[741], Fn((V _arrowThis6088, int _argc6081, V fe_6087, V _a6084, V _a6085, V _a6086, V[] _rest6082) => {
MC[] _mc6105 = _mc;
IC[] _ic6104 = _ic;
V P_6089 = default;
V hx_6090 = default;
V hy_6091 = default;
V rx_6092 = default;
V ry_6093 = default;
P_6089 = InvokeC(Call(parsePath_26, V.Undef, GetC(fe_6087, "d", ref _ic6104[3310])), "flatMap", ref _mc6105[739], Fn((V _arrowThis6101, int _argc6094, V g_6100, V _a6097, V _a6098, V _a6099, V[] _rest6095) => {
IC[] _ic6102 = _ic;
return (GetC(g_6100, "p", ref _ic6102[3309]) is var _t6103 && Truthy(_t6103) ? _t6103 : Arr());
}, 1, "", true));
hx_6090 = GetI(GetC(D_5440, "head", ref _ic6104[3311]), 0);
hy_6091 = GetI(GetC(D_5440, "head", ref _ic6104[3312]), 1);
rx_6092 = GetI(GetC(D_5440, "head", ref _ic6104[3313]), 2);
ry_6093 = (GetI(GetC(D_5440, "head", ref _ic6104[3314]), 3) is var _t6106 && Truthy(_t6106) ? _t6106 : GetI(GetC(D_5440, "head", ref _ic6104[3315]), 2));
return InvokeC(P_6089, "some", ref _mc6105[740], Fn((V _arrowThis6114, int _argc6107, V p_6113, V _a6110, V _a6111, V _a6112, V[] _rest6108) => {
return (((Pow(((ToNum(GetI(p_6113, 0)) - ToNum(hx_6090)) / ToNum(rx_6092)), 2D) + Pow(((ToNum(GetI(p_6113, 1)) - ToNum(hy_6091)) / ToNum(ry_6093)), 2D)) > 0.8) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true)), InvokeC((GetC(D_5440, "faceExtra", ref _ic5450[3319]) is var _t6155 && Truthy(_t6155) ? _t6155 : Arr()), "map", ref _mc5455[745], FnTup((V _arrowThis6123, int _argc6116, V fe_6122, V _a6119, V _a6120, V _a6121, V[] _rest6117) => {
MC[] _mc6136 = _mc;
IC[] _ic6135 = _ic;
V P_6124 = default;
P_6124 = InvokeC(Call(parsePath_26, V.Undef, GetC(fe_6122, "d", ref _ic6135[3318])), "flatMap", ref _mc6136[742], Fn((V _arrowThis6132, int _argc6125, V g_6131, V _a6128, V _a6129, V _a6130, V[] _rest6126) => {
IC[] _ic6133 = _ic;
return (GetC(g_6131, "p", ref _ic6133[3317]) is var _t6134 && Truthy(_t6134) ? _t6134 : Arr());
}, 1, "", true));
return new Tup(((V)((ToNum(InvokeC(P_6124, "reduce", ref _mc6136[743], Fn((V _arrowThis6145, int _argc6137, V a_6143, V p_6144, V _a6141, V _a6142, V[] _rest6138) => {
return Add(a_6143, GetI(p_6144, 0));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_6124))))), ((V)((ToNum(InvokeC(P_6124, "reduce", ref _mc6136[744], Fn((V _arrowThis6154, int _argc6146, V a_6152, V p_6153, V _a6150, V _a6151, V[] _rest6147) => {
return Add(a_6152, GetI(p_6153, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_6124))))));
return default;
}, 1, "", true)), InvokeC(GetC(D_5440, "feet", ref _ic5450[3320]), "map", ref _mc5455[746], Fn((V _arrowThis6167, int _argc6156, V _a6158, V _a6159, V _a6160, V _a6161, V[] _rest6157) => {
V x_6164 = default;
V y_6166 = default;
{ V _t6162 = ListOf(_a6158);
{ V _t6163 = GetIdx(_t6162, 0D);
x_6164 = _t6163; }
{ V _t6165 = GetIdx(_t6162, 1D);
y_6166 = _t6165; }
}
return Lit(ref _sh[149], _ln[149], x_6164, y_6166);
}, 1, "", true)), (Truthy(GetC(D_5440, "web", ref _ic5450[3323])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5440, "web", ref _ic5450[3321]), "d", ref _ic5450[3322])) : V.Null), (Truthy(GetC(D_5440, "wing", ref _ic5450[3326])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5440, "wing", ref _ic5450[3324]), "d", ref _ic5450[3325])) : V.Null), (Truthy((GetC(D_5440, "wing", ref _ic5450[3329]) is var _t6168 && !Truthy(_t6168) ? _t6168 : GetC(GetC(D_5440, "wing", ref _ic5450[3330]), "f", ref _ic5450[3331]))) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5440, "wing", ref _ic5450[3327]), "f", ref _ic5450[3328])) : V.Null), (Truthy((GetC(D_5440, "web", ref _ic5450[3334]) is var _t6169 && !Truthy(_t6169) ? _t6169 : GetC(GetC(D_5440, "web", ref _ic5450[3335]), "toes", ref _ic5450[3336]))) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5440, "web", ref _ic5450[3332]), "toes", ref _ic5450[3333])) : V.Null), InvokeC(GetC(D_5440, "ears", ref _ic5450[3346]), "map", ref _mc5455[747], Fn((V _arrowThis6177, int _argc6170, V e_6176, V _a6173, V _a6174, V _a6175, V[] _rest6171) => {
IC[] _ic6182 = _ic;
double vx_6178 = 0;
double vy_6179 = 0;
double len_6180 = 0;
V q_6181 = default;
vx_6178 = (ToNum(GetI(GetC(e_6176, "tip", ref _ic6182[3337]), 0)) - ToNum(GetI(GetC(e_6176, "pivot", ref _ic6182[3338]), 0)));
vy_6179 = (ToNum(GetI(GetC(e_6176, "tip", ref _ic6182[3339]), 1)) - ToNum(GetI(GetC(e_6176, "pivot", ref _ic6182[3340]), 1)));
len_6180 = Hypot(vx_6178, vy_6179);
q_6181 = Object_assign(NewObj(0).V, e_6176, Lit(ref _sh[150], _ln[150], Call(parsePath_26, V.Undef, GetC(e_6176, "d", ref _ic6182[3341])), (Truthy(GetC(e_6176, "inner", ref _ic6182[3343])) ? Call(parsePath_26, V.Undef, GetC(e_6176, "inner", ref _ic6182[3342])) : V.Null), ((V)((vx_6178 / len_6180))), ((V)((vy_6179 / len_6180))), ((V)(len_6180))));
SetC(q_6181, "S", Call(earSec_39, V.Undef, q_6181, Call(flat_34, V.Undef, GetC(q_6181, "o", ref _ic6182[3344]), ((V)(14D)))), ref _ic6182[3345]);
return q_6181;
return default;
}, 1, "", true)), InvokeC(GetC(D_5440, "arms", ref _ic5450[3352]), "map", ref _mc5455[748], Fn((V _arrowThis6190, int _argc6183, V a_6189, V _a6186, V _a6187, V _a6188, V[] _rest6184) => {
IC[] _ic6191 = _ic;
return Object_assign(NewObj(0).V, a_6189, Lit(ref _sh[151], _ln[151], Call(ellS_27, V.Undef, GetI(GetC(a_6189, "e", ref _ic6191[3347]), 0), GetI(GetC(a_6189, "e", ref _ic6191[3348]), 1), GetI(GetC(a_6189, "e", ref _ic6191[3349]), 2), GetI(GetC(a_6189, "e", ref _ic6191[3350]), 3), GetI(GetC(a_6189, "e", ref _ic6191[3351]), 4), ((V)(8D)))));
}, 1, "", true)), (Truthy((GetC(D_5440, "tail3", ref _ic5450[3356]) is var _t6264 && !Truthy(_t6264) ? _t6264 : (GtN(GetLen(GetC(D_5440, "tail3", ref _ic5450[3357])), 4D) ? V.True : V.False))) ? Call(Fn((V _arrowThis6198, int _argc6192, V _a6194, V _a6195, V _a6196, V _a6197, V[] _rest6193) => {
IC[] _ic6203 = _ic;
V Q_6199 = default;
double m_6200 = 0;
double n_6201 = 0;
V cr_6202 = default;
Q_6199 = GetC(D_5440, "tail3", ref _ic6203[3353]);
m_6200 = (ToNum(GetLen(Q_6199)) - 1D);
n_6201 = (m_6200 * 4D);
cr_6202 = Fn((V _arrowThis6215, int _argc6204, V p0_6210, V p1_6211, V p2_6212, V p3_6213, V[] _rest6205) => {
V t_6214 = default;
t_6214 = (_argc6204 > 4 ? _rest6205[0] : V.Undef);
return ((V)((0.5 * ((((2D * ToNum(p1_6211)) + ((ToNum(p2_6212) - ToNum(p0_6210)) * ToNum(t_6214))) + ((((((2D * ToNum(p0_6210)) - (5D * ToNum(p1_6211))) + (4D * ToNum(p2_6212))) - ToNum(p3_6213)) * ToNum(t_6214)) * ToNum(t_6214))) + (((ToNum(Add(((V)((((3D * ToNum(p1_6211)) - ToNum(p0_6210)) - (3D * ToNum(p2_6212))))), p3_6213)) * ToNum(t_6214)) * ToNum(t_6214)) * ToNum(t_6214))))));
}, 5, "", true);
return Array_from(Lit(ref _sh[152], _ln[152], ((V)((n_6201 + 1D)))), Fn((V _arrowThis6224, int _argc6216, V __6222, V i_6223, V _a6220, V _a6221, V[] _rest6217) => {
double u_6225 = 0;
double j_6226 = 0;
double t_6227 = 0;
V A_6228 = default;
V B_6229 = default;
V C_6230 = default;
V E2_6231 = default;
u_6225 = Min((ToNum(i_6223) / 4D), (m_6200 - 0.000001));
j_6226 = System.Math.Floor(u_6225);
t_6227 = (u_6225 - j_6226);
A_6228 = GetIdx(Q_6199, Max(0D, (j_6226 - 1D)));
B_6229 = GetIdx(Q_6199, j_6226);
C_6230 = GetIdx(Q_6199, (j_6226 + 1D));
E2_6231 = GetIdx(Q_6199, Min(m_6200, (j_6226 + 2D)));
return Arr(Call(cr_6202, V.Undef, GetI(A_6228, 0), GetI(B_6229, 0), GetI(C_6230, 0), GetI(E2_6231, 0), ((V)(t_6227))), Call(cr_6202, V.Undef, GetI(A_6228, 1), GetI(B_6229, 1), GetI(C_6230, 1), GetI(E2_6231, 1), ((V)(t_6227))), ((V)((ToNum(i_6223) / n_6201))), Call(cr_6202, V.Undef, GetI(A_6228, 2), GetI(B_6229, 2), GetI(C_6230, 2), GetI(E2_6231, 2), ((V)(t_6227))));
return default;
}, 2, "", true));
return default;
}, 0, "", true), V.Undef) : (Truthy(GetC(D_5440, "tail3", ref _ic5450[3355])) ? Array_from(Lit(ref _sh[153], _ln[153], ((V)(16D))), Fn((V _arrowThis6240, int _argc6232, V __6238, V i_6239, V _a6236, V _a6237, V[] _rest6233) => {
IC[] _ic6247 = _ic;
double s_6241 = 0;
V a_6242 = default;
V b_6243 = default;
V c_6244 = default;
V d_6245 = default;
s_6241 = (ToNum(i_6239) / 15D);
{ V _t6246 = GetC(D_5440, "tail3", ref _ic6247[3354]);
{ V _t6248 = ListOf(_t6246);
{ V _t6249 = GetIdx(_t6248, 0D);
a_6242 = _t6249; }
{ V _t6250 = GetIdx(_t6248, 1D);
b_6243 = _t6250; }
{ V _t6251 = GetIdx(_t6248, 2D);
c_6244 = _t6251; }
{ V _t6252 = GetIdx(_t6248, 3D);
d_6245 = _t6252; }
} }
return Arr(Call(cub_5468, V.Undef, GetI(a_6242, 0), GetI(b_6243, 0), GetI(c_6244, 0), GetI(d_6245, 0), ((V)(s_6241))), Call(cub_5468, V.Undef, GetI(a_6242, 1), GetI(b_6243, 1), GetI(c_6244, 1), GetI(d_6245, 1), ((V)(s_6241))), ((V)(s_6241)), Call(cub_5468, V.Undef, GetI(a_6242, 2), GetI(b_6243, 2), GetI(c_6244, 2), GetI(d_6245, 2), ((V)(s_6241))));
return default;
}, 2, "", true)) : Array_from(Lit(ref _sh[154], _ln[154], ((V)(14D))), Fn((V _arrowThis6261, int _argc6253, V __6259, V i_6260, V _a6257, V _a6258, V[] _rest6254) => {
double s_6262 = 0;
double ins_6263 = 0;
s_6262 = (ToNum(i_6260) / 13D);
ins_6263 = ((1D - H417((s_6262 / 0.18))) * 3.2);
return Arr(((V)((ToNum(Call(cub_5468, V.Undef, GetI(t0_5464, 0), GetI(t1_5465, 0), GetI(t2_5466, 0), GetI(t3_5467, 0), ((V)(s_6262)))) - ins_6263))), Add(Call(cub_5468, V.Undef, GetI(t0_5464, 1), GetI(t1_5465, 1), GetI(t2_5466, 1), GetI(t3_5467, 1), ((V)(s_6262))), ((V)((ins_6263 * 0.25)))), ((V)(s_6262)), ((V)(((-9D) - (9D * Pow(s_6262, 0.9))))));
return default;
}, 2, "", true)))), Call(parsePath_26, V.Undef, GetC(D_5440, "stripes", ref _ic5450[3358])), Call(parsePath_26, V.Undef, GetC(D_5440, "back", ref _ic5450[3359])), InvokeC(GetC(D_5440, "whiskers", ref _ic5450[3360]), "map", ref _mc5455[749], parsePath_26), InvokeC((GetC(D_5440, "tufts", ref _ic5450[3362]) is var _t6274 && Truthy(_t6274) ? _t6274 : Arr()), "map", ref _mc5455[750], Fn((V _arrowThis6272, int _argc6265, V t_6271, V _a6268, V _a6269, V _a6270, V[] _rest6266) => {
IC[] _ic6273 = _ic;
return Call(parsePath_26, V.Undef, GetC(t_6271, "d", ref _ic6273[3361]));
}, 1, "", true)), InvokeC((GetC(D_5440, "crest", ref _ic5450[3364]) is var _t6284 && Truthy(_t6284) ? _t6284 : Arr()), "map", ref _mc5455[751], Fn((V _arrowThis6282, int _argc6275, V c_6281, V _a6278, V _a6279, V _a6280, V[] _rest6276) => {
IC[] _ic6283 = _ic;
return Call(parsePath_26, V.Undef, GetC(c_6281, "d", ref _ic6283[3363]));
}, 1, "", true))), ref _ic5450[3365]);
if (Truthy(((GetC(D_5440, "mane", ref _ic5450[3366]) is var _t6285 && !Truthy(_t6285) ? _t6285 : GetC(GetC(D_5440, "mane", ref _ic5450[3367]), "hog", ref _ic5450[3368])) is var _t6286 && !Truthy(_t6286) ? _t6286 : GetC(GetC(GetC(D_5440, "mane", ref _ic5450[3369]), "hog", ref _ic5450[3370]), "coat", ref _ic5450[3371])))) {
V K_6287 = default;
V CT_6288 = default;
V HF_6289 = default;
V sa_6290 = default;
V pool_6291 = default;
V mB_6292 = default;
V back_6293 = default;
V mBF_6294 = default;
V bodyF_6295 = default;
V mHF_6296 = default;
V headF_6297 = default;
K_6287 = SetC(GetC(I_5443, "RG", ref _ic5450[3372]), "coat", Call(coatBuild_74, V.Undef, D_5440), ref _ic5450[3373]);
CT_6288 = GetC(GetC(GetC(D_5440, "mane", ref _ic5450[3374]), "hog", ref _ic5450[3375]), "coat", ref _ic5450[3376]);
HF_6289 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5441).S(")").End()));
sa_6290 = Lit(ref _sh[156], _ln[156], HF_6289, ((GetC(CT_6288, "stroke", ref _ic5450[3377]) is var _t6298 && Truthy(_t6298) ? _t6298 : GetC(GetC(D_5440, "mane", ref _ic5450[3378]), "stroke", ref _ic5450[3379])) is var _t6299 && Truthy(_t6299) ? _t6299 : ((V)("none"))), (!GetC(CT_6288, "sw", ref _ic5450[3383]).IsNullish ? GetC(CT_6288, "sw", ref _ic5450[3380]) : (GetC(GetC(D_5440, "mane", ref _ic5450[3381]), "sw", ref _ic5450[3382]) is var _t6300 && Truthy(_t6300) ? _t6300 : ((V)(0D)))), ((V)("round")), ((V)("round")));
pool_6291 = Fn((V _arrowThis6309, int _argc6301, V par_6307, V n_6308, V _a6305, V _a6306, V[] _rest6302) => {
return Array_from(Lit(ref _sh[157], _ln[157], n_6308), Fn((V _arrowThis6316, int _argc6310, V _a6312, V _a6313, V _a6314, V _a6315, V[] _rest6311) => {
IC[] _ic6318 = _ic;
V g_6317 = default;
g_6317 = Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, par_6307);
Call(mk_40, V.Undef, ((V)("path")), sa_6290, g_6317);
Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[158], _ln[158], (GetC(CT_6288, "tip", ref _ic6318[3384]) is var _t6319 && Truthy(_t6319) ? _t6319 : ((V)("#f3e2c4"))), ((V)("none"))), g_6317);
return g_6317;
return default;
}, 0, "", true));
}, 2, "", true);
SetC(GetC(GetC(E_5461, "mane", ref _ic5450[3385]), "style", ref _ic5450[3386]), "display", ((V)("none")), ref _ic5450[3387]);
mB_6292 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[159], _ln[159], HF_6289), GetC(pg_5460, "mane", ref _ic5450[3388]));
back_6293 = Call(pool_6291, V.Undef, GetC(pg_5460, "mane", ref _ic5450[3389]), GetLen(GetC(K_6287, "sp", ref _ic5450[3390])));
mBF_6294 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[160], _ln[160], HF_6289), GetC(pg_5460, "coatB", ref _ic5450[3391]));
bodyF_6295 = Call(pool_6291, V.Undef, GetC(pg_5460, "coatB", ref _ic5450[3392]), GetC(K_6287, "nB", ref _ic5450[3393]));
mHF_6296 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[161], _ln[161], HF_6289), GetC(pg_5460, "maneF", ref _ic5450[3394]));
headF_6297 = Call(pool_6291, V.Undef, GetC(pg_5460, "maneF", ref _ic5450[3395]), GetC(K_6287, "nH", ref _ic5450[3396]));
SetC(E_5461, "coat", Lit(ref _sh[162], _ln[162], mB_6292, back_6293, mBF_6294, bodyF_6295, mHF_6296, headF_6297), ref _ic5450[3397]);
} else {
if (Truthy((GetC(D_5440, "mane", ref _ic5450[3398]) is var _t6320 && !Truthy(_t6320) ? _t6320 : GetC(GetC(D_5440, "mane", ref _ic5450[3399]), "hog", ref _ic5450[3400])))) {
V n_6321 = default;
V HF_6322 = default;
V sa_6323 = default;
V pool_6324 = default;
SetC(GetC(I_5443, "RG", ref _ic5450[3401]), "hog", Call(hogBuild_75, V.Undef, D_5440), ref _ic5450[3402]);
n_6321 = GetLen(GetC(GetC(GetC(I_5443, "RG", ref _ic5450[3403]), "hog", ref _ic5450[3404]), "sp", ref _ic5450[3405]));
HF_6322 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5441).S(")").End()));
sa_6323 = Lit(ref _sh[163], _ln[163], HF_6322, (GetC(GetC(D_5440, "mane", ref _ic5450[3406]), "stroke", ref _ic5450[3407]) is var _t6325 && Truthy(_t6325) ? _t6325 : ((V)("none"))), (GetC(GetC(D_5440, "mane", ref _ic5450[3408]), "sw", ref _ic5450[3409]) is var _t6326 && Truthy(_t6326) ? _t6326 : ((V)(0D))), ((V)("round")), ((V)("round")));
pool_6324 = Fn((V _arrowThis6334, int _argc6327, V par_6333, V _a6330, V _a6331, V _a6332, V[] _rest6328) => {
return Array_from(Lit(ref _sh[164], _ln[164], n_6321), Fn((V _arrowThis6341, int _argc6335, V _a6337, V _a6338, V _a6339, V _a6340, V[] _rest6336) => {
return Call(mk_40, V.Undef, ((V)("path")), sa_6323, par_6333);
}, 0, "", true));
}, 1, "", true);
SetC(GetC(GetC(E_5461, "mane", ref _ic5450[3410]), "style", ref _ic5450[3411]), "display", ((V)("none")), ref _ic5450[3412]);
SetC(E_5461, "hog", Lit(ref _sh[167], _ln[167], Call(pool_6324, V.Undef, GetC(pg_5460, "mane", ref _ic5450[3413])), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[165], _ln[165], HF_6322), GetC(pg_5460, "mane", ref _ic5450[3414])), Call(pool_6324, V.Undef, GetC(pg_5460, "mane", ref _ic5450[3415])), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[166], _ln[166], HF_6322), GetC(pg_5460, "maneF", ref _ic5450[3416])), Call(pool_6324, V.Undef, GetC(pg_5460, "maneF", ref _ic5450[3417]))), ref _ic5450[3418]);
}
}
}
HFB_5446 = Lit(ref _sh[168], _ln[168], ((V)("cheekL")), ((V)("cheekR")), ((V)("head")), ((V)("head")), ((V)("head")), ((V)("sideR")), ((V)("sideL")), ((V)("sideR")));
holdOf_5447 = Fn((V _arrowThis6350, int _argc6342, V x_6348, V y_6349, V _a6346, V _a6347, V[] _rest6343) => {
IC[] _ic6353 = _ic;
V rg_6351 = default;
JsStrBuf hn_6352 = null;
rg_6351 = Call(region_56, V.Undef, I_5443, x_6348, y_6349);
hn_6352 = JsStrBuf.Local(JsStrBuf.Begin().S("hold_").V(rg_6351).End());
if (Truthy(((GetC(I_5443, "key", ref _ic6353[3419]) is var _t6354 && !Truthy(_t6354) ? _t6354 : (!(Truthy(GetK(STATES_46, ((V)(JsStrBuf.Begin().S(hn_6352.Str).S("@").V(GetC(I_5443, "key", ref _ic6353[3420])).End()))))) ? V.True : V.False)) is var _t6355 && !Truthy(_t6355) ? _t6355 : GetK(HFB_5446, rg_6351)))) {
hn_6352.Set(JsStrBuf.Begin().S("hold_").V(GetK(HFB_5446, rg_6351)).End());
}
return (Truthy((GetC(I_5443, "key", ref _ic6353[3421]) is var _t6356 && !Truthy(_t6356) ? _t6356 : GetK(STATES_46, ((V)(JsStrBuf.Begin().S(hn_6352.Str).S("@").V(GetC(I_5443, "key", ref _ic6353[3422])).End()))))) ? ((V)(hn_6352.Str)) : V.Null);
return default;
}, 2, "", true);
loc_5448 = Fn((V _arrowThis6364, int _argc6357, V e_6363, V _a6360, V _a6361, V _a6362, V[] _rest6358) => {
MC[] _mc6366 = _mc;
IC[] _ic6367 = _ic;
V r_6365 = default;
r_6365 = InvokeC(wrap_5444, "getBoundingClientRect", ref _mc6366[752]);
return Lit(ref _sh[169], _ln[169], r_6365, ((V)((((ToNum(GetC(e_6363, "clientX", ref _ic6367[3423])) - ToNum(GetC(r_6365, "left", ref _ic6367[3424]))) / ToNum(GetC(r_6365, "width", ref _ic6367[3425]))) * 100D))), ((V)((((ToNum(GetC(e_6363, "clientY", ref _ic6367[3426])) - ToNum(GetC(r_6365, "top", ref _ic6367[3427]))) / ToNum(GetC(r_6365, "height", ref _ic6367[3428]))) * 100D))));
return default;
}, 1, "", true);
InvokeC(wrap_5444, "addEventListener", ref _mc5455[754], ((V)("pointermove")), Fn((V _arrowThis6375, int _argc6368, V e_6374, V _a6371, V _a6372, V _a6373, V[] _rest6369) => {
MC[] _mc6380 = _mc;
IC[] _ic6377 = _ic;
V p_6376 = default;
p_6376 = Call(loc_5448, V.Undef, e_6374);
SetC(I_5443, "ptr", Lit(ref _sh[170], _ln[170], ((V)(H419(((ToNum(GetC(p_6376, "x", ref _ic6377[3429])) - 50D) / 42D), (-1D), 1D))), ((V)(H419(((ToNum(GetC(p_6376, "y", ref _ic6377[3430])) - 46D) / 42D), (-1D), 1D)))), ref _ic6377[3431]);
if (Truthy(GetC(I_5443, "down", ref _ic6377[3432]))) {
double dx_6378 = 0;
dx_6378 = (ToNum(GetC(e_6374, "clientX", ref _ic6377[3433])) - ToNum(GetC(GetC(I_5443, "down", ref _ic6377[3434]), "cx", ref _ic6377[3435])));
if (Truthy(GetC(I_5443, "follow", ref _ic6377[3436]))) {
SetC(GetC(I_5443, "down", ref _ic6377[3438]), "lx", GetC(p_6376, "x", ref _ic6377[3437]), ref _ic6377[3439]);
SetC(GetC(I_5443, "down", ref _ic6377[3441]), "ly", GetC(p_6376, "y", ref _ic6377[3440]), ref _ic6377[3442]);
if (Truthy(GetC(I_5443, "holdOn", ref _ic6377[3443]))) {
V hn_6379 = default;
SetC(I_5443, "prsAt", Arr(GetC(p_6376, "x", ref _ic6377[3444]), GetC(p_6376, "y", ref _ic6377[3445])), ref _ic6377[3446]);
hn_6379 = Call(holdOf_5447, V.Undef, GetC(p_6376, "x", ref _ic6377[3447]), GetC(p_6376, "y", ref _ic6377[3448]));
SetC(I_5443, "fPend", (Truthy((hn_6379 is var _t6382 && !Truthy(_t6382) ? _t6382 : (!SEq(hn_6379, GetC(GetC(I_5443, "cur", ref _ic6377[3454]), "name", ref _ic6377[3455])) ? V.True : V.False))) ? (Truthy((GetC(I_5443, "fPend", ref _ic6377[3451]) is var _t6381 && !Truthy(_t6381) ? _t6381 : (SEq(GetC(GetC(I_5443, "fPend", ref _ic6377[3452]), "n", ref _ic6377[3453]), hn_6379) ? V.True : V.False))) ? GetC(I_5443, "fPend", ref _ic6377[3449]) : Lit(ref _sh[171], _ln[171], hn_6379, InvokeC(GV("performance", ref _ic6377[3450]), "now", ref _mc6380[753]))) : V.Null), ref _ic6377[3456]);
}
return default;
}
if (((!(Truthy(GetC(I_5443, "drag", ref _ic6377[3457]))) && !(Truthy(GetC(I_5443, "press", ref _ic6377[3458])))) && (System.Math.Abs(dx_6378) > 10D))) {
SetC(I_5443, "drag", (true ? V.True : V.False), ref _ic6377[3459]);
Call(GV("clearTimeout", ref _ic6377[3462]), V.Undef, GetC(I_5443, "ht", ref _ic6377[3461]));
SetC(I_5443, "spinTw", V.Null, ref _ic6377[3463]);
SetC(I_5443, "spin0", GetC(I_5443, "spinOff", ref _ic6377[3464]), ref _ic6377[3465]);
}
if (Truthy(GetC(I_5443, "drag", ref _ic6377[3466]))) {
SetC(I_5443, "spinOff", Add(GetC(I_5443, "spin0", ref _ic6377[3467]), ((V)(((dx_6378 / ToNum(GetC(GetC(p_6376, "r", ref _ic6377[3468]), "width", ref _ic6377[3469]))) * 360D)))), ref _ic6377[3470]);
}
}
return default;
}, 1, "", true));
InvokeC(wrap_5444, "addEventListener", ref _mc5455[755], ((V)("pointerleave")), Fn((V _arrowThis6389, int _argc6383, V _a6385, V _a6386, V _a6387, V _a6388, V[] _rest6384) => {
IC[] _ic6390 = _ic;
SetC(I_5443, "ptr", V.Null, ref _ic6390[3471]);
return default;
}, 0, "", true));
InvokeC(wrap_5444, "addEventListener", ref _mc5455[760], ((V)("pointerdown")), Fn((V _arrowThis6398, int _argc6391, V e_6397, V _a6394, V _a6395, V _a6396, V[] _rest6392) => {
MC[] _mc6402 = _mc;
IC[] _ic6401 = _ic;
V p_6399 = default;
V n_6400 = default;
try {
InvokeC(wrap_5444, "setPointerCapture", ref _mc6402[756], GetC(e_6397, "pointerId", ref _ic6401[3472]));
} catch (System.Exception _ex6403) {
V x_6404 = default;
x_6404 = Caught(_ex6403);

}
p_6399 = Call(loc_5448, V.Undef, e_6397);
n_6400 = InvokeC(GV("performance", ref _ic6401[3473]), "now", ref _mc6402[757]);
if (!SEqS(GetC(GetC(I_5443, "cur", ref _ic6401[3474]), "name", ref _ic6401[3475]), "idle")) {
Call(setState_53, V.Undef, I_5443, ((V)("idle")), n_6400);
}
SetC(I_5443, "down", Lit(ref _sh[172], _ln[172], GetC(e_6397, "clientX", ref _ic6401[3476]), GetC(p_6399, "x", ref _ic6401[3477]), GetC(p_6399, "y", ref _ic6401[3478])), ref _ic6401[3479]);
SetC(I_5443, "drag", (false ? V.True : V.False), ref _ic6401[3480]);
SetC(I_5443, "holdBroke", (false ? V.True : V.False), ref _ic6401[3481]);
Call(GV("clearTimeout", ref _ic6401[3484]), V.Undef, GetC(I_5443, "ht", ref _ic6401[3483]));
SetC(I_5443, "ht", Call(GV("setTimeout", ref _ic6401[3535]), V.Undef, Fn((V _arrowThis6429, int _argc6423, V _a6425, V _a6426, V _a6427, V _a6428, V[] _rest6424) => {
MC[] _mc6432 = _mc;
IC[] _ic6430 = _ic;
if (Truthy((GetC(I_5443, "down", ref _ic6430[3510]) is var _t6431 && !Truthy(_t6431) ? _t6431 : (!(Truthy(GetC(I_5443, "drag", ref _ic6430[3511]))) ? V.True : V.False)))) {
V fx_6414 = default;
V fy_6415 = default;
V rg_6416 = default;
V HF_6417 = default;
JsStrBuf hn_6418 = null;
SetC(I_5443, "press", (true ? V.True : V.False), ref _ic6430[3512]);
SetC(I_5443, "pressT", InvokeC(GV("performance", ref _ic6430[3513]), "now", ref _mc6432[759]), ref _ic6430[3514]);
fx_6414 = (!GetC(GetC(I_5443, "down", ref _ic6430[3519]), "lx", ref _ic6430[3520]).IsNullish ? GetC(GetC(I_5443, "down", ref _ic6430[3515]), "lx", ref _ic6430[3516]) : GetC(GetC(I_5443, "down", ref _ic6430[3517]), "x", ref _ic6430[3518]));
fy_6415 = (!GetC(GetC(I_5443, "down", ref _ic6430[3525]), "ly", ref _ic6430[3526]).IsNullish ? GetC(GetC(I_5443, "down", ref _ic6430[3521]), "ly", ref _ic6430[3522]) : GetC(GetC(I_5443, "down", ref _ic6430[3523]), "y", ref _ic6430[3524]));
rg_6416 = Call(region_56, V.Undef, I_5443, fx_6414, fy_6415);
HF_6417 = Lit(ref _sh[174], _ln[174], ((V)("cheekL")), ((V)("cheekR")), ((V)("head")), ((V)("head")), ((V)("head")), ((V)("sideR")), ((V)("sideL")), ((V)("sideR")));
hn_6418 = JsStrBuf.Local(JsStrBuf.Begin().S("hold_").V(rg_6416).End());
if (Truthy(((GetC(I_5443, "key", ref _ic6430[3527]) is var _t6433 && !Truthy(_t6433) ? _t6433 : (!(Truthy(GetK(STATES_46, ((V)(JsStrBuf.Begin().S(hn_6418.Str).S("@").V(GetC(I_5443, "key", ref _ic6430[3528])).End()))))) ? V.True : V.False)) is var _t6434 && !Truthy(_t6434) ? _t6434 : GetK(HF_6417, rg_6416)))) {
hn_6418.Set(JsStrBuf.Begin().S("hold_").V(GetK(HF_6417, rg_6416)).End());
}
if (Truthy((GetC(I_5443, "key", ref _ic6430[3529]) is var _t6435 && !Truthy(_t6435) ? _t6435 : GetK(STATES_46, ((V)(JsStrBuf.Begin().S(hn_6418.Str).S("@").V(GetC(I_5443, "key", ref _ic6430[3530])).End())))))) {
Call(setState_53, V.Undef, I_5443, ((V)(hn_6418.Str)), GetC(I_5443, "pressT", ref _ic6430[3531]));
SetC(I_5443, "holdOn", (true ? V.True : V.False), ref _ic6430[3532]);
SetC(I_5443, "fPend", V.Null, ref _ic6430[3533]);
SetC(I_5443, "prsAt", Arr(fx_6414, fy_6415), ref _ic6430[3534]);
}
}
return default;
}, 0, "", true), ((V)(170D))), ref _ic6401[3536]);
return default;
}, 1, "", true));
up_5449 = Fn((V _arrowThis6442, int _argc6436, V _a6438, V _a6439, V _a6440, V _a6441, V[] _rest6437) => {
MC[] _mc6445 = _mc;
IC[] _ic6444 = _ic;
V n_6443 = default;
if (!(Truthy(GetC(I_5443, "down", ref _ic6444[3537])))) {
return default;
}
Call(GV("clearTimeout", ref _ic6444[3540]), V.Undef, GetC(I_5443, "ht", ref _ic6444[3539]));
n_6443 = InvokeC(GV("performance", ref _ic6444[3541]), "now", ref _mc6445[761]);
if (Truthy(GetC(I_5443, "drag", ref _ic6444[3542]))) {
SetC(I_5443, "spinTw", Lit(ref _sh[175], _ln[175], GetC(I_5443, "spinOff", ref _ic6444[3543]), ((V)((Round((ToNum(GetC(I_5443, "spinOff", ref _ic6444[3544])) / 360D)) * 360D))), n_6443, ((V)(650D))), ref _ic6444[3545]);
} else {
if (Truthy((GetC(I_5443, "press", ref _ic6444[3546]) is var _t6446 && !Truthy(_t6446) ? _t6446 : GetC(I_5443, "holdBroke", ref _ic6444[3547])))) {
SetC(I_5443, "press", (false ? V.True : V.False), ref _ic6444[3548]);
SetC(I_5443, "holdBroke", (false ? V.True : V.False), ref _ic6444[3549]);
} else {
if (Truthy((GetC(I_5443, "press", ref _ic6444[3550]) is var _t6447 && !Truthy(_t6447) ? _t6447 : GetC(I_5443, "holdOn", ref _ic6444[3551])))) {
V st_6448 = default;
SetC(I_5443, "press", (false ? V.True : V.False), ref _ic6444[3552]);
SetC(I_5443, "holdOn", (false ? V.True : V.False), ref _ic6444[3553]);
st_6448 = ((GetC(I_5443, "key", ref _ic6444[3554]) is var _t6449 && !Truthy(_t6449) ? _t6449 : GetK(STATES_46, ((V)(JsStrBuf.Begin().V(GetC(GetC(I_5443, "cur", ref _ic6444[3555]), "name", ref _ic6444[3556])).S("@").V(GetC(I_5443, "key", ref _ic6444[3557])).End())))) is var _t6450 && Truthy(_t6450) ? _t6450 : GetK(STATES_46, GetC(GetC(I_5443, "cur", ref _ic6444[3558]), "name", ref _ic6444[3559])));
if (Truthy((st_6448 is var _t6451 && !Truthy(_t6451) ? _t6451 : GetC(st_6448, "hold", ref _ic6444[3560])))) {
SetC(I_5443, "prev", Lit(ref _sh[176], _ln[176], GetC(I_5443, "lastP", ref _ic6444[3561])), ref _ic6444[3562]);
SetC(I_5443, "bt0", n_6443, ref _ic6444[3563]);
SetC(I_5443, "bd", ((V)(160D)), ref _ic6444[3564]);
SetC(GetC(I_5443, "cur", ref _ic6444[3566]), "t0", ((V)((ToNum(n_6443) - ToNum(GetI(GetC(st_6448, "hold", ref _ic6444[3565]), 1))))), ref _ic6444[3567]);
InvokeC((GetC(st_6448, "ev", ref _ic6444[3570]) is var _t6462 && Truthy(_t6462) ? _t6462 : Arr()), "forEach", ref _mc6445[762], Fn((V _arrowThis6460, int _argc6452, V e_6458, V i_6459, V _a6456, V _a6457, V[] _rest6453) => {
IC[] _ic6461 = _ic;
if (Lt(GetI(e_6458, 0), GetI(GetC(st_6448, "hold", ref _ic6461[3568]), 1))) {
SetK(GetC(I_5443, "evF", ref _ic6461[3569]), i_6459, ((V)(1D)));
}
return default;
}, 2, "", true));
SetC(I_5443, "emL", NewObj(0).V, ref _ic6444[3571]);
}
} else {
if (Truthy(GetC(I_5443, "press", ref _ic6444[3572]))) {
V RS_6463 = default;
SetC(I_5443, "press", (false ? V.True : V.False), ref _ic6444[3573]);
RS_6463 = ((GetC(I_5443, "key", ref _ic6444[3574]) is var _t6464 && !Truthy(_t6464) ? _t6464 : GetK(REL_110, GetC(I_5443, "key", ref _ic6444[3575]))) is var _t6465 && Truthy(_t6465) ? _t6465 : RELEASE_47);
PushC(GetC(I_5443, "shots", ref _ic6444[3576]), ref _mc6445[763], Lit(ref _sh[177], _ln[177], RS_6463, n_6443));
InvokeC((GetC(RS_6463, "em", ref _ic6444[3577]) is var _t6474 && Truthy(_t6474) ? _t6474 : Arr()), "forEach", ref _mc6445[764], Fn((V _arrowThis6473, int _argc6466, V m_6472, V _a6469, V _a6470, V _a6471, V[] _rest6467) => {
return Call(emit_59, V.Undef, I_5443, GetI(m_6472, 0), GetI(m_6472, 1), GetI(m_6472, 2));
}, 1, "", true));
} else {
V nm_6475 = default;
nm_6475 = ((V)(JsStrBuf.Begin().S("poke_").V(Call(region_56, V.Undef, I_5443, GetC(GetC(I_5443, "down", ref _ic6444[3578]), "x", ref _ic6444[3579]), GetC(GetC(I_5443, "down", ref _ic6444[3580]), "y", ref _ic6444[3581]))).End()));
PushC(GetC(I_5443, "shots", ref _ic6444[3586]), ref _mc6445[765], Lit(ref _sh[178], _ln[178], DENT_52, n_6443, GetC(GetC(I_5443, "down", ref _ic6444[3582]), "x", ref _ic6444[3583]), GetC(GetC(I_5443, "down", ref _ic6444[3584]), "y", ref _ic6444[3585])));
if (Truthy(GetK(STATES_46, nm_6475))) {
V tp_6476 = default;
tp_6476 = GetC(GetK(STATES_46, nm_6475), "tap", ref _ic6444[3587]);
SetC(GetK(STATES_46, nm_6475), "tap", V.Null, ref _ic6444[3588]);
Call(setState_53, V.Undef, I_5443, nm_6475, n_6443);
SetC(GetK(STATES_46, nm_6475), "tap", tp_6476, ref _ic6444[3589]);
} else {
Call(poke_55, V.Undef, I_5443, GetC(GetC(I_5443, "down", ref _ic6444[3590]), "x", ref _ic6444[3591]), GetC(GetC(I_5443, "down", ref _ic6444[3592]), "y", ref _ic6444[3593]), n_6443);
}
}
}
}
}
SetC(I_5443, "down", V.Null, ref _ic6444[3594]);
SetC(I_5443, "drag", (false ? V.True : V.False), ref _ic6444[3595]);
return default;
}, 0, "", true);
InvokeC(wrap_5444, "addEventListener", ref _mc5455[766], ((V)("pointerup")), up_5449);
InvokeC(wrap_5444, "addEventListener", ref _mc5455[767], ((V)("pointercancel")), up_5449);
InvokeC(ALL_76, "add", ref _mc5455[768], I_5443);
Call(applyLook_97, V.Undef, I_5443);
Call(kick_81, V.Undef);
Call(tick_67, V.Undef, I_5443, now_5442, ((V)(0.016)));
return SetC(GetC(GV("window", ref _ic5450[3614]), "RiveRig", ref _ic5450[3615]), "_last", NewObj(8).Put("play", Fn((V _arrowThis6484, int _argc6477, V n_6483, V _a6480, V _a6481, V _a6482, V[] _rest6478) => {
MC[] _mc6486 = _mc;
IC[] _ic6485 = _ic;
return Call(setState_53, V.Undef, I_5443, n_6483, InvokeC(GV("performance", ref _ic6485[3596]), "now", ref _mc6486[769]));
}, 1, "play", true)).Put("ext", Fn((V _arrowThis6494, int _argc6487, V o_6493, V _a6490, V _a6491, V _a6492, V[] _rest6488) => {
IC[] _ic6495 = _ic;
SetC(I_5443, "ext", o_6493, ref _ic6495[3597]);
return default;
}, 1, "ext", true)).Put("follow", Fn((V _arrowThis6503, int _argc6496, V on_6502, V _a6499, V _a6500, V _a6501, V[] _rest6497) => {
IC[] _ic6504 = _ic;
SetC(I_5443, "follow", (!(!(Truthy(on_6502))) ? V.True : V.False), ref _ic6504[3598]);
SetC(I_5443, "fPend", V.Null, ref _ic6504[3599]);
return default;
}, 1, "follow", true)).Put("light", Fn((V _arrowThis6512, int _argc6505, V L_6511, V _a6508, V _a6509, V _a6510, V[] _rest6506) => {
MC[] _mc6515 = _mc;
IC[] _ic6514 = _ic;
SetC(I_5443, "sceneL", (L_6511 is var _t6513 && Truthy(_t6513) ? _t6513 : V.Null), ref _ic6514[3600]);
Call(applyLook_97, V.Undef, I_5443);
Call(tick_67, V.Undef, I_5443, InvokeC(GV("performance", ref _ic6514[3601]), "now", ref _mc6515[770]), ((V)(0.016)));
return default;
}, 1, "light", true)).Put("destroy", Fn((V _arrowThis6522, int _argc6516, V _a6518, V _a6519, V _a6520, V _a6521, V[] _rest6517) => {
MC[] _mc6523 = _mc;
IC[] _ic6524 = _ic;
InvokeC(ALL_76, "delete", ref _mc6523[771], I_5443);
Call(GV("clearTimeout", ref _ic6524[3604]), V.Undef, GetC(I_5443, "ht", ref _ic6524[3603]));
SetC(host_5436, "innerHTML", ((V)("")), ref _ic6524[3605]);
return default;
}, 0, "destroy", true)).Put("_pose", Fn((V _arrowThis6533, int _argc6525, V name_6531, V t_6532, V _a6529, V _a6530, V[] _rest6526) => {
MC[] _mc6536 = _mc;
IC[] _ic6535 = _ic;
V n_6534 = default;
n_6534 = InvokeC(GV("performance", ref _ic6535[3606]), "now", ref _mc6536[772]);
SetC(I_5443, "cur", Lit(ref _sh[179], _ln[179], name_6531, ((V)((ToNum(n_6534) - ToNum(t_6532))))), ref _ic6535[3607]);
SetC(I_5443, "prev", V.Null, ref _ic6535[3608]);
SetC(I_5443, "shots", Arr(), ref _ic6535[3609]);
SetC(GetC(I_5443, "flw", ref _ic6535[3610]), "v", ((V)(0D)), ref _ic6535[3611]);
Call(tick_67, V.Undef, I_5443, n_6534, ((V)(0.016)));
return default;
}, 2, "_pose", true)).Getter("state", Fn((V _self6537, int _argc6538, V _a6540, V _a6541, V _a6542, V _a6543, V[] _rest6539) => {
IC[] _ic6544 = _ic;
if (_self6537.IsNullish) _self6537 = GlobalV;
return GetC(GetC(I_5443, "cur", ref _ic6544[3612]), "name", ref _ic6544[3613]);
return default;
}, 0, "state", false)).Put("_I", I_5443).V, ref _ic5450[3616]);
return default;
}, 3, "mount", false);
if (Truthy(GetC(GV("window", ref _ic6545[3617]), "RiveRig", ref _ic6545[3618]))) {
return default;
}
FAB_8 = V.Null;
NS_10 = ((V)("http://www.w3.org/2000/svg"));
D2R_11 = (System.Math.PI / 180D);
TAU_12 = (System.Math.PI * 2D);
clamp_13 = KnownFn(Fn((V _arrowThis6552, int _argc6546, V v_422, V a_420, V b_421, V _a6551, V[] _rest6547) => {
return ((V)(Max(ToNum(a_420), Min(ToNum(b_421), ToNum(v_422)))));
}, 3, "", true), 1);
r2_14 = KnownFn(Fn((V _arrowThis6559, int _argc6553, V n_424, V _a6556, V _a6557, V _a6558, V[] _rest6554) => {
return ((V)((Round((ToNum(n_424) * 100D)) / 100D)));
}, 1, "", true), 3);
lerp_15 = KnownFn(Fn((V _arrowThis6566, int _argc6560, V a_2479, V b_2480, V t_2481, V _a6565, V[] _rest6561) => {
return Add(a_2479, ((V)(((ToNum(b_2480) - ToNum(a_2479)) * ToNum(t_2481)))));
}, 3, "", true), 4);
SM_16 = KnownFn(Fn((V _arrowThis6573, int _argc6567, V x_418, V _a6570, V _a6571, V _a6572, V[] _rest6568) => {
x_418 = ((V)(H419(ToNum(x_418), 0D, 1D)));
return ((V)(((ToNum(x_418) * ToNum(x_418)) * (3D - (2D * ToNum(x_418))))));
return default;
}, 1, "", true), 2);
XBATH_OFF_17 = Lit(ref _sh[180], _ln[180], ((V)(1D)), ((V)(1D)), ((V)(1D)));
extOn_18 = Fn((V _arrowThis6581, int _argc6574, V n0_6580, V _a6577, V _a6578, V _a6579, V[] _rest6575) => {
MC[] _mc6584 = _mc;
V n_6582 = default;
n_6582 = GetI(InvokeC(((V)(ToStrS((n0_6580 is var _t6583 && Truthy(_t6583) ? _t6583 : ((V)("")))))), "split", ref _mc6584[773], ((V)("@"))), 0);
return ((!(!(Truthy(n_6582))) ? V.True : V.False) is var _t6589 && !Truthy(_t6589) ? _t6589 : ((InvokeC(NewRegExp(RX8, "^(poke|hold)(_|$)", ""), "test", ref _mc6584[774], n_6582) is var _t6586 && Truthy(_t6586) ? _t6586 : (InvokeC(NewRegExp(RX9, "^bath_", ""), "test", ref _mc6584[775], n_6582) is var _t6585 && !Truthy(_t6585) ? _t6585 : (!(Truthy(GetK(XBATH_OFF_17, n_6582))) ? V.True : V.False))) is var _t6588 && Truthy(_t6588) ? _t6588 : (InvokeC(NewRegExp(RX10, "^hf\\d+$", ""), "test", ref _mc6584[776], n_6582) is var _t6587 && !Truthy(_t6587) ? _t6587 : (!SEqS(n_6582, "hf3") ? V.True : V.False))));
return default;
}, 1, "", true);
noStrOf_19 = Fn((V _arrowThis6597, int _argc6590, V n_6596, V _a6593, V _a6594, V _a6595, V[] _rest6591) => {
return (!(Truthy(Call(extOn_18, V.Undef, n_6596))) ? V.True : V.False);
}, 1, "", true);
ARMX_20 = 0D;
JUMPY_21 = NewObj(0).V;
bez_22 = Fn((V _arrowThis6608, int _argc6598, V x1_6604, V y1_6605, V x2_6606, V y2_6607, V[] _rest6599) => {
double cx_6609 = 0;
double bx_6610 = 0;
double ax_6611 = 0;
double cy_6612 = 0;
double by_6613 = 0;
double ay_6614 = 0;
V X_6615 = default;
V dX_6616 = default;
V Y_6617 = default;
cx_6609 = (3D * ToNum(x1_6604));
bx_6610 = ((3D * (ToNum(x2_6606) - ToNum(x1_6604))) - cx_6609);
ax_6611 = ((1D - cx_6609) - bx_6610);
cy_6612 = (3D * ToNum(y1_6605));
by_6613 = ((3D * (ToNum(y2_6607) - ToNum(y1_6605))) - cy_6612);
ay_6614 = ((1D - cy_6612) - by_6613);
X_6615 = Fn((V _arrowThis6625, int _argc6618, V t_6624, V _a6621, V _a6622, V _a6623, V[] _rest6619) => {
return ((V)((((((ax_6611 * ToNum(t_6624)) + bx_6610) * ToNum(t_6624)) + cx_6609) * ToNum(t_6624))));
}, 1, "", true);
dX_6616 = Fn((V _arrowThis6633, int _argc6626, V t_6632, V _a6629, V _a6630, V _a6631, V[] _rest6627) => {
return ((V)((((((3D * ax_6611) * ToNum(t_6632)) + (2D * bx_6610)) * ToNum(t_6632)) + cx_6609)));
}, 1, "", true);
Y_6617 = Fn((V _arrowThis6641, int _argc6634, V t_6640, V _a6637, V _a6638, V _a6639, V[] _rest6635) => {
return ((V)((((((ay_6614 * ToNum(t_6640)) + by_6613) * ToNum(t_6640)) + cy_6612) * ToNum(t_6640))));
}, 1, "", true);
return Fn((V _arrowThis6649, int _argc6642, V x_6648, V _a6645, V _a6646, V _a6647, V[] _rest6643) => {
V t_6650 = default;
if (LeN(x_6648, 0D)) {
return ((V)(0D));
}
if (GeN(x_6648, 1D)) {
return ((V)(1D));
}
t_6650 = x_6648;
{
double i_6651 = 0;
i_6651 = 0D;
while (true) {
if (!((i_6651 < 8D))) break;
V d_6653 = default;
d_6653 = Call(dX_6616, V.Undef, t_6650);
if ((System.Math.Abs(ToNum(d_6653)) < 0.00001)) {
break;
}
t_6650 = ((V)(H419((ToNum(t_6650) - ((ToNum(Call(X_6615, V.Undef, t_6650)) - ToNum(x_6648)) / ToNum(d_6653))), 0D, 1D)));
i_6651++;
}
}
return Call(Y_6617, V.Undef, t_6650);
return default;
}, 1, "", true);
return default;
}, 4, "", true);
EZ_23 = Lit(ref _sh[181], _ln[181], Fn((V _arrowThis6661, int _argc6654, V x_6660, V _a6657, V _a6658, V _a6659, V[] _rest6655) => {
return x_6660;
}, 1, "l", true), Call(bez_22, V.Undef, ((V)(0.45)), ((V)(0D)), ((V)(0.55)), ((V)(1D))), Call(bez_22, V.Undef, ((V)(0.37)), ((V)(0D)), ((V)(0.63)), ((V)(1D))), Fn((V _arrowThis6669, int _argc6662, V x_6668, V _a6665, V _a6666, V _a6667, V[] _rest6663) => {
return ((V)((1D - Pow((1D - ToNum(x_6668)), 2.4))));
}, 1, "o", true), Fn((V _arrowThis6677, int _argc6670, V x_6676, V _a6673, V _a6674, V _a6675, V[] _rest6671) => {
return ((V)(Pow(ToNum(x_6676), 2.2)));
}, 1, "i", true), Call(bez_22, V.Undef, ((V)(0.34)), ((V)(1.45)), ((V)(0.64)), ((V)(1D))));
kv_24 = Natives.KvWrap(Fn((V _arrowThis6686, int _argc6678, V K_6684, V t_6685, V _a6682, V _a6683, V[] _rest6679) => {
if (Le(t_6685, GetI(GetI(K_6684, 0), 0))) {
return GetI(GetI(K_6684, 0), 1);
}
{
double i_6687 = 0;
i_6687 = 1D;
while (true) {
if (!(Lt(((V)(i_6687)), GetLen(K_6684)))) break;
V b_6689 = default;
b_6689 = GetIdx(K_6684, i_6687);
if (Le(t_6685, GetI(b_6689, 0))) {
V a_6690 = default;
a_6690 = GetIdx(K_6684, (i_6687 - 1D));
return Add(GetI(a_6690, 1), ((V)(((ToNum(GetI(b_6689, 1)) - ToNum(GetI(a_6690, 1))) * ToNum(InvokeK(EZ_23, (GetI(b_6689, 2) is var _t6691 && Truthy(_t6691) ? _t6691 : ((V)("io"))), ((V)(((ToNum(t_6685) - ToNum(GetI(a_6690, 0))) / Max(1D, (ToNum(GetI(b_6689, 0)) - ToNum(GetI(a_6690, 0)))))))))))));
}
i_6687++;
}
}
return GetI(GetIdx(K_6684, (ToNum(GetLen(K_6684)) - 1D)), 1);
return default;
}, 2, "", true));
Fol_25 = ClassOf(Fn((V _self6692, int _argc6693, V v_6699, V w_6700, V z_6701, V _a6698, V[] _rest6694) => {
IC[] _ic6703 = _ic;
if (_self6692.IsNullish) _self6692 = GlobalV;
SetC(_self6692, "v", (v_6699 is var _t6702 && Truthy(_t6702) ? _t6702 : ((V)(0D))), ref _ic6703[3619]);
SetC(_self6692, "d", ((V)(0D)), ref _ic6703[3620]);
SetC(_self6692, "w", w_6700, ref _ic6703[3621]);
SetC(_self6692, "z", (z_6701.IsNullish ? ((V)(1D)) : z_6701), ref _ic6703[3622]);
return default;
}, 3, "Fol", false)).Method("step", Fn((V _self6704, int _argc6705, V t_6711, V dt_6712, V _a6709, V _a6710, V[] _rest6706) => {
IC[] _ic6717 = _ic;
double n_6713 = 0;
double h_6714 = 0;
if (_self6704.IsNullish) _self6704 = GlobalV;
n_6713 = Max(1D, System.Math.Ceiling((ToNum(dt_6712) / 0.006)));
h_6714 = (ToNum(dt_6712) / n_6713);
{
double i_6715 = 0;
i_6715 = 0D;
while (true) {
if (!((i_6715 < n_6713))) break;
OpSetC(_self6704, "d", 0, ((V)(((((ToNum(GetC(_self6704, "w", ref _ic6717[3623])) * ToNum(GetC(_self6704, "w", ref _ic6717[3624]))) * (ToNum(t_6711) - ToNum(GetC(_self6704, "v", ref _ic6717[3625])))) - (((2D * ToNum(GetC(_self6704, "z", ref _ic6717[3626]))) * ToNum(GetC(_self6704, "w", ref _ic6717[3627]))) * ToNum(GetC(_self6704, "d", ref _ic6717[3628])))) * h_6714))), ref _ic6717[3629]);
OpSetC(_self6704, "v", 0, ((V)((ToNum(GetC(_self6704, "d", ref _ic6717[3630])) * h_6714))), ref _ic6717[3631]);
i_6715++;
}
}
return GetC(_self6704, "v", ref _ic6717[3632]);
return default;
}, 2, "step", false)).V;
ellS_27 = Fn((V _arrowThis6730, int _argc6718, V cx_6724, V cy_6725, V rx_6726, V ry_6727, V[] _rest6719) => {
MC[] _mc6756 = _mc;
double k_6731 = 0;
double c_6732 = 0;
double s_6733 = 0;
V P_6734 = default;
V @out_6735 = default;
V rot_6728 = default;
V n_6729 = default;
rot_6728 = (_argc6718 > 4 ? _rest6719[0] : V.Undef);
n_6729 = (_argc6718 > 5 ? _rest6719[1] : V.Undef);
n_6729 = (n_6729 is var _t6736 && Truthy(_t6736) ? _t6736 : ((V)(8D)));
k_6731 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6729)))));
c_6732 = FdLibm.Cos((ToNum((rot_6728 is var _t6737 && Truthy(_t6737) ? _t6737 : ((V)(0D)))) * D2R_11));
s_6733 = FdLibm.Sin((ToNum((rot_6728 is var _t6738 && Truthy(_t6738) ? _t6738 : ((V)(0D)))) * D2R_11));
P_6734 = FnTup((V _arrowThis6747, int _argc6739, V x_6745, V y_6746, V _a6743, V _a6744, V[] _rest6740) => {
return new Tup(((V)((ToNum(Add(cx_6724, ((V)((ToNum(x_6745) * c_6732))))) - (ToNum(y_6746) * s_6733)))), Add(Add(cy_6725, ((V)((ToNum(x_6745) * s_6733)))), ((V)((ToNum(y_6746) * c_6732)))));
}, 2, "", true);
@out_6735 = Arr(Lit(ref _sh[182], _ln[182], ((V)("M")), Arr(Call(P_6734, V.Undef, rx_6726, ((V)(0D))))));
{
double i_6748 = 0;
i_6748 = 0D;
while (true) {
if (!(Lt(((V)(i_6748)), n_6729))) break;
double a0_6750 = 0;
double a1_6751 = 0;
double c0_6752 = 0;
double s0_6753 = 0;
double c1_6754 = 0;
double s1_6755 = 0;
a0_6750 = ((i_6748 / ToNum(n_6729)) * TAU_12);
a1_6751 = (((i_6748 + 1D) / ToNum(n_6729)) * TAU_12);
c0_6752 = FdLibm.Cos(a0_6750);
s0_6753 = FdLibm.Sin(a0_6750);
c1_6754 = FdLibm.Cos(a1_6751);
s1_6755 = FdLibm.Sin(a1_6751);
PushC(@out_6735, ref _mc6756[777], Lit(ref _sh[183], _ln[183], ((V)("C")), Arr(Call(P_6734, V.Undef, ((V)((ToNum(rx_6726) * (c0_6752 - (k_6731 * s0_6753))))), ((V)((ToNum(ry_6727) * (s0_6753 + (k_6731 * c0_6752)))))), Call(P_6734, V.Undef, ((V)((ToNum(rx_6726) * (c1_6754 + (k_6731 * s1_6755))))), ((V)((ToNum(ry_6727) * (s1_6755 - (k_6731 * c1_6754)))))), Call(P_6734, V.Undef, ((V)((ToNum(rx_6726) * c1_6754))), ((V)((ToNum(ry_6727) * s1_6755)))))));
i_6748++;
}
}
PushC(@out_6735, ref _mc6756[778], Lit(ref _sh[184], _ln[184], ((V)("Z"))));
return @out_6735;
return default;
}, 6, "", true);
ELB_28 = Arr();
ellS1_29 = Fn((V _arrowThis6769, int _argc6757, V cx_6763, V cy_6764, V rx_6765, V ry_6766, V[] _rest6758) => {
MC[] _mc6779 = _mc;
IC[] _ic6782 = _ic;
V B_6770 = default;
double k_6771 = 0;
double c_6772 = 0;
double s_6773 = 0;
double y0_6774 = 0;
V q_6775 = default;
V rot_6767 = default;
V n_6768 = default;
rot_6767 = (_argc6757 > 4 ? _rest6758[0] : V.Undef);
n_6768 = (_argc6757 > 5 ? _rest6758[1] : V.Undef);
n_6768 = (n_6768 is var _t6776 && Truthy(_t6776) ? _t6776 : ((V)(8D)));
B_6770 = GetK(ELB_28, n_6768);
if (!(Truthy(B_6770))) {
B_6770 = Arr(Lit(ref _sh[185], _ln[185], ((V)("M")), Arr(Arr(((V)(0D)), ((V)(0D))))));
{
double i_6777 = 0;
i_6777 = 0D;
while (true) {
if (!(Lt(((V)(i_6777)), n_6768))) break;
PushC(B_6770, ref _mc6779[779], Lit(ref _sh[186], _ln[186], ((V)("C")), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D))))));
i_6777++;
}
}
PushC(B_6770, ref _mc6779[780], Lit(ref _sh[187], _ln[187], ((V)("Z"))));
SetK(ELB_28, n_6768, B_6770);
}
k_6771 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6768)))));
c_6772 = FdLibm.Cos((ToNum((rot_6767 is var _t6780 && Truthy(_t6780) ? _t6780 : ((V)(0D)))) * D2R_11));
s_6773 = FdLibm.Sin((ToNum((rot_6767 is var _t6781 && Truthy(_t6781) ? _t6781 : ((V)(0D)))) * D2R_11));
y0_6774 = 0D;
q_6775 = GetI(GetC(GetI(B_6770, 0), "p", ref _ic6782[3633]), 0);
SetIdx(q_6775, 0D, ((V)((ToNum(Add(cx_6763, ((V)((ToNum(rx_6765) * c_6772))))) - (y0_6774 * s_6773)))));
SetIdx(q_6775, 1D, Add(Add(cy_6764, ((V)((ToNum(rx_6765) * s_6773)))), ((V)((y0_6774 * c_6772)))));
{
double i_6783 = 0;
i_6783 = 0D;
while (true) {
if (!(Lt(((V)(i_6783)), n_6768))) break;
double a0_6785 = 0;
double a1_6786 = 0;
double c0_6787 = 0;
double s0_6788 = 0;
double c1_6789 = 0;
double s1_6790 = 0;
V p_6791 = default;
double x1_6792 = 0;
double y1_6793 = 0;
double x2_6794 = 0;
double y2_6795 = 0;
double x3_6796 = 0;
double y3_6797 = 0;
a0_6785 = ((i_6783 / ToNum(n_6768)) * TAU_12);
a1_6786 = (((i_6783 + 1D) / ToNum(n_6768)) * TAU_12);
c0_6787 = FdLibm.Cos(a0_6785);
s0_6788 = FdLibm.Sin(a0_6785);
c1_6789 = FdLibm.Cos(a1_6786);
s1_6790 = FdLibm.Sin(a1_6786);
p_6791 = GetC(GetIdx(B_6770, (i_6783 + 1D)), "p", ref _ic6782[3634]);
x1_6792 = (ToNum(rx_6765) * (c0_6787 - (k_6771 * s0_6788)));
y1_6793 = (ToNum(ry_6766) * (s0_6788 + (k_6771 * c0_6787)));
x2_6794 = (ToNum(rx_6765) * (c1_6789 + (k_6771 * s1_6790)));
y2_6795 = (ToNum(ry_6766) * (s1_6790 - (k_6771 * c1_6789)));
x3_6796 = (ToNum(rx_6765) * c1_6789);
y3_6797 = (ToNum(ry_6766) * s1_6790);
q_6775 = GetI(p_6791, 0);
SetIdx(q_6775, 0D, ((V)((ToNum(Add(cx_6763, ((V)((x1_6792 * c_6772))))) - (y1_6793 * s_6773)))));
SetIdx(q_6775, 1D, Add(Add(cy_6764, ((V)((x1_6792 * s_6773)))), ((V)((y1_6793 * c_6772)))));
q_6775 = GetI(p_6791, 1);
SetIdx(q_6775, 0D, ((V)((ToNum(Add(cx_6763, ((V)((x2_6794 * c_6772))))) - (y2_6795 * s_6773)))));
SetIdx(q_6775, 1D, Add(Add(cy_6764, ((V)((x2_6794 * s_6773)))), ((V)((y2_6795 * c_6772)))));
q_6775 = GetI(p_6791, 2);
SetIdx(q_6775, 0D, ((V)((ToNum(Add(cx_6763, ((V)((x3_6796 * c_6772))))) - (y3_6797 * s_6773)))));
SetIdx(q_6775, 1D, Add(Add(cy_6764, ((V)((x3_6796 * s_6773)))), ((V)((y3_6797 * c_6772)))));
i_6783++;
}
}
return B_6770;
return default;
}, 6, "", true);
furRing_30 = Fn((V _arrowThis6806, int _argc6798, V d_6804, V E_6805, V _a6802, V _a6803, V[] _rest6799) => {
MC[] _mc6823 = _mc;
IC[] _ic6833 = _ic;
V n_6807 = default;
V cx_6808 = default;
V cy_6809 = default;
V rx_6810 = default;
V ry0_6811 = default;
V ry_6812 = default;
V v_6813 = default;
V pol_6814 = default;
V V_6815 = default;
V Pk_6816 = default;
V p0_6817 = default;
V wrap_6818 = default;
V Vs_6819 = default;
V vfn_6820 = default;
V T_6821 = default;
V T2_6822 = default;
n_6807 = GetLen((InvokeC(d_6804, "match", ref _mc6823[781], NewRegExp(RX11, "Q", "g")) is var _t6824 && Truthy(_t6824) ? _t6824 : Arr()));
if (Truthy(((LtN(n_6807, 8D) ? V.True : V.False) is var _t6825 && Truthy(_t6825) ? _t6825 : InvokeC(NewRegExp(RX13, "[CLAHVS]", "i"), "test", ref _mc6823[783], InvokeC(d_6804, "replace", ref _mc6823[782], NewRegExp(RX12, "[MQZ]", "g"), ((V)(""))))))) {
return V.Null;
}
{ V _t6826 = E_6805;
{ V _t6827 = ListOf(_t6826);
{ V _t6828 = GetIdx(_t6827, 0D);
cx_6808 = _t6828; }
{ V _t6829 = GetIdx(_t6827, 1D);
cy_6809 = _t6829; }
{ V _t6830 = GetIdx(_t6827, 2D);
rx_6810 = _t6830; }
{ V _t6831 = GetIdx(_t6827, 3D);
ry0_6811 = _t6831; }
} }
ry_6812 = (ry0_6811 is var _t6832 && Truthy(_t6832) ? _t6832 : rx_6810);
v_6813 = InvokeC((InvokeC(d_6804, "match", ref _mc6823[784], NewRegExp(RX14, "-?\\d+\\.?\\d*", "g")) is var _t6834 && Truthy(_t6834) ? _t6834 : Arr()), "map", ref _mc6823[785], GV("Number", ref _ic6833[3635]));
pol_6814 = FnTup((V _arrowThis6843, int _argc6835, V x_6841, V y_6842, V _a6839, V _a6840, V[] _rest6836) => {
return new Tup(((V)(FdLibm.Atan2(((ToNum(x_6841) - ToNum(cx_6808)) / ToNum(rx_6810)), ((-(ToNum(y_6842) - ToNum(cy_6809))) / ToNum(ry_6812))))), ((V)(Hypot(((ToNum(x_6841) - ToNum(cx_6808)) / ToNum(rx_6810)), ((ToNum(y_6842) - ToNum(cy_6809)) / ToNum(ry_6812))))));
}, 2, "", true);
V_6815 = Arr();
Pk_6816 = Arr();
p0_6817 = Arr(GetI(v_6813, 0), GetI(v_6813, 1));
{
double k_6844 = 0;
k_6844 = 2D;
while (true) {
if (!(Lt(((V)((k_6844 + 3D))), GetLen(v_6813)))) break;
Tup c_6846 = default;
V p1_6847 = default;
V best_6848 = default;
c_6846 = new Tup(GetIdx(v_6813, k_6844), GetIdx(v_6813, (k_6844 + 1D)));
p1_6847 = Arr(GetIdx(v_6813, (k_6844 + 2D)), GetIdx(v_6813, (k_6844 + 3D)));
PushC(V_6815, ref _mc6823[786], Call(pol_6814, V.Undef, GetI(p0_6817, 0), GetI(p0_6817, 1)));
best_6848 = V.Null;
{
double i_6849 = 0;
i_6849 = 1D;
while (true) {
if (!((i_6849 < 20D))) break;
double t_6851 = 0;
double u_6852 = 0;
V q_6853 = default;
t_6851 = (i_6849 / 20D);
u_6852 = (1D - t_6851);
q_6853 = Call(pol_6814, V.Undef, ((V)(((((u_6852 * u_6852) * ToNum(GetI(p0_6817, 0))) + (((2D * u_6852) * t_6851) * ToNum(c_6846.Get(0)))) + ((t_6851 * t_6851) * ToNum(GetI(p1_6847, 0)))))), ((V)(((((u_6852 * u_6852) * ToNum(GetI(p0_6817, 1))) + (((2D * u_6852) * t_6851) * ToNum(c_6846.Get(1)))) + ((t_6851 * t_6851) * ToNum(GetI(p1_6847, 1)))))));
if ((!(Truthy(best_6848)) || Gt(GetI(q_6853, 1), GetI(best_6848, 1)))) {
best_6848 = q_6853;
}
i_6849++;
}
}
PushC(Pk_6816, ref _mc6823[787], best_6848);
p0_6817 = p1_6847;
k_6844 = (k_6844 + 4D);
}
}
wrap_6818 = Fn((V _arrowThis6861, int _argc6854, V a_6860, V _a6857, V _a6858, V _a6859, V[] _rest6855) => {
return ((V)(FdLibm.Atan2(FdLibm.Sin(ToNum(a_6860)), FdLibm.Cos(ToNum(a_6860)))));
}, 1, "", true);
Vs_6819 = InvokeC(InvokeC(V_6815, "slice", ref _mc6823[788]), "sort", ref _mc6823[789], Fn((V _arrowThis6870, int _argc6862, V a_6868, V b_6869, V _a6866, V _a6867, V[] _rest6863) => {
return ((V)((ToNum(GetI(a_6868, 0)) - ToNum(GetI(b_6869, 0)))));
}, 2, "", true));
vfn_6820 = Fn((V _arrowThis6878, int _argc6871, V th_6877, V _a6874, V _a6875, V _a6876, V[] _rest6872) => {
th_6877 = ((V)(H6879(ToNum(th_6877))));
{
double i_6880 = 0;
i_6880 = 0D;
while (true) {
if (!(Lt(((V)(i_6880)), GetLen(Vs_6819)))) break;
V a_6882 = default;
V b_6883 = default;
double span_6884 = 0;
double o_6885 = 0;
a_6882 = GetIdx(Vs_6819, i_6880);
b_6883 = GetIdx(Vs_6819, ((i_6880 + 1D) % ToNum(GetLen(Vs_6819))));
span_6884 = H6879((ToNum(GetI(b_6883, 0)) - ToNum(GetI(a_6882, 0))));
if ((span_6884 <= 0D)) {
span_6884 = (span_6884 + TAU_12);
}
o_6885 = H6879((ToNum(th_6877) - ToNum(GetI(a_6882, 0))));
if ((o_6885 < 0D)) {
o_6885 = (o_6885 + TAU_12);
}
if ((o_6885 <= span_6884)) {
return Add(GetI(a_6882, 1), ((V)((((ToNum(GetI(b_6883, 1)) - ToNum(GetI(a_6882, 1))) * o_6885) / span_6884))));
}
i_6880++;
}
}
return GetI(GetI(Vs_6819, 0), 1);
return default;
}, 1, "", true);
T_6821 = InvokeC(Pk_6816, "map", ref _mc6823[790], Fn((V _arrowThis6894, int _argc6886, V q_6892, V i_6893, V _a6890, V _a6891, V[] _rest6887) => {
V pv_6895 = default;
V nx_6896 = default;
double dl_6897 = 0;
double vv_6898 = 0;
double lo_6899 = 0;
V hi_6900 = default;
double r_6901 = 0;
pv_6895 = GetIdx(Pk_6816, (ToNum(Add(((V)((ToNum(i_6893) - 1D))), n_6807)) % ToNum(n_6807)));
nx_6896 = GetIdx(Pk_6816, (ToNum(Add(i_6893, ((V)(1D)))) % ToNum(n_6807)));
dl_6897 = ((System.Math.Abs(H6879((ToNum(GetI(q_6892, 0)) - ToNum(GetI(pv_6895, 0))))) + System.Math.Abs(H6879((ToNum(GetI(nx_6896, 0)) - ToNum(GetI(q_6892, 0)))))) / 4D);
vv_6898 = (ToNum(Add(Call(vfn_6820, V.Undef, ((V)((ToNum(GetI(q_6892, 0)) - dl_6897)))), Call(vfn_6820, V.Undef, Add(GetI(q_6892, 0), ((V)(dl_6897)))))) / 2D);
lo_6899 = 0.001;
hi_6900 = GetI(q_6892, 1);
{
double it_6902 = 0;
it_6902 = 0D;
while (true) {
if (!((it_6902 < 40D))) break;
double r_6904 = 0;
double D0_6905 = 0;
double f_6906 = 0;
r_6904 = (ToNum(Add(((V)(lo_6899)), hi_6900)) / 2D);
D0_6905 = (ToNum(GetI(q_6892, 1)) - r_6904);
f_6906 = (((D0_6905 * FdLibm.Cos(dl_6897)) + System.Math.Sqrt(Max(0D, ((r_6904 * r_6904) - (((D0_6905 * D0_6905) * FdLibm.Sin(dl_6897)) * FdLibm.Sin(dl_6897)))))) - vv_6898);
if ((f_6906 > 0D)) {
hi_6900 = ((V)(r_6904));
} else {
lo_6899 = r_6904;
}
it_6902++;
}
}
r_6901 = (ToNum(Add(((V)(lo_6899)), hi_6900)) / 2D);
return Lit(ref _sh[188], _ln[188], GetI(q_6892, 0), ((V)((ToNum(GetI(q_6892, 1)) - r_6901))), ((V)(r_6901)));
return default;
}, 2, "", true));
T2_6822 = InvokeC(T_6821, "map", ref _mc6823[791], Fn((V _arrowThis6915, int _argc6907, V t_6913, V i_6914, V _a6911, V _a6912, V[] _rest6908) => {
IC[] _ic6917 = _ic;
V u_6916 = default;
u_6916 = GetIdx(T_6821, (ToNum(Add(i_6914, ((V)(1D)))) % ToNum(n_6807)));
return Lit(ref _sh[189], _ln[189], Add(GetC(t_6913, "th", ref _ic6917[3636]), ((V)((H6879((ToNum(GetC(u_6916, "th", ref _ic6917[3637])) - ToNum(GetC(t_6913, "th", ref _ic6917[3638])))) / 2D)))), ((V)((ToNum(Add(GetC(t_6913, "D", ref _ic6917[3639]), GetC(u_6916, "D", ref _ic6917[3640]))) / 2D))), ((V)((ToNum(Add(GetC(t_6913, "r", ref _ic6917[3641]), GetC(u_6916, "r", ref _ic6917[3642]))) / 2D))));
return default;
}, 2, "", true));
return Lit(ref _sh[190], _ln[190], Arr(Arr(((V)((System.Math.PI / 2D))), T_6821), Arr(((V)(0D)), T_6821), Arr(((V)((System.Math.PI / 4D))), T2_6822), Arr(((V)(((3D * System.Math.PI) / 4D))), T2_6822)), cx_6808, cy_6809, rx_6810, ry_6812, vfn_6820, n_6807);
return default;
}, 2, "", true);
furPts_31 = Fn((V _arrowThis6926, int _argc6918, V F_6924, V yaw_6925, V _a6922, V _a6923, V[] _rest6919) => {
MC[] _mc6957 = _mc;
IC[] _ic6956 = _ic;
double M_6927 = 0;
V @out_6928 = default;
V C_6929 = default;
M_6927 = 168D;
@out_6928 = Arr();
C_6929 = Arr();
InvokeC(GetC(F_6924, "R", ref _ic6956[3648]), "forEach", ref _mc6957[794], Fn((V _arrowThis6941, int _argc6930, V _a6932, V _a6933, V _a6934, V _a6935, V[] _rest6931) => {
MC[] _mc6955 = _mc;
double xs_6942 = 0;
V l0_6938 = default;
V T_6940 = default;
{ V _t6936 = ListOf(_a6932);
{ V _t6937 = GetIdx(_t6936, 0D);
l0_6938 = _t6937; }
{ V _t6939 = GetIdx(_t6936, 1D);
T_6940 = _t6939; }
}
xs_6942 = FdLibm.Sin(ToNum(Add(l0_6938, yaw_6925)));
InvokeC(T_6940, "forEach", ref _mc6955[793], Fn((V _arrowThis6950, int _argc6943, V t_6949, V _a6946, V _a6947, V _a6948, V[] _rest6944) => {
MC[] _mc6954 = _mc;
IC[] _ic6953 = _ic;
double x_6951 = 0;
double y_6952 = 0;
x_6951 = ((FdLibm.Sin(ToNum(GetC(t_6949, "th", ref _ic6953[3643]))) * ToNum(GetC(t_6949, "D", ref _ic6953[3644]))) * xs_6942);
y_6952 = (FdLibm.Cos(ToNum(GetC(t_6949, "th", ref _ic6953[3645]))) * ToNum(GetC(t_6949, "D", ref _ic6953[3646])));
PushC(C_6929, ref _mc6954[792], Lit(ref _sh[191], _ln[191], ((V)(Hypot(x_6951, y_6952))), ((V)(FdLibm.Atan2(x_6951, y_6952))), GetC(t_6949, "r", ref _ic6953[3647])));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
{
double i_6958 = 0;
i_6958 = 0D;
while (true) {
if (!((i_6958 < M_6927))) break;
double th_6960 = 0;
double rho_6961 = 0;
th_6960 = ((i_6958 / M_6927) * TAU_12);
rho_6961 = (ToNum(InvokeC(F_6924, "vfn", ref _mc6957[795], ((V)(th_6960)))) * 0.995);
{
foreach (V _k6962 in new JsIter(C_6929)) {
V q_6963 = default;
q_6963 = _k6962;
double dl_6964 = 0;
double sn_6965 = 0;
dl_6964 = (th_6960 - ToNum(GetC(q_6963, "ph", ref _ic6956[3649])));
sn_6965 = (ToNum(GetC(q_6963, "s", ref _ic6956[3650])) * FdLibm.Sin(dl_6964));
if ((Lt(((V)(System.Math.Abs(sn_6965))), GetC(q_6963, "r", ref _ic6956[3651])) && (FdLibm.Cos(dl_6964) > 0D))) {
double e_6966 = 0;
e_6966 = ((ToNum(GetC(q_6963, "s", ref _ic6956[3652])) * FdLibm.Cos(dl_6964)) + System.Math.Sqrt(((ToNum(GetC(q_6963, "r", ref _ic6956[3653])) * ToNum(GetC(q_6963, "r", ref _ic6956[3654]))) - (sn_6965 * sn_6965))));
if ((e_6966 > rho_6961)) {
rho_6961 = e_6966;
}
}
}
}
PushC(@out_6928, ref _mc6957[796], Arr(Add(GetC(F_6924, "cx", ref _ic6956[3655]), ((V)(((ToNum(GetC(F_6924, "rx", ref _ic6956[3656])) * rho_6961) * FdLibm.Sin(th_6960))))), ((V)((ToNum(GetC(F_6924, "cy", ref _ic6956[3657])) - ((ToNum(GetC(F_6924, "ry", ref _ic6956[3658])) * rho_6961) * FdLibm.Cos(th_6960)))))));
i_6958++;
}
}
return @out_6928;
return default;
}, 2, "", true);
toD_32 = Fn((V _arrowThis6975, int _argc6967, V segs_6973, V F_6974, V _a6971, V _a6972, V[] _rest6968) => {
IC[] _ic6979 = _ic;
JsStrBuf s_6976 = null;
s_6976 = JsStrBuf.Local("");
{
foreach (V _k6977 in new JsIter(segs_6973)) {
V g_6978 = default;
g_6978 = _k6977;
if (SEqS(GetC(g_6978, "c", ref _ic6979[3659]), "Z")) {
s_6976.S("Z");
continue;
}
s_6976.V(GetC(g_6978, "c", ref _ic6979[3660]));
{
foreach (V _k6980 in new JsIter(GetC(g_6978, "p", ref _ic6979[3661]))) {
V p_6981 = default;
p_6981 = _k6980;
Tup q_6982 = default;
q_6982 = CallT(F_6974, V.Undef, GetI(p_6981, 0), GetI(p_6981, 1));
s_6976.N(H423(ToNum(q_6982.Get(0)))).S(" ").N(H423(ToNum(q_6982.Get(1)))).S(" ");
}
}
}
}
return ((V)(s_6976.Str));
return default;
}, 2, "", true);
smoothD_33 = Fn((V _arrowThis6990, int _argc6983, V P_6989, V _a6986, V _a6987, V _a6988, V[] _rest6984) => {
JsStrBuf s_6991 = null;
s_6991 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H423(ToNum(GetI(GetI(P_6989, 0), 0)))).S(" ").N(H423(ToNum(GetI(GetI(P_6989, 0), 1)))).End());
{
double i_6992 = 0;
i_6992 = 0D;
while (true) {
if (!((i_6992 < (ToNum(GetLen(P_6989)) - 1D)))) break;
V p0_6994 = default;
V p1_6995 = default;
V p2_6996 = default;
V p3_6997 = default;
p0_6994 = (GetIdx(P_6989, (i_6992 - 1D)) is var _t6998 && Truthy(_t6998) ? _t6998 : GetIdx(P_6989, i_6992));
p1_6995 = GetIdx(P_6989, i_6992);
p2_6996 = GetIdx(P_6989, (i_6992 + 1D));
p3_6997 = (GetIdx(P_6989, (i_6992 + 2D)) is var _t6999 && Truthy(_t6999) ? _t6999 : p2_6996);
s_6991.S(" C").N(H423(ToNum(Add(GetI(p1_6995, 0), ((V)(((ToNum(GetI(p2_6996, 0)) - ToNum(GetI(p0_6994, 0))) / 6D))))))).S(" ").N(H423(ToNum(Add(GetI(p1_6995, 1), ((V)(((ToNum(GetI(p2_6996, 1)) - ToNum(GetI(p0_6994, 1))) / 6D))))))).S(" ").N(H423((ToNum(GetI(p2_6996, 0)) - ((ToNum(GetI(p3_6997, 0)) - ToNum(GetI(p1_6995, 0))) / 6D)))).S(" ").N(H423((ToNum(GetI(p2_6996, 1)) - ((ToNum(GetI(p3_6997, 1)) - ToNum(GetI(p1_6995, 1))) / 6D)))).S(" ").N(H423(ToNum(GetI(p2_6996, 0)))).S(" ").N(H423(ToNum(GetI(p2_6996, 1))));
i_6992++;
}
}
return ((V)(s_6991.Str));
return default;
}, 1, "", true);
flat_34 = Fn((V _arrowThis7008, int _argc7000, V segs_7006, V n_7007, V _a7004, V _a7005, V[] _rest7001) => {
MC[] _mc7014 = _mc;
IC[] _ic7013 = _ic;
V @out_7009 = default;
V p_7010 = default;
@out_7009 = Arr();
p_7010 = V.Null;
{
foreach (V _k7011 in new JsIter(segs_7006)) {
V g_7012 = default;
g_7012 = _k7011;
if ((SEqS(GetC(g_7012, "c", ref _ic7013[3662]), "M") || SEqS(GetC(g_7012, "c", ref _ic7013[3663]), "L"))) {
p_7010 = GetI(GetC(g_7012, "p", ref _ic7013[3664]), 0);
PushC(@out_7009, ref _mc7014[797], p_7010);
} else {
if (SEqS(GetC(g_7012, "c", ref _ic7013[3665]), "Q")) {
V a_7015 = default;
V b_7016 = default;
{ V _t7017 = GetC(g_7012, "p", ref _ic7013[3666]);
{ V _t7018 = ListOf(_t7017);
{ V _t7019 = GetIdx(_t7018, 0D);
a_7015 = _t7019; }
{ V _t7020 = GetIdx(_t7018, 1D);
b_7016 = _t7020; }
} }
{
double i_7021 = 0;
i_7021 = 1D;
while (true) {
if (!(Le(((V)(i_7021)), n_7007))) break;
double t_7023 = 0;
double m_7024 = 0;
t_7023 = (i_7021 / ToNum(n_7007));
m_7024 = (1D - t_7023);
PushC(@out_7009, ref _mc7014[798], Arr(((V)(((((m_7024 * m_7024) * ToNum(GetI(p_7010, 0))) + (((2D * m_7024) * t_7023) * ToNum(GetI(a_7015, 0)))) + ((t_7023 * t_7023) * ToNum(GetI(b_7016, 0)))))), ((V)(((((m_7024 * m_7024) * ToNum(GetI(p_7010, 1))) + (((2D * m_7024) * t_7023) * ToNum(GetI(a_7015, 1)))) + ((t_7023 * t_7023) * ToNum(GetI(b_7016, 1))))))));
i_7021++;
}
}
p_7010 = b_7016;
} else {
if (SEqS(GetC(g_7012, "c", ref _ic7013[3667]), "C")) {
V a_7025 = default;
V b_7026 = default;
V c_7027 = default;
{ V _t7028 = GetC(g_7012, "p", ref _ic7013[3668]);
{ V _t7029 = ListOf(_t7028);
{ V _t7030 = GetIdx(_t7029, 0D);
a_7025 = _t7030; }
{ V _t7031 = GetIdx(_t7029, 1D);
b_7026 = _t7031; }
{ V _t7032 = GetIdx(_t7029, 2D);
c_7027 = _t7032; }
} }
{
double i_7033 = 0;
i_7033 = 1D;
while (true) {
if (!(Le(((V)(i_7033)), n_7007))) break;
double t_7035 = 0;
double m_7036 = 0;
t_7035 = (i_7033 / ToNum(n_7007));
m_7036 = (1D - t_7035);
PushC(@out_7009, ref _mc7014[799], Arr(((V)(((((((m_7036 * m_7036) * m_7036) * ToNum(GetI(p_7010, 0))) + ((((3D * m_7036) * m_7036) * t_7035) * ToNum(GetI(a_7025, 0)))) + ((((3D * m_7036) * t_7035) * t_7035) * ToNum(GetI(b_7026, 0)))) + (((t_7035 * t_7035) * t_7035) * ToNum(GetI(c_7027, 0)))))), ((V)(((((((m_7036 * m_7036) * m_7036) * ToNum(GetI(p_7010, 1))) + ((((3D * m_7036) * m_7036) * t_7035) * ToNum(GetI(a_7025, 1)))) + ((((3D * m_7036) * t_7035) * t_7035) * ToNum(GetI(b_7026, 1)))) + (((t_7035 * t_7035) * t_7035) * ToNum(GetI(c_7027, 1))))))));
i_7033++;
}
}
p_7010 = c_7027;
}
}
}
}
}
return @out_7009;
return default;
}, 2, "", true);
hull_35 = Fn(Natives.HullFn, 1, "hull", true);
closedD_36 = Fn((V _arrowThis7044, int _argc7037, V P_7043, V _a7040, V _a7041, V _a7042, V[] _rest7038) => {
V n_7045 = default;
JsStrBuf s_7046 = null;
n_7045 = GetLen(P_7043);
if (LtN(n_7045, 3D)) {
return ((V)(""));
}
s_7046 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H423(ToNum(GetI(GetI(P_7043, 0), 0)))).S(" ").N(H423(ToNum(GetI(GetI(P_7043, 0), 1)))).End());
{
double i_7047 = 0;
i_7047 = 0D;
while (true) {
if (!(Lt(((V)(i_7047)), n_7045))) break;
V p0_7049 = default;
V p1_7050 = default;
V p2_7051 = default;
V p3_7052 = default;
p0_7049 = GetIdx(P_7043, (ToNum(Add(((V)((i_7047 - 1D))), n_7045)) % ToNum(n_7045)));
p1_7050 = GetIdx(P_7043, i_7047);
p2_7051 = GetIdx(P_7043, ((i_7047 + 1D) % ToNum(n_7045)));
p3_7052 = GetIdx(P_7043, ((i_7047 + 2D) % ToNum(n_7045)));
s_7046.S(" C").N(H423(ToNum(Add(GetI(p1_7050, 0), ((V)(((ToNum(GetI(p2_7051, 0)) - ToNum(GetI(p0_7049, 0))) / 6D))))))).S(" ").N(H423(ToNum(Add(GetI(p1_7050, 1), ((V)(((ToNum(GetI(p2_7051, 1)) - ToNum(GetI(p0_7049, 1))) / 6D))))))).S(" ").N(H423((ToNum(GetI(p2_7051, 0)) - ((ToNum(GetI(p3_7052, 0)) - ToNum(GetI(p1_7050, 0))) / 6D)))).S(" ").N(H423((ToNum(GetI(p2_7051, 1)) - ((ToNum(GetI(p3_7052, 1)) - ToNum(GetI(p1_7050, 1))) / 6D)))).S(" ").N(H423(ToNum(GetI(p2_7051, 0)))).S(" ").N(H423(ToNum(GetI(p2_7051, 1))));
i_7047++;
}
}
return ((V)(string.Concat(s_7046.Str, "Z")));
return default;
}, 1, "", true);
ellAx_37 = Fn((V _arrowThis7062, int _argc7053, V cx_7059, V cy_7060, V A_7061, V _a7058, V[] _rest7054) => {
double a_7063 = 0;
double b_7064 = 0;
double c_7065 = 0;
double tr_7066 = 0;
double df_7067 = 0;
a_7063 = 0D;
b_7064 = 0D;
c_7065 = 0D;
{
foreach (V _k7068 in new JsIter(A_7061)) {
V v_7069 = default;
v_7069 = _k7068;
a_7063 = (a_7063 + (ToNum(GetI(v_7069, 0)) * ToNum(GetI(v_7069, 0))));
b_7064 = (b_7064 + (ToNum(GetI(v_7069, 0)) * ToNum(GetI(v_7069, 1))));
c_7065 = (c_7065 + (ToNum(GetI(v_7069, 1)) * ToNum(GetI(v_7069, 1))));
}
}
tr_7066 = ((a_7063 + c_7065) / 2D);
df_7067 = System.Math.Sqrt(Max(0D, ((((a_7063 - c_7065) * (a_7063 - c_7065)) / 4D) + (b_7064 * b_7064))));
return Call(ellS_27, V.Undef, cx_7059, cy_7060, ((V)(System.Math.Sqrt((tr_7066 + df_7067)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_7066 - df_7067))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_7064), (a_7063 - c_7065))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
ellAx1_38 = Fn((V _arrowThis7079, int _argc7070, V cx_7076, V cy_7077, V A_7078, V _a7075, V[] _rest7071) => {
double a_7080 = 0;
double b_7081 = 0;
double c_7082 = 0;
double tr_7083 = 0;
double df_7084 = 0;
a_7080 = 0D;
b_7081 = 0D;
c_7082 = 0D;
{
double i_7085 = 0;
i_7085 = 0D;
while (true) {
if (!(Lt(((V)(i_7085)), GetLen(A_7078)))) break;
V v_7087 = default;
v_7087 = GetIdx(A_7078, i_7085);
a_7080 = (a_7080 + (ToNum(GetI(v_7087, 0)) * ToNum(GetI(v_7087, 0))));
b_7081 = (b_7081 + (ToNum(GetI(v_7087, 0)) * ToNum(GetI(v_7087, 1))));
c_7082 = (c_7082 + (ToNum(GetI(v_7087, 1)) * ToNum(GetI(v_7087, 1))));
i_7085++;
}
}
tr_7083 = ((a_7080 + c_7082) / 2D);
df_7084 = System.Math.Sqrt(Max(0D, ((((a_7080 - c_7082) * (a_7080 - c_7082)) / 4D) + (b_7081 * b_7081))));
return Call(ellS1_29, V.Undef, cx_7076, cy_7077, ((V)(System.Math.Sqrt((tr_7083 + df_7084)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_7083 - df_7084))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_7081), (a_7080 - c_7082))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
earSec_39 = Fn((V _arrowThis7096, int _argc7088, V e_7094, V poly_7095, V _a7092, V _a7093, V[] _rest7089) => {
MC[] _mc7124 = _mc;
IC[] _ic7108 = _ic;
V px_7097 = default;
V py_7098 = default;
V ux_7099 = default;
V uy_7100 = default;
double nx_7101 = 0;
V ny_7102 = default;
V A_7103 = default;
V amax_7104 = default;
double amin_7105 = 0;
V secs_7106 = default;
{ V _t7107 = GetC(e_7094, "pivot", ref _ic7108[3669]);
{ V _t7109 = ListOf(_t7107);
{ V _t7110 = GetIdx(_t7109, 0D);
px_7097 = _t7110; }
{ V _t7111 = GetIdx(_t7109, 1D);
py_7098 = _t7111; }
} }
ux_7099 = GetC(e_7094, "ux", ref _ic7108[3670]);
uy_7100 = GetC(e_7094, "uy", ref _ic7108[3671]);
nx_7101 = (-ToNum(uy_7100));
ny_7102 = ux_7099;
A_7103 = InvokeC(poly_7095, "map", ref _mc7124[800], FnTup((V _arrowThis7123, int _argc7112, V _a7114, V _a7115, V _a7116, V _a7117, V[] _rest7113) => {
V x_7120 = default;
V y_7122 = default;
{ V _t7118 = ListOf(_a7114);
{ V _t7119 = GetIdx(_t7118, 0D);
x_7120 = _t7119; }
{ V _t7121 = GetIdx(_t7118, 1D);
y_7122 = _t7121; }
}
return new Tup(((V)((((ToNum(x_7120) - ToNum(px_7097)) * ToNum(ux_7099)) + ((ToNum(y_7122) - ToNum(py_7098)) * ToNum(uy_7100))))), ((V)((((ToNum(x_7120) - ToNum(px_7097)) * nx_7101) + ((ToNum(y_7122) - ToNum(py_7098)) * ToNum(ny_7102))))));
}, 1, "", true));
amax_7104 = InvokeSpread(GV("Math", ref _ic7108[3672]), "max", new ArrBuilder().Spread(InvokeC(A_7103, "map", ref _mc7124[801], Fn((V _arrowThis7132, int _argc7125, V a_7131, V _a7128, V _a7129, V _a7130, V[] _rest7126) => {
return GetI(a_7131, 0);
}, 1, "", true))).V);
amin_7105 = Max(ToNum(InvokeSpread(GV("Math", ref _ic7108[3673]), "min", new ArrBuilder().Spread(InvokeC(A_7103, "map", ref _mc7124[802], Fn((V _arrowThis7140, int _argc7133, V a_7139, V _a7136, V _a7137, V _a7138, V[] _rest7134) => {
return GetI(a_7139, 0);
}, 1, "", true))).V)), (-4D));
secs_7106 = Arr();
{
double i_7141 = 0;
i_7141 = 0D;
while (true) {
if (!((i_7141 <= 13D))) break;
double a_7143 = 0;
double lo_7144 = 0;
double hi_7145 = 0;
double hw_7146 = 0;
double tc_7147 = 0;
double s_7148 = 0;
a_7143 = (amin_7105 + ((((ToNum(amax_7104) - amin_7105) - 0.5) * i_7141) / 13D));
lo_7144 = 1000000000D;
hi_7145 = (-1000000000D);
{
double j_7149 = 0;
j_7149 = 0D;
while (true) {
if (!(Lt(((V)(j_7149)), GetLen(A_7103)))) break;
V p_7151 = default;
V q_7152 = default;
p_7151 = GetIdx(A_7103, j_7149);
q_7152 = GetIdx(A_7103, ((j_7149 + 1D) % ToNum(GetLen(A_7103))));
if (((((ToNum(GetI(p_7151, 0)) - a_7143) * (ToNum(GetI(q_7152, 0)) - a_7143)) <= 0D) && !SEq(GetI(p_7151, 0), GetI(q_7152, 0)))) {
V t_7153 = default;
t_7153 = Add(GetI(p_7151, 1), ((V)((((ToNum(GetI(q_7152, 1)) - ToNum(GetI(p_7151, 1))) * (a_7143 - ToNum(GetI(p_7151, 0)))) / (ToNum(GetI(q_7152, 0)) - ToNum(GetI(p_7151, 0)))))));
lo_7144 = Min(lo_7144, ToNum(t_7153));
hi_7145 = Max(hi_7145, ToNum(t_7153));
}
j_7149++;
}
}
if ((lo_7144 > hi_7145)) {
goto _cont7142;
}
hw_7146 = Max(0.8, ((hi_7145 - lo_7144) / 2D));
tc_7147 = ((hi_7145 + lo_7144) / 2D);
s_7148 = H419((a_7143 / ToNum(amax_7104)), 0D, 1D);
PushC(secs_7106, ref _mc7124[803], Lit(ref _sh[192], _ln[192], ((V)(s_7148)), Add(Add(px_7097, ((V)((a_7143 * ToNum(ux_7099))))), ((V)((tc_7147 * nx_7101)))), Add(Add(py_7098, ((V)((a_7143 * ToNum(uy_7100))))), ((V)((tc_7147 * ToNum(ny_7102))))), ((V)(hw_7146)), ((V)(Max(0.8, ((hw_7146 * 0.55) * (0.3 + (0.7 * H417(((s_7148 - 0.1) / 0.4))))))))));
_cont7142: ;
i_7141++;
}
}
return Lit(ref _sh[193], _ln[193], secs_7106, amax_7104, ((V)(nx_7101)), ny_7102);
return default;
}, 2, "", true);
mk_40 = Fn((V _arrowThis7163, int _argc7154, V tag_7160, V at_7161, V par_7162, V _a7159, V[] _rest7155) => {
MC[] _mc7166 = _mc;
IC[] _ic7165 = _ic;
V e_7164 = default;
e_7164 = InvokeC(GV("document", ref _ic7165[3674]), "createElementNS", ref _mc7166[804], NS_10, tag_7160);
{
foreach (V _k7167 in ForInKeys(at_7161)) {
V k_7168 = default;
k_7168 = _k7167;
InvokeC(e_7164, "setAttribute", ref _mc7166[805], k_7168, GetK(at_7161, k_7168));
}
}
if (Truthy(par_7162)) {
InvokeC(par_7162, "appendChild", ref _mc7166[806], e_7164);
}
return e_7164;
return default;
}, 3, "", true);
star4_41 = Fn((V _arrowThis7178, int _argc7169, V x_7175, V y_7176, V r_7177, V _a7174, V[] _rest7170) => {
return ((V)(JsStrBuf.Begin().S("M").N(H423(ToNum(x_7175))).S(" ").N(H423((ToNum(y_7176) - ToNum(r_7177)))).S(" Q").N(H423(ToNum(x_7175))).S(" ").N(H423(ToNum(y_7176))).S(" ").N(H423(ToNum(Add(x_7175, r_7177)))).S(" ").N(H423(ToNum(y_7176))).S(" Q").N(H423(ToNum(x_7175))).S(" ").N(H423(ToNum(y_7176))).S(" ").N(H423(ToNum(x_7175))).S(" ").N(H423(ToNum(Add(y_7176, r_7177)))).S(" Q").N(H423(ToNum(x_7175))).S(" ").N(H423(ToNum(y_7176))).S(" ").N(H423((ToNum(x_7175) - ToNum(r_7177)))).S(" ").N(H423(ToNum(y_7176))).S(" Q").N(H423(ToNum(x_7175))).S(" ").N(H423(ToNum(y_7176))).S(" ").N(H423(ToNum(x_7175))).S(" ").N(H423((ToNum(y_7176) - ToNum(r_7177)))).S("Z").End()));
}, 3, "", true);
DEFS_42 = Lit(ref _sh[200], _ln[200], Lit(ref _sh[199], _ln[199], ((V)(95.5)), ((V)(17D)), Arr(((V)(50D)), ((V)(46D)), ((V)(29D))), Arr(((V)(50D)), ((V)(73D))), Lit(ref _sh[194], _ln[194], ((V)("#e59a58")), ((V)("#ffb8c6")), ((V)("#ffb3c1")), ((V)("#fff1e2")), ((V)("#e8798f")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("#a86a3a")), ((V)("#e08e48")), ((V)("#f0aa6a")), Arr(((V)("#ffe4c0")), ((V)("#f8b77a")), ((V)("#d98a4a")))), Arr(((V)(50D)), ((V)(78D)), ((V)(22D)), ((V)(13D))), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Lit(ref _sh[195], _ln[195], ((V)((-1D))), Arr(((V)(34D)), ((V)(30D))), Arr(((V)(26D)), ((V)(9D))), ((V)("M22 36 Q20 8 30 10 Q38 14 46 24 Z")), ((V)("M28 28 Q28 16 32 16 Q36 18 40 24 Z"))), Lit(ref _sh[196], _ln[196], ((V)(1D)), Arr(((V)(66D)), ((V)(30D))), Arr(((V)(74D)), ((V)(9D))), ((V)("M78 36 Q80 8 70 10 Q62 14 54 24 Z")), ((V)("M72 28 Q72 16 68 16 Q64 18 60 24 Z")))), Arr(Lit(ref _sh[197], _ln[197], ((V)((-1D))), Arr(((V)(30.6)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)(20D))), Arr(((V)(33.2)), ((V)(68.6)))), Lit(ref _sh[198], _ln[198], ((V)(1D)), Arr(((V)(69.4)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)((-20D)))), Arr(((V)(66.8)), ((V)(68.6))))), Arr(Arr(((V)(52D)), ((V)(86D))), Arr(((V)(74D)), ((V)(92D))), Arr(((V)(92D)), ((V)(82D))), Arr(((V)(88D)), ((V)(66D)))), Arr(Arr(((V)(38D)), ((V)(47D))), Arr(((V)(62D)), ((V)(47D)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(81D)), ((V)((-18D)))), Arr(((V)(51D)), ((V)(90D)), ((V)((-35D)))), Arr(((V)(80D)), ((V)(94D)), ((V)((-36D)))), Arr(((V)(90D)), ((V)(71D)), ((V)((-26D))))), ((V)(4.6)), (true ? V.True : V.False), ((V)(13D)), ((V)((-20D))), (true ? V.True : V.False), (true ? V.True : V.False), ((V)(4D)), Arr(((V)("M36 55 Q27 52.5 18 52")), ((V)("M36 58 Q27 58.5 18 60")), ((V)("M64 55 Q73 52.5 82 52")), ((V)("M64 58 Q73 58.5 82 60"))), ((V)("M44 18 L45 24 M56 18 L55 24")), ((V)("M43 21 L44 28 M50 19 L50 27 M57 21 L56 28"))));
SetC(DEFS_42, "biscuit", NewObj(33).Put("G", ((V)(95.5))).Put("top", ((V)(16D))).Put("head", Arr(((V)(50D)), ((V)(44D)), ((V)(28D)))).Put("neck", Arr(((V)(50D)), ((V)(71D)))).Put("c", Lit(ref _sh[201], _ln[201], ((V)("#e8a45a")), ((V)("#e2a056")), ((V)("#7a4a2a")), ((V)("#c98a50")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#efae62")), Arr(((V)("#ffe2b8")), ((V)("#f2b56c")), ((V)("#d48a3e"))), Arr(((V)("#c98a50")), ((V)("#a8693a")), ((V)("#7c4724"))), ((V)("#ffe2b8")))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("#fff3e0")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[202], _ln[202], ((V)((-1D))), (true ? V.True : V.False), Arr(((V)(19D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)(14D))), Arr(((V)(27D)), ((V)(30D))), Arr(((V)(15D)), ((V)(58D))), ((V)("M28 26 Q14 22 10 36 Q8 52 18 60 Q24 62 26 54 Q26 40 32 32Z"))), Lit(ref _sh[203], _ln[203], ((V)(1D)), (true ? V.True : V.False), Arr(((V)(81D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)((-14D)))), Arr(((V)(73D)), ((V)(30D))), Arr(((V)(85D)), ((V)(58D))), ((V)("M72 26 Q86 22 90 36 Q92 52 82 60 Q76 62 74 54 Q74 40 68 32Z"))))).Put("arms", Arr(Lit(ref _sh[204], _ln[204], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[205], _ln[205], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("tailW", ((V)(6D))).Put("tailRoot", Arr(Arr(((V)(62D)), ((V)(86D))), Arr(((V)(67D)), ((V)(83D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51D)), ((V)(79D)), ((V)((-31D)))), Arr(((V)(60D)), ((V)(74D)), ((V)((-34D)))), Arr(((V)(71D)), ((V)(62D)), ((V)((-27D)))))).Put("tailWag", ((V)(1.7))).Put("tailK", ((V)(8D))).Put("tailTaper", Arr(((V)(0.86)), ((V)(0.36)))).Put("tailShade", ((V)("#c9873f"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("faceExtra", Arr(Lit(ref _sh[206], _ln[206], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[207], _ln[207], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)("M44 22 Q50 18 56 22"))).Put("collar", Lit(ref _sh[209], _ln[209], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#ff6f86")), Lit(ref _sh[208], _ln[208], ((V)(64D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#c8445d")), ((V)("#ff9cb0"))))).Put("tag", Lit(ref _sh[210], _ln[210], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#ffd84a")))).V, ref _ic6545[3675]);
SetC(DEFS_42, "waffles", NewObj(34).Put("G", ((V)(95.5))).Put("top", ((V)(15D))).Put("head", Arr(((V)(50D)), ((V)(46D)), ((V)(30D)), ((V)(26.5)))).Put("neck", Arr(((V)(50D)), ((V)(72D)))).Put("c", Lit(ref _sh[211], _ln[211], ((V)("#e8953e")), ((V)("#e0903c")), ((V)("#fff1de")), ((V)("#ffd29a")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#eda052")), Arr(((V)("#ffd29a")), ((V)("#e8953e")), ((V)("#b86424"))), ((V)("#ffd29a")))).Put("grads", Lit(ref _sh[212], _ln[212], Arr(Arr(((V)("0")), ((V)("#fffaf2"))), Arr(((V)("0.6")), ((V)("#fff1de"))), Arr(((V)("1")), ((V)("#f0d9b8")))))).Put("headD", ((V)("M50 20 Q57.38 14.9 61.86 21.98 Q71 19.63 71.92 27.62 Q81.44 28.38 78.64 36.05 Q87.08 39.81 81 46 Q87.08 52.19 78.64 55.95 Q81.44 63.62 71.92 64.38 Q71 72.37 61.86 70.02 Q57.38 77.1 50 72 Q42.62 77.1 38.14 70.02 Q29 72.37 28.08 64.38 Q18.56 63.62 21.36 55.95 Q12.92 52.19 19 46 Q12.92 39.81 21.36 36.05 Q18.56 28.38 28.08 27.62 Q29 19.63 38.14 21.98 Q42.62 14.9 50 20Z"))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("url(#wcr)")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[213], _ln[213], ((V)((-1D))), Arr(((V)(33D)), ((V)(34D))), Arr(((V)(28D)), ((V)(7D))), ((V)("M24 40 Q18 14 28 6 Q40 14 42 34Z"))), Lit(ref _sh[214], _ln[214], ((V)(1D)), Arr(((V)(67D)), ((V)(34D))), Arr(((V)(72D)), ((V)(7D))), ((V)("M76 40 Q82 14 72 6 Q60 14 58 34Z"))))).Put("arms", Arr(Lit(ref _sh[215], _ln[215], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[216], _ln[216], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(50D)), ((V)(79D)), ((V)((-22.5)))), Arr(((V)(51D)), ((V)(77D)), ((V)((-25.5)))), Arr(((V)(52.5)), ((V)(74D)), ((V)((-26.5)))))).Put("tailWag", ((V)(1.9))).Put("tailK", ((V)(8.5))).Put("tailTaper", Arr(((V)(0.92)), ((V)(0.78)))).Put("tailShade", ((V)("#b86424"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("tufts", Arr(Lit(ref _sh[217], _ln[217], Arr(((V)(26D)), ((V)(58D))), ((V)("M26 49 Q29.06 46.57 30.5 50.21 Q34.37 49.63 33.79 53.5 Q37.43 54.94 35 58 Q37.43 61.06 33.79 62.5 Q34.37 66.37 30.5 65.79 Q29.06 69.43 26 67 Q22.94 69.43 21.5 65.79 Q17.63 66.37 18.21 62.5 Q14.57 61.06 17 58 Q14.57 54.94 18.21 53.5 Q17.63 49.63 21.5 50.21 Q22.94 46.57 26 49Z"))), Lit(ref _sh[218], _ln[218], Arr(((V)(74D)), ((V)(58D))), ((V)("M74 49 Q77.06 46.57 78.5 50.21 Q82.37 49.63 81.79 53.5 Q85.43 54.94 83 58 Q85.43 61.06 81.79 62.5 Q82.37 66.37 78.5 65.79 Q77.06 69.43 74 67 Q70.94 69.43 69.5 65.79 Q65.63 66.37 66.21 62.5 Q62.57 61.06 65 58 Q62.57 54.94 66.21 53.5 Q65.63 49.63 69.5 50.21 Q70.94 46.57 74 49Z"))))).Put("faceExtra", Arr(Lit(ref _sh[219], _ln[219], ((V)("M50 30 Q54.77 28.38 57 30.8 Q63.02 30.42 62.12 33 Q67.79 33.96 64 36 Q67.79 38.04 62.12 39 Q63.02 41.58 57 41.2 Q54.77 43.62 50 42 Q45.23 43.62 43 41.2 Q36.98 41.58 37.88 39 Q32.21 38.04 36 36 Q32.21 33.96 37.88 33 Q36.98 30.42 43 30.8 Q45.23 28.38 50 30Z")), ((V)("url(#wcr)")), ((V)(0.85))), Lit(ref _sh[220], _ln[220], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[221], _ln[221], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))), Lit(ref _sh[222], _ln[222], ((V)("M47.5 61 Q50 67 52.5 61Z")), ((V)("#ff7f96"))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)(""))).Put("collar", Lit(ref _sh[224], _ln[224], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#b86424")), Lit(ref _sh[223], _ln[223], ((V)(66D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#7e3f12")), ((V)("#d9894a")), ((V)("#f2c48c"))))).Put("tag", Lit(ref _sh[225], _ln[225], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#fff8ee")), Arr(((V)("#ffffff")), ((V)("#efece6")), ((V)("#b3ada2")), ((V)("#8a8478"))))).V, ref _ic6545[3676]);
SetC(DEFS_42, "truffle", Lit(ref _sh[235], _ln[235], ((V)(95.5)), ((V)(21D)), Arr(((V)(50D)), ((V)(47D)), ((V)(30D)), ((V)(26D))), Arr(((V)(50D)), ((V)(72D))), Lit(ref _sh[226], _ln[226], ((V)("#f095ad")), ((V)("#f4a3b8")), ((V)("#d9718f")), ((V)("#f59ab2")), ((V)("#ff9fb6")), ((V)("#b8506e")), ((V)("#ff7f9a")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#ffb3c6")), Arr(((V)("#ffe6ec")), ((V)("#ffb8c8")), ((V)("#ee8aa6")))), Lit(ref _sh[227], _ln[227], Arr(Arr(((V)("0")), ((V)("#fff6f8"))), Arr(((V)("0.6")), ((V)("#ffe2ea"))), Arr(((V)("1")), ((V)("#f7c3d1"))))), Arr(((V)(50D)), ((V)(77D)), ((V)(23D)), ((V)(15.5))), Arr(((V)(50D)), ((V)(80D)), ((V)(14D)), ((V)(10D)), ((V)("url(#pcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Arr(((V)(0D)), ((V)(3.2)), ((V)(5.6)), ((V)(1.6)))), Arr(Lit(ref _sh[228], _ln[228], ((V)((-1D))), Arr(((V)(32D)), ((V)(30D))), Arr(((V)(27D)), ((V)(13.5))), ((V)("M25 33 Q16 16 28 13 Q38 16 39 27 Z")), ((V)("M27 28 Q22 18 29 17 Q35 19 35 26 Z"))), Lit(ref _sh[229], _ln[229], ((V)(1D)), Arr(((V)(68D)), ((V)(30D))), Arr(((V)(73D)), ((V)(13.5))), ((V)("M75 33 Q84 16 72 13 Q62 16 61 27 Z")), ((V)("M73 28 Q78 18 71 17 Q65 19 65 26 Z")))), Arr(Lit(ref _sh[230], _ln[230], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[231], _ln[231], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3))))), Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D)))), Arr(Arr(((V)(37D)), ((V)(43.5))), Arr(((V)(63D)), ((V)(43.5)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51.5)), ((V)(79D)), ((V)((-24D)))), Arr(((V)(58D)), ((V)(77D)), ((V)((-28D)))), Arr(((V)(66D)), ((V)(76D)), ((V)((-27D)))), Arr(((V)(73D)), ((V)(75D)), ((V)((-24D)))), Arr(((V)(78D)), ((V)(72D)), ((V)((-21D)))), Arr(((V)(79.5)), ((V)(68.5)), ((V)((-19.5)))), Arr(((V)(77D)), ((V)(66.5)), ((V)((-19.5)))), Arr(((V)(74.5)), ((V)(68D)), ((V)((-20.5)))), Arr(((V)(75.5)), ((V)(71D)), ((V)((-21.5)))), Arr(((V)(78D)), ((V)(71.5)), ((V)((-21D))))), ((V)(1.3)), ((V)(2.1)), Arr(((V)(1D)), ((V)(0.78))), ((V)("#d9718f")), Arr(((V)(50D)), ((V)(56D)), ((V)(10D)), ((V)(7D))), V.Null, Arr(((V)(50D)), ((V)(64.6)), ((V)(4.6))), Arr(Arr(((V)(27D)), ((V)(54D))), Arr(((V)(73D)), ((V)(54D)))), Arr(Lit(ref _sh[232], _ln[232], ((V)("M44.60 56.00 C44.60 54.62 45.36 53.50 46.30 53.50 C47.24 53.50 48.00 54.62 48.00 56.00 C48.00 57.38 47.24 58.50 46.30 58.50 C45.36 58.50 44.60 57.38 44.60 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[233], _ln[233], ((V)("M52.00 56.00 C52.00 54.62 52.76 53.50 53.70 53.50 C54.64 53.50 55.40 54.62 55.40 56.00 C55.40 57.38 54.64 58.50 53.70 58.50 C52.76 58.50 52.00 57.38 52.00 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[234], _ln[234], ((V)("M44.50 52.60 C44.50 51.99 45.84 51.50 47.50 51.50 C49.16 51.50 50.50 51.99 50.50 52.60 C50.50 53.21 49.16 53.70 47.50 53.70 C45.84 53.70 44.50 53.21 44.50 52.60Z")), ((V)("#ffffff")), ((V)(0.45)))), Arr(), ((V)("")), ((V)(""))), ref _ic6545[3677]);
SetC(DEFS_42, "ribbit", Lit(ref _sh[248], _ln[248], ((V)(95.5)), ((V)(19D)), Arr(((V)(50D)), ((V)(46D)), ((V)(34D)), ((V)(27D))), Arr(((V)(50D)), ((V)(70D))), Lit(ref _sh[236], _ln[236], ((V)("#b9e88e")), ((V)("#9fdb66")), ((V)("#fff2b8")), ((V)("#3f7a26")), ((V)("#ff4f86")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#9fdb66")), Arr(((V)("#ecffc6")), ((V)("#9fdb66")), ((V)("#5fa63a")))), Lit(ref _sh[237], _ln[237], Arr(Arr(((V)("0")), ((V)("#fffbe2"))), Arr(((V)("0.6")), ((V)("#fff2b8"))), Arr(((V)("1")), ((V)("#f2dc8c"))))), Arr(((V)(50D)), ((V)(78D)), ((V)(23D)), ((V)(15D))), Arr(((V)(50D)), ((V)(81D)), ((V)(15D)), ((V)(10D)), ((V)("url(#fcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(34D)), ((V)(90D))), Arr(((V)(66D)), ((V)(90D)))), Arr(((V)(10.5)), ((V)(5D)), ((V)(8D))), Arr(Arr(((V)((-5D))), ((V)(3.2)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(0D)), ((V)(4D)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(5D)), ((V)(3.2)), ((V)(2.3)), ((V)(2.1)))), Arr(Lit(ref _sh[238], _ln[238], Arr(((V)(33D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M21.00 31.00 C21.00 24.37 26.37 19.00 33.00 19.00 C39.63 19.00 45.00 24.37 45.00 31.00 C45.00 37.63 39.63 43.00 33.00 43.00 C26.37 43.00 21.00 37.63 21.00 31.00Z")), ((V)("url(#g)"))), Lit(ref _sh[239], _ln[239], Arr(((V)(67D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M55.00 31.00 C55.00 24.37 60.37 19.00 67.00 19.00 C73.63 19.00 79.00 24.37 79.00 31.00 C79.00 37.63 73.63 43.00 67.00 43.00 C60.37 43.00 55.00 37.63 55.00 31.00Z")), ((V)("url(#g)")))), (true ? V.True : V.False), Arr(), Arr(Lit(ref _sh[240], _ln[240], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)(15D))), Arr(((V)(33.1)), ((V)(69.5)))), Lit(ref _sh[241], _ln[241], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(66.9)), ((V)(69.5))))), Arr(Arr(((V)(33.5)), ((V)(32D))), Arr(((V)(66.5)), ((V)(32D)))), ((V)(5.6)), V.Null, V.Null, Arr(((V)(50D)), ((V)(52.4)), ((V)(3.8))), Arr(Arr(((V)(26D)), ((V)(56D))), Arr(((V)(74D)), ((V)(56D)))), Arr(Lit(ref _sh[242], _ln[242], ((V)("M41.80 37.00 C41.80 35.78 42.78 34.80 44.00 34.80 C45.22 34.80 46.20 35.78 46.20 37.00 C46.20 38.22 45.22 39.20 44.00 39.20 C42.78 39.20 41.80 38.22 41.80 37.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[243], _ln[243], ((V)("M55.40 38.50 C55.40 37.62 56.12 36.90 57.00 36.90 C57.88 36.90 58.60 37.62 58.60 38.50 C58.60 39.38 57.88 40.10 57.00 40.10 C56.12 40.10 55.40 39.38 55.40 38.50Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[244], _ln[244], ((V)("M21.20 48.00 C21.20 47.01 22.01 46.20 23.00 46.20 C23.99 46.20 24.80 47.01 24.80 48.00 C24.80 48.99 23.99 49.80 23.00 49.80 C22.01 49.80 21.20 48.99 21.20 48.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[245], _ln[245], ((V)("M75.00 47.00 C75.00 45.90 75.90 45.00 77.00 45.00 C78.10 45.00 79.00 45.90 79.00 47.00 C79.00 48.10 78.10 49.00 77.00 49.00 C75.90 49.00 75.00 48.10 75.00 47.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[246], _ln[246], ((V)("M45.60 47.00 C45.60 46.50 46.00 46.10 46.50 46.10 C47.00 46.10 47.40 46.50 47.40 47.00 C47.40 47.50 47.00 47.90 46.50 47.90 C46.00 47.90 45.60 47.50 45.60 47.00Z")), ((V)("#3f7a26"))), Lit(ref _sh[247], _ln[247], ((V)("M52.60 47.00 C52.60 46.50 53.00 46.10 53.50 46.10 C54.00 46.10 54.40 46.50 54.40 47.00 C54.40 47.50 54.00 47.90 53.50 47.90 C53.00 47.90 52.60 47.50 52.60 47.00Z")), ((V)("#3f7a26")))), Arr(), ((V)("")), ((V)(""))), ref _ic6545[3678]);
REST_43 = NewObj(55).Put("sblur", ((V)(0D))).Put("x", ((V)(0D))).Put("lift", ((V)(0D))).Put("tilt", ((V)(0D))).Put("sq", ((V)(0D))).Put("lean", ((V)(0D))).Put("bend", ((V)(0D))).Put("spin", ((V)(0D))).Put("turn", ((V)(0D))).Put("hyaw", ((V)(0D))).Put("twist", ((V)(0D))).Put("pitch", ((V)(0D))).Put("htilt", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("earL", ((V)(0D))).Put("earR", ((V)(0D))).Put("wag", ((V)(0D))).Put("curl", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).Put("close", ((V)(0D))).Put("sl", ((V)(0D))).Put("winkL", ((V)(0D))).Put("winkR", ((V)(0D))).Put("hap", ((V)(0D))).Put("wide", ((V)(0D))).Put("smile", ((V)(0D))).Put("open", ((V)(0D))).Put("mw", ((V)(1D))).Put("frown", ((V)(0D))).Put("blush", ((V)(0D))).Put("hLx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hLz", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hRy", ((V)(0D))).Put("hRz", ((V)(0D))).Put("puff", ((V)(0D))).Put("tongue", ((V)(0D))).Put("sqz", ((V)(0D))).Put("cross", ((V)(0D))).Put("teary", ((V)(0D))).Put("red", ((V)(0D))).Put("green", ((V)(0D))).Put("sit", ((V)(0D))).Put("bristle", ((V)(0D))).Put("dbb", ((V)(0D))).Put("dbh", ((V)(0D))).Put("dbs", ((V)(0D))).Put("wsk", ((V)(0D))).Put("prs", ((V)(0D))).Put("noArm", ((V)(0D))).V;
AR_44 = Fn((V _arrowThis7186, int _argc7179, V K_7185, V _a7182, V _a7183, V _a7184, V[] _rest7180) => {
return Lit(ref _sh[249], _ln[249], K_7185, K_7185);
}, 1, "", true);
ER_45 = Fn((V _arrowThis7194, int _argc7187, V K_7193, V _a7190, V _a7191, V _a7192, V[] _rest7188) => {
return Lit(ref _sh[250], _ln[250], K_7193, K_7193);
}, 1, "", true);
STATES_46 = Lit(ref _sh[261], _ln[261], Lit(ref _sh[252], _ln[252], ((V)(8400D)), (true ? V.True : V.False), Lit(ref _sh[251], _ln[251], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(4200D)), ((V)(0.012)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(0.9)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.9))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(1.4)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-1.4))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(9D)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-9D))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(5200D)), ((V)(0D))), Arr(((V)(5280D)), ((V)((-9D))), ((V)("o"))), Arr(((V)(5420D)), ((V)(4D)), ((V)("io"))), Arr(((V)(5600D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[254], _ln[254], ((V)(6590D)), ((V)(0.4)), ((V)(0D)), Arr(Arr(((V)(1080D)), ((V)("blink"))), Arr(((V)(3740D)), ((V)("blink"))), Arr(((V)(5350D)), ((V)("blink")))), Lit(ref _sh[253], _ln[253], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)((-0.85))), ((V)("o"))), Arr(((V)(420D)), ((V)((-0.85))), ((V)("l"))), Arr(((V)(580D)), ((V)(0.85)), ((V)("o"))), Arr(((V)(880D)), ((V)(0.85)), ((V)("l"))), Arr(((V)(1080D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1780D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1940D)), ((V)((-0.8))), ((V)("o"))), Arr(((V)(2240D)), ((V)((-0.8))), ((V)("l"))), Arr(((V)(3740D)), ((V)(0.8)), ((V)("io"))), Arr(((V)(3990D)), ((V)(0.8)), ((V)("l"))), Arr(((V)(4190D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1780D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1940D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(2240D)), ((V)((-0.6))), ((V)("l"))), Arr(((V)(3740D)), ((V)((-0.55))), ((V)("io"))), Arr(((V)(3990D)), ((V)((-0.55))), ((V)("l"))), Arr(((V)(4190D)), ((V)(0.8)), ((V)("io"))), Arr(((V)(4890D)), ((V)(0.8)), ((V)("l"))), Arr(((V)(5090D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)(9D)), ((V)("io"))), Arr(((V)(1880D)), ((V)(9D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5350D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(5850D)), ((V)((-8D))), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(1880D)), ((V)((-6D))), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4050D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4500D)), ((V)(3D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(3D)), ((V)("l"))), Arr(((V)(5350D)), ((V)(4D)), ((V)("io"))), Arr(((V)(5850D)), ((V)(4D)), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)(4D)), ((V)("io"))), Arr(((V)(1880D)), ((V)(4D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4050D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4500D)), ((V)(3D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(3D)), ((V)("l"))), Arr(((V)(5350D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(5850D)), ((V)((-6D))), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1880D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2300D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(3050D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3800D)), ((V)(0.5)), ((V)("o"))), Arr(((V)(4050D)), ((V)(0.5)), ((V)("l"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1880D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0.06)), ((V)("io"))), Arr(((V)(3050D)), ((V)(0.12)), ((V)("i"))), Arr(((V)(3800D)), ((V)(0.06)), ((V)("o"))), Arr(((V)(4050D)), ((V)(0.06)), ((V)("l"))), Arr(((V)(4500D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(4950D)), ((V)((-0.2))), ((V)("l"))), Arr(((V)(5350D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(4950D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5350D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0.6)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-0.22))), ((V)("io"))), Arr(((V)(4000D)), ((V)(0.22)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(4000D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)(10D)), ((V)("io"))), Arr(((V)(4000D)), ((V)((-10D))), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1150D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1550D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(1950D)), ((V)(1.5)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-3.3))), ((V)("io"))), Arr(((V)(4000D)), ((V)(3.3)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(5000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5450D)), ((V)((-1.5))), ((V)("io"))), Arr(((V)(5950D)), ((V)((-1.5))), ((V)("l"))), Arr(((V)(6350D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2560D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(4060D)), ((V)(2D)), ((V)("io"))), Arr(((V)(4660D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2560D)), ((V)(2D)), ((V)("io"))), Arr(((V)(4060D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(4660D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2060D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(4000D)), ((V)(6D)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2060D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)(6D)), ((V)("io"))), Arr(((V)(4000D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(4100D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4550D)), ((V)(0.025)), ((V)("io"))), Arr(((V)(5000D)), ((V)(0.025)), ((V)("l"))), Arr(((V)(5400D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[255], _ln[255], ((V)(5400D)), ((V)(1800D)), NewObj(8).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)((-0.05))), ((V)("o"))), Arr(((V)(480D)), ((V)(0.38)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.4)), ((V)("l"))), Arr(((V)(1030D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(1180D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(1340D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(1520D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.85)), ((V)("o"))), Arr(((V)(920D)), ((V)(0.85))), Arr(((V)(1040D)), ((V)(0D)), ((V)("o"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(1D)), ((V)("o"))), Arr(((V)(1500D)), ((V)(1D))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0.45)), ((V)("o"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(980D)), ((V)(0D))), Arr(((V)(1110D)), ((V)(3.5)), ((V)("o"))), Arr(((V)(1240D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(18D)), ((V)("io"))), Arr(((V)(900D)), ((V)(20D))), Arr(((V)(1050D)), ((V)((-4D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(12D)), ((V)("io"))), Arr(((V)(900D)), ((V)(14D))), Arr(((V)(1050D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(1000D)), ((V)(0.6))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[256], _ln[256], ((V)(5400D)), Arr(Arr(((V)(1750D)), ((V)("blink"))), Arr(((V)(4450D)), ((V)("blink")))), NewObj(7).Put("spin", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-25D))), ((V)("io"))), Arr(((V)(1450D)), ((V)(375D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(360D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(360D))), Arr(((V)(3200D)), ((V)(335D)), ((V)("io"))), Arr(((V)(4150D)), ((V)(735D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(720D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(900D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3600D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(700D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(1250D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(1600D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(3400D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(3950D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(4300D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(550D)), ((V)(0D))), Arr(((V)(850D)), ((V)(4D)), ((V)("o"))), Arr(((V)(1200D)), ((V)(4D))), Arr(((V)(1450D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3250D)), ((V)(0D))), Arr(((V)(3550D)), ((V)(4D)), ((V)("o"))), Arr(((V)(3900D)), ((V)(4D))), Arr(((V)(4150D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(750D)), ((V)(35D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(35D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(3450D)), ((V)(35D)), ((V)("o"))), Arr(((V)(4000D)), ((V)(35D))), Arr(((V)(4200D)), ((V)(0D)), ((V)("io")))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(1700D)), ((V)(0.7))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(4400D)), ((V)(0.7))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(1D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(1D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(1D))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[257], _ln[257], ((V)(5700D)), ((V)(1900D)), NewObj(7).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0.24)), ((V)("io"))), Arr(((V)(410D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(640D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(780D)), ((V)((-0.12))), ((V)("i"))), Arr(((V)(820D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(960D)), ((V)((-0.07))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.035)), ((V)("io"))), Arr(((V)(1260D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)(0D))), Arr(((V)(620D)), ((V)(18D)), ((V)("o"))), Arr(((V)(820D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(460D)), ((V)(38D)), ((V)("o"))), Arr(((V)(700D)), ((V)(26D)), ((V)("io"))), Arr(((V)(830D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(450D)), ((V)(10D)), ((V)("o"))), Arr(((V)(650D)), ((V)(2D)), ((V)("io"))), Arr(((V)(830D)), ((V)(12D)), ((V)("o"))), Arr(((V)(1000D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io")))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(450D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(850D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(500D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(820D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(430D)), ((V)(0D)), ((V)("io"))), Arr(((V)(800D)), ((V)(0D))), Arr(((V)(840D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[258], _ln[258], ((V)(7200D)), ((V)(2400D)), NewObj(10).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(270D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(600D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(640D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(760D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(860D)), ((V)(0.18)), ((V)("io"))), Arr(((V)(930D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(1140D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(1260D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(1300D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(1440D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)(13D)), ((V)("o"))), Arr(((V)(640D)), ((V)(0D)), ((V)("i"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(13D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("i"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-7D))), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(7D)), ((V)("io"))), Arr(((V)(1360D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(720D)), ((V)(4D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(3D)), ((V)("io"))), Arr(((V)(1380D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(330D)), ((V)(48D)), ((V)("o"))), Arr(((V)(640D)), ((V)(40D))), Arr(((V)(700D)), ((V)(24D)), ((V)("io"))), Arr(((V)(860D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(990D)), ((V)(48D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(40D))), Arr(((V)(1400D)), ((V)(24D)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io")))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(16D)), ((V)("io"))), Arr(((V)(600D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(900D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(1500D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1800D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(2100D)), ((V)(10D)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.5))))).Put("ly", Arr(Arr(((V)(0D)), ((V)((-0.3)))))).V), Lit(ref _sh[259], _ln[259], ((V)(5200D)), Arr(Arr(((V)(2400D)), ((V)("blink2")))), NewObj(14).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0.16)), ((V)("o"))), Arr(((V)(380D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(700D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(900D)), ((V)(0.12)), ((V)("o"))), Arr(((V)(1050D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)(0.1)), ((V)("o"))), Arr(((V)(3900D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(4200D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(4350D)), ((V)(0.08)), ((V)("o"))), Arr(((V)(4550D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(560D)), ((V)(9D)), ((V)("o"))), Arr(((V)(880D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3820D)), ((V)(0D))), Arr(((V)(4020D)), ((V)(6D)), ((V)("o"))), Arr(((V)(4300D)), ((V)(0D)), ((V)("i"))))).Put("x", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(880D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(2500D)), ((V)((-7D)))), Arr(((V)(3300D)), ((V)(0D)), ((V)("io"))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-5D))), ((V)("o"))), Arr(((V)(880D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1100D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(900D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io"))))).Put("wide", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(340D)), ((V)(1D)), ((V)("o"))), Arr(((V)(2300D)), ((V)(1D))), Arr(((V)(2700D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.3))), Arr(((V)(3800D)), ((V)(1D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(1D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.7)), ((V)("o"))), Arr(((V)(1900D)), ((V)(0.65))), Arr(((V)(2300D)), ((V)(0.15)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.1))), Arr(((V)(3800D)), ((V)(0.65)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.55))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(280D)), ((V)(1D))), Arr(((V)(360D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(2300D)), ((V)(0.6))), Arr(((V)(2700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(1D))), Arr(((V)(3800D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.6))), Arr(((V)(4900D)), ((V)(1D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)(34D)), ((V)("o"))), Arr(((V)(1900D)), ((V)(30D))), Arr(((V)(2400D)), ((V)(8D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(8D))), Arr(((V)(3800D)), ((V)(34D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(30D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-12D))), ((V)("o"))), Arr(((V)(1700D)), ((V)((-10D)))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)((-10D))), ((V)("o"))), Arr(((V)(4500D)), ((V)((-8D)))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Put("lx", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2500D)), ((V)(0D))), Arr(((V)(2650D)), ((V)((-0.9))), ((V)("o"))), Arr(((V)(3000D)), ((V)((-0.9)))), Arr(((V)(3150D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(3550D)), ((V)(0.9))), Arr(((V)(3700D)), ((V)(0D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2550D)), ((V)(0D))), Arr(((V)(2900D)), ((V)((-0.35))), ((V)("io"))), Arr(((V)(3100D)), ((V)((-0.35)))), Arr(((V)(3450D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(3600D)), ((V)(0.35))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.25)), ((V)("o"))), Arr(((V)(1500D)), ((V)(0.2))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(2000D)), ((V)(0.6))), Arr(((V)(2600D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[260], _ln[260], ((V)(9000D)), (true ? V.True : V.False), Arr(Arr(((V)(8550D)), ((V)("blink2")))), NewObj(10).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.9))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(1D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(1100D)), ((V)((-0.08)))), Arr(((V)(1500D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(2800D)), ((V)(0.05))), Arr(((V)(4100D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(5400D)), ((V)(0.03)), ((V)("s"))), Arr(((V)(6700D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(8000D)), ((V)(0.05)), ((V)("s"))), Arr(((V)(8250D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(8500D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(8800D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(36D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(36D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io")))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(2300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(2800D)), ((V)(1D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(1D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("o"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.4))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2800D)), ((V)((-0.4))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.4)))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(7D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(7D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(8D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(8D))), Arr(((V)(8300D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io")))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(8200D)), ((V)(0.3))), Arr(((V)(8400D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3400D)), ((V)((-0.3))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.3)))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io"))))).V));
RELEASE_47 = Lit(ref _sh[262], _ln[262], ((V)(1000D)), NewObj(5).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(3D)), ((V)("o"))), Arr(((V)(270D)), ((V)(0D)), ((V)("i"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(700D)), ((V)(0.8))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(300D)), ((V)(6D)), ((V)("io"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io")))))).V);
POKE_48 = Fn((V _arrowThis7202, int _argc7195, V s_7201, V _a7198, V _a7199, V _a7200, V[] _rest7196) => {
return Lit(ref _sh[264], _ln[264], ((V)(1100D)), Lit(ref _sh[263], _ln[263], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)((4D * ToNum(s_7201)))), ((V)("o"))), Arr(((V)(300D)), ((V)(((-1.6) * ToNum(s_7201)))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(40D)), ((V)(1D)), ((V)("o"))), Arr(((V)(170D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(850D)), ((V)(0.3))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)(0.06)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(380D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(580D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(680D)), ((V)((-0.01))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))))));
}, 1, "", true);
HYAW_49 = New(GV("Set", ref _ic6545[3679]), Arr());
SOFT_50 = New(GV("Set", ref _ic6545[3680]), Arr(((V)("mittens")), ((V)("biscuit")), ((V)("prickle")), ((V)("nibbles")), ((V)("quill")), ((V)("poppy")), ((V)("duchess")), ((V)("mamapaws")), ((V)("waffles")), ((V)("truffle")), ((V)("ribbit"))));
DENT_52 = Lit(ref _sh[266], _ln[266], ((V)(600D)), Lit(ref _sh[265], _ln[265], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(50D)), ((V)(0.05)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(360D)), ((V)(0D)), ((V)("io"))))));
PRE_57 = Lit(ref _sh[290], _ln[290], Lit(ref _sh[267], _ln[267], ((V)(3D)), ((V)(9D)), ((V)((-6D))), ((V)(90D)), ((V)(650D)), Arr(((V)(0.5)), ((V)(0.9))), Arr(((V)("#d9a35a")), ((V)("#b77a3a")), ((V)("#f0c890"))), ((V)("dot"))), Lit(ref _sh[268], _ln[268], ((V)(5D)), ((V)(20D)), ((V)((-16D))), ((V)(80D)), ((V)(750D)), Arr(((V)(0.7)), ((V)(1.2))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[269], _ln[269], ((V)(8D)), ((V)(28D)), ((V)((-28D))), ((V)(95D)), ((V)(820D)), Arr(((V)(0.8)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[270], _ln[270], ((V)(1D)), ((V)(0.6)), ((V)(3D)), ((V)(16D)), ((V)(1150D)), Arr(((V)(1D)), ((V)(1.2))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[271], _ln[271], ((V)(2D)), ((V)(5D)), ((V)(24D)), ((V)((-15D))), ((V)(75D)), ((V)(760D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop")), ((V)(1D))), Lit(ref _sh[272], _ln[272], ((V)(2D)), ((V)(7D)), ((V)((-9D))), ((V)((-3D))), ((V)(1700D)), Arr(((V)(1.2)), ((V)(2.6))), ((V)("bubble"))), Lit(ref _sh[273], _ln[273], ((V)(1D)), ((V)(3D)), ((V)(7D)), ((V)((-6D))), ((V)((-1.5))), ((V)(2600D)), Arr(((V)(3.6)), ((V)(4.6))), ((V)("bubble")), ((V)(1D))), Lit(ref _sh[274], _ln[274], ((V)(4D)), ((V)(16D)), ((V)((-6D))), ((V)(0D)), ((V)(700D)), Arr(((V)(1.4)), ((V)(2.4))), Arr(((V)("#fff3a0")), ((V)("#ffffff"))), ((V)("star"))), Lit(ref _sh[275], _ln[275], ((V)(1D)), ((V)(7D)), ((V)((-12D))), ((V)((-2D))), ((V)(1300D)), Arr(((V)(0.8)), ((V)(1.1))), ((V)("heart"))), Lit(ref _sh[276], _ln[276], ((V)(1D)), ((V)(7D)), ((V)((-7D))), ((V)((-1D))), ((V)(1900D)), Arr(((V)(1D)), ((V)(1.3))), Arr(((V)("#8fae55")), ((V)("#a3c266"))), ((V)("wave"))), Lit(ref _sh[277], _ln[277], ((V)(2D)), ((V)(3D)), ((V)((-13D))), ((V)((-4D))), ((V)(900D)), Arr(((V)(1.6)), ((V)(2.6))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[278], _ln[278], ((V)(2D)), ((V)(9D)), ((V)((-3D))), ((V)(0D)), ((V)(1300D)), Arr(((V)(1.6)), ((V)(2.8))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[279], _ln[279], ((V)(1D)), ((V)(2D)), ((V)(20D)), ((V)((-10D))), ((V)(70D)), ((V)(800D)), Arr(((V)(0.7)), ((V)(0.8))), Arr(((V)("#2a1a30"))), ((V)("seed")), ((V)(1D))), Lit(ref _sh[280], _ln[280], ((V)(9D)), ((V)(20D)), ((V)(2D)), ((V)(18D)), ((V)(620D)), Arr(((V)(0.5)), ((V)(1D))), Arr(((V)("#d6f2fc")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[281], _ln[281], ((V)(1D)), ((V)(9D)), ((V)((-11D))), ((V)((-2D))), ((V)(1400D)), Arr(((V)(1D)), ((V)(1D))), Arr(((V)("#8f3cf2")), ((V)("#ff5cc6")), ((V)("#2f7fd6"))), ((V)("note"))), Lit(ref _sh[282], _ln[282], ((V)(1D)), ((V)(0D)), ((V)(2D)), ((V)(20D)), ((V)(900D)), Arr(((V)(1.1)), ((V)(1.1))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[283], _ln[283], ((V)(1D)), ((V)(0D)), ((V)(2.2)), ((V)((-24D))), ((V)(120D)), ((V)(3600D)), Arr(((V)(1D)), ((V)(1.15))), ((V)("duck")), ((V)(1D)), ((V)(1D))), Lit(ref _sh[284], _ln[284], ((V)(3D)), ((V)(8D)), ((V)((-2D))), ((V)(5D)), ((V)(1500D)), Arr(((V)(0.35)), ((V)(0.75))), Arr(((V)("#fff1d6")), ((V)("#d2b6f4")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[285], _ln[285], ((V)(4D)), ((V)(22D)), ((V)((-22D))), ((V)(90D)), ((V)(950D)), Arr(((V)(0.7)), ((V)(0.9))), Arr(((V)("#ffd84a")), ((V)("#7cc8ff")), ((V)("#9be38a")), ((V)("#ffffff")), ((V)("#ff5cc6"))), ((V)("seed"))), Lit(ref _sh[286], _ln[286], ((V)(3D)), ((V)(10D)), ((V)(2D)), ((V)(70D)), ((V)(900D)), Arr(((V)(0.45)), ((V)(0.75))), Arr(((V)("#ffffff")), ((V)("#f2f0ff")), ((V)("#fffbe6"))), ((V)("dot"))), Lit(ref _sh[287], _ln[287], ((V)(3D)), ((V)(14D)), ((V)((-15D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#e8352a")), ((V)("#ff5a4a")), ((V)("#c8241c"))), ((V)("drop"))), Lit(ref _sh[288], _ln[288], ((V)(4D)), ((V)(18D)), ((V)((-20D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.8)), ((V)(1.3))), Arr(((V)("#8a5a3a")), ((V)("#b07a52"))), ((V)("drop"))), Lit(ref _sh[289], _ln[289], ((V)(1D)), ((V)(3D)), ((V)(26D)), ((V)((-3D))), ((V)(0D)), ((V)(1000D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#9ad8cc")), ((V)("#7cc8ff"))), ((V)("wisp")), ((V)(1D))));
DUCK_62 = ((V)("<ellipse cx=\"0.2\" cy=\"-2\" rx=\"3.5\" ry=\"2.3\" fill=\"#e9a512\"/><ellipse cx=\"-0.2\" cy=\"-2.4\" rx=\"3.1\" ry=\"1.9\" fill=\"#ffd43b\"/><path d=\"M-3 -2.6 L-4.5 -4.2 L-2.4 -3.5Z\" fill=\"#ffd43b\"/><path d=\"M-1.6 -2.6 Q0 -1.2 1.4 -2.6\" stroke=\"#e9a512\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"1.95\" cy=\"-4.85\" r=\"1.85\" fill=\"#e9a512\"/><circle cx=\"1.8\" cy=\"-5\" r=\"1.75\" fill=\"#ffd43b\"/><ellipse cx=\"3.7\" cy=\"-4.6\" rx=\"1.05\" ry=\"0.5\" fill=\"#ff8a2a\"/><circle cx=\"2.4\" cy=\"-5.4\" r=\"0.36\" fill=\"#2a1a30\"/><ellipse cx=\"1.1\" cy=\"-5.8\" rx=\"0.6\" ry=\"0.35\" fill=\"#fff8d0\"/><ellipse cx=\"-1.2\" cy=\"-3.3\" rx=\"1\" ry=\"0.4\" fill=\"#fff8d0\" opacity=\"0.8\"/>"));
bub_63 = Fn((V _arrowThis7213, int _argc7203, V x_7209, V y_7210, V r_7211, V op_7212, V[] _rest7204) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N(H423(ToNum(x_7209))).S("\" cy=\"").N(H423(ToNum(y_7210))).S("\" r=\"").N(H423(ToNum(r_7211))).S("\" fill=\"#ffffff\" stroke=\"#cfe8f4\" stroke-width=\"0.35\" opacity=\"").N(H423(ToNum(op_7212))).S("\"/><circle cx=\"").N(H423((ToNum(x_7209) - (ToNum(r_7211) * 0.35)))).S("\" cy=\"").N(H423((ToNum(y_7210) - (ToNum(r_7211) * 0.38)))).S("\" r=\"").N(H423((ToNum(r_7211) * 0.26))).S("\" fill=\"#eaf7ff\" opacity=\"").N(H423(ToNum(op_7212))).S("\"/>").End()));
}, 4, "", true);
blinkC_66 = Fn((V _arrowThis7221, int _argc7214, V t_7220, V _a7217, V _a7218, V _a7219, V[] _rest7215) => {
MC[] _mc7222 = _mc;
return (LtN(t_7220, 0D) ? ((V)(0D)) : (LtN(t_7220, 75D) ? InvokeC(EZ_23, "i", ref _mc7222[807], ((V)((ToNum(t_7220) / 75D)))) : ((V)((LtN(t_7220, 105D) ? 1D : (LtN(t_7220, 240D) ? (1D - ToNum(InvokeC(EZ_23, "o", ref _mc7222[808], ((V)(((ToNum(t_7220) - 105D) / 135D)))))) : 0D))))));
}, 1, "", true);
FX_69 = NewObj(3).Put("sleep", Fn((V _self7223, int _argc7224, V I_7230, V t_7231, V _a7228, V _a7229, V[] _rest7225) => {
IC[] _ic7236 = _ic;
JsStrBuf h_7232 = null;
V x0_7233 = default;
V y0_7234 = default;
if (_self7223.IsNullish) _self7223 = GlobalV;
if ((LtN(t_7231, 2900D) || GtN(t_7231, 8150D))) {
return ((V)(""));
}
h_7232 = JsStrBuf.Local("");
{ V _t7235 = GetC(I_7230, "topW", ref _ic7236[3681]);
{ V _t7237 = ListOf(_t7235);
{ V _t7238 = GetIdx(_t7237, 0D);
x0_7233 = _t7238; }
{ V _t7239 = GetIdx(_t7237, 1D);
y0_7234 = _t7239; }
} }
{
double i_7240 = 0;
i_7240 = 0D;
while (true) {
if (!((i_7240 < 3D))) break;
double u_7242 = 0;
V x_7243 = default;
double y_7244 = 0;
u_7242 = ((((ToNum(t_7231) - 2900D) / 2600D) + (i_7240 / 3D)) % 1D);
x_7243 = Add(Add(Add(x0_7233, ((V)(16D))), ((V)((u_7242 * 14D)))), ((V)((FdLibm.Sin((u_7242 * TAU_12)) * 2D))));
y_7244 = (ToNum(Add(y0_7234, ((V)(4D)))) - (u_7242 * 22D));
h_7232.S("<text x=\"").N(H423(ToNum(x_7243))).S("\" y=\"").N(H423(y_7244)).S("\" font-family=\"Fredoka,sans-serif\" font-weight=\"700\" font-size=\"").N(H423((5D + (u_7242 * 5D)))).S("\" fill=\"#8f3cf2\" stroke=\"#ffffff\" stroke-width=\"0.6\" paint-order=\"stroke\" opacity=\"").N(H423(FdLibm.Sin((System.Math.PI * u_7242)))).S("\">z</text>");
i_7240++;
}
}
return ((V)(h_7232.Str));
return default;
}, 2, "sleep", false)).Put("happy", Fn((V _self7245, int _argc7246, V I_7252, V t_7253, V _a7250, V _a7251, V[] _rest7247) => {
JsStrBuf h_7254 = null;
if (_self7245.IsNullish) _self7245 = GlobalV;
h_7254 = JsStrBuf.Local("");
{
double i_7255 = 0;
i_7255 = 0D;
while (true) {
if (!((i_7255 < 8D))) break;
double a_7257 = 0;
double u_7258 = 0;
double r_7259 = 0;
a_7257 = (((i_7255 / 8D) * TAU_12) + (i_7255 * 0.7));
u_7258 = (((ToNum(t_7253) / 900D) + (i_7255 / 8D)) % 1D);
r_7259 = (36D * (0.55 + (0.45 * u_7258)));
h_7254.S("<path d=\"").V(Call(star4_41, V.Undef, ((V)((50D + (FdLibm.Cos(a_7257) * r_7259)))), ((V)((52D + ((FdLibm.Sin(a_7257) * r_7259) * 0.8)))), ((V)((1.2 + (2.2 * FdLibm.Sin((System.Math.PI * u_7258)))))))).S("\" fill=\"").S((NumTruthy((i_7255 % 2D)) ? "#fff3a0" : "#ffffff")).S("\" opacity=\"").N(H423(FdLibm.Sin((System.Math.PI * u_7258)))).S("\"/>");
i_7255++;
}
}
return ((V)(h_7254.Str));
return default;
}, 2, "happy", false)).Put("surprised", Fn((V _self7260, int _argc7261, V I_7267, V t_7268, V _a7265, V _a7266, V[] _rest7262) => {
MC[] _mc7293 = _mc;
IC[] _ic7275 = _ic;
double u_7269 = 0;
V x0_7270 = default;
V y0_7271 = default;
double a_7272 = 0;
JsStrBuf h_7273 = null;
if (_self7260.IsNullish) _self7260 = GlobalV;
u_7269 = H419(((ToNum(t_7268) - 300D) / 700D), 0D, 1D);
if (((u_7269 <= 0D) || (u_7269 >= 1D))) {
return ((V)(""));
}
{ V _t7274 = GetC(I_7267, "topW", ref _ic7275[3682]);
{ V _t7276 = ListOf(_t7274);
{ V _t7277 = GetIdx(_t7276, 0D);
x0_7270 = _t7277; }
{ V _t7278 = GetIdx(_t7276, 1D);
y0_7271 = _t7278; }
} }
a_7272 = FdLibm.Sin((System.Math.PI * u_7269));
h_7273 = new JsStrBuf("");
InvokeC(Arr(((V)((-34D))), ((V)(0D)), ((V)(34D))), "forEach", ref _mc7293[809], Fn((V _arrowThis7286, int _argc7279, V d_7285, V _a7282, V _a7283, V _a7284, V[] _rest7280) => {
double r_7287 = 0;
double s_7288 = 0;
V x1_7289 = default;
double y1_7290 = 0;
V x2_7291 = default;
double y2_7292 = 0;
r_7287 = (ToNum(d_7285) * D2R_11);
s_7288 = (6D + (u_7269 * 4D));
x1_7289 = Add(x0_7270, ((V)((FdLibm.Sin(r_7287) * s_7288))));
y1_7290 = ((ToNum(y0_7271) - 3D) - (FdLibm.Cos(r_7287) * s_7288));
x2_7291 = Add(x0_7270, ((V)((FdLibm.Sin(r_7287) * (s_7288 + 5D)))));
y2_7292 = ((ToNum(y0_7271) - 3D) - (FdLibm.Cos(r_7287) * (s_7288 + 5D)));
h_7273.S("<path d=\"M").N(H423(ToNum(x1_7289))).S(" ").N(H423(y1_7290)).S(" L").N(H423(ToNum(x2_7291))).S(" ").N(H423(y2_7292)).S("\" stroke=\"#8f3cf2\" stroke-width=\"1.6\" stroke-linecap=\"round\" opacity=\"").N(H423(a_7272)).S("\"/>");
return default;
}, 1, "", true));
return ((V)(h_7273.Str));
return default;
}, 2, "surprised", false)).V;
AOID_71 = 0D;
ALL_76 = New(GV("Set", ref _ic6545[3683]));
raf_77 = ((V)(0D));
last_78 = ((V)(0D));
UID_79 = 0D;
kick_81 = Fn((V _arrowThis7300, int _argc7294, V _a7296, V _a7297, V _a7298, V _a7299, V[] _rest7295) => {
IC[] _ic7301 = _ic;
if (!(Truthy(raf_77))) {
last_78 = ((V)(0D));
raf_77 = Call(GV("requestAnimationFrame", ref _ic7301[3684]), V.Undef, loop_80);
}
return default;
}, 0, "", true);
Call(GV("setInterval", ref _ic6545[3691]), V.Undef, Fn((V _arrowThis7320, int _argc7314, V _a7316, V _a7317, V _a7318, V _a7319, V[] _rest7315) => {
MC[] _mc7322 = _mc;
IC[] _ic7321 = _ic;
V n_7309 = default;
n_7309 = InvokeC(GV("performance", ref _ic7321[3688]), "now", ref _mc7322[811]);
if (Truthy((GetC(ALL_76, "size", ref _ic7321[3689]) is var _t7323 && !Truthy(_t7323) ? _t7323 : (((ToNum(n_7309) - ToNum(last_78)) > 80D) ? V.True : V.False)))) {
V r_7313 = default;
r_7313 = raf_77;
raf_77 = ((V)(0D));
if (Truthy(r_7313)) {
Call(GV("cancelAnimationFrame", ref _ic7321[3690]), V.Undef, r_7313);
}
Call(loop_80, V.Undef, n_7309);
}
return default;
}, 0, "", true), ((V)(50D)));
LPARTS_82 = Arr(Arr(((V)("mane")), ((V)(40D))), Arr(((V)("tail")), ((V)(16D)), ((V)("tube"))), Arr(((V)("body")), ((V)(36D))), Arr(((V)("earL")), ((V)(18D)), ((V)("tube"))), Arr(((V)("earR")), ((V)(18D)), ((V)("tube"))), Arr(((V)("head")), ((V)(40D))), Arr(((V)("armL")), ((V)(16D))), Arr(((V)("armR")), ((V)(16D))), Arr(((V)("footL")), ((V)(13D))), Arr(((V)("footR")), ((V)(13D))));
LOCC_83 = Lit(ref _sh[291], _ln[291], Arr(Arr(((V)("head")), ((V)(0.75))), Arr(((V)("armL")), ((V)(0.6))), Arr(((V)("armR")), ((V)(0.6)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.6)))));
LRECT_84 = ((V)("M-90 -110H190V210H-90Z "));
LOOK0_85 = Lit(ref _sh[292], _ln[292], Arr(((V)(0.75)), ((V)(0.55))), ((V)(0.5)), ((V)(0.42)), ((V)("#fff4dc")), ((V)(1.05)), ((V)(0D)), ((V)(1D)));
MODES_86 = NewObj(4).Put("1", Lit(ref _sh[293], _ln[293], ((V)(0D)))).Put("2", Lit(ref _sh[294], _ln[294], ((V)(0.7)), ((V)("#4a3a2e")))).Put("3", Lit(ref _sh[295], _ln[295], ((V)(1.05)), ((V)("#4a3a2e")))).Put("4", Lit(ref _sh[296], _ln[296], ((V)(1.05)), V.Null)).V;
LOOK_87 = 4D;
rgbP_88 = FnTup((V _arrowThis7331, int _argc7324, V c_7330, V _a7327, V _a7328, V _a7329, V[] _rest7325) => {
MC[] _mc7336 = _mc;
V m_7332 = default;
V h_7333 = default;
V x_7334 = default;
m_7332 = InvokeC(((V)(ToStrS((c_7330 is var _t7335 && Truthy(_t7335) ? _t7335 : ((V)("")))))), "match", ref _mc7336[812], NewRegExp(RX15, "rgba?\\(([\\d.]+),\\s*([\\d.]+),\\s*([\\d.]+)", ""));
if (Truthy(m_7332)) {
return new Tup(((V)(ToNum(GetI(m_7332, 1)))), ((V)(ToNum(GetI(m_7332, 2)))), ((V)(ToNum(GetI(m_7332, 3)))));
}
h_7333 = InvokeC(((V)(ToStrS((c_7330 is var _t7337 && Truthy(_t7337) ? _t7337 : ((V)("")))))), "match", ref _mc7336[813], NewRegExp(RX16, "^#([\\da-f]{3}|[\\da-f]{6})$", "i"));
if (!(Truthy(h_7333))) {
return Tup.Of(V.Null);
}
x_7334 = GetI(h_7333, 1);
if (SEqN(GetLen(x_7334), 3D)) {
x_7334 = InvokeC(x_7334, "replace", ref _mc7336[814], NewRegExp(RX17, ".", "g"), ((V)("$&$&")));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(2D)), ((V)(4D))), "map", ref _mc7336[816], Fn((V _arrowThis7345, int _argc7338, V i_7344, V _a7341, V _a7342, V _a7343, V[] _rest7339) => {
MC[] _mc7346 = _mc;
return ((V)(ParseInt(InvokeC(x_7334, "slice", ref _mc7346[815], i_7344, Add(i_7344, ((V)(2D)))), ((V)(16D)))));
}, 1, "", true)));
return default;
}, 1, "", true);
lineOf_92 = Fn((V _arrowThis7354, int _argc7347, V c_7353, V _a7350, V _a7351, V _a7352, V[] _rest7348) => {
V h_7355 = default;
V s_7356 = default;
V l_7357 = default;
{ Tup _t7358 = CallT(hsl_90, V.Undef, c_7353).Listed();
h_7355 = _t7358.Get(0);
s_7356 = _t7358.Get(1);
l_7357 = _t7358.Get(2);
}
if (LtN(s_7356, 0.1)) {
h_7355 = (LtN(s_7356, 0.03) ? ((V)(0.08)) : h_7355);
s_7356 = ((V)(0.22));
}
return Call(hex_91, V.Undef, Arr(h_7355, ((V)(Min(1D, ((ToNum(s_7356) * 1.12) + 0.06)))), ((V)(Max(0.1, Min(0.42, (ToNum(l_7357) * 0.42)))))));
return default;
}, 1, "", true);
shadeOf_93 = Fn((V _arrowThis7366, int _argc7359, V c_7365, V _a7362, V _a7363, V _a7364, V[] _rest7360) => {
V h_7367 = default;
V s_7368 = default;
V l_7369 = default;
{ Tup _t7370 = CallT(hsl_90, V.Undef, c_7365).Listed();
h_7367 = _t7370.Get(0);
s_7368 = _t7370.Get(1);
l_7369 = _t7370.Get(2);
}
return Call(hex_91, V.Undef, Arr(h_7367, ((V)(Min(1D, ((ToNum(s_7368) * 1.05) + 0.05)))), ((V)((ToNum(l_7369) * 0.55)))));
return default;
}, 1, "", true);
mixHex_94 = Fn((V _arrowThis7380, int _argc7371, V a_7377, V b_7378, V t_7379, V _a7376, V[] _rest7372) => {
MC[] _mc7392 = _mc;
V A_7381 = default;
V B_7382 = default;
A_7381 = Call(rgbP_88, V.Undef, a_7377);
B_7382 = Call(rgbP_88, V.Undef, b_7378);
return Call(hex_91, V.Undef, Call(hsl_90, V.Undef, InvokeC(A_7381, "map", ref _mc7392[817], Fn((V _arrowThis7391, int _argc7383, V v_7389, V i_7390, V _a7387, V _a7388, V[] _rest7384) => {
return Add(v_7389, ((V)(((ToNum(GetK(B_7382, i_7390)) - ToNum(v_7389)) * ToNum(t_7379)))));
}, 2, "", true))));
return default;
}, 3, "", true);
FACE_96 = New(GV("Map", ref _ic6545[3692]));
SVGNS_101 = ((V)("http://www.w3.org/2000/svg"));
FIDGETS_107 = Arr();
FIDK_108 = NewObj(0).V;
PRESS_109 = NewObj(0).V;
REL_110 = NewObj(0).V;
SetC(GV("window", ref _ic6545[3698]), "RiveRig", Lit(ref _sh[297], _ln[297], ((V)(2D)), extOn_18, Fn((V _arrowThis7400, int _argc7393, V m_7399, V _a7396, V _a7397, V _a7398, V[] _rest7394) => {
ARMX_20 = (GtN(m_7399, 0D) ? 1D : (LtN(m_7399, 0D) ? (-1D) : 0D));
return default;
}, 1, "setArmExt", true), Fn((V _arrowThis7407, int _argc7401, V _a7403, V _a7404, V _a7405, V _a7406, V[] _rest7402) => {
return ((V)(ARMX_20));
}, 0, "armExt", true), Fn((V _arrowThis7415, int _argc7408, V m_7414, V _a7411, V _a7412, V _a7413, V[] _rest7409) => {
MC[] _mc7428 = _mc;
LOOK_87 = (SEq(m_7414, (true ? V.True : V.False)) ? 4D : (SEq(m_7414, (false ? V.True : V.False)) ? 0D : Max(0D, Min(4D, ((double)(ToInt32(ToNum(m_7414)) | ToInt32(0D)))))));
InvokeC(ALL_76, "forEach", ref _mc7428[819], Fn((V _arrowThis7423, int _argc7416, V I_7422, V _a7419, V _a7420, V _a7421, V[] _rest7417) => {
MC[] _mc7425 = _mc;
IC[] _ic7424 = _ic;
Call(applyLook_97, V.Undef, I_7422);
try {
Call(tick_67, V.Undef, I_7422, InvokeC(GV("performance", ref _ic7424[3693]), "now", ref _mc7425[818]), ((V)(0.016)));
} catch (System.Exception _ex7426) {
V e_7427 = default;
e_7427 = Caught(_ex7426);

}
return default;
}, 1, "", true));
return default;
}, 1, "setLook", true), Fn((V _arrowThis7435, int _argc7429, V _a7431, V _a7432, V _a7433, V _a7434, V[] _rest7430) => {
return ((V)(LOOK_87));
}, 0, "look", true), lineOf_92, HYAW_49, SOFT_50, DEFS_42, mount_106, STATES_46, REST_43, FIDGETS_107, FIDK_108, PRESS_109, REL_110, PRE_57, EZ_23, kv_24, r2_14, star4_41, clamp_13, SM_16, Fn((V _arrowThis7443, int _argc7436, V o_7442, V _a7439, V _a7440, V _a7441, V[] _rest7437) => {
return Object_assign(STATES_46, o_7442);
}, 1, "add", true), emit_59, Fn((V _arrowThis7451, int _argc7444, V I_7450, V _a7447, V _a7448, V _a7449, V[] _rest7445) => {
MC[] _mc7453 = _mc;
IC[] _ic7452 = _ic;
try {
Call(tick_67, V.Undef, I_7450, InvokeC(GV("performance", ref _ic7452[3694]), "now", ref _mc7453[820]), ((V)(0.016)));
} catch (System.Exception _ex7454) {
V e_7455 = default;
e_7455 = Caught(_ex7454);
if (!(Truthy(GetC(I_7450, "err", ref _ic7452[3695])))) {
SetC(I_7450, "err", ((V)(1D)), ref _ic7452[3696]);
InvokeC(GV("console", ref _ic7452[3697]), "error", ref _mc7453[821], ((V)("RiveRig")), e_7455);
}
}
return default;
}, 1, "tick1", true)), ref _ic6545[3699]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
