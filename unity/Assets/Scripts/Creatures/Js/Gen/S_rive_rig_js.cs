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
        static double H404(double v_407, double a_405, double b_406) { return Max(a_405, Min(b_406, v_407)); }
        // SM (rive-rig.js:21), called directly
        static double H402(double x_403) { x_403 = H404(x_403, 0D, 1D); return ((x_403 * x_403) * (3D - (2D * x_403))); }
        // r2 (rive-rig.js:20), called directly
        static double H408(double n_409) { return (Round((n_409 * 100D)) / 100D); }
        // vis (rive-rig.js:663), called directly
        static double H1227(double z_1215) { return H402(((z_1215 - 1.5) / 6D)); }
        // lerp (rive-rig.js:20), called directly
        static double H2377(double a_2378, double b_2379, double t_2380) { return (a_2378 + ((b_2379 - a_2378) * t_2380)); }
        // hs (rive-rig.js:1078), called directly
        static double H3870(double i_3843) { return ((((FdLibm.Sin(((i_3843 * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D); }
        // wrap (rive-rig.js:82), called directly
        static double H6719(double a_6700) { return FdLibm.Atan2(FdLibm.Sin(a_6700), FdLibm.Cos(a_6700)); }
        // clamp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_clamp(double p0, double p1, double p2) => H404(p0, p1, p2);
        // SM, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_SM(double p0) => H402(p0);
        // r2, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_r2(double p0) => H408(p0);
        // lerp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_lerp(double p0, double p1, double p2) => H2377(p0, p1, p2);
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
RX8 = JsRegExp.Compile("^poke(_|$)", "");
RX9 = JsRegExp.Compile("^bath_", "");
RX10 = JsRegExp.Compile("^hf\\d+$", "");
RX11 = JsRegExp.Compile("Q", "g");
RX12 = JsRegExp.Compile("[MQZ]", "g");
RX13 = JsRegExp.Compile("[CLAHVS]", "i");
RX14 = JsRegExp.Compile("-?\\d+\\.?\\d*", "g");
RX15 = JsRegExp.Compile("rgba?\\(([\\d.]+),\\s*([\\d.]+),\\s*([\\d.]+)", "");
RX16 = JsRegExp.Compile("^#([\\da-f]{3}|[\\da-f]{6})$", "i");
RX17 = JsRegExp.Compile(".", "g");
_ic = NewIC(3514);
_mc = NewMC(816);
_sh = new Shape[290];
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
new string[] { "dur", "soft", "stretch", "pawF", "ev", "k" },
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
IC[] _ic6385 = _ic;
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
MC[] _mc284 = _mc;
IC[] _ic283 = _ic;
V st_282 = default;
if (_self271.IsNullish) _self271 = GlobalV;
if (!(Truthy(GetK(STATES_46, name_279)))) {
name_279 = ((V)("idle"));
}
if (Truthy(GetC(GV("window", ref _ic283[26]), "SquishConfig", ref _ic283[27]))) {
name_279 = InvokeC(GetC(GV("window", ref _ic283[29]), "SquishConfig", ref _ic283[30]), "gateState", ref _mc284[18], GetC(I_278, "ak", ref _ic283[28]), name_279, STATES_46);
}
if (!(Truthy(keepQ_281))) {
SetC(I_278, "queue", Arr(), ref _ic283[31]);
}
if (Truthy(GetC(GetK(STATES_46, name_279), "seq", ref _ic283[32]))) {
SetC(I_278, "queue", InvokeC(GetC(GetK(STATES_46, name_279), "seq", ref _ic283[33]), "slice", ref _mc284[19], ((V)(1D))), ref _ic283[34]);
name_279 = GetI(GetC(GetK(STATES_46, name_279), "seq", ref _ic283[35]), 0);
if (!(Truthy(GetK(STATES_46, name_279)))) {
name_279 = ((V)("idle"));
}
if (Truthy(GetC(GV("window", ref _ic283[36]), "SquishConfig", ref _ic283[37]))) {
name_279 = InvokeC(GetC(GV("window", ref _ic283[39]), "SquishConfig", ref _ic283[40]), "gateState", ref _mc284[20], GetC(I_278, "ak", ref _ic283[38]), name_279, STATES_46);
}
}
SetC(I_278, "prev", (Truthy(GetC(I_278, "prev", ref _ic283[46])) ? Lit(ref _sh[4], _ln[4], GetC(I_278, "lastP", ref _ic283[41])) : Lit(ref _sh[5], _ln[5], GetC(GetC(I_278, "cur", ref _ic283[42]), "name", ref _ic283[43]), GetC(GetC(I_278, "cur", ref _ic283[44]), "t0", ref _ic283[45]))), ref _ic283[47]);
SetC(I_278, "cur", Lit(ref _sh[6], _ln[6], name_279, now_280), ref _ic283[48]);
SetC(I_278, "bt0", now_280, ref _ic283[49]);
SetC(I_278, "bd", (GetC(GetK(STATES_46, name_279), "blend", ref _ic283[50]) is var _t285 && Truthy(_t285) ? _t285 : ((V)(280D))), ref _ic283[51]);
SetC(I_278, "evC", ((V)((-1D))), ref _ic283[52]);
SetC(I_278, "evF", NewObj(0).V, ref _ic283[53]);
SetC(I_278, "ctr", NewObj(0).V, ref _ic283[54]);
SetC(I_278, "ctT", NewObj(0).V, ref _ic283[55]);
SetC(I_278, "emL", NewObj(0).V, ref _ic283[56]);
st_282 = GetK(STATES_46, name_279);
if (Truthy(GetC(st_282, "tap", ref _ic283[57]))) {
V tp_286 = default;
tp_286 = (Truthy(GetC(I_278, "fromM", ref _ic283[61])) ? InvokeC(I_278, "fromM", ref _mc284[21], GetI(GetC(st_282, "tap", ref _ic283[58]), 0), GetI(GetC(st_282, "tap", ref _ic283[59]), 1)) : GetC(st_282, "tap", ref _ic283[60]));
PushC(GetC(I_278, "shots", ref _ic283[62]), ref _mc284[22], Lit(ref _sh[7], _ln[7], DENT_52, now_280, GetI(tp_286, 0), GetI(tp_286, 1)));
}
if (Truthy(GetC(I_278, "onState", ref _ic283[63]))) {
InvokeC(I_278, "onState", ref _mc284[23], name_279);
}
return default;
}, 4, "setState", false);
fire_54 = Fn((V _self287, int _argc288, V I_294, V e_295, V now_296, V _a293, V[] _rest289) => {
IC[] _ic299 = _ic;
V n_297 = default;
V st_298 = default;
if (_self287.IsNullish) _self287 = GlobalV;
n_297 = GetI(e_295, 1);
SetK(GetC(I_294, "ctr", ref _ic299[65]), n_297, Add((GetK(GetC(I_294, "ctr", ref _ic299[64]), n_297) is var _t300 && Truthy(_t300) ? _t300 : ((V)(0D))), ((V)(1D))));
SetK(GetC(I_294, "ctT", ref _ic299[66]), n_297, now_296);
if ((SEqS(n_297, "blink") || SEqS(n_297, "blink2"))) {
SetC(I_294, "blinkT", now_296, ref _ic299[67]);
SetC(I_294, "dbl", (SEqS(n_297, "blink2") ? V.True : V.False), ref _ic299[68]);
SetC(I_294, "blinkAt", Add(now_296, ((V)(2600D))), ref _ic299[69]);
} else {
if (SEqS(n_297, "poke")) {
Call(poke_55, V.Undef, I_294, GetI(e_295, 2), GetI(e_295, 3), now_296);
} else {
if (SEqS(n_297, "emit")) {
Call(emit_59, V.Undef, I_294, GetI(e_295, 2), GetI(e_295, 3), GetI(e_295, 4));
}
}
}
st_298 = GetK(STATES_46, GetC(GetC(I_294, "cur", ref _ic299[70]), "name", ref _ic299[71]));
if (Truthy((GetC(st_298, "on", ref _ic299[72]) is var _t301 && !Truthy(_t301) ? _t301 : GetK(GetC(st_298, "on", ref _ic299[73]), n_297)))) {
InvokeK(GetC(st_298, "on", ref _ic299[74]), n_297, I_294, e_295, now_296);
}
return default;
}, 3, "fire", false);
poke_55 = Fn((V _self302, int _argc303, V I_309, V x_310, V y_311, V now_312, V[] _rest304) => {
MC[] _mc314 = _mc;
IC[] _ic313 = _ic;
if (_self302.IsNullish) _self302 = GlobalV;
PushC(GetC(I_309, "shots", ref _ic313[75]), ref _mc314[24], Lit(ref _sh[8], _ln[8], Call(POKE_48, V.Undef, ((V)((LtN(x_310, 50D) ? 1D : (-1D))))), now_312, x_310, y_311));
return default;
}, 4, "poke", false);
region_56 = Fn((V _self315, int _argc316, V I_322, V x_323, V y_324, V _a321, V[] _rest317) => {
MC[] _mc332 = _mc;
IC[] _ic329 = _ic;
V P_325 = default;
double dx_326 = 0;
double dh_327 = 0;
V L_328 = default;
if (_self315.IsNullish) _self315 = GlobalV;
P_325 = (GetC(I_322, "lastP", ref _ic329[76]) is var _t330 && Truthy(_t330) ? _t330 : REST_43);
x_323 = ((V)((ToNum(x_323) - ToNum(GetC(P_325, "x", ref _ic329[77])))));
y_324 = Add(y_324, GetC(P_325, "lift", ref _ic329[78]));
if (Truthy(GetC(I_322, "toM", ref _ic329[79]))) {
{ V _t331 = InvokeC(I_322, "toM", ref _mc332[25], x_323, y_324);
{ V _t333 = ListOf(_t331);
{ V _t334 = GetIdx(_t333, 0D);
x_323 = _t334; }
{ V _t335 = GetIdx(_t333, 1D);
y_324 = _t335; }
} }
}
dx_326 = (ToNum(x_323) - 50D);
dh_327 = Hypot(dx_326, (ToNum(y_324) - 46D));
L_328 = ((dx_326 < 0D) ? V.True : V.False);
if (((GtN(x_323, 74D) && GtN(y_324, 56D)) && LtN(y_324, 92D))) {
return ((V)("tail"));
}
if (GtN(y_324, 87D)) {
return ((V)((Truthy(L_328) ? "footL" : "footR")));
}
if ((LtN(y_324, 30D) && (System.Math.Abs(dx_326) > 9D))) {
return ((V)((Truthy(L_328) ? "earL" : "earR")));
}
if ((GeN(y_324, 70D) && (System.Math.Abs(dx_326) < 13D))) {
return ((V)("belly"));
}
if ((GeN(y_324, 64D) && (System.Math.Abs(dx_326) >= 13D))) {
return ((V)((Truthy(L_328) ? "sideL" : "sideR")));
}
if ((dh_327 < 31D)) {
if (LtN(y_324, 38D)) {
return ((V)("head"));
}
if ((((System.Math.Abs(dx_326) < 6D) && GeN(y_324, 50D)) && LtN(y_324, 62D))) {
return ((V)("nose"));
}
if (((GeN(y_324, 40D) && LtN(y_324, 52D)) && (System.Math.Abs((System.Math.Abs(dx_326) - 12D)) < 6D))) {
return ((V)((Truthy(L_328) ? "eyeL" : "eyeR")));
}
if (LtN(y_324, 50D)) {
return ((V)("head"));
}
return ((V)((Truthy(L_328) ? "cheekL" : "cheekR")));
}
return ((V)((Truthy(L_328) ? "sideL" : "sideR")));
return default;
}, 3, "region", false);
where_58 = FnTup((V _self336, int _argc337, V I_343, V w_344, V _a341, V _a342, V[] _rest338) => {
MC[] _mc350 = _mc;
IC[] _ic347 = _ic;
V p_345 = default;
double sd_346 = 0;
if (_self336.IsNullish) _self336 = GlobalV;
if (w_344.IsArr) {
return new Tup(GetI(w_344, 0), GetI(w_344, 1), ((V)((LtN(GetI(w_344, 0), 50D) ? (-1D) : 1D))));
}
p_345 = ((GetC(I_343, "W", ref _ic347[80]) is var _t348 && !Truthy(_t348) ? _t348 : GetK(GetC(I_343, "W", ref _ic347[81]), w_344)) is var _t349 && Truthy(_t349) ? _t349 : Arr(((V)(50D)), ((V)(50D))));
sd_346 = (Truthy(InvokeC(NewRegExp(RX3, "L$", ""), "test", ref _mc350[27], w_344)) ? (-1D) : (Truthy((InvokeC(NewRegExp(RX2, "R$", ""), "test", ref _mc350[26], w_344) is var _t351 && Truthy(_t351) ? _t351 : (SEqS(w_344, "tail") ? V.True : V.False))) ? 1D : 0D));
return new Tup(GetI(p_345, 0), GetI(p_345, 1), ((V)(sd_346)));
return default;
}, 2, "where", false);
emit_59 = Fn((V _self352, int _argc353, V I_359, V name_360, V w_361, V n_362, V[] _rest354) => {
MC[] _mc375 = _mc;
IC[] _ic368 = _ic;
V q_363 = default;
V x_364 = default;
V y_365 = default;
V sd_366 = default;
if (_self352.IsNullish) _self352 = GlobalV;
q_363 = GetK(PRE_57, name_360);
if (!(Truthy(q_363))) {
return default;
}
{ Tup _t367 = CallT(where_58, V.Undef, I_359, w_361).Listed();
x_364 = _t367.Get(0);
y_365 = _t367.Get(1);
sd_366 = _t367.Get(2);
}
n_362 = (n_362 is var _t369 && Truthy(_t369) ? _t369 : GetC(q_363, "n", ref _ic368[82]));
{
double i_370 = 0;
i_370 = 0D;
while (true) {
if (!((Lt(((V)(i_370)), n_362) && LtN(GetLen(GetC(I_359, "parts", ref _ic368[83])), 140D)))) break;
double a_372 = 0;
double m_373 = 0;
V side_374 = default;
a_372 = (ToNum(InvokeC(GV("Math", ref _ic368[84]), "random", ref _mc375[28])) * TAU_12);
m_373 = (ToNum(InvokeC(GV("Math", ref _ic368[85]), "random", ref _mc375[29])) * ToNum(GetC(q_363, "sp", ref _ic368[86])));
side_374 = (Truthy(GetC(q_363, "out", ref _ic368[88])) ? (sd_366 is var _t376 && Truthy(_t376) ? _t376 : ((V)((LtN(InvokeC(GV("Math", ref _ic368[87]), "random", ref _mc375[30]), 0.5) ? (-1D) : 1D)))) : ((V)(1D)));
PushC(GetC(I_359, "parts", ref _ic368[105]), ref _mc375[35], Lit(ref _sh[9], _ln[9], Add(x_364, ((V)((FdLibm.Cos(a_372) * 0.6)))), Add(y_365, ((V)((FdLibm.Sin(a_372) * 0.6)))), ((V)(((ToNum((GetC(q_363, "vx", ref _ic368[89]) is var _t377 && Truthy(_t377) ? _t377 : ((V)(0D)))) * ToNum(side_374)) + (FdLibm.Cos(a_372) * m_373)))), Add((GetC(q_363, "vy", ref _ic368[90]) is var _t378 && Truthy(_t378) ? _t378 : ((V)(0D))), ((V)(((FdLibm.Sin(a_372) * m_373) * 0.7)))), GetC(q_363, "g", ref _ic368[91]), ((V)((ToNum(GetC(q_363, "life", ref _ic368[92])) * (0.8 + (ToNum(InvokeC(GV("Math", ref _ic368[93]), "random", ref _mc375[31])) * 0.4))))), ((V)(0D)), Add(GetI(GetC(q_363, "r", ref _ic368[94]), 0), ((V)((ToNum(InvokeC(GV("Math", ref _ic368[95]), "random", ref _mc375[32])) * (ToNum(GetI(GetC(q_363, "r", ref _ic368[96]), 1)) - ToNum(GetI(GetC(q_363, "r", ref _ic368[97]), 0))))))), (Truthy(GetC(q_363, "col", ref _ic368[101])) ? GetIdx(GetC(q_363, "col", ref _ic368[98]), System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic368[99]), "random", ref _mc375[33])) * ToNum(GetLen(GetC(q_363, "col", ref _ic368[100])))))) : ((V)("#fff"))), GetC(q_363, "kind", ref _ic368[102]), ((V)((ToNum(InvokeC(GV("Math", ref _ic368[103]), "random", ref _mc375[34])) * TAU_12))), (Truthy(GetC(q_363, "hop", ref _ic368[104])) ? y_365 : V.Null)));
i_370++;
}
}
return default;
}, 4, "emit", false);
drawParts_60 = Fn((V _self379, int _argc380, V I_386, V dt_387, V _a384, V _a385, V[] _rest381) => {
MC[] _mc421 = _mc;
IC[] _ic420 = _ic;
JsStrBuf h_388 = null;
if (_self379.IsNullish) _self379 = GlobalV;
h_388 = new JsStrBuf("");
SetC(I_386, "parts", InvokeC(GetC(I_386, "parts", ref _ic420[201]), "filter", ref _mc421[37], Fn((V _arrowThis396, int _argc389, V p_395, V _a392, V _a393, V _a394, V[] _rest390) => {
MC[] _mc401 = _mc;
IC[] _ic400 = _ic;
double u_397 = 0;
double op_398 = 0;
V tr_399 = default;
OpSetC(p_395, "age", 0, ((V)((ToNum(dt_387) * 1000D))), ref _ic400[106]);
if (Gt(GetC(p_395, "age", ref _ic400[107]), GetC(p_395, "life", ref _ic400[108]))) {
return (false ? V.True : V.False);
}
OpSetC(p_395, "vy", 0, ((V)((ToNum(GetC(p_395, "g", ref _ic400[109])) * ToNum(dt_387)))), ref _ic400[110]);
OpSetC(p_395, "x", 0, ((V)((ToNum(GetC(p_395, "vx", ref _ic400[111])) * ToNum(dt_387)))), ref _ic400[112]);
OpSetC(p_395, "y", 0, ((V)((ToNum(GetC(p_395, "vy", ref _ic400[113])) * ToNum(dt_387)))), ref _ic400[114]);
if (((!GetC(p_395, "gy", ref _ic400[115]).IsNullish && Gt(GetC(p_395, "y", ref _ic400[116]), GetC(p_395, "gy", ref _ic400[117]))) && GtN(GetC(p_395, "vy", ref _ic400[118]), 0D))) {
SetC(p_395, "y", GetC(p_395, "gy", ref _ic400[119]), ref _ic400[120]);
SetC(p_395, "vy", ((V)(((-24D) * (0.85 + (ToNum(InvokeC(GV("Math", ref _ic400[121]), "random", ref _mc401[36])) * 0.3))))), ref _ic400[122]);
SetC(p_395, "land", GetC(p_395, "age", ref _ic400[123]), ref _ic400[124]);
}
u_397 = (ToNum(GetC(p_395, "age", ref _ic400[125])) / ToNum(GetC(p_395, "life", ref _ic400[126])));
op_398 = H408((Min(1D, (u_397 * 8D)) * (1D - H402(((u_397 - 0.7) / 0.3)))));
tr_399 = ((V)(JsStrBuf.Begin().S("translate(").N(H408(ToNum(GetC(p_395, "x", ref _ic400[127])))).S(" ").N(H408(ToNum(GetC(p_395, "y", ref _ic400[128])))).S(")").End()));
if (SEqS(GetC(p_395, "kind", ref _ic400[129]), "dot")) {
h_388.S("<circle cx=\"").N(H408(ToNum(GetC(p_395, "x", ref _ic400[130])))).S("\" cy=\"").N(H408(ToNum(GetC(p_395, "y", ref _ic400[131])))).S("\" r=\"").N(H408(ToNum(GetC(p_395, "r", ref _ic400[132])))).S("\" fill=\"").V(GetC(p_395, "col", ref _ic400[133])).S("\" opacity=\"").N(op_398).S("\"/>");
} else {
if (SEqS(GetC(p_395, "kind", ref _ic400[134]), "drop")) {
h_388.S("<path transform=\"").V(tr_399).S(" rotate(").N(H408((FdLibm.Atan2((-ToNum(GetC(p_395, "vx", ref _ic400[135]))), ToNum(GetC(p_395, "vy", ref _ic400[136]))) / D2R_11))).S(") scale(").N(H408(ToNum(GetC(p_395, "r", ref _ic400[137])))).S(")\" d=\"M0 -2 Q1.4 0.4 0 1.3 Q-1.4 0.4 0 -2Z\" fill=\"").V(GetC(p_395, "col", ref _ic400[138])).S("\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"").N(op_398).S("\"/>");
} else {
if (SEqS(GetC(p_395, "kind", ref _ic400[139]), "bubble")) {
double pop_410 = 0;
double rr_411 = 0;
pop_410 = H402(((u_397 - 0.88) / 0.12));
rr_411 = (ToNum(GetC(p_395, "r", ref _ic400[140])) * (1D + (pop_410 * 0.4)));
h_388.S("<g opacity=\"").N(H408((op_398 * (1D - pop_410)))).S("\"><circle cx=\"").N(H408(ToNum(Add(GetC(p_395, "x", ref _ic400[141]), ((V)((FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_395, "age", ref _ic400[142])) / 300D))), GetC(p_395, "ph", ref _ic400[143])))) * 1.2))))))).S("\" cy=\"").N(H408(ToNum(GetC(p_395, "y", ref _ic400[144])))).S("\" r=\"").N(H408(rr_411)).S("\" fill=\"rgba(215,240,255,0.35)\" stroke=\"#ffffff\" stroke-width=\"0.45\"/><circle cx=\"").N(H408((ToNum(GetC(p_395, "x", ref _ic400[145])) - (rr_411 * 0.35)))).S("\" cy=\"").N(H408((ToNum(GetC(p_395, "y", ref _ic400[146])) - (rr_411 * 0.35)))).S("\" r=\"").N(H408((rr_411 * 0.22))).S("\" fill=\"#ffffff\"/></g>");
} else {
if (SEqS(GetC(p_395, "kind", ref _ic400[147]), "star")) {
h_388.S("<path d=\"").V(Call(star4_41, V.Undef, GetC(p_395, "x", ref _ic400[148]), GetC(p_395, "y", ref _ic400[149]), ((V)((ToNum(GetC(p_395, "r", ref _ic400[150])) * (0.6 + (0.6 * FdLibm.Sin((System.Math.PI * u_397))))))))).S("\" fill=\"").V(GetC(p_395, "col", ref _ic400[151])).S("\" opacity=\"").N(op_398).S("\"/>");
} else {
if (SEqS(GetC(p_395, "kind", ref _ic400[152]), "heart")) {
h_388.S("<path transform=\"").V(tr_399).S(" scale(").N(H408((ToNum(GetC(p_395, "r", ref _ic400[153])) * (0.8 + (u_397 * 0.5))))).S(")\" d=\"M0 2.6 C-4.6 -0.6 -3.4 -5.6 0 -3 C3.4 -5.6 4.6 -0.6 0 2.6Z\" fill=\"#ff5c9e\" stroke=\"#ffffff\" stroke-width=\"0.5\" opacity=\"").N(op_398).S("\"/>");
} else {
if (SEqS(GetC(p_395, "kind", ref _ic400[154]), "wave")) {
double w_412 = 0;
w_412 = (FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_395, "age", ref _ic400[155])) / 260D))), GetC(p_395, "ph", ref _ic400[156])))) * 1.2);
h_388.S("<path transform=\"").V(tr_399).S(" scale(").N(H408(ToNum(GetC(p_395, "r", ref _ic400[157])))).S(")\" d=\"M0 0 q").N(H408(((-1.6) + w_412))).S(" -2 0 -4 q").N(H408((1.6 + w_412))).S(" -2 0 -4\" stroke=\"").V(GetC(p_395, "col", ref _ic400[158])).S("\" stroke-width=\"1.1\" fill=\"none\" stroke-linecap=\"round\" opacity=\"").N(H408((op_398 * 0.9))).S("\"/>");
} else {
if (SEqS(GetC(p_395, "kind", ref _ic400[159]), "wisp")) {
double s_413 = 0;
double dr_414 = 0;
s_413 = (ToNum(GetC(p_395, "r", ref _ic400[160])) * (0.8 + (u_397 * 0.6)));
dr_414 = (LtN(GetC(p_395, "vx", ref _ic400[161]), 0D) ? (-1D) : 1D);
h_388.S("<path transform=\"").V(tr_399).S(" scale(").N(H408((dr_414 * s_413))).S(" ").N(H408(s_413)).S(")\" d=\"M-5 0 Q-2 -1.6 1 0 T5 -0.6 Q7 -1.6 6 -3 Q4.6 -3.6 4.6 -2.2\" stroke=\"").V(GetC(p_395, "col", ref _ic400[162])).S("\" stroke-width=\"").N(H408((0.9 / s_413))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"").N(H408((op_398 * 0.9))).S("\"/>");
} else {
if (SEqS(GetC(p_395, "kind", ref _ic400[163]), "leaf")) {
double sw_415 = 0;
sw_415 = FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_395, "age", ref _ic400[164])) / 260D))), GetC(p_395, "ph", ref _ic400[165]))));
h_388.S("<path transform=\"translate(").N(H408(ToNum(Add(GetC(p_395, "x", ref _ic400[166]), ((V)((sw_415 * 2.2))))))).S(" ").N(H408(ToNum(GetC(p_395, "y", ref _ic400[167])))).S(") rotate(").N(H408(((ToNum(GetC(p_395, "ph", ref _ic400[168])) * 57D) + (sw_415 * 55D)))).S(") scale(").N(H408(ToNum(GetC(p_395, "r", ref _ic400[169])))).S(")\" d=\"M0 -2.6 Q1.8 -0.8 0.3 2.3 L0 2.9 L-0.3 2.3 Q-1.8 -0.8 0 -2.6Z\" fill=\"").V(GetC(p_395, "col", ref _ic400[170])).S("\" stroke=\"#ffffff\" stroke-width=\"0.25\" opacity=\"").N(op_398).S("\"/>");
} else {
if (SEqS(GetC(p_395, "kind", ref _ic400[171]), "duck")) {
double sq_416 = 0;
double wd_417 = 0;
double dr_418 = 0;
double s_419 = 0;
sq_416 = ((!GetC(p_395, "land", ref _ic400[174]).IsNullish && ((ToNum(GetC(p_395, "age", ref _ic400[175])) - ToNum(GetC(p_395, "land", ref _ic400[176]))) < 140D)) ? (1D - H402(((ToNum(GetC(p_395, "age", ref _ic400[172])) - ToNum(GetC(p_395, "land", ref _ic400[173]))) / 140D))) : 0D);
wd_417 = (FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(p_395, "age", ref _ic400[177])) / 110D))), GetC(p_395, "ph", ref _ic400[178])))) * 14D);
dr_418 = (LtN(GetC(p_395, "vx", ref _ic400[179]), 0D) ? (-1D) : 1D);
s_419 = (ToNum(GetC(p_395, "r", ref _ic400[180])) * 1.5);
h_388.S("<g transform=\"").V(tr_399).S(" scale(").N(H408(((dr_418 * s_419) * (1D + (sq_416 * 0.18))))).S(" ").N(H408((s_419 * (1D - (sq_416 * 0.22))))).S(") rotate(").N(H408(wd_417)).S(")\" opacity=\"").N(op_398).S("\"><ellipse cx=\"0.2\" cy=\"-2\" rx=\"3.5\" ry=\"2.3\" fill=\"#e9a512\"/><ellipse cx=\"-0.2\" cy=\"-2.4\" rx=\"3.1\" ry=\"1.9\" fill=\"#ffd43b\"/><path d=\"M-3 -2.6 L-4.5 -4.2 L-2.4 -3.5Z\" fill=\"#ffd43b\"/><path d=\"M-1.6 -2.6 Q0 -1.2 1.4 -2.6\" stroke=\"#e9a512\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"1.95\" cy=\"-4.85\" r=\"1.85\" fill=\"#e9a512\"/><circle cx=\"1.8\" cy=\"-5\" r=\"1.75\" fill=\"#ffd43b\"/><ellipse cx=\"3.7\" cy=\"-4.6\" rx=\"1.05\" ry=\"0.5\" fill=\"#ff8a2a\"/><circle cx=\"2.4\" cy=\"-5.4\" r=\"0.36\" fill=\"#2a1a30\"/><ellipse cx=\"1.1\" cy=\"-5.8\" rx=\"0.6\" ry=\"0.35\" fill=\"#fff8d0\"/><ellipse cx=\"-1.2\" cy=\"-3.3\" rx=\"1\" ry=\"0.4\" fill=\"#fff8d0\" opacity=\"0.8\"/></g>");
} else {
if (SEqS(GetC(p_395, "kind", ref _ic400[181]), "haze")) {
h_388.S("<circle cx=\"").N(H408(ToNum(GetC(p_395, "x", ref _ic400[182])))).S("\" cy=\"").N(H408(ToNum(GetC(p_395, "y", ref _ic400[183])))).S("\" r=\"").N(H408((ToNum(GetC(p_395, "r", ref _ic400[184])) * (0.8 + (u_397 * 1.1))))).S("\" fill=\"url(#phz").V(GetC(I_386, "u", ref _ic400[185])).S(")\" opacity=\"").N(op_398).S("\"/>");
} else {
if (SEqS(GetC(p_395, "kind", ref _ic400[186]), "puff")) {
h_388.S("<circle cx=\"").N(H408(ToNum(GetC(p_395, "x", ref _ic400[187])))).S("\" cy=\"").N(H408(ToNum(GetC(p_395, "y", ref _ic400[188])))).S("\" r=\"").N(H408((ToNum(GetC(p_395, "r", ref _ic400[189])) * (0.7 + (u_397 * 0.8))))).S("\" fill=\"").V(GetC(p_395, "col", ref _ic400[190])).S("\" opacity=\"").N(H408((op_398 * 0.85))).S("\"/>");
} else {
if (SEqS(GetC(p_395, "kind", ref _ic400[191]), "seed")) {
h_388.S("<ellipse cx=\"").N(H408(ToNum(GetC(p_395, "x", ref _ic400[192])))).S("\" cy=\"").N(H408(ToNum(GetC(p_395, "y", ref _ic400[193])))).S("\" rx=\"").N(H408((ToNum(GetC(p_395, "r", ref _ic400[194])) * 0.7))).S("\" ry=\"").N(H408(ToNum(GetC(p_395, "r", ref _ic400[195])))).S("\" fill=\"").V(GetC(p_395, "col", ref _ic400[196])).S("\" opacity=\"").N(op_398).S("\"/>");
} else {
if (SEqS(GetC(p_395, "kind", ref _ic400[197]), "note")) {
h_388.S("<g transform=\"").V(tr_399).S(" rotate(").N(H408((FdLibm.Sin((ToNum(GetC(p_395, "age", ref _ic400[198])) / 200D)) * 12D))).S(")\" opacity=\"").N(op_398).S("\"><ellipse cx=\"0\" cy=\"0\" rx=\"1.5\" ry=\"1.1\" fill=\"").V(GetC(p_395, "col", ref _ic400[199])).S("\" transform=\"rotate(-20)\"/><path d=\"M1.3 -0.3 L1.3 -5 Q3 -4.2 3.3 -2.6\" stroke=\"").V(GetC(p_395, "col", ref _ic400[200])).S("\" stroke-width=\"0.8\" fill=\"none\" stroke-linecap=\"round\"/></g>");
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
}, 1, "", true)), ref _ic420[202]);
return ((V)(h_388.Str));
return default;
}, 2, "drawParts", false);
wPrep_61 = Fn((V _self422, int _argc423, V I_429, V _a426, V _a427, V _a428, V[] _rest424) => {
MC[] _mc451 = _mc;
IC[] _ic439 = _ic;
V fx_430 = default;
V par_431 = default;
V NS_432 = default;
V mkE_433 = default;
V df_434 = default;
V cp_435 = default;
V rc_436 = default;
V b_437 = default;
V g_438 = default;
if (_self422.IsNullish) _self422 = GlobalV;
fx_430 = GetC(I_429, "fxG", ref _ic439[203]);
par_431 = (fx_430 is var _t440 && !Truthy(_t440) ? _t440 : GetC(fx_430, "parentNode", ref _ic439[204]));
if (!(Truthy(par_431))) {
return V.Null;
}
NS_432 = ((V)("http://www.w3.org/2000/svg"));
mkE_433 = Fn((V _arrowThis448, int _argc441, V n_447, V _a444, V _a445, V _a446, V[] _rest442) => {
MC[] _mc450 = _mc;
IC[] _ic449 = _ic;
return InvokeC(GV("document", ref _ic449[205]), "createElementNS", ref _mc450[38], NS_432, n_447);
}, 1, "", true);
df_434 = Call(mkE_433, V.Undef, ((V)("defs")));
cp_435 = Call(mkE_433, V.Undef, ((V)("clipPath")));
rc_436 = Call(mkE_433, V.Undef, ((V)("rect")));
InvokeC(cp_435, "setAttribute", ref _mc451[39], ((V)("id")), ((V)(JsStrBuf.Begin().S("wcl").V(GetC(I_429, "u", ref _ic439[206])).End())));
InvokeC(cp_435, "setAttribute", ref _mc451[40], ((V)("clipPathUnits")), ((V)("userSpaceOnUse")));
InvokeC(rc_436, "setAttribute", ref _mc451[41], ((V)("x")), ((V)((-300D))));
InvokeC(rc_436, "setAttribute", ref _mc451[42], ((V)("y")), ((V)((-400D))));
InvokeC(rc_436, "setAttribute", ref _mc451[43], ((V)("width")), ((V)(700D)));
InvokeC(rc_436, "setAttribute", ref _mc451[44], ((V)("height")), ((V)(500D)));
InvokeC(cp_435, "appendChild", ref _mc451[45], rc_436);
InvokeC(df_434, "appendChild", ref _mc451[46], cp_435);
InvokeC(par_431, "insertBefore", ref _mc451[47], df_434, GetC(par_431, "firstChild", ref _ic439[207]));
b_437 = Call(mkE_433, V.Undef, ((V)("g")));
g_438 = Call(mkE_433, V.Undef, ((V)("g")));
InvokeC(new ArrBuilder().Spread(GetC(par_431, "childNodes", ref _ic439[209])).V, "forEach", ref _mc451[49], Fn((V _arrowThis459, int _argc452, V n_458, V _a455, V _a456, V _a457, V[] _rest453) => {
MC[] _mc461 = _mc;
IC[] _ic460 = _ic;
if (((SEq(n_458, fx_430) || SEq(n_458, df_434)) || SEqS(GetC(n_458, "nodeName", ref _ic460[208]), "defs"))) {
return default;
}
InvokeC(g_438, "appendChild", ref _mc461[48], n_458);
return default;
}, 1, "", true));
InvokeC(par_431, "insertBefore", ref _mc451[50], g_438, fx_430);
InvokeC(par_431, "insertBefore", ref _mc451[51], b_437, g_438);
return Lit(ref _sh[10], _ln[10], g_438, b_437, rc_436, (false ? V.True : V.False), V.Null, V.Null, V.Null);
return default;
}, 1, "wPrep", false);
dustBath_64 = Fn((V _self462, int _argc463, V I_469, V P_470, V now_471, V _a468, V[] _rest464) => {
MC[] _mc508 = _mc;
IC[] _ic504 = _ic;
double s_472 = 0;
double hz_473 = 0;
V u_474 = default;
double cx_475 = 0;
double rx_476 = 0;
double ry_477 = 0;
double rim_478 = 0;
double wh_479 = 0;
double brx_480 = 0;
double bry_481 = 0;
double by_482 = 0;
double al_483 = 0;
double T_484 = 0;
V arc_485 = default;
V lvl_486 = default;
V blob_487 = default;
double sy_488 = 0;
double srx_489 = 0;
double sry_490 = 0;
JsStrBuf sp_491 = null;
JsStrBuf gr_492 = null;
JsStrBuf hzB_493 = null;
JsStrBuf hzF_494 = null;
JsStrBuf st_495 = null;
V hy_496 = default;
V ha_497 = default;
V hb_498 = default;
V hy2_499 = default;
V ha2_500 = default;
V hb2_501 = default;
JsStrBuf heap_502 = null;
double dk_503 = 0;
if (_self462.IsNullish) _self462 = GlobalV;
s_472 = H404(ToNum((GetC(P_470, "dbb", ref _ic504[210]) is var _t505 && Truthy(_t505) ? _t505 : ((V)(0D)))), 0D, 1.3);
hz_473 = (H404(ToNum((GetC(P_470, "dbh", ref _ic504[211]) is var _t506 && Truthy(_t506) ? _t506 : ((V)(0D)))), 0D, 1D) * H404(s_472, 0D, 1D));
if ((s_472 < 0.02)) {
if (Truthy((GetC(I_469, "dbG", ref _ic504[212]) is var _t507 && !Truthy(_t507) ? _t507 : GetC(I_469, "dbOn", ref _ic504[213])))) {
SetC(GetC(I_469, "dbG", ref _ic504[214]), "innerHTML", ((V)("")), ref _ic504[215]);
SetC(I_469, "dbOn", (false ? V.True : V.False), ref _ic504[216]);
InvokeC(GetC(I_469, "root", ref _ic504[217]), "removeAttribute", ref _mc508[52], ((V)("clip-path")));
}
return ((V)(""));
}
if (!(Truthy(GetC(I_469, "dbG", ref _ic504[218])))) {
SetC(I_469, "dbG", InvokeC(GV("document", ref _ic504[219]), "createElementNS", ref _mc508[53], ((V)("http://www.w3.org/2000/svg")), ((V)("g"))), ref _ic504[220]);
InvokeC(GetC(GetC(I_469, "root", ref _ic504[223]), "parentNode", ref _ic504[224]), "insertBefore", ref _mc508[54], GetC(I_469, "dbG", ref _ic504[221]), GetC(I_469, "root", ref _ic504[222]));
}
u_474 = GetC(I_469, "u", ref _ic504[225]);
cx_475 = 50D;
rx_476 = (46D * s_472);
ry_477 = (11.5 * s_472);
rim_478 = (79D + (9D * (1D - Min(1D, s_472))));
wh_479 = (11D * s_472);
brx_480 = (rx_476 * 0.94);
bry_481 = (ry_477 * 0.94);
by_482 = (rim_478 + wh_479);
al_483 = H408(H404((s_472 * 3D), 0D, 1D));
T_484 = (ToNum((now_471 is var _t509 && Truthy(_t509) ? _t509 : ((V)(0D)))) / 1000D);
arc_485 = Fn((V _arrowThis520, int _argc510, V y_516, V a_517, V b_518, V up_519, V[] _rest511) => {
return ((V)(JsStrBuf.Begin().S("M").N(H408((cx_475 - ToNum(a_517)))).S(" ").N(H408(ToNum(y_516))).S("A").N(H408(ToNum(a_517))).S(" ").N(H408(ToNum(b_518))).S(" 0 0 ").N((Truthy(up_519) ? 1D : 0D)).S(" ").N(H408(ToNum(Add(((V)(cx_475)), a_517)))).S(" ").N(H408(ToNum(y_516))).End()));
}, 4, "", true);
lvl_486 = FnTup((V _arrowThis528, int _argc521, V f_527, V _a524, V _a525, V _a526, V[] _rest522) => {
return new Tup(((V)((rim_478 + (wh_479 * ToNum(f_527))))), ((V)((rx_476 + ((brx_480 - rx_476) * ToNum(f_527))))), ((V)((ry_477 + ((bry_481 - ry_477) * ToNum(f_527))))));
}, 1, "", true);
blob_487 = Fn((V _arrowThis539, int _argc529, V x_535, V y_536, V r_537, V o_538, V[] _rest530) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N(H408(ToNum(x_535))).S("\" cy=\"").N(H408(ToNum(y_536))).S("\" r=\"").N(H408(ToNum(r_537))).S("\" fill=\"url(#dbh").V(u_474).S(")\" opacity=\"").N(H408(ToNum(o_538))).S("\"/>").End()));
}, 4, "", true);
sy_488 = (rim_478 + (3D * s_472));
srx_489 = (rx_476 - (2.6 * s_472));
sry_490 = (ry_477 - (0.6 * s_472));
sp_491 = JsStrBuf.Local("");
{
double i_540 = 0;
i_540 = 0D;
while (true) {
if (!((i_540 < 26D))) break;
double a_542 = 0;
double rr_543 = 0;
a_542 = (i_540 * 2.4);
rr_543 = (((0.15 + (((i_540 * 7D) % 10D) / 11.5)) * srx_489) * 0.92);
sp_491.S("<circle cx=\"").N(H408((cx_475 + (FdLibm.Cos(a_542) * rr_543)))).S("\" cy=\"").N(H408((sy_488 + ((((FdLibm.Sin(a_542) * rr_543) * sry_490) / srx_489) * 0.85)))).S("\" r=\"").N(H408(((0.3 + ((i_540 % 3D) * 0.12)) * s_472))).S("\" fill=\"").S((NumTruthy((i_540 % 2D)) ? "#bdb2a2" : "#fbf8f3")).S("\" opacity=\"0.6\"/>");
i_540++;
}
}
gr_492 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-24D))), ((V)((-2.5))), ((V)(9D)), ((V)(0.9))), Arr(((V)((-6D))), ((V)(1.2)), ((V)(12D)), ((V)(1.1))), Arr(((V)(17D)), ((V)((-1.4))), ((V)(10D)), ((V)(0.8))), Arr(((V)(29D)), ((V)(2.6)), ((V)(7D)), ((V)(0.7))), Arr(((V)((-31D))), ((V)(3.2)), ((V)(6D)), ((V)(0.6)))), "forEach", ref _mc508[55], Fn((V _arrowThis559, int _argc544, V _a546, V _a547, V _a548, V _a549, V[] _rest545) => {
double x_560 = 0;
double y_561 = 0;
double ww_562 = 0;
V dx_552 = default;
V dy_554 = default;
V w_556 = default;
V b_558 = default;
{ V _t550 = ListOf(_a546);
{ V _t551 = GetIdx(_t550, 0D);
dx_552 = _t551; }
{ V _t553 = GetIdx(_t550, 1D);
dy_554 = _t553; }
{ V _t555 = GetIdx(_t550, 2D);
w_556 = _t555; }
{ V _t557 = GetIdx(_t550, 3D);
b_558 = _t557; }
}
x_560 = (cx_475 + (ToNum(dx_552) * s_472));
y_561 = (sy_488 + (ToNum(dy_554) * s_472));
ww_562 = (ToNum(w_556) * s_472);
gr_492.S("<path d=\"M").N(H408((x_560 - ww_562))).S(" ").N(H408(y_561)).S("Q").N(H408(x_560)).S(" ").N(H408((y_561 + ((ToNum(b_558) * 1.6) * s_472)))).S(" ").N(H408((x_560 + ww_562))).S(" ").N(H408(y_561)).S("\" stroke=\"#c3b8a8\" stroke-width=\"").N(H408((0.7 * s_472))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.55\"/><path d=\"M").N(H408((x_560 - (ww_562 * 0.9)))).S(" ").N(H408((y_561 - (0.6 * s_472)))).S("Q").N(H408(x_560)).S(" ").N(H408(((y_561 + ((ToNum(b_558) * 1.6) * s_472)) - (0.6 * s_472)))).S(" ").N(H408((x_560 + (ww_562 * 0.9)))).S(" ").N(H408((y_561 - (0.6 * s_472)))).S("\" stroke=\"#fdfbf8\" stroke-width=\"").N(H408((0.5 * s_472))).S("\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
return default;
}, 1, "", true));
hzB_493 = JsStrBuf.Local("");
hzF_494 = JsStrBuf.Local("");
if ((hz_473 > 0.01)) {
{
double i_563 = 0;
i_563 = 0D;
while (true) {
if (!((i_563 < 6D))) break;
double x_565 = 0;
double y_566 = 0;
double r_567 = 0;
x_565 = ((cx_475 + (((-34D) + (i_563 * 13.6)) * s_472)) + (FdLibm.Sin(((T_484 * 0.8) + (i_563 * 1.7))) * 3.5));
y_566 = (((rim_478 - 7D) - ((i_563 % 2D) * 6D)) + (FdLibm.Sin(((T_484 * 1.1) + (i_563 * 2.3))) * 2.2));
r_567 = ((12D + (((i_563 * 5D) % 3D) * 3.5)) * (0.9 + (0.1 * FdLibm.Sin(((T_484 * 1.6) + i_563)))));
hzB_493.V(Call(blob_487, V.Undef, ((V)(x_565)), ((V)(y_566)), ((V)(r_567)), ((V)((hz_473 * 0.85)))));
if (((i_563 % 2D) == 0D)) {
hzF_494.V(Call(blob_487, V.Undef, ((V)((x_565 + 3D))), ((V)((y_566 + 6D))), ((V)((r_567 * 0.85))), ((V)((hz_473 * 0.18)))));
}
i_563++;
}
}
}
if ((hz_473 > 0.01)) {
{
double i_568 = 0;
i_568 = 0D;
while (true) {
if (!((i_568 < 4D))) break;
hzF_494.V(Call(blob_487, V.Undef, ((V)(((cx_475 + (((-30D) + (i_568 * 20D)) * s_472)) + (FdLibm.Sin(((T_484 * 1.3) + (i_568 * 2.1))) * 3D)))), ((V)(((rim_478 + 2D) + (FdLibm.Sin(((T_484 * 1.7) + i_568)) * 1.5)))), ((V)((8D + ((i_568 % 2D) * 3D)))), ((V)((hz_473 * 0.2)))));
i_568++;
}
}
}
SetC(GetC(I_469, "dbG", ref _ic504[226]), "innerHTML", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"dbw").V(u_474).S("\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#a5763e\"/><stop offset=\"0.16\" stop-color=\"#d6a967\"/><stop offset=\"0.4\" stop-color=\"#f0cf98\"/><stop offset=\"0.62\" stop-color=\"#e5bc7e\"/><stop offset=\"0.86\" stop-color=\"#c49352\"/><stop offset=\"1\" stop-color=\"#9a6c37\"/></linearGradient>").S("<linearGradient id=\"dbi").V(u_474).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e4bd84\"/><stop offset=\"1\" stop-color=\"#b08048\"/></linearGradient>").S("<radialGradient id=\"dbs").V(u_474).S("\" cx=\"42%\" cy=\"35%\" r=\"72%\"><stop offset=\"0\" stop-color=\"#f6f3ee\"/><stop offset=\"0.7\" stop-color=\"#e3dbcf\"/><stop offset=\"1\" stop-color=\"#cdc2b2\"/></radialGradient>").S("<radialGradient id=\"dbh").V(u_474).S("\"><stop offset=\"0\" stop-color=\"#c9c8c6\" stop-opacity=\"0.9\"/><stop offset=\"0.55\" stop-color=\"#d2d1cf\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#d8d7d5\" stop-opacity=\"0\"/></radialGradient>").S("<clipPath id=\"dbk").V(u_474).S("\" clipPathUnits=\"userSpaceOnUse\"><path d=\"M-200 -300L300 -300L300 300L").N(H408((cx_475 + brx_480))).S(" 300L").N(H408((cx_475 + brx_480))).S(" ").N(H408(by_482)).S("A").N(H408(brx_480)).S(" ").N(H408(bry_481)).S(" 0 0 1 ").N(H408((cx_475 - brx_480))).S(" ").N(H408(by_482)).S("L").N(H408((cx_475 - brx_480))).S(" 300L-200 300Z\"/></clipPath>").S("<clipPath id=\"dbc").V(u_474).S("\"><ellipse cx=\"").N(cx_475).S("\" cy=\"").N(H408(rim_478)).S("\" rx=\"").N(H408((rx_476 - 0.4))).S("\" ry=\"").N(H408((ry_477 - 0.3))).S("\"/></clipPath></defs>").S("<g opacity=\"").N(al_483).S("\"><ellipse cx=\"").N(cx_475).S("\" cy=\"").N(H408((by_482 + 0.8))).S("\" rx=\"").N(H408((brx_480 * 1.04))).S("\" ry=\"").N(H408((bry_481 * 0.95))).S("\" fill=\"#6d4f9a\" opacity=\"0.17\"/>").S("<ellipse cx=\"").N(cx_475).S("\" cy=\"").N(H408(rim_478)).S("\" rx=\"").N(H408(rx_476)).S("\" ry=\"").N(H408(ry_477)).S("\" fill=\"url(#dbi").V(u_474).S(")\"/>").S("<g clip-path=\"url(#dbc").V(u_474).S(")\"><ellipse cx=\"").N(cx_475).S("\" cy=\"").N(H408((sy_488 + (0.5 * s_472)))).S("\" rx=\"").N(H408((srx_489 + 0.8))).S("\" ry=\"").N(H408((sry_490 + 0.6))).S("\" fill=\"#8d6232\" opacity=\"0.35\"/>").S("<ellipse cx=\"").N(cx_475).S("\" cy=\"").N(H408(sy_488)).S("\" rx=\"").N(H408(srx_489)).S("\" ry=\"").N(H408(sry_490)).S("\" fill=\"url(#dbs").V(u_474).S(")\"/>").S(gr_492.Str).S(sp_491.Str).S("</g>").S("<path d=\"").V(Call(arc_485, V.Undef, ((V)(rim_478)), ((V)(rx_476)), ((V)(ry_477)), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#f6dfb4\" stroke-width=\"").N(H408((1.9 * s_472))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"").V(Call(arc_485, V.Undef, ((V)((rim_478 + (0.35 * s_472)))), ((V)((rx_476 - (1.1 * s_472)))), ((V)((ry_477 - (0.7 * s_472)))), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#a87a42\" stroke-width=\"").N(H408((0.45 * s_472))).S("\" opacity=\"0.55\"/>").S(hzB_493.Str).S("</g>").End())), ref _ic504[227]);
if (!(Truthy(GetC(I_469, "dbOn", ref _ic504[228])))) {
InvokeC(GetC(I_469, "root", ref _ic504[229]), "setAttribute", ref _mc508[56], ((V)("clip-path")), ((V)(JsStrBuf.Begin().S("url(#dbk").V(u_474).S(")").End())));
}
SetC(I_469, "dbOn", (true ? V.True : V.False), ref _ic504[230]);
st_495 = JsStrBuf.Local("");
{
double a_570 = 0;
a_570 = (-72D);
while (true) {
if (!((a_570 <= 72D))) break;
double q_572 = 0;
double x0_573 = 0;
double y0_574 = 0;
double x1_575 = 0;
double y1_576 = 0;
q_572 = (a_570 * D2R_11);
x0_573 = (cx_475 + (rx_476 * FdLibm.Sin(q_572)));
y0_574 = (rim_478 + (ry_477 * FdLibm.Cos(q_572)));
x1_575 = (cx_475 + (brx_480 * FdLibm.Sin(q_572)));
y1_576 = (by_482 + (bry_481 * FdLibm.Cos(q_572)));
st_495.S("<path d=\"M").N(H408(x0_573)).S(" ").N(H408((y0_574 + 1D))).S("L").N(H408(x1_575)).S(" ").N(H408(y1_576)).S("\" stroke=\"#9c6d38\" stroke-width=\"").N(H408((0.35 * s_472))).S("\" opacity=\"0.38\"/>");
a_570 = (a_570 + 12D);
}
}
{ Tup _t577 = CallT(lvl_486, V.Undef, ((V)(0.66))).Listed();
hy_496 = _t577.Get(0);
ha_497 = _t577.Get(1);
hb_498 = _t577.Get(2);
}
{ Tup _t578 = CallT(lvl_486, V.Undef, ((V)((0.66 + (1.5 / Max(1D, wh_479)))))).Listed();
hy2_499 = _t578.Get(0);
ha2_500 = _t578.Get(1);
hb2_501 = _t578.Get(2);
}
heap_502 = JsStrBuf.Local("");
dk_503 = (H404(ToNum((GetC(P_470, "dbs", ref _ic504[231]) is var _t579 && Truthy(_t579) ? _t579 : ((V)(0D)))), 0D, 1D) * Min(1D, s_472));
if ((dk_503 > 0.01)) {
double N_580 = 0;
double x0_581 = 0;
double x1_582 = 0;
V rf_583 = default;
double mv_584 = 0;
JsStrBuf top_585 = null;
V pts_586 = default;
JsStrBuf gn_587 = null;
N_580 = 22D;
x0_581 = (cx_475 - (41D * s_472));
x1_582 = (cx_475 + (41D * s_472));
rf_583 = Fn((V _arrowThis595, int _argc588, V x_594, V _a591, V _a592, V _a593, V[] _rest589) => {
return ((V)((rim_478 + (ry_477 * System.Math.Sqrt(Max(0D, (1D - (((ToNum(x_594) - cx_475) / rx_476) * ((ToNum(x_594) - cx_475) / rx_476)))))))));
}, 1, "", true);
mv_584 = hz_473;
top_585 = new JsStrBuf("");
pts_586 = Arr();
{
double i_596 = 0;
i_596 = 0D;
while (true) {
if (!((i_596 <= N_580))) break;
double q_598 = 0;
double x_599 = 0;
double e_600 = 0;
double lump_601 = 0;
q_598 = (i_596 / N_580);
x_599 = (x0_581 + ((x1_582 - x0_581) * q_598));
e_600 = Pow(FdLibm.Sin((System.Math.PI * q_598)), 0.55);
lump_601 = ((1D + (0.22 * FdLibm.Sin((((q_598 * 19D) + 1.3) + ((T_484 * 5D) * mv_584))))) + (0.12 * FdLibm.Sin(((q_598 * 41D) + ((T_484 * 8D) * mv_584)))));
PushC(pts_586, ref _mc508[57], Arr(((V)(x_599)), ((V)((ToNum(Call(rf_583, V.Undef, ((V)(x_599)))) - ((((dk_503 * 5.5) * s_472) * e_600) * lump_601))))));
i_596++;
}
}
InvokeC(pts_586, "forEach", ref _mc508[58], Fn((V _arrowThis610, int _argc602, V p_608, V i_609, V _a606, V _a607, V[] _rest603) => {
top_585.S((Truthy(i_609) ? "L" : "M")).N(H408(ToNum(GetI(p_608, 0)))).S(" ").N(H408(ToNum(GetI(p_608, 1))));
return default;
}, 2, "", true));
gn_587 = JsStrBuf.Local("");
{
double i_611 = 0;
i_611 = 2D;
while (true) {
if (!((i_611 < (N_580 - 1D)))) break;
V p_613 = default;
p_613 = GetIdx(pts_586, i_611);
gn_587.S("<circle cx=\"").N(H408(ToNum(Add(GetI(p_613, 0), ((V)((FdLibm.Sin((i_611 * 3.7)) * 1.2))))))).S("\" cy=\"").N(H408(ToNum(Add(Add(GetI(p_613, 1), ((V)(1.4))), ((V)(((i_611 % 3D) * 0.7))))))).S("\" r=\"").N(H408((0.32 * s_472))).S("\" fill=\"").S((NumTruthy((i_611 % 4D)) ? "#b9b0a3" : "#fbf9f5")).S("\" opacity=\"0.7\"/>");
i_611 = (i_611 + 2D);
}
}
heap_502.Set(JsStrBuf.Begin().S("<g opacity=\"").N(H408((al_483 * Min(1D, (dk_503 * 2.5))))).S("\"><path d=\"").S(top_585.Str).S("L").N(H408(x1_582)).S(" ").N(H408((by_482 + 4D))).S("L").N(H408(x0_581)).S(" ").N(H408((by_482 + 4D))).S("Z\" fill=\"url(#dbs").V(u_474).S(")\"/>").S("<path d=\"").S(top_585.Str).S("\" fill=\"none\" stroke=\"#a99f91\" stroke-width=\"").N(H408((1.2 * s_472))).S("\" stroke-linejoin=\"round\" opacity=\"0.35\" transform=\"translate(0 -0.5)\"/>").S("<path d=\"").S(top_585.Str).S("\" fill=\"none\" stroke=\"#fcfaf6\" stroke-width=\"").N(H408((0.6 * s_472))).S("\" stroke-linejoin=\"round\" opacity=\"0.9\" transform=\"translate(0 0.45)\"/>").S(gn_587.Str).S("</g>").End());
}
return ((V)(JsStrBuf.Begin().S(heap_502.Str).S("<g opacity=\"").N(al_483).S("\"><path d=\"").V(Call(arc_485, V.Undef, ((V)(rim_478)), ((V)(rx_476)), ((V)(ry_477)), ((V)(0D)))).S("L").N(H408((cx_475 + brx_480))).S(" ").N(H408(by_482)).S("A").N(H408(brx_480)).S(" ").N(H408(bry_481)).S(" 0 0 1 ").N(H408((cx_475 - brx_480))).S(" ").N(H408(by_482)).S("Z\" fill=\"url(#dbw").V(u_474).S(")\"/>").S(st_495.Str).S("<path d=\"").V(Call(arc_485, V.Undef, hy_496, ha_497, hb_498, ((V)(0D)))).S("L").N(H408(ToNum(Add(((V)(cx_475)), ha2_500)))).S(" ").N(H408(ToNum(hy2_499))).S("A").N(H408(ToNum(ha2_500))).S(" ").N(H408(ToNum(hb2_501))).S(" 0 0 1 ").N(H408((cx_475 - ToNum(ha2_500)))).S(" ").N(H408(ToNum(hy2_499))).S("Z\" fill=\"#9b6c3a\" opacity=\"0.8\"/>").S("<path d=\"").V(Call(arc_485, V.Undef, hy_496, ha_497, hb_498, ((V)(0D)))).S("\" fill=\"none\" stroke=\"#e8c58e\" stroke-width=\"").N(H408((0.4 * s_472))).S("\" opacity=\"0.8\"/>").S("<path d=\"").V(Call(arc_485, V.Undef, ((V)((rim_478 + (0.9 * s_472)))), ((V)((rx_476 - 0.1))), ((V)(ry_477)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#a97b43\" stroke-width=\"").N(H408((0.6 * s_472))).S("\" opacity=\"0.6\"/>").S("<path d=\"").V(Call(arc_485, V.Undef, ((V)(rim_478)), ((V)(rx_476)), ((V)(ry_477)), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#f8e4bf\" stroke-width=\"").N(H408((1.9 * s_472))).S("\" stroke-linecap=\"round\"/>").S("<path d=\"M").N(H408((cx_475 - (rx_476 * 0.5)))).S(" ").N(H408(((rim_478 + (ry_477 * 0.86)) - 0.25))).S("Q").N(H408((cx_475 - (rx_476 * 0.2)))).S(" ").N(H408(((rim_478 + ry_477) + 0.05))).S(" ").N(H408((cx_475 + (rx_476 * 0.05)))).S(" ").N(H408(((rim_478 + (ry_477 * 0.99)) - 0.25))).S("\" stroke=\"#ffffff\" stroke-width=\"").N(H408((0.6 * s_472))).S("\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.65\"/>").S("<path d=\"M").N(H408((cx_475 - (brx_480 * 0.62)))).S(" ").N(H408((by_482 + (bry_481 * 0.6)))).S("Q").N(H408((cx_475 - (brx_480 * 0.3)))).S(" ").N(H408((by_482 + (bry_481 * 0.86)))).S(" ").N(H408((cx_475 - (brx_480 * 0.05)))).S(" ").N(H408((by_482 + (bry_481 * 0.86)))).S("\" stroke=\"#fff3da\" stroke-width=\"").N(H408((0.9 * s_472))).S("\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.35\"/>").S(hzF_494.Str).S("</g>").End()));
return default;
}, 3, "dustBath", false);
water_65 = Fn((V _self614, int _argc615, V I_621, V P_622, V now_623, V _a620, V[] _rest616) => {
MC[] _mc669 = _mc;
IC[] _ic647 = _ic;
double wd_624 = 0;
V on_625 = default;
V sh_626 = default;
V stm_627 = default;
V wet_628 = default;
V fh_629 = default;
V spg_630 = default;
V C_631 = default;
V W_632 = default;
V ok_633 = default;
double T_634 = 0;
V M_635 = default;
V m0_636 = default;
V sl_637 = default;
V sr_638 = default;
double hw0_639 = 0;
V cx0_640 = default;
JsStrBuf back_641 = null;
JsStrBuf h_642 = null;
double Y_643 = 0;
V cx_644 = default;
V hw_645 = default;
Tup HD_646 = default;
if (_self614.IsNullish) _self614 = GlobalV;
wd_624 = H404(ToNum((GetC(P_622, "wd", ref _ic647[232]) is var _t648 && Truthy(_t648) ? _t648 : ((V)(0D)))), 0D, 1.2);
on_625 = ((wd_624 > 0.02) ? V.True : V.False);
sh_626 = (GetC(P_622, "shw", ref _ic647[233]) is var _t649 && Truthy(_t649) ? _t649 : ((V)(0D)));
stm_627 = (GetC(P_622, "stm", ref _ic647[234]) is var _t650 && Truthy(_t650) ? _t650 : ((V)(0D)));
wet_628 = (GetC(P_622, "wet", ref _ic647[235]) is var _t651 && Truthy(_t651) ? _t651 : ((V)(0D)));
fh_629 = (GetC(P_622, "fh", ref _ic647[236]) is var _t652 && Truthy(_t652) ? _t652 : ((V)(0D)));
spg_630 = (GetC(P_622, "spg", ref _ic647[237]) is var _t653 && Truthy(_t653) ? _t653 : ((V)(0D)));
if (((((((!(Truthy(on_625)) && LtN(sh_626, 0.02)) && LtN(stm_627, 0.02)) && LtN(wet_628, 0.02)) && LtN(fh_629, 0.02)) && LtN(spg_630, 0.02)) && !(Truthy((GetC(I_621, "wc", ref _ic647[238]) is var _t654 && !Truthy(_t654) ? _t654 : GetC(GetC(I_621, "wc", ref _ic647[239]), "on", ref _ic647[240])))))) {
return ((V)(""));
}
if (Truthy((on_625 is var _t655 && !Truthy(_t655) ? _t655 : (!(Truthy(GetC(I_621, "wc", ref _ic647[241]))) ? V.True : V.False)))) {
SetC(I_621, "wc", Call(wPrep_61, V.Undef, I_621), ref _ic647[242]);
}
C_631 = GetC(I_621, "wc", ref _ic647[243]);
W_632 = (GetC(I_621, "W", ref _ic647[244]) is var _t656 && Truthy(_t656) ? _t656 : NewObj(0).V);
ok_633 = Fn((V _arrowThis664, int _argc657, V p_663, V _a660, V _a661, V _a662, V[] _rest658) => {
return ((p_663 is var _t665 && !Truthy(_t665) ? _t665 : (IsFiniteV(GetI(p_663, 0)) ? V.True : V.False)) is var _t666 && !Truthy(_t666) ? _t666 : (IsFiniteV(GetI(p_663, 1)) ? V.True : V.False));
}, 1, "", true);
T_634 = (ToNum(now_623) / 1000D);
M_635 = (Truthy(Call(ok_633, V.Undef, GetC(W_632, "mouth", ref _ic647[248]))) ? GetC(W_632, "mouth", ref _ic647[245]) : (Truthy(Call(ok_633, V.Undef, GetC(W_632, "nose", ref _ic647[247]))) ? GetC(W_632, "nose", ref _ic647[246]) : V.Null));
m0_636 = Add((Truthy(M_635) ? GetI(M_635, 1) : ((V)(58D))), GetC(P_622, "lift", ref _ic647[249]));
sl_637 = GetC(W_632, "sideL", ref _ic647[250]);
sr_638 = GetC(W_632, "sideR", ref _ic647[251]);
hw0_639 = (Truthy((Call(ok_633, V.Undef, sl_637) is var _t667 && !Truthy(_t667) ? _t667 : Call(ok_633, V.Undef, sr_638))) ? ((System.Math.Abs((ToNum(GetI(sr_638, 0)) - ToNum(GetI(sl_637, 0)))) * 0.56) + 4D) : 22D);
cx0_640 = (Truthy(Call(ok_633, V.Undef, GetC(W_632, "body", ref _ic647[254]))) ? GetI(GetC(W_632, "body", ref _ic647[252]), 0) : Add(((V)(50D)), GetC(P_622, "x", ref _ic647[253])));
back_641 = JsStrBuf.Local("");
h_642 = new JsStrBuf("");
Y_643 = 0D;
cx_644 = cx0_640;
hw_645 = ((V)(H404(hw0_639, 14D, 38D)));
if (Truthy(C_631)) {
SetC(C_631, "m0", (GetC(C_631, "m0", ref _ic647[257]).IsNullish ? m0_636 : Add(GetC(C_631, "m0", ref _ic647[255]), ((V)(((ToNum(m0_636) - ToNum(GetC(C_631, "m0", ref _ic647[256]))) * 0.05))))), ref _ic647[258]);
SetC(C_631, "cx", (GetC(C_631, "cx", ref _ic647[261]).IsNullish ? cx0_640 : Add(GetC(C_631, "cx", ref _ic647[259]), ((V)(((ToNum(cx0_640) - ToNum(GetC(C_631, "cx", ref _ic647[260]))) * 0.2))))), ref _ic647[262]);
SetC(C_631, "hw", (GetC(C_631, "hw", ref _ic647[265]).IsNullish ? hw_645 : Add(GetC(C_631, "hw", ref _ic647[263]), ((V)(((ToNum(hw_645) - ToNum(GetC(C_631, "hw", ref _ic647[264]))) * 0.1))))), ref _ic647[266]);
cx_644 = GetC(C_631, "cx", ref _ic647[267]);
hw_645 = GetC(C_631, "hw", ref _ic647[268]);
}
if (Truthy((C_631 is var _t668 && !Truthy(_t668) ? _t668 : (!SEq(on_625, GetC(C_631, "on", ref _ic647[269])) ? V.True : V.False)))) {
SetC(C_631, "on", on_625, ref _ic647[270]);
if (Truthy(on_625)) {
InvokeC(GetC(C_631, "g", ref _ic647[272]), "setAttribute", ref _mc669[59], ((V)("clip-path")), ((V)(JsStrBuf.Begin().S("url(#wcl").V(GetC(I_621, "u", ref _ic647[271])).S(")").End())));
} else {
InvokeC(GetC(C_631, "g", ref _ic647[273]), "removeAttribute", ref _mc669[60], ((V)("clip-path")));
SetC(GetC(C_631, "b", ref _ic647[274]), "innerHTML", ((V)("")), ref _ic647[275]);
}
}
if (Truthy((on_625 is var _t670 && !Truthy(_t670) ? _t670 : C_631))) {
double G0_671 = 0;
V top_672 = default;
V rx_673 = default;
double ry_674 = 0;
V half_675 = default;
double fm_676 = 0;
double dk_677 = 0;
G0_671 = 96D;
top_672 = Add(Add(GetC(C_631, "m0", ref _ic647[276]), (GetC(P_622, "sk", ref _ic647[277]) is var _t678 && Truthy(_t678) ? _t678 : ((V)(0D)))), ((V)(5D)));
Y_643 = (G0_671 - (Min(wd_624, 1D) * (G0_671 - ToNum(top_672))));
InvokeC(GetC(C_631, "rc", ref _ic647[278]), "setAttribute", ref _mc669[61], ((V)("height")), ((V)(H408(((400D + Y_643) + 1.2)))));
rx_673 = Add(hw_645, ((V)(6D)));
ry_674 = Max(2.6, (ToNum(rx_673) * 0.19));
half_675 = Fn((V _arrowThis689, int _argc679, V y_685, V rxx_686, V ryy_687, V up_688, V[] _rest680) => {
return ((V)(JsStrBuf.Begin().S("M").N(H408((ToNum(cx_644) - ToNum(rxx_686)))).S(" ").N(H408(ToNum(y_685))).S("A").N(H408(ToNum(rxx_686))).S(" ").N(H408(ToNum(ryy_687))).S(" 0 0 ").N((Truthy(up_688) ? 1D : 0D)).S(" ").N(H408(ToNum(Add(cx_644, rxx_686)))).S(" ").N(H408(ToNum(y_685))).End()));
}, 4, "", true);
back_641.S("<path d=\"").V(Call(half_675, V.Undef, ((V)(Y_643)), rx_673, ((V)(ry_674)), ((V)(1D)))).S("Z\" fill=\"#8fd0ee\" opacity=\"0.55\"/><path d=\"").V(Call(half_675, V.Undef, ((V)(Y_643)), rx_673, ((V)(ry_674)), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.7\"/>");
h_642.S("<path d=\"").V(Call(half_675, V.Undef, ((V)(Y_643)), rx_673, ((V)(ry_674)), ((V)(0D)))).S("Z\" fill=\"#7cc6ea\" opacity=\"0.62\"/><path d=\"").V(Call(half_675, V.Undef, ((V)((Y_643 + 0.2))), ((V)((ToNum(rx_673) - 0.6))), ((V)((ry_674 * 0.86))), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.9\" stroke-linecap=\"round\" opacity=\"0.85\"/>");
h_642.S("<path d=\"M").N(H408(((ToNum(cx_644) - ToNum(hw_645)) + 1.5))).S(" ").N(H408((Y_643 + 0.3))).S("Q").N(H408(ToNum(cx_644))).S(" ").N(H408((Y_643 + 2.2))).S(" ").N(H408((ToNum(Add(cx_644, hw_645)) - 1.5))).S(" ").N(H408((Y_643 + 0.3))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"1.1\" stroke-linecap=\"round\" opacity=\"0.9\"/>");
{
double i_690 = 0;
i_690 = 0D;
while (true) {
if (!((i_690 < 2D))) break;
double u_692 = 0;
double k_693 = 0;
double op_694 = 0;
u_692 = (((T_634 / 1.8) + (i_690 / 2D)) % 1D);
k_693 = (1D + (u_692 * 0.55));
op_694 = H408(((1D - u_692) * 0.6));
back_641.S("<path d=\"").V(Call(half_675, V.Undef, ((V)(Y_643)), ((V)((ToNum(rx_673) * k_693))), ((V)((ry_674 * k_693))), ((V)(1D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.55\" opacity=\"").N(op_694).S("\"/>");
h_642.S("<path d=\"").V(Call(half_675, V.Undef, ((V)(Y_643)), ((V)((ToNum(rx_673) * k_693))), ((V)((ry_674 * k_693))), ((V)(0D)))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.55\" opacity=\"").N(op_694).S("\"/>");
i_690++;
}
}
fm_676 = H404(ToNum((GetC(P_622, "fm", ref _ic647[279]) is var _t695 && Truthy(_t695) ? _t695 : ((V)(0D)))), 0D, 1.4);
if ((fm_676 > 0.02)) {
double N_696 = 0;
N_696 = 24D;
{
double i_697 = 0;
i_697 = 0D;
while (true) {
if (!((i_697 < N_696))) break;
double a_699 = 0;
V rr_700 = default;
V x_701 = default;
double y_702 = 0;
double r_703 = 0;
V s_704 = default;
a_699 = (((i_697 / N_696) * TAU_12) + (FdLibm.Sin(((T_634 * 0.6) + i_697)) * 0.05));
rr_700 = Add(Add(hw_645, ((V)(0.5))), ((V)((((i_697 * 7D) % 5D) * 1.1))));
x_701 = Add(cx_644, ((V)((FdLibm.Cos(a_699) * ToNum(rr_700)))));
y_702 = (Y_643 + ((FdLibm.Sin(a_699) * ry_674) * 0.95));
r_703 = (((2.1 + (((i_697 * 5D) % 4D) * 0.6)) * fm_676) * (0.9 + (0.1 * FdLibm.Sin(((T_634 * 2.2) + (i_697 * 1.7))))));
s_704 = Call(bub_63, V.Undef, x_701, ((V)((y_702 - (r_703 * 0.4)))), ((V)(r_703)), ((V)(Min(1D, fm_676))));
if ((FdLibm.Sin(a_699) < 0D)) {
back_641.V(s_704);
} else {
h_642.V(s_704);
}
i_697++;
}
}
InvokeC(Arr(Arr(((V)((-1.06))), ((V)(0.4)), ((V)(3.6))), Arr(((V)((-0.9))), ((V)(0.8)), ((V)(2.6))), Arr(((V)(1.1)), ((V)(0.3)), ((V)(3.2))), Arr(((V)(0.85)), ((V)(0.85)), ((V)(2.8))), Arr(((V)((-0.45))), ((V)(1.05)), ((V)(2.4))), Arr(((V)(0.2)), ((V)(1.15)), ((V)(2.2))), Arr(((V)(1.28)), ((V)((-0.3))), ((V)(2.4))), Arr(((V)((-1.25))), ((V)((-0.25))), ((V)(2.6)))), "forEach", ref _mc669[62], Fn((V _arrowThis719, int _argc705, V _a707, V i_711, V _a709, V _a710, V[] _rest706) => {
V fx_714 = default;
V fy_716 = default;
V r_718 = default;
{ V _t712 = ListOf(_a707);
{ V _t713 = GetIdx(_t712, 0D);
fx_714 = _t713; }
{ V _t715 = GetIdx(_t712, 1D);
fy_716 = _t715; }
{ V _t717 = GetIdx(_t712, 2D);
r_718 = _t717; }
}
h_642.V(Call(bub_63, V.Undef, Add(cx_644, ((V)((ToNum(fx_714) * ToNum(rx_673))))), ((V)(((Y_643 + (ToNum(fy_716) * ry_674)) - 1D))), ((V)(((ToNum(r_718) * fm_676) * (0.92 + (0.08 * FdLibm.Sin(ToNum(Add(((V)((T_634 * 1.9))), i_711)))))))), ((V)(Min(1D, fm_676)))));
return default;
}, 2, "", true));
}
dk_677 = H404(ToNum((GetC(P_622, "dk", ref _ic647[280]) is var _t720 && Truthy(_t720) ? _t720 : ((V)(0D)))), 0D, 1D);
if ((dk_677 > 0.02)) {
V dx_721 = default;
double dy_722 = 0;
double s_723 = 0;
dx_721 = Add(cx_644, ((V)((ToNum(rx_673) * ToNum(Add(((V)(0.62)), (GetC(P_622, "dkx", ref _ic647[281]) is var _t724 && Truthy(_t724) ? _t724 : ((V)(0D)))))))));
dy_722 = (((Y_643 + (ry_674 * 0.75)) + (FdLibm.Sin((T_634 * 2.4)) * 0.6)) + ((1D - dk_677) * 5D));
s_723 = (1.8 * dk_677);
h_642.S("<g transform=\"translate(").N(H408(ToNum(dx_721))).S(" ").N(H408(dy_722)).S(") rotate(").N(H408((FdLibm.Sin((T_634 * 1.7)) * 6D))).S(") scale(").N(H408((-s_723))).S(" ").N(H408(s_723)).S(")\" opacity=\"").N(H408(dk_677)).S("\">").V(DUCK_62).S("</g>");
}
if (GtN((GetC(P_622, "dv", ref _ic647[282]) is var _t725 && Truthy(_t725) ? _t725 : ((V)(0D))), 0.3)) {
{
double i_726 = 0;
i_726 = 0D;
while (true) {
if (!((i_726 < 3D))) break;
double u_728 = 0;
u_728 = (((T_634 * 1.4) + (i_726 / 3D)) % 1D);
h_642.V(Call(bub_63, V.Undef, Add(cx_644, ((V)((FdLibm.Sin(((i_726 * 2.1) + T_634)) * 4D)))), ((V)(((Y_643 - 1D) - (u_728 * 3D)))), ((V)((0.9 + (u_728 * 0.8)))), ((V)(((1D - u_728) * 0.9)))));
i_726++;
}
}
}
}
if (Truthy(C_631)) {
SetC(GetC(C_631, "b", ref _ic647[283]), "innerHTML", ((V)(back_641.Str)), ref _ic647[284]);
}
HD_646 = (Truthy(Call(ok_633, V.Undef, GetC(W_632, "head", ref _ic647[285]))) ? Tup.Of(GetC(W_632, "head", ref _ic647[286])) : (Truthy(Call(ok_633, V.Undef, GetC(I_621, "topW", ref _ic647[287]))) ? Tup.Of(GetC(I_621, "topW", ref _ic647[288])) : new Tup(Add(((V)(50D)), GetC(P_622, "x", ref _ic647[289])), ((V)(20D)))));
if (GtN(fh_629, 0.02)) {
double k_729 = 0;
k_729 = Min(ToNum(fh_629), 1.8);
InvokeC(Arr(Arr(((V)(0D)), ((V)((-2D))), ((V)(4D))), Arr(((V)((-4.2))), ((V)(0.3)), ((V)(3D))), Arr(((V)(4D)), ((V)((-0.1))), ((V)(3.2))), Arr(((V)((-1.9))), ((V)((-5.4))), ((V)(2.8))), Arr(((V)(2.2)), ((V)((-5D))), ((V)(2.5))), Arr(((V)(0.2)), ((V)((-8.4))), ((V)((2.3 * Max(0D, (k_729 - 0.6)))))), Arr(((V)((-0.6))), ((V)((-11D))), ((V)((1.6 * Max(0D, (k_729 - 1.1))))))), "forEach", ref _mc669[63], Fn((V _arrowThis744, int _argc730, V _a732, V i_736, V _a734, V _a735, V[] _rest731) => {
V x_739 = default;
V y_741 = default;
V r_743 = default;
{ V _t737 = ListOf(_a732);
{ V _t738 = GetIdx(_t737, 0D);
x_739 = _t738; }
{ V _t740 = GetIdx(_t737, 1D);
y_741 = _t740; }
{ V _t742 = GetIdx(_t737, 2D);
r_743 = _t742; }
}
if (GtN(r_743, 0.1)) {
h_642.V(Call(bub_63, V.Undef, Add(HD_646.Get(0), ((V)((ToNum(x_739) * Min(1D, k_729))))), Add(Add(Add(HD_646.Get(1), ((V)(1.4))), ((V)((ToNum(y_741) * k_729)))), ((V)((FdLibm.Sin(ToNum(Add(((V)((T_634 * 2D))), i_736))) * 0.3)))), ((V)(((ToNum(r_743) * Min(1D, k_729)) * (0.94 + (0.06 * FdLibm.Sin(ToNum(Add(((V)((T_634 * 3D))), i_736)))))))), ((V)(Min(1D, (ToNum(fh_629) * 1.4))))));
}
return default;
}, 2, "", true));
}
if (Truthy((((GtN(spg_630, 0.02) ? V.True : V.False) is var _t745 && !Truthy(_t745) ? _t745 : Call(ok_633, V.Undef, GetC(W_632, "pawR", ref _ic647[290]))) is var _t746 && !Truthy(_t746) ? _t746 : ((!(Truthy(on_625)) || LtN(GetI(GetC(W_632, "pawR", ref _ic647[291]), 1), (Y_643 + 1.5))) ? V.True : V.False)))) {
V x_747 = default;
V y_748 = default;
double s_749 = 0;
{ V _t750 = GetC(W_632, "pawR", ref _ic647[292]);
{ V _t751 = ListOf(_t750);
{ V _t752 = GetIdx(_t751, 0D);
x_747 = _t752; }
{ V _t753 = GetIdx(_t751, 1D);
y_748 = _t753; }
} }
s_749 = Min(1D, ToNum(spg_630));
h_642.S("<g transform=\"translate(").N(H408(ToNum(x_747))).S(" ").N(H408((ToNum(y_748) - 1.4))).S(") rotate(").N(H408(((-14D) + (FdLibm.Sin((T_634 * 9D)) * 6D)))).S(") scale(").N(H408(s_749)).S(")\"><rect x=\"-3.6\" y=\"-2.5\" width=\"7.2\" height=\"5\" rx=\"1.6\" fill=\"#ffd04a\" stroke=\"#e0a21e\" stroke-width=\"0.4\"/><rect x=\"-3.6\" y=\"1\" width=\"7.2\" height=\"1.5\" rx=\"0.7\" fill=\"#7cc35a\"/><circle cx=\"-1.6\" cy=\"-0.6\" r=\"0.5\" fill=\"#e0a21e\"/><circle cx=\"1.2\" cy=\"-1.3\" r=\"0.45\" fill=\"#e0a21e\"/><circle cx=\"0.4\" cy=\"0.2\" r=\"0.35\" fill=\"#e0a21e\"/>").V(Call(bub_63, V.Undef, ((V)(2.6)), ((V)((-2.8))), ((V)((1.2 * s_749))), ((V)(s_749)))).S("</g>");
}
if (GtN(sh_626, 0.02)) {
double n_754 = 0;
double Yb_755 = 0;
double hr_756 = 0;
n_754 = 13D;
Yb_755 = (Truthy(on_625) ? Y_643 : 95D);
hr_756 = Max(9D, (ToNum(hw_645) * 0.62));
{
double i_757 = 0;
i_757 = 0D;
while (true) {
if (!((i_757 < n_754))) break;
double x_759 = 0;
V inside_760 = default;
V yb_761 = default;
double L_762 = 0;
x_759 = ((((ToNum(cx_644) - ToNum(hw_645)) - 4D) + (((i_757 + 0.5) * ((2D * ToNum(hw_645)) + 8D)) / n_754)) + (FdLibm.Sin((i_757 * 3.1)) * 0.8));
inside_760 = ((System.Math.Abs((x_759 - ToNum(cx_644))) < hr_756) ? V.True : V.False);
yb_761 = (Truthy(inside_760) ? Add(Add(HD_646.Get(1), ((V)(2D))), ((V)((Pow(((x_759 - ToNum(cx_644)) / hr_756), 2D) * 8D)))) : ((V)(Yb_755)));
L_762 = (7D + ((i_757 % 3D) * 2D));
{
double j_763 = 0;
j_763 = 0D;
while (true) {
if (!((j_763 < 3D))) break;
double yy_765 = 0;
double y2_766 = 0;
yy_765 = ((-26D) + ((((T_634 * 95D) + (i_757 * 23D)) + (j_763 * 31D)) % ToNum(Add(yb_761, ((V)(26D))))));
y2_766 = Min(ToNum(yb_761), (yy_765 + L_762));
if ((y2_766 > yy_765)) {
h_642.S("<path d=\"M").N(H408(x_759)).S(" ").N(H408(yy_765)).S("L").N(H408((x_759 - 0.5))).S(" ").N(H408(y2_766)).S("\" stroke=\"#5fb8ea\" stroke-width=\"1.25\" stroke-linecap=\"round\" opacity=\"").N(H408((0.8 * ToNum(sh_626)))).S("\"/><path d=\"M").N(H408((x_759 - 0.2))).S(" ").N(H408(yy_765)).S("L").N(H408((x_759 - 0.6))).S(" ").N(H408(y2_766)).S("\" stroke=\"#ffffff\" stroke-width=\"0.45\" stroke-linecap=\"round\" opacity=\"").N(H408((0.9 * ToNum(sh_626)))).S("\"/>");
}
j_763++;
}
}
if (Truthy((inside_760 is var _t767 && !Truthy(_t767) ? _t767 : ((V)((i_757 % 2D)))))) {
double u_768 = 0;
u_768 = (((T_634 * 3D) + (i_757 * 0.37)) % 1D);
h_642.S("<circle cx=\"").N(H408((x_759 + (((Lt(((V)(x_759)), cx_644) ? (-1D) : 1D) * u_768) * 4D)))).S("\" cy=\"").N(H408((ToNum(yb_761) - (FdLibm.Sin((u_768 * System.Math.PI)) * 3D)))).S("\" r=\"0.55\" fill=\"#bfe8ff\" opacity=\"").N(H408(((1D - u_768) * ToNum(sh_626)))).S("\"/>");
}
i_757++;
}
}
}
if (GtN(stm_627, 0.02)) {
{
double i_769 = 0;
i_769 = 0D;
while (true) {
if (!((i_769 < 5D))) break;
double u_771 = 0;
V x_772 = default;
double y_773 = 0;
u_771 = (((T_634 / 3.2) + (i_769 / 5D)) % 1D);
x_772 = Add(Add(cx_644, ((V)((((i_769 - 2D) * ToNum(hw_645)) * 0.42)))), ((V)((FdLibm.Sin((T_634 + i_769)) * 3D))));
y_773 = ((Truthy(on_625) ? Y_643 : 70D) - (u_771 * 46D));
h_642.S("<circle cx=\"").N(H408(ToNum(x_772))).S("\" cy=\"").N(H408(y_773)).S("\" r=\"").N(H408((3D + (u_771 * 6D)))).S("\" fill=\"#ffffff\" opacity=\"").N(H408(((FdLibm.Sin((System.Math.PI * u_771)) * 0.32) * Min(1D, ToNum(stm_627))))).S("\"/>");
i_769++;
}
}
}
if (GtN(wet_628, 0.02)) {
V src_774 = default;
src_774 = InvokeC(Arr(GetC(W_632, "sideL", ref _ic647[293]), GetC(W_632, "sideR", ref _ic647[294]), M_635, GetC(W_632, "belly", ref _ic647[295]), (Truthy(Call(ok_633, V.Undef, GetC(W_632, "earL", ref _ic647[297]))) ? GetC(W_632, "earL", ref _ic647[296]) : V.Null)), "filter", ref _mc669[64], ok_633);
InvokeC(src_774, "forEach", ref _mc669[65], Fn((V _arrowThis783, int _argc775, V p_781, V i_782, V _a779, V _a780, V[] _rest776) => {
double u_784 = 0;
V y_785 = default;
u_784 = (((T_634 / 0.95) + (ToNum(i_782) * 0.29)) % 1D);
y_785 = Add(Add(GetI(p_781, 1), ((V)(2D))), ((V)((u_784 * 13D))));
if (Truthy((on_625 is var _t786 && !Truthy(_t786) ? _t786 : (GtN(y_785, Y_643) ? V.True : V.False)))) {
return default;
}
h_642.S("<path transform=\"translate(").N(H408(ToNum(Add(GetI(p_781, 0), ((V)(((NumTruthy((ToNum(i_782) % 2D)) ? 1D : (-1D)) * 1.2))))))).S(" ").N(H408(ToNum(y_785))).S(") scale(").N(H408((0.9 * Min(1D, ToNum(wet_628))))).S(")\" d=\"M0 -2 Q1.4 0.4 0 1.3 Q-1.4 0.4 0 -2Z\" fill=\"#8fd3ff\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"").N(H408(((1D - u_784) * Min(1D, ToNum(wet_628))))).S("\"/>");
return default;
}, 2, "", true));
}
return ((V)(h_642.Str));
return default;
}, 3, "water", false);
tick_67 = Fn((V _self787, int _argc788, V I_794, V now_795, V dt_796, V _a793, V[] _rest789) => {
MC[] _mc827 = _mc;
IC[] _ic825 = _ic;
V SO_797 = default;
V st_798 = default;
double t_799 = 0;
V FL_800 = default;
V P_801 = default;
double lw_802 = 0;
V tx_803 = default;
V ty_804 = default;
double pv_805 = 0;
double ht_806 = 0;
V hx_807 = default;
double ed_808 = 0;
double ld_809 = 0;
double sd_810 = 0;
double tt_811 = 0;
V fx_812 = default;
V pr_813 = default;
if (_self787.IsNullish) _self787 = GlobalV;
SO_797 = Fn((V _arrowThis821, int _argc814, V n_820, V _a817, V _a818, V _a819, V[] _rest815) => {
IC[] _ic822 = _ic;
return ((GetC(I_794, "key", ref _ic822[298]) is var _t823 && !Truthy(_t823) ? _t823 : GetK(STATES_46, ((V)(JsStrBuf.Begin().V(n_820).S("@").V(GetC(I_794, "key", ref _ic822[299])).End())))) is var _t824 && Truthy(_t824) ? _t824 : GetK(STATES_46, n_820));
}, 1, "", true);
st_798 = Call(SO_797, V.Undef, GetC(GetC(I_794, "cur", ref _ic825[300]), "name", ref _ic825[301]));
t_799 = (ToNum(now_795) - ToNum(GetC(GetC(I_794, "cur", ref _ic825[302]), "t0", ref _ic825[303])));
if (Truthy((GetC(st_798, "dur", ref _ic825[304]) is var _t826 && !Truthy(_t826) ? _t826 : (Ge(((V)(t_799)), GetC(st_798, "dur", ref _ic825[305])) ? V.True : V.False)))) {
Call(setState_53, V.Undef, I_794, (Truthy(GetLen(GetC(I_794, "queue", ref _ic825[308]))) ? InvokeC(GetC(I_794, "queue", ref _ic825[306]), "shift", ref _mc827[66]) : (GetC(st_798, "next", ref _ic825[307]) is var _t828 && Truthy(_t828) ? _t828 : ((V)("idle")))), now_795, (true ? V.True : V.False));
st_798 = Call(SO_797, V.Undef, GetC(GetC(I_794, "cur", ref _ic825[309]), "name", ref _ic825[310]));
t_799 = 0D;
}
FL_800 = (Truthy(GetC(GV("window", ref _ic825[320]), "SquishConfig", ref _ic825[321])) ? InvokeC(GetC(GV("window", ref _ic825[315]), "SquishConfig", ref _ic825[316]), "filter", ref _mc827[67], GetC(I_794, "ak", ref _ic825[311]), (((GetC(I_794, "hfid", ref _ic825[312]) is var _t829 && !Truthy(_t829) ? _t829 : GetC(I_794, "key", ref _ic825[313])) is var _t830 && !Truthy(_t830) ? _t830 : GetK(FIDK_108, GetC(I_794, "key", ref _ic825[314]))) is var _t831 && Truthy(_t831) ? _t831 : FIDGETS_107)) : (((GetC(I_794, "hfid", ref _ic825[317]) is var _t832 && !Truthy(_t832) ? _t832 : GetC(I_794, "key", ref _ic825[318])) is var _t833 && !Truthy(_t833) ? _t833 : GetK(FIDK_108, GetC(I_794, "key", ref _ic825[319]))) is var _t834 && Truthy(_t834) ? _t834 : FIDGETS_107));
if (Truthy((((((SEqS(GetC(GetC(I_794, "cur", ref _ic825[322]), "name", ref _ic825[323]), "idle") ? V.True : V.False) is var _t835 && !Truthy(_t835) ? _t835 : GetC(I_794, "fidgets", ref _ic825[324])) is var _t836 && !Truthy(_t836) ? _t836 : (!(Truthy(GetC(I_794, "press", ref _ic825[325]))) ? V.True : V.False)) is var _t837 && !Truthy(_t837) ? _t837 : (!(Truthy(GetC(I_794, "down", ref _ic825[326]))) ? V.True : V.False)) is var _t838 && !Truthy(_t838) ? _t838 : GetLen(FL_800)))) {
if (!(Truthy(GetC(I_794, "fidAt", ref _ic825[327])))) {
SetC(I_794, "fidAt", Add(now_795, ((V)((Truthy(GetC(I_794, "hfid", ref _ic825[330])) ? (3200D + (ToNum(InvokeC(GV("Math", ref _ic825[328]), "random", ref _mc827[68])) * 3600D)) : (4200D + (ToNum(InvokeC(GV("Math", ref _ic825[329]), "random", ref _mc827[69])) * 4200D)))))), ref _ic825[331]);
} else {
if (Gt(now_795, GetC(I_794, "fidAt", ref _ic825[332]))) {
V f_839 = default;
SetC(I_794, "fidAt", ((V)(0D)), ref _ic825[333]);
f_839 = V.Undef;
do {
f_839 = GetIdx(FL_800, System.Math.Floor((ToNum(InvokeC(GV("Math", ref _ic825[334]), "random", ref _mc827[70])) * ToNum(GetLen(FL_800)))));
} while ((GtN(GetLen(FL_800), 1D) && SEq(f_839, GetC(I_794, "lastFid", ref _ic825[335]))));
SetC(I_794, "lastFid", f_839, ref _ic825[336]);
Call(setState_53, V.Undef, I_794, f_839, now_795, (true ? V.True : V.False));
st_798 = Call(SO_797, V.Undef, f_839);
t_799 = 0D;
}
}
} else {
if (!SEqS(GetC(GetC(I_794, "cur", ref _ic825[337]), "name", ref _ic825[338]), "idle")) {
SetC(I_794, "fidAt", ((V)(0D)), ref _ic825[339]);
}
}
if (Truthy(GetC(st_798, "emit", ref _ic825[340]))) {
double tl_840 = 0;
tl_840 = (Truthy(GetC(st_798, "loop", ref _ic825[342])) ? (t_799 % ToNum(GetC(st_798, "loop", ref _ic825[341]))) : t_799);
InvokeC(GetC(st_798, "emit", ref _ic825[345]), "forEach", ref _mc827[71], Fn((V _arrowThis849, int _argc841, V m_847, V i_848, V _a845, V _a846, V[] _rest842) => {
IC[] _ic850 = _ic;
if (((Ge(((V)(tl_840)), GetI(m_847, 0)) && Le(((V)(tl_840)), GetI(m_847, 1))) && Ge(((V)((ToNum(now_795) - ToNum((GetK(GetC(I_794, "emL", ref _ic850[343]), i_848) is var _t851 && Truthy(_t851) ? _t851 : ((V)(0D))))))), GetI(m_847, 2)))) {
SetK(GetC(I_794, "emL", ref _ic850[344]), i_848, now_795);
Call(emit_59, V.Undef, I_794, GetI(m_847, 3), GetI(m_847, 4), GetI(m_847, 5));
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(st_798, "ev", ref _ic825[346]))) {
double c_852 = 0;
double tl_853 = 0;
c_852 = (Truthy(GetC(st_798, "loop", ref _ic825[348])) ? System.Math.Floor((t_799 / ToNum(GetC(st_798, "loop", ref _ic825[347])))) : 0D);
tl_853 = (Truthy(GetC(st_798, "loop", ref _ic825[350])) ? (t_799 % ToNum(GetC(st_798, "loop", ref _ic825[349]))) : t_799);
if (!SEqN(GetC(I_794, "evC", ref _ic825[351]), c_852)) {
SetC(I_794, "evC", ((V)(c_852)), ref _ic825[352]);
SetC(I_794, "evF", NewObj(0).V, ref _ic825[353]);
}
InvokeC(GetC(st_798, "ev", ref _ic825[356]), "forEach", ref _mc827[72], Fn((V _arrowThis862, int _argc854, V e_860, V i_861, V _a858, V _a859, V[] _rest855) => {
IC[] _ic863 = _ic;
if ((Ge(((V)(tl_853)), GetI(e_860, 0)) && !(Truthy(GetK(GetC(I_794, "evF", ref _ic863[354]), i_861))))) {
SetK(GetC(I_794, "evF", ref _ic863[355]), i_861, ((V)(1D)));
Call(fire_54, V.Undef, I_794, e_860, now_795);
}
return default;
}, 2, "", true));
}
P_801 = Call(poseAt_51, V.Undef, GetC(GetC(I_794, "cur", ref _ic825[357]), "name", ref _ic825[358]), ((V)(t_799)), GetC(I_794, "key", ref _ic825[359]));
if (Truthy(GetC(I_794, "prev", ref _ic825[360]))) {
V w_864 = default;
w_864 = InvokeC(EZ_23, "io", ref _mc827[73], ((V)(H404(((ToNum(now_795) - ToNum(GetC(I_794, "bt0", ref _ic825[361]))) / ToNum(GetC(I_794, "bd", ref _ic825[362]))), 0D, 1D))));
if (GeN(w_864, 1D)) {
SetC(I_794, "prev", V.Null, ref _ic825[363]);
} else {
V Q_865 = default;
Q_865 = (GetC(GetC(I_794, "prev", ref _ic825[364]), "frozen", ref _ic825[365]) is var _t866 && Truthy(_t866) ? _t866 : Call(poseAt_51, V.Undef, GetC(GetC(I_794, "prev", ref _ic825[366]), "name", ref _ic825[367]), ((V)((ToNum(now_795) - ToNum(GetC(GetC(I_794, "prev", ref _ic825[368]), "t0", ref _ic825[369]))))), GetC(I_794, "key", ref _ic825[370])));
{
foreach (V _k867 in ForInKeys(P_801)) {
V k_868 = default;
k_868 = _k867;
if (SEqS(k_868, "spin")) {
double d_869 = 0;
d_869 = (ToNum(GetC(P_801, "spin", ref _ic825[371])) - ToNum(GetC(Q_865, "spin", ref _ic825[372])));
d_869 = ((((d_869 % 360D) + 540D) % 360D) - 180D);
SetC(P_801, "spin", Add(GetC(Q_865, "spin", ref _ic825[373]), ((V)((d_869 * ToNum(w_864))))), ref _ic825[374]);
} else {
SetK(P_801, k_868, Call(lerp_15, V.Undef, (GetK(Q_865, k_868).IsNullish ? GetK(P_801, k_868) : GetK(Q_865, k_868)), GetK(P_801, k_868), w_864));
}
}
}
}
}
if (Truthy(GetC(I_794, "ext", ref _ic825[375]))) {
{
foreach (V _k870 in ForInKeys(GetC(I_794, "ext", ref _ic825[376]))) {
V k_871 = default;
k_871 = _k870;
SetK(P_801, k_871, Add((GetK(P_801, k_871) is var _t872 && Truthy(_t872) ? _t872 : ((V)(0D))), GetK(GetC(I_794, "ext", ref _ic825[377]), k_871)));
}
}
}
SetC(I_794, "lastP", Object_assign(NewObj(0).V, P_801), ref _ic825[378]);
InvokeC(GetC(I_794, "flw", ref _ic825[380]), "step", ref _mc827[74], ((V)((Truthy(GetC(st_798, "look", ref _ic825[379])) ? 1D : 0D))), dt_796);
lw_802 = H404(ToNum(GetC(GetC(I_794, "flw", ref _ic825[381]), "v", ref _ic825[382])), 0D, 1D);
tx_803 = ((V)(0D));
ty_804 = ((V)(0D));
if (Truthy(GetC(I_794, "ptr", ref _ic825[383]))) {
tx_803 = GetC(GetC(I_794, "ptr", ref _ic825[384]), "x", ref _ic825[385]);
ty_804 = GetC(GetC(I_794, "ptr", ref _ic825[386]), "y", ref _ic825[387]);
} else {
if (Gt(now_795, GetC(I_794, "glAt", ref _ic825[388]))) {
V g_873 = default;
g_873 = (LtN(InvokeC(GV("Math", ref _ic825[391]), "random", ref _mc827[77]), 0.3) ? Arr(((V)(0D)), ((V)(0D))) : Arr(((V)((((ToNum(InvokeC(GV("Math", ref _ic825[389]), "random", ref _mc827[75])) * 2D) - 1D) * 0.9))), ((V)(((ToNum(InvokeC(GV("Math", ref _ic825[390]), "random", ref _mc827[76])) - 0.5) * 0.7)))));
if (((System.Math.Abs((ToNum(GetI(g_873, 0)) - ToNum(GetI(GetC(I_794, "gl", ref _ic825[392]), 0)))) > 0.9) && ((ToNum(now_795) - ToNum(GetC(I_794, "blinkT", ref _ic825[393]))) > 800D))) {
SetC(I_794, "blinkT", Add(now_795, ((V)(60D))), ref _ic825[394]);
SetC(I_794, "dbl", (false ? V.True : V.False), ref _ic825[395]);
}
SetC(I_794, "gl", g_873, ref _ic825[396]);
SetC(I_794, "glAt", Add(Add(now_795, ((V)(1400D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic825[397]), "random", ref _mc827[78])) * 2600D)))), ref _ic825[398]);
}
tx_803 = GetI(GetC(I_794, "gl", ref _ic825[399]), 0);
ty_804 = GetI(GetC(I_794, "gl", ref _ic825[400]), 1);
}
InvokeC(GetC(I_794, "fex", ref _ic825[401]), "step", ref _mc827[79], tx_803, dt_796);
InvokeC(GetC(I_794, "fey", ref _ic825[402]), "step", ref _mc827[80], ty_804, dt_796);
InvokeC(GetC(I_794, "fhx", ref _ic825[403]), "step", ref _mc827[81], tx_803, dt_796);
InvokeC(GetC(I_794, "fhy", ref _ic825[404]), "step", ref _mc827[82], ty_804, dt_796);
if (Truthy(InvokeC(HYAW_49, "has", ref _mc827[83], GetC(I_794, "key", ref _ic825[405])))) {
OpSetC(P_801, "hyaw", 0, ((V)(((ToNum(GetC(GetC(I_794, "fhx", ref _ic825[406]), "v", ref _ic825[407])) * 0.62) * lw_802))), ref _ic825[408]);
OpSetC(P_801, "turn", 0, ((V)(((ToNum(GetC(GetC(I_794, "fhx", ref _ic825[409]), "v", ref _ic825[410])) * 0.06) * lw_802))), ref _ic825[411]);
} else {
OpSetC(P_801, "turn", 0, ((V)(((ToNum(GetC(GetC(I_794, "fhx", ref _ic825[412]), "v", ref _ic825[413])) * 0.6) * lw_802))), ref _ic825[414]);
}
OpSetC(P_801, "lx", 0, ((V)((ToNum(GetC(GetC(I_794, "fex", ref _ic825[415]), "v", ref _ic825[416])) * lw_802))), ref _ic825[417]);
OpSetC(P_801, "ly", 0, ((V)((ToNum(GetC(GetC(I_794, "fey", ref _ic825[418]), "v", ref _ic825[419])) * lw_802))), ref _ic825[420]);
OpSetC(P_801, "pitch", 1, ((V)(((ToNum(GetC(GetC(I_794, "fhy", ref _ic825[421]), "v", ref _ic825[422])) * 0.35) * lw_802))), ref _ic825[423]);
OpSetC(P_801, "htilt", 0, ((V)(((ToNum(GetC(GetC(I_794, "fhx", ref _ic825[424]), "v", ref _ic825[425])) * 2.5) * lw_802))), ref _ic825[426]);
if (Gt(now_795, GetC(I_794, "blinkAt", ref _ic825[427]))) {
SetC(I_794, "blinkT", now_795, ref _ic825[428]);
SetC(I_794, "dbl", (LtN(InvokeC(GV("Math", ref _ic825[429]), "random", ref _mc827[84]), 0.2) ? V.True : V.False), ref _ic825[430]);
SetC(I_794, "blinkAt", Add(Add(now_795, ((V)(2200D))), ((V)((ToNum(InvokeC(GV("Math", ref _ic825[431]), "random", ref _mc827[85])) * 3200D)))), ref _ic825[432]);
}
if (!(Truthy(GetC(st_798, "noBlink", ref _ic825[433])))) {
V b_874 = default;
b_874 = Call(blinkC_66, V.Undef, ((V)((ToNum(now_795) - ToNum(GetC(I_794, "blinkT", ref _ic825[434]))))));
if (Truthy(GetC(I_794, "dbl", ref _ic825[435]))) {
b_874 = ((V)(Max(ToNum(b_874), ToNum(Call(blinkC_66, V.Undef, ((V)(((ToNum(now_795) - ToNum(GetC(I_794, "blinkT", ref _ic825[436]))) - 260D))))))));
}
SetC(P_801, "close", ((V)(Max(ToNum(GetC(P_801, "close", ref _ic825[437])), ToNum(b_874)))), ref _ic825[438]);
}
SetC(GetC(I_794, "fp", ref _ic825[440]), "w", ((V)((Truthy(GetC(I_794, "press", ref _ic825[439])) ? 14D : 28D))), ref _ic825[441]);
InvokeC(GetC(I_794, "fp", ref _ic825[443]), "step", ref _mc827[86], ((V)((Truthy(GetC(I_794, "press", ref _ic825[442])) ? 1D : 0D))), dt_796);
pv_805 = H404(ToNum(GetC(GetC(I_794, "fp", ref _ic825[444]), "v", ref _ic825[445])), 0D, 1.05);
ht_806 = (Truthy(GetC(I_794, "press", ref _ic825[447])) ? (ToNum(now_795) - ToNum(GetC(I_794, "pressT", ref _ic825[446]))) : 0D);
if ((pv_805 > 0.001)) {
V PR_875 = default;
OpSetC(P_801, "sq", 0, ((V)((pv_805 * (0.34 + (0.06 * H404((ht_806 / 2000D), 0D, 1D)))))), ref _ic825[448]);
SetC(P_801, "hap", ((V)(Max(ToNum(GetC(P_801, "hap", ref _ic825[449])), (pv_805 * 0.85)))), ref _ic825[450]);
OpSetC(P_801, "armL", 0, ((V)((pv_805 * 22D))), ref _ic825[451]);
OpSetC(P_801, "armR", 0, ((V)((pv_805 * 22D))), ref _ic825[452]);
OpSetC(P_801, "earL", 0, ((V)((pv_805 * 14D))), ref _ic825[453]);
OpSetC(P_801, "earR", 0, ((V)((pv_805 * 14D))), ref _ic825[454]);
SetC(P_801, "blush", ((V)(Max(ToNum(GetC(P_801, "blush", ref _ic825[455])), (pv_805 * H404(((ht_806 - 400D) / 900D), 0D, 1D))))), ref _ic825[456]);
if ((ht_806 > 1300D)) {
OpSetC(P_801, "x", 0, ((V)(((FdLibm.Sin((ToNum(now_795) / 24D)) * 0.22) * pv_805))), ref _ic825[457]);
}
PR_875 = (GetC(I_794, "key", ref _ic825[458]) is var _t876 && !Truthy(_t876) ? _t876 : GetK(PRESS_109, GetC(I_794, "key", ref _ic825[459])));
if (Truthy(PR_875)) {
{
foreach (V _k877 in ForInKeys(PR_875)) {
V k_878 = default;
k_878 = _k877;
OpSetK(P_801, k_878, 0, ((V)((pv_805 * ToNum(GetK(PR_875, k_878))))));
}
}
}
}
SetC(I_794, "dent", V.Null, ref _ic825[460]);
SetC(I_794, "shots", InvokeC(GetC(I_794, "shots", ref _ic825[471]), "filter", ref _mc827[87], Fn((V _arrowThis886, int _argc879, V s_885, V _a882, V _a883, V _a884, V[] _rest880) => {
IC[] _ic888 = _ic;
double u_887 = 0;
u_887 = (ToNum(now_795) - ToNum(GetC(s_885, "t0", ref _ic888[461])));
if (Gt(((V)(u_887)), GetC(GetC(s_885, "S", ref _ic888[462]), "dur", ref _ic888[463]))) {
return (false ? V.True : V.False);
}
{
foreach (V _k889 in ForInKeys(GetC(GetC(s_885, "S", ref _ic888[464]), "k", ref _ic888[465]))) {
V k_890 = default;
k_890 = _k889;
V v_891 = default;
v_891 = Call(kv_24, V.Undef, GetK(GetC(GetC(s_885, "S", ref _ic888[466]), "k", ref _ic888[467]), k_890), ((V)(u_887)));
if (SEqS(k_890, "dent")) {
SetC(I_794, "dent", Lit(ref _sh[11], _ln[11], GetC(s_885, "x", ref _ic888[468]), GetC(s_885, "y", ref _ic888[469]), v_891), ref _ic888[470]);
} else {
OpSetK(P_801, k_890, 0, v_891);
}
}
}
return (true ? V.True : V.False);
return default;
}, 1, "", true)), ref _ic825[472]);
if (Truthy(GetC(I_794, "spinTw", ref _ic825[473]))) {
double u_892 = 0;
u_892 = H404(((ToNum(now_795) - ToNum(GetC(GetC(I_794, "spinTw", ref _ic825[474]), "t0", ref _ic825[475]))) / ToNum(GetC(GetC(I_794, "spinTw", ref _ic825[476]), "d", ref _ic825[477]))), 0D, 1D);
SetC(I_794, "spinOff", Call(lerp_15, V.Undef, GetC(GetC(I_794, "spinTw", ref _ic825[482]), "from", ref _ic825[483]), GetC(GetC(I_794, "spinTw", ref _ic825[484]), "to", ref _ic825[485]), InvokeC(EZ_23, "bk", ref _mc827[89], ((V)(u_892)))), ref _ic825[486]);
if ((u_892 >= 1D)) {
SetC(I_794, "spinOff", ((V)((ToNum(GetC(GetC(I_794, "spinTw", ref _ic825[487]), "to", ref _ic825[488])) % 360D))), ref _ic825[489]);
SetC(I_794, "spinTw", V.Null, ref _ic825[490]);
}
}
OpSetC(P_801, "spin", 0, GetC(I_794, "spinOff", ref _ic825[491]), ref _ic825[492]);
InvokeC(GetC(I_794, "fs", ref _ic825[494]), "step", ref _mc827[90], GetC(P_801, "sq", ref _ic825[493]), dt_796);
SetC(I_794, "hs", ((V)(H404(((ToNum(GetC(GetC(I_794, "fs", ref _ic825[495]), "v", ref _ic825[496])) - ToNum(GetC(P_801, "sq", ref _ic825[497]))) * 0.55), (-0.12), 0.12))), ref _ic825[498]);
hx_807 = Add(Add(Add(GetC(P_801, "x", ref _ic825[499]), GetC(P_801, "lean", ref _ic825[500])), ((V)((ToNum(GetC(P_801, "tilt", ref _ic825[501])) * 0.9)))), ((V)((ToNum(GetC(P_801, "htilt", ref _ic825[502])) * 0.4))));
InvokeC(GetC(I_794, "fx", ref _ic825[503]), "step", ref _mc827[91], hx_807, dt_796);
ed_808 = H404((ToNum(GetC(GetC(I_794, "fx", ref _ic825[504]), "v", ref _ic825[505])) - ToNum(hx_807)), (-8D), 8D);
InvokeC(GetC(I_794, "fl", ref _ic825[507]), "step", ref _mc827[92], GetC(P_801, "lift", ref _ic825[506]), dt_796);
ld_809 = H404((ToNum(GetC(GetC(I_794, "fl", ref _ic825[508]), "v", ref _ic825[509])) - ToNum(GetC(P_801, "lift", ref _ic825[510]))), (-10D), 10D);
SetC(I_794, "ld", ((V)(ld_809)), ref _ic825[511]);
if (!GetC(I_794, "lastSpin", ref _ic825[512]).IsNullish) {
double dd_893 = 0;
dd_893 = (ToNum(GetC(P_801, "spin", ref _ic825[513])) - ToNum(GetC(I_794, "lastSpin", ref _ic825[514])));
if ((System.Math.Abs(dd_893) > 180D)) {
OpSetC(GetC(I_794, "fsp", ref _ic825[515]), "v", 0, ((V)((Round((dd_893 / 360D)) * 360D))), ref _ic825[516]);
}
}
SetC(I_794, "lastSpin", GetC(P_801, "spin", ref _ic825[517]), ref _ic825[518]);
InvokeC(GetC(I_794, "fsp", ref _ic825[520]), "step", ref _mc827[93], GetC(P_801, "spin", ref _ic825[519]), dt_796);
sd_810 = H404((ToNum(GetC(GetC(I_794, "fsp", ref _ic825[521]), "v", ref _ic825[522])) - ToNum(GetC(P_801, "spin", ref _ic825[523]))), (-40D), 40D);
if (Truthy(GetC(st_798, "whip", ref _ic825[524]))) {
V SB_894 = default;
SB_894 = GetC(I_794, "spb", ref _ic825[525]);
if (Truthy(SB_894)) {
SetC(GetC(SB_894, "f", ref _ic825[527]), "v", GetC(P_801, "spin", ref _ic825[526]), ref _ic825[528]);
SetC(GetC(SB_894, "f", ref _ic825[529]), "d", ((V)(0D)), ref _ic825[530]);
SetC(SB_894, "last", GetC(P_801, "spin", ref _ic825[531]), ref _ic825[532]);
SetC(GetC(SB_894, "w", ref _ic825[533]), "v", ((V)(0D)), ref _ic825[534]);
SetC(GetC(SB_894, "w", ref _ic825[535]), "d", ((V)(0D)), ref _ic825[536]);
SetC(GetC(SB_894, "wl", ref _ic825[537]), "v", ((V)(0D)), ref _ic825[538]);
SetC(GetC(SB_894, "wl", ref _ic825[539]), "d", ((V)(0D)), ref _ic825[540]);
}
SetC(I_794, "spTw", ((V)(0D)), ref _ic825[541]);
SetC(I_794, "spF", ((V)(0D)), ref _ic825[542]);
} else {
V SB_895 = default;
double dd_896 = 0;
double tw_897 = 0;
double om_898 = 0;
double f_899 = 0;
SB_895 = (GetC(I_794, "spb", ref _ic825[543]) is var _t900 && Truthy(_t900) ? _t900 : SetC(I_794, "spb", Lit(ref _sh[12], _ln[12], New(Fol_25, GetC(P_801, "spin", ref _ic825[544]), ((V)(7.5)), ((V)(0.42))), New(Fol_25, ((V)(0D)), ((V)(10D)), ((V)(0.75))), New(Fol_25, ((V)(0D)), ((V)(6D)), ((V)(0.55))), GetC(P_801, "spin", ref _ic825[545])), ref _ic825[546]));
dd_896 = (ToNum(GetC(P_801, "spin", ref _ic825[547])) - ToNum(GetC(SB_895, "last", ref _ic825[548])));
if ((System.Math.Abs(dd_896) > 180D)) {
double k_901 = 0;
k_901 = (Round((dd_896 / 360D)) * 360D);
OpSetC(GetC(SB_895, "f", ref _ic825[549]), "v", 0, ((V)(k_901)), ref _ic825[550]);
dd_896 = (dd_896 - k_901);
}
SetC(SB_895, "last", GetC(P_801, "spin", ref _ic825[551]), ref _ic825[552]);
InvokeC(GetC(SB_895, "f", ref _ic825[554]), "step", ref _mc827[94], GetC(P_801, "spin", ref _ic825[553]), dt_796);
tw_897 = H404((ToNum(GetC(GetC(SB_895, "f", ref _ic825[555]), "v", ref _ic825[556])) - ToNum(GetC(P_801, "spin", ref _ic825[557]))), (-40D), 40D);
om_898 = (GtN(dt_796, 0.002) ? (System.Math.Abs(dd_896) / ToNum(dt_796)) : 0D);
InvokeC(GetC(SB_895, "w", ref _ic825[558]), "step", ref _mc827[95], ((V)(H404((om_898 / 540D), 0D, 1D))), dt_796);
f_899 = H404(ToNum(GetC(GetC(SB_895, "w", ref _ic825[559]), "v", ref _ic825[560])), 0D, 1D);
InvokeC(GetC(SB_895, "wl", ref _ic825[561]), "step", ref _mc827[96], ((V)(f_899)), dt_796);
SetC(I_794, "spTw", ((V)(((tw_897 * 0.9) * D2R_11))), ref _ic825[562]);
SetC(I_794, "spF", ((V)(f_899)), ref _ic825[563]);
if (!(Truthy(GetC(I_794, "generic", ref _ic825[564])))) {
SetC(P_801, "twist", Add((GetC(P_801, "twist", ref _ic825[565]) is var _t902 && Truthy(_t902) ? _t902 : ((V)(0D))), ((V)(((tw_897 * 0.9) / 40D)))), ref _ic825[566]);
}
OpSetC(P_801, "sq", 0, ((V)((((-0.045) * f_899) + H404(((ToNum(GetC(GetC(SB_895, "wl", ref _ic825[567]), "v", ref _ic825[568])) - f_899) * 0.14), (-0.03), 0.05)))), ref _ic825[569]);
OpSetC(P_801, "lift", 0, ((V)((1.5 * f_899))), ref _ic825[570]);
OpSetC(P_801, "armL", 0, ((V)((18D * f_899))), ref _ic825[571]);
OpSetC(P_801, "armR", 0, ((V)((18D * f_899))), ref _ic825[572]);
}
SetC(I_794, "ed", ((V)(ed_808)), ref _ic825[573]);
OpSetC(P_801, "earL", 0, ((V)(H404((((-ed_808) * 2D) - (ld_809 * 1.3)), (-22D), 22D))), ref _ic825[574]);
OpSetC(P_801, "earR", 0, ((V)(H404(((ed_808 * 2D) - (ld_809 * 1.3)), (-22D), 22D))), ref _ic825[575]);
OpSetC(P_801, "wag", 0, ((V)(H404(((sd_810 * 0.5) - (ed_808 * 3D)), (-30D), 30D))), ref _ic825[576]);
if (Truthy(InvokeC(SOFT_50, "has", ref _mc827[97], GetC(I_794, "key", ref _ic825[577])))) {
V J_903 = default;
V g_904 = default;
V tx_905 = default;
V ty_906 = default;
V M_907 = default;
V lx_908 = default;
double yw_909 = 0;
double spd_910 = 0;
V sg_911 = default;
J_903 = (GetC(I_794, "jel", ref _ic825[578]) is var _t912 && Truthy(_t912) ? _t912 : SetC(I_794, "jel", Lit(ref _sh[13], _ln[13], New(Fol_25, ((V)(0D)), ((V)(7D)), ((V)(0.3))), New(Fol_25, ((V)(0D)), ((V)(8D)), ((V)(0.36)))), ref _ic825[579]));
g_904 = (GetC(st_798, "soft", ref _ic825[580]) is var _t913 && Truthy(_t913) ? _t913 : ((V)(1D)));
tx_905 = Add(Add(Add(Add(GetC(P_801, "x", ref _ic825[581]), ((V)((ToNum(GetC(P_801, "tilt", ref _ic825[582])) * 0.9)))), ((V)((ToNum(GetC(P_801, "turn", ref _ic825[583])) * 5D)))), ((V)((ToNum(GetC(P_801, "bend", ref _ic825[584])) * 0.3)))), GetC(P_801, "lean", ref _ic825[585]));
ty_906 = GetC(P_801, "lift", ref _ic825[586]);
OpSetC(P_801, "bend", 0, ((V)(H404((((ToNum(GetC(GetC(J_903, "x", ref _ic825[587]), "v", ref _ic825[588])) - ToNum(tx_905)) * 2.6) * ToNum(g_904)), (-16D), 16D))), ref _ic825[589]);
OpSetC(P_801, "sq", 0, ((V)(H404((((ToNum(GetC(GetC(J_903, "y", ref _ic825[590]), "v", ref _ic825[591])) - ToNum(ty_906)) * 0.008) * ToNum(g_904)), (-0.06), 0.06))), ref _ic825[592]);
M_907 = (GetC(I_794, "mot", ref _ic825[593]) is var _t914 && Truthy(_t914) ? _t914 : SetC(I_794, "mot", Lit(ref _sh[14], _ln[14], V.Null, ((V)(0D)), ((V)(0D)), New(Fol_25, ((V)(0D)), ((V)(15D)), ((V)(1D))), New(Fol_25, ((V)(0D)), ((V)(15D)), ((V)(1D)))), ref _ic825[594]));
lx_908 = Add(Add(Add(GetC(P_801, "x", ref _ic825[595]), ((V)((ToNum(GetC(P_801, "tilt", ref _ic825[596])) * 0.9)))), GetC(P_801, "lean", ref _ic825[597])), ((V)((ToNum(GetC(P_801, "bend", ref _ic825[598])) * 0.35))));
yw_909 = (ToNum(Add(Add(GetC(P_801, "turn", ref _ic825[599]), GetC(P_801, "hyaw", ref _ic825[600])), GetC(P_801, "twist", ref _ic825[601]))) * 40D);
if ((!GetC(M_907, "lx", ref _ic825[602]).IsNullish && GtN(dt_796, 0.002))) {
InvokeC(GetC(M_907, "vx", ref _ic825[605]), "step", ref _mc827[98], ((V)((((ToNum(lx_908) - ToNum(GetC(M_907, "lx", ref _ic825[603]))) / ToNum(dt_796)) + ((((yw_909 - ToNum(GetC(M_907, "yw", ref _ic825[604]))) * D2R_11) / ToNum(dt_796)) * 4D)))), dt_796);
InvokeC(GetC(M_907, "vy", ref _ic825[608]), "step", ref _mc827[99], ((V)((((-(ToNum(GetC(P_801, "lift", ref _ic825[606])) - ToNum(GetC(M_907, "ly", ref _ic825[607])))) / ToNum(dt_796)) * 0.45))), dt_796);
}
SetC(M_907, "lx", lx_908, ref _ic825[609]);
SetC(M_907, "ly", GetC(P_801, "lift", ref _ic825[610]), ref _ic825[611]);
SetC(M_907, "yw", ((V)(yw_909)), ref _ic825[612]);
spd_910 = Hypot(ToNum(GetC(GetC(M_907, "vx", ref _ic825[613]), "v", ref _ic825[614])), ToNum(GetC(GetC(M_907, "vy", ref _ic825[615]), "v", ref _ic825[616])));
sg_911 = (!GetC(st_798, "stretch", ref _ic825[618]).IsNullish ? GetC(st_798, "stretch", ref _ic825[617]) : ((V)(1D)));
SetC(I_794, "ms", ((spd_910 > 2D) ? Lit(ref _sh[15], _ln[15], ((V)(H404(((spd_910 * 0.0034) * ToNum(sg_911)), 0D, (0.26 * Max(1D, (ToNum(sg_911) * 0.8)))))), ((V)((ToNum(GetC(GetC(M_907, "vx", ref _ic825[619]), "v", ref _ic825[620])) / spd_910))), ((V)((ToNum(GetC(GetC(M_907, "vy", ref _ic825[621]), "v", ref _ic825[622])) / spd_910)))) : V.Null), ref _ic825[623]);
} else {
SetC(I_794, "ms", V.Null, ref _ic825[624]);
}
if (Truthy((GetC(P_801, "sk", ref _ic825[625]) is var _t915 && Truthy(_t915) ? _t915 : GetC(P_801, "dv", ref _ic825[626])))) {
OpSetC(P_801, "lift", 1, Add((GetC(P_801, "sk", ref _ic825[627]) is var _t916 && Truthy(_t916) ? _t916 : ((V)(0D))), ((V)((ToNum((GetC(P_801, "dv", ref _ic825[628]) is var _t917 && Truthy(_t917) ? _t917 : ((V)(0D)))) * 30D)))), ref _ic825[629]);
}
{
V lf_918 = default;
double tw_919 = 0;
double airB_920 = 0;
double air_921 = 0;
V jk_922 = default;
V jm_923 = default;
double nsT_924 = 0;
V nsv_925 = default;
lf_918 = (((V)(ToNum(GetC(P_801, "lift", ref _ic825[630])))) is var _t926 && Truthy(_t926) ? _t926 : ((V)(0D)));
tw_919 = ((((ToNum(Add((((V)(ToNum(GetC(P_801, "tilt", ref _ic825[631])))) is var _t927 && Truthy(_t927) ? _t927 : ((V)(0D))), ((V)(180D)))) % 360D) + 360D) % 360D) - 180D);
airB_920 = (H402(H404(((ToNum(lf_918) - 1.5) / 7D), 0D, 1D)) * (1D - H404(ToNum((((V)(ToNum(GetC(P_801, "sit", ref _ic825[632])))) is var _t928 && Truthy(_t928) ? _t928 : ((V)(0D)))), 0D, 1D)));
air_921 = (airB_920 * (1D - H402(((System.Math.Abs(tw_919) - 25D) / 20D))));
jk_922 = ((V)(JsStrBuf.Begin().V(GetC(GetC(I_794, "cur", ref _ic825[633]), "name", ref _ic825[634])).S("@").V((GetC(I_794, "key", ref _ic825[635]) is var _t929 && Truthy(_t929) ? _t929 : ((V)("")))).End()));
jm_923 = GetK(JUMPY_21, jk_922);
if (jm_923.IsNullish) {
double lo_930 = 0;
double hi_931 = 0;
double sd_932 = 0;
lo_930 = 1000000000D;
hi_931 = (-1000000000D);
sd_932 = Min(8000D, ToNum(((GetC(st_798, "dur", ref _ic825[636]) is var _t933 && Truthy(_t933) ? _t933 : GetC(st_798, "loop", ref _ic825[637])) is var _t934 && Truthy(_t934) ? _t934 : ((V)(3000D)))));
{
double u_935 = 0;
u_935 = 0D;
while (true) {
if (!((u_935 <= sd_932))) break;
V v_937 = default;
v_937 = (((V)(ToNum(GetC(Call(poseAt_51, V.Undef, GetC(GetC(I_794, "cur", ref _ic825[638]), "name", ref _ic825[639]), ((V)(u_935)), GetC(I_794, "key", ref _ic825[640])), "lift", ref _ic825[641])))) is var _t938 && Truthy(_t938) ? _t938 : ((V)(0D)));
lo_930 = Min(lo_930, ToNum(v_937));
hi_931 = Max(hi_931, ToNum(v_937));
u_935 = (u_935 + 50D);
}
}
jm_923 = SetK(JUMPY_21, jk_922, ((V)((hi_931 - lo_930))));
}
nsT_924 = Max((GeN(jm_923, 1.5) ? 1D : 0D), (H402(((ToNum(lf_918) - 0.3) / 1D)) * (1D - H404(ToNum((((V)(ToNum(GetC(P_801, "sit", ref _ic825[642])))) is var _t939 && Truthy(_t939) ? _t939 : ((V)(0D)))), 0D, 1D))));
nsv_925 = (GetC(I_794, "airNS", ref _ic825[643]) is var _t940 && Truthy(_t940) ? _t940 : ((V)(0D)));
SetC(I_794, "airNS", ((V)((Gt(((V)(nsT_924)), nsv_925) ? (GeN(jm_923, 1.5) ? nsT_924 : Min(nsT_924, ToNum(Add(nsv_925, ((V)((ToNum(dt_796) * 20D))))))) : Max(nsT_924, (ToNum(nsv_925) - (ToNum(dt_796) * 4D)))))), ref _ic825[644]);
SetC(I_794, "noStr", ((V)(((ARMX_20 < 0D) ? 1D : ((ARMX_20 > 0D) ? 0D : (Truthy(Call(noStrOf_19, V.Undef, GetC(GetC(I_794, "cur", ref _ic825[647]), "name", ref _ic825[648]))) ? Min(1D, ToNum(Add((GetC(I_794, "noStr", ref _ic825[645]) is var _t941 && Truthy(_t941) ? _t941 : ((V)(0D))), ((V)((ToNum(dt_796) * 8D)))))) : Max(0D, (ToNum((GetC(I_794, "noStr", ref _ic825[646]) is var _t942 && Truthy(_t942) ? _t942 : ((V)(0D)))) - (ToNum(dt_796) * 4D)))))))), ref _ic825[649]);
if (((air_921 > 0.002) && (System.Math.Abs(tw_919) > 0.3))) {
double T_943 = 0;
double a_944 = 0;
V hiR_945 = default;
V kH_946 = default;
V kL_947 = default;
V h0_948 = default;
V l0_949 = default;
double k_950 = 0;
double top_951 = 0;
T_943 = (H404((tw_919 / 9D), (-1.2), 1.2) * air_921);
a_944 = System.Math.Abs(T_943);
hiR_945 = ((T_943 < 0D) ? V.True : V.False);
kH_946 = ((V)((Truthy(hiR_945) ? "armR" : "armL")));
kL_947 = ((V)((Truthy(hiR_945) ? "armL" : "armR")));
h0_948 = (((V)(ToNum(GetK(P_801, kH_946)))) is var _t952 && Truthy(_t952) ? _t952 : ((V)(0D)));
l0_949 = (((V)(ToNum(GetK(P_801, kL_947)))) is var _t953 && Truthy(_t953) ? _t953 : ((V)(0D)));
k_950 = Min(1D, (a_944 * 1.25));
top_951 = ((!(Truthy(GetC(I_794, "generic", ref _ic825[650]))) && !(Truthy((GetC(I_794, "RG", ref _ic825[651]) is var _t954 && !Truthy(_t954) ? _t954 : GetC(GetC(I_794, "RG", ref _ic825[652]), "wing", ref _ic825[653]))))) ? 125D : 130D);
if (LtN(h0_948, top_951)) {
SetK(P_801, kH_946, Add(h0_948, ((V)(((top_951 - ToNum(h0_948)) * k_950)))));
}
SetK(P_801, kL_947, Add(l0_949, ((V)((8D * a_944)))));
SetK(P_801, ((V)((Truthy(hiR_945) ? "footR" : "footL"))), Add((((V)(ToNum(GetK(P_801, ((V)((Truthy(hiR_945) ? "footR" : "footL"))))))) is var _t955 && Truthy(_t955) ? _t955 : ((V)(0D))), ((V)((3.6 * a_944)))));
SetK(P_801, ((V)((Truthy(hiR_945) ? "footL" : "footR"))), Add((((V)(ToNum(GetK(P_801, ((V)((Truthy(hiR_945) ? "footL" : "footR"))))))) is var _t956 && Truthy(_t956) ? _t956 : ((V)(0D))), ((V)((0.6 * a_944)))));
}
}
SetC(I_794, "propZ", GetC(st_798, "propZ", ref _ic825[654]), ref _ic825[655]);
if (Truthy(GetC(I_794, "generic", ref _ic825[656]))) {
if (!(Truthy(GetC(I_794, "ready", ref _ic825[657])))) {
return default;
}
InvokeC(I_794, "render", ref _mc827[100], I_794, P_801, now_795);
} else {
Call(render_70, V.Undef, I_794, P_801, now_795);
}
if (Truthy(GetC(I_794, "olDirty", ref _ic825[658]))) {
Call(outline_102, V.Undef, I_794);
}
if (Truthy(GetC(I_794, "olEls", ref _ic825[659]))) {
Call(outlineTick_103, V.Undef, I_794);
}
tt_811 = (ToNum(now_795) - ToNum(GetC(GetC(I_794, "cur", ref _ic825[660]), "t0", ref _ic825[661])));
fx_812 = (GetC(st_798, "fx", ref _ic825[662]) is var _t957 && Truthy(_t957) ? _t957 : GetK(FX_69, GetC(GetC(I_794, "cur", ref _ic825[663]), "name", ref _ic825[664])));
pr_813 = (Truthy(GetC(st_798, "prop", ref _ic825[666])) ? InvokeC(st_798, "prop", ref _mc827[101], I_794, ((V)(tt_811))) : (Truthy(GetC(I_794, "propFn", ref _ic825[665])) ? InvokeC(I_794, "propFn", ref _mc827[102], I_794, now_795) : ((V)(""))));
if (Truthy((pr_813 is var _t958 && Truthy(_t958) ? _t958 : GetC(I_794, "propOn", ref _ic825[667])))) {
SetC(GetC(GetC(I_794, "pg", ref _ic825[668]), "prop", ref _ic825[669]), "innerHTML", pr_813, ref _ic825[670]);
SetC(I_794, "propOn", (!(!(Truthy(pr_813))) ? V.True : V.False), ref _ic825[671]);
}
SetC(GetC(I_794, "fxG", ref _ic825[672]), "innerHTML", Add(Add(Add(Add(Call(drawParts_60, V.Undef, I_794, dt_796), (Truthy(fx_812) ? Call(fx_812, V.Undef, I_794, ((V)(tt_811))) : ((V)("")))), Call(water_65, V.Undef, I_794, P_801, now_795)), Call(dustBath_64, V.Undef, I_794, P_801, now_795)), Call(whipFx_68, V.Undef, I_794, P_801)), ref _ic825[673]);
return default;
}, 3, "tick", false);
whipFx_68 = Fn((V _self959, int _argc960, V I_966, V P_967, V _a964, V _a965, V[] _rest961) => {
MC[] _mc979 = _mc;
IC[] _ic970 = _ic;
double s_968 = 0;
V R_969 = default;
if (_self959.IsNullish) _self959 = GlobalV;
s_968 = H404(ToNum((((V)(ToNum(GetC(P_967, "sblur", ref _ic970[674])))) is var _t971 && Truthy(_t971) ? _t971 : ((V)(0D)))), 0D, 1.5);
R_969 = (GetC(I_966, "root", ref _ic970[675]) is var _t972 && Truthy(_t972) ? _t972 : GetC(I_966, "art", ref _ic970[676]));
if (!(Truthy(R_969))) {
return ((V)(""));
}
if (((s_968 > 0.02) && !(Truthy(GetC(I_966, "mbW", ref _ic970[677]))))) {
V svg_973 = default;
V NS_974 = default;
V df_975 = default;
V f_976 = default;
V b_977 = default;
V W_978 = default;
svg_973 = GetC(R_969, "ownerSVGElement", ref _ic970[678]);
NS_974 = ((V)("http://www.w3.org/2000/svg"));
df_975 = (InvokeC(svg_973, "querySelector", ref _mc979[103], ((V)("defs"))) is var _t980 && Truthy(_t980) ? _t980 : InvokeC(svg_973, "insertBefore", ref _mc979[105], InvokeC(GV("document", ref _ic970[679]), "createElementNS", ref _mc979[104], NS_974, ((V)("defs"))), GetC(svg_973, "firstChild", ref _ic970[680])));
f_976 = InvokeC(GV("document", ref _ic970[681]), "createElementNS", ref _mc979[106], NS_974, ((V)("filter")));
b_977 = InvokeC(GV("document", ref _ic970[682]), "createElementNS", ref _mc979[107], NS_974, ((V)("feGaussianBlur")));
W_978 = InvokeC(GV("document", ref _ic970[683]), "createElementNS", ref _mc979[108], NS_974, ((V)("g")));
InvokeC(f_976, "setAttribute", ref _mc979[109], ((V)("id")), ((V)(JsStrBuf.Begin().S("mbl").V(GetC(I_966, "u", ref _ic970[684])).End())));
InvokeC(f_976, "setAttribute", ref _mc979[110], ((V)("x")), ((V)("-40%")));
InvokeC(f_976, "setAttribute", ref _mc979[111], ((V)("y")), ((V)("-10%")));
InvokeC(f_976, "setAttribute", ref _mc979[112], ((V)("width")), ((V)("180%")));
InvokeC(f_976, "setAttribute", ref _mc979[113], ((V)("height")), ((V)("120%")));
InvokeC(b_977, "setAttribute", ref _mc979[114], ((V)("in")), ((V)("SourceGraphic")));
InvokeC(b_977, "setAttribute", ref _mc979[115], ((V)("stdDeviation")), ((V)("0 0")));
InvokeC(f_976, "appendChild", ref _mc979[116], b_977);
InvokeC(df_975, "appendChild", ref _mc979[117], f_976);
InvokeC(GetC(R_969, "parentNode", ref _ic970[685]), "insertBefore", ref _mc979[118], W_978, R_969);
InvokeC(W_978, "appendChild", ref _mc979[119], R_969);
SetC(I_966, "mbW", W_978, ref _ic970[686]);
SetC(I_966, "mbF", b_977, ref _ic970[687]);
}
if (!(Truthy(GetC(I_966, "mbW", ref _ic970[688])))) {
return ((V)(""));
}
if ((s_968 <= 0.02)) {
if (Truthy(GetC(I_966, "mbOn", ref _ic970[689]))) {
InvokeC(GetC(I_966, "mbW", ref _ic970[690]), "removeAttribute", ref _mc979[120], ((V)("filter")));
SetC(I_966, "mbOn", (false ? V.True : V.False), ref _ic970[691]);
}
return ((V)(""));
}
InvokeC(GetC(I_966, "mbF", ref _ic970[692]), "setAttribute", ref _mc979[121], ((V)("stdDeviation")), ((V)(JsStrBuf.Begin().N(H408((s_968 * 3.4))).S(" 0").End())));
if (!(Truthy(GetC(I_966, "mbOn", ref _ic970[693])))) {
InvokeC(GetC(I_966, "mbW", ref _ic970[695]), "setAttribute", ref _mc979[122], ((V)("filter")), ((V)(JsStrBuf.Begin().S("url(#mbl").V(GetC(I_966, "u", ref _ic970[694])).S(")").End())));
SetC(I_966, "mbOn", (true ? V.True : V.False), ref _ic970[696]);
}
return ((V)(""));
return default;
}, 2, "whipFx", false);
render_70 = Fn((V _self981, int _argc982, V I_988, V P_989, V now_990, V _a987, V[] _rest983) => {
MC[] _mc1306 = _mc;
IC[] _ic1074 = _ic;
V D_991 = default;
V R_992 = default;
V E_993 = default;
V G_994 = default;
double Hh_995 = 0;
V HX_996 = default;
V HY_997 = default;
V HR_998 = default;
V SR_999 = default;
V HRY_1000 = default;
V SRY_1001 = default;
double KY_1002 = 0;
V NX_1003 = default;
V NY_1004 = default;
double yb_1005 = 0;
double yh_1006 = 0;
double ya_1007 = 0;
double cya_1008 = 0;
double sya_1009 = 0;
double ph_1010 = 0;
double cyb_1011 = 0;
double syb_1012 = 0;
double cyh_1013 = 0;
double syh_1014 = 0;
double cp_1015 = 0;
double sp_1016 = 0;
double bnd_1017 = 0;
double HN_1018 = 0;
V MS_1019 = default;
V MAx_1020 = default;
double MAy_1021 = 0;
double sq_1022 = 0;
double sy_1023 = 0;
double tr_1024 = 0;
double ct_1025 = 0;
double stt_1026 = 0;
V dn_1027 = default;
V glob_1028 = default;
V hs_1029 = default;
double hr_1030 = 0;
double chr_1031 = 0;
double shr_1032 = 0;
double hyo_1033 = 0;
V headT_1034 = default;
V sz_1035 = default;
V sph_1036 = default;
V sphZ_1037 = default;
V face_1038 = default;
V face0_1039 = default;
V wrapF_1040 = default;
V vis_1041 = default;
V zc_1042 = default;
double yw_1043 = 0;
double hY_1044 = 0;
double hw_1045 = 0;
double HP_1046 = 0;
V hugF_1047 = default;
V byw_1048 = default;
V bywZ_1049 = default;
V set_1050 = default;
double pf_1051 = 0;
V hF_1052 = default;
V skD_1053 = default;
double rd_1054 = 0;
double gr_1055 = 0;
V keys_1056 = default;
V MZ_1057 = default;
V NS0_1058 = default;
double sm_1059 = 0;
V decal_1060 = default;
V CK_1061 = default;
double ox_1062 = 0;
double oy_1063 = 0;
double ws_1064 = 0;
double h_1065 = 0;
double qz_1066 = 0;
double cr_1067 = 0;
double ty_1068 = 0;
double wk_1069 = 0;
V wFold_1070 = default;
double gl_1071 = 0;
V order_1072 = default;
V os_1073 = default;
if (_self981.IsNullish) _self981 = GlobalV;
D_991 = GetC(I_988, "D", ref _ic1074[697]);
R_992 = GetC(I_988, "RG", ref _ic1074[698]);
E_993 = GetC(I_988, "E", ref _ic1074[699]);
G_994 = GetC(D_991, "G", ref _ic1074[700]);
Hh_995 = (ToNum(G_994) - ToNum(GetC(D_991, "top", ref _ic1074[701])));
{ V _t1075 = GetC(D_991, "head", ref _ic1074[702]);
{ V _t1076 = ListOf(_t1075);
{ V _t1077 = GetIdx(_t1076, 0D);
HX_996 = _t1077; }
{ V _t1078 = GetIdx(_t1076, 1D);
HY_997 = _t1078; }
{ V _t1079 = GetIdx(_t1076, 2D);
HR_998 = _t1079; }
} }
SR_999 = Add(HR_998, ((V)(0.5)));
HRY_1000 = (GetI(GetC(D_991, "head", ref _ic1074[703]), 3) is var _t1080 && Truthy(_t1080) ? _t1080 : HR_998);
SRY_1001 = Add(HRY_1000, ((V)(0.5)));
KY_1002 = (ToNum(SRY_1001) / ToNum(SR_999));
{ V _t1081 = GetC(D_991, "neck", ref _ic1074[704]);
{ V _t1082 = ListOf(_t1081);
{ V _t1083 = GetIdx(_t1082, 0D);
NX_1003 = _t1083; }
{ V _t1084 = GetIdx(_t1082, 1D);
NY_1004 = _t1084; }
} }
yb_1005 = (ToNum(Add(GetC(P_989, "spin", ref _ic1074[705]), ((V)((ToNum(GetC(P_989, "turn", ref _ic1074[706])) * 40D))))) * D2R_11);
yh_1006 = (yb_1005 + ((ToNum(Add((GetC(P_989, "hyaw", ref _ic1074[707]) is var _t1085 && Truthy(_t1085) ? _t1085 : ((V)(0D))), (GetC(P_989, "twist", ref _ic1074[708]) is var _t1086 && Truthy(_t1086) ? _t1086 : ((V)(0D))))) * 40D) * D2R_11));
ya_1007 = (yb_1005 + (((ToNum((GetC(P_989, "twist", ref _ic1074[709]) is var _t1087 && Truthy(_t1087) ? _t1087 : ((V)(0D)))) * 24D) + (Truthy(GetC(D_991, "hideBody", ref _ic1074[711])) ? (ToNum((GetC(P_989, "hyaw", ref _ic1074[710]) is var _t1088 && Truthy(_t1088) ? _t1088 : ((V)(0D)))) * 40D) : 0D)) * D2R_11));
cya_1008 = FdLibm.Cos(ya_1007);
sya_1009 = FdLibm.Sin(ya_1007);
ph_1010 = ((ToNum(GetC(P_989, "pitch", ref _ic1074[712])) * 22D) * D2R_11);
cyb_1011 = FdLibm.Cos(yb_1005);
syb_1012 = FdLibm.Sin(yb_1005);
cyh_1013 = FdLibm.Cos(yh_1006);
syh_1014 = FdLibm.Sin(yh_1006);
cp_1015 = FdLibm.Cos(ph_1010);
sp_1016 = FdLibm.Sin(ph_1010);
bnd_1017 = (H404(ToNum((GetC(P_989, "bend", ref _ic1074[713]) is var _t1089 && Truthy(_t1089) ? _t1089 : ((V)(0D)))), (-32D), 32D) * D2R_11);
HN_1018 = Max(8D, ((ToNum(G_994) - ToNum(GetI(GetC(D_991, "neck", ref _ic1074[714]), 1))) + 2D));
MS_1019 = (Truthy((GetC(I_988, "ms", ref _ic1074[716]) is var _t1090 && !Truthy(_t1090) ? _t1090 : (GtN(GetC(GetC(I_988, "ms", ref _ic1074[717]), "s", ref _ic1074[718]), 0.004) ? V.True : V.False))) ? GetC(I_988, "ms", ref _ic1074[715]) : V.Null);
MAx_1020 = Add(((V)(50D)), GetC(P_989, "x", ref _ic1074[719]));
MAy_1021 = ((ToNum(G_994) - ToNum(GetC(P_989, "lift", ref _ic1074[720]))) - ((ToNum(G_994) - ToNum(GetI(GetC(D_991, "head", ref _ic1074[721]), 1))) * (1D - H404(ToNum(GetC(P_989, "sq", ref _ic1074[722])), (-0.25), 0.45))));
sq_1022 = H404(ToNum(GetC(P_989, "sq", ref _ic1074[723])), (-0.25), 0.45);
sy_1023 = (1D - sq_1022);
tr_1024 = (ToNum(GetC(P_989, "tilt", ref _ic1074[724])) * D2R_11);
ct_1025 = FdLibm.Cos(tr_1024);
stt_1026 = FdLibm.Sin(tr_1024);
dn_1027 = (Truthy((GetC(I_988, "dent", ref _ic1074[726]) is var _t1091 && !Truthy(_t1091) ? _t1091 : (GtN(GetC(GetC(I_988, "dent", ref _ic1074[727]), "a", ref _ic1074[728]), 0.01) ? V.True : V.False))) ? GetC(I_988, "dent", ref _ic1074[725]) : V.Null);
glob_1028 = FnTup((V _arrowThis1100, int _argc1092, V x_1098, V y_1099, V _a1096, V _a1097, V[] _rest1093) => {
IC[] _ic1112 = _ic;
double u_1101 = 0;
double kx_1102 = 0;
double X0_1103 = 0;
double h_1104 = 0;
double X_1105 = 0;
double Y_1106 = 0;
V gx_1107 = default;
double gy_1108 = 0;
if (Truthy(dn_1027)) {
double ddx_1109 = 0;
double ddy_1110 = 0;
double g_1111 = 0;
ddx_1109 = (ToNum(x_1098) - ToNum(GetC(dn_1027, "x", ref _ic1112[729])));
ddy_1110 = (ToNum(y_1099) - ToNum(GetC(dn_1027, "y", ref _ic1112[730])));
g_1111 = FdLibm.Exp(((-((ddx_1109 * ddx_1109) + (ddy_1110 * ddy_1110))) / 90D));
if ((g_1111 > 0.01)) {
double vx_1113 = 0;
double vy_1114 = 0;
V L_1115 = default;
vx_1113 = (50D - ToNum(GetC(dn_1027, "x", ref _ic1112[731])));
vy_1114 = (60D - ToNum(GetC(dn_1027, "y", ref _ic1112[732])));
L_1115 = (((V)(Hypot(vx_1113, vy_1114))) is var _t1116 && Truthy(_t1116) ? _t1116 : ((V)(1D)));
x_1098 = Add(x_1098, ((V)(((((vx_1113 / ToNum(L_1115)) * ToNum(GetC(dn_1027, "a", ref _ic1112[733]))) * 4.5) * g_1111))));
y_1099 = Add(y_1099, ((V)(((((vy_1114 / ToNum(L_1115)) * ToNum(GetC(dn_1027, "a", ref _ic1112[734]))) * 4.5) * g_1111))));
}
}
u_1101 = H404(((ToNum(G_994) - ToNum(y_1099)) / Hh_995), 0D, 1D);
kx_1102 = (1D + (sq_1022 * (0.45 + (((0.6 * 4D) * u_1101) * (1D - u_1101)))));
X0_1103 = (((ToNum(x_1098) - 50D) * kx_1102) + (ToNum(GetC(P_989, "lean", ref _ic1112[735])) * Pow(u_1101, 1.5)));
h_1104 = ((ToNum(G_994) - ToNum(y_1099)) * sy_1023);
X_1105 = X0_1103;
Y_1106 = (-h_1104);
if (NumTruthy(bnd_1017)) {
double hn_1117 = 0;
double c_1118 = 0;
hn_1117 = (HN_1018 * sy_1023);
c_1118 = (bnd_1017 / hn_1117);
if ((h_1104 <= hn_1117)) {
double a_1119 = 0;
a_1119 = (c_1118 * h_1104);
X_1105 = (((1D - FdLibm.Cos(a_1119)) / c_1118) + (X0_1103 * FdLibm.Cos(a_1119)));
Y_1106 = (-((FdLibm.Sin(a_1119) / c_1118) - (X0_1103 * FdLibm.Sin(a_1119))));
} else {
double dh_1120 = 0;
double cb_1121 = 0;
double sb_1122 = 0;
dh_1120 = (h_1104 - hn_1117);
cb_1121 = FdLibm.Cos(bnd_1017);
sb_1122 = FdLibm.Sin(bnd_1017);
X_1105 = ((((1D - cb_1121) / c_1118) + (X0_1103 * cb_1121)) + (dh_1120 * sb_1122));
Y_1106 = (-(((sb_1122 / c_1118) - (X0_1103 * sb_1122)) + (dh_1120 * cb_1121)));
}
}
gx_1107 = Add(((V)(((50D + (X_1105 * ct_1025)) - (Y_1106 * stt_1026)))), GetC(P_989, "x", ref _ic1112[736]));
gy_1108 = (ToNum(Add(Add(G_994, ((V)((X_1105 * stt_1026)))), ((V)((Y_1106 * ct_1025))))) - ToNum(GetC(P_989, "lift", ref _ic1112[737])));
if (Truthy(MS_1019)) {
double w_1123 = 0;
double k_1124 = 0;
double dx_1125 = 0;
double dy_1126 = 0;
double al_1127 = 0;
double pe_1128 = 0;
w_1123 = H402((u_1101 * 1.5));
k_1124 = (1D + (ToNum(GetC(MS_1019, "s", ref _ic1112[738])) * w_1123));
dx_1125 = (ToNum(gx_1107) - ToNum(MAx_1020));
dy_1126 = (gy_1108 - MAy_1021);
al_1127 = (((dx_1125 * ToNum(GetC(MS_1019, "c", ref _ic1112[739]))) + (dy_1126 * ToNum(GetC(MS_1019, "n", ref _ic1112[740])))) * k_1124);
pe_1128 = ((((-dx_1125) * ToNum(GetC(MS_1019, "n", ref _ic1112[741]))) + (dy_1126 * ToNum(GetC(MS_1019, "c", ref _ic1112[742])))) / k_1124);
gx_1107 = ((V)((ToNum(Add(MAx_1020, ((V)((al_1127 * ToNum(GetC(MS_1019, "c", ref _ic1112[743]))))))) - (pe_1128 * ToNum(GetC(MS_1019, "n", ref _ic1112[744]))))));
gy_1108 = ((MAy_1021 + (al_1127 * ToNum(GetC(MS_1019, "n", ref _ic1112[745])))) + (pe_1128 * ToNum(GetC(MS_1019, "c", ref _ic1112[746]))));
}
return new Tup(gx_1107, ((V)(gy_1108)));
return default;
}, 2, "", true);
hs_1029 = GetC(I_988, "hs", ref _ic1074[747]);
hr_1030 = (ToNum(GetC(P_989, "htilt", ref _ic1074[748])) * D2R_11);
chr_1031 = FdLibm.Cos(hr_1030);
shr_1032 = FdLibm.Sin(hr_1030);
hyo_1033 = ((-ToNum(GetC(P_989, "pitch", ref _ic1074[749]))) * 1.1);
headT_1034 = FnTup((V _arrowThis1137, int _argc1129, V x_1135, V y_1136, V _a1133, V _a1134, V[] _rest1130) => {
double dx_1138 = 0;
double dy_1139 = 0;
x_1135 = ((V)((50D + ((ToNum(x_1135) - 50D) * (1D + (ToNum(hs_1029) * 0.6))))));
y_1136 = ((V)(((ToNum(NY_1004) - ((ToNum(NY_1004) - ToNum(y_1136)) * (1D - ToNum(hs_1029)))) + hyo_1033)));
dx_1138 = (ToNum(x_1135) - ToNum(NX_1003));
dy_1139 = (ToNum(y_1136) - ToNum(NY_1004));
return CallT(glob_1028, V.Undef, ((V)((ToNum(Add(NX_1003, ((V)((dx_1138 * chr_1031))))) - (dy_1139 * shr_1032)))), Add(Add(NY_1004, ((V)((dx_1138 * shr_1032)))), ((V)((dy_1139 * chr_1031)))));
return default;
}, 2, "", true);
sz_1035 = Fn((V _arrowThis1149, int _argc1140, V dx_1146, V dy_1147, V zm_1148, V _a1145, V[] _rest1141) => {
double q_1150 = 0;
double z_1151 = 0;
if (string.Equals(Typeof(zm_1148), "number")) {
return zm_1148;
}
q_1150 = ((1D - ((ToNum(dx_1146) / ToNum(SR_999)) * (ToNum(dx_1146) / ToNum(SR_999)))) - ((ToNum(dy_1147) / ToNum(SRY_1001)) * (ToNum(dy_1147) / ToNum(SRY_1001))));
z_1151 = ((q_1150 > 0D) ? (ToNum(SR_999) * System.Math.Sqrt(q_1150)) : 0D);
return ((V)((SEqS(zm_1148, "b") ? (-z_1151) : z_1151)));
return default;
}, 3, "", true);
sph_1036 = FnTup((V _arrowThis1161, int _argc1152, V x_1158, V y_1159, V zm_1160, V _a1157, V[] _rest1153) => {
double dx_1162 = 0;
double dy_1163 = 0;
V z_1164 = default;
double x1_1165 = 0;
double z1_1166 = 0;
double X_1167 = 0;
double Y_1168 = 0;
dx_1162 = (ToNum(x_1158) - ToNum(HX_996));
dy_1163 = (ToNum(y_1159) - ToNum(HY_997));
z_1164 = Call(sz_1035, V.Undef, ((V)(dx_1162)), ((V)(dy_1163)), zm_1160);
x1_1165 = ((dx_1162 * cyh_1013) + (ToNum(z_1164) * syh_1014));
z1_1166 = (((-dx_1162) * syh_1014) + (ToNum(z_1164) * cyh_1013));
X_1167 = x1_1165;
Y_1168 = ((dy_1163 * cp_1015) - ((z1_1166 * sp_1016) * KY_1002));
if ((SEq(zm_1160, V.Undef) && ((((dy_1163 * sp_1016) / KY_1002) + (z1_1166 * cp_1015)) < 0D))) {
V nr_1169 = default;
nr_1169 = (((V)(Hypot((X_1167 / ToNum(SR_999)), (Y_1168 / ToNum(SRY_1001))))) is var _t1170 && Truthy(_t1170) ? _t1170 : ((V)(1D)));
X_1167 = (X_1167 / ToNum(nr_1169));
Y_1168 = (Y_1168 / ToNum(nr_1169));
}
return CallT(headT_1034, V.Undef, Add(HX_996, ((V)(X_1167))), Add(HY_997, ((V)(Y_1168))));
return default;
}, 3, "", true);
sphZ_1037 = Fn((V _arrowThis1180, int _argc1171, V x_1177, V y_1178, V zm_1179, V _a1176, V[] _rest1172) => {
double dx_1181 = 0;
double dy_1182 = 0;
V z_1183 = default;
double z1_1184 = 0;
dx_1181 = (ToNum(x_1177) - ToNum(HX_996));
dy_1182 = (ToNum(y_1178) - ToNum(HY_997));
z_1183 = Call(sz_1035, V.Undef, ((V)(dx_1181)), ((V)(dy_1182)), zm_1179);
z1_1184 = (((-dx_1181) * syh_1014) + (ToNum(z_1183) * cyh_1013));
return ((V)((((dy_1182 * sp_1016) / KY_1002) + (z1_1184 * cp_1015))));
return default;
}, 3, "", true);
face_1038 = FnTup((V _arrowThis1193, int _argc1185, V x_1191, V y_1192, V _a1189, V _a1190, V[] _rest1186) => {
return CallT(sph_1036, V.Undef, x_1191, y_1192);
}, 2, "", true);
face0_1039 = face_1038;
wrapF_1040 = FnTup((V _arrowThis1202, int _argc1194, V x_1200, V y_1201, V _a1198, V _a1199, V[] _rest1195) => {
double dx_1203 = 0;
double dy_1204 = 0;
double q_1205 = 0;
double w_1206 = 0;
Tup a_1207 = default;
Tup b_1208 = default;
dx_1203 = (ToNum(x_1200) - ToNum(HX_996));
dy_1204 = (ToNum(y_1201) - ToNum(HY_997));
q_1205 = ((1D - ((dx_1203 / ToNum(SR_999)) * (dx_1203 / ToNum(SR_999)))) - ((dy_1204 / ToNum(SRY_1001)) * (dy_1204 / ToNum(SRY_1001))));
w_1206 = H402(((q_1205 - 0.04) / 0.32));
if ((w_1206 >= 1D)) {
return CallT(sph_1036, V.Undef, x_1200, y_1201);
}
a_1207 = CallT(sph_1036, V.Undef, x_1200, y_1201);
b_1208 = CallT(headT_1034, V.Undef, x_1200, y_1201);
return new Tup(Add(b_1208.Get(0), ((V)(((ToNum(a_1207.Get(0)) - ToNum(b_1208.Get(0))) * w_1206)))), Add(b_1208.Get(1), ((V)(((ToNum(a_1207.Get(1)) - ToNum(b_1208.Get(1))) * w_1206)))));
return default;
}, 2, "", true);
vis_1041 = Fn((V _arrowThis1216, int _argc1209, V z_1215, V _a1212, V _a1213, V _a1214, V[] _rest1210) => {
return ((V)(H402(((ToNum(z_1215) - 1.5) / 6D))));
}, 1, "", true);
zc_1042 = Fn((V _arrowThis1226, int _argc1217, V x_1223, V y_1224, V zm_1225, V _a1222, V[] _rest1218) => {
return ((V)(H1227(ToNum(Call(sphZ_1037, V.Undef, x_1223, y_1224, zm_1225)))));
}, 3, "", true);
yw_1043 = (((((yh_1006 / D2R_11) % 360D) + 540D) % 360D) - 180D);
hY_1044 = (H404(yw_1043, (-85D), 85D) * D2R_11);
hw_1045 = (1D - H402(((System.Math.Abs(yw_1043) - 45D) / 40D)));
HP_1046 = (System.Math.PI / 2D);
hugF_1047 = FnTup((V _arrowThis1236, int _argc1228, V x_1234, V y_1235, V _a1232, V _a1233, V[] _rest1229) => {
double dx_1237 = 0;
double dy_1238 = 0;
V z_1239 = default;
double r_1240 = 0;
double th_1241 = 0;
double t2_1242 = 0;
double z1_1243 = 0;
V b_1244 = default;
Tup a_1245 = default;
dx_1237 = (ToNum(x_1234) - ToNum(HX_996));
dy_1238 = (ToNum(y_1235) - ToNum(HY_997));
z_1239 = Call(sz_1035, V.Undef, ((V)(dx_1237)), ((V)(dy_1238)));
r_1240 = Hypot(dx_1237, ToNum(z_1239));
th_1241 = FdLibm.Atan2(dx_1237, ToNum(z_1239));
t2_1242 = ((th_1241 < 0D) ? ((-HP_1046) + (((th_1241 + HP_1046) * (HP_1046 + hY_1044)) / HP_1046)) : (hY_1044 + ((th_1241 * (HP_1046 - hY_1044)) / HP_1046)));
z1_1243 = (r_1240 * FdLibm.Cos(t2_1242));
b_1244 = Call(headT_1034, V.Undef, Add(HX_996, ((V)((r_1240 * FdLibm.Sin(t2_1242))))), ((V)((ToNum(Add(HY_997, ((V)((dy_1238 * cp_1015))))) - ((z1_1243 * sp_1016) * KY_1002)))));
if ((hw_1045 >= 1D)) {
return Tup.Of(b_1244);
}
a_1245 = CallT(wrapF_1040, V.Undef, x_1234, y_1235);
return new Tup(Add(a_1245.Get(0), ((V)(((ToNum(GetI(b_1244, 0)) - ToNum(a_1245.Get(0))) * hw_1045)))), Add(a_1245.Get(1), ((V)(((ToNum(GetI(b_1244, 1)) - ToNum(a_1245.Get(1))) * hw_1045)))));
return default;
}, 2, "", true);
byw_1048 = FnTup((V _arrowThis1255, int _argc1246, V x_1252, V y_1253, V z_1254, V _a1251, V[] _rest1247) => {
return CallT(glob_1028, V.Undef, ((V)(((50D + ((ToNum(x_1252) - 50D) * cyb_1011)) + (ToNum(z_1254) * syb_1012)))), y_1253);
}, 3, "", true);
bywZ_1049 = Fn((V _arrowThis1264, int _argc1256, V x_1262, V z_1263, V _a1260, V _a1261, V[] _rest1257) => {
return ((V)((((-(ToNum(x_1262) - 50D)) * syb_1012) + (ToNum(z_1263) * cyb_1011))));
}, 2, "", true);
set_1050 = Fn((V _arrowThis1274, int _argc1265, V e_1271, V a_1272, V v_1273, V _a1270, V[] _rest1266) => {
MC[] _mc1275 = _mc;
return InvokeC(e_1271, "setAttribute", ref _mc1275[123], a_1272, v_1273);
}, 3, "", true);
if (Truthy(GetC(D_991, "body3", ref _ic1074[750]))) {
V B3_1276 = default;
V bx_1277 = default;
V by_1278 = default;
V bz_1279 = default;
V brx_1280 = default;
V bry_1281 = default;
V brz_1282 = default;
double t3_1283 = 0;
double c3_1284 = 0;
double s3_1285 = 0;
B3_1276 = GetC(D_991, "body3", ref _ic1074[751]);
{ V _t1286 = GetC(B3_1276, "c", ref _ic1074[752]);
{ V _t1287 = ListOf(_t1286);
{ V _t1288 = GetIdx(_t1287, 0D);
bx_1277 = _t1288; }
{ V _t1289 = GetIdx(_t1287, 1D);
by_1278 = _t1289; }
{ V _t1290 = GetIdx(_t1287, 2D);
bz_1279 = _t1290; }
} }
{ V _t1291 = GetC(B3_1276, "r", ref _ic1074[753]);
{ V _t1292 = ListOf(_t1291);
{ V _t1293 = GetIdx(_t1292, 0D);
brx_1280 = _t1293; }
{ V _t1294 = GetIdx(_t1292, 1D);
bry_1281 = _t1294; }
{ V _t1295 = GetIdx(_t1292, 2D);
brz_1282 = _t1295; }
} }
t3_1283 = (ToNum((GetC(B3_1276, "tilt", ref _ic1074[754]) is var _t1296 && Truthy(_t1296) ? _t1296 : ((V)(0D)))) * D2R_11);
c3_1284 = FdLibm.Cos(t3_1283);
s3_1285 = FdLibm.Sin(t3_1283);
Call(set_1050, V.Undef, GetC(E_993, "body", ref _ic1074[755]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + ((ToNum(bx_1277) - 50D) * cyb_1011)) + (ToNum(bz_1279) * syb_1012)))), by_1278, Arr(Arr(((V)((ToNum(brx_1280) * cyb_1011))), ((V)(0D))), Arr(((V)(((ToNum(bry_1281) * s3_1285) * syb_1012))), ((V)((ToNum(bry_1281) * c3_1284)))), Arr(((V)(((ToNum(brz_1282) * c3_1284) * syb_1012))), ((V)(((-ToNum(brz_1282)) * s3_1285)))))), glob_1028));
} else {
if (Truthy(GetC(I_988, "furB", ref _ic1074[756]))) {
Call(set_1050, V.Undef, GetC(E_993, "body", ref _ic1074[757]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(furPts_31, V.Undef, GetC(I_988, "furB", ref _ic1074[758]), ((V)(yb_1005))), "map", ref _mc1306[124], Fn((V _arrowThis1304, int _argc1297, V p_1303, V _a1300, V _a1301, V _a1302, V[] _rest1298) => {
Tup q_1305 = default;
q_1305 = CallT(glob_1028, V.Undef, GetI(p_1303, 0), GetI(p_1303, 1));
return ((V)(JsStrBuf.Begin().N(H408(ToNum(q_1305.Get(0)))).S(" ").N(H408(ToNum(q_1305.Get(1)))).End()));
return default;
}, 1, "", true)), "join", ref _mc1306[125], ((V)("L")))).S("Z").End())));
} else {
Call(set_1050, V.Undef, GetC(E_993, "body", ref _ic1074[759]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "body", ref _ic1074[760]), glob_1028));
}
}
if (Truthy(GetC(E_993, "lumps", ref _ic1074[761]))) {
double dB_1307 = 0;
dB_1307 = (ToNum((Truthy(GetC(D_991, "body3", ref _ic1074[764])) ? GetI(GetC(GetC(D_991, "body3", ref _ic1074[762]), "c", ref _ic1074[763]), 2) : ((V)(0D)))) * cyb_1011);
InvokeC(GetC(D_991, "lumps", ref _ic1074[774]), "forEach", ref _mc1306[127], Fn((V _arrowThis1316, int _argc1308, V L_1314, V i_1315, V _a1312, V _a1313, V[] _rest1309) => {
MC[] _mc1336 = _mc;
IC[] _ic1326 = _ic;
V lx_1317 = default;
V ly_1318 = default;
V lz_1319 = default;
V lrx_1320 = default;
V lry_1321 = default;
V lrz_1322 = default;
V el_1323 = default;
V fr_1324 = default;
{ V _t1325 = GetC(L_1314, "c", ref _ic1326[765]);
{ V _t1327 = ListOf(_t1325);
{ V _t1328 = GetIdx(_t1327, 0D);
lx_1317 = _t1328; }
{ V _t1329 = GetIdx(_t1327, 1D);
ly_1318 = _t1329; }
{ V _t1330 = GetIdx(_t1327, 2D);
lz_1319 = _t1330; }
} }
{ V _t1331 = GetC(L_1314, "r", ref _ic1326[766]);
{ V _t1332 = ListOf(_t1331);
{ V _t1333 = GetIdx(_t1332, 0D);
lrx_1320 = _t1333; }
{ V _t1334 = GetIdx(_t1332, 1D);
lry_1321 = _t1334; }
{ V _t1335 = GetIdx(_t1332, 2D);
lrz_1322 = _t1335; }
} }
el_1323 = GetK(GetC(E_993, "lumps", ref _ic1326[767]), i_1315);
fr_1324 = (((((-(ToNum(lx_1317) - 50D)) * syb_1012) + (ToNum(lz_1319) * cyb_1011)) > dB_1307) ? V.True : V.False);
Call(set_1050, V.Undef, el_1323, ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + ((ToNum(lx_1317) - 50D) * cyb_1011)) + (ToNum(lz_1319) * syb_1012)))), ly_1318, Arr(Arr(((V)((ToNum(lrx_1320) * cyb_1011))), ((V)(0D))), Arr(((V)(0D)), lry_1321), Arr(((V)((ToNum(lrz_1322) * syb_1012))), ((V)(0D))))), glob_1028));
if (!SEq(fr_1324, GetC(el_1323, "__fr", ref _ic1326[768]))) {
SetC(el_1323, "__fr", fr_1324, ref _ic1326[769]);
InvokeC(GetC(el_1323, "parentNode", ref _ic1326[773]), "insertBefore", ref _mc1336[126], el_1323, (Truthy(fr_1324) ? GetC(GetC(E_993, "body", ref _ic1326[770]), "nextSibling", ref _ic1326[771]) : GetC(E_993, "body", ref _ic1326[772])));
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(E_993, "neck3", ref _ic1074[775]))) {
V N3_1337 = default;
V nx_1338 = default;
V ny_1339 = default;
V nz_1340 = default;
V nrx_1341 = default;
V nry_1342 = default;
V nrz_1343 = default;
N3_1337 = GetC(D_991, "neck3", ref _ic1074[776]);
{ V _t1344 = GetC(N3_1337, "c", ref _ic1074[777]);
{ V _t1345 = ListOf(_t1344);
{ V _t1346 = GetIdx(_t1345, 0D);
nx_1338 = _t1346; }
{ V _t1347 = GetIdx(_t1345, 1D);
ny_1339 = _t1347; }
{ V _t1348 = GetIdx(_t1345, 2D);
nz_1340 = _t1348; }
} }
{ V _t1349 = GetC(N3_1337, "r", ref _ic1074[778]);
{ V _t1350 = ListOf(_t1349);
{ V _t1351 = GetIdx(_t1350, 0D);
nrx_1341 = _t1351; }
{ V _t1352 = GetIdx(_t1350, 1D);
nry_1342 = _t1352; }
{ V _t1353 = GetIdx(_t1350, 2D);
nrz_1343 = _t1353; }
} }
Call(set_1050, V.Undef, GetC(E_993, "neck3", ref _ic1074[779]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + ((ToNum(nx_1338) - 50D) * cyb_1011)) + (ToNum(nz_1340) * syb_1012)))), ny_1339, Arr(Arr(((V)((ToNum(nrx_1341) * cyb_1011))), ((V)(0D))), Arr(((V)(0D)), nry_1342), Arr(((V)((ToNum(nrz_1343) * syb_1012))), ((V)(0D))))), glob_1028));
}
pf_1051 = H404(ToNum(GetC(P_989, "puff", ref _ic1074[780])), (-0.5), 1.2);
hF_1052 = (NumTruthy(pf_1051) ? FnTup((V _arrowThis1362, int _argc1354, V x_1360, V y_1361, V _a1358, V _a1359, V[] _rest1355) => {
double dy_1363 = 0;
double g_1364 = 0;
dy_1363 = (ToNum(y_1361) - 58D);
g_1364 = FdLibm.Exp((((-dy_1363) * dy_1363) / 80D));
return CallT(headT_1034, V.Undef, Add(x_1360, ((V)((((((LtN(x_1360, 50D) ? (-1D) : 1D) * pf_1051) * 3.2) * g_1364) * H404((System.Math.Abs((ToNum(x_1360) - 50D)) / 20D), 0D, 1D))))), y_1361);
return default;
}, 2, "", true) : headT_1034);
skD_1053 = (Truthy(GetC(I_988, "furH", ref _ic1074[783])) ? ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Call(furPts_31, V.Undef, GetC(I_988, "furH", ref _ic1074[781]), ((V)(yh_1006))), "map", ref _mc1306[128], Fn((V _arrowThis1372, int _argc1365, V p_1371, V _a1368, V _a1369, V _a1370, V[] _rest1366) => {
Tup q_1373 = default;
q_1373 = CallT(hF_1052, V.Undef, GetI(p_1371, 0), GetI(p_1371, 1));
return ((V)(JsStrBuf.Begin().N(H408(ToNum(q_1373.Get(0)))).S(" ").N(H408(ToNum(q_1373.Get(1)))).End()));
return default;
}, 1, "", true)), "join", ref _mc1306[129], ((V)("L")))).S("Z").End())) : Call(toD_32, V.Undef, GetC(R_992, "skull", ref _ic1074[782]), hF_1052));
Call(set_1050, V.Undef, GetC(E_993, "skull", ref _ic1074[784]), ((V)("d")), skD_1053);
Call(set_1050, V.Undef, GetC(E_993, "clip", ref _ic1074[785]), ((V)("d")), skD_1053);
rd_1054 = H404(ToNum(GetC(P_989, "red", ref _ic1074[786])), 0D, 1D);
gr_1055 = H404(ToNum(GetC(P_989, "green", ref _ic1074[787])), 0D, 1D);
Call(set_1050, V.Undef, GetC(E_993, "tintR", ref _ic1074[788]), ((V)("d")), skD_1053);
Call(set_1050, V.Undef, GetC(E_993, "tintR", ref _ic1074[789]), ((V)("opacity")), ((V)(H408((rd_1054 * 0.34)))));
Call(set_1050, V.Undef, GetC(E_993, "tintG", ref _ic1074[790]), ((V)("d")), skD_1053);
Call(set_1050, V.Undef, GetC(E_993, "tintG", ref _ic1074[791]), ((V)("opacity")), ((V)(H408((gr_1055 * 0.26)))));
if ((gr_1055 > 0.01)) {
Call(set_1050, V.Undef, GetC(E_993, "bodyG", ref _ic1074[792]), ((V)("d")), InvokeC(GetC(E_993, "body", ref _ic1074[793]), "getAttribute", ref _mc1306[130], ((V)("d"))));
}
Call(set_1050, V.Undef, GetC(E_993, "bodyG", ref _ic1074[794]), ((V)("opacity")), ((V)(H408((gr_1055 * 0.26)))));
keys_1056 = Lit(ref _sh[16], _ln[16], ((V)(0D)), ((V)(1D)), ((V)(1.5)), (!GetC(I_988, "propZ", ref _ic1074[796]).IsNullish ? GetC(I_988, "propZ", ref _ic1074[795]) : ((V)(5D))));
SetC(I_988, "W", NewObj(0).V, ref _ic1074[797]);
InvokeC(GetC(R_992, "feet", ref _ic1074[849]), "forEach", ref _mc1306[133], Fn((V _arrowThis1382, int _argc1374, V f_1380, V i_1381, V _a1378, V _a1379, V[] _rest1375) => {
MC[] _mc1439 = _mc;
IC[] _ic1392 = _ic;
double st_1383 = 0;
double cy_1384 = 0;
V z_1385 = default;
double X_1386 = 0;
double fsd_1387 = 0;
V FS0_1388 = default;
Tup FS_1389 = default;
V fd_1390 = default;
V zp_1391 = default;
st_1383 = H404(ToNum((((V)(ToNum(GetC(P_989, "sit", ref _ic1392[798])))) is var _t1393 && Truthy(_t1393) ? _t1393 : ((V)(0D)))), 0D, 1D);
cy_1384 = ((ToNum(GetC(f_1380, "y", ref _ic1392[799])) - ToNum((Truthy(i_1381) ? GetC(P_989, "footR", ref _ic1392[800]) : GetC(P_989, "footL", ref _ic1392[801])))) + (st_1383 * 4.6));
z_1385 = Add((!GetC(D_991, "footZ", ref _ic1392[803]).IsNullish ? GetC(D_991, "footZ", ref _ic1392[802]) : ((V)(8D))), ((V)((st_1383 * 7D))));
X_1386 = ((50D + (((ToNum(GetC(f_1380, "x", ref _ic1392[804])) - 50D) * (1D + (st_1383 * 0.3))) * cyb_1011)) + (ToNum(z_1385) * syb_1012));
fsd_1387 = (LtN(GetC(f_1380, "x", ref _ic1392[805]), 50D) ? 1D : (-1D));
if (Truthy(GetC(D_991, "web", ref _ic1392[806]))) {
V W_1394 = default;
V kk_1395 = default;
double ao_1396 = 0;
double co_1397 = 0;
double so_1398 = 0;
double bx0_1399 = 0;
double d0_1400 = 0;
V mp_1401 = default;
V fd_1402 = default;
W_1394 = GetC(D_991, "web", ref _ic1392[807]);
kk_1395 = (GetC(W_1394, "k", ref _ic1392[808]) is var _t1403 && Truthy(_t1403) ? _t1403 : ((V)(0.32)));
ao_1396 = ((ToNum((GetC(W_1394, "out", ref _ic1392[809]) is var _t1404 && Truthy(_t1404) ? _t1404 : ((V)(0D)))) * D2R_11) * (LtN(GetC(f_1380, "x", ref _ic1392[810]), 50D) ? (-1D) : 1D));
co_1397 = FdLibm.Cos(ao_1396);
so_1398 = FdLibm.Sin(ao_1396);
bx0_1399 = (50D + ((ToNum(GetC(f_1380, "x", ref _ic1392[811])) - 50D) * (1D + (st_1383 * 0.3))));
d0_1400 = (((-(bx0_1399 - 50D)) * syb_1012) + (ToNum(z_1385) * cyb_1011));
mp_1401 = FnTup((V _arrowThis1413, int _argc1405, V u_1411, V v_1412, V _a1409, V _a1410, V[] _rest1406) => {
double wx_1414 = 0;
double wz_1415 = 0;
wx_1414 = ((bx0_1399 + (ToNum(u_1411) * co_1397)) + (ToNum(v_1412) * so_1398));
wz_1415 = ((ToNum(z_1385) - (ToNum(u_1411) * so_1398)) + (ToNum(v_1412) * co_1397));
return CallT(glob_1028, V.Undef, ((V)(((50D + ((wx_1414 - 50D) * cyb_1011)) + (wz_1415 * syb_1012)))), ((V)((cy_1384 + (ToNum(kk_1395) * ((((-(wx_1414 - 50D)) * syb_1012) + (wz_1415 * cyb_1011)) - d0_1400))))));
return default;
}, 2, "", true);
fd_1402 = Call(toD_32, V.Undef, GetC(R_992, "web", ref _ic1392[812]), mp_1401);
Call(set_1050, V.Undef, GetC(GetK(GetC(E_993, "feet", ref _ic1392[813]), i_1381), "f", ref _ic1392[814]), ((V)("d")), fd_1402);
Call(set_1050, V.Undef, GetC(GetK(GetC(E_993, "feet", ref _ic1392[815]), i_1381), "clip", ref _ic1392[816]), ((V)("d")), fd_1402);
Call(set_1050, V.Undef, GetC(GetK(GetC(E_993, "feet", ref _ic1392[817]), i_1381), "p", ref _ic1392[818]), ((V)("d")), (Truthy(GetC(R_992, "webT", ref _ic1392[820])) ? Call(toD_32, V.Undef, GetC(R_992, "webT", ref _ic1392[819]), mp_1401) : ((V)(""))));
if (Truthy(GetC(GetK(GetC(E_993, "feet", ref _ic1392[821]), i_1381), "leg", ref _ic1392[822]))) {
V L_1416 = default;
Tup h0_1417 = default;
Tup top_1418 = default;
L_1416 = GetC(W_1394, "leg", ref _ic1392[823]);
h0_1417 = CallT(mp_1401, V.Undef, ((V)(0D)), ((V)(0.6)));
top_1418 = CallT(glob_1028, V.Undef, ((V)(X_1386)), ((V)(Min((cy_1384 - 1D), ToNum(Add(GetC(L_1416, "top", ref _ic1392[824]), ((V)(((cy_1384 - ToNum(GetC(f_1380, "y", ref _ic1392[825]))) * 0.4)))))))));
Call(set_1050, V.Undef, GetC(GetK(GetC(E_993, "feet", ref _ic1392[826]), i_1381), "leg", ref _ic1392[827]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H408(ToNum(h0_1417.Get(0)))).S(" ").N(H408(ToNum(h0_1417.Get(1)))).S(" L").N(H408(ToNum(top_1418.Get(0)))).S(" ").N(H408(ToNum(top_1418.Get(1)))).End())));
Call(set_1050, V.Undef, GetC(GetK(GetC(E_993, "feet", ref _ic1392[828]), i_1381), "leg", ref _ic1392[829]), ((V)("stroke-width")), ((V)(H408((ToNum((GetC(L_1416, "w", ref _ic1392[830]) is var _t1419 && Truthy(_t1419) ? _t1419 : ((V)(3D)))) * System.Math.Sqrt(sy_1023))))));
}
SetK(keys_1056, ((V)((Truthy(i_1381) ? "footR" : "footL"))), Add(((V)(d0_1400)), (!GetC(D_991, "footK", ref _ic1392[832]).IsNullish ? GetC(D_991, "footK", ref _ic1392[831]) : ((V)((-10D))))));
SetK(GetC(I_988, "W", ref _ic1392[833]), ((V)((Truthy(i_1381) ? "footR" : "footL"))), Call(glob_1028, V.Undef, ((V)(X_1386)), ((V)(cy_1384))));
return default;
}
FS0_1388 = (GetC(D_991, "footS", ref _ic1392[834]) is var _t1420 && Truthy(_t1420) ? _t1420 : Arr(((V)(9D)), ((V)(5.5)), ((V)(8D))));
FS_1389 = new Tup(((V)((ToNum(GetI(FS0_1388, 0)) * (1D + (st_1383 * 0.06))))), ((V)((ToNum(GetI(FS0_1388, 1)) * (1D + (st_1383 * 0.75))))), GetI(FS0_1388, 2));
fd_1390 = Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(X_1386)), ((V)(cy_1384)), Arr(Arr(((V)((ToNum(FS_1389.Get(0)) * cyb_1011))), ((V)(0D))), Arr(((V)(((((fsd_1387 * st_1383) * ToNum(FS_1389.Get(1))) * 0.28) * cyb_1011))), FS_1389.Get(1)), Arr(((V)((ToNum(FS_1389.Get(2)) * syb_1012))), ((V)(0D))))), glob_1028);
Call(set_1050, V.Undef, GetC(GetK(GetC(E_993, "feet", ref _ic1392[835]), i_1381), "f", ref _ic1392[836]), ((V)("d")), fd_1390);
Call(set_1050, V.Undef, GetC(GetK(GetC(E_993, "feet", ref _ic1392[837]), i_1381), "clip", ref _ic1392[838]), ((V)("d")), fd_1390);
zp_1391 = Add(z_1385, ((V)(7.5)));
Call(set_1050, V.Undef, GetC(GetK(GetC(E_993, "feet", ref _ic1392[839]), i_1381), "p", ref _ic1392[840]), ((V)("d")), InvokeC(InvokeC((GetC(D_991, "pads", ref _ic1392[842]) is var _t1438 && Truthy(_t1438) ? _t1438 : Arr(Arr(((V)(0D)), ((V)(1D)), ((V)(5D)), ((V)(2.8))))), "map", ref _mc1439[131], Fn((V _arrowThis1436, int _argc1421, V _a1423, V _a1424, V _a1425, V _a1426, V[] _rest1422) => {
IC[] _ic1437 = _ic;
V dx_1429 = default;
V dy_1431 = default;
V rx_1433 = default;
V ry_1435 = default;
{ V _t1427 = ListOf(_a1423);
{ V _t1428 = GetIdx(_t1427, 0D);
dx_1429 = _t1428; }
{ V _t1430 = GetIdx(_t1427, 1D);
dy_1431 = _t1430; }
{ V _t1432 = GetIdx(_t1427, 2D);
rx_1433 = _t1432; }
{ V _t1434 = GetIdx(_t1427, 3D);
ry_1435 = _t1434; }
}
return Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(((50D + (((ToNum(Add(((V)(((ToNum(GetC(f_1380, "x", ref _ic1437[841])) * (1D + (st_1383 * 0.3))) - (st_1383 * 15D)))), dx_1429)) - (((fsd_1387 * st_1383) * ToNum(dy_1431)) * 0.28)) - 50D) * cyb_1011)) + (ToNum(zp_1391) * syb_1012)))), ((V)(((cy_1384 + (ToNum(dy_1431) * (1D + (st_1383 * 0.75)))) - (st_1383 * 0.8)))), Arr(Arr(((V)((ToNum(rx_1433) * cyb_1011))), ((V)(0D))), Arr(((V)(0D)), ((V)((ToNum(ry_1435) * (1D + (st_1383 * 0.6)))))))), glob_1028);
}, 1, "", true)), "join", ref _mc1439[132], ((V)(" "))));
Call(set_1050, V.Undef, GetC(GetK(GetC(E_993, "feet", ref _ic1392[843]), i_1381), "p", ref _ic1392[844]), ((V)("opacity")), ((V)(H408((0.9 * H402((cyb_1011 * 3D)))))));
SetK(keys_1056, ((V)((Truthy(i_1381) ? "footR" : "footL"))), Add(((V)((((-(ToNum(GetC(f_1380, "x", ref _ic1392[845])) - 50D)) * syb_1012) + (ToNum(z_1385) * cyb_1011)))), (!GetC(D_991, "footK", ref _ic1392[847]).IsNullish ? GetC(D_991, "footK", ref _ic1392[846]) : ((V)((-10D))))));
SetK(GetC(I_988, "W", ref _ic1392[848]), ((V)((Truthy(i_1381) ? "footR" : "footL"))), Call(glob_1028, V.Undef, ((V)(X_1386)), ((V)(cy_1384))));
return default;
}, 2, "", true));
if (Truthy(GetC(E_993, "crest", ref _ic1074[850]))) {
InvokeC(GetC(D_991, "crest", ref _ic1074[859]), "forEach", ref _mc1306[134], Fn((V _arrowThis1448, int _argc1440, V C_1446, V i_1447, V _a1444, V _a1445, V[] _rest1441) => {
IC[] _ic1457 = _ic;
double a_1449 = 0;
double ca_1450 = 0;
double sa_1451 = 0;
V u0_1452 = default;
V v0_1453 = default;
double tu_1454 = 0;
double st_1455 = 0;
double ct_1456 = 0;
a_1449 = (((ToNum(Add((GetC(P_989, "earL", ref _ic1457[851]) is var _t1458 && Truthy(_t1458) ? _t1458 : ((V)(0D))), (GetC(P_989, "earR", ref _ic1457[852]) is var _t1459 && Truthy(_t1459) ? _t1459 : ((V)(0D))))) / 2D) * ToNum((!GetC(C_1446, "k", ref _ic1457[854]).IsNullish ? GetC(C_1446, "k", ref _ic1457[853]) : ((V)(1D))))) * D2R_11);
ca_1450 = FdLibm.Cos(a_1449);
sa_1451 = FdLibm.Sin(a_1449);
{ V _t1460 = GetC(C_1446, "root", ref _ic1457[855]);
{ V _t1461 = ListOf(_t1460);
{ V _t1462 = GetIdx(_t1461, 0D);
u0_1452 = _t1462; }
{ V _t1463 = GetIdx(_t1461, 1D);
v0_1453 = _t1463; }
} }
tu_1454 = (ToNum((GetC(C_1446, "turn", ref _ic1457[856]) is var _t1464 && Truthy(_t1464) ? _t1464 : ((V)(0D)))) * D2R_11);
st_1455 = FdLibm.Sin(tu_1454);
ct_1456 = FdLibm.Cos(tu_1454);
Call(set_1050, V.Undef, GetK(GetC(E_993, "crest", ref _ic1457[857]), i_1447), ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_992, "crest", ref _ic1457[858]), i_1447), FnTup((V _arrowThis1473, int _argc1465, V u_1471, V v_1472, V _a1469, V _a1470, V[] _rest1466) => {
double du_1474 = 0;
double dv_1475 = 0;
double U_1476 = 0;
V V_1477 = default;
du_1474 = (ToNum(u_1471) - ToNum(u0_1452));
dv_1475 = (ToNum(v_1472) - ToNum(v0_1453));
U_1476 = (ToNum(Add(u0_1452, ((V)((du_1474 * ca_1450))))) - (dv_1475 * sa_1451));
V_1477 = Add(Add(v0_1453, ((V)((du_1474 * sa_1451)))), ((V)((dv_1475 * ca_1450))));
return CallT(sph_1036, V.Undef, Add(HX_996, ((V)((U_1476 * st_1455)))), V_1477, ((V)(((-U_1476) * ct_1456))));
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
}
InvokeC(GetC(R_992, "ears", ref _ic1074[956]), "forEach", ref _mc1306[140], Fn((V _arrowThis1486, int _argc1478, V e_1484, V i_1485, V _a1482, V _a1483, V[] _rest1479) => {
MC[] _mc1561 = _mc;
IC[] _ic1500 = _ic;
double a_1487 = 0;
V px_1488 = default;
V py_1489 = default;
V S_1490 = default;
V pts_1491 = default;
V EP_1492 = default;
double lim_1493 = 0;
V zm_1494 = default;
V bend_1495 = default;
V ed_1496 = default;
V hdAt_1497 = default;
V tq_1498 = default;
Tup tb_1499 = default;
a_1487 = (ToNum((Truthy(GetC(e_1484, "flop", ref _ic1500[866])) ? ((V)((ToNum((LtN(GetC(e_1484, "side", ref _ic1500[862]), 0D) ? GetC(P_989, "earL", ref _ic1500[860]) : ((V)((-ToNum(GetC(P_989, "earR", ref _ic1500[861]))))))) * 0.9))) : (LtN(GetC(e_1484, "side", ref _ic1500[865]), 0D) ? ((V)((-ToNum(GetC(P_989, "earL", ref _ic1500[863]))))) : GetC(P_989, "earR", ref _ic1500[864])))) * D2R_11);
{ V _t1501 = GetC(e_1484, "pivot", ref _ic1500[867]);
{ V _t1502 = ListOf(_t1501);
{ V _t1503 = GetIdx(_t1502, 0D);
px_1488 = _t1503; }
{ V _t1504 = GetIdx(_t1502, 1D);
py_1489 = _t1504; }
} }
S_1490 = GetC(e_1484, "S", ref _ic1500[868]);
pts_1491 = (Truthy(GetC(e_1484, "__pt", ref _ic1500[873])) ? Seq(SetC(GetC(e_1484, "__pt", ref _ic1500[869]), "length", ((V)(0D)), ref _ic1500[870]), GetC(e_1484, "__pt", ref _ic1500[871])) : SetC(e_1484, "__pt", Arr(), ref _ic1500[872]));
EP_1492 = (GetC(e_1484, "__pp", ref _ic1500[874]) is var _t1505 && Truthy(_t1505) ? _t1505 : SetC(e_1484, "__pp", Arr(), ref _ic1500[875]));
lim_1493 = ((ToNum(SR_999) * ToNum(SR_999)) * 0.81);
if (Truthy(GetC(e_1484, "lobe", ref _ic1500[876]))) {
V lx_1506 = default;
V ly_1507 = default;
V la_1508 = default;
V lb_1509 = default;
V lc_1510 = default;
V lz_1511 = default;
V lr_1512 = default;
double ca_1513 = 0;
double sa_1514 = 0;
double vx_1515 = 0;
double vy_1516 = 0;
double cx_1517 = 0;
V cy_1518 = default;
double rr_1519 = 0;
double cr_1520 = 0;
double sr_1521 = 0;
V pv_1522 = default;
Tup C_1523 = default;
V ld_1524 = default;
double bk_1525 = 0;
V msh_1526 = default;
{ V _t1527 = GetC(e_1484, "lobe", ref _ic1500[877]);
{ V _t1528 = ListOf(_t1527);
{ V _t1529 = GetIdx(_t1528, 0D);
lx_1506 = _t1529; }
{ V _t1530 = GetIdx(_t1528, 1D);
ly_1507 = _t1530; }
{ V _t1531 = GetIdx(_t1528, 2D);
la_1508 = _t1531; }
{ V _t1532 = GetIdx(_t1528, 3D);
lb_1509 = _t1532; }
{ V _t1533 = GetIdx(_t1528, 4D);
lc_1510 = _t1533; }
{ V _t1534 = GetIdx(_t1528, 5D);
lz_1511 = _t1534; }
{ V _t1535 = GetIdx(_t1528, 6D);
lr_1512 = _t1535; }
} }
ca_1513 = FdLibm.Cos(a_1487);
sa_1514 = FdLibm.Sin(a_1487);
vx_1515 = (ToNum(lx_1506) - ToNum(px_1488));
vy_1516 = (ToNum(ly_1507) - ToNum(py_1489));
cx_1517 = (ToNum(Add(px_1488, ((V)((vx_1515 * ca_1513))))) - (vy_1516 * sa_1514));
cy_1518 = Add(Add(py_1489, ((V)((vx_1515 * sa_1514)))), ((V)((vy_1516 * ca_1513))));
rr_1519 = ((ToNum((lr_1512 is var _t1536 && Truthy(_t1536) ? _t1536 : ((V)(0D)))) * D2R_11) + a_1487);
cr_1520 = FdLibm.Cos(rr_1519);
sr_1521 = FdLibm.Sin(rr_1519);
pv_1522 = FnTup((V _arrowThis1546, int _argc1537, V x_1543, V y_1544, V z_1545, V _a1542, V[] _rest1538) => {
double z1_1547 = 0;
z1_1547 = (((-ToNum(x_1543)) * syh_1014) + (ToNum(z_1545) * cyh_1013));
return new Tup(((V)(((ToNum(x_1543) * cyh_1013) + (ToNum(z_1545) * syh_1014)))), ((V)(((ToNum(y_1544) * cp_1015) - ((z1_1547 * sp_1016) * KY_1002)))));
return default;
}, 3, "", true);
C_1523 = CallT(pv_1522, V.Undef, ((V)((cx_1517 - ToNum(HX_996)))), ((V)((ToNum(cy_1518) - ToNum(HY_997)))), (lz_1511 is var _t1548 && Truthy(_t1548) ? _t1548 : ((V)(0D))));
ld_1524 = Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_996, C_1523.Get(0)), Add(HY_997, C_1523.Get(1)), Arr(Call(pv_1522, V.Undef, ((V)((ToNum(la_1508) * cr_1520))), ((V)((ToNum(la_1508) * sr_1521))), ((V)(0D))), Call(pv_1522, V.Undef, ((V)(((-ToNum(lb_1509)) * sr_1521))), ((V)((ToNum(lb_1509) * cr_1520))), ((V)(0D))), Call(pv_1522, V.Undef, ((V)(0D)), ((V)(0D)), lc_1510))), headT_1034);
Call(set_1050, V.Undef, GetC(GetK(GetC(E_993, "ears", ref _ic1500[878]), i_1485), "o", ref _ic1500[879]), ((V)("d")), ld_1524);
Call(set_1050, V.Undef, GetC(GetK(GetC(E_993, "ears", ref _ic1500[880]), i_1485), "clip", ref _ic1500[881]), ((V)("d")), ld_1524);
Call(set_1050, V.Undef, GetC(GetK(GetC(E_993, "ears", ref _ic1500[882]), i_1485), "n", ref _ic1500[883]), ((V)("opacity")), ((V)(0D)));
bk_1525 = (1D - H402(((((-ToNum(GetC(e_1484, "side", ref _ic1500[884]))) * syh_1014) - 0.2) / 0.35)));
msh_1526 = ((V)(JsStrBuf.Begin().S("translate(").N(H408((((((-ToNum(GetC(e_1484, "side", ref _ic1500[885]))) * ((cyh_1013 < 0D) ? (-1D) : 1D)) * (1D - bk_1525)) * 2D) * ToNum(Add(la_1508, lb_1509))))).S(" 0)").End()));
InvokeC((GetC(GetK(GetC(E_993, "ears", ref _ic1500[887]), i_1485), "mk", ref _ic1500[888]) is var _t1560 && Truthy(_t1560) ? _t1560 : Arr()), "forEach", ref _mc1561[136], Fn((V _arrowThis1557, int _argc1549, V m_1555, V j_1556, V _a1553, V _a1554, V[] _rest1550) => {
MC[] _mc1559 = _mc;
IC[] _ic1558 = _ic;
Call(set_1050, V.Undef, m_1555, ((V)("d")), (Truthy(j_1556) ? InvokeC(GetC(E_993, "body", ref _ic1558[886]), "getAttribute", ref _mc1559[135], ((V)("d"))) : skD_1053));
Call(set_1050, V.Undef, m_1555, ((V)("transform")), msh_1526);
return default;
}, 2, "", true));
SetK(keys_1056, ((V)((Truthy(i_1485) ? "earR" : "earL"))), ((V)(2.5)));
SetK(GetC(I_988, "W", ref _ic1500[889]), ((V)((Truthy(i_1485) ? "earR" : "earL"))), Call(headT_1034, V.Undef, Add(HX_996, C_1523.Get(0)), Add(Add(HY_997, C_1523.Get(1)), ((V)((ToNum(lb_1509) * 0.8))))));
return default;
}
zm_1494 = Fn((V _arrowThis1570, int _argc1562, V x_1568, V y_1569, V _a1566, V _a1567, V[] _rest1563) => {
IC[] _ic1574 = _ic;
double dx_1571 = 0;
double dy_1572 = 0;
double q_1573 = 0;
dx_1571 = (ToNum(x_1568) - ToNum(HX_996));
dy_1572 = (ToNum(y_1569) - ToNum(HY_997));
q_1573 = ((1D - ((dx_1571 / ToNum(SR_999)) * (dx_1571 / ToNum(SR_999)))) - ((dy_1572 / ToNum(SRY_1001)) * (dy_1572 / ToNum(SRY_1001))));
return ((V)((Truthy(GetC(e_1484, "flop", ref _ic1574[890])) ? ((q_1573 > 0D) ? ((0.12 * ToNum(SR_999)) * System.Math.Sqrt(q_1573)) : 1D) : ((q_1573 > 0D) ? (((-0.35) * ToNum(SR_999)) * System.Math.Sqrt(q_1573)) : 0D))));
return default;
}, 2, "", true);
bend_1495 = FnTup((V _arrowThis1584, int _argc1575, V x_1581, V y_1582, V w_1583, V _a1580, V[] _rest1576) => {
double vx_1585 = 0;
double vy_1586 = 0;
double c_1587 = 0;
double s_1588 = 0;
vx_1585 = (ToNum(x_1581) - ToNum(px_1488));
vy_1586 = (ToNum(y_1582) - ToNum(py_1489));
c_1587 = FdLibm.Cos((a_1487 * ToNum(w_1583)));
s_1588 = FdLibm.Sin((a_1487 * ToNum(w_1583)));
return new Tup(((V)((ToNum(Add(px_1488, ((V)((vx_1585 * c_1587))))) - (vy_1586 * s_1588)))), Add(Add(py_1489, ((V)((vx_1585 * s_1588)))), ((V)((vy_1586 * c_1587)))));
return default;
}, 3, "", true);
{
foreach (V _k1589 in new JsIter(GetC(S_1490, "secs", ref _ic1500[891]))) {
V q_1590 = default;
q_1590 = _k1589;
double w_1591 = 0;
double c_1592 = 0;
double s_1593 = 0;
double nx_1594 = 0;
double ny_1595 = 0;
V cx_1596 = default;
V cy_1597 = default;
w_1591 = Pow(ToNum(GetC(q_1590, "s", ref _ic1500[892])), 1.3);
c_1592 = FdLibm.Cos((a_1487 * w_1591));
s_1593 = FdLibm.Sin((a_1487 * w_1591));
nx_1594 = ((ToNum(GetC(S_1490, "nx", ref _ic1500[893])) * c_1592) - (ToNum(GetC(S_1490, "ny", ref _ic1500[894])) * s_1593));
ny_1595 = ((ToNum(GetC(S_1490, "nx", ref _ic1500[895])) * s_1593) + (ToNum(GetC(S_1490, "ny", ref _ic1500[896])) * c_1592));
{ Tup _t1598 = CallT(bend_1495, V.Undef, GetC(q_1590, "cx", ref _ic1500[897]), GetC(q_1590, "cy", ref _ic1500[898]), ((V)(w_1591))).Listed();
cx_1596 = _t1598.Get(0);
cy_1597 = _t1598.Get(1);
}
{
double k_1599 = 0;
k_1599 = 0D;
while (true) {
if (!((k_1599 < 14D))) break;
double f_1601 = 0;
double cf_1602 = 0;
V X_1603 = default;
V Y_1604 = default;
double Z_1605 = 0;
double dx_1606 = 0;
double dy_1607 = 0;
f_1601 = ((k_1599 / 14D) * TAU_12);
cf_1602 = FdLibm.Cos(f_1601);
X_1603 = Add(cx_1596, ((V)(((nx_1594 * ToNum(GetC(q_1590, "hw", ref _ic1500[899]))) * cf_1602))));
Y_1604 = Add(cy_1597, ((V)(((ny_1595 * ToNum(GetC(q_1590, "hw", ref _ic1500[900]))) * cf_1602))));
if (!(Truthy(GetC(e_1484, "flop", ref _ic1500[901])))) {
double wr_1608 = 0;
wr_1608 = (1D - H402(((ToNum(GetC(q_1590, "s", ref _ic1500[902])) - 0.08) / 0.3)));
if ((wr_1608 > 0D)) {
double dx0_1609 = 0;
double dy0_1610 = 0;
double rr_1611 = 0;
dx0_1609 = (ToNum(X_1603) - ToNum(HX_996));
dy0_1610 = (ToNum(Y_1604) - ToNum(HY_997));
rr_1611 = Hypot((dx0_1609 / ToNum(SR_999)), (dy0_1610 / ToNum(SRY_1001)));
if ((rr_1611 > 0.94)) {
double r1_1612 = 0;
r1_1612 = (0.94 + ((rr_1611 - 0.94) * (1D - wr_1608)));
X_1603 = Add(HX_996, ((V)(((dx0_1609 * r1_1612) / rr_1611))));
Y_1604 = Add(HY_997, ((V)(((dy0_1610 * r1_1612) / rr_1611))));
}
}
}
Z_1605 = ((ToNum(Call(zm_1494, V.Undef, X_1603, Y_1604)) - (ToNum(GetC(q_1590, "hd", ref _ic1500[903])) * 0.15)) + (ToNum(GetC(q_1590, "hd", ref _ic1500[904])) * FdLibm.Sin(f_1601)));
dx_1606 = (ToNum(X_1603) - ToNum(HX_996));
dy_1607 = (ToNum(Y_1604) - ToNum(HY_997));
if (Truthy((GetC(e_1484, "flop", ref _ic1500[905]) is var _t1613 && Truthy(_t1613) ? _t1613 : ((((((dx_1606 / ToNum(SR_999)) * (dx_1606 / ToNum(SR_999))) + ((dy_1607 / ToNum(SRY_1001)) * (dy_1607 / ToNum(SRY_1001)))) + ((Z_1605 / ToNum(SR_999)) * (Z_1605 / ToNum(SR_999)))) >= 0.81) ? V.True : V.False)))) {
V sx_1614 = default;
V sy_1615 = default;
V j_1616 = default;
V q_1617 = default;
{ Tup _t1618 = CallT(sph_1036, V.Undef, X_1603, Y_1604, ((V)(Z_1605))).Listed();
sx_1614 = _t1618.Get(0);
sy_1615 = _t1618.Get(1);
}
j_1616 = GetLen(pts_1491);
q_1617 = GetK(EP_1492, j_1616);
if (!(Truthy(q_1617))) {
SetK(EP_1492, j_1616, (q_1617 = Arr(((V)(0D)), ((V)(0D)))));
}
SetIdx(q_1617, 0D, sx_1614);
SetIdx(q_1617, 1D, sy_1615);
PushC(pts_1491, ref _mc1561[137], q_1617);
}
k_1599++;
}
}
}
}
ed_1496 = Call(closedD_36, V.Undef, Call(hull_35, V.Undef, pts_1491));
Call(set_1050, V.Undef, GetC(GetK(GetC(E_993, "ears", ref _ic1500[906]), i_1485), "o", ref _ic1500[907]), ((V)("d")), ed_1496);
Call(set_1050, V.Undef, GetC(GetK(GetC(E_993, "ears", ref _ic1500[908]), i_1485), "clip", ref _ic1500[909]), ((V)("d")), ed_1496);
hdAt_1497 = Fn((V _arrowThis1626, int _argc1619, V s_1625, V _a1622, V _a1623, V _a1624, V[] _rest1620) => {
IC[] _ic1632 = _ic;
V L_1627 = default;
double j_1628 = 0;
V A_1629 = default;
V B_1630 = default;
double u_1631 = 0;
L_1627 = GetC(S_1490, "secs", ref _ic1632[910]);
j_1628 = 0D;
while (((j_1628 < (ToNum(GetLen(L_1627)) - 2D)) && Lt(GetC(GetIdx(L_1627, (j_1628 + 1D)), "s", ref _ic1632[911]), s_1625))) {
j_1628++;
}
A_1629 = GetIdx(L_1627, j_1628);
B_1630 = (GetIdx(L_1627, (j_1628 + 1D)) is var _t1633 && Truthy(_t1633) ? _t1633 : A_1629);
u_1631 = (Gt(GetC(B_1630, "s", ref _ic1632[915]), GetC(A_1629, "s", ref _ic1632[916])) ? H404(((ToNum(s_1625) - ToNum(GetC(A_1629, "s", ref _ic1632[912]))) / (ToNum(GetC(B_1630, "s", ref _ic1632[913])) - ToNum(GetC(A_1629, "s", ref _ic1632[914])))), 0D, 1D) : 0D);
return Call(lerp_15, V.Undef, GetC(A_1629, "hd", ref _ic1632[919]), GetC(B_1630, "hd", ref _ic1632[920]), ((V)(u_1631)));
return default;
}, 1, "", true);
if (Truthy(GetC(e_1484, "n", ref _ic1500[921]))) {
Call(set_1050, V.Undef, GetC(GetK(GetC(E_993, "ears", ref _ic1500[922]), i_1485), "n", ref _ic1500[923]), ((V)("d")), Call(toD_32, V.Undef, GetC(e_1484, "n", ref _ic1500[924]), FnTup((V _arrowThis1642, int _argc1634, V x_1640, V y_1641, V _a1638, V _a1639, V[] _rest1635) => {
IC[] _ic1647 = _ic;
double s_1643 = 0;
V hd_1644 = default;
V bx_1645 = default;
V by_1646 = default;
s_1643 = H404(((((ToNum(x_1640) - ToNum(px_1488)) * ToNum(GetC(e_1484, "ux", ref _ic1647[925]))) + ((ToNum(y_1641) - ToNum(py_1489)) * ToNum(GetC(e_1484, "uy", ref _ic1647[926])))) / ToNum(GetC(S_1490, "amax", ref _ic1647[927]))), 0D, 1D);
hd_1644 = Call(hdAt_1497, V.Undef, ((V)(s_1643)));
{ Tup _t1648 = CallT(bend_1495, V.Undef, x_1640, y_1641, ((V)(Pow(s_1643, 1.3)))).Listed();
bx_1645 = _t1648.Get(0);
by_1646 = _t1648.Get(1);
}
return CallT(sph_1036, V.Undef, bx_1645, by_1646, ((V)(((ToNum(Call(zm_1494, V.Undef, bx_1645, by_1646)) - (ToNum(hd_1644) * 0.15)) + (ToNum(hd_1644) * 0.85)))));
return default;
}, 2, "", true)));
}
Call(set_1050, V.Undef, GetC(GetK(GetC(E_993, "ears", ref _ic1500[928]), i_1485), "n", ref _ic1500[929]), ((V)("opacity")), ((V)(H408((0.8 * H402(((cyh_1013 * cp_1015) * 3D)))))));
SetK(keys_1056, ((V)((Truthy(i_1485) ? "earR" : "earL"))), (Truthy(GetC(e_1484, "behind", ref _ic1500[931])) ? ((V)((-99D))) : Add(Call(sphZ_1037, V.Undef, px_1488, py_1489, Call(zm_1494, V.Undef, px_1488, py_1489)), ((V)((Truthy(GetC(e_1484, "flop", ref _ic1500[930])) ? 2.5 : 1D))))));
if (Truthy((((GetC(D_991, "earSlide", ref _ic1500[932]) is var _t1649 && !Truthy(_t1649) ? _t1649 : GetC(GetK(GetC(E_993, "ears", ref _ic1500[933]), i_1485), "mk", ref _ic1500[934])) is var _t1650 && !Truthy(_t1650) ? _t1650 : (!(Truthy(GetC(e_1484, "flop", ref _ic1500[935]))) ? V.True : V.False)) is var _t1651 && !Truthy(_t1651) ? _t1651 : (!(Truthy(GetC(e_1484, "behind", ref _ic1500[936]))) ? V.True : V.False)))) {
V dz_1652 = default;
double bk_1653 = 0;
Tup P0_1654 = default;
Tup HC_1655 = default;
double vx_1656 = 0;
double vy_1657 = 0;
V vl_1658 = default;
double dd_1659 = 0;
dz_1652 = Call(sphZ_1037, V.Undef, px_1488, py_1489, Call(zm_1494, V.Undef, px_1488, py_1489));
bk_1653 = (1D - H402((ToNum(Add(dz_1652, ((V)(2D)))) / 12D)));
P0_1654 = CallT(sph_1036, V.Undef, px_1488, py_1489, Call(zm_1494, V.Undef, px_1488, py_1489));
HC_1655 = CallT(headT_1034, V.Undef, HX_996, HY_997);
vx_1656 = (ToNum(HC_1655.Get(0)) - ToNum(P0_1654.Get(0)));
vy_1657 = (ToNum(HC_1655.Get(1)) - ToNum(P0_1654.Get(1)));
vl_1658 = (((V)(Hypot(vx_1656, vy_1657))) is var _t1660 && Truthy(_t1660) ? _t1660 : ((V)(1D)));
dd_1659 = (((1D - bk_1653) * 2.2) * ToNum(GetC(S_1490, "amax", ref _ic1500[937])));
InvokeC(GetC(GetK(GetC(E_993, "ears", ref _ic1500[939]), i_1485), "mk", ref _ic1500[940]), "forEach", ref _mc1561[139], Fn((V _arrowThis1669, int _argc1661, V m_1667, V j_1668, V _a1665, V _a1666, V[] _rest1662) => {
MC[] _mc1671 = _mc;
IC[] _ic1670 = _ic;
Call(set_1050, V.Undef, m_1667, ((V)("d")), (Truthy(j_1668) ? InvokeC(GetC(E_993, "body", ref _ic1670[938]), "getAttribute", ref _mc1671[138], ((V)("d"))) : skD_1053));
Call(set_1050, V.Undef, m_1667, ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H408(((vx_1656 / ToNum(vl_1658)) * dd_1659))).S(" ").N(H408(((vy_1657 / ToNum(vl_1658)) * dd_1659))).S(")").End())));
Call(set_1050, V.Undef, m_1667, ((V)("stroke-opacity")), ((V)(H408((1D - H402((dd_1659 / 2D)))))));
return default;
}, 2, "", true));
SetK(keys_1056, ((V)((Truthy(i_1485) ? "earR" : "earL"))), ((V)(2.5)));
}
if (Truthy((GetC(D_991, "earK", ref _ic1500[941]) is var _t1672 && !Truthy(_t1672) ? _t1672 : (!(Truthy(GetC(e_1484, "behind", ref _ic1500[942]))) ? V.True : V.False)))) {
V k_1673 = default;
double hf_1674 = 0;
k_1673 = Add(GetK(keys_1056, ((V)((Truthy(i_1485) ? "earR" : "earL")))), GetC(D_991, "earK", ref _ic1500[943]));
hf_1674 = (cyh_1013 * cp_1015);
if (!GetC(D_991, "earF", ref _ic1500[944]).IsNullish) {
if (Truthy(GetC(I_988, "eBk", ref _ic1500[945]))) {
if (Gt(((V)(hf_1674)), Add(GetC(D_991, "earF", ref _ic1500[946]), ((V)(0.05))))) {
SetC(I_988, "eBk", ((V)(0D)), ref _ic1500[947]);
}
} else {
if ((hf_1674 < (ToNum(GetC(D_991, "earF", ref _ic1500[948])) - 0.05))) {
SetC(I_988, "eBk", ((V)(1D)), ref _ic1500[949]);
}
}
}
SetK(keys_1056, ((V)((Truthy(i_1485) ? "earR" : "earL"))), ((GtN(k_1673, 1.35) && !(Truthy(GetC(I_988, "eBk", ref _ic1500[950])))) ? k_1673 : ((V)((-40D)))));
}
tq_1498 = GetIdx(GetC(S_1490, "secs", ref _ic1500[951]), (ToNum(GetLen(GetC(S_1490, "secs", ref _ic1500[952]))) - 1D));
tb_1499 = CallT(bend_1495, V.Undef, GetC(tq_1498, "cx", ref _ic1500[953]), GetC(tq_1498, "cy", ref _ic1500[954]), ((V)(1D)));
SetK(GetC(I_988, "W", ref _ic1500[955]), ((V)((Truthy(i_1485) ? "earR" : "earL"))), Call(sph_1036, V.Undef, tb_1499.Get(0), tb_1499.Get(1), ((V)(0D))));
return default;
}, 2, "", true));
if (Truthy(GetC(D_991, "wing", ref _ic1074[957]))) {
InvokeC(GetC(R_992, "arms", ref _ic1074[984]), "forEach", ref _mc1306[141], Fn((V _arrowThis1683, int _argc1675, V a_1681, V i_1682, V _a1679, V _a1680, V[] _rest1676) => {
IC[] _ic1709 = _ic;
V WG_1684 = default;
V sd_1685 = default;
V Lf_1686 = default;
double av_1687 = 0;
double o_1688 = 0;
double co_1689 = 0;
double so_1690 = 0;
double om_1691 = 0;
double lm_1692 = 0;
double cw_1693 = 0;
double sw_1694 = 0;
double cl_1695 = 0;
double sl_1696 = 0;
V ro_1697 = default;
V ry0_1698 = default;
V rz0_1699 = default;
double xr_1700 = 0;
V rot_1701 = default;
V W3_1702 = default;
V P3_1703 = default;
Tup Nv_1704 = default;
double nd_1705 = 0;
Tup C_1706 = default;
double dC_1707 = 0;
V bz0_1708 = default;
WG_1684 = GetC(D_991, "wing", ref _ic1709[958]);
sd_1685 = GetC(a_1681, "side", ref _ic1709[959]);
Lf_1686 = (LtN(sd_1685, 0D) ? V.True : V.False);
av_1687 = H404((ToNum((Truthy(Lf_1686) ? GetC(P_989, "armL", ref _ic1709[960]) : GetC(P_989, "armR", ref _ic1709[961]))) - (ToNum((Truthy(Lf_1686) ? GetC(P_989, "hLy", ref _ic1709[962]) : GetC(P_989, "hRy", ref _ic1709[963]))) * 2D)), (-40D), 170D);
o_1688 = (ToNum((GetC(WG_1684, "out", ref _ic1709[964]) is var _t1710 && Truthy(_t1710) ? _t1710 : ((V)(0D)))) * D2R_11);
co_1689 = FdLibm.Cos(o_1688);
so_1690 = FdLibm.Sin(o_1688);
om_1691 = (ToNum(Add((GetC(WG_1684, "rest", ref _ic1709[965]) is var _t1711 && Truthy(_t1711) ? _t1711 : ((V)(0D))), ((V)(((90D - ToNum((GetC(WG_1684, "rest", ref _ic1709[966]) is var _t1712 && Truthy(_t1712) ? _t1712 : ((V)(0D))))) * H402((av_1687 / 60D))))))) * D2R_11);
lm_1692 = (((av_1687 > 30D) ? ((av_1687 - 30D) * 0.9) : ((av_1687 < 0D) ? (av_1687 * 0.4) : 0D)) * D2R_11);
cw_1693 = FdLibm.Cos(om_1691);
sw_1694 = FdLibm.Sin(om_1691);
cl_1695 = FdLibm.Cos(lm_1692);
sl_1696 = FdLibm.Sin(lm_1692);
{ V _t1713 = GetC(WG_1684, "root", ref _ic1709[967]);
{ V _t1714 = ListOf(_t1713);
{ V _t1715 = GetIdx(_t1714, 0D);
ro_1697 = _t1715; }
{ V _t1716 = GetIdx(_t1714, 1D);
ry0_1698 = _t1716; }
{ V _t1717 = GetIdx(_t1714, 2D);
rz0_1699 = _t1717; }
} }
xr_1700 = ((50D + (ToNum(sd_1685) * ToNum(Add(ro_1697, (!GetC(D_991, "armGap", ref _ic1709[969]).IsNullish ? GetC(D_991, "armGap", ref _ic1709[968]) : ((V)((-1D)))))))) + (ToNum((Truthy(Lf_1686) ? GetC(P_989, "hLx", ref _ic1709[970]) : ((V)((-ToNum(GetC(P_989, "hRx", ref _ic1709[971]))))))) * 0.3));
rot_1701 = FnTup((V _arrowThis1727, int _argc1718, V x0_1724, V y0_1725, V z0_1726, V _a1723, V[] _rest1719) => {
double x1_1728 = 0;
double z1_1729 = 0;
x1_1728 = ((ToNum(x0_1724) * cw_1693) - ((ToNum(sd_1685) * ToNum(z0_1726)) * sw_1694));
z1_1729 = (((ToNum(sd_1685) * ToNum(x0_1724)) * sw_1694) + (ToNum(z0_1726) * cw_1693));
return new Tup(((V)(((x1_1728 * cl_1695) + ((ToNum(sd_1685) * ToNum(y0_1725)) * sl_1696)))), ((V)(((((-ToNum(sd_1685)) * x1_1728) * sl_1696) + (ToNum(y0_1725) * cl_1695)))), ((V)(z1_1729)));
return default;
}, 3, "", true);
W3_1702 = FnTup((V _arrowThis1739, int _argc1730, V A_1736, V B_1737, V bu_1738, V _a1735, V[] _rest1731) => {
V x_1740 = default;
V y_1741 = default;
V z_1742 = default;
{ Tup _t1743 = CallT(rot_1701, V.Undef, ((V)((ToNum(sd_1685) * ((ToNum(B_1737) * so_1690) + (ToNum(bu_1738) * co_1689))))), ((V)(((ToNum(B_1737) * co_1689) - (ToNum(bu_1738) * so_1690)))), ((V)((-ToNum(A_1736))))).Listed();
x_1740 = _t1743.Get(0);
y_1741 = _t1743.Get(1);
z_1742 = _t1743.Get(2);
}
return new Tup(Add(((V)(xr_1700)), x_1740), Add(ry0_1698, y_1741), Add(rz0_1699, z_1742));
return default;
}, 3, "", true);
P3_1703 = FnTup((V _arrowThis1752, int _argc1744, V A_1750, V B_1751, V _a1748, V _a1749, V[] _rest1745) => {
IC[] _ic1757 = _ic;
V x_1753 = default;
V y_1754 = default;
V z_1755 = default;
{ Tup _t1756 = CallT(W3_1702, V.Undef, A_1750, B_1751, ((V)((ToNum((GetC(WG_1684, "bulge", ref _ic1757[972]) is var _t1758 && Truthy(_t1758) ? _t1758 : ((V)(0D)))) * Max(0D, ((1D - Pow(((ToNum(A_1750) - 10D) / 12D), 2D)) - Pow(((ToNum(B_1751) - 3D) / 7D), 2D))))))).Listed();
x_1753 = _t1756.Get(0);
y_1754 = _t1756.Get(1);
z_1755 = _t1756.Get(2);
}
return CallT(glob_1028, V.Undef, ((V)(((50D + ((ToNum(x_1753) - 50D) * cya_1008)) + (ToNum(z_1755) * sya_1009)))), y_1754);
return default;
}, 2, "", true);
Nv_1704 = CallT(rot_1701, V.Undef, ((V)((ToNum(sd_1685) * co_1689))), ((V)((-so_1690))), ((V)(0D)));
nd_1705 = (((-ToNum(Nv_1704.Get(0))) * sya_1009) + (ToNum(Nv_1704.Get(2)) * cya_1008));
C_1706 = CallT(W3_1702, V.Undef, ((V)(10D)), ((V)(3D)), ((V)(0D)));
dC_1707 = (((-(ToNum(C_1706.Get(0)) - 50D)) * sya_1009) + (ToNum(C_1706.Get(2)) * cya_1008));
bz0_1708 = (Truthy(GetC(D_991, "body3", ref _ic1709[975])) ? GetI(GetC(GetC(D_991, "body3", ref _ic1709[973]), "c", ref _ic1709[974]), 2) : ((V)(0D)));
Call(set_1050, V.Undef, GetK(GetC(E_993, "arms", ref _ic1709[976]), i_1682), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "wing", ref _ic1709[977]), P3_1703));
if (Truthy(GetC(E_993, "wingF", ref _ic1709[978]))) {
Call(set_1050, V.Undef, GetK(GetC(E_993, "wingF", ref _ic1709[979]), i_1682), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "wingF", ref _ic1709[980]), P3_1703));
Call(set_1050, V.Undef, GetK(GetC(E_993, "wingF", ref _ic1709[981]), i_1682), ((V)("opacity")), ((V)(H408((0.8 * H402(((System.Math.Abs(nd_1705) * 3D) - 0.3)))))));
}
Call(set_1050, V.Undef, GetK(GetC(E_993, "armT", ref _ic1709[982]), i_1682), ((V)("opacity")), ((V)(0D)));
SetK(keys_1056, ((V)((Truthy(i_1682) ? "armR" : "armL"))), ((V)((dC_1707 - (ToNum(bz0_1708) * cya_1008)))));
SetK(GetC(I_988, "W", ref _ic1709[983]), ((V)((Truthy(Lf_1686) ? "pawL" : "pawR"))), Call(P3_1703, V.Undef, ((V)(19D)), ((V)(4D))));
return default;
}, 2, "", true));
} else {
InvokeC(GetC(R_992, "arms", ref _ic1074[1055]), "forEach", ref _mc1306[144], Fn((V _arrowThis1767, int _argc1759, V a_1765, V i_1766, V _a1763, V _a1764, V[] _rest1760) => {
MC[] _mc1814 = _mc;
IC[] _ic1808 = _ic;
V Lf_1768 = default;
V av_1769 = default;
double @base_1770 = 0;
double wr_1771 = 0;
double ang_1772 = 0;
double c_1773 = 0;
double s_1774 = 0;
V px_1775 = default;
V py_1776 = default;
double vx_1777 = 0;
double vy_1778 = 0;
V mhx_1779 = default;
V mhy_1780 = default;
V hy_1781 = default;
V hz_1782 = default;
V cx_1783 = default;
V cy_1784 = default;
V z_1785 = default;
double gx_1786 = 0;
double sx_1787 = 0;
V sy0_1788 = default;
double ddx_1789 = 0;
double ddy_1790 = 0;
double len_1791 = 0;
double nsA_1792 = 0;
double r0_1793 = 0;
double c0_1794 = 0;
double s0_1795 = 0;
V ax_1796 = default;
double PX_1797 = 0;
Tup Sw_1798 = default;
V Pw_1799 = default;
double mx_1800 = 0;
double my_1801 = 0;
double tx_1802 = 0;
double ty_1803 = 0;
V tl_1804 = default;
double nx_1805 = 0;
double ny_1806 = 0;
double bu_1807 = 0;
Lf_1768 = (LtN(GetC(a_1765, "side", ref _ic1808[985]), 0D) ? V.True : V.False);
av_1769 = (Truthy(Lf_1768) ? GetC(P_989, "armL", ref _ic1808[986]) : GetC(P_989, "armR", ref _ic1808[987]));
@base_1770 = (Truthy(Lf_1768) ? 20D : (-20D));
wr_1771 = H402((System.Math.Abs(ToNum(av_1769)) / 45D));
ang_1772 = (ToNum(Add((Truthy(Lf_1768) ? GetC(P_989, "armL", ref _ic1808[988]) : ((V)((-ToNum(GetC(P_989, "armR", ref _ic1808[989])))))), ((V)(((@base_1770 - ToNum(GetI(GetC(a_1765, "e", ref _ic1808[990]), 4))) * wr_1771))))) * D2R_11);
c_1773 = FdLibm.Cos(ang_1772);
s_1774 = FdLibm.Sin(ang_1772);
{ V _t1809 = GetC(a_1765, "pivot", ref _ic1808[991]);
{ V _t1810 = ListOf(_t1809);
{ V _t1811 = GetIdx(_t1810, 0D);
px_1775 = _t1811; }
{ V _t1812 = GetIdx(_t1810, 1D);
py_1776 = _t1812; }
} }
vx_1777 = (ToNum(GetI(GetC(a_1765, "e", ref _ic1808[992]), 0)) - ToNum(px_1775));
vy_1778 = (ToNum(GetI(GetC(a_1765, "e", ref _ic1808[993]), 1)) - ToNum(py_1776));
{ Tup _t1813 = (Truthy(GetC(I_988, "mapHand", ref _ic1808[994])) ? Tup.Of(InvokeC(I_988, "mapHand", ref _mc1814[142], (Truthy(Lf_1768) ? GetC(P_989, "hLx", ref _ic1808[995]) : ((V)((-ToNum(GetC(P_989, "hRx", ref _ic1808[996])))))), (Truthy(Lf_1768) ? GetC(P_989, "hLy", ref _ic1808[997]) : GetC(P_989, "hRy", ref _ic1808[998])))) : new Tup(((V)((ToNum((Truthy(Lf_1768) ? GetC(P_989, "hLx", ref _ic1808[999]) : ((V)((-ToNum(GetC(P_989, "hRx", ref _ic1808[1000]))))))) * ToNum((GetC(I_988, "hkx", ref _ic1808[1001]) is var _t1815 && Truthy(_t1815) ? _t1815 : ((V)(1D))))))), (Truthy(Lf_1768) ? GetC(P_989, "hLy", ref _ic1808[1002]) : GetC(P_989, "hRy", ref _ic1808[1003])))).Listed();
mhx_1779 = _t1813.Get(0);
mhy_1780 = _t1813.Get(1);
}
hy_1781 = mhy_1780;
hz_1782 = (Truthy(Lf_1768) ? GetC(P_989, "hLz", ref _ic1808[1004]) : GetC(P_989, "hRz", ref _ic1808[1005]));
cx_1783 = Add(Add(Add(Add(((V)((ToNum(Add(px_1775, ((V)((vx_1777 * c_1773))))) - (vy_1778 * s_1774)))), (Truthy(Lf_1768) ? mhx_1779 : ((V)((-ToNum(mhx_1779)))))), ((V)((ToNum((GetC(I_988, "ed", ref _ic1808[1006]) is var _t1816 && Truthy(_t1816) ? _t1816 : ((V)(0D)))) * 0.35)))), ((V)((Truthy(GetC(I_988, "mapHand", ref _ic1808[1008])) ? ((ToNum(GetC(a_1765, "side", ref _ic1808[1007])) * 7D) * wr_1771) : 0D)))), ((V)(((ToNum(GetC(a_1765, "side", ref _ic1808[1009])) * ToNum((!GetC(D_991, "armGap", ref _ic1808[1011]).IsNullish ? GetC(D_991, "armGap", ref _ic1808[1010]) : ((V)((-1D)))))) * (1D - H402((Max(0D, ToNum(mhx_1779)) / 8D)))))));
cy_1784 = Add(Add(Add(py_1776, ((V)((vx_1777 * s_1774)))), ((V)((vy_1778 * c_1773)))), hy_1781);
z_1785 = Add(Add((!GetC(D_991, "armZ", ref _ic1808[1013]).IsNullish ? GetC(D_991, "armZ", ref _ic1808[1012]) : ((V)(9D))), hz_1782), ((V)((Max(0D, (-ToNum(hy_1781))) * 0.25))));
gx_1786 = ((ToNum(GetC(a_1765, "side", ref _ic1808[1014])) * ToNum((!GetC(D_991, "armGap", ref _ic1808[1016]).IsNullish ? GetC(D_991, "armGap", ref _ic1808[1015]) : ((V)((-1D)))))) * (1D - H402((Max(0D, ToNum(mhx_1779)) / 8D))));
sx_1787 = (ToNum(px_1775) - (ToNum(GetC(a_1765, "side", ref _ic1808[1017])) * 1.2));
sy0_1788 = Add(py_1776, ((V)(1.5)));
ddx_1789 = ((ToNum(cx_1783) - gx_1786) - sx_1787);
ddy_1790 = (ToNum(cy_1784) - ToNum(sy0_1788));
len_1791 = Hypot(ddx_1789, ddy_1790);
nsA_1792 = ((ARMX_20 > 0D) ? 0D : Max(ToNum((GetC(I_988, "airNS", ref _ic1808[1018]) is var _t1817 && Truthy(_t1817) ? _t1817 : ((V)(0D)))), ToNum((GetC(I_988, "noStr", ref _ic1808[1019]) is var _t1818 && Truthy(_t1818) ? _t1818 : ((V)(0D))))));
if (((nsA_1792 > 0.001) && (len_1791 > 8D))) {
double f_1819 = 0;
f_1819 = ((len_1791 + ((8D - len_1791) * nsA_1792)) / len_1791);
ddx_1789 = (ddx_1789 * f_1819);
ddy_1790 = (ddy_1790 * f_1819);
len_1791 = (len_1791 * f_1819);
cx_1783 = ((V)(((sx_1787 + ddx_1789) + gx_1786)));
cy_1784 = Add(sy0_1788, ((V)(ddy_1790)));
}
r0_1793 = ((ToNum(GetI(GetC(a_1765, "e", ref _ic1808[1020]), 4)) * D2R_11) + ang_1772);
if ((len_1791 > 9D)) {
double want_1820 = 0;
double df_1821 = 0;
want_1820 = (FdLibm.Atan2(ddy_1790, ddx_1789) - (System.Math.PI / 2D));
df_1821 = (want_1820 - r0_1793);
df_1821 = ((((df_1821 % TAU_12) + (TAU_12 * 1.5)) % TAU_12) - System.Math.PI);
r0_1793 = (r0_1793 + (df_1821 * H402(((len_1791 - 9D) / 8D))));
}
c0_1794 = FdLibm.Cos(r0_1793);
s0_1795 = FdLibm.Sin(r0_1793);
ax_1796 = InvokeC(Arr(Arr(((V)((ToNum(GetI(GetC(a_1765, "e", ref _ic1808[1021]), 2)) * c0_1794))), ((V)((ToNum(GetI(GetC(a_1765, "e", ref _ic1808[1022]), 2)) * s0_1795))), ((V)(0D))), Arr(((V)(((-ToNum(GetI(GetC(a_1765, "e", ref _ic1808[1023]), 3))) * s0_1795))), ((V)((ToNum(GetI(GetC(a_1765, "e", ref _ic1808[1024]), 3)) * c0_1794))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), (GetC(D_991, "armD", ref _ic1808[1025]) is var _t1836 && Truthy(_t1836) ? _t1836 : ((V)(6.5))))), "map", ref _mc1814[143], FnTup((V _arrowThis1835, int _argc1822, V _a1824, V _a1825, V _a1826, V _a1827, V[] _rest1823) => {
V x_1830 = default;
V y_1832 = default;
V zz_1834 = default;
{ V _t1828 = ListOf(_a1824);
{ V _t1829 = GetIdx(_t1828, 0D);
x_1830 = _t1829; }
{ V _t1831 = GetIdx(_t1828, 1D);
y_1832 = _t1831; }
{ V _t1833 = GetIdx(_t1828, 2D);
zz_1834 = _t1833; }
}
return new Tup(((V)(((ToNum(x_1830) * cya_1008) + (ToNum(zz_1834) * sya_1009)))), y_1832);
}, 1, "", true));
PX_1797 = ((50D + ((ToNum(cx_1783) - 50D) * cya_1008)) + (ToNum(z_1785) * sya_1009));
Call(set_1050, V.Undef, GetK(GetC(E_993, "arms", ref _ic1808[1026]), i_1766), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, ((V)(PX_1797)), cy_1784, ax_1796), glob_1028));
SetK(keys_1056, ((V)((Truthy(i_1766) ? "armR" : "armL"))), ((V)((((-(ToNum(cx_1783) - 50D)) * sya_1009) + (ToNum(z_1785) * cya_1008)))));
if (!GetC(D_991, "armCut", ref _ic1808[1027]).IsNullish) {
double rf_1837 = 0;
V ab_1838 = default;
V bk_1839 = default;
rf_1837 = (((-(ToNum(GetI(GetC(a_1765, "e", ref _ic1808[1028]), 0)) - 50D)) * sya_1009) + (ToNum((!GetC(D_991, "armZ", ref _ic1808[1030]).IsNullish ? GetC(D_991, "armZ", ref _ic1808[1029]) : ((V)(9D)))) * cya_1008));
ab_1838 = (GetC(I_988, "aBk", ref _ic1808[1031]) is var _t1840 && Truthy(_t1840) ? _t1840 : SetC(I_988, "aBk", Arr(((V)(0D)), ((V)(0D))), ref _ic1808[1032]));
bk_1839 = ((GetC(D_991, "armCutBack", ref _ic1808[1033]).IsNullish || Lt(((V)(cya_1008)), GetC(D_991, "armCutBack", ref _ic1808[1034]))) ? V.True : V.False);
if (Truthy(GetK(ab_1838, i_1766))) {
if ((Gt(((V)(rf_1837)), Add(GetC(D_991, "armCut", ref _ic1808[1035]), ((V)(0.6)))) || !(Truthy(bk_1839)))) {
SetK(ab_1838, i_1766, ((V)(0D)));
}
} else {
if (Truthy((bk_1839 is var _t1841 && !Truthy(_t1841) ? _t1841 : ((rf_1837 < (ToNum(GetC(D_991, "armCut", ref _ic1808[1036])) - 0.6)) ? V.True : V.False)))) {
SetK(ab_1838, i_1766, ((V)(1D)));
}
}
if (Truthy(GetK(ab_1838, i_1766))) {
SetK(keys_1056, ((V)((Truthy(i_1766) ? "armR" : "armL"))), ((V)(Min(ToNum(GetK(keys_1056, ((V)((Truthy(i_1766) ? "armR" : "armL"))))), ToNum((!GetC(D_991, "armCutZ", ref _ic1808[1038]).IsNullish ? GetC(D_991, "armCutZ", ref _ic1808[1037]) : ((V)(0.3))))))));
}
}
if (Truthy(GetC(D_991, "armOcc", ref _ic1808[1039]))) {
V bd_1842 = default;
V brx_1843 = default;
V bry_1844 = default;
double brz_1845 = 0;
V hd_1846 = default;
double vb_1847 = 0;
double px0_1848 = 0;
double zsB_1849 = 0;
double zsH_1850 = 0;
V ze_1851 = default;
double uu_1852 = 0;
double dd_1853 = 0;
double sf_1854 = 0;
V AV_1855 = default;
V AK_1856 = default;
bd_1842 = GetC(D_991, "body", ref _ic1808[1040]);
brx_1843 = GetI(bd_1842, 2);
bry_1844 = GetI(bd_1842, 3);
brz_1845 = (ToNum(brx_1843) * ToNum((GetC(D_991, "bodyRz", ref _ic1808[1041]) is var _t1857 && Truthy(_t1857) ? _t1857 : ((V)(0.85)))));
hd_1846 = GetC(D_991, "head", ref _ic1808[1042]);
vb_1847 = (ToNum(cy_1784) - ToNum(GetI(bd_1842, 1)));
px0_1848 = (ToNum(cx_1783) - 50D);
zsB_1849 = (brz_1845 * System.Math.Sqrt(Max(0D, ((1D - ((px0_1848 / ToNum(brx_1843)) * (px0_1848 / ToNum(brx_1843)))) - ((vb_1847 / ToNum(bry_1844)) * (vb_1847 / ToNum(bry_1844)))))));
zsH_1850 = (Truthy(hd_1846) ? (ToNum(GetI(hd_1846, 2)) * System.Math.Sqrt(Max(0D, ((1D - ((px0_1848 / ToNum(GetI(hd_1846, 2))) * (px0_1848 / ToNum(GetI(hd_1846, 2))))) - (((ToNum(cy_1784) - ToNum(GetI(hd_1846, 1))) / ToNum((GetI(hd_1846, 3) is var _t1858 && Truthy(_t1858) ? _t1858 : GetI(hd_1846, 2)))) * ((ToNum(cy_1784) - ToNum(GetI(hd_1846, 1))) / ToNum((GetI(hd_1846, 3) is var _t1859 && Truthy(_t1859) ? _t1859 : GetI(hd_1846, 2))))))))) : 0D);
ze_1851 = (GeN(z_1785, 0D) ? ((V)(Max(ToNum(z_1785), (zsB_1849 + 2D), (zsH_1850 + 2D)))) : z_1785);
uu_1852 = ((px0_1848 * cya_1008) + (ToNum(ze_1851) * sya_1009));
dd_1853 = (((-px0_1848) * sya_1009) + (ToNum(ze_1851) * cya_1008));
sf_1854 = (brz_1845 * System.Math.Sqrt(Max(0D, ((1D - ((uu_1852 / ToNum(brx_1843)) * (uu_1852 / ToNum(brx_1843)))) - ((vb_1847 / ToNum(bry_1844)) * (vb_1847 / ToNum(bry_1844)))))));
if (Truthy(hd_1846)) {
V hr_1860 = default;
V hry_1861 = default;
double vh_1862 = 0;
hr_1860 = GetI(hd_1846, 2);
hry_1861 = (GetI(hd_1846, 3) is var _t1863 && Truthy(_t1863) ? _t1863 : hr_1860);
vh_1862 = (ToNum(cy_1784) - ToNum(GetI(hd_1846, 1)));
sf_1854 = Max(sf_1854, (ToNum(hr_1860) * System.Math.Sqrt(Max(0D, ((1D - ((uu_1852 / ToNum(hr_1860)) * (uu_1852 / ToNum(hr_1860)))) - ((vh_1862 / ToNum(hry_1861)) * (vh_1862 / ToNum(hry_1861))))))));
}
AV_1855 = (GetC(I_988, "armVis", ref _ic1808[1043]) is var _t1864 && Truthy(_t1864) ? _t1864 : SetC(I_988, "armVis", Arr(((V)(1D)), ((V)(1D))), ref _ic1808[1044]));
AK_1856 = (GetC(I_988, "armKO", ref _ic1808[1045]) is var _t1865 && Truthy(_t1865) ? _t1865 : SetC(I_988, "armKO", Arr(((V)(0D)), ((V)(0D))), ref _ic1808[1046]));
SetK(AV_1855, i_1766, ((V)(H402((((dd_1853 - sf_1854) + 1.5) / 3D)))));
SetK(AK_1856, i_1766, GetK(keys_1056, ((V)((Truthy(i_1766) ? "armR" : "armL")))));
if (LtN(GetK(AV_1855, i_1766), 0.999)) {
SetK(keys_1056, ((V)((Truthy(i_1766) ? "armR" : "armL"))), ((V)(((-0.6) - (ToNum(i_1766) * 0.01)))));
}
}
Sw_1798 = CallT(glob_1028, V.Undef, ((V)(((50D + (((sx_1787 + (ToNum(GetC(a_1765, "side", ref _ic1808[1047])) * ToNum((!GetC(D_991, "tubeOut", ref _ic1808[1049]).IsNullish ? GetC(D_991, "tubeOut", ref _ic1808[1048]) : ((V)(3D)))))) - 50D) * cya_1008)) + (4D * sya_1009)))), sy0_1788);
Pw_1799 = Call(glob_1028, V.Undef, ((V)(PX_1797)), cy_1784);
mx_1800 = (ToNum(Add(Sw_1798.Get(0), GetI(Pw_1799, 0))) / 2D);
my_1801 = (ToNum(Add(Sw_1798.Get(1), GetI(Pw_1799, 1))) / 2D);
tx_1802 = (ToNum(GetI(Pw_1799, 0)) - ToNum(Sw_1798.Get(0)));
ty_1803 = (ToNum(GetI(Pw_1799, 1)) - ToNum(Sw_1798.Get(1)));
tl_1804 = (((V)(Hypot(tx_1802, ty_1803))) is var _t1866 && Truthy(_t1866) ? _t1866 : ((V)(1D)));
nx_1805 = ((-ty_1803) / ToNum(tl_1804));
ny_1806 = (tx_1802 / ToNum(tl_1804));
if (((nx_1805 * ToNum(GetC(a_1765, "side", ref _ic1808[1050]))) < 0D)) {
nx_1805 = (-nx_1805);
ny_1806 = (-ny_1806);
}
bu_1807 = (Max(0D, (ToNum(tl_1804) - 10D)) * 0.18);
Call(set_1050, V.Undef, GetK(GetC(E_993, "armT", ref _ic1808[1051]), i_1766), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H408(ToNum(Sw_1798.Get(0)))).S(" ").N(H408(ToNum(Sw_1798.Get(1)))).S(" Q").N(H408((mx_1800 + (nx_1805 * bu_1807)))).S(" ").N(H408((my_1801 + (ny_1806 * bu_1807)))).S(" ").N(H408(ToNum(GetI(Pw_1799, 0)))).S(" ").N(H408(ToNum(GetI(Pw_1799, 1)))).End())));
Call(set_1050, V.Undef, GetK(GetC(E_993, "armT", ref _ic1808[1052]), i_1766), ((V)("stroke-width")), ((V)(H408((9.5 * System.Math.Sqrt(((1D + (sq_1022 * 0.4)) * sy_1023)))))));
Call(set_1050, V.Undef, GetK(GetC(E_993, "armT", ref _ic1808[1053]), i_1766), ((V)("opacity")), ((V)(H408(H402(((len_1791 - 8D) / 2.5))))));
SetK(GetC(I_988, "W", ref _ic1808[1054]), ((V)((Truthy(Lf_1768) ? "pawL" : "pawR"))), Pw_1799);
return default;
}, 2, "", true));
}
{
V b_1867 = default;
double wa_1868 = 0;
double cu_1869 = 0;
double dnk_1870 = 0;
V T3_1871 = default;
V sp3_1872 = default;
double tw_1873 = 0;
b_1867 = GetI(GetC(R_992, "tail", ref _ic1074[1056]), 0);
wa_1868 = (ToNum(GetC(P_989, "wag", ref _ic1074[1057])) * D2R_11);
cu_1869 = ((ToNum(GetC(P_989, "curl", ref _ic1074[1058])) * 40D) * D2R_11);
dnk_1870 = ((SEqS(GetC(I_988, "key", ref _ic1074[1060]), "mittens") || SEqS(GetC(I_988, "key", ref _ic1074[1061]), "duchess")) ? (H404((ToNum((GetC(P_989, "wd", ref _ic1074[1059]) is var _t1874 && Truthy(_t1874) ? _t1874 : ((V)(0D)))) * 1.6), 0D, 1D) * 1.4) : 0D);
T3_1871 = (!(!(Truthy(GetC(D_991, "tail3", ref _ic1074[1062])))) ? V.True : V.False);
sp3_1872 = InvokeC(GetC(R_992, "tail", ref _ic1074[1064]), "map", ref _mc1306[145], FnTup((V _arrowThis1890, int _argc1875, V _a1877, V _a1878, V _a1879, V _a1880, V[] _rest1876) => {
IC[] _ic1904 = _ic;
double th_1891 = 0;
double c_1892 = 0;
double sn_1893 = 0;
double vx_1894 = 0;
double vy_1895 = 0;
double X_1896 = 0;
V Y_1897 = default;
V Z_1898 = default;
V x_1883 = default;
V y_1885 = default;
V s_1887 = default;
V z_1889 = default;
{ V _t1881 = ListOf(_a1877);
{ V _t1882 = GetIdx(_t1881, 0D);
x_1883 = _t1882; }
{ V _t1884 = GetIdx(_t1881, 1D);
y_1885 = _t1884; }
{ V _t1886 = GetIdx(_t1881, 2D);
s_1887 = _t1886; }
{ V _t1888 = GetIdx(_t1881, 3D);
z_1889 = _t1888; }
}
th_1891 = ((((Truthy(T3_1871) ? (wa_1868 * 0.3) : wa_1868) * Pow(ToNum(s_1887), 1.2)) - (cu_1869 * Pow(ToNum(s_1887), 1.6))) + (dnk_1870 * Pow(ToNum(s_1887), 1.1)));
c_1892 = FdLibm.Cos(th_1891);
sn_1893 = FdLibm.Sin(th_1891);
vx_1894 = (ToNum(x_1883) - ToNum(GetI(b_1867, 0)));
vy_1895 = (ToNum(y_1885) - ToNum(GetI(b_1867, 1)));
X_1896 = (ToNum(Add(GetI(b_1867, 0), ((V)((vx_1894 * c_1892))))) - (vy_1895 * sn_1893));
Y_1897 = Add(Add(GetI(b_1867, 1), ((V)((vx_1894 * sn_1893)))), ((V)((vy_1895 * c_1892))));
Z_1898 = z_1889;
if (Truthy(T3_1871)) {
double ty_1899 = 0;
double cw_1900 = 0;
double sw_1901 = 0;
double ux_1902 = 0;
double uz_1903 = 0;
ty_1899 = ((wa_1868 * ToNum((GetC(D_991, "tailWag", ref _ic1904[1063]) is var _t1905 && Truthy(_t1905) ? _t1905 : ((V)(1.3))))) * Pow(ToNum(s_1887), 1.1));
cw_1900 = FdLibm.Cos(ty_1899);
sw_1901 = FdLibm.Sin(ty_1899);
ux_1902 = (X_1896 - ToNum(GetI(b_1867, 0)));
uz_1903 = (ToNum(Z_1898) - ToNum(GetI(b_1867, 3)));
X_1896 = (ToNum(Add(GetI(b_1867, 0), ((V)((ux_1902 * cw_1900))))) - (uz_1903 * sw_1901));
Z_1898 = Add(Add(GetI(b_1867, 3), ((V)((ux_1902 * sw_1901)))), ((V)((uz_1903 * cw_1900))));
}
return CallT(byw_1048, V.Undef, ((V)(X_1896)), Y_1897, Z_1898);
return default;
}, 1, "", true));
tw_1873 = (ToNum((GetC(D_991, "tailK", ref _ic1074[1065]) is var _t1906 && Truthy(_t1906) ? _t1906 : ((V)(7D)))) * System.Math.Sqrt(((1D + (sq_1022 * 0.5)) * sy_1023)));
Call(set_1050, V.Undef, GetC(E_993, "tail", ref _ic1074[1066]), ((V)("d")), Call(smoothD_33, V.Undef, sp3_1872));
Call(set_1050, V.Undef, GetC(E_993, "tailH", ref _ic1074[1067]), ((V)("d")), Call(smoothD_33, V.Undef, InvokeC(InvokeC(sp3_1872, "slice", ref _mc1306[146], ((V)(0D)), ((V)((-1D)))), "map", ref _mc1306[147], FnTup((V _arrowThis1914, int _argc1907, V p_1913, V _a1910, V _a1911, V _a1912, V[] _rest1908) => {
return new Tup(((V)((ToNum(GetI(p_1913, 0)) - (tw_1873 * 0.16)))), ((V)((ToNum(GetI(p_1913, 1)) - (tw_1873 * 0.18)))));
}, 1, "", true))));
Call(set_1050, V.Undef, GetC(E_993, "tailH", ref _ic1074[1068]), ((V)("stroke-width")), ((V)(H408((((tw_1873 * ToNum((GetC(D_991, "tailW", ref _ic1074[1069]) is var _t1915 && Truthy(_t1915) ? _t1915 : ((V)(7D))))) / 7D) * ToNum((GetC(D_991, "tailHLW", ref _ic1074[1070]) is var _t1916 && Truthy(_t1916) ? _t1916 : ((V)(0.3)))))))));
if (Truthy(GetC(E_993, "tailF", ref _ic1074[1071]))) {
V wb_1917 = default;
V wt_1918 = default;
V n_1919 = default;
V hwAt_1920 = default;
V NR_1921 = default;
double dn_1922 = 0;
V L_1923 = default;
V Rr_1924 = default;
V tp_1925 = default;
V tq_1926 = default;
double ux_1927 = 0;
double uy_1928 = 0;
V ul_1929 = default;
V hT_1930 = default;
V cap_1931 = default;
V s0_1932 = default;
V s1_1933 = default;
double vx0_1934 = 0;
double vy0_1935 = 0;
V vl0_1936 = default;
V h0_1937 = default;
double nx0_1938 = 0;
double ny0_1939 = 0;
V @base_1940 = default;
V fd_1941 = default;
V mid_1942 = default;
V Rx_1943 = default;
{ V _t1944 = GetC(D_991, "tailTaper", ref _ic1074[1072]);
{ V _t1945 = ListOf(_t1944);
{ V _t1946 = GetIdx(_t1945, 0D);
wb_1917 = _t1946; }
{ V _t1947 = GetIdx(_t1945, 1D);
wt_1918 = _t1947; }
} }
n_1919 = GetLen(sp3_1872);
hwAt_1920 = Fn((V _arrowThis1955, int _argc1948, V i_1954, V _a1951, V _a1952, V _a1953, V[] _rest1949) => {
return ((V)(((tw_1873 * ToNum(Add(wb_1917, ((V)(((ToNum(wt_1918) - ToNum(wb_1917)) * Pow((ToNum(i_1954) / (ToNum(n_1919) - 1D)), 0.85))))))) * (1D + (0.14 * (1D - H402(((ToNum(i_1954) / (ToNum(n_1919) - 1D)) / 0.3))))))));
}, 1, "", true);
NR_1921 = InvokeC(sp3_1872, "map", ref _mc1306[148], FnTup((V _arrowThis1964, int _argc1956, V p_1962, V i_1963, V _a1960, V _a1961, V[] _rest1957) => {
V a_1965 = default;
V b_1966 = default;
double dx_1967 = 0;
double dy_1968 = 0;
V l_1969 = default;
a_1965 = GetIdx(sp3_1872, Max(0D, (ToNum(i_1963) - 1D)));
b_1966 = GetIdx(sp3_1872, Min((ToNum(n_1919) - 1D), ToNum(Add(i_1963, ((V)(1D))))));
dx_1967 = (ToNum(GetI(b_1966, 0)) - ToNum(GetI(a_1965, 0)));
dy_1968 = (ToNum(GetI(b_1966, 1)) - ToNum(GetI(a_1965, 1)));
l_1969 = (((V)(Hypot(dx_1967, dy_1968))) is var _t1970 && Truthy(_t1970) ? _t1970 : ((V)(1D)));
return new Tup(((V)(((-dy_1968) / ToNum(l_1969)))), ((V)((dx_1967 / ToNum(l_1969)))));
return default;
}, 2, "", true));
dn_1922 = (GeN(InvokeC(NR_1921, "reduce", ref _mc1306[149], Fn((V _arrowThis1979, int _argc1971, V q_1977, V v_1978, V _a1975, V _a1976, V[] _rest1972) => {
return Add(q_1977, GetI(v_1978, 1));
}, 2, "", true), ((V)(0D))), 0D) ? 1D : (-1D));
L_1923 = InvokeC(sp3_1872, "map", ref _mc1306[150], FnTup((V _arrowThis1988, int _argc1980, V p_1986, V i_1987, V _a1984, V _a1985, V[] _rest1981) => {
return new Tup(((V)((ToNum(GetI(p_1986, 0)) - ((ToNum(GetI(GetK(NR_1921, i_1987), 0)) * ToNum(Call(hwAt_1920, V.Undef, i_1987))) * dn_1922)))), ((V)((ToNum(GetI(p_1986, 1)) - ((ToNum(GetI(GetK(NR_1921, i_1987), 1)) * ToNum(Call(hwAt_1920, V.Undef, i_1987))) * dn_1922)))));
}, 2, "", true));
Rr_1924 = InvokeC(sp3_1872, "map", ref _mc1306[151], FnTup((V _arrowThis1997, int _argc1989, V p_1995, V i_1996, V _a1993, V _a1994, V[] _rest1990) => {
return new Tup(Add(GetI(p_1995, 0), ((V)(((ToNum(GetI(GetK(NR_1921, i_1996), 0)) * ToNum(Call(hwAt_1920, V.Undef, i_1996))) * dn_1922)))), Add(GetI(p_1995, 1), ((V)(((ToNum(GetI(GetK(NR_1921, i_1996), 1)) * ToNum(Call(hwAt_1920, V.Undef, i_1996))) * dn_1922)))));
}, 2, "", true));
tp_1925 = GetIdx(sp3_1872, (ToNum(n_1919) - 1D));
tq_1926 = GetIdx(sp3_1872, (ToNum(n_1919) - 2D));
ux_1927 = (ToNum(GetI(tp_1925, 0)) - ToNum(GetI(tq_1926, 0)));
uy_1928 = (ToNum(GetI(tp_1925, 1)) - ToNum(GetI(tq_1926, 1)));
ul_1929 = (((V)(Hypot(ux_1927, uy_1928))) is var _t1998 && Truthy(_t1998) ? _t1998 : ((V)(1D)));
hT_1930 = Call(hwAt_1920, V.Undef, ((V)((ToNum(n_1919) - 1D))));
cap_1931 = InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "map", ref _mc1306[152], FnTup((V _arrowThis2006, int _argc1999, V f_2005, V _a2002, V _a2003, V _a2004, V[] _rest2000) => {
double t_2007 = 0;
double nx_2008 = 0;
double ny_2009 = 0;
t_2007 = (ToNum(f_2005) * System.Math.PI);
nx_2008 = (ToNum(GetI(GetIdx(NR_1921, (ToNum(n_1919) - 1D)), 0)) * dn_1922);
ny_2009 = (ToNum(GetI(GetIdx(NR_1921, (ToNum(n_1919) - 1D)), 1)) * dn_1922);
return new Tup(Add(GetI(tp_1925, 0), ((V)(((((ux_1927 / ToNum(ul_1929)) * FdLibm.Sin(t_2007)) - (nx_2008 * FdLibm.Cos(t_2007))) * ToNum(hT_1930))))), Add(GetI(tp_1925, 1), ((V)(((((uy_1928 / ToNum(ul_1929)) * FdLibm.Sin(t_2007)) - (ny_2009 * FdLibm.Cos(t_2007))) * ToNum(hT_1930))))));
return default;
}, 1, "", true));
s0_1932 = GetI(sp3_1872, 0);
s1_1933 = GetI(sp3_1872, 2);
vx0_1934 = (ToNum(GetI(s1_1933, 0)) - ToNum(GetI(s0_1932, 0)));
vy0_1935 = (ToNum(GetI(s1_1933, 1)) - ToNum(GetI(s0_1932, 1)));
vl0_1936 = (((V)(Hypot(vx0_1934, vy0_1935))) is var _t2010 && Truthy(_t2010) ? _t2010 : ((V)(1D)));
h0_1937 = Call(hwAt_1920, V.Undef, ((V)(0D)));
nx0_1938 = (ToNum(GetI(GetI(NR_1921, 0), 0)) * dn_1922);
ny0_1939 = (ToNum(GetI(GetI(NR_1921, 0), 1)) * dn_1922);
@base_1940 = InvokeC(Arr(((V)(0.2)), ((V)(0.4)), ((V)(0.6)), ((V)(0.8))), "map", ref _mc1306[153], FnTup((V _arrowThis2018, int _argc2011, V f_2017, V _a2014, V _a2015, V _a2016, V[] _rest2012) => {
double t_2019 = 0;
t_2019 = (ToNum(f_2017) * System.Math.PI);
return new Tup(Add(GetI(s0_1932, 0), ((V)((((nx0_1938 * FdLibm.Cos(t_2019)) - (((vx0_1934 / ToNum(vl0_1936)) * FdLibm.Sin(t_2019)) * 0.55)) * ToNum(h0_1937))))), Add(GetI(s0_1932, 1), ((V)((((ny0_1939 * FdLibm.Cos(t_2019)) - (((vy0_1935 / ToNum(vl0_1936)) * FdLibm.Sin(t_2019)) * 0.55)) * ToNum(h0_1937))))));
return default;
}, 1, "", true));
fd_1941 = Call(closedD_36, V.Undef, InvokeC(L_1923, "concat", ref _mc1306[156], cap_1931, InvokeC(InvokeC(Rr_1924, "slice", ref _mc1306[154]), "reverse", ref _mc1306[155]), @base_1940));
Call(set_1050, V.Undef, GetC(E_993, "tailF", ref _ic1074[1073]), ((V)("d")), fd_1941);
Call(set_1050, V.Undef, GetC(E_993, "tailSC", ref _ic1074[1074]), ((V)("d")), fd_1941);
mid_1942 = InvokeC(sp3_1872, "map", ref _mc1306[157], FnTup((V _arrowThis2028, int _argc2020, V p_2026, V i_2027, V _a2024, V _a2025, V[] _rest2021) => {
return new Tup(Add(GetI(p_2026, 0), ((V)((((ToNum(GetI(GetK(NR_1921, i_2027), 0)) * ToNum(Call(hwAt_1920, V.Undef, i_2027))) * dn_1922) * 0.25)))), Add(GetI(p_2026, 1), ((V)((((ToNum(GetI(GetK(NR_1921, i_2027), 1)) * ToNum(Call(hwAt_1920, V.Undef, i_2027))) * dn_1922) * 0.25)))));
}, 2, "", true));
Rx_1943 = InvokeC(sp3_1872, "map", ref _mc1306[158], FnTup((V _arrowThis2037, int _argc2029, V p_2035, V i_2036, V _a2033, V _a2034, V[] _rest2030) => {
return new Tup(Add(GetI(p_2035, 0), ((V)((((ToNum(GetI(GetK(NR_1921, i_2036), 0)) * ToNum(Call(hwAt_1920, V.Undef, i_2036))) * dn_1922) * 1.5)))), Add(GetI(p_2035, 1), ((V)((((ToNum(GetI(GetK(NR_1921, i_2036), 1)) * ToNum(Call(hwAt_1920, V.Undef, i_2036))) * dn_1922) * 1.5)))));
}, 2, "", true));
Call(set_1050, V.Undef, GetC(E_993, "tailS", ref _ic1074[1075]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC(InvokeC(mid_1942, "slice", ref _mc1306[161], ((V)(1D)), ((V)((ToNum(n_1919) - 1D)))), "concat", ref _mc1306[162], InvokeC(InvokeC(Rx_1943, "slice", ref _mc1306[159], ((V)(1D)), ((V)((ToNum(n_1919) - 1D)))), "reverse", ref _mc1306[160]))));
InvokeC(InvokeC(Arr(GetC(E_993, "tail", ref _ic1074[1079]), GetC(E_993, "tailH", ref _ic1074[1080])), "concat", ref _mc1306[163], GetC(E_993, "tailT", ref _ic1074[1078])), "forEach", ref _mc1306[164], Fn((V _arrowThis2045, int _argc2038, V e_2044, V _a2041, V _a2042, V _a2043, V[] _rest2039) => {
IC[] _ic2046 = _ic;
return SetC(GetC(e_2044, "style", ref _ic2046[1076]), "display", ((V)("none")), ref _ic2046[1077]);
}, 1, "", true));
}
if (Truthy(GetC(E_993, "tailT", ref _ic1074[1081]))) {
V r0_2047 = default;
V r1_2048 = default;
double dx_2049 = 0;
double dy_2050 = 0;
V dl_2051 = default;
if (!(Truthy(T3_1871))) {
InvokeC(Arr(Arr(((V)(1.55)), ((V)(6D))), Arr(((V)(1.25)), ((V)(10D)))), "forEach", ref _mc1306[166], Fn((V _arrowThis2064, int _argc2052, V _a2054, V i_2058, V _a2056, V _a2057, V[] _rest2053) => {
MC[] _mc2066 = _mc;
IC[] _ic2065 = _ic;
V k_2061 = default;
V n_2063 = default;
{ V _t2059 = ListOf(_a2054);
{ V _t2060 = GetIdx(_t2059, 0D);
k_2061 = _t2060; }
{ V _t2062 = GetIdx(_t2059, 1D);
n_2063 = _t2062; }
}
Call(set_1050, V.Undef, GetK(GetC(E_993, "tailT", ref _ic2065[1082]), i_2058), ((V)("d")), Call(smoothD_33, V.Undef, InvokeC(sp3_1872, "slice", ref _mc2066[165], ((V)(0D)), n_2063)));
Call(set_1050, V.Undef, GetK(GetC(E_993, "tailT", ref _ic2065[1083]), i_2058), ((V)("stroke-width")), ((V)(H408((tw_1873 * ToNum(k_2061))))));
return default;
}, 2, "", true));
} else {
InvokeC(GetC(E_993, "tailT", ref _ic1074[1084]), "forEach", ref _mc1306[167], Fn((V _arrowThis2074, int _argc2067, V e_2073, V _a2070, V _a2071, V _a2072, V[] _rest2068) => {
return Call(set_1050, V.Undef, e_2073, ((V)("opacity")), ((V)(0D)));
}, 1, "", true));
}
r0_2047 = GetI(sp3_1872, 0);
r1_2048 = GetI(sp3_1872, 2);
dx_2049 = (ToNum(GetI(r1_2048, 0)) - ToNum(GetI(r0_2047, 0)));
dy_2050 = (ToNum(GetI(r1_2048, 1)) - ToNum(GetI(r0_2047, 1)));
dl_2051 = (((V)(Hypot(dx_2049, dy_2050))) is var _t2075 && Truthy(_t2075) ? _t2075 : ((V)(1D)));
Call(set_1050, V.Undef, GetC(E_993, "tailB", ref _ic1074[1085]), ((V)("cx")), ((V)(H408(ToNum(Add(GetI(r0_2047, 0), ((V)((((dx_2049 / ToNum(dl_2051)) * tw_1873) * 0.3)))))))));
Call(set_1050, V.Undef, GetC(E_993, "tailB", ref _ic1074[1086]), ((V)("cy")), ((V)(H408(ToNum(Add(GetI(r0_2047, 1), ((V)((((dy_2050 / ToNum(dl_2051)) * tw_1873) * 0.3)))))))));
Call(set_1050, V.Undef, GetC(E_993, "tailB", ref _ic1074[1087]), ((V)("rx")), ((V)(H408((tw_1873 * 1.12)))));
Call(set_1050, V.Undef, GetC(E_993, "tailB", ref _ic1074[1088]), ((V)("ry")), ((V)(H408((tw_1873 * 0.95)))));
Call(set_1050, V.Undef, GetC(E_993, "tailB", ref _ic1074[1089]), ((V)("opacity")), ((V)((Truthy(T3_1871) ? 0D : H408(H402((((-0.15) - cyb_1011) / 0.5)))))));
}
if (Truthy(GetC(D_991, "tail", ref _ic1074[1090]))) {
SetC(keys_1056, "tail", (Truthy(T3_1871) ? Call(bywZ_1049, V.Undef, ((V)(64D)), ((V)((-22D)))) : Call(bywZ_1049, V.Undef, ((V)(66D)), ((V)((-12D))))), ref _ic1074[1091]);
}
SetC(keys_1056, "collar", ((V)(1.5)), ref _ic1074[1092]);
if (Truthy(GetC(D_991, "mane", ref _ic1074[1093]))) {
SetC(keys_1056, "mane", ((V)((-30D))), ref _ic1074[1094]);
SetC(keys_1056, "maneF", ((V)(1.3)), ref _ic1074[1095]);
if (Truthy(GetC(E_993, "coat", ref _ic1074[1096]))) {
SetC(keys_1056, "coatB", ((V)(0.6)), ref _ic1074[1097]);
}
}
if (Truthy(GetC(D_991, "pup", ref _ic1074[1098]))) {
SetC(keys_1056, "pup", ((V)(12D)), ref _ic1074[1099]);
}
SetC(GetC(I_988, "W", ref _ic1074[1100]), "tail", GetIdx(sp3_1872, (ToNum(GetLen(sp3_1872)) - 1D)), ref _ic1074[1101]);
}
MZ_1057 = (GetC(D_991, "muzzle", ref _ic1074[1102]) is var _t2076 && Truthy(_t2076) ? _t2076 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D))));
Call(set_1050, V.Undef, GetC(E_993, "muzzle", ref _ic1074[1103]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "muzzle", ref _ic1074[1104]), face_1038));
Call(set_1050, V.Undef, GetC(E_993, "muzzle", ref _ic1074[1105]), ((V)("opacity")), ((V)(H408(ToNum(Call(zc_1042, V.Undef, GetI(MZ_1057, 0), GetI(MZ_1057, 1)))))));
if (Truthy(GetC(E_993, "tufts", ref _ic1074[1106]))) {
InvokeC(GetC(D_991, "tufts", ref _ic1074[1125]), "forEach", ref _mc1306[173], Fn((V _arrowThis2085, int _argc2077, V T_2083, V i_2084, V _a2081, V _a2082, V[] _rest2078) => {
MC[] _mc2135 = _mc;
IC[] _ic2115 = _ic;
V cx_2086 = default;
V cy_2087 = default;
double dx_2088 = 0;
double dy_2089 = 0;
double q_2090 = 0;
double z0_2091 = 0;
double th0_2092 = 0;
double thN_2093 = 0;
double th_2094 = 0;
double fxs_2095 = 0;
double lf_2096 = 0;
Tup C0_2097 = default;
double hr2_2098 = 0;
double c2_2099 = 0;
double s2_2100 = 0;
double ct_2101 = 0;
V el_2102 = default;
V eb_2103 = default;
V TM_2104 = default;
V td_2105 = default;
Tup Hc_2106 = default;
double dC_2107 = 0;
V tr_2108 = default;
double f_2109 = 0;
double rho_2110 = 0;
double Rg_2111 = 0;
double ky_2112 = 0;
double o1_2113 = 0;
{ V _t2114 = GetC(T_2083, "c", ref _ic2115[1107]);
{ V _t2116 = ListOf(_t2114);
{ V _t2117 = GetIdx(_t2116, 0D);
cx_2086 = _t2117; }
{ V _t2118 = GetIdx(_t2116, 1D);
cy_2087 = _t2118; }
} }
dx_2088 = (ToNum(cx_2086) - ToNum(HX_996));
dy_2089 = (ToNum(cy_2087) - ToNum(HY_997));
q_2090 = ((1D - ((dx_2088 / ToNum(SR_999)) * (dx_2088 / ToNum(SR_999)))) - ((dy_2089 / ToNum(SRY_1001)) * (dy_2089 / ToNum(SRY_1001))));
z0_2091 = (ToNum(SR_999) * System.Math.Sqrt(Max(0.02, q_2090)));
th0_2092 = FdLibm.Atan2(dx_2088, z0_2091);
thN_2093 = (th0_2092 * 0.55);
th_2094 = (th0_2092 + yh_1006);
fxs_2095 = ((0.64 + (0.36 * H404(FdLibm.Cos((thN_2093 + yh_1006)), 0D, 1D))) / (0.64 + (0.36 * FdLibm.Cos(thN_2093))));
lf_2096 = (1D + (ToNum((GetC(T_2083, "lift", ref _ic2115[1108]) is var _t2119 && Truthy(_t2119) ? _t2119 : ((V)(0D)))) / ToNum(SR_999)));
C0_2097 = ((lf_2096 > 1D) ? CallT(sph_1036, V.Undef, Add(HX_996, ((V)((dx_2088 * lf_2096)))), Add(HY_997, ((V)((dy_2089 * lf_2096)))), ((V)((z0_2091 * lf_2096)))) : CallT(sph_1036, V.Undef, cx_2086, cy_2087));
hr2_2098 = ((ToNum(GetC(P_989, "htilt", ref _ic2115[1109])) * D2R_11) * 0.6);
c2_2099 = FdLibm.Cos(hr2_2098);
s2_2100 = FdLibm.Sin(hr2_2098);
ct_2101 = FdLibm.Cos(th_2094);
el_2102 = GetK(GetC(E_993, "tufts", ref _ic2115[1110]), i_2084);
eb_2103 = GetK(GetC(E_993, "tuftsB", ref _ic2115[1111]), i_2084);
TM_2104 = FnTup((V _arrowThis2128, int _argc2120, V x_2126, V y_2127, V _a2124, V _a2125, V[] _rest2121) => {
double lx_2129 = 0;
double ly_2130 = 0;
lx_2129 = ((ToNum(x_2126) - ToNum(cx_2086)) * fxs_2095);
ly_2130 = (ToNum(y_2127) - ToNum(cy_2087));
return new Tup(((V)((ToNum(Add(C0_2097.Get(0), ((V)((lx_2129 * c2_2099))))) - (ly_2130 * s2_2100)))), Add(Add(C0_2097.Get(1), ((V)((lx_2129 * s2_2100)))), ((V)((ly_2130 * c2_2099)))));
return default;
}, 2, "", true);
td_2105 = Call(toD_32, V.Undef, GetK(GetC(R_992, "tufts", ref _ic2115[1112]), i_2084), TM_2104);
Call(set_1050, V.Undef, el_2102, ((V)("d")), td_2105);
Call(set_1050, V.Undef, eb_2103, ((V)("d")), td_2105);
SetK((GetC(I_988, "tuftMap", ref _ic2115[1113]) is var _t2131 && Truthy(_t2131) ? _t2131 : SetC(I_988, "tuftMap", Arr(), ref _ic2115[1114])), i_2084, TM_2104);
if (Truthy((GetC(E_993, "tuftsW", ref _ic2115[1115]) is var _t2132 && !Truthy(_t2132) ? _t2132 : GetK(GetC(E_993, "tuftsW", ref _ic2115[1116]), i_2084)))) {
V Wt_2133 = default;
Wt_2133 = GetC(T_2083, "white", ref _ic2115[1117]);
Call(set_1050, V.Undef, GetK(GetC(E_993, "tuftsW", ref _ic2115[1118]), i_2084), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2086, GetI(Wt_2133, 0)), Add(cy_2087, GetI(Wt_2133, 1)), GetI(Wt_2133, 2), GetI(Wt_2133, 2), ((V)(0D)), ((V)(10D))), TM_2104));
}
Hc_2106 = CallT(headT_1034, V.Undef, HX_996, HY_997);
dC_2107 = Hypot((ToNum(C0_2097.Get(0)) - ToNum(Hc_2106.Get(0))), (ToNum(C0_2097.Get(1)) - ToNum(Hc_2106.Get(1))));
tr_2108 = (GetC(T_2083, "r", ref _ic2115[1119]) is var _t2134 && Truthy(_t2134) ? _t2134 : ((V)(9.5)));
f_2109 = H402(((0.26 - ct_2101) / 0.52));
rho_2110 = ((dC_2107 - ToNum(tr_2108)) + ((f_2109 * 2D) * ToNum(tr_2108)));
Rg_2111 = 60D;
ky_2112 = (ToNum(SRY_1001) / ToNum(SR_999));
Call(set_1050, V.Undef, GetC(el_2102, "_g", ref _ic2115[1120]), ((V)("cx")), ((V)(H408(ToNum(Hc_2106.Get(0))))));
Call(set_1050, V.Undef, GetC(el_2102, "_g", ref _ic2115[1121]), ((V)("cy")), ((V)(H408(ToNum(Hc_2106.Get(1))))));
Call(set_1050, V.Undef, GetC(el_2102, "_g", ref _ic2115[1122]), ((V)("gradientTransform")), ((V)(JsStrBuf.Begin().S("translate(").N(H408(ToNum(Hc_2106.Get(0)))).S(" ").N(H408(ToNum(Hc_2106.Get(1)))).S(") scale(1 ").V(InvokeC(((V)(ky_2112)), "toFixed", ref _mc2135[168], ((V)(4D)))).S(") translate(").N(H408((-ToNum(Hc_2106.Get(0))))).S(" ").N(H408((-ToNum(Hc_2106.Get(1))))).S(")").End())));
o1_2113 = ((f_2109 > 0.001) ? H404((rho_2110 / Rg_2111), 0D, 1D) : 0D);
InvokeC(GetI(GetC(el_2102, "_s", ref _ic2115[1123]), 0), "setAttribute", ref _mc2135[170], ((V)("offset")), InvokeC(((V)(o1_2113)), "toFixed", ref _mc2135[169], ((V)(4D))));
InvokeC(GetI(GetC(el_2102, "_s", ref _ic2115[1124]), 1), "setAttribute", ref _mc2135[172], ((V)("offset")), InvokeC(((V)(((f_2109 > 0.001) ? H404(((rho_2110 + 1.8) / Rg_2111), 0D, 1D) : 0D))), "toFixed", ref _mc2135[171], ((V)(4D))));
Call(set_1050, V.Undef, el_2102, ((V)("opacity")), ((V)(1D)));
Call(set_1050, V.Undef, eb_2103, ((V)("opacity")), ((V)(H408(H402(((ct_2101 + 0.95) / 0.25))))));
return default;
}, 2, "", true));
}
InvokeC((GetC(E_993, "fx", ref _ic1074[1140]) is var _t2152 && Truthy(_t2152) ? _t2152 : Arr()), "forEach", ref _mc1306[174], Fn((V _arrowThis2144, int _argc2136, V el_2142, V i_2143, V _a2140, V _a2141, V[] _rest2137) => {
IC[] _ic2147 = _ic;
V fe_2145 = default;
V big_2146 = default;
fe_2145 = GetK(GetC(D_991, "faceExtra", ref _ic2147[1126]), i_2143);
big_2146 = (GetC(R_992, "fxBig", ref _ic2147[1127]) is var _t2148 && !Truthy(_t2148) ? _t2148 : GetK(GetC(R_992, "fxBig", ref _ic2147[1128]), i_2143));
Call(set_1050, V.Undef, el_2142, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_992, "fx", ref _ic2147[1129]), i_2143), (Truthy(GetC(fe_2145, "gloss", ref _ic2147[1132])) ? headT_1034 : (Truthy(GetC(fe_2145, "hug", ref _ic2147[1131])) ? hugF_1047 : (Truthy((big_2146 is var _t2149 && !Truthy(_t2149) ? _t2149 : (!(Truthy(GetC(fe_2145, "sph", ref _ic2147[1130]))) ? V.True : V.False))) ? wrapF_1040 : face_1038)))));
Call(set_1050, V.Undef, el_2142, ((V)("opacity")), ((V)(H408((ToNum((GetC(fe_2145, "op", ref _ic2147[1133]) is var _t2150 && Truthy(_t2150) ? _t2150 : ((V)(1D)))) * ToNum((Truthy(GetC(fe_2145, "gloss", ref _ic2147[1139])) ? ((V)(1D)) : (Truthy(GetC(fe_2145, "hug", ref _ic2147[1138])) ? Call(zc_1042, V.Undef, HX_996, GetI(GetK(GetC(R_992, "fxC", ref _ic2147[1134]), i_2143), 1)) : (Truthy((big_2146 is var _t2151 && !Truthy(_t2151) ? _t2151 : (!(Truthy(GetC(fe_2145, "sph", ref _ic2147[1137]))) ? V.True : V.False))) ? ((V)(1D)) : Call(zc_1042, V.Undef, GetI(GetK(GetC(R_992, "fxC", ref _ic2147[1135]), i_2143), 0), GetI(GetK(GetC(R_992, "fxC", ref _ic2147[1136]), i_2143), 1)))))))))));
return default;
}, 2, "", true));
Call(set_1050, V.Undef, GetC(E_993, "stripes", ref _ic1074[1141]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "stripes", ref _ic1074[1142]), face_1038));
Call(set_1050, V.Undef, GetC(E_993, "stripes", ref _ic1074[1143]), ((V)("opacity")), ((V)(H408(ToNum(Call(zc_1042, V.Undef, ((V)(50D)), ((V)(21D))))))));
Call(set_1050, V.Undef, GetC(E_993, "back", ref _ic1074[1144]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "back", ref _ic1074[1145]), FnTup((V _arrowThis2161, int _argc2153, V x_2159, V y_2160, V _a2157, V _a2158, V[] _rest2154) => {
return CallT(sph_1036, V.Undef, x_2159, y_2160, ((V)("b")));
}, 2, "", true)));
Call(set_1050, V.Undef, GetC(E_993, "back", ref _ic1074[1146]), ((V)("opacity")), ((V)(H408(ToNum(Call(zc_1042, V.Undef, (Truthy(GetC(D_991, "backAt", ref _ic1074[1148])) ? GetI(GetC(D_991, "backAt", ref _ic1074[1147]), 0) : ((V)(50D))), (Truthy(GetC(D_991, "backAt", ref _ic1074[1150])) ? GetI(GetC(D_991, "backAt", ref _ic1074[1149]), 1) : ((V)(23D))), ((V)("b"))))))));
if (Truthy(GetC(E_993, "snout", ref _ic1074[1151]))) {
V S0_2162 = default;
V la_2163 = default;
V lb_2164 = default;
V lc_2165 = default;
double dx_2166 = 0;
double dy_2167 = 0;
double q_2168 = 0;
V z0_2169 = default;
V pv_2170 = default;
V dep_2171 = default;
Tup C_2172 = default;
V ux_2173 = default;
V A_2174 = default;
double sv_2175 = 0;
double svv_2176 = 0;
V N0_2177 = default;
V nz_2178 = default;
double ny_2179 = 0;
Tup NC_2180 = default;
V na_2181 = default;
V nb_2182 = default;
V nc_2183 = default;
Tup HC_2184 = default;
S0_2162 = GetC(D_991, "snout", ref _ic1074[1152]);
{ V _t2185 = GetC(S0_2162, "r", ref _ic1074[1153]);
{ V _t2186 = ListOf(_t2185);
{ V _t2187 = GetIdx(_t2186, 0D);
la_2163 = _t2187; }
{ V _t2188 = GetIdx(_t2186, 1D);
lb_2164 = _t2188; }
{ V _t2189 = GetIdx(_t2186, 2D);
lc_2165 = _t2189; }
} }
dx_2166 = (ToNum(GetI(GetC(S0_2162, "c", ref _ic1074[1154]), 0)) - ToNum(HX_996));
dy_2167 = (ToNum(GetI(GetC(S0_2162, "c", ref _ic1074[1155]), 1)) - ToNum(HY_997));
q_2168 = ((1D - Pow((dx_2166 / ToNum(SR_999)), 2D)) - Pow((dy_2167 / ToNum(SRY_1001)), 2D));
z0_2169 = Add(((V)(((q_2168 > 0D) ? (ToNum(SR_999) * System.Math.Sqrt(q_2168)) : 0D))), (GetC(S0_2162, "out", ref _ic1074[1156]) is var _t2190 && Truthy(_t2190) ? _t2190 : ((V)(0D))));
pv_2170 = FnTup((V _arrowThis2200, int _argc2191, V x_2197, V y_2198, V z_2199, V _a2196, V[] _rest2192) => {
double z1_2201 = 0;
z1_2201 = (((-ToNum(x_2197)) * syh_1014) + (ToNum(z_2199) * cyh_1013));
return new Tup(((V)(((ToNum(x_2197) * cyh_1013) + (ToNum(z_2199) * syh_1014)))), ((V)(((ToNum(y_2198) * cp_1015) - ((z1_2201 * sp_1016) * KY_1002)))));
return default;
}, 3, "", true);
dep_2171 = Fn((V _arrowThis2211, int _argc2202, V x_2208, V y_2209, V z_2210, V _a2207, V[] _rest2203) => {
double z1_2212 = 0;
z1_2212 = (((-ToNum(x_2208)) * syh_1014) + (ToNum(z_2210) * cyh_1013));
return ((V)((((ToNum(y_2209) * sp_1016) / KY_1002) + (z1_2212 * cp_1015))));
return default;
}, 3, "", true);
C_2172 = CallT(pv_2170, V.Undef, ((V)(dx_2166)), ((V)(dy_2167)), z0_2169);
ux_2173 = (GetC(S0_2162, "tilt", ref _ic1074[1157]) is var _t2213 && Truthy(_t2213) ? _t2213 : ((V)(0D)));
A_2174 = Arr(Call(pv_2170, V.Undef, la_2163, ((V)(0D)), ((V)(0D))), Call(pv_2170, V.Undef, ((V)(0D)), lb_2164, ((V)(0D))), Call(pv_2170, V.Undef, ((V)(0D)), ((V)((ToNum(lb_2164) * ToNum(ux_2173)))), lc_2165));
sv_2175 = H402((ToNum(Add(Call(dep_2171, V.Undef, ((V)(dx_2166)), ((V)(dy_2167)), z0_2169), ((V)(5D)))) / 4.5));
svv_2176 = sv_2175;
if (Truthy(GetC(S0_2162, "occlude", ref _ic1074[1158]))) {
V bk_2214 = default;
bk_2214 = (LtN(Call(dep_2171, V.Undef, ((V)(dx_2166)), ((V)(dy_2167)), z0_2169), 0D) ? V.True : V.False);
svv_2176 = 1D;
if (!SEq(bk_2214, GetC(I_988, "snBk", ref _ic1074[1159]))) {
V els_2215 = default;
V hg_2216 = default;
SetC(I_988, "snBk", bk_2214, ref _ic1074[1160]);
els_2215 = InvokeC(Arr(GetC(E_993, "snoutJ", ref _ic1074[1162]), GetC(E_993, "snout", ref _ic1074[1163]), GetC(E_993, "snoutN", ref _ic1074[1164]), GetC(E_993, "snoutH", ref _ic1074[1165])), "filter", ref _mc1306[175], GV("Boolean", ref _ic1074[1161]));
hg_2216 = GetC(GetC(E_993, "skull", ref _ic1074[1166]), "parentNode", ref _ic1074[1167]);
if (Truthy((bk_2214 is var _t2217 && !Truthy(_t2217) ? _t2217 : (SEq(GetC(I_988, "snAnchor", ref _ic1074[1168]), V.Undef) ? V.True : V.False)))) {
SetC(I_988, "snAnchor", GetC(GetIdx(els_2215, (ToNum(GetLen(els_2215)) - 1D)), "nextSibling", ref _ic1074[1169]), ref _ic1074[1170]);
}
InvokeC(els_2215, "forEach", ref _mc1306[177], Fn((V _arrowThis2225, int _argc2218, V el_2224, V _a2221, V _a2222, V _a2223, V[] _rest2219) => {
MC[] _mc2228 = _mc;
IC[] _ic2226 = _ic;
return InvokeC(hg_2216, "insertBefore", ref _mc2228[176], el_2224, (Truthy(bk_2214) ? GetC(E_993, "skull", ref _ic2226[1171]) : (GetC(I_988, "snAnchor", ref _ic2226[1172]) is var _t2227 && Truthy(_t2227) ? _t2227 : V.Null)));
}, 1, "", true));
}
}
Call(set_1050, V.Undef, GetC(E_993, "snout", ref _ic1074[1173]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_996, C_2172.Get(0)), Add(HY_997, C_2172.Get(1)), A_2174), headT_1034));
Call(set_1050, V.Undef, GetC(E_993, "snout", ref _ic1074[1174]), ((V)("opacity")), ((V)(H408(svv_2176))));
if (Truthy(GetC(E_993, "snoutJ", ref _ic1074[1175]))) {
V J_2229 = default;
V ja_2230 = default;
V jb_2231 = default;
V jc_2232 = default;
double op_2233 = 0;
Tup JC_2234 = default;
V jt_2235 = default;
J_2229 = GetC(S0_2162, "jaw", ref _ic1074[1176]);
{ V _t2236 = GetC(J_2229, "r", ref _ic1074[1177]);
{ V _t2237 = ListOf(_t2236);
{ V _t2238 = GetIdx(_t2237, 0D);
ja_2230 = _t2238; }
{ V _t2239 = GetIdx(_t2237, 1D);
jb_2231 = _t2239; }
{ V _t2240 = GetIdx(_t2237, 2D);
jc_2232 = _t2240; }
} }
op_2233 = H404(ToNum(GetC(P_989, "open", ref _ic1074[1178])), 0D, 1D);
JC_2234 = CallT(pv_2170, V.Undef, ((V)(dx_2166)), ((V)(((dy_2167 + (ToNum(lb_2164) * 0.62)) + (op_2233 * ToNum((GetC(J_2229, "drop", ref _ic1074[1179]) is var _t2241 && Truthy(_t2241) ? _t2241 : ((V)(2.2)))))))), ((V)(((ToNum(z0_2169) - (ToNum(lc_2165) * 0.08)) - (op_2233 * 0.6)))));
jt_2235 = Add((GetC(J_2229, "tilt", ref _ic1074[1180]) is var _t2242 && Truthy(_t2242) ? _t2242 : ((V)(0D))), ((V)((op_2233 * ToNum((GetC(J_2229, "tiltOpen", ref _ic1074[1181]) is var _t2243 && Truthy(_t2243) ? _t2243 : ((V)(0.5))))))));
Call(set_1050, V.Undef, GetC(E_993, "snoutJ", ref _ic1074[1182]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_996, JC_2234.Get(0)), Add(HY_997, JC_2234.Get(1)), Arr(Call(pv_2170, V.Undef, ja_2230, ((V)(0D)), ((V)(0D))), Call(pv_2170, V.Undef, ((V)(0D)), jb_2231, ((V)(0D))), Call(pv_2170, V.Undef, ((V)(0D)), ((V)((ToNum(jc_2232) * ToNum(jt_2235)))), jc_2232))), headT_1034));
Call(set_1050, V.Undef, GetC(E_993, "snoutJ", ref _ic1074[1183]), ((V)("opacity")), ((V)(H408(svv_2176))));
}
N0_2177 = (GetC(S0_2162, "nose", ref _ic1074[1184]) is var _t2244 && Truthy(_t2244) ? _t2244 : Lit(ref _sh[17], _ln[17], Arr(((V)(2.5)), ((V)(2D)), ((V)(1.6)))));
nz_2178 = Add(z0_2169, ((V)((ToNum(lc_2165) * 0.9))));
ny_2179 = ((dy_2167 + ((ToNum(lb_2164) * ToNum(ux_2173)) * 0.9)) - (ToNum(lb_2164) * 0.12));
NC_2180 = CallT(pv_2170, V.Undef, ((V)(dx_2166)), ((V)(ny_2179)), nz_2178);
{ V _t2245 = GetC(N0_2177, "r", ref _ic1074[1185]);
{ V _t2246 = ListOf(_t2245);
{ V _t2247 = GetIdx(_t2246, 0D);
na_2181 = _t2247; }
{ V _t2248 = GetIdx(_t2246, 1D);
nb_2182 = _t2248; }
{ V _t2249 = GetIdx(_t2246, 2D);
nc_2183 = _t2249; }
} }
Call(set_1050, V.Undef, GetC(E_993, "snoutN", ref _ic1074[1186]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_996, NC_2180.Get(0)), Add(HY_997, NC_2180.Get(1)), Arr(Call(pv_2170, V.Undef, na_2181, ((V)(0D)), ((V)(0D))), Call(pv_2170, V.Undef, ((V)(0D)), nb_2182, ((V)(0D))), Call(pv_2170, V.Undef, ((V)(0D)), ((V)(0D)), nc_2183))), headT_1034));
Call(set_1050, V.Undef, GetC(E_993, "snoutN", ref _ic1074[1187]), ((V)("opacity")), ((V)(H408(svv_2176))));
HC_2184 = CallT(pv_2170, V.Undef, ((V)((dx_2166 - (ToNum(na_2181) * 0.35)))), ((V)((ny_2179 - (ToNum(nb_2182) * 0.4)))), Add(nz_2178, ((V)((ToNum(nc_2183) * 0.6)))));
Call(set_1050, V.Undef, GetC(E_993, "snoutH", ref _ic1074[1188]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(HX_996, HC_2184.Get(0)), Add(HY_997, HC_2184.Get(1)), ((V)((ToNum(na_2181) * 0.32))), ((V)((ToNum(nb_2182) * 0.26))), ((V)(0D)), ((V)(6D))), headT_1034));
Call(set_1050, V.Undef, GetC(E_993, "snoutH", ref _ic1074[1189]), ((V)("opacity")), ((V)(H408((Truthy(GetC(S0_2162, "occlude", ref _ic1074[1191])) ? (Truthy(GetC(I_988, "snBk", ref _ic1074[1190])) ? 0D : (0.75 * H402((ToNum(Add(Call(dep_2171, V.Undef, ((V)(dx_2166)), ((V)(dy_2167)), z0_2169), ((V)(2D)))) / 4D)))) : (sv_2175 * 0.75))))));
SetC(GetC(I_988, "W", ref _ic1074[1192]), "nose", Call(headT_1034, V.Undef, Add(HX_996, NC_2180.Get(0)), Add(HY_997, NC_2180.Get(1))), ref _ic1074[1193]);
}
NS0_1058 = (GetC(D_991, "nose", ref _ic1074[1194]) is var _t2250 && Truthy(_t2250) ? _t2250 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))));
Call(set_1050, V.Undef, GetC(E_993, "nose", ref _ic1074[1195]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "nose", ref _ic1074[1196]), face_1038));
Call(set_1050, V.Undef, GetC(E_993, "nose", ref _ic1074[1197]), ((V)("opacity")), ((V)(H408(ToNum(Call(zc_1042, V.Undef, GetI(NS0_1058, 0), GetI(NS0_1058, 1)))))));
if (Truthy(GetC(E_993, "noseHL", ref _ic1074[1198]))) {
Call(set_1050, V.Undef, GetC(E_993, "noseHL", ref _ic1074[1199]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "noseHL", ref _ic1074[1200]), face_1038));
Call(set_1050, V.Undef, GetC(E_993, "noseHL", ref _ic1074[1201]), ((V)("opacity")), ((V)(H408((0.7 * ToNum(Call(zc_1042, V.Undef, GetI(NS0_1058, 0), GetI(NS0_1058, 1))))))));
}
sm_1059 = H404(ToNum(GetC(P_989, "smile", ref _ic1074[1202])), 0D, 1D);
decal_1060 = Fn((V _arrowThis2260, int _argc2251, V F_2257, V cx_2258, V cy_2259, V _a2256, V[] _rest2252) => {
double e_2261 = 0;
double k_2262 = 0;
Tup C_2263 = default;
Tup a_2264 = default;
Tup b_2265 = default;
Tup c_2266 = default;
Tup d_2267 = default;
Tup h1_2268 = default;
Tup h2_2269 = default;
Tup h3_2270 = default;
Tup h4_2271 = default;
V mul_2272 = default;
V J_2273 = default;
V Hm_2274 = default;
V dt_2275 = default;
Tup m_2276 = default;
double e1_2277 = 0;
double f1_2278 = 0;
double g1_2279 = 0;
double k1_2280 = 0;
double q1_2281 = 0;
double q2_2282 = 0;
double a1_2283 = 0;
double a2_2284 = 0;
double th_2285 = 0;
double ph2_2286 = 0;
double s1_2287 = 0;
double s2_2288 = 0;
double cf_2289 = 0;
double sf_2290 = 0;
double ct_2291 = 0;
double st_2292 = 0;
Tup M_2293 = default;
e_2261 = 0.5;
k_2262 = (1D / (2D * e_2261));
C_2263 = CallT(F_2257, V.Undef, cx_2258, cy_2259);
a_2264 = CallT(F_2257, V.Undef, Add(cx_2258, ((V)(e_2261))), cy_2259);
b_2265 = CallT(F_2257, V.Undef, ((V)((ToNum(cx_2258) - e_2261))), cy_2259);
c_2266 = CallT(F_2257, V.Undef, cx_2258, Add(cy_2259, ((V)(e_2261))));
d_2267 = CallT(F_2257, V.Undef, cx_2258, ((V)((ToNum(cy_2259) - e_2261))));
h1_2268 = CallT(headT_1034, V.Undef, Add(cx_2258, ((V)(e_2261))), cy_2259);
h2_2269 = CallT(headT_1034, V.Undef, ((V)((ToNum(cx_2258) - e_2261))), cy_2259);
h3_2270 = CallT(headT_1034, V.Undef, cx_2258, Add(cy_2259, ((V)(e_2261))));
h4_2271 = CallT(headT_1034, V.Undef, cx_2258, ((V)((ToNum(cy_2259) - e_2261))));
mul_2272 = Fn((V _arrowThis2302, int _argc2294, V A_2300, V B_2301, V _a2298, V _a2299, V[] _rest2295) => {
return Arr(((V)(((ToNum(GetI(A_2300, 0)) * ToNum(GetI(B_2301, 0))) + (ToNum(GetI(A_2300, 1)) * ToNum(GetI(B_2301, 2)))))), ((V)(((ToNum(GetI(A_2300, 0)) * ToNum(GetI(B_2301, 1))) + (ToNum(GetI(A_2300, 1)) * ToNum(GetI(B_2301, 3)))))), ((V)(((ToNum(GetI(A_2300, 2)) * ToNum(GetI(B_2301, 0))) + (ToNum(GetI(A_2300, 3)) * ToNum(GetI(B_2301, 2)))))), ((V)(((ToNum(GetI(A_2300, 2)) * ToNum(GetI(B_2301, 1))) + (ToNum(GetI(A_2300, 3)) * ToNum(GetI(B_2301, 3)))))));
}, 2, "", true);
J_2273 = Arr(((V)(((ToNum(a_2264.Get(0)) - ToNum(b_2265.Get(0))) * k_2262))), ((V)(((ToNum(c_2266.Get(0)) - ToNum(d_2267.Get(0))) * k_2262))), ((V)(((ToNum(a_2264.Get(1)) - ToNum(b_2265.Get(1))) * k_2262))), ((V)(((ToNum(c_2266.Get(1)) - ToNum(d_2267.Get(1))) * k_2262))));
Hm_2274 = Arr(((V)(((ToNum(h1_2268.Get(0)) - ToNum(h2_2269.Get(0))) * k_2262))), ((V)(((ToNum(h3_2270.Get(0)) - ToNum(h4_2271.Get(0))) * k_2262))), ((V)(((ToNum(h1_2268.Get(1)) - ToNum(h2_2269.Get(1))) * k_2262))), ((V)(((ToNum(h3_2270.Get(1)) - ToNum(h4_2271.Get(1))) * k_2262))));
dt_2275 = (((V)(((ToNum(GetI(Hm_2274, 0)) * ToNum(GetI(Hm_2274, 3))) - (ToNum(GetI(Hm_2274, 1)) * ToNum(GetI(Hm_2274, 2)))))) is var _t2303 && Truthy(_t2303) ? _t2303 : ((V)(1D)));
m_2276 = CallT(mul_2272, V.Undef, Arr(((V)((ToNum(GetI(Hm_2274, 3)) / ToNum(dt_2275)))), ((V)(((-ToNum(GetI(Hm_2274, 1))) / ToNum(dt_2275)))), ((V)(((-ToNum(GetI(Hm_2274, 2))) / ToNum(dt_2275)))), ((V)((ToNum(GetI(Hm_2274, 0)) / ToNum(dt_2275))))), J_2273);
e1_2277 = (ToNum(Add(m_2276.Get(0), m_2276.Get(3))) / 2D);
f1_2278 = ((ToNum(m_2276.Get(0)) - ToNum(m_2276.Get(3))) / 2D);
g1_2279 = (ToNum(Add(m_2276.Get(2), m_2276.Get(1))) / 2D);
k1_2280 = ((ToNum(m_2276.Get(2)) - ToNum(m_2276.Get(1))) / 2D);
q1_2281 = Hypot(e1_2277, k1_2280);
q2_2282 = Hypot(f1_2278, g1_2279);
a1_2283 = FdLibm.Atan2(g1_2279, f1_2278);
a2_2284 = FdLibm.Atan2(k1_2280, e1_2277);
th_2285 = ((a2_2284 - a1_2283) / 2D);
ph2_2286 = ((a2_2284 + a1_2283) / 2D);
s1_2287 = Min((q1_2281 + q2_2282), 1D);
s2_2288 = (Sign((q1_2281 - q2_2282)) * Min(System.Math.Abs((q1_2281 - q2_2282)), 1D));
cf_2289 = FdLibm.Cos(ph2_2286);
sf_2290 = FdLibm.Sin(ph2_2286);
ct_2291 = FdLibm.Cos(th_2285);
st_2292 = FdLibm.Sin(th_2285);
M_2293 = CallT(mul_2272, V.Undef, Hm_2274, Call(mul_2272, V.Undef, Arr(((V)((cf_2289 * s1_2287))), ((V)(((-sf_2290) * s2_2288))), ((V)((sf_2290 * s1_2287))), ((V)((cf_2289 * s2_2288)))), Arr(((V)(ct_2291)), ((V)((-st_2292))), ((V)(st_2292)), ((V)(ct_2291)))));
return FnTup((V _arrowThis2312, int _argc2304, V x_2310, V y_2311, V _a2308, V _a2309, V[] _rest2305) => {
double u_2313 = 0;
double v_2314 = 0;
u_2313 = (ToNum(x_2310) - ToNum(cx_2258));
v_2314 = (ToNum(y_2311) - ToNum(cy_2259));
return new Tup(Add(Add(C_2263.Get(0), ((V)((ToNum(M_2293.Get(0)) * u_2313)))), ((V)((ToNum(M_2293.Get(1)) * v_2314)))), Add(Add(C_2263.Get(1), ((V)((ToNum(M_2293.Get(2)) * u_2313)))), ((V)((ToNum(M_2293.Get(3)) * v_2314)))));
return default;
}, 2, "", true);
return default;
}, 3, "", true);
CK_1061 = (GetC(D_991, "cheekR", ref _ic1074[1203]) is var _t2315 && Truthy(_t2315) ? _t2315 : Arr(((V)(4D)), ((V)(2.6))));
InvokeC((GetC(D_991, "cheeks", ref _ic1074[1209]) is var _t2332 && Truthy(_t2332) ? _t2332 : Arr(Arr(((V)(33D)), ((V)(56D))), Arr(((V)(67D)), ((V)(56D))))), "forEach", ref _mc1306[178], Fn((V _arrowThis2328, int _argc2316, V _a2318, V i_2322, V _a2320, V _a2321, V[] _rest2317) => {
IC[] _ic2331 = _ic;
double cy_2329 = 0;
double pk_2330 = 0;
V cx_2325 = default;
V cy0_2327 = default;
{ V _t2323 = ListOf(_a2318);
{ V _t2324 = GetIdx(_t2323, 0D);
cx_2325 = _t2324; }
{ V _t2326 = GetIdx(_t2323, 1D);
cy0_2327 = _t2326; }
}
cy_2329 = (ToNum(cy0_2327) - (sm_1059 * 0.6));
pk_2330 = (1D + (Max(0D, pf_1051) * 0.35));
Call(set_1050, V.Undef, GetK(GetC(E_993, "cheeks", ref _ic2331[1204]), i_2322), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2325, ((V)((((Truthy(i_2322) ? 1D : (-1D)) * Max(0D, pf_1051)) * 1.2)))), ((V)(cy_2329)), ((V)(((ToNum(GetI(CK_1061, 0)) * (1D + (sm_1059 * 0.08))) * pk_2330))), ((V)((ToNum(GetI(CK_1061, 1)) * pk_2330))), ((V)(0D)), ((V)(8D))), (Truthy(GetC(D_991, "hugCheeks", ref _ic2331[1205])) ? Call(decal_1060, V.Undef, hugF_1047, cx_2325, ((V)(cy_2329))) : face_1038)));
Call(set_1050, V.Undef, GetK(GetC(E_993, "cheeks", ref _ic2331[1206]), i_2322), ((V)("opacity")), ((V)(H408((H404((((0.5 + (H404(ToNum(GetC(P_989, "blush", ref _ic2331[1207])), 0D, 1D) * 0.45)) + (Max(0D, pf_1051) * 0.25)) + (rd_1054 * 0.3)), 0D, 1D) * ToNum(Call(zc_1042, V.Undef, (Truthy(GetC(D_991, "hugCheeks", ref _ic2331[1208])) ? HX_996 : cx_2325), ((V)(cy_2329)))))))));
return default;
}, 2, "", true));
ox_1062 = (ToNum(GetC(P_989, "lx", ref _ic1074[1210])) * 2.6);
oy_1063 = (ToNum(GetC(P_989, "ly", ref _ic1074[1211])) * 2.2);
ws_1064 = (1D + (H404(ToNum(GetC(P_989, "wide", ref _ic1074[1212])), 0D, 1D) * 0.22));
h_1065 = H404(ToNum(GetC(P_989, "hap", ref _ic1074[1213])), 0D, 1D);
qz_1066 = H404(ToNum(GetC(P_989, "sqz", ref _ic1074[1214])), 0D, 1D);
cr_1067 = (H404(ToNum(GetC(P_989, "cross", ref _ic1074[1215])), 0D, 1D) * 1.8);
ty_1068 = H404(ToNum(GetC(P_989, "teary", ref _ic1074[1216])), 0D, 1D);
SetC(I_988, "eyeW", Arr(), ref _ic1074[1217]);
InvokeC(GetC(D_991, "eyes", ref _ic1074[1240]), "forEach", ref _mc1306[180], Fn((V _arrowThis2345, int _argc2333, V _a2335, V i_2339, V _a2337, V _a2338, V[] _rest2334) => {
MC[] _mc2381 = _mc;
IC[] _ic2359 = _ic;
double c_2346 = 0;
double dir_2347 = 0;
V cx_2348 = default;
double cy_2349 = 0;
double r_2350 = 0;
V o_2351 = default;
V face_2352 = default;
double sl_2353 = 0;
double @out_2354 = 0;
V eD_2355 = default;
double ha_2356 = 0;
double hk_2357 = 0;
double hd_2358 = 0;
V ex_2342 = default;
V ey_2344 = default;
{ V _t2340 = ListOf(_a2335);
{ V _t2341 = GetIdx(_t2340, 0D);
ex_2342 = _t2341; }
{ V _t2343 = GetIdx(_t2340, 1D);
ey_2344 = _t2343; }
}
c_2346 = (H404(Max(ToNum(GetC(P_989, "close", ref _ic2359[1218])), ToNum((Truthy(i_2339) ? GetC(P_989, "winkR", ref _ic2359[1219]) : GetC(P_989, "winkL", ref _ic2359[1220])))), 0D, 1D) * (1D - H402((h_1065 * 1.6))));
dir_2347 = (Truthy(i_2339) ? (-1D) : 1D);
cx_2348 = Add(Add(ex_2342, ((V)(ox_1062))), ((V)((dir_2347 * cr_1067))));
cy_2349 = (ToNum(Add(ey_2344, ((V)(oy_1063)))) - (h_1065 * 0.8));
r_2350 = (ToNum(GetC(D_991, "eyeR", ref _ic2359[1221])) * ws_1064);
o_2351 = GetK(GetC(E_993, "eyes", ref _ic2359[1222]), i_2339);
face_2352 = (Truthy(((GetC(D_991, "eyeDome", ref _ic2359[1224]) is var _t2360 && !Truthy(_t2360) ? _t2360 : GetC(I_988, "tuftMap", ref _ic2359[1225])) is var _t2361 && !Truthy(_t2361) ? _t2361 : GetK(GetC(I_988, "tuftMap", ref _ic2359[1226]), i_2339))) ? GetK(GetC(I_988, "tuftMap", ref _ic2359[1223]), i_2339) : face0_1039);
sl_2353 = (H404(ToNum(GetC(P_989, "sl", ref _ic2359[1227])), 0D, 1D) * 0.32);
@out_2354 = (Truthy(i_2339) ? 1D : (-1D));
eD_2355 = Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, cx_2348, ((V)(cy_2349)), ((V)(r_2350)), ((V)(r_2350)), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis2370, int _argc2362, V x_2368, V y_2369, V _a2366, V _a2367, V[] _rest2363) => {
double dy_2371 = 0;
double ce_2372 = 0;
V X_2373 = default;
double Y_2374 = 0;
dy_2371 = (ToNum(y_2369) - cy_2349);
ce_2372 = H404((c_2346 + (sl_2353 * (0.5 + (((0.5 * @out_2354) * (ToNum(x_2368) - ToNum(cx_2348))) / r_2350)))), 0D, 1D);
X_2373 = x_2368;
Y_2374 = (cy_2349 + (dy_2371 * ((dy_2371 < 0D) ? (1D - (2D * ce_2372)) : (1D - (2D * h_1065)))));
if ((qz_1066 > 0D)) {
double cu_2375 = 0;
double u_2376 = 0;
cu_2375 = H404(((ToNum(x_2368) - ToNum(cx_2348)) / r_2350), (-1D), 1D);
u_2376 = ((dir_2347 > 0D) ? ((cu_2375 + 1D) / 2D) : ((1D - cu_2375) / 2D));
X_2373 = Call(lerp_15, V.Undef, X_2373, Add(cx_2348, ((V)(((dir_2347 * ((-0.8) + (u_2376 * 1.4))) * r_2350)))), ((V)(qz_1066)));
Y_2374 = H2377(Y_2374, (cy_2349 + (((Sign(dy_2371) * (1D - u_2376)) * 0.6) * r_2350)), qz_1066);
}
return CallT(face_2352, V.Undef, X_2373, ((V)(Y_2374)));
return default;
}, 2, "", true));
Call(set_1050, V.Undef, GetC(o_2351, "e", ref _ic2359[1228]), ((V)("d")), eD_2355);
Call(set_1050, V.Undef, GetC(o_2351, "clip", ref _ic2359[1229]), ((V)("d")), eD_2355);
Call(set_1050, V.Undef, GetC(o_2351, "e", ref _ic2359[1230]), ((V)("stroke-width")), ((V)(H408((1.3 * Max(H402(((c_2346 - 0.5) / 0.45)), H402(((h_1065 - 0.5) / 0.45)), H402((qz_1066 * 1.6))))))));
ha_2356 = (((1D - H402(((c_2346 - 0.4) / 0.25))) * (1D - H402(((h_1065 - 0.12) / 0.3)))) * (1D - H402((qz_1066 * 2.5))));
hk_2357 = (ws_1064 * (1D + (ty_1068 * 0.4)));
hd_2358 = ((c_2346 * r_2350) * 0.7);
Call(set_1050, V.Undef, GetC(o_2351, "h1", ref _ic2359[1231]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, ((V)((ToNum(cx_2348) - (1.7 * ws_1064)))), ((V)(((cy_2349 - (1.9 * ws_1064)) + hd_2358))), ((V)((1.8 * hk_2357))), ((V)((1.8 * hk_2357))), ((V)(0D)), ((V)(6D))), face_2352));
Call(set_1050, V.Undef, GetC(o_2351, "h2", ref _ic2359[1232]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2348, ((V)((1.8 * ws_1064)))), ((V)((cy_2349 + (1.6 * ws_1064)))), ((V)((0.7 * hk_2357))), ((V)((0.7 * hk_2357))), ((V)(0D)), ((V)(6D))), face_2352));
Call(set_1050, V.Undef, GetC(o_2351, "tp", ref _ic2359[1233]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, cx_2348, ((V)((cy_2349 + (r_2350 * 0.8)))), ((V)(r_2350)), ((V)((r_2350 * 0.42))), ((V)(0D)), ((V)(8D))), face_2352));
Call(set_1050, V.Undef, GetC(o_2351, "tp", ref _ic2359[1234]), ((V)("opacity")), ((V)(H408((((ty_1068 * 0.85) * (1D - qz_1066)) * (1D - H402((c_2346 * 1.5))))))));
Call(set_1050, V.Undef, GetC(o_2351, "h1", ref _ic2359[1235]), ((V)("opacity")), ((V)(H408(ha_2356))));
Call(set_1050, V.Undef, GetC(o_2351, "h2", ref _ic2359[1236]), ((V)("opacity")), ((V)(H408((ha_2356 * 0.9)))));
Call(set_1050, V.Undef, GetC(o_2351, "g", ref _ic2359[1237]), ((V)("opacity")), ((V)(H408(ToNum(Call(zc_1042, V.Undef, cx_2348, ((V)(cy_2349))))))));
PushC(GetC(I_988, "eyeW", ref _ic2359[1238]), ref _mc2381[179], Call(face_2352, V.Undef, cx_2348, ((V)(cy_2349))));
SetK(GetC(I_988, "W", ref _ic2359[1239]), ((V)((Truthy(i_2339) ? "eyeR" : "eyeL"))), Call(face_2352, V.Undef, cx_2348, ((V)(cy_2349))));
return default;
}, 2, "", true));
{
V MX0_2382 = default;
V MY0_2383 = default;
V MH0_2384 = default;
V mk0_2385 = default;
double op_2386 = 0;
double fr_2387 = 0;
double mw_2388 = 0;
double hw_2389 = 0;
V y0_2390 = default;
double d_2391 = 0;
double ym_2392 = 0;
V lip_2393 = default;
V mv_2394 = default;
double tg_2395 = 0;
{ V _t2396 = (GetC(D_991, "mouth", ref _ic1074[1241]) is var _t2397 && Truthy(_t2397) ? _t2397 : Arr(((V)(50D)), ((V)(58D)), ((V)(3.5))));
{ V _t2398 = ListOf(_t2396);
{ V _t2399 = GetIdx(_t2398, 0D);
MX0_2382 = _t2399; }
{ V _t2400 = GetIdx(_t2398, 1D);
MY0_2383 = _t2400; }
{ V _t2401 = GetIdx(_t2398, 2D);
MH0_2384 = _t2401; }
} }
mk0_2385 = (!GetC(D_991, "mouthD", ref _ic1074[1243]).IsNullish ? GetC(D_991, "mouthD", ref _ic1074[1242]) : ((V)((ToNum(MH0_2384) / 3.5))));
op_2386 = H404(ToNum(GetC(P_989, "open", ref _ic1074[1244])), 0D, 1D);
fr_2387 = H404(ToNum(GetC(P_989, "frown", ref _ic1074[1245])), 0D, 1D);
mw_2388 = (ToNum(GetC(P_989, "mw", ref _ic1074[1246])) * (1D + (sm_1059 * 0.12)));
hw_2389 = ((ToNum(MH0_2384) * mw_2388) * (1D + (op_2386 * 0.3)));
y0_2390 = Add(MY0_2383, ((V)(((((-sm_1059) * 0.5) + (fr_2387 * 1.3)) * ToNum(mk0_2385)))));
d_2391 = ((((2.3 * (1D + (sm_1059 * 0.45))) - (fr_2387 * 4D)) * (1D - (op_2386 * 0.55))) * ToNum(mk0_2385));
ym_2392 = (ToNum(MY0_2383) - ((fr_2387 * 0.2) * ToNum(mk0_2385)));
lip_2393 = ((V)((Truthy(GetC(D_991, "mouthOne", ref _ic1074[1247])) ? JsStrBuf.Begin().S("M").N(H408((ToNum(MX0_2382) - hw_2389))).S(" ").N(H408(ToNum(y0_2390))).S(" Q").N(H408(ToNum(MX0_2382))).S(" ").N(H408(ToNum(Add(y0_2390, ((V)((d_2391 * 2.2))))))).S(" ").N(H408(ToNum(Add(MX0_2382, ((V)(hw_2389)))))).S(" ").N(H408(ToNum(y0_2390))).End() : JsStrBuf.Begin().S("M").N(H408((ToNum(MX0_2382) - hw_2389))).S(" ").N(H408(ToNum(y0_2390))).S(" Q").N(H408((ToNum(MX0_2382) - (hw_2389 / 2D)))).S(" ").N(H408(ToNum(Add(y0_2390, ((V)(d_2391)))))).S(" ").N(H408(ToNum(MX0_2382))).S(" ").N(H408(ym_2392)).S(" Q").N(H408(ToNum(Add(MX0_2382, ((V)((hw_2389 / 2D))))))).S(" ").N(H408((ym_2392 + d_2391))).S(" ").N(H408(ToNum(Add(MX0_2382, ((V)(hw_2389)))))).S(" ").N(H408(ToNum(y0_2390))).End())));
mv_2394 = Call(zc_1042, V.Undef, MX0_2382, MY0_2383);
Call(set_1050, V.Undef, GetC(E_993, "mouth", ref _ic1074[1248]), ((V)("d")), Call(toD_32, V.Undef, Call(parsePath_26, V.Undef, lip_2393), face_1038));
Call(set_1050, V.Undef, GetC(E_993, "mouth", ref _ic1074[1249]), ((V)("opacity")), ((V)(H408(ToNum(mv_2394)))));
if ((op_2386 > 0.03)) {
Call(set_1050, V.Undef, GetC(E_993, "mopen", ref _ic1074[1250]), ((V)("d")), Call(toD_32, V.Undef, Call(parsePath_26, V.Undef, ((V)(JsStrBuf.Begin().V(lip_2393).S(" C").N(H408(ToNum(Add(MX0_2382, ((V)(hw_2389)))))).S(" ").N(H408(ToNum(Add(y0_2390, ((V)(((op_2386 * 8D) * ToNum(mk0_2385)))))))).S(" ").N(H408((ToNum(MX0_2382) - hw_2389))).S(" ").N(H408(ToNum(Add(y0_2390, ((V)(((op_2386 * 8D) * ToNum(mk0_2385)))))))).S(" ").N(H408((ToNum(MX0_2382) - hw_2389))).S(" ").N(H408(ToNum(y0_2390))).S("Z").End()))), face_1038));
Call(set_1050, V.Undef, GetC(E_993, "tongue", ref _ic1074[1251]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, MX0_2382, Add(y0_2390, ((V)(((op_2386 * 4.2) * ToNum(mk0_2385))))), ((V)((((2.3 * op_2386) * mw_2388) * ToNum(mk0_2385)))), ((V)(((1.4 * op_2386) * ToNum(mk0_2385)))), ((V)(0D)), ((V)(8D))), face_1038));
Call(set_1050, V.Undef, GetC(E_993, "mopen", ref _ic1074[1252]), ((V)("opacity")), ((V)(H408(ToNum(mv_2394)))));
Call(set_1050, V.Undef, GetC(E_993, "tongue", ref _ic1074[1253]), ((V)("opacity")), ((V)(H408(ToNum(mv_2394)))));
} else {
Call(set_1050, V.Undef, GetC(E_993, "mopen", ref _ic1074[1254]), ((V)("opacity")), ((V)(0D)));
Call(set_1050, V.Undef, GetC(E_993, "tongue", ref _ic1074[1255]), ((V)("opacity")), ((V)(0D)));
}
tg_2395 = H404(ToNum(GetC(P_989, "tongue", ref _ic1074[1256])), 0D, 1D);
Call(set_1050, V.Undef, GetC(E_993, "tout", ref _ic1074[1257]), ((V)("opacity")), ((V)(H408((ToNum(mv_2394) * H402((tg_2395 * 3D)))))));
if ((tg_2395 > 0.02)) {
Call(set_1050, V.Undef, GetC(E_993, "tout", ref _ic1074[1258]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, MX0_2382, Add(y0_2390, ((V)(((1.3 + (tg_2395 * 1.9)) * ToNum(mk0_2385))))), ((V)(((2.2 * (1D + (tg_2395 * 0.15))) * ToNum(mk0_2385)))), ((V)(((1D + (tg_2395 * 1.7)) * ToNum(mk0_2385)))), ((V)(0D)), ((V)(8D))), face_1038));
}
}
{
V M0_2402 = default;
V N0_2403 = default;
M0_2402 = (GetC(D_991, "mouth", ref _ic1074[1259]) is var _t2404 && Truthy(_t2404) ? _t2404 : Arr(((V)(50D)), ((V)(58D))));
N0_2403 = (GetC(D_991, "nose", ref _ic1074[1260]) is var _t2405 && Truthy(_t2405) ? _t2405 : Arr(((V)(50D)), ((V)(54D))));
SetC(GetC(I_988, "W", ref _ic1074[1261]), "mouth", Call(face_1038, V.Undef, GetI(M0_2402, 0), GetI(M0_2402, 1)), ref _ic1074[1262]);
if (!(Truthy(GetC(D_991, "snout", ref _ic1074[1263])))) {
SetC(GetC(I_988, "W", ref _ic1074[1264]), "nose", Call(face_1038, V.Undef, GetI(N0_2403, 0), GetI(N0_2403, 1)), ref _ic1074[1265]);
}
}
SetC(GetC(I_988, "W", ref _ic1074[1266]), "body", Call(glob_1028, V.Undef, ((V)(50D)), ((V)(78D))), ref _ic1074[1267]);
SetC(GetC(I_988, "W", ref _ic1074[1268]), "belly", Call(glob_1028, V.Undef, ((V)(50D)), ((V)(83D))), ref _ic1074[1269]);
SetC(GetC(I_988, "W", ref _ic1074[1270]), "sideL", Call(glob_1028, V.Undef, ((V)(30D)), ((V)(78D))), ref _ic1074[1271]);
SetC(GetC(I_988, "W", ref _ic1074[1272]), "sideR", Call(glob_1028, V.Undef, ((V)(70D)), ((V)(78D))), ref _ic1074[1273]);
wk_1069 = H404(ToNum((GetC(P_989, "wsk", ref _ic1074[1274]) is var _t2406 && Truthy(_t2406) ? _t2406 : ((V)(0D)))), 0D, 1D);
wFold_1070 = Fn((V _arrowThis2415, int _argc2407, V w_2413, V sg_2414, V _a2411, V _a2412, V[] _rest2408) => {
MC[] _mc2446 = _mc;
IC[] _ic2421 = _ic;
V r0_2416 = default;
double a_2417 = 0;
double ca_2418 = 0;
double sa_2419 = 0;
double k_2420 = 0;
r0_2416 = GetI(GetC(GetI(w_2413, 0), "p", ref _ic2421[1275]), 0);
a_2417 = ((0.34 * wk_1069) * ToNum(sg_2414));
ca_2418 = FdLibm.Cos(a_2417);
sa_2419 = FdLibm.Sin(a_2417);
k_2420 = (1D - (0.5 * wk_1069));
return InvokeC(w_2413, "map", ref _mc2446[182], Fn((V _arrowThis2429, int _argc2422, V g_2428, V _a2425, V _a2426, V _a2427, V[] _rest2423) => {
MC[] _mc2445 = _mc;
IC[] _ic2430 = _ic;
return (SEqS(GetC(g_2428, "c", ref _ic2430[1278]), "Z") ? g_2428 : Lit(ref _sh[18], _ln[18], GetC(g_2428, "c", ref _ic2430[1276]), InvokeC(GetC(g_2428, "p", ref _ic2430[1277]), "map", ref _mc2445[181], FnTup((V _arrowThis2442, int _argc2431, V _a2433, V _a2434, V _a2435, V _a2436, V[] _rest2432) => {
double dx_2443 = 0;
double dy_2444 = 0;
V x_2439 = default;
V y_2441 = default;
{ V _t2437 = ListOf(_a2433);
{ V _t2438 = GetIdx(_t2437, 0D);
x_2439 = _t2438; }
{ V _t2440 = GetIdx(_t2437, 1D);
y_2441 = _t2440; }
}
dx_2443 = ((ToNum(x_2439) - ToNum(GetI(r0_2416, 0))) * k_2420);
dy_2444 = ((ToNum(y_2441) - ToNum(GetI(r0_2416, 1))) * k_2420);
return new Tup(((V)((ToNum(Add(GetI(r0_2416, 0), ((V)((dx_2443 * ca_2418))))) - (dy_2444 * sa_2419)))), Add(Add(GetI(r0_2416, 1), ((V)((dx_2443 * sa_2419)))), ((V)((dy_2444 * ca_2418)))));
return default;
}, 1, "", true))));
}, 1, "", true));
return default;
}, 2, "", true);
InvokeC(GetC(R_992, "wh", ref _ic1074[1281]), "forEach", ref _mc1306[183], Fn((V _arrowThis2455, int _argc2447, V w_2453, V i_2454, V _a2451, V _a2452, V[] _rest2448) => {
IC[] _ic2458 = _ic;
double sd_2456 = 0;
double far_2457 = 0;
sd_2456 = (LtN(i_2454, 2D) ? (-1D) : 1D);
far_2457 = (1D - H402((((syh_1014 * sd_2456) - 0.06) / 0.22)));
Call(set_1050, V.Undef, GetK(GetC(E_993, "wh", ref _ic2458[1279]), i_2454), ((V)("d")), Call(toD_32, V.Undef, ((wk_1069 > 0.01) ? Call(wFold_1070, V.Undef, w_2453, ((V)(((SEqN(i_2454, 0D) || SEqN(i_2454, 3D)) ? 1D : (-1D))))) : w_2453), face_1038));
Call(set_1050, V.Undef, GetK(GetC(E_993, "wh", ref _ic2458[1280]), i_2454), ((V)("opacity")), ((V)(H408(((0.8 * ToNum(Call(zc_1042, V.Undef, ((V)((LtN(i_2454, 2D) ? 36D : 64D))), ((V)(56D))))) * far_2457)))));
return default;
}, 2, "", true));
if (Truthy((GetC(E_993, "spots3", ref _ic1074[1282]) is var _t2459 && !Truthy(_t2459) ? _t2459 : GetC(D_991, "body3", ref _ic1074[1283])))) {
V bx_2460 = default;
V by_2461 = default;
V bz_2462 = default;
V brx_2463 = default;
V bry_2464 = default;
V brz_2465 = default;
double t3_2466 = 0;
double c3_2467 = 0;
double s3_2468 = 0;
JsStrBuf dd_2469 = null;
{ V _t2470 = GetC(GetC(D_991, "body3", ref _ic1074[1284]), "c", ref _ic1074[1285]);
{ V _t2471 = ListOf(_t2470);
{ V _t2472 = GetIdx(_t2471, 0D);
bx_2460 = _t2472; }
{ V _t2473 = GetIdx(_t2471, 1D);
by_2461 = _t2473; }
{ V _t2474 = GetIdx(_t2471, 2D);
bz_2462 = _t2474; }
} }
{ V _t2475 = GetC(GetC(D_991, "body3", ref _ic1074[1286]), "r", ref _ic1074[1287]);
{ V _t2476 = ListOf(_t2475);
{ V _t2477 = GetIdx(_t2476, 0D);
brx_2463 = _t2477; }
{ V _t2478 = GetIdx(_t2476, 1D);
bry_2464 = _t2478; }
{ V _t2479 = GetIdx(_t2476, 2D);
brz_2465 = _t2479; }
} }
t3_2466 = (ToNum((GetC(GetC(D_991, "body3", ref _ic1074[1288]), "tilt", ref _ic1074[1289]) is var _t2480 && Truthy(_t2480) ? _t2480 : ((V)(0D)))) * D2R_11);
c3_2467 = FdLibm.Cos(t3_2466);
s3_2468 = FdLibm.Sin(t3_2466);
dd_2469 = new JsStrBuf("");
InvokeC(GetC(GetC(D_991, "spots3", ref _ic1074[1290]), "pts", ref _ic1074[1291]), "forEach", ref _mc1306[185], Fn((V _arrowThis2494, int _argc2481, V _a2483, V _a2484, V _a2485, V _a2486, V[] _rest2482) => {
MC[] _mc2527 = _mc;
double A_2495 = 0;
double B_2496 = 0;
double lx_2497 = 0;
double ly_2498 = 0;
double lz_2499 = 0;
double X_2500 = 0;
double Y_2501 = 0;
double Z_2502 = 0;
double nlx_2503 = 0;
double nly_2504 = 0;
double nlz_2505 = 0;
double NX_2506 = 0;
double NY_2507 = 0;
double NZ_2508 = 0;
V NL_2509 = default;
double fz_2510 = 0;
double sx_2511 = 0;
V sy_2512 = default;
double nxs_2513 = 0;
double nys_2514 = 0;
V nl_2515 = default;
double ux_2516 = 0;
double uy_2517 = 0;
double mn_2518 = 0;
V pts_2519 = default;
V a_2489 = default;
V b_2491 = default;
V r_2493 = default;
{ V _t2487 = ListOf(_a2483);
{ V _t2488 = GetIdx(_t2487, 0D);
a_2489 = _t2488; }
{ V _t2490 = GetIdx(_t2487, 1D);
b_2491 = _t2490; }
{ V _t2492 = GetIdx(_t2487, 2D);
r_2493 = _t2492; }
}
A_2495 = (ToNum(a_2489) * D2R_11);
B_2496 = (ToNum(b_2491) * D2R_11);
lx_2497 = ((ToNum(brx_2463) * FdLibm.Cos(B_2496)) * FdLibm.Sin(A_2495));
ly_2498 = ((-ToNum(bry_2464)) * FdLibm.Sin(B_2496));
lz_2499 = ((ToNum(brz_2465) * FdLibm.Cos(B_2496)) * FdLibm.Cos(A_2495));
X_2500 = lx_2497;
Y_2501 = ((ly_2498 * c3_2467) - (lz_2499 * s3_2468));
Z_2502 = ((ly_2498 * s3_2468) + (lz_2499 * c3_2467));
nlx_2503 = (lx_2497 / (ToNum(brx_2463) * ToNum(brx_2463)));
nly_2504 = (ly_2498 / (ToNum(bry_2464) * ToNum(bry_2464)));
nlz_2505 = (lz_2499 / (ToNum(brz_2465) * ToNum(brz_2465)));
NX_2506 = nlx_2503;
NY_2507 = ((nly_2504 * c3_2467) - (nlz_2505 * s3_2468));
NZ_2508 = ((nly_2504 * s3_2468) + (nlz_2505 * c3_2467));
NL_2509 = (((V)(Hypot(NX_2506, NY_2507, NZ_2508))) is var _t2520 && Truthy(_t2520) ? _t2520 : ((V)(1D)));
fz_2510 = ((((-NX_2506) * syb_1012) + (NZ_2508 * cyb_1011)) / ToNum(NL_2509));
if ((fz_2510 < 0.06)) {
return default;
}
sx_2511 = ((50D + ((ToNum(Add(bx_2460, ((V)(X_2500)))) - 50D) * cyb_1011)) + (ToNum(Add(bz_2462, ((V)(Z_2502)))) * syb_1012));
sy_2512 = Add(by_2461, ((V)(Y_2501)));
nxs_2513 = ((NX_2506 * cyb_1011) + (NZ_2508 * syb_1012));
nys_2514 = NY_2507;
nl_2515 = (((V)(Hypot(nxs_2513, nys_2514))) is var _t2521 && Truthy(_t2521) ? _t2521 : ((V)(1D)));
ux_2516 = (nxs_2513 / ToNum(nl_2515));
uy_2517 = (nys_2514 / ToNum(nl_2515));
mn_2518 = (ToNum(r_2493) * fz_2510);
pts_2519 = Arr();
{
double k_2522 = 0;
k_2522 = 0D;
while (true) {
if (!((k_2522 < 10D))) break;
double t_2524 = 0;
double c_2525 = 0;
double s_2526 = 0;
t_2524 = ((k_2522 / 10D) * TAU_12);
c_2525 = FdLibm.Cos(t_2524);
s_2526 = FdLibm.Sin(t_2524);
PushC(pts_2519, ref _mc2527[184], Call(glob_1028, V.Undef, ((V)(((sx_2511 - ((uy_2517 * ToNum(r_2493)) * c_2525)) + ((ux_2516 * mn_2518) * s_2526)))), Add(Add(sy_2512, ((V)(((ux_2516 * ToNum(r_2493)) * c_2525)))), ((V)(((uy_2517 * mn_2518) * s_2526))))));
k_2522++;
}
}
dd_2469.V(Call(closedD_36, V.Undef, pts_2519));
return default;
}, 1, "", true));
Call(set_1050, V.Undef, GetC(E_993, "spots3", ref _ic1074[1292]), ((V)("d")), (((V)(dd_2469.Str)) is var _t2528 && Truthy(_t2528) ? _t2528 : ((V)("M0 0"))));
}
if (Truthy(((GetC(E_993, "belly", ref _ic1074[1293]) is var _t2529 && !Truthy(_t2529) ? _t2529 : GetC(D_991, "body3", ref _ic1074[1294])) is var _t2530 && !Truthy(_t2530) ? _t2530 : GetC(D_991, "belly", ref _ic1074[1295])))) {
V bx_2531 = default;
V by_2532 = default;
V bz_2533 = default;
V brx_2534 = default;
V bry_2535 = default;
V brz_2536 = default;
V bf_2537 = default;
{ V _t2538 = GetC(GetC(D_991, "body3", ref _ic1074[1296]), "c", ref _ic1074[1297]);
{ V _t2539 = ListOf(_t2538);
{ V _t2540 = GetIdx(_t2539, 0D);
bx_2531 = _t2540; }
{ V _t2541 = GetIdx(_t2539, 1D);
by_2532 = _t2541; }
{ V _t2542 = GetIdx(_t2539, 2D);
bz_2533 = _t2542; }
} }
{ V _t2543 = GetC(GetC(D_991, "body3", ref _ic1074[1298]), "r", ref _ic1074[1299]);
{ V _t2544 = ListOf(_t2543);
{ V _t2545 = GetIdx(_t2544, 0D);
brx_2534 = _t2545; }
{ V _t2546 = GetIdx(_t2544, 1D);
bry_2535 = _t2546; }
{ V _t2547 = GetIdx(_t2544, 2D);
brz_2536 = _t2547; }
} }
bf_2537 = FnTup((V _arrowThis2556, int _argc2548, V x_2554, V y_2555, V _a2552, V _a2553, V[] _rest2549) => {
double dx_2557 = 0;
double v_2558 = 0;
double cw_2559 = 0;
double w_2560 = 0;
double dd_2561 = 0;
double q_2562 = 0;
V z_2563 = default;
double rim_2564 = 0;
double Xc_2565 = 0;
dx_2557 = (ToNum(x_2554) - ToNum(bx_2531));
v_2558 = H404(((ToNum(y_2555) - ToNum(by_2532)) / ToNum(bry_2535)), (-0.98), 0.98);
cw_2559 = System.Math.Sqrt((1D - (v_2558 * v_2558)));
w_2560 = (ToNum(brx_2534) * cw_2559);
dd_2561 = (ToNum(brz_2536) * cw_2559);
q_2562 = (1D - ((dx_2557 / w_2560) * (dx_2557 / w_2560)));
z_2563 = Add(bz_2533, ((V)((dd_2561 * System.Math.Sqrt(Max(0D, q_2562))))));
rim_2564 = Hypot((w_2560 * cyb_1011), (dd_2561 * syb_1012));
Xc_2565 = (ToNum(bz_2533) * syb_1012);
return CallT(glob_1028, V.Undef, ((V)((50D + H404(((dx_2557 * cyb_1011) + (ToNum(z_2563) * syb_1012)), (Xc_2565 - rim_2564), (Xc_2565 + rim_2564))))), y_2555);
return default;
}, 2, "", true);
Call(set_1050, V.Undef, GetC(E_993, "belly", ref _ic1074[1300]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC((GetC(R_992, "bellyP", ref _ic1074[1301]) is var _t2574 && Truthy(_t2574) ? _t2574 : SetC(R_992, "bellyP", InvokeC(Call(flat_34, V.Undef, GetC(R_992, "belly", ref _ic1074[1302]), ((V)(4D))), "slice", ref _mc1306[186], ((V)(0D)), ((V)((-1D)))), ref _ic1074[1303])), "map", ref _mc1306[187], FnTup((V _arrowThis2573, int _argc2566, V p_2572, V _a2569, V _a2570, V _a2571, V[] _rest2567) => {
return CallT(bf_2537, V.Undef, GetI(p_2572, 0), GetI(p_2572, 1));
}, 1, "", true))));
Call(set_1050, V.Undef, GetC(E_993, "belly", ref _ic1074[1304]), ((V)("opacity")), ((V)(H408(H402(((cyb_1011 - 0.15) / 0.45))))));
} else {
if (Truthy(GetC(E_993, "belly", ref _ic1074[1305]))) {
if (Truthy((GetC(D_991, "bellyTurn", ref _ic1074[1306]) is var _t2575 && !Truthy(_t2575) ? _t2575 : GetC(D_991, "belly", ref _ic1074[1307])))) {
V BX_2576 = default;
V BY_2577 = default;
V BW_2578 = default;
V BH_2579 = default;
V bf_2580 = default;
{ V _t2581 = GetC(D_991, "body", ref _ic1074[1308]);
{ V _t2582 = ListOf(_t2581);
{ V _t2583 = GetIdx(_t2582, 0D);
BX_2576 = _t2583; }
{ V _t2584 = GetIdx(_t2582, 1D);
BY_2577 = _t2584; }
{ V _t2585 = GetIdx(_t2582, 2D);
BW_2578 = _t2585; }
{ V _t2586 = GetIdx(_t2582, 3D);
BH_2579 = _t2586; }
} }
bf_2580 = FnTup((V _arrowThis2595, int _argc2587, V x_2593, V y_2594, V _a2591, V _a2592, V[] _rest2588) => {
double dx_2596 = 0;
double v_2597 = 0;
double w_2598 = 0;
double wc_2599 = 0;
double q_2600 = 0;
double z_2601 = 0;
double X_2602 = 0;
dx_2596 = (ToNum(x_2593) - ToNum(BX_2576));
v_2597 = H404(((ToNum(y_2594) - ToNum(BY_2577)) / ToNum(BH_2579)), (-1D), 1D);
w_2598 = (ToNum(BW_2578) * System.Math.Sqrt((1D - (v_2597 * v_2597))));
wc_2599 = (ToNum(BW_2578) * System.Math.Sqrt((1D - ((v_2597 * v_2597) * 0.36))));
q_2600 = ((wc_2599 * wc_2599) - (dx_2596 * dx_2596));
z_2601 = ((q_2600 > 0D) ? System.Math.Sqrt(q_2600) : 0D);
X_2602 = ((dx_2596 * cyb_1011) + (z_2601 * syb_1012));
if (((((-dx_2596) * syb_1012) + (z_2601 * cyb_1011)) < 0D)) {
X_2602 = (((X_2602 < 0D) ? (-1D) : 1D) * wc_2599);
}
return CallT(glob_1028, V.Undef, Add(BX_2576, ((V)(H404(X_2602, (-w_2598), w_2598)))), y_2594);
return default;
}, 2, "", true);
Call(set_1050, V.Undef, GetC(E_993, "belly", ref _ic1074[1309]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC((GetC(R_992, "bellyP", ref _ic1074[1310]) is var _t2611 && Truthy(_t2611) ? _t2611 : SetC(R_992, "bellyP", InvokeC(Call(flat_34, V.Undef, GetC(R_992, "belly", ref _ic1074[1311]), ((V)(4D))), "slice", ref _mc1306[188], ((V)(0D)), ((V)((-1D)))), ref _ic1074[1312])), "map", ref _mc1306[189], FnTup((V _arrowThis2610, int _argc2603, V p_2609, V _a2606, V _a2607, V _a2608, V[] _rest2604) => {
return CallT(bf_2580, V.Undef, GetI(p_2609, 0), GetI(p_2609, 1));
}, 1, "", true))));
Call(set_1050, V.Undef, GetC(E_993, "belly", ref _ic1074[1313]), ((V)("opacity")), ((V)(H408(H402(((cyb_1011 + 0.3) / 0.4))))));
} else {
Call(set_1050, V.Undef, GetC(E_993, "belly", ref _ic1074[1314]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "belly", ref _ic1074[1315]), glob_1028));
}
}
}
if (Truthy(GetC(E_993, "coat", ref _ic1074[1316]))) {
V K_2612 = default;
V ed_2613 = default;
V ld_2614 = default;
V p2s_2615 = default;
double br_2616 = 0;
V LA_2617 = default;
double gl_2618 = 0;
V PJ_2619 = default;
V SM2_2620 = default;
JsStrBuf mB_2621 = null;
JsStrBuf mBF_2622 = null;
JsStrBuf mHF_2623 = null;
V LS_2624 = default;
V cS_2625 = default;
V f_2626 = default;
V put_2627 = default;
K_2612 = GetC(R_992, "coat", ref _ic1074[1317]);
ed_2613 = (GetC(I_988, "ed", ref _ic1074[1318]) is var _t2628 && Truthy(_t2628) ? _t2628 : ((V)(0D)));
ld_2614 = (GetC(I_988, "ld", ref _ic1074[1319]) is var _t2629 && Truthy(_t2629) ? _t2629 : ((V)(0D)));
p2s_2615 = Fn((V _arrowThis2637, int _argc2630, V q_2636, V _a2633, V _a2634, V _a2635, V[] _rest2631) => {
return ((V)(JsStrBuf.Begin().N(H408(ToNum(GetI(q_2636, 0)))).S(" ").N(H408(ToNum(GetI(q_2636, 1)))).End()));
}, 1, "", true);
br_2616 = H404(Max(ToNum((GetC(P_989, "bristle", ref _ic1074[1320]) is var _t2638 && Truthy(_t2638) ? _t2638 : ((V)(0D)))), (H404(ToNum(GetC(P_989, "wide", ref _ic1074[1321])), 0D, 1D) * 0.85), (H402((((-ToNum(GetC(P_989, "pitch", ref _ic1074[1322]))) - 0.3) / 0.25)) * H402(((sq_1022 - 0.08) / 0.06)))), 0D, 1D);
LA_2617 = InvokeC(GetC(K_2612, "lay", ref _ic1074[1324]), "map", ref _mc1306[190], Fn((V _arrowThis2647, int _argc2639, V v_2645, V j_2646, V _a2643, V _a2644, V[] _rest2640) => {
IC[] _ic2648 = _ic;
return Add(v_2645, ((V)(((ToNum(GetK(GetC(K_2612, "layUp", ref _ic2648[1323]), j_2646)) - ToNum(v_2645)) * br_2616))));
}, 2, "", true));
gl_2618 = (1D + (br_2616 * 0.22));
PJ_2619 = FnTup((V _arrowThis2657, int _argc2649, V p_2655, V w_2656, V _a2653, V _a2654, V[] _rest2650) => {
V B_2658 = default;
V zb_2659 = default;
V A_2660 = default;
V za_2661 = default;
B_2658 = Call(byw_1048, V.Undef, GetI(p_2655, 0), GetI(p_2655, 1), GetI(p_2655, 2));
zb_2659 = Call(bywZ_1049, V.Undef, GetI(p_2655, 0), GetI(p_2655, 2));
if (LeN(w_2656, 0.002)) {
return new Tup(B_2658, zb_2659);
}
A_2660 = Call(sph_1036, V.Undef, GetI(p_2655, 0), GetI(p_2655, 1), GetI(p_2655, 2));
za_2661 = Call(sphZ_1037, V.Undef, GetI(p_2655, 0), GetI(p_2655, 1), GetI(p_2655, 2));
if (GeN(w_2656, 0.998)) {
return new Tup(A_2660, za_2661);
}
return new Tup(Arr(Add(GetI(B_2658, 0), ((V)(((ToNum(GetI(A_2660, 0)) - ToNum(GetI(B_2658, 0))) * ToNum(w_2656))))), Add(GetI(B_2658, 1), ((V)(((ToNum(GetI(A_2660, 1)) - ToNum(GetI(B_2658, 1))) * ToNum(w_2656)))))), Add(zb_2659, ((V)(((ToNum(za_2661) - ToNum(zb_2659)) * ToNum(w_2656))))));
return default;
}, 2, "", true);
SM2_2620 = InvokeC(GetC(K_2612, "mesh", ref _ic1074[1328]), "map", ref _mc1306[192], Fn((V _arrowThis2669, int _argc2662, V row_2668, V _a2665, V _a2666, V _a2667, V[] _rest2663) => {
MC[] _mc2682 = _mc;
return InvokeC(row_2668, "map", ref _mc2682[191], Fn((V _arrowThis2677, int _argc2670, V v_2676, V _a2673, V _a2674, V _a2675, V[] _rest2671) => {
IC[] _ic2681 = _ic;
V q_2678 = default;
V z_2679 = default;
{ Tup _t2680 = CallT(PJ_2619, V.Undef, GetC(v_2676, "p", ref _ic2681[1325]), GetC(v_2676, "w", ref _ic2681[1326])).Listed();
q_2678 = _t2680.Get(0);
z_2679 = _t2680.Get(1);
}
return Lit(ref _sh[19], _ln[19], q_2678, z_2679, GetC(v_2676, "w", ref _ic2681[1327]));
return default;
}, 1, "", true));
}, 1, "", true));
mB_2621 = JsStrBuf.Local("");
mBF_2622 = JsStrBuf.Local("");
mHF_2623 = JsStrBuf.Local("");
{
double r_2683 = 0;
r_2683 = 0D;
while (true) {
if (!((r_2683 < (ToNum(GetLen(SM2_2620)) - 1D)))) break;
{
double i_2685 = 0;
i_2685 = 0D;
while (true) {
if (!(Lt(((V)(i_2685)), GetLen(GetIdx(SM2_2620, r_2683))))) break;
double i2_2687 = 0;
V c_2688 = default;
V w_2689 = default;
double ar_2690 = 0;
V d_2691 = default;
i2_2687 = ((i_2685 + 1D) % ToNum(GetLen(GetIdx(SM2_2620, r_2683))));
c_2688 = Arr(GetIdx(GetIdx(SM2_2620, r_2683), i_2685), GetIdx(GetIdx(SM2_2620, r_2683), i2_2687), GetIdx(GetIdx(SM2_2620, (r_2683 + 1D)), i2_2687), GetIdx(GetIdx(SM2_2620, (r_2683 + 1D)), i_2685));
w_2689 = InvokeC(c_2688, "map", ref _mc1306[193], Fn((V _arrowThis2699, int _argc2692, V o_2698, V _a2695, V _a2696, V _a2697, V[] _rest2693) => {
IC[] _ic2700 = _ic;
return GetC(o_2698, "q", ref _ic2700[1329]);
}, 1, "", true));
ar_2690 = 0D;
{
double k_2701 = 0;
k_2701 = 0D;
while (true) {
if (!((k_2701 < 4D))) break;
V A_2703 = default;
V B_2704 = default;
A_2703 = GetIdx(w_2689, k_2701);
B_2704 = GetIdx(w_2689, ((k_2701 + 1D) % 4D));
ar_2690 = (ar_2690 + ((ToNum(GetI(A_2703, 0)) * ToNum(GetI(B_2704, 1))) - (ToNum(GetI(B_2704, 0)) * ToNum(GetI(A_2703, 1)))));
k_2701++;
}
}
if ((ar_2690 < 0D)) {
InvokeC(w_2689, "reverse", ref _mc1306[194]);
}
d_2691 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2689, "map", ref _mc1306[195], p2s_2615), "join", ref _mc1306[196], ((V)(" L")))).S("Z").End()));
if (((ToNum(Add(Add(Add(GetC(GetI(c_2688, 0), "z", ref _ic1074[1330]), GetC(GetI(c_2688, 1), "z", ref _ic1074[1331])), GetC(GetI(c_2688, 2), "z", ref _ic1074[1332])), GetC(GetI(c_2688, 3), "z", ref _ic1074[1333]))) / 4D) > 0D)) {
if (((ToNum(Add(Add(Add(GetC(GetI(c_2688, 0), "w", ref _ic1074[1334]), GetC(GetI(c_2688, 1), "w", ref _ic1074[1335])), GetC(GetI(c_2688, 2), "w", ref _ic1074[1336])), GetC(GetI(c_2688, 3), "w", ref _ic1074[1337]))) / 4D) > 0.5)) {
mHF_2623.V(d_2691);
} else {
mBF_2622.V(d_2691);
}
} else {
mB_2621.V(d_2691);
}
i_2685++;
}
}
r_2683++;
}
}
LS_2624 = Lit(ref _sh[20], _ln[20], Arr(), Arr(), Arr());
cS_2625 = CallT(PJ_2619, V.Undef, Arr(((V)(50D)), ((V)(62D)), ((V)(0D))), ((V)(0.5))).Get(0);
f_2626 = GetC(K_2612, "tipF", ref _ic1074[1338]);
InvokeC(GetC(K_2612, "sp", ref _ic1074[1351]), "forEach", ref _mc1306[200], Fn((V _arrowThis2712, int _argc2705, V s_2711, V _a2708, V _a2709, V _a2710, V[] _rest2706) => {
MC[] _mc2745 = _mc;
IC[] _ic2735 = _ic;
V ou_2713 = default;
V dv_2714 = default;
V dl_2715 = default;
double ln_2716 = 0;
V tip_2717 = default;
V A_2718 = default;
V zr_2719 = default;
V Tt_2720 = default;
V zt_2721 = default;
double k_2722 = 0;
double vx_2723 = 0;
double vy_2724 = 0;
double L_2725 = 0;
double nx_2726 = 0;
double ny_2727 = 0;
V w_2728 = default;
double wob_2729 = 0;
V T_2730 = default;
V B1_2731 = default;
V B2_2732 = default;
V d_2733 = default;
V dt_2734 = default;
ou_2713 = Add(GetI(LA_2617, 0), ((V)((ToNum(GetC(s_2711, "rim", ref _ic2735[1339])) * (1D - br_2616)))));
dv_2714 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2745[197], Fn((V _arrowThis2743, int _argc2736, V j_2742, V _a2739, V _a2740, V _a2741, V[] _rest2737) => {
IC[] _ic2744 = _ic;
return Add(((V)(((ToNum(GetK(GetC(s_2711, "n", ref _ic2744[1340]), j_2742)) * ToNum(ou_2713)) + (ToNum(GetK(GetC(s_2711, "e", ref _ic2744[1341]), j_2742)) * ToNum(GetI(LA_2617, 1)))))), (SEqN(j_2742, 1D) ? GetI(LA_2617, 2) : ((V)(0D))));
}, 1, "", true));
dl_2715 = (((V)(Hypot(ToNum(GetI(dv_2714, 0)), ToNum(GetI(dv_2714, 1)), ToNum(GetI(dv_2714, 2))))) is var _t2746 && Truthy(_t2746) ? _t2746 : ((V)(1D)));
ln_2716 = ((ToNum(GetC(s_2711, "len", ref _ic2735[1342])) * gl_2618) / ToNum(dl_2715));
tip_2717 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2745[198], Fn((V _arrowThis2754, int _argc2747, V j_2753, V _a2750, V _a2751, V _a2752, V[] _rest2748) => {
IC[] _ic2755 = _ic;
return Add(GetK(GetC(s_2711, "r", ref _ic2755[1343]), j_2753), ((V)((ToNum(GetK(dv_2714, j_2753)) * ln_2716))));
}, 1, "", true));
{ Tup _t2756 = CallT(PJ_2619, V.Undef, GetC(s_2711, "r", ref _ic2735[1344]), GetC(s_2711, "o", ref _ic2735[1345])).Listed();
A_2718 = _t2756.Get(0);
zr_2719 = _t2756.Get(1);
}
{ Tup _t2757 = CallT(PJ_2619, V.Undef, tip_2717, GetC(s_2711, "o", ref _ic2735[1346])).Listed();
Tt_2720 = _t2757.Get(0);
zt_2721 = _t2757.Get(1);
}
k_2722 = (ToNum(GetC(s_2711, "len", ref _ic2735[1347])) / 10D);
vx_2723 = (ToNum(GetI(Tt_2720, 0)) - ToNum(GetI(A_2718, 0)));
vy_2724 = (ToNum(GetI(Tt_2720, 1)) - ToNum(GetI(A_2718, 1)));
L_2725 = Hypot(vx_2723, vy_2724);
if ((L_2725 < 1.2)) {
double ox_2758 = 0;
double oy_2759 = 0;
V ol_2760 = default;
ox_2758 = (ToNum(GetI(A_2718, 0)) - ToNum(GetI(cS_2625, 0)));
oy_2759 = (ToNum(GetI(A_2718, 1)) - ToNum(GetI(cS_2625, 1)));
ol_2760 = (((V)(Hypot(ox_2758, oy_2759))) is var _t2761 && Truthy(_t2761) ? _t2761 : ((V)(1D)));
vx_2723 = ((ox_2758 / ToNum(ol_2760)) * 1.2);
vy_2724 = ((oy_2759 / ToNum(ol_2760)) * 1.2);
L_2725 = 1.2;
}
nx_2726 = ((-vy_2724) / L_2725);
ny_2727 = (vx_2723 / L_2725);
w_2728 = GetC(s_2711, "w", ref _ic2735[1348]);
wob_2729 = ((FdLibm.Sin(((ToNum(now_990) / 520D) + (ToNum(GetC(s_2711, "i", ref _ic2735[1349])) * 1.7))) * 0.2) * k_2722);
T_2730 = Arr(Add(Add(Add(GetI(A_2718, 0), ((V)(vx_2723))), ((V)(((ToNum(ed_2613) * 0.3) * k_2722)))), ((V)((nx_2726 * wob_2729)))), ((V)(((ToNum(Add(GetI(A_2718, 1), ((V)(vy_2724)))) - ((ToNum(ld_2614) * 0.25) * k_2722)) + (ny_2727 * wob_2729)))));
B1_2731 = Arr(Add(GetI(A_2718, 0), ((V)((nx_2726 * ToNum(w_2728))))), Add(GetI(A_2718, 1), ((V)((ny_2727 * ToNum(w_2728))))));
B2_2732 = Arr(((V)((ToNum(GetI(A_2718, 0)) - (nx_2726 * ToNum(w_2728))))), ((V)((ToNum(GetI(A_2718, 1)) - (ny_2727 * ToNum(w_2728))))));
d_2733 = ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2615, V.Undef, B1_2731)).S(" L").V(Call(p2s_2615, V.Undef, T_2730)).S(" L").V(Call(p2s_2615, V.Undef, B2_2732)).End()));
dt_2734 = ((V)((Truthy(f_2626) ? JsStrBuf.Begin().S("M").V(Call(p2s_2615, V.Undef, Arr(Add(GetI(B1_2731, 0), ((V)(((ToNum(GetI(T_2730, 0)) - ToNum(GetI(B1_2731, 0))) * ToNum(f_2626))))), Add(GetI(B1_2731, 1), ((V)(((ToNum(GetI(T_2730, 1)) - ToNum(GetI(B1_2731, 1))) * ToNum(f_2626)))))))).S(" L").V(Call(p2s_2615, V.Undef, T_2730)).S(" L").V(Call(p2s_2615, V.Undef, Arr(Add(GetI(B2_2732, 0), ((V)(((ToNum(GetI(T_2730, 0)) - ToNum(GetI(B2_2732, 0))) * ToNum(f_2626))))), Add(GetI(B2_2732, 1), ((V)(((ToNum(GetI(T_2730, 1)) - ToNum(GetI(B2_2732, 1))) * ToNum(f_2626)))))))).S("Z").End() : "")));
PushC(GetK(LS_2624, ((V)((GtN(zr_2719, (-1.5)) ? (GtN(GetC(s_2711, "o", ref _ic2735[1350]), 0.5) ? "headF" : "bodyF") : "back")))), ref _mc2745[199], Arr(((V)((ToNum(Add(zr_2719, zt_2721)) / 2D))), d_2733, dt_2734));
return default;
}, 1, "", true));
put_2627 = Fn((V _arrowThis2770, int _argc2762, V pool_2768, V list_2769, V _a2766, V _a2767, V[] _rest2763) => {
MC[] _mc2780 = _mc;
InvokeC(list_2769, "sort", ref _mc2780[201], Fn((V _arrowThis2779, int _argc2771, V a_2777, V b_2778, V _a2775, V _a2776, V[] _rest2772) => {
return ((V)((ToNum(GetI(a_2777, 0)) - ToNum(GetI(b_2778, 0)))));
}, 2, "", true));
InvokeC(pool_2768, "forEach", ref _mc2780[202], Fn((V _arrowThis2789, int _argc2781, V el_2787, V i_2788, V _a2785, V _a2786, V[] _rest2782) => {
IC[] _ic2793 = _ic;
V v_2790 = default;
V d_2791 = default;
V dt_2792 = default;
v_2790 = GetK(list_2769, i_2788);
d_2791 = (Truthy(v_2790) ? GetI(v_2790, 1) : ((V)("")));
dt_2792 = (Truthy(v_2790) ? GetI(v_2790, 2) : ((V)("")));
if (!SEq(GetC(el_2787, "_d", ref _ic2793[1352]), d_2791)) {
SetC(el_2787, "_d", d_2791, ref _ic2793[1353]);
Call(set_1050, V.Undef, GetC(el_2787, "firstChild", ref _ic2793[1354]), ((V)("d")), d_2791);
}
if (!SEq(GetC(el_2787, "_t", ref _ic2793[1355]), dt_2792)) {
SetC(el_2787, "_t", dt_2792, ref _ic2793[1356]);
Call(set_1050, V.Undef, GetC(el_2787, "lastChild", ref _ic2793[1357]), ((V)("d")), dt_2792);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2627, V.Undef, GetC(GetC(E_993, "coat", ref _ic1074[1358]), "back", ref _ic1074[1359]), GetC(LS_2624, "back", ref _ic1074[1360]));
Call(put_2627, V.Undef, GetC(GetC(E_993, "coat", ref _ic1074[1361]), "bodyF", ref _ic1074[1362]), GetC(LS_2624, "bodyF", ref _ic1074[1363]));
Call(put_2627, V.Undef, GetC(GetC(E_993, "coat", ref _ic1074[1364]), "headF", ref _ic1074[1365]), GetC(LS_2624, "headF", ref _ic1074[1366]));
Call(set_1050, V.Undef, GetC(GetC(E_993, "coat", ref _ic1074[1367]), "mB", ref _ic1074[1368]), ((V)("d")), ((V)(mB_2621.Str)));
Call(set_1050, V.Undef, GetC(GetC(E_993, "coat", ref _ic1074[1369]), "mBF", ref _ic1074[1370]), ((V)("d")), ((V)(mBF_2622.Str)));
Call(set_1050, V.Undef, GetC(GetC(E_993, "coat", ref _ic1074[1371]), "mHF", ref _ic1074[1372]), ((V)("d")), ((V)(mHF_2623.Str)));
} else {
if (Truthy(GetC(E_993, "hog", ref _ic1074[1373]))) {
V K_2794 = default;
V ed_2795 = default;
V ld_2796 = default;
double grow_2797 = 0;
V BX0_2798 = default;
V BY0_2799 = default;
V BW0_2800 = default;
V BH0_2801 = default;
double BZ_2802 = 0;
V hw_2803 = default;
double dyw_2804 = 0;
V rot_2805 = default;
V fac_2806 = default;
V p2s_2807 = default;
V W2_2808 = default;
V surf_2809 = default;
V S_2810 = default;
V na_2811 = default;
JsStrBuf dB_2812 = null;
JsStrBuf dF_2813 = null;
V LS_2814 = default;
V put_2815 = default;
K_2794 = GetC(R_992, "hog", ref _ic1074[1374]);
ed_2795 = (GetC(I_988, "ed", ref _ic1074[1375]) is var _t2816 && Truthy(_t2816) ? _t2816 : ((V)(0D)));
ld_2796 = (GetC(I_988, "ld", ref _ic1074[1376]) is var _t2817 && Truthy(_t2817) ? _t2817 : ((V)(0D)));
grow_2797 = ((1D + (H404(ToNum(GetC(P_989, "wide", ref _ic1074[1377])), 0D, 1D) * 0.2)) + (Max(0D, sq_1022) * 0.15));
{ V _t2818 = GetC(D_991, "body", ref _ic1074[1378]);
{ V _t2819 = ListOf(_t2818);
{ V _t2820 = GetIdx(_t2819, 0D);
BX0_2798 = _t2820; }
{ V _t2821 = GetIdx(_t2819, 1D);
BY0_2799 = _t2821; }
{ V _t2822 = GetIdx(_t2819, 2D);
BW0_2800 = _t2822; }
{ V _t2823 = GetIdx(_t2819, 3D);
BH0_2801 = _t2823; }
} }
BZ_2802 = (ToNum(BW0_2800) * 0.75);
hw_2803 = Fn((V _arrowThis2831, int _argc2824, V p_2830, V _a2827, V _a2828, V _a2829, V[] _rest2825) => {
return ((V)((H402(((60D - ToNum(GetI(p_2830, 1))) / 18D)) * H402((ToNum(Add(GetI(p_2830, 2), ((V)(26D)))) / 14D)))));
}, 1, "", true);
dyw_2804 = (yh_1006 - yb_1005);
rot_2805 = FnTup((V _arrowThis2840, int _argc2832, V p_2838, V w_2839, V _a2836, V _a2837, V[] _rest2833) => {
double a_2841 = 0;
double c_2842 = 0;
double s_2843 = 0;
double x_2844 = 0;
V y_2845 = default;
double z_2846 = 0;
if (!(Truthy(w_2839))) {
return new Tup(((V)(((50D + ((ToNum(GetI(p_2838, 0)) - 50D) * cyb_1011)) + (ToNum(GetI(p_2838, 2)) * syb_1012)))), GetI(p_2838, 1), ((V)((((-(ToNum(GetI(p_2838, 0)) - 50D)) * syb_1012) + (ToNum(GetI(p_2838, 2)) * cyb_1011)))));
}
a_2841 = (yb_1005 + (dyw_2804 * ToNum(w_2839)));
c_2842 = FdLibm.Cos(a_2841);
s_2843 = FdLibm.Sin(a_2841);
x_2844 = ((50D + ((ToNum(GetI(p_2838, 0)) - 50D) * c_2842)) + (ToNum(GetI(p_2838, 2)) * s_2843));
y_2845 = GetI(p_2838, 1);
z_2846 = (((-(ToNum(GetI(p_2838, 0)) - 50D)) * s_2843) + (ToNum(GetI(p_2838, 2)) * c_2842));
if (NumTruthy(ph_1010)) {
double pa_2847 = 0;
double cc_2848 = 0;
double ss_2849 = 0;
double dy_2850 = 0;
pa_2847 = (ph_1010 * ToNum(w_2839));
cc_2848 = FdLibm.Cos(pa_2847);
ss_2849 = FdLibm.Sin(pa_2847);
dy_2850 = (ToNum(y_2845) - ToNum(HY_997));
y_2845 = ((V)((ToNum(Add(HY_997, ((V)((dy_2850 * cc_2848))))) - (z_2846 * ss_2849))));
z_2846 = ((dy_2850 * ss_2849) + (z_2846 * cc_2848));
}
return new Tup(((V)(x_2844)), y_2845, ((V)(z_2846)));
return default;
}, 2, "", true);
fac_2806 = Fn((V _arrowThis2859, int _argc2851, V n_2857, V w_2858, V _a2855, V _a2856, V[] _rest2852) => {
double a_2860 = 0;
if (!(Truthy(w_2858))) {
return ((V)((((-ToNum(GetI(n_2857, 0))) * syb_1012) + (ToNum(GetI(n_2857, 2)) * cyb_1011))));
}
a_2860 = (yb_1005 + (dyw_2804 * ToNum(w_2858)));
return ((V)((((-ToNum(GetI(n_2857, 0))) * FdLibm.Sin(a_2860)) + (ToNum(GetI(n_2857, 2)) * FdLibm.Cos(a_2860)))));
return default;
}, 2, "", true);
p2s_2807 = Fn((V _arrowThis2868, int _argc2861, V q_2867, V _a2864, V _a2865, V _a2866, V[] _rest2862) => {
return ((V)(JsStrBuf.Begin().N(H408(ToNum(GetI(q_2867, 0)))).S(" ").N(H408(ToNum(GetI(q_2867, 1)))).End()));
}, 1, "", true);
if (!(Truthy(GetC(K_2794, "GW", ref _ic1074[1379])))) {
SetC(K_2794, "GW", InvokeC(GetC(K_2794, "G", ref _ic1074[1380]), "map", ref _mc1306[204], Fn((V _arrowThis2876, int _argc2869, V row_2875, V _a2872, V _a2873, V _a2874, V[] _rest2870) => {
MC[] _mc2877 = _mc;
return InvokeC(row_2875, "map", ref _mc2877[203], hw_2803);
}, 1, "", true)), ref _ic1074[1381]);
InvokeC(GetC(K_2794, "sp", ref _ic1074[1389]), "forEach", ref _mc1306[205], Fn((V _arrowThis2885, int _argc2878, V s_2884, V _a2881, V _a2882, V _a2883, V[] _rest2879) => {
IC[] _ic2886 = _ic;
SetC(s_2884, "hw", Call(hw_2803, V.Undef, Arr(((V)((ToNum(Add(GetI(GetC(s_2884, "b1", ref _ic2886[1382]), 0), GetI(GetC(s_2884, "b2", ref _ic2886[1383]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2884, "b1", ref _ic2886[1384]), 1), GetI(GetC(s_2884, "b2", ref _ic2886[1385]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2884, "b1", ref _ic2886[1386]), 2), GetI(GetC(s_2884, "b2", ref _ic2886[1387]), 2))) / 2D))))), ref _ic2886[1388]);
return default;
}, 1, "", true));
}
W2_2808 = FnTup((V _arrowThis2895, int _argc2887, V X_2893, V Y_2894, V _a2891, V _a2892, V[] _rest2888) => {
double w_2896 = 0;
V a_2897 = default;
Tup b_2898 = default;
w_2896 = H402(((ToNum(NY_1004) - ToNum(Y_2894)) / 12D));
if ((w_2896 <= 0D)) {
return CallT(glob_1028, V.Undef, X_2893, Y_2894);
}
a_2897 = Call(headT_1034, V.Undef, X_2893, Y_2894);
if ((w_2896 >= 1D)) {
return Tup.Of(a_2897);
}
b_2898 = CallT(glob_1028, V.Undef, X_2893, Y_2894);
return new Tup(Add(b_2898.Get(0), ((V)(((ToNum(GetI(a_2897, 0)) - ToNum(b_2898.Get(0))) * w_2896)))), Add(b_2898.Get(1), ((V)(((ToNum(GetI(a_2897, 1)) - ToNum(b_2898.Get(1))) * w_2896)))));
return default;
}, 2, "", true);
surf_2809 = Fn((V _arrowThis2907, int _argc2899, V X_2905, V Y_2906, V _a2903, V _a2904, V[] _rest2900) => {
double a_2908 = 0;
double b_2909 = 0;
a_2908 = ((1D - Pow(((ToNum(X_2905) - ToNum(HX_996)) / ToNum(SR_999)), 2D)) - Pow(((ToNum(Y_2906) - ToNum(HY_997)) / ToNum(SRY_1001)), 2D));
b_2909 = ((1D - Pow(((ToNum(X_2905) - ToNum(BX0_2798)) / ToNum(BW0_2800)), 2D)) - Pow(((ToNum(Y_2906) - ToNum(BY0_2799)) / ToNum(BH0_2801)), 2D));
return ((V)(Max(((a_2908 > 0D) ? (ToNum(SR_999) * System.Math.Sqrt(a_2908)) : (-1000000000D)), ((b_2909 > 0D) ? (BZ_2802 * System.Math.Sqrt(b_2909)) : (-1000000000D)))));
return default;
}, 2, "", true);
S_2810 = InvokeC(GetC(K_2794, "G", ref _ic1074[1391]), "map", ref _mc1306[207], Fn((V _arrowThis2918, int _argc2910, V row_2916, V j_2917, V _a2914, V _a2915, V[] _rest2911) => {
MC[] _mc2930 = _mc;
return InvokeC(row_2916, "map", ref _mc2930[206], Fn((V _arrowThis2927, int _argc2919, V p_2925, V i_2926, V _a2923, V _a2924, V[] _rest2920) => {
IC[] _ic2929 = _ic;
V q_2928 = default;
q_2928 = Call(rot_2805, V.Undef, p_2925, GetK(GetK(GetC(K_2794, "GW", ref _ic2929[1390]), j_2917), i_2926));
return Lit(ref _sh[21], _ln[21], q_2928, Call(W2_2808, V.Undef, GetI(q_2928, 0), GetI(q_2928, 1)));
return default;
}, 2, "", true));
}, 2, "", true));
na_2811 = GetLen(GetC(K_2794, "A", ref _ic1074[1392]));
dB_2812 = JsStrBuf.Local("");
dF_2813 = JsStrBuf.Local("");
{
double j_2931 = 0;
j_2931 = 0D;
while (true) {
if (!((j_2931 < (ToNum(GetLen(GetC(K_2794, "B", ref _ic1074[1393]))) - 1D)))) break;
{
double i_2933 = 0;
i_2933 = 0D;
while (true) {
if (!(Lt(((V)(i_2933)), na_2811))) break;
double i2_2935 = 0;
V c_2936 = default;
V w_2937 = default;
double ar_2938 = 0;
V d_2939 = default;
i2_2935 = ((i_2933 + 1D) % ToNum(na_2811));
c_2936 = Arr(GetIdx(GetIdx(S_2810, j_2931), i_2933), GetIdx(GetIdx(S_2810, j_2931), i2_2935), GetIdx(GetIdx(S_2810, (j_2931 + 1D)), i2_2935), GetIdx(GetIdx(S_2810, (j_2931 + 1D)), i_2933));
w_2937 = InvokeC(c_2936, "map", ref _mc1306[208], Fn((V _arrowThis2947, int _argc2940, V o_2946, V _a2943, V _a2944, V _a2945, V[] _rest2941) => {
IC[] _ic2948 = _ic;
return GetC(o_2946, "w", ref _ic2948[1394]);
}, 1, "", true));
ar_2938 = 0D;
{
double k_2949 = 0;
k_2949 = 0D;
while (true) {
if (!((k_2949 < 4D))) break;
V a_2951 = default;
V b_2952 = default;
a_2951 = GetIdx(w_2937, k_2949);
b_2952 = GetIdx(w_2937, ((k_2949 + 1D) % 4D));
ar_2938 = (ar_2938 + ((ToNum(GetI(a_2951, 0)) * ToNum(GetI(b_2952, 1))) - (ToNum(GetI(b_2952, 0)) * ToNum(GetI(a_2951, 1)))));
k_2949++;
}
}
if ((ar_2938 < 0D)) {
InvokeC(w_2937, "reverse", ref _mc1306[209]);
}
d_2939 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2937, "map", ref _mc1306[210], p2s_2807), "join", ref _mc1306[211], ((V)(" L")))).S("Z").End()));
dB_2812.V(d_2939);
if (GtN(Call(fac_2806, V.Undef, GetIdx(GetIdx(GetC(K_2794, "QN", ref _ic1074[1395]), j_2931), i_2933), ((V)((ToNum(Add(GetIdx(GetIdx(GetC(K_2794, "GW", ref _ic1074[1396]), j_2931), i_2933), GetIdx(GetIdx(GetC(K_2794, "GW", ref _ic1074[1397]), (j_2931 + 1D)), ((i_2933 + 1D) % ToNum(na_2811))))) / 2D)))), 0.02)) {
double mx_2953 = 0;
double my_2954 = 0;
double mz_2955 = 0;
mx_2953 = (ToNum(Add(GetI(GetC(GetI(c_2936, 0), "q", ref _ic1074[1398]), 0), GetI(GetC(GetI(c_2936, 2), "q", ref _ic1074[1399]), 0))) / 2D);
my_2954 = (ToNum(Add(GetI(GetC(GetI(c_2936, 0), "q", ref _ic1074[1400]), 1), GetI(GetC(GetI(c_2936, 2), "q", ref _ic1074[1401]), 1))) / 2D);
mz_2955 = (ToNum(Add(Add(Add(GetI(GetC(GetI(c_2936, 0), "q", ref _ic1074[1402]), 2), GetI(GetC(GetI(c_2936, 1), "q", ref _ic1074[1403]), 2)), GetI(GetC(GetI(c_2936, 2), "q", ref _ic1074[1404]), 2)), GetI(GetC(GetI(c_2936, 3), "q", ref _ic1074[1405]), 2))) / 4D);
if ((mz_2955 > (ToNum(Call(surf_2809, V.Undef, ((V)(mx_2953)), ((V)(my_2954)))) - 1.5))) {
dF_2813.V(d_2939);
}
}
i_2933++;
}
}
j_2931++;
}
}
LS_2814 = Arr(Arr(), Arr(), Arr());
InvokeC(GetC(K_2794, "sp", ref _ic1074[1424]), "forEach", ref _mc1306[214], Fn((V _arrowThis2963, int _argc2956, V s_2962, V _a2959, V _a2960, V _a2961, V[] _rest2957) => {
MC[] _mc2992 = _mc;
IC[] _ic2982 = _ic;
V bc_2964 = default;
V t3_2965 = default;
Tup q1_2966 = default;
Tup q2_2967 = default;
Tup qt_2968 = default;
V f_2969 = default;
double k_2970 = 0;
double wob_2971 = 0;
V A1_2972 = default;
V A2_2973 = default;
Tup At_2974 = default;
double tx_2975 = 0;
double ty_2976 = 0;
V tl_2977 = default;
V Tp_2978 = default;
double vis_2979 = 0;
Tup qc_2980 = default;
V front_2981 = default;
bc_2964 = Arr(((V)((ToNum(Add(GetI(GetC(s_2962, "b1", ref _ic2982[1406]), 0), GetI(GetC(s_2962, "b2", ref _ic2982[1407]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2962, "b1", ref _ic2982[1408]), 1), GetI(GetC(s_2962, "b2", ref _ic2982[1409]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2962, "b1", ref _ic2982[1410]), 2), GetI(GetC(s_2962, "b2", ref _ic2982[1411]), 2))) / 2D))));
t3_2965 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2992[212], Fn((V _arrowThis2990, int _argc2983, V k_2989, V _a2986, V _a2987, V _a2988, V[] _rest2984) => {
IC[] _ic2991 = _ic;
return Add(GetK(bc_2964, k_2989), ((V)(((ToNum(GetK(GetC(s_2962, "t", ref _ic2991[1412]), k_2989)) - ToNum(GetK(bc_2964, k_2989))) * grow_2797))));
}, 1, "", true));
q1_2966 = CallT(rot_2805, V.Undef, GetC(s_2962, "b1", ref _ic2982[1413]), GetC(s_2962, "hw", ref _ic2982[1414]));
q2_2967 = CallT(rot_2805, V.Undef, GetC(s_2962, "b2", ref _ic2982[1415]), GetC(s_2962, "hw", ref _ic2982[1416]));
qt_2968 = CallT(rot_2805, V.Undef, t3_2965, GetC(s_2962, "hw", ref _ic2982[1417]));
f_2969 = Call(fac_2806, V.Undef, GetC(s_2962, "n", ref _ic2982[1418]), GetC(s_2962, "hw", ref _ic2982[1419]));
k_2970 = (ToNum(GetC(s_2962, "len", ref _ic2982[1420])) / 10D);
wob_2971 = ((FdLibm.Sin(((ToNum(now_990) / 520D) + (ToNum(GetC(s_2962, "i", ref _ic2982[1421])) * 1.7))) * 0.25) * k_2970);
A1_2972 = Call(W2_2808, V.Undef, q1_2966.Get(0), q1_2966.Get(1));
A2_2973 = Call(W2_2808, V.Undef, q2_2967.Get(0), q2_2967.Get(1));
At_2974 = CallT(W2_2808, V.Undef, qt_2968.Get(0), qt_2968.Get(1));
{
double mx_2993 = 0;
double my_2994 = 0;
double ax_2995 = 0;
double ay_2996 = 0;
V al_2997 = default;
double px_2998 = 0;
double py_2999 = 0;
double hx_3000 = 0;
double hy_3001 = 0;
double dp_3002 = 0;
double need_3003 = 0;
mx_2993 = (ToNum(Add(GetI(A1_2972, 0), GetI(A2_2973, 0))) / 2D);
my_2994 = (ToNum(Add(GetI(A1_2972, 1), GetI(A2_2973, 1))) / 2D);
ax_2995 = (ToNum(At_2974.Get(0)) - mx_2993);
ay_2996 = (ToNum(At_2974.Get(1)) - my_2994);
al_2997 = (((V)(Hypot(ax_2995, ay_2996))) is var _t3004 && Truthy(_t3004) ? _t3004 : ((V)(1D)));
px_2998 = ((-ay_2996) / ToNum(al_2997));
py_2999 = (ax_2995 / ToNum(al_2997));
hx_3000 = ((ToNum(GetI(A2_2973, 0)) - ToNum(GetI(A1_2972, 0))) / 2D);
hy_3001 = ((ToNum(GetI(A2_2973, 1)) - ToNum(GetI(A1_2972, 1))) / 2D);
dp_3002 = ((hx_3000 * px_2998) + (hy_3001 * py_2999));
need_3003 = ((ToNum(GetC(s_2962, "w", ref _ic2982[1422])) * 0.8) - System.Math.Abs(dp_3002));
if ((need_3003 > 0D)) {
double sg_3005 = 0;
double nx_3006 = 0;
double ny_3007 = 0;
sg_3005 = ((dp_3002 < 0D) ? (-1D) : 1D);
nx_3006 = (hx_3000 + ((px_2998 * need_3003) * sg_3005));
ny_3007 = (hy_3001 + ((py_2999 * need_3003) * sg_3005));
A1_2972 = Arr(((V)((mx_2993 - nx_3006))), ((V)((my_2994 - ny_3007))));
A2_2973 = Arr(((V)((mx_2993 + nx_3006))), ((V)((my_2994 + ny_3007))));
}
}
tx_2975 = (ToNum(GetI(A2_2973, 0)) - ToNum(GetI(A1_2972, 0)));
ty_2976 = (ToNum(GetI(A2_2973, 1)) - ToNum(GetI(A1_2972, 1)));
tl_2977 = (((V)(Hypot(tx_2975, ty_2976))) is var _t3008 && Truthy(_t3008) ? _t3008 : ((V)(1D)));
Tp_2978 = Arr(Add(Add(At_2974.Get(0), ((V)(((ToNum(ed_2795) * 0.35) * k_2970)))), ((V)(((tx_2975 / ToNum(tl_2977)) * wob_2971)))), ((V)(((ToNum(At_2974.Get(1)) - ((ToNum(ld_2796) * 0.3) * k_2970)) + ((ty_2976 / ToNum(tl_2977)) * wob_2971)))));
vis_2979 = (System.Math.Abs((((ToNum(GetI(Tp_2978, 0)) - ToNum(GetI(A1_2972, 0))) * ty_2976) - ((ToNum(GetI(Tp_2978, 1)) - ToNum(GetI(A1_2972, 1))) * tx_2975))) / (ToNum(tl_2977) * Max(1D, (ToNum(GetC(s_2962, "len", ref _ic2982[1423])) * grow_2797))));
qc_2980 = new Tup(((V)((ToNum(Add(q1_2966.Get(0), q2_2967.Get(0))) / 2D))), ((V)((ToNum(Add(q1_2966.Get(1), q2_2967.Get(1))) / 2D))), ((V)((ToNum(Add(q1_2966.Get(2), q2_2967.Get(2))) / 2D))));
front_2981 = ((GtN(f_2969, 0.1) && GtN(qc_2980.Get(2), (ToNum(Call(surf_2809, V.Undef, qc_2980.Get(0), qc_2980.Get(1))) - 1.5))) ? V.True : V.False);
PushC(GetIdx(LS_2814, (Truthy(front_2981) ? 2D : (LtN(f_2969, (-0.01)) ? 0D : 1D))), ref _mc2992[213], Arr(((V)((ToNum(Add(qc_2980.Get(2), qt_2968.Get(2))) / 2D))), ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2807, V.Undef, A1_2972)).S(" L").V(Call(p2s_2807, V.Undef, Tp_2978)).S(" L").V(Call(p2s_2807, V.Undef, A2_2973)).End())), ((V)(H408(H402((vis_2979 * 3D)))))));
return default;
}, 1, "", true));
put_2815 = Fn((V _arrowThis3017, int _argc3009, V pool_3015, V list_3016, V _a3013, V _a3014, V[] _rest3010) => {
MC[] _mc3027 = _mc;
InvokeC(list_3016, "sort", ref _mc3027[215], Fn((V _arrowThis3026, int _argc3018, V a_3024, V b_3025, V _a3022, V _a3023, V[] _rest3019) => {
return ((V)((ToNum(GetI(a_3024, 0)) - ToNum(GetI(b_3025, 0)))));
}, 2, "", true));
InvokeC(pool_3015, "forEach", ref _mc3027[216], Fn((V _arrowThis3036, int _argc3028, V el_3034, V i_3035, V _a3032, V _a3033, V[] _rest3029) => {
IC[] _ic3040 = _ic;
V v_3037 = default;
V d_3038 = default;
V o_3039 = default;
v_3037 = GetK(list_3016, i_3035);
d_3038 = (Truthy(v_3037) ? GetI(v_3037, 1) : ((V)("")));
o_3039 = (Truthy(v_3037) ? GetI(v_3037, 2) : ((V)(1D)));
if (!SEq(GetC(el_3034, "_d", ref _ic3040[1425]), d_3038)) {
SetC(el_3034, "_d", d_3038, ref _ic3040[1426]);
Call(set_1050, V.Undef, el_3034, ((V)("d")), d_3038);
}
if (!SEq(GetC(el_3034, "_o", ref _ic3040[1427]), o_3039)) {
SetC(el_3034, "_o", o_3039, ref _ic3040[1428]);
Call(set_1050, V.Undef, el_3034, ((V)("stroke-opacity")), o_3039);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2815, V.Undef, GetC(GetC(E_993, "hog", ref _ic1074[1429]), "pre", ref _ic1074[1430]), GetI(LS_2814, 0));
Call(put_2815, V.Undef, GetC(GetC(E_993, "hog", ref _ic1074[1431]), "post", ref _ic1074[1432]), GetI(LS_2814, 1));
Call(put_2815, V.Undef, GetC(GetC(E_993, "hog", ref _ic1074[1433]), "fs", ref _ic1074[1434]), GetI(LS_2814, 2));
Call(set_1050, V.Undef, GetC(GetC(E_993, "hog", ref _ic1074[1435]), "domeB", ref _ic1074[1436]), ((V)("d")), ((V)(dB_2812.Str)));
Call(set_1050, V.Undef, GetC(GetC(E_993, "hog", ref _ic1074[1437]), "domeF", ref _ic1074[1438]), ((V)("d")), ((V)(dF_2813.Str)));
} else {
if (Truthy((GetC(E_993, "mane", ref _ic1074[1439]) is var _t3041 && !Truthy(_t3041) ? _t3041 : GetC(R_992, "spk", ref _ic1074[1440])))) {
V K_3042 = default;
V cx0_3043 = default;
V cy0_3044 = default;
double grow_3045 = 0;
V tris_3046 = default;
double cY_3047 = 0;
double sY_3048 = 0;
V rot_3049 = default;
V pth_3050 = default;
K_3042 = GetC(R_992, "spk", ref _ic1074[1441]);
{ V _t3051 = GetC(K_3042, "C", ref _ic1074[1442]);
{ V _t3052 = ListOf(_t3051);
{ V _t3053 = GetIdx(_t3052, 0D);
cx0_3043 = _t3053; }
{ V _t3054 = GetIdx(_t3052, 1D);
cy0_3044 = _t3054; }
} }
grow_3045 = (1D + (H404(ToNum(GetC(P_989, "wide", ref _ic1074[1443])), 0D, 1D) * 0.12));
tris_3046 = Arr();
cY_3047 = FdLibm.Cos(yh_1006);
sY_3048 = FdLibm.Sin(yh_1006);
rot_3049 = FnTup((V _arrowThis3062, int _argc3055, V v_3061, V _a3058, V _a3059, V _a3060, V[] _rest3056) => {
double x1_3063 = 0;
double z0_3064 = 0;
x1_3063 = ((ToNum(GetI(v_3061, 0)) * cY_3047) + (ToNum(GetI(v_3061, 2)) * sY_3048));
z0_3064 = (((-ToNum(GetI(v_3061, 0))) * sY_3048) + (ToNum(GetI(v_3061, 2)) * cY_3047));
return new Tup(((V)(x1_3063)), ((V)(((ToNum(GetI(v_3061, 1)) * cp_1015) - (z0_3064 * sp_1016)))), ((V)(((ToNum(GetI(v_3061, 1)) * sp_1016) + (z0_3064 * cp_1015)))));
return default;
}, 1, "", true);
{
foreach (V _k3065 in new JsIter(GetC(K_3042, "list", ref _ic1074[1444]))) {
V q_3066 = default;
q_3066 = _k3065;
double sT_3067 = 0;
double ct2_3068 = 0;
double st2_3069 = 0;
Tup d_3070 = default;
Tup tg_3071 = default;
V pr_3072 = default;
sT_3067 = FdLibm.Sin(ToNum(GetC(q_3066, "th", ref _ic1074[1445])));
ct2_3068 = FdLibm.Cos(ToNum(GetC(q_3066, "t", ref _ic1074[1446])));
st2_3069 = FdLibm.Sin(ToNum(GetC(q_3066, "t", ref _ic1074[1447])));
d_3070 = CallT(rot_3049, V.Undef, Arr(((V)((sT_3067 * ct2_3068))), ((V)((sT_3067 * st2_3069))), ((V)((-FdLibm.Cos(ToNum(GetC(q_3066, "th", ref _ic1074[1448]))))))));
tg_3071 = CallT(rot_3049, V.Undef, (Truthy(GetC(q_3066, "th", ref _ic1074[1449])) ? Arr(((V)((-st2_3069))), ((V)(ct2_3068)), ((V)(0D))) : Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))));
pr_3072 = FnTup((V _arrowThis3081, int _argc3073, V rr_3079, V ww_3080, V _a3077, V _a3078, V[] _rest3074) => {
return CallT(headT_1034, V.Undef, Add(Add(cx0_3043, ((V)((ToNum(d_3070.Get(0)) * ToNum(rr_3079))))), ((V)((ToNum(tg_3071.Get(0)) * ToNum(ww_3080))))), Add(Add(cy0_3044, ((V)((ToNum(d_3070.Get(1)) * ToNum(rr_3079))))), ((V)((ToNum(tg_3071.Get(1)) * ToNum(ww_3080))))));
}, 2, "", true);
PushC(tris_3046, ref _mc1306[217], Arr(d_3070.Get(2), Call(pr_3072, V.Undef, ((V)((ToNum(GetC(K_3042, "rb", ref _ic1074[1450])) * 0.9))), GetC(K_3042, "w", ref _ic1074[1451])), Call(pr_3072, V.Undef, ((V)((ToNum(GetC(K_3042, "rt", ref _ic1074[1452])) * grow_3045))), ((V)(0D))), Call(pr_3072, V.Undef, ((V)((ToNum(GetC(K_3042, "rb", ref _ic1074[1453])) * 0.9))), ((V)((-ToNum(GetC(K_3042, "w", ref _ic1074[1454]))))))));
}
}
InvokeC(tris_3046, "sort", ref _mc1306[218], Fn((V _arrowThis3090, int _argc3082, V a_3088, V b_3089, V _a3086, V _a3087, V[] _rest3083) => {
return ((V)((ToNum(GetI(a_3088, 0)) - ToNum(GetI(b_3089, 0)))));
}, 2, "", true));
pth_3050 = Fn((V _arrowThis3098, int _argc3091, V L_3097, V _a3094, V _a3095, V _a3096, V[] _rest3092) => {
MC[] _mc3115 = _mc;
return InvokeC(InvokeC(L_3097, "map", ref _mc3115[219], Fn((V _arrowThis3114, int _argc3099, V _a3101, V _a3102, V _a3103, V _a3104, V[] _rest3100) => {
V z_3107 = default;
V a_3109 = default;
V b_3111 = default;
V c_3113 = default;
{ V _t3105 = ListOf(_a3101);
{ V _t3106 = GetIdx(_t3105, 0D);
z_3107 = _t3106; }
{ V _t3108 = GetIdx(_t3105, 1D);
a_3109 = _t3108; }
{ V _t3110 = GetIdx(_t3105, 2D);
b_3111 = _t3110; }
{ V _t3112 = GetIdx(_t3105, 3D);
c_3113 = _t3112; }
}
return ((V)(JsStrBuf.Begin().S("M").N(H408(ToNum(GetI(a_3109, 0)))).S(" ").N(H408(ToNum(GetI(a_3109, 1)))).S(" L").N(H408(ToNum(GetI(b_3111, 0)))).S(" ").N(H408(ToNum(GetI(b_3111, 1)))).S(" L").N(H408(ToNum(GetI(c_3113, 0)))).S(" ").N(H408(ToNum(GetI(c_3113, 1)))).S("Z").End()));
}, 1, "", true)), "join", ref _mc3115[220], ((V)(" ")));
}, 1, "", true);
Call(set_1050, V.Undef, GetC(E_993, "mane", ref _ic1074[1455]), ((V)("d")), Call(pth_3050, V.Undef, InvokeC(tris_3046, "filter", ref _mc1306[221], Fn((V _arrowThis3123, int _argc3116, V t_3122, V _a3119, V _a3120, V _a3121, V[] _rest3117) => {
return (LtN(GetI(t_3122, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
if (Truthy(GetC(E_993, "maneF", ref _ic1074[1456]))) {
Call(set_1050, V.Undef, GetC(E_993, "maneF", ref _ic1074[1457]), ((V)("d")), Call(pth_3050, V.Undef, InvokeC(tris_3046, "filter", ref _mc1306[222], Fn((V _arrowThis3131, int _argc3124, V t_3130, V _a3127, V _a3128, V _a3129, V[] _rest3125) => {
return (GeN(GetI(t_3130, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
}
} else {
if (Truthy(GetC(E_993, "mane", ref _ic1074[1458]))) {
double k_3132 = 0;
double rp_3133 = 0;
double tt_3134 = 0;
V HC_3135 = default;
V T_3136 = default;
k_3132 = ((1D + (H404(ToNum(GetC(P_989, "wide", ref _ic1074[1459])), 0D, 1D) * 0.1)) + (Max(0D, sq_1022) * 0.05));
rp_3133 = (0.025 + (H404(ToNum(GetC(P_989, "wide", ref _ic1074[1460])), 0D, 1D) * 0.05));
tt_3134 = (ToNum(now_990) / 260D);
HC_3135 = (GetC(GetC(D_991, "mane", ref _ic1074[1461]), "c", ref _ic1074[1462]) is var _t3137 && Truthy(_t3137) ? _t3137 : Arr(HX_996, HY_997));
T_3136 = (SEqS(GetC(GetC(D_991, "mane", ref _ic1074[1463]), "mode", ref _ic1074[1464]), "body") ? glob_1028 : headT_1034);
Call(set_1050, V.Undef, GetC(E_993, "mane", ref _ic1074[1465]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "mane", ref _ic1074[1466]), FnTup((V _arrowThis3146, int _argc3138, V x_3144, V y_3145, V _a3142, V _a3143, V[] _rest3139) => {
IC[] _ic3151 = _ic;
double dx_3147 = 0;
double dy_3148 = 0;
double th_3149 = 0;
double m_3150 = 0;
dx_3147 = (ToNum(x_3144) - ToNum(GetI(HC_3135, 0)));
dy_3148 = (ToNum(y_3145) - ToNum(GetI(HC_3135, 1)));
th_3149 = FdLibm.Atan2(dy_3148, dx_3147);
m_3150 = (k_3132 * (1D + ((rp_3133 * H404(ToNum(GetC(P_989, "wide", ref _ic3151[1467])), 0D, 1D)) * FdLibm.Sin((th_3149 * 7D)))));
return CallT(T_3136, V.Undef, Add(GetI(HC_3135, 0), ((V)((dx_3147 * m_3150)))), Add(GetI(HC_3135, 1), ((V)((dy_3148 * m_3150)))));
return default;
}, 2, "", true)));
}
}
}
}
InvokeC((GetC(E_993, "hx", ref _ic1074[1469]) is var _t3162 && Truthy(_t3162) ? _t3162 : Arr()), "forEach", ref _mc1306[223], Fn((V _arrowThis3160, int _argc3152, V el_3158, V i_3159, V _a3156, V _a3157, V[] _rest3153) => {
IC[] _ic3161 = _ic;
return Call(set_1050, V.Undef, el_3158, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_992, "hx", ref _ic3161[1468]), i_3159), wrapF_1040));
}, 2, "", true));
if (Truthy(GetLen(GetC(E_993, "crown", ref _ic1074[1470])))) {
double ang_3163 = 0;
V bx_3164 = default;
V by_3165 = default;
double c_3166 = 0;
double sn_3167 = 0;
ang_3163 = (((((ToNum(GetC(P_989, "earR", ref _ic1074[1471])) - ToNum(GetC(P_989, "earL", ref _ic1074[1472]))) * 0.25) - (ToNum((GetC(I_988, "ed", ref _ic1074[1473]) is var _t3168 && Truthy(_t3168) ? _t3168 : ((V)(0D)))) * 2.5)) + (ToNum(GetC(P_989, "htilt", ref _ic1074[1474])) * 0.3)) * D2R_11);
{ V _t3169 = GetC(D_991, "crownBase", ref _ic1074[1475]);
{ V _t3170 = ListOf(_t3169);
{ V _t3171 = GetIdx(_t3170, 0D);
bx_3164 = _t3171; }
{ V _t3172 = GetIdx(_t3170, 1D);
by_3165 = _t3172; }
} }
c_3166 = FdLibm.Cos(ang_3163);
sn_3167 = FdLibm.Sin(ang_3163);
InvokeC(GetC(E_993, "crown", ref _ic1074[1480]), "forEach", ref _mc1306[224], Fn((V _arrowThis3181, int _argc3173, V el_3179, V i_3180, V _a3177, V _a3178, V[] _rest3174) => {
IC[] _ic3182 = _ic;
return Call(set_1050, V.Undef, el_3179, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_992, "crown", ref _ic3182[1476]), i_3180), FnTup((V _arrowThis3191, int _argc3183, V x_3189, V y_3190, V _a3187, V _a3188, V[] _rest3184) => {
IC[] _ic3194 = _ic;
double vx_3192 = 0;
double vy_3193 = 0;
vx_3192 = (ToNum(x_3189) - ToNum(bx_3164));
vy_3193 = (ToNum(y_3190) - ToNum(by_3165));
return CallT(sph_1036, V.Undef, ((V)((ToNum(Add(bx_3164, ((V)((vx_3192 * c_3166))))) - (vy_3193 * sn_3167)))), Add(Add(Add(Add(by_3165, ((V)((vx_3192 * sn_3167)))), ((V)((vy_3193 * c_3166)))), ((V)((Min(0D, sq_1022) * 2D)))), (GetC(D_991, "crownDy", ref _ic3194[1477]) is var _t3195 && Truthy(_t3195) ? _t3195 : ((V)(0D)))), (!GetC(D_991, "crownZ", ref _ic3194[1479]).IsNullish ? GetC(D_991, "crownZ", ref _ic3194[1478]) : ((V)((-3D)))));
return default;
}, 2, "", true)));
}, 2, "", true));
}
if (Truthy(GetLen(GetC(E_993, "pup", ref _ic1074[1481])))) {
V pcx_3196 = default;
V pcy_3197 = default;
V pr_3198 = default;
V BX_3199 = default;
V BY_3200 = default;
V BW_3201 = default;
V BH_3202 = default;
double t_3203 = 0;
double pdt_3204 = 0;
double pj_3205 = 0;
double fb_3206 = 0;
double td_3207 = 0;
double tl_3208 = 0;
double ca_3209 = 0;
double sa_3210 = 0;
double sq_3211 = 0;
double bl_3212 = 0;
{ V _t3213 = (GetC(D_991, "pupC", ref _ic1074[1482]) is var _t3214 && Truthy(_t3214) ? _t3214 : Arr(((V)(50D)), ((V)(71D)), ((V)(11D))));
{ V _t3215 = ListOf(_t3213);
{ V _t3216 = GetIdx(_t3215, 0D);
pcx_3196 = _t3216; }
{ V _t3217 = GetIdx(_t3215, 1D);
pcy_3197 = _t3217; }
{ V _t3218 = GetIdx(_t3215, 2D);
pr_3198 = _t3218; }
} }
{ V _t3219 = GetC(D_991, "body", ref _ic1074[1483]);
{ V _t3220 = ListOf(_t3219);
{ V _t3221 = GetIdx(_t3220, 0D);
BX_3199 = _t3221; }
{ V _t3222 = GetIdx(_t3220, 1D);
BY_3200 = _t3222; }
{ V _t3223 = GetIdx(_t3220, 2D);
BW_3201 = _t3223; }
{ V _t3224 = GetIdx(_t3220, 3D);
BH_3202 = _t3224; }
} }
t_3203 = (ToNum(now_990) / 1000D);
pdt_3204 = (Truthy(GetC(I_988, "pjT", ref _ic1074[1485])) ? Min(0.05, ((ToNum(now_990) - ToNum(GetC(I_988, "pjT", ref _ic1074[1484]))) / 1000D)) : 0.016);
SetC(I_988, "pjT", now_990, ref _ic1074[1486]);
SetC(I_988, "pj", Add((GetC(I_988, "pj", ref _ic1074[1487]) is var _t3225 && Truthy(_t3225) ? _t3225 : ((V)(0D))), ((V)((((Truthy(InvokeC(NewRegExp(RX4, "dance", ""), "test", ref _mc1306[225], GetC(GetC(I_988, "cur", ref _ic1074[1488]), "name", ref _ic1074[1489]))) ? 1D : 0D) - ToNum((GetC(I_988, "pj", ref _ic1074[1490]) is var _t3226 && Truthy(_t3226) ? _t3226 : ((V)(0D))))) * Min(1D, (pdt_3204 * 5D)))))), ref _ic1074[1491]);
pj_3205 = H402(ToNum(GetC(I_988, "pj", ref _ic1074[1492])));
fb_3206 = (ToNum(Add(pcy_3197, pr_3198)) - 1D);
td_3207 = ((((FdLibm.Sin((t_3203 * 1.3)) * 6D) * (1D - pj_3205)) + ((FdLibm.Sin(((t_3203 * System.Math.PI) * 2D)) * 9D) * pj_3205)) + (H404(ToNum((GetC(I_988, "ed", ref _ic1074[1493]) is var _t3227 && Truthy(_t3227) ? _t3227 : ((V)(0D)))), (-4D), 4D) * 2D));
tl_3208 = (td_3207 * D2R_11);
ca_3209 = FdLibm.Cos(tl_3208);
sa_3210 = FdLibm.Sin(tl_3208);
sq_3211 = ((((FdLibm.Sin((t_3203 * 2.6)) * 0.03) * (1D - pj_3205)) - ((H404(ToNum((GetC(P_989, "sq", ref _ic1074[1494]) is var _t3228 && Truthy(_t3228) ? _t3228 : ((V)(0D)))), (-0.3), 0.3) * 0.7) * pj_3205)) + (H404(ToNum((GetC(I_988, "ld", ref _ic1074[1495]) is var _t3229 && Truthy(_t3229) ? _t3229 : ((V)(0D)))), (-6D), 6D) * 0.008));
bl_3212 = (((ToNum(now_990) % 3400D) < 150D) ? 0.12 : 1D);
InvokeC(GetC(E_993, "pup", ref _ic1074[1526]), "forEach", ref _mc1306[226], Fn((V _arrowThis3238, int _argc3230, V el_3236, V i_3237, V _a3234, V _a3235, V[] _rest3231) => {
IC[] _ic3244 = _ic;
V h_3239 = default;
double ea_3240 = 0;
double ec_3241 = 0;
double es_3242 = 0;
double cs_3243 = 0;
h_3239 = GetK(GetC(D_991, "pup", ref _ic3244[1496]), i_3237);
ea_3240 = (Truthy(GetC(h_3239, "ear", ref _ic3244[1499])) ? ((((-ToNum(GetI(GetC(h_3239, "ear", ref _ic3244[1497]), 2))) * (((5D + ((FdLibm.Sin(((t_3203 * 2.6) - 0.9)) * 5D) * (1D - pj_3205))) + ((System.Math.Abs(FdLibm.Sin((((t_3203 * System.Math.PI) * 2D) - 0.6))) * 16D) * pj_3205)) + (H404(ToNum((GetC(I_988, "ld", ref _ic3244[1498]) is var _t3245 && Truthy(_t3245) ? _t3245 : ((V)(0D)))), (-6D), 6D) * 1.2))) * D2R_11) - ((td_3207 * 0.5) * D2R_11)) : 0D);
ec_3241 = FdLibm.Cos(ea_3240);
es_3242 = FdLibm.Sin(ea_3240);
cs_3243 = (Truthy(GetC(h_3239, "cheek", ref _ic3244[1500])) ? (1D + (pj_3205 * 0.18)) : 1D);
if (Truthy((((GetC(h_3239, "shine", ref _ic3244[1501]) is var _t3246 && Truthy(_t3246) ? _t3246 : GetC(h_3239, "mouthLine", ref _ic3244[1502])) is var _t3247 && Truthy(_t3247) ? _t3247 : GetC(h_3239, "joy", ref _ic3244[1503])) is var _t3248 && Truthy(_t3248) ? _t3248 : GetC(h_3239, "cheek", ref _ic3244[1504])))) {
Call(set_1050, V.Undef, el_3236, ((V)("opacity")), ((V)(H408((Truthy(GetC(h_3239, "joy", ref _ic3244[1508])) ? pj_3205 : (Truthy(GetC(h_3239, "cheek", ref _ic3244[1507])) ? Min(1D, ToNum(Add((GetC(h_3239, "op", ref _ic3244[1505]) is var _t3249 && Truthy(_t3249) ? _t3249 : ((V)(1D))), ((V)((pj_3205 * 0.4)))))) : (ToNum((GetC(h_3239, "op", ref _ic3244[1506]) is var _t3250 && Truthy(_t3250) ? _t3250 : ((V)(1D)))) * (1D - pj_3205))))))));
}
Call(set_1050, V.Undef, el_3236, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_992, "pup", ref _ic3244[1509]), i_3237), FnTup((V _arrowThis3259, int _argc3251, V x_3257, V y_3258, V _a3255, V _a3256, V[] _rest3252) => {
IC[] _ic3269 = _ic;
double u0_3260 = 0;
double v0_3261 = 0;
double zp_3262 = 0;
double p_3263 = 0;
double q_3264 = 0;
double dx_3265 = 0;
double v_3266 = 0;
double wc_3267 = 0;
double zb_3268 = 0;
if (Truthy(GetC(h_3239, "eye", ref _ic3269[1510]))) {
double dy_3270 = 0;
dy_3270 = (ToNum(y_3258) - ToNum(GetI(GetC(h_3239, "eye", ref _ic3269[1511]), 1)));
y_3258 = ((V)(((ToNum(GetI(GetC(h_3239, "eye", ref _ic3269[1512]), 1)) - (pj_3205 * 0.5)) + (dy_3270 * ((dy_3270 > 0D) ? (bl_3212 * (1D - (1.75 * pj_3205))) : bl_3212)))));
}
if (Truthy(GetC(h_3239, "joy", ref _ic3269[1513]))) {
y_3258 = Add(GetI(GetC(h_3239, "joy", ref _ic3269[1514]), 1), ((V)(((ToNum(y_3258) - ToNum(GetI(GetC(h_3239, "joy", ref _ic3269[1515]), 1))) * Max(0.05, pj_3205)))));
}
if (Truthy(GetC(h_3239, "cheek", ref _ic3269[1516]))) {
x_3257 = Add(GetI(GetC(h_3239, "cheek", ref _ic3269[1517]), 0), ((V)(((ToNum(x_3257) - ToNum(GetI(GetC(h_3239, "cheek", ref _ic3269[1518]), 0))) * cs_3243))));
y_3258 = Add(GetI(GetC(h_3239, "cheek", ref _ic3269[1519]), 1), ((V)(((ToNum(y_3258) - ToNum(GetI(GetC(h_3239, "cheek", ref _ic3269[1520]), 1))) * cs_3243))));
}
if (Truthy(GetC(h_3239, "ear", ref _ic3269[1521]))) {
double p_3271 = 0;
double q_3272 = 0;
p_3271 = (ToNum(x_3257) - ToNum(GetI(GetC(h_3239, "ear", ref _ic3269[1522]), 0)));
q_3272 = (ToNum(y_3258) - ToNum(GetI(GetC(h_3239, "ear", ref _ic3269[1523]), 1)));
x_3257 = ((V)((ToNum(Add(GetI(GetC(h_3239, "ear", ref _ic3269[1524]), 0), ((V)((p_3271 * ec_3241))))) - (q_3272 * es_3242))));
y_3258 = Add(Add(GetI(GetC(h_3239, "ear", ref _ic3269[1525]), 1), ((V)((p_3271 * es_3242)))), ((V)((q_3272 * ec_3241))));
}
u0_3260 = (ToNum(x_3257) - ToNum(pcx_3196));
v0_3261 = (ToNum(y_3258) - ToNum(pcy_3197));
zp_3262 = ((System.Math.Sqrt(Max(0D, (1D - (((u0_3260 * u0_3260) + (v0_3261 * v0_3261)) / (ToNum(pr_3198) * ToNum(pr_3198)))))) * ToNum(pr_3198)) * 0.5);
x_3257 = Add(pcx_3196, ((V)((u0_3260 * (1D - (sq_3211 * 0.5))))));
y_3258 = ((V)((fb_3206 + ((ToNum(y_3258) - fb_3206) * (1D + sq_3211)))));
p_3263 = (ToNum(x_3257) - ToNum(pcx_3196));
q_3264 = (ToNum(y_3258) - fb_3206);
x_3257 = ((V)((ToNum(Add(pcx_3196, ((V)((p_3263 * ca_3209))))) - (q_3264 * sa_3210))));
y_3258 = ((V)(((fb_3206 + (p_3263 * sa_3210)) + (q_3264 * ca_3209))));
dx_3265 = (ToNum(x_3257) - ToNum(BX_3199));
v_3266 = H404(((ToNum(y_3258) - ToNum(BY_3200)) / ToNum(BH_3202)), (-1D), 1D);
wc_3267 = (ToNum(BW_3201) * System.Math.Sqrt((1D - ((v_3266 * v_3266) * 0.36))));
zb_3268 = System.Math.Sqrt(Max(0D, ((wc_3267 * wc_3267) - (dx_3265 * dx_3265))));
return CallT(glob_1028, V.Undef, Add(Add(BX_3199, ((V)((dx_3265 * cyb_1011)))), ((V)(((zb_3268 + zp_3262) * syb_1012)))), y_3258);
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
Call(set_1050, V.Undef, GetC(GetC(I_988, "pg", ref _ic1074[1527]), "pup", ref _ic1074[1528]), ((V)("opacity")), ((V)(H408(H402(((cyb_1011 + 0.15) / 0.35))))));
}
if (Truthy(GetC(E_993, "cr", ref _ic1074[1529]))) {
V C_3273 = default;
V Q_3274 = default;
double N_3275 = 0;
V W_3276 = default;
V ty_3277 = default;
V keys2_3278 = default;
V RB_3279 = default;
V rS_3280 = default;
V pt_3281 = default;
V dep_3282 = default;
V P2_3283 = default;
V hx_3284 = default;
V cD_3285 = default;
V cB_3286 = default;
V cL_3287 = default;
V mix_3288 = default;
V vis_3289 = default;
double k0_3290 = 0;
V run_3291 = default;
V line_3292 = default;
Call(set_1050, V.Undef, GetI(GetC(GetC(E_993, "cr", ref _ic1074[1530]), "mk", ref _ic1074[1531]), 0), ((V)("d")), InvokeC(GetC(E_993, "body", ref _ic1074[1532]), "getAttribute", ref _mc1306[227], ((V)("d"))));
Call(set_1050, V.Undef, GetI(GetC(GetC(E_993, "cr", ref _ic1074[1533]), "mk", ref _ic1074[1534]), 1), ((V)("d")), skD_1053);
C_3273 = GetC(GetC(D_991, "collar", ref _ic1074[1535]), "ring", ref _ic1074[1536]);
Q_3274 = GetC(E_993, "cr", ref _ic1074[1537]);
N_3275 = 48D;
W_3276 = GetC(C_3273, "w", ref _ic1074[1538]);
ty_3277 = Fn((V _arrowThis3300, int _argc3293, V t_3299, V _a3296, V _a3297, V _a3298, V[] _rest3294) => {
IC[] _ic3302 = _ic;
double c_3301 = 0;
c_3301 = FdLibm.Cos(ToNum(t_3299));
return Add(GetC(C_3273, "ys", ref _ic3302[1539]), ((V)(((ToNum(((c_3301 >= 0D) ? GetC(C_3273, "af", ref _ic3302[1540]) : GetC(C_3273, "ab", ref _ic3302[1541]))) * c_3301) * c_3301))));
return default;
}, 1, "", true);
keys2_3278 = keys_1056;
SetC(keys2_3278, "collar", ((V)(1.5)), ref _ic1074[1542]);
RB_3279 = GetC(D_991, "body", ref _ic1074[1543]);
rS_3280 = Fn((V _arrowThis3310, int _argc3303, V y_3309, V _a3306, V _a3307, V _a3308, V[] _rest3304) => {
IC[] _ic3313 = _ic;
double a_3311 = 0;
double b_3312 = 0;
a_3311 = ((ToNum(y_3309) - ToNum(HY_997)) / ToNum(SRY_1001));
b_3312 = ((ToNum(y_3309) - ToNum(GetI(RB_3279, 1))) / ToNum(GetI(RB_3279, 3)));
return Add(((V)(Max((((a_3311 * a_3311) < 1D) ? (ToNum(SR_999) * System.Math.Sqrt((1D - (a_3311 * a_3311)))) : 0D), (((b_3312 * b_3312) < 1D) ? (ToNum(GetI(RB_3279, 2)) * System.Math.Sqrt((1D - (b_3312 * b_3312)))) : 0D)))), (GetC(C_3273, "pad", ref _ic3313[1544]) is var _t3314 && Truthy(_t3314) ? _t3314 : ((V)(0.25))));
return default;
}, 1, "", true);
pt_3281 = FnTup((V _arrowThis3323, int _argc3315, V t_3321, V dy_3322, V _a3319, V _a3320, V[] _rest3316) => {
V y_3324 = default;
V r_3325 = default;
y_3324 = Add(Call(ty_3277, V.Undef, t_3321), dy_3322);
r_3325 = Call(rS_3280, V.Undef, y_3324);
return CallT(byw_1048, V.Undef, ((V)((50D + (ToNum(r_3325) * FdLibm.Sin(ToNum(t_3321)))))), y_3324, ((V)((ToNum(r_3325) * FdLibm.Cos(ToNum(t_3321))))));
return default;
}, 2, "", true);
dep_3282 = Fn((V _arrowThis3333, int _argc3326, V t_3332, V _a3329, V _a3330, V _a3331, V[] _rest3327) => {
IC[] _ic3334 = _ic;
return ((V)(((((-ToNum(GetC(C_3273, "rx", ref _ic3334[1545]))) * FdLibm.Sin(ToNum(t_3332))) * syb_1012) + ((ToNum(GetC(C_3273, "rz", ref _ic3334[1546])) * FdLibm.Cos(ToNum(t_3332))) * cyb_1011))));
}, 1, "", true);
P2_3283 = Fn((V _arrowThis3342, int _argc3335, V q_3341, V _a3338, V _a3339, V _a3340, V[] _rest3336) => {
return ((V)(JsStrBuf.Begin().N(H408(ToNum(GetI(q_3341, 0)))).S(" ").N(H408(ToNum(GetI(q_3341, 1)))).End()));
}, 1, "", true);
hx_3284 = FnTup((V _arrowThis3350, int _argc3343, V c_3349, V _a3346, V _a3347, V _a3348, V[] _rest3344) => {
MC[] _mc3351 = _mc;
return new Tup(((V)(ParseInt(InvokeC(c_3349, "slice", ref _mc3351[228], ((V)(1D)), ((V)(3D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3349, "slice", ref _mc3351[229], ((V)(3D)), ((V)(5D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3349, "slice", ref _mc3351[230], ((V)(5D)), ((V)(7D))), ((V)(16D))))));
}, 1, "", true);
cD_3285 = Call(hx_3284, V.Undef, GetC(C_3273, "dark", ref _ic1074[1547]));
cB_3286 = Call(hx_3284, V.Undef, GetC(GetC(D_991, "collar", ref _ic1074[1548]), "fill", ref _ic1074[1549]));
cL_3287 = Call(hx_3284, V.Undef, GetC(C_3273, "light", ref _ic1074[1550]));
mix_3288 = Fn((V _arrowThis3361, int _argc3352, V a_3358, V b_3359, V f_3360, V _a3357, V[] _rest3353) => {
MC[] _mc3371 = _mc;
return InvokeC(a_3358, "map", ref _mc3371[231], Fn((V _arrowThis3370, int _argc3362, V v_3368, V i_3369, V _a3366, V _a3367, V[] _rest3363) => {
return ((V)(Round(ToNum(Add(v_3368, ((V)(((ToNum(GetK(b_3359, i_3369)) - ToNum(v_3368)) * ToNum(f_3360)))))))));
}, 2, "", true));
}, 3, "", true);
vis_3289 = Arr();
{
double i_3372 = 0;
i_3372 = 0D;
while (true) {
if (!((i_3372 < N_3275))) break;
double t0_3374 = 0;
double t1_3375 = 0;
double tm_3376 = 0;
V seg_3377 = default;
double nx_3378 = 0;
double nz_3379 = 0;
double lam_3380 = 0;
V col_3381 = default;
V cs_3382 = default;
t0_3374 = ((i_3372 / N_3275) * TAU_12);
t1_3375 = (((i_3372 + 1D) / N_3275) * TAU_12);
tm_3376 = ((t0_3374 + t1_3375) / 2D);
seg_3377 = GetIdx(GetC(Q_3274, "segs", ref _ic1074[1551]), i_3372);
if (LeN(Call(dep_3282, V.Undef, ((V)(tm_3376))), 0D)) {
InvokeC(seg_3377, "setAttribute", ref _mc1306[232], ((V)("d")), ((V)("")));
goto _cont3373;
}
PushC(vis_3289, ref _mc1306[233], ((V)(i_3372)));
nx_3378 = ((FdLibm.Sin(tm_3376) * cyb_1011) + (FdLibm.Cos(tm_3376) * syb_1012));
nz_3379 = (((-FdLibm.Sin(tm_3376)) * syb_1012) + (FdLibm.Cos(tm_3376) * cyb_1011));
lam_3380 = H404(((((-0.42) * nx_3378) + (0.9 * nz_3379)) / 0.993), 0D, 1D);
col_3381 = ((lam_3380 < 0.6) ? Call(mix_3288, V.Undef, cD_3285, cB_3286, ((V)((lam_3380 / 0.6)))) : Call(mix_3288, V.Undef, cB_3286, cL_3287, ((V)((((lam_3380 - 0.6) / 0.4) * 0.45)))));
cs_3382 = ((V)(JsStrBuf.Begin().S("rgb(").V(InvokeC(col_3381, "join", ref _mc1306[234], ((V)(",")))).S(")").End()));
Call(set_1050, V.Undef, seg_3377, ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3281, V.Undef, ((V)(t0_3374)), ((V)(0D))), Call(pt_3281, V.Undef, ((V)(t1_3375)), ((V)(0D))), Call(pt_3281, V.Undef, ((V)(t1_3375)), W_3276), Call(pt_3281, V.Undef, ((V)(t0_3374)), W_3276)), "map", ref _mc1306[235], P2_3283), "join", ref _mc1306[236], ((V)("L")))).S("Z").End())));
Call(set_1050, V.Undef, seg_3377, ((V)("fill")), cs_3382);
Call(set_1050, V.Undef, seg_3377, ((V)("stroke")), cs_3382);
_cont3373: ;
i_3372++;
}
}
k0_3290 = 0D;
{
double j_3383 = 0;
j_3383 = 0D;
while (true) {
if (!(Lt(((V)(j_3383)), GetLen(vis_3289)))) break;
if (!SEqN(GetIdx(vis_3289, ((ToNum(Add(((V)(j_3383)), GetLen(vis_3289))) - 1D) % ToNum(GetLen(vis_3289)))), ((ToNum(Add(GetIdx(vis_3289, j_3383), ((V)(N_3275)))) - 1D) % N_3275))) {
k0_3290 = j_3383;
break;
}
j_3383++;
}
}
run_3291 = InvokeC(InvokeC(vis_3289, "slice", ref _mc1306[238], ((V)(k0_3290))), "concat", ref _mc1306[239], InvokeC(vis_3289, "slice", ref _mc1306[237], ((V)(0D)), ((V)(k0_3290))));
line_3292 = Fn((V _arrowThis3392, int _argc3385, V dy_3391, V _a3388, V _a3389, V _a3390, V[] _rest3386) => {
MC[] _mc3401 = _mc;
return ((V)((Truthy(GetLen(run_3291)) ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(run_3291, "map", ref _mc3401[240], Fn((V _arrowThis3400, int _argc3393, V i_3399, V _a3396, V _a3397, V _a3398, V[] _rest3394) => {
return Call(P2_3283, V.Undef, Call(pt_3281, V.Undef, ((V)(((ToNum(i_3399) / N_3275) * TAU_12))), dy_3391));
}, 1, "", true)), "concat", ref _mc3401[241], Arr(Call(P2_3283, V.Undef, Call(pt_3281, V.Undef, ((V)(((ToNum(Add(GetIdx(run_3291, (ToNum(GetLen(run_3291)) - 1D)), ((V)(1D)))) / N_3275) * TAU_12))), dy_3391)))), "join", ref _mc3401[242], ((V)("L")))).End() : "")));
}, 1, "", true);
Call(set_1050, V.Undef, GetC(Q_3274, "sh", ref _ic1074[1552]), ((V)("d")), Call(line_3292, V.Undef, Add(W_3276, ((V)(0.7)))));
Call(set_1050, V.Undef, GetC(Q_3274, "hl", ref _ic1074[1553]), ((V)("d")), Call(line_3292, V.Undef, ((V)(0.45))));
Call(set_1050, V.Undef, GetC(Q_3274, "lo", ref _ic1074[1554]), ((V)("d")), Call(line_3292, V.Undef, ((V)((ToNum(W_3276) - 0.35)))));
Call(set_1050, V.Undef, GetC(Q_3274, "st", ref _ic1074[1555]), ((V)("d")), Call(line_3292, V.Undef, ((V)((ToNum(W_3276) * 0.5)))));
{
V db_3402 = default;
double o_3403 = 0;
double d1_3404 = 0;
double d2_3405 = 0;
V Bq_3406 = default;
db_3402 = Call(dep_3282, V.Undef, ((V)(System.Math.PI)));
o_3403 = H402(((ToNum(db_3402) - 5D) / 5D));
d1_3404 = (2.4 / ToNum(GetC(C_3273, "rz", ref _ic1074[1556])));
d2_3405 = (1.25 / ToNum(GetC(C_3273, "rz", ref _ic1074[1557])));
Bq_3406 = Fn((V _arrowThis3416, int _argc3407, V a_3413, V y0_3414, V y1_3415, V _a3412, V[] _rest3408) => {
MC[] _mc3417 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3281, V.Undef, ((V)((System.Math.PI - ToNum(a_3413)))), y0_3414), Call(pt_3281, V.Undef, Add(((V)(System.Math.PI)), a_3413), y0_3414), Call(pt_3281, V.Undef, Add(((V)(System.Math.PI)), a_3413), y1_3415), Call(pt_3281, V.Undef, ((V)((System.Math.PI - ToNum(a_3413)))), y1_3415)), "map", ref _mc3417[243], P2_3283), "join", ref _mc3417[244], ((V)("L")))).S("Z").End()));
}, 3, "", true);
if ((o_3403 > 0.01)) {
Call(set_1050, V.Undef, GetC(Q_3274, "bk", ref _ic1074[1558]), ((V)("d")), Call(Bq_3406, V.Undef, ((V)(d1_3404)), ((V)((-0.9))), Add(W_3276, ((V)(0.9)))));
Call(set_1050, V.Undef, GetC(Q_3274, "bki", ref _ic1074[1559]), ((V)("d")), Call(Bq_3406, V.Undef, ((V)(d2_3405)), ((V)(0.25)), ((V)((ToNum(W_3276) - 0.25)))));
Call(set_1050, V.Undef, GetC(Q_3274, "bkp", ref _ic1074[1560]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(P2_3283, V.Undef, Call(pt_3281, V.Undef, ((V)((System.Math.PI - d2_3405))), ((V)((ToNum(W_3276) / 2D)))))).S("L").V(Call(P2_3283, V.Undef, Call(pt_3281, V.Undef, ((V)((System.Math.PI + (d1_3404 * 0.15)))), ((V)((ToNum(W_3276) / 2D)))))).End())));
} else {
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1306[245], Fn((V _arrowThis3425, int _argc3418, V k_3424, V _a3421, V _a3422, V _a3423, V[] _rest3419) => {
return Call(set_1050, V.Undef, GetK(Q_3274, k_3424), ((V)("d")), ((V)("")));
}, 1, "", true));
}
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1306[246], Fn((V _arrowThis3433, int _argc3426, V k_3432, V _a3429, V _a3430, V _a3431, V[] _rest3427) => {
return Call(set_1050, V.Undef, GetK(Q_3274, k_3432), ((V)("opacity")), ((V)(H408(o_3403))));
}, 1, "", true));
}
{
V T_3434 = default;
Tup A_3435 = default;
V df_3436 = default;
double o_3437 = 0;
V G2_3438 = default;
double dt_3439 = 0;
double vx_3440 = 0;
double vy_3441 = 0;
double ax_3442 = 0;
double ay_3443 = 0;
V Lh_3444 = default;
double g_3445 = 0;
V a_3446 = default;
Tup rc_3447 = default;
V tc_3448 = default;
double fx_3449 = 0;
V rot_3450 = default;
T_3434 = GetC(D_991, "tag", ref _ic1074[1561]);
A_3435 = CallT(pt_3281, V.Undef, ((V)(0D)), Add(W_3276, ((V)(0.2))));
df_3436 = Call(dep_3282, V.Undef, ((V)(0D)));
o_3437 = H402(((cyb_1011 + 0.06) / 0.16));
G2_3438 = (GetC(I_988, "tgp", ref _ic1074[1562]) is var _t3451 && Truthy(_t3451) ? _t3451 : SetC(I_988, "tgp", Lit(ref _sh[22], _ln[22], ((V)(0D)), ((V)(0D)), A_3435.Get(0), A_3435.Get(1), ((V)(0D)), ((V)(0D)), now_990), ref _ic1074[1563]));
dt_3439 = H404(((ToNum(now_990) - ToNum(GetC(G2_3438, "t", ref _ic1074[1564]))) / 1000D), 0.001, 0.05);
vx_3440 = ((ToNum(A_3435.Get(0)) - ToNum(GetC(G2_3438, "x", ref _ic1074[1565]))) / dt_3439);
vy_3441 = ((ToNum(A_3435.Get(1)) - ToNum(GetC(G2_3438, "y", ref _ic1074[1566]))) / dt_3439);
ax_3442 = H404(((vx_3440 - ToNum(GetC(G2_3438, "vx", ref _ic1074[1567]))) / dt_3439), (-4000D), 4000D);
ay_3443 = H404(((vy_3441 - ToNum(GetC(G2_3438, "vy", ref _ic1074[1568]))) / dt_3439), (-4000D), 4000D);
Lh_3444 = Add(GetC(T_3434, "r", ref _ic1074[1569]), ((V)(1.7)));
g_3445 = 700D;
OpSetC(G2_3438, "v", 0, ((V)(((((((-(g_3445 - ay_3443)) / ToNum(Lh_3444)) * FdLibm.Sin(ToNum(GetC(G2_3438, "a", ref _ic1074[1570])))) - ((ax_3442 / ToNum(Lh_3444)) * FdLibm.Cos(ToNum(GetC(G2_3438, "a", ref _ic1074[1571]))))) - (3.2 * ToNum(GetC(G2_3438, "v", ref _ic1074[1572])))) * dt_3439))), ref _ic1074[1573]);
SetC(G2_3438, "a", ((V)(H404(ToNum(Add(GetC(G2_3438, "a", ref _ic1074[1574]), ((V)((ToNum(GetC(G2_3438, "v", ref _ic1074[1575])) * dt_3439))))), (-0.95), 0.95))), ref _ic1074[1576]);
SetC(G2_3438, "x", A_3435.Get(0), ref _ic1074[1577]);
SetC(G2_3438, "y", A_3435.Get(1), ref _ic1074[1578]);
SetC(G2_3438, "vx", ((V)(vx_3440)), ref _ic1074[1579]);
SetC(G2_3438, "vy", ((V)(vy_3441)), ref _ic1074[1580]);
SetC(G2_3438, "t", now_990, ref _ic1074[1581]);
a_3446 = Add(GetC(G2_3438, "a", ref _ic1074[1582]), ((V)((FdLibm.Sin((ToNum(now_990) / 900D)) * 0.035))));
rc_3447 = new Tup(Add(A_3435.Get(0), ((V)((FdLibm.Sin(ToNum(a_3446)) * 1.1)))), Add(A_3435.Get(1), ((V)((FdLibm.Cos(ToNum(a_3446)) * 1.1)))));
tc_3448 = Arr(Add(A_3435.Get(0), ((V)((FdLibm.Sin(ToNum(a_3446)) * ToNum(Lh_3444))))), Add(A_3435.Get(1), ((V)((FdLibm.Cos(ToNum(a_3446)) * ToNum(Lh_3444))))));
fx_3449 = (0.22 + (0.78 * System.Math.Abs(cyb_1011)));
rot_3450 = ((V)(JsStrBuf.Begin().S("rotate(").N(H408(((-ToNum(a_3446)) / D2R_11))).S(" ").V(InvokeC(Call(P2_3283, V.Undef, tc_3448), "replace", ref _mc1306[247], ((V)(" ")), ((V)(" ")))).S(")").End()));
Call(set_1050, V.Undef, GetC(Q_3274, "rg", ref _ic1074[1583]), ((V)("cx")), ((V)(H408(ToNum(rc_3447.Get(0))))));
Call(set_1050, V.Undef, GetC(Q_3274, "rg", ref _ic1074[1584]), ((V)("cy")), ((V)(H408(ToNum(rc_3447.Get(1))))));
Call(set_1050, V.Undef, GetC(Q_3274, "rg", ref _ic1074[1585]), ((V)("rx")), ((V)(H408((1.05 * fx_3449)))));
Call(set_1050, V.Undef, GetC(Q_3274, "rg", ref _ic1074[1586]), ((V)("ry")), ((V)(1.05)));
InvokeC(Arr(Arr(GetC(Q_3274, "tg", ref _ic1074[1589]), ((V)(1D))), Arr(GetC(Q_3274, "ti", ref _ic1074[1590]), ((V)(0.62)))), "forEach", ref _mc1306[248], Fn((V _arrowThis3463, int _argc3452, V _a3454, V _a3455, V _a3456, V _a3457, V[] _rest3453) => {
IC[] _ic3464 = _ic;
V e_3460 = default;
V k_3462 = default;
{ V _t3458 = ListOf(_a3454);
{ V _t3459 = GetIdx(_t3458, 0D);
e_3460 = _t3459; }
{ V _t3461 = GetIdx(_t3458, 1D);
k_3462 = _t3461; }
}
Call(set_1050, V.Undef, e_3460, ((V)("cx")), ((V)(H408(ToNum(GetI(tc_3448, 0))))));
Call(set_1050, V.Undef, e_3460, ((V)("cy")), ((V)(H408(ToNum(GetI(tc_3448, 1))))));
Call(set_1050, V.Undef, e_3460, ((V)("rx")), ((V)(H408(((ToNum(GetC(T_3434, "r", ref _ic3464[1587])) * ToNum(k_3462)) * fx_3449)))));
Call(set_1050, V.Undef, e_3460, ((V)("ry")), ((V)(H408((ToNum(GetC(T_3434, "r", ref _ic3464[1588])) * ToNum(k_3462))))));
Call(set_1050, V.Undef, e_3460, ((V)("transform")), rot_3450);
return default;
}, 1, "", true));
Call(set_1050, V.Undef, GetC(Q_3274, "gl", ref _ic1074[1591]), ((V)("cx")), ((V)(H408((ToNum(GetI(tc_3448, 0)) - ((ToNum(GetC(T_3434, "r", ref _ic1074[1592])) * 0.38) * fx_3449))))));
Call(set_1050, V.Undef, GetC(Q_3274, "gl", ref _ic1074[1593]), ((V)("cy")), ((V)(H408((ToNum(GetI(tc_3448, 1)) - (ToNum(GetC(T_3434, "r", ref _ic1074[1594])) * 0.42))))));
Call(set_1050, V.Undef, GetC(Q_3274, "gl", ref _ic1074[1595]), ((V)("rx")), ((V)(H408(((ToNum(GetC(T_3434, "r", ref _ic1074[1596])) * 0.3) * fx_3449)))));
Call(set_1050, V.Undef, GetC(Q_3274, "gl", ref _ic1074[1597]), ((V)("ry")), ((V)(H408((ToNum(GetC(T_3434, "r", ref _ic1074[1598])) * 0.2)))));
Call(set_1050, V.Undef, GetC(Q_3274, "gl", ref _ic1074[1599]), ((V)("transform")), rot_3450);
InvokeC(Arr(GetC(Q_3274, "rg", ref _ic1074[1600]), GetC(Q_3274, "tg", ref _ic1074[1601]), GetC(Q_3274, "ti", ref _ic1074[1602])), "forEach", ref _mc1306[249], Fn((V _arrowThis3472, int _argc3465, V e_3471, V _a3468, V _a3469, V _a3470, V[] _rest3466) => {
return Call(set_1050, V.Undef, e_3471, ((V)("opacity")), ((V)(H408(o_3437))));
}, 1, "", true));
Call(set_1050, V.Undef, GetC(Q_3274, "gl", ref _ic1074[1603]), ((V)("opacity")), ((V)(H408((o_3437 * 0.75)))));
}
}
if (Truthy(GetC(E_993, "collar", ref _ic1074[1604]))) {
if (Truthy(GetC(GetC(D_991, "collar", ref _ic1074[1605]), "head", ref _ic1074[1606]))) {
V T_3473 = default;
double fa_3474 = 0;
double ca_3475 = 0;
double sa_3476 = 0;
double fl_3477 = 0;
T_3473 = (GetC(D_991, "tag", ref _ic1074[1607]) is var _t3478 && Truthy(_t3478) ? _t3478 : Lit(ref _sh[23], _ln[23], ((V)(50D)), ((V)(66D))));
fa_3474 = (((((((-ToNum((GetC(I_988, "ed", ref _ic1074[1608]) is var _t3479 && Truthy(_t3479) ? _t3479 : ((V)(0D))))) * 4D) + (ToNum(GetC(P_989, "lean", ref _ic1074[1609])) * 1.5)) + (ToNum(GetC(P_989, "htilt", ref _ic1074[1610])) * 0.4)) - (ToNum((GetC(I_988, "ld", ref _ic1074[1611]) is var _t3480 && Truthy(_t3480) ? _t3480 : ((V)(0D)))) * 1.2)) + (FdLibm.Sin((ToNum(now_990) / 520D)) * 2D)) * D2R_11);
ca_3475 = FdLibm.Cos(fa_3474);
sa_3476 = FdLibm.Sin(fa_3474);
fl_3477 = ((1D + (FdLibm.Sin((ToNum(now_990) / 430D)) * 0.05)) + (H404(ToNum((GetC(I_988, "ld", ref _ic1074[1612]) is var _t3481 && Truthy(_t3481) ? _t3481 : ((V)(0D)))), (-10D), 10D) * 0.012));
Call(set_1050, V.Undef, GetC(E_993, "collar", ref _ic1074[1613]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "collar", ref _ic1074[1614]), FnTup((V _arrowThis3490, int _argc3482, V x_3488, V y_3489, V _a3486, V _a3487, V[] _rest3483) => {
IC[] _ic3493 = _ic;
double u_3491 = 0;
double v_3492 = 0;
u_3491 = ((ToNum(x_3488) - ToNum(GetC(T_3473, "x", ref _ic3493[1615]))) * fl_3477);
v_3492 = (ToNum(y_3489) - ToNum(GetC(T_3473, "y", ref _ic3493[1616])));
return CallT(face_1038, V.Undef, ((V)((ToNum(Add(GetC(T_3473, "x", ref _ic3493[1617]), ((V)((u_3491 * ca_3475))))) - (v_3492 * sa_3476)))), Add(Add(GetC(T_3473, "y", ref _ic3493[1618]), ((V)((u_3491 * sa_3476)))), ((V)((v_3492 * ca_3475)))));
return default;
}, 2, "", true)));
Call(set_1050, V.Undef, GetC(E_993, "collar", ref _ic1074[1619]), ((V)("opacity")), ((V)(H408(ToNum(Call(zc_1042, V.Undef, GetC(T_3473, "x", ref _ic1074[1620]), GetC(T_3473, "y", ref _ic1074[1621])))))));
} else {
if (Truthy(GetC(GetC(D_991, "collar", ref _ic1074[1622]), "body", ref _ic1074[1623]))) {
V T_3494 = default;
V cz_3495 = default;
double fa_3496 = 0;
double ca_3497 = 0;
double sa_3498 = 0;
double fl_3499 = 0;
T_3494 = GetC(D_991, "tag", ref _ic1074[1624]);
cz_3495 = (GetC(GetC(D_991, "collar", ref _ic1074[1625]), "z", ref _ic1074[1626]) is var _t3500 && Truthy(_t3500) ? _t3500 : ((V)(14D)));
fa_3496 = ((((FdLibm.Sin((ToNum(now_990) / 520D)) * 3D) + (ToNum(GetC(P_989, "lean", ref _ic1074[1627])) * 1.5)) - (ToNum((GetC(I_988, "ld", ref _ic1074[1628]) is var _t3501 && Truthy(_t3501) ? _t3501 : ((V)(0D)))) * 1.2)) * D2R_11);
ca_3497 = FdLibm.Cos(fa_3496);
sa_3498 = FdLibm.Sin(fa_3496);
fl_3499 = (1D + (FdLibm.Sin((ToNum(now_990) / 430D)) * 0.05));
Call(set_1050, V.Undef, GetC(E_993, "collar", ref _ic1074[1629]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "collar", ref _ic1074[1630]), FnTup((V _arrowThis3510, int _argc3502, V x_3508, V y_3509, V _a3506, V _a3507, V[] _rest3503) => {
IC[] _ic3513 = _ic;
double u_3511 = 0;
double v_3512 = 0;
u_3511 = ((ToNum(x_3508) - ToNum(GetC(T_3494, "x", ref _ic3513[1631]))) * fl_3499);
v_3512 = (ToNum(y_3509) - ToNum(GetC(T_3494, "y", ref _ic3513[1632])));
return CallT(byw_1048, V.Undef, ((V)((ToNum(Add(GetC(T_3494, "x", ref _ic3513[1633]), ((V)((u_3511 * ca_3497))))) - (v_3512 * sa_3498)))), Add(Add(GetC(T_3494, "y", ref _ic3513[1634]), ((V)((u_3511 * sa_3498)))), ((V)((v_3512 * ca_3497)))), cz_3495);
return default;
}, 2, "", true)));
Call(set_1050, V.Undef, GetC(E_993, "collar", ref _ic1074[1635]), ((V)("opacity")), ((V)(H408(H402((ToNum(Call(bywZ_1049, V.Undef, GetC(T_3494, "x", ref _ic1074[1636]), cz_3495)) / 4D))))));
} else {
Call(set_1050, V.Undef, GetC(E_993, "collar", ref _ic1074[1637]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "collar", ref _ic1074[1638]), glob_1028));
}
}
}
if (Truthy((GetC(E_993, "tag", ref _ic1074[1639]) is var _t3514 && !Truthy(_t3514) ? _t3514 : GetC(GetC(D_991, "collar", ref _ic1074[1640]), "head", ref _ic1074[1641])))) {
V T_3515 = default;
T_3515 = GetC(D_991, "tag", ref _ic1074[1642]);
Call(set_1050, V.Undef, GetC(E_993, "tag", ref _ic1074[1643]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, GetC(T_3515, "x", ref _ic1074[1644]), GetC(T_3515, "y", ref _ic1074[1645]), GetC(T_3515, "r", ref _ic1074[1646]), GetC(T_3515, "r", ref _ic1074[1647]), ((V)(0D)), ((V)(8D))), face_1038));
Call(set_1050, V.Undef, GetC(E_993, "tag", ref _ic1074[1648]), ((V)("opacity")), ((V)(H408(ToNum(Call(zc_1042, V.Undef, GetC(T_3515, "x", ref _ic1074[1649]), GetC(T_3515, "y", ref _ic1074[1650])))))));
} else {
if (Truthy((GetC(E_993, "tag", ref _ic1074[1651]) is var _t3516 && !Truthy(_t3516) ? _t3516 : GetC(GetC(D_991, "collar", ref _ic1074[1652]), "body", ref _ic1074[1653])))) {
V T_3517 = default;
V cz_3518 = default;
T_3517 = GetC(D_991, "tag", ref _ic1074[1654]);
cz_3518 = Add((GetC(GetC(D_991, "collar", ref _ic1074[1655]), "z", ref _ic1074[1656]) is var _t3519 && Truthy(_t3519) ? _t3519 : ((V)(14D))), ((V)(0.5)));
Call(set_1050, V.Undef, GetC(E_993, "tag", ref _ic1074[1657]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, GetC(T_3517, "x", ref _ic1074[1658]), GetC(T_3517, "y", ref _ic1074[1659]), GetC(T_3517, "r", ref _ic1074[1660]), GetC(T_3517, "r", ref _ic1074[1661]), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis3528, int _argc3520, V x_3526, V y_3527, V _a3524, V _a3525, V[] _rest3521) => {
return CallT(byw_1048, V.Undef, x_3526, y_3527, cz_3518);
}, 2, "", true)));
Call(set_1050, V.Undef, GetC(E_993, "tag", ref _ic1074[1662]), ((V)("opacity")), ((V)(H408(H402((ToNum(Call(bywZ_1049, V.Undef, GetC(T_3517, "x", ref _ic1074[1663]), cz_3518)) / 4D))))));
} else {
if (Truthy(GetC(E_993, "tag", ref _ic1074[1664]))) {
V T_3529 = default;
double sw_3530 = 0;
double cz_3531 = 0;
V tx_3532 = default;
V ty_3533 = default;
double X_3534 = 0;
T_3529 = GetC(D_991, "tag", ref _ic1074[1665]);
sw_3530 = ((((((-ToNum((GetC(I_988, "ed", ref _ic1074[1666]) is var _t3535 && Truthy(_t3535) ? _t3535 : ((V)(0D))))) * 6D) + (FdLibm.Sin((ToNum(now_990) / 360D)) * 4D)) + (ToNum(GetC(P_989, "lean", ref _ic1074[1667])) * 2D)) - (ToNum((GetC(I_988, "ld", ref _ic1074[1668]) is var _t3536 && Truthy(_t3536) ? _t3536 : ((V)(0D)))) * 1.5)) * D2R_11);
cz_3531 = 13D;
tx_3532 = Add(GetC(T_3529, "x", ref _ic1074[1669]), ((V)(((FdLibm.Sin(sw_3530) * ToNum(GetC(T_3529, "r", ref _ic1074[1670]))) * 1.2))));
ty_3533 = Add(GetC(T_3529, "y", ref _ic1074[1671]), ((V)(((FdLibm.Cos(sw_3530) - 1D) * ToNum(GetC(T_3529, "r", ref _ic1074[1672]))))));
X_3534 = ((50D + ((ToNum(tx_3532) - 50D) * cyb_1011)) + (cz_3531 * syb_1012));
Call(set_1050, V.Undef, GetC(E_993, "tag", ref _ic1074[1673]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, ((V)(X_3534)), ty_3533, ((V)((ToNum(GetC(T_3529, "r", ref _ic1074[1674])) * (0.75 + (0.25 * System.Math.Abs(cyb_1011)))))), GetC(T_3529, "r", ref _ic1074[1675]), ((V)(0D)), ((V)(8D))), glob_1028));
Call(set_1050, V.Undef, GetC(E_993, "tag", ref _ic1074[1676]), ((V)("opacity")), ((V)(H408(H402(((((-(ToNum(tx_3532) - 50D)) * syb_1012) + (cz_3531 * cyb_1011)) / 4D))))));
}
}
}
SetC(I_988, "topW", Call(headT_1034, V.Undef, ((V)(50D)), GetC(D_991, "top", ref _ic1074[1677])), ref _ic1074[1678]);
SetC(GetC(I_988, "W", ref _ic1074[1680]), "head", GetC(I_988, "topW", ref _ic1074[1679]), ref _ic1074[1681]);
gl_1071 = Max(0D, ToNum(GetC(P_989, "lift", ref _ic1074[1682])));
Call(set_1050, V.Undef, GetC(I_988, "shadow", ref _ic1074[1683]), ((V)("cx")), ((V)(H408(ToNum(Add(Add(((V)(50D)), GetC(P_989, "x", ref _ic1074[1684])), ((V)((ToNum(GetC(P_989, "lean", ref _ic1074[1685])) * 0.15)))))))));
Call(set_1050, V.Undef, GetC(I_988, "shadow", ref _ic1074[1686]), ((V)("cy")), ((V)(H408(ToNum(Add(G_994, ((V)(0.6))))))));
Call(set_1050, V.Undef, GetC(I_988, "shadow", ref _ic1074[1687]), ((V)("rx")), ((V)(H408(((25D * (1D + (sq_1022 * 0.45))) * (1D - (gl_1071 / 70D)))))));
Call(set_1050, V.Undef, GetC(I_988, "shadow", ref _ic1074[1688]), ((V)("ry")), ((V)(H408((3.6 * (1D - (gl_1071 / 90D)))))));
Call(set_1050, V.Undef, GetC(I_988, "shadow", ref _ic1074[1689]), ((V)("opacity")), ((V)(H408((((0.2 * ToNum((Truthy((GetC(I_988, "lt", ref _ic1074[1693]) is var _t3538 && !Truthy(_t3538) ? _t3538 : GetC(GetC(I_988, "lt", ref _ic1074[1694]), "L", ref _ic1074[1695]))) ? (GetC(GetC(GetC(I_988, "lt", ref _ic1074[1690]), "L", ref _ic1074[1691]), "contact", ref _ic1074[1692]) is var _t3537 && Truthy(_t3537) ? _t3537 : ((V)(1D))) : ((V)(1D))))) * (1D - (gl_1071 / 50D))) * (1D - H404(ToNum((GetC(P_989, "dbb", ref _ic1074[1696]) is var _t3539 && Truthy(_t3539) ? _t3539 : ((V)(0D)))), 0D, 1D)))))));
if (Truthy(GetC(I_988, "lt", ref _ic1074[1697]))) {
Call(litTick_105, V.Undef, I_988, P_989, G_994, ((V)(sq_1022)), ((V)(gl_1071)));
}
if (Truthy((GetC(I_988, "propArm", ref _ic1074[1698]) is var _t3540 && !Truthy(_t3540) ? _t3540 : (!GetK(keys_1056, GetC(I_988, "propArm", ref _ic1074[1699])).IsNullish ? V.True : V.False)))) {
SetC(keys_1056, "prop", Add(GetK(keys_1056, GetC(I_988, "propArm", ref _ic1074[1700])), (!GetC(I_988, "propK", ref _ic1074[1702]).IsNullish ? GetC(I_988, "propK", ref _ic1074[1701]) : ((V)(0.3)))), ref _ic1074[1703]);
}
if (Truthy((GetC(D_991, "tailFade", ref _ic1074[1704]) is var _t3541 && !Truthy(_t3541) ? _t3541 : (!GetC(keys_1056, "tail", ref _ic1074[1705]).IsNullish ? V.True : V.False)))) {
V tk_3542 = default;
tk_3542 = GetC(keys_1056, "tail", ref _ic1074[1706]);
SetC(I_988, "tailVis", ((V)(H402((ToNum(Add(tk_3542, ((V)(3D)))) / 8D)))), ref _ic1074[1707]);
SetC(I_988, "tailKO", ((V)(Max(ToNum(tk_3542), 1.6))), ref _ic1074[1708]);
if ((GtN(GetC(I_988, "tailVis", ref _ic1074[1709]), 0.001) && LtN(GetC(I_988, "tailVis", ref _ic1074[1710]), 0.999))) {
SetC(keys_1056, "tail", ((V)(Min(ToNum(tk_3542), (-0.6)))), ref _ic1074[1711]);
}
}
order_1072 = InvokeC(Object_keys(keys_1056), "sort", ref _mc1306[250], Fn((V _arrowThis3551, int _argc3543, V a_3549, V b_3550, V _a3547, V _a3548, V[] _rest3544) => {
return ((V)((ToNum(GetK(keys_1056, a_3549)) - ToNum(GetK(keys_1056, b_3550)))));
}, 2, "", true));
os_1073 = InvokeC(order_1072, "join", ref _mc1306[251]);
if (!SEq(os_1073, GetC(I_988, "order", ref _ic1074[1712]))) {
SetC(I_988, "order", os_1073, ref _ic1074[1713]);
InvokeC(order_1072, "forEach", ref _mc1306[255], Fn((V _arrowThis3559, int _argc3552, V k_3558, V _a3555, V _a3556, V _a3557, V[] _rest3553) => {
MC[] _mc3565 = _mc;
IC[] _ic3562 = _ic;
V O_3560 = default;
V Q_3561 = default;
O_3560 = (((SEqS(k_3558, "tail") ? V.True : V.False) is var _t3563 && !Truthy(_t3563) ? _t3563 : GetC(I_988, "lt", ref _ic3562[1714])) is var _t3564 && !Truthy(_t3564) ? _t3564 : GetC(GetC(I_988, "lt", ref _ic3562[1715]), "tailOL", ref _ic3562[1716]));
if (Truthy(O_3560)) {
InvokeC(GetC(I_988, "root", ref _ic3562[1717]), "appendChild", ref _mc3565[252], O_3560);
}
InvokeC(GetC(I_988, "root", ref _ic3562[1719]), "appendChild", ref _mc3565[253], GetK(GetC(I_988, "pg", ref _ic3562[1718]), k_3558));
Q_3561 = (GetC(I_988, "lt", ref _ic3562[1720]) is var _t3566 && !Truthy(_t3566) ? _t3566 : GetK(GetC(GetC(I_988, "lt", ref _ic3562[1721]), "part", ref _ic3562[1722]), k_3558));
if (Truthy(Q_3561)) {
InvokeC(GetC(I_988, "root", ref _ic3562[1724]), "appendChild", ref _mc3565[254], GetC(Q_3561, "g", ref _ic3562[1723]));
}
return default;
}, 1, "", true));
if (Truthy(GetC(I_988, "lt", ref _ic1074[1725]))) {
InvokeC(GetC(I_988, "root", ref _ic1074[1728]), "appendChild", ref _mc1306[256], GetC(GetC(I_988, "lt", ref _ic1074[1726]), "gm", ref _ic1074[1727]));
}
}
if (Truthy((GetC(D_991, "armOcc", ref _ic1074[1729]) is var _t3567 && !Truthy(_t3567) ? _t3567 : GetC(I_988, "armVis", ref _ic1074[1730])))) {
Call(armOccTick_73, V.Undef, I_988, keys_1056, order_1072);
}
if (Truthy((GetC(D_991, "tailFade", ref _ic1074[1731]) is var _t3568 && !Truthy(_t3568) ? _t3568 : (!GetC(I_988, "tailVis", ref _ic1074[1732]).IsNullish ? V.True : V.False)))) {
Call(tailOccTick_72, V.Undef, I_988, keys_1056, order_1072);
}
return default;
}, 3, "render", false);
tailOccTick_72 = Fn((V _self3569, int _argc3570, V I_3576, V keys_3577, V order_3578, V _a3575, V[] _rest3571) => {
MC[] _mc3601 = _mc;
IC[] _ic3585 = _ic;
V NS_3579 = default;
V XL_3580 = default;
V v_3581 = default;
V c_3582 = default;
V nx_3583 = default;
double o_3584 = 0;
if (_self3569.IsNullish) _self3569 = GlobalV;
NS_3579 = ((V)("http://www.w3.org/2000/svg"));
XL_3580 = ((V)("http://www.w3.org/1999/xlink"));
v_3581 = GetC(I_3576, "tailVis", ref _ic3585[1733]);
c_3582 = GetC(I_3576, "tailC", ref _ic3585[1734]);
if (!(Truthy(c_3582))) {
V mkU_3586 = default;
V g_3587 = default;
V O_3588 = default;
V Q_3589 = default;
mkU_3586 = Fn((V _arrowThis3597, int _argc3590, V el_3596, V _a3593, V _a3594, V _a3595, V[] _rest3591) => {
MC[] _mc3600 = _mc;
IC[] _ic3599 = _ic;
V e_3598 = default;
if (!(Truthy(GetC(el_3596, "id", ref _ic3599[1735])))) {
SetC(el_3596, "id", ((V)(JsStrBuf.Begin().S("ao").S("tail").V(GetC(I_3576, "u", ref _ic3599[1736])).S("_").N(++AOID_71).End())), ref _ic3599[1737]);
}
e_3598 = InvokeC(GV("document", ref _ic3599[1738]), "createElementNS", ref _mc3600[257], NS_3579, ((V)("use")));
InvokeC(e_3598, "setAttribute", ref _mc3600[258], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3596, "id", ref _ic3599[1739])).End())));
InvokeC(e_3598, "setAttributeNS", ref _mc3600[259], XL_3580, ((V)("xlink:href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3596, "id", ref _ic3599[1740])).End())));
return e_3598;
return default;
}, 1, "", true);
g_3587 = InvokeC(GV("document", ref _ic3585[1741]), "createElementNS", ref _mc3601[260], NS_3579, ((V)("g")));
SetC(GetC(g_3587, "style", ref _ic3585[1742]), "pointerEvents", ((V)("none")), ref _ic3585[1743]);
O_3588 = (GetC(I_3576, "lt", ref _ic3585[1744]) is var _t3602 && !Truthy(_t3602) ? _t3602 : GetC(GetC(I_3576, "lt", ref _ic3585[1745]), "tailOL", ref _ic3585[1746]));
Q_3589 = (GetC(I_3576, "lt", ref _ic3585[1747]) is var _t3603 && !Truthy(_t3603) ? _t3603 : GetC(GetC(GetC(I_3576, "lt", ref _ic3585[1748]), "part", ref _ic3585[1749]), "tail", ref _ic3585[1750]));
if (Truthy(O_3588)) {
InvokeC(g_3587, "appendChild", ref _mc3601[261], Call(mkU_3586, V.Undef, O_3588));
}
InvokeC(g_3587, "appendChild", ref _mc3601[262], Call(mkU_3586, V.Undef, GetC(GetC(I_3576, "pg", ref _ic3585[1751]), "tail", ref _ic3585[1752])));
if (Truthy(Q_3589)) {
InvokeC(g_3587, "appendChild", ref _mc3601[263], Call(mkU_3586, V.Undef, GetC(Q_3589, "g", ref _ic3585[1753])));
}
c_3582 = SetC(I_3576, "tailC", Lit(ref _sh[24], _ln[24], g_3587, ((V)((-1D)))), ref _ic3585[1754]);
}
if ((LeN(v_3581, 0.001) || GeN(v_3581, 0.999))) {
if (!SEqN(GetC(c_3582, "o", ref _ic3585[1755]), 0D)) {
SetC(c_3582, "o", ((V)(0D)), ref _ic3585[1756]);
SetC(GetC(GetC(c_3582, "g", ref _ic3585[1757]), "style", ref _ic3585[1758]), "display", ((V)("none")), ref _ic3585[1759]);
}
return default;
}
nx_3583 = V.Null;
{
foreach (V _k3604 in new JsIter(order_3578)) {
V n_3605 = default;
n_3605 = _k3604;
if ((!SEqS(n_3605, "tail") && Gt(GetK(keys_3577, n_3605), GetC(I_3576, "tailKO", ref _ic3585[1760])))) {
nx_3583 = GetK(GetC(I_3576, "pg", ref _ic3585[1761]), n_3605);
break;
}
}
}
if (Truthy(((!(Truthy(nx_3583)) ? V.True : V.False) is var _t3606 && !Truthy(_t3606) ? _t3606 : GetC(I_3576, "lt", ref _ic3585[1762])))) {
nx_3583 = GetC(GetC(I_3576, "lt", ref _ic3585[1763]), "gm", ref _ic3585[1764]);
}
if ((!SEq(GetC(GetC(c_3582, "g", ref _ic3585[1765]), "nextSibling", ref _ic3585[1766]), nx_3583) || !SEq(GetC(GetC(c_3582, "g", ref _ic3585[1767]), "parentNode", ref _ic3585[1768]), GetC(I_3576, "root", ref _ic3585[1769])))) {
InvokeC(GetC(I_3576, "root", ref _ic3585[1771]), "insertBefore", ref _mc3601[264], GetC(c_3582, "g", ref _ic3585[1770]), nx_3583);
}
o_3584 = (Round((ToNum(v_3581) * 100D)) / 100D);
if (!SEqN(GetC(c_3582, "o", ref _ic3585[1772]), o_3584)) {
SetC(c_3582, "o", ((V)(o_3584)), ref _ic3585[1773]);
SetC(GetC(GetC(c_3582, "g", ref _ic3585[1774]), "style", ref _ic3585[1775]), "display", ((V)("")), ref _ic3585[1776]);
InvokeC(GetC(c_3582, "g", ref _ic3585[1777]), "setAttribute", ref _mc3601[265], ((V)("opacity")), ((V)(o_3584)));
}
return default;
}, 3, "tailOccTick", false);
armOccTick_73 = Fn((V _self3607, int _argc3608, V I_3614, V keys_3615, V order_3616, V _a3613, V[] _rest3609) => {
MC[] _mc3660 = _mc;
V NS_3617 = default;
V XL_3618 = default;
if (_self3607.IsNullish) _self3607 = GlobalV;
NS_3617 = ((V)("http://www.w3.org/2000/svg"));
XL_3618 = ((V)("http://www.w3.org/1999/xlink"));
InvokeC(Arr(((V)("armL")), ((V)("armR"))), "forEach", ref _mc3660[273], Fn((V _arrowThis3627, int _argc3619, V k_3625, V i_3626, V _a3623, V _a3624, V[] _rest3620) => {
MC[] _mc3659 = _mc;
IC[] _ic3634 = _ic;
V v_3628 = default;
V C_3629 = default;
V c_3630 = default;
V ko_3631 = default;
V nx_3632 = default;
double o_3633 = 0;
v_3628 = GetK(GetC(I_3614, "armVis", ref _ic3634[1778]), i_3626);
C_3629 = (GetC(I_3614, "armC", ref _ic3634[1779]) is var _t3635 && Truthy(_t3635) ? _t3635 : SetC(I_3614, "armC", NewObj(0).V, ref _ic3634[1780]));
c_3630 = GetK(C_3629, k_3625);
if (!(Truthy(c_3630))) {
V mkU_3636 = default;
V Q_3637 = default;
mkU_3636 = Fn((V _arrowThis3645, int _argc3638, V el_3644, V _a3641, V _a3642, V _a3643, V[] _rest3639) => {
MC[] _mc3648 = _mc;
IC[] _ic3647 = _ic;
V e_3646 = default;
if (!(Truthy(GetC(el_3644, "id", ref _ic3647[1781])))) {
SetC(el_3644, "id", ((V)(JsStrBuf.Begin().S("ao").V(k_3625).V(GetC(I_3614, "u", ref _ic3647[1782])).S("_").N(++AOID_71).End())), ref _ic3647[1783]);
}
e_3646 = InvokeC(GV("document", ref _ic3647[1784]), "createElementNS", ref _mc3648[266], NS_3617, ((V)("use")));
InvokeC(e_3646, "setAttribute", ref _mc3648[267], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3644, "id", ref _ic3647[1785])).End())));
InvokeC(e_3646, "setAttributeNS", ref _mc3648[268], XL_3618, ((V)("xlink:href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3644, "id", ref _ic3647[1786])).End())));
SetC(GetC(e_3646, "style", ref _ic3647[1787]), "pointerEvents", ((V)("none")), ref _ic3647[1788]);
return e_3646;
return default;
}, 1, "", true);
Q_3637 = (GetC(I_3614, "lt", ref _ic3634[1789]) is var _t3649 && !Truthy(_t3649) ? _t3649 : GetK(GetC(GetC(I_3614, "lt", ref _ic3634[1790]), "part", ref _ic3634[1791]), k_3625));
c_3630 = SetK(C_3629, k_3625, Lit(ref _sh[25], _ln[25], Call(mkU_3636, V.Undef, GetK(GetC(I_3614, "pg", ref _ic3634[1792]), k_3625)), (Truthy(Q_3637) ? Call(mkU_3636, V.Undef, GetC(Q_3637, "g", ref _ic3634[1793])) : V.Null), ((V)((-1D)))));
}
if (GeN(v_3628, 0.999)) {
if (!SEqN(GetC(c_3630, "o", ref _ic3634[1794]), 0D)) {
SetC(c_3630, "o", ((V)(0D)), ref _ic3634[1795]);
SetC(GetC(GetC(c_3630, "a", ref _ic3634[1796]), "style", ref _ic3634[1797]), "display", ((V)("none")), ref _ic3634[1798]);
if (Truthy(GetC(c_3630, "q", ref _ic3634[1799]))) {
SetC(GetC(GetC(c_3630, "q", ref _ic3634[1800]), "style", ref _ic3634[1801]), "display", ((V)("none")), ref _ic3634[1802]);
}
}
return default;
}
ko_3631 = GetK(GetC(I_3614, "armKO", ref _ic3634[1803]), i_3626);
nx_3632 = V.Null;
{
foreach (V _k3650 in new JsIter(order_3616)) {
V n_3651 = default;
n_3651 = _k3650;
if ((!SEq(n_3651, k_3625) && Gt(GetK(keys_3615, n_3651), ko_3631))) {
nx_3632 = ((((SEqS(n_3651, "tail") ? V.True : V.False) is var _t3652 && !Truthy(_t3652) ? _t3652 : GetC(I_3614, "lt", ref _ic3634[1804])) is var _t3653 && !Truthy(_t3653) ? _t3653 : GetC(GetC(I_3614, "lt", ref _ic3634[1805]), "tailOL", ref _ic3634[1806])) is var _t3654 && Truthy(_t3654) ? _t3654 : GetK(GetC(I_3614, "pg", ref _ic3634[1807]), n_3651));
break;
}
}
}
if (Truthy(((!(Truthy(nx_3632)) ? V.True : V.False) is var _t3655 && !Truthy(_t3655) ? _t3655 : GetC(I_3614, "lt", ref _ic3634[1808])))) {
nx_3632 = GetC(GetC(I_3614, "lt", ref _ic3634[1809]), "gm", ref _ic3634[1810]);
}
if (Truthy(((!SEq(GetC(GetC(c_3630, "a", ref _ic3634[1811]), "nextSibling", ref _ic3634[1812]), (GetC(c_3630, "q", ref _ic3634[1813]) is var _t3656 && Truthy(_t3656) ? _t3656 : nx_3632)) ? V.True : V.False) is var _t3658 && Truthy(_t3658) ? _t3658 : (GetC(c_3630, "q", ref _ic3634[1814]) is var _t3657 && !Truthy(_t3657) ? _t3657 : (!SEq(GetC(GetC(c_3630, "q", ref _ic3634[1815]), "nextSibling", ref _ic3634[1816]), nx_3632) ? V.True : V.False))))) {
InvokeC(GetC(I_3614, "root", ref _ic3634[1818]), "insertBefore", ref _mc3659[269], GetC(c_3630, "a", ref _ic3634[1817]), nx_3632);
if (Truthy(GetC(c_3630, "q", ref _ic3634[1819]))) {
InvokeC(GetC(I_3614, "root", ref _ic3634[1821]), "insertBefore", ref _mc3659[270], GetC(c_3630, "q", ref _ic3634[1820]), nx_3632);
}
}
o_3633 = (Round((ToNum(v_3628) * 100D)) / 100D);
if (!SEqN(GetC(c_3630, "o", ref _ic3634[1822]), o_3633)) {
SetC(c_3630, "o", ((V)(o_3633)), ref _ic3634[1823]);
SetC(GetC(GetC(c_3630, "a", ref _ic3634[1824]), "style", ref _ic3634[1825]), "display", ((V)("")), ref _ic3634[1826]);
InvokeC(GetC(c_3630, "a", ref _ic3634[1827]), "setAttribute", ref _mc3659[271], ((V)("opacity")), ((V)(o_3633)));
if (Truthy(GetC(c_3630, "q", ref _ic3634[1828]))) {
SetC(GetC(GetC(c_3630, "q", ref _ic3634[1829]), "style", ref _ic3634[1830]), "display", ((V)("")), ref _ic3634[1831]);
InvokeC(GetC(c_3630, "q", ref _ic3634[1832]), "setAttribute", ref _mc3659[272], ((V)("opacity")), ((V)(o_3633)));
}
}
return default;
}, 2, "", true));
return default;
}, 3, "armOccTick", false);
coatBuild_74 = Fn((V _self3661, int _argc3662, V D_3668, V _a3665, V _a3666, V _a3667, V[] _rest3663) => {
MC[] _mc3836 = _mc;
IC[] _ic3709 = _ic;
V H_3669 = default;
V HX_3670 = default;
V HY_3671 = default;
V HR_3672 = default;
V SR_3673 = default;
V SRY_3674 = default;
V BX_3675 = default;
V BY_3676 = default;
V BW_3677 = default;
V BH_3678 = default;
double BZ_3679 = 0;
V SH_3680 = default;
V CX_3681 = default;
V CY_3682 = default;
V RX_3683 = default;
V RY_3684 = default;
V RZ_3685 = default;
V tab_3686 = default;
V hA_3687 = default;
V bA_3688 = default;
V dir_3689 = default;
V nrm_3690 = default;
V S_3691 = default;
V NY_3692 = default;
V NS_3693 = default;
V own_3694 = default;
V ang_3695 = default;
V cov_3696 = default;
V NA_3697 = default;
V NR_3698 = default;
double PM_3699 = 0;
V edge_3700 = default;
double zig_3701 = 0;
V mesh_3702 = default;
V hs_3703 = default;
V sp_3704 = default;
V n_3705 = default;
V L0_3706 = default;
V W0_3707 = default;
V nH_3708 = default;
if (_self3661.IsNullish) _self3661 = GlobalV;
H_3669 = GetC(GetC(GetC(D_3668, "mane", ref _ic3709[1833]), "hog", ref _ic3709[1834]), "coat", ref _ic3709[1835]);
{ V _t3710 = GetC(D_3668, "head", ref _ic3709[1836]);
{ V _t3711 = ListOf(_t3710);
{ V _t3712 = GetIdx(_t3711, 0D);
HX_3670 = _t3712; }
{ V _t3713 = GetIdx(_t3711, 1D);
HY_3671 = _t3713; }
{ V _t3714 = GetIdx(_t3711, 2D);
HR_3672 = _t3714; }
} }
SR_3673 = Add(HR_3672, ((V)(0.5)));
SRY_3674 = Add((GetI(GetC(D_3668, "head", ref _ic3709[1837]), 3) is var _t3715 && Truthy(_t3715) ? _t3715 : HR_3672), ((V)(0.5)));
{ V _t3716 = GetC(D_3668, "body", ref _ic3709[1838]);
{ V _t3717 = ListOf(_t3716);
{ V _t3718 = GetIdx(_t3717, 0D);
BX_3675 = _t3718; }
{ V _t3719 = GetIdx(_t3717, 1D);
BY_3676 = _t3719; }
{ V _t3720 = GetIdx(_t3717, 2D);
BW_3677 = _t3720; }
{ V _t3721 = GetIdx(_t3717, 3D);
BH_3678 = _t3721; }
} }
BZ_3679 = (ToNum(BW_3677) * 0.75);
SH_3680 = (GetC(H_3669, "shell", ref _ic3709[1839]) is var _t3722 && Truthy(_t3722) ? _t3722 : Lit(ref _sh[26], _ln[26], Arr(((V)(50D)), ((V)(62D))), Arr(((V)(27D)), ((V)(29D)), ((V)(26D)))));
{ V _t3723 = GetC(SH_3680, "c", ref _ic3709[1840]);
{ V _t3724 = ListOf(_t3723);
{ V _t3725 = GetIdx(_t3724, 0D);
CX_3681 = _t3725; }
{ V _t3726 = GetIdx(_t3724, 1D);
CY_3682 = _t3726; }
} }
{ V _t3727 = GetC(SH_3680, "r", ref _ic3709[1841]);
{ V _t3728 = ListOf(_t3727);
{ V _t3729 = GetIdx(_t3728, 0D);
RX_3683 = _t3729; }
{ V _t3730 = GetIdx(_t3728, 1D);
RY_3684 = _t3730; }
{ V _t3731 = GetIdx(_t3728, 2D);
RZ_3685 = _t3731; }
} }
tab_3686 = Fn((V _arrowThis3740, int _argc3732, V T_3738, V a_3739, V _a3736, V _a3737, V[] _rest3733) => {
if (Le(a_3739, GetI(GetI(T_3738, 0), 0))) {
return GetI(GetI(T_3738, 0), 1);
}
{
double i_3741 = 0;
i_3741 = 1D;
while (true) {
if (!(Lt(((V)(i_3741)), GetLen(T_3738)))) break;
if (Le(a_3739, GetI(GetIdx(T_3738, i_3741), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(T_3738, (i_3741 - 1D)), 1), GetI(GetIdx(T_3738, i_3741), 1), ((V)(((ToNum(a_3739) - ToNum(GetI(GetIdx(T_3738, (i_3741 - 1D)), 0))) / (ToNum(GetI(GetIdx(T_3738, i_3741), 0)) - ToNum(GetI(GetIdx(T_3738, (i_3741 - 1D)), 0)))))));
}
i_3741++;
}
}
return GetI(GetIdx(T_3738, (ToNum(GetLen(T_3738)) - 1D)), 1);
return default;
}, 2, "", true);
hA_3687 = (GetC(H_3669, "headEdge", ref _ic3709[1842]) is var _t3743 && Truthy(_t3743) ? _t3743 : Arr(Arr(((V)(0D)), ((V)(27D))), Arr(((V)(14D)), ((V)(34D))), Arr(((V)(40D)), ((V)(52D))), Arr(((V)(90D)), ((V)(84D))), Arr(((V)(130D)), ((V)(104D))), Arr(((V)(180D)), ((V)(98D)))));
bA_3688 = (GetC(H_3669, "bodyEdge", ref _ic3709[1843]) is var _t3744 && Truthy(_t3744) ? _t3744 : Arr(Arr(((V)(0D)), ((V)(55D))), Arr(((V)(90D)), ((V)(82D))), Arr(((V)(150D)), ((V)(112D))), Arr(((V)(180D)), ((V)(135D)))));
dir_3689 = FnTup((V _arrowThis3753, int _argc3745, V pa_3751, V ph_3752, V _a3749, V _a3750, V[] _rest3746) => {
return new Tup(((V)((FdLibm.Sin(ToNum(pa_3751)) * FdLibm.Sin(ToNum(ph_3752))))), ((V)(((-FdLibm.Sin(ToNum(pa_3751))) * FdLibm.Cos(ToNum(ph_3752))))), ((V)(FdLibm.Cos(ToNum(pa_3751)))));
}, 2, "", true);
nrm_3690 = FnTup((V _arrowThis3761, int _argc3754, V v_3760, V _a3757, V _a3758, V _a3759, V[] _rest3755) => {
V l_3762 = default;
l_3762 = (((V)(Hypot(ToNum(GetI(v_3760, 0)), ToNum(GetI(v_3760, 1)), ToNum(GetI(v_3760, 2))))) is var _t3763 && Truthy(_t3763) ? _t3763 : ((V)(1D)));
return new Tup(((V)((ToNum(GetI(v_3760, 0)) / ToNum(l_3762)))), ((V)((ToNum(GetI(v_3760, 1)) / ToNum(l_3762)))), ((V)((ToNum(GetI(v_3760, 2)) / ToNum(l_3762)))));
return default;
}, 1, "", true);
S_3691 = FnTup((V _arrowThis3772, int _argc3764, V u_3770, V k_3771, V _a3768, V _a3769, V[] _rest3765) => {
return new Tup(Add(CX_3681, ((V)(((ToNum(RX_3683) * ToNum(GetI(u_3770, 0))) * ToNum(k_3771))))), Add(CY_3682, ((V)(((ToNum(RY_3684) * ToNum(GetI(u_3770, 1))) * ToNum(k_3771))))), ((V)(((ToNum(RZ_3685) * ToNum(GetI(u_3770, 2))) * ToNum(k_3771)))));
}, 2, "", true);
NY_3692 = (GetC(H_3669, "neckY", ref _ic3709[1844]) is var _t3773 && Truthy(_t3773) ? _t3773 : ((V)(66D)));
NS_3693 = (GetC(H_3669, "neckSpan", ref _ic3709[1845]) is var _t3774 && Truthy(_t3774) ? _t3774 : ((V)(12D)));
own_3694 = Fn((V _arrowThis3782, int _argc3775, V p_3781, V _a3778, V _a3779, V _a3780, V[] _rest3776) => {
return ((V)(H402(((ToNum(Add(NY_3692, NS_3693)) - ToNum(GetI(p_3781, 1))) / ToNum(NS_3693)))));
}, 1, "", true);
ang_3695 = FnTup((V _arrowThis3792, int _argc3783, V x_3789, V y_3790, V z_3791, V _a3788, V[] _rest3784) => {
V l_3793 = default;
l_3793 = (((V)(Hypot(ToNum(x_3789), ToNum(y_3790), ToNum(z_3791)))) is var _t3794 && Truthy(_t3794) ? _t3794 : ((V)(1D)));
return new Tup(((V)((FdLibm.Acos(H404((ToNum(z_3791) / ToNum(l_3793)), (-1D), 1D)) / D2R_11))), ((V)((System.Math.Abs(FdLibm.Atan2(ToNum(x_3789), (-ToNum(y_3790)))) / D2R_11))));
return default;
}, 3, "", true);
cov_3696 = Fn((V _arrowThis3802, int _argc3795, V p_3801, V _a3798, V _a3799, V _a3800, V[] _rest3796) => {
V hpa_3803 = default;
V hph_3804 = default;
V bpa_3805 = default;
V bph_3806 = default;
V w_3807 = default;
{ Tup _t3808 = CallT(ang_3695, V.Undef, ((V)(((ToNum(GetI(p_3801, 0)) - ToNum(HX_3670)) / ToNum(SR_3673)))), ((V)(((ToNum(GetI(p_3801, 1)) - ToNum(HY_3671)) / ToNum(SRY_3674)))), ((V)((ToNum(GetI(p_3801, 2)) / ToNum(SR_3673))))).Listed();
hpa_3803 = _t3808.Get(0);
hph_3804 = _t3808.Get(1);
}
{ Tup _t3809 = CallT(ang_3695, V.Undef, ((V)(((ToNum(GetI(p_3801, 0)) - ToNum(BX_3675)) / ToNum(BW_3677)))), ((V)(((ToNum(GetI(p_3801, 1)) - ToNum(BY_3676)) / ToNum(BH_3678)))), ((V)((ToNum(GetI(p_3801, 2)) / BZ_3679)))).Listed();
bpa_3805 = _t3809.Get(0);
bph_3806 = _t3809.Get(1);
}
w_3807 = Call(own_3694, V.Undef, p_3801);
return ((V)(((ToNum(w_3807) * (ToNum(hpa_3803) - ToNum(Call(tab_3686, V.Undef, hA_3687, hph_3804)))) + ((1D - ToNum(w_3807)) * (ToNum(bpa_3805) - ToNum(Call(tab_3686, V.Undef, bA_3688, bph_3806)))))));
return default;
}, 1, "", true);
NA_3697 = (GetC(H_3669, "meshA", ref _ic3709[1846]) is var _t3810 && Truthy(_t3810) ? _t3810 : ((V)(44D)));
NR_3698 = (GetC(H_3669, "meshR", ref _ic3709[1847]) is var _t3811 && Truthy(_t3811) ? _t3811 : ((V)(8D)));
PM_3699 = (System.Math.PI * 0.985);
edge_3700 = Array_from(Lit(ref _sh[27], _ln[27], NA_3697), Fn((V _arrowThis3820, int _argc3812, V __3818, V i_3819, V _a3816, V _a3817, V[] _rest3813) => {
double ph_3821 = 0;
double lo_3822 = 0;
double hi_3823 = 0;
ph_3821 = ((ToNum(i_3819) / ToNum(NA_3697)) * TAU_12);
lo_3822 = 0D;
hi_3823 = PM_3699;
if (LeN(Call(cov_3696, V.Undef, Call(S_3691, V.Undef, Call(dir_3689, V.Undef, ((V)(hi_3823)), ((V)(ph_3821))), ((V)(1D)))), 0D)) {
return ((V)(hi_3823));
}
if (GtN(Call(cov_3696, V.Undef, Call(S_3691, V.Undef, Call(dir_3689, V.Undef, ((V)(lo_3822)), ((V)(ph_3821))), ((V)(1D)))), 0D)) {
return ((V)(lo_3822));
}
{
double k_3824 = 0;
k_3824 = 0D;
while (true) {
if (!((k_3824 < 24D))) break;
double m_3826 = 0;
m_3826 = ((lo_3822 + hi_3823) / 2D);
if (GtN(Call(cov_3696, V.Undef, Call(S_3691, V.Undef, Call(dir_3689, V.Undef, ((V)(m_3826)), ((V)(ph_3821))), ((V)(1D)))), 0D)) {
hi_3823 = m_3826;
} else {
lo_3822 = m_3826;
}
k_3824++;
}
}
return ((V)(hi_3823));
return default;
}, 2, "", true));
zig_3701 = (ToNum((!GetC(H_3669, "zig", ref _ic3709[1849]).IsNullish ? GetC(H_3669, "zig", ref _ic3709[1848]) : ((V)(7D)))) * D2R_11);
mesh_3702 = Arr();
{
double r_3827 = 0;
r_3827 = 0D;
while (true) {
if (!(Le(((V)(r_3827)), NR_3698))) break;
V row_3829 = default;
row_3829 = Arr();
{
double i_3830 = 0;
i_3830 = 0D;
while (true) {
if (!(Lt(((V)(i_3830)), NA_3697))) break;
double ph_3832 = 0;
V a0_3833 = default;
V a_3834 = default;
V p_3835 = default;
ph_3832 = ((i_3830 / ToNum(NA_3697)) * TAU_12);
a0_3833 = GetIdx(edge_3700, i_3830);
a_3834 = ((r_3827 == 0D) ? ((V)(Max(0D, (ToNum(a0_3833) - (NumTruthy((i_3830 % 2D)) ? 0D : zig_3701))))) : Add(a0_3833, ((V)((((PM_3699 - ToNum(a0_3833)) * r_3827) / ToNum(NR_3698))))));
p_3835 = Call(S_3691, V.Undef, Call(dir_3689, V.Undef, a_3834, ((V)(ph_3832))), ((V)(0.985)));
PushC(row_3829, ref _mc3836[274], Lit(ref _sh[28], _ln[28], p_3835, Call(own_3694, V.Undef, p_3835)));
i_3830++;
}
}
PushC(mesh_3702, ref _mc3836[275], row_3829);
r_3827++;
}
}
hs_3703 = Fn((V _arrowThis3844, int _argc3837, V i_3843, V _a3840, V _a3841, V _a3842, V[] _rest3838) => {
return ((V)(((((FdLibm.Sin(((ToNum(i_3843) * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D)));
}, 1, "", true);
sp_3704 = Arr();
n_3705 = (GetC(H_3669, "n", ref _ic3709[1850]) is var _t3845 && Truthy(_t3845) ? _t3845 : ((V)(300D)));
L0_3706 = (GetC(H_3669, "len", ref _ic3709[1851]) is var _t3846 && Truthy(_t3846) ? _t3846 : ((V)(9D)));
W0_3707 = (GetC(H_3669, "w", ref _ic3709[1852]) is var _t3847 && Truthy(_t3847) ? _t3847 : ((V)(3.4)));
{
double i_3848 = 0;
i_3848 = 0D;
while (true) {
if (!(Lt(((V)(i_3848)), n_3705))) break;
double y_3850 = 0;
double rr_3851 = 0;
double t_3852 = 0;
V u_3853 = default;
V root_3854 = default;
double pa_3855 = 0;
double ph_3856 = 0;
V nr_3857 = default;
V e_3858 = default;
y_3850 = (1D - ((2D * (i_3848 + 0.5)) / ToNum(n_3705)));
rr_3851 = System.Math.Sqrt((1D - (y_3850 * y_3850)));
t_3852 = (i_3848 * 2.399963);
u_3853 = Arr(((V)((rr_3851 * FdLibm.Cos(t_3852)))), ((V)(y_3850)), ((V)((rr_3851 * FdLibm.Sin(t_3852)))));
root_3854 = Call(S_3691, V.Undef, u_3853, ((V)(1D)));
if (LtN(Call(cov_3696, V.Undef, root_3854), 3D)) {
goto _cont3849;
}
pa_3855 = FdLibm.Acos(H404(ToNum(GetI(u_3853, 2)), (-1D), 1D));
ph_3856 = FdLibm.Atan2(ToNum(GetI(u_3853, 0)), (-ToNum(GetI(u_3853, 1))));
nr_3857 = Call(nrm_3690, V.Undef, Arr(((V)((ToNum(GetI(u_3853, 0)) / ToNum(RX_3683)))), ((V)((ToNum(GetI(u_3853, 1)) / ToNum(RY_3684)))), ((V)((ToNum(GetI(u_3853, 2)) / ToNum(RZ_3685))))));
e_3858 = Call(nrm_3690, V.Undef, Arr(((V)(((ToNum(RX_3683) * FdLibm.Cos(pa_3855)) * FdLibm.Sin(ph_3856)))), ((V)((((-ToNum(RY_3684)) * FdLibm.Cos(pa_3855)) * FdLibm.Cos(ph_3856)))), ((V)(((-ToNum(RZ_3685)) * FdLibm.Sin(pa_3855))))));
if (Truthy(GetC(H_3669, "comb", ref _ic3709[1853]))) {
V v_3859 = default;
double vn_3860 = 0;
v_3859 = Arr(((V)(0D)), Add(GetI(GetC(H_3669, "comb", ref _ic3709[1854]), 0), ((V)((ToNum(GetI(GetC(H_3669, "comb", ref _ic3709[1855]), 1)) * Max(0D, (-ToNum(GetI(nr_3857, 2)))))))), ((V)((-1D))));
vn_3860 = ((ToNum(GetI(v_3859, 1)) * ToNum(GetI(nr_3857, 1))) + (ToNum(GetI(v_3859, 2)) * ToNum(GetI(nr_3857, 2))));
e_3858 = InvokeC(v_3859, "map", ref _mc3836[276], Fn((V _arrowThis3869, int _argc3861, V x_3867, V j_3868, V _a3865, V _a3866, V[] _rest3862) => {
return ((V)((ToNum(x_3867) - (vn_3860 * ToNum(GetK(nr_3857, j_3868))))));
}, 2, "", true));
OpSetK(e_3858, ((V)(0D)), 2, ((V)((1D - (H402((ToNum(GetI(nr_3857, 1)) / 0.5)) * H402(((-ToNum(GetI(nr_3857, 2))) / 0.4)))))));
e_3858 = Call(nrm_3690, V.Undef, e_3858);
}
PushC(sp_3704, ref _mc3836[277], Lit(ref _sh[29], _ln[29], root_3854, nr_3857, e_3858, ((V)((ToNum(L0_3706) * (0.8 + (0.4 * H3870(i_3848)))))), W0_3707, Call(own_3694, V.Undef, root_3854), ((V)((ToNum((!GetC(H_3669, "rim", ref _ic3709[1857]).IsNullish ? GetC(H_3669, "rim", ref _ic3709[1856]) : ((V)(0.45)))) * Pow((1D - System.Math.Abs(ToNum(GetI(nr_3857, 2)))), 2D)))), GetLen(sp_3704)));
_cont3849: ;
i_3848++;
}
}
nH_3708 = GetLen(InvokeC(sp_3704, "filter", ref _mc3836[278], Fn((V _arrowThis3878, int _argc3871, V q_3877, V _a3874, V _a3875, V _a3876, V[] _rest3872) => {
IC[] _ic3879 = _ic;
return (GtN(GetC(q_3877, "o", ref _ic3879[1858]), 0.5) ? V.True : V.False);
}, 1, "", true)));
return Lit(ref _sh[30], _ln[30], mesh_3702, sp_3704, nH_3708, ((V)((ToNum(GetLen(sp_3704)) - ToNum(nH_3708)))), (!GetC(H_3669, "tipF", ref _ic3709[1860]).IsNullish ? GetC(H_3669, "tipF", ref _ic3709[1859]) : ((V)(0.62))), (GetC(H_3669, "lay", ref _ic3709[1861]) is var _t3880 && Truthy(_t3880) ? _t3880 : Arr(((V)(0.28)), ((V)(1D)), ((V)(0.22)))), (GetC(H_3669, "layUp", ref _ic3709[1862]) is var _t3881 && Truthy(_t3881) ? _t3881 : Arr(((V)(1.25)), ((V)(0.45)), ((V)(0D)))));
return default;
}, 1, "coatBuild", false);
hogBuild_75 = Fn((V _self3882, int _argc3883, V D_3889, V _a3886, V _a3887, V _a3888, V[] _rest3884) => {
MC[] _mc3920 = _mc;
IC[] _ic3918 = _ic;
V M_3890 = default;
V H_3891 = default;
V C_3892 = default;
V zc_3893 = default;
V RZ_3894 = default;
V P_3895 = default;
V ring_3896 = default;
V c0_3897 = default;
V c1_3898 = default;
V ang_3899 = default;
V rad_3900 = default;
V V_3901 = default;
V T_3902 = default;
V prof_3903 = default;
V rim_3904 = default;
V rv0_3905 = default;
V rt_3906 = default;
double aE_3907 = 0;
double yc_3908 = 0;
V rv_3909 = default;
V zr_3910 = default;
V sh_3911 = default;
V nrm_3912 = default;
V A_3913 = default;
V B_3914 = default;
V G_3915 = default;
V QN_3916 = default;
V sp_3917 = default;
if (_self3882.IsNullish) _self3882 = GlobalV;
M_3890 = GetC(D_3889, "mane", ref _ic3918[1863]);
H_3891 = GetC(M_3890, "hog", ref _ic3918[1864]);
C_3892 = GetC(M_3890, "c", ref _ic3918[1865]);
zc_3893 = (!GetC(H_3891, "z", ref _ic3918[1867]).IsNullish ? GetC(H_3891, "z", ref _ic3918[1866]) : ((V)((-5D))));
RZ_3894 = (GetC(H_3891, "rz", ref _ic3918[1868]) is var _t3919 && Truthy(_t3919) ? _t3919 : ((V)(30D)));
P_3895 = Call(flat_34, V.Undef, Call(parsePath_26, V.Undef, GetC(M_3890, "d", ref _ic3918[1869])), ((V)(1D)));
ring_3896 = InvokeC(P_3895, "slice", ref _mc3920[279], ((V)(1D)), ((V)((ToNum(GetLen(P_3895)) - 2D))));
c0_3897 = GetI(P_3895, 0);
c1_3898 = GetIdx(P_3895, (ToNum(GetLen(P_3895)) - 2D));
ang_3899 = Fn((V _arrowThis3928, int _argc3921, V p_3927, V _a3924, V _a3925, V _a3926, V[] _rest3922) => {
return ((V)(FdLibm.Atan2((ToNum(GetI(p_3927, 0)) - ToNum(GetI(C_3892, 0))), (ToNum(GetI(C_3892, 1)) - ToNum(GetI(p_3927, 1))))));
}, 1, "", true);
rad_3900 = Fn((V _arrowThis3936, int _argc3929, V p_3935, V _a3932, V _a3933, V _a3934, V[] _rest3930) => {
return ((V)(Hypot((ToNum(GetI(p_3935, 0)) - ToNum(GetI(C_3892, 0))), (ToNum(GetI(p_3935, 1)) - ToNum(GetI(C_3892, 1))))));
}, 1, "", true);
V_3901 = InvokeC(ring_3896, "filter", ref _mc3920[280], Fn((V _arrowThis3945, int _argc3937, V p_3943, V i_3944, V _a3941, V _a3942, V[] _rest3938) => {
return (((ToNum(i_3944) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true));
T_3902 = InvokeC(ring_3896, "filter", ref _mc3920[281], Fn((V _arrowThis3954, int _argc3946, V p_3952, V i_3953, V _a3950, V _a3951, V[] _rest3947) => {
return (((ToNum(i_3953) % 2D) == 1D) ? V.True : V.False);
}, 2, "", true));
prof_3903 = Fn((V _arrowThis3962, int _argc3955, V L_3961, V _a3958, V _a3959, V _a3960, V[] _rest3956) => {
MC[] _mc3981 = _mc;
V A_3963 = default;
A_3963 = InvokeC(InvokeC(L_3961, "map", ref _mc3981[282], FnTup((V _arrowThis3980, int _argc3973, V p_3979, V _a3976, V _a3977, V _a3978, V[] _rest3974) => {
return new Tup(Call(ang_3899, V.Undef, p_3979), Call(rad_3900, V.Undef, p_3979));
}, 1, "", true)), "sort", ref _mc3981[283], Fn((V _arrowThis3972, int _argc3964, V a_3970, V b_3971, V _a3968, V _a3969, V[] _rest3965) => {
return ((V)((ToNum(GetI(a_3970, 0)) - ToNum(GetI(b_3971, 0)))));
}, 2, "", true));
return Fn((V _arrowThis3989, int _argc3982, V a_3988, V _a3985, V _a3986, V _a3987, V[] _rest3983) => {
if (Le(a_3988, GetI(GetI(A_3963, 0), 0))) {
return GetI(GetI(A_3963, 0), 1);
}
{
double i_3990 = 0;
i_3990 = 1D;
while (true) {
if (!(Lt(((V)(i_3990)), GetLen(A_3963)))) break;
if (Le(a_3988, GetI(GetIdx(A_3963, i_3990), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(A_3963, (i_3990 - 1D)), 1), GetI(GetIdx(A_3963, i_3990), 1), ((V)(((ToNum(a_3988) - ToNum(GetI(GetIdx(A_3963, (i_3990 - 1D)), 0))) / (ToNum(GetI(GetIdx(A_3963, i_3990), 0)) - ToNum(GetI(GetIdx(A_3963, (i_3990 - 1D)), 0)))))));
}
i_3990++;
}
}
return GetI(GetIdx(A_3963, (ToNum(GetLen(A_3963)) - 1D)), 1);
return default;
}, 1, "", true);
return default;
}, 1, "", true);
rim_3904 = new ArrBuilder().Add(c0_3897).Spread(V_3901).Add(c1_3898).V;
rv0_3905 = Call(prof_3903, V.Undef, rim_3904);
rt_3906 = Call(prof_3903, V.Undef, T_3902);
aE_3907 = System.Math.Abs(ToNum(Call(ang_3899, V.Undef, c0_3897)));
yc_3908 = (ToNum(Add(GetI(c0_3897, 1), GetI(c1_3898, 1))) / 2D);
rv_3909 = Fn((V _arrowThis3999, int _argc3992, V a_3998, V _a3995, V _a3996, V _a3997, V[] _rest3993) => {
return ((System.Math.Abs(ToNum(a_3998)) <= aE_3907) ? Call(rv0_3905, V.Undef, a_3998) : ((V)(((yc_3908 - ToNum(GetI(C_3892, 1))) / Max(0.3, (-FdLibm.Cos(ToNum(a_3998))))))));
}, 1, "", true);
zr_3910 = Fn((V _arrowThis4007, int _argc4000, V a_4006, V _a4003, V _a4004, V _a4005, V[] _rest4001) => {
IC[] _ic4008 = _ic;
return ((V)((ToNum(Add(zc_3893, ((V)((ToNum((!GetC(H_3891, "zt", ref _ic4008[1871]).IsNullish ? GetC(H_3891, "zt", ref _ic4008[1870]) : ((V)(9D)))) * Max(0D, FdLibm.Cos(ToNum(a_4006)))))))) - (ToNum((!GetC(H_3891, "zb", ref _ic4008[1873]).IsNullish ? GetC(H_3891, "zb", ref _ic4008[1872]) : ((V)(6D)))) * Max(0D, (-FdLibm.Cos(ToNum(a_4006))))))));
}, 1, "", true);
sh_3911 = FnTup((V _arrowThis4019, int _argc4009, V a_4015, V b_4016, V r_4017, V rz_4018, V[] _rest4010) => {
return new Tup(Add(GetI(C_3892, 0), ((V)(((ToNum(r_4017) * FdLibm.Cos(ToNum(b_4016))) * FdLibm.Sin(ToNum(a_4015)))))), ((V)((ToNum(GetI(C_3892, 1)) - ((ToNum(r_4017) * FdLibm.Cos(ToNum(b_4016))) * FdLibm.Cos(ToNum(a_4015)))))), ((V)(((ToNum(zc_3893) - (ToNum(rz_4018) * FdLibm.Sin(ToNum(b_4016)))) + ((ToNum(Call(zr_3910, V.Undef, a_4015)) - ToNum(zc_3893)) * FdLibm.Cos(ToNum(b_4016)))))));
}, 4, "", true);
nrm_3912 = FnTup((V _arrowThis4028, int _argc4020, V a_4026, V b_4027, V _a4024, V _a4025, V[] _rest4021) => {
return new Tup(((V)((FdLibm.Cos(ToNum(b_4027)) * FdLibm.Sin(ToNum(a_4026))))), ((V)(((-FdLibm.Cos(ToNum(b_4027))) * FdLibm.Cos(ToNum(a_4026))))), ((V)((-FdLibm.Sin(ToNum(b_4027))))));
}, 2, "", true);
A_3913 = InvokeC(InvokeC(rim_3904, "map", ref _mc3920[285], ang_3899), "concat", ref _mc3920[286], InvokeC(Arr(((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _mc3920[284], Fn((V _arrowThis4036, int _argc4029, V k_4035, V _a4032, V _a4033, V _a4034, V[] _rest4030) => {
return ((V)((aE_3907 + ((ToNum(k_4035) * (TAU_12 - (2D * aE_3907))) / 4D))));
}, 1, "", true)));
B_3914 = InvokeC(Arr(((V)(0D)), ((V)(18D)), ((V)(36D)), ((V)(54D)), ((V)(72D)), ((V)(90D))), "map", ref _mc3920[287], Fn((V _arrowThis4044, int _argc4037, V d_4043, V _a4040, V _a4041, V _a4042, V[] _rest4038) => {
return ((V)((ToNum(d_4043) * D2R_11)));
}, 1, "", true));
G_3915 = InvokeC(B_3914, "map", ref _mc3920[289], Fn((V _arrowThis4052, int _argc4045, V b_4051, V _a4048, V _a4049, V _a4050, V[] _rest4046) => {
MC[] _mc4061 = _mc;
return InvokeC(A_3913, "map", ref _mc4061[288], FnTup((V _arrowThis4060, int _argc4053, V a_4059, V _a4056, V _a4057, V _a4058, V[] _rest4054) => {
return CallT(sh_3911, V.Undef, a_4059, b_4051, Call(rv_3909, V.Undef, a_4059), RZ_3894);
}, 1, "", true));
}, 1, "", true));
QN_3916 = InvokeC(InvokeC(B_3914, "slice", ref _mc3920[291], ((V)(0D)), ((V)((-1D)))), "map", ref _mc3920[292], Fn((V _arrowThis4070, int _argc4062, V b_4068, V j_4069, V _a4066, V _a4067, V[] _rest4063) => {
MC[] _mc4081 = _mc;
return InvokeC(A_3913, "map", ref _mc4081[290], FnTup((V _arrowThis4079, int _argc4071, V a_4077, V i_4078, V _a4075, V _a4076, V[] _rest4072) => {
V a2_4080 = default;
a2_4080 = GetIdx(A_3913, (ToNum(Add(i_4078, ((V)(1D)))) % ToNum(GetLen(A_3913))));
if (Lt(a2_4080, a_4077)) {
a2_4080 = Add(a2_4080, ((V)(TAU_12)));
}
return CallT(nrm_3912, V.Undef, ((V)((ToNum(Add(a_4077, a2_4080)) / 2D))), ((V)((ToNum(Add(b_4068, GetK(B_3914, Add(j_4069, ((V)(1D)))))) / 2D))));
return default;
}, 2, "", true));
}, 2, "", true));
sp_3917 = Arr();
{
double k_4082 = 0;
k_4082 = 0D;
while (true) {
if (!(Lt(((V)(k_4082)), GetLen(T_3902)))) break;
V b1_4084 = default;
V b2_4085 = default;
V t_4086 = default;
double len_4087 = 0;
b1_4084 = GetIdx(V_3901, k_4082);
b2_4085 = GetIdx(V_3901, (k_4082 + 1D));
t_4086 = GetIdx(T_3902, k_4082);
len_4087 = (ToNum(Call(rad_3900, V.Undef, t_4086)) - (ToNum(Add(Call(rad_3900, V.Undef, b1_4084), Call(rad_3900, V.Undef, b2_4085))) / 2D));
PushC(sp_3917, ref _mc3920[293], Lit(ref _sh[31], _ln[31], Arr(GetI(b1_4084, 0), GetI(b1_4084, 1), Call(zr_3910, V.Undef, Call(ang_3899, V.Undef, b1_4084))), Arr(GetI(b2_4085, 0), GetI(b2_4085, 1), Call(zr_3910, V.Undef, Call(ang_3899, V.Undef, b2_4085))), Arr(GetI(t_4086, 0), GetI(t_4086, 1), ((V)((ToNum(Call(zr_3910, V.Undef, Call(ang_3899, V.Undef, t_4086))) - (len_4087 * ToNum(Add((!GetC(H_3891, "tilt", ref _ic3918[1875]).IsNullish ? GetC(H_3891, "tilt", ref _ic3918[1874]) : ((V)(1D))), ((V)((0.8 * Max(0D, FdLibm.Cos(ToNum(Call(ang_3899, V.Undef, t_4086)))))))))))))), Call(nrm_3912, V.Undef, Call(ang_3899, V.Undef, t_4086), ((V)(0D))), ((V)(len_4087)), GetLen(sp_3917)));
k_4082++;
}
}
InvokeC((GetC(H_3891, "rows", ref _ic3918[1877]) is var _t4114 && Truthy(_t4114) ? _t4114 : Arr()), "forEach", ref _mc3920[295], Fn((V _arrowThis4101, int _argc4088, V _a4090, V _a4091, V _a4092, V _a4093, V[] _rest4089) => {
MC[] _mc4113 = _mc;
IC[] _ic4111 = _ic;
double b_4102 = 0;
V full_4103 = default;
double stp_4104 = 0;
double a0_4105 = 0;
V bd_4096 = default;
V m_4098 = default;
V am_4100 = default;
{ V _t4094 = ListOf(_a4090);
{ V _t4095 = GetIdx(_t4094, 0D);
bd_4096 = _t4095; }
{ V _t4097 = GetIdx(_t4094, 1D);
m_4098 = _t4097; }
{ V _t4099 = GetIdx(_t4094, 2D);
am_4100 = _t4099; }
}
b_4102 = (ToNum(bd_4096) * D2R_11);
full_4103 = (GeN(am_4100, 180D) ? V.True : V.False);
stp_4104 = (((Truthy(full_4103) ? 360D : (2D * ToNum(am_4100))) / ToNum(m_4098)) * D2R_11);
a0_4105 = (Truthy(full_4103) ? (-System.Math.PI) : ((-ToNum(am_4100)) * D2R_11));
{
double j_4106 = 0;
j_4106 = 0D;
while (true) {
if (!(Lt(((V)(j_4106)), m_4098))) break;
double a_4108 = 0;
double da_4109 = 0;
double len_4110 = 0;
a_4108 = (a0_4105 + ((j_4106 + 0.5) * stp_4104));
da_4109 = (stp_4104 / 2D);
len_4110 = Max(2D, ((ToNum(Call(rt_3906, V.Undef, ((V)(a_4108)))) - ToNum(Call(rv_3909, V.Undef, ((V)(a_4108))))) * ToNum((GetC(H_3891, "lk", ref _ic4111[1876]) is var _t4112 && Truthy(_t4112) ? _t4112 : ((V)(0.9))))));
PushC(sp_3917, ref _mc4113[294], Lit(ref _sh[32], _ln[32], Call(sh_3911, V.Undef, ((V)((a_4108 - da_4109))), ((V)(b_4102)), Call(rv_3909, V.Undef, ((V)((a_4108 - da_4109)))), RZ_3894), Call(sh_3911, V.Undef, ((V)((a_4108 + da_4109))), ((V)(b_4102)), Call(rv_3909, V.Undef, ((V)((a_4108 + da_4109)))), RZ_3894), Call(sh_3911, V.Undef, ((V)(a_4108)), ((V)(b_4102)), Add(Call(rv_3909, V.Undef, ((V)(a_4108))), ((V)(len_4110))), Add(RZ_3894, ((V)(len_4110)))), Call(nrm_3912, V.Undef, ((V)(a_4108)), ((V)(b_4102))), ((V)(len_4110)), GetLen(sp_3917)));
j_4106++;
}
}
return default;
}, 1, "", true));
return Lit(ref _sh[34], _ln[34], A_3913, B_3914, G_3915, QN_3916, InvokeC(sp_3917, "map", ref _mc3920[296], Fn((V _arrowThis4122, int _argc4115, V s_4121, V _a4118, V _a4119, V _a4120, V[] _rest4116) => {
IC[] _ic4123 = _ic;
return Object_assign(s_4121, Lit(ref _sh[33], _ln[33], ((V)((Hypot((ToNum(GetI(GetC(s_4121, "b2", ref _ic4123[1878]), 0)) - ToNum(GetI(GetC(s_4121, "b1", ref _ic4123[1879]), 0))), (ToNum(GetI(GetC(s_4121, "b2", ref _ic4123[1880]), 1)) - ToNum(GetI(GetC(s_4121, "b1", ref _ic4123[1881]), 1))), (ToNum(GetI(GetC(s_4121, "b2", ref _ic4123[1882]), 2)) - ToNum(GetI(GetC(s_4121, "b1", ref _ic4123[1883]), 2)))) / 2D)))));
}, 1, "", true)));
return default;
}, 1, "hogBuild", false);
loop_80 = Fn((V _self4124, int _argc4125, V now_4131, V _a4128, V _a4129, V _a4130, V[] _rest4126) => {
MC[] _mc4149 = _mc;
IC[] _ic4137 = _ic;
V SP_4132 = default;
V N_4133 = default;
double F_4134 = 0;
double j_4135 = 0;
V c0_4136 = default;
if (_self4124.IsNullish) _self4124 = GlobalV;
SP_4132 = GetC(GV("window", ref _ic4137[1884]), "SquishPerf", ref _ic4137[1885]);
if (Truthy((SP_4132 is var _t4138 && !Truthy(_t4138) ? _t4138 : GetC(SP_4132, "freeze", ref _ic4137[1886])))) {
V back_4139 = default;
if (Truthy(raf_77)) {
Call(GV("cancelAnimationFrame", ref _ic4137[1887]), V.Undef, raf_77);
}
raf_77 = ((V)(0D));
last_78 = now_4131;
Call(GV("clearTimeout", ref _ic4137[1890]), V.Undef, GetC(loop_80, "fz", ref _ic4137[1889]));
back_4139 = Fn((V _arrowThis4146, int _argc4140, V _a4142, V _a4143, V _a4144, V _a4145, V[] _rest4141) => {
IC[] _ic4147 = _ic;
if (Truthy(GetC(SP_4132, "freeze", ref _ic4147[1891]))) {
SetC(loop_80, "fz", Call(GV("setTimeout", ref _ic4147[1892]), V.Undef, back_4139, ((V)(120D))), ref _ic4147[1893]);
return default;
}
if (Truthy(((!(Truthy(raf_77)) ? V.True : V.False) is var _t4148 && !Truthy(_t4148) ? _t4148 : GetC(ALL_76, "size", ref _ic4147[1894])))) {
raf_77 = Call(GV("requestAnimationFrame", ref _ic4147[1895]), V.Undef, loop_80);
}
return default;
}, 0, "", true);
SetC(loop_80, "fz", Call(GV("setTimeout", ref _ic4137[1896]), V.Undef, back_4139, ((V)(120D))), ref _ic4137[1897]);
return default;
}
raf_77 = (Truthy(GetC(ALL_76, "size", ref _ic4137[1899])) ? Call(GV("requestAnimationFrame", ref _ic4137[1898]), V.Undef, loop_80) : ((V)(0D)));
N_4133 = (Truthy((SP_4132 is var _t4150 && !Truthy(_t4150) ? _t4150 : GetC(SP_4132, "rigStride", ref _ic4137[1900]))) ? InvokeC(SP_4132, "rigStride", ref _mc4149[297]) : ((V)(1D)));
F_4134 = ToNum(SetC(loop_80, "f", ((V)((ToNum(Add((GetC(loop_80, "f", ref _ic4137[1901]) is var _t4151 && Truthy(_t4151) ? _t4151 : ((V)(0D))), ((V)(1D)))) % 997920D))), ref _ic4137[1902]));
j_4135 = 0D;
last_78 = now_4131;
c0_4136 = InvokeC(GV("performance", ref _ic4137[1903]), "now", ref _mc4149[298]);
InvokeC(ALL_76, "forEach", ref _mc4149[301], Fn((V _arrowThis4159, int _argc4152, V I_4158, V _a4155, V _a4156, V _a4157, V[] _rest4153) => {
MC[] _mc4163 = _mc;
IC[] _ic4161 = _ic;
double dt_4160 = 0;
if (Truthy(GetC(I_4158, "sqHold", ref _ic4161[1904]))) {
return default;
}
if (NumTruthy(((j_4135++ + F_4134) % ToNum(N_4133)))) {
return default;
}
if (Truthy((GetC(I_4158, "key", ref _ic4161[1905]) is var _t4162 && !Truthy(_t4162) ? _t4162 : GetC(GV("window", ref _ic4161[1906]), "SquishLazy", ref _ic4161[1907])))) {
InvokeC(GetC(GV("window", ref _ic4161[1909]), "SquishLazy", ref _ic4161[1910]), "need", ref _mc4163[299], GetC(I_4158, "key", ref _ic4161[1908]));
}
dt_4160 = H404(((ToNum(now_4131) - ToNum((GetC(I_4158, "sqT", ref _ic4161[1911]) is var _t4164 && Truthy(_t4164) ? _t4164 : ((V)((ToNum(now_4131) - (16D * ToNum(N_4133)))))))) / 1000D), 0.001, (1D / 20D));
SetC(I_4158, "sqT", now_4131, ref _ic4161[1912]);
try {
Call(tick_67, V.Undef, I_4158, now_4131, ((V)(dt_4160)));
} catch (System.Exception _ex4165) {
V e_4166 = default;
e_4166 = Caught(_ex4165);
if (!(Truthy(GetC(I_4158, "err", ref _ic4161[1913])))) {
SetC(I_4158, "err", ((V)(1D)), ref _ic4161[1914]);
InvokeC(GV("console", ref _ic4161[1915]), "error", ref _mc4163[300], ((V)("RiveRig")), e_4166);
}
}
return default;
}, 1, "", true));
if (Truthy(((SP_4132 is var _t4167 && !Truthy(_t4167) ? _t4167 : GetC(SP_4132, "rigCost", ref _ic4137[1916])) is var _t4168 && !Truthy(_t4168) ? _t4168 : ((V)(j_4135))))) {
InvokeC(SP_4132, "rigCost", ref _mc4149[303], ((V)((ToNum(InvokeC(GV("performance", ref _ic4137[1917]), "now", ref _mc4149[302])) - ToNum(c0_4136)))), N_4133);
}
return default;
}, 1, "loop", false);
rgbOf_89 = FnTup((V _self4169, int _argc4170, V e_4176, V _a4173, V _a4174, V _a4175, V[] _rest4171) => {
MC[] _mc4181 = _mc;
IC[] _ic4179 = _ic;
if (_self4169.IsNullish) _self4169 = GlobalV;
try {
V f_4177 = default;
V m_4178 = default;
f_4177 = (GetC(Call(GV("getComputedStyle", ref _ic4179[1918]), V.Undef, e_4176), "fill", ref _ic4179[1919]) is var _t4180 && Truthy(_t4180) ? _t4180 : ((V)("")));
m_4178 = InvokeC(f_4177, "match", ref _mc4181[304], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_4178)) {
V svg_4182 = default;
V g_4183 = default;
V cs_4184 = default;
svg_4182 = GetC(e_4176, "ownerSVGElement", ref _ic4179[1920]);
g_4183 = (svg_4182 is var _t4185 && !Truthy(_t4185) ? _t4185 : InvokeC(svg_4182, "querySelector", ref _mc4181[305], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_4178, 1)).S("\"]").End()))));
{
double i_4186 = 0;
i_4186 = 0D;
while (true) {
if (!(Truthy(((((i_4186 < 3D) ? V.True : V.False) is var _t4188 && !Truthy(_t4188) ? _t4188 : g_4183) is var _t4189 && !Truthy(_t4189) ? _t4189 : (!(Truthy(InvokeC(g_4183, "querySelector", ref _mc4181[306], ((V)("stop"))))) ? V.True : V.False))))) break;
V hr_4190 = default;
hr_4190 = InvokeC(((InvokeC(g_4183, "getAttribute", ref _mc4181[307], ((V)("href"))) is var _t4191 && Truthy(_t4191) ? _t4191 : InvokeC(g_4183, "getAttribute", ref _mc4181[308], ((V)("xlink:href")))) is var _t4192 && Truthy(_t4192) ? _t4192 : ((V)(""))), "slice", ref _mc4181[309], ((V)(1D)));
g_4183 = (Truthy(hr_4190) ? InvokeC(svg_4182, "querySelector", ref _mc4181[310], ((V)(JsStrBuf.Begin().S("[id=\"").V(hr_4190).S("\"]").End()))) : V.Null);
i_4186++;
}
}
cs_4184 = (Truthy(g_4183) ? InvokeC(InvokeC(new ArrBuilder().Spread(InvokeC(g_4183, "querySelectorAll", ref _mc4181[311], ((V)("stop")))).V, "map", ref _mc4181[312], FnTup((V _arrowThis4200, int _argc4193, V s_4199, V _a4196, V _a4197, V _a4198, V[] _rest4194) => {
IC[] _ic4201 = _ic;
return CallT(rgbP_88, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic4201[1922]), V.Undef, s_4199), "stopColor", ref _ic4201[1923]));
}, 1, "", true)), "filter", ref _mc4181[313], GV("Boolean", ref _ic4179[1921])) : Arr());
if (!(Truthy(GetLen(cs_4184)))) {
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc4181[315], Fn((V _arrowThis4209, int _argc4202, V i_4208, V _a4205, V _a4206, V _a4207, V[] _rest4203) => {
MC[] _mc4219 = _mc;
return ((V)((ToNum(InvokeC(cs_4184, "reduce", ref _mc4219[314], Fn((V _arrowThis4218, int _argc4210, V a_4216, V c_4217, V _a4214, V _a4215, V[] _rest4211) => {
return Add(a_4216, GetK(c_4217, i_4208));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(cs_4184)))));
}, 1, "", true)));
}
return Tup.Of((Call(rgbP_88, V.Undef, f_4177) is var _t4220 && Truthy(_t4220) ? _t4220 : Arr(((V)(200D)), ((V)(140D)), ((V)(100D)))));
} catch (System.Exception _ex4221) {
V x_4222 = default;
x_4222 = Caught(_ex4221);
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return default;
}, 1, "rgbOf", false);
hsl_90 = FnTup((V _self4223, int _argc4224, V _a4226, V _a4227, V _a4228, V _a4229, V[] _rest4225) => {
double mx_4237 = 0;
double mn_4238 = 0;
double l_4239 = 0;
double h_4240 = 0;
double s_4241 = 0;
V r_4232 = default;
V g_4234 = default;
V b_4236 = default;
if (_self4223.IsNullish) _self4223 = GlobalV;
{ V _t4230 = ListOf(_a4226);
{ V _t4231 = GetIdx(_t4230, 0D);
r_4232 = _t4231; }
{ V _t4233 = GetIdx(_t4230, 1D);
g_4234 = _t4233; }
{ V _t4235 = GetIdx(_t4230, 2D);
b_4236 = _t4235; }
}
r_4232 = ((V)((ToNum(r_4232) / 255D)));
g_4234 = ((V)((ToNum(g_4234) / 255D)));
b_4236 = ((V)((ToNum(b_4236) / 255D)));
mx_4237 = Max(ToNum(r_4232), ToNum(g_4234), ToNum(b_4236));
mn_4238 = Min(ToNum(r_4232), ToNum(g_4234), ToNum(b_4236));
l_4239 = ((mx_4237 + mn_4238) / 2D);
h_4240 = 0D;
s_4241 = 0D;
if ((mx_4237 != mn_4238)) {
double d_4242 = 0;
d_4242 = (mx_4237 - mn_4238);
s_4241 = ((l_4239 > 0.5) ? (d_4242 / ((2D - mx_4237) - mn_4238)) : (d_4242 / (mx_4237 + mn_4238)));
h_4240 = (SEqN(r_4232, mx_4237) ? (((ToNum(g_4234) - ToNum(b_4236)) / d_4242) + (Lt(g_4234, b_4236) ? 6D : 0D)) : (SEqN(g_4234, mx_4237) ? (((ToNum(b_4236) - ToNum(r_4232)) / d_4242) + 2D) : (((ToNum(r_4232) - ToNum(g_4234)) / d_4242) + 4D)));
h_4240 = (h_4240 / 6D);
}
return new Tup(((V)(h_4240)), ((V)(s_4241)), ((V)(l_4239)));
return default;
}, 1, "hsl", false);
hex_91 = Fn((V _self4243, int _argc4244, V _a4246, V _a4247, V _a4248, V _a4249, V[] _rest4245) => {
MC[] _mc4277 = _mc;
V f_4257 = default;
V h_4252 = default;
V s_4254 = default;
V l_4256 = default;
if (_self4243.IsNullish) _self4243 = GlobalV;
{ V _t4250 = ListOf(_a4246);
{ V _t4251 = GetIdx(_t4250, 0D);
h_4252 = _t4251; }
{ V _t4253 = GetIdx(_t4250, 1D);
s_4254 = _t4253; }
{ V _t4255 = GetIdx(_t4250, 2D);
l_4256 = _t4255; }
}
f_4257 = Fn((V _arrowThis4265, int _argc4258, V n_4264, V _a4261, V _a4262, V _a4263, V[] _rest4259) => {
double k_4266 = 0;
double a_4267 = 0;
k_4266 = (ToNum(Add(n_4264, ((V)((ToNum(h_4252) * 12D))))) % 12D);
a_4267 = (ToNum(s_4254) * Min(ToNum(l_4256), (1D - ToNum(l_4256))));
return ((V)(Round((255D * (ToNum(l_4256) - (a_4267 * Max((-1D), Min((k_4266 - 3D), (9D - k_4266), 1D))))))));
return default;
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(Arr(Call(f_4257, V.Undef, ((V)(0D))), Call(f_4257, V.Undef, ((V)(8D))), Call(f_4257, V.Undef, ((V)(4D)))), "map", ref _mc4277[318], Fn((V _arrowThis4275, int _argc4268, V v_4274, V _a4271, V _a4272, V _a4273, V[] _rest4269) => {
MC[] _mc4276 = _mc;
return InvokeC(InvokeC(v_4274, "toString", ref _mc4276[316], ((V)(16D))), "padStart", ref _mc4276[317], ((V)(2D)), ((V)("0")));
}, 1, "", true)), "join", ref _mc4277[319], ((V)("")))).End()));
return default;
}, 1, "hex", false);
lightSrc_95 = Fn((V _self4278, int _argc4279, V I_4285, V k_4286, V _a4283, V _a4284, V[] _rest4280) => {
MC[] _mc4305 = _mc;
IC[] _ic4288 = _ic;
V E_4287 = default;
if (_self4278.IsNullish) _self4278 = GlobalV;
E_4287 = (GetC(I_4285, "E", ref _ic4288[1924]) is var _t4289 && Truthy(_t4289) ? _t4289 : NewObj(0).V);
if (SEqS(k_4286, "head")) {
return GetC(E_4287, "skull", ref _ic4288[1925]);
}
if (SEqS(k_4286, "body")) {
return GetC(E_4287, "body", ref _ic4288[1926]);
}
if (SEqS(k_4286, "mane")) {
return GetC(E_4287, "mane", ref _ic4288[1927]);
}
if (SEqS(k_4286, "tail")) {
return GetC(E_4287, "tailF", ref _ic4288[1928]);
}
if ((SEqS(k_4286, "armL") || SEqS(k_4286, "armR"))) {
return (GetC(E_4287, "arms", ref _ic4288[1929]) is var _t4290 && !Truthy(_t4290) ? _t4290 : GetIdx(GetC(E_4287, "arms", ref _ic4288[1930]), (SEqS(k_4286, "armL") ? 0D : 1D)));
}
if ((SEqS(k_4286, "footL") || SEqS(k_4286, "footR"))) {
return ((GetC(E_4287, "feet", ref _ic4288[1931]) is var _t4291 && !Truthy(_t4291) ? _t4291 : GetIdx(GetC(E_4287, "feet", ref _ic4288[1932]), (SEqS(k_4286, "footL") ? 0D : 1D))) is var _t4292 && !Truthy(_t4292) ? _t4292 : GetC(GetIdx(GetC(E_4287, "feet", ref _ic4288[1933]), (SEqS(k_4286, "footL") ? 0D : 1D)), "f", ref _ic4288[1934]));
}
if ((SEqS(k_4286, "earL") || SEqS(k_4286, "earR"))) {
V e_4293 = default;
e_4293 = InvokeC((GetC(E_4287, "ears", ref _ic4288[1939]) is var _t4304 && Truthy(_t4304) ? _t4304 : Arr()), "find", ref _mc4305[320], Fn((V _arrowThis4301, int _argc4294, V x_4300, V _a4297, V _a4298, V _a4299, V[] _rest4295) => {
IC[] _ic4302 = _ic;
return (GetC(x_4300, "o", ref _ic4302[1935]) is var _t4303 && !Truthy(_t4303) ? _t4303 : (SEq(GetC(GetC(x_4300, "o", ref _ic4302[1936]), "parentNode", ref _ic4302[1937]), GetK(GetC(I_4285, "pg", ref _ic4302[1938]), k_4286)) ? V.True : V.False));
}, 1, "", true));
return (e_4293 is var _t4306 && !Truthy(_t4306) ? _t4306 : GetC(e_4293, "o", ref _ic4288[1940]));
}
return V.Null;
return default;
}, 2, "lightSrc", false);
applyLook_97 = Fn((V _self4307, int _argc4308, V I_4314, V _a4311, V _a4312, V _a4313, V[] _rest4309) => {
MC[] _mc4322 = _mc;
IC[] _ic4317 = _ic;
V LK_4315 = default;
V L_4316 = default;
if (_self4307.IsNullish) _self4307 = GlobalV;
LK_4315 = (!GetC(I_4314, "lookM", ref _ic4317[1942]).IsNullish ? GetC(I_4314, "lookM", ref _ic4317[1941]) : ((V)(LOOK_87)));
L_4316 = (Truthy(LK_4315) ? Object_assign(NewObj(0).V, (GetC(I_4314, "sceneL", ref _ic4317[1943]) is var _t4318 && Truthy(_t4318) ? _t4318 : LOOK0_85), (GetK(MODES_86, LK_4315) is var _t4319 && Truthy(_t4319) ? _t4319 : NewObj(0).V)) : V.Null);
if (Truthy((L_4316 is var _t4320 && !Truthy(_t4320) ? _t4320 : (SEq(GetC(L_4316, "lineC", ref _ic4317[1944]), V.Null) ? V.True : V.False)))) {
Delete(L_4316, "lineC");
}
if (Truthy(((L_4316 is var _t4321 && !Truthy(_t4321) ? _t4321 : (GetC(L_4316, "face", ref _ic4317[1945]).IsNullish ? V.True : V.False)) is var _t4323 && !Truthy(_t4323) ? _t4323 : InvokeC(FACE_96, "has", ref _mc4322[321], GetC(I_4314, "key", ref _ic4317[1946]))))) {
SetC(L_4316, "face", InvokeC(FACE_96, "get", ref _mc4322[322], GetC(I_4314, "key", ref _ic4317[1947])), ref _ic4317[1948]);
}
SetC(I_4314, "curL", L_4316, ref _ic4317[1949]);
if (Truthy(GetC(I_4314, "root", ref _ic4317[1950]))) {
Call(setLight_104, V.Undef, I_4314, L_4316);
}
SetC(I_4314, "olDirty", ((V)(1D)), ref _ic4317[1951]);
return default;
}, 1, "applyLook", false);
faceLines_98 = Fn((V _self4324, int _argc4325, V I_4331, V L_4332, V _a4329, V _a4330, V[] _rest4326) => {
MC[] _mc4361 = _mc;
IC[] _ic4337 = _ic;
V E_4333 = default;
V fw_4334 = default;
V NS_4335 = default;
V one_4336 = default;
if (_self4324.IsNullish) _self4324 = GlobalV;
E_4333 = (GetC(I_4331, "E", ref _ic4337[1952]) is var _t4338 && Truthy(_t4338) ? _t4338 : NewObj(0).V);
fw_4334 = ((L_4332 is var _t4339 && !Truthy(_t4339) ? _t4339 : GetC(L_4332, "face", ref _ic4337[1953])) is var _t4340 && Truthy(_t4340) ? _t4340 : ((V)(0D)));
NS_4335 = ((V)("http://www.w3.org/2000/svg"));
SetC(I_4331, "faceW", fw_4334, ref _ic4337[1954]);
one_4336 = Fn((V _arrowThis4349, int _argc4341, V e_4347, V w_4348, V _a4345, V _a4346, V[] _rest4342) => {
MC[] _mc4350 = _mc;
if (!(Truthy(e_4347))) {
return default;
}
if (Truthy(fw_4334)) {
InvokeC(e_4347, "setAttribute", ref _mc4350[323], ((V)("stroke")), Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, e_4347)));
InvokeC(e_4347, "setAttribute", ref _mc4350[324], ((V)("stroke-width")), ((V)(H408(ToNum(w_4348)))));
InvokeC(e_4347, "setAttribute", ref _mc4350[325], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4347, "setAttribute", ref _mc4350[326], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4350[328], Fn((V _arrowThis4358, int _argc4351, V a_4357, V _a4354, V _a4355, V _a4356, V[] _rest4352) => {
MC[] _mc4359 = _mc;
return InvokeC(e_4347, "removeAttribute", ref _mc4359[327], a_4357);
}, 1, "", true));
}
return default;
}, 2, "", true);
Call(one_4336, V.Undef, GetC(E_4333, "nose", ref _ic4337[1955]), ((V)((ToNum(fw_4334) * 1.7))));
Call(one_4336, V.Undef, GetC(E_4333, "mopen", ref _ic4337[1956]), ((V)((ToNum(fw_4334) * 1.7))));
if (Truthy(GetC(E_4333, "muzzle", ref _ic4337[1957]))) {
Call(one_4336, V.Undef, GetC(E_4333, "muzzle", ref _ic4337[1958]), ((V)((ToNum(fw_4334) * 1.6))));
if (Truthy(fw_4334)) {
InvokeC(GetC(E_4333, "muzzle", ref _ic4337[1961]), "setAttribute", ref _mc4361[329], ((V)("stroke")), Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, (GetC(E_4333, "skull", ref _ic4337[1959]) is var _t4360 && Truthy(_t4360) ? _t4360 : GetC(E_4333, "muzzle", ref _ic4337[1960])))));
InvokeC(GetC(E_4333, "muzzle", ref _ic4337[1962]), "setAttribute", ref _mc4361[330], ((V)("stroke-opacity")), ((V)("0.5")));
} else {
InvokeC(GetC(E_4333, "muzzle", ref _ic4337[1963]), "removeAttribute", ref _mc4361[331], ((V)("stroke-opacity")));
}
}
if (Truthy(GetC(E_4333, "mouth", ref _ic4337[1964]))) {
if (GetC(I_4331, "mouthW0", ref _ic4337[1965]).IsNullish) {
SetC(I_4331, "mouthW0", (InvokeC(GetC(E_4333, "mouth", ref _ic4337[1966]), "getAttribute", ref _mc4361[332], ((V)("stroke-width"))) is var _t4362 && Truthy(_t4362) ? _t4362 : ((V)("1.2"))), ref _ic4337[1967]);
}
InvokeC(GetC(E_4333, "mouth", ref _ic4337[1971]), "setAttribute", ref _mc4361[333], ((V)("stroke-width")), (Truthy(fw_4334) ? ((V)(H408(Max(ToNum(GetC(I_4331, "mouthW0", ref _ic4337[1968])), (ToNum(GetC(I_4331, "mouthW0", ref _ic4337[1969])) + (ToNum(fw_4334) * 0.55)))))) : GetC(I_4331, "mouthW0", ref _ic4337[1970])));
}
InvokeC((GetC(E_4333, "eyes", ref _ic4337[1985]) is var _t4387 && Truthy(_t4387) ? _t4387 : Arr()), "forEach", ref _mc4361[339], Fn((V _arrowThis4370, int _argc4363, V o_4369, V _a4366, V _a4367, V _a4368, V[] _rest4364) => {
MC[] _mc4373 = _mc;
IC[] _ic4371 = _ic;
if (!(Truthy(GetC(o_4369, "e", ref _ic4371[1972])))) {
return default;
}
if (Truthy(((!(Truthy(GetC(o_4369, "ring", ref _ic4371[1973]))) ? V.True : V.False) is var _t4372 && !Truthy(_t4372) ? _t4372 : fw_4334))) {
SetC(o_4369, "ring", InvokeC(GV("document", ref _ic4371[1974]), "createElementNS", ref _mc4373[334], NS_4335, ((V)("path"))), ref _ic4371[1975]);
InvokeC(Arr(((V)("fill")), ((V)("none")), ((V)("stroke-linecap")), ((V)("round")), ((V)("stroke-linejoin")), ((V)("round")), ((V)("pointer-events")), ((V)("none")), ((V)("data-lt")), ((V)("1"))), "reduce", ref _mc4373[336], Fn((V _arrowThis4384, int _argc4374, V k_4380, V v_4381, V i_4382, V a_4383, V[] _rest4375) => {
MC[] _mc4386 = _mc;
IC[] _ic4385 = _ic;
if (NumTruthy((ToNum(i_4382) % 2D))) {
InvokeC(GetC(o_4369, "ring", ref _ic4385[1976]), "setAttribute", ref _mc4386[335], GetIdx(a_4383, (ToNum(i_4382) - 1D)), v_4381);
}
return k_4380;
return default;
}, 4, "", true), ((V)(0D)));
InvokeC(GetC(o_4369, "e", ref _ic4371[1978]), "before", ref _mc4373[337], GetC(o_4369, "ring", ref _ic4371[1977]));
SetC(o_4369, "ringD", V.Null, ref _ic4371[1979]);
}
if (Truthy(GetC(o_4369, "ring", ref _ic4371[1980]))) {
SetC(GetC(GetC(o_4369, "ring", ref _ic4371[1981]), "style", ref _ic4371[1982]), "display", ((V)((Truthy(fw_4334) ? "" : "none"))), ref _ic4371[1983]);
InvokeC(GetC(o_4369, "ring", ref _ic4371[1984]), "setAttribute", ref _mc4373[338], ((V)("stroke")), ((V)("#1c1024")));
}
return default;
}, 1, "", true));
return default;
}, 2, "faceLines", false);
sqSvgPt_99 = Fn((V _self4388, int _argc4389, V e_4395, V x_4396, V y_4397, V _a4394, V[] _rest4390) => {
MC[] _mc4401 = _mc;
IC[] _ic4400 = _ic;
V s_4398 = default;
V q_4399 = default;
if (_self4388.IsNullish) _self4388 = GlobalV;
s_4398 = GetC(e_4395, "ownerSVGElement", ref _ic4400[1986]);
if ((!(Truthy(s_4398)) || !(Truthy(GetC(s_4398, "createSVGPoint", ref _ic4400[1987]))))) {
return New(GV("DOMPoint", ref _ic4400[1988]), x_4396, y_4397);
}
q_4399 = InvokeC(s_4398, "createSVGPoint", ref _mc4401[340]);
SetC(q_4399, "x", x_4396, ref _ic4400[1989]);
SetC(q_4399, "y", y_4397, ref _ic4400[1990]);
return q_4399;
return default;
}, 3, "sqSvgPt", false);
outlineEls_100 = Fn((V _self4402, int _argc4403, V I_4409, V _a4406, V _a4407, V _a4408, V[] _rest4404) => {
MC[] _mc4434 = _mc;
IC[] _ic4432 = _ic;
V root_4410 = default;
V els_4411 = default;
V info_4412 = default;
V all_4413 = default;
V late_4414 = default;
V tubes_4415 = default;
V filledT_4416 = default;
V rb_4417 = default;
double RA_4418 = 0;
V each_4419 = default;
V RSE_4420 = default;
V PART_4421 = default;
V roleOf_4422 = default;
V footOf_4423 = default;
V BE_4424 = default;
V fillA_4425 = default;
V @out_4426 = default;
V R0_4427 = default;
V rs_4428 = default;
V grp_4429 = default;
double ci_4430 = 0;
V tb_4431 = default;
if (_self4402.IsNullish) _self4402 = GlobalV;
root_4410 = (GetC(I_4409, "root", ref _ic4432[1991]) is var _t4433 && Truthy(_t4433) ? _t4433 : GetC(I_4409, "art", ref _ic4432[1992]));
if (((!(Truthy(root_4410)) || !(Truthy(GetC(root_4410, "getCTM", ref _ic4432[1993])))) || !(Truthy(InvokeC(root_4410, "getCTM", ref _mc4434[341]))))) {
return V.Null;
}
els_4411 = InvokeC(new ArrBuilder().Spread(InvokeC(root_4410, "querySelectorAll", ref _mc4434[343], ((V)("path,ellipse,circle,rect,polygon")))).V, "filter", ref _mc4434[344], Fn((V _arrowThis4442, int _argc4435, V e_4441, V _a4438, V _a4439, V _a4440, V[] _rest4436) => {
MC[] _mc4443 = _mc;
return (!(Truthy(InvokeC(e_4441, "closest", ref _mc4443[342], ((V)("defs,clipPath,mask,pattern,[data-lt],[data-nol]"))))) ? V.True : V.False);
}, 1, "", true));
info_4412 = Arr();
all_4413 = Arr();
late_4414 = Arr();
tubes_4415 = Arr();
filledT_4416 = New(GV("Set", ref _ic4432[1994]));
rb_4417 = InvokeC(root_4410, "getBoundingClientRect", ref _mc4434[345]);
RA_4418 = Max(1D, (ToNum(GetC(rb_4417, "width", ref _ic4432[1995])) * ToNum(GetC(rb_4417, "height", ref _ic4432[1996]))));
each_4419 = Arr();
RSE_4420 = Call(Fn((V _arrowThis4451, int _argc4444, V q_4450, V _a4447, V _a4448, V _a4449, V[] _rest4445) => {
IC[] _ic4452 = _ic;
return (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(q_4450, "a", ref _ic4452[1997])) * ToNum(GetC(q_4450, "d", ref _ic4452[1998]))) - (ToNum(GetC(q_4450, "b", ref _ic4452[1999])) * ToNum(GetC(q_4450, "c", ref _ic4452[2000])))))))) is var _t4453 && Truthy(_t4453) ? _t4453 : ((V)(1D)));
}, 1, "", true), V.Undef, InvokeC(root_4410, "getCTM", ref _mc4434[346]));
PART_4421 = New(GV("Set", ref _ic4432[2001]), Arr(((V)("head")), ((V)("arm")), ((V)("hand")), ((V)("foot")), ((V)("leg")), ((V)("wing")), ((V)("tail")), ((V)("earF")), ((V)("earP")), ((V)("pup"))));
roleOf_4422 = New(GV("Map", ref _ic4432[2002]));
InvokeC((GetC(I_4409, "items", ref _ic4432[2007]) is var _t4466 && Truthy(_t4466) ? _t4466 : Arr()), "forEach", ref _mc4434[350], Fn((V _arrowThis4461, int _argc4454, V q_4460, V _a4457, V _a4458, V _a4459, V[] _rest4455) => {
MC[] _mc4464 = _mc;
IC[] _ic4462 = _ic;
if (Truthy((q_4460 is var _t4463 && !Truthy(_t4463) ? _t4463 : GetC(q_4460, "e", ref _ic4462[2003])))) {
InvokeC(roleOf_4422, "set", ref _mc4464[349], GetC(q_4460, "e", ref _ic4462[2004]), (InvokeC(PART_4421, "has", ref _mc4464[347], GetC(q_4460, "role", ref _ic4462[2005])) is var _t4465 && Truthy(_t4465) ? _t4465 : InvokeC(PART_4421, "has", ref _mc4464[348], GetC(q_4460, "pet", ref _ic4462[2006]))));
}
return default;
}, 1, "", true));
footOf_4423 = New(GV("Map", ref _ic4432[2008]));
BE_4424 = ((!(Truthy(GetC(I_4409, "generic", ref _ic4432[2009]))) ? V.True : V.False) is var _t4467 && !Truthy(_t4467) ? _t4467 : GetC(I_4409, "E", ref _ic4432[2010]));
if (Truthy(BE_4424)) {
InvokeC(InvokeC(Arr(GetC(BE_4424, "skull", ref _ic4432[2014]), GetC(BE_4424, "tailF", ref _ic4432[2015])), "concat", ref _mc4434[353], (GetC(BE_4424, "arms", ref _ic4432[2011]) is var _t4477 && Truthy(_t4477) ? _t4477 : Arr()), InvokeC((GetC(BE_4424, "ears", ref _ic4432[2013]) is var _t4488 && Truthy(_t4488) ? _t4488 : Arr()), "map", ref _mc4434[352], Fn((V _arrowThis4485, int _argc4478, V x_4484, V _a4481, V _a4482, V _a4483, V[] _rest4479) => {
IC[] _ic4486 = _ic;
return (x_4484 is var _t4487 && !Truthy(_t4487) ? _t4487 : GetC(x_4484, "o", ref _ic4486[2012]));
}, 1, "", true))), "forEach", ref _mc4434[354], Fn((V _arrowThis4475, int _argc4468, V e_4474, V _a4471, V _a4472, V _a4473, V[] _rest4469) => {
MC[] _mc4476 = _mc;
if (Truthy(e_4474)) {
InvokeC(roleOf_4422, "set", ref _mc4476[351], e_4474, (true ? V.True : V.False));
}
return default;
}, 1, "", true));
InvokeC((GetC(BE_4424, "feet", ref _ic4432[2019]) is var _t4501 && Truthy(_t4501) ? _t4501 : Arr()), "forEach", ref _mc4434[357], Fn((V _arrowThis4497, int _argc4489, V f_4495, V i_4496, V _a4493, V _a4494, V[] _rest4490) => {
MC[] _mc4500 = _mc;
IC[] _ic4498 = _ic;
if (Truthy((f_4495 is var _t4499 && !Truthy(_t4499) ? _t4499 : GetC(f_4495, "f", ref _ic4498[2016])))) {
InvokeC(roleOf_4422, "set", ref _mc4500[355], GetC(f_4495, "f", ref _ic4498[2017]), (true ? V.True : V.False));
InvokeC(footOf_4423, "set", ref _mc4500[356], GetC(f_4495, "f", ref _ic4498[2018]), ((V)((Truthy(i_4496) ? "footR" : "footL"))));
}
return default;
}, 2, "", true));
if (Truthy(GetC(BE_4424, "collar", ref _ic4432[2020]))) {
InvokeC(roleOf_4422, "set", ref _mc4434[358], GetC(BE_4424, "collar", ref _ic4432[2021]), (true ? V.True : V.False));
}
}
fillA_4425 = Fn((V _arrowThis4510, int _argc4502, V e_4508, V cs_4509, V _a4506, V _a4507, V[] _rest4503) => {
MC[] _mc4515 = _mc;
IC[] _ic4513 = _ic;
double a_4511 = 0;
V m_4512 = default;
a_4511 = ToNum(GetC(cs_4509, "fillOpacity", ref _ic4513[2022]));
m_4512 = InvokeC((GetC(cs_4509, "fill", ref _ic4513[2023]) is var _t4514 && Truthy(_t4514) ? _t4514 : ((V)(""))), "match", ref _mc4515[359], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_4512)) {
V svg_4516 = default;
V g_4517 = default;
V st_4518 = default;
svg_4516 = GetC(e_4508, "ownerSVGElement", ref _ic4513[2024]);
g_4517 = (svg_4516 is var _t4519 && !Truthy(_t4519) ? _t4519 : InvokeC(svg_4516, "querySelector", ref _mc4515[360], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_4512, 1)).S("\"]").End()))));
st_4518 = (Truthy(g_4517) ? new ArrBuilder().Spread(InvokeC(g_4517, "querySelectorAll", ref _mc4515[361], ((V)("stop")))).V : Arr());
if (Truthy(GetLen(st_4518))) {
a_4511 = (a_4511 * (ToNum(InvokeC(st_4518, "reduce", ref _mc4515[362], Fn((V _arrowThis4528, int _argc4520, V t_4526, V x_4527, V _a4524, V _a4525, V[] _rest4521) => {
IC[] _ic4529 = _ic;
return Add(t_4526, ((V)(ToNum(GetC(Call(GV("getComputedStyle", ref _ic4529[2025]), V.Undef, x_4527), "stopOpacity", ref _ic4529[2026])))));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(st_4518))));
}
}
return ((V)(a_4511));
return default;
}, 2, "", true);
InvokeC(els_4411, "forEach", ref _mc4434[383], Fn((V _arrowThis4537, int _argc4530, V e_4536, V _a4533, V _a4534, V _a4535, V[] _rest4531) => {
MC[] _mc4553 = _mc;
IC[] _ic4549 = _ic;
V cs_4538 = default;
double op_4539 = 0;
V cl_4540 = default;
V a_4541 = default;
V hid_4542 = default;
V ctm_4543 = default;
double fa_4544 = 0;
V it_4545 = default;
V olg_4546 = default;
V ss_4547 = default;
V r_4548 = default;
cs_4538 = Call(GV("getComputedStyle", ref _ic4549[2027]), V.Undef, e_4536);
if ((!(Truthy(GetC(cs_4538, "fill", ref _ic4549[2028]))) || SEqS(GetC(cs_4538, "fill", ref _ic4549[2029]), "none"))) {
if (Truthy(((((((SEqS(GetC(e_4536, "tagName", ref _ic4549[2030]), "path") ? V.True : V.False) is var _t4550 && !Truthy(_t4550) ? _t4550 : GetC(cs_4538, "stroke", ref _ic4549[2031])) is var _t4551 && !Truthy(_t4551) ? _t4551 : (!SEqS(GetC(cs_4538, "stroke", ref _ic4549[2032]), "none") ? V.True : V.False)) is var _t4552 && !Truthy(_t4552) ? _t4552 : ((!(Truthy(GetC(cs_4538, "strokeDasharray", ref _ic4549[2033]))) || SEqS(GetC(cs_4538, "strokeDasharray", ref _ic4549[2034]), "none")) ? V.True : V.False)) is var _t4554 && !Truthy(_t4554) ? _t4554 : (!(Truthy(InvokeC(e_4536, "getAttribute", ref _mc4553[363], ((V)("clip-path"))))) ? V.True : V.False)) is var _t4555 && !Truthy(_t4555) ? _t4555 : (!(Truthy(InvokeC(e_4536, "getAttribute", ref _mc4553[364], ((V)("mask"))))) ? V.True : V.False)))) {
PushC(tubes_4415, ref _mc4553[365], e_4536);
}
return default;
}
if (SEqS(GetC(cs_4538, "visibility", ref _ic4549[2035]), "hidden")) {
return default;
}
op_4539 = (SEqS(GetC(cs_4538, "display", ref _ic4549[2037]), "none") ? 0D : ToNum(GetC(cs_4538, "opacity", ref _ic4549[2036])));
cl_4540 = (!(!(Truthy((InvokeC(e_4536, "getAttribute", ref _mc4553[366], ((V)("clip-path"))) is var _t4556 && Truthy(_t4556) ? _t4556 : InvokeC(e_4536, "getAttribute", ref _mc4553[367], ((V)("mask"))))))) ? V.True : V.False);
a_4541 = GetC(e_4536, "parentNode", ref _ic4549[2038]);
hid_4542 = (SEqS(GetC(cs_4538, "display", ref _ic4549[2039]), "none") ? V.True : V.False);
while (Truthy(((a_4541 is var _t4557 && !Truthy(_t4557) ? _t4557 : (!SEq(a_4541, root_4410) ? V.True : V.False)) is var _t4558 && !Truthy(_t4558) ? _t4558 : (SEqN(GetC(a_4541, "nodeType", ref _ic4549[2040]), 1D) ? V.True : V.False)))) {
V s2_4559 = default;
if (Truthy((((InvokeC(a_4541, "getAttribute", ref _mc4553[368], ((V)("clip-path"))) is var _t4560 && Truthy(_t4560) ? _t4560 : InvokeC(a_4541, "getAttribute", ref _mc4553[369], ((V)("mask")))) is var _t4563 && !Truthy(_t4563) ? _t4563 : (!(Truthy(((BE_4424 is var _t4561 && !Truthy(_t4561) ? _t4561 : InvokeC(roleOf_4422, "get", ref _mc4553[370], e_4536)) is var _t4562 && !Truthy(_t4562) ? _t4562 : (SEq(GetC(a_4541, "parentNode", ref _ic4549[2041]), root_4410) ? V.True : V.False)))) ? V.True : V.False)) is var _t4565 && !Truthy(_t4565) ? _t4565 : (!(Truthy((InvokeC(roleOf_4422, "get", ref _mc4553[371], e_4536) is var _t4564 && !Truthy(_t4564) ? _t4564 : InvokeC(a_4541, "hasAttribute", ref _mc4553[372], ((V)("data-olm")))))) ? V.True : V.False)))) {
cl_4540 = (true ? V.True : V.False);
}
s2_4559 = Call(GV("getComputedStyle", ref _ic4549[2042]), V.Undef, a_4541);
if (SEqS(GetC(s2_4559, "display", ref _ic4549[2043]), "none")) {
hid_4542 = (true ? V.True : V.False);
break;
}
op_4539 = (op_4539 * ToNum(GetC(s2_4559, "opacity", ref _ic4549[2044])));
a_4541 = GetC(a_4541, "parentNode", ref _ic4549[2045]);
}
if (Truthy((hid_4542 is var _t4566 && Truthy(_t4566) ? _t4566 : ((op_4539 < 0.5) ? V.True : V.False)))) {
if (!(Truthy(cl_4540))) {
PushC(late_4414, ref _mc4553[373], e_4536);
}
return default;
}
ctm_4543 = InvokeC(e_4536, "getCTM", ref _mc4553[374]);
if (!(Truthy(ctm_4543))) {
return default;
}
fa_4544 = (ToNum(Call(fillA_4425, V.Undef, e_4536, cs_4538)) * op_4539);
it_4545 = Lit(ref _sh[35], _ln[35], e_4536, ctm_4543, InvokeC(ctm_4543, "inverse", ref _mc4553[375]), GetLen(all_4413));
if ((fa_4544 >= 0.35)) {
PushC(all_4413, ref _mc4553[376], it_4545);
}
olg_4546 = ((!(Truthy(cl_4540)) ? V.True : V.False) is var _t4567 && !Truthy(_t4567) ? _t4567 : InvokeC(e_4536, "closest", ref _mc4553[377], ((V)("[data-ol]"))));
if (Truthy((olg_4546 is var _t4568 && !Truthy(_t4568) ? _t4568 : ((fa_4544 >= 0.6) ? V.True : V.False)))) {
PushC(each_4419, ref _mc4553[380], Lit(ref _sh[36], _ln[36], e_4536, (Call(rgbP_88, V.Undef, InvokeC(olg_4546, "getAttribute", ref _mc4553[378], ((V)("data-olc")))) is var _t4569 && Truthy(_t4569) ? _t4569 : Call(rgbOf_89, V.Undef, e_4536)), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(ctm_4543, "a", ref _ic4549[2046])) * ToNum(GetC(ctm_4543, "d", ref _ic4549[2047]))) - (ToNum(GetC(ctm_4543, "b", ref _ic4549[2048])) * ToNum(GetC(ctm_4543, "c", ref _ic4549[2049])))))) / ToNum(RSE_4420)))) is var _t4570 && Truthy(_t4570) ? _t4570 : ((V)(1D))), (true ? V.True : V.False), (((V)(ToNum(InvokeC(olg_4546, "getAttribute", ref _mc4553[379], ((V)("data-ol")))))) is var _t4571 && Truthy(_t4571) ? _t4571 : ((V)(1D)))));
return default;
}
ss_4547 = (((((!(Truthy(cl_4540)) && (fa_4544 >= 0.6)) ? V.True : V.False) is var _t4572 && !Truthy(_t4572) ? _t4572 : GetC(cs_4538, "stroke", ref _ic4549[2050])) is var _t4573 && !Truthy(_t4573) ? _t4573 : (!SEqS(GetC(cs_4538, "stroke", ref _ic4549[2051]), "none") ? V.True : V.False)) is var _t4574 && !Truthy(_t4574) ? _t4574 : (SEq(GetC(cs_4538, "stroke", ref _ic4549[2052]), GetC(cs_4538, "fill", ref _ic4549[2053])) ? V.True : V.False));
if (Truthy(ss_4547)) {
SetC(it_4545, "ss", ((V)(1D)), ref _ic4549[2054]);
}
if (Truthy(((cl_4540 is var _t4575 && Truthy(_t4575) ? _t4575 : ((fa_4544 < 0.6) ? V.True : V.False)) is var _t4578 && Truthy(_t4578) ? _t4578 : ((GetC(cs_4538, "stroke", ref _ic4549[2055]) is var _t4576 && !Truthy(_t4576) ? _t4576 : (!SEqS(GetC(cs_4538, "stroke", ref _ic4549[2056]), "none") ? V.True : V.False)) is var _t4577 && !Truthy(_t4577) ? _t4577 : (!(Truthy(ss_4547)) ? V.True : V.False))))) {
return default;
}
r_4548 = InvokeC(e_4536, "getBoundingClientRect", ref _mc4553[381]);
if (((ToNum(GetC(r_4548, "width", ref _ic4549[2057])) * ToNum(GetC(r_4548, "height", ref _ic4549[2058]))) < (RA_4418 * 0.004))) {
return default;
}
PushC(info_4412, ref _mc4553[382], it_4545);
return default;
}, 1, "", true));
@out_4426 = Arr();
R0_4427 = InvokeC(root_4410, "getCTM", ref _mc4434[384]);
rs_4428 = (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(R0_4427, "a", ref _ic4432[2059])) * ToNum(GetC(R0_4427, "d", ref _ic4432[2060]))) - (ToNum(GetC(R0_4427, "b", ref _ic4432[2061])) * ToNum(GetC(R0_4427, "c", ref _ic4432[2062])))))))) is var _t4579 && Truthy(_t4579) ? _t4579 : ((V)(1D)));
InvokeC(info_4412, "forEach", ref _mc4434[398], Fn((V _arrowThis4588, int _argc4580, V it_4586, V i_4587, V _a4584, V _a4585, V[] _rest4581) => {
MC[] _mc4597 = _mc;
IC[] _ic4596 = _ic;
V len_4589 = default;
V bb_4590 = default;
double N_4591 = 0;
double cov_4592 = 0;
V under_4593 = default;
V bx_4594 = default;
V by_4595 = default;
len_4589 = ((V)(0D));
bb_4590 = V.Null;
try {
len_4589 = InvokeC(GetC(it_4586, "e", ref _ic4596[2063]), "getTotalLength", ref _mc4597[385]);
bb_4590 = InvokeC(GetC(it_4586, "e", ref _ic4596[2064]), "getBBox", ref _mc4597[386]);
} catch (System.Exception _ex4598) {
V x_4599 = default;
x_4599 = Caught(_ex4598);

}
if ((!(Truthy(len_4589)) || !(Truthy(bb_4590)))) {
return default;
}
N_4591 = 28D;
cov_4592 = 0D;
under_4593 = InvokeC(all_4413, "slice", ref _mc4597[387], ((V)(0D)), GetC(it_4586, "idx", ref _ic4596[2065]));
bx_4594 = Add(GetC(bb_4590, "x", ref _ic4596[2066]), ((V)((ToNum(GetC(bb_4590, "width", ref _ic4596[2067])) / 2D))));
by_4595 = Add(GetC(bb_4590, "y", ref _ic4596[2068]), ((V)((ToNum(GetC(bb_4590, "height", ref _ic4596[2069])) / 2D))));
{
double j_4600 = 0;
j_4600 = 0D;
while (true) {
if (!((j_4600 < N_4591))) break;
V p0_4602 = default;
double vx_4603 = 0;
double vy_4604 = 0;
V vl_4605 = default;
double nd_4606 = 0;
V sp_4607 = default;
p0_4602 = InvokeC(GetC(it_4586, "e", ref _ic4596[2070]), "getPointAtLength", ref _mc4597[388], ((V)(((ToNum(len_4589) * (j_4600 + 0.5)) / N_4591))));
vx_4603 = (ToNum(bx_4594) - ToNum(GetC(p0_4602, "x", ref _ic4596[2071])));
vy_4604 = (ToNum(by_4595) - ToNum(GetC(p0_4602, "y", ref _ic4596[2072])));
vl_4605 = (((V)(Hypot(vx_4603, vy_4604))) is var _t4608 && Truthy(_t4608) ? _t4608 : ((V)(1D)));
nd_4606 = Min(1.2, (ToNum(vl_4605) * 0.5));
sp_4607 = InvokeC(New(GV("DOMPoint", ref _ic4596[2076]), Add(GetC(p0_4602, "x", ref _ic4596[2074]), ((V)(((vx_4603 / ToNum(vl_4605)) * nd_4606)))), Add(GetC(p0_4602, "y", ref _ic4596[2075]), ((V)(((vy_4604 / ToNum(vl_4605)) * nd_4606))))), "matrixTransform", ref _mc4597[389], GetC(it_4586, "ctm", ref _ic4596[2073]));
{
double k_4609 = 0;
k_4609 = 0D;
while (true) {
if (!(Lt(((V)(k_4609)), GetLen(under_4593)))) break;
V lp_4611 = default;
if (Truthy(((GetC(it_4586, "ss", ref _ic4596[2077]) is var _t4612 && !Truthy(_t4612) ? _t4612 : GetC(GetIdx(under_4593, k_4609), "ss", ref _ic4596[2078])) is var _t4613 && !Truthy(_t4613) ? _t4613 : (SEq(GetC(GetC(GetIdx(under_4593, k_4609), "e", ref _ic4596[2079]), "parentNode", ref _ic4596[2080]), GetC(GetC(it_4586, "e", ref _ic4596[2081]), "parentNode", ref _ic4596[2082])) ? V.True : V.False)))) {
goto _cont4610;
}
lp_4611 = InvokeC(sp_4607, "matrixTransform", ref _mc4597[390], GetC(GetIdx(under_4593, k_4609), "inv", ref _ic4596[2083]));
if (Truthy(InvokeC(GetC(GetIdx(under_4593, k_4609), "e", ref _ic4596[2087]), "isPointInFill", ref _mc4597[391], Call(sqSvgPt_99, V.Undef, GetC(GetIdx(under_4593, k_4609), "e", ref _ic4596[2084]), GetC(lp_4611, "x", ref _ic4596[2085]), GetC(lp_4611, "y", ref _ic4596[2086]))))) {
cov_4592++;
break;
}
_cont4610: ;
k_4609++;
}
}
j_4600++;
}
}
if (Truthy(GetC(it_4586, "ss", ref _ic4596[2088]))) {
if (Truthy(((((cov_4592 / N_4591) < 0.88) ? V.True : V.False) is var _t4614 && Truthy(_t4614) ? _t4614 : InvokeC(roleOf_4422, "get", ref _mc4597[392], GetC(it_4586, "e", ref _ic4596[2089]))))) {
PushC(tubes_4415, ref _mc4597[393], GetC(it_4586, "e", ref _ic4596[2090]));
InvokeC(filledT_4416, "add", ref _mc4597[394], GetC(it_4586, "e", ref _ic4596[2091]));
}
return default;
}
if (Truthy(((((cov_4592 / N_4591) < 0.88) ? V.True : V.False) is var _t4615 && Truthy(_t4615) ? _t4615 : InvokeC(roleOf_4422, "get", ref _mc4597[395], GetC(it_4586, "e", ref _ic4596[2092]))))) {
PushC(@out_4426, ref _mc4597[397], Lit(ref _sh[37], _ln[37], GetC(it_4586, "e", ref _ic4596[2093]), Call(rgbOf_89, V.Undef, GetC(it_4586, "e", ref _ic4596[2094])), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(GetC(it_4586, "ctm", ref _ic4596[2095]), "a", ref _ic4596[2096])) * ToNum(GetC(GetC(it_4586, "ctm", ref _ic4596[2097]), "d", ref _ic4596[2098]))) - (ToNum(GetC(GetC(it_4586, "ctm", ref _ic4596[2099]), "b", ref _ic4596[2100])) * ToNum(GetC(GetC(it_4586, "ctm", ref _ic4596[2101]), "c", ref _ic4596[2102])))))) / ToNum(rs_4428)))) is var _t4616 && Truthy(_t4616) ? _t4616 : ((V)(1D))), (((cov_4592 / N_4591) >= 0.88) ? V.True : V.False), InvokeC(footOf_4423, "get", ref _mc4597[396], GetC(it_4586, "e", ref _ic4596[2103]))));
}
return default;
}, 2, "", true));
grp_4429 = New(GV("Map", ref _ic4432[2104]));
InvokeC(@out_4426, "forEach", ref _mc4434[406], Fn((V _arrowThis4624, int _argc4617, V o_4623, V _a4620, V _a4621, V _a4622, V[] _rest4618) => {
MC[] _mc4628 = _mc;
IC[] _ic4626 = _ic;
V k_4625 = default;
k_4625 = ((V)(JsStrBuf.Begin().V(((GetC(GetC(o_4623, "e", ref _ic4626[2105]), "parentNode", ref _ic4626[2106]) is var _t4627 && !Truthy(_t4627) ? _t4627 : GetC(GetC(GetC(o_4623, "e", ref _ic4626[2107]), "parentNode", ref _ic4626[2108]), "__olk", ref _ic4626[2109])) is var _t4629 && Truthy(_t4629) ? _t4629 : SetC(GetC(GetC(o_4623, "e", ref _ic4626[2111]), "parentNode", ref _ic4626[2112]), "__olk", InvokeC(GV("Math", ref _ic4626[2110]), "random", ref _mc4628[399]), ref _ic4626[2113]))).S(":").V(InvokeC(InvokeC(GetC(o_4623, "col", ref _ic4626[2114]), "map", ref _mc4628[400], Fn((V _arrowThis4637, int _argc4630, V v_4636, V _a4633, V _a4634, V _a4635, V[] _rest4631) => {
return ((V)(Round((ToNum(v_4636) / 22D))));
}, 1, "", true)), "join", ref _mc4628[401], ((V)(",")))).End()));
PushC((InvokeC(grp_4429, "get", ref _mc4628[402], k_4625) is var _t4638 && Truthy(_t4638) ? _t4638 : InvokeC(InvokeC(grp_4429, "set", ref _mc4628[403], k_4625, Arr()), "get", ref _mc4628[404], k_4625)), ref _mc4628[405], o_4623);
return default;
}, 1, "", true));
ci_4430 = 0D;
InvokeC(grp_4429, "forEach", ref _mc4434[408], Fn((V _arrowThis4646, int _argc4639, V list_4645, V _a4642, V _a4643, V _a4644, V[] _rest4640) => {
MC[] _mc4656 = _mc;
if (GeN(GetLen(list_4645), 5D)) {
ci_4430++;
InvokeC(list_4645, "forEach", ref _mc4656[407], Fn((V _arrowThis4654, int _argc4647, V o_4653, V _a4650, V _a4651, V _a4652, V[] _rest4648) => {
IC[] _ic4655 = _ic;
SetC(o_4653, "cl", ((V)(ci_4430)), ref _ic4655[2115]);
return default;
}, 1, "", true));
}
return default;
}, 1, "", true));
InvokeC(each_4419, "forEach", ref _mc4434[410], Fn((V _arrowThis4664, int _argc4657, V o_4663, V _a4660, V _a4661, V _a4662, V[] _rest4658) => {
MC[] _mc4665 = _mc;
return PushC(@out_4426, ref _mc4665[409], o_4663);
}, 1, "", true));
tb_4431 = InvokeC(tubes_4415, "map", ref _mc4434[413], Fn((V _arrowThis4673, int _argc4666, V e_4672, V _a4669, V _a4670, V _a4671, V[] _rest4667) => {
MC[] _mc4678 = _mc;
IC[] _ic4677 = _ic;
V cs_4674 = default;
V c_4675 = default;
V fl_4676 = default;
cs_4674 = Call(GV("getComputedStyle", ref _ic4677[2116]), V.Undef, e_4672);
c_4675 = InvokeC(e_4672, "getCTM", ref _mc4678[411]);
fl_4676 = InvokeC(filledT_4416, "has", ref _mc4678[412], e_4672);
return Lit(ref _sh[38], _ln[38], e_4672, fl_4676, (((V)(ParseFloat(GetC(cs_4674, "strokeWidth", ref _ic4677[2117])))) is var _t4679 && Truthy(_t4679) ? _t4679 : ((V)((Truthy(fl_4676) ? 0D : 1D)))), (GetC(cs_4674, "strokeLinecap", ref _ic4677[2118]) is var _t4680 && Truthy(_t4680) ? _t4680 : ((V)("round"))), (GetC(cs_4674, "strokeLinejoin", ref _ic4677[2119]) is var _t4681 && Truthy(_t4681) ? _t4681 : ((V)("round"))), (Truthy(fl_4676) ? Call(rgbOf_89, V.Undef, e_4672) : (Call(rgbP_88, V.Undef, GetC(cs_4674, "stroke", ref _ic4677[2120])) is var _t4682 && Truthy(_t4682) ? _t4682 : Arr(((V)(180D)), ((V)(120D)), ((V)(80D))))), (Truthy(c_4675) ? (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(c_4675, "a", ref _ic4677[2121])) * ToNum(GetC(c_4675, "d", ref _ic4677[2122]))) - (ToNum(GetC(c_4675, "b", ref _ic4677[2123])) * ToNum(GetC(c_4675, "c", ref _ic4677[2124])))))) / ToNum(rs_4428)))) is var _t4683 && Truthy(_t4683) ? _t4683 : ((V)(1D))) : ((V)(1D))));
return default;
}, 1, "", true));
return Lit(ref _sh[39], _ln[39], @out_4426, late_4414, tb_4431);
return default;
}, 1, "outlineEls", false);
outline_102 = Fn((V _self4684, int _argc4685, V I_4691, V _a4688, V _a4689, V _a4690, V[] _rest4686) => {
MC[] _mc4737 = _mc;
IC[] _ic4695 = _ic;
V L_4692 = default;
V lw_4693 = default;
V stk_4694 = default;
if (_self4684.IsNullish) _self4684 = GlobalV;
if (Truthy((GetC(I_4691, "generic", ref _ic4695[2125]) is var _t4696 && !Truthy(_t4696) ? _t4696 : (!(Truthy(GetC(I_4691, "ready", ref _ic4695[2126]))) ? V.True : V.False)))) {
return default;
}
if ((!(Truthy(GetC(I_4691, "olEls", ref _ic4695[2127]))) && !(Truthy((GetC(I_4691, "curL", ref _ic4695[2128]) is var _t4697 && !Truthy(_t4697) ? _t4697 : GetC(GetC(I_4691, "curL", ref _ic4695[2129]), "line", ref _ic4695[2130])))))) {
SetC(I_4691, "olDirty", ((V)(0D)), ref _ic4695[2131]);
return default;
}
if (!(Truthy(GetC(I_4691, "olEls", ref _ic4695[2132])))) {
V r_4698 = default;
r_4698 = Call(outlineEls_100, V.Undef, I_4691);
if (!(Truthy(r_4698))) {
return default;
}
SetC(I_4691, "olEls", GetC(r_4698, "out", ref _ic4695[2133]), ref _ic4695[2134]);
SetC(I_4691, "olLate", GetC(r_4698, "late", ref _ic4695[2135]), ref _ic4695[2136]);
SetC(I_4691, "olTubes", GetC(r_4698, "tubes", ref _ic4695[2137]), ref _ic4695[2138]);
SetC(I_4691, "olN", ((V)(0D)), ref _ic4695[2139]);
}
L_4692 = GetC(I_4691, "curL", ref _ic4695[2140]);
lw_4693 = ((L_4692 is var _t4699 && !Truthy(_t4699) ? _t4699 : GetC(L_4692, "line", ref _ic4695[2141])) is var _t4700 && Truthy(_t4700) ? _t4700 : ((V)(0D)));
SetC(I_4691, "olDirty", ((V)(0D)), ref _ic4695[2142]);
if (!(Truthy(GetC(I_4691, "generic", ref _ic4695[2143])))) {
Call(faceLines_98, V.Undef, I_4691, L_4692);
}
InvokeC(GetC(I_4691, "olEls", ref _ic4695[2189]), "forEach", ref _mc4737[443], Fn((V _arrowThis4708, int _argc4701, V o_4707, V _a4704, V _a4705, V _a4706, V[] _rest4702) => {
MC[] _mc4713 = _mc;
IC[] _ic4710 = _ic;
V e_4709 = default;
e_4709 = GetC(o_4707, "e", ref _ic4710[2144]);
if (Truthy(GetC(o_4707, "cl", ref _ic4710[2145]))) {
V g_4711 = default;
g_4711 = GetK((GetC(I_4691, "olCl", ref _ic4710[2146]) is var _t4712 && Truthy(_t4712) ? _t4712 : SetC(I_4691, "olCl", NewObj(0).V, ref _ic4710[2147])), GetC(o_4707, "cl", ref _ic4710[2148]));
if (!(Truthy(g_4711))) {
g_4711 = SetK(GetC(I_4691, "olCl", ref _ic4710[2150]), GetC(o_4707, "cl", ref _ic4710[2151]), InvokeC(GV("document", ref _ic4710[2149]), "createElementNS", ref _mc4713[414], SVGNS_101, ((V)("g"))));
InvokeC(g_4711, "setAttribute", ref _mc4713[415], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4711, "setAttribute", ref _mc4713[416], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4709, "before", ref _mc4713[417], g_4711);
}
if (!(Truthy(GetC(o_4707, "use", ref _ic4710[2152])))) {
if (!(Truthy(GetC(e_4709, "id", ref _ic4710[2153])))) {
SetC(e_4709, "id", ((V)(JsStrBuf.Begin().S("olc").V((GetC(I_4691, "u", ref _ic4710[2154]) is var _t4714 && Truthy(_t4714) ? _t4714 : ((V)("")))).S("_").V(InvokeC(InvokeC(InvokeC(GV("Math", ref _ic4710[2155]), "random", ref _mc4713[418]), "toString", ref _mc4713[419], ((V)(36D))), "slice", ref _mc4713[420], ((V)(2D)), ((V)(8D)))).End())), ref _ic4710[2156]);
}
SetC(o_4707, "use", InvokeC(GV("document", ref _ic4710[2157]), "createElementNS", ref _mc4713[421], SVGNS_101, ((V)("use"))), ref _ic4710[2158]);
InvokeC(GetC(o_4707, "use", ref _ic4710[2160]), "setAttribute", ref _mc4713[422], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(e_4709, "id", ref _ic4710[2159])).End())));
InvokeC(g_4711, "appendChild", ref _mc4713[423], GetC(o_4707, "use", ref _ic4710[2161]));
}
SetC(GetC(g_4711, "style", ref _ic4710[2162]), "display", ((V)((Truthy(lw_4693) ? "" : "none"))), ref _ic4710[2163]);
if (Truthy(lw_4693)) {
InvokeC(g_4711, "setAttribute", ref _mc4713[424], ((V)("stroke")), (GetC(L_4692, "lineC", ref _ic4710[2164]) is var _t4715 && Truthy(_t4715) ? _t4715 : Call(lineOf_92, V.Undef, GetC(o_4707, "col", ref _ic4710[2165]))));
InvokeC(g_4711, "setAttribute", ref _mc4713[425], ((V)("stroke-width")), ((V)(H408(((ToNum(lw_4693) * 2D) / ToNum(GetC(o_4707, "sc", ref _ic4710[2166])))))));
InvokeC(g_4711, "setAttribute", ref _mc4713[426], ((V)("stroke-linejoin")), ((V)("round")));
}
return default;
}
if (Truthy(GetC(o_4707, "ft", ref _ic4710[2167]))) {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4713[428], Fn((V _arrowThis4723, int _argc4716, V a_4722, V _a4719, V _a4720, V _a4721, V[] _rest4717) => {
MC[] _mc4724 = _mc;
return InvokeC(e_4709, "removeAttribute", ref _mc4724[427], a_4722);
}, 1, "", true));
if (!(Truthy(GetC(o_4707, "fo", ref _ic4710[2168])))) {
SetC(o_4707, "fo", InvokeC(GV("document", ref _ic4710[2169]), "createElementNS", ref _mc4713[429], SVGNS_101, ((V)("path"))), ref _ic4710[2170]);
InvokeC(GetC(o_4707, "fo", ref _ic4710[2171]), "setAttribute", ref _mc4713[430], ((V)("fill")), ((V)("none")));
InvokeC(GetC(o_4707, "fo", ref _ic4710[2172]), "setAttribute", ref _mc4713[431], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(GetC(o_4707, "fo", ref _ic4710[2173]), "setAttribute", ref _mc4713[432], ((V)("data-lt")), ((V)(1D)));
InvokeC(GetC(o_4707, "fo", ref _ic4710[2174]), "setAttribute", ref _mc4713[433], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4709, "before", ref _mc4713[434], GetC(o_4707, "fo", ref _ic4710[2175]));
}
SetC(GetC(GetC(o_4707, "fo", ref _ic4710[2176]), "style", ref _ic4710[2177]), "display", ((V)((Truthy(lw_4693) ? "" : "none"))), ref _ic4710[2178]);
SetC(o_4707, "fd", V.Null, ref _ic4710[2179]);
if (Truthy(lw_4693)) {
InvokeC(GetC(o_4707, "fo", ref _ic4710[2182]), "setAttribute", ref _mc4713[435], ((V)("stroke")), (GetC(L_4692, "lineC", ref _ic4710[2180]) is var _t4725 && Truthy(_t4725) ? _t4725 : Call(lineOf_92, V.Undef, GetC(o_4707, "col", ref _ic4710[2181]))));
InvokeC(GetC(o_4707, "fo", ref _ic4710[2184]), "setAttribute", ref _mc4713[436], ((V)("stroke-width")), ((V)(H408(((ToNum(lw_4693) * 2D) / ToNum(GetC(o_4707, "sc", ref _ic4710[2183])))))));
}
return default;
}
if (Truthy(lw_4693)) {
InvokeC(e_4709, "setAttribute", ref _mc4713[437], ((V)("stroke")), (GetC(L_4692, "lineC", ref _ic4710[2185]) is var _t4726 && Truthy(_t4726) ? _t4726 : Call(lineOf_92, V.Undef, GetC(o_4707, "col", ref _ic4710[2186]))));
InvokeC(e_4709, "setAttribute", ref _mc4713[438], ((V)("stroke-width")), ((V)(H408((((ToNum(lw_4693) * 2D) * ToNum((GetC(o_4707, "k", ref _ic4710[2187]) is var _t4727 && Truthy(_t4727) ? _t4727 : ((V)(1D))))) / ToNum(GetC(o_4707, "sc", ref _ic4710[2188])))))));
InvokeC(e_4709, "setAttribute", ref _mc4713[439], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4709, "setAttribute", ref _mc4713[440], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4713[442], Fn((V _arrowThis4735, int _argc4728, V a_4734, V _a4731, V _a4732, V _a4733, V[] _rest4729) => {
MC[] _mc4736 = _mc;
return InvokeC(e_4709, "removeAttribute", ref _mc4736[441], a_4734);
}, 1, "", true));
}
return default;
}, 1, "", true));
if (Truthy(((!(Truthy(GetC(I_4691, "generic", ref _ic4695[2190]))) ? V.True : V.False) is var _t4738 && !Truthy(_t4738) ? _t4738 : GetC(I_4691, "E", ref _ic4695[2191])))) {
InvokeC((GetC(GetC(I_4691, "E", ref _ic4695[2193]), "ears", ref _ic4695[2194]) is var _t4759 && Truthy(_t4759) ? _t4759 : Arr()), "forEach", ref _mc4737[449], Fn((V _arrowThis4746, int _argc4739, V x_4745, V _a4742, V _a4743, V _a4744, V[] _rest4740) => {
MC[] _mc4758 = _mc;
IC[] _ic4756 = _ic;
return InvokeC((GetC(x_4745, "mk", ref _ic4756[2192]) is var _t4757 && Truthy(_t4757) ? _t4757 : Arr()), "forEach", ref _mc4758[448], Fn((V _arrowThis4754, int _argc4747, V m_4753, V _a4750, V _a4751, V _a4752, V[] _rest4748) => {
MC[] _mc4755 = _mc;
if (Truthy(lw_4693)) {
InvokeC(m_4753, "setAttribute", ref _mc4755[444], ((V)("stroke")), ((V)("#000")));
InvokeC(m_4753, "setAttribute", ref _mc4755[445], ((V)("stroke-width")), ((V)(H408((ToNum(lw_4693) * 2D)))));
InvokeC(m_4753, "setAttribute", ref _mc4755[446], ((V)("stroke-linejoin")), ((V)("round")));
} else {
InvokeC(m_4753, "removeAttribute", ref _mc4755[447], ((V)("stroke")));
}
return default;
}, 1, "", true));
}, 1, "", true));
}
stk_4694 = (GetC(I_4691, "olStk", ref _ic4695[2195]) is var _t4760 && Truthy(_t4760) ? _t4760 : SetC(I_4691, "olStk", New(GV("Map", ref _ic4695[2196])), ref _ic4695[2197]));
InvokeC((GetC(I_4691, "olTubes", ref _ic4695[2215]) is var _t4774 && Truthy(_t4774) ? _t4774 : Arr()), "forEach", ref _mc4737[463], Fn((V _arrowThis4768, int _argc4761, V t_4767, V _a4764, V _a4765, V _a4766, V[] _rest4762) => {
MC[] _mc4772 = _mc;
IC[] _ic4771 = _ic;
V par_4769 = default;
V S_4770 = default;
if (!(Truthy(GetC(t_4767, "fl", ref _ic4771[2198])))) {
return default;
}
par_4769 = GetC(GetC(t_4767, "e", ref _ic4771[2199]), "parentNode", ref _ic4771[2200]);
if (!(Truthy(par_4769))) {
return default;
}
S_4770 = InvokeC(stk_4694, "get", ref _mc4772[450], par_4769);
if (!(Truthy(S_4770))) {
V g_4773 = default;
g_4773 = GetC(par_4769, "__olTube", ref _ic4771[2201]);
if ((!(Truthy(g_4773)) || !SEq(GetC(g_4773, "parentNode", ref _ic4771[2202]), par_4769))) {
g_4773 = SetC(par_4769, "__olTube", InvokeC(GV("document", ref _ic4771[2203]), "createElementNS", ref _mc4772[451], SVGNS_101, ((V)("g"))), ref _ic4771[2204]);
InvokeC(g_4773, "setAttribute", ref _mc4772[452], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4773, "setAttribute", ref _mc4772[453], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4773, "setAttribute", ref _mc4772[454], ((V)("fill")), ((V)("none")));
InvokeC(par_4769, "insertBefore", ref _mc4772[455], g_4773, GetC(par_4769, "firstChild", ref _ic4771[2205]));
}
S_4770 = Lit(ref _sh[40], _ln[40], par_4769, Arr(), InvokeC(GV("document", ref _ic4771[2206]), "createElementNS", ref _mc4772[456], SVGNS_101, ((V)("path"))));
InvokeC(GetC(S_4770, "p", ref _ic4771[2207]), "setAttribute", ref _mc4772[457], ((V)("stroke-linecap")), ((V)("round")));
InvokeC(GetC(S_4770, "p", ref _ic4771[2208]), "setAttribute", ref _mc4772[458], ((V)("stroke-linejoin")), ((V)("round")));
SetC(GetC(GetC(S_4770, "p", ref _ic4771[2209]), "style", ref _ic4771[2210]), "display", ((V)("none")), ref _ic4771[2211]);
InvokeC(g_4773, "appendChild", ref _mc4772[459], GetC(S_4770, "p", ref _ic4771[2212]));
InvokeC(stk_4694, "set", ref _mc4772[460], par_4769, S_4770);
}
if (LtN(InvokeC(GetC(S_4770, "ts", ref _ic4771[2213]), "indexOf", ref _mc4772[461], t_4767), 0D)) {
PushC(GetC(S_4770, "ts", ref _ic4771[2214]), ref _mc4772[462], t_4767);
}
return default;
}, 1, "", true));
InvokeC(stk_4694, "forEach", ref _mc4737[465], Fn((V _arrowThis4782, int _argc4775, V S_4781, V _a4778, V _a4779, V _a4780, V[] _rest4776) => {
MC[] _mc4786 = _mc;
IC[] _ic4783 = _ic;
InvokeC(GetC(S_4781, "p", ref _ic4783[2219]), "setAttribute", ref _mc4786[464], ((V)("stroke")), ((L_4692 is var _t4784 && !Truthy(_t4784) ? _t4784 : GetC(L_4692, "lineC", ref _ic4783[2216])) is var _t4785 && Truthy(_t4785) ? _t4785 : Call(lineOf_92, V.Undef, GetC(GetI(GetC(S_4781, "ts", ref _ic4783[2217]), 0), "col", ref _ic4783[2218]))));
SetC(S_4781, "d", SetC(S_4781, "w", SetC(S_4781, "o", SetC(S_4781, "tr", V.Undef, ref _ic4783[2220]), ref _ic4783[2221]), ref _ic4783[2222]), ref _ic4783[2223]);
if (!(Truthy(lw_4693))) {
SetC(GetC(GetC(S_4781, "p", ref _ic4783[2224]), "style", ref _ic4783[2225]), "display", ((V)("none")), ref _ic4783[2226]);
}
return default;
}, 1, "", true));
InvokeC((GetC(I_4691, "olTubes", ref _ic4695[2257]) is var _t4802 && Truthy(_t4802) ? _t4802 : Arr()), "forEach", ref _mc4737[476], Fn((V _arrowThis4794, int _argc4787, V t_4793, V _a4790, V _a4791, V _a4792, V[] _rest4788) => {
MC[] _mc4799 = _mc;
IC[] _ic4796 = _ic;
V par_4795 = default;
par_4795 = GetC(GetC(t_4793, "e", ref _ic4796[2227]), "parentNode", ref _ic4796[2228]);
if (Truthy(((!(Truthy(par_4795)) ? V.True : V.False) is var _t4797 && Truthy(_t4797) ? _t4797 : GetC(t_4793, "fl", ref _ic4796[2229])))) {
return default;
}
if (!(Truthy(GetC(t_4793, "p", ref _ic4796[2230])))) {
V g_4798 = default;
g_4798 = GetC(par_4795, "__olTube", ref _ic4796[2231]);
if ((!(Truthy(g_4798)) || !SEq(GetC(g_4798, "parentNode", ref _ic4796[2232]), par_4795))) {
g_4798 = SetC(par_4795, "__olTube", InvokeC(GV("document", ref _ic4796[2233]), "createElementNS", ref _mc4799[466], SVGNS_101, ((V)("g"))), ref _ic4796[2234]);
InvokeC(g_4798, "setAttribute", ref _mc4799[467], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4798, "setAttribute", ref _mc4799[468], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4798, "setAttribute", ref _mc4799[469], ((V)("fill")), ((V)("none")));
InvokeC(par_4795, "insertBefore", ref _mc4799[470], g_4798, GetC(par_4795, "firstChild", ref _ic4796[2235]));
}
SetC(t_4793, "p", InvokeC(GV("document", ref _ic4796[2236]), "createElementNS", ref _mc4799[471], SVGNS_101, ((V)("path"))), ref _ic4796[2237]);
InvokeC(GetC(t_4793, "p", ref _ic4796[2239]), "setAttribute", ref _mc4799[472], ((V)("stroke-linecap")), GetC(t_4793, "cap", ref _ic4796[2238]));
InvokeC(GetC(t_4793, "p", ref _ic4796[2241]), "setAttribute", ref _mc4799[473], ((V)("stroke-linejoin")), GetC(t_4793, "join", ref _ic4796[2240]));
SetC(GetC(GetC(t_4793, "p", ref _ic4796[2242]), "style", ref _ic4796[2243]), "display", ((V)("none")), ref _ic4796[2244]);
InvokeC(g_4798, "appendChild", ref _mc4799[474], GetC(t_4793, "p", ref _ic4796[2245]));
SetC(t_4793, "d", SetC(t_4793, "w", SetC(t_4793, "o", SetC(t_4793, "tr", V.Null, ref _ic4796[2246]), ref _ic4796[2247]), ref _ic4796[2248]), ref _ic4796[2249]);
}
InvokeC(GetC(t_4793, "p", ref _ic4796[2252]), "setAttribute", ref _mc4799[475], ((V)("stroke")), ((L_4692 is var _t4800 && !Truthy(_t4800) ? _t4800 : GetC(L_4692, "lineC", ref _ic4796[2250])) is var _t4801 && Truthy(_t4801) ? _t4801 : Call(lineOf_92, V.Undef, GetC(t_4793, "col", ref _ic4796[2251]))));
SetC(t_4793, "w", V.Null, ref _ic4796[2253]);
if (!(Truthy(lw_4693))) {
SetC(GetC(GetC(t_4793, "p", ref _ic4796[2254]), "style", ref _ic4796[2255]), "display", ((V)("none")), ref _ic4796[2256]);
}
return default;
}, 1, "", true));
return default;
}, 1, "outline", false);
outlineTick_103 = Fn((V _self4803, int _argc4804, V I_4810, V _a4807, V _a4808, V _a4809, V[] _rest4805) => {
MC[] _mc4838 = _mc;
IC[] _ic4813 = _ic;
V L_4811 = default;
V lw_4812 = default;
if (_self4803.IsNullish) _self4803 = GlobalV;
L_4811 = GetC(I_4810, "curL", ref _ic4813[2258]);
lw_4812 = ((L_4811 is var _t4814 && !Truthy(_t4814) ? _t4814 : GetC(L_4811, "line", ref _ic4813[2259])) is var _t4815 && Truthy(_t4815) ? _t4815 : ((V)(0D)));
if ((!(Truthy(lw_4812)) || !(Truthy(GetC(I_4810, "olEls", ref _ic4813[2260]))))) {
return default;
}
if (!(Truthy(GetC(I_4810, "generic", ref _ic4813[2261])))) {
V pb_4816 = default;
pb_4816 = GetC(GetC(I_4810, "pg", ref _ic4813[2262]), "body", ref _ic4813[2263]);
InvokeC(GetC(I_4810, "olEls", ref _ic4813[2305]), "forEach", ref _mc4838[491], Fn((V _arrowThis4824, int _argc4817, V o_4823, V _a4820, V _a4821, V _a4822, V[] _rest4818) => {
MC[] _mc4831 = _mc;
IC[] _ic4829 = _ic;
V e_4825 = default;
V pf_4826 = default;
V vis_4827 = default;
V d_4828 = default;
if (!(Truthy(GetC(o_4823, "fo", ref _ic4829[2264])))) {
return default;
}
e_4825 = GetC(o_4823, "e", ref _ic4829[2265]);
pf_4826 = GetK(GetC(I_4810, "pg", ref _ic4829[2266]), GetC(o_4823, "ft", ref _ic4829[2267]));
vis_4827 = ((GetC(e_4825, "isConnected", ref _ic4829[2268]) is var _t4830 && !Truthy(_t4830) ? _t4830 : (!SEqS(GetC(GetC(e_4825, "style", ref _ic4829[2269]), "display", ref _ic4829[2270]), "none") ? V.True : V.False)) is var _t4832 && !Truthy(_t4832) ? _t4832 : (!SEqS(InvokeC(e_4825, "getAttribute", ref _mc4831[477], ((V)("opacity"))), "0") ? V.True : V.False));
if (!(Truthy(vis_4827))) {
if (!SEqS(GetC(GetC(GetC(o_4823, "fo", ref _ic4829[2271]), "style", ref _ic4829[2272]), "display", ref _ic4829[2273]), "none")) {
SetC(GetC(GetC(o_4823, "fo", ref _ic4829[2274]), "style", ref _ic4829[2275]), "display", ((V)("none")), ref _ic4829[2276]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(o_4823, "fo", ref _ic4829[2277]), "style", ref _ic4829[2278]), "display", ref _ic4829[2279]), "none")) {
SetC(GetC(GetC(o_4823, "fo", ref _ic4829[2280]), "style", ref _ic4829[2281]), "display", ((V)("")), ref _ic4829[2282]);
}
if (Truthy(((pb_4816 is var _t4833 && !Truthy(_t4833) ? _t4833 : pf_4826) is var _t4834 && !Truthy(_t4834) ? _t4834 : ((V)(((double)(ToInt32(ToNum(InvokeC(pb_4816, "compareDocumentPosition", ref _mc4831[478], pf_4826))) & ToInt32(4D)))))))) {
V g_4835 = default;
V po_4836 = default;
g_4835 = GetC(I_4810, "olFootG", ref _ic4829[2283]);
if ((!(Truthy(g_4835)) || !SEq(GetC(g_4835, "parentNode", ref _ic4829[2284]), pb_4816))) {
g_4835 = SetC(I_4810, "olFootG", InvokeC(GV("document", ref _ic4829[2285]), "createElementNS", ref _mc4831[479], SVGNS_101, ((V)("g"))), ref _ic4829[2286]);
InvokeC(g_4835, "setAttribute", ref _mc4831[480], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4835, "setAttribute", ref _mc4831[481], ((V)("pointer-events")), ((V)("none")));
}
if (!SEq(GetC(pb_4816, "firstChild", ref _ic4829[2287]), g_4835)) {
InvokeC(pb_4816, "insertBefore", ref _mc4831[482], g_4835, GetC(pb_4816, "firstChild", ref _ic4829[2288]));
}
if (!SEq(GetC(GetC(o_4823, "fo", ref _ic4829[2289]), "parentNode", ref _ic4829[2290]), g_4835)) {
InvokeC(g_4835, "appendChild", ref _mc4831[483], GetC(o_4823, "fo", ref _ic4829[2291]));
}
po_4836 = InvokeC(pf_4826, "getAttribute", ref _mc4831[484], ((V)("opacity")));
if (!SEq(GetC(o_4823, "po", ref _ic4829[2292]), po_4836)) {
SetC(o_4823, "po", po_4836, ref _ic4829[2293]);
if (po_4836.IsNullish) {
InvokeC(GetC(o_4823, "fo", ref _ic4829[2294]), "removeAttribute", ref _mc4831[485], ((V)("opacity")));
} else {
InvokeC(GetC(o_4823, "fo", ref _ic4829[2295]), "setAttribute", ref _mc4831[486], ((V)("opacity")), po_4836);
}
}
} else {
if (!SEq(GetC(GetC(o_4823, "fo", ref _ic4829[2296]), "nextSibling", ref _ic4829[2297]), e_4825)) {
InvokeC(e_4825, "before", ref _mc4831[487], GetC(o_4823, "fo", ref _ic4829[2298]));
}
if (!GetC(o_4823, "po", ref _ic4829[2299]).IsNullish) {
SetC(o_4823, "po", V.Null, ref _ic4829[2300]);
InvokeC(GetC(o_4823, "fo", ref _ic4829[2301]), "removeAttribute", ref _mc4831[488], ((V)("opacity")));
}
}
d_4828 = (InvokeC(e_4825, "getAttribute", ref _mc4831[489], ((V)("d"))) is var _t4837 && Truthy(_t4837) ? _t4837 : ((V)("")));
if (!SEq(GetC(o_4823, "fd", ref _ic4829[2302]), d_4828)) {
SetC(o_4823, "fd", d_4828, ref _ic4829[2303]);
InvokeC(GetC(o_4823, "fo", ref _ic4829[2304]), "setAttribute", ref _mc4831[490], ((V)("d")), d_4828);
}
return default;
}, 1, "", true));
}
if (Truthy(GetC(I_4810, "olStk", ref _ic4813[2306]))) {
InvokeC(GetC(I_4810, "olStk", ref _ic4813[2349]), "forEach", ref _mc4838[504], Fn((V _arrowThis4846, int _argc4839, V S_4845, V _a4842, V _a4843, V _a4844, V[] _rest4840) => {
MC[] _mc4861 = _mc;
IC[] _ic4854 = _ic;
JsStrBuf d_4847 = null;
V w_4848 = default;
V o_4849 = default;
V tr_4850 = default;
double f_4851 = 0;
V g_4852 = default;
d_4847 = JsStrBuf.Local("");
w_4848 = ((V)(0D));
o_4849 = V.Null;
tr_4850 = V.Null;
f_4851 = 1D;
{
foreach (V _k4853 in new JsIter(GetC(S_4845, "ts", ref _ic4854[2307]))) {
V t_4855 = default;
t_4855 = _k4853;
V e_4856 = default;
V op_4857 = default;
V dd_4858 = default;
V swA_4859 = default;
V sw_4860 = default;
e_4856 = GetC(t_4855, "e", ref _ic4854[2308]);
if (((!(Truthy(GetC(e_4856, "isConnected", ref _ic4854[2309]))) || !SEq(GetC(e_4856, "parentNode", ref _ic4854[2310]), GetC(S_4845, "par", ref _ic4854[2311]))) || SEqS(GetC(GetC(e_4856, "style", ref _ic4854[2312]), "display", ref _ic4854[2313]), "none"))) {
continue;
}
op_4857 = InvokeC(e_4856, "getAttribute", ref _mc4861[492], ((V)("opacity")));
dd_4858 = (InvokeC(e_4856, "getAttribute", ref _mc4861[493], ((V)("data-old"))) is var _t4862 && Truthy(_t4862) ? _t4862 : InvokeC(e_4856, "getAttribute", ref _mc4861[494], ((V)("d"))));
if ((SEqS(op_4857, "0") || !(Truthy(dd_4858)))) {
continue;
}
d_4847.V(dd_4858).S(" ");
swA_4859 = InvokeC(e_4856, "getAttribute", ref _mc4861[495], ((V)("stroke-width")));
sw_4860 = Add((!swA_4859.IsNullish ? ((V)(ParseFloat(swA_4859))) : GetC(t_4855, "sw0", ref _ic4854[2314])), ((V)(((2D * ToNum(lw_4812)) / ToNum(GetC(t_4855, "sc", ref _ic4854[2315]))))));
if (Gt(sw_4860, w_4848)) {
w_4848 = sw_4860;
}
if (NumTruthy(f_4851)) {
f_4851 = 0D;
o_4849 = op_4857;
tr_4850 = InvokeC(e_4856, "getAttribute", ref _mc4861[496], ((V)("transform")));
}
}
}
if (!(((d_4847.Str).Length != 0))) {
if (!SEqS(GetC(GetC(GetC(S_4845, "p", ref _ic4854[2316]), "style", ref _ic4854[2317]), "display", ref _ic4854[2318]), "none")) {
SetC(GetC(GetC(S_4845, "p", ref _ic4854[2319]), "style", ref _ic4854[2320]), "display", ((V)("none")), ref _ic4854[2321]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(S_4845, "p", ref _ic4854[2322]), "style", ref _ic4854[2323]), "display", ref _ic4854[2324]), "none")) {
SetC(GetC(GetC(S_4845, "p", ref _ic4854[2325]), "style", ref _ic4854[2326]), "display", ((V)("")), ref _ic4854[2327]);
}
g_4852 = GetC(GetC(S_4845, "p", ref _ic4854[2328]), "parentNode", ref _ic4854[2329]);
if (Truthy((g_4852 is var _t4863 && !Truthy(_t4863) ? _t4863 : (!SEq(GetC(GetC(S_4845, "par", ref _ic4854[2330]), "firstChild", ref _ic4854[2331]), g_4852) ? V.True : V.False)))) {
InvokeC(GetC(S_4845, "par", ref _ic4854[2334]), "insertBefore", ref _mc4861[497], g_4852, GetC(GetC(S_4845, "par", ref _ic4854[2332]), "firstChild", ref _ic4854[2333]));
}
if (!SEqS(GetC(S_4845, "d", ref _ic4854[2335]), d_4847.Str)) {
SetC(S_4845, "d", ((V)(d_4847.Str)), ref _ic4854[2336]);
InvokeC(GetC(S_4845, "p", ref _ic4854[2337]), "setAttribute", ref _mc4861[498], ((V)("d")), ((V)(d_4847.Str)));
}
w_4848 = ((V)(H408(ToNum(w_4848))));
if (!SEq(GetC(S_4845, "w", ref _ic4854[2338]), w_4848)) {
SetC(S_4845, "w", w_4848, ref _ic4854[2339]);
InvokeC(GetC(S_4845, "p", ref _ic4854[2340]), "setAttribute", ref _mc4861[499], ((V)("stroke-width")), w_4848);
}
if (!SEq(GetC(S_4845, "o", ref _ic4854[2341]), o_4849)) {
SetC(S_4845, "o", o_4849, ref _ic4854[2342]);
if (o_4849.IsNullish) {
InvokeC(GetC(S_4845, "p", ref _ic4854[2343]), "removeAttribute", ref _mc4861[500], ((V)("opacity")));
} else {
InvokeC(GetC(S_4845, "p", ref _ic4854[2344]), "setAttribute", ref _mc4861[501], ((V)("opacity")), o_4849);
}
}
if (!SEq(GetC(S_4845, "tr", ref _ic4854[2345]), tr_4850)) {
SetC(S_4845, "tr", tr_4850, ref _ic4854[2346]);
if (tr_4850.IsNullish) {
InvokeC(GetC(S_4845, "p", ref _ic4854[2347]), "removeAttribute", ref _mc4861[502], ((V)("transform")));
} else {
InvokeC(GetC(S_4845, "p", ref _ic4854[2348]), "setAttribute", ref _mc4861[503], ((V)("transform")), tr_4850);
}
}
return default;
}, 1, "", true));
}
InvokeC((GetC(I_4810, "olTubes", ref _ic4813[2408]) is var _t4888 && Truthy(_t4888) ? _t4888 : Arr()), "forEach", ref _mc4838[525], Fn((V _arrowThis4871, int _argc4864, V t_4870, V _a4867, V _a4868, V _a4869, V[] _rest4865) => {
MC[] _mc4881 = _mc;
IC[] _ic4880 = _ic;
V e_4872 = default;
V swA_4873 = default;
V sw_4874 = default;
V op_4875 = default;
V par_4876 = default;
V d_4877 = default;
double w_4878 = 0;
V tr_4879 = default;
if (!(Truthy(GetC(t_4870, "p", ref _ic4880[2350])))) {
return default;
}
e_4872 = GetC(t_4870, "e", ref _ic4880[2351]);
swA_4873 = InvokeC(e_4872, "getAttribute", ref _mc4881[505], ((V)("stroke-width")));
sw_4874 = (!swA_4873.IsNullish ? ((V)(ParseFloat(swA_4873))) : GetC(t_4870, "sw0", ref _ic4880[2352]));
op_4875 = InvokeC(e_4872, "getAttribute", ref _mc4881[506], ((V)("opacity")));
if ((((SEqS(GetC(GetC(e_4872, "style", ref _ic4880[2353]), "display", ref _ic4880[2354]), "none") || SEqS(op_4875, "0")) || !(Truthy((GetC(t_4870, "fl", ref _ic4880[2355]) is var _t4882 && Truthy(_t4882) ? _t4882 : (GeN(sw_4874, 3D) ? V.True : V.False))))) || !(Truthy(GetC(e_4872, "isConnected", ref _ic4880[2356]))))) {
if (!SEqS(GetC(GetC(GetC(t_4870, "p", ref _ic4880[2357]), "style", ref _ic4880[2358]), "display", ref _ic4880[2359]), "none")) {
SetC(GetC(GetC(t_4870, "p", ref _ic4880[2360]), "style", ref _ic4880[2361]), "display", ((V)("none")), ref _ic4880[2362]);
}
return default;
}
par_4876 = GetC(e_4872, "parentNode", ref _ic4880[2363]);
if (Truthy((GetC(GetC(t_4870, "p", ref _ic4880[2364]), "parentNode", ref _ic4880[2365]) is var _t4883 && !Truthy(_t4883) ? _t4883 : (!SEq(GetC(GetC(GetC(t_4870, "p", ref _ic4880[2366]), "parentNode", ref _ic4880[2367]), "parentNode", ref _ic4880[2368]), par_4876) ? V.True : V.False)))) {
V g_4884 = default;
g_4884 = GetC(par_4876, "__olTube", ref _ic4880[2369]);
if ((!(Truthy(g_4884)) || !SEq(GetC(g_4884, "parentNode", ref _ic4880[2370]), par_4876))) {
g_4884 = SetC(par_4876, "__olTube", InvokeC(GV("document", ref _ic4880[2371]), "createElementNS", ref _mc4881[507], SVGNS_101, ((V)("g"))), ref _ic4880[2372]);
InvokeC(g_4884, "setAttribute", ref _mc4881[508], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4884, "setAttribute", ref _mc4881[509], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4884, "setAttribute", ref _mc4881[510], ((V)("fill")), ((V)("none")));
InvokeC(par_4876, "insertBefore", ref _mc4881[511], g_4884, GetC(par_4876, "firstChild", ref _ic4880[2373]));
}
InvokeC(g_4884, "appendChild", ref _mc4881[512], GetC(t_4870, "p", ref _ic4880[2374]));
} else {
if (Truthy(((!SEq(GetC(par_4876, "firstChild", ref _ic4880[2375]), GetC(GetC(t_4870, "p", ref _ic4880[2376]), "parentNode", ref _ic4880[2377])) ? V.True : V.False) is var _t4885 && !Truthy(_t4885) ? _t4885 : GetC(GetC(t_4870, "p", ref _ic4880[2378]), "parentNode", ref _ic4880[2379])))) {
InvokeC(par_4876, "insertBefore", ref _mc4881[513], GetC(GetC(t_4870, "p", ref _ic4880[2380]), "parentNode", ref _ic4880[2381]), GetC(par_4876, "firstChild", ref _ic4880[2382]));
}
}
if (SEqS(GetC(GetC(GetC(t_4870, "p", ref _ic4880[2383]), "style", ref _ic4880[2384]), "display", ref _ic4880[2385]), "none")) {
SetC(GetC(GetC(t_4870, "p", ref _ic4880[2386]), "style", ref _ic4880[2387]), "display", ((V)("")), ref _ic4880[2388]);
}
if (!SEq(GetC(t_4870, "op", ref _ic4880[2389]), op_4875)) {
SetC(t_4870, "op", op_4875, ref _ic4880[2390]);
if (op_4875.IsNullish) {
InvokeC(GetC(t_4870, "p", ref _ic4880[2391]), "removeAttribute", ref _mc4881[514], ((V)("opacity")));
} else {
InvokeC(GetC(t_4870, "p", ref _ic4880[2392]), "setAttribute", ref _mc4881[515], ((V)("opacity")), op_4875);
}
}
d_4877 = ((InvokeC(e_4872, "getAttribute", ref _mc4881[516], ((V)("data-old"))) is var _t4886 && Truthy(_t4886) ? _t4886 : InvokeC(e_4872, "getAttribute", ref _mc4881[517], ((V)("d")))) is var _t4887 && Truthy(_t4887) ? _t4887 : ((V)("")));
if (!SEq(GetC(t_4870, "d", ref _ic4880[2393]), d_4877)) {
SetC(t_4870, "d", d_4877, ref _ic4880[2394]);
InvokeC(GetC(t_4870, "p", ref _ic4880[2395]), "setAttribute", ref _mc4881[518], ((V)("d")), d_4877);
}
w_4878 = H408(ToNum(Add(sw_4874, ((V)(((2D * ToNum(lw_4812)) / ToNum(GetC(t_4870, "sc", ref _ic4880[2396]))))))));
if (!SEqN(GetC(t_4870, "w", ref _ic4880[2397]), w_4878)) {
SetC(t_4870, "w", ((V)(w_4878)), ref _ic4880[2398]);
InvokeC(GetC(t_4870, "p", ref _ic4880[2399]), "setAttribute", ref _mc4881[519], ((V)("stroke-width")), ((V)(w_4878)));
}
if (!SEq(GetC(t_4870, "o", ref _ic4880[2400]), op_4875)) {
SetC(t_4870, "o", op_4875, ref _ic4880[2401]);
if (op_4875.IsNullish) {
InvokeC(GetC(t_4870, "p", ref _ic4880[2402]), "removeAttribute", ref _mc4881[520], ((V)("opacity")));
} else {
InvokeC(GetC(t_4870, "p", ref _ic4880[2403]), "setAttribute", ref _mc4881[521], ((V)("opacity")), op_4875);
}
}
tr_4879 = InvokeC(e_4872, "getAttribute", ref _mc4881[522], ((V)("transform")));
if (!SEq(GetC(t_4870, "tr", ref _ic4880[2404]), tr_4879)) {
SetC(t_4870, "tr", tr_4879, ref _ic4880[2405]);
if (tr_4879.IsNullish) {
InvokeC(GetC(t_4870, "p", ref _ic4880[2406]), "removeAttribute", ref _mc4881[523], ((V)("transform")));
} else {
InvokeC(GetC(t_4870, "p", ref _ic4880[2407]), "setAttribute", ref _mc4881[524], ((V)("transform")), tr_4879);
}
}
return default;
}, 1, "", true));
if (Truthy(((GetC(I_4810, "olLate", ref _ic4813[2409]) is var _t4889 && !Truthy(_t4889) ? _t4889 : GetLen(GetC(I_4810, "olLate", ref _ic4813[2410]))) is var _t4890 && !Truthy(_t4890) ? _t4890 : (((IncM(I_4810, "olN", 1D, true) % 20D) == 0D) ? V.True : V.False)))) {
V root_4891 = default;
V seen_4892 = default;
root_4891 = (GetC(I_4810, "root", ref _ic4813[2411]) is var _t4893 && Truthy(_t4893) ? _t4893 : GetC(I_4810, "art", ref _ic4813[2412]));
seen_4892 = InvokeC(GetC(I_4810, "olLate", ref _ic4813[2419]), "some", ref _mc4838[526], Fn((V _arrowThis4901, int _argc4894, V e_4900, V _a4897, V _a4898, V _a4899, V[] _rest4895) => {
IC[] _ic4904 = _ic;
V a_4902 = default;
double op_4903 = 0;
if (!(Truthy(GetC(e_4900, "isConnected", ref _ic4904[2413])))) {
return (false ? V.True : V.False);
}
a_4902 = e_4900;
op_4903 = 1D;
while (Truthy(((a_4902 is var _t4905 && !Truthy(_t4905) ? _t4905 : (!SEq(a_4902, root_4891) ? V.True : V.False)) is var _t4906 && !Truthy(_t4906) ? _t4906 : (SEqN(GetC(a_4902, "nodeType", ref _ic4904[2414]), 1D) ? V.True : V.False)))) {
V s2_4907 = default;
s2_4907 = Call(GV("getComputedStyle", ref _ic4904[2415]), V.Undef, a_4902);
if (SEqS(GetC(s2_4907, "display", ref _ic4904[2416]), "none")) {
return (false ? V.True : V.False);
}
op_4903 = (op_4903 * ToNum(GetC(s2_4907, "opacity", ref _ic4904[2417])));
a_4902 = GetC(a_4902, "parentNode", ref _ic4904[2418]);
}
return ((op_4903 >= 0.6) ? V.True : V.False);
return default;
}, 1, "", true));
if (Truthy(seen_4892)) {
V r_4908 = default;
r_4908 = Call(outlineEls_100, V.Undef, I_4810);
if (Truthy(r_4908)) {
V have_4909 = default;
V tb_4910 = default;
have_4909 = New(GV("Set", ref _ic4813[2422]), InvokeC(GetC(I_4810, "olEls", ref _ic4813[2421]), "map", ref _mc4838[527], Fn((V _arrowThis4918, int _argc4911, V o_4917, V _a4914, V _a4915, V _a4916, V[] _rest4912) => {
IC[] _ic4919 = _ic;
return GetC(o_4917, "e", ref _ic4919[2420]);
}, 1, "", true)));
tb_4910 = New(GV("Set", ref _ic4813[2425]), InvokeC((GetC(I_4810, "olTubes", ref _ic4813[2424]) is var _t4929 && Truthy(_t4929) ? _t4929 : Arr()), "map", ref _mc4838[528], Fn((V _arrowThis4927, int _argc4920, V t_4926, V _a4923, V _a4924, V _a4925, V[] _rest4921) => {
IC[] _ic4928 = _ic;
return GetC(t_4926, "e", ref _ic4928[2423]);
}, 1, "", true)));
InvokeC(GetC(r_4908, "out", ref _ic4813[2428]), "forEach", ref _mc4838[531], Fn((V _arrowThis4937, int _argc4930, V o_4936, V _a4933, V _a4934, V _a4935, V[] _rest4931) => {
MC[] _mc4939 = _mc;
IC[] _ic4938 = _ic;
if (!(Truthy(InvokeC(have_4909, "has", ref _mc4939[529], GetC(o_4936, "e", ref _ic4938[2426]))))) {
PushC(GetC(I_4810, "olEls", ref _ic4938[2427]), ref _mc4939[530], o_4936);
}
return default;
}, 1, "", true));
InvokeC(GetC(r_4908, "tubes", ref _ic4813[2431]), "forEach", ref _mc4838[534], Fn((V _arrowThis4947, int _argc4940, V t_4946, V _a4943, V _a4944, V _a4945, V[] _rest4941) => {
MC[] _mc4949 = _mc;
IC[] _ic4948 = _ic;
if (!(Truthy(InvokeC(tb_4910, "has", ref _mc4949[532], GetC(t_4946, "e", ref _ic4948[2429]))))) {
PushC(GetC(I_4810, "olTubes", ref _ic4948[2430]), ref _mc4949[533], t_4946);
}
return default;
}, 1, "", true));
SetC(I_4810, "olLate", InvokeC(GetC(I_4810, "olLate", ref _ic4813[2433]), "filter", ref _mc4838[536], Fn((V _arrowThis4957, int _argc4950, V e_4956, V _a4953, V _a4954, V _a4955, V[] _rest4951) => {
MC[] _mc4959 = _mc;
IC[] _ic4958 = _ic;
return (GeN(InvokeC(GetC(r_4908, "late", ref _ic4958[2432]), "indexOf", ref _mc4959[535], e_4956), 0D) ? V.True : V.False);
}, 1, "", true)), ref _ic4813[2434]);
Call(outline_102, V.Undef, I_4810);
}
}
}
return default;
}, 1, "outlineTick", false);
setLight_104 = Fn((V _self4960, int _argc4961, V I_4967, V L_4968, V _a4965, V _a4966, V[] _rest4962) => {
MC[] _mc4986 = _mc;
IC[] _ic4984 = _ic;
V svg_4969 = default;
V u_4970 = default;
V NS_4971 = default;
V df_4972 = default;
V mkL_4973 = default;
V T_4974 = default;
V tintOn_4975 = default;
V st_4976 = default;
V ac_4977 = default;
V rc_4978 = default;
V sh_4979 = default;
V mix_4980 = default;
V d_4981 = default;
V n_4982 = default;
V oc_4983 = default;
if (_self4960.IsNullish) _self4960 = GlobalV;
svg_4969 = (GetC(I_4967, "root", ref _ic4984[2435]) is var _t4985 && !Truthy(_t4985) ? _t4985 : GetC(GetC(I_4967, "root", ref _ic4984[2436]), "ownerSVGElement", ref _ic4984[2437]));
if (!(Truthy(svg_4969))) {
return default;
}
u_4970 = GetC(I_4967, "u", ref _ic4984[2438]);
NS_4971 = ((V)("http://www.w3.org/2000/svg"));
df_4972 = InvokeC(svg_4969, "querySelector", ref _mc4986[537], ((V)("defs")));
mkL_4973 = Fn((V _arrowThis4996, int _argc4987, V tag_4993, V at_4994, V par_4995, V _a4992, V[] _rest4988) => {
MC[] _mc4999 = _mc;
IC[] _ic4998 = _ic;
V e_4997 = default;
e_4997 = InvokeC(GV("document", ref _ic4998[2439]), "createElementNS", ref _mc4999[538], NS_4971, tag_4993);
InvokeC(Object_keys(at_4994), "forEach", ref _mc4999[540], Fn((V _arrowThis5007, int _argc5000, V k_5006, V _a5003, V _a5004, V _a5005, V[] _rest5001) => {
MC[] _mc5008 = _mc;
return InvokeC(e_4997, "setAttribute", ref _mc5008[539], k_5006, GetK(at_4994, k_5006));
}, 1, "", true));
if (Truthy(par_4995)) {
InvokeC(par_4995, "appendChild", ref _mc4999[541], e_4997);
}
return e_4997;
return default;
}, 3, "", true);
if (!(Truthy(GetC(I_4967, "lt", ref _ic4984[2440])))) {
V R_5009 = default;
V gm_5010 = default;
V tint_5011 = default;
V cast_5012 = default;
V part_5013 = default;
V E0_5014 = default;
V tailOL_5015 = default;
V wg0_5016 = default;
V whOL_5017 = default;
V WHISK_5018 = default;
if (!(Truthy(L_4968))) {
return default;
}
InvokeC(Object_keys(GetC(I_4967, "pg", ref _ic4984[2443])), "forEach", ref _mc4986[542], Fn((V _arrowThis5026, int _argc5019, V k_5025, V _a5022, V _a5023, V _a5024, V[] _rest5020) => {
IC[] _ic5027 = _ic;
SetC(GetK(GetC(I_4967, "pg", ref _ic5027[2441]), k_5025), "id", ((V)(JsStrBuf.Begin().S("pg").V(k_5025).V(u_4970).End())), ref _ic5027[2442]);
return default;
}, 1, "", true));
InvokeC(df_4972, "insertAdjacentHTML", ref _mc4986[545], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"lm").V(u_4970).S("\" maskUnits=\"userSpaceOnUse\" x=\"-12\" y=\"-25\" width=\"124\" height=\"128\" style=\"mask-type:alpha\">").V(InvokeC(InvokeC(Object_keys(GetC(I_4967, "pg", ref _ic4984[2444])), "map", ref _mc4986[543], Fn((V _arrowThis5035, int _argc5028, V k_5034, V _a5031, V _a5032, V _a5033, V[] _rest5029) => {
return ((V)(JsStrBuf.Begin().S("<use href=\"#pg").V(k_5034).V(u_4970).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc4986[544], ((V)("")))).S("</mask>").S("<linearGradient id=\"la").V(u_4970).S("\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" x2=\"0\"><stop offset=\"0\"/><stop offset=\"1\"/></linearGradient>").S("<radialGradient id=\"lhg").V(u_4970).S("\" r=\"0.42\"><stop offset=\"0\"/><stop offset=\"1\"/></radialGradient>").S("<radialGradient id=\"lc").V(u_4970).S("\"><stop offset=\"0\" stop-opacity=\"1\"/><stop offset=\"0.45\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-opacity=\"0\"/></radialGradient>").End())));
R_5009 = Lit(ref _sh[41], _ln[41], ((V)((-12D))), ((V)((-25D))), ((V)(124D)), ((V)(128D)));
gm_5010 = Call(mkL_4973, V.Undef, ((V)("g")), Lit(ref _sh[42], _ln[42], ((V)(JsStrBuf.Begin().S("url(#lm").V(u_4970).S(")").End())), ((V)(1D))));
SetC(GetC(gm_5010, "style", ref _ic4984[2445]), "mixBlendMode", ((V)("multiply")), ref _ic4984[2446]);
tint_5011 = Call(mkL_4973, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[43], _ln[43], ((V)("#ffffff"))), R_5009), gm_5010);
Call(mkL_4973, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[44], _ln[44], ((V)(JsStrBuf.Begin().S("url(#la").V(u_4970).S(")").End()))), R_5009), gm_5010);
cast_5012 = Call(mkL_4973, V.Undef, ((V)("ellipse")), Lit(ref _sh[45], _ln[45], ((V)(JsStrBuf.Begin().S("url(#lc").V(u_4970).S(")").End())), ((V)(1D))));
InvokeC(GetC(GetC(I_4967, "shadow", ref _ic4984[2448]), "parentNode", ref _ic4984[2449]), "insertBefore", ref _mc4986[546], cast_5012, GetC(I_4967, "shadow", ref _ic4984[2447]));
part_5013 = NewObj(0).V;
InvokeC(LPARTS_82, "forEach", ref _mc4986[558], Fn((V _arrowThis5049, int _argc5036, V _a5038, V _a5039, V _a5040, V _a5041, V[] _rest5037) => {
MC[] _mc5056 = _mc;
IC[] _ic5055 = _ic;
V src_5050 = default;
V g_5051 = default;
V tube_5052 = default;
V P_5053 = default;
V mA_5054 = default;
V k_5044 = default;
V size_5046 = default;
V mode_5048 = default;
{ V _t5042 = ListOf(_a5038);
{ V _t5043 = GetIdx(_t5042, 0D);
k_5044 = _t5043; }
{ V _t5045 = GetIdx(_t5042, 1D);
size_5046 = _t5045; }
{ V _t5047 = GetIdx(_t5042, 2D);
mode_5048 = _t5047; }
}
src_5050 = Call(lightSrc_95, V.Undef, I_4967, k_5044);
if ((!(Truthy(src_5050)) || !(Truthy(GetK(GetC(I_4967, "pg", ref _ic5055[2450]), k_5044))))) {
return default;
}
g_5051 = Call(mkL_4973, V.Undef, ((V)("g")), Lit(ref _sh[46], _ln[46], ((V)("none")), ((V)(1D))));
tube_5052 = (SEqS(mode_5048, "tube") ? V.True : V.False);
if (Truthy(tube_5052)) {
InvokeC(df_4972, "insertAdjacentHTML", ref _mc5056[547], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"ltc").V(k_5044).V(u_4970).S("\" clipPathUnits=\"userSpaceOnUse\"><path clip-rule=\"evenodd\"/></clipPath>").End())));
} else {
InvokeC(df_4972, "insertAdjacentHTML", ref _mc5056[548], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"lsg").V(k_5044).V(u_4970).S("\" r=\"0.78\"><stop offset=\"0.42\"/><stop offset=\"0.72\"/><stop offset=\"0.9\"/><stop offset=\"1\"/></radialGradient>").End())));
}
P_5053 = Lit(ref _sh[50], _ln[50], k_5044, size_5046, src_5050, g_5051, tube_5052, Arr(), Call(rgbOf_89, V.Undef, src_5050), (Truthy(tube_5052) ? V.Null : InvokeC(df_4972, "querySelector", ref _mc5056[549], ((V)(JsStrBuf.Begin().S("#lsg").V(k_5044).V(u_4970).End())))), Call(mkL_4973, V.Undef, ((V)("path")), (Truthy(tube_5052) ? Lit(ref _sh[47], _ln[47], ((V)(JsStrBuf.Begin().S("url(#ltc").V(k_5044).V(u_4970).S(")").End()))) : Lit(ref _sh[48], _ln[48], ((V)(JsStrBuf.Begin().S("url(#lsg").V(k_5044).V(u_4970).S(")").End())))), g_5051), (Truthy(tube_5052) ? V.Null : Call(mkL_4973, V.Undef, ((V)("path")), Lit(ref _sh[49], _ln[49], ((V)(JsStrBuf.Begin().S("url(#lhg").V(u_4970).S(")").End()))), g_5051)), (Truthy(tube_5052) ? InvokeC(df_4972, "querySelector", ref _mc5056[550], ((V)(JsStrBuf.Begin().S("#ltc").V(k_5044).V(u_4970).S(" path").End()))) : V.Null));
InvokeC((GetK(LOCC_83, k_5044) is var _t5073 && Truthy(_t5073) ? _t5073 : Arr()), "forEach", ref _mc5056[554], Fn((V _arrowThis5068, int _argc5057, V _a5059, V _a5060, V _a5061, V _a5062, V[] _rest5058) => {
MC[] _mc5071 = _mc;
IC[] _ic5072 = _ic;
V os_5069 = default;
V id_5070 = default;
V o_5065 = default;
V w_5067 = default;
{ V _t5063 = ListOf(_a5059);
{ V _t5064 = GetIdx(_t5063, 0D);
o_5065 = _t5064; }
{ V _t5066 = GetIdx(_t5063, 1D);
w_5067 = _t5066; }
}
os_5069 = Call(lightSrc_95, V.Undef, I_4967, o_5065);
if (!(Truthy(os_5069))) {
return default;
}
id_5070 = ((V)(JsStrBuf.Begin().S("lo").V(k_5044).V(o_5065).V(u_4970).End()));
InvokeC(df_4972, "insertAdjacentHTML", ref _mc5071[551], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"").V(id_5070).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
PushC(GetC(P_5053, "occ", ref _ic5072[2451]), ref _mc5071[553], Lit(ref _sh[52], _ln[52], o_5065, w_5067, os_5069, InvokeC(df_4972, "querySelector", ref _mc5071[552], ((V)(JsStrBuf.Begin().S("#").V(id_5070).S(" path").End()))), Call(mkL_4973, V.Undef, ((V)("path")), Lit(ref _sh[51], _ln[51], ((V)(JsStrBuf.Begin().S("url(#").V(id_5070).S(")").End()))), g_5051)));
return default;
}, 1, "", true));
mA_5054 = InvokeC(GetK(GetC(I_4967, "pg", ref _ic5055[2452]), k_5044), "getAttribute", ref _mc5056[555], ((V)("mask")));
if (Truthy(mA_5054)) {
InvokeC(g_5051, "setAttribute", ref _mc5056[556], ((V)("mask")), mA_5054);
}
SetK(part_5013, k_5044, P_5053);
InvokeC(GetK(GetC(I_4967, "pg", ref _ic5055[2453]), k_5044), "after", ref _mc5056[557], g_5051);
return default;
}, 1, "", true));
E0_5014 = (GetC(I_4967, "E", ref _ic4984[2454]) is var _t5074 && Truthy(_t5074) ? _t5074 : NewObj(0).V);
tailOL_5015 = V.Null;
if (Truthy(((GetC(E0_5014, "tail", ref _ic4984[2455]) is var _t5075 && !Truthy(_t5075) ? _t5075 : (!(Truthy(GetC(E0_5014, "tailF", ref _ic4984[2456]))) ? V.True : V.False)) is var _t5076 && !Truthy(_t5076) ? _t5076 : (!(Truthy(GetC(part_5013, "tail", ref _ic4984[2457]))) ? V.True : V.False)))) {
V g_5077 = default;
V mp_5078 = default;
V tc_5079 = default;
InvokeC(df_4972, "insertAdjacentHTML", ref _mc4986[559], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"ltm").V(u_4970).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"none\" stroke=\"#fff\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path fill=\"none\" stroke=\"#000\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></mask>").End())));
g_5077 = Call(mkL_4973, V.Undef, ((V)("g")), Lit(ref _sh[53], _ln[53], ((V)("none")), ((V)(1D))));
mp_5078 = InvokeC(df_4972, "querySelectorAll", ref _mc4986[560], ((V)(JsStrBuf.Begin().S("#ltm").V(u_4970).S(" path").End())));
tc_5079 = Arr(((V)(200D)), ((V)(140D)), ((V)(100D)));
try {
tc_5079 = (Call(rgbP_88, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic4984[2460]), V.Undef, GetC(E0_5014, "tail", ref _ic4984[2459])), "stroke", ref _ic4984[2461])) is var _t5080 && Truthy(_t5080) ? _t5080 : tc_5079);
} catch (System.Exception _ex5081) {
V x_5082 = default;
x_5082 = Caught(_ex5081);

}
SetC(part_5013, "tail", Lit(ref _sh[55], _ln[55], ((V)("tail")), ((V)(16D)), GetC(E0_5014, "tail", ref _ic4984[2462]), g_5077, Arr(), (true ? V.True : V.False), tc_5079, Call(mkL_4973, V.Undef, ((V)("path")), Lit(ref _sh[54], _ln[54], ((V)("none")), ((V)("round")), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#ltm").V(u_4970).S(")").End()))), g_5077), GetI(mp_5078, 0), GetI(mp_5078, 1)), ref _ic4984[2463]);
InvokeC(GetC(GetC(I_4967, "pg", ref _ic4984[2464]), "tail", ref _ic4984[2465]), "after", ref _mc4986[561], g_5077);
}
wg0_5016 = ((GetC(E0_5014, "wh", ref _ic4984[2466]) is var _t5083 && !Truthy(_t5083) ? _t5083 : GetI(GetC(E0_5014, "wh", ref _ic4984[2467]), 0)) is var _t5084 && !Truthy(_t5084) ? _t5084 : GetC(GetI(GetC(E0_5014, "wh", ref _ic4984[2468]), 0), "parentNode", ref _ic4984[2469]));
whOL_5017 = V.Null;
WHISK_5018 = (false ? V.True : V.False);
if (Truthy(((WHISK_5018 is var _t5085 && !Truthy(_t5085) ? _t5085 : wg0_5016) is var _t5087 && !Truthy(_t5087) ? _t5087 : (!SEqS((InvokeC(wg0_5016, "getAttribute", ref _mc4986[562], ((V)("stroke"))) is var _t5086 && Truthy(_t5086) ? _t5086 : ((V)("none"))), "none") ? V.True : V.False)))) {
V g_5088 = default;
g_5088 = Call(mkL_4973, V.Undef, ((V)("g")), Lit(ref _sh[56], _ln[56], ((V)("none")), ((V)("round")), ((V)("round")), ((V)("none")), ((V)(1D))));
InvokeC(wg0_5016, "before", ref _mc4986[563], g_5088);
whOL_5017 = Lit(ref _sh[57], _ln[57], g_5088, wg0_5016, InvokeC(wg0_5016, "getAttribute", ref _mc4986[564], ((V)("stroke"))), (((V)(ToNum(InvokeC(wg0_5016, "getAttribute", ref _mc4986[565], ((V)("stroke-width")))))) is var _t5089 && Truthy(_t5089) ? _t5089 : ((V)(0.9))), InvokeC(GetC(E0_5014, "wh", ref _ic4984[2470]), "map", ref _mc4986[566], Fn((V _arrowThis5096, int _argc5090, V _a5092, V _a5093, V _a5094, V _a5095, V[] _rest5091) => {
return Call(mkL_4973, V.Undef, ((V)("path")), NewObj(0).V, g_5088);
}, 0, "", true)));
}
InvokeC(GetC(I_4967, "root", ref _ic4984[2471]), "appendChild", ref _mc4986[567], gm_5010);
SetC(I_4967, "lt", Lit(ref _sh[58], _ln[58], gm_5010, tint_5011, cast_5012, part_5013, tailOL_5015, whOL_5017, InvokeC(df_4972, "querySelector", ref _mc4986[568], ((V)(JsStrBuf.Begin().S("#la").V(u_4970).End()))), InvokeC(df_4972, "querySelector", ref _mc4986[569], ((V)(JsStrBuf.Begin().S("#lhg").V(u_4970).End())))), ref _ic4984[2472]);
}
T_4974 = GetC(I_4967, "lt", ref _ic4984[2473]);
SetC(T_4974, "L", (L_4968 is var _t5097 && Truthy(_t5097) ? _t5097 : V.Null), ref _ic4984[2474]);
InvokeC(InvokeC(Arr(GetC(T_4974, "cast", ref _ic4984[2479])), "concat", ref _mc4986[571], InvokeC(Object_values(GetC(T_4974, "part", ref _ic4984[2478])), "map", ref _mc4986[570], Fn((V _arrowThis5114, int _argc5107, V P_5113, V _a5110, V _a5111, V _a5112, V[] _rest5108) => {
IC[] _ic5115 = _ic;
return GetC(P_5113, "g", ref _ic5115[2477]);
}, 1, "", true))), "forEach", ref _mc4986[572], Fn((V _arrowThis5105, int _argc5098, V e_5104, V _a5101, V _a5102, V _a5103, V[] _rest5099) => {
IC[] _ic5106 = _ic;
SetC(GetC(e_5104, "style", ref _ic5106[2475]), "display", ((V)((Truthy(L_4968) ? "" : "none"))), ref _ic5106[2476]);
return default;
}, 1, "", true));
InvokeC(GetC(I_4967, "shadow", ref _ic4984[2482]), "setAttribute", ref _mc4986[573], ((V)("fill")), (Truthy((L_4968 is var _t5116 && !Truthy(_t5116) ? _t5116 : GetC(L_4968, "castC", ref _ic4984[2481]))) ? GetC(L_4968, "castC", ref _ic4984[2480]) : ((V)("#6a1b9a"))));
if (!(Truthy(L_4968))) {
SetC(GetC(GetC(T_4974, "gm", ref _ic4984[2483]), "style", ref _ic4984[2484]), "display", ((V)("none")), ref _ic4984[2485]);
if (Truthy(GetC(T_4974, "tailOL", ref _ic4984[2486]))) {
SetC(GetC(GetC(T_4974, "tailOL", ref _ic4984[2487]), "style", ref _ic4984[2488]), "display", ((V)("none")), ref _ic4984[2489]);
}
if (Truthy(GetC(T_4974, "whOL", ref _ic4984[2490]))) {
SetC(GetC(GetC(GetC(T_4974, "whOL", ref _ic4984[2491]), "g", ref _ic4984[2492]), "style", ref _ic4984[2493]), "display", ((V)("none")), ref _ic4984[2494]);
InvokeC(GetC(GetC(T_4974, "whOL", ref _ic4984[2497]), "wg", ref _ic4984[2498]), "setAttribute", ref _mc4986[574], ((V)("stroke")), GetC(GetC(T_4974, "whOL", ref _ic4984[2495]), "c0", ref _ic4984[2496]));
}
return default;
}
tintOn_4975 = ((!(!(Truthy((GetC(L_4968, "tint", ref _ic4984[2499]) is var _t5117 && !Truthy(_t5117) ? _t5117 : (!(Truthy(InvokeC(NewRegExp(RX6, "^#f{6}$", "i"), "test", ref _mc4986[575], GetC(L_4968, "tint", ref _ic4984[2500])))) ? V.True : V.False))))) || GtN((GetC(L_4968, "ao", ref _ic4984[2501]) is var _t5118 && Truthy(_t5118) ? _t5118 : ((V)(0D))), 0D)) ? V.True : V.False);
SetC(GetC(GetC(T_4974, "gm", ref _ic4984[2502]), "style", ref _ic4984[2503]), "display", ((V)((Truthy(tintOn_4975) ? "" : "none"))), ref _ic4984[2504]);
st_4976 = Fn((V _arrowThis5127, int _argc5119, V g_5125, V cols_5126, V _a5123, V _a5124, V[] _rest5120) => {
MC[] _mc5139 = _mc;
IC[] _ic5138 = _ic;
return InvokeC(new ArrBuilder().Spread(GetC(g_5125, "children", ref _ic5138[2505])).V, "forEach", ref _mc5139[578], Fn((V _arrowThis5136, int _argc5128, V s_5134, V i_5135, V _a5132, V _a5133, V[] _rest5129) => {
MC[] _mc5137 = _mc;
InvokeC(s_5134, "setAttribute", ref _mc5137[576], ((V)("stop-color")), GetI(GetK(cols_5126, i_5135), 0));
InvokeC(s_5134, "setAttribute", ref _mc5137[577], ((V)("stop-opacity")), GetI(GetK(cols_5126, i_5135), 1));
return default;
}, 2, "", true));
}, 2, "", true);
ac_4977 = ((GetC(L_4968, "aoC", ref _ic4984[2506]) is var _t5140 && Truthy(_t5140) ? _t5140 : GetC(L_4968, "shC", ref _ic4984[2507])) is var _t5141 && Truthy(_t5141) ? _t5141 : ((V)("#5a2a48")));
rc_4978 = (GetC(L_4968, "rimC", ref _ic4984[2508]) is var _t5142 && Truthy(_t5142) ? _t5142 : ((V)("#fff3d2")));
sh_4979 = (GetC(L_4968, "sh", ref _ic4984[2510]).IsNullish ? ((V)(0.4)) : GetC(L_4968, "sh", ref _ic4984[2509]));
mix_4980 = (GetC(L_4968, "shMix", ref _ic4984[2512]).IsNullish ? ((V)(1D)) : GetC(L_4968, "shMix", ref _ic4984[2511]));
Call(st_4976, V.Undef, GetC(T_4974, "ga", ref _ic4984[2513]), Arr(Arr(ac_4977, ((V)(0D))), Arr(ac_4977, (GetC(L_4968, "ao", ref _ic4984[2514]) is var _t5143 && Truthy(_t5143) ? _t5143 : ((V)(0D))))));
InvokeC(GetC(T_4974, "tint", ref _ic4984[2516]), "setAttribute", ref _mc4986[579], ((V)("fill")), (GetC(L_4968, "tint", ref _ic4984[2515]) is var _t5144 && Truthy(_t5144) ? _t5144 : ((V)("#ffffff"))));
Call(st_4976, V.Undef, GetC(T_4974, "ghi", ref _ic4984[2517]), Arr(Arr(rc_4978, (GetC(L_4968, "rim", ref _ic4984[2518]) is var _t5145 && Truthy(_t5145) ? _t5145 : ((V)(0D)))), Arr(rc_4978, ((V)(0D)))));
InvokeC(new ArrBuilder().Spread(GetC(InvokeC(GetC(GetC(T_4974, "cast", ref _ic4984[2520]), "ownerSVGElement", ref _ic4984[2521]), "querySelector", ref _mc4986[581], ((V)(JsStrBuf.Begin().S("#lc").V(u_4970).End()))), "children", ref _ic4984[2522])).V, "forEach", ref _mc4986[582], Fn((V _arrowThis5153, int _argc5146, V s_5152, V _a5149, V _a5150, V _a5151, V[] _rest5147) => {
MC[] _mc5156 = _mc;
IC[] _ic5154 = _ic;
return InvokeC(s_5152, "setAttribute", ref _mc5156[580], ((V)("stop-color")), (GetC(L_4968, "castC", ref _ic5154[2519]) is var _t5155 && Truthy(_t5155) ? _t5155 : ((V)("#2a1a30"))));
}, 1, "", true));
d_4981 = (GetC(L_4968, "dir", ref _ic4984[2523]) is var _t5157 && Truthy(_t5157) ? _t5157 : Arr(((V)(0.7)), ((V)(0.6))));
n_4982 = (((V)(Hypot(ToNum(GetI(d_4981, 0)), ToNum(GetI(d_4981, 1))))) is var _t5158 && Truthy(_t5158) ? _t5158 : ((V)(1D)));
SetC(T_4974, "dx", ((V)((ToNum(GetI(d_4981, 0)) / ToNum(n_4982)))), ref _ic4984[2524]);
SetC(T_4974, "dy", ((V)((ToNum(GetI(d_4981, 1)) / ToNum(n_4982)))), ref _ic4984[2525]);
InvokeC(GetC(T_4974, "ghi", ref _ic4984[2527]), "setAttribute", ref _mc4986[583], ((V)("cx")), ((V)(H408((0.5 - (0.24 * ToNum(GetC(T_4974, "dx", ref _ic4984[2526]))))))));
InvokeC(GetC(T_4974, "ghi", ref _ic4984[2529]), "setAttribute", ref _mc4986[584], ((V)("cy")), ((V)(H408((0.42 - (0.24 * ToNum(GetC(T_4974, "dy", ref _ic4984[2528]))))))));
InvokeC(Object_values(GetC(T_4974, "part", ref _ic4984[2548])), "forEach", ref _mc4986[591], Fn((V _arrowThis5166, int _argc5159, V P_5165, V _a5162, V _a5163, V _a5164, V[] _rest5160) => {
MC[] _mc5169 = _mc;
IC[] _ic5168 = _ic;
V sc_5167 = default;
SetC(P_5165, "sc", (Truthy(GetC(L_4968, "shC", ref _ic5168[2533])) ? Call(mixHex_94, V.Undef, Call(shadeOf_93, V.Undef, GetC(P_5165, "col", ref _ic5168[2530])), GetC(L_4968, "shC", ref _ic5168[2531]), mix_4980) : Call(shadeOf_93, V.Undef, GetC(P_5165, "col", ref _ic5168[2532]))), ref _ic5168[2534]);
sc_5167 = GetC(P_5165, "sc", ref _ic5168[2535]);
if (Truthy(GetC(P_5165, "gs", ref _ic5168[2536]))) {
Call(st_4976, V.Undef, GetC(P_5165, "gs", ref _ic5168[2537]), Arr(Arr(sc_5167, ((V)(0D))), Arr(sc_5167, ((V)((ToNum(sh_4979) * 0.42)))), Arr(sc_5167, ((V)((ToNum(sh_4979) * 0.85)))), Arr(sc_5167, sh_4979)));
InvokeC(GetC(P_5165, "gs", ref _ic5168[2539]), "setAttribute", ref _mc5169[585], ((V)("cx")), ((V)(H408((0.5 - (0.2 * ToNum(GetC(T_4974, "dx", ref _ic5168[2538]))))))));
InvokeC(GetC(P_5165, "gs", ref _ic5168[2541]), "setAttribute", ref _mc5169[586], ((V)("cy")), ((V)(H408((0.5 - (0.2 * ToNum(GetC(T_4974, "dy", ref _ic5168[2540]))))))));
}
if (Truthy(GetC(P_5165, "tube", ref _ic5168[2542]))) {
InvokeC(GetC(P_5165, "sh", ref _ic5168[2543]), "setAttribute", ref _mc5169[587], ((V)("fill")), sc_5167);
InvokeC(GetC(P_5165, "sh", ref _ic5168[2544]), "setAttribute", ref _mc5169[588], ((V)("opacity")), ((V)(H408((ToNum(sh_4979) * 0.8)))));
}
if (Truthy(GetC(P_5165, "st", ref _ic5168[2545]))) {
InvokeC(GetC(P_5165, "sh", ref _ic5168[2546]), "setAttribute", ref _mc5169[589], ((V)("stroke")), sc_5167);
InvokeC(GetC(P_5165, "sh", ref _ic5168[2547]), "setAttribute", ref _mc5169[590], ((V)("opacity")), ((V)(H408((ToNum(sh_4979) * 0.8)))));
}
return default;
}, 1, "", true));
oc_4983 = (GetC(L_4968, "occ", ref _ic4984[2550]).IsNullish ? sh_4979 : GetC(L_4968, "occ", ref _ic4984[2549]));
InvokeC(Object_values(GetC(T_4974, "part", ref _ic4984[2556])), "forEach", ref _mc4986[595], Fn((V _arrowThis5177, int _argc5170, V P_5176, V _a5173, V _a5174, V _a5175, V[] _rest5171) => {
MC[] _mc5189 = _mc;
IC[] _ic5188 = _ic;
return InvokeC(GetC(P_5176, "occ", ref _ic5188[2555]), "forEach", ref _mc5189[594], Fn((V _arrowThis5185, int _argc5178, V O_5184, V _a5181, V _a5182, V _a5183, V[] _rest5179) => {
MC[] _mc5187 = _mc;
IC[] _ic5186 = _ic;
InvokeC(GetC(O_5184, "e", ref _ic5186[2552]), "setAttribute", ref _mc5187[592], ((V)("fill")), GetC(P_5176, "sc", ref _ic5186[2551]));
InvokeC(GetC(O_5184, "e", ref _ic5186[2554]), "setAttribute", ref _mc5187[593], ((V)("opacity")), ((V)(H408(Min(0.9, ((ToNum(oc_4983) * ToNum(GetC(O_5184, "w", ref _ic5186[2553]))) * 1.3))))));
return default;
}, 1, "", true));
}, 1, "", true));
SetC(T_4974, "lw", (GetC(L_4968, "line", ref _ic4984[2557]) is var _t5190 && Truthy(_t5190) ? _t5190 : ((V)(0D))), ref _ic4984[2558]);
SetC(T_4974, "dirty", ((V)(1D)), ref _ic4984[2559]);
if (Truthy(GetC(T_4974, "whOL", ref _ic4984[2560]))) {
V W_5191 = default;
W_5191 = GetC(T_4974, "whOL", ref _ic4984[2561]);
SetC(GetC(GetC(W_5191, "g", ref _ic4984[2563]), "style", ref _ic4984[2564]), "display", ((V)((Truthy(GetC(T_4974, "lw", ref _ic4984[2562])) ? "" : "none"))), ref _ic4984[2565]);
InvokeC(GetC(W_5191, "wg", ref _ic4984[2569]), "setAttribute", ref _mc4986[596], ((V)("stroke")), (Truthy(GetC(T_4974, "lw", ref _ic4984[2568])) ? Call(mixHex_94, V.Undef, GetC(W_5191, "c0", ref _ic4984[2566]), ((V)("#ffffff")), ((V)(0.5))) : GetC(W_5191, "c0", ref _ic4984[2567])));
InvokeC(GetC(W_5191, "g", ref _ic4984[2575]), "setAttribute", ref _mc4986[597], ((V)("stroke")), (GetC(L_4968, "lineC", ref _ic4984[2570]) is var _t5194 && Truthy(_t5194) ? _t5194 : Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, ((GetC(I_4967, "E", ref _ic4984[2571]) is var _t5192 && !Truthy(_t5192) ? _t5192 : GetC(GetC(I_4967, "E", ref _ic4984[2572]), "skull", ref _ic4984[2573])) is var _t5193 && Truthy(_t5193) ? _t5193 : GetC(I_4967, "root", ref _ic4984[2574]))))));
InvokeC(GetC(W_5191, "g", ref _ic4984[2578]), "setAttribute", ref _mc4986[598], ((V)("stroke-width")), ((V)(H408(ToNum(Add(GetC(W_5191, "w0", ref _ic4984[2576]), ((V)((2D * Min(0.32, (ToNum(GetC(T_4974, "lw", ref _ic4984[2577])) * 0.3)))))))))));
InvokeC(GetC(W_5191, "ps", ref _ic4984[2581]), "forEach", ref _mc4986[599], Fn((V _arrowThis5202, int _argc5195, V q_5201, V _a5198, V _a5199, V _a5200, V[] _rest5196) => {
IC[] _ic5203 = _ic;
SetC(q_5201, "_d", V.Null, ref _ic5203[2579]);
SetC(q_5201, "_o", V.Null, ref _ic5203[2580]);
return default;
}, 1, "", true));
}
return default;
}, 2, "setLight", false);
litTick_105 = Fn((V _self5204, int _argc5205, V I_5211, V P_5212, V G_5213, V sq_5214, V[] _rest5206) => {
MC[] _mc5291 = _mc;
IC[] _ic5224 = _ic;
V T_5216 = default;
V L_5217 = default;
V S_5218 = default;
V cx_5219 = default;
V dx_5220 = default;
V dy_5221 = default;
double len_5222 = 0;
double off_5223 = 0;
V gl_5215 = default;
if (_self5204.IsNullish) _self5204 = GlobalV;
gl_5215 = (_argc5205 > 4 ? _rest5206[0] : V.Undef);
T_5216 = GetC(I_5211, "lt", ref _ic5224[2582]);
L_5217 = (T_5216 is var _t5225 && !Truthy(_t5225) ? _t5225 : GetC(T_5216, "L", ref _ic5224[2583]));
if (!(Truthy(L_5217))) {
return default;
}
S_5218 = Fn((V _arrowThis5235, int _argc5226, V e_5232, V a_5233, V v_5234, V _a5231, V[] _rest5227) => {
MC[] _mc5236 = _mc;
return InvokeC(e_5232, "setAttribute", ref _mc5236[600], a_5233, ((V)(H408(ToNum(v_5234)))));
}, 3, "", true);
cx_5219 = Add(Add(((V)(50D)), GetC(P_5212, "x", ref _ic5224[2584])), ((V)((ToNum(GetC(P_5212, "lean", ref _ic5224[2585])) * 0.1))));
dx_5220 = GetC(T_5216, "dx", ref _ic5224[2586]);
dy_5221 = GetC(T_5216, "dy", ref _ic5224[2587]);
if (!SEqS(GetC(GetC(GetC(T_5216, "gm", ref _ic5224[2588]), "style", ref _ic5224[2589]), "display", ref _ic5224[2590]), "none")) {
Call(S_5218, V.Undef, GetC(T_5216, "ga", ref _ic5224[2591]), ((V)("y1")), ((V)(((ToNum(G_5213) - 19D) - (ToNum(gl_5215) * 0.6)))));
Call(S_5218, V.Undef, GetC(T_5216, "ga", ref _ic5224[2592]), ((V)("y2")), ((V)((ToNum(Add(G_5213, ((V)(1D)))) - (ToNum(gl_5215) * 0.6)))));
}
InvokeC(Object_values(GetC(T_5216, "part", ref _ic5224[2693])), "forEach", ref _mc5291[628], Fn((V _arrowThis5244, int _argc5237, V Q_5243, V _a5240, V _a5241, V _a5242, V[] _rest5238) => {
MC[] _mc5253 = _mc;
IC[] _ic5252 = _ic;
V dd_5245 = default;
V vis_5246 = default;
V O_5247 = default;
V po_5248 = default;
V so_5249 = default;
double op_5250 = 0;
V fr_5251 = default;
dd_5245 = (InvokeC(GetC(Q_5243, "src", ref _ic5252[2593]), "getAttribute", ref _mc5253[601], ((V)("d"))) is var _t5254 && Truthy(_t5254) ? _t5254 : ((V)("")));
vis_5246 = ((dd_5245 is var _t5255 && !Truthy(_t5255) ? _t5255 : (!SEqS(GetC(GetC(GetC(Q_5243, "src", ref _ic5252[2594]), "style", ref _ic5252[2595]), "display", ref _ic5252[2596]), "none") ? V.True : V.False)) is var _t5256 && !Truthy(_t5256) ? _t5256 : (!SEqS(InvokeC(GetC(Q_5243, "src", ref _ic5252[2597]), "getAttribute", ref _mc5253[602], ((V)("opacity"))), "0") ? V.True : V.False));
O_5247 = (Truthy((GetC(Q_5243, "st", ref _ic5252[2599]) is var _t5257 && !Truthy(_t5257) ? _t5257 : GetC(T_5216, "lw", ref _ic5252[2600]))) ? GetC(T_5216, "tailOL", ref _ic5252[2598]) : V.Null);
if (!(Truthy(vis_5246))) {
if (!SEqS(GetC(GetC(GetC(Q_5243, "g", ref _ic5252[2601]), "style", ref _ic5252[2602]), "display", ref _ic5252[2603]), "none")) {
SetC(GetC(GetC(Q_5243, "g", ref _ic5252[2604]), "style", ref _ic5252[2605]), "display", ((V)("none")), ref _ic5252[2606]);
}
if (Truthy(O_5247)) {
SetC(GetC(O_5247, "style", ref _ic5252[2607]), "display", ((V)("none")), ref _ic5252[2608]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(Q_5243, "g", ref _ic5252[2609]), "style", ref _ic5252[2610]), "display", ref _ic5252[2611]), "none")) {
SetC(GetC(GetC(Q_5243, "g", ref _ic5252[2612]), "style", ref _ic5252[2613]), "display", ((V)("")), ref _ic5252[2614]);
}
if (!SEq(GetC(GetC(Q_5243, "g", ref _ic5252[2615]), "previousSibling", ref _ic5252[2616]), GetK(GetC(I_5211, "pg", ref _ic5252[2617]), GetC(Q_5243, "k", ref _ic5252[2618])))) {
InvokeC(GetK(GetC(I_5211, "pg", ref _ic5252[2620]), GetC(Q_5243, "k", ref _ic5252[2621])), "after", ref _mc5253[603], GetC(Q_5243, "g", ref _ic5252[2619]));
}
po_5248 = InvokeC(GetK(GetC(I_5211, "pg", ref _ic5252[2622]), GetC(Q_5243, "k", ref _ic5252[2623])), "getAttribute", ref _mc5253[604], ((V)("opacity")));
so_5249 = InvokeC(GetC(Q_5243, "src", ref _ic5252[2624]), "getAttribute", ref _mc5253[605], ((V)("opacity")));
op_5250 = ((po_5248.IsNullish ? 1D : ToNum(po_5248)) * (so_5249.IsNullish ? 1D : ToNum(so_5249)));
InvokeC(GetC(Q_5243, "g", ref _ic5252[2625]), "setAttribute", ref _mc5253[606], ((V)("opacity")), ((V)(H408(op_5250))));
if (Truthy(GetC(Q_5243, "st", ref _ic5252[2626]))) {
V tw_5258 = default;
V key_5259 = default;
double sw_5260 = 0;
double w_5261 = 0;
if (Truthy(O_5247)) {
if (SEqS(GetC(GetC(O_5247, "style", ref _ic5252[2627]), "display", ref _ic5252[2628]), "none")) {
SetC(GetC(O_5247, "style", ref _ic5252[2629]), "display", ((V)("")), ref _ic5252[2630]);
}
if (!SEq(GetC(O_5247, "nextSibling", ref _ic5252[2631]), GetC(GetC(I_5211, "pg", ref _ic5252[2632]), "tail", ref _ic5252[2633]))) {
InvokeC(GetC(GetC(I_5211, "pg", ref _ic5252[2634]), "tail", ref _ic5252[2635]), "before", ref _mc5253[607], O_5247);
}
InvokeC(O_5247, "setAttribute", ref _mc5253[608], ((V)("opacity")), ((V)(H408(op_5250))));
}
tw_5258 = (((V)(ToNum(InvokeC(GetC(Q_5243, "src", ref _ic5252[2636]), "getAttribute", ref _mc5253[609], ((V)("stroke-width")))))) is var _t5262 && Truthy(_t5262) ? _t5262 : ((V)(7D)));
key_5259 = Add(Add(dd_5245, tw_5258), GetC(T_5216, "lw", ref _ic5252[2637]));
if ((SEq(GetC(Q_5243, "d", ref _ic5252[2638]), key_5259) && !(Truthy(GetC(T_5216, "dirty", ref _ic5252[2639]))))) {
return default;
}
SetC(Q_5243, "d", key_5259, ref _ic5252[2640]);
sw_5260 = H408(ToNum(tw_5258));
w_5261 = (ToNum(tw_5258) * 0.36);
InvokeC(Arr(GetC(Q_5243, "sh", ref _ic5252[2641]), GetC(Q_5243, "mw", ref _ic5252[2642]), GetC(Q_5243, "mb", ref _ic5252[2643])), "forEach", ref _mc5253[612], Fn((V _arrowThis5270, int _argc5263, V e_5269, V _a5266, V _a5267, V _a5268, V[] _rest5264) => {
MC[] _mc5271 = _mc;
InvokeC(e_5269, "setAttribute", ref _mc5271[610], ((V)("d")), dd_5245);
InvokeC(e_5269, "setAttribute", ref _mc5271[611], ((V)("stroke-width")), ((V)(sw_5260)));
return default;
}, 1, "", true));
InvokeC(GetC(Q_5243, "mb", ref _ic5252[2644]), "setAttribute", ref _mc5253[613], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H408(((-ToNum(dx_5220)) * w_5261))).S(" ").N(H408(((-ToNum(dy_5221)) * w_5261))).S(")").End())));
if (Truthy(O_5247)) {
InvokeC(O_5247, "setAttribute", ref _mc5253[615], ((V)("d")), (InvokeC(GetC(Q_5243, "src", ref _ic5252[2645]), "getAttribute", ref _mc5253[614], ((V)("data-old"))) is var _t5272 && Truthy(_t5272) ? _t5272 : dd_5245));
InvokeC(O_5247, "setAttribute", ref _mc5253[616], ((V)("stroke-width")), ((V)(H408(ToNum(Add(tw_5258, ((V)((2D * ToNum(GetC(T_5216, "lw", ref _ic5252[2646])))))))))));
}
return default;
}
if (Truthy(((!SEq(GetC(Q_5243, "d", ref _ic5252[2647]), dd_5245) ? V.True : V.False) is var _t5273 && Truthy(_t5273) ? _t5273 : GetC(T_5216, "dirty", ref _ic5252[2648])))) {
SetC(Q_5243, "d", dd_5245, ref _ic5252[2649]);
InvokeC(GetC(Q_5243, "sh", ref _ic5252[2650]), "setAttribute", ref _mc5253[617], ((V)("d")), dd_5245);
if (Truthy(GetC(Q_5243, "hi", ref _ic5252[2651]))) {
InvokeC(GetC(Q_5243, "hi", ref _ic5252[2652]), "setAttribute", ref _mc5253[618], ((V)("d")), dd_5245);
}
if (Truthy(GetC(Q_5243, "tc", ref _ic5252[2653]))) {
double w_5274 = 0;
w_5274 = (ToNum(GetC(Q_5243, "size", ref _ic5252[2654])) * 0.22);
InvokeC(GetC(Q_5243, "tc", ref _ic5252[2655]), "setAttribute", ref _mc5253[619], ((V)("d")), Add(LRECT_84, dd_5245));
InvokeC(GetC(Q_5243, "tc", ref _ic5252[2656]), "setAttribute", ref _mc5253[620], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H408(((-ToNum(dx_5220)) * w_5274))).S(" ").N(H408(((-ToNum(dy_5221)) * w_5274))).S(")").End())));
}
}
fr_5251 = ((SEqS(GetI(GetC(Q_5243, "k", ref _ic5252[2657]), 0), "f") && !(!(NumTruthy(((double)(ToInt32(ToNum(InvokeC(GetC(GetC(I_5211, "pg", ref _ic5252[2660]), "body", ref _ic5252[2661]), "compareDocumentPosition", ref _mc5253[621], GetK(GetC(I_5211, "pg", ref _ic5252[2658]), GetC(Q_5243, "k", ref _ic5252[2659]))))) & ToInt32(4D))))))) ? V.True : V.False);
InvokeC(GetC(Q_5243, "occ", ref _ic5252[2692]), "forEach", ref _mc5253[627], Fn((V _arrowThis5282, int _argc5275, V O_5281, V _a5278, V _a5279, V _a5280, V[] _rest5276) => {
MC[] _mc5289 = _mc;
IC[] _ic5285 = _ic;
V od_5283 = default;
double k_5284 = 0;
if (SEqS(GetC(O_5281, "o", ref _ic5285[2662]), "body")) {
V dp_5286 = default;
dp_5286 = ((V)((Truthy(fr_5251) ? "none" : "")));
if (!SEq(GetC(GetC(GetC(O_5281, "e", ref _ic5285[2663]), "style", ref _ic5285[2664]), "display", ref _ic5285[2665]), dp_5286)) {
SetC(GetC(GetC(O_5281, "e", ref _ic5285[2666]), "style", ref _ic5285[2667]), "display", dp_5286, ref _ic5285[2668]);
}
} else {
if (Truthy(((SEqS(GetI(GetC(O_5281, "o", ref _ic5285[2669]), 0), "a") ? V.True : V.False) is var _t5287 && !Truthy(_t5287) ? _t5287 : GetK(GetC(I_5211, "pg", ref _ic5285[2670]), GetC(O_5281, "o", ref _ic5285[2671]))))) {
V dp_5288 = default;
dp_5288 = ((V)((NumTruthy(((double)(ToInt32(ToNum(InvokeC(GetK(GetC(I_5211, "pg", ref _ic5285[2674]), GetC(Q_5243, "k", ref _ic5285[2675])), "compareDocumentPosition", ref _mc5289[622], GetK(GetC(I_5211, "pg", ref _ic5285[2672]), GetC(O_5281, "o", ref _ic5285[2673]))))) & ToInt32(4D)))) ? "" : "none")));
if (!SEq(GetC(GetC(GetC(O_5281, "e", ref _ic5285[2676]), "style", ref _ic5285[2677]), "display", ref _ic5285[2678]), dp_5288)) {
SetC(GetC(GetC(O_5281, "e", ref _ic5285[2679]), "style", ref _ic5285[2680]), "display", dp_5288, ref _ic5285[2681]);
}
}
}
od_5283 = (InvokeC(GetC(O_5281, "src", ref _ic5285[2682]), "getAttribute", ref _mc5289[623], ((V)("d"))) is var _t5290 && Truthy(_t5290) ? _t5290 : ((V)("")));
if (((SEq(GetC(O_5281, "d", ref _ic5285[2683]), od_5283) && SEq(GetC(O_5281, "dd", ref _ic5285[2684]), dd_5245)) && !(Truthy(GetC(T_5216, "dirty", ref _ic5285[2685]))))) {
return default;
}
SetC(O_5281, "d", od_5283, ref _ic5285[2686]);
SetC(O_5281, "dd", dd_5245, ref _ic5285[2687]);
InvokeC(GetC(O_5281, "e", ref _ic5285[2688]), "setAttribute", ref _mc5289[624], ((V)("d")), dd_5245);
InvokeC(GetC(O_5281, "c", ref _ic5285[2689]), "setAttribute", ref _mc5289[625], ((V)("d")), od_5283);
k_5284 = (SEqS(GetC(O_5281, "o", ref _ic5285[2690]), "body") ? 1.6 : 1D);
InvokeC(GetC(O_5281, "c", ref _ic5285[2691]), "setAttribute", ref _mc5289[626], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H408(((ToNum(dx_5220) * 2.2) * k_5284))).S(" ").N(H408(((2.6 + (Max(0D, ToNum(dy_5221)) * 1.8)) * k_5284))).S(")").End())));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
SetC(T_5216, "dirty", ((V)(0D)), ref _ic5224[2694]);
if (Truthy((GetC(T_5216, "whOL", ref _ic5224[2695]) is var _t5292 && !Truthy(_t5292) ? _t5292 : GetC(T_5216, "lw", ref _ic5224[2696])))) {
InvokeC(GetC(GetC(I_5211, "E", ref _ic5224[2703]), "wh", ref _ic5224[2704]), "forEach", ref _mc5291[633], Fn((V _arrowThis5301, int _argc5293, V w_5299, V i_5300, V _a5297, V _a5298, V[] _rest5294) => {
MC[] _mc5306 = _mc;
IC[] _ic5305 = _ic;
V q_5302 = default;
V d_5303 = default;
V o_5304 = default;
q_5302 = GetK(GetC(GetC(T_5216, "whOL", ref _ic5305[2697]), "ps", ref _ic5305[2698]), i_5300);
if (!(Truthy(q_5302))) {
return default;
}
d_5303 = (InvokeC(w_5299, "getAttribute", ref _mc5306[629], ((V)("d"))) is var _t5307 && Truthy(_t5307) ? _t5307 : ((V)("")));
o_5304 = InvokeC(w_5299, "getAttribute", ref _mc5306[630], ((V)("opacity")));
if (!SEq(GetC(q_5302, "_d", ref _ic5305[2699]), d_5303)) {
SetC(q_5302, "_d", d_5303, ref _ic5305[2700]);
InvokeC(q_5302, "setAttribute", ref _mc5306[631], ((V)("d")), d_5303);
}
if (!SEq(GetC(q_5302, "_o", ref _ic5305[2701]), o_5304)) {
SetC(q_5302, "_o", o_5304, ref _ic5305[2702]);
if (!o_5304.IsNullish) {
InvokeC(q_5302, "setAttribute", ref _mc5306[632], ((V)("opacity")), ((V)(H408(Min(1D, (ToNum(o_5304) / 0.8))))));
}
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(I_5211, "faceW", ref _ic5224[2705]))) {
InvokeC((GetC(GetC(I_5211, "E", ref _ic5224[2718]), "eyes", ref _ic5224[2719]) is var _t5324 && Truthy(_t5324) ? _t5324 : Arr()), "forEach", ref _mc5291[640], Fn((V _arrowThis5315, int _argc5308, V o_5314, V _a5311, V _a5312, V _a5313, V[] _rest5309) => {
MC[] _mc5321 = _mc;
IC[] _ic5320 = _ic;
V ed_5316 = default;
V sw_5317 = default;
double w_5318 = 0;
V op_5319 = default;
if (!(Truthy(GetC(o_5314, "ring", ref _ic5320[2706])))) {
return default;
}
ed_5316 = (InvokeC(GetC(o_5314, "e", ref _ic5320[2707]), "getAttribute", ref _mc5321[634], ((V)("d"))) is var _t5322 && Truthy(_t5322) ? _t5322 : ((V)("")));
sw_5317 = (((V)(ToNum(InvokeC(GetC(o_5314, "e", ref _ic5320[2708]), "getAttribute", ref _mc5321[635], ((V)("stroke-width")))))) is var _t5323 && Truthy(_t5323) ? _t5323 : ((V)(0D)));
w_5318 = H408(ToNum(Add(sw_5317, ((V)((ToNum(GetC(I_5211, "faceW", ref _ic5320[2709])) * 1.7))))));
op_5319 = InvokeC(GetC(o_5314, "e", ref _ic5320[2710]), "getAttribute", ref _mc5321[636], ((V)("opacity")));
if (!SEq(GetC(o_5314, "ringD", ref _ic5320[2711]), ed_5316)) {
SetC(o_5314, "ringD", ed_5316, ref _ic5320[2712]);
InvokeC(GetC(o_5314, "ring", ref _ic5320[2713]), "setAttribute", ref _mc5321[637], ((V)("d")), ed_5316);
}
if (!SEqN(GetC(o_5314, "ringW", ref _ic5320[2714]), w_5318)) {
SetC(o_5314, "ringW", ((V)(w_5318)), ref _ic5320[2715]);
InvokeC(GetC(o_5314, "ring", ref _ic5320[2716]), "setAttribute", ref _mc5321[638], ((V)("stroke-width")), ((V)(w_5318)));
}
if (!op_5319.IsNullish) {
InvokeC(GetC(o_5314, "ring", ref _ic5320[2717]), "setAttribute", ref _mc5321[639], ((V)("opacity")), op_5319);
}
return default;
}, 1, "", true));
}
len_5222 = (ToNum((GetC(L_5217, "castLen", ref _ic5224[2720]) is var _t5325 && Truthy(_t5325) ? _t5325 : ((V)(16D)))) * (1D - Min(1D, (ToNum(gl_5215) / 60D))));
off_5223 = ((ToNum(dx_5220) * len_5222) * 0.55);
Call(S_5218, V.Undef, GetC(T_5216, "cast", ref _ic5224[2721]), ((V)("cx")), Add(cx_5219, ((V)(off_5223))));
Call(S_5218, V.Undef, GetC(T_5216, "cast", ref _ic5224[2722]), ((V)("cy")), Add(Add(G_5213, ((V)(0.8))), ((V)((System.Math.Abs(ToNum(dy_5221)) * 0.6)))));
Call(S_5218, V.Undef, GetC(T_5216, "cast", ref _ic5224[2723]), ((V)("rx")), ((V)(((27D * (1D + (ToNum(sq_5214) * 0.45))) + (System.Math.Abs(off_5223) * 0.8)))));
Call(S_5218, V.Undef, GetC(T_5216, "cast", ref _ic5224[2724]), ((V)("ry")), ((V)((6.2 * (1D - (ToNum(gl_5215) / 90D))))));
InvokeC(GetC(T_5216, "cast", ref _ic5224[2726]), "setAttribute", ref _mc5291[641], ((V)("opacity")), ((V)(H408((ToNum((GetC(L_5217, "cast", ref _ic5224[2725]) is var _t5326 && Truthy(_t5326) ? _t5326 : ((V)(0D)))) * Max(0D, (1D - (ToNum(gl_5215) / 45D))))))));
return default;
}, 5, "litTick", false);
mount_106 = Fn((V _self5327, int _argc5328, V host_5334, V key_5335, V opts_5336, V _a5333, V[] _rest5329) => {
MC[] _mc5351 = _mc;
IC[] _ic5346 = _ic;
V ak0_5337 = default;
V D_5338 = default;
V u_5339 = default;
V now_5340 = default;
V I_5341 = default;
V wrap_5342 = default;
V svg_5343 = default;
V loc_5344 = default;
V up_5345 = default;
if (_self5327.IsNullish) _self5327 = GlobalV;
ak0_5337 = key_5335;
key_5335 = ((GetC(GV("window", ref _ic5346[2727]), "SQ_ALIAS", ref _ic5346[2728]) is var _t5347 && !Truthy(_t5347) ? _t5347 : GetK(GetC(GV("window", ref _ic5346[2729]), "SQ_ALIAS", ref _ic5346[2730]), key_5335)) is var _t5348 && Truthy(_t5348) ? _t5348 : key_5335);
opts_5336 = (opts_5336 is var _t5349 && Truthy(_t5349) ? _t5349 : NewObj(0).V);
D_5338 = (GetK(DEFS_42, key_5335) is var _t5350 && Truthy(_t5350) ? _t5350 : GetC(DEFS_42, "mittens", ref _ic5346[2731]));
u_5339 = ((V)(JsStrBuf.Begin().S("rv").N(++UID_79).End()));
now_5340 = InvokeC(GV("performance", ref _ic5346[2732]), "now", ref _mc5351[642]);
I_5341 = NewObj(33).Put("D", D_5338).Put("lookM", (!GetC(opts_5336, "look", ref _ic5346[2734]).IsNullish ? ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(GetC(opts_5336, "look", ref _ic5346[2733]))) | ToInt32(0D))))))) : V.Null)).Put("onState", GetC(opts_5336, "onState", ref _ic5346[2735])).Put("cur", Lit(ref _sh[59], _ln[59], ((V)("idle")), now_5340)).Put("prev", V.Null).Put("shots", Arr()).Put("press", (false ? V.True : V.False)).Put("spinOff", ((V)(0D))).Put("ptr", V.Null).Put("gl", Arr(((V)(0D)), ((V)(0D)))).Put("glAt", Add(now_5340, ((V)(1200D)))).Put("blinkT", ((V)((-1000000000D)))).Put("blinkAt", Add(now_5340, ((V)(1500D)))).Put("dbl", (false ? V.True : V.False)).Put("hs", ((V)(0D))).Put("lastSpin", V.Null).Put("queue", Arr()).Put("ctr", NewObj(0).V).Put("ctT", NewObj(0).V).Put("emL", NewObj(0).V).Put("parts", Arr()).Put("fidgets", (!SEq(GetC(opts_5336, "fidgets", ref _ic5346[2736]), (false ? V.True : V.False)) ? V.True : V.False)).Put("ak", ak0_5337).Put("flw", New(Fol_25, ((V)(1D)), ((V)(8D)))).Put("fex", New(Fol_25, ((V)(0D)), ((V)(22D)))).Put("fey", New(Fol_25, ((V)(0D)), ((V)(22D)))).Put("fhx", New(Fol_25, ((V)(0D)), ((V)(6.5)))).Put("fhy", New(Fol_25, ((V)(0D)), ((V)(6.5)))).Put("fp", New(Fol_25, ((V)(0D)), ((V)(14D)))).Put("fs", New(Fol_25, ((V)(0D)), ((V)(18D)), ((V)(0.55)))).Put("fx", New(Fol_25, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fl", New(Fol_25, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fsp", New(Fol_25, ((V)(0D)), ((V)(7D)), ((V)(0.7)))).V;
wrap_5342 = InvokeC(GV("document", ref _ic5346[2737]), "createElement", ref _mc5351[643], ((V)("div")));
SetC(GetC(wrap_5342, "style", ref _ic5346[2738]), "cssText", ((V)("position:relative;width:100%;height:100%;touch-action:none;cursor:pointer;user-select:none;-webkit-user-select:none;will-change:opacity;")), ref _ic5346[2739]);
SetC(host_5334, "innerHTML", ((V)("")), ref _ic5346[2740]);
InvokeC(host_5334, "appendChild", ref _mc5351[644], wrap_5342);
svg_5343 = Call(mk_40, V.Undef, ((V)("svg")), Lit(ref _sh[60], _ln[60], ((V)("0 0 100 100")), ((V)("100%")), ((V)("100%"))));
SetC(GetC(svg_5343, "style", ref _ic5346[2741]), "cssText", ((V)("position:absolute;inset:0;overflow:visible;pointer-events:none;")), ref _ic5346[2742]);
InvokeC(wrap_5342, "appendChild", ref _mc5351[645], svg_5343);
if (Truthy(((!(Truthy(GetK(DEFS_42, key_5335))) ? V.True : V.False) is var _t5352 && !Truthy(_t5352) ? _t5352 : GetC(GV("window", ref _ic5346[2743]), "RiveGeneric", ref _ic5346[2744])))) {
SetC(I_5341, "generic", (true ? V.True : V.False), ref _ic5346[2745]);
SetC(I_5341, "key", key_5335, ref _ic5346[2746]);
SetC(I_5341, "u", u_5339, ref _ic5346[2747]);
InvokeC(GetC(GV("window", ref _ic5346[2748]), "RiveGeneric", ref _ic5346[2749]), "build", ref _mc5351[646], I_5341, svg_5343, key_5335, Lit(ref _sh[61], _ln[61], mk_40, ellS_27, ellS1_29, ellAx1_38, toD_32, parsePath_26, ellAx_37, smoothD_33, SM_16, clamp_13, lerp_15, r2_14, ((V)(D2R_11)), ((V)(TAU_12)), Fol_25, earSec_39, flat_34, hull_35, closedD_36));
} else {
V g_5353 = default;
V FUR_5354 = default;
V CF_5355 = default;
V pg_5356 = default;
V E_5357 = default;
V face_5358 = default;
V wg_5359 = default;
V t0_5360 = default;
V t1_5361 = default;
V t2_5362 = default;
V t3_5363 = default;
V cub_5364 = default;
SetC(I_5341, "key", key_5335, ref _ic5346[2750]);
g_5353 = GetC(GetC(D_5338, "c", ref _ic5346[2751]), "g", ref _ic5346[2752]);
SetC(Call(mk_40, V.Undef, ((V)("defs")), NewObj(0).V, svg_5343), "innerHTML", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"g").V(u_5339).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(g_5353, 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(g_5353, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(g_5353, 2)).S("\"/></radialGradient>").S((Truthy(GetC(GetC(D_5338, "c", ref _ic5346[2759]), "ge", ref _ic5346[2760])) ? JsStrBuf.Begin().S("<radialGradient id=\"ge").V(u_5339).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(GetC(GetC(D_5338, "c", ref _ic5346[2753]), "ge", ref _ic5346[2754]), 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(GetC(GetC(D_5338, "c", ref _ic5346[2755]), "ge", ref _ic5346[2756]), 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(GetC(GetC(D_5338, "c", ref _ic5346[2757]), "ge", ref _ic5346[2758]), 2)).S("\"/></radialGradient>").End() : "")).S("<radialGradient id=\"ey").V(u_5339).S("\" cx=\"35%\" cy=\"30%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#6b5470\"/><stop offset=\"1\" stop-color=\"#2a1a30\"/></radialGradient>").S("<filter id=\"ft").V(u_5339).S("\" x=\"-15%\" y=\"-15%\" width=\"130%\" height=\"130%\">").V(Call(fabricFx_9, V.Undef)).S("<feComposite in2=\"SourceGraphic\" operator=\"in\"/><feBlend in=\"SourceGraphic\" mode=\"multiply\"/></filter>").S("<clipPath id=\"fc").V(u_5339).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5351[647], Fn((V _arrowThis5372, int _argc5365, V i_5371, V _a5368, V _a5369, V _a5370, V[] _rest5366) => {
return ((V)(JsStrBuf.Begin().S("<clipPath id=\"fk").V(i_5371).V(u_5339).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ek").V(i_5371).V(u_5339).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End()));
}, 1, "", true)), "join", ref _mc5351[648], ((V)("")))).S("<clipPath id=\"ec0").V(u_5339).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ec1").V(u_5339).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())), ref _ic5346[2761]);
if (Truthy(((SEqS(key_5335, "mittens") ? V.True : V.False) is var _t5373 && !Truthy(_t5373) ? _t5373 : GetC(D_5338, "arms", ref _ic5346[2762])))) {
SetC(I_5341, "hkx", ((V)((System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_5338, "arms", ref _ic5346[2763]), 0), "e", ref _ic5346[2764]), 0)))) / 18D))), ref _ic5346[2765]);
}
if (Truthy((((((!SEqS(key_5335, "mittens") && !(Truthy(GetC(D_5338, "mittensFrame", ref _ic5346[2766])))) ? V.True : V.False) is var _t5374 && !Truthy(_t5374) ? _t5374 : GetC(D_5338, "mouth", ref _ic5346[2767])) is var _t5375 && !Truthy(_t5375) ? _t5375 : GetC(D_5338, "eyes", ref _ic5346[2768])) is var _t5376 && !Truthy(_t5376) ? _t5376 : GetC(D_5338, "arms", ref _ic5346[2769])))) {
double pawY_5377 = 0;
V pawX_5378 = default;
V MY_5379 = default;
V CY_5380 = default;
V pl_5381 = default;
double kx_5382 = 0;
double mxk_5383 = 0;
pawY_5377 = (ToNum(Add(GetI(GetC(GetI(GetC(D_5338, "arms", ref _ic5346[2770]), 0), "e", ref _ic5346[2771]), 1), GetI(GetC(GetI(GetC(D_5338, "arms", ref _ic5346[2772]), 1), "e", ref _ic5346[2773]), 1))) / 2D);
pawX_5378 = GetI(GetC(GetI(GetC(D_5338, "arms", ref _ic5346[2774]), 0), "e", ref _ic5346[2775]), 0);
MY_5379 = Arr(((V)(17D)), ((V)(47D)), ((V)(58D)), ((V)(76D)), ((V)(95.5)));
CY_5380 = InvokeC(Arr(GetC(D_5338, "top", ref _ic5346[2776]), GetI(GetI(GetC(D_5338, "eyes", ref _ic5346[2777]), 0), 1), GetI(GetC(D_5338, "mouth", ref _ic5346[2778]), 1), ((V)(pawY_5377)), GetC(D_5338, "G", ref _ic5346[2779])), "map", ref _mc5351[649], Fn((V _arrowThis5393, int _argc5384, V v_5390, V i_5391, V a2_5392, V _a5389, V[] _rest5385) => {
return (Truthy((i_5391 is var _t5394 && !Truthy(_t5394) ? _t5394 : (Le(v_5390, GetIdx(a2_5392, (ToNum(i_5391) - 1D))) ? V.True : V.False))) ? Add(GetIdx(a2_5392, (ToNum(i_5391) - 1D)), ((V)(1D))) : v_5390);
}, 3, "", true));
pl_5381 = Fn((V _arrowThis5404, int _argc5395, V A_5401, V B_5402, V v_5403, V _a5400, V[] _rest5396) => {
{
double i_5405 = 0;
i_5405 = 1D;
while (true) {
if (!(Lt(((V)(i_5405)), GetLen(A_5401)))) break;
if ((Le(v_5403, GetIdx(A_5401, i_5405)) || (i_5405 == (ToNum(GetLen(A_5401)) - 1D)))) {
return Add(GetIdx(B_5402, (i_5405 - 1D)), ((V)((((ToNum(v_5403) - ToNum(GetIdx(A_5401, (i_5405 - 1D)))) * (ToNum(GetIdx(B_5402, i_5405)) - ToNum(GetIdx(B_5402, (i_5405 - 1D))))) / (ToNum(GetIdx(A_5401, i_5405)) - ToNum(GetIdx(A_5401, (i_5405 - 1D))))))));
}
i_5405++;
}
}
return default;
}, 3, "", true);
kx_5382 = Max(0.5, (System.Math.Abs((50D - ToNum(pawX_5378))) / 18D));
mxk_5383 = ((System.Math.Abs((50D - ToNum(GetI(GetC(D_5338, "mouth", ref _ic5346[2780]), 0)))) < 1D) ? 1D : 1D);
SetC(I_5341, "mapHand", FnTup((V _arrowThis5415, int _argc5407, V inX_5413, V hy_5414, V _a5411, V _a5412, V[] _rest5408) => {
return new Tup(((V)((ToNum(inX_5413) * kx_5382))), ((V)((ToNum(Call(pl_5381, V.Undef, MY_5379, CY_5380, Add(((V)(76D)), hy_5414))) - pawY_5377))));
}, 2, "", true), ref _ic5346[2781]);
SetC(I_5341, "foodK", ((V)(Max(0.05, Min(1.5, ((pawY_5377 - ToNum(GetI(GetC(D_5338, "mouth", ref _ic5346[2782]), 1))) / 18D))))), ref _ic5346[2783]);
SetC(I_5341, "toM", FnTup((V _arrowThis5424, int _argc5416, V x_5422, V y_5423, V _a5420, V _a5421, V[] _rest5417) => {
IC[] _ic5425 = _ic;
return new Tup(((V)((50D + (((ToNum(x_5422) - ToNum(GetI(GetC(D_5338, "head", ref _ic5425[2784]), 0))) / ToNum(GetI(GetC(D_5338, "head", ref _ic5425[2785]), 2))) * 29D)))), Call(pl_5381, V.Undef, CY_5380, MY_5379, y_5423));
}, 2, "", true), ref _ic5346[2786]);
SetC(I_5341, "fromM", FnTup((V _arrowThis5434, int _argc5426, V x_5432, V y_5433, V _a5430, V _a5431, V[] _rest5427) => {
IC[] _ic5435 = _ic;
return new Tup(Add(GetI(GetC(D_5338, "head", ref _ic5435[2787]), 0), ((V)((((ToNum(x_5432) - 50D) / 29D) * ToNum(GetI(GetC(D_5338, "head", ref _ic5435[2788]), 2)))))), Call(pl_5381, V.Undef, MY_5379, CY_5380, y_5433));
}, 2, "", true), ref _ic5346[2789]);
}
FUR_5354 = ((V)(JsStrBuf.Begin().S("url(#g").V(u_5339).S(")").End()));
CF_5355 = Fn((V _arrowThis5443, int _argc5436, V f_5442, V _a5439, V _a5440, V _a5441, V[] _rest5437) => {
MC[] _mc5444 = _mc;
return (Truthy(f_5442) ? InvokeC(((V)(ToStrS(f_5442))), "replace", ref _mc5444[650], NewRegExp(RX7, "url\\(#([^)]+)\\)", ""), ((V)(JsStrBuf.Begin().S("url(#$1").V(u_5339).S(")").End()))) : FUR_5354);
}, 1, "", true);
InvokeC(InvokeC(svg_5343, "querySelector", ref _mc5351[651], ((V)("defs"))), "insertAdjacentHTML", ref _mc5351[652], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"phz").V(u_5339).S("\"><stop offset=\"0\" stop-color=\"#cbcac7\" stop-opacity=\"0.85\"/><stop offset=\"0.5\" stop-color=\"#d3d2cf\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#d9d8d5\" stop-opacity=\"0\"/></radialGradient>").End())));
if (Truthy(GetC(D_5338, "grads", ref _ic5346[2790]))) {
InvokeC(InvokeC(svg_5343, "querySelector", ref _mc5351[657], ((V)("defs"))), "insertAdjacentHTML", ref _mc5351[658], ((V)("beforeend")), InvokeC(InvokeC(Object_keys(GetC(D_5338, "grads", ref _ic5346[2792])), "map", ref _mc5351[655], Fn((V _arrowThis5452, int _argc5445, V id_5451, V _a5448, V _a5449, V _a5450, V[] _rest5446) => {
MC[] _mc5466 = _mc;
IC[] _ic5465 = _ic;
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_5451).V(u_5339).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\">").V(InvokeC(InvokeC(GetK(GetC(D_5338, "grads", ref _ic5465[2791]), id_5451), "map", ref _mc5466[653], Fn((V _arrowThis5464, int _argc5453, V _a5455, V _a5456, V _a5457, V _a5458, V[] _rest5454) => {
V o_5461 = default;
V c_5463 = default;
{ V _t5459 = ListOf(_a5455);
{ V _t5460 = GetIdx(_t5459, 0D);
o_5461 = _t5460; }
{ V _t5462 = GetIdx(_t5459, 1D);
c_5463 = _t5462; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5461).S("\" stop-color=\"").V(c_5463).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5466[654], ((V)("")))).S("</radialGradient>").End()));
}, 1, "", true)), "join", ref _mc5351[656], ((V)(""))));
}
if (Truthy((GetC(D_5338, "mane", ref _ic5346[2793]) is var _t5467 && !Truthy(_t5467) ? _t5467 : GetC(GetC(D_5338, "mane", ref _ic5346[2794]), "hog", ref _ic5346[2795])))) {
V gs_5468 = default;
gs_5468 = ((GetC(D_5338, "grads", ref _ic5346[2796]) is var _t5470 && !Truthy(_t5470) ? _t5470 : GetK(GetC(D_5338, "grads", ref _ic5346[2797]), GetI((InvokeC(((V)(ToStrS(GetC(GetC(D_5338, "mane", ref _ic5346[2798]), "fill", ref _ic5346[2799])))), "match", ref _mc5351[659], NewRegExp(RX7, "url\\(#([^)]+)\\)", "")) is var _t5469 && Truthy(_t5469) ? _t5469 : Arr()), 1))) is var _t5471 && Truthy(_t5471) ? _t5471 : Arr(Arr(((V)("0")), ((V)("#a8794e"))), Arr(((V)("1")), ((V)("#5a3a22")))));
InvokeC(InvokeC(svg_5343, "querySelector", ref _mc5351[662], ((V)("defs"))), "insertAdjacentHTML", ref _mc5351[663], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"hg").V(u_5339).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"40\" cy=\"38\" r=\"58\">").V(InvokeC(InvokeC(gs_5468, "map", ref _mc5351[660], Fn((V _arrowThis5483, int _argc5472, V _a5474, V _a5475, V _a5476, V _a5477, V[] _rest5473) => {
V o_5480 = default;
V c_5482 = default;
{ V _t5478 = ListOf(_a5474);
{ V _t5479 = GetIdx(_t5478, 0D);
o_5480 = _t5479; }
{ V _t5481 = GetIdx(_t5478, 1D);
c_5482 = _t5481; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5480).S("\" stop-color=\"").V(c_5482).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5351[661], ((V)("")))).S("</radialGradient>").End())));
}
SetC(I_5341, "shadow", Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[62], _ln[62], ((V)("#6a1b9a")), ((V)(0.2))), svg_5343), ref _ic5346[2800]);
SetC(I_5341, "root", Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[63], _ln[63], ((V)(JsStrBuf.Begin().S("url(#ft").V(u_5339).S(")").End()))), svg_5343), ref _ic5346[2801]);
SetC(I_5341, "pg", NewObj(0).V, ref _ic5346[2802]);
SetC(I_5341, "u", u_5339, ref _ic5346[2803]);
InvokeC(Arr(((V)("mane")), ((V)("tail")), ((V)("footL")), ((V)("footR")), ((V)("body")), ((V)("coatB")), ((V)("earL")), ((V)("earR")), ((V)("head")), ((V)("maneF")), ((V)("collar")), ((V)("pup")), ((V)("prop")), ((V)("armL")), ((V)("armR"))), "forEach", ref _mc5351[664], Fn((V _arrowThis5491, int _argc5484, V k_5490, V _a5487, V _a5488, V _a5489, V[] _rest5485) => {
IC[] _ic5492 = _ic;
return SetK(GetC(I_5341, "pg", ref _ic5492[2805]), k_5490, Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(I_5341, "root", ref _ic5492[2804])));
}, 1, "", true));
pg_5356 = GetC(I_5341, "pg", ref _ic5346[2806]);
E_5357 = SetC(I_5341, "E", NewObj(0).V, ref _ic5346[2807]);
if (Truthy((GetC(D_5338, "collar", ref _ic5346[2808]) is var _t5493 && !Truthy(_t5493) ? _t5493 : GetC(GetC(D_5338, "collar", ref _ic5346[2809]), "ring", ref _ic5346[2810])))) {
V g_5494 = default;
V Q0_5495 = default;
V gb_5496 = default;
g_5494 = GetC(pg_5356, "collar", ref _ic5346[2811]);
InvokeC(InvokeC(svg_5343, "querySelector", ref _mc5351[665], ((V)("defs"))), "insertAdjacentHTML", ref _mc5351[666], ((V)("beforeend")), ((V)(JsStrBuf.Begin().V(Call(Fn((V _arrowThis5506, int _argc5499, V M_5505, V _a5502, V _a5503, V _a5504, V[] _rest5500) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tg").V(u_5339).S("\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(M_5505, 0)).S("\"/><stop offset=\"0.45\" stop-color=\"").V(GetI(M_5505, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(M_5505, 2)).S("\"/></radialGradient>").End()));
}, 1, "", true), V.Undef, ((GetC(D_5338, "tag", ref _ic5346[2812]) is var _t5497 && !Truthy(_t5497) ? _t5497 : GetC(GetC(D_5338, "tag", ref _ic5346[2813]), "metal", ref _ic5346[2814])) is var _t5498 && Truthy(_t5498) ? _t5498 : Arr(((V)("#fff7c4")), ((V)("#ffd84a")), ((V)("#c9921c")))))).S("<linearGradient id=\"bg").V(u_5339).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0a8\"/><stop offset=\"1\" stop-color=\"#c9921c\"/></linearGradient>").S("<filter id=\"csb").V(u_5339).S("\" x=\"-20%\" y=\"-50%\" width=\"140%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.7\"/></filter>").End())));
SetC(E_5357, "cr", Lit(ref _sh[77], _ln[77], Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[64], _ln[64], ((V)("none")), ((V)("#6a3d14")), ((V)(1.7)), ((V)(0.22)), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#csb").V(u_5339).S(")").End()))), g_5494), Array_from(Lit(ref _sh[65], _ln[65], ((V)(48D))), Fn((V _arrowThis5513, int _argc5507, V _a5509, V _a5510, V _a5511, V _a5512, V[] _rest5508) => {
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[66], _ln[66], ((V)(0.3)), ((V)("round"))), g_5494);
}, 0, "", true)), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[67], _ln[67], ((V)("none")), GetC(GetC(GetC(D_5338, "collar", ref _ic5346[2815]), "ring", ref _ic5346[2816]), "light", ref _ic5346[2817]), ((V)(0.6)), ((V)("round")), ((V)(0.85))), g_5494), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[68], _ln[68], ((V)("none")), GetC(GetC(GetC(D_5338, "collar", ref _ic5346[2818]), "ring", ref _ic5346[2819]), "dark", ref _ic5346[2820]), ((V)(0.55)), ((V)("round")), ((V)(0.7))), g_5494), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[69], _ln[69], ((V)("none")), (GetC(GetC(GetC(D_5338, "collar", ref _ic5346[2821]), "ring", ref _ic5346[2822]), "stitch", ref _ic5346[2823]) is var _t5514 && Truthy(_t5514) ? _t5514 : ((V)("#ffd6df"))), ((V)(0.32)), ((V)("0.9 0.75")), ((V)("round")), ((V)(0.8))), g_5494), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[70], _ln[70], ((V)(JsStrBuf.Begin().S("url(#bg").V(u_5339).S(")").End())), ((V)("#a8761a")), ((V)(0.35))), g_5494), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[71], _ln[71], GetC(GetC(GetC(D_5338, "collar", ref _ic5346[2824]), "ring", ref _ic5346[2825]), "dark", ref _ic5346[2826])), g_5494), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[72], _ln[72], ((V)("none")), ((V)("#c9921c")), ((V)(0.6)), ((V)("round"))), g_5494), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[73], _ln[73], ((V)("none")), (((GetC(D_5338, "tag", ref _ic5346[2827]) is var _t5515 && !Truthy(_t5515) ? _t5515 : GetC(GetC(D_5338, "tag", ref _ic5346[2828]), "metal", ref _ic5346[2829])) is var _t5516 && !Truthy(_t5516) ? _t5516 : GetI(GetC(GetC(D_5338, "tag", ref _ic5346[2830]), "metal", ref _ic5346[2831]), 3)) is var _t5517 && Truthy(_t5517) ? _t5517 : ((V)("#c9921c"))), ((V)(0.55))), g_5494), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[74], _ln[74], ((V)(JsStrBuf.Begin().S("url(#tg").V(u_5339).S(")").End())), (((GetC(D_5338, "tag", ref _ic5346[2832]) is var _t5518 && !Truthy(_t5518) ? _t5518 : GetC(GetC(D_5338, "tag", ref _ic5346[2833]), "metal", ref _ic5346[2834])) is var _t5519 && !Truthy(_t5519) ? _t5519 : GetI(GetC(GetC(D_5338, "tag", ref _ic5346[2835]), "metal", ref _ic5346[2836]), 3)) is var _t5520 && Truthy(_t5520) ? _t5520 : ((V)("#b07d14"))), ((V)(0.45))), g_5494), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[75], _ln[75], ((V)("none")), (((GetC(D_5338, "tag", ref _ic5346[2837]) is var _t5521 && !Truthy(_t5521) ? _t5521 : GetC(GetC(D_5338, "tag", ref _ic5346[2838]), "metal", ref _ic5346[2839])) is var _t5522 && !Truthy(_t5522) ? _t5522 : GetI(GetC(GetC(D_5338, "tag", ref _ic5346[2840]), "metal", ref _ic5346[2841]), 2)) is var _t5523 && Truthy(_t5523) ? _t5523 : ((V)("#e8b52c"))), ((V)(0.35))), g_5494), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[76], _ln[76], ((V)("#ffffff")), ((V)(0.75))), g_5494)), ref _ic5346[2842]);
InvokeC(InvokeC(svg_5343, "querySelector", ref _mc5351[667], ((V)("defs"))), "insertAdjacentHTML", ref _mc5351[668], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"cm").V(u_5339).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"#fff\"/><path fill=\"#fff\"/></mask>").End())));
Q0_5495 = GetC(E_5357, "cr", ref _ic5346[2843]);
gb_5496 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[78], _ln[78], ((V)(JsStrBuf.Begin().S("url(#cm").V(u_5339).S(")").End()))), g_5494);
InvokeC(g_5494, "insertBefore", ref _mc5351[669], gb_5496, GetC(g_5494, "firstChild", ref _ic5346[2844]));
InvokeC(InvokeC(Arr(GetC(Q0_5495, "sh", ref _ic5346[2852])), "concat", ref _mc5351[671], GetC(Q0_5495, "segs", ref _ic5346[2845]), Arr(GetC(Q0_5495, "hl", ref _ic5346[2846]), GetC(Q0_5495, "lo", ref _ic5346[2847]), GetC(Q0_5495, "st", ref _ic5346[2848]), GetC(Q0_5495, "bk", ref _ic5346[2849]), GetC(Q0_5495, "bki", ref _ic5346[2850]), GetC(Q0_5495, "bkp", ref _ic5346[2851]))), "forEach", ref _mc5351[672], Fn((V _arrowThis5531, int _argc5524, V e_5530, V _a5527, V _a5528, V _a5529, V[] _rest5525) => {
MC[] _mc5532 = _mc;
return InvokeC(gb_5496, "appendChild", ref _mc5532[670], e_5530);
}, 1, "", true));
SetC(Q0_5495, "mk", new ArrBuilder().Spread(InvokeC(svg_5343, "querySelectorAll", ref _mc5351[673], ((V)(JsStrBuf.Begin().S("#cm").V(u_5339).S(" path").End())))).V, ref _ic5346[2853]);
} else {
if (Truthy(GetC(D_5338, "collar", ref _ic5346[2854]))) {
SetC(E_5357, "collar", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[79], _ln[79], GetC(GetC(D_5338, "collar", ref _ic5346[2855]), "fill", ref _ic5346[2856])), GetC(pg_5356, "collar", ref _ic5346[2857])), ref _ic5346[2858]);
SetC(E_5357, "tag", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[80], _ln[80], GetC(GetC(D_5338, "tag", ref _ic5346[2859]), "fill", ref _ic5346[2860]), ((V)("#ffffff")), ((V)(0.8))), GetC(pg_5356, "collar", ref _ic5346[2861])), ref _ic5346[2862]);
}
}
if (Truthy(GetC(D_5338, "tail3", ref _ic5346[2863]))) {
InvokeC(InvokeC(svg_5343, "querySelector", ref _mc5351[674], ((V)("defs"))), "insertAdjacentHTML", ref _mc5351[675], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tb").V(u_5339).S("\"><stop offset=\"0\" stop-color=\"").V((GetC(GetC(D_5338, "c", ref _ic5346[2864]), "tailB", ref _ic5346[2865]) is var _t5533 && Truthy(_t5533) ? _t5533 : ((V)("#eba264")))).S("\"/><stop offset=\"0.55\" stop-color=\"").V((GetC(GetC(D_5338, "c", ref _ic5346[2866]), "tailB", ref _ic5346[2867]) is var _t5534 && Truthy(_t5534) ? _t5534 : ((V)("#eba264")))).S("\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"").V((GetC(GetC(D_5338, "c", ref _ic5346[2868]), "tailB", ref _ic5346[2869]) is var _t5535 && Truthy(_t5535) ? _t5535 : ((V)("#eba264")))).S("\" stop-opacity=\"0\"/></radialGradient>").End())));
SetC(E_5357, "tailT", InvokeC(Arr(((V)(1.55)), ((V)(1.25))), "map", ref _mc5351[676], Fn((V _arrowThis5542, int _argc5536, V _a5538, V _a5539, V _a5540, V _a5541, V[] _rest5537) => {
IC[] _ic5543 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[81], _ln[81], ((V)("none")), GetC(GetC(D_5338, "c", ref _ic5543[2870]), "tail", ref _ic5543[2871]), ((V)("round")), ((V)("round"))), GetC(pg_5356, "tail", ref _ic5543[2872]));
}, 0, "", true)), ref _ic5346[2873]);
if (Truthy(GetC(D_5338, "tailTaper", ref _ic5346[2874]))) {
SetC(E_5357, "tailF", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[82], _ln[82], GetC(GetC(D_5338, "c", ref _ic5346[2875]), "tail", ref _ic5346[2876])), GetC(pg_5356, "tail", ref _ic5346[2877])), ref _ic5346[2878]);
InvokeC(InvokeC(svg_5343, "querySelector", ref _mc5351[677], ((V)("defs"))), "insertAdjacentHTML", ref _mc5351[678], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<filter id=\"tsb").V(u_5339).S("\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.9\"/></filter>").End())));
SetC(E_5357, "tailS", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], (GetC(D_5338, "tailShade", ref _ic5346[2879]) is var _t5544 && Truthy(_t5544) ? _t5544 : ((V)("#c9873f"))), ((V)(0.38)), ((V)(JsStrBuf.Begin().S("url(#tsb").V(u_5339).S(")").End())), ((V)(JsStrBuf.Begin().S("url(#tsc").V(u_5339).S(")").End()))), GetC(pg_5356, "tail", ref _ic5346[2880])), ref _ic5346[2881]);
InvokeC(InvokeC(svg_5343, "querySelector", ref _mc5351[679], ((V)("defs"))), "insertAdjacentHTML", ref _mc5351[680], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"tsc").V(u_5339).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
SetC(E_5357, "tailSC", InvokeC(svg_5343, "querySelector", ref _mc5351[681], ((V)(JsStrBuf.Begin().S("#tsc").V(u_5339).S(" path").End()))), ref _ic5346[2882]);
}
}
SetC(E_5357, "tail", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[84], _ln[84], ((V)("none")), GetC(GetC(D_5338, "c", ref _ic5346[2883]), "tail", ref _ic5346[2884]), ((V)(7D)), ((V)("round")), ((V)("round"))), GetC(pg_5356, "tail", ref _ic5346[2885])), ref _ic5346[2886]);
SetC(E_5357, "tailH", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[85], _ln[85], ((V)("none")), (GetC(GetC(D_5338, "c", ref _ic5346[2887]), "tailHL", ref _ic5346[2888]) is var _t5545 && Truthy(_t5545) ? _t5545 : ((V)("#ffd2a3"))), ((V)(2D)), ((V)("round")), ((V)(0.55)), ((V)(1D))), GetC(pg_5356, "tail", ref _ic5346[2889])), ref _ic5346[2890]);
if (Truthy(GetC(D_5338, "tail3", ref _ic5346[2891]))) {
SetC(E_5357, "tailB", Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[86], _ln[86], ((V)(JsStrBuf.Begin().S("url(#tb").V(u_5339).S(")").End())), ((V)(1D))), GetC(pg_5356, "tail", ref _ic5346[2892])), ref _ic5346[2893]);
}
SetC(E_5357, "feet", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5351[683], Fn((V _arrowThis5553, int _argc5546, V i_5552, V _a5549, V _a5550, V _a5551, V[] _rest5547) => {
MC[] _mc5559 = _mc;
IC[] _ic5556 = _ic;
V p_5554 = default;
V lg_5555 = default;
p_5554 = GetK(pg_5356, ((V)((Truthy(i_5552) ? "footR" : "footL"))));
lg_5555 = (Truthy((GetC(D_5338, "web", ref _ic5556[2899]) is var _t5558 && !Truthy(_t5558) ? _t5558 : GetC(GetC(D_5338, "web", ref _ic5556[2900]), "leg", ref _ic5556[2901]))) ? Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[87], _ln[87], ((V)("none")), Call(CF_5355, V.Undef, (GetC(GetC(GetC(D_5338, "web", ref _ic5556[2894]), "leg", ref _ic5556[2895]), "fill", ref _ic5556[2896]) is var _t5557 && Truthy(_t5557) ? _t5557 : GetC(GetC(D_5338, "c", ref _ic5556[2897]), "foot", ref _ic5556[2898]))), ((V)("round"))), p_5554) : V.Null);
return Lit(ref _sh[90], _ln[90], lg_5555, Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[88], _ln[88], Call(CF_5355, V.Undef, GetC(GetC(D_5338, "c", ref _ic5556[2902]), "foot", ref _ic5556[2903]))), p_5554), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[89], _ln[89], GetC(GetC(D_5338, "c", ref _ic5556[2904]), "pad", ref _ic5556[2905]), ((V)(0.9)), ((V)(JsStrBuf.Begin().S("url(#fk").V(i_5552).V(u_5339).S(")").End()))), p_5554), InvokeC(svg_5343, "querySelector", ref _mc5559[682], ((V)(JsStrBuf.Begin().S("#fk").V(i_5552).V(u_5339).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5346[2906]);
if (Truthy(GetC(D_5338, "mane", ref _ic5346[2907]))) {
V ma_5560 = default;
ma_5560 = Lit(ref _sh[91], _ln[91], Call(CF_5355, V.Undef, GetC(GetC(D_5338, "mane", ref _ic5346[2908]), "fill", ref _ic5346[2909])), (Truthy(GetC(GetC(D_5338, "mane", ref _ic5346[2912]), "stroke", ref _ic5346[2913])) ? Call(CF_5355, V.Undef, GetC(GetC(D_5338, "mane", ref _ic5346[2910]), "stroke", ref _ic5346[2911])) : ((V)("none"))), (GetC(GetC(D_5338, "mane", ref _ic5346[2914]), "sw", ref _ic5346[2915]) is var _t5561 && Truthy(_t5561) ? _t5561 : ((V)(0D))), ((V)("round")));
SetC(E_5357, "mane", Call(mk_40, V.Undef, ((V)("path")), ma_5560, GetC(pg_5356, "mane", ref _ic5346[2916])), ref _ic5346[2917]);
if (Truthy(GetC(GetC(D_5338, "mane", ref _ic5346[2918]), "spiky", ref _ic5346[2919]))) {
SetC(E_5357, "maneF", Call(mk_40, V.Undef, ((V)("path")), ma_5560, GetC(pg_5356, "maneF", ref _ic5346[2920])), ref _ic5346[2921]);
}
}
SetC(E_5357, "body", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[92], _ln[92], Call(CF_5355, V.Undef, GetC(GetC(D_5338, "c", ref _ic5346[2922]), "body", ref _ic5346[2923]))), GetC(pg_5356, "body", ref _ic5346[2924])), ref _ic5346[2925]);
if (Truthy(GetC(D_5338, "hideBody", ref _ic5346[2926]))) {
SetC(GetC(GetC(E_5357, "body", ref _ic5346[2927]), "style", ref _ic5346[2928]), "display", ((V)("none")), ref _ic5346[2929]);
}
if (Truthy((GetC(D_5338, "belly", ref _ic5346[2930]) is var _t5562 && Truthy(_t5562) ? _t5562 : GetC(D_5338, "bellyD", ref _ic5346[2931])))) {
SetC(E_5357, "belly", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[93], _ln[93], Call(CF_5355, V.Undef, (Truthy(GetC(D_5338, "bellyD", ref _ic5346[2935])) ? GetC(GetC(D_5338, "bellyD", ref _ic5346[2932]), "fill", ref _ic5346[2933]) : GetI(GetC(D_5338, "belly", ref _ic5346[2934]), 4)))), GetC(pg_5356, "body", ref _ic5346[2936])), ref _ic5346[2937]);
}
SetC(E_5357, "bodyG", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[94], _ln[94], ((V)("#93b84a")), ((V)(0D))), GetC(pg_5356, "body", ref _ic5346[2938])), ref _ic5346[2939]);
if (Truthy(GetC(D_5338, "neck3", ref _ic5346[2940]))) {
SetC(E_5357, "neck3", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], Call(CF_5355, V.Undef, (GetC(GetC(D_5338, "neck3", ref _ic5346[2941]), "fill", ref _ic5346[2942]) is var _t5563 && Truthy(_t5563) ? _t5563 : GetC(GetC(D_5338, "c", ref _ic5346[2943]), "body", ref _ic5346[2944])))), GetC(pg_5356, "body", ref _ic5346[2945])), ref _ic5346[2946]);
InvokeC(GetC(pg_5356, "body", ref _ic5346[2949]), "insertBefore", ref _mc5351[684], GetC(E_5357, "neck3", ref _ic5346[2947]), GetC(E_5357, "body", ref _ic5346[2948]));
}
if (Truthy(GetC(D_5338, "lumps", ref _ic5346[2950]))) {
SetC(E_5357, "lumps", InvokeC(GetC(D_5338, "lumps", ref _ic5346[2955]), "map", ref _mc5351[685], Fn((V _arrowThis5571, int _argc5564, V L_5570, V _a5567, V _a5568, V _a5569, V[] _rest5565) => {
IC[] _ic5572 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[96], _ln[96], Call(CF_5355, V.Undef, (GetC(L_5570, "fill", ref _ic5572[2951]) is var _t5573 && Truthy(_t5573) ? _t5573 : GetC(GetC(D_5338, "c", ref _ic5572[2952]), "body", ref _ic5572[2953])))), GetC(pg_5356, "body", ref _ic5572[2954]));
}, 1, "", true)), ref _ic5346[2956]);
}
if (Truthy((GetC(D_5338, "spots3", ref _ic5346[2957]) is var _t5574 && !Truthy(_t5574) ? _t5574 : GetC(D_5338, "body3", ref _ic5346[2958])))) {
SetC(E_5357, "spots3", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], Call(CF_5355, V.Undef, (GetC(GetC(D_5338, "spots3", ref _ic5346[2959]), "fill", ref _ic5346[2960]) is var _t5575 && Truthy(_t5575) ? _t5575 : ((V)("#5a3a1e")))), (!GetC(GetC(D_5338, "spots3", ref _ic5346[2963]), "op", ref _ic5346[2964]).IsNullish ? GetC(GetC(D_5338, "spots3", ref _ic5346[2961]), "op", ref _ic5346[2962]) : ((V)(1D)))), GetC(pg_5356, "body", ref _ic5346[2965])), ref _ic5346[2966]);
}
SetC(E_5357, "ears", InvokeC(GetC(D_5338, "ears", ref _ic5346[2976]), "map", ref _mc5351[687], Fn((V _arrowThis5584, int _argc5576, V ed_5582, V i_5583, V _a5580, V _a5581, V[] _rest5577) => {
MC[] _mc5589 = _mc;
IC[] _ic5586 = _ic;
V p_5585 = default;
p_5585 = GetK(pg_5356, ((V)((GtN(GetC(ed_5582, "side", ref _ic5586[2967]), 0D) ? "earR" : "earL"))));
return Lit(ref _sh[100], _ln[100], Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[98], _ln[98], (Truthy(GetC(ed_5582, "fill", ref _ic5586[2971])) ? Call(CF_5355, V.Undef, GetC(ed_5582, "fill", ref _ic5586[2968])) : (Truthy(GetC(GetC(D_5338, "c", ref _ic5586[2969]), "ge", ref _ic5586[2970])) ? ((V)(JsStrBuf.Begin().S("url(#ge").V(u_5339).S(")").End())) : FUR_5354))), p_5585), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[99], _ln[99], Call(CF_5355, V.Undef, (GetC(ed_5582, "innerFill", ref _ic5586[2972]) is var _t5587 && Truthy(_t5587) ? _t5587 : GetC(GetC(D_5338, "c", ref _ic5586[2973]), "inner", ref _ic5586[2974]))), (GetC(ed_5582, "innerOp", ref _ic5586[2975]) is var _t5588 && Truthy(_t5588) ? _t5588 : ((V)(0.8))), ((V)(JsStrBuf.Begin().S("url(#ek").V(i_5583).V(u_5339).S(")").End()))), p_5585), InvokeC(svg_5343, "querySelector", ref _mc5589[686], ((V)(JsStrBuf.Begin().S("#ek").V(i_5583).V(u_5339).S(" path").End()))));
return default;
}, 2, "", true)), ref _ic5346[2977]);
InvokeC(GetC(D_5338, "ears", ref _ic5346[2985]), "forEach", ref _mc5351[690], Fn((V _arrowThis5598, int _argc5590, V ed_5596, V i_5597, V _a5594, V _a5595, V[] _rest5591) => {
MC[] _mc5603 = _mc;
IC[] _ic5600 = _ic;
V m_5599 = default;
if ((!(Truthy(GetC(ed_5596, "lobe", ref _ic5600[2978]))) && !(Truthy(((GetC(D_5338, "earSlide", ref _ic5600[2979]) is var _t5601 && !Truthy(_t5601) ? _t5601 : (!(Truthy(GetC(ed_5596, "flop", ref _ic5600[2980]))) ? V.True : V.False)) is var _t5602 && !Truthy(_t5602) ? _t5602 : (!(Truthy(GetC(ed_5596, "behind", ref _ic5600[2981]))) ? V.True : V.False)))))) {
return default;
}
m_5599 = Call(mk_40, V.Undef, ((V)("mask")), Lit(ref _sh[101], _ln[101], ((V)(JsStrBuf.Begin().S("em").V(i_5597).V(u_5339).End())), ((V)("userSpaceOnUse")), ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D))), InvokeC(svg_5343, "querySelector", ref _mc5603[688], ((V)("defs"))));
Call(mk_40, V.Undef, ((V)("rect")), Lit(ref _sh[102], _ln[102], ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D)), ((V)("#fff"))), m_5599);
SetC(GetK(GetC(E_5357, "ears", ref _ic5600[2982]), i_5597), "mk", Arr(Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[103], _ln[103], ((V)("#000"))), m_5599), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[104], _ln[104], ((V)("#000"))), m_5599)), ref _ic5600[2983]);
InvokeC(GetK(pg_5356, ((V)((GtN(GetC(ed_5596, "side", ref _ic5600[2984]), 0D) ? "earR" : "earL")))), "setAttribute", ref _mc5603[689], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#em").V(i_5597).V(u_5339).S(")").End())));
return default;
}, 2, "", true));
if (Truthy(GetC(D_5338, "tufts", ref _ic5346[2986]))) {
SetC(E_5357, "tuftB", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5356, "head", ref _ic5346[2987])), ref _ic5346[2988]);
}
SetC(E_5357, "skull", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[105], _ln[105], Call(CF_5355, V.Undef, GetC(GetC(D_5338, "c", ref _ic5346[2989]), "head", ref _ic5346[2990]))), GetC(pg_5356, "head", ref _ic5346[2991])), ref _ic5346[2992]);
SetC(E_5357, "hx", InvokeC((GetC(D_5338, "headExtra", ref _ic5346[2996]) is var _t5614 && Truthy(_t5614) ? _t5614 : Arr()), "map", ref _mc5351[691], Fn((V _arrowThis5611, int _argc5604, V h_5610, V _a5607, V _a5608, V _a5609, V[] _rest5605) => {
IC[] _ic5612 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[106], _ln[106], Call(CF_5355, V.Undef, GetC(h_5610, "fill", ref _ic5612[2993])), (GetC(h_5610, "op", ref _ic5612[2994]) is var _t5613 && Truthy(_t5613) ? _t5613 : ((V)(1D)))), GetC(pg_5356, "head", ref _ic5612[2995]));
}, 1, "", true)), ref _ic5346[2997]);
if (Truthy(GetC(D_5338, "crest", ref _ic5346[2998]))) {
SetC(E_5357, "crest", InvokeC(GetC(D_5338, "crest", ref _ic5346[3003]), "map", ref _mc5351[692], Fn((V _arrowThis5622, int _argc5615, V c_5621, V _a5618, V _a5619, V _a5620, V[] _rest5616) => {
IC[] _ic5623 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[107], _ln[107], Call(CF_5355, V.Undef, (GetC(c_5621, "fill", ref _ic5623[2999]) is var _t5624 && Truthy(_t5624) ? _t5624 : GetC(GetC(D_5338, "c", ref _ic5623[3000]), "inner", ref _ic5623[3001])))), GetC(pg_5356, "earL", ref _ic5623[3002]));
}, 1, "", true)), ref _ic5346[3004]);
}
if (Truthy(GetC(D_5338, "tufts", ref _ic5346[3005]))) {
SetC(E_5357, "tuftF", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5356, "head", ref _ic5346[3006])), ref _ic5346[3007]);
SetC(E_5357, "tuftG", InvokeC(GetC(D_5338, "tufts", ref _ic5346[3009]), "map", ref _mc5351[693], Fn((V _arrowThis5631, int _argc5625, V _a5627, V _a5628, V _a5629, V _a5630, V[] _rest5626) => {
IC[] _ic5632 = _ic;
return Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(E_5357, "tuftF", ref _ic5632[3008]));
}, 0, "", true)), ref _ic5346[3010]);
SetC(E_5357, "tufts", InvokeC(GetC(D_5338, "tufts", ref _ic5346[3013]), "map", ref _mc5351[694], Fn((V _arrowThis5641, int _argc5633, V t_5639, V i_5640, V _a5637, V _a5638, V[] _rest5634) => {
IC[] _ic5642 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], Call(CF_5355, V.Undef, (GetC(t_5639, "fill", ref _ic5642[3011]) is var _t5643 && Truthy(_t5643) ? _t5643 : ((V)("url(#wcr)"))))), GetK(GetC(E_5357, "tuftG", ref _ic5642[3012]), i_5640));
}, 2, "", true)), ref _ic5346[3014]);
SetC(E_5357, "tuftsB", InvokeC(GetC(D_5338, "tufts", ref _ic5346[3017]), "map", ref _mc5351[695], Fn((V _arrowThis5651, int _argc5644, V t_5650, V _a5647, V _a5648, V _a5649, V[] _rest5645) => {
IC[] _ic5652 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[109], _ln[109], Call(CF_5355, V.Undef, (GetC(t_5650, "fill", ref _ic5652[3015]) is var _t5653 && Truthy(_t5653) ? _t5653 : ((V)("url(#wcr)"))))), GetC(E_5357, "tuftB", ref _ic5652[3016]));
}, 1, "", true)), ref _ic5346[3018]);
SetC(E_5357, "tuftsW", InvokeC(GetC(D_5338, "tufts", ref _ic5346[3022]), "map", ref _mc5351[696], Fn((V _arrowThis5662, int _argc5654, V t_5660, V i_5661, V _a5658, V _a5659, V[] _rest5655) => {
IC[] _ic5663 = _ic;
return (Truthy(GetC(t_5660, "white", ref _ic5663[3021])) ? Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[110], _ln[110], (GetI(GetC(t_5660, "white", ref _ic5663[3019]), 3) is var _t5664 && Truthy(_t5664) ? _t5664 : ((V)("#fffef4")))), GetK(GetC(E_5357, "tuftG", ref _ic5663[3020]), i_5661)) : V.Null);
}, 2, "", true)), ref _ic5346[3023]);
InvokeC(InvokeC(svg_5343, "querySelector", ref _mc5351[699], ((V)("defs"))), "insertAdjacentHTML", ref _mc5351[700], ((V)("beforeend")), InvokeC(InvokeC(GetC(D_5338, "tufts", ref _ic5346[3024]), "map", ref _mc5351[697], Fn((V _arrowThis5673, int _argc5665, V t_5671, V i_5672, V _a5669, V _a5670, V[] _rest5666) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tfg").V(i_5672).V(u_5339).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"50\" cy=\"46\" r=\"60\"><stop offset=\"0\" stop-color=\"#000\"/><stop offset=\"0\" stop-color=\"#fff\"/></radialGradient>").S("<mask id=\"tfm").V(i_5672).V(u_5339).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><rect x=\"-60\" y=\"-60\" width=\"220\" height=\"220\" fill=\"url(#tfg").V(i_5672).V(u_5339).S(")\"/></mask>").End()));
}, 2, "", true)), "join", ref _mc5351[698], ((V)(""))));
InvokeC(GetC(E_5357, "tufts", ref _ic5346[3028]), "forEach", ref _mc5351[704], Fn((V _arrowThis5682, int _argc5674, V el_5680, V i_5681, V _a5678, V _a5679, V[] _rest5675) => {
MC[] _mc5685 = _mc;
IC[] _ic5684 = _ic;
V gq_5683 = default;
InvokeC(GetK(GetC(E_5357, "tuftG", ref _ic5684[3025]), i_5681), "setAttribute", ref _mc5685[701], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#tfm").V(i_5681).V(u_5339).S(")").End())));
gq_5683 = InvokeC(svg_5343, "querySelector", ref _mc5685[702], ((V)(JsStrBuf.Begin().S("#tfg").V(i_5681).V(u_5339).End())));
SetC(el_5680, "_g", gq_5683, ref _ic5684[3026]);
SetC(el_5680, "_s", InvokeC(gq_5683, "querySelectorAll", ref _mc5685[703], ((V)("stop"))), ref _ic5684[3027]);
return default;
}, 2, "", true));
}
face_5358 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[111], _ln[111], ((V)(JsStrBuf.Begin().S("url(#fc").V(u_5339).S(")").End()))), GetC(pg_5356, "head", ref _ic5346[3029]));
SetC(E_5357, "muzzle", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[112], _ln[112], GetC(GetC(D_5338, "c", ref _ic5346[3030]), "muzzle", ref _ic5346[3031])), face_5358), ref _ic5346[3032]);
InvokeC((GetC(E_5357, "hx", ref _ic5346[3034]) is var _t5696 && Truthy(_t5696) ? _t5696 : Arr()), "forEach", ref _mc5351[706], Fn((V _arrowThis5693, int _argc5686, V el_5692, V _a5689, V _a5690, V _a5691, V[] _rest5687) => {
MC[] _mc5695 = _mc;
IC[] _ic5694 = _ic;
return InvokeC(face_5358, "insertBefore", ref _mc5695[705], el_5692, GetC(E_5357, "muzzle", ref _ic5694[3033]));
}, 1, "", true));
SetC(E_5357, "tintR", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[113], _ln[113], ((V)("#ff4040")), ((V)(0D))), face_5358), ref _ic5346[3035]);
SetC(E_5357, "tintG", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[114], _ln[114], ((V)("#93b84a")), ((V)(0D))), face_5358), ref _ic5346[3036]);
SetC(E_5357, "stripes", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[115], _ln[115], ((V)("none")), GetC(GetC(D_5338, "c", ref _ic5346[3037]), "stripe", ref _ic5346[3038]), ((V)(2D)), ((V)("round"))), face_5358), ref _ic5346[3039]);
SetC(E_5357, "back", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[116], _ln[116], ((V)("none")), GetC(GetC(D_5338, "c", ref _ic5346[3040]), "stripe", ref _ic5346[3041]), (GetC(D_5338, "backW", ref _ic5346[3042]) is var _t5697 && Truthy(_t5697) ? _t5697 : ((V)(2.2))), ((V)("round"))), face_5358), ref _ic5346[3043]);
SetC(E_5357, "fx", InvokeC((GetC(D_5338, "faceExtra", ref _ic5346[3051]) is var _t5711 && Truthy(_t5711) ? _t5711 : Arr()), "map", ref _mc5351[707], Fn((V _arrowThis5705, int _argc5698, V fe_5704, V _a5701, V _a5702, V _a5703, V[] _rest5699) => {
IC[] _ic5706 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), (Truthy((GetC(fe_5704, "stroke", ref _ic5706[3049]) is var _t5710 && !Truthy(_t5710) ? _t5710 : (!(Truthy(GetC(fe_5704, "fill", ref _ic5706[3050]))) ? V.True : V.False))) ? Lit(ref _sh[117], _ln[117], ((V)("none")), GetC(fe_5704, "stroke", ref _ic5706[3044]), (GetC(fe_5704, "sw", ref _ic5706[3045]) is var _t5707 && Truthy(_t5707) ? _t5707 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[118], _ln[118], Call(CF_5355, V.Undef, GetC(fe_5704, "fill", ref _ic5706[3046])), (GetC(fe_5704, "stroke", ref _ic5706[3047]) is var _t5708 && Truthy(_t5708) ? _t5708 : ((V)("none"))), (GetC(fe_5704, "sw", ref _ic5706[3048]) is var _t5709 && Truthy(_t5709) ? _t5709 : ((V)(0D))))), face_5358);
}, 1, "", true)), ref _ic5346[3052]);
SetC(E_5357, "nose", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], GetC(GetC(D_5338, "c", ref _ic5346[3053]), "nose", ref _ic5346[3054])), face_5358), ref _ic5346[3055]);
if (Truthy(GetC(D_5338, "noseHL", ref _ic5346[3056]))) {
SetC(E_5357, "noseHL", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[120], _ln[120], ((V)("#ffffff"))), face_5358), ref _ic5346[3057]);
}
SetC(E_5357, "cheeks", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5351[708], Fn((V _arrowThis5718, int _argc5712, V _a5714, V _a5715, V _a5716, V _a5717, V[] _rest5713) => {
IC[] _ic5719 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[121], _ln[121], GetC(GetC(D_5338, "c", ref _ic5719[3058]), "cheek", ref _ic5719[3059])), face_5358);
}, 0, "", true)), ref _ic5346[3060]);
SetC(E_5357, "eyes", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5351[710], Fn((V _arrowThis5727, int _argc5720, V i_5726, V _a5723, V _a5724, V _a5725, V[] _rest5721) => {
MC[] _mc5731 = _mc;
V gg_5728 = default;
V e_5729 = default;
V hg_5730 = default;
gg_5728 = Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, face_5358);
e_5729 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[122], _ln[122], ((V)(JsStrBuf.Begin().S("url(#ey").V(u_5339).S(")").End())), ((V)("#2a1a30")), ((V)("round")), ((V)("round"))), gg_5728);
hg_5730 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[123], _ln[123], ((V)(JsStrBuf.Begin().S("url(#ec").V(i_5726).V(u_5339).S(")").End()))), gg_5728);
return Lit(ref _sh[127], _ln[127], gg_5728, e_5729, Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[124], _ln[124], ((V)("#a8dcff")), ((V)(0D))), hg_5730), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[125], _ln[125], ((V)("#fff"))), hg_5730), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[126], _ln[126], ((V)("#fff"))), hg_5730), InvokeC(svg_5343, "querySelector", ref _mc5731[709], ((V)(JsStrBuf.Begin().S("#ec").V(i_5726).V(u_5339).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5346[3061]);
if (Truthy((GetC(D_5338, "eyeDome", ref _ic5346[3062]) is var _t5732 && !Truthy(_t5732) ? _t5732 : GetC(E_5357, "tuftG", ref _ic5346[3063])))) {
InvokeC(GetC(E_5357, "eyes", ref _ic5346[3067]), "forEach", ref _mc5351[712], Fn((V _arrowThis5741, int _argc5733, V o_5739, V i_5740, V _a5737, V _a5738, V[] _rest5734) => {
MC[] _mc5743 = _mc;
IC[] _ic5742 = _ic;
if (Truthy(GetK(GetC(E_5357, "tuftG", ref _ic5742[3064]), i_5740))) {
InvokeC(GetK(GetC(E_5357, "tuftG", ref _ic5742[3066]), i_5740), "appendChild", ref _mc5743[711], GetC(o_5739, "g", ref _ic5742[3065]));
}
return default;
}, 2, "", true));
}
SetC(E_5357, "mopen", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[128], _ln[128], ((V)("#7a2a40"))), face_5358), ref _ic5346[3068]);
SetC(E_5357, "tongue", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[129], _ln[129], ((V)("#ff8fa3"))), face_5358), ref _ic5346[3069]);
SetC(E_5357, "mouth", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[130], _ln[130], ((V)("none")), GetC(GetC(D_5338, "c", ref _ic5346[3070]), "mouth", ref _ic5346[3071]), ((V)(1.2)), ((V)("round")), ((V)("round"))), face_5358), ref _ic5346[3072]);
SetC(E_5357, "tout", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], ((V)("#ff7f9a")), ((V)("#e0607e")), ((V)(0.3)), ((V)(0D))), face_5358), ref _ic5346[3073]);
wg_5359 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[132], _ln[132], ((V)("none")), GetC(GetC(D_5338, "c", ref _ic5346[3074]), "whisker", ref _ic5346[3075]), ((V)(0.9)), ((V)("round"))), GetC(pg_5356, "head", ref _ic5346[3076]));
SetC(E_5357, "wh", InvokeC(GetC(D_5338, "whiskers", ref _ic5346[3077]), "map", ref _mc5351[713], Fn((V _arrowThis5750, int _argc5744, V _a5746, V _a5747, V _a5748, V _a5749, V[] _rest5745) => {
return Call(mk_40, V.Undef, ((V)("path")), NewObj(0).V, wg_5359);
}, 0, "", true)), ref _ic5346[3078]);
if (Truthy(GetC(D_5338, "snout", ref _ic5346[3079]))) {
if (Truthy(GetC(GetC(D_5338, "snout", ref _ic5346[3080]), "jaw", ref _ic5346[3081]))) {
SetC(E_5357, "snoutJ", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[133], _ln[133], Call(CF_5355, V.Undef, ((GetC(GetC(GetC(D_5338, "snout", ref _ic5346[3082]), "jaw", ref _ic5346[3083]), "fill", ref _ic5346[3084]) is var _t5751 && Truthy(_t5751) ? _t5751 : GetC(GetC(D_5338, "snout", ref _ic5346[3085]), "fill", ref _ic5346[3086])) is var _t5752 && Truthy(_t5752) ? _t5752 : GetC(GetC(D_5338, "c", ref _ic5346[3087]), "muzzle", ref _ic5346[3088]))), (GetC(GetC(D_5338, "snout", ref _ic5346[3089]), "stroke", ref _ic5346[3090]) is var _t5753 && Truthy(_t5753) ? _t5753 : ((V)("none"))), (GetC(GetC(D_5338, "snout", ref _ic5346[3091]), "sw", ref _ic5346[3092]) is var _t5754 && Truthy(_t5754) ? _t5754 : ((V)(0D)))), GetC(pg_5356, "head", ref _ic5346[3093])), ref _ic5346[3094]);
}
SetC(E_5357, "snout", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[134], _ln[134], Call(CF_5355, V.Undef, (GetC(GetC(D_5338, "snout", ref _ic5346[3095]), "fill", ref _ic5346[3096]) is var _t5755 && Truthy(_t5755) ? _t5755 : GetC(GetC(D_5338, "c", ref _ic5346[3097]), "muzzle", ref _ic5346[3098]))), (GetC(GetC(D_5338, "snout", ref _ic5346[3099]), "stroke", ref _ic5346[3100]) is var _t5756 && Truthy(_t5756) ? _t5756 : ((V)("none"))), (GetC(GetC(D_5338, "snout", ref _ic5346[3101]), "sw", ref _ic5346[3102]) is var _t5757 && Truthy(_t5757) ? _t5757 : ((V)(0D)))), GetC(pg_5356, "head", ref _ic5346[3103])), ref _ic5346[3104]);
SetC(E_5357, "snoutN", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[135], _ln[135], Call(CF_5355, V.Undef, ((GetC(GetC(D_5338, "snout", ref _ic5346[3105]), "nose", ref _ic5346[3106]) is var _t5758 && !Truthy(_t5758) ? _t5758 : GetC(GetC(GetC(D_5338, "snout", ref _ic5346[3107]), "nose", ref _ic5346[3108]), "fill", ref _ic5346[3109])) is var _t5759 && Truthy(_t5759) ? _t5759 : ((V)("#3a2340"))))), GetC(pg_5356, "head", ref _ic5346[3110])), ref _ic5346[3111]);
SetC(E_5357, "snoutH", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[136], _ln[136], ((V)("#ffffff"))), GetC(pg_5356, "head", ref _ic5346[3112])), ref _ic5346[3113]);
}
SetC(E_5357, "armT", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5351[714], Fn((V _arrowThis5767, int _argc5760, V i_5766, V _a5763, V _a5764, V _a5765, V[] _rest5761) => {
IC[] _ic5768 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[137], _ln[137], ((V)("none")), GetC(GetC(D_5338, "c", ref _ic5768[3114]), "arm", ref _ic5768[3115]), ((V)("round")), ((V)(0D))), GetK(pg_5356, ((V)((Truthy(i_5766) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5346[3116]);
SetC(E_5357, "arms", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5351[715], Fn((V _arrowThis5776, int _argc5769, V i_5775, V _a5772, V _a5773, V _a5774, V[] _rest5770) => {
IC[] _ic5777 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[138], _ln[138], Call(CF_5355, V.Undef, GetC(GetC(D_5338, "c", ref _ic5777[3117]), "armFill", ref _ic5777[3118]))), GetK(pg_5356, ((V)((Truthy(i_5775) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5346[3119]);
if (Truthy((GetC(D_5338, "wing", ref _ic5346[3120]) is var _t5778 && !Truthy(_t5778) ? _t5778 : GetC(GetC(D_5338, "wing", ref _ic5346[3121]), "f", ref _ic5346[3122])))) {
SetC(E_5357, "wingF", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5351[716], Fn((V _arrowThis5786, int _argc5779, V i_5785, V _a5782, V _a5783, V _a5784, V[] _rest5780) => {
IC[] _ic5787 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[139], _ln[139], ((V)("none")), (GetC(GetC(D_5338, "wing", ref _ic5787[3123]), "fc", ref _ic5787[3124]) is var _t5788 && Truthy(_t5788) ? _t5788 : ((V)("#e8b43a"))), (GetC(GetC(D_5338, "wing", ref _ic5787[3125]), "sw", ref _ic5787[3126]) is var _t5789 && Truthy(_t5789) ? _t5789 : ((V)(0.5))), ((V)("round"))), GetK(pg_5356, ((V)((Truthy(i_5785) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5346[3127]);
}
SetC(E_5357, "crown", InvokeC((GetC(D_5338, "crown", ref _ic5346[3132]) is var _t5801 && Truthy(_t5801) ? _t5801 : Arr()), "map", ref _mc5351[717], Fn((V _arrowThis5797, int _argc5790, V h_5796, V _a5793, V _a5794, V _a5795, V[] _rest5791) => {
IC[] _ic5798 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[140], _ln[140], Call(CF_5355, V.Undef, GetC(h_5796, "fill", ref _ic5798[3128])), (GetC(h_5796, "stroke", ref _ic5798[3129]) is var _t5799 && Truthy(_t5799) ? _t5799 : ((V)("none"))), (GetC(h_5796, "sw", ref _ic5798[3130]) is var _t5800 && Truthy(_t5800) ? _t5800 : ((V)(0D)))), GetC(pg_5356, "head", ref _ic5798[3131]));
}, 1, "", true)), ref _ic5346[3133]);
SetC(E_5357, "pup", InvokeC((GetC(D_5338, "pup", ref _ic5346[3141]) is var _t5814 && Truthy(_t5814) ? _t5814 : Arr()), "map", ref _mc5351[718], Fn((V _arrowThis5809, int _argc5802, V h_5808, V _a5805, V _a5806, V _a5807, V[] _rest5803) => {
IC[] _ic5810 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), (Truthy((GetC(h_5808, "stroke", ref _ic5810[3138]) is var _t5813 && !Truthy(_t5813) ? _t5813 : (!(Truthy(GetC(h_5808, "fill", ref _ic5810[3139]))) ? V.True : V.False))) ? Lit(ref _sh[141], _ln[141], ((V)("none")), GetC(h_5808, "stroke", ref _ic5810[3134]), (GetC(h_5808, "sw", ref _ic5810[3135]) is var _t5811 && Truthy(_t5811) ? _t5811 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[142], _ln[142], Call(CF_5355, V.Undef, GetC(h_5808, "fill", ref _ic5810[3136])), (GetC(h_5808, "op", ref _ic5810[3137]) is var _t5812 && Truthy(_t5812) ? _t5812 : ((V)(1D))))), GetC(pg_5356, "pup", ref _ic5810[3140]));
}, 1, "", true)), ref _ic5346[3142]);
if (!(Truthy(GetC(D_5338, "tail", ref _ic5346[3143])))) {
SetC(GetC(GetC(pg_5356, "tail", ref _ic5346[3144]), "style", ref _ic5346[3145]), "display", ((V)("none")), ref _ic5346[3146]);
}
if (SEq(GetC(D_5338, "muzzle", ref _ic5346[3147]), V.Null)) {
SetC(GetC(GetC(E_5357, "muzzle", ref _ic5346[3148]), "style", ref _ic5346[3149]), "display", ((V)("none")), ref _ic5346[3150]);
}
if (SEq(GetC(D_5338, "nose", ref _ic5346[3151]), V.Null)) {
SetC(GetC(GetC(E_5357, "nose", ref _ic5346[3152]), "style", ref _ic5346[3153]), "display", ((V)("none")), ref _ic5346[3154]);
}
SetC(E_5357, "clip", InvokeC(svg_5343, "querySelector", ref _mc5351[719], ((V)(JsStrBuf.Begin().S("#fc").V(u_5339).S(" path").End()))), ref _ic5346[3155]);
SetC(I_5341, "fxG", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, svg_5343), ref _ic5346[3156]);
{ V _t5815 = (GetC(D_5338, "tail", ref _ic5346[3157]) is var _t5816 && Truthy(_t5816) ? _t5816 : Arr(Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D)))));
{ V _t5817 = ListOf(_t5815);
{ V _t5818 = GetIdx(_t5817, 0D);
t0_5360 = _t5818; }
{ V _t5819 = GetIdx(_t5817, 1D);
t1_5361 = _t5819; }
{ V _t5820 = GetIdx(_t5817, 2D);
t2_5362 = _t5820; }
{ V _t5821 = GetIdx(_t5817, 3D);
t3_5363 = _t5821; }
} }
cub_5364 = Fn((V _arrowThis5833, int _argc5822, V a_5828, V b_5829, V c_5830, V d_5831, V[] _rest5823) => {
double m_5834 = 0;
V t_5832 = default;
t_5832 = (_argc5822 > 4 ? _rest5823[0] : V.Undef);
m_5834 = (1D - ToNum(t_5832));
return ((V)(((((((m_5834 * m_5834) * m_5834) * ToNum(a_5828)) + ((((3D * m_5834) * m_5834) * ToNum(t_5832)) * ToNum(b_5829))) + ((((3D * m_5834) * ToNum(t_5832)) * ToNum(t_5832)) * ToNum(c_5830))) + (((ToNum(t_5832) * ToNum(t_5832)) * ToNum(t_5832)) * ToNum(d_5831)))));
return default;
}, 5, "", true);
SetC(I_5341, "furH", (Truthy(GetC(D_5338, "headD", ref _ic5346[3160])) ? Call(furRing_30, V.Undef, GetC(D_5338, "headD", ref _ic5346[3158]), GetC(D_5338, "head", ref _ic5346[3159])) : V.Null), ref _ic5346[3161]);
SetC(I_5341, "furB", (Truthy((GetC(D_5338, "bodyD", ref _ic5346[3164]) is var _t5835 && !Truthy(_t5835) ? _t5835 : (!(Truthy(GetC(D_5338, "body3", ref _ic5346[3165]))) ? V.True : V.False))) ? Call(furRing_30, V.Undef, GetC(D_5338, "bodyD", ref _ic5346[3162]), GetC(D_5338, "body", ref _ic5346[3163])) : V.Null), ref _ic5346[3166]);
SetC(I_5341, "RG", Lit(ref _sh[152], _ln[152], (Truthy(GetC(D_5338, "bodyD", ref _ic5346[3172])) ? Call(parsePath_26, V.Undef, GetC(D_5338, "bodyD", ref _ic5346[3167])) : Call(ellS_27, V.Undef, GetI(GetC(D_5338, "body", ref _ic5346[3168]), 0), GetI(GetC(D_5338, "body", ref _ic5346[3169]), 1), GetI(GetC(D_5338, "body", ref _ic5346[3170]), 2), GetI(GetC(D_5338, "body", ref _ic5346[3171]), 3), ((V)(0D)), ((V)(16D)))), (Truthy(GetC(D_5338, "headD", ref _ic5346[3179])) ? Call(parsePath_26, V.Undef, GetC(D_5338, "headD", ref _ic5346[3173])) : Call(ellS_27, V.Undef, GetI(GetC(D_5338, "head", ref _ic5346[3174]), 0), GetI(GetC(D_5338, "head", ref _ic5346[3175]), 1), GetI(GetC(D_5338, "head", ref _ic5346[3176]), 2), (GetI(GetC(D_5338, "head", ref _ic5346[3177]), 3) is var _t5836 && Truthy(_t5836) ? _t5836 : GetI(GetC(D_5338, "head", ref _ic5346[3178]), 2)), ((V)(0D)), ((V)(16D)))), (SEq(GetC(D_5338, "muzzle", ref _ic5346[3181]), V.Null) ? Arr() : CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread(InvokeC((GetC(D_5338, "muzzle", ref _ic5346[3180]) is var _t5837 && Truthy(_t5837) ? _t5837 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D)))), "slice", ref _mc5351[720], ((V)(0D)), ((V)(4D)))).Add(((V)(0D))).Add(((V)(12D))).V)), (Truthy(GetC(D_5338, "mane", ref _ic5346[3184])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5338, "mane", ref _ic5346[3182]), "d", ref _ic5346[3183])) : V.Null), (Truthy((GetC(D_5338, "mane", ref _ic5346[3191]) is var _t5935 && !Truthy(_t5935) ? _t5935 : GetC(GetC(D_5338, "mane", ref _ic5346[3192]), "spiky", ref _ic5346[3193]))) ? Call(Fn((V _arrowThis5844, int _argc5838, V _a5840, V _a5841, V _a5842, V _a5843, V[] _rest5839) => {
MC[] _mc5865 = _mc;
IC[] _ic5855 = _ic;
V C_5845 = default;
V P_5846 = default;
double avg_5847 = 0;
V tips_5848 = default;
V vals_5849 = default;
double rt_5850 = 0;
double rb_5851 = 0;
V n_5852 = default;
V th_5853 = default;
V list_5854 = default;
C_5845 = (GetC(GetC(D_5338, "mane", ref _ic5855[3185]), "c", ref _ic5855[3186]) is var _t5856 && Truthy(_t5856) ? _t5856 : Arr(GetI(GetC(D_5338, "head", ref _ic5855[3187]), 0), GetI(GetC(D_5338, "head", ref _ic5855[3188]), 1)));
P_5846 = InvokeC(Call(flat_34, V.Undef, Call(parsePath_26, V.Undef, GetC(GetC(D_5338, "mane", ref _ic5855[3189]), "d", ref _ic5855[3190])), ((V)(1D))), "map", ref _mc5865[721], FnTup((V _arrowThis5864, int _argc5857, V p_5863, V _a5860, V _a5861, V _a5862, V[] _rest5858) => {
return new Tup(((V)(FdLibm.Atan2((ToNum(GetI(p_5863, 1)) - ToNum(GetI(C_5845, 1))), (ToNum(GetI(p_5863, 0)) - ToNum(GetI(C_5845, 0)))))), ((V)(Hypot((ToNum(GetI(p_5863, 0)) - ToNum(GetI(C_5845, 0))), (ToNum(GetI(p_5863, 1)) - ToNum(GetI(C_5845, 1)))))));
}, 1, "", true));
avg_5847 = (ToNum(InvokeC(P_5846, "reduce", ref _mc5865[722], Fn((V _arrowThis5874, int _argc5866, V a_5872, V q_5873, V _a5870, V _a5871, V[] _rest5867) => {
return Add(a_5872, GetI(q_5873, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_5846)));
tips_5848 = InvokeC(P_5846, "filter", ref _mc5865[723], Fn((V _arrowThis5882, int _argc5875, V q_5881, V _a5878, V _a5879, V _a5880, V[] _rest5876) => {
return (GtN(GetI(q_5881, 1), avg_5847) ? V.True : V.False);
}, 1, "", true));
vals_5849 = InvokeC(P_5846, "filter", ref _mc5865[724], Fn((V _arrowThis5890, int _argc5883, V q_5889, V _a5886, V _a5887, V _a5888, V[] _rest5884) => {
return (LeN(GetI(q_5889, 1), avg_5847) ? V.True : V.False);
}, 1, "", true));
rt_5850 = (ToNum(InvokeC(tips_5848, "reduce", ref _mc5865[725], Fn((V _arrowThis5899, int _argc5891, V a_5897, V q_5898, V _a5895, V _a5896, V[] _rest5892) => {
return Add(a_5897, GetI(q_5898, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(tips_5848)));
rb_5851 = (ToNum(InvokeC(vals_5849, "reduce", ref _mc5865[726], Fn((V _arrowThis5908, int _argc5900, V a_5906, V q_5907, V _a5904, V _a5905, V[] _rest5901) => {
return Add(a_5906, GetI(q_5907, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(vals_5849)));
n_5852 = GetLen(tips_5848);
th_5853 = InvokeC(tips_5848, "map", ref _mc5865[727], Fn((V _arrowThis5916, int _argc5909, V q_5915, V _a5912, V _a5913, V _a5914, V[] _rest5910) => {
return GetI(q_5915, 0);
}, 1, "", true));
list_5854 = Arr();
InvokeC(Arr(Arr(((V)(90D)), ((V)(1D)), ((V)(0D))), Arr(((V)(58D)), ((V)(0.8)), ((V)(0.5))), Arr(((V)(28D)), ((V)(0.45)), ((V)(0D)))), "forEach", ref _mc5865[729], Fn((V _arrowThis5930, int _argc5917, V _a5919, V _a5920, V _a5921, V _a5922, V[] _rest5918) => {
MC[] _mc5934 = _mc;
double m_5931 = 0;
V tq_5925 = default;
V f_5927 = default;
V off_5929 = default;
{ V _t5923 = ListOf(_a5919);
{ V _t5924 = GetIdx(_t5923, 0D);
tq_5925 = _t5924; }
{ V _t5926 = GetIdx(_t5923, 1D);
f_5927 = _t5926; }
{ V _t5928 = GetIdx(_t5923, 2D);
off_5929 = _t5928; }
}
m_5931 = Max(3D, Round((ToNum(n_5852) * ToNum(f_5927))));
{
double k_5932 = 0;
k_5932 = 0D;
while (true) {
if (!((k_5932 < m_5931))) break;
PushC(list_5854, ref _mc5934[728], Lit(ref _sh[143], _ln[143], ((V)((ToNum(tq_5925) * D2R_11))), Add(((V)(((ToNum(Add(((V)(k_5932)), off_5929)) / m_5931) * TAU_12))), (SEqN(f_5927, 1D) ? GetI(th_5853, 0) : ((V)(0D))))));
k_5932++;
}
}
return default;
}, 1, "", true));
PushC(list_5854, ref _mc5865[730], Lit(ref _sh[144], _ln[144], ((V)(0D)), ((V)(0D))));
return Lit(ref _sh[145], _ln[145], C_5845, ((V)(rt_5850)), ((V)(rb_5851)), ((V)(((rb_5851 * FdLibm.Sin((System.Math.PI / ToNum(n_5852)))) * 1.05))), list_5854);
return default;
}, 0, "", true), V.Undef) : V.Null), InvokeC((GetC(D_5338, "headExtra", ref _ic5346[3195]) is var _t5945 && Truthy(_t5945) ? _t5945 : Arr()), "map", ref _mc5351[731], Fn((V _arrowThis5943, int _argc5936, V h_5942, V _a5939, V _a5940, V _a5941, V[] _rest5937) => {
IC[] _ic5944 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_5942, "d", ref _ic5944[3194]));
}, 1, "", true)), InvokeC((GetC(D_5338, "crown", ref _ic5346[3197]) is var _t5955 && Truthy(_t5955) ? _t5955 : Arr()), "map", ref _mc5351[732], Fn((V _arrowThis5953, int _argc5946, V h_5952, V _a5949, V _a5950, V _a5951, V[] _rest5947) => {
IC[] _ic5954 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_5952, "d", ref _ic5954[3196]));
}, 1, "", true)), InvokeC((GetC(D_5338, "pup", ref _ic5346[3199]) is var _t5965 && Truthy(_t5965) ? _t5965 : Arr()), "map", ref _mc5351[733], Fn((V _arrowThis5963, int _argc5956, V h_5962, V _a5959, V _a5960, V _a5961, V[] _rest5957) => {
IC[] _ic5964 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_5962, "d", ref _ic5964[3198]));
}, 1, "", true)), (SEq(GetC(D_5338, "nose", ref _ic5346[3201]), V.Null) ? Arr() : CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread((GetC(D_5338, "nose", ref _ic5346[3200]) is var _t5966 && Truthy(_t5966) ? _t5966 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))))).Add(((V)(0D))).Add(((V)(8D))).V)), (Truthy(GetC(D_5338, "noseHL", ref _ic5346[3203])) ? CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread(GetC(D_5338, "noseHL", ref _ic5346[3202])).Add(((V)(0D))).Add(((V)(6D))).V) : V.Null), (Truthy(GetC(D_5338, "bellyD", ref _ic5346[3211])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5338, "bellyD", ref _ic5346[3204]), "d", ref _ic5346[3205])) : (Truthy(GetC(D_5338, "belly", ref _ic5346[3210])) ? Call(ellS_27, V.Undef, GetI(GetC(D_5338, "belly", ref _ic5346[3206]), 0), GetI(GetC(D_5338, "belly", ref _ic5346[3207]), 1), GetI(GetC(D_5338, "belly", ref _ic5346[3208]), 2), GetI(GetC(D_5338, "belly", ref _ic5346[3209]), 3), ((V)(0D)), ((V)(12D))) : V.Null)), (Truthy(GetC(D_5338, "collar", ref _ic5346[3214])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5338, "collar", ref _ic5346[3212]), "d", ref _ic5346[3213])) : V.Null), InvokeC((GetC(D_5338, "faceExtra", ref _ic5346[3216]) is var _t5976 && Truthy(_t5976) ? _t5976 : Arr()), "map", ref _mc5351[734], Fn((V _arrowThis5974, int _argc5967, V fe_5973, V _a5970, V _a5971, V _a5972, V[] _rest5968) => {
IC[] _ic5975 = _ic;
return Call(parsePath_26, V.Undef, GetC(fe_5973, "d", ref _ic5975[3215]));
}, 1, "", true)), InvokeC((GetC(D_5338, "faceExtra", ref _ic5346[3224]) is var _t6011 && Truthy(_t6011) ? _t6011 : Arr()), "map", ref _mc5351[737], Fn((V _arrowThis5984, int _argc5977, V fe_5983, V _a5980, V _a5981, V _a5982, V[] _rest5978) => {
MC[] _mc6001 = _mc;
IC[] _ic6000 = _ic;
V P_5985 = default;
V hx_5986 = default;
V hy_5987 = default;
V rx_5988 = default;
V ry_5989 = default;
P_5985 = InvokeC(Call(parsePath_26, V.Undef, GetC(fe_5983, "d", ref _ic6000[3218])), "flatMap", ref _mc6001[735], Fn((V _arrowThis5997, int _argc5990, V g_5996, V _a5993, V _a5994, V _a5995, V[] _rest5991) => {
IC[] _ic5998 = _ic;
return (GetC(g_5996, "p", ref _ic5998[3217]) is var _t5999 && Truthy(_t5999) ? _t5999 : Arr());
}, 1, "", true));
hx_5986 = GetI(GetC(D_5338, "head", ref _ic6000[3219]), 0);
hy_5987 = GetI(GetC(D_5338, "head", ref _ic6000[3220]), 1);
rx_5988 = GetI(GetC(D_5338, "head", ref _ic6000[3221]), 2);
ry_5989 = (GetI(GetC(D_5338, "head", ref _ic6000[3222]), 3) is var _t6002 && Truthy(_t6002) ? _t6002 : GetI(GetC(D_5338, "head", ref _ic6000[3223]), 2));
return InvokeC(P_5985, "some", ref _mc6001[736], Fn((V _arrowThis6010, int _argc6003, V p_6009, V _a6006, V _a6007, V _a6008, V[] _rest6004) => {
return (((Pow(((ToNum(GetI(p_6009, 0)) - ToNum(hx_5986)) / ToNum(rx_5988)), 2D) + Pow(((ToNum(GetI(p_6009, 1)) - ToNum(hy_5987)) / ToNum(ry_5989)), 2D)) > 0.8) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true)), InvokeC((GetC(D_5338, "faceExtra", ref _ic5346[3227]) is var _t6051 && Truthy(_t6051) ? _t6051 : Arr()), "map", ref _mc5351[741], FnTup((V _arrowThis6019, int _argc6012, V fe_6018, V _a6015, V _a6016, V _a6017, V[] _rest6013) => {
MC[] _mc6032 = _mc;
IC[] _ic6031 = _ic;
V P_6020 = default;
P_6020 = InvokeC(Call(parsePath_26, V.Undef, GetC(fe_6018, "d", ref _ic6031[3226])), "flatMap", ref _mc6032[738], Fn((V _arrowThis6028, int _argc6021, V g_6027, V _a6024, V _a6025, V _a6026, V[] _rest6022) => {
IC[] _ic6029 = _ic;
return (GetC(g_6027, "p", ref _ic6029[3225]) is var _t6030 && Truthy(_t6030) ? _t6030 : Arr());
}, 1, "", true));
return new Tup(((V)((ToNum(InvokeC(P_6020, "reduce", ref _mc6032[739], Fn((V _arrowThis6041, int _argc6033, V a_6039, V p_6040, V _a6037, V _a6038, V[] _rest6034) => {
return Add(a_6039, GetI(p_6040, 0));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_6020))))), ((V)((ToNum(InvokeC(P_6020, "reduce", ref _mc6032[740], Fn((V _arrowThis6050, int _argc6042, V a_6048, V p_6049, V _a6046, V _a6047, V[] _rest6043) => {
return Add(a_6048, GetI(p_6049, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_6020))))));
return default;
}, 1, "", true)), InvokeC(GetC(D_5338, "feet", ref _ic5346[3228]), "map", ref _mc5351[742], Fn((V _arrowThis6063, int _argc6052, V _a6054, V _a6055, V _a6056, V _a6057, V[] _rest6053) => {
V x_6060 = default;
V y_6062 = default;
{ V _t6058 = ListOf(_a6054);
{ V _t6059 = GetIdx(_t6058, 0D);
x_6060 = _t6059; }
{ V _t6061 = GetIdx(_t6058, 1D);
y_6062 = _t6061; }
}
return Lit(ref _sh[146], _ln[146], x_6060, y_6062);
}, 1, "", true)), (Truthy(GetC(D_5338, "web", ref _ic5346[3231])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5338, "web", ref _ic5346[3229]), "d", ref _ic5346[3230])) : V.Null), (Truthy(GetC(D_5338, "wing", ref _ic5346[3234])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5338, "wing", ref _ic5346[3232]), "d", ref _ic5346[3233])) : V.Null), (Truthy((GetC(D_5338, "wing", ref _ic5346[3237]) is var _t6064 && !Truthy(_t6064) ? _t6064 : GetC(GetC(D_5338, "wing", ref _ic5346[3238]), "f", ref _ic5346[3239]))) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5338, "wing", ref _ic5346[3235]), "f", ref _ic5346[3236])) : V.Null), (Truthy((GetC(D_5338, "web", ref _ic5346[3242]) is var _t6065 && !Truthy(_t6065) ? _t6065 : GetC(GetC(D_5338, "web", ref _ic5346[3243]), "toes", ref _ic5346[3244]))) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5338, "web", ref _ic5346[3240]), "toes", ref _ic5346[3241])) : V.Null), InvokeC(GetC(D_5338, "ears", ref _ic5346[3254]), "map", ref _mc5351[743], Fn((V _arrowThis6073, int _argc6066, V e_6072, V _a6069, V _a6070, V _a6071, V[] _rest6067) => {
IC[] _ic6078 = _ic;
double vx_6074 = 0;
double vy_6075 = 0;
double len_6076 = 0;
V q_6077 = default;
vx_6074 = (ToNum(GetI(GetC(e_6072, "tip", ref _ic6078[3245]), 0)) - ToNum(GetI(GetC(e_6072, "pivot", ref _ic6078[3246]), 0)));
vy_6075 = (ToNum(GetI(GetC(e_6072, "tip", ref _ic6078[3247]), 1)) - ToNum(GetI(GetC(e_6072, "pivot", ref _ic6078[3248]), 1)));
len_6076 = Hypot(vx_6074, vy_6075);
q_6077 = Object_assign(NewObj(0).V, e_6072, Lit(ref _sh[147], _ln[147], Call(parsePath_26, V.Undef, GetC(e_6072, "d", ref _ic6078[3249])), (Truthy(GetC(e_6072, "inner", ref _ic6078[3251])) ? Call(parsePath_26, V.Undef, GetC(e_6072, "inner", ref _ic6078[3250])) : V.Null), ((V)((vx_6074 / len_6076))), ((V)((vy_6075 / len_6076))), ((V)(len_6076))));
SetC(q_6077, "S", Call(earSec_39, V.Undef, q_6077, Call(flat_34, V.Undef, GetC(q_6077, "o", ref _ic6078[3252]), ((V)(14D)))), ref _ic6078[3253]);
return q_6077;
return default;
}, 1, "", true)), InvokeC(GetC(D_5338, "arms", ref _ic5346[3260]), "map", ref _mc5351[744], Fn((V _arrowThis6086, int _argc6079, V a_6085, V _a6082, V _a6083, V _a6084, V[] _rest6080) => {
IC[] _ic6087 = _ic;
return Object_assign(NewObj(0).V, a_6085, Lit(ref _sh[148], _ln[148], Call(ellS_27, V.Undef, GetI(GetC(a_6085, "e", ref _ic6087[3255]), 0), GetI(GetC(a_6085, "e", ref _ic6087[3256]), 1), GetI(GetC(a_6085, "e", ref _ic6087[3257]), 2), GetI(GetC(a_6085, "e", ref _ic6087[3258]), 3), GetI(GetC(a_6085, "e", ref _ic6087[3259]), 4), ((V)(8D)))));
}, 1, "", true)), (Truthy((GetC(D_5338, "tail3", ref _ic5346[3264]) is var _t6160 && !Truthy(_t6160) ? _t6160 : (GtN(GetLen(GetC(D_5338, "tail3", ref _ic5346[3265])), 4D) ? V.True : V.False))) ? Call(Fn((V _arrowThis6094, int _argc6088, V _a6090, V _a6091, V _a6092, V _a6093, V[] _rest6089) => {
IC[] _ic6099 = _ic;
V Q_6095 = default;
double m_6096 = 0;
double n_6097 = 0;
V cr_6098 = default;
Q_6095 = GetC(D_5338, "tail3", ref _ic6099[3261]);
m_6096 = (ToNum(GetLen(Q_6095)) - 1D);
n_6097 = (m_6096 * 4D);
cr_6098 = Fn((V _arrowThis6111, int _argc6100, V p0_6106, V p1_6107, V p2_6108, V p3_6109, V[] _rest6101) => {
V t_6110 = default;
t_6110 = (_argc6100 > 4 ? _rest6101[0] : V.Undef);
return ((V)((0.5 * ((((2D * ToNum(p1_6107)) + ((ToNum(p2_6108) - ToNum(p0_6106)) * ToNum(t_6110))) + ((((((2D * ToNum(p0_6106)) - (5D * ToNum(p1_6107))) + (4D * ToNum(p2_6108))) - ToNum(p3_6109)) * ToNum(t_6110)) * ToNum(t_6110))) + (((ToNum(Add(((V)((((3D * ToNum(p1_6107)) - ToNum(p0_6106)) - (3D * ToNum(p2_6108))))), p3_6109)) * ToNum(t_6110)) * ToNum(t_6110)) * ToNum(t_6110))))));
}, 5, "", true);
return Array_from(Lit(ref _sh[149], _ln[149], ((V)((n_6097 + 1D)))), Fn((V _arrowThis6120, int _argc6112, V __6118, V i_6119, V _a6116, V _a6117, V[] _rest6113) => {
double u_6121 = 0;
double j_6122 = 0;
double t_6123 = 0;
V A_6124 = default;
V B_6125 = default;
V C_6126 = default;
V E2_6127 = default;
u_6121 = Min((ToNum(i_6119) / 4D), (m_6096 - 0.000001));
j_6122 = System.Math.Floor(u_6121);
t_6123 = (u_6121 - j_6122);
A_6124 = GetIdx(Q_6095, Max(0D, (j_6122 - 1D)));
B_6125 = GetIdx(Q_6095, j_6122);
C_6126 = GetIdx(Q_6095, (j_6122 + 1D));
E2_6127 = GetIdx(Q_6095, Min(m_6096, (j_6122 + 2D)));
return Arr(Call(cr_6098, V.Undef, GetI(A_6124, 0), GetI(B_6125, 0), GetI(C_6126, 0), GetI(E2_6127, 0), ((V)(t_6123))), Call(cr_6098, V.Undef, GetI(A_6124, 1), GetI(B_6125, 1), GetI(C_6126, 1), GetI(E2_6127, 1), ((V)(t_6123))), ((V)((ToNum(i_6119) / n_6097))), Call(cr_6098, V.Undef, GetI(A_6124, 2), GetI(B_6125, 2), GetI(C_6126, 2), GetI(E2_6127, 2), ((V)(t_6123))));
return default;
}, 2, "", true));
return default;
}, 0, "", true), V.Undef) : (Truthy(GetC(D_5338, "tail3", ref _ic5346[3263])) ? Array_from(Lit(ref _sh[150], _ln[150], ((V)(16D))), Fn((V _arrowThis6136, int _argc6128, V __6134, V i_6135, V _a6132, V _a6133, V[] _rest6129) => {
IC[] _ic6143 = _ic;
double s_6137 = 0;
V a_6138 = default;
V b_6139 = default;
V c_6140 = default;
V d_6141 = default;
s_6137 = (ToNum(i_6135) / 15D);
{ V _t6142 = GetC(D_5338, "tail3", ref _ic6143[3262]);
{ V _t6144 = ListOf(_t6142);
{ V _t6145 = GetIdx(_t6144, 0D);
a_6138 = _t6145; }
{ V _t6146 = GetIdx(_t6144, 1D);
b_6139 = _t6146; }
{ V _t6147 = GetIdx(_t6144, 2D);
c_6140 = _t6147; }
{ V _t6148 = GetIdx(_t6144, 3D);
d_6141 = _t6148; }
} }
return Arr(Call(cub_5364, V.Undef, GetI(a_6138, 0), GetI(b_6139, 0), GetI(c_6140, 0), GetI(d_6141, 0), ((V)(s_6137))), Call(cub_5364, V.Undef, GetI(a_6138, 1), GetI(b_6139, 1), GetI(c_6140, 1), GetI(d_6141, 1), ((V)(s_6137))), ((V)(s_6137)), Call(cub_5364, V.Undef, GetI(a_6138, 2), GetI(b_6139, 2), GetI(c_6140, 2), GetI(d_6141, 2), ((V)(s_6137))));
return default;
}, 2, "", true)) : Array_from(Lit(ref _sh[151], _ln[151], ((V)(14D))), Fn((V _arrowThis6157, int _argc6149, V __6155, V i_6156, V _a6153, V _a6154, V[] _rest6150) => {
double s_6158 = 0;
double ins_6159 = 0;
s_6158 = (ToNum(i_6156) / 13D);
ins_6159 = ((1D - H402((s_6158 / 0.18))) * 3.2);
return Arr(((V)((ToNum(Call(cub_5364, V.Undef, GetI(t0_5360, 0), GetI(t1_5361, 0), GetI(t2_5362, 0), GetI(t3_5363, 0), ((V)(s_6158)))) - ins_6159))), Add(Call(cub_5364, V.Undef, GetI(t0_5360, 1), GetI(t1_5361, 1), GetI(t2_5362, 1), GetI(t3_5363, 1), ((V)(s_6158))), ((V)((ins_6159 * 0.25)))), ((V)(s_6158)), ((V)(((-9D) - (9D * Pow(s_6158, 0.9))))));
return default;
}, 2, "", true)))), Call(parsePath_26, V.Undef, GetC(D_5338, "stripes", ref _ic5346[3266])), Call(parsePath_26, V.Undef, GetC(D_5338, "back", ref _ic5346[3267])), InvokeC(GetC(D_5338, "whiskers", ref _ic5346[3268]), "map", ref _mc5351[745], parsePath_26), InvokeC((GetC(D_5338, "tufts", ref _ic5346[3270]) is var _t6170 && Truthy(_t6170) ? _t6170 : Arr()), "map", ref _mc5351[746], Fn((V _arrowThis6168, int _argc6161, V t_6167, V _a6164, V _a6165, V _a6166, V[] _rest6162) => {
IC[] _ic6169 = _ic;
return Call(parsePath_26, V.Undef, GetC(t_6167, "d", ref _ic6169[3269]));
}, 1, "", true)), InvokeC((GetC(D_5338, "crest", ref _ic5346[3272]) is var _t6180 && Truthy(_t6180) ? _t6180 : Arr()), "map", ref _mc5351[747], Fn((V _arrowThis6178, int _argc6171, V c_6177, V _a6174, V _a6175, V _a6176, V[] _rest6172) => {
IC[] _ic6179 = _ic;
return Call(parsePath_26, V.Undef, GetC(c_6177, "d", ref _ic6179[3271]));
}, 1, "", true))), ref _ic5346[3273]);
if (Truthy(((GetC(D_5338, "mane", ref _ic5346[3274]) is var _t6181 && !Truthy(_t6181) ? _t6181 : GetC(GetC(D_5338, "mane", ref _ic5346[3275]), "hog", ref _ic5346[3276])) is var _t6182 && !Truthy(_t6182) ? _t6182 : GetC(GetC(GetC(D_5338, "mane", ref _ic5346[3277]), "hog", ref _ic5346[3278]), "coat", ref _ic5346[3279])))) {
V K_6183 = default;
V CT_6184 = default;
V HF_6185 = default;
V sa_6186 = default;
V pool_6187 = default;
V mB_6188 = default;
V back_6189 = default;
V mBF_6190 = default;
V bodyF_6191 = default;
V mHF_6192 = default;
V headF_6193 = default;
K_6183 = SetC(GetC(I_5341, "RG", ref _ic5346[3280]), "coat", Call(coatBuild_74, V.Undef, D_5338), ref _ic5346[3281]);
CT_6184 = GetC(GetC(GetC(D_5338, "mane", ref _ic5346[3282]), "hog", ref _ic5346[3283]), "coat", ref _ic5346[3284]);
HF_6185 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5339).S(")").End()));
sa_6186 = Lit(ref _sh[153], _ln[153], HF_6185, ((GetC(CT_6184, "stroke", ref _ic5346[3285]) is var _t6194 && Truthy(_t6194) ? _t6194 : GetC(GetC(D_5338, "mane", ref _ic5346[3286]), "stroke", ref _ic5346[3287])) is var _t6195 && Truthy(_t6195) ? _t6195 : ((V)("none"))), (!GetC(CT_6184, "sw", ref _ic5346[3291]).IsNullish ? GetC(CT_6184, "sw", ref _ic5346[3288]) : (GetC(GetC(D_5338, "mane", ref _ic5346[3289]), "sw", ref _ic5346[3290]) is var _t6196 && Truthy(_t6196) ? _t6196 : ((V)(0D)))), ((V)("round")), ((V)("round")));
pool_6187 = Fn((V _arrowThis6205, int _argc6197, V par_6203, V n_6204, V _a6201, V _a6202, V[] _rest6198) => {
return Array_from(Lit(ref _sh[154], _ln[154], n_6204), Fn((V _arrowThis6212, int _argc6206, V _a6208, V _a6209, V _a6210, V _a6211, V[] _rest6207) => {
IC[] _ic6214 = _ic;
V g_6213 = default;
g_6213 = Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, par_6203);
Call(mk_40, V.Undef, ((V)("path")), sa_6186, g_6213);
Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[155], _ln[155], (GetC(CT_6184, "tip", ref _ic6214[3292]) is var _t6215 && Truthy(_t6215) ? _t6215 : ((V)("#f3e2c4"))), ((V)("none"))), g_6213);
return g_6213;
return default;
}, 0, "", true));
}, 2, "", true);
SetC(GetC(GetC(E_5357, "mane", ref _ic5346[3293]), "style", ref _ic5346[3294]), "display", ((V)("none")), ref _ic5346[3295]);
mB_6188 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[156], _ln[156], HF_6185), GetC(pg_5356, "mane", ref _ic5346[3296]));
back_6189 = Call(pool_6187, V.Undef, GetC(pg_5356, "mane", ref _ic5346[3297]), GetLen(GetC(K_6183, "sp", ref _ic5346[3298])));
mBF_6190 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[157], _ln[157], HF_6185), GetC(pg_5356, "coatB", ref _ic5346[3299]));
bodyF_6191 = Call(pool_6187, V.Undef, GetC(pg_5356, "coatB", ref _ic5346[3300]), GetC(K_6183, "nB", ref _ic5346[3301]));
mHF_6192 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[158], _ln[158], HF_6185), GetC(pg_5356, "maneF", ref _ic5346[3302]));
headF_6193 = Call(pool_6187, V.Undef, GetC(pg_5356, "maneF", ref _ic5346[3303]), GetC(K_6183, "nH", ref _ic5346[3304]));
SetC(E_5357, "coat", Lit(ref _sh[159], _ln[159], mB_6188, back_6189, mBF_6190, bodyF_6191, mHF_6192, headF_6193), ref _ic5346[3305]);
} else {
if (Truthy((GetC(D_5338, "mane", ref _ic5346[3306]) is var _t6216 && !Truthy(_t6216) ? _t6216 : GetC(GetC(D_5338, "mane", ref _ic5346[3307]), "hog", ref _ic5346[3308])))) {
V n_6217 = default;
V HF_6218 = default;
V sa_6219 = default;
V pool_6220 = default;
SetC(GetC(I_5341, "RG", ref _ic5346[3309]), "hog", Call(hogBuild_75, V.Undef, D_5338), ref _ic5346[3310]);
n_6217 = GetLen(GetC(GetC(GetC(I_5341, "RG", ref _ic5346[3311]), "hog", ref _ic5346[3312]), "sp", ref _ic5346[3313]));
HF_6218 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5339).S(")").End()));
sa_6219 = Lit(ref _sh[160], _ln[160], HF_6218, (GetC(GetC(D_5338, "mane", ref _ic5346[3314]), "stroke", ref _ic5346[3315]) is var _t6221 && Truthy(_t6221) ? _t6221 : ((V)("none"))), (GetC(GetC(D_5338, "mane", ref _ic5346[3316]), "sw", ref _ic5346[3317]) is var _t6222 && Truthy(_t6222) ? _t6222 : ((V)(0D))), ((V)("round")), ((V)("round")));
pool_6220 = Fn((V _arrowThis6230, int _argc6223, V par_6229, V _a6226, V _a6227, V _a6228, V[] _rest6224) => {
return Array_from(Lit(ref _sh[161], _ln[161], n_6217), Fn((V _arrowThis6237, int _argc6231, V _a6233, V _a6234, V _a6235, V _a6236, V[] _rest6232) => {
return Call(mk_40, V.Undef, ((V)("path")), sa_6219, par_6229);
}, 0, "", true));
}, 1, "", true);
SetC(GetC(GetC(E_5357, "mane", ref _ic5346[3318]), "style", ref _ic5346[3319]), "display", ((V)("none")), ref _ic5346[3320]);
SetC(E_5357, "hog", Lit(ref _sh[164], _ln[164], Call(pool_6220, V.Undef, GetC(pg_5356, "mane", ref _ic5346[3321])), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[162], _ln[162], HF_6218), GetC(pg_5356, "mane", ref _ic5346[3322])), Call(pool_6220, V.Undef, GetC(pg_5356, "mane", ref _ic5346[3323])), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[163], _ln[163], HF_6218), GetC(pg_5356, "maneF", ref _ic5346[3324])), Call(pool_6220, V.Undef, GetC(pg_5356, "maneF", ref _ic5346[3325]))), ref _ic5346[3326]);
}
}
}
loc_5344 = Fn((V _arrowThis6245, int _argc6238, V e_6244, V _a6241, V _a6242, V _a6243, V[] _rest6239) => {
MC[] _mc6247 = _mc;
IC[] _ic6248 = _ic;
V r_6246 = default;
r_6246 = InvokeC(wrap_5342, "getBoundingClientRect", ref _mc6247[748]);
return Lit(ref _sh[165], _ln[165], r_6246, ((V)((((ToNum(GetC(e_6244, "clientX", ref _ic6248[3327])) - ToNum(GetC(r_6246, "left", ref _ic6248[3328]))) / ToNum(GetC(r_6246, "width", ref _ic6248[3329]))) * 100D))), ((V)((((ToNum(GetC(e_6244, "clientY", ref _ic6248[3330])) - ToNum(GetC(r_6246, "top", ref _ic6248[3331]))) / ToNum(GetC(r_6246, "height", ref _ic6248[3332]))) * 100D))));
return default;
}, 1, "", true);
InvokeC(wrap_5342, "addEventListener", ref _mc5351[749], ((V)("pointermove")), Fn((V _arrowThis6256, int _argc6249, V e_6255, V _a6252, V _a6253, V _a6254, V[] _rest6250) => {
IC[] _ic6258 = _ic;
V p_6257 = default;
p_6257 = Call(loc_5344, V.Undef, e_6255);
SetC(I_5341, "ptr", Lit(ref _sh[166], _ln[166], ((V)(H404(((ToNum(GetC(p_6257, "x", ref _ic6258[3333])) - 50D) / 42D), (-1D), 1D))), ((V)(H404(((ToNum(GetC(p_6257, "y", ref _ic6258[3334])) - 46D) / 42D), (-1D), 1D)))), ref _ic6258[3335]);
if (Truthy(GetC(I_5341, "down", ref _ic6258[3336]))) {
double dx_6259 = 0;
dx_6259 = (ToNum(GetC(e_6255, "clientX", ref _ic6258[3337])) - ToNum(GetC(GetC(I_5341, "down", ref _ic6258[3338]), "cx", ref _ic6258[3339])));
if (((!(Truthy(GetC(I_5341, "drag", ref _ic6258[3340]))) && !(Truthy(GetC(I_5341, "press", ref _ic6258[3341])))) && (System.Math.Abs(dx_6259) > 10D))) {
SetC(I_5341, "drag", (true ? V.True : V.False), ref _ic6258[3342]);
Call(GV("clearTimeout", ref _ic6258[3345]), V.Undef, GetC(I_5341, "ht", ref _ic6258[3344]));
SetC(I_5341, "spinTw", V.Null, ref _ic6258[3346]);
SetC(I_5341, "spin0", GetC(I_5341, "spinOff", ref _ic6258[3347]), ref _ic6258[3348]);
}
if (Truthy(GetC(I_5341, "drag", ref _ic6258[3349]))) {
SetC(I_5341, "spinOff", Add(GetC(I_5341, "spin0", ref _ic6258[3350]), ((V)(((dx_6259 / ToNum(GetC(GetC(p_6257, "r", ref _ic6258[3351]), "width", ref _ic6258[3352]))) * 360D)))), ref _ic6258[3353]);
}
}
return default;
}, 1, "", true));
InvokeC(wrap_5342, "addEventListener", ref _mc5351[750], ((V)("pointerleave")), Fn((V _arrowThis6266, int _argc6260, V _a6262, V _a6263, V _a6264, V _a6265, V[] _rest6261) => {
IC[] _ic6267 = _ic;
SetC(I_5341, "ptr", V.Null, ref _ic6267[3354]);
return default;
}, 0, "", true));
InvokeC(wrap_5342, "addEventListener", ref _mc5351[755], ((V)("pointerdown")), Fn((V _arrowThis6275, int _argc6268, V e_6274, V _a6271, V _a6272, V _a6273, V[] _rest6269) => {
MC[] _mc6279 = _mc;
IC[] _ic6278 = _ic;
V p_6276 = default;
V n_6277 = default;
try {
InvokeC(wrap_5342, "setPointerCapture", ref _mc6279[751], GetC(e_6274, "pointerId", ref _ic6278[3355]));
} catch (System.Exception _ex6280) {
V x_6281 = default;
x_6281 = Caught(_ex6280);

}
p_6276 = Call(loc_5344, V.Undef, e_6274);
n_6277 = InvokeC(GV("performance", ref _ic6278[3356]), "now", ref _mc6279[752]);
if (!SEqS(GetC(GetC(I_5341, "cur", ref _ic6278[3357]), "name", ref _ic6278[3358]), "idle")) {
Call(setState_53, V.Undef, I_5341, ((V)("idle")), n_6277);
}
SetC(I_5341, "down", Lit(ref _sh[167], _ln[167], GetC(e_6274, "clientX", ref _ic6278[3359]), GetC(p_6276, "x", ref _ic6278[3360]), GetC(p_6276, "y", ref _ic6278[3361])), ref _ic6278[3362]);
SetC(I_5341, "drag", (false ? V.True : V.False), ref _ic6278[3363]);
Call(GV("clearTimeout", ref _ic6278[3366]), V.Undef, GetC(I_5341, "ht", ref _ic6278[3365]));
SetC(I_5341, "ht", Call(GV("setTimeout", ref _ic6278[3377]), V.Undef, Fn((V _arrowThis6298, int _argc6292, V _a6294, V _a6295, V _a6296, V _a6297, V[] _rest6293) => {
MC[] _mc6301 = _mc;
IC[] _ic6299 = _ic;
if (Truthy((GetC(I_5341, "down", ref _ic6299[3372]) is var _t6300 && !Truthy(_t6300) ? _t6300 : (!(Truthy(GetC(I_5341, "drag", ref _ic6299[3373]))) ? V.True : V.False)))) {
SetC(I_5341, "press", (true ? V.True : V.False), ref _ic6299[3374]);
SetC(I_5341, "pressT", InvokeC(GV("performance", ref _ic6299[3375]), "now", ref _mc6301[754]), ref _ic6299[3376]);
}
return default;
}, 0, "", true), ((V)(170D))), ref _ic6278[3378]);
return default;
}, 1, "", true));
up_5345 = Fn((V _arrowThis6308, int _argc6302, V _a6304, V _a6305, V _a6306, V _a6307, V[] _rest6303) => {
MC[] _mc6311 = _mc;
IC[] _ic6310 = _ic;
V n_6309 = default;
if (!(Truthy(GetC(I_5341, "down", ref _ic6310[3379])))) {
return default;
}
Call(GV("clearTimeout", ref _ic6310[3382]), V.Undef, GetC(I_5341, "ht", ref _ic6310[3381]));
n_6309 = InvokeC(GV("performance", ref _ic6310[3383]), "now", ref _mc6311[756]);
if (Truthy(GetC(I_5341, "drag", ref _ic6310[3384]))) {
SetC(I_5341, "spinTw", Lit(ref _sh[168], _ln[168], GetC(I_5341, "spinOff", ref _ic6310[3385]), ((V)((Round((ToNum(GetC(I_5341, "spinOff", ref _ic6310[3386])) / 360D)) * 360D))), n_6309, ((V)(650D))), ref _ic6310[3387]);
} else {
if (Truthy(GetC(I_5341, "press", ref _ic6310[3388]))) {
V RS_6312 = default;
SetC(I_5341, "press", (false ? V.True : V.False), ref _ic6310[3389]);
RS_6312 = ((GetC(I_5341, "key", ref _ic6310[3390]) is var _t6313 && !Truthy(_t6313) ? _t6313 : GetK(REL_110, GetC(I_5341, "key", ref _ic6310[3391]))) is var _t6314 && Truthy(_t6314) ? _t6314 : RELEASE_47);
PushC(GetC(I_5341, "shots", ref _ic6310[3392]), ref _mc6311[757], Lit(ref _sh[169], _ln[169], RS_6312, n_6309));
InvokeC((GetC(RS_6312, "em", ref _ic6310[3393]) is var _t6323 && Truthy(_t6323) ? _t6323 : Arr()), "forEach", ref _mc6311[758], Fn((V _arrowThis6322, int _argc6315, V m_6321, V _a6318, V _a6319, V _a6320, V[] _rest6316) => {
return Call(emit_59, V.Undef, I_5341, GetI(m_6321, 0), GetI(m_6321, 1), GetI(m_6321, 2));
}, 1, "", true));
} else {
V nm_6324 = default;
nm_6324 = ((V)(JsStrBuf.Begin().S("poke_").V(Call(region_56, V.Undef, I_5341, GetC(GetC(I_5341, "down", ref _ic6310[3394]), "x", ref _ic6310[3395]), GetC(GetC(I_5341, "down", ref _ic6310[3396]), "y", ref _ic6310[3397]))).End()));
PushC(GetC(I_5341, "shots", ref _ic6310[3402]), ref _mc6311[759], Lit(ref _sh[170], _ln[170], DENT_52, n_6309, GetC(GetC(I_5341, "down", ref _ic6310[3398]), "x", ref _ic6310[3399]), GetC(GetC(I_5341, "down", ref _ic6310[3400]), "y", ref _ic6310[3401])));
if (Truthy(GetK(STATES_46, nm_6324))) {
V tp_6325 = default;
tp_6325 = GetC(GetK(STATES_46, nm_6324), "tap", ref _ic6310[3403]);
SetC(GetK(STATES_46, nm_6324), "tap", V.Null, ref _ic6310[3404]);
Call(setState_53, V.Undef, I_5341, nm_6324, n_6309);
SetC(GetK(STATES_46, nm_6324), "tap", tp_6325, ref _ic6310[3405]);
} else {
Call(poke_55, V.Undef, I_5341, GetC(GetC(I_5341, "down", ref _ic6310[3406]), "x", ref _ic6310[3407]), GetC(GetC(I_5341, "down", ref _ic6310[3408]), "y", ref _ic6310[3409]), n_6309);
}
}
}
SetC(I_5341, "down", V.Null, ref _ic6310[3410]);
SetC(I_5341, "drag", (false ? V.True : V.False), ref _ic6310[3411]);
return default;
}, 0, "", true);
InvokeC(wrap_5342, "addEventListener", ref _mc5351[760], ((V)("pointerup")), up_5345);
InvokeC(wrap_5342, "addEventListener", ref _mc5351[761], ((V)("pointercancel")), up_5345);
InvokeC(ALL_76, "add", ref _mc5351[762], I_5341);
Call(applyLook_97, V.Undef, I_5341);
Call(kick_81, V.Undef);
Call(tick_67, V.Undef, I_5341, now_5340, ((V)(0.016)));
return SetC(GetC(GV("window", ref _ic5346[3428]), "RiveRig", ref _ic5346[3429]), "_last", NewObj(7).Put("play", Fn((V _arrowThis6333, int _argc6326, V n_6332, V _a6329, V _a6330, V _a6331, V[] _rest6327) => {
MC[] _mc6335 = _mc;
IC[] _ic6334 = _ic;
return Call(setState_53, V.Undef, I_5341, n_6332, InvokeC(GV("performance", ref _ic6334[3412]), "now", ref _mc6335[763]));
}, 1, "play", true)).Put("ext", Fn((V _arrowThis6343, int _argc6336, V o_6342, V _a6339, V _a6340, V _a6341, V[] _rest6337) => {
IC[] _ic6344 = _ic;
SetC(I_5341, "ext", o_6342, ref _ic6344[3413]);
return default;
}, 1, "ext", true)).Put("light", Fn((V _arrowThis6352, int _argc6345, V L_6351, V _a6348, V _a6349, V _a6350, V[] _rest6346) => {
MC[] _mc6355 = _mc;
IC[] _ic6354 = _ic;
SetC(I_5341, "sceneL", (L_6351 is var _t6353 && Truthy(_t6353) ? _t6353 : V.Null), ref _ic6354[3414]);
Call(applyLook_97, V.Undef, I_5341);
Call(tick_67, V.Undef, I_5341, InvokeC(GV("performance", ref _ic6354[3415]), "now", ref _mc6355[764]), ((V)(0.016)));
return default;
}, 1, "light", true)).Put("destroy", Fn((V _arrowThis6362, int _argc6356, V _a6358, V _a6359, V _a6360, V _a6361, V[] _rest6357) => {
MC[] _mc6363 = _mc;
IC[] _ic6364 = _ic;
InvokeC(ALL_76, "delete", ref _mc6363[765], I_5341);
Call(GV("clearTimeout", ref _ic6364[3418]), V.Undef, GetC(I_5341, "ht", ref _ic6364[3417]));
SetC(host_5334, "innerHTML", ((V)("")), ref _ic6364[3419]);
return default;
}, 0, "destroy", true)).Put("_pose", Fn((V _arrowThis6373, int _argc6365, V name_6371, V t_6372, V _a6369, V _a6370, V[] _rest6366) => {
MC[] _mc6376 = _mc;
IC[] _ic6375 = _ic;
V n_6374 = default;
n_6374 = InvokeC(GV("performance", ref _ic6375[3420]), "now", ref _mc6376[766]);
SetC(I_5341, "cur", Lit(ref _sh[171], _ln[171], name_6371, ((V)((ToNum(n_6374) - ToNum(t_6372))))), ref _ic6375[3421]);
SetC(I_5341, "prev", V.Null, ref _ic6375[3422]);
SetC(I_5341, "shots", Arr(), ref _ic6375[3423]);
SetC(GetC(I_5341, "flw", ref _ic6375[3424]), "v", ((V)(0D)), ref _ic6375[3425]);
Call(tick_67, V.Undef, I_5341, n_6374, ((V)(0.016)));
return default;
}, 2, "_pose", true)).Getter("state", Fn((V _self6377, int _argc6378, V _a6380, V _a6381, V _a6382, V _a6383, V[] _rest6379) => {
IC[] _ic6384 = _ic;
if (_self6377.IsNullish) _self6377 = GlobalV;
return GetC(GetC(I_5341, "cur", ref _ic6384[3426]), "name", ref _ic6384[3427]);
return default;
}, 0, "state", false)).Put("_I", I_5341).V, ref _ic5346[3430]);
return default;
}, 3, "mount", false);
if (Truthy(GetC(GV("window", ref _ic6385[3431]), "RiveRig", ref _ic6385[3432]))) {
return default;
}
FAB_8 = V.Null;
NS_10 = ((V)("http://www.w3.org/2000/svg"));
D2R_11 = (System.Math.PI / 180D);
TAU_12 = (System.Math.PI * 2D);
clamp_13 = KnownFn(Fn((V _arrowThis6392, int _argc6386, V v_407, V a_405, V b_406, V _a6391, V[] _rest6387) => {
return ((V)(Max(ToNum(a_405), Min(ToNum(b_406), ToNum(v_407)))));
}, 3, "", true), 1);
r2_14 = KnownFn(Fn((V _arrowThis6399, int _argc6393, V n_409, V _a6396, V _a6397, V _a6398, V[] _rest6394) => {
return ((V)((Round((ToNum(n_409) * 100D)) / 100D)));
}, 1, "", true), 3);
lerp_15 = KnownFn(Fn((V _arrowThis6406, int _argc6400, V a_2378, V b_2379, V t_2380, V _a6405, V[] _rest6401) => {
return Add(a_2378, ((V)(((ToNum(b_2379) - ToNum(a_2378)) * ToNum(t_2380)))));
}, 3, "", true), 4);
SM_16 = KnownFn(Fn((V _arrowThis6413, int _argc6407, V x_403, V _a6410, V _a6411, V _a6412, V[] _rest6408) => {
x_403 = ((V)(H404(ToNum(x_403), 0D, 1D)));
return ((V)(((ToNum(x_403) * ToNum(x_403)) * (3D - (2D * ToNum(x_403))))));
return default;
}, 1, "", true), 2);
XBATH_OFF_17 = Lit(ref _sh[172], _ln[172], ((V)(1D)), ((V)(1D)), ((V)(1D)));
extOn_18 = Fn((V _arrowThis6421, int _argc6414, V n0_6420, V _a6417, V _a6418, V _a6419, V[] _rest6415) => {
MC[] _mc6424 = _mc;
V n_6422 = default;
n_6422 = GetI(InvokeC(((V)(ToStrS((n0_6420 is var _t6423 && Truthy(_t6423) ? _t6423 : ((V)("")))))), "split", ref _mc6424[767], ((V)("@"))), 0);
return ((!(!(Truthy(n_6422))) ? V.True : V.False) is var _t6429 && !Truthy(_t6429) ? _t6429 : ((InvokeC(NewRegExp(RX8, "^poke(_|$)", ""), "test", ref _mc6424[768], n_6422) is var _t6426 && Truthy(_t6426) ? _t6426 : (InvokeC(NewRegExp(RX9, "^bath_", ""), "test", ref _mc6424[769], n_6422) is var _t6425 && !Truthy(_t6425) ? _t6425 : (!(Truthy(GetK(XBATH_OFF_17, n_6422))) ? V.True : V.False))) is var _t6428 && Truthy(_t6428) ? _t6428 : (InvokeC(NewRegExp(RX10, "^hf\\d+$", ""), "test", ref _mc6424[770], n_6422) is var _t6427 && !Truthy(_t6427) ? _t6427 : (!SEqS(n_6422, "hf3") ? V.True : V.False))));
return default;
}, 1, "", true);
noStrOf_19 = Fn((V _arrowThis6437, int _argc6430, V n_6436, V _a6433, V _a6434, V _a6435, V[] _rest6431) => {
return (!(Truthy(Call(extOn_18, V.Undef, n_6436))) ? V.True : V.False);
}, 1, "", true);
ARMX_20 = 0D;
JUMPY_21 = NewObj(0).V;
bez_22 = Fn((V _arrowThis6448, int _argc6438, V x1_6444, V y1_6445, V x2_6446, V y2_6447, V[] _rest6439) => {
double cx_6449 = 0;
double bx_6450 = 0;
double ax_6451 = 0;
double cy_6452 = 0;
double by_6453 = 0;
double ay_6454 = 0;
V X_6455 = default;
V dX_6456 = default;
V Y_6457 = default;
cx_6449 = (3D * ToNum(x1_6444));
bx_6450 = ((3D * (ToNum(x2_6446) - ToNum(x1_6444))) - cx_6449);
ax_6451 = ((1D - cx_6449) - bx_6450);
cy_6452 = (3D * ToNum(y1_6445));
by_6453 = ((3D * (ToNum(y2_6447) - ToNum(y1_6445))) - cy_6452);
ay_6454 = ((1D - cy_6452) - by_6453);
X_6455 = Fn((V _arrowThis6465, int _argc6458, V t_6464, V _a6461, V _a6462, V _a6463, V[] _rest6459) => {
return ((V)((((((ax_6451 * ToNum(t_6464)) + bx_6450) * ToNum(t_6464)) + cx_6449) * ToNum(t_6464))));
}, 1, "", true);
dX_6456 = Fn((V _arrowThis6473, int _argc6466, V t_6472, V _a6469, V _a6470, V _a6471, V[] _rest6467) => {
return ((V)((((((3D * ax_6451) * ToNum(t_6472)) + (2D * bx_6450)) * ToNum(t_6472)) + cx_6449)));
}, 1, "", true);
Y_6457 = Fn((V _arrowThis6481, int _argc6474, V t_6480, V _a6477, V _a6478, V _a6479, V[] _rest6475) => {
return ((V)((((((ay_6454 * ToNum(t_6480)) + by_6453) * ToNum(t_6480)) + cy_6452) * ToNum(t_6480))));
}, 1, "", true);
return Fn((V _arrowThis6489, int _argc6482, V x_6488, V _a6485, V _a6486, V _a6487, V[] _rest6483) => {
V t_6490 = default;
if (LeN(x_6488, 0D)) {
return ((V)(0D));
}
if (GeN(x_6488, 1D)) {
return ((V)(1D));
}
t_6490 = x_6488;
{
double i_6491 = 0;
i_6491 = 0D;
while (true) {
if (!((i_6491 < 8D))) break;
V d_6493 = default;
d_6493 = Call(dX_6456, V.Undef, t_6490);
if ((System.Math.Abs(ToNum(d_6493)) < 0.00001)) {
break;
}
t_6490 = ((V)(H404((ToNum(t_6490) - ((ToNum(Call(X_6455, V.Undef, t_6490)) - ToNum(x_6488)) / ToNum(d_6493))), 0D, 1D)));
i_6491++;
}
}
return Call(Y_6457, V.Undef, t_6490);
return default;
}, 1, "", true);
return default;
}, 4, "", true);
EZ_23 = Lit(ref _sh[173], _ln[173], Fn((V _arrowThis6501, int _argc6494, V x_6500, V _a6497, V _a6498, V _a6499, V[] _rest6495) => {
return x_6500;
}, 1, "l", true), Call(bez_22, V.Undef, ((V)(0.45)), ((V)(0D)), ((V)(0.55)), ((V)(1D))), Call(bez_22, V.Undef, ((V)(0.37)), ((V)(0D)), ((V)(0.63)), ((V)(1D))), Fn((V _arrowThis6509, int _argc6502, V x_6508, V _a6505, V _a6506, V _a6507, V[] _rest6503) => {
return ((V)((1D - Pow((1D - ToNum(x_6508)), 2.4))));
}, 1, "o", true), Fn((V _arrowThis6517, int _argc6510, V x_6516, V _a6513, V _a6514, V _a6515, V[] _rest6511) => {
return ((V)(Pow(ToNum(x_6516), 2.2)));
}, 1, "i", true), Call(bez_22, V.Undef, ((V)(0.34)), ((V)(1.45)), ((V)(0.64)), ((V)(1D))));
kv_24 = Fn((V _arrowThis6526, int _argc6518, V K_6524, V t_6525, V _a6522, V _a6523, V[] _rest6519) => {
if (Le(t_6525, GetI(GetI(K_6524, 0), 0))) {
return GetI(GetI(K_6524, 0), 1);
}
{
double i_6527 = 0;
i_6527 = 1D;
while (true) {
if (!(Lt(((V)(i_6527)), GetLen(K_6524)))) break;
V b_6529 = default;
b_6529 = GetIdx(K_6524, i_6527);
if (Le(t_6525, GetI(b_6529, 0))) {
V a_6530 = default;
a_6530 = GetIdx(K_6524, (i_6527 - 1D));
return Add(GetI(a_6530, 1), ((V)(((ToNum(GetI(b_6529, 1)) - ToNum(GetI(a_6530, 1))) * ToNum(InvokeK(EZ_23, (GetI(b_6529, 2) is var _t6531 && Truthy(_t6531) ? _t6531 : ((V)("io"))), ((V)(((ToNum(t_6525) - ToNum(GetI(a_6530, 0))) / Max(1D, (ToNum(GetI(b_6529, 0)) - ToNum(GetI(a_6530, 0)))))))))))));
}
i_6527++;
}
}
return GetI(GetIdx(K_6524, (ToNum(GetLen(K_6524)) - 1D)), 1);
return default;
}, 2, "", true);
Fol_25 = ClassOf(Fn((V _self6532, int _argc6533, V v_6539, V w_6540, V z_6541, V _a6538, V[] _rest6534) => {
IC[] _ic6543 = _ic;
if (_self6532.IsNullish) _self6532 = GlobalV;
SetC(_self6532, "v", (v_6539 is var _t6542 && Truthy(_t6542) ? _t6542 : ((V)(0D))), ref _ic6543[3433]);
SetC(_self6532, "d", ((V)(0D)), ref _ic6543[3434]);
SetC(_self6532, "w", w_6540, ref _ic6543[3435]);
SetC(_self6532, "z", (z_6541.IsNullish ? ((V)(1D)) : z_6541), ref _ic6543[3436]);
return default;
}, 3, "Fol", false)).Method("step", Fn((V _self6544, int _argc6545, V t_6551, V dt_6552, V _a6549, V _a6550, V[] _rest6546) => {
IC[] _ic6557 = _ic;
double n_6553 = 0;
double h_6554 = 0;
if (_self6544.IsNullish) _self6544 = GlobalV;
n_6553 = Max(1D, System.Math.Ceiling((ToNum(dt_6552) / 0.006)));
h_6554 = (ToNum(dt_6552) / n_6553);
{
double i_6555 = 0;
i_6555 = 0D;
while (true) {
if (!((i_6555 < n_6553))) break;
OpSetC(_self6544, "d", 0, ((V)(((((ToNum(GetC(_self6544, "w", ref _ic6557[3437])) * ToNum(GetC(_self6544, "w", ref _ic6557[3438]))) * (ToNum(t_6551) - ToNum(GetC(_self6544, "v", ref _ic6557[3439])))) - (((2D * ToNum(GetC(_self6544, "z", ref _ic6557[3440]))) * ToNum(GetC(_self6544, "w", ref _ic6557[3441]))) * ToNum(GetC(_self6544, "d", ref _ic6557[3442])))) * h_6554))), ref _ic6557[3443]);
OpSetC(_self6544, "v", 0, ((V)((ToNum(GetC(_self6544, "d", ref _ic6557[3444])) * h_6554))), ref _ic6557[3445]);
i_6555++;
}
}
return GetC(_self6544, "v", ref _ic6557[3446]);
return default;
}, 2, "step", false)).V;
ellS_27 = Fn((V _arrowThis6570, int _argc6558, V cx_6564, V cy_6565, V rx_6566, V ry_6567, V[] _rest6559) => {
MC[] _mc6596 = _mc;
double k_6571 = 0;
double c_6572 = 0;
double s_6573 = 0;
V P_6574 = default;
V @out_6575 = default;
V rot_6568 = default;
V n_6569 = default;
rot_6568 = (_argc6558 > 4 ? _rest6559[0] : V.Undef);
n_6569 = (_argc6558 > 5 ? _rest6559[1] : V.Undef);
n_6569 = (n_6569 is var _t6576 && Truthy(_t6576) ? _t6576 : ((V)(8D)));
k_6571 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6569)))));
c_6572 = FdLibm.Cos((ToNum((rot_6568 is var _t6577 && Truthy(_t6577) ? _t6577 : ((V)(0D)))) * D2R_11));
s_6573 = FdLibm.Sin((ToNum((rot_6568 is var _t6578 && Truthy(_t6578) ? _t6578 : ((V)(0D)))) * D2R_11));
P_6574 = FnTup((V _arrowThis6587, int _argc6579, V x_6585, V y_6586, V _a6583, V _a6584, V[] _rest6580) => {
return new Tup(((V)((ToNum(Add(cx_6564, ((V)((ToNum(x_6585) * c_6572))))) - (ToNum(y_6586) * s_6573)))), Add(Add(cy_6565, ((V)((ToNum(x_6585) * s_6573)))), ((V)((ToNum(y_6586) * c_6572)))));
}, 2, "", true);
@out_6575 = Arr(Lit(ref _sh[174], _ln[174], ((V)("M")), Arr(Call(P_6574, V.Undef, rx_6566, ((V)(0D))))));
{
double i_6588 = 0;
i_6588 = 0D;
while (true) {
if (!(Lt(((V)(i_6588)), n_6569))) break;
double a0_6590 = 0;
double a1_6591 = 0;
double c0_6592 = 0;
double s0_6593 = 0;
double c1_6594 = 0;
double s1_6595 = 0;
a0_6590 = ((i_6588 / ToNum(n_6569)) * TAU_12);
a1_6591 = (((i_6588 + 1D) / ToNum(n_6569)) * TAU_12);
c0_6592 = FdLibm.Cos(a0_6590);
s0_6593 = FdLibm.Sin(a0_6590);
c1_6594 = FdLibm.Cos(a1_6591);
s1_6595 = FdLibm.Sin(a1_6591);
PushC(@out_6575, ref _mc6596[771], Lit(ref _sh[175], _ln[175], ((V)("C")), Arr(Call(P_6574, V.Undef, ((V)((ToNum(rx_6566) * (c0_6592 - (k_6571 * s0_6593))))), ((V)((ToNum(ry_6567) * (s0_6593 + (k_6571 * c0_6592)))))), Call(P_6574, V.Undef, ((V)((ToNum(rx_6566) * (c1_6594 + (k_6571 * s1_6595))))), ((V)((ToNum(ry_6567) * (s1_6595 - (k_6571 * c1_6594)))))), Call(P_6574, V.Undef, ((V)((ToNum(rx_6566) * c1_6594))), ((V)((ToNum(ry_6567) * s1_6595)))))));
i_6588++;
}
}
PushC(@out_6575, ref _mc6596[772], Lit(ref _sh[176], _ln[176], ((V)("Z"))));
return @out_6575;
return default;
}, 6, "", true);
ELB_28 = Arr();
ellS1_29 = Fn((V _arrowThis6609, int _argc6597, V cx_6603, V cy_6604, V rx_6605, V ry_6606, V[] _rest6598) => {
MC[] _mc6619 = _mc;
IC[] _ic6622 = _ic;
V B_6610 = default;
double k_6611 = 0;
double c_6612 = 0;
double s_6613 = 0;
double y0_6614 = 0;
V q_6615 = default;
V rot_6607 = default;
V n_6608 = default;
rot_6607 = (_argc6597 > 4 ? _rest6598[0] : V.Undef);
n_6608 = (_argc6597 > 5 ? _rest6598[1] : V.Undef);
n_6608 = (n_6608 is var _t6616 && Truthy(_t6616) ? _t6616 : ((V)(8D)));
B_6610 = GetK(ELB_28, n_6608);
if (!(Truthy(B_6610))) {
B_6610 = Arr(Lit(ref _sh[177], _ln[177], ((V)("M")), Arr(Arr(((V)(0D)), ((V)(0D))))));
{
double i_6617 = 0;
i_6617 = 0D;
while (true) {
if (!(Lt(((V)(i_6617)), n_6608))) break;
PushC(B_6610, ref _mc6619[773], Lit(ref _sh[178], _ln[178], ((V)("C")), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D))))));
i_6617++;
}
}
PushC(B_6610, ref _mc6619[774], Lit(ref _sh[179], _ln[179], ((V)("Z"))));
SetK(ELB_28, n_6608, B_6610);
}
k_6611 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6608)))));
c_6612 = FdLibm.Cos((ToNum((rot_6607 is var _t6620 && Truthy(_t6620) ? _t6620 : ((V)(0D)))) * D2R_11));
s_6613 = FdLibm.Sin((ToNum((rot_6607 is var _t6621 && Truthy(_t6621) ? _t6621 : ((V)(0D)))) * D2R_11));
y0_6614 = 0D;
q_6615 = GetI(GetC(GetI(B_6610, 0), "p", ref _ic6622[3447]), 0);
SetIdx(q_6615, 0D, ((V)((ToNum(Add(cx_6603, ((V)((ToNum(rx_6605) * c_6612))))) - (y0_6614 * s_6613)))));
SetIdx(q_6615, 1D, Add(Add(cy_6604, ((V)((ToNum(rx_6605) * s_6613)))), ((V)((y0_6614 * c_6612)))));
{
double i_6623 = 0;
i_6623 = 0D;
while (true) {
if (!(Lt(((V)(i_6623)), n_6608))) break;
double a0_6625 = 0;
double a1_6626 = 0;
double c0_6627 = 0;
double s0_6628 = 0;
double c1_6629 = 0;
double s1_6630 = 0;
V p_6631 = default;
double x1_6632 = 0;
double y1_6633 = 0;
double x2_6634 = 0;
double y2_6635 = 0;
double x3_6636 = 0;
double y3_6637 = 0;
a0_6625 = ((i_6623 / ToNum(n_6608)) * TAU_12);
a1_6626 = (((i_6623 + 1D) / ToNum(n_6608)) * TAU_12);
c0_6627 = FdLibm.Cos(a0_6625);
s0_6628 = FdLibm.Sin(a0_6625);
c1_6629 = FdLibm.Cos(a1_6626);
s1_6630 = FdLibm.Sin(a1_6626);
p_6631 = GetC(GetIdx(B_6610, (i_6623 + 1D)), "p", ref _ic6622[3448]);
x1_6632 = (ToNum(rx_6605) * (c0_6627 - (k_6611 * s0_6628)));
y1_6633 = (ToNum(ry_6606) * (s0_6628 + (k_6611 * c0_6627)));
x2_6634 = (ToNum(rx_6605) * (c1_6629 + (k_6611 * s1_6630)));
y2_6635 = (ToNum(ry_6606) * (s1_6630 - (k_6611 * c1_6629)));
x3_6636 = (ToNum(rx_6605) * c1_6629);
y3_6637 = (ToNum(ry_6606) * s1_6630);
q_6615 = GetI(p_6631, 0);
SetIdx(q_6615, 0D, ((V)((ToNum(Add(cx_6603, ((V)((x1_6632 * c_6612))))) - (y1_6633 * s_6613)))));
SetIdx(q_6615, 1D, Add(Add(cy_6604, ((V)((x1_6632 * s_6613)))), ((V)((y1_6633 * c_6612)))));
q_6615 = GetI(p_6631, 1);
SetIdx(q_6615, 0D, ((V)((ToNum(Add(cx_6603, ((V)((x2_6634 * c_6612))))) - (y2_6635 * s_6613)))));
SetIdx(q_6615, 1D, Add(Add(cy_6604, ((V)((x2_6634 * s_6613)))), ((V)((y2_6635 * c_6612)))));
q_6615 = GetI(p_6631, 2);
SetIdx(q_6615, 0D, ((V)((ToNum(Add(cx_6603, ((V)((x3_6636 * c_6612))))) - (y3_6637 * s_6613)))));
SetIdx(q_6615, 1D, Add(Add(cy_6604, ((V)((x3_6636 * s_6613)))), ((V)((y3_6637 * c_6612)))));
i_6623++;
}
}
return B_6610;
return default;
}, 6, "", true);
furRing_30 = Fn((V _arrowThis6646, int _argc6638, V d_6644, V E_6645, V _a6642, V _a6643, V[] _rest6639) => {
MC[] _mc6663 = _mc;
IC[] _ic6673 = _ic;
V n_6647 = default;
V cx_6648 = default;
V cy_6649 = default;
V rx_6650 = default;
V ry0_6651 = default;
V ry_6652 = default;
V v_6653 = default;
V pol_6654 = default;
V V_6655 = default;
V Pk_6656 = default;
V p0_6657 = default;
V wrap_6658 = default;
V Vs_6659 = default;
V vfn_6660 = default;
V T_6661 = default;
V T2_6662 = default;
n_6647 = GetLen((InvokeC(d_6644, "match", ref _mc6663[775], NewRegExp(RX11, "Q", "g")) is var _t6664 && Truthy(_t6664) ? _t6664 : Arr()));
if (Truthy(((LtN(n_6647, 8D) ? V.True : V.False) is var _t6665 && Truthy(_t6665) ? _t6665 : InvokeC(NewRegExp(RX13, "[CLAHVS]", "i"), "test", ref _mc6663[777], InvokeC(d_6644, "replace", ref _mc6663[776], NewRegExp(RX12, "[MQZ]", "g"), ((V)(""))))))) {
return V.Null;
}
{ V _t6666 = E_6645;
{ V _t6667 = ListOf(_t6666);
{ V _t6668 = GetIdx(_t6667, 0D);
cx_6648 = _t6668; }
{ V _t6669 = GetIdx(_t6667, 1D);
cy_6649 = _t6669; }
{ V _t6670 = GetIdx(_t6667, 2D);
rx_6650 = _t6670; }
{ V _t6671 = GetIdx(_t6667, 3D);
ry0_6651 = _t6671; }
} }
ry_6652 = (ry0_6651 is var _t6672 && Truthy(_t6672) ? _t6672 : rx_6650);
v_6653 = InvokeC((InvokeC(d_6644, "match", ref _mc6663[778], NewRegExp(RX14, "-?\\d+\\.?\\d*", "g")) is var _t6674 && Truthy(_t6674) ? _t6674 : Arr()), "map", ref _mc6663[779], GV("Number", ref _ic6673[3449]));
pol_6654 = FnTup((V _arrowThis6683, int _argc6675, V x_6681, V y_6682, V _a6679, V _a6680, V[] _rest6676) => {
return new Tup(((V)(FdLibm.Atan2(((ToNum(x_6681) - ToNum(cx_6648)) / ToNum(rx_6650)), ((-(ToNum(y_6682) - ToNum(cy_6649))) / ToNum(ry_6652))))), ((V)(Hypot(((ToNum(x_6681) - ToNum(cx_6648)) / ToNum(rx_6650)), ((ToNum(y_6682) - ToNum(cy_6649)) / ToNum(ry_6652))))));
}, 2, "", true);
V_6655 = Arr();
Pk_6656 = Arr();
p0_6657 = Arr(GetI(v_6653, 0), GetI(v_6653, 1));
{
double k_6684 = 0;
k_6684 = 2D;
while (true) {
if (!(Lt(((V)((k_6684 + 3D))), GetLen(v_6653)))) break;
Tup c_6686 = default;
V p1_6687 = default;
V best_6688 = default;
c_6686 = new Tup(GetIdx(v_6653, k_6684), GetIdx(v_6653, (k_6684 + 1D)));
p1_6687 = Arr(GetIdx(v_6653, (k_6684 + 2D)), GetIdx(v_6653, (k_6684 + 3D)));
PushC(V_6655, ref _mc6663[780], Call(pol_6654, V.Undef, GetI(p0_6657, 0), GetI(p0_6657, 1)));
best_6688 = V.Null;
{
double i_6689 = 0;
i_6689 = 1D;
while (true) {
if (!((i_6689 < 20D))) break;
double t_6691 = 0;
double u_6692 = 0;
V q_6693 = default;
t_6691 = (i_6689 / 20D);
u_6692 = (1D - t_6691);
q_6693 = Call(pol_6654, V.Undef, ((V)(((((u_6692 * u_6692) * ToNum(GetI(p0_6657, 0))) + (((2D * u_6692) * t_6691) * ToNum(c_6686.Get(0)))) + ((t_6691 * t_6691) * ToNum(GetI(p1_6687, 0)))))), ((V)(((((u_6692 * u_6692) * ToNum(GetI(p0_6657, 1))) + (((2D * u_6692) * t_6691) * ToNum(c_6686.Get(1)))) + ((t_6691 * t_6691) * ToNum(GetI(p1_6687, 1)))))));
if ((!(Truthy(best_6688)) || Gt(GetI(q_6693, 1), GetI(best_6688, 1)))) {
best_6688 = q_6693;
}
i_6689++;
}
}
PushC(Pk_6656, ref _mc6663[781], best_6688);
p0_6657 = p1_6687;
k_6684 = (k_6684 + 4D);
}
}
wrap_6658 = Fn((V _arrowThis6701, int _argc6694, V a_6700, V _a6697, V _a6698, V _a6699, V[] _rest6695) => {
return ((V)(FdLibm.Atan2(FdLibm.Sin(ToNum(a_6700)), FdLibm.Cos(ToNum(a_6700)))));
}, 1, "", true);
Vs_6659 = InvokeC(InvokeC(V_6655, "slice", ref _mc6663[782]), "sort", ref _mc6663[783], Fn((V _arrowThis6710, int _argc6702, V a_6708, V b_6709, V _a6706, V _a6707, V[] _rest6703) => {
return ((V)((ToNum(GetI(a_6708, 0)) - ToNum(GetI(b_6709, 0)))));
}, 2, "", true));
vfn_6660 = Fn((V _arrowThis6718, int _argc6711, V th_6717, V _a6714, V _a6715, V _a6716, V[] _rest6712) => {
th_6717 = ((V)(H6719(ToNum(th_6717))));
{
double i_6720 = 0;
i_6720 = 0D;
while (true) {
if (!(Lt(((V)(i_6720)), GetLen(Vs_6659)))) break;
V a_6722 = default;
V b_6723 = default;
double span_6724 = 0;
double o_6725 = 0;
a_6722 = GetIdx(Vs_6659, i_6720);
b_6723 = GetIdx(Vs_6659, ((i_6720 + 1D) % ToNum(GetLen(Vs_6659))));
span_6724 = H6719((ToNum(GetI(b_6723, 0)) - ToNum(GetI(a_6722, 0))));
if ((span_6724 <= 0D)) {
span_6724 = (span_6724 + TAU_12);
}
o_6725 = H6719((ToNum(th_6717) - ToNum(GetI(a_6722, 0))));
if ((o_6725 < 0D)) {
o_6725 = (o_6725 + TAU_12);
}
if ((o_6725 <= span_6724)) {
return Add(GetI(a_6722, 1), ((V)((((ToNum(GetI(b_6723, 1)) - ToNum(GetI(a_6722, 1))) * o_6725) / span_6724))));
}
i_6720++;
}
}
return GetI(GetI(Vs_6659, 0), 1);
return default;
}, 1, "", true);
T_6661 = InvokeC(Pk_6656, "map", ref _mc6663[784], Fn((V _arrowThis6734, int _argc6726, V q_6732, V i_6733, V _a6730, V _a6731, V[] _rest6727) => {
V pv_6735 = default;
V nx_6736 = default;
double dl_6737 = 0;
double vv_6738 = 0;
double lo_6739 = 0;
V hi_6740 = default;
double r_6741 = 0;
pv_6735 = GetIdx(Pk_6656, (ToNum(Add(((V)((ToNum(i_6733) - 1D))), n_6647)) % ToNum(n_6647)));
nx_6736 = GetIdx(Pk_6656, (ToNum(Add(i_6733, ((V)(1D)))) % ToNum(n_6647)));
dl_6737 = ((System.Math.Abs(H6719((ToNum(GetI(q_6732, 0)) - ToNum(GetI(pv_6735, 0))))) + System.Math.Abs(H6719((ToNum(GetI(nx_6736, 0)) - ToNum(GetI(q_6732, 0)))))) / 4D);
vv_6738 = (ToNum(Add(Call(vfn_6660, V.Undef, ((V)((ToNum(GetI(q_6732, 0)) - dl_6737)))), Call(vfn_6660, V.Undef, Add(GetI(q_6732, 0), ((V)(dl_6737)))))) / 2D);
lo_6739 = 0.001;
hi_6740 = GetI(q_6732, 1);
{
double it_6742 = 0;
it_6742 = 0D;
while (true) {
if (!((it_6742 < 40D))) break;
double r_6744 = 0;
double D0_6745 = 0;
double f_6746 = 0;
r_6744 = (ToNum(Add(((V)(lo_6739)), hi_6740)) / 2D);
D0_6745 = (ToNum(GetI(q_6732, 1)) - r_6744);
f_6746 = (((D0_6745 * FdLibm.Cos(dl_6737)) + System.Math.Sqrt(Max(0D, ((r_6744 * r_6744) - (((D0_6745 * D0_6745) * FdLibm.Sin(dl_6737)) * FdLibm.Sin(dl_6737)))))) - vv_6738);
if ((f_6746 > 0D)) {
hi_6740 = ((V)(r_6744));
} else {
lo_6739 = r_6744;
}
it_6742++;
}
}
r_6741 = (ToNum(Add(((V)(lo_6739)), hi_6740)) / 2D);
return Lit(ref _sh[180], _ln[180], GetI(q_6732, 0), ((V)((ToNum(GetI(q_6732, 1)) - r_6741))), ((V)(r_6741)));
return default;
}, 2, "", true));
T2_6662 = InvokeC(T_6661, "map", ref _mc6663[785], Fn((V _arrowThis6755, int _argc6747, V t_6753, V i_6754, V _a6751, V _a6752, V[] _rest6748) => {
IC[] _ic6757 = _ic;
V u_6756 = default;
u_6756 = GetIdx(T_6661, (ToNum(Add(i_6754, ((V)(1D)))) % ToNum(n_6647)));
return Lit(ref _sh[181], _ln[181], Add(GetC(t_6753, "th", ref _ic6757[3450]), ((V)((H6719((ToNum(GetC(u_6756, "th", ref _ic6757[3451])) - ToNum(GetC(t_6753, "th", ref _ic6757[3452])))) / 2D)))), ((V)((ToNum(Add(GetC(t_6753, "D", ref _ic6757[3453]), GetC(u_6756, "D", ref _ic6757[3454]))) / 2D))), ((V)((ToNum(Add(GetC(t_6753, "r", ref _ic6757[3455]), GetC(u_6756, "r", ref _ic6757[3456]))) / 2D))));
return default;
}, 2, "", true));
return Lit(ref _sh[182], _ln[182], Arr(Arr(((V)((System.Math.PI / 2D))), T_6661), Arr(((V)(0D)), T_6661), Arr(((V)((System.Math.PI / 4D))), T2_6662), Arr(((V)(((3D * System.Math.PI) / 4D))), T2_6662)), cx_6648, cy_6649, rx_6650, ry_6652, vfn_6660, n_6647);
return default;
}, 2, "", true);
furPts_31 = Fn((V _arrowThis6766, int _argc6758, V F_6764, V yaw_6765, V _a6762, V _a6763, V[] _rest6759) => {
MC[] _mc6797 = _mc;
IC[] _ic6796 = _ic;
double M_6767 = 0;
V @out_6768 = default;
V C_6769 = default;
M_6767 = 168D;
@out_6768 = Arr();
C_6769 = Arr();
InvokeC(GetC(F_6764, "R", ref _ic6796[3462]), "forEach", ref _mc6797[788], Fn((V _arrowThis6781, int _argc6770, V _a6772, V _a6773, V _a6774, V _a6775, V[] _rest6771) => {
MC[] _mc6795 = _mc;
double xs_6782 = 0;
V l0_6778 = default;
V T_6780 = default;
{ V _t6776 = ListOf(_a6772);
{ V _t6777 = GetIdx(_t6776, 0D);
l0_6778 = _t6777; }
{ V _t6779 = GetIdx(_t6776, 1D);
T_6780 = _t6779; }
}
xs_6782 = FdLibm.Sin(ToNum(Add(l0_6778, yaw_6765)));
InvokeC(T_6780, "forEach", ref _mc6795[787], Fn((V _arrowThis6790, int _argc6783, V t_6789, V _a6786, V _a6787, V _a6788, V[] _rest6784) => {
MC[] _mc6794 = _mc;
IC[] _ic6793 = _ic;
double x_6791 = 0;
double y_6792 = 0;
x_6791 = ((FdLibm.Sin(ToNum(GetC(t_6789, "th", ref _ic6793[3457]))) * ToNum(GetC(t_6789, "D", ref _ic6793[3458]))) * xs_6782);
y_6792 = (FdLibm.Cos(ToNum(GetC(t_6789, "th", ref _ic6793[3459]))) * ToNum(GetC(t_6789, "D", ref _ic6793[3460])));
PushC(C_6769, ref _mc6794[786], Lit(ref _sh[183], _ln[183], ((V)(Hypot(x_6791, y_6792))), ((V)(FdLibm.Atan2(x_6791, y_6792))), GetC(t_6789, "r", ref _ic6793[3461])));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
{
double i_6798 = 0;
i_6798 = 0D;
while (true) {
if (!((i_6798 < M_6767))) break;
double th_6800 = 0;
double rho_6801 = 0;
th_6800 = ((i_6798 / M_6767) * TAU_12);
rho_6801 = (ToNum(InvokeC(F_6764, "vfn", ref _mc6797[789], ((V)(th_6800)))) * 0.995);
{
foreach (V _k6802 in new JsIter(C_6769)) {
V q_6803 = default;
q_6803 = _k6802;
double dl_6804 = 0;
double sn_6805 = 0;
dl_6804 = (th_6800 - ToNum(GetC(q_6803, "ph", ref _ic6796[3463])));
sn_6805 = (ToNum(GetC(q_6803, "s", ref _ic6796[3464])) * FdLibm.Sin(dl_6804));
if ((Lt(((V)(System.Math.Abs(sn_6805))), GetC(q_6803, "r", ref _ic6796[3465])) && (FdLibm.Cos(dl_6804) > 0D))) {
double e_6806 = 0;
e_6806 = ((ToNum(GetC(q_6803, "s", ref _ic6796[3466])) * FdLibm.Cos(dl_6804)) + System.Math.Sqrt(((ToNum(GetC(q_6803, "r", ref _ic6796[3467])) * ToNum(GetC(q_6803, "r", ref _ic6796[3468]))) - (sn_6805 * sn_6805))));
if ((e_6806 > rho_6801)) {
rho_6801 = e_6806;
}
}
}
}
PushC(@out_6768, ref _mc6797[790], Arr(Add(GetC(F_6764, "cx", ref _ic6796[3469]), ((V)(((ToNum(GetC(F_6764, "rx", ref _ic6796[3470])) * rho_6801) * FdLibm.Sin(th_6800))))), ((V)((ToNum(GetC(F_6764, "cy", ref _ic6796[3471])) - ((ToNum(GetC(F_6764, "ry", ref _ic6796[3472])) * rho_6801) * FdLibm.Cos(th_6800)))))));
i_6798++;
}
}
return @out_6768;
return default;
}, 2, "", true);
toD_32 = Fn((V _arrowThis6815, int _argc6807, V segs_6813, V F_6814, V _a6811, V _a6812, V[] _rest6808) => {
IC[] _ic6819 = _ic;
JsStrBuf s_6816 = null;
s_6816 = JsStrBuf.Local("");
{
foreach (V _k6817 in new JsIter(segs_6813)) {
V g_6818 = default;
g_6818 = _k6817;
if (SEqS(GetC(g_6818, "c", ref _ic6819[3473]), "Z")) {
s_6816.S("Z");
continue;
}
s_6816.V(GetC(g_6818, "c", ref _ic6819[3474]));
{
foreach (V _k6820 in new JsIter(GetC(g_6818, "p", ref _ic6819[3475]))) {
V p_6821 = default;
p_6821 = _k6820;
Tup q_6822 = default;
q_6822 = CallT(F_6814, V.Undef, GetI(p_6821, 0), GetI(p_6821, 1));
s_6816.N(H408(ToNum(q_6822.Get(0)))).S(" ").N(H408(ToNum(q_6822.Get(1)))).S(" ");
}
}
}
}
return ((V)(s_6816.Str));
return default;
}, 2, "", true);
smoothD_33 = Fn((V _arrowThis6830, int _argc6823, V P_6829, V _a6826, V _a6827, V _a6828, V[] _rest6824) => {
JsStrBuf s_6831 = null;
s_6831 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H408(ToNum(GetI(GetI(P_6829, 0), 0)))).S(" ").N(H408(ToNum(GetI(GetI(P_6829, 0), 1)))).End());
{
double i_6832 = 0;
i_6832 = 0D;
while (true) {
if (!((i_6832 < (ToNum(GetLen(P_6829)) - 1D)))) break;
V p0_6834 = default;
V p1_6835 = default;
V p2_6836 = default;
V p3_6837 = default;
p0_6834 = (GetIdx(P_6829, (i_6832 - 1D)) is var _t6838 && Truthy(_t6838) ? _t6838 : GetIdx(P_6829, i_6832));
p1_6835 = GetIdx(P_6829, i_6832);
p2_6836 = GetIdx(P_6829, (i_6832 + 1D));
p3_6837 = (GetIdx(P_6829, (i_6832 + 2D)) is var _t6839 && Truthy(_t6839) ? _t6839 : p2_6836);
s_6831.S(" C").N(H408(ToNum(Add(GetI(p1_6835, 0), ((V)(((ToNum(GetI(p2_6836, 0)) - ToNum(GetI(p0_6834, 0))) / 6D))))))).S(" ").N(H408(ToNum(Add(GetI(p1_6835, 1), ((V)(((ToNum(GetI(p2_6836, 1)) - ToNum(GetI(p0_6834, 1))) / 6D))))))).S(" ").N(H408((ToNum(GetI(p2_6836, 0)) - ((ToNum(GetI(p3_6837, 0)) - ToNum(GetI(p1_6835, 0))) / 6D)))).S(" ").N(H408((ToNum(GetI(p2_6836, 1)) - ((ToNum(GetI(p3_6837, 1)) - ToNum(GetI(p1_6835, 1))) / 6D)))).S(" ").N(H408(ToNum(GetI(p2_6836, 0)))).S(" ").N(H408(ToNum(GetI(p2_6836, 1))));
i_6832++;
}
}
return ((V)(s_6831.Str));
return default;
}, 1, "", true);
flat_34 = Fn((V _arrowThis6848, int _argc6840, V segs_6846, V n_6847, V _a6844, V _a6845, V[] _rest6841) => {
MC[] _mc6854 = _mc;
IC[] _ic6853 = _ic;
V @out_6849 = default;
V p_6850 = default;
@out_6849 = Arr();
p_6850 = V.Null;
{
foreach (V _k6851 in new JsIter(segs_6846)) {
V g_6852 = default;
g_6852 = _k6851;
if ((SEqS(GetC(g_6852, "c", ref _ic6853[3476]), "M") || SEqS(GetC(g_6852, "c", ref _ic6853[3477]), "L"))) {
p_6850 = GetI(GetC(g_6852, "p", ref _ic6853[3478]), 0);
PushC(@out_6849, ref _mc6854[791], p_6850);
} else {
if (SEqS(GetC(g_6852, "c", ref _ic6853[3479]), "Q")) {
V a_6855 = default;
V b_6856 = default;
{ V _t6857 = GetC(g_6852, "p", ref _ic6853[3480]);
{ V _t6858 = ListOf(_t6857);
{ V _t6859 = GetIdx(_t6858, 0D);
a_6855 = _t6859; }
{ V _t6860 = GetIdx(_t6858, 1D);
b_6856 = _t6860; }
} }
{
double i_6861 = 0;
i_6861 = 1D;
while (true) {
if (!(Le(((V)(i_6861)), n_6847))) break;
double t_6863 = 0;
double m_6864 = 0;
t_6863 = (i_6861 / ToNum(n_6847));
m_6864 = (1D - t_6863);
PushC(@out_6849, ref _mc6854[792], Arr(((V)(((((m_6864 * m_6864) * ToNum(GetI(p_6850, 0))) + (((2D * m_6864) * t_6863) * ToNum(GetI(a_6855, 0)))) + ((t_6863 * t_6863) * ToNum(GetI(b_6856, 0)))))), ((V)(((((m_6864 * m_6864) * ToNum(GetI(p_6850, 1))) + (((2D * m_6864) * t_6863) * ToNum(GetI(a_6855, 1)))) + ((t_6863 * t_6863) * ToNum(GetI(b_6856, 1))))))));
i_6861++;
}
}
p_6850 = b_6856;
} else {
if (SEqS(GetC(g_6852, "c", ref _ic6853[3481]), "C")) {
V a_6865 = default;
V b_6866 = default;
V c_6867 = default;
{ V _t6868 = GetC(g_6852, "p", ref _ic6853[3482]);
{ V _t6869 = ListOf(_t6868);
{ V _t6870 = GetIdx(_t6869, 0D);
a_6865 = _t6870; }
{ V _t6871 = GetIdx(_t6869, 1D);
b_6866 = _t6871; }
{ V _t6872 = GetIdx(_t6869, 2D);
c_6867 = _t6872; }
} }
{
double i_6873 = 0;
i_6873 = 1D;
while (true) {
if (!(Le(((V)(i_6873)), n_6847))) break;
double t_6875 = 0;
double m_6876 = 0;
t_6875 = (i_6873 / ToNum(n_6847));
m_6876 = (1D - t_6875);
PushC(@out_6849, ref _mc6854[793], Arr(((V)(((((((m_6876 * m_6876) * m_6876) * ToNum(GetI(p_6850, 0))) + ((((3D * m_6876) * m_6876) * t_6875) * ToNum(GetI(a_6865, 0)))) + ((((3D * m_6876) * t_6875) * t_6875) * ToNum(GetI(b_6866, 0)))) + (((t_6875 * t_6875) * t_6875) * ToNum(GetI(c_6867, 0)))))), ((V)(((((((m_6876 * m_6876) * m_6876) * ToNum(GetI(p_6850, 1))) + ((((3D * m_6876) * m_6876) * t_6875) * ToNum(GetI(a_6865, 1)))) + ((((3D * m_6876) * t_6875) * t_6875) * ToNum(GetI(b_6866, 1)))) + (((t_6875 * t_6875) * t_6875) * ToNum(GetI(c_6867, 1))))))));
i_6873++;
}
}
p_6850 = c_6867;
}
}
}
}
}
return @out_6849;
return default;
}, 2, "", true);
hull_35 = Fn(Natives.HullFn, 1, "hull", true);
closedD_36 = Fn((V _arrowThis6884, int _argc6877, V P_6883, V _a6880, V _a6881, V _a6882, V[] _rest6878) => {
V n_6885 = default;
JsStrBuf s_6886 = null;
n_6885 = GetLen(P_6883);
if (LtN(n_6885, 3D)) {
return ((V)(""));
}
s_6886 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H408(ToNum(GetI(GetI(P_6883, 0), 0)))).S(" ").N(H408(ToNum(GetI(GetI(P_6883, 0), 1)))).End());
{
double i_6887 = 0;
i_6887 = 0D;
while (true) {
if (!(Lt(((V)(i_6887)), n_6885))) break;
V p0_6889 = default;
V p1_6890 = default;
V p2_6891 = default;
V p3_6892 = default;
p0_6889 = GetIdx(P_6883, (ToNum(Add(((V)((i_6887 - 1D))), n_6885)) % ToNum(n_6885)));
p1_6890 = GetIdx(P_6883, i_6887);
p2_6891 = GetIdx(P_6883, ((i_6887 + 1D) % ToNum(n_6885)));
p3_6892 = GetIdx(P_6883, ((i_6887 + 2D) % ToNum(n_6885)));
s_6886.S(" C").N(H408(ToNum(Add(GetI(p1_6890, 0), ((V)(((ToNum(GetI(p2_6891, 0)) - ToNum(GetI(p0_6889, 0))) / 6D))))))).S(" ").N(H408(ToNum(Add(GetI(p1_6890, 1), ((V)(((ToNum(GetI(p2_6891, 1)) - ToNum(GetI(p0_6889, 1))) / 6D))))))).S(" ").N(H408((ToNum(GetI(p2_6891, 0)) - ((ToNum(GetI(p3_6892, 0)) - ToNum(GetI(p1_6890, 0))) / 6D)))).S(" ").N(H408((ToNum(GetI(p2_6891, 1)) - ((ToNum(GetI(p3_6892, 1)) - ToNum(GetI(p1_6890, 1))) / 6D)))).S(" ").N(H408(ToNum(GetI(p2_6891, 0)))).S(" ").N(H408(ToNum(GetI(p2_6891, 1))));
i_6887++;
}
}
return ((V)(string.Concat(s_6886.Str, "Z")));
return default;
}, 1, "", true);
ellAx_37 = Fn((V _arrowThis6902, int _argc6893, V cx_6899, V cy_6900, V A_6901, V _a6898, V[] _rest6894) => {
double a_6903 = 0;
double b_6904 = 0;
double c_6905 = 0;
double tr_6906 = 0;
double df_6907 = 0;
a_6903 = 0D;
b_6904 = 0D;
c_6905 = 0D;
{
foreach (V _k6908 in new JsIter(A_6901)) {
V v_6909 = default;
v_6909 = _k6908;
a_6903 = (a_6903 + (ToNum(GetI(v_6909, 0)) * ToNum(GetI(v_6909, 0))));
b_6904 = (b_6904 + (ToNum(GetI(v_6909, 0)) * ToNum(GetI(v_6909, 1))));
c_6905 = (c_6905 + (ToNum(GetI(v_6909, 1)) * ToNum(GetI(v_6909, 1))));
}
}
tr_6906 = ((a_6903 + c_6905) / 2D);
df_6907 = System.Math.Sqrt(Max(0D, ((((a_6903 - c_6905) * (a_6903 - c_6905)) / 4D) + (b_6904 * b_6904))));
return Call(ellS_27, V.Undef, cx_6899, cy_6900, ((V)(System.Math.Sqrt((tr_6906 + df_6907)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_6906 - df_6907))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_6904), (a_6903 - c_6905))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
ellAx1_38 = Fn((V _arrowThis6919, int _argc6910, V cx_6916, V cy_6917, V A_6918, V _a6915, V[] _rest6911) => {
double a_6920 = 0;
double b_6921 = 0;
double c_6922 = 0;
double tr_6923 = 0;
double df_6924 = 0;
a_6920 = 0D;
b_6921 = 0D;
c_6922 = 0D;
{
double i_6925 = 0;
i_6925 = 0D;
while (true) {
if (!(Lt(((V)(i_6925)), GetLen(A_6918)))) break;
V v_6927 = default;
v_6927 = GetIdx(A_6918, i_6925);
a_6920 = (a_6920 + (ToNum(GetI(v_6927, 0)) * ToNum(GetI(v_6927, 0))));
b_6921 = (b_6921 + (ToNum(GetI(v_6927, 0)) * ToNum(GetI(v_6927, 1))));
c_6922 = (c_6922 + (ToNum(GetI(v_6927, 1)) * ToNum(GetI(v_6927, 1))));
i_6925++;
}
}
tr_6923 = ((a_6920 + c_6922) / 2D);
df_6924 = System.Math.Sqrt(Max(0D, ((((a_6920 - c_6922) * (a_6920 - c_6922)) / 4D) + (b_6921 * b_6921))));
return Call(ellS1_29, V.Undef, cx_6916, cy_6917, ((V)(System.Math.Sqrt((tr_6923 + df_6924)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_6923 - df_6924))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_6921), (a_6920 - c_6922))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
earSec_39 = Fn((V _arrowThis6936, int _argc6928, V e_6934, V poly_6935, V _a6932, V _a6933, V[] _rest6929) => {
MC[] _mc6964 = _mc;
IC[] _ic6948 = _ic;
V px_6937 = default;
V py_6938 = default;
V ux_6939 = default;
V uy_6940 = default;
double nx_6941 = 0;
V ny_6942 = default;
V A_6943 = default;
V amax_6944 = default;
double amin_6945 = 0;
V secs_6946 = default;
{ V _t6947 = GetC(e_6934, "pivot", ref _ic6948[3483]);
{ V _t6949 = ListOf(_t6947);
{ V _t6950 = GetIdx(_t6949, 0D);
px_6937 = _t6950; }
{ V _t6951 = GetIdx(_t6949, 1D);
py_6938 = _t6951; }
} }
ux_6939 = GetC(e_6934, "ux", ref _ic6948[3484]);
uy_6940 = GetC(e_6934, "uy", ref _ic6948[3485]);
nx_6941 = (-ToNum(uy_6940));
ny_6942 = ux_6939;
A_6943 = InvokeC(poly_6935, "map", ref _mc6964[794], FnTup((V _arrowThis6963, int _argc6952, V _a6954, V _a6955, V _a6956, V _a6957, V[] _rest6953) => {
V x_6960 = default;
V y_6962 = default;
{ V _t6958 = ListOf(_a6954);
{ V _t6959 = GetIdx(_t6958, 0D);
x_6960 = _t6959; }
{ V _t6961 = GetIdx(_t6958, 1D);
y_6962 = _t6961; }
}
return new Tup(((V)((((ToNum(x_6960) - ToNum(px_6937)) * ToNum(ux_6939)) + ((ToNum(y_6962) - ToNum(py_6938)) * ToNum(uy_6940))))), ((V)((((ToNum(x_6960) - ToNum(px_6937)) * nx_6941) + ((ToNum(y_6962) - ToNum(py_6938)) * ToNum(ny_6942))))));
}, 1, "", true));
amax_6944 = InvokeSpread(GV("Math", ref _ic6948[3486]), "max", new ArrBuilder().Spread(InvokeC(A_6943, "map", ref _mc6964[795], Fn((V _arrowThis6972, int _argc6965, V a_6971, V _a6968, V _a6969, V _a6970, V[] _rest6966) => {
return GetI(a_6971, 0);
}, 1, "", true))).V);
amin_6945 = Max(ToNum(InvokeSpread(GV("Math", ref _ic6948[3487]), "min", new ArrBuilder().Spread(InvokeC(A_6943, "map", ref _mc6964[796], Fn((V _arrowThis6980, int _argc6973, V a_6979, V _a6976, V _a6977, V _a6978, V[] _rest6974) => {
return GetI(a_6979, 0);
}, 1, "", true))).V)), (-4D));
secs_6946 = Arr();
{
double i_6981 = 0;
i_6981 = 0D;
while (true) {
if (!((i_6981 <= 13D))) break;
double a_6983 = 0;
double lo_6984 = 0;
double hi_6985 = 0;
double hw_6986 = 0;
double tc_6987 = 0;
double s_6988 = 0;
a_6983 = (amin_6945 + ((((ToNum(amax_6944) - amin_6945) - 0.5) * i_6981) / 13D));
lo_6984 = 1000000000D;
hi_6985 = (-1000000000D);
{
double j_6989 = 0;
j_6989 = 0D;
while (true) {
if (!(Lt(((V)(j_6989)), GetLen(A_6943)))) break;
V p_6991 = default;
V q_6992 = default;
p_6991 = GetIdx(A_6943, j_6989);
q_6992 = GetIdx(A_6943, ((j_6989 + 1D) % ToNum(GetLen(A_6943))));
if (((((ToNum(GetI(p_6991, 0)) - a_6983) * (ToNum(GetI(q_6992, 0)) - a_6983)) <= 0D) && !SEq(GetI(p_6991, 0), GetI(q_6992, 0)))) {
V t_6993 = default;
t_6993 = Add(GetI(p_6991, 1), ((V)((((ToNum(GetI(q_6992, 1)) - ToNum(GetI(p_6991, 1))) * (a_6983 - ToNum(GetI(p_6991, 0)))) / (ToNum(GetI(q_6992, 0)) - ToNum(GetI(p_6991, 0)))))));
lo_6984 = Min(lo_6984, ToNum(t_6993));
hi_6985 = Max(hi_6985, ToNum(t_6993));
}
j_6989++;
}
}
if ((lo_6984 > hi_6985)) {
goto _cont6982;
}
hw_6986 = Max(0.8, ((hi_6985 - lo_6984) / 2D));
tc_6987 = ((hi_6985 + lo_6984) / 2D);
s_6988 = H404((a_6983 / ToNum(amax_6944)), 0D, 1D);
PushC(secs_6946, ref _mc6964[797], Lit(ref _sh[184], _ln[184], ((V)(s_6988)), Add(Add(px_6937, ((V)((a_6983 * ToNum(ux_6939))))), ((V)((tc_6987 * nx_6941)))), Add(Add(py_6938, ((V)((a_6983 * ToNum(uy_6940))))), ((V)((tc_6987 * ToNum(ny_6942))))), ((V)(hw_6986)), ((V)(Max(0.8, ((hw_6986 * 0.55) * (0.3 + (0.7 * H402(((s_6988 - 0.1) / 0.4))))))))));
_cont6982: ;
i_6981++;
}
}
return Lit(ref _sh[185], _ln[185], secs_6946, amax_6944, ((V)(nx_6941)), ny_6942);
return default;
}, 2, "", true);
mk_40 = Fn((V _arrowThis7003, int _argc6994, V tag_7000, V at_7001, V par_7002, V _a6999, V[] _rest6995) => {
MC[] _mc7006 = _mc;
IC[] _ic7005 = _ic;
V e_7004 = default;
e_7004 = InvokeC(GV("document", ref _ic7005[3488]), "createElementNS", ref _mc7006[798], NS_10, tag_7000);
{
foreach (V _k7007 in ForInKeys(at_7001)) {
V k_7008 = default;
k_7008 = _k7007;
InvokeC(e_7004, "setAttribute", ref _mc7006[799], k_7008, GetK(at_7001, k_7008));
}
}
if (Truthy(par_7002)) {
InvokeC(par_7002, "appendChild", ref _mc7006[800], e_7004);
}
return e_7004;
return default;
}, 3, "", true);
star4_41 = Fn((V _arrowThis7018, int _argc7009, V x_7015, V y_7016, V r_7017, V _a7014, V[] _rest7010) => {
return ((V)(JsStrBuf.Begin().S("M").N(H408(ToNum(x_7015))).S(" ").N(H408((ToNum(y_7016) - ToNum(r_7017)))).S(" Q").N(H408(ToNum(x_7015))).S(" ").N(H408(ToNum(y_7016))).S(" ").N(H408(ToNum(Add(x_7015, r_7017)))).S(" ").N(H408(ToNum(y_7016))).S(" Q").N(H408(ToNum(x_7015))).S(" ").N(H408(ToNum(y_7016))).S(" ").N(H408(ToNum(x_7015))).S(" ").N(H408(ToNum(Add(y_7016, r_7017)))).S(" Q").N(H408(ToNum(x_7015))).S(" ").N(H408(ToNum(y_7016))).S(" ").N(H408((ToNum(x_7015) - ToNum(r_7017)))).S(" ").N(H408(ToNum(y_7016))).S(" Q").N(H408(ToNum(x_7015))).S(" ").N(H408(ToNum(y_7016))).S(" ").N(H408(ToNum(x_7015))).S(" ").N(H408((ToNum(y_7016) - ToNum(r_7017)))).S("Z").End()));
}, 3, "", true);
DEFS_42 = Lit(ref _sh[192], _ln[192], Lit(ref _sh[191], _ln[191], ((V)(95.5)), ((V)(17D)), Arr(((V)(50D)), ((V)(46D)), ((V)(29D))), Arr(((V)(50D)), ((V)(73D))), Lit(ref _sh[186], _ln[186], ((V)("#e59a58")), ((V)("#ffb8c6")), ((V)("#ffb3c1")), ((V)("#fff1e2")), ((V)("#e8798f")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("#a86a3a")), ((V)("#e08e48")), ((V)("#f0aa6a")), Arr(((V)("#ffe4c0")), ((V)("#f8b77a")), ((V)("#d98a4a")))), Arr(((V)(50D)), ((V)(78D)), ((V)(22D)), ((V)(13D))), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Lit(ref _sh[187], _ln[187], ((V)((-1D))), Arr(((V)(34D)), ((V)(30D))), Arr(((V)(26D)), ((V)(9D))), ((V)("M22 36 Q20 8 30 10 Q38 14 46 24 Z")), ((V)("M28 28 Q28 16 32 16 Q36 18 40 24 Z"))), Lit(ref _sh[188], _ln[188], ((V)(1D)), Arr(((V)(66D)), ((V)(30D))), Arr(((V)(74D)), ((V)(9D))), ((V)("M78 36 Q80 8 70 10 Q62 14 54 24 Z")), ((V)("M72 28 Q72 16 68 16 Q64 18 60 24 Z")))), Arr(Lit(ref _sh[189], _ln[189], ((V)((-1D))), Arr(((V)(30.6)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)(20D))), Arr(((V)(33.2)), ((V)(68.6)))), Lit(ref _sh[190], _ln[190], ((V)(1D)), Arr(((V)(69.4)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)((-20D)))), Arr(((V)(66.8)), ((V)(68.6))))), Arr(Arr(((V)(52D)), ((V)(86D))), Arr(((V)(74D)), ((V)(92D))), Arr(((V)(92D)), ((V)(82D))), Arr(((V)(88D)), ((V)(66D)))), Arr(Arr(((V)(38D)), ((V)(47D))), Arr(((V)(62D)), ((V)(47D)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(81D)), ((V)((-18D)))), Arr(((V)(51D)), ((V)(90D)), ((V)((-35D)))), Arr(((V)(80D)), ((V)(94D)), ((V)((-36D)))), Arr(((V)(90D)), ((V)(71D)), ((V)((-26D))))), ((V)(4.6)), (true ? V.True : V.False), ((V)(13D)), ((V)((-20D))), (true ? V.True : V.False), (true ? V.True : V.False), ((V)(4D)), Arr(((V)("M36 55 Q27 52.5 18 52")), ((V)("M36 58 Q27 58.5 18 60")), ((V)("M64 55 Q73 52.5 82 52")), ((V)("M64 58 Q73 58.5 82 60"))), ((V)("M44 18 L45 24 M56 18 L55 24")), ((V)("M43 21 L44 28 M50 19 L50 27 M57 21 L56 28"))));
SetC(DEFS_42, "biscuit", NewObj(33).Put("G", ((V)(95.5))).Put("top", ((V)(16D))).Put("head", Arr(((V)(50D)), ((V)(44D)), ((V)(28D)))).Put("neck", Arr(((V)(50D)), ((V)(71D)))).Put("c", Lit(ref _sh[193], _ln[193], ((V)("#e8a45a")), ((V)("#e2a056")), ((V)("#7a4a2a")), ((V)("#c98a50")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#efae62")), Arr(((V)("#ffe2b8")), ((V)("#f2b56c")), ((V)("#d48a3e"))), Arr(((V)("#c98a50")), ((V)("#a8693a")), ((V)("#7c4724"))), ((V)("#ffe2b8")))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("#fff3e0")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[194], _ln[194], ((V)((-1D))), (true ? V.True : V.False), Arr(((V)(19D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)(14D))), Arr(((V)(27D)), ((V)(30D))), Arr(((V)(15D)), ((V)(58D))), ((V)("M28 26 Q14 22 10 36 Q8 52 18 60 Q24 62 26 54 Q26 40 32 32Z"))), Lit(ref _sh[195], _ln[195], ((V)(1D)), (true ? V.True : V.False), Arr(((V)(81D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)((-14D)))), Arr(((V)(73D)), ((V)(30D))), Arr(((V)(85D)), ((V)(58D))), ((V)("M72 26 Q86 22 90 36 Q92 52 82 60 Q76 62 74 54 Q74 40 68 32Z"))))).Put("arms", Arr(Lit(ref _sh[196], _ln[196], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[197], _ln[197], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("tailW", ((V)(6D))).Put("tailRoot", Arr(Arr(((V)(62D)), ((V)(86D))), Arr(((V)(67D)), ((V)(83D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51D)), ((V)(79D)), ((V)((-31D)))), Arr(((V)(60D)), ((V)(74D)), ((V)((-34D)))), Arr(((V)(71D)), ((V)(62D)), ((V)((-27D)))))).Put("tailWag", ((V)(1.7))).Put("tailK", ((V)(8D))).Put("tailTaper", Arr(((V)(0.86)), ((V)(0.36)))).Put("tailShade", ((V)("#c9873f"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("faceExtra", Arr(Lit(ref _sh[198], _ln[198], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[199], _ln[199], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)("M44 22 Q50 18 56 22"))).Put("collar", Lit(ref _sh[201], _ln[201], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#ff6f86")), Lit(ref _sh[200], _ln[200], ((V)(64D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#c8445d")), ((V)("#ff9cb0"))))).Put("tag", Lit(ref _sh[202], _ln[202], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#ffd84a")))).V, ref _ic6385[3489]);
SetC(DEFS_42, "waffles", NewObj(34).Put("G", ((V)(95.5))).Put("top", ((V)(15D))).Put("head", Arr(((V)(50D)), ((V)(46D)), ((V)(30D)), ((V)(26.5)))).Put("neck", Arr(((V)(50D)), ((V)(72D)))).Put("c", Lit(ref _sh[203], _ln[203], ((V)("#e8953e")), ((V)("#e0903c")), ((V)("#fff1de")), ((V)("#ffd29a")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#eda052")), Arr(((V)("#ffd29a")), ((V)("#e8953e")), ((V)("#b86424"))), ((V)("#ffd29a")))).Put("grads", Lit(ref _sh[204], _ln[204], Arr(Arr(((V)("0")), ((V)("#fffaf2"))), Arr(((V)("0.6")), ((V)("#fff1de"))), Arr(((V)("1")), ((V)("#f0d9b8")))))).Put("headD", ((V)("M50 20 Q57.38 14.9 61.86 21.98 Q71 19.63 71.92 27.62 Q81.44 28.38 78.64 36.05 Q87.08 39.81 81 46 Q87.08 52.19 78.64 55.95 Q81.44 63.62 71.92 64.38 Q71 72.37 61.86 70.02 Q57.38 77.1 50 72 Q42.62 77.1 38.14 70.02 Q29 72.37 28.08 64.38 Q18.56 63.62 21.36 55.95 Q12.92 52.19 19 46 Q12.92 39.81 21.36 36.05 Q18.56 28.38 28.08 27.62 Q29 19.63 38.14 21.98 Q42.62 14.9 50 20Z"))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("url(#wcr)")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[205], _ln[205], ((V)((-1D))), Arr(((V)(33D)), ((V)(34D))), Arr(((V)(28D)), ((V)(7D))), ((V)("M24 40 Q18 14 28 6 Q40 14 42 34Z"))), Lit(ref _sh[206], _ln[206], ((V)(1D)), Arr(((V)(67D)), ((V)(34D))), Arr(((V)(72D)), ((V)(7D))), ((V)("M76 40 Q82 14 72 6 Q60 14 58 34Z"))))).Put("arms", Arr(Lit(ref _sh[207], _ln[207], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[208], _ln[208], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(50D)), ((V)(79D)), ((V)((-22.5)))), Arr(((V)(51D)), ((V)(77D)), ((V)((-25.5)))), Arr(((V)(52.5)), ((V)(74D)), ((V)((-26.5)))))).Put("tailWag", ((V)(1.9))).Put("tailK", ((V)(8.5))).Put("tailTaper", Arr(((V)(0.92)), ((V)(0.78)))).Put("tailShade", ((V)("#b86424"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("tufts", Arr(Lit(ref _sh[209], _ln[209], Arr(((V)(26D)), ((V)(58D))), ((V)("M26 49 Q29.06 46.57 30.5 50.21 Q34.37 49.63 33.79 53.5 Q37.43 54.94 35 58 Q37.43 61.06 33.79 62.5 Q34.37 66.37 30.5 65.79 Q29.06 69.43 26 67 Q22.94 69.43 21.5 65.79 Q17.63 66.37 18.21 62.5 Q14.57 61.06 17 58 Q14.57 54.94 18.21 53.5 Q17.63 49.63 21.5 50.21 Q22.94 46.57 26 49Z"))), Lit(ref _sh[210], _ln[210], Arr(((V)(74D)), ((V)(58D))), ((V)("M74 49 Q77.06 46.57 78.5 50.21 Q82.37 49.63 81.79 53.5 Q85.43 54.94 83 58 Q85.43 61.06 81.79 62.5 Q82.37 66.37 78.5 65.79 Q77.06 69.43 74 67 Q70.94 69.43 69.5 65.79 Q65.63 66.37 66.21 62.5 Q62.57 61.06 65 58 Q62.57 54.94 66.21 53.5 Q65.63 49.63 69.5 50.21 Q70.94 46.57 74 49Z"))))).Put("faceExtra", Arr(Lit(ref _sh[211], _ln[211], ((V)("M50 30 Q54.77 28.38 57 30.8 Q63.02 30.42 62.12 33 Q67.79 33.96 64 36 Q67.79 38.04 62.12 39 Q63.02 41.58 57 41.2 Q54.77 43.62 50 42 Q45.23 43.62 43 41.2 Q36.98 41.58 37.88 39 Q32.21 38.04 36 36 Q32.21 33.96 37.88 33 Q36.98 30.42 43 30.8 Q45.23 28.38 50 30Z")), ((V)("url(#wcr)")), ((V)(0.85))), Lit(ref _sh[212], _ln[212], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[213], _ln[213], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))), Lit(ref _sh[214], _ln[214], ((V)("M47.5 61 Q50 67 52.5 61Z")), ((V)("#ff7f96"))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)(""))).Put("collar", Lit(ref _sh[216], _ln[216], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#b86424")), Lit(ref _sh[215], _ln[215], ((V)(66D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#7e3f12")), ((V)("#d9894a")), ((V)("#f2c48c"))))).Put("tag", Lit(ref _sh[217], _ln[217], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#fff8ee")), Arr(((V)("#ffffff")), ((V)("#efece6")), ((V)("#b3ada2")), ((V)("#8a8478"))))).V, ref _ic6385[3490]);
SetC(DEFS_42, "truffle", Lit(ref _sh[227], _ln[227], ((V)(95.5)), ((V)(21D)), Arr(((V)(50D)), ((V)(47D)), ((V)(30D)), ((V)(26D))), Arr(((V)(50D)), ((V)(72D))), Lit(ref _sh[218], _ln[218], ((V)("#f095ad")), ((V)("#f4a3b8")), ((V)("#d9718f")), ((V)("#f59ab2")), ((V)("#ff9fb6")), ((V)("#b8506e")), ((V)("#ff7f9a")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#ffb3c6")), Arr(((V)("#ffe6ec")), ((V)("#ffb8c8")), ((V)("#ee8aa6")))), Lit(ref _sh[219], _ln[219], Arr(Arr(((V)("0")), ((V)("#fff6f8"))), Arr(((V)("0.6")), ((V)("#ffe2ea"))), Arr(((V)("1")), ((V)("#f7c3d1"))))), Arr(((V)(50D)), ((V)(77D)), ((V)(23D)), ((V)(15.5))), Arr(((V)(50D)), ((V)(80D)), ((V)(14D)), ((V)(10D)), ((V)("url(#pcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Arr(((V)(0D)), ((V)(3.2)), ((V)(5.6)), ((V)(1.6)))), Arr(Lit(ref _sh[220], _ln[220], ((V)((-1D))), Arr(((V)(32D)), ((V)(30D))), Arr(((V)(27D)), ((V)(13.5))), ((V)("M25 33 Q16 16 28 13 Q38 16 39 27 Z")), ((V)("M27 28 Q22 18 29 17 Q35 19 35 26 Z"))), Lit(ref _sh[221], _ln[221], ((V)(1D)), Arr(((V)(68D)), ((V)(30D))), Arr(((V)(73D)), ((V)(13.5))), ((V)("M75 33 Q84 16 72 13 Q62 16 61 27 Z")), ((V)("M73 28 Q78 18 71 17 Q65 19 65 26 Z")))), Arr(Lit(ref _sh[222], _ln[222], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[223], _ln[223], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3))))), Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D)))), Arr(Arr(((V)(37D)), ((V)(43.5))), Arr(((V)(63D)), ((V)(43.5)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51.5)), ((V)(79D)), ((V)((-24D)))), Arr(((V)(58D)), ((V)(77D)), ((V)((-28D)))), Arr(((V)(66D)), ((V)(76D)), ((V)((-27D)))), Arr(((V)(73D)), ((V)(75D)), ((V)((-24D)))), Arr(((V)(78D)), ((V)(72D)), ((V)((-21D)))), Arr(((V)(79.5)), ((V)(68.5)), ((V)((-19.5)))), Arr(((V)(77D)), ((V)(66.5)), ((V)((-19.5)))), Arr(((V)(74.5)), ((V)(68D)), ((V)((-20.5)))), Arr(((V)(75.5)), ((V)(71D)), ((V)((-21.5)))), Arr(((V)(78D)), ((V)(71.5)), ((V)((-21D))))), ((V)(1.3)), ((V)(2.1)), Arr(((V)(1D)), ((V)(0.78))), ((V)("#d9718f")), Arr(((V)(50D)), ((V)(56D)), ((V)(10D)), ((V)(7D))), V.Null, Arr(((V)(50D)), ((V)(64.6)), ((V)(4.6))), Arr(Arr(((V)(27D)), ((V)(54D))), Arr(((V)(73D)), ((V)(54D)))), Arr(Lit(ref _sh[224], _ln[224], ((V)("M44.60 56.00 C44.60 54.62 45.36 53.50 46.30 53.50 C47.24 53.50 48.00 54.62 48.00 56.00 C48.00 57.38 47.24 58.50 46.30 58.50 C45.36 58.50 44.60 57.38 44.60 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[225], _ln[225], ((V)("M52.00 56.00 C52.00 54.62 52.76 53.50 53.70 53.50 C54.64 53.50 55.40 54.62 55.40 56.00 C55.40 57.38 54.64 58.50 53.70 58.50 C52.76 58.50 52.00 57.38 52.00 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[226], _ln[226], ((V)("M44.50 52.60 C44.50 51.99 45.84 51.50 47.50 51.50 C49.16 51.50 50.50 51.99 50.50 52.60 C50.50 53.21 49.16 53.70 47.50 53.70 C45.84 53.70 44.50 53.21 44.50 52.60Z")), ((V)("#ffffff")), ((V)(0.45)))), Arr(), ((V)("")), ((V)(""))), ref _ic6385[3491]);
SetC(DEFS_42, "ribbit", Lit(ref _sh[240], _ln[240], ((V)(95.5)), ((V)(19D)), Arr(((V)(50D)), ((V)(46D)), ((V)(34D)), ((V)(27D))), Arr(((V)(50D)), ((V)(70D))), Lit(ref _sh[228], _ln[228], ((V)("#b9e88e")), ((V)("#9fdb66")), ((V)("#fff2b8")), ((V)("#3f7a26")), ((V)("#ff4f86")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#9fdb66")), Arr(((V)("#ecffc6")), ((V)("#9fdb66")), ((V)("#5fa63a")))), Lit(ref _sh[229], _ln[229], Arr(Arr(((V)("0")), ((V)("#fffbe2"))), Arr(((V)("0.6")), ((V)("#fff2b8"))), Arr(((V)("1")), ((V)("#f2dc8c"))))), Arr(((V)(50D)), ((V)(78D)), ((V)(23D)), ((V)(15D))), Arr(((V)(50D)), ((V)(81D)), ((V)(15D)), ((V)(10D)), ((V)("url(#fcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(34D)), ((V)(90D))), Arr(((V)(66D)), ((V)(90D)))), Arr(((V)(10.5)), ((V)(5D)), ((V)(8D))), Arr(Arr(((V)((-5D))), ((V)(3.2)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(0D)), ((V)(4D)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(5D)), ((V)(3.2)), ((V)(2.3)), ((V)(2.1)))), Arr(Lit(ref _sh[230], _ln[230], Arr(((V)(33D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M21.00 31.00 C21.00 24.37 26.37 19.00 33.00 19.00 C39.63 19.00 45.00 24.37 45.00 31.00 C45.00 37.63 39.63 43.00 33.00 43.00 C26.37 43.00 21.00 37.63 21.00 31.00Z")), ((V)("url(#g)"))), Lit(ref _sh[231], _ln[231], Arr(((V)(67D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M55.00 31.00 C55.00 24.37 60.37 19.00 67.00 19.00 C73.63 19.00 79.00 24.37 79.00 31.00 C79.00 37.63 73.63 43.00 67.00 43.00 C60.37 43.00 55.00 37.63 55.00 31.00Z")), ((V)("url(#g)")))), (true ? V.True : V.False), Arr(), Arr(Lit(ref _sh[232], _ln[232], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)(15D))), Arr(((V)(33.1)), ((V)(69.5)))), Lit(ref _sh[233], _ln[233], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(66.9)), ((V)(69.5))))), Arr(Arr(((V)(33.5)), ((V)(32D))), Arr(((V)(66.5)), ((V)(32D)))), ((V)(5.6)), V.Null, V.Null, Arr(((V)(50D)), ((V)(52.4)), ((V)(3.8))), Arr(Arr(((V)(26D)), ((V)(56D))), Arr(((V)(74D)), ((V)(56D)))), Arr(Lit(ref _sh[234], _ln[234], ((V)("M41.80 37.00 C41.80 35.78 42.78 34.80 44.00 34.80 C45.22 34.80 46.20 35.78 46.20 37.00 C46.20 38.22 45.22 39.20 44.00 39.20 C42.78 39.20 41.80 38.22 41.80 37.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[235], _ln[235], ((V)("M55.40 38.50 C55.40 37.62 56.12 36.90 57.00 36.90 C57.88 36.90 58.60 37.62 58.60 38.50 C58.60 39.38 57.88 40.10 57.00 40.10 C56.12 40.10 55.40 39.38 55.40 38.50Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[236], _ln[236], ((V)("M21.20 48.00 C21.20 47.01 22.01 46.20 23.00 46.20 C23.99 46.20 24.80 47.01 24.80 48.00 C24.80 48.99 23.99 49.80 23.00 49.80 C22.01 49.80 21.20 48.99 21.20 48.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[237], _ln[237], ((V)("M75.00 47.00 C75.00 45.90 75.90 45.00 77.00 45.00 C78.10 45.00 79.00 45.90 79.00 47.00 C79.00 48.10 78.10 49.00 77.00 49.00 C75.90 49.00 75.00 48.10 75.00 47.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[238], _ln[238], ((V)("M45.60 47.00 C45.60 46.50 46.00 46.10 46.50 46.10 C47.00 46.10 47.40 46.50 47.40 47.00 C47.40 47.50 47.00 47.90 46.50 47.90 C46.00 47.90 45.60 47.50 45.60 47.00Z")), ((V)("#3f7a26"))), Lit(ref _sh[239], _ln[239], ((V)("M52.60 47.00 C52.60 46.50 53.00 46.10 53.50 46.10 C54.00 46.10 54.40 46.50 54.40 47.00 C54.40 47.50 54.00 47.90 53.50 47.90 C53.00 47.90 52.60 47.50 52.60 47.00Z")), ((V)("#3f7a26")))), Arr(), ((V)("")), ((V)(""))), ref _ic6385[3492]);
REST_43 = NewObj(53).Put("sblur", ((V)(0D))).Put("x", ((V)(0D))).Put("lift", ((V)(0D))).Put("tilt", ((V)(0D))).Put("sq", ((V)(0D))).Put("lean", ((V)(0D))).Put("bend", ((V)(0D))).Put("spin", ((V)(0D))).Put("turn", ((V)(0D))).Put("hyaw", ((V)(0D))).Put("twist", ((V)(0D))).Put("pitch", ((V)(0D))).Put("htilt", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("earL", ((V)(0D))).Put("earR", ((V)(0D))).Put("wag", ((V)(0D))).Put("curl", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).Put("close", ((V)(0D))).Put("sl", ((V)(0D))).Put("winkL", ((V)(0D))).Put("winkR", ((V)(0D))).Put("hap", ((V)(0D))).Put("wide", ((V)(0D))).Put("smile", ((V)(0D))).Put("open", ((V)(0D))).Put("mw", ((V)(1D))).Put("frown", ((V)(0D))).Put("blush", ((V)(0D))).Put("hLx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hLz", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hRy", ((V)(0D))).Put("hRz", ((V)(0D))).Put("puff", ((V)(0D))).Put("tongue", ((V)(0D))).Put("sqz", ((V)(0D))).Put("cross", ((V)(0D))).Put("teary", ((V)(0D))).Put("red", ((V)(0D))).Put("green", ((V)(0D))).Put("sit", ((V)(0D))).Put("bristle", ((V)(0D))).Put("dbb", ((V)(0D))).Put("dbh", ((V)(0D))).Put("dbs", ((V)(0D))).Put("wsk", ((V)(0D))).V;
AR_44 = Fn((V _arrowThis7026, int _argc7019, V K_7025, V _a7022, V _a7023, V _a7024, V[] _rest7020) => {
return Lit(ref _sh[241], _ln[241], K_7025, K_7025);
}, 1, "", true);
ER_45 = Fn((V _arrowThis7034, int _argc7027, V K_7033, V _a7030, V _a7031, V _a7032, V[] _rest7028) => {
return Lit(ref _sh[242], _ln[242], K_7033, K_7033);
}, 1, "", true);
STATES_46 = Lit(ref _sh[253], _ln[253], Lit(ref _sh[244], _ln[244], ((V)(8400D)), (true ? V.True : V.False), Lit(ref _sh[243], _ln[243], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(4200D)), ((V)(0.012)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(0.9)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.9))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(1.4)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-1.4))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(9D)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-9D))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(5200D)), ((V)(0D))), Arr(((V)(5280D)), ((V)((-9D))), ((V)("o"))), Arr(((V)(5420D)), ((V)(4D)), ((V)("io"))), Arr(((V)(5600D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[246], _ln[246], ((V)(6590D)), ((V)(0.4)), ((V)(0D)), ((V)(1D)), Arr(Arr(((V)(1080D)), ((V)("blink"))), Arr(((V)(3740D)), ((V)("blink"))), Arr(((V)(5350D)), ((V)("blink")))), Lit(ref _sh[245], _ln[245], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)((-0.85))), ((V)("o"))), Arr(((V)(420D)), ((V)((-0.85))), ((V)("l"))), Arr(((V)(580D)), ((V)(0.85)), ((V)("o"))), Arr(((V)(880D)), ((V)(0.85)), ((V)("l"))), Arr(((V)(1080D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1780D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1940D)), ((V)((-0.8))), ((V)("o"))), Arr(((V)(2240D)), ((V)((-0.8))), ((V)("l"))), Arr(((V)(3740D)), ((V)(0.8)), ((V)("io"))), Arr(((V)(3990D)), ((V)(0.8)), ((V)("l"))), Arr(((V)(4190D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1780D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1940D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(2240D)), ((V)((-0.6))), ((V)("l"))), Arr(((V)(3740D)), ((V)((-0.55))), ((V)("io"))), Arr(((V)(3990D)), ((V)((-0.55))), ((V)("l"))), Arr(((V)(4190D)), ((V)(0.8)), ((V)("io"))), Arr(((V)(4890D)), ((V)(0.8)), ((V)("l"))), Arr(((V)(5090D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)(9D)), ((V)("io"))), Arr(((V)(1880D)), ((V)(9D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5350D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(5850D)), ((V)((-8D))), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(1880D)), ((V)((-6D))), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4050D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4500D)), ((V)(3D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(3D)), ((V)("l"))), Arr(((V)(5350D)), ((V)(4D)), ((V)("io"))), Arr(((V)(5850D)), ((V)(4D)), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)(4D)), ((V)("io"))), Arr(((V)(1880D)), ((V)(4D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4050D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4500D)), ((V)(3D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(3D)), ((V)("l"))), Arr(((V)(5350D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(5850D)), ((V)((-6D))), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1880D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2300D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(3050D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3800D)), ((V)(0.5)), ((V)("o"))), Arr(((V)(4050D)), ((V)(0.5)), ((V)("l"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1880D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0.06)), ((V)("io"))), Arr(((V)(3050D)), ((V)(0.12)), ((V)("i"))), Arr(((V)(3800D)), ((V)(0.06)), ((V)("o"))), Arr(((V)(4050D)), ((V)(0.06)), ((V)("l"))), Arr(((V)(4500D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(4950D)), ((V)((-0.2))), ((V)("l"))), Arr(((V)(5350D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(4950D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5350D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0.6)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-0.22))), ((V)("io"))), Arr(((V)(4000D)), ((V)(0.22)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(4000D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)(10D)), ((V)("io"))), Arr(((V)(4000D)), ((V)((-10D))), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1150D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1550D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(1950D)), ((V)(1.5)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-3.3))), ((V)("io"))), Arr(((V)(4000D)), ((V)(3.3)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(5000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5450D)), ((V)((-1.5))), ((V)("io"))), Arr(((V)(5950D)), ((V)((-1.5))), ((V)("l"))), Arr(((V)(6350D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2560D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(4060D)), ((V)(2D)), ((V)("io"))), Arr(((V)(4660D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2560D)), ((V)(2D)), ((V)("io"))), Arr(((V)(4060D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(4660D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2060D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(4000D)), ((V)(6D)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2060D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)(6D)), ((V)("io"))), Arr(((V)(4000D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(4100D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4550D)), ((V)(0.025)), ((V)("io"))), Arr(((V)(5000D)), ((V)(0.025)), ((V)("l"))), Arr(((V)(5400D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[247], _ln[247], ((V)(5400D)), ((V)(1800D)), NewObj(8).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)((-0.05))), ((V)("o"))), Arr(((V)(480D)), ((V)(0.38)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.4)), ((V)("l"))), Arr(((V)(1030D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(1180D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(1340D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(1520D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.85)), ((V)("o"))), Arr(((V)(920D)), ((V)(0.85))), Arr(((V)(1040D)), ((V)(0D)), ((V)("o"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(1D)), ((V)("o"))), Arr(((V)(1500D)), ((V)(1D))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0.45)), ((V)("o"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(980D)), ((V)(0D))), Arr(((V)(1110D)), ((V)(3.5)), ((V)("o"))), Arr(((V)(1240D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(18D)), ((V)("io"))), Arr(((V)(900D)), ((V)(20D))), Arr(((V)(1050D)), ((V)((-4D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(12D)), ((V)("io"))), Arr(((V)(900D)), ((V)(14D))), Arr(((V)(1050D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(1000D)), ((V)(0.6))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[248], _ln[248], ((V)(5400D)), Arr(Arr(((V)(1750D)), ((V)("blink"))), Arr(((V)(4450D)), ((V)("blink")))), NewObj(7).Put("spin", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-25D))), ((V)("io"))), Arr(((V)(1450D)), ((V)(375D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(360D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(360D))), Arr(((V)(3200D)), ((V)(335D)), ((V)("io"))), Arr(((V)(4150D)), ((V)(735D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(720D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(900D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3600D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(700D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(1250D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(1600D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(3400D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(3950D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(4300D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(550D)), ((V)(0D))), Arr(((V)(850D)), ((V)(4D)), ((V)("o"))), Arr(((V)(1200D)), ((V)(4D))), Arr(((V)(1450D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3250D)), ((V)(0D))), Arr(((V)(3550D)), ((V)(4D)), ((V)("o"))), Arr(((V)(3900D)), ((V)(4D))), Arr(((V)(4150D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(750D)), ((V)(35D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(35D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(3450D)), ((V)(35D)), ((V)("o"))), Arr(((V)(4000D)), ((V)(35D))), Arr(((V)(4200D)), ((V)(0D)), ((V)("io")))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(1700D)), ((V)(0.7))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(4400D)), ((V)(0.7))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(1D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(1D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(1D))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[249], _ln[249], ((V)(5700D)), ((V)(1900D)), NewObj(7).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0.24)), ((V)("io"))), Arr(((V)(410D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(640D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(780D)), ((V)((-0.12))), ((V)("i"))), Arr(((V)(820D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(960D)), ((V)((-0.07))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.035)), ((V)("io"))), Arr(((V)(1260D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)(0D))), Arr(((V)(620D)), ((V)(18D)), ((V)("o"))), Arr(((V)(820D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(460D)), ((V)(38D)), ((V)("o"))), Arr(((V)(700D)), ((V)(26D)), ((V)("io"))), Arr(((V)(830D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(450D)), ((V)(10D)), ((V)("o"))), Arr(((V)(650D)), ((V)(2D)), ((V)("io"))), Arr(((V)(830D)), ((V)(12D)), ((V)("o"))), Arr(((V)(1000D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io")))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(450D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(850D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(500D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(820D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(430D)), ((V)(0D)), ((V)("io"))), Arr(((V)(800D)), ((V)(0D))), Arr(((V)(840D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[250], _ln[250], ((V)(7200D)), ((V)(2400D)), NewObj(10).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(270D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(600D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(640D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(760D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(860D)), ((V)(0.18)), ((V)("io"))), Arr(((V)(930D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(1140D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(1260D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(1300D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(1440D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)(13D)), ((V)("o"))), Arr(((V)(640D)), ((V)(0D)), ((V)("i"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(13D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("i"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-7D))), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(7D)), ((V)("io"))), Arr(((V)(1360D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(720D)), ((V)(4D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(3D)), ((V)("io"))), Arr(((V)(1380D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(330D)), ((V)(48D)), ((V)("o"))), Arr(((V)(640D)), ((V)(40D))), Arr(((V)(700D)), ((V)(24D)), ((V)("io"))), Arr(((V)(860D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(990D)), ((V)(48D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(40D))), Arr(((V)(1400D)), ((V)(24D)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io")))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(16D)), ((V)("io"))), Arr(((V)(600D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(900D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(1500D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1800D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(2100D)), ((V)(10D)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.5))))).Put("ly", Arr(Arr(((V)(0D)), ((V)((-0.3)))))).V), Lit(ref _sh[251], _ln[251], ((V)(5200D)), Arr(Arr(((V)(2400D)), ((V)("blink2")))), NewObj(14).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0.16)), ((V)("o"))), Arr(((V)(380D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(700D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(900D)), ((V)(0.12)), ((V)("o"))), Arr(((V)(1050D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)(0.1)), ((V)("o"))), Arr(((V)(3900D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(4200D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(4350D)), ((V)(0.08)), ((V)("o"))), Arr(((V)(4550D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(560D)), ((V)(9D)), ((V)("o"))), Arr(((V)(880D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3820D)), ((V)(0D))), Arr(((V)(4020D)), ((V)(6D)), ((V)("o"))), Arr(((V)(4300D)), ((V)(0D)), ((V)("i"))))).Put("x", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(880D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(2500D)), ((V)((-7D)))), Arr(((V)(3300D)), ((V)(0D)), ((V)("io"))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-5D))), ((V)("o"))), Arr(((V)(880D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1100D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(900D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io"))))).Put("wide", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(340D)), ((V)(1D)), ((V)("o"))), Arr(((V)(2300D)), ((V)(1D))), Arr(((V)(2700D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.3))), Arr(((V)(3800D)), ((V)(1D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(1D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.7)), ((V)("o"))), Arr(((V)(1900D)), ((V)(0.65))), Arr(((V)(2300D)), ((V)(0.15)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.1))), Arr(((V)(3800D)), ((V)(0.65)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.55))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(280D)), ((V)(1D))), Arr(((V)(360D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(2300D)), ((V)(0.6))), Arr(((V)(2700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(1D))), Arr(((V)(3800D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.6))), Arr(((V)(4900D)), ((V)(1D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)(34D)), ((V)("o"))), Arr(((V)(1900D)), ((V)(30D))), Arr(((V)(2400D)), ((V)(8D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(8D))), Arr(((V)(3800D)), ((V)(34D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(30D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-12D))), ((V)("o"))), Arr(((V)(1700D)), ((V)((-10D)))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)((-10D))), ((V)("o"))), Arr(((V)(4500D)), ((V)((-8D)))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Put("lx", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2500D)), ((V)(0D))), Arr(((V)(2650D)), ((V)((-0.9))), ((V)("o"))), Arr(((V)(3000D)), ((V)((-0.9)))), Arr(((V)(3150D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(3550D)), ((V)(0.9))), Arr(((V)(3700D)), ((V)(0D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2550D)), ((V)(0D))), Arr(((V)(2900D)), ((V)((-0.35))), ((V)("io"))), Arr(((V)(3100D)), ((V)((-0.35)))), Arr(((V)(3450D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(3600D)), ((V)(0.35))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.25)), ((V)("o"))), Arr(((V)(1500D)), ((V)(0.2))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(2000D)), ((V)(0.6))), Arr(((V)(2600D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[252], _ln[252], ((V)(9000D)), (true ? V.True : V.False), Arr(Arr(((V)(8550D)), ((V)("blink2")))), NewObj(10).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.9))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(1D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(1100D)), ((V)((-0.08)))), Arr(((V)(1500D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(2800D)), ((V)(0.05))), Arr(((V)(4100D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(5400D)), ((V)(0.03)), ((V)("s"))), Arr(((V)(6700D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(8000D)), ((V)(0.05)), ((V)("s"))), Arr(((V)(8250D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(8500D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(8800D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(36D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(36D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io")))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(2300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(2800D)), ((V)(1D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(1D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("o"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.4))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2800D)), ((V)((-0.4))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.4)))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(7D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(7D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(8D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(8D))), Arr(((V)(8300D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io")))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(8200D)), ((V)(0.3))), Arr(((V)(8400D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3400D)), ((V)((-0.3))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.3)))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io"))))).V));
RELEASE_47 = Lit(ref _sh[254], _ln[254], ((V)(1000D)), NewObj(5).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(3D)), ((V)("o"))), Arr(((V)(270D)), ((V)(0D)), ((V)("i"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(700D)), ((V)(0.8))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(300D)), ((V)(6D)), ((V)("io"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io")))))).V);
POKE_48 = Fn((V _arrowThis7042, int _argc7035, V s_7041, V _a7038, V _a7039, V _a7040, V[] _rest7036) => {
return Lit(ref _sh[256], _ln[256], ((V)(1100D)), Lit(ref _sh[255], _ln[255], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)((4D * ToNum(s_7041)))), ((V)("o"))), Arr(((V)(300D)), ((V)(((-1.6) * ToNum(s_7041)))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(40D)), ((V)(1D)), ((V)("o"))), Arr(((V)(170D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(850D)), ((V)(0.3))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)(0.06)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(380D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(580D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(680D)), ((V)((-0.01))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))))));
}, 1, "", true);
HYAW_49 = New(GV("Set", ref _ic6385[3493]), Arr());
SOFT_50 = New(GV("Set", ref _ic6385[3494]), Arr(((V)("mittens")), ((V)("biscuit")), ((V)("prickle")), ((V)("nibbles")), ((V)("quill")), ((V)("poppy")), ((V)("duchess")), ((V)("mamapaws")), ((V)("waffles")), ((V)("truffle")), ((V)("ribbit"))));
DENT_52 = Lit(ref _sh[258], _ln[258], ((V)(600D)), Lit(ref _sh[257], _ln[257], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(50D)), ((V)(0.05)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(360D)), ((V)(0D)), ((V)("io"))))));
PRE_57 = Lit(ref _sh[282], _ln[282], Lit(ref _sh[259], _ln[259], ((V)(3D)), ((V)(9D)), ((V)((-6D))), ((V)(90D)), ((V)(650D)), Arr(((V)(0.5)), ((V)(0.9))), Arr(((V)("#d9a35a")), ((V)("#b77a3a")), ((V)("#f0c890"))), ((V)("dot"))), Lit(ref _sh[260], _ln[260], ((V)(5D)), ((V)(20D)), ((V)((-16D))), ((V)(80D)), ((V)(750D)), Arr(((V)(0.7)), ((V)(1.2))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[261], _ln[261], ((V)(8D)), ((V)(28D)), ((V)((-28D))), ((V)(95D)), ((V)(820D)), Arr(((V)(0.8)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[262], _ln[262], ((V)(1D)), ((V)(0.6)), ((V)(3D)), ((V)(16D)), ((V)(1150D)), Arr(((V)(1D)), ((V)(1.2))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[263], _ln[263], ((V)(2D)), ((V)(5D)), ((V)(24D)), ((V)((-15D))), ((V)(75D)), ((V)(760D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop")), ((V)(1D))), Lit(ref _sh[264], _ln[264], ((V)(2D)), ((V)(7D)), ((V)((-9D))), ((V)((-3D))), ((V)(1700D)), Arr(((V)(1.2)), ((V)(2.6))), ((V)("bubble"))), Lit(ref _sh[265], _ln[265], ((V)(1D)), ((V)(3D)), ((V)(7D)), ((V)((-6D))), ((V)((-1.5))), ((V)(2600D)), Arr(((V)(3.6)), ((V)(4.6))), ((V)("bubble")), ((V)(1D))), Lit(ref _sh[266], _ln[266], ((V)(4D)), ((V)(16D)), ((V)((-6D))), ((V)(0D)), ((V)(700D)), Arr(((V)(1.4)), ((V)(2.4))), Arr(((V)("#fff3a0")), ((V)("#ffffff"))), ((V)("star"))), Lit(ref _sh[267], _ln[267], ((V)(1D)), ((V)(7D)), ((V)((-12D))), ((V)((-2D))), ((V)(1300D)), Arr(((V)(0.8)), ((V)(1.1))), ((V)("heart"))), Lit(ref _sh[268], _ln[268], ((V)(1D)), ((V)(7D)), ((V)((-7D))), ((V)((-1D))), ((V)(1900D)), Arr(((V)(1D)), ((V)(1.3))), Arr(((V)("#8fae55")), ((V)("#a3c266"))), ((V)("wave"))), Lit(ref _sh[269], _ln[269], ((V)(2D)), ((V)(3D)), ((V)((-13D))), ((V)((-4D))), ((V)(900D)), Arr(((V)(1.6)), ((V)(2.6))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[270], _ln[270], ((V)(2D)), ((V)(9D)), ((V)((-3D))), ((V)(0D)), ((V)(1300D)), Arr(((V)(1.6)), ((V)(2.8))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[271], _ln[271], ((V)(1D)), ((V)(2D)), ((V)(20D)), ((V)((-10D))), ((V)(70D)), ((V)(800D)), Arr(((V)(0.7)), ((V)(0.8))), Arr(((V)("#2a1a30"))), ((V)("seed")), ((V)(1D))), Lit(ref _sh[272], _ln[272], ((V)(9D)), ((V)(20D)), ((V)(2D)), ((V)(18D)), ((V)(620D)), Arr(((V)(0.5)), ((V)(1D))), Arr(((V)("#d6f2fc")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[273], _ln[273], ((V)(1D)), ((V)(9D)), ((V)((-11D))), ((V)((-2D))), ((V)(1400D)), Arr(((V)(1D)), ((V)(1D))), Arr(((V)("#8f3cf2")), ((V)("#ff5cc6")), ((V)("#2f7fd6"))), ((V)("note"))), Lit(ref _sh[274], _ln[274], ((V)(1D)), ((V)(0D)), ((V)(2D)), ((V)(20D)), ((V)(900D)), Arr(((V)(1.1)), ((V)(1.1))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[275], _ln[275], ((V)(1D)), ((V)(0D)), ((V)(2.2)), ((V)((-24D))), ((V)(120D)), ((V)(3600D)), Arr(((V)(1D)), ((V)(1.15))), ((V)("duck")), ((V)(1D)), ((V)(1D))), Lit(ref _sh[276], _ln[276], ((V)(3D)), ((V)(8D)), ((V)((-2D))), ((V)(5D)), ((V)(1500D)), Arr(((V)(0.35)), ((V)(0.75))), Arr(((V)("#fff1d6")), ((V)("#d2b6f4")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[277], _ln[277], ((V)(4D)), ((V)(22D)), ((V)((-22D))), ((V)(90D)), ((V)(950D)), Arr(((V)(0.7)), ((V)(0.9))), Arr(((V)("#ffd84a")), ((V)("#7cc8ff")), ((V)("#9be38a")), ((V)("#ffffff")), ((V)("#ff5cc6"))), ((V)("seed"))), Lit(ref _sh[278], _ln[278], ((V)(3D)), ((V)(10D)), ((V)(2D)), ((V)(70D)), ((V)(900D)), Arr(((V)(0.45)), ((V)(0.75))), Arr(((V)("#ffffff")), ((V)("#f2f0ff")), ((V)("#fffbe6"))), ((V)("dot"))), Lit(ref _sh[279], _ln[279], ((V)(3D)), ((V)(14D)), ((V)((-15D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#e8352a")), ((V)("#ff5a4a")), ((V)("#c8241c"))), ((V)("drop"))), Lit(ref _sh[280], _ln[280], ((V)(4D)), ((V)(18D)), ((V)((-20D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.8)), ((V)(1.3))), Arr(((V)("#8a5a3a")), ((V)("#b07a52"))), ((V)("drop"))), Lit(ref _sh[281], _ln[281], ((V)(1D)), ((V)(3D)), ((V)(26D)), ((V)((-3D))), ((V)(0D)), ((V)(1000D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#9ad8cc")), ((V)("#7cc8ff"))), ((V)("wisp")), ((V)(1D))));
DUCK_62 = ((V)("<ellipse cx=\"0.2\" cy=\"-2\" rx=\"3.5\" ry=\"2.3\" fill=\"#e9a512\"/><ellipse cx=\"-0.2\" cy=\"-2.4\" rx=\"3.1\" ry=\"1.9\" fill=\"#ffd43b\"/><path d=\"M-3 -2.6 L-4.5 -4.2 L-2.4 -3.5Z\" fill=\"#ffd43b\"/><path d=\"M-1.6 -2.6 Q0 -1.2 1.4 -2.6\" stroke=\"#e9a512\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"1.95\" cy=\"-4.85\" r=\"1.85\" fill=\"#e9a512\"/><circle cx=\"1.8\" cy=\"-5\" r=\"1.75\" fill=\"#ffd43b\"/><ellipse cx=\"3.7\" cy=\"-4.6\" rx=\"1.05\" ry=\"0.5\" fill=\"#ff8a2a\"/><circle cx=\"2.4\" cy=\"-5.4\" r=\"0.36\" fill=\"#2a1a30\"/><ellipse cx=\"1.1\" cy=\"-5.8\" rx=\"0.6\" ry=\"0.35\" fill=\"#fff8d0\"/><ellipse cx=\"-1.2\" cy=\"-3.3\" rx=\"1\" ry=\"0.4\" fill=\"#fff8d0\" opacity=\"0.8\"/>"));
bub_63 = Fn((V _arrowThis7053, int _argc7043, V x_7049, V y_7050, V r_7051, V op_7052, V[] _rest7044) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N(H408(ToNum(x_7049))).S("\" cy=\"").N(H408(ToNum(y_7050))).S("\" r=\"").N(H408(ToNum(r_7051))).S("\" fill=\"#ffffff\" stroke=\"#cfe8f4\" stroke-width=\"0.35\" opacity=\"").N(H408(ToNum(op_7052))).S("\"/><circle cx=\"").N(H408((ToNum(x_7049) - (ToNum(r_7051) * 0.35)))).S("\" cy=\"").N(H408((ToNum(y_7050) - (ToNum(r_7051) * 0.38)))).S("\" r=\"").N(H408((ToNum(r_7051) * 0.26))).S("\" fill=\"#eaf7ff\" opacity=\"").N(H408(ToNum(op_7052))).S("\"/>").End()));
}, 4, "", true);
blinkC_66 = Fn((V _arrowThis7061, int _argc7054, V t_7060, V _a7057, V _a7058, V _a7059, V[] _rest7055) => {
MC[] _mc7062 = _mc;
return (LtN(t_7060, 0D) ? ((V)(0D)) : (LtN(t_7060, 75D) ? InvokeC(EZ_23, "i", ref _mc7062[801], ((V)((ToNum(t_7060) / 75D)))) : ((V)((LtN(t_7060, 105D) ? 1D : (LtN(t_7060, 240D) ? (1D - ToNum(InvokeC(EZ_23, "o", ref _mc7062[802], ((V)(((ToNum(t_7060) - 105D) / 135D)))))) : 0D))))));
}, 1, "", true);
FX_69 = NewObj(3).Put("sleep", Fn((V _self7063, int _argc7064, V I_7070, V t_7071, V _a7068, V _a7069, V[] _rest7065) => {
IC[] _ic7076 = _ic;
JsStrBuf h_7072 = null;
V x0_7073 = default;
V y0_7074 = default;
if (_self7063.IsNullish) _self7063 = GlobalV;
if ((LtN(t_7071, 2900D) || GtN(t_7071, 8150D))) {
return ((V)(""));
}
h_7072 = JsStrBuf.Local("");
{ V _t7075 = GetC(I_7070, "topW", ref _ic7076[3495]);
{ V _t7077 = ListOf(_t7075);
{ V _t7078 = GetIdx(_t7077, 0D);
x0_7073 = _t7078; }
{ V _t7079 = GetIdx(_t7077, 1D);
y0_7074 = _t7079; }
} }
{
double i_7080 = 0;
i_7080 = 0D;
while (true) {
if (!((i_7080 < 3D))) break;
double u_7082 = 0;
V x_7083 = default;
double y_7084 = 0;
u_7082 = ((((ToNum(t_7071) - 2900D) / 2600D) + (i_7080 / 3D)) % 1D);
x_7083 = Add(Add(Add(x0_7073, ((V)(16D))), ((V)((u_7082 * 14D)))), ((V)((FdLibm.Sin((u_7082 * TAU_12)) * 2D))));
y_7084 = (ToNum(Add(y0_7074, ((V)(4D)))) - (u_7082 * 22D));
h_7072.S("<text x=\"").N(H408(ToNum(x_7083))).S("\" y=\"").N(H408(y_7084)).S("\" font-family=\"Fredoka,sans-serif\" font-weight=\"700\" font-size=\"").N(H408((5D + (u_7082 * 5D)))).S("\" fill=\"#8f3cf2\" stroke=\"#ffffff\" stroke-width=\"0.6\" paint-order=\"stroke\" opacity=\"").N(H408(FdLibm.Sin((System.Math.PI * u_7082)))).S("\">z</text>");
i_7080++;
}
}
return ((V)(h_7072.Str));
return default;
}, 2, "sleep", false)).Put("happy", Fn((V _self7085, int _argc7086, V I_7092, V t_7093, V _a7090, V _a7091, V[] _rest7087) => {
JsStrBuf h_7094 = null;
if (_self7085.IsNullish) _self7085 = GlobalV;
h_7094 = JsStrBuf.Local("");
{
double i_7095 = 0;
i_7095 = 0D;
while (true) {
if (!((i_7095 < 8D))) break;
double a_7097 = 0;
double u_7098 = 0;
double r_7099 = 0;
a_7097 = (((i_7095 / 8D) * TAU_12) + (i_7095 * 0.7));
u_7098 = (((ToNum(t_7093) / 900D) + (i_7095 / 8D)) % 1D);
r_7099 = (36D * (0.55 + (0.45 * u_7098)));
h_7094.S("<path d=\"").V(Call(star4_41, V.Undef, ((V)((50D + (FdLibm.Cos(a_7097) * r_7099)))), ((V)((52D + ((FdLibm.Sin(a_7097) * r_7099) * 0.8)))), ((V)((1.2 + (2.2 * FdLibm.Sin((System.Math.PI * u_7098)))))))).S("\" fill=\"").S((NumTruthy((i_7095 % 2D)) ? "#fff3a0" : "#ffffff")).S("\" opacity=\"").N(H408(FdLibm.Sin((System.Math.PI * u_7098)))).S("\"/>");
i_7095++;
}
}
return ((V)(h_7094.Str));
return default;
}, 2, "happy", false)).Put("surprised", Fn((V _self7100, int _argc7101, V I_7107, V t_7108, V _a7105, V _a7106, V[] _rest7102) => {
MC[] _mc7133 = _mc;
IC[] _ic7115 = _ic;
double u_7109 = 0;
V x0_7110 = default;
V y0_7111 = default;
double a_7112 = 0;
JsStrBuf h_7113 = null;
if (_self7100.IsNullish) _self7100 = GlobalV;
u_7109 = H404(((ToNum(t_7108) - 300D) / 700D), 0D, 1D);
if (((u_7109 <= 0D) || (u_7109 >= 1D))) {
return ((V)(""));
}
{ V _t7114 = GetC(I_7107, "topW", ref _ic7115[3496]);
{ V _t7116 = ListOf(_t7114);
{ V _t7117 = GetIdx(_t7116, 0D);
x0_7110 = _t7117; }
{ V _t7118 = GetIdx(_t7116, 1D);
y0_7111 = _t7118; }
} }
a_7112 = FdLibm.Sin((System.Math.PI * u_7109));
h_7113 = new JsStrBuf("");
InvokeC(Arr(((V)((-34D))), ((V)(0D)), ((V)(34D))), "forEach", ref _mc7133[803], Fn((V _arrowThis7126, int _argc7119, V d_7125, V _a7122, V _a7123, V _a7124, V[] _rest7120) => {
double r_7127 = 0;
double s_7128 = 0;
V x1_7129 = default;
double y1_7130 = 0;
V x2_7131 = default;
double y2_7132 = 0;
r_7127 = (ToNum(d_7125) * D2R_11);
s_7128 = (6D + (u_7109 * 4D));
x1_7129 = Add(x0_7110, ((V)((FdLibm.Sin(r_7127) * s_7128))));
y1_7130 = ((ToNum(y0_7111) - 3D) - (FdLibm.Cos(r_7127) * s_7128));
x2_7131 = Add(x0_7110, ((V)((FdLibm.Sin(r_7127) * (s_7128 + 5D)))));
y2_7132 = ((ToNum(y0_7111) - 3D) - (FdLibm.Cos(r_7127) * (s_7128 + 5D)));
h_7113.S("<path d=\"M").N(H408(ToNum(x1_7129))).S(" ").N(H408(y1_7130)).S(" L").N(H408(ToNum(x2_7131))).S(" ").N(H408(y2_7132)).S("\" stroke=\"#8f3cf2\" stroke-width=\"1.6\" stroke-linecap=\"round\" opacity=\"").N(H408(a_7112)).S("\"/>");
return default;
}, 1, "", true));
return ((V)(h_7113.Str));
return default;
}, 2, "surprised", false)).V;
AOID_71 = 0D;
ALL_76 = New(GV("Set", ref _ic6385[3497]));
raf_77 = ((V)(0D));
last_78 = ((V)(0D));
UID_79 = 0D;
kick_81 = Fn((V _arrowThis7140, int _argc7134, V _a7136, V _a7137, V _a7138, V _a7139, V[] _rest7135) => {
IC[] _ic7141 = _ic;
if (!(Truthy(raf_77))) {
last_78 = ((V)(0D));
raf_77 = Call(GV("requestAnimationFrame", ref _ic7141[3498]), V.Undef, loop_80);
}
return default;
}, 0, "", true);
Call(GV("setInterval", ref _ic6385[3505]), V.Undef, Fn((V _arrowThis7160, int _argc7154, V _a7156, V _a7157, V _a7158, V _a7159, V[] _rest7155) => {
MC[] _mc7162 = _mc;
IC[] _ic7161 = _ic;
V n_7149 = default;
n_7149 = InvokeC(GV("performance", ref _ic7161[3502]), "now", ref _mc7162[805]);
if (Truthy((GetC(ALL_76, "size", ref _ic7161[3503]) is var _t7163 && !Truthy(_t7163) ? _t7163 : (((ToNum(n_7149) - ToNum(last_78)) > 80D) ? V.True : V.False)))) {
V r_7153 = default;
r_7153 = raf_77;
raf_77 = ((V)(0D));
if (Truthy(r_7153)) {
Call(GV("cancelAnimationFrame", ref _ic7161[3504]), V.Undef, r_7153);
}
Call(loop_80, V.Undef, n_7149);
}
return default;
}, 0, "", true), ((V)(50D)));
LPARTS_82 = Arr(Arr(((V)("mane")), ((V)(40D))), Arr(((V)("tail")), ((V)(16D)), ((V)("tube"))), Arr(((V)("body")), ((V)(36D))), Arr(((V)("earL")), ((V)(18D)), ((V)("tube"))), Arr(((V)("earR")), ((V)(18D)), ((V)("tube"))), Arr(((V)("head")), ((V)(40D))), Arr(((V)("armL")), ((V)(16D))), Arr(((V)("armR")), ((V)(16D))), Arr(((V)("footL")), ((V)(13D))), Arr(((V)("footR")), ((V)(13D))));
LOCC_83 = Lit(ref _sh[283], _ln[283], Arr(Arr(((V)("head")), ((V)(0.75))), Arr(((V)("armL")), ((V)(0.6))), Arr(((V)("armR")), ((V)(0.6)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.6)))));
LRECT_84 = ((V)("M-90 -110H190V210H-90Z "));
LOOK0_85 = Lit(ref _sh[284], _ln[284], Arr(((V)(0.75)), ((V)(0.55))), ((V)(0.5)), ((V)(0.42)), ((V)("#fff4dc")), ((V)(1.05)), ((V)(0D)), ((V)(1D)));
MODES_86 = NewObj(4).Put("1", Lit(ref _sh[285], _ln[285], ((V)(0D)))).Put("2", Lit(ref _sh[286], _ln[286], ((V)(0.7)), ((V)("#4a3a2e")))).Put("3", Lit(ref _sh[287], _ln[287], ((V)(1.05)), ((V)("#4a3a2e")))).Put("4", Lit(ref _sh[288], _ln[288], ((V)(1.05)), V.Null)).V;
LOOK_87 = 4D;
rgbP_88 = FnTup((V _arrowThis7171, int _argc7164, V c_7170, V _a7167, V _a7168, V _a7169, V[] _rest7165) => {
MC[] _mc7176 = _mc;
V m_7172 = default;
V h_7173 = default;
V x_7174 = default;
m_7172 = InvokeC(((V)(ToStrS((c_7170 is var _t7175 && Truthy(_t7175) ? _t7175 : ((V)("")))))), "match", ref _mc7176[806], NewRegExp(RX15, "rgba?\\(([\\d.]+),\\s*([\\d.]+),\\s*([\\d.]+)", ""));
if (Truthy(m_7172)) {
return new Tup(((V)(ToNum(GetI(m_7172, 1)))), ((V)(ToNum(GetI(m_7172, 2)))), ((V)(ToNum(GetI(m_7172, 3)))));
}
h_7173 = InvokeC(((V)(ToStrS((c_7170 is var _t7177 && Truthy(_t7177) ? _t7177 : ((V)("")))))), "match", ref _mc7176[807], NewRegExp(RX16, "^#([\\da-f]{3}|[\\da-f]{6})$", "i"));
if (!(Truthy(h_7173))) {
return Tup.Of(V.Null);
}
x_7174 = GetI(h_7173, 1);
if (SEqN(GetLen(x_7174), 3D)) {
x_7174 = InvokeC(x_7174, "replace", ref _mc7176[808], NewRegExp(RX17, ".", "g"), ((V)("$&$&")));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(2D)), ((V)(4D))), "map", ref _mc7176[810], Fn((V _arrowThis7185, int _argc7178, V i_7184, V _a7181, V _a7182, V _a7183, V[] _rest7179) => {
MC[] _mc7186 = _mc;
return ((V)(ParseInt(InvokeC(x_7174, "slice", ref _mc7186[809], i_7184, Add(i_7184, ((V)(2D)))), ((V)(16D)))));
}, 1, "", true)));
return default;
}, 1, "", true);
lineOf_92 = Fn((V _arrowThis7194, int _argc7187, V c_7193, V _a7190, V _a7191, V _a7192, V[] _rest7188) => {
V h_7195 = default;
V s_7196 = default;
V l_7197 = default;
{ Tup _t7198 = CallT(hsl_90, V.Undef, c_7193).Listed();
h_7195 = _t7198.Get(0);
s_7196 = _t7198.Get(1);
l_7197 = _t7198.Get(2);
}
if (LtN(s_7196, 0.1)) {
h_7195 = (LtN(s_7196, 0.03) ? ((V)(0.08)) : h_7195);
s_7196 = ((V)(0.22));
}
return Call(hex_91, V.Undef, Arr(h_7195, ((V)(Min(1D, ((ToNum(s_7196) * 1.12) + 0.06)))), ((V)(Max(0.1, Min(0.42, (ToNum(l_7197) * 0.42)))))));
return default;
}, 1, "", true);
shadeOf_93 = Fn((V _arrowThis7206, int _argc7199, V c_7205, V _a7202, V _a7203, V _a7204, V[] _rest7200) => {
V h_7207 = default;
V s_7208 = default;
V l_7209 = default;
{ Tup _t7210 = CallT(hsl_90, V.Undef, c_7205).Listed();
h_7207 = _t7210.Get(0);
s_7208 = _t7210.Get(1);
l_7209 = _t7210.Get(2);
}
return Call(hex_91, V.Undef, Arr(h_7207, ((V)(Min(1D, ((ToNum(s_7208) * 1.05) + 0.05)))), ((V)((ToNum(l_7209) * 0.55)))));
return default;
}, 1, "", true);
mixHex_94 = Fn((V _arrowThis7220, int _argc7211, V a_7217, V b_7218, V t_7219, V _a7216, V[] _rest7212) => {
MC[] _mc7232 = _mc;
V A_7221 = default;
V B_7222 = default;
A_7221 = Call(rgbP_88, V.Undef, a_7217);
B_7222 = Call(rgbP_88, V.Undef, b_7218);
return Call(hex_91, V.Undef, Call(hsl_90, V.Undef, InvokeC(A_7221, "map", ref _mc7232[811], Fn((V _arrowThis7231, int _argc7223, V v_7229, V i_7230, V _a7227, V _a7228, V[] _rest7224) => {
return Add(v_7229, ((V)(((ToNum(GetK(B_7222, i_7230)) - ToNum(v_7229)) * ToNum(t_7219)))));
}, 2, "", true))));
return default;
}, 3, "", true);
FACE_96 = New(GV("Map", ref _ic6385[3506]));
SVGNS_101 = ((V)("http://www.w3.org/2000/svg"));
FIDGETS_107 = Arr();
FIDK_108 = NewObj(0).V;
PRESS_109 = NewObj(0).V;
REL_110 = NewObj(0).V;
SetC(GV("window", ref _ic6385[3512]), "RiveRig", Lit(ref _sh[289], _ln[289], ((V)(2D)), extOn_18, Fn((V _arrowThis7240, int _argc7233, V m_7239, V _a7236, V _a7237, V _a7238, V[] _rest7234) => {
ARMX_20 = (GtN(m_7239, 0D) ? 1D : (LtN(m_7239, 0D) ? (-1D) : 0D));
return default;
}, 1, "setArmExt", true), Fn((V _arrowThis7247, int _argc7241, V _a7243, V _a7244, V _a7245, V _a7246, V[] _rest7242) => {
return ((V)(ARMX_20));
}, 0, "armExt", true), Fn((V _arrowThis7255, int _argc7248, V m_7254, V _a7251, V _a7252, V _a7253, V[] _rest7249) => {
MC[] _mc7268 = _mc;
LOOK_87 = (SEq(m_7254, (true ? V.True : V.False)) ? 4D : (SEq(m_7254, (false ? V.True : V.False)) ? 0D : Max(0D, Min(4D, ((double)(ToInt32(ToNum(m_7254)) | ToInt32(0D)))))));
InvokeC(ALL_76, "forEach", ref _mc7268[813], Fn((V _arrowThis7263, int _argc7256, V I_7262, V _a7259, V _a7260, V _a7261, V[] _rest7257) => {
MC[] _mc7265 = _mc;
IC[] _ic7264 = _ic;
Call(applyLook_97, V.Undef, I_7262);
try {
Call(tick_67, V.Undef, I_7262, InvokeC(GV("performance", ref _ic7264[3507]), "now", ref _mc7265[812]), ((V)(0.016)));
} catch (System.Exception _ex7266) {
V e_7267 = default;
e_7267 = Caught(_ex7266);

}
return default;
}, 1, "", true));
return default;
}, 1, "setLook", true), Fn((V _arrowThis7275, int _argc7269, V _a7271, V _a7272, V _a7273, V _a7274, V[] _rest7270) => {
return ((V)(LOOK_87));
}, 0, "look", true), lineOf_92, HYAW_49, SOFT_50, DEFS_42, mount_106, STATES_46, REST_43, FIDGETS_107, FIDK_108, PRESS_109, REL_110, PRE_57, EZ_23, kv_24, r2_14, star4_41, clamp_13, SM_16, Fn((V _arrowThis7283, int _argc7276, V o_7282, V _a7279, V _a7280, V _a7281, V[] _rest7277) => {
return Object_assign(STATES_46, o_7282);
}, 1, "add", true), emit_59, Fn((V _arrowThis7291, int _argc7284, V I_7290, V _a7287, V _a7288, V _a7289, V[] _rest7285) => {
MC[] _mc7293 = _mc;
IC[] _ic7292 = _ic;
try {
Call(tick_67, V.Undef, I_7290, InvokeC(GV("performance", ref _ic7292[3508]), "now", ref _mc7293[814]), ((V)(0.016)));
} catch (System.Exception _ex7294) {
V e_7295 = default;
e_7295 = Caught(_ex7294);
if (!(Truthy(GetC(I_7290, "err", ref _ic7292[3509])))) {
SetC(I_7290, "err", ((V)(1D)), ref _ic7292[3510]);
InvokeC(GV("console", ref _ic7292[3511]), "error", ref _mc7293[815], ((V)("RiveRig")), e_7295);
}
}
return default;
}, 1, "tick1", true)), ref _ic6385[3513]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
