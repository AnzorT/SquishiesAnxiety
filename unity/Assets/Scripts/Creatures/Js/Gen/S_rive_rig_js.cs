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
        static double H2476(double a_2477, double b_2478, double t_2479) { return (a_2477 + ((b_2478 - a_2477) * t_2479)); }
        // hs (rive-rig.js:1107), called directly
        static double H3969(double i_3942) { return ((((FdLibm.Sin(((i_3942 * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D); }
        // wrap (rive-rig.js:84), called directly
        static double H6877(double a_6858) { return FdLibm.Atan2(FdLibm.Sin(a_6858), FdLibm.Cos(a_6858)); }
        // clamp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_clamp(double p0, double p1, double p2) => H419(p0, p1, p2);
        // SM, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_SM(double p0) => H417(p0);
        // r2, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_r2(double p0) => H423(p0);
        // lerp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_lerp(double p0, double p1, double p2) => H2476(p0, p1, p2);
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
_ic = NewIC(3698);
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
IC[] _ic6543 = _ic;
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
InvokeC(GetC(R_1071, "feet", ref _ic1155[932]), "forEach", ref _mc1388[137], Fn((V _arrowThis1464, int _argc1456, V f_1462, V i_1463, V _a1460, V _a1461, V[] _rest1457) => {
MC[] _mc1521 = _mc;
IC[] _ic1474 = _ic;
double st_1465 = 0;
double cy_1466 = 0;
V z_1467 = default;
double X_1468 = 0;
double fsd_1469 = 0;
V FS0_1470 = default;
Tup FS_1471 = default;
V fd_1472 = default;
V zp_1473 = default;
st_1465 = H419(ToNum((((V)(ToNum(GetC(P_1068, "sit", ref _ic1474[879])))) is var _t1475 && Truthy(_t1475) ? _t1475 : ((V)(0D)))), 0D, 1D);
cy_1466 = ((ToNum(GetC(f_1462, "y", ref _ic1474[880])) - ToNum((Truthy(i_1463) ? GetC(P_1068, "footR", ref _ic1474[881]) : GetC(P_1068, "footL", ref _ic1474[882])))) + (st_1465 * 4.6));
z_1467 = Add((!GetC(D_1070, "footZ", ref _ic1474[884]).IsNullish ? GetC(D_1070, "footZ", ref _ic1474[883]) : ((V)(8D))), ((V)((st_1465 * 7D))));
X_1468 = ((50D + (((ToNum(GetC(f_1462, "x", ref _ic1474[885])) - 50D) * (1D + (st_1465 * 0.3))) * cyb_1090)) + ((ToNum(z_1467) - (ToNum((!GetC(D_1070, "footZ", ref _ic1474[887]).IsNullish ? GetC(D_1070, "footZ", ref _ic1474[886]) : ((V)(8D)))) * (1D - ToNum(LSK_1136)))) * syb_1091));
fsd_1469 = (LtN(GetC(f_1462, "x", ref _ic1474[888]), 50D) ? 1D : (-1D));
if (Truthy(GetC(D_1070, "web", ref _ic1474[889]))) {
V W_1476 = default;
V kk_1477 = default;
double ao_1478 = 0;
double co_1479 = 0;
double so_1480 = 0;
double bx0_1481 = 0;
double d0_1482 = 0;
V mp_1483 = default;
V fd_1484 = default;
W_1476 = GetC(D_1070, "web", ref _ic1474[890]);
kk_1477 = (GetC(W_1476, "k", ref _ic1474[891]) is var _t1485 && Truthy(_t1485) ? _t1485 : ((V)(0.32)));
ao_1478 = ((ToNum((GetC(W_1476, "out", ref _ic1474[892]) is var _t1486 && Truthy(_t1486) ? _t1486 : ((V)(0D)))) * D2R_11) * (LtN(GetC(f_1462, "x", ref _ic1474[893]), 50D) ? (-1D) : 1D));
co_1479 = FdLibm.Cos(ao_1478);
so_1480 = FdLibm.Sin(ao_1478);
bx0_1481 = (50D + ((ToNum(GetC(f_1462, "x", ref _ic1474[894])) - 50D) * (1D + (st_1465 * 0.3))));
d0_1482 = (((-(bx0_1481 - 50D)) * syb_1091) + (ToNum(z_1467) * cyb_1090));
mp_1483 = FnTup((V _arrowThis1495, int _argc1487, V u_1493, V v_1494, V _a1491, V _a1492, V[] _rest1488) => {
double wx_1496 = 0;
double wz_1497 = 0;
wx_1496 = ((bx0_1481 + (ToNum(u_1493) * co_1479)) + (ToNum(v_1494) * so_1480));
wz_1497 = ((ToNum(z_1467) - (ToNum(u_1493) * so_1480)) + (ToNum(v_1494) * co_1479));
return CallT(glob_1107, V.Undef, ((V)(((50D + ((wx_1496 - 50D) * cyb_1090)) + (wz_1497 * syb_1091)))), ((V)((cy_1466 + (ToNum(kk_1477) * ((((-(wx_1496 - 50D)) * syb_1091) + (wz_1497 * cyb_1090)) - d0_1482))))));
return default;
}, 2, "", true);
fd_1484 = Call(toD_32, V.Undef, GetC(R_1071, "web", ref _ic1474[895]), mp_1483);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1474[896]), i_1463), "f", ref _ic1474[897]), ((V)("d")), fd_1484);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1474[898]), i_1463), "clip", ref _ic1474[899]), ((V)("d")), fd_1484);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1474[900]), i_1463), "p", ref _ic1474[901]), ((V)("d")), (Truthy(GetC(R_1071, "webT", ref _ic1474[903])) ? Call(toD_32, V.Undef, GetC(R_1071, "webT", ref _ic1474[902]), mp_1483) : ((V)(""))));
if (Truthy(GetC(GetK(GetC(E_1072, "feet", ref _ic1474[904]), i_1463), "leg", ref _ic1474[905]))) {
V L_1498 = default;
Tup h0_1499 = default;
Tup top_1500 = default;
L_1498 = GetC(W_1476, "leg", ref _ic1474[906]);
h0_1499 = CallT(mp_1483, V.Undef, ((V)(0D)), ((V)(0.6)));
top_1500 = CallT(glob_1107, V.Undef, ((V)(X_1468)), ((V)(Min((cy_1466 - 1D), ToNum(Add(GetC(L_1498, "top", ref _ic1474[907]), ((V)(((cy_1466 - ToNum(GetC(f_1462, "y", ref _ic1474[908]))) * 0.4)))))))));
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1474[909]), i_1463), "leg", ref _ic1474[910]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H423(ToNum(h0_1499.Get(0)))).S(" ").N(H423(ToNum(h0_1499.Get(1)))).S(" L").N(H423(ToNum(top_1500.Get(0)))).S(" ").N(H423(ToNum(top_1500.Get(1)))).End())));
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1474[911]), i_1463), "leg", ref _ic1474[912]), ((V)("stroke-width")), ((V)(H423((ToNum((GetC(L_1498, "w", ref _ic1474[913]) is var _t1501 && Truthy(_t1501) ? _t1501 : ((V)(3D)))) * System.Math.Sqrt(sy_1102))))));
}
SetK(keys_1135, ((V)((Truthy(i_1463) ? "footR" : "footL"))), Add(((V)(d0_1482)), (!GetC(D_1070, "footK", ref _ic1474[915]).IsNullish ? GetC(D_1070, "footK", ref _ic1474[914]) : ((V)((-10D))))));
SetK(GetC(I_1067, "W", ref _ic1474[916]), ((V)((Truthy(i_1463) ? "footR" : "footL"))), Call(glob_1107, V.Undef, ((V)(X_1468)), ((V)(cy_1466))));
return default;
}
FS0_1470 = (GetC(D_1070, "footS", ref _ic1474[917]) is var _t1502 && Truthy(_t1502) ? _t1502 : Arr(((V)(9D)), ((V)(5.5)), ((V)(8D))));
FS_1471 = new Tup(((V)((ToNum(GetI(FS0_1470, 0)) * (1D + (st_1465 * 0.06))))), ((V)((ToNum(GetI(FS0_1470, 1)) * (1D + (st_1465 * 0.75))))), GetI(FS0_1470, 2));
fd_1472 = Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(X_1468)), ((V)(cy_1466)), Arr(Arr(((V)((ToNum(FS_1471.Get(0)) * cyb_1090))), ((V)(0D))), Arr(((V)(((((fsd_1469 * st_1465) * ToNum(FS_1471.Get(1))) * 0.28) * cyb_1090))), FS_1471.Get(1)), Arr(((V)((ToNum(FS_1471.Get(2)) * syb_1091))), ((V)(0D))))), glob_1107);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1474[918]), i_1463), "f", ref _ic1474[919]), ((V)("d")), fd_1472);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1474[920]), i_1463), "clip", ref _ic1474[921]), ((V)("d")), fd_1472);
zp_1473 = Add(z_1467, ((V)(7.5)));
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1474[922]), i_1463), "p", ref _ic1474[923]), ((V)("d")), InvokeC(InvokeC((GetC(D_1070, "pads", ref _ic1474[925]) is var _t1520 && Truthy(_t1520) ? _t1520 : Arr(Arr(((V)(0D)), ((V)(1D)), ((V)(5D)), ((V)(2.8))))), "map", ref _mc1521[135], Fn((V _arrowThis1518, int _argc1503, V _a1505, V _a1506, V _a1507, V _a1508, V[] _rest1504) => {
IC[] _ic1519 = _ic;
V dx_1511 = default;
V dy_1513 = default;
V rx_1515 = default;
V ry_1517 = default;
{ V _t1509 = ListOf(_a1505);
{ V _t1510 = GetIdx(_t1509, 0D);
dx_1511 = _t1510; }
{ V _t1512 = GetIdx(_t1509, 1D);
dy_1513 = _t1512; }
{ V _t1514 = GetIdx(_t1509, 2D);
rx_1515 = _t1514; }
{ V _t1516 = GetIdx(_t1509, 3D);
ry_1517 = _t1516; }
}
return Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + (((ToNum(Add(((V)(((ToNum(GetC(f_1462, "x", ref _ic1519[924])) * (1D + (st_1465 * 0.3))) - (st_1465 * 15D)))), dx_1511)) - (((fsd_1469 * st_1465) * ToNum(dy_1513)) * 0.28)) - 50D) * cyb_1090)) + (ToNum(zp_1473) * syb_1091)))), ((V)(((cy_1466 + (ToNum(dy_1513) * (1D + (st_1465 * 0.75)))) - (st_1465 * 0.8)))), Arr(Arr(((V)((ToNum(rx_1515) * cyb_1090))), ((V)(0D))), Arr(((V)(0D)), ((V)((ToNum(ry_1517) * (1D + (st_1465 * 0.6)))))))), glob_1107);
}, 1, "", true)), "join", ref _mc1521[136], ((V)(" "))));
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "feet", ref _ic1474[926]), i_1463), "p", ref _ic1474[927]), ((V)("opacity")), ((V)(H423((0.9 * H417((cyb_1090 * 3D)))))));
SetK(keys_1135, ((V)((Truthy(i_1463) ? "footR" : "footL"))), Add(((V)((((-(ToNum(GetC(f_1462, "x", ref _ic1474[928])) - 50D)) * syb_1091) + (ToNum(z_1467) * cyb_1090)))), (!GetC(D_1070, "footK", ref _ic1474[930]).IsNullish ? GetC(D_1070, "footK", ref _ic1474[929]) : ((V)((-10D))))));
SetK(GetC(I_1067, "W", ref _ic1474[931]), ((V)((Truthy(i_1463) ? "footR" : "footL"))), Call(glob_1107, V.Undef, ((V)(X_1468)), ((V)(cy_1466))));
return default;
}, 2, "", true));
if (Truthy(GetC(E_1072, "crest", ref _ic1155[933]))) {
InvokeC(GetC(D_1070, "crest", ref _ic1155[942]), "forEach", ref _mc1388[138], Fn((V _arrowThis1530, int _argc1522, V C_1528, V i_1529, V _a1526, V _a1527, V[] _rest1523) => {
IC[] _ic1539 = _ic;
double a_1531 = 0;
double ca_1532 = 0;
double sa_1533 = 0;
V u0_1534 = default;
V v0_1535 = default;
double tu_1536 = 0;
double st_1537 = 0;
double ct_1538 = 0;
a_1531 = (((ToNum(Add((GetC(P_1068, "earL", ref _ic1539[934]) is var _t1540 && Truthy(_t1540) ? _t1540 : ((V)(0D))), (GetC(P_1068, "earR", ref _ic1539[935]) is var _t1541 && Truthy(_t1541) ? _t1541 : ((V)(0D))))) / 2D) * ToNum((!GetC(C_1528, "k", ref _ic1539[937]).IsNullish ? GetC(C_1528, "k", ref _ic1539[936]) : ((V)(1D))))) * D2R_11);
ca_1532 = FdLibm.Cos(a_1531);
sa_1533 = FdLibm.Sin(a_1531);
{ V _t1542 = GetC(C_1528, "root", ref _ic1539[938]);
{ V _t1543 = ListOf(_t1542);
{ V _t1544 = GetIdx(_t1543, 0D);
u0_1534 = _t1544; }
{ V _t1545 = GetIdx(_t1543, 1D);
v0_1535 = _t1545; }
} }
tu_1536 = (ToNum((GetC(C_1528, "turn", ref _ic1539[939]) is var _t1546 && Truthy(_t1546) ? _t1546 : ((V)(0D)))) * D2R_11);
st_1537 = FdLibm.Sin(tu_1536);
ct_1538 = FdLibm.Cos(tu_1536);
Call(set_1129, V.Undef, GetK(GetC(E_1072, "crest", ref _ic1539[940]), i_1529), ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1071, "crest", ref _ic1539[941]), i_1529), FnTup((V _arrowThis1555, int _argc1547, V u_1553, V v_1554, V _a1551, V _a1552, V[] _rest1548) => {
double du_1556 = 0;
double dv_1557 = 0;
double U_1558 = 0;
V V_1559 = default;
du_1556 = (ToNum(u_1553) - ToNum(u0_1534));
dv_1557 = (ToNum(v_1554) - ToNum(v0_1535));
U_1558 = (ToNum(Add(u0_1534, ((V)((du_1556 * ca_1532))))) - (dv_1557 * sa_1533));
V_1559 = Add(Add(v0_1535, ((V)((du_1556 * sa_1533)))), ((V)((dv_1557 * ca_1532))));
return CallT(sph_1115, V.Undef, Add(HX_1075, ((V)((U_1558 * st_1537)))), V_1559, ((V)(((-U_1558) * ct_1538))));
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
}
InvokeC(GetC(R_1071, "ears", ref _ic1155[1039]), "forEach", ref _mc1388[144], Fn((V _arrowThis1568, int _argc1560, V e_1566, V i_1567, V _a1564, V _a1565, V[] _rest1561) => {
MC[] _mc1643 = _mc;
IC[] _ic1582 = _ic;
double a_1569 = 0;
V px_1570 = default;
V py_1571 = default;
V S_1572 = default;
V pts_1573 = default;
V EP_1574 = default;
double lim_1575 = 0;
V zm_1576 = default;
V bend_1577 = default;
V ed_1578 = default;
V hdAt_1579 = default;
V tq_1580 = default;
Tup tb_1581 = default;
a_1569 = (ToNum((Truthy(GetC(e_1566, "flop", ref _ic1582[949])) ? ((V)((ToNum((LtN(GetC(e_1566, "side", ref _ic1582[945]), 0D) ? GetC(P_1068, "earL", ref _ic1582[943]) : ((V)((-ToNum(GetC(P_1068, "earR", ref _ic1582[944]))))))) * 0.9))) : (LtN(GetC(e_1566, "side", ref _ic1582[948]), 0D) ? ((V)((-ToNum(GetC(P_1068, "earL", ref _ic1582[946]))))) : GetC(P_1068, "earR", ref _ic1582[947])))) * D2R_11);
{ V _t1583 = GetC(e_1566, "pivot", ref _ic1582[950]);
{ V _t1584 = ListOf(_t1583);
{ V _t1585 = GetIdx(_t1584, 0D);
px_1570 = _t1585; }
{ V _t1586 = GetIdx(_t1584, 1D);
py_1571 = _t1586; }
} }
S_1572 = GetC(e_1566, "S", ref _ic1582[951]);
pts_1573 = (Truthy(GetC(e_1566, "__pt", ref _ic1582[956])) ? Seq(SetC(GetC(e_1566, "__pt", ref _ic1582[952]), "length", ((V)(0D)), ref _ic1582[953]), GetC(e_1566, "__pt", ref _ic1582[954])) : SetC(e_1566, "__pt", Arr(), ref _ic1582[955]));
EP_1574 = (GetC(e_1566, "__pp", ref _ic1582[957]) is var _t1587 && Truthy(_t1587) ? _t1587 : SetC(e_1566, "__pp", Arr(), ref _ic1582[958]));
lim_1575 = ((ToNum(SR_1078) * ToNum(SR_1078)) * 0.81);
if (Truthy(GetC(e_1566, "lobe", ref _ic1582[959]))) {
V lx_1588 = default;
V ly_1589 = default;
V la_1590 = default;
V lb_1591 = default;
V lc_1592 = default;
V lz_1593 = default;
V lr_1594 = default;
double ca_1595 = 0;
double sa_1596 = 0;
double vx_1597 = 0;
double vy_1598 = 0;
double cx_1599 = 0;
V cy_1600 = default;
double rr_1601 = 0;
double cr_1602 = 0;
double sr_1603 = 0;
V pv_1604 = default;
Tup C_1605 = default;
V ld_1606 = default;
double bk_1607 = 0;
V msh_1608 = default;
{ V _t1609 = GetC(e_1566, "lobe", ref _ic1582[960]);
{ V _t1610 = ListOf(_t1609);
{ V _t1611 = GetIdx(_t1610, 0D);
lx_1588 = _t1611; }
{ V _t1612 = GetIdx(_t1610, 1D);
ly_1589 = _t1612; }
{ V _t1613 = GetIdx(_t1610, 2D);
la_1590 = _t1613; }
{ V _t1614 = GetIdx(_t1610, 3D);
lb_1591 = _t1614; }
{ V _t1615 = GetIdx(_t1610, 4D);
lc_1592 = _t1615; }
{ V _t1616 = GetIdx(_t1610, 5D);
lz_1593 = _t1616; }
{ V _t1617 = GetIdx(_t1610, 6D);
lr_1594 = _t1617; }
} }
ca_1595 = FdLibm.Cos(a_1569);
sa_1596 = FdLibm.Sin(a_1569);
vx_1597 = (ToNum(lx_1588) - ToNum(px_1570));
vy_1598 = (ToNum(ly_1589) - ToNum(py_1571));
cx_1599 = (ToNum(Add(px_1570, ((V)((vx_1597 * ca_1595))))) - (vy_1598 * sa_1596));
cy_1600 = Add(Add(py_1571, ((V)((vx_1597 * sa_1596)))), ((V)((vy_1598 * ca_1595))));
rr_1601 = ((ToNum((lr_1594 is var _t1618 && Truthy(_t1618) ? _t1618 : ((V)(0D)))) * D2R_11) + a_1569);
cr_1602 = FdLibm.Cos(rr_1601);
sr_1603 = FdLibm.Sin(rr_1601);
pv_1604 = FnTup((V _arrowThis1628, int _argc1619, V x_1625, V y_1626, V z_1627, V _a1624, V[] _rest1620) => {
double z1_1629 = 0;
z1_1629 = (((-ToNum(x_1625)) * syh_1093) + (ToNum(z_1627) * cyh_1092));
return new Tup(((V)(((ToNum(x_1625) * cyh_1092) + (ToNum(z_1627) * syh_1093)))), ((V)(((ToNum(y_1626) * cp_1094) - ((z1_1629 * sp_1095) * KY_1081)))));
return default;
}, 3, "", true);
C_1605 = CallT(pv_1604, V.Undef, ((V)((cx_1599 - ToNum(HX_1075)))), ((V)((ToNum(cy_1600) - ToNum(HY_1076)))), (lz_1593 is var _t1630 && Truthy(_t1630) ? _t1630 : ((V)(0D))));
ld_1606 = Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_1075, C_1605.Get(0)), Add(HY_1076, C_1605.Get(1)), Arr(Call(pv_1604, V.Undef, ((V)((ToNum(la_1590) * cr_1602))), ((V)((ToNum(la_1590) * sr_1603))), ((V)(0D))), Call(pv_1604, V.Undef, ((V)(((-ToNum(lb_1591)) * sr_1603))), ((V)((ToNum(lb_1591) * cr_1602))), ((V)(0D))), Call(pv_1604, V.Undef, ((V)(0D)), ((V)(0D)), lc_1592))), headT_1113);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "ears", ref _ic1582[961]), i_1567), "o", ref _ic1582[962]), ((V)("d")), ld_1606);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "ears", ref _ic1582[963]), i_1567), "clip", ref _ic1582[964]), ((V)("d")), ld_1606);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "ears", ref _ic1582[965]), i_1567), "n", ref _ic1582[966]), ((V)("opacity")), ((V)(0D)));
bk_1607 = (1D - H417(((((-ToNum(GetC(e_1566, "side", ref _ic1582[967]))) * syh_1093) - 0.2) / 0.35)));
msh_1608 = ((V)(JsStrBuf.Begin().S("translate(").N(H423((((((-ToNum(GetC(e_1566, "side", ref _ic1582[968]))) * ((cyh_1092 < 0D) ? (-1D) : 1D)) * (1D - bk_1607)) * 2D) * ToNum(Add(la_1590, lb_1591))))).S(" 0)").End()));
InvokeC((GetC(GetK(GetC(E_1072, "ears", ref _ic1582[970]), i_1567), "mk", ref _ic1582[971]) is var _t1642 && Truthy(_t1642) ? _t1642 : Arr()), "forEach", ref _mc1643[140], Fn((V _arrowThis1639, int _argc1631, V m_1637, V j_1638, V _a1635, V _a1636, V[] _rest1632) => {
MC[] _mc1641 = _mc;
IC[] _ic1640 = _ic;
Call(set_1129, V.Undef, m_1637, ((V)("d")), (Truthy(j_1638) ? InvokeC(GetC(E_1072, "body", ref _ic1640[969]), "getAttribute", ref _mc1641[139], ((V)("d"))) : skD_1132));
Call(set_1129, V.Undef, m_1637, ((V)("transform")), msh_1608);
return default;
}, 2, "", true));
SetK(keys_1135, ((V)((Truthy(i_1567) ? "earR" : "earL"))), ((V)(2.5)));
SetK(GetC(I_1067, "W", ref _ic1582[972]), ((V)((Truthy(i_1567) ? "earR" : "earL"))), Call(headT_1113, V.Undef, Add(HX_1075, C_1605.Get(0)), Add(Add(HY_1076, C_1605.Get(1)), ((V)((ToNum(lb_1591) * 0.8))))));
return default;
}
zm_1576 = Fn((V _arrowThis1652, int _argc1644, V x_1650, V y_1651, V _a1648, V _a1649, V[] _rest1645) => {
IC[] _ic1656 = _ic;
double dx_1653 = 0;
double dy_1654 = 0;
double q_1655 = 0;
dx_1653 = (ToNum(x_1650) - ToNum(HX_1075));
dy_1654 = (ToNum(y_1651) - ToNum(HY_1076));
q_1655 = ((1D - ((dx_1653 / ToNum(SR_1078)) * (dx_1653 / ToNum(SR_1078)))) - ((dy_1654 / ToNum(SRY_1080)) * (dy_1654 / ToNum(SRY_1080))));
return ((V)((Truthy(GetC(e_1566, "flop", ref _ic1656[973])) ? ((q_1655 > 0D) ? ((0.12 * ToNum(SR_1078)) * System.Math.Sqrt(q_1655)) : 1D) : ((q_1655 > 0D) ? (((-0.35) * ToNum(SR_1078)) * System.Math.Sqrt(q_1655)) : 0D))));
return default;
}, 2, "", true);
bend_1577 = FnTup((V _arrowThis1666, int _argc1657, V x_1663, V y_1664, V w_1665, V _a1662, V[] _rest1658) => {
double vx_1667 = 0;
double vy_1668 = 0;
double c_1669 = 0;
double s_1670 = 0;
vx_1667 = (ToNum(x_1663) - ToNum(px_1570));
vy_1668 = (ToNum(y_1664) - ToNum(py_1571));
c_1669 = FdLibm.Cos((a_1569 * ToNum(w_1665)));
s_1670 = FdLibm.Sin((a_1569 * ToNum(w_1665)));
return new Tup(((V)((ToNum(Add(px_1570, ((V)((vx_1667 * c_1669))))) - (vy_1668 * s_1670)))), Add(Add(py_1571, ((V)((vx_1667 * s_1670)))), ((V)((vy_1668 * c_1669)))));
return default;
}, 3, "", true);
{
foreach (V _k1671 in new JsIter(GetC(S_1572, "secs", ref _ic1582[974]))) {
V q_1672 = default;
q_1672 = _k1671;
double w_1673 = 0;
double c_1674 = 0;
double s_1675 = 0;
double nx_1676 = 0;
double ny_1677 = 0;
V cx_1678 = default;
V cy_1679 = default;
w_1673 = Pow(ToNum(GetC(q_1672, "s", ref _ic1582[975])), 1.3);
c_1674 = FdLibm.Cos((a_1569 * w_1673));
s_1675 = FdLibm.Sin((a_1569 * w_1673));
nx_1676 = ((ToNum(GetC(S_1572, "nx", ref _ic1582[976])) * c_1674) - (ToNum(GetC(S_1572, "ny", ref _ic1582[977])) * s_1675));
ny_1677 = ((ToNum(GetC(S_1572, "nx", ref _ic1582[978])) * s_1675) + (ToNum(GetC(S_1572, "ny", ref _ic1582[979])) * c_1674));
{ Tup _t1680 = CallT(bend_1577, V.Undef, GetC(q_1672, "cx", ref _ic1582[980]), GetC(q_1672, "cy", ref _ic1582[981]), ((V)(w_1673))).Listed();
cx_1678 = _t1680.Get(0);
cy_1679 = _t1680.Get(1);
}
{
double k_1681 = 0;
k_1681 = 0D;
while (true) {
if (!((k_1681 < 14D))) break;
double f_1683 = 0;
double cf_1684 = 0;
V X_1685 = default;
V Y_1686 = default;
double Z_1687 = 0;
double dx_1688 = 0;
double dy_1689 = 0;
f_1683 = ((k_1681 / 14D) * TAU_12);
cf_1684 = FdLibm.Cos(f_1683);
X_1685 = Add(cx_1678, ((V)(((nx_1676 * ToNum(GetC(q_1672, "hw", ref _ic1582[982]))) * cf_1684))));
Y_1686 = Add(cy_1679, ((V)(((ny_1677 * ToNum(GetC(q_1672, "hw", ref _ic1582[983]))) * cf_1684))));
if (!(Truthy(GetC(e_1566, "flop", ref _ic1582[984])))) {
double wr_1690 = 0;
wr_1690 = (1D - H417(((ToNum(GetC(q_1672, "s", ref _ic1582[985])) - 0.08) / 0.3)));
if ((wr_1690 > 0D)) {
double dx0_1691 = 0;
double dy0_1692 = 0;
double rr_1693 = 0;
dx0_1691 = (ToNum(X_1685) - ToNum(HX_1075));
dy0_1692 = (ToNum(Y_1686) - ToNum(HY_1076));
rr_1693 = Hypot((dx0_1691 / ToNum(SR_1078)), (dy0_1692 / ToNum(SRY_1080)));
if ((rr_1693 > 0.94)) {
double r1_1694 = 0;
r1_1694 = (0.94 + ((rr_1693 - 0.94) * (1D - wr_1690)));
X_1685 = Add(HX_1075, ((V)(((dx0_1691 * r1_1694) / rr_1693))));
Y_1686 = Add(HY_1076, ((V)(((dy0_1692 * r1_1694) / rr_1693))));
}
}
}
Z_1687 = ((ToNum(Call(zm_1576, V.Undef, X_1685, Y_1686)) - (ToNum(GetC(q_1672, "hd", ref _ic1582[986])) * 0.15)) + (ToNum(GetC(q_1672, "hd", ref _ic1582[987])) * FdLibm.Sin(f_1683)));
dx_1688 = (ToNum(X_1685) - ToNum(HX_1075));
dy_1689 = (ToNum(Y_1686) - ToNum(HY_1076));
if (Truthy((GetC(e_1566, "flop", ref _ic1582[988]) is var _t1695 && Truthy(_t1695) ? _t1695 : ((((((dx_1688 / ToNum(SR_1078)) * (dx_1688 / ToNum(SR_1078))) + ((dy_1689 / ToNum(SRY_1080)) * (dy_1689 / ToNum(SRY_1080)))) + ((Z_1687 / ToNum(SR_1078)) * (Z_1687 / ToNum(SR_1078)))) >= 0.81) ? V.True : V.False)))) {
V sx_1696 = default;
V sy_1697 = default;
V j_1698 = default;
V q_1699 = default;
{ Tup _t1700 = CallT(sph_1115, V.Undef, X_1685, Y_1686, ((V)(Z_1687))).Listed();
sx_1696 = _t1700.Get(0);
sy_1697 = _t1700.Get(1);
}
j_1698 = GetLen(pts_1573);
q_1699 = GetK(EP_1574, j_1698);
if (!(Truthy(q_1699))) {
SetK(EP_1574, j_1698, (q_1699 = Arr(((V)(0D)), ((V)(0D)))));
}
SetIdx(q_1699, 0D, sx_1696);
SetIdx(q_1699, 1D, sy_1697);
PushC(pts_1573, ref _mc1643[141], q_1699);
}
k_1681++;
}
}
}
}
ed_1578 = Call(closedD_36, V.Undef, Call(hull_35, V.Undef, pts_1573));
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "ears", ref _ic1582[989]), i_1567), "o", ref _ic1582[990]), ((V)("d")), ed_1578);
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "ears", ref _ic1582[991]), i_1567), "clip", ref _ic1582[992]), ((V)("d")), ed_1578);
hdAt_1579 = Fn((V _arrowThis1708, int _argc1701, V s_1707, V _a1704, V _a1705, V _a1706, V[] _rest1702) => {
IC[] _ic1714 = _ic;
V L_1709 = default;
double j_1710 = 0;
V A_1711 = default;
V B_1712 = default;
double u_1713 = 0;
L_1709 = GetC(S_1572, "secs", ref _ic1714[993]);
j_1710 = 0D;
while (((j_1710 < (ToNum(GetLen(L_1709)) - 2D)) && Lt(GetC(GetIdx(L_1709, (j_1710 + 1D)), "s", ref _ic1714[994]), s_1707))) {
j_1710++;
}
A_1711 = GetIdx(L_1709, j_1710);
B_1712 = (GetIdx(L_1709, (j_1710 + 1D)) is var _t1715 && Truthy(_t1715) ? _t1715 : A_1711);
u_1713 = (Gt(GetC(B_1712, "s", ref _ic1714[998]), GetC(A_1711, "s", ref _ic1714[999])) ? H419(((ToNum(s_1707) - ToNum(GetC(A_1711, "s", ref _ic1714[995]))) / (ToNum(GetC(B_1712, "s", ref _ic1714[996])) - ToNum(GetC(A_1711, "s", ref _ic1714[997])))), 0D, 1D) : 0D);
return Call(lerp_15, V.Undef, GetC(A_1711, "hd", ref _ic1714[1002]), GetC(B_1712, "hd", ref _ic1714[1003]), ((V)(u_1713)));
return default;
}, 1, "", true);
if (Truthy(GetC(e_1566, "n", ref _ic1582[1004]))) {
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "ears", ref _ic1582[1005]), i_1567), "n", ref _ic1582[1006]), ((V)("d")), Call(toD_32, V.Undef, GetC(e_1566, "n", ref _ic1582[1007]), FnTup((V _arrowThis1724, int _argc1716, V x_1722, V y_1723, V _a1720, V _a1721, V[] _rest1717) => {
IC[] _ic1729 = _ic;
double s_1725 = 0;
V hd_1726 = default;
V bx_1727 = default;
V by_1728 = default;
s_1725 = H419(((((ToNum(x_1722) - ToNum(px_1570)) * ToNum(GetC(e_1566, "ux", ref _ic1729[1008]))) + ((ToNum(y_1723) - ToNum(py_1571)) * ToNum(GetC(e_1566, "uy", ref _ic1729[1009])))) / ToNum(GetC(S_1572, "amax", ref _ic1729[1010]))), 0D, 1D);
hd_1726 = Call(hdAt_1579, V.Undef, ((V)(s_1725)));
{ Tup _t1730 = CallT(bend_1577, V.Undef, x_1722, y_1723, ((V)(Pow(s_1725, 1.3)))).Listed();
bx_1727 = _t1730.Get(0);
by_1728 = _t1730.Get(1);
}
return CallT(sph_1115, V.Undef, bx_1727, by_1728, ((V)(((ToNum(Call(zm_1576, V.Undef, bx_1727, by_1728)) - (ToNum(hd_1726) * 0.15)) + (ToNum(hd_1726) * 0.85)))));
return default;
}, 2, "", true)));
}
Call(set_1129, V.Undef, GetC(GetK(GetC(E_1072, "ears", ref _ic1582[1011]), i_1567), "n", ref _ic1582[1012]), ((V)("opacity")), ((V)(H423((0.8 * H417(((cyh_1092 * cp_1094) * 3D)))))));
SetK(keys_1135, ((V)((Truthy(i_1567) ? "earR" : "earL"))), (Truthy(GetC(e_1566, "behind", ref _ic1582[1014])) ? ((V)((-99D))) : Add(Call(sphZ_1116, V.Undef, px_1570, py_1571, Call(zm_1576, V.Undef, px_1570, py_1571)), ((V)((Truthy(GetC(e_1566, "flop", ref _ic1582[1013])) ? 2.5 : 1D))))));
if (Truthy((((GetC(D_1070, "earSlide", ref _ic1582[1015]) is var _t1731 && !Truthy(_t1731) ? _t1731 : GetC(GetK(GetC(E_1072, "ears", ref _ic1582[1016]), i_1567), "mk", ref _ic1582[1017])) is var _t1732 && !Truthy(_t1732) ? _t1732 : (!(Truthy(GetC(e_1566, "flop", ref _ic1582[1018]))) ? V.True : V.False)) is var _t1733 && !Truthy(_t1733) ? _t1733 : (!(Truthy(GetC(e_1566, "behind", ref _ic1582[1019]))) ? V.True : V.False)))) {
V dz_1734 = default;
double bk_1735 = 0;
Tup P0_1736 = default;
Tup HC_1737 = default;
double vx_1738 = 0;
double vy_1739 = 0;
V vl_1740 = default;
double dd_1741 = 0;
dz_1734 = Call(sphZ_1116, V.Undef, px_1570, py_1571, Call(zm_1576, V.Undef, px_1570, py_1571));
bk_1735 = (1D - H417((ToNum(Add(dz_1734, ((V)(2D)))) / 12D)));
P0_1736 = CallT(sph_1115, V.Undef, px_1570, py_1571, Call(zm_1576, V.Undef, px_1570, py_1571));
HC_1737 = CallT(headT_1113, V.Undef, HX_1075, HY_1076);
vx_1738 = (ToNum(HC_1737.Get(0)) - ToNum(P0_1736.Get(0)));
vy_1739 = (ToNum(HC_1737.Get(1)) - ToNum(P0_1736.Get(1)));
vl_1740 = (((V)(Hypot(vx_1738, vy_1739))) is var _t1742 && Truthy(_t1742) ? _t1742 : ((V)(1D)));
dd_1741 = (((1D - bk_1735) * 2.2) * ToNum(GetC(S_1572, "amax", ref _ic1582[1020])));
InvokeC(GetC(GetK(GetC(E_1072, "ears", ref _ic1582[1022]), i_1567), "mk", ref _ic1582[1023]), "forEach", ref _mc1643[143], Fn((V _arrowThis1751, int _argc1743, V m_1749, V j_1750, V _a1747, V _a1748, V[] _rest1744) => {
MC[] _mc1753 = _mc;
IC[] _ic1752 = _ic;
Call(set_1129, V.Undef, m_1749, ((V)("d")), (Truthy(j_1750) ? InvokeC(GetC(E_1072, "body", ref _ic1752[1021]), "getAttribute", ref _mc1753[142], ((V)("d"))) : skD_1132));
Call(set_1129, V.Undef, m_1749, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(((vx_1738 / ToNum(vl_1740)) * dd_1741))).S(" ").N(H423(((vy_1739 / ToNum(vl_1740)) * dd_1741))).S(")").End())));
Call(set_1129, V.Undef, m_1749, ((V)("stroke-opacity")), ((V)(H423((1D - H417((dd_1741 / 2D)))))));
return default;
}, 2, "", true));
SetK(keys_1135, ((V)((Truthy(i_1567) ? "earR" : "earL"))), ((V)(2.5)));
}
if (Truthy((GetC(D_1070, "earK", ref _ic1582[1024]) is var _t1754 && !Truthy(_t1754) ? _t1754 : (!(Truthy(GetC(e_1566, "behind", ref _ic1582[1025]))) ? V.True : V.False)))) {
V k_1755 = default;
double hf_1756 = 0;
k_1755 = Add(GetK(keys_1135, ((V)((Truthy(i_1567) ? "earR" : "earL")))), GetC(D_1070, "earK", ref _ic1582[1026]));
hf_1756 = (cyh_1092 * cp_1094);
if (!GetC(D_1070, "earF", ref _ic1582[1027]).IsNullish) {
if (Truthy(GetC(I_1067, "eBk", ref _ic1582[1028]))) {
if (Gt(((V)(hf_1756)), Add(GetC(D_1070, "earF", ref _ic1582[1029]), ((V)(0.05))))) {
SetC(I_1067, "eBk", ((V)(0D)), ref _ic1582[1030]);
}
} else {
if ((hf_1756 < (ToNum(GetC(D_1070, "earF", ref _ic1582[1031])) - 0.05))) {
SetC(I_1067, "eBk", ((V)(1D)), ref _ic1582[1032]);
}
}
}
SetK(keys_1135, ((V)((Truthy(i_1567) ? "earR" : "earL"))), ((GtN(k_1755, 1.35) && !(Truthy(GetC(I_1067, "eBk", ref _ic1582[1033])))) ? k_1755 : ((V)((-40D)))));
}
tq_1580 = GetIdx(GetC(S_1572, "secs", ref _ic1582[1034]), (ToNum(GetLen(GetC(S_1572, "secs", ref _ic1582[1035]))) - 1D));
tb_1581 = CallT(bend_1577, V.Undef, GetC(tq_1580, "cx", ref _ic1582[1036]), GetC(tq_1580, "cy", ref _ic1582[1037]), ((V)(1D)));
SetK(GetC(I_1067, "W", ref _ic1582[1038]), ((V)((Truthy(i_1567) ? "earR" : "earL"))), Call(sph_1115, V.Undef, tb_1581.Get(0), tb_1581.Get(1), ((V)(0D))));
return default;
}, 2, "", true));
KIN_1137 = Fn((V _arrowThis1765, int _argc1757, V X_1763, V Y_1764, V _a1761, V _a1762, V[] _rest1758) => {
IC[] _ic1770 = _ic;
double e_1766 = 0;
V a_1767 = default;
double m_1768 = 0;
V d_1769 = default;
e_1766 = (1D - ToNum((GetC(I_1067, "noStr", ref _ic1770[1040]) is var _t1771 && Truthy(_t1771) ? _t1771 : ((V)(0D)))));
if ((e_1766 < 0.01)) {
return X_1763;
}
a_1767 = CallT(glob_1107, V.Undef, X_1763, Y_1764).Get(0);
m_1768 = 11D;
if ((GeN(a_1767, m_1768) && LeN(a_1767, (100D - m_1768)))) {
return X_1763;
}
d_1769 = (((V)((ToNum(CallT(glob_1107, V.Undef, Add(X_1763, ((V)(1D))), Y_1764).Get(0)) - ToNum(a_1767)))) is var _t1772 && Truthy(_t1772) ? _t1772 : ((V)(1D)));
return Add(X_1763, ((V)(((e_1766 * ((LtN(a_1767, m_1768) ? m_1768 : (100D - m_1768)) - ToNum(a_1767))) / ToNum(d_1769)))));
return default;
}, 2, "", true);
if (Truthy(GetC(D_1070, "wing", ref _ic1155[1041]))) {
InvokeC(GetC(R_1071, "arms", ref _ic1155[1068]), "forEach", ref _mc1388[145], Fn((V _arrowThis1781, int _argc1773, V a_1779, V i_1780, V _a1777, V _a1778, V[] _rest1774) => {
IC[] _ic1807 = _ic;
V WG_1782 = default;
V sd_1783 = default;
V Lf_1784 = default;
double av_1785 = 0;
double o_1786 = 0;
double co_1787 = 0;
double so_1788 = 0;
double om_1789 = 0;
double lm_1790 = 0;
double cw_1791 = 0;
double sw_1792 = 0;
double cl_1793 = 0;
double sl_1794 = 0;
V ro_1795 = default;
V ry0_1796 = default;
V rz0_1797 = default;
double xr_1798 = 0;
V rot_1799 = default;
V W3_1800 = default;
V P3_1801 = default;
Tup Nv_1802 = default;
double nd_1803 = 0;
Tup C_1804 = default;
double dC_1805 = 0;
V bz0_1806 = default;
WG_1782 = GetC(D_1070, "wing", ref _ic1807[1042]);
sd_1783 = GetC(a_1779, "side", ref _ic1807[1043]);
Lf_1784 = (LtN(sd_1783, 0D) ? V.True : V.False);
av_1785 = H419((ToNum((Truthy(Lf_1784) ? GetC(P_1068, "armL", ref _ic1807[1044]) : GetC(P_1068, "armR", ref _ic1807[1045]))) - (ToNum((Truthy(Lf_1784) ? GetC(P_1068, "hLy", ref _ic1807[1046]) : GetC(P_1068, "hRy", ref _ic1807[1047]))) * 2D)), (-40D), 170D);
o_1786 = (ToNum((GetC(WG_1782, "out", ref _ic1807[1048]) is var _t1808 && Truthy(_t1808) ? _t1808 : ((V)(0D)))) * D2R_11);
co_1787 = FdLibm.Cos(o_1786);
so_1788 = FdLibm.Sin(o_1786);
om_1789 = (ToNum(Add((GetC(WG_1782, "rest", ref _ic1807[1049]) is var _t1809 && Truthy(_t1809) ? _t1809 : ((V)(0D))), ((V)(((90D - ToNum((GetC(WG_1782, "rest", ref _ic1807[1050]) is var _t1810 && Truthy(_t1810) ? _t1810 : ((V)(0D))))) * H417((av_1785 / 60D))))))) * D2R_11);
lm_1790 = (((av_1785 > 30D) ? ((av_1785 - 30D) * 0.9) : ((av_1785 < 0D) ? (av_1785 * 0.4) : 0D)) * D2R_11);
cw_1791 = FdLibm.Cos(om_1789);
sw_1792 = FdLibm.Sin(om_1789);
cl_1793 = FdLibm.Cos(lm_1790);
sl_1794 = FdLibm.Sin(lm_1790);
{ V _t1811 = GetC(WG_1782, "root", ref _ic1807[1051]);
{ V _t1812 = ListOf(_t1811);
{ V _t1813 = GetIdx(_t1812, 0D);
ro_1795 = _t1813; }
{ V _t1814 = GetIdx(_t1812, 1D);
ry0_1796 = _t1814; }
{ V _t1815 = GetIdx(_t1812, 2D);
rz0_1797 = _t1815; }
} }
xr_1798 = ((50D + (ToNum(sd_1783) * ToNum(Add(ro_1795, (!GetC(D_1070, "armGap", ref _ic1807[1053]).IsNullish ? GetC(D_1070, "armGap", ref _ic1807[1052]) : ((V)((-1D)))))))) + (ToNum((Truthy(Lf_1784) ? GetC(P_1068, "hLx", ref _ic1807[1054]) : ((V)((-ToNum(GetC(P_1068, "hRx", ref _ic1807[1055]))))))) * 0.3));
rot_1799 = FnTup((V _arrowThis1825, int _argc1816, V x0_1822, V y0_1823, V z0_1824, V _a1821, V[] _rest1817) => {
double x1_1826 = 0;
double z1_1827 = 0;
x1_1826 = ((ToNum(x0_1822) * cw_1791) - ((ToNum(sd_1783) * ToNum(z0_1824)) * sw_1792));
z1_1827 = (((ToNum(sd_1783) * ToNum(x0_1822)) * sw_1792) + (ToNum(z0_1824) * cw_1791));
return new Tup(((V)(((x1_1826 * cl_1793) + ((ToNum(sd_1783) * ToNum(y0_1823)) * sl_1794)))), ((V)(((((-ToNum(sd_1783)) * x1_1826) * sl_1794) + (ToNum(y0_1823) * cl_1793)))), ((V)(z1_1827)));
return default;
}, 3, "", true);
W3_1800 = FnTup((V _arrowThis1837, int _argc1828, V A_1834, V B_1835, V bu_1836, V _a1833, V[] _rest1829) => {
V x_1838 = default;
V y_1839 = default;
V z_1840 = default;
{ Tup _t1841 = CallT(rot_1799, V.Undef, ((V)((ToNum(sd_1783) * ((ToNum(B_1835) * so_1788) + (ToNum(bu_1836) * co_1787))))), ((V)(((ToNum(B_1835) * co_1787) - (ToNum(bu_1836) * so_1788)))), ((V)((-ToNum(A_1834))))).Listed();
x_1838 = _t1841.Get(0);
y_1839 = _t1841.Get(1);
z_1840 = _t1841.Get(2);
}
return new Tup(Add(((V)(xr_1798)), x_1838), Add(ry0_1796, y_1839), Add(rz0_1797, z_1840));
return default;
}, 3, "", true);
P3_1801 = FnTup((V _arrowThis1850, int _argc1842, V A_1848, V B_1849, V _a1846, V _a1847, V[] _rest1843) => {
IC[] _ic1855 = _ic;
V x_1851 = default;
V y_1852 = default;
V z_1853 = default;
{ Tup _t1854 = CallT(W3_1800, V.Undef, A_1848, B_1849, ((V)((ToNum((GetC(WG_1782, "bulge", ref _ic1855[1056]) is var _t1856 && Truthy(_t1856) ? _t1856 : ((V)(0D)))) * Max(0D, ((1D - Pow(((ToNum(A_1848) - 10D) / 12D), 2D)) - Pow(((ToNum(B_1849) - 3D) / 7D), 2D))))))).Listed();
x_1851 = _t1854.Get(0);
y_1852 = _t1854.Get(1);
z_1853 = _t1854.Get(2);
}
return CallT(glob_1107, V.Undef, ((V)(((50D + ((ToNum(x_1851) - 50D) * cya_1087)) + (ToNum(z_1853) * sya_1088)))), y_1852);
return default;
}, 2, "", true);
Nv_1802 = CallT(rot_1799, V.Undef, ((V)((ToNum(sd_1783) * co_1787))), ((V)((-so_1788))), ((V)(0D)));
nd_1803 = (((-ToNum(Nv_1802.Get(0))) * sya_1088) + (ToNum(Nv_1802.Get(2)) * cya_1087));
C_1804 = CallT(W3_1800, V.Undef, ((V)(10D)), ((V)(3D)), ((V)(0D)));
dC_1805 = (((-(ToNum(C_1804.Get(0)) - 50D)) * sya_1088) + (ToNum(C_1804.Get(2)) * cya_1087));
bz0_1806 = (Truthy(GetC(D_1070, "body3", ref _ic1807[1059])) ? GetI(GetC(GetC(D_1070, "body3", ref _ic1807[1057]), "c", ref _ic1807[1058]), 2) : ((V)(0D)));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "arms", ref _ic1807[1060]), i_1780), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "wing", ref _ic1807[1061]), P3_1801));
if (Truthy(GetC(E_1072, "wingF", ref _ic1807[1062]))) {
Call(set_1129, V.Undef, GetK(GetC(E_1072, "wingF", ref _ic1807[1063]), i_1780), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "wingF", ref _ic1807[1064]), P3_1801));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "wingF", ref _ic1807[1065]), i_1780), ((V)("opacity")), ((V)(H423((0.8 * H417(((System.Math.Abs(nd_1803) * 3D) - 0.3)))))));
}
Call(set_1129, V.Undef, GetK(GetC(E_1072, "armT", ref _ic1807[1066]), i_1780), ((V)("opacity")), ((V)(0D)));
SetK(keys_1135, ((V)((Truthy(i_1780) ? "armR" : "armL"))), ((V)((dC_1805 - (ToNum(bz0_1806) * cya_1087)))));
SetK(GetC(I_1067, "W", ref _ic1807[1067]), ((V)((Truthy(Lf_1784) ? "pawL" : "pawR"))), Call(P3_1801, V.Undef, ((V)(19D)), ((V)(4D))));
return default;
}, 2, "", true));
} else {
InvokeC(GetC(R_1071, "arms", ref _ic1155[1142]), "forEach", ref _mc1388[148], Fn((V _arrowThis1865, int _argc1857, V a_1863, V i_1864, V _a1861, V _a1862, V[] _rest1858) => {
MC[] _mc1912 = _mc;
IC[] _ic1906 = _ic;
V Lf_1866 = default;
V av_1867 = default;
double @base_1868 = 0;
double wr_1869 = 0;
double ang_1870 = 0;
double c_1871 = 0;
double s_1872 = 0;
V px_1873 = default;
V py_1874 = default;
double vx_1875 = 0;
double vy_1876 = 0;
V mhx_1877 = default;
V mhy_1878 = default;
V hy_1879 = default;
V hz_1880 = default;
V cx_1881 = default;
V cy_1882 = default;
V z_1883 = default;
double gx_1884 = 0;
double sx_1885 = 0;
V sy0_1886 = default;
double ddx_1887 = 0;
double ddy_1888 = 0;
double len_1889 = 0;
double nsA_1890 = 0;
double r0_1891 = 0;
double c0_1892 = 0;
double s0_1893 = 0;
V ax_1894 = default;
V PX_1895 = default;
Tup Sw_1896 = default;
V Pw_1897 = default;
double mx_1898 = 0;
double my_1899 = 0;
double tx_1900 = 0;
double ty_1901 = 0;
V tl_1902 = default;
double nx_1903 = 0;
double ny_1904 = 0;
double bu_1905 = 0;
Lf_1866 = (LtN(GetC(a_1863, "side", ref _ic1906[1069]), 0D) ? V.True : V.False);
av_1867 = (Truthy(Lf_1866) ? GetC(P_1068, "armL", ref _ic1906[1070]) : GetC(P_1068, "armR", ref _ic1906[1071]));
@base_1868 = (Truthy(Lf_1866) ? 20D : (-20D));
wr_1869 = H417((System.Math.Abs(ToNum(av_1867)) / 45D));
ang_1870 = (ToNum(Add((Truthy(Lf_1866) ? GetC(P_1068, "armL", ref _ic1906[1072]) : ((V)((-ToNum(GetC(P_1068, "armR", ref _ic1906[1073])))))), ((V)(((@base_1868 - ToNum(GetI(GetC(a_1863, "e", ref _ic1906[1074]), 4))) * wr_1869))))) * D2R_11);
c_1871 = FdLibm.Cos(ang_1870);
s_1872 = FdLibm.Sin(ang_1870);
{ V _t1907 = GetC(a_1863, "pivot", ref _ic1906[1075]);
{ V _t1908 = ListOf(_t1907);
{ V _t1909 = GetIdx(_t1908, 0D);
px_1873 = _t1909; }
{ V _t1910 = GetIdx(_t1908, 1D);
py_1874 = _t1910; }
} }
vx_1875 = (ToNum(GetI(GetC(a_1863, "e", ref _ic1906[1076]), 0)) - ToNum(px_1873));
vy_1876 = (ToNum(GetI(GetC(a_1863, "e", ref _ic1906[1077]), 1)) - ToNum(py_1874));
{ Tup _t1911 = (Truthy(GetC(I_1067, "mapHand", ref _ic1906[1078])) ? Tup.Of(InvokeC(I_1067, "mapHand", ref _mc1912[146], (Truthy(Lf_1866) ? GetC(P_1068, "hLx", ref _ic1906[1079]) : ((V)((-ToNum(GetC(P_1068, "hRx", ref _ic1906[1080])))))), (Truthy(Lf_1866) ? GetC(P_1068, "hLy", ref _ic1906[1081]) : GetC(P_1068, "hRy", ref _ic1906[1082])))) : new Tup(((V)((ToNum((Truthy(Lf_1866) ? GetC(P_1068, "hLx", ref _ic1906[1083]) : ((V)((-ToNum(GetC(P_1068, "hRx", ref _ic1906[1084]))))))) * ToNum((GetC(I_1067, "hkx", ref _ic1906[1085]) is var _t1913 && Truthy(_t1913) ? _t1913 : ((V)(1D))))))), (Truthy(Lf_1866) ? GetC(P_1068, "hLy", ref _ic1906[1086]) : GetC(P_1068, "hRy", ref _ic1906[1087])))).Listed();
mhx_1877 = _t1911.Get(0);
mhy_1878 = _t1911.Get(1);
}
hy_1879 = mhy_1878;
hz_1880 = (Truthy(Lf_1866) ? GetC(P_1068, "hLz", ref _ic1906[1088]) : GetC(P_1068, "hRz", ref _ic1906[1089]));
cx_1881 = Add(Add(Add(Add(((V)((ToNum(Add(px_1873, ((V)((vx_1875 * c_1871))))) - (vy_1876 * s_1872)))), (Truthy(Lf_1866) ? mhx_1877 : ((V)((-ToNum(mhx_1877)))))), ((V)((ToNum((GetC(I_1067, "ed", ref _ic1906[1090]) is var _t1914 && Truthy(_t1914) ? _t1914 : ((V)(0D)))) * 0.35)))), ((V)((Truthy(GetC(I_1067, "mapHand", ref _ic1906[1092])) ? ((ToNum(GetC(a_1863, "side", ref _ic1906[1091])) * 7D) * wr_1869) : 0D)))), ((V)(((ToNum(GetC(a_1863, "side", ref _ic1906[1093])) * ToNum((!GetC(D_1070, "armGap", ref _ic1906[1095]).IsNullish ? GetC(D_1070, "armGap", ref _ic1906[1094]) : ((V)((-1D)))))) * (1D - H417((Max(0D, ToNum(mhx_1877)) / 8D)))))));
cy_1882 = Add(Add(Add(py_1874, ((V)((vx_1875 * s_1872)))), ((V)((vy_1876 * c_1871)))), hy_1879);
z_1883 = Add(Add((!GetC(D_1070, "armZ", ref _ic1906[1097]).IsNullish ? GetC(D_1070, "armZ", ref _ic1906[1096]) : ((V)(9D))), hz_1880), ((V)((Max(0D, (-ToNum(hy_1879))) * 0.25))));
gx_1884 = ((ToNum(GetC(a_1863, "side", ref _ic1906[1098])) * ToNum((!GetC(D_1070, "armGap", ref _ic1906[1100]).IsNullish ? GetC(D_1070, "armGap", ref _ic1906[1099]) : ((V)((-1D)))))) * (1D - H417((Max(0D, ToNum(mhx_1877)) / 8D))));
sx_1885 = (ToNum(px_1873) - (ToNum(GetC(a_1863, "side", ref _ic1906[1101])) * 1.2));
sy0_1886 = Add(py_1874, ((V)(1.5)));
ddx_1887 = ((ToNum(cx_1881) - gx_1884) - sx_1885);
ddy_1888 = (ToNum(cy_1882) - ToNum(sy0_1886));
len_1889 = Hypot(ddx_1887, ddy_1888);
nsA_1890 = ((ARMX_20 > 0D) ? 0D : Max(ToNum((GetC(I_1067, "airNS", ref _ic1906[1102]) is var _t1915 && Truthy(_t1915) ? _t1915 : ((V)(0D)))), ToNum((GetC(I_1067, "noStr", ref _ic1906[1103]) is var _t1916 && Truthy(_t1916) ? _t1916 : ((V)(0D))))));
if (((nsA_1890 > 0.001) && (len_1889 > 8D))) {
double f_1917 = 0;
f_1917 = ((len_1889 + ((8D - len_1889) * nsA_1890)) / len_1889);
ddx_1887 = (ddx_1887 * f_1917);
ddy_1888 = (ddy_1888 * f_1917);
len_1889 = (len_1889 * f_1917);
cx_1881 = ((V)(((sx_1885 + ddx_1887) + gx_1884)));
cy_1882 = Add(sy0_1886, ((V)(ddy_1888)));
}
r0_1891 = ((ToNum(GetI(GetC(a_1863, "e", ref _ic1906[1104]), 4)) * D2R_11) + ang_1870);
if ((len_1889 > 9D)) {
double want_1918 = 0;
double df_1919 = 0;
want_1918 = (FdLibm.Atan2(ddy_1888, ddx_1887) - (System.Math.PI / 2D));
df_1919 = (want_1918 - r0_1891);
df_1919 = ((((df_1919 % TAU_12) + (TAU_12 * 1.5)) % TAU_12) - System.Math.PI);
r0_1891 = (r0_1891 + (df_1919 * H417(((len_1889 - 9D) / 8D))));
}
c0_1892 = FdLibm.Cos(r0_1891);
s0_1893 = FdLibm.Sin(r0_1891);
ax_1894 = InvokeC(Arr(Arr(((V)((ToNum(GetI(GetC(a_1863, "e", ref _ic1906[1105]), 2)) * c0_1892))), ((V)((ToNum(GetI(GetC(a_1863, "e", ref _ic1906[1106]), 2)) * s0_1893))), ((V)(0D))), Arr(((V)(((-ToNum(GetI(GetC(a_1863, "e", ref _ic1906[1107]), 3))) * s0_1893))), ((V)((ToNum(GetI(GetC(a_1863, "e", ref _ic1906[1108]), 3)) * c0_1892))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), (GetC(D_1070, "armD", ref _ic1906[1109]) is var _t1934 && Truthy(_t1934) ? _t1934 : ((V)(6.5))))), "map", ref _mc1912[147], FnTup((V _arrowThis1933, int _argc1920, V _a1922, V _a1923, V _a1924, V _a1925, V[] _rest1921) => {
V x_1928 = default;
V y_1930 = default;
V zz_1932 = default;
{ V _t1926 = ListOf(_a1922);
{ V _t1927 = GetIdx(_t1926, 0D);
x_1928 = _t1927; }
{ V _t1929 = GetIdx(_t1926, 1D);
y_1930 = _t1929; }
{ V _t1931 = GetIdx(_t1926, 2D);
zz_1932 = _t1931; }
}
return new Tup(((V)(((ToNum(x_1928) * cya_1087) + (ToNum(zz_1932) * sya_1088)))), y_1930);
}, 1, "", true));
PX_1895 = Call(KIN_1137, V.Undef, ((V)(((50D + ((ToNum(cx_1881) - 50D) * cya_1087)) + ((ToNum(z_1883) - (ToNum((!GetC(D_1070, "armZ", ref _ic1906[1111]).IsNullish ? GetC(D_1070, "armZ", ref _ic1906[1110]) : ((V)(9D)))) * (1D - ToNum(LSK_1136)))) * sya_1088)))), cy_1882);
Call(set_1129, V.Undef, GetK(GetC(E_1072, "arms", ref _ic1906[1112]), i_1864), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, PX_1895, cy_1882, ax_1894), glob_1107));
SetK(keys_1135, ((V)((Truthy(i_1864) ? "armR" : "armL"))), ((V)((((-(ToNum(cx_1881) - 50D)) * sya_1088) + (ToNum(z_1883) * cya_1087)))));
if (!GetC(D_1070, "armCut", ref _ic1906[1113]).IsNullish) {
double rf_1935 = 0;
V ab_1936 = default;
V bk_1937 = default;
rf_1935 = (((-(ToNum(GetI(GetC(a_1863, "e", ref _ic1906[1114]), 0)) - 50D)) * sya_1088) + (ToNum((!GetC(D_1070, "armZ", ref _ic1906[1116]).IsNullish ? GetC(D_1070, "armZ", ref _ic1906[1115]) : ((V)(9D)))) * cya_1087));
ab_1936 = (GetC(I_1067, "aBk", ref _ic1906[1117]) is var _t1938 && Truthy(_t1938) ? _t1938 : SetC(I_1067, "aBk", Arr(((V)(0D)), ((V)(0D))), ref _ic1906[1118]));
bk_1937 = ((GetC(D_1070, "armCutBack", ref _ic1906[1119]).IsNullish || Lt(((V)(cya_1087)), GetC(D_1070, "armCutBack", ref _ic1906[1120]))) ? V.True : V.False);
if (Truthy(GetK(ab_1936, i_1864))) {
if ((Gt(((V)(rf_1935)), Add(GetC(D_1070, "armCut", ref _ic1906[1121]), ((V)(0.6)))) || !(Truthy(bk_1937)))) {
SetK(ab_1936, i_1864, ((V)(0D)));
}
} else {
if (Truthy((bk_1937 is var _t1939 && !Truthy(_t1939) ? _t1939 : ((rf_1935 < (ToNum(GetC(D_1070, "armCut", ref _ic1906[1122])) - 0.6)) ? V.True : V.False)))) {
SetK(ab_1936, i_1864, ((V)(1D)));
}
}
if (Truthy(GetK(ab_1936, i_1864))) {
SetK(keys_1135, ((V)((Truthy(i_1864) ? "armR" : "armL"))), ((V)(Min(ToNum(GetK(keys_1135, ((V)((Truthy(i_1864) ? "armR" : "armL"))))), ToNum((!GetC(D_1070, "armCutZ", ref _ic1906[1124]).IsNullish ? GetC(D_1070, "armCutZ", ref _ic1906[1123]) : ((V)(0.3))))))));
}
}
if (Truthy(GetC(D_1070, "armOcc", ref _ic1906[1125]))) {
V bd_1940 = default;
V brx_1941 = default;
V bry_1942 = default;
double brz_1943 = 0;
V hd_1944 = default;
double vb_1945 = 0;
double px0_1946 = 0;
double zsB_1947 = 0;
double zsH_1948 = 0;
V ze_1949 = default;
double uu_1950 = 0;
double dd_1951 = 0;
double sf_1952 = 0;
V AV_1953 = default;
V AK_1954 = default;
bd_1940 = GetC(D_1070, "body", ref _ic1906[1126]);
brx_1941 = GetI(bd_1940, 2);
bry_1942 = GetI(bd_1940, 3);
brz_1943 = (ToNum(brx_1941) * ToNum((GetC(D_1070, "bodyRz", ref _ic1906[1127]) is var _t1955 && Truthy(_t1955) ? _t1955 : ((V)(0.85)))));
hd_1944 = GetC(D_1070, "head", ref _ic1906[1128]);
vb_1945 = (ToNum(cy_1882) - ToNum(GetI(bd_1940, 1)));
px0_1946 = (ToNum(cx_1881) - 50D);
zsB_1947 = (brz_1943 * System.Math.Sqrt(Max(0D, ((1D - ((px0_1946 / ToNum(brx_1941)) * (px0_1946 / ToNum(brx_1941)))) - ((vb_1945 / ToNum(bry_1942)) * (vb_1945 / ToNum(bry_1942)))))));
zsH_1948 = (Truthy(hd_1944) ? (ToNum(GetI(hd_1944, 2)) * System.Math.Sqrt(Max(0D, ((1D - ((px0_1946 / ToNum(GetI(hd_1944, 2))) * (px0_1946 / ToNum(GetI(hd_1944, 2))))) - (((ToNum(cy_1882) - ToNum(GetI(hd_1944, 1))) / ToNum((GetI(hd_1944, 3) is var _t1956 && Truthy(_t1956) ? _t1956 : GetI(hd_1944, 2)))) * ((ToNum(cy_1882) - ToNum(GetI(hd_1944, 1))) / ToNum((GetI(hd_1944, 3) is var _t1957 && Truthy(_t1957) ? _t1957 : GetI(hd_1944, 2))))))))) : 0D);
ze_1949 = (GeN(z_1883, 0D) ? ((V)(Max(ToNum(z_1883), (zsB_1947 + 2D), (zsH_1948 + 2D)))) : z_1883);
uu_1950 = ((px0_1946 * cya_1087) + (ToNum(ze_1949) * sya_1088));
dd_1951 = (((-px0_1946) * sya_1088) + (ToNum(ze_1949) * cya_1087));
sf_1952 = (brz_1943 * System.Math.Sqrt(Max(0D, ((1D - ((uu_1950 / ToNum(brx_1941)) * (uu_1950 / ToNum(brx_1941)))) - ((vb_1945 / ToNum(bry_1942)) * (vb_1945 / ToNum(bry_1942)))))));
if (Truthy(hd_1944)) {
V hr_1958 = default;
V hry_1959 = default;
double vh_1960 = 0;
hr_1958 = GetI(hd_1944, 2);
hry_1959 = (GetI(hd_1944, 3) is var _t1961 && Truthy(_t1961) ? _t1961 : hr_1958);
vh_1960 = (ToNum(cy_1882) - ToNum(GetI(hd_1944, 1)));
sf_1952 = Max(sf_1952, (ToNum(hr_1958) * System.Math.Sqrt(Max(0D, ((1D - ((uu_1950 / ToNum(hr_1958)) * (uu_1950 / ToNum(hr_1958)))) - ((vh_1960 / ToNum(hry_1959)) * (vh_1960 / ToNum(hry_1959))))))));
}
AV_1953 = (GetC(I_1067, "armVis", ref _ic1906[1129]) is var _t1962 && Truthy(_t1962) ? _t1962 : SetC(I_1067, "armVis", Arr(((V)(1D)), ((V)(1D))), ref _ic1906[1130]));
AK_1954 = (GetC(I_1067, "armKO", ref _ic1906[1131]) is var _t1963 && Truthy(_t1963) ? _t1963 : SetC(I_1067, "armKO", Arr(((V)(0D)), ((V)(0D))), ref _ic1906[1132]));
SetK(AV_1953, i_1864, ((V)(H417((((dd_1951 - sf_1952) + 1.5) / 3D)))));
SetK(AK_1954, i_1864, GetK(keys_1135, ((V)((Truthy(i_1864) ? "armR" : "armL")))));
if (LtN(GetK(AV_1953, i_1864), 0.999)) {
SetK(keys_1135, ((V)((Truthy(i_1864) ? "armR" : "armL"))), ((V)(((-0.6) - (ToNum(i_1864) * 0.01)))));
}
}
Sw_1896 = CallT(glob_1107, V.Undef, ((V)(((50D + (((sx_1885 + (ToNum(GetC(a_1863, "side", ref _ic1906[1133])) * ToNum((!GetC(D_1070, "tubeOut", ref _ic1906[1135]).IsNullish ? GetC(D_1070, "tubeOut", ref _ic1906[1134]) : ((V)(3D)))))) - 50D) * cya_1087)) + (4D * sya_1088)))), sy0_1886);
Pw_1897 = Call(glob_1107, V.Undef, PX_1895, cy_1882);
mx_1898 = (ToNum(Add(Sw_1896.Get(0), GetI(Pw_1897, 0))) / 2D);
my_1899 = (ToNum(Add(Sw_1896.Get(1), GetI(Pw_1897, 1))) / 2D);
tx_1900 = (ToNum(GetI(Pw_1897, 0)) - ToNum(Sw_1896.Get(0)));
ty_1901 = (ToNum(GetI(Pw_1897, 1)) - ToNum(Sw_1896.Get(1)));
tl_1902 = (((V)(Hypot(tx_1900, ty_1901))) is var _t1964 && Truthy(_t1964) ? _t1964 : ((V)(1D)));
nx_1903 = ((-ty_1901) / ToNum(tl_1902));
ny_1904 = (tx_1900 / ToNum(tl_1902));
if (((nx_1903 * ToNum(GetC(a_1863, "side", ref _ic1906[1136]))) < 0D)) {
nx_1903 = (-nx_1903);
ny_1904 = (-ny_1904);
}
bu_1905 = (Max(0D, (ToNum(tl_1902) - 10D)) * 0.18);
Call(set_1129, V.Undef, GetK(GetC(E_1072, "armT", ref _ic1906[1137]), i_1864), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H423(ToNum(Sw_1896.Get(0)))).S(" ").N(H423(ToNum(Sw_1896.Get(1)))).S(" Q").N(H423((mx_1898 + (nx_1903 * bu_1905)))).S(" ").N(H423((my_1899 + (ny_1904 * bu_1905)))).S(" ").N(H423(ToNum(GetI(Pw_1897, 0)))).S(" ").N(H423(ToNum(GetI(Pw_1897, 1)))).End())));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "armT", ref _ic1906[1138]), i_1864), ((V)("stroke-width")), ((V)(H423((9.5 * System.Math.Sqrt(((1D + (sq_1101 * 0.4)) * sy_1102)))))));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "armT", ref _ic1906[1139]), i_1864), ((V)("opacity")), ((V)(H423((H417(((len_1889 - 8D) / 2.5)) * (1D - H419(ToNum((GetC(P_1068, "noArm", ref _ic1906[1140]) is var _t1965 && Truthy(_t1965) ? _t1965 : ((V)(0D)))), 0D, 1D)))))));
SetK(GetC(I_1067, "W", ref _ic1906[1141]), ((V)((Truthy(Lf_1866) ? "pawL" : "pawR"))), Pw_1897);
return default;
}, 2, "", true));
}
{
V b_1966 = default;
double wa_1967 = 0;
double cu_1968 = 0;
double dnk_1969 = 0;
V T3_1970 = default;
V sp3_1971 = default;
double tw_1972 = 0;
b_1966 = GetI(GetC(R_1071, "tail", ref _ic1155[1143]), 0);
wa_1967 = (ToNum(GetC(P_1068, "wag", ref _ic1155[1144])) * D2R_11);
cu_1968 = ((ToNum(GetC(P_1068, "curl", ref _ic1155[1145])) * 40D) * D2R_11);
dnk_1969 = ((SEqS(GetC(I_1067, "key", ref _ic1155[1147]), "mittens") || SEqS(GetC(I_1067, "key", ref _ic1155[1148]), "duchess")) ? (H419((ToNum((GetC(P_1068, "wd", ref _ic1155[1146]) is var _t1973 && Truthy(_t1973) ? _t1973 : ((V)(0D)))) * 1.6), 0D, 1D) * 1.4) : 0D);
T3_1970 = (!(!(Truthy(GetC(D_1070, "tail3", ref _ic1155[1149])))) ? V.True : V.False);
sp3_1971 = InvokeC(GetC(R_1071, "tail", ref _ic1155[1151]), "map", ref _mc1388[149], FnTup((V _arrowThis1989, int _argc1974, V _a1976, V _a1977, V _a1978, V _a1979, V[] _rest1975) => {
IC[] _ic2003 = _ic;
double th_1990 = 0;
double c_1991 = 0;
double sn_1992 = 0;
double vx_1993 = 0;
double vy_1994 = 0;
double X_1995 = 0;
V Y_1996 = default;
V Z_1997 = default;
V x_1982 = default;
V y_1984 = default;
V s_1986 = default;
V z_1988 = default;
{ V _t1980 = ListOf(_a1976);
{ V _t1981 = GetIdx(_t1980, 0D);
x_1982 = _t1981; }
{ V _t1983 = GetIdx(_t1980, 1D);
y_1984 = _t1983; }
{ V _t1985 = GetIdx(_t1980, 2D);
s_1986 = _t1985; }
{ V _t1987 = GetIdx(_t1980, 3D);
z_1988 = _t1987; }
}
th_1990 = ((((Truthy(T3_1970) ? (wa_1967 * 0.3) : wa_1967) * Pow(ToNum(s_1986), 1.2)) - (cu_1968 * Pow(ToNum(s_1986), 1.6))) + (dnk_1969 * Pow(ToNum(s_1986), 1.1)));
c_1991 = FdLibm.Cos(th_1990);
sn_1992 = FdLibm.Sin(th_1990);
vx_1993 = (ToNum(x_1982) - ToNum(GetI(b_1966, 0)));
vy_1994 = (ToNum(y_1984) - ToNum(GetI(b_1966, 1)));
X_1995 = (ToNum(Add(GetI(b_1966, 0), ((V)((vx_1993 * c_1991))))) - (vy_1994 * sn_1992));
Y_1996 = Add(Add(GetI(b_1966, 1), ((V)((vx_1993 * sn_1992)))), ((V)((vy_1994 * c_1991))));
Z_1997 = z_1988;
if (Truthy(T3_1970)) {
double ty_1998 = 0;
double cw_1999 = 0;
double sw_2000 = 0;
double ux_2001 = 0;
double uz_2002 = 0;
ty_1998 = ((wa_1967 * ToNum((GetC(D_1070, "tailWag", ref _ic2003[1150]) is var _t2004 && Truthy(_t2004) ? _t2004 : ((V)(1.3))))) * Pow(ToNum(s_1986), 1.1));
cw_1999 = FdLibm.Cos(ty_1998);
sw_2000 = FdLibm.Sin(ty_1998);
ux_2001 = (X_1995 - ToNum(GetI(b_1966, 0)));
uz_2002 = (ToNum(Z_1997) - ToNum(GetI(b_1966, 3)));
X_1995 = (ToNum(Add(GetI(b_1966, 0), ((V)((ux_2001 * cw_1999))))) - (uz_2002 * sw_2000));
Z_1997 = Add(Add(GetI(b_1966, 3), ((V)((ux_2001 * sw_2000)))), ((V)((uz_2002 * cw_1999))));
}
return CallT(byw_1127, V.Undef, ((V)(X_1995)), Y_1996, Z_1997);
return default;
}, 1, "", true));
tw_1972 = (ToNum((GetC(D_1070, "tailK", ref _ic1155[1152]) is var _t2005 && Truthy(_t2005) ? _t2005 : ((V)(7D)))) * System.Math.Sqrt(((1D + (sq_1101 * 0.5)) * sy_1102)));
Call(set_1129, V.Undef, GetC(E_1072, "tail", ref _ic1155[1153]), ((V)("d")), Call(smoothD_33, V.Undef, sp3_1971));
Call(set_1129, V.Undef, GetC(E_1072, "tailH", ref _ic1155[1154]), ((V)("d")), Call(smoothD_33, V.Undef, InvokeC(InvokeC(sp3_1971, "slice", ref _mc1388[150], ((V)(0D)), ((V)((-1D)))), "map", ref _mc1388[151], FnTup((V _arrowThis2013, int _argc2006, V p_2012, V _a2009, V _a2010, V _a2011, V[] _rest2007) => {
return new Tup(((V)((ToNum(GetI(p_2012, 0)) - (tw_1972 * 0.16)))), ((V)((ToNum(GetI(p_2012, 1)) - (tw_1972 * 0.18)))));
}, 1, "", true))));
Call(set_1129, V.Undef, GetC(E_1072, "tailH", ref _ic1155[1155]), ((V)("stroke-width")), ((V)(H423((((tw_1972 * ToNum((GetC(D_1070, "tailW", ref _ic1155[1156]) is var _t2014 && Truthy(_t2014) ? _t2014 : ((V)(7D))))) / 7D) * ToNum((GetC(D_1070, "tailHLW", ref _ic1155[1157]) is var _t2015 && Truthy(_t2015) ? _t2015 : ((V)(0.3)))))))));
if (Truthy(GetC(E_1072, "tailF", ref _ic1155[1158]))) {
V wb_2016 = default;
V wt_2017 = default;
V n_2018 = default;
V hwAt_2019 = default;
V NR_2020 = default;
double dn_2021 = 0;
V L_2022 = default;
V Rr_2023 = default;
V tp_2024 = default;
V tq_2025 = default;
double ux_2026 = 0;
double uy_2027 = 0;
V ul_2028 = default;
V hT_2029 = default;
V cap_2030 = default;
V s0_2031 = default;
V s1_2032 = default;
double vx0_2033 = 0;
double vy0_2034 = 0;
V vl0_2035 = default;
V h0_2036 = default;
double nx0_2037 = 0;
double ny0_2038 = 0;
V @base_2039 = default;
V fd_2040 = default;
V mid_2041 = default;
V Rx_2042 = default;
{ V _t2043 = GetC(D_1070, "tailTaper", ref _ic1155[1159]);
{ V _t2044 = ListOf(_t2043);
{ V _t2045 = GetIdx(_t2044, 0D);
wb_2016 = _t2045; }
{ V _t2046 = GetIdx(_t2044, 1D);
wt_2017 = _t2046; }
} }
n_2018 = GetLen(sp3_1971);
hwAt_2019 = Fn((V _arrowThis2054, int _argc2047, V i_2053, V _a2050, V _a2051, V _a2052, V[] _rest2048) => {
return ((V)(((tw_1972 * ToNum(Add(wb_2016, ((V)(((ToNum(wt_2017) - ToNum(wb_2016)) * Pow((ToNum(i_2053) / (ToNum(n_2018) - 1D)), 0.85))))))) * (1D + (0.14 * (1D - H417(((ToNum(i_2053) / (ToNum(n_2018) - 1D)) / 0.3))))))));
}, 1, "", true);
NR_2020 = InvokeC(sp3_1971, "map", ref _mc1388[152], FnTup((V _arrowThis2063, int _argc2055, V p_2061, V i_2062, V _a2059, V _a2060, V[] _rest2056) => {
V a_2064 = default;
V b_2065 = default;
double dx_2066 = 0;
double dy_2067 = 0;
V l_2068 = default;
a_2064 = GetIdx(sp3_1971, Max(0D, (ToNum(i_2062) - 1D)));
b_2065 = GetIdx(sp3_1971, Min((ToNum(n_2018) - 1D), ToNum(Add(i_2062, ((V)(1D))))));
dx_2066 = (ToNum(GetI(b_2065, 0)) - ToNum(GetI(a_2064, 0)));
dy_2067 = (ToNum(GetI(b_2065, 1)) - ToNum(GetI(a_2064, 1)));
l_2068 = (((V)(Hypot(dx_2066, dy_2067))) is var _t2069 && Truthy(_t2069) ? _t2069 : ((V)(1D)));
return new Tup(((V)(((-dy_2067) / ToNum(l_2068)))), ((V)((dx_2066 / ToNum(l_2068)))));
return default;
}, 2, "", true));
dn_2021 = (GeN(InvokeC(NR_2020, "reduce", ref _mc1388[153], Fn((V _arrowThis2078, int _argc2070, V q_2076, V v_2077, V _a2074, V _a2075, V[] _rest2071) => {
return Add(q_2076, GetI(v_2077, 1));
}, 2, "", true), ((V)(0D))), 0D) ? 1D : (-1D));
L_2022 = InvokeC(sp3_1971, "map", ref _mc1388[154], FnTup((V _arrowThis2087, int _argc2079, V p_2085, V i_2086, V _a2083, V _a2084, V[] _rest2080) => {
return new Tup(((V)((ToNum(GetI(p_2085, 0)) - ((ToNum(GetI(GetK(NR_2020, i_2086), 0)) * ToNum(Call(hwAt_2019, V.Undef, i_2086))) * dn_2021)))), ((V)((ToNum(GetI(p_2085, 1)) - ((ToNum(GetI(GetK(NR_2020, i_2086), 1)) * ToNum(Call(hwAt_2019, V.Undef, i_2086))) * dn_2021)))));
}, 2, "", true));
Rr_2023 = InvokeC(sp3_1971, "map", ref _mc1388[155], FnTup((V _arrowThis2096, int _argc2088, V p_2094, V i_2095, V _a2092, V _a2093, V[] _rest2089) => {
return new Tup(Add(GetI(p_2094, 0), ((V)(((ToNum(GetI(GetK(NR_2020, i_2095), 0)) * ToNum(Call(hwAt_2019, V.Undef, i_2095))) * dn_2021)))), Add(GetI(p_2094, 1), ((V)(((ToNum(GetI(GetK(NR_2020, i_2095), 1)) * ToNum(Call(hwAt_2019, V.Undef, i_2095))) * dn_2021)))));
}, 2, "", true));
tp_2024 = GetIdx(sp3_1971, (ToNum(n_2018) - 1D));
tq_2025 = GetIdx(sp3_1971, (ToNum(n_2018) - 2D));
ux_2026 = (ToNum(GetI(tp_2024, 0)) - ToNum(GetI(tq_2025, 0)));
uy_2027 = (ToNum(GetI(tp_2024, 1)) - ToNum(GetI(tq_2025, 1)));
ul_2028 = (((V)(Hypot(ux_2026, uy_2027))) is var _t2097 && Truthy(_t2097) ? _t2097 : ((V)(1D)));
hT_2029 = Call(hwAt_2019, V.Undef, ((V)((ToNum(n_2018) - 1D))));
cap_2030 = InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "map", ref _mc1388[156], FnTup((V _arrowThis2105, int _argc2098, V f_2104, V _a2101, V _a2102, V _a2103, V[] _rest2099) => {
double t_2106 = 0;
double nx_2107 = 0;
double ny_2108 = 0;
t_2106 = (ToNum(f_2104) * System.Math.PI);
nx_2107 = (ToNum(GetI(GetIdx(NR_2020, (ToNum(n_2018) - 1D)), 0)) * dn_2021);
ny_2108 = (ToNum(GetI(GetIdx(NR_2020, (ToNum(n_2018) - 1D)), 1)) * dn_2021);
return new Tup(Add(GetI(tp_2024, 0), ((V)(((((ux_2026 / ToNum(ul_2028)) * FdLibm.Sin(t_2106)) - (nx_2107 * FdLibm.Cos(t_2106))) * ToNum(hT_2029))))), Add(GetI(tp_2024, 1), ((V)(((((uy_2027 / ToNum(ul_2028)) * FdLibm.Sin(t_2106)) - (ny_2108 * FdLibm.Cos(t_2106))) * ToNum(hT_2029))))));
return default;
}, 1, "", true));
s0_2031 = GetI(sp3_1971, 0);
s1_2032 = GetI(sp3_1971, 2);
vx0_2033 = (ToNum(GetI(s1_2032, 0)) - ToNum(GetI(s0_2031, 0)));
vy0_2034 = (ToNum(GetI(s1_2032, 1)) - ToNum(GetI(s0_2031, 1)));
vl0_2035 = (((V)(Hypot(vx0_2033, vy0_2034))) is var _t2109 && Truthy(_t2109) ? _t2109 : ((V)(1D)));
h0_2036 = Call(hwAt_2019, V.Undef, ((V)(0D)));
nx0_2037 = (ToNum(GetI(GetI(NR_2020, 0), 0)) * dn_2021);
ny0_2038 = (ToNum(GetI(GetI(NR_2020, 0), 1)) * dn_2021);
@base_2039 = InvokeC(Arr(((V)(0.2)), ((V)(0.4)), ((V)(0.6)), ((V)(0.8))), "map", ref _mc1388[157], FnTup((V _arrowThis2117, int _argc2110, V f_2116, V _a2113, V _a2114, V _a2115, V[] _rest2111) => {
double t_2118 = 0;
t_2118 = (ToNum(f_2116) * System.Math.PI);
return new Tup(Add(GetI(s0_2031, 0), ((V)((((nx0_2037 * FdLibm.Cos(t_2118)) - (((vx0_2033 / ToNum(vl0_2035)) * FdLibm.Sin(t_2118)) * 0.55)) * ToNum(h0_2036))))), Add(GetI(s0_2031, 1), ((V)((((ny0_2038 * FdLibm.Cos(t_2118)) - (((vy0_2034 / ToNum(vl0_2035)) * FdLibm.Sin(t_2118)) * 0.55)) * ToNum(h0_2036))))));
return default;
}, 1, "", true));
fd_2040 = Call(closedD_36, V.Undef, InvokeC(L_2022, "concat", ref _mc1388[160], cap_2030, InvokeC(InvokeC(Rr_2023, "slice", ref _mc1388[158]), "reverse", ref _mc1388[159]), @base_2039));
Call(set_1129, V.Undef, GetC(E_1072, "tailF", ref _ic1155[1160]), ((V)("d")), fd_2040);
Call(set_1129, V.Undef, GetC(E_1072, "tailSC", ref _ic1155[1161]), ((V)("d")), fd_2040);
mid_2041 = InvokeC(sp3_1971, "map", ref _mc1388[161], FnTup((V _arrowThis2127, int _argc2119, V p_2125, V i_2126, V _a2123, V _a2124, V[] _rest2120) => {
return new Tup(Add(GetI(p_2125, 0), ((V)((((ToNum(GetI(GetK(NR_2020, i_2126), 0)) * ToNum(Call(hwAt_2019, V.Undef, i_2126))) * dn_2021) * 0.25)))), Add(GetI(p_2125, 1), ((V)((((ToNum(GetI(GetK(NR_2020, i_2126), 1)) * ToNum(Call(hwAt_2019, V.Undef, i_2126))) * dn_2021) * 0.25)))));
}, 2, "", true));
Rx_2042 = InvokeC(sp3_1971, "map", ref _mc1388[162], FnTup((V _arrowThis2136, int _argc2128, V p_2134, V i_2135, V _a2132, V _a2133, V[] _rest2129) => {
return new Tup(Add(GetI(p_2134, 0), ((V)((((ToNum(GetI(GetK(NR_2020, i_2135), 0)) * ToNum(Call(hwAt_2019, V.Undef, i_2135))) * dn_2021) * 1.5)))), Add(GetI(p_2134, 1), ((V)((((ToNum(GetI(GetK(NR_2020, i_2135), 1)) * ToNum(Call(hwAt_2019, V.Undef, i_2135))) * dn_2021) * 1.5)))));
}, 2, "", true));
Call(set_1129, V.Undef, GetC(E_1072, "tailS", ref _ic1155[1162]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC(InvokeC(mid_2041, "slice", ref _mc1388[165], ((V)(1D)), ((V)((ToNum(n_2018) - 1D)))), "concat", ref _mc1388[166], InvokeC(InvokeC(Rx_2042, "slice", ref _mc1388[163], ((V)(1D)), ((V)((ToNum(n_2018) - 1D)))), "reverse", ref _mc1388[164]))));
InvokeC(InvokeC(Arr(GetC(E_1072, "tail", ref _ic1155[1166]), GetC(E_1072, "tailH", ref _ic1155[1167])), "concat", ref _mc1388[167], GetC(E_1072, "tailT", ref _ic1155[1165])), "forEach", ref _mc1388[168], Fn((V _arrowThis2144, int _argc2137, V e_2143, V _a2140, V _a2141, V _a2142, V[] _rest2138) => {
IC[] _ic2145 = _ic;
return SetC(GetC(e_2143, "style", ref _ic2145[1163]), "display", ((V)("none")), ref _ic2145[1164]);
}, 1, "", true));
}
if (Truthy(GetC(E_1072, "tailT", ref _ic1155[1168]))) {
V r0_2146 = default;
V r1_2147 = default;
double dx_2148 = 0;
double dy_2149 = 0;
V dl_2150 = default;
if (!(Truthy(T3_1970))) {
InvokeC(Arr(Arr(((V)(1.55)), ((V)(6D))), Arr(((V)(1.25)), ((V)(10D)))), "forEach", ref _mc1388[170], Fn((V _arrowThis2163, int _argc2151, V _a2153, V i_2157, V _a2155, V _a2156, V[] _rest2152) => {
MC[] _mc2165 = _mc;
IC[] _ic2164 = _ic;
V k_2160 = default;
V n_2162 = default;
{ V _t2158 = ListOf(_a2153);
{ V _t2159 = GetIdx(_t2158, 0D);
k_2160 = _t2159; }
{ V _t2161 = GetIdx(_t2158, 1D);
n_2162 = _t2161; }
}
Call(set_1129, V.Undef, GetK(GetC(E_1072, "tailT", ref _ic2164[1169]), i_2157), ((V)("d")), Call(smoothD_33, V.Undef, InvokeC(sp3_1971, "slice", ref _mc2165[169], ((V)(0D)), n_2162)));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "tailT", ref _ic2164[1170]), i_2157), ((V)("stroke-width")), ((V)(H423((tw_1972 * ToNum(k_2160))))));
return default;
}, 2, "", true));
} else {
InvokeC(GetC(E_1072, "tailT", ref _ic1155[1171]), "forEach", ref _mc1388[171], Fn((V _arrowThis2173, int _argc2166, V e_2172, V _a2169, V _a2170, V _a2171, V[] _rest2167) => {
return Call(set_1129, V.Undef, e_2172, ((V)("opacity")), ((V)(0D)));
}, 1, "", true));
}
r0_2146 = GetI(sp3_1971, 0);
r1_2147 = GetI(sp3_1971, 2);
dx_2148 = (ToNum(GetI(r1_2147, 0)) - ToNum(GetI(r0_2146, 0)));
dy_2149 = (ToNum(GetI(r1_2147, 1)) - ToNum(GetI(r0_2146, 1)));
dl_2150 = (((V)(Hypot(dx_2148, dy_2149))) is var _t2174 && Truthy(_t2174) ? _t2174 : ((V)(1D)));
Call(set_1129, V.Undef, GetC(E_1072, "tailB", ref _ic1155[1172]), ((V)("cx")), ((V)(H423(ToNum(Add(GetI(r0_2146, 0), ((V)((((dx_2148 / ToNum(dl_2150)) * tw_1972) * 0.3)))))))));
Call(set_1129, V.Undef, GetC(E_1072, "tailB", ref _ic1155[1173]), ((V)("cy")), ((V)(H423(ToNum(Add(GetI(r0_2146, 1), ((V)((((dy_2149 / ToNum(dl_2150)) * tw_1972) * 0.3)))))))));
Call(set_1129, V.Undef, GetC(E_1072, "tailB", ref _ic1155[1174]), ((V)("rx")), ((V)(H423((tw_1972 * 1.12)))));
Call(set_1129, V.Undef, GetC(E_1072, "tailB", ref _ic1155[1175]), ((V)("ry")), ((V)(H423((tw_1972 * 0.95)))));
Call(set_1129, V.Undef, GetC(E_1072, "tailB", ref _ic1155[1176]), ((V)("opacity")), ((V)((Truthy(T3_1970) ? 0D : H423(H417((((-0.15) - cyb_1090) / 0.5)))))));
}
if (Truthy(GetC(D_1070, "tail", ref _ic1155[1177]))) {
SetC(keys_1135, "tail", (Truthy(T3_1970) ? Call(bywZ_1128, V.Undef, ((V)(64D)), ((V)((-22D)))) : Call(bywZ_1128, V.Undef, ((V)(66D)), ((V)((-12D))))), ref _ic1155[1178]);
}
SetC(keys_1135, "collar", ((V)(1.5)), ref _ic1155[1179]);
if (Truthy(GetC(D_1070, "mane", ref _ic1155[1180]))) {
SetC(keys_1135, "mane", ((V)((-30D))), ref _ic1155[1181]);
SetC(keys_1135, "maneF", ((V)(1.3)), ref _ic1155[1182]);
if (Truthy(GetC(E_1072, "coat", ref _ic1155[1183]))) {
SetC(keys_1135, "coatB", ((V)(0.6)), ref _ic1155[1184]);
}
}
if (Truthy(GetC(D_1070, "pup", ref _ic1155[1185]))) {
SetC(keys_1135, "pup", ((V)(12D)), ref _ic1155[1186]);
}
SetC(GetC(I_1067, "W", ref _ic1155[1187]), "tail", GetIdx(sp3_1971, (ToNum(GetLen(sp3_1971)) - 1D)), ref _ic1155[1188]);
}
MZ_1138 = (GetC(D_1070, "muzzle", ref _ic1155[1189]) is var _t2175 && Truthy(_t2175) ? _t2175 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D))));
Call(set_1129, V.Undef, GetC(E_1072, "muzzle", ref _ic1155[1190]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "muzzle", ref _ic1155[1191]), face_1117));
Call(set_1129, V.Undef, GetC(E_1072, "muzzle", ref _ic1155[1192]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1121, V.Undef, GetI(MZ_1138, 0), GetI(MZ_1138, 1)))))));
if (Truthy(GetC(E_1072, "tufts", ref _ic1155[1193]))) {
InvokeC(GetC(D_1070, "tufts", ref _ic1155[1212]), "forEach", ref _mc1388[177], Fn((V _arrowThis2184, int _argc2176, V T_2182, V i_2183, V _a2180, V _a2181, V[] _rest2177) => {
MC[] _mc2234 = _mc;
IC[] _ic2214 = _ic;
V cx_2185 = default;
V cy_2186 = default;
double dx_2187 = 0;
double dy_2188 = 0;
double q_2189 = 0;
double z0_2190 = 0;
double th0_2191 = 0;
double thN_2192 = 0;
double th_2193 = 0;
double fxs_2194 = 0;
double lf_2195 = 0;
Tup C0_2196 = default;
double hr2_2197 = 0;
double c2_2198 = 0;
double s2_2199 = 0;
double ct_2200 = 0;
V el_2201 = default;
V eb_2202 = default;
V TM_2203 = default;
V td_2204 = default;
Tup Hc_2205 = default;
double dC_2206 = 0;
V tr_2207 = default;
double f_2208 = 0;
double rho_2209 = 0;
double Rg_2210 = 0;
double ky_2211 = 0;
double o1_2212 = 0;
{ V _t2213 = GetC(T_2182, "c", ref _ic2214[1194]);
{ V _t2215 = ListOf(_t2213);
{ V _t2216 = GetIdx(_t2215, 0D);
cx_2185 = _t2216; }
{ V _t2217 = GetIdx(_t2215, 1D);
cy_2186 = _t2217; }
} }
dx_2187 = (ToNum(cx_2185) - ToNum(HX_1075));
dy_2188 = (ToNum(cy_2186) - ToNum(HY_1076));
q_2189 = ((1D - ((dx_2187 / ToNum(SR_1078)) * (dx_2187 / ToNum(SR_1078)))) - ((dy_2188 / ToNum(SRY_1080)) * (dy_2188 / ToNum(SRY_1080))));
z0_2190 = (ToNum(SR_1078) * System.Math.Sqrt(Max(0.02, q_2189)));
th0_2191 = FdLibm.Atan2(dx_2187, z0_2190);
thN_2192 = (th0_2191 * 0.55);
th_2193 = (th0_2191 + yh_1085);
fxs_2194 = ((0.64 + (0.36 * H419(FdLibm.Cos((thN_2192 + yh_1085)), 0D, 1D))) / (0.64 + (0.36 * FdLibm.Cos(thN_2192))));
lf_2195 = (1D + (ToNum((GetC(T_2182, "lift", ref _ic2214[1195]) is var _t2218 && Truthy(_t2218) ? _t2218 : ((V)(0D)))) / ToNum(SR_1078)));
C0_2196 = ((lf_2195 > 1D) ? CallT(sph_1115, V.Undef, Add(HX_1075, ((V)((dx_2187 * lf_2195)))), Add(HY_1076, ((V)((dy_2188 * lf_2195)))), ((V)((z0_2190 * lf_2195)))) : CallT(sph_1115, V.Undef, cx_2185, cy_2186));
hr2_2197 = ((ToNum(GetC(P_1068, "htilt", ref _ic2214[1196])) * D2R_11) * 0.6);
c2_2198 = FdLibm.Cos(hr2_2197);
s2_2199 = FdLibm.Sin(hr2_2197);
ct_2200 = FdLibm.Cos(th_2193);
el_2201 = GetK(GetC(E_1072, "tufts", ref _ic2214[1197]), i_2183);
eb_2202 = GetK(GetC(E_1072, "tuftsB", ref _ic2214[1198]), i_2183);
TM_2203 = FnTup((V _arrowThis2227, int _argc2219, V x_2225, V y_2226, V _a2223, V _a2224, V[] _rest2220) => {
double lx_2228 = 0;
double ly_2229 = 0;
lx_2228 = ((ToNum(x_2225) - ToNum(cx_2185)) * fxs_2194);
ly_2229 = (ToNum(y_2226) - ToNum(cy_2186));
return new Tup(((V)((ToNum(Add(C0_2196.Get(0), ((V)((lx_2228 * c2_2198))))) - (ly_2229 * s2_2199)))), Add(Add(C0_2196.Get(1), ((V)((lx_2228 * s2_2199)))), ((V)((ly_2229 * c2_2198)))));
return default;
}, 2, "", true);
td_2204 = Call(toD_32, V.Undef, GetK(GetC(R_1071, "tufts", ref _ic2214[1199]), i_2183), TM_2203);
Call(set_1129, V.Undef, el_2201, ((V)("d")), td_2204);
Call(set_1129, V.Undef, eb_2202, ((V)("d")), td_2204);
SetK((GetC(I_1067, "tuftMap", ref _ic2214[1200]) is var _t2230 && Truthy(_t2230) ? _t2230 : SetC(I_1067, "tuftMap", Arr(), ref _ic2214[1201])), i_2183, TM_2203);
if (Truthy((GetC(E_1072, "tuftsW", ref _ic2214[1202]) is var _t2231 && !Truthy(_t2231) ? _t2231 : GetK(GetC(E_1072, "tuftsW", ref _ic2214[1203]), i_2183)))) {
V Wt_2232 = default;
Wt_2232 = GetC(T_2182, "white", ref _ic2214[1204]);
Call(set_1129, V.Undef, GetK(GetC(E_1072, "tuftsW", ref _ic2214[1205]), i_2183), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2185, GetI(Wt_2232, 0)), Add(cy_2186, GetI(Wt_2232, 1)), GetI(Wt_2232, 2), GetI(Wt_2232, 2), ((V)(0D)), ((V)(10D))), TM_2203));
}
Hc_2205 = CallT(headT_1113, V.Undef, HX_1075, HY_1076);
dC_2206 = Hypot((ToNum(C0_2196.Get(0)) - ToNum(Hc_2205.Get(0))), (ToNum(C0_2196.Get(1)) - ToNum(Hc_2205.Get(1))));
tr_2207 = (GetC(T_2182, "r", ref _ic2214[1206]) is var _t2233 && Truthy(_t2233) ? _t2233 : ((V)(9.5)));
f_2208 = H417(((0.26 - ct_2200) / 0.52));
rho_2209 = ((dC_2206 - ToNum(tr_2207)) + ((f_2208 * 2D) * ToNum(tr_2207)));
Rg_2210 = 60D;
ky_2211 = (ToNum(SRY_1080) / ToNum(SR_1078));
Call(set_1129, V.Undef, GetC(el_2201, "_g", ref _ic2214[1207]), ((V)("cx")), ((V)(H423(ToNum(Hc_2205.Get(0))))));
Call(set_1129, V.Undef, GetC(el_2201, "_g", ref _ic2214[1208]), ((V)("cy")), ((V)(H423(ToNum(Hc_2205.Get(1))))));
Call(set_1129, V.Undef, GetC(el_2201, "_g", ref _ic2214[1209]), ((V)("gradientTransform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(ToNum(Hc_2205.Get(0)))).S(" ").N(H423(ToNum(Hc_2205.Get(1)))).S(") scale(1 ").V(InvokeC(((V)(ky_2211)), "toFixed", ref _mc2234[172], ((V)(4D)))).S(") translate(").N(H423((-ToNum(Hc_2205.Get(0))))).S(" ").N(H423((-ToNum(Hc_2205.Get(1))))).S(")").End())));
o1_2212 = ((f_2208 > 0.001) ? H419((rho_2209 / Rg_2210), 0D, 1D) : 0D);
InvokeC(GetI(GetC(el_2201, "_s", ref _ic2214[1210]), 0), "setAttribute", ref _mc2234[174], ((V)("offset")), InvokeC(((V)(o1_2212)), "toFixed", ref _mc2234[173], ((V)(4D))));
InvokeC(GetI(GetC(el_2201, "_s", ref _ic2214[1211]), 1), "setAttribute", ref _mc2234[176], ((V)("offset")), InvokeC(((V)(((f_2208 > 0.001) ? H419(((rho_2209 + 1.8) / Rg_2210), 0D, 1D) : 0D))), "toFixed", ref _mc2234[175], ((V)(4D))));
Call(set_1129, V.Undef, el_2201, ((V)("opacity")), ((V)(1D)));
Call(set_1129, V.Undef, eb_2202, ((V)("opacity")), ((V)(H423(H417(((ct_2200 + 0.95) / 0.25))))));
return default;
}, 2, "", true));
}
InvokeC((GetC(E_1072, "fx", ref _ic1155[1227]) is var _t2251 && Truthy(_t2251) ? _t2251 : Arr()), "forEach", ref _mc1388[178], Fn((V _arrowThis2243, int _argc2235, V el_2241, V i_2242, V _a2239, V _a2240, V[] _rest2236) => {
IC[] _ic2246 = _ic;
V fe_2244 = default;
V big_2245 = default;
fe_2244 = GetK(GetC(D_1070, "faceExtra", ref _ic2246[1213]), i_2242);
big_2245 = (GetC(R_1071, "fxBig", ref _ic2246[1214]) is var _t2247 && !Truthy(_t2247) ? _t2247 : GetK(GetC(R_1071, "fxBig", ref _ic2246[1215]), i_2242));
Call(set_1129, V.Undef, el_2241, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1071, "fx", ref _ic2246[1216]), i_2242), (Truthy(GetC(fe_2244, "gloss", ref _ic2246[1219])) ? headT_1113 : (Truthy(GetC(fe_2244, "hug", ref _ic2246[1218])) ? hugF_1126 : (Truthy((big_2245 is var _t2248 && !Truthy(_t2248) ? _t2248 : (!(Truthy(GetC(fe_2244, "sph", ref _ic2246[1217]))) ? V.True : V.False))) ? wrapF_1119 : face_1117)))));
Call(set_1129, V.Undef, el_2241, ((V)("opacity")), ((V)(H423((ToNum((GetC(fe_2244, "op", ref _ic2246[1220]) is var _t2249 && Truthy(_t2249) ? _t2249 : ((V)(1D)))) * ToNum((Truthy(GetC(fe_2244, "gloss", ref _ic2246[1226])) ? ((V)(1D)) : (Truthy(GetC(fe_2244, "hug", ref _ic2246[1225])) ? Call(zc_1121, V.Undef, HX_1075, GetI(GetK(GetC(R_1071, "fxC", ref _ic2246[1221]), i_2242), 1)) : (Truthy((big_2245 is var _t2250 && !Truthy(_t2250) ? _t2250 : (!(Truthy(GetC(fe_2244, "sph", ref _ic2246[1224]))) ? V.True : V.False))) ? ((V)(1D)) : Call(zc_1121, V.Undef, GetI(GetK(GetC(R_1071, "fxC", ref _ic2246[1222]), i_2242), 0), GetI(GetK(GetC(R_1071, "fxC", ref _ic2246[1223]), i_2242), 1)))))))))));
return default;
}, 2, "", true));
Call(set_1129, V.Undef, GetC(E_1072, "stripes", ref _ic1155[1228]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "stripes", ref _ic1155[1229]), face_1117));
Call(set_1129, V.Undef, GetC(E_1072, "stripes", ref _ic1155[1230]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1121, V.Undef, ((V)(50D)), ((V)(21D))))))));
Call(set_1129, V.Undef, GetC(E_1072, "back", ref _ic1155[1231]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "back", ref _ic1155[1232]), FnTup((V _arrowThis2260, int _argc2252, V x_2258, V y_2259, V _a2256, V _a2257, V[] _rest2253) => {
return CallT(sph_1115, V.Undef, x_2258, y_2259, ((V)("b")));
}, 2, "", true)));
Call(set_1129, V.Undef, GetC(E_1072, "back", ref _ic1155[1233]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1121, V.Undef, (Truthy(GetC(D_1070, "backAt", ref _ic1155[1235])) ? GetI(GetC(D_1070, "backAt", ref _ic1155[1234]), 0) : ((V)(50D))), (Truthy(GetC(D_1070, "backAt", ref _ic1155[1237])) ? GetI(GetC(D_1070, "backAt", ref _ic1155[1236]), 1) : ((V)(23D))), ((V)("b"))))))));
if (Truthy(GetC(E_1072, "snout", ref _ic1155[1238]))) {
V S0_2261 = default;
V la_2262 = default;
V lb_2263 = default;
V lc_2264 = default;
double dx_2265 = 0;
double dy_2266 = 0;
double q_2267 = 0;
V z0_2268 = default;
V pv_2269 = default;
V dep_2270 = default;
Tup C_2271 = default;
V ux_2272 = default;
V A_2273 = default;
double sv_2274 = 0;
double svv_2275 = 0;
V N0_2276 = default;
V nz_2277 = default;
double ny_2278 = 0;
Tup NC_2279 = default;
V na_2280 = default;
V nb_2281 = default;
V nc_2282 = default;
Tup HC_2283 = default;
S0_2261 = GetC(D_1070, "snout", ref _ic1155[1239]);
{ V _t2284 = GetC(S0_2261, "r", ref _ic1155[1240]);
{ V _t2285 = ListOf(_t2284);
{ V _t2286 = GetIdx(_t2285, 0D);
la_2262 = _t2286; }
{ V _t2287 = GetIdx(_t2285, 1D);
lb_2263 = _t2287; }
{ V _t2288 = GetIdx(_t2285, 2D);
lc_2264 = _t2288; }
} }
dx_2265 = (ToNum(GetI(GetC(S0_2261, "c", ref _ic1155[1241]), 0)) - ToNum(HX_1075));
dy_2266 = (ToNum(GetI(GetC(S0_2261, "c", ref _ic1155[1242]), 1)) - ToNum(HY_1076));
q_2267 = ((1D - Pow((dx_2265 / ToNum(SR_1078)), 2D)) - Pow((dy_2266 / ToNum(SRY_1080)), 2D));
z0_2268 = Add(((V)(((q_2267 > 0D) ? (ToNum(SR_1078) * System.Math.Sqrt(q_2267)) : 0D))), (GetC(S0_2261, "out", ref _ic1155[1243]) is var _t2289 && Truthy(_t2289) ? _t2289 : ((V)(0D))));
pv_2269 = FnTup((V _arrowThis2299, int _argc2290, V x_2296, V y_2297, V z_2298, V _a2295, V[] _rest2291) => {
double z1_2300 = 0;
z1_2300 = (((-ToNum(x_2296)) * syh_1093) + (ToNum(z_2298) * cyh_1092));
return new Tup(((V)(((ToNum(x_2296) * cyh_1092) + (ToNum(z_2298) * syh_1093)))), ((V)(((ToNum(y_2297) * cp_1094) - ((z1_2300 * sp_1095) * KY_1081)))));
return default;
}, 3, "", true);
dep_2270 = Fn((V _arrowThis2310, int _argc2301, V x_2307, V y_2308, V z_2309, V _a2306, V[] _rest2302) => {
double z1_2311 = 0;
z1_2311 = (((-ToNum(x_2307)) * syh_1093) + (ToNum(z_2309) * cyh_1092));
return ((V)((((ToNum(y_2308) * sp_1095) / KY_1081) + (z1_2311 * cp_1094))));
return default;
}, 3, "", true);
C_2271 = CallT(pv_2269, V.Undef, ((V)(dx_2265)), ((V)(dy_2266)), z0_2268);
ux_2272 = (GetC(S0_2261, "tilt", ref _ic1155[1244]) is var _t2312 && Truthy(_t2312) ? _t2312 : ((V)(0D)));
A_2273 = Arr(Call(pv_2269, V.Undef, la_2262, ((V)(0D)), ((V)(0D))), Call(pv_2269, V.Undef, ((V)(0D)), lb_2263, ((V)(0D))), Call(pv_2269, V.Undef, ((V)(0D)), ((V)((ToNum(lb_2263) * ToNum(ux_2272)))), lc_2264));
sv_2274 = H417((ToNum(Add(Call(dep_2270, V.Undef, ((V)(dx_2265)), ((V)(dy_2266)), z0_2268), ((V)(5D)))) / 4.5));
svv_2275 = sv_2274;
if (Truthy(GetC(S0_2261, "occlude", ref _ic1155[1245]))) {
V bk_2313 = default;
bk_2313 = (LtN(Call(dep_2270, V.Undef, ((V)(dx_2265)), ((V)(dy_2266)), z0_2268), 0D) ? V.True : V.False);
svv_2275 = 1D;
if (!SEq(bk_2313, GetC(I_1067, "snBk", ref _ic1155[1246]))) {
V els_2314 = default;
V hg_2315 = default;
SetC(I_1067, "snBk", bk_2313, ref _ic1155[1247]);
els_2314 = InvokeC(Arr(GetC(E_1072, "snoutJ", ref _ic1155[1249]), GetC(E_1072, "snout", ref _ic1155[1250]), GetC(E_1072, "snoutN", ref _ic1155[1251]), GetC(E_1072, "snoutH", ref _ic1155[1252])), "filter", ref _mc1388[179], GV("Boolean", ref _ic1155[1248]));
hg_2315 = GetC(GetC(E_1072, "skull", ref _ic1155[1253]), "parentNode", ref _ic1155[1254]);
if (Truthy((bk_2313 is var _t2316 && !Truthy(_t2316) ? _t2316 : (SEq(GetC(I_1067, "snAnchor", ref _ic1155[1255]), V.Undef) ? V.True : V.False)))) {
SetC(I_1067, "snAnchor", GetC(GetIdx(els_2314, (ToNum(GetLen(els_2314)) - 1D)), "nextSibling", ref _ic1155[1256]), ref _ic1155[1257]);
}
InvokeC(els_2314, "forEach", ref _mc1388[181], Fn((V _arrowThis2324, int _argc2317, V el_2323, V _a2320, V _a2321, V _a2322, V[] _rest2318) => {
MC[] _mc2327 = _mc;
IC[] _ic2325 = _ic;
return InvokeC(hg_2315, "insertBefore", ref _mc2327[180], el_2323, (Truthy(bk_2313) ? GetC(E_1072, "skull", ref _ic2325[1258]) : (GetC(I_1067, "snAnchor", ref _ic2325[1259]) is var _t2326 && Truthy(_t2326) ? _t2326 : V.Null)));
}, 1, "", true));
}
}
Call(set_1129, V.Undef, GetC(E_1072, "snout", ref _ic1155[1260]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_1075, C_2271.Get(0)), Add(HY_1076, C_2271.Get(1)), A_2273), headT_1113));
Call(set_1129, V.Undef, GetC(E_1072, "snout", ref _ic1155[1261]), ((V)("opacity")), ((V)(H423(svv_2275))));
if (Truthy(GetC(E_1072, "snoutJ", ref _ic1155[1262]))) {
V J_2328 = default;
V ja_2329 = default;
V jb_2330 = default;
V jc_2331 = default;
double op_2332 = 0;
Tup JC_2333 = default;
V jt_2334 = default;
J_2328 = GetC(S0_2261, "jaw", ref _ic1155[1263]);
{ V _t2335 = GetC(J_2328, "r", ref _ic1155[1264]);
{ V _t2336 = ListOf(_t2335);
{ V _t2337 = GetIdx(_t2336, 0D);
ja_2329 = _t2337; }
{ V _t2338 = GetIdx(_t2336, 1D);
jb_2330 = _t2338; }
{ V _t2339 = GetIdx(_t2336, 2D);
jc_2331 = _t2339; }
} }
op_2332 = H419(ToNum(GetC(P_1068, "open", ref _ic1155[1265])), 0D, 1D);
JC_2333 = CallT(pv_2269, V.Undef, ((V)(dx_2265)), ((V)(((dy_2266 + (ToNum(lb_2263) * 0.62)) + (op_2332 * ToNum((GetC(J_2328, "drop", ref _ic1155[1266]) is var _t2340 && Truthy(_t2340) ? _t2340 : ((V)(2.2)))))))), ((V)(((ToNum(z0_2268) - (ToNum(lc_2264) * 0.08)) - (op_2332 * 0.6)))));
jt_2334 = Add((GetC(J_2328, "tilt", ref _ic1155[1267]) is var _t2341 && Truthy(_t2341) ? _t2341 : ((V)(0D))), ((V)((op_2332 * ToNum((GetC(J_2328, "tiltOpen", ref _ic1155[1268]) is var _t2342 && Truthy(_t2342) ? _t2342 : ((V)(0.5))))))));
Call(set_1129, V.Undef, GetC(E_1072, "snoutJ", ref _ic1155[1269]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_1075, JC_2333.Get(0)), Add(HY_1076, JC_2333.Get(1)), Arr(Call(pv_2269, V.Undef, ja_2329, ((V)(0D)), ((V)(0D))), Call(pv_2269, V.Undef, ((V)(0D)), jb_2330, ((V)(0D))), Call(pv_2269, V.Undef, ((V)(0D)), ((V)((ToNum(jc_2331) * ToNum(jt_2334)))), jc_2331))), headT_1113));
Call(set_1129, V.Undef, GetC(E_1072, "snoutJ", ref _ic1155[1270]), ((V)("opacity")), ((V)(H423(svv_2275))));
}
N0_2276 = (GetC(S0_2261, "nose", ref _ic1155[1271]) is var _t2343 && Truthy(_t2343) ? _t2343 : Lit(ref _sh[20], _ln[20], Arr(((V)(2.5)), ((V)(2D)), ((V)(1.6)))));
nz_2277 = Add(z0_2268, ((V)((ToNum(lc_2264) * 0.9))));
ny_2278 = ((dy_2266 + ((ToNum(lb_2263) * ToNum(ux_2272)) * 0.9)) - (ToNum(lb_2263) * 0.12));
NC_2279 = CallT(pv_2269, V.Undef, ((V)(dx_2265)), ((V)(ny_2278)), nz_2277);
{ V _t2344 = GetC(N0_2276, "r", ref _ic1155[1272]);
{ V _t2345 = ListOf(_t2344);
{ V _t2346 = GetIdx(_t2345, 0D);
na_2280 = _t2346; }
{ V _t2347 = GetIdx(_t2345, 1D);
nb_2281 = _t2347; }
{ V _t2348 = GetIdx(_t2345, 2D);
nc_2282 = _t2348; }
} }
Call(set_1129, V.Undef, GetC(E_1072, "snoutN", ref _ic1155[1273]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_1075, NC_2279.Get(0)), Add(HY_1076, NC_2279.Get(1)), Arr(Call(pv_2269, V.Undef, na_2280, ((V)(0D)), ((V)(0D))), Call(pv_2269, V.Undef, ((V)(0D)), nb_2281, ((V)(0D))), Call(pv_2269, V.Undef, ((V)(0D)), ((V)(0D)), nc_2282))), headT_1113));
Call(set_1129, V.Undef, GetC(E_1072, "snoutN", ref _ic1155[1274]), ((V)("opacity")), ((V)(H423(svv_2275))));
HC_2283 = CallT(pv_2269, V.Undef, ((V)((dx_2265 - (ToNum(na_2280) * 0.35)))), ((V)((ny_2278 - (ToNum(nb_2281) * 0.4)))), Add(nz_2277, ((V)((ToNum(nc_2282) * 0.6)))));
Call(set_1129, V.Undef, GetC(E_1072, "snoutH", ref _ic1155[1275]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(HX_1075, HC_2283.Get(0)), Add(HY_1076, HC_2283.Get(1)), ((V)((ToNum(na_2280) * 0.32))), ((V)((ToNum(nb_2281) * 0.26))), ((V)(0D)), ((V)(6D))), headT_1113));
Call(set_1129, V.Undef, GetC(E_1072, "snoutH", ref _ic1155[1276]), ((V)("opacity")), ((V)(H423((Truthy(GetC(S0_2261, "occlude", ref _ic1155[1278])) ? (Truthy(GetC(I_1067, "snBk", ref _ic1155[1277])) ? 0D : (0.75 * H417((ToNum(Add(Call(dep_2270, V.Undef, ((V)(dx_2265)), ((V)(dy_2266)), z0_2268), ((V)(2D)))) / 4D)))) : (sv_2274 * 0.75))))));
SetC(GetC(I_1067, "W", ref _ic1155[1279]), "nose", Call(headT_1113, V.Undef, Add(HX_1075, NC_2279.Get(0)), Add(HY_1076, NC_2279.Get(1))), ref _ic1155[1280]);
}
NS0_1139 = (GetC(D_1070, "nose", ref _ic1155[1281]) is var _t2349 && Truthy(_t2349) ? _t2349 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))));
Call(set_1129, V.Undef, GetC(E_1072, "nose", ref _ic1155[1282]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "nose", ref _ic1155[1283]), face_1117));
Call(set_1129, V.Undef, GetC(E_1072, "nose", ref _ic1155[1284]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1121, V.Undef, GetI(NS0_1139, 0), GetI(NS0_1139, 1)))))));
if (Truthy(GetC(E_1072, "noseHL", ref _ic1155[1285]))) {
Call(set_1129, V.Undef, GetC(E_1072, "noseHL", ref _ic1155[1286]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "noseHL", ref _ic1155[1287]), face_1117));
Call(set_1129, V.Undef, GetC(E_1072, "noseHL", ref _ic1155[1288]), ((V)("opacity")), ((V)(H423((0.7 * ToNum(Call(zc_1121, V.Undef, GetI(NS0_1139, 0), GetI(NS0_1139, 1))))))));
}
sm_1140 = H419(ToNum(GetC(P_1068, "smile", ref _ic1155[1289])), 0D, 1D);
decal_1141 = Fn((V _arrowThis2359, int _argc2350, V F_2356, V cx_2357, V cy_2358, V _a2355, V[] _rest2351) => {
double e_2360 = 0;
double k_2361 = 0;
Tup C_2362 = default;
Tup a_2363 = default;
Tup b_2364 = default;
Tup c_2365 = default;
Tup d_2366 = default;
Tup h1_2367 = default;
Tup h2_2368 = default;
Tup h3_2369 = default;
Tup h4_2370 = default;
V mul_2371 = default;
V J_2372 = default;
V Hm_2373 = default;
V dt_2374 = default;
Tup m_2375 = default;
double e1_2376 = 0;
double f1_2377 = 0;
double g1_2378 = 0;
double k1_2379 = 0;
double q1_2380 = 0;
double q2_2381 = 0;
double a1_2382 = 0;
double a2_2383 = 0;
double th_2384 = 0;
double ph2_2385 = 0;
double s1_2386 = 0;
double s2_2387 = 0;
double cf_2388 = 0;
double sf_2389 = 0;
double ct_2390 = 0;
double st_2391 = 0;
Tup M_2392 = default;
e_2360 = 0.5;
k_2361 = (1D / (2D * e_2360));
C_2362 = CallT(F_2356, V.Undef, cx_2357, cy_2358);
a_2363 = CallT(F_2356, V.Undef, Add(cx_2357, ((V)(e_2360))), cy_2358);
b_2364 = CallT(F_2356, V.Undef, ((V)((ToNum(cx_2357) - e_2360))), cy_2358);
c_2365 = CallT(F_2356, V.Undef, cx_2357, Add(cy_2358, ((V)(e_2360))));
d_2366 = CallT(F_2356, V.Undef, cx_2357, ((V)((ToNum(cy_2358) - e_2360))));
h1_2367 = CallT(headT_1113, V.Undef, Add(cx_2357, ((V)(e_2360))), cy_2358);
h2_2368 = CallT(headT_1113, V.Undef, ((V)((ToNum(cx_2357) - e_2360))), cy_2358);
h3_2369 = CallT(headT_1113, V.Undef, cx_2357, Add(cy_2358, ((V)(e_2360))));
h4_2370 = CallT(headT_1113, V.Undef, cx_2357, ((V)((ToNum(cy_2358) - e_2360))));
mul_2371 = Fn((V _arrowThis2401, int _argc2393, V A_2399, V B_2400, V _a2397, V _a2398, V[] _rest2394) => {
return Arr(((V)(((ToNum(GetI(A_2399, 0)) * ToNum(GetI(B_2400, 0))) + (ToNum(GetI(A_2399, 1)) * ToNum(GetI(B_2400, 2)))))), ((V)(((ToNum(GetI(A_2399, 0)) * ToNum(GetI(B_2400, 1))) + (ToNum(GetI(A_2399, 1)) * ToNum(GetI(B_2400, 3)))))), ((V)(((ToNum(GetI(A_2399, 2)) * ToNum(GetI(B_2400, 0))) + (ToNum(GetI(A_2399, 3)) * ToNum(GetI(B_2400, 2)))))), ((V)(((ToNum(GetI(A_2399, 2)) * ToNum(GetI(B_2400, 1))) + (ToNum(GetI(A_2399, 3)) * ToNum(GetI(B_2400, 3)))))));
}, 2, "", true);
J_2372 = Arr(((V)(((ToNum(a_2363.Get(0)) - ToNum(b_2364.Get(0))) * k_2361))), ((V)(((ToNum(c_2365.Get(0)) - ToNum(d_2366.Get(0))) * k_2361))), ((V)(((ToNum(a_2363.Get(1)) - ToNum(b_2364.Get(1))) * k_2361))), ((V)(((ToNum(c_2365.Get(1)) - ToNum(d_2366.Get(1))) * k_2361))));
Hm_2373 = Arr(((V)(((ToNum(h1_2367.Get(0)) - ToNum(h2_2368.Get(0))) * k_2361))), ((V)(((ToNum(h3_2369.Get(0)) - ToNum(h4_2370.Get(0))) * k_2361))), ((V)(((ToNum(h1_2367.Get(1)) - ToNum(h2_2368.Get(1))) * k_2361))), ((V)(((ToNum(h3_2369.Get(1)) - ToNum(h4_2370.Get(1))) * k_2361))));
dt_2374 = (((V)(((ToNum(GetI(Hm_2373, 0)) * ToNum(GetI(Hm_2373, 3))) - (ToNum(GetI(Hm_2373, 1)) * ToNum(GetI(Hm_2373, 2)))))) is var _t2402 && Truthy(_t2402) ? _t2402 : ((V)(1D)));
m_2375 = CallT(mul_2371, V.Undef, Arr(((V)((ToNum(GetI(Hm_2373, 3)) / ToNum(dt_2374)))), ((V)(((-ToNum(GetI(Hm_2373, 1))) / ToNum(dt_2374)))), ((V)(((-ToNum(GetI(Hm_2373, 2))) / ToNum(dt_2374)))), ((V)((ToNum(GetI(Hm_2373, 0)) / ToNum(dt_2374))))), J_2372);
e1_2376 = (ToNum(Add(m_2375.Get(0), m_2375.Get(3))) / 2D);
f1_2377 = ((ToNum(m_2375.Get(0)) - ToNum(m_2375.Get(3))) / 2D);
g1_2378 = (ToNum(Add(m_2375.Get(2), m_2375.Get(1))) / 2D);
k1_2379 = ((ToNum(m_2375.Get(2)) - ToNum(m_2375.Get(1))) / 2D);
q1_2380 = Hypot(e1_2376, k1_2379);
q2_2381 = Hypot(f1_2377, g1_2378);
a1_2382 = FdLibm.Atan2(g1_2378, f1_2377);
a2_2383 = FdLibm.Atan2(k1_2379, e1_2376);
th_2384 = ((a2_2383 - a1_2382) / 2D);
ph2_2385 = ((a2_2383 + a1_2382) / 2D);
s1_2386 = Min((q1_2380 + q2_2381), 1D);
s2_2387 = (Sign((q1_2380 - q2_2381)) * Min(System.Math.Abs((q1_2380 - q2_2381)), 1D));
cf_2388 = FdLibm.Cos(ph2_2385);
sf_2389 = FdLibm.Sin(ph2_2385);
ct_2390 = FdLibm.Cos(th_2384);
st_2391 = FdLibm.Sin(th_2384);
M_2392 = CallT(mul_2371, V.Undef, Hm_2373, Call(mul_2371, V.Undef, Arr(((V)((cf_2388 * s1_2386))), ((V)(((-sf_2389) * s2_2387))), ((V)((sf_2389 * s1_2386))), ((V)((cf_2388 * s2_2387)))), Arr(((V)(ct_2390)), ((V)((-st_2391))), ((V)(st_2391)), ((V)(ct_2390)))));
return FnTup((V _arrowThis2411, int _argc2403, V x_2409, V y_2410, V _a2407, V _a2408, V[] _rest2404) => {
double u_2412 = 0;
double v_2413 = 0;
u_2412 = (ToNum(x_2409) - ToNum(cx_2357));
v_2413 = (ToNum(y_2410) - ToNum(cy_2358));
return new Tup(Add(Add(C_2362.Get(0), ((V)((ToNum(M_2392.Get(0)) * u_2412)))), ((V)((ToNum(M_2392.Get(1)) * v_2413)))), Add(Add(C_2362.Get(1), ((V)((ToNum(M_2392.Get(2)) * u_2412)))), ((V)((ToNum(M_2392.Get(3)) * v_2413)))));
return default;
}, 2, "", true);
return default;
}, 3, "", true);
CK_1142 = (GetC(D_1070, "cheekR", ref _ic1155[1290]) is var _t2414 && Truthy(_t2414) ? _t2414 : Arr(((V)(4D)), ((V)(2.6))));
InvokeC((GetC(D_1070, "cheeks", ref _ic1155[1296]) is var _t2431 && Truthy(_t2431) ? _t2431 : Arr(Arr(((V)(33D)), ((V)(56D))), Arr(((V)(67D)), ((V)(56D))))), "forEach", ref _mc1388[182], Fn((V _arrowThis2427, int _argc2415, V _a2417, V i_2421, V _a2419, V _a2420, V[] _rest2416) => {
IC[] _ic2430 = _ic;
double cy_2428 = 0;
double pk_2429 = 0;
V cx_2424 = default;
V cy0_2426 = default;
{ V _t2422 = ListOf(_a2417);
{ V _t2423 = GetIdx(_t2422, 0D);
cx_2424 = _t2423; }
{ V _t2425 = GetIdx(_t2422, 1D);
cy0_2426 = _t2425; }
}
cy_2428 = (ToNum(cy0_2426) - (sm_1140 * 0.6));
pk_2429 = (1D + (Max(0D, pf_1130) * 0.35));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "cheeks", ref _ic2430[1291]), i_2421), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2424, ((V)((((Truthy(i_2421) ? 1D : (-1D)) * Max(0D, pf_1130)) * 1.2)))), ((V)(cy_2428)), ((V)(((ToNum(GetI(CK_1142, 0)) * (1D + (sm_1140 * 0.08))) * pk_2429))), ((V)((ToNum(GetI(CK_1142, 1)) * pk_2429))), ((V)(0D)), ((V)(8D))), (Truthy(GetC(D_1070, "hugCheeks", ref _ic2430[1292])) ? Call(decal_1141, V.Undef, hugF_1126, cx_2424, ((V)(cy_2428))) : face_1117)));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "cheeks", ref _ic2430[1293]), i_2421), ((V)("opacity")), ((V)(H423((H419((((0.5 + (H419(ToNum(GetC(P_1068, "blush", ref _ic2430[1294])), 0D, 1D) * 0.45)) + (Max(0D, pf_1130) * 0.25)) + (rd_1133 * 0.3)), 0D, 1D) * ToNum(Call(zc_1121, V.Undef, (Truthy(GetC(D_1070, "hugCheeks", ref _ic2430[1295])) ? HX_1075 : cx_2424), ((V)(cy_2428)))))))));
return default;
}, 2, "", true));
ox_1143 = (ToNum(GetC(P_1068, "lx", ref _ic1155[1297])) * 2.6);
oy_1144 = (ToNum(GetC(P_1068, "ly", ref _ic1155[1298])) * 2.2);
ws_1145 = (1D + (H419(ToNum(GetC(P_1068, "wide", ref _ic1155[1299])), 0D, 1D) * 0.22));
h_1146 = H419(ToNum(GetC(P_1068, "hap", ref _ic1155[1300])), 0D, 1D);
qz_1147 = H419(ToNum(GetC(P_1068, "sqz", ref _ic1155[1301])), 0D, 1D);
cr_1148 = (H419(ToNum(GetC(P_1068, "cross", ref _ic1155[1302])), 0D, 1D) * 1.8);
ty_1149 = H419(ToNum(GetC(P_1068, "teary", ref _ic1155[1303])), 0D, 1D);
SetC(I_1067, "eyeW", Arr(), ref _ic1155[1304]);
InvokeC(GetC(D_1070, "eyes", ref _ic1155[1327]), "forEach", ref _mc1388[184], Fn((V _arrowThis2444, int _argc2432, V _a2434, V i_2438, V _a2436, V _a2437, V[] _rest2433) => {
MC[] _mc2480 = _mc;
IC[] _ic2458 = _ic;
double c_2445 = 0;
double dir_2446 = 0;
V cx_2447 = default;
double cy_2448 = 0;
double r_2449 = 0;
V o_2450 = default;
V face_2451 = default;
double sl_2452 = 0;
double @out_2453 = 0;
V eD_2454 = default;
double ha_2455 = 0;
double hk_2456 = 0;
double hd_2457 = 0;
V ex_2441 = default;
V ey_2443 = default;
{ V _t2439 = ListOf(_a2434);
{ V _t2440 = GetIdx(_t2439, 0D);
ex_2441 = _t2440; }
{ V _t2442 = GetIdx(_t2439, 1D);
ey_2443 = _t2442; }
}
c_2445 = (H419(Max(ToNum(GetC(P_1068, "close", ref _ic2458[1305])), ToNum((Truthy(i_2438) ? GetC(P_1068, "winkR", ref _ic2458[1306]) : GetC(P_1068, "winkL", ref _ic2458[1307])))), 0D, 1D) * (1D - H417((h_1146 * 1.6))));
dir_2446 = (Truthy(i_2438) ? (-1D) : 1D);
cx_2447 = Add(Add(ex_2441, ((V)(ox_1143))), ((V)((dir_2446 * cr_1148))));
cy_2448 = (ToNum(Add(ey_2443, ((V)(oy_1144)))) - (h_1146 * 0.8));
r_2449 = (ToNum(GetC(D_1070, "eyeR", ref _ic2458[1308])) * ws_1145);
o_2450 = GetK(GetC(E_1072, "eyes", ref _ic2458[1309]), i_2438);
face_2451 = (Truthy(((GetC(D_1070, "eyeDome", ref _ic2458[1311]) is var _t2459 && !Truthy(_t2459) ? _t2459 : GetC(I_1067, "tuftMap", ref _ic2458[1312])) is var _t2460 && !Truthy(_t2460) ? _t2460 : GetK(GetC(I_1067, "tuftMap", ref _ic2458[1313]), i_2438))) ? GetK(GetC(I_1067, "tuftMap", ref _ic2458[1310]), i_2438) : face0_1118);
sl_2452 = (H419(ToNum(GetC(P_1068, "sl", ref _ic2458[1314])), (-1D), 1D) * 0.32);
@out_2453 = (Truthy(i_2438) ? 1D : (-1D));
eD_2454 = Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, cx_2447, ((V)(cy_2448)), ((V)(r_2449)), ((V)(r_2449)), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis2469, int _argc2461, V x_2467, V y_2468, V _a2465, V _a2466, V[] _rest2462) => {
double dy_2470 = 0;
double ce_2471 = 0;
V X_2472 = default;
double Y_2473 = 0;
dy_2470 = (ToNum(y_2468) - cy_2448);
ce_2471 = H419((c_2445 + ((sl_2452 >= 0D) ? (sl_2452 * (0.5 + (((0.5 * @out_2453) * (ToNum(x_2467) - ToNum(cx_2447))) / r_2449))) : (((-sl_2452) * 1.25) * (0.5 - (((0.5 * @out_2453) * (ToNum(x_2467) - ToNum(cx_2447))) / r_2449))))), 0D, 1D);
X_2472 = x_2467;
Y_2473 = (cy_2448 + (dy_2470 * ((dy_2470 < 0D) ? (1D - (2D * ce_2471)) : (1D - (2D * h_1146)))));
if ((qz_1147 > 0D)) {
double cu_2474 = 0;
double u_2475 = 0;
cu_2474 = H419(((ToNum(x_2467) - ToNum(cx_2447)) / r_2449), (-1D), 1D);
u_2475 = ((dir_2446 > 0D) ? ((cu_2474 + 1D) / 2D) : ((1D - cu_2474) / 2D));
X_2472 = Call(lerp_15, V.Undef, X_2472, Add(cx_2447, ((V)(((dir_2446 * ((-0.8) + (u_2475 * 1.4))) * r_2449)))), ((V)(qz_1147)));
Y_2473 = H2476(Y_2473, (cy_2448 + (((Sign(dy_2470) * (1D - u_2475)) * 0.6) * r_2449)), qz_1147);
}
return CallT(face_2451, V.Undef, X_2472, ((V)(Y_2473)));
return default;
}, 2, "", true));
Call(set_1129, V.Undef, GetC(o_2450, "e", ref _ic2458[1315]), ((V)("d")), eD_2454);
Call(set_1129, V.Undef, GetC(o_2450, "clip", ref _ic2458[1316]), ((V)("d")), eD_2454);
Call(set_1129, V.Undef, GetC(o_2450, "e", ref _ic2458[1317]), ((V)("stroke-width")), ((V)(H423((1.3 * Max(H417(((c_2445 - 0.5) / 0.45)), H417(((h_1146 - 0.5) / 0.45)), H417((qz_1147 * 1.6))))))));
ha_2455 = (((1D - H417(((c_2445 - 0.4) / 0.25))) * (1D - H417(((h_1146 - 0.12) / 0.3)))) * (1D - H417((qz_1147 * 2.5))));
hk_2456 = (ws_1145 * (1D + (ty_1149 * 0.4)));
hd_2457 = ((c_2445 * r_2449) * 0.7);
Call(set_1129, V.Undef, GetC(o_2450, "h1", ref _ic2458[1318]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, ((V)((ToNum(cx_2447) - (1.7 * ws_1145)))), ((V)(((cy_2448 - (1.9 * ws_1145)) + hd_2457))), ((V)((1.8 * hk_2456))), ((V)((1.8 * hk_2456))), ((V)(0D)), ((V)(6D))), face_2451));
Call(set_1129, V.Undef, GetC(o_2450, "h2", ref _ic2458[1319]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2447, ((V)((1.8 * ws_1145)))), ((V)((cy_2448 + (1.6 * ws_1145)))), ((V)((0.7 * hk_2456))), ((V)((0.7 * hk_2456))), ((V)(0D)), ((V)(6D))), face_2451));
Call(set_1129, V.Undef, GetC(o_2450, "tp", ref _ic2458[1320]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, cx_2447, ((V)((cy_2448 + (r_2449 * 0.8)))), ((V)(r_2449)), ((V)((r_2449 * 0.42))), ((V)(0D)), ((V)(8D))), face_2451));
Call(set_1129, V.Undef, GetC(o_2450, "tp", ref _ic2458[1321]), ((V)("opacity")), ((V)(H423((((ty_1149 * 0.85) * (1D - qz_1147)) * (1D - H417((c_2445 * 1.5))))))));
Call(set_1129, V.Undef, GetC(o_2450, "h1", ref _ic2458[1322]), ((V)("opacity")), ((V)(H423(ha_2455))));
Call(set_1129, V.Undef, GetC(o_2450, "h2", ref _ic2458[1323]), ((V)("opacity")), ((V)(H423((ha_2455 * 0.9)))));
Call(set_1129, V.Undef, GetC(o_2450, "g", ref _ic2458[1324]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1121, V.Undef, cx_2447, ((V)(cy_2448))))))));
PushC(GetC(I_1067, "eyeW", ref _ic2458[1325]), ref _mc2480[183], Call(face_2451, V.Undef, cx_2447, ((V)(cy_2448))));
SetK(GetC(I_1067, "W", ref _ic2458[1326]), ((V)((Truthy(i_2438) ? "eyeR" : "eyeL"))), Call(face_2451, V.Undef, cx_2447, ((V)(cy_2448))));
return default;
}, 2, "", true));
{
V MX0_2481 = default;
V MY0_2482 = default;
V MH0_2483 = default;
V mk0_2484 = default;
double op_2485 = 0;
double fr_2486 = 0;
double mw_2487 = 0;
double hw_2488 = 0;
V y0_2489 = default;
double d_2490 = 0;
double ym_2491 = 0;
V lip_2492 = default;
V mv_2493 = default;
double tg_2494 = 0;
{ V _t2495 = (GetC(D_1070, "mouth", ref _ic1155[1328]) is var _t2496 && Truthy(_t2496) ? _t2496 : Arr(((V)(50D)), ((V)(58D)), ((V)(3.5))));
{ V _t2497 = ListOf(_t2495);
{ V _t2498 = GetIdx(_t2497, 0D);
MX0_2481 = _t2498; }
{ V _t2499 = GetIdx(_t2497, 1D);
MY0_2482 = _t2499; }
{ V _t2500 = GetIdx(_t2497, 2D);
MH0_2483 = _t2500; }
} }
mk0_2484 = (!GetC(D_1070, "mouthD", ref _ic1155[1330]).IsNullish ? GetC(D_1070, "mouthD", ref _ic1155[1329]) : ((V)((ToNum(MH0_2483) / 3.5))));
op_2485 = H419(ToNum(GetC(P_1068, "open", ref _ic1155[1331])), 0D, 1D);
fr_2486 = H419(ToNum(GetC(P_1068, "frown", ref _ic1155[1332])), 0D, 1D);
mw_2487 = (ToNum(GetC(P_1068, "mw", ref _ic1155[1333])) * (1D + (sm_1140 * 0.12)));
hw_2488 = ((ToNum(MH0_2483) * mw_2487) * (1D + (op_2485 * 0.3)));
y0_2489 = Add(MY0_2482, ((V)(((((-sm_1140) * 0.5) + (fr_2486 * 1.3)) * ToNum(mk0_2484)))));
d_2490 = ((((2.3 * (1D + (sm_1140 * 0.45))) - (fr_2486 * 4D)) * (1D - (op_2485 * 0.55))) * ToNum(mk0_2484));
ym_2491 = (ToNum(MY0_2482) - ((fr_2486 * 0.2) * ToNum(mk0_2484)));
lip_2492 = ((V)((Truthy(GetC(D_1070, "mouthOne", ref _ic1155[1334])) ? JsStrBuf.Begin().S("M").N(H423((ToNum(MX0_2481) - hw_2488))).S(" ").N(H423(ToNum(y0_2489))).S(" Q").N(H423(ToNum(MX0_2481))).S(" ").N(H423(ToNum(Add(y0_2489, ((V)((d_2490 * 2.2))))))).S(" ").N(H423(ToNum(Add(MX0_2481, ((V)(hw_2488)))))).S(" ").N(H423(ToNum(y0_2489))).End() : JsStrBuf.Begin().S("M").N(H423((ToNum(MX0_2481) - hw_2488))).S(" ").N(H423(ToNum(y0_2489))).S(" Q").N(H423((ToNum(MX0_2481) - (hw_2488 / 2D)))).S(" ").N(H423(ToNum(Add(y0_2489, ((V)(d_2490)))))).S(" ").N(H423(ToNum(MX0_2481))).S(" ").N(H423(ym_2491)).S(" Q").N(H423(ToNum(Add(MX0_2481, ((V)((hw_2488 / 2D))))))).S(" ").N(H423((ym_2491 + d_2490))).S(" ").N(H423(ToNum(Add(MX0_2481, ((V)(hw_2488)))))).S(" ").N(H423(ToNum(y0_2489))).End())));
mv_2493 = Call(zc_1121, V.Undef, MX0_2481, MY0_2482);
Call(set_1129, V.Undef, GetC(E_1072, "mouth", ref _ic1155[1335]), ((V)("d")), Call(toD_32, V.Undef, Call(parsePath_26, V.Undef, lip_2492), face_1117));
Call(set_1129, V.Undef, GetC(E_1072, "mouth", ref _ic1155[1336]), ((V)("opacity")), ((V)(H423(ToNum(mv_2493)))));
if ((op_2485 > 0.03)) {
Call(set_1129, V.Undef, GetC(E_1072, "mopen", ref _ic1155[1337]), ((V)("d")), Call(toD_32, V.Undef, Call(parsePath_26, V.Undef, ((V)(JsStrBuf.Begin().V(lip_2492).S(" C").N(H423(ToNum(Add(MX0_2481, ((V)(hw_2488)))))).S(" ").N(H423(ToNum(Add(y0_2489, ((V)(((op_2485 * 8D) * ToNum(mk0_2484)))))))).S(" ").N(H423((ToNum(MX0_2481) - hw_2488))).S(" ").N(H423(ToNum(Add(y0_2489, ((V)(((op_2485 * 8D) * ToNum(mk0_2484)))))))).S(" ").N(H423((ToNum(MX0_2481) - hw_2488))).S(" ").N(H423(ToNum(y0_2489))).S("Z").End()))), face_1117));
Call(set_1129, V.Undef, GetC(E_1072, "tongue", ref _ic1155[1338]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, MX0_2481, Add(y0_2489, ((V)(((op_2485 * 4.2) * ToNum(mk0_2484))))), ((V)((((2.3 * op_2485) * mw_2487) * ToNum(mk0_2484)))), ((V)(((1.4 * op_2485) * ToNum(mk0_2484)))), ((V)(0D)), ((V)(8D))), face_1117));
Call(set_1129, V.Undef, GetC(E_1072, "mopen", ref _ic1155[1339]), ((V)("opacity")), ((V)(H423(ToNum(mv_2493)))));
Call(set_1129, V.Undef, GetC(E_1072, "tongue", ref _ic1155[1340]), ((V)("opacity")), ((V)(H423(ToNum(mv_2493)))));
} else {
Call(set_1129, V.Undef, GetC(E_1072, "mopen", ref _ic1155[1341]), ((V)("opacity")), ((V)(0D)));
Call(set_1129, V.Undef, GetC(E_1072, "tongue", ref _ic1155[1342]), ((V)("opacity")), ((V)(0D)));
}
tg_2494 = H419(ToNum(GetC(P_1068, "tongue", ref _ic1155[1343])), 0D, 1D);
Call(set_1129, V.Undef, GetC(E_1072, "tout", ref _ic1155[1344]), ((V)("opacity")), ((V)(H423((ToNum(mv_2493) * H417((tg_2494 * 3D)))))));
if ((tg_2494 > 0.02)) {
Call(set_1129, V.Undef, GetC(E_1072, "tout", ref _ic1155[1345]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, MX0_2481, Add(y0_2489, ((V)(((1.3 + (tg_2494 * 1.9)) * ToNum(mk0_2484))))), ((V)(((2.2 * (1D + (tg_2494 * 0.15))) * ToNum(mk0_2484)))), ((V)(((1D + (tg_2494 * 1.7)) * ToNum(mk0_2484)))), ((V)(0D)), ((V)(8D))), face_1117));
}
}
{
V M0_2501 = default;
V N0_2502 = default;
M0_2501 = (GetC(D_1070, "mouth", ref _ic1155[1346]) is var _t2503 && Truthy(_t2503) ? _t2503 : Arr(((V)(50D)), ((V)(58D))));
N0_2502 = (GetC(D_1070, "nose", ref _ic1155[1347]) is var _t2504 && Truthy(_t2504) ? _t2504 : Arr(((V)(50D)), ((V)(54D))));
SetC(GetC(I_1067, "W", ref _ic1155[1348]), "mouth", Call(face_1117, V.Undef, GetI(M0_2501, 0), GetI(M0_2501, 1)), ref _ic1155[1349]);
if (!(Truthy(GetC(D_1070, "snout", ref _ic1155[1350])))) {
SetC(GetC(I_1067, "W", ref _ic1155[1351]), "nose", Call(face_1117, V.Undef, GetI(N0_2502, 0), GetI(N0_2502, 1)), ref _ic1155[1352]);
}
}
SetC(GetC(I_1067, "W", ref _ic1155[1353]), "body", Call(glob_1107, V.Undef, ((V)(50D)), ((V)(78D))), ref _ic1155[1354]);
SetC(GetC(I_1067, "W", ref _ic1155[1355]), "belly", Call(glob_1107, V.Undef, ((V)(50D)), ((V)(83D))), ref _ic1155[1356]);
SetC(GetC(I_1067, "W", ref _ic1155[1357]), "sideL", Call(glob_1107, V.Undef, ((V)(30D)), ((V)(78D))), ref _ic1155[1358]);
SetC(GetC(I_1067, "W", ref _ic1155[1359]), "sideR", Call(glob_1107, V.Undef, ((V)(70D)), ((V)(78D))), ref _ic1155[1360]);
wk_1150 = H419(ToNum((GetC(P_1068, "wsk", ref _ic1155[1361]) is var _t2505 && Truthy(_t2505) ? _t2505 : ((V)(0D)))), 0D, 1D);
wFold_1151 = Fn((V _arrowThis2514, int _argc2506, V w_2512, V sg_2513, V _a2510, V _a2511, V[] _rest2507) => {
MC[] _mc2545 = _mc;
IC[] _ic2520 = _ic;
V r0_2515 = default;
double a_2516 = 0;
double ca_2517 = 0;
double sa_2518 = 0;
double k_2519 = 0;
r0_2515 = GetI(GetC(GetI(w_2512, 0), "p", ref _ic2520[1362]), 0);
a_2516 = ((0.34 * wk_1150) * ToNum(sg_2513));
ca_2517 = FdLibm.Cos(a_2516);
sa_2518 = FdLibm.Sin(a_2516);
k_2519 = (1D - (0.5 * wk_1150));
return InvokeC(w_2512, "map", ref _mc2545[186], Fn((V _arrowThis2528, int _argc2521, V g_2527, V _a2524, V _a2525, V _a2526, V[] _rest2522) => {
MC[] _mc2544 = _mc;
IC[] _ic2529 = _ic;
return (SEqS(GetC(g_2527, "c", ref _ic2529[1365]), "Z") ? g_2527 : Lit(ref _sh[21], _ln[21], GetC(g_2527, "c", ref _ic2529[1363]), InvokeC(GetC(g_2527, "p", ref _ic2529[1364]), "map", ref _mc2544[185], FnTup((V _arrowThis2541, int _argc2530, V _a2532, V _a2533, V _a2534, V _a2535, V[] _rest2531) => {
double dx_2542 = 0;
double dy_2543 = 0;
V x_2538 = default;
V y_2540 = default;
{ V _t2536 = ListOf(_a2532);
{ V _t2537 = GetIdx(_t2536, 0D);
x_2538 = _t2537; }
{ V _t2539 = GetIdx(_t2536, 1D);
y_2540 = _t2539; }
}
dx_2542 = ((ToNum(x_2538) - ToNum(GetI(r0_2515, 0))) * k_2519);
dy_2543 = ((ToNum(y_2540) - ToNum(GetI(r0_2515, 1))) * k_2519);
return new Tup(((V)((ToNum(Add(GetI(r0_2515, 0), ((V)((dx_2542 * ca_2517))))) - (dy_2543 * sa_2518)))), Add(Add(GetI(r0_2515, 1), ((V)((dx_2542 * sa_2518)))), ((V)((dy_2543 * ca_2517)))));
return default;
}, 1, "", true))));
}, 1, "", true));
return default;
}, 2, "", true);
InvokeC(GetC(R_1071, "wh", ref _ic1155[1368]), "forEach", ref _mc1388[187], Fn((V _arrowThis2554, int _argc2546, V w_2552, V i_2553, V _a2550, V _a2551, V[] _rest2547) => {
IC[] _ic2557 = _ic;
double sd_2555 = 0;
double far_2556 = 0;
sd_2555 = (LtN(i_2553, 2D) ? (-1D) : 1D);
far_2556 = (1D - H417((((syh_1093 * sd_2555) - 0.06) / 0.22)));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "wh", ref _ic2557[1366]), i_2553), ((V)("d")), Call(toD_32, V.Undef, ((wk_1150 > 0.01) ? Call(wFold_1151, V.Undef, w_2552, ((V)(((SEqN(i_2553, 0D) || SEqN(i_2553, 3D)) ? 1D : (-1D))))) : w_2552), face_1117));
Call(set_1129, V.Undef, GetK(GetC(E_1072, "wh", ref _ic2557[1367]), i_2553), ((V)("opacity")), ((V)(H423(((0.8 * ToNum(Call(zc_1121, V.Undef, ((V)((LtN(i_2553, 2D) ? 36D : 64D))), ((V)(56D))))) * far_2556)))));
return default;
}, 2, "", true));
if (Truthy((GetC(E_1072, "spots3", ref _ic1155[1369]) is var _t2558 && !Truthy(_t2558) ? _t2558 : GetC(D_1070, "body3", ref _ic1155[1370])))) {
V bx_2559 = default;
V by_2560 = default;
V bz_2561 = default;
V brx_2562 = default;
V bry_2563 = default;
V brz_2564 = default;
double t3_2565 = 0;
double c3_2566 = 0;
double s3_2567 = 0;
JsStrBuf dd_2568 = null;
{ V _t2569 = GetC(GetC(D_1070, "body3", ref _ic1155[1371]), "c", ref _ic1155[1372]);
{ V _t2570 = ListOf(_t2569);
{ V _t2571 = GetIdx(_t2570, 0D);
bx_2559 = _t2571; }
{ V _t2572 = GetIdx(_t2570, 1D);
by_2560 = _t2572; }
{ V _t2573 = GetIdx(_t2570, 2D);
bz_2561 = _t2573; }
} }
{ V _t2574 = GetC(GetC(D_1070, "body3", ref _ic1155[1373]), "r", ref _ic1155[1374]);
{ V _t2575 = ListOf(_t2574);
{ V _t2576 = GetIdx(_t2575, 0D);
brx_2562 = _t2576; }
{ V _t2577 = GetIdx(_t2575, 1D);
bry_2563 = _t2577; }
{ V _t2578 = GetIdx(_t2575, 2D);
brz_2564 = _t2578; }
} }
t3_2565 = (ToNum((GetC(GetC(D_1070, "body3", ref _ic1155[1375]), "tilt", ref _ic1155[1376]) is var _t2579 && Truthy(_t2579) ? _t2579 : ((V)(0D)))) * D2R_11);
c3_2566 = FdLibm.Cos(t3_2565);
s3_2567 = FdLibm.Sin(t3_2565);
dd_2568 = new JsStrBuf("");
InvokeC(GetC(GetC(D_1070, "spots3", ref _ic1155[1377]), "pts", ref _ic1155[1378]), "forEach", ref _mc1388[189], Fn((V _arrowThis2593, int _argc2580, V _a2582, V _a2583, V _a2584, V _a2585, V[] _rest2581) => {
MC[] _mc2626 = _mc;
double A_2594 = 0;
double B_2595 = 0;
double lx_2596 = 0;
double ly_2597 = 0;
double lz_2598 = 0;
double X_2599 = 0;
double Y_2600 = 0;
double Z_2601 = 0;
double nlx_2602 = 0;
double nly_2603 = 0;
double nlz_2604 = 0;
double NX_2605 = 0;
double NY_2606 = 0;
double NZ_2607 = 0;
V NL_2608 = default;
double fz_2609 = 0;
double sx_2610 = 0;
V sy_2611 = default;
double nxs_2612 = 0;
double nys_2613 = 0;
V nl_2614 = default;
double ux_2615 = 0;
double uy_2616 = 0;
double mn_2617 = 0;
V pts_2618 = default;
V a_2588 = default;
V b_2590 = default;
V r_2592 = default;
{ V _t2586 = ListOf(_a2582);
{ V _t2587 = GetIdx(_t2586, 0D);
a_2588 = _t2587; }
{ V _t2589 = GetIdx(_t2586, 1D);
b_2590 = _t2589; }
{ V _t2591 = GetIdx(_t2586, 2D);
r_2592 = _t2591; }
}
A_2594 = (ToNum(a_2588) * D2R_11);
B_2595 = (ToNum(b_2590) * D2R_11);
lx_2596 = ((ToNum(brx_2562) * FdLibm.Cos(B_2595)) * FdLibm.Sin(A_2594));
ly_2597 = ((-ToNum(bry_2563)) * FdLibm.Sin(B_2595));
lz_2598 = ((ToNum(brz_2564) * FdLibm.Cos(B_2595)) * FdLibm.Cos(A_2594));
X_2599 = lx_2596;
Y_2600 = ((ly_2597 * c3_2566) - (lz_2598 * s3_2567));
Z_2601 = ((ly_2597 * s3_2567) + (lz_2598 * c3_2566));
nlx_2602 = (lx_2596 / (ToNum(brx_2562) * ToNum(brx_2562)));
nly_2603 = (ly_2597 / (ToNum(bry_2563) * ToNum(bry_2563)));
nlz_2604 = (lz_2598 / (ToNum(brz_2564) * ToNum(brz_2564)));
NX_2605 = nlx_2602;
NY_2606 = ((nly_2603 * c3_2566) - (nlz_2604 * s3_2567));
NZ_2607 = ((nly_2603 * s3_2567) + (nlz_2604 * c3_2566));
NL_2608 = (((V)(Hypot(NX_2605, NY_2606, NZ_2607))) is var _t2619 && Truthy(_t2619) ? _t2619 : ((V)(1D)));
fz_2609 = ((((-NX_2605) * syb_1091) + (NZ_2607 * cyb_1090)) / ToNum(NL_2608));
if ((fz_2609 < 0.06)) {
return default;
}
sx_2610 = ((50D + ((ToNum(Add(bx_2559, ((V)(X_2599)))) - 50D) * cyb_1090)) + (ToNum(Add(bz_2561, ((V)(Z_2601)))) * syb_1091));
sy_2611 = Add(by_2560, ((V)(Y_2600)));
nxs_2612 = ((NX_2605 * cyb_1090) + (NZ_2607 * syb_1091));
nys_2613 = NY_2606;
nl_2614 = (((V)(Hypot(nxs_2612, nys_2613))) is var _t2620 && Truthy(_t2620) ? _t2620 : ((V)(1D)));
ux_2615 = (nxs_2612 / ToNum(nl_2614));
uy_2616 = (nys_2613 / ToNum(nl_2614));
mn_2617 = (ToNum(r_2592) * fz_2609);
pts_2618 = Arr();
{
double k_2621 = 0;
k_2621 = 0D;
while (true) {
if (!((k_2621 < 10D))) break;
double t_2623 = 0;
double c_2624 = 0;
double s_2625 = 0;
t_2623 = ((k_2621 / 10D) * TAU_12);
c_2624 = FdLibm.Cos(t_2623);
s_2625 = FdLibm.Sin(t_2623);
PushC(pts_2618, ref _mc2626[188], Call(glob_1107, V.Undef, ((V)(((sx_2610 - ((uy_2616 * ToNum(r_2592)) * c_2624)) + ((ux_2615 * mn_2617) * s_2625)))), Add(Add(sy_2611, ((V)(((ux_2615 * ToNum(r_2592)) * c_2624)))), ((V)(((uy_2616 * mn_2617) * s_2625))))));
k_2621++;
}
}
dd_2568.V(Call(closedD_36, V.Undef, pts_2618));
return default;
}, 1, "", true));
Call(set_1129, V.Undef, GetC(E_1072, "spots3", ref _ic1155[1379]), ((V)("d")), (((V)(dd_2568.Str)) is var _t2627 && Truthy(_t2627) ? _t2627 : ((V)("M0 0"))));
}
if (Truthy(((GetC(E_1072, "belly", ref _ic1155[1380]) is var _t2628 && !Truthy(_t2628) ? _t2628 : GetC(D_1070, "body3", ref _ic1155[1381])) is var _t2629 && !Truthy(_t2629) ? _t2629 : GetC(D_1070, "belly", ref _ic1155[1382])))) {
V bx_2630 = default;
V by_2631 = default;
V bz_2632 = default;
V brx_2633 = default;
V bry_2634 = default;
V brz_2635 = default;
V bf_2636 = default;
{ V _t2637 = GetC(GetC(D_1070, "body3", ref _ic1155[1383]), "c", ref _ic1155[1384]);
{ V _t2638 = ListOf(_t2637);
{ V _t2639 = GetIdx(_t2638, 0D);
bx_2630 = _t2639; }
{ V _t2640 = GetIdx(_t2638, 1D);
by_2631 = _t2640; }
{ V _t2641 = GetIdx(_t2638, 2D);
bz_2632 = _t2641; }
} }
{ V _t2642 = GetC(GetC(D_1070, "body3", ref _ic1155[1385]), "r", ref _ic1155[1386]);
{ V _t2643 = ListOf(_t2642);
{ V _t2644 = GetIdx(_t2643, 0D);
brx_2633 = _t2644; }
{ V _t2645 = GetIdx(_t2643, 1D);
bry_2634 = _t2645; }
{ V _t2646 = GetIdx(_t2643, 2D);
brz_2635 = _t2646; }
} }
bf_2636 = FnTup((V _arrowThis2655, int _argc2647, V x_2653, V y_2654, V _a2651, V _a2652, V[] _rest2648) => {
double dx_2656 = 0;
double v_2657 = 0;
double cw_2658 = 0;
double w_2659 = 0;
double dd_2660 = 0;
double q_2661 = 0;
V z_2662 = default;
double rim_2663 = 0;
double Xc_2664 = 0;
dx_2656 = (ToNum(x_2653) - ToNum(bx_2630));
v_2657 = H419(((ToNum(y_2654) - ToNum(by_2631)) / ToNum(bry_2634)), (-0.98), 0.98);
cw_2658 = System.Math.Sqrt((1D - (v_2657 * v_2657)));
w_2659 = (ToNum(brx_2633) * cw_2658);
dd_2660 = (ToNum(brz_2635) * cw_2658);
q_2661 = (1D - ((dx_2656 / w_2659) * (dx_2656 / w_2659)));
z_2662 = Add(bz_2632, ((V)((dd_2660 * System.Math.Sqrt(Max(0D, q_2661))))));
rim_2663 = Hypot((w_2659 * cyb_1090), (dd_2660 * syb_1091));
Xc_2664 = (ToNum(bz_2632) * syb_1091);
return CallT(glob_1107, V.Undef, ((V)((50D + H419(((dx_2656 * cyb_1090) + (ToNum(z_2662) * syb_1091)), (Xc_2664 - rim_2663), (Xc_2664 + rim_2663))))), y_2654);
return default;
}, 2, "", true);
Call(set_1129, V.Undef, GetC(E_1072, "belly", ref _ic1155[1387]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC((GetC(R_1071, "bellyP", ref _ic1155[1388]) is var _t2673 && Truthy(_t2673) ? _t2673 : SetC(R_1071, "bellyP", InvokeC(Call(flat_34, V.Undef, GetC(R_1071, "belly", ref _ic1155[1389]), ((V)(4D))), "slice", ref _mc1388[190], ((V)(0D)), ((V)((-1D)))), ref _ic1155[1390])), "map", ref _mc1388[191], FnTup((V _arrowThis2672, int _argc2665, V p_2671, V _a2668, V _a2669, V _a2670, V[] _rest2666) => {
return CallT(bf_2636, V.Undef, GetI(p_2671, 0), GetI(p_2671, 1));
}, 1, "", true))));
Call(set_1129, V.Undef, GetC(E_1072, "belly", ref _ic1155[1391]), ((V)("opacity")), ((V)(H423(H417(((cyb_1090 - 0.15) / 0.45))))));
} else {
if (Truthy(GetC(E_1072, "belly", ref _ic1155[1392]))) {
if (Truthy((GetC(D_1070, "bellyTurn", ref _ic1155[1393]) is var _t2674 && !Truthy(_t2674) ? _t2674 : GetC(D_1070, "belly", ref _ic1155[1394])))) {
V BX_2675 = default;
V BY_2676 = default;
V BW_2677 = default;
V BH_2678 = default;
V bf_2679 = default;
{ V _t2680 = GetC(D_1070, "body", ref _ic1155[1395]);
{ V _t2681 = ListOf(_t2680);
{ V _t2682 = GetIdx(_t2681, 0D);
BX_2675 = _t2682; }
{ V _t2683 = GetIdx(_t2681, 1D);
BY_2676 = _t2683; }
{ V _t2684 = GetIdx(_t2681, 2D);
BW_2677 = _t2684; }
{ V _t2685 = GetIdx(_t2681, 3D);
BH_2678 = _t2685; }
} }
bf_2679 = FnTup((V _arrowThis2694, int _argc2686, V x_2692, V y_2693, V _a2690, V _a2691, V[] _rest2687) => {
double dx_2695 = 0;
double v_2696 = 0;
double w_2697 = 0;
double wc_2698 = 0;
double q_2699 = 0;
double z_2700 = 0;
double X_2701 = 0;
dx_2695 = (ToNum(x_2692) - ToNum(BX_2675));
v_2696 = H419(((ToNum(y_2693) - ToNum(BY_2676)) / ToNum(BH_2678)), (-1D), 1D);
w_2697 = (ToNum(BW_2677) * System.Math.Sqrt((1D - (v_2696 * v_2696))));
wc_2698 = (ToNum(BW_2677) * System.Math.Sqrt((1D - ((v_2696 * v_2696) * 0.36))));
q_2699 = ((wc_2698 * wc_2698) - (dx_2695 * dx_2695));
z_2700 = ((q_2699 > 0D) ? System.Math.Sqrt(q_2699) : 0D);
X_2701 = ((dx_2695 * cyb_1090) + (z_2700 * syb_1091));
if (((((-dx_2695) * syb_1091) + (z_2700 * cyb_1090)) < 0D)) {
X_2701 = (((X_2701 < 0D) ? (-1D) : 1D) * wc_2698);
}
return CallT(glob_1107, V.Undef, Add(BX_2675, ((V)(H419(X_2701, (-w_2697), w_2697)))), y_2693);
return default;
}, 2, "", true);
Call(set_1129, V.Undef, GetC(E_1072, "belly", ref _ic1155[1396]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC((GetC(R_1071, "bellyP", ref _ic1155[1397]) is var _t2710 && Truthy(_t2710) ? _t2710 : SetC(R_1071, "bellyP", InvokeC(Call(flat_34, V.Undef, GetC(R_1071, "belly", ref _ic1155[1398]), ((V)(4D))), "slice", ref _mc1388[192], ((V)(0D)), ((V)((-1D)))), ref _ic1155[1399])), "map", ref _mc1388[193], FnTup((V _arrowThis2709, int _argc2702, V p_2708, V _a2705, V _a2706, V _a2707, V[] _rest2703) => {
return CallT(bf_2679, V.Undef, GetI(p_2708, 0), GetI(p_2708, 1));
}, 1, "", true))));
Call(set_1129, V.Undef, GetC(E_1072, "belly", ref _ic1155[1400]), ((V)("opacity")), ((V)(H423(H417(((cyb_1090 + 0.3) / 0.4))))));
} else {
Call(set_1129, V.Undef, GetC(E_1072, "belly", ref _ic1155[1401]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "belly", ref _ic1155[1402]), glob_1107));
}
}
}
if (Truthy(GetC(E_1072, "coat", ref _ic1155[1403]))) {
V K_2711 = default;
V ed_2712 = default;
V ld_2713 = default;
V p2s_2714 = default;
double br_2715 = 0;
V LA_2716 = default;
double gl_2717 = 0;
V PJ_2718 = default;
V SM2_2719 = default;
JsStrBuf mB_2720 = null;
JsStrBuf mBF_2721 = null;
JsStrBuf mHF_2722 = null;
V LS_2723 = default;
V cS_2724 = default;
V f_2725 = default;
V put_2726 = default;
K_2711 = GetC(R_1071, "coat", ref _ic1155[1404]);
ed_2712 = (GetC(I_1067, "ed", ref _ic1155[1405]) is var _t2727 && Truthy(_t2727) ? _t2727 : ((V)(0D)));
ld_2713 = (GetC(I_1067, "ld", ref _ic1155[1406]) is var _t2728 && Truthy(_t2728) ? _t2728 : ((V)(0D)));
p2s_2714 = Fn((V _arrowThis2736, int _argc2729, V q_2735, V _a2732, V _a2733, V _a2734, V[] _rest2730) => {
return ((V)(JsStrBuf.Begin().N(H423(ToNum(GetI(q_2735, 0)))).S(" ").N(H423(ToNum(GetI(q_2735, 1)))).End()));
}, 1, "", true);
br_2715 = H419(Max(ToNum((GetC(P_1068, "bristle", ref _ic1155[1407]) is var _t2737 && Truthy(_t2737) ? _t2737 : ((V)(0D)))), (H419(ToNum(GetC(P_1068, "wide", ref _ic1155[1408])), 0D, 1D) * 0.85), (H417((((-ToNum(GetC(P_1068, "pitch", ref _ic1155[1409]))) - 0.3) / 0.25)) * H417(((sq_1101 - 0.08) / 0.06)))), 0D, 1D);
LA_2716 = InvokeC(GetC(K_2711, "lay", ref _ic1155[1411]), "map", ref _mc1388[194], Fn((V _arrowThis2746, int _argc2738, V v_2744, V j_2745, V _a2742, V _a2743, V[] _rest2739) => {
IC[] _ic2747 = _ic;
return Add(v_2744, ((V)(((ToNum(GetK(GetC(K_2711, "layUp", ref _ic2747[1410]), j_2745)) - ToNum(v_2744)) * br_2715))));
}, 2, "", true));
gl_2717 = (1D + (br_2715 * 0.22));
PJ_2718 = FnTup((V _arrowThis2756, int _argc2748, V p_2754, V w_2755, V _a2752, V _a2753, V[] _rest2749) => {
V B_2757 = default;
V zb_2758 = default;
V A_2759 = default;
V za_2760 = default;
B_2757 = Call(byw_1127, V.Undef, GetI(p_2754, 0), GetI(p_2754, 1), GetI(p_2754, 2));
zb_2758 = Call(bywZ_1128, V.Undef, GetI(p_2754, 0), GetI(p_2754, 2));
if (LeN(w_2755, 0.002)) {
return new Tup(B_2757, zb_2758);
}
A_2759 = Call(sph_1115, V.Undef, GetI(p_2754, 0), GetI(p_2754, 1), GetI(p_2754, 2));
za_2760 = Call(sphZ_1116, V.Undef, GetI(p_2754, 0), GetI(p_2754, 1), GetI(p_2754, 2));
if (GeN(w_2755, 0.998)) {
return new Tup(A_2759, za_2760);
}
return new Tup(Arr(Add(GetI(B_2757, 0), ((V)(((ToNum(GetI(A_2759, 0)) - ToNum(GetI(B_2757, 0))) * ToNum(w_2755))))), Add(GetI(B_2757, 1), ((V)(((ToNum(GetI(A_2759, 1)) - ToNum(GetI(B_2757, 1))) * ToNum(w_2755)))))), Add(zb_2758, ((V)(((ToNum(za_2760) - ToNum(zb_2758)) * ToNum(w_2755))))));
return default;
}, 2, "", true);
SM2_2719 = InvokeC(GetC(K_2711, "mesh", ref _ic1155[1415]), "map", ref _mc1388[196], Fn((V _arrowThis2768, int _argc2761, V row_2767, V _a2764, V _a2765, V _a2766, V[] _rest2762) => {
MC[] _mc2781 = _mc;
return InvokeC(row_2767, "map", ref _mc2781[195], Fn((V _arrowThis2776, int _argc2769, V v_2775, V _a2772, V _a2773, V _a2774, V[] _rest2770) => {
IC[] _ic2780 = _ic;
V q_2777 = default;
V z_2778 = default;
{ Tup _t2779 = CallT(PJ_2718, V.Undef, GetC(v_2775, "p", ref _ic2780[1412]), GetC(v_2775, "w", ref _ic2780[1413])).Listed();
q_2777 = _t2779.Get(0);
z_2778 = _t2779.Get(1);
}
return Lit(ref _sh[22], _ln[22], q_2777, z_2778, GetC(v_2775, "w", ref _ic2780[1414]));
return default;
}, 1, "", true));
}, 1, "", true));
mB_2720 = JsStrBuf.Local("");
mBF_2721 = JsStrBuf.Local("");
mHF_2722 = JsStrBuf.Local("");
{
double r_2782 = 0;
r_2782 = 0D;
while (true) {
if (!((r_2782 < (ToNum(GetLen(SM2_2719)) - 1D)))) break;
{
double i_2784 = 0;
i_2784 = 0D;
while (true) {
if (!(Lt(((V)(i_2784)), GetLen(GetIdx(SM2_2719, r_2782))))) break;
double i2_2786 = 0;
V c_2787 = default;
V w_2788 = default;
double ar_2789 = 0;
V d_2790 = default;
i2_2786 = ((i_2784 + 1D) % ToNum(GetLen(GetIdx(SM2_2719, r_2782))));
c_2787 = Arr(GetIdx(GetIdx(SM2_2719, r_2782), i_2784), GetIdx(GetIdx(SM2_2719, r_2782), i2_2786), GetIdx(GetIdx(SM2_2719, (r_2782 + 1D)), i2_2786), GetIdx(GetIdx(SM2_2719, (r_2782 + 1D)), i_2784));
w_2788 = InvokeC(c_2787, "map", ref _mc1388[197], Fn((V _arrowThis2798, int _argc2791, V o_2797, V _a2794, V _a2795, V _a2796, V[] _rest2792) => {
IC[] _ic2799 = _ic;
return GetC(o_2797, "q", ref _ic2799[1416]);
}, 1, "", true));
ar_2789 = 0D;
{
double k_2800 = 0;
k_2800 = 0D;
while (true) {
if (!((k_2800 < 4D))) break;
V A_2802 = default;
V B_2803 = default;
A_2802 = GetIdx(w_2788, k_2800);
B_2803 = GetIdx(w_2788, ((k_2800 + 1D) % 4D));
ar_2789 = (ar_2789 + ((ToNum(GetI(A_2802, 0)) * ToNum(GetI(B_2803, 1))) - (ToNum(GetI(B_2803, 0)) * ToNum(GetI(A_2802, 1)))));
k_2800++;
}
}
if ((ar_2789 < 0D)) {
InvokeC(w_2788, "reverse", ref _mc1388[198]);
}
d_2790 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2788, "map", ref _mc1388[199], p2s_2714), "join", ref _mc1388[200], ((V)(" L")))).S("Z").End()));
if (((ToNum(Add(Add(Add(GetC(GetI(c_2787, 0), "z", ref _ic1155[1417]), GetC(GetI(c_2787, 1), "z", ref _ic1155[1418])), GetC(GetI(c_2787, 2), "z", ref _ic1155[1419])), GetC(GetI(c_2787, 3), "z", ref _ic1155[1420]))) / 4D) > 0D)) {
if (((ToNum(Add(Add(Add(GetC(GetI(c_2787, 0), "w", ref _ic1155[1421]), GetC(GetI(c_2787, 1), "w", ref _ic1155[1422])), GetC(GetI(c_2787, 2), "w", ref _ic1155[1423])), GetC(GetI(c_2787, 3), "w", ref _ic1155[1424]))) / 4D) > 0.5)) {
mHF_2722.V(d_2790);
} else {
mBF_2721.V(d_2790);
}
} else {
mB_2720.V(d_2790);
}
i_2784++;
}
}
r_2782++;
}
}
LS_2723 = Lit(ref _sh[23], _ln[23], Arr(), Arr(), Arr());
cS_2724 = CallT(PJ_2718, V.Undef, Arr(((V)(50D)), ((V)(62D)), ((V)(0D))), ((V)(0.5))).Get(0);
f_2725 = GetC(K_2711, "tipF", ref _ic1155[1425]);
InvokeC(GetC(K_2711, "sp", ref _ic1155[1438]), "forEach", ref _mc1388[204], Fn((V _arrowThis2811, int _argc2804, V s_2810, V _a2807, V _a2808, V _a2809, V[] _rest2805) => {
MC[] _mc2844 = _mc;
IC[] _ic2834 = _ic;
V ou_2812 = default;
V dv_2813 = default;
V dl_2814 = default;
double ln_2815 = 0;
V tip_2816 = default;
V A_2817 = default;
V zr_2818 = default;
V Tt_2819 = default;
V zt_2820 = default;
double k_2821 = 0;
double vx_2822 = 0;
double vy_2823 = 0;
double L_2824 = 0;
double nx_2825 = 0;
double ny_2826 = 0;
V w_2827 = default;
double wob_2828 = 0;
V T_2829 = default;
V B1_2830 = default;
V B2_2831 = default;
V d_2832 = default;
V dt_2833 = default;
ou_2812 = Add(GetI(LA_2716, 0), ((V)((ToNum(GetC(s_2810, "rim", ref _ic2834[1426])) * (1D - br_2715)))));
dv_2813 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2844[201], Fn((V _arrowThis2842, int _argc2835, V j_2841, V _a2838, V _a2839, V _a2840, V[] _rest2836) => {
IC[] _ic2843 = _ic;
return Add(((V)(((ToNum(GetK(GetC(s_2810, "n", ref _ic2843[1427]), j_2841)) * ToNum(ou_2812)) + (ToNum(GetK(GetC(s_2810, "e", ref _ic2843[1428]), j_2841)) * ToNum(GetI(LA_2716, 1)))))), (SEqN(j_2841, 1D) ? GetI(LA_2716, 2) : ((V)(0D))));
}, 1, "", true));
dl_2814 = (((V)(Hypot(ToNum(GetI(dv_2813, 0)), ToNum(GetI(dv_2813, 1)), ToNum(GetI(dv_2813, 2))))) is var _t2845 && Truthy(_t2845) ? _t2845 : ((V)(1D)));
ln_2815 = ((ToNum(GetC(s_2810, "len", ref _ic2834[1429])) * gl_2717) / ToNum(dl_2814));
tip_2816 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2844[202], Fn((V _arrowThis2853, int _argc2846, V j_2852, V _a2849, V _a2850, V _a2851, V[] _rest2847) => {
IC[] _ic2854 = _ic;
return Add(GetK(GetC(s_2810, "r", ref _ic2854[1430]), j_2852), ((V)((ToNum(GetK(dv_2813, j_2852)) * ln_2815))));
}, 1, "", true));
{ Tup _t2855 = CallT(PJ_2718, V.Undef, GetC(s_2810, "r", ref _ic2834[1431]), GetC(s_2810, "o", ref _ic2834[1432])).Listed();
A_2817 = _t2855.Get(0);
zr_2818 = _t2855.Get(1);
}
{ Tup _t2856 = CallT(PJ_2718, V.Undef, tip_2816, GetC(s_2810, "o", ref _ic2834[1433])).Listed();
Tt_2819 = _t2856.Get(0);
zt_2820 = _t2856.Get(1);
}
k_2821 = (ToNum(GetC(s_2810, "len", ref _ic2834[1434])) / 10D);
vx_2822 = (ToNum(GetI(Tt_2819, 0)) - ToNum(GetI(A_2817, 0)));
vy_2823 = (ToNum(GetI(Tt_2819, 1)) - ToNum(GetI(A_2817, 1)));
L_2824 = Hypot(vx_2822, vy_2823);
if ((L_2824 < 1.2)) {
double ox_2857 = 0;
double oy_2858 = 0;
V ol_2859 = default;
ox_2857 = (ToNum(GetI(A_2817, 0)) - ToNum(GetI(cS_2724, 0)));
oy_2858 = (ToNum(GetI(A_2817, 1)) - ToNum(GetI(cS_2724, 1)));
ol_2859 = (((V)(Hypot(ox_2857, oy_2858))) is var _t2860 && Truthy(_t2860) ? _t2860 : ((V)(1D)));
vx_2822 = ((ox_2857 / ToNum(ol_2859)) * 1.2);
vy_2823 = ((oy_2858 / ToNum(ol_2859)) * 1.2);
L_2824 = 1.2;
}
nx_2825 = ((-vy_2823) / L_2824);
ny_2826 = (vx_2822 / L_2824);
w_2827 = GetC(s_2810, "w", ref _ic2834[1435]);
wob_2828 = ((FdLibm.Sin(((ToNum(now_1069) / 520D) + (ToNum(GetC(s_2810, "i", ref _ic2834[1436])) * 1.7))) * 0.2) * k_2821);
T_2829 = Arr(Add(Add(Add(GetI(A_2817, 0), ((V)(vx_2822))), ((V)(((ToNum(ed_2712) * 0.3) * k_2821)))), ((V)((nx_2825 * wob_2828)))), ((V)(((ToNum(Add(GetI(A_2817, 1), ((V)(vy_2823)))) - ((ToNum(ld_2713) * 0.25) * k_2821)) + (ny_2826 * wob_2828)))));
B1_2830 = Arr(Add(GetI(A_2817, 0), ((V)((nx_2825 * ToNum(w_2827))))), Add(GetI(A_2817, 1), ((V)((ny_2826 * ToNum(w_2827))))));
B2_2831 = Arr(((V)((ToNum(GetI(A_2817, 0)) - (nx_2825 * ToNum(w_2827))))), ((V)((ToNum(GetI(A_2817, 1)) - (ny_2826 * ToNum(w_2827))))));
d_2832 = ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2714, V.Undef, B1_2830)).S(" L").V(Call(p2s_2714, V.Undef, T_2829)).S(" L").V(Call(p2s_2714, V.Undef, B2_2831)).End()));
dt_2833 = ((V)((Truthy(f_2725) ? JsStrBuf.Begin().S("M").V(Call(p2s_2714, V.Undef, Arr(Add(GetI(B1_2830, 0), ((V)(((ToNum(GetI(T_2829, 0)) - ToNum(GetI(B1_2830, 0))) * ToNum(f_2725))))), Add(GetI(B1_2830, 1), ((V)(((ToNum(GetI(T_2829, 1)) - ToNum(GetI(B1_2830, 1))) * ToNum(f_2725)))))))).S(" L").V(Call(p2s_2714, V.Undef, T_2829)).S(" L").V(Call(p2s_2714, V.Undef, Arr(Add(GetI(B2_2831, 0), ((V)(((ToNum(GetI(T_2829, 0)) - ToNum(GetI(B2_2831, 0))) * ToNum(f_2725))))), Add(GetI(B2_2831, 1), ((V)(((ToNum(GetI(T_2829, 1)) - ToNum(GetI(B2_2831, 1))) * ToNum(f_2725)))))))).S("Z").End() : "")));
PushC(GetK(LS_2723, ((V)((GtN(zr_2818, (-1.5)) ? (GtN(GetC(s_2810, "o", ref _ic2834[1437]), 0.5) ? "headF" : "bodyF") : "back")))), ref _mc2844[203], Arr(((V)((ToNum(Add(zr_2818, zt_2820)) / 2D))), d_2832, dt_2833));
return default;
}, 1, "", true));
put_2726 = Fn((V _arrowThis2869, int _argc2861, V pool_2867, V list_2868, V _a2865, V _a2866, V[] _rest2862) => {
MC[] _mc2879 = _mc;
InvokeC(list_2868, "sort", ref _mc2879[205], Fn((V _arrowThis2878, int _argc2870, V a_2876, V b_2877, V _a2874, V _a2875, V[] _rest2871) => {
return ((V)((ToNum(GetI(a_2876, 0)) - ToNum(GetI(b_2877, 0)))));
}, 2, "", true));
InvokeC(pool_2867, "forEach", ref _mc2879[206], Fn((V _arrowThis2888, int _argc2880, V el_2886, V i_2887, V _a2884, V _a2885, V[] _rest2881) => {
IC[] _ic2892 = _ic;
V v_2889 = default;
V d_2890 = default;
V dt_2891 = default;
v_2889 = GetK(list_2868, i_2887);
d_2890 = (Truthy(v_2889) ? GetI(v_2889, 1) : ((V)("")));
dt_2891 = (Truthy(v_2889) ? GetI(v_2889, 2) : ((V)("")));
if (!SEq(GetC(el_2886, "_d", ref _ic2892[1439]), d_2890)) {
SetC(el_2886, "_d", d_2890, ref _ic2892[1440]);
Call(set_1129, V.Undef, GetC(el_2886, "firstChild", ref _ic2892[1441]), ((V)("d")), d_2890);
}
if (!SEq(GetC(el_2886, "_t", ref _ic2892[1442]), dt_2891)) {
SetC(el_2886, "_t", dt_2891, ref _ic2892[1443]);
Call(set_1129, V.Undef, GetC(el_2886, "lastChild", ref _ic2892[1444]), ((V)("d")), dt_2891);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2726, V.Undef, GetC(GetC(E_1072, "coat", ref _ic1155[1445]), "back", ref _ic1155[1446]), GetC(LS_2723, "back", ref _ic1155[1447]));
Call(put_2726, V.Undef, GetC(GetC(E_1072, "coat", ref _ic1155[1448]), "bodyF", ref _ic1155[1449]), GetC(LS_2723, "bodyF", ref _ic1155[1450]));
Call(put_2726, V.Undef, GetC(GetC(E_1072, "coat", ref _ic1155[1451]), "headF", ref _ic1155[1452]), GetC(LS_2723, "headF", ref _ic1155[1453]));
Call(set_1129, V.Undef, GetC(GetC(E_1072, "coat", ref _ic1155[1454]), "mB", ref _ic1155[1455]), ((V)("d")), ((V)(mB_2720.Str)));
Call(set_1129, V.Undef, GetC(GetC(E_1072, "coat", ref _ic1155[1456]), "mBF", ref _ic1155[1457]), ((V)("d")), ((V)(mBF_2721.Str)));
Call(set_1129, V.Undef, GetC(GetC(E_1072, "coat", ref _ic1155[1458]), "mHF", ref _ic1155[1459]), ((V)("d")), ((V)(mHF_2722.Str)));
} else {
if (Truthy(GetC(E_1072, "hog", ref _ic1155[1460]))) {
V K_2893 = default;
V ed_2894 = default;
V ld_2895 = default;
double grow_2896 = 0;
V BX0_2897 = default;
V BY0_2898 = default;
V BW0_2899 = default;
V BH0_2900 = default;
double BZ_2901 = 0;
V hw_2902 = default;
double dyw_2903 = 0;
V rot_2904 = default;
V fac_2905 = default;
V p2s_2906 = default;
V W2_2907 = default;
V surf_2908 = default;
V S_2909 = default;
V na_2910 = default;
JsStrBuf dB_2911 = null;
JsStrBuf dF_2912 = null;
V LS_2913 = default;
V put_2914 = default;
K_2893 = GetC(R_1071, "hog", ref _ic1155[1461]);
ed_2894 = (GetC(I_1067, "ed", ref _ic1155[1462]) is var _t2915 && Truthy(_t2915) ? _t2915 : ((V)(0D)));
ld_2895 = (GetC(I_1067, "ld", ref _ic1155[1463]) is var _t2916 && Truthy(_t2916) ? _t2916 : ((V)(0D)));
grow_2896 = ((1D + (H419(ToNum(GetC(P_1068, "wide", ref _ic1155[1464])), 0D, 1D) * 0.2)) + (Max(0D, sq_1101) * 0.15));
{ V _t2917 = GetC(D_1070, "body", ref _ic1155[1465]);
{ V _t2918 = ListOf(_t2917);
{ V _t2919 = GetIdx(_t2918, 0D);
BX0_2897 = _t2919; }
{ V _t2920 = GetIdx(_t2918, 1D);
BY0_2898 = _t2920; }
{ V _t2921 = GetIdx(_t2918, 2D);
BW0_2899 = _t2921; }
{ V _t2922 = GetIdx(_t2918, 3D);
BH0_2900 = _t2922; }
} }
BZ_2901 = (ToNum(BW0_2899) * 0.75);
hw_2902 = Fn((V _arrowThis2930, int _argc2923, V p_2929, V _a2926, V _a2927, V _a2928, V[] _rest2924) => {
return ((V)((H417(((60D - ToNum(GetI(p_2929, 1))) / 18D)) * H417((ToNum(Add(GetI(p_2929, 2), ((V)(26D)))) / 14D)))));
}, 1, "", true);
dyw_2903 = (yh_1085 - yb_1084);
rot_2904 = FnTup((V _arrowThis2939, int _argc2931, V p_2937, V w_2938, V _a2935, V _a2936, V[] _rest2932) => {
double a_2940 = 0;
double c_2941 = 0;
double s_2942 = 0;
double x_2943 = 0;
V y_2944 = default;
double z_2945 = 0;
if (!(Truthy(w_2938))) {
return new Tup(((V)(((50D + ((ToNum(GetI(p_2937, 0)) - 50D) * cyb_1090)) + (ToNum(GetI(p_2937, 2)) * syb_1091)))), GetI(p_2937, 1), ((V)((((-(ToNum(GetI(p_2937, 0)) - 50D)) * syb_1091) + (ToNum(GetI(p_2937, 2)) * cyb_1090)))));
}
a_2940 = (yb_1084 + (dyw_2903 * ToNum(w_2938)));
c_2941 = FdLibm.Cos(a_2940);
s_2942 = FdLibm.Sin(a_2940);
x_2943 = ((50D + ((ToNum(GetI(p_2937, 0)) - 50D) * c_2941)) + (ToNum(GetI(p_2937, 2)) * s_2942));
y_2944 = GetI(p_2937, 1);
z_2945 = (((-(ToNum(GetI(p_2937, 0)) - 50D)) * s_2942) + (ToNum(GetI(p_2937, 2)) * c_2941));
if (NumTruthy(ph_1089)) {
double pa_2946 = 0;
double cc_2947 = 0;
double ss_2948 = 0;
double dy_2949 = 0;
pa_2946 = (ph_1089 * ToNum(w_2938));
cc_2947 = FdLibm.Cos(pa_2946);
ss_2948 = FdLibm.Sin(pa_2946);
dy_2949 = (ToNum(y_2944) - ToNum(HY_1076));
y_2944 = ((V)((ToNum(Add(HY_1076, ((V)((dy_2949 * cc_2947))))) - (z_2945 * ss_2948))));
z_2945 = ((dy_2949 * ss_2948) + (z_2945 * cc_2947));
}
return new Tup(((V)(x_2943)), y_2944, ((V)(z_2945)));
return default;
}, 2, "", true);
fac_2905 = Fn((V _arrowThis2958, int _argc2950, V n_2956, V w_2957, V _a2954, V _a2955, V[] _rest2951) => {
double a_2959 = 0;
if (!(Truthy(w_2957))) {
return ((V)((((-ToNum(GetI(n_2956, 0))) * syb_1091) + (ToNum(GetI(n_2956, 2)) * cyb_1090))));
}
a_2959 = (yb_1084 + (dyw_2903 * ToNum(w_2957)));
return ((V)((((-ToNum(GetI(n_2956, 0))) * FdLibm.Sin(a_2959)) + (ToNum(GetI(n_2956, 2)) * FdLibm.Cos(a_2959)))));
return default;
}, 2, "", true);
p2s_2906 = Fn((V _arrowThis2967, int _argc2960, V q_2966, V _a2963, V _a2964, V _a2965, V[] _rest2961) => {
return ((V)(JsStrBuf.Begin().N(H423(ToNum(GetI(q_2966, 0)))).S(" ").N(H423(ToNum(GetI(q_2966, 1)))).End()));
}, 1, "", true);
if (!(Truthy(GetC(K_2893, "GW", ref _ic1155[1466])))) {
SetC(K_2893, "GW", InvokeC(GetC(K_2893, "G", ref _ic1155[1467]), "map", ref _mc1388[208], Fn((V _arrowThis2975, int _argc2968, V row_2974, V _a2971, V _a2972, V _a2973, V[] _rest2969) => {
MC[] _mc2976 = _mc;
return InvokeC(row_2974, "map", ref _mc2976[207], hw_2902);
}, 1, "", true)), ref _ic1155[1468]);
InvokeC(GetC(K_2893, "sp", ref _ic1155[1476]), "forEach", ref _mc1388[209], Fn((V _arrowThis2984, int _argc2977, V s_2983, V _a2980, V _a2981, V _a2982, V[] _rest2978) => {
IC[] _ic2985 = _ic;
SetC(s_2983, "hw", Call(hw_2902, V.Undef, Arr(((V)((ToNum(Add(GetI(GetC(s_2983, "b1", ref _ic2985[1469]), 0), GetI(GetC(s_2983, "b2", ref _ic2985[1470]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2983, "b1", ref _ic2985[1471]), 1), GetI(GetC(s_2983, "b2", ref _ic2985[1472]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2983, "b1", ref _ic2985[1473]), 2), GetI(GetC(s_2983, "b2", ref _ic2985[1474]), 2))) / 2D))))), ref _ic2985[1475]);
return default;
}, 1, "", true));
}
W2_2907 = FnTup((V _arrowThis2994, int _argc2986, V X_2992, V Y_2993, V _a2990, V _a2991, V[] _rest2987) => {
double w_2995 = 0;
V a_2996 = default;
Tup b_2997 = default;
w_2995 = H417(((ToNum(NY_1083) - ToNum(Y_2993)) / 12D));
if ((w_2995 <= 0D)) {
return CallT(glob_1107, V.Undef, X_2992, Y_2993);
}
a_2996 = Call(headT_1113, V.Undef, X_2992, Y_2993);
if ((w_2995 >= 1D)) {
return Tup.Of(a_2996);
}
b_2997 = CallT(glob_1107, V.Undef, X_2992, Y_2993);
return new Tup(Add(b_2997.Get(0), ((V)(((ToNum(GetI(a_2996, 0)) - ToNum(b_2997.Get(0))) * w_2995)))), Add(b_2997.Get(1), ((V)(((ToNum(GetI(a_2996, 1)) - ToNum(b_2997.Get(1))) * w_2995)))));
return default;
}, 2, "", true);
surf_2908 = Fn((V _arrowThis3006, int _argc2998, V X_3004, V Y_3005, V _a3002, V _a3003, V[] _rest2999) => {
double a_3007 = 0;
double b_3008 = 0;
a_3007 = ((1D - Pow(((ToNum(X_3004) - ToNum(HX_1075)) / ToNum(SR_1078)), 2D)) - Pow(((ToNum(Y_3005) - ToNum(HY_1076)) / ToNum(SRY_1080)), 2D));
b_3008 = ((1D - Pow(((ToNum(X_3004) - ToNum(BX0_2897)) / ToNum(BW0_2899)), 2D)) - Pow(((ToNum(Y_3005) - ToNum(BY0_2898)) / ToNum(BH0_2900)), 2D));
return ((V)(Max(((a_3007 > 0D) ? (ToNum(SR_1078) * System.Math.Sqrt(a_3007)) : (-1000000000D)), ((b_3008 > 0D) ? (BZ_2901 * System.Math.Sqrt(b_3008)) : (-1000000000D)))));
return default;
}, 2, "", true);
S_2909 = InvokeC(GetC(K_2893, "G", ref _ic1155[1478]), "map", ref _mc1388[211], Fn((V _arrowThis3017, int _argc3009, V row_3015, V j_3016, V _a3013, V _a3014, V[] _rest3010) => {
MC[] _mc3029 = _mc;
return InvokeC(row_3015, "map", ref _mc3029[210], Fn((V _arrowThis3026, int _argc3018, V p_3024, V i_3025, V _a3022, V _a3023, V[] _rest3019) => {
IC[] _ic3028 = _ic;
V q_3027 = default;
q_3027 = Call(rot_2904, V.Undef, p_3024, GetK(GetK(GetC(K_2893, "GW", ref _ic3028[1477]), j_3016), i_3025));
return Lit(ref _sh[24], _ln[24], q_3027, Call(W2_2907, V.Undef, GetI(q_3027, 0), GetI(q_3027, 1)));
return default;
}, 2, "", true));
}, 2, "", true));
na_2910 = GetLen(GetC(K_2893, "A", ref _ic1155[1479]));
dB_2911 = JsStrBuf.Local("");
dF_2912 = JsStrBuf.Local("");
{
double j_3030 = 0;
j_3030 = 0D;
while (true) {
if (!((j_3030 < (ToNum(GetLen(GetC(K_2893, "B", ref _ic1155[1480]))) - 1D)))) break;
{
double i_3032 = 0;
i_3032 = 0D;
while (true) {
if (!(Lt(((V)(i_3032)), na_2910))) break;
double i2_3034 = 0;
V c_3035 = default;
V w_3036 = default;
double ar_3037 = 0;
V d_3038 = default;
i2_3034 = ((i_3032 + 1D) % ToNum(na_2910));
c_3035 = Arr(GetIdx(GetIdx(S_2909, j_3030), i_3032), GetIdx(GetIdx(S_2909, j_3030), i2_3034), GetIdx(GetIdx(S_2909, (j_3030 + 1D)), i2_3034), GetIdx(GetIdx(S_2909, (j_3030 + 1D)), i_3032));
w_3036 = InvokeC(c_3035, "map", ref _mc1388[212], Fn((V _arrowThis3046, int _argc3039, V o_3045, V _a3042, V _a3043, V _a3044, V[] _rest3040) => {
IC[] _ic3047 = _ic;
return GetC(o_3045, "w", ref _ic3047[1481]);
}, 1, "", true));
ar_3037 = 0D;
{
double k_3048 = 0;
k_3048 = 0D;
while (true) {
if (!((k_3048 < 4D))) break;
V a_3050 = default;
V b_3051 = default;
a_3050 = GetIdx(w_3036, k_3048);
b_3051 = GetIdx(w_3036, ((k_3048 + 1D) % 4D));
ar_3037 = (ar_3037 + ((ToNum(GetI(a_3050, 0)) * ToNum(GetI(b_3051, 1))) - (ToNum(GetI(b_3051, 0)) * ToNum(GetI(a_3050, 1)))));
k_3048++;
}
}
if ((ar_3037 < 0D)) {
InvokeC(w_3036, "reverse", ref _mc1388[213]);
}
d_3038 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_3036, "map", ref _mc1388[214], p2s_2906), "join", ref _mc1388[215], ((V)(" L")))).S("Z").End()));
dB_2911.V(d_3038);
if (GtN(Call(fac_2905, V.Undef, GetIdx(GetIdx(GetC(K_2893, "QN", ref _ic1155[1482]), j_3030), i_3032), ((V)((ToNum(Add(GetIdx(GetIdx(GetC(K_2893, "GW", ref _ic1155[1483]), j_3030), i_3032), GetIdx(GetIdx(GetC(K_2893, "GW", ref _ic1155[1484]), (j_3030 + 1D)), ((i_3032 + 1D) % ToNum(na_2910))))) / 2D)))), 0.02)) {
double mx_3052 = 0;
double my_3053 = 0;
double mz_3054 = 0;
mx_3052 = (ToNum(Add(GetI(GetC(GetI(c_3035, 0), "q", ref _ic1155[1485]), 0), GetI(GetC(GetI(c_3035, 2), "q", ref _ic1155[1486]), 0))) / 2D);
my_3053 = (ToNum(Add(GetI(GetC(GetI(c_3035, 0), "q", ref _ic1155[1487]), 1), GetI(GetC(GetI(c_3035, 2), "q", ref _ic1155[1488]), 1))) / 2D);
mz_3054 = (ToNum(Add(Add(Add(GetI(GetC(GetI(c_3035, 0), "q", ref _ic1155[1489]), 2), GetI(GetC(GetI(c_3035, 1), "q", ref _ic1155[1490]), 2)), GetI(GetC(GetI(c_3035, 2), "q", ref _ic1155[1491]), 2)), GetI(GetC(GetI(c_3035, 3), "q", ref _ic1155[1492]), 2))) / 4D);
if ((mz_3054 > (ToNum(Call(surf_2908, V.Undef, ((V)(mx_3052)), ((V)(my_3053)))) - 1.5))) {
dF_2912.V(d_3038);
}
}
i_3032++;
}
}
j_3030++;
}
}
LS_2913 = Arr(Arr(), Arr(), Arr());
InvokeC(GetC(K_2893, "sp", ref _ic1155[1511]), "forEach", ref _mc1388[218], Fn((V _arrowThis3062, int _argc3055, V s_3061, V _a3058, V _a3059, V _a3060, V[] _rest3056) => {
MC[] _mc3091 = _mc;
IC[] _ic3081 = _ic;
V bc_3063 = default;
V t3_3064 = default;
Tup q1_3065 = default;
Tup q2_3066 = default;
Tup qt_3067 = default;
V f_3068 = default;
double k_3069 = 0;
double wob_3070 = 0;
V A1_3071 = default;
V A2_3072 = default;
Tup At_3073 = default;
double tx_3074 = 0;
double ty_3075 = 0;
V tl_3076 = default;
V Tp_3077 = default;
double vis_3078 = 0;
Tup qc_3079 = default;
V front_3080 = default;
bc_3063 = Arr(((V)((ToNum(Add(GetI(GetC(s_3061, "b1", ref _ic3081[1493]), 0), GetI(GetC(s_3061, "b2", ref _ic3081[1494]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_3061, "b1", ref _ic3081[1495]), 1), GetI(GetC(s_3061, "b2", ref _ic3081[1496]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_3061, "b1", ref _ic3081[1497]), 2), GetI(GetC(s_3061, "b2", ref _ic3081[1498]), 2))) / 2D))));
t3_3064 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc3091[216], Fn((V _arrowThis3089, int _argc3082, V k_3088, V _a3085, V _a3086, V _a3087, V[] _rest3083) => {
IC[] _ic3090 = _ic;
return Add(GetK(bc_3063, k_3088), ((V)(((ToNum(GetK(GetC(s_3061, "t", ref _ic3090[1499]), k_3088)) - ToNum(GetK(bc_3063, k_3088))) * grow_2896))));
}, 1, "", true));
q1_3065 = CallT(rot_2904, V.Undef, GetC(s_3061, "b1", ref _ic3081[1500]), GetC(s_3061, "hw", ref _ic3081[1501]));
q2_3066 = CallT(rot_2904, V.Undef, GetC(s_3061, "b2", ref _ic3081[1502]), GetC(s_3061, "hw", ref _ic3081[1503]));
qt_3067 = CallT(rot_2904, V.Undef, t3_3064, GetC(s_3061, "hw", ref _ic3081[1504]));
f_3068 = Call(fac_2905, V.Undef, GetC(s_3061, "n", ref _ic3081[1505]), GetC(s_3061, "hw", ref _ic3081[1506]));
k_3069 = (ToNum(GetC(s_3061, "len", ref _ic3081[1507])) / 10D);
wob_3070 = ((FdLibm.Sin(((ToNum(now_1069) / 520D) + (ToNum(GetC(s_3061, "i", ref _ic3081[1508])) * 1.7))) * 0.25) * k_3069);
A1_3071 = Call(W2_2907, V.Undef, q1_3065.Get(0), q1_3065.Get(1));
A2_3072 = Call(W2_2907, V.Undef, q2_3066.Get(0), q2_3066.Get(1));
At_3073 = CallT(W2_2907, V.Undef, qt_3067.Get(0), qt_3067.Get(1));
{
double mx_3092 = 0;
double my_3093 = 0;
double ax_3094 = 0;
double ay_3095 = 0;
V al_3096 = default;
double px_3097 = 0;
double py_3098 = 0;
double hx_3099 = 0;
double hy_3100 = 0;
double dp_3101 = 0;
double need_3102 = 0;
mx_3092 = (ToNum(Add(GetI(A1_3071, 0), GetI(A2_3072, 0))) / 2D);
my_3093 = (ToNum(Add(GetI(A1_3071, 1), GetI(A2_3072, 1))) / 2D);
ax_3094 = (ToNum(At_3073.Get(0)) - mx_3092);
ay_3095 = (ToNum(At_3073.Get(1)) - my_3093);
al_3096 = (((V)(Hypot(ax_3094, ay_3095))) is var _t3103 && Truthy(_t3103) ? _t3103 : ((V)(1D)));
px_3097 = ((-ay_3095) / ToNum(al_3096));
py_3098 = (ax_3094 / ToNum(al_3096));
hx_3099 = ((ToNum(GetI(A2_3072, 0)) - ToNum(GetI(A1_3071, 0))) / 2D);
hy_3100 = ((ToNum(GetI(A2_3072, 1)) - ToNum(GetI(A1_3071, 1))) / 2D);
dp_3101 = ((hx_3099 * px_3097) + (hy_3100 * py_3098));
need_3102 = ((ToNum(GetC(s_3061, "w", ref _ic3081[1509])) * 0.8) - System.Math.Abs(dp_3101));
if ((need_3102 > 0D)) {
double sg_3104 = 0;
double nx_3105 = 0;
double ny_3106 = 0;
sg_3104 = ((dp_3101 < 0D) ? (-1D) : 1D);
nx_3105 = (hx_3099 + ((px_3097 * need_3102) * sg_3104));
ny_3106 = (hy_3100 + ((py_3098 * need_3102) * sg_3104));
A1_3071 = Arr(((V)((mx_3092 - nx_3105))), ((V)((my_3093 - ny_3106))));
A2_3072 = Arr(((V)((mx_3092 + nx_3105))), ((V)((my_3093 + ny_3106))));
}
}
tx_3074 = (ToNum(GetI(A2_3072, 0)) - ToNum(GetI(A1_3071, 0)));
ty_3075 = (ToNum(GetI(A2_3072, 1)) - ToNum(GetI(A1_3071, 1)));
tl_3076 = (((V)(Hypot(tx_3074, ty_3075))) is var _t3107 && Truthy(_t3107) ? _t3107 : ((V)(1D)));
Tp_3077 = Arr(Add(Add(At_3073.Get(0), ((V)(((ToNum(ed_2894) * 0.35) * k_3069)))), ((V)(((tx_3074 / ToNum(tl_3076)) * wob_3070)))), ((V)(((ToNum(At_3073.Get(1)) - ((ToNum(ld_2895) * 0.3) * k_3069)) + ((ty_3075 / ToNum(tl_3076)) * wob_3070)))));
vis_3078 = (System.Math.Abs((((ToNum(GetI(Tp_3077, 0)) - ToNum(GetI(A1_3071, 0))) * ty_3075) - ((ToNum(GetI(Tp_3077, 1)) - ToNum(GetI(A1_3071, 1))) * tx_3074))) / (ToNum(tl_3076) * Max(1D, (ToNum(GetC(s_3061, "len", ref _ic3081[1510])) * grow_2896))));
qc_3079 = new Tup(((V)((ToNum(Add(q1_3065.Get(0), q2_3066.Get(0))) / 2D))), ((V)((ToNum(Add(q1_3065.Get(1), q2_3066.Get(1))) / 2D))), ((V)((ToNum(Add(q1_3065.Get(2), q2_3066.Get(2))) / 2D))));
front_3080 = ((GtN(f_3068, 0.1) && GtN(qc_3079.Get(2), (ToNum(Call(surf_2908, V.Undef, qc_3079.Get(0), qc_3079.Get(1))) - 1.5))) ? V.True : V.False);
PushC(GetIdx(LS_2913, (Truthy(front_3080) ? 2D : (LtN(f_3068, (-0.01)) ? 0D : 1D))), ref _mc3091[217], Arr(((V)((ToNum(Add(qc_3079.Get(2), qt_3067.Get(2))) / 2D))), ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2906, V.Undef, A1_3071)).S(" L").V(Call(p2s_2906, V.Undef, Tp_3077)).S(" L").V(Call(p2s_2906, V.Undef, A2_3072)).End())), ((V)(H423(H417((vis_3078 * 3D)))))));
return default;
}, 1, "", true));
put_2914 = Fn((V _arrowThis3116, int _argc3108, V pool_3114, V list_3115, V _a3112, V _a3113, V[] _rest3109) => {
MC[] _mc3126 = _mc;
InvokeC(list_3115, "sort", ref _mc3126[219], Fn((V _arrowThis3125, int _argc3117, V a_3123, V b_3124, V _a3121, V _a3122, V[] _rest3118) => {
return ((V)((ToNum(GetI(a_3123, 0)) - ToNum(GetI(b_3124, 0)))));
}, 2, "", true));
InvokeC(pool_3114, "forEach", ref _mc3126[220], Fn((V _arrowThis3135, int _argc3127, V el_3133, V i_3134, V _a3131, V _a3132, V[] _rest3128) => {
IC[] _ic3139 = _ic;
V v_3136 = default;
V d_3137 = default;
V o_3138 = default;
v_3136 = GetK(list_3115, i_3134);
d_3137 = (Truthy(v_3136) ? GetI(v_3136, 1) : ((V)("")));
o_3138 = (Truthy(v_3136) ? GetI(v_3136, 2) : ((V)(1D)));
if (!SEq(GetC(el_3133, "_d", ref _ic3139[1512]), d_3137)) {
SetC(el_3133, "_d", d_3137, ref _ic3139[1513]);
Call(set_1129, V.Undef, el_3133, ((V)("d")), d_3137);
}
if (!SEq(GetC(el_3133, "_o", ref _ic3139[1514]), o_3138)) {
SetC(el_3133, "_o", o_3138, ref _ic3139[1515]);
Call(set_1129, V.Undef, el_3133, ((V)("stroke-opacity")), o_3138);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2914, V.Undef, GetC(GetC(E_1072, "hog", ref _ic1155[1516]), "pre", ref _ic1155[1517]), GetI(LS_2913, 0));
Call(put_2914, V.Undef, GetC(GetC(E_1072, "hog", ref _ic1155[1518]), "post", ref _ic1155[1519]), GetI(LS_2913, 1));
Call(put_2914, V.Undef, GetC(GetC(E_1072, "hog", ref _ic1155[1520]), "fs", ref _ic1155[1521]), GetI(LS_2913, 2));
Call(set_1129, V.Undef, GetC(GetC(E_1072, "hog", ref _ic1155[1522]), "domeB", ref _ic1155[1523]), ((V)("d")), ((V)(dB_2911.Str)));
Call(set_1129, V.Undef, GetC(GetC(E_1072, "hog", ref _ic1155[1524]), "domeF", ref _ic1155[1525]), ((V)("d")), ((V)(dF_2912.Str)));
} else {
if (Truthy((GetC(E_1072, "mane", ref _ic1155[1526]) is var _t3140 && !Truthy(_t3140) ? _t3140 : GetC(R_1071, "spk", ref _ic1155[1527])))) {
V K_3141 = default;
V cx0_3142 = default;
V cy0_3143 = default;
double grow_3144 = 0;
V tris_3145 = default;
double cY_3146 = 0;
double sY_3147 = 0;
V rot_3148 = default;
V pth_3149 = default;
K_3141 = GetC(R_1071, "spk", ref _ic1155[1528]);
{ V _t3150 = GetC(K_3141, "C", ref _ic1155[1529]);
{ V _t3151 = ListOf(_t3150);
{ V _t3152 = GetIdx(_t3151, 0D);
cx0_3142 = _t3152; }
{ V _t3153 = GetIdx(_t3151, 1D);
cy0_3143 = _t3153; }
} }
grow_3144 = (1D + (H419(ToNum(GetC(P_1068, "wide", ref _ic1155[1530])), 0D, 1D) * 0.12));
tris_3145 = Arr();
cY_3146 = FdLibm.Cos(yh_1085);
sY_3147 = FdLibm.Sin(yh_1085);
rot_3148 = FnTup((V _arrowThis3161, int _argc3154, V v_3160, V _a3157, V _a3158, V _a3159, V[] _rest3155) => {
double x1_3162 = 0;
double z0_3163 = 0;
x1_3162 = ((ToNum(GetI(v_3160, 0)) * cY_3146) + (ToNum(GetI(v_3160, 2)) * sY_3147));
z0_3163 = (((-ToNum(GetI(v_3160, 0))) * sY_3147) + (ToNum(GetI(v_3160, 2)) * cY_3146));
return new Tup(((V)(x1_3162)), ((V)(((ToNum(GetI(v_3160, 1)) * cp_1094) - (z0_3163 * sp_1095)))), ((V)(((ToNum(GetI(v_3160, 1)) * sp_1095) + (z0_3163 * cp_1094)))));
return default;
}, 1, "", true);
{
foreach (V _k3164 in new JsIter(GetC(K_3141, "list", ref _ic1155[1531]))) {
V q_3165 = default;
q_3165 = _k3164;
double sT_3166 = 0;
double ct2_3167 = 0;
double st2_3168 = 0;
Tup d_3169 = default;
Tup tg_3170 = default;
V pr_3171 = default;
sT_3166 = FdLibm.Sin(ToNum(GetC(q_3165, "th", ref _ic1155[1532])));
ct2_3167 = FdLibm.Cos(ToNum(GetC(q_3165, "t", ref _ic1155[1533])));
st2_3168 = FdLibm.Sin(ToNum(GetC(q_3165, "t", ref _ic1155[1534])));
d_3169 = CallT(rot_3148, V.Undef, Arr(((V)((sT_3166 * ct2_3167))), ((V)((sT_3166 * st2_3168))), ((V)((-FdLibm.Cos(ToNum(GetC(q_3165, "th", ref _ic1155[1535]))))))));
tg_3170 = CallT(rot_3148, V.Undef, (Truthy(GetC(q_3165, "th", ref _ic1155[1536])) ? Arr(((V)((-st2_3168))), ((V)(ct2_3167)), ((V)(0D))) : Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))));
pr_3171 = FnTup((V _arrowThis3180, int _argc3172, V rr_3178, V ww_3179, V _a3176, V _a3177, V[] _rest3173) => {
return CallT(headT_1113, V.Undef, Add(Add(cx0_3142, ((V)((ToNum(d_3169.Get(0)) * ToNum(rr_3178))))), ((V)((ToNum(tg_3170.Get(0)) * ToNum(ww_3179))))), Add(Add(cy0_3143, ((V)((ToNum(d_3169.Get(1)) * ToNum(rr_3178))))), ((V)((ToNum(tg_3170.Get(1)) * ToNum(ww_3179))))));
}, 2, "", true);
PushC(tris_3145, ref _mc1388[221], Arr(d_3169.Get(2), Call(pr_3171, V.Undef, ((V)((ToNum(GetC(K_3141, "rb", ref _ic1155[1537])) * 0.9))), GetC(K_3141, "w", ref _ic1155[1538])), Call(pr_3171, V.Undef, ((V)((ToNum(GetC(K_3141, "rt", ref _ic1155[1539])) * grow_3144))), ((V)(0D))), Call(pr_3171, V.Undef, ((V)((ToNum(GetC(K_3141, "rb", ref _ic1155[1540])) * 0.9))), ((V)((-ToNum(GetC(K_3141, "w", ref _ic1155[1541]))))))));
}
}
InvokeC(tris_3145, "sort", ref _mc1388[222], Fn((V _arrowThis3189, int _argc3181, V a_3187, V b_3188, V _a3185, V _a3186, V[] _rest3182) => {
return ((V)((ToNum(GetI(a_3187, 0)) - ToNum(GetI(b_3188, 0)))));
}, 2, "", true));
pth_3149 = Fn((V _arrowThis3197, int _argc3190, V L_3196, V _a3193, V _a3194, V _a3195, V[] _rest3191) => {
MC[] _mc3214 = _mc;
return InvokeC(InvokeC(L_3196, "map", ref _mc3214[223], Fn((V _arrowThis3213, int _argc3198, V _a3200, V _a3201, V _a3202, V _a3203, V[] _rest3199) => {
V z_3206 = default;
V a_3208 = default;
V b_3210 = default;
V c_3212 = default;
{ V _t3204 = ListOf(_a3200);
{ V _t3205 = GetIdx(_t3204, 0D);
z_3206 = _t3205; }
{ V _t3207 = GetIdx(_t3204, 1D);
a_3208 = _t3207; }
{ V _t3209 = GetIdx(_t3204, 2D);
b_3210 = _t3209; }
{ V _t3211 = GetIdx(_t3204, 3D);
c_3212 = _t3211; }
}
return ((V)(JsStrBuf.Begin().S("M").N(H423(ToNum(GetI(a_3208, 0)))).S(" ").N(H423(ToNum(GetI(a_3208, 1)))).S(" L").N(H423(ToNum(GetI(b_3210, 0)))).S(" ").N(H423(ToNum(GetI(b_3210, 1)))).S(" L").N(H423(ToNum(GetI(c_3212, 0)))).S(" ").N(H423(ToNum(GetI(c_3212, 1)))).S("Z").End()));
}, 1, "", true)), "join", ref _mc3214[224], ((V)(" ")));
}, 1, "", true);
Call(set_1129, V.Undef, GetC(E_1072, "mane", ref _ic1155[1542]), ((V)("d")), Call(pth_3149, V.Undef, InvokeC(tris_3145, "filter", ref _mc1388[225], Fn((V _arrowThis3222, int _argc3215, V t_3221, V _a3218, V _a3219, V _a3220, V[] _rest3216) => {
return (LtN(GetI(t_3221, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
if (Truthy(GetC(E_1072, "maneF", ref _ic1155[1543]))) {
Call(set_1129, V.Undef, GetC(E_1072, "maneF", ref _ic1155[1544]), ((V)("d")), Call(pth_3149, V.Undef, InvokeC(tris_3145, "filter", ref _mc1388[226], Fn((V _arrowThis3230, int _argc3223, V t_3229, V _a3226, V _a3227, V _a3228, V[] _rest3224) => {
return (GeN(GetI(t_3229, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
}
} else {
if (Truthy(GetC(E_1072, "mane", ref _ic1155[1545]))) {
double k_3231 = 0;
double rp_3232 = 0;
double tt_3233 = 0;
V HC_3234 = default;
V T_3235 = default;
k_3231 = ((1D + (H419(ToNum(GetC(P_1068, "wide", ref _ic1155[1546])), 0D, 1D) * 0.1)) + (Max(0D, sq_1101) * 0.05));
rp_3232 = (0.025 + (H419(ToNum(GetC(P_1068, "wide", ref _ic1155[1547])), 0D, 1D) * 0.05));
tt_3233 = (ToNum(now_1069) / 260D);
HC_3234 = (GetC(GetC(D_1070, "mane", ref _ic1155[1548]), "c", ref _ic1155[1549]) is var _t3236 && Truthy(_t3236) ? _t3236 : Arr(HX_1075, HY_1076));
T_3235 = (SEqS(GetC(GetC(D_1070, "mane", ref _ic1155[1550]), "mode", ref _ic1155[1551]), "body") ? glob_1107 : headT_1113);
Call(set_1129, V.Undef, GetC(E_1072, "mane", ref _ic1155[1552]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "mane", ref _ic1155[1553]), FnTup((V _arrowThis3245, int _argc3237, V x_3243, V y_3244, V _a3241, V _a3242, V[] _rest3238) => {
IC[] _ic3250 = _ic;
double dx_3246 = 0;
double dy_3247 = 0;
double th_3248 = 0;
double m_3249 = 0;
dx_3246 = (ToNum(x_3243) - ToNum(GetI(HC_3234, 0)));
dy_3247 = (ToNum(y_3244) - ToNum(GetI(HC_3234, 1)));
th_3248 = FdLibm.Atan2(dy_3247, dx_3246);
m_3249 = (k_3231 * (1D + ((rp_3232 * H419(ToNum(GetC(P_1068, "wide", ref _ic3250[1554])), 0D, 1D)) * FdLibm.Sin((th_3248 * 7D)))));
return CallT(T_3235, V.Undef, Add(GetI(HC_3234, 0), ((V)((dx_3246 * m_3249)))), Add(GetI(HC_3234, 1), ((V)((dy_3247 * m_3249)))));
return default;
}, 2, "", true)));
}
}
}
}
InvokeC((GetC(E_1072, "hx", ref _ic1155[1556]) is var _t3261 && Truthy(_t3261) ? _t3261 : Arr()), "forEach", ref _mc1388[227], Fn((V _arrowThis3259, int _argc3251, V el_3257, V i_3258, V _a3255, V _a3256, V[] _rest3252) => {
IC[] _ic3260 = _ic;
return Call(set_1129, V.Undef, el_3257, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1071, "hx", ref _ic3260[1555]), i_3258), wrapF_1119));
}, 2, "", true));
if (Truthy(GetLen(GetC(E_1072, "crown", ref _ic1155[1557])))) {
double ang_3262 = 0;
V bx_3263 = default;
V by_3264 = default;
double c_3265 = 0;
double sn_3266 = 0;
ang_3262 = (((((ToNum(GetC(P_1068, "earR", ref _ic1155[1558])) - ToNum(GetC(P_1068, "earL", ref _ic1155[1559]))) * 0.25) - (ToNum((GetC(I_1067, "ed", ref _ic1155[1560]) is var _t3267 && Truthy(_t3267) ? _t3267 : ((V)(0D)))) * 2.5)) + (ToNum(GetC(P_1068, "htilt", ref _ic1155[1561])) * 0.3)) * D2R_11);
{ V _t3268 = GetC(D_1070, "crownBase", ref _ic1155[1562]);
{ V _t3269 = ListOf(_t3268);
{ V _t3270 = GetIdx(_t3269, 0D);
bx_3263 = _t3270; }
{ V _t3271 = GetIdx(_t3269, 1D);
by_3264 = _t3271; }
} }
c_3265 = FdLibm.Cos(ang_3262);
sn_3266 = FdLibm.Sin(ang_3262);
InvokeC(GetC(E_1072, "crown", ref _ic1155[1567]), "forEach", ref _mc1388[228], Fn((V _arrowThis3280, int _argc3272, V el_3278, V i_3279, V _a3276, V _a3277, V[] _rest3273) => {
IC[] _ic3281 = _ic;
return Call(set_1129, V.Undef, el_3278, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1071, "crown", ref _ic3281[1563]), i_3279), FnTup((V _arrowThis3290, int _argc3282, V x_3288, V y_3289, V _a3286, V _a3287, V[] _rest3283) => {
IC[] _ic3293 = _ic;
double vx_3291 = 0;
double vy_3292 = 0;
vx_3291 = (ToNum(x_3288) - ToNum(bx_3263));
vy_3292 = (ToNum(y_3289) - ToNum(by_3264));
return CallT(sph_1115, V.Undef, ((V)((ToNum(Add(bx_3263, ((V)((vx_3291 * c_3265))))) - (vy_3292 * sn_3266)))), Add(Add(Add(Add(by_3264, ((V)((vx_3291 * sn_3266)))), ((V)((vy_3292 * c_3265)))), ((V)((Min(0D, sq_1101) * 2D)))), (GetC(D_1070, "crownDy", ref _ic3293[1564]) is var _t3294 && Truthy(_t3294) ? _t3294 : ((V)(0D)))), (!GetC(D_1070, "crownZ", ref _ic3293[1566]).IsNullish ? GetC(D_1070, "crownZ", ref _ic3293[1565]) : ((V)((-3D)))));
return default;
}, 2, "", true)));
}, 2, "", true));
}
if (Truthy(GetLen(GetC(E_1072, "pup", ref _ic1155[1568])))) {
V pcx_3295 = default;
V pcy_3296 = default;
V pr_3297 = default;
V BX_3298 = default;
V BY_3299 = default;
V BW_3300 = default;
V BH_3301 = default;
double t_3302 = 0;
double pdt_3303 = 0;
double pj_3304 = 0;
double fb_3305 = 0;
double td_3306 = 0;
double tl_3307 = 0;
double ca_3308 = 0;
double sa_3309 = 0;
double sq_3310 = 0;
double bl_3311 = 0;
{ V _t3312 = (GetC(D_1070, "pupC", ref _ic1155[1569]) is var _t3313 && Truthy(_t3313) ? _t3313 : Arr(((V)(50D)), ((V)(71D)), ((V)(11D))));
{ V _t3314 = ListOf(_t3312);
{ V _t3315 = GetIdx(_t3314, 0D);
pcx_3295 = _t3315; }
{ V _t3316 = GetIdx(_t3314, 1D);
pcy_3296 = _t3316; }
{ V _t3317 = GetIdx(_t3314, 2D);
pr_3297 = _t3317; }
} }
{ V _t3318 = GetC(D_1070, "body", ref _ic1155[1570]);
{ V _t3319 = ListOf(_t3318);
{ V _t3320 = GetIdx(_t3319, 0D);
BX_3298 = _t3320; }
{ V _t3321 = GetIdx(_t3319, 1D);
BY_3299 = _t3321; }
{ V _t3322 = GetIdx(_t3319, 2D);
BW_3300 = _t3322; }
{ V _t3323 = GetIdx(_t3319, 3D);
BH_3301 = _t3323; }
} }
t_3302 = (ToNum(now_1069) / 1000D);
pdt_3303 = (Truthy(GetC(I_1067, "pjT", ref _ic1155[1572])) ? Min(0.05, ((ToNum(now_1069) - ToNum(GetC(I_1067, "pjT", ref _ic1155[1571]))) / 1000D)) : 0.016);
SetC(I_1067, "pjT", now_1069, ref _ic1155[1573]);
SetC(I_1067, "pj", Add((GetC(I_1067, "pj", ref _ic1155[1574]) is var _t3324 && Truthy(_t3324) ? _t3324 : ((V)(0D))), ((V)((((Truthy(InvokeC(NewRegExp(RX4, "dance", ""), "test", ref _mc1388[229], GetC(GetC(I_1067, "cur", ref _ic1155[1575]), "name", ref _ic1155[1576]))) ? 1D : 0D) - ToNum((GetC(I_1067, "pj", ref _ic1155[1577]) is var _t3325 && Truthy(_t3325) ? _t3325 : ((V)(0D))))) * Min(1D, (pdt_3303 * 5D)))))), ref _ic1155[1578]);
pj_3304 = H417(ToNum(GetC(I_1067, "pj", ref _ic1155[1579])));
fb_3305 = (ToNum(Add(pcy_3296, pr_3297)) - 1D);
td_3306 = ((((FdLibm.Sin((t_3302 * 1.3)) * 6D) * (1D - pj_3304)) + ((FdLibm.Sin(((t_3302 * System.Math.PI) * 2D)) * 9D) * pj_3304)) + (H419(ToNum((GetC(I_1067, "ed", ref _ic1155[1580]) is var _t3326 && Truthy(_t3326) ? _t3326 : ((V)(0D)))), (-4D), 4D) * 2D));
tl_3307 = (td_3306 * D2R_11);
ca_3308 = FdLibm.Cos(tl_3307);
sa_3309 = FdLibm.Sin(tl_3307);
sq_3310 = ((((FdLibm.Sin((t_3302 * 2.6)) * 0.03) * (1D - pj_3304)) - ((H419(ToNum((GetC(P_1068, "sq", ref _ic1155[1581]) is var _t3327 && Truthy(_t3327) ? _t3327 : ((V)(0D)))), (-0.3), 0.3) * 0.7) * pj_3304)) + (H419(ToNum((GetC(I_1067, "ld", ref _ic1155[1582]) is var _t3328 && Truthy(_t3328) ? _t3328 : ((V)(0D)))), (-6D), 6D) * 0.008));
bl_3311 = (((ToNum(now_1069) % 3400D) < 150D) ? 0.12 : 1D);
InvokeC(GetC(E_1072, "pup", ref _ic1155[1613]), "forEach", ref _mc1388[230], Fn((V _arrowThis3337, int _argc3329, V el_3335, V i_3336, V _a3333, V _a3334, V[] _rest3330) => {
IC[] _ic3343 = _ic;
V h_3338 = default;
double ea_3339 = 0;
double ec_3340 = 0;
double es_3341 = 0;
double cs_3342 = 0;
h_3338 = GetK(GetC(D_1070, "pup", ref _ic3343[1583]), i_3336);
ea_3339 = (Truthy(GetC(h_3338, "ear", ref _ic3343[1586])) ? ((((-ToNum(GetI(GetC(h_3338, "ear", ref _ic3343[1584]), 2))) * (((5D + ((FdLibm.Sin(((t_3302 * 2.6) - 0.9)) * 5D) * (1D - pj_3304))) + ((System.Math.Abs(FdLibm.Sin((((t_3302 * System.Math.PI) * 2D) - 0.6))) * 16D) * pj_3304)) + (H419(ToNum((GetC(I_1067, "ld", ref _ic3343[1585]) is var _t3344 && Truthy(_t3344) ? _t3344 : ((V)(0D)))), (-6D), 6D) * 1.2))) * D2R_11) - ((td_3306 * 0.5) * D2R_11)) : 0D);
ec_3340 = FdLibm.Cos(ea_3339);
es_3341 = FdLibm.Sin(ea_3339);
cs_3342 = (Truthy(GetC(h_3338, "cheek", ref _ic3343[1587])) ? (1D + (pj_3304 * 0.18)) : 1D);
if (Truthy((((GetC(h_3338, "shine", ref _ic3343[1588]) is var _t3345 && Truthy(_t3345) ? _t3345 : GetC(h_3338, "mouthLine", ref _ic3343[1589])) is var _t3346 && Truthy(_t3346) ? _t3346 : GetC(h_3338, "joy", ref _ic3343[1590])) is var _t3347 && Truthy(_t3347) ? _t3347 : GetC(h_3338, "cheek", ref _ic3343[1591])))) {
Call(set_1129, V.Undef, el_3335, ((V)("opacity")), ((V)(H423((Truthy(GetC(h_3338, "joy", ref _ic3343[1595])) ? pj_3304 : (Truthy(GetC(h_3338, "cheek", ref _ic3343[1594])) ? Min(1D, ToNum(Add((GetC(h_3338, "op", ref _ic3343[1592]) is var _t3348 && Truthy(_t3348) ? _t3348 : ((V)(1D))), ((V)((pj_3304 * 0.4)))))) : (ToNum((GetC(h_3338, "op", ref _ic3343[1593]) is var _t3349 && Truthy(_t3349) ? _t3349 : ((V)(1D)))) * (1D - pj_3304))))))));
}
Call(set_1129, V.Undef, el_3335, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_1071, "pup", ref _ic3343[1596]), i_3336), FnTup((V _arrowThis3358, int _argc3350, V x_3356, V y_3357, V _a3354, V _a3355, V[] _rest3351) => {
IC[] _ic3368 = _ic;
double u0_3359 = 0;
double v0_3360 = 0;
double zp_3361 = 0;
double p_3362 = 0;
double q_3363 = 0;
double dx_3364 = 0;
double v_3365 = 0;
double wc_3366 = 0;
double zb_3367 = 0;
if (Truthy(GetC(h_3338, "eye", ref _ic3368[1597]))) {
double dy_3369 = 0;
dy_3369 = (ToNum(y_3357) - ToNum(GetI(GetC(h_3338, "eye", ref _ic3368[1598]), 1)));
y_3357 = ((V)(((ToNum(GetI(GetC(h_3338, "eye", ref _ic3368[1599]), 1)) - (pj_3304 * 0.5)) + (dy_3369 * ((dy_3369 > 0D) ? (bl_3311 * (1D - (1.75 * pj_3304))) : bl_3311)))));
}
if (Truthy(GetC(h_3338, "joy", ref _ic3368[1600]))) {
y_3357 = Add(GetI(GetC(h_3338, "joy", ref _ic3368[1601]), 1), ((V)(((ToNum(y_3357) - ToNum(GetI(GetC(h_3338, "joy", ref _ic3368[1602]), 1))) * Max(0.05, pj_3304)))));
}
if (Truthy(GetC(h_3338, "cheek", ref _ic3368[1603]))) {
x_3356 = Add(GetI(GetC(h_3338, "cheek", ref _ic3368[1604]), 0), ((V)(((ToNum(x_3356) - ToNum(GetI(GetC(h_3338, "cheek", ref _ic3368[1605]), 0))) * cs_3342))));
y_3357 = Add(GetI(GetC(h_3338, "cheek", ref _ic3368[1606]), 1), ((V)(((ToNum(y_3357) - ToNum(GetI(GetC(h_3338, "cheek", ref _ic3368[1607]), 1))) * cs_3342))));
}
if (Truthy(GetC(h_3338, "ear", ref _ic3368[1608]))) {
double p_3370 = 0;
double q_3371 = 0;
p_3370 = (ToNum(x_3356) - ToNum(GetI(GetC(h_3338, "ear", ref _ic3368[1609]), 0)));
q_3371 = (ToNum(y_3357) - ToNum(GetI(GetC(h_3338, "ear", ref _ic3368[1610]), 1)));
x_3356 = ((V)((ToNum(Add(GetI(GetC(h_3338, "ear", ref _ic3368[1611]), 0), ((V)((p_3370 * ec_3340))))) - (q_3371 * es_3341))));
y_3357 = Add(Add(GetI(GetC(h_3338, "ear", ref _ic3368[1612]), 1), ((V)((p_3370 * es_3341)))), ((V)((q_3371 * ec_3340))));
}
u0_3359 = (ToNum(x_3356) - ToNum(pcx_3295));
v0_3360 = (ToNum(y_3357) - ToNum(pcy_3296));
zp_3361 = ((System.Math.Sqrt(Max(0D, (1D - (((u0_3359 * u0_3359) + (v0_3360 * v0_3360)) / (ToNum(pr_3297) * ToNum(pr_3297)))))) * ToNum(pr_3297)) * 0.5);
x_3356 = Add(pcx_3295, ((V)((u0_3359 * (1D - (sq_3310 * 0.5))))));
y_3357 = ((V)((fb_3305 + ((ToNum(y_3357) - fb_3305) * (1D + sq_3310)))));
p_3362 = (ToNum(x_3356) - ToNum(pcx_3295));
q_3363 = (ToNum(y_3357) - fb_3305);
x_3356 = ((V)((ToNum(Add(pcx_3295, ((V)((p_3362 * ca_3308))))) - (q_3363 * sa_3309))));
y_3357 = ((V)(((fb_3305 + (p_3362 * sa_3309)) + (q_3363 * ca_3308))));
dx_3364 = (ToNum(x_3356) - ToNum(BX_3298));
v_3365 = H419(((ToNum(y_3357) - ToNum(BY_3299)) / ToNum(BH_3301)), (-1D), 1D);
wc_3366 = (ToNum(BW_3300) * System.Math.Sqrt((1D - ((v_3365 * v_3365) * 0.36))));
zb_3367 = System.Math.Sqrt(Max(0D, ((wc_3366 * wc_3366) - (dx_3364 * dx_3364))));
return CallT(glob_1107, V.Undef, Add(Add(BX_3298, ((V)((dx_3364 * cyb_1090)))), ((V)(((zb_3367 + zp_3361) * syb_1091)))), y_3357);
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
Call(set_1129, V.Undef, GetC(GetC(I_1067, "pg", ref _ic1155[1614]), "pup", ref _ic1155[1615]), ((V)("opacity")), ((V)(H423(H417(((cyb_1090 + 0.15) / 0.35))))));
}
if (Truthy(GetC(E_1072, "cr", ref _ic1155[1616]))) {
V C_3372 = default;
V Q_3373 = default;
double N_3374 = 0;
V W_3375 = default;
V ty_3376 = default;
V keys2_3377 = default;
V RB_3378 = default;
V rS_3379 = default;
V pt_3380 = default;
V dep_3381 = default;
V P2_3382 = default;
V hx_3383 = default;
V cD_3384 = default;
V cB_3385 = default;
V cL_3386 = default;
V mix_3387 = default;
V vis_3388 = default;
double k0_3389 = 0;
V run_3390 = default;
V line_3391 = default;
Call(set_1129, V.Undef, GetI(GetC(GetC(E_1072, "cr", ref _ic1155[1617]), "mk", ref _ic1155[1618]), 0), ((V)("d")), InvokeC(GetC(E_1072, "body", ref _ic1155[1619]), "getAttribute", ref _mc1388[231], ((V)("d"))));
Call(set_1129, V.Undef, GetI(GetC(GetC(E_1072, "cr", ref _ic1155[1620]), "mk", ref _ic1155[1621]), 1), ((V)("d")), skD_1132);
C_3372 = GetC(GetC(D_1070, "collar", ref _ic1155[1622]), "ring", ref _ic1155[1623]);
Q_3373 = GetC(E_1072, "cr", ref _ic1155[1624]);
N_3374 = 48D;
W_3375 = GetC(C_3372, "w", ref _ic1155[1625]);
ty_3376 = Fn((V _arrowThis3399, int _argc3392, V t_3398, V _a3395, V _a3396, V _a3397, V[] _rest3393) => {
IC[] _ic3401 = _ic;
double c_3400 = 0;
c_3400 = FdLibm.Cos(ToNum(t_3398));
return Add(GetC(C_3372, "ys", ref _ic3401[1626]), ((V)(((ToNum(((c_3400 >= 0D) ? GetC(C_3372, "af", ref _ic3401[1627]) : GetC(C_3372, "ab", ref _ic3401[1628]))) * c_3400) * c_3400))));
return default;
}, 1, "", true);
keys2_3377 = keys_1135;
SetC(keys2_3377, "collar", ((V)(1.5)), ref _ic1155[1629]);
RB_3378 = GetC(D_1070, "body", ref _ic1155[1630]);
rS_3379 = Fn((V _arrowThis3409, int _argc3402, V y_3408, V _a3405, V _a3406, V _a3407, V[] _rest3403) => {
IC[] _ic3412 = _ic;
double a_3410 = 0;
double b_3411 = 0;
a_3410 = ((ToNum(y_3408) - ToNum(HY_1076)) / ToNum(SRY_1080));
b_3411 = ((ToNum(y_3408) - ToNum(GetI(RB_3378, 1))) / ToNum(GetI(RB_3378, 3)));
return Add(((V)(Max((((a_3410 * a_3410) < 1D) ? (ToNum(SR_1078) * System.Math.Sqrt((1D - (a_3410 * a_3410)))) : 0D), (((b_3411 * b_3411) < 1D) ? (ToNum(GetI(RB_3378, 2)) * System.Math.Sqrt((1D - (b_3411 * b_3411)))) : 0D)))), (GetC(C_3372, "pad", ref _ic3412[1631]) is var _t3413 && Truthy(_t3413) ? _t3413 : ((V)(0.25))));
return default;
}, 1, "", true);
pt_3380 = FnTup((V _arrowThis3422, int _argc3414, V t_3420, V dy_3421, V _a3418, V _a3419, V[] _rest3415) => {
V y_3423 = default;
V r_3424 = default;
y_3423 = Add(Call(ty_3376, V.Undef, t_3420), dy_3421);
r_3424 = Call(rS_3379, V.Undef, y_3423);
return CallT(byw_1127, V.Undef, ((V)((50D + (ToNum(r_3424) * FdLibm.Sin(ToNum(t_3420)))))), y_3423, ((V)((ToNum(r_3424) * FdLibm.Cos(ToNum(t_3420))))));
return default;
}, 2, "", true);
dep_3381 = Fn((V _arrowThis3432, int _argc3425, V t_3431, V _a3428, V _a3429, V _a3430, V[] _rest3426) => {
IC[] _ic3433 = _ic;
return ((V)(((((-ToNum(GetC(C_3372, "rx", ref _ic3433[1632]))) * FdLibm.Sin(ToNum(t_3431))) * syb_1091) + ((ToNum(GetC(C_3372, "rz", ref _ic3433[1633])) * FdLibm.Cos(ToNum(t_3431))) * cyb_1090))));
}, 1, "", true);
P2_3382 = Fn((V _arrowThis3441, int _argc3434, V q_3440, V _a3437, V _a3438, V _a3439, V[] _rest3435) => {
return ((V)(JsStrBuf.Begin().N(H423(ToNum(GetI(q_3440, 0)))).S(" ").N(H423(ToNum(GetI(q_3440, 1)))).End()));
}, 1, "", true);
hx_3383 = FnTup((V _arrowThis3449, int _argc3442, V c_3448, V _a3445, V _a3446, V _a3447, V[] _rest3443) => {
MC[] _mc3450 = _mc;
return new Tup(((V)(ParseInt(InvokeC(c_3448, "slice", ref _mc3450[232], ((V)(1D)), ((V)(3D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3448, "slice", ref _mc3450[233], ((V)(3D)), ((V)(5D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3448, "slice", ref _mc3450[234], ((V)(5D)), ((V)(7D))), ((V)(16D))))));
}, 1, "", true);
cD_3384 = Call(hx_3383, V.Undef, GetC(C_3372, "dark", ref _ic1155[1634]));
cB_3385 = Call(hx_3383, V.Undef, GetC(GetC(D_1070, "collar", ref _ic1155[1635]), "fill", ref _ic1155[1636]));
cL_3386 = Call(hx_3383, V.Undef, GetC(C_3372, "light", ref _ic1155[1637]));
mix_3387 = Fn((V _arrowThis3460, int _argc3451, V a_3457, V b_3458, V f_3459, V _a3456, V[] _rest3452) => {
MC[] _mc3470 = _mc;
return InvokeC(a_3457, "map", ref _mc3470[235], Fn((V _arrowThis3469, int _argc3461, V v_3467, V i_3468, V _a3465, V _a3466, V[] _rest3462) => {
return ((V)(Round(ToNum(Add(v_3467, ((V)(((ToNum(GetK(b_3458, i_3468)) - ToNum(v_3467)) * ToNum(f_3459)))))))));
}, 2, "", true));
}, 3, "", true);
vis_3388 = Arr();
{
double i_3471 = 0;
i_3471 = 0D;
while (true) {
if (!((i_3471 < N_3374))) break;
double t0_3473 = 0;
double t1_3474 = 0;
double tm_3475 = 0;
V seg_3476 = default;
double nx_3477 = 0;
double nz_3478 = 0;
double lam_3479 = 0;
V col_3480 = default;
V cs_3481 = default;
t0_3473 = ((i_3471 / N_3374) * TAU_12);
t1_3474 = (((i_3471 + 1D) / N_3374) * TAU_12);
tm_3475 = ((t0_3473 + t1_3474) / 2D);
seg_3476 = GetIdx(GetC(Q_3373, "segs", ref _ic1155[1638]), i_3471);
if (LeN(Call(dep_3381, V.Undef, ((V)(tm_3475))), 0D)) {
InvokeC(seg_3476, "setAttribute", ref _mc1388[236], ((V)("d")), ((V)("")));
goto _cont3472;
}
PushC(vis_3388, ref _mc1388[237], ((V)(i_3471)));
nx_3477 = ((FdLibm.Sin(tm_3475) * cyb_1090) + (FdLibm.Cos(tm_3475) * syb_1091));
nz_3478 = (((-FdLibm.Sin(tm_3475)) * syb_1091) + (FdLibm.Cos(tm_3475) * cyb_1090));
lam_3479 = H419(((((-0.42) * nx_3477) + (0.9 * nz_3478)) / 0.993), 0D, 1D);
col_3480 = ((lam_3479 < 0.6) ? Call(mix_3387, V.Undef, cD_3384, cB_3385, ((V)((lam_3479 / 0.6)))) : Call(mix_3387, V.Undef, cB_3385, cL_3386, ((V)((((lam_3479 - 0.6) / 0.4) * 0.45)))));
cs_3481 = ((V)(JsStrBuf.Begin().S("rgb(").V(InvokeC(col_3480, "join", ref _mc1388[238], ((V)(",")))).S(")").End()));
Call(set_1129, V.Undef, seg_3476, ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3380, V.Undef, ((V)(t0_3473)), ((V)(0D))), Call(pt_3380, V.Undef, ((V)(t1_3474)), ((V)(0D))), Call(pt_3380, V.Undef, ((V)(t1_3474)), W_3375), Call(pt_3380, V.Undef, ((V)(t0_3473)), W_3375)), "map", ref _mc1388[239], P2_3382), "join", ref _mc1388[240], ((V)("L")))).S("Z").End())));
Call(set_1129, V.Undef, seg_3476, ((V)("fill")), cs_3481);
Call(set_1129, V.Undef, seg_3476, ((V)("stroke")), cs_3481);
_cont3472: ;
i_3471++;
}
}
k0_3389 = 0D;
{
double j_3482 = 0;
j_3482 = 0D;
while (true) {
if (!(Lt(((V)(j_3482)), GetLen(vis_3388)))) break;
if (!SEqN(GetIdx(vis_3388, ((ToNum(Add(((V)(j_3482)), GetLen(vis_3388))) - 1D) % ToNum(GetLen(vis_3388)))), ((ToNum(Add(GetIdx(vis_3388, j_3482), ((V)(N_3374)))) - 1D) % N_3374))) {
k0_3389 = j_3482;
break;
}
j_3482++;
}
}
run_3390 = InvokeC(InvokeC(vis_3388, "slice", ref _mc1388[242], ((V)(k0_3389))), "concat", ref _mc1388[243], InvokeC(vis_3388, "slice", ref _mc1388[241], ((V)(0D)), ((V)(k0_3389))));
line_3391 = Fn((V _arrowThis3491, int _argc3484, V dy_3490, V _a3487, V _a3488, V _a3489, V[] _rest3485) => {
MC[] _mc3500 = _mc;
return ((V)((Truthy(GetLen(run_3390)) ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(run_3390, "map", ref _mc3500[244], Fn((V _arrowThis3499, int _argc3492, V i_3498, V _a3495, V _a3496, V _a3497, V[] _rest3493) => {
return Call(P2_3382, V.Undef, Call(pt_3380, V.Undef, ((V)(((ToNum(i_3498) / N_3374) * TAU_12))), dy_3490));
}, 1, "", true)), "concat", ref _mc3500[245], Arr(Call(P2_3382, V.Undef, Call(pt_3380, V.Undef, ((V)(((ToNum(Add(GetIdx(run_3390, (ToNum(GetLen(run_3390)) - 1D)), ((V)(1D)))) / N_3374) * TAU_12))), dy_3490)))), "join", ref _mc3500[246], ((V)("L")))).End() : "")));
}, 1, "", true);
Call(set_1129, V.Undef, GetC(Q_3373, "sh", ref _ic1155[1639]), ((V)("d")), Call(line_3391, V.Undef, Add(W_3375, ((V)(0.7)))));
Call(set_1129, V.Undef, GetC(Q_3373, "hl", ref _ic1155[1640]), ((V)("d")), Call(line_3391, V.Undef, ((V)(0.45))));
Call(set_1129, V.Undef, GetC(Q_3373, "lo", ref _ic1155[1641]), ((V)("d")), Call(line_3391, V.Undef, ((V)((ToNum(W_3375) - 0.35)))));
Call(set_1129, V.Undef, GetC(Q_3373, "st", ref _ic1155[1642]), ((V)("d")), Call(line_3391, V.Undef, ((V)((ToNum(W_3375) * 0.5)))));
{
V db_3501 = default;
double o_3502 = 0;
double d1_3503 = 0;
double d2_3504 = 0;
V Bq_3505 = default;
db_3501 = Call(dep_3381, V.Undef, ((V)(System.Math.PI)));
o_3502 = H417(((ToNum(db_3501) - 5D) / 5D));
d1_3503 = (2.4 / ToNum(GetC(C_3372, "rz", ref _ic1155[1643])));
d2_3504 = (1.25 / ToNum(GetC(C_3372, "rz", ref _ic1155[1644])));
Bq_3505 = Fn((V _arrowThis3515, int _argc3506, V a_3512, V y0_3513, V y1_3514, V _a3511, V[] _rest3507) => {
MC[] _mc3516 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3380, V.Undef, ((V)((System.Math.PI - ToNum(a_3512)))), y0_3513), Call(pt_3380, V.Undef, Add(((V)(System.Math.PI)), a_3512), y0_3513), Call(pt_3380, V.Undef, Add(((V)(System.Math.PI)), a_3512), y1_3514), Call(pt_3380, V.Undef, ((V)((System.Math.PI - ToNum(a_3512)))), y1_3514)), "map", ref _mc3516[247], P2_3382), "join", ref _mc3516[248], ((V)("L")))).S("Z").End()));
}, 3, "", true);
if ((o_3502 > 0.01)) {
Call(set_1129, V.Undef, GetC(Q_3373, "bk", ref _ic1155[1645]), ((V)("d")), Call(Bq_3505, V.Undef, ((V)(d1_3503)), ((V)((-0.9))), Add(W_3375, ((V)(0.9)))));
Call(set_1129, V.Undef, GetC(Q_3373, "bki", ref _ic1155[1646]), ((V)("d")), Call(Bq_3505, V.Undef, ((V)(d2_3504)), ((V)(0.25)), ((V)((ToNum(W_3375) - 0.25)))));
Call(set_1129, V.Undef, GetC(Q_3373, "bkp", ref _ic1155[1647]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(P2_3382, V.Undef, Call(pt_3380, V.Undef, ((V)((System.Math.PI - d2_3504))), ((V)((ToNum(W_3375) / 2D)))))).S("L").V(Call(P2_3382, V.Undef, Call(pt_3380, V.Undef, ((V)((System.Math.PI + (d1_3503 * 0.15)))), ((V)((ToNum(W_3375) / 2D)))))).End())));
} else {
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1388[249], Fn((V _arrowThis3524, int _argc3517, V k_3523, V _a3520, V _a3521, V _a3522, V[] _rest3518) => {
return Call(set_1129, V.Undef, GetK(Q_3373, k_3523), ((V)("d")), ((V)("")));
}, 1, "", true));
}
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1388[250], Fn((V _arrowThis3532, int _argc3525, V k_3531, V _a3528, V _a3529, V _a3530, V[] _rest3526) => {
return Call(set_1129, V.Undef, GetK(Q_3373, k_3531), ((V)("opacity")), ((V)(H423(o_3502))));
}, 1, "", true));
}
{
V T_3533 = default;
Tup A_3534 = default;
V df_3535 = default;
double o_3536 = 0;
V G2_3537 = default;
double dt_3538 = 0;
double vx_3539 = 0;
double vy_3540 = 0;
double ax_3541 = 0;
double ay_3542 = 0;
V Lh_3543 = default;
double g_3544 = 0;
V a_3545 = default;
Tup rc_3546 = default;
V tc_3547 = default;
double fx_3548 = 0;
V rot_3549 = default;
T_3533 = GetC(D_1070, "tag", ref _ic1155[1648]);
A_3534 = CallT(pt_3380, V.Undef, ((V)(0D)), Add(W_3375, ((V)(0.2))));
df_3535 = Call(dep_3381, V.Undef, ((V)(0D)));
o_3536 = H417(((cyb_1090 + 0.06) / 0.16));
G2_3537 = (GetC(I_1067, "tgp", ref _ic1155[1649]) is var _t3550 && Truthy(_t3550) ? _t3550 : SetC(I_1067, "tgp", Lit(ref _sh[25], _ln[25], ((V)(0D)), ((V)(0D)), A_3534.Get(0), A_3534.Get(1), ((V)(0D)), ((V)(0D)), now_1069), ref _ic1155[1650]));
dt_3538 = H419(((ToNum(now_1069) - ToNum(GetC(G2_3537, "t", ref _ic1155[1651]))) / 1000D), 0.001, 0.05);
vx_3539 = ((ToNum(A_3534.Get(0)) - ToNum(GetC(G2_3537, "x", ref _ic1155[1652]))) / dt_3538);
vy_3540 = ((ToNum(A_3534.Get(1)) - ToNum(GetC(G2_3537, "y", ref _ic1155[1653]))) / dt_3538);
ax_3541 = H419(((vx_3539 - ToNum(GetC(G2_3537, "vx", ref _ic1155[1654]))) / dt_3538), (-4000D), 4000D);
ay_3542 = H419(((vy_3540 - ToNum(GetC(G2_3537, "vy", ref _ic1155[1655]))) / dt_3538), (-4000D), 4000D);
Lh_3543 = Add(GetC(T_3533, "r", ref _ic1155[1656]), ((V)(1.7)));
g_3544 = 700D;
OpSetC(G2_3537, "v", 0, ((V)(((((((-(g_3544 - ay_3542)) / ToNum(Lh_3543)) * FdLibm.Sin(ToNum(GetC(G2_3537, "a", ref _ic1155[1657])))) - ((ax_3541 / ToNum(Lh_3543)) * FdLibm.Cos(ToNum(GetC(G2_3537, "a", ref _ic1155[1658]))))) - (3.2 * ToNum(GetC(G2_3537, "v", ref _ic1155[1659])))) * dt_3538))), ref _ic1155[1660]);
SetC(G2_3537, "a", ((V)(H419(ToNum(Add(GetC(G2_3537, "a", ref _ic1155[1661]), ((V)((ToNum(GetC(G2_3537, "v", ref _ic1155[1662])) * dt_3538))))), (-0.95), 0.95))), ref _ic1155[1663]);
SetC(G2_3537, "x", A_3534.Get(0), ref _ic1155[1664]);
SetC(G2_3537, "y", A_3534.Get(1), ref _ic1155[1665]);
SetC(G2_3537, "vx", ((V)(vx_3539)), ref _ic1155[1666]);
SetC(G2_3537, "vy", ((V)(vy_3540)), ref _ic1155[1667]);
SetC(G2_3537, "t", now_1069, ref _ic1155[1668]);
a_3545 = Add(GetC(G2_3537, "a", ref _ic1155[1669]), ((V)((FdLibm.Sin((ToNum(now_1069) / 900D)) * 0.035))));
rc_3546 = new Tup(Add(A_3534.Get(0), ((V)((FdLibm.Sin(ToNum(a_3545)) * 1.1)))), Add(A_3534.Get(1), ((V)((FdLibm.Cos(ToNum(a_3545)) * 1.1)))));
tc_3547 = Arr(Add(A_3534.Get(0), ((V)((FdLibm.Sin(ToNum(a_3545)) * ToNum(Lh_3543))))), Add(A_3534.Get(1), ((V)((FdLibm.Cos(ToNum(a_3545)) * ToNum(Lh_3543))))));
fx_3548 = (0.22 + (0.78 * System.Math.Abs(cyb_1090)));
rot_3549 = ((V)(JsStrBuf.Begin().S("rotate(").N(H423(((-ToNum(a_3545)) / D2R_11))).S(" ").V(InvokeC(Call(P2_3382, V.Undef, tc_3547), "replace", ref _mc1388[251], ((V)(" ")), ((V)(" ")))).S(")").End()));
Call(set_1129, V.Undef, GetC(Q_3373, "rg", ref _ic1155[1670]), ((V)("cx")), ((V)(H423(ToNum(rc_3546.Get(0))))));
Call(set_1129, V.Undef, GetC(Q_3373, "rg", ref _ic1155[1671]), ((V)("cy")), ((V)(H423(ToNum(rc_3546.Get(1))))));
Call(set_1129, V.Undef, GetC(Q_3373, "rg", ref _ic1155[1672]), ((V)("rx")), ((V)(H423((1.05 * fx_3548)))));
Call(set_1129, V.Undef, GetC(Q_3373, "rg", ref _ic1155[1673]), ((V)("ry")), ((V)(1.05)));
InvokeC(Arr(Arr(GetC(Q_3373, "tg", ref _ic1155[1676]), ((V)(1D))), Arr(GetC(Q_3373, "ti", ref _ic1155[1677]), ((V)(0.62)))), "forEach", ref _mc1388[252], Fn((V _arrowThis3562, int _argc3551, V _a3553, V _a3554, V _a3555, V _a3556, V[] _rest3552) => {
IC[] _ic3563 = _ic;
V e_3559 = default;
V k_3561 = default;
{ V _t3557 = ListOf(_a3553);
{ V _t3558 = GetIdx(_t3557, 0D);
e_3559 = _t3558; }
{ V _t3560 = GetIdx(_t3557, 1D);
k_3561 = _t3560; }
}
Call(set_1129, V.Undef, e_3559, ((V)("cx")), ((V)(H423(ToNum(GetI(tc_3547, 0))))));
Call(set_1129, V.Undef, e_3559, ((V)("cy")), ((V)(H423(ToNum(GetI(tc_3547, 1))))));
Call(set_1129, V.Undef, e_3559, ((V)("rx")), ((V)(H423(((ToNum(GetC(T_3533, "r", ref _ic3563[1674])) * ToNum(k_3561)) * fx_3548)))));
Call(set_1129, V.Undef, e_3559, ((V)("ry")), ((V)(H423((ToNum(GetC(T_3533, "r", ref _ic3563[1675])) * ToNum(k_3561))))));
Call(set_1129, V.Undef, e_3559, ((V)("transform")), rot_3549);
return default;
}, 1, "", true));
Call(set_1129, V.Undef, GetC(Q_3373, "gl", ref _ic1155[1678]), ((V)("cx")), ((V)(H423((ToNum(GetI(tc_3547, 0)) - ((ToNum(GetC(T_3533, "r", ref _ic1155[1679])) * 0.38) * fx_3548))))));
Call(set_1129, V.Undef, GetC(Q_3373, "gl", ref _ic1155[1680]), ((V)("cy")), ((V)(H423((ToNum(GetI(tc_3547, 1)) - (ToNum(GetC(T_3533, "r", ref _ic1155[1681])) * 0.42))))));
Call(set_1129, V.Undef, GetC(Q_3373, "gl", ref _ic1155[1682]), ((V)("rx")), ((V)(H423(((ToNum(GetC(T_3533, "r", ref _ic1155[1683])) * 0.3) * fx_3548)))));
Call(set_1129, V.Undef, GetC(Q_3373, "gl", ref _ic1155[1684]), ((V)("ry")), ((V)(H423((ToNum(GetC(T_3533, "r", ref _ic1155[1685])) * 0.2)))));
Call(set_1129, V.Undef, GetC(Q_3373, "gl", ref _ic1155[1686]), ((V)("transform")), rot_3549);
InvokeC(Arr(GetC(Q_3373, "rg", ref _ic1155[1687]), GetC(Q_3373, "tg", ref _ic1155[1688]), GetC(Q_3373, "ti", ref _ic1155[1689])), "forEach", ref _mc1388[253], Fn((V _arrowThis3571, int _argc3564, V e_3570, V _a3567, V _a3568, V _a3569, V[] _rest3565) => {
return Call(set_1129, V.Undef, e_3570, ((V)("opacity")), ((V)(H423(o_3536))));
}, 1, "", true));
Call(set_1129, V.Undef, GetC(Q_3373, "gl", ref _ic1155[1690]), ((V)("opacity")), ((V)(H423((o_3536 * 0.75)))));
}
}
if (Truthy(GetC(E_1072, "collar", ref _ic1155[1691]))) {
if (Truthy(GetC(GetC(D_1070, "collar", ref _ic1155[1692]), "head", ref _ic1155[1693]))) {
V T_3572 = default;
double fa_3573 = 0;
double ca_3574 = 0;
double sa_3575 = 0;
double fl_3576 = 0;
T_3572 = (GetC(D_1070, "tag", ref _ic1155[1694]) is var _t3577 && Truthy(_t3577) ? _t3577 : Lit(ref _sh[26], _ln[26], ((V)(50D)), ((V)(66D))));
fa_3573 = (((((((-ToNum((GetC(I_1067, "ed", ref _ic1155[1695]) is var _t3578 && Truthy(_t3578) ? _t3578 : ((V)(0D))))) * 4D) + (ToNum(GetC(P_1068, "lean", ref _ic1155[1696])) * 1.5)) + (ToNum(GetC(P_1068, "htilt", ref _ic1155[1697])) * 0.4)) - (ToNum((GetC(I_1067, "ld", ref _ic1155[1698]) is var _t3579 && Truthy(_t3579) ? _t3579 : ((V)(0D)))) * 1.2)) + (FdLibm.Sin((ToNum(now_1069) / 520D)) * 2D)) * D2R_11);
ca_3574 = FdLibm.Cos(fa_3573);
sa_3575 = FdLibm.Sin(fa_3573);
fl_3576 = ((1D + (FdLibm.Sin((ToNum(now_1069) / 430D)) * 0.05)) + (H419(ToNum((GetC(I_1067, "ld", ref _ic1155[1699]) is var _t3580 && Truthy(_t3580) ? _t3580 : ((V)(0D)))), (-10D), 10D) * 0.012));
Call(set_1129, V.Undef, GetC(E_1072, "collar", ref _ic1155[1700]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "collar", ref _ic1155[1701]), FnTup((V _arrowThis3589, int _argc3581, V x_3587, V y_3588, V _a3585, V _a3586, V[] _rest3582) => {
IC[] _ic3592 = _ic;
double u_3590 = 0;
double v_3591 = 0;
u_3590 = ((ToNum(x_3587) - ToNum(GetC(T_3572, "x", ref _ic3592[1702]))) * fl_3576);
v_3591 = (ToNum(y_3588) - ToNum(GetC(T_3572, "y", ref _ic3592[1703])));
return CallT(face_1117, V.Undef, ((V)((ToNum(Add(GetC(T_3572, "x", ref _ic3592[1704]), ((V)((u_3590 * ca_3574))))) - (v_3591 * sa_3575)))), Add(Add(GetC(T_3572, "y", ref _ic3592[1705]), ((V)((u_3590 * sa_3575)))), ((V)((v_3591 * ca_3574)))));
return default;
}, 2, "", true)));
Call(set_1129, V.Undef, GetC(E_1072, "collar", ref _ic1155[1706]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1121, V.Undef, GetC(T_3572, "x", ref _ic1155[1707]), GetC(T_3572, "y", ref _ic1155[1708])))))));
} else {
if (Truthy(GetC(GetC(D_1070, "collar", ref _ic1155[1709]), "body", ref _ic1155[1710]))) {
V T_3593 = default;
V cz_3594 = default;
double fa_3595 = 0;
double ca_3596 = 0;
double sa_3597 = 0;
double fl_3598 = 0;
T_3593 = GetC(D_1070, "tag", ref _ic1155[1711]);
cz_3594 = (GetC(GetC(D_1070, "collar", ref _ic1155[1712]), "z", ref _ic1155[1713]) is var _t3599 && Truthy(_t3599) ? _t3599 : ((V)(14D)));
fa_3595 = ((((FdLibm.Sin((ToNum(now_1069) / 520D)) * 3D) + (ToNum(GetC(P_1068, "lean", ref _ic1155[1714])) * 1.5)) - (ToNum((GetC(I_1067, "ld", ref _ic1155[1715]) is var _t3600 && Truthy(_t3600) ? _t3600 : ((V)(0D)))) * 1.2)) * D2R_11);
ca_3596 = FdLibm.Cos(fa_3595);
sa_3597 = FdLibm.Sin(fa_3595);
fl_3598 = (1D + (FdLibm.Sin((ToNum(now_1069) / 430D)) * 0.05));
Call(set_1129, V.Undef, GetC(E_1072, "collar", ref _ic1155[1716]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "collar", ref _ic1155[1717]), FnTup((V _arrowThis3609, int _argc3601, V x_3607, V y_3608, V _a3605, V _a3606, V[] _rest3602) => {
IC[] _ic3612 = _ic;
double u_3610 = 0;
double v_3611 = 0;
u_3610 = ((ToNum(x_3607) - ToNum(GetC(T_3593, "x", ref _ic3612[1718]))) * fl_3598);
v_3611 = (ToNum(y_3608) - ToNum(GetC(T_3593, "y", ref _ic3612[1719])));
return CallT(byw_1127, V.Undef, ((V)((ToNum(Add(GetC(T_3593, "x", ref _ic3612[1720]), ((V)((u_3610 * ca_3596))))) - (v_3611 * sa_3597)))), Add(Add(GetC(T_3593, "y", ref _ic3612[1721]), ((V)((u_3610 * sa_3597)))), ((V)((v_3611 * ca_3596)))), cz_3594);
return default;
}, 2, "", true)));
Call(set_1129, V.Undef, GetC(E_1072, "collar", ref _ic1155[1722]), ((V)("opacity")), ((V)(H423(H417((ToNum(Call(bywZ_1128, V.Undef, GetC(T_3593, "x", ref _ic1155[1723]), cz_3594)) / 4D))))));
} else {
Call(set_1129, V.Undef, GetC(E_1072, "collar", ref _ic1155[1724]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_1071, "collar", ref _ic1155[1725]), glob_1107));
}
}
}
if (Truthy((GetC(E_1072, "tag", ref _ic1155[1726]) is var _t3613 && !Truthy(_t3613) ? _t3613 : GetC(GetC(D_1070, "collar", ref _ic1155[1727]), "head", ref _ic1155[1728])))) {
V T_3614 = default;
T_3614 = GetC(D_1070, "tag", ref _ic1155[1729]);
Call(set_1129, V.Undef, GetC(E_1072, "tag", ref _ic1155[1730]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, GetC(T_3614, "x", ref _ic1155[1731]), GetC(T_3614, "y", ref _ic1155[1732]), GetC(T_3614, "r", ref _ic1155[1733]), GetC(T_3614, "r", ref _ic1155[1734]), ((V)(0D)), ((V)(8D))), face_1117));
Call(set_1129, V.Undef, GetC(E_1072, "tag", ref _ic1155[1735]), ((V)("opacity")), ((V)(H423(ToNum(Call(zc_1121, V.Undef, GetC(T_3614, "x", ref _ic1155[1736]), GetC(T_3614, "y", ref _ic1155[1737])))))));
} else {
if (Truthy((GetC(E_1072, "tag", ref _ic1155[1738]) is var _t3615 && !Truthy(_t3615) ? _t3615 : GetC(GetC(D_1070, "collar", ref _ic1155[1739]), "body", ref _ic1155[1740])))) {
V T_3616 = default;
V cz_3617 = default;
T_3616 = GetC(D_1070, "tag", ref _ic1155[1741]);
cz_3617 = Add((GetC(GetC(D_1070, "collar", ref _ic1155[1742]), "z", ref _ic1155[1743]) is var _t3618 && Truthy(_t3618) ? _t3618 : ((V)(14D))), ((V)(0.5)));
Call(set_1129, V.Undef, GetC(E_1072, "tag", ref _ic1155[1744]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, GetC(T_3616, "x", ref _ic1155[1745]), GetC(T_3616, "y", ref _ic1155[1746]), GetC(T_3616, "r", ref _ic1155[1747]), GetC(T_3616, "r", ref _ic1155[1748]), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis3627, int _argc3619, V x_3625, V y_3626, V _a3623, V _a3624, V[] _rest3620) => {
return CallT(byw_1127, V.Undef, x_3625, y_3626, cz_3617);
}, 2, "", true)));
Call(set_1129, V.Undef, GetC(E_1072, "tag", ref _ic1155[1749]), ((V)("opacity")), ((V)(H423(H417((ToNum(Call(bywZ_1128, V.Undef, GetC(T_3616, "x", ref _ic1155[1750]), cz_3617)) / 4D))))));
} else {
if (Truthy(GetC(E_1072, "tag", ref _ic1155[1751]))) {
V T_3628 = default;
double sw_3629 = 0;
double cz_3630 = 0;
V tx_3631 = default;
V ty_3632 = default;
double X_3633 = 0;
T_3628 = GetC(D_1070, "tag", ref _ic1155[1752]);
sw_3629 = ((((((-ToNum((GetC(I_1067, "ed", ref _ic1155[1753]) is var _t3634 && Truthy(_t3634) ? _t3634 : ((V)(0D))))) * 6D) + (FdLibm.Sin((ToNum(now_1069) / 360D)) * 4D)) + (ToNum(GetC(P_1068, "lean", ref _ic1155[1754])) * 2D)) - (ToNum((GetC(I_1067, "ld", ref _ic1155[1755]) is var _t3635 && Truthy(_t3635) ? _t3635 : ((V)(0D)))) * 1.5)) * D2R_11);
cz_3630 = 13D;
tx_3631 = Add(GetC(T_3628, "x", ref _ic1155[1756]), ((V)(((FdLibm.Sin(sw_3629) * ToNum(GetC(T_3628, "r", ref _ic1155[1757]))) * 1.2))));
ty_3632 = Add(GetC(T_3628, "y", ref _ic1155[1758]), ((V)(((FdLibm.Cos(sw_3629) - 1D) * ToNum(GetC(T_3628, "r", ref _ic1155[1759]))))));
X_3633 = ((50D + ((ToNum(tx_3631) - 50D) * cyb_1090)) + (cz_3630 * syb_1091));
Call(set_1129, V.Undef, GetC(E_1072, "tag", ref _ic1155[1760]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, ((V)(X_3633)), ty_3632, ((V)((ToNum(GetC(T_3628, "r", ref _ic1155[1761])) * (0.75 + (0.25 * System.Math.Abs(cyb_1090)))))), GetC(T_3628, "r", ref _ic1155[1762]), ((V)(0D)), ((V)(8D))), glob_1107));
Call(set_1129, V.Undef, GetC(E_1072, "tag", ref _ic1155[1763]), ((V)("opacity")), ((V)(H423(H417(((((-(ToNum(tx_3631) - 50D)) * syb_1091) + (cz_3630 * cyb_1090)) / 4D))))));
}
}
}
SetC(I_1067, "topW", Call(headT_1113, V.Undef, ((V)(50D)), GetC(D_1070, "top", ref _ic1155[1764])), ref _ic1155[1765]);
SetC(GetC(I_1067, "W", ref _ic1155[1767]), "head", GetC(I_1067, "topW", ref _ic1155[1766]), ref _ic1155[1768]);
gl_1152 = Max(0D, ToNum(GetC(P_1068, "lift", ref _ic1155[1769])));
Call(set_1129, V.Undef, GetC(I_1067, "shadow", ref _ic1155[1770]), ((V)("cx")), ((V)(H423(ToNum(Add(Add(((V)(50D)), GetC(P_1068, "x", ref _ic1155[1771])), ((V)((ToNum(GetC(P_1068, "lean", ref _ic1155[1772])) * 0.15)))))))));
Call(set_1129, V.Undef, GetC(I_1067, "shadow", ref _ic1155[1773]), ((V)("cy")), ((V)(H423(ToNum(Add(G_1073, ((V)(0.6))))))));
Call(set_1129, V.Undef, GetC(I_1067, "shadow", ref _ic1155[1774]), ((V)("rx")), ((V)(H423(((25D * (1D + (sq_1101 * 0.45))) * (1D - (gl_1152 / 70D)))))));
Call(set_1129, V.Undef, GetC(I_1067, "shadow", ref _ic1155[1775]), ((V)("ry")), ((V)(H423((3.6 * (1D - (gl_1152 / 90D)))))));
Call(set_1129, V.Undef, GetC(I_1067, "shadow", ref _ic1155[1776]), ((V)("opacity")), ((V)(H423((((0.2 * ToNum((Truthy((GetC(I_1067, "lt", ref _ic1155[1780]) is var _t3637 && !Truthy(_t3637) ? _t3637 : GetC(GetC(I_1067, "lt", ref _ic1155[1781]), "L", ref _ic1155[1782]))) ? (GetC(GetC(GetC(I_1067, "lt", ref _ic1155[1777]), "L", ref _ic1155[1778]), "contact", ref _ic1155[1779]) is var _t3636 && Truthy(_t3636) ? _t3636 : ((V)(1D))) : ((V)(1D))))) * (1D - (gl_1152 / 50D))) * (1D - H419(ToNum((GetC(P_1068, "dbb", ref _ic1155[1783]) is var _t3638 && Truthy(_t3638) ? _t3638 : ((V)(0D)))), 0D, 1D)))))));
if (Truthy(GetC(I_1067, "lt", ref _ic1155[1784]))) {
Call(litTick_105, V.Undef, I_1067, P_1068, G_1073, ((V)(sq_1101)), ((V)(gl_1152)));
}
if (Truthy((GetC(I_1067, "propArm", ref _ic1155[1785]) is var _t3639 && !Truthy(_t3639) ? _t3639 : (!GetK(keys_1135, GetC(I_1067, "propArm", ref _ic1155[1786])).IsNullish ? V.True : V.False)))) {
SetC(keys_1135, "prop", Add(GetK(keys_1135, GetC(I_1067, "propArm", ref _ic1155[1787])), (!GetC(I_1067, "propK", ref _ic1155[1789]).IsNullish ? GetC(I_1067, "propK", ref _ic1155[1788]) : ((V)(0.3)))), ref _ic1155[1790]);
}
if (Truthy((GetC(D_1070, "tailFade", ref _ic1155[1791]) is var _t3640 && !Truthy(_t3640) ? _t3640 : (!GetC(keys_1135, "tail", ref _ic1155[1792]).IsNullish ? V.True : V.False)))) {
V tk_3641 = default;
tk_3641 = GetC(keys_1135, "tail", ref _ic1155[1793]);
SetC(I_1067, "tailVis", ((V)(H417((ToNum(Add(tk_3641, ((V)(3D)))) / 8D)))), ref _ic1155[1794]);
SetC(I_1067, "tailKO", ((V)(Max(ToNum(tk_3641), 1.6))), ref _ic1155[1795]);
if ((GtN(GetC(I_1067, "tailVis", ref _ic1155[1796]), 0.001) && LtN(GetC(I_1067, "tailVis", ref _ic1155[1797]), 0.999))) {
SetC(keys_1135, "tail", ((V)(Min(ToNum(tk_3641), (-0.6)))), ref _ic1155[1798]);
}
}
order_1153 = InvokeC(Object_keys(keys_1135), "sort", ref _mc1388[254], Fn((V _arrowThis3650, int _argc3642, V a_3648, V b_3649, V _a3646, V _a3647, V[] _rest3643) => {
return ((V)((ToNum(GetK(keys_1135, a_3648)) - ToNum(GetK(keys_1135, b_3649)))));
}, 2, "", true));
os_1154 = InvokeC(order_1153, "join", ref _mc1388[255]);
if (!SEq(os_1154, GetC(I_1067, "order", ref _ic1155[1799]))) {
SetC(I_1067, "order", os_1154, ref _ic1155[1800]);
InvokeC(order_1153, "forEach", ref _mc1388[259], Fn((V _arrowThis3658, int _argc3651, V k_3657, V _a3654, V _a3655, V _a3656, V[] _rest3652) => {
MC[] _mc3664 = _mc;
IC[] _ic3661 = _ic;
V O_3659 = default;
V Q_3660 = default;
O_3659 = (((SEqS(k_3657, "tail") ? V.True : V.False) is var _t3662 && !Truthy(_t3662) ? _t3662 : GetC(I_1067, "lt", ref _ic3661[1801])) is var _t3663 && !Truthy(_t3663) ? _t3663 : GetC(GetC(I_1067, "lt", ref _ic3661[1802]), "tailOL", ref _ic3661[1803]));
if (Truthy(O_3659)) {
InvokeC(GetC(I_1067, "root", ref _ic3661[1804]), "appendChild", ref _mc3664[256], O_3659);
}
InvokeC(GetC(I_1067, "root", ref _ic3661[1806]), "appendChild", ref _mc3664[257], GetK(GetC(I_1067, "pg", ref _ic3661[1805]), k_3657));
Q_3660 = (GetC(I_1067, "lt", ref _ic3661[1807]) is var _t3665 && !Truthy(_t3665) ? _t3665 : GetK(GetC(GetC(I_1067, "lt", ref _ic3661[1808]), "part", ref _ic3661[1809]), k_3657));
if (Truthy(Q_3660)) {
InvokeC(GetC(I_1067, "root", ref _ic3661[1811]), "appendChild", ref _mc3664[258], GetC(Q_3660, "g", ref _ic3661[1810]));
}
return default;
}, 1, "", true));
if (Truthy(GetC(I_1067, "lt", ref _ic1155[1812]))) {
InvokeC(GetC(I_1067, "root", ref _ic1155[1815]), "appendChild", ref _mc1388[260], GetC(GetC(I_1067, "lt", ref _ic1155[1813]), "gm", ref _ic1155[1814]));
}
}
if (Truthy((GetC(D_1070, "armOcc", ref _ic1155[1816]) is var _t3666 && !Truthy(_t3666) ? _t3666 : GetC(I_1067, "armVis", ref _ic1155[1817])))) {
Call(armOccTick_73, V.Undef, I_1067, keys_1135, order_1153);
}
if (Truthy((GetC(D_1070, "tailFade", ref _ic1155[1818]) is var _t3667 && !Truthy(_t3667) ? _t3667 : (!GetC(I_1067, "tailVis", ref _ic1155[1819]).IsNullish ? V.True : V.False)))) {
Call(tailOccTick_72, V.Undef, I_1067, keys_1135, order_1153);
}
return default;
}, 3, "render", false);
tailOccTick_72 = Fn((V _self3668, int _argc3669, V I_3675, V keys_3676, V order_3677, V _a3674, V[] _rest3670) => {
MC[] _mc3700 = _mc;
IC[] _ic3684 = _ic;
V NS_3678 = default;
V XL_3679 = default;
V v_3680 = default;
V c_3681 = default;
V nx_3682 = default;
double o_3683 = 0;
if (_self3668.IsNullish) _self3668 = GlobalV;
NS_3678 = ((V)("http://www.w3.org/2000/svg"));
XL_3679 = ((V)("http://www.w3.org/1999/xlink"));
v_3680 = GetC(I_3675, "tailVis", ref _ic3684[1820]);
c_3681 = GetC(I_3675, "tailC", ref _ic3684[1821]);
if (!(Truthy(c_3681))) {
V mkU_3685 = default;
V g_3686 = default;
V O_3687 = default;
V Q_3688 = default;
mkU_3685 = Fn((V _arrowThis3696, int _argc3689, V el_3695, V _a3692, V _a3693, V _a3694, V[] _rest3690) => {
MC[] _mc3699 = _mc;
IC[] _ic3698 = _ic;
V e_3697 = default;
if (!(Truthy(GetC(el_3695, "id", ref _ic3698[1822])))) {
SetC(el_3695, "id", ((V)(JsStrBuf.Begin().S("ao").S("tail").V(GetC(I_3675, "u", ref _ic3698[1823])).S("_").N(++AOID_71).End())), ref _ic3698[1824]);
}
e_3697 = InvokeC(GV("document", ref _ic3698[1825]), "createElementNS", ref _mc3699[261], NS_3678, ((V)("use")));
InvokeC(e_3697, "setAttribute", ref _mc3699[262], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3695, "id", ref _ic3698[1826])).End())));
InvokeC(e_3697, "setAttributeNS", ref _mc3699[263], XL_3679, ((V)("xlink:href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3695, "id", ref _ic3698[1827])).End())));
return e_3697;
return default;
}, 1, "", true);
g_3686 = InvokeC(GV("document", ref _ic3684[1828]), "createElementNS", ref _mc3700[264], NS_3678, ((V)("g")));
SetC(GetC(g_3686, "style", ref _ic3684[1829]), "pointerEvents", ((V)("none")), ref _ic3684[1830]);
O_3687 = (GetC(I_3675, "lt", ref _ic3684[1831]) is var _t3701 && !Truthy(_t3701) ? _t3701 : GetC(GetC(I_3675, "lt", ref _ic3684[1832]), "tailOL", ref _ic3684[1833]));
Q_3688 = (GetC(I_3675, "lt", ref _ic3684[1834]) is var _t3702 && !Truthy(_t3702) ? _t3702 : GetC(GetC(GetC(I_3675, "lt", ref _ic3684[1835]), "part", ref _ic3684[1836]), "tail", ref _ic3684[1837]));
if (Truthy(O_3687)) {
InvokeC(g_3686, "appendChild", ref _mc3700[265], Call(mkU_3685, V.Undef, O_3687));
}
InvokeC(g_3686, "appendChild", ref _mc3700[266], Call(mkU_3685, V.Undef, GetC(GetC(I_3675, "pg", ref _ic3684[1838]), "tail", ref _ic3684[1839])));
if (Truthy(Q_3688)) {
InvokeC(g_3686, "appendChild", ref _mc3700[267], Call(mkU_3685, V.Undef, GetC(Q_3688, "g", ref _ic3684[1840])));
}
c_3681 = SetC(I_3675, "tailC", Lit(ref _sh[27], _ln[27], g_3686, ((V)((-1D)))), ref _ic3684[1841]);
}
if ((LeN(v_3680, 0.001) || GeN(v_3680, 0.999))) {
if (!SEqN(GetC(c_3681, "o", ref _ic3684[1842]), 0D)) {
SetC(c_3681, "o", ((V)(0D)), ref _ic3684[1843]);
SetC(GetC(GetC(c_3681, "g", ref _ic3684[1844]), "style", ref _ic3684[1845]), "display", ((V)("none")), ref _ic3684[1846]);
}
return default;
}
nx_3682 = V.Null;
{
foreach (V _k3703 in new JsIter(order_3677)) {
V n_3704 = default;
n_3704 = _k3703;
if ((!SEqS(n_3704, "tail") && Gt(GetK(keys_3676, n_3704), GetC(I_3675, "tailKO", ref _ic3684[1847])))) {
nx_3682 = GetK(GetC(I_3675, "pg", ref _ic3684[1848]), n_3704);
break;
}
}
}
if (Truthy(((!(Truthy(nx_3682)) ? V.True : V.False) is var _t3705 && !Truthy(_t3705) ? _t3705 : GetC(I_3675, "lt", ref _ic3684[1849])))) {
nx_3682 = GetC(GetC(I_3675, "lt", ref _ic3684[1850]), "gm", ref _ic3684[1851]);
}
if ((!SEq(GetC(GetC(c_3681, "g", ref _ic3684[1852]), "nextSibling", ref _ic3684[1853]), nx_3682) || !SEq(GetC(GetC(c_3681, "g", ref _ic3684[1854]), "parentNode", ref _ic3684[1855]), GetC(I_3675, "root", ref _ic3684[1856])))) {
InvokeC(GetC(I_3675, "root", ref _ic3684[1858]), "insertBefore", ref _mc3700[268], GetC(c_3681, "g", ref _ic3684[1857]), nx_3682);
}
o_3683 = (Round((ToNum(v_3680) * 100D)) / 100D);
if (!SEqN(GetC(c_3681, "o", ref _ic3684[1859]), o_3683)) {
SetC(c_3681, "o", ((V)(o_3683)), ref _ic3684[1860]);
SetC(GetC(GetC(c_3681, "g", ref _ic3684[1861]), "style", ref _ic3684[1862]), "display", ((V)("")), ref _ic3684[1863]);
InvokeC(GetC(c_3681, "g", ref _ic3684[1864]), "setAttribute", ref _mc3700[269], ((V)("opacity")), ((V)(o_3683)));
}
return default;
}, 3, "tailOccTick", false);
armOccTick_73 = Fn((V _self3706, int _argc3707, V I_3713, V keys_3714, V order_3715, V _a3712, V[] _rest3708) => {
MC[] _mc3759 = _mc;
V NS_3716 = default;
V XL_3717 = default;
if (_self3706.IsNullish) _self3706 = GlobalV;
NS_3716 = ((V)("http://www.w3.org/2000/svg"));
XL_3717 = ((V)("http://www.w3.org/1999/xlink"));
InvokeC(Arr(((V)("armL")), ((V)("armR"))), "forEach", ref _mc3759[277], Fn((V _arrowThis3726, int _argc3718, V k_3724, V i_3725, V _a3722, V _a3723, V[] _rest3719) => {
MC[] _mc3758 = _mc;
IC[] _ic3733 = _ic;
V v_3727 = default;
V C_3728 = default;
V c_3729 = default;
V ko_3730 = default;
V nx_3731 = default;
double o_3732 = 0;
v_3727 = GetK(GetC(I_3713, "armVis", ref _ic3733[1865]), i_3725);
C_3728 = (GetC(I_3713, "armC", ref _ic3733[1866]) is var _t3734 && Truthy(_t3734) ? _t3734 : SetC(I_3713, "armC", NewObj(0).V, ref _ic3733[1867]));
c_3729 = GetK(C_3728, k_3724);
if (!(Truthy(c_3729))) {
V mkU_3735 = default;
V Q_3736 = default;
mkU_3735 = Fn((V _arrowThis3744, int _argc3737, V el_3743, V _a3740, V _a3741, V _a3742, V[] _rest3738) => {
MC[] _mc3747 = _mc;
IC[] _ic3746 = _ic;
V e_3745 = default;
if (!(Truthy(GetC(el_3743, "id", ref _ic3746[1868])))) {
SetC(el_3743, "id", ((V)(JsStrBuf.Begin().S("ao").V(k_3724).V(GetC(I_3713, "u", ref _ic3746[1869])).S("_").N(++AOID_71).End())), ref _ic3746[1870]);
}
e_3745 = InvokeC(GV("document", ref _ic3746[1871]), "createElementNS", ref _mc3747[270], NS_3716, ((V)("use")));
InvokeC(e_3745, "setAttribute", ref _mc3747[271], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3743, "id", ref _ic3746[1872])).End())));
InvokeC(e_3745, "setAttributeNS", ref _mc3747[272], XL_3717, ((V)("xlink:href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3743, "id", ref _ic3746[1873])).End())));
SetC(GetC(e_3745, "style", ref _ic3746[1874]), "pointerEvents", ((V)("none")), ref _ic3746[1875]);
return e_3745;
return default;
}, 1, "", true);
Q_3736 = (GetC(I_3713, "lt", ref _ic3733[1876]) is var _t3748 && !Truthy(_t3748) ? _t3748 : GetK(GetC(GetC(I_3713, "lt", ref _ic3733[1877]), "part", ref _ic3733[1878]), k_3724));
c_3729 = SetK(C_3728, k_3724, Lit(ref _sh[28], _ln[28], Call(mkU_3735, V.Undef, GetK(GetC(I_3713, "pg", ref _ic3733[1879]), k_3724)), (Truthy(Q_3736) ? Call(mkU_3735, V.Undef, GetC(Q_3736, "g", ref _ic3733[1880])) : V.Null), ((V)((-1D)))));
}
if (GeN(v_3727, 0.999)) {
if (!SEqN(GetC(c_3729, "o", ref _ic3733[1881]), 0D)) {
SetC(c_3729, "o", ((V)(0D)), ref _ic3733[1882]);
SetC(GetC(GetC(c_3729, "a", ref _ic3733[1883]), "style", ref _ic3733[1884]), "display", ((V)("none")), ref _ic3733[1885]);
if (Truthy(GetC(c_3729, "q", ref _ic3733[1886]))) {
SetC(GetC(GetC(c_3729, "q", ref _ic3733[1887]), "style", ref _ic3733[1888]), "display", ((V)("none")), ref _ic3733[1889]);
}
}
return default;
}
ko_3730 = GetK(GetC(I_3713, "armKO", ref _ic3733[1890]), i_3725);
nx_3731 = V.Null;
{
foreach (V _k3749 in new JsIter(order_3715)) {
V n_3750 = default;
n_3750 = _k3749;
if ((!SEq(n_3750, k_3724) && Gt(GetK(keys_3714, n_3750), ko_3730))) {
nx_3731 = ((((SEqS(n_3750, "tail") ? V.True : V.False) is var _t3751 && !Truthy(_t3751) ? _t3751 : GetC(I_3713, "lt", ref _ic3733[1891])) is var _t3752 && !Truthy(_t3752) ? _t3752 : GetC(GetC(I_3713, "lt", ref _ic3733[1892]), "tailOL", ref _ic3733[1893])) is var _t3753 && Truthy(_t3753) ? _t3753 : GetK(GetC(I_3713, "pg", ref _ic3733[1894]), n_3750));
break;
}
}
}
if (Truthy(((!(Truthy(nx_3731)) ? V.True : V.False) is var _t3754 && !Truthy(_t3754) ? _t3754 : GetC(I_3713, "lt", ref _ic3733[1895])))) {
nx_3731 = GetC(GetC(I_3713, "lt", ref _ic3733[1896]), "gm", ref _ic3733[1897]);
}
if (Truthy(((!SEq(GetC(GetC(c_3729, "a", ref _ic3733[1898]), "nextSibling", ref _ic3733[1899]), (GetC(c_3729, "q", ref _ic3733[1900]) is var _t3755 && Truthy(_t3755) ? _t3755 : nx_3731)) ? V.True : V.False) is var _t3757 && Truthy(_t3757) ? _t3757 : (GetC(c_3729, "q", ref _ic3733[1901]) is var _t3756 && !Truthy(_t3756) ? _t3756 : (!SEq(GetC(GetC(c_3729, "q", ref _ic3733[1902]), "nextSibling", ref _ic3733[1903]), nx_3731) ? V.True : V.False))))) {
InvokeC(GetC(I_3713, "root", ref _ic3733[1905]), "insertBefore", ref _mc3758[273], GetC(c_3729, "a", ref _ic3733[1904]), nx_3731);
if (Truthy(GetC(c_3729, "q", ref _ic3733[1906]))) {
InvokeC(GetC(I_3713, "root", ref _ic3733[1908]), "insertBefore", ref _mc3758[274], GetC(c_3729, "q", ref _ic3733[1907]), nx_3731);
}
}
o_3732 = (Round((ToNum(v_3727) * 100D)) / 100D);
if (!SEqN(GetC(c_3729, "o", ref _ic3733[1909]), o_3732)) {
SetC(c_3729, "o", ((V)(o_3732)), ref _ic3733[1910]);
SetC(GetC(GetC(c_3729, "a", ref _ic3733[1911]), "style", ref _ic3733[1912]), "display", ((V)("")), ref _ic3733[1913]);
InvokeC(GetC(c_3729, "a", ref _ic3733[1914]), "setAttribute", ref _mc3758[275], ((V)("opacity")), ((V)(o_3732)));
if (Truthy(GetC(c_3729, "q", ref _ic3733[1915]))) {
SetC(GetC(GetC(c_3729, "q", ref _ic3733[1916]), "style", ref _ic3733[1917]), "display", ((V)("")), ref _ic3733[1918]);
InvokeC(GetC(c_3729, "q", ref _ic3733[1919]), "setAttribute", ref _mc3758[276], ((V)("opacity")), ((V)(o_3732)));
}
}
return default;
}, 2, "", true));
return default;
}, 3, "armOccTick", false);
coatBuild_74 = Fn((V _self3760, int _argc3761, V D_3767, V _a3764, V _a3765, V _a3766, V[] _rest3762) => {
MC[] _mc3935 = _mc;
IC[] _ic3808 = _ic;
V H_3768 = default;
V HX_3769 = default;
V HY_3770 = default;
V HR_3771 = default;
V SR_3772 = default;
V SRY_3773 = default;
V BX_3774 = default;
V BY_3775 = default;
V BW_3776 = default;
V BH_3777 = default;
double BZ_3778 = 0;
V SH_3779 = default;
V CX_3780 = default;
V CY_3781 = default;
V RX_3782 = default;
V RY_3783 = default;
V RZ_3784 = default;
V tab_3785 = default;
V hA_3786 = default;
V bA_3787 = default;
V dir_3788 = default;
V nrm_3789 = default;
V S_3790 = default;
V NY_3791 = default;
V NS_3792 = default;
V own_3793 = default;
V ang_3794 = default;
V cov_3795 = default;
V NA_3796 = default;
V NR_3797 = default;
double PM_3798 = 0;
V edge_3799 = default;
double zig_3800 = 0;
V mesh_3801 = default;
V hs_3802 = default;
V sp_3803 = default;
V n_3804 = default;
V L0_3805 = default;
V W0_3806 = default;
V nH_3807 = default;
if (_self3760.IsNullish) _self3760 = GlobalV;
H_3768 = GetC(GetC(GetC(D_3767, "mane", ref _ic3808[1920]), "hog", ref _ic3808[1921]), "coat", ref _ic3808[1922]);
{ V _t3809 = GetC(D_3767, "head", ref _ic3808[1923]);
{ V _t3810 = ListOf(_t3809);
{ V _t3811 = GetIdx(_t3810, 0D);
HX_3769 = _t3811; }
{ V _t3812 = GetIdx(_t3810, 1D);
HY_3770 = _t3812; }
{ V _t3813 = GetIdx(_t3810, 2D);
HR_3771 = _t3813; }
} }
SR_3772 = Add(HR_3771, ((V)(0.5)));
SRY_3773 = Add((GetI(GetC(D_3767, "head", ref _ic3808[1924]), 3) is var _t3814 && Truthy(_t3814) ? _t3814 : HR_3771), ((V)(0.5)));
{ V _t3815 = GetC(D_3767, "body", ref _ic3808[1925]);
{ V _t3816 = ListOf(_t3815);
{ V _t3817 = GetIdx(_t3816, 0D);
BX_3774 = _t3817; }
{ V _t3818 = GetIdx(_t3816, 1D);
BY_3775 = _t3818; }
{ V _t3819 = GetIdx(_t3816, 2D);
BW_3776 = _t3819; }
{ V _t3820 = GetIdx(_t3816, 3D);
BH_3777 = _t3820; }
} }
BZ_3778 = (ToNum(BW_3776) * 0.75);
SH_3779 = (GetC(H_3768, "shell", ref _ic3808[1926]) is var _t3821 && Truthy(_t3821) ? _t3821 : Lit(ref _sh[29], _ln[29], Arr(((V)(50D)), ((V)(62D))), Arr(((V)(27D)), ((V)(29D)), ((V)(26D)))));
{ V _t3822 = GetC(SH_3779, "c", ref _ic3808[1927]);
{ V _t3823 = ListOf(_t3822);
{ V _t3824 = GetIdx(_t3823, 0D);
CX_3780 = _t3824; }
{ V _t3825 = GetIdx(_t3823, 1D);
CY_3781 = _t3825; }
} }
{ V _t3826 = GetC(SH_3779, "r", ref _ic3808[1928]);
{ V _t3827 = ListOf(_t3826);
{ V _t3828 = GetIdx(_t3827, 0D);
RX_3782 = _t3828; }
{ V _t3829 = GetIdx(_t3827, 1D);
RY_3783 = _t3829; }
{ V _t3830 = GetIdx(_t3827, 2D);
RZ_3784 = _t3830; }
} }
tab_3785 = Fn((V _arrowThis3839, int _argc3831, V T_3837, V a_3838, V _a3835, V _a3836, V[] _rest3832) => {
if (Le(a_3838, GetI(GetI(T_3837, 0), 0))) {
return GetI(GetI(T_3837, 0), 1);
}
{
double i_3840 = 0;
i_3840 = 1D;
while (true) {
if (!(Lt(((V)(i_3840)), GetLen(T_3837)))) break;
if (Le(a_3838, GetI(GetIdx(T_3837, i_3840), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(T_3837, (i_3840 - 1D)), 1), GetI(GetIdx(T_3837, i_3840), 1), ((V)(((ToNum(a_3838) - ToNum(GetI(GetIdx(T_3837, (i_3840 - 1D)), 0))) / (ToNum(GetI(GetIdx(T_3837, i_3840), 0)) - ToNum(GetI(GetIdx(T_3837, (i_3840 - 1D)), 0)))))));
}
i_3840++;
}
}
return GetI(GetIdx(T_3837, (ToNum(GetLen(T_3837)) - 1D)), 1);
return default;
}, 2, "", true);
hA_3786 = (GetC(H_3768, "headEdge", ref _ic3808[1929]) is var _t3842 && Truthy(_t3842) ? _t3842 : Arr(Arr(((V)(0D)), ((V)(27D))), Arr(((V)(14D)), ((V)(34D))), Arr(((V)(40D)), ((V)(52D))), Arr(((V)(90D)), ((V)(84D))), Arr(((V)(130D)), ((V)(104D))), Arr(((V)(180D)), ((V)(98D)))));
bA_3787 = (GetC(H_3768, "bodyEdge", ref _ic3808[1930]) is var _t3843 && Truthy(_t3843) ? _t3843 : Arr(Arr(((V)(0D)), ((V)(55D))), Arr(((V)(90D)), ((V)(82D))), Arr(((V)(150D)), ((V)(112D))), Arr(((V)(180D)), ((V)(135D)))));
dir_3788 = FnTup((V _arrowThis3852, int _argc3844, V pa_3850, V ph_3851, V _a3848, V _a3849, V[] _rest3845) => {
return new Tup(((V)((FdLibm.Sin(ToNum(pa_3850)) * FdLibm.Sin(ToNum(ph_3851))))), ((V)(((-FdLibm.Sin(ToNum(pa_3850))) * FdLibm.Cos(ToNum(ph_3851))))), ((V)(FdLibm.Cos(ToNum(pa_3850)))));
}, 2, "", true);
nrm_3789 = FnTup((V _arrowThis3860, int _argc3853, V v_3859, V _a3856, V _a3857, V _a3858, V[] _rest3854) => {
V l_3861 = default;
l_3861 = (((V)(Hypot(ToNum(GetI(v_3859, 0)), ToNum(GetI(v_3859, 1)), ToNum(GetI(v_3859, 2))))) is var _t3862 && Truthy(_t3862) ? _t3862 : ((V)(1D)));
return new Tup(((V)((ToNum(GetI(v_3859, 0)) / ToNum(l_3861)))), ((V)((ToNum(GetI(v_3859, 1)) / ToNum(l_3861)))), ((V)((ToNum(GetI(v_3859, 2)) / ToNum(l_3861)))));
return default;
}, 1, "", true);
S_3790 = FnTup((V _arrowThis3871, int _argc3863, V u_3869, V k_3870, V _a3867, V _a3868, V[] _rest3864) => {
return new Tup(Add(CX_3780, ((V)(((ToNum(RX_3782) * ToNum(GetI(u_3869, 0))) * ToNum(k_3870))))), Add(CY_3781, ((V)(((ToNum(RY_3783) * ToNum(GetI(u_3869, 1))) * ToNum(k_3870))))), ((V)(((ToNum(RZ_3784) * ToNum(GetI(u_3869, 2))) * ToNum(k_3870)))));
}, 2, "", true);
NY_3791 = (GetC(H_3768, "neckY", ref _ic3808[1931]) is var _t3872 && Truthy(_t3872) ? _t3872 : ((V)(66D)));
NS_3792 = (GetC(H_3768, "neckSpan", ref _ic3808[1932]) is var _t3873 && Truthy(_t3873) ? _t3873 : ((V)(12D)));
own_3793 = Fn((V _arrowThis3881, int _argc3874, V p_3880, V _a3877, V _a3878, V _a3879, V[] _rest3875) => {
return ((V)(H417(((ToNum(Add(NY_3791, NS_3792)) - ToNum(GetI(p_3880, 1))) / ToNum(NS_3792)))));
}, 1, "", true);
ang_3794 = FnTup((V _arrowThis3891, int _argc3882, V x_3888, V y_3889, V z_3890, V _a3887, V[] _rest3883) => {
V l_3892 = default;
l_3892 = (((V)(Hypot(ToNum(x_3888), ToNum(y_3889), ToNum(z_3890)))) is var _t3893 && Truthy(_t3893) ? _t3893 : ((V)(1D)));
return new Tup(((V)((FdLibm.Acos(H419((ToNum(z_3890) / ToNum(l_3892)), (-1D), 1D)) / D2R_11))), ((V)((System.Math.Abs(FdLibm.Atan2(ToNum(x_3888), (-ToNum(y_3889)))) / D2R_11))));
return default;
}, 3, "", true);
cov_3795 = Fn((V _arrowThis3901, int _argc3894, V p_3900, V _a3897, V _a3898, V _a3899, V[] _rest3895) => {
V hpa_3902 = default;
V hph_3903 = default;
V bpa_3904 = default;
V bph_3905 = default;
V w_3906 = default;
{ Tup _t3907 = CallT(ang_3794, V.Undef, ((V)(((ToNum(GetI(p_3900, 0)) - ToNum(HX_3769)) / ToNum(SR_3772)))), ((V)(((ToNum(GetI(p_3900, 1)) - ToNum(HY_3770)) / ToNum(SRY_3773)))), ((V)((ToNum(GetI(p_3900, 2)) / ToNum(SR_3772))))).Listed();
hpa_3902 = _t3907.Get(0);
hph_3903 = _t3907.Get(1);
}
{ Tup _t3908 = CallT(ang_3794, V.Undef, ((V)(((ToNum(GetI(p_3900, 0)) - ToNum(BX_3774)) / ToNum(BW_3776)))), ((V)(((ToNum(GetI(p_3900, 1)) - ToNum(BY_3775)) / ToNum(BH_3777)))), ((V)((ToNum(GetI(p_3900, 2)) / BZ_3778)))).Listed();
bpa_3904 = _t3908.Get(0);
bph_3905 = _t3908.Get(1);
}
w_3906 = Call(own_3793, V.Undef, p_3900);
return ((V)(((ToNum(w_3906) * (ToNum(hpa_3902) - ToNum(Call(tab_3785, V.Undef, hA_3786, hph_3903)))) + ((1D - ToNum(w_3906)) * (ToNum(bpa_3904) - ToNum(Call(tab_3785, V.Undef, bA_3787, bph_3905)))))));
return default;
}, 1, "", true);
NA_3796 = (GetC(H_3768, "meshA", ref _ic3808[1933]) is var _t3909 && Truthy(_t3909) ? _t3909 : ((V)(44D)));
NR_3797 = (GetC(H_3768, "meshR", ref _ic3808[1934]) is var _t3910 && Truthy(_t3910) ? _t3910 : ((V)(8D)));
PM_3798 = (System.Math.PI * 0.985);
edge_3799 = Array_from(Lit(ref _sh[30], _ln[30], NA_3796), Fn((V _arrowThis3919, int _argc3911, V __3917, V i_3918, V _a3915, V _a3916, V[] _rest3912) => {
double ph_3920 = 0;
double lo_3921 = 0;
double hi_3922 = 0;
ph_3920 = ((ToNum(i_3918) / ToNum(NA_3796)) * TAU_12);
lo_3921 = 0D;
hi_3922 = PM_3798;
if (LeN(Call(cov_3795, V.Undef, Call(S_3790, V.Undef, Call(dir_3788, V.Undef, ((V)(hi_3922)), ((V)(ph_3920))), ((V)(1D)))), 0D)) {
return ((V)(hi_3922));
}
if (GtN(Call(cov_3795, V.Undef, Call(S_3790, V.Undef, Call(dir_3788, V.Undef, ((V)(lo_3921)), ((V)(ph_3920))), ((V)(1D)))), 0D)) {
return ((V)(lo_3921));
}
{
double k_3923 = 0;
k_3923 = 0D;
while (true) {
if (!((k_3923 < 24D))) break;
double m_3925 = 0;
m_3925 = ((lo_3921 + hi_3922) / 2D);
if (GtN(Call(cov_3795, V.Undef, Call(S_3790, V.Undef, Call(dir_3788, V.Undef, ((V)(m_3925)), ((V)(ph_3920))), ((V)(1D)))), 0D)) {
hi_3922 = m_3925;
} else {
lo_3921 = m_3925;
}
k_3923++;
}
}
return ((V)(hi_3922));
return default;
}, 2, "", true));
zig_3800 = (ToNum((!GetC(H_3768, "zig", ref _ic3808[1936]).IsNullish ? GetC(H_3768, "zig", ref _ic3808[1935]) : ((V)(7D)))) * D2R_11);
mesh_3801 = Arr();
{
double r_3926 = 0;
r_3926 = 0D;
while (true) {
if (!(Le(((V)(r_3926)), NR_3797))) break;
V row_3928 = default;
row_3928 = Arr();
{
double i_3929 = 0;
i_3929 = 0D;
while (true) {
if (!(Lt(((V)(i_3929)), NA_3796))) break;
double ph_3931 = 0;
V a0_3932 = default;
V a_3933 = default;
V p_3934 = default;
ph_3931 = ((i_3929 / ToNum(NA_3796)) * TAU_12);
a0_3932 = GetIdx(edge_3799, i_3929);
a_3933 = ((r_3926 == 0D) ? ((V)(Max(0D, (ToNum(a0_3932) - (NumTruthy((i_3929 % 2D)) ? 0D : zig_3800))))) : Add(a0_3932, ((V)((((PM_3798 - ToNum(a0_3932)) * r_3926) / ToNum(NR_3797))))));
p_3934 = Call(S_3790, V.Undef, Call(dir_3788, V.Undef, a_3933, ((V)(ph_3931))), ((V)(0.985)));
PushC(row_3928, ref _mc3935[278], Lit(ref _sh[31], _ln[31], p_3934, Call(own_3793, V.Undef, p_3934)));
i_3929++;
}
}
PushC(mesh_3801, ref _mc3935[279], row_3928);
r_3926++;
}
}
hs_3802 = Fn((V _arrowThis3943, int _argc3936, V i_3942, V _a3939, V _a3940, V _a3941, V[] _rest3937) => {
return ((V)(((((FdLibm.Sin(((ToNum(i_3942) * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D)));
}, 1, "", true);
sp_3803 = Arr();
n_3804 = (GetC(H_3768, "n", ref _ic3808[1937]) is var _t3944 && Truthy(_t3944) ? _t3944 : ((V)(300D)));
L0_3805 = (GetC(H_3768, "len", ref _ic3808[1938]) is var _t3945 && Truthy(_t3945) ? _t3945 : ((V)(9D)));
W0_3806 = (GetC(H_3768, "w", ref _ic3808[1939]) is var _t3946 && Truthy(_t3946) ? _t3946 : ((V)(3.4)));
{
double i_3947 = 0;
i_3947 = 0D;
while (true) {
if (!(Lt(((V)(i_3947)), n_3804))) break;
double y_3949 = 0;
double rr_3950 = 0;
double t_3951 = 0;
V u_3952 = default;
V root_3953 = default;
double pa_3954 = 0;
double ph_3955 = 0;
V nr_3956 = default;
V e_3957 = default;
y_3949 = (1D - ((2D * (i_3947 + 0.5)) / ToNum(n_3804)));
rr_3950 = System.Math.Sqrt((1D - (y_3949 * y_3949)));
t_3951 = (i_3947 * 2.399963);
u_3952 = Arr(((V)((rr_3950 * FdLibm.Cos(t_3951)))), ((V)(y_3949)), ((V)((rr_3950 * FdLibm.Sin(t_3951)))));
root_3953 = Call(S_3790, V.Undef, u_3952, ((V)(1D)));
if (LtN(Call(cov_3795, V.Undef, root_3953), 3D)) {
goto _cont3948;
}
pa_3954 = FdLibm.Acos(H419(ToNum(GetI(u_3952, 2)), (-1D), 1D));
ph_3955 = FdLibm.Atan2(ToNum(GetI(u_3952, 0)), (-ToNum(GetI(u_3952, 1))));
nr_3956 = Call(nrm_3789, V.Undef, Arr(((V)((ToNum(GetI(u_3952, 0)) / ToNum(RX_3782)))), ((V)((ToNum(GetI(u_3952, 1)) / ToNum(RY_3783)))), ((V)((ToNum(GetI(u_3952, 2)) / ToNum(RZ_3784))))));
e_3957 = Call(nrm_3789, V.Undef, Arr(((V)(((ToNum(RX_3782) * FdLibm.Cos(pa_3954)) * FdLibm.Sin(ph_3955)))), ((V)((((-ToNum(RY_3783)) * FdLibm.Cos(pa_3954)) * FdLibm.Cos(ph_3955)))), ((V)(((-ToNum(RZ_3784)) * FdLibm.Sin(pa_3954))))));
if (Truthy(GetC(H_3768, "comb", ref _ic3808[1940]))) {
V v_3958 = default;
double vn_3959 = 0;
v_3958 = Arr(((V)(0D)), Add(GetI(GetC(H_3768, "comb", ref _ic3808[1941]), 0), ((V)((ToNum(GetI(GetC(H_3768, "comb", ref _ic3808[1942]), 1)) * Max(0D, (-ToNum(GetI(nr_3956, 2)))))))), ((V)((-1D))));
vn_3959 = ((ToNum(GetI(v_3958, 1)) * ToNum(GetI(nr_3956, 1))) + (ToNum(GetI(v_3958, 2)) * ToNum(GetI(nr_3956, 2))));
e_3957 = InvokeC(v_3958, "map", ref _mc3935[280], Fn((V _arrowThis3968, int _argc3960, V x_3966, V j_3967, V _a3964, V _a3965, V[] _rest3961) => {
return ((V)((ToNum(x_3966) - (vn_3959 * ToNum(GetK(nr_3956, j_3967))))));
}, 2, "", true));
OpSetK(e_3957, ((V)(0D)), 2, ((V)((1D - (H417((ToNum(GetI(nr_3956, 1)) / 0.5)) * H417(((-ToNum(GetI(nr_3956, 2))) / 0.4)))))));
e_3957 = Call(nrm_3789, V.Undef, e_3957);
}
PushC(sp_3803, ref _mc3935[281], Lit(ref _sh[32], _ln[32], root_3953, nr_3956, e_3957, ((V)((ToNum(L0_3805) * (0.8 + (0.4 * H3969(i_3947)))))), W0_3806, Call(own_3793, V.Undef, root_3953), ((V)((ToNum((!GetC(H_3768, "rim", ref _ic3808[1944]).IsNullish ? GetC(H_3768, "rim", ref _ic3808[1943]) : ((V)(0.45)))) * Pow((1D - System.Math.Abs(ToNum(GetI(nr_3956, 2)))), 2D)))), GetLen(sp_3803)));
_cont3948: ;
i_3947++;
}
}
nH_3807 = GetLen(InvokeC(sp_3803, "filter", ref _mc3935[282], Fn((V _arrowThis3977, int _argc3970, V q_3976, V _a3973, V _a3974, V _a3975, V[] _rest3971) => {
IC[] _ic3978 = _ic;
return (GtN(GetC(q_3976, "o", ref _ic3978[1945]), 0.5) ? V.True : V.False);
}, 1, "", true)));
return Lit(ref _sh[33], _ln[33], mesh_3801, sp_3803, nH_3807, ((V)((ToNum(GetLen(sp_3803)) - ToNum(nH_3807)))), (!GetC(H_3768, "tipF", ref _ic3808[1947]).IsNullish ? GetC(H_3768, "tipF", ref _ic3808[1946]) : ((V)(0.62))), (GetC(H_3768, "lay", ref _ic3808[1948]) is var _t3979 && Truthy(_t3979) ? _t3979 : Arr(((V)(0.28)), ((V)(1D)), ((V)(0.22)))), (GetC(H_3768, "layUp", ref _ic3808[1949]) is var _t3980 && Truthy(_t3980) ? _t3980 : Arr(((V)(1.25)), ((V)(0.45)), ((V)(0D)))));
return default;
}, 1, "coatBuild", false);
hogBuild_75 = Fn((V _self3981, int _argc3982, V D_3988, V _a3985, V _a3986, V _a3987, V[] _rest3983) => {
MC[] _mc4019 = _mc;
IC[] _ic4017 = _ic;
V M_3989 = default;
V H_3990 = default;
V C_3991 = default;
V zc_3992 = default;
V RZ_3993 = default;
V P_3994 = default;
V ring_3995 = default;
V c0_3996 = default;
V c1_3997 = default;
V ang_3998 = default;
V rad_3999 = default;
V V_4000 = default;
V T_4001 = default;
V prof_4002 = default;
V rim_4003 = default;
V rv0_4004 = default;
V rt_4005 = default;
double aE_4006 = 0;
double yc_4007 = 0;
V rv_4008 = default;
V zr_4009 = default;
V sh_4010 = default;
V nrm_4011 = default;
V A_4012 = default;
V B_4013 = default;
V G_4014 = default;
V QN_4015 = default;
V sp_4016 = default;
if (_self3981.IsNullish) _self3981 = GlobalV;
M_3989 = GetC(D_3988, "mane", ref _ic4017[1950]);
H_3990 = GetC(M_3989, "hog", ref _ic4017[1951]);
C_3991 = GetC(M_3989, "c", ref _ic4017[1952]);
zc_3992 = (!GetC(H_3990, "z", ref _ic4017[1954]).IsNullish ? GetC(H_3990, "z", ref _ic4017[1953]) : ((V)((-5D))));
RZ_3993 = (GetC(H_3990, "rz", ref _ic4017[1955]) is var _t4018 && Truthy(_t4018) ? _t4018 : ((V)(30D)));
P_3994 = Call(flat_34, V.Undef, Call(parsePath_26, V.Undef, GetC(M_3989, "d", ref _ic4017[1956])), ((V)(1D)));
ring_3995 = InvokeC(P_3994, "slice", ref _mc4019[283], ((V)(1D)), ((V)((ToNum(GetLen(P_3994)) - 2D))));
c0_3996 = GetI(P_3994, 0);
c1_3997 = GetIdx(P_3994, (ToNum(GetLen(P_3994)) - 2D));
ang_3998 = Fn((V _arrowThis4027, int _argc4020, V p_4026, V _a4023, V _a4024, V _a4025, V[] _rest4021) => {
return ((V)(FdLibm.Atan2((ToNum(GetI(p_4026, 0)) - ToNum(GetI(C_3991, 0))), (ToNum(GetI(C_3991, 1)) - ToNum(GetI(p_4026, 1))))));
}, 1, "", true);
rad_3999 = Fn((V _arrowThis4035, int _argc4028, V p_4034, V _a4031, V _a4032, V _a4033, V[] _rest4029) => {
return ((V)(Hypot((ToNum(GetI(p_4034, 0)) - ToNum(GetI(C_3991, 0))), (ToNum(GetI(p_4034, 1)) - ToNum(GetI(C_3991, 1))))));
}, 1, "", true);
V_4000 = InvokeC(ring_3995, "filter", ref _mc4019[284], Fn((V _arrowThis4044, int _argc4036, V p_4042, V i_4043, V _a4040, V _a4041, V[] _rest4037) => {
return (((ToNum(i_4043) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true));
T_4001 = InvokeC(ring_3995, "filter", ref _mc4019[285], Fn((V _arrowThis4053, int _argc4045, V p_4051, V i_4052, V _a4049, V _a4050, V[] _rest4046) => {
return (((ToNum(i_4052) % 2D) == 1D) ? V.True : V.False);
}, 2, "", true));
prof_4002 = Fn((V _arrowThis4061, int _argc4054, V L_4060, V _a4057, V _a4058, V _a4059, V[] _rest4055) => {
MC[] _mc4080 = _mc;
V A_4062 = default;
A_4062 = InvokeC(InvokeC(L_4060, "map", ref _mc4080[286], FnTup((V _arrowThis4079, int _argc4072, V p_4078, V _a4075, V _a4076, V _a4077, V[] _rest4073) => {
return new Tup(Call(ang_3998, V.Undef, p_4078), Call(rad_3999, V.Undef, p_4078));
}, 1, "", true)), "sort", ref _mc4080[287], Fn((V _arrowThis4071, int _argc4063, V a_4069, V b_4070, V _a4067, V _a4068, V[] _rest4064) => {
return ((V)((ToNum(GetI(a_4069, 0)) - ToNum(GetI(b_4070, 0)))));
}, 2, "", true));
return Fn((V _arrowThis4088, int _argc4081, V a_4087, V _a4084, V _a4085, V _a4086, V[] _rest4082) => {
if (Le(a_4087, GetI(GetI(A_4062, 0), 0))) {
return GetI(GetI(A_4062, 0), 1);
}
{
double i_4089 = 0;
i_4089 = 1D;
while (true) {
if (!(Lt(((V)(i_4089)), GetLen(A_4062)))) break;
if (Le(a_4087, GetI(GetIdx(A_4062, i_4089), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(A_4062, (i_4089 - 1D)), 1), GetI(GetIdx(A_4062, i_4089), 1), ((V)(((ToNum(a_4087) - ToNum(GetI(GetIdx(A_4062, (i_4089 - 1D)), 0))) / (ToNum(GetI(GetIdx(A_4062, i_4089), 0)) - ToNum(GetI(GetIdx(A_4062, (i_4089 - 1D)), 0)))))));
}
i_4089++;
}
}
return GetI(GetIdx(A_4062, (ToNum(GetLen(A_4062)) - 1D)), 1);
return default;
}, 1, "", true);
return default;
}, 1, "", true);
rim_4003 = new ArrBuilder().Add(c0_3996).Spread(V_4000).Add(c1_3997).V;
rv0_4004 = Call(prof_4002, V.Undef, rim_4003);
rt_4005 = Call(prof_4002, V.Undef, T_4001);
aE_4006 = System.Math.Abs(ToNum(Call(ang_3998, V.Undef, c0_3996)));
yc_4007 = (ToNum(Add(GetI(c0_3996, 1), GetI(c1_3997, 1))) / 2D);
rv_4008 = Fn((V _arrowThis4098, int _argc4091, V a_4097, V _a4094, V _a4095, V _a4096, V[] _rest4092) => {
return ((System.Math.Abs(ToNum(a_4097)) <= aE_4006) ? Call(rv0_4004, V.Undef, a_4097) : ((V)(((yc_4007 - ToNum(GetI(C_3991, 1))) / Max(0.3, (-FdLibm.Cos(ToNum(a_4097))))))));
}, 1, "", true);
zr_4009 = Fn((V _arrowThis4106, int _argc4099, V a_4105, V _a4102, V _a4103, V _a4104, V[] _rest4100) => {
IC[] _ic4107 = _ic;
return ((V)((ToNum(Add(zc_3992, ((V)((ToNum((!GetC(H_3990, "zt", ref _ic4107[1958]).IsNullish ? GetC(H_3990, "zt", ref _ic4107[1957]) : ((V)(9D)))) * Max(0D, FdLibm.Cos(ToNum(a_4105)))))))) - (ToNum((!GetC(H_3990, "zb", ref _ic4107[1960]).IsNullish ? GetC(H_3990, "zb", ref _ic4107[1959]) : ((V)(6D)))) * Max(0D, (-FdLibm.Cos(ToNum(a_4105))))))));
}, 1, "", true);
sh_4010 = FnTup((V _arrowThis4118, int _argc4108, V a_4114, V b_4115, V r_4116, V rz_4117, V[] _rest4109) => {
return new Tup(Add(GetI(C_3991, 0), ((V)(((ToNum(r_4116) * FdLibm.Cos(ToNum(b_4115))) * FdLibm.Sin(ToNum(a_4114)))))), ((V)((ToNum(GetI(C_3991, 1)) - ((ToNum(r_4116) * FdLibm.Cos(ToNum(b_4115))) * FdLibm.Cos(ToNum(a_4114)))))), ((V)(((ToNum(zc_3992) - (ToNum(rz_4117) * FdLibm.Sin(ToNum(b_4115)))) + ((ToNum(Call(zr_4009, V.Undef, a_4114)) - ToNum(zc_3992)) * FdLibm.Cos(ToNum(b_4115)))))));
}, 4, "", true);
nrm_4011 = FnTup((V _arrowThis4127, int _argc4119, V a_4125, V b_4126, V _a4123, V _a4124, V[] _rest4120) => {
return new Tup(((V)((FdLibm.Cos(ToNum(b_4126)) * FdLibm.Sin(ToNum(a_4125))))), ((V)(((-FdLibm.Cos(ToNum(b_4126))) * FdLibm.Cos(ToNum(a_4125))))), ((V)((-FdLibm.Sin(ToNum(b_4126))))));
}, 2, "", true);
A_4012 = InvokeC(InvokeC(rim_4003, "map", ref _mc4019[289], ang_3998), "concat", ref _mc4019[290], InvokeC(Arr(((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _mc4019[288], Fn((V _arrowThis4135, int _argc4128, V k_4134, V _a4131, V _a4132, V _a4133, V[] _rest4129) => {
return ((V)((aE_4006 + ((ToNum(k_4134) * (TAU_12 - (2D * aE_4006))) / 4D))));
}, 1, "", true)));
B_4013 = InvokeC(Arr(((V)(0D)), ((V)(18D)), ((V)(36D)), ((V)(54D)), ((V)(72D)), ((V)(90D))), "map", ref _mc4019[291], Fn((V _arrowThis4143, int _argc4136, V d_4142, V _a4139, V _a4140, V _a4141, V[] _rest4137) => {
return ((V)((ToNum(d_4142) * D2R_11)));
}, 1, "", true));
G_4014 = InvokeC(B_4013, "map", ref _mc4019[293], Fn((V _arrowThis4151, int _argc4144, V b_4150, V _a4147, V _a4148, V _a4149, V[] _rest4145) => {
MC[] _mc4160 = _mc;
return InvokeC(A_4012, "map", ref _mc4160[292], FnTup((V _arrowThis4159, int _argc4152, V a_4158, V _a4155, V _a4156, V _a4157, V[] _rest4153) => {
return CallT(sh_4010, V.Undef, a_4158, b_4150, Call(rv_4008, V.Undef, a_4158), RZ_3993);
}, 1, "", true));
}, 1, "", true));
QN_4015 = InvokeC(InvokeC(B_4013, "slice", ref _mc4019[295], ((V)(0D)), ((V)((-1D)))), "map", ref _mc4019[296], Fn((V _arrowThis4169, int _argc4161, V b_4167, V j_4168, V _a4165, V _a4166, V[] _rest4162) => {
MC[] _mc4180 = _mc;
return InvokeC(A_4012, "map", ref _mc4180[294], FnTup((V _arrowThis4178, int _argc4170, V a_4176, V i_4177, V _a4174, V _a4175, V[] _rest4171) => {
V a2_4179 = default;
a2_4179 = GetIdx(A_4012, (ToNum(Add(i_4177, ((V)(1D)))) % ToNum(GetLen(A_4012))));
if (Lt(a2_4179, a_4176)) {
a2_4179 = Add(a2_4179, ((V)(TAU_12)));
}
return CallT(nrm_4011, V.Undef, ((V)((ToNum(Add(a_4176, a2_4179)) / 2D))), ((V)((ToNum(Add(b_4167, GetK(B_4013, Add(j_4168, ((V)(1D)))))) / 2D))));
return default;
}, 2, "", true));
}, 2, "", true));
sp_4016 = Arr();
{
double k_4181 = 0;
k_4181 = 0D;
while (true) {
if (!(Lt(((V)(k_4181)), GetLen(T_4001)))) break;
V b1_4183 = default;
V b2_4184 = default;
V t_4185 = default;
double len_4186 = 0;
b1_4183 = GetIdx(V_4000, k_4181);
b2_4184 = GetIdx(V_4000, (k_4181 + 1D));
t_4185 = GetIdx(T_4001, k_4181);
len_4186 = (ToNum(Call(rad_3999, V.Undef, t_4185)) - (ToNum(Add(Call(rad_3999, V.Undef, b1_4183), Call(rad_3999, V.Undef, b2_4184))) / 2D));
PushC(sp_4016, ref _mc4019[297], Lit(ref _sh[34], _ln[34], Arr(GetI(b1_4183, 0), GetI(b1_4183, 1), Call(zr_4009, V.Undef, Call(ang_3998, V.Undef, b1_4183))), Arr(GetI(b2_4184, 0), GetI(b2_4184, 1), Call(zr_4009, V.Undef, Call(ang_3998, V.Undef, b2_4184))), Arr(GetI(t_4185, 0), GetI(t_4185, 1), ((V)((ToNum(Call(zr_4009, V.Undef, Call(ang_3998, V.Undef, t_4185))) - (len_4186 * ToNum(Add((!GetC(H_3990, "tilt", ref _ic4017[1962]).IsNullish ? GetC(H_3990, "tilt", ref _ic4017[1961]) : ((V)(1D))), ((V)((0.8 * Max(0D, FdLibm.Cos(ToNum(Call(ang_3998, V.Undef, t_4185)))))))))))))), Call(nrm_4011, V.Undef, Call(ang_3998, V.Undef, t_4185), ((V)(0D))), ((V)(len_4186)), GetLen(sp_4016)));
k_4181++;
}
}
InvokeC((GetC(H_3990, "rows", ref _ic4017[1964]) is var _t4213 && Truthy(_t4213) ? _t4213 : Arr()), "forEach", ref _mc4019[299], Fn((V _arrowThis4200, int _argc4187, V _a4189, V _a4190, V _a4191, V _a4192, V[] _rest4188) => {
MC[] _mc4212 = _mc;
IC[] _ic4210 = _ic;
double b_4201 = 0;
V full_4202 = default;
double stp_4203 = 0;
double a0_4204 = 0;
V bd_4195 = default;
V m_4197 = default;
V am_4199 = default;
{ V _t4193 = ListOf(_a4189);
{ V _t4194 = GetIdx(_t4193, 0D);
bd_4195 = _t4194; }
{ V _t4196 = GetIdx(_t4193, 1D);
m_4197 = _t4196; }
{ V _t4198 = GetIdx(_t4193, 2D);
am_4199 = _t4198; }
}
b_4201 = (ToNum(bd_4195) * D2R_11);
full_4202 = (GeN(am_4199, 180D) ? V.True : V.False);
stp_4203 = (((Truthy(full_4202) ? 360D : (2D * ToNum(am_4199))) / ToNum(m_4197)) * D2R_11);
a0_4204 = (Truthy(full_4202) ? (-System.Math.PI) : ((-ToNum(am_4199)) * D2R_11));
{
double j_4205 = 0;
j_4205 = 0D;
while (true) {
if (!(Lt(((V)(j_4205)), m_4197))) break;
double a_4207 = 0;
double da_4208 = 0;
double len_4209 = 0;
a_4207 = (a0_4204 + ((j_4205 + 0.5) * stp_4203));
da_4208 = (stp_4203 / 2D);
len_4209 = Max(2D, ((ToNum(Call(rt_4005, V.Undef, ((V)(a_4207)))) - ToNum(Call(rv_4008, V.Undef, ((V)(a_4207))))) * ToNum((GetC(H_3990, "lk", ref _ic4210[1963]) is var _t4211 && Truthy(_t4211) ? _t4211 : ((V)(0.9))))));
PushC(sp_4016, ref _mc4212[298], Lit(ref _sh[35], _ln[35], Call(sh_4010, V.Undef, ((V)((a_4207 - da_4208))), ((V)(b_4201)), Call(rv_4008, V.Undef, ((V)((a_4207 - da_4208)))), RZ_3993), Call(sh_4010, V.Undef, ((V)((a_4207 + da_4208))), ((V)(b_4201)), Call(rv_4008, V.Undef, ((V)((a_4207 + da_4208)))), RZ_3993), Call(sh_4010, V.Undef, ((V)(a_4207)), ((V)(b_4201)), Add(Call(rv_4008, V.Undef, ((V)(a_4207))), ((V)(len_4209))), Add(RZ_3993, ((V)(len_4209)))), Call(nrm_4011, V.Undef, ((V)(a_4207)), ((V)(b_4201))), ((V)(len_4209)), GetLen(sp_4016)));
j_4205++;
}
}
return default;
}, 1, "", true));
return Lit(ref _sh[37], _ln[37], A_4012, B_4013, G_4014, QN_4015, InvokeC(sp_4016, "map", ref _mc4019[300], Fn((V _arrowThis4221, int _argc4214, V s_4220, V _a4217, V _a4218, V _a4219, V[] _rest4215) => {
IC[] _ic4222 = _ic;
return Object_assign(s_4220, Lit(ref _sh[36], _ln[36], ((V)((Hypot((ToNum(GetI(GetC(s_4220, "b2", ref _ic4222[1965]), 0)) - ToNum(GetI(GetC(s_4220, "b1", ref _ic4222[1966]), 0))), (ToNum(GetI(GetC(s_4220, "b2", ref _ic4222[1967]), 1)) - ToNum(GetI(GetC(s_4220, "b1", ref _ic4222[1968]), 1))), (ToNum(GetI(GetC(s_4220, "b2", ref _ic4222[1969]), 2)) - ToNum(GetI(GetC(s_4220, "b1", ref _ic4222[1970]), 2)))) / 2D)))));
}, 1, "", true)));
return default;
}, 1, "hogBuild", false);
loop_80 = Fn((V _self4223, int _argc4224, V now_4230, V _a4227, V _a4228, V _a4229, V[] _rest4225) => {
MC[] _mc4248 = _mc;
IC[] _ic4236 = _ic;
V SP_4231 = default;
V N_4232 = default;
double F_4233 = 0;
double j_4234 = 0;
V c0_4235 = default;
if (_self4223.IsNullish) _self4223 = GlobalV;
SP_4231 = GetC(GV("window", ref _ic4236[1971]), "SquishPerf", ref _ic4236[1972]);
if (Truthy((SP_4231 is var _t4237 && !Truthy(_t4237) ? _t4237 : GetC(SP_4231, "freeze", ref _ic4236[1973])))) {
V back_4238 = default;
if (Truthy(raf_77)) {
Call(GV("cancelAnimationFrame", ref _ic4236[1974]), V.Undef, raf_77);
}
raf_77 = ((V)(0D));
last_78 = now_4230;
Call(GV("clearTimeout", ref _ic4236[1977]), V.Undef, GetC(loop_80, "fz", ref _ic4236[1976]));
back_4238 = Fn((V _arrowThis4245, int _argc4239, V _a4241, V _a4242, V _a4243, V _a4244, V[] _rest4240) => {
IC[] _ic4246 = _ic;
if (Truthy(GetC(SP_4231, "freeze", ref _ic4246[1978]))) {
SetC(loop_80, "fz", Call(GV("setTimeout", ref _ic4246[1979]), V.Undef, back_4238, ((V)(120D))), ref _ic4246[1980]);
return default;
}
if (Truthy(((!(Truthy(raf_77)) ? V.True : V.False) is var _t4247 && !Truthy(_t4247) ? _t4247 : GetC(ALL_76, "size", ref _ic4246[1981])))) {
raf_77 = Call(GV("requestAnimationFrame", ref _ic4246[1982]), V.Undef, loop_80);
}
return default;
}, 0, "", true);
SetC(loop_80, "fz", Call(GV("setTimeout", ref _ic4236[1983]), V.Undef, back_4238, ((V)(120D))), ref _ic4236[1984]);
return default;
}
raf_77 = (Truthy(GetC(ALL_76, "size", ref _ic4236[1986])) ? Call(GV("requestAnimationFrame", ref _ic4236[1985]), V.Undef, loop_80) : ((V)(0D)));
N_4232 = (Truthy((SP_4231 is var _t4249 && !Truthy(_t4249) ? _t4249 : GetC(SP_4231, "rigStride", ref _ic4236[1987]))) ? InvokeC(SP_4231, "rigStride", ref _mc4248[301]) : ((V)(1D)));
F_4233 = ToNum(SetC(loop_80, "f", ((V)((ToNum(Add((GetC(loop_80, "f", ref _ic4236[1988]) is var _t4250 && Truthy(_t4250) ? _t4250 : ((V)(0D))), ((V)(1D)))) % 997920D))), ref _ic4236[1989]));
j_4234 = 0D;
last_78 = now_4230;
c0_4235 = InvokeC(GV("performance", ref _ic4236[1990]), "now", ref _mc4248[302]);
InvokeC(ALL_76, "forEach", ref _mc4248[305], Fn((V _arrowThis4258, int _argc4251, V I_4257, V _a4254, V _a4255, V _a4256, V[] _rest4252) => {
MC[] _mc4263 = _mc;
IC[] _ic4260 = _ic;
double dt_4259 = 0;
if (Truthy(GetC(I_4257, "sqHold", ref _ic4260[1991]))) {
return default;
}
if (NumTruthy(((j_4234++ + F_4233) % ToNum(N_4232)))) {
return default;
}
if (Truthy(((GtN(GetC(I_4257, "sqEvery", ref _ic4260[1992]), 1D) ? V.True : V.False) is var _t4261 && !Truthy(_t4261) ? _t4261 : ((V)(((F_4233 + ((double)(ToInt32(ToNum(GetC(I_4257, "sqK", ref _ic4260[1993]))) | ToInt32(0D)))) % ToNum(GetC(I_4257, "sqEvery", ref _ic4260[1994])))))))) {
return default;
}
if (Truthy((GetC(I_4257, "key", ref _ic4260[1995]) is var _t4262 && !Truthy(_t4262) ? _t4262 : GetC(GV("window", ref _ic4260[1996]), "SquishLazy", ref _ic4260[1997])))) {
InvokeC(GetC(GV("window", ref _ic4260[1999]), "SquishLazy", ref _ic4260[2000]), "need", ref _mc4263[303], GetC(I_4257, "key", ref _ic4260[1998]));
}
dt_4259 = H419(((ToNum(now_4230) - ToNum((GetC(I_4257, "sqT", ref _ic4260[2001]) is var _t4264 && Truthy(_t4264) ? _t4264 : ((V)((ToNum(now_4230) - (16D * ToNum(N_4232)))))))) / 1000D), 0.001, (1D / 20D));
SetC(I_4257, "sqT", now_4230, ref _ic4260[2002]);
try {
Call(tick_67, V.Undef, I_4257, now_4230, ((V)(dt_4259)));
} catch (System.Exception _ex4265) {
V e_4266 = default;
e_4266 = Caught(_ex4265);
if (!(Truthy(GetC(I_4257, "err", ref _ic4260[2003])))) {
SetC(I_4257, "err", ((V)(1D)), ref _ic4260[2004]);
InvokeC(GV("console", ref _ic4260[2005]), "error", ref _mc4263[304], ((V)("RiveRig")), e_4266);
}
}
return default;
}, 1, "", true));
if (Truthy(((SP_4231 is var _t4267 && !Truthy(_t4267) ? _t4267 : GetC(SP_4231, "rigCost", ref _ic4236[2006])) is var _t4268 && !Truthy(_t4268) ? _t4268 : ((V)(j_4234))))) {
InvokeC(SP_4231, "rigCost", ref _mc4248[307], ((V)((ToNum(InvokeC(GV("performance", ref _ic4236[2007]), "now", ref _mc4248[306])) - ToNum(c0_4235)))), N_4232);
}
return default;
}, 1, "loop", false);
rgbOf_89 = FnTup((V _self4269, int _argc4270, V e_4276, V _a4273, V _a4274, V _a4275, V[] _rest4271) => {
MC[] _mc4281 = _mc;
IC[] _ic4279 = _ic;
if (_self4269.IsNullish) _self4269 = GlobalV;
try {
V f_4277 = default;
V m_4278 = default;
f_4277 = (GetC(Call(GV("getComputedStyle", ref _ic4279[2008]), V.Undef, e_4276), "fill", ref _ic4279[2009]) is var _t4280 && Truthy(_t4280) ? _t4280 : ((V)("")));
m_4278 = InvokeC(f_4277, "match", ref _mc4281[308], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_4278)) {
V svg_4282 = default;
V g_4283 = default;
V cs_4284 = default;
svg_4282 = GetC(e_4276, "ownerSVGElement", ref _ic4279[2010]);
g_4283 = (svg_4282 is var _t4285 && !Truthy(_t4285) ? _t4285 : InvokeC(svg_4282, "querySelector", ref _mc4281[309], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_4278, 1)).S("\"]").End()))));
{
double i_4286 = 0;
i_4286 = 0D;
while (true) {
if (!(Truthy(((((i_4286 < 3D) ? V.True : V.False) is var _t4288 && !Truthy(_t4288) ? _t4288 : g_4283) is var _t4289 && !Truthy(_t4289) ? _t4289 : (!(Truthy(InvokeC(g_4283, "querySelector", ref _mc4281[310], ((V)("stop"))))) ? V.True : V.False))))) break;
V hr_4290 = default;
hr_4290 = InvokeC(((InvokeC(g_4283, "getAttribute", ref _mc4281[311], ((V)("href"))) is var _t4291 && Truthy(_t4291) ? _t4291 : InvokeC(g_4283, "getAttribute", ref _mc4281[312], ((V)("xlink:href")))) is var _t4292 && Truthy(_t4292) ? _t4292 : ((V)(""))), "slice", ref _mc4281[313], ((V)(1D)));
g_4283 = (Truthy(hr_4290) ? InvokeC(svg_4282, "querySelector", ref _mc4281[314], ((V)(JsStrBuf.Begin().S("[id=\"").V(hr_4290).S("\"]").End()))) : V.Null);
i_4286++;
}
}
cs_4284 = (Truthy(g_4283) ? InvokeC(InvokeC(new ArrBuilder().Spread(InvokeC(g_4283, "querySelectorAll", ref _mc4281[315], ((V)("stop")))).V, "map", ref _mc4281[316], FnTup((V _arrowThis4300, int _argc4293, V s_4299, V _a4296, V _a4297, V _a4298, V[] _rest4294) => {
IC[] _ic4301 = _ic;
return CallT(rgbP_88, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic4301[2012]), V.Undef, s_4299), "stopColor", ref _ic4301[2013]));
}, 1, "", true)), "filter", ref _mc4281[317], GV("Boolean", ref _ic4279[2011])) : Arr());
if (!(Truthy(GetLen(cs_4284)))) {
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc4281[319], Fn((V _arrowThis4309, int _argc4302, V i_4308, V _a4305, V _a4306, V _a4307, V[] _rest4303) => {
MC[] _mc4319 = _mc;
return ((V)((ToNum(InvokeC(cs_4284, "reduce", ref _mc4319[318], Fn((V _arrowThis4318, int _argc4310, V a_4316, V c_4317, V _a4314, V _a4315, V[] _rest4311) => {
return Add(a_4316, GetK(c_4317, i_4308));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(cs_4284)))));
}, 1, "", true)));
}
return Tup.Of((Call(rgbP_88, V.Undef, f_4277) is var _t4320 && Truthy(_t4320) ? _t4320 : Arr(((V)(200D)), ((V)(140D)), ((V)(100D)))));
} catch (System.Exception _ex4321) {
V x_4322 = default;
x_4322 = Caught(_ex4321);
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return default;
}, 1, "rgbOf", false);
hsl_90 = FnTup((V _self4323, int _argc4324, V _a4326, V _a4327, V _a4328, V _a4329, V[] _rest4325) => {
double mx_4337 = 0;
double mn_4338 = 0;
double l_4339 = 0;
double h_4340 = 0;
double s_4341 = 0;
V r_4332 = default;
V g_4334 = default;
V b_4336 = default;
if (_self4323.IsNullish) _self4323 = GlobalV;
{ V _t4330 = ListOf(_a4326);
{ V _t4331 = GetIdx(_t4330, 0D);
r_4332 = _t4331; }
{ V _t4333 = GetIdx(_t4330, 1D);
g_4334 = _t4333; }
{ V _t4335 = GetIdx(_t4330, 2D);
b_4336 = _t4335; }
}
r_4332 = ((V)((ToNum(r_4332) / 255D)));
g_4334 = ((V)((ToNum(g_4334) / 255D)));
b_4336 = ((V)((ToNum(b_4336) / 255D)));
mx_4337 = Max(ToNum(r_4332), ToNum(g_4334), ToNum(b_4336));
mn_4338 = Min(ToNum(r_4332), ToNum(g_4334), ToNum(b_4336));
l_4339 = ((mx_4337 + mn_4338) / 2D);
h_4340 = 0D;
s_4341 = 0D;
if ((mx_4337 != mn_4338)) {
double d_4342 = 0;
d_4342 = (mx_4337 - mn_4338);
s_4341 = ((l_4339 > 0.5) ? (d_4342 / ((2D - mx_4337) - mn_4338)) : (d_4342 / (mx_4337 + mn_4338)));
h_4340 = (SEqN(r_4332, mx_4337) ? (((ToNum(g_4334) - ToNum(b_4336)) / d_4342) + (Lt(g_4334, b_4336) ? 6D : 0D)) : (SEqN(g_4334, mx_4337) ? (((ToNum(b_4336) - ToNum(r_4332)) / d_4342) + 2D) : (((ToNum(r_4332) - ToNum(g_4334)) / d_4342) + 4D)));
h_4340 = (h_4340 / 6D);
}
return new Tup(((V)(h_4340)), ((V)(s_4341)), ((V)(l_4339)));
return default;
}, 1, "hsl", false);
hex_91 = Fn((V _self4343, int _argc4344, V _a4346, V _a4347, V _a4348, V _a4349, V[] _rest4345) => {
MC[] _mc4377 = _mc;
V f_4357 = default;
V h_4352 = default;
V s_4354 = default;
V l_4356 = default;
if (_self4343.IsNullish) _self4343 = GlobalV;
{ V _t4350 = ListOf(_a4346);
{ V _t4351 = GetIdx(_t4350, 0D);
h_4352 = _t4351; }
{ V _t4353 = GetIdx(_t4350, 1D);
s_4354 = _t4353; }
{ V _t4355 = GetIdx(_t4350, 2D);
l_4356 = _t4355; }
}
f_4357 = Fn((V _arrowThis4365, int _argc4358, V n_4364, V _a4361, V _a4362, V _a4363, V[] _rest4359) => {
double k_4366 = 0;
double a_4367 = 0;
k_4366 = (ToNum(Add(n_4364, ((V)((ToNum(h_4352) * 12D))))) % 12D);
a_4367 = (ToNum(s_4354) * Min(ToNum(l_4356), (1D - ToNum(l_4356))));
return ((V)(Round((255D * (ToNum(l_4356) - (a_4367 * Max((-1D), Min((k_4366 - 3D), (9D - k_4366), 1D))))))));
return default;
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(Arr(Call(f_4357, V.Undef, ((V)(0D))), Call(f_4357, V.Undef, ((V)(8D))), Call(f_4357, V.Undef, ((V)(4D)))), "map", ref _mc4377[322], Fn((V _arrowThis4375, int _argc4368, V v_4374, V _a4371, V _a4372, V _a4373, V[] _rest4369) => {
MC[] _mc4376 = _mc;
return InvokeC(InvokeC(v_4374, "toString", ref _mc4376[320], ((V)(16D))), "padStart", ref _mc4376[321], ((V)(2D)), ((V)("0")));
}, 1, "", true)), "join", ref _mc4377[323], ((V)("")))).End()));
return default;
}, 1, "hex", false);
lightSrc_95 = Fn((V _self4378, int _argc4379, V I_4385, V k_4386, V _a4383, V _a4384, V[] _rest4380) => {
MC[] _mc4405 = _mc;
IC[] _ic4388 = _ic;
V E_4387 = default;
if (_self4378.IsNullish) _self4378 = GlobalV;
E_4387 = (GetC(I_4385, "E", ref _ic4388[2014]) is var _t4389 && Truthy(_t4389) ? _t4389 : NewObj(0).V);
if (SEqS(k_4386, "head")) {
return GetC(E_4387, "skull", ref _ic4388[2015]);
}
if (SEqS(k_4386, "body")) {
return GetC(E_4387, "body", ref _ic4388[2016]);
}
if (SEqS(k_4386, "mane")) {
return GetC(E_4387, "mane", ref _ic4388[2017]);
}
if (SEqS(k_4386, "tail")) {
return GetC(E_4387, "tailF", ref _ic4388[2018]);
}
if ((SEqS(k_4386, "armL") || SEqS(k_4386, "armR"))) {
return (GetC(E_4387, "arms", ref _ic4388[2019]) is var _t4390 && !Truthy(_t4390) ? _t4390 : GetIdx(GetC(E_4387, "arms", ref _ic4388[2020]), (SEqS(k_4386, "armL") ? 0D : 1D)));
}
if ((SEqS(k_4386, "footL") || SEqS(k_4386, "footR"))) {
return ((GetC(E_4387, "feet", ref _ic4388[2021]) is var _t4391 && !Truthy(_t4391) ? _t4391 : GetIdx(GetC(E_4387, "feet", ref _ic4388[2022]), (SEqS(k_4386, "footL") ? 0D : 1D))) is var _t4392 && !Truthy(_t4392) ? _t4392 : GetC(GetIdx(GetC(E_4387, "feet", ref _ic4388[2023]), (SEqS(k_4386, "footL") ? 0D : 1D)), "f", ref _ic4388[2024]));
}
if ((SEqS(k_4386, "earL") || SEqS(k_4386, "earR"))) {
V e_4393 = default;
e_4393 = InvokeC((GetC(E_4387, "ears", ref _ic4388[2029]) is var _t4404 && Truthy(_t4404) ? _t4404 : Arr()), "find", ref _mc4405[324], Fn((V _arrowThis4401, int _argc4394, V x_4400, V _a4397, V _a4398, V _a4399, V[] _rest4395) => {
IC[] _ic4402 = _ic;
return (GetC(x_4400, "o", ref _ic4402[2025]) is var _t4403 && !Truthy(_t4403) ? _t4403 : (SEq(GetC(GetC(x_4400, "o", ref _ic4402[2026]), "parentNode", ref _ic4402[2027]), GetK(GetC(I_4385, "pg", ref _ic4402[2028]), k_4386)) ? V.True : V.False));
}, 1, "", true));
return (e_4393 is var _t4406 && !Truthy(_t4406) ? _t4406 : GetC(e_4393, "o", ref _ic4388[2030]));
}
return V.Null;
return default;
}, 2, "lightSrc", false);
applyLook_97 = Fn((V _self4407, int _argc4408, V I_4414, V _a4411, V _a4412, V _a4413, V[] _rest4409) => {
MC[] _mc4422 = _mc;
IC[] _ic4417 = _ic;
V LK_4415 = default;
V L_4416 = default;
if (_self4407.IsNullish) _self4407 = GlobalV;
LK_4415 = (!GetC(I_4414, "lookM", ref _ic4417[2032]).IsNullish ? GetC(I_4414, "lookM", ref _ic4417[2031]) : ((V)(LOOK_87)));
L_4416 = (Truthy(LK_4415) ? Object_assign(NewObj(0).V, (GetC(I_4414, "sceneL", ref _ic4417[2033]) is var _t4418 && Truthy(_t4418) ? _t4418 : LOOK0_85), (GetK(MODES_86, LK_4415) is var _t4419 && Truthy(_t4419) ? _t4419 : NewObj(0).V)) : V.Null);
if (Truthy((L_4416 is var _t4420 && !Truthy(_t4420) ? _t4420 : (SEq(GetC(L_4416, "lineC", ref _ic4417[2034]), V.Null) ? V.True : V.False)))) {
Delete(L_4416, "lineC");
}
if (Truthy(((L_4416 is var _t4421 && !Truthy(_t4421) ? _t4421 : (GetC(L_4416, "face", ref _ic4417[2035]).IsNullish ? V.True : V.False)) is var _t4423 && !Truthy(_t4423) ? _t4423 : InvokeC(FACE_96, "has", ref _mc4422[325], GetC(I_4414, "key", ref _ic4417[2036]))))) {
SetC(L_4416, "face", InvokeC(FACE_96, "get", ref _mc4422[326], GetC(I_4414, "key", ref _ic4417[2037])), ref _ic4417[2038]);
}
SetC(I_4414, "curL", L_4416, ref _ic4417[2039]);
if (Truthy(GetC(I_4414, "root", ref _ic4417[2040]))) {
Call(setLight_104, V.Undef, I_4414, L_4416);
}
SetC(I_4414, "olDirty", ((V)(1D)), ref _ic4417[2041]);
return default;
}, 1, "applyLook", false);
faceLines_98 = Fn((V _self4424, int _argc4425, V I_4431, V L_4432, V _a4429, V _a4430, V[] _rest4426) => {
MC[] _mc4461 = _mc;
IC[] _ic4437 = _ic;
V E_4433 = default;
V fw_4434 = default;
V NS_4435 = default;
V one_4436 = default;
if (_self4424.IsNullish) _self4424 = GlobalV;
E_4433 = (GetC(I_4431, "E", ref _ic4437[2042]) is var _t4438 && Truthy(_t4438) ? _t4438 : NewObj(0).V);
fw_4434 = ((L_4432 is var _t4439 && !Truthy(_t4439) ? _t4439 : GetC(L_4432, "face", ref _ic4437[2043])) is var _t4440 && Truthy(_t4440) ? _t4440 : ((V)(0D)));
NS_4435 = ((V)("http://www.w3.org/2000/svg"));
SetC(I_4431, "faceW", fw_4434, ref _ic4437[2044]);
one_4436 = Fn((V _arrowThis4449, int _argc4441, V e_4447, V w_4448, V _a4445, V _a4446, V[] _rest4442) => {
MC[] _mc4450 = _mc;
if (!(Truthy(e_4447))) {
return default;
}
if (Truthy(fw_4434)) {
InvokeC(e_4447, "setAttribute", ref _mc4450[327], ((V)("stroke")), Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, e_4447)));
InvokeC(e_4447, "setAttribute", ref _mc4450[328], ((V)("stroke-width")), ((V)(H423(ToNum(w_4448)))));
InvokeC(e_4447, "setAttribute", ref _mc4450[329], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4447, "setAttribute", ref _mc4450[330], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4450[332], Fn((V _arrowThis4458, int _argc4451, V a_4457, V _a4454, V _a4455, V _a4456, V[] _rest4452) => {
MC[] _mc4459 = _mc;
return InvokeC(e_4447, "removeAttribute", ref _mc4459[331], a_4457);
}, 1, "", true));
}
return default;
}, 2, "", true);
Call(one_4436, V.Undef, GetC(E_4433, "nose", ref _ic4437[2045]), ((V)((ToNum(fw_4434) * 1.7))));
Call(one_4436, V.Undef, GetC(E_4433, "mopen", ref _ic4437[2046]), ((V)((ToNum(fw_4434) * 1.7))));
if (Truthy(GetC(E_4433, "muzzle", ref _ic4437[2047]))) {
Call(one_4436, V.Undef, GetC(E_4433, "muzzle", ref _ic4437[2048]), ((V)((ToNum(fw_4434) * 1.6))));
if (Truthy(fw_4434)) {
InvokeC(GetC(E_4433, "muzzle", ref _ic4437[2051]), "setAttribute", ref _mc4461[333], ((V)("stroke")), Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, (GetC(E_4433, "skull", ref _ic4437[2049]) is var _t4460 && Truthy(_t4460) ? _t4460 : GetC(E_4433, "muzzle", ref _ic4437[2050])))));
InvokeC(GetC(E_4433, "muzzle", ref _ic4437[2052]), "setAttribute", ref _mc4461[334], ((V)("stroke-opacity")), ((V)("0.5")));
} else {
InvokeC(GetC(E_4433, "muzzle", ref _ic4437[2053]), "removeAttribute", ref _mc4461[335], ((V)("stroke-opacity")));
}
}
if (Truthy(GetC(E_4433, "mouth", ref _ic4437[2054]))) {
if (GetC(I_4431, "mouthW0", ref _ic4437[2055]).IsNullish) {
SetC(I_4431, "mouthW0", (InvokeC(GetC(E_4433, "mouth", ref _ic4437[2056]), "getAttribute", ref _mc4461[336], ((V)("stroke-width"))) is var _t4462 && Truthy(_t4462) ? _t4462 : ((V)("1.2"))), ref _ic4437[2057]);
}
InvokeC(GetC(E_4433, "mouth", ref _ic4437[2061]), "setAttribute", ref _mc4461[337], ((V)("stroke-width")), (Truthy(fw_4434) ? ((V)(H423(Max(ToNum(GetC(I_4431, "mouthW0", ref _ic4437[2058])), (ToNum(GetC(I_4431, "mouthW0", ref _ic4437[2059])) + (ToNum(fw_4434) * 0.55)))))) : GetC(I_4431, "mouthW0", ref _ic4437[2060])));
}
InvokeC((GetC(E_4433, "eyes", ref _ic4437[2075]) is var _t4487 && Truthy(_t4487) ? _t4487 : Arr()), "forEach", ref _mc4461[343], Fn((V _arrowThis4470, int _argc4463, V o_4469, V _a4466, V _a4467, V _a4468, V[] _rest4464) => {
MC[] _mc4473 = _mc;
IC[] _ic4471 = _ic;
if (!(Truthy(GetC(o_4469, "e", ref _ic4471[2062])))) {
return default;
}
if (Truthy(((!(Truthy(GetC(o_4469, "ring", ref _ic4471[2063]))) ? V.True : V.False) is var _t4472 && !Truthy(_t4472) ? _t4472 : fw_4434))) {
SetC(o_4469, "ring", InvokeC(GV("document", ref _ic4471[2064]), "createElementNS", ref _mc4473[338], NS_4435, ((V)("path"))), ref _ic4471[2065]);
InvokeC(Arr(((V)("fill")), ((V)("none")), ((V)("stroke-linecap")), ((V)("round")), ((V)("stroke-linejoin")), ((V)("round")), ((V)("pointer-events")), ((V)("none")), ((V)("data-lt")), ((V)("1"))), "reduce", ref _mc4473[340], Fn((V _arrowThis4484, int _argc4474, V k_4480, V v_4481, V i_4482, V a_4483, V[] _rest4475) => {
MC[] _mc4486 = _mc;
IC[] _ic4485 = _ic;
if (NumTruthy((ToNum(i_4482) % 2D))) {
InvokeC(GetC(o_4469, "ring", ref _ic4485[2066]), "setAttribute", ref _mc4486[339], GetIdx(a_4483, (ToNum(i_4482) - 1D)), v_4481);
}
return k_4480;
return default;
}, 4, "", true), ((V)(0D)));
InvokeC(GetC(o_4469, "e", ref _ic4471[2068]), "before", ref _mc4473[341], GetC(o_4469, "ring", ref _ic4471[2067]));
SetC(o_4469, "ringD", V.Null, ref _ic4471[2069]);
}
if (Truthy(GetC(o_4469, "ring", ref _ic4471[2070]))) {
SetC(GetC(GetC(o_4469, "ring", ref _ic4471[2071]), "style", ref _ic4471[2072]), "display", ((V)((Truthy(fw_4434) ? "" : "none"))), ref _ic4471[2073]);
InvokeC(GetC(o_4469, "ring", ref _ic4471[2074]), "setAttribute", ref _mc4473[342], ((V)("stroke")), ((V)("#1c1024")));
}
return default;
}, 1, "", true));
return default;
}, 2, "faceLines", false);
sqSvgPt_99 = Fn((V _self4488, int _argc4489, V e_4495, V x_4496, V y_4497, V _a4494, V[] _rest4490) => {
MC[] _mc4501 = _mc;
IC[] _ic4500 = _ic;
V s_4498 = default;
V q_4499 = default;
if (_self4488.IsNullish) _self4488 = GlobalV;
s_4498 = GetC(e_4495, "ownerSVGElement", ref _ic4500[2076]);
if ((!(Truthy(s_4498)) || !(Truthy(GetC(s_4498, "createSVGPoint", ref _ic4500[2077]))))) {
return New(GV("DOMPoint", ref _ic4500[2078]), x_4496, y_4497);
}
q_4499 = InvokeC(s_4498, "createSVGPoint", ref _mc4501[344]);
SetC(q_4499, "x", x_4496, ref _ic4500[2079]);
SetC(q_4499, "y", y_4497, ref _ic4500[2080]);
return q_4499;
return default;
}, 3, "sqSvgPt", false);
outlineEls_100 = Fn((V _self4502, int _argc4503, V I_4509, V _a4506, V _a4507, V _a4508, V[] _rest4504) => {
MC[] _mc4534 = _mc;
IC[] _ic4532 = _ic;
V root_4510 = default;
V els_4511 = default;
V info_4512 = default;
V all_4513 = default;
V late_4514 = default;
V tubes_4515 = default;
V filledT_4516 = default;
V rb_4517 = default;
double RA_4518 = 0;
V each_4519 = default;
V RSE_4520 = default;
V PART_4521 = default;
V roleOf_4522 = default;
V footOf_4523 = default;
V BE_4524 = default;
V fillA_4525 = default;
V @out_4526 = default;
V R0_4527 = default;
V rs_4528 = default;
V grp_4529 = default;
double ci_4530 = 0;
V tb_4531 = default;
if (_self4502.IsNullish) _self4502 = GlobalV;
root_4510 = (GetC(I_4509, "root", ref _ic4532[2081]) is var _t4533 && Truthy(_t4533) ? _t4533 : GetC(I_4509, "art", ref _ic4532[2082]));
if (((!(Truthy(root_4510)) || !(Truthy(GetC(root_4510, "getCTM", ref _ic4532[2083])))) || !(Truthy(InvokeC(root_4510, "getCTM", ref _mc4534[345]))))) {
return V.Null;
}
els_4511 = InvokeC(new ArrBuilder().Spread(InvokeC(root_4510, "querySelectorAll", ref _mc4534[347], ((V)("path,ellipse,circle,rect,polygon")))).V, "filter", ref _mc4534[348], Fn((V _arrowThis4542, int _argc4535, V e_4541, V _a4538, V _a4539, V _a4540, V[] _rest4536) => {
MC[] _mc4543 = _mc;
return (!(Truthy(InvokeC(e_4541, "closest", ref _mc4543[346], ((V)("defs,clipPath,mask,pattern,[data-lt],[data-nol]"))))) ? V.True : V.False);
}, 1, "", true));
info_4512 = Arr();
all_4513 = Arr();
late_4514 = Arr();
tubes_4515 = Arr();
filledT_4516 = New(GV("Set", ref _ic4532[2084]));
rb_4517 = InvokeC(root_4510, "getBoundingClientRect", ref _mc4534[349]);
RA_4518 = Max(1D, (ToNum(GetC(rb_4517, "width", ref _ic4532[2085])) * ToNum(GetC(rb_4517, "height", ref _ic4532[2086]))));
each_4519 = Arr();
RSE_4520 = Call(Fn((V _arrowThis4551, int _argc4544, V q_4550, V _a4547, V _a4548, V _a4549, V[] _rest4545) => {
IC[] _ic4552 = _ic;
return (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(q_4550, "a", ref _ic4552[2087])) * ToNum(GetC(q_4550, "d", ref _ic4552[2088]))) - (ToNum(GetC(q_4550, "b", ref _ic4552[2089])) * ToNum(GetC(q_4550, "c", ref _ic4552[2090])))))))) is var _t4553 && Truthy(_t4553) ? _t4553 : ((V)(1D)));
}, 1, "", true), V.Undef, InvokeC(root_4510, "getCTM", ref _mc4534[350]));
PART_4521 = New(GV("Set", ref _ic4532[2091]), Arr(((V)("head")), ((V)("arm")), ((V)("hand")), ((V)("foot")), ((V)("leg")), ((V)("wing")), ((V)("tail")), ((V)("earF")), ((V)("earP")), ((V)("pup"))));
roleOf_4522 = New(GV("Map", ref _ic4532[2092]));
InvokeC((GetC(I_4509, "items", ref _ic4532[2097]) is var _t4566 && Truthy(_t4566) ? _t4566 : Arr()), "forEach", ref _mc4534[354], Fn((V _arrowThis4561, int _argc4554, V q_4560, V _a4557, V _a4558, V _a4559, V[] _rest4555) => {
MC[] _mc4564 = _mc;
IC[] _ic4562 = _ic;
if (Truthy((q_4560 is var _t4563 && !Truthy(_t4563) ? _t4563 : GetC(q_4560, "e", ref _ic4562[2093])))) {
InvokeC(roleOf_4522, "set", ref _mc4564[353], GetC(q_4560, "e", ref _ic4562[2094]), (InvokeC(PART_4521, "has", ref _mc4564[351], GetC(q_4560, "role", ref _ic4562[2095])) is var _t4565 && Truthy(_t4565) ? _t4565 : InvokeC(PART_4521, "has", ref _mc4564[352], GetC(q_4560, "pet", ref _ic4562[2096]))));
}
return default;
}, 1, "", true));
footOf_4523 = New(GV("Map", ref _ic4532[2098]));
BE_4524 = ((!(Truthy(GetC(I_4509, "generic", ref _ic4532[2099]))) ? V.True : V.False) is var _t4567 && !Truthy(_t4567) ? _t4567 : GetC(I_4509, "E", ref _ic4532[2100]));
if (Truthy(BE_4524)) {
InvokeC(InvokeC(Arr(GetC(BE_4524, "skull", ref _ic4532[2104]), GetC(BE_4524, "tailF", ref _ic4532[2105])), "concat", ref _mc4534[357], (GetC(BE_4524, "arms", ref _ic4532[2101]) is var _t4577 && Truthy(_t4577) ? _t4577 : Arr()), InvokeC((GetC(BE_4524, "ears", ref _ic4532[2103]) is var _t4588 && Truthy(_t4588) ? _t4588 : Arr()), "map", ref _mc4534[356], Fn((V _arrowThis4585, int _argc4578, V x_4584, V _a4581, V _a4582, V _a4583, V[] _rest4579) => {
IC[] _ic4586 = _ic;
return (x_4584 is var _t4587 && !Truthy(_t4587) ? _t4587 : GetC(x_4584, "o", ref _ic4586[2102]));
}, 1, "", true))), "forEach", ref _mc4534[358], Fn((V _arrowThis4575, int _argc4568, V e_4574, V _a4571, V _a4572, V _a4573, V[] _rest4569) => {
MC[] _mc4576 = _mc;
if (Truthy(e_4574)) {
InvokeC(roleOf_4522, "set", ref _mc4576[355], e_4574, (true ? V.True : V.False));
}
return default;
}, 1, "", true));
InvokeC((GetC(BE_4524, "feet", ref _ic4532[2109]) is var _t4601 && Truthy(_t4601) ? _t4601 : Arr()), "forEach", ref _mc4534[361], Fn((V _arrowThis4597, int _argc4589, V f_4595, V i_4596, V _a4593, V _a4594, V[] _rest4590) => {
MC[] _mc4600 = _mc;
IC[] _ic4598 = _ic;
if (Truthy((f_4595 is var _t4599 && !Truthy(_t4599) ? _t4599 : GetC(f_4595, "f", ref _ic4598[2106])))) {
InvokeC(roleOf_4522, "set", ref _mc4600[359], GetC(f_4595, "f", ref _ic4598[2107]), (true ? V.True : V.False));
InvokeC(footOf_4523, "set", ref _mc4600[360], GetC(f_4595, "f", ref _ic4598[2108]), ((V)((Truthy(i_4596) ? "footR" : "footL"))));
}
return default;
}, 2, "", true));
if (Truthy(GetC(BE_4524, "collar", ref _ic4532[2110]))) {
InvokeC(roleOf_4522, "set", ref _mc4534[362], GetC(BE_4524, "collar", ref _ic4532[2111]), (true ? V.True : V.False));
}
}
fillA_4525 = Fn((V _arrowThis4610, int _argc4602, V e_4608, V cs_4609, V _a4606, V _a4607, V[] _rest4603) => {
MC[] _mc4615 = _mc;
IC[] _ic4613 = _ic;
double a_4611 = 0;
V m_4612 = default;
a_4611 = ToNum(GetC(cs_4609, "fillOpacity", ref _ic4613[2112]));
m_4612 = InvokeC((GetC(cs_4609, "fill", ref _ic4613[2113]) is var _t4614 && Truthy(_t4614) ? _t4614 : ((V)(""))), "match", ref _mc4615[363], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_4612)) {
V svg_4616 = default;
V g_4617 = default;
V st_4618 = default;
svg_4616 = GetC(e_4608, "ownerSVGElement", ref _ic4613[2114]);
g_4617 = (svg_4616 is var _t4619 && !Truthy(_t4619) ? _t4619 : InvokeC(svg_4616, "querySelector", ref _mc4615[364], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_4612, 1)).S("\"]").End()))));
st_4618 = (Truthy(g_4617) ? new ArrBuilder().Spread(InvokeC(g_4617, "querySelectorAll", ref _mc4615[365], ((V)("stop")))).V : Arr());
if (Truthy(GetLen(st_4618))) {
a_4611 = (a_4611 * (ToNum(InvokeC(st_4618, "reduce", ref _mc4615[366], Fn((V _arrowThis4628, int _argc4620, V t_4626, V x_4627, V _a4624, V _a4625, V[] _rest4621) => {
IC[] _ic4629 = _ic;
return Add(t_4626, ((V)(ToNum(GetC(Call(GV("getComputedStyle", ref _ic4629[2115]), V.Undef, x_4627), "stopOpacity", ref _ic4629[2116])))));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(st_4618))));
}
}
return ((V)(a_4611));
return default;
}, 2, "", true);
InvokeC(els_4511, "forEach", ref _mc4534[387], Fn((V _arrowThis4637, int _argc4630, V e_4636, V _a4633, V _a4634, V _a4635, V[] _rest4631) => {
MC[] _mc4653 = _mc;
IC[] _ic4649 = _ic;
V cs_4638 = default;
double op_4639 = 0;
V cl_4640 = default;
V a_4641 = default;
V hid_4642 = default;
V ctm_4643 = default;
double fa_4644 = 0;
V it_4645 = default;
V olg_4646 = default;
V ss_4647 = default;
V r_4648 = default;
cs_4638 = Call(GV("getComputedStyle", ref _ic4649[2117]), V.Undef, e_4636);
if ((!(Truthy(GetC(cs_4638, "fill", ref _ic4649[2118]))) || SEqS(GetC(cs_4638, "fill", ref _ic4649[2119]), "none"))) {
if (Truthy(((((((SEqS(GetC(e_4636, "tagName", ref _ic4649[2120]), "path") ? V.True : V.False) is var _t4650 && !Truthy(_t4650) ? _t4650 : GetC(cs_4638, "stroke", ref _ic4649[2121])) is var _t4651 && !Truthy(_t4651) ? _t4651 : (!SEqS(GetC(cs_4638, "stroke", ref _ic4649[2122]), "none") ? V.True : V.False)) is var _t4652 && !Truthy(_t4652) ? _t4652 : ((!(Truthy(GetC(cs_4638, "strokeDasharray", ref _ic4649[2123]))) || SEqS(GetC(cs_4638, "strokeDasharray", ref _ic4649[2124]), "none")) ? V.True : V.False)) is var _t4654 && !Truthy(_t4654) ? _t4654 : (!(Truthy(InvokeC(e_4636, "getAttribute", ref _mc4653[367], ((V)("clip-path"))))) ? V.True : V.False)) is var _t4655 && !Truthy(_t4655) ? _t4655 : (!(Truthy(InvokeC(e_4636, "getAttribute", ref _mc4653[368], ((V)("mask"))))) ? V.True : V.False)))) {
PushC(tubes_4515, ref _mc4653[369], e_4636);
}
return default;
}
if (SEqS(GetC(cs_4638, "visibility", ref _ic4649[2125]), "hidden")) {
return default;
}
op_4639 = (SEqS(GetC(cs_4638, "display", ref _ic4649[2127]), "none") ? 0D : ToNum(GetC(cs_4638, "opacity", ref _ic4649[2126])));
cl_4640 = (!(!(Truthy((InvokeC(e_4636, "getAttribute", ref _mc4653[370], ((V)("clip-path"))) is var _t4656 && Truthy(_t4656) ? _t4656 : InvokeC(e_4636, "getAttribute", ref _mc4653[371], ((V)("mask"))))))) ? V.True : V.False);
a_4641 = GetC(e_4636, "parentNode", ref _ic4649[2128]);
hid_4642 = (SEqS(GetC(cs_4638, "display", ref _ic4649[2129]), "none") ? V.True : V.False);
while (Truthy(((a_4641 is var _t4657 && !Truthy(_t4657) ? _t4657 : (!SEq(a_4641, root_4510) ? V.True : V.False)) is var _t4658 && !Truthy(_t4658) ? _t4658 : (SEqN(GetC(a_4641, "nodeType", ref _ic4649[2130]), 1D) ? V.True : V.False)))) {
V s2_4659 = default;
if (Truthy((((InvokeC(a_4641, "getAttribute", ref _mc4653[372], ((V)("clip-path"))) is var _t4660 && Truthy(_t4660) ? _t4660 : InvokeC(a_4641, "getAttribute", ref _mc4653[373], ((V)("mask")))) is var _t4663 && !Truthy(_t4663) ? _t4663 : (!(Truthy(((BE_4524 is var _t4661 && !Truthy(_t4661) ? _t4661 : InvokeC(roleOf_4522, "get", ref _mc4653[374], e_4636)) is var _t4662 && !Truthy(_t4662) ? _t4662 : (SEq(GetC(a_4641, "parentNode", ref _ic4649[2131]), root_4510) ? V.True : V.False)))) ? V.True : V.False)) is var _t4665 && !Truthy(_t4665) ? _t4665 : (!(Truthy((InvokeC(roleOf_4522, "get", ref _mc4653[375], e_4636) is var _t4664 && !Truthy(_t4664) ? _t4664 : InvokeC(a_4641, "hasAttribute", ref _mc4653[376], ((V)("data-olm")))))) ? V.True : V.False)))) {
cl_4640 = (true ? V.True : V.False);
}
s2_4659 = Call(GV("getComputedStyle", ref _ic4649[2132]), V.Undef, a_4641);
if (SEqS(GetC(s2_4659, "display", ref _ic4649[2133]), "none")) {
hid_4642 = (true ? V.True : V.False);
break;
}
op_4639 = (op_4639 * ToNum(GetC(s2_4659, "opacity", ref _ic4649[2134])));
a_4641 = GetC(a_4641, "parentNode", ref _ic4649[2135]);
}
if (Truthy((hid_4642 is var _t4666 && Truthy(_t4666) ? _t4666 : ((op_4639 < 0.5) ? V.True : V.False)))) {
if (!(Truthy(cl_4640))) {
PushC(late_4514, ref _mc4653[377], e_4636);
}
return default;
}
ctm_4643 = InvokeC(e_4636, "getCTM", ref _mc4653[378]);
if (!(Truthy(ctm_4643))) {
return default;
}
fa_4644 = (ToNum(Call(fillA_4525, V.Undef, e_4636, cs_4638)) * op_4639);
it_4645 = Lit(ref _sh[38], _ln[38], e_4636, ctm_4643, InvokeC(ctm_4643, "inverse", ref _mc4653[379]), GetLen(all_4513));
if ((fa_4644 >= 0.35)) {
PushC(all_4513, ref _mc4653[380], it_4645);
}
olg_4646 = ((!(Truthy(cl_4640)) ? V.True : V.False) is var _t4667 && !Truthy(_t4667) ? _t4667 : InvokeC(e_4636, "closest", ref _mc4653[381], ((V)("[data-ol]"))));
if (Truthy((olg_4646 is var _t4668 && !Truthy(_t4668) ? _t4668 : ((fa_4644 >= 0.6) ? V.True : V.False)))) {
PushC(each_4519, ref _mc4653[384], Lit(ref _sh[39], _ln[39], e_4636, (Call(rgbP_88, V.Undef, InvokeC(olg_4646, "getAttribute", ref _mc4653[382], ((V)("data-olc")))) is var _t4669 && Truthy(_t4669) ? _t4669 : Call(rgbOf_89, V.Undef, e_4636)), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(ctm_4643, "a", ref _ic4649[2136])) * ToNum(GetC(ctm_4643, "d", ref _ic4649[2137]))) - (ToNum(GetC(ctm_4643, "b", ref _ic4649[2138])) * ToNum(GetC(ctm_4643, "c", ref _ic4649[2139])))))) / ToNum(RSE_4520)))) is var _t4670 && Truthy(_t4670) ? _t4670 : ((V)(1D))), (true ? V.True : V.False), (((V)(ToNum(InvokeC(olg_4646, "getAttribute", ref _mc4653[383], ((V)("data-ol")))))) is var _t4671 && Truthy(_t4671) ? _t4671 : ((V)(1D)))));
return default;
}
ss_4647 = (((((!(Truthy(cl_4640)) && (fa_4644 >= 0.6)) ? V.True : V.False) is var _t4672 && !Truthy(_t4672) ? _t4672 : GetC(cs_4638, "stroke", ref _ic4649[2140])) is var _t4673 && !Truthy(_t4673) ? _t4673 : (!SEqS(GetC(cs_4638, "stroke", ref _ic4649[2141]), "none") ? V.True : V.False)) is var _t4674 && !Truthy(_t4674) ? _t4674 : (SEq(GetC(cs_4638, "stroke", ref _ic4649[2142]), GetC(cs_4638, "fill", ref _ic4649[2143])) ? V.True : V.False));
if (Truthy(ss_4647)) {
SetC(it_4645, "ss", ((V)(1D)), ref _ic4649[2144]);
}
if (Truthy(((cl_4640 is var _t4675 && Truthy(_t4675) ? _t4675 : ((fa_4644 < 0.6) ? V.True : V.False)) is var _t4678 && Truthy(_t4678) ? _t4678 : ((GetC(cs_4638, "stroke", ref _ic4649[2145]) is var _t4676 && !Truthy(_t4676) ? _t4676 : (!SEqS(GetC(cs_4638, "stroke", ref _ic4649[2146]), "none") ? V.True : V.False)) is var _t4677 && !Truthy(_t4677) ? _t4677 : (!(Truthy(ss_4647)) ? V.True : V.False))))) {
return default;
}
r_4648 = InvokeC(e_4636, "getBoundingClientRect", ref _mc4653[385]);
if (((ToNum(GetC(r_4648, "width", ref _ic4649[2147])) * ToNum(GetC(r_4648, "height", ref _ic4649[2148]))) < (RA_4518 * 0.004))) {
return default;
}
PushC(info_4512, ref _mc4653[386], it_4645);
return default;
}, 1, "", true));
@out_4526 = Arr();
R0_4527 = InvokeC(root_4510, "getCTM", ref _mc4534[388]);
rs_4528 = (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(R0_4527, "a", ref _ic4532[2149])) * ToNum(GetC(R0_4527, "d", ref _ic4532[2150]))) - (ToNum(GetC(R0_4527, "b", ref _ic4532[2151])) * ToNum(GetC(R0_4527, "c", ref _ic4532[2152])))))))) is var _t4679 && Truthy(_t4679) ? _t4679 : ((V)(1D)));
InvokeC(info_4512, "forEach", ref _mc4534[402], Fn((V _arrowThis4688, int _argc4680, V it_4686, V i_4687, V _a4684, V _a4685, V[] _rest4681) => {
MC[] _mc4697 = _mc;
IC[] _ic4696 = _ic;
V len_4689 = default;
V bb_4690 = default;
double N_4691 = 0;
double cov_4692 = 0;
V under_4693 = default;
V bx_4694 = default;
V by_4695 = default;
len_4689 = ((V)(0D));
bb_4690 = V.Null;
try {
len_4689 = InvokeC(GetC(it_4686, "e", ref _ic4696[2153]), "getTotalLength", ref _mc4697[389]);
bb_4690 = InvokeC(GetC(it_4686, "e", ref _ic4696[2154]), "getBBox", ref _mc4697[390]);
} catch (System.Exception _ex4698) {
V x_4699 = default;
x_4699 = Caught(_ex4698);

}
if ((!(Truthy(len_4689)) || !(Truthy(bb_4690)))) {
return default;
}
N_4691 = 28D;
cov_4692 = 0D;
under_4693 = InvokeC(all_4513, "slice", ref _mc4697[391], ((V)(0D)), GetC(it_4686, "idx", ref _ic4696[2155]));
bx_4694 = Add(GetC(bb_4690, "x", ref _ic4696[2156]), ((V)((ToNum(GetC(bb_4690, "width", ref _ic4696[2157])) / 2D))));
by_4695 = Add(GetC(bb_4690, "y", ref _ic4696[2158]), ((V)((ToNum(GetC(bb_4690, "height", ref _ic4696[2159])) / 2D))));
{
double j_4700 = 0;
j_4700 = 0D;
while (true) {
if (!((j_4700 < N_4691))) break;
V p0_4702 = default;
double vx_4703 = 0;
double vy_4704 = 0;
V vl_4705 = default;
double nd_4706 = 0;
V sp_4707 = default;
p0_4702 = InvokeC(GetC(it_4686, "e", ref _ic4696[2160]), "getPointAtLength", ref _mc4697[392], ((V)(((ToNum(len_4689) * (j_4700 + 0.5)) / N_4691))));
vx_4703 = (ToNum(bx_4694) - ToNum(GetC(p0_4702, "x", ref _ic4696[2161])));
vy_4704 = (ToNum(by_4695) - ToNum(GetC(p0_4702, "y", ref _ic4696[2162])));
vl_4705 = (((V)(Hypot(vx_4703, vy_4704))) is var _t4708 && Truthy(_t4708) ? _t4708 : ((V)(1D)));
nd_4706 = Min(1.2, (ToNum(vl_4705) * 0.5));
sp_4707 = InvokeC(New(GV("DOMPoint", ref _ic4696[2166]), Add(GetC(p0_4702, "x", ref _ic4696[2164]), ((V)(((vx_4703 / ToNum(vl_4705)) * nd_4706)))), Add(GetC(p0_4702, "y", ref _ic4696[2165]), ((V)(((vy_4704 / ToNum(vl_4705)) * nd_4706))))), "matrixTransform", ref _mc4697[393], GetC(it_4686, "ctm", ref _ic4696[2163]));
{
double k_4709 = 0;
k_4709 = 0D;
while (true) {
if (!(Lt(((V)(k_4709)), GetLen(under_4693)))) break;
V lp_4711 = default;
if (Truthy(((GetC(it_4686, "ss", ref _ic4696[2167]) is var _t4712 && !Truthy(_t4712) ? _t4712 : GetC(GetIdx(under_4693, k_4709), "ss", ref _ic4696[2168])) is var _t4713 && !Truthy(_t4713) ? _t4713 : (SEq(GetC(GetC(GetIdx(under_4693, k_4709), "e", ref _ic4696[2169]), "parentNode", ref _ic4696[2170]), GetC(GetC(it_4686, "e", ref _ic4696[2171]), "parentNode", ref _ic4696[2172])) ? V.True : V.False)))) {
goto _cont4710;
}
lp_4711 = InvokeC(sp_4707, "matrixTransform", ref _mc4697[394], GetC(GetIdx(under_4693, k_4709), "inv", ref _ic4696[2173]));
if (Truthy(InvokeC(GetC(GetIdx(under_4693, k_4709), "e", ref _ic4696[2177]), "isPointInFill", ref _mc4697[395], Call(sqSvgPt_99, V.Undef, GetC(GetIdx(under_4693, k_4709), "e", ref _ic4696[2174]), GetC(lp_4711, "x", ref _ic4696[2175]), GetC(lp_4711, "y", ref _ic4696[2176]))))) {
cov_4692++;
break;
}
_cont4710: ;
k_4709++;
}
}
j_4700++;
}
}
if (Truthy(GetC(it_4686, "ss", ref _ic4696[2178]))) {
if (Truthy(((((cov_4692 / N_4691) < 0.88) ? V.True : V.False) is var _t4714 && Truthy(_t4714) ? _t4714 : InvokeC(roleOf_4522, "get", ref _mc4697[396], GetC(it_4686, "e", ref _ic4696[2179]))))) {
PushC(tubes_4515, ref _mc4697[397], GetC(it_4686, "e", ref _ic4696[2180]));
InvokeC(filledT_4516, "add", ref _mc4697[398], GetC(it_4686, "e", ref _ic4696[2181]));
}
return default;
}
if (Truthy(((((cov_4692 / N_4691) < 0.88) ? V.True : V.False) is var _t4715 && Truthy(_t4715) ? _t4715 : InvokeC(roleOf_4522, "get", ref _mc4697[399], GetC(it_4686, "e", ref _ic4696[2182]))))) {
PushC(@out_4526, ref _mc4697[401], Lit(ref _sh[40], _ln[40], GetC(it_4686, "e", ref _ic4696[2183]), Call(rgbOf_89, V.Undef, GetC(it_4686, "e", ref _ic4696[2184])), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(GetC(it_4686, "ctm", ref _ic4696[2185]), "a", ref _ic4696[2186])) * ToNum(GetC(GetC(it_4686, "ctm", ref _ic4696[2187]), "d", ref _ic4696[2188]))) - (ToNum(GetC(GetC(it_4686, "ctm", ref _ic4696[2189]), "b", ref _ic4696[2190])) * ToNum(GetC(GetC(it_4686, "ctm", ref _ic4696[2191]), "c", ref _ic4696[2192])))))) / ToNum(rs_4528)))) is var _t4716 && Truthy(_t4716) ? _t4716 : ((V)(1D))), (((cov_4692 / N_4691) >= 0.88) ? V.True : V.False), InvokeC(footOf_4523, "get", ref _mc4697[400], GetC(it_4686, "e", ref _ic4696[2193]))));
}
return default;
}, 2, "", true));
grp_4529 = New(GV("Map", ref _ic4532[2194]));
InvokeC(@out_4526, "forEach", ref _mc4534[410], Fn((V _arrowThis4724, int _argc4717, V o_4723, V _a4720, V _a4721, V _a4722, V[] _rest4718) => {
MC[] _mc4728 = _mc;
IC[] _ic4726 = _ic;
V k_4725 = default;
k_4725 = ((V)(JsStrBuf.Begin().V(((GetC(GetC(o_4723, "e", ref _ic4726[2195]), "parentNode", ref _ic4726[2196]) is var _t4727 && !Truthy(_t4727) ? _t4727 : GetC(GetC(GetC(o_4723, "e", ref _ic4726[2197]), "parentNode", ref _ic4726[2198]), "__olk", ref _ic4726[2199])) is var _t4729 && Truthy(_t4729) ? _t4729 : SetC(GetC(GetC(o_4723, "e", ref _ic4726[2201]), "parentNode", ref _ic4726[2202]), "__olk", InvokeC(GV("Math", ref _ic4726[2200]), "random", ref _mc4728[403]), ref _ic4726[2203]))).S(":").V(InvokeC(InvokeC(GetC(o_4723, "col", ref _ic4726[2204]), "map", ref _mc4728[404], Fn((V _arrowThis4737, int _argc4730, V v_4736, V _a4733, V _a4734, V _a4735, V[] _rest4731) => {
return ((V)(Round((ToNum(v_4736) / 22D))));
}, 1, "", true)), "join", ref _mc4728[405], ((V)(",")))).End()));
PushC((InvokeC(grp_4529, "get", ref _mc4728[406], k_4725) is var _t4738 && Truthy(_t4738) ? _t4738 : InvokeC(InvokeC(grp_4529, "set", ref _mc4728[407], k_4725, Arr()), "get", ref _mc4728[408], k_4725)), ref _mc4728[409], o_4723);
return default;
}, 1, "", true));
ci_4530 = 0D;
InvokeC(grp_4529, "forEach", ref _mc4534[412], Fn((V _arrowThis4746, int _argc4739, V list_4745, V _a4742, V _a4743, V _a4744, V[] _rest4740) => {
MC[] _mc4756 = _mc;
if (GeN(GetLen(list_4745), 5D)) {
ci_4530++;
InvokeC(list_4745, "forEach", ref _mc4756[411], Fn((V _arrowThis4754, int _argc4747, V o_4753, V _a4750, V _a4751, V _a4752, V[] _rest4748) => {
IC[] _ic4755 = _ic;
SetC(o_4753, "cl", ((V)(ci_4530)), ref _ic4755[2205]);
return default;
}, 1, "", true));
}
return default;
}, 1, "", true));
InvokeC(each_4519, "forEach", ref _mc4534[414], Fn((V _arrowThis4764, int _argc4757, V o_4763, V _a4760, V _a4761, V _a4762, V[] _rest4758) => {
MC[] _mc4765 = _mc;
return PushC(@out_4526, ref _mc4765[413], o_4763);
}, 1, "", true));
tb_4531 = InvokeC(tubes_4515, "map", ref _mc4534[417], Fn((V _arrowThis4773, int _argc4766, V e_4772, V _a4769, V _a4770, V _a4771, V[] _rest4767) => {
MC[] _mc4778 = _mc;
IC[] _ic4777 = _ic;
V cs_4774 = default;
V c_4775 = default;
V fl_4776 = default;
cs_4774 = Call(GV("getComputedStyle", ref _ic4777[2206]), V.Undef, e_4772);
c_4775 = InvokeC(e_4772, "getCTM", ref _mc4778[415]);
fl_4776 = InvokeC(filledT_4516, "has", ref _mc4778[416], e_4772);
return Lit(ref _sh[41], _ln[41], e_4772, fl_4776, (((V)(ParseFloat(GetC(cs_4774, "strokeWidth", ref _ic4777[2207])))) is var _t4779 && Truthy(_t4779) ? _t4779 : ((V)((Truthy(fl_4776) ? 0D : 1D)))), (GetC(cs_4774, "strokeLinecap", ref _ic4777[2208]) is var _t4780 && Truthy(_t4780) ? _t4780 : ((V)("round"))), (GetC(cs_4774, "strokeLinejoin", ref _ic4777[2209]) is var _t4781 && Truthy(_t4781) ? _t4781 : ((V)("round"))), (Truthy(fl_4776) ? Call(rgbOf_89, V.Undef, e_4772) : (Call(rgbP_88, V.Undef, GetC(cs_4774, "stroke", ref _ic4777[2210])) is var _t4782 && Truthy(_t4782) ? _t4782 : Arr(((V)(180D)), ((V)(120D)), ((V)(80D))))), (Truthy(c_4775) ? (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(c_4775, "a", ref _ic4777[2211])) * ToNum(GetC(c_4775, "d", ref _ic4777[2212]))) - (ToNum(GetC(c_4775, "b", ref _ic4777[2213])) * ToNum(GetC(c_4775, "c", ref _ic4777[2214])))))) / ToNum(rs_4528)))) is var _t4783 && Truthy(_t4783) ? _t4783 : ((V)(1D))) : ((V)(1D))));
return default;
}, 1, "", true));
return Lit(ref _sh[42], _ln[42], @out_4526, late_4514, tb_4531);
return default;
}, 1, "outlineEls", false);
outline_102 = Fn((V _self4784, int _argc4785, V I_4791, V _a4788, V _a4789, V _a4790, V[] _rest4786) => {
MC[] _mc4837 = _mc;
IC[] _ic4795 = _ic;
V L_4792 = default;
V lw_4793 = default;
V stk_4794 = default;
if (_self4784.IsNullish) _self4784 = GlobalV;
if (Truthy((GetC(I_4791, "generic", ref _ic4795[2215]) is var _t4796 && !Truthy(_t4796) ? _t4796 : (!(Truthy(GetC(I_4791, "ready", ref _ic4795[2216]))) ? V.True : V.False)))) {
return default;
}
if ((!(Truthy(GetC(I_4791, "olEls", ref _ic4795[2217]))) && !(Truthy((GetC(I_4791, "curL", ref _ic4795[2218]) is var _t4797 && !Truthy(_t4797) ? _t4797 : GetC(GetC(I_4791, "curL", ref _ic4795[2219]), "line", ref _ic4795[2220])))))) {
SetC(I_4791, "olDirty", ((V)(0D)), ref _ic4795[2221]);
return default;
}
if (!(Truthy(GetC(I_4791, "olEls", ref _ic4795[2222])))) {
V r_4798 = default;
r_4798 = Call(outlineEls_100, V.Undef, I_4791);
if (!(Truthy(r_4798))) {
return default;
}
SetC(I_4791, "olEls", GetC(r_4798, "out", ref _ic4795[2223]), ref _ic4795[2224]);
SetC(I_4791, "olLate", GetC(r_4798, "late", ref _ic4795[2225]), ref _ic4795[2226]);
SetC(I_4791, "olTubes", GetC(r_4798, "tubes", ref _ic4795[2227]), ref _ic4795[2228]);
SetC(I_4791, "olN", ((V)(0D)), ref _ic4795[2229]);
}
L_4792 = GetC(I_4791, "curL", ref _ic4795[2230]);
lw_4793 = ((L_4792 is var _t4799 && !Truthy(_t4799) ? _t4799 : GetC(L_4792, "line", ref _ic4795[2231])) is var _t4800 && Truthy(_t4800) ? _t4800 : ((V)(0D)));
SetC(I_4791, "olDirty", ((V)(0D)), ref _ic4795[2232]);
if (!(Truthy(GetC(I_4791, "generic", ref _ic4795[2233])))) {
Call(faceLines_98, V.Undef, I_4791, L_4792);
}
InvokeC(GetC(I_4791, "olEls", ref _ic4795[2279]), "forEach", ref _mc4837[447], Fn((V _arrowThis4808, int _argc4801, V o_4807, V _a4804, V _a4805, V _a4806, V[] _rest4802) => {
MC[] _mc4813 = _mc;
IC[] _ic4810 = _ic;
V e_4809 = default;
e_4809 = GetC(o_4807, "e", ref _ic4810[2234]);
if (Truthy(GetC(o_4807, "cl", ref _ic4810[2235]))) {
V g_4811 = default;
g_4811 = GetK((GetC(I_4791, "olCl", ref _ic4810[2236]) is var _t4812 && Truthy(_t4812) ? _t4812 : SetC(I_4791, "olCl", NewObj(0).V, ref _ic4810[2237])), GetC(o_4807, "cl", ref _ic4810[2238]));
if (!(Truthy(g_4811))) {
g_4811 = SetK(GetC(I_4791, "olCl", ref _ic4810[2240]), GetC(o_4807, "cl", ref _ic4810[2241]), InvokeC(GV("document", ref _ic4810[2239]), "createElementNS", ref _mc4813[418], SVGNS_101, ((V)("g"))));
InvokeC(g_4811, "setAttribute", ref _mc4813[419], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4811, "setAttribute", ref _mc4813[420], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4809, "before", ref _mc4813[421], g_4811);
}
if (!(Truthy(GetC(o_4807, "use", ref _ic4810[2242])))) {
if (!(Truthy(GetC(e_4809, "id", ref _ic4810[2243])))) {
SetC(e_4809, "id", ((V)(JsStrBuf.Begin().S("olc").V((GetC(I_4791, "u", ref _ic4810[2244]) is var _t4814 && Truthy(_t4814) ? _t4814 : ((V)("")))).S("_").V(InvokeC(InvokeC(InvokeC(GV("Math", ref _ic4810[2245]), "random", ref _mc4813[422]), "toString", ref _mc4813[423], ((V)(36D))), "slice", ref _mc4813[424], ((V)(2D)), ((V)(8D)))).End())), ref _ic4810[2246]);
}
SetC(o_4807, "use", InvokeC(GV("document", ref _ic4810[2247]), "createElementNS", ref _mc4813[425], SVGNS_101, ((V)("use"))), ref _ic4810[2248]);
InvokeC(GetC(o_4807, "use", ref _ic4810[2250]), "setAttribute", ref _mc4813[426], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(e_4809, "id", ref _ic4810[2249])).End())));
InvokeC(g_4811, "appendChild", ref _mc4813[427], GetC(o_4807, "use", ref _ic4810[2251]));
}
SetC(GetC(g_4811, "style", ref _ic4810[2252]), "display", ((V)((Truthy(lw_4793) ? "" : "none"))), ref _ic4810[2253]);
if (Truthy(lw_4793)) {
InvokeC(g_4811, "setAttribute", ref _mc4813[428], ((V)("stroke")), (GetC(L_4792, "lineC", ref _ic4810[2254]) is var _t4815 && Truthy(_t4815) ? _t4815 : Call(lineOf_92, V.Undef, GetC(o_4807, "col", ref _ic4810[2255]))));
InvokeC(g_4811, "setAttribute", ref _mc4813[429], ((V)("stroke-width")), ((V)(H423(((ToNum(lw_4793) * 2D) / ToNum(GetC(o_4807, "sc", ref _ic4810[2256])))))));
InvokeC(g_4811, "setAttribute", ref _mc4813[430], ((V)("stroke-linejoin")), ((V)("round")));
}
return default;
}
if (Truthy(GetC(o_4807, "ft", ref _ic4810[2257]))) {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4813[432], Fn((V _arrowThis4823, int _argc4816, V a_4822, V _a4819, V _a4820, V _a4821, V[] _rest4817) => {
MC[] _mc4824 = _mc;
return InvokeC(e_4809, "removeAttribute", ref _mc4824[431], a_4822);
}, 1, "", true));
if (!(Truthy(GetC(o_4807, "fo", ref _ic4810[2258])))) {
SetC(o_4807, "fo", InvokeC(GV("document", ref _ic4810[2259]), "createElementNS", ref _mc4813[433], SVGNS_101, ((V)("path"))), ref _ic4810[2260]);
InvokeC(GetC(o_4807, "fo", ref _ic4810[2261]), "setAttribute", ref _mc4813[434], ((V)("fill")), ((V)("none")));
InvokeC(GetC(o_4807, "fo", ref _ic4810[2262]), "setAttribute", ref _mc4813[435], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(GetC(o_4807, "fo", ref _ic4810[2263]), "setAttribute", ref _mc4813[436], ((V)("data-lt")), ((V)(1D)));
InvokeC(GetC(o_4807, "fo", ref _ic4810[2264]), "setAttribute", ref _mc4813[437], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4809, "before", ref _mc4813[438], GetC(o_4807, "fo", ref _ic4810[2265]));
}
SetC(GetC(GetC(o_4807, "fo", ref _ic4810[2266]), "style", ref _ic4810[2267]), "display", ((V)((Truthy(lw_4793) ? "" : "none"))), ref _ic4810[2268]);
SetC(o_4807, "fd", V.Null, ref _ic4810[2269]);
if (Truthy(lw_4793)) {
InvokeC(GetC(o_4807, "fo", ref _ic4810[2272]), "setAttribute", ref _mc4813[439], ((V)("stroke")), (GetC(L_4792, "lineC", ref _ic4810[2270]) is var _t4825 && Truthy(_t4825) ? _t4825 : Call(lineOf_92, V.Undef, GetC(o_4807, "col", ref _ic4810[2271]))));
InvokeC(GetC(o_4807, "fo", ref _ic4810[2274]), "setAttribute", ref _mc4813[440], ((V)("stroke-width")), ((V)(H423(((ToNum(lw_4793) * 2D) / ToNum(GetC(o_4807, "sc", ref _ic4810[2273])))))));
}
return default;
}
if (Truthy(lw_4793)) {
InvokeC(e_4809, "setAttribute", ref _mc4813[441], ((V)("stroke")), (GetC(L_4792, "lineC", ref _ic4810[2275]) is var _t4826 && Truthy(_t4826) ? _t4826 : Call(lineOf_92, V.Undef, GetC(o_4807, "col", ref _ic4810[2276]))));
InvokeC(e_4809, "setAttribute", ref _mc4813[442], ((V)("stroke-width")), ((V)(H423((((ToNum(lw_4793) * 2D) * ToNum((GetC(o_4807, "k", ref _ic4810[2277]) is var _t4827 && Truthy(_t4827) ? _t4827 : ((V)(1D))))) / ToNum(GetC(o_4807, "sc", ref _ic4810[2278])))))));
InvokeC(e_4809, "setAttribute", ref _mc4813[443], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4809, "setAttribute", ref _mc4813[444], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4813[446], Fn((V _arrowThis4835, int _argc4828, V a_4834, V _a4831, V _a4832, V _a4833, V[] _rest4829) => {
MC[] _mc4836 = _mc;
return InvokeC(e_4809, "removeAttribute", ref _mc4836[445], a_4834);
}, 1, "", true));
}
return default;
}, 1, "", true));
if (Truthy(((!(Truthy(GetC(I_4791, "generic", ref _ic4795[2280]))) ? V.True : V.False) is var _t4838 && !Truthy(_t4838) ? _t4838 : GetC(I_4791, "E", ref _ic4795[2281])))) {
InvokeC((GetC(GetC(I_4791, "E", ref _ic4795[2283]), "ears", ref _ic4795[2284]) is var _t4859 && Truthy(_t4859) ? _t4859 : Arr()), "forEach", ref _mc4837[453], Fn((V _arrowThis4846, int _argc4839, V x_4845, V _a4842, V _a4843, V _a4844, V[] _rest4840) => {
MC[] _mc4858 = _mc;
IC[] _ic4856 = _ic;
return InvokeC((GetC(x_4845, "mk", ref _ic4856[2282]) is var _t4857 && Truthy(_t4857) ? _t4857 : Arr()), "forEach", ref _mc4858[452], Fn((V _arrowThis4854, int _argc4847, V m_4853, V _a4850, V _a4851, V _a4852, V[] _rest4848) => {
MC[] _mc4855 = _mc;
if (Truthy(lw_4793)) {
InvokeC(m_4853, "setAttribute", ref _mc4855[448], ((V)("stroke")), ((V)("#000")));
InvokeC(m_4853, "setAttribute", ref _mc4855[449], ((V)("stroke-width")), ((V)(H423((ToNum(lw_4793) * 2D)))));
InvokeC(m_4853, "setAttribute", ref _mc4855[450], ((V)("stroke-linejoin")), ((V)("round")));
} else {
InvokeC(m_4853, "removeAttribute", ref _mc4855[451], ((V)("stroke")));
}
return default;
}, 1, "", true));
}, 1, "", true));
}
stk_4794 = (GetC(I_4791, "olStk", ref _ic4795[2285]) is var _t4860 && Truthy(_t4860) ? _t4860 : SetC(I_4791, "olStk", New(GV("Map", ref _ic4795[2286])), ref _ic4795[2287]));
InvokeC((GetC(I_4791, "olTubes", ref _ic4795[2305]) is var _t4874 && Truthy(_t4874) ? _t4874 : Arr()), "forEach", ref _mc4837[467], Fn((V _arrowThis4868, int _argc4861, V t_4867, V _a4864, V _a4865, V _a4866, V[] _rest4862) => {
MC[] _mc4872 = _mc;
IC[] _ic4871 = _ic;
V par_4869 = default;
V S_4870 = default;
if (!(Truthy(GetC(t_4867, "fl", ref _ic4871[2288])))) {
return default;
}
par_4869 = GetC(GetC(t_4867, "e", ref _ic4871[2289]), "parentNode", ref _ic4871[2290]);
if (!(Truthy(par_4869))) {
return default;
}
S_4870 = InvokeC(stk_4794, "get", ref _mc4872[454], par_4869);
if (!(Truthy(S_4870))) {
V g_4873 = default;
g_4873 = GetC(par_4869, "__olTube", ref _ic4871[2291]);
if ((!(Truthy(g_4873)) || !SEq(GetC(g_4873, "parentNode", ref _ic4871[2292]), par_4869))) {
g_4873 = SetC(par_4869, "__olTube", InvokeC(GV("document", ref _ic4871[2293]), "createElementNS", ref _mc4872[455], SVGNS_101, ((V)("g"))), ref _ic4871[2294]);
InvokeC(g_4873, "setAttribute", ref _mc4872[456], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4873, "setAttribute", ref _mc4872[457], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4873, "setAttribute", ref _mc4872[458], ((V)("fill")), ((V)("none")));
InvokeC(par_4869, "insertBefore", ref _mc4872[459], g_4873, GetC(par_4869, "firstChild", ref _ic4871[2295]));
}
S_4870 = Lit(ref _sh[43], _ln[43], par_4869, Arr(), InvokeC(GV("document", ref _ic4871[2296]), "createElementNS", ref _mc4872[460], SVGNS_101, ((V)("path"))));
InvokeC(GetC(S_4870, "p", ref _ic4871[2297]), "setAttribute", ref _mc4872[461], ((V)("stroke-linecap")), ((V)("round")));
InvokeC(GetC(S_4870, "p", ref _ic4871[2298]), "setAttribute", ref _mc4872[462], ((V)("stroke-linejoin")), ((V)("round")));
SetC(GetC(GetC(S_4870, "p", ref _ic4871[2299]), "style", ref _ic4871[2300]), "display", ((V)("none")), ref _ic4871[2301]);
InvokeC(g_4873, "appendChild", ref _mc4872[463], GetC(S_4870, "p", ref _ic4871[2302]));
InvokeC(stk_4794, "set", ref _mc4872[464], par_4869, S_4870);
}
if (LtN(InvokeC(GetC(S_4870, "ts", ref _ic4871[2303]), "indexOf", ref _mc4872[465], t_4867), 0D)) {
PushC(GetC(S_4870, "ts", ref _ic4871[2304]), ref _mc4872[466], t_4867);
}
return default;
}, 1, "", true));
InvokeC(stk_4794, "forEach", ref _mc4837[469], Fn((V _arrowThis4882, int _argc4875, V S_4881, V _a4878, V _a4879, V _a4880, V[] _rest4876) => {
MC[] _mc4886 = _mc;
IC[] _ic4883 = _ic;
InvokeC(GetC(S_4881, "p", ref _ic4883[2309]), "setAttribute", ref _mc4886[468], ((V)("stroke")), ((L_4792 is var _t4884 && !Truthy(_t4884) ? _t4884 : GetC(L_4792, "lineC", ref _ic4883[2306])) is var _t4885 && Truthy(_t4885) ? _t4885 : Call(lineOf_92, V.Undef, GetC(GetI(GetC(S_4881, "ts", ref _ic4883[2307]), 0), "col", ref _ic4883[2308]))));
SetC(S_4881, "d", SetC(S_4881, "w", SetC(S_4881, "o", SetC(S_4881, "tr", V.Undef, ref _ic4883[2310]), ref _ic4883[2311]), ref _ic4883[2312]), ref _ic4883[2313]);
if (!(Truthy(lw_4793))) {
SetC(GetC(GetC(S_4881, "p", ref _ic4883[2314]), "style", ref _ic4883[2315]), "display", ((V)("none")), ref _ic4883[2316]);
}
return default;
}, 1, "", true));
InvokeC((GetC(I_4791, "olTubes", ref _ic4795[2347]) is var _t4902 && Truthy(_t4902) ? _t4902 : Arr()), "forEach", ref _mc4837[480], Fn((V _arrowThis4894, int _argc4887, V t_4893, V _a4890, V _a4891, V _a4892, V[] _rest4888) => {
MC[] _mc4899 = _mc;
IC[] _ic4896 = _ic;
V par_4895 = default;
par_4895 = GetC(GetC(t_4893, "e", ref _ic4896[2317]), "parentNode", ref _ic4896[2318]);
if (Truthy(((!(Truthy(par_4895)) ? V.True : V.False) is var _t4897 && Truthy(_t4897) ? _t4897 : GetC(t_4893, "fl", ref _ic4896[2319])))) {
return default;
}
if (!(Truthy(GetC(t_4893, "p", ref _ic4896[2320])))) {
V g_4898 = default;
g_4898 = GetC(par_4895, "__olTube", ref _ic4896[2321]);
if ((!(Truthy(g_4898)) || !SEq(GetC(g_4898, "parentNode", ref _ic4896[2322]), par_4895))) {
g_4898 = SetC(par_4895, "__olTube", InvokeC(GV("document", ref _ic4896[2323]), "createElementNS", ref _mc4899[470], SVGNS_101, ((V)("g"))), ref _ic4896[2324]);
InvokeC(g_4898, "setAttribute", ref _mc4899[471], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4898, "setAttribute", ref _mc4899[472], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4898, "setAttribute", ref _mc4899[473], ((V)("fill")), ((V)("none")));
InvokeC(par_4895, "insertBefore", ref _mc4899[474], g_4898, GetC(par_4895, "firstChild", ref _ic4896[2325]));
}
SetC(t_4893, "p", InvokeC(GV("document", ref _ic4896[2326]), "createElementNS", ref _mc4899[475], SVGNS_101, ((V)("path"))), ref _ic4896[2327]);
InvokeC(GetC(t_4893, "p", ref _ic4896[2329]), "setAttribute", ref _mc4899[476], ((V)("stroke-linecap")), GetC(t_4893, "cap", ref _ic4896[2328]));
InvokeC(GetC(t_4893, "p", ref _ic4896[2331]), "setAttribute", ref _mc4899[477], ((V)("stroke-linejoin")), GetC(t_4893, "join", ref _ic4896[2330]));
SetC(GetC(GetC(t_4893, "p", ref _ic4896[2332]), "style", ref _ic4896[2333]), "display", ((V)("none")), ref _ic4896[2334]);
InvokeC(g_4898, "appendChild", ref _mc4899[478], GetC(t_4893, "p", ref _ic4896[2335]));
SetC(t_4893, "d", SetC(t_4893, "w", SetC(t_4893, "o", SetC(t_4893, "tr", V.Null, ref _ic4896[2336]), ref _ic4896[2337]), ref _ic4896[2338]), ref _ic4896[2339]);
}
InvokeC(GetC(t_4893, "p", ref _ic4896[2342]), "setAttribute", ref _mc4899[479], ((V)("stroke")), ((L_4792 is var _t4900 && !Truthy(_t4900) ? _t4900 : GetC(L_4792, "lineC", ref _ic4896[2340])) is var _t4901 && Truthy(_t4901) ? _t4901 : Call(lineOf_92, V.Undef, GetC(t_4893, "col", ref _ic4896[2341]))));
SetC(t_4893, "w", V.Null, ref _ic4896[2343]);
if (!(Truthy(lw_4793))) {
SetC(GetC(GetC(t_4893, "p", ref _ic4896[2344]), "style", ref _ic4896[2345]), "display", ((V)("none")), ref _ic4896[2346]);
}
return default;
}, 1, "", true));
return default;
}, 1, "outline", false);
outlineTick_103 = Fn((V _self4903, int _argc4904, V I_4910, V _a4907, V _a4908, V _a4909, V[] _rest4905) => {
MC[] _mc4938 = _mc;
IC[] _ic4913 = _ic;
V L_4911 = default;
V lw_4912 = default;
if (_self4903.IsNullish) _self4903 = GlobalV;
L_4911 = GetC(I_4910, "curL", ref _ic4913[2348]);
lw_4912 = ((L_4911 is var _t4914 && !Truthy(_t4914) ? _t4914 : GetC(L_4911, "line", ref _ic4913[2349])) is var _t4915 && Truthy(_t4915) ? _t4915 : ((V)(0D)));
if ((!(Truthy(lw_4912)) || !(Truthy(GetC(I_4910, "olEls", ref _ic4913[2350]))))) {
return default;
}
if (!(Truthy(GetC(I_4910, "generic", ref _ic4913[2351])))) {
V pb_4916 = default;
pb_4916 = GetC(GetC(I_4910, "pg", ref _ic4913[2352]), "body", ref _ic4913[2353]);
InvokeC(GetC(I_4910, "olEls", ref _ic4913[2395]), "forEach", ref _mc4938[495], Fn((V _arrowThis4924, int _argc4917, V o_4923, V _a4920, V _a4921, V _a4922, V[] _rest4918) => {
MC[] _mc4931 = _mc;
IC[] _ic4929 = _ic;
V e_4925 = default;
V pf_4926 = default;
V vis_4927 = default;
V d_4928 = default;
if (!(Truthy(GetC(o_4923, "fo", ref _ic4929[2354])))) {
return default;
}
e_4925 = GetC(o_4923, "e", ref _ic4929[2355]);
pf_4926 = GetK(GetC(I_4910, "pg", ref _ic4929[2356]), GetC(o_4923, "ft", ref _ic4929[2357]));
vis_4927 = ((GetC(e_4925, "isConnected", ref _ic4929[2358]) is var _t4930 && !Truthy(_t4930) ? _t4930 : (!SEqS(GetC(GetC(e_4925, "style", ref _ic4929[2359]), "display", ref _ic4929[2360]), "none") ? V.True : V.False)) is var _t4932 && !Truthy(_t4932) ? _t4932 : (!SEqS(InvokeC(e_4925, "getAttribute", ref _mc4931[481], ((V)("opacity"))), "0") ? V.True : V.False));
if (!(Truthy(vis_4927))) {
if (!SEqS(GetC(GetC(GetC(o_4923, "fo", ref _ic4929[2361]), "style", ref _ic4929[2362]), "display", ref _ic4929[2363]), "none")) {
SetC(GetC(GetC(o_4923, "fo", ref _ic4929[2364]), "style", ref _ic4929[2365]), "display", ((V)("none")), ref _ic4929[2366]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(o_4923, "fo", ref _ic4929[2367]), "style", ref _ic4929[2368]), "display", ref _ic4929[2369]), "none")) {
SetC(GetC(GetC(o_4923, "fo", ref _ic4929[2370]), "style", ref _ic4929[2371]), "display", ((V)("")), ref _ic4929[2372]);
}
if (Truthy(((pb_4916 is var _t4933 && !Truthy(_t4933) ? _t4933 : pf_4926) is var _t4934 && !Truthy(_t4934) ? _t4934 : ((V)(((double)(ToInt32(ToNum(InvokeC(pb_4916, "compareDocumentPosition", ref _mc4931[482], pf_4926))) & ToInt32(4D)))))))) {
V g_4935 = default;
V po_4936 = default;
g_4935 = GetC(I_4910, "olFootG", ref _ic4929[2373]);
if ((!(Truthy(g_4935)) || !SEq(GetC(g_4935, "parentNode", ref _ic4929[2374]), pb_4916))) {
g_4935 = SetC(I_4910, "olFootG", InvokeC(GV("document", ref _ic4929[2375]), "createElementNS", ref _mc4931[483], SVGNS_101, ((V)("g"))), ref _ic4929[2376]);
InvokeC(g_4935, "setAttribute", ref _mc4931[484], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4935, "setAttribute", ref _mc4931[485], ((V)("pointer-events")), ((V)("none")));
}
if (!SEq(GetC(pb_4916, "firstChild", ref _ic4929[2377]), g_4935)) {
InvokeC(pb_4916, "insertBefore", ref _mc4931[486], g_4935, GetC(pb_4916, "firstChild", ref _ic4929[2378]));
}
if (!SEq(GetC(GetC(o_4923, "fo", ref _ic4929[2379]), "parentNode", ref _ic4929[2380]), g_4935)) {
InvokeC(g_4935, "appendChild", ref _mc4931[487], GetC(o_4923, "fo", ref _ic4929[2381]));
}
po_4936 = InvokeC(pf_4926, "getAttribute", ref _mc4931[488], ((V)("opacity")));
if (!SEq(GetC(o_4923, "po", ref _ic4929[2382]), po_4936)) {
SetC(o_4923, "po", po_4936, ref _ic4929[2383]);
if (po_4936.IsNullish) {
InvokeC(GetC(o_4923, "fo", ref _ic4929[2384]), "removeAttribute", ref _mc4931[489], ((V)("opacity")));
} else {
InvokeC(GetC(o_4923, "fo", ref _ic4929[2385]), "setAttribute", ref _mc4931[490], ((V)("opacity")), po_4936);
}
}
} else {
if (!SEq(GetC(GetC(o_4923, "fo", ref _ic4929[2386]), "nextSibling", ref _ic4929[2387]), e_4925)) {
InvokeC(e_4925, "before", ref _mc4931[491], GetC(o_4923, "fo", ref _ic4929[2388]));
}
if (!GetC(o_4923, "po", ref _ic4929[2389]).IsNullish) {
SetC(o_4923, "po", V.Null, ref _ic4929[2390]);
InvokeC(GetC(o_4923, "fo", ref _ic4929[2391]), "removeAttribute", ref _mc4931[492], ((V)("opacity")));
}
}
d_4928 = (InvokeC(e_4925, "getAttribute", ref _mc4931[493], ((V)("d"))) is var _t4937 && Truthy(_t4937) ? _t4937 : ((V)("")));
if (!SEq(GetC(o_4923, "fd", ref _ic4929[2392]), d_4928)) {
SetC(o_4923, "fd", d_4928, ref _ic4929[2393]);
InvokeC(GetC(o_4923, "fo", ref _ic4929[2394]), "setAttribute", ref _mc4931[494], ((V)("d")), d_4928);
}
return default;
}, 1, "", true));
}
if (Truthy(GetC(I_4910, "olStk", ref _ic4913[2396]))) {
InvokeC(GetC(I_4910, "olStk", ref _ic4913[2439]), "forEach", ref _mc4938[508], Fn((V _arrowThis4946, int _argc4939, V S_4945, V _a4942, V _a4943, V _a4944, V[] _rest4940) => {
MC[] _mc4961 = _mc;
IC[] _ic4954 = _ic;
JsStrBuf d_4947 = null;
V w_4948 = default;
V o_4949 = default;
V tr_4950 = default;
double f_4951 = 0;
V g_4952 = default;
d_4947 = JsStrBuf.Local("");
w_4948 = ((V)(0D));
o_4949 = V.Null;
tr_4950 = V.Null;
f_4951 = 1D;
{
foreach (V _k4953 in new JsIter(GetC(S_4945, "ts", ref _ic4954[2397]))) {
V t_4955 = default;
t_4955 = _k4953;
V e_4956 = default;
V op_4957 = default;
V dd_4958 = default;
V swA_4959 = default;
V sw_4960 = default;
e_4956 = GetC(t_4955, "e", ref _ic4954[2398]);
if (((!(Truthy(GetC(e_4956, "isConnected", ref _ic4954[2399]))) || !SEq(GetC(e_4956, "parentNode", ref _ic4954[2400]), GetC(S_4945, "par", ref _ic4954[2401]))) || SEqS(GetC(GetC(e_4956, "style", ref _ic4954[2402]), "display", ref _ic4954[2403]), "none"))) {
continue;
}
op_4957 = InvokeC(e_4956, "getAttribute", ref _mc4961[496], ((V)("opacity")));
dd_4958 = (InvokeC(e_4956, "getAttribute", ref _mc4961[497], ((V)("data-old"))) is var _t4962 && Truthy(_t4962) ? _t4962 : InvokeC(e_4956, "getAttribute", ref _mc4961[498], ((V)("d"))));
if ((SEqS(op_4957, "0") || !(Truthy(dd_4958)))) {
continue;
}
d_4947.V(dd_4958).S(" ");
swA_4959 = InvokeC(e_4956, "getAttribute", ref _mc4961[499], ((V)("stroke-width")));
sw_4960 = Add((!swA_4959.IsNullish ? ((V)(ParseFloat(swA_4959))) : GetC(t_4955, "sw0", ref _ic4954[2404])), ((V)(((2D * ToNum(lw_4912)) / ToNum(GetC(t_4955, "sc", ref _ic4954[2405]))))));
if (Gt(sw_4960, w_4948)) {
w_4948 = sw_4960;
}
if (NumTruthy(f_4951)) {
f_4951 = 0D;
o_4949 = op_4957;
tr_4950 = InvokeC(e_4956, "getAttribute", ref _mc4961[500], ((V)("transform")));
}
}
}
if (!(((d_4947.Str).Length != 0))) {
if (!SEqS(GetC(GetC(GetC(S_4945, "p", ref _ic4954[2406]), "style", ref _ic4954[2407]), "display", ref _ic4954[2408]), "none")) {
SetC(GetC(GetC(S_4945, "p", ref _ic4954[2409]), "style", ref _ic4954[2410]), "display", ((V)("none")), ref _ic4954[2411]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(S_4945, "p", ref _ic4954[2412]), "style", ref _ic4954[2413]), "display", ref _ic4954[2414]), "none")) {
SetC(GetC(GetC(S_4945, "p", ref _ic4954[2415]), "style", ref _ic4954[2416]), "display", ((V)("")), ref _ic4954[2417]);
}
g_4952 = GetC(GetC(S_4945, "p", ref _ic4954[2418]), "parentNode", ref _ic4954[2419]);
if (Truthy((g_4952 is var _t4963 && !Truthy(_t4963) ? _t4963 : (!SEq(GetC(GetC(S_4945, "par", ref _ic4954[2420]), "firstChild", ref _ic4954[2421]), g_4952) ? V.True : V.False)))) {
InvokeC(GetC(S_4945, "par", ref _ic4954[2424]), "insertBefore", ref _mc4961[501], g_4952, GetC(GetC(S_4945, "par", ref _ic4954[2422]), "firstChild", ref _ic4954[2423]));
}
if (!SEqS(GetC(S_4945, "d", ref _ic4954[2425]), d_4947.Str)) {
SetC(S_4945, "d", ((V)(d_4947.Str)), ref _ic4954[2426]);
InvokeC(GetC(S_4945, "p", ref _ic4954[2427]), "setAttribute", ref _mc4961[502], ((V)("d")), ((V)(d_4947.Str)));
}
w_4948 = ((V)(H423(ToNum(w_4948))));
if (!SEq(GetC(S_4945, "w", ref _ic4954[2428]), w_4948)) {
SetC(S_4945, "w", w_4948, ref _ic4954[2429]);
InvokeC(GetC(S_4945, "p", ref _ic4954[2430]), "setAttribute", ref _mc4961[503], ((V)("stroke-width")), w_4948);
}
if (!SEq(GetC(S_4945, "o", ref _ic4954[2431]), o_4949)) {
SetC(S_4945, "o", o_4949, ref _ic4954[2432]);
if (o_4949.IsNullish) {
InvokeC(GetC(S_4945, "p", ref _ic4954[2433]), "removeAttribute", ref _mc4961[504], ((V)("opacity")));
} else {
InvokeC(GetC(S_4945, "p", ref _ic4954[2434]), "setAttribute", ref _mc4961[505], ((V)("opacity")), o_4949);
}
}
if (!SEq(GetC(S_4945, "tr", ref _ic4954[2435]), tr_4950)) {
SetC(S_4945, "tr", tr_4950, ref _ic4954[2436]);
if (tr_4950.IsNullish) {
InvokeC(GetC(S_4945, "p", ref _ic4954[2437]), "removeAttribute", ref _mc4961[506], ((V)("transform")));
} else {
InvokeC(GetC(S_4945, "p", ref _ic4954[2438]), "setAttribute", ref _mc4961[507], ((V)("transform")), tr_4950);
}
}
return default;
}, 1, "", true));
}
InvokeC((GetC(I_4910, "olTubes", ref _ic4913[2498]) is var _t4988 && Truthy(_t4988) ? _t4988 : Arr()), "forEach", ref _mc4938[529], Fn((V _arrowThis4971, int _argc4964, V t_4970, V _a4967, V _a4968, V _a4969, V[] _rest4965) => {
MC[] _mc4981 = _mc;
IC[] _ic4980 = _ic;
V e_4972 = default;
V swA_4973 = default;
V sw_4974 = default;
V op_4975 = default;
V par_4976 = default;
V d_4977 = default;
double w_4978 = 0;
V tr_4979 = default;
if (!(Truthy(GetC(t_4970, "p", ref _ic4980[2440])))) {
return default;
}
e_4972 = GetC(t_4970, "e", ref _ic4980[2441]);
swA_4973 = InvokeC(e_4972, "getAttribute", ref _mc4981[509], ((V)("stroke-width")));
sw_4974 = (!swA_4973.IsNullish ? ((V)(ParseFloat(swA_4973))) : GetC(t_4970, "sw0", ref _ic4980[2442]));
op_4975 = InvokeC(e_4972, "getAttribute", ref _mc4981[510], ((V)("opacity")));
if ((((SEqS(GetC(GetC(e_4972, "style", ref _ic4980[2443]), "display", ref _ic4980[2444]), "none") || SEqS(op_4975, "0")) || !(Truthy((GetC(t_4970, "fl", ref _ic4980[2445]) is var _t4982 && Truthy(_t4982) ? _t4982 : (GeN(sw_4974, 3D) ? V.True : V.False))))) || !(Truthy(GetC(e_4972, "isConnected", ref _ic4980[2446]))))) {
if (!SEqS(GetC(GetC(GetC(t_4970, "p", ref _ic4980[2447]), "style", ref _ic4980[2448]), "display", ref _ic4980[2449]), "none")) {
SetC(GetC(GetC(t_4970, "p", ref _ic4980[2450]), "style", ref _ic4980[2451]), "display", ((V)("none")), ref _ic4980[2452]);
}
return default;
}
par_4976 = GetC(e_4972, "parentNode", ref _ic4980[2453]);
if (Truthy((GetC(GetC(t_4970, "p", ref _ic4980[2454]), "parentNode", ref _ic4980[2455]) is var _t4983 && !Truthy(_t4983) ? _t4983 : (!SEq(GetC(GetC(GetC(t_4970, "p", ref _ic4980[2456]), "parentNode", ref _ic4980[2457]), "parentNode", ref _ic4980[2458]), par_4976) ? V.True : V.False)))) {
V g_4984 = default;
g_4984 = GetC(par_4976, "__olTube", ref _ic4980[2459]);
if ((!(Truthy(g_4984)) || !SEq(GetC(g_4984, "parentNode", ref _ic4980[2460]), par_4976))) {
g_4984 = SetC(par_4976, "__olTube", InvokeC(GV("document", ref _ic4980[2461]), "createElementNS", ref _mc4981[511], SVGNS_101, ((V)("g"))), ref _ic4980[2462]);
InvokeC(g_4984, "setAttribute", ref _mc4981[512], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4984, "setAttribute", ref _mc4981[513], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4984, "setAttribute", ref _mc4981[514], ((V)("fill")), ((V)("none")));
InvokeC(par_4976, "insertBefore", ref _mc4981[515], g_4984, GetC(par_4976, "firstChild", ref _ic4980[2463]));
}
InvokeC(g_4984, "appendChild", ref _mc4981[516], GetC(t_4970, "p", ref _ic4980[2464]));
} else {
if (Truthy(((!SEq(GetC(par_4976, "firstChild", ref _ic4980[2465]), GetC(GetC(t_4970, "p", ref _ic4980[2466]), "parentNode", ref _ic4980[2467])) ? V.True : V.False) is var _t4985 && !Truthy(_t4985) ? _t4985 : GetC(GetC(t_4970, "p", ref _ic4980[2468]), "parentNode", ref _ic4980[2469])))) {
InvokeC(par_4976, "insertBefore", ref _mc4981[517], GetC(GetC(t_4970, "p", ref _ic4980[2470]), "parentNode", ref _ic4980[2471]), GetC(par_4976, "firstChild", ref _ic4980[2472]));
}
}
if (SEqS(GetC(GetC(GetC(t_4970, "p", ref _ic4980[2473]), "style", ref _ic4980[2474]), "display", ref _ic4980[2475]), "none")) {
SetC(GetC(GetC(t_4970, "p", ref _ic4980[2476]), "style", ref _ic4980[2477]), "display", ((V)("")), ref _ic4980[2478]);
}
if (!SEq(GetC(t_4970, "op", ref _ic4980[2479]), op_4975)) {
SetC(t_4970, "op", op_4975, ref _ic4980[2480]);
if (op_4975.IsNullish) {
InvokeC(GetC(t_4970, "p", ref _ic4980[2481]), "removeAttribute", ref _mc4981[518], ((V)("opacity")));
} else {
InvokeC(GetC(t_4970, "p", ref _ic4980[2482]), "setAttribute", ref _mc4981[519], ((V)("opacity")), op_4975);
}
}
d_4977 = ((InvokeC(e_4972, "getAttribute", ref _mc4981[520], ((V)("data-old"))) is var _t4986 && Truthy(_t4986) ? _t4986 : InvokeC(e_4972, "getAttribute", ref _mc4981[521], ((V)("d")))) is var _t4987 && Truthy(_t4987) ? _t4987 : ((V)("")));
if (!SEq(GetC(t_4970, "d", ref _ic4980[2483]), d_4977)) {
SetC(t_4970, "d", d_4977, ref _ic4980[2484]);
InvokeC(GetC(t_4970, "p", ref _ic4980[2485]), "setAttribute", ref _mc4981[522], ((V)("d")), d_4977);
}
w_4978 = H423(ToNum(Add(sw_4974, ((V)(((2D * ToNum(lw_4912)) / ToNum(GetC(t_4970, "sc", ref _ic4980[2486]))))))));
if (!SEqN(GetC(t_4970, "w", ref _ic4980[2487]), w_4978)) {
SetC(t_4970, "w", ((V)(w_4978)), ref _ic4980[2488]);
InvokeC(GetC(t_4970, "p", ref _ic4980[2489]), "setAttribute", ref _mc4981[523], ((V)("stroke-width")), ((V)(w_4978)));
}
if (!SEq(GetC(t_4970, "o", ref _ic4980[2490]), op_4975)) {
SetC(t_4970, "o", op_4975, ref _ic4980[2491]);
if (op_4975.IsNullish) {
InvokeC(GetC(t_4970, "p", ref _ic4980[2492]), "removeAttribute", ref _mc4981[524], ((V)("opacity")));
} else {
InvokeC(GetC(t_4970, "p", ref _ic4980[2493]), "setAttribute", ref _mc4981[525], ((V)("opacity")), op_4975);
}
}
tr_4979 = InvokeC(e_4972, "getAttribute", ref _mc4981[526], ((V)("transform")));
if (!SEq(GetC(t_4970, "tr", ref _ic4980[2494]), tr_4979)) {
SetC(t_4970, "tr", tr_4979, ref _ic4980[2495]);
if (tr_4979.IsNullish) {
InvokeC(GetC(t_4970, "p", ref _ic4980[2496]), "removeAttribute", ref _mc4981[527], ((V)("transform")));
} else {
InvokeC(GetC(t_4970, "p", ref _ic4980[2497]), "setAttribute", ref _mc4981[528], ((V)("transform")), tr_4979);
}
}
return default;
}, 1, "", true));
if (Truthy(((GetC(I_4910, "olLate", ref _ic4913[2499]) is var _t4989 && !Truthy(_t4989) ? _t4989 : GetLen(GetC(I_4910, "olLate", ref _ic4913[2500]))) is var _t4990 && !Truthy(_t4990) ? _t4990 : (((IncM(I_4910, "olN", 1D, true) % 20D) == 0D) ? V.True : V.False)))) {
V root_4991 = default;
V seen_4992 = default;
root_4991 = (GetC(I_4910, "root", ref _ic4913[2501]) is var _t4993 && Truthy(_t4993) ? _t4993 : GetC(I_4910, "art", ref _ic4913[2502]));
seen_4992 = InvokeC(GetC(I_4910, "olLate", ref _ic4913[2509]), "some", ref _mc4938[530], Fn((V _arrowThis5001, int _argc4994, V e_5000, V _a4997, V _a4998, V _a4999, V[] _rest4995) => {
IC[] _ic5004 = _ic;
V a_5002 = default;
double op_5003 = 0;
if (!(Truthy(GetC(e_5000, "isConnected", ref _ic5004[2503])))) {
return (false ? V.True : V.False);
}
a_5002 = e_5000;
op_5003 = 1D;
while (Truthy(((a_5002 is var _t5005 && !Truthy(_t5005) ? _t5005 : (!SEq(a_5002, root_4991) ? V.True : V.False)) is var _t5006 && !Truthy(_t5006) ? _t5006 : (SEqN(GetC(a_5002, "nodeType", ref _ic5004[2504]), 1D) ? V.True : V.False)))) {
V s2_5007 = default;
s2_5007 = Call(GV("getComputedStyle", ref _ic5004[2505]), V.Undef, a_5002);
if (SEqS(GetC(s2_5007, "display", ref _ic5004[2506]), "none")) {
return (false ? V.True : V.False);
}
op_5003 = (op_5003 * ToNum(GetC(s2_5007, "opacity", ref _ic5004[2507])));
a_5002 = GetC(a_5002, "parentNode", ref _ic5004[2508]);
}
return ((op_5003 >= 0.6) ? V.True : V.False);
return default;
}, 1, "", true));
if (Truthy(seen_4992)) {
V r_5008 = default;
r_5008 = Call(outlineEls_100, V.Undef, I_4910);
if (Truthy(r_5008)) {
V have_5009 = default;
V tb_5010 = default;
have_5009 = New(GV("Set", ref _ic4913[2512]), InvokeC(GetC(I_4910, "olEls", ref _ic4913[2511]), "map", ref _mc4938[531], Fn((V _arrowThis5018, int _argc5011, V o_5017, V _a5014, V _a5015, V _a5016, V[] _rest5012) => {
IC[] _ic5019 = _ic;
return GetC(o_5017, "e", ref _ic5019[2510]);
}, 1, "", true)));
tb_5010 = New(GV("Set", ref _ic4913[2515]), InvokeC((GetC(I_4910, "olTubes", ref _ic4913[2514]) is var _t5029 && Truthy(_t5029) ? _t5029 : Arr()), "map", ref _mc4938[532], Fn((V _arrowThis5027, int _argc5020, V t_5026, V _a5023, V _a5024, V _a5025, V[] _rest5021) => {
IC[] _ic5028 = _ic;
return GetC(t_5026, "e", ref _ic5028[2513]);
}, 1, "", true)));
InvokeC(GetC(r_5008, "out", ref _ic4913[2518]), "forEach", ref _mc4938[535], Fn((V _arrowThis5037, int _argc5030, V o_5036, V _a5033, V _a5034, V _a5035, V[] _rest5031) => {
MC[] _mc5039 = _mc;
IC[] _ic5038 = _ic;
if (!(Truthy(InvokeC(have_5009, "has", ref _mc5039[533], GetC(o_5036, "e", ref _ic5038[2516]))))) {
PushC(GetC(I_4910, "olEls", ref _ic5038[2517]), ref _mc5039[534], o_5036);
}
return default;
}, 1, "", true));
InvokeC(GetC(r_5008, "tubes", ref _ic4913[2521]), "forEach", ref _mc4938[538], Fn((V _arrowThis5047, int _argc5040, V t_5046, V _a5043, V _a5044, V _a5045, V[] _rest5041) => {
MC[] _mc5049 = _mc;
IC[] _ic5048 = _ic;
if (!(Truthy(InvokeC(tb_5010, "has", ref _mc5049[536], GetC(t_5046, "e", ref _ic5048[2519]))))) {
PushC(GetC(I_4910, "olTubes", ref _ic5048[2520]), ref _mc5049[537], t_5046);
}
return default;
}, 1, "", true));
SetC(I_4910, "olLate", InvokeC(GetC(I_4910, "olLate", ref _ic4913[2523]), "filter", ref _mc4938[540], Fn((V _arrowThis5057, int _argc5050, V e_5056, V _a5053, V _a5054, V _a5055, V[] _rest5051) => {
MC[] _mc5059 = _mc;
IC[] _ic5058 = _ic;
return (GeN(InvokeC(GetC(r_5008, "late", ref _ic5058[2522]), "indexOf", ref _mc5059[539], e_5056), 0D) ? V.True : V.False);
}, 1, "", true)), ref _ic4913[2524]);
Call(outline_102, V.Undef, I_4910);
}
}
}
return default;
}, 1, "outlineTick", false);
setLight_104 = Fn((V _self5060, int _argc5061, V I_5067, V L_5068, V _a5065, V _a5066, V[] _rest5062) => {
MC[] _mc5086 = _mc;
IC[] _ic5084 = _ic;
V svg_5069 = default;
V u_5070 = default;
V NS_5071 = default;
V df_5072 = default;
V mkL_5073 = default;
V T_5074 = default;
V tintOn_5075 = default;
V st_5076 = default;
V ac_5077 = default;
V rc_5078 = default;
V sh_5079 = default;
V mix_5080 = default;
V d_5081 = default;
V n_5082 = default;
V oc_5083 = default;
if (_self5060.IsNullish) _self5060 = GlobalV;
svg_5069 = (GetC(I_5067, "root", ref _ic5084[2525]) is var _t5085 && !Truthy(_t5085) ? _t5085 : GetC(GetC(I_5067, "root", ref _ic5084[2526]), "ownerSVGElement", ref _ic5084[2527]));
if (!(Truthy(svg_5069))) {
return default;
}
u_5070 = GetC(I_5067, "u", ref _ic5084[2528]);
NS_5071 = ((V)("http://www.w3.org/2000/svg"));
df_5072 = InvokeC(svg_5069, "querySelector", ref _mc5086[541], ((V)("defs")));
mkL_5073 = Fn((V _arrowThis5096, int _argc5087, V tag_5093, V at_5094, V par_5095, V _a5092, V[] _rest5088) => {
MC[] _mc5099 = _mc;
IC[] _ic5098 = _ic;
V e_5097 = default;
e_5097 = InvokeC(GV("document", ref _ic5098[2529]), "createElementNS", ref _mc5099[542], NS_5071, tag_5093);
InvokeC(Object_keys(at_5094), "forEach", ref _mc5099[544], Fn((V _arrowThis5107, int _argc5100, V k_5106, V _a5103, V _a5104, V _a5105, V[] _rest5101) => {
MC[] _mc5108 = _mc;
return InvokeC(e_5097, "setAttribute", ref _mc5108[543], k_5106, GetK(at_5094, k_5106));
}, 1, "", true));
if (Truthy(par_5095)) {
InvokeC(par_5095, "appendChild", ref _mc5099[545], e_5097);
}
return e_5097;
return default;
}, 3, "", true);
if (!(Truthy(GetC(I_5067, "lt", ref _ic5084[2530])))) {
V R_5109 = default;
V gm_5110 = default;
V tint_5111 = default;
V cast_5112 = default;
V part_5113 = default;
V E0_5114 = default;
V tailOL_5115 = default;
V wg0_5116 = default;
V whOL_5117 = default;
V WHISK_5118 = default;
if (!(Truthy(L_5068))) {
return default;
}
InvokeC(Object_keys(GetC(I_5067, "pg", ref _ic5084[2533])), "forEach", ref _mc5086[546], Fn((V _arrowThis5126, int _argc5119, V k_5125, V _a5122, V _a5123, V _a5124, V[] _rest5120) => {
IC[] _ic5127 = _ic;
SetC(GetK(GetC(I_5067, "pg", ref _ic5127[2531]), k_5125), "id", ((V)(JsStrBuf.Begin().S("pg").V(k_5125).V(u_5070).End())), ref _ic5127[2532]);
return default;
}, 1, "", true));
InvokeC(df_5072, "insertAdjacentHTML", ref _mc5086[549], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"lm").V(u_5070).S("\" maskUnits=\"userSpaceOnUse\" x=\"-12\" y=\"-25\" width=\"124\" height=\"128\" style=\"mask-type:alpha\">").V(InvokeC(InvokeC(Object_keys(GetC(I_5067, "pg", ref _ic5084[2534])), "map", ref _mc5086[547], Fn((V _arrowThis5135, int _argc5128, V k_5134, V _a5131, V _a5132, V _a5133, V[] _rest5129) => {
return ((V)(JsStrBuf.Begin().S("<use href=\"#pg").V(k_5134).V(u_5070).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5086[548], ((V)("")))).S("</mask>").S("<linearGradient id=\"la").V(u_5070).S("\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" x2=\"0\"><stop offset=\"0\"/><stop offset=\"1\"/></linearGradient>").S("<radialGradient id=\"lhg").V(u_5070).S("\" r=\"0.42\"><stop offset=\"0\"/><stop offset=\"1\"/></radialGradient>").S("<radialGradient id=\"lc").V(u_5070).S("\"><stop offset=\"0\" stop-opacity=\"1\"/><stop offset=\"0.45\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-opacity=\"0\"/></radialGradient>").End())));
R_5109 = Lit(ref _sh[44], _ln[44], ((V)((-12D))), ((V)((-25D))), ((V)(124D)), ((V)(128D)));
gm_5110 = Call(mkL_5073, V.Undef, ((V)("g")), Lit(ref _sh[45], _ln[45], ((V)(JsStrBuf.Begin().S("url(#lm").V(u_5070).S(")").End())), ((V)(1D))));
SetC(GetC(gm_5110, "style", ref _ic5084[2535]), "mixBlendMode", ((V)("multiply")), ref _ic5084[2536]);
tint_5111 = Call(mkL_5073, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[46], _ln[46], ((V)("#ffffff"))), R_5109), gm_5110);
Call(mkL_5073, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[47], _ln[47], ((V)(JsStrBuf.Begin().S("url(#la").V(u_5070).S(")").End()))), R_5109), gm_5110);
cast_5112 = Call(mkL_5073, V.Undef, ((V)("ellipse")), Lit(ref _sh[48], _ln[48], ((V)(JsStrBuf.Begin().S("url(#lc").V(u_5070).S(")").End())), ((V)(1D))));
InvokeC(GetC(GetC(I_5067, "shadow", ref _ic5084[2538]), "parentNode", ref _ic5084[2539]), "insertBefore", ref _mc5086[550], cast_5112, GetC(I_5067, "shadow", ref _ic5084[2537]));
part_5113 = NewObj(0).V;
InvokeC(LPARTS_82, "forEach", ref _mc5086[562], Fn((V _arrowThis5149, int _argc5136, V _a5138, V _a5139, V _a5140, V _a5141, V[] _rest5137) => {
MC[] _mc5156 = _mc;
IC[] _ic5155 = _ic;
V src_5150 = default;
V g_5151 = default;
V tube_5152 = default;
V P_5153 = default;
V mA_5154 = default;
V k_5144 = default;
V size_5146 = default;
V mode_5148 = default;
{ V _t5142 = ListOf(_a5138);
{ V _t5143 = GetIdx(_t5142, 0D);
k_5144 = _t5143; }
{ V _t5145 = GetIdx(_t5142, 1D);
size_5146 = _t5145; }
{ V _t5147 = GetIdx(_t5142, 2D);
mode_5148 = _t5147; }
}
src_5150 = Call(lightSrc_95, V.Undef, I_5067, k_5144);
if ((!(Truthy(src_5150)) || !(Truthy(GetK(GetC(I_5067, "pg", ref _ic5155[2540]), k_5144))))) {
return default;
}
g_5151 = Call(mkL_5073, V.Undef, ((V)("g")), Lit(ref _sh[49], _ln[49], ((V)("none")), ((V)(1D))));
tube_5152 = (SEqS(mode_5148, "tube") ? V.True : V.False);
if (Truthy(tube_5152)) {
InvokeC(df_5072, "insertAdjacentHTML", ref _mc5156[551], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"ltc").V(k_5144).V(u_5070).S("\" clipPathUnits=\"userSpaceOnUse\"><path clip-rule=\"evenodd\"/></clipPath>").End())));
} else {
InvokeC(df_5072, "insertAdjacentHTML", ref _mc5156[552], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"lsg").V(k_5144).V(u_5070).S("\" r=\"0.78\"><stop offset=\"0.42\"/><stop offset=\"0.72\"/><stop offset=\"0.9\"/><stop offset=\"1\"/></radialGradient>").End())));
}
P_5153 = Lit(ref _sh[53], _ln[53], k_5144, size_5146, src_5150, g_5151, tube_5152, Arr(), Call(rgbOf_89, V.Undef, src_5150), (Truthy(tube_5152) ? V.Null : InvokeC(df_5072, "querySelector", ref _mc5156[553], ((V)(JsStrBuf.Begin().S("#lsg").V(k_5144).V(u_5070).End())))), Call(mkL_5073, V.Undef, ((V)("path")), (Truthy(tube_5152) ? Lit(ref _sh[50], _ln[50], ((V)(JsStrBuf.Begin().S("url(#ltc").V(k_5144).V(u_5070).S(")").End()))) : Lit(ref _sh[51], _ln[51], ((V)(JsStrBuf.Begin().S("url(#lsg").V(k_5144).V(u_5070).S(")").End())))), g_5151), (Truthy(tube_5152) ? V.Null : Call(mkL_5073, V.Undef, ((V)("path")), Lit(ref _sh[52], _ln[52], ((V)(JsStrBuf.Begin().S("url(#lhg").V(u_5070).S(")").End()))), g_5151)), (Truthy(tube_5152) ? InvokeC(df_5072, "querySelector", ref _mc5156[554], ((V)(JsStrBuf.Begin().S("#ltc").V(k_5144).V(u_5070).S(" path").End()))) : V.Null));
InvokeC((GetK(LOCC_83, k_5144) is var _t5173 && Truthy(_t5173) ? _t5173 : Arr()), "forEach", ref _mc5156[558], Fn((V _arrowThis5168, int _argc5157, V _a5159, V _a5160, V _a5161, V _a5162, V[] _rest5158) => {
MC[] _mc5171 = _mc;
IC[] _ic5172 = _ic;
V os_5169 = default;
V id_5170 = default;
V o_5165 = default;
V w_5167 = default;
{ V _t5163 = ListOf(_a5159);
{ V _t5164 = GetIdx(_t5163, 0D);
o_5165 = _t5164; }
{ V _t5166 = GetIdx(_t5163, 1D);
w_5167 = _t5166; }
}
os_5169 = Call(lightSrc_95, V.Undef, I_5067, o_5165);
if (!(Truthy(os_5169))) {
return default;
}
id_5170 = ((V)(JsStrBuf.Begin().S("lo").V(k_5144).V(o_5165).V(u_5070).End()));
InvokeC(df_5072, "insertAdjacentHTML", ref _mc5171[555], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"").V(id_5170).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
PushC(GetC(P_5153, "occ", ref _ic5172[2541]), ref _mc5171[557], Lit(ref _sh[55], _ln[55], o_5165, w_5167, os_5169, InvokeC(df_5072, "querySelector", ref _mc5171[556], ((V)(JsStrBuf.Begin().S("#").V(id_5170).S(" path").End()))), Call(mkL_5073, V.Undef, ((V)("path")), Lit(ref _sh[54], _ln[54], ((V)(JsStrBuf.Begin().S("url(#").V(id_5170).S(")").End()))), g_5151)));
return default;
}, 1, "", true));
mA_5154 = InvokeC(GetK(GetC(I_5067, "pg", ref _ic5155[2542]), k_5144), "getAttribute", ref _mc5156[559], ((V)("mask")));
if (Truthy(mA_5154)) {
InvokeC(g_5151, "setAttribute", ref _mc5156[560], ((V)("mask")), mA_5154);
}
SetK(part_5113, k_5144, P_5153);
InvokeC(GetK(GetC(I_5067, "pg", ref _ic5155[2543]), k_5144), "after", ref _mc5156[561], g_5151);
return default;
}, 1, "", true));
E0_5114 = (GetC(I_5067, "E", ref _ic5084[2544]) is var _t5174 && Truthy(_t5174) ? _t5174 : NewObj(0).V);
tailOL_5115 = V.Null;
if (Truthy(((GetC(E0_5114, "tail", ref _ic5084[2545]) is var _t5175 && !Truthy(_t5175) ? _t5175 : (!(Truthy(GetC(E0_5114, "tailF", ref _ic5084[2546]))) ? V.True : V.False)) is var _t5176 && !Truthy(_t5176) ? _t5176 : (!(Truthy(GetC(part_5113, "tail", ref _ic5084[2547]))) ? V.True : V.False)))) {
V g_5177 = default;
V mp_5178 = default;
V tc_5179 = default;
InvokeC(df_5072, "insertAdjacentHTML", ref _mc5086[563], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"ltm").V(u_5070).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"none\" stroke=\"#fff\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path fill=\"none\" stroke=\"#000\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></mask>").End())));
g_5177 = Call(mkL_5073, V.Undef, ((V)("g")), Lit(ref _sh[56], _ln[56], ((V)("none")), ((V)(1D))));
mp_5178 = InvokeC(df_5072, "querySelectorAll", ref _mc5086[564], ((V)(JsStrBuf.Begin().S("#ltm").V(u_5070).S(" path").End())));
tc_5179 = Arr(((V)(200D)), ((V)(140D)), ((V)(100D)));
try {
tc_5179 = (Call(rgbP_88, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic5084[2550]), V.Undef, GetC(E0_5114, "tail", ref _ic5084[2549])), "stroke", ref _ic5084[2551])) is var _t5180 && Truthy(_t5180) ? _t5180 : tc_5179);
} catch (System.Exception _ex5181) {
V x_5182 = default;
x_5182 = Caught(_ex5181);

}
SetC(part_5113, "tail", Lit(ref _sh[58], _ln[58], ((V)("tail")), ((V)(16D)), GetC(E0_5114, "tail", ref _ic5084[2552]), g_5177, Arr(), (true ? V.True : V.False), tc_5179, Call(mkL_5073, V.Undef, ((V)("path")), Lit(ref _sh[57], _ln[57], ((V)("none")), ((V)("round")), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#ltm").V(u_5070).S(")").End()))), g_5177), GetI(mp_5178, 0), GetI(mp_5178, 1)), ref _ic5084[2553]);
InvokeC(GetC(GetC(I_5067, "pg", ref _ic5084[2554]), "tail", ref _ic5084[2555]), "after", ref _mc5086[565], g_5177);
}
wg0_5116 = ((GetC(E0_5114, "wh", ref _ic5084[2556]) is var _t5183 && !Truthy(_t5183) ? _t5183 : GetI(GetC(E0_5114, "wh", ref _ic5084[2557]), 0)) is var _t5184 && !Truthy(_t5184) ? _t5184 : GetC(GetI(GetC(E0_5114, "wh", ref _ic5084[2558]), 0), "parentNode", ref _ic5084[2559]));
whOL_5117 = V.Null;
WHISK_5118 = (false ? V.True : V.False);
if (Truthy(((WHISK_5118 is var _t5185 && !Truthy(_t5185) ? _t5185 : wg0_5116) is var _t5187 && !Truthy(_t5187) ? _t5187 : (!SEqS((InvokeC(wg0_5116, "getAttribute", ref _mc5086[566], ((V)("stroke"))) is var _t5186 && Truthy(_t5186) ? _t5186 : ((V)("none"))), "none") ? V.True : V.False)))) {
V g_5188 = default;
g_5188 = Call(mkL_5073, V.Undef, ((V)("g")), Lit(ref _sh[59], _ln[59], ((V)("none")), ((V)("round")), ((V)("round")), ((V)("none")), ((V)(1D))));
InvokeC(wg0_5116, "before", ref _mc5086[567], g_5188);
whOL_5117 = Lit(ref _sh[60], _ln[60], g_5188, wg0_5116, InvokeC(wg0_5116, "getAttribute", ref _mc5086[568], ((V)("stroke"))), (((V)(ToNum(InvokeC(wg0_5116, "getAttribute", ref _mc5086[569], ((V)("stroke-width")))))) is var _t5189 && Truthy(_t5189) ? _t5189 : ((V)(0.9))), InvokeC(GetC(E0_5114, "wh", ref _ic5084[2560]), "map", ref _mc5086[570], Fn((V _arrowThis5196, int _argc5190, V _a5192, V _a5193, V _a5194, V _a5195, V[] _rest5191) => {
return Call(mkL_5073, V.Undef, ((V)("path")), NewObj(0).V, g_5188);
}, 0, "", true)));
}
InvokeC(GetC(I_5067, "root", ref _ic5084[2561]), "appendChild", ref _mc5086[571], gm_5110);
SetC(I_5067, "lt", Lit(ref _sh[61], _ln[61], gm_5110, tint_5111, cast_5112, part_5113, tailOL_5115, whOL_5117, InvokeC(df_5072, "querySelector", ref _mc5086[572], ((V)(JsStrBuf.Begin().S("#la").V(u_5070).End()))), InvokeC(df_5072, "querySelector", ref _mc5086[573], ((V)(JsStrBuf.Begin().S("#lhg").V(u_5070).End())))), ref _ic5084[2562]);
}
T_5074 = GetC(I_5067, "lt", ref _ic5084[2563]);
SetC(T_5074, "L", (L_5068 is var _t5197 && Truthy(_t5197) ? _t5197 : V.Null), ref _ic5084[2564]);
InvokeC(InvokeC(Arr(GetC(T_5074, "cast", ref _ic5084[2569])), "concat", ref _mc5086[575], InvokeC(Object_values(GetC(T_5074, "part", ref _ic5084[2568])), "map", ref _mc5086[574], Fn((V _arrowThis5214, int _argc5207, V P_5213, V _a5210, V _a5211, V _a5212, V[] _rest5208) => {
IC[] _ic5215 = _ic;
return GetC(P_5213, "g", ref _ic5215[2567]);
}, 1, "", true))), "forEach", ref _mc5086[576], Fn((V _arrowThis5205, int _argc5198, V e_5204, V _a5201, V _a5202, V _a5203, V[] _rest5199) => {
IC[] _ic5206 = _ic;
SetC(GetC(e_5204, "style", ref _ic5206[2565]), "display", ((V)((Truthy(L_5068) ? "" : "none"))), ref _ic5206[2566]);
return default;
}, 1, "", true));
InvokeC(GetC(I_5067, "shadow", ref _ic5084[2572]), "setAttribute", ref _mc5086[577], ((V)("fill")), (Truthy((L_5068 is var _t5216 && !Truthy(_t5216) ? _t5216 : GetC(L_5068, "castC", ref _ic5084[2571]))) ? GetC(L_5068, "castC", ref _ic5084[2570]) : ((V)("#6a1b9a"))));
if (!(Truthy(L_5068))) {
SetC(GetC(GetC(T_5074, "gm", ref _ic5084[2573]), "style", ref _ic5084[2574]), "display", ((V)("none")), ref _ic5084[2575]);
if (Truthy(GetC(T_5074, "tailOL", ref _ic5084[2576]))) {
SetC(GetC(GetC(T_5074, "tailOL", ref _ic5084[2577]), "style", ref _ic5084[2578]), "display", ((V)("none")), ref _ic5084[2579]);
}
if (Truthy(GetC(T_5074, "whOL", ref _ic5084[2580]))) {
SetC(GetC(GetC(GetC(T_5074, "whOL", ref _ic5084[2581]), "g", ref _ic5084[2582]), "style", ref _ic5084[2583]), "display", ((V)("none")), ref _ic5084[2584]);
InvokeC(GetC(GetC(T_5074, "whOL", ref _ic5084[2587]), "wg", ref _ic5084[2588]), "setAttribute", ref _mc5086[578], ((V)("stroke")), GetC(GetC(T_5074, "whOL", ref _ic5084[2585]), "c0", ref _ic5084[2586]));
}
return default;
}
tintOn_5075 = ((!(!(Truthy((GetC(L_5068, "tint", ref _ic5084[2589]) is var _t5217 && !Truthy(_t5217) ? _t5217 : (!(Truthy(InvokeC(NewRegExp(RX6, "^#f{6}$", "i"), "test", ref _mc5086[579], GetC(L_5068, "tint", ref _ic5084[2590])))) ? V.True : V.False))))) || GtN((GetC(L_5068, "ao", ref _ic5084[2591]) is var _t5218 && Truthy(_t5218) ? _t5218 : ((V)(0D))), 0D)) ? V.True : V.False);
SetC(GetC(GetC(T_5074, "gm", ref _ic5084[2592]), "style", ref _ic5084[2593]), "display", ((V)((Truthy(tintOn_5075) ? "" : "none"))), ref _ic5084[2594]);
st_5076 = Fn((V _arrowThis5227, int _argc5219, V g_5225, V cols_5226, V _a5223, V _a5224, V[] _rest5220) => {
MC[] _mc5239 = _mc;
IC[] _ic5238 = _ic;
return InvokeC(new ArrBuilder().Spread(GetC(g_5225, "children", ref _ic5238[2595])).V, "forEach", ref _mc5239[582], Fn((V _arrowThis5236, int _argc5228, V s_5234, V i_5235, V _a5232, V _a5233, V[] _rest5229) => {
MC[] _mc5237 = _mc;
InvokeC(s_5234, "setAttribute", ref _mc5237[580], ((V)("stop-color")), GetI(GetK(cols_5226, i_5235), 0));
InvokeC(s_5234, "setAttribute", ref _mc5237[581], ((V)("stop-opacity")), GetI(GetK(cols_5226, i_5235), 1));
return default;
}, 2, "", true));
}, 2, "", true);
ac_5077 = ((GetC(L_5068, "aoC", ref _ic5084[2596]) is var _t5240 && Truthy(_t5240) ? _t5240 : GetC(L_5068, "shC", ref _ic5084[2597])) is var _t5241 && Truthy(_t5241) ? _t5241 : ((V)("#5a2a48")));
rc_5078 = (GetC(L_5068, "rimC", ref _ic5084[2598]) is var _t5242 && Truthy(_t5242) ? _t5242 : ((V)("#fff3d2")));
sh_5079 = (GetC(L_5068, "sh", ref _ic5084[2600]).IsNullish ? ((V)(0.4)) : GetC(L_5068, "sh", ref _ic5084[2599]));
mix_5080 = (GetC(L_5068, "shMix", ref _ic5084[2602]).IsNullish ? ((V)(1D)) : GetC(L_5068, "shMix", ref _ic5084[2601]));
Call(st_5076, V.Undef, GetC(T_5074, "ga", ref _ic5084[2603]), Arr(Arr(ac_5077, ((V)(0D))), Arr(ac_5077, (GetC(L_5068, "ao", ref _ic5084[2604]) is var _t5243 && Truthy(_t5243) ? _t5243 : ((V)(0D))))));
InvokeC(GetC(T_5074, "tint", ref _ic5084[2606]), "setAttribute", ref _mc5086[583], ((V)("fill")), (GetC(L_5068, "tint", ref _ic5084[2605]) is var _t5244 && Truthy(_t5244) ? _t5244 : ((V)("#ffffff"))));
Call(st_5076, V.Undef, GetC(T_5074, "ghi", ref _ic5084[2607]), Arr(Arr(rc_5078, (GetC(L_5068, "rim", ref _ic5084[2608]) is var _t5245 && Truthy(_t5245) ? _t5245 : ((V)(0D)))), Arr(rc_5078, ((V)(0D)))));
InvokeC(new ArrBuilder().Spread(GetC(InvokeC(GetC(GetC(T_5074, "cast", ref _ic5084[2610]), "ownerSVGElement", ref _ic5084[2611]), "querySelector", ref _mc5086[585], ((V)(JsStrBuf.Begin().S("#lc").V(u_5070).End()))), "children", ref _ic5084[2612])).V, "forEach", ref _mc5086[586], Fn((V _arrowThis5253, int _argc5246, V s_5252, V _a5249, V _a5250, V _a5251, V[] _rest5247) => {
MC[] _mc5256 = _mc;
IC[] _ic5254 = _ic;
return InvokeC(s_5252, "setAttribute", ref _mc5256[584], ((V)("stop-color")), (GetC(L_5068, "castC", ref _ic5254[2609]) is var _t5255 && Truthy(_t5255) ? _t5255 : ((V)("#2a1a30"))));
}, 1, "", true));
d_5081 = (GetC(L_5068, "dir", ref _ic5084[2613]) is var _t5257 && Truthy(_t5257) ? _t5257 : Arr(((V)(0.7)), ((V)(0.6))));
n_5082 = (((V)(Hypot(ToNum(GetI(d_5081, 0)), ToNum(GetI(d_5081, 1))))) is var _t5258 && Truthy(_t5258) ? _t5258 : ((V)(1D)));
SetC(T_5074, "dx", ((V)((ToNum(GetI(d_5081, 0)) / ToNum(n_5082)))), ref _ic5084[2614]);
SetC(T_5074, "dy", ((V)((ToNum(GetI(d_5081, 1)) / ToNum(n_5082)))), ref _ic5084[2615]);
InvokeC(GetC(T_5074, "ghi", ref _ic5084[2617]), "setAttribute", ref _mc5086[587], ((V)("cx")), ((V)(H423((0.5 - (0.24 * ToNum(GetC(T_5074, "dx", ref _ic5084[2616]))))))));
InvokeC(GetC(T_5074, "ghi", ref _ic5084[2619]), "setAttribute", ref _mc5086[588], ((V)("cy")), ((V)(H423((0.42 - (0.24 * ToNum(GetC(T_5074, "dy", ref _ic5084[2618]))))))));
InvokeC(Object_values(GetC(T_5074, "part", ref _ic5084[2638])), "forEach", ref _mc5086[595], Fn((V _arrowThis5266, int _argc5259, V P_5265, V _a5262, V _a5263, V _a5264, V[] _rest5260) => {
MC[] _mc5269 = _mc;
IC[] _ic5268 = _ic;
V sc_5267 = default;
SetC(P_5265, "sc", (Truthy(GetC(L_5068, "shC", ref _ic5268[2623])) ? Call(mixHex_94, V.Undef, Call(shadeOf_93, V.Undef, GetC(P_5265, "col", ref _ic5268[2620])), GetC(L_5068, "shC", ref _ic5268[2621]), mix_5080) : Call(shadeOf_93, V.Undef, GetC(P_5265, "col", ref _ic5268[2622]))), ref _ic5268[2624]);
sc_5267 = GetC(P_5265, "sc", ref _ic5268[2625]);
if (Truthy(GetC(P_5265, "gs", ref _ic5268[2626]))) {
Call(st_5076, V.Undef, GetC(P_5265, "gs", ref _ic5268[2627]), Arr(Arr(sc_5267, ((V)(0D))), Arr(sc_5267, ((V)((ToNum(sh_5079) * 0.42)))), Arr(sc_5267, ((V)((ToNum(sh_5079) * 0.85)))), Arr(sc_5267, sh_5079)));
InvokeC(GetC(P_5265, "gs", ref _ic5268[2629]), "setAttribute", ref _mc5269[589], ((V)("cx")), ((V)(H423((0.5 - (0.2 * ToNum(GetC(T_5074, "dx", ref _ic5268[2628]))))))));
InvokeC(GetC(P_5265, "gs", ref _ic5268[2631]), "setAttribute", ref _mc5269[590], ((V)("cy")), ((V)(H423((0.5 - (0.2 * ToNum(GetC(T_5074, "dy", ref _ic5268[2630]))))))));
}
if (Truthy(GetC(P_5265, "tube", ref _ic5268[2632]))) {
InvokeC(GetC(P_5265, "sh", ref _ic5268[2633]), "setAttribute", ref _mc5269[591], ((V)("fill")), sc_5267);
InvokeC(GetC(P_5265, "sh", ref _ic5268[2634]), "setAttribute", ref _mc5269[592], ((V)("opacity")), ((V)(H423((ToNum(sh_5079) * 0.8)))));
}
if (Truthy(GetC(P_5265, "st", ref _ic5268[2635]))) {
InvokeC(GetC(P_5265, "sh", ref _ic5268[2636]), "setAttribute", ref _mc5269[593], ((V)("stroke")), sc_5267);
InvokeC(GetC(P_5265, "sh", ref _ic5268[2637]), "setAttribute", ref _mc5269[594], ((V)("opacity")), ((V)(H423((ToNum(sh_5079) * 0.8)))));
}
return default;
}, 1, "", true));
oc_5083 = (GetC(L_5068, "occ", ref _ic5084[2640]).IsNullish ? sh_5079 : GetC(L_5068, "occ", ref _ic5084[2639]));
InvokeC(Object_values(GetC(T_5074, "part", ref _ic5084[2646])), "forEach", ref _mc5086[599], Fn((V _arrowThis5277, int _argc5270, V P_5276, V _a5273, V _a5274, V _a5275, V[] _rest5271) => {
MC[] _mc5289 = _mc;
IC[] _ic5288 = _ic;
return InvokeC(GetC(P_5276, "occ", ref _ic5288[2645]), "forEach", ref _mc5289[598], Fn((V _arrowThis5285, int _argc5278, V O_5284, V _a5281, V _a5282, V _a5283, V[] _rest5279) => {
MC[] _mc5287 = _mc;
IC[] _ic5286 = _ic;
InvokeC(GetC(O_5284, "e", ref _ic5286[2642]), "setAttribute", ref _mc5287[596], ((V)("fill")), GetC(P_5276, "sc", ref _ic5286[2641]));
InvokeC(GetC(O_5284, "e", ref _ic5286[2644]), "setAttribute", ref _mc5287[597], ((V)("opacity")), ((V)(H423(Min(0.9, ((ToNum(oc_5083) * ToNum(GetC(O_5284, "w", ref _ic5286[2643]))) * 1.3))))));
return default;
}, 1, "", true));
}, 1, "", true));
SetC(T_5074, "lw", (GetC(L_5068, "line", ref _ic5084[2647]) is var _t5290 && Truthy(_t5290) ? _t5290 : ((V)(0D))), ref _ic5084[2648]);
SetC(T_5074, "dirty", ((V)(1D)), ref _ic5084[2649]);
if (Truthy(GetC(T_5074, "whOL", ref _ic5084[2650]))) {
V W_5291 = default;
W_5291 = GetC(T_5074, "whOL", ref _ic5084[2651]);
SetC(GetC(GetC(W_5291, "g", ref _ic5084[2653]), "style", ref _ic5084[2654]), "display", ((V)((Truthy(GetC(T_5074, "lw", ref _ic5084[2652])) ? "" : "none"))), ref _ic5084[2655]);
InvokeC(GetC(W_5291, "wg", ref _ic5084[2659]), "setAttribute", ref _mc5086[600], ((V)("stroke")), (Truthy(GetC(T_5074, "lw", ref _ic5084[2658])) ? Call(mixHex_94, V.Undef, GetC(W_5291, "c0", ref _ic5084[2656]), ((V)("#ffffff")), ((V)(0.5))) : GetC(W_5291, "c0", ref _ic5084[2657])));
InvokeC(GetC(W_5291, "g", ref _ic5084[2665]), "setAttribute", ref _mc5086[601], ((V)("stroke")), (GetC(L_5068, "lineC", ref _ic5084[2660]) is var _t5294 && Truthy(_t5294) ? _t5294 : Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, ((GetC(I_5067, "E", ref _ic5084[2661]) is var _t5292 && !Truthy(_t5292) ? _t5292 : GetC(GetC(I_5067, "E", ref _ic5084[2662]), "skull", ref _ic5084[2663])) is var _t5293 && Truthy(_t5293) ? _t5293 : GetC(I_5067, "root", ref _ic5084[2664]))))));
InvokeC(GetC(W_5291, "g", ref _ic5084[2668]), "setAttribute", ref _mc5086[602], ((V)("stroke-width")), ((V)(H423(ToNum(Add(GetC(W_5291, "w0", ref _ic5084[2666]), ((V)((2D * Min(0.32, (ToNum(GetC(T_5074, "lw", ref _ic5084[2667])) * 0.3)))))))))));
InvokeC(GetC(W_5291, "ps", ref _ic5084[2671]), "forEach", ref _mc5086[603], Fn((V _arrowThis5302, int _argc5295, V q_5301, V _a5298, V _a5299, V _a5300, V[] _rest5296) => {
IC[] _ic5303 = _ic;
SetC(q_5301, "_d", V.Null, ref _ic5303[2669]);
SetC(q_5301, "_o", V.Null, ref _ic5303[2670]);
return default;
}, 1, "", true));
}
return default;
}, 2, "setLight", false);
litTick_105 = Fn((V _self5304, int _argc5305, V I_5311, V P_5312, V G_5313, V sq_5314, V[] _rest5306) => {
MC[] _mc5391 = _mc;
IC[] _ic5324 = _ic;
V T_5316 = default;
V L_5317 = default;
V S_5318 = default;
V cx_5319 = default;
V dx_5320 = default;
V dy_5321 = default;
double len_5322 = 0;
double off_5323 = 0;
V gl_5315 = default;
if (_self5304.IsNullish) _self5304 = GlobalV;
gl_5315 = (_argc5305 > 4 ? _rest5306[0] : V.Undef);
T_5316 = GetC(I_5311, "lt", ref _ic5324[2672]);
L_5317 = (T_5316 is var _t5325 && !Truthy(_t5325) ? _t5325 : GetC(T_5316, "L", ref _ic5324[2673]));
if (!(Truthy(L_5317))) {
return default;
}
S_5318 = Fn((V _arrowThis5335, int _argc5326, V e_5332, V a_5333, V v_5334, V _a5331, V[] _rest5327) => {
MC[] _mc5336 = _mc;
return InvokeC(e_5332, "setAttribute", ref _mc5336[604], a_5333, ((V)(H423(ToNum(v_5334)))));
}, 3, "", true);
cx_5319 = Add(Add(((V)(50D)), GetC(P_5312, "x", ref _ic5324[2674])), ((V)((ToNum(GetC(P_5312, "lean", ref _ic5324[2675])) * 0.1))));
dx_5320 = GetC(T_5316, "dx", ref _ic5324[2676]);
dy_5321 = GetC(T_5316, "dy", ref _ic5324[2677]);
if (!SEqS(GetC(GetC(GetC(T_5316, "gm", ref _ic5324[2678]), "style", ref _ic5324[2679]), "display", ref _ic5324[2680]), "none")) {
Call(S_5318, V.Undef, GetC(T_5316, "ga", ref _ic5324[2681]), ((V)("y1")), ((V)(((ToNum(G_5313) - 19D) - (ToNum(gl_5315) * 0.6)))));
Call(S_5318, V.Undef, GetC(T_5316, "ga", ref _ic5324[2682]), ((V)("y2")), ((V)((ToNum(Add(G_5313, ((V)(1D)))) - (ToNum(gl_5315) * 0.6)))));
}
InvokeC(Object_values(GetC(T_5316, "part", ref _ic5324[2783])), "forEach", ref _mc5391[632], Fn((V _arrowThis5344, int _argc5337, V Q_5343, V _a5340, V _a5341, V _a5342, V[] _rest5338) => {
MC[] _mc5353 = _mc;
IC[] _ic5352 = _ic;
V dd_5345 = default;
V vis_5346 = default;
V O_5347 = default;
V po_5348 = default;
V so_5349 = default;
double op_5350 = 0;
V fr_5351 = default;
dd_5345 = (InvokeC(GetC(Q_5343, "src", ref _ic5352[2683]), "getAttribute", ref _mc5353[605], ((V)("d"))) is var _t5354 && Truthy(_t5354) ? _t5354 : ((V)("")));
vis_5346 = ((dd_5345 is var _t5355 && !Truthy(_t5355) ? _t5355 : (!SEqS(GetC(GetC(GetC(Q_5343, "src", ref _ic5352[2684]), "style", ref _ic5352[2685]), "display", ref _ic5352[2686]), "none") ? V.True : V.False)) is var _t5356 && !Truthy(_t5356) ? _t5356 : (!SEqS(InvokeC(GetC(Q_5343, "src", ref _ic5352[2687]), "getAttribute", ref _mc5353[606], ((V)("opacity"))), "0") ? V.True : V.False));
O_5347 = (Truthy((GetC(Q_5343, "st", ref _ic5352[2689]) is var _t5357 && !Truthy(_t5357) ? _t5357 : GetC(T_5316, "lw", ref _ic5352[2690]))) ? GetC(T_5316, "tailOL", ref _ic5352[2688]) : V.Null);
if (!(Truthy(vis_5346))) {
if (!SEqS(GetC(GetC(GetC(Q_5343, "g", ref _ic5352[2691]), "style", ref _ic5352[2692]), "display", ref _ic5352[2693]), "none")) {
SetC(GetC(GetC(Q_5343, "g", ref _ic5352[2694]), "style", ref _ic5352[2695]), "display", ((V)("none")), ref _ic5352[2696]);
}
if (Truthy(O_5347)) {
SetC(GetC(O_5347, "style", ref _ic5352[2697]), "display", ((V)("none")), ref _ic5352[2698]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(Q_5343, "g", ref _ic5352[2699]), "style", ref _ic5352[2700]), "display", ref _ic5352[2701]), "none")) {
SetC(GetC(GetC(Q_5343, "g", ref _ic5352[2702]), "style", ref _ic5352[2703]), "display", ((V)("")), ref _ic5352[2704]);
}
if (!SEq(GetC(GetC(Q_5343, "g", ref _ic5352[2705]), "previousSibling", ref _ic5352[2706]), GetK(GetC(I_5311, "pg", ref _ic5352[2707]), GetC(Q_5343, "k", ref _ic5352[2708])))) {
InvokeC(GetK(GetC(I_5311, "pg", ref _ic5352[2710]), GetC(Q_5343, "k", ref _ic5352[2711])), "after", ref _mc5353[607], GetC(Q_5343, "g", ref _ic5352[2709]));
}
po_5348 = InvokeC(GetK(GetC(I_5311, "pg", ref _ic5352[2712]), GetC(Q_5343, "k", ref _ic5352[2713])), "getAttribute", ref _mc5353[608], ((V)("opacity")));
so_5349 = InvokeC(GetC(Q_5343, "src", ref _ic5352[2714]), "getAttribute", ref _mc5353[609], ((V)("opacity")));
op_5350 = ((po_5348.IsNullish ? 1D : ToNum(po_5348)) * (so_5349.IsNullish ? 1D : ToNum(so_5349)));
InvokeC(GetC(Q_5343, "g", ref _ic5352[2715]), "setAttribute", ref _mc5353[610], ((V)("opacity")), ((V)(H423(op_5350))));
if (Truthy(GetC(Q_5343, "st", ref _ic5352[2716]))) {
V tw_5358 = default;
V key_5359 = default;
double sw_5360 = 0;
double w_5361 = 0;
if (Truthy(O_5347)) {
if (SEqS(GetC(GetC(O_5347, "style", ref _ic5352[2717]), "display", ref _ic5352[2718]), "none")) {
SetC(GetC(O_5347, "style", ref _ic5352[2719]), "display", ((V)("")), ref _ic5352[2720]);
}
if (!SEq(GetC(O_5347, "nextSibling", ref _ic5352[2721]), GetC(GetC(I_5311, "pg", ref _ic5352[2722]), "tail", ref _ic5352[2723]))) {
InvokeC(GetC(GetC(I_5311, "pg", ref _ic5352[2724]), "tail", ref _ic5352[2725]), "before", ref _mc5353[611], O_5347);
}
InvokeC(O_5347, "setAttribute", ref _mc5353[612], ((V)("opacity")), ((V)(H423(op_5350))));
}
tw_5358 = (((V)(ToNum(InvokeC(GetC(Q_5343, "src", ref _ic5352[2726]), "getAttribute", ref _mc5353[613], ((V)("stroke-width")))))) is var _t5362 && Truthy(_t5362) ? _t5362 : ((V)(7D)));
key_5359 = Add(Add(dd_5345, tw_5358), GetC(T_5316, "lw", ref _ic5352[2727]));
if ((SEq(GetC(Q_5343, "d", ref _ic5352[2728]), key_5359) && !(Truthy(GetC(T_5316, "dirty", ref _ic5352[2729]))))) {
return default;
}
SetC(Q_5343, "d", key_5359, ref _ic5352[2730]);
sw_5360 = H423(ToNum(tw_5358));
w_5361 = (ToNum(tw_5358) * 0.36);
InvokeC(Arr(GetC(Q_5343, "sh", ref _ic5352[2731]), GetC(Q_5343, "mw", ref _ic5352[2732]), GetC(Q_5343, "mb", ref _ic5352[2733])), "forEach", ref _mc5353[616], Fn((V _arrowThis5370, int _argc5363, V e_5369, V _a5366, V _a5367, V _a5368, V[] _rest5364) => {
MC[] _mc5371 = _mc;
InvokeC(e_5369, "setAttribute", ref _mc5371[614], ((V)("d")), dd_5345);
InvokeC(e_5369, "setAttribute", ref _mc5371[615], ((V)("stroke-width")), ((V)(sw_5360)));
return default;
}, 1, "", true));
InvokeC(GetC(Q_5343, "mb", ref _ic5352[2734]), "setAttribute", ref _mc5353[617], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(((-ToNum(dx_5320)) * w_5361))).S(" ").N(H423(((-ToNum(dy_5321)) * w_5361))).S(")").End())));
if (Truthy(O_5347)) {
InvokeC(O_5347, "setAttribute", ref _mc5353[619], ((V)("d")), (InvokeC(GetC(Q_5343, "src", ref _ic5352[2735]), "getAttribute", ref _mc5353[618], ((V)("data-old"))) is var _t5372 && Truthy(_t5372) ? _t5372 : dd_5345));
InvokeC(O_5347, "setAttribute", ref _mc5353[620], ((V)("stroke-width")), ((V)(H423(ToNum(Add(tw_5358, ((V)((2D * ToNum(GetC(T_5316, "lw", ref _ic5352[2736])))))))))));
}
return default;
}
if (Truthy(((!SEq(GetC(Q_5343, "d", ref _ic5352[2737]), dd_5345) ? V.True : V.False) is var _t5373 && Truthy(_t5373) ? _t5373 : GetC(T_5316, "dirty", ref _ic5352[2738])))) {
SetC(Q_5343, "d", dd_5345, ref _ic5352[2739]);
InvokeC(GetC(Q_5343, "sh", ref _ic5352[2740]), "setAttribute", ref _mc5353[621], ((V)("d")), dd_5345);
if (Truthy(GetC(Q_5343, "hi", ref _ic5352[2741]))) {
InvokeC(GetC(Q_5343, "hi", ref _ic5352[2742]), "setAttribute", ref _mc5353[622], ((V)("d")), dd_5345);
}
if (Truthy(GetC(Q_5343, "tc", ref _ic5352[2743]))) {
double w_5374 = 0;
w_5374 = (ToNum(GetC(Q_5343, "size", ref _ic5352[2744])) * 0.22);
InvokeC(GetC(Q_5343, "tc", ref _ic5352[2745]), "setAttribute", ref _mc5353[623], ((V)("d")), Add(LRECT_84, dd_5345));
InvokeC(GetC(Q_5343, "tc", ref _ic5352[2746]), "setAttribute", ref _mc5353[624], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(((-ToNum(dx_5320)) * w_5374))).S(" ").N(H423(((-ToNum(dy_5321)) * w_5374))).S(")").End())));
}
}
fr_5351 = ((SEqS(GetI(GetC(Q_5343, "k", ref _ic5352[2747]), 0), "f") && !(!(NumTruthy(((double)(ToInt32(ToNum(InvokeC(GetC(GetC(I_5311, "pg", ref _ic5352[2750]), "body", ref _ic5352[2751]), "compareDocumentPosition", ref _mc5353[625], GetK(GetC(I_5311, "pg", ref _ic5352[2748]), GetC(Q_5343, "k", ref _ic5352[2749]))))) & ToInt32(4D))))))) ? V.True : V.False);
InvokeC(GetC(Q_5343, "occ", ref _ic5352[2782]), "forEach", ref _mc5353[631], Fn((V _arrowThis5382, int _argc5375, V O_5381, V _a5378, V _a5379, V _a5380, V[] _rest5376) => {
MC[] _mc5389 = _mc;
IC[] _ic5385 = _ic;
V od_5383 = default;
double k_5384 = 0;
if (SEqS(GetC(O_5381, "o", ref _ic5385[2752]), "body")) {
V dp_5386 = default;
dp_5386 = ((V)((Truthy(fr_5351) ? "none" : "")));
if (!SEq(GetC(GetC(GetC(O_5381, "e", ref _ic5385[2753]), "style", ref _ic5385[2754]), "display", ref _ic5385[2755]), dp_5386)) {
SetC(GetC(GetC(O_5381, "e", ref _ic5385[2756]), "style", ref _ic5385[2757]), "display", dp_5386, ref _ic5385[2758]);
}
} else {
if (Truthy(((SEqS(GetI(GetC(O_5381, "o", ref _ic5385[2759]), 0), "a") ? V.True : V.False) is var _t5387 && !Truthy(_t5387) ? _t5387 : GetK(GetC(I_5311, "pg", ref _ic5385[2760]), GetC(O_5381, "o", ref _ic5385[2761]))))) {
V dp_5388 = default;
dp_5388 = ((V)((NumTruthy(((double)(ToInt32(ToNum(InvokeC(GetK(GetC(I_5311, "pg", ref _ic5385[2764]), GetC(Q_5343, "k", ref _ic5385[2765])), "compareDocumentPosition", ref _mc5389[626], GetK(GetC(I_5311, "pg", ref _ic5385[2762]), GetC(O_5381, "o", ref _ic5385[2763]))))) & ToInt32(4D)))) ? "" : "none")));
if (!SEq(GetC(GetC(GetC(O_5381, "e", ref _ic5385[2766]), "style", ref _ic5385[2767]), "display", ref _ic5385[2768]), dp_5388)) {
SetC(GetC(GetC(O_5381, "e", ref _ic5385[2769]), "style", ref _ic5385[2770]), "display", dp_5388, ref _ic5385[2771]);
}
}
}
od_5383 = (InvokeC(GetC(O_5381, "src", ref _ic5385[2772]), "getAttribute", ref _mc5389[627], ((V)("d"))) is var _t5390 && Truthy(_t5390) ? _t5390 : ((V)("")));
if (((SEq(GetC(O_5381, "d", ref _ic5385[2773]), od_5383) && SEq(GetC(O_5381, "dd", ref _ic5385[2774]), dd_5345)) && !(Truthy(GetC(T_5316, "dirty", ref _ic5385[2775]))))) {
return default;
}
SetC(O_5381, "d", od_5383, ref _ic5385[2776]);
SetC(O_5381, "dd", dd_5345, ref _ic5385[2777]);
InvokeC(GetC(O_5381, "e", ref _ic5385[2778]), "setAttribute", ref _mc5389[628], ((V)("d")), dd_5345);
InvokeC(GetC(O_5381, "c", ref _ic5385[2779]), "setAttribute", ref _mc5389[629], ((V)("d")), od_5383);
k_5384 = (SEqS(GetC(O_5381, "o", ref _ic5385[2780]), "body") ? 1.6 : 1D);
InvokeC(GetC(O_5381, "c", ref _ic5385[2781]), "setAttribute", ref _mc5389[630], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H423(((ToNum(dx_5320) * 2.2) * k_5384))).S(" ").N(H423(((2.6 + (Max(0D, ToNum(dy_5321)) * 1.8)) * k_5384))).S(")").End())));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
SetC(T_5316, "dirty", ((V)(0D)), ref _ic5324[2784]);
if (Truthy((GetC(T_5316, "whOL", ref _ic5324[2785]) is var _t5392 && !Truthy(_t5392) ? _t5392 : GetC(T_5316, "lw", ref _ic5324[2786])))) {
InvokeC(GetC(GetC(I_5311, "E", ref _ic5324[2793]), "wh", ref _ic5324[2794]), "forEach", ref _mc5391[637], Fn((V _arrowThis5401, int _argc5393, V w_5399, V i_5400, V _a5397, V _a5398, V[] _rest5394) => {
MC[] _mc5406 = _mc;
IC[] _ic5405 = _ic;
V q_5402 = default;
V d_5403 = default;
V o_5404 = default;
q_5402 = GetK(GetC(GetC(T_5316, "whOL", ref _ic5405[2787]), "ps", ref _ic5405[2788]), i_5400);
if (!(Truthy(q_5402))) {
return default;
}
d_5403 = (InvokeC(w_5399, "getAttribute", ref _mc5406[633], ((V)("d"))) is var _t5407 && Truthy(_t5407) ? _t5407 : ((V)("")));
o_5404 = InvokeC(w_5399, "getAttribute", ref _mc5406[634], ((V)("opacity")));
if (!SEq(GetC(q_5402, "_d", ref _ic5405[2789]), d_5403)) {
SetC(q_5402, "_d", d_5403, ref _ic5405[2790]);
InvokeC(q_5402, "setAttribute", ref _mc5406[635], ((V)("d")), d_5403);
}
if (!SEq(GetC(q_5402, "_o", ref _ic5405[2791]), o_5404)) {
SetC(q_5402, "_o", o_5404, ref _ic5405[2792]);
if (!o_5404.IsNullish) {
InvokeC(q_5402, "setAttribute", ref _mc5406[636], ((V)("opacity")), ((V)(H423(Min(1D, (ToNum(o_5404) / 0.8))))));
}
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(I_5311, "faceW", ref _ic5324[2795]))) {
InvokeC((GetC(GetC(I_5311, "E", ref _ic5324[2808]), "eyes", ref _ic5324[2809]) is var _t5424 && Truthy(_t5424) ? _t5424 : Arr()), "forEach", ref _mc5391[644], Fn((V _arrowThis5415, int _argc5408, V o_5414, V _a5411, V _a5412, V _a5413, V[] _rest5409) => {
MC[] _mc5421 = _mc;
IC[] _ic5420 = _ic;
V ed_5416 = default;
V sw_5417 = default;
double w_5418 = 0;
V op_5419 = default;
if (!(Truthy(GetC(o_5414, "ring", ref _ic5420[2796])))) {
return default;
}
ed_5416 = (InvokeC(GetC(o_5414, "e", ref _ic5420[2797]), "getAttribute", ref _mc5421[638], ((V)("d"))) is var _t5422 && Truthy(_t5422) ? _t5422 : ((V)("")));
sw_5417 = (((V)(ToNum(InvokeC(GetC(o_5414, "e", ref _ic5420[2798]), "getAttribute", ref _mc5421[639], ((V)("stroke-width")))))) is var _t5423 && Truthy(_t5423) ? _t5423 : ((V)(0D)));
w_5418 = H423(ToNum(Add(sw_5417, ((V)((ToNum(GetC(I_5311, "faceW", ref _ic5420[2799])) * 1.7))))));
op_5419 = InvokeC(GetC(o_5414, "e", ref _ic5420[2800]), "getAttribute", ref _mc5421[640], ((V)("opacity")));
if (!SEq(GetC(o_5414, "ringD", ref _ic5420[2801]), ed_5416)) {
SetC(o_5414, "ringD", ed_5416, ref _ic5420[2802]);
InvokeC(GetC(o_5414, "ring", ref _ic5420[2803]), "setAttribute", ref _mc5421[641], ((V)("d")), ed_5416);
}
if (!SEqN(GetC(o_5414, "ringW", ref _ic5420[2804]), w_5418)) {
SetC(o_5414, "ringW", ((V)(w_5418)), ref _ic5420[2805]);
InvokeC(GetC(o_5414, "ring", ref _ic5420[2806]), "setAttribute", ref _mc5421[642], ((V)("stroke-width")), ((V)(w_5418)));
}
if (!op_5419.IsNullish) {
InvokeC(GetC(o_5414, "ring", ref _ic5420[2807]), "setAttribute", ref _mc5421[643], ((V)("opacity")), op_5419);
}
return default;
}, 1, "", true));
}
len_5322 = (ToNum((GetC(L_5317, "castLen", ref _ic5324[2810]) is var _t5425 && Truthy(_t5425) ? _t5425 : ((V)(16D)))) * (1D - Min(1D, (ToNum(gl_5315) / 60D))));
off_5323 = ((ToNum(dx_5320) * len_5322) * 0.55);
Call(S_5318, V.Undef, GetC(T_5316, "cast", ref _ic5324[2811]), ((V)("cx")), Add(cx_5319, ((V)(off_5323))));
Call(S_5318, V.Undef, GetC(T_5316, "cast", ref _ic5324[2812]), ((V)("cy")), Add(Add(G_5313, ((V)(0.8))), ((V)((System.Math.Abs(ToNum(dy_5321)) * 0.6)))));
Call(S_5318, V.Undef, GetC(T_5316, "cast", ref _ic5324[2813]), ((V)("rx")), ((V)(((27D * (1D + (ToNum(sq_5314) * 0.45))) + (System.Math.Abs(off_5323) * 0.8)))));
Call(S_5318, V.Undef, GetC(T_5316, "cast", ref _ic5324[2814]), ((V)("ry")), ((V)((6.2 * (1D - (ToNum(gl_5315) / 90D))))));
InvokeC(GetC(T_5316, "cast", ref _ic5324[2816]), "setAttribute", ref _mc5391[645], ((V)("opacity")), ((V)(H423((ToNum((GetC(L_5317, "cast", ref _ic5324[2815]) is var _t5426 && Truthy(_t5426) ? _t5426 : ((V)(0D)))) * Max(0D, (1D - (ToNum(gl_5315) / 45D))))))));
return default;
}, 5, "litTick", false);
mount_106 = Fn((V _self5427, int _argc5428, V host_5434, V key_5435, V opts_5436, V _a5433, V[] _rest5429) => {
MC[] _mc5453 = _mc;
IC[] _ic5448 = _ic;
V ak0_5437 = default;
V D_5438 = default;
V u_5439 = default;
V now_5440 = default;
V I_5441 = default;
V wrap_5442 = default;
V svg_5443 = default;
V HFB_5444 = default;
V holdOf_5445 = default;
V loc_5446 = default;
V up_5447 = default;
if (_self5427.IsNullish) _self5427 = GlobalV;
ak0_5437 = key_5435;
key_5435 = ((GetC(GV("window", ref _ic5448[2817]), "SQ_ALIAS", ref _ic5448[2818]) is var _t5449 && !Truthy(_t5449) ? _t5449 : GetK(GetC(GV("window", ref _ic5448[2819]), "SQ_ALIAS", ref _ic5448[2820]), key_5435)) is var _t5450 && Truthy(_t5450) ? _t5450 : key_5435);
opts_5436 = (opts_5436 is var _t5451 && Truthy(_t5451) ? _t5451 : NewObj(0).V);
D_5438 = (GetK(DEFS_42, key_5435) is var _t5452 && Truthy(_t5452) ? _t5452 : GetC(DEFS_42, "mittens", ref _ic5448[2821]));
u_5439 = ((V)(JsStrBuf.Begin().S("rv").N(++UID_79).End()));
now_5440 = InvokeC(GV("performance", ref _ic5448[2822]), "now", ref _mc5453[646]);
I_5441 = NewObj(33).Put("D", D_5438).Put("lookM", (!GetC(opts_5436, "look", ref _ic5448[2824]).IsNullish ? ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(GetC(opts_5436, "look", ref _ic5448[2823]))) | ToInt32(0D))))))) : V.Null)).Put("onState", GetC(opts_5436, "onState", ref _ic5448[2825])).Put("cur", Lit(ref _sh[62], _ln[62], ((V)("idle")), now_5440)).Put("prev", V.Null).Put("shots", Arr()).Put("press", (false ? V.True : V.False)).Put("spinOff", ((V)(0D))).Put("ptr", V.Null).Put("gl", Arr(((V)(0D)), ((V)(0D)))).Put("glAt", Add(now_5440, ((V)(1200D)))).Put("blinkT", ((V)((-1000000000D)))).Put("blinkAt", Add(now_5440, ((V)(1500D)))).Put("dbl", (false ? V.True : V.False)).Put("hs", ((V)(0D))).Put("lastSpin", V.Null).Put("queue", Arr()).Put("ctr", NewObj(0).V).Put("ctT", NewObj(0).V).Put("emL", NewObj(0).V).Put("parts", Arr()).Put("fidgets", (!SEq(GetC(opts_5436, "fidgets", ref _ic5448[2826]), (false ? V.True : V.False)) ? V.True : V.False)).Put("ak", ak0_5437).Put("flw", New(Fol_25, ((V)(1D)), ((V)(8D)))).Put("fex", New(Fol_25, ((V)(0D)), ((V)(22D)))).Put("fey", New(Fol_25, ((V)(0D)), ((V)(22D)))).Put("fhx", New(Fol_25, ((V)(0D)), ((V)(6.5)))).Put("fhy", New(Fol_25, ((V)(0D)), ((V)(6.5)))).Put("fp", New(Fol_25, ((V)(0D)), ((V)(14D)))).Put("fs", New(Fol_25, ((V)(0D)), ((V)(18D)), ((V)(0.55)))).Put("fx", New(Fol_25, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fl", New(Fol_25, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fsp", New(Fol_25, ((V)(0D)), ((V)(7D)), ((V)(0.7)))).V;
wrap_5442 = InvokeC(GV("document", ref _ic5448[2827]), "createElement", ref _mc5453[647], ((V)("div")));
SetC(GetC(wrap_5442, "style", ref _ic5448[2828]), "cssText", ((V)("position:relative;width:100%;height:100%;touch-action:none;cursor:pointer;user-select:none;-webkit-user-select:none;will-change:opacity;")), ref _ic5448[2829]);
SetC(host_5434, "innerHTML", ((V)("")), ref _ic5448[2830]);
InvokeC(host_5434, "appendChild", ref _mc5453[648], wrap_5442);
svg_5443 = Call(mk_40, V.Undef, ((V)("svg")), Lit(ref _sh[63], _ln[63], ((V)("0 0 100 100")), ((V)("100%")), ((V)("100%"))));
SetC(GetC(svg_5443, "style", ref _ic5448[2831]), "cssText", ((V)("position:absolute;inset:0;overflow:visible;pointer-events:none;")), ref _ic5448[2832]);
InvokeC(wrap_5442, "appendChild", ref _mc5453[649], svg_5443);
if (Truthy(((!(Truthy(GetK(DEFS_42, key_5435))) ? V.True : V.False) is var _t5454 && !Truthy(_t5454) ? _t5454 : GetC(GV("window", ref _ic5448[2833]), "RiveGeneric", ref _ic5448[2834])))) {
SetC(I_5441, "generic", (true ? V.True : V.False), ref _ic5448[2835]);
SetC(I_5441, "key", key_5435, ref _ic5448[2836]);
SetC(I_5441, "u", u_5439, ref _ic5448[2837]);
InvokeC(GetC(GV("window", ref _ic5448[2838]), "RiveGeneric", ref _ic5448[2839]), "build", ref _mc5453[650], I_5441, svg_5443, key_5435, Lit(ref _sh[64], _ln[64], mk_40, ellS_27, ellS1_29, ellAx1_38, toD_32, parsePath_26, ellAx_37, smoothD_33, SM_16, clamp_13, lerp_15, r2_14, ((V)(D2R_11)), ((V)(TAU_12)), Fol_25, earSec_39, flat_34, hull_35, closedD_36));
} else {
V g_5455 = default;
V FUR_5456 = default;
V CF_5457 = default;
V pg_5458 = default;
V E_5459 = default;
V face_5460 = default;
V wg_5461 = default;
V t0_5462 = default;
V t1_5463 = default;
V t2_5464 = default;
V t3_5465 = default;
V cub_5466 = default;
SetC(I_5441, "key", key_5435, ref _ic5448[2840]);
g_5455 = GetC(GetC(D_5438, "c", ref _ic5448[2841]), "g", ref _ic5448[2842]);
SetC(Call(mk_40, V.Undef, ((V)("defs")), NewObj(0).V, svg_5443), "innerHTML", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"g").V(u_5439).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(g_5455, 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(g_5455, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(g_5455, 2)).S("\"/></radialGradient>").S((Truthy(GetC(GetC(D_5438, "c", ref _ic5448[2849]), "ge", ref _ic5448[2850])) ? JsStrBuf.Begin().S("<radialGradient id=\"ge").V(u_5439).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(GetC(GetC(D_5438, "c", ref _ic5448[2843]), "ge", ref _ic5448[2844]), 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(GetC(GetC(D_5438, "c", ref _ic5448[2845]), "ge", ref _ic5448[2846]), 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(GetC(GetC(D_5438, "c", ref _ic5448[2847]), "ge", ref _ic5448[2848]), 2)).S("\"/></radialGradient>").End() : "")).S("<radialGradient id=\"ey").V(u_5439).S("\" cx=\"35%\" cy=\"30%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#6b5470\"/><stop offset=\"1\" stop-color=\"#2a1a30\"/></radialGradient>").S("<filter id=\"ft").V(u_5439).S("\" x=\"-15%\" y=\"-15%\" width=\"130%\" height=\"130%\">").V(Call(fabricFx_9, V.Undef)).S("<feComposite in2=\"SourceGraphic\" operator=\"in\"/><feBlend in=\"SourceGraphic\" mode=\"multiply\"/></filter>").S("<clipPath id=\"fc").V(u_5439).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5453[651], Fn((V _arrowThis5474, int _argc5467, V i_5473, V _a5470, V _a5471, V _a5472, V[] _rest5468) => {
return ((V)(JsStrBuf.Begin().S("<clipPath id=\"fk").V(i_5473).V(u_5439).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ek").V(i_5473).V(u_5439).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End()));
}, 1, "", true)), "join", ref _mc5453[652], ((V)("")))).S("<clipPath id=\"ec0").V(u_5439).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ec1").V(u_5439).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())), ref _ic5448[2851]);
if (Truthy(((SEqS(key_5435, "mittens") ? V.True : V.False) is var _t5475 && !Truthy(_t5475) ? _t5475 : GetC(D_5438, "arms", ref _ic5448[2852])))) {
SetC(I_5441, "hkx", ((V)((System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_5438, "arms", ref _ic5448[2853]), 0), "e", ref _ic5448[2854]), 0)))) / 18D))), ref _ic5448[2855]);
}
if (Truthy((((((!SEqS(key_5435, "mittens") && !(Truthy(GetC(D_5438, "mittensFrame", ref _ic5448[2856])))) ? V.True : V.False) is var _t5476 && !Truthy(_t5476) ? _t5476 : GetC(D_5438, "mouth", ref _ic5448[2857])) is var _t5477 && !Truthy(_t5477) ? _t5477 : GetC(D_5438, "eyes", ref _ic5448[2858])) is var _t5478 && !Truthy(_t5478) ? _t5478 : GetC(D_5438, "arms", ref _ic5448[2859])))) {
double pawY_5479 = 0;
V pawX_5480 = default;
V MY_5481 = default;
V CY_5482 = default;
V pl_5483 = default;
double kx_5484 = 0;
double mxk_5485 = 0;
pawY_5479 = (ToNum(Add(GetI(GetC(GetI(GetC(D_5438, "arms", ref _ic5448[2860]), 0), "e", ref _ic5448[2861]), 1), GetI(GetC(GetI(GetC(D_5438, "arms", ref _ic5448[2862]), 1), "e", ref _ic5448[2863]), 1))) / 2D);
pawX_5480 = GetI(GetC(GetI(GetC(D_5438, "arms", ref _ic5448[2864]), 0), "e", ref _ic5448[2865]), 0);
MY_5481 = Arr(((V)(17D)), ((V)(47D)), ((V)(58D)), ((V)(76D)), ((V)(95.5)));
CY_5482 = InvokeC(Arr(GetC(D_5438, "top", ref _ic5448[2866]), GetI(GetI(GetC(D_5438, "eyes", ref _ic5448[2867]), 0), 1), GetI(GetC(D_5438, "mouth", ref _ic5448[2868]), 1), ((V)(pawY_5479)), GetC(D_5438, "G", ref _ic5448[2869])), "map", ref _mc5453[653], Fn((V _arrowThis5495, int _argc5486, V v_5492, V i_5493, V a2_5494, V _a5491, V[] _rest5487) => {
return (Truthy((i_5493 is var _t5496 && !Truthy(_t5496) ? _t5496 : (Le(v_5492, GetIdx(a2_5494, (ToNum(i_5493) - 1D))) ? V.True : V.False))) ? Add(GetIdx(a2_5494, (ToNum(i_5493) - 1D)), ((V)(1D))) : v_5492);
}, 3, "", true));
pl_5483 = Fn((V _arrowThis5506, int _argc5497, V A_5503, V B_5504, V v_5505, V _a5502, V[] _rest5498) => {
{
double i_5507 = 0;
i_5507 = 1D;
while (true) {
if (!(Lt(((V)(i_5507)), GetLen(A_5503)))) break;
if ((Le(v_5505, GetIdx(A_5503, i_5507)) || (i_5507 == (ToNum(GetLen(A_5503)) - 1D)))) {
return Add(GetIdx(B_5504, (i_5507 - 1D)), ((V)((((ToNum(v_5505) - ToNum(GetIdx(A_5503, (i_5507 - 1D)))) * (ToNum(GetIdx(B_5504, i_5507)) - ToNum(GetIdx(B_5504, (i_5507 - 1D))))) / (ToNum(GetIdx(A_5503, i_5507)) - ToNum(GetIdx(A_5503, (i_5507 - 1D))))))));
}
i_5507++;
}
}
return default;
}, 3, "", true);
kx_5484 = Max(0.5, (System.Math.Abs((50D - ToNum(pawX_5480))) / 18D));
mxk_5485 = ((System.Math.Abs((50D - ToNum(GetI(GetC(D_5438, "mouth", ref _ic5448[2870]), 0)))) < 1D) ? 1D : 1D);
SetC(I_5441, "mapHand", FnTup((V _arrowThis5517, int _argc5509, V inX_5515, V hy_5516, V _a5513, V _a5514, V[] _rest5510) => {
return new Tup(((V)((ToNum(inX_5515) * kx_5484))), ((V)((ToNum(Call(pl_5483, V.Undef, MY_5481, CY_5482, Add(((V)(76D)), hy_5516))) - pawY_5479))));
}, 2, "", true), ref _ic5448[2871]);
SetC(I_5441, "foodK", ((V)(Max(0.05, Min(1.5, ((pawY_5479 - ToNum(GetI(GetC(D_5438, "mouth", ref _ic5448[2872]), 1))) / 18D))))), ref _ic5448[2873]);
SetC(I_5441, "toM", FnTup((V _arrowThis5526, int _argc5518, V x_5524, V y_5525, V _a5522, V _a5523, V[] _rest5519) => {
IC[] _ic5527 = _ic;
return new Tup(((V)((50D + (((ToNum(x_5524) - ToNum(GetI(GetC(D_5438, "head", ref _ic5527[2874]), 0))) / ToNum(GetI(GetC(D_5438, "head", ref _ic5527[2875]), 2))) * 29D)))), Call(pl_5483, V.Undef, CY_5482, MY_5481, y_5525));
}, 2, "", true), ref _ic5448[2876]);
SetC(I_5441, "fromM", FnTup((V _arrowThis5536, int _argc5528, V x_5534, V y_5535, V _a5532, V _a5533, V[] _rest5529) => {
IC[] _ic5537 = _ic;
return new Tup(Add(GetI(GetC(D_5438, "head", ref _ic5537[2877]), 0), ((V)((((ToNum(x_5534) - 50D) / 29D) * ToNum(GetI(GetC(D_5438, "head", ref _ic5537[2878]), 2)))))), Call(pl_5483, V.Undef, MY_5481, CY_5482, y_5535));
}, 2, "", true), ref _ic5448[2879]);
}
FUR_5456 = ((V)(JsStrBuf.Begin().S("url(#g").V(u_5439).S(")").End()));
CF_5457 = Fn((V _arrowThis5545, int _argc5538, V f_5544, V _a5541, V _a5542, V _a5543, V[] _rest5539) => {
MC[] _mc5546 = _mc;
return (Truthy(f_5544) ? InvokeC(((V)(ToStrS(f_5544))), "replace", ref _mc5546[654], NewRegExp(RX7, "url\\(#([^)]+)\\)", ""), ((V)(JsStrBuf.Begin().S("url(#$1").V(u_5439).S(")").End()))) : FUR_5456);
}, 1, "", true);
InvokeC(InvokeC(svg_5443, "querySelector", ref _mc5453[655], ((V)("defs"))), "insertAdjacentHTML", ref _mc5453[656], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"phz").V(u_5439).S("\"><stop offset=\"0\" stop-color=\"#cbcac7\" stop-opacity=\"0.85\"/><stop offset=\"0.5\" stop-color=\"#d3d2cf\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#d9d8d5\" stop-opacity=\"0\"/></radialGradient>").End())));
if (Truthy(GetC(D_5438, "grads", ref _ic5448[2880]))) {
InvokeC(InvokeC(svg_5443, "querySelector", ref _mc5453[661], ((V)("defs"))), "insertAdjacentHTML", ref _mc5453[662], ((V)("beforeend")), InvokeC(InvokeC(Object_keys(GetC(D_5438, "grads", ref _ic5448[2882])), "map", ref _mc5453[659], Fn((V _arrowThis5554, int _argc5547, V id_5553, V _a5550, V _a5551, V _a5552, V[] _rest5548) => {
MC[] _mc5568 = _mc;
IC[] _ic5567 = _ic;
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_5553).V(u_5439).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\">").V(InvokeC(InvokeC(GetK(GetC(D_5438, "grads", ref _ic5567[2881]), id_5553), "map", ref _mc5568[657], Fn((V _arrowThis5566, int _argc5555, V _a5557, V _a5558, V _a5559, V _a5560, V[] _rest5556) => {
V o_5563 = default;
V c_5565 = default;
{ V _t5561 = ListOf(_a5557);
{ V _t5562 = GetIdx(_t5561, 0D);
o_5563 = _t5562; }
{ V _t5564 = GetIdx(_t5561, 1D);
c_5565 = _t5564; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5563).S("\" stop-color=\"").V(c_5565).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5568[658], ((V)("")))).S("</radialGradient>").End()));
}, 1, "", true)), "join", ref _mc5453[660], ((V)(""))));
}
if (Truthy((GetC(D_5438, "mane", ref _ic5448[2883]) is var _t5569 && !Truthy(_t5569) ? _t5569 : GetC(GetC(D_5438, "mane", ref _ic5448[2884]), "hog", ref _ic5448[2885])))) {
V gs_5570 = default;
gs_5570 = ((GetC(D_5438, "grads", ref _ic5448[2886]) is var _t5572 && !Truthy(_t5572) ? _t5572 : GetK(GetC(D_5438, "grads", ref _ic5448[2887]), GetI((InvokeC(((V)(ToStrS(GetC(GetC(D_5438, "mane", ref _ic5448[2888]), "fill", ref _ic5448[2889])))), "match", ref _mc5453[663], NewRegExp(RX7, "url\\(#([^)]+)\\)", "")) is var _t5571 && Truthy(_t5571) ? _t5571 : Arr()), 1))) is var _t5573 && Truthy(_t5573) ? _t5573 : Arr(Arr(((V)("0")), ((V)("#a8794e"))), Arr(((V)("1")), ((V)("#5a3a22")))));
InvokeC(InvokeC(svg_5443, "querySelector", ref _mc5453[666], ((V)("defs"))), "insertAdjacentHTML", ref _mc5453[667], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"hg").V(u_5439).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"40\" cy=\"38\" r=\"58\">").V(InvokeC(InvokeC(gs_5570, "map", ref _mc5453[664], Fn((V _arrowThis5585, int _argc5574, V _a5576, V _a5577, V _a5578, V _a5579, V[] _rest5575) => {
V o_5582 = default;
V c_5584 = default;
{ V _t5580 = ListOf(_a5576);
{ V _t5581 = GetIdx(_t5580, 0D);
o_5582 = _t5581; }
{ V _t5583 = GetIdx(_t5580, 1D);
c_5584 = _t5583; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5582).S("\" stop-color=\"").V(c_5584).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5453[665], ((V)("")))).S("</radialGradient>").End())));
}
SetC(I_5441, "shadow", Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[65], _ln[65], ((V)("#6a1b9a")), ((V)(0.2))), svg_5443), ref _ic5448[2890]);
SetC(I_5441, "root", Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[66], _ln[66], ((V)(JsStrBuf.Begin().S("url(#ft").V(u_5439).S(")").End()))), svg_5443), ref _ic5448[2891]);
SetC(I_5441, "pg", NewObj(0).V, ref _ic5448[2892]);
SetC(I_5441, "u", u_5439, ref _ic5448[2893]);
InvokeC(Arr(((V)("mane")), ((V)("tail")), ((V)("footL")), ((V)("footR")), ((V)("body")), ((V)("coatB")), ((V)("earL")), ((V)("earR")), ((V)("head")), ((V)("maneF")), ((V)("collar")), ((V)("pup")), ((V)("prop")), ((V)("armL")), ((V)("armR"))), "forEach", ref _mc5453[668], Fn((V _arrowThis5593, int _argc5586, V k_5592, V _a5589, V _a5590, V _a5591, V[] _rest5587) => {
IC[] _ic5594 = _ic;
return SetK(GetC(I_5441, "pg", ref _ic5594[2895]), k_5592, Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(I_5441, "root", ref _ic5594[2894])));
}, 1, "", true));
pg_5458 = GetC(I_5441, "pg", ref _ic5448[2896]);
E_5459 = SetC(I_5441, "E", NewObj(0).V, ref _ic5448[2897]);
if (Truthy((GetC(D_5438, "collar", ref _ic5448[2898]) is var _t5595 && !Truthy(_t5595) ? _t5595 : GetC(GetC(D_5438, "collar", ref _ic5448[2899]), "ring", ref _ic5448[2900])))) {
V g_5596 = default;
V Q0_5597 = default;
V gb_5598 = default;
g_5596 = GetC(pg_5458, "collar", ref _ic5448[2901]);
InvokeC(InvokeC(svg_5443, "querySelector", ref _mc5453[669], ((V)("defs"))), "insertAdjacentHTML", ref _mc5453[670], ((V)("beforeend")), ((V)(JsStrBuf.Begin().V(Call(Fn((V _arrowThis5608, int _argc5601, V M_5607, V _a5604, V _a5605, V _a5606, V[] _rest5602) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tg").V(u_5439).S("\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(M_5607, 0)).S("\"/><stop offset=\"0.45\" stop-color=\"").V(GetI(M_5607, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(M_5607, 2)).S("\"/></radialGradient>").End()));
}, 1, "", true), V.Undef, ((GetC(D_5438, "tag", ref _ic5448[2902]) is var _t5599 && !Truthy(_t5599) ? _t5599 : GetC(GetC(D_5438, "tag", ref _ic5448[2903]), "metal", ref _ic5448[2904])) is var _t5600 && Truthy(_t5600) ? _t5600 : Arr(((V)("#fff7c4")), ((V)("#ffd84a")), ((V)("#c9921c")))))).S("<linearGradient id=\"bg").V(u_5439).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0a8\"/><stop offset=\"1\" stop-color=\"#c9921c\"/></linearGradient>").S("<filter id=\"csb").V(u_5439).S("\" x=\"-20%\" y=\"-50%\" width=\"140%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.7\"/></filter>").End())));
SetC(E_5459, "cr", Lit(ref _sh[80], _ln[80], Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[67], _ln[67], ((V)("none")), ((V)("#6a3d14")), ((V)(1.7)), ((V)(0.22)), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#csb").V(u_5439).S(")").End()))), g_5596), Array_from(Lit(ref _sh[68], _ln[68], ((V)(48D))), Fn((V _arrowThis5615, int _argc5609, V _a5611, V _a5612, V _a5613, V _a5614, V[] _rest5610) => {
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[69], _ln[69], ((V)(0.3)), ((V)("round"))), g_5596);
}, 0, "", true)), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[70], _ln[70], ((V)("none")), GetC(GetC(GetC(D_5438, "collar", ref _ic5448[2905]), "ring", ref _ic5448[2906]), "light", ref _ic5448[2907]), ((V)(0.6)), ((V)("round")), ((V)(0.85))), g_5596), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[71], _ln[71], ((V)("none")), GetC(GetC(GetC(D_5438, "collar", ref _ic5448[2908]), "ring", ref _ic5448[2909]), "dark", ref _ic5448[2910]), ((V)(0.55)), ((V)("round")), ((V)(0.7))), g_5596), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[72], _ln[72], ((V)("none")), (GetC(GetC(GetC(D_5438, "collar", ref _ic5448[2911]), "ring", ref _ic5448[2912]), "stitch", ref _ic5448[2913]) is var _t5616 && Truthy(_t5616) ? _t5616 : ((V)("#ffd6df"))), ((V)(0.32)), ((V)("0.9 0.75")), ((V)("round")), ((V)(0.8))), g_5596), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[73], _ln[73], ((V)(JsStrBuf.Begin().S("url(#bg").V(u_5439).S(")").End())), ((V)("#a8761a")), ((V)(0.35))), g_5596), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[74], _ln[74], GetC(GetC(GetC(D_5438, "collar", ref _ic5448[2914]), "ring", ref _ic5448[2915]), "dark", ref _ic5448[2916])), g_5596), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[75], _ln[75], ((V)("none")), ((V)("#c9921c")), ((V)(0.6)), ((V)("round"))), g_5596), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[76], _ln[76], ((V)("none")), (((GetC(D_5438, "tag", ref _ic5448[2917]) is var _t5617 && !Truthy(_t5617) ? _t5617 : GetC(GetC(D_5438, "tag", ref _ic5448[2918]), "metal", ref _ic5448[2919])) is var _t5618 && !Truthy(_t5618) ? _t5618 : GetI(GetC(GetC(D_5438, "tag", ref _ic5448[2920]), "metal", ref _ic5448[2921]), 3)) is var _t5619 && Truthy(_t5619) ? _t5619 : ((V)("#c9921c"))), ((V)(0.55))), g_5596), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[77], _ln[77], ((V)(JsStrBuf.Begin().S("url(#tg").V(u_5439).S(")").End())), (((GetC(D_5438, "tag", ref _ic5448[2922]) is var _t5620 && !Truthy(_t5620) ? _t5620 : GetC(GetC(D_5438, "tag", ref _ic5448[2923]), "metal", ref _ic5448[2924])) is var _t5621 && !Truthy(_t5621) ? _t5621 : GetI(GetC(GetC(D_5438, "tag", ref _ic5448[2925]), "metal", ref _ic5448[2926]), 3)) is var _t5622 && Truthy(_t5622) ? _t5622 : ((V)("#b07d14"))), ((V)(0.45))), g_5596), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[78], _ln[78], ((V)("none")), (((GetC(D_5438, "tag", ref _ic5448[2927]) is var _t5623 && !Truthy(_t5623) ? _t5623 : GetC(GetC(D_5438, "tag", ref _ic5448[2928]), "metal", ref _ic5448[2929])) is var _t5624 && !Truthy(_t5624) ? _t5624 : GetI(GetC(GetC(D_5438, "tag", ref _ic5448[2930]), "metal", ref _ic5448[2931]), 2)) is var _t5625 && Truthy(_t5625) ? _t5625 : ((V)("#e8b52c"))), ((V)(0.35))), g_5596), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[79], _ln[79], ((V)("#ffffff")), ((V)(0.75))), g_5596)), ref _ic5448[2932]);
InvokeC(InvokeC(svg_5443, "querySelector", ref _mc5453[671], ((V)("defs"))), "insertAdjacentHTML", ref _mc5453[672], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"cm").V(u_5439).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"#fff\"/><path fill=\"#fff\"/></mask>").End())));
Q0_5597 = GetC(E_5459, "cr", ref _ic5448[2933]);
gb_5598 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[81], _ln[81], ((V)(JsStrBuf.Begin().S("url(#cm").V(u_5439).S(")").End()))), g_5596);
InvokeC(g_5596, "insertBefore", ref _mc5453[673], gb_5598, GetC(g_5596, "firstChild", ref _ic5448[2934]));
InvokeC(InvokeC(Arr(GetC(Q0_5597, "sh", ref _ic5448[2942])), "concat", ref _mc5453[675], GetC(Q0_5597, "segs", ref _ic5448[2935]), Arr(GetC(Q0_5597, "hl", ref _ic5448[2936]), GetC(Q0_5597, "lo", ref _ic5448[2937]), GetC(Q0_5597, "st", ref _ic5448[2938]), GetC(Q0_5597, "bk", ref _ic5448[2939]), GetC(Q0_5597, "bki", ref _ic5448[2940]), GetC(Q0_5597, "bkp", ref _ic5448[2941]))), "forEach", ref _mc5453[676], Fn((V _arrowThis5633, int _argc5626, V e_5632, V _a5629, V _a5630, V _a5631, V[] _rest5627) => {
MC[] _mc5634 = _mc;
return InvokeC(gb_5598, "appendChild", ref _mc5634[674], e_5632);
}, 1, "", true));
SetC(Q0_5597, "mk", new ArrBuilder().Spread(InvokeC(svg_5443, "querySelectorAll", ref _mc5453[677], ((V)(JsStrBuf.Begin().S("#cm").V(u_5439).S(" path").End())))).V, ref _ic5448[2943]);
} else {
if (Truthy(GetC(D_5438, "collar", ref _ic5448[2944]))) {
SetC(E_5459, "collar", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[82], _ln[82], GetC(GetC(D_5438, "collar", ref _ic5448[2945]), "fill", ref _ic5448[2946])), GetC(pg_5458, "collar", ref _ic5448[2947])), ref _ic5448[2948]);
SetC(E_5459, "tag", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], GetC(GetC(D_5438, "tag", ref _ic5448[2949]), "fill", ref _ic5448[2950]), ((V)("#ffffff")), ((V)(0.8))), GetC(pg_5458, "collar", ref _ic5448[2951])), ref _ic5448[2952]);
}
}
if (Truthy(GetC(D_5438, "tail3", ref _ic5448[2953]))) {
InvokeC(InvokeC(svg_5443, "querySelector", ref _mc5453[678], ((V)("defs"))), "insertAdjacentHTML", ref _mc5453[679], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tb").V(u_5439).S("\"><stop offset=\"0\" stop-color=\"").V((GetC(GetC(D_5438, "c", ref _ic5448[2954]), "tailB", ref _ic5448[2955]) is var _t5635 && Truthy(_t5635) ? _t5635 : ((V)("#eba264")))).S("\"/><stop offset=\"0.55\" stop-color=\"").V((GetC(GetC(D_5438, "c", ref _ic5448[2956]), "tailB", ref _ic5448[2957]) is var _t5636 && Truthy(_t5636) ? _t5636 : ((V)("#eba264")))).S("\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"").V((GetC(GetC(D_5438, "c", ref _ic5448[2958]), "tailB", ref _ic5448[2959]) is var _t5637 && Truthy(_t5637) ? _t5637 : ((V)("#eba264")))).S("\" stop-opacity=\"0\"/></radialGradient>").End())));
SetC(E_5459, "tailT", InvokeC(Arr(((V)(1.55)), ((V)(1.25))), "map", ref _mc5453[680], Fn((V _arrowThis5644, int _argc5638, V _a5640, V _a5641, V _a5642, V _a5643, V[] _rest5639) => {
IC[] _ic5645 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[84], _ln[84], ((V)("none")), GetC(GetC(D_5438, "c", ref _ic5645[2960]), "tail", ref _ic5645[2961]), ((V)("round")), ((V)("round"))), GetC(pg_5458, "tail", ref _ic5645[2962]));
}, 0, "", true)), ref _ic5448[2963]);
if (Truthy(GetC(D_5438, "tailTaper", ref _ic5448[2964]))) {
SetC(E_5459, "tailF", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[85], _ln[85], GetC(GetC(D_5438, "c", ref _ic5448[2965]), "tail", ref _ic5448[2966])), GetC(pg_5458, "tail", ref _ic5448[2967])), ref _ic5448[2968]);
InvokeC(InvokeC(svg_5443, "querySelector", ref _mc5453[681], ((V)("defs"))), "insertAdjacentHTML", ref _mc5453[682], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<filter id=\"tsb").V(u_5439).S("\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.9\"/></filter>").End())));
SetC(E_5459, "tailS", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[86], _ln[86], (GetC(D_5438, "tailShade", ref _ic5448[2969]) is var _t5646 && Truthy(_t5646) ? _t5646 : ((V)("#c9873f"))), ((V)(0.38)), ((V)(JsStrBuf.Begin().S("url(#tsb").V(u_5439).S(")").End())), ((V)(JsStrBuf.Begin().S("url(#tsc").V(u_5439).S(")").End()))), GetC(pg_5458, "tail", ref _ic5448[2970])), ref _ic5448[2971]);
InvokeC(InvokeC(svg_5443, "querySelector", ref _mc5453[683], ((V)("defs"))), "insertAdjacentHTML", ref _mc5453[684], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"tsc").V(u_5439).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
SetC(E_5459, "tailSC", InvokeC(svg_5443, "querySelector", ref _mc5453[685], ((V)(JsStrBuf.Begin().S("#tsc").V(u_5439).S(" path").End()))), ref _ic5448[2972]);
}
}
SetC(E_5459, "tail", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[87], _ln[87], ((V)("none")), GetC(GetC(D_5438, "c", ref _ic5448[2973]), "tail", ref _ic5448[2974]), ((V)(7D)), ((V)("round")), ((V)("round"))), GetC(pg_5458, "tail", ref _ic5448[2975])), ref _ic5448[2976]);
SetC(E_5459, "tailH", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[88], _ln[88], ((V)("none")), (GetC(GetC(D_5438, "c", ref _ic5448[2977]), "tailHL", ref _ic5448[2978]) is var _t5647 && Truthy(_t5647) ? _t5647 : ((V)("#ffd2a3"))), ((V)(2D)), ((V)("round")), ((V)(0.55)), ((V)(1D))), GetC(pg_5458, "tail", ref _ic5448[2979])), ref _ic5448[2980]);
if (Truthy(GetC(D_5438, "tail3", ref _ic5448[2981]))) {
SetC(E_5459, "tailB", Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[89], _ln[89], ((V)(JsStrBuf.Begin().S("url(#tb").V(u_5439).S(")").End())), ((V)(1D))), GetC(pg_5458, "tail", ref _ic5448[2982])), ref _ic5448[2983]);
}
SetC(E_5459, "feet", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5453[687], Fn((V _arrowThis5655, int _argc5648, V i_5654, V _a5651, V _a5652, V _a5653, V[] _rest5649) => {
MC[] _mc5661 = _mc;
IC[] _ic5658 = _ic;
V p_5656 = default;
V lg_5657 = default;
p_5656 = GetK(pg_5458, ((V)((Truthy(i_5654) ? "footR" : "footL"))));
lg_5657 = (Truthy((GetC(D_5438, "web", ref _ic5658[2989]) is var _t5660 && !Truthy(_t5660) ? _t5660 : GetC(GetC(D_5438, "web", ref _ic5658[2990]), "leg", ref _ic5658[2991]))) ? Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[90], _ln[90], ((V)("none")), Call(CF_5457, V.Undef, (GetC(GetC(GetC(D_5438, "web", ref _ic5658[2984]), "leg", ref _ic5658[2985]), "fill", ref _ic5658[2986]) is var _t5659 && Truthy(_t5659) ? _t5659 : GetC(GetC(D_5438, "c", ref _ic5658[2987]), "foot", ref _ic5658[2988]))), ((V)("round"))), p_5656) : V.Null);
return Lit(ref _sh[93], _ln[93], lg_5657, Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[91], _ln[91], Call(CF_5457, V.Undef, GetC(GetC(D_5438, "c", ref _ic5658[2992]), "foot", ref _ic5658[2993]))), p_5656), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[92], _ln[92], GetC(GetC(D_5438, "c", ref _ic5658[2994]), "pad", ref _ic5658[2995]), ((V)(0.9)), ((V)(JsStrBuf.Begin().S("url(#fk").V(i_5654).V(u_5439).S(")").End()))), p_5656), InvokeC(svg_5443, "querySelector", ref _mc5661[686], ((V)(JsStrBuf.Begin().S("#fk").V(i_5654).V(u_5439).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5448[2996]);
if (Truthy(GetC(D_5438, "mane", ref _ic5448[2997]))) {
V ma_5662 = default;
ma_5662 = Lit(ref _sh[94], _ln[94], Call(CF_5457, V.Undef, GetC(GetC(D_5438, "mane", ref _ic5448[2998]), "fill", ref _ic5448[2999])), (Truthy(GetC(GetC(D_5438, "mane", ref _ic5448[3002]), "stroke", ref _ic5448[3003])) ? Call(CF_5457, V.Undef, GetC(GetC(D_5438, "mane", ref _ic5448[3000]), "stroke", ref _ic5448[3001])) : ((V)("none"))), (GetC(GetC(D_5438, "mane", ref _ic5448[3004]), "sw", ref _ic5448[3005]) is var _t5663 && Truthy(_t5663) ? _t5663 : ((V)(0D))), ((V)("round")));
SetC(E_5459, "mane", Call(mk_40, V.Undef, ((V)("path")), ma_5662, GetC(pg_5458, "mane", ref _ic5448[3006])), ref _ic5448[3007]);
if (Truthy(GetC(GetC(D_5438, "mane", ref _ic5448[3008]), "spiky", ref _ic5448[3009]))) {
SetC(E_5459, "maneF", Call(mk_40, V.Undef, ((V)("path")), ma_5662, GetC(pg_5458, "maneF", ref _ic5448[3010])), ref _ic5448[3011]);
}
}
SetC(E_5459, "body", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], Call(CF_5457, V.Undef, GetC(GetC(D_5438, "c", ref _ic5448[3012]), "body", ref _ic5448[3013]))), GetC(pg_5458, "body", ref _ic5448[3014])), ref _ic5448[3015]);
if (Truthy(GetC(D_5438, "hideBody", ref _ic5448[3016]))) {
SetC(GetC(GetC(E_5459, "body", ref _ic5448[3017]), "style", ref _ic5448[3018]), "display", ((V)("none")), ref _ic5448[3019]);
}
if (Truthy((GetC(D_5438, "belly", ref _ic5448[3020]) is var _t5664 && Truthy(_t5664) ? _t5664 : GetC(D_5438, "bellyD", ref _ic5448[3021])))) {
SetC(E_5459, "belly", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[96], _ln[96], Call(CF_5457, V.Undef, (Truthy(GetC(D_5438, "bellyD", ref _ic5448[3025])) ? GetC(GetC(D_5438, "bellyD", ref _ic5448[3022]), "fill", ref _ic5448[3023]) : GetI(GetC(D_5438, "belly", ref _ic5448[3024]), 4)))), GetC(pg_5458, "body", ref _ic5448[3026])), ref _ic5448[3027]);
}
SetC(E_5459, "bodyG", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], ((V)("#93b84a")), ((V)(0D))), GetC(pg_5458, "body", ref _ic5448[3028])), ref _ic5448[3029]);
if (Truthy(GetC(D_5438, "neck3", ref _ic5448[3030]))) {
SetC(E_5459, "neck3", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[98], _ln[98], Call(CF_5457, V.Undef, (GetC(GetC(D_5438, "neck3", ref _ic5448[3031]), "fill", ref _ic5448[3032]) is var _t5665 && Truthy(_t5665) ? _t5665 : GetC(GetC(D_5438, "c", ref _ic5448[3033]), "body", ref _ic5448[3034])))), GetC(pg_5458, "body", ref _ic5448[3035])), ref _ic5448[3036]);
InvokeC(GetC(pg_5458, "body", ref _ic5448[3039]), "insertBefore", ref _mc5453[688], GetC(E_5459, "neck3", ref _ic5448[3037]), GetC(E_5459, "body", ref _ic5448[3038]));
}
if (Truthy(GetC(D_5438, "lumps", ref _ic5448[3040]))) {
SetC(E_5459, "lumps", InvokeC(GetC(D_5438, "lumps", ref _ic5448[3045]), "map", ref _mc5453[689], Fn((V _arrowThis5673, int _argc5666, V L_5672, V _a5669, V _a5670, V _a5671, V[] _rest5667) => {
IC[] _ic5674 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[99], _ln[99], Call(CF_5457, V.Undef, (GetC(L_5672, "fill", ref _ic5674[3041]) is var _t5675 && Truthy(_t5675) ? _t5675 : GetC(GetC(D_5438, "c", ref _ic5674[3042]), "body", ref _ic5674[3043])))), GetC(pg_5458, "body", ref _ic5674[3044]));
}, 1, "", true)), ref _ic5448[3046]);
}
if (Truthy((GetC(D_5438, "spots3", ref _ic5448[3047]) is var _t5676 && !Truthy(_t5676) ? _t5676 : GetC(D_5438, "body3", ref _ic5448[3048])))) {
SetC(E_5459, "spots3", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[100], _ln[100], Call(CF_5457, V.Undef, (GetC(GetC(D_5438, "spots3", ref _ic5448[3049]), "fill", ref _ic5448[3050]) is var _t5677 && Truthy(_t5677) ? _t5677 : ((V)("#5a3a1e")))), (!GetC(GetC(D_5438, "spots3", ref _ic5448[3053]), "op", ref _ic5448[3054]).IsNullish ? GetC(GetC(D_5438, "spots3", ref _ic5448[3051]), "op", ref _ic5448[3052]) : ((V)(1D)))), GetC(pg_5458, "body", ref _ic5448[3055])), ref _ic5448[3056]);
}
SetC(E_5459, "ears", InvokeC(GetC(D_5438, "ears", ref _ic5448[3066]), "map", ref _mc5453[691], Fn((V _arrowThis5686, int _argc5678, V ed_5684, V i_5685, V _a5682, V _a5683, V[] _rest5679) => {
MC[] _mc5691 = _mc;
IC[] _ic5688 = _ic;
V p_5687 = default;
p_5687 = GetK(pg_5458, ((V)((GtN(GetC(ed_5684, "side", ref _ic5688[3057]), 0D) ? "earR" : "earL"))));
return Lit(ref _sh[103], _ln[103], Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[101], _ln[101], (Truthy(GetC(ed_5684, "fill", ref _ic5688[3061])) ? Call(CF_5457, V.Undef, GetC(ed_5684, "fill", ref _ic5688[3058])) : (Truthy(GetC(GetC(D_5438, "c", ref _ic5688[3059]), "ge", ref _ic5688[3060])) ? ((V)(JsStrBuf.Begin().S("url(#ge").V(u_5439).S(")").End())) : FUR_5456))), p_5687), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[102], _ln[102], Call(CF_5457, V.Undef, (GetC(ed_5684, "innerFill", ref _ic5688[3062]) is var _t5689 && Truthy(_t5689) ? _t5689 : GetC(GetC(D_5438, "c", ref _ic5688[3063]), "inner", ref _ic5688[3064]))), (GetC(ed_5684, "innerOp", ref _ic5688[3065]) is var _t5690 && Truthy(_t5690) ? _t5690 : ((V)(0.8))), ((V)(JsStrBuf.Begin().S("url(#ek").V(i_5685).V(u_5439).S(")").End()))), p_5687), InvokeC(svg_5443, "querySelector", ref _mc5691[690], ((V)(JsStrBuf.Begin().S("#ek").V(i_5685).V(u_5439).S(" path").End()))));
return default;
}, 2, "", true)), ref _ic5448[3067]);
InvokeC(GetC(D_5438, "ears", ref _ic5448[3075]), "forEach", ref _mc5453[694], Fn((V _arrowThis5700, int _argc5692, V ed_5698, V i_5699, V _a5696, V _a5697, V[] _rest5693) => {
MC[] _mc5705 = _mc;
IC[] _ic5702 = _ic;
V m_5701 = default;
if ((!(Truthy(GetC(ed_5698, "lobe", ref _ic5702[3068]))) && !(Truthy(((GetC(D_5438, "earSlide", ref _ic5702[3069]) is var _t5703 && !Truthy(_t5703) ? _t5703 : (!(Truthy(GetC(ed_5698, "flop", ref _ic5702[3070]))) ? V.True : V.False)) is var _t5704 && !Truthy(_t5704) ? _t5704 : (!(Truthy(GetC(ed_5698, "behind", ref _ic5702[3071]))) ? V.True : V.False)))))) {
return default;
}
m_5701 = Call(mk_40, V.Undef, ((V)("mask")), Lit(ref _sh[104], _ln[104], ((V)(JsStrBuf.Begin().S("em").V(i_5699).V(u_5439).End())), ((V)("userSpaceOnUse")), ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D))), InvokeC(svg_5443, "querySelector", ref _mc5705[692], ((V)("defs"))));
Call(mk_40, V.Undef, ((V)("rect")), Lit(ref _sh[105], _ln[105], ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D)), ((V)("#fff"))), m_5701);
SetC(GetK(GetC(E_5459, "ears", ref _ic5702[3072]), i_5699), "mk", Arr(Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[106], _ln[106], ((V)("#000"))), m_5701), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[107], _ln[107], ((V)("#000"))), m_5701)), ref _ic5702[3073]);
InvokeC(GetK(pg_5458, ((V)((GtN(GetC(ed_5698, "side", ref _ic5702[3074]), 0D) ? "earR" : "earL")))), "setAttribute", ref _mc5705[693], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#em").V(i_5699).V(u_5439).S(")").End())));
return default;
}, 2, "", true));
if (Truthy(GetC(D_5438, "tufts", ref _ic5448[3076]))) {
SetC(E_5459, "tuftB", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5458, "head", ref _ic5448[3077])), ref _ic5448[3078]);
}
SetC(E_5459, "skull", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], Call(CF_5457, V.Undef, GetC(GetC(D_5438, "c", ref _ic5448[3079]), "head", ref _ic5448[3080]))), GetC(pg_5458, "head", ref _ic5448[3081])), ref _ic5448[3082]);
SetC(E_5459, "hx", InvokeC((GetC(D_5438, "headExtra", ref _ic5448[3086]) is var _t5716 && Truthy(_t5716) ? _t5716 : Arr()), "map", ref _mc5453[695], Fn((V _arrowThis5713, int _argc5706, V h_5712, V _a5709, V _a5710, V _a5711, V[] _rest5707) => {
IC[] _ic5714 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[109], _ln[109], Call(CF_5457, V.Undef, GetC(h_5712, "fill", ref _ic5714[3083])), (GetC(h_5712, "op", ref _ic5714[3084]) is var _t5715 && Truthy(_t5715) ? _t5715 : ((V)(1D)))), GetC(pg_5458, "head", ref _ic5714[3085]));
}, 1, "", true)), ref _ic5448[3087]);
if (Truthy(GetC(D_5438, "crest", ref _ic5448[3088]))) {
SetC(E_5459, "crest", InvokeC(GetC(D_5438, "crest", ref _ic5448[3093]), "map", ref _mc5453[696], Fn((V _arrowThis5724, int _argc5717, V c_5723, V _a5720, V _a5721, V _a5722, V[] _rest5718) => {
IC[] _ic5725 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[110], _ln[110], Call(CF_5457, V.Undef, (GetC(c_5723, "fill", ref _ic5725[3089]) is var _t5726 && Truthy(_t5726) ? _t5726 : GetC(GetC(D_5438, "c", ref _ic5725[3090]), "inner", ref _ic5725[3091])))), GetC(pg_5458, "earL", ref _ic5725[3092]));
}, 1, "", true)), ref _ic5448[3094]);
}
if (Truthy(GetC(D_5438, "tufts", ref _ic5448[3095]))) {
SetC(E_5459, "tuftF", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5458, "head", ref _ic5448[3096])), ref _ic5448[3097]);
SetC(E_5459, "tuftG", InvokeC(GetC(D_5438, "tufts", ref _ic5448[3099]), "map", ref _mc5453[697], Fn((V _arrowThis5733, int _argc5727, V _a5729, V _a5730, V _a5731, V _a5732, V[] _rest5728) => {
IC[] _ic5734 = _ic;
return Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(E_5459, "tuftF", ref _ic5734[3098]));
}, 0, "", true)), ref _ic5448[3100]);
SetC(E_5459, "tufts", InvokeC(GetC(D_5438, "tufts", ref _ic5448[3103]), "map", ref _mc5453[698], Fn((V _arrowThis5743, int _argc5735, V t_5741, V i_5742, V _a5739, V _a5740, V[] _rest5736) => {
IC[] _ic5744 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[111], _ln[111], Call(CF_5457, V.Undef, (GetC(t_5741, "fill", ref _ic5744[3101]) is var _t5745 && Truthy(_t5745) ? _t5745 : ((V)("url(#wcr)"))))), GetK(GetC(E_5459, "tuftG", ref _ic5744[3102]), i_5742));
}, 2, "", true)), ref _ic5448[3104]);
SetC(E_5459, "tuftsB", InvokeC(GetC(D_5438, "tufts", ref _ic5448[3107]), "map", ref _mc5453[699], Fn((V _arrowThis5753, int _argc5746, V t_5752, V _a5749, V _a5750, V _a5751, V[] _rest5747) => {
IC[] _ic5754 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[112], _ln[112], Call(CF_5457, V.Undef, (GetC(t_5752, "fill", ref _ic5754[3105]) is var _t5755 && Truthy(_t5755) ? _t5755 : ((V)("url(#wcr)"))))), GetC(E_5459, "tuftB", ref _ic5754[3106]));
}, 1, "", true)), ref _ic5448[3108]);
SetC(E_5459, "tuftsW", InvokeC(GetC(D_5438, "tufts", ref _ic5448[3112]), "map", ref _mc5453[700], Fn((V _arrowThis5764, int _argc5756, V t_5762, V i_5763, V _a5760, V _a5761, V[] _rest5757) => {
IC[] _ic5765 = _ic;
return (Truthy(GetC(t_5762, "white", ref _ic5765[3111])) ? Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[113], _ln[113], (GetI(GetC(t_5762, "white", ref _ic5765[3109]), 3) is var _t5766 && Truthy(_t5766) ? _t5766 : ((V)("#fffef4")))), GetK(GetC(E_5459, "tuftG", ref _ic5765[3110]), i_5763)) : V.Null);
}, 2, "", true)), ref _ic5448[3113]);
InvokeC(InvokeC(svg_5443, "querySelector", ref _mc5453[703], ((V)("defs"))), "insertAdjacentHTML", ref _mc5453[704], ((V)("beforeend")), InvokeC(InvokeC(GetC(D_5438, "tufts", ref _ic5448[3114]), "map", ref _mc5453[701], Fn((V _arrowThis5775, int _argc5767, V t_5773, V i_5774, V _a5771, V _a5772, V[] _rest5768) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tfg").V(i_5774).V(u_5439).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"50\" cy=\"46\" r=\"60\"><stop offset=\"0\" stop-color=\"#000\"/><stop offset=\"0\" stop-color=\"#fff\"/></radialGradient>").S("<mask id=\"tfm").V(i_5774).V(u_5439).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><rect x=\"-60\" y=\"-60\" width=\"220\" height=\"220\" fill=\"url(#tfg").V(i_5774).V(u_5439).S(")\"/></mask>").End()));
}, 2, "", true)), "join", ref _mc5453[702], ((V)(""))));
InvokeC(GetC(E_5459, "tufts", ref _ic5448[3118]), "forEach", ref _mc5453[708], Fn((V _arrowThis5784, int _argc5776, V el_5782, V i_5783, V _a5780, V _a5781, V[] _rest5777) => {
MC[] _mc5787 = _mc;
IC[] _ic5786 = _ic;
V gq_5785 = default;
InvokeC(GetK(GetC(E_5459, "tuftG", ref _ic5786[3115]), i_5783), "setAttribute", ref _mc5787[705], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#tfm").V(i_5783).V(u_5439).S(")").End())));
gq_5785 = InvokeC(svg_5443, "querySelector", ref _mc5787[706], ((V)(JsStrBuf.Begin().S("#tfg").V(i_5783).V(u_5439).End())));
SetC(el_5782, "_g", gq_5785, ref _ic5786[3116]);
SetC(el_5782, "_s", InvokeC(gq_5785, "querySelectorAll", ref _mc5787[707], ((V)("stop"))), ref _ic5786[3117]);
return default;
}, 2, "", true));
}
face_5460 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[114], _ln[114], ((V)(JsStrBuf.Begin().S("url(#fc").V(u_5439).S(")").End()))), GetC(pg_5458, "head", ref _ic5448[3119]));
SetC(E_5459, "muzzle", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[115], _ln[115], GetC(GetC(D_5438, "c", ref _ic5448[3120]), "muzzle", ref _ic5448[3121])), face_5460), ref _ic5448[3122]);
InvokeC((GetC(E_5459, "hx", ref _ic5448[3124]) is var _t5798 && Truthy(_t5798) ? _t5798 : Arr()), "forEach", ref _mc5453[710], Fn((V _arrowThis5795, int _argc5788, V el_5794, V _a5791, V _a5792, V _a5793, V[] _rest5789) => {
MC[] _mc5797 = _mc;
IC[] _ic5796 = _ic;
return InvokeC(face_5460, "insertBefore", ref _mc5797[709], el_5794, GetC(E_5459, "muzzle", ref _ic5796[3123]));
}, 1, "", true));
SetC(E_5459, "tintR", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[116], _ln[116], ((V)("#ff4040")), ((V)(0D))), face_5460), ref _ic5448[3125]);
SetC(E_5459, "tintG", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[117], _ln[117], ((V)("#93b84a")), ((V)(0D))), face_5460), ref _ic5448[3126]);
SetC(E_5459, "stripes", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[118], _ln[118], ((V)("none")), GetC(GetC(D_5438, "c", ref _ic5448[3127]), "stripe", ref _ic5448[3128]), ((V)(2D)), ((V)("round"))), face_5460), ref _ic5448[3129]);
SetC(E_5459, "back", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], ((V)("none")), GetC(GetC(D_5438, "c", ref _ic5448[3130]), "stripe", ref _ic5448[3131]), (GetC(D_5438, "backW", ref _ic5448[3132]) is var _t5799 && Truthy(_t5799) ? _t5799 : ((V)(2.2))), ((V)("round"))), face_5460), ref _ic5448[3133]);
SetC(E_5459, "fx", InvokeC((GetC(D_5438, "faceExtra", ref _ic5448[3141]) is var _t5813 && Truthy(_t5813) ? _t5813 : Arr()), "map", ref _mc5453[711], Fn((V _arrowThis5807, int _argc5800, V fe_5806, V _a5803, V _a5804, V _a5805, V[] _rest5801) => {
IC[] _ic5808 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), (Truthy((GetC(fe_5806, "stroke", ref _ic5808[3139]) is var _t5812 && !Truthy(_t5812) ? _t5812 : (!(Truthy(GetC(fe_5806, "fill", ref _ic5808[3140]))) ? V.True : V.False))) ? Lit(ref _sh[120], _ln[120], ((V)("none")), GetC(fe_5806, "stroke", ref _ic5808[3134]), (GetC(fe_5806, "sw", ref _ic5808[3135]) is var _t5809 && Truthy(_t5809) ? _t5809 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[121], _ln[121], Call(CF_5457, V.Undef, GetC(fe_5806, "fill", ref _ic5808[3136])), (GetC(fe_5806, "stroke", ref _ic5808[3137]) is var _t5810 && Truthy(_t5810) ? _t5810 : ((V)("none"))), (GetC(fe_5806, "sw", ref _ic5808[3138]) is var _t5811 && Truthy(_t5811) ? _t5811 : ((V)(0D))))), face_5460);
}, 1, "", true)), ref _ic5448[3142]);
SetC(E_5459, "nose", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[122], _ln[122], GetC(GetC(D_5438, "c", ref _ic5448[3143]), "nose", ref _ic5448[3144])), face_5460), ref _ic5448[3145]);
if (Truthy(GetC(D_5438, "noseHL", ref _ic5448[3146]))) {
SetC(E_5459, "noseHL", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[123], _ln[123], ((V)("#ffffff"))), face_5460), ref _ic5448[3147]);
}
SetC(E_5459, "cheeks", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5453[712], Fn((V _arrowThis5820, int _argc5814, V _a5816, V _a5817, V _a5818, V _a5819, V[] _rest5815) => {
IC[] _ic5821 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[124], _ln[124], GetC(GetC(D_5438, "c", ref _ic5821[3148]), "cheek", ref _ic5821[3149])), face_5460);
}, 0, "", true)), ref _ic5448[3150]);
SetC(E_5459, "eyes", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5453[714], Fn((V _arrowThis5829, int _argc5822, V i_5828, V _a5825, V _a5826, V _a5827, V[] _rest5823) => {
MC[] _mc5833 = _mc;
V gg_5830 = default;
V e_5831 = default;
V hg_5832 = default;
gg_5830 = Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, face_5460);
e_5831 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[125], _ln[125], ((V)(JsStrBuf.Begin().S("url(#ey").V(u_5439).S(")").End())), ((V)("#2a1a30")), ((V)("round")), ((V)("round"))), gg_5830);
hg_5832 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[126], _ln[126], ((V)(JsStrBuf.Begin().S("url(#ec").V(i_5828).V(u_5439).S(")").End()))), gg_5830);
return Lit(ref _sh[130], _ln[130], gg_5830, e_5831, Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[127], _ln[127], ((V)("#a8dcff")), ((V)(0D))), hg_5832), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[128], _ln[128], ((V)("#fff"))), hg_5832), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[129], _ln[129], ((V)("#fff"))), hg_5832), InvokeC(svg_5443, "querySelector", ref _mc5833[713], ((V)(JsStrBuf.Begin().S("#ec").V(i_5828).V(u_5439).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5448[3151]);
if (Truthy((GetC(D_5438, "eyeDome", ref _ic5448[3152]) is var _t5834 && !Truthy(_t5834) ? _t5834 : GetC(E_5459, "tuftG", ref _ic5448[3153])))) {
InvokeC(GetC(E_5459, "eyes", ref _ic5448[3157]), "forEach", ref _mc5453[716], Fn((V _arrowThis5843, int _argc5835, V o_5841, V i_5842, V _a5839, V _a5840, V[] _rest5836) => {
MC[] _mc5845 = _mc;
IC[] _ic5844 = _ic;
if (Truthy(GetK(GetC(E_5459, "tuftG", ref _ic5844[3154]), i_5842))) {
InvokeC(GetK(GetC(E_5459, "tuftG", ref _ic5844[3156]), i_5842), "appendChild", ref _mc5845[715], GetC(o_5841, "g", ref _ic5844[3155]));
}
return default;
}, 2, "", true));
}
SetC(E_5459, "mopen", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], ((V)("#7a2a40"))), face_5460), ref _ic5448[3158]);
SetC(E_5459, "tongue", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[132], _ln[132], ((V)("#ff8fa3"))), face_5460), ref _ic5448[3159]);
SetC(E_5459, "mouth", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[133], _ln[133], ((V)("none")), GetC(GetC(D_5438, "c", ref _ic5448[3160]), "mouth", ref _ic5448[3161]), ((V)(1.2)), ((V)("round")), ((V)("round"))), face_5460), ref _ic5448[3162]);
SetC(E_5459, "tout", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[134], _ln[134], ((V)("#ff7f9a")), ((V)("#e0607e")), ((V)(0.3)), ((V)(0D))), face_5460), ref _ic5448[3163]);
wg_5461 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[135], _ln[135], ((V)("none")), GetC(GetC(D_5438, "c", ref _ic5448[3164]), "whisker", ref _ic5448[3165]), ((V)(0.9)), ((V)("round"))), GetC(pg_5458, "head", ref _ic5448[3166]));
SetC(E_5459, "wh", InvokeC(GetC(D_5438, "whiskers", ref _ic5448[3167]), "map", ref _mc5453[717], Fn((V _arrowThis5852, int _argc5846, V _a5848, V _a5849, V _a5850, V _a5851, V[] _rest5847) => {
return Call(mk_40, V.Undef, ((V)("path")), NewObj(0).V, wg_5461);
}, 0, "", true)), ref _ic5448[3168]);
if (Truthy(GetC(D_5438, "snout", ref _ic5448[3169]))) {
if (Truthy(GetC(GetC(D_5438, "snout", ref _ic5448[3170]), "jaw", ref _ic5448[3171]))) {
SetC(E_5459, "snoutJ", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[136], _ln[136], Call(CF_5457, V.Undef, ((GetC(GetC(GetC(D_5438, "snout", ref _ic5448[3172]), "jaw", ref _ic5448[3173]), "fill", ref _ic5448[3174]) is var _t5853 && Truthy(_t5853) ? _t5853 : GetC(GetC(D_5438, "snout", ref _ic5448[3175]), "fill", ref _ic5448[3176])) is var _t5854 && Truthy(_t5854) ? _t5854 : GetC(GetC(D_5438, "c", ref _ic5448[3177]), "muzzle", ref _ic5448[3178]))), (GetC(GetC(D_5438, "snout", ref _ic5448[3179]), "stroke", ref _ic5448[3180]) is var _t5855 && Truthy(_t5855) ? _t5855 : ((V)("none"))), (GetC(GetC(D_5438, "snout", ref _ic5448[3181]), "sw", ref _ic5448[3182]) is var _t5856 && Truthy(_t5856) ? _t5856 : ((V)(0D)))), GetC(pg_5458, "head", ref _ic5448[3183])), ref _ic5448[3184]);
}
SetC(E_5459, "snout", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[137], _ln[137], Call(CF_5457, V.Undef, (GetC(GetC(D_5438, "snout", ref _ic5448[3185]), "fill", ref _ic5448[3186]) is var _t5857 && Truthy(_t5857) ? _t5857 : GetC(GetC(D_5438, "c", ref _ic5448[3187]), "muzzle", ref _ic5448[3188]))), (GetC(GetC(D_5438, "snout", ref _ic5448[3189]), "stroke", ref _ic5448[3190]) is var _t5858 && Truthy(_t5858) ? _t5858 : ((V)("none"))), (GetC(GetC(D_5438, "snout", ref _ic5448[3191]), "sw", ref _ic5448[3192]) is var _t5859 && Truthy(_t5859) ? _t5859 : ((V)(0D)))), GetC(pg_5458, "head", ref _ic5448[3193])), ref _ic5448[3194]);
SetC(E_5459, "snoutN", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[138], _ln[138], Call(CF_5457, V.Undef, ((GetC(GetC(D_5438, "snout", ref _ic5448[3195]), "nose", ref _ic5448[3196]) is var _t5860 && !Truthy(_t5860) ? _t5860 : GetC(GetC(GetC(D_5438, "snout", ref _ic5448[3197]), "nose", ref _ic5448[3198]), "fill", ref _ic5448[3199])) is var _t5861 && Truthy(_t5861) ? _t5861 : ((V)("#3a2340"))))), GetC(pg_5458, "head", ref _ic5448[3200])), ref _ic5448[3201]);
SetC(E_5459, "snoutH", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[139], _ln[139], ((V)("#ffffff"))), GetC(pg_5458, "head", ref _ic5448[3202])), ref _ic5448[3203]);
}
SetC(E_5459, "armT", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5453[718], Fn((V _arrowThis5869, int _argc5862, V i_5868, V _a5865, V _a5866, V _a5867, V[] _rest5863) => {
IC[] _ic5870 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[140], _ln[140], ((V)("none")), GetC(GetC(D_5438, "c", ref _ic5870[3204]), "arm", ref _ic5870[3205]), ((V)("round")), ((V)(0D))), GetK(pg_5458, ((V)((Truthy(i_5868) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5448[3206]);
SetC(E_5459, "arms", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5453[719], Fn((V _arrowThis5878, int _argc5871, V i_5877, V _a5874, V _a5875, V _a5876, V[] _rest5872) => {
IC[] _ic5879 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[141], _ln[141], Call(CF_5457, V.Undef, GetC(GetC(D_5438, "c", ref _ic5879[3207]), "armFill", ref _ic5879[3208]))), GetK(pg_5458, ((V)((Truthy(i_5877) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5448[3209]);
if (Truthy((GetC(D_5438, "wing", ref _ic5448[3210]) is var _t5880 && !Truthy(_t5880) ? _t5880 : GetC(GetC(D_5438, "wing", ref _ic5448[3211]), "f", ref _ic5448[3212])))) {
SetC(E_5459, "wingF", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5453[720], Fn((V _arrowThis5888, int _argc5881, V i_5887, V _a5884, V _a5885, V _a5886, V[] _rest5882) => {
IC[] _ic5889 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[142], _ln[142], ((V)("none")), (GetC(GetC(D_5438, "wing", ref _ic5889[3213]), "fc", ref _ic5889[3214]) is var _t5890 && Truthy(_t5890) ? _t5890 : ((V)("#e8b43a"))), (GetC(GetC(D_5438, "wing", ref _ic5889[3215]), "sw", ref _ic5889[3216]) is var _t5891 && Truthy(_t5891) ? _t5891 : ((V)(0.5))), ((V)("round"))), GetK(pg_5458, ((V)((Truthy(i_5887) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5448[3217]);
}
SetC(E_5459, "crown", InvokeC((GetC(D_5438, "crown", ref _ic5448[3222]) is var _t5903 && Truthy(_t5903) ? _t5903 : Arr()), "map", ref _mc5453[721], Fn((V _arrowThis5899, int _argc5892, V h_5898, V _a5895, V _a5896, V _a5897, V[] _rest5893) => {
IC[] _ic5900 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[143], _ln[143], Call(CF_5457, V.Undef, GetC(h_5898, "fill", ref _ic5900[3218])), (GetC(h_5898, "stroke", ref _ic5900[3219]) is var _t5901 && Truthy(_t5901) ? _t5901 : ((V)("none"))), (GetC(h_5898, "sw", ref _ic5900[3220]) is var _t5902 && Truthy(_t5902) ? _t5902 : ((V)(0D)))), GetC(pg_5458, "head", ref _ic5900[3221]));
}, 1, "", true)), ref _ic5448[3223]);
SetC(E_5459, "pup", InvokeC((GetC(D_5438, "pup", ref _ic5448[3231]) is var _t5916 && Truthy(_t5916) ? _t5916 : Arr()), "map", ref _mc5453[722], Fn((V _arrowThis5911, int _argc5904, V h_5910, V _a5907, V _a5908, V _a5909, V[] _rest5905) => {
IC[] _ic5912 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), (Truthy((GetC(h_5910, "stroke", ref _ic5912[3228]) is var _t5915 && !Truthy(_t5915) ? _t5915 : (!(Truthy(GetC(h_5910, "fill", ref _ic5912[3229]))) ? V.True : V.False))) ? Lit(ref _sh[144], _ln[144], ((V)("none")), GetC(h_5910, "stroke", ref _ic5912[3224]), (GetC(h_5910, "sw", ref _ic5912[3225]) is var _t5913 && Truthy(_t5913) ? _t5913 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[145], _ln[145], Call(CF_5457, V.Undef, GetC(h_5910, "fill", ref _ic5912[3226])), (GetC(h_5910, "op", ref _ic5912[3227]) is var _t5914 && Truthy(_t5914) ? _t5914 : ((V)(1D))))), GetC(pg_5458, "pup", ref _ic5912[3230]));
}, 1, "", true)), ref _ic5448[3232]);
if (!(Truthy(GetC(D_5438, "tail", ref _ic5448[3233])))) {
SetC(GetC(GetC(pg_5458, "tail", ref _ic5448[3234]), "style", ref _ic5448[3235]), "display", ((V)("none")), ref _ic5448[3236]);
}
if (SEq(GetC(D_5438, "muzzle", ref _ic5448[3237]), V.Null)) {
SetC(GetC(GetC(E_5459, "muzzle", ref _ic5448[3238]), "style", ref _ic5448[3239]), "display", ((V)("none")), ref _ic5448[3240]);
}
if (SEq(GetC(D_5438, "nose", ref _ic5448[3241]), V.Null)) {
SetC(GetC(GetC(E_5459, "nose", ref _ic5448[3242]), "style", ref _ic5448[3243]), "display", ((V)("none")), ref _ic5448[3244]);
}
SetC(E_5459, "clip", InvokeC(svg_5443, "querySelector", ref _mc5453[723], ((V)(JsStrBuf.Begin().S("#fc").V(u_5439).S(" path").End()))), ref _ic5448[3245]);
SetC(I_5441, "fxG", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, svg_5443), ref _ic5448[3246]);
{ V _t5917 = (GetC(D_5438, "tail", ref _ic5448[3247]) is var _t5918 && Truthy(_t5918) ? _t5918 : Arr(Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D)))));
{ V _t5919 = ListOf(_t5917);
{ V _t5920 = GetIdx(_t5919, 0D);
t0_5462 = _t5920; }
{ V _t5921 = GetIdx(_t5919, 1D);
t1_5463 = _t5921; }
{ V _t5922 = GetIdx(_t5919, 2D);
t2_5464 = _t5922; }
{ V _t5923 = GetIdx(_t5919, 3D);
t3_5465 = _t5923; }
} }
cub_5466 = Fn((V _arrowThis5935, int _argc5924, V a_5930, V b_5931, V c_5932, V d_5933, V[] _rest5925) => {
double m_5936 = 0;
V t_5934 = default;
t_5934 = (_argc5924 > 4 ? _rest5925[0] : V.Undef);
m_5936 = (1D - ToNum(t_5934));
return ((V)(((((((m_5936 * m_5936) * m_5936) * ToNum(a_5930)) + ((((3D * m_5936) * m_5936) * ToNum(t_5934)) * ToNum(b_5931))) + ((((3D * m_5936) * ToNum(t_5934)) * ToNum(t_5934)) * ToNum(c_5932))) + (((ToNum(t_5934) * ToNum(t_5934)) * ToNum(t_5934)) * ToNum(d_5933)))));
return default;
}, 5, "", true);
SetC(I_5441, "furH", (Truthy(GetC(D_5438, "headD", ref _ic5448[3250])) ? Call(furRing_30, V.Undef, GetC(D_5438, "headD", ref _ic5448[3248]), GetC(D_5438, "head", ref _ic5448[3249])) : V.Null), ref _ic5448[3251]);
SetC(I_5441, "furB", (Truthy((GetC(D_5438, "bodyD", ref _ic5448[3254]) is var _t5937 && !Truthy(_t5937) ? _t5937 : (!(Truthy(GetC(D_5438, "body3", ref _ic5448[3255]))) ? V.True : V.False))) ? Call(furRing_30, V.Undef, GetC(D_5438, "bodyD", ref _ic5448[3252]), GetC(D_5438, "body", ref _ic5448[3253])) : V.Null), ref _ic5448[3256]);
SetC(I_5441, "RG", Lit(ref _sh[155], _ln[155], (Truthy(GetC(D_5438, "bodyD", ref _ic5448[3262])) ? Call(parsePath_26, V.Undef, GetC(D_5438, "bodyD", ref _ic5448[3257])) : Call(ellS_27, V.Undef, GetI(GetC(D_5438, "body", ref _ic5448[3258]), 0), GetI(GetC(D_5438, "body", ref _ic5448[3259]), 1), GetI(GetC(D_5438, "body", ref _ic5448[3260]), 2), GetI(GetC(D_5438, "body", ref _ic5448[3261]), 3), ((V)(0D)), ((V)(16D)))), (Truthy(GetC(D_5438, "headD", ref _ic5448[3269])) ? Call(parsePath_26, V.Undef, GetC(D_5438, "headD", ref _ic5448[3263])) : Call(ellS_27, V.Undef, GetI(GetC(D_5438, "head", ref _ic5448[3264]), 0), GetI(GetC(D_5438, "head", ref _ic5448[3265]), 1), GetI(GetC(D_5438, "head", ref _ic5448[3266]), 2), (GetI(GetC(D_5438, "head", ref _ic5448[3267]), 3) is var _t5938 && Truthy(_t5938) ? _t5938 : GetI(GetC(D_5438, "head", ref _ic5448[3268]), 2)), ((V)(0D)), ((V)(16D)))), (SEq(GetC(D_5438, "muzzle", ref _ic5448[3271]), V.Null) ? Arr() : CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread(InvokeC((GetC(D_5438, "muzzle", ref _ic5448[3270]) is var _t5939 && Truthy(_t5939) ? _t5939 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D)))), "slice", ref _mc5453[724], ((V)(0D)), ((V)(4D)))).Add(((V)(0D))).Add(((V)(12D))).V)), (Truthy(GetC(D_5438, "mane", ref _ic5448[3274])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5438, "mane", ref _ic5448[3272]), "d", ref _ic5448[3273])) : V.Null), (Truthy((GetC(D_5438, "mane", ref _ic5448[3281]) is var _t6037 && !Truthy(_t6037) ? _t6037 : GetC(GetC(D_5438, "mane", ref _ic5448[3282]), "spiky", ref _ic5448[3283]))) ? Call(Fn((V _arrowThis5946, int _argc5940, V _a5942, V _a5943, V _a5944, V _a5945, V[] _rest5941) => {
MC[] _mc5967 = _mc;
IC[] _ic5957 = _ic;
V C_5947 = default;
V P_5948 = default;
double avg_5949 = 0;
V tips_5950 = default;
V vals_5951 = default;
double rt_5952 = 0;
double rb_5953 = 0;
V n_5954 = default;
V th_5955 = default;
V list_5956 = default;
C_5947 = (GetC(GetC(D_5438, "mane", ref _ic5957[3275]), "c", ref _ic5957[3276]) is var _t5958 && Truthy(_t5958) ? _t5958 : Arr(GetI(GetC(D_5438, "head", ref _ic5957[3277]), 0), GetI(GetC(D_5438, "head", ref _ic5957[3278]), 1)));
P_5948 = InvokeC(Call(flat_34, V.Undef, Call(parsePath_26, V.Undef, GetC(GetC(D_5438, "mane", ref _ic5957[3279]), "d", ref _ic5957[3280])), ((V)(1D))), "map", ref _mc5967[725], FnTup((V _arrowThis5966, int _argc5959, V p_5965, V _a5962, V _a5963, V _a5964, V[] _rest5960) => {
return new Tup(((V)(FdLibm.Atan2((ToNum(GetI(p_5965, 1)) - ToNum(GetI(C_5947, 1))), (ToNum(GetI(p_5965, 0)) - ToNum(GetI(C_5947, 0)))))), ((V)(Hypot((ToNum(GetI(p_5965, 0)) - ToNum(GetI(C_5947, 0))), (ToNum(GetI(p_5965, 1)) - ToNum(GetI(C_5947, 1)))))));
}, 1, "", true));
avg_5949 = (ToNum(InvokeC(P_5948, "reduce", ref _mc5967[726], Fn((V _arrowThis5976, int _argc5968, V a_5974, V q_5975, V _a5972, V _a5973, V[] _rest5969) => {
return Add(a_5974, GetI(q_5975, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_5948)));
tips_5950 = InvokeC(P_5948, "filter", ref _mc5967[727], Fn((V _arrowThis5984, int _argc5977, V q_5983, V _a5980, V _a5981, V _a5982, V[] _rest5978) => {
return (GtN(GetI(q_5983, 1), avg_5949) ? V.True : V.False);
}, 1, "", true));
vals_5951 = InvokeC(P_5948, "filter", ref _mc5967[728], Fn((V _arrowThis5992, int _argc5985, V q_5991, V _a5988, V _a5989, V _a5990, V[] _rest5986) => {
return (LeN(GetI(q_5991, 1), avg_5949) ? V.True : V.False);
}, 1, "", true));
rt_5952 = (ToNum(InvokeC(tips_5950, "reduce", ref _mc5967[729], Fn((V _arrowThis6001, int _argc5993, V a_5999, V q_6000, V _a5997, V _a5998, V[] _rest5994) => {
return Add(a_5999, GetI(q_6000, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(tips_5950)));
rb_5953 = (ToNum(InvokeC(vals_5951, "reduce", ref _mc5967[730], Fn((V _arrowThis6010, int _argc6002, V a_6008, V q_6009, V _a6006, V _a6007, V[] _rest6003) => {
return Add(a_6008, GetI(q_6009, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(vals_5951)));
n_5954 = GetLen(tips_5950);
th_5955 = InvokeC(tips_5950, "map", ref _mc5967[731], Fn((V _arrowThis6018, int _argc6011, V q_6017, V _a6014, V _a6015, V _a6016, V[] _rest6012) => {
return GetI(q_6017, 0);
}, 1, "", true));
list_5956 = Arr();
InvokeC(Arr(Arr(((V)(90D)), ((V)(1D)), ((V)(0D))), Arr(((V)(58D)), ((V)(0.8)), ((V)(0.5))), Arr(((V)(28D)), ((V)(0.45)), ((V)(0D)))), "forEach", ref _mc5967[733], Fn((V _arrowThis6032, int _argc6019, V _a6021, V _a6022, V _a6023, V _a6024, V[] _rest6020) => {
MC[] _mc6036 = _mc;
double m_6033 = 0;
V tq_6027 = default;
V f_6029 = default;
V off_6031 = default;
{ V _t6025 = ListOf(_a6021);
{ V _t6026 = GetIdx(_t6025, 0D);
tq_6027 = _t6026; }
{ V _t6028 = GetIdx(_t6025, 1D);
f_6029 = _t6028; }
{ V _t6030 = GetIdx(_t6025, 2D);
off_6031 = _t6030; }
}
m_6033 = Max(3D, Round((ToNum(n_5954) * ToNum(f_6029))));
{
double k_6034 = 0;
k_6034 = 0D;
while (true) {
if (!((k_6034 < m_6033))) break;
PushC(list_5956, ref _mc6036[732], Lit(ref _sh[146], _ln[146], ((V)((ToNum(tq_6027) * D2R_11))), Add(((V)(((ToNum(Add(((V)(k_6034)), off_6031)) / m_6033) * TAU_12))), (SEqN(f_6029, 1D) ? GetI(th_5955, 0) : ((V)(0D))))));
k_6034++;
}
}
return default;
}, 1, "", true));
PushC(list_5956, ref _mc5967[734], Lit(ref _sh[147], _ln[147], ((V)(0D)), ((V)(0D))));
return Lit(ref _sh[148], _ln[148], C_5947, ((V)(rt_5952)), ((V)(rb_5953)), ((V)(((rb_5953 * FdLibm.Sin((System.Math.PI / ToNum(n_5954)))) * 1.05))), list_5956);
return default;
}, 0, "", true), V.Undef) : V.Null), InvokeC((GetC(D_5438, "headExtra", ref _ic5448[3285]) is var _t6047 && Truthy(_t6047) ? _t6047 : Arr()), "map", ref _mc5453[735], Fn((V _arrowThis6045, int _argc6038, V h_6044, V _a6041, V _a6042, V _a6043, V[] _rest6039) => {
IC[] _ic6046 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_6044, "d", ref _ic6046[3284]));
}, 1, "", true)), InvokeC((GetC(D_5438, "crown", ref _ic5448[3287]) is var _t6057 && Truthy(_t6057) ? _t6057 : Arr()), "map", ref _mc5453[736], Fn((V _arrowThis6055, int _argc6048, V h_6054, V _a6051, V _a6052, V _a6053, V[] _rest6049) => {
IC[] _ic6056 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_6054, "d", ref _ic6056[3286]));
}, 1, "", true)), InvokeC((GetC(D_5438, "pup", ref _ic5448[3289]) is var _t6067 && Truthy(_t6067) ? _t6067 : Arr()), "map", ref _mc5453[737], Fn((V _arrowThis6065, int _argc6058, V h_6064, V _a6061, V _a6062, V _a6063, V[] _rest6059) => {
IC[] _ic6066 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_6064, "d", ref _ic6066[3288]));
}, 1, "", true)), (SEq(GetC(D_5438, "nose", ref _ic5448[3291]), V.Null) ? Arr() : CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread((GetC(D_5438, "nose", ref _ic5448[3290]) is var _t6068 && Truthy(_t6068) ? _t6068 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))))).Add(((V)(0D))).Add(((V)(8D))).V)), (Truthy(GetC(D_5438, "noseHL", ref _ic5448[3293])) ? CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread(GetC(D_5438, "noseHL", ref _ic5448[3292])).Add(((V)(0D))).Add(((V)(6D))).V) : V.Null), (Truthy(GetC(D_5438, "bellyD", ref _ic5448[3301])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5438, "bellyD", ref _ic5448[3294]), "d", ref _ic5448[3295])) : (Truthy(GetC(D_5438, "belly", ref _ic5448[3300])) ? Call(ellS_27, V.Undef, GetI(GetC(D_5438, "belly", ref _ic5448[3296]), 0), GetI(GetC(D_5438, "belly", ref _ic5448[3297]), 1), GetI(GetC(D_5438, "belly", ref _ic5448[3298]), 2), GetI(GetC(D_5438, "belly", ref _ic5448[3299]), 3), ((V)(0D)), ((V)(12D))) : V.Null)), (Truthy(GetC(D_5438, "collar", ref _ic5448[3304])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5438, "collar", ref _ic5448[3302]), "d", ref _ic5448[3303])) : V.Null), InvokeC((GetC(D_5438, "faceExtra", ref _ic5448[3306]) is var _t6078 && Truthy(_t6078) ? _t6078 : Arr()), "map", ref _mc5453[738], Fn((V _arrowThis6076, int _argc6069, V fe_6075, V _a6072, V _a6073, V _a6074, V[] _rest6070) => {
IC[] _ic6077 = _ic;
return Call(parsePath_26, V.Undef, GetC(fe_6075, "d", ref _ic6077[3305]));
}, 1, "", true)), InvokeC((GetC(D_5438, "faceExtra", ref _ic5448[3314]) is var _t6113 && Truthy(_t6113) ? _t6113 : Arr()), "map", ref _mc5453[741], Fn((V _arrowThis6086, int _argc6079, V fe_6085, V _a6082, V _a6083, V _a6084, V[] _rest6080) => {
MC[] _mc6103 = _mc;
IC[] _ic6102 = _ic;
V P_6087 = default;
V hx_6088 = default;
V hy_6089 = default;
V rx_6090 = default;
V ry_6091 = default;
P_6087 = InvokeC(Call(parsePath_26, V.Undef, GetC(fe_6085, "d", ref _ic6102[3308])), "flatMap", ref _mc6103[739], Fn((V _arrowThis6099, int _argc6092, V g_6098, V _a6095, V _a6096, V _a6097, V[] _rest6093) => {
IC[] _ic6100 = _ic;
return (GetC(g_6098, "p", ref _ic6100[3307]) is var _t6101 && Truthy(_t6101) ? _t6101 : Arr());
}, 1, "", true));
hx_6088 = GetI(GetC(D_5438, "head", ref _ic6102[3309]), 0);
hy_6089 = GetI(GetC(D_5438, "head", ref _ic6102[3310]), 1);
rx_6090 = GetI(GetC(D_5438, "head", ref _ic6102[3311]), 2);
ry_6091 = (GetI(GetC(D_5438, "head", ref _ic6102[3312]), 3) is var _t6104 && Truthy(_t6104) ? _t6104 : GetI(GetC(D_5438, "head", ref _ic6102[3313]), 2));
return InvokeC(P_6087, "some", ref _mc6103[740], Fn((V _arrowThis6112, int _argc6105, V p_6111, V _a6108, V _a6109, V _a6110, V[] _rest6106) => {
return (((Pow(((ToNum(GetI(p_6111, 0)) - ToNum(hx_6088)) / ToNum(rx_6090)), 2D) + Pow(((ToNum(GetI(p_6111, 1)) - ToNum(hy_6089)) / ToNum(ry_6091)), 2D)) > 0.8) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true)), InvokeC((GetC(D_5438, "faceExtra", ref _ic5448[3317]) is var _t6153 && Truthy(_t6153) ? _t6153 : Arr()), "map", ref _mc5453[745], FnTup((V _arrowThis6121, int _argc6114, V fe_6120, V _a6117, V _a6118, V _a6119, V[] _rest6115) => {
MC[] _mc6134 = _mc;
IC[] _ic6133 = _ic;
V P_6122 = default;
P_6122 = InvokeC(Call(parsePath_26, V.Undef, GetC(fe_6120, "d", ref _ic6133[3316])), "flatMap", ref _mc6134[742], Fn((V _arrowThis6130, int _argc6123, V g_6129, V _a6126, V _a6127, V _a6128, V[] _rest6124) => {
IC[] _ic6131 = _ic;
return (GetC(g_6129, "p", ref _ic6131[3315]) is var _t6132 && Truthy(_t6132) ? _t6132 : Arr());
}, 1, "", true));
return new Tup(((V)((ToNum(InvokeC(P_6122, "reduce", ref _mc6134[743], Fn((V _arrowThis6143, int _argc6135, V a_6141, V p_6142, V _a6139, V _a6140, V[] _rest6136) => {
return Add(a_6141, GetI(p_6142, 0));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_6122))))), ((V)((ToNum(InvokeC(P_6122, "reduce", ref _mc6134[744], Fn((V _arrowThis6152, int _argc6144, V a_6150, V p_6151, V _a6148, V _a6149, V[] _rest6145) => {
return Add(a_6150, GetI(p_6151, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_6122))))));
return default;
}, 1, "", true)), InvokeC(GetC(D_5438, "feet", ref _ic5448[3318]), "map", ref _mc5453[746], Fn((V _arrowThis6165, int _argc6154, V _a6156, V _a6157, V _a6158, V _a6159, V[] _rest6155) => {
V x_6162 = default;
V y_6164 = default;
{ V _t6160 = ListOf(_a6156);
{ V _t6161 = GetIdx(_t6160, 0D);
x_6162 = _t6161; }
{ V _t6163 = GetIdx(_t6160, 1D);
y_6164 = _t6163; }
}
return Lit(ref _sh[149], _ln[149], x_6162, y_6164);
}, 1, "", true)), (Truthy(GetC(D_5438, "web", ref _ic5448[3321])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5438, "web", ref _ic5448[3319]), "d", ref _ic5448[3320])) : V.Null), (Truthy(GetC(D_5438, "wing", ref _ic5448[3324])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5438, "wing", ref _ic5448[3322]), "d", ref _ic5448[3323])) : V.Null), (Truthy((GetC(D_5438, "wing", ref _ic5448[3327]) is var _t6166 && !Truthy(_t6166) ? _t6166 : GetC(GetC(D_5438, "wing", ref _ic5448[3328]), "f", ref _ic5448[3329]))) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5438, "wing", ref _ic5448[3325]), "f", ref _ic5448[3326])) : V.Null), (Truthy((GetC(D_5438, "web", ref _ic5448[3332]) is var _t6167 && !Truthy(_t6167) ? _t6167 : GetC(GetC(D_5438, "web", ref _ic5448[3333]), "toes", ref _ic5448[3334]))) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5438, "web", ref _ic5448[3330]), "toes", ref _ic5448[3331])) : V.Null), InvokeC(GetC(D_5438, "ears", ref _ic5448[3344]), "map", ref _mc5453[747], Fn((V _arrowThis6175, int _argc6168, V e_6174, V _a6171, V _a6172, V _a6173, V[] _rest6169) => {
IC[] _ic6180 = _ic;
double vx_6176 = 0;
double vy_6177 = 0;
double len_6178 = 0;
V q_6179 = default;
vx_6176 = (ToNum(GetI(GetC(e_6174, "tip", ref _ic6180[3335]), 0)) - ToNum(GetI(GetC(e_6174, "pivot", ref _ic6180[3336]), 0)));
vy_6177 = (ToNum(GetI(GetC(e_6174, "tip", ref _ic6180[3337]), 1)) - ToNum(GetI(GetC(e_6174, "pivot", ref _ic6180[3338]), 1)));
len_6178 = Hypot(vx_6176, vy_6177);
q_6179 = Object_assign(NewObj(0).V, e_6174, Lit(ref _sh[150], _ln[150], Call(parsePath_26, V.Undef, GetC(e_6174, "d", ref _ic6180[3339])), (Truthy(GetC(e_6174, "inner", ref _ic6180[3341])) ? Call(parsePath_26, V.Undef, GetC(e_6174, "inner", ref _ic6180[3340])) : V.Null), ((V)((vx_6176 / len_6178))), ((V)((vy_6177 / len_6178))), ((V)(len_6178))));
SetC(q_6179, "S", Call(earSec_39, V.Undef, q_6179, Call(flat_34, V.Undef, GetC(q_6179, "o", ref _ic6180[3342]), ((V)(14D)))), ref _ic6180[3343]);
return q_6179;
return default;
}, 1, "", true)), InvokeC(GetC(D_5438, "arms", ref _ic5448[3350]), "map", ref _mc5453[748], Fn((V _arrowThis6188, int _argc6181, V a_6187, V _a6184, V _a6185, V _a6186, V[] _rest6182) => {
IC[] _ic6189 = _ic;
return Object_assign(NewObj(0).V, a_6187, Lit(ref _sh[151], _ln[151], Call(ellS_27, V.Undef, GetI(GetC(a_6187, "e", ref _ic6189[3345]), 0), GetI(GetC(a_6187, "e", ref _ic6189[3346]), 1), GetI(GetC(a_6187, "e", ref _ic6189[3347]), 2), GetI(GetC(a_6187, "e", ref _ic6189[3348]), 3), GetI(GetC(a_6187, "e", ref _ic6189[3349]), 4), ((V)(8D)))));
}, 1, "", true)), (Truthy((GetC(D_5438, "tail3", ref _ic5448[3354]) is var _t6262 && !Truthy(_t6262) ? _t6262 : (GtN(GetLen(GetC(D_5438, "tail3", ref _ic5448[3355])), 4D) ? V.True : V.False))) ? Call(Fn((V _arrowThis6196, int _argc6190, V _a6192, V _a6193, V _a6194, V _a6195, V[] _rest6191) => {
IC[] _ic6201 = _ic;
V Q_6197 = default;
double m_6198 = 0;
double n_6199 = 0;
V cr_6200 = default;
Q_6197 = GetC(D_5438, "tail3", ref _ic6201[3351]);
m_6198 = (ToNum(GetLen(Q_6197)) - 1D);
n_6199 = (m_6198 * 4D);
cr_6200 = Fn((V _arrowThis6213, int _argc6202, V p0_6208, V p1_6209, V p2_6210, V p3_6211, V[] _rest6203) => {
V t_6212 = default;
t_6212 = (_argc6202 > 4 ? _rest6203[0] : V.Undef);
return ((V)((0.5 * ((((2D * ToNum(p1_6209)) + ((ToNum(p2_6210) - ToNum(p0_6208)) * ToNum(t_6212))) + ((((((2D * ToNum(p0_6208)) - (5D * ToNum(p1_6209))) + (4D * ToNum(p2_6210))) - ToNum(p3_6211)) * ToNum(t_6212)) * ToNum(t_6212))) + (((ToNum(Add(((V)((((3D * ToNum(p1_6209)) - ToNum(p0_6208)) - (3D * ToNum(p2_6210))))), p3_6211)) * ToNum(t_6212)) * ToNum(t_6212)) * ToNum(t_6212))))));
}, 5, "", true);
return Array_from(Lit(ref _sh[152], _ln[152], ((V)((n_6199 + 1D)))), Fn((V _arrowThis6222, int _argc6214, V __6220, V i_6221, V _a6218, V _a6219, V[] _rest6215) => {
double u_6223 = 0;
double j_6224 = 0;
double t_6225 = 0;
V A_6226 = default;
V B_6227 = default;
V C_6228 = default;
V E2_6229 = default;
u_6223 = Min((ToNum(i_6221) / 4D), (m_6198 - 0.000001));
j_6224 = System.Math.Floor(u_6223);
t_6225 = (u_6223 - j_6224);
A_6226 = GetIdx(Q_6197, Max(0D, (j_6224 - 1D)));
B_6227 = GetIdx(Q_6197, j_6224);
C_6228 = GetIdx(Q_6197, (j_6224 + 1D));
E2_6229 = GetIdx(Q_6197, Min(m_6198, (j_6224 + 2D)));
return Arr(Call(cr_6200, V.Undef, GetI(A_6226, 0), GetI(B_6227, 0), GetI(C_6228, 0), GetI(E2_6229, 0), ((V)(t_6225))), Call(cr_6200, V.Undef, GetI(A_6226, 1), GetI(B_6227, 1), GetI(C_6228, 1), GetI(E2_6229, 1), ((V)(t_6225))), ((V)((ToNum(i_6221) / n_6199))), Call(cr_6200, V.Undef, GetI(A_6226, 2), GetI(B_6227, 2), GetI(C_6228, 2), GetI(E2_6229, 2), ((V)(t_6225))));
return default;
}, 2, "", true));
return default;
}, 0, "", true), V.Undef) : (Truthy(GetC(D_5438, "tail3", ref _ic5448[3353])) ? Array_from(Lit(ref _sh[153], _ln[153], ((V)(16D))), Fn((V _arrowThis6238, int _argc6230, V __6236, V i_6237, V _a6234, V _a6235, V[] _rest6231) => {
IC[] _ic6245 = _ic;
double s_6239 = 0;
V a_6240 = default;
V b_6241 = default;
V c_6242 = default;
V d_6243 = default;
s_6239 = (ToNum(i_6237) / 15D);
{ V _t6244 = GetC(D_5438, "tail3", ref _ic6245[3352]);
{ V _t6246 = ListOf(_t6244);
{ V _t6247 = GetIdx(_t6246, 0D);
a_6240 = _t6247; }
{ V _t6248 = GetIdx(_t6246, 1D);
b_6241 = _t6248; }
{ V _t6249 = GetIdx(_t6246, 2D);
c_6242 = _t6249; }
{ V _t6250 = GetIdx(_t6246, 3D);
d_6243 = _t6250; }
} }
return Arr(Call(cub_5466, V.Undef, GetI(a_6240, 0), GetI(b_6241, 0), GetI(c_6242, 0), GetI(d_6243, 0), ((V)(s_6239))), Call(cub_5466, V.Undef, GetI(a_6240, 1), GetI(b_6241, 1), GetI(c_6242, 1), GetI(d_6243, 1), ((V)(s_6239))), ((V)(s_6239)), Call(cub_5466, V.Undef, GetI(a_6240, 2), GetI(b_6241, 2), GetI(c_6242, 2), GetI(d_6243, 2), ((V)(s_6239))));
return default;
}, 2, "", true)) : Array_from(Lit(ref _sh[154], _ln[154], ((V)(14D))), Fn((V _arrowThis6259, int _argc6251, V __6257, V i_6258, V _a6255, V _a6256, V[] _rest6252) => {
double s_6260 = 0;
double ins_6261 = 0;
s_6260 = (ToNum(i_6258) / 13D);
ins_6261 = ((1D - H417((s_6260 / 0.18))) * 3.2);
return Arr(((V)((ToNum(Call(cub_5466, V.Undef, GetI(t0_5462, 0), GetI(t1_5463, 0), GetI(t2_5464, 0), GetI(t3_5465, 0), ((V)(s_6260)))) - ins_6261))), Add(Call(cub_5466, V.Undef, GetI(t0_5462, 1), GetI(t1_5463, 1), GetI(t2_5464, 1), GetI(t3_5465, 1), ((V)(s_6260))), ((V)((ins_6261 * 0.25)))), ((V)(s_6260)), ((V)(((-9D) - (9D * Pow(s_6260, 0.9))))));
return default;
}, 2, "", true)))), Call(parsePath_26, V.Undef, GetC(D_5438, "stripes", ref _ic5448[3356])), Call(parsePath_26, V.Undef, GetC(D_5438, "back", ref _ic5448[3357])), InvokeC(GetC(D_5438, "whiskers", ref _ic5448[3358]), "map", ref _mc5453[749], parsePath_26), InvokeC((GetC(D_5438, "tufts", ref _ic5448[3360]) is var _t6272 && Truthy(_t6272) ? _t6272 : Arr()), "map", ref _mc5453[750], Fn((V _arrowThis6270, int _argc6263, V t_6269, V _a6266, V _a6267, V _a6268, V[] _rest6264) => {
IC[] _ic6271 = _ic;
return Call(parsePath_26, V.Undef, GetC(t_6269, "d", ref _ic6271[3359]));
}, 1, "", true)), InvokeC((GetC(D_5438, "crest", ref _ic5448[3362]) is var _t6282 && Truthy(_t6282) ? _t6282 : Arr()), "map", ref _mc5453[751], Fn((V _arrowThis6280, int _argc6273, V c_6279, V _a6276, V _a6277, V _a6278, V[] _rest6274) => {
IC[] _ic6281 = _ic;
return Call(parsePath_26, V.Undef, GetC(c_6279, "d", ref _ic6281[3361]));
}, 1, "", true))), ref _ic5448[3363]);
if (Truthy(((GetC(D_5438, "mane", ref _ic5448[3364]) is var _t6283 && !Truthy(_t6283) ? _t6283 : GetC(GetC(D_5438, "mane", ref _ic5448[3365]), "hog", ref _ic5448[3366])) is var _t6284 && !Truthy(_t6284) ? _t6284 : GetC(GetC(GetC(D_5438, "mane", ref _ic5448[3367]), "hog", ref _ic5448[3368]), "coat", ref _ic5448[3369])))) {
V K_6285 = default;
V CT_6286 = default;
V HF_6287 = default;
V sa_6288 = default;
V pool_6289 = default;
V mB_6290 = default;
V back_6291 = default;
V mBF_6292 = default;
V bodyF_6293 = default;
V mHF_6294 = default;
V headF_6295 = default;
K_6285 = SetC(GetC(I_5441, "RG", ref _ic5448[3370]), "coat", Call(coatBuild_74, V.Undef, D_5438), ref _ic5448[3371]);
CT_6286 = GetC(GetC(GetC(D_5438, "mane", ref _ic5448[3372]), "hog", ref _ic5448[3373]), "coat", ref _ic5448[3374]);
HF_6287 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5439).S(")").End()));
sa_6288 = Lit(ref _sh[156], _ln[156], HF_6287, ((GetC(CT_6286, "stroke", ref _ic5448[3375]) is var _t6296 && Truthy(_t6296) ? _t6296 : GetC(GetC(D_5438, "mane", ref _ic5448[3376]), "stroke", ref _ic5448[3377])) is var _t6297 && Truthy(_t6297) ? _t6297 : ((V)("none"))), (!GetC(CT_6286, "sw", ref _ic5448[3381]).IsNullish ? GetC(CT_6286, "sw", ref _ic5448[3378]) : (GetC(GetC(D_5438, "mane", ref _ic5448[3379]), "sw", ref _ic5448[3380]) is var _t6298 && Truthy(_t6298) ? _t6298 : ((V)(0D)))), ((V)("round")), ((V)("round")));
pool_6289 = Fn((V _arrowThis6307, int _argc6299, V par_6305, V n_6306, V _a6303, V _a6304, V[] _rest6300) => {
return Array_from(Lit(ref _sh[157], _ln[157], n_6306), Fn((V _arrowThis6314, int _argc6308, V _a6310, V _a6311, V _a6312, V _a6313, V[] _rest6309) => {
IC[] _ic6316 = _ic;
V g_6315 = default;
g_6315 = Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, par_6305);
Call(mk_40, V.Undef, ((V)("path")), sa_6288, g_6315);
Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[158], _ln[158], (GetC(CT_6286, "tip", ref _ic6316[3382]) is var _t6317 && Truthy(_t6317) ? _t6317 : ((V)("#f3e2c4"))), ((V)("none"))), g_6315);
return g_6315;
return default;
}, 0, "", true));
}, 2, "", true);
SetC(GetC(GetC(E_5459, "mane", ref _ic5448[3383]), "style", ref _ic5448[3384]), "display", ((V)("none")), ref _ic5448[3385]);
mB_6290 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[159], _ln[159], HF_6287), GetC(pg_5458, "mane", ref _ic5448[3386]));
back_6291 = Call(pool_6289, V.Undef, GetC(pg_5458, "mane", ref _ic5448[3387]), GetLen(GetC(K_6285, "sp", ref _ic5448[3388])));
mBF_6292 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[160], _ln[160], HF_6287), GetC(pg_5458, "coatB", ref _ic5448[3389]));
bodyF_6293 = Call(pool_6289, V.Undef, GetC(pg_5458, "coatB", ref _ic5448[3390]), GetC(K_6285, "nB", ref _ic5448[3391]));
mHF_6294 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[161], _ln[161], HF_6287), GetC(pg_5458, "maneF", ref _ic5448[3392]));
headF_6295 = Call(pool_6289, V.Undef, GetC(pg_5458, "maneF", ref _ic5448[3393]), GetC(K_6285, "nH", ref _ic5448[3394]));
SetC(E_5459, "coat", Lit(ref _sh[162], _ln[162], mB_6290, back_6291, mBF_6292, bodyF_6293, mHF_6294, headF_6295), ref _ic5448[3395]);
} else {
if (Truthy((GetC(D_5438, "mane", ref _ic5448[3396]) is var _t6318 && !Truthy(_t6318) ? _t6318 : GetC(GetC(D_5438, "mane", ref _ic5448[3397]), "hog", ref _ic5448[3398])))) {
V n_6319 = default;
V HF_6320 = default;
V sa_6321 = default;
V pool_6322 = default;
SetC(GetC(I_5441, "RG", ref _ic5448[3399]), "hog", Call(hogBuild_75, V.Undef, D_5438), ref _ic5448[3400]);
n_6319 = GetLen(GetC(GetC(GetC(I_5441, "RG", ref _ic5448[3401]), "hog", ref _ic5448[3402]), "sp", ref _ic5448[3403]));
HF_6320 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5439).S(")").End()));
sa_6321 = Lit(ref _sh[163], _ln[163], HF_6320, (GetC(GetC(D_5438, "mane", ref _ic5448[3404]), "stroke", ref _ic5448[3405]) is var _t6323 && Truthy(_t6323) ? _t6323 : ((V)("none"))), (GetC(GetC(D_5438, "mane", ref _ic5448[3406]), "sw", ref _ic5448[3407]) is var _t6324 && Truthy(_t6324) ? _t6324 : ((V)(0D))), ((V)("round")), ((V)("round")));
pool_6322 = Fn((V _arrowThis6332, int _argc6325, V par_6331, V _a6328, V _a6329, V _a6330, V[] _rest6326) => {
return Array_from(Lit(ref _sh[164], _ln[164], n_6319), Fn((V _arrowThis6339, int _argc6333, V _a6335, V _a6336, V _a6337, V _a6338, V[] _rest6334) => {
return Call(mk_40, V.Undef, ((V)("path")), sa_6321, par_6331);
}, 0, "", true));
}, 1, "", true);
SetC(GetC(GetC(E_5459, "mane", ref _ic5448[3408]), "style", ref _ic5448[3409]), "display", ((V)("none")), ref _ic5448[3410]);
SetC(E_5459, "hog", Lit(ref _sh[167], _ln[167], Call(pool_6322, V.Undef, GetC(pg_5458, "mane", ref _ic5448[3411])), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[165], _ln[165], HF_6320), GetC(pg_5458, "mane", ref _ic5448[3412])), Call(pool_6322, V.Undef, GetC(pg_5458, "mane", ref _ic5448[3413])), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[166], _ln[166], HF_6320), GetC(pg_5458, "maneF", ref _ic5448[3414])), Call(pool_6322, V.Undef, GetC(pg_5458, "maneF", ref _ic5448[3415]))), ref _ic5448[3416]);
}
}
}
HFB_5444 = Lit(ref _sh[168], _ln[168], ((V)("cheekL")), ((V)("cheekR")), ((V)("head")), ((V)("head")), ((V)("head")), ((V)("sideR")), ((V)("sideL")), ((V)("sideR")));
holdOf_5445 = Fn((V _arrowThis6348, int _argc6340, V x_6346, V y_6347, V _a6344, V _a6345, V[] _rest6341) => {
IC[] _ic6351 = _ic;
V rg_6349 = default;
JsStrBuf hn_6350 = null;
rg_6349 = Call(region_56, V.Undef, I_5441, x_6346, y_6347);
hn_6350 = JsStrBuf.Local(JsStrBuf.Begin().S("hold_").V(rg_6349).End());
if (Truthy(((GetC(I_5441, "key", ref _ic6351[3417]) is var _t6352 && !Truthy(_t6352) ? _t6352 : (!(Truthy(GetK(STATES_46, ((V)(JsStrBuf.Begin().S(hn_6350.Str).S("@").V(GetC(I_5441, "key", ref _ic6351[3418])).End()))))) ? V.True : V.False)) is var _t6353 && !Truthy(_t6353) ? _t6353 : GetK(HFB_5444, rg_6349)))) {
hn_6350.Set(JsStrBuf.Begin().S("hold_").V(GetK(HFB_5444, rg_6349)).End());
}
return (Truthy((GetC(I_5441, "key", ref _ic6351[3419]) is var _t6354 && !Truthy(_t6354) ? _t6354 : GetK(STATES_46, ((V)(JsStrBuf.Begin().S(hn_6350.Str).S("@").V(GetC(I_5441, "key", ref _ic6351[3420])).End()))))) ? ((V)(hn_6350.Str)) : V.Null);
return default;
}, 2, "", true);
loc_5446 = Fn((V _arrowThis6362, int _argc6355, V e_6361, V _a6358, V _a6359, V _a6360, V[] _rest6356) => {
MC[] _mc6364 = _mc;
IC[] _ic6365 = _ic;
V r_6363 = default;
r_6363 = InvokeC(wrap_5442, "getBoundingClientRect", ref _mc6364[752]);
return Lit(ref _sh[169], _ln[169], r_6363, ((V)((((ToNum(GetC(e_6361, "clientX", ref _ic6365[3421])) - ToNum(GetC(r_6363, "left", ref _ic6365[3422]))) / ToNum(GetC(r_6363, "width", ref _ic6365[3423]))) * 100D))), ((V)((((ToNum(GetC(e_6361, "clientY", ref _ic6365[3424])) - ToNum(GetC(r_6363, "top", ref _ic6365[3425]))) / ToNum(GetC(r_6363, "height", ref _ic6365[3426]))) * 100D))));
return default;
}, 1, "", true);
InvokeC(wrap_5442, "addEventListener", ref _mc5453[754], ((V)("pointermove")), Fn((V _arrowThis6373, int _argc6366, V e_6372, V _a6369, V _a6370, V _a6371, V[] _rest6367) => {
MC[] _mc6378 = _mc;
IC[] _ic6375 = _ic;
V p_6374 = default;
p_6374 = Call(loc_5446, V.Undef, e_6372);
SetC(I_5441, "ptr", Lit(ref _sh[170], _ln[170], ((V)(H419(((ToNum(GetC(p_6374, "x", ref _ic6375[3427])) - 50D) / 42D), (-1D), 1D))), ((V)(H419(((ToNum(GetC(p_6374, "y", ref _ic6375[3428])) - 46D) / 42D), (-1D), 1D)))), ref _ic6375[3429]);
if (Truthy(GetC(I_5441, "down", ref _ic6375[3430]))) {
double dx_6376 = 0;
dx_6376 = (ToNum(GetC(e_6372, "clientX", ref _ic6375[3431])) - ToNum(GetC(GetC(I_5441, "down", ref _ic6375[3432]), "cx", ref _ic6375[3433])));
if (Truthy(GetC(I_5441, "follow", ref _ic6375[3434]))) {
SetC(GetC(I_5441, "down", ref _ic6375[3436]), "lx", GetC(p_6374, "x", ref _ic6375[3435]), ref _ic6375[3437]);
SetC(GetC(I_5441, "down", ref _ic6375[3439]), "ly", GetC(p_6374, "y", ref _ic6375[3438]), ref _ic6375[3440]);
if (Truthy(GetC(I_5441, "holdOn", ref _ic6375[3441]))) {
V hn_6377 = default;
SetC(I_5441, "prsAt", Arr(GetC(p_6374, "x", ref _ic6375[3442]), GetC(p_6374, "y", ref _ic6375[3443])), ref _ic6375[3444]);
hn_6377 = Call(holdOf_5445, V.Undef, GetC(p_6374, "x", ref _ic6375[3445]), GetC(p_6374, "y", ref _ic6375[3446]));
SetC(I_5441, "fPend", (Truthy((hn_6377 is var _t6380 && !Truthy(_t6380) ? _t6380 : (!SEq(hn_6377, GetC(GetC(I_5441, "cur", ref _ic6375[3452]), "name", ref _ic6375[3453])) ? V.True : V.False))) ? (Truthy((GetC(I_5441, "fPend", ref _ic6375[3449]) is var _t6379 && !Truthy(_t6379) ? _t6379 : (SEq(GetC(GetC(I_5441, "fPend", ref _ic6375[3450]), "n", ref _ic6375[3451]), hn_6377) ? V.True : V.False))) ? GetC(I_5441, "fPend", ref _ic6375[3447]) : Lit(ref _sh[171], _ln[171], hn_6377, InvokeC(GV("performance", ref _ic6375[3448]), "now", ref _mc6378[753]))) : V.Null), ref _ic6375[3454]);
}
return default;
}
if (((!(Truthy(GetC(I_5441, "drag", ref _ic6375[3455]))) && !(Truthy(GetC(I_5441, "press", ref _ic6375[3456])))) && (System.Math.Abs(dx_6376) > 10D))) {
SetC(I_5441, "drag", (true ? V.True : V.False), ref _ic6375[3457]);
Call(GV("clearTimeout", ref _ic6375[3460]), V.Undef, GetC(I_5441, "ht", ref _ic6375[3459]));
SetC(I_5441, "spinTw", V.Null, ref _ic6375[3461]);
SetC(I_5441, "spin0", GetC(I_5441, "spinOff", ref _ic6375[3462]), ref _ic6375[3463]);
}
if (Truthy(GetC(I_5441, "drag", ref _ic6375[3464]))) {
SetC(I_5441, "spinOff", Add(GetC(I_5441, "spin0", ref _ic6375[3465]), ((V)(((dx_6376 / ToNum(GetC(GetC(p_6374, "r", ref _ic6375[3466]), "width", ref _ic6375[3467]))) * 360D)))), ref _ic6375[3468]);
}
}
return default;
}, 1, "", true));
InvokeC(wrap_5442, "addEventListener", ref _mc5453[755], ((V)("pointerleave")), Fn((V _arrowThis6387, int _argc6381, V _a6383, V _a6384, V _a6385, V _a6386, V[] _rest6382) => {
IC[] _ic6388 = _ic;
SetC(I_5441, "ptr", V.Null, ref _ic6388[3469]);
return default;
}, 0, "", true));
InvokeC(wrap_5442, "addEventListener", ref _mc5453[760], ((V)("pointerdown")), Fn((V _arrowThis6396, int _argc6389, V e_6395, V _a6392, V _a6393, V _a6394, V[] _rest6390) => {
MC[] _mc6400 = _mc;
IC[] _ic6399 = _ic;
V p_6397 = default;
V n_6398 = default;
try {
InvokeC(wrap_5442, "setPointerCapture", ref _mc6400[756], GetC(e_6395, "pointerId", ref _ic6399[3470]));
} catch (System.Exception _ex6401) {
V x_6402 = default;
x_6402 = Caught(_ex6401);

}
p_6397 = Call(loc_5446, V.Undef, e_6395);
n_6398 = InvokeC(GV("performance", ref _ic6399[3471]), "now", ref _mc6400[757]);
if (!SEqS(GetC(GetC(I_5441, "cur", ref _ic6399[3472]), "name", ref _ic6399[3473]), "idle")) {
Call(setState_53, V.Undef, I_5441, ((V)("idle")), n_6398);
}
SetC(I_5441, "down", Lit(ref _sh[172], _ln[172], GetC(e_6395, "clientX", ref _ic6399[3474]), GetC(p_6397, "x", ref _ic6399[3475]), GetC(p_6397, "y", ref _ic6399[3476])), ref _ic6399[3477]);
SetC(I_5441, "drag", (false ? V.True : V.False), ref _ic6399[3478]);
SetC(I_5441, "holdBroke", (false ? V.True : V.False), ref _ic6399[3479]);
Call(GV("clearTimeout", ref _ic6399[3482]), V.Undef, GetC(I_5441, "ht", ref _ic6399[3481]));
SetC(I_5441, "ht", Call(GV("setTimeout", ref _ic6399[3533]), V.Undef, Fn((V _arrowThis6427, int _argc6421, V _a6423, V _a6424, V _a6425, V _a6426, V[] _rest6422) => {
MC[] _mc6430 = _mc;
IC[] _ic6428 = _ic;
if (Truthy((GetC(I_5441, "down", ref _ic6428[3508]) is var _t6429 && !Truthy(_t6429) ? _t6429 : (!(Truthy(GetC(I_5441, "drag", ref _ic6428[3509]))) ? V.True : V.False)))) {
V fx_6412 = default;
V fy_6413 = default;
V rg_6414 = default;
V HF_6415 = default;
JsStrBuf hn_6416 = null;
SetC(I_5441, "press", (true ? V.True : V.False), ref _ic6428[3510]);
SetC(I_5441, "pressT", InvokeC(GV("performance", ref _ic6428[3511]), "now", ref _mc6430[759]), ref _ic6428[3512]);
fx_6412 = (!GetC(GetC(I_5441, "down", ref _ic6428[3517]), "lx", ref _ic6428[3518]).IsNullish ? GetC(GetC(I_5441, "down", ref _ic6428[3513]), "lx", ref _ic6428[3514]) : GetC(GetC(I_5441, "down", ref _ic6428[3515]), "x", ref _ic6428[3516]));
fy_6413 = (!GetC(GetC(I_5441, "down", ref _ic6428[3523]), "ly", ref _ic6428[3524]).IsNullish ? GetC(GetC(I_5441, "down", ref _ic6428[3519]), "ly", ref _ic6428[3520]) : GetC(GetC(I_5441, "down", ref _ic6428[3521]), "y", ref _ic6428[3522]));
rg_6414 = Call(region_56, V.Undef, I_5441, fx_6412, fy_6413);
HF_6415 = Lit(ref _sh[174], _ln[174], ((V)("cheekL")), ((V)("cheekR")), ((V)("head")), ((V)("head")), ((V)("head")), ((V)("sideR")), ((V)("sideL")), ((V)("sideR")));
hn_6416 = JsStrBuf.Local(JsStrBuf.Begin().S("hold_").V(rg_6414).End());
if (Truthy(((GetC(I_5441, "key", ref _ic6428[3525]) is var _t6431 && !Truthy(_t6431) ? _t6431 : (!(Truthy(GetK(STATES_46, ((V)(JsStrBuf.Begin().S(hn_6416.Str).S("@").V(GetC(I_5441, "key", ref _ic6428[3526])).End()))))) ? V.True : V.False)) is var _t6432 && !Truthy(_t6432) ? _t6432 : GetK(HF_6415, rg_6414)))) {
hn_6416.Set(JsStrBuf.Begin().S("hold_").V(GetK(HF_6415, rg_6414)).End());
}
if (Truthy((GetC(I_5441, "key", ref _ic6428[3527]) is var _t6433 && !Truthy(_t6433) ? _t6433 : GetK(STATES_46, ((V)(JsStrBuf.Begin().S(hn_6416.Str).S("@").V(GetC(I_5441, "key", ref _ic6428[3528])).End())))))) {
Call(setState_53, V.Undef, I_5441, ((V)(hn_6416.Str)), GetC(I_5441, "pressT", ref _ic6428[3529]));
SetC(I_5441, "holdOn", (true ? V.True : V.False), ref _ic6428[3530]);
SetC(I_5441, "fPend", V.Null, ref _ic6428[3531]);
SetC(I_5441, "prsAt", Arr(fx_6412, fy_6413), ref _ic6428[3532]);
}
}
return default;
}, 0, "", true), ((V)(170D))), ref _ic6399[3534]);
return default;
}, 1, "", true));
up_5447 = Fn((V _arrowThis6440, int _argc6434, V _a6436, V _a6437, V _a6438, V _a6439, V[] _rest6435) => {
MC[] _mc6443 = _mc;
IC[] _ic6442 = _ic;
V n_6441 = default;
if (!(Truthy(GetC(I_5441, "down", ref _ic6442[3535])))) {
return default;
}
Call(GV("clearTimeout", ref _ic6442[3538]), V.Undef, GetC(I_5441, "ht", ref _ic6442[3537]));
n_6441 = InvokeC(GV("performance", ref _ic6442[3539]), "now", ref _mc6443[761]);
if (Truthy(GetC(I_5441, "drag", ref _ic6442[3540]))) {
SetC(I_5441, "spinTw", Lit(ref _sh[175], _ln[175], GetC(I_5441, "spinOff", ref _ic6442[3541]), ((V)((Round((ToNum(GetC(I_5441, "spinOff", ref _ic6442[3542])) / 360D)) * 360D))), n_6441, ((V)(650D))), ref _ic6442[3543]);
} else {
if (Truthy((GetC(I_5441, "press", ref _ic6442[3544]) is var _t6444 && !Truthy(_t6444) ? _t6444 : GetC(I_5441, "holdBroke", ref _ic6442[3545])))) {
SetC(I_5441, "press", (false ? V.True : V.False), ref _ic6442[3546]);
SetC(I_5441, "holdBroke", (false ? V.True : V.False), ref _ic6442[3547]);
} else {
if (Truthy((GetC(I_5441, "press", ref _ic6442[3548]) is var _t6445 && !Truthy(_t6445) ? _t6445 : GetC(I_5441, "holdOn", ref _ic6442[3549])))) {
V st_6446 = default;
SetC(I_5441, "press", (false ? V.True : V.False), ref _ic6442[3550]);
SetC(I_5441, "holdOn", (false ? V.True : V.False), ref _ic6442[3551]);
st_6446 = ((GetC(I_5441, "key", ref _ic6442[3552]) is var _t6447 && !Truthy(_t6447) ? _t6447 : GetK(STATES_46, ((V)(JsStrBuf.Begin().V(GetC(GetC(I_5441, "cur", ref _ic6442[3553]), "name", ref _ic6442[3554])).S("@").V(GetC(I_5441, "key", ref _ic6442[3555])).End())))) is var _t6448 && Truthy(_t6448) ? _t6448 : GetK(STATES_46, GetC(GetC(I_5441, "cur", ref _ic6442[3556]), "name", ref _ic6442[3557])));
if (Truthy((st_6446 is var _t6449 && !Truthy(_t6449) ? _t6449 : GetC(st_6446, "hold", ref _ic6442[3558])))) {
SetC(I_5441, "prev", Lit(ref _sh[176], _ln[176], GetC(I_5441, "lastP", ref _ic6442[3559])), ref _ic6442[3560]);
SetC(I_5441, "bt0", n_6441, ref _ic6442[3561]);
SetC(I_5441, "bd", ((V)(160D)), ref _ic6442[3562]);
SetC(GetC(I_5441, "cur", ref _ic6442[3564]), "t0", ((V)((ToNum(n_6441) - ToNum(GetI(GetC(st_6446, "hold", ref _ic6442[3563]), 1))))), ref _ic6442[3565]);
InvokeC((GetC(st_6446, "ev", ref _ic6442[3568]) is var _t6460 && Truthy(_t6460) ? _t6460 : Arr()), "forEach", ref _mc6443[762], Fn((V _arrowThis6458, int _argc6450, V e_6456, V i_6457, V _a6454, V _a6455, V[] _rest6451) => {
IC[] _ic6459 = _ic;
if (Lt(GetI(e_6456, 0), GetI(GetC(st_6446, "hold", ref _ic6459[3566]), 1))) {
SetK(GetC(I_5441, "evF", ref _ic6459[3567]), i_6457, ((V)(1D)));
}
return default;
}, 2, "", true));
SetC(I_5441, "emL", NewObj(0).V, ref _ic6442[3569]);
}
} else {
if (Truthy(GetC(I_5441, "press", ref _ic6442[3570]))) {
V RS_6461 = default;
SetC(I_5441, "press", (false ? V.True : V.False), ref _ic6442[3571]);
RS_6461 = ((GetC(I_5441, "key", ref _ic6442[3572]) is var _t6462 && !Truthy(_t6462) ? _t6462 : GetK(REL_110, GetC(I_5441, "key", ref _ic6442[3573]))) is var _t6463 && Truthy(_t6463) ? _t6463 : RELEASE_47);
PushC(GetC(I_5441, "shots", ref _ic6442[3574]), ref _mc6443[763], Lit(ref _sh[177], _ln[177], RS_6461, n_6441));
InvokeC((GetC(RS_6461, "em", ref _ic6442[3575]) is var _t6472 && Truthy(_t6472) ? _t6472 : Arr()), "forEach", ref _mc6443[764], Fn((V _arrowThis6471, int _argc6464, V m_6470, V _a6467, V _a6468, V _a6469, V[] _rest6465) => {
return Call(emit_59, V.Undef, I_5441, GetI(m_6470, 0), GetI(m_6470, 1), GetI(m_6470, 2));
}, 1, "", true));
} else {
V nm_6473 = default;
nm_6473 = ((V)(JsStrBuf.Begin().S("poke_").V(Call(region_56, V.Undef, I_5441, GetC(GetC(I_5441, "down", ref _ic6442[3576]), "x", ref _ic6442[3577]), GetC(GetC(I_5441, "down", ref _ic6442[3578]), "y", ref _ic6442[3579]))).End()));
PushC(GetC(I_5441, "shots", ref _ic6442[3584]), ref _mc6443[765], Lit(ref _sh[178], _ln[178], DENT_52, n_6441, GetC(GetC(I_5441, "down", ref _ic6442[3580]), "x", ref _ic6442[3581]), GetC(GetC(I_5441, "down", ref _ic6442[3582]), "y", ref _ic6442[3583])));
if (Truthy(GetK(STATES_46, nm_6473))) {
V tp_6474 = default;
tp_6474 = GetC(GetK(STATES_46, nm_6473), "tap", ref _ic6442[3585]);
SetC(GetK(STATES_46, nm_6473), "tap", V.Null, ref _ic6442[3586]);
Call(setState_53, V.Undef, I_5441, nm_6473, n_6441);
SetC(GetK(STATES_46, nm_6473), "tap", tp_6474, ref _ic6442[3587]);
} else {
Call(poke_55, V.Undef, I_5441, GetC(GetC(I_5441, "down", ref _ic6442[3588]), "x", ref _ic6442[3589]), GetC(GetC(I_5441, "down", ref _ic6442[3590]), "y", ref _ic6442[3591]), n_6441);
}
}
}
}
}
SetC(I_5441, "down", V.Null, ref _ic6442[3592]);
SetC(I_5441, "drag", (false ? V.True : V.False), ref _ic6442[3593]);
return default;
}, 0, "", true);
InvokeC(wrap_5442, "addEventListener", ref _mc5453[766], ((V)("pointerup")), up_5447);
InvokeC(wrap_5442, "addEventListener", ref _mc5453[767], ((V)("pointercancel")), up_5447);
InvokeC(ALL_76, "add", ref _mc5453[768], I_5441);
Call(applyLook_97, V.Undef, I_5441);
Call(kick_81, V.Undef);
Call(tick_67, V.Undef, I_5441, now_5440, ((V)(0.016)));
return SetC(GetC(GV("window", ref _ic5448[3612]), "RiveRig", ref _ic5448[3613]), "_last", NewObj(8).Put("play", Fn((V _arrowThis6482, int _argc6475, V n_6481, V _a6478, V _a6479, V _a6480, V[] _rest6476) => {
MC[] _mc6484 = _mc;
IC[] _ic6483 = _ic;
return Call(setState_53, V.Undef, I_5441, n_6481, InvokeC(GV("performance", ref _ic6483[3594]), "now", ref _mc6484[769]));
}, 1, "play", true)).Put("ext", Fn((V _arrowThis6492, int _argc6485, V o_6491, V _a6488, V _a6489, V _a6490, V[] _rest6486) => {
IC[] _ic6493 = _ic;
SetC(I_5441, "ext", o_6491, ref _ic6493[3595]);
return default;
}, 1, "ext", true)).Put("follow", Fn((V _arrowThis6501, int _argc6494, V on_6500, V _a6497, V _a6498, V _a6499, V[] _rest6495) => {
IC[] _ic6502 = _ic;
SetC(I_5441, "follow", (!(!(Truthy(on_6500))) ? V.True : V.False), ref _ic6502[3596]);
SetC(I_5441, "fPend", V.Null, ref _ic6502[3597]);
return default;
}, 1, "follow", true)).Put("light", Fn((V _arrowThis6510, int _argc6503, V L_6509, V _a6506, V _a6507, V _a6508, V[] _rest6504) => {
MC[] _mc6513 = _mc;
IC[] _ic6512 = _ic;
SetC(I_5441, "sceneL", (L_6509 is var _t6511 && Truthy(_t6511) ? _t6511 : V.Null), ref _ic6512[3598]);
Call(applyLook_97, V.Undef, I_5441);
Call(tick_67, V.Undef, I_5441, InvokeC(GV("performance", ref _ic6512[3599]), "now", ref _mc6513[770]), ((V)(0.016)));
return default;
}, 1, "light", true)).Put("destroy", Fn((V _arrowThis6520, int _argc6514, V _a6516, V _a6517, V _a6518, V _a6519, V[] _rest6515) => {
MC[] _mc6521 = _mc;
IC[] _ic6522 = _ic;
InvokeC(ALL_76, "delete", ref _mc6521[771], I_5441);
Call(GV("clearTimeout", ref _ic6522[3602]), V.Undef, GetC(I_5441, "ht", ref _ic6522[3601]));
SetC(host_5434, "innerHTML", ((V)("")), ref _ic6522[3603]);
return default;
}, 0, "destroy", true)).Put("_pose", Fn((V _arrowThis6531, int _argc6523, V name_6529, V t_6530, V _a6527, V _a6528, V[] _rest6524) => {
MC[] _mc6534 = _mc;
IC[] _ic6533 = _ic;
V n_6532 = default;
n_6532 = InvokeC(GV("performance", ref _ic6533[3604]), "now", ref _mc6534[772]);
SetC(I_5441, "cur", Lit(ref _sh[179], _ln[179], name_6529, ((V)((ToNum(n_6532) - ToNum(t_6530))))), ref _ic6533[3605]);
SetC(I_5441, "prev", V.Null, ref _ic6533[3606]);
SetC(I_5441, "shots", Arr(), ref _ic6533[3607]);
SetC(GetC(I_5441, "flw", ref _ic6533[3608]), "v", ((V)(0D)), ref _ic6533[3609]);
Call(tick_67, V.Undef, I_5441, n_6532, ((V)(0.016)));
return default;
}, 2, "_pose", true)).Getter("state", Fn((V _self6535, int _argc6536, V _a6538, V _a6539, V _a6540, V _a6541, V[] _rest6537) => {
IC[] _ic6542 = _ic;
if (_self6535.IsNullish) _self6535 = GlobalV;
return GetC(GetC(I_5441, "cur", ref _ic6542[3610]), "name", ref _ic6542[3611]);
return default;
}, 0, "state", false)).Put("_I", I_5441).V, ref _ic5448[3614]);
return default;
}, 3, "mount", false);
if (Truthy(GetC(GV("window", ref _ic6543[3615]), "RiveRig", ref _ic6543[3616]))) {
return default;
}
FAB_8 = V.Null;
NS_10 = ((V)("http://www.w3.org/2000/svg"));
D2R_11 = (System.Math.PI / 180D);
TAU_12 = (System.Math.PI * 2D);
clamp_13 = KnownFn(Fn((V _arrowThis6550, int _argc6544, V v_422, V a_420, V b_421, V _a6549, V[] _rest6545) => {
return ((V)(Max(ToNum(a_420), Min(ToNum(b_421), ToNum(v_422)))));
}, 3, "", true), 1);
r2_14 = KnownFn(Fn((V _arrowThis6557, int _argc6551, V n_424, V _a6554, V _a6555, V _a6556, V[] _rest6552) => {
return ((V)((Round((ToNum(n_424) * 100D)) / 100D)));
}, 1, "", true), 3);
lerp_15 = KnownFn(Fn((V _arrowThis6564, int _argc6558, V a_2477, V b_2478, V t_2479, V _a6563, V[] _rest6559) => {
return Add(a_2477, ((V)(((ToNum(b_2478) - ToNum(a_2477)) * ToNum(t_2479)))));
}, 3, "", true), 4);
SM_16 = KnownFn(Fn((V _arrowThis6571, int _argc6565, V x_418, V _a6568, V _a6569, V _a6570, V[] _rest6566) => {
x_418 = ((V)(H419(ToNum(x_418), 0D, 1D)));
return ((V)(((ToNum(x_418) * ToNum(x_418)) * (3D - (2D * ToNum(x_418))))));
return default;
}, 1, "", true), 2);
XBATH_OFF_17 = Lit(ref _sh[180], _ln[180], ((V)(1D)), ((V)(1D)), ((V)(1D)));
extOn_18 = Fn((V _arrowThis6579, int _argc6572, V n0_6578, V _a6575, V _a6576, V _a6577, V[] _rest6573) => {
MC[] _mc6582 = _mc;
V n_6580 = default;
n_6580 = GetI(InvokeC(((V)(ToStrS((n0_6578 is var _t6581 && Truthy(_t6581) ? _t6581 : ((V)("")))))), "split", ref _mc6582[773], ((V)("@"))), 0);
return ((!(!(Truthy(n_6580))) ? V.True : V.False) is var _t6587 && !Truthy(_t6587) ? _t6587 : ((InvokeC(NewRegExp(RX8, "^(poke|hold)(_|$)", ""), "test", ref _mc6582[774], n_6580) is var _t6584 && Truthy(_t6584) ? _t6584 : (InvokeC(NewRegExp(RX9, "^bath_", ""), "test", ref _mc6582[775], n_6580) is var _t6583 && !Truthy(_t6583) ? _t6583 : (!(Truthy(GetK(XBATH_OFF_17, n_6580))) ? V.True : V.False))) is var _t6586 && Truthy(_t6586) ? _t6586 : (InvokeC(NewRegExp(RX10, "^hf\\d+$", ""), "test", ref _mc6582[776], n_6580) is var _t6585 && !Truthy(_t6585) ? _t6585 : (!SEqS(n_6580, "hf3") ? V.True : V.False))));
return default;
}, 1, "", true);
noStrOf_19 = Fn((V _arrowThis6595, int _argc6588, V n_6594, V _a6591, V _a6592, V _a6593, V[] _rest6589) => {
return (!(Truthy(Call(extOn_18, V.Undef, n_6594))) ? V.True : V.False);
}, 1, "", true);
ARMX_20 = 0D;
JUMPY_21 = NewObj(0).V;
bez_22 = Fn((V _arrowThis6606, int _argc6596, V x1_6602, V y1_6603, V x2_6604, V y2_6605, V[] _rest6597) => {
double cx_6607 = 0;
double bx_6608 = 0;
double ax_6609 = 0;
double cy_6610 = 0;
double by_6611 = 0;
double ay_6612 = 0;
V X_6613 = default;
V dX_6614 = default;
V Y_6615 = default;
cx_6607 = (3D * ToNum(x1_6602));
bx_6608 = ((3D * (ToNum(x2_6604) - ToNum(x1_6602))) - cx_6607);
ax_6609 = ((1D - cx_6607) - bx_6608);
cy_6610 = (3D * ToNum(y1_6603));
by_6611 = ((3D * (ToNum(y2_6605) - ToNum(y1_6603))) - cy_6610);
ay_6612 = ((1D - cy_6610) - by_6611);
X_6613 = Fn((V _arrowThis6623, int _argc6616, V t_6622, V _a6619, V _a6620, V _a6621, V[] _rest6617) => {
return ((V)((((((ax_6609 * ToNum(t_6622)) + bx_6608) * ToNum(t_6622)) + cx_6607) * ToNum(t_6622))));
}, 1, "", true);
dX_6614 = Fn((V _arrowThis6631, int _argc6624, V t_6630, V _a6627, V _a6628, V _a6629, V[] _rest6625) => {
return ((V)((((((3D * ax_6609) * ToNum(t_6630)) + (2D * bx_6608)) * ToNum(t_6630)) + cx_6607)));
}, 1, "", true);
Y_6615 = Fn((V _arrowThis6639, int _argc6632, V t_6638, V _a6635, V _a6636, V _a6637, V[] _rest6633) => {
return ((V)((((((ay_6612 * ToNum(t_6638)) + by_6611) * ToNum(t_6638)) + cy_6610) * ToNum(t_6638))));
}, 1, "", true);
return Fn((V _arrowThis6647, int _argc6640, V x_6646, V _a6643, V _a6644, V _a6645, V[] _rest6641) => {
V t_6648 = default;
if (LeN(x_6646, 0D)) {
return ((V)(0D));
}
if (GeN(x_6646, 1D)) {
return ((V)(1D));
}
t_6648 = x_6646;
{
double i_6649 = 0;
i_6649 = 0D;
while (true) {
if (!((i_6649 < 8D))) break;
V d_6651 = default;
d_6651 = Call(dX_6614, V.Undef, t_6648);
if ((System.Math.Abs(ToNum(d_6651)) < 0.00001)) {
break;
}
t_6648 = ((V)(H419((ToNum(t_6648) - ((ToNum(Call(X_6613, V.Undef, t_6648)) - ToNum(x_6646)) / ToNum(d_6651))), 0D, 1D)));
i_6649++;
}
}
return Call(Y_6615, V.Undef, t_6648);
return default;
}, 1, "", true);
return default;
}, 4, "", true);
EZ_23 = Lit(ref _sh[181], _ln[181], Fn((V _arrowThis6659, int _argc6652, V x_6658, V _a6655, V _a6656, V _a6657, V[] _rest6653) => {
return x_6658;
}, 1, "l", true), Call(bez_22, V.Undef, ((V)(0.45)), ((V)(0D)), ((V)(0.55)), ((V)(1D))), Call(bez_22, V.Undef, ((V)(0.37)), ((V)(0D)), ((V)(0.63)), ((V)(1D))), Fn((V _arrowThis6667, int _argc6660, V x_6666, V _a6663, V _a6664, V _a6665, V[] _rest6661) => {
return ((V)((1D - Pow((1D - ToNum(x_6666)), 2.4))));
}, 1, "o", true), Fn((V _arrowThis6675, int _argc6668, V x_6674, V _a6671, V _a6672, V _a6673, V[] _rest6669) => {
return ((V)(Pow(ToNum(x_6674), 2.2)));
}, 1, "i", true), Call(bez_22, V.Undef, ((V)(0.34)), ((V)(1.45)), ((V)(0.64)), ((V)(1D))));
kv_24 = Natives.KvWrap(Fn((V _arrowThis6684, int _argc6676, V K_6682, V t_6683, V _a6680, V _a6681, V[] _rest6677) => {
if (Le(t_6683, GetI(GetI(K_6682, 0), 0))) {
return GetI(GetI(K_6682, 0), 1);
}
{
double i_6685 = 0;
i_6685 = 1D;
while (true) {
if (!(Lt(((V)(i_6685)), GetLen(K_6682)))) break;
V b_6687 = default;
b_6687 = GetIdx(K_6682, i_6685);
if (Le(t_6683, GetI(b_6687, 0))) {
V a_6688 = default;
a_6688 = GetIdx(K_6682, (i_6685 - 1D));
return Add(GetI(a_6688, 1), ((V)(((ToNum(GetI(b_6687, 1)) - ToNum(GetI(a_6688, 1))) * ToNum(InvokeK(EZ_23, (GetI(b_6687, 2) is var _t6689 && Truthy(_t6689) ? _t6689 : ((V)("io"))), ((V)(((ToNum(t_6683) - ToNum(GetI(a_6688, 0))) / Max(1D, (ToNum(GetI(b_6687, 0)) - ToNum(GetI(a_6688, 0)))))))))))));
}
i_6685++;
}
}
return GetI(GetIdx(K_6682, (ToNum(GetLen(K_6682)) - 1D)), 1);
return default;
}, 2, "", true));
Fol_25 = ClassOf(Fn((V _self6690, int _argc6691, V v_6697, V w_6698, V z_6699, V _a6696, V[] _rest6692) => {
IC[] _ic6701 = _ic;
if (_self6690.IsNullish) _self6690 = GlobalV;
SetC(_self6690, "v", (v_6697 is var _t6700 && Truthy(_t6700) ? _t6700 : ((V)(0D))), ref _ic6701[3617]);
SetC(_self6690, "d", ((V)(0D)), ref _ic6701[3618]);
SetC(_self6690, "w", w_6698, ref _ic6701[3619]);
SetC(_self6690, "z", (z_6699.IsNullish ? ((V)(1D)) : z_6699), ref _ic6701[3620]);
return default;
}, 3, "Fol", false)).Method("step", Fn((V _self6702, int _argc6703, V t_6709, V dt_6710, V _a6707, V _a6708, V[] _rest6704) => {
IC[] _ic6715 = _ic;
double n_6711 = 0;
double h_6712 = 0;
if (_self6702.IsNullish) _self6702 = GlobalV;
n_6711 = Max(1D, System.Math.Ceiling((ToNum(dt_6710) / 0.006)));
h_6712 = (ToNum(dt_6710) / n_6711);
{
double i_6713 = 0;
i_6713 = 0D;
while (true) {
if (!((i_6713 < n_6711))) break;
OpSetC(_self6702, "d", 0, ((V)(((((ToNum(GetC(_self6702, "w", ref _ic6715[3621])) * ToNum(GetC(_self6702, "w", ref _ic6715[3622]))) * (ToNum(t_6709) - ToNum(GetC(_self6702, "v", ref _ic6715[3623])))) - (((2D * ToNum(GetC(_self6702, "z", ref _ic6715[3624]))) * ToNum(GetC(_self6702, "w", ref _ic6715[3625]))) * ToNum(GetC(_self6702, "d", ref _ic6715[3626])))) * h_6712))), ref _ic6715[3627]);
OpSetC(_self6702, "v", 0, ((V)((ToNum(GetC(_self6702, "d", ref _ic6715[3628])) * h_6712))), ref _ic6715[3629]);
i_6713++;
}
}
return GetC(_self6702, "v", ref _ic6715[3630]);
return default;
}, 2, "step", false)).V;
ellS_27 = Fn((V _arrowThis6728, int _argc6716, V cx_6722, V cy_6723, V rx_6724, V ry_6725, V[] _rest6717) => {
MC[] _mc6754 = _mc;
double k_6729 = 0;
double c_6730 = 0;
double s_6731 = 0;
V P_6732 = default;
V @out_6733 = default;
V rot_6726 = default;
V n_6727 = default;
rot_6726 = (_argc6716 > 4 ? _rest6717[0] : V.Undef);
n_6727 = (_argc6716 > 5 ? _rest6717[1] : V.Undef);
n_6727 = (n_6727 is var _t6734 && Truthy(_t6734) ? _t6734 : ((V)(8D)));
k_6729 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6727)))));
c_6730 = FdLibm.Cos((ToNum((rot_6726 is var _t6735 && Truthy(_t6735) ? _t6735 : ((V)(0D)))) * D2R_11));
s_6731 = FdLibm.Sin((ToNum((rot_6726 is var _t6736 && Truthy(_t6736) ? _t6736 : ((V)(0D)))) * D2R_11));
P_6732 = FnTup((V _arrowThis6745, int _argc6737, V x_6743, V y_6744, V _a6741, V _a6742, V[] _rest6738) => {
return new Tup(((V)((ToNum(Add(cx_6722, ((V)((ToNum(x_6743) * c_6730))))) - (ToNum(y_6744) * s_6731)))), Add(Add(cy_6723, ((V)((ToNum(x_6743) * s_6731)))), ((V)((ToNum(y_6744) * c_6730)))));
}, 2, "", true);
@out_6733 = Arr(Lit(ref _sh[182], _ln[182], ((V)("M")), Arr(Call(P_6732, V.Undef, rx_6724, ((V)(0D))))));
{
double i_6746 = 0;
i_6746 = 0D;
while (true) {
if (!(Lt(((V)(i_6746)), n_6727))) break;
double a0_6748 = 0;
double a1_6749 = 0;
double c0_6750 = 0;
double s0_6751 = 0;
double c1_6752 = 0;
double s1_6753 = 0;
a0_6748 = ((i_6746 / ToNum(n_6727)) * TAU_12);
a1_6749 = (((i_6746 + 1D) / ToNum(n_6727)) * TAU_12);
c0_6750 = FdLibm.Cos(a0_6748);
s0_6751 = FdLibm.Sin(a0_6748);
c1_6752 = FdLibm.Cos(a1_6749);
s1_6753 = FdLibm.Sin(a1_6749);
PushC(@out_6733, ref _mc6754[777], Lit(ref _sh[183], _ln[183], ((V)("C")), Arr(Call(P_6732, V.Undef, ((V)((ToNum(rx_6724) * (c0_6750 - (k_6729 * s0_6751))))), ((V)((ToNum(ry_6725) * (s0_6751 + (k_6729 * c0_6750)))))), Call(P_6732, V.Undef, ((V)((ToNum(rx_6724) * (c1_6752 + (k_6729 * s1_6753))))), ((V)((ToNum(ry_6725) * (s1_6753 - (k_6729 * c1_6752)))))), Call(P_6732, V.Undef, ((V)((ToNum(rx_6724) * c1_6752))), ((V)((ToNum(ry_6725) * s1_6753)))))));
i_6746++;
}
}
PushC(@out_6733, ref _mc6754[778], Lit(ref _sh[184], _ln[184], ((V)("Z"))));
return @out_6733;
return default;
}, 6, "", true);
ELB_28 = Arr();
ellS1_29 = Fn((V _arrowThis6767, int _argc6755, V cx_6761, V cy_6762, V rx_6763, V ry_6764, V[] _rest6756) => {
MC[] _mc6777 = _mc;
IC[] _ic6780 = _ic;
V B_6768 = default;
double k_6769 = 0;
double c_6770 = 0;
double s_6771 = 0;
double y0_6772 = 0;
V q_6773 = default;
V rot_6765 = default;
V n_6766 = default;
rot_6765 = (_argc6755 > 4 ? _rest6756[0] : V.Undef);
n_6766 = (_argc6755 > 5 ? _rest6756[1] : V.Undef);
n_6766 = (n_6766 is var _t6774 && Truthy(_t6774) ? _t6774 : ((V)(8D)));
B_6768 = GetK(ELB_28, n_6766);
if (!(Truthy(B_6768))) {
B_6768 = Arr(Lit(ref _sh[185], _ln[185], ((V)("M")), Arr(Arr(((V)(0D)), ((V)(0D))))));
{
double i_6775 = 0;
i_6775 = 0D;
while (true) {
if (!(Lt(((V)(i_6775)), n_6766))) break;
PushC(B_6768, ref _mc6777[779], Lit(ref _sh[186], _ln[186], ((V)("C")), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D))))));
i_6775++;
}
}
PushC(B_6768, ref _mc6777[780], Lit(ref _sh[187], _ln[187], ((V)("Z"))));
SetK(ELB_28, n_6766, B_6768);
}
k_6769 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6766)))));
c_6770 = FdLibm.Cos((ToNum((rot_6765 is var _t6778 && Truthy(_t6778) ? _t6778 : ((V)(0D)))) * D2R_11));
s_6771 = FdLibm.Sin((ToNum((rot_6765 is var _t6779 && Truthy(_t6779) ? _t6779 : ((V)(0D)))) * D2R_11));
y0_6772 = 0D;
q_6773 = GetI(GetC(GetI(B_6768, 0), "p", ref _ic6780[3631]), 0);
SetIdx(q_6773, 0D, ((V)((ToNum(Add(cx_6761, ((V)((ToNum(rx_6763) * c_6770))))) - (y0_6772 * s_6771)))));
SetIdx(q_6773, 1D, Add(Add(cy_6762, ((V)((ToNum(rx_6763) * s_6771)))), ((V)((y0_6772 * c_6770)))));
{
double i_6781 = 0;
i_6781 = 0D;
while (true) {
if (!(Lt(((V)(i_6781)), n_6766))) break;
double a0_6783 = 0;
double a1_6784 = 0;
double c0_6785 = 0;
double s0_6786 = 0;
double c1_6787 = 0;
double s1_6788 = 0;
V p_6789 = default;
double x1_6790 = 0;
double y1_6791 = 0;
double x2_6792 = 0;
double y2_6793 = 0;
double x3_6794 = 0;
double y3_6795 = 0;
a0_6783 = ((i_6781 / ToNum(n_6766)) * TAU_12);
a1_6784 = (((i_6781 + 1D) / ToNum(n_6766)) * TAU_12);
c0_6785 = FdLibm.Cos(a0_6783);
s0_6786 = FdLibm.Sin(a0_6783);
c1_6787 = FdLibm.Cos(a1_6784);
s1_6788 = FdLibm.Sin(a1_6784);
p_6789 = GetC(GetIdx(B_6768, (i_6781 + 1D)), "p", ref _ic6780[3632]);
x1_6790 = (ToNum(rx_6763) * (c0_6785 - (k_6769 * s0_6786)));
y1_6791 = (ToNum(ry_6764) * (s0_6786 + (k_6769 * c0_6785)));
x2_6792 = (ToNum(rx_6763) * (c1_6787 + (k_6769 * s1_6788)));
y2_6793 = (ToNum(ry_6764) * (s1_6788 - (k_6769 * c1_6787)));
x3_6794 = (ToNum(rx_6763) * c1_6787);
y3_6795 = (ToNum(ry_6764) * s1_6788);
q_6773 = GetI(p_6789, 0);
SetIdx(q_6773, 0D, ((V)((ToNum(Add(cx_6761, ((V)((x1_6790 * c_6770))))) - (y1_6791 * s_6771)))));
SetIdx(q_6773, 1D, Add(Add(cy_6762, ((V)((x1_6790 * s_6771)))), ((V)((y1_6791 * c_6770)))));
q_6773 = GetI(p_6789, 1);
SetIdx(q_6773, 0D, ((V)((ToNum(Add(cx_6761, ((V)((x2_6792 * c_6770))))) - (y2_6793 * s_6771)))));
SetIdx(q_6773, 1D, Add(Add(cy_6762, ((V)((x2_6792 * s_6771)))), ((V)((y2_6793 * c_6770)))));
q_6773 = GetI(p_6789, 2);
SetIdx(q_6773, 0D, ((V)((ToNum(Add(cx_6761, ((V)((x3_6794 * c_6770))))) - (y3_6795 * s_6771)))));
SetIdx(q_6773, 1D, Add(Add(cy_6762, ((V)((x3_6794 * s_6771)))), ((V)((y3_6795 * c_6770)))));
i_6781++;
}
}
return B_6768;
return default;
}, 6, "", true);
furRing_30 = Fn((V _arrowThis6804, int _argc6796, V d_6802, V E_6803, V _a6800, V _a6801, V[] _rest6797) => {
MC[] _mc6821 = _mc;
IC[] _ic6831 = _ic;
V n_6805 = default;
V cx_6806 = default;
V cy_6807 = default;
V rx_6808 = default;
V ry0_6809 = default;
V ry_6810 = default;
V v_6811 = default;
V pol_6812 = default;
V V_6813 = default;
V Pk_6814 = default;
V p0_6815 = default;
V wrap_6816 = default;
V Vs_6817 = default;
V vfn_6818 = default;
V T_6819 = default;
V T2_6820 = default;
n_6805 = GetLen((InvokeC(d_6802, "match", ref _mc6821[781], NewRegExp(RX11, "Q", "g")) is var _t6822 && Truthy(_t6822) ? _t6822 : Arr()));
if (Truthy(((LtN(n_6805, 8D) ? V.True : V.False) is var _t6823 && Truthy(_t6823) ? _t6823 : InvokeC(NewRegExp(RX13, "[CLAHVS]", "i"), "test", ref _mc6821[783], InvokeC(d_6802, "replace", ref _mc6821[782], NewRegExp(RX12, "[MQZ]", "g"), ((V)(""))))))) {
return V.Null;
}
{ V _t6824 = E_6803;
{ V _t6825 = ListOf(_t6824);
{ V _t6826 = GetIdx(_t6825, 0D);
cx_6806 = _t6826; }
{ V _t6827 = GetIdx(_t6825, 1D);
cy_6807 = _t6827; }
{ V _t6828 = GetIdx(_t6825, 2D);
rx_6808 = _t6828; }
{ V _t6829 = GetIdx(_t6825, 3D);
ry0_6809 = _t6829; }
} }
ry_6810 = (ry0_6809 is var _t6830 && Truthy(_t6830) ? _t6830 : rx_6808);
v_6811 = InvokeC((InvokeC(d_6802, "match", ref _mc6821[784], NewRegExp(RX14, "-?\\d+\\.?\\d*", "g")) is var _t6832 && Truthy(_t6832) ? _t6832 : Arr()), "map", ref _mc6821[785], GV("Number", ref _ic6831[3633]));
pol_6812 = FnTup((V _arrowThis6841, int _argc6833, V x_6839, V y_6840, V _a6837, V _a6838, V[] _rest6834) => {
return new Tup(((V)(FdLibm.Atan2(((ToNum(x_6839) - ToNum(cx_6806)) / ToNum(rx_6808)), ((-(ToNum(y_6840) - ToNum(cy_6807))) / ToNum(ry_6810))))), ((V)(Hypot(((ToNum(x_6839) - ToNum(cx_6806)) / ToNum(rx_6808)), ((ToNum(y_6840) - ToNum(cy_6807)) / ToNum(ry_6810))))));
}, 2, "", true);
V_6813 = Arr();
Pk_6814 = Arr();
p0_6815 = Arr(GetI(v_6811, 0), GetI(v_6811, 1));
{
double k_6842 = 0;
k_6842 = 2D;
while (true) {
if (!(Lt(((V)((k_6842 + 3D))), GetLen(v_6811)))) break;
Tup c_6844 = default;
V p1_6845 = default;
V best_6846 = default;
c_6844 = new Tup(GetIdx(v_6811, k_6842), GetIdx(v_6811, (k_6842 + 1D)));
p1_6845 = Arr(GetIdx(v_6811, (k_6842 + 2D)), GetIdx(v_6811, (k_6842 + 3D)));
PushC(V_6813, ref _mc6821[786], Call(pol_6812, V.Undef, GetI(p0_6815, 0), GetI(p0_6815, 1)));
best_6846 = V.Null;
{
double i_6847 = 0;
i_6847 = 1D;
while (true) {
if (!((i_6847 < 20D))) break;
double t_6849 = 0;
double u_6850 = 0;
V q_6851 = default;
t_6849 = (i_6847 / 20D);
u_6850 = (1D - t_6849);
q_6851 = Call(pol_6812, V.Undef, ((V)(((((u_6850 * u_6850) * ToNum(GetI(p0_6815, 0))) + (((2D * u_6850) * t_6849) * ToNum(c_6844.Get(0)))) + ((t_6849 * t_6849) * ToNum(GetI(p1_6845, 0)))))), ((V)(((((u_6850 * u_6850) * ToNum(GetI(p0_6815, 1))) + (((2D * u_6850) * t_6849) * ToNum(c_6844.Get(1)))) + ((t_6849 * t_6849) * ToNum(GetI(p1_6845, 1)))))));
if ((!(Truthy(best_6846)) || Gt(GetI(q_6851, 1), GetI(best_6846, 1)))) {
best_6846 = q_6851;
}
i_6847++;
}
}
PushC(Pk_6814, ref _mc6821[787], best_6846);
p0_6815 = p1_6845;
k_6842 = (k_6842 + 4D);
}
}
wrap_6816 = Fn((V _arrowThis6859, int _argc6852, V a_6858, V _a6855, V _a6856, V _a6857, V[] _rest6853) => {
return ((V)(FdLibm.Atan2(FdLibm.Sin(ToNum(a_6858)), FdLibm.Cos(ToNum(a_6858)))));
}, 1, "", true);
Vs_6817 = InvokeC(InvokeC(V_6813, "slice", ref _mc6821[788]), "sort", ref _mc6821[789], Fn((V _arrowThis6868, int _argc6860, V a_6866, V b_6867, V _a6864, V _a6865, V[] _rest6861) => {
return ((V)((ToNum(GetI(a_6866, 0)) - ToNum(GetI(b_6867, 0)))));
}, 2, "", true));
vfn_6818 = Fn((V _arrowThis6876, int _argc6869, V th_6875, V _a6872, V _a6873, V _a6874, V[] _rest6870) => {
th_6875 = ((V)(H6877(ToNum(th_6875))));
{
double i_6878 = 0;
i_6878 = 0D;
while (true) {
if (!(Lt(((V)(i_6878)), GetLen(Vs_6817)))) break;
V a_6880 = default;
V b_6881 = default;
double span_6882 = 0;
double o_6883 = 0;
a_6880 = GetIdx(Vs_6817, i_6878);
b_6881 = GetIdx(Vs_6817, ((i_6878 + 1D) % ToNum(GetLen(Vs_6817))));
span_6882 = H6877((ToNum(GetI(b_6881, 0)) - ToNum(GetI(a_6880, 0))));
if ((span_6882 <= 0D)) {
span_6882 = (span_6882 + TAU_12);
}
o_6883 = H6877((ToNum(th_6875) - ToNum(GetI(a_6880, 0))));
if ((o_6883 < 0D)) {
o_6883 = (o_6883 + TAU_12);
}
if ((o_6883 <= span_6882)) {
return Add(GetI(a_6880, 1), ((V)((((ToNum(GetI(b_6881, 1)) - ToNum(GetI(a_6880, 1))) * o_6883) / span_6882))));
}
i_6878++;
}
}
return GetI(GetI(Vs_6817, 0), 1);
return default;
}, 1, "", true);
T_6819 = InvokeC(Pk_6814, "map", ref _mc6821[790], Fn((V _arrowThis6892, int _argc6884, V q_6890, V i_6891, V _a6888, V _a6889, V[] _rest6885) => {
V pv_6893 = default;
V nx_6894 = default;
double dl_6895 = 0;
double vv_6896 = 0;
double lo_6897 = 0;
V hi_6898 = default;
double r_6899 = 0;
pv_6893 = GetIdx(Pk_6814, (ToNum(Add(((V)((ToNum(i_6891) - 1D))), n_6805)) % ToNum(n_6805)));
nx_6894 = GetIdx(Pk_6814, (ToNum(Add(i_6891, ((V)(1D)))) % ToNum(n_6805)));
dl_6895 = ((System.Math.Abs(H6877((ToNum(GetI(q_6890, 0)) - ToNum(GetI(pv_6893, 0))))) + System.Math.Abs(H6877((ToNum(GetI(nx_6894, 0)) - ToNum(GetI(q_6890, 0)))))) / 4D);
vv_6896 = (ToNum(Add(Call(vfn_6818, V.Undef, ((V)((ToNum(GetI(q_6890, 0)) - dl_6895)))), Call(vfn_6818, V.Undef, Add(GetI(q_6890, 0), ((V)(dl_6895)))))) / 2D);
lo_6897 = 0.001;
hi_6898 = GetI(q_6890, 1);
{
double it_6900 = 0;
it_6900 = 0D;
while (true) {
if (!((it_6900 < 40D))) break;
double r_6902 = 0;
double D0_6903 = 0;
double f_6904 = 0;
r_6902 = (ToNum(Add(((V)(lo_6897)), hi_6898)) / 2D);
D0_6903 = (ToNum(GetI(q_6890, 1)) - r_6902);
f_6904 = (((D0_6903 * FdLibm.Cos(dl_6895)) + System.Math.Sqrt(Max(0D, ((r_6902 * r_6902) - (((D0_6903 * D0_6903) * FdLibm.Sin(dl_6895)) * FdLibm.Sin(dl_6895)))))) - vv_6896);
if ((f_6904 > 0D)) {
hi_6898 = ((V)(r_6902));
} else {
lo_6897 = r_6902;
}
it_6900++;
}
}
r_6899 = (ToNum(Add(((V)(lo_6897)), hi_6898)) / 2D);
return Lit(ref _sh[188], _ln[188], GetI(q_6890, 0), ((V)((ToNum(GetI(q_6890, 1)) - r_6899))), ((V)(r_6899)));
return default;
}, 2, "", true));
T2_6820 = InvokeC(T_6819, "map", ref _mc6821[791], Fn((V _arrowThis6913, int _argc6905, V t_6911, V i_6912, V _a6909, V _a6910, V[] _rest6906) => {
IC[] _ic6915 = _ic;
V u_6914 = default;
u_6914 = GetIdx(T_6819, (ToNum(Add(i_6912, ((V)(1D)))) % ToNum(n_6805)));
return Lit(ref _sh[189], _ln[189], Add(GetC(t_6911, "th", ref _ic6915[3634]), ((V)((H6877((ToNum(GetC(u_6914, "th", ref _ic6915[3635])) - ToNum(GetC(t_6911, "th", ref _ic6915[3636])))) / 2D)))), ((V)((ToNum(Add(GetC(t_6911, "D", ref _ic6915[3637]), GetC(u_6914, "D", ref _ic6915[3638]))) / 2D))), ((V)((ToNum(Add(GetC(t_6911, "r", ref _ic6915[3639]), GetC(u_6914, "r", ref _ic6915[3640]))) / 2D))));
return default;
}, 2, "", true));
return Lit(ref _sh[190], _ln[190], Arr(Arr(((V)((System.Math.PI / 2D))), T_6819), Arr(((V)(0D)), T_6819), Arr(((V)((System.Math.PI / 4D))), T2_6820), Arr(((V)(((3D * System.Math.PI) / 4D))), T2_6820)), cx_6806, cy_6807, rx_6808, ry_6810, vfn_6818, n_6805);
return default;
}, 2, "", true);
furPts_31 = Fn((V _arrowThis6924, int _argc6916, V F_6922, V yaw_6923, V _a6920, V _a6921, V[] _rest6917) => {
MC[] _mc6955 = _mc;
IC[] _ic6954 = _ic;
double M_6925 = 0;
V @out_6926 = default;
V C_6927 = default;
M_6925 = 168D;
@out_6926 = Arr();
C_6927 = Arr();
InvokeC(GetC(F_6922, "R", ref _ic6954[3646]), "forEach", ref _mc6955[794], Fn((V _arrowThis6939, int _argc6928, V _a6930, V _a6931, V _a6932, V _a6933, V[] _rest6929) => {
MC[] _mc6953 = _mc;
double xs_6940 = 0;
V l0_6936 = default;
V T_6938 = default;
{ V _t6934 = ListOf(_a6930);
{ V _t6935 = GetIdx(_t6934, 0D);
l0_6936 = _t6935; }
{ V _t6937 = GetIdx(_t6934, 1D);
T_6938 = _t6937; }
}
xs_6940 = FdLibm.Sin(ToNum(Add(l0_6936, yaw_6923)));
InvokeC(T_6938, "forEach", ref _mc6953[793], Fn((V _arrowThis6948, int _argc6941, V t_6947, V _a6944, V _a6945, V _a6946, V[] _rest6942) => {
MC[] _mc6952 = _mc;
IC[] _ic6951 = _ic;
double x_6949 = 0;
double y_6950 = 0;
x_6949 = ((FdLibm.Sin(ToNum(GetC(t_6947, "th", ref _ic6951[3641]))) * ToNum(GetC(t_6947, "D", ref _ic6951[3642]))) * xs_6940);
y_6950 = (FdLibm.Cos(ToNum(GetC(t_6947, "th", ref _ic6951[3643]))) * ToNum(GetC(t_6947, "D", ref _ic6951[3644])));
PushC(C_6927, ref _mc6952[792], Lit(ref _sh[191], _ln[191], ((V)(Hypot(x_6949, y_6950))), ((V)(FdLibm.Atan2(x_6949, y_6950))), GetC(t_6947, "r", ref _ic6951[3645])));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
{
double i_6956 = 0;
i_6956 = 0D;
while (true) {
if (!((i_6956 < M_6925))) break;
double th_6958 = 0;
double rho_6959 = 0;
th_6958 = ((i_6956 / M_6925) * TAU_12);
rho_6959 = (ToNum(InvokeC(F_6922, "vfn", ref _mc6955[795], ((V)(th_6958)))) * 0.995);
{
foreach (V _k6960 in new JsIter(C_6927)) {
V q_6961 = default;
q_6961 = _k6960;
double dl_6962 = 0;
double sn_6963 = 0;
dl_6962 = (th_6958 - ToNum(GetC(q_6961, "ph", ref _ic6954[3647])));
sn_6963 = (ToNum(GetC(q_6961, "s", ref _ic6954[3648])) * FdLibm.Sin(dl_6962));
if ((Lt(((V)(System.Math.Abs(sn_6963))), GetC(q_6961, "r", ref _ic6954[3649])) && (FdLibm.Cos(dl_6962) > 0D))) {
double e_6964 = 0;
e_6964 = ((ToNum(GetC(q_6961, "s", ref _ic6954[3650])) * FdLibm.Cos(dl_6962)) + System.Math.Sqrt(((ToNum(GetC(q_6961, "r", ref _ic6954[3651])) * ToNum(GetC(q_6961, "r", ref _ic6954[3652]))) - (sn_6963 * sn_6963))));
if ((e_6964 > rho_6959)) {
rho_6959 = e_6964;
}
}
}
}
PushC(@out_6926, ref _mc6955[796], Arr(Add(GetC(F_6922, "cx", ref _ic6954[3653]), ((V)(((ToNum(GetC(F_6922, "rx", ref _ic6954[3654])) * rho_6959) * FdLibm.Sin(th_6958))))), ((V)((ToNum(GetC(F_6922, "cy", ref _ic6954[3655])) - ((ToNum(GetC(F_6922, "ry", ref _ic6954[3656])) * rho_6959) * FdLibm.Cos(th_6958)))))));
i_6956++;
}
}
return @out_6926;
return default;
}, 2, "", true);
toD_32 = Fn((V _arrowThis6973, int _argc6965, V segs_6971, V F_6972, V _a6969, V _a6970, V[] _rest6966) => {
IC[] _ic6977 = _ic;
JsStrBuf s_6974 = null;
s_6974 = JsStrBuf.Local("");
{
foreach (V _k6975 in new JsIter(segs_6971)) {
V g_6976 = default;
g_6976 = _k6975;
if (SEqS(GetC(g_6976, "c", ref _ic6977[3657]), "Z")) {
s_6974.S("Z");
continue;
}
s_6974.V(GetC(g_6976, "c", ref _ic6977[3658]));
{
foreach (V _k6978 in new JsIter(GetC(g_6976, "p", ref _ic6977[3659]))) {
V p_6979 = default;
p_6979 = _k6978;
Tup q_6980 = default;
q_6980 = CallT(F_6972, V.Undef, GetI(p_6979, 0), GetI(p_6979, 1));
s_6974.N(H423(ToNum(q_6980.Get(0)))).S(" ").N(H423(ToNum(q_6980.Get(1)))).S(" ");
}
}
}
}
return ((V)(s_6974.Str));
return default;
}, 2, "", true);
smoothD_33 = Fn((V _arrowThis6988, int _argc6981, V P_6987, V _a6984, V _a6985, V _a6986, V[] _rest6982) => {
JsStrBuf s_6989 = null;
s_6989 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H423(ToNum(GetI(GetI(P_6987, 0), 0)))).S(" ").N(H423(ToNum(GetI(GetI(P_6987, 0), 1)))).End());
{
double i_6990 = 0;
i_6990 = 0D;
while (true) {
if (!((i_6990 < (ToNum(GetLen(P_6987)) - 1D)))) break;
V p0_6992 = default;
V p1_6993 = default;
V p2_6994 = default;
V p3_6995 = default;
p0_6992 = (GetIdx(P_6987, (i_6990 - 1D)) is var _t6996 && Truthy(_t6996) ? _t6996 : GetIdx(P_6987, i_6990));
p1_6993 = GetIdx(P_6987, i_6990);
p2_6994 = GetIdx(P_6987, (i_6990 + 1D));
p3_6995 = (GetIdx(P_6987, (i_6990 + 2D)) is var _t6997 && Truthy(_t6997) ? _t6997 : p2_6994);
s_6989.S(" C").N(H423(ToNum(Add(GetI(p1_6993, 0), ((V)(((ToNum(GetI(p2_6994, 0)) - ToNum(GetI(p0_6992, 0))) / 6D))))))).S(" ").N(H423(ToNum(Add(GetI(p1_6993, 1), ((V)(((ToNum(GetI(p2_6994, 1)) - ToNum(GetI(p0_6992, 1))) / 6D))))))).S(" ").N(H423((ToNum(GetI(p2_6994, 0)) - ((ToNum(GetI(p3_6995, 0)) - ToNum(GetI(p1_6993, 0))) / 6D)))).S(" ").N(H423((ToNum(GetI(p2_6994, 1)) - ((ToNum(GetI(p3_6995, 1)) - ToNum(GetI(p1_6993, 1))) / 6D)))).S(" ").N(H423(ToNum(GetI(p2_6994, 0)))).S(" ").N(H423(ToNum(GetI(p2_6994, 1))));
i_6990++;
}
}
return ((V)(s_6989.Str));
return default;
}, 1, "", true);
flat_34 = Fn((V _arrowThis7006, int _argc6998, V segs_7004, V n_7005, V _a7002, V _a7003, V[] _rest6999) => {
MC[] _mc7012 = _mc;
IC[] _ic7011 = _ic;
V @out_7007 = default;
V p_7008 = default;
@out_7007 = Arr();
p_7008 = V.Null;
{
foreach (V _k7009 in new JsIter(segs_7004)) {
V g_7010 = default;
g_7010 = _k7009;
if ((SEqS(GetC(g_7010, "c", ref _ic7011[3660]), "M") || SEqS(GetC(g_7010, "c", ref _ic7011[3661]), "L"))) {
p_7008 = GetI(GetC(g_7010, "p", ref _ic7011[3662]), 0);
PushC(@out_7007, ref _mc7012[797], p_7008);
} else {
if (SEqS(GetC(g_7010, "c", ref _ic7011[3663]), "Q")) {
V a_7013 = default;
V b_7014 = default;
{ V _t7015 = GetC(g_7010, "p", ref _ic7011[3664]);
{ V _t7016 = ListOf(_t7015);
{ V _t7017 = GetIdx(_t7016, 0D);
a_7013 = _t7017; }
{ V _t7018 = GetIdx(_t7016, 1D);
b_7014 = _t7018; }
} }
{
double i_7019 = 0;
i_7019 = 1D;
while (true) {
if (!(Le(((V)(i_7019)), n_7005))) break;
double t_7021 = 0;
double m_7022 = 0;
t_7021 = (i_7019 / ToNum(n_7005));
m_7022 = (1D - t_7021);
PushC(@out_7007, ref _mc7012[798], Arr(((V)(((((m_7022 * m_7022) * ToNum(GetI(p_7008, 0))) + (((2D * m_7022) * t_7021) * ToNum(GetI(a_7013, 0)))) + ((t_7021 * t_7021) * ToNum(GetI(b_7014, 0)))))), ((V)(((((m_7022 * m_7022) * ToNum(GetI(p_7008, 1))) + (((2D * m_7022) * t_7021) * ToNum(GetI(a_7013, 1)))) + ((t_7021 * t_7021) * ToNum(GetI(b_7014, 1))))))));
i_7019++;
}
}
p_7008 = b_7014;
} else {
if (SEqS(GetC(g_7010, "c", ref _ic7011[3665]), "C")) {
V a_7023 = default;
V b_7024 = default;
V c_7025 = default;
{ V _t7026 = GetC(g_7010, "p", ref _ic7011[3666]);
{ V _t7027 = ListOf(_t7026);
{ V _t7028 = GetIdx(_t7027, 0D);
a_7023 = _t7028; }
{ V _t7029 = GetIdx(_t7027, 1D);
b_7024 = _t7029; }
{ V _t7030 = GetIdx(_t7027, 2D);
c_7025 = _t7030; }
} }
{
double i_7031 = 0;
i_7031 = 1D;
while (true) {
if (!(Le(((V)(i_7031)), n_7005))) break;
double t_7033 = 0;
double m_7034 = 0;
t_7033 = (i_7031 / ToNum(n_7005));
m_7034 = (1D - t_7033);
PushC(@out_7007, ref _mc7012[799], Arr(((V)(((((((m_7034 * m_7034) * m_7034) * ToNum(GetI(p_7008, 0))) + ((((3D * m_7034) * m_7034) * t_7033) * ToNum(GetI(a_7023, 0)))) + ((((3D * m_7034) * t_7033) * t_7033) * ToNum(GetI(b_7024, 0)))) + (((t_7033 * t_7033) * t_7033) * ToNum(GetI(c_7025, 0)))))), ((V)(((((((m_7034 * m_7034) * m_7034) * ToNum(GetI(p_7008, 1))) + ((((3D * m_7034) * m_7034) * t_7033) * ToNum(GetI(a_7023, 1)))) + ((((3D * m_7034) * t_7033) * t_7033) * ToNum(GetI(b_7024, 1)))) + (((t_7033 * t_7033) * t_7033) * ToNum(GetI(c_7025, 1))))))));
i_7031++;
}
}
p_7008 = c_7025;
}
}
}
}
}
return @out_7007;
return default;
}, 2, "", true);
hull_35 = Fn(Natives.HullFn, 1, "hull", true);
closedD_36 = Fn((V _arrowThis7042, int _argc7035, V P_7041, V _a7038, V _a7039, V _a7040, V[] _rest7036) => {
V n_7043 = default;
JsStrBuf s_7044 = null;
n_7043 = GetLen(P_7041);
if (LtN(n_7043, 3D)) {
return ((V)(""));
}
s_7044 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H423(ToNum(GetI(GetI(P_7041, 0), 0)))).S(" ").N(H423(ToNum(GetI(GetI(P_7041, 0), 1)))).End());
{
double i_7045 = 0;
i_7045 = 0D;
while (true) {
if (!(Lt(((V)(i_7045)), n_7043))) break;
V p0_7047 = default;
V p1_7048 = default;
V p2_7049 = default;
V p3_7050 = default;
p0_7047 = GetIdx(P_7041, (ToNum(Add(((V)((i_7045 - 1D))), n_7043)) % ToNum(n_7043)));
p1_7048 = GetIdx(P_7041, i_7045);
p2_7049 = GetIdx(P_7041, ((i_7045 + 1D) % ToNum(n_7043)));
p3_7050 = GetIdx(P_7041, ((i_7045 + 2D) % ToNum(n_7043)));
s_7044.S(" C").N(H423(ToNum(Add(GetI(p1_7048, 0), ((V)(((ToNum(GetI(p2_7049, 0)) - ToNum(GetI(p0_7047, 0))) / 6D))))))).S(" ").N(H423(ToNum(Add(GetI(p1_7048, 1), ((V)(((ToNum(GetI(p2_7049, 1)) - ToNum(GetI(p0_7047, 1))) / 6D))))))).S(" ").N(H423((ToNum(GetI(p2_7049, 0)) - ((ToNum(GetI(p3_7050, 0)) - ToNum(GetI(p1_7048, 0))) / 6D)))).S(" ").N(H423((ToNum(GetI(p2_7049, 1)) - ((ToNum(GetI(p3_7050, 1)) - ToNum(GetI(p1_7048, 1))) / 6D)))).S(" ").N(H423(ToNum(GetI(p2_7049, 0)))).S(" ").N(H423(ToNum(GetI(p2_7049, 1))));
i_7045++;
}
}
return ((V)(string.Concat(s_7044.Str, "Z")));
return default;
}, 1, "", true);
ellAx_37 = Fn((V _arrowThis7060, int _argc7051, V cx_7057, V cy_7058, V A_7059, V _a7056, V[] _rest7052) => {
double a_7061 = 0;
double b_7062 = 0;
double c_7063 = 0;
double tr_7064 = 0;
double df_7065 = 0;
a_7061 = 0D;
b_7062 = 0D;
c_7063 = 0D;
{
foreach (V _k7066 in new JsIter(A_7059)) {
V v_7067 = default;
v_7067 = _k7066;
a_7061 = (a_7061 + (ToNum(GetI(v_7067, 0)) * ToNum(GetI(v_7067, 0))));
b_7062 = (b_7062 + (ToNum(GetI(v_7067, 0)) * ToNum(GetI(v_7067, 1))));
c_7063 = (c_7063 + (ToNum(GetI(v_7067, 1)) * ToNum(GetI(v_7067, 1))));
}
}
tr_7064 = ((a_7061 + c_7063) / 2D);
df_7065 = System.Math.Sqrt(Max(0D, ((((a_7061 - c_7063) * (a_7061 - c_7063)) / 4D) + (b_7062 * b_7062))));
return Call(ellS_27, V.Undef, cx_7057, cy_7058, ((V)(System.Math.Sqrt((tr_7064 + df_7065)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_7064 - df_7065))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_7062), (a_7061 - c_7063))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
ellAx1_38 = Fn((V _arrowThis7077, int _argc7068, V cx_7074, V cy_7075, V A_7076, V _a7073, V[] _rest7069) => {
double a_7078 = 0;
double b_7079 = 0;
double c_7080 = 0;
double tr_7081 = 0;
double df_7082 = 0;
a_7078 = 0D;
b_7079 = 0D;
c_7080 = 0D;
{
double i_7083 = 0;
i_7083 = 0D;
while (true) {
if (!(Lt(((V)(i_7083)), GetLen(A_7076)))) break;
V v_7085 = default;
v_7085 = GetIdx(A_7076, i_7083);
a_7078 = (a_7078 + (ToNum(GetI(v_7085, 0)) * ToNum(GetI(v_7085, 0))));
b_7079 = (b_7079 + (ToNum(GetI(v_7085, 0)) * ToNum(GetI(v_7085, 1))));
c_7080 = (c_7080 + (ToNum(GetI(v_7085, 1)) * ToNum(GetI(v_7085, 1))));
i_7083++;
}
}
tr_7081 = ((a_7078 + c_7080) / 2D);
df_7082 = System.Math.Sqrt(Max(0D, ((((a_7078 - c_7080) * (a_7078 - c_7080)) / 4D) + (b_7079 * b_7079))));
return Call(ellS1_29, V.Undef, cx_7074, cy_7075, ((V)(System.Math.Sqrt((tr_7081 + df_7082)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_7081 - df_7082))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_7079), (a_7078 - c_7080))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
earSec_39 = Fn((V _arrowThis7094, int _argc7086, V e_7092, V poly_7093, V _a7090, V _a7091, V[] _rest7087) => {
MC[] _mc7122 = _mc;
IC[] _ic7106 = _ic;
V px_7095 = default;
V py_7096 = default;
V ux_7097 = default;
V uy_7098 = default;
double nx_7099 = 0;
V ny_7100 = default;
V A_7101 = default;
V amax_7102 = default;
double amin_7103 = 0;
V secs_7104 = default;
{ V _t7105 = GetC(e_7092, "pivot", ref _ic7106[3667]);
{ V _t7107 = ListOf(_t7105);
{ V _t7108 = GetIdx(_t7107, 0D);
px_7095 = _t7108; }
{ V _t7109 = GetIdx(_t7107, 1D);
py_7096 = _t7109; }
} }
ux_7097 = GetC(e_7092, "ux", ref _ic7106[3668]);
uy_7098 = GetC(e_7092, "uy", ref _ic7106[3669]);
nx_7099 = (-ToNum(uy_7098));
ny_7100 = ux_7097;
A_7101 = InvokeC(poly_7093, "map", ref _mc7122[800], FnTup((V _arrowThis7121, int _argc7110, V _a7112, V _a7113, V _a7114, V _a7115, V[] _rest7111) => {
V x_7118 = default;
V y_7120 = default;
{ V _t7116 = ListOf(_a7112);
{ V _t7117 = GetIdx(_t7116, 0D);
x_7118 = _t7117; }
{ V _t7119 = GetIdx(_t7116, 1D);
y_7120 = _t7119; }
}
return new Tup(((V)((((ToNum(x_7118) - ToNum(px_7095)) * ToNum(ux_7097)) + ((ToNum(y_7120) - ToNum(py_7096)) * ToNum(uy_7098))))), ((V)((((ToNum(x_7118) - ToNum(px_7095)) * nx_7099) + ((ToNum(y_7120) - ToNum(py_7096)) * ToNum(ny_7100))))));
}, 1, "", true));
amax_7102 = InvokeSpread(GV("Math", ref _ic7106[3670]), "max", new ArrBuilder().Spread(InvokeC(A_7101, "map", ref _mc7122[801], Fn((V _arrowThis7130, int _argc7123, V a_7129, V _a7126, V _a7127, V _a7128, V[] _rest7124) => {
return GetI(a_7129, 0);
}, 1, "", true))).V);
amin_7103 = Max(ToNum(InvokeSpread(GV("Math", ref _ic7106[3671]), "min", new ArrBuilder().Spread(InvokeC(A_7101, "map", ref _mc7122[802], Fn((V _arrowThis7138, int _argc7131, V a_7137, V _a7134, V _a7135, V _a7136, V[] _rest7132) => {
return GetI(a_7137, 0);
}, 1, "", true))).V)), (-4D));
secs_7104 = Arr();
{
double i_7139 = 0;
i_7139 = 0D;
while (true) {
if (!((i_7139 <= 13D))) break;
double a_7141 = 0;
double lo_7142 = 0;
double hi_7143 = 0;
double hw_7144 = 0;
double tc_7145 = 0;
double s_7146 = 0;
a_7141 = (amin_7103 + ((((ToNum(amax_7102) - amin_7103) - 0.5) * i_7139) / 13D));
lo_7142 = 1000000000D;
hi_7143 = (-1000000000D);
{
double j_7147 = 0;
j_7147 = 0D;
while (true) {
if (!(Lt(((V)(j_7147)), GetLen(A_7101)))) break;
V p_7149 = default;
V q_7150 = default;
p_7149 = GetIdx(A_7101, j_7147);
q_7150 = GetIdx(A_7101, ((j_7147 + 1D) % ToNum(GetLen(A_7101))));
if (((((ToNum(GetI(p_7149, 0)) - a_7141) * (ToNum(GetI(q_7150, 0)) - a_7141)) <= 0D) && !SEq(GetI(p_7149, 0), GetI(q_7150, 0)))) {
V t_7151 = default;
t_7151 = Add(GetI(p_7149, 1), ((V)((((ToNum(GetI(q_7150, 1)) - ToNum(GetI(p_7149, 1))) * (a_7141 - ToNum(GetI(p_7149, 0)))) / (ToNum(GetI(q_7150, 0)) - ToNum(GetI(p_7149, 0)))))));
lo_7142 = Min(lo_7142, ToNum(t_7151));
hi_7143 = Max(hi_7143, ToNum(t_7151));
}
j_7147++;
}
}
if ((lo_7142 > hi_7143)) {
goto _cont7140;
}
hw_7144 = Max(0.8, ((hi_7143 - lo_7142) / 2D));
tc_7145 = ((hi_7143 + lo_7142) / 2D);
s_7146 = H419((a_7141 / ToNum(amax_7102)), 0D, 1D);
PushC(secs_7104, ref _mc7122[803], Lit(ref _sh[192], _ln[192], ((V)(s_7146)), Add(Add(px_7095, ((V)((a_7141 * ToNum(ux_7097))))), ((V)((tc_7145 * nx_7099)))), Add(Add(py_7096, ((V)((a_7141 * ToNum(uy_7098))))), ((V)((tc_7145 * ToNum(ny_7100))))), ((V)(hw_7144)), ((V)(Max(0.8, ((hw_7144 * 0.55) * (0.3 + (0.7 * H417(((s_7146 - 0.1) / 0.4))))))))));
_cont7140: ;
i_7139++;
}
}
return Lit(ref _sh[193], _ln[193], secs_7104, amax_7102, ((V)(nx_7099)), ny_7100);
return default;
}, 2, "", true);
mk_40 = Fn((V _arrowThis7161, int _argc7152, V tag_7158, V at_7159, V par_7160, V _a7157, V[] _rest7153) => {
MC[] _mc7164 = _mc;
IC[] _ic7163 = _ic;
V e_7162 = default;
e_7162 = InvokeC(GV("document", ref _ic7163[3672]), "createElementNS", ref _mc7164[804], NS_10, tag_7158);
{
foreach (V _k7165 in ForInKeys(at_7159)) {
V k_7166 = default;
k_7166 = _k7165;
InvokeC(e_7162, "setAttribute", ref _mc7164[805], k_7166, GetK(at_7159, k_7166));
}
}
if (Truthy(par_7160)) {
InvokeC(par_7160, "appendChild", ref _mc7164[806], e_7162);
}
return e_7162;
return default;
}, 3, "", true);
star4_41 = Fn((V _arrowThis7176, int _argc7167, V x_7173, V y_7174, V r_7175, V _a7172, V[] _rest7168) => {
return ((V)(JsStrBuf.Begin().S("M").N(H423(ToNum(x_7173))).S(" ").N(H423((ToNum(y_7174) - ToNum(r_7175)))).S(" Q").N(H423(ToNum(x_7173))).S(" ").N(H423(ToNum(y_7174))).S(" ").N(H423(ToNum(Add(x_7173, r_7175)))).S(" ").N(H423(ToNum(y_7174))).S(" Q").N(H423(ToNum(x_7173))).S(" ").N(H423(ToNum(y_7174))).S(" ").N(H423(ToNum(x_7173))).S(" ").N(H423(ToNum(Add(y_7174, r_7175)))).S(" Q").N(H423(ToNum(x_7173))).S(" ").N(H423(ToNum(y_7174))).S(" ").N(H423((ToNum(x_7173) - ToNum(r_7175)))).S(" ").N(H423(ToNum(y_7174))).S(" Q").N(H423(ToNum(x_7173))).S(" ").N(H423(ToNum(y_7174))).S(" ").N(H423(ToNum(x_7173))).S(" ").N(H423((ToNum(y_7174) - ToNum(r_7175)))).S("Z").End()));
}, 3, "", true);
DEFS_42 = Lit(ref _sh[200], _ln[200], Lit(ref _sh[199], _ln[199], ((V)(95.5)), ((V)(17D)), Arr(((V)(50D)), ((V)(46D)), ((V)(29D))), Arr(((V)(50D)), ((V)(73D))), Lit(ref _sh[194], _ln[194], ((V)("#e59a58")), ((V)("#ffb8c6")), ((V)("#ffb3c1")), ((V)("#fff1e2")), ((V)("#e8798f")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("#a86a3a")), ((V)("#e08e48")), ((V)("#f0aa6a")), Arr(((V)("#ffe4c0")), ((V)("#f8b77a")), ((V)("#d98a4a")))), Arr(((V)(50D)), ((V)(78D)), ((V)(22D)), ((V)(13D))), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Lit(ref _sh[195], _ln[195], ((V)((-1D))), Arr(((V)(34D)), ((V)(30D))), Arr(((V)(26D)), ((V)(9D))), ((V)("M22 36 Q20 8 30 10 Q38 14 46 24 Z")), ((V)("M28 28 Q28 16 32 16 Q36 18 40 24 Z"))), Lit(ref _sh[196], _ln[196], ((V)(1D)), Arr(((V)(66D)), ((V)(30D))), Arr(((V)(74D)), ((V)(9D))), ((V)("M78 36 Q80 8 70 10 Q62 14 54 24 Z")), ((V)("M72 28 Q72 16 68 16 Q64 18 60 24 Z")))), Arr(Lit(ref _sh[197], _ln[197], ((V)((-1D))), Arr(((V)(30.6)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)(20D))), Arr(((V)(33.2)), ((V)(68.6)))), Lit(ref _sh[198], _ln[198], ((V)(1D)), Arr(((V)(69.4)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)((-20D)))), Arr(((V)(66.8)), ((V)(68.6))))), Arr(Arr(((V)(52D)), ((V)(86D))), Arr(((V)(74D)), ((V)(92D))), Arr(((V)(92D)), ((V)(82D))), Arr(((V)(88D)), ((V)(66D)))), Arr(Arr(((V)(38D)), ((V)(47D))), Arr(((V)(62D)), ((V)(47D)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(81D)), ((V)((-18D)))), Arr(((V)(51D)), ((V)(90D)), ((V)((-35D)))), Arr(((V)(80D)), ((V)(94D)), ((V)((-36D)))), Arr(((V)(90D)), ((V)(71D)), ((V)((-26D))))), ((V)(4.6)), (true ? V.True : V.False), ((V)(13D)), ((V)((-20D))), (true ? V.True : V.False), (true ? V.True : V.False), ((V)(4D)), Arr(((V)("M36 55 Q27 52.5 18 52")), ((V)("M36 58 Q27 58.5 18 60")), ((V)("M64 55 Q73 52.5 82 52")), ((V)("M64 58 Q73 58.5 82 60"))), ((V)("M44 18 L45 24 M56 18 L55 24")), ((V)("M43 21 L44 28 M50 19 L50 27 M57 21 L56 28"))));
SetC(DEFS_42, "biscuit", NewObj(33).Put("G", ((V)(95.5))).Put("top", ((V)(16D))).Put("head", Arr(((V)(50D)), ((V)(44D)), ((V)(28D)))).Put("neck", Arr(((V)(50D)), ((V)(71D)))).Put("c", Lit(ref _sh[201], _ln[201], ((V)("#e8a45a")), ((V)("#e2a056")), ((V)("#7a4a2a")), ((V)("#c98a50")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#efae62")), Arr(((V)("#ffe2b8")), ((V)("#f2b56c")), ((V)("#d48a3e"))), Arr(((V)("#c98a50")), ((V)("#a8693a")), ((V)("#7c4724"))), ((V)("#ffe2b8")))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("#fff3e0")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[202], _ln[202], ((V)((-1D))), (true ? V.True : V.False), Arr(((V)(19D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)(14D))), Arr(((V)(27D)), ((V)(30D))), Arr(((V)(15D)), ((V)(58D))), ((V)("M28 26 Q14 22 10 36 Q8 52 18 60 Q24 62 26 54 Q26 40 32 32Z"))), Lit(ref _sh[203], _ln[203], ((V)(1D)), (true ? V.True : V.False), Arr(((V)(81D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)((-14D)))), Arr(((V)(73D)), ((V)(30D))), Arr(((V)(85D)), ((V)(58D))), ((V)("M72 26 Q86 22 90 36 Q92 52 82 60 Q76 62 74 54 Q74 40 68 32Z"))))).Put("arms", Arr(Lit(ref _sh[204], _ln[204], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[205], _ln[205], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("tailW", ((V)(6D))).Put("tailRoot", Arr(Arr(((V)(62D)), ((V)(86D))), Arr(((V)(67D)), ((V)(83D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51D)), ((V)(79D)), ((V)((-31D)))), Arr(((V)(60D)), ((V)(74D)), ((V)((-34D)))), Arr(((V)(71D)), ((V)(62D)), ((V)((-27D)))))).Put("tailWag", ((V)(1.7))).Put("tailK", ((V)(8D))).Put("tailTaper", Arr(((V)(0.86)), ((V)(0.36)))).Put("tailShade", ((V)("#c9873f"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("faceExtra", Arr(Lit(ref _sh[206], _ln[206], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[207], _ln[207], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)("M44 22 Q50 18 56 22"))).Put("collar", Lit(ref _sh[209], _ln[209], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#ff6f86")), Lit(ref _sh[208], _ln[208], ((V)(64D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#c8445d")), ((V)("#ff9cb0"))))).Put("tag", Lit(ref _sh[210], _ln[210], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#ffd84a")))).V, ref _ic6543[3673]);
SetC(DEFS_42, "waffles", NewObj(34).Put("G", ((V)(95.5))).Put("top", ((V)(15D))).Put("head", Arr(((V)(50D)), ((V)(46D)), ((V)(30D)), ((V)(26.5)))).Put("neck", Arr(((V)(50D)), ((V)(72D)))).Put("c", Lit(ref _sh[211], _ln[211], ((V)("#e8953e")), ((V)("#e0903c")), ((V)("#fff1de")), ((V)("#ffd29a")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#eda052")), Arr(((V)("#ffd29a")), ((V)("#e8953e")), ((V)("#b86424"))), ((V)("#ffd29a")))).Put("grads", Lit(ref _sh[212], _ln[212], Arr(Arr(((V)("0")), ((V)("#fffaf2"))), Arr(((V)("0.6")), ((V)("#fff1de"))), Arr(((V)("1")), ((V)("#f0d9b8")))))).Put("headD", ((V)("M50 20 Q57.38 14.9 61.86 21.98 Q71 19.63 71.92 27.62 Q81.44 28.38 78.64 36.05 Q87.08 39.81 81 46 Q87.08 52.19 78.64 55.95 Q81.44 63.62 71.92 64.38 Q71 72.37 61.86 70.02 Q57.38 77.1 50 72 Q42.62 77.1 38.14 70.02 Q29 72.37 28.08 64.38 Q18.56 63.62 21.36 55.95 Q12.92 52.19 19 46 Q12.92 39.81 21.36 36.05 Q18.56 28.38 28.08 27.62 Q29 19.63 38.14 21.98 Q42.62 14.9 50 20Z"))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("url(#wcr)")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[213], _ln[213], ((V)((-1D))), Arr(((V)(33D)), ((V)(34D))), Arr(((V)(28D)), ((V)(7D))), ((V)("M24 40 Q18 14 28 6 Q40 14 42 34Z"))), Lit(ref _sh[214], _ln[214], ((V)(1D)), Arr(((V)(67D)), ((V)(34D))), Arr(((V)(72D)), ((V)(7D))), ((V)("M76 40 Q82 14 72 6 Q60 14 58 34Z"))))).Put("arms", Arr(Lit(ref _sh[215], _ln[215], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[216], _ln[216], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(50D)), ((V)(79D)), ((V)((-22.5)))), Arr(((V)(51D)), ((V)(77D)), ((V)((-25.5)))), Arr(((V)(52.5)), ((V)(74D)), ((V)((-26.5)))))).Put("tailWag", ((V)(1.9))).Put("tailK", ((V)(8.5))).Put("tailTaper", Arr(((V)(0.92)), ((V)(0.78)))).Put("tailShade", ((V)("#b86424"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("tufts", Arr(Lit(ref _sh[217], _ln[217], Arr(((V)(26D)), ((V)(58D))), ((V)("M26 49 Q29.06 46.57 30.5 50.21 Q34.37 49.63 33.79 53.5 Q37.43 54.94 35 58 Q37.43 61.06 33.79 62.5 Q34.37 66.37 30.5 65.79 Q29.06 69.43 26 67 Q22.94 69.43 21.5 65.79 Q17.63 66.37 18.21 62.5 Q14.57 61.06 17 58 Q14.57 54.94 18.21 53.5 Q17.63 49.63 21.5 50.21 Q22.94 46.57 26 49Z"))), Lit(ref _sh[218], _ln[218], Arr(((V)(74D)), ((V)(58D))), ((V)("M74 49 Q77.06 46.57 78.5 50.21 Q82.37 49.63 81.79 53.5 Q85.43 54.94 83 58 Q85.43 61.06 81.79 62.5 Q82.37 66.37 78.5 65.79 Q77.06 69.43 74 67 Q70.94 69.43 69.5 65.79 Q65.63 66.37 66.21 62.5 Q62.57 61.06 65 58 Q62.57 54.94 66.21 53.5 Q65.63 49.63 69.5 50.21 Q70.94 46.57 74 49Z"))))).Put("faceExtra", Arr(Lit(ref _sh[219], _ln[219], ((V)("M50 30 Q54.77 28.38 57 30.8 Q63.02 30.42 62.12 33 Q67.79 33.96 64 36 Q67.79 38.04 62.12 39 Q63.02 41.58 57 41.2 Q54.77 43.62 50 42 Q45.23 43.62 43 41.2 Q36.98 41.58 37.88 39 Q32.21 38.04 36 36 Q32.21 33.96 37.88 33 Q36.98 30.42 43 30.8 Q45.23 28.38 50 30Z")), ((V)("url(#wcr)")), ((V)(0.85))), Lit(ref _sh[220], _ln[220], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[221], _ln[221], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))), Lit(ref _sh[222], _ln[222], ((V)("M47.5 61 Q50 67 52.5 61Z")), ((V)("#ff7f96"))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)(""))).Put("collar", Lit(ref _sh[224], _ln[224], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#b86424")), Lit(ref _sh[223], _ln[223], ((V)(66D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#7e3f12")), ((V)("#d9894a")), ((V)("#f2c48c"))))).Put("tag", Lit(ref _sh[225], _ln[225], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#fff8ee")), Arr(((V)("#ffffff")), ((V)("#efece6")), ((V)("#b3ada2")), ((V)("#8a8478"))))).V, ref _ic6543[3674]);
SetC(DEFS_42, "truffle", Lit(ref _sh[235], _ln[235], ((V)(95.5)), ((V)(21D)), Arr(((V)(50D)), ((V)(47D)), ((V)(30D)), ((V)(26D))), Arr(((V)(50D)), ((V)(72D))), Lit(ref _sh[226], _ln[226], ((V)("#f095ad")), ((V)("#f4a3b8")), ((V)("#d9718f")), ((V)("#f59ab2")), ((V)("#ff9fb6")), ((V)("#b8506e")), ((V)("#ff7f9a")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#ffb3c6")), Arr(((V)("#ffe6ec")), ((V)("#ffb8c8")), ((V)("#ee8aa6")))), Lit(ref _sh[227], _ln[227], Arr(Arr(((V)("0")), ((V)("#fff6f8"))), Arr(((V)("0.6")), ((V)("#ffe2ea"))), Arr(((V)("1")), ((V)("#f7c3d1"))))), Arr(((V)(50D)), ((V)(77D)), ((V)(23D)), ((V)(15.5))), Arr(((V)(50D)), ((V)(80D)), ((V)(14D)), ((V)(10D)), ((V)("url(#pcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Arr(((V)(0D)), ((V)(3.2)), ((V)(5.6)), ((V)(1.6)))), Arr(Lit(ref _sh[228], _ln[228], ((V)((-1D))), Arr(((V)(32D)), ((V)(30D))), Arr(((V)(27D)), ((V)(13.5))), ((V)("M25 33 Q16 16 28 13 Q38 16 39 27 Z")), ((V)("M27 28 Q22 18 29 17 Q35 19 35 26 Z"))), Lit(ref _sh[229], _ln[229], ((V)(1D)), Arr(((V)(68D)), ((V)(30D))), Arr(((V)(73D)), ((V)(13.5))), ((V)("M75 33 Q84 16 72 13 Q62 16 61 27 Z")), ((V)("M73 28 Q78 18 71 17 Q65 19 65 26 Z")))), Arr(Lit(ref _sh[230], _ln[230], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[231], _ln[231], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3))))), Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D)))), Arr(Arr(((V)(37D)), ((V)(43.5))), Arr(((V)(63D)), ((V)(43.5)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51.5)), ((V)(79D)), ((V)((-24D)))), Arr(((V)(58D)), ((V)(77D)), ((V)((-28D)))), Arr(((V)(66D)), ((V)(76D)), ((V)((-27D)))), Arr(((V)(73D)), ((V)(75D)), ((V)((-24D)))), Arr(((V)(78D)), ((V)(72D)), ((V)((-21D)))), Arr(((V)(79.5)), ((V)(68.5)), ((V)((-19.5)))), Arr(((V)(77D)), ((V)(66.5)), ((V)((-19.5)))), Arr(((V)(74.5)), ((V)(68D)), ((V)((-20.5)))), Arr(((V)(75.5)), ((V)(71D)), ((V)((-21.5)))), Arr(((V)(78D)), ((V)(71.5)), ((V)((-21D))))), ((V)(1.3)), ((V)(2.1)), Arr(((V)(1D)), ((V)(0.78))), ((V)("#d9718f")), Arr(((V)(50D)), ((V)(56D)), ((V)(10D)), ((V)(7D))), V.Null, Arr(((V)(50D)), ((V)(64.6)), ((V)(4.6))), Arr(Arr(((V)(27D)), ((V)(54D))), Arr(((V)(73D)), ((V)(54D)))), Arr(Lit(ref _sh[232], _ln[232], ((V)("M44.60 56.00 C44.60 54.62 45.36 53.50 46.30 53.50 C47.24 53.50 48.00 54.62 48.00 56.00 C48.00 57.38 47.24 58.50 46.30 58.50 C45.36 58.50 44.60 57.38 44.60 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[233], _ln[233], ((V)("M52.00 56.00 C52.00 54.62 52.76 53.50 53.70 53.50 C54.64 53.50 55.40 54.62 55.40 56.00 C55.40 57.38 54.64 58.50 53.70 58.50 C52.76 58.50 52.00 57.38 52.00 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[234], _ln[234], ((V)("M44.50 52.60 C44.50 51.99 45.84 51.50 47.50 51.50 C49.16 51.50 50.50 51.99 50.50 52.60 C50.50 53.21 49.16 53.70 47.50 53.70 C45.84 53.70 44.50 53.21 44.50 52.60Z")), ((V)("#ffffff")), ((V)(0.45)))), Arr(), ((V)("")), ((V)(""))), ref _ic6543[3675]);
SetC(DEFS_42, "ribbit", Lit(ref _sh[248], _ln[248], ((V)(95.5)), ((V)(19D)), Arr(((V)(50D)), ((V)(46D)), ((V)(34D)), ((V)(27D))), Arr(((V)(50D)), ((V)(70D))), Lit(ref _sh[236], _ln[236], ((V)("#b9e88e")), ((V)("#9fdb66")), ((V)("#fff2b8")), ((V)("#3f7a26")), ((V)("#ff4f86")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#9fdb66")), Arr(((V)("#ecffc6")), ((V)("#9fdb66")), ((V)("#5fa63a")))), Lit(ref _sh[237], _ln[237], Arr(Arr(((V)("0")), ((V)("#fffbe2"))), Arr(((V)("0.6")), ((V)("#fff2b8"))), Arr(((V)("1")), ((V)("#f2dc8c"))))), Arr(((V)(50D)), ((V)(78D)), ((V)(23D)), ((V)(15D))), Arr(((V)(50D)), ((V)(81D)), ((V)(15D)), ((V)(10D)), ((V)("url(#fcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(34D)), ((V)(90D))), Arr(((V)(66D)), ((V)(90D)))), Arr(((V)(10.5)), ((V)(5D)), ((V)(8D))), Arr(Arr(((V)((-5D))), ((V)(3.2)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(0D)), ((V)(4D)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(5D)), ((V)(3.2)), ((V)(2.3)), ((V)(2.1)))), Arr(Lit(ref _sh[238], _ln[238], Arr(((V)(33D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M21.00 31.00 C21.00 24.37 26.37 19.00 33.00 19.00 C39.63 19.00 45.00 24.37 45.00 31.00 C45.00 37.63 39.63 43.00 33.00 43.00 C26.37 43.00 21.00 37.63 21.00 31.00Z")), ((V)("url(#g)"))), Lit(ref _sh[239], _ln[239], Arr(((V)(67D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M55.00 31.00 C55.00 24.37 60.37 19.00 67.00 19.00 C73.63 19.00 79.00 24.37 79.00 31.00 C79.00 37.63 73.63 43.00 67.00 43.00 C60.37 43.00 55.00 37.63 55.00 31.00Z")), ((V)("url(#g)")))), (true ? V.True : V.False), Arr(), Arr(Lit(ref _sh[240], _ln[240], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)(15D))), Arr(((V)(33.1)), ((V)(69.5)))), Lit(ref _sh[241], _ln[241], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(66.9)), ((V)(69.5))))), Arr(Arr(((V)(33.5)), ((V)(32D))), Arr(((V)(66.5)), ((V)(32D)))), ((V)(5.6)), V.Null, V.Null, Arr(((V)(50D)), ((V)(52.4)), ((V)(3.8))), Arr(Arr(((V)(26D)), ((V)(56D))), Arr(((V)(74D)), ((V)(56D)))), Arr(Lit(ref _sh[242], _ln[242], ((V)("M41.80 37.00 C41.80 35.78 42.78 34.80 44.00 34.80 C45.22 34.80 46.20 35.78 46.20 37.00 C46.20 38.22 45.22 39.20 44.00 39.20 C42.78 39.20 41.80 38.22 41.80 37.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[243], _ln[243], ((V)("M55.40 38.50 C55.40 37.62 56.12 36.90 57.00 36.90 C57.88 36.90 58.60 37.62 58.60 38.50 C58.60 39.38 57.88 40.10 57.00 40.10 C56.12 40.10 55.40 39.38 55.40 38.50Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[244], _ln[244], ((V)("M21.20 48.00 C21.20 47.01 22.01 46.20 23.00 46.20 C23.99 46.20 24.80 47.01 24.80 48.00 C24.80 48.99 23.99 49.80 23.00 49.80 C22.01 49.80 21.20 48.99 21.20 48.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[245], _ln[245], ((V)("M75.00 47.00 C75.00 45.90 75.90 45.00 77.00 45.00 C78.10 45.00 79.00 45.90 79.00 47.00 C79.00 48.10 78.10 49.00 77.00 49.00 C75.90 49.00 75.00 48.10 75.00 47.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[246], _ln[246], ((V)("M45.60 47.00 C45.60 46.50 46.00 46.10 46.50 46.10 C47.00 46.10 47.40 46.50 47.40 47.00 C47.40 47.50 47.00 47.90 46.50 47.90 C46.00 47.90 45.60 47.50 45.60 47.00Z")), ((V)("#3f7a26"))), Lit(ref _sh[247], _ln[247], ((V)("M52.60 47.00 C52.60 46.50 53.00 46.10 53.50 46.10 C54.00 46.10 54.40 46.50 54.40 47.00 C54.40 47.50 54.00 47.90 53.50 47.90 C53.00 47.90 52.60 47.50 52.60 47.00Z")), ((V)("#3f7a26")))), Arr(), ((V)("")), ((V)(""))), ref _ic6543[3676]);
REST_43 = NewObj(55).Put("sblur", ((V)(0D))).Put("x", ((V)(0D))).Put("lift", ((V)(0D))).Put("tilt", ((V)(0D))).Put("sq", ((V)(0D))).Put("lean", ((V)(0D))).Put("bend", ((V)(0D))).Put("spin", ((V)(0D))).Put("turn", ((V)(0D))).Put("hyaw", ((V)(0D))).Put("twist", ((V)(0D))).Put("pitch", ((V)(0D))).Put("htilt", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("earL", ((V)(0D))).Put("earR", ((V)(0D))).Put("wag", ((V)(0D))).Put("curl", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).Put("close", ((V)(0D))).Put("sl", ((V)(0D))).Put("winkL", ((V)(0D))).Put("winkR", ((V)(0D))).Put("hap", ((V)(0D))).Put("wide", ((V)(0D))).Put("smile", ((V)(0D))).Put("open", ((V)(0D))).Put("mw", ((V)(1D))).Put("frown", ((V)(0D))).Put("blush", ((V)(0D))).Put("hLx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hLz", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hRy", ((V)(0D))).Put("hRz", ((V)(0D))).Put("puff", ((V)(0D))).Put("tongue", ((V)(0D))).Put("sqz", ((V)(0D))).Put("cross", ((V)(0D))).Put("teary", ((V)(0D))).Put("red", ((V)(0D))).Put("green", ((V)(0D))).Put("sit", ((V)(0D))).Put("bristle", ((V)(0D))).Put("dbb", ((V)(0D))).Put("dbh", ((V)(0D))).Put("dbs", ((V)(0D))).Put("wsk", ((V)(0D))).Put("prs", ((V)(0D))).Put("noArm", ((V)(0D))).V;
AR_44 = Fn((V _arrowThis7184, int _argc7177, V K_7183, V _a7180, V _a7181, V _a7182, V[] _rest7178) => {
return Lit(ref _sh[249], _ln[249], K_7183, K_7183);
}, 1, "", true);
ER_45 = Fn((V _arrowThis7192, int _argc7185, V K_7191, V _a7188, V _a7189, V _a7190, V[] _rest7186) => {
return Lit(ref _sh[250], _ln[250], K_7191, K_7191);
}, 1, "", true);
STATES_46 = Lit(ref _sh[261], _ln[261], Lit(ref _sh[252], _ln[252], ((V)(8400D)), (true ? V.True : V.False), Lit(ref _sh[251], _ln[251], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(4200D)), ((V)(0.012)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(0.9)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.9))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(1.4)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-1.4))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(9D)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-9D))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(5200D)), ((V)(0D))), Arr(((V)(5280D)), ((V)((-9D))), ((V)("o"))), Arr(((V)(5420D)), ((V)(4D)), ((V)("io"))), Arr(((V)(5600D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[254], _ln[254], ((V)(6590D)), ((V)(0.4)), ((V)(0D)), Arr(Arr(((V)(1080D)), ((V)("blink"))), Arr(((V)(3740D)), ((V)("blink"))), Arr(((V)(5350D)), ((V)("blink")))), Lit(ref _sh[253], _ln[253], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)((-0.85))), ((V)("o"))), Arr(((V)(420D)), ((V)((-0.85))), ((V)("l"))), Arr(((V)(580D)), ((V)(0.85)), ((V)("o"))), Arr(((V)(880D)), ((V)(0.85)), ((V)("l"))), Arr(((V)(1080D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1780D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1940D)), ((V)((-0.8))), ((V)("o"))), Arr(((V)(2240D)), ((V)((-0.8))), ((V)("l"))), Arr(((V)(3740D)), ((V)(0.8)), ((V)("io"))), Arr(((V)(3990D)), ((V)(0.8)), ((V)("l"))), Arr(((V)(4190D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1780D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1940D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(2240D)), ((V)((-0.6))), ((V)("l"))), Arr(((V)(3740D)), ((V)((-0.55))), ((V)("io"))), Arr(((V)(3990D)), ((V)((-0.55))), ((V)("l"))), Arr(((V)(4190D)), ((V)(0.8)), ((V)("io"))), Arr(((V)(4890D)), ((V)(0.8)), ((V)("l"))), Arr(((V)(5090D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)(9D)), ((V)("io"))), Arr(((V)(1880D)), ((V)(9D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5350D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(5850D)), ((V)((-8D))), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(1880D)), ((V)((-6D))), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4050D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4500D)), ((V)(3D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(3D)), ((V)("l"))), Arr(((V)(5350D)), ((V)(4D)), ((V)("io"))), Arr(((V)(5850D)), ((V)(4D)), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)(4D)), ((V)("io"))), Arr(((V)(1880D)), ((V)(4D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4050D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4500D)), ((V)(3D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(3D)), ((V)("l"))), Arr(((V)(5350D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(5850D)), ((V)((-6D))), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1880D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2300D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(3050D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3800D)), ((V)(0.5)), ((V)("o"))), Arr(((V)(4050D)), ((V)(0.5)), ((V)("l"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1880D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0.06)), ((V)("io"))), Arr(((V)(3050D)), ((V)(0.12)), ((V)("i"))), Arr(((V)(3800D)), ((V)(0.06)), ((V)("o"))), Arr(((V)(4050D)), ((V)(0.06)), ((V)("l"))), Arr(((V)(4500D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(4950D)), ((V)((-0.2))), ((V)("l"))), Arr(((V)(5350D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(4950D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5350D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0.6)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-0.22))), ((V)("io"))), Arr(((V)(4000D)), ((V)(0.22)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(4000D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)(10D)), ((V)("io"))), Arr(((V)(4000D)), ((V)((-10D))), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1150D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1550D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(1950D)), ((V)(1.5)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-3.3))), ((V)("io"))), Arr(((V)(4000D)), ((V)(3.3)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(5000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5450D)), ((V)((-1.5))), ((V)("io"))), Arr(((V)(5950D)), ((V)((-1.5))), ((V)("l"))), Arr(((V)(6350D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2560D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(4060D)), ((V)(2D)), ((V)("io"))), Arr(((V)(4660D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2560D)), ((V)(2D)), ((V)("io"))), Arr(((V)(4060D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(4660D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2060D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(4000D)), ((V)(6D)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2060D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)(6D)), ((V)("io"))), Arr(((V)(4000D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(4100D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4550D)), ((V)(0.025)), ((V)("io"))), Arr(((V)(5000D)), ((V)(0.025)), ((V)("l"))), Arr(((V)(5400D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[255], _ln[255], ((V)(5400D)), ((V)(1800D)), NewObj(8).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)((-0.05))), ((V)("o"))), Arr(((V)(480D)), ((V)(0.38)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.4)), ((V)("l"))), Arr(((V)(1030D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(1180D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(1340D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(1520D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.85)), ((V)("o"))), Arr(((V)(920D)), ((V)(0.85))), Arr(((V)(1040D)), ((V)(0D)), ((V)("o"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(1D)), ((V)("o"))), Arr(((V)(1500D)), ((V)(1D))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0.45)), ((V)("o"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(980D)), ((V)(0D))), Arr(((V)(1110D)), ((V)(3.5)), ((V)("o"))), Arr(((V)(1240D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(18D)), ((V)("io"))), Arr(((V)(900D)), ((V)(20D))), Arr(((V)(1050D)), ((V)((-4D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(12D)), ((V)("io"))), Arr(((V)(900D)), ((V)(14D))), Arr(((V)(1050D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(1000D)), ((V)(0.6))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[256], _ln[256], ((V)(5400D)), Arr(Arr(((V)(1750D)), ((V)("blink"))), Arr(((V)(4450D)), ((V)("blink")))), NewObj(7).Put("spin", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-25D))), ((V)("io"))), Arr(((V)(1450D)), ((V)(375D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(360D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(360D))), Arr(((V)(3200D)), ((V)(335D)), ((V)("io"))), Arr(((V)(4150D)), ((V)(735D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(720D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(900D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3600D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(700D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(1250D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(1600D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(3400D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(3950D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(4300D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(550D)), ((V)(0D))), Arr(((V)(850D)), ((V)(4D)), ((V)("o"))), Arr(((V)(1200D)), ((V)(4D))), Arr(((V)(1450D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3250D)), ((V)(0D))), Arr(((V)(3550D)), ((V)(4D)), ((V)("o"))), Arr(((V)(3900D)), ((V)(4D))), Arr(((V)(4150D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(750D)), ((V)(35D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(35D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(3450D)), ((V)(35D)), ((V)("o"))), Arr(((V)(4000D)), ((V)(35D))), Arr(((V)(4200D)), ((V)(0D)), ((V)("io")))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(1700D)), ((V)(0.7))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(4400D)), ((V)(0.7))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(1D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(1D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(1D))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[257], _ln[257], ((V)(5700D)), ((V)(1900D)), NewObj(7).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0.24)), ((V)("io"))), Arr(((V)(410D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(640D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(780D)), ((V)((-0.12))), ((V)("i"))), Arr(((V)(820D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(960D)), ((V)((-0.07))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.035)), ((V)("io"))), Arr(((V)(1260D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)(0D))), Arr(((V)(620D)), ((V)(18D)), ((V)("o"))), Arr(((V)(820D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(460D)), ((V)(38D)), ((V)("o"))), Arr(((V)(700D)), ((V)(26D)), ((V)("io"))), Arr(((V)(830D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(450D)), ((V)(10D)), ((V)("o"))), Arr(((V)(650D)), ((V)(2D)), ((V)("io"))), Arr(((V)(830D)), ((V)(12D)), ((V)("o"))), Arr(((V)(1000D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io")))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(450D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(850D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(500D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(820D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(430D)), ((V)(0D)), ((V)("io"))), Arr(((V)(800D)), ((V)(0D))), Arr(((V)(840D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[258], _ln[258], ((V)(7200D)), ((V)(2400D)), NewObj(10).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(270D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(600D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(640D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(760D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(860D)), ((V)(0.18)), ((V)("io"))), Arr(((V)(930D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(1140D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(1260D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(1300D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(1440D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)(13D)), ((V)("o"))), Arr(((V)(640D)), ((V)(0D)), ((V)("i"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(13D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("i"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-7D))), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(7D)), ((V)("io"))), Arr(((V)(1360D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(720D)), ((V)(4D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(3D)), ((V)("io"))), Arr(((V)(1380D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(330D)), ((V)(48D)), ((V)("o"))), Arr(((V)(640D)), ((V)(40D))), Arr(((V)(700D)), ((V)(24D)), ((V)("io"))), Arr(((V)(860D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(990D)), ((V)(48D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(40D))), Arr(((V)(1400D)), ((V)(24D)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io")))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(16D)), ((V)("io"))), Arr(((V)(600D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(900D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(1500D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1800D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(2100D)), ((V)(10D)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.5))))).Put("ly", Arr(Arr(((V)(0D)), ((V)((-0.3)))))).V), Lit(ref _sh[259], _ln[259], ((V)(5200D)), Arr(Arr(((V)(2400D)), ((V)("blink2")))), NewObj(14).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0.16)), ((V)("o"))), Arr(((V)(380D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(700D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(900D)), ((V)(0.12)), ((V)("o"))), Arr(((V)(1050D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)(0.1)), ((V)("o"))), Arr(((V)(3900D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(4200D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(4350D)), ((V)(0.08)), ((V)("o"))), Arr(((V)(4550D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(560D)), ((V)(9D)), ((V)("o"))), Arr(((V)(880D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3820D)), ((V)(0D))), Arr(((V)(4020D)), ((V)(6D)), ((V)("o"))), Arr(((V)(4300D)), ((V)(0D)), ((V)("i"))))).Put("x", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(880D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(2500D)), ((V)((-7D)))), Arr(((V)(3300D)), ((V)(0D)), ((V)("io"))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-5D))), ((V)("o"))), Arr(((V)(880D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1100D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(900D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io"))))).Put("wide", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(340D)), ((V)(1D)), ((V)("o"))), Arr(((V)(2300D)), ((V)(1D))), Arr(((V)(2700D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.3))), Arr(((V)(3800D)), ((V)(1D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(1D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.7)), ((V)("o"))), Arr(((V)(1900D)), ((V)(0.65))), Arr(((V)(2300D)), ((V)(0.15)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.1))), Arr(((V)(3800D)), ((V)(0.65)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.55))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(280D)), ((V)(1D))), Arr(((V)(360D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(2300D)), ((V)(0.6))), Arr(((V)(2700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(1D))), Arr(((V)(3800D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.6))), Arr(((V)(4900D)), ((V)(1D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)(34D)), ((V)("o"))), Arr(((V)(1900D)), ((V)(30D))), Arr(((V)(2400D)), ((V)(8D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(8D))), Arr(((V)(3800D)), ((V)(34D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(30D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-12D))), ((V)("o"))), Arr(((V)(1700D)), ((V)((-10D)))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)((-10D))), ((V)("o"))), Arr(((V)(4500D)), ((V)((-8D)))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Put("lx", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2500D)), ((V)(0D))), Arr(((V)(2650D)), ((V)((-0.9))), ((V)("o"))), Arr(((V)(3000D)), ((V)((-0.9)))), Arr(((V)(3150D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(3550D)), ((V)(0.9))), Arr(((V)(3700D)), ((V)(0D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2550D)), ((V)(0D))), Arr(((V)(2900D)), ((V)((-0.35))), ((V)("io"))), Arr(((V)(3100D)), ((V)((-0.35)))), Arr(((V)(3450D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(3600D)), ((V)(0.35))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.25)), ((V)("o"))), Arr(((V)(1500D)), ((V)(0.2))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(2000D)), ((V)(0.6))), Arr(((V)(2600D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[260], _ln[260], ((V)(9000D)), (true ? V.True : V.False), Arr(Arr(((V)(8550D)), ((V)("blink2")))), NewObj(10).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.9))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(1D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(1100D)), ((V)((-0.08)))), Arr(((V)(1500D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(2800D)), ((V)(0.05))), Arr(((V)(4100D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(5400D)), ((V)(0.03)), ((V)("s"))), Arr(((V)(6700D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(8000D)), ((V)(0.05)), ((V)("s"))), Arr(((V)(8250D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(8500D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(8800D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(36D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(36D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io")))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(2300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(2800D)), ((V)(1D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(1D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("o"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.4))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2800D)), ((V)((-0.4))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.4)))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(7D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(7D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(8D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(8D))), Arr(((V)(8300D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io")))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(8200D)), ((V)(0.3))), Arr(((V)(8400D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3400D)), ((V)((-0.3))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.3)))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io"))))).V));
RELEASE_47 = Lit(ref _sh[262], _ln[262], ((V)(1000D)), NewObj(5).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(3D)), ((V)("o"))), Arr(((V)(270D)), ((V)(0D)), ((V)("i"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(700D)), ((V)(0.8))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(300D)), ((V)(6D)), ((V)("io"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io")))))).V);
POKE_48 = Fn((V _arrowThis7200, int _argc7193, V s_7199, V _a7196, V _a7197, V _a7198, V[] _rest7194) => {
return Lit(ref _sh[264], _ln[264], ((V)(1100D)), Lit(ref _sh[263], _ln[263], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)((4D * ToNum(s_7199)))), ((V)("o"))), Arr(((V)(300D)), ((V)(((-1.6) * ToNum(s_7199)))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(40D)), ((V)(1D)), ((V)("o"))), Arr(((V)(170D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(850D)), ((V)(0.3))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)(0.06)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(380D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(580D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(680D)), ((V)((-0.01))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))))));
}, 1, "", true);
HYAW_49 = New(GV("Set", ref _ic6543[3677]), Arr());
SOFT_50 = New(GV("Set", ref _ic6543[3678]), Arr(((V)("mittens")), ((V)("biscuit")), ((V)("prickle")), ((V)("nibbles")), ((V)("quill")), ((V)("poppy")), ((V)("duchess")), ((V)("mamapaws")), ((V)("waffles")), ((V)("truffle")), ((V)("ribbit"))));
DENT_52 = Lit(ref _sh[266], _ln[266], ((V)(600D)), Lit(ref _sh[265], _ln[265], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(50D)), ((V)(0.05)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(360D)), ((V)(0D)), ((V)("io"))))));
PRE_57 = Lit(ref _sh[290], _ln[290], Lit(ref _sh[267], _ln[267], ((V)(3D)), ((V)(9D)), ((V)((-6D))), ((V)(90D)), ((V)(650D)), Arr(((V)(0.5)), ((V)(0.9))), Arr(((V)("#d9a35a")), ((V)("#b77a3a")), ((V)("#f0c890"))), ((V)("dot"))), Lit(ref _sh[268], _ln[268], ((V)(5D)), ((V)(20D)), ((V)((-16D))), ((V)(80D)), ((V)(750D)), Arr(((V)(0.7)), ((V)(1.2))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[269], _ln[269], ((V)(8D)), ((V)(28D)), ((V)((-28D))), ((V)(95D)), ((V)(820D)), Arr(((V)(0.8)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[270], _ln[270], ((V)(1D)), ((V)(0.6)), ((V)(3D)), ((V)(16D)), ((V)(1150D)), Arr(((V)(1D)), ((V)(1.2))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[271], _ln[271], ((V)(2D)), ((V)(5D)), ((V)(24D)), ((V)((-15D))), ((V)(75D)), ((V)(760D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop")), ((V)(1D))), Lit(ref _sh[272], _ln[272], ((V)(2D)), ((V)(7D)), ((V)((-9D))), ((V)((-3D))), ((V)(1700D)), Arr(((V)(1.2)), ((V)(2.6))), ((V)("bubble"))), Lit(ref _sh[273], _ln[273], ((V)(1D)), ((V)(3D)), ((V)(7D)), ((V)((-6D))), ((V)((-1.5))), ((V)(2600D)), Arr(((V)(3.6)), ((V)(4.6))), ((V)("bubble")), ((V)(1D))), Lit(ref _sh[274], _ln[274], ((V)(4D)), ((V)(16D)), ((V)((-6D))), ((V)(0D)), ((V)(700D)), Arr(((V)(1.4)), ((V)(2.4))), Arr(((V)("#fff3a0")), ((V)("#ffffff"))), ((V)("star"))), Lit(ref _sh[275], _ln[275], ((V)(1D)), ((V)(7D)), ((V)((-12D))), ((V)((-2D))), ((V)(1300D)), Arr(((V)(0.8)), ((V)(1.1))), ((V)("heart"))), Lit(ref _sh[276], _ln[276], ((V)(1D)), ((V)(7D)), ((V)((-7D))), ((V)((-1D))), ((V)(1900D)), Arr(((V)(1D)), ((V)(1.3))), Arr(((V)("#8fae55")), ((V)("#a3c266"))), ((V)("wave"))), Lit(ref _sh[277], _ln[277], ((V)(2D)), ((V)(3D)), ((V)((-13D))), ((V)((-4D))), ((V)(900D)), Arr(((V)(1.6)), ((V)(2.6))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[278], _ln[278], ((V)(2D)), ((V)(9D)), ((V)((-3D))), ((V)(0D)), ((V)(1300D)), Arr(((V)(1.6)), ((V)(2.8))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[279], _ln[279], ((V)(1D)), ((V)(2D)), ((V)(20D)), ((V)((-10D))), ((V)(70D)), ((V)(800D)), Arr(((V)(0.7)), ((V)(0.8))), Arr(((V)("#2a1a30"))), ((V)("seed")), ((V)(1D))), Lit(ref _sh[280], _ln[280], ((V)(9D)), ((V)(20D)), ((V)(2D)), ((V)(18D)), ((V)(620D)), Arr(((V)(0.5)), ((V)(1D))), Arr(((V)("#d6f2fc")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[281], _ln[281], ((V)(1D)), ((V)(9D)), ((V)((-11D))), ((V)((-2D))), ((V)(1400D)), Arr(((V)(1D)), ((V)(1D))), Arr(((V)("#8f3cf2")), ((V)("#ff5cc6")), ((V)("#2f7fd6"))), ((V)("note"))), Lit(ref _sh[282], _ln[282], ((V)(1D)), ((V)(0D)), ((V)(2D)), ((V)(20D)), ((V)(900D)), Arr(((V)(1.1)), ((V)(1.1))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[283], _ln[283], ((V)(1D)), ((V)(0D)), ((V)(2.2)), ((V)((-24D))), ((V)(120D)), ((V)(3600D)), Arr(((V)(1D)), ((V)(1.15))), ((V)("duck")), ((V)(1D)), ((V)(1D))), Lit(ref _sh[284], _ln[284], ((V)(3D)), ((V)(8D)), ((V)((-2D))), ((V)(5D)), ((V)(1500D)), Arr(((V)(0.35)), ((V)(0.75))), Arr(((V)("#fff1d6")), ((V)("#d2b6f4")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[285], _ln[285], ((V)(4D)), ((V)(22D)), ((V)((-22D))), ((V)(90D)), ((V)(950D)), Arr(((V)(0.7)), ((V)(0.9))), Arr(((V)("#ffd84a")), ((V)("#7cc8ff")), ((V)("#9be38a")), ((V)("#ffffff")), ((V)("#ff5cc6"))), ((V)("seed"))), Lit(ref _sh[286], _ln[286], ((V)(3D)), ((V)(10D)), ((V)(2D)), ((V)(70D)), ((V)(900D)), Arr(((V)(0.45)), ((V)(0.75))), Arr(((V)("#ffffff")), ((V)("#f2f0ff")), ((V)("#fffbe6"))), ((V)("dot"))), Lit(ref _sh[287], _ln[287], ((V)(3D)), ((V)(14D)), ((V)((-15D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#e8352a")), ((V)("#ff5a4a")), ((V)("#c8241c"))), ((V)("drop"))), Lit(ref _sh[288], _ln[288], ((V)(4D)), ((V)(18D)), ((V)((-20D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.8)), ((V)(1.3))), Arr(((V)("#8a5a3a")), ((V)("#b07a52"))), ((V)("drop"))), Lit(ref _sh[289], _ln[289], ((V)(1D)), ((V)(3D)), ((V)(26D)), ((V)((-3D))), ((V)(0D)), ((V)(1000D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#9ad8cc")), ((V)("#7cc8ff"))), ((V)("wisp")), ((V)(1D))));
DUCK_62 = ((V)("<ellipse cx=\"0.2\" cy=\"-2\" rx=\"3.5\" ry=\"2.3\" fill=\"#e9a512\"/><ellipse cx=\"-0.2\" cy=\"-2.4\" rx=\"3.1\" ry=\"1.9\" fill=\"#ffd43b\"/><path d=\"M-3 -2.6 L-4.5 -4.2 L-2.4 -3.5Z\" fill=\"#ffd43b\"/><path d=\"M-1.6 -2.6 Q0 -1.2 1.4 -2.6\" stroke=\"#e9a512\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"1.95\" cy=\"-4.85\" r=\"1.85\" fill=\"#e9a512\"/><circle cx=\"1.8\" cy=\"-5\" r=\"1.75\" fill=\"#ffd43b\"/><ellipse cx=\"3.7\" cy=\"-4.6\" rx=\"1.05\" ry=\"0.5\" fill=\"#ff8a2a\"/><circle cx=\"2.4\" cy=\"-5.4\" r=\"0.36\" fill=\"#2a1a30\"/><ellipse cx=\"1.1\" cy=\"-5.8\" rx=\"0.6\" ry=\"0.35\" fill=\"#fff8d0\"/><ellipse cx=\"-1.2\" cy=\"-3.3\" rx=\"1\" ry=\"0.4\" fill=\"#fff8d0\" opacity=\"0.8\"/>"));
bub_63 = Fn((V _arrowThis7211, int _argc7201, V x_7207, V y_7208, V r_7209, V op_7210, V[] _rest7202) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N(H423(ToNum(x_7207))).S("\" cy=\"").N(H423(ToNum(y_7208))).S("\" r=\"").N(H423(ToNum(r_7209))).S("\" fill=\"#ffffff\" stroke=\"#cfe8f4\" stroke-width=\"0.35\" opacity=\"").N(H423(ToNum(op_7210))).S("\"/><circle cx=\"").N(H423((ToNum(x_7207) - (ToNum(r_7209) * 0.35)))).S("\" cy=\"").N(H423((ToNum(y_7208) - (ToNum(r_7209) * 0.38)))).S("\" r=\"").N(H423((ToNum(r_7209) * 0.26))).S("\" fill=\"#eaf7ff\" opacity=\"").N(H423(ToNum(op_7210))).S("\"/>").End()));
}, 4, "", true);
blinkC_66 = Fn((V _arrowThis7219, int _argc7212, V t_7218, V _a7215, V _a7216, V _a7217, V[] _rest7213) => {
MC[] _mc7220 = _mc;
return (LtN(t_7218, 0D) ? ((V)(0D)) : (LtN(t_7218, 75D) ? InvokeC(EZ_23, "i", ref _mc7220[807], ((V)((ToNum(t_7218) / 75D)))) : ((V)((LtN(t_7218, 105D) ? 1D : (LtN(t_7218, 240D) ? (1D - ToNum(InvokeC(EZ_23, "o", ref _mc7220[808], ((V)(((ToNum(t_7218) - 105D) / 135D)))))) : 0D))))));
}, 1, "", true);
FX_69 = NewObj(3).Put("sleep", Fn((V _self7221, int _argc7222, V I_7228, V t_7229, V _a7226, V _a7227, V[] _rest7223) => {
IC[] _ic7234 = _ic;
JsStrBuf h_7230 = null;
V x0_7231 = default;
V y0_7232 = default;
if (_self7221.IsNullish) _self7221 = GlobalV;
if ((LtN(t_7229, 2900D) || GtN(t_7229, 8150D))) {
return ((V)(""));
}
h_7230 = JsStrBuf.Local("");
{ V _t7233 = GetC(I_7228, "topW", ref _ic7234[3679]);
{ V _t7235 = ListOf(_t7233);
{ V _t7236 = GetIdx(_t7235, 0D);
x0_7231 = _t7236; }
{ V _t7237 = GetIdx(_t7235, 1D);
y0_7232 = _t7237; }
} }
{
double i_7238 = 0;
i_7238 = 0D;
while (true) {
if (!((i_7238 < 3D))) break;
double u_7240 = 0;
V x_7241 = default;
double y_7242 = 0;
u_7240 = ((((ToNum(t_7229) - 2900D) / 2600D) + (i_7238 / 3D)) % 1D);
x_7241 = Add(Add(Add(x0_7231, ((V)(16D))), ((V)((u_7240 * 14D)))), ((V)((FdLibm.Sin((u_7240 * TAU_12)) * 2D))));
y_7242 = (ToNum(Add(y0_7232, ((V)(4D)))) - (u_7240 * 22D));
h_7230.S("<text x=\"").N(H423(ToNum(x_7241))).S("\" y=\"").N(H423(y_7242)).S("\" font-family=\"Fredoka,sans-serif\" font-weight=\"700\" font-size=\"").N(H423((5D + (u_7240 * 5D)))).S("\" fill=\"#8f3cf2\" stroke=\"#ffffff\" stroke-width=\"0.6\" paint-order=\"stroke\" opacity=\"").N(H423(FdLibm.Sin((System.Math.PI * u_7240)))).S("\">z</text>");
i_7238++;
}
}
return ((V)(h_7230.Str));
return default;
}, 2, "sleep", false)).Put("happy", Fn((V _self7243, int _argc7244, V I_7250, V t_7251, V _a7248, V _a7249, V[] _rest7245) => {
JsStrBuf h_7252 = null;
if (_self7243.IsNullish) _self7243 = GlobalV;
h_7252 = JsStrBuf.Local("");
{
double i_7253 = 0;
i_7253 = 0D;
while (true) {
if (!((i_7253 < 8D))) break;
double a_7255 = 0;
double u_7256 = 0;
double r_7257 = 0;
a_7255 = (((i_7253 / 8D) * TAU_12) + (i_7253 * 0.7));
u_7256 = (((ToNum(t_7251) / 900D) + (i_7253 / 8D)) % 1D);
r_7257 = (36D * (0.55 + (0.45 * u_7256)));
h_7252.S("<path d=\"").V(Call(star4_41, V.Undef, ((V)((50D + (FdLibm.Cos(a_7255) * r_7257)))), ((V)((52D + ((FdLibm.Sin(a_7255) * r_7257) * 0.8)))), ((V)((1.2 + (2.2 * FdLibm.Sin((System.Math.PI * u_7256)))))))).S("\" fill=\"").S((NumTruthy((i_7253 % 2D)) ? "#fff3a0" : "#ffffff")).S("\" opacity=\"").N(H423(FdLibm.Sin((System.Math.PI * u_7256)))).S("\"/>");
i_7253++;
}
}
return ((V)(h_7252.Str));
return default;
}, 2, "happy", false)).Put("surprised", Fn((V _self7258, int _argc7259, V I_7265, V t_7266, V _a7263, V _a7264, V[] _rest7260) => {
MC[] _mc7291 = _mc;
IC[] _ic7273 = _ic;
double u_7267 = 0;
V x0_7268 = default;
V y0_7269 = default;
double a_7270 = 0;
JsStrBuf h_7271 = null;
if (_self7258.IsNullish) _self7258 = GlobalV;
u_7267 = H419(((ToNum(t_7266) - 300D) / 700D), 0D, 1D);
if (((u_7267 <= 0D) || (u_7267 >= 1D))) {
return ((V)(""));
}
{ V _t7272 = GetC(I_7265, "topW", ref _ic7273[3680]);
{ V _t7274 = ListOf(_t7272);
{ V _t7275 = GetIdx(_t7274, 0D);
x0_7268 = _t7275; }
{ V _t7276 = GetIdx(_t7274, 1D);
y0_7269 = _t7276; }
} }
a_7270 = FdLibm.Sin((System.Math.PI * u_7267));
h_7271 = new JsStrBuf("");
InvokeC(Arr(((V)((-34D))), ((V)(0D)), ((V)(34D))), "forEach", ref _mc7291[809], Fn((V _arrowThis7284, int _argc7277, V d_7283, V _a7280, V _a7281, V _a7282, V[] _rest7278) => {
double r_7285 = 0;
double s_7286 = 0;
V x1_7287 = default;
double y1_7288 = 0;
V x2_7289 = default;
double y2_7290 = 0;
r_7285 = (ToNum(d_7283) * D2R_11);
s_7286 = (6D + (u_7267 * 4D));
x1_7287 = Add(x0_7268, ((V)((FdLibm.Sin(r_7285) * s_7286))));
y1_7288 = ((ToNum(y0_7269) - 3D) - (FdLibm.Cos(r_7285) * s_7286));
x2_7289 = Add(x0_7268, ((V)((FdLibm.Sin(r_7285) * (s_7286 + 5D)))));
y2_7290 = ((ToNum(y0_7269) - 3D) - (FdLibm.Cos(r_7285) * (s_7286 + 5D)));
h_7271.S("<path d=\"M").N(H423(ToNum(x1_7287))).S(" ").N(H423(y1_7288)).S(" L").N(H423(ToNum(x2_7289))).S(" ").N(H423(y2_7290)).S("\" stroke=\"#8f3cf2\" stroke-width=\"1.6\" stroke-linecap=\"round\" opacity=\"").N(H423(a_7270)).S("\"/>");
return default;
}, 1, "", true));
return ((V)(h_7271.Str));
return default;
}, 2, "surprised", false)).V;
AOID_71 = 0D;
ALL_76 = New(GV("Set", ref _ic6543[3681]));
raf_77 = ((V)(0D));
last_78 = ((V)(0D));
UID_79 = 0D;
kick_81 = Fn((V _arrowThis7298, int _argc7292, V _a7294, V _a7295, V _a7296, V _a7297, V[] _rest7293) => {
IC[] _ic7299 = _ic;
if (!(Truthy(raf_77))) {
last_78 = ((V)(0D));
raf_77 = Call(GV("requestAnimationFrame", ref _ic7299[3682]), V.Undef, loop_80);
}
return default;
}, 0, "", true);
Call(GV("setInterval", ref _ic6543[3689]), V.Undef, Fn((V _arrowThis7318, int _argc7312, V _a7314, V _a7315, V _a7316, V _a7317, V[] _rest7313) => {
MC[] _mc7320 = _mc;
IC[] _ic7319 = _ic;
V n_7307 = default;
n_7307 = InvokeC(GV("performance", ref _ic7319[3686]), "now", ref _mc7320[811]);
if (Truthy((GetC(ALL_76, "size", ref _ic7319[3687]) is var _t7321 && !Truthy(_t7321) ? _t7321 : (((ToNum(n_7307) - ToNum(last_78)) > 80D) ? V.True : V.False)))) {
V r_7311 = default;
r_7311 = raf_77;
raf_77 = ((V)(0D));
if (Truthy(r_7311)) {
Call(GV("cancelAnimationFrame", ref _ic7319[3688]), V.Undef, r_7311);
}
Call(loop_80, V.Undef, n_7307);
}
return default;
}, 0, "", true), ((V)(50D)));
LPARTS_82 = Arr(Arr(((V)("mane")), ((V)(40D))), Arr(((V)("tail")), ((V)(16D)), ((V)("tube"))), Arr(((V)("body")), ((V)(36D))), Arr(((V)("earL")), ((V)(18D)), ((V)("tube"))), Arr(((V)("earR")), ((V)(18D)), ((V)("tube"))), Arr(((V)("head")), ((V)(40D))), Arr(((V)("armL")), ((V)(16D))), Arr(((V)("armR")), ((V)(16D))), Arr(((V)("footL")), ((V)(13D))), Arr(((V)("footR")), ((V)(13D))));
LOCC_83 = Lit(ref _sh[291], _ln[291], Arr(Arr(((V)("head")), ((V)(0.75))), Arr(((V)("armL")), ((V)(0.6))), Arr(((V)("armR")), ((V)(0.6)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.6)))));
LRECT_84 = ((V)("M-90 -110H190V210H-90Z "));
LOOK0_85 = Lit(ref _sh[292], _ln[292], Arr(((V)(0.75)), ((V)(0.55))), ((V)(0.5)), ((V)(0.42)), ((V)("#fff4dc")), ((V)(1.05)), ((V)(0D)), ((V)(1D)));
MODES_86 = NewObj(4).Put("1", Lit(ref _sh[293], _ln[293], ((V)(0D)))).Put("2", Lit(ref _sh[294], _ln[294], ((V)(0.7)), ((V)("#4a3a2e")))).Put("3", Lit(ref _sh[295], _ln[295], ((V)(1.05)), ((V)("#4a3a2e")))).Put("4", Lit(ref _sh[296], _ln[296], ((V)(1.05)), V.Null)).V;
LOOK_87 = 4D;
rgbP_88 = FnTup((V _arrowThis7329, int _argc7322, V c_7328, V _a7325, V _a7326, V _a7327, V[] _rest7323) => {
MC[] _mc7334 = _mc;
V m_7330 = default;
V h_7331 = default;
V x_7332 = default;
m_7330 = InvokeC(((V)(ToStrS((c_7328 is var _t7333 && Truthy(_t7333) ? _t7333 : ((V)("")))))), "match", ref _mc7334[812], NewRegExp(RX15, "rgba?\\(([\\d.]+),\\s*([\\d.]+),\\s*([\\d.]+)", ""));
if (Truthy(m_7330)) {
return new Tup(((V)(ToNum(GetI(m_7330, 1)))), ((V)(ToNum(GetI(m_7330, 2)))), ((V)(ToNum(GetI(m_7330, 3)))));
}
h_7331 = InvokeC(((V)(ToStrS((c_7328 is var _t7335 && Truthy(_t7335) ? _t7335 : ((V)("")))))), "match", ref _mc7334[813], NewRegExp(RX16, "^#([\\da-f]{3}|[\\da-f]{6})$", "i"));
if (!(Truthy(h_7331))) {
return Tup.Of(V.Null);
}
x_7332 = GetI(h_7331, 1);
if (SEqN(GetLen(x_7332), 3D)) {
x_7332 = InvokeC(x_7332, "replace", ref _mc7334[814], NewRegExp(RX17, ".", "g"), ((V)("$&$&")));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(2D)), ((V)(4D))), "map", ref _mc7334[816], Fn((V _arrowThis7343, int _argc7336, V i_7342, V _a7339, V _a7340, V _a7341, V[] _rest7337) => {
MC[] _mc7344 = _mc;
return ((V)(ParseInt(InvokeC(x_7332, "slice", ref _mc7344[815], i_7342, Add(i_7342, ((V)(2D)))), ((V)(16D)))));
}, 1, "", true)));
return default;
}, 1, "", true);
lineOf_92 = Fn((V _arrowThis7352, int _argc7345, V c_7351, V _a7348, V _a7349, V _a7350, V[] _rest7346) => {
V h_7353 = default;
V s_7354 = default;
V l_7355 = default;
{ Tup _t7356 = CallT(hsl_90, V.Undef, c_7351).Listed();
h_7353 = _t7356.Get(0);
s_7354 = _t7356.Get(1);
l_7355 = _t7356.Get(2);
}
if (LtN(s_7354, 0.1)) {
h_7353 = (LtN(s_7354, 0.03) ? ((V)(0.08)) : h_7353);
s_7354 = ((V)(0.22));
}
return Call(hex_91, V.Undef, Arr(h_7353, ((V)(Min(1D, ((ToNum(s_7354) * 1.12) + 0.06)))), ((V)(Max(0.1, Min(0.42, (ToNum(l_7355) * 0.42)))))));
return default;
}, 1, "", true);
shadeOf_93 = Fn((V _arrowThis7364, int _argc7357, V c_7363, V _a7360, V _a7361, V _a7362, V[] _rest7358) => {
V h_7365 = default;
V s_7366 = default;
V l_7367 = default;
{ Tup _t7368 = CallT(hsl_90, V.Undef, c_7363).Listed();
h_7365 = _t7368.Get(0);
s_7366 = _t7368.Get(1);
l_7367 = _t7368.Get(2);
}
return Call(hex_91, V.Undef, Arr(h_7365, ((V)(Min(1D, ((ToNum(s_7366) * 1.05) + 0.05)))), ((V)((ToNum(l_7367) * 0.55)))));
return default;
}, 1, "", true);
mixHex_94 = Fn((V _arrowThis7378, int _argc7369, V a_7375, V b_7376, V t_7377, V _a7374, V[] _rest7370) => {
MC[] _mc7390 = _mc;
V A_7379 = default;
V B_7380 = default;
A_7379 = Call(rgbP_88, V.Undef, a_7375);
B_7380 = Call(rgbP_88, V.Undef, b_7376);
return Call(hex_91, V.Undef, Call(hsl_90, V.Undef, InvokeC(A_7379, "map", ref _mc7390[817], Fn((V _arrowThis7389, int _argc7381, V v_7387, V i_7388, V _a7385, V _a7386, V[] _rest7382) => {
return Add(v_7387, ((V)(((ToNum(GetK(B_7380, i_7388)) - ToNum(v_7387)) * ToNum(t_7377)))));
}, 2, "", true))));
return default;
}, 3, "", true);
FACE_96 = New(GV("Map", ref _ic6543[3690]));
SVGNS_101 = ((V)("http://www.w3.org/2000/svg"));
FIDGETS_107 = Arr();
FIDK_108 = NewObj(0).V;
PRESS_109 = NewObj(0).V;
REL_110 = NewObj(0).V;
SetC(GV("window", ref _ic6543[3696]), "RiveRig", Lit(ref _sh[297], _ln[297], ((V)(2D)), extOn_18, Fn((V _arrowThis7398, int _argc7391, V m_7397, V _a7394, V _a7395, V _a7396, V[] _rest7392) => {
ARMX_20 = (GtN(m_7397, 0D) ? 1D : (LtN(m_7397, 0D) ? (-1D) : 0D));
return default;
}, 1, "setArmExt", true), Fn((V _arrowThis7405, int _argc7399, V _a7401, V _a7402, V _a7403, V _a7404, V[] _rest7400) => {
return ((V)(ARMX_20));
}, 0, "armExt", true), Fn((V _arrowThis7413, int _argc7406, V m_7412, V _a7409, V _a7410, V _a7411, V[] _rest7407) => {
MC[] _mc7426 = _mc;
LOOK_87 = (SEq(m_7412, (true ? V.True : V.False)) ? 4D : (SEq(m_7412, (false ? V.True : V.False)) ? 0D : Max(0D, Min(4D, ((double)(ToInt32(ToNum(m_7412)) | ToInt32(0D)))))));
InvokeC(ALL_76, "forEach", ref _mc7426[819], Fn((V _arrowThis7421, int _argc7414, V I_7420, V _a7417, V _a7418, V _a7419, V[] _rest7415) => {
MC[] _mc7423 = _mc;
IC[] _ic7422 = _ic;
Call(applyLook_97, V.Undef, I_7420);
try {
Call(tick_67, V.Undef, I_7420, InvokeC(GV("performance", ref _ic7422[3691]), "now", ref _mc7423[818]), ((V)(0.016)));
} catch (System.Exception _ex7424) {
V e_7425 = default;
e_7425 = Caught(_ex7424);

}
return default;
}, 1, "", true));
return default;
}, 1, "setLook", true), Fn((V _arrowThis7433, int _argc7427, V _a7429, V _a7430, V _a7431, V _a7432, V[] _rest7428) => {
return ((V)(LOOK_87));
}, 0, "look", true), lineOf_92, HYAW_49, SOFT_50, DEFS_42, mount_106, STATES_46, REST_43, FIDGETS_107, FIDK_108, PRESS_109, REL_110, PRE_57, EZ_23, kv_24, r2_14, star4_41, clamp_13, SM_16, Fn((V _arrowThis7441, int _argc7434, V o_7440, V _a7437, V _a7438, V _a7439, V[] _rest7435) => {
return Object_assign(STATES_46, o_7440);
}, 1, "add", true), emit_59, Fn((V _arrowThis7449, int _argc7442, V I_7448, V _a7445, V _a7446, V _a7447, V[] _rest7443) => {
MC[] _mc7451 = _mc;
IC[] _ic7450 = _ic;
try {
Call(tick_67, V.Undef, I_7448, InvokeC(GV("performance", ref _ic7450[3692]), "now", ref _mc7451[820]), ((V)(0.016)));
} catch (System.Exception _ex7452) {
V e_7453 = default;
e_7453 = Caught(_ex7452);
if (!(Truthy(GetC(I_7448, "err", ref _ic7450[3693])))) {
SetC(I_7448, "err", ((V)(1D)), ref _ic7450[3694]);
InvokeC(GV("console", ref _ic7450[3695]), "error", ref _mc7451[821], ((V)("RiveRig")), e_7453);
}
}
return default;
}, 1, "tick1", true)), ref _ic6543[3697]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
