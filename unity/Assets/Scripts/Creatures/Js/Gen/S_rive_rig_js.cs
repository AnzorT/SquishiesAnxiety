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
        // vis (rive-rig.js:672), called directly
        static double H1227(double z_1215) { return H402(((z_1215 - 1.5) / 6D)); }
        // lerp (rive-rig.js:20), called directly
        static double H2378(double a_2379, double b_2380, double t_2381) { return (a_2379 + ((b_2380 - a_2379) * t_2381)); }
        // hs (rive-rig.js:1087), called directly
        static double H3871(double i_3844) { return ((((FdLibm.Sin(((i_3844 * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D); }
        // wrap (rive-rig.js:83), called directly
        static double H6723(double a_6704) { return FdLibm.Atan2(FdLibm.Sin(a_6704), FdLibm.Cos(a_6704)); }
        // clamp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_clamp(double p0, double p1, double p2) => H404(p0, p1, p2);
        // SM, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_SM(double p0) => H402(p0);
        // r2, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_r2(double p0) => H408(p0);
        // lerp, for the scripts it's handed to (jsc.mjs KNOWN)
        public static double K_lerp(double p0, double p1, double p2) => H2378(p0, p1, p2);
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
_ic = NewIC(3515);
_mc = NewMC(816);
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
new string[] { "sq" },
new string[] { "loop", "k" },
new string[] { "sq" },
new string[] { "loop", "k" },
new string[] { "loop", "noBlink", "k" },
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
new string[] { "park_hug", "park_run", "park_sleep", "idle", "look", "squish", "spin", "hop", "happy", "surprised", "sleep" },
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
IC[] _ic6386 = _ic;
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
InvokeC(GetC(R_992, "arms", ref _ic1074[1056]), "forEach", ref _mc1306[144], Fn((V _arrowThis1767, int _argc1759, V a_1765, V i_1766, V _a1763, V _a1764, V[] _rest1760) => {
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
Call(set_1050, V.Undef, GetK(GetC(E_993, "armT", ref _ic1808[1053]), i_1766), ((V)("opacity")), ((V)(H408((H402(((len_1791 - 8D) / 2.5)) * (1D - H404(ToNum((GetC(P_989, "noArm", ref _ic1808[1054]) is var _t1867 && Truthy(_t1867) ? _t1867 : ((V)(0D)))), 0D, 1D)))))));
SetK(GetC(I_988, "W", ref _ic1808[1055]), ((V)((Truthy(Lf_1768) ? "pawL" : "pawR"))), Pw_1799);
return default;
}, 2, "", true));
}
{
V b_1868 = default;
double wa_1869 = 0;
double cu_1870 = 0;
double dnk_1871 = 0;
V T3_1872 = default;
V sp3_1873 = default;
double tw_1874 = 0;
b_1868 = GetI(GetC(R_992, "tail", ref _ic1074[1057]), 0);
wa_1869 = (ToNum(GetC(P_989, "wag", ref _ic1074[1058])) * D2R_11);
cu_1870 = ((ToNum(GetC(P_989, "curl", ref _ic1074[1059])) * 40D) * D2R_11);
dnk_1871 = ((SEqS(GetC(I_988, "key", ref _ic1074[1061]), "mittens") || SEqS(GetC(I_988, "key", ref _ic1074[1062]), "duchess")) ? (H404((ToNum((GetC(P_989, "wd", ref _ic1074[1060]) is var _t1875 && Truthy(_t1875) ? _t1875 : ((V)(0D)))) * 1.6), 0D, 1D) * 1.4) : 0D);
T3_1872 = (!(!(Truthy(GetC(D_991, "tail3", ref _ic1074[1063])))) ? V.True : V.False);
sp3_1873 = InvokeC(GetC(R_992, "tail", ref _ic1074[1065]), "map", ref _mc1306[145], FnTup((V _arrowThis1891, int _argc1876, V _a1878, V _a1879, V _a1880, V _a1881, V[] _rest1877) => {
IC[] _ic1905 = _ic;
double th_1892 = 0;
double c_1893 = 0;
double sn_1894 = 0;
double vx_1895 = 0;
double vy_1896 = 0;
double X_1897 = 0;
V Y_1898 = default;
V Z_1899 = default;
V x_1884 = default;
V y_1886 = default;
V s_1888 = default;
V z_1890 = default;
{ V _t1882 = ListOf(_a1878);
{ V _t1883 = GetIdx(_t1882, 0D);
x_1884 = _t1883; }
{ V _t1885 = GetIdx(_t1882, 1D);
y_1886 = _t1885; }
{ V _t1887 = GetIdx(_t1882, 2D);
s_1888 = _t1887; }
{ V _t1889 = GetIdx(_t1882, 3D);
z_1890 = _t1889; }
}
th_1892 = ((((Truthy(T3_1872) ? (wa_1869 * 0.3) : wa_1869) * Pow(ToNum(s_1888), 1.2)) - (cu_1870 * Pow(ToNum(s_1888), 1.6))) + (dnk_1871 * Pow(ToNum(s_1888), 1.1)));
c_1893 = FdLibm.Cos(th_1892);
sn_1894 = FdLibm.Sin(th_1892);
vx_1895 = (ToNum(x_1884) - ToNum(GetI(b_1868, 0)));
vy_1896 = (ToNum(y_1886) - ToNum(GetI(b_1868, 1)));
X_1897 = (ToNum(Add(GetI(b_1868, 0), ((V)((vx_1895 * c_1893))))) - (vy_1896 * sn_1894));
Y_1898 = Add(Add(GetI(b_1868, 1), ((V)((vx_1895 * sn_1894)))), ((V)((vy_1896 * c_1893))));
Z_1899 = z_1890;
if (Truthy(T3_1872)) {
double ty_1900 = 0;
double cw_1901 = 0;
double sw_1902 = 0;
double ux_1903 = 0;
double uz_1904 = 0;
ty_1900 = ((wa_1869 * ToNum((GetC(D_991, "tailWag", ref _ic1905[1064]) is var _t1906 && Truthy(_t1906) ? _t1906 : ((V)(1.3))))) * Pow(ToNum(s_1888), 1.1));
cw_1901 = FdLibm.Cos(ty_1900);
sw_1902 = FdLibm.Sin(ty_1900);
ux_1903 = (X_1897 - ToNum(GetI(b_1868, 0)));
uz_1904 = (ToNum(Z_1899) - ToNum(GetI(b_1868, 3)));
X_1897 = (ToNum(Add(GetI(b_1868, 0), ((V)((ux_1903 * cw_1901))))) - (uz_1904 * sw_1902));
Z_1899 = Add(Add(GetI(b_1868, 3), ((V)((ux_1903 * sw_1902)))), ((V)((uz_1904 * cw_1901))));
}
return CallT(byw_1048, V.Undef, ((V)(X_1897)), Y_1898, Z_1899);
return default;
}, 1, "", true));
tw_1874 = (ToNum((GetC(D_991, "tailK", ref _ic1074[1066]) is var _t1907 && Truthy(_t1907) ? _t1907 : ((V)(7D)))) * System.Math.Sqrt(((1D + (sq_1022 * 0.5)) * sy_1023)));
Call(set_1050, V.Undef, GetC(E_993, "tail", ref _ic1074[1067]), ((V)("d")), Call(smoothD_33, V.Undef, sp3_1873));
Call(set_1050, V.Undef, GetC(E_993, "tailH", ref _ic1074[1068]), ((V)("d")), Call(smoothD_33, V.Undef, InvokeC(InvokeC(sp3_1873, "slice", ref _mc1306[146], ((V)(0D)), ((V)((-1D)))), "map", ref _mc1306[147], FnTup((V _arrowThis1915, int _argc1908, V p_1914, V _a1911, V _a1912, V _a1913, V[] _rest1909) => {
return new Tup(((V)((ToNum(GetI(p_1914, 0)) - (tw_1874 * 0.16)))), ((V)((ToNum(GetI(p_1914, 1)) - (tw_1874 * 0.18)))));
}, 1, "", true))));
Call(set_1050, V.Undef, GetC(E_993, "tailH", ref _ic1074[1069]), ((V)("stroke-width")), ((V)(H408((((tw_1874 * ToNum((GetC(D_991, "tailW", ref _ic1074[1070]) is var _t1916 && Truthy(_t1916) ? _t1916 : ((V)(7D))))) / 7D) * ToNum((GetC(D_991, "tailHLW", ref _ic1074[1071]) is var _t1917 && Truthy(_t1917) ? _t1917 : ((V)(0.3)))))))));
if (Truthy(GetC(E_993, "tailF", ref _ic1074[1072]))) {
V wb_1918 = default;
V wt_1919 = default;
V n_1920 = default;
V hwAt_1921 = default;
V NR_1922 = default;
double dn_1923 = 0;
V L_1924 = default;
V Rr_1925 = default;
V tp_1926 = default;
V tq_1927 = default;
double ux_1928 = 0;
double uy_1929 = 0;
V ul_1930 = default;
V hT_1931 = default;
V cap_1932 = default;
V s0_1933 = default;
V s1_1934 = default;
double vx0_1935 = 0;
double vy0_1936 = 0;
V vl0_1937 = default;
V h0_1938 = default;
double nx0_1939 = 0;
double ny0_1940 = 0;
V @base_1941 = default;
V fd_1942 = default;
V mid_1943 = default;
V Rx_1944 = default;
{ V _t1945 = GetC(D_991, "tailTaper", ref _ic1074[1073]);
{ V _t1946 = ListOf(_t1945);
{ V _t1947 = GetIdx(_t1946, 0D);
wb_1918 = _t1947; }
{ V _t1948 = GetIdx(_t1946, 1D);
wt_1919 = _t1948; }
} }
n_1920 = GetLen(sp3_1873);
hwAt_1921 = Fn((V _arrowThis1956, int _argc1949, V i_1955, V _a1952, V _a1953, V _a1954, V[] _rest1950) => {
return ((V)(((tw_1874 * ToNum(Add(wb_1918, ((V)(((ToNum(wt_1919) - ToNum(wb_1918)) * Pow((ToNum(i_1955) / (ToNum(n_1920) - 1D)), 0.85))))))) * (1D + (0.14 * (1D - H402(((ToNum(i_1955) / (ToNum(n_1920) - 1D)) / 0.3))))))));
}, 1, "", true);
NR_1922 = InvokeC(sp3_1873, "map", ref _mc1306[148], FnTup((V _arrowThis1965, int _argc1957, V p_1963, V i_1964, V _a1961, V _a1962, V[] _rest1958) => {
V a_1966 = default;
V b_1967 = default;
double dx_1968 = 0;
double dy_1969 = 0;
V l_1970 = default;
a_1966 = GetIdx(sp3_1873, Max(0D, (ToNum(i_1964) - 1D)));
b_1967 = GetIdx(sp3_1873, Min((ToNum(n_1920) - 1D), ToNum(Add(i_1964, ((V)(1D))))));
dx_1968 = (ToNum(GetI(b_1967, 0)) - ToNum(GetI(a_1966, 0)));
dy_1969 = (ToNum(GetI(b_1967, 1)) - ToNum(GetI(a_1966, 1)));
l_1970 = (((V)(Hypot(dx_1968, dy_1969))) is var _t1971 && Truthy(_t1971) ? _t1971 : ((V)(1D)));
return new Tup(((V)(((-dy_1969) / ToNum(l_1970)))), ((V)((dx_1968 / ToNum(l_1970)))));
return default;
}, 2, "", true));
dn_1923 = (GeN(InvokeC(NR_1922, "reduce", ref _mc1306[149], Fn((V _arrowThis1980, int _argc1972, V q_1978, V v_1979, V _a1976, V _a1977, V[] _rest1973) => {
return Add(q_1978, GetI(v_1979, 1));
}, 2, "", true), ((V)(0D))), 0D) ? 1D : (-1D));
L_1924 = InvokeC(sp3_1873, "map", ref _mc1306[150], FnTup((V _arrowThis1989, int _argc1981, V p_1987, V i_1988, V _a1985, V _a1986, V[] _rest1982) => {
return new Tup(((V)((ToNum(GetI(p_1987, 0)) - ((ToNum(GetI(GetK(NR_1922, i_1988), 0)) * ToNum(Call(hwAt_1921, V.Undef, i_1988))) * dn_1923)))), ((V)((ToNum(GetI(p_1987, 1)) - ((ToNum(GetI(GetK(NR_1922, i_1988), 1)) * ToNum(Call(hwAt_1921, V.Undef, i_1988))) * dn_1923)))));
}, 2, "", true));
Rr_1925 = InvokeC(sp3_1873, "map", ref _mc1306[151], FnTup((V _arrowThis1998, int _argc1990, V p_1996, V i_1997, V _a1994, V _a1995, V[] _rest1991) => {
return new Tup(Add(GetI(p_1996, 0), ((V)(((ToNum(GetI(GetK(NR_1922, i_1997), 0)) * ToNum(Call(hwAt_1921, V.Undef, i_1997))) * dn_1923)))), Add(GetI(p_1996, 1), ((V)(((ToNum(GetI(GetK(NR_1922, i_1997), 1)) * ToNum(Call(hwAt_1921, V.Undef, i_1997))) * dn_1923)))));
}, 2, "", true));
tp_1926 = GetIdx(sp3_1873, (ToNum(n_1920) - 1D));
tq_1927 = GetIdx(sp3_1873, (ToNum(n_1920) - 2D));
ux_1928 = (ToNum(GetI(tp_1926, 0)) - ToNum(GetI(tq_1927, 0)));
uy_1929 = (ToNum(GetI(tp_1926, 1)) - ToNum(GetI(tq_1927, 1)));
ul_1930 = (((V)(Hypot(ux_1928, uy_1929))) is var _t1999 && Truthy(_t1999) ? _t1999 : ((V)(1D)));
hT_1931 = Call(hwAt_1921, V.Undef, ((V)((ToNum(n_1920) - 1D))));
cap_1932 = InvokeC(Arr(((V)(0.25)), ((V)(0.5)), ((V)(0.75))), "map", ref _mc1306[152], FnTup((V _arrowThis2007, int _argc2000, V f_2006, V _a2003, V _a2004, V _a2005, V[] _rest2001) => {
double t_2008 = 0;
double nx_2009 = 0;
double ny_2010 = 0;
t_2008 = (ToNum(f_2006) * System.Math.PI);
nx_2009 = (ToNum(GetI(GetIdx(NR_1922, (ToNum(n_1920) - 1D)), 0)) * dn_1923);
ny_2010 = (ToNum(GetI(GetIdx(NR_1922, (ToNum(n_1920) - 1D)), 1)) * dn_1923);
return new Tup(Add(GetI(tp_1926, 0), ((V)(((((ux_1928 / ToNum(ul_1930)) * FdLibm.Sin(t_2008)) - (nx_2009 * FdLibm.Cos(t_2008))) * ToNum(hT_1931))))), Add(GetI(tp_1926, 1), ((V)(((((uy_1929 / ToNum(ul_1930)) * FdLibm.Sin(t_2008)) - (ny_2010 * FdLibm.Cos(t_2008))) * ToNum(hT_1931))))));
return default;
}, 1, "", true));
s0_1933 = GetI(sp3_1873, 0);
s1_1934 = GetI(sp3_1873, 2);
vx0_1935 = (ToNum(GetI(s1_1934, 0)) - ToNum(GetI(s0_1933, 0)));
vy0_1936 = (ToNum(GetI(s1_1934, 1)) - ToNum(GetI(s0_1933, 1)));
vl0_1937 = (((V)(Hypot(vx0_1935, vy0_1936))) is var _t2011 && Truthy(_t2011) ? _t2011 : ((V)(1D)));
h0_1938 = Call(hwAt_1921, V.Undef, ((V)(0D)));
nx0_1939 = (ToNum(GetI(GetI(NR_1922, 0), 0)) * dn_1923);
ny0_1940 = (ToNum(GetI(GetI(NR_1922, 0), 1)) * dn_1923);
@base_1941 = InvokeC(Arr(((V)(0.2)), ((V)(0.4)), ((V)(0.6)), ((V)(0.8))), "map", ref _mc1306[153], FnTup((V _arrowThis2019, int _argc2012, V f_2018, V _a2015, V _a2016, V _a2017, V[] _rest2013) => {
double t_2020 = 0;
t_2020 = (ToNum(f_2018) * System.Math.PI);
return new Tup(Add(GetI(s0_1933, 0), ((V)((((nx0_1939 * FdLibm.Cos(t_2020)) - (((vx0_1935 / ToNum(vl0_1937)) * FdLibm.Sin(t_2020)) * 0.55)) * ToNum(h0_1938))))), Add(GetI(s0_1933, 1), ((V)((((ny0_1940 * FdLibm.Cos(t_2020)) - (((vy0_1936 / ToNum(vl0_1937)) * FdLibm.Sin(t_2020)) * 0.55)) * ToNum(h0_1938))))));
return default;
}, 1, "", true));
fd_1942 = Call(closedD_36, V.Undef, InvokeC(L_1924, "concat", ref _mc1306[156], cap_1932, InvokeC(InvokeC(Rr_1925, "slice", ref _mc1306[154]), "reverse", ref _mc1306[155]), @base_1941));
Call(set_1050, V.Undef, GetC(E_993, "tailF", ref _ic1074[1074]), ((V)("d")), fd_1942);
Call(set_1050, V.Undef, GetC(E_993, "tailSC", ref _ic1074[1075]), ((V)("d")), fd_1942);
mid_1943 = InvokeC(sp3_1873, "map", ref _mc1306[157], FnTup((V _arrowThis2029, int _argc2021, V p_2027, V i_2028, V _a2025, V _a2026, V[] _rest2022) => {
return new Tup(Add(GetI(p_2027, 0), ((V)((((ToNum(GetI(GetK(NR_1922, i_2028), 0)) * ToNum(Call(hwAt_1921, V.Undef, i_2028))) * dn_1923) * 0.25)))), Add(GetI(p_2027, 1), ((V)((((ToNum(GetI(GetK(NR_1922, i_2028), 1)) * ToNum(Call(hwAt_1921, V.Undef, i_2028))) * dn_1923) * 0.25)))));
}, 2, "", true));
Rx_1944 = InvokeC(sp3_1873, "map", ref _mc1306[158], FnTup((V _arrowThis2038, int _argc2030, V p_2036, V i_2037, V _a2034, V _a2035, V[] _rest2031) => {
return new Tup(Add(GetI(p_2036, 0), ((V)((((ToNum(GetI(GetK(NR_1922, i_2037), 0)) * ToNum(Call(hwAt_1921, V.Undef, i_2037))) * dn_1923) * 1.5)))), Add(GetI(p_2036, 1), ((V)((((ToNum(GetI(GetK(NR_1922, i_2037), 1)) * ToNum(Call(hwAt_1921, V.Undef, i_2037))) * dn_1923) * 1.5)))));
}, 2, "", true));
Call(set_1050, V.Undef, GetC(E_993, "tailS", ref _ic1074[1076]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC(InvokeC(mid_1943, "slice", ref _mc1306[161], ((V)(1D)), ((V)((ToNum(n_1920) - 1D)))), "concat", ref _mc1306[162], InvokeC(InvokeC(Rx_1944, "slice", ref _mc1306[159], ((V)(1D)), ((V)((ToNum(n_1920) - 1D)))), "reverse", ref _mc1306[160]))));
InvokeC(InvokeC(Arr(GetC(E_993, "tail", ref _ic1074[1080]), GetC(E_993, "tailH", ref _ic1074[1081])), "concat", ref _mc1306[163], GetC(E_993, "tailT", ref _ic1074[1079])), "forEach", ref _mc1306[164], Fn((V _arrowThis2046, int _argc2039, V e_2045, V _a2042, V _a2043, V _a2044, V[] _rest2040) => {
IC[] _ic2047 = _ic;
return SetC(GetC(e_2045, "style", ref _ic2047[1077]), "display", ((V)("none")), ref _ic2047[1078]);
}, 1, "", true));
}
if (Truthy(GetC(E_993, "tailT", ref _ic1074[1082]))) {
V r0_2048 = default;
V r1_2049 = default;
double dx_2050 = 0;
double dy_2051 = 0;
V dl_2052 = default;
if (!(Truthy(T3_1872))) {
InvokeC(Arr(Arr(((V)(1.55)), ((V)(6D))), Arr(((V)(1.25)), ((V)(10D)))), "forEach", ref _mc1306[166], Fn((V _arrowThis2065, int _argc2053, V _a2055, V i_2059, V _a2057, V _a2058, V[] _rest2054) => {
MC[] _mc2067 = _mc;
IC[] _ic2066 = _ic;
V k_2062 = default;
V n_2064 = default;
{ V _t2060 = ListOf(_a2055);
{ V _t2061 = GetIdx(_t2060, 0D);
k_2062 = _t2061; }
{ V _t2063 = GetIdx(_t2060, 1D);
n_2064 = _t2063; }
}
Call(set_1050, V.Undef, GetK(GetC(E_993, "tailT", ref _ic2066[1083]), i_2059), ((V)("d")), Call(smoothD_33, V.Undef, InvokeC(sp3_1873, "slice", ref _mc2067[165], ((V)(0D)), n_2064)));
Call(set_1050, V.Undef, GetK(GetC(E_993, "tailT", ref _ic2066[1084]), i_2059), ((V)("stroke-width")), ((V)(H408((tw_1874 * ToNum(k_2062))))));
return default;
}, 2, "", true));
} else {
InvokeC(GetC(E_993, "tailT", ref _ic1074[1085]), "forEach", ref _mc1306[167], Fn((V _arrowThis2075, int _argc2068, V e_2074, V _a2071, V _a2072, V _a2073, V[] _rest2069) => {
return Call(set_1050, V.Undef, e_2074, ((V)("opacity")), ((V)(0D)));
}, 1, "", true));
}
r0_2048 = GetI(sp3_1873, 0);
r1_2049 = GetI(sp3_1873, 2);
dx_2050 = (ToNum(GetI(r1_2049, 0)) - ToNum(GetI(r0_2048, 0)));
dy_2051 = (ToNum(GetI(r1_2049, 1)) - ToNum(GetI(r0_2048, 1)));
dl_2052 = (((V)(Hypot(dx_2050, dy_2051))) is var _t2076 && Truthy(_t2076) ? _t2076 : ((V)(1D)));
Call(set_1050, V.Undef, GetC(E_993, "tailB", ref _ic1074[1086]), ((V)("cx")), ((V)(H408(ToNum(Add(GetI(r0_2048, 0), ((V)((((dx_2050 / ToNum(dl_2052)) * tw_1874) * 0.3)))))))));
Call(set_1050, V.Undef, GetC(E_993, "tailB", ref _ic1074[1087]), ((V)("cy")), ((V)(H408(ToNum(Add(GetI(r0_2048, 1), ((V)((((dy_2051 / ToNum(dl_2052)) * tw_1874) * 0.3)))))))));
Call(set_1050, V.Undef, GetC(E_993, "tailB", ref _ic1074[1088]), ((V)("rx")), ((V)(H408((tw_1874 * 1.12)))));
Call(set_1050, V.Undef, GetC(E_993, "tailB", ref _ic1074[1089]), ((V)("ry")), ((V)(H408((tw_1874 * 0.95)))));
Call(set_1050, V.Undef, GetC(E_993, "tailB", ref _ic1074[1090]), ((V)("opacity")), ((V)((Truthy(T3_1872) ? 0D : H408(H402((((-0.15) - cyb_1011) / 0.5)))))));
}
if (Truthy(GetC(D_991, "tail", ref _ic1074[1091]))) {
SetC(keys_1056, "tail", (Truthy(T3_1872) ? Call(bywZ_1049, V.Undef, ((V)(64D)), ((V)((-22D)))) : Call(bywZ_1049, V.Undef, ((V)(66D)), ((V)((-12D))))), ref _ic1074[1092]);
}
SetC(keys_1056, "collar", ((V)(1.5)), ref _ic1074[1093]);
if (Truthy(GetC(D_991, "mane", ref _ic1074[1094]))) {
SetC(keys_1056, "mane", ((V)((-30D))), ref _ic1074[1095]);
SetC(keys_1056, "maneF", ((V)(1.3)), ref _ic1074[1096]);
if (Truthy(GetC(E_993, "coat", ref _ic1074[1097]))) {
SetC(keys_1056, "coatB", ((V)(0.6)), ref _ic1074[1098]);
}
}
if (Truthy(GetC(D_991, "pup", ref _ic1074[1099]))) {
SetC(keys_1056, "pup", ((V)(12D)), ref _ic1074[1100]);
}
SetC(GetC(I_988, "W", ref _ic1074[1101]), "tail", GetIdx(sp3_1873, (ToNum(GetLen(sp3_1873)) - 1D)), ref _ic1074[1102]);
}
MZ_1057 = (GetC(D_991, "muzzle", ref _ic1074[1103]) is var _t2077 && Truthy(_t2077) ? _t2077 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D))));
Call(set_1050, V.Undef, GetC(E_993, "muzzle", ref _ic1074[1104]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "muzzle", ref _ic1074[1105]), face_1038));
Call(set_1050, V.Undef, GetC(E_993, "muzzle", ref _ic1074[1106]), ((V)("opacity")), ((V)(H408(ToNum(Call(zc_1042, V.Undef, GetI(MZ_1057, 0), GetI(MZ_1057, 1)))))));
if (Truthy(GetC(E_993, "tufts", ref _ic1074[1107]))) {
InvokeC(GetC(D_991, "tufts", ref _ic1074[1126]), "forEach", ref _mc1306[173], Fn((V _arrowThis2086, int _argc2078, V T_2084, V i_2085, V _a2082, V _a2083, V[] _rest2079) => {
MC[] _mc2136 = _mc;
IC[] _ic2116 = _ic;
V cx_2087 = default;
V cy_2088 = default;
double dx_2089 = 0;
double dy_2090 = 0;
double q_2091 = 0;
double z0_2092 = 0;
double th0_2093 = 0;
double thN_2094 = 0;
double th_2095 = 0;
double fxs_2096 = 0;
double lf_2097 = 0;
Tup C0_2098 = default;
double hr2_2099 = 0;
double c2_2100 = 0;
double s2_2101 = 0;
double ct_2102 = 0;
V el_2103 = default;
V eb_2104 = default;
V TM_2105 = default;
V td_2106 = default;
Tup Hc_2107 = default;
double dC_2108 = 0;
V tr_2109 = default;
double f_2110 = 0;
double rho_2111 = 0;
double Rg_2112 = 0;
double ky_2113 = 0;
double o1_2114 = 0;
{ V _t2115 = GetC(T_2084, "c", ref _ic2116[1108]);
{ V _t2117 = ListOf(_t2115);
{ V _t2118 = GetIdx(_t2117, 0D);
cx_2087 = _t2118; }
{ V _t2119 = GetIdx(_t2117, 1D);
cy_2088 = _t2119; }
} }
dx_2089 = (ToNum(cx_2087) - ToNum(HX_996));
dy_2090 = (ToNum(cy_2088) - ToNum(HY_997));
q_2091 = ((1D - ((dx_2089 / ToNum(SR_999)) * (dx_2089 / ToNum(SR_999)))) - ((dy_2090 / ToNum(SRY_1001)) * (dy_2090 / ToNum(SRY_1001))));
z0_2092 = (ToNum(SR_999) * System.Math.Sqrt(Max(0.02, q_2091)));
th0_2093 = FdLibm.Atan2(dx_2089, z0_2092);
thN_2094 = (th0_2093 * 0.55);
th_2095 = (th0_2093 + yh_1006);
fxs_2096 = ((0.64 + (0.36 * H404(FdLibm.Cos((thN_2094 + yh_1006)), 0D, 1D))) / (0.64 + (0.36 * FdLibm.Cos(thN_2094))));
lf_2097 = (1D + (ToNum((GetC(T_2084, "lift", ref _ic2116[1109]) is var _t2120 && Truthy(_t2120) ? _t2120 : ((V)(0D)))) / ToNum(SR_999)));
C0_2098 = ((lf_2097 > 1D) ? CallT(sph_1036, V.Undef, Add(HX_996, ((V)((dx_2089 * lf_2097)))), Add(HY_997, ((V)((dy_2090 * lf_2097)))), ((V)((z0_2092 * lf_2097)))) : CallT(sph_1036, V.Undef, cx_2087, cy_2088));
hr2_2099 = ((ToNum(GetC(P_989, "htilt", ref _ic2116[1110])) * D2R_11) * 0.6);
c2_2100 = FdLibm.Cos(hr2_2099);
s2_2101 = FdLibm.Sin(hr2_2099);
ct_2102 = FdLibm.Cos(th_2095);
el_2103 = GetK(GetC(E_993, "tufts", ref _ic2116[1111]), i_2085);
eb_2104 = GetK(GetC(E_993, "tuftsB", ref _ic2116[1112]), i_2085);
TM_2105 = FnTup((V _arrowThis2129, int _argc2121, V x_2127, V y_2128, V _a2125, V _a2126, V[] _rest2122) => {
double lx_2130 = 0;
double ly_2131 = 0;
lx_2130 = ((ToNum(x_2127) - ToNum(cx_2087)) * fxs_2096);
ly_2131 = (ToNum(y_2128) - ToNum(cy_2088));
return new Tup(((V)((ToNum(Add(C0_2098.Get(0), ((V)((lx_2130 * c2_2100))))) - (ly_2131 * s2_2101)))), Add(Add(C0_2098.Get(1), ((V)((lx_2130 * s2_2101)))), ((V)((ly_2131 * c2_2100)))));
return default;
}, 2, "", true);
td_2106 = Call(toD_32, V.Undef, GetK(GetC(R_992, "tufts", ref _ic2116[1113]), i_2085), TM_2105);
Call(set_1050, V.Undef, el_2103, ((V)("d")), td_2106);
Call(set_1050, V.Undef, eb_2104, ((V)("d")), td_2106);
SetK((GetC(I_988, "tuftMap", ref _ic2116[1114]) is var _t2132 && Truthy(_t2132) ? _t2132 : SetC(I_988, "tuftMap", Arr(), ref _ic2116[1115])), i_2085, TM_2105);
if (Truthy((GetC(E_993, "tuftsW", ref _ic2116[1116]) is var _t2133 && !Truthy(_t2133) ? _t2133 : GetK(GetC(E_993, "tuftsW", ref _ic2116[1117]), i_2085)))) {
V Wt_2134 = default;
Wt_2134 = GetC(T_2084, "white", ref _ic2116[1118]);
Call(set_1050, V.Undef, GetK(GetC(E_993, "tuftsW", ref _ic2116[1119]), i_2085), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2087, GetI(Wt_2134, 0)), Add(cy_2088, GetI(Wt_2134, 1)), GetI(Wt_2134, 2), GetI(Wt_2134, 2), ((V)(0D)), ((V)(10D))), TM_2105));
}
Hc_2107 = CallT(headT_1034, V.Undef, HX_996, HY_997);
dC_2108 = Hypot((ToNum(C0_2098.Get(0)) - ToNum(Hc_2107.Get(0))), (ToNum(C0_2098.Get(1)) - ToNum(Hc_2107.Get(1))));
tr_2109 = (GetC(T_2084, "r", ref _ic2116[1120]) is var _t2135 && Truthy(_t2135) ? _t2135 : ((V)(9.5)));
f_2110 = H402(((0.26 - ct_2102) / 0.52));
rho_2111 = ((dC_2108 - ToNum(tr_2109)) + ((f_2110 * 2D) * ToNum(tr_2109)));
Rg_2112 = 60D;
ky_2113 = (ToNum(SRY_1001) / ToNum(SR_999));
Call(set_1050, V.Undef, GetC(el_2103, "_g", ref _ic2116[1121]), ((V)("cx")), ((V)(H408(ToNum(Hc_2107.Get(0))))));
Call(set_1050, V.Undef, GetC(el_2103, "_g", ref _ic2116[1122]), ((V)("cy")), ((V)(H408(ToNum(Hc_2107.Get(1))))));
Call(set_1050, V.Undef, GetC(el_2103, "_g", ref _ic2116[1123]), ((V)("gradientTransform")), ((V)(JsStrBuf.Begin().S("translate(").N(H408(ToNum(Hc_2107.Get(0)))).S(" ").N(H408(ToNum(Hc_2107.Get(1)))).S(") scale(1 ").V(InvokeC(((V)(ky_2113)), "toFixed", ref _mc2136[168], ((V)(4D)))).S(") translate(").N(H408((-ToNum(Hc_2107.Get(0))))).S(" ").N(H408((-ToNum(Hc_2107.Get(1))))).S(")").End())));
o1_2114 = ((f_2110 > 0.001) ? H404((rho_2111 / Rg_2112), 0D, 1D) : 0D);
InvokeC(GetI(GetC(el_2103, "_s", ref _ic2116[1124]), 0), "setAttribute", ref _mc2136[170], ((V)("offset")), InvokeC(((V)(o1_2114)), "toFixed", ref _mc2136[169], ((V)(4D))));
InvokeC(GetI(GetC(el_2103, "_s", ref _ic2116[1125]), 1), "setAttribute", ref _mc2136[172], ((V)("offset")), InvokeC(((V)(((f_2110 > 0.001) ? H404(((rho_2111 + 1.8) / Rg_2112), 0D, 1D) : 0D))), "toFixed", ref _mc2136[171], ((V)(4D))));
Call(set_1050, V.Undef, el_2103, ((V)("opacity")), ((V)(1D)));
Call(set_1050, V.Undef, eb_2104, ((V)("opacity")), ((V)(H408(H402(((ct_2102 + 0.95) / 0.25))))));
return default;
}, 2, "", true));
}
InvokeC((GetC(E_993, "fx", ref _ic1074[1141]) is var _t2153 && Truthy(_t2153) ? _t2153 : Arr()), "forEach", ref _mc1306[174], Fn((V _arrowThis2145, int _argc2137, V el_2143, V i_2144, V _a2141, V _a2142, V[] _rest2138) => {
IC[] _ic2148 = _ic;
V fe_2146 = default;
V big_2147 = default;
fe_2146 = GetK(GetC(D_991, "faceExtra", ref _ic2148[1127]), i_2144);
big_2147 = (GetC(R_992, "fxBig", ref _ic2148[1128]) is var _t2149 && !Truthy(_t2149) ? _t2149 : GetK(GetC(R_992, "fxBig", ref _ic2148[1129]), i_2144));
Call(set_1050, V.Undef, el_2143, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_992, "fx", ref _ic2148[1130]), i_2144), (Truthy(GetC(fe_2146, "gloss", ref _ic2148[1133])) ? headT_1034 : (Truthy(GetC(fe_2146, "hug", ref _ic2148[1132])) ? hugF_1047 : (Truthy((big_2147 is var _t2150 && !Truthy(_t2150) ? _t2150 : (!(Truthy(GetC(fe_2146, "sph", ref _ic2148[1131]))) ? V.True : V.False))) ? wrapF_1040 : face_1038)))));
Call(set_1050, V.Undef, el_2143, ((V)("opacity")), ((V)(H408((ToNum((GetC(fe_2146, "op", ref _ic2148[1134]) is var _t2151 && Truthy(_t2151) ? _t2151 : ((V)(1D)))) * ToNum((Truthy(GetC(fe_2146, "gloss", ref _ic2148[1140])) ? ((V)(1D)) : (Truthy(GetC(fe_2146, "hug", ref _ic2148[1139])) ? Call(zc_1042, V.Undef, HX_996, GetI(GetK(GetC(R_992, "fxC", ref _ic2148[1135]), i_2144), 1)) : (Truthy((big_2147 is var _t2152 && !Truthy(_t2152) ? _t2152 : (!(Truthy(GetC(fe_2146, "sph", ref _ic2148[1138]))) ? V.True : V.False))) ? ((V)(1D)) : Call(zc_1042, V.Undef, GetI(GetK(GetC(R_992, "fxC", ref _ic2148[1136]), i_2144), 0), GetI(GetK(GetC(R_992, "fxC", ref _ic2148[1137]), i_2144), 1)))))))))));
return default;
}, 2, "", true));
Call(set_1050, V.Undef, GetC(E_993, "stripes", ref _ic1074[1142]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "stripes", ref _ic1074[1143]), face_1038));
Call(set_1050, V.Undef, GetC(E_993, "stripes", ref _ic1074[1144]), ((V)("opacity")), ((V)(H408(ToNum(Call(zc_1042, V.Undef, ((V)(50D)), ((V)(21D))))))));
Call(set_1050, V.Undef, GetC(E_993, "back", ref _ic1074[1145]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "back", ref _ic1074[1146]), FnTup((V _arrowThis2162, int _argc2154, V x_2160, V y_2161, V _a2158, V _a2159, V[] _rest2155) => {
return CallT(sph_1036, V.Undef, x_2160, y_2161, ((V)("b")));
}, 2, "", true)));
Call(set_1050, V.Undef, GetC(E_993, "back", ref _ic1074[1147]), ((V)("opacity")), ((V)(H408(ToNum(Call(zc_1042, V.Undef, (Truthy(GetC(D_991, "backAt", ref _ic1074[1149])) ? GetI(GetC(D_991, "backAt", ref _ic1074[1148]), 0) : ((V)(50D))), (Truthy(GetC(D_991, "backAt", ref _ic1074[1151])) ? GetI(GetC(D_991, "backAt", ref _ic1074[1150]), 1) : ((V)(23D))), ((V)("b"))))))));
if (Truthy(GetC(E_993, "snout", ref _ic1074[1152]))) {
V S0_2163 = default;
V la_2164 = default;
V lb_2165 = default;
V lc_2166 = default;
double dx_2167 = 0;
double dy_2168 = 0;
double q_2169 = 0;
V z0_2170 = default;
V pv_2171 = default;
V dep_2172 = default;
Tup C_2173 = default;
V ux_2174 = default;
V A_2175 = default;
double sv_2176 = 0;
double svv_2177 = 0;
V N0_2178 = default;
V nz_2179 = default;
double ny_2180 = 0;
Tup NC_2181 = default;
V na_2182 = default;
V nb_2183 = default;
V nc_2184 = default;
Tup HC_2185 = default;
S0_2163 = GetC(D_991, "snout", ref _ic1074[1153]);
{ V _t2186 = GetC(S0_2163, "r", ref _ic1074[1154]);
{ V _t2187 = ListOf(_t2186);
{ V _t2188 = GetIdx(_t2187, 0D);
la_2164 = _t2188; }
{ V _t2189 = GetIdx(_t2187, 1D);
lb_2165 = _t2189; }
{ V _t2190 = GetIdx(_t2187, 2D);
lc_2166 = _t2190; }
} }
dx_2167 = (ToNum(GetI(GetC(S0_2163, "c", ref _ic1074[1155]), 0)) - ToNum(HX_996));
dy_2168 = (ToNum(GetI(GetC(S0_2163, "c", ref _ic1074[1156]), 1)) - ToNum(HY_997));
q_2169 = ((1D - Pow((dx_2167 / ToNum(SR_999)), 2D)) - Pow((dy_2168 / ToNum(SRY_1001)), 2D));
z0_2170 = Add(((V)(((q_2169 > 0D) ? (ToNum(SR_999) * System.Math.Sqrt(q_2169)) : 0D))), (GetC(S0_2163, "out", ref _ic1074[1157]) is var _t2191 && Truthy(_t2191) ? _t2191 : ((V)(0D))));
pv_2171 = FnTup((V _arrowThis2201, int _argc2192, V x_2198, V y_2199, V z_2200, V _a2197, V[] _rest2193) => {
double z1_2202 = 0;
z1_2202 = (((-ToNum(x_2198)) * syh_1014) + (ToNum(z_2200) * cyh_1013));
return new Tup(((V)(((ToNum(x_2198) * cyh_1013) + (ToNum(z_2200) * syh_1014)))), ((V)(((ToNum(y_2199) * cp_1015) - ((z1_2202 * sp_1016) * KY_1002)))));
return default;
}, 3, "", true);
dep_2172 = Fn((V _arrowThis2212, int _argc2203, V x_2209, V y_2210, V z_2211, V _a2208, V[] _rest2204) => {
double z1_2213 = 0;
z1_2213 = (((-ToNum(x_2209)) * syh_1014) + (ToNum(z_2211) * cyh_1013));
return ((V)((((ToNum(y_2210) * sp_1016) / KY_1002) + (z1_2213 * cp_1015))));
return default;
}, 3, "", true);
C_2173 = CallT(pv_2171, V.Undef, ((V)(dx_2167)), ((V)(dy_2168)), z0_2170);
ux_2174 = (GetC(S0_2163, "tilt", ref _ic1074[1158]) is var _t2214 && Truthy(_t2214) ? _t2214 : ((V)(0D)));
A_2175 = Arr(Call(pv_2171, V.Undef, la_2164, ((V)(0D)), ((V)(0D))), Call(pv_2171, V.Undef, ((V)(0D)), lb_2165, ((V)(0D))), Call(pv_2171, V.Undef, ((V)(0D)), ((V)((ToNum(lb_2165) * ToNum(ux_2174)))), lc_2166));
sv_2176 = H402((ToNum(Add(Call(dep_2172, V.Undef, ((V)(dx_2167)), ((V)(dy_2168)), z0_2170), ((V)(5D)))) / 4.5));
svv_2177 = sv_2176;
if (Truthy(GetC(S0_2163, "occlude", ref _ic1074[1159]))) {
V bk_2215 = default;
bk_2215 = (LtN(Call(dep_2172, V.Undef, ((V)(dx_2167)), ((V)(dy_2168)), z0_2170), 0D) ? V.True : V.False);
svv_2177 = 1D;
if (!SEq(bk_2215, GetC(I_988, "snBk", ref _ic1074[1160]))) {
V els_2216 = default;
V hg_2217 = default;
SetC(I_988, "snBk", bk_2215, ref _ic1074[1161]);
els_2216 = InvokeC(Arr(GetC(E_993, "snoutJ", ref _ic1074[1163]), GetC(E_993, "snout", ref _ic1074[1164]), GetC(E_993, "snoutN", ref _ic1074[1165]), GetC(E_993, "snoutH", ref _ic1074[1166])), "filter", ref _mc1306[175], GV("Boolean", ref _ic1074[1162]));
hg_2217 = GetC(GetC(E_993, "skull", ref _ic1074[1167]), "parentNode", ref _ic1074[1168]);
if (Truthy((bk_2215 is var _t2218 && !Truthy(_t2218) ? _t2218 : (SEq(GetC(I_988, "snAnchor", ref _ic1074[1169]), V.Undef) ? V.True : V.False)))) {
SetC(I_988, "snAnchor", GetC(GetIdx(els_2216, (ToNum(GetLen(els_2216)) - 1D)), "nextSibling", ref _ic1074[1170]), ref _ic1074[1171]);
}
InvokeC(els_2216, "forEach", ref _mc1306[177], Fn((V _arrowThis2226, int _argc2219, V el_2225, V _a2222, V _a2223, V _a2224, V[] _rest2220) => {
MC[] _mc2229 = _mc;
IC[] _ic2227 = _ic;
return InvokeC(hg_2217, "insertBefore", ref _mc2229[176], el_2225, (Truthy(bk_2215) ? GetC(E_993, "skull", ref _ic2227[1172]) : (GetC(I_988, "snAnchor", ref _ic2227[1173]) is var _t2228 && Truthy(_t2228) ? _t2228 : V.Null)));
}, 1, "", true));
}
}
Call(set_1050, V.Undef, GetC(E_993, "snout", ref _ic1074[1174]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_996, C_2173.Get(0)), Add(HY_997, C_2173.Get(1)), A_2175), headT_1034));
Call(set_1050, V.Undef, GetC(E_993, "snout", ref _ic1074[1175]), ((V)("opacity")), ((V)(H408(svv_2177))));
if (Truthy(GetC(E_993, "snoutJ", ref _ic1074[1176]))) {
V J_2230 = default;
V ja_2231 = default;
V jb_2232 = default;
V jc_2233 = default;
double op_2234 = 0;
Tup JC_2235 = default;
V jt_2236 = default;
J_2230 = GetC(S0_2163, "jaw", ref _ic1074[1177]);
{ V _t2237 = GetC(J_2230, "r", ref _ic1074[1178]);
{ V _t2238 = ListOf(_t2237);
{ V _t2239 = GetIdx(_t2238, 0D);
ja_2231 = _t2239; }
{ V _t2240 = GetIdx(_t2238, 1D);
jb_2232 = _t2240; }
{ V _t2241 = GetIdx(_t2238, 2D);
jc_2233 = _t2241; }
} }
op_2234 = H404(ToNum(GetC(P_989, "open", ref _ic1074[1179])), 0D, 1D);
JC_2235 = CallT(pv_2171, V.Undef, ((V)(dx_2167)), ((V)(((dy_2168 + (ToNum(lb_2165) * 0.62)) + (op_2234 * ToNum((GetC(J_2230, "drop", ref _ic1074[1180]) is var _t2242 && Truthy(_t2242) ? _t2242 : ((V)(2.2)))))))), ((V)(((ToNum(z0_2170) - (ToNum(lc_2166) * 0.08)) - (op_2234 * 0.6)))));
jt_2236 = Add((GetC(J_2230, "tilt", ref _ic1074[1181]) is var _t2243 && Truthy(_t2243) ? _t2243 : ((V)(0D))), ((V)((op_2234 * ToNum((GetC(J_2230, "tiltOpen", ref _ic1074[1182]) is var _t2244 && Truthy(_t2244) ? _t2244 : ((V)(0.5))))))));
Call(set_1050, V.Undef, GetC(E_993, "snoutJ", ref _ic1074[1183]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_996, JC_2235.Get(0)), Add(HY_997, JC_2235.Get(1)), Arr(Call(pv_2171, V.Undef, ja_2231, ((V)(0D)), ((V)(0D))), Call(pv_2171, V.Undef, ((V)(0D)), jb_2232, ((V)(0D))), Call(pv_2171, V.Undef, ((V)(0D)), ((V)((ToNum(jc_2233) * ToNum(jt_2236)))), jc_2233))), headT_1034));
Call(set_1050, V.Undef, GetC(E_993, "snoutJ", ref _ic1074[1184]), ((V)("opacity")), ((V)(H408(svv_2177))));
}
N0_2178 = (GetC(S0_2163, "nose", ref _ic1074[1185]) is var _t2245 && Truthy(_t2245) ? _t2245 : Lit(ref _sh[17], _ln[17], Arr(((V)(2.5)), ((V)(2D)), ((V)(1.6)))));
nz_2179 = Add(z0_2170, ((V)((ToNum(lc_2166) * 0.9))));
ny_2180 = ((dy_2168 + ((ToNum(lb_2165) * ToNum(ux_2174)) * 0.9)) - (ToNum(lb_2165) * 0.12));
NC_2181 = CallT(pv_2171, V.Undef, ((V)(dx_2167)), ((V)(ny_2180)), nz_2179);
{ V _t2246 = GetC(N0_2178, "r", ref _ic1074[1186]);
{ V _t2247 = ListOf(_t2246);
{ V _t2248 = GetIdx(_t2247, 0D);
na_2182 = _t2248; }
{ V _t2249 = GetIdx(_t2247, 1D);
nb_2183 = _t2249; }
{ V _t2250 = GetIdx(_t2247, 2D);
nc_2184 = _t2250; }
} }
Call(set_1050, V.Undef, GetC(E_993, "snoutN", ref _ic1074[1187]), ((V)("d")), Call(toD_32, V.Undef, Call(ellAx1_38, V.Undef, Add(HX_996, NC_2181.Get(0)), Add(HY_997, NC_2181.Get(1)), Arr(Call(pv_2171, V.Undef, na_2182, ((V)(0D)), ((V)(0D))), Call(pv_2171, V.Undef, ((V)(0D)), nb_2183, ((V)(0D))), Call(pv_2171, V.Undef, ((V)(0D)), ((V)(0D)), nc_2184))), headT_1034));
Call(set_1050, V.Undef, GetC(E_993, "snoutN", ref _ic1074[1188]), ((V)("opacity")), ((V)(H408(svv_2177))));
HC_2185 = CallT(pv_2171, V.Undef, ((V)((dx_2167 - (ToNum(na_2182) * 0.35)))), ((V)((ny_2180 - (ToNum(nb_2183) * 0.4)))), Add(nz_2179, ((V)((ToNum(nc_2184) * 0.6)))));
Call(set_1050, V.Undef, GetC(E_993, "snoutH", ref _ic1074[1189]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(HX_996, HC_2185.Get(0)), Add(HY_997, HC_2185.Get(1)), ((V)((ToNum(na_2182) * 0.32))), ((V)((ToNum(nb_2183) * 0.26))), ((V)(0D)), ((V)(6D))), headT_1034));
Call(set_1050, V.Undef, GetC(E_993, "snoutH", ref _ic1074[1190]), ((V)("opacity")), ((V)(H408((Truthy(GetC(S0_2163, "occlude", ref _ic1074[1192])) ? (Truthy(GetC(I_988, "snBk", ref _ic1074[1191])) ? 0D : (0.75 * H402((ToNum(Add(Call(dep_2172, V.Undef, ((V)(dx_2167)), ((V)(dy_2168)), z0_2170), ((V)(2D)))) / 4D)))) : (sv_2176 * 0.75))))));
SetC(GetC(I_988, "W", ref _ic1074[1193]), "nose", Call(headT_1034, V.Undef, Add(HX_996, NC_2181.Get(0)), Add(HY_997, NC_2181.Get(1))), ref _ic1074[1194]);
}
NS0_1058 = (GetC(D_991, "nose", ref _ic1074[1195]) is var _t2251 && Truthy(_t2251) ? _t2251 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))));
Call(set_1050, V.Undef, GetC(E_993, "nose", ref _ic1074[1196]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "nose", ref _ic1074[1197]), face_1038));
Call(set_1050, V.Undef, GetC(E_993, "nose", ref _ic1074[1198]), ((V)("opacity")), ((V)(H408(ToNum(Call(zc_1042, V.Undef, GetI(NS0_1058, 0), GetI(NS0_1058, 1)))))));
if (Truthy(GetC(E_993, "noseHL", ref _ic1074[1199]))) {
Call(set_1050, V.Undef, GetC(E_993, "noseHL", ref _ic1074[1200]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "noseHL", ref _ic1074[1201]), face_1038));
Call(set_1050, V.Undef, GetC(E_993, "noseHL", ref _ic1074[1202]), ((V)("opacity")), ((V)(H408((0.7 * ToNum(Call(zc_1042, V.Undef, GetI(NS0_1058, 0), GetI(NS0_1058, 1))))))));
}
sm_1059 = H404(ToNum(GetC(P_989, "smile", ref _ic1074[1203])), 0D, 1D);
decal_1060 = Fn((V _arrowThis2261, int _argc2252, V F_2258, V cx_2259, V cy_2260, V _a2257, V[] _rest2253) => {
double e_2262 = 0;
double k_2263 = 0;
Tup C_2264 = default;
Tup a_2265 = default;
Tup b_2266 = default;
Tup c_2267 = default;
Tup d_2268 = default;
Tup h1_2269 = default;
Tup h2_2270 = default;
Tup h3_2271 = default;
Tup h4_2272 = default;
V mul_2273 = default;
V J_2274 = default;
V Hm_2275 = default;
V dt_2276 = default;
Tup m_2277 = default;
double e1_2278 = 0;
double f1_2279 = 0;
double g1_2280 = 0;
double k1_2281 = 0;
double q1_2282 = 0;
double q2_2283 = 0;
double a1_2284 = 0;
double a2_2285 = 0;
double th_2286 = 0;
double ph2_2287 = 0;
double s1_2288 = 0;
double s2_2289 = 0;
double cf_2290 = 0;
double sf_2291 = 0;
double ct_2292 = 0;
double st_2293 = 0;
Tup M_2294 = default;
e_2262 = 0.5;
k_2263 = (1D / (2D * e_2262));
C_2264 = CallT(F_2258, V.Undef, cx_2259, cy_2260);
a_2265 = CallT(F_2258, V.Undef, Add(cx_2259, ((V)(e_2262))), cy_2260);
b_2266 = CallT(F_2258, V.Undef, ((V)((ToNum(cx_2259) - e_2262))), cy_2260);
c_2267 = CallT(F_2258, V.Undef, cx_2259, Add(cy_2260, ((V)(e_2262))));
d_2268 = CallT(F_2258, V.Undef, cx_2259, ((V)((ToNum(cy_2260) - e_2262))));
h1_2269 = CallT(headT_1034, V.Undef, Add(cx_2259, ((V)(e_2262))), cy_2260);
h2_2270 = CallT(headT_1034, V.Undef, ((V)((ToNum(cx_2259) - e_2262))), cy_2260);
h3_2271 = CallT(headT_1034, V.Undef, cx_2259, Add(cy_2260, ((V)(e_2262))));
h4_2272 = CallT(headT_1034, V.Undef, cx_2259, ((V)((ToNum(cy_2260) - e_2262))));
mul_2273 = Fn((V _arrowThis2303, int _argc2295, V A_2301, V B_2302, V _a2299, V _a2300, V[] _rest2296) => {
return Arr(((V)(((ToNum(GetI(A_2301, 0)) * ToNum(GetI(B_2302, 0))) + (ToNum(GetI(A_2301, 1)) * ToNum(GetI(B_2302, 2)))))), ((V)(((ToNum(GetI(A_2301, 0)) * ToNum(GetI(B_2302, 1))) + (ToNum(GetI(A_2301, 1)) * ToNum(GetI(B_2302, 3)))))), ((V)(((ToNum(GetI(A_2301, 2)) * ToNum(GetI(B_2302, 0))) + (ToNum(GetI(A_2301, 3)) * ToNum(GetI(B_2302, 2)))))), ((V)(((ToNum(GetI(A_2301, 2)) * ToNum(GetI(B_2302, 1))) + (ToNum(GetI(A_2301, 3)) * ToNum(GetI(B_2302, 3)))))));
}, 2, "", true);
J_2274 = Arr(((V)(((ToNum(a_2265.Get(0)) - ToNum(b_2266.Get(0))) * k_2263))), ((V)(((ToNum(c_2267.Get(0)) - ToNum(d_2268.Get(0))) * k_2263))), ((V)(((ToNum(a_2265.Get(1)) - ToNum(b_2266.Get(1))) * k_2263))), ((V)(((ToNum(c_2267.Get(1)) - ToNum(d_2268.Get(1))) * k_2263))));
Hm_2275 = Arr(((V)(((ToNum(h1_2269.Get(0)) - ToNum(h2_2270.Get(0))) * k_2263))), ((V)(((ToNum(h3_2271.Get(0)) - ToNum(h4_2272.Get(0))) * k_2263))), ((V)(((ToNum(h1_2269.Get(1)) - ToNum(h2_2270.Get(1))) * k_2263))), ((V)(((ToNum(h3_2271.Get(1)) - ToNum(h4_2272.Get(1))) * k_2263))));
dt_2276 = (((V)(((ToNum(GetI(Hm_2275, 0)) * ToNum(GetI(Hm_2275, 3))) - (ToNum(GetI(Hm_2275, 1)) * ToNum(GetI(Hm_2275, 2)))))) is var _t2304 && Truthy(_t2304) ? _t2304 : ((V)(1D)));
m_2277 = CallT(mul_2273, V.Undef, Arr(((V)((ToNum(GetI(Hm_2275, 3)) / ToNum(dt_2276)))), ((V)(((-ToNum(GetI(Hm_2275, 1))) / ToNum(dt_2276)))), ((V)(((-ToNum(GetI(Hm_2275, 2))) / ToNum(dt_2276)))), ((V)((ToNum(GetI(Hm_2275, 0)) / ToNum(dt_2276))))), J_2274);
e1_2278 = (ToNum(Add(m_2277.Get(0), m_2277.Get(3))) / 2D);
f1_2279 = ((ToNum(m_2277.Get(0)) - ToNum(m_2277.Get(3))) / 2D);
g1_2280 = (ToNum(Add(m_2277.Get(2), m_2277.Get(1))) / 2D);
k1_2281 = ((ToNum(m_2277.Get(2)) - ToNum(m_2277.Get(1))) / 2D);
q1_2282 = Hypot(e1_2278, k1_2281);
q2_2283 = Hypot(f1_2279, g1_2280);
a1_2284 = FdLibm.Atan2(g1_2280, f1_2279);
a2_2285 = FdLibm.Atan2(k1_2281, e1_2278);
th_2286 = ((a2_2285 - a1_2284) / 2D);
ph2_2287 = ((a2_2285 + a1_2284) / 2D);
s1_2288 = Min((q1_2282 + q2_2283), 1D);
s2_2289 = (Sign((q1_2282 - q2_2283)) * Min(System.Math.Abs((q1_2282 - q2_2283)), 1D));
cf_2290 = FdLibm.Cos(ph2_2287);
sf_2291 = FdLibm.Sin(ph2_2287);
ct_2292 = FdLibm.Cos(th_2286);
st_2293 = FdLibm.Sin(th_2286);
M_2294 = CallT(mul_2273, V.Undef, Hm_2275, Call(mul_2273, V.Undef, Arr(((V)((cf_2290 * s1_2288))), ((V)(((-sf_2291) * s2_2289))), ((V)((sf_2291 * s1_2288))), ((V)((cf_2290 * s2_2289)))), Arr(((V)(ct_2292)), ((V)((-st_2293))), ((V)(st_2293)), ((V)(ct_2292)))));
return FnTup((V _arrowThis2313, int _argc2305, V x_2311, V y_2312, V _a2309, V _a2310, V[] _rest2306) => {
double u_2314 = 0;
double v_2315 = 0;
u_2314 = (ToNum(x_2311) - ToNum(cx_2259));
v_2315 = (ToNum(y_2312) - ToNum(cy_2260));
return new Tup(Add(Add(C_2264.Get(0), ((V)((ToNum(M_2294.Get(0)) * u_2314)))), ((V)((ToNum(M_2294.Get(1)) * v_2315)))), Add(Add(C_2264.Get(1), ((V)((ToNum(M_2294.Get(2)) * u_2314)))), ((V)((ToNum(M_2294.Get(3)) * v_2315)))));
return default;
}, 2, "", true);
return default;
}, 3, "", true);
CK_1061 = (GetC(D_991, "cheekR", ref _ic1074[1204]) is var _t2316 && Truthy(_t2316) ? _t2316 : Arr(((V)(4D)), ((V)(2.6))));
InvokeC((GetC(D_991, "cheeks", ref _ic1074[1210]) is var _t2333 && Truthy(_t2333) ? _t2333 : Arr(Arr(((V)(33D)), ((V)(56D))), Arr(((V)(67D)), ((V)(56D))))), "forEach", ref _mc1306[178], Fn((V _arrowThis2329, int _argc2317, V _a2319, V i_2323, V _a2321, V _a2322, V[] _rest2318) => {
IC[] _ic2332 = _ic;
double cy_2330 = 0;
double pk_2331 = 0;
V cx_2326 = default;
V cy0_2328 = default;
{ V _t2324 = ListOf(_a2319);
{ V _t2325 = GetIdx(_t2324, 0D);
cx_2326 = _t2325; }
{ V _t2327 = GetIdx(_t2324, 1D);
cy0_2328 = _t2327; }
}
cy_2330 = (ToNum(cy0_2328) - (sm_1059 * 0.6));
pk_2331 = (1D + (Max(0D, pf_1051) * 0.35));
Call(set_1050, V.Undef, GetK(GetC(E_993, "cheeks", ref _ic2332[1205]), i_2323), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2326, ((V)((((Truthy(i_2323) ? 1D : (-1D)) * Max(0D, pf_1051)) * 1.2)))), ((V)(cy_2330)), ((V)(((ToNum(GetI(CK_1061, 0)) * (1D + (sm_1059 * 0.08))) * pk_2331))), ((V)((ToNum(GetI(CK_1061, 1)) * pk_2331))), ((V)(0D)), ((V)(8D))), (Truthy(GetC(D_991, "hugCheeks", ref _ic2332[1206])) ? Call(decal_1060, V.Undef, hugF_1047, cx_2326, ((V)(cy_2330))) : face_1038)));
Call(set_1050, V.Undef, GetK(GetC(E_993, "cheeks", ref _ic2332[1207]), i_2323), ((V)("opacity")), ((V)(H408((H404((((0.5 + (H404(ToNum(GetC(P_989, "blush", ref _ic2332[1208])), 0D, 1D) * 0.45)) + (Max(0D, pf_1051) * 0.25)) + (rd_1054 * 0.3)), 0D, 1D) * ToNum(Call(zc_1042, V.Undef, (Truthy(GetC(D_991, "hugCheeks", ref _ic2332[1209])) ? HX_996 : cx_2326), ((V)(cy_2330)))))))));
return default;
}, 2, "", true));
ox_1062 = (ToNum(GetC(P_989, "lx", ref _ic1074[1211])) * 2.6);
oy_1063 = (ToNum(GetC(P_989, "ly", ref _ic1074[1212])) * 2.2);
ws_1064 = (1D + (H404(ToNum(GetC(P_989, "wide", ref _ic1074[1213])), 0D, 1D) * 0.22));
h_1065 = H404(ToNum(GetC(P_989, "hap", ref _ic1074[1214])), 0D, 1D);
qz_1066 = H404(ToNum(GetC(P_989, "sqz", ref _ic1074[1215])), 0D, 1D);
cr_1067 = (H404(ToNum(GetC(P_989, "cross", ref _ic1074[1216])), 0D, 1D) * 1.8);
ty_1068 = H404(ToNum(GetC(P_989, "teary", ref _ic1074[1217])), 0D, 1D);
SetC(I_988, "eyeW", Arr(), ref _ic1074[1218]);
InvokeC(GetC(D_991, "eyes", ref _ic1074[1241]), "forEach", ref _mc1306[180], Fn((V _arrowThis2346, int _argc2334, V _a2336, V i_2340, V _a2338, V _a2339, V[] _rest2335) => {
MC[] _mc2382 = _mc;
IC[] _ic2360 = _ic;
double c_2347 = 0;
double dir_2348 = 0;
V cx_2349 = default;
double cy_2350 = 0;
double r_2351 = 0;
V o_2352 = default;
V face_2353 = default;
double sl_2354 = 0;
double @out_2355 = 0;
V eD_2356 = default;
double ha_2357 = 0;
double hk_2358 = 0;
double hd_2359 = 0;
V ex_2343 = default;
V ey_2345 = default;
{ V _t2341 = ListOf(_a2336);
{ V _t2342 = GetIdx(_t2341, 0D);
ex_2343 = _t2342; }
{ V _t2344 = GetIdx(_t2341, 1D);
ey_2345 = _t2344; }
}
c_2347 = (H404(Max(ToNum(GetC(P_989, "close", ref _ic2360[1219])), ToNum((Truthy(i_2340) ? GetC(P_989, "winkR", ref _ic2360[1220]) : GetC(P_989, "winkL", ref _ic2360[1221])))), 0D, 1D) * (1D - H402((h_1065 * 1.6))));
dir_2348 = (Truthy(i_2340) ? (-1D) : 1D);
cx_2349 = Add(Add(ex_2343, ((V)(ox_1062))), ((V)((dir_2348 * cr_1067))));
cy_2350 = (ToNum(Add(ey_2345, ((V)(oy_1063)))) - (h_1065 * 0.8));
r_2351 = (ToNum(GetC(D_991, "eyeR", ref _ic2360[1222])) * ws_1064);
o_2352 = GetK(GetC(E_993, "eyes", ref _ic2360[1223]), i_2340);
face_2353 = (Truthy(((GetC(D_991, "eyeDome", ref _ic2360[1225]) is var _t2361 && !Truthy(_t2361) ? _t2361 : GetC(I_988, "tuftMap", ref _ic2360[1226])) is var _t2362 && !Truthy(_t2362) ? _t2362 : GetK(GetC(I_988, "tuftMap", ref _ic2360[1227]), i_2340))) ? GetK(GetC(I_988, "tuftMap", ref _ic2360[1224]), i_2340) : face0_1039);
sl_2354 = (H404(ToNum(GetC(P_989, "sl", ref _ic2360[1228])), 0D, 1D) * 0.32);
@out_2355 = (Truthy(i_2340) ? 1D : (-1D));
eD_2356 = Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, cx_2349, ((V)(cy_2350)), ((V)(r_2351)), ((V)(r_2351)), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis2371, int _argc2363, V x_2369, V y_2370, V _a2367, V _a2368, V[] _rest2364) => {
double dy_2372 = 0;
double ce_2373 = 0;
V X_2374 = default;
double Y_2375 = 0;
dy_2372 = (ToNum(y_2370) - cy_2350);
ce_2373 = H404((c_2347 + (sl_2354 * (0.5 + (((0.5 * @out_2355) * (ToNum(x_2369) - ToNum(cx_2349))) / r_2351)))), 0D, 1D);
X_2374 = x_2369;
Y_2375 = (cy_2350 + (dy_2372 * ((dy_2372 < 0D) ? (1D - (2D * ce_2373)) : (1D - (2D * h_1065)))));
if ((qz_1066 > 0D)) {
double cu_2376 = 0;
double u_2377 = 0;
cu_2376 = H404(((ToNum(x_2369) - ToNum(cx_2349)) / r_2351), (-1D), 1D);
u_2377 = ((dir_2348 > 0D) ? ((cu_2376 + 1D) / 2D) : ((1D - cu_2376) / 2D));
X_2374 = Call(lerp_15, V.Undef, X_2374, Add(cx_2349, ((V)(((dir_2348 * ((-0.8) + (u_2377 * 1.4))) * r_2351)))), ((V)(qz_1066)));
Y_2375 = H2378(Y_2375, (cy_2350 + (((Sign(dy_2372) * (1D - u_2377)) * 0.6) * r_2351)), qz_1066);
}
return CallT(face_2353, V.Undef, X_2374, ((V)(Y_2375)));
return default;
}, 2, "", true));
Call(set_1050, V.Undef, GetC(o_2352, "e", ref _ic2360[1229]), ((V)("d")), eD_2356);
Call(set_1050, V.Undef, GetC(o_2352, "clip", ref _ic2360[1230]), ((V)("d")), eD_2356);
Call(set_1050, V.Undef, GetC(o_2352, "e", ref _ic2360[1231]), ((V)("stroke-width")), ((V)(H408((1.3 * Max(H402(((c_2347 - 0.5) / 0.45)), H402(((h_1065 - 0.5) / 0.45)), H402((qz_1066 * 1.6))))))));
ha_2357 = (((1D - H402(((c_2347 - 0.4) / 0.25))) * (1D - H402(((h_1065 - 0.12) / 0.3)))) * (1D - H402((qz_1066 * 2.5))));
hk_2358 = (ws_1064 * (1D + (ty_1068 * 0.4)));
hd_2359 = ((c_2347 * r_2351) * 0.7);
Call(set_1050, V.Undef, GetC(o_2352, "h1", ref _ic2360[1232]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, ((V)((ToNum(cx_2349) - (1.7 * ws_1064)))), ((V)(((cy_2350 - (1.9 * ws_1064)) + hd_2359))), ((V)((1.8 * hk_2358))), ((V)((1.8 * hk_2358))), ((V)(0D)), ((V)(6D))), face_2353));
Call(set_1050, V.Undef, GetC(o_2352, "h2", ref _ic2360[1233]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, Add(cx_2349, ((V)((1.8 * ws_1064)))), ((V)((cy_2350 + (1.6 * ws_1064)))), ((V)((0.7 * hk_2358))), ((V)((0.7 * hk_2358))), ((V)(0D)), ((V)(6D))), face_2353));
Call(set_1050, V.Undef, GetC(o_2352, "tp", ref _ic2360[1234]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, cx_2349, ((V)((cy_2350 + (r_2351 * 0.8)))), ((V)(r_2351)), ((V)((r_2351 * 0.42))), ((V)(0D)), ((V)(8D))), face_2353));
Call(set_1050, V.Undef, GetC(o_2352, "tp", ref _ic2360[1235]), ((V)("opacity")), ((V)(H408((((ty_1068 * 0.85) * (1D - qz_1066)) * (1D - H402((c_2347 * 1.5))))))));
Call(set_1050, V.Undef, GetC(o_2352, "h1", ref _ic2360[1236]), ((V)("opacity")), ((V)(H408(ha_2357))));
Call(set_1050, V.Undef, GetC(o_2352, "h2", ref _ic2360[1237]), ((V)("opacity")), ((V)(H408((ha_2357 * 0.9)))));
Call(set_1050, V.Undef, GetC(o_2352, "g", ref _ic2360[1238]), ((V)("opacity")), ((V)(H408(ToNum(Call(zc_1042, V.Undef, cx_2349, ((V)(cy_2350))))))));
PushC(GetC(I_988, "eyeW", ref _ic2360[1239]), ref _mc2382[179], Call(face_2353, V.Undef, cx_2349, ((V)(cy_2350))));
SetK(GetC(I_988, "W", ref _ic2360[1240]), ((V)((Truthy(i_2340) ? "eyeR" : "eyeL"))), Call(face_2353, V.Undef, cx_2349, ((V)(cy_2350))));
return default;
}, 2, "", true));
{
V MX0_2383 = default;
V MY0_2384 = default;
V MH0_2385 = default;
V mk0_2386 = default;
double op_2387 = 0;
double fr_2388 = 0;
double mw_2389 = 0;
double hw_2390 = 0;
V y0_2391 = default;
double d_2392 = 0;
double ym_2393 = 0;
V lip_2394 = default;
V mv_2395 = default;
double tg_2396 = 0;
{ V _t2397 = (GetC(D_991, "mouth", ref _ic1074[1242]) is var _t2398 && Truthy(_t2398) ? _t2398 : Arr(((V)(50D)), ((V)(58D)), ((V)(3.5))));
{ V _t2399 = ListOf(_t2397);
{ V _t2400 = GetIdx(_t2399, 0D);
MX0_2383 = _t2400; }
{ V _t2401 = GetIdx(_t2399, 1D);
MY0_2384 = _t2401; }
{ V _t2402 = GetIdx(_t2399, 2D);
MH0_2385 = _t2402; }
} }
mk0_2386 = (!GetC(D_991, "mouthD", ref _ic1074[1244]).IsNullish ? GetC(D_991, "mouthD", ref _ic1074[1243]) : ((V)((ToNum(MH0_2385) / 3.5))));
op_2387 = H404(ToNum(GetC(P_989, "open", ref _ic1074[1245])), 0D, 1D);
fr_2388 = H404(ToNum(GetC(P_989, "frown", ref _ic1074[1246])), 0D, 1D);
mw_2389 = (ToNum(GetC(P_989, "mw", ref _ic1074[1247])) * (1D + (sm_1059 * 0.12)));
hw_2390 = ((ToNum(MH0_2385) * mw_2389) * (1D + (op_2387 * 0.3)));
y0_2391 = Add(MY0_2384, ((V)(((((-sm_1059) * 0.5) + (fr_2388 * 1.3)) * ToNum(mk0_2386)))));
d_2392 = ((((2.3 * (1D + (sm_1059 * 0.45))) - (fr_2388 * 4D)) * (1D - (op_2387 * 0.55))) * ToNum(mk0_2386));
ym_2393 = (ToNum(MY0_2384) - ((fr_2388 * 0.2) * ToNum(mk0_2386)));
lip_2394 = ((V)((Truthy(GetC(D_991, "mouthOne", ref _ic1074[1248])) ? JsStrBuf.Begin().S("M").N(H408((ToNum(MX0_2383) - hw_2390))).S(" ").N(H408(ToNum(y0_2391))).S(" Q").N(H408(ToNum(MX0_2383))).S(" ").N(H408(ToNum(Add(y0_2391, ((V)((d_2392 * 2.2))))))).S(" ").N(H408(ToNum(Add(MX0_2383, ((V)(hw_2390)))))).S(" ").N(H408(ToNum(y0_2391))).End() : JsStrBuf.Begin().S("M").N(H408((ToNum(MX0_2383) - hw_2390))).S(" ").N(H408(ToNum(y0_2391))).S(" Q").N(H408((ToNum(MX0_2383) - (hw_2390 / 2D)))).S(" ").N(H408(ToNum(Add(y0_2391, ((V)(d_2392)))))).S(" ").N(H408(ToNum(MX0_2383))).S(" ").N(H408(ym_2393)).S(" Q").N(H408(ToNum(Add(MX0_2383, ((V)((hw_2390 / 2D))))))).S(" ").N(H408((ym_2393 + d_2392))).S(" ").N(H408(ToNum(Add(MX0_2383, ((V)(hw_2390)))))).S(" ").N(H408(ToNum(y0_2391))).End())));
mv_2395 = Call(zc_1042, V.Undef, MX0_2383, MY0_2384);
Call(set_1050, V.Undef, GetC(E_993, "mouth", ref _ic1074[1249]), ((V)("d")), Call(toD_32, V.Undef, Call(parsePath_26, V.Undef, lip_2394), face_1038));
Call(set_1050, V.Undef, GetC(E_993, "mouth", ref _ic1074[1250]), ((V)("opacity")), ((V)(H408(ToNum(mv_2395)))));
if ((op_2387 > 0.03)) {
Call(set_1050, V.Undef, GetC(E_993, "mopen", ref _ic1074[1251]), ((V)("d")), Call(toD_32, V.Undef, Call(parsePath_26, V.Undef, ((V)(JsStrBuf.Begin().V(lip_2394).S(" C").N(H408(ToNum(Add(MX0_2383, ((V)(hw_2390)))))).S(" ").N(H408(ToNum(Add(y0_2391, ((V)(((op_2387 * 8D) * ToNum(mk0_2386)))))))).S(" ").N(H408((ToNum(MX0_2383) - hw_2390))).S(" ").N(H408(ToNum(Add(y0_2391, ((V)(((op_2387 * 8D) * ToNum(mk0_2386)))))))).S(" ").N(H408((ToNum(MX0_2383) - hw_2390))).S(" ").N(H408(ToNum(y0_2391))).S("Z").End()))), face_1038));
Call(set_1050, V.Undef, GetC(E_993, "tongue", ref _ic1074[1252]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, MX0_2383, Add(y0_2391, ((V)(((op_2387 * 4.2) * ToNum(mk0_2386))))), ((V)((((2.3 * op_2387) * mw_2389) * ToNum(mk0_2386)))), ((V)(((1.4 * op_2387) * ToNum(mk0_2386)))), ((V)(0D)), ((V)(8D))), face_1038));
Call(set_1050, V.Undef, GetC(E_993, "mopen", ref _ic1074[1253]), ((V)("opacity")), ((V)(H408(ToNum(mv_2395)))));
Call(set_1050, V.Undef, GetC(E_993, "tongue", ref _ic1074[1254]), ((V)("opacity")), ((V)(H408(ToNum(mv_2395)))));
} else {
Call(set_1050, V.Undef, GetC(E_993, "mopen", ref _ic1074[1255]), ((V)("opacity")), ((V)(0D)));
Call(set_1050, V.Undef, GetC(E_993, "tongue", ref _ic1074[1256]), ((V)("opacity")), ((V)(0D)));
}
tg_2396 = H404(ToNum(GetC(P_989, "tongue", ref _ic1074[1257])), 0D, 1D);
Call(set_1050, V.Undef, GetC(E_993, "tout", ref _ic1074[1258]), ((V)("opacity")), ((V)(H408((ToNum(mv_2395) * H402((tg_2396 * 3D)))))));
if ((tg_2396 > 0.02)) {
Call(set_1050, V.Undef, GetC(E_993, "tout", ref _ic1074[1259]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, MX0_2383, Add(y0_2391, ((V)(((1.3 + (tg_2396 * 1.9)) * ToNum(mk0_2386))))), ((V)(((2.2 * (1D + (tg_2396 * 0.15))) * ToNum(mk0_2386)))), ((V)(((1D + (tg_2396 * 1.7)) * ToNum(mk0_2386)))), ((V)(0D)), ((V)(8D))), face_1038));
}
}
{
V M0_2403 = default;
V N0_2404 = default;
M0_2403 = (GetC(D_991, "mouth", ref _ic1074[1260]) is var _t2405 && Truthy(_t2405) ? _t2405 : Arr(((V)(50D)), ((V)(58D))));
N0_2404 = (GetC(D_991, "nose", ref _ic1074[1261]) is var _t2406 && Truthy(_t2406) ? _t2406 : Arr(((V)(50D)), ((V)(54D))));
SetC(GetC(I_988, "W", ref _ic1074[1262]), "mouth", Call(face_1038, V.Undef, GetI(M0_2403, 0), GetI(M0_2403, 1)), ref _ic1074[1263]);
if (!(Truthy(GetC(D_991, "snout", ref _ic1074[1264])))) {
SetC(GetC(I_988, "W", ref _ic1074[1265]), "nose", Call(face_1038, V.Undef, GetI(N0_2404, 0), GetI(N0_2404, 1)), ref _ic1074[1266]);
}
}
SetC(GetC(I_988, "W", ref _ic1074[1267]), "body", Call(glob_1028, V.Undef, ((V)(50D)), ((V)(78D))), ref _ic1074[1268]);
SetC(GetC(I_988, "W", ref _ic1074[1269]), "belly", Call(glob_1028, V.Undef, ((V)(50D)), ((V)(83D))), ref _ic1074[1270]);
SetC(GetC(I_988, "W", ref _ic1074[1271]), "sideL", Call(glob_1028, V.Undef, ((V)(30D)), ((V)(78D))), ref _ic1074[1272]);
SetC(GetC(I_988, "W", ref _ic1074[1273]), "sideR", Call(glob_1028, V.Undef, ((V)(70D)), ((V)(78D))), ref _ic1074[1274]);
wk_1069 = H404(ToNum((GetC(P_989, "wsk", ref _ic1074[1275]) is var _t2407 && Truthy(_t2407) ? _t2407 : ((V)(0D)))), 0D, 1D);
wFold_1070 = Fn((V _arrowThis2416, int _argc2408, V w_2414, V sg_2415, V _a2412, V _a2413, V[] _rest2409) => {
MC[] _mc2447 = _mc;
IC[] _ic2422 = _ic;
V r0_2417 = default;
double a_2418 = 0;
double ca_2419 = 0;
double sa_2420 = 0;
double k_2421 = 0;
r0_2417 = GetI(GetC(GetI(w_2414, 0), "p", ref _ic2422[1276]), 0);
a_2418 = ((0.34 * wk_1069) * ToNum(sg_2415));
ca_2419 = FdLibm.Cos(a_2418);
sa_2420 = FdLibm.Sin(a_2418);
k_2421 = (1D - (0.5 * wk_1069));
return InvokeC(w_2414, "map", ref _mc2447[182], Fn((V _arrowThis2430, int _argc2423, V g_2429, V _a2426, V _a2427, V _a2428, V[] _rest2424) => {
MC[] _mc2446 = _mc;
IC[] _ic2431 = _ic;
return (SEqS(GetC(g_2429, "c", ref _ic2431[1279]), "Z") ? g_2429 : Lit(ref _sh[18], _ln[18], GetC(g_2429, "c", ref _ic2431[1277]), InvokeC(GetC(g_2429, "p", ref _ic2431[1278]), "map", ref _mc2446[181], FnTup((V _arrowThis2443, int _argc2432, V _a2434, V _a2435, V _a2436, V _a2437, V[] _rest2433) => {
double dx_2444 = 0;
double dy_2445 = 0;
V x_2440 = default;
V y_2442 = default;
{ V _t2438 = ListOf(_a2434);
{ V _t2439 = GetIdx(_t2438, 0D);
x_2440 = _t2439; }
{ V _t2441 = GetIdx(_t2438, 1D);
y_2442 = _t2441; }
}
dx_2444 = ((ToNum(x_2440) - ToNum(GetI(r0_2417, 0))) * k_2421);
dy_2445 = ((ToNum(y_2442) - ToNum(GetI(r0_2417, 1))) * k_2421);
return new Tup(((V)((ToNum(Add(GetI(r0_2417, 0), ((V)((dx_2444 * ca_2419))))) - (dy_2445 * sa_2420)))), Add(Add(GetI(r0_2417, 1), ((V)((dx_2444 * sa_2420)))), ((V)((dy_2445 * ca_2419)))));
return default;
}, 1, "", true))));
}, 1, "", true));
return default;
}, 2, "", true);
InvokeC(GetC(R_992, "wh", ref _ic1074[1282]), "forEach", ref _mc1306[183], Fn((V _arrowThis2456, int _argc2448, V w_2454, V i_2455, V _a2452, V _a2453, V[] _rest2449) => {
IC[] _ic2459 = _ic;
double sd_2457 = 0;
double far_2458 = 0;
sd_2457 = (LtN(i_2455, 2D) ? (-1D) : 1D);
far_2458 = (1D - H402((((syh_1014 * sd_2457) - 0.06) / 0.22)));
Call(set_1050, V.Undef, GetK(GetC(E_993, "wh", ref _ic2459[1280]), i_2455), ((V)("d")), Call(toD_32, V.Undef, ((wk_1069 > 0.01) ? Call(wFold_1070, V.Undef, w_2454, ((V)(((SEqN(i_2455, 0D) || SEqN(i_2455, 3D)) ? 1D : (-1D))))) : w_2454), face_1038));
Call(set_1050, V.Undef, GetK(GetC(E_993, "wh", ref _ic2459[1281]), i_2455), ((V)("opacity")), ((V)(H408(((0.8 * ToNum(Call(zc_1042, V.Undef, ((V)((LtN(i_2455, 2D) ? 36D : 64D))), ((V)(56D))))) * far_2458)))));
return default;
}, 2, "", true));
if (Truthy((GetC(E_993, "spots3", ref _ic1074[1283]) is var _t2460 && !Truthy(_t2460) ? _t2460 : GetC(D_991, "body3", ref _ic1074[1284])))) {
V bx_2461 = default;
V by_2462 = default;
V bz_2463 = default;
V brx_2464 = default;
V bry_2465 = default;
V brz_2466 = default;
double t3_2467 = 0;
double c3_2468 = 0;
double s3_2469 = 0;
JsStrBuf dd_2470 = null;
{ V _t2471 = GetC(GetC(D_991, "body3", ref _ic1074[1285]), "c", ref _ic1074[1286]);
{ V _t2472 = ListOf(_t2471);
{ V _t2473 = GetIdx(_t2472, 0D);
bx_2461 = _t2473; }
{ V _t2474 = GetIdx(_t2472, 1D);
by_2462 = _t2474; }
{ V _t2475 = GetIdx(_t2472, 2D);
bz_2463 = _t2475; }
} }
{ V _t2476 = GetC(GetC(D_991, "body3", ref _ic1074[1287]), "r", ref _ic1074[1288]);
{ V _t2477 = ListOf(_t2476);
{ V _t2478 = GetIdx(_t2477, 0D);
brx_2464 = _t2478; }
{ V _t2479 = GetIdx(_t2477, 1D);
bry_2465 = _t2479; }
{ V _t2480 = GetIdx(_t2477, 2D);
brz_2466 = _t2480; }
} }
t3_2467 = (ToNum((GetC(GetC(D_991, "body3", ref _ic1074[1289]), "tilt", ref _ic1074[1290]) is var _t2481 && Truthy(_t2481) ? _t2481 : ((V)(0D)))) * D2R_11);
c3_2468 = FdLibm.Cos(t3_2467);
s3_2469 = FdLibm.Sin(t3_2467);
dd_2470 = new JsStrBuf("");
InvokeC(GetC(GetC(D_991, "spots3", ref _ic1074[1291]), "pts", ref _ic1074[1292]), "forEach", ref _mc1306[185], Fn((V _arrowThis2495, int _argc2482, V _a2484, V _a2485, V _a2486, V _a2487, V[] _rest2483) => {
MC[] _mc2528 = _mc;
double A_2496 = 0;
double B_2497 = 0;
double lx_2498 = 0;
double ly_2499 = 0;
double lz_2500 = 0;
double X_2501 = 0;
double Y_2502 = 0;
double Z_2503 = 0;
double nlx_2504 = 0;
double nly_2505 = 0;
double nlz_2506 = 0;
double NX_2507 = 0;
double NY_2508 = 0;
double NZ_2509 = 0;
V NL_2510 = default;
double fz_2511 = 0;
double sx_2512 = 0;
V sy_2513 = default;
double nxs_2514 = 0;
double nys_2515 = 0;
V nl_2516 = default;
double ux_2517 = 0;
double uy_2518 = 0;
double mn_2519 = 0;
V pts_2520 = default;
V a_2490 = default;
V b_2492 = default;
V r_2494 = default;
{ V _t2488 = ListOf(_a2484);
{ V _t2489 = GetIdx(_t2488, 0D);
a_2490 = _t2489; }
{ V _t2491 = GetIdx(_t2488, 1D);
b_2492 = _t2491; }
{ V _t2493 = GetIdx(_t2488, 2D);
r_2494 = _t2493; }
}
A_2496 = (ToNum(a_2490) * D2R_11);
B_2497 = (ToNum(b_2492) * D2R_11);
lx_2498 = ((ToNum(brx_2464) * FdLibm.Cos(B_2497)) * FdLibm.Sin(A_2496));
ly_2499 = ((-ToNum(bry_2465)) * FdLibm.Sin(B_2497));
lz_2500 = ((ToNum(brz_2466) * FdLibm.Cos(B_2497)) * FdLibm.Cos(A_2496));
X_2501 = lx_2498;
Y_2502 = ((ly_2499 * c3_2468) - (lz_2500 * s3_2469));
Z_2503 = ((ly_2499 * s3_2469) + (lz_2500 * c3_2468));
nlx_2504 = (lx_2498 / (ToNum(brx_2464) * ToNum(brx_2464)));
nly_2505 = (ly_2499 / (ToNum(bry_2465) * ToNum(bry_2465)));
nlz_2506 = (lz_2500 / (ToNum(brz_2466) * ToNum(brz_2466)));
NX_2507 = nlx_2504;
NY_2508 = ((nly_2505 * c3_2468) - (nlz_2506 * s3_2469));
NZ_2509 = ((nly_2505 * s3_2469) + (nlz_2506 * c3_2468));
NL_2510 = (((V)(Hypot(NX_2507, NY_2508, NZ_2509))) is var _t2521 && Truthy(_t2521) ? _t2521 : ((V)(1D)));
fz_2511 = ((((-NX_2507) * syb_1012) + (NZ_2509 * cyb_1011)) / ToNum(NL_2510));
if ((fz_2511 < 0.06)) {
return default;
}
sx_2512 = ((50D + ((ToNum(Add(bx_2461, ((V)(X_2501)))) - 50D) * cyb_1011)) + (ToNum(Add(bz_2463, ((V)(Z_2503)))) * syb_1012));
sy_2513 = Add(by_2462, ((V)(Y_2502)));
nxs_2514 = ((NX_2507 * cyb_1011) + (NZ_2509 * syb_1012));
nys_2515 = NY_2508;
nl_2516 = (((V)(Hypot(nxs_2514, nys_2515))) is var _t2522 && Truthy(_t2522) ? _t2522 : ((V)(1D)));
ux_2517 = (nxs_2514 / ToNum(nl_2516));
uy_2518 = (nys_2515 / ToNum(nl_2516));
mn_2519 = (ToNum(r_2494) * fz_2511);
pts_2520 = Arr();
{
double k_2523 = 0;
k_2523 = 0D;
while (true) {
if (!((k_2523 < 10D))) break;
double t_2525 = 0;
double c_2526 = 0;
double s_2527 = 0;
t_2525 = ((k_2523 / 10D) * TAU_12);
c_2526 = FdLibm.Cos(t_2525);
s_2527 = FdLibm.Sin(t_2525);
PushC(pts_2520, ref _mc2528[184], Call(glob_1028, V.Undef, ((V)(((sx_2512 - ((uy_2518 * ToNum(r_2494)) * c_2526)) + ((ux_2517 * mn_2519) * s_2527)))), Add(Add(sy_2513, ((V)(((ux_2517 * ToNum(r_2494)) * c_2526)))), ((V)(((uy_2518 * mn_2519) * s_2527))))));
k_2523++;
}
}
dd_2470.V(Call(closedD_36, V.Undef, pts_2520));
return default;
}, 1, "", true));
Call(set_1050, V.Undef, GetC(E_993, "spots3", ref _ic1074[1293]), ((V)("d")), (((V)(dd_2470.Str)) is var _t2529 && Truthy(_t2529) ? _t2529 : ((V)("M0 0"))));
}
if (Truthy(((GetC(E_993, "belly", ref _ic1074[1294]) is var _t2530 && !Truthy(_t2530) ? _t2530 : GetC(D_991, "body3", ref _ic1074[1295])) is var _t2531 && !Truthy(_t2531) ? _t2531 : GetC(D_991, "belly", ref _ic1074[1296])))) {
V bx_2532 = default;
V by_2533 = default;
V bz_2534 = default;
V brx_2535 = default;
V bry_2536 = default;
V brz_2537 = default;
V bf_2538 = default;
{ V _t2539 = GetC(GetC(D_991, "body3", ref _ic1074[1297]), "c", ref _ic1074[1298]);
{ V _t2540 = ListOf(_t2539);
{ V _t2541 = GetIdx(_t2540, 0D);
bx_2532 = _t2541; }
{ V _t2542 = GetIdx(_t2540, 1D);
by_2533 = _t2542; }
{ V _t2543 = GetIdx(_t2540, 2D);
bz_2534 = _t2543; }
} }
{ V _t2544 = GetC(GetC(D_991, "body3", ref _ic1074[1299]), "r", ref _ic1074[1300]);
{ V _t2545 = ListOf(_t2544);
{ V _t2546 = GetIdx(_t2545, 0D);
brx_2535 = _t2546; }
{ V _t2547 = GetIdx(_t2545, 1D);
bry_2536 = _t2547; }
{ V _t2548 = GetIdx(_t2545, 2D);
brz_2537 = _t2548; }
} }
bf_2538 = FnTup((V _arrowThis2557, int _argc2549, V x_2555, V y_2556, V _a2553, V _a2554, V[] _rest2550) => {
double dx_2558 = 0;
double v_2559 = 0;
double cw_2560 = 0;
double w_2561 = 0;
double dd_2562 = 0;
double q_2563 = 0;
V z_2564 = default;
double rim_2565 = 0;
double Xc_2566 = 0;
dx_2558 = (ToNum(x_2555) - ToNum(bx_2532));
v_2559 = H404(((ToNum(y_2556) - ToNum(by_2533)) / ToNum(bry_2536)), (-0.98), 0.98);
cw_2560 = System.Math.Sqrt((1D - (v_2559 * v_2559)));
w_2561 = (ToNum(brx_2535) * cw_2560);
dd_2562 = (ToNum(brz_2537) * cw_2560);
q_2563 = (1D - ((dx_2558 / w_2561) * (dx_2558 / w_2561)));
z_2564 = Add(bz_2534, ((V)((dd_2562 * System.Math.Sqrt(Max(0D, q_2563))))));
rim_2565 = Hypot((w_2561 * cyb_1011), (dd_2562 * syb_1012));
Xc_2566 = (ToNum(bz_2534) * syb_1012);
return CallT(glob_1028, V.Undef, ((V)((50D + H404(((dx_2558 * cyb_1011) + (ToNum(z_2564) * syb_1012)), (Xc_2566 - rim_2565), (Xc_2566 + rim_2565))))), y_2556);
return default;
}, 2, "", true);
Call(set_1050, V.Undef, GetC(E_993, "belly", ref _ic1074[1301]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC((GetC(R_992, "bellyP", ref _ic1074[1302]) is var _t2575 && Truthy(_t2575) ? _t2575 : SetC(R_992, "bellyP", InvokeC(Call(flat_34, V.Undef, GetC(R_992, "belly", ref _ic1074[1303]), ((V)(4D))), "slice", ref _mc1306[186], ((V)(0D)), ((V)((-1D)))), ref _ic1074[1304])), "map", ref _mc1306[187], FnTup((V _arrowThis2574, int _argc2567, V p_2573, V _a2570, V _a2571, V _a2572, V[] _rest2568) => {
return CallT(bf_2538, V.Undef, GetI(p_2573, 0), GetI(p_2573, 1));
}, 1, "", true))));
Call(set_1050, V.Undef, GetC(E_993, "belly", ref _ic1074[1305]), ((V)("opacity")), ((V)(H408(H402(((cyb_1011 - 0.15) / 0.45))))));
} else {
if (Truthy(GetC(E_993, "belly", ref _ic1074[1306]))) {
if (Truthy((GetC(D_991, "bellyTurn", ref _ic1074[1307]) is var _t2576 && !Truthy(_t2576) ? _t2576 : GetC(D_991, "belly", ref _ic1074[1308])))) {
V BX_2577 = default;
V BY_2578 = default;
V BW_2579 = default;
V BH_2580 = default;
V bf_2581 = default;
{ V _t2582 = GetC(D_991, "body", ref _ic1074[1309]);
{ V _t2583 = ListOf(_t2582);
{ V _t2584 = GetIdx(_t2583, 0D);
BX_2577 = _t2584; }
{ V _t2585 = GetIdx(_t2583, 1D);
BY_2578 = _t2585; }
{ V _t2586 = GetIdx(_t2583, 2D);
BW_2579 = _t2586; }
{ V _t2587 = GetIdx(_t2583, 3D);
BH_2580 = _t2587; }
} }
bf_2581 = FnTup((V _arrowThis2596, int _argc2588, V x_2594, V y_2595, V _a2592, V _a2593, V[] _rest2589) => {
double dx_2597 = 0;
double v_2598 = 0;
double w_2599 = 0;
double wc_2600 = 0;
double q_2601 = 0;
double z_2602 = 0;
double X_2603 = 0;
dx_2597 = (ToNum(x_2594) - ToNum(BX_2577));
v_2598 = H404(((ToNum(y_2595) - ToNum(BY_2578)) / ToNum(BH_2580)), (-1D), 1D);
w_2599 = (ToNum(BW_2579) * System.Math.Sqrt((1D - (v_2598 * v_2598))));
wc_2600 = (ToNum(BW_2579) * System.Math.Sqrt((1D - ((v_2598 * v_2598) * 0.36))));
q_2601 = ((wc_2600 * wc_2600) - (dx_2597 * dx_2597));
z_2602 = ((q_2601 > 0D) ? System.Math.Sqrt(q_2601) : 0D);
X_2603 = ((dx_2597 * cyb_1011) + (z_2602 * syb_1012));
if (((((-dx_2597) * syb_1012) + (z_2602 * cyb_1011)) < 0D)) {
X_2603 = (((X_2603 < 0D) ? (-1D) : 1D) * wc_2600);
}
return CallT(glob_1028, V.Undef, Add(BX_2577, ((V)(H404(X_2603, (-w_2599), w_2599)))), y_2595);
return default;
}, 2, "", true);
Call(set_1050, V.Undef, GetC(E_993, "belly", ref _ic1074[1310]), ((V)("d")), Call(closedD_36, V.Undef, InvokeC((GetC(R_992, "bellyP", ref _ic1074[1311]) is var _t2612 && Truthy(_t2612) ? _t2612 : SetC(R_992, "bellyP", InvokeC(Call(flat_34, V.Undef, GetC(R_992, "belly", ref _ic1074[1312]), ((V)(4D))), "slice", ref _mc1306[188], ((V)(0D)), ((V)((-1D)))), ref _ic1074[1313])), "map", ref _mc1306[189], FnTup((V _arrowThis2611, int _argc2604, V p_2610, V _a2607, V _a2608, V _a2609, V[] _rest2605) => {
return CallT(bf_2581, V.Undef, GetI(p_2610, 0), GetI(p_2610, 1));
}, 1, "", true))));
Call(set_1050, V.Undef, GetC(E_993, "belly", ref _ic1074[1314]), ((V)("opacity")), ((V)(H408(H402(((cyb_1011 + 0.3) / 0.4))))));
} else {
Call(set_1050, V.Undef, GetC(E_993, "belly", ref _ic1074[1315]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "belly", ref _ic1074[1316]), glob_1028));
}
}
}
if (Truthy(GetC(E_993, "coat", ref _ic1074[1317]))) {
V K_2613 = default;
V ed_2614 = default;
V ld_2615 = default;
V p2s_2616 = default;
double br_2617 = 0;
V LA_2618 = default;
double gl_2619 = 0;
V PJ_2620 = default;
V SM2_2621 = default;
JsStrBuf mB_2622 = null;
JsStrBuf mBF_2623 = null;
JsStrBuf mHF_2624 = null;
V LS_2625 = default;
V cS_2626 = default;
V f_2627 = default;
V put_2628 = default;
K_2613 = GetC(R_992, "coat", ref _ic1074[1318]);
ed_2614 = (GetC(I_988, "ed", ref _ic1074[1319]) is var _t2629 && Truthy(_t2629) ? _t2629 : ((V)(0D)));
ld_2615 = (GetC(I_988, "ld", ref _ic1074[1320]) is var _t2630 && Truthy(_t2630) ? _t2630 : ((V)(0D)));
p2s_2616 = Fn((V _arrowThis2638, int _argc2631, V q_2637, V _a2634, V _a2635, V _a2636, V[] _rest2632) => {
return ((V)(JsStrBuf.Begin().N(H408(ToNum(GetI(q_2637, 0)))).S(" ").N(H408(ToNum(GetI(q_2637, 1)))).End()));
}, 1, "", true);
br_2617 = H404(Max(ToNum((GetC(P_989, "bristle", ref _ic1074[1321]) is var _t2639 && Truthy(_t2639) ? _t2639 : ((V)(0D)))), (H404(ToNum(GetC(P_989, "wide", ref _ic1074[1322])), 0D, 1D) * 0.85), (H402((((-ToNum(GetC(P_989, "pitch", ref _ic1074[1323]))) - 0.3) / 0.25)) * H402(((sq_1022 - 0.08) / 0.06)))), 0D, 1D);
LA_2618 = InvokeC(GetC(K_2613, "lay", ref _ic1074[1325]), "map", ref _mc1306[190], Fn((V _arrowThis2648, int _argc2640, V v_2646, V j_2647, V _a2644, V _a2645, V[] _rest2641) => {
IC[] _ic2649 = _ic;
return Add(v_2646, ((V)(((ToNum(GetK(GetC(K_2613, "layUp", ref _ic2649[1324]), j_2647)) - ToNum(v_2646)) * br_2617))));
}, 2, "", true));
gl_2619 = (1D + (br_2617 * 0.22));
PJ_2620 = FnTup((V _arrowThis2658, int _argc2650, V p_2656, V w_2657, V _a2654, V _a2655, V[] _rest2651) => {
V B_2659 = default;
V zb_2660 = default;
V A_2661 = default;
V za_2662 = default;
B_2659 = Call(byw_1048, V.Undef, GetI(p_2656, 0), GetI(p_2656, 1), GetI(p_2656, 2));
zb_2660 = Call(bywZ_1049, V.Undef, GetI(p_2656, 0), GetI(p_2656, 2));
if (LeN(w_2657, 0.002)) {
return new Tup(B_2659, zb_2660);
}
A_2661 = Call(sph_1036, V.Undef, GetI(p_2656, 0), GetI(p_2656, 1), GetI(p_2656, 2));
za_2662 = Call(sphZ_1037, V.Undef, GetI(p_2656, 0), GetI(p_2656, 1), GetI(p_2656, 2));
if (GeN(w_2657, 0.998)) {
return new Tup(A_2661, za_2662);
}
return new Tup(Arr(Add(GetI(B_2659, 0), ((V)(((ToNum(GetI(A_2661, 0)) - ToNum(GetI(B_2659, 0))) * ToNum(w_2657))))), Add(GetI(B_2659, 1), ((V)(((ToNum(GetI(A_2661, 1)) - ToNum(GetI(B_2659, 1))) * ToNum(w_2657)))))), Add(zb_2660, ((V)(((ToNum(za_2662) - ToNum(zb_2660)) * ToNum(w_2657))))));
return default;
}, 2, "", true);
SM2_2621 = InvokeC(GetC(K_2613, "mesh", ref _ic1074[1329]), "map", ref _mc1306[192], Fn((V _arrowThis2670, int _argc2663, V row_2669, V _a2666, V _a2667, V _a2668, V[] _rest2664) => {
MC[] _mc2683 = _mc;
return InvokeC(row_2669, "map", ref _mc2683[191], Fn((V _arrowThis2678, int _argc2671, V v_2677, V _a2674, V _a2675, V _a2676, V[] _rest2672) => {
IC[] _ic2682 = _ic;
V q_2679 = default;
V z_2680 = default;
{ Tup _t2681 = CallT(PJ_2620, V.Undef, GetC(v_2677, "p", ref _ic2682[1326]), GetC(v_2677, "w", ref _ic2682[1327])).Listed();
q_2679 = _t2681.Get(0);
z_2680 = _t2681.Get(1);
}
return Lit(ref _sh[19], _ln[19], q_2679, z_2680, GetC(v_2677, "w", ref _ic2682[1328]));
return default;
}, 1, "", true));
}, 1, "", true));
mB_2622 = JsStrBuf.Local("");
mBF_2623 = JsStrBuf.Local("");
mHF_2624 = JsStrBuf.Local("");
{
double r_2684 = 0;
r_2684 = 0D;
while (true) {
if (!((r_2684 < (ToNum(GetLen(SM2_2621)) - 1D)))) break;
{
double i_2686 = 0;
i_2686 = 0D;
while (true) {
if (!(Lt(((V)(i_2686)), GetLen(GetIdx(SM2_2621, r_2684))))) break;
double i2_2688 = 0;
V c_2689 = default;
V w_2690 = default;
double ar_2691 = 0;
V d_2692 = default;
i2_2688 = ((i_2686 + 1D) % ToNum(GetLen(GetIdx(SM2_2621, r_2684))));
c_2689 = Arr(GetIdx(GetIdx(SM2_2621, r_2684), i_2686), GetIdx(GetIdx(SM2_2621, r_2684), i2_2688), GetIdx(GetIdx(SM2_2621, (r_2684 + 1D)), i2_2688), GetIdx(GetIdx(SM2_2621, (r_2684 + 1D)), i_2686));
w_2690 = InvokeC(c_2689, "map", ref _mc1306[193], Fn((V _arrowThis2700, int _argc2693, V o_2699, V _a2696, V _a2697, V _a2698, V[] _rest2694) => {
IC[] _ic2701 = _ic;
return GetC(o_2699, "q", ref _ic2701[1330]);
}, 1, "", true));
ar_2691 = 0D;
{
double k_2702 = 0;
k_2702 = 0D;
while (true) {
if (!((k_2702 < 4D))) break;
V A_2704 = default;
V B_2705 = default;
A_2704 = GetIdx(w_2690, k_2702);
B_2705 = GetIdx(w_2690, ((k_2702 + 1D) % 4D));
ar_2691 = (ar_2691 + ((ToNum(GetI(A_2704, 0)) * ToNum(GetI(B_2705, 1))) - (ToNum(GetI(B_2705, 0)) * ToNum(GetI(A_2704, 1)))));
k_2702++;
}
}
if ((ar_2691 < 0D)) {
InvokeC(w_2690, "reverse", ref _mc1306[194]);
}
d_2692 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2690, "map", ref _mc1306[195], p2s_2616), "join", ref _mc1306[196], ((V)(" L")))).S("Z").End()));
if (((ToNum(Add(Add(Add(GetC(GetI(c_2689, 0), "z", ref _ic1074[1331]), GetC(GetI(c_2689, 1), "z", ref _ic1074[1332])), GetC(GetI(c_2689, 2), "z", ref _ic1074[1333])), GetC(GetI(c_2689, 3), "z", ref _ic1074[1334]))) / 4D) > 0D)) {
if (((ToNum(Add(Add(Add(GetC(GetI(c_2689, 0), "w", ref _ic1074[1335]), GetC(GetI(c_2689, 1), "w", ref _ic1074[1336])), GetC(GetI(c_2689, 2), "w", ref _ic1074[1337])), GetC(GetI(c_2689, 3), "w", ref _ic1074[1338]))) / 4D) > 0.5)) {
mHF_2624.V(d_2692);
} else {
mBF_2623.V(d_2692);
}
} else {
mB_2622.V(d_2692);
}
i_2686++;
}
}
r_2684++;
}
}
LS_2625 = Lit(ref _sh[20], _ln[20], Arr(), Arr(), Arr());
cS_2626 = CallT(PJ_2620, V.Undef, Arr(((V)(50D)), ((V)(62D)), ((V)(0D))), ((V)(0.5))).Get(0);
f_2627 = GetC(K_2613, "tipF", ref _ic1074[1339]);
InvokeC(GetC(K_2613, "sp", ref _ic1074[1352]), "forEach", ref _mc1306[200], Fn((V _arrowThis2713, int _argc2706, V s_2712, V _a2709, V _a2710, V _a2711, V[] _rest2707) => {
MC[] _mc2746 = _mc;
IC[] _ic2736 = _ic;
V ou_2714 = default;
V dv_2715 = default;
V dl_2716 = default;
double ln_2717 = 0;
V tip_2718 = default;
V A_2719 = default;
V zr_2720 = default;
V Tt_2721 = default;
V zt_2722 = default;
double k_2723 = 0;
double vx_2724 = 0;
double vy_2725 = 0;
double L_2726 = 0;
double nx_2727 = 0;
double ny_2728 = 0;
V w_2729 = default;
double wob_2730 = 0;
V T_2731 = default;
V B1_2732 = default;
V B2_2733 = default;
V d_2734 = default;
V dt_2735 = default;
ou_2714 = Add(GetI(LA_2618, 0), ((V)((ToNum(GetC(s_2712, "rim", ref _ic2736[1340])) * (1D - br_2617)))));
dv_2715 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2746[197], Fn((V _arrowThis2744, int _argc2737, V j_2743, V _a2740, V _a2741, V _a2742, V[] _rest2738) => {
IC[] _ic2745 = _ic;
return Add(((V)(((ToNum(GetK(GetC(s_2712, "n", ref _ic2745[1341]), j_2743)) * ToNum(ou_2714)) + (ToNum(GetK(GetC(s_2712, "e", ref _ic2745[1342]), j_2743)) * ToNum(GetI(LA_2618, 1)))))), (SEqN(j_2743, 1D) ? GetI(LA_2618, 2) : ((V)(0D))));
}, 1, "", true));
dl_2716 = (((V)(Hypot(ToNum(GetI(dv_2715, 0)), ToNum(GetI(dv_2715, 1)), ToNum(GetI(dv_2715, 2))))) is var _t2747 && Truthy(_t2747) ? _t2747 : ((V)(1D)));
ln_2717 = ((ToNum(GetC(s_2712, "len", ref _ic2736[1343])) * gl_2619) / ToNum(dl_2716));
tip_2718 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2746[198], Fn((V _arrowThis2755, int _argc2748, V j_2754, V _a2751, V _a2752, V _a2753, V[] _rest2749) => {
IC[] _ic2756 = _ic;
return Add(GetK(GetC(s_2712, "r", ref _ic2756[1344]), j_2754), ((V)((ToNum(GetK(dv_2715, j_2754)) * ln_2717))));
}, 1, "", true));
{ Tup _t2757 = CallT(PJ_2620, V.Undef, GetC(s_2712, "r", ref _ic2736[1345]), GetC(s_2712, "o", ref _ic2736[1346])).Listed();
A_2719 = _t2757.Get(0);
zr_2720 = _t2757.Get(1);
}
{ Tup _t2758 = CallT(PJ_2620, V.Undef, tip_2718, GetC(s_2712, "o", ref _ic2736[1347])).Listed();
Tt_2721 = _t2758.Get(0);
zt_2722 = _t2758.Get(1);
}
k_2723 = (ToNum(GetC(s_2712, "len", ref _ic2736[1348])) / 10D);
vx_2724 = (ToNum(GetI(Tt_2721, 0)) - ToNum(GetI(A_2719, 0)));
vy_2725 = (ToNum(GetI(Tt_2721, 1)) - ToNum(GetI(A_2719, 1)));
L_2726 = Hypot(vx_2724, vy_2725);
if ((L_2726 < 1.2)) {
double ox_2759 = 0;
double oy_2760 = 0;
V ol_2761 = default;
ox_2759 = (ToNum(GetI(A_2719, 0)) - ToNum(GetI(cS_2626, 0)));
oy_2760 = (ToNum(GetI(A_2719, 1)) - ToNum(GetI(cS_2626, 1)));
ol_2761 = (((V)(Hypot(ox_2759, oy_2760))) is var _t2762 && Truthy(_t2762) ? _t2762 : ((V)(1D)));
vx_2724 = ((ox_2759 / ToNum(ol_2761)) * 1.2);
vy_2725 = ((oy_2760 / ToNum(ol_2761)) * 1.2);
L_2726 = 1.2;
}
nx_2727 = ((-vy_2725) / L_2726);
ny_2728 = (vx_2724 / L_2726);
w_2729 = GetC(s_2712, "w", ref _ic2736[1349]);
wob_2730 = ((FdLibm.Sin(((ToNum(now_990) / 520D) + (ToNum(GetC(s_2712, "i", ref _ic2736[1350])) * 1.7))) * 0.2) * k_2723);
T_2731 = Arr(Add(Add(Add(GetI(A_2719, 0), ((V)(vx_2724))), ((V)(((ToNum(ed_2614) * 0.3) * k_2723)))), ((V)((nx_2727 * wob_2730)))), ((V)(((ToNum(Add(GetI(A_2719, 1), ((V)(vy_2725)))) - ((ToNum(ld_2615) * 0.25) * k_2723)) + (ny_2728 * wob_2730)))));
B1_2732 = Arr(Add(GetI(A_2719, 0), ((V)((nx_2727 * ToNum(w_2729))))), Add(GetI(A_2719, 1), ((V)((ny_2728 * ToNum(w_2729))))));
B2_2733 = Arr(((V)((ToNum(GetI(A_2719, 0)) - (nx_2727 * ToNum(w_2729))))), ((V)((ToNum(GetI(A_2719, 1)) - (ny_2728 * ToNum(w_2729))))));
d_2734 = ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2616, V.Undef, B1_2732)).S(" L").V(Call(p2s_2616, V.Undef, T_2731)).S(" L").V(Call(p2s_2616, V.Undef, B2_2733)).End()));
dt_2735 = ((V)((Truthy(f_2627) ? JsStrBuf.Begin().S("M").V(Call(p2s_2616, V.Undef, Arr(Add(GetI(B1_2732, 0), ((V)(((ToNum(GetI(T_2731, 0)) - ToNum(GetI(B1_2732, 0))) * ToNum(f_2627))))), Add(GetI(B1_2732, 1), ((V)(((ToNum(GetI(T_2731, 1)) - ToNum(GetI(B1_2732, 1))) * ToNum(f_2627)))))))).S(" L").V(Call(p2s_2616, V.Undef, T_2731)).S(" L").V(Call(p2s_2616, V.Undef, Arr(Add(GetI(B2_2733, 0), ((V)(((ToNum(GetI(T_2731, 0)) - ToNum(GetI(B2_2733, 0))) * ToNum(f_2627))))), Add(GetI(B2_2733, 1), ((V)(((ToNum(GetI(T_2731, 1)) - ToNum(GetI(B2_2733, 1))) * ToNum(f_2627)))))))).S("Z").End() : "")));
PushC(GetK(LS_2625, ((V)((GtN(zr_2720, (-1.5)) ? (GtN(GetC(s_2712, "o", ref _ic2736[1351]), 0.5) ? "headF" : "bodyF") : "back")))), ref _mc2746[199], Arr(((V)((ToNum(Add(zr_2720, zt_2722)) / 2D))), d_2734, dt_2735));
return default;
}, 1, "", true));
put_2628 = Fn((V _arrowThis2771, int _argc2763, V pool_2769, V list_2770, V _a2767, V _a2768, V[] _rest2764) => {
MC[] _mc2781 = _mc;
InvokeC(list_2770, "sort", ref _mc2781[201], Fn((V _arrowThis2780, int _argc2772, V a_2778, V b_2779, V _a2776, V _a2777, V[] _rest2773) => {
return ((V)((ToNum(GetI(a_2778, 0)) - ToNum(GetI(b_2779, 0)))));
}, 2, "", true));
InvokeC(pool_2769, "forEach", ref _mc2781[202], Fn((V _arrowThis2790, int _argc2782, V el_2788, V i_2789, V _a2786, V _a2787, V[] _rest2783) => {
IC[] _ic2794 = _ic;
V v_2791 = default;
V d_2792 = default;
V dt_2793 = default;
v_2791 = GetK(list_2770, i_2789);
d_2792 = (Truthy(v_2791) ? GetI(v_2791, 1) : ((V)("")));
dt_2793 = (Truthy(v_2791) ? GetI(v_2791, 2) : ((V)("")));
if (!SEq(GetC(el_2788, "_d", ref _ic2794[1353]), d_2792)) {
SetC(el_2788, "_d", d_2792, ref _ic2794[1354]);
Call(set_1050, V.Undef, GetC(el_2788, "firstChild", ref _ic2794[1355]), ((V)("d")), d_2792);
}
if (!SEq(GetC(el_2788, "_t", ref _ic2794[1356]), dt_2793)) {
SetC(el_2788, "_t", dt_2793, ref _ic2794[1357]);
Call(set_1050, V.Undef, GetC(el_2788, "lastChild", ref _ic2794[1358]), ((V)("d")), dt_2793);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2628, V.Undef, GetC(GetC(E_993, "coat", ref _ic1074[1359]), "back", ref _ic1074[1360]), GetC(LS_2625, "back", ref _ic1074[1361]));
Call(put_2628, V.Undef, GetC(GetC(E_993, "coat", ref _ic1074[1362]), "bodyF", ref _ic1074[1363]), GetC(LS_2625, "bodyF", ref _ic1074[1364]));
Call(put_2628, V.Undef, GetC(GetC(E_993, "coat", ref _ic1074[1365]), "headF", ref _ic1074[1366]), GetC(LS_2625, "headF", ref _ic1074[1367]));
Call(set_1050, V.Undef, GetC(GetC(E_993, "coat", ref _ic1074[1368]), "mB", ref _ic1074[1369]), ((V)("d")), ((V)(mB_2622.Str)));
Call(set_1050, V.Undef, GetC(GetC(E_993, "coat", ref _ic1074[1370]), "mBF", ref _ic1074[1371]), ((V)("d")), ((V)(mBF_2623.Str)));
Call(set_1050, V.Undef, GetC(GetC(E_993, "coat", ref _ic1074[1372]), "mHF", ref _ic1074[1373]), ((V)("d")), ((V)(mHF_2624.Str)));
} else {
if (Truthy(GetC(E_993, "hog", ref _ic1074[1374]))) {
V K_2795 = default;
V ed_2796 = default;
V ld_2797 = default;
double grow_2798 = 0;
V BX0_2799 = default;
V BY0_2800 = default;
V BW0_2801 = default;
V BH0_2802 = default;
double BZ_2803 = 0;
V hw_2804 = default;
double dyw_2805 = 0;
V rot_2806 = default;
V fac_2807 = default;
V p2s_2808 = default;
V W2_2809 = default;
V surf_2810 = default;
V S_2811 = default;
V na_2812 = default;
JsStrBuf dB_2813 = null;
JsStrBuf dF_2814 = null;
V LS_2815 = default;
V put_2816 = default;
K_2795 = GetC(R_992, "hog", ref _ic1074[1375]);
ed_2796 = (GetC(I_988, "ed", ref _ic1074[1376]) is var _t2817 && Truthy(_t2817) ? _t2817 : ((V)(0D)));
ld_2797 = (GetC(I_988, "ld", ref _ic1074[1377]) is var _t2818 && Truthy(_t2818) ? _t2818 : ((V)(0D)));
grow_2798 = ((1D + (H404(ToNum(GetC(P_989, "wide", ref _ic1074[1378])), 0D, 1D) * 0.2)) + (Max(0D, sq_1022) * 0.15));
{ V _t2819 = GetC(D_991, "body", ref _ic1074[1379]);
{ V _t2820 = ListOf(_t2819);
{ V _t2821 = GetIdx(_t2820, 0D);
BX0_2799 = _t2821; }
{ V _t2822 = GetIdx(_t2820, 1D);
BY0_2800 = _t2822; }
{ V _t2823 = GetIdx(_t2820, 2D);
BW0_2801 = _t2823; }
{ V _t2824 = GetIdx(_t2820, 3D);
BH0_2802 = _t2824; }
} }
BZ_2803 = (ToNum(BW0_2801) * 0.75);
hw_2804 = Fn((V _arrowThis2832, int _argc2825, V p_2831, V _a2828, V _a2829, V _a2830, V[] _rest2826) => {
return ((V)((H402(((60D - ToNum(GetI(p_2831, 1))) / 18D)) * H402((ToNum(Add(GetI(p_2831, 2), ((V)(26D)))) / 14D)))));
}, 1, "", true);
dyw_2805 = (yh_1006 - yb_1005);
rot_2806 = FnTup((V _arrowThis2841, int _argc2833, V p_2839, V w_2840, V _a2837, V _a2838, V[] _rest2834) => {
double a_2842 = 0;
double c_2843 = 0;
double s_2844 = 0;
double x_2845 = 0;
V y_2846 = default;
double z_2847 = 0;
if (!(Truthy(w_2840))) {
return new Tup(((V)(((50D + ((ToNum(GetI(p_2839, 0)) - 50D) * cyb_1011)) + (ToNum(GetI(p_2839, 2)) * syb_1012)))), GetI(p_2839, 1), ((V)((((-(ToNum(GetI(p_2839, 0)) - 50D)) * syb_1012) + (ToNum(GetI(p_2839, 2)) * cyb_1011)))));
}
a_2842 = (yb_1005 + (dyw_2805 * ToNum(w_2840)));
c_2843 = FdLibm.Cos(a_2842);
s_2844 = FdLibm.Sin(a_2842);
x_2845 = ((50D + ((ToNum(GetI(p_2839, 0)) - 50D) * c_2843)) + (ToNum(GetI(p_2839, 2)) * s_2844));
y_2846 = GetI(p_2839, 1);
z_2847 = (((-(ToNum(GetI(p_2839, 0)) - 50D)) * s_2844) + (ToNum(GetI(p_2839, 2)) * c_2843));
if (NumTruthy(ph_1010)) {
double pa_2848 = 0;
double cc_2849 = 0;
double ss_2850 = 0;
double dy_2851 = 0;
pa_2848 = (ph_1010 * ToNum(w_2840));
cc_2849 = FdLibm.Cos(pa_2848);
ss_2850 = FdLibm.Sin(pa_2848);
dy_2851 = (ToNum(y_2846) - ToNum(HY_997));
y_2846 = ((V)((ToNum(Add(HY_997, ((V)((dy_2851 * cc_2849))))) - (z_2847 * ss_2850))));
z_2847 = ((dy_2851 * ss_2850) + (z_2847 * cc_2849));
}
return new Tup(((V)(x_2845)), y_2846, ((V)(z_2847)));
return default;
}, 2, "", true);
fac_2807 = Fn((V _arrowThis2860, int _argc2852, V n_2858, V w_2859, V _a2856, V _a2857, V[] _rest2853) => {
double a_2861 = 0;
if (!(Truthy(w_2859))) {
return ((V)((((-ToNum(GetI(n_2858, 0))) * syb_1012) + (ToNum(GetI(n_2858, 2)) * cyb_1011))));
}
a_2861 = (yb_1005 + (dyw_2805 * ToNum(w_2859)));
return ((V)((((-ToNum(GetI(n_2858, 0))) * FdLibm.Sin(a_2861)) + (ToNum(GetI(n_2858, 2)) * FdLibm.Cos(a_2861)))));
return default;
}, 2, "", true);
p2s_2808 = Fn((V _arrowThis2869, int _argc2862, V q_2868, V _a2865, V _a2866, V _a2867, V[] _rest2863) => {
return ((V)(JsStrBuf.Begin().N(H408(ToNum(GetI(q_2868, 0)))).S(" ").N(H408(ToNum(GetI(q_2868, 1)))).End()));
}, 1, "", true);
if (!(Truthy(GetC(K_2795, "GW", ref _ic1074[1380])))) {
SetC(K_2795, "GW", InvokeC(GetC(K_2795, "G", ref _ic1074[1381]), "map", ref _mc1306[204], Fn((V _arrowThis2877, int _argc2870, V row_2876, V _a2873, V _a2874, V _a2875, V[] _rest2871) => {
MC[] _mc2878 = _mc;
return InvokeC(row_2876, "map", ref _mc2878[203], hw_2804);
}, 1, "", true)), ref _ic1074[1382]);
InvokeC(GetC(K_2795, "sp", ref _ic1074[1390]), "forEach", ref _mc1306[205], Fn((V _arrowThis2886, int _argc2879, V s_2885, V _a2882, V _a2883, V _a2884, V[] _rest2880) => {
IC[] _ic2887 = _ic;
SetC(s_2885, "hw", Call(hw_2804, V.Undef, Arr(((V)((ToNum(Add(GetI(GetC(s_2885, "b1", ref _ic2887[1383]), 0), GetI(GetC(s_2885, "b2", ref _ic2887[1384]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2885, "b1", ref _ic2887[1385]), 1), GetI(GetC(s_2885, "b2", ref _ic2887[1386]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2885, "b1", ref _ic2887[1387]), 2), GetI(GetC(s_2885, "b2", ref _ic2887[1388]), 2))) / 2D))))), ref _ic2887[1389]);
return default;
}, 1, "", true));
}
W2_2809 = FnTup((V _arrowThis2896, int _argc2888, V X_2894, V Y_2895, V _a2892, V _a2893, V[] _rest2889) => {
double w_2897 = 0;
V a_2898 = default;
Tup b_2899 = default;
w_2897 = H402(((ToNum(NY_1004) - ToNum(Y_2895)) / 12D));
if ((w_2897 <= 0D)) {
return CallT(glob_1028, V.Undef, X_2894, Y_2895);
}
a_2898 = Call(headT_1034, V.Undef, X_2894, Y_2895);
if ((w_2897 >= 1D)) {
return Tup.Of(a_2898);
}
b_2899 = CallT(glob_1028, V.Undef, X_2894, Y_2895);
return new Tup(Add(b_2899.Get(0), ((V)(((ToNum(GetI(a_2898, 0)) - ToNum(b_2899.Get(0))) * w_2897)))), Add(b_2899.Get(1), ((V)(((ToNum(GetI(a_2898, 1)) - ToNum(b_2899.Get(1))) * w_2897)))));
return default;
}, 2, "", true);
surf_2810 = Fn((V _arrowThis2908, int _argc2900, V X_2906, V Y_2907, V _a2904, V _a2905, V[] _rest2901) => {
double a_2909 = 0;
double b_2910 = 0;
a_2909 = ((1D - Pow(((ToNum(X_2906) - ToNum(HX_996)) / ToNum(SR_999)), 2D)) - Pow(((ToNum(Y_2907) - ToNum(HY_997)) / ToNum(SRY_1001)), 2D));
b_2910 = ((1D - Pow(((ToNum(X_2906) - ToNum(BX0_2799)) / ToNum(BW0_2801)), 2D)) - Pow(((ToNum(Y_2907) - ToNum(BY0_2800)) / ToNum(BH0_2802)), 2D));
return ((V)(Max(((a_2909 > 0D) ? (ToNum(SR_999) * System.Math.Sqrt(a_2909)) : (-1000000000D)), ((b_2910 > 0D) ? (BZ_2803 * System.Math.Sqrt(b_2910)) : (-1000000000D)))));
return default;
}, 2, "", true);
S_2811 = InvokeC(GetC(K_2795, "G", ref _ic1074[1392]), "map", ref _mc1306[207], Fn((V _arrowThis2919, int _argc2911, V row_2917, V j_2918, V _a2915, V _a2916, V[] _rest2912) => {
MC[] _mc2931 = _mc;
return InvokeC(row_2917, "map", ref _mc2931[206], Fn((V _arrowThis2928, int _argc2920, V p_2926, V i_2927, V _a2924, V _a2925, V[] _rest2921) => {
IC[] _ic2930 = _ic;
V q_2929 = default;
q_2929 = Call(rot_2806, V.Undef, p_2926, GetK(GetK(GetC(K_2795, "GW", ref _ic2930[1391]), j_2918), i_2927));
return Lit(ref _sh[21], _ln[21], q_2929, Call(W2_2809, V.Undef, GetI(q_2929, 0), GetI(q_2929, 1)));
return default;
}, 2, "", true));
}, 2, "", true));
na_2812 = GetLen(GetC(K_2795, "A", ref _ic1074[1393]));
dB_2813 = JsStrBuf.Local("");
dF_2814 = JsStrBuf.Local("");
{
double j_2932 = 0;
j_2932 = 0D;
while (true) {
if (!((j_2932 < (ToNum(GetLen(GetC(K_2795, "B", ref _ic1074[1394]))) - 1D)))) break;
{
double i_2934 = 0;
i_2934 = 0D;
while (true) {
if (!(Lt(((V)(i_2934)), na_2812))) break;
double i2_2936 = 0;
V c_2937 = default;
V w_2938 = default;
double ar_2939 = 0;
V d_2940 = default;
i2_2936 = ((i_2934 + 1D) % ToNum(na_2812));
c_2937 = Arr(GetIdx(GetIdx(S_2811, j_2932), i_2934), GetIdx(GetIdx(S_2811, j_2932), i2_2936), GetIdx(GetIdx(S_2811, (j_2932 + 1D)), i2_2936), GetIdx(GetIdx(S_2811, (j_2932 + 1D)), i_2934));
w_2938 = InvokeC(c_2937, "map", ref _mc1306[208], Fn((V _arrowThis2948, int _argc2941, V o_2947, V _a2944, V _a2945, V _a2946, V[] _rest2942) => {
IC[] _ic2949 = _ic;
return GetC(o_2947, "w", ref _ic2949[1395]);
}, 1, "", true));
ar_2939 = 0D;
{
double k_2950 = 0;
k_2950 = 0D;
while (true) {
if (!((k_2950 < 4D))) break;
V a_2952 = default;
V b_2953 = default;
a_2952 = GetIdx(w_2938, k_2950);
b_2953 = GetIdx(w_2938, ((k_2950 + 1D) % 4D));
ar_2939 = (ar_2939 + ((ToNum(GetI(a_2952, 0)) * ToNum(GetI(b_2953, 1))) - (ToNum(GetI(b_2953, 0)) * ToNum(GetI(a_2952, 1)))));
k_2950++;
}
}
if ((ar_2939 < 0D)) {
InvokeC(w_2938, "reverse", ref _mc1306[209]);
}
d_2940 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(w_2938, "map", ref _mc1306[210], p2s_2808), "join", ref _mc1306[211], ((V)(" L")))).S("Z").End()));
dB_2813.V(d_2940);
if (GtN(Call(fac_2807, V.Undef, GetIdx(GetIdx(GetC(K_2795, "QN", ref _ic1074[1396]), j_2932), i_2934), ((V)((ToNum(Add(GetIdx(GetIdx(GetC(K_2795, "GW", ref _ic1074[1397]), j_2932), i_2934), GetIdx(GetIdx(GetC(K_2795, "GW", ref _ic1074[1398]), (j_2932 + 1D)), ((i_2934 + 1D) % ToNum(na_2812))))) / 2D)))), 0.02)) {
double mx_2954 = 0;
double my_2955 = 0;
double mz_2956 = 0;
mx_2954 = (ToNum(Add(GetI(GetC(GetI(c_2937, 0), "q", ref _ic1074[1399]), 0), GetI(GetC(GetI(c_2937, 2), "q", ref _ic1074[1400]), 0))) / 2D);
my_2955 = (ToNum(Add(GetI(GetC(GetI(c_2937, 0), "q", ref _ic1074[1401]), 1), GetI(GetC(GetI(c_2937, 2), "q", ref _ic1074[1402]), 1))) / 2D);
mz_2956 = (ToNum(Add(Add(Add(GetI(GetC(GetI(c_2937, 0), "q", ref _ic1074[1403]), 2), GetI(GetC(GetI(c_2937, 1), "q", ref _ic1074[1404]), 2)), GetI(GetC(GetI(c_2937, 2), "q", ref _ic1074[1405]), 2)), GetI(GetC(GetI(c_2937, 3), "q", ref _ic1074[1406]), 2))) / 4D);
if ((mz_2956 > (ToNum(Call(surf_2810, V.Undef, ((V)(mx_2954)), ((V)(my_2955)))) - 1.5))) {
dF_2814.V(d_2940);
}
}
i_2934++;
}
}
j_2932++;
}
}
LS_2815 = Arr(Arr(), Arr(), Arr());
InvokeC(GetC(K_2795, "sp", ref _ic1074[1425]), "forEach", ref _mc1306[214], Fn((V _arrowThis2964, int _argc2957, V s_2963, V _a2960, V _a2961, V _a2962, V[] _rest2958) => {
MC[] _mc2993 = _mc;
IC[] _ic2983 = _ic;
V bc_2965 = default;
V t3_2966 = default;
Tup q1_2967 = default;
Tup q2_2968 = default;
Tup qt_2969 = default;
V f_2970 = default;
double k_2971 = 0;
double wob_2972 = 0;
V A1_2973 = default;
V A2_2974 = default;
Tup At_2975 = default;
double tx_2976 = 0;
double ty_2977 = 0;
V tl_2978 = default;
V Tp_2979 = default;
double vis_2980 = 0;
Tup qc_2981 = default;
V front_2982 = default;
bc_2965 = Arr(((V)((ToNum(Add(GetI(GetC(s_2963, "b1", ref _ic2983[1407]), 0), GetI(GetC(s_2963, "b2", ref _ic2983[1408]), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2963, "b1", ref _ic2983[1409]), 1), GetI(GetC(s_2963, "b2", ref _ic2983[1410]), 1))) / 2D))), ((V)((ToNum(Add(GetI(GetC(s_2963, "b1", ref _ic2983[1411]), 2), GetI(GetC(s_2963, "b2", ref _ic2983[1412]), 2))) / 2D))));
t3_2966 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc2993[212], Fn((V _arrowThis2991, int _argc2984, V k_2990, V _a2987, V _a2988, V _a2989, V[] _rest2985) => {
IC[] _ic2992 = _ic;
return Add(GetK(bc_2965, k_2990), ((V)(((ToNum(GetK(GetC(s_2963, "t", ref _ic2992[1413]), k_2990)) - ToNum(GetK(bc_2965, k_2990))) * grow_2798))));
}, 1, "", true));
q1_2967 = CallT(rot_2806, V.Undef, GetC(s_2963, "b1", ref _ic2983[1414]), GetC(s_2963, "hw", ref _ic2983[1415]));
q2_2968 = CallT(rot_2806, V.Undef, GetC(s_2963, "b2", ref _ic2983[1416]), GetC(s_2963, "hw", ref _ic2983[1417]));
qt_2969 = CallT(rot_2806, V.Undef, t3_2966, GetC(s_2963, "hw", ref _ic2983[1418]));
f_2970 = Call(fac_2807, V.Undef, GetC(s_2963, "n", ref _ic2983[1419]), GetC(s_2963, "hw", ref _ic2983[1420]));
k_2971 = (ToNum(GetC(s_2963, "len", ref _ic2983[1421])) / 10D);
wob_2972 = ((FdLibm.Sin(((ToNum(now_990) / 520D) + (ToNum(GetC(s_2963, "i", ref _ic2983[1422])) * 1.7))) * 0.25) * k_2971);
A1_2973 = Call(W2_2809, V.Undef, q1_2967.Get(0), q1_2967.Get(1));
A2_2974 = Call(W2_2809, V.Undef, q2_2968.Get(0), q2_2968.Get(1));
At_2975 = CallT(W2_2809, V.Undef, qt_2969.Get(0), qt_2969.Get(1));
{
double mx_2994 = 0;
double my_2995 = 0;
double ax_2996 = 0;
double ay_2997 = 0;
V al_2998 = default;
double px_2999 = 0;
double py_3000 = 0;
double hx_3001 = 0;
double hy_3002 = 0;
double dp_3003 = 0;
double need_3004 = 0;
mx_2994 = (ToNum(Add(GetI(A1_2973, 0), GetI(A2_2974, 0))) / 2D);
my_2995 = (ToNum(Add(GetI(A1_2973, 1), GetI(A2_2974, 1))) / 2D);
ax_2996 = (ToNum(At_2975.Get(0)) - mx_2994);
ay_2997 = (ToNum(At_2975.Get(1)) - my_2995);
al_2998 = (((V)(Hypot(ax_2996, ay_2997))) is var _t3005 && Truthy(_t3005) ? _t3005 : ((V)(1D)));
px_2999 = ((-ay_2997) / ToNum(al_2998));
py_3000 = (ax_2996 / ToNum(al_2998));
hx_3001 = ((ToNum(GetI(A2_2974, 0)) - ToNum(GetI(A1_2973, 0))) / 2D);
hy_3002 = ((ToNum(GetI(A2_2974, 1)) - ToNum(GetI(A1_2973, 1))) / 2D);
dp_3003 = ((hx_3001 * px_2999) + (hy_3002 * py_3000));
need_3004 = ((ToNum(GetC(s_2963, "w", ref _ic2983[1423])) * 0.8) - System.Math.Abs(dp_3003));
if ((need_3004 > 0D)) {
double sg_3006 = 0;
double nx_3007 = 0;
double ny_3008 = 0;
sg_3006 = ((dp_3003 < 0D) ? (-1D) : 1D);
nx_3007 = (hx_3001 + ((px_2999 * need_3004) * sg_3006));
ny_3008 = (hy_3002 + ((py_3000 * need_3004) * sg_3006));
A1_2973 = Arr(((V)((mx_2994 - nx_3007))), ((V)((my_2995 - ny_3008))));
A2_2974 = Arr(((V)((mx_2994 + nx_3007))), ((V)((my_2995 + ny_3008))));
}
}
tx_2976 = (ToNum(GetI(A2_2974, 0)) - ToNum(GetI(A1_2973, 0)));
ty_2977 = (ToNum(GetI(A2_2974, 1)) - ToNum(GetI(A1_2973, 1)));
tl_2978 = (((V)(Hypot(tx_2976, ty_2977))) is var _t3009 && Truthy(_t3009) ? _t3009 : ((V)(1D)));
Tp_2979 = Arr(Add(Add(At_2975.Get(0), ((V)(((ToNum(ed_2796) * 0.35) * k_2971)))), ((V)(((tx_2976 / ToNum(tl_2978)) * wob_2972)))), ((V)(((ToNum(At_2975.Get(1)) - ((ToNum(ld_2797) * 0.3) * k_2971)) + ((ty_2977 / ToNum(tl_2978)) * wob_2972)))));
vis_2980 = (System.Math.Abs((((ToNum(GetI(Tp_2979, 0)) - ToNum(GetI(A1_2973, 0))) * ty_2977) - ((ToNum(GetI(Tp_2979, 1)) - ToNum(GetI(A1_2973, 1))) * tx_2976))) / (ToNum(tl_2978) * Max(1D, (ToNum(GetC(s_2963, "len", ref _ic2983[1424])) * grow_2798))));
qc_2981 = new Tup(((V)((ToNum(Add(q1_2967.Get(0), q2_2968.Get(0))) / 2D))), ((V)((ToNum(Add(q1_2967.Get(1), q2_2968.Get(1))) / 2D))), ((V)((ToNum(Add(q1_2967.Get(2), q2_2968.Get(2))) / 2D))));
front_2982 = ((GtN(f_2970, 0.1) && GtN(qc_2981.Get(2), (ToNum(Call(surf_2810, V.Undef, qc_2981.Get(0), qc_2981.Get(1))) - 1.5))) ? V.True : V.False);
PushC(GetIdx(LS_2815, (Truthy(front_2982) ? 2D : (LtN(f_2970, (-0.01)) ? 0D : 1D))), ref _mc2993[213], Arr(((V)((ToNum(Add(qc_2981.Get(2), qt_2969.Get(2))) / 2D))), ((V)(JsStrBuf.Begin().S("M").V(Call(p2s_2808, V.Undef, A1_2973)).S(" L").V(Call(p2s_2808, V.Undef, Tp_2979)).S(" L").V(Call(p2s_2808, V.Undef, A2_2974)).End())), ((V)(H408(H402((vis_2980 * 3D)))))));
return default;
}, 1, "", true));
put_2816 = Fn((V _arrowThis3018, int _argc3010, V pool_3016, V list_3017, V _a3014, V _a3015, V[] _rest3011) => {
MC[] _mc3028 = _mc;
InvokeC(list_3017, "sort", ref _mc3028[215], Fn((V _arrowThis3027, int _argc3019, V a_3025, V b_3026, V _a3023, V _a3024, V[] _rest3020) => {
return ((V)((ToNum(GetI(a_3025, 0)) - ToNum(GetI(b_3026, 0)))));
}, 2, "", true));
InvokeC(pool_3016, "forEach", ref _mc3028[216], Fn((V _arrowThis3037, int _argc3029, V el_3035, V i_3036, V _a3033, V _a3034, V[] _rest3030) => {
IC[] _ic3041 = _ic;
V v_3038 = default;
V d_3039 = default;
V o_3040 = default;
v_3038 = GetK(list_3017, i_3036);
d_3039 = (Truthy(v_3038) ? GetI(v_3038, 1) : ((V)("")));
o_3040 = (Truthy(v_3038) ? GetI(v_3038, 2) : ((V)(1D)));
if (!SEq(GetC(el_3035, "_d", ref _ic3041[1426]), d_3039)) {
SetC(el_3035, "_d", d_3039, ref _ic3041[1427]);
Call(set_1050, V.Undef, el_3035, ((V)("d")), d_3039);
}
if (!SEq(GetC(el_3035, "_o", ref _ic3041[1428]), o_3040)) {
SetC(el_3035, "_o", o_3040, ref _ic3041[1429]);
Call(set_1050, V.Undef, el_3035, ((V)("stroke-opacity")), o_3040);
}
return default;
}, 2, "", true));
return default;
}, 2, "", true);
Call(put_2816, V.Undef, GetC(GetC(E_993, "hog", ref _ic1074[1430]), "pre", ref _ic1074[1431]), GetI(LS_2815, 0));
Call(put_2816, V.Undef, GetC(GetC(E_993, "hog", ref _ic1074[1432]), "post", ref _ic1074[1433]), GetI(LS_2815, 1));
Call(put_2816, V.Undef, GetC(GetC(E_993, "hog", ref _ic1074[1434]), "fs", ref _ic1074[1435]), GetI(LS_2815, 2));
Call(set_1050, V.Undef, GetC(GetC(E_993, "hog", ref _ic1074[1436]), "domeB", ref _ic1074[1437]), ((V)("d")), ((V)(dB_2813.Str)));
Call(set_1050, V.Undef, GetC(GetC(E_993, "hog", ref _ic1074[1438]), "domeF", ref _ic1074[1439]), ((V)("d")), ((V)(dF_2814.Str)));
} else {
if (Truthy((GetC(E_993, "mane", ref _ic1074[1440]) is var _t3042 && !Truthy(_t3042) ? _t3042 : GetC(R_992, "spk", ref _ic1074[1441])))) {
V K_3043 = default;
V cx0_3044 = default;
V cy0_3045 = default;
double grow_3046 = 0;
V tris_3047 = default;
double cY_3048 = 0;
double sY_3049 = 0;
V rot_3050 = default;
V pth_3051 = default;
K_3043 = GetC(R_992, "spk", ref _ic1074[1442]);
{ V _t3052 = GetC(K_3043, "C", ref _ic1074[1443]);
{ V _t3053 = ListOf(_t3052);
{ V _t3054 = GetIdx(_t3053, 0D);
cx0_3044 = _t3054; }
{ V _t3055 = GetIdx(_t3053, 1D);
cy0_3045 = _t3055; }
} }
grow_3046 = (1D + (H404(ToNum(GetC(P_989, "wide", ref _ic1074[1444])), 0D, 1D) * 0.12));
tris_3047 = Arr();
cY_3048 = FdLibm.Cos(yh_1006);
sY_3049 = FdLibm.Sin(yh_1006);
rot_3050 = FnTup((V _arrowThis3063, int _argc3056, V v_3062, V _a3059, V _a3060, V _a3061, V[] _rest3057) => {
double x1_3064 = 0;
double z0_3065 = 0;
x1_3064 = ((ToNum(GetI(v_3062, 0)) * cY_3048) + (ToNum(GetI(v_3062, 2)) * sY_3049));
z0_3065 = (((-ToNum(GetI(v_3062, 0))) * sY_3049) + (ToNum(GetI(v_3062, 2)) * cY_3048));
return new Tup(((V)(x1_3064)), ((V)(((ToNum(GetI(v_3062, 1)) * cp_1015) - (z0_3065 * sp_1016)))), ((V)(((ToNum(GetI(v_3062, 1)) * sp_1016) + (z0_3065 * cp_1015)))));
return default;
}, 1, "", true);
{
foreach (V _k3066 in new JsIter(GetC(K_3043, "list", ref _ic1074[1445]))) {
V q_3067 = default;
q_3067 = _k3066;
double sT_3068 = 0;
double ct2_3069 = 0;
double st2_3070 = 0;
Tup d_3071 = default;
Tup tg_3072 = default;
V pr_3073 = default;
sT_3068 = FdLibm.Sin(ToNum(GetC(q_3067, "th", ref _ic1074[1446])));
ct2_3069 = FdLibm.Cos(ToNum(GetC(q_3067, "t", ref _ic1074[1447])));
st2_3070 = FdLibm.Sin(ToNum(GetC(q_3067, "t", ref _ic1074[1448])));
d_3071 = CallT(rot_3050, V.Undef, Arr(((V)((sT_3068 * ct2_3069))), ((V)((sT_3068 * st2_3070))), ((V)((-FdLibm.Cos(ToNum(GetC(q_3067, "th", ref _ic1074[1449]))))))));
tg_3072 = CallT(rot_3050, V.Undef, (Truthy(GetC(q_3067, "th", ref _ic1074[1450])) ? Arr(((V)((-st2_3070))), ((V)(ct2_3069)), ((V)(0D))) : Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))));
pr_3073 = FnTup((V _arrowThis3082, int _argc3074, V rr_3080, V ww_3081, V _a3078, V _a3079, V[] _rest3075) => {
return CallT(headT_1034, V.Undef, Add(Add(cx0_3044, ((V)((ToNum(d_3071.Get(0)) * ToNum(rr_3080))))), ((V)((ToNum(tg_3072.Get(0)) * ToNum(ww_3081))))), Add(Add(cy0_3045, ((V)((ToNum(d_3071.Get(1)) * ToNum(rr_3080))))), ((V)((ToNum(tg_3072.Get(1)) * ToNum(ww_3081))))));
}, 2, "", true);
PushC(tris_3047, ref _mc1306[217], Arr(d_3071.Get(2), Call(pr_3073, V.Undef, ((V)((ToNum(GetC(K_3043, "rb", ref _ic1074[1451])) * 0.9))), GetC(K_3043, "w", ref _ic1074[1452])), Call(pr_3073, V.Undef, ((V)((ToNum(GetC(K_3043, "rt", ref _ic1074[1453])) * grow_3046))), ((V)(0D))), Call(pr_3073, V.Undef, ((V)((ToNum(GetC(K_3043, "rb", ref _ic1074[1454])) * 0.9))), ((V)((-ToNum(GetC(K_3043, "w", ref _ic1074[1455]))))))));
}
}
InvokeC(tris_3047, "sort", ref _mc1306[218], Fn((V _arrowThis3091, int _argc3083, V a_3089, V b_3090, V _a3087, V _a3088, V[] _rest3084) => {
return ((V)((ToNum(GetI(a_3089, 0)) - ToNum(GetI(b_3090, 0)))));
}, 2, "", true));
pth_3051 = Fn((V _arrowThis3099, int _argc3092, V L_3098, V _a3095, V _a3096, V _a3097, V[] _rest3093) => {
MC[] _mc3116 = _mc;
return InvokeC(InvokeC(L_3098, "map", ref _mc3116[219], Fn((V _arrowThis3115, int _argc3100, V _a3102, V _a3103, V _a3104, V _a3105, V[] _rest3101) => {
V z_3108 = default;
V a_3110 = default;
V b_3112 = default;
V c_3114 = default;
{ V _t3106 = ListOf(_a3102);
{ V _t3107 = GetIdx(_t3106, 0D);
z_3108 = _t3107; }
{ V _t3109 = GetIdx(_t3106, 1D);
a_3110 = _t3109; }
{ V _t3111 = GetIdx(_t3106, 2D);
b_3112 = _t3111; }
{ V _t3113 = GetIdx(_t3106, 3D);
c_3114 = _t3113; }
}
return ((V)(JsStrBuf.Begin().S("M").N(H408(ToNum(GetI(a_3110, 0)))).S(" ").N(H408(ToNum(GetI(a_3110, 1)))).S(" L").N(H408(ToNum(GetI(b_3112, 0)))).S(" ").N(H408(ToNum(GetI(b_3112, 1)))).S(" L").N(H408(ToNum(GetI(c_3114, 0)))).S(" ").N(H408(ToNum(GetI(c_3114, 1)))).S("Z").End()));
}, 1, "", true)), "join", ref _mc3116[220], ((V)(" ")));
}, 1, "", true);
Call(set_1050, V.Undef, GetC(E_993, "mane", ref _ic1074[1456]), ((V)("d")), Call(pth_3051, V.Undef, InvokeC(tris_3047, "filter", ref _mc1306[221], Fn((V _arrowThis3124, int _argc3117, V t_3123, V _a3120, V _a3121, V _a3122, V[] _rest3118) => {
return (LtN(GetI(t_3123, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
if (Truthy(GetC(E_993, "maneF", ref _ic1074[1457]))) {
Call(set_1050, V.Undef, GetC(E_993, "maneF", ref _ic1074[1458]), ((V)("d")), Call(pth_3051, V.Undef, InvokeC(tris_3047, "filter", ref _mc1306[222], Fn((V _arrowThis3132, int _argc3125, V t_3131, V _a3128, V _a3129, V _a3130, V[] _rest3126) => {
return (GeN(GetI(t_3131, 0), 0.18) ? V.True : V.False);
}, 1, "", true))));
}
} else {
if (Truthy(GetC(E_993, "mane", ref _ic1074[1459]))) {
double k_3133 = 0;
double rp_3134 = 0;
double tt_3135 = 0;
V HC_3136 = default;
V T_3137 = default;
k_3133 = ((1D + (H404(ToNum(GetC(P_989, "wide", ref _ic1074[1460])), 0D, 1D) * 0.1)) + (Max(0D, sq_1022) * 0.05));
rp_3134 = (0.025 + (H404(ToNum(GetC(P_989, "wide", ref _ic1074[1461])), 0D, 1D) * 0.05));
tt_3135 = (ToNum(now_990) / 260D);
HC_3136 = (GetC(GetC(D_991, "mane", ref _ic1074[1462]), "c", ref _ic1074[1463]) is var _t3138 && Truthy(_t3138) ? _t3138 : Arr(HX_996, HY_997));
T_3137 = (SEqS(GetC(GetC(D_991, "mane", ref _ic1074[1464]), "mode", ref _ic1074[1465]), "body") ? glob_1028 : headT_1034);
Call(set_1050, V.Undef, GetC(E_993, "mane", ref _ic1074[1466]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "mane", ref _ic1074[1467]), FnTup((V _arrowThis3147, int _argc3139, V x_3145, V y_3146, V _a3143, V _a3144, V[] _rest3140) => {
IC[] _ic3152 = _ic;
double dx_3148 = 0;
double dy_3149 = 0;
double th_3150 = 0;
double m_3151 = 0;
dx_3148 = (ToNum(x_3145) - ToNum(GetI(HC_3136, 0)));
dy_3149 = (ToNum(y_3146) - ToNum(GetI(HC_3136, 1)));
th_3150 = FdLibm.Atan2(dy_3149, dx_3148);
m_3151 = (k_3133 * (1D + ((rp_3134 * H404(ToNum(GetC(P_989, "wide", ref _ic3152[1468])), 0D, 1D)) * FdLibm.Sin((th_3150 * 7D)))));
return CallT(T_3137, V.Undef, Add(GetI(HC_3136, 0), ((V)((dx_3148 * m_3151)))), Add(GetI(HC_3136, 1), ((V)((dy_3149 * m_3151)))));
return default;
}, 2, "", true)));
}
}
}
}
InvokeC((GetC(E_993, "hx", ref _ic1074[1470]) is var _t3163 && Truthy(_t3163) ? _t3163 : Arr()), "forEach", ref _mc1306[223], Fn((V _arrowThis3161, int _argc3153, V el_3159, V i_3160, V _a3157, V _a3158, V[] _rest3154) => {
IC[] _ic3162 = _ic;
return Call(set_1050, V.Undef, el_3159, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_992, "hx", ref _ic3162[1469]), i_3160), wrapF_1040));
}, 2, "", true));
if (Truthy(GetLen(GetC(E_993, "crown", ref _ic1074[1471])))) {
double ang_3164 = 0;
V bx_3165 = default;
V by_3166 = default;
double c_3167 = 0;
double sn_3168 = 0;
ang_3164 = (((((ToNum(GetC(P_989, "earR", ref _ic1074[1472])) - ToNum(GetC(P_989, "earL", ref _ic1074[1473]))) * 0.25) - (ToNum((GetC(I_988, "ed", ref _ic1074[1474]) is var _t3169 && Truthy(_t3169) ? _t3169 : ((V)(0D)))) * 2.5)) + (ToNum(GetC(P_989, "htilt", ref _ic1074[1475])) * 0.3)) * D2R_11);
{ V _t3170 = GetC(D_991, "crownBase", ref _ic1074[1476]);
{ V _t3171 = ListOf(_t3170);
{ V _t3172 = GetIdx(_t3171, 0D);
bx_3165 = _t3172; }
{ V _t3173 = GetIdx(_t3171, 1D);
by_3166 = _t3173; }
} }
c_3167 = FdLibm.Cos(ang_3164);
sn_3168 = FdLibm.Sin(ang_3164);
InvokeC(GetC(E_993, "crown", ref _ic1074[1481]), "forEach", ref _mc1306[224], Fn((V _arrowThis3182, int _argc3174, V el_3180, V i_3181, V _a3178, V _a3179, V[] _rest3175) => {
IC[] _ic3183 = _ic;
return Call(set_1050, V.Undef, el_3180, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_992, "crown", ref _ic3183[1477]), i_3181), FnTup((V _arrowThis3192, int _argc3184, V x_3190, V y_3191, V _a3188, V _a3189, V[] _rest3185) => {
IC[] _ic3195 = _ic;
double vx_3193 = 0;
double vy_3194 = 0;
vx_3193 = (ToNum(x_3190) - ToNum(bx_3165));
vy_3194 = (ToNum(y_3191) - ToNum(by_3166));
return CallT(sph_1036, V.Undef, ((V)((ToNum(Add(bx_3165, ((V)((vx_3193 * c_3167))))) - (vy_3194 * sn_3168)))), Add(Add(Add(Add(by_3166, ((V)((vx_3193 * sn_3168)))), ((V)((vy_3194 * c_3167)))), ((V)((Min(0D, sq_1022) * 2D)))), (GetC(D_991, "crownDy", ref _ic3195[1478]) is var _t3196 && Truthy(_t3196) ? _t3196 : ((V)(0D)))), (!GetC(D_991, "crownZ", ref _ic3195[1480]).IsNullish ? GetC(D_991, "crownZ", ref _ic3195[1479]) : ((V)((-3D)))));
return default;
}, 2, "", true)));
}, 2, "", true));
}
if (Truthy(GetLen(GetC(E_993, "pup", ref _ic1074[1482])))) {
V pcx_3197 = default;
V pcy_3198 = default;
V pr_3199 = default;
V BX_3200 = default;
V BY_3201 = default;
V BW_3202 = default;
V BH_3203 = default;
double t_3204 = 0;
double pdt_3205 = 0;
double pj_3206 = 0;
double fb_3207 = 0;
double td_3208 = 0;
double tl_3209 = 0;
double ca_3210 = 0;
double sa_3211 = 0;
double sq_3212 = 0;
double bl_3213 = 0;
{ V _t3214 = (GetC(D_991, "pupC", ref _ic1074[1483]) is var _t3215 && Truthy(_t3215) ? _t3215 : Arr(((V)(50D)), ((V)(71D)), ((V)(11D))));
{ V _t3216 = ListOf(_t3214);
{ V _t3217 = GetIdx(_t3216, 0D);
pcx_3197 = _t3217; }
{ V _t3218 = GetIdx(_t3216, 1D);
pcy_3198 = _t3218; }
{ V _t3219 = GetIdx(_t3216, 2D);
pr_3199 = _t3219; }
} }
{ V _t3220 = GetC(D_991, "body", ref _ic1074[1484]);
{ V _t3221 = ListOf(_t3220);
{ V _t3222 = GetIdx(_t3221, 0D);
BX_3200 = _t3222; }
{ V _t3223 = GetIdx(_t3221, 1D);
BY_3201 = _t3223; }
{ V _t3224 = GetIdx(_t3221, 2D);
BW_3202 = _t3224; }
{ V _t3225 = GetIdx(_t3221, 3D);
BH_3203 = _t3225; }
} }
t_3204 = (ToNum(now_990) / 1000D);
pdt_3205 = (Truthy(GetC(I_988, "pjT", ref _ic1074[1486])) ? Min(0.05, ((ToNum(now_990) - ToNum(GetC(I_988, "pjT", ref _ic1074[1485]))) / 1000D)) : 0.016);
SetC(I_988, "pjT", now_990, ref _ic1074[1487]);
SetC(I_988, "pj", Add((GetC(I_988, "pj", ref _ic1074[1488]) is var _t3226 && Truthy(_t3226) ? _t3226 : ((V)(0D))), ((V)((((Truthy(InvokeC(NewRegExp(RX4, "dance", ""), "test", ref _mc1306[225], GetC(GetC(I_988, "cur", ref _ic1074[1489]), "name", ref _ic1074[1490]))) ? 1D : 0D) - ToNum((GetC(I_988, "pj", ref _ic1074[1491]) is var _t3227 && Truthy(_t3227) ? _t3227 : ((V)(0D))))) * Min(1D, (pdt_3205 * 5D)))))), ref _ic1074[1492]);
pj_3206 = H402(ToNum(GetC(I_988, "pj", ref _ic1074[1493])));
fb_3207 = (ToNum(Add(pcy_3198, pr_3199)) - 1D);
td_3208 = ((((FdLibm.Sin((t_3204 * 1.3)) * 6D) * (1D - pj_3206)) + ((FdLibm.Sin(((t_3204 * System.Math.PI) * 2D)) * 9D) * pj_3206)) + (H404(ToNum((GetC(I_988, "ed", ref _ic1074[1494]) is var _t3228 && Truthy(_t3228) ? _t3228 : ((V)(0D)))), (-4D), 4D) * 2D));
tl_3209 = (td_3208 * D2R_11);
ca_3210 = FdLibm.Cos(tl_3209);
sa_3211 = FdLibm.Sin(tl_3209);
sq_3212 = ((((FdLibm.Sin((t_3204 * 2.6)) * 0.03) * (1D - pj_3206)) - ((H404(ToNum((GetC(P_989, "sq", ref _ic1074[1495]) is var _t3229 && Truthy(_t3229) ? _t3229 : ((V)(0D)))), (-0.3), 0.3) * 0.7) * pj_3206)) + (H404(ToNum((GetC(I_988, "ld", ref _ic1074[1496]) is var _t3230 && Truthy(_t3230) ? _t3230 : ((V)(0D)))), (-6D), 6D) * 0.008));
bl_3213 = (((ToNum(now_990) % 3400D) < 150D) ? 0.12 : 1D);
InvokeC(GetC(E_993, "pup", ref _ic1074[1527]), "forEach", ref _mc1306[226], Fn((V _arrowThis3239, int _argc3231, V el_3237, V i_3238, V _a3235, V _a3236, V[] _rest3232) => {
IC[] _ic3245 = _ic;
V h_3240 = default;
double ea_3241 = 0;
double ec_3242 = 0;
double es_3243 = 0;
double cs_3244 = 0;
h_3240 = GetK(GetC(D_991, "pup", ref _ic3245[1497]), i_3238);
ea_3241 = (Truthy(GetC(h_3240, "ear", ref _ic3245[1500])) ? ((((-ToNum(GetI(GetC(h_3240, "ear", ref _ic3245[1498]), 2))) * (((5D + ((FdLibm.Sin(((t_3204 * 2.6) - 0.9)) * 5D) * (1D - pj_3206))) + ((System.Math.Abs(FdLibm.Sin((((t_3204 * System.Math.PI) * 2D) - 0.6))) * 16D) * pj_3206)) + (H404(ToNum((GetC(I_988, "ld", ref _ic3245[1499]) is var _t3246 && Truthy(_t3246) ? _t3246 : ((V)(0D)))), (-6D), 6D) * 1.2))) * D2R_11) - ((td_3208 * 0.5) * D2R_11)) : 0D);
ec_3242 = FdLibm.Cos(ea_3241);
es_3243 = FdLibm.Sin(ea_3241);
cs_3244 = (Truthy(GetC(h_3240, "cheek", ref _ic3245[1501])) ? (1D + (pj_3206 * 0.18)) : 1D);
if (Truthy((((GetC(h_3240, "shine", ref _ic3245[1502]) is var _t3247 && Truthy(_t3247) ? _t3247 : GetC(h_3240, "mouthLine", ref _ic3245[1503])) is var _t3248 && Truthy(_t3248) ? _t3248 : GetC(h_3240, "joy", ref _ic3245[1504])) is var _t3249 && Truthy(_t3249) ? _t3249 : GetC(h_3240, "cheek", ref _ic3245[1505])))) {
Call(set_1050, V.Undef, el_3237, ((V)("opacity")), ((V)(H408((Truthy(GetC(h_3240, "joy", ref _ic3245[1509])) ? pj_3206 : (Truthy(GetC(h_3240, "cheek", ref _ic3245[1508])) ? Min(1D, ToNum(Add((GetC(h_3240, "op", ref _ic3245[1506]) is var _t3250 && Truthy(_t3250) ? _t3250 : ((V)(1D))), ((V)((pj_3206 * 0.4)))))) : (ToNum((GetC(h_3240, "op", ref _ic3245[1507]) is var _t3251 && Truthy(_t3251) ? _t3251 : ((V)(1D)))) * (1D - pj_3206))))))));
}
Call(set_1050, V.Undef, el_3237, ((V)("d")), Call(toD_32, V.Undef, GetK(GetC(R_992, "pup", ref _ic3245[1510]), i_3238), FnTup((V _arrowThis3260, int _argc3252, V x_3258, V y_3259, V _a3256, V _a3257, V[] _rest3253) => {
IC[] _ic3270 = _ic;
double u0_3261 = 0;
double v0_3262 = 0;
double zp_3263 = 0;
double p_3264 = 0;
double q_3265 = 0;
double dx_3266 = 0;
double v_3267 = 0;
double wc_3268 = 0;
double zb_3269 = 0;
if (Truthy(GetC(h_3240, "eye", ref _ic3270[1511]))) {
double dy_3271 = 0;
dy_3271 = (ToNum(y_3259) - ToNum(GetI(GetC(h_3240, "eye", ref _ic3270[1512]), 1)));
y_3259 = ((V)(((ToNum(GetI(GetC(h_3240, "eye", ref _ic3270[1513]), 1)) - (pj_3206 * 0.5)) + (dy_3271 * ((dy_3271 > 0D) ? (bl_3213 * (1D - (1.75 * pj_3206))) : bl_3213)))));
}
if (Truthy(GetC(h_3240, "joy", ref _ic3270[1514]))) {
y_3259 = Add(GetI(GetC(h_3240, "joy", ref _ic3270[1515]), 1), ((V)(((ToNum(y_3259) - ToNum(GetI(GetC(h_3240, "joy", ref _ic3270[1516]), 1))) * Max(0.05, pj_3206)))));
}
if (Truthy(GetC(h_3240, "cheek", ref _ic3270[1517]))) {
x_3258 = Add(GetI(GetC(h_3240, "cheek", ref _ic3270[1518]), 0), ((V)(((ToNum(x_3258) - ToNum(GetI(GetC(h_3240, "cheek", ref _ic3270[1519]), 0))) * cs_3244))));
y_3259 = Add(GetI(GetC(h_3240, "cheek", ref _ic3270[1520]), 1), ((V)(((ToNum(y_3259) - ToNum(GetI(GetC(h_3240, "cheek", ref _ic3270[1521]), 1))) * cs_3244))));
}
if (Truthy(GetC(h_3240, "ear", ref _ic3270[1522]))) {
double p_3272 = 0;
double q_3273 = 0;
p_3272 = (ToNum(x_3258) - ToNum(GetI(GetC(h_3240, "ear", ref _ic3270[1523]), 0)));
q_3273 = (ToNum(y_3259) - ToNum(GetI(GetC(h_3240, "ear", ref _ic3270[1524]), 1)));
x_3258 = ((V)((ToNum(Add(GetI(GetC(h_3240, "ear", ref _ic3270[1525]), 0), ((V)((p_3272 * ec_3242))))) - (q_3273 * es_3243))));
y_3259 = Add(Add(GetI(GetC(h_3240, "ear", ref _ic3270[1526]), 1), ((V)((p_3272 * es_3243)))), ((V)((q_3273 * ec_3242))));
}
u0_3261 = (ToNum(x_3258) - ToNum(pcx_3197));
v0_3262 = (ToNum(y_3259) - ToNum(pcy_3198));
zp_3263 = ((System.Math.Sqrt(Max(0D, (1D - (((u0_3261 * u0_3261) + (v0_3262 * v0_3262)) / (ToNum(pr_3199) * ToNum(pr_3199)))))) * ToNum(pr_3199)) * 0.5);
x_3258 = Add(pcx_3197, ((V)((u0_3261 * (1D - (sq_3212 * 0.5))))));
y_3259 = ((V)((fb_3207 + ((ToNum(y_3259) - fb_3207) * (1D + sq_3212)))));
p_3264 = (ToNum(x_3258) - ToNum(pcx_3197));
q_3265 = (ToNum(y_3259) - fb_3207);
x_3258 = ((V)((ToNum(Add(pcx_3197, ((V)((p_3264 * ca_3210))))) - (q_3265 * sa_3211))));
y_3259 = ((V)(((fb_3207 + (p_3264 * sa_3211)) + (q_3265 * ca_3210))));
dx_3266 = (ToNum(x_3258) - ToNum(BX_3200));
v_3267 = H404(((ToNum(y_3259) - ToNum(BY_3201)) / ToNum(BH_3203)), (-1D), 1D);
wc_3268 = (ToNum(BW_3202) * System.Math.Sqrt((1D - ((v_3267 * v_3267) * 0.36))));
zb_3269 = System.Math.Sqrt(Max(0D, ((wc_3268 * wc_3268) - (dx_3266 * dx_3266))));
return CallT(glob_1028, V.Undef, Add(Add(BX_3200, ((V)((dx_3266 * cyb_1011)))), ((V)(((zb_3269 + zp_3263) * syb_1012)))), y_3259);
return default;
}, 2, "", true)));
return default;
}, 2, "", true));
Call(set_1050, V.Undef, GetC(GetC(I_988, "pg", ref _ic1074[1528]), "pup", ref _ic1074[1529]), ((V)("opacity")), ((V)(H408(H402(((cyb_1011 + 0.15) / 0.35))))));
}
if (Truthy(GetC(E_993, "cr", ref _ic1074[1530]))) {
V C_3274 = default;
V Q_3275 = default;
double N_3276 = 0;
V W_3277 = default;
V ty_3278 = default;
V keys2_3279 = default;
V RB_3280 = default;
V rS_3281 = default;
V pt_3282 = default;
V dep_3283 = default;
V P2_3284 = default;
V hx_3285 = default;
V cD_3286 = default;
V cB_3287 = default;
V cL_3288 = default;
V mix_3289 = default;
V vis_3290 = default;
double k0_3291 = 0;
V run_3292 = default;
V line_3293 = default;
Call(set_1050, V.Undef, GetI(GetC(GetC(E_993, "cr", ref _ic1074[1531]), "mk", ref _ic1074[1532]), 0), ((V)("d")), InvokeC(GetC(E_993, "body", ref _ic1074[1533]), "getAttribute", ref _mc1306[227], ((V)("d"))));
Call(set_1050, V.Undef, GetI(GetC(GetC(E_993, "cr", ref _ic1074[1534]), "mk", ref _ic1074[1535]), 1), ((V)("d")), skD_1053);
C_3274 = GetC(GetC(D_991, "collar", ref _ic1074[1536]), "ring", ref _ic1074[1537]);
Q_3275 = GetC(E_993, "cr", ref _ic1074[1538]);
N_3276 = 48D;
W_3277 = GetC(C_3274, "w", ref _ic1074[1539]);
ty_3278 = Fn((V _arrowThis3301, int _argc3294, V t_3300, V _a3297, V _a3298, V _a3299, V[] _rest3295) => {
IC[] _ic3303 = _ic;
double c_3302 = 0;
c_3302 = FdLibm.Cos(ToNum(t_3300));
return Add(GetC(C_3274, "ys", ref _ic3303[1540]), ((V)(((ToNum(((c_3302 >= 0D) ? GetC(C_3274, "af", ref _ic3303[1541]) : GetC(C_3274, "ab", ref _ic3303[1542]))) * c_3302) * c_3302))));
return default;
}, 1, "", true);
keys2_3279 = keys_1056;
SetC(keys2_3279, "collar", ((V)(1.5)), ref _ic1074[1543]);
RB_3280 = GetC(D_991, "body", ref _ic1074[1544]);
rS_3281 = Fn((V _arrowThis3311, int _argc3304, V y_3310, V _a3307, V _a3308, V _a3309, V[] _rest3305) => {
IC[] _ic3314 = _ic;
double a_3312 = 0;
double b_3313 = 0;
a_3312 = ((ToNum(y_3310) - ToNum(HY_997)) / ToNum(SRY_1001));
b_3313 = ((ToNum(y_3310) - ToNum(GetI(RB_3280, 1))) / ToNum(GetI(RB_3280, 3)));
return Add(((V)(Max((((a_3312 * a_3312) < 1D) ? (ToNum(SR_999) * System.Math.Sqrt((1D - (a_3312 * a_3312)))) : 0D), (((b_3313 * b_3313) < 1D) ? (ToNum(GetI(RB_3280, 2)) * System.Math.Sqrt((1D - (b_3313 * b_3313)))) : 0D)))), (GetC(C_3274, "pad", ref _ic3314[1545]) is var _t3315 && Truthy(_t3315) ? _t3315 : ((V)(0.25))));
return default;
}, 1, "", true);
pt_3282 = FnTup((V _arrowThis3324, int _argc3316, V t_3322, V dy_3323, V _a3320, V _a3321, V[] _rest3317) => {
V y_3325 = default;
V r_3326 = default;
y_3325 = Add(Call(ty_3278, V.Undef, t_3322), dy_3323);
r_3326 = Call(rS_3281, V.Undef, y_3325);
return CallT(byw_1048, V.Undef, ((V)((50D + (ToNum(r_3326) * FdLibm.Sin(ToNum(t_3322)))))), y_3325, ((V)((ToNum(r_3326) * FdLibm.Cos(ToNum(t_3322))))));
return default;
}, 2, "", true);
dep_3283 = Fn((V _arrowThis3334, int _argc3327, V t_3333, V _a3330, V _a3331, V _a3332, V[] _rest3328) => {
IC[] _ic3335 = _ic;
return ((V)(((((-ToNum(GetC(C_3274, "rx", ref _ic3335[1546]))) * FdLibm.Sin(ToNum(t_3333))) * syb_1012) + ((ToNum(GetC(C_3274, "rz", ref _ic3335[1547])) * FdLibm.Cos(ToNum(t_3333))) * cyb_1011))));
}, 1, "", true);
P2_3284 = Fn((V _arrowThis3343, int _argc3336, V q_3342, V _a3339, V _a3340, V _a3341, V[] _rest3337) => {
return ((V)(JsStrBuf.Begin().N(H408(ToNum(GetI(q_3342, 0)))).S(" ").N(H408(ToNum(GetI(q_3342, 1)))).End()));
}, 1, "", true);
hx_3285 = FnTup((V _arrowThis3351, int _argc3344, V c_3350, V _a3347, V _a3348, V _a3349, V[] _rest3345) => {
MC[] _mc3352 = _mc;
return new Tup(((V)(ParseInt(InvokeC(c_3350, "slice", ref _mc3352[228], ((V)(1D)), ((V)(3D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3350, "slice", ref _mc3352[229], ((V)(3D)), ((V)(5D))), ((V)(16D))))), ((V)(ParseInt(InvokeC(c_3350, "slice", ref _mc3352[230], ((V)(5D)), ((V)(7D))), ((V)(16D))))));
}, 1, "", true);
cD_3286 = Call(hx_3285, V.Undef, GetC(C_3274, "dark", ref _ic1074[1548]));
cB_3287 = Call(hx_3285, V.Undef, GetC(GetC(D_991, "collar", ref _ic1074[1549]), "fill", ref _ic1074[1550]));
cL_3288 = Call(hx_3285, V.Undef, GetC(C_3274, "light", ref _ic1074[1551]));
mix_3289 = Fn((V _arrowThis3362, int _argc3353, V a_3359, V b_3360, V f_3361, V _a3358, V[] _rest3354) => {
MC[] _mc3372 = _mc;
return InvokeC(a_3359, "map", ref _mc3372[231], Fn((V _arrowThis3371, int _argc3363, V v_3369, V i_3370, V _a3367, V _a3368, V[] _rest3364) => {
return ((V)(Round(ToNum(Add(v_3369, ((V)(((ToNum(GetK(b_3360, i_3370)) - ToNum(v_3369)) * ToNum(f_3361)))))))));
}, 2, "", true));
}, 3, "", true);
vis_3290 = Arr();
{
double i_3373 = 0;
i_3373 = 0D;
while (true) {
if (!((i_3373 < N_3276))) break;
double t0_3375 = 0;
double t1_3376 = 0;
double tm_3377 = 0;
V seg_3378 = default;
double nx_3379 = 0;
double nz_3380 = 0;
double lam_3381 = 0;
V col_3382 = default;
V cs_3383 = default;
t0_3375 = ((i_3373 / N_3276) * TAU_12);
t1_3376 = (((i_3373 + 1D) / N_3276) * TAU_12);
tm_3377 = ((t0_3375 + t1_3376) / 2D);
seg_3378 = GetIdx(GetC(Q_3275, "segs", ref _ic1074[1552]), i_3373);
if (LeN(Call(dep_3283, V.Undef, ((V)(tm_3377))), 0D)) {
InvokeC(seg_3378, "setAttribute", ref _mc1306[232], ((V)("d")), ((V)("")));
goto _cont3374;
}
PushC(vis_3290, ref _mc1306[233], ((V)(i_3373)));
nx_3379 = ((FdLibm.Sin(tm_3377) * cyb_1011) + (FdLibm.Cos(tm_3377) * syb_1012));
nz_3380 = (((-FdLibm.Sin(tm_3377)) * syb_1012) + (FdLibm.Cos(tm_3377) * cyb_1011));
lam_3381 = H404(((((-0.42) * nx_3379) + (0.9 * nz_3380)) / 0.993), 0D, 1D);
col_3382 = ((lam_3381 < 0.6) ? Call(mix_3289, V.Undef, cD_3286, cB_3287, ((V)((lam_3381 / 0.6)))) : Call(mix_3289, V.Undef, cB_3287, cL_3288, ((V)((((lam_3381 - 0.6) / 0.4) * 0.45)))));
cs_3383 = ((V)(JsStrBuf.Begin().S("rgb(").V(InvokeC(col_3382, "join", ref _mc1306[234], ((V)(",")))).S(")").End()));
Call(set_1050, V.Undef, seg_3378, ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3282, V.Undef, ((V)(t0_3375)), ((V)(0D))), Call(pt_3282, V.Undef, ((V)(t1_3376)), ((V)(0D))), Call(pt_3282, V.Undef, ((V)(t1_3376)), W_3277), Call(pt_3282, V.Undef, ((V)(t0_3375)), W_3277)), "map", ref _mc1306[235], P2_3284), "join", ref _mc1306[236], ((V)("L")))).S("Z").End())));
Call(set_1050, V.Undef, seg_3378, ((V)("fill")), cs_3383);
Call(set_1050, V.Undef, seg_3378, ((V)("stroke")), cs_3383);
_cont3374: ;
i_3373++;
}
}
k0_3291 = 0D;
{
double j_3384 = 0;
j_3384 = 0D;
while (true) {
if (!(Lt(((V)(j_3384)), GetLen(vis_3290)))) break;
if (!SEqN(GetIdx(vis_3290, ((ToNum(Add(((V)(j_3384)), GetLen(vis_3290))) - 1D) % ToNum(GetLen(vis_3290)))), ((ToNum(Add(GetIdx(vis_3290, j_3384), ((V)(N_3276)))) - 1D) % N_3276))) {
k0_3291 = j_3384;
break;
}
j_3384++;
}
}
run_3292 = InvokeC(InvokeC(vis_3290, "slice", ref _mc1306[238], ((V)(k0_3291))), "concat", ref _mc1306[239], InvokeC(vis_3290, "slice", ref _mc1306[237], ((V)(0D)), ((V)(k0_3291))));
line_3293 = Fn((V _arrowThis3393, int _argc3386, V dy_3392, V _a3389, V _a3390, V _a3391, V[] _rest3387) => {
MC[] _mc3402 = _mc;
return ((V)((Truthy(GetLen(run_3292)) ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(run_3292, "map", ref _mc3402[240], Fn((V _arrowThis3401, int _argc3394, V i_3400, V _a3397, V _a3398, V _a3399, V[] _rest3395) => {
return Call(P2_3284, V.Undef, Call(pt_3282, V.Undef, ((V)(((ToNum(i_3400) / N_3276) * TAU_12))), dy_3392));
}, 1, "", true)), "concat", ref _mc3402[241], Arr(Call(P2_3284, V.Undef, Call(pt_3282, V.Undef, ((V)(((ToNum(Add(GetIdx(run_3292, (ToNum(GetLen(run_3292)) - 1D)), ((V)(1D)))) / N_3276) * TAU_12))), dy_3392)))), "join", ref _mc3402[242], ((V)("L")))).End() : "")));
}, 1, "", true);
Call(set_1050, V.Undef, GetC(Q_3275, "sh", ref _ic1074[1553]), ((V)("d")), Call(line_3293, V.Undef, Add(W_3277, ((V)(0.7)))));
Call(set_1050, V.Undef, GetC(Q_3275, "hl", ref _ic1074[1554]), ((V)("d")), Call(line_3293, V.Undef, ((V)(0.45))));
Call(set_1050, V.Undef, GetC(Q_3275, "lo", ref _ic1074[1555]), ((V)("d")), Call(line_3293, V.Undef, ((V)((ToNum(W_3277) - 0.35)))));
Call(set_1050, V.Undef, GetC(Q_3275, "st", ref _ic1074[1556]), ((V)("d")), Call(line_3293, V.Undef, ((V)((ToNum(W_3277) * 0.5)))));
{
V db_3403 = default;
double o_3404 = 0;
double d1_3405 = 0;
double d2_3406 = 0;
V Bq_3407 = default;
db_3403 = Call(dep_3283, V.Undef, ((V)(System.Math.PI)));
o_3404 = H402(((ToNum(db_3403) - 5D) / 5D));
d1_3405 = (2.4 / ToNum(GetC(C_3274, "rz", ref _ic1074[1557])));
d2_3406 = (1.25 / ToNum(GetC(C_3274, "rz", ref _ic1074[1558])));
Bq_3407 = Fn((V _arrowThis3417, int _argc3408, V a_3414, V y0_3415, V y1_3416, V _a3413, V[] _rest3409) => {
MC[] _mc3418 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(Call(pt_3282, V.Undef, ((V)((System.Math.PI - ToNum(a_3414)))), y0_3415), Call(pt_3282, V.Undef, Add(((V)(System.Math.PI)), a_3414), y0_3415), Call(pt_3282, V.Undef, Add(((V)(System.Math.PI)), a_3414), y1_3416), Call(pt_3282, V.Undef, ((V)((System.Math.PI - ToNum(a_3414)))), y1_3416)), "map", ref _mc3418[243], P2_3284), "join", ref _mc3418[244], ((V)("L")))).S("Z").End()));
}, 3, "", true);
if ((o_3404 > 0.01)) {
Call(set_1050, V.Undef, GetC(Q_3275, "bk", ref _ic1074[1559]), ((V)("d")), Call(Bq_3407, V.Undef, ((V)(d1_3405)), ((V)((-0.9))), Add(W_3277, ((V)(0.9)))));
Call(set_1050, V.Undef, GetC(Q_3275, "bki", ref _ic1074[1560]), ((V)("d")), Call(Bq_3407, V.Undef, ((V)(d2_3406)), ((V)(0.25)), ((V)((ToNum(W_3277) - 0.25)))));
Call(set_1050, V.Undef, GetC(Q_3275, "bkp", ref _ic1074[1561]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(P2_3284, V.Undef, Call(pt_3282, V.Undef, ((V)((System.Math.PI - d2_3406))), ((V)((ToNum(W_3277) / 2D)))))).S("L").V(Call(P2_3284, V.Undef, Call(pt_3282, V.Undef, ((V)((System.Math.PI + (d1_3405 * 0.15)))), ((V)((ToNum(W_3277) / 2D)))))).End())));
} else {
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1306[245], Fn((V _arrowThis3426, int _argc3419, V k_3425, V _a3422, V _a3423, V _a3424, V[] _rest3420) => {
return Call(set_1050, V.Undef, GetK(Q_3275, k_3425), ((V)("d")), ((V)("")));
}, 1, "", true));
}
InvokeC(Arr(((V)("bk")), ((V)("bki")), ((V)("bkp"))), "forEach", ref _mc1306[246], Fn((V _arrowThis3434, int _argc3427, V k_3433, V _a3430, V _a3431, V _a3432, V[] _rest3428) => {
return Call(set_1050, V.Undef, GetK(Q_3275, k_3433), ((V)("opacity")), ((V)(H408(o_3404))));
}, 1, "", true));
}
{
V T_3435 = default;
Tup A_3436 = default;
V df_3437 = default;
double o_3438 = 0;
V G2_3439 = default;
double dt_3440 = 0;
double vx_3441 = 0;
double vy_3442 = 0;
double ax_3443 = 0;
double ay_3444 = 0;
V Lh_3445 = default;
double g_3446 = 0;
V a_3447 = default;
Tup rc_3448 = default;
V tc_3449 = default;
double fx_3450 = 0;
V rot_3451 = default;
T_3435 = GetC(D_991, "tag", ref _ic1074[1562]);
A_3436 = CallT(pt_3282, V.Undef, ((V)(0D)), Add(W_3277, ((V)(0.2))));
df_3437 = Call(dep_3283, V.Undef, ((V)(0D)));
o_3438 = H402(((cyb_1011 + 0.06) / 0.16));
G2_3439 = (GetC(I_988, "tgp", ref _ic1074[1563]) is var _t3452 && Truthy(_t3452) ? _t3452 : SetC(I_988, "tgp", Lit(ref _sh[22], _ln[22], ((V)(0D)), ((V)(0D)), A_3436.Get(0), A_3436.Get(1), ((V)(0D)), ((V)(0D)), now_990), ref _ic1074[1564]));
dt_3440 = H404(((ToNum(now_990) - ToNum(GetC(G2_3439, "t", ref _ic1074[1565]))) / 1000D), 0.001, 0.05);
vx_3441 = ((ToNum(A_3436.Get(0)) - ToNum(GetC(G2_3439, "x", ref _ic1074[1566]))) / dt_3440);
vy_3442 = ((ToNum(A_3436.Get(1)) - ToNum(GetC(G2_3439, "y", ref _ic1074[1567]))) / dt_3440);
ax_3443 = H404(((vx_3441 - ToNum(GetC(G2_3439, "vx", ref _ic1074[1568]))) / dt_3440), (-4000D), 4000D);
ay_3444 = H404(((vy_3442 - ToNum(GetC(G2_3439, "vy", ref _ic1074[1569]))) / dt_3440), (-4000D), 4000D);
Lh_3445 = Add(GetC(T_3435, "r", ref _ic1074[1570]), ((V)(1.7)));
g_3446 = 700D;
OpSetC(G2_3439, "v", 0, ((V)(((((((-(g_3446 - ay_3444)) / ToNum(Lh_3445)) * FdLibm.Sin(ToNum(GetC(G2_3439, "a", ref _ic1074[1571])))) - ((ax_3443 / ToNum(Lh_3445)) * FdLibm.Cos(ToNum(GetC(G2_3439, "a", ref _ic1074[1572]))))) - (3.2 * ToNum(GetC(G2_3439, "v", ref _ic1074[1573])))) * dt_3440))), ref _ic1074[1574]);
SetC(G2_3439, "a", ((V)(H404(ToNum(Add(GetC(G2_3439, "a", ref _ic1074[1575]), ((V)((ToNum(GetC(G2_3439, "v", ref _ic1074[1576])) * dt_3440))))), (-0.95), 0.95))), ref _ic1074[1577]);
SetC(G2_3439, "x", A_3436.Get(0), ref _ic1074[1578]);
SetC(G2_3439, "y", A_3436.Get(1), ref _ic1074[1579]);
SetC(G2_3439, "vx", ((V)(vx_3441)), ref _ic1074[1580]);
SetC(G2_3439, "vy", ((V)(vy_3442)), ref _ic1074[1581]);
SetC(G2_3439, "t", now_990, ref _ic1074[1582]);
a_3447 = Add(GetC(G2_3439, "a", ref _ic1074[1583]), ((V)((FdLibm.Sin((ToNum(now_990) / 900D)) * 0.035))));
rc_3448 = new Tup(Add(A_3436.Get(0), ((V)((FdLibm.Sin(ToNum(a_3447)) * 1.1)))), Add(A_3436.Get(1), ((V)((FdLibm.Cos(ToNum(a_3447)) * 1.1)))));
tc_3449 = Arr(Add(A_3436.Get(0), ((V)((FdLibm.Sin(ToNum(a_3447)) * ToNum(Lh_3445))))), Add(A_3436.Get(1), ((V)((FdLibm.Cos(ToNum(a_3447)) * ToNum(Lh_3445))))));
fx_3450 = (0.22 + (0.78 * System.Math.Abs(cyb_1011)));
rot_3451 = ((V)(JsStrBuf.Begin().S("rotate(").N(H408(((-ToNum(a_3447)) / D2R_11))).S(" ").V(InvokeC(Call(P2_3284, V.Undef, tc_3449), "replace", ref _mc1306[247], ((V)(" ")), ((V)(" ")))).S(")").End()));
Call(set_1050, V.Undef, GetC(Q_3275, "rg", ref _ic1074[1584]), ((V)("cx")), ((V)(H408(ToNum(rc_3448.Get(0))))));
Call(set_1050, V.Undef, GetC(Q_3275, "rg", ref _ic1074[1585]), ((V)("cy")), ((V)(H408(ToNum(rc_3448.Get(1))))));
Call(set_1050, V.Undef, GetC(Q_3275, "rg", ref _ic1074[1586]), ((V)("rx")), ((V)(H408((1.05 * fx_3450)))));
Call(set_1050, V.Undef, GetC(Q_3275, "rg", ref _ic1074[1587]), ((V)("ry")), ((V)(1.05)));
InvokeC(Arr(Arr(GetC(Q_3275, "tg", ref _ic1074[1590]), ((V)(1D))), Arr(GetC(Q_3275, "ti", ref _ic1074[1591]), ((V)(0.62)))), "forEach", ref _mc1306[248], Fn((V _arrowThis3464, int _argc3453, V _a3455, V _a3456, V _a3457, V _a3458, V[] _rest3454) => {
IC[] _ic3465 = _ic;
V e_3461 = default;
V k_3463 = default;
{ V _t3459 = ListOf(_a3455);
{ V _t3460 = GetIdx(_t3459, 0D);
e_3461 = _t3460; }
{ V _t3462 = GetIdx(_t3459, 1D);
k_3463 = _t3462; }
}
Call(set_1050, V.Undef, e_3461, ((V)("cx")), ((V)(H408(ToNum(GetI(tc_3449, 0))))));
Call(set_1050, V.Undef, e_3461, ((V)("cy")), ((V)(H408(ToNum(GetI(tc_3449, 1))))));
Call(set_1050, V.Undef, e_3461, ((V)("rx")), ((V)(H408(((ToNum(GetC(T_3435, "r", ref _ic3465[1588])) * ToNum(k_3463)) * fx_3450)))));
Call(set_1050, V.Undef, e_3461, ((V)("ry")), ((V)(H408((ToNum(GetC(T_3435, "r", ref _ic3465[1589])) * ToNum(k_3463))))));
Call(set_1050, V.Undef, e_3461, ((V)("transform")), rot_3451);
return default;
}, 1, "", true));
Call(set_1050, V.Undef, GetC(Q_3275, "gl", ref _ic1074[1592]), ((V)("cx")), ((V)(H408((ToNum(GetI(tc_3449, 0)) - ((ToNum(GetC(T_3435, "r", ref _ic1074[1593])) * 0.38) * fx_3450))))));
Call(set_1050, V.Undef, GetC(Q_3275, "gl", ref _ic1074[1594]), ((V)("cy")), ((V)(H408((ToNum(GetI(tc_3449, 1)) - (ToNum(GetC(T_3435, "r", ref _ic1074[1595])) * 0.42))))));
Call(set_1050, V.Undef, GetC(Q_3275, "gl", ref _ic1074[1596]), ((V)("rx")), ((V)(H408(((ToNum(GetC(T_3435, "r", ref _ic1074[1597])) * 0.3) * fx_3450)))));
Call(set_1050, V.Undef, GetC(Q_3275, "gl", ref _ic1074[1598]), ((V)("ry")), ((V)(H408((ToNum(GetC(T_3435, "r", ref _ic1074[1599])) * 0.2)))));
Call(set_1050, V.Undef, GetC(Q_3275, "gl", ref _ic1074[1600]), ((V)("transform")), rot_3451);
InvokeC(Arr(GetC(Q_3275, "rg", ref _ic1074[1601]), GetC(Q_3275, "tg", ref _ic1074[1602]), GetC(Q_3275, "ti", ref _ic1074[1603])), "forEach", ref _mc1306[249], Fn((V _arrowThis3473, int _argc3466, V e_3472, V _a3469, V _a3470, V _a3471, V[] _rest3467) => {
return Call(set_1050, V.Undef, e_3472, ((V)("opacity")), ((V)(H408(o_3438))));
}, 1, "", true));
Call(set_1050, V.Undef, GetC(Q_3275, "gl", ref _ic1074[1604]), ((V)("opacity")), ((V)(H408((o_3438 * 0.75)))));
}
}
if (Truthy(GetC(E_993, "collar", ref _ic1074[1605]))) {
if (Truthy(GetC(GetC(D_991, "collar", ref _ic1074[1606]), "head", ref _ic1074[1607]))) {
V T_3474 = default;
double fa_3475 = 0;
double ca_3476 = 0;
double sa_3477 = 0;
double fl_3478 = 0;
T_3474 = (GetC(D_991, "tag", ref _ic1074[1608]) is var _t3479 && Truthy(_t3479) ? _t3479 : Lit(ref _sh[23], _ln[23], ((V)(50D)), ((V)(66D))));
fa_3475 = (((((((-ToNum((GetC(I_988, "ed", ref _ic1074[1609]) is var _t3480 && Truthy(_t3480) ? _t3480 : ((V)(0D))))) * 4D) + (ToNum(GetC(P_989, "lean", ref _ic1074[1610])) * 1.5)) + (ToNum(GetC(P_989, "htilt", ref _ic1074[1611])) * 0.4)) - (ToNum((GetC(I_988, "ld", ref _ic1074[1612]) is var _t3481 && Truthy(_t3481) ? _t3481 : ((V)(0D)))) * 1.2)) + (FdLibm.Sin((ToNum(now_990) / 520D)) * 2D)) * D2R_11);
ca_3476 = FdLibm.Cos(fa_3475);
sa_3477 = FdLibm.Sin(fa_3475);
fl_3478 = ((1D + (FdLibm.Sin((ToNum(now_990) / 430D)) * 0.05)) + (H404(ToNum((GetC(I_988, "ld", ref _ic1074[1613]) is var _t3482 && Truthy(_t3482) ? _t3482 : ((V)(0D)))), (-10D), 10D) * 0.012));
Call(set_1050, V.Undef, GetC(E_993, "collar", ref _ic1074[1614]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "collar", ref _ic1074[1615]), FnTup((V _arrowThis3491, int _argc3483, V x_3489, V y_3490, V _a3487, V _a3488, V[] _rest3484) => {
IC[] _ic3494 = _ic;
double u_3492 = 0;
double v_3493 = 0;
u_3492 = ((ToNum(x_3489) - ToNum(GetC(T_3474, "x", ref _ic3494[1616]))) * fl_3478);
v_3493 = (ToNum(y_3490) - ToNum(GetC(T_3474, "y", ref _ic3494[1617])));
return CallT(face_1038, V.Undef, ((V)((ToNum(Add(GetC(T_3474, "x", ref _ic3494[1618]), ((V)((u_3492 * ca_3476))))) - (v_3493 * sa_3477)))), Add(Add(GetC(T_3474, "y", ref _ic3494[1619]), ((V)((u_3492 * sa_3477)))), ((V)((v_3493 * ca_3476)))));
return default;
}, 2, "", true)));
Call(set_1050, V.Undef, GetC(E_993, "collar", ref _ic1074[1620]), ((V)("opacity")), ((V)(H408(ToNum(Call(zc_1042, V.Undef, GetC(T_3474, "x", ref _ic1074[1621]), GetC(T_3474, "y", ref _ic1074[1622])))))));
} else {
if (Truthy(GetC(GetC(D_991, "collar", ref _ic1074[1623]), "body", ref _ic1074[1624]))) {
V T_3495 = default;
V cz_3496 = default;
double fa_3497 = 0;
double ca_3498 = 0;
double sa_3499 = 0;
double fl_3500 = 0;
T_3495 = GetC(D_991, "tag", ref _ic1074[1625]);
cz_3496 = (GetC(GetC(D_991, "collar", ref _ic1074[1626]), "z", ref _ic1074[1627]) is var _t3501 && Truthy(_t3501) ? _t3501 : ((V)(14D)));
fa_3497 = ((((FdLibm.Sin((ToNum(now_990) / 520D)) * 3D) + (ToNum(GetC(P_989, "lean", ref _ic1074[1628])) * 1.5)) - (ToNum((GetC(I_988, "ld", ref _ic1074[1629]) is var _t3502 && Truthy(_t3502) ? _t3502 : ((V)(0D)))) * 1.2)) * D2R_11);
ca_3498 = FdLibm.Cos(fa_3497);
sa_3499 = FdLibm.Sin(fa_3497);
fl_3500 = (1D + (FdLibm.Sin((ToNum(now_990) / 430D)) * 0.05));
Call(set_1050, V.Undef, GetC(E_993, "collar", ref _ic1074[1630]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "collar", ref _ic1074[1631]), FnTup((V _arrowThis3511, int _argc3503, V x_3509, V y_3510, V _a3507, V _a3508, V[] _rest3504) => {
IC[] _ic3514 = _ic;
double u_3512 = 0;
double v_3513 = 0;
u_3512 = ((ToNum(x_3509) - ToNum(GetC(T_3495, "x", ref _ic3514[1632]))) * fl_3500);
v_3513 = (ToNum(y_3510) - ToNum(GetC(T_3495, "y", ref _ic3514[1633])));
return CallT(byw_1048, V.Undef, ((V)((ToNum(Add(GetC(T_3495, "x", ref _ic3514[1634]), ((V)((u_3512 * ca_3498))))) - (v_3513 * sa_3499)))), Add(Add(GetC(T_3495, "y", ref _ic3514[1635]), ((V)((u_3512 * sa_3499)))), ((V)((v_3513 * ca_3498)))), cz_3496);
return default;
}, 2, "", true)));
Call(set_1050, V.Undef, GetC(E_993, "collar", ref _ic1074[1636]), ((V)("opacity")), ((V)(H408(H402((ToNum(Call(bywZ_1049, V.Undef, GetC(T_3495, "x", ref _ic1074[1637]), cz_3496)) / 4D))))));
} else {
Call(set_1050, V.Undef, GetC(E_993, "collar", ref _ic1074[1638]), ((V)("d")), Call(toD_32, V.Undef, GetC(R_992, "collar", ref _ic1074[1639]), glob_1028));
}
}
}
if (Truthy((GetC(E_993, "tag", ref _ic1074[1640]) is var _t3515 && !Truthy(_t3515) ? _t3515 : GetC(GetC(D_991, "collar", ref _ic1074[1641]), "head", ref _ic1074[1642])))) {
V T_3516 = default;
T_3516 = GetC(D_991, "tag", ref _ic1074[1643]);
Call(set_1050, V.Undef, GetC(E_993, "tag", ref _ic1074[1644]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, GetC(T_3516, "x", ref _ic1074[1645]), GetC(T_3516, "y", ref _ic1074[1646]), GetC(T_3516, "r", ref _ic1074[1647]), GetC(T_3516, "r", ref _ic1074[1648]), ((V)(0D)), ((V)(8D))), face_1038));
Call(set_1050, V.Undef, GetC(E_993, "tag", ref _ic1074[1649]), ((V)("opacity")), ((V)(H408(ToNum(Call(zc_1042, V.Undef, GetC(T_3516, "x", ref _ic1074[1650]), GetC(T_3516, "y", ref _ic1074[1651])))))));
} else {
if (Truthy((GetC(E_993, "tag", ref _ic1074[1652]) is var _t3517 && !Truthy(_t3517) ? _t3517 : GetC(GetC(D_991, "collar", ref _ic1074[1653]), "body", ref _ic1074[1654])))) {
V T_3518 = default;
V cz_3519 = default;
T_3518 = GetC(D_991, "tag", ref _ic1074[1655]);
cz_3519 = Add((GetC(GetC(D_991, "collar", ref _ic1074[1656]), "z", ref _ic1074[1657]) is var _t3520 && Truthy(_t3520) ? _t3520 : ((V)(14D))), ((V)(0.5)));
Call(set_1050, V.Undef, GetC(E_993, "tag", ref _ic1074[1658]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, GetC(T_3518, "x", ref _ic1074[1659]), GetC(T_3518, "y", ref _ic1074[1660]), GetC(T_3518, "r", ref _ic1074[1661]), GetC(T_3518, "r", ref _ic1074[1662]), ((V)(0D)), ((V)(8D))), FnTup((V _arrowThis3529, int _argc3521, V x_3527, V y_3528, V _a3525, V _a3526, V[] _rest3522) => {
return CallT(byw_1048, V.Undef, x_3527, y_3528, cz_3519);
}, 2, "", true)));
Call(set_1050, V.Undef, GetC(E_993, "tag", ref _ic1074[1663]), ((V)("opacity")), ((V)(H408(H402((ToNum(Call(bywZ_1049, V.Undef, GetC(T_3518, "x", ref _ic1074[1664]), cz_3519)) / 4D))))));
} else {
if (Truthy(GetC(E_993, "tag", ref _ic1074[1665]))) {
V T_3530 = default;
double sw_3531 = 0;
double cz_3532 = 0;
V tx_3533 = default;
V ty_3534 = default;
double X_3535 = 0;
T_3530 = GetC(D_991, "tag", ref _ic1074[1666]);
sw_3531 = ((((((-ToNum((GetC(I_988, "ed", ref _ic1074[1667]) is var _t3536 && Truthy(_t3536) ? _t3536 : ((V)(0D))))) * 6D) + (FdLibm.Sin((ToNum(now_990) / 360D)) * 4D)) + (ToNum(GetC(P_989, "lean", ref _ic1074[1668])) * 2D)) - (ToNum((GetC(I_988, "ld", ref _ic1074[1669]) is var _t3537 && Truthy(_t3537) ? _t3537 : ((V)(0D)))) * 1.5)) * D2R_11);
cz_3532 = 13D;
tx_3533 = Add(GetC(T_3530, "x", ref _ic1074[1670]), ((V)(((FdLibm.Sin(sw_3531) * ToNum(GetC(T_3530, "r", ref _ic1074[1671]))) * 1.2))));
ty_3534 = Add(GetC(T_3530, "y", ref _ic1074[1672]), ((V)(((FdLibm.Cos(sw_3531) - 1D) * ToNum(GetC(T_3530, "r", ref _ic1074[1673]))))));
X_3535 = ((50D + ((ToNum(tx_3533) - 50D) * cyb_1011)) + (cz_3532 * syb_1012));
Call(set_1050, V.Undef, GetC(E_993, "tag", ref _ic1074[1674]), ((V)("d")), Call(toD_32, V.Undef, Call(ellS1_29, V.Undef, ((V)(X_3535)), ty_3534, ((V)((ToNum(GetC(T_3530, "r", ref _ic1074[1675])) * (0.75 + (0.25 * System.Math.Abs(cyb_1011)))))), GetC(T_3530, "r", ref _ic1074[1676]), ((V)(0D)), ((V)(8D))), glob_1028));
Call(set_1050, V.Undef, GetC(E_993, "tag", ref _ic1074[1677]), ((V)("opacity")), ((V)(H408(H402(((((-(ToNum(tx_3533) - 50D)) * syb_1012) + (cz_3532 * cyb_1011)) / 4D))))));
}
}
}
SetC(I_988, "topW", Call(headT_1034, V.Undef, ((V)(50D)), GetC(D_991, "top", ref _ic1074[1678])), ref _ic1074[1679]);
SetC(GetC(I_988, "W", ref _ic1074[1681]), "head", GetC(I_988, "topW", ref _ic1074[1680]), ref _ic1074[1682]);
gl_1071 = Max(0D, ToNum(GetC(P_989, "lift", ref _ic1074[1683])));
Call(set_1050, V.Undef, GetC(I_988, "shadow", ref _ic1074[1684]), ((V)("cx")), ((V)(H408(ToNum(Add(Add(((V)(50D)), GetC(P_989, "x", ref _ic1074[1685])), ((V)((ToNum(GetC(P_989, "lean", ref _ic1074[1686])) * 0.15)))))))));
Call(set_1050, V.Undef, GetC(I_988, "shadow", ref _ic1074[1687]), ((V)("cy")), ((V)(H408(ToNum(Add(G_994, ((V)(0.6))))))));
Call(set_1050, V.Undef, GetC(I_988, "shadow", ref _ic1074[1688]), ((V)("rx")), ((V)(H408(((25D * (1D + (sq_1022 * 0.45))) * (1D - (gl_1071 / 70D)))))));
Call(set_1050, V.Undef, GetC(I_988, "shadow", ref _ic1074[1689]), ((V)("ry")), ((V)(H408((3.6 * (1D - (gl_1071 / 90D)))))));
Call(set_1050, V.Undef, GetC(I_988, "shadow", ref _ic1074[1690]), ((V)("opacity")), ((V)(H408((((0.2 * ToNum((Truthy((GetC(I_988, "lt", ref _ic1074[1694]) is var _t3539 && !Truthy(_t3539) ? _t3539 : GetC(GetC(I_988, "lt", ref _ic1074[1695]), "L", ref _ic1074[1696]))) ? (GetC(GetC(GetC(I_988, "lt", ref _ic1074[1691]), "L", ref _ic1074[1692]), "contact", ref _ic1074[1693]) is var _t3538 && Truthy(_t3538) ? _t3538 : ((V)(1D))) : ((V)(1D))))) * (1D - (gl_1071 / 50D))) * (1D - H404(ToNum((GetC(P_989, "dbb", ref _ic1074[1697]) is var _t3540 && Truthy(_t3540) ? _t3540 : ((V)(0D)))), 0D, 1D)))))));
if (Truthy(GetC(I_988, "lt", ref _ic1074[1698]))) {
Call(litTick_105, V.Undef, I_988, P_989, G_994, ((V)(sq_1022)), ((V)(gl_1071)));
}
if (Truthy((GetC(I_988, "propArm", ref _ic1074[1699]) is var _t3541 && !Truthy(_t3541) ? _t3541 : (!GetK(keys_1056, GetC(I_988, "propArm", ref _ic1074[1700])).IsNullish ? V.True : V.False)))) {
SetC(keys_1056, "prop", Add(GetK(keys_1056, GetC(I_988, "propArm", ref _ic1074[1701])), (!GetC(I_988, "propK", ref _ic1074[1703]).IsNullish ? GetC(I_988, "propK", ref _ic1074[1702]) : ((V)(0.3)))), ref _ic1074[1704]);
}
if (Truthy((GetC(D_991, "tailFade", ref _ic1074[1705]) is var _t3542 && !Truthy(_t3542) ? _t3542 : (!GetC(keys_1056, "tail", ref _ic1074[1706]).IsNullish ? V.True : V.False)))) {
V tk_3543 = default;
tk_3543 = GetC(keys_1056, "tail", ref _ic1074[1707]);
SetC(I_988, "tailVis", ((V)(H402((ToNum(Add(tk_3543, ((V)(3D)))) / 8D)))), ref _ic1074[1708]);
SetC(I_988, "tailKO", ((V)(Max(ToNum(tk_3543), 1.6))), ref _ic1074[1709]);
if ((GtN(GetC(I_988, "tailVis", ref _ic1074[1710]), 0.001) && LtN(GetC(I_988, "tailVis", ref _ic1074[1711]), 0.999))) {
SetC(keys_1056, "tail", ((V)(Min(ToNum(tk_3543), (-0.6)))), ref _ic1074[1712]);
}
}
order_1072 = InvokeC(Object_keys(keys_1056), "sort", ref _mc1306[250], Fn((V _arrowThis3552, int _argc3544, V a_3550, V b_3551, V _a3548, V _a3549, V[] _rest3545) => {
return ((V)((ToNum(GetK(keys_1056, a_3550)) - ToNum(GetK(keys_1056, b_3551)))));
}, 2, "", true));
os_1073 = InvokeC(order_1072, "join", ref _mc1306[251]);
if (!SEq(os_1073, GetC(I_988, "order", ref _ic1074[1713]))) {
SetC(I_988, "order", os_1073, ref _ic1074[1714]);
InvokeC(order_1072, "forEach", ref _mc1306[255], Fn((V _arrowThis3560, int _argc3553, V k_3559, V _a3556, V _a3557, V _a3558, V[] _rest3554) => {
MC[] _mc3566 = _mc;
IC[] _ic3563 = _ic;
V O_3561 = default;
V Q_3562 = default;
O_3561 = (((SEqS(k_3559, "tail") ? V.True : V.False) is var _t3564 && !Truthy(_t3564) ? _t3564 : GetC(I_988, "lt", ref _ic3563[1715])) is var _t3565 && !Truthy(_t3565) ? _t3565 : GetC(GetC(I_988, "lt", ref _ic3563[1716]), "tailOL", ref _ic3563[1717]));
if (Truthy(O_3561)) {
InvokeC(GetC(I_988, "root", ref _ic3563[1718]), "appendChild", ref _mc3566[252], O_3561);
}
InvokeC(GetC(I_988, "root", ref _ic3563[1720]), "appendChild", ref _mc3566[253], GetK(GetC(I_988, "pg", ref _ic3563[1719]), k_3559));
Q_3562 = (GetC(I_988, "lt", ref _ic3563[1721]) is var _t3567 && !Truthy(_t3567) ? _t3567 : GetK(GetC(GetC(I_988, "lt", ref _ic3563[1722]), "part", ref _ic3563[1723]), k_3559));
if (Truthy(Q_3562)) {
InvokeC(GetC(I_988, "root", ref _ic3563[1725]), "appendChild", ref _mc3566[254], GetC(Q_3562, "g", ref _ic3563[1724]));
}
return default;
}, 1, "", true));
if (Truthy(GetC(I_988, "lt", ref _ic1074[1726]))) {
InvokeC(GetC(I_988, "root", ref _ic1074[1729]), "appendChild", ref _mc1306[256], GetC(GetC(I_988, "lt", ref _ic1074[1727]), "gm", ref _ic1074[1728]));
}
}
if (Truthy((GetC(D_991, "armOcc", ref _ic1074[1730]) is var _t3568 && !Truthy(_t3568) ? _t3568 : GetC(I_988, "armVis", ref _ic1074[1731])))) {
Call(armOccTick_73, V.Undef, I_988, keys_1056, order_1072);
}
if (Truthy((GetC(D_991, "tailFade", ref _ic1074[1732]) is var _t3569 && !Truthy(_t3569) ? _t3569 : (!GetC(I_988, "tailVis", ref _ic1074[1733]).IsNullish ? V.True : V.False)))) {
Call(tailOccTick_72, V.Undef, I_988, keys_1056, order_1072);
}
return default;
}, 3, "render", false);
tailOccTick_72 = Fn((V _self3570, int _argc3571, V I_3577, V keys_3578, V order_3579, V _a3576, V[] _rest3572) => {
MC[] _mc3602 = _mc;
IC[] _ic3586 = _ic;
V NS_3580 = default;
V XL_3581 = default;
V v_3582 = default;
V c_3583 = default;
V nx_3584 = default;
double o_3585 = 0;
if (_self3570.IsNullish) _self3570 = GlobalV;
NS_3580 = ((V)("http://www.w3.org/2000/svg"));
XL_3581 = ((V)("http://www.w3.org/1999/xlink"));
v_3582 = GetC(I_3577, "tailVis", ref _ic3586[1734]);
c_3583 = GetC(I_3577, "tailC", ref _ic3586[1735]);
if (!(Truthy(c_3583))) {
V mkU_3587 = default;
V g_3588 = default;
V O_3589 = default;
V Q_3590 = default;
mkU_3587 = Fn((V _arrowThis3598, int _argc3591, V el_3597, V _a3594, V _a3595, V _a3596, V[] _rest3592) => {
MC[] _mc3601 = _mc;
IC[] _ic3600 = _ic;
V e_3599 = default;
if (!(Truthy(GetC(el_3597, "id", ref _ic3600[1736])))) {
SetC(el_3597, "id", ((V)(JsStrBuf.Begin().S("ao").S("tail").V(GetC(I_3577, "u", ref _ic3600[1737])).S("_").N(++AOID_71).End())), ref _ic3600[1738]);
}
e_3599 = InvokeC(GV("document", ref _ic3600[1739]), "createElementNS", ref _mc3601[257], NS_3580, ((V)("use")));
InvokeC(e_3599, "setAttribute", ref _mc3601[258], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3597, "id", ref _ic3600[1740])).End())));
InvokeC(e_3599, "setAttributeNS", ref _mc3601[259], XL_3581, ((V)("xlink:href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3597, "id", ref _ic3600[1741])).End())));
return e_3599;
return default;
}, 1, "", true);
g_3588 = InvokeC(GV("document", ref _ic3586[1742]), "createElementNS", ref _mc3602[260], NS_3580, ((V)("g")));
SetC(GetC(g_3588, "style", ref _ic3586[1743]), "pointerEvents", ((V)("none")), ref _ic3586[1744]);
O_3589 = (GetC(I_3577, "lt", ref _ic3586[1745]) is var _t3603 && !Truthy(_t3603) ? _t3603 : GetC(GetC(I_3577, "lt", ref _ic3586[1746]), "tailOL", ref _ic3586[1747]));
Q_3590 = (GetC(I_3577, "lt", ref _ic3586[1748]) is var _t3604 && !Truthy(_t3604) ? _t3604 : GetC(GetC(GetC(I_3577, "lt", ref _ic3586[1749]), "part", ref _ic3586[1750]), "tail", ref _ic3586[1751]));
if (Truthy(O_3589)) {
InvokeC(g_3588, "appendChild", ref _mc3602[261], Call(mkU_3587, V.Undef, O_3589));
}
InvokeC(g_3588, "appendChild", ref _mc3602[262], Call(mkU_3587, V.Undef, GetC(GetC(I_3577, "pg", ref _ic3586[1752]), "tail", ref _ic3586[1753])));
if (Truthy(Q_3590)) {
InvokeC(g_3588, "appendChild", ref _mc3602[263], Call(mkU_3587, V.Undef, GetC(Q_3590, "g", ref _ic3586[1754])));
}
c_3583 = SetC(I_3577, "tailC", Lit(ref _sh[24], _ln[24], g_3588, ((V)((-1D)))), ref _ic3586[1755]);
}
if ((LeN(v_3582, 0.001) || GeN(v_3582, 0.999))) {
if (!SEqN(GetC(c_3583, "o", ref _ic3586[1756]), 0D)) {
SetC(c_3583, "o", ((V)(0D)), ref _ic3586[1757]);
SetC(GetC(GetC(c_3583, "g", ref _ic3586[1758]), "style", ref _ic3586[1759]), "display", ((V)("none")), ref _ic3586[1760]);
}
return default;
}
nx_3584 = V.Null;
{
foreach (V _k3605 in new JsIter(order_3579)) {
V n_3606 = default;
n_3606 = _k3605;
if ((!SEqS(n_3606, "tail") && Gt(GetK(keys_3578, n_3606), GetC(I_3577, "tailKO", ref _ic3586[1761])))) {
nx_3584 = GetK(GetC(I_3577, "pg", ref _ic3586[1762]), n_3606);
break;
}
}
}
if (Truthy(((!(Truthy(nx_3584)) ? V.True : V.False) is var _t3607 && !Truthy(_t3607) ? _t3607 : GetC(I_3577, "lt", ref _ic3586[1763])))) {
nx_3584 = GetC(GetC(I_3577, "lt", ref _ic3586[1764]), "gm", ref _ic3586[1765]);
}
if ((!SEq(GetC(GetC(c_3583, "g", ref _ic3586[1766]), "nextSibling", ref _ic3586[1767]), nx_3584) || !SEq(GetC(GetC(c_3583, "g", ref _ic3586[1768]), "parentNode", ref _ic3586[1769]), GetC(I_3577, "root", ref _ic3586[1770])))) {
InvokeC(GetC(I_3577, "root", ref _ic3586[1772]), "insertBefore", ref _mc3602[264], GetC(c_3583, "g", ref _ic3586[1771]), nx_3584);
}
o_3585 = (Round((ToNum(v_3582) * 100D)) / 100D);
if (!SEqN(GetC(c_3583, "o", ref _ic3586[1773]), o_3585)) {
SetC(c_3583, "o", ((V)(o_3585)), ref _ic3586[1774]);
SetC(GetC(GetC(c_3583, "g", ref _ic3586[1775]), "style", ref _ic3586[1776]), "display", ((V)("")), ref _ic3586[1777]);
InvokeC(GetC(c_3583, "g", ref _ic3586[1778]), "setAttribute", ref _mc3602[265], ((V)("opacity")), ((V)(o_3585)));
}
return default;
}, 3, "tailOccTick", false);
armOccTick_73 = Fn((V _self3608, int _argc3609, V I_3615, V keys_3616, V order_3617, V _a3614, V[] _rest3610) => {
MC[] _mc3661 = _mc;
V NS_3618 = default;
V XL_3619 = default;
if (_self3608.IsNullish) _self3608 = GlobalV;
NS_3618 = ((V)("http://www.w3.org/2000/svg"));
XL_3619 = ((V)("http://www.w3.org/1999/xlink"));
InvokeC(Arr(((V)("armL")), ((V)("armR"))), "forEach", ref _mc3661[273], Fn((V _arrowThis3628, int _argc3620, V k_3626, V i_3627, V _a3624, V _a3625, V[] _rest3621) => {
MC[] _mc3660 = _mc;
IC[] _ic3635 = _ic;
V v_3629 = default;
V C_3630 = default;
V c_3631 = default;
V ko_3632 = default;
V nx_3633 = default;
double o_3634 = 0;
v_3629 = GetK(GetC(I_3615, "armVis", ref _ic3635[1779]), i_3627);
C_3630 = (GetC(I_3615, "armC", ref _ic3635[1780]) is var _t3636 && Truthy(_t3636) ? _t3636 : SetC(I_3615, "armC", NewObj(0).V, ref _ic3635[1781]));
c_3631 = GetK(C_3630, k_3626);
if (!(Truthy(c_3631))) {
V mkU_3637 = default;
V Q_3638 = default;
mkU_3637 = Fn((V _arrowThis3646, int _argc3639, V el_3645, V _a3642, V _a3643, V _a3644, V[] _rest3640) => {
MC[] _mc3649 = _mc;
IC[] _ic3648 = _ic;
V e_3647 = default;
if (!(Truthy(GetC(el_3645, "id", ref _ic3648[1782])))) {
SetC(el_3645, "id", ((V)(JsStrBuf.Begin().S("ao").V(k_3626).V(GetC(I_3615, "u", ref _ic3648[1783])).S("_").N(++AOID_71).End())), ref _ic3648[1784]);
}
e_3647 = InvokeC(GV("document", ref _ic3648[1785]), "createElementNS", ref _mc3649[266], NS_3618, ((V)("use")));
InvokeC(e_3647, "setAttribute", ref _mc3649[267], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3645, "id", ref _ic3648[1786])).End())));
InvokeC(e_3647, "setAttributeNS", ref _mc3649[268], XL_3619, ((V)("xlink:href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(el_3645, "id", ref _ic3648[1787])).End())));
SetC(GetC(e_3647, "style", ref _ic3648[1788]), "pointerEvents", ((V)("none")), ref _ic3648[1789]);
return e_3647;
return default;
}, 1, "", true);
Q_3638 = (GetC(I_3615, "lt", ref _ic3635[1790]) is var _t3650 && !Truthy(_t3650) ? _t3650 : GetK(GetC(GetC(I_3615, "lt", ref _ic3635[1791]), "part", ref _ic3635[1792]), k_3626));
c_3631 = SetK(C_3630, k_3626, Lit(ref _sh[25], _ln[25], Call(mkU_3637, V.Undef, GetK(GetC(I_3615, "pg", ref _ic3635[1793]), k_3626)), (Truthy(Q_3638) ? Call(mkU_3637, V.Undef, GetC(Q_3638, "g", ref _ic3635[1794])) : V.Null), ((V)((-1D)))));
}
if (GeN(v_3629, 0.999)) {
if (!SEqN(GetC(c_3631, "o", ref _ic3635[1795]), 0D)) {
SetC(c_3631, "o", ((V)(0D)), ref _ic3635[1796]);
SetC(GetC(GetC(c_3631, "a", ref _ic3635[1797]), "style", ref _ic3635[1798]), "display", ((V)("none")), ref _ic3635[1799]);
if (Truthy(GetC(c_3631, "q", ref _ic3635[1800]))) {
SetC(GetC(GetC(c_3631, "q", ref _ic3635[1801]), "style", ref _ic3635[1802]), "display", ((V)("none")), ref _ic3635[1803]);
}
}
return default;
}
ko_3632 = GetK(GetC(I_3615, "armKO", ref _ic3635[1804]), i_3627);
nx_3633 = V.Null;
{
foreach (V _k3651 in new JsIter(order_3617)) {
V n_3652 = default;
n_3652 = _k3651;
if ((!SEq(n_3652, k_3626) && Gt(GetK(keys_3616, n_3652), ko_3632))) {
nx_3633 = ((((SEqS(n_3652, "tail") ? V.True : V.False) is var _t3653 && !Truthy(_t3653) ? _t3653 : GetC(I_3615, "lt", ref _ic3635[1805])) is var _t3654 && !Truthy(_t3654) ? _t3654 : GetC(GetC(I_3615, "lt", ref _ic3635[1806]), "tailOL", ref _ic3635[1807])) is var _t3655 && Truthy(_t3655) ? _t3655 : GetK(GetC(I_3615, "pg", ref _ic3635[1808]), n_3652));
break;
}
}
}
if (Truthy(((!(Truthy(nx_3633)) ? V.True : V.False) is var _t3656 && !Truthy(_t3656) ? _t3656 : GetC(I_3615, "lt", ref _ic3635[1809])))) {
nx_3633 = GetC(GetC(I_3615, "lt", ref _ic3635[1810]), "gm", ref _ic3635[1811]);
}
if (Truthy(((!SEq(GetC(GetC(c_3631, "a", ref _ic3635[1812]), "nextSibling", ref _ic3635[1813]), (GetC(c_3631, "q", ref _ic3635[1814]) is var _t3657 && Truthy(_t3657) ? _t3657 : nx_3633)) ? V.True : V.False) is var _t3659 && Truthy(_t3659) ? _t3659 : (GetC(c_3631, "q", ref _ic3635[1815]) is var _t3658 && !Truthy(_t3658) ? _t3658 : (!SEq(GetC(GetC(c_3631, "q", ref _ic3635[1816]), "nextSibling", ref _ic3635[1817]), nx_3633) ? V.True : V.False))))) {
InvokeC(GetC(I_3615, "root", ref _ic3635[1819]), "insertBefore", ref _mc3660[269], GetC(c_3631, "a", ref _ic3635[1818]), nx_3633);
if (Truthy(GetC(c_3631, "q", ref _ic3635[1820]))) {
InvokeC(GetC(I_3615, "root", ref _ic3635[1822]), "insertBefore", ref _mc3660[270], GetC(c_3631, "q", ref _ic3635[1821]), nx_3633);
}
}
o_3634 = (Round((ToNum(v_3629) * 100D)) / 100D);
if (!SEqN(GetC(c_3631, "o", ref _ic3635[1823]), o_3634)) {
SetC(c_3631, "o", ((V)(o_3634)), ref _ic3635[1824]);
SetC(GetC(GetC(c_3631, "a", ref _ic3635[1825]), "style", ref _ic3635[1826]), "display", ((V)("")), ref _ic3635[1827]);
InvokeC(GetC(c_3631, "a", ref _ic3635[1828]), "setAttribute", ref _mc3660[271], ((V)("opacity")), ((V)(o_3634)));
if (Truthy(GetC(c_3631, "q", ref _ic3635[1829]))) {
SetC(GetC(GetC(c_3631, "q", ref _ic3635[1830]), "style", ref _ic3635[1831]), "display", ((V)("")), ref _ic3635[1832]);
InvokeC(GetC(c_3631, "q", ref _ic3635[1833]), "setAttribute", ref _mc3660[272], ((V)("opacity")), ((V)(o_3634)));
}
}
return default;
}, 2, "", true));
return default;
}, 3, "armOccTick", false);
coatBuild_74 = Fn((V _self3662, int _argc3663, V D_3669, V _a3666, V _a3667, V _a3668, V[] _rest3664) => {
MC[] _mc3837 = _mc;
IC[] _ic3710 = _ic;
V H_3670 = default;
V HX_3671 = default;
V HY_3672 = default;
V HR_3673 = default;
V SR_3674 = default;
V SRY_3675 = default;
V BX_3676 = default;
V BY_3677 = default;
V BW_3678 = default;
V BH_3679 = default;
double BZ_3680 = 0;
V SH_3681 = default;
V CX_3682 = default;
V CY_3683 = default;
V RX_3684 = default;
V RY_3685 = default;
V RZ_3686 = default;
V tab_3687 = default;
V hA_3688 = default;
V bA_3689 = default;
V dir_3690 = default;
V nrm_3691 = default;
V S_3692 = default;
V NY_3693 = default;
V NS_3694 = default;
V own_3695 = default;
V ang_3696 = default;
V cov_3697 = default;
V NA_3698 = default;
V NR_3699 = default;
double PM_3700 = 0;
V edge_3701 = default;
double zig_3702 = 0;
V mesh_3703 = default;
V hs_3704 = default;
V sp_3705 = default;
V n_3706 = default;
V L0_3707 = default;
V W0_3708 = default;
V nH_3709 = default;
if (_self3662.IsNullish) _self3662 = GlobalV;
H_3670 = GetC(GetC(GetC(D_3669, "mane", ref _ic3710[1834]), "hog", ref _ic3710[1835]), "coat", ref _ic3710[1836]);
{ V _t3711 = GetC(D_3669, "head", ref _ic3710[1837]);
{ V _t3712 = ListOf(_t3711);
{ V _t3713 = GetIdx(_t3712, 0D);
HX_3671 = _t3713; }
{ V _t3714 = GetIdx(_t3712, 1D);
HY_3672 = _t3714; }
{ V _t3715 = GetIdx(_t3712, 2D);
HR_3673 = _t3715; }
} }
SR_3674 = Add(HR_3673, ((V)(0.5)));
SRY_3675 = Add((GetI(GetC(D_3669, "head", ref _ic3710[1838]), 3) is var _t3716 && Truthy(_t3716) ? _t3716 : HR_3673), ((V)(0.5)));
{ V _t3717 = GetC(D_3669, "body", ref _ic3710[1839]);
{ V _t3718 = ListOf(_t3717);
{ V _t3719 = GetIdx(_t3718, 0D);
BX_3676 = _t3719; }
{ V _t3720 = GetIdx(_t3718, 1D);
BY_3677 = _t3720; }
{ V _t3721 = GetIdx(_t3718, 2D);
BW_3678 = _t3721; }
{ V _t3722 = GetIdx(_t3718, 3D);
BH_3679 = _t3722; }
} }
BZ_3680 = (ToNum(BW_3678) * 0.75);
SH_3681 = (GetC(H_3670, "shell", ref _ic3710[1840]) is var _t3723 && Truthy(_t3723) ? _t3723 : Lit(ref _sh[26], _ln[26], Arr(((V)(50D)), ((V)(62D))), Arr(((V)(27D)), ((V)(29D)), ((V)(26D)))));
{ V _t3724 = GetC(SH_3681, "c", ref _ic3710[1841]);
{ V _t3725 = ListOf(_t3724);
{ V _t3726 = GetIdx(_t3725, 0D);
CX_3682 = _t3726; }
{ V _t3727 = GetIdx(_t3725, 1D);
CY_3683 = _t3727; }
} }
{ V _t3728 = GetC(SH_3681, "r", ref _ic3710[1842]);
{ V _t3729 = ListOf(_t3728);
{ V _t3730 = GetIdx(_t3729, 0D);
RX_3684 = _t3730; }
{ V _t3731 = GetIdx(_t3729, 1D);
RY_3685 = _t3731; }
{ V _t3732 = GetIdx(_t3729, 2D);
RZ_3686 = _t3732; }
} }
tab_3687 = Fn((V _arrowThis3741, int _argc3733, V T_3739, V a_3740, V _a3737, V _a3738, V[] _rest3734) => {
if (Le(a_3740, GetI(GetI(T_3739, 0), 0))) {
return GetI(GetI(T_3739, 0), 1);
}
{
double i_3742 = 0;
i_3742 = 1D;
while (true) {
if (!(Lt(((V)(i_3742)), GetLen(T_3739)))) break;
if (Le(a_3740, GetI(GetIdx(T_3739, i_3742), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(T_3739, (i_3742 - 1D)), 1), GetI(GetIdx(T_3739, i_3742), 1), ((V)(((ToNum(a_3740) - ToNum(GetI(GetIdx(T_3739, (i_3742 - 1D)), 0))) / (ToNum(GetI(GetIdx(T_3739, i_3742), 0)) - ToNum(GetI(GetIdx(T_3739, (i_3742 - 1D)), 0)))))));
}
i_3742++;
}
}
return GetI(GetIdx(T_3739, (ToNum(GetLen(T_3739)) - 1D)), 1);
return default;
}, 2, "", true);
hA_3688 = (GetC(H_3670, "headEdge", ref _ic3710[1843]) is var _t3744 && Truthy(_t3744) ? _t3744 : Arr(Arr(((V)(0D)), ((V)(27D))), Arr(((V)(14D)), ((V)(34D))), Arr(((V)(40D)), ((V)(52D))), Arr(((V)(90D)), ((V)(84D))), Arr(((V)(130D)), ((V)(104D))), Arr(((V)(180D)), ((V)(98D)))));
bA_3689 = (GetC(H_3670, "bodyEdge", ref _ic3710[1844]) is var _t3745 && Truthy(_t3745) ? _t3745 : Arr(Arr(((V)(0D)), ((V)(55D))), Arr(((V)(90D)), ((V)(82D))), Arr(((V)(150D)), ((V)(112D))), Arr(((V)(180D)), ((V)(135D)))));
dir_3690 = FnTup((V _arrowThis3754, int _argc3746, V pa_3752, V ph_3753, V _a3750, V _a3751, V[] _rest3747) => {
return new Tup(((V)((FdLibm.Sin(ToNum(pa_3752)) * FdLibm.Sin(ToNum(ph_3753))))), ((V)(((-FdLibm.Sin(ToNum(pa_3752))) * FdLibm.Cos(ToNum(ph_3753))))), ((V)(FdLibm.Cos(ToNum(pa_3752)))));
}, 2, "", true);
nrm_3691 = FnTup((V _arrowThis3762, int _argc3755, V v_3761, V _a3758, V _a3759, V _a3760, V[] _rest3756) => {
V l_3763 = default;
l_3763 = (((V)(Hypot(ToNum(GetI(v_3761, 0)), ToNum(GetI(v_3761, 1)), ToNum(GetI(v_3761, 2))))) is var _t3764 && Truthy(_t3764) ? _t3764 : ((V)(1D)));
return new Tup(((V)((ToNum(GetI(v_3761, 0)) / ToNum(l_3763)))), ((V)((ToNum(GetI(v_3761, 1)) / ToNum(l_3763)))), ((V)((ToNum(GetI(v_3761, 2)) / ToNum(l_3763)))));
return default;
}, 1, "", true);
S_3692 = FnTup((V _arrowThis3773, int _argc3765, V u_3771, V k_3772, V _a3769, V _a3770, V[] _rest3766) => {
return new Tup(Add(CX_3682, ((V)(((ToNum(RX_3684) * ToNum(GetI(u_3771, 0))) * ToNum(k_3772))))), Add(CY_3683, ((V)(((ToNum(RY_3685) * ToNum(GetI(u_3771, 1))) * ToNum(k_3772))))), ((V)(((ToNum(RZ_3686) * ToNum(GetI(u_3771, 2))) * ToNum(k_3772)))));
}, 2, "", true);
NY_3693 = (GetC(H_3670, "neckY", ref _ic3710[1845]) is var _t3774 && Truthy(_t3774) ? _t3774 : ((V)(66D)));
NS_3694 = (GetC(H_3670, "neckSpan", ref _ic3710[1846]) is var _t3775 && Truthy(_t3775) ? _t3775 : ((V)(12D)));
own_3695 = Fn((V _arrowThis3783, int _argc3776, V p_3782, V _a3779, V _a3780, V _a3781, V[] _rest3777) => {
return ((V)(H402(((ToNum(Add(NY_3693, NS_3694)) - ToNum(GetI(p_3782, 1))) / ToNum(NS_3694)))));
}, 1, "", true);
ang_3696 = FnTup((V _arrowThis3793, int _argc3784, V x_3790, V y_3791, V z_3792, V _a3789, V[] _rest3785) => {
V l_3794 = default;
l_3794 = (((V)(Hypot(ToNum(x_3790), ToNum(y_3791), ToNum(z_3792)))) is var _t3795 && Truthy(_t3795) ? _t3795 : ((V)(1D)));
return new Tup(((V)((FdLibm.Acos(H404((ToNum(z_3792) / ToNum(l_3794)), (-1D), 1D)) / D2R_11))), ((V)((System.Math.Abs(FdLibm.Atan2(ToNum(x_3790), (-ToNum(y_3791)))) / D2R_11))));
return default;
}, 3, "", true);
cov_3697 = Fn((V _arrowThis3803, int _argc3796, V p_3802, V _a3799, V _a3800, V _a3801, V[] _rest3797) => {
V hpa_3804 = default;
V hph_3805 = default;
V bpa_3806 = default;
V bph_3807 = default;
V w_3808 = default;
{ Tup _t3809 = CallT(ang_3696, V.Undef, ((V)(((ToNum(GetI(p_3802, 0)) - ToNum(HX_3671)) / ToNum(SR_3674)))), ((V)(((ToNum(GetI(p_3802, 1)) - ToNum(HY_3672)) / ToNum(SRY_3675)))), ((V)((ToNum(GetI(p_3802, 2)) / ToNum(SR_3674))))).Listed();
hpa_3804 = _t3809.Get(0);
hph_3805 = _t3809.Get(1);
}
{ Tup _t3810 = CallT(ang_3696, V.Undef, ((V)(((ToNum(GetI(p_3802, 0)) - ToNum(BX_3676)) / ToNum(BW_3678)))), ((V)(((ToNum(GetI(p_3802, 1)) - ToNum(BY_3677)) / ToNum(BH_3679)))), ((V)((ToNum(GetI(p_3802, 2)) / BZ_3680)))).Listed();
bpa_3806 = _t3810.Get(0);
bph_3807 = _t3810.Get(1);
}
w_3808 = Call(own_3695, V.Undef, p_3802);
return ((V)(((ToNum(w_3808) * (ToNum(hpa_3804) - ToNum(Call(tab_3687, V.Undef, hA_3688, hph_3805)))) + ((1D - ToNum(w_3808)) * (ToNum(bpa_3806) - ToNum(Call(tab_3687, V.Undef, bA_3689, bph_3807)))))));
return default;
}, 1, "", true);
NA_3698 = (GetC(H_3670, "meshA", ref _ic3710[1847]) is var _t3811 && Truthy(_t3811) ? _t3811 : ((V)(44D)));
NR_3699 = (GetC(H_3670, "meshR", ref _ic3710[1848]) is var _t3812 && Truthy(_t3812) ? _t3812 : ((V)(8D)));
PM_3700 = (System.Math.PI * 0.985);
edge_3701 = Array_from(Lit(ref _sh[27], _ln[27], NA_3698), Fn((V _arrowThis3821, int _argc3813, V __3819, V i_3820, V _a3817, V _a3818, V[] _rest3814) => {
double ph_3822 = 0;
double lo_3823 = 0;
double hi_3824 = 0;
ph_3822 = ((ToNum(i_3820) / ToNum(NA_3698)) * TAU_12);
lo_3823 = 0D;
hi_3824 = PM_3700;
if (LeN(Call(cov_3697, V.Undef, Call(S_3692, V.Undef, Call(dir_3690, V.Undef, ((V)(hi_3824)), ((V)(ph_3822))), ((V)(1D)))), 0D)) {
return ((V)(hi_3824));
}
if (GtN(Call(cov_3697, V.Undef, Call(S_3692, V.Undef, Call(dir_3690, V.Undef, ((V)(lo_3823)), ((V)(ph_3822))), ((V)(1D)))), 0D)) {
return ((V)(lo_3823));
}
{
double k_3825 = 0;
k_3825 = 0D;
while (true) {
if (!((k_3825 < 24D))) break;
double m_3827 = 0;
m_3827 = ((lo_3823 + hi_3824) / 2D);
if (GtN(Call(cov_3697, V.Undef, Call(S_3692, V.Undef, Call(dir_3690, V.Undef, ((V)(m_3827)), ((V)(ph_3822))), ((V)(1D)))), 0D)) {
hi_3824 = m_3827;
} else {
lo_3823 = m_3827;
}
k_3825++;
}
}
return ((V)(hi_3824));
return default;
}, 2, "", true));
zig_3702 = (ToNum((!GetC(H_3670, "zig", ref _ic3710[1850]).IsNullish ? GetC(H_3670, "zig", ref _ic3710[1849]) : ((V)(7D)))) * D2R_11);
mesh_3703 = Arr();
{
double r_3828 = 0;
r_3828 = 0D;
while (true) {
if (!(Le(((V)(r_3828)), NR_3699))) break;
V row_3830 = default;
row_3830 = Arr();
{
double i_3831 = 0;
i_3831 = 0D;
while (true) {
if (!(Lt(((V)(i_3831)), NA_3698))) break;
double ph_3833 = 0;
V a0_3834 = default;
V a_3835 = default;
V p_3836 = default;
ph_3833 = ((i_3831 / ToNum(NA_3698)) * TAU_12);
a0_3834 = GetIdx(edge_3701, i_3831);
a_3835 = ((r_3828 == 0D) ? ((V)(Max(0D, (ToNum(a0_3834) - (NumTruthy((i_3831 % 2D)) ? 0D : zig_3702))))) : Add(a0_3834, ((V)((((PM_3700 - ToNum(a0_3834)) * r_3828) / ToNum(NR_3699))))));
p_3836 = Call(S_3692, V.Undef, Call(dir_3690, V.Undef, a_3835, ((V)(ph_3833))), ((V)(0.985)));
PushC(row_3830, ref _mc3837[274], Lit(ref _sh[28], _ln[28], p_3836, Call(own_3695, V.Undef, p_3836)));
i_3831++;
}
}
PushC(mesh_3703, ref _mc3837[275], row_3830);
r_3828++;
}
}
hs_3704 = Fn((V _arrowThis3845, int _argc3838, V i_3844, V _a3841, V _a3842, V _a3843, V[] _rest3839) => {
return ((V)(((((FdLibm.Sin(((ToNum(i_3844) * 12.9898) + 4.1)) * 43758.5453) % 1D) + 1D) % 1D)));
}, 1, "", true);
sp_3705 = Arr();
n_3706 = (GetC(H_3670, "n", ref _ic3710[1851]) is var _t3846 && Truthy(_t3846) ? _t3846 : ((V)(300D)));
L0_3707 = (GetC(H_3670, "len", ref _ic3710[1852]) is var _t3847 && Truthy(_t3847) ? _t3847 : ((V)(9D)));
W0_3708 = (GetC(H_3670, "w", ref _ic3710[1853]) is var _t3848 && Truthy(_t3848) ? _t3848 : ((V)(3.4)));
{
double i_3849 = 0;
i_3849 = 0D;
while (true) {
if (!(Lt(((V)(i_3849)), n_3706))) break;
double y_3851 = 0;
double rr_3852 = 0;
double t_3853 = 0;
V u_3854 = default;
V root_3855 = default;
double pa_3856 = 0;
double ph_3857 = 0;
V nr_3858 = default;
V e_3859 = default;
y_3851 = (1D - ((2D * (i_3849 + 0.5)) / ToNum(n_3706)));
rr_3852 = System.Math.Sqrt((1D - (y_3851 * y_3851)));
t_3853 = (i_3849 * 2.399963);
u_3854 = Arr(((V)((rr_3852 * FdLibm.Cos(t_3853)))), ((V)(y_3851)), ((V)((rr_3852 * FdLibm.Sin(t_3853)))));
root_3855 = Call(S_3692, V.Undef, u_3854, ((V)(1D)));
if (LtN(Call(cov_3697, V.Undef, root_3855), 3D)) {
goto _cont3850;
}
pa_3856 = FdLibm.Acos(H404(ToNum(GetI(u_3854, 2)), (-1D), 1D));
ph_3857 = FdLibm.Atan2(ToNum(GetI(u_3854, 0)), (-ToNum(GetI(u_3854, 1))));
nr_3858 = Call(nrm_3691, V.Undef, Arr(((V)((ToNum(GetI(u_3854, 0)) / ToNum(RX_3684)))), ((V)((ToNum(GetI(u_3854, 1)) / ToNum(RY_3685)))), ((V)((ToNum(GetI(u_3854, 2)) / ToNum(RZ_3686))))));
e_3859 = Call(nrm_3691, V.Undef, Arr(((V)(((ToNum(RX_3684) * FdLibm.Cos(pa_3856)) * FdLibm.Sin(ph_3857)))), ((V)((((-ToNum(RY_3685)) * FdLibm.Cos(pa_3856)) * FdLibm.Cos(ph_3857)))), ((V)(((-ToNum(RZ_3686)) * FdLibm.Sin(pa_3856))))));
if (Truthy(GetC(H_3670, "comb", ref _ic3710[1854]))) {
V v_3860 = default;
double vn_3861 = 0;
v_3860 = Arr(((V)(0D)), Add(GetI(GetC(H_3670, "comb", ref _ic3710[1855]), 0), ((V)((ToNum(GetI(GetC(H_3670, "comb", ref _ic3710[1856]), 1)) * Max(0D, (-ToNum(GetI(nr_3858, 2)))))))), ((V)((-1D))));
vn_3861 = ((ToNum(GetI(v_3860, 1)) * ToNum(GetI(nr_3858, 1))) + (ToNum(GetI(v_3860, 2)) * ToNum(GetI(nr_3858, 2))));
e_3859 = InvokeC(v_3860, "map", ref _mc3837[276], Fn((V _arrowThis3870, int _argc3862, V x_3868, V j_3869, V _a3866, V _a3867, V[] _rest3863) => {
return ((V)((ToNum(x_3868) - (vn_3861 * ToNum(GetK(nr_3858, j_3869))))));
}, 2, "", true));
OpSetK(e_3859, ((V)(0D)), 2, ((V)((1D - (H402((ToNum(GetI(nr_3858, 1)) / 0.5)) * H402(((-ToNum(GetI(nr_3858, 2))) / 0.4)))))));
e_3859 = Call(nrm_3691, V.Undef, e_3859);
}
PushC(sp_3705, ref _mc3837[277], Lit(ref _sh[29], _ln[29], root_3855, nr_3858, e_3859, ((V)((ToNum(L0_3707) * (0.8 + (0.4 * H3871(i_3849)))))), W0_3708, Call(own_3695, V.Undef, root_3855), ((V)((ToNum((!GetC(H_3670, "rim", ref _ic3710[1858]).IsNullish ? GetC(H_3670, "rim", ref _ic3710[1857]) : ((V)(0.45)))) * Pow((1D - System.Math.Abs(ToNum(GetI(nr_3858, 2)))), 2D)))), GetLen(sp_3705)));
_cont3850: ;
i_3849++;
}
}
nH_3709 = GetLen(InvokeC(sp_3705, "filter", ref _mc3837[278], Fn((V _arrowThis3879, int _argc3872, V q_3878, V _a3875, V _a3876, V _a3877, V[] _rest3873) => {
IC[] _ic3880 = _ic;
return (GtN(GetC(q_3878, "o", ref _ic3880[1859]), 0.5) ? V.True : V.False);
}, 1, "", true)));
return Lit(ref _sh[30], _ln[30], mesh_3703, sp_3705, nH_3709, ((V)((ToNum(GetLen(sp_3705)) - ToNum(nH_3709)))), (!GetC(H_3670, "tipF", ref _ic3710[1861]).IsNullish ? GetC(H_3670, "tipF", ref _ic3710[1860]) : ((V)(0.62))), (GetC(H_3670, "lay", ref _ic3710[1862]) is var _t3881 && Truthy(_t3881) ? _t3881 : Arr(((V)(0.28)), ((V)(1D)), ((V)(0.22)))), (GetC(H_3670, "layUp", ref _ic3710[1863]) is var _t3882 && Truthy(_t3882) ? _t3882 : Arr(((V)(1.25)), ((V)(0.45)), ((V)(0D)))));
return default;
}, 1, "coatBuild", false);
hogBuild_75 = Fn((V _self3883, int _argc3884, V D_3890, V _a3887, V _a3888, V _a3889, V[] _rest3885) => {
MC[] _mc3921 = _mc;
IC[] _ic3919 = _ic;
V M_3891 = default;
V H_3892 = default;
V C_3893 = default;
V zc_3894 = default;
V RZ_3895 = default;
V P_3896 = default;
V ring_3897 = default;
V c0_3898 = default;
V c1_3899 = default;
V ang_3900 = default;
V rad_3901 = default;
V V_3902 = default;
V T_3903 = default;
V prof_3904 = default;
V rim_3905 = default;
V rv0_3906 = default;
V rt_3907 = default;
double aE_3908 = 0;
double yc_3909 = 0;
V rv_3910 = default;
V zr_3911 = default;
V sh_3912 = default;
V nrm_3913 = default;
V A_3914 = default;
V B_3915 = default;
V G_3916 = default;
V QN_3917 = default;
V sp_3918 = default;
if (_self3883.IsNullish) _self3883 = GlobalV;
M_3891 = GetC(D_3890, "mane", ref _ic3919[1864]);
H_3892 = GetC(M_3891, "hog", ref _ic3919[1865]);
C_3893 = GetC(M_3891, "c", ref _ic3919[1866]);
zc_3894 = (!GetC(H_3892, "z", ref _ic3919[1868]).IsNullish ? GetC(H_3892, "z", ref _ic3919[1867]) : ((V)((-5D))));
RZ_3895 = (GetC(H_3892, "rz", ref _ic3919[1869]) is var _t3920 && Truthy(_t3920) ? _t3920 : ((V)(30D)));
P_3896 = Call(flat_34, V.Undef, Call(parsePath_26, V.Undef, GetC(M_3891, "d", ref _ic3919[1870])), ((V)(1D)));
ring_3897 = InvokeC(P_3896, "slice", ref _mc3921[279], ((V)(1D)), ((V)((ToNum(GetLen(P_3896)) - 2D))));
c0_3898 = GetI(P_3896, 0);
c1_3899 = GetIdx(P_3896, (ToNum(GetLen(P_3896)) - 2D));
ang_3900 = Fn((V _arrowThis3929, int _argc3922, V p_3928, V _a3925, V _a3926, V _a3927, V[] _rest3923) => {
return ((V)(FdLibm.Atan2((ToNum(GetI(p_3928, 0)) - ToNum(GetI(C_3893, 0))), (ToNum(GetI(C_3893, 1)) - ToNum(GetI(p_3928, 1))))));
}, 1, "", true);
rad_3901 = Fn((V _arrowThis3937, int _argc3930, V p_3936, V _a3933, V _a3934, V _a3935, V[] _rest3931) => {
return ((V)(Hypot((ToNum(GetI(p_3936, 0)) - ToNum(GetI(C_3893, 0))), (ToNum(GetI(p_3936, 1)) - ToNum(GetI(C_3893, 1))))));
}, 1, "", true);
V_3902 = InvokeC(ring_3897, "filter", ref _mc3921[280], Fn((V _arrowThis3946, int _argc3938, V p_3944, V i_3945, V _a3942, V _a3943, V[] _rest3939) => {
return (((ToNum(i_3945) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true));
T_3903 = InvokeC(ring_3897, "filter", ref _mc3921[281], Fn((V _arrowThis3955, int _argc3947, V p_3953, V i_3954, V _a3951, V _a3952, V[] _rest3948) => {
return (((ToNum(i_3954) % 2D) == 1D) ? V.True : V.False);
}, 2, "", true));
prof_3904 = Fn((V _arrowThis3963, int _argc3956, V L_3962, V _a3959, V _a3960, V _a3961, V[] _rest3957) => {
MC[] _mc3982 = _mc;
V A_3964 = default;
A_3964 = InvokeC(InvokeC(L_3962, "map", ref _mc3982[282], FnTup((V _arrowThis3981, int _argc3974, V p_3980, V _a3977, V _a3978, V _a3979, V[] _rest3975) => {
return new Tup(Call(ang_3900, V.Undef, p_3980), Call(rad_3901, V.Undef, p_3980));
}, 1, "", true)), "sort", ref _mc3982[283], Fn((V _arrowThis3973, int _argc3965, V a_3971, V b_3972, V _a3969, V _a3970, V[] _rest3966) => {
return ((V)((ToNum(GetI(a_3971, 0)) - ToNum(GetI(b_3972, 0)))));
}, 2, "", true));
return Fn((V _arrowThis3990, int _argc3983, V a_3989, V _a3986, V _a3987, V _a3988, V[] _rest3984) => {
if (Le(a_3989, GetI(GetI(A_3964, 0), 0))) {
return GetI(GetI(A_3964, 0), 1);
}
{
double i_3991 = 0;
i_3991 = 1D;
while (true) {
if (!(Lt(((V)(i_3991)), GetLen(A_3964)))) break;
if (Le(a_3989, GetI(GetIdx(A_3964, i_3991), 0))) {
return Call(lerp_15, V.Undef, GetI(GetIdx(A_3964, (i_3991 - 1D)), 1), GetI(GetIdx(A_3964, i_3991), 1), ((V)(((ToNum(a_3989) - ToNum(GetI(GetIdx(A_3964, (i_3991 - 1D)), 0))) / (ToNum(GetI(GetIdx(A_3964, i_3991), 0)) - ToNum(GetI(GetIdx(A_3964, (i_3991 - 1D)), 0)))))));
}
i_3991++;
}
}
return GetI(GetIdx(A_3964, (ToNum(GetLen(A_3964)) - 1D)), 1);
return default;
}, 1, "", true);
return default;
}, 1, "", true);
rim_3905 = new ArrBuilder().Add(c0_3898).Spread(V_3902).Add(c1_3899).V;
rv0_3906 = Call(prof_3904, V.Undef, rim_3905);
rt_3907 = Call(prof_3904, V.Undef, T_3903);
aE_3908 = System.Math.Abs(ToNum(Call(ang_3900, V.Undef, c0_3898)));
yc_3909 = (ToNum(Add(GetI(c0_3898, 1), GetI(c1_3899, 1))) / 2D);
rv_3910 = Fn((V _arrowThis4000, int _argc3993, V a_3999, V _a3996, V _a3997, V _a3998, V[] _rest3994) => {
return ((System.Math.Abs(ToNum(a_3999)) <= aE_3908) ? Call(rv0_3906, V.Undef, a_3999) : ((V)(((yc_3909 - ToNum(GetI(C_3893, 1))) / Max(0.3, (-FdLibm.Cos(ToNum(a_3999))))))));
}, 1, "", true);
zr_3911 = Fn((V _arrowThis4008, int _argc4001, V a_4007, V _a4004, V _a4005, V _a4006, V[] _rest4002) => {
IC[] _ic4009 = _ic;
return ((V)((ToNum(Add(zc_3894, ((V)((ToNum((!GetC(H_3892, "zt", ref _ic4009[1872]).IsNullish ? GetC(H_3892, "zt", ref _ic4009[1871]) : ((V)(9D)))) * Max(0D, FdLibm.Cos(ToNum(a_4007)))))))) - (ToNum((!GetC(H_3892, "zb", ref _ic4009[1874]).IsNullish ? GetC(H_3892, "zb", ref _ic4009[1873]) : ((V)(6D)))) * Max(0D, (-FdLibm.Cos(ToNum(a_4007))))))));
}, 1, "", true);
sh_3912 = FnTup((V _arrowThis4020, int _argc4010, V a_4016, V b_4017, V r_4018, V rz_4019, V[] _rest4011) => {
return new Tup(Add(GetI(C_3893, 0), ((V)(((ToNum(r_4018) * FdLibm.Cos(ToNum(b_4017))) * FdLibm.Sin(ToNum(a_4016)))))), ((V)((ToNum(GetI(C_3893, 1)) - ((ToNum(r_4018) * FdLibm.Cos(ToNum(b_4017))) * FdLibm.Cos(ToNum(a_4016)))))), ((V)(((ToNum(zc_3894) - (ToNum(rz_4019) * FdLibm.Sin(ToNum(b_4017)))) + ((ToNum(Call(zr_3911, V.Undef, a_4016)) - ToNum(zc_3894)) * FdLibm.Cos(ToNum(b_4017)))))));
}, 4, "", true);
nrm_3913 = FnTup((V _arrowThis4029, int _argc4021, V a_4027, V b_4028, V _a4025, V _a4026, V[] _rest4022) => {
return new Tup(((V)((FdLibm.Cos(ToNum(b_4028)) * FdLibm.Sin(ToNum(a_4027))))), ((V)(((-FdLibm.Cos(ToNum(b_4028))) * FdLibm.Cos(ToNum(a_4027))))), ((V)((-FdLibm.Sin(ToNum(b_4028))))));
}, 2, "", true);
A_3914 = InvokeC(InvokeC(rim_3905, "map", ref _mc3921[285], ang_3900), "concat", ref _mc3921[286], InvokeC(Arr(((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _mc3921[284], Fn((V _arrowThis4037, int _argc4030, V k_4036, V _a4033, V _a4034, V _a4035, V[] _rest4031) => {
return ((V)((aE_3908 + ((ToNum(k_4036) * (TAU_12 - (2D * aE_3908))) / 4D))));
}, 1, "", true)));
B_3915 = InvokeC(Arr(((V)(0D)), ((V)(18D)), ((V)(36D)), ((V)(54D)), ((V)(72D)), ((V)(90D))), "map", ref _mc3921[287], Fn((V _arrowThis4045, int _argc4038, V d_4044, V _a4041, V _a4042, V _a4043, V[] _rest4039) => {
return ((V)((ToNum(d_4044) * D2R_11)));
}, 1, "", true));
G_3916 = InvokeC(B_3915, "map", ref _mc3921[289], Fn((V _arrowThis4053, int _argc4046, V b_4052, V _a4049, V _a4050, V _a4051, V[] _rest4047) => {
MC[] _mc4062 = _mc;
return InvokeC(A_3914, "map", ref _mc4062[288], FnTup((V _arrowThis4061, int _argc4054, V a_4060, V _a4057, V _a4058, V _a4059, V[] _rest4055) => {
return CallT(sh_3912, V.Undef, a_4060, b_4052, Call(rv_3910, V.Undef, a_4060), RZ_3895);
}, 1, "", true));
}, 1, "", true));
QN_3917 = InvokeC(InvokeC(B_3915, "slice", ref _mc3921[291], ((V)(0D)), ((V)((-1D)))), "map", ref _mc3921[292], Fn((V _arrowThis4071, int _argc4063, V b_4069, V j_4070, V _a4067, V _a4068, V[] _rest4064) => {
MC[] _mc4082 = _mc;
return InvokeC(A_3914, "map", ref _mc4082[290], FnTup((V _arrowThis4080, int _argc4072, V a_4078, V i_4079, V _a4076, V _a4077, V[] _rest4073) => {
V a2_4081 = default;
a2_4081 = GetIdx(A_3914, (ToNum(Add(i_4079, ((V)(1D)))) % ToNum(GetLen(A_3914))));
if (Lt(a2_4081, a_4078)) {
a2_4081 = Add(a2_4081, ((V)(TAU_12)));
}
return CallT(nrm_3913, V.Undef, ((V)((ToNum(Add(a_4078, a2_4081)) / 2D))), ((V)((ToNum(Add(b_4069, GetK(B_3915, Add(j_4070, ((V)(1D)))))) / 2D))));
return default;
}, 2, "", true));
}, 2, "", true));
sp_3918 = Arr();
{
double k_4083 = 0;
k_4083 = 0D;
while (true) {
if (!(Lt(((V)(k_4083)), GetLen(T_3903)))) break;
V b1_4085 = default;
V b2_4086 = default;
V t_4087 = default;
double len_4088 = 0;
b1_4085 = GetIdx(V_3902, k_4083);
b2_4086 = GetIdx(V_3902, (k_4083 + 1D));
t_4087 = GetIdx(T_3903, k_4083);
len_4088 = (ToNum(Call(rad_3901, V.Undef, t_4087)) - (ToNum(Add(Call(rad_3901, V.Undef, b1_4085), Call(rad_3901, V.Undef, b2_4086))) / 2D));
PushC(sp_3918, ref _mc3921[293], Lit(ref _sh[31], _ln[31], Arr(GetI(b1_4085, 0), GetI(b1_4085, 1), Call(zr_3911, V.Undef, Call(ang_3900, V.Undef, b1_4085))), Arr(GetI(b2_4086, 0), GetI(b2_4086, 1), Call(zr_3911, V.Undef, Call(ang_3900, V.Undef, b2_4086))), Arr(GetI(t_4087, 0), GetI(t_4087, 1), ((V)((ToNum(Call(zr_3911, V.Undef, Call(ang_3900, V.Undef, t_4087))) - (len_4088 * ToNum(Add((!GetC(H_3892, "tilt", ref _ic3919[1876]).IsNullish ? GetC(H_3892, "tilt", ref _ic3919[1875]) : ((V)(1D))), ((V)((0.8 * Max(0D, FdLibm.Cos(ToNum(Call(ang_3900, V.Undef, t_4087)))))))))))))), Call(nrm_3913, V.Undef, Call(ang_3900, V.Undef, t_4087), ((V)(0D))), ((V)(len_4088)), GetLen(sp_3918)));
k_4083++;
}
}
InvokeC((GetC(H_3892, "rows", ref _ic3919[1878]) is var _t4115 && Truthy(_t4115) ? _t4115 : Arr()), "forEach", ref _mc3921[295], Fn((V _arrowThis4102, int _argc4089, V _a4091, V _a4092, V _a4093, V _a4094, V[] _rest4090) => {
MC[] _mc4114 = _mc;
IC[] _ic4112 = _ic;
double b_4103 = 0;
V full_4104 = default;
double stp_4105 = 0;
double a0_4106 = 0;
V bd_4097 = default;
V m_4099 = default;
V am_4101 = default;
{ V _t4095 = ListOf(_a4091);
{ V _t4096 = GetIdx(_t4095, 0D);
bd_4097 = _t4096; }
{ V _t4098 = GetIdx(_t4095, 1D);
m_4099 = _t4098; }
{ V _t4100 = GetIdx(_t4095, 2D);
am_4101 = _t4100; }
}
b_4103 = (ToNum(bd_4097) * D2R_11);
full_4104 = (GeN(am_4101, 180D) ? V.True : V.False);
stp_4105 = (((Truthy(full_4104) ? 360D : (2D * ToNum(am_4101))) / ToNum(m_4099)) * D2R_11);
a0_4106 = (Truthy(full_4104) ? (-System.Math.PI) : ((-ToNum(am_4101)) * D2R_11));
{
double j_4107 = 0;
j_4107 = 0D;
while (true) {
if (!(Lt(((V)(j_4107)), m_4099))) break;
double a_4109 = 0;
double da_4110 = 0;
double len_4111 = 0;
a_4109 = (a0_4106 + ((j_4107 + 0.5) * stp_4105));
da_4110 = (stp_4105 / 2D);
len_4111 = Max(2D, ((ToNum(Call(rt_3907, V.Undef, ((V)(a_4109)))) - ToNum(Call(rv_3910, V.Undef, ((V)(a_4109))))) * ToNum((GetC(H_3892, "lk", ref _ic4112[1877]) is var _t4113 && Truthy(_t4113) ? _t4113 : ((V)(0.9))))));
PushC(sp_3918, ref _mc4114[294], Lit(ref _sh[32], _ln[32], Call(sh_3912, V.Undef, ((V)((a_4109 - da_4110))), ((V)(b_4103)), Call(rv_3910, V.Undef, ((V)((a_4109 - da_4110)))), RZ_3895), Call(sh_3912, V.Undef, ((V)((a_4109 + da_4110))), ((V)(b_4103)), Call(rv_3910, V.Undef, ((V)((a_4109 + da_4110)))), RZ_3895), Call(sh_3912, V.Undef, ((V)(a_4109)), ((V)(b_4103)), Add(Call(rv_3910, V.Undef, ((V)(a_4109))), ((V)(len_4111))), Add(RZ_3895, ((V)(len_4111)))), Call(nrm_3913, V.Undef, ((V)(a_4109)), ((V)(b_4103))), ((V)(len_4111)), GetLen(sp_3918)));
j_4107++;
}
}
return default;
}, 1, "", true));
return Lit(ref _sh[34], _ln[34], A_3914, B_3915, G_3916, QN_3917, InvokeC(sp_3918, "map", ref _mc3921[296], Fn((V _arrowThis4123, int _argc4116, V s_4122, V _a4119, V _a4120, V _a4121, V[] _rest4117) => {
IC[] _ic4124 = _ic;
return Object_assign(s_4122, Lit(ref _sh[33], _ln[33], ((V)((Hypot((ToNum(GetI(GetC(s_4122, "b2", ref _ic4124[1879]), 0)) - ToNum(GetI(GetC(s_4122, "b1", ref _ic4124[1880]), 0))), (ToNum(GetI(GetC(s_4122, "b2", ref _ic4124[1881]), 1)) - ToNum(GetI(GetC(s_4122, "b1", ref _ic4124[1882]), 1))), (ToNum(GetI(GetC(s_4122, "b2", ref _ic4124[1883]), 2)) - ToNum(GetI(GetC(s_4122, "b1", ref _ic4124[1884]), 2)))) / 2D)))));
}, 1, "", true)));
return default;
}, 1, "hogBuild", false);
loop_80 = Fn((V _self4125, int _argc4126, V now_4132, V _a4129, V _a4130, V _a4131, V[] _rest4127) => {
MC[] _mc4150 = _mc;
IC[] _ic4138 = _ic;
V SP_4133 = default;
V N_4134 = default;
double F_4135 = 0;
double j_4136 = 0;
V c0_4137 = default;
if (_self4125.IsNullish) _self4125 = GlobalV;
SP_4133 = GetC(GV("window", ref _ic4138[1885]), "SquishPerf", ref _ic4138[1886]);
if (Truthy((SP_4133 is var _t4139 && !Truthy(_t4139) ? _t4139 : GetC(SP_4133, "freeze", ref _ic4138[1887])))) {
V back_4140 = default;
if (Truthy(raf_77)) {
Call(GV("cancelAnimationFrame", ref _ic4138[1888]), V.Undef, raf_77);
}
raf_77 = ((V)(0D));
last_78 = now_4132;
Call(GV("clearTimeout", ref _ic4138[1891]), V.Undef, GetC(loop_80, "fz", ref _ic4138[1890]));
back_4140 = Fn((V _arrowThis4147, int _argc4141, V _a4143, V _a4144, V _a4145, V _a4146, V[] _rest4142) => {
IC[] _ic4148 = _ic;
if (Truthy(GetC(SP_4133, "freeze", ref _ic4148[1892]))) {
SetC(loop_80, "fz", Call(GV("setTimeout", ref _ic4148[1893]), V.Undef, back_4140, ((V)(120D))), ref _ic4148[1894]);
return default;
}
if (Truthy(((!(Truthy(raf_77)) ? V.True : V.False) is var _t4149 && !Truthy(_t4149) ? _t4149 : GetC(ALL_76, "size", ref _ic4148[1895])))) {
raf_77 = Call(GV("requestAnimationFrame", ref _ic4148[1896]), V.Undef, loop_80);
}
return default;
}, 0, "", true);
SetC(loop_80, "fz", Call(GV("setTimeout", ref _ic4138[1897]), V.Undef, back_4140, ((V)(120D))), ref _ic4138[1898]);
return default;
}
raf_77 = (Truthy(GetC(ALL_76, "size", ref _ic4138[1900])) ? Call(GV("requestAnimationFrame", ref _ic4138[1899]), V.Undef, loop_80) : ((V)(0D)));
N_4134 = (Truthy((SP_4133 is var _t4151 && !Truthy(_t4151) ? _t4151 : GetC(SP_4133, "rigStride", ref _ic4138[1901]))) ? InvokeC(SP_4133, "rigStride", ref _mc4150[297]) : ((V)(1D)));
F_4135 = ToNum(SetC(loop_80, "f", ((V)((ToNum(Add((GetC(loop_80, "f", ref _ic4138[1902]) is var _t4152 && Truthy(_t4152) ? _t4152 : ((V)(0D))), ((V)(1D)))) % 997920D))), ref _ic4138[1903]));
j_4136 = 0D;
last_78 = now_4132;
c0_4137 = InvokeC(GV("performance", ref _ic4138[1904]), "now", ref _mc4150[298]);
InvokeC(ALL_76, "forEach", ref _mc4150[301], Fn((V _arrowThis4160, int _argc4153, V I_4159, V _a4156, V _a4157, V _a4158, V[] _rest4154) => {
MC[] _mc4164 = _mc;
IC[] _ic4162 = _ic;
double dt_4161 = 0;
if (Truthy(GetC(I_4159, "sqHold", ref _ic4162[1905]))) {
return default;
}
if (NumTruthy(((j_4136++ + F_4135) % ToNum(N_4134)))) {
return default;
}
if (Truthy((GetC(I_4159, "key", ref _ic4162[1906]) is var _t4163 && !Truthy(_t4163) ? _t4163 : GetC(GV("window", ref _ic4162[1907]), "SquishLazy", ref _ic4162[1908])))) {
InvokeC(GetC(GV("window", ref _ic4162[1910]), "SquishLazy", ref _ic4162[1911]), "need", ref _mc4164[299], GetC(I_4159, "key", ref _ic4162[1909]));
}
dt_4161 = H404(((ToNum(now_4132) - ToNum((GetC(I_4159, "sqT", ref _ic4162[1912]) is var _t4165 && Truthy(_t4165) ? _t4165 : ((V)((ToNum(now_4132) - (16D * ToNum(N_4134)))))))) / 1000D), 0.001, (1D / 20D));
SetC(I_4159, "sqT", now_4132, ref _ic4162[1913]);
try {
Call(tick_67, V.Undef, I_4159, now_4132, ((V)(dt_4161)));
} catch (System.Exception _ex4166) {
V e_4167 = default;
e_4167 = Caught(_ex4166);
if (!(Truthy(GetC(I_4159, "err", ref _ic4162[1914])))) {
SetC(I_4159, "err", ((V)(1D)), ref _ic4162[1915]);
InvokeC(GV("console", ref _ic4162[1916]), "error", ref _mc4164[300], ((V)("RiveRig")), e_4167);
}
}
return default;
}, 1, "", true));
if (Truthy(((SP_4133 is var _t4168 && !Truthy(_t4168) ? _t4168 : GetC(SP_4133, "rigCost", ref _ic4138[1917])) is var _t4169 && !Truthy(_t4169) ? _t4169 : ((V)(j_4136))))) {
InvokeC(SP_4133, "rigCost", ref _mc4150[303], ((V)((ToNum(InvokeC(GV("performance", ref _ic4138[1918]), "now", ref _mc4150[302])) - ToNum(c0_4137)))), N_4134);
}
return default;
}, 1, "loop", false);
rgbOf_89 = FnTup((V _self4170, int _argc4171, V e_4177, V _a4174, V _a4175, V _a4176, V[] _rest4172) => {
MC[] _mc4182 = _mc;
IC[] _ic4180 = _ic;
if (_self4170.IsNullish) _self4170 = GlobalV;
try {
V f_4178 = default;
V m_4179 = default;
f_4178 = (GetC(Call(GV("getComputedStyle", ref _ic4180[1919]), V.Undef, e_4177), "fill", ref _ic4180[1920]) is var _t4181 && Truthy(_t4181) ? _t4181 : ((V)("")));
m_4179 = InvokeC(f_4178, "match", ref _mc4182[304], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_4179)) {
V svg_4183 = default;
V g_4184 = default;
V cs_4185 = default;
svg_4183 = GetC(e_4177, "ownerSVGElement", ref _ic4180[1921]);
g_4184 = (svg_4183 is var _t4186 && !Truthy(_t4186) ? _t4186 : InvokeC(svg_4183, "querySelector", ref _mc4182[305], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_4179, 1)).S("\"]").End()))));
{
double i_4187 = 0;
i_4187 = 0D;
while (true) {
if (!(Truthy(((((i_4187 < 3D) ? V.True : V.False) is var _t4189 && !Truthy(_t4189) ? _t4189 : g_4184) is var _t4190 && !Truthy(_t4190) ? _t4190 : (!(Truthy(InvokeC(g_4184, "querySelector", ref _mc4182[306], ((V)("stop"))))) ? V.True : V.False))))) break;
V hr_4191 = default;
hr_4191 = InvokeC(((InvokeC(g_4184, "getAttribute", ref _mc4182[307], ((V)("href"))) is var _t4192 && Truthy(_t4192) ? _t4192 : InvokeC(g_4184, "getAttribute", ref _mc4182[308], ((V)("xlink:href")))) is var _t4193 && Truthy(_t4193) ? _t4193 : ((V)(""))), "slice", ref _mc4182[309], ((V)(1D)));
g_4184 = (Truthy(hr_4191) ? InvokeC(svg_4183, "querySelector", ref _mc4182[310], ((V)(JsStrBuf.Begin().S("[id=\"").V(hr_4191).S("\"]").End()))) : V.Null);
i_4187++;
}
}
cs_4185 = (Truthy(g_4184) ? InvokeC(InvokeC(new ArrBuilder().Spread(InvokeC(g_4184, "querySelectorAll", ref _mc4182[311], ((V)("stop")))).V, "map", ref _mc4182[312], FnTup((V _arrowThis4201, int _argc4194, V s_4200, V _a4197, V _a4198, V _a4199, V[] _rest4195) => {
IC[] _ic4202 = _ic;
return CallT(rgbP_88, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic4202[1923]), V.Undef, s_4200), "stopColor", ref _ic4202[1924]));
}, 1, "", true)), "filter", ref _mc4182[313], GV("Boolean", ref _ic4180[1922])) : Arr());
if (!(Truthy(GetLen(cs_4185)))) {
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc4182[315], Fn((V _arrowThis4210, int _argc4203, V i_4209, V _a4206, V _a4207, V _a4208, V[] _rest4204) => {
MC[] _mc4220 = _mc;
return ((V)((ToNum(InvokeC(cs_4185, "reduce", ref _mc4220[314], Fn((V _arrowThis4219, int _argc4211, V a_4217, V c_4218, V _a4215, V _a4216, V[] _rest4212) => {
return Add(a_4217, GetK(c_4218, i_4209));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(cs_4185)))));
}, 1, "", true)));
}
return Tup.Of((Call(rgbP_88, V.Undef, f_4178) is var _t4221 && Truthy(_t4221) ? _t4221 : Arr(((V)(200D)), ((V)(140D)), ((V)(100D)))));
} catch (System.Exception _ex4222) {
V x_4223 = default;
x_4223 = Caught(_ex4222);
return new Tup(((V)(200D)), ((V)(140D)), ((V)(100D)));
}
return default;
}, 1, "rgbOf", false);
hsl_90 = FnTup((V _self4224, int _argc4225, V _a4227, V _a4228, V _a4229, V _a4230, V[] _rest4226) => {
double mx_4238 = 0;
double mn_4239 = 0;
double l_4240 = 0;
double h_4241 = 0;
double s_4242 = 0;
V r_4233 = default;
V g_4235 = default;
V b_4237 = default;
if (_self4224.IsNullish) _self4224 = GlobalV;
{ V _t4231 = ListOf(_a4227);
{ V _t4232 = GetIdx(_t4231, 0D);
r_4233 = _t4232; }
{ V _t4234 = GetIdx(_t4231, 1D);
g_4235 = _t4234; }
{ V _t4236 = GetIdx(_t4231, 2D);
b_4237 = _t4236; }
}
r_4233 = ((V)((ToNum(r_4233) / 255D)));
g_4235 = ((V)((ToNum(g_4235) / 255D)));
b_4237 = ((V)((ToNum(b_4237) / 255D)));
mx_4238 = Max(ToNum(r_4233), ToNum(g_4235), ToNum(b_4237));
mn_4239 = Min(ToNum(r_4233), ToNum(g_4235), ToNum(b_4237));
l_4240 = ((mx_4238 + mn_4239) / 2D);
h_4241 = 0D;
s_4242 = 0D;
if ((mx_4238 != mn_4239)) {
double d_4243 = 0;
d_4243 = (mx_4238 - mn_4239);
s_4242 = ((l_4240 > 0.5) ? (d_4243 / ((2D - mx_4238) - mn_4239)) : (d_4243 / (mx_4238 + mn_4239)));
h_4241 = (SEqN(r_4233, mx_4238) ? (((ToNum(g_4235) - ToNum(b_4237)) / d_4243) + (Lt(g_4235, b_4237) ? 6D : 0D)) : (SEqN(g_4235, mx_4238) ? (((ToNum(b_4237) - ToNum(r_4233)) / d_4243) + 2D) : (((ToNum(r_4233) - ToNum(g_4235)) / d_4243) + 4D)));
h_4241 = (h_4241 / 6D);
}
return new Tup(((V)(h_4241)), ((V)(s_4242)), ((V)(l_4240)));
return default;
}, 1, "hsl", false);
hex_91 = Fn((V _self4244, int _argc4245, V _a4247, V _a4248, V _a4249, V _a4250, V[] _rest4246) => {
MC[] _mc4278 = _mc;
V f_4258 = default;
V h_4253 = default;
V s_4255 = default;
V l_4257 = default;
if (_self4244.IsNullish) _self4244 = GlobalV;
{ V _t4251 = ListOf(_a4247);
{ V _t4252 = GetIdx(_t4251, 0D);
h_4253 = _t4252; }
{ V _t4254 = GetIdx(_t4251, 1D);
s_4255 = _t4254; }
{ V _t4256 = GetIdx(_t4251, 2D);
l_4257 = _t4256; }
}
f_4258 = Fn((V _arrowThis4266, int _argc4259, V n_4265, V _a4262, V _a4263, V _a4264, V[] _rest4260) => {
double k_4267 = 0;
double a_4268 = 0;
k_4267 = (ToNum(Add(n_4265, ((V)((ToNum(h_4253) * 12D))))) % 12D);
a_4268 = (ToNum(s_4255) * Min(ToNum(l_4257), (1D - ToNum(l_4257))));
return ((V)(Round((255D * (ToNum(l_4257) - (a_4268 * Max((-1D), Min((k_4267 - 3D), (9D - k_4267), 1D))))))));
return default;
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(Arr(Call(f_4258, V.Undef, ((V)(0D))), Call(f_4258, V.Undef, ((V)(8D))), Call(f_4258, V.Undef, ((V)(4D)))), "map", ref _mc4278[318], Fn((V _arrowThis4276, int _argc4269, V v_4275, V _a4272, V _a4273, V _a4274, V[] _rest4270) => {
MC[] _mc4277 = _mc;
return InvokeC(InvokeC(v_4275, "toString", ref _mc4277[316], ((V)(16D))), "padStart", ref _mc4277[317], ((V)(2D)), ((V)("0")));
}, 1, "", true)), "join", ref _mc4278[319], ((V)("")))).End()));
return default;
}, 1, "hex", false);
lightSrc_95 = Fn((V _self4279, int _argc4280, V I_4286, V k_4287, V _a4284, V _a4285, V[] _rest4281) => {
MC[] _mc4306 = _mc;
IC[] _ic4289 = _ic;
V E_4288 = default;
if (_self4279.IsNullish) _self4279 = GlobalV;
E_4288 = (GetC(I_4286, "E", ref _ic4289[1925]) is var _t4290 && Truthy(_t4290) ? _t4290 : NewObj(0).V);
if (SEqS(k_4287, "head")) {
return GetC(E_4288, "skull", ref _ic4289[1926]);
}
if (SEqS(k_4287, "body")) {
return GetC(E_4288, "body", ref _ic4289[1927]);
}
if (SEqS(k_4287, "mane")) {
return GetC(E_4288, "mane", ref _ic4289[1928]);
}
if (SEqS(k_4287, "tail")) {
return GetC(E_4288, "tailF", ref _ic4289[1929]);
}
if ((SEqS(k_4287, "armL") || SEqS(k_4287, "armR"))) {
return (GetC(E_4288, "arms", ref _ic4289[1930]) is var _t4291 && !Truthy(_t4291) ? _t4291 : GetIdx(GetC(E_4288, "arms", ref _ic4289[1931]), (SEqS(k_4287, "armL") ? 0D : 1D)));
}
if ((SEqS(k_4287, "footL") || SEqS(k_4287, "footR"))) {
return ((GetC(E_4288, "feet", ref _ic4289[1932]) is var _t4292 && !Truthy(_t4292) ? _t4292 : GetIdx(GetC(E_4288, "feet", ref _ic4289[1933]), (SEqS(k_4287, "footL") ? 0D : 1D))) is var _t4293 && !Truthy(_t4293) ? _t4293 : GetC(GetIdx(GetC(E_4288, "feet", ref _ic4289[1934]), (SEqS(k_4287, "footL") ? 0D : 1D)), "f", ref _ic4289[1935]));
}
if ((SEqS(k_4287, "earL") || SEqS(k_4287, "earR"))) {
V e_4294 = default;
e_4294 = InvokeC((GetC(E_4288, "ears", ref _ic4289[1940]) is var _t4305 && Truthy(_t4305) ? _t4305 : Arr()), "find", ref _mc4306[320], Fn((V _arrowThis4302, int _argc4295, V x_4301, V _a4298, V _a4299, V _a4300, V[] _rest4296) => {
IC[] _ic4303 = _ic;
return (GetC(x_4301, "o", ref _ic4303[1936]) is var _t4304 && !Truthy(_t4304) ? _t4304 : (SEq(GetC(GetC(x_4301, "o", ref _ic4303[1937]), "parentNode", ref _ic4303[1938]), GetK(GetC(I_4286, "pg", ref _ic4303[1939]), k_4287)) ? V.True : V.False));
}, 1, "", true));
return (e_4294 is var _t4307 && !Truthy(_t4307) ? _t4307 : GetC(e_4294, "o", ref _ic4289[1941]));
}
return V.Null;
return default;
}, 2, "lightSrc", false);
applyLook_97 = Fn((V _self4308, int _argc4309, V I_4315, V _a4312, V _a4313, V _a4314, V[] _rest4310) => {
MC[] _mc4323 = _mc;
IC[] _ic4318 = _ic;
V LK_4316 = default;
V L_4317 = default;
if (_self4308.IsNullish) _self4308 = GlobalV;
LK_4316 = (!GetC(I_4315, "lookM", ref _ic4318[1943]).IsNullish ? GetC(I_4315, "lookM", ref _ic4318[1942]) : ((V)(LOOK_87)));
L_4317 = (Truthy(LK_4316) ? Object_assign(NewObj(0).V, (GetC(I_4315, "sceneL", ref _ic4318[1944]) is var _t4319 && Truthy(_t4319) ? _t4319 : LOOK0_85), (GetK(MODES_86, LK_4316) is var _t4320 && Truthy(_t4320) ? _t4320 : NewObj(0).V)) : V.Null);
if (Truthy((L_4317 is var _t4321 && !Truthy(_t4321) ? _t4321 : (SEq(GetC(L_4317, "lineC", ref _ic4318[1945]), V.Null) ? V.True : V.False)))) {
Delete(L_4317, "lineC");
}
if (Truthy(((L_4317 is var _t4322 && !Truthy(_t4322) ? _t4322 : (GetC(L_4317, "face", ref _ic4318[1946]).IsNullish ? V.True : V.False)) is var _t4324 && !Truthy(_t4324) ? _t4324 : InvokeC(FACE_96, "has", ref _mc4323[321], GetC(I_4315, "key", ref _ic4318[1947]))))) {
SetC(L_4317, "face", InvokeC(FACE_96, "get", ref _mc4323[322], GetC(I_4315, "key", ref _ic4318[1948])), ref _ic4318[1949]);
}
SetC(I_4315, "curL", L_4317, ref _ic4318[1950]);
if (Truthy(GetC(I_4315, "root", ref _ic4318[1951]))) {
Call(setLight_104, V.Undef, I_4315, L_4317);
}
SetC(I_4315, "olDirty", ((V)(1D)), ref _ic4318[1952]);
return default;
}, 1, "applyLook", false);
faceLines_98 = Fn((V _self4325, int _argc4326, V I_4332, V L_4333, V _a4330, V _a4331, V[] _rest4327) => {
MC[] _mc4362 = _mc;
IC[] _ic4338 = _ic;
V E_4334 = default;
V fw_4335 = default;
V NS_4336 = default;
V one_4337 = default;
if (_self4325.IsNullish) _self4325 = GlobalV;
E_4334 = (GetC(I_4332, "E", ref _ic4338[1953]) is var _t4339 && Truthy(_t4339) ? _t4339 : NewObj(0).V);
fw_4335 = ((L_4333 is var _t4340 && !Truthy(_t4340) ? _t4340 : GetC(L_4333, "face", ref _ic4338[1954])) is var _t4341 && Truthy(_t4341) ? _t4341 : ((V)(0D)));
NS_4336 = ((V)("http://www.w3.org/2000/svg"));
SetC(I_4332, "faceW", fw_4335, ref _ic4338[1955]);
one_4337 = Fn((V _arrowThis4350, int _argc4342, V e_4348, V w_4349, V _a4346, V _a4347, V[] _rest4343) => {
MC[] _mc4351 = _mc;
if (!(Truthy(e_4348))) {
return default;
}
if (Truthy(fw_4335)) {
InvokeC(e_4348, "setAttribute", ref _mc4351[323], ((V)("stroke")), Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, e_4348)));
InvokeC(e_4348, "setAttribute", ref _mc4351[324], ((V)("stroke-width")), ((V)(H408(ToNum(w_4349)))));
InvokeC(e_4348, "setAttribute", ref _mc4351[325], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4348, "setAttribute", ref _mc4351[326], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4351[328], Fn((V _arrowThis4359, int _argc4352, V a_4358, V _a4355, V _a4356, V _a4357, V[] _rest4353) => {
MC[] _mc4360 = _mc;
return InvokeC(e_4348, "removeAttribute", ref _mc4360[327], a_4358);
}, 1, "", true));
}
return default;
}, 2, "", true);
Call(one_4337, V.Undef, GetC(E_4334, "nose", ref _ic4338[1956]), ((V)((ToNum(fw_4335) * 1.7))));
Call(one_4337, V.Undef, GetC(E_4334, "mopen", ref _ic4338[1957]), ((V)((ToNum(fw_4335) * 1.7))));
if (Truthy(GetC(E_4334, "muzzle", ref _ic4338[1958]))) {
Call(one_4337, V.Undef, GetC(E_4334, "muzzle", ref _ic4338[1959]), ((V)((ToNum(fw_4335) * 1.6))));
if (Truthy(fw_4335)) {
InvokeC(GetC(E_4334, "muzzle", ref _ic4338[1962]), "setAttribute", ref _mc4362[329], ((V)("stroke")), Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, (GetC(E_4334, "skull", ref _ic4338[1960]) is var _t4361 && Truthy(_t4361) ? _t4361 : GetC(E_4334, "muzzle", ref _ic4338[1961])))));
InvokeC(GetC(E_4334, "muzzle", ref _ic4338[1963]), "setAttribute", ref _mc4362[330], ((V)("stroke-opacity")), ((V)("0.5")));
} else {
InvokeC(GetC(E_4334, "muzzle", ref _ic4338[1964]), "removeAttribute", ref _mc4362[331], ((V)("stroke-opacity")));
}
}
if (Truthy(GetC(E_4334, "mouth", ref _ic4338[1965]))) {
if (GetC(I_4332, "mouthW0", ref _ic4338[1966]).IsNullish) {
SetC(I_4332, "mouthW0", (InvokeC(GetC(E_4334, "mouth", ref _ic4338[1967]), "getAttribute", ref _mc4362[332], ((V)("stroke-width"))) is var _t4363 && Truthy(_t4363) ? _t4363 : ((V)("1.2"))), ref _ic4338[1968]);
}
InvokeC(GetC(E_4334, "mouth", ref _ic4338[1972]), "setAttribute", ref _mc4362[333], ((V)("stroke-width")), (Truthy(fw_4335) ? ((V)(H408(Max(ToNum(GetC(I_4332, "mouthW0", ref _ic4338[1969])), (ToNum(GetC(I_4332, "mouthW0", ref _ic4338[1970])) + (ToNum(fw_4335) * 0.55)))))) : GetC(I_4332, "mouthW0", ref _ic4338[1971])));
}
InvokeC((GetC(E_4334, "eyes", ref _ic4338[1986]) is var _t4388 && Truthy(_t4388) ? _t4388 : Arr()), "forEach", ref _mc4362[339], Fn((V _arrowThis4371, int _argc4364, V o_4370, V _a4367, V _a4368, V _a4369, V[] _rest4365) => {
MC[] _mc4374 = _mc;
IC[] _ic4372 = _ic;
if (!(Truthy(GetC(o_4370, "e", ref _ic4372[1973])))) {
return default;
}
if (Truthy(((!(Truthy(GetC(o_4370, "ring", ref _ic4372[1974]))) ? V.True : V.False) is var _t4373 && !Truthy(_t4373) ? _t4373 : fw_4335))) {
SetC(o_4370, "ring", InvokeC(GV("document", ref _ic4372[1975]), "createElementNS", ref _mc4374[334], NS_4336, ((V)("path"))), ref _ic4372[1976]);
InvokeC(Arr(((V)("fill")), ((V)("none")), ((V)("stroke-linecap")), ((V)("round")), ((V)("stroke-linejoin")), ((V)("round")), ((V)("pointer-events")), ((V)("none")), ((V)("data-lt")), ((V)("1"))), "reduce", ref _mc4374[336], Fn((V _arrowThis4385, int _argc4375, V k_4381, V v_4382, V i_4383, V a_4384, V[] _rest4376) => {
MC[] _mc4387 = _mc;
IC[] _ic4386 = _ic;
if (NumTruthy((ToNum(i_4383) % 2D))) {
InvokeC(GetC(o_4370, "ring", ref _ic4386[1977]), "setAttribute", ref _mc4387[335], GetIdx(a_4384, (ToNum(i_4383) - 1D)), v_4382);
}
return k_4381;
return default;
}, 4, "", true), ((V)(0D)));
InvokeC(GetC(o_4370, "e", ref _ic4372[1979]), "before", ref _mc4374[337], GetC(o_4370, "ring", ref _ic4372[1978]));
SetC(o_4370, "ringD", V.Null, ref _ic4372[1980]);
}
if (Truthy(GetC(o_4370, "ring", ref _ic4372[1981]))) {
SetC(GetC(GetC(o_4370, "ring", ref _ic4372[1982]), "style", ref _ic4372[1983]), "display", ((V)((Truthy(fw_4335) ? "" : "none"))), ref _ic4372[1984]);
InvokeC(GetC(o_4370, "ring", ref _ic4372[1985]), "setAttribute", ref _mc4374[338], ((V)("stroke")), ((V)("#1c1024")));
}
return default;
}, 1, "", true));
return default;
}, 2, "faceLines", false);
sqSvgPt_99 = Fn((V _self4389, int _argc4390, V e_4396, V x_4397, V y_4398, V _a4395, V[] _rest4391) => {
MC[] _mc4402 = _mc;
IC[] _ic4401 = _ic;
V s_4399 = default;
V q_4400 = default;
if (_self4389.IsNullish) _self4389 = GlobalV;
s_4399 = GetC(e_4396, "ownerSVGElement", ref _ic4401[1987]);
if ((!(Truthy(s_4399)) || !(Truthy(GetC(s_4399, "createSVGPoint", ref _ic4401[1988]))))) {
return New(GV("DOMPoint", ref _ic4401[1989]), x_4397, y_4398);
}
q_4400 = InvokeC(s_4399, "createSVGPoint", ref _mc4402[340]);
SetC(q_4400, "x", x_4397, ref _ic4401[1990]);
SetC(q_4400, "y", y_4398, ref _ic4401[1991]);
return q_4400;
return default;
}, 3, "sqSvgPt", false);
outlineEls_100 = Fn((V _self4403, int _argc4404, V I_4410, V _a4407, V _a4408, V _a4409, V[] _rest4405) => {
MC[] _mc4435 = _mc;
IC[] _ic4433 = _ic;
V root_4411 = default;
V els_4412 = default;
V info_4413 = default;
V all_4414 = default;
V late_4415 = default;
V tubes_4416 = default;
V filledT_4417 = default;
V rb_4418 = default;
double RA_4419 = 0;
V each_4420 = default;
V RSE_4421 = default;
V PART_4422 = default;
V roleOf_4423 = default;
V footOf_4424 = default;
V BE_4425 = default;
V fillA_4426 = default;
V @out_4427 = default;
V R0_4428 = default;
V rs_4429 = default;
V grp_4430 = default;
double ci_4431 = 0;
V tb_4432 = default;
if (_self4403.IsNullish) _self4403 = GlobalV;
root_4411 = (GetC(I_4410, "root", ref _ic4433[1992]) is var _t4434 && Truthy(_t4434) ? _t4434 : GetC(I_4410, "art", ref _ic4433[1993]));
if (((!(Truthy(root_4411)) || !(Truthy(GetC(root_4411, "getCTM", ref _ic4433[1994])))) || !(Truthy(InvokeC(root_4411, "getCTM", ref _mc4435[341]))))) {
return V.Null;
}
els_4412 = InvokeC(new ArrBuilder().Spread(InvokeC(root_4411, "querySelectorAll", ref _mc4435[343], ((V)("path,ellipse,circle,rect,polygon")))).V, "filter", ref _mc4435[344], Fn((V _arrowThis4443, int _argc4436, V e_4442, V _a4439, V _a4440, V _a4441, V[] _rest4437) => {
MC[] _mc4444 = _mc;
return (!(Truthy(InvokeC(e_4442, "closest", ref _mc4444[342], ((V)("defs,clipPath,mask,pattern,[data-lt],[data-nol]"))))) ? V.True : V.False);
}, 1, "", true));
info_4413 = Arr();
all_4414 = Arr();
late_4415 = Arr();
tubes_4416 = Arr();
filledT_4417 = New(GV("Set", ref _ic4433[1995]));
rb_4418 = InvokeC(root_4411, "getBoundingClientRect", ref _mc4435[345]);
RA_4419 = Max(1D, (ToNum(GetC(rb_4418, "width", ref _ic4433[1996])) * ToNum(GetC(rb_4418, "height", ref _ic4433[1997]))));
each_4420 = Arr();
RSE_4421 = Call(Fn((V _arrowThis4452, int _argc4445, V q_4451, V _a4448, V _a4449, V _a4450, V[] _rest4446) => {
IC[] _ic4453 = _ic;
return (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(q_4451, "a", ref _ic4453[1998])) * ToNum(GetC(q_4451, "d", ref _ic4453[1999]))) - (ToNum(GetC(q_4451, "b", ref _ic4453[2000])) * ToNum(GetC(q_4451, "c", ref _ic4453[2001])))))))) is var _t4454 && Truthy(_t4454) ? _t4454 : ((V)(1D)));
}, 1, "", true), V.Undef, InvokeC(root_4411, "getCTM", ref _mc4435[346]));
PART_4422 = New(GV("Set", ref _ic4433[2002]), Arr(((V)("head")), ((V)("arm")), ((V)("hand")), ((V)("foot")), ((V)("leg")), ((V)("wing")), ((V)("tail")), ((V)("earF")), ((V)("earP")), ((V)("pup"))));
roleOf_4423 = New(GV("Map", ref _ic4433[2003]));
InvokeC((GetC(I_4410, "items", ref _ic4433[2008]) is var _t4467 && Truthy(_t4467) ? _t4467 : Arr()), "forEach", ref _mc4435[350], Fn((V _arrowThis4462, int _argc4455, V q_4461, V _a4458, V _a4459, V _a4460, V[] _rest4456) => {
MC[] _mc4465 = _mc;
IC[] _ic4463 = _ic;
if (Truthy((q_4461 is var _t4464 && !Truthy(_t4464) ? _t4464 : GetC(q_4461, "e", ref _ic4463[2004])))) {
InvokeC(roleOf_4423, "set", ref _mc4465[349], GetC(q_4461, "e", ref _ic4463[2005]), (InvokeC(PART_4422, "has", ref _mc4465[347], GetC(q_4461, "role", ref _ic4463[2006])) is var _t4466 && Truthy(_t4466) ? _t4466 : InvokeC(PART_4422, "has", ref _mc4465[348], GetC(q_4461, "pet", ref _ic4463[2007]))));
}
return default;
}, 1, "", true));
footOf_4424 = New(GV("Map", ref _ic4433[2009]));
BE_4425 = ((!(Truthy(GetC(I_4410, "generic", ref _ic4433[2010]))) ? V.True : V.False) is var _t4468 && !Truthy(_t4468) ? _t4468 : GetC(I_4410, "E", ref _ic4433[2011]));
if (Truthy(BE_4425)) {
InvokeC(InvokeC(Arr(GetC(BE_4425, "skull", ref _ic4433[2015]), GetC(BE_4425, "tailF", ref _ic4433[2016])), "concat", ref _mc4435[353], (GetC(BE_4425, "arms", ref _ic4433[2012]) is var _t4478 && Truthy(_t4478) ? _t4478 : Arr()), InvokeC((GetC(BE_4425, "ears", ref _ic4433[2014]) is var _t4489 && Truthy(_t4489) ? _t4489 : Arr()), "map", ref _mc4435[352], Fn((V _arrowThis4486, int _argc4479, V x_4485, V _a4482, V _a4483, V _a4484, V[] _rest4480) => {
IC[] _ic4487 = _ic;
return (x_4485 is var _t4488 && !Truthy(_t4488) ? _t4488 : GetC(x_4485, "o", ref _ic4487[2013]));
}, 1, "", true))), "forEach", ref _mc4435[354], Fn((V _arrowThis4476, int _argc4469, V e_4475, V _a4472, V _a4473, V _a4474, V[] _rest4470) => {
MC[] _mc4477 = _mc;
if (Truthy(e_4475)) {
InvokeC(roleOf_4423, "set", ref _mc4477[351], e_4475, (true ? V.True : V.False));
}
return default;
}, 1, "", true));
InvokeC((GetC(BE_4425, "feet", ref _ic4433[2020]) is var _t4502 && Truthy(_t4502) ? _t4502 : Arr()), "forEach", ref _mc4435[357], Fn((V _arrowThis4498, int _argc4490, V f_4496, V i_4497, V _a4494, V _a4495, V[] _rest4491) => {
MC[] _mc4501 = _mc;
IC[] _ic4499 = _ic;
if (Truthy((f_4496 is var _t4500 && !Truthy(_t4500) ? _t4500 : GetC(f_4496, "f", ref _ic4499[2017])))) {
InvokeC(roleOf_4423, "set", ref _mc4501[355], GetC(f_4496, "f", ref _ic4499[2018]), (true ? V.True : V.False));
InvokeC(footOf_4424, "set", ref _mc4501[356], GetC(f_4496, "f", ref _ic4499[2019]), ((V)((Truthy(i_4497) ? "footR" : "footL"))));
}
return default;
}, 2, "", true));
if (Truthy(GetC(BE_4425, "collar", ref _ic4433[2021]))) {
InvokeC(roleOf_4423, "set", ref _mc4435[358], GetC(BE_4425, "collar", ref _ic4433[2022]), (true ? V.True : V.False));
}
}
fillA_4426 = Fn((V _arrowThis4511, int _argc4503, V e_4509, V cs_4510, V _a4507, V _a4508, V[] _rest4504) => {
MC[] _mc4516 = _mc;
IC[] _ic4514 = _ic;
double a_4512 = 0;
V m_4513 = default;
a_4512 = ToNum(GetC(cs_4510, "fillOpacity", ref _ic4514[2023]));
m_4513 = InvokeC((GetC(cs_4510, "fill", ref _ic4514[2024]) is var _t4515 && Truthy(_t4515) ? _t4515 : ((V)(""))), "match", ref _mc4516[359], NewRegExp(RX5, "url\\([\"']?#([^\"')]+)[\"']?\\)", ""));
if (Truthy(m_4513)) {
V svg_4517 = default;
V g_4518 = default;
V st_4519 = default;
svg_4517 = GetC(e_4509, "ownerSVGElement", ref _ic4514[2025]);
g_4518 = (svg_4517 is var _t4520 && !Truthy(_t4520) ? _t4520 : InvokeC(svg_4517, "querySelector", ref _mc4516[360], ((V)(JsStrBuf.Begin().S("[id=\"").V(GetI(m_4513, 1)).S("\"]").End()))));
st_4519 = (Truthy(g_4518) ? new ArrBuilder().Spread(InvokeC(g_4518, "querySelectorAll", ref _mc4516[361], ((V)("stop")))).V : Arr());
if (Truthy(GetLen(st_4519))) {
a_4512 = (a_4512 * (ToNum(InvokeC(st_4519, "reduce", ref _mc4516[362], Fn((V _arrowThis4529, int _argc4521, V t_4527, V x_4528, V _a4525, V _a4526, V[] _rest4522) => {
IC[] _ic4530 = _ic;
return Add(t_4527, ((V)(ToNum(GetC(Call(GV("getComputedStyle", ref _ic4530[2026]), V.Undef, x_4528), "stopOpacity", ref _ic4530[2027])))));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(st_4519))));
}
}
return ((V)(a_4512));
return default;
}, 2, "", true);
InvokeC(els_4412, "forEach", ref _mc4435[383], Fn((V _arrowThis4538, int _argc4531, V e_4537, V _a4534, V _a4535, V _a4536, V[] _rest4532) => {
MC[] _mc4554 = _mc;
IC[] _ic4550 = _ic;
V cs_4539 = default;
double op_4540 = 0;
V cl_4541 = default;
V a_4542 = default;
V hid_4543 = default;
V ctm_4544 = default;
double fa_4545 = 0;
V it_4546 = default;
V olg_4547 = default;
V ss_4548 = default;
V r_4549 = default;
cs_4539 = Call(GV("getComputedStyle", ref _ic4550[2028]), V.Undef, e_4537);
if ((!(Truthy(GetC(cs_4539, "fill", ref _ic4550[2029]))) || SEqS(GetC(cs_4539, "fill", ref _ic4550[2030]), "none"))) {
if (Truthy(((((((SEqS(GetC(e_4537, "tagName", ref _ic4550[2031]), "path") ? V.True : V.False) is var _t4551 && !Truthy(_t4551) ? _t4551 : GetC(cs_4539, "stroke", ref _ic4550[2032])) is var _t4552 && !Truthy(_t4552) ? _t4552 : (!SEqS(GetC(cs_4539, "stroke", ref _ic4550[2033]), "none") ? V.True : V.False)) is var _t4553 && !Truthy(_t4553) ? _t4553 : ((!(Truthy(GetC(cs_4539, "strokeDasharray", ref _ic4550[2034]))) || SEqS(GetC(cs_4539, "strokeDasharray", ref _ic4550[2035]), "none")) ? V.True : V.False)) is var _t4555 && !Truthy(_t4555) ? _t4555 : (!(Truthy(InvokeC(e_4537, "getAttribute", ref _mc4554[363], ((V)("clip-path"))))) ? V.True : V.False)) is var _t4556 && !Truthy(_t4556) ? _t4556 : (!(Truthy(InvokeC(e_4537, "getAttribute", ref _mc4554[364], ((V)("mask"))))) ? V.True : V.False)))) {
PushC(tubes_4416, ref _mc4554[365], e_4537);
}
return default;
}
if (SEqS(GetC(cs_4539, "visibility", ref _ic4550[2036]), "hidden")) {
return default;
}
op_4540 = (SEqS(GetC(cs_4539, "display", ref _ic4550[2038]), "none") ? 0D : ToNum(GetC(cs_4539, "opacity", ref _ic4550[2037])));
cl_4541 = (!(!(Truthy((InvokeC(e_4537, "getAttribute", ref _mc4554[366], ((V)("clip-path"))) is var _t4557 && Truthy(_t4557) ? _t4557 : InvokeC(e_4537, "getAttribute", ref _mc4554[367], ((V)("mask"))))))) ? V.True : V.False);
a_4542 = GetC(e_4537, "parentNode", ref _ic4550[2039]);
hid_4543 = (SEqS(GetC(cs_4539, "display", ref _ic4550[2040]), "none") ? V.True : V.False);
while (Truthy(((a_4542 is var _t4558 && !Truthy(_t4558) ? _t4558 : (!SEq(a_4542, root_4411) ? V.True : V.False)) is var _t4559 && !Truthy(_t4559) ? _t4559 : (SEqN(GetC(a_4542, "nodeType", ref _ic4550[2041]), 1D) ? V.True : V.False)))) {
V s2_4560 = default;
if (Truthy((((InvokeC(a_4542, "getAttribute", ref _mc4554[368], ((V)("clip-path"))) is var _t4561 && Truthy(_t4561) ? _t4561 : InvokeC(a_4542, "getAttribute", ref _mc4554[369], ((V)("mask")))) is var _t4564 && !Truthy(_t4564) ? _t4564 : (!(Truthy(((BE_4425 is var _t4562 && !Truthy(_t4562) ? _t4562 : InvokeC(roleOf_4423, "get", ref _mc4554[370], e_4537)) is var _t4563 && !Truthy(_t4563) ? _t4563 : (SEq(GetC(a_4542, "parentNode", ref _ic4550[2042]), root_4411) ? V.True : V.False)))) ? V.True : V.False)) is var _t4566 && !Truthy(_t4566) ? _t4566 : (!(Truthy((InvokeC(roleOf_4423, "get", ref _mc4554[371], e_4537) is var _t4565 && !Truthy(_t4565) ? _t4565 : InvokeC(a_4542, "hasAttribute", ref _mc4554[372], ((V)("data-olm")))))) ? V.True : V.False)))) {
cl_4541 = (true ? V.True : V.False);
}
s2_4560 = Call(GV("getComputedStyle", ref _ic4550[2043]), V.Undef, a_4542);
if (SEqS(GetC(s2_4560, "display", ref _ic4550[2044]), "none")) {
hid_4543 = (true ? V.True : V.False);
break;
}
op_4540 = (op_4540 * ToNum(GetC(s2_4560, "opacity", ref _ic4550[2045])));
a_4542 = GetC(a_4542, "parentNode", ref _ic4550[2046]);
}
if (Truthy((hid_4543 is var _t4567 && Truthy(_t4567) ? _t4567 : ((op_4540 < 0.5) ? V.True : V.False)))) {
if (!(Truthy(cl_4541))) {
PushC(late_4415, ref _mc4554[373], e_4537);
}
return default;
}
ctm_4544 = InvokeC(e_4537, "getCTM", ref _mc4554[374]);
if (!(Truthy(ctm_4544))) {
return default;
}
fa_4545 = (ToNum(Call(fillA_4426, V.Undef, e_4537, cs_4539)) * op_4540);
it_4546 = Lit(ref _sh[35], _ln[35], e_4537, ctm_4544, InvokeC(ctm_4544, "inverse", ref _mc4554[375]), GetLen(all_4414));
if ((fa_4545 >= 0.35)) {
PushC(all_4414, ref _mc4554[376], it_4546);
}
olg_4547 = ((!(Truthy(cl_4541)) ? V.True : V.False) is var _t4568 && !Truthy(_t4568) ? _t4568 : InvokeC(e_4537, "closest", ref _mc4554[377], ((V)("[data-ol]"))));
if (Truthy((olg_4547 is var _t4569 && !Truthy(_t4569) ? _t4569 : ((fa_4545 >= 0.6) ? V.True : V.False)))) {
PushC(each_4420, ref _mc4554[380], Lit(ref _sh[36], _ln[36], e_4537, (Call(rgbP_88, V.Undef, InvokeC(olg_4547, "getAttribute", ref _mc4554[378], ((V)("data-olc")))) is var _t4570 && Truthy(_t4570) ? _t4570 : Call(rgbOf_89, V.Undef, e_4537)), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(ctm_4544, "a", ref _ic4550[2047])) * ToNum(GetC(ctm_4544, "d", ref _ic4550[2048]))) - (ToNum(GetC(ctm_4544, "b", ref _ic4550[2049])) * ToNum(GetC(ctm_4544, "c", ref _ic4550[2050])))))) / ToNum(RSE_4421)))) is var _t4571 && Truthy(_t4571) ? _t4571 : ((V)(1D))), (true ? V.True : V.False), (((V)(ToNum(InvokeC(olg_4547, "getAttribute", ref _mc4554[379], ((V)("data-ol")))))) is var _t4572 && Truthy(_t4572) ? _t4572 : ((V)(1D)))));
return default;
}
ss_4548 = (((((!(Truthy(cl_4541)) && (fa_4545 >= 0.6)) ? V.True : V.False) is var _t4573 && !Truthy(_t4573) ? _t4573 : GetC(cs_4539, "stroke", ref _ic4550[2051])) is var _t4574 && !Truthy(_t4574) ? _t4574 : (!SEqS(GetC(cs_4539, "stroke", ref _ic4550[2052]), "none") ? V.True : V.False)) is var _t4575 && !Truthy(_t4575) ? _t4575 : (SEq(GetC(cs_4539, "stroke", ref _ic4550[2053]), GetC(cs_4539, "fill", ref _ic4550[2054])) ? V.True : V.False));
if (Truthy(ss_4548)) {
SetC(it_4546, "ss", ((V)(1D)), ref _ic4550[2055]);
}
if (Truthy(((cl_4541 is var _t4576 && Truthy(_t4576) ? _t4576 : ((fa_4545 < 0.6) ? V.True : V.False)) is var _t4579 && Truthy(_t4579) ? _t4579 : ((GetC(cs_4539, "stroke", ref _ic4550[2056]) is var _t4577 && !Truthy(_t4577) ? _t4577 : (!SEqS(GetC(cs_4539, "stroke", ref _ic4550[2057]), "none") ? V.True : V.False)) is var _t4578 && !Truthy(_t4578) ? _t4578 : (!(Truthy(ss_4548)) ? V.True : V.False))))) {
return default;
}
r_4549 = InvokeC(e_4537, "getBoundingClientRect", ref _mc4554[381]);
if (((ToNum(GetC(r_4549, "width", ref _ic4550[2058])) * ToNum(GetC(r_4549, "height", ref _ic4550[2059]))) < (RA_4419 * 0.004))) {
return default;
}
PushC(info_4413, ref _mc4554[382], it_4546);
return default;
}, 1, "", true));
@out_4427 = Arr();
R0_4428 = InvokeC(root_4411, "getCTM", ref _mc4435[384]);
rs_4429 = (((V)(System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(R0_4428, "a", ref _ic4433[2060])) * ToNum(GetC(R0_4428, "d", ref _ic4433[2061]))) - (ToNum(GetC(R0_4428, "b", ref _ic4433[2062])) * ToNum(GetC(R0_4428, "c", ref _ic4433[2063])))))))) is var _t4580 && Truthy(_t4580) ? _t4580 : ((V)(1D)));
InvokeC(info_4413, "forEach", ref _mc4435[398], Fn((V _arrowThis4589, int _argc4581, V it_4587, V i_4588, V _a4585, V _a4586, V[] _rest4582) => {
MC[] _mc4598 = _mc;
IC[] _ic4597 = _ic;
V len_4590 = default;
V bb_4591 = default;
double N_4592 = 0;
double cov_4593 = 0;
V under_4594 = default;
V bx_4595 = default;
V by_4596 = default;
len_4590 = ((V)(0D));
bb_4591 = V.Null;
try {
len_4590 = InvokeC(GetC(it_4587, "e", ref _ic4597[2064]), "getTotalLength", ref _mc4598[385]);
bb_4591 = InvokeC(GetC(it_4587, "e", ref _ic4597[2065]), "getBBox", ref _mc4598[386]);
} catch (System.Exception _ex4599) {
V x_4600 = default;
x_4600 = Caught(_ex4599);

}
if ((!(Truthy(len_4590)) || !(Truthy(bb_4591)))) {
return default;
}
N_4592 = 28D;
cov_4593 = 0D;
under_4594 = InvokeC(all_4414, "slice", ref _mc4598[387], ((V)(0D)), GetC(it_4587, "idx", ref _ic4597[2066]));
bx_4595 = Add(GetC(bb_4591, "x", ref _ic4597[2067]), ((V)((ToNum(GetC(bb_4591, "width", ref _ic4597[2068])) / 2D))));
by_4596 = Add(GetC(bb_4591, "y", ref _ic4597[2069]), ((V)((ToNum(GetC(bb_4591, "height", ref _ic4597[2070])) / 2D))));
{
double j_4601 = 0;
j_4601 = 0D;
while (true) {
if (!((j_4601 < N_4592))) break;
V p0_4603 = default;
double vx_4604 = 0;
double vy_4605 = 0;
V vl_4606 = default;
double nd_4607 = 0;
V sp_4608 = default;
p0_4603 = InvokeC(GetC(it_4587, "e", ref _ic4597[2071]), "getPointAtLength", ref _mc4598[388], ((V)(((ToNum(len_4590) * (j_4601 + 0.5)) / N_4592))));
vx_4604 = (ToNum(bx_4595) - ToNum(GetC(p0_4603, "x", ref _ic4597[2072])));
vy_4605 = (ToNum(by_4596) - ToNum(GetC(p0_4603, "y", ref _ic4597[2073])));
vl_4606 = (((V)(Hypot(vx_4604, vy_4605))) is var _t4609 && Truthy(_t4609) ? _t4609 : ((V)(1D)));
nd_4607 = Min(1.2, (ToNum(vl_4606) * 0.5));
sp_4608 = InvokeC(New(GV("DOMPoint", ref _ic4597[2077]), Add(GetC(p0_4603, "x", ref _ic4597[2075]), ((V)(((vx_4604 / ToNum(vl_4606)) * nd_4607)))), Add(GetC(p0_4603, "y", ref _ic4597[2076]), ((V)(((vy_4605 / ToNum(vl_4606)) * nd_4607))))), "matrixTransform", ref _mc4598[389], GetC(it_4587, "ctm", ref _ic4597[2074]));
{
double k_4610 = 0;
k_4610 = 0D;
while (true) {
if (!(Lt(((V)(k_4610)), GetLen(under_4594)))) break;
V lp_4612 = default;
if (Truthy(((GetC(it_4587, "ss", ref _ic4597[2078]) is var _t4613 && !Truthy(_t4613) ? _t4613 : GetC(GetIdx(under_4594, k_4610), "ss", ref _ic4597[2079])) is var _t4614 && !Truthy(_t4614) ? _t4614 : (SEq(GetC(GetC(GetIdx(under_4594, k_4610), "e", ref _ic4597[2080]), "parentNode", ref _ic4597[2081]), GetC(GetC(it_4587, "e", ref _ic4597[2082]), "parentNode", ref _ic4597[2083])) ? V.True : V.False)))) {
goto _cont4611;
}
lp_4612 = InvokeC(sp_4608, "matrixTransform", ref _mc4598[390], GetC(GetIdx(under_4594, k_4610), "inv", ref _ic4597[2084]));
if (Truthy(InvokeC(GetC(GetIdx(under_4594, k_4610), "e", ref _ic4597[2088]), "isPointInFill", ref _mc4598[391], Call(sqSvgPt_99, V.Undef, GetC(GetIdx(under_4594, k_4610), "e", ref _ic4597[2085]), GetC(lp_4612, "x", ref _ic4597[2086]), GetC(lp_4612, "y", ref _ic4597[2087]))))) {
cov_4593++;
break;
}
_cont4611: ;
k_4610++;
}
}
j_4601++;
}
}
if (Truthy(GetC(it_4587, "ss", ref _ic4597[2089]))) {
if (Truthy(((((cov_4593 / N_4592) < 0.88) ? V.True : V.False) is var _t4615 && Truthy(_t4615) ? _t4615 : InvokeC(roleOf_4423, "get", ref _mc4598[392], GetC(it_4587, "e", ref _ic4597[2090]))))) {
PushC(tubes_4416, ref _mc4598[393], GetC(it_4587, "e", ref _ic4597[2091]));
InvokeC(filledT_4417, "add", ref _mc4598[394], GetC(it_4587, "e", ref _ic4597[2092]));
}
return default;
}
if (Truthy(((((cov_4593 / N_4592) < 0.88) ? V.True : V.False) is var _t4616 && Truthy(_t4616) ? _t4616 : InvokeC(roleOf_4423, "get", ref _mc4598[395], GetC(it_4587, "e", ref _ic4597[2093]))))) {
PushC(@out_4427, ref _mc4598[397], Lit(ref _sh[37], _ln[37], GetC(it_4587, "e", ref _ic4597[2094]), Call(rgbOf_89, V.Undef, GetC(it_4587, "e", ref _ic4597[2095])), (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(GetC(it_4587, "ctm", ref _ic4597[2096]), "a", ref _ic4597[2097])) * ToNum(GetC(GetC(it_4587, "ctm", ref _ic4597[2098]), "d", ref _ic4597[2099]))) - (ToNum(GetC(GetC(it_4587, "ctm", ref _ic4597[2100]), "b", ref _ic4597[2101])) * ToNum(GetC(GetC(it_4587, "ctm", ref _ic4597[2102]), "c", ref _ic4597[2103])))))) / ToNum(rs_4429)))) is var _t4617 && Truthy(_t4617) ? _t4617 : ((V)(1D))), (((cov_4593 / N_4592) >= 0.88) ? V.True : V.False), InvokeC(footOf_4424, "get", ref _mc4598[396], GetC(it_4587, "e", ref _ic4597[2104]))));
}
return default;
}, 2, "", true));
grp_4430 = New(GV("Map", ref _ic4433[2105]));
InvokeC(@out_4427, "forEach", ref _mc4435[406], Fn((V _arrowThis4625, int _argc4618, V o_4624, V _a4621, V _a4622, V _a4623, V[] _rest4619) => {
MC[] _mc4629 = _mc;
IC[] _ic4627 = _ic;
V k_4626 = default;
k_4626 = ((V)(JsStrBuf.Begin().V(((GetC(GetC(o_4624, "e", ref _ic4627[2106]), "parentNode", ref _ic4627[2107]) is var _t4628 && !Truthy(_t4628) ? _t4628 : GetC(GetC(GetC(o_4624, "e", ref _ic4627[2108]), "parentNode", ref _ic4627[2109]), "__olk", ref _ic4627[2110])) is var _t4630 && Truthy(_t4630) ? _t4630 : SetC(GetC(GetC(o_4624, "e", ref _ic4627[2112]), "parentNode", ref _ic4627[2113]), "__olk", InvokeC(GV("Math", ref _ic4627[2111]), "random", ref _mc4629[399]), ref _ic4627[2114]))).S(":").V(InvokeC(InvokeC(GetC(o_4624, "col", ref _ic4627[2115]), "map", ref _mc4629[400], Fn((V _arrowThis4638, int _argc4631, V v_4637, V _a4634, V _a4635, V _a4636, V[] _rest4632) => {
return ((V)(Round((ToNum(v_4637) / 22D))));
}, 1, "", true)), "join", ref _mc4629[401], ((V)(",")))).End()));
PushC((InvokeC(grp_4430, "get", ref _mc4629[402], k_4626) is var _t4639 && Truthy(_t4639) ? _t4639 : InvokeC(InvokeC(grp_4430, "set", ref _mc4629[403], k_4626, Arr()), "get", ref _mc4629[404], k_4626)), ref _mc4629[405], o_4624);
return default;
}, 1, "", true));
ci_4431 = 0D;
InvokeC(grp_4430, "forEach", ref _mc4435[408], Fn((V _arrowThis4647, int _argc4640, V list_4646, V _a4643, V _a4644, V _a4645, V[] _rest4641) => {
MC[] _mc4657 = _mc;
if (GeN(GetLen(list_4646), 5D)) {
ci_4431++;
InvokeC(list_4646, "forEach", ref _mc4657[407], Fn((V _arrowThis4655, int _argc4648, V o_4654, V _a4651, V _a4652, V _a4653, V[] _rest4649) => {
IC[] _ic4656 = _ic;
SetC(o_4654, "cl", ((V)(ci_4431)), ref _ic4656[2116]);
return default;
}, 1, "", true));
}
return default;
}, 1, "", true));
InvokeC(each_4420, "forEach", ref _mc4435[410], Fn((V _arrowThis4665, int _argc4658, V o_4664, V _a4661, V _a4662, V _a4663, V[] _rest4659) => {
MC[] _mc4666 = _mc;
return PushC(@out_4427, ref _mc4666[409], o_4664);
}, 1, "", true));
tb_4432 = InvokeC(tubes_4416, "map", ref _mc4435[413], Fn((V _arrowThis4674, int _argc4667, V e_4673, V _a4670, V _a4671, V _a4672, V[] _rest4668) => {
MC[] _mc4679 = _mc;
IC[] _ic4678 = _ic;
V cs_4675 = default;
V c_4676 = default;
V fl_4677 = default;
cs_4675 = Call(GV("getComputedStyle", ref _ic4678[2117]), V.Undef, e_4673);
c_4676 = InvokeC(e_4673, "getCTM", ref _mc4679[411]);
fl_4677 = InvokeC(filledT_4417, "has", ref _mc4679[412], e_4673);
return Lit(ref _sh[38], _ln[38], e_4673, fl_4677, (((V)(ParseFloat(GetC(cs_4675, "strokeWidth", ref _ic4678[2118])))) is var _t4680 && Truthy(_t4680) ? _t4680 : ((V)((Truthy(fl_4677) ? 0D : 1D)))), (GetC(cs_4675, "strokeLinecap", ref _ic4678[2119]) is var _t4681 && Truthy(_t4681) ? _t4681 : ((V)("round"))), (GetC(cs_4675, "strokeLinejoin", ref _ic4678[2120]) is var _t4682 && Truthy(_t4682) ? _t4682 : ((V)("round"))), (Truthy(fl_4677) ? Call(rgbOf_89, V.Undef, e_4673) : (Call(rgbP_88, V.Undef, GetC(cs_4675, "stroke", ref _ic4678[2121])) is var _t4683 && Truthy(_t4683) ? _t4683 : Arr(((V)(180D)), ((V)(120D)), ((V)(80D))))), (Truthy(c_4676) ? (((V)((System.Math.Sqrt(System.Math.Abs(((ToNum(GetC(c_4676, "a", ref _ic4678[2122])) * ToNum(GetC(c_4676, "d", ref _ic4678[2123]))) - (ToNum(GetC(c_4676, "b", ref _ic4678[2124])) * ToNum(GetC(c_4676, "c", ref _ic4678[2125])))))) / ToNum(rs_4429)))) is var _t4684 && Truthy(_t4684) ? _t4684 : ((V)(1D))) : ((V)(1D))));
return default;
}, 1, "", true));
return Lit(ref _sh[39], _ln[39], @out_4427, late_4415, tb_4432);
return default;
}, 1, "outlineEls", false);
outline_102 = Fn((V _self4685, int _argc4686, V I_4692, V _a4689, V _a4690, V _a4691, V[] _rest4687) => {
MC[] _mc4738 = _mc;
IC[] _ic4696 = _ic;
V L_4693 = default;
V lw_4694 = default;
V stk_4695 = default;
if (_self4685.IsNullish) _self4685 = GlobalV;
if (Truthy((GetC(I_4692, "generic", ref _ic4696[2126]) is var _t4697 && !Truthy(_t4697) ? _t4697 : (!(Truthy(GetC(I_4692, "ready", ref _ic4696[2127]))) ? V.True : V.False)))) {
return default;
}
if ((!(Truthy(GetC(I_4692, "olEls", ref _ic4696[2128]))) && !(Truthy((GetC(I_4692, "curL", ref _ic4696[2129]) is var _t4698 && !Truthy(_t4698) ? _t4698 : GetC(GetC(I_4692, "curL", ref _ic4696[2130]), "line", ref _ic4696[2131])))))) {
SetC(I_4692, "olDirty", ((V)(0D)), ref _ic4696[2132]);
return default;
}
if (!(Truthy(GetC(I_4692, "olEls", ref _ic4696[2133])))) {
V r_4699 = default;
r_4699 = Call(outlineEls_100, V.Undef, I_4692);
if (!(Truthy(r_4699))) {
return default;
}
SetC(I_4692, "olEls", GetC(r_4699, "out", ref _ic4696[2134]), ref _ic4696[2135]);
SetC(I_4692, "olLate", GetC(r_4699, "late", ref _ic4696[2136]), ref _ic4696[2137]);
SetC(I_4692, "olTubes", GetC(r_4699, "tubes", ref _ic4696[2138]), ref _ic4696[2139]);
SetC(I_4692, "olN", ((V)(0D)), ref _ic4696[2140]);
}
L_4693 = GetC(I_4692, "curL", ref _ic4696[2141]);
lw_4694 = ((L_4693 is var _t4700 && !Truthy(_t4700) ? _t4700 : GetC(L_4693, "line", ref _ic4696[2142])) is var _t4701 && Truthy(_t4701) ? _t4701 : ((V)(0D)));
SetC(I_4692, "olDirty", ((V)(0D)), ref _ic4696[2143]);
if (!(Truthy(GetC(I_4692, "generic", ref _ic4696[2144])))) {
Call(faceLines_98, V.Undef, I_4692, L_4693);
}
InvokeC(GetC(I_4692, "olEls", ref _ic4696[2190]), "forEach", ref _mc4738[443], Fn((V _arrowThis4709, int _argc4702, V o_4708, V _a4705, V _a4706, V _a4707, V[] _rest4703) => {
MC[] _mc4714 = _mc;
IC[] _ic4711 = _ic;
V e_4710 = default;
e_4710 = GetC(o_4708, "e", ref _ic4711[2145]);
if (Truthy(GetC(o_4708, "cl", ref _ic4711[2146]))) {
V g_4712 = default;
g_4712 = GetK((GetC(I_4692, "olCl", ref _ic4711[2147]) is var _t4713 && Truthy(_t4713) ? _t4713 : SetC(I_4692, "olCl", NewObj(0).V, ref _ic4711[2148])), GetC(o_4708, "cl", ref _ic4711[2149]));
if (!(Truthy(g_4712))) {
g_4712 = SetK(GetC(I_4692, "olCl", ref _ic4711[2151]), GetC(o_4708, "cl", ref _ic4711[2152]), InvokeC(GV("document", ref _ic4711[2150]), "createElementNS", ref _mc4714[414], SVGNS_101, ((V)("g"))));
InvokeC(g_4712, "setAttribute", ref _mc4714[415], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4712, "setAttribute", ref _mc4714[416], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4710, "before", ref _mc4714[417], g_4712);
}
if (!(Truthy(GetC(o_4708, "use", ref _ic4711[2153])))) {
if (!(Truthy(GetC(e_4710, "id", ref _ic4711[2154])))) {
SetC(e_4710, "id", ((V)(JsStrBuf.Begin().S("olc").V((GetC(I_4692, "u", ref _ic4711[2155]) is var _t4715 && Truthy(_t4715) ? _t4715 : ((V)("")))).S("_").V(InvokeC(InvokeC(InvokeC(GV("Math", ref _ic4711[2156]), "random", ref _mc4714[418]), "toString", ref _mc4714[419], ((V)(36D))), "slice", ref _mc4714[420], ((V)(2D)), ((V)(8D)))).End())), ref _ic4711[2157]);
}
SetC(o_4708, "use", InvokeC(GV("document", ref _ic4711[2158]), "createElementNS", ref _mc4714[421], SVGNS_101, ((V)("use"))), ref _ic4711[2159]);
InvokeC(GetC(o_4708, "use", ref _ic4711[2161]), "setAttribute", ref _mc4714[422], ((V)("href")), ((V)(JsStrBuf.Begin().S("#").V(GetC(e_4710, "id", ref _ic4711[2160])).End())));
InvokeC(g_4712, "appendChild", ref _mc4714[423], GetC(o_4708, "use", ref _ic4711[2162]));
}
SetC(GetC(g_4712, "style", ref _ic4711[2163]), "display", ((V)((Truthy(lw_4694) ? "" : "none"))), ref _ic4711[2164]);
if (Truthy(lw_4694)) {
InvokeC(g_4712, "setAttribute", ref _mc4714[424], ((V)("stroke")), (GetC(L_4693, "lineC", ref _ic4711[2165]) is var _t4716 && Truthy(_t4716) ? _t4716 : Call(lineOf_92, V.Undef, GetC(o_4708, "col", ref _ic4711[2166]))));
InvokeC(g_4712, "setAttribute", ref _mc4714[425], ((V)("stroke-width")), ((V)(H408(((ToNum(lw_4694) * 2D) / ToNum(GetC(o_4708, "sc", ref _ic4711[2167])))))));
InvokeC(g_4712, "setAttribute", ref _mc4714[426], ((V)("stroke-linejoin")), ((V)("round")));
}
return default;
}
if (Truthy(GetC(o_4708, "ft", ref _ic4711[2168]))) {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4714[428], Fn((V _arrowThis4724, int _argc4717, V a_4723, V _a4720, V _a4721, V _a4722, V[] _rest4718) => {
MC[] _mc4725 = _mc;
return InvokeC(e_4710, "removeAttribute", ref _mc4725[427], a_4723);
}, 1, "", true));
if (!(Truthy(GetC(o_4708, "fo", ref _ic4711[2169])))) {
SetC(o_4708, "fo", InvokeC(GV("document", ref _ic4711[2170]), "createElementNS", ref _mc4714[429], SVGNS_101, ((V)("path"))), ref _ic4711[2171]);
InvokeC(GetC(o_4708, "fo", ref _ic4711[2172]), "setAttribute", ref _mc4714[430], ((V)("fill")), ((V)("none")));
InvokeC(GetC(o_4708, "fo", ref _ic4711[2173]), "setAttribute", ref _mc4714[431], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(GetC(o_4708, "fo", ref _ic4711[2174]), "setAttribute", ref _mc4714[432], ((V)("data-lt")), ((V)(1D)));
InvokeC(GetC(o_4708, "fo", ref _ic4711[2175]), "setAttribute", ref _mc4714[433], ((V)("pointer-events")), ((V)("none")));
InvokeC(e_4710, "before", ref _mc4714[434], GetC(o_4708, "fo", ref _ic4711[2176]));
}
SetC(GetC(GetC(o_4708, "fo", ref _ic4711[2177]), "style", ref _ic4711[2178]), "display", ((V)((Truthy(lw_4694) ? "" : "none"))), ref _ic4711[2179]);
SetC(o_4708, "fd", V.Null, ref _ic4711[2180]);
if (Truthy(lw_4694)) {
InvokeC(GetC(o_4708, "fo", ref _ic4711[2183]), "setAttribute", ref _mc4714[435], ((V)("stroke")), (GetC(L_4693, "lineC", ref _ic4711[2181]) is var _t4726 && Truthy(_t4726) ? _t4726 : Call(lineOf_92, V.Undef, GetC(o_4708, "col", ref _ic4711[2182]))));
InvokeC(GetC(o_4708, "fo", ref _ic4711[2185]), "setAttribute", ref _mc4714[436], ((V)("stroke-width")), ((V)(H408(((ToNum(lw_4694) * 2D) / ToNum(GetC(o_4708, "sc", ref _ic4711[2184])))))));
}
return default;
}
if (Truthy(lw_4694)) {
InvokeC(e_4710, "setAttribute", ref _mc4714[437], ((V)("stroke")), (GetC(L_4693, "lineC", ref _ic4711[2186]) is var _t4727 && Truthy(_t4727) ? _t4727 : Call(lineOf_92, V.Undef, GetC(o_4708, "col", ref _ic4711[2187]))));
InvokeC(e_4710, "setAttribute", ref _mc4714[438], ((V)("stroke-width")), ((V)(H408((((ToNum(lw_4694) * 2D) * ToNum((GetC(o_4708, "k", ref _ic4711[2188]) is var _t4728 && Truthy(_t4728) ? _t4728 : ((V)(1D))))) / ToNum(GetC(o_4708, "sc", ref _ic4711[2189])))))));
InvokeC(e_4710, "setAttribute", ref _mc4714[439], ((V)("stroke-linejoin")), ((V)("round")));
InvokeC(e_4710, "setAttribute", ref _mc4714[440], ((V)("paint-order")), ((V)("stroke")));
} else {
InvokeC(Arr(((V)("stroke")), ((V)("stroke-width")), ((V)("stroke-linejoin")), ((V)("paint-order"))), "forEach", ref _mc4714[442], Fn((V _arrowThis4736, int _argc4729, V a_4735, V _a4732, V _a4733, V _a4734, V[] _rest4730) => {
MC[] _mc4737 = _mc;
return InvokeC(e_4710, "removeAttribute", ref _mc4737[441], a_4735);
}, 1, "", true));
}
return default;
}, 1, "", true));
if (Truthy(((!(Truthy(GetC(I_4692, "generic", ref _ic4696[2191]))) ? V.True : V.False) is var _t4739 && !Truthy(_t4739) ? _t4739 : GetC(I_4692, "E", ref _ic4696[2192])))) {
InvokeC((GetC(GetC(I_4692, "E", ref _ic4696[2194]), "ears", ref _ic4696[2195]) is var _t4760 && Truthy(_t4760) ? _t4760 : Arr()), "forEach", ref _mc4738[449], Fn((V _arrowThis4747, int _argc4740, V x_4746, V _a4743, V _a4744, V _a4745, V[] _rest4741) => {
MC[] _mc4759 = _mc;
IC[] _ic4757 = _ic;
return InvokeC((GetC(x_4746, "mk", ref _ic4757[2193]) is var _t4758 && Truthy(_t4758) ? _t4758 : Arr()), "forEach", ref _mc4759[448], Fn((V _arrowThis4755, int _argc4748, V m_4754, V _a4751, V _a4752, V _a4753, V[] _rest4749) => {
MC[] _mc4756 = _mc;
if (Truthy(lw_4694)) {
InvokeC(m_4754, "setAttribute", ref _mc4756[444], ((V)("stroke")), ((V)("#000")));
InvokeC(m_4754, "setAttribute", ref _mc4756[445], ((V)("stroke-width")), ((V)(H408((ToNum(lw_4694) * 2D)))));
InvokeC(m_4754, "setAttribute", ref _mc4756[446], ((V)("stroke-linejoin")), ((V)("round")));
} else {
InvokeC(m_4754, "removeAttribute", ref _mc4756[447], ((V)("stroke")));
}
return default;
}, 1, "", true));
}, 1, "", true));
}
stk_4695 = (GetC(I_4692, "olStk", ref _ic4696[2196]) is var _t4761 && Truthy(_t4761) ? _t4761 : SetC(I_4692, "olStk", New(GV("Map", ref _ic4696[2197])), ref _ic4696[2198]));
InvokeC((GetC(I_4692, "olTubes", ref _ic4696[2216]) is var _t4775 && Truthy(_t4775) ? _t4775 : Arr()), "forEach", ref _mc4738[463], Fn((V _arrowThis4769, int _argc4762, V t_4768, V _a4765, V _a4766, V _a4767, V[] _rest4763) => {
MC[] _mc4773 = _mc;
IC[] _ic4772 = _ic;
V par_4770 = default;
V S_4771 = default;
if (!(Truthy(GetC(t_4768, "fl", ref _ic4772[2199])))) {
return default;
}
par_4770 = GetC(GetC(t_4768, "e", ref _ic4772[2200]), "parentNode", ref _ic4772[2201]);
if (!(Truthy(par_4770))) {
return default;
}
S_4771 = InvokeC(stk_4695, "get", ref _mc4773[450], par_4770);
if (!(Truthy(S_4771))) {
V g_4774 = default;
g_4774 = GetC(par_4770, "__olTube", ref _ic4772[2202]);
if ((!(Truthy(g_4774)) || !SEq(GetC(g_4774, "parentNode", ref _ic4772[2203]), par_4770))) {
g_4774 = SetC(par_4770, "__olTube", InvokeC(GV("document", ref _ic4772[2204]), "createElementNS", ref _mc4773[451], SVGNS_101, ((V)("g"))), ref _ic4772[2205]);
InvokeC(g_4774, "setAttribute", ref _mc4773[452], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4774, "setAttribute", ref _mc4773[453], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4774, "setAttribute", ref _mc4773[454], ((V)("fill")), ((V)("none")));
InvokeC(par_4770, "insertBefore", ref _mc4773[455], g_4774, GetC(par_4770, "firstChild", ref _ic4772[2206]));
}
S_4771 = Lit(ref _sh[40], _ln[40], par_4770, Arr(), InvokeC(GV("document", ref _ic4772[2207]), "createElementNS", ref _mc4773[456], SVGNS_101, ((V)("path"))));
InvokeC(GetC(S_4771, "p", ref _ic4772[2208]), "setAttribute", ref _mc4773[457], ((V)("stroke-linecap")), ((V)("round")));
InvokeC(GetC(S_4771, "p", ref _ic4772[2209]), "setAttribute", ref _mc4773[458], ((V)("stroke-linejoin")), ((V)("round")));
SetC(GetC(GetC(S_4771, "p", ref _ic4772[2210]), "style", ref _ic4772[2211]), "display", ((V)("none")), ref _ic4772[2212]);
InvokeC(g_4774, "appendChild", ref _mc4773[459], GetC(S_4771, "p", ref _ic4772[2213]));
InvokeC(stk_4695, "set", ref _mc4773[460], par_4770, S_4771);
}
if (LtN(InvokeC(GetC(S_4771, "ts", ref _ic4772[2214]), "indexOf", ref _mc4773[461], t_4768), 0D)) {
PushC(GetC(S_4771, "ts", ref _ic4772[2215]), ref _mc4773[462], t_4768);
}
return default;
}, 1, "", true));
InvokeC(stk_4695, "forEach", ref _mc4738[465], Fn((V _arrowThis4783, int _argc4776, V S_4782, V _a4779, V _a4780, V _a4781, V[] _rest4777) => {
MC[] _mc4787 = _mc;
IC[] _ic4784 = _ic;
InvokeC(GetC(S_4782, "p", ref _ic4784[2220]), "setAttribute", ref _mc4787[464], ((V)("stroke")), ((L_4693 is var _t4785 && !Truthy(_t4785) ? _t4785 : GetC(L_4693, "lineC", ref _ic4784[2217])) is var _t4786 && Truthy(_t4786) ? _t4786 : Call(lineOf_92, V.Undef, GetC(GetI(GetC(S_4782, "ts", ref _ic4784[2218]), 0), "col", ref _ic4784[2219]))));
SetC(S_4782, "d", SetC(S_4782, "w", SetC(S_4782, "o", SetC(S_4782, "tr", V.Undef, ref _ic4784[2221]), ref _ic4784[2222]), ref _ic4784[2223]), ref _ic4784[2224]);
if (!(Truthy(lw_4694))) {
SetC(GetC(GetC(S_4782, "p", ref _ic4784[2225]), "style", ref _ic4784[2226]), "display", ((V)("none")), ref _ic4784[2227]);
}
return default;
}, 1, "", true));
InvokeC((GetC(I_4692, "olTubes", ref _ic4696[2258]) is var _t4803 && Truthy(_t4803) ? _t4803 : Arr()), "forEach", ref _mc4738[476], Fn((V _arrowThis4795, int _argc4788, V t_4794, V _a4791, V _a4792, V _a4793, V[] _rest4789) => {
MC[] _mc4800 = _mc;
IC[] _ic4797 = _ic;
V par_4796 = default;
par_4796 = GetC(GetC(t_4794, "e", ref _ic4797[2228]), "parentNode", ref _ic4797[2229]);
if (Truthy(((!(Truthy(par_4796)) ? V.True : V.False) is var _t4798 && Truthy(_t4798) ? _t4798 : GetC(t_4794, "fl", ref _ic4797[2230])))) {
return default;
}
if (!(Truthy(GetC(t_4794, "p", ref _ic4797[2231])))) {
V g_4799 = default;
g_4799 = GetC(par_4796, "__olTube", ref _ic4797[2232]);
if ((!(Truthy(g_4799)) || !SEq(GetC(g_4799, "parentNode", ref _ic4797[2233]), par_4796))) {
g_4799 = SetC(par_4796, "__olTube", InvokeC(GV("document", ref _ic4797[2234]), "createElementNS", ref _mc4800[466], SVGNS_101, ((V)("g"))), ref _ic4797[2235]);
InvokeC(g_4799, "setAttribute", ref _mc4800[467], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4799, "setAttribute", ref _mc4800[468], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4799, "setAttribute", ref _mc4800[469], ((V)("fill")), ((V)("none")));
InvokeC(par_4796, "insertBefore", ref _mc4800[470], g_4799, GetC(par_4796, "firstChild", ref _ic4797[2236]));
}
SetC(t_4794, "p", InvokeC(GV("document", ref _ic4797[2237]), "createElementNS", ref _mc4800[471], SVGNS_101, ((V)("path"))), ref _ic4797[2238]);
InvokeC(GetC(t_4794, "p", ref _ic4797[2240]), "setAttribute", ref _mc4800[472], ((V)("stroke-linecap")), GetC(t_4794, "cap", ref _ic4797[2239]));
InvokeC(GetC(t_4794, "p", ref _ic4797[2242]), "setAttribute", ref _mc4800[473], ((V)("stroke-linejoin")), GetC(t_4794, "join", ref _ic4797[2241]));
SetC(GetC(GetC(t_4794, "p", ref _ic4797[2243]), "style", ref _ic4797[2244]), "display", ((V)("none")), ref _ic4797[2245]);
InvokeC(g_4799, "appendChild", ref _mc4800[474], GetC(t_4794, "p", ref _ic4797[2246]));
SetC(t_4794, "d", SetC(t_4794, "w", SetC(t_4794, "o", SetC(t_4794, "tr", V.Null, ref _ic4797[2247]), ref _ic4797[2248]), ref _ic4797[2249]), ref _ic4797[2250]);
}
InvokeC(GetC(t_4794, "p", ref _ic4797[2253]), "setAttribute", ref _mc4800[475], ((V)("stroke")), ((L_4693 is var _t4801 && !Truthy(_t4801) ? _t4801 : GetC(L_4693, "lineC", ref _ic4797[2251])) is var _t4802 && Truthy(_t4802) ? _t4802 : Call(lineOf_92, V.Undef, GetC(t_4794, "col", ref _ic4797[2252]))));
SetC(t_4794, "w", V.Null, ref _ic4797[2254]);
if (!(Truthy(lw_4694))) {
SetC(GetC(GetC(t_4794, "p", ref _ic4797[2255]), "style", ref _ic4797[2256]), "display", ((V)("none")), ref _ic4797[2257]);
}
return default;
}, 1, "", true));
return default;
}, 1, "outline", false);
outlineTick_103 = Fn((V _self4804, int _argc4805, V I_4811, V _a4808, V _a4809, V _a4810, V[] _rest4806) => {
MC[] _mc4839 = _mc;
IC[] _ic4814 = _ic;
V L_4812 = default;
V lw_4813 = default;
if (_self4804.IsNullish) _self4804 = GlobalV;
L_4812 = GetC(I_4811, "curL", ref _ic4814[2259]);
lw_4813 = ((L_4812 is var _t4815 && !Truthy(_t4815) ? _t4815 : GetC(L_4812, "line", ref _ic4814[2260])) is var _t4816 && Truthy(_t4816) ? _t4816 : ((V)(0D)));
if ((!(Truthy(lw_4813)) || !(Truthy(GetC(I_4811, "olEls", ref _ic4814[2261]))))) {
return default;
}
if (!(Truthy(GetC(I_4811, "generic", ref _ic4814[2262])))) {
V pb_4817 = default;
pb_4817 = GetC(GetC(I_4811, "pg", ref _ic4814[2263]), "body", ref _ic4814[2264]);
InvokeC(GetC(I_4811, "olEls", ref _ic4814[2306]), "forEach", ref _mc4839[491], Fn((V _arrowThis4825, int _argc4818, V o_4824, V _a4821, V _a4822, V _a4823, V[] _rest4819) => {
MC[] _mc4832 = _mc;
IC[] _ic4830 = _ic;
V e_4826 = default;
V pf_4827 = default;
V vis_4828 = default;
V d_4829 = default;
if (!(Truthy(GetC(o_4824, "fo", ref _ic4830[2265])))) {
return default;
}
e_4826 = GetC(o_4824, "e", ref _ic4830[2266]);
pf_4827 = GetK(GetC(I_4811, "pg", ref _ic4830[2267]), GetC(o_4824, "ft", ref _ic4830[2268]));
vis_4828 = ((GetC(e_4826, "isConnected", ref _ic4830[2269]) is var _t4831 && !Truthy(_t4831) ? _t4831 : (!SEqS(GetC(GetC(e_4826, "style", ref _ic4830[2270]), "display", ref _ic4830[2271]), "none") ? V.True : V.False)) is var _t4833 && !Truthy(_t4833) ? _t4833 : (!SEqS(InvokeC(e_4826, "getAttribute", ref _mc4832[477], ((V)("opacity"))), "0") ? V.True : V.False));
if (!(Truthy(vis_4828))) {
if (!SEqS(GetC(GetC(GetC(o_4824, "fo", ref _ic4830[2272]), "style", ref _ic4830[2273]), "display", ref _ic4830[2274]), "none")) {
SetC(GetC(GetC(o_4824, "fo", ref _ic4830[2275]), "style", ref _ic4830[2276]), "display", ((V)("none")), ref _ic4830[2277]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(o_4824, "fo", ref _ic4830[2278]), "style", ref _ic4830[2279]), "display", ref _ic4830[2280]), "none")) {
SetC(GetC(GetC(o_4824, "fo", ref _ic4830[2281]), "style", ref _ic4830[2282]), "display", ((V)("")), ref _ic4830[2283]);
}
if (Truthy(((pb_4817 is var _t4834 && !Truthy(_t4834) ? _t4834 : pf_4827) is var _t4835 && !Truthy(_t4835) ? _t4835 : ((V)(((double)(ToInt32(ToNum(InvokeC(pb_4817, "compareDocumentPosition", ref _mc4832[478], pf_4827))) & ToInt32(4D)))))))) {
V g_4836 = default;
V po_4837 = default;
g_4836 = GetC(I_4811, "olFootG", ref _ic4830[2284]);
if ((!(Truthy(g_4836)) || !SEq(GetC(g_4836, "parentNode", ref _ic4830[2285]), pb_4817))) {
g_4836 = SetC(I_4811, "olFootG", InvokeC(GV("document", ref _ic4830[2286]), "createElementNS", ref _mc4832[479], SVGNS_101, ((V)("g"))), ref _ic4830[2287]);
InvokeC(g_4836, "setAttribute", ref _mc4832[480], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4836, "setAttribute", ref _mc4832[481], ((V)("pointer-events")), ((V)("none")));
}
if (!SEq(GetC(pb_4817, "firstChild", ref _ic4830[2288]), g_4836)) {
InvokeC(pb_4817, "insertBefore", ref _mc4832[482], g_4836, GetC(pb_4817, "firstChild", ref _ic4830[2289]));
}
if (!SEq(GetC(GetC(o_4824, "fo", ref _ic4830[2290]), "parentNode", ref _ic4830[2291]), g_4836)) {
InvokeC(g_4836, "appendChild", ref _mc4832[483], GetC(o_4824, "fo", ref _ic4830[2292]));
}
po_4837 = InvokeC(pf_4827, "getAttribute", ref _mc4832[484], ((V)("opacity")));
if (!SEq(GetC(o_4824, "po", ref _ic4830[2293]), po_4837)) {
SetC(o_4824, "po", po_4837, ref _ic4830[2294]);
if (po_4837.IsNullish) {
InvokeC(GetC(o_4824, "fo", ref _ic4830[2295]), "removeAttribute", ref _mc4832[485], ((V)("opacity")));
} else {
InvokeC(GetC(o_4824, "fo", ref _ic4830[2296]), "setAttribute", ref _mc4832[486], ((V)("opacity")), po_4837);
}
}
} else {
if (!SEq(GetC(GetC(o_4824, "fo", ref _ic4830[2297]), "nextSibling", ref _ic4830[2298]), e_4826)) {
InvokeC(e_4826, "before", ref _mc4832[487], GetC(o_4824, "fo", ref _ic4830[2299]));
}
if (!GetC(o_4824, "po", ref _ic4830[2300]).IsNullish) {
SetC(o_4824, "po", V.Null, ref _ic4830[2301]);
InvokeC(GetC(o_4824, "fo", ref _ic4830[2302]), "removeAttribute", ref _mc4832[488], ((V)("opacity")));
}
}
d_4829 = (InvokeC(e_4826, "getAttribute", ref _mc4832[489], ((V)("d"))) is var _t4838 && Truthy(_t4838) ? _t4838 : ((V)("")));
if (!SEq(GetC(o_4824, "fd", ref _ic4830[2303]), d_4829)) {
SetC(o_4824, "fd", d_4829, ref _ic4830[2304]);
InvokeC(GetC(o_4824, "fo", ref _ic4830[2305]), "setAttribute", ref _mc4832[490], ((V)("d")), d_4829);
}
return default;
}, 1, "", true));
}
if (Truthy(GetC(I_4811, "olStk", ref _ic4814[2307]))) {
InvokeC(GetC(I_4811, "olStk", ref _ic4814[2350]), "forEach", ref _mc4839[504], Fn((V _arrowThis4847, int _argc4840, V S_4846, V _a4843, V _a4844, V _a4845, V[] _rest4841) => {
MC[] _mc4862 = _mc;
IC[] _ic4855 = _ic;
JsStrBuf d_4848 = null;
V w_4849 = default;
V o_4850 = default;
V tr_4851 = default;
double f_4852 = 0;
V g_4853 = default;
d_4848 = JsStrBuf.Local("");
w_4849 = ((V)(0D));
o_4850 = V.Null;
tr_4851 = V.Null;
f_4852 = 1D;
{
foreach (V _k4854 in new JsIter(GetC(S_4846, "ts", ref _ic4855[2308]))) {
V t_4856 = default;
t_4856 = _k4854;
V e_4857 = default;
V op_4858 = default;
V dd_4859 = default;
V swA_4860 = default;
V sw_4861 = default;
e_4857 = GetC(t_4856, "e", ref _ic4855[2309]);
if (((!(Truthy(GetC(e_4857, "isConnected", ref _ic4855[2310]))) || !SEq(GetC(e_4857, "parentNode", ref _ic4855[2311]), GetC(S_4846, "par", ref _ic4855[2312]))) || SEqS(GetC(GetC(e_4857, "style", ref _ic4855[2313]), "display", ref _ic4855[2314]), "none"))) {
continue;
}
op_4858 = InvokeC(e_4857, "getAttribute", ref _mc4862[492], ((V)("opacity")));
dd_4859 = (InvokeC(e_4857, "getAttribute", ref _mc4862[493], ((V)("data-old"))) is var _t4863 && Truthy(_t4863) ? _t4863 : InvokeC(e_4857, "getAttribute", ref _mc4862[494], ((V)("d"))));
if ((SEqS(op_4858, "0") || !(Truthy(dd_4859)))) {
continue;
}
d_4848.V(dd_4859).S(" ");
swA_4860 = InvokeC(e_4857, "getAttribute", ref _mc4862[495], ((V)("stroke-width")));
sw_4861 = Add((!swA_4860.IsNullish ? ((V)(ParseFloat(swA_4860))) : GetC(t_4856, "sw0", ref _ic4855[2315])), ((V)(((2D * ToNum(lw_4813)) / ToNum(GetC(t_4856, "sc", ref _ic4855[2316]))))));
if (Gt(sw_4861, w_4849)) {
w_4849 = sw_4861;
}
if (NumTruthy(f_4852)) {
f_4852 = 0D;
o_4850 = op_4858;
tr_4851 = InvokeC(e_4857, "getAttribute", ref _mc4862[496], ((V)("transform")));
}
}
}
if (!(((d_4848.Str).Length != 0))) {
if (!SEqS(GetC(GetC(GetC(S_4846, "p", ref _ic4855[2317]), "style", ref _ic4855[2318]), "display", ref _ic4855[2319]), "none")) {
SetC(GetC(GetC(S_4846, "p", ref _ic4855[2320]), "style", ref _ic4855[2321]), "display", ((V)("none")), ref _ic4855[2322]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(S_4846, "p", ref _ic4855[2323]), "style", ref _ic4855[2324]), "display", ref _ic4855[2325]), "none")) {
SetC(GetC(GetC(S_4846, "p", ref _ic4855[2326]), "style", ref _ic4855[2327]), "display", ((V)("")), ref _ic4855[2328]);
}
g_4853 = GetC(GetC(S_4846, "p", ref _ic4855[2329]), "parentNode", ref _ic4855[2330]);
if (Truthy((g_4853 is var _t4864 && !Truthy(_t4864) ? _t4864 : (!SEq(GetC(GetC(S_4846, "par", ref _ic4855[2331]), "firstChild", ref _ic4855[2332]), g_4853) ? V.True : V.False)))) {
InvokeC(GetC(S_4846, "par", ref _ic4855[2335]), "insertBefore", ref _mc4862[497], g_4853, GetC(GetC(S_4846, "par", ref _ic4855[2333]), "firstChild", ref _ic4855[2334]));
}
if (!SEqS(GetC(S_4846, "d", ref _ic4855[2336]), d_4848.Str)) {
SetC(S_4846, "d", ((V)(d_4848.Str)), ref _ic4855[2337]);
InvokeC(GetC(S_4846, "p", ref _ic4855[2338]), "setAttribute", ref _mc4862[498], ((V)("d")), ((V)(d_4848.Str)));
}
w_4849 = ((V)(H408(ToNum(w_4849))));
if (!SEq(GetC(S_4846, "w", ref _ic4855[2339]), w_4849)) {
SetC(S_4846, "w", w_4849, ref _ic4855[2340]);
InvokeC(GetC(S_4846, "p", ref _ic4855[2341]), "setAttribute", ref _mc4862[499], ((V)("stroke-width")), w_4849);
}
if (!SEq(GetC(S_4846, "o", ref _ic4855[2342]), o_4850)) {
SetC(S_4846, "o", o_4850, ref _ic4855[2343]);
if (o_4850.IsNullish) {
InvokeC(GetC(S_4846, "p", ref _ic4855[2344]), "removeAttribute", ref _mc4862[500], ((V)("opacity")));
} else {
InvokeC(GetC(S_4846, "p", ref _ic4855[2345]), "setAttribute", ref _mc4862[501], ((V)("opacity")), o_4850);
}
}
if (!SEq(GetC(S_4846, "tr", ref _ic4855[2346]), tr_4851)) {
SetC(S_4846, "tr", tr_4851, ref _ic4855[2347]);
if (tr_4851.IsNullish) {
InvokeC(GetC(S_4846, "p", ref _ic4855[2348]), "removeAttribute", ref _mc4862[502], ((V)("transform")));
} else {
InvokeC(GetC(S_4846, "p", ref _ic4855[2349]), "setAttribute", ref _mc4862[503], ((V)("transform")), tr_4851);
}
}
return default;
}, 1, "", true));
}
InvokeC((GetC(I_4811, "olTubes", ref _ic4814[2409]) is var _t4889 && Truthy(_t4889) ? _t4889 : Arr()), "forEach", ref _mc4839[525], Fn((V _arrowThis4872, int _argc4865, V t_4871, V _a4868, V _a4869, V _a4870, V[] _rest4866) => {
MC[] _mc4882 = _mc;
IC[] _ic4881 = _ic;
V e_4873 = default;
V swA_4874 = default;
V sw_4875 = default;
V op_4876 = default;
V par_4877 = default;
V d_4878 = default;
double w_4879 = 0;
V tr_4880 = default;
if (!(Truthy(GetC(t_4871, "p", ref _ic4881[2351])))) {
return default;
}
e_4873 = GetC(t_4871, "e", ref _ic4881[2352]);
swA_4874 = InvokeC(e_4873, "getAttribute", ref _mc4882[505], ((V)("stroke-width")));
sw_4875 = (!swA_4874.IsNullish ? ((V)(ParseFloat(swA_4874))) : GetC(t_4871, "sw0", ref _ic4881[2353]));
op_4876 = InvokeC(e_4873, "getAttribute", ref _mc4882[506], ((V)("opacity")));
if ((((SEqS(GetC(GetC(e_4873, "style", ref _ic4881[2354]), "display", ref _ic4881[2355]), "none") || SEqS(op_4876, "0")) || !(Truthy((GetC(t_4871, "fl", ref _ic4881[2356]) is var _t4883 && Truthy(_t4883) ? _t4883 : (GeN(sw_4875, 3D) ? V.True : V.False))))) || !(Truthy(GetC(e_4873, "isConnected", ref _ic4881[2357]))))) {
if (!SEqS(GetC(GetC(GetC(t_4871, "p", ref _ic4881[2358]), "style", ref _ic4881[2359]), "display", ref _ic4881[2360]), "none")) {
SetC(GetC(GetC(t_4871, "p", ref _ic4881[2361]), "style", ref _ic4881[2362]), "display", ((V)("none")), ref _ic4881[2363]);
}
return default;
}
par_4877 = GetC(e_4873, "parentNode", ref _ic4881[2364]);
if (Truthy((GetC(GetC(t_4871, "p", ref _ic4881[2365]), "parentNode", ref _ic4881[2366]) is var _t4884 && !Truthy(_t4884) ? _t4884 : (!SEq(GetC(GetC(GetC(t_4871, "p", ref _ic4881[2367]), "parentNode", ref _ic4881[2368]), "parentNode", ref _ic4881[2369]), par_4877) ? V.True : V.False)))) {
V g_4885 = default;
g_4885 = GetC(par_4877, "__olTube", ref _ic4881[2370]);
if ((!(Truthy(g_4885)) || !SEq(GetC(g_4885, "parentNode", ref _ic4881[2371]), par_4877))) {
g_4885 = SetC(par_4877, "__olTube", InvokeC(GV("document", ref _ic4881[2372]), "createElementNS", ref _mc4882[507], SVGNS_101, ((V)("g"))), ref _ic4881[2373]);
InvokeC(g_4885, "setAttribute", ref _mc4882[508], ((V)("data-lt")), ((V)(1D)));
InvokeC(g_4885, "setAttribute", ref _mc4882[509], ((V)("pointer-events")), ((V)("none")));
InvokeC(g_4885, "setAttribute", ref _mc4882[510], ((V)("fill")), ((V)("none")));
InvokeC(par_4877, "insertBefore", ref _mc4882[511], g_4885, GetC(par_4877, "firstChild", ref _ic4881[2374]));
}
InvokeC(g_4885, "appendChild", ref _mc4882[512], GetC(t_4871, "p", ref _ic4881[2375]));
} else {
if (Truthy(((!SEq(GetC(par_4877, "firstChild", ref _ic4881[2376]), GetC(GetC(t_4871, "p", ref _ic4881[2377]), "parentNode", ref _ic4881[2378])) ? V.True : V.False) is var _t4886 && !Truthy(_t4886) ? _t4886 : GetC(GetC(t_4871, "p", ref _ic4881[2379]), "parentNode", ref _ic4881[2380])))) {
InvokeC(par_4877, "insertBefore", ref _mc4882[513], GetC(GetC(t_4871, "p", ref _ic4881[2381]), "parentNode", ref _ic4881[2382]), GetC(par_4877, "firstChild", ref _ic4881[2383]));
}
}
if (SEqS(GetC(GetC(GetC(t_4871, "p", ref _ic4881[2384]), "style", ref _ic4881[2385]), "display", ref _ic4881[2386]), "none")) {
SetC(GetC(GetC(t_4871, "p", ref _ic4881[2387]), "style", ref _ic4881[2388]), "display", ((V)("")), ref _ic4881[2389]);
}
if (!SEq(GetC(t_4871, "op", ref _ic4881[2390]), op_4876)) {
SetC(t_4871, "op", op_4876, ref _ic4881[2391]);
if (op_4876.IsNullish) {
InvokeC(GetC(t_4871, "p", ref _ic4881[2392]), "removeAttribute", ref _mc4882[514], ((V)("opacity")));
} else {
InvokeC(GetC(t_4871, "p", ref _ic4881[2393]), "setAttribute", ref _mc4882[515], ((V)("opacity")), op_4876);
}
}
d_4878 = ((InvokeC(e_4873, "getAttribute", ref _mc4882[516], ((V)("data-old"))) is var _t4887 && Truthy(_t4887) ? _t4887 : InvokeC(e_4873, "getAttribute", ref _mc4882[517], ((V)("d")))) is var _t4888 && Truthy(_t4888) ? _t4888 : ((V)("")));
if (!SEq(GetC(t_4871, "d", ref _ic4881[2394]), d_4878)) {
SetC(t_4871, "d", d_4878, ref _ic4881[2395]);
InvokeC(GetC(t_4871, "p", ref _ic4881[2396]), "setAttribute", ref _mc4882[518], ((V)("d")), d_4878);
}
w_4879 = H408(ToNum(Add(sw_4875, ((V)(((2D * ToNum(lw_4813)) / ToNum(GetC(t_4871, "sc", ref _ic4881[2397]))))))));
if (!SEqN(GetC(t_4871, "w", ref _ic4881[2398]), w_4879)) {
SetC(t_4871, "w", ((V)(w_4879)), ref _ic4881[2399]);
InvokeC(GetC(t_4871, "p", ref _ic4881[2400]), "setAttribute", ref _mc4882[519], ((V)("stroke-width")), ((V)(w_4879)));
}
if (!SEq(GetC(t_4871, "o", ref _ic4881[2401]), op_4876)) {
SetC(t_4871, "o", op_4876, ref _ic4881[2402]);
if (op_4876.IsNullish) {
InvokeC(GetC(t_4871, "p", ref _ic4881[2403]), "removeAttribute", ref _mc4882[520], ((V)("opacity")));
} else {
InvokeC(GetC(t_4871, "p", ref _ic4881[2404]), "setAttribute", ref _mc4882[521], ((V)("opacity")), op_4876);
}
}
tr_4880 = InvokeC(e_4873, "getAttribute", ref _mc4882[522], ((V)("transform")));
if (!SEq(GetC(t_4871, "tr", ref _ic4881[2405]), tr_4880)) {
SetC(t_4871, "tr", tr_4880, ref _ic4881[2406]);
if (tr_4880.IsNullish) {
InvokeC(GetC(t_4871, "p", ref _ic4881[2407]), "removeAttribute", ref _mc4882[523], ((V)("transform")));
} else {
InvokeC(GetC(t_4871, "p", ref _ic4881[2408]), "setAttribute", ref _mc4882[524], ((V)("transform")), tr_4880);
}
}
return default;
}, 1, "", true));
if (Truthy(((GetC(I_4811, "olLate", ref _ic4814[2410]) is var _t4890 && !Truthy(_t4890) ? _t4890 : GetLen(GetC(I_4811, "olLate", ref _ic4814[2411]))) is var _t4891 && !Truthy(_t4891) ? _t4891 : (((IncM(I_4811, "olN", 1D, true) % 20D) == 0D) ? V.True : V.False)))) {
V root_4892 = default;
V seen_4893 = default;
root_4892 = (GetC(I_4811, "root", ref _ic4814[2412]) is var _t4894 && Truthy(_t4894) ? _t4894 : GetC(I_4811, "art", ref _ic4814[2413]));
seen_4893 = InvokeC(GetC(I_4811, "olLate", ref _ic4814[2420]), "some", ref _mc4839[526], Fn((V _arrowThis4902, int _argc4895, V e_4901, V _a4898, V _a4899, V _a4900, V[] _rest4896) => {
IC[] _ic4905 = _ic;
V a_4903 = default;
double op_4904 = 0;
if (!(Truthy(GetC(e_4901, "isConnected", ref _ic4905[2414])))) {
return (false ? V.True : V.False);
}
a_4903 = e_4901;
op_4904 = 1D;
while (Truthy(((a_4903 is var _t4906 && !Truthy(_t4906) ? _t4906 : (!SEq(a_4903, root_4892) ? V.True : V.False)) is var _t4907 && !Truthy(_t4907) ? _t4907 : (SEqN(GetC(a_4903, "nodeType", ref _ic4905[2415]), 1D) ? V.True : V.False)))) {
V s2_4908 = default;
s2_4908 = Call(GV("getComputedStyle", ref _ic4905[2416]), V.Undef, a_4903);
if (SEqS(GetC(s2_4908, "display", ref _ic4905[2417]), "none")) {
return (false ? V.True : V.False);
}
op_4904 = (op_4904 * ToNum(GetC(s2_4908, "opacity", ref _ic4905[2418])));
a_4903 = GetC(a_4903, "parentNode", ref _ic4905[2419]);
}
return ((op_4904 >= 0.6) ? V.True : V.False);
return default;
}, 1, "", true));
if (Truthy(seen_4893)) {
V r_4909 = default;
r_4909 = Call(outlineEls_100, V.Undef, I_4811);
if (Truthy(r_4909)) {
V have_4910 = default;
V tb_4911 = default;
have_4910 = New(GV("Set", ref _ic4814[2423]), InvokeC(GetC(I_4811, "olEls", ref _ic4814[2422]), "map", ref _mc4839[527], Fn((V _arrowThis4919, int _argc4912, V o_4918, V _a4915, V _a4916, V _a4917, V[] _rest4913) => {
IC[] _ic4920 = _ic;
return GetC(o_4918, "e", ref _ic4920[2421]);
}, 1, "", true)));
tb_4911 = New(GV("Set", ref _ic4814[2426]), InvokeC((GetC(I_4811, "olTubes", ref _ic4814[2425]) is var _t4930 && Truthy(_t4930) ? _t4930 : Arr()), "map", ref _mc4839[528], Fn((V _arrowThis4928, int _argc4921, V t_4927, V _a4924, V _a4925, V _a4926, V[] _rest4922) => {
IC[] _ic4929 = _ic;
return GetC(t_4927, "e", ref _ic4929[2424]);
}, 1, "", true)));
InvokeC(GetC(r_4909, "out", ref _ic4814[2429]), "forEach", ref _mc4839[531], Fn((V _arrowThis4938, int _argc4931, V o_4937, V _a4934, V _a4935, V _a4936, V[] _rest4932) => {
MC[] _mc4940 = _mc;
IC[] _ic4939 = _ic;
if (!(Truthy(InvokeC(have_4910, "has", ref _mc4940[529], GetC(o_4937, "e", ref _ic4939[2427]))))) {
PushC(GetC(I_4811, "olEls", ref _ic4939[2428]), ref _mc4940[530], o_4937);
}
return default;
}, 1, "", true));
InvokeC(GetC(r_4909, "tubes", ref _ic4814[2432]), "forEach", ref _mc4839[534], Fn((V _arrowThis4948, int _argc4941, V t_4947, V _a4944, V _a4945, V _a4946, V[] _rest4942) => {
MC[] _mc4950 = _mc;
IC[] _ic4949 = _ic;
if (!(Truthy(InvokeC(tb_4911, "has", ref _mc4950[532], GetC(t_4947, "e", ref _ic4949[2430]))))) {
PushC(GetC(I_4811, "olTubes", ref _ic4949[2431]), ref _mc4950[533], t_4947);
}
return default;
}, 1, "", true));
SetC(I_4811, "olLate", InvokeC(GetC(I_4811, "olLate", ref _ic4814[2434]), "filter", ref _mc4839[536], Fn((V _arrowThis4958, int _argc4951, V e_4957, V _a4954, V _a4955, V _a4956, V[] _rest4952) => {
MC[] _mc4960 = _mc;
IC[] _ic4959 = _ic;
return (GeN(InvokeC(GetC(r_4909, "late", ref _ic4959[2433]), "indexOf", ref _mc4960[535], e_4957), 0D) ? V.True : V.False);
}, 1, "", true)), ref _ic4814[2435]);
Call(outline_102, V.Undef, I_4811);
}
}
}
return default;
}, 1, "outlineTick", false);
setLight_104 = Fn((V _self4961, int _argc4962, V I_4968, V L_4969, V _a4966, V _a4967, V[] _rest4963) => {
MC[] _mc4987 = _mc;
IC[] _ic4985 = _ic;
V svg_4970 = default;
V u_4971 = default;
V NS_4972 = default;
V df_4973 = default;
V mkL_4974 = default;
V T_4975 = default;
V tintOn_4976 = default;
V st_4977 = default;
V ac_4978 = default;
V rc_4979 = default;
V sh_4980 = default;
V mix_4981 = default;
V d_4982 = default;
V n_4983 = default;
V oc_4984 = default;
if (_self4961.IsNullish) _self4961 = GlobalV;
svg_4970 = (GetC(I_4968, "root", ref _ic4985[2436]) is var _t4986 && !Truthy(_t4986) ? _t4986 : GetC(GetC(I_4968, "root", ref _ic4985[2437]), "ownerSVGElement", ref _ic4985[2438]));
if (!(Truthy(svg_4970))) {
return default;
}
u_4971 = GetC(I_4968, "u", ref _ic4985[2439]);
NS_4972 = ((V)("http://www.w3.org/2000/svg"));
df_4973 = InvokeC(svg_4970, "querySelector", ref _mc4987[537], ((V)("defs")));
mkL_4974 = Fn((V _arrowThis4997, int _argc4988, V tag_4994, V at_4995, V par_4996, V _a4993, V[] _rest4989) => {
MC[] _mc5000 = _mc;
IC[] _ic4999 = _ic;
V e_4998 = default;
e_4998 = InvokeC(GV("document", ref _ic4999[2440]), "createElementNS", ref _mc5000[538], NS_4972, tag_4994);
InvokeC(Object_keys(at_4995), "forEach", ref _mc5000[540], Fn((V _arrowThis5008, int _argc5001, V k_5007, V _a5004, V _a5005, V _a5006, V[] _rest5002) => {
MC[] _mc5009 = _mc;
return InvokeC(e_4998, "setAttribute", ref _mc5009[539], k_5007, GetK(at_4995, k_5007));
}, 1, "", true));
if (Truthy(par_4996)) {
InvokeC(par_4996, "appendChild", ref _mc5000[541], e_4998);
}
return e_4998;
return default;
}, 3, "", true);
if (!(Truthy(GetC(I_4968, "lt", ref _ic4985[2441])))) {
V R_5010 = default;
V gm_5011 = default;
V tint_5012 = default;
V cast_5013 = default;
V part_5014 = default;
V E0_5015 = default;
V tailOL_5016 = default;
V wg0_5017 = default;
V whOL_5018 = default;
V WHISK_5019 = default;
if (!(Truthy(L_4969))) {
return default;
}
InvokeC(Object_keys(GetC(I_4968, "pg", ref _ic4985[2444])), "forEach", ref _mc4987[542], Fn((V _arrowThis5027, int _argc5020, V k_5026, V _a5023, V _a5024, V _a5025, V[] _rest5021) => {
IC[] _ic5028 = _ic;
SetC(GetK(GetC(I_4968, "pg", ref _ic5028[2442]), k_5026), "id", ((V)(JsStrBuf.Begin().S("pg").V(k_5026).V(u_4971).End())), ref _ic5028[2443]);
return default;
}, 1, "", true));
InvokeC(df_4973, "insertAdjacentHTML", ref _mc4987[545], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"lm").V(u_4971).S("\" maskUnits=\"userSpaceOnUse\" x=\"-12\" y=\"-25\" width=\"124\" height=\"128\" style=\"mask-type:alpha\">").V(InvokeC(InvokeC(Object_keys(GetC(I_4968, "pg", ref _ic4985[2445])), "map", ref _mc4987[543], Fn((V _arrowThis5036, int _argc5029, V k_5035, V _a5032, V _a5033, V _a5034, V[] _rest5030) => {
return ((V)(JsStrBuf.Begin().S("<use href=\"#pg").V(k_5035).V(u_4971).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc4987[544], ((V)("")))).S("</mask>").S("<linearGradient id=\"la").V(u_4971).S("\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" x2=\"0\"><stop offset=\"0\"/><stop offset=\"1\"/></linearGradient>").S("<radialGradient id=\"lhg").V(u_4971).S("\" r=\"0.42\"><stop offset=\"0\"/><stop offset=\"1\"/></radialGradient>").S("<radialGradient id=\"lc").V(u_4971).S("\"><stop offset=\"0\" stop-opacity=\"1\"/><stop offset=\"0.45\" stop-opacity=\"0.75\"/><stop offset=\"1\" stop-opacity=\"0\"/></radialGradient>").End())));
R_5010 = Lit(ref _sh[41], _ln[41], ((V)((-12D))), ((V)((-25D))), ((V)(124D)), ((V)(128D)));
gm_5011 = Call(mkL_4974, V.Undef, ((V)("g")), Lit(ref _sh[42], _ln[42], ((V)(JsStrBuf.Begin().S("url(#lm").V(u_4971).S(")").End())), ((V)(1D))));
SetC(GetC(gm_5011, "style", ref _ic4985[2446]), "mixBlendMode", ((V)("multiply")), ref _ic4985[2447]);
tint_5012 = Call(mkL_4974, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[43], _ln[43], ((V)("#ffffff"))), R_5010), gm_5011);
Call(mkL_4974, V.Undef, ((V)("rect")), Object_assign(Lit(ref _sh[44], _ln[44], ((V)(JsStrBuf.Begin().S("url(#la").V(u_4971).S(")").End()))), R_5010), gm_5011);
cast_5013 = Call(mkL_4974, V.Undef, ((V)("ellipse")), Lit(ref _sh[45], _ln[45], ((V)(JsStrBuf.Begin().S("url(#lc").V(u_4971).S(")").End())), ((V)(1D))));
InvokeC(GetC(GetC(I_4968, "shadow", ref _ic4985[2449]), "parentNode", ref _ic4985[2450]), "insertBefore", ref _mc4987[546], cast_5013, GetC(I_4968, "shadow", ref _ic4985[2448]));
part_5014 = NewObj(0).V;
InvokeC(LPARTS_82, "forEach", ref _mc4987[558], Fn((V _arrowThis5050, int _argc5037, V _a5039, V _a5040, V _a5041, V _a5042, V[] _rest5038) => {
MC[] _mc5057 = _mc;
IC[] _ic5056 = _ic;
V src_5051 = default;
V g_5052 = default;
V tube_5053 = default;
V P_5054 = default;
V mA_5055 = default;
V k_5045 = default;
V size_5047 = default;
V mode_5049 = default;
{ V _t5043 = ListOf(_a5039);
{ V _t5044 = GetIdx(_t5043, 0D);
k_5045 = _t5044; }
{ V _t5046 = GetIdx(_t5043, 1D);
size_5047 = _t5046; }
{ V _t5048 = GetIdx(_t5043, 2D);
mode_5049 = _t5048; }
}
src_5051 = Call(lightSrc_95, V.Undef, I_4968, k_5045);
if ((!(Truthy(src_5051)) || !(Truthy(GetK(GetC(I_4968, "pg", ref _ic5056[2451]), k_5045))))) {
return default;
}
g_5052 = Call(mkL_4974, V.Undef, ((V)("g")), Lit(ref _sh[46], _ln[46], ((V)("none")), ((V)(1D))));
tube_5053 = (SEqS(mode_5049, "tube") ? V.True : V.False);
if (Truthy(tube_5053)) {
InvokeC(df_4973, "insertAdjacentHTML", ref _mc5057[547], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"ltc").V(k_5045).V(u_4971).S("\" clipPathUnits=\"userSpaceOnUse\"><path clip-rule=\"evenodd\"/></clipPath>").End())));
} else {
InvokeC(df_4973, "insertAdjacentHTML", ref _mc5057[548], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"lsg").V(k_5045).V(u_4971).S("\" r=\"0.78\"><stop offset=\"0.42\"/><stop offset=\"0.72\"/><stop offset=\"0.9\"/><stop offset=\"1\"/></radialGradient>").End())));
}
P_5054 = Lit(ref _sh[50], _ln[50], k_5045, size_5047, src_5051, g_5052, tube_5053, Arr(), Call(rgbOf_89, V.Undef, src_5051), (Truthy(tube_5053) ? V.Null : InvokeC(df_4973, "querySelector", ref _mc5057[549], ((V)(JsStrBuf.Begin().S("#lsg").V(k_5045).V(u_4971).End())))), Call(mkL_4974, V.Undef, ((V)("path")), (Truthy(tube_5053) ? Lit(ref _sh[47], _ln[47], ((V)(JsStrBuf.Begin().S("url(#ltc").V(k_5045).V(u_4971).S(")").End()))) : Lit(ref _sh[48], _ln[48], ((V)(JsStrBuf.Begin().S("url(#lsg").V(k_5045).V(u_4971).S(")").End())))), g_5052), (Truthy(tube_5053) ? V.Null : Call(mkL_4974, V.Undef, ((V)("path")), Lit(ref _sh[49], _ln[49], ((V)(JsStrBuf.Begin().S("url(#lhg").V(u_4971).S(")").End()))), g_5052)), (Truthy(tube_5053) ? InvokeC(df_4973, "querySelector", ref _mc5057[550], ((V)(JsStrBuf.Begin().S("#ltc").V(k_5045).V(u_4971).S(" path").End()))) : V.Null));
InvokeC((GetK(LOCC_83, k_5045) is var _t5074 && Truthy(_t5074) ? _t5074 : Arr()), "forEach", ref _mc5057[554], Fn((V _arrowThis5069, int _argc5058, V _a5060, V _a5061, V _a5062, V _a5063, V[] _rest5059) => {
MC[] _mc5072 = _mc;
IC[] _ic5073 = _ic;
V os_5070 = default;
V id_5071 = default;
V o_5066 = default;
V w_5068 = default;
{ V _t5064 = ListOf(_a5060);
{ V _t5065 = GetIdx(_t5064, 0D);
o_5066 = _t5065; }
{ V _t5067 = GetIdx(_t5064, 1D);
w_5068 = _t5067; }
}
os_5070 = Call(lightSrc_95, V.Undef, I_4968, o_5066);
if (!(Truthy(os_5070))) {
return default;
}
id_5071 = ((V)(JsStrBuf.Begin().S("lo").V(k_5045).V(o_5066).V(u_4971).End()));
InvokeC(df_4973, "insertAdjacentHTML", ref _mc5072[551], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"").V(id_5071).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
PushC(GetC(P_5054, "occ", ref _ic5073[2452]), ref _mc5072[553], Lit(ref _sh[52], _ln[52], o_5066, w_5068, os_5070, InvokeC(df_4973, "querySelector", ref _mc5072[552], ((V)(JsStrBuf.Begin().S("#").V(id_5071).S(" path").End()))), Call(mkL_4974, V.Undef, ((V)("path")), Lit(ref _sh[51], _ln[51], ((V)(JsStrBuf.Begin().S("url(#").V(id_5071).S(")").End()))), g_5052)));
return default;
}, 1, "", true));
mA_5055 = InvokeC(GetK(GetC(I_4968, "pg", ref _ic5056[2453]), k_5045), "getAttribute", ref _mc5057[555], ((V)("mask")));
if (Truthy(mA_5055)) {
InvokeC(g_5052, "setAttribute", ref _mc5057[556], ((V)("mask")), mA_5055);
}
SetK(part_5014, k_5045, P_5054);
InvokeC(GetK(GetC(I_4968, "pg", ref _ic5056[2454]), k_5045), "after", ref _mc5057[557], g_5052);
return default;
}, 1, "", true));
E0_5015 = (GetC(I_4968, "E", ref _ic4985[2455]) is var _t5075 && Truthy(_t5075) ? _t5075 : NewObj(0).V);
tailOL_5016 = V.Null;
if (Truthy(((GetC(E0_5015, "tail", ref _ic4985[2456]) is var _t5076 && !Truthy(_t5076) ? _t5076 : (!(Truthy(GetC(E0_5015, "tailF", ref _ic4985[2457]))) ? V.True : V.False)) is var _t5077 && !Truthy(_t5077) ? _t5077 : (!(Truthy(GetC(part_5014, "tail", ref _ic4985[2458]))) ? V.True : V.False)))) {
V g_5078 = default;
V mp_5079 = default;
V tc_5080 = default;
InvokeC(df_4973, "insertAdjacentHTML", ref _mc4987[559], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"ltm").V(u_4971).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"none\" stroke=\"#fff\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path fill=\"none\" stroke=\"#000\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></mask>").End())));
g_5078 = Call(mkL_4974, V.Undef, ((V)("g")), Lit(ref _sh[53], _ln[53], ((V)("none")), ((V)(1D))));
mp_5079 = InvokeC(df_4973, "querySelectorAll", ref _mc4987[560], ((V)(JsStrBuf.Begin().S("#ltm").V(u_4971).S(" path").End())));
tc_5080 = Arr(((V)(200D)), ((V)(140D)), ((V)(100D)));
try {
tc_5080 = (Call(rgbP_88, V.Undef, GetC(Call(GV("getComputedStyle", ref _ic4985[2461]), V.Undef, GetC(E0_5015, "tail", ref _ic4985[2460])), "stroke", ref _ic4985[2462])) is var _t5081 && Truthy(_t5081) ? _t5081 : tc_5080);
} catch (System.Exception _ex5082) {
V x_5083 = default;
x_5083 = Caught(_ex5082);

}
SetC(part_5014, "tail", Lit(ref _sh[55], _ln[55], ((V)("tail")), ((V)(16D)), GetC(E0_5015, "tail", ref _ic4985[2463]), g_5078, Arr(), (true ? V.True : V.False), tc_5080, Call(mkL_4974, V.Undef, ((V)("path")), Lit(ref _sh[54], _ln[54], ((V)("none")), ((V)("round")), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#ltm").V(u_4971).S(")").End()))), g_5078), GetI(mp_5079, 0), GetI(mp_5079, 1)), ref _ic4985[2464]);
InvokeC(GetC(GetC(I_4968, "pg", ref _ic4985[2465]), "tail", ref _ic4985[2466]), "after", ref _mc4987[561], g_5078);
}
wg0_5017 = ((GetC(E0_5015, "wh", ref _ic4985[2467]) is var _t5084 && !Truthy(_t5084) ? _t5084 : GetI(GetC(E0_5015, "wh", ref _ic4985[2468]), 0)) is var _t5085 && !Truthy(_t5085) ? _t5085 : GetC(GetI(GetC(E0_5015, "wh", ref _ic4985[2469]), 0), "parentNode", ref _ic4985[2470]));
whOL_5018 = V.Null;
WHISK_5019 = (false ? V.True : V.False);
if (Truthy(((WHISK_5019 is var _t5086 && !Truthy(_t5086) ? _t5086 : wg0_5017) is var _t5088 && !Truthy(_t5088) ? _t5088 : (!SEqS((InvokeC(wg0_5017, "getAttribute", ref _mc4987[562], ((V)("stroke"))) is var _t5087 && Truthy(_t5087) ? _t5087 : ((V)("none"))), "none") ? V.True : V.False)))) {
V g_5089 = default;
g_5089 = Call(mkL_4974, V.Undef, ((V)("g")), Lit(ref _sh[56], _ln[56], ((V)("none")), ((V)("round")), ((V)("round")), ((V)("none")), ((V)(1D))));
InvokeC(wg0_5017, "before", ref _mc4987[563], g_5089);
whOL_5018 = Lit(ref _sh[57], _ln[57], g_5089, wg0_5017, InvokeC(wg0_5017, "getAttribute", ref _mc4987[564], ((V)("stroke"))), (((V)(ToNum(InvokeC(wg0_5017, "getAttribute", ref _mc4987[565], ((V)("stroke-width")))))) is var _t5090 && Truthy(_t5090) ? _t5090 : ((V)(0.9))), InvokeC(GetC(E0_5015, "wh", ref _ic4985[2471]), "map", ref _mc4987[566], Fn((V _arrowThis5097, int _argc5091, V _a5093, V _a5094, V _a5095, V _a5096, V[] _rest5092) => {
return Call(mkL_4974, V.Undef, ((V)("path")), NewObj(0).V, g_5089);
}, 0, "", true)));
}
InvokeC(GetC(I_4968, "root", ref _ic4985[2472]), "appendChild", ref _mc4987[567], gm_5011);
SetC(I_4968, "lt", Lit(ref _sh[58], _ln[58], gm_5011, tint_5012, cast_5013, part_5014, tailOL_5016, whOL_5018, InvokeC(df_4973, "querySelector", ref _mc4987[568], ((V)(JsStrBuf.Begin().S("#la").V(u_4971).End()))), InvokeC(df_4973, "querySelector", ref _mc4987[569], ((V)(JsStrBuf.Begin().S("#lhg").V(u_4971).End())))), ref _ic4985[2473]);
}
T_4975 = GetC(I_4968, "lt", ref _ic4985[2474]);
SetC(T_4975, "L", (L_4969 is var _t5098 && Truthy(_t5098) ? _t5098 : V.Null), ref _ic4985[2475]);
InvokeC(InvokeC(Arr(GetC(T_4975, "cast", ref _ic4985[2480])), "concat", ref _mc4987[571], InvokeC(Object_values(GetC(T_4975, "part", ref _ic4985[2479])), "map", ref _mc4987[570], Fn((V _arrowThis5115, int _argc5108, V P_5114, V _a5111, V _a5112, V _a5113, V[] _rest5109) => {
IC[] _ic5116 = _ic;
return GetC(P_5114, "g", ref _ic5116[2478]);
}, 1, "", true))), "forEach", ref _mc4987[572], Fn((V _arrowThis5106, int _argc5099, V e_5105, V _a5102, V _a5103, V _a5104, V[] _rest5100) => {
IC[] _ic5107 = _ic;
SetC(GetC(e_5105, "style", ref _ic5107[2476]), "display", ((V)((Truthy(L_4969) ? "" : "none"))), ref _ic5107[2477]);
return default;
}, 1, "", true));
InvokeC(GetC(I_4968, "shadow", ref _ic4985[2483]), "setAttribute", ref _mc4987[573], ((V)("fill")), (Truthy((L_4969 is var _t5117 && !Truthy(_t5117) ? _t5117 : GetC(L_4969, "castC", ref _ic4985[2482]))) ? GetC(L_4969, "castC", ref _ic4985[2481]) : ((V)("#6a1b9a"))));
if (!(Truthy(L_4969))) {
SetC(GetC(GetC(T_4975, "gm", ref _ic4985[2484]), "style", ref _ic4985[2485]), "display", ((V)("none")), ref _ic4985[2486]);
if (Truthy(GetC(T_4975, "tailOL", ref _ic4985[2487]))) {
SetC(GetC(GetC(T_4975, "tailOL", ref _ic4985[2488]), "style", ref _ic4985[2489]), "display", ((V)("none")), ref _ic4985[2490]);
}
if (Truthy(GetC(T_4975, "whOL", ref _ic4985[2491]))) {
SetC(GetC(GetC(GetC(T_4975, "whOL", ref _ic4985[2492]), "g", ref _ic4985[2493]), "style", ref _ic4985[2494]), "display", ((V)("none")), ref _ic4985[2495]);
InvokeC(GetC(GetC(T_4975, "whOL", ref _ic4985[2498]), "wg", ref _ic4985[2499]), "setAttribute", ref _mc4987[574], ((V)("stroke")), GetC(GetC(T_4975, "whOL", ref _ic4985[2496]), "c0", ref _ic4985[2497]));
}
return default;
}
tintOn_4976 = ((!(!(Truthy((GetC(L_4969, "tint", ref _ic4985[2500]) is var _t5118 && !Truthy(_t5118) ? _t5118 : (!(Truthy(InvokeC(NewRegExp(RX6, "^#f{6}$", "i"), "test", ref _mc4987[575], GetC(L_4969, "tint", ref _ic4985[2501])))) ? V.True : V.False))))) || GtN((GetC(L_4969, "ao", ref _ic4985[2502]) is var _t5119 && Truthy(_t5119) ? _t5119 : ((V)(0D))), 0D)) ? V.True : V.False);
SetC(GetC(GetC(T_4975, "gm", ref _ic4985[2503]), "style", ref _ic4985[2504]), "display", ((V)((Truthy(tintOn_4976) ? "" : "none"))), ref _ic4985[2505]);
st_4977 = Fn((V _arrowThis5128, int _argc5120, V g_5126, V cols_5127, V _a5124, V _a5125, V[] _rest5121) => {
MC[] _mc5140 = _mc;
IC[] _ic5139 = _ic;
return InvokeC(new ArrBuilder().Spread(GetC(g_5126, "children", ref _ic5139[2506])).V, "forEach", ref _mc5140[578], Fn((V _arrowThis5137, int _argc5129, V s_5135, V i_5136, V _a5133, V _a5134, V[] _rest5130) => {
MC[] _mc5138 = _mc;
InvokeC(s_5135, "setAttribute", ref _mc5138[576], ((V)("stop-color")), GetI(GetK(cols_5127, i_5136), 0));
InvokeC(s_5135, "setAttribute", ref _mc5138[577], ((V)("stop-opacity")), GetI(GetK(cols_5127, i_5136), 1));
return default;
}, 2, "", true));
}, 2, "", true);
ac_4978 = ((GetC(L_4969, "aoC", ref _ic4985[2507]) is var _t5141 && Truthy(_t5141) ? _t5141 : GetC(L_4969, "shC", ref _ic4985[2508])) is var _t5142 && Truthy(_t5142) ? _t5142 : ((V)("#5a2a48")));
rc_4979 = (GetC(L_4969, "rimC", ref _ic4985[2509]) is var _t5143 && Truthy(_t5143) ? _t5143 : ((V)("#fff3d2")));
sh_4980 = (GetC(L_4969, "sh", ref _ic4985[2511]).IsNullish ? ((V)(0.4)) : GetC(L_4969, "sh", ref _ic4985[2510]));
mix_4981 = (GetC(L_4969, "shMix", ref _ic4985[2513]).IsNullish ? ((V)(1D)) : GetC(L_4969, "shMix", ref _ic4985[2512]));
Call(st_4977, V.Undef, GetC(T_4975, "ga", ref _ic4985[2514]), Arr(Arr(ac_4978, ((V)(0D))), Arr(ac_4978, (GetC(L_4969, "ao", ref _ic4985[2515]) is var _t5144 && Truthy(_t5144) ? _t5144 : ((V)(0D))))));
InvokeC(GetC(T_4975, "tint", ref _ic4985[2517]), "setAttribute", ref _mc4987[579], ((V)("fill")), (GetC(L_4969, "tint", ref _ic4985[2516]) is var _t5145 && Truthy(_t5145) ? _t5145 : ((V)("#ffffff"))));
Call(st_4977, V.Undef, GetC(T_4975, "ghi", ref _ic4985[2518]), Arr(Arr(rc_4979, (GetC(L_4969, "rim", ref _ic4985[2519]) is var _t5146 && Truthy(_t5146) ? _t5146 : ((V)(0D)))), Arr(rc_4979, ((V)(0D)))));
InvokeC(new ArrBuilder().Spread(GetC(InvokeC(GetC(GetC(T_4975, "cast", ref _ic4985[2521]), "ownerSVGElement", ref _ic4985[2522]), "querySelector", ref _mc4987[581], ((V)(JsStrBuf.Begin().S("#lc").V(u_4971).End()))), "children", ref _ic4985[2523])).V, "forEach", ref _mc4987[582], Fn((V _arrowThis5154, int _argc5147, V s_5153, V _a5150, V _a5151, V _a5152, V[] _rest5148) => {
MC[] _mc5157 = _mc;
IC[] _ic5155 = _ic;
return InvokeC(s_5153, "setAttribute", ref _mc5157[580], ((V)("stop-color")), (GetC(L_4969, "castC", ref _ic5155[2520]) is var _t5156 && Truthy(_t5156) ? _t5156 : ((V)("#2a1a30"))));
}, 1, "", true));
d_4982 = (GetC(L_4969, "dir", ref _ic4985[2524]) is var _t5158 && Truthy(_t5158) ? _t5158 : Arr(((V)(0.7)), ((V)(0.6))));
n_4983 = (((V)(Hypot(ToNum(GetI(d_4982, 0)), ToNum(GetI(d_4982, 1))))) is var _t5159 && Truthy(_t5159) ? _t5159 : ((V)(1D)));
SetC(T_4975, "dx", ((V)((ToNum(GetI(d_4982, 0)) / ToNum(n_4983)))), ref _ic4985[2525]);
SetC(T_4975, "dy", ((V)((ToNum(GetI(d_4982, 1)) / ToNum(n_4983)))), ref _ic4985[2526]);
InvokeC(GetC(T_4975, "ghi", ref _ic4985[2528]), "setAttribute", ref _mc4987[583], ((V)("cx")), ((V)(H408((0.5 - (0.24 * ToNum(GetC(T_4975, "dx", ref _ic4985[2527]))))))));
InvokeC(GetC(T_4975, "ghi", ref _ic4985[2530]), "setAttribute", ref _mc4987[584], ((V)("cy")), ((V)(H408((0.42 - (0.24 * ToNum(GetC(T_4975, "dy", ref _ic4985[2529]))))))));
InvokeC(Object_values(GetC(T_4975, "part", ref _ic4985[2549])), "forEach", ref _mc4987[591], Fn((V _arrowThis5167, int _argc5160, V P_5166, V _a5163, V _a5164, V _a5165, V[] _rest5161) => {
MC[] _mc5170 = _mc;
IC[] _ic5169 = _ic;
V sc_5168 = default;
SetC(P_5166, "sc", (Truthy(GetC(L_4969, "shC", ref _ic5169[2534])) ? Call(mixHex_94, V.Undef, Call(shadeOf_93, V.Undef, GetC(P_5166, "col", ref _ic5169[2531])), GetC(L_4969, "shC", ref _ic5169[2532]), mix_4981) : Call(shadeOf_93, V.Undef, GetC(P_5166, "col", ref _ic5169[2533]))), ref _ic5169[2535]);
sc_5168 = GetC(P_5166, "sc", ref _ic5169[2536]);
if (Truthy(GetC(P_5166, "gs", ref _ic5169[2537]))) {
Call(st_4977, V.Undef, GetC(P_5166, "gs", ref _ic5169[2538]), Arr(Arr(sc_5168, ((V)(0D))), Arr(sc_5168, ((V)((ToNum(sh_4980) * 0.42)))), Arr(sc_5168, ((V)((ToNum(sh_4980) * 0.85)))), Arr(sc_5168, sh_4980)));
InvokeC(GetC(P_5166, "gs", ref _ic5169[2540]), "setAttribute", ref _mc5170[585], ((V)("cx")), ((V)(H408((0.5 - (0.2 * ToNum(GetC(T_4975, "dx", ref _ic5169[2539]))))))));
InvokeC(GetC(P_5166, "gs", ref _ic5169[2542]), "setAttribute", ref _mc5170[586], ((V)("cy")), ((V)(H408((0.5 - (0.2 * ToNum(GetC(T_4975, "dy", ref _ic5169[2541]))))))));
}
if (Truthy(GetC(P_5166, "tube", ref _ic5169[2543]))) {
InvokeC(GetC(P_5166, "sh", ref _ic5169[2544]), "setAttribute", ref _mc5170[587], ((V)("fill")), sc_5168);
InvokeC(GetC(P_5166, "sh", ref _ic5169[2545]), "setAttribute", ref _mc5170[588], ((V)("opacity")), ((V)(H408((ToNum(sh_4980) * 0.8)))));
}
if (Truthy(GetC(P_5166, "st", ref _ic5169[2546]))) {
InvokeC(GetC(P_5166, "sh", ref _ic5169[2547]), "setAttribute", ref _mc5170[589], ((V)("stroke")), sc_5168);
InvokeC(GetC(P_5166, "sh", ref _ic5169[2548]), "setAttribute", ref _mc5170[590], ((V)("opacity")), ((V)(H408((ToNum(sh_4980) * 0.8)))));
}
return default;
}, 1, "", true));
oc_4984 = (GetC(L_4969, "occ", ref _ic4985[2551]).IsNullish ? sh_4980 : GetC(L_4969, "occ", ref _ic4985[2550]));
InvokeC(Object_values(GetC(T_4975, "part", ref _ic4985[2557])), "forEach", ref _mc4987[595], Fn((V _arrowThis5178, int _argc5171, V P_5177, V _a5174, V _a5175, V _a5176, V[] _rest5172) => {
MC[] _mc5190 = _mc;
IC[] _ic5189 = _ic;
return InvokeC(GetC(P_5177, "occ", ref _ic5189[2556]), "forEach", ref _mc5190[594], Fn((V _arrowThis5186, int _argc5179, V O_5185, V _a5182, V _a5183, V _a5184, V[] _rest5180) => {
MC[] _mc5188 = _mc;
IC[] _ic5187 = _ic;
InvokeC(GetC(O_5185, "e", ref _ic5187[2553]), "setAttribute", ref _mc5188[592], ((V)("fill")), GetC(P_5177, "sc", ref _ic5187[2552]));
InvokeC(GetC(O_5185, "e", ref _ic5187[2555]), "setAttribute", ref _mc5188[593], ((V)("opacity")), ((V)(H408(Min(0.9, ((ToNum(oc_4984) * ToNum(GetC(O_5185, "w", ref _ic5187[2554]))) * 1.3))))));
return default;
}, 1, "", true));
}, 1, "", true));
SetC(T_4975, "lw", (GetC(L_4969, "line", ref _ic4985[2558]) is var _t5191 && Truthy(_t5191) ? _t5191 : ((V)(0D))), ref _ic4985[2559]);
SetC(T_4975, "dirty", ((V)(1D)), ref _ic4985[2560]);
if (Truthy(GetC(T_4975, "whOL", ref _ic4985[2561]))) {
V W_5192 = default;
W_5192 = GetC(T_4975, "whOL", ref _ic4985[2562]);
SetC(GetC(GetC(W_5192, "g", ref _ic4985[2564]), "style", ref _ic4985[2565]), "display", ((V)((Truthy(GetC(T_4975, "lw", ref _ic4985[2563])) ? "" : "none"))), ref _ic4985[2566]);
InvokeC(GetC(W_5192, "wg", ref _ic4985[2570]), "setAttribute", ref _mc4987[596], ((V)("stroke")), (Truthy(GetC(T_4975, "lw", ref _ic4985[2569])) ? Call(mixHex_94, V.Undef, GetC(W_5192, "c0", ref _ic4985[2567]), ((V)("#ffffff")), ((V)(0.5))) : GetC(W_5192, "c0", ref _ic4985[2568])));
InvokeC(GetC(W_5192, "g", ref _ic4985[2576]), "setAttribute", ref _mc4987[597], ((V)("stroke")), (GetC(L_4969, "lineC", ref _ic4985[2571]) is var _t5195 && Truthy(_t5195) ? _t5195 : Call(lineOf_92, V.Undef, Call(rgbOf_89, V.Undef, ((GetC(I_4968, "E", ref _ic4985[2572]) is var _t5193 && !Truthy(_t5193) ? _t5193 : GetC(GetC(I_4968, "E", ref _ic4985[2573]), "skull", ref _ic4985[2574])) is var _t5194 && Truthy(_t5194) ? _t5194 : GetC(I_4968, "root", ref _ic4985[2575]))))));
InvokeC(GetC(W_5192, "g", ref _ic4985[2579]), "setAttribute", ref _mc4987[598], ((V)("stroke-width")), ((V)(H408(ToNum(Add(GetC(W_5192, "w0", ref _ic4985[2577]), ((V)((2D * Min(0.32, (ToNum(GetC(T_4975, "lw", ref _ic4985[2578])) * 0.3)))))))))));
InvokeC(GetC(W_5192, "ps", ref _ic4985[2582]), "forEach", ref _mc4987[599], Fn((V _arrowThis5203, int _argc5196, V q_5202, V _a5199, V _a5200, V _a5201, V[] _rest5197) => {
IC[] _ic5204 = _ic;
SetC(q_5202, "_d", V.Null, ref _ic5204[2580]);
SetC(q_5202, "_o", V.Null, ref _ic5204[2581]);
return default;
}, 1, "", true));
}
return default;
}, 2, "setLight", false);
litTick_105 = Fn((V _self5205, int _argc5206, V I_5212, V P_5213, V G_5214, V sq_5215, V[] _rest5207) => {
MC[] _mc5292 = _mc;
IC[] _ic5225 = _ic;
V T_5217 = default;
V L_5218 = default;
V S_5219 = default;
V cx_5220 = default;
V dx_5221 = default;
V dy_5222 = default;
double len_5223 = 0;
double off_5224 = 0;
V gl_5216 = default;
if (_self5205.IsNullish) _self5205 = GlobalV;
gl_5216 = (_argc5206 > 4 ? _rest5207[0] : V.Undef);
T_5217 = GetC(I_5212, "lt", ref _ic5225[2583]);
L_5218 = (T_5217 is var _t5226 && !Truthy(_t5226) ? _t5226 : GetC(T_5217, "L", ref _ic5225[2584]));
if (!(Truthy(L_5218))) {
return default;
}
S_5219 = Fn((V _arrowThis5236, int _argc5227, V e_5233, V a_5234, V v_5235, V _a5232, V[] _rest5228) => {
MC[] _mc5237 = _mc;
return InvokeC(e_5233, "setAttribute", ref _mc5237[600], a_5234, ((V)(H408(ToNum(v_5235)))));
}, 3, "", true);
cx_5220 = Add(Add(((V)(50D)), GetC(P_5213, "x", ref _ic5225[2585])), ((V)((ToNum(GetC(P_5213, "lean", ref _ic5225[2586])) * 0.1))));
dx_5221 = GetC(T_5217, "dx", ref _ic5225[2587]);
dy_5222 = GetC(T_5217, "dy", ref _ic5225[2588]);
if (!SEqS(GetC(GetC(GetC(T_5217, "gm", ref _ic5225[2589]), "style", ref _ic5225[2590]), "display", ref _ic5225[2591]), "none")) {
Call(S_5219, V.Undef, GetC(T_5217, "ga", ref _ic5225[2592]), ((V)("y1")), ((V)(((ToNum(G_5214) - 19D) - (ToNum(gl_5216) * 0.6)))));
Call(S_5219, V.Undef, GetC(T_5217, "ga", ref _ic5225[2593]), ((V)("y2")), ((V)((ToNum(Add(G_5214, ((V)(1D)))) - (ToNum(gl_5216) * 0.6)))));
}
InvokeC(Object_values(GetC(T_5217, "part", ref _ic5225[2694])), "forEach", ref _mc5292[628], Fn((V _arrowThis5245, int _argc5238, V Q_5244, V _a5241, V _a5242, V _a5243, V[] _rest5239) => {
MC[] _mc5254 = _mc;
IC[] _ic5253 = _ic;
V dd_5246 = default;
V vis_5247 = default;
V O_5248 = default;
V po_5249 = default;
V so_5250 = default;
double op_5251 = 0;
V fr_5252 = default;
dd_5246 = (InvokeC(GetC(Q_5244, "src", ref _ic5253[2594]), "getAttribute", ref _mc5254[601], ((V)("d"))) is var _t5255 && Truthy(_t5255) ? _t5255 : ((V)("")));
vis_5247 = ((dd_5246 is var _t5256 && !Truthy(_t5256) ? _t5256 : (!SEqS(GetC(GetC(GetC(Q_5244, "src", ref _ic5253[2595]), "style", ref _ic5253[2596]), "display", ref _ic5253[2597]), "none") ? V.True : V.False)) is var _t5257 && !Truthy(_t5257) ? _t5257 : (!SEqS(InvokeC(GetC(Q_5244, "src", ref _ic5253[2598]), "getAttribute", ref _mc5254[602], ((V)("opacity"))), "0") ? V.True : V.False));
O_5248 = (Truthy((GetC(Q_5244, "st", ref _ic5253[2600]) is var _t5258 && !Truthy(_t5258) ? _t5258 : GetC(T_5217, "lw", ref _ic5253[2601]))) ? GetC(T_5217, "tailOL", ref _ic5253[2599]) : V.Null);
if (!(Truthy(vis_5247))) {
if (!SEqS(GetC(GetC(GetC(Q_5244, "g", ref _ic5253[2602]), "style", ref _ic5253[2603]), "display", ref _ic5253[2604]), "none")) {
SetC(GetC(GetC(Q_5244, "g", ref _ic5253[2605]), "style", ref _ic5253[2606]), "display", ((V)("none")), ref _ic5253[2607]);
}
if (Truthy(O_5248)) {
SetC(GetC(O_5248, "style", ref _ic5253[2608]), "display", ((V)("none")), ref _ic5253[2609]);
}
return default;
}
if (SEqS(GetC(GetC(GetC(Q_5244, "g", ref _ic5253[2610]), "style", ref _ic5253[2611]), "display", ref _ic5253[2612]), "none")) {
SetC(GetC(GetC(Q_5244, "g", ref _ic5253[2613]), "style", ref _ic5253[2614]), "display", ((V)("")), ref _ic5253[2615]);
}
if (!SEq(GetC(GetC(Q_5244, "g", ref _ic5253[2616]), "previousSibling", ref _ic5253[2617]), GetK(GetC(I_5212, "pg", ref _ic5253[2618]), GetC(Q_5244, "k", ref _ic5253[2619])))) {
InvokeC(GetK(GetC(I_5212, "pg", ref _ic5253[2621]), GetC(Q_5244, "k", ref _ic5253[2622])), "after", ref _mc5254[603], GetC(Q_5244, "g", ref _ic5253[2620]));
}
po_5249 = InvokeC(GetK(GetC(I_5212, "pg", ref _ic5253[2623]), GetC(Q_5244, "k", ref _ic5253[2624])), "getAttribute", ref _mc5254[604], ((V)("opacity")));
so_5250 = InvokeC(GetC(Q_5244, "src", ref _ic5253[2625]), "getAttribute", ref _mc5254[605], ((V)("opacity")));
op_5251 = ((po_5249.IsNullish ? 1D : ToNum(po_5249)) * (so_5250.IsNullish ? 1D : ToNum(so_5250)));
InvokeC(GetC(Q_5244, "g", ref _ic5253[2626]), "setAttribute", ref _mc5254[606], ((V)("opacity")), ((V)(H408(op_5251))));
if (Truthy(GetC(Q_5244, "st", ref _ic5253[2627]))) {
V tw_5259 = default;
V key_5260 = default;
double sw_5261 = 0;
double w_5262 = 0;
if (Truthy(O_5248)) {
if (SEqS(GetC(GetC(O_5248, "style", ref _ic5253[2628]), "display", ref _ic5253[2629]), "none")) {
SetC(GetC(O_5248, "style", ref _ic5253[2630]), "display", ((V)("")), ref _ic5253[2631]);
}
if (!SEq(GetC(O_5248, "nextSibling", ref _ic5253[2632]), GetC(GetC(I_5212, "pg", ref _ic5253[2633]), "tail", ref _ic5253[2634]))) {
InvokeC(GetC(GetC(I_5212, "pg", ref _ic5253[2635]), "tail", ref _ic5253[2636]), "before", ref _mc5254[607], O_5248);
}
InvokeC(O_5248, "setAttribute", ref _mc5254[608], ((V)("opacity")), ((V)(H408(op_5251))));
}
tw_5259 = (((V)(ToNum(InvokeC(GetC(Q_5244, "src", ref _ic5253[2637]), "getAttribute", ref _mc5254[609], ((V)("stroke-width")))))) is var _t5263 && Truthy(_t5263) ? _t5263 : ((V)(7D)));
key_5260 = Add(Add(dd_5246, tw_5259), GetC(T_5217, "lw", ref _ic5253[2638]));
if ((SEq(GetC(Q_5244, "d", ref _ic5253[2639]), key_5260) && !(Truthy(GetC(T_5217, "dirty", ref _ic5253[2640]))))) {
return default;
}
SetC(Q_5244, "d", key_5260, ref _ic5253[2641]);
sw_5261 = H408(ToNum(tw_5259));
w_5262 = (ToNum(tw_5259) * 0.36);
InvokeC(Arr(GetC(Q_5244, "sh", ref _ic5253[2642]), GetC(Q_5244, "mw", ref _ic5253[2643]), GetC(Q_5244, "mb", ref _ic5253[2644])), "forEach", ref _mc5254[612], Fn((V _arrowThis5271, int _argc5264, V e_5270, V _a5267, V _a5268, V _a5269, V[] _rest5265) => {
MC[] _mc5272 = _mc;
InvokeC(e_5270, "setAttribute", ref _mc5272[610], ((V)("d")), dd_5246);
InvokeC(e_5270, "setAttribute", ref _mc5272[611], ((V)("stroke-width")), ((V)(sw_5261)));
return default;
}, 1, "", true));
InvokeC(GetC(Q_5244, "mb", ref _ic5253[2645]), "setAttribute", ref _mc5254[613], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H408(((-ToNum(dx_5221)) * w_5262))).S(" ").N(H408(((-ToNum(dy_5222)) * w_5262))).S(")").End())));
if (Truthy(O_5248)) {
InvokeC(O_5248, "setAttribute", ref _mc5254[615], ((V)("d")), (InvokeC(GetC(Q_5244, "src", ref _ic5253[2646]), "getAttribute", ref _mc5254[614], ((V)("data-old"))) is var _t5273 && Truthy(_t5273) ? _t5273 : dd_5246));
InvokeC(O_5248, "setAttribute", ref _mc5254[616], ((V)("stroke-width")), ((V)(H408(ToNum(Add(tw_5259, ((V)((2D * ToNum(GetC(T_5217, "lw", ref _ic5253[2647])))))))))));
}
return default;
}
if (Truthy(((!SEq(GetC(Q_5244, "d", ref _ic5253[2648]), dd_5246) ? V.True : V.False) is var _t5274 && Truthy(_t5274) ? _t5274 : GetC(T_5217, "dirty", ref _ic5253[2649])))) {
SetC(Q_5244, "d", dd_5246, ref _ic5253[2650]);
InvokeC(GetC(Q_5244, "sh", ref _ic5253[2651]), "setAttribute", ref _mc5254[617], ((V)("d")), dd_5246);
if (Truthy(GetC(Q_5244, "hi", ref _ic5253[2652]))) {
InvokeC(GetC(Q_5244, "hi", ref _ic5253[2653]), "setAttribute", ref _mc5254[618], ((V)("d")), dd_5246);
}
if (Truthy(GetC(Q_5244, "tc", ref _ic5253[2654]))) {
double w_5275 = 0;
w_5275 = (ToNum(GetC(Q_5244, "size", ref _ic5253[2655])) * 0.22);
InvokeC(GetC(Q_5244, "tc", ref _ic5253[2656]), "setAttribute", ref _mc5254[619], ((V)("d")), Add(LRECT_84, dd_5246));
InvokeC(GetC(Q_5244, "tc", ref _ic5253[2657]), "setAttribute", ref _mc5254[620], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H408(((-ToNum(dx_5221)) * w_5275))).S(" ").N(H408(((-ToNum(dy_5222)) * w_5275))).S(")").End())));
}
}
fr_5252 = ((SEqS(GetI(GetC(Q_5244, "k", ref _ic5253[2658]), 0), "f") && !(!(NumTruthy(((double)(ToInt32(ToNum(InvokeC(GetC(GetC(I_5212, "pg", ref _ic5253[2661]), "body", ref _ic5253[2662]), "compareDocumentPosition", ref _mc5254[621], GetK(GetC(I_5212, "pg", ref _ic5253[2659]), GetC(Q_5244, "k", ref _ic5253[2660]))))) & ToInt32(4D))))))) ? V.True : V.False);
InvokeC(GetC(Q_5244, "occ", ref _ic5253[2693]), "forEach", ref _mc5254[627], Fn((V _arrowThis5283, int _argc5276, V O_5282, V _a5279, V _a5280, V _a5281, V[] _rest5277) => {
MC[] _mc5290 = _mc;
IC[] _ic5286 = _ic;
V od_5284 = default;
double k_5285 = 0;
if (SEqS(GetC(O_5282, "o", ref _ic5286[2663]), "body")) {
V dp_5287 = default;
dp_5287 = ((V)((Truthy(fr_5252) ? "none" : "")));
if (!SEq(GetC(GetC(GetC(O_5282, "e", ref _ic5286[2664]), "style", ref _ic5286[2665]), "display", ref _ic5286[2666]), dp_5287)) {
SetC(GetC(GetC(O_5282, "e", ref _ic5286[2667]), "style", ref _ic5286[2668]), "display", dp_5287, ref _ic5286[2669]);
}
} else {
if (Truthy(((SEqS(GetI(GetC(O_5282, "o", ref _ic5286[2670]), 0), "a") ? V.True : V.False) is var _t5288 && !Truthy(_t5288) ? _t5288 : GetK(GetC(I_5212, "pg", ref _ic5286[2671]), GetC(O_5282, "o", ref _ic5286[2672]))))) {
V dp_5289 = default;
dp_5289 = ((V)((NumTruthy(((double)(ToInt32(ToNum(InvokeC(GetK(GetC(I_5212, "pg", ref _ic5286[2675]), GetC(Q_5244, "k", ref _ic5286[2676])), "compareDocumentPosition", ref _mc5290[622], GetK(GetC(I_5212, "pg", ref _ic5286[2673]), GetC(O_5282, "o", ref _ic5286[2674]))))) & ToInt32(4D)))) ? "" : "none")));
if (!SEq(GetC(GetC(GetC(O_5282, "e", ref _ic5286[2677]), "style", ref _ic5286[2678]), "display", ref _ic5286[2679]), dp_5289)) {
SetC(GetC(GetC(O_5282, "e", ref _ic5286[2680]), "style", ref _ic5286[2681]), "display", dp_5289, ref _ic5286[2682]);
}
}
}
od_5284 = (InvokeC(GetC(O_5282, "src", ref _ic5286[2683]), "getAttribute", ref _mc5290[623], ((V)("d"))) is var _t5291 && Truthy(_t5291) ? _t5291 : ((V)("")));
if (((SEq(GetC(O_5282, "d", ref _ic5286[2684]), od_5284) && SEq(GetC(O_5282, "dd", ref _ic5286[2685]), dd_5246)) && !(Truthy(GetC(T_5217, "dirty", ref _ic5286[2686]))))) {
return default;
}
SetC(O_5282, "d", od_5284, ref _ic5286[2687]);
SetC(O_5282, "dd", dd_5246, ref _ic5286[2688]);
InvokeC(GetC(O_5282, "e", ref _ic5286[2689]), "setAttribute", ref _mc5290[624], ((V)("d")), dd_5246);
InvokeC(GetC(O_5282, "c", ref _ic5286[2690]), "setAttribute", ref _mc5290[625], ((V)("d")), od_5284);
k_5285 = (SEqS(GetC(O_5282, "o", ref _ic5286[2691]), "body") ? 1.6 : 1D);
InvokeC(GetC(O_5282, "c", ref _ic5286[2692]), "setAttribute", ref _mc5290[626], ((V)("transform")), ((V)(JsStrBuf.Begin().S("translate(").N(H408(((ToNum(dx_5221) * 2.2) * k_5285))).S(" ").N(H408(((2.6 + (Max(0D, ToNum(dy_5222)) * 1.8)) * k_5285))).S(")").End())));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
SetC(T_5217, "dirty", ((V)(0D)), ref _ic5225[2695]);
if (Truthy((GetC(T_5217, "whOL", ref _ic5225[2696]) is var _t5293 && !Truthy(_t5293) ? _t5293 : GetC(T_5217, "lw", ref _ic5225[2697])))) {
InvokeC(GetC(GetC(I_5212, "E", ref _ic5225[2704]), "wh", ref _ic5225[2705]), "forEach", ref _mc5292[633], Fn((V _arrowThis5302, int _argc5294, V w_5300, V i_5301, V _a5298, V _a5299, V[] _rest5295) => {
MC[] _mc5307 = _mc;
IC[] _ic5306 = _ic;
V q_5303 = default;
V d_5304 = default;
V o_5305 = default;
q_5303 = GetK(GetC(GetC(T_5217, "whOL", ref _ic5306[2698]), "ps", ref _ic5306[2699]), i_5301);
if (!(Truthy(q_5303))) {
return default;
}
d_5304 = (InvokeC(w_5300, "getAttribute", ref _mc5307[629], ((V)("d"))) is var _t5308 && Truthy(_t5308) ? _t5308 : ((V)("")));
o_5305 = InvokeC(w_5300, "getAttribute", ref _mc5307[630], ((V)("opacity")));
if (!SEq(GetC(q_5303, "_d", ref _ic5306[2700]), d_5304)) {
SetC(q_5303, "_d", d_5304, ref _ic5306[2701]);
InvokeC(q_5303, "setAttribute", ref _mc5307[631], ((V)("d")), d_5304);
}
if (!SEq(GetC(q_5303, "_o", ref _ic5306[2702]), o_5305)) {
SetC(q_5303, "_o", o_5305, ref _ic5306[2703]);
if (!o_5305.IsNullish) {
InvokeC(q_5303, "setAttribute", ref _mc5307[632], ((V)("opacity")), ((V)(H408(Min(1D, (ToNum(o_5305) / 0.8))))));
}
}
return default;
}, 2, "", true));
}
if (Truthy(GetC(I_5212, "faceW", ref _ic5225[2706]))) {
InvokeC((GetC(GetC(I_5212, "E", ref _ic5225[2719]), "eyes", ref _ic5225[2720]) is var _t5325 && Truthy(_t5325) ? _t5325 : Arr()), "forEach", ref _mc5292[640], Fn((V _arrowThis5316, int _argc5309, V o_5315, V _a5312, V _a5313, V _a5314, V[] _rest5310) => {
MC[] _mc5322 = _mc;
IC[] _ic5321 = _ic;
V ed_5317 = default;
V sw_5318 = default;
double w_5319 = 0;
V op_5320 = default;
if (!(Truthy(GetC(o_5315, "ring", ref _ic5321[2707])))) {
return default;
}
ed_5317 = (InvokeC(GetC(o_5315, "e", ref _ic5321[2708]), "getAttribute", ref _mc5322[634], ((V)("d"))) is var _t5323 && Truthy(_t5323) ? _t5323 : ((V)("")));
sw_5318 = (((V)(ToNum(InvokeC(GetC(o_5315, "e", ref _ic5321[2709]), "getAttribute", ref _mc5322[635], ((V)("stroke-width")))))) is var _t5324 && Truthy(_t5324) ? _t5324 : ((V)(0D)));
w_5319 = H408(ToNum(Add(sw_5318, ((V)((ToNum(GetC(I_5212, "faceW", ref _ic5321[2710])) * 1.7))))));
op_5320 = InvokeC(GetC(o_5315, "e", ref _ic5321[2711]), "getAttribute", ref _mc5322[636], ((V)("opacity")));
if (!SEq(GetC(o_5315, "ringD", ref _ic5321[2712]), ed_5317)) {
SetC(o_5315, "ringD", ed_5317, ref _ic5321[2713]);
InvokeC(GetC(o_5315, "ring", ref _ic5321[2714]), "setAttribute", ref _mc5322[637], ((V)("d")), ed_5317);
}
if (!SEqN(GetC(o_5315, "ringW", ref _ic5321[2715]), w_5319)) {
SetC(o_5315, "ringW", ((V)(w_5319)), ref _ic5321[2716]);
InvokeC(GetC(o_5315, "ring", ref _ic5321[2717]), "setAttribute", ref _mc5322[638], ((V)("stroke-width")), ((V)(w_5319)));
}
if (!op_5320.IsNullish) {
InvokeC(GetC(o_5315, "ring", ref _ic5321[2718]), "setAttribute", ref _mc5322[639], ((V)("opacity")), op_5320);
}
return default;
}, 1, "", true));
}
len_5223 = (ToNum((GetC(L_5218, "castLen", ref _ic5225[2721]) is var _t5326 && Truthy(_t5326) ? _t5326 : ((V)(16D)))) * (1D - Min(1D, (ToNum(gl_5216) / 60D))));
off_5224 = ((ToNum(dx_5221) * len_5223) * 0.55);
Call(S_5219, V.Undef, GetC(T_5217, "cast", ref _ic5225[2722]), ((V)("cx")), Add(cx_5220, ((V)(off_5224))));
Call(S_5219, V.Undef, GetC(T_5217, "cast", ref _ic5225[2723]), ((V)("cy")), Add(Add(G_5214, ((V)(0.8))), ((V)((System.Math.Abs(ToNum(dy_5222)) * 0.6)))));
Call(S_5219, V.Undef, GetC(T_5217, "cast", ref _ic5225[2724]), ((V)("rx")), ((V)(((27D * (1D + (ToNum(sq_5215) * 0.45))) + (System.Math.Abs(off_5224) * 0.8)))));
Call(S_5219, V.Undef, GetC(T_5217, "cast", ref _ic5225[2725]), ((V)("ry")), ((V)((6.2 * (1D - (ToNum(gl_5216) / 90D))))));
InvokeC(GetC(T_5217, "cast", ref _ic5225[2727]), "setAttribute", ref _mc5292[641], ((V)("opacity")), ((V)(H408((ToNum((GetC(L_5218, "cast", ref _ic5225[2726]) is var _t5327 && Truthy(_t5327) ? _t5327 : ((V)(0D)))) * Max(0D, (1D - (ToNum(gl_5216) / 45D))))))));
return default;
}, 5, "litTick", false);
mount_106 = Fn((V _self5328, int _argc5329, V host_5335, V key_5336, V opts_5337, V _a5334, V[] _rest5330) => {
MC[] _mc5352 = _mc;
IC[] _ic5347 = _ic;
V ak0_5338 = default;
V D_5339 = default;
V u_5340 = default;
V now_5341 = default;
V I_5342 = default;
V wrap_5343 = default;
V svg_5344 = default;
V loc_5345 = default;
V up_5346 = default;
if (_self5328.IsNullish) _self5328 = GlobalV;
ak0_5338 = key_5336;
key_5336 = ((GetC(GV("window", ref _ic5347[2728]), "SQ_ALIAS", ref _ic5347[2729]) is var _t5348 && !Truthy(_t5348) ? _t5348 : GetK(GetC(GV("window", ref _ic5347[2730]), "SQ_ALIAS", ref _ic5347[2731]), key_5336)) is var _t5349 && Truthy(_t5349) ? _t5349 : key_5336);
opts_5337 = (opts_5337 is var _t5350 && Truthy(_t5350) ? _t5350 : NewObj(0).V);
D_5339 = (GetK(DEFS_42, key_5336) is var _t5351 && Truthy(_t5351) ? _t5351 : GetC(DEFS_42, "mittens", ref _ic5347[2732]));
u_5340 = ((V)(JsStrBuf.Begin().S("rv").N(++UID_79).End()));
now_5341 = InvokeC(GV("performance", ref _ic5347[2733]), "now", ref _mc5352[642]);
I_5342 = NewObj(33).Put("D", D_5339).Put("lookM", (!GetC(opts_5337, "look", ref _ic5347[2735]).IsNullish ? ((V)(Max(0D, Min(4D, ((double)(ToInt32(ToNum(GetC(opts_5337, "look", ref _ic5347[2734]))) | ToInt32(0D))))))) : V.Null)).Put("onState", GetC(opts_5337, "onState", ref _ic5347[2736])).Put("cur", Lit(ref _sh[59], _ln[59], ((V)("idle")), now_5341)).Put("prev", V.Null).Put("shots", Arr()).Put("press", (false ? V.True : V.False)).Put("spinOff", ((V)(0D))).Put("ptr", V.Null).Put("gl", Arr(((V)(0D)), ((V)(0D)))).Put("glAt", Add(now_5341, ((V)(1200D)))).Put("blinkT", ((V)((-1000000000D)))).Put("blinkAt", Add(now_5341, ((V)(1500D)))).Put("dbl", (false ? V.True : V.False)).Put("hs", ((V)(0D))).Put("lastSpin", V.Null).Put("queue", Arr()).Put("ctr", NewObj(0).V).Put("ctT", NewObj(0).V).Put("emL", NewObj(0).V).Put("parts", Arr()).Put("fidgets", (!SEq(GetC(opts_5337, "fidgets", ref _ic5347[2737]), (false ? V.True : V.False)) ? V.True : V.False)).Put("ak", ak0_5338).Put("flw", New(Fol_25, ((V)(1D)), ((V)(8D)))).Put("fex", New(Fol_25, ((V)(0D)), ((V)(22D)))).Put("fey", New(Fol_25, ((V)(0D)), ((V)(22D)))).Put("fhx", New(Fol_25, ((V)(0D)), ((V)(6.5)))).Put("fhy", New(Fol_25, ((V)(0D)), ((V)(6.5)))).Put("fp", New(Fol_25, ((V)(0D)), ((V)(14D)))).Put("fs", New(Fol_25, ((V)(0D)), ((V)(18D)), ((V)(0.55)))).Put("fx", New(Fol_25, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fl", New(Fol_25, ((V)(0D)), ((V)(9D)), ((V)(0.6)))).Put("fsp", New(Fol_25, ((V)(0D)), ((V)(7D)), ((V)(0.7)))).V;
wrap_5343 = InvokeC(GV("document", ref _ic5347[2738]), "createElement", ref _mc5352[643], ((V)("div")));
SetC(GetC(wrap_5343, "style", ref _ic5347[2739]), "cssText", ((V)("position:relative;width:100%;height:100%;touch-action:none;cursor:pointer;user-select:none;-webkit-user-select:none;will-change:opacity;")), ref _ic5347[2740]);
SetC(host_5335, "innerHTML", ((V)("")), ref _ic5347[2741]);
InvokeC(host_5335, "appendChild", ref _mc5352[644], wrap_5343);
svg_5344 = Call(mk_40, V.Undef, ((V)("svg")), Lit(ref _sh[60], _ln[60], ((V)("0 0 100 100")), ((V)("100%")), ((V)("100%"))));
SetC(GetC(svg_5344, "style", ref _ic5347[2742]), "cssText", ((V)("position:absolute;inset:0;overflow:visible;pointer-events:none;")), ref _ic5347[2743]);
InvokeC(wrap_5343, "appendChild", ref _mc5352[645], svg_5344);
if (Truthy(((!(Truthy(GetK(DEFS_42, key_5336))) ? V.True : V.False) is var _t5353 && !Truthy(_t5353) ? _t5353 : GetC(GV("window", ref _ic5347[2744]), "RiveGeneric", ref _ic5347[2745])))) {
SetC(I_5342, "generic", (true ? V.True : V.False), ref _ic5347[2746]);
SetC(I_5342, "key", key_5336, ref _ic5347[2747]);
SetC(I_5342, "u", u_5340, ref _ic5347[2748]);
InvokeC(GetC(GV("window", ref _ic5347[2749]), "RiveGeneric", ref _ic5347[2750]), "build", ref _mc5352[646], I_5342, svg_5344, key_5336, Lit(ref _sh[61], _ln[61], mk_40, ellS_27, ellS1_29, ellAx1_38, toD_32, parsePath_26, ellAx_37, smoothD_33, SM_16, clamp_13, lerp_15, r2_14, ((V)(D2R_11)), ((V)(TAU_12)), Fol_25, earSec_39, flat_34, hull_35, closedD_36));
} else {
V g_5354 = default;
V FUR_5355 = default;
V CF_5356 = default;
V pg_5357 = default;
V E_5358 = default;
V face_5359 = default;
V wg_5360 = default;
V t0_5361 = default;
V t1_5362 = default;
V t2_5363 = default;
V t3_5364 = default;
V cub_5365 = default;
SetC(I_5342, "key", key_5336, ref _ic5347[2751]);
g_5354 = GetC(GetC(D_5339, "c", ref _ic5347[2752]), "g", ref _ic5347[2753]);
SetC(Call(mk_40, V.Undef, ((V)("defs")), NewObj(0).V, svg_5344), "innerHTML", ((V)(JsStrBuf.Begin().S("<radialGradient id=\"g").V(u_5340).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(g_5354, 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(g_5354, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(g_5354, 2)).S("\"/></radialGradient>").S((Truthy(GetC(GetC(D_5339, "c", ref _ic5347[2760]), "ge", ref _ic5347[2761])) ? JsStrBuf.Begin().S("<radialGradient id=\"ge").V(u_5340).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(GetC(GetC(D_5339, "c", ref _ic5347[2754]), "ge", ref _ic5347[2755]), 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(GetC(GetC(D_5339, "c", ref _ic5347[2756]), "ge", ref _ic5347[2757]), 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(GetC(GetC(D_5339, "c", ref _ic5347[2758]), "ge", ref _ic5347[2759]), 2)).S("\"/></radialGradient>").End() : "")).S("<radialGradient id=\"ey").V(u_5340).S("\" cx=\"35%\" cy=\"30%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#6b5470\"/><stop offset=\"1\" stop-color=\"#2a1a30\"/></radialGradient>").S("<filter id=\"ft").V(u_5340).S("\" x=\"-15%\" y=\"-15%\" width=\"130%\" height=\"130%\">").V(Call(fabricFx_9, V.Undef)).S("<feComposite in2=\"SourceGraphic\" operator=\"in\"/><feBlend in=\"SourceGraphic\" mode=\"multiply\"/></filter>").S("<clipPath id=\"fc").V(u_5340).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5352[647], Fn((V _arrowThis5373, int _argc5366, V i_5372, V _a5369, V _a5370, V _a5371, V[] _rest5367) => {
return ((V)(JsStrBuf.Begin().S("<clipPath id=\"fk").V(i_5372).V(u_5340).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ek").V(i_5372).V(u_5340).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End()));
}, 1, "", true)), "join", ref _mc5352[648], ((V)("")))).S("<clipPath id=\"ec0").V(u_5340).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath><clipPath id=\"ec1").V(u_5340).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())), ref _ic5347[2762]);
if (Truthy(((SEqS(key_5336, "mittens") ? V.True : V.False) is var _t5374 && !Truthy(_t5374) ? _t5374 : GetC(D_5339, "arms", ref _ic5347[2763])))) {
SetC(I_5342, "hkx", ((V)((System.Math.Abs((50D - ToNum(GetI(GetC(GetI(GetC(D_5339, "arms", ref _ic5347[2764]), 0), "e", ref _ic5347[2765]), 0)))) / 18D))), ref _ic5347[2766]);
}
if (Truthy((((((!SEqS(key_5336, "mittens") && !(Truthy(GetC(D_5339, "mittensFrame", ref _ic5347[2767])))) ? V.True : V.False) is var _t5375 && !Truthy(_t5375) ? _t5375 : GetC(D_5339, "mouth", ref _ic5347[2768])) is var _t5376 && !Truthy(_t5376) ? _t5376 : GetC(D_5339, "eyes", ref _ic5347[2769])) is var _t5377 && !Truthy(_t5377) ? _t5377 : GetC(D_5339, "arms", ref _ic5347[2770])))) {
double pawY_5378 = 0;
V pawX_5379 = default;
V MY_5380 = default;
V CY_5381 = default;
V pl_5382 = default;
double kx_5383 = 0;
double mxk_5384 = 0;
pawY_5378 = (ToNum(Add(GetI(GetC(GetI(GetC(D_5339, "arms", ref _ic5347[2771]), 0), "e", ref _ic5347[2772]), 1), GetI(GetC(GetI(GetC(D_5339, "arms", ref _ic5347[2773]), 1), "e", ref _ic5347[2774]), 1))) / 2D);
pawX_5379 = GetI(GetC(GetI(GetC(D_5339, "arms", ref _ic5347[2775]), 0), "e", ref _ic5347[2776]), 0);
MY_5380 = Arr(((V)(17D)), ((V)(47D)), ((V)(58D)), ((V)(76D)), ((V)(95.5)));
CY_5381 = InvokeC(Arr(GetC(D_5339, "top", ref _ic5347[2777]), GetI(GetI(GetC(D_5339, "eyes", ref _ic5347[2778]), 0), 1), GetI(GetC(D_5339, "mouth", ref _ic5347[2779]), 1), ((V)(pawY_5378)), GetC(D_5339, "G", ref _ic5347[2780])), "map", ref _mc5352[649], Fn((V _arrowThis5394, int _argc5385, V v_5391, V i_5392, V a2_5393, V _a5390, V[] _rest5386) => {
return (Truthy((i_5392 is var _t5395 && !Truthy(_t5395) ? _t5395 : (Le(v_5391, GetIdx(a2_5393, (ToNum(i_5392) - 1D))) ? V.True : V.False))) ? Add(GetIdx(a2_5393, (ToNum(i_5392) - 1D)), ((V)(1D))) : v_5391);
}, 3, "", true));
pl_5382 = Fn((V _arrowThis5405, int _argc5396, V A_5402, V B_5403, V v_5404, V _a5401, V[] _rest5397) => {
{
double i_5406 = 0;
i_5406 = 1D;
while (true) {
if (!(Lt(((V)(i_5406)), GetLen(A_5402)))) break;
if ((Le(v_5404, GetIdx(A_5402, i_5406)) || (i_5406 == (ToNum(GetLen(A_5402)) - 1D)))) {
return Add(GetIdx(B_5403, (i_5406 - 1D)), ((V)((((ToNum(v_5404) - ToNum(GetIdx(A_5402, (i_5406 - 1D)))) * (ToNum(GetIdx(B_5403, i_5406)) - ToNum(GetIdx(B_5403, (i_5406 - 1D))))) / (ToNum(GetIdx(A_5402, i_5406)) - ToNum(GetIdx(A_5402, (i_5406 - 1D))))))));
}
i_5406++;
}
}
return default;
}, 3, "", true);
kx_5383 = Max(0.5, (System.Math.Abs((50D - ToNum(pawX_5379))) / 18D));
mxk_5384 = ((System.Math.Abs((50D - ToNum(GetI(GetC(D_5339, "mouth", ref _ic5347[2781]), 0)))) < 1D) ? 1D : 1D);
SetC(I_5342, "mapHand", FnTup((V _arrowThis5416, int _argc5408, V inX_5414, V hy_5415, V _a5412, V _a5413, V[] _rest5409) => {
return new Tup(((V)((ToNum(inX_5414) * kx_5383))), ((V)((ToNum(Call(pl_5382, V.Undef, MY_5380, CY_5381, Add(((V)(76D)), hy_5415))) - pawY_5378))));
}, 2, "", true), ref _ic5347[2782]);
SetC(I_5342, "foodK", ((V)(Max(0.05, Min(1.5, ((pawY_5378 - ToNum(GetI(GetC(D_5339, "mouth", ref _ic5347[2783]), 1))) / 18D))))), ref _ic5347[2784]);
SetC(I_5342, "toM", FnTup((V _arrowThis5425, int _argc5417, V x_5423, V y_5424, V _a5421, V _a5422, V[] _rest5418) => {
IC[] _ic5426 = _ic;
return new Tup(((V)((50D + (((ToNum(x_5423) - ToNum(GetI(GetC(D_5339, "head", ref _ic5426[2785]), 0))) / ToNum(GetI(GetC(D_5339, "head", ref _ic5426[2786]), 2))) * 29D)))), Call(pl_5382, V.Undef, CY_5381, MY_5380, y_5424));
}, 2, "", true), ref _ic5347[2787]);
SetC(I_5342, "fromM", FnTup((V _arrowThis5435, int _argc5427, V x_5433, V y_5434, V _a5431, V _a5432, V[] _rest5428) => {
IC[] _ic5436 = _ic;
return new Tup(Add(GetI(GetC(D_5339, "head", ref _ic5436[2788]), 0), ((V)((((ToNum(x_5433) - 50D) / 29D) * ToNum(GetI(GetC(D_5339, "head", ref _ic5436[2789]), 2)))))), Call(pl_5382, V.Undef, MY_5380, CY_5381, y_5434));
}, 2, "", true), ref _ic5347[2790]);
}
FUR_5355 = ((V)(JsStrBuf.Begin().S("url(#g").V(u_5340).S(")").End()));
CF_5356 = Fn((V _arrowThis5444, int _argc5437, V f_5443, V _a5440, V _a5441, V _a5442, V[] _rest5438) => {
MC[] _mc5445 = _mc;
return (Truthy(f_5443) ? InvokeC(((V)(ToStrS(f_5443))), "replace", ref _mc5445[650], NewRegExp(RX7, "url\\(#([^)]+)\\)", ""), ((V)(JsStrBuf.Begin().S("url(#$1").V(u_5340).S(")").End()))) : FUR_5355);
}, 1, "", true);
InvokeC(InvokeC(svg_5344, "querySelector", ref _mc5352[651], ((V)("defs"))), "insertAdjacentHTML", ref _mc5352[652], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"phz").V(u_5340).S("\"><stop offset=\"0\" stop-color=\"#cbcac7\" stop-opacity=\"0.85\"/><stop offset=\"0.5\" stop-color=\"#d3d2cf\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#d9d8d5\" stop-opacity=\"0\"/></radialGradient>").End())));
if (Truthy(GetC(D_5339, "grads", ref _ic5347[2791]))) {
InvokeC(InvokeC(svg_5344, "querySelector", ref _mc5352[657], ((V)("defs"))), "insertAdjacentHTML", ref _mc5352[658], ((V)("beforeend")), InvokeC(InvokeC(Object_keys(GetC(D_5339, "grads", ref _ic5347[2793])), "map", ref _mc5352[655], Fn((V _arrowThis5453, int _argc5446, V id_5452, V _a5449, V _a5450, V _a5451, V[] _rest5447) => {
MC[] _mc5467 = _mc;
IC[] _ic5466 = _ic;
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"").V(id_5452).V(u_5340).S("\" cx=\"38%\" cy=\"30%\" r=\"75%\">").V(InvokeC(InvokeC(GetK(GetC(D_5339, "grads", ref _ic5466[2792]), id_5452), "map", ref _mc5467[653], Fn((V _arrowThis5465, int _argc5454, V _a5456, V _a5457, V _a5458, V _a5459, V[] _rest5455) => {
V o_5462 = default;
V c_5464 = default;
{ V _t5460 = ListOf(_a5456);
{ V _t5461 = GetIdx(_t5460, 0D);
o_5462 = _t5461; }
{ V _t5463 = GetIdx(_t5460, 1D);
c_5464 = _t5463; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5462).S("\" stop-color=\"").V(c_5464).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5467[654], ((V)("")))).S("</radialGradient>").End()));
}, 1, "", true)), "join", ref _mc5352[656], ((V)(""))));
}
if (Truthy((GetC(D_5339, "mane", ref _ic5347[2794]) is var _t5468 && !Truthy(_t5468) ? _t5468 : GetC(GetC(D_5339, "mane", ref _ic5347[2795]), "hog", ref _ic5347[2796])))) {
V gs_5469 = default;
gs_5469 = ((GetC(D_5339, "grads", ref _ic5347[2797]) is var _t5471 && !Truthy(_t5471) ? _t5471 : GetK(GetC(D_5339, "grads", ref _ic5347[2798]), GetI((InvokeC(((V)(ToStrS(GetC(GetC(D_5339, "mane", ref _ic5347[2799]), "fill", ref _ic5347[2800])))), "match", ref _mc5352[659], NewRegExp(RX7, "url\\(#([^)]+)\\)", "")) is var _t5470 && Truthy(_t5470) ? _t5470 : Arr()), 1))) is var _t5472 && Truthy(_t5472) ? _t5472 : Arr(Arr(((V)("0")), ((V)("#a8794e"))), Arr(((V)("1")), ((V)("#5a3a22")))));
InvokeC(InvokeC(svg_5344, "querySelector", ref _mc5352[662], ((V)("defs"))), "insertAdjacentHTML", ref _mc5352[663], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"hg").V(u_5340).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"40\" cy=\"38\" r=\"58\">").V(InvokeC(InvokeC(gs_5469, "map", ref _mc5352[660], Fn((V _arrowThis5484, int _argc5473, V _a5475, V _a5476, V _a5477, V _a5478, V[] _rest5474) => {
V o_5481 = default;
V c_5483 = default;
{ V _t5479 = ListOf(_a5475);
{ V _t5480 = GetIdx(_t5479, 0D);
o_5481 = _t5480; }
{ V _t5482 = GetIdx(_t5479, 1D);
c_5483 = _t5482; }
}
return ((V)(JsStrBuf.Begin().S("<stop offset=\"").V(o_5481).S("\" stop-color=\"").V(c_5483).S("\"/>").End()));
}, 1, "", true)), "join", ref _mc5352[661], ((V)("")))).S("</radialGradient>").End())));
}
SetC(I_5342, "shadow", Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[62], _ln[62], ((V)("#6a1b9a")), ((V)(0.2))), svg_5344), ref _ic5347[2801]);
SetC(I_5342, "root", Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[63], _ln[63], ((V)(JsStrBuf.Begin().S("url(#ft").V(u_5340).S(")").End()))), svg_5344), ref _ic5347[2802]);
SetC(I_5342, "pg", NewObj(0).V, ref _ic5347[2803]);
SetC(I_5342, "u", u_5340, ref _ic5347[2804]);
InvokeC(Arr(((V)("mane")), ((V)("tail")), ((V)("footL")), ((V)("footR")), ((V)("body")), ((V)("coatB")), ((V)("earL")), ((V)("earR")), ((V)("head")), ((V)("maneF")), ((V)("collar")), ((V)("pup")), ((V)("prop")), ((V)("armL")), ((V)("armR"))), "forEach", ref _mc5352[664], Fn((V _arrowThis5492, int _argc5485, V k_5491, V _a5488, V _a5489, V _a5490, V[] _rest5486) => {
IC[] _ic5493 = _ic;
return SetK(GetC(I_5342, "pg", ref _ic5493[2806]), k_5491, Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(I_5342, "root", ref _ic5493[2805])));
}, 1, "", true));
pg_5357 = GetC(I_5342, "pg", ref _ic5347[2807]);
E_5358 = SetC(I_5342, "E", NewObj(0).V, ref _ic5347[2808]);
if (Truthy((GetC(D_5339, "collar", ref _ic5347[2809]) is var _t5494 && !Truthy(_t5494) ? _t5494 : GetC(GetC(D_5339, "collar", ref _ic5347[2810]), "ring", ref _ic5347[2811])))) {
V g_5495 = default;
V Q0_5496 = default;
V gb_5497 = default;
g_5495 = GetC(pg_5357, "collar", ref _ic5347[2812]);
InvokeC(InvokeC(svg_5344, "querySelector", ref _mc5352[665], ((V)("defs"))), "insertAdjacentHTML", ref _mc5352[666], ((V)("beforeend")), ((V)(JsStrBuf.Begin().V(Call(Fn((V _arrowThis5507, int _argc5500, V M_5506, V _a5503, V _a5504, V _a5505, V[] _rest5501) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tg").V(u_5340).S("\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"").V(GetI(M_5506, 0)).S("\"/><stop offset=\"0.45\" stop-color=\"").V(GetI(M_5506, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(M_5506, 2)).S("\"/></radialGradient>").End()));
}, 1, "", true), V.Undef, ((GetC(D_5339, "tag", ref _ic5347[2813]) is var _t5498 && !Truthy(_t5498) ? _t5498 : GetC(GetC(D_5339, "tag", ref _ic5347[2814]), "metal", ref _ic5347[2815])) is var _t5499 && Truthy(_t5499) ? _t5499 : Arr(((V)("#fff7c4")), ((V)("#ffd84a")), ((V)("#c9921c")))))).S("<linearGradient id=\"bg").V(u_5340).S("\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0a8\"/><stop offset=\"1\" stop-color=\"#c9921c\"/></linearGradient>").S("<filter id=\"csb").V(u_5340).S("\" x=\"-20%\" y=\"-50%\" width=\"140%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.7\"/></filter>").End())));
SetC(E_5358, "cr", Lit(ref _sh[77], _ln[77], Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[64], _ln[64], ((V)("none")), ((V)("#6a3d14")), ((V)(1.7)), ((V)(0.22)), ((V)("round")), ((V)(JsStrBuf.Begin().S("url(#csb").V(u_5340).S(")").End()))), g_5495), Array_from(Lit(ref _sh[65], _ln[65], ((V)(48D))), Fn((V _arrowThis5514, int _argc5508, V _a5510, V _a5511, V _a5512, V _a5513, V[] _rest5509) => {
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[66], _ln[66], ((V)(0.3)), ((V)("round"))), g_5495);
}, 0, "", true)), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[67], _ln[67], ((V)("none")), GetC(GetC(GetC(D_5339, "collar", ref _ic5347[2816]), "ring", ref _ic5347[2817]), "light", ref _ic5347[2818]), ((V)(0.6)), ((V)("round")), ((V)(0.85))), g_5495), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[68], _ln[68], ((V)("none")), GetC(GetC(GetC(D_5339, "collar", ref _ic5347[2819]), "ring", ref _ic5347[2820]), "dark", ref _ic5347[2821]), ((V)(0.55)), ((V)("round")), ((V)(0.7))), g_5495), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[69], _ln[69], ((V)("none")), (GetC(GetC(GetC(D_5339, "collar", ref _ic5347[2822]), "ring", ref _ic5347[2823]), "stitch", ref _ic5347[2824]) is var _t5515 && Truthy(_t5515) ? _t5515 : ((V)("#ffd6df"))), ((V)(0.32)), ((V)("0.9 0.75")), ((V)("round")), ((V)(0.8))), g_5495), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[70], _ln[70], ((V)(JsStrBuf.Begin().S("url(#bg").V(u_5340).S(")").End())), ((V)("#a8761a")), ((V)(0.35))), g_5495), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[71], _ln[71], GetC(GetC(GetC(D_5339, "collar", ref _ic5347[2825]), "ring", ref _ic5347[2826]), "dark", ref _ic5347[2827])), g_5495), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[72], _ln[72], ((V)("none")), ((V)("#c9921c")), ((V)(0.6)), ((V)("round"))), g_5495), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[73], _ln[73], ((V)("none")), (((GetC(D_5339, "tag", ref _ic5347[2828]) is var _t5516 && !Truthy(_t5516) ? _t5516 : GetC(GetC(D_5339, "tag", ref _ic5347[2829]), "metal", ref _ic5347[2830])) is var _t5517 && !Truthy(_t5517) ? _t5517 : GetI(GetC(GetC(D_5339, "tag", ref _ic5347[2831]), "metal", ref _ic5347[2832]), 3)) is var _t5518 && Truthy(_t5518) ? _t5518 : ((V)("#c9921c"))), ((V)(0.55))), g_5495), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[74], _ln[74], ((V)(JsStrBuf.Begin().S("url(#tg").V(u_5340).S(")").End())), (((GetC(D_5339, "tag", ref _ic5347[2833]) is var _t5519 && !Truthy(_t5519) ? _t5519 : GetC(GetC(D_5339, "tag", ref _ic5347[2834]), "metal", ref _ic5347[2835])) is var _t5520 && !Truthy(_t5520) ? _t5520 : GetI(GetC(GetC(D_5339, "tag", ref _ic5347[2836]), "metal", ref _ic5347[2837]), 3)) is var _t5521 && Truthy(_t5521) ? _t5521 : ((V)("#b07d14"))), ((V)(0.45))), g_5495), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[75], _ln[75], ((V)("none")), (((GetC(D_5339, "tag", ref _ic5347[2838]) is var _t5522 && !Truthy(_t5522) ? _t5522 : GetC(GetC(D_5339, "tag", ref _ic5347[2839]), "metal", ref _ic5347[2840])) is var _t5523 && !Truthy(_t5523) ? _t5523 : GetI(GetC(GetC(D_5339, "tag", ref _ic5347[2841]), "metal", ref _ic5347[2842]), 2)) is var _t5524 && Truthy(_t5524) ? _t5524 : ((V)("#e8b52c"))), ((V)(0.35))), g_5495), Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[76], _ln[76], ((V)("#ffffff")), ((V)(0.75))), g_5495)), ref _ic5347[2843]);
InvokeC(InvokeC(svg_5344, "querySelector", ref _mc5352[667], ((V)("defs"))), "insertAdjacentHTML", ref _mc5352[668], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<mask id=\"cm").V(u_5340).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><path fill=\"#fff\"/><path fill=\"#fff\"/></mask>").End())));
Q0_5496 = GetC(E_5358, "cr", ref _ic5347[2844]);
gb_5497 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[78], _ln[78], ((V)(JsStrBuf.Begin().S("url(#cm").V(u_5340).S(")").End()))), g_5495);
InvokeC(g_5495, "insertBefore", ref _mc5352[669], gb_5497, GetC(g_5495, "firstChild", ref _ic5347[2845]));
InvokeC(InvokeC(Arr(GetC(Q0_5496, "sh", ref _ic5347[2853])), "concat", ref _mc5352[671], GetC(Q0_5496, "segs", ref _ic5347[2846]), Arr(GetC(Q0_5496, "hl", ref _ic5347[2847]), GetC(Q0_5496, "lo", ref _ic5347[2848]), GetC(Q0_5496, "st", ref _ic5347[2849]), GetC(Q0_5496, "bk", ref _ic5347[2850]), GetC(Q0_5496, "bki", ref _ic5347[2851]), GetC(Q0_5496, "bkp", ref _ic5347[2852]))), "forEach", ref _mc5352[672], Fn((V _arrowThis5532, int _argc5525, V e_5531, V _a5528, V _a5529, V _a5530, V[] _rest5526) => {
MC[] _mc5533 = _mc;
return InvokeC(gb_5497, "appendChild", ref _mc5533[670], e_5531);
}, 1, "", true));
SetC(Q0_5496, "mk", new ArrBuilder().Spread(InvokeC(svg_5344, "querySelectorAll", ref _mc5352[673], ((V)(JsStrBuf.Begin().S("#cm").V(u_5340).S(" path").End())))).V, ref _ic5347[2854]);
} else {
if (Truthy(GetC(D_5339, "collar", ref _ic5347[2855]))) {
SetC(E_5358, "collar", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[79], _ln[79], GetC(GetC(D_5339, "collar", ref _ic5347[2856]), "fill", ref _ic5347[2857])), GetC(pg_5357, "collar", ref _ic5347[2858])), ref _ic5347[2859]);
SetC(E_5358, "tag", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[80], _ln[80], GetC(GetC(D_5339, "tag", ref _ic5347[2860]), "fill", ref _ic5347[2861]), ((V)("#ffffff")), ((V)(0.8))), GetC(pg_5357, "collar", ref _ic5347[2862])), ref _ic5347[2863]);
}
}
if (Truthy(GetC(D_5339, "tail3", ref _ic5347[2864]))) {
InvokeC(InvokeC(svg_5344, "querySelector", ref _mc5352[674], ((V)("defs"))), "insertAdjacentHTML", ref _mc5352[675], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tb").V(u_5340).S("\"><stop offset=\"0\" stop-color=\"").V((GetC(GetC(D_5339, "c", ref _ic5347[2865]), "tailB", ref _ic5347[2866]) is var _t5534 && Truthy(_t5534) ? _t5534 : ((V)("#eba264")))).S("\"/><stop offset=\"0.55\" stop-color=\"").V((GetC(GetC(D_5339, "c", ref _ic5347[2867]), "tailB", ref _ic5347[2868]) is var _t5535 && Truthy(_t5535) ? _t5535 : ((V)("#eba264")))).S("\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"").V((GetC(GetC(D_5339, "c", ref _ic5347[2869]), "tailB", ref _ic5347[2870]) is var _t5536 && Truthy(_t5536) ? _t5536 : ((V)("#eba264")))).S("\" stop-opacity=\"0\"/></radialGradient>").End())));
SetC(E_5358, "tailT", InvokeC(Arr(((V)(1.55)), ((V)(1.25))), "map", ref _mc5352[676], Fn((V _arrowThis5543, int _argc5537, V _a5539, V _a5540, V _a5541, V _a5542, V[] _rest5538) => {
IC[] _ic5544 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[81], _ln[81], ((V)("none")), GetC(GetC(D_5339, "c", ref _ic5544[2871]), "tail", ref _ic5544[2872]), ((V)("round")), ((V)("round"))), GetC(pg_5357, "tail", ref _ic5544[2873]));
}, 0, "", true)), ref _ic5347[2874]);
if (Truthy(GetC(D_5339, "tailTaper", ref _ic5347[2875]))) {
SetC(E_5358, "tailF", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[82], _ln[82], GetC(GetC(D_5339, "c", ref _ic5347[2876]), "tail", ref _ic5347[2877])), GetC(pg_5357, "tail", ref _ic5347[2878])), ref _ic5347[2879]);
InvokeC(InvokeC(svg_5344, "querySelector", ref _mc5352[677], ((V)("defs"))), "insertAdjacentHTML", ref _mc5352[678], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<filter id=\"tsb").V(u_5340).S("\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.9\"/></filter>").End())));
SetC(E_5358, "tailS", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[83], _ln[83], (GetC(D_5339, "tailShade", ref _ic5347[2880]) is var _t5545 && Truthy(_t5545) ? _t5545 : ((V)("#c9873f"))), ((V)(0.38)), ((V)(JsStrBuf.Begin().S("url(#tsb").V(u_5340).S(")").End())), ((V)(JsStrBuf.Begin().S("url(#tsc").V(u_5340).S(")").End()))), GetC(pg_5357, "tail", ref _ic5347[2881])), ref _ic5347[2882]);
InvokeC(InvokeC(svg_5344, "querySelector", ref _mc5352[679], ((V)("defs"))), "insertAdjacentHTML", ref _mc5352[680], ((V)("beforeend")), ((V)(JsStrBuf.Begin().S("<clipPath id=\"tsc").V(u_5340).S("\" clipPathUnits=\"userSpaceOnUse\"><path/></clipPath>").End())));
SetC(E_5358, "tailSC", InvokeC(svg_5344, "querySelector", ref _mc5352[681], ((V)(JsStrBuf.Begin().S("#tsc").V(u_5340).S(" path").End()))), ref _ic5347[2883]);
}
}
SetC(E_5358, "tail", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[84], _ln[84], ((V)("none")), GetC(GetC(D_5339, "c", ref _ic5347[2884]), "tail", ref _ic5347[2885]), ((V)(7D)), ((V)("round")), ((V)("round"))), GetC(pg_5357, "tail", ref _ic5347[2886])), ref _ic5347[2887]);
SetC(E_5358, "tailH", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[85], _ln[85], ((V)("none")), (GetC(GetC(D_5339, "c", ref _ic5347[2888]), "tailHL", ref _ic5347[2889]) is var _t5546 && Truthy(_t5546) ? _t5546 : ((V)("#ffd2a3"))), ((V)(2D)), ((V)("round")), ((V)(0.55)), ((V)(1D))), GetC(pg_5357, "tail", ref _ic5347[2890])), ref _ic5347[2891]);
if (Truthy(GetC(D_5339, "tail3", ref _ic5347[2892]))) {
SetC(E_5358, "tailB", Call(mk_40, V.Undef, ((V)("ellipse")), Lit(ref _sh[86], _ln[86], ((V)(JsStrBuf.Begin().S("url(#tb").V(u_5340).S(")").End())), ((V)(1D))), GetC(pg_5357, "tail", ref _ic5347[2893])), ref _ic5347[2894]);
}
SetC(E_5358, "feet", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5352[683], Fn((V _arrowThis5554, int _argc5547, V i_5553, V _a5550, V _a5551, V _a5552, V[] _rest5548) => {
MC[] _mc5560 = _mc;
IC[] _ic5557 = _ic;
V p_5555 = default;
V lg_5556 = default;
p_5555 = GetK(pg_5357, ((V)((Truthy(i_5553) ? "footR" : "footL"))));
lg_5556 = (Truthy((GetC(D_5339, "web", ref _ic5557[2900]) is var _t5559 && !Truthy(_t5559) ? _t5559 : GetC(GetC(D_5339, "web", ref _ic5557[2901]), "leg", ref _ic5557[2902]))) ? Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[87], _ln[87], ((V)("none")), Call(CF_5356, V.Undef, (GetC(GetC(GetC(D_5339, "web", ref _ic5557[2895]), "leg", ref _ic5557[2896]), "fill", ref _ic5557[2897]) is var _t5558 && Truthy(_t5558) ? _t5558 : GetC(GetC(D_5339, "c", ref _ic5557[2898]), "foot", ref _ic5557[2899]))), ((V)("round"))), p_5555) : V.Null);
return Lit(ref _sh[90], _ln[90], lg_5556, Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[88], _ln[88], Call(CF_5356, V.Undef, GetC(GetC(D_5339, "c", ref _ic5557[2903]), "foot", ref _ic5557[2904]))), p_5555), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[89], _ln[89], GetC(GetC(D_5339, "c", ref _ic5557[2905]), "pad", ref _ic5557[2906]), ((V)(0.9)), ((V)(JsStrBuf.Begin().S("url(#fk").V(i_5553).V(u_5340).S(")").End()))), p_5555), InvokeC(svg_5344, "querySelector", ref _mc5560[682], ((V)(JsStrBuf.Begin().S("#fk").V(i_5553).V(u_5340).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5347[2907]);
if (Truthy(GetC(D_5339, "mane", ref _ic5347[2908]))) {
V ma_5561 = default;
ma_5561 = Lit(ref _sh[91], _ln[91], Call(CF_5356, V.Undef, GetC(GetC(D_5339, "mane", ref _ic5347[2909]), "fill", ref _ic5347[2910])), (Truthy(GetC(GetC(D_5339, "mane", ref _ic5347[2913]), "stroke", ref _ic5347[2914])) ? Call(CF_5356, V.Undef, GetC(GetC(D_5339, "mane", ref _ic5347[2911]), "stroke", ref _ic5347[2912])) : ((V)("none"))), (GetC(GetC(D_5339, "mane", ref _ic5347[2915]), "sw", ref _ic5347[2916]) is var _t5562 && Truthy(_t5562) ? _t5562 : ((V)(0D))), ((V)("round")));
SetC(E_5358, "mane", Call(mk_40, V.Undef, ((V)("path")), ma_5561, GetC(pg_5357, "mane", ref _ic5347[2917])), ref _ic5347[2918]);
if (Truthy(GetC(GetC(D_5339, "mane", ref _ic5347[2919]), "spiky", ref _ic5347[2920]))) {
SetC(E_5358, "maneF", Call(mk_40, V.Undef, ((V)("path")), ma_5561, GetC(pg_5357, "maneF", ref _ic5347[2921])), ref _ic5347[2922]);
}
}
SetC(E_5358, "body", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[92], _ln[92], Call(CF_5356, V.Undef, GetC(GetC(D_5339, "c", ref _ic5347[2923]), "body", ref _ic5347[2924]))), GetC(pg_5357, "body", ref _ic5347[2925])), ref _ic5347[2926]);
if (Truthy(GetC(D_5339, "hideBody", ref _ic5347[2927]))) {
SetC(GetC(GetC(E_5358, "body", ref _ic5347[2928]), "style", ref _ic5347[2929]), "display", ((V)("none")), ref _ic5347[2930]);
}
if (Truthy((GetC(D_5339, "belly", ref _ic5347[2931]) is var _t5563 && Truthy(_t5563) ? _t5563 : GetC(D_5339, "bellyD", ref _ic5347[2932])))) {
SetC(E_5358, "belly", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[93], _ln[93], Call(CF_5356, V.Undef, (Truthy(GetC(D_5339, "bellyD", ref _ic5347[2936])) ? GetC(GetC(D_5339, "bellyD", ref _ic5347[2933]), "fill", ref _ic5347[2934]) : GetI(GetC(D_5339, "belly", ref _ic5347[2935]), 4)))), GetC(pg_5357, "body", ref _ic5347[2937])), ref _ic5347[2938]);
}
SetC(E_5358, "bodyG", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[94], _ln[94], ((V)("#93b84a")), ((V)(0D))), GetC(pg_5357, "body", ref _ic5347[2939])), ref _ic5347[2940]);
if (Truthy(GetC(D_5339, "neck3", ref _ic5347[2941]))) {
SetC(E_5358, "neck3", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], Call(CF_5356, V.Undef, (GetC(GetC(D_5339, "neck3", ref _ic5347[2942]), "fill", ref _ic5347[2943]) is var _t5564 && Truthy(_t5564) ? _t5564 : GetC(GetC(D_5339, "c", ref _ic5347[2944]), "body", ref _ic5347[2945])))), GetC(pg_5357, "body", ref _ic5347[2946])), ref _ic5347[2947]);
InvokeC(GetC(pg_5357, "body", ref _ic5347[2950]), "insertBefore", ref _mc5352[684], GetC(E_5358, "neck3", ref _ic5347[2948]), GetC(E_5358, "body", ref _ic5347[2949]));
}
if (Truthy(GetC(D_5339, "lumps", ref _ic5347[2951]))) {
SetC(E_5358, "lumps", InvokeC(GetC(D_5339, "lumps", ref _ic5347[2956]), "map", ref _mc5352[685], Fn((V _arrowThis5572, int _argc5565, V L_5571, V _a5568, V _a5569, V _a5570, V[] _rest5566) => {
IC[] _ic5573 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[96], _ln[96], Call(CF_5356, V.Undef, (GetC(L_5571, "fill", ref _ic5573[2952]) is var _t5574 && Truthy(_t5574) ? _t5574 : GetC(GetC(D_5339, "c", ref _ic5573[2953]), "body", ref _ic5573[2954])))), GetC(pg_5357, "body", ref _ic5573[2955]));
}, 1, "", true)), ref _ic5347[2957]);
}
if (Truthy((GetC(D_5339, "spots3", ref _ic5347[2958]) is var _t5575 && !Truthy(_t5575) ? _t5575 : GetC(D_5339, "body3", ref _ic5347[2959])))) {
SetC(E_5358, "spots3", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], Call(CF_5356, V.Undef, (GetC(GetC(D_5339, "spots3", ref _ic5347[2960]), "fill", ref _ic5347[2961]) is var _t5576 && Truthy(_t5576) ? _t5576 : ((V)("#5a3a1e")))), (!GetC(GetC(D_5339, "spots3", ref _ic5347[2964]), "op", ref _ic5347[2965]).IsNullish ? GetC(GetC(D_5339, "spots3", ref _ic5347[2962]), "op", ref _ic5347[2963]) : ((V)(1D)))), GetC(pg_5357, "body", ref _ic5347[2966])), ref _ic5347[2967]);
}
SetC(E_5358, "ears", InvokeC(GetC(D_5339, "ears", ref _ic5347[2977]), "map", ref _mc5352[687], Fn((V _arrowThis5585, int _argc5577, V ed_5583, V i_5584, V _a5581, V _a5582, V[] _rest5578) => {
MC[] _mc5590 = _mc;
IC[] _ic5587 = _ic;
V p_5586 = default;
p_5586 = GetK(pg_5357, ((V)((GtN(GetC(ed_5583, "side", ref _ic5587[2968]), 0D) ? "earR" : "earL"))));
return Lit(ref _sh[100], _ln[100], Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[98], _ln[98], (Truthy(GetC(ed_5583, "fill", ref _ic5587[2972])) ? Call(CF_5356, V.Undef, GetC(ed_5583, "fill", ref _ic5587[2969])) : (Truthy(GetC(GetC(D_5339, "c", ref _ic5587[2970]), "ge", ref _ic5587[2971])) ? ((V)(JsStrBuf.Begin().S("url(#ge").V(u_5340).S(")").End())) : FUR_5355))), p_5586), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[99], _ln[99], Call(CF_5356, V.Undef, (GetC(ed_5583, "innerFill", ref _ic5587[2973]) is var _t5588 && Truthy(_t5588) ? _t5588 : GetC(GetC(D_5339, "c", ref _ic5587[2974]), "inner", ref _ic5587[2975]))), (GetC(ed_5583, "innerOp", ref _ic5587[2976]) is var _t5589 && Truthy(_t5589) ? _t5589 : ((V)(0.8))), ((V)(JsStrBuf.Begin().S("url(#ek").V(i_5584).V(u_5340).S(")").End()))), p_5586), InvokeC(svg_5344, "querySelector", ref _mc5590[686], ((V)(JsStrBuf.Begin().S("#ek").V(i_5584).V(u_5340).S(" path").End()))));
return default;
}, 2, "", true)), ref _ic5347[2978]);
InvokeC(GetC(D_5339, "ears", ref _ic5347[2986]), "forEach", ref _mc5352[690], Fn((V _arrowThis5599, int _argc5591, V ed_5597, V i_5598, V _a5595, V _a5596, V[] _rest5592) => {
MC[] _mc5604 = _mc;
IC[] _ic5601 = _ic;
V m_5600 = default;
if ((!(Truthy(GetC(ed_5597, "lobe", ref _ic5601[2979]))) && !(Truthy(((GetC(D_5339, "earSlide", ref _ic5601[2980]) is var _t5602 && !Truthy(_t5602) ? _t5602 : (!(Truthy(GetC(ed_5597, "flop", ref _ic5601[2981]))) ? V.True : V.False)) is var _t5603 && !Truthy(_t5603) ? _t5603 : (!(Truthy(GetC(ed_5597, "behind", ref _ic5601[2982]))) ? V.True : V.False)))))) {
return default;
}
m_5600 = Call(mk_40, V.Undef, ((V)("mask")), Lit(ref _sh[101], _ln[101], ((V)(JsStrBuf.Begin().S("em").V(i_5598).V(u_5340).End())), ((V)("userSpaceOnUse")), ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D))), InvokeC(svg_5344, "querySelector", ref _mc5604[688], ((V)("defs"))));
Call(mk_40, V.Undef, ((V)("rect")), Lit(ref _sh[102], _ln[102], ((V)((-50D))), ((V)((-50D))), ((V)(200D)), ((V)(200D)), ((V)("#fff"))), m_5600);
SetC(GetK(GetC(E_5358, "ears", ref _ic5601[2983]), i_5598), "mk", Arr(Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[103], _ln[103], ((V)("#000"))), m_5600), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[104], _ln[104], ((V)("#000"))), m_5600)), ref _ic5601[2984]);
InvokeC(GetK(pg_5357, ((V)((GtN(GetC(ed_5597, "side", ref _ic5601[2985]), 0D) ? "earR" : "earL")))), "setAttribute", ref _mc5604[689], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#em").V(i_5598).V(u_5340).S(")").End())));
return default;
}, 2, "", true));
if (Truthy(GetC(D_5339, "tufts", ref _ic5347[2987]))) {
SetC(E_5358, "tuftB", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5357, "head", ref _ic5347[2988])), ref _ic5347[2989]);
}
SetC(E_5358, "skull", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[105], _ln[105], Call(CF_5356, V.Undef, GetC(GetC(D_5339, "c", ref _ic5347[2990]), "head", ref _ic5347[2991]))), GetC(pg_5357, "head", ref _ic5347[2992])), ref _ic5347[2993]);
SetC(E_5358, "hx", InvokeC((GetC(D_5339, "headExtra", ref _ic5347[2997]) is var _t5615 && Truthy(_t5615) ? _t5615 : Arr()), "map", ref _mc5352[691], Fn((V _arrowThis5612, int _argc5605, V h_5611, V _a5608, V _a5609, V _a5610, V[] _rest5606) => {
IC[] _ic5613 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[106], _ln[106], Call(CF_5356, V.Undef, GetC(h_5611, "fill", ref _ic5613[2994])), (GetC(h_5611, "op", ref _ic5613[2995]) is var _t5614 && Truthy(_t5614) ? _t5614 : ((V)(1D)))), GetC(pg_5357, "head", ref _ic5613[2996]));
}, 1, "", true)), ref _ic5347[2998]);
if (Truthy(GetC(D_5339, "crest", ref _ic5347[2999]))) {
SetC(E_5358, "crest", InvokeC(GetC(D_5339, "crest", ref _ic5347[3004]), "map", ref _mc5352[692], Fn((V _arrowThis5623, int _argc5616, V c_5622, V _a5619, V _a5620, V _a5621, V[] _rest5617) => {
IC[] _ic5624 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[107], _ln[107], Call(CF_5356, V.Undef, (GetC(c_5622, "fill", ref _ic5624[3000]) is var _t5625 && Truthy(_t5625) ? _t5625 : GetC(GetC(D_5339, "c", ref _ic5624[3001]), "inner", ref _ic5624[3002])))), GetC(pg_5357, "earL", ref _ic5624[3003]));
}, 1, "", true)), ref _ic5347[3005]);
}
if (Truthy(GetC(D_5339, "tufts", ref _ic5347[3006]))) {
SetC(E_5358, "tuftF", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(pg_5357, "head", ref _ic5347[3007])), ref _ic5347[3008]);
SetC(E_5358, "tuftG", InvokeC(GetC(D_5339, "tufts", ref _ic5347[3010]), "map", ref _mc5352[693], Fn((V _arrowThis5632, int _argc5626, V _a5628, V _a5629, V _a5630, V _a5631, V[] _rest5627) => {
IC[] _ic5633 = _ic;
return Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, GetC(E_5358, "tuftF", ref _ic5633[3009]));
}, 0, "", true)), ref _ic5347[3011]);
SetC(E_5358, "tufts", InvokeC(GetC(D_5339, "tufts", ref _ic5347[3014]), "map", ref _mc5352[694], Fn((V _arrowThis5642, int _argc5634, V t_5640, V i_5641, V _a5638, V _a5639, V[] _rest5635) => {
IC[] _ic5643 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[108], _ln[108], Call(CF_5356, V.Undef, (GetC(t_5640, "fill", ref _ic5643[3012]) is var _t5644 && Truthy(_t5644) ? _t5644 : ((V)("url(#wcr)"))))), GetK(GetC(E_5358, "tuftG", ref _ic5643[3013]), i_5641));
}, 2, "", true)), ref _ic5347[3015]);
SetC(E_5358, "tuftsB", InvokeC(GetC(D_5339, "tufts", ref _ic5347[3018]), "map", ref _mc5352[695], Fn((V _arrowThis5652, int _argc5645, V t_5651, V _a5648, V _a5649, V _a5650, V[] _rest5646) => {
IC[] _ic5653 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[109], _ln[109], Call(CF_5356, V.Undef, (GetC(t_5651, "fill", ref _ic5653[3016]) is var _t5654 && Truthy(_t5654) ? _t5654 : ((V)("url(#wcr)"))))), GetC(E_5358, "tuftB", ref _ic5653[3017]));
}, 1, "", true)), ref _ic5347[3019]);
SetC(E_5358, "tuftsW", InvokeC(GetC(D_5339, "tufts", ref _ic5347[3023]), "map", ref _mc5352[696], Fn((V _arrowThis5663, int _argc5655, V t_5661, V i_5662, V _a5659, V _a5660, V[] _rest5656) => {
IC[] _ic5664 = _ic;
return (Truthy(GetC(t_5661, "white", ref _ic5664[3022])) ? Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[110], _ln[110], (GetI(GetC(t_5661, "white", ref _ic5664[3020]), 3) is var _t5665 && Truthy(_t5665) ? _t5665 : ((V)("#fffef4")))), GetK(GetC(E_5358, "tuftG", ref _ic5664[3021]), i_5662)) : V.Null);
}, 2, "", true)), ref _ic5347[3024]);
InvokeC(InvokeC(svg_5344, "querySelector", ref _mc5352[699], ((V)("defs"))), "insertAdjacentHTML", ref _mc5352[700], ((V)("beforeend")), InvokeC(InvokeC(GetC(D_5339, "tufts", ref _ic5347[3025]), "map", ref _mc5352[697], Fn((V _arrowThis5674, int _argc5666, V t_5672, V i_5673, V _a5670, V _a5671, V[] _rest5667) => {
return ((V)(JsStrBuf.Begin().S("<radialGradient id=\"tfg").V(i_5673).V(u_5340).S("\" gradientUnits=\"userSpaceOnUse\" cx=\"50\" cy=\"46\" r=\"60\"><stop offset=\"0\" stop-color=\"#000\"/><stop offset=\"0\" stop-color=\"#fff\"/></radialGradient>").S("<mask id=\"tfm").V(i_5673).V(u_5340).S("\" maskUnits=\"userSpaceOnUse\" x=\"-60\" y=\"-60\" width=\"220\" height=\"220\"><rect x=\"-60\" y=\"-60\" width=\"220\" height=\"220\" fill=\"url(#tfg").V(i_5673).V(u_5340).S(")\"/></mask>").End()));
}, 2, "", true)), "join", ref _mc5352[698], ((V)(""))));
InvokeC(GetC(E_5358, "tufts", ref _ic5347[3029]), "forEach", ref _mc5352[704], Fn((V _arrowThis5683, int _argc5675, V el_5681, V i_5682, V _a5679, V _a5680, V[] _rest5676) => {
MC[] _mc5686 = _mc;
IC[] _ic5685 = _ic;
V gq_5684 = default;
InvokeC(GetK(GetC(E_5358, "tuftG", ref _ic5685[3026]), i_5682), "setAttribute", ref _mc5686[701], ((V)("mask")), ((V)(JsStrBuf.Begin().S("url(#tfm").V(i_5682).V(u_5340).S(")").End())));
gq_5684 = InvokeC(svg_5344, "querySelector", ref _mc5686[702], ((V)(JsStrBuf.Begin().S("#tfg").V(i_5682).V(u_5340).End())));
SetC(el_5681, "_g", gq_5684, ref _ic5685[3027]);
SetC(el_5681, "_s", InvokeC(gq_5684, "querySelectorAll", ref _mc5686[703], ((V)("stop"))), ref _ic5685[3028]);
return default;
}, 2, "", true));
}
face_5359 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[111], _ln[111], ((V)(JsStrBuf.Begin().S("url(#fc").V(u_5340).S(")").End()))), GetC(pg_5357, "head", ref _ic5347[3030]));
SetC(E_5358, "muzzle", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[112], _ln[112], GetC(GetC(D_5339, "c", ref _ic5347[3031]), "muzzle", ref _ic5347[3032])), face_5359), ref _ic5347[3033]);
InvokeC((GetC(E_5358, "hx", ref _ic5347[3035]) is var _t5697 && Truthy(_t5697) ? _t5697 : Arr()), "forEach", ref _mc5352[706], Fn((V _arrowThis5694, int _argc5687, V el_5693, V _a5690, V _a5691, V _a5692, V[] _rest5688) => {
MC[] _mc5696 = _mc;
IC[] _ic5695 = _ic;
return InvokeC(face_5359, "insertBefore", ref _mc5696[705], el_5693, GetC(E_5358, "muzzle", ref _ic5695[3034]));
}, 1, "", true));
SetC(E_5358, "tintR", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[113], _ln[113], ((V)("#ff4040")), ((V)(0D))), face_5359), ref _ic5347[3036]);
SetC(E_5358, "tintG", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[114], _ln[114], ((V)("#93b84a")), ((V)(0D))), face_5359), ref _ic5347[3037]);
SetC(E_5358, "stripes", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[115], _ln[115], ((V)("none")), GetC(GetC(D_5339, "c", ref _ic5347[3038]), "stripe", ref _ic5347[3039]), ((V)(2D)), ((V)("round"))), face_5359), ref _ic5347[3040]);
SetC(E_5358, "back", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[116], _ln[116], ((V)("none")), GetC(GetC(D_5339, "c", ref _ic5347[3041]), "stripe", ref _ic5347[3042]), (GetC(D_5339, "backW", ref _ic5347[3043]) is var _t5698 && Truthy(_t5698) ? _t5698 : ((V)(2.2))), ((V)("round"))), face_5359), ref _ic5347[3044]);
SetC(E_5358, "fx", InvokeC((GetC(D_5339, "faceExtra", ref _ic5347[3052]) is var _t5712 && Truthy(_t5712) ? _t5712 : Arr()), "map", ref _mc5352[707], Fn((V _arrowThis5706, int _argc5699, V fe_5705, V _a5702, V _a5703, V _a5704, V[] _rest5700) => {
IC[] _ic5707 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), (Truthy((GetC(fe_5705, "stroke", ref _ic5707[3050]) is var _t5711 && !Truthy(_t5711) ? _t5711 : (!(Truthy(GetC(fe_5705, "fill", ref _ic5707[3051]))) ? V.True : V.False))) ? Lit(ref _sh[117], _ln[117], ((V)("none")), GetC(fe_5705, "stroke", ref _ic5707[3045]), (GetC(fe_5705, "sw", ref _ic5707[3046]) is var _t5708 && Truthy(_t5708) ? _t5708 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[118], _ln[118], Call(CF_5356, V.Undef, GetC(fe_5705, "fill", ref _ic5707[3047])), (GetC(fe_5705, "stroke", ref _ic5707[3048]) is var _t5709 && Truthy(_t5709) ? _t5709 : ((V)("none"))), (GetC(fe_5705, "sw", ref _ic5707[3049]) is var _t5710 && Truthy(_t5710) ? _t5710 : ((V)(0D))))), face_5359);
}, 1, "", true)), ref _ic5347[3053]);
SetC(E_5358, "nose", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], GetC(GetC(D_5339, "c", ref _ic5347[3054]), "nose", ref _ic5347[3055])), face_5359), ref _ic5347[3056]);
if (Truthy(GetC(D_5339, "noseHL", ref _ic5347[3057]))) {
SetC(E_5358, "noseHL", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[120], _ln[120], ((V)("#ffffff"))), face_5359), ref _ic5347[3058]);
}
SetC(E_5358, "cheeks", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5352[708], Fn((V _arrowThis5719, int _argc5713, V _a5715, V _a5716, V _a5717, V _a5718, V[] _rest5714) => {
IC[] _ic5720 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[121], _ln[121], GetC(GetC(D_5339, "c", ref _ic5720[3059]), "cheek", ref _ic5720[3060])), face_5359);
}, 0, "", true)), ref _ic5347[3061]);
SetC(E_5358, "eyes", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5352[710], Fn((V _arrowThis5728, int _argc5721, V i_5727, V _a5724, V _a5725, V _a5726, V[] _rest5722) => {
MC[] _mc5732 = _mc;
V gg_5729 = default;
V e_5730 = default;
V hg_5731 = default;
gg_5729 = Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, face_5359);
e_5730 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[122], _ln[122], ((V)(JsStrBuf.Begin().S("url(#ey").V(u_5340).S(")").End())), ((V)("#2a1a30")), ((V)("round")), ((V)("round"))), gg_5729);
hg_5731 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[123], _ln[123], ((V)(JsStrBuf.Begin().S("url(#ec").V(i_5727).V(u_5340).S(")").End()))), gg_5729);
return Lit(ref _sh[127], _ln[127], gg_5729, e_5730, Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[124], _ln[124], ((V)("#a8dcff")), ((V)(0D))), hg_5731), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[125], _ln[125], ((V)("#fff"))), hg_5731), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[126], _ln[126], ((V)("#fff"))), hg_5731), InvokeC(svg_5344, "querySelector", ref _mc5732[709], ((V)(JsStrBuf.Begin().S("#ec").V(i_5727).V(u_5340).S(" path").End()))));
return default;
}, 1, "", true)), ref _ic5347[3062]);
if (Truthy((GetC(D_5339, "eyeDome", ref _ic5347[3063]) is var _t5733 && !Truthy(_t5733) ? _t5733 : GetC(E_5358, "tuftG", ref _ic5347[3064])))) {
InvokeC(GetC(E_5358, "eyes", ref _ic5347[3068]), "forEach", ref _mc5352[712], Fn((V _arrowThis5742, int _argc5734, V o_5740, V i_5741, V _a5738, V _a5739, V[] _rest5735) => {
MC[] _mc5744 = _mc;
IC[] _ic5743 = _ic;
if (Truthy(GetK(GetC(E_5358, "tuftG", ref _ic5743[3065]), i_5741))) {
InvokeC(GetK(GetC(E_5358, "tuftG", ref _ic5743[3067]), i_5741), "appendChild", ref _mc5744[711], GetC(o_5740, "g", ref _ic5743[3066]));
}
return default;
}, 2, "", true));
}
SetC(E_5358, "mopen", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[128], _ln[128], ((V)("#7a2a40"))), face_5359), ref _ic5347[3069]);
SetC(E_5358, "tongue", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[129], _ln[129], ((V)("#ff8fa3"))), face_5359), ref _ic5347[3070]);
SetC(E_5358, "mouth", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[130], _ln[130], ((V)("none")), GetC(GetC(D_5339, "c", ref _ic5347[3071]), "mouth", ref _ic5347[3072]), ((V)(1.2)), ((V)("round")), ((V)("round"))), face_5359), ref _ic5347[3073]);
SetC(E_5358, "tout", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[131], _ln[131], ((V)("#ff7f9a")), ((V)("#e0607e")), ((V)(0.3)), ((V)(0D))), face_5359), ref _ic5347[3074]);
wg_5360 = Call(mk_40, V.Undef, ((V)("g")), Lit(ref _sh[132], _ln[132], ((V)("none")), GetC(GetC(D_5339, "c", ref _ic5347[3075]), "whisker", ref _ic5347[3076]), ((V)(0.9)), ((V)("round"))), GetC(pg_5357, "head", ref _ic5347[3077]));
SetC(E_5358, "wh", InvokeC(GetC(D_5339, "whiskers", ref _ic5347[3078]), "map", ref _mc5352[713], Fn((V _arrowThis5751, int _argc5745, V _a5747, V _a5748, V _a5749, V _a5750, V[] _rest5746) => {
return Call(mk_40, V.Undef, ((V)("path")), NewObj(0).V, wg_5360);
}, 0, "", true)), ref _ic5347[3079]);
if (Truthy(GetC(D_5339, "snout", ref _ic5347[3080]))) {
if (Truthy(GetC(GetC(D_5339, "snout", ref _ic5347[3081]), "jaw", ref _ic5347[3082]))) {
SetC(E_5358, "snoutJ", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[133], _ln[133], Call(CF_5356, V.Undef, ((GetC(GetC(GetC(D_5339, "snout", ref _ic5347[3083]), "jaw", ref _ic5347[3084]), "fill", ref _ic5347[3085]) is var _t5752 && Truthy(_t5752) ? _t5752 : GetC(GetC(D_5339, "snout", ref _ic5347[3086]), "fill", ref _ic5347[3087])) is var _t5753 && Truthy(_t5753) ? _t5753 : GetC(GetC(D_5339, "c", ref _ic5347[3088]), "muzzle", ref _ic5347[3089]))), (GetC(GetC(D_5339, "snout", ref _ic5347[3090]), "stroke", ref _ic5347[3091]) is var _t5754 && Truthy(_t5754) ? _t5754 : ((V)("none"))), (GetC(GetC(D_5339, "snout", ref _ic5347[3092]), "sw", ref _ic5347[3093]) is var _t5755 && Truthy(_t5755) ? _t5755 : ((V)(0D)))), GetC(pg_5357, "head", ref _ic5347[3094])), ref _ic5347[3095]);
}
SetC(E_5358, "snout", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[134], _ln[134], Call(CF_5356, V.Undef, (GetC(GetC(D_5339, "snout", ref _ic5347[3096]), "fill", ref _ic5347[3097]) is var _t5756 && Truthy(_t5756) ? _t5756 : GetC(GetC(D_5339, "c", ref _ic5347[3098]), "muzzle", ref _ic5347[3099]))), (GetC(GetC(D_5339, "snout", ref _ic5347[3100]), "stroke", ref _ic5347[3101]) is var _t5757 && Truthy(_t5757) ? _t5757 : ((V)("none"))), (GetC(GetC(D_5339, "snout", ref _ic5347[3102]), "sw", ref _ic5347[3103]) is var _t5758 && Truthy(_t5758) ? _t5758 : ((V)(0D)))), GetC(pg_5357, "head", ref _ic5347[3104])), ref _ic5347[3105]);
SetC(E_5358, "snoutN", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[135], _ln[135], Call(CF_5356, V.Undef, ((GetC(GetC(D_5339, "snout", ref _ic5347[3106]), "nose", ref _ic5347[3107]) is var _t5759 && !Truthy(_t5759) ? _t5759 : GetC(GetC(GetC(D_5339, "snout", ref _ic5347[3108]), "nose", ref _ic5347[3109]), "fill", ref _ic5347[3110])) is var _t5760 && Truthy(_t5760) ? _t5760 : ((V)("#3a2340"))))), GetC(pg_5357, "head", ref _ic5347[3111])), ref _ic5347[3112]);
SetC(E_5358, "snoutH", Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[136], _ln[136], ((V)("#ffffff"))), GetC(pg_5357, "head", ref _ic5347[3113])), ref _ic5347[3114]);
}
SetC(E_5358, "armT", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5352[714], Fn((V _arrowThis5768, int _argc5761, V i_5767, V _a5764, V _a5765, V _a5766, V[] _rest5762) => {
IC[] _ic5769 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[137], _ln[137], ((V)("none")), GetC(GetC(D_5339, "c", ref _ic5769[3115]), "arm", ref _ic5769[3116]), ((V)("round")), ((V)(0D))), GetK(pg_5357, ((V)((Truthy(i_5767) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5347[3117]);
SetC(E_5358, "arms", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5352[715], Fn((V _arrowThis5777, int _argc5770, V i_5776, V _a5773, V _a5774, V _a5775, V[] _rest5771) => {
IC[] _ic5778 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[138], _ln[138], Call(CF_5356, V.Undef, GetC(GetC(D_5339, "c", ref _ic5778[3118]), "armFill", ref _ic5778[3119]))), GetK(pg_5357, ((V)((Truthy(i_5776) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5347[3120]);
if (Truthy((GetC(D_5339, "wing", ref _ic5347[3121]) is var _t5779 && !Truthy(_t5779) ? _t5779 : GetC(GetC(D_5339, "wing", ref _ic5347[3122]), "f", ref _ic5347[3123])))) {
SetC(E_5358, "wingF", InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5352[716], Fn((V _arrowThis5787, int _argc5780, V i_5786, V _a5783, V _a5784, V _a5785, V[] _rest5781) => {
IC[] _ic5788 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[139], _ln[139], ((V)("none")), (GetC(GetC(D_5339, "wing", ref _ic5788[3124]), "fc", ref _ic5788[3125]) is var _t5789 && Truthy(_t5789) ? _t5789 : ((V)("#e8b43a"))), (GetC(GetC(D_5339, "wing", ref _ic5788[3126]), "sw", ref _ic5788[3127]) is var _t5790 && Truthy(_t5790) ? _t5790 : ((V)(0.5))), ((V)("round"))), GetK(pg_5357, ((V)((Truthy(i_5786) ? "armR" : "armL")))));
}, 1, "", true)), ref _ic5347[3128]);
}
SetC(E_5358, "crown", InvokeC((GetC(D_5339, "crown", ref _ic5347[3133]) is var _t5802 && Truthy(_t5802) ? _t5802 : Arr()), "map", ref _mc5352[717], Fn((V _arrowThis5798, int _argc5791, V h_5797, V _a5794, V _a5795, V _a5796, V[] _rest5792) => {
IC[] _ic5799 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[140], _ln[140], Call(CF_5356, V.Undef, GetC(h_5797, "fill", ref _ic5799[3129])), (GetC(h_5797, "stroke", ref _ic5799[3130]) is var _t5800 && Truthy(_t5800) ? _t5800 : ((V)("none"))), (GetC(h_5797, "sw", ref _ic5799[3131]) is var _t5801 && Truthy(_t5801) ? _t5801 : ((V)(0D)))), GetC(pg_5357, "head", ref _ic5799[3132]));
}, 1, "", true)), ref _ic5347[3134]);
SetC(E_5358, "pup", InvokeC((GetC(D_5339, "pup", ref _ic5347[3142]) is var _t5815 && Truthy(_t5815) ? _t5815 : Arr()), "map", ref _mc5352[718], Fn((V _arrowThis5810, int _argc5803, V h_5809, V _a5806, V _a5807, V _a5808, V[] _rest5804) => {
IC[] _ic5811 = _ic;
return Call(mk_40, V.Undef, ((V)("path")), (Truthy((GetC(h_5809, "stroke", ref _ic5811[3139]) is var _t5814 && !Truthy(_t5814) ? _t5814 : (!(Truthy(GetC(h_5809, "fill", ref _ic5811[3140]))) ? V.True : V.False))) ? Lit(ref _sh[141], _ln[141], ((V)("none")), GetC(h_5809, "stroke", ref _ic5811[3135]), (GetC(h_5809, "sw", ref _ic5811[3136]) is var _t5812 && Truthy(_t5812) ? _t5812 : ((V)(1D))), ((V)("round"))) : Lit(ref _sh[142], _ln[142], Call(CF_5356, V.Undef, GetC(h_5809, "fill", ref _ic5811[3137])), (GetC(h_5809, "op", ref _ic5811[3138]) is var _t5813 && Truthy(_t5813) ? _t5813 : ((V)(1D))))), GetC(pg_5357, "pup", ref _ic5811[3141]));
}, 1, "", true)), ref _ic5347[3143]);
if (!(Truthy(GetC(D_5339, "tail", ref _ic5347[3144])))) {
SetC(GetC(GetC(pg_5357, "tail", ref _ic5347[3145]), "style", ref _ic5347[3146]), "display", ((V)("none")), ref _ic5347[3147]);
}
if (SEq(GetC(D_5339, "muzzle", ref _ic5347[3148]), V.Null)) {
SetC(GetC(GetC(E_5358, "muzzle", ref _ic5347[3149]), "style", ref _ic5347[3150]), "display", ((V)("none")), ref _ic5347[3151]);
}
if (SEq(GetC(D_5339, "nose", ref _ic5347[3152]), V.Null)) {
SetC(GetC(GetC(E_5358, "nose", ref _ic5347[3153]), "style", ref _ic5347[3154]), "display", ((V)("none")), ref _ic5347[3155]);
}
SetC(E_5358, "clip", InvokeC(svg_5344, "querySelector", ref _mc5352[719], ((V)(JsStrBuf.Begin().S("#fc").V(u_5340).S(" path").End()))), ref _ic5347[3156]);
SetC(I_5342, "fxG", Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, svg_5344), ref _ic5347[3157]);
{ V _t5816 = (GetC(D_5339, "tail", ref _ic5347[3158]) is var _t5817 && Truthy(_t5817) ? _t5817 : Arr(Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D))), Arr(((V)(50D)), ((V)(85D)))));
{ V _t5818 = ListOf(_t5816);
{ V _t5819 = GetIdx(_t5818, 0D);
t0_5361 = _t5819; }
{ V _t5820 = GetIdx(_t5818, 1D);
t1_5362 = _t5820; }
{ V _t5821 = GetIdx(_t5818, 2D);
t2_5363 = _t5821; }
{ V _t5822 = GetIdx(_t5818, 3D);
t3_5364 = _t5822; }
} }
cub_5365 = Fn((V _arrowThis5834, int _argc5823, V a_5829, V b_5830, V c_5831, V d_5832, V[] _rest5824) => {
double m_5835 = 0;
V t_5833 = default;
t_5833 = (_argc5823 > 4 ? _rest5824[0] : V.Undef);
m_5835 = (1D - ToNum(t_5833));
return ((V)(((((((m_5835 * m_5835) * m_5835) * ToNum(a_5829)) + ((((3D * m_5835) * m_5835) * ToNum(t_5833)) * ToNum(b_5830))) + ((((3D * m_5835) * ToNum(t_5833)) * ToNum(t_5833)) * ToNum(c_5831))) + (((ToNum(t_5833) * ToNum(t_5833)) * ToNum(t_5833)) * ToNum(d_5832)))));
return default;
}, 5, "", true);
SetC(I_5342, "furH", (Truthy(GetC(D_5339, "headD", ref _ic5347[3161])) ? Call(furRing_30, V.Undef, GetC(D_5339, "headD", ref _ic5347[3159]), GetC(D_5339, "head", ref _ic5347[3160])) : V.Null), ref _ic5347[3162]);
SetC(I_5342, "furB", (Truthy((GetC(D_5339, "bodyD", ref _ic5347[3165]) is var _t5836 && !Truthy(_t5836) ? _t5836 : (!(Truthy(GetC(D_5339, "body3", ref _ic5347[3166]))) ? V.True : V.False))) ? Call(furRing_30, V.Undef, GetC(D_5339, "bodyD", ref _ic5347[3163]), GetC(D_5339, "body", ref _ic5347[3164])) : V.Null), ref _ic5347[3167]);
SetC(I_5342, "RG", Lit(ref _sh[152], _ln[152], (Truthy(GetC(D_5339, "bodyD", ref _ic5347[3173])) ? Call(parsePath_26, V.Undef, GetC(D_5339, "bodyD", ref _ic5347[3168])) : Call(ellS_27, V.Undef, GetI(GetC(D_5339, "body", ref _ic5347[3169]), 0), GetI(GetC(D_5339, "body", ref _ic5347[3170]), 1), GetI(GetC(D_5339, "body", ref _ic5347[3171]), 2), GetI(GetC(D_5339, "body", ref _ic5347[3172]), 3), ((V)(0D)), ((V)(16D)))), (Truthy(GetC(D_5339, "headD", ref _ic5347[3180])) ? Call(parsePath_26, V.Undef, GetC(D_5339, "headD", ref _ic5347[3174])) : Call(ellS_27, V.Undef, GetI(GetC(D_5339, "head", ref _ic5347[3175]), 0), GetI(GetC(D_5339, "head", ref _ic5347[3176]), 1), GetI(GetC(D_5339, "head", ref _ic5347[3177]), 2), (GetI(GetC(D_5339, "head", ref _ic5347[3178]), 3) is var _t5837 && Truthy(_t5837) ? _t5837 : GetI(GetC(D_5339, "head", ref _ic5347[3179]), 2)), ((V)(0D)), ((V)(16D)))), (SEq(GetC(D_5339, "muzzle", ref _ic5347[3182]), V.Null) ? Arr() : CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread(InvokeC((GetC(D_5339, "muzzle", ref _ic5347[3181]) is var _t5838 && Truthy(_t5838) ? _t5838 : Arr(((V)(50D)), ((V)(57D)), ((V)(16D)), ((V)(10D)))), "slice", ref _mc5352[720], ((V)(0D)), ((V)(4D)))).Add(((V)(0D))).Add(((V)(12D))).V)), (Truthy(GetC(D_5339, "mane", ref _ic5347[3185])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5339, "mane", ref _ic5347[3183]), "d", ref _ic5347[3184])) : V.Null), (Truthy((GetC(D_5339, "mane", ref _ic5347[3192]) is var _t5936 && !Truthy(_t5936) ? _t5936 : GetC(GetC(D_5339, "mane", ref _ic5347[3193]), "spiky", ref _ic5347[3194]))) ? Call(Fn((V _arrowThis5845, int _argc5839, V _a5841, V _a5842, V _a5843, V _a5844, V[] _rest5840) => {
MC[] _mc5866 = _mc;
IC[] _ic5856 = _ic;
V C_5846 = default;
V P_5847 = default;
double avg_5848 = 0;
V tips_5849 = default;
V vals_5850 = default;
double rt_5851 = 0;
double rb_5852 = 0;
V n_5853 = default;
V th_5854 = default;
V list_5855 = default;
C_5846 = (GetC(GetC(D_5339, "mane", ref _ic5856[3186]), "c", ref _ic5856[3187]) is var _t5857 && Truthy(_t5857) ? _t5857 : Arr(GetI(GetC(D_5339, "head", ref _ic5856[3188]), 0), GetI(GetC(D_5339, "head", ref _ic5856[3189]), 1)));
P_5847 = InvokeC(Call(flat_34, V.Undef, Call(parsePath_26, V.Undef, GetC(GetC(D_5339, "mane", ref _ic5856[3190]), "d", ref _ic5856[3191])), ((V)(1D))), "map", ref _mc5866[721], FnTup((V _arrowThis5865, int _argc5858, V p_5864, V _a5861, V _a5862, V _a5863, V[] _rest5859) => {
return new Tup(((V)(FdLibm.Atan2((ToNum(GetI(p_5864, 1)) - ToNum(GetI(C_5846, 1))), (ToNum(GetI(p_5864, 0)) - ToNum(GetI(C_5846, 0)))))), ((V)(Hypot((ToNum(GetI(p_5864, 0)) - ToNum(GetI(C_5846, 0))), (ToNum(GetI(p_5864, 1)) - ToNum(GetI(C_5846, 1)))))));
}, 1, "", true));
avg_5848 = (ToNum(InvokeC(P_5847, "reduce", ref _mc5866[722], Fn((V _arrowThis5875, int _argc5867, V a_5873, V q_5874, V _a5871, V _a5872, V[] _rest5868) => {
return Add(a_5873, GetI(q_5874, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_5847)));
tips_5849 = InvokeC(P_5847, "filter", ref _mc5866[723], Fn((V _arrowThis5883, int _argc5876, V q_5882, V _a5879, V _a5880, V _a5881, V[] _rest5877) => {
return (GtN(GetI(q_5882, 1), avg_5848) ? V.True : V.False);
}, 1, "", true));
vals_5850 = InvokeC(P_5847, "filter", ref _mc5866[724], Fn((V _arrowThis5891, int _argc5884, V q_5890, V _a5887, V _a5888, V _a5889, V[] _rest5885) => {
return (LeN(GetI(q_5890, 1), avg_5848) ? V.True : V.False);
}, 1, "", true));
rt_5851 = (ToNum(InvokeC(tips_5849, "reduce", ref _mc5866[725], Fn((V _arrowThis5900, int _argc5892, V a_5898, V q_5899, V _a5896, V _a5897, V[] _rest5893) => {
return Add(a_5898, GetI(q_5899, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(tips_5849)));
rb_5852 = (ToNum(InvokeC(vals_5850, "reduce", ref _mc5866[726], Fn((V _arrowThis5909, int _argc5901, V a_5907, V q_5908, V _a5905, V _a5906, V[] _rest5902) => {
return Add(a_5907, GetI(q_5908, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(vals_5850)));
n_5853 = GetLen(tips_5849);
th_5854 = InvokeC(tips_5849, "map", ref _mc5866[727], Fn((V _arrowThis5917, int _argc5910, V q_5916, V _a5913, V _a5914, V _a5915, V[] _rest5911) => {
return GetI(q_5916, 0);
}, 1, "", true));
list_5855 = Arr();
InvokeC(Arr(Arr(((V)(90D)), ((V)(1D)), ((V)(0D))), Arr(((V)(58D)), ((V)(0.8)), ((V)(0.5))), Arr(((V)(28D)), ((V)(0.45)), ((V)(0D)))), "forEach", ref _mc5866[729], Fn((V _arrowThis5931, int _argc5918, V _a5920, V _a5921, V _a5922, V _a5923, V[] _rest5919) => {
MC[] _mc5935 = _mc;
double m_5932 = 0;
V tq_5926 = default;
V f_5928 = default;
V off_5930 = default;
{ V _t5924 = ListOf(_a5920);
{ V _t5925 = GetIdx(_t5924, 0D);
tq_5926 = _t5925; }
{ V _t5927 = GetIdx(_t5924, 1D);
f_5928 = _t5927; }
{ V _t5929 = GetIdx(_t5924, 2D);
off_5930 = _t5929; }
}
m_5932 = Max(3D, Round((ToNum(n_5853) * ToNum(f_5928))));
{
double k_5933 = 0;
k_5933 = 0D;
while (true) {
if (!((k_5933 < m_5932))) break;
PushC(list_5855, ref _mc5935[728], Lit(ref _sh[143], _ln[143], ((V)((ToNum(tq_5926) * D2R_11))), Add(((V)(((ToNum(Add(((V)(k_5933)), off_5930)) / m_5932) * TAU_12))), (SEqN(f_5928, 1D) ? GetI(th_5854, 0) : ((V)(0D))))));
k_5933++;
}
}
return default;
}, 1, "", true));
PushC(list_5855, ref _mc5866[730], Lit(ref _sh[144], _ln[144], ((V)(0D)), ((V)(0D))));
return Lit(ref _sh[145], _ln[145], C_5846, ((V)(rt_5851)), ((V)(rb_5852)), ((V)(((rb_5852 * FdLibm.Sin((System.Math.PI / ToNum(n_5853)))) * 1.05))), list_5855);
return default;
}, 0, "", true), V.Undef) : V.Null), InvokeC((GetC(D_5339, "headExtra", ref _ic5347[3196]) is var _t5946 && Truthy(_t5946) ? _t5946 : Arr()), "map", ref _mc5352[731], Fn((V _arrowThis5944, int _argc5937, V h_5943, V _a5940, V _a5941, V _a5942, V[] _rest5938) => {
IC[] _ic5945 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_5943, "d", ref _ic5945[3195]));
}, 1, "", true)), InvokeC((GetC(D_5339, "crown", ref _ic5347[3198]) is var _t5956 && Truthy(_t5956) ? _t5956 : Arr()), "map", ref _mc5352[732], Fn((V _arrowThis5954, int _argc5947, V h_5953, V _a5950, V _a5951, V _a5952, V[] _rest5948) => {
IC[] _ic5955 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_5953, "d", ref _ic5955[3197]));
}, 1, "", true)), InvokeC((GetC(D_5339, "pup", ref _ic5347[3200]) is var _t5966 && Truthy(_t5966) ? _t5966 : Arr()), "map", ref _mc5352[733], Fn((V _arrowThis5964, int _argc5957, V h_5963, V _a5960, V _a5961, V _a5962, V[] _rest5958) => {
IC[] _ic5965 = _ic;
return Call(parsePath_26, V.Undef, GetC(h_5963, "d", ref _ic5965[3199]));
}, 1, "", true)), (SEq(GetC(D_5339, "nose", ref _ic5347[3202]), V.Null) ? Arr() : CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread((GetC(D_5339, "nose", ref _ic5347[3201]) is var _t5967 && Truthy(_t5967) ? _t5967 : Arr(((V)(50D)), ((V)(54D)), ((V)(2.6)), ((V)(1.8))))).Add(((V)(0D))).Add(((V)(8D))).V)), (Truthy(GetC(D_5339, "noseHL", ref _ic5347[3204])) ? CallSpread(ellS_27, V.Undef, new ArrBuilder().Spread(GetC(D_5339, "noseHL", ref _ic5347[3203])).Add(((V)(0D))).Add(((V)(6D))).V) : V.Null), (Truthy(GetC(D_5339, "bellyD", ref _ic5347[3212])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5339, "bellyD", ref _ic5347[3205]), "d", ref _ic5347[3206])) : (Truthy(GetC(D_5339, "belly", ref _ic5347[3211])) ? Call(ellS_27, V.Undef, GetI(GetC(D_5339, "belly", ref _ic5347[3207]), 0), GetI(GetC(D_5339, "belly", ref _ic5347[3208]), 1), GetI(GetC(D_5339, "belly", ref _ic5347[3209]), 2), GetI(GetC(D_5339, "belly", ref _ic5347[3210]), 3), ((V)(0D)), ((V)(12D))) : V.Null)), (Truthy(GetC(D_5339, "collar", ref _ic5347[3215])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5339, "collar", ref _ic5347[3213]), "d", ref _ic5347[3214])) : V.Null), InvokeC((GetC(D_5339, "faceExtra", ref _ic5347[3217]) is var _t5977 && Truthy(_t5977) ? _t5977 : Arr()), "map", ref _mc5352[734], Fn((V _arrowThis5975, int _argc5968, V fe_5974, V _a5971, V _a5972, V _a5973, V[] _rest5969) => {
IC[] _ic5976 = _ic;
return Call(parsePath_26, V.Undef, GetC(fe_5974, "d", ref _ic5976[3216]));
}, 1, "", true)), InvokeC((GetC(D_5339, "faceExtra", ref _ic5347[3225]) is var _t6012 && Truthy(_t6012) ? _t6012 : Arr()), "map", ref _mc5352[737], Fn((V _arrowThis5985, int _argc5978, V fe_5984, V _a5981, V _a5982, V _a5983, V[] _rest5979) => {
MC[] _mc6002 = _mc;
IC[] _ic6001 = _ic;
V P_5986 = default;
V hx_5987 = default;
V hy_5988 = default;
V rx_5989 = default;
V ry_5990 = default;
P_5986 = InvokeC(Call(parsePath_26, V.Undef, GetC(fe_5984, "d", ref _ic6001[3219])), "flatMap", ref _mc6002[735], Fn((V _arrowThis5998, int _argc5991, V g_5997, V _a5994, V _a5995, V _a5996, V[] _rest5992) => {
IC[] _ic5999 = _ic;
return (GetC(g_5997, "p", ref _ic5999[3218]) is var _t6000 && Truthy(_t6000) ? _t6000 : Arr());
}, 1, "", true));
hx_5987 = GetI(GetC(D_5339, "head", ref _ic6001[3220]), 0);
hy_5988 = GetI(GetC(D_5339, "head", ref _ic6001[3221]), 1);
rx_5989 = GetI(GetC(D_5339, "head", ref _ic6001[3222]), 2);
ry_5990 = (GetI(GetC(D_5339, "head", ref _ic6001[3223]), 3) is var _t6003 && Truthy(_t6003) ? _t6003 : GetI(GetC(D_5339, "head", ref _ic6001[3224]), 2));
return InvokeC(P_5986, "some", ref _mc6002[736], Fn((V _arrowThis6011, int _argc6004, V p_6010, V _a6007, V _a6008, V _a6009, V[] _rest6005) => {
return (((Pow(((ToNum(GetI(p_6010, 0)) - ToNum(hx_5987)) / ToNum(rx_5989)), 2D) + Pow(((ToNum(GetI(p_6010, 1)) - ToNum(hy_5988)) / ToNum(ry_5990)), 2D)) > 0.8) ? V.True : V.False);
}, 1, "", true));
return default;
}, 1, "", true)), InvokeC((GetC(D_5339, "faceExtra", ref _ic5347[3228]) is var _t6052 && Truthy(_t6052) ? _t6052 : Arr()), "map", ref _mc5352[741], FnTup((V _arrowThis6020, int _argc6013, V fe_6019, V _a6016, V _a6017, V _a6018, V[] _rest6014) => {
MC[] _mc6033 = _mc;
IC[] _ic6032 = _ic;
V P_6021 = default;
P_6021 = InvokeC(Call(parsePath_26, V.Undef, GetC(fe_6019, "d", ref _ic6032[3227])), "flatMap", ref _mc6033[738], Fn((V _arrowThis6029, int _argc6022, V g_6028, V _a6025, V _a6026, V _a6027, V[] _rest6023) => {
IC[] _ic6030 = _ic;
return (GetC(g_6028, "p", ref _ic6030[3226]) is var _t6031 && Truthy(_t6031) ? _t6031 : Arr());
}, 1, "", true));
return new Tup(((V)((ToNum(InvokeC(P_6021, "reduce", ref _mc6033[739], Fn((V _arrowThis6042, int _argc6034, V a_6040, V p_6041, V _a6038, V _a6039, V[] _rest6035) => {
return Add(a_6040, GetI(p_6041, 0));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_6021))))), ((V)((ToNum(InvokeC(P_6021, "reduce", ref _mc6033[740], Fn((V _arrowThis6051, int _argc6043, V a_6049, V p_6050, V _a6047, V _a6048, V[] _rest6044) => {
return Add(a_6049, GetI(p_6050, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(P_6021))))));
return default;
}, 1, "", true)), InvokeC(GetC(D_5339, "feet", ref _ic5347[3229]), "map", ref _mc5352[742], Fn((V _arrowThis6064, int _argc6053, V _a6055, V _a6056, V _a6057, V _a6058, V[] _rest6054) => {
V x_6061 = default;
V y_6063 = default;
{ V _t6059 = ListOf(_a6055);
{ V _t6060 = GetIdx(_t6059, 0D);
x_6061 = _t6060; }
{ V _t6062 = GetIdx(_t6059, 1D);
y_6063 = _t6062; }
}
return Lit(ref _sh[146], _ln[146], x_6061, y_6063);
}, 1, "", true)), (Truthy(GetC(D_5339, "web", ref _ic5347[3232])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5339, "web", ref _ic5347[3230]), "d", ref _ic5347[3231])) : V.Null), (Truthy(GetC(D_5339, "wing", ref _ic5347[3235])) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5339, "wing", ref _ic5347[3233]), "d", ref _ic5347[3234])) : V.Null), (Truthy((GetC(D_5339, "wing", ref _ic5347[3238]) is var _t6065 && !Truthy(_t6065) ? _t6065 : GetC(GetC(D_5339, "wing", ref _ic5347[3239]), "f", ref _ic5347[3240]))) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5339, "wing", ref _ic5347[3236]), "f", ref _ic5347[3237])) : V.Null), (Truthy((GetC(D_5339, "web", ref _ic5347[3243]) is var _t6066 && !Truthy(_t6066) ? _t6066 : GetC(GetC(D_5339, "web", ref _ic5347[3244]), "toes", ref _ic5347[3245]))) ? Call(parsePath_26, V.Undef, GetC(GetC(D_5339, "web", ref _ic5347[3241]), "toes", ref _ic5347[3242])) : V.Null), InvokeC(GetC(D_5339, "ears", ref _ic5347[3255]), "map", ref _mc5352[743], Fn((V _arrowThis6074, int _argc6067, V e_6073, V _a6070, V _a6071, V _a6072, V[] _rest6068) => {
IC[] _ic6079 = _ic;
double vx_6075 = 0;
double vy_6076 = 0;
double len_6077 = 0;
V q_6078 = default;
vx_6075 = (ToNum(GetI(GetC(e_6073, "tip", ref _ic6079[3246]), 0)) - ToNum(GetI(GetC(e_6073, "pivot", ref _ic6079[3247]), 0)));
vy_6076 = (ToNum(GetI(GetC(e_6073, "tip", ref _ic6079[3248]), 1)) - ToNum(GetI(GetC(e_6073, "pivot", ref _ic6079[3249]), 1)));
len_6077 = Hypot(vx_6075, vy_6076);
q_6078 = Object_assign(NewObj(0).V, e_6073, Lit(ref _sh[147], _ln[147], Call(parsePath_26, V.Undef, GetC(e_6073, "d", ref _ic6079[3250])), (Truthy(GetC(e_6073, "inner", ref _ic6079[3252])) ? Call(parsePath_26, V.Undef, GetC(e_6073, "inner", ref _ic6079[3251])) : V.Null), ((V)((vx_6075 / len_6077))), ((V)((vy_6076 / len_6077))), ((V)(len_6077))));
SetC(q_6078, "S", Call(earSec_39, V.Undef, q_6078, Call(flat_34, V.Undef, GetC(q_6078, "o", ref _ic6079[3253]), ((V)(14D)))), ref _ic6079[3254]);
return q_6078;
return default;
}, 1, "", true)), InvokeC(GetC(D_5339, "arms", ref _ic5347[3261]), "map", ref _mc5352[744], Fn((V _arrowThis6087, int _argc6080, V a_6086, V _a6083, V _a6084, V _a6085, V[] _rest6081) => {
IC[] _ic6088 = _ic;
return Object_assign(NewObj(0).V, a_6086, Lit(ref _sh[148], _ln[148], Call(ellS_27, V.Undef, GetI(GetC(a_6086, "e", ref _ic6088[3256]), 0), GetI(GetC(a_6086, "e", ref _ic6088[3257]), 1), GetI(GetC(a_6086, "e", ref _ic6088[3258]), 2), GetI(GetC(a_6086, "e", ref _ic6088[3259]), 3), GetI(GetC(a_6086, "e", ref _ic6088[3260]), 4), ((V)(8D)))));
}, 1, "", true)), (Truthy((GetC(D_5339, "tail3", ref _ic5347[3265]) is var _t6161 && !Truthy(_t6161) ? _t6161 : (GtN(GetLen(GetC(D_5339, "tail3", ref _ic5347[3266])), 4D) ? V.True : V.False))) ? Call(Fn((V _arrowThis6095, int _argc6089, V _a6091, V _a6092, V _a6093, V _a6094, V[] _rest6090) => {
IC[] _ic6100 = _ic;
V Q_6096 = default;
double m_6097 = 0;
double n_6098 = 0;
V cr_6099 = default;
Q_6096 = GetC(D_5339, "tail3", ref _ic6100[3262]);
m_6097 = (ToNum(GetLen(Q_6096)) - 1D);
n_6098 = (m_6097 * 4D);
cr_6099 = Fn((V _arrowThis6112, int _argc6101, V p0_6107, V p1_6108, V p2_6109, V p3_6110, V[] _rest6102) => {
V t_6111 = default;
t_6111 = (_argc6101 > 4 ? _rest6102[0] : V.Undef);
return ((V)((0.5 * ((((2D * ToNum(p1_6108)) + ((ToNum(p2_6109) - ToNum(p0_6107)) * ToNum(t_6111))) + ((((((2D * ToNum(p0_6107)) - (5D * ToNum(p1_6108))) + (4D * ToNum(p2_6109))) - ToNum(p3_6110)) * ToNum(t_6111)) * ToNum(t_6111))) + (((ToNum(Add(((V)((((3D * ToNum(p1_6108)) - ToNum(p0_6107)) - (3D * ToNum(p2_6109))))), p3_6110)) * ToNum(t_6111)) * ToNum(t_6111)) * ToNum(t_6111))))));
}, 5, "", true);
return Array_from(Lit(ref _sh[149], _ln[149], ((V)((n_6098 + 1D)))), Fn((V _arrowThis6121, int _argc6113, V __6119, V i_6120, V _a6117, V _a6118, V[] _rest6114) => {
double u_6122 = 0;
double j_6123 = 0;
double t_6124 = 0;
V A_6125 = default;
V B_6126 = default;
V C_6127 = default;
V E2_6128 = default;
u_6122 = Min((ToNum(i_6120) / 4D), (m_6097 - 0.000001));
j_6123 = System.Math.Floor(u_6122);
t_6124 = (u_6122 - j_6123);
A_6125 = GetIdx(Q_6096, Max(0D, (j_6123 - 1D)));
B_6126 = GetIdx(Q_6096, j_6123);
C_6127 = GetIdx(Q_6096, (j_6123 + 1D));
E2_6128 = GetIdx(Q_6096, Min(m_6097, (j_6123 + 2D)));
return Arr(Call(cr_6099, V.Undef, GetI(A_6125, 0), GetI(B_6126, 0), GetI(C_6127, 0), GetI(E2_6128, 0), ((V)(t_6124))), Call(cr_6099, V.Undef, GetI(A_6125, 1), GetI(B_6126, 1), GetI(C_6127, 1), GetI(E2_6128, 1), ((V)(t_6124))), ((V)((ToNum(i_6120) / n_6098))), Call(cr_6099, V.Undef, GetI(A_6125, 2), GetI(B_6126, 2), GetI(C_6127, 2), GetI(E2_6128, 2), ((V)(t_6124))));
return default;
}, 2, "", true));
return default;
}, 0, "", true), V.Undef) : (Truthy(GetC(D_5339, "tail3", ref _ic5347[3264])) ? Array_from(Lit(ref _sh[150], _ln[150], ((V)(16D))), Fn((V _arrowThis6137, int _argc6129, V __6135, V i_6136, V _a6133, V _a6134, V[] _rest6130) => {
IC[] _ic6144 = _ic;
double s_6138 = 0;
V a_6139 = default;
V b_6140 = default;
V c_6141 = default;
V d_6142 = default;
s_6138 = (ToNum(i_6136) / 15D);
{ V _t6143 = GetC(D_5339, "tail3", ref _ic6144[3263]);
{ V _t6145 = ListOf(_t6143);
{ V _t6146 = GetIdx(_t6145, 0D);
a_6139 = _t6146; }
{ V _t6147 = GetIdx(_t6145, 1D);
b_6140 = _t6147; }
{ V _t6148 = GetIdx(_t6145, 2D);
c_6141 = _t6148; }
{ V _t6149 = GetIdx(_t6145, 3D);
d_6142 = _t6149; }
} }
return Arr(Call(cub_5365, V.Undef, GetI(a_6139, 0), GetI(b_6140, 0), GetI(c_6141, 0), GetI(d_6142, 0), ((V)(s_6138))), Call(cub_5365, V.Undef, GetI(a_6139, 1), GetI(b_6140, 1), GetI(c_6141, 1), GetI(d_6142, 1), ((V)(s_6138))), ((V)(s_6138)), Call(cub_5365, V.Undef, GetI(a_6139, 2), GetI(b_6140, 2), GetI(c_6141, 2), GetI(d_6142, 2), ((V)(s_6138))));
return default;
}, 2, "", true)) : Array_from(Lit(ref _sh[151], _ln[151], ((V)(14D))), Fn((V _arrowThis6158, int _argc6150, V __6156, V i_6157, V _a6154, V _a6155, V[] _rest6151) => {
double s_6159 = 0;
double ins_6160 = 0;
s_6159 = (ToNum(i_6157) / 13D);
ins_6160 = ((1D - H402((s_6159 / 0.18))) * 3.2);
return Arr(((V)((ToNum(Call(cub_5365, V.Undef, GetI(t0_5361, 0), GetI(t1_5362, 0), GetI(t2_5363, 0), GetI(t3_5364, 0), ((V)(s_6159)))) - ins_6160))), Add(Call(cub_5365, V.Undef, GetI(t0_5361, 1), GetI(t1_5362, 1), GetI(t2_5363, 1), GetI(t3_5364, 1), ((V)(s_6159))), ((V)((ins_6160 * 0.25)))), ((V)(s_6159)), ((V)(((-9D) - (9D * Pow(s_6159, 0.9))))));
return default;
}, 2, "", true)))), Call(parsePath_26, V.Undef, GetC(D_5339, "stripes", ref _ic5347[3267])), Call(parsePath_26, V.Undef, GetC(D_5339, "back", ref _ic5347[3268])), InvokeC(GetC(D_5339, "whiskers", ref _ic5347[3269]), "map", ref _mc5352[745], parsePath_26), InvokeC((GetC(D_5339, "tufts", ref _ic5347[3271]) is var _t6171 && Truthy(_t6171) ? _t6171 : Arr()), "map", ref _mc5352[746], Fn((V _arrowThis6169, int _argc6162, V t_6168, V _a6165, V _a6166, V _a6167, V[] _rest6163) => {
IC[] _ic6170 = _ic;
return Call(parsePath_26, V.Undef, GetC(t_6168, "d", ref _ic6170[3270]));
}, 1, "", true)), InvokeC((GetC(D_5339, "crest", ref _ic5347[3273]) is var _t6181 && Truthy(_t6181) ? _t6181 : Arr()), "map", ref _mc5352[747], Fn((V _arrowThis6179, int _argc6172, V c_6178, V _a6175, V _a6176, V _a6177, V[] _rest6173) => {
IC[] _ic6180 = _ic;
return Call(parsePath_26, V.Undef, GetC(c_6178, "d", ref _ic6180[3272]));
}, 1, "", true))), ref _ic5347[3274]);
if (Truthy(((GetC(D_5339, "mane", ref _ic5347[3275]) is var _t6182 && !Truthy(_t6182) ? _t6182 : GetC(GetC(D_5339, "mane", ref _ic5347[3276]), "hog", ref _ic5347[3277])) is var _t6183 && !Truthy(_t6183) ? _t6183 : GetC(GetC(GetC(D_5339, "mane", ref _ic5347[3278]), "hog", ref _ic5347[3279]), "coat", ref _ic5347[3280])))) {
V K_6184 = default;
V CT_6185 = default;
V HF_6186 = default;
V sa_6187 = default;
V pool_6188 = default;
V mB_6189 = default;
V back_6190 = default;
V mBF_6191 = default;
V bodyF_6192 = default;
V mHF_6193 = default;
V headF_6194 = default;
K_6184 = SetC(GetC(I_5342, "RG", ref _ic5347[3281]), "coat", Call(coatBuild_74, V.Undef, D_5339), ref _ic5347[3282]);
CT_6185 = GetC(GetC(GetC(D_5339, "mane", ref _ic5347[3283]), "hog", ref _ic5347[3284]), "coat", ref _ic5347[3285]);
HF_6186 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5340).S(")").End()));
sa_6187 = Lit(ref _sh[153], _ln[153], HF_6186, ((GetC(CT_6185, "stroke", ref _ic5347[3286]) is var _t6195 && Truthy(_t6195) ? _t6195 : GetC(GetC(D_5339, "mane", ref _ic5347[3287]), "stroke", ref _ic5347[3288])) is var _t6196 && Truthy(_t6196) ? _t6196 : ((V)("none"))), (!GetC(CT_6185, "sw", ref _ic5347[3292]).IsNullish ? GetC(CT_6185, "sw", ref _ic5347[3289]) : (GetC(GetC(D_5339, "mane", ref _ic5347[3290]), "sw", ref _ic5347[3291]) is var _t6197 && Truthy(_t6197) ? _t6197 : ((V)(0D)))), ((V)("round")), ((V)("round")));
pool_6188 = Fn((V _arrowThis6206, int _argc6198, V par_6204, V n_6205, V _a6202, V _a6203, V[] _rest6199) => {
return Array_from(Lit(ref _sh[154], _ln[154], n_6205), Fn((V _arrowThis6213, int _argc6207, V _a6209, V _a6210, V _a6211, V _a6212, V[] _rest6208) => {
IC[] _ic6215 = _ic;
V g_6214 = default;
g_6214 = Call(mk_40, V.Undef, ((V)("g")), NewObj(0).V, par_6204);
Call(mk_40, V.Undef, ((V)("path")), sa_6187, g_6214);
Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[155], _ln[155], (GetC(CT_6185, "tip", ref _ic6215[3293]) is var _t6216 && Truthy(_t6216) ? _t6216 : ((V)("#f3e2c4"))), ((V)("none"))), g_6214);
return g_6214;
return default;
}, 0, "", true));
}, 2, "", true);
SetC(GetC(GetC(E_5358, "mane", ref _ic5347[3294]), "style", ref _ic5347[3295]), "display", ((V)("none")), ref _ic5347[3296]);
mB_6189 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[156], _ln[156], HF_6186), GetC(pg_5357, "mane", ref _ic5347[3297]));
back_6190 = Call(pool_6188, V.Undef, GetC(pg_5357, "mane", ref _ic5347[3298]), GetLen(GetC(K_6184, "sp", ref _ic5347[3299])));
mBF_6191 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[157], _ln[157], HF_6186), GetC(pg_5357, "coatB", ref _ic5347[3300]));
bodyF_6192 = Call(pool_6188, V.Undef, GetC(pg_5357, "coatB", ref _ic5347[3301]), GetC(K_6184, "nB", ref _ic5347[3302]));
mHF_6193 = Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[158], _ln[158], HF_6186), GetC(pg_5357, "maneF", ref _ic5347[3303]));
headF_6194 = Call(pool_6188, V.Undef, GetC(pg_5357, "maneF", ref _ic5347[3304]), GetC(K_6184, "nH", ref _ic5347[3305]));
SetC(E_5358, "coat", Lit(ref _sh[159], _ln[159], mB_6189, back_6190, mBF_6191, bodyF_6192, mHF_6193, headF_6194), ref _ic5347[3306]);
} else {
if (Truthy((GetC(D_5339, "mane", ref _ic5347[3307]) is var _t6217 && !Truthy(_t6217) ? _t6217 : GetC(GetC(D_5339, "mane", ref _ic5347[3308]), "hog", ref _ic5347[3309])))) {
V n_6218 = default;
V HF_6219 = default;
V sa_6220 = default;
V pool_6221 = default;
SetC(GetC(I_5342, "RG", ref _ic5347[3310]), "hog", Call(hogBuild_75, V.Undef, D_5339), ref _ic5347[3311]);
n_6218 = GetLen(GetC(GetC(GetC(I_5342, "RG", ref _ic5347[3312]), "hog", ref _ic5347[3313]), "sp", ref _ic5347[3314]));
HF_6219 = ((V)(JsStrBuf.Begin().S("url(#hg").V(u_5340).S(")").End()));
sa_6220 = Lit(ref _sh[160], _ln[160], HF_6219, (GetC(GetC(D_5339, "mane", ref _ic5347[3315]), "stroke", ref _ic5347[3316]) is var _t6222 && Truthy(_t6222) ? _t6222 : ((V)("none"))), (GetC(GetC(D_5339, "mane", ref _ic5347[3317]), "sw", ref _ic5347[3318]) is var _t6223 && Truthy(_t6223) ? _t6223 : ((V)(0D))), ((V)("round")), ((V)("round")));
pool_6221 = Fn((V _arrowThis6231, int _argc6224, V par_6230, V _a6227, V _a6228, V _a6229, V[] _rest6225) => {
return Array_from(Lit(ref _sh[161], _ln[161], n_6218), Fn((V _arrowThis6238, int _argc6232, V _a6234, V _a6235, V _a6236, V _a6237, V[] _rest6233) => {
return Call(mk_40, V.Undef, ((V)("path")), sa_6220, par_6230);
}, 0, "", true));
}, 1, "", true);
SetC(GetC(GetC(E_5358, "mane", ref _ic5347[3319]), "style", ref _ic5347[3320]), "display", ((V)("none")), ref _ic5347[3321]);
SetC(E_5358, "hog", Lit(ref _sh[164], _ln[164], Call(pool_6221, V.Undef, GetC(pg_5357, "mane", ref _ic5347[3322])), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[162], _ln[162], HF_6219), GetC(pg_5357, "mane", ref _ic5347[3323])), Call(pool_6221, V.Undef, GetC(pg_5357, "mane", ref _ic5347[3324])), Call(mk_40, V.Undef, ((V)("path")), Lit(ref _sh[163], _ln[163], HF_6219), GetC(pg_5357, "maneF", ref _ic5347[3325])), Call(pool_6221, V.Undef, GetC(pg_5357, "maneF", ref _ic5347[3326]))), ref _ic5347[3327]);
}
}
}
loc_5345 = Fn((V _arrowThis6246, int _argc6239, V e_6245, V _a6242, V _a6243, V _a6244, V[] _rest6240) => {
MC[] _mc6248 = _mc;
IC[] _ic6249 = _ic;
V r_6247 = default;
r_6247 = InvokeC(wrap_5343, "getBoundingClientRect", ref _mc6248[748]);
return Lit(ref _sh[165], _ln[165], r_6247, ((V)((((ToNum(GetC(e_6245, "clientX", ref _ic6249[3328])) - ToNum(GetC(r_6247, "left", ref _ic6249[3329]))) / ToNum(GetC(r_6247, "width", ref _ic6249[3330]))) * 100D))), ((V)((((ToNum(GetC(e_6245, "clientY", ref _ic6249[3331])) - ToNum(GetC(r_6247, "top", ref _ic6249[3332]))) / ToNum(GetC(r_6247, "height", ref _ic6249[3333]))) * 100D))));
return default;
}, 1, "", true);
InvokeC(wrap_5343, "addEventListener", ref _mc5352[749], ((V)("pointermove")), Fn((V _arrowThis6257, int _argc6250, V e_6256, V _a6253, V _a6254, V _a6255, V[] _rest6251) => {
IC[] _ic6259 = _ic;
V p_6258 = default;
p_6258 = Call(loc_5345, V.Undef, e_6256);
SetC(I_5342, "ptr", Lit(ref _sh[166], _ln[166], ((V)(H404(((ToNum(GetC(p_6258, "x", ref _ic6259[3334])) - 50D) / 42D), (-1D), 1D))), ((V)(H404(((ToNum(GetC(p_6258, "y", ref _ic6259[3335])) - 46D) / 42D), (-1D), 1D)))), ref _ic6259[3336]);
if (Truthy(GetC(I_5342, "down", ref _ic6259[3337]))) {
double dx_6260 = 0;
dx_6260 = (ToNum(GetC(e_6256, "clientX", ref _ic6259[3338])) - ToNum(GetC(GetC(I_5342, "down", ref _ic6259[3339]), "cx", ref _ic6259[3340])));
if (((!(Truthy(GetC(I_5342, "drag", ref _ic6259[3341]))) && !(Truthy(GetC(I_5342, "press", ref _ic6259[3342])))) && (System.Math.Abs(dx_6260) > 10D))) {
SetC(I_5342, "drag", (true ? V.True : V.False), ref _ic6259[3343]);
Call(GV("clearTimeout", ref _ic6259[3346]), V.Undef, GetC(I_5342, "ht", ref _ic6259[3345]));
SetC(I_5342, "spinTw", V.Null, ref _ic6259[3347]);
SetC(I_5342, "spin0", GetC(I_5342, "spinOff", ref _ic6259[3348]), ref _ic6259[3349]);
}
if (Truthy(GetC(I_5342, "drag", ref _ic6259[3350]))) {
SetC(I_5342, "spinOff", Add(GetC(I_5342, "spin0", ref _ic6259[3351]), ((V)(((dx_6260 / ToNum(GetC(GetC(p_6258, "r", ref _ic6259[3352]), "width", ref _ic6259[3353]))) * 360D)))), ref _ic6259[3354]);
}
}
return default;
}, 1, "", true));
InvokeC(wrap_5343, "addEventListener", ref _mc5352[750], ((V)("pointerleave")), Fn((V _arrowThis6267, int _argc6261, V _a6263, V _a6264, V _a6265, V _a6266, V[] _rest6262) => {
IC[] _ic6268 = _ic;
SetC(I_5342, "ptr", V.Null, ref _ic6268[3355]);
return default;
}, 0, "", true));
InvokeC(wrap_5343, "addEventListener", ref _mc5352[755], ((V)("pointerdown")), Fn((V _arrowThis6276, int _argc6269, V e_6275, V _a6272, V _a6273, V _a6274, V[] _rest6270) => {
MC[] _mc6280 = _mc;
IC[] _ic6279 = _ic;
V p_6277 = default;
V n_6278 = default;
try {
InvokeC(wrap_5343, "setPointerCapture", ref _mc6280[751], GetC(e_6275, "pointerId", ref _ic6279[3356]));
} catch (System.Exception _ex6281) {
V x_6282 = default;
x_6282 = Caught(_ex6281);

}
p_6277 = Call(loc_5345, V.Undef, e_6275);
n_6278 = InvokeC(GV("performance", ref _ic6279[3357]), "now", ref _mc6280[752]);
if (!SEqS(GetC(GetC(I_5342, "cur", ref _ic6279[3358]), "name", ref _ic6279[3359]), "idle")) {
Call(setState_53, V.Undef, I_5342, ((V)("idle")), n_6278);
}
SetC(I_5342, "down", Lit(ref _sh[167], _ln[167], GetC(e_6275, "clientX", ref _ic6279[3360]), GetC(p_6277, "x", ref _ic6279[3361]), GetC(p_6277, "y", ref _ic6279[3362])), ref _ic6279[3363]);
SetC(I_5342, "drag", (false ? V.True : V.False), ref _ic6279[3364]);
Call(GV("clearTimeout", ref _ic6279[3367]), V.Undef, GetC(I_5342, "ht", ref _ic6279[3366]));
SetC(I_5342, "ht", Call(GV("setTimeout", ref _ic6279[3378]), V.Undef, Fn((V _arrowThis6299, int _argc6293, V _a6295, V _a6296, V _a6297, V _a6298, V[] _rest6294) => {
MC[] _mc6302 = _mc;
IC[] _ic6300 = _ic;
if (Truthy((GetC(I_5342, "down", ref _ic6300[3373]) is var _t6301 && !Truthy(_t6301) ? _t6301 : (!(Truthy(GetC(I_5342, "drag", ref _ic6300[3374]))) ? V.True : V.False)))) {
SetC(I_5342, "press", (true ? V.True : V.False), ref _ic6300[3375]);
SetC(I_5342, "pressT", InvokeC(GV("performance", ref _ic6300[3376]), "now", ref _mc6302[754]), ref _ic6300[3377]);
}
return default;
}, 0, "", true), ((V)(170D))), ref _ic6279[3379]);
return default;
}, 1, "", true));
up_5346 = Fn((V _arrowThis6309, int _argc6303, V _a6305, V _a6306, V _a6307, V _a6308, V[] _rest6304) => {
MC[] _mc6312 = _mc;
IC[] _ic6311 = _ic;
V n_6310 = default;
if (!(Truthy(GetC(I_5342, "down", ref _ic6311[3380])))) {
return default;
}
Call(GV("clearTimeout", ref _ic6311[3383]), V.Undef, GetC(I_5342, "ht", ref _ic6311[3382]));
n_6310 = InvokeC(GV("performance", ref _ic6311[3384]), "now", ref _mc6312[756]);
if (Truthy(GetC(I_5342, "drag", ref _ic6311[3385]))) {
SetC(I_5342, "spinTw", Lit(ref _sh[168], _ln[168], GetC(I_5342, "spinOff", ref _ic6311[3386]), ((V)((Round((ToNum(GetC(I_5342, "spinOff", ref _ic6311[3387])) / 360D)) * 360D))), n_6310, ((V)(650D))), ref _ic6311[3388]);
} else {
if (Truthy(GetC(I_5342, "press", ref _ic6311[3389]))) {
V RS_6313 = default;
SetC(I_5342, "press", (false ? V.True : V.False), ref _ic6311[3390]);
RS_6313 = ((GetC(I_5342, "key", ref _ic6311[3391]) is var _t6314 && !Truthy(_t6314) ? _t6314 : GetK(REL_110, GetC(I_5342, "key", ref _ic6311[3392]))) is var _t6315 && Truthy(_t6315) ? _t6315 : RELEASE_47);
PushC(GetC(I_5342, "shots", ref _ic6311[3393]), ref _mc6312[757], Lit(ref _sh[169], _ln[169], RS_6313, n_6310));
InvokeC((GetC(RS_6313, "em", ref _ic6311[3394]) is var _t6324 && Truthy(_t6324) ? _t6324 : Arr()), "forEach", ref _mc6312[758], Fn((V _arrowThis6323, int _argc6316, V m_6322, V _a6319, V _a6320, V _a6321, V[] _rest6317) => {
return Call(emit_59, V.Undef, I_5342, GetI(m_6322, 0), GetI(m_6322, 1), GetI(m_6322, 2));
}, 1, "", true));
} else {
V nm_6325 = default;
nm_6325 = ((V)(JsStrBuf.Begin().S("poke_").V(Call(region_56, V.Undef, I_5342, GetC(GetC(I_5342, "down", ref _ic6311[3395]), "x", ref _ic6311[3396]), GetC(GetC(I_5342, "down", ref _ic6311[3397]), "y", ref _ic6311[3398]))).End()));
PushC(GetC(I_5342, "shots", ref _ic6311[3403]), ref _mc6312[759], Lit(ref _sh[170], _ln[170], DENT_52, n_6310, GetC(GetC(I_5342, "down", ref _ic6311[3399]), "x", ref _ic6311[3400]), GetC(GetC(I_5342, "down", ref _ic6311[3401]), "y", ref _ic6311[3402])));
if (Truthy(GetK(STATES_46, nm_6325))) {
V tp_6326 = default;
tp_6326 = GetC(GetK(STATES_46, nm_6325), "tap", ref _ic6311[3404]);
SetC(GetK(STATES_46, nm_6325), "tap", V.Null, ref _ic6311[3405]);
Call(setState_53, V.Undef, I_5342, nm_6325, n_6310);
SetC(GetK(STATES_46, nm_6325), "tap", tp_6326, ref _ic6311[3406]);
} else {
Call(poke_55, V.Undef, I_5342, GetC(GetC(I_5342, "down", ref _ic6311[3407]), "x", ref _ic6311[3408]), GetC(GetC(I_5342, "down", ref _ic6311[3409]), "y", ref _ic6311[3410]), n_6310);
}
}
}
SetC(I_5342, "down", V.Null, ref _ic6311[3411]);
SetC(I_5342, "drag", (false ? V.True : V.False), ref _ic6311[3412]);
return default;
}, 0, "", true);
InvokeC(wrap_5343, "addEventListener", ref _mc5352[760], ((V)("pointerup")), up_5346);
InvokeC(wrap_5343, "addEventListener", ref _mc5352[761], ((V)("pointercancel")), up_5346);
InvokeC(ALL_76, "add", ref _mc5352[762], I_5342);
Call(applyLook_97, V.Undef, I_5342);
Call(kick_81, V.Undef);
Call(tick_67, V.Undef, I_5342, now_5341, ((V)(0.016)));
return SetC(GetC(GV("window", ref _ic5347[3429]), "RiveRig", ref _ic5347[3430]), "_last", NewObj(7).Put("play", Fn((V _arrowThis6334, int _argc6327, V n_6333, V _a6330, V _a6331, V _a6332, V[] _rest6328) => {
MC[] _mc6336 = _mc;
IC[] _ic6335 = _ic;
return Call(setState_53, V.Undef, I_5342, n_6333, InvokeC(GV("performance", ref _ic6335[3413]), "now", ref _mc6336[763]));
}, 1, "play", true)).Put("ext", Fn((V _arrowThis6344, int _argc6337, V o_6343, V _a6340, V _a6341, V _a6342, V[] _rest6338) => {
IC[] _ic6345 = _ic;
SetC(I_5342, "ext", o_6343, ref _ic6345[3414]);
return default;
}, 1, "ext", true)).Put("light", Fn((V _arrowThis6353, int _argc6346, V L_6352, V _a6349, V _a6350, V _a6351, V[] _rest6347) => {
MC[] _mc6356 = _mc;
IC[] _ic6355 = _ic;
SetC(I_5342, "sceneL", (L_6352 is var _t6354 && Truthy(_t6354) ? _t6354 : V.Null), ref _ic6355[3415]);
Call(applyLook_97, V.Undef, I_5342);
Call(tick_67, V.Undef, I_5342, InvokeC(GV("performance", ref _ic6355[3416]), "now", ref _mc6356[764]), ((V)(0.016)));
return default;
}, 1, "light", true)).Put("destroy", Fn((V _arrowThis6363, int _argc6357, V _a6359, V _a6360, V _a6361, V _a6362, V[] _rest6358) => {
MC[] _mc6364 = _mc;
IC[] _ic6365 = _ic;
InvokeC(ALL_76, "delete", ref _mc6364[765], I_5342);
Call(GV("clearTimeout", ref _ic6365[3419]), V.Undef, GetC(I_5342, "ht", ref _ic6365[3418]));
SetC(host_5335, "innerHTML", ((V)("")), ref _ic6365[3420]);
return default;
}, 0, "destroy", true)).Put("_pose", Fn((V _arrowThis6374, int _argc6366, V name_6372, V t_6373, V _a6370, V _a6371, V[] _rest6367) => {
MC[] _mc6377 = _mc;
IC[] _ic6376 = _ic;
V n_6375 = default;
n_6375 = InvokeC(GV("performance", ref _ic6376[3421]), "now", ref _mc6377[766]);
SetC(I_5342, "cur", Lit(ref _sh[171], _ln[171], name_6372, ((V)((ToNum(n_6375) - ToNum(t_6373))))), ref _ic6376[3422]);
SetC(I_5342, "prev", V.Null, ref _ic6376[3423]);
SetC(I_5342, "shots", Arr(), ref _ic6376[3424]);
SetC(GetC(I_5342, "flw", ref _ic6376[3425]), "v", ((V)(0D)), ref _ic6376[3426]);
Call(tick_67, V.Undef, I_5342, n_6375, ((V)(0.016)));
return default;
}, 2, "_pose", true)).Getter("state", Fn((V _self6378, int _argc6379, V _a6381, V _a6382, V _a6383, V _a6384, V[] _rest6380) => {
IC[] _ic6385 = _ic;
if (_self6378.IsNullish) _self6378 = GlobalV;
return GetC(GetC(I_5342, "cur", ref _ic6385[3427]), "name", ref _ic6385[3428]);
return default;
}, 0, "state", false)).Put("_I", I_5342).V, ref _ic5347[3431]);
return default;
}, 3, "mount", false);
if (Truthy(GetC(GV("window", ref _ic6386[3432]), "RiveRig", ref _ic6386[3433]))) {
return default;
}
FAB_8 = V.Null;
NS_10 = ((V)("http://www.w3.org/2000/svg"));
D2R_11 = (System.Math.PI / 180D);
TAU_12 = (System.Math.PI * 2D);
clamp_13 = KnownFn(Fn((V _arrowThis6393, int _argc6387, V v_407, V a_405, V b_406, V _a6392, V[] _rest6388) => {
return ((V)(Max(ToNum(a_405), Min(ToNum(b_406), ToNum(v_407)))));
}, 3, "", true), 1);
r2_14 = KnownFn(Fn((V _arrowThis6400, int _argc6394, V n_409, V _a6397, V _a6398, V _a6399, V[] _rest6395) => {
return ((V)((Round((ToNum(n_409) * 100D)) / 100D)));
}, 1, "", true), 3);
lerp_15 = KnownFn(Fn((V _arrowThis6407, int _argc6401, V a_2379, V b_2380, V t_2381, V _a6406, V[] _rest6402) => {
return Add(a_2379, ((V)(((ToNum(b_2380) - ToNum(a_2379)) * ToNum(t_2381)))));
}, 3, "", true), 4);
SM_16 = KnownFn(Fn((V _arrowThis6414, int _argc6408, V x_403, V _a6411, V _a6412, V _a6413, V[] _rest6409) => {
x_403 = ((V)(H404(ToNum(x_403), 0D, 1D)));
return ((V)(((ToNum(x_403) * ToNum(x_403)) * (3D - (2D * ToNum(x_403))))));
return default;
}, 1, "", true), 2);
XBATH_OFF_17 = Lit(ref _sh[172], _ln[172], ((V)(1D)), ((V)(1D)), ((V)(1D)));
extOn_18 = Fn((V _arrowThis6422, int _argc6415, V n0_6421, V _a6418, V _a6419, V _a6420, V[] _rest6416) => {
MC[] _mc6425 = _mc;
V n_6423 = default;
n_6423 = GetI(InvokeC(((V)(ToStrS((n0_6421 is var _t6424 && Truthy(_t6424) ? _t6424 : ((V)("")))))), "split", ref _mc6425[767], ((V)("@"))), 0);
return ((!(!(Truthy(n_6423))) ? V.True : V.False) is var _t6433 && !Truthy(_t6433) ? _t6433 : (((((InvokeC(NewRegExp(RX8, "^poke(_|$)", ""), "test", ref _mc6425[768], n_6423) is var _t6427 && Truthy(_t6427) ? _t6427 : (InvokeC(NewRegExp(RX9, "^bath_", ""), "test", ref _mc6425[769], n_6423) is var _t6426 && !Truthy(_t6426) ? _t6426 : (!(Truthy(GetK(XBATH_OFF_17, n_6423))) ? V.True : V.False))) is var _t6429 && Truthy(_t6429) ? _t6429 : (InvokeC(NewRegExp(RX10, "^hf\\d+$", ""), "test", ref _mc6425[770], n_6423) is var _t6428 && !Truthy(_t6428) ? _t6428 : (!SEqS(n_6423, "hf3") ? V.True : V.False))) is var _t6430 && Truthy(_t6430) ? _t6430 : (SEqS(n_6423, "park_hug") ? V.True : V.False)) is var _t6431 && Truthy(_t6431) ? _t6431 : (SEqS(n_6423, "park_sleep") ? V.True : V.False)) is var _t6432 && Truthy(_t6432) ? _t6432 : (SEqS(n_6423, "park_run") ? V.True : V.False)));
return default;
}, 1, "", true);
noStrOf_19 = Fn((V _arrowThis6441, int _argc6434, V n_6440, V _a6437, V _a6438, V _a6439, V[] _rest6435) => {
return (!(Truthy(Call(extOn_18, V.Undef, n_6440))) ? V.True : V.False);
}, 1, "", true);
ARMX_20 = 0D;
JUMPY_21 = NewObj(0).V;
bez_22 = Fn((V _arrowThis6452, int _argc6442, V x1_6448, V y1_6449, V x2_6450, V y2_6451, V[] _rest6443) => {
double cx_6453 = 0;
double bx_6454 = 0;
double ax_6455 = 0;
double cy_6456 = 0;
double by_6457 = 0;
double ay_6458 = 0;
V X_6459 = default;
V dX_6460 = default;
V Y_6461 = default;
cx_6453 = (3D * ToNum(x1_6448));
bx_6454 = ((3D * (ToNum(x2_6450) - ToNum(x1_6448))) - cx_6453);
ax_6455 = ((1D - cx_6453) - bx_6454);
cy_6456 = (3D * ToNum(y1_6449));
by_6457 = ((3D * (ToNum(y2_6451) - ToNum(y1_6449))) - cy_6456);
ay_6458 = ((1D - cy_6456) - by_6457);
X_6459 = Fn((V _arrowThis6469, int _argc6462, V t_6468, V _a6465, V _a6466, V _a6467, V[] _rest6463) => {
return ((V)((((((ax_6455 * ToNum(t_6468)) + bx_6454) * ToNum(t_6468)) + cx_6453) * ToNum(t_6468))));
}, 1, "", true);
dX_6460 = Fn((V _arrowThis6477, int _argc6470, V t_6476, V _a6473, V _a6474, V _a6475, V[] _rest6471) => {
return ((V)((((((3D * ax_6455) * ToNum(t_6476)) + (2D * bx_6454)) * ToNum(t_6476)) + cx_6453)));
}, 1, "", true);
Y_6461 = Fn((V _arrowThis6485, int _argc6478, V t_6484, V _a6481, V _a6482, V _a6483, V[] _rest6479) => {
return ((V)((((((ay_6458 * ToNum(t_6484)) + by_6457) * ToNum(t_6484)) + cy_6456) * ToNum(t_6484))));
}, 1, "", true);
return Fn((V _arrowThis6493, int _argc6486, V x_6492, V _a6489, V _a6490, V _a6491, V[] _rest6487) => {
V t_6494 = default;
if (LeN(x_6492, 0D)) {
return ((V)(0D));
}
if (GeN(x_6492, 1D)) {
return ((V)(1D));
}
t_6494 = x_6492;
{
double i_6495 = 0;
i_6495 = 0D;
while (true) {
if (!((i_6495 < 8D))) break;
V d_6497 = default;
d_6497 = Call(dX_6460, V.Undef, t_6494);
if ((System.Math.Abs(ToNum(d_6497)) < 0.00001)) {
break;
}
t_6494 = ((V)(H404((ToNum(t_6494) - ((ToNum(Call(X_6459, V.Undef, t_6494)) - ToNum(x_6492)) / ToNum(d_6497))), 0D, 1D)));
i_6495++;
}
}
return Call(Y_6461, V.Undef, t_6494);
return default;
}, 1, "", true);
return default;
}, 4, "", true);
EZ_23 = Lit(ref _sh[173], _ln[173], Fn((V _arrowThis6505, int _argc6498, V x_6504, V _a6501, V _a6502, V _a6503, V[] _rest6499) => {
return x_6504;
}, 1, "l", true), Call(bez_22, V.Undef, ((V)(0.45)), ((V)(0D)), ((V)(0.55)), ((V)(1D))), Call(bez_22, V.Undef, ((V)(0.37)), ((V)(0D)), ((V)(0.63)), ((V)(1D))), Fn((V _arrowThis6513, int _argc6506, V x_6512, V _a6509, V _a6510, V _a6511, V[] _rest6507) => {
return ((V)((1D - Pow((1D - ToNum(x_6512)), 2.4))));
}, 1, "o", true), Fn((V _arrowThis6521, int _argc6514, V x_6520, V _a6517, V _a6518, V _a6519, V[] _rest6515) => {
return ((V)(Pow(ToNum(x_6520), 2.2)));
}, 1, "i", true), Call(bez_22, V.Undef, ((V)(0.34)), ((V)(1.45)), ((V)(0.64)), ((V)(1D))));
kv_24 = Fn((V _arrowThis6530, int _argc6522, V K_6528, V t_6529, V _a6526, V _a6527, V[] _rest6523) => {
if (Le(t_6529, GetI(GetI(K_6528, 0), 0))) {
return GetI(GetI(K_6528, 0), 1);
}
{
double i_6531 = 0;
i_6531 = 1D;
while (true) {
if (!(Lt(((V)(i_6531)), GetLen(K_6528)))) break;
V b_6533 = default;
b_6533 = GetIdx(K_6528, i_6531);
if (Le(t_6529, GetI(b_6533, 0))) {
V a_6534 = default;
a_6534 = GetIdx(K_6528, (i_6531 - 1D));
return Add(GetI(a_6534, 1), ((V)(((ToNum(GetI(b_6533, 1)) - ToNum(GetI(a_6534, 1))) * ToNum(InvokeK(EZ_23, (GetI(b_6533, 2) is var _t6535 && Truthy(_t6535) ? _t6535 : ((V)("io"))), ((V)(((ToNum(t_6529) - ToNum(GetI(a_6534, 0))) / Max(1D, (ToNum(GetI(b_6533, 0)) - ToNum(GetI(a_6534, 0)))))))))))));
}
i_6531++;
}
}
return GetI(GetIdx(K_6528, (ToNum(GetLen(K_6528)) - 1D)), 1);
return default;
}, 2, "", true);
Fol_25 = ClassOf(Fn((V _self6536, int _argc6537, V v_6543, V w_6544, V z_6545, V _a6542, V[] _rest6538) => {
IC[] _ic6547 = _ic;
if (_self6536.IsNullish) _self6536 = GlobalV;
SetC(_self6536, "v", (v_6543 is var _t6546 && Truthy(_t6546) ? _t6546 : ((V)(0D))), ref _ic6547[3434]);
SetC(_self6536, "d", ((V)(0D)), ref _ic6547[3435]);
SetC(_self6536, "w", w_6544, ref _ic6547[3436]);
SetC(_self6536, "z", (z_6545.IsNullish ? ((V)(1D)) : z_6545), ref _ic6547[3437]);
return default;
}, 3, "Fol", false)).Method("step", Fn((V _self6548, int _argc6549, V t_6555, V dt_6556, V _a6553, V _a6554, V[] _rest6550) => {
IC[] _ic6561 = _ic;
double n_6557 = 0;
double h_6558 = 0;
if (_self6548.IsNullish) _self6548 = GlobalV;
n_6557 = Max(1D, System.Math.Ceiling((ToNum(dt_6556) / 0.006)));
h_6558 = (ToNum(dt_6556) / n_6557);
{
double i_6559 = 0;
i_6559 = 0D;
while (true) {
if (!((i_6559 < n_6557))) break;
OpSetC(_self6548, "d", 0, ((V)(((((ToNum(GetC(_self6548, "w", ref _ic6561[3438])) * ToNum(GetC(_self6548, "w", ref _ic6561[3439]))) * (ToNum(t_6555) - ToNum(GetC(_self6548, "v", ref _ic6561[3440])))) - (((2D * ToNum(GetC(_self6548, "z", ref _ic6561[3441]))) * ToNum(GetC(_self6548, "w", ref _ic6561[3442]))) * ToNum(GetC(_self6548, "d", ref _ic6561[3443])))) * h_6558))), ref _ic6561[3444]);
OpSetC(_self6548, "v", 0, ((V)((ToNum(GetC(_self6548, "d", ref _ic6561[3445])) * h_6558))), ref _ic6561[3446]);
i_6559++;
}
}
return GetC(_self6548, "v", ref _ic6561[3447]);
return default;
}, 2, "step", false)).V;
ellS_27 = Fn((V _arrowThis6574, int _argc6562, V cx_6568, V cy_6569, V rx_6570, V ry_6571, V[] _rest6563) => {
MC[] _mc6600 = _mc;
double k_6575 = 0;
double c_6576 = 0;
double s_6577 = 0;
V P_6578 = default;
V @out_6579 = default;
V rot_6572 = default;
V n_6573 = default;
rot_6572 = (_argc6562 > 4 ? _rest6563[0] : V.Undef);
n_6573 = (_argc6562 > 5 ? _rest6563[1] : V.Undef);
n_6573 = (n_6573 is var _t6580 && Truthy(_t6580) ? _t6580 : ((V)(8D)));
k_6575 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6573)))));
c_6576 = FdLibm.Cos((ToNum((rot_6572 is var _t6581 && Truthy(_t6581) ? _t6581 : ((V)(0D)))) * D2R_11));
s_6577 = FdLibm.Sin((ToNum((rot_6572 is var _t6582 && Truthy(_t6582) ? _t6582 : ((V)(0D)))) * D2R_11));
P_6578 = FnTup((V _arrowThis6591, int _argc6583, V x_6589, V y_6590, V _a6587, V _a6588, V[] _rest6584) => {
return new Tup(((V)((ToNum(Add(cx_6568, ((V)((ToNum(x_6589) * c_6576))))) - (ToNum(y_6590) * s_6577)))), Add(Add(cy_6569, ((V)((ToNum(x_6589) * s_6577)))), ((V)((ToNum(y_6590) * c_6576)))));
}, 2, "", true);
@out_6579 = Arr(Lit(ref _sh[174], _ln[174], ((V)("M")), Arr(Call(P_6578, V.Undef, rx_6570, ((V)(0D))))));
{
double i_6592 = 0;
i_6592 = 0D;
while (true) {
if (!(Lt(((V)(i_6592)), n_6573))) break;
double a0_6594 = 0;
double a1_6595 = 0;
double c0_6596 = 0;
double s0_6597 = 0;
double c1_6598 = 0;
double s1_6599 = 0;
a0_6594 = ((i_6592 / ToNum(n_6573)) * TAU_12);
a1_6595 = (((i_6592 + 1D) / ToNum(n_6573)) * TAU_12);
c0_6596 = FdLibm.Cos(a0_6594);
s0_6597 = FdLibm.Sin(a0_6594);
c1_6598 = FdLibm.Cos(a1_6595);
s1_6599 = FdLibm.Sin(a1_6595);
PushC(@out_6579, ref _mc6600[771], Lit(ref _sh[175], _ln[175], ((V)("C")), Arr(Call(P_6578, V.Undef, ((V)((ToNum(rx_6570) * (c0_6596 - (k_6575 * s0_6597))))), ((V)((ToNum(ry_6571) * (s0_6597 + (k_6575 * c0_6596)))))), Call(P_6578, V.Undef, ((V)((ToNum(rx_6570) * (c1_6598 + (k_6575 * s1_6599))))), ((V)((ToNum(ry_6571) * (s1_6599 - (k_6575 * c1_6598)))))), Call(P_6578, V.Undef, ((V)((ToNum(rx_6570) * c1_6598))), ((V)((ToNum(ry_6571) * s1_6599)))))));
i_6592++;
}
}
PushC(@out_6579, ref _mc6600[772], Lit(ref _sh[176], _ln[176], ((V)("Z"))));
return @out_6579;
return default;
}, 6, "", true);
ELB_28 = Arr();
ellS1_29 = Fn((V _arrowThis6613, int _argc6601, V cx_6607, V cy_6608, V rx_6609, V ry_6610, V[] _rest6602) => {
MC[] _mc6623 = _mc;
IC[] _ic6626 = _ic;
V B_6614 = default;
double k_6615 = 0;
double c_6616 = 0;
double s_6617 = 0;
double y0_6618 = 0;
V q_6619 = default;
V rot_6611 = default;
V n_6612 = default;
rot_6611 = (_argc6601 > 4 ? _rest6602[0] : V.Undef);
n_6612 = (_argc6601 > 5 ? _rest6602[1] : V.Undef);
n_6612 = (n_6612 is var _t6620 && Truthy(_t6620) ? _t6620 : ((V)(8D)));
B_6614 = GetK(ELB_28, n_6612);
if (!(Truthy(B_6614))) {
B_6614 = Arr(Lit(ref _sh[177], _ln[177], ((V)("M")), Arr(Arr(((V)(0D)), ((V)(0D))))));
{
double i_6621 = 0;
i_6621 = 0D;
while (true) {
if (!(Lt(((V)(i_6621)), n_6612))) break;
PushC(B_6614, ref _mc6623[773], Lit(ref _sh[178], _ln[178], ((V)("C")), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D))))));
i_6621++;
}
}
PushC(B_6614, ref _mc6623[774], Lit(ref _sh[179], _ln[179], ((V)("Z"))));
SetK(ELB_28, n_6612, B_6614);
}
k_6615 = ((4D / 3D) * FdLibm.Tan((System.Math.PI / (2D * ToNum(n_6612)))));
c_6616 = FdLibm.Cos((ToNum((rot_6611 is var _t6624 && Truthy(_t6624) ? _t6624 : ((V)(0D)))) * D2R_11));
s_6617 = FdLibm.Sin((ToNum((rot_6611 is var _t6625 && Truthy(_t6625) ? _t6625 : ((V)(0D)))) * D2R_11));
y0_6618 = 0D;
q_6619 = GetI(GetC(GetI(B_6614, 0), "p", ref _ic6626[3448]), 0);
SetIdx(q_6619, 0D, ((V)((ToNum(Add(cx_6607, ((V)((ToNum(rx_6609) * c_6616))))) - (y0_6618 * s_6617)))));
SetIdx(q_6619, 1D, Add(Add(cy_6608, ((V)((ToNum(rx_6609) * s_6617)))), ((V)((y0_6618 * c_6616)))));
{
double i_6627 = 0;
i_6627 = 0D;
while (true) {
if (!(Lt(((V)(i_6627)), n_6612))) break;
double a0_6629 = 0;
double a1_6630 = 0;
double c0_6631 = 0;
double s0_6632 = 0;
double c1_6633 = 0;
double s1_6634 = 0;
V p_6635 = default;
double x1_6636 = 0;
double y1_6637 = 0;
double x2_6638 = 0;
double y2_6639 = 0;
double x3_6640 = 0;
double y3_6641 = 0;
a0_6629 = ((i_6627 / ToNum(n_6612)) * TAU_12);
a1_6630 = (((i_6627 + 1D) / ToNum(n_6612)) * TAU_12);
c0_6631 = FdLibm.Cos(a0_6629);
s0_6632 = FdLibm.Sin(a0_6629);
c1_6633 = FdLibm.Cos(a1_6630);
s1_6634 = FdLibm.Sin(a1_6630);
p_6635 = GetC(GetIdx(B_6614, (i_6627 + 1D)), "p", ref _ic6626[3449]);
x1_6636 = (ToNum(rx_6609) * (c0_6631 - (k_6615 * s0_6632)));
y1_6637 = (ToNum(ry_6610) * (s0_6632 + (k_6615 * c0_6631)));
x2_6638 = (ToNum(rx_6609) * (c1_6633 + (k_6615 * s1_6634)));
y2_6639 = (ToNum(ry_6610) * (s1_6634 - (k_6615 * c1_6633)));
x3_6640 = (ToNum(rx_6609) * c1_6633);
y3_6641 = (ToNum(ry_6610) * s1_6634);
q_6619 = GetI(p_6635, 0);
SetIdx(q_6619, 0D, ((V)((ToNum(Add(cx_6607, ((V)((x1_6636 * c_6616))))) - (y1_6637 * s_6617)))));
SetIdx(q_6619, 1D, Add(Add(cy_6608, ((V)((x1_6636 * s_6617)))), ((V)((y1_6637 * c_6616)))));
q_6619 = GetI(p_6635, 1);
SetIdx(q_6619, 0D, ((V)((ToNum(Add(cx_6607, ((V)((x2_6638 * c_6616))))) - (y2_6639 * s_6617)))));
SetIdx(q_6619, 1D, Add(Add(cy_6608, ((V)((x2_6638 * s_6617)))), ((V)((y2_6639 * c_6616)))));
q_6619 = GetI(p_6635, 2);
SetIdx(q_6619, 0D, ((V)((ToNum(Add(cx_6607, ((V)((x3_6640 * c_6616))))) - (y3_6641 * s_6617)))));
SetIdx(q_6619, 1D, Add(Add(cy_6608, ((V)((x3_6640 * s_6617)))), ((V)((y3_6641 * c_6616)))));
i_6627++;
}
}
return B_6614;
return default;
}, 6, "", true);
furRing_30 = Fn((V _arrowThis6650, int _argc6642, V d_6648, V E_6649, V _a6646, V _a6647, V[] _rest6643) => {
MC[] _mc6667 = _mc;
IC[] _ic6677 = _ic;
V n_6651 = default;
V cx_6652 = default;
V cy_6653 = default;
V rx_6654 = default;
V ry0_6655 = default;
V ry_6656 = default;
V v_6657 = default;
V pol_6658 = default;
V V_6659 = default;
V Pk_6660 = default;
V p0_6661 = default;
V wrap_6662 = default;
V Vs_6663 = default;
V vfn_6664 = default;
V T_6665 = default;
V T2_6666 = default;
n_6651 = GetLen((InvokeC(d_6648, "match", ref _mc6667[775], NewRegExp(RX11, "Q", "g")) is var _t6668 && Truthy(_t6668) ? _t6668 : Arr()));
if (Truthy(((LtN(n_6651, 8D) ? V.True : V.False) is var _t6669 && Truthy(_t6669) ? _t6669 : InvokeC(NewRegExp(RX13, "[CLAHVS]", "i"), "test", ref _mc6667[777], InvokeC(d_6648, "replace", ref _mc6667[776], NewRegExp(RX12, "[MQZ]", "g"), ((V)(""))))))) {
return V.Null;
}
{ V _t6670 = E_6649;
{ V _t6671 = ListOf(_t6670);
{ V _t6672 = GetIdx(_t6671, 0D);
cx_6652 = _t6672; }
{ V _t6673 = GetIdx(_t6671, 1D);
cy_6653 = _t6673; }
{ V _t6674 = GetIdx(_t6671, 2D);
rx_6654 = _t6674; }
{ V _t6675 = GetIdx(_t6671, 3D);
ry0_6655 = _t6675; }
} }
ry_6656 = (ry0_6655 is var _t6676 && Truthy(_t6676) ? _t6676 : rx_6654);
v_6657 = InvokeC((InvokeC(d_6648, "match", ref _mc6667[778], NewRegExp(RX14, "-?\\d+\\.?\\d*", "g")) is var _t6678 && Truthy(_t6678) ? _t6678 : Arr()), "map", ref _mc6667[779], GV("Number", ref _ic6677[3450]));
pol_6658 = FnTup((V _arrowThis6687, int _argc6679, V x_6685, V y_6686, V _a6683, V _a6684, V[] _rest6680) => {
return new Tup(((V)(FdLibm.Atan2(((ToNum(x_6685) - ToNum(cx_6652)) / ToNum(rx_6654)), ((-(ToNum(y_6686) - ToNum(cy_6653))) / ToNum(ry_6656))))), ((V)(Hypot(((ToNum(x_6685) - ToNum(cx_6652)) / ToNum(rx_6654)), ((ToNum(y_6686) - ToNum(cy_6653)) / ToNum(ry_6656))))));
}, 2, "", true);
V_6659 = Arr();
Pk_6660 = Arr();
p0_6661 = Arr(GetI(v_6657, 0), GetI(v_6657, 1));
{
double k_6688 = 0;
k_6688 = 2D;
while (true) {
if (!(Lt(((V)((k_6688 + 3D))), GetLen(v_6657)))) break;
Tup c_6690 = default;
V p1_6691 = default;
V best_6692 = default;
c_6690 = new Tup(GetIdx(v_6657, k_6688), GetIdx(v_6657, (k_6688 + 1D)));
p1_6691 = Arr(GetIdx(v_6657, (k_6688 + 2D)), GetIdx(v_6657, (k_6688 + 3D)));
PushC(V_6659, ref _mc6667[780], Call(pol_6658, V.Undef, GetI(p0_6661, 0), GetI(p0_6661, 1)));
best_6692 = V.Null;
{
double i_6693 = 0;
i_6693 = 1D;
while (true) {
if (!((i_6693 < 20D))) break;
double t_6695 = 0;
double u_6696 = 0;
V q_6697 = default;
t_6695 = (i_6693 / 20D);
u_6696 = (1D - t_6695);
q_6697 = Call(pol_6658, V.Undef, ((V)(((((u_6696 * u_6696) * ToNum(GetI(p0_6661, 0))) + (((2D * u_6696) * t_6695) * ToNum(c_6690.Get(0)))) + ((t_6695 * t_6695) * ToNum(GetI(p1_6691, 0)))))), ((V)(((((u_6696 * u_6696) * ToNum(GetI(p0_6661, 1))) + (((2D * u_6696) * t_6695) * ToNum(c_6690.Get(1)))) + ((t_6695 * t_6695) * ToNum(GetI(p1_6691, 1)))))));
if ((!(Truthy(best_6692)) || Gt(GetI(q_6697, 1), GetI(best_6692, 1)))) {
best_6692 = q_6697;
}
i_6693++;
}
}
PushC(Pk_6660, ref _mc6667[781], best_6692);
p0_6661 = p1_6691;
k_6688 = (k_6688 + 4D);
}
}
wrap_6662 = Fn((V _arrowThis6705, int _argc6698, V a_6704, V _a6701, V _a6702, V _a6703, V[] _rest6699) => {
return ((V)(FdLibm.Atan2(FdLibm.Sin(ToNum(a_6704)), FdLibm.Cos(ToNum(a_6704)))));
}, 1, "", true);
Vs_6663 = InvokeC(InvokeC(V_6659, "slice", ref _mc6667[782]), "sort", ref _mc6667[783], Fn((V _arrowThis6714, int _argc6706, V a_6712, V b_6713, V _a6710, V _a6711, V[] _rest6707) => {
return ((V)((ToNum(GetI(a_6712, 0)) - ToNum(GetI(b_6713, 0)))));
}, 2, "", true));
vfn_6664 = Fn((V _arrowThis6722, int _argc6715, V th_6721, V _a6718, V _a6719, V _a6720, V[] _rest6716) => {
th_6721 = ((V)(H6723(ToNum(th_6721))));
{
double i_6724 = 0;
i_6724 = 0D;
while (true) {
if (!(Lt(((V)(i_6724)), GetLen(Vs_6663)))) break;
V a_6726 = default;
V b_6727 = default;
double span_6728 = 0;
double o_6729 = 0;
a_6726 = GetIdx(Vs_6663, i_6724);
b_6727 = GetIdx(Vs_6663, ((i_6724 + 1D) % ToNum(GetLen(Vs_6663))));
span_6728 = H6723((ToNum(GetI(b_6727, 0)) - ToNum(GetI(a_6726, 0))));
if ((span_6728 <= 0D)) {
span_6728 = (span_6728 + TAU_12);
}
o_6729 = H6723((ToNum(th_6721) - ToNum(GetI(a_6726, 0))));
if ((o_6729 < 0D)) {
o_6729 = (o_6729 + TAU_12);
}
if ((o_6729 <= span_6728)) {
return Add(GetI(a_6726, 1), ((V)((((ToNum(GetI(b_6727, 1)) - ToNum(GetI(a_6726, 1))) * o_6729) / span_6728))));
}
i_6724++;
}
}
return GetI(GetI(Vs_6663, 0), 1);
return default;
}, 1, "", true);
T_6665 = InvokeC(Pk_6660, "map", ref _mc6667[784], Fn((V _arrowThis6738, int _argc6730, V q_6736, V i_6737, V _a6734, V _a6735, V[] _rest6731) => {
V pv_6739 = default;
V nx_6740 = default;
double dl_6741 = 0;
double vv_6742 = 0;
double lo_6743 = 0;
V hi_6744 = default;
double r_6745 = 0;
pv_6739 = GetIdx(Pk_6660, (ToNum(Add(((V)((ToNum(i_6737) - 1D))), n_6651)) % ToNum(n_6651)));
nx_6740 = GetIdx(Pk_6660, (ToNum(Add(i_6737, ((V)(1D)))) % ToNum(n_6651)));
dl_6741 = ((System.Math.Abs(H6723((ToNum(GetI(q_6736, 0)) - ToNum(GetI(pv_6739, 0))))) + System.Math.Abs(H6723((ToNum(GetI(nx_6740, 0)) - ToNum(GetI(q_6736, 0)))))) / 4D);
vv_6742 = (ToNum(Add(Call(vfn_6664, V.Undef, ((V)((ToNum(GetI(q_6736, 0)) - dl_6741)))), Call(vfn_6664, V.Undef, Add(GetI(q_6736, 0), ((V)(dl_6741)))))) / 2D);
lo_6743 = 0.001;
hi_6744 = GetI(q_6736, 1);
{
double it_6746 = 0;
it_6746 = 0D;
while (true) {
if (!((it_6746 < 40D))) break;
double r_6748 = 0;
double D0_6749 = 0;
double f_6750 = 0;
r_6748 = (ToNum(Add(((V)(lo_6743)), hi_6744)) / 2D);
D0_6749 = (ToNum(GetI(q_6736, 1)) - r_6748);
f_6750 = (((D0_6749 * FdLibm.Cos(dl_6741)) + System.Math.Sqrt(Max(0D, ((r_6748 * r_6748) - (((D0_6749 * D0_6749) * FdLibm.Sin(dl_6741)) * FdLibm.Sin(dl_6741)))))) - vv_6742);
if ((f_6750 > 0D)) {
hi_6744 = ((V)(r_6748));
} else {
lo_6743 = r_6748;
}
it_6746++;
}
}
r_6745 = (ToNum(Add(((V)(lo_6743)), hi_6744)) / 2D);
return Lit(ref _sh[180], _ln[180], GetI(q_6736, 0), ((V)((ToNum(GetI(q_6736, 1)) - r_6745))), ((V)(r_6745)));
return default;
}, 2, "", true));
T2_6666 = InvokeC(T_6665, "map", ref _mc6667[785], Fn((V _arrowThis6759, int _argc6751, V t_6757, V i_6758, V _a6755, V _a6756, V[] _rest6752) => {
IC[] _ic6761 = _ic;
V u_6760 = default;
u_6760 = GetIdx(T_6665, (ToNum(Add(i_6758, ((V)(1D)))) % ToNum(n_6651)));
return Lit(ref _sh[181], _ln[181], Add(GetC(t_6757, "th", ref _ic6761[3451]), ((V)((H6723((ToNum(GetC(u_6760, "th", ref _ic6761[3452])) - ToNum(GetC(t_6757, "th", ref _ic6761[3453])))) / 2D)))), ((V)((ToNum(Add(GetC(t_6757, "D", ref _ic6761[3454]), GetC(u_6760, "D", ref _ic6761[3455]))) / 2D))), ((V)((ToNum(Add(GetC(t_6757, "r", ref _ic6761[3456]), GetC(u_6760, "r", ref _ic6761[3457]))) / 2D))));
return default;
}, 2, "", true));
return Lit(ref _sh[182], _ln[182], Arr(Arr(((V)((System.Math.PI / 2D))), T_6665), Arr(((V)(0D)), T_6665), Arr(((V)((System.Math.PI / 4D))), T2_6666), Arr(((V)(((3D * System.Math.PI) / 4D))), T2_6666)), cx_6652, cy_6653, rx_6654, ry_6656, vfn_6664, n_6651);
return default;
}, 2, "", true);
furPts_31 = Fn((V _arrowThis6770, int _argc6762, V F_6768, V yaw_6769, V _a6766, V _a6767, V[] _rest6763) => {
MC[] _mc6801 = _mc;
IC[] _ic6800 = _ic;
double M_6771 = 0;
V @out_6772 = default;
V C_6773 = default;
M_6771 = 168D;
@out_6772 = Arr();
C_6773 = Arr();
InvokeC(GetC(F_6768, "R", ref _ic6800[3463]), "forEach", ref _mc6801[788], Fn((V _arrowThis6785, int _argc6774, V _a6776, V _a6777, V _a6778, V _a6779, V[] _rest6775) => {
MC[] _mc6799 = _mc;
double xs_6786 = 0;
V l0_6782 = default;
V T_6784 = default;
{ V _t6780 = ListOf(_a6776);
{ V _t6781 = GetIdx(_t6780, 0D);
l0_6782 = _t6781; }
{ V _t6783 = GetIdx(_t6780, 1D);
T_6784 = _t6783; }
}
xs_6786 = FdLibm.Sin(ToNum(Add(l0_6782, yaw_6769)));
InvokeC(T_6784, "forEach", ref _mc6799[787], Fn((V _arrowThis6794, int _argc6787, V t_6793, V _a6790, V _a6791, V _a6792, V[] _rest6788) => {
MC[] _mc6798 = _mc;
IC[] _ic6797 = _ic;
double x_6795 = 0;
double y_6796 = 0;
x_6795 = ((FdLibm.Sin(ToNum(GetC(t_6793, "th", ref _ic6797[3458]))) * ToNum(GetC(t_6793, "D", ref _ic6797[3459]))) * xs_6786);
y_6796 = (FdLibm.Cos(ToNum(GetC(t_6793, "th", ref _ic6797[3460]))) * ToNum(GetC(t_6793, "D", ref _ic6797[3461])));
PushC(C_6773, ref _mc6798[786], Lit(ref _sh[183], _ln[183], ((V)(Hypot(x_6795, y_6796))), ((V)(FdLibm.Atan2(x_6795, y_6796))), GetC(t_6793, "r", ref _ic6797[3462])));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
{
double i_6802 = 0;
i_6802 = 0D;
while (true) {
if (!((i_6802 < M_6771))) break;
double th_6804 = 0;
double rho_6805 = 0;
th_6804 = ((i_6802 / M_6771) * TAU_12);
rho_6805 = (ToNum(InvokeC(F_6768, "vfn", ref _mc6801[789], ((V)(th_6804)))) * 0.995);
{
foreach (V _k6806 in new JsIter(C_6773)) {
V q_6807 = default;
q_6807 = _k6806;
double dl_6808 = 0;
double sn_6809 = 0;
dl_6808 = (th_6804 - ToNum(GetC(q_6807, "ph", ref _ic6800[3464])));
sn_6809 = (ToNum(GetC(q_6807, "s", ref _ic6800[3465])) * FdLibm.Sin(dl_6808));
if ((Lt(((V)(System.Math.Abs(sn_6809))), GetC(q_6807, "r", ref _ic6800[3466])) && (FdLibm.Cos(dl_6808) > 0D))) {
double e_6810 = 0;
e_6810 = ((ToNum(GetC(q_6807, "s", ref _ic6800[3467])) * FdLibm.Cos(dl_6808)) + System.Math.Sqrt(((ToNum(GetC(q_6807, "r", ref _ic6800[3468])) * ToNum(GetC(q_6807, "r", ref _ic6800[3469]))) - (sn_6809 * sn_6809))));
if ((e_6810 > rho_6805)) {
rho_6805 = e_6810;
}
}
}
}
PushC(@out_6772, ref _mc6801[790], Arr(Add(GetC(F_6768, "cx", ref _ic6800[3470]), ((V)(((ToNum(GetC(F_6768, "rx", ref _ic6800[3471])) * rho_6805) * FdLibm.Sin(th_6804))))), ((V)((ToNum(GetC(F_6768, "cy", ref _ic6800[3472])) - ((ToNum(GetC(F_6768, "ry", ref _ic6800[3473])) * rho_6805) * FdLibm.Cos(th_6804)))))));
i_6802++;
}
}
return @out_6772;
return default;
}, 2, "", true);
toD_32 = Fn((V _arrowThis6819, int _argc6811, V segs_6817, V F_6818, V _a6815, V _a6816, V[] _rest6812) => {
IC[] _ic6823 = _ic;
JsStrBuf s_6820 = null;
s_6820 = JsStrBuf.Local("");
{
foreach (V _k6821 in new JsIter(segs_6817)) {
V g_6822 = default;
g_6822 = _k6821;
if (SEqS(GetC(g_6822, "c", ref _ic6823[3474]), "Z")) {
s_6820.S("Z");
continue;
}
s_6820.V(GetC(g_6822, "c", ref _ic6823[3475]));
{
foreach (V _k6824 in new JsIter(GetC(g_6822, "p", ref _ic6823[3476]))) {
V p_6825 = default;
p_6825 = _k6824;
Tup q_6826 = default;
q_6826 = CallT(F_6818, V.Undef, GetI(p_6825, 0), GetI(p_6825, 1));
s_6820.N(H408(ToNum(q_6826.Get(0)))).S(" ").N(H408(ToNum(q_6826.Get(1)))).S(" ");
}
}
}
}
return ((V)(s_6820.Str));
return default;
}, 2, "", true);
smoothD_33 = Fn((V _arrowThis6834, int _argc6827, V P_6833, V _a6830, V _a6831, V _a6832, V[] _rest6828) => {
JsStrBuf s_6835 = null;
s_6835 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H408(ToNum(GetI(GetI(P_6833, 0), 0)))).S(" ").N(H408(ToNum(GetI(GetI(P_6833, 0), 1)))).End());
{
double i_6836 = 0;
i_6836 = 0D;
while (true) {
if (!((i_6836 < (ToNum(GetLen(P_6833)) - 1D)))) break;
V p0_6838 = default;
V p1_6839 = default;
V p2_6840 = default;
V p3_6841 = default;
p0_6838 = (GetIdx(P_6833, (i_6836 - 1D)) is var _t6842 && Truthy(_t6842) ? _t6842 : GetIdx(P_6833, i_6836));
p1_6839 = GetIdx(P_6833, i_6836);
p2_6840 = GetIdx(P_6833, (i_6836 + 1D));
p3_6841 = (GetIdx(P_6833, (i_6836 + 2D)) is var _t6843 && Truthy(_t6843) ? _t6843 : p2_6840);
s_6835.S(" C").N(H408(ToNum(Add(GetI(p1_6839, 0), ((V)(((ToNum(GetI(p2_6840, 0)) - ToNum(GetI(p0_6838, 0))) / 6D))))))).S(" ").N(H408(ToNum(Add(GetI(p1_6839, 1), ((V)(((ToNum(GetI(p2_6840, 1)) - ToNum(GetI(p0_6838, 1))) / 6D))))))).S(" ").N(H408((ToNum(GetI(p2_6840, 0)) - ((ToNum(GetI(p3_6841, 0)) - ToNum(GetI(p1_6839, 0))) / 6D)))).S(" ").N(H408((ToNum(GetI(p2_6840, 1)) - ((ToNum(GetI(p3_6841, 1)) - ToNum(GetI(p1_6839, 1))) / 6D)))).S(" ").N(H408(ToNum(GetI(p2_6840, 0)))).S(" ").N(H408(ToNum(GetI(p2_6840, 1))));
i_6836++;
}
}
return ((V)(s_6835.Str));
return default;
}, 1, "", true);
flat_34 = Fn((V _arrowThis6852, int _argc6844, V segs_6850, V n_6851, V _a6848, V _a6849, V[] _rest6845) => {
MC[] _mc6858 = _mc;
IC[] _ic6857 = _ic;
V @out_6853 = default;
V p_6854 = default;
@out_6853 = Arr();
p_6854 = V.Null;
{
foreach (V _k6855 in new JsIter(segs_6850)) {
V g_6856 = default;
g_6856 = _k6855;
if ((SEqS(GetC(g_6856, "c", ref _ic6857[3477]), "M") || SEqS(GetC(g_6856, "c", ref _ic6857[3478]), "L"))) {
p_6854 = GetI(GetC(g_6856, "p", ref _ic6857[3479]), 0);
PushC(@out_6853, ref _mc6858[791], p_6854);
} else {
if (SEqS(GetC(g_6856, "c", ref _ic6857[3480]), "Q")) {
V a_6859 = default;
V b_6860 = default;
{ V _t6861 = GetC(g_6856, "p", ref _ic6857[3481]);
{ V _t6862 = ListOf(_t6861);
{ V _t6863 = GetIdx(_t6862, 0D);
a_6859 = _t6863; }
{ V _t6864 = GetIdx(_t6862, 1D);
b_6860 = _t6864; }
} }
{
double i_6865 = 0;
i_6865 = 1D;
while (true) {
if (!(Le(((V)(i_6865)), n_6851))) break;
double t_6867 = 0;
double m_6868 = 0;
t_6867 = (i_6865 / ToNum(n_6851));
m_6868 = (1D - t_6867);
PushC(@out_6853, ref _mc6858[792], Arr(((V)(((((m_6868 * m_6868) * ToNum(GetI(p_6854, 0))) + (((2D * m_6868) * t_6867) * ToNum(GetI(a_6859, 0)))) + ((t_6867 * t_6867) * ToNum(GetI(b_6860, 0)))))), ((V)(((((m_6868 * m_6868) * ToNum(GetI(p_6854, 1))) + (((2D * m_6868) * t_6867) * ToNum(GetI(a_6859, 1)))) + ((t_6867 * t_6867) * ToNum(GetI(b_6860, 1))))))));
i_6865++;
}
}
p_6854 = b_6860;
} else {
if (SEqS(GetC(g_6856, "c", ref _ic6857[3482]), "C")) {
V a_6869 = default;
V b_6870 = default;
V c_6871 = default;
{ V _t6872 = GetC(g_6856, "p", ref _ic6857[3483]);
{ V _t6873 = ListOf(_t6872);
{ V _t6874 = GetIdx(_t6873, 0D);
a_6869 = _t6874; }
{ V _t6875 = GetIdx(_t6873, 1D);
b_6870 = _t6875; }
{ V _t6876 = GetIdx(_t6873, 2D);
c_6871 = _t6876; }
} }
{
double i_6877 = 0;
i_6877 = 1D;
while (true) {
if (!(Le(((V)(i_6877)), n_6851))) break;
double t_6879 = 0;
double m_6880 = 0;
t_6879 = (i_6877 / ToNum(n_6851));
m_6880 = (1D - t_6879);
PushC(@out_6853, ref _mc6858[793], Arr(((V)(((((((m_6880 * m_6880) * m_6880) * ToNum(GetI(p_6854, 0))) + ((((3D * m_6880) * m_6880) * t_6879) * ToNum(GetI(a_6869, 0)))) + ((((3D * m_6880) * t_6879) * t_6879) * ToNum(GetI(b_6870, 0)))) + (((t_6879 * t_6879) * t_6879) * ToNum(GetI(c_6871, 0)))))), ((V)(((((((m_6880 * m_6880) * m_6880) * ToNum(GetI(p_6854, 1))) + ((((3D * m_6880) * m_6880) * t_6879) * ToNum(GetI(a_6869, 1)))) + ((((3D * m_6880) * t_6879) * t_6879) * ToNum(GetI(b_6870, 1)))) + (((t_6879 * t_6879) * t_6879) * ToNum(GetI(c_6871, 1))))))));
i_6877++;
}
}
p_6854 = c_6871;
}
}
}
}
}
return @out_6853;
return default;
}, 2, "", true);
hull_35 = Fn(Natives.HullFn, 1, "hull", true);
closedD_36 = Fn((V _arrowThis6888, int _argc6881, V P_6887, V _a6884, V _a6885, V _a6886, V[] _rest6882) => {
V n_6889 = default;
JsStrBuf s_6890 = null;
n_6889 = GetLen(P_6887);
if (LtN(n_6889, 3D)) {
return ((V)(""));
}
s_6890 = JsStrBuf.Local(JsStrBuf.Begin().S("M").N(H408(ToNum(GetI(GetI(P_6887, 0), 0)))).S(" ").N(H408(ToNum(GetI(GetI(P_6887, 0), 1)))).End());
{
double i_6891 = 0;
i_6891 = 0D;
while (true) {
if (!(Lt(((V)(i_6891)), n_6889))) break;
V p0_6893 = default;
V p1_6894 = default;
V p2_6895 = default;
V p3_6896 = default;
p0_6893 = GetIdx(P_6887, (ToNum(Add(((V)((i_6891 - 1D))), n_6889)) % ToNum(n_6889)));
p1_6894 = GetIdx(P_6887, i_6891);
p2_6895 = GetIdx(P_6887, ((i_6891 + 1D) % ToNum(n_6889)));
p3_6896 = GetIdx(P_6887, ((i_6891 + 2D) % ToNum(n_6889)));
s_6890.S(" C").N(H408(ToNum(Add(GetI(p1_6894, 0), ((V)(((ToNum(GetI(p2_6895, 0)) - ToNum(GetI(p0_6893, 0))) / 6D))))))).S(" ").N(H408(ToNum(Add(GetI(p1_6894, 1), ((V)(((ToNum(GetI(p2_6895, 1)) - ToNum(GetI(p0_6893, 1))) / 6D))))))).S(" ").N(H408((ToNum(GetI(p2_6895, 0)) - ((ToNum(GetI(p3_6896, 0)) - ToNum(GetI(p1_6894, 0))) / 6D)))).S(" ").N(H408((ToNum(GetI(p2_6895, 1)) - ((ToNum(GetI(p3_6896, 1)) - ToNum(GetI(p1_6894, 1))) / 6D)))).S(" ").N(H408(ToNum(GetI(p2_6895, 0)))).S(" ").N(H408(ToNum(GetI(p2_6895, 1))));
i_6891++;
}
}
return ((V)(string.Concat(s_6890.Str, "Z")));
return default;
}, 1, "", true);
ellAx_37 = Fn((V _arrowThis6906, int _argc6897, V cx_6903, V cy_6904, V A_6905, V _a6902, V[] _rest6898) => {
double a_6907 = 0;
double b_6908 = 0;
double c_6909 = 0;
double tr_6910 = 0;
double df_6911 = 0;
a_6907 = 0D;
b_6908 = 0D;
c_6909 = 0D;
{
foreach (V _k6912 in new JsIter(A_6905)) {
V v_6913 = default;
v_6913 = _k6912;
a_6907 = (a_6907 + (ToNum(GetI(v_6913, 0)) * ToNum(GetI(v_6913, 0))));
b_6908 = (b_6908 + (ToNum(GetI(v_6913, 0)) * ToNum(GetI(v_6913, 1))));
c_6909 = (c_6909 + (ToNum(GetI(v_6913, 1)) * ToNum(GetI(v_6913, 1))));
}
}
tr_6910 = ((a_6907 + c_6909) / 2D);
df_6911 = System.Math.Sqrt(Max(0D, ((((a_6907 - c_6909) * (a_6907 - c_6909)) / 4D) + (b_6908 * b_6908))));
return Call(ellS_27, V.Undef, cx_6903, cy_6904, ((V)(System.Math.Sqrt((tr_6910 + df_6911)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_6910 - df_6911))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_6908), (a_6907 - c_6909))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
ellAx1_38 = Fn((V _arrowThis6923, int _argc6914, V cx_6920, V cy_6921, V A_6922, V _a6919, V[] _rest6915) => {
double a_6924 = 0;
double b_6925 = 0;
double c_6926 = 0;
double tr_6927 = 0;
double df_6928 = 0;
a_6924 = 0D;
b_6925 = 0D;
c_6926 = 0D;
{
double i_6929 = 0;
i_6929 = 0D;
while (true) {
if (!(Lt(((V)(i_6929)), GetLen(A_6922)))) break;
V v_6931 = default;
v_6931 = GetIdx(A_6922, i_6929);
a_6924 = (a_6924 + (ToNum(GetI(v_6931, 0)) * ToNum(GetI(v_6931, 0))));
b_6925 = (b_6925 + (ToNum(GetI(v_6931, 0)) * ToNum(GetI(v_6931, 1))));
c_6926 = (c_6926 + (ToNum(GetI(v_6931, 1)) * ToNum(GetI(v_6931, 1))));
i_6929++;
}
}
tr_6927 = ((a_6924 + c_6926) / 2D);
df_6928 = System.Math.Sqrt(Max(0D, ((((a_6924 - c_6926) * (a_6924 - c_6926)) / 4D) + (b_6925 * b_6925))));
return Call(ellS1_29, V.Undef, cx_6920, cy_6921, ((V)(System.Math.Sqrt((tr_6927 + df_6928)))), ((V)(System.Math.Sqrt(Max(0.01, (tr_6927 - df_6928))))), ((V)(((0.5 * FdLibm.Atan2((2D * b_6925), (a_6924 - c_6926))) / D2R_11))), ((V)(8D)));
return default;
}, 3, "", true);
earSec_39 = Fn((V _arrowThis6940, int _argc6932, V e_6938, V poly_6939, V _a6936, V _a6937, V[] _rest6933) => {
MC[] _mc6968 = _mc;
IC[] _ic6952 = _ic;
V px_6941 = default;
V py_6942 = default;
V ux_6943 = default;
V uy_6944 = default;
double nx_6945 = 0;
V ny_6946 = default;
V A_6947 = default;
V amax_6948 = default;
double amin_6949 = 0;
V secs_6950 = default;
{ V _t6951 = GetC(e_6938, "pivot", ref _ic6952[3484]);
{ V _t6953 = ListOf(_t6951);
{ V _t6954 = GetIdx(_t6953, 0D);
px_6941 = _t6954; }
{ V _t6955 = GetIdx(_t6953, 1D);
py_6942 = _t6955; }
} }
ux_6943 = GetC(e_6938, "ux", ref _ic6952[3485]);
uy_6944 = GetC(e_6938, "uy", ref _ic6952[3486]);
nx_6945 = (-ToNum(uy_6944));
ny_6946 = ux_6943;
A_6947 = InvokeC(poly_6939, "map", ref _mc6968[794], FnTup((V _arrowThis6967, int _argc6956, V _a6958, V _a6959, V _a6960, V _a6961, V[] _rest6957) => {
V x_6964 = default;
V y_6966 = default;
{ V _t6962 = ListOf(_a6958);
{ V _t6963 = GetIdx(_t6962, 0D);
x_6964 = _t6963; }
{ V _t6965 = GetIdx(_t6962, 1D);
y_6966 = _t6965; }
}
return new Tup(((V)((((ToNum(x_6964) - ToNum(px_6941)) * ToNum(ux_6943)) + ((ToNum(y_6966) - ToNum(py_6942)) * ToNum(uy_6944))))), ((V)((((ToNum(x_6964) - ToNum(px_6941)) * nx_6945) + ((ToNum(y_6966) - ToNum(py_6942)) * ToNum(ny_6946))))));
}, 1, "", true));
amax_6948 = InvokeSpread(GV("Math", ref _ic6952[3487]), "max", new ArrBuilder().Spread(InvokeC(A_6947, "map", ref _mc6968[795], Fn((V _arrowThis6976, int _argc6969, V a_6975, V _a6972, V _a6973, V _a6974, V[] _rest6970) => {
return GetI(a_6975, 0);
}, 1, "", true))).V);
amin_6949 = Max(ToNum(InvokeSpread(GV("Math", ref _ic6952[3488]), "min", new ArrBuilder().Spread(InvokeC(A_6947, "map", ref _mc6968[796], Fn((V _arrowThis6984, int _argc6977, V a_6983, V _a6980, V _a6981, V _a6982, V[] _rest6978) => {
return GetI(a_6983, 0);
}, 1, "", true))).V)), (-4D));
secs_6950 = Arr();
{
double i_6985 = 0;
i_6985 = 0D;
while (true) {
if (!((i_6985 <= 13D))) break;
double a_6987 = 0;
double lo_6988 = 0;
double hi_6989 = 0;
double hw_6990 = 0;
double tc_6991 = 0;
double s_6992 = 0;
a_6987 = (amin_6949 + ((((ToNum(amax_6948) - amin_6949) - 0.5) * i_6985) / 13D));
lo_6988 = 1000000000D;
hi_6989 = (-1000000000D);
{
double j_6993 = 0;
j_6993 = 0D;
while (true) {
if (!(Lt(((V)(j_6993)), GetLen(A_6947)))) break;
V p_6995 = default;
V q_6996 = default;
p_6995 = GetIdx(A_6947, j_6993);
q_6996 = GetIdx(A_6947, ((j_6993 + 1D) % ToNum(GetLen(A_6947))));
if (((((ToNum(GetI(p_6995, 0)) - a_6987) * (ToNum(GetI(q_6996, 0)) - a_6987)) <= 0D) && !SEq(GetI(p_6995, 0), GetI(q_6996, 0)))) {
V t_6997 = default;
t_6997 = Add(GetI(p_6995, 1), ((V)((((ToNum(GetI(q_6996, 1)) - ToNum(GetI(p_6995, 1))) * (a_6987 - ToNum(GetI(p_6995, 0)))) / (ToNum(GetI(q_6996, 0)) - ToNum(GetI(p_6995, 0)))))));
lo_6988 = Min(lo_6988, ToNum(t_6997));
hi_6989 = Max(hi_6989, ToNum(t_6997));
}
j_6993++;
}
}
if ((lo_6988 > hi_6989)) {
goto _cont6986;
}
hw_6990 = Max(0.8, ((hi_6989 - lo_6988) / 2D));
tc_6991 = ((hi_6989 + lo_6988) / 2D);
s_6992 = H404((a_6987 / ToNum(amax_6948)), 0D, 1D);
PushC(secs_6950, ref _mc6968[797], Lit(ref _sh[184], _ln[184], ((V)(s_6992)), Add(Add(px_6941, ((V)((a_6987 * ToNum(ux_6943))))), ((V)((tc_6991 * nx_6945)))), Add(Add(py_6942, ((V)((a_6987 * ToNum(uy_6944))))), ((V)((tc_6991 * ToNum(ny_6946))))), ((V)(hw_6990)), ((V)(Max(0.8, ((hw_6990 * 0.55) * (0.3 + (0.7 * H402(((s_6992 - 0.1) / 0.4))))))))));
_cont6986: ;
i_6985++;
}
}
return Lit(ref _sh[185], _ln[185], secs_6950, amax_6948, ((V)(nx_6945)), ny_6946);
return default;
}, 2, "", true);
mk_40 = Fn((V _arrowThis7007, int _argc6998, V tag_7004, V at_7005, V par_7006, V _a7003, V[] _rest6999) => {
MC[] _mc7010 = _mc;
IC[] _ic7009 = _ic;
V e_7008 = default;
e_7008 = InvokeC(GV("document", ref _ic7009[3489]), "createElementNS", ref _mc7010[798], NS_10, tag_7004);
{
foreach (V _k7011 in ForInKeys(at_7005)) {
V k_7012 = default;
k_7012 = _k7011;
InvokeC(e_7008, "setAttribute", ref _mc7010[799], k_7012, GetK(at_7005, k_7012));
}
}
if (Truthy(par_7006)) {
InvokeC(par_7006, "appendChild", ref _mc7010[800], e_7008);
}
return e_7008;
return default;
}, 3, "", true);
star4_41 = Fn((V _arrowThis7022, int _argc7013, V x_7019, V y_7020, V r_7021, V _a7018, V[] _rest7014) => {
return ((V)(JsStrBuf.Begin().S("M").N(H408(ToNum(x_7019))).S(" ").N(H408((ToNum(y_7020) - ToNum(r_7021)))).S(" Q").N(H408(ToNum(x_7019))).S(" ").N(H408(ToNum(y_7020))).S(" ").N(H408(ToNum(Add(x_7019, r_7021)))).S(" ").N(H408(ToNum(y_7020))).S(" Q").N(H408(ToNum(x_7019))).S(" ").N(H408(ToNum(y_7020))).S(" ").N(H408(ToNum(x_7019))).S(" ").N(H408(ToNum(Add(y_7020, r_7021)))).S(" Q").N(H408(ToNum(x_7019))).S(" ").N(H408(ToNum(y_7020))).S(" ").N(H408((ToNum(x_7019) - ToNum(r_7021)))).S(" ").N(H408(ToNum(y_7020))).S(" Q").N(H408(ToNum(x_7019))).S(" ").N(H408(ToNum(y_7020))).S(" ").N(H408(ToNum(x_7019))).S(" ").N(H408((ToNum(y_7020) - ToNum(r_7021)))).S("Z").End()));
}, 3, "", true);
DEFS_42 = Lit(ref _sh[192], _ln[192], Lit(ref _sh[191], _ln[191], ((V)(95.5)), ((V)(17D)), Arr(((V)(50D)), ((V)(46D)), ((V)(29D))), Arr(((V)(50D)), ((V)(73D))), Lit(ref _sh[186], _ln[186], ((V)("#e59a58")), ((V)("#ffb8c6")), ((V)("#ffb3c1")), ((V)("#fff1e2")), ((V)("#e8798f")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("#a86a3a")), ((V)("#e08e48")), ((V)("#f0aa6a")), Arr(((V)("#ffe4c0")), ((V)("#f8b77a")), ((V)("#d98a4a")))), Arr(((V)(50D)), ((V)(78D)), ((V)(22D)), ((V)(13D))), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Lit(ref _sh[187], _ln[187], ((V)((-1D))), Arr(((V)(34D)), ((V)(30D))), Arr(((V)(26D)), ((V)(9D))), ((V)("M22 36 Q20 8 30 10 Q38 14 46 24 Z")), ((V)("M28 28 Q28 16 32 16 Q36 18 40 24 Z"))), Lit(ref _sh[188], _ln[188], ((V)(1D)), Arr(((V)(66D)), ((V)(30D))), Arr(((V)(74D)), ((V)(9D))), ((V)("M78 36 Q80 8 70 10 Q62 14 54 24 Z")), ((V)("M72 28 Q72 16 68 16 Q64 18 60 24 Z")))), Arr(Lit(ref _sh[189], _ln[189], ((V)((-1D))), Arr(((V)(30.6)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)(20D))), Arr(((V)(33.2)), ((V)(68.6)))), Lit(ref _sh[190], _ln[190], ((V)(1D)), Arr(((V)(69.4)), ((V)(76D)), ((V)(6D)), ((V)(8D)), ((V)((-20D)))), Arr(((V)(66.8)), ((V)(68.6))))), Arr(Arr(((V)(52D)), ((V)(86D))), Arr(((V)(74D)), ((V)(92D))), Arr(((V)(92D)), ((V)(82D))), Arr(((V)(88D)), ((V)(66D)))), Arr(Arr(((V)(38D)), ((V)(47D))), Arr(((V)(62D)), ((V)(47D)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(81D)), ((V)((-18D)))), Arr(((V)(51D)), ((V)(90D)), ((V)((-35D)))), Arr(((V)(80D)), ((V)(94D)), ((V)((-36D)))), Arr(((V)(90D)), ((V)(71D)), ((V)((-26D))))), ((V)(4.6)), (true ? V.True : V.False), ((V)(13D)), ((V)((-20D))), (true ? V.True : V.False), (true ? V.True : V.False), ((V)(4D)), Arr(((V)("M36 55 Q27 52.5 18 52")), ((V)("M36 58 Q27 58.5 18 60")), ((V)("M64 55 Q73 52.5 82 52")), ((V)("M64 58 Q73 58.5 82 60"))), ((V)("M44 18 L45 24 M56 18 L55 24")), ((V)("M43 21 L44 28 M50 19 L50 27 M57 21 L56 28"))));
SetC(DEFS_42, "biscuit", NewObj(33).Put("G", ((V)(95.5))).Put("top", ((V)(16D))).Put("head", Arr(((V)(50D)), ((V)(44D)), ((V)(28D)))).Put("neck", Arr(((V)(50D)), ((V)(71D)))).Put("c", Lit(ref _sh[193], _ln[193], ((V)("#e8a45a")), ((V)("#e2a056")), ((V)("#7a4a2a")), ((V)("#c98a50")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#efae62")), Arr(((V)("#ffe2b8")), ((V)("#f2b56c")), ((V)("#d48a3e"))), Arr(((V)("#c98a50")), ((V)("#a8693a")), ((V)("#7c4724"))), ((V)("#ffe2b8")))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("#fff3e0")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[194], _ln[194], ((V)((-1D))), (true ? V.True : V.False), Arr(((V)(19D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)(14D))), Arr(((V)(27D)), ((V)(30D))), Arr(((V)(15D)), ((V)(58D))), ((V)("M28 26 Q14 22 10 36 Q8 52 18 60 Q24 62 26 54 Q26 40 32 32Z"))), Lit(ref _sh[195], _ln[195], ((V)(1D)), (true ? V.True : V.False), Arr(((V)(81D)), ((V)(42D)), ((V)(10.5)), ((V)(18D)), ((V)(9D)), ((V)((-2D))), ((V)((-14D)))), Arr(((V)(73D)), ((V)(30D))), Arr(((V)(85D)), ((V)(58D))), ((V)("M72 26 Q86 22 90 36 Q92 52 82 60 Q76 62 74 54 Q74 40 68 32Z"))))).Put("arms", Arr(Lit(ref _sh[196], _ln[196], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[197], _ln[197], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("tailW", ((V)(6D))).Put("tailRoot", Arr(Arr(((V)(62D)), ((V)(86D))), Arr(((V)(67D)), ((V)(83D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51D)), ((V)(79D)), ((V)((-31D)))), Arr(((V)(60D)), ((V)(74D)), ((V)((-34D)))), Arr(((V)(71D)), ((V)(62D)), ((V)((-27D)))))).Put("tailWag", ((V)(1.7))).Put("tailK", ((V)(8D))).Put("tailTaper", Arr(((V)(0.86)), ((V)(0.36)))).Put("tailShade", ((V)("#c9873f"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("faceExtra", Arr(Lit(ref _sh[198], _ln[198], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[199], _ln[199], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)("M44 22 Q50 18 56 22"))).Put("collar", Lit(ref _sh[201], _ln[201], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#ff6f86")), Lit(ref _sh[200], _ln[200], ((V)(64D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#c8445d")), ((V)("#ff9cb0"))))).Put("tag", Lit(ref _sh[202], _ln[202], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#ffd84a")))).V, ref _ic6386[3490]);
SetC(DEFS_42, "waffles", NewObj(34).Put("G", ((V)(95.5))).Put("top", ((V)(15D))).Put("head", Arr(((V)(50D)), ((V)(46D)), ((V)(30D)), ((V)(26.5)))).Put("neck", Arr(((V)(50D)), ((V)(72D)))).Put("c", Lit(ref _sh[203], _ln[203], ((V)("#e8953e")), ((V)("#e0903c")), ((V)("#fff1de")), ((V)("#ffd29a")), ((V)("#fff1de")), ((V)("#2a1a30")), ((V)("#ff8fa3")), ((V)("#6a3a3a")), ((V)("none")), ((V)("#fff1de")), ((V)("#eda052")), Arr(((V)("#ffd29a")), ((V)("#e8953e")), ((V)("#b86424"))), ((V)("#ffd29a")))).Put("grads", Lit(ref _sh[204], _ln[204], Arr(Arr(((V)("0")), ((V)("#fffaf2"))), Arr(((V)("0.6")), ((V)("#fff1de"))), Arr(((V)("1")), ((V)("#f0d9b8")))))).Put("headD", ((V)("M50 20 Q57.38 14.9 61.86 21.98 Q71 19.63 71.92 27.62 Q81.44 28.38 78.64 36.05 Q87.08 39.81 81 46 Q87.08 52.19 78.64 55.95 Q81.44 63.62 71.92 64.38 Q71 72.37 61.86 70.02 Q57.38 77.1 50 72 Q42.62 77.1 38.14 70.02 Q29 72.37 28.08 64.38 Q18.56 63.62 21.36 55.95 Q12.92 52.19 19 46 Q12.92 39.81 21.36 36.05 Q18.56 28.38 28.08 27.62 Q29 19.63 38.14 21.98 Q42.62 14.9 50 20Z"))).Put("body", Arr(((V)(50D)), ((V)(77D)), ((V)(21D)), ((V)(14D)))).Put("belly", Arr(((V)(50D)), ((V)(80D)), ((V)(12D)), ((V)(9D)), ((V)("url(#wcr)")))).Put("bellyTurn", (true ? V.True : V.False)).Put("feet", Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D))))).Put("pads", Arr(Arr(((V)((-4D))), ((V)(1D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(0D)), ((V)(2D)), ((V)(1.6)), ((V)(1.2))), Arr(((V)(4D)), ((V)(1D)), ((V)(1.6)), ((V)(1.2))))).Put("ears", Arr(Lit(ref _sh[205], _ln[205], ((V)((-1D))), Arr(((V)(33D)), ((V)(34D))), Arr(((V)(28D)), ((V)(7D))), ((V)("M24 40 Q18 14 28 6 Q40 14 42 34Z"))), Lit(ref _sh[206], _ln[206], ((V)(1D)), Arr(((V)(67D)), ((V)(34D))), Arr(((V)(72D)), ((V)(7D))), ((V)("M76 40 Q82 14 72 6 Q60 14 58 34Z"))))).Put("arms", Arr(Lit(ref _sh[207], _ln[207], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[208], _ln[208], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3)))))).Put("tail", Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D))))).Put("eyes", Arr(Arr(((V)(38D)), ((V)(45D))), Arr(((V)(62D)), ((V)(45D))))).Put("eyeR", ((V)(5.2))).Put("tail3", Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(50D)), ((V)(79D)), ((V)((-22.5)))), Arr(((V)(51D)), ((V)(77D)), ((V)((-25.5)))), Arr(((V)(52.5)), ((V)(74D)), ((V)((-26.5)))))).Put("tailWag", ((V)(1.9))).Put("tailK", ((V)(8.5))).Put("tailTaper", Arr(((V)(0.92)), ((V)(0.78)))).Put("tailShade", ((V)("#b86424"))).Put("muzzle", Arr(((V)(50D)), ((V)(56D)), ((V)(15D)), ((V)(11D)))).Put("nose", Arr(((V)(50D)), ((V)(53D)), ((V)(4.4)), ((V)(3.2)))).Put("noseHL", Arr(((V)(48.6)), ((V)(52D)), ((V)(1.4)), ((V)(0.9)))).Put("mouth", Arr(((V)(50D)), ((V)(60D)), ((V)(4.5)))).Put("cheeks", Arr(Arr(((V)(33D)), ((V)(55D))), Arr(((V)(67D)), ((V)(55D))))).Put("tufts", Arr(Lit(ref _sh[209], _ln[209], Arr(((V)(26D)), ((V)(58D))), ((V)("M26 49 Q29.06 46.57 30.5 50.21 Q34.37 49.63 33.79 53.5 Q37.43 54.94 35 58 Q37.43 61.06 33.79 62.5 Q34.37 66.37 30.5 65.79 Q29.06 69.43 26 67 Q22.94 69.43 21.5 65.79 Q17.63 66.37 18.21 62.5 Q14.57 61.06 17 58 Q14.57 54.94 18.21 53.5 Q17.63 49.63 21.5 50.21 Q22.94 46.57 26 49Z"))), Lit(ref _sh[210], _ln[210], Arr(((V)(74D)), ((V)(58D))), ((V)("M74 49 Q77.06 46.57 78.5 50.21 Q82.37 49.63 81.79 53.5 Q85.43 54.94 83 58 Q85.43 61.06 81.79 62.5 Q82.37 66.37 78.5 65.79 Q77.06 69.43 74 67 Q70.94 69.43 69.5 65.79 Q65.63 66.37 66.21 62.5 Q62.57 61.06 65 58 Q62.57 54.94 66.21 53.5 Q65.63 49.63 69.5 50.21 Q70.94 46.57 74 49Z"))))).Put("faceExtra", Arr(Lit(ref _sh[211], _ln[211], ((V)("M50 30 Q54.77 28.38 57 30.8 Q63.02 30.42 62.12 33 Q67.79 33.96 64 36 Q67.79 38.04 62.12 39 Q63.02 41.58 57 41.2 Q54.77 43.62 50 42 Q45.23 43.62 43 41.2 Q36.98 41.58 37.88 39 Q32.21 38.04 36 36 Q32.21 33.96 37.88 33 Q36.98 30.42 43 30.8 Q45.23 28.38 50 30Z")), ((V)("url(#wcr)")), ((V)(0.85))), Lit(ref _sh[212], _ln[212], ((V)("M44 20 Q50 16 56 20 Q54 30 50 34 Q46 30 44 20Z")), ((V)("#fff1de")), ((V)(0.9))), Lit(ref _sh[213], _ln[213], ((V)("M50 56 L50 59")), ((V)("#6a3a3a")), ((V)(1.2))), Lit(ref _sh[214], _ln[214], ((V)("M47.5 61 Q50 67 52.5 61Z")), ((V)("#ff7f96"))))).Put("whiskers", Arr()).Put("stripes", ((V)(""))).Put("back", ((V)(""))).Put("collar", Lit(ref _sh[216], _ln[216], ((V)("M30 66 Q50 74 70 66 L70 70 Q50 78 30 70Z")), ((V)("#b86424")), Lit(ref _sh[215], _ln[215], ((V)(66D)), ((V)(4D)), ((V)(1.5)), ((V)(4D)), ((V)(20D)), ((V)(20D)), ((V)("#7e3f12")), ((V)("#d9894a")), ((V)("#f2c48c"))))).Put("tag", Lit(ref _sh[217], _ln[217], ((V)(50D)), ((V)(74D)), ((V)(3.4)), ((V)("#fff8ee")), Arr(((V)("#ffffff")), ((V)("#efece6")), ((V)("#b3ada2")), ((V)("#8a8478"))))).V, ref _ic6386[3491]);
SetC(DEFS_42, "truffle", Lit(ref _sh[227], _ln[227], ((V)(95.5)), ((V)(21D)), Arr(((V)(50D)), ((V)(47D)), ((V)(30D)), ((V)(26D))), Arr(((V)(50D)), ((V)(72D))), Lit(ref _sh[218], _ln[218], ((V)("#f095ad")), ((V)("#f4a3b8")), ((V)("#d9718f")), ((V)("#f59ab2")), ((V)("#ff9fb6")), ((V)("#b8506e")), ((V)("#ff7f9a")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#ffb3c6")), Arr(((V)("#ffe6ec")), ((V)("#ffb8c8")), ((V)("#ee8aa6")))), Lit(ref _sh[219], _ln[219], Arr(Arr(((V)("0")), ((V)("#fff6f8"))), Arr(((V)("0.6")), ((V)("#ffe2ea"))), Arr(((V)("1")), ((V)("#f7c3d1"))))), Arr(((V)(50D)), ((V)(77D)), ((V)(23D)), ((V)(15.5))), Arr(((V)(50D)), ((V)(80D)), ((V)(14D)), ((V)(10D)), ((V)("url(#pcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(38D)), ((V)(90D))), Arr(((V)(62D)), ((V)(90D)))), Arr(Arr(((V)(0D)), ((V)(3.2)), ((V)(5.6)), ((V)(1.6)))), Arr(Lit(ref _sh[220], _ln[220], ((V)((-1D))), Arr(((V)(32D)), ((V)(30D))), Arr(((V)(27D)), ((V)(13.5))), ((V)("M25 33 Q16 16 28 13 Q38 16 39 27 Z")), ((V)("M27 28 Q22 18 29 17 Q35 19 35 26 Z"))), Lit(ref _sh[221], _ln[221], ((V)(1D)), Arr(((V)(68D)), ((V)(30D))), Arr(((V)(73D)), ((V)(13.5))), ((V)("M75 33 Q84 16 72 13 Q62 16 61 27 Z")), ((V)("M73 28 Q78 18 71 17 Q65 19 65 26 Z")))), Arr(Lit(ref _sh[222], _ln[222], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)(15D))), Arr(((V)(32.7)), ((V)(69.3)))), Lit(ref _sh[223], _ln[223], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(6D)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(67.3)), ((V)(69.3))))), Arr(Arr(((V)(72D)), ((V)(78D))), Arr(((V)(86D)), ((V)(77D))), Arr(((V)(89D)), ((V)(65D))), Arr(((V)(84D)), ((V)(57D)))), Arr(Arr(((V)(37D)), ((V)(43.5))), Arr(((V)(63D)), ((V)(43.5)))), ((V)(5.2)), Arr(Arr(((V)(50D)), ((V)(80D)), ((V)((-16D)))), Arr(((V)(51.5)), ((V)(79D)), ((V)((-24D)))), Arr(((V)(58D)), ((V)(77D)), ((V)((-28D)))), Arr(((V)(66D)), ((V)(76D)), ((V)((-27D)))), Arr(((V)(73D)), ((V)(75D)), ((V)((-24D)))), Arr(((V)(78D)), ((V)(72D)), ((V)((-21D)))), Arr(((V)(79.5)), ((V)(68.5)), ((V)((-19.5)))), Arr(((V)(77D)), ((V)(66.5)), ((V)((-19.5)))), Arr(((V)(74.5)), ((V)(68D)), ((V)((-20.5)))), Arr(((V)(75.5)), ((V)(71D)), ((V)((-21.5)))), Arr(((V)(78D)), ((V)(71.5)), ((V)((-21D))))), ((V)(1.3)), ((V)(2.1)), Arr(((V)(1D)), ((V)(0.78))), ((V)("#d9718f")), Arr(((V)(50D)), ((V)(56D)), ((V)(10D)), ((V)(7D))), V.Null, Arr(((V)(50D)), ((V)(64.6)), ((V)(4.6))), Arr(Arr(((V)(27D)), ((V)(54D))), Arr(((V)(73D)), ((V)(54D)))), Arr(Lit(ref _sh[224], _ln[224], ((V)("M44.60 56.00 C44.60 54.62 45.36 53.50 46.30 53.50 C47.24 53.50 48.00 54.62 48.00 56.00 C48.00 57.38 47.24 58.50 46.30 58.50 C45.36 58.50 44.60 57.38 44.60 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[225], _ln[225], ((V)("M52.00 56.00 C52.00 54.62 52.76 53.50 53.70 53.50 C54.64 53.50 55.40 54.62 55.40 56.00 C55.40 57.38 54.64 58.50 53.70 58.50 C52.76 58.50 52.00 57.38 52.00 56.00Z")), ((V)("#b8506e"))), Lit(ref _sh[226], _ln[226], ((V)("M44.50 52.60 C44.50 51.99 45.84 51.50 47.50 51.50 C49.16 51.50 50.50 51.99 50.50 52.60 C50.50 53.21 49.16 53.70 47.50 53.70 C45.84 53.70 44.50 53.21 44.50 52.60Z")), ((V)("#ffffff")), ((V)(0.45)))), Arr(), ((V)("")), ((V)(""))), ref _ic6386[3492]);
SetC(DEFS_42, "ribbit", Lit(ref _sh[240], _ln[240], ((V)(95.5)), ((V)(19D)), Arr(((V)(50D)), ((V)(46D)), ((V)(34D)), ((V)(27D))), Arr(((V)(50D)), ((V)(70D))), Lit(ref _sh[228], _ln[228], ((V)("#b9e88e")), ((V)("#9fdb66")), ((V)("#fff2b8")), ((V)("#3f7a26")), ((V)("#ff4f86")), ((V)("#6a3a3a")), ((V)("none")), ((V)("none")), ((V)("#9fdb66")), Arr(((V)("#ecffc6")), ((V)("#9fdb66")), ((V)("#5fa63a")))), Lit(ref _sh[229], _ln[229], Arr(Arr(((V)("0")), ((V)("#fffbe2"))), Arr(((V)("0.6")), ((V)("#fff2b8"))), Arr(((V)("1")), ((V)("#f2dc8c"))))), Arr(((V)(50D)), ((V)(78D)), ((V)(23D)), ((V)(15D))), Arr(((V)(50D)), ((V)(81D)), ((V)(15D)), ((V)(10D)), ((V)("url(#fcr)"))), (true ? V.True : V.False), Arr(Arr(((V)(34D)), ((V)(90D))), Arr(((V)(66D)), ((V)(90D)))), Arr(((V)(10.5)), ((V)(5D)), ((V)(8D))), Arr(Arr(((V)((-5D))), ((V)(3.2)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(0D)), ((V)(4D)), ((V)(2.3)), ((V)(2.1))), Arr(((V)(5D)), ((V)(3.2)), ((V)(2.3)), ((V)(2.1)))), Arr(Lit(ref _sh[230], _ln[230], Arr(((V)(33D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M21.00 31.00 C21.00 24.37 26.37 19.00 33.00 19.00 C39.63 19.00 45.00 24.37 45.00 31.00 C45.00 37.63 39.63 43.00 33.00 43.00 C26.37 43.00 21.00 37.63 21.00 31.00Z")), ((V)("url(#g)"))), Lit(ref _sh[231], _ln[231], Arr(((V)(67D)), ((V)(31D))), ((V)(12D)), ((V)(3D)), Arr(((V)(0D)), ((V)(0D)), ((V)(8D))), ((V)("M55.00 31.00 C55.00 24.37 60.37 19.00 67.00 19.00 C73.63 19.00 79.00 24.37 79.00 31.00 C79.00 37.63 73.63 43.00 67.00 43.00 C60.37 43.00 55.00 37.63 55.00 31.00Z")), ((V)("url(#g)")))), (true ? V.True : V.False), Arr(), Arr(Lit(ref _sh[232], _ln[232], ((V)((-1D))), Arr(((V)(30.6)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)(15D))), Arr(((V)(33.1)), ((V)(69.5)))), Lit(ref _sh[233], _ln[233], ((V)(1D)), Arr(((V)(69.4)), ((V)(77D)), ((V)(5.5)), ((V)(8D)), ((V)((-15D)))), Arr(((V)(66.9)), ((V)(69.5))))), Arr(Arr(((V)(33.5)), ((V)(32D))), Arr(((V)(66.5)), ((V)(32D)))), ((V)(5.6)), V.Null, V.Null, Arr(((V)(50D)), ((V)(52.4)), ((V)(3.8))), Arr(Arr(((V)(26D)), ((V)(56D))), Arr(((V)(74D)), ((V)(56D)))), Arr(Lit(ref _sh[234], _ln[234], ((V)("M41.80 37.00 C41.80 35.78 42.78 34.80 44.00 34.80 C45.22 34.80 46.20 35.78 46.20 37.00 C46.20 38.22 45.22 39.20 44.00 39.20 C42.78 39.20 41.80 38.22 41.80 37.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[235], _ln[235], ((V)("M55.40 38.50 C55.40 37.62 56.12 36.90 57.00 36.90 C57.88 36.90 58.60 37.62 58.60 38.50 C58.60 39.38 57.88 40.10 57.00 40.10 C56.12 40.10 55.40 39.38 55.40 38.50Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[236], _ln[236], ((V)("M21.20 48.00 C21.20 47.01 22.01 46.20 23.00 46.20 C23.99 46.20 24.80 47.01 24.80 48.00 C24.80 48.99 23.99 49.80 23.00 49.80 C22.01 49.80 21.20 48.99 21.20 48.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[237], _ln[237], ((V)("M75.00 47.00 C75.00 45.90 75.90 45.00 77.00 45.00 C78.10 45.00 79.00 45.90 79.00 47.00 C79.00 48.10 78.10 49.00 77.00 49.00 C75.90 49.00 75.00 48.10 75.00 47.00Z")), ((V)("#5f9e38")), ((V)(0.45))), Lit(ref _sh[238], _ln[238], ((V)("M45.60 47.00 C45.60 46.50 46.00 46.10 46.50 46.10 C47.00 46.10 47.40 46.50 47.40 47.00 C47.40 47.50 47.00 47.90 46.50 47.90 C46.00 47.90 45.60 47.50 45.60 47.00Z")), ((V)("#3f7a26"))), Lit(ref _sh[239], _ln[239], ((V)("M52.60 47.00 C52.60 46.50 53.00 46.10 53.50 46.10 C54.00 46.10 54.40 46.50 54.40 47.00 C54.40 47.50 54.00 47.90 53.50 47.90 C53.00 47.90 52.60 47.50 52.60 47.00Z")), ((V)("#3f7a26")))), Arr(), ((V)("")), ((V)(""))), ref _ic6386[3493]);
REST_43 = NewObj(54).Put("sblur", ((V)(0D))).Put("x", ((V)(0D))).Put("lift", ((V)(0D))).Put("tilt", ((V)(0D))).Put("sq", ((V)(0D))).Put("lean", ((V)(0D))).Put("bend", ((V)(0D))).Put("spin", ((V)(0D))).Put("turn", ((V)(0D))).Put("hyaw", ((V)(0D))).Put("twist", ((V)(0D))).Put("pitch", ((V)(0D))).Put("htilt", ((V)(0D))).Put("armL", ((V)(0D))).Put("armR", ((V)(0D))).Put("earL", ((V)(0D))).Put("earR", ((V)(0D))).Put("wag", ((V)(0D))).Put("curl", ((V)(0D))).Put("footL", ((V)(0D))).Put("footR", ((V)(0D))).Put("lx", ((V)(0D))).Put("ly", ((V)(0D))).Put("close", ((V)(0D))).Put("sl", ((V)(0D))).Put("winkL", ((V)(0D))).Put("winkR", ((V)(0D))).Put("hap", ((V)(0D))).Put("wide", ((V)(0D))).Put("smile", ((V)(0D))).Put("open", ((V)(0D))).Put("mw", ((V)(1D))).Put("frown", ((V)(0D))).Put("blush", ((V)(0D))).Put("hLx", ((V)(0D))).Put("hLy", ((V)(0D))).Put("hLz", ((V)(0D))).Put("hRx", ((V)(0D))).Put("hRy", ((V)(0D))).Put("hRz", ((V)(0D))).Put("puff", ((V)(0D))).Put("tongue", ((V)(0D))).Put("sqz", ((V)(0D))).Put("cross", ((V)(0D))).Put("teary", ((V)(0D))).Put("red", ((V)(0D))).Put("green", ((V)(0D))).Put("sit", ((V)(0D))).Put("bristle", ((V)(0D))).Put("dbb", ((V)(0D))).Put("dbh", ((V)(0D))).Put("dbs", ((V)(0D))).Put("wsk", ((V)(0D))).Put("noArm", ((V)(0D))).V;
AR_44 = Fn((V _arrowThis7030, int _argc7023, V K_7029, V _a7026, V _a7027, V _a7028, V[] _rest7024) => {
return Lit(ref _sh[241], _ln[241], K_7029, K_7029);
}, 1, "", true);
ER_45 = Fn((V _arrowThis7038, int _argc7031, V K_7037, V _a7034, V _a7035, V _a7036, V[] _rest7032) => {
return Lit(ref _sh[242], _ln[242], K_7037, K_7037);
}, 1, "", true);
STATES_46 = Lit(ref _sh[258], _ln[258], Lit(ref _sh[244], _ln[244], ((V)(1600D)), Lit(ref _sh[243], _ln[243], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(800D)), ((V)((-0.03))), ((V)("s"))), Arr(((V)(1600D)), ((V)(0D)), ((V)("s")))))), Lit(ref _sh[246], _ln[246], ((V)(1600D)), Lit(ref _sh[245], _ln[245], Arr(Arr(((V)(0D)), ((V)(0D)))))), Lit(ref _sh[247], _ln[247], ((V)(3200D)), (true ? V.True : V.False), NewObj(12).Put("close", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)((-0.35)))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(6D))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0.3))))).Put("curl", Arr(Arr(((V)(0D)), ((V)((-0.3)))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(0.85))))).Put("lx", Arr(Arr(((V)(0D)), ((V)(0D))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(8D)))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(6D)))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0.02))), Arr(((V)(1600D)), ((V)(0.075)), ((V)("s"))), Arr(((V)(3200D)), ((V)(0.02)), ((V)("s"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1600D)), ((V)(1.2)), ((V)("s"))), Arr(((V)(3200D)), ((V)(0D)), ((V)("s"))))).V), Lit(ref _sh[249], _ln[249], ((V)(8400D)), (true ? V.True : V.False), Lit(ref _sh[248], _ln[248], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(4200D)), ((V)(0.012)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.025))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(0.9)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-0.9))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(1.4)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-1.4))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2100D)), ((V)(9D)), ((V)("s"))), Arr(((V)(4200D)), ((V)(0D)), ((V)("s"))), Arr(((V)(6300D)), ((V)((-9D))), ((V)("s"))), Arr(((V)(8400D)), ((V)(0D)), ((V)("s")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(5200D)), ((V)(0D))), Arr(((V)(5280D)), ((V)((-9D))), ((V)("o"))), Arr(((V)(5420D)), ((V)(4D)), ((V)("io"))), Arr(((V)(5600D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[251], _ln[251], ((V)(6590D)), ((V)(0.4)), ((V)(0D)), Arr(Arr(((V)(1080D)), ((V)("blink"))), Arr(((V)(3740D)), ((V)("blink"))), Arr(((V)(5350D)), ((V)("blink")))), Lit(ref _sh[250], _ln[250], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(160D)), ((V)((-0.85))), ((V)("o"))), Arr(((V)(420D)), ((V)((-0.85))), ((V)("l"))), Arr(((V)(580D)), ((V)(0.85)), ((V)("o"))), Arr(((V)(880D)), ((V)(0.85)), ((V)("l"))), Arr(((V)(1080D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1780D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1940D)), ((V)((-0.8))), ((V)("o"))), Arr(((V)(2240D)), ((V)((-0.8))), ((V)("l"))), Arr(((V)(3740D)), ((V)(0.8)), ((V)("io"))), Arr(((V)(3990D)), ((V)(0.8)), ((V)("l"))), Arr(((V)(4190D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1780D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1940D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(2240D)), ((V)((-0.6))), ((V)("l"))), Arr(((V)(3740D)), ((V)((-0.55))), ((V)("io"))), Arr(((V)(3990D)), ((V)((-0.55))), ((V)("l"))), Arr(((V)(4190D)), ((V)(0.8)), ((V)("io"))), Arr(((V)(4890D)), ((V)(0.8)), ((V)("l"))), Arr(((V)(5090D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)(9D)), ((V)("io"))), Arr(((V)(1880D)), ((V)(9D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5350D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(5850D)), ((V)((-8D))), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(1880D)), ((V)((-6D))), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4050D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4500D)), ((V)(3D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(3D)), ((V)("l"))), Arr(((V)(5350D)), ((V)(4D)), ((V)("io"))), Arr(((V)(5850D)), ((V)(4D)), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1460D)), ((V)(4D)), ((V)("io"))), Arr(((V)(1880D)), ((V)(4D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0D)), ((V)("io"))), Arr(((V)(4050D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4500D)), ((V)(3D)), ((V)("io"))), Arr(((V)(4950D)), ((V)(3D)), ((V)("l"))), Arr(((V)(5350D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(5850D)), ((V)((-6D))), ((V)("l"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1880D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2300D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(3050D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3800D)), ((V)(0.5)), ((V)("o"))), Arr(((V)(4050D)), ((V)(0.5)), ((V)("l"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1880D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2300D)), ((V)(0.06)), ((V)("io"))), Arr(((V)(3050D)), ((V)(0.12)), ((V)("i"))), Arr(((V)(3800D)), ((V)(0.06)), ((V)("o"))), Arr(((V)(4050D)), ((V)(0.06)), ((V)("l"))), Arr(((V)(4500D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(4950D)), ((V)((-0.2))), ((V)("l"))), Arr(((V)(5350D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(4950D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5350D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0.6)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-0.22))), ((V)("io"))), Arr(((V)(4000D)), ((V)(0.22)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(4000D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)(10D)), ((V)("io"))), Arr(((V)(4000D)), ((V)((-10D))), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1150D)), ((V)(0D)), ((V)("l"))), Arr(((V)(1550D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(1950D)), ((V)(1.5)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-3.3))), ((V)("io"))), Arr(((V)(4000D)), ((V)(3.3)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(5000D)), ((V)(0D)), ((V)("l"))), Arr(((V)(5450D)), ((V)((-1.5))), ((V)("io"))), Arr(((V)(5950D)), ((V)((-1.5))), ((V)("l"))), Arr(((V)(6350D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2560D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(4060D)), ((V)(2D)), ((V)("io"))), Arr(((V)(4660D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2080D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2560D)), ((V)(2D)), ((V)("io"))), Arr(((V)(4060D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(4660D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2060D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(4000D)), ((V)(6D)), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2060D)), ((V)(0D)), ((V)("l"))), Arr(((V)(2500D)), ((V)(6D)), ((V)("io"))), Arr(((V)(4000D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(4600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(4100D)), ((V)(0D)), ((V)("l"))), Arr(((V)(4550D)), ((V)(0.025)), ((V)("io"))), Arr(((V)(5000D)), ((V)(0.025)), ((V)("l"))), Arr(((V)(5400D)), ((V)(0D)), ((V)("io"))), Arr(((V)(6270D)), ((V)(0D)), ((V)("l"))), Arr(((V)(6590D)), ((V)(0D)), ((V)("io")))))), Lit(ref _sh[252], _ln[252], ((V)(5400D)), ((V)(1800D)), NewObj(8).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)((-0.05))), ((V)("o"))), Arr(((V)(480D)), ((V)(0.38)), ((V)("io"))), Arr(((V)(900D)), ((V)(0.4)), ((V)("l"))), Arr(((V)(1030D)), ((V)((-0.18))), ((V)("o"))), Arr(((V)(1180D)), ((V)(0.08)), ((V)("io"))), Arr(((V)(1340D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(1520D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.85)), ((V)("o"))), Arr(((V)(920D)), ((V)(0.85))), Arr(((V)(1040D)), ((V)(0D)), ((V)("o"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(1D)), ((V)("o"))), Arr(((V)(1500D)), ((V)(1D))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1000D)), ((V)(0D))), Arr(((V)(1080D)), ((V)(0.45)), ((V)("o"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(980D)), ((V)(0D))), Arr(((V)(1110D)), ((V)(3.5)), ((V)("o"))), Arr(((V)(1240D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(18D)), ((V)("io"))), Arr(((V)(900D)), ((V)(20D))), Arr(((V)(1050D)), ((V)((-4D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(480D)), ((V)(12D)), ((V)("io"))), Arr(((V)(900D)), ((V)(14D))), Arr(((V)(1050D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io")))))).Put("blush", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(600D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(1000D)), ((V)(0.6))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[253], _ln[253], ((V)(5400D)), Arr(Arr(((V)(1750D)), ((V)("blink"))), Arr(((V)(4450D)), ((V)("blink")))), NewObj(7).Put("spin", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-25D))), ((V)("io"))), Arr(((V)(1450D)), ((V)(375D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(360D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(360D))), Arr(((V)(3200D)), ((V)(335D)), ((V)("io"))), Arr(((V)(4150D)), ((V)(735D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(720D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(900D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3600D)), ((V)((-0.5))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(500D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(700D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(1250D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1450D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(1600D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)(0.14)), ((V)("io"))), Arr(((V)(3400D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(3950D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4150D)), ((V)(0.14)), ((V)("o"))), Arr(((V)(4300D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(4500D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(550D)), ((V)(0D))), Arr(((V)(850D)), ((V)(4D)), ((V)("o"))), Arr(((V)(1200D)), ((V)(4D))), Arr(((V)(1450D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3250D)), ((V)(0D))), Arr(((V)(3550D)), ((V)(4D)), ((V)("o"))), Arr(((V)(3900D)), ((V)(4D))), Arr(((V)(4150D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(750D)), ((V)(35D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(35D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(3450D)), ((V)(35D)), ((V)("o"))), Arr(((V)(4000D)), ((V)(35D))), Arr(((V)(4200D)), ((V)(0D)), ((V)("io")))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(1700D)), ((V)(0.7))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(4400D)), ((V)(0.7))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(1700D)), ((V)(1D))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2900D)), ((V)(0D))), Arr(((V)(3400D)), ((V)(1D)), ((V)("io"))), Arr(((V)(4400D)), ((V)(1D))), Arr(((V)(4800D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[254], _ln[254], ((V)(5700D)), ((V)(1900D)), NewObj(7).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0D))), Arr(((V)(330D)), ((V)(0.24)), ((V)("io"))), Arr(((V)(410D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(640D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(780D)), ((V)((-0.12))), ((V)("i"))), Arr(((V)(820D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(960D)), ((V)((-0.07))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.035)), ((V)("io"))), Arr(((V)(1260D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(380D)), ((V)(0D))), Arr(((V)(620D)), ((V)(18D)), ((V)("o"))), Arr(((V)(820D)), ((V)(0D)), ((V)("i"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-12D))), ((V)("io"))), Arr(((V)(460D)), ((V)(38D)), ((V)("o"))), Arr(((V)(700D)), ((V)(26D)), ((V)("io"))), Arr(((V)(830D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(450D)), ((V)(10D)), ((V)("o"))), Arr(((V)(650D)), ((V)(2D)), ((V)("io"))), Arr(((V)(830D)), ((V)(12D)), ((V)("o"))), Arr(((V)(1000D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io")))))).Put("ly", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(250D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(450D)), ((V)((-0.6))), ((V)("o"))), Arr(((V)(850D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(330D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(500D)), ((V)(0.3)), ((V)("o"))), Arr(((V)(820D)), ((V)((-0.2))), ((V)("io"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.6)), ((V)("io"))), Arr(((V)(430D)), ((V)(0D)), ((V)("io"))), Arr(((V)(800D)), ((V)(0D))), Arr(((V)(840D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(1100D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[255], _ln[255], ((V)(7200D)), ((V)(2400D)), NewObj(10).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0.2)), ((V)("io"))), Arr(((V)(270D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(600D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(640D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(760D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(860D)), ((V)(0.18)), ((V)("io"))), Arr(((V)(930D)), ((V)((-0.16))), ((V)("o"))), Arr(((V)(1140D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(1260D)), ((V)((-0.1))), ((V)("i"))), Arr(((V)(1300D)), ((V)(0.26)), ((V)("o"))), Arr(((V)(1440D)), ((V)((-0.06))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0.03)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)(13D)), ((V)("o"))), Arr(((V)(640D)), ((V)(0D)), ((V)("i"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(13D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("i"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(240D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-7D))), ((V)("io"))), Arr(((V)(700D)), ((V)(0D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D))), Arr(((V)(1100D)), ((V)(7D)), ((V)("io"))), Arr(((V)(1360D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(440D)), ((V)((-3D))), ((V)("io"))), Arr(((V)(720D)), ((V)(4D)), ((V)("io"))), Arr(((V)(900D)), ((V)(0D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(3D)), ((V)("io"))), Arr(((V)(1380D)), ((V)((-4D))), ((V)("io"))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)((-8D))), ((V)("io"))), Arr(((V)(330D)), ((V)(48D)), ((V)("o"))), Arr(((V)(640D)), ((V)(40D))), Arr(((V)(700D)), ((V)(24D)), ((V)("io"))), Arr(((V)(860D)), ((V)((-6D))), ((V)("io"))), Arr(((V)(990D)), ((V)(48D)), ((V)("o"))), Arr(((V)(1300D)), ((V)(40D))), Arr(((V)(1400D)), ((V)(24D)), ((V)("io"))), Arr(((V)(1800D)), ((V)(0D)), ((V)("io")))))).Put("wag", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(16D)), ((V)("io"))), Arr(((V)(600D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(900D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1200D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(1500D)), ((V)(16D)), ((V)("io"))), Arr(((V)(1800D)), ((V)((-16D))), ((V)("io"))), Arr(((V)(2100D)), ((V)(10D)), ((V)("io"))), Arr(((V)(2400D)), ((V)(0D)), ((V)("io"))))).Put("hap", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(1D))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0.5))))).Put("ly", Arr(Arr(((V)(0D)), ((V)((-0.3)))))).V), Lit(ref _sh[256], _ln[256], ((V)(5200D)), Arr(Arr(((V)(2400D)), ((V)("blink2")))), NewObj(14).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(200D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0.16)), ((V)("o"))), Arr(((V)(380D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(700D)), ((V)((-0.12))), ((V)("io"))), Arr(((V)(900D)), ((V)(0.12)), ((V)("o"))), Arr(((V)(1050D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(1200D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)(0.1)), ((V)("o"))), Arr(((V)(3900D)), ((V)((-0.15))), ((V)("o"))), Arr(((V)(4200D)), ((V)((-0.05))), ((V)("io"))), Arr(((V)(4350D)), ((V)(0.08)), ((V)("o"))), Arr(((V)(4550D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(560D)), ((V)(9D)), ((V)("o"))), Arr(((V)(880D)), ((V)(0D)), ((V)("i"))), Arr(((V)(3820D)), ((V)(0D))), Arr(((V)(4020D)), ((V)(6D)), ((V)("o"))), Arr(((V)(4300D)), ((V)(0D)), ((V)("i"))))).Put("x", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(880D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(2500D)), ((V)((-7D)))), Arr(((V)(3300D)), ((V)(0D)), ((V)("io"))))).Put("lean", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-5D))), ((V)("o"))), Arr(((V)(880D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1100D)), ((V)(1.5)), ((V)("io"))), Arr(((V)(1400D)), ((V)(0D)), ((V)("io"))))).Put("tilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(500D)), ((V)((-7D))), ((V)("o"))), Arr(((V)(900D)), ((V)((-2D))), ((V)("io"))), Arr(((V)(1300D)), ((V)(0D)), ((V)("io"))))).Put("wide", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(340D)), ((V)(1D)), ((V)("o"))), Arr(((V)(2300D)), ((V)(1D))), Arr(((V)(2700D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.3))), Arr(((V)(3800D)), ((V)(1D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(1D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.7)), ((V)("o"))), Arr(((V)(1900D)), ((V)(0.65))), Arr(((V)(2300D)), ((V)(0.15)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0.1))), Arr(((V)(3800D)), ((V)(0.65)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.55))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(280D)), ((V)(1D))), Arr(((V)(360D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(2300D)), ((V)(0.6))), Arr(((V)(2700D)), ((V)(1D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(1D))), Arr(((V)(3800D)), ((V)(0.6)), ((V)("o"))), Arr(((V)(4500D)), ((V)(0.6))), Arr(((V)(4900D)), ((V)(1D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)(34D)), ((V)("o"))), Arr(((V)(1900D)), ((V)(30D))), Arr(((V)(2400D)), ((V)(8D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(8D))), Arr(((V)(3800D)), ((V)(34D)), ((V)("o"))), Arr(((V)(4500D)), ((V)(30D))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(380D)), ((V)((-12D))), ((V)("o"))), Arr(((V)(1700D)), ((V)((-10D)))), Arr(((V)(2100D)), ((V)(0D)), ((V)("io"))), Arr(((V)(3700D)), ((V)(0D))), Arr(((V)(3800D)), ((V)((-10D))), ((V)("o"))), Arr(((V)(4500D)), ((V)((-8D)))), Arr(((V)(4900D)), ((V)(0D)), ((V)("io")))))).Put("lx", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2500D)), ((V)(0D))), Arr(((V)(2650D)), ((V)((-0.9))), ((V)("o"))), Arr(((V)(3000D)), ((V)((-0.9)))), Arr(((V)(3150D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(3550D)), ((V)(0.9))), Arr(((V)(3700D)), ((V)(0D)), ((V)("io"))))).Put("turn", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2550D)), ((V)(0D))), Arr(((V)(2900D)), ((V)((-0.35))), ((V)("io"))), Arr(((V)(3100D)), ((V)((-0.35)))), Arr(((V)(3450D)), ((V)(0.35)), ((V)("io"))), Arr(((V)(3600D)), ((V)(0.35))), Arr(((V)(3800D)), ((V)(0D)), ((V)("io"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0D))), Arr(((V)(450D)), ((V)(0.25)), ((V)("o"))), Arr(((V)(1500D)), ((V)(0.2))), Arr(((V)(2000D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(350D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(2000D)), ((V)(0.6))), Arr(((V)(2600D)), ((V)(0D)), ((V)("io"))))).V), Lit(ref _sh[257], _ln[257], ((V)(9000D)), (true ? V.True : V.False), Arr(Arr(((V)(8550D)), ((V)("blink2")))), NewObj(10).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.9)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.9))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io"))))).Put("mw", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(1D)), ((V)("io"))))).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)((-0.08))), ((V)("io"))), Arr(((V)(1100D)), ((V)((-0.08)))), Arr(((V)(1500D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(2800D)), ((V)(0.05))), Arr(((V)(4100D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(5400D)), ((V)(0.03)), ((V)("s"))), Arr(((V)(6700D)), ((V)(0.09)), ((V)("s"))), Arr(((V)(8000D)), ((V)(0.05)), ((V)("s"))), Arr(((V)(8250D)), ((V)((-0.1))), ((V)("o"))), Arr(((V)(8500D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(8800D)), ((V)(0D)), ((V)("io"))))).Spread(Call(AR_44, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(36D)), ((V)("io"))), Arr(((V)(1100D)), ((V)(36D))), Arr(((V)(1500D)), ((V)(0D)), ((V)("io")))))).Put("close", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.75)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.75))), Arr(((V)(1500D)), ((V)(0.45)), ((V)("io"))), Arr(((V)(2000D)), ((V)(0.7)), ((V)("io"))), Arr(((V)(2300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(2800D)), ((V)(1D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(1D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("o"))))).Put("pitch", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(300D)), ((V)(0.4)), ((V)("io"))), Arr(((V)(1100D)), ((V)(0.4))), Arr(((V)(1600D)), ((V)(0D)), ((V)("io"))), Arr(((V)(2800D)), ((V)((-0.4))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.4)))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Put("htilt", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(7D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(7D))), Arr(((V)(8450D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(8D)), ((V)("io"))), Arr(((V)(8200D)), ((V)(8D))), Arr(((V)(8300D)), ((V)((-6D))), ((V)("o"))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io")))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3300D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(8200D)), ((V)(0.3))), Arr(((V)(8400D)), ((V)(0D)), ((V)("io"))))).Put("curl", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2800D)), ((V)(0D))), Arr(((V)(3400D)), ((V)((-0.3))), ((V)("io"))), Arr(((V)(8200D)), ((V)((-0.3)))), Arr(((V)(8600D)), ((V)(0D)), ((V)("io"))))).V));
RELEASE_47 = Lit(ref _sh[259], _ln[259], ((V)(1000D)), NewObj(5).Put("sq", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(110D)), ((V)((-0.2))), ((V)("o"))), Arr(((V)(250D)), ((V)(0.1)), ((V)("io"))), Arr(((V)(390D)), ((V)((-0.04))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io"))))).Put("lift", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(3D)), ((V)("o"))), Arr(((V)(270D)), ((V)(0D)), ((V)("i"))))).Put("smile", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(150D)), ((V)(0.8)), ((V)("o"))), Arr(((V)(700D)), ((V)(0.8))), Arr(((V)(1000D)), ((V)(0D)), ((V)("io"))))).Put("open", Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io"))))).Spread(Call(ER_45, V.Undef, Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(120D)), ((V)((-8D))), ((V)("o"))), Arr(((V)(300D)), ((V)(6D)), ((V)("io"))), Arr(((V)(500D)), ((V)(0D)), ((V)("io")))))).V);
POKE_48 = Fn((V _arrowThis7046, int _argc7039, V s_7045, V _a7042, V _a7043, V _a7044, V[] _rest7040) => {
return Lit(ref _sh[261], _ln[261], ((V)(1100D)), Lit(ref _sh[260], _ln[260], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(70D)), ((V)((4D * ToNum(s_7045)))), ((V)("o"))), Arr(((V)(300D)), ((V)(((-1.6) * ToNum(s_7045)))), ((V)("io"))), Arr(((V)(540D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(40D)), ((V)(1D)), ((V)("o"))), Arr(((V)(170D)), ((V)(1D))), Arr(((V)(300D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(1D)), ((V)("o"))), Arr(((V)(850D)), ((V)(1D))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(280D)), ((V)(0D))), Arr(((V)(360D)), ((V)(0.35)), ((V)("o"))), Arr(((V)(850D)), ((V)(0.3))), Arr(((V)(1050D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(60D)), ((V)(0.06)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.03))), ((V)("io"))), Arr(((V)(380D)), ((V)(0.05)), ((V)("io"))), Arr(((V)(480D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(580D)), ((V)(0.04)), ((V)("io"))), Arr(((V)(680D)), ((V)((-0.01))), ((V)("io"))), Arr(((V)(800D)), ((V)(0D)), ((V)("io"))))));
}, 1, "", true);
HYAW_49 = New(GV("Set", ref _ic6386[3494]), Arr());
SOFT_50 = New(GV("Set", ref _ic6386[3495]), Arr(((V)("mittens")), ((V)("biscuit")), ((V)("prickle")), ((V)("nibbles")), ((V)("quill")), ((V)("poppy")), ((V)("duchess")), ((V)("mamapaws")), ((V)("waffles")), ((V)("truffle")), ((V)("ribbit"))));
DENT_52 = Lit(ref _sh[263], _ln[263], ((V)(600D)), Lit(ref _sh[262], _ln[262], Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(45D)), ((V)(1D)), ((V)("o"))), Arr(((V)(200D)), ((V)(0.3)), ((V)("io"))), Arr(((V)(460D)), ((V)(0D)), ((V)("io")))), Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(50D)), ((V)(0.05)), ((V)("o"))), Arr(((V)(200D)), ((V)((-0.02))), ((V)("io"))), Arr(((V)(360D)), ((V)(0D)), ((V)("io"))))));
PRE_57 = Lit(ref _sh[287], _ln[287], Lit(ref _sh[264], _ln[264], ((V)(3D)), ((V)(9D)), ((V)((-6D))), ((V)(90D)), ((V)(650D)), Arr(((V)(0.5)), ((V)(0.9))), Arr(((V)("#d9a35a")), ((V)("#b77a3a")), ((V)("#f0c890"))), ((V)("dot"))), Lit(ref _sh[265], _ln[265], ((V)(5D)), ((V)(20D)), ((V)((-16D))), ((V)(80D)), ((V)(750D)), Arr(((V)(0.7)), ((V)(1.2))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[266], _ln[266], ((V)(8D)), ((V)(28D)), ((V)((-28D))), ((V)(95D)), ((V)(820D)), Arr(((V)(0.8)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop"))), Lit(ref _sh[267], _ln[267], ((V)(1D)), ((V)(0.6)), ((V)(3D)), ((V)(16D)), ((V)(1150D)), Arr(((V)(1D)), ((V)(1.2))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[268], _ln[268], ((V)(2D)), ((V)(5D)), ((V)(24D)), ((V)((-15D))), ((V)(75D)), ((V)(760D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#8fd3ff")), ((V)("#bfe8ff"))), ((V)("drop")), ((V)(1D))), Lit(ref _sh[269], _ln[269], ((V)(2D)), ((V)(7D)), ((V)((-9D))), ((V)((-3D))), ((V)(1700D)), Arr(((V)(1.2)), ((V)(2.6))), ((V)("bubble"))), Lit(ref _sh[270], _ln[270], ((V)(1D)), ((V)(3D)), ((V)(7D)), ((V)((-6D))), ((V)((-1.5))), ((V)(2600D)), Arr(((V)(3.6)), ((V)(4.6))), ((V)("bubble")), ((V)(1D))), Lit(ref _sh[271], _ln[271], ((V)(4D)), ((V)(16D)), ((V)((-6D))), ((V)(0D)), ((V)(700D)), Arr(((V)(1.4)), ((V)(2.4))), Arr(((V)("#fff3a0")), ((V)("#ffffff"))), ((V)("star"))), Lit(ref _sh[272], _ln[272], ((V)(1D)), ((V)(7D)), ((V)((-12D))), ((V)((-2D))), ((V)(1300D)), Arr(((V)(0.8)), ((V)(1.1))), ((V)("heart"))), Lit(ref _sh[273], _ln[273], ((V)(1D)), ((V)(7D)), ((V)((-7D))), ((V)((-1D))), ((V)(1900D)), Arr(((V)(1D)), ((V)(1.3))), Arr(((V)("#8fae55")), ((V)("#a3c266"))), ((V)("wave"))), Lit(ref _sh[274], _ln[274], ((V)(2D)), ((V)(3D)), ((V)((-13D))), ((V)((-4D))), ((V)(900D)), Arr(((V)(1.6)), ((V)(2.6))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[275], _ln[275], ((V)(2D)), ((V)(9D)), ((V)((-3D))), ((V)(0D)), ((V)(1300D)), Arr(((V)(1.6)), ((V)(2.8))), Arr(((V)("#ffffff"))), ((V)("puff"))), Lit(ref _sh[276], _ln[276], ((V)(1D)), ((V)(2D)), ((V)(20D)), ((V)((-10D))), ((V)(70D)), ((V)(800D)), Arr(((V)(0.7)), ((V)(0.8))), Arr(((V)("#2a1a30"))), ((V)("seed")), ((V)(1D))), Lit(ref _sh[277], _ln[277], ((V)(9D)), ((V)(20D)), ((V)(2D)), ((V)(18D)), ((V)(620D)), Arr(((V)(0.5)), ((V)(1D))), Arr(((V)("#d6f2fc")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[278], _ln[278], ((V)(1D)), ((V)(9D)), ((V)((-11D))), ((V)((-2D))), ((V)(1400D)), Arr(((V)(1D)), ((V)(1D))), Arr(((V)("#8f3cf2")), ((V)("#ff5cc6")), ((V)("#2f7fd6"))), ((V)("note"))), Lit(ref _sh[279], _ln[279], ((V)(1D)), ((V)(0D)), ((V)(2D)), ((V)(20D)), ((V)(900D)), Arr(((V)(1.1)), ((V)(1.1))), Arr(((V)("#8fd3ff"))), ((V)("drop"))), Lit(ref _sh[280], _ln[280], ((V)(1D)), ((V)(0D)), ((V)(2.2)), ((V)((-24D))), ((V)(120D)), ((V)(3600D)), Arr(((V)(1D)), ((V)(1.15))), ((V)("duck")), ((V)(1D)), ((V)(1D))), Lit(ref _sh[281], _ln[281], ((V)(3D)), ((V)(8D)), ((V)((-2D))), ((V)(5D)), ((V)(1500D)), Arr(((V)(0.35)), ((V)(0.75))), Arr(((V)("#fff1d6")), ((V)("#d2b6f4")), ((V)("#ffffff"))), ((V)("dot"))), Lit(ref _sh[282], _ln[282], ((V)(4D)), ((V)(22D)), ((V)((-22D))), ((V)(90D)), ((V)(950D)), Arr(((V)(0.7)), ((V)(0.9))), Arr(((V)("#ffd84a")), ((V)("#7cc8ff")), ((V)("#9be38a")), ((V)("#ffffff")), ((V)("#ff5cc6"))), ((V)("seed"))), Lit(ref _sh[283], _ln[283], ((V)(3D)), ((V)(10D)), ((V)(2D)), ((V)(70D)), ((V)(900D)), Arr(((V)(0.45)), ((V)(0.75))), Arr(((V)("#ffffff")), ((V)("#f2f0ff")), ((V)("#fffbe6"))), ((V)("dot"))), Lit(ref _sh[284], _ln[284], ((V)(3D)), ((V)(14D)), ((V)((-15D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#e8352a")), ((V)("#ff5a4a")), ((V)("#c8241c"))), ((V)("drop"))), Lit(ref _sh[285], _ln[285], ((V)(4D)), ((V)(18D)), ((V)((-20D))), ((V)(90D)), ((V)(800D)), Arr(((V)(0.8)), ((V)(1.3))), Arr(((V)("#8a5a3a")), ((V)("#b07a52"))), ((V)("drop"))), Lit(ref _sh[286], _ln[286], ((V)(1D)), ((V)(3D)), ((V)(26D)), ((V)((-3D))), ((V)(0D)), ((V)(1000D)), Arr(((V)(0.9)), ((V)(1.4))), Arr(((V)("#9ad8cc")), ((V)("#7cc8ff"))), ((V)("wisp")), ((V)(1D))));
DUCK_62 = ((V)("<ellipse cx=\"0.2\" cy=\"-2\" rx=\"3.5\" ry=\"2.3\" fill=\"#e9a512\"/><ellipse cx=\"-0.2\" cy=\"-2.4\" rx=\"3.1\" ry=\"1.9\" fill=\"#ffd43b\"/><path d=\"M-3 -2.6 L-4.5 -4.2 L-2.4 -3.5Z\" fill=\"#ffd43b\"/><path d=\"M-1.6 -2.6 Q0 -1.2 1.4 -2.6\" stroke=\"#e9a512\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"1.95\" cy=\"-4.85\" r=\"1.85\" fill=\"#e9a512\"/><circle cx=\"1.8\" cy=\"-5\" r=\"1.75\" fill=\"#ffd43b\"/><ellipse cx=\"3.7\" cy=\"-4.6\" rx=\"1.05\" ry=\"0.5\" fill=\"#ff8a2a\"/><circle cx=\"2.4\" cy=\"-5.4\" r=\"0.36\" fill=\"#2a1a30\"/><ellipse cx=\"1.1\" cy=\"-5.8\" rx=\"0.6\" ry=\"0.35\" fill=\"#fff8d0\"/><ellipse cx=\"-1.2\" cy=\"-3.3\" rx=\"1\" ry=\"0.4\" fill=\"#fff8d0\" opacity=\"0.8\"/>"));
bub_63 = Fn((V _arrowThis7057, int _argc7047, V x_7053, V y_7054, V r_7055, V op_7056, V[] _rest7048) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").N(H408(ToNum(x_7053))).S("\" cy=\"").N(H408(ToNum(y_7054))).S("\" r=\"").N(H408(ToNum(r_7055))).S("\" fill=\"#ffffff\" stroke=\"#cfe8f4\" stroke-width=\"0.35\" opacity=\"").N(H408(ToNum(op_7056))).S("\"/><circle cx=\"").N(H408((ToNum(x_7053) - (ToNum(r_7055) * 0.35)))).S("\" cy=\"").N(H408((ToNum(y_7054) - (ToNum(r_7055) * 0.38)))).S("\" r=\"").N(H408((ToNum(r_7055) * 0.26))).S("\" fill=\"#eaf7ff\" opacity=\"").N(H408(ToNum(op_7056))).S("\"/>").End()));
}, 4, "", true);
blinkC_66 = Fn((V _arrowThis7065, int _argc7058, V t_7064, V _a7061, V _a7062, V _a7063, V[] _rest7059) => {
MC[] _mc7066 = _mc;
return (LtN(t_7064, 0D) ? ((V)(0D)) : (LtN(t_7064, 75D) ? InvokeC(EZ_23, "i", ref _mc7066[801], ((V)((ToNum(t_7064) / 75D)))) : ((V)((LtN(t_7064, 105D) ? 1D : (LtN(t_7064, 240D) ? (1D - ToNum(InvokeC(EZ_23, "o", ref _mc7066[802], ((V)(((ToNum(t_7064) - 105D) / 135D)))))) : 0D))))));
}, 1, "", true);
FX_69 = NewObj(3).Put("sleep", Fn((V _self7067, int _argc7068, V I_7074, V t_7075, V _a7072, V _a7073, V[] _rest7069) => {
IC[] _ic7080 = _ic;
JsStrBuf h_7076 = null;
V x0_7077 = default;
V y0_7078 = default;
if (_self7067.IsNullish) _self7067 = GlobalV;
if ((LtN(t_7075, 2900D) || GtN(t_7075, 8150D))) {
return ((V)(""));
}
h_7076 = JsStrBuf.Local("");
{ V _t7079 = GetC(I_7074, "topW", ref _ic7080[3496]);
{ V _t7081 = ListOf(_t7079);
{ V _t7082 = GetIdx(_t7081, 0D);
x0_7077 = _t7082; }
{ V _t7083 = GetIdx(_t7081, 1D);
y0_7078 = _t7083; }
} }
{
double i_7084 = 0;
i_7084 = 0D;
while (true) {
if (!((i_7084 < 3D))) break;
double u_7086 = 0;
V x_7087 = default;
double y_7088 = 0;
u_7086 = ((((ToNum(t_7075) - 2900D) / 2600D) + (i_7084 / 3D)) % 1D);
x_7087 = Add(Add(Add(x0_7077, ((V)(16D))), ((V)((u_7086 * 14D)))), ((V)((FdLibm.Sin((u_7086 * TAU_12)) * 2D))));
y_7088 = (ToNum(Add(y0_7078, ((V)(4D)))) - (u_7086 * 22D));
h_7076.S("<text x=\"").N(H408(ToNum(x_7087))).S("\" y=\"").N(H408(y_7088)).S("\" font-family=\"Fredoka,sans-serif\" font-weight=\"700\" font-size=\"").N(H408((5D + (u_7086 * 5D)))).S("\" fill=\"#8f3cf2\" stroke=\"#ffffff\" stroke-width=\"0.6\" paint-order=\"stroke\" opacity=\"").N(H408(FdLibm.Sin((System.Math.PI * u_7086)))).S("\">z</text>");
i_7084++;
}
}
return ((V)(h_7076.Str));
return default;
}, 2, "sleep", false)).Put("happy", Fn((V _self7089, int _argc7090, V I_7096, V t_7097, V _a7094, V _a7095, V[] _rest7091) => {
JsStrBuf h_7098 = null;
if (_self7089.IsNullish) _self7089 = GlobalV;
h_7098 = JsStrBuf.Local("");
{
double i_7099 = 0;
i_7099 = 0D;
while (true) {
if (!((i_7099 < 8D))) break;
double a_7101 = 0;
double u_7102 = 0;
double r_7103 = 0;
a_7101 = (((i_7099 / 8D) * TAU_12) + (i_7099 * 0.7));
u_7102 = (((ToNum(t_7097) / 900D) + (i_7099 / 8D)) % 1D);
r_7103 = (36D * (0.55 + (0.45 * u_7102)));
h_7098.S("<path d=\"").V(Call(star4_41, V.Undef, ((V)((50D + (FdLibm.Cos(a_7101) * r_7103)))), ((V)((52D + ((FdLibm.Sin(a_7101) * r_7103) * 0.8)))), ((V)((1.2 + (2.2 * FdLibm.Sin((System.Math.PI * u_7102)))))))).S("\" fill=\"").S((NumTruthy((i_7099 % 2D)) ? "#fff3a0" : "#ffffff")).S("\" opacity=\"").N(H408(FdLibm.Sin((System.Math.PI * u_7102)))).S("\"/>");
i_7099++;
}
}
return ((V)(h_7098.Str));
return default;
}, 2, "happy", false)).Put("surprised", Fn((V _self7104, int _argc7105, V I_7111, V t_7112, V _a7109, V _a7110, V[] _rest7106) => {
MC[] _mc7137 = _mc;
IC[] _ic7119 = _ic;
double u_7113 = 0;
V x0_7114 = default;
V y0_7115 = default;
double a_7116 = 0;
JsStrBuf h_7117 = null;
if (_self7104.IsNullish) _self7104 = GlobalV;
u_7113 = H404(((ToNum(t_7112) - 300D) / 700D), 0D, 1D);
if (((u_7113 <= 0D) || (u_7113 >= 1D))) {
return ((V)(""));
}
{ V _t7118 = GetC(I_7111, "topW", ref _ic7119[3497]);
{ V _t7120 = ListOf(_t7118);
{ V _t7121 = GetIdx(_t7120, 0D);
x0_7114 = _t7121; }
{ V _t7122 = GetIdx(_t7120, 1D);
y0_7115 = _t7122; }
} }
a_7116 = FdLibm.Sin((System.Math.PI * u_7113));
h_7117 = new JsStrBuf("");
InvokeC(Arr(((V)((-34D))), ((V)(0D)), ((V)(34D))), "forEach", ref _mc7137[803], Fn((V _arrowThis7130, int _argc7123, V d_7129, V _a7126, V _a7127, V _a7128, V[] _rest7124) => {
double r_7131 = 0;
double s_7132 = 0;
V x1_7133 = default;
double y1_7134 = 0;
V x2_7135 = default;
double y2_7136 = 0;
r_7131 = (ToNum(d_7129) * D2R_11);
s_7132 = (6D + (u_7113 * 4D));
x1_7133 = Add(x0_7114, ((V)((FdLibm.Sin(r_7131) * s_7132))));
y1_7134 = ((ToNum(y0_7115) - 3D) - (FdLibm.Cos(r_7131) * s_7132));
x2_7135 = Add(x0_7114, ((V)((FdLibm.Sin(r_7131) * (s_7132 + 5D)))));
y2_7136 = ((ToNum(y0_7115) - 3D) - (FdLibm.Cos(r_7131) * (s_7132 + 5D)));
h_7117.S("<path d=\"M").N(H408(ToNum(x1_7133))).S(" ").N(H408(y1_7134)).S(" L").N(H408(ToNum(x2_7135))).S(" ").N(H408(y2_7136)).S("\" stroke=\"#8f3cf2\" stroke-width=\"1.6\" stroke-linecap=\"round\" opacity=\"").N(H408(a_7116)).S("\"/>");
return default;
}, 1, "", true));
return ((V)(h_7117.Str));
return default;
}, 2, "surprised", false)).V;
AOID_71 = 0D;
ALL_76 = New(GV("Set", ref _ic6386[3498]));
raf_77 = ((V)(0D));
last_78 = ((V)(0D));
UID_79 = 0D;
kick_81 = Fn((V _arrowThis7144, int _argc7138, V _a7140, V _a7141, V _a7142, V _a7143, V[] _rest7139) => {
IC[] _ic7145 = _ic;
if (!(Truthy(raf_77))) {
last_78 = ((V)(0D));
raf_77 = Call(GV("requestAnimationFrame", ref _ic7145[3499]), V.Undef, loop_80);
}
return default;
}, 0, "", true);
Call(GV("setInterval", ref _ic6386[3506]), V.Undef, Fn((V _arrowThis7164, int _argc7158, V _a7160, V _a7161, V _a7162, V _a7163, V[] _rest7159) => {
MC[] _mc7166 = _mc;
IC[] _ic7165 = _ic;
V n_7153 = default;
n_7153 = InvokeC(GV("performance", ref _ic7165[3503]), "now", ref _mc7166[805]);
if (Truthy((GetC(ALL_76, "size", ref _ic7165[3504]) is var _t7167 && !Truthy(_t7167) ? _t7167 : (((ToNum(n_7153) - ToNum(last_78)) > 80D) ? V.True : V.False)))) {
V r_7157 = default;
r_7157 = raf_77;
raf_77 = ((V)(0D));
if (Truthy(r_7157)) {
Call(GV("cancelAnimationFrame", ref _ic7165[3505]), V.Undef, r_7157);
}
Call(loop_80, V.Undef, n_7153);
}
return default;
}, 0, "", true), ((V)(50D)));
LPARTS_82 = Arr(Arr(((V)("mane")), ((V)(40D))), Arr(((V)("tail")), ((V)(16D)), ((V)("tube"))), Arr(((V)("body")), ((V)(36D))), Arr(((V)("earL")), ((V)(18D)), ((V)("tube"))), Arr(((V)("earR")), ((V)(18D)), ((V)("tube"))), Arr(((V)("head")), ((V)(40D))), Arr(((V)("armL")), ((V)(16D))), Arr(((V)("armR")), ((V)(16D))), Arr(((V)("footL")), ((V)(13D))), Arr(((V)("footR")), ((V)(13D))));
LOCC_83 = Lit(ref _sh[288], _ln[288], Arr(Arr(((V)("head")), ((V)(0.75))), Arr(((V)("armL")), ((V)(0.6))), Arr(((V)("armR")), ((V)(0.6)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.45)))), Arr(Arr(((V)("body")), ((V)(0.6)))));
LRECT_84 = ((V)("M-90 -110H190V210H-90Z "));
LOOK0_85 = Lit(ref _sh[289], _ln[289], Arr(((V)(0.75)), ((V)(0.55))), ((V)(0.5)), ((V)(0.42)), ((V)("#fff4dc")), ((V)(1.05)), ((V)(0D)), ((V)(1D)));
MODES_86 = NewObj(4).Put("1", Lit(ref _sh[290], _ln[290], ((V)(0D)))).Put("2", Lit(ref _sh[291], _ln[291], ((V)(0.7)), ((V)("#4a3a2e")))).Put("3", Lit(ref _sh[292], _ln[292], ((V)(1.05)), ((V)("#4a3a2e")))).Put("4", Lit(ref _sh[293], _ln[293], ((V)(1.05)), V.Null)).V;
LOOK_87 = 4D;
rgbP_88 = FnTup((V _arrowThis7175, int _argc7168, V c_7174, V _a7171, V _a7172, V _a7173, V[] _rest7169) => {
MC[] _mc7180 = _mc;
V m_7176 = default;
V h_7177 = default;
V x_7178 = default;
m_7176 = InvokeC(((V)(ToStrS((c_7174 is var _t7179 && Truthy(_t7179) ? _t7179 : ((V)("")))))), "match", ref _mc7180[806], NewRegExp(RX15, "rgba?\\(([\\d.]+),\\s*([\\d.]+),\\s*([\\d.]+)", ""));
if (Truthy(m_7176)) {
return new Tup(((V)(ToNum(GetI(m_7176, 1)))), ((V)(ToNum(GetI(m_7176, 2)))), ((V)(ToNum(GetI(m_7176, 3)))));
}
h_7177 = InvokeC(((V)(ToStrS((c_7174 is var _t7181 && Truthy(_t7181) ? _t7181 : ((V)("")))))), "match", ref _mc7180[807], NewRegExp(RX16, "^#([\\da-f]{3}|[\\da-f]{6})$", "i"));
if (!(Truthy(h_7177))) {
return Tup.Of(V.Null);
}
x_7178 = GetI(h_7177, 1);
if (SEqN(GetLen(x_7178), 3D)) {
x_7178 = InvokeC(x_7178, "replace", ref _mc7180[808], NewRegExp(RX17, ".", "g"), ((V)("$&$&")));
}
return Tup.Of(InvokeC(Arr(((V)(0D)), ((V)(2D)), ((V)(4D))), "map", ref _mc7180[810], Fn((V _arrowThis7189, int _argc7182, V i_7188, V _a7185, V _a7186, V _a7187, V[] _rest7183) => {
MC[] _mc7190 = _mc;
return ((V)(ParseInt(InvokeC(x_7178, "slice", ref _mc7190[809], i_7188, Add(i_7188, ((V)(2D)))), ((V)(16D)))));
}, 1, "", true)));
return default;
}, 1, "", true);
lineOf_92 = Fn((V _arrowThis7198, int _argc7191, V c_7197, V _a7194, V _a7195, V _a7196, V[] _rest7192) => {
V h_7199 = default;
V s_7200 = default;
V l_7201 = default;
{ Tup _t7202 = CallT(hsl_90, V.Undef, c_7197).Listed();
h_7199 = _t7202.Get(0);
s_7200 = _t7202.Get(1);
l_7201 = _t7202.Get(2);
}
if (LtN(s_7200, 0.1)) {
h_7199 = (LtN(s_7200, 0.03) ? ((V)(0.08)) : h_7199);
s_7200 = ((V)(0.22));
}
return Call(hex_91, V.Undef, Arr(h_7199, ((V)(Min(1D, ((ToNum(s_7200) * 1.12) + 0.06)))), ((V)(Max(0.1, Min(0.42, (ToNum(l_7201) * 0.42)))))));
return default;
}, 1, "", true);
shadeOf_93 = Fn((V _arrowThis7210, int _argc7203, V c_7209, V _a7206, V _a7207, V _a7208, V[] _rest7204) => {
V h_7211 = default;
V s_7212 = default;
V l_7213 = default;
{ Tup _t7214 = CallT(hsl_90, V.Undef, c_7209).Listed();
h_7211 = _t7214.Get(0);
s_7212 = _t7214.Get(1);
l_7213 = _t7214.Get(2);
}
return Call(hex_91, V.Undef, Arr(h_7211, ((V)(Min(1D, ((ToNum(s_7212) * 1.05) + 0.05)))), ((V)((ToNum(l_7213) * 0.55)))));
return default;
}, 1, "", true);
mixHex_94 = Fn((V _arrowThis7224, int _argc7215, V a_7221, V b_7222, V t_7223, V _a7220, V[] _rest7216) => {
MC[] _mc7236 = _mc;
V A_7225 = default;
V B_7226 = default;
A_7225 = Call(rgbP_88, V.Undef, a_7221);
B_7226 = Call(rgbP_88, V.Undef, b_7222);
return Call(hex_91, V.Undef, Call(hsl_90, V.Undef, InvokeC(A_7225, "map", ref _mc7236[811], Fn((V _arrowThis7235, int _argc7227, V v_7233, V i_7234, V _a7231, V _a7232, V[] _rest7228) => {
return Add(v_7233, ((V)(((ToNum(GetK(B_7226, i_7234)) - ToNum(v_7233)) * ToNum(t_7223)))));
}, 2, "", true))));
return default;
}, 3, "", true);
FACE_96 = New(GV("Map", ref _ic6386[3507]));
SVGNS_101 = ((V)("http://www.w3.org/2000/svg"));
FIDGETS_107 = Arr();
FIDK_108 = NewObj(0).V;
PRESS_109 = NewObj(0).V;
REL_110 = NewObj(0).V;
SetC(GV("window", ref _ic6386[3513]), "RiveRig", Lit(ref _sh[294], _ln[294], ((V)(2D)), extOn_18, Fn((V _arrowThis7244, int _argc7237, V m_7243, V _a7240, V _a7241, V _a7242, V[] _rest7238) => {
ARMX_20 = (GtN(m_7243, 0D) ? 1D : (LtN(m_7243, 0D) ? (-1D) : 0D));
return default;
}, 1, "setArmExt", true), Fn((V _arrowThis7251, int _argc7245, V _a7247, V _a7248, V _a7249, V _a7250, V[] _rest7246) => {
return ((V)(ARMX_20));
}, 0, "armExt", true), Fn((V _arrowThis7259, int _argc7252, V m_7258, V _a7255, V _a7256, V _a7257, V[] _rest7253) => {
MC[] _mc7272 = _mc;
LOOK_87 = (SEq(m_7258, (true ? V.True : V.False)) ? 4D : (SEq(m_7258, (false ? V.True : V.False)) ? 0D : Max(0D, Min(4D, ((double)(ToInt32(ToNum(m_7258)) | ToInt32(0D)))))));
InvokeC(ALL_76, "forEach", ref _mc7272[813], Fn((V _arrowThis7267, int _argc7260, V I_7266, V _a7263, V _a7264, V _a7265, V[] _rest7261) => {
MC[] _mc7269 = _mc;
IC[] _ic7268 = _ic;
Call(applyLook_97, V.Undef, I_7266);
try {
Call(tick_67, V.Undef, I_7266, InvokeC(GV("performance", ref _ic7268[3508]), "now", ref _mc7269[812]), ((V)(0.016)));
} catch (System.Exception _ex7270) {
V e_7271 = default;
e_7271 = Caught(_ex7270);

}
return default;
}, 1, "", true));
return default;
}, 1, "setLook", true), Fn((V _arrowThis7279, int _argc7273, V _a7275, V _a7276, V _a7277, V _a7278, V[] _rest7274) => {
return ((V)(LOOK_87));
}, 0, "look", true), lineOf_92, HYAW_49, SOFT_50, DEFS_42, mount_106, STATES_46, REST_43, FIDGETS_107, FIDK_108, PRESS_109, REL_110, PRE_57, EZ_23, kv_24, r2_14, star4_41, clamp_13, SM_16, Fn((V _arrowThis7287, int _argc7280, V o_7286, V _a7283, V _a7284, V _a7285, V[] _rest7281) => {
return Object_assign(STATES_46, o_7286);
}, 1, "add", true), emit_59, Fn((V _arrowThis7295, int _argc7288, V I_7294, V _a7291, V _a7292, V _a7293, V[] _rest7289) => {
MC[] _mc7297 = _mc;
IC[] _ic7296 = _ic;
try {
Call(tick_67, V.Undef, I_7294, InvokeC(GV("performance", ref _ic7296[3509]), "now", ref _mc7297[814]), ((V)(0.016)));
} catch (System.Exception _ex7298) {
V e_7299 = default;
e_7299 = Caught(_ex7298);
if (!(Truthy(GetC(I_7294, "err", ref _ic7296[3510])))) {
SetC(I_7294, "err", ((V)(1D)), ref _ic7296[3511]);
InvokeC(GV("console", ref _ic7296[3512]), "error", ref _mc7297[815], ((V)("RiveRig")), e_7299);
}
}
return default;
}, 1, "tick1", true)), ref _ic6386[3514]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
