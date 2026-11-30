// snack-3d.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_snack_3d_js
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
        // r2 (snack-3d.js:9), called directly
        static double H103(double v_59) { return (Round((v_59 * 100D)) / 100D); }
        // clamp (snack-3d.js:9), called directly
        static double H408(double v_67, double a_68, double b_69) { return ((v_67 < a_68) ? a_68 : ((v_67 > b_69) ? b_69 : v_67)); }
        // r3 (snack-3d.js:61), called directly
        static double H715(double v_618) { return (Round((v_618 * 1000D)) / 1000D); }
        // xl (snack-3d.js:220), called directly
        static double H2033(double y_1997) { return (31.5 - ((2D * (y_1997 - 65.5)) / 22D)); }
        // xr (snack-3d.js:220), called directly
        static double H2034(double y_2005) { return (68.5 + ((2D * (y_2005 - 65.5)) / 22D)); }
        // SM (snack-3d.js:9), called directly
        static double H3103(double t_77) { t_77 = H408(t_77, 0D, 1D); return ((t_77 * t_77) * (3D - (2D * t_77))); }
        // zz (snack-3d.js:351), called directly
        static double H3143(double y_3101) { return H3103(((88D - y_3101) / 26D)); }
        // ang (snack-3d.js:494), called directly
        static double H4372(double f_4361) { return FdLibm.Atan2(FdLibm.Sin(f_4361), FdLibm.Cos(f_4361)); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("^M15\\.00 41", "");
RX1 = JsRegExp.Compile("translate", "");
RX2 = JsRegExp.Compile("^url", "");
RX3 = JsRegExp.Compile("^(M15\\.00 41|M33\\.90 41|M57\\.00 41|M75\\.90 41|M13\\.5 39\\.5|M15 40\\.6)", "");
RX4 = JsRegExp.Compile("^M12\\.00 88", "");
RX5 = JsRegExp.Compile("^M11\\.50 88", "");
RX6 = JsRegExp.Compile("^M29 \\d+ L29 22", "");
RX7 = JsRegExp.Compile("^M14 41", "");
RX8 = JsRegExp.Compile("^M13 43", "");
RX9 = JsRegExp.Compile("^M9 50 Q9 31|^M14 43\\.6|^M16 46 L20|^M16 56", "");
RX10 = JsRegExp.Compile("^M6\\.5 75\\.5", "");
RX11 = JsRegExp.Compile("^M18 80\\.5", "");
RX12 = JsRegExp.Compile("^url\\(#k", "");
RX13 = JsRegExp.Compile("#p_", "");
RX14 = JsRegExp.Compile("url\\(#p", "");
RX15 = JsRegExp.Compile("url\\(#b", "");
RX16 = JsRegExp.Compile("^M46 74", "");
_ic = NewIC(843);
_mc = NewMC(708);
_sh = new Shape[205];
_ln = new string[][] {
new string[] { "length" },
new string[] { "side", "fa", "fb", "yge", "yre", "id", "e" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "sp", "F", "H", "par", "ln", "PAL" },
new string[] { "id", "e", "z" },
new string[] { "id", "gradientUnits", "x1", "y1", "x2", "y2" },
new string[] { "offset", "stop-color" },
new string[] { "fill" },
new string[] { "side", "fa", "fb", "id", "g", "st", "e" },
new string[] { "offset", "stop-color", "stop-opacity" },
new string[] { "length" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-linejoin" },
new string[] { "sp", "F", "H", "par", "lg", "YS", "ln", "PAL" },
new string[] { "p", "c" },
new string[] { "id", "e", "z" },
new string[] { "z", "Q" },
new string[] { "el", "pt", "polyD", "polyW", "circD", "ellD", "runs", "resample", "inside", "sdist", "halfW", "offset", "pillowRings", "pillowZ", "clamp", "SM", "r2", "rnd", "subs", "decD", "pal", "pleatSet", "pleatDraw", "longSet", "longDraw" },
new string[] { "MODELS", "h" },
new string[] { "id", "cx", "cy", "r" },
new string[] { "offset", "stop-color", "stop-opacity" },
new string[] { "offset", "stop-color" },
new string[] { "id", "x1", "y1", "x2", "y2" },
new string[] { "offset", "stop-color", "stop-opacity" },
new string[] { "offset", "stop-color" },
new string[] { "id" },
new string[] { "d" },
new string[] { "p", "url" },
new string[] { "e", "L", "q" },
new string[] { "I", "key", "art", "items", "headA", "H", "sk", "par", "df", "u", "HX", "HY", "d", "f", "s", "el", "hide", "path", "g", "outline", "rgrad", "lgrad", "clip", "dk", "decals" },
new string[] { "kind", "sn", "bodyG", "d", "ya", "yb", "rx", "rT", "S", "M" },
new string[] { "p", "v", "l", "lv" },
new string[] { "B", "ts", "P3", "Z3", "kS", "ox", "oy", "front", "bv", "hull", "set", "facing" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "cx", "cy", "r" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "opacity", "stroke-linecap" },
new string[] { "id", "x", "z", "y", "s", "hk", "B" },
new string[] { "fill" },
new string[] { "fill", "opacity" },
new string[] { "O", "rT", "EL", "K", "KG", "cl", "sh", "st", "bed", "rim", "rimL", "rx", "ya", "yb", "zE" },
new string[] { "id", "e", "z" },
new string[] { "fill" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-linejoin", "opacity" },
new string[] { "st", "rim", "fib", "shn", "edge" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "k", "x", "y", "r", "z", "rot", "g", "b", "f" },
new string[] { "O", "T", "b", "rings", "zF", "DC", "SW", "BG", "bkg", "BK", "SAL", "shd", "FK", "slab", "rx", "ya", "yb", "rT", "zAt", "zE" },
new string[] { "length" },
new string[] { "p", "f", "rim" },
new string[] { "id", "e", "z" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "stroke-opacity" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "a", "kind", "dz", "r", "id", "e" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "opacity", "stroke-linecap" },
new string[] { "O", "th", "Wy", "SG", "back", "FG", "F", "sp", "hl", "slab", "rx", "ya", "yb", "rT", "zAt", "zE" },
new string[] { "id", "e", "z" },
new string[] { "id", "e" },
new string[] { "id", "e" },
new string[] { "id", "e" },
new string[] { "id", "e" },
new string[] { "id", "e" },
new string[] { "id", "e" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "opacity", "stroke-linecap", "stroke-linejoin" },
new string[] { "fill", "stroke", "stroke-width", "opacity", "stroke-linecap", "stroke-linejoin" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-linejoin" },
new string[] { "fill", "stroke", "stroke-width", "opacity", "stroke-linecap" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "opacity", "stroke-linecap" },
new string[] { "fill", "stroke", "stroke-width", "opacity", "stroke-linecap" },
new string[] { "length" },
new string[] { "spin", "hyaw" },
new string[] { "O", "rT", "sh", "gv", "cr", "sug", "dz", "dzh", "cap", "cg", "cg2", "SU", "yd", "DZ", "pre", "rx", "ya", "yb", "zE" },
new string[] { "P", "Z", "F" },
new string[] { "x2", "y2" },
new string[] { "x2", "y2" },
new string[] { "fill" },
new string[] { "cy" },
new string[] { "fill" },
new string[] { "x2", "y2" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-linejoin" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-linejoin" },
new string[] { "fill", "stroke", "stroke-width", "opacity", "stroke-linecap" },
new string[] { "fill", "stroke", "stroke-width", "opacity", "stroke-linecap" },
new string[] { "O", "OF", "OFi", "topY", "T", "b", "rings", "ringsF", "zF", "zz", "SG", "back", "inB", "sg", "sp", "sh", "kc", "ms", "lip", "shn", "z0", "AL", "YC", "slab", "rx", "ya", "yb", "rT", "zAt", "zE" },
new string[] { "id", "e", "z" },
new string[] { "id", "e", "z" },
new string[] { "id", "e", "z" },
new string[] { "id", "e", "z" },
new string[] { "id", "e", "z" },
new string[] { "id", "e", "z" },
new string[] { "fill" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "fill" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "O", "T", "b", "rings", "face", "dec", "DC", "spots", "strings", "crust", "char", "cl", "slab", "rx", "ya", "yb", "rT", "zAt", "zE", "cheese", "back" },
new string[] { "length" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-linejoin" },
new string[] { "fill", "opacity" },
new string[] { "fill" },
new string[] { "cx", "cy", "r" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "length" },
new string[] { "c", "s", "cx", "cy", "up" },
new string[] { "O", "rT", "YK", "crack", "spk", "open", "yolk", "capE", "capL", "SP", "roll", "rx", "ya", "yb", "zE" },
new string[] { "length" },
new string[] { "length" },
new string[] { "length" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "N", "ph", "rT", "y0", "y1", "NY", "SY", "tw", "dep", "cols", "lc", "lw", "LS" },
new string[] { "N", "rT", "y0", "yG", "yR", "ph", "tw", "dep", "cols", "lc", "lw" },
new string[] { "length" },
new string[] { "length" },
new string[] { "id", "gradientUnits", "x1", "y1", "x2", "y2" },
new string[] { "offset", "stop-color", "stop-opacity" },
new string[] { "fill", "opacity" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "stroke-linejoin", "opacity" },
new string[] { "length" },
new string[] { "O", "rT", "KN", "tw", "xw", "dep", "knob", "cone", "kp", "pep", "PE", "limb", "rx", "ya", "yb", "zE" },
new string[] { "length" },
new string[] { "length" },
new string[] { "length" },
new string[] { "length" },
new string[] { "length" },
new string[] { "n", "Q", "h", "sd", "top" },
new string[] { "n", "Q", "h", "sd", "top", "in", "ik", "io" },
new string[] { "n", "Q", "h", "sd", "top", "in", "ik", "io" },
new string[] { "fill", "opacity" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "cx", "cy", "r" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "clip-path" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap", "opacity" },
new string[] { "fill", "opacity" },
new string[] { "length" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "fill", "stroke", "stroke-width" },
new string[] { "R0", "YT", "AL", "rT", "SM", "SG", "TG", "SS", "TS", "GT", "GSH", "ses", "top", "tgr", "tse", "nori", "bedE", "VG", "PC", "scl", "NO", "BD", "limb", "rx", "ya", "yb", "zE" },
new string[] { "length" },
new string[] { "length" },
new string[] { "id", "e", "ex", "z" },
new string[] { "id", "e" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linejoin", "stroke-linecap" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "opacity" },
new string[] { "x0", "x1", "y0", "y1" },
new string[] { "n", "g", "D", "ax", "ay", "lag" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "n", "g", "D", "yb", "cx" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "x1", "y1", "x2", "y2" },
new string[] { "fill" },
new string[] { "EL", "O", "rT", "Y0", "Y1", "YR", "YB", "R0", "sh", "bd", "rm", "rimB", "rimI", "broth", "FG", "TG", "rimF", "rimL", "FL", "SP", "NS", "SG", "hang", "hang2", "sticks", "rx", "ya", "yb", "zE" },
new string[] { "length" },
new string[] { "id", "e", "z" },
new string[] { "id", "e", "z" },
new string[] { "id", "e", "z" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "stroke-linecap" },
new string[] { "cx", "cy", "r" },
new string[] { "cx", "cy", "r" },
new string[] { "d", "rho", "r", "c", "id" },
new string[] { "fill" },
new string[] { "fill", "stroke", "stroke-width", "opacity", "stroke-linecap" },
new string[] { "fill", "stroke", "stroke-width", "opacity", "stroke-linecap" },
new string[] { "fill", "opacity" },
new string[] { "C", "R", "PU", "BG", "FG", "stick", "sts", "wisp", "wisp2", "spk", "rx", "ya", "yb", "rT", "zE" },
new string[] { "id", "e", "z" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic52 = _ic;
V NS_8 = default;
double TAU_9 = 0;
double D2R_10 = 0;
V r2_11 = default;
V clamp_12 = default;
V SM_13 = default;
V el_14 = default;
V pt_15 = default;
V polyD_16 = default;
V area_17 = default;
V polyW_18 = default;
V circD_19 = default;
V ellD_20 = default;
V runs_21 = default;
V rnd_22 = default;
V subs_23 = default;
V DA_24 = default;
V inh_25 = default;
V decD_26 = default;
V LV_27 = default;
V pal_28 = default;
V pleatSet_29 = default;
V pleatDraw_30 = default;
V SA_31 = default;
V longSet_32 = default;
V longDraw_33 = default;
V resample_34 = default;
V inside_35 = default;
V segDist_36 = default;
V sdist_37 = default;
V HWC_38 = default;
V halfW_39 = default;
V halfW0_40 = default;
V offset_41 = default;
V pillowRings_42 = default;
V pillowZ_43 = default;
V MODELS_44 = default;
V SN_45 = default;
V sphereHull_46 = default;
V tubeD_47 = default;
V pillowHull_48 = default;
V slabD_49 = default;
V PEf_50 = default;
V tiltW_51 = default;
if (_self1.IsNullish) _self1 = GlobalV;
if (Truthy(GetC(GV("window", ref _ic52[0]), "SN3D", ref _ic52[1]))) {
return default;
}
NS_8 = ((V)("http://www.w3.org/2000/svg"));
TAU_9 = (System.Math.PI * 2D);
D2R_10 = (System.Math.PI / 180D);
r2_11 = Fn((V _arrowThis60, int _argc53, V v_59, V _a56, V _a57, V _a58, V[] _rest54) => {
return ((V)((Round((ToNum(v_59) * 100D)) / 100D)));
}, 1, "", true);
clamp_12 = Fn((V _arrowThis70, int _argc61, V v_67, V a_68, V b_69, V _a66, V[] _rest62) => {
return (Lt(v_67, a_68) ? a_68 : (Gt(v_67, b_69) ? b_69 : v_67));
}, 3, "", true);
SM_13 = Fn((V _arrowThis78, int _argc71, V t_77, V _a74, V _a75, V _a76, V[] _rest72) => {
t_77 = Call(clamp_12, V.Undef, t_77, ((V)(0D)), ((V)(1D)));
return ((V)(((ToNum(t_77) * ToNum(t_77)) * (3D - (2D * ToNum(t_77))))));
return default;
}, 1, "", true);
el_14 = Fn((V _arrowThis89, int _argc79, V tag_85, V a_86, V par_87, V before_88, V[] _rest80) => {
MC[] _mc92 = _mc;
IC[] _ic91 = _ic;
V e_90 = default;
e_90 = InvokeC(GV("document", ref _ic91[2]), "createElementNS", ref _mc92[0], NS_8, tag_85);
{
foreach (V _k93 in ForInKeys(a_86)) {
V k_94 = default;
k_94 = _k93;
InvokeC(e_90, "setAttribute", ref _mc92[1], k_94, GetK(a_86, k_94));
}
}
if (Truthy(par_87)) {
if (Truthy(before_88)) {
InvokeC(par_87, "insertBefore", ref _mc92[2], e_90, before_88);
} else {
InvokeC(par_87, "appendChild", ref _mc92[3], e_90);
}
}
return e_90;
return default;
}, 4, "", true);
pt_15 = Fn((V _arrowThis102, int _argc95, V p_101, V _a98, V _a99, V _a100, V[] _rest96) => {
return ((V)(JsStrBuf.Begin().N(H103(ToNum(GetI(p_101, 0)))).S(" ").N(H103(ToNum(GetI(p_101, 1)))).End()));
}, 1, "", true);
polyD_16 = Fn((V _arrowThis111, int _argc104, V Q_110, V _a107, V _a108, V _a109, V[] _rest105) => {
MC[] _mc112 = _mc;
return ((V)((GtN(GetLen(Q_110), 2D) ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Q_110, "map", ref _mc112[4], pt_15), "join", ref _mc112[5], ((V)("L")))).S("Z").End() : "")));
}, 1, "", true);
area_17 = Fn((V _arrowThis120, int _argc113, V Q_119, V _a116, V _a117, V _a118, V[] _rest114) => {
double a_121 = 0;
a_121 = 0D;
{
double i_122 = 0;
i_122 = 0D;
while (true) {
if (!(Lt(((V)(i_122)), GetLen(Q_119)))) break;
V p_124 = default;
V q_125 = default;
p_124 = GetIdx(Q_119, i_122);
q_125 = GetIdx(Q_119, ((i_122 + 1D) % ToNum(GetLen(Q_119))));
a_121 = (a_121 + ((ToNum(GetI(p_124, 0)) * ToNum(GetI(q_125, 1))) - (ToNum(GetI(q_125, 0)) * ToNum(GetI(p_124, 1)))));
i_122++;
}
}
return ((V)((a_121 / 2D)));
return default;
}, 1, "", true);
polyW_18 = Fn((V _arrowThis133, int _argc126, V Q_132, V _a129, V _a130, V _a131, V[] _rest127) => {
MC[] _mc135 = _mc;
V a_134 = default;
if (LtN(GetLen(Q_132), 3D)) {
return ((V)(""));
}
a_134 = Call(area_17, V.Undef, Q_132);
if ((System.Math.Abs(ToNum(a_134)) < 0.02)) {
return ((V)(""));
}
return Call(polyD_16, V.Undef, (GtN(a_134, 0D) ? InvokeC(InvokeC(Q_132, "slice", ref _mc135[6]), "reverse", ref _mc135[7]) : Q_132));
return default;
}, 1, "", true);
circD_19 = Fn((V _arrowThis144, int _argc136, V c_142, V r_143, V _a140, V _a141, V[] _rest137) => {
return ((V)(JsStrBuf.Begin().S("M").N(H103((ToNum(GetI(c_142, 0)) - ToNum(r_143)))).S(" ").N(H103(ToNum(GetI(c_142, 1)))).S("a").N(H103(ToNum(r_143))).S(" ").N(H103(ToNum(r_143))).S(" 0 1 0 ").N(H103((2D * ToNum(r_143)))).S(" 0a").N(H103(ToNum(r_143))).S(" ").N(H103(ToNum(r_143))).S(" 0 1 0 ").N(H103(((-2D) * ToNum(r_143)))).S(" 0Z").End()));
}, 2, "", true);
ellD_20 = Fn((V _arrowThis155, int _argc145, V c_151, V rx_152, V ry_153, V a_154, V[] _rest146) => {
MC[] _mc166 = _mc;
V o_156 = default;
double ca_157 = 0;
double sa_158 = 0;
o_156 = Arr();
ca_157 = FdLibm.Cos(ToNum((a_154 is var _t159 && Truthy(_t159) ? _t159 : ((V)(0D)))));
sa_158 = FdLibm.Sin(ToNum((a_154 is var _t160 && Truthy(_t160) ? _t160 : ((V)(0D)))));
{
double k_161 = 0;
k_161 = 0D;
while (true) {
if (!((k_161 < 16D))) break;
double f_163 = 0;
double x_164 = 0;
double y_165 = 0;
f_163 = ((k_161 / 16D) * TAU_9);
x_164 = (ToNum(rx_152) * FdLibm.Cos(f_163));
y_165 = (ToNum(ry_153) * FdLibm.Sin(f_163));
PushC(o_156, ref _mc166[8], Arr(((V)((ToNum(Add(GetI(c_151, 0), ((V)((x_164 * ca_157))))) - (y_165 * sa_158)))), Add(Add(GetI(c_151, 1), ((V)((x_164 * sa_158)))), ((V)((y_165 * ca_157))))));
k_161++;
}
}
return Call(polyW_18, V.Undef, o_156);
return default;
}, 4, "", true);
runs_21 = Fn((V _arrowThis175, int _argc167, V pts_173, V ok_174, V _a171, V _a172, V[] _rest168) => {
JsStrBuf d_176 = null;
V pen_177 = default;
d_176 = JsStrBuf.Local("");
pen_177 = (false ? V.True : V.False);
{
double i_178 = 0;
i_178 = 0D;
while (true) {
if (!(Lt(((V)(i_178)), GetLen(pts_173)))) break;
if (Truthy(GetIdx(ok_174, i_178))) {
d_176.S((Truthy(pen_177) ? "L" : "M")).V(Call(pt_15, V.Undef, GetIdx(pts_173, i_178)));
pen_177 = (true ? V.True : V.False);
} else {
pen_177 = (false ? V.True : V.False);
}
i_178++;
}
}
return ((V)(d_176.Str));
return default;
}, 2, "", true);
rnd_22 = Fn((V _arrowThis187, int _argc180, V s_186, V _a183, V _a184, V _a185, V[] _rest181) => {
double v_188 = 0;
v_188 = (FdLibm.Sin(((ToNum(s_186) * 127.1) + 311.7)) * 43758.5453);
return ((V)((v_188 - System.Math.Floor(v_188))));
return default;
}, 1, "", true);
subs_23 = Fn((V _arrowThis197, int _argc189, V segs_195, V n_196, V _a193, V _a194, V[] _rest190) => {
MC[] _mc205 = _mc;
IC[] _ic204 = _ic;
V @out_198 = default;
V cur_199 = default;
V p_200 = default;
@out_198 = Arr();
cur_199 = V.Null;
p_200 = Arr(((V)(0D)), ((V)(0D)));
{
foreach (V _k201 in new JsIter(segs_195)) {
V g_202 = default;
g_202 = _k201;
V c_203 = default;
c_203 = GetC(g_202, "c", ref _ic204[3]);
if (SEqS(c_203, "M")) {
cur_199 = Arr(GetI(GetC(g_202, "p", ref _ic204[4]), 0));
PushC(@out_198, ref _mc205[9], cur_199);
p_200 = GetI(GetC(g_202, "p", ref _ic204[5]), 0);
} else {
if (SEqS(c_203, "Z")) {
if (Truthy(cur_199)) {
SetC(cur_199, "closed", ((V)(1D)), ref _ic204[6]);
}
} else {
if (!(Truthy(cur_199))) {
continue;
} else {
if ((SEqS(c_203, "L") || SEqS(c_203, "T"))) {
PushC(cur_199, ref _mc205[10], GetI(GetC(g_202, "p", ref _ic204[7]), 0));
p_200 = GetI(GetC(g_202, "p", ref _ic204[8]), 0);
} else {
if ((SEqS(c_203, "Q") || SEqS(c_203, "S"))) {
V a_206 = default;
V b_207 = default;
a_206 = GetI(GetC(g_202, "p", ref _ic204[9]), 0);
b_207 = GetI(GetC(g_202, "p", ref _ic204[10]), 1);
{
double k_208 = 0;
k_208 = 1D;
while (true) {
if (!(Le(((V)(k_208)), n_196))) break;
double t_210 = 0;
double u_211 = 0;
t_210 = (k_208 / ToNum(n_196));
u_211 = (1D - t_210);
PushC(cur_199, ref _mc205[11], Arr(((V)(((((u_211 * u_211) * ToNum(GetI(p_200, 0))) + (((2D * u_211) * t_210) * ToNum(GetI(a_206, 0)))) + ((t_210 * t_210) * ToNum(GetI(b_207, 0)))))), ((V)(((((u_211 * u_211) * ToNum(GetI(p_200, 1))) + (((2D * u_211) * t_210) * ToNum(GetI(a_206, 1)))) + ((t_210 * t_210) * ToNum(GetI(b_207, 1))))))));
k_208++;
}
}
p_200 = b_207;
} else {
if (SEqS(c_203, "C")) {
V a_212 = default;
V b_213 = default;
V e_214 = default;
a_212 = GetI(GetC(g_202, "p", ref _ic204[11]), 0);
b_213 = GetI(GetC(g_202, "p", ref _ic204[12]), 1);
e_214 = GetI(GetC(g_202, "p", ref _ic204[13]), 2);
{
double k_215 = 0;
k_215 = 1D;
while (true) {
if (!(Le(((V)(k_215)), n_196))) break;
double t_217 = 0;
double u_218 = 0;
t_217 = (k_215 / ToNum(n_196));
u_218 = (1D - t_217);
PushC(cur_199, ref _mc205[12], Arr(((V)(((((((u_218 * u_218) * u_218) * ToNum(GetI(p_200, 0))) + ((((3D * u_218) * u_218) * t_217) * ToNum(GetI(a_212, 0)))) + ((((3D * u_218) * t_217) * t_217) * ToNum(GetI(b_213, 0)))) + (((t_217 * t_217) * t_217) * ToNum(GetI(e_214, 0)))))), ((V)(((((((u_218 * u_218) * u_218) * ToNum(GetI(p_200, 1))) + ((((3D * u_218) * u_218) * t_217) * ToNum(GetI(a_212, 1)))) + ((((3D * u_218) * t_217) * t_217) * ToNum(GetI(b_213, 1)))) + (((t_217 * t_217) * t_217) * ToNum(GetI(e_214, 1))))))));
k_215++;
}
}
p_200 = e_214;
}
}
}
}
}
}
}
}
return @out_198;
return default;
}, 2, "", true);
DA_24 = Arr(((V)("fill")), ((V)("stroke")), ((V)("stroke-width")), ((V)("opacity")), ((V)("stroke-linecap")), ((V)("stroke-linejoin")), ((V)("fill-opacity")), ((V)("stroke-opacity")));
inh_25 = Fn((V _arrowThis227, int _argc219, V e_225, V k_226, V _a223, V _a224, V[] _rest220) => {
MC[] _mc233 = _mc;
IC[] _ic230 = _ic;
{
V n_228 = default;
n_228 = e_225;
while (true) {
if (!(Truthy((n_228 is var _t231 && !Truthy(_t231) ? _t231 : GetC(n_228, "getAttribute", ref _ic230[14]))))) break;
V v_232 = default;
if (Truthy(((SEqS(GetC(n_228, "tagName", ref _ic230[15]), "g") ? V.True : V.False) is var _t234 && !Truthy(_t234) ? _t234 : InvokeC(n_228, "hasAttribute", ref _mc233[13], ((V)("filter")))))) {
break;
}
v_232 = InvokeC(n_228, "getAttribute", ref _mc233[14], k_226);
if ((!v_232.IsNullish && !(Truthy((((SEqS(k_226, "opacity") && !SEq(n_228, e_225)) ? V.True : V.False) is var _t235 && !Truthy(_t235) ? _t235 : InvokeC(n_228, "hasAttribute", ref _mc233[15], ((V)("data-k")))))))) {
return v_232;
}
n_228 = GetC(n_228, "parentNode", ref _ic230[16]);
}
}
return V.Null;
return default;
}, 2, "", true);
decD_26 = Fn((V _arrowThis244, int _argc236, V o_242, V f_243, V _a240, V _a241, V[] _rest237) => {
MC[] _mc264 = _mc;
IC[] _ic263 = _ic;
return (InvokeC(InvokeC(GetC(o_242, "L", ref _ic263[18]), "map", ref _mc264[18], Fn((V _arrowThis252, int _argc245, V L_251, V _a248, V _a249, V _a250, V[] _rest246) => {
MC[] _mc261 = _mc;
IC[] _ic262 = _ic;
return ((V)((GtN(GetLen(L_251), 1D) ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(L_251, "map", ref _mc261[16], Fn((V _arrowThis260, int _argc253, V p_259, V _a256, V _a257, V _a258, V[] _rest254) => {
return Call(pt_15, V.Undef, Call(f_243, V.Undef, GetI(p_259, 0), GetI(p_259, 1)));
}, 1, "", true)), "join", ref _mc261[17], ((V)("L")))).S((Truthy(GetC(L_251, "closed", ref _ic262[17])) ? "Z" : "")).End() : "")));
}, 1, "", true)), "join", ref _mc264[19], ((V)(""))) is var _t265 && Truthy(_t265) ? _t265 : ((V)("M0 0")));
}, 2, "", true);
LV_27 = Call(Fn((V _arrowThis273, int _argc266, V v_272, V _a269, V _a270, V _a271, V[] _rest267) => {
MC[] _mc283 = _mc;
double L_274 = 0;
L_274 = Hypot(ToNum(GetI(v_272, 0)), ToNum(GetI(v_272, 1)), ToNum(GetI(v_272, 2)));
return InvokeC(v_272, "map", ref _mc283[20], Fn((V _arrowThis282, int _argc275, V c_281, V _a278, V _a279, V _a280, V[] _rest276) => {
return ((V)((ToNum(c_281) / L_274)));
}, 1, "", true));
return default;
}, 1, "", true), V.Undef, Arr(((V)((-0.5))), ((V)((-0.55))), ((V)(0.67))));
pal_28 = Fn((V _arrowThis294, int _argc284, V dark_290, V mid_291, V light_292, V n_293, V[] _rest285) => {
V hx_295 = default;
V A_296 = default;
V M_297 = default;
V L_298 = default;
hx_295 = Fn((V _arrowThis306, int _argc299, V c_305, V _a302, V _a303, V _a304, V[] _rest300) => {
MC[] _mc316 = _mc;
return InvokeC(Arr(((V)(1D)), ((V)(3D)), ((V)(5D))), "map", ref _mc316[22], Fn((V _arrowThis314, int _argc307, V i_313, V _a310, V _a311, V _a312, V[] _rest308) => {
MC[] _mc315 = _mc;
return ((V)(ParseInt(InvokeC(c_305, "slice", ref _mc315[21], i_313, Add(i_313, ((V)(2D)))), ((V)(16D)))));
}, 1, "", true));
}, 1, "", true);
A_296 = Call(hx_295, V.Undef, dark_290);
M_297 = Call(hx_295, V.Undef, mid_291);
L_298 = Call(hx_295, V.Undef, light_292);
return Array_from(Lit(ref _sh[0], _ln[0], Add(n_293, ((V)(1D)))), Fn((V _arrowThis325, int _argc317, V __323, V i_324, V _a321, V _a322, V[] _rest318) => {
MC[] _mc340 = _mc;
double t_326 = 0;
V a_327 = default;
V b_328 = default;
double u_329 = 0;
t_326 = (ToNum(i_324) / ToNum(n_293));
a_327 = ((t_326 < 0.5) ? A_296 : M_297);
b_328 = ((t_326 < 0.5) ? M_297 : L_298);
u_329 = ((t_326 < 0.5) ? (t_326 / 0.5) : ((t_326 - 0.5) / 0.5));
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(a_327, "map", ref _mc340[25], Fn((V _arrowThis338, int _argc330, V v_336, V k_337, V _a334, V _a335, V[] _rest331) => {
MC[] _mc339 = _mc;
return InvokeC(InvokeC(((V)(Round(ToNum(Add(v_336, ((V)(((ToNum(GetK(b_328, k_337)) - ToNum(v_336)) * u_329)))))))), "toString", ref _mc339[23], ((V)(16D))), "padStart", ref _mc339[24], ((V)(2D)), ((V)("0")));
}, 2, "", true)), "join", ref _mc340[26], ((V)("")))).End()));
return default;
}, 2, "", true));
return default;
}, 4, "", true);
pleatSet_29 = Fn((V _arrowThis350, int _argc341, V sp_347, V par_348, V linePar_349, V _a346, V[] _rest342) => {
MC[] _mc362 = _mc;
IC[] _ic353 = _ic;
V F_351 = default;
double H_352 = 0;
F_351 = Arr();
H_352 = (TAU_9 / (2D * ToNum(GetC(sp_347, "N", ref _ic353[19]))));
{
double k_354 = 0;
k_354 = 0D;
while (true) {
if (!(Lt(((V)(k_354)), GetC(sp_347, "N", ref _ic353[20])))) break;
V fg_356 = default;
double j_357 = 0;
fg_356 = Add((GetC(sp_347, "ph", ref _ic353[21]) is var _t358 && Truthy(_t358) ? _t358 : ((V)(0D))), ((V)(((k_354 * TAU_9) / ToNum(GetC(sp_347, "N", ref _ic353[22]))))));
j_357 = ((ToNum(Call(rnd_22, V.Undef, ((V)((k_354 * 1.7))))) - 0.5) * ToNum((GetC(sp_347, "jit", ref _ic353[23]) is var _t359 && Truthy(_t359) ? _t359 : ((V)(0D)))));
{
double side_360 = 0;
side_360 = 0D;
while (true) {
if (!((side_360 < 2D))) break;
PushC(F_351, ref _mc362[27], Lit(ref _sh[1], _ln[1], ((V)(side_360)), (NumTruthy(side_360) ? Add(fg_356, ((V)(H_352))) : fg_356), (NumTruthy(side_360) ? Add(fg_356, ((V)((2D * H_352)))) : Add(fg_356, ((V)(H_352)))), Add(GetC(sp_347, "yG", ref _ic353[24]), ((V)((j_357 * 0.5)))), Add(GetC(sp_347, "yR", ref _ic353[25]), ((V)(j_357))), ((V)(JsStrBuf.Begin().S("p").N(k_354).S("_").N(side_360).End())), Call(el_14, V.Undef, ((V)("path")), NewObj(0).V, par_348)));
side_360++;
}
}
k_354++;
}
}
return Lit(ref _sh[3], _ln[3], sp_347, F_351, ((V)(H_352)), par_348, Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[2], _ln[2], ((V)("none")), GetC(sp_347, "lc", ref _ic353[26]), GetC(sp_347, "lw", ref _ic353[27]), ((V)("round")), ((V)(0.75))), (linePar_349 is var _t363 && Truthy(_t363) ? _t363 : GetC(par_348, "parentNode", ref _ic353[28]))), Call(pal_28, V.Undef, GetI(GetC(sp_347, "cols", ref _ic353[29]), 0), GetI(GetC(sp_347, "cols", ref _ic353[30]), 1), GetI(GetC(sp_347, "cols", ref _ic353[31]), 2), ((V)(24D))));
return default;
}, 3, "", true);
pleatDraw_30 = Fn((V _arrowThis375, int _argc364, V D_370, V PS_371, V proj_372, V Z_373, V[] _rest365) => {
MC[] _mc485 = _mc;
IC[] _ic496 = _ic;
V sp_376 = default;
V F_377 = default;
V H_378 = default;
V rT_379 = default;
V y0_380 = default;
V yR_381 = default;
V tw_382 = default;
V dep_383 = default;
V U_384 = default;
V TW_385 = default;
V P3d_386 = default;
JsStrBuf gl_387 = null;
JsStrBuf lob_388 = null;
V L_389 = default;
V xt_374 = default;
xt_374 = (_argc364 > 4 ? _rest365[0] : V.Undef);
{ V _t390 = PS_371;
if (_t390.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t390));
{ V _t391 = Get(_t390, "sp");
sp_376 = _t391; }
{ V _t392 = Get(_t390, "F");
F_377 = _t392; }
{ V _t393 = Get(_t390, "H");
H_378 = _t393; } }
{ V _t394 = sp_376;
if (_t394.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t394));
{ V _t395 = Get(_t394, "rT");
rT_379 = _t395; }
{ V _t396 = Get(_t394, "y0");
y0_380 = _t396; }
{ V _t397 = Get(_t394, "yR");
yR_381 = _t397; }
{ V _t398 = Get(_t394, "tw");
tw_382 = _t398; }
{ V _t399 = Get(_t394, "dep");
dep_383 = _t399; } }
U_384 = Fn((V _arrowThis407, int _argc400, V y_406, V _a403, V _a404, V _a405, V[] _rest401) => {
return ((V)(H408(((ToNum(y_406) - ToNum(y0_380)) / (ToNum(yR_381) - ToNum(y0_380))), 0D, 1D)));
}, 1, "", true);
TW_385 = Fn((V _arrowThis416, int _argc409, V u_415, V _a412, V _a413, V _a414, V[] _rest410) => {
return Add(Call(tw_382, V.Undef, u_415), ((V)((ToNum(xt_374) * (1D - ToNum(u_415))))));
}, 1, "", true);
P3d_386 = Fn((V _arrowThis426, int _argc417, V f_423, V y_424, V ridge_425, V _a422, V[] _rest418) => {
V u_427 = default;
V ff_428 = default;
V r_429 = default;
u_427 = Call(U_384, V.Undef, y_424);
ff_428 = Add(f_423, Call(TW_385, V.Undef, u_427));
r_429 = Add(Call(rT_379, V.Undef, y_424), (Truthy(ridge_425) ? Call(dep_383, V.Undef, u_427) : ((V)((-0.25)))));
return Call(proj_372, V.Undef, ((V)((50D + (ToNum(r_429) * FdLibm.Sin(ToNum(ff_428)))))), y_424, ((V)((ToNum(r_429) * FdLibm.Cos(ToNum(ff_428))))));
return default;
}, 3, "", true);
gl_387 = new JsStrBuf("");
lob_388 = new JsStrBuf("");
L_389 = Arr();
InvokeC(F_377, "forEach", ref _mc485[42], Fn((V _arrowThis437, int _argc430, V o_436, V _a433, V _a434, V _a435, V[] _rest431) => {
MC[] _mc463 = _mc;
IC[] _ic462 = _ic;
double um_438 = 0;
V ym_439 = default;
V fm_440 = default;
V rm_441 = default;
double be_442 = 0;
V az_443 = default;
double g_444 = 0;
Tup n_445 = default;
Tup m_446 = default;
V fz_447 = default;
Tup p0_448 = default;
Tup p1_449 = default;
double sx_450 = 0;
double sy_451 = 0;
V ln_452 = default;
double b_453 = 0;
V ra_454 = default;
V rb_455 = default;
V ea_456 = default;
V eb_457 = default;
V A_458 = default;
V B_459 = default;
V lo_460 = default;
V c_461 = default;
um_438 = 0.45;
ym_439 = Add(y0_380, ((V)(((ToNum(yR_381) - ToNum(y0_380)) * um_438))));
fm_440 = Add(((V)((ToNum(Add(GetC(o_436, "fa", ref _ic462[32]), GetC(o_436, "fb", ref _ic462[33]))) / 2D))), Call(TW_385, V.Undef, ((V)(um_438))));
rm_441 = Call(rT_379, V.Undef, ym_439);
be_442 = (FdLibm.Atan2(ToNum(Add(Call(dep_383, V.Undef, ((V)(um_438))), ((V)(0.25)))), (ToNum(rm_441) * ToNum(H_378))) * (Truthy(GetC(o_436, "side", ref _ic462[34])) ? 1D : (-1D)));
az_443 = Add(fm_440, ((V)(be_442)));
g_444 = FdLibm.Atan(((ToNum(Call(rT_379, V.Undef, Add(ym_439, ((V)(1D))))) - ToNum(Call(rT_379, V.Undef, ((V)((ToNum(ym_439) - 1D)))))) / 2D));
n_445 = new Tup(((V)((FdLibm.Sin(ToNum(az_443)) * FdLibm.Cos(g_444)))), ((V)((-FdLibm.Sin(g_444)))), ((V)((FdLibm.Cos(ToNum(az_443)) * FdLibm.Cos(g_444)))));
m_446 = new Tup(((V)((50D + (ToNum(rm_441) * FdLibm.Sin(ToNum(fm_440)))))), ym_439, ((V)((ToNum(rm_441) * FdLibm.Cos(ToNum(fm_440))))));
fz_447 = Invoke(D_370, "facing", m_446.Get(0), m_446.Get(1), m_446.Get(2), n_445.Get(0), n_445.Get(1), n_445.Get(2));
if (LeN(fz_447, 0.02)) {
if (!SEqN(GetC(o_436, "on", ref _ic462[35]), 0D)) {
SetC(o_436, "on", ((V)(0D)), ref _ic462[36]);
InvokeC(GetC(o_436, "e", ref _ic462[37]), "setAttribute", ref _mc463[28], ((V)("d")), ((V)("M0 0")));
}
return default;
}
SetC(o_436, "on", ((V)(1D)), ref _ic462[38]);
p0_448 = CallT(proj_372, V.Undef, m_446.Get(0), m_446.Get(1), m_446.Get(2));
p1_449 = CallT(proj_372, V.Undef, Add(m_446.Get(0), n_445.Get(0)), Add(m_446.Get(1), n_445.Get(1)), Add(m_446.Get(2), n_445.Get(2)));
sx_450 = ((ToNum(p1_449.Get(0)) - ToNum(p0_448.Get(0))) / ToNum(GetC(D_370, "kS", ref _ic462[39])));
sy_451 = ((ToNum(p1_449.Get(1)) - ToNum(p0_448.Get(1))) / ToNum(GetC(D_370, "kS", ref _ic462[40])));
ln_452 = (((V)(Hypot(sx_450, sy_451, ToNum(fz_447)))) is var _t464 && Truthy(_t464) ? _t464 : ((V)(1D)));
b_453 = ((((sx_450 * ToNum(GetI(LV_27, 0))) + (sy_451 * ToNum(GetI(LV_27, 1)))) + (ToNum(fz_447) * ToNum(GetI(LV_27, 2)))) / ToNum(ln_452));
ra_454 = (SEqN(GetC(o_436, "side", ref _ic462[41]), 1D) ? V.True : V.False);
rb_455 = (SEqN(GetC(o_436, "side", ref _ic462[42]), 0D) ? V.True : V.False);
ea_456 = (Truthy(ra_454) ? GetC(o_436, "yre", ref _ic462[43]) : GetC(o_436, "yge", ref _ic462[44]));
eb_457 = (Truthy(rb_455) ? GetC(o_436, "yre", ref _ic462[45]) : GetC(o_436, "yge", ref _ic462[46]));
A_458 = Arr();
B_459 = Arr();
lo_460 = Arr();
{
double i_465 = 0;
i_465 = 0D;
while (true) {
if (!((i_465 <= 10D))) break;
PushC(A_458, ref _mc463[29], Call(P3d_386, V.Undef, GetC(o_436, "fa", ref _ic462[47]), Add(y0_380, ((V)((((ToNum(ea_456) - ToNum(y0_380)) * i_465) / 10D)))), ra_454));
PushC(B_459, ref _mc463[30], Call(P3d_386, V.Undef, GetC(o_436, "fb", ref _ic462[48]), Add(y0_380, ((V)((((ToNum(eb_457) - ToNum(y0_380)) * i_465) / 10D)))), rb_455));
i_465++;
}
}
{
double i_467 = 0;
i_467 = 1D;
while (true) {
if (!((i_467 <= 5D))) break;
double t_469 = 0;
V f_470 = default;
double s_471 = 0;
V y_472 = default;
V u_473 = default;
double r_474 = 0;
V ff_475 = default;
t_469 = (i_467 / 6D);
f_470 = Add(GetC(o_436, "fa", ref _ic462[49]), ((V)(((ToNum(GetC(o_436, "fb", ref _ic462[50])) - ToNum(GetC(o_436, "fa", ref _ic462[51]))) * t_469))));
s_471 = FdLibm.Sin((((Truthy(GetC(o_436, "side", ref _ic462[52])) ? (1D - t_469) : t_469) * System.Math.PI) / 2D));
y_472 = Add(GetC(o_436, "yge", ref _ic462[53]), ((V)(((ToNum(GetC(o_436, "yre", ref _ic462[54])) - ToNum(GetC(o_436, "yge", ref _ic462[55]))) * s_471))));
u_473 = Call(U_384, V.Undef, y_472);
r_474 = ((ToNum(Call(rT_379, V.Undef, y_472)) - 0.25) + (ToNum(Add(Call(dep_383, V.Undef, u_473), ((V)(0.25)))) * s_471));
ff_475 = Add(f_470, Call(TW_385, V.Undef, u_473));
PushC(lo_460, ref _mc463[31], Call(proj_372, V.Undef, ((V)((50D + (r_474 * FdLibm.Sin(ToNum(ff_475)))))), y_472, ((V)((r_474 * FdLibm.Cos(ToNum(ff_475)))))));
i_467++;
}
}
InvokeC(GetC(o_436, "e", ref _ic462[56]), "setAttribute", ref _mc463[35], ((V)("d")), Call(polyD_16, V.Undef, InvokeC(A_458, "concat", ref _mc463[34], lo_460, InvokeC(InvokeC(B_459, "slice", ref _mc463[32]), "reverse", ref _mc463[33]))));
c_461 = GetIdx(GetC(PS_371, "PAL", ref _ic462[57]), Round((H408((0.3 + (0.95 * b_453)), 0D, 1D) * 24D)));
if (!SEq(GetC(o_436, "c", ref _ic462[58]), c_461)) {
SetC(o_436, "c", c_461, ref _ic462[59]);
InvokeC(GetC(o_436, "e", ref _ic462[60]), "setAttribute", ref _mc463[36], ((V)("fill")), c_461);
}
if (!(Truthy(GetC(o_436, "side", ref _ic462[61])))) {
gl_387.S("M").V(InvokeC(InvokeC(A_458, "map", ref _mc463[37], pt_15), "join", ref _mc463[38], ((V)("L"))));
}
if (Truthy(GetC(sp_376, "lobe", ref _ic462[62]))) {
lob_388.S("M").V(InvokeC(InvokeC(lo_460, "map", ref _mc463[39], Fn((V _arrowThis483, int _argc476, V p_482, V _a479, V _a480, V _a481, V[] _rest477) => {
IC[] _ic484 = _ic;
return Call(pt_15, V.Undef, Arr(GetI(p_482, 0), Add(GetI(p_482, 1), ((V)((0.7 * ToNum(GetC(D_370, "kS", ref _ic484[63]))))))));
}, 1, "", true)), "join", ref _mc463[40], ((V)("L"))));
}
PushC(L_389, ref _mc463[41], Lit(ref _sh[4], _ln[4], GetC(o_436, "id", ref _ic462[64]), GetC(o_436, "e", ref _ic462[65]), Call(Z_373, V.Undef, m_446.Get(0), m_446.Get(1), m_446.Get(2))));
return default;
}, 1, "", true));
InvokeC(L_389, "sort", ref _mc485[43], Fn((V _arrowThis494, int _argc486, V a_492, V b_493, V _a490, V _a491, V[] _rest487) => {
IC[] _ic495 = _ic;
return ((V)((ToNum(GetC(a_492, "z", ref _ic495[66])) - ToNum(GetC(b_493, "z", ref _ic495[67])))));
}, 2, "", true));
InvokeC(SN_45, "order", ref _mc485[44], GetC(PS_371, "par", ref _ic496[68]), L_389);
InvokeC(GetC(PS_371, "ln", ref _ic496[69]), "setAttribute", ref _mc485[45], ((V)("d")), (((V)(gl_387.Str)) is var _t497 && Truthy(_t497) ? _t497 : ((V)("M0 0"))));
return ((V)(lob_388.Str));
return default;
}, 5, "", true);
SA_31 = Fn((V _arrowThis507, int _argc498, V e_504, V k_505, V v_506, V _a503, V[] _rest499) => {
MC[] _mc508 = _mc;
if (!SEq(GetK(e_504, ((V)(JsStrBuf.Begin().S("_").V(k_505).End()))), v_506)) {
SetK(e_504, ((V)(JsStrBuf.Begin().S("_").V(k_505).End())), v_506);
InvokeC(e_504, "setAttribute", ref _mc508[46], k_505, v_506);
}
return default;
}, 3, "", true);
longSet_32 = Fn((V _arrowThis519, int _argc509, V S_515, V sp_516, V par_517, V linePar_518, V[] _rest510) => {
MC[] _mc552 = _mc;
IC[] _ic525 = _ic;
V F_520 = default;
double H_521 = 0;
V u_522 = default;
V LG_523 = default;
V lg_524 = default;
F_520 = Arr();
H_521 = (TAU_9 / (2D * ToNum(GetC(sp_516, "N", ref _ic525[70]))));
u_522 = GetC(S_515, "u", ref _ic525[71]);
LG_523 = Fn((V _arrowThis534, int _argc526, V id_532, V a_533, V _a530, V _a531, V[] _rest527) => {
IC[] _ic535 = _ic;
return Call(el_14, V.Undef, ((V)("linearGradient")), Object_assign(Lit(ref _sh[5], _ln[5], Add(id_532, u_522), ((V)("userSpaceOnUse")), ((V)(50D)), GetC(sp_516, "y0", ref _ic535[72]), ((V)(50D)), GetC(sp_516, "y1", ref _ic535[73])), (a_533 is var _t536 && Truthy(_t536) ? _t536 : NewObj(0).V)), GetC(S_515, "df", ref _ic535[74]));
}, 2, "", true);
{
double k_537 = 0;
k_537 = 0D;
while (true) {
if (!(Lt(((V)(k_537)), GetC(sp_516, "N", ref _ic525[75])))) break;
V fg_539 = default;
fg_539 = Add((GetC(sp_516, "ph", ref _ic525[76]) is var _t540 && Truthy(_t540) ? _t540 : ((V)(0D))), ((V)(((k_537 * TAU_9) / ToNum(GetC(sp_516, "N", ref _ic525[77]))))));
{
double side_541 = 0;
side_541 = 0D;
while (true) {
if (!((side_541 < 2D))) break;
V g_543 = default;
g_543 = Call(LG_523, V.Undef, ((V)(JsStrBuf.Begin().S("lp").N(k_537).S("_").N(side_541).End())));
PushC(F_520, ref _mc552[48], Lit(ref _sh[8], _ln[8], ((V)(side_541)), (NumTruthy(side_541) ? Add(fg_539, ((V)(H_521))) : fg_539), (NumTruthy(side_541) ? Add(fg_539, ((V)((2D * H_521)))) : Add(fg_539, ((V)(H_521)))), ((V)(JsStrBuf.Begin().S("p").N(k_537).S("_").N(side_541).End())), g_543, InvokeC(GetC(sp_516, "SY", ref _ic525[79]), "map", ref _mc552[47], Fn((V _arrowThis550, int _argc544, V _a546, V _a547, V _a548, V _a549, V[] _rest545) => {
IC[] _ic551 = _ic;
return Call(el_14, V.Undef, ((V)("stop")), Lit(ref _sh[6], _ln[6], ((V)(0D)), GetI(GetC(sp_516, "cols", ref _ic551[78]), 1)), g_543);
}, 0, "", true)), Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[7], _ln[7], ((V)(JsStrBuf.Begin().S("url(#lp").N(k_537).S("_").N(side_541).V(u_522).S(")").End()))), par_517)));
side_541++;
}
}
k_537++;
}
}
lg_524 = Call(LG_523, V.Undef, ((V)("lpl")));
InvokeC(GetC(sp_516, "LS", ref _ic525[81]), "forEach", ref _mc552[49], Fn((V _arrowThis564, int _argc553, V _a555, V _a556, V _a557, V _a558, V[] _rest554) => {
IC[] _ic565 = _ic;
V o_561 = default;
V op_563 = default;
{ V _t559 = ListOf(_a555);
{ V _t560 = GetIdx(_t559, 0D);
o_561 = _t560; }
{ V _t562 = GetIdx(_t559, 1D);
op_563 = _t562; }
}
return Call(el_14, V.Undef, ((V)("stop")), Lit(ref _sh[9], _ln[9], o_561, GetC(sp_516, "lc", ref _ic565[80]), op_563), lg_524);
}, 1, "", true));
return Lit(ref _sh[12], _ln[12], sp_516, F_520, ((V)(H_521)), par_517, lg_524, Array_from(Lit(ref _sh[10], _ln[10], Add(GetC(sp_516, "NY", ref _ic525[82]), ((V)(1D)))), Fn((V _arrowThis574, int _argc566, V __572, V i_573, V _a570, V _a571, V[] _rest567) => {
IC[] _ic575 = _ic;
return Add(GetC(sp_516, "y0", ref _ic575[83]), ((V)((((ToNum(GetC(sp_516, "y1", ref _ic575[84])) - ToNum(GetC(sp_516, "y0", ref _ic575[85]))) * ToNum(i_573)) / ToNum(GetC(sp_516, "NY", ref _ic575[86]))))));
}, 2, "", true)), Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[11], _ln[11], ((V)("none")), ((V)(JsStrBuf.Begin().S("url(#lpl").V(u_522).S(")").End())), GetC(sp_516, "lw", ref _ic525[87]), ((V)("round")), ((V)("round"))), (linePar_518 is var _t576 && Truthy(_t576) ? _t576 : GetC(par_517, "parentNode", ref _ic525[88]))), Call(pal_28, V.Undef, GetI(GetC(sp_516, "cols", ref _ic525[89]), 0), GetI(GetC(sp_516, "cols", ref _ic525[90]), 1), GetI(GetC(sp_516, "cols", ref _ic525[91]), 2), ((V)(24D))));
return default;
}, 4, "", true);
longDraw_33 = Fn((V _arrowThis588, int _argc577, V D_583, V PS_584, V proj_585, V Z_586, V[] _rest578) => {
MC[] _mc738 = _mc;
IC[] _ic749 = _ic;
V sp_589 = default;
V F_590 = default;
V H_591 = default;
V YS_592 = default;
V rT_593 = default;
V dep_594 = default;
V SY_595 = default;
V r3_596 = default;
V gT_597 = default;
V X3_598 = default;
JsStrBuf gl_599 = null;
V L_600 = default;
Tup t0_601 = default;
Tup t1_602 = default;
V TW_587 = default;
TW_587 = (_argc577 > 4 ? _rest578[0] : V.Undef);
{ V _t603 = PS_584;
if (_t603.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t603));
{ V _t604 = Get(_t603, "sp");
sp_589 = _t604; }
{ V _t605 = Get(_t603, "F");
F_590 = _t605; }
{ V _t606 = Get(_t603, "H");
H_591 = _t606; }
{ V _t607 = Get(_t603, "YS");
YS_592 = _t607; } }
{ V _t608 = sp_589;
if (_t608.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t608));
{ V _t609 = Get(_t608, "rT");
rT_593 = _t609; }
{ V _t610 = Get(_t608, "dep");
dep_594 = _t610; }
{ V _t611 = Get(_t608, "SY");
SY_595 = _t611; } }
r3_596 = Fn((V _arrowThis619, int _argc612, V v_618, V _a615, V _a616, V _a617, V[] _rest613) => {
return ((V)((Round((ToNum(v_618) * 1000D)) / 1000D)));
}, 1, "", true);
gT_597 = Fn((V _arrowThis627, int _argc620, V y_626, V _a623, V _a624, V _a625, V[] _rest621) => {
return ((V)(FdLibm.Atan(((ToNum(Call(rT_593, V.Undef, Add(y_626, ((V)(1D))))) - ToNum(Call(rT_593, V.Undef, ((V)((ToNum(y_626) - 1D)))))) / 2D))));
}, 1, "", true);
X3_598 = FnTup((V _arrowThis637, int _argc628, V f_634, V y_635, V ridge_636, V _a633, V[] _rest629) => {
V ff_638 = default;
V r_639 = default;
ff_638 = Add(f_634, Call(TW_587, V.Undef, y_635));
r_639 = Add(Call(rT_593, V.Undef, y_635), (Truthy(ridge_636) ? Call(dep_594, V.Undef, y_635) : ((V)((-0.25)))));
return new Tup(((V)((50D + (ToNum(r_639) * FdLibm.Sin(ToNum(ff_638)))))), y_635, ((V)((ToNum(r_639) * FdLibm.Cos(ToNum(ff_638))))));
return default;
}, 3, "", true);
gl_599 = new JsStrBuf("");
L_600 = Arr();
InvokeC(F_590, "forEach", ref _mc738[61], Fn((V _arrowThis647, int _argc640, V o_646, V _a643, V _a644, V _a645, V[] _rest641) => {
MC[] _mc685 = _mc;
IC[] _ic686 = _ic;
V vis_648 = default;
V zs_649 = default;
V C_650 = default;
V ra_651 = default;
V A3_652 = default;
V A_653 = default;
V B_654 = default;
V a_655 = default;
V bq_656 = default;
double vx_657 = 0;
double vy_658 = 0;
V vv_659 = default;
double of_660 = 0;
vis_648 = (false ? V.True : V.False);
zs_649 = ((V)(0D));
C_650 = InvokeC(SY_595, "map", ref _mc685[50], Fn((V _arrowThis668, int _argc661, V y_667, V _a664, V _a665, V _a666, V[] _rest662) => {
IC[] _ic683 = _ic;
V fm_669 = default;
V rm_670 = default;
double be_671 = 0;
V az_672 = default;
V g_673 = default;
Tup n_674 = default;
Tup m_675 = default;
V fz_676 = default;
V p0_677 = default;
Tup p1_678 = default;
double sx_679 = 0;
double sy_680 = 0;
V ln_681 = default;
double b_682 = 0;
fm_669 = Add(((V)((ToNum(Add(GetC(o_646, "fa", ref _ic683[92]), GetC(o_646, "fb", ref _ic683[93]))) / 2D))), Call(TW_587, V.Undef, y_667));
rm_670 = Call(rT_593, V.Undef, y_667);
be_671 = (FdLibm.Atan2(ToNum(Add(Call(dep_594, V.Undef, y_667), ((V)(0.25)))), (ToNum(rm_670) * ToNum(H_591))) * (Truthy(GetC(o_646, "side", ref _ic683[94])) ? 1D : (-1D)));
az_672 = Add(fm_669, ((V)(be_671)));
g_673 = Call(gT_597, V.Undef, y_667);
n_674 = new Tup(((V)((FdLibm.Sin(ToNum(az_672)) * FdLibm.Cos(ToNum(g_673))))), ((V)((-FdLibm.Sin(ToNum(g_673))))), ((V)((FdLibm.Cos(ToNum(az_672)) * FdLibm.Cos(ToNum(g_673))))));
m_675 = new Tup(((V)((50D + (ToNum(rm_670) * FdLibm.Sin(ToNum(fm_669)))))), y_667, ((V)((ToNum(rm_670) * FdLibm.Cos(ToNum(fm_669))))));
fz_676 = Invoke(D_583, "facing", m_675.Get(0), m_675.Get(1), m_675.Get(2), n_674.Get(0), n_674.Get(1), n_674.Get(2));
if (GtN(fz_676, 0.02)) {
vis_648 = (true ? V.True : V.False);
}
zs_649 = Add(zs_649, Call(Z_586, V.Undef, m_675.Get(0), m_675.Get(1), m_675.Get(2)));
p0_677 = Call(proj_585, V.Undef, m_675.Get(0), m_675.Get(1), m_675.Get(2));
p1_678 = CallT(proj_585, V.Undef, Add(m_675.Get(0), n_674.Get(0)), Add(m_675.Get(1), n_674.Get(1)), Add(m_675.Get(2), n_674.Get(2)));
sx_679 = ((ToNum(p1_678.Get(0)) - ToNum(GetI(p0_677, 0))) / ToNum(GetC(D_583, "kS", ref _ic683[95])));
sy_680 = ((ToNum(p1_678.Get(1)) - ToNum(GetI(p0_677, 1))) / ToNum(GetC(D_583, "kS", ref _ic683[96])));
ln_681 = (((V)(Hypot(sx_679, sy_680, ToNum(fz_676)))) is var _t684 && Truthy(_t684) ? _t684 : ((V)(1D)));
b_682 = ((((sx_679 * ToNum(GetI(LV_27, 0))) + (sy_680 * ToNum(GetI(LV_27, 1)))) + (ToNum(fz_676) * ToNum(GetI(LV_27, 2)))) / ToNum(ln_681));
return Lit(ref _sh[13], _ln[13], p0_677, GetIdx(GetC(PS_584, "PAL", ref _ic683[97]), Round((H408((0.3 + (0.95 * b_682)), 0D, 1D) * 24D))));
return default;
}, 1, "", true));
if (!(Truthy(vis_648))) {
if (!SEqN(GetC(o_646, "on", ref _ic686[98]), 0D)) {
SetC(o_646, "on", ((V)(0D)), ref _ic686[99]);
InvokeC(GetC(o_646, "e", ref _ic686[100]), "setAttribute", ref _mc685[51], ((V)("d")), ((V)("M0 0")));
}
return default;
}
SetC(o_646, "on", ((V)(1D)), ref _ic686[101]);
ra_651 = (SEqN(GetC(o_646, "side", ref _ic686[102]), 1D) ? V.True : V.False);
A3_652 = InvokeC(YS_592, "map", ref _mc685[52], FnTup((V _arrowThis694, int _argc687, V y_693, V _a690, V _a691, V _a692, V[] _rest688) => {
IC[] _ic695 = _ic;
return CallT(X3_598, V.Undef, GetC(o_646, "fa", ref _ic695[103]), y_693, ra_651);
}, 1, "", true));
A_653 = InvokeC(A3_652, "map", ref _mc685[53], Fn((V _arrowThis703, int _argc696, V p_702, V _a699, V _a700, V _a701, V[] _rest697) => {
return Call(proj_585, V.Undef, GetI(p_702, 0), GetI(p_702, 1), GetI(p_702, 2));
}, 1, "", true));
B_654 = InvokeC(YS_592, "map", ref _mc685[54], Fn((V _arrowThis711, int _argc704, V y_710, V _a707, V _a708, V _a709, V[] _rest705) => {
IC[] _ic713 = _ic;
Tup p_712 = default;
p_712 = CallT(X3_598, V.Undef, GetC(o_646, "fb", ref _ic713[104]), y_710, (!(Truthy(ra_651)) ? V.True : V.False));
return Call(proj_585, V.Undef, p_712.Get(0), p_712.Get(1), p_712.Get(2));
return default;
}, 1, "", true));
InvokeC(GetC(o_646, "e", ref _ic686[105]), "setAttribute", ref _mc685[57], ((V)("d")), Call(polyD_16, V.Undef, InvokeC(A_653, "concat", ref _mc685[56], InvokeC(B_654, "reverse", ref _mc685[55]))));
a_655 = GetC(GetI(C_650, 0), "p", ref _ic686[106]);
bq_656 = GetC(GetIdx(C_650, (ToNum(GetLen(C_650)) - 1D)), "p", ref _ic686[107]);
vx_657 = (ToNum(GetI(bq_656, 0)) - ToNum(GetI(a_655, 0)));
vy_658 = (ToNum(GetI(bq_656, 1)) - ToNum(GetI(a_655, 1)));
vv_659 = (((V)(((vx_657 * vx_657) + (vy_658 * vy_658)))) is var _t714 && Truthy(_t714) ? _t714 : ((V)(1D)));
Call(SA_31, V.Undef, GetC(o_646, "g", ref _ic686[108]), ((V)("x1")), ((V)(H715(ToNum(GetI(a_655, 0))))));
Call(SA_31, V.Undef, GetC(o_646, "g", ref _ic686[109]), ((V)("y1")), ((V)(H715(ToNum(GetI(a_655, 1))))));
Call(SA_31, V.Undef, GetC(o_646, "g", ref _ic686[110]), ((V)("x2")), ((V)(H715(ToNum(GetI(bq_656, 0))))));
Call(SA_31, V.Undef, GetC(o_646, "g", ref _ic686[111]), ((V)("y2")), ((V)(H715(ToNum(GetI(bq_656, 1))))));
of_660 = 0D;
InvokeC(C_650, "forEach", ref _mc685[58], Fn((V _arrowThis724, int _argc716, V s_722, V i_723, V _a720, V _a721, V[] _rest717) => {
IC[] _ic725 = _ic;
of_660 = Max(of_660, H408(((((ToNum(GetI(GetC(s_722, "p", ref _ic725[112]), 0)) - ToNum(GetI(a_655, 0))) * vx_657) + ((ToNum(GetI(GetC(s_722, "p", ref _ic725[113]), 1)) - ToNum(GetI(a_655, 1))) * vy_658)) / ToNum(vv_659)), 0D, 1D));
Call(SA_31, V.Undef, GetK(GetC(o_646, "st", ref _ic725[114]), i_723), ((V)("offset")), ((V)(H715(of_660))));
Call(SA_31, V.Undef, GetK(GetC(o_646, "st", ref _ic725[115]), i_723), ((V)("stop-color")), GetC(s_722, "c", ref _ic725[116]));
return default;
}, 2, "", true));
if (!(Truthy(GetC(o_646, "side", ref _ic686[117])))) {
gl_599.V(Call(runs_21, V.Undef, A_653, InvokeC(A3_652, "map", ref _mc685[59], Fn((V _arrowThis734, int _argc726, V p_732, V i_733, V _a730, V _a731, V[] _rest727) => {
IC[] _ic737 = _ic;
V ff_735 = default;
V g_736 = default;
ff_735 = Add(GetC(o_646, "fa", ref _ic737[118]), Call(TW_587, V.Undef, GetK(YS_592, i_733)));
g_736 = Call(gT_597, V.Undef, GetK(YS_592, i_733));
return (GtN(Invoke(D_583, "facing", GetI(p_732, 0), GetI(p_732, 1), GetI(p_732, 2), ((V)((FdLibm.Sin(ToNum(ff_735)) * FdLibm.Cos(ToNum(g_736))))), ((V)((-FdLibm.Sin(ToNum(g_736))))), ((V)((FdLibm.Cos(ToNum(ff_735)) * FdLibm.Cos(ToNum(g_736)))))), 0.05) ? V.True : V.False);
return default;
}, 2, "", true))));
}
PushC(L_600, ref _mc685[60], Lit(ref _sh[14], _ln[14], GetC(o_646, "id", ref _ic686[119]), GetC(o_646, "e", ref _ic686[120]), ((V)((ToNum(zs_649) / ToNum(GetLen(SY_595)))))));
return default;
}, 1, "", true));
InvokeC(L_600, "sort", ref _mc738[62], Fn((V _arrowThis747, int _argc739, V a_745, V b_746, V _a743, V _a744, V[] _rest740) => {
IC[] _ic748 = _ic;
return ((V)((ToNum(GetC(a_745, "z", ref _ic748[121])) - ToNum(GetC(b_746, "z", ref _ic748[122])))));
}, 2, "", true));
InvokeC(SN_45, "order", ref _mc738[63], GetC(PS_584, "par", ref _ic749[123]), L_600);
InvokeC(GetC(PS_584, "ln", ref _ic749[124]), "setAttribute", ref _mc738[64], ((V)("d")), (((V)(gl_599.Str)) is var _t750 && Truthy(_t750) ? _t750 : ((V)("M0 0"))));
t0_601 = CallT(proj_585, V.Undef, ((V)(50D)), GetC(sp_589, "y0", ref _ic749[125]), ((V)(0D)));
t1_602 = CallT(proj_585, V.Undef, ((V)(50D)), GetC(sp_589, "y1", ref _ic749[126]), ((V)(0D)));
Call(SA_31, V.Undef, GetC(PS_584, "lg", ref _ic749[127]), ((V)("x1")), ((V)(H715(ToNum(t0_601.Get(0))))));
Call(SA_31, V.Undef, GetC(PS_584, "lg", ref _ic749[128]), ((V)("y1")), ((V)(H715(ToNum(t0_601.Get(1))))));
Call(SA_31, V.Undef, GetC(PS_584, "lg", ref _ic749[129]), ((V)("x2")), ((V)(H715(ToNum(t1_602.Get(0))))));
Call(SA_31, V.Undef, GetC(PS_584, "lg", ref _ic749[130]), ((V)("y2")), ((V)(H715(ToNum(t1_602.Get(1))))));
return default;
}, 5, "", true);
resample_34 = Fn((V _arrowThis759, int _argc751, V Q_757, V n_758, V _a755, V _a756, V[] _rest752) => {
MC[] _mc768 = _mc;
V L_760 = default;
V tot_761 = default;
V @out_762 = default;
double j_763 = 0;
L_760 = Arr(((V)(0D)));
{
double i_764 = 0;
i_764 = 1D;
while (true) {
if (!(Le(((V)(i_764)), GetLen(Q_757)))) break;
V a_766 = default;
V b_767 = default;
a_766 = GetIdx(Q_757, (i_764 - 1D));
b_767 = GetIdx(Q_757, (i_764 % ToNum(GetLen(Q_757))));
PushC(L_760, ref _mc768[65], Add(GetIdx(L_760, (i_764 - 1D)), ((V)(Hypot((ToNum(GetI(b_767, 0)) - ToNum(GetI(a_766, 0))), (ToNum(GetI(b_767, 1)) - ToNum(GetI(a_766, 1))))))));
i_764++;
}
}
tot_761 = GetIdx(L_760, (ToNum(GetLen(L_760)) - 1D));
@out_762 = Arr();
j_763 = 0D;
{
double k_769 = 0;
k_769 = 0D;
while (true) {
if (!(Lt(((V)(k_769)), n_758))) break;
double s_771 = 0;
V a_772 = default;
V b_773 = default;
double u_774 = 0;
s_771 = ((ToNum(tot_761) * k_769) / ToNum(n_758));
while (LtN(GetIdx(L_760, (j_763 + 1D)), s_771)) {
j_763++;
}
a_772 = GetIdx(Q_757, j_763);
b_773 = GetIdx(Q_757, ((j_763 + 1D) % ToNum(GetLen(Q_757))));
u_774 = ((s_771 - ToNum(GetIdx(L_760, j_763))) / ToNum((((V)((ToNum(GetIdx(L_760, (j_763 + 1D))) - ToNum(GetIdx(L_760, j_763))))) is var _t775 && Truthy(_t775) ? _t775 : ((V)(1D)))));
PushC(@out_762, ref _mc768[66], Arr(Add(GetI(a_772, 0), ((V)(((ToNum(GetI(b_773, 0)) - ToNum(GetI(a_772, 0))) * u_774)))), Add(GetI(a_772, 1), ((V)(((ToNum(GetI(b_773, 1)) - ToNum(GetI(a_772, 1))) * u_774))))));
k_769++;
}
}
return @out_762;
return default;
}, 2, "", true);
inside_35 = Fn(Natives.InsideFn, 3, "inside", true);
segDist_36 = Fn(Natives.SegDistFn, 3, "segDist", true);
sdist_37 = Fn((V _arrowThis785, int _argc776, V O_782, V x_783, V y_784, V _a781, V[] _rest777) => {
return ((V)(((Truthy(Call(inside_35, V.Undef, O_782, x_783, y_784)) ? 1D : (-1D)) * ToNum(Call(segDist_36, V.Undef, O_782, x_783, y_784)))));
}, 3, "", true);
HWC_38 = New(GV("Map", ref _ic52[131]));
halfW_39 = Fn((V _arrowThis794, int _argc786, V O_792, V y_793, V _a790, V _a791, V[] _rest787) => {
MC[] _mc797 = _mc;
IC[] _ic798 = _ic;
V m_795 = default;
V v_796 = default;
m_795 = InvokeC(HWC_38, "get", ref _mc797[67], O_792);
if (!(Truthy(m_795))) {
if (GtN(GetC(HWC_38, "size", ref _ic798[132]), 64D)) {
InvokeC(HWC_38, "clear", ref _mc797[68]);
}
m_795 = New(GV("Map", ref _ic798[133]));
InvokeC(HWC_38, "set", ref _mc797[69], O_792, m_795);
}
v_796 = InvokeC(m_795, "get", ref _mc797[70], y_793);
if (SEq(v_796, V.Undef)) {
v_796 = Call(halfW0_40, V.Undef, O_792, y_793);
if (LtN(GetC(m_795, "size", ref _ic798[134]), 4096D)) {
InvokeC(m_795, "set", ref _mc797[71], y_793, v_796);
}
}
return v_796;
return default;
}, 2, "", true);
halfW0_40 = Fn((V _arrowThis807, int _argc799, V O_805, V y_806, V _a803, V _a804, V[] _rest800) => {
V lo_808 = default;
V hi_809 = default;
lo_808 = ((V)(1000000000D));
hi_809 = ((V)((-1000000000D)));
{
double i_810 = 0;
i_810 = 0D;
while (true) {
if (!(Lt(((V)(i_810)), GetLen(O_805)))) break;
V a_812 = default;
V b_813 = default;
a_812 = GetIdx(O_805, i_810);
b_813 = GetIdx(O_805, ((i_810 + 1D) % ToNum(GetLen(O_805))));
if (((((ToNum(GetI(a_812, 1)) - ToNum(y_806)) * (ToNum(GetI(b_813, 1)) - ToNum(y_806))) <= 0D) && !SEq(GetI(a_812, 1), GetI(b_813, 1)))) {
V x_814 = default;
x_814 = Add(GetI(a_812, 0), ((V)((((ToNum(GetI(b_813, 0)) - ToNum(GetI(a_812, 0))) * (ToNum(y_806) - ToNum(GetI(a_812, 1)))) / (ToNum(GetI(b_813, 1)) - ToNum(GetI(a_812, 1)))))));
if (Lt(x_814, lo_808)) {
lo_808 = x_814;
}
if (Gt(x_814, hi_809)) {
hi_809 = x_814;
}
}
i_810++;
}
}
return ((V)((Lt(hi_809, lo_808) ? 0D : ((ToNum(hi_809) - ToNum(lo_808)) / 2D))));
return default;
}, 2, "", true);
offset_41 = Fn((V _arrowThis823, int _argc815, V O_821, V b_822, V _a819, V _a820, V[] _rest816) => {
MC[] _mc842 = _mc;
V n_824 = default;
if (!(Truthy(b_822))) {
return O_821;
}
n_824 = GetLen(O_821);
return InvokeC(O_821, "map", ref _mc842[72], FnTup((V _arrowThis833, int _argc825, V p_831, V i_832, V _a829, V _a830, V[] _rest826) => {
V a_834 = default;
V c_835 = default;
double tx_836 = 0;
double ty_837 = 0;
V L_838 = default;
double nx_839 = 0;
double ny_840 = 0;
a_834 = GetIdx(O_821, (ToNum(Add(((V)((ToNum(i_832) - 1D))), n_824)) % ToNum(n_824)));
c_835 = GetIdx(O_821, (ToNum(Add(i_832, ((V)(1D)))) % ToNum(n_824)));
tx_836 = (ToNum(GetI(c_835, 0)) - ToNum(GetI(a_834, 0)));
ty_837 = (ToNum(GetI(c_835, 1)) - ToNum(GetI(a_834, 1)));
L_838 = (((V)(Hypot(tx_836, ty_837))) is var _t841 && Truthy(_t841) ? _t841 : ((V)(1D)));
nx_839 = ((-ty_837) / ToNum(L_838));
ny_840 = (tx_836 / ToNum(L_838));
if (!(Truthy(Call(inside_35, V.Undef, O_821, Add(GetI(p_831, 0), ((V)((nx_839 * 0.4)))), Add(GetI(p_831, 1), ((V)((ny_840 * 0.4)))))))) {
nx_839 = (-nx_839);
ny_840 = (-ny_840);
}
return new Tup(Add(GetI(p_831, 0), ((V)((nx_839 * ToNum(b_822))))), Add(GetI(p_831, 1), ((V)((ny_840 * ToNum(b_822))))));
return default;
}, 2, "", true));
return default;
}, 2, "", true);
pillowRings_42 = Fn((V _arrowThis853, int _argc843, V O_849, V T_850, V b_851, V K_852, V[] _rest844) => {
MC[] _mc858 = _mc;
V R_854 = default;
R_854 = Arr();
{
double k_855 = 0;
k_855 = 0D;
while (true) {
if (!(Le(((V)(k_855)), K_852))) break;
double th_857 = 0;
th_857 = (((k_855 / ToNum(K_852)) * System.Math.PI) / 2D);
PushC(R_854, ref _mc858[73], Lit(ref _sh[15], _ln[15], ((V)((ToNum(T_850) * FdLibm.Sin(th_857)))), Call(offset_41, V.Undef, O_849, ((V)((ToNum(b_851) * (1D - FdLibm.Cos(th_857))))))));
k_855++;
}
}
return R_854;
return default;
}, 4, "", true);
pillowZ_43 = Fn((V _arrowThis868, int _argc859, V O_865, V T_866, V b_867, V _a864, V[] _rest860) => {
return Fn((V _arrowThis877, int _argc869, V x_875, V y_876, V _a873, V _a874, V[] _rest870) => {
V d_878 = default;
double u_879 = 0;
d_878 = Call(sdist_37, V.Undef, O_865, x_875, y_876);
if (LeN(d_878, 0D)) {
return ((V)(0D));
}
u_879 = Min(1D, (ToNum(d_878) / ToNum(b_867)));
return ((V)((ToNum(T_866) * System.Math.Sqrt((1D - ((1D - u_879) * (1D - u_879)))))));
return default;
}, 2, "", true);
}, 3, "", true);
MODELS_44 = NewObj(0).V;
SN_45 = SetC(GV("window", ref _ic52[135]), "SN3D", Lit(ref _sh[17], _ln[17], MODELS_44, Lit(ref _sh[16], _ln[16], el_14, pt_15, polyD_16, polyW_18, circD_19, ellD_20, runs_21, resample_34, inside_35, sdist_37, halfW_39, offset_41, pillowRings_42, pillowZ_43, clamp_12, SM_13, r2_11, rnd_22, subs_23, decD_26, pal_28, pleatSet_29, pleatDraw_30, longSet_32, longDraw_33)), ref _ic52[136]);
SetC(SN_45, "setup", Fn((V _arrowThis887, int _argc880, V c_886, V _a883, V _a884, V _a885, V[] _rest881) => {
MC[] _mc888 = _mc;
IC[] _ic891 = _ic;
try {
InvokeC(SN_45, "setup0", ref _mc888[74], c_886);
} catch (System.Exception _ex889) {
V e_890 = default;
e_890 = Caught(_ex889);
PushC(SetC(GV("window", ref _ic891[141]), "__SNERR", (GetC(GV("window", ref _ic891[139]), "__SNERR", ref _ic891[140]) is var _t893 && Truthy(_t893) ? _t893 : Arr()), ref _ic891[142]), ref _mc888[75], ((V)(JsStrBuf.Begin().S("setup ").V(GetC(c_886, "key", ref _ic891[137])).S(" ").V((e_890 is var _t892 && !Truthy(_t892) ? _t892 : GetC(e_890, "message", ref _ic891[138]))).End())));
InvokeC(GV("console", ref _ic891[145]), "error", ref _mc888[76], ((V)("SN3D setup")), GetC(c_886, "key", ref _ic891[143]), (e_890 is var _t894 && !Truthy(_t894) ? _t894 : GetC(e_890, "stack", ref _ic891[144])));
}
return default;
}, 1, "", true), ref _ic52[146]);
SetC(SN_45, "setup0", Fn((V _arrowThis902, int _argc895, V c_901, V _a898, V _a899, V _a900, V[] _rest896) => {
MC[] _mc926 = _mc;
IC[] _ic925 = _ic;
V I_903 = default;
V key_904 = default;
V art_905 = default;
V items_906 = default;
V headA_907 = default;
V H_908 = default;
V M_909 = default;
V sk_910 = default;
V par_911 = default;
V df_912 = default;
V dOf_913 = default;
V fOf_914 = default;
V sOf_915 = default;
V S_916 = default;
V B_917 = default;
{ V _t918 = c_901;
if (_t918.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t918));
{ V _t919 = Get(_t918, "I");
I_903 = _t919; }
{ V _t920 = Get(_t918, "key");
key_904 = _t920; }
{ V _t921 = Get(_t918, "art");
art_905 = _t921; }
{ V _t922 = Get(_t918, "items");
items_906 = _t922; }
{ V _t923 = Get(_t918, "headA");
headA_907 = _t923; }
{ V _t924 = Get(_t918, "H");
H_908 = _t924; } }
M_909 = GetK(MODELS_44, key_904);
if ((!(Truthy(M_909)) || !(Truthy(headA_907)))) {
return default;
}
sk_910 = GetC(headA_907, "q", ref _ic925[147]);
par_911 = GetC(GetC(sk_910, "e", ref _ic925[148]), "parentNode", ref _ic925[149]);
df_912 = (InvokeC(art_905, "querySelector", ref _mc926[77], ((V)("defs"))) is var _t927 && Truthy(_t927) ? _t927 : InvokeC(art_905, "insertBefore", ref _mc926[78], Call(el_14, V.Undef, ((V)("defs")), NewObj(0).V), GetC(art_905, "firstChild", ref _ic925[150])));
dOf_913 = Fn((V _arrowThis935, int _argc928, V q_934, V _a931, V _a932, V _a933, V[] _rest929) => {
MC[] _mc937 = _mc;
IC[] _ic936 = _ic;
return (InvokeC(GetC(q_934, "e", ref _ic936[151]), "getAttribute", ref _mc937[79], ((V)("d"))) is var _t938 && Truthy(_t938) ? _t938 : ((V)("")));
}, 1, "", true);
fOf_914 = Fn((V _arrowThis946, int _argc939, V q_945, V _a942, V _a943, V _a944, V[] _rest940) => {
MC[] _mc948 = _mc;
IC[] _ic947 = _ic;
return ((InvokeC(GetC(q_945, "e", ref _ic947[152]), "getAttribute", ref _mc948[80], ((V)("fill"))) is var _t951 && Truthy(_t951) ? _t951 : ((GetC(GetC(q_945, "e", ref _ic947[153]), "parentNode", ref _ic947[154]) is var _t949 && !Truthy(_t949) ? _t949 : GetC(GetC(GetC(q_945, "e", ref _ic947[155]), "parentNode", ref _ic947[156]), "getAttribute", ref _ic947[157])) is var _t950 && !Truthy(_t950) ? _t950 : InvokeC(GetC(GetC(q_945, "e", ref _ic947[158]), "parentNode", ref _ic947[159]), "getAttribute", ref _mc948[81], ((V)("fill"))))) is var _t952 && Truthy(_t952) ? _t952 : ((V)("")));
}, 1, "", true);
sOf_915 = Fn((V _arrowThis960, int _argc953, V q_959, V _a956, V _a957, V _a958, V[] _rest954) => {
MC[] _mc962 = _mc;
IC[] _ic961 = _ic;
return ((InvokeC(GetC(q_959, "e", ref _ic961[160]), "getAttribute", ref _mc962[82], ((V)("stroke"))) is var _t965 && Truthy(_t965) ? _t965 : ((GetC(GetC(q_959, "e", ref _ic961[161]), "parentNode", ref _ic961[162]) is var _t963 && !Truthy(_t963) ? _t963 : GetC(GetC(GetC(q_959, "e", ref _ic961[163]), "parentNode", ref _ic961[164]), "getAttribute", ref _ic961[165])) is var _t964 && !Truthy(_t964) ? _t964 : InvokeC(GetC(GetC(q_959, "e", ref _ic961[166]), "parentNode", ref _ic961[167]), "getAttribute", ref _mc962[83], ((V)("stroke"))))) is var _t966 && Truthy(_t966) ? _t966 : ((V)("")));
}, 1, "", true);
S_916 = Lit(ref _sh[28], _ln[28], I_903, key_904, art_905, items_906, headA_907, H_908, sk_910, par_911, df_912, GetC(I_903, "u", ref _ic925[168]), GetC(headA_907, "cx", ref _ic925[169]), GetC(headA_907, "cy", ref _ic925[170]), dOf_913, fOf_914, sOf_915, el_14, Fn((V _arrowThis974, int _argc967, V pred_973, V _a970, V _a971, V _a972, V[] _rest968) => {
MC[] _mc984 = _mc;
return InvokeC(items_906, "filter", ref _mc984[84], Fn((V _arrowThis982, int _argc975, V q_981, V _a978, V _a979, V _a980, V[] _rest976) => {
IC[] _ic983 = _ic;
if (((SEq(q_981, sk_910) || SEqS(GetC(q_981, "role", ref _ic983[171]), "xHide")) || !(Truthy(Call(pred_973, V.Undef, q_981))))) {
return (false ? V.True : V.False);
}
SetC(q_981, "role", ((V)("xHide")), ref _ic983[172]);
SetC(GetC(GetC(q_981, "e", ref _ic983[173]), "style", ref _ic983[174]), "display", ((V)("none")), ref _ic983[175]);
return (true ? V.True : V.False);
return default;
}, 1, "", true));
}, 1, "hide", true), Fn((V _arrowThis994, int _argc985, V a_991, V p_992, V before_993, V _a990, V[] _rest986) => {
IC[] _ic995 = _ic;
return Call(el_14, V.Undef, ((V)("path")), a_991, (p_992 is var _t996 && Truthy(_t996) ? _t996 : GetC(S_916, "LG", ref _ic995[176])), before_993);
}, 3, "path", true), Fn((V _arrowThis1005, int _argc997, V p_1003, V before_1004, V _a1001, V _a1002, V[] _rest998) => {
IC[] _ic1006 = _ic;
return Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, (p_1003 is var _t1007 && Truthy(_t1007) ? _t1007 : GetC(S_916, "LG", ref _ic1006[177])), before_1004);
}, 2, "g", true), Fn((V _arrowThis1016, int _argc1008, V q_1014, V n_1015, V _a1012, V _a1013, V[] _rest1009) => {
MC[] _mc1028 = _mc;
IC[] _ic1027 = _ic;
return Call(resample_34, V.Undef, InvokeC(InvokeC(H_908, "flat", ref _mc1028[85], GetC(q_1014, "segs", ref _ic1027[178]), ((V)(8D))), "filter", ref _mc1028[86], Fn((V _arrowThis1026, int _argc1017, V p_1023, V i_1024, V A_1025, V _a1022, V[] _rest1018) => {
return ((!(Truthy(i_1024)) || (Hypot((ToNum(GetI(p_1023, 0)) - ToNum(GetI(GetIdx(A_1025, (ToNum(i_1024) - 1D)), 0))), (ToNum(GetI(p_1023, 1)) - ToNum(GetI(GetIdx(A_1025, (ToNum(i_1024) - 1D)), 1)))) > 0.01)) ? V.True : V.False);
}, 3, "", true)), (n_1015 is var _t1029 && Truthy(_t1029) ? _t1029 : ((V)(64D))));
}, 2, "outline", true), Fn((V _arrowThis1039, int _argc1030, V id_1036, V st_1037, V o_1038, V _a1035, V[] _rest1031) => {
MC[] _mc1057 = _mc;
IC[] _ic1041 = _ic;
V g_1040 = default;
g_1040 = Call(el_14, V.Undef, ((V)("radialGradient")), Object_assign(Lit(ref _sh[18], _ln[18], Add(id_1036, GetC(I_903, "u", ref _ic1041[179])), ((V)("38%")), ((V)("30%")), ((V)("75%"))), (o_1038 is var _t1042 && Truthy(_t1042) ? _t1042 : NewObj(0).V)), df_912);
InvokeC(st_1037, "forEach", ref _mc1057[87], Fn((V _arrowThis1056, int _argc1043, V _a1045, V _a1046, V _a1047, V _a1048, V[] _rest1044) => {
V of_1051 = default;
V cl_1053 = default;
V op_1055 = default;
{ V _t1049 = ListOf(_a1045);
{ V _t1050 = GetIdx(_t1049, 0D);
of_1051 = _t1050; }
{ V _t1052 = GetIdx(_t1049, 1D);
cl_1053 = _t1052; }
{ V _t1054 = GetIdx(_t1049, 2D);
op_1055 = _t1054; }
}
return Call(el_14, V.Undef, ((V)("stop")), (!op_1055.IsNullish ? Lit(ref _sh[19], _ln[19], of_1051, cl_1053, op_1055) : Lit(ref _sh[20], _ln[20], of_1051, cl_1053)), g_1040);
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("url(#").V(id_1036).V(GetC(I_903, "u", ref _ic1041[180])).S(")").End()));
return default;
}, 3, "rgrad", true), Fn((V _arrowThis1067, int _argc1058, V id_1064, V st_1065, V o_1066, V _a1063, V[] _rest1059) => {
MC[] _mc1085 = _mc;
IC[] _ic1069 = _ic;
V g_1068 = default;
g_1068 = Call(el_14, V.Undef, ((V)("linearGradient")), Object_assign(Lit(ref _sh[21], _ln[21], Add(id_1064, GetC(I_903, "u", ref _ic1069[181])), ((V)(0D)), ((V)(0D)), ((V)(1D)), ((V)(0D))), (o_1066 is var _t1070 && Truthy(_t1070) ? _t1070 : NewObj(0).V)), df_912);
InvokeC(st_1065, "forEach", ref _mc1085[88], Fn((V _arrowThis1084, int _argc1071, V _a1073, V _a1074, V _a1075, V _a1076, V[] _rest1072) => {
V of_1079 = default;
V cl_1081 = default;
V op_1083 = default;
{ V _t1077 = ListOf(_a1073);
{ V _t1078 = GetIdx(_t1077, 0D);
of_1079 = _t1078; }
{ V _t1080 = GetIdx(_t1077, 1D);
cl_1081 = _t1080; }
{ V _t1082 = GetIdx(_t1077, 2D);
op_1083 = _t1082; }
}
return Call(el_14, V.Undef, ((V)("stop")), (!op_1083.IsNullish ? Lit(ref _sh[22], _ln[22], of_1079, cl_1081, op_1083) : Lit(ref _sh[23], _ln[23], of_1079, cl_1081)), g_1068);
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("url(#").V(id_1064).V(GetC(I_903, "u", ref _ic1069[182])).S(")").End()));
return default;
}, 3, "lgrad", true), Fn((V _arrowThis1093, int _argc1086, V id_1092, V _a1089, V _a1090, V _a1091, V[] _rest1087) => {
IC[] _ic1095 = _ic;
V cp_1094 = default;
cp_1094 = Call(el_14, V.Undef, ((V)("clipPath")), Lit(ref _sh[24], _ln[24], Add(id_1092, GetC(I_903, "u", ref _ic1095[183]))), df_912);
return Lit(ref _sh[26], _ln[26], Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[25], _ln[25], ((V)("M0 0"))), cp_1094), ((V)(JsStrBuf.Begin().S("url(#").V(id_1092).V(GetC(I_903, "u", ref _ic1095[184])).S(")").End())));
return default;
}, 1, "clip", true), Fn((V _arrowThis1104, int _argc1096, V q_1102, V k_1103, V _a1100, V _a1101, V[] _rest1097) => {
MC[] _mc1106 = _mc;
IC[] _ic1105 = _ic;
return (!(!(Truthy((GetC(GetC(q_1102, "e", ref _ic1105[185]), "closest", ref _ic1105[186]) is var _t1107 && !Truthy(_t1107) ? _t1107 : InvokeC(GetC(q_1102, "e", ref _ic1105[187]), "closest", ref _mc1106[89], ((V)((Truthy(k_1103) ? JsStrBuf.Begin().S("[data-k=\"").V(k_1103).S("\"]").End() : "[data-k]")))))))) ? V.True : V.False);
}, 2, "dk", true), Fn((V _arrowThis1116, int _argc1108, V pred_1114, V par_1115, V _a1112, V _a1113, V[] _rest1109) => {
MC[] _mc1139 = _mc;
return InvokeC(InvokeC(S_916, "hide", ref _mc1139[91], pred_1114), "map", ref _mc1139[92], Fn((V _arrowThis1124, int _argc1117, V q_1123, V _a1120, V _a1121, V _a1122, V[] _rest1118) => {
MC[] _mc1136 = _mc;
IC[] _ic1137 = _ic;
V a_1125 = default;
a_1125 = NewObj(0).V;
InvokeC(DA_24, "forEach", ref _mc1136[90], Fn((V _arrowThis1133, int _argc1126, V k_1132, V _a1129, V _a1130, V _a1131, V[] _rest1127) => {
IC[] _ic1135 = _ic;
V v_1134 = default;
v_1134 = Call(inh_25, V.Undef, GetC(q_1123, "e", ref _ic1135[188]), k_1132);
if (!v_1134.IsNullish) {
SetK(a_1125, k_1132, v_1134);
}
return default;
}, 1, "", true));
if (GetC(a_1125, "fill", ref _ic1137[189]).IsNullish) {
SetC(a_1125, "fill", ((V)("#000")), ref _ic1137[190]);
}
return Lit(ref _sh[27], _ln[27], Call(el_14, V.Undef, ((V)("path")), a_1125, (par_1115 is var _t1138 && Truthy(_t1138) ? _t1138 : GetC(S_916, "LG", ref _ic1137[191]))), Call(subs_23, V.Undef, GetC(q_1123, "segs", ref _ic1137[192]), ((V)(6D))), q_1123);
return default;
}, 1, "", true));
}, 2, "decals", true));
SetC(S_916, "gB", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, par_911, GetC(sk_910, "e", ref _ic925[193])), ref _ic925[194]);
SetC(S_916, "LG", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, par_911, GetC(GetC(sk_910, "e", ref _ic925[195]), "nextSibling", ref _ic925[196])), ref _ic925[197]);
B_917 = SetC(I_903, "bk", Object_assign(Lit(ref _sh[29], _ln[29], key_904, ((V)(1D)), GetC(c_901, "bodyG", ref _ic925[198]), ((V)("")), ((V)(30D)), ((V)(90D)), ((V)(30D)), Fn((V _arrowThis1146, int _argc1140, V _a1142, V _a1143, V _a1144, V _a1145, V[] _rest1141) => {
return ((V)(20D));
}, 0, "rT", true), S_916, M_909), (InvokeC(M_909, "setup", ref _mc926[93], S_916) is var _t1147 && Truthy(_t1147) ? _t1147 : NewObj(0).V)), ref _ic925[199]);
if (Truthy(GetC(B_917, "zE", ref _ic925[200]))) {
SetC(I_903, "zE", GetC(B_917, "zE", ref _ic925[201]), ref _ic925[202]);
}
return default;
}, 1, "", true), ref _ic52[203]);
SetC(SN_45, "draw", Fn((V _arrowThis1155, int _argc1148, V c_1154, V _a1151, V _a1152, V _a1153, V[] _rest1149) => {
MC[] _mc1156 = _mc;
IC[] _ic1159 = _ic;
try {
InvokeC(SN_45, "draw0", ref _mc1156[94], c_1154);
} catch (System.Exception _ex1157) {
V e_1158 = default;
e_1158 = Caught(_ex1157);
if (!(Truthy(GetC(SN_45, "err", ref _ic1159[204])))) {
SetC(SN_45, "err", ((V)(1D)), ref _ic1159[205]);
PushC(SetC(GV("window", ref _ic1159[214]), "__SNERR", (GetC(GV("window", ref _ic1159[212]), "__SNERR", ref _ic1159[213]) is var _t1162 && Truthy(_t1162) ? _t1162 : Arr()), ref _ic1159[215]), ref _mc1156[95], ((V)(JsStrBuf.Begin().S("draw ").V((GetC(GetC(c_1154, "I", ref _ic1159[206]), "bk", ref _ic1159[207]) is var _t1160 && !Truthy(_t1160) ? _t1160 : GetC(GetC(GetC(c_1154, "I", ref _ic1159[208]), "bk", ref _ic1159[209]), "kind", ref _ic1159[210]))).S(" ").V((e_1158 is var _t1161 && !Truthy(_t1161) ? _t1161 : GetC(e_1158, "message", ref _ic1159[211]))).End())));
InvokeC(GV("console", ref _ic1159[222]), "error", ref _mc1156[96], ((V)("SN3D draw")), (GetC(GetC(c_1154, "I", ref _ic1159[216]), "bk", ref _ic1159[217]) is var _t1163 && !Truthy(_t1163) ? _t1163 : GetC(GetC(GetC(c_1154, "I", ref _ic1159[218]), "bk", ref _ic1159[219]), "kind", ref _ic1159[220])), (e_1158 is var _t1164 && !Truthy(_t1164) ? _t1164 : GetC(e_1158, "stack", ref _ic1159[221])));
}
}
return default;
}, 1, "", true), ref _ic52[223]);
SetC(SN_45, "draw0", Fn((V _arrowThis1172, int _argc1165, V c_1171, V _a1168, V _a1169, V _a1170, V[] _rest1166) => {
MC[] _mc1246 = _mc;
IC[] _ic1200 = _ic;
V I_1173 = default;
V P_1174 = default;
V now_1175 = default;
V sph_1176 = default;
V sphZ_1177 = default;
V glob_1178 = default;
V H_1179 = default;
V HY_1180 = default;
V B_1181 = default;
V M_1182 = default;
V dt_1183 = default;
double ts_1184 = 0;
double tg_1185 = 0;
double ly_1186 = 0;
V Q_1187 = default;
Tup g0_1188 = default;
Tup g1_1189 = default;
V D_1190 = default;
{ V _t1191 = c_1171;
if (_t1191.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1191));
{ V _t1192 = Get(_t1191, "I");
I_1173 = _t1192; }
{ V _t1193 = Get(_t1191, "P");
P_1174 = _t1193; }
{ V _t1194 = Get(_t1191, "now");
now_1175 = _t1194; }
{ V _t1195 = Get(_t1191, "sph");
sph_1176 = _t1195; }
{ V _t1196 = Get(_t1191, "sphZ");
sphZ_1177 = _t1196; }
{ V _t1197 = Get(_t1191, "glob");
glob_1178 = _t1197; }
{ V _t1198 = Get(_t1191, "H");
H_1179 = _t1198; }
{ V _t1199 = Get(_t1191, "HY");
HY_1180 = _t1199; } }
B_1181 = GetC(I_1173, "bk", ref _ic1200[224]);
M_1182 = (B_1181 is var _t1201 && !Truthy(_t1201) ? _t1201 : GetC(B_1181, "M", ref _ic1200[225]));
if (!(Truthy(M_1182))) {
return default;
}
dt_1183 = (GetC(c_1171, "dtS", ref _ic1200[226]) is var _t1202 && Truthy(_t1202) ? _t1202 : ((V)(0.016)));
ts_1184 = (ToNum(now_1175) / 1000D);
tg_1185 = ((((ToNum(GetC(P_1174, "x", ref _ic1200[227])) * 1.4) + (ToNum(GetC(P_1174, "tilt", ref _ic1200[228])) * 0.5)) + (ToNum(GetC(P_1174, "lean", ref _ic1200[229])) * 1.5)) + (ToNum(GetC(P_1174, "turn", ref _ic1200[230])) * 12D));
ly_1186 = (ToNum(GetC(P_1174, "lift", ref _ic1200[231])) - (ToNum(GetC(c_1171, "sq", ref _ic1200[232])) * 8D));
Q_1187 = (GetC(B_1181, "__q", ref _ic1200[233]) is var _t1203 && Truthy(_t1203) ? _t1203 : SetC(B_1181, "__q", Lit(ref _sh[30], _ln[30], ((V)(tg_1185)), ((V)(0D)), ((V)(ly_1186)), ((V)(0D))), ref _ic1200[234]));
OpSetC(Q_1187, "v", 0, ((V)(((((tg_1185 - ToNum(GetC(Q_1187, "p", ref _ic1200[235]))) * 120D) - (ToNum(GetC(Q_1187, "v", ref _ic1200[236])) * 7D)) * ToNum(dt_1183)))), ref _ic1200[237]);
OpSetC(Q_1187, "p", 0, ((V)((ToNum(GetC(Q_1187, "v", ref _ic1200[238])) * ToNum(dt_1183)))), ref _ic1200[239]);
OpSetC(Q_1187, "lv", 0, ((V)(((((ly_1186 - ToNum(GetC(Q_1187, "l", ref _ic1200[240]))) * 140D) - (ToNum(GetC(Q_1187, "lv", ref _ic1200[241])) * 7.5)) * ToNum(dt_1183)))), ref _ic1200[242]);
OpSetC(Q_1187, "l", 0, ((V)((ToNum(GetC(Q_1187, "lv", ref _ic1200[243])) * ToNum(dt_1183)))), ref _ic1200[244]);
g0_1188 = CallT(glob_1178, V.Undef, ((V)(40D)), HY_1180);
g1_1189 = CallT(glob_1178, V.Undef, ((V)(60D)), HY_1180);
D_1190 = Object_assign(NewObj(0).V, c_1171, Lit(ref _sh[31], _ln[31], B_1181, ((V)(ts_1184)), sph_1176, sphZ_1177, ((V)((Hypot((ToNum(g1_1189.Get(0)) - ToNum(g0_1188.Get(0))), (ToNum(g1_1189.Get(1)) - ToNum(g0_1188.Get(1)))) / 20D))), ((V)(H408((ToNum(GetC(Q_1187, "p", ref _ic1200[245])) - tg_1185), (-12D), 12D))), ((V)(H408((ToNum(GetC(Q_1187, "l", ref _ic1200[246])) - ly_1186), (-6D), 6D))), ((V)((ToNum(GetC(c_1171, "cyh", ref _ic1200[247])) * ToNum(GetC(c_1171, "cp", ref _ic1200[248]))))), Fn((V _arrowThis1211, int _argc1204, V k_1210, V _a1207, V _a1208, V _a1209, V[] _rest1205) => {
double v_1212 = 0;
v_1212 = ToNum(GetK(P_1174, k_1210));
return ((V)(((v_1212 == v_1212) ? v_1212 : 0D)));
return default;
}, 1, "bv", true), Fn((V _arrowThis1220, int _argc1213, V pts_1219, V _a1216, V _a1217, V _a1218, V[] _rest1214) => {
MC[] _mc1221 = _mc;
return Call(polyD_16, V.Undef, InvokeC(H_1179, "hull", ref _mc1221[97], pts_1219));
}, 1, "hull", true), Fn((V _arrowThis1231, int _argc1222, V e_1228, V a_1229, V v_1230, V _a1227, V[] _rest1223) => {
MC[] _mc1232 = _mc;
return InvokeC(e_1228, "setAttribute", ref _mc1232[98], a_1229, v_1230);
}, 3, "set", true), Fn((V _arrowThis1245, int _argc1233, V x_1239, V y_1240, V z_1241, V nx_1242, V[] _rest1234) => {
V ny_1243 = default;
V nz_1244 = default;
ny_1243 = (_argc1233 > 4 ? _rest1234[0] : V.Undef);
nz_1244 = (_argc1233 > 5 ? _rest1234[1] : V.Undef);
return ((V)((ToNum(Call(sphZ_1177, V.Undef, Add(x_1239, nx_1242), Add(y_1240, ny_1243), Add(z_1241, nz_1244))) - ToNum(Call(sphZ_1177, V.Undef, x_1239, y_1240, z_1241)))));
}, 6, "facing", true)));
InvokeC(M_1182, "draw", ref _mc1246[99], B_1181, D_1190);
return default;
}, 1, "", true), ref _ic52[249]);
SetC(SN_45, "order", Fn((V _arrowThis1256, int _argc1247, V g_1253, V list_1254, V key_1255, V _a1252, V[] _rest1248) => {
MC[] _mc1267 = _mc;
IC[] _ic1268 = _ic;
V k_1257 = default;
k_1257 = InvokeC(InvokeC(list_1254, "map", ref _mc1267[100], Fn((V _arrowThis1265, int _argc1258, V o_1264, V _a1261, V _a1262, V _a1263, V[] _rest1259) => {
IC[] _ic1266 = _ic;
return GetC(o_1264, "id", ref _ic1266[250]);
}, 1, "", true)), "join", ref _mc1267[101], ((V)(",")));
if (SEq(GetC(g_1253, "__ok", ref _ic1268[251]), k_1257)) {
return default;
}
SetC(g_1253, "__ok", k_1257, ref _ic1268[252]);
InvokeC(list_1254, "forEach", ref _mc1267[103], Fn((V _arrowThis1276, int _argc1269, V o_1275, V _a1272, V _a1273, V _a1274, V[] _rest1270) => {
MC[] _mc1278 = _mc;
IC[] _ic1277 = _ic;
return InvokeC(g_1253, "appendChild", ref _mc1278[102], GetC(o_1275, "e", ref _ic1277[253]));
}, 1, "", true));
return default;
}, 3, "", true), ref _ic52[254]);
sphereHull_46 = Fn((V _arrowThis1289, int _argc1279, V D_1285, V c_1286, V r_1287, V n_1288, V[] _rest1280) => {
MC[] _mc1297 = _mc;
V o_1290 = default;
o_1290 = Arr();
n_1288 = (n_1288 is var _t1291 && Truthy(_t1291) ? _t1291 : ((V)(8D)));
{
double i_1292 = 0;
i_1292 = 0D;
while (true) {
if (!(Le(((V)(i_1292)), n_1288))) break;
double th_1294 = 0;
double cr_1295 = 0;
V y_1296 = default;
th_1294 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_1292) / ToNum(n_1288)));
cr_1295 = FdLibm.Cos(th_1294);
y_1296 = Add(GetI(c_1286, 1), ((V)((ToNum(r_1287) * FdLibm.Sin(th_1294)))));
if ((cr_1295 < 0.01)) {
PushC(o_1290, ref _mc1297[105], InvokeC(D_1285, "P3", ref _mc1297[104], GetI(c_1286, 0), y_1296, GetI(c_1286, 2)));
goto _cont1293;
}
{
double k_1298 = 0;
k_1298 = 0D;
while (true) {
if (!((k_1298 < (2D * ToNum(n_1288))))) break;
double f_1300 = 0;
f_1300 = ((k_1298 / (2D * ToNum(n_1288))) * TAU_9);
PushC(o_1290, ref _mc1297[107], InvokeC(D_1285, "P3", ref _mc1297[106], Add(GetI(c_1286, 0), ((V)(((ToNum(r_1287) * cr_1295) * FdLibm.Sin(f_1300))))), y_1296, Add(GetI(c_1286, 2), ((V)(((ToNum(r_1287) * cr_1295) * FdLibm.Cos(f_1300)))))));
k_1298++;
}
}
_cont1293: ;
i_1292++;
}
}
return o_1290;
return default;
}, 4, "", true);
SetC(GetC(SN_45, "h", ref _ic52[255]), "sphereHull", sphereHull_46, ref _ic52[256]);
tubeD_47 = Fn((V _arrowThis1310, int _argc1301, V D_1307, V C_1308, V R_1309, V _a1306, V[] _rest1302) => {
MC[] _mc1322 = _mc;
IC[] _ic1325 = _ic;
JsStrBuf d_1311 = null;
V SP_1312 = default;
d_1311 = JsStrBuf.Local("");
SP_1312 = InvokeC(C_1308, "map", ref _mc1322[108], Fn((V _arrowThis1321, int _argc1313, V c_1319, V i_1320, V _a1317, V _a1318, V[] _rest1314) => {
return Call(sphereHull_46, V.Undef, D_1307, c_1319, GetK(R_1309, i_1320), ((V)(5D)));
}, 2, "", true));
{
double i_1323 = 0;
i_1323 = 0D;
while (true) {
if (!((i_1323 < (ToNum(GetLen(C_1308)) - 1D)))) break;
d_1311.V(Call(polyW_18, V.Undef, InvokeC(GetC(D_1307, "H", ref _ic1325[257]), "hull", ref _mc1322[110], InvokeC(GetIdx(SP_1312, i_1323), "concat", ref _mc1322[109], GetIdx(SP_1312, (i_1323 + 1D))))));
i_1323++;
}
}
return ((V)(d_1311.Str));
return default;
}, 3, "", true);
SetC(GetC(SN_45, "h", ref _ic52[258]), "tubeD", tubeD_47, ref _ic52[259]);
pillowHull_48 = Fn((V _arrowThis1337, int _argc1326, V D_1332, V rings_1333, V z0_1334, V sg_1335, V[] _rest1327) => {
MC[] _mc1339 = _mc;
V o_1338 = default;
V extra_1336 = default;
extra_1336 = (_argc1326 > 4 ? _rest1327[0] : V.Undef);
o_1338 = (Truthy(extra_1336) ? InvokeC(extra_1336, "slice", ref _mc1339[111]) : Arr());
InvokeC(rings_1333, "forEach", ref _mc1339[115], Fn((V _arrowThis1347, int _argc1340, V R_1346, V _a1343, V _a1344, V _a1345, V[] _rest1341) => {
MC[] _mc1359 = _mc;
IC[] _ic1358 = _ic;
return InvokeC(GetC(R_1346, "Q", ref _ic1358[261]), "forEach", ref _mc1359[114], Fn((V _arrowThis1355, int _argc1348, V p_1354, V _a1351, V _a1352, V _a1353, V[] _rest1349) => {
MC[] _mc1357 = _mc;
IC[] _ic1356 = _ic;
return PushC(o_1338, ref _mc1357[113], InvokeC(D_1332, "P3", ref _mc1357[112], GetI(p_1354, 0), GetI(p_1354, 1), Add(z0_1334, ((V)((ToNum(sg_1335) * ToNum(GetC(R_1346, "z", ref _ic1356[260]))))))));
}, 1, "", true));
}, 1, "", true));
return o_1338;
return default;
}, 5, "", true);
SetC(GetC(SN_45, "h", ref _ic52[262]), "pillowHull", pillowHull_48, ref _ic52[263]);
SetC(GetC(SN_45, "h", ref _ic52[264]), "frontArc", Fn((V _arrowThis1370, int _argc1360, V D_1366, V r_1367, V y_1368, V n_1369, V[] _rest1361) => {
MC[] _mc1377 = _mc;
V v_1371 = default;
V i0_1372 = default;
V o_1373 = default;
v_1371 = Arr();
{
double k_1374 = 0;
k_1374 = 0D;
while (true) {
if (!(Lt(((V)(k_1374)), n_1369))) break;
double f_1376 = 0;
f_1376 = ((k_1374 / ToNum(n_1369)) * TAU_9);
PushC(v_1371, ref _mc1377[116], (GtN(Invoke(D_1366, "facing", ((V)((50D + (ToNum(r_1367) * FdLibm.Sin(f_1376))))), y_1368, ((V)((ToNum(r_1367) * FdLibm.Cos(f_1376)))), ((V)(FdLibm.Sin(f_1376))), ((V)(0D)), ((V)(FdLibm.Cos(f_1376)))), (-0.002)) ? V.True : V.False));
k_1374++;
}
}
i0_1372 = InvokeC(v_1371, "findIndex", ref _mc1377[117], Fn((V _arrowThis1386, int _argc1378, V o_1384, V k_1385, V _a1382, V _a1383, V[] _rest1379) => {
return (o_1384 is var _t1387 && !Truthy(_t1387) ? _t1387 : (!(Truthy(GetIdx(v_1371, (ToNum(Add(((V)((ToNum(k_1385) - 1D))), n_1369)) % ToNum(n_1369))))) ? V.True : V.False));
}, 2, "", true));
if (LtN(i0_1372, 0D)) {
i0_1372 = ((V)(0D));
}
o_1373 = Arr();
{
double j_1388 = 0;
j_1388 = 0D;
while (true) {
if (!(Le(((V)(j_1388)), n_1369))) break;
double k_1390 = 0;
k_1390 = (ToNum(Add(i0_1372, ((V)(j_1388)))) % ToNum(n_1369));
if (!(Truthy(GetIdx(v_1371, k_1390)))) {
break;
}
PushC(o_1373, ref _mc1377[118], ((V)(((ToNum(Add(i0_1372, ((V)(j_1388)))) / ToNum(n_1369)) * TAU_9))));
j_1388++;
}
}
return o_1373;
return default;
}, 4, "", true), ref _ic52[265]);
SetC(MODELS_44, "corny", NewObj(2).Put("setup", Fn((V _self1391, int _argc1392, V S_1398, V _a1395, V _a1396, V _a1397, V[] _rest1393) => {
MC[] _mc1419 = _mc;
IC[] _ic1439 = _ic;
V sk_1399 = default;
V O_1400 = default;
V rT_1401 = default;
double EL_1402 = 0;
V red_1403 = default;
V RF_1404 = default;
V pk_1405 = default;
V PF_1406 = default;
V popF_1407 = default;
V sh_1408 = default;
V st_1409 = default;
V bed_1410 = default;
V cl_1411 = default;
V KG_1412 = default;
V rim_1413 = default;
V rimL_1414 = default;
V K_1415 = default;
V add_1416 = default;
if (_self1391.IsNullish) _self1391 = GlobalV;
{ V _t1417 = S_1398;
if (_t1417.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1417));
{ V _t1418 = Get(_t1417, "sk");
sk_1399 = _t1418; } }
O_1400 = InvokeC(S_1398, "outline", ref _mc1419[119], sk_1399, ((V)(64D)));
rT_1401 = Fn((V _arrowThis1427, int _argc1420, V y_1426, V _a1423, V _a1424, V _a1425, V[] _rest1421) => {
return Call(halfW_39, V.Undef, O_1400, Call(clamp_12, V.Undef, y_1426, ((V)(41.2)), ((V)(86.8))));
}, 1, "", true);
EL_1402 = 0.11;
red_1403 = GetC((InvokeC(GetC(S_1398, "items", ref _ic1439[267]), "find", ref _mc1419[122], Fn((V _arrowThis1435, int _argc1428, V q_1434, V _a1431, V _a1432, V _a1433, V[] _rest1429) => {
MC[] _mc1437 = _mc;
IC[] _ic1436 = _ic;
return (GetC(q_1434, "inBody", ref _ic1436[266]) is var _t1438 && !Truthy(_t1438) ? _t1438 : InvokeC(NewRegExp(RX0, "^M15\\.00 41", ""), "test", ref _mc1437[121], InvokeC(S_1398, "d", ref _mc1437[120], q_1434)));
}, 1, "", true)) is var _t1440 && Truthy(_t1440) ? _t1440 : NewObj(0).V), "e", ref _ic1439[268]);
RF_1404 = (Truthy(red_1403) ? InvokeC(red_1403, "getAttribute", ref _mc1419[123], ((V)("fill"))) : ((V)("#f0464e")));
pk_1405 = InvokeC(S_1398, "hide", ref _mc1419[126], Fn((V _arrowThis1448, int _argc1441, V q_1447, V _a1444, V _a1445, V _a1446, V[] _rest1442) => {
MC[] _mc1452 = _mc;
IC[] _ic1449 = _ic;
return (((GetC(q_1447, "inBody", ref _ic1449[269]) is var _t1450 && !Truthy(_t1450) ? _t1450 : GetC(GetC(q_1447, "e", ref _ic1449[270]), "parentNode", ref _ic1449[271])) is var _t1451 && !Truthy(_t1451) ? _t1451 : GetC(GetC(GetC(q_1447, "e", ref _ic1449[272]), "parentNode", ref _ic1449[273]), "getAttribute", ref _ic1449[274])) is var _t1454 && !Truthy(_t1454) ? _t1454 : InvokeC(NewRegExp(RX1, "translate", ""), "test", ref _mc1452[125], (InvokeC(GetC(GetC(q_1447, "e", ref _ic1449[275]), "parentNode", ref _ic1449[276]), "getAttribute", ref _mc1452[124], ((V)("transform"))) is var _t1453 && Truthy(_t1453) ? _t1453 : ((V)("")))));
}, 1, "", true));
PF_1406 = GetC((InvokeC(pk_1405, "find", ref _mc1419[129], Fn((V _arrowThis1462, int _argc1455, V q_1461, V _a1458, V _a1459, V _a1460, V[] _rest1456) => {
MC[] _mc1463 = _mc;
return InvokeC(NewRegExp(RX2, "^url", ""), "test", ref _mc1463[128], InvokeC(S_1398, "f", ref _mc1463[127], q_1461));
}, 1, "", true)) is var _t1464 && Truthy(_t1464) ? _t1464 : NewObj(0).V), "e", ref _ic1439[277]);
popF_1407 = (Truthy(PF_1406) ? InvokeC(PF_1406, "getAttribute", ref _mc1419[130], ((V)("fill"))) : ((V)("#fff2c8")));
InvokeC(S_1398, "hide", ref _mc1419[133], Fn((V _arrowThis1472, int _argc1465, V q_1471, V _a1468, V _a1469, V _a1470, V[] _rest1466) => {
MC[] _mc1474 = _mc;
IC[] _ic1473 = _ic;
return (GetC(q_1471, "inBody", ref _ic1473[278]) is var _t1475 && !Truthy(_t1475) ? _t1475 : InvokeC(NewRegExp(RX3, "^(M15\\.00 41|M33\\.90 41|M57\\.00 41|M75\\.90 41|M13\\.5 39\\.5|M15 40\\.6)", ""), "test", ref _mc1474[132], InvokeC(S_1398, "d", ref _mc1474[131], q_1471)));
}, 1, "", true));
sh_1408 = InvokeC(S_1398, "path", ref _mc1419[135], Lit(ref _sh[32], _ln[32], InvokeC(S_1398, "lgrad", ref _mc1419[134], ((V)("cnsh")), Arr(Arr(((V)(0D)), ((V)("#7a2a22")), ((V)(0.34))), Arr(((V)(0.14)), ((V)("#7a2a22")), ((V)(0.08))), Arr(((V)(0.3)), ((V)("#ffffff")), ((V)(0.32))), Arr(((V)(0.46)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.76)), ((V)("#5a1a14")), ((V)(0.05))), Arr(((V)(1D)), ((V)("#5a1a14")), ((V)(0.4)))))));
st_1409 = InvokeC(S_1398, "path", ref _mc1419[136], Lit(ref _sh[33], _ln[33], RF_1404));
bed_1410 = InvokeC(S_1398, "path", ref _mc1419[138], Lit(ref _sh[35], _ln[35], InvokeC(S_1398, "rgrad", ref _mc1419[137], ((V)("cnbd")), Arr(Arr(((V)(0D)), ((V)("#fff3c4"))), Arr(((V)(0.7)), ((V)("#f4d27a"))), Arr(((V)(1D)), ((V)("#d9a848")))), Lit(ref _sh[34], _ln[34], ((V)("50%")), ((V)("40%")), ((V)("60%"))))));
cl_1411 = InvokeC(S_1398, "clip", ref _mc1419[139], ((V)("cnc")));
KG_1412 = InvokeC(S_1398, "g", ref _mc1419[140]);
InvokeC(KG_1412, "setAttribute", ref _mc1419[141], ((V)("clip-path")), GetC(cl_1411, "url", ref _ic1439[279]));
rim_1413 = InvokeC(S_1398, "path", ref _mc1419[142], Lit(ref _sh[36], _ln[36], RF_1404));
rimL_1414 = InvokeC(S_1398, "path", ref _mc1419[143], Lit(ref _sh[37], _ln[37], ((V)("none")), ((V)("#ffd0d0")), ((V)(0.9)), ((V)(0.8)), ((V)("round"))));
K_1415 = Arr();
add_1416 = Fn((V _arrowThis1487, int _argc1476, V rho_1482, V n_1483, V y_1484, V s_1485, V[] _rest1477) => {
MC[] _mc1502 = _mc;
V ph_1486 = default;
ph_1486 = (_argc1476 > 4 ? _rest1477[0] : V.Undef);
{
double i_1488 = 0;
i_1488 = 0D;
while (true) {
if (!(Lt(((V)(i_1488)), n_1483))) break;
V a_1490 = default;
V id_1491 = default;
a_1490 = Add(ph_1486, ((V)(((i_1488 / ToNum(n_1483)) * TAU_9))));
id_1491 = GetLen(K_1415);
PushC(K_1415, ref _mc1502[145], Lit(ref _sh[38], _ln[38], id_1491, ((V)((50D + (ToNum(rho_1482) * FdLibm.Sin(ToNum(a_1490)))))), ((V)((ToNum(rho_1482) * FdLibm.Cos(ToNum(a_1490))))), Add(y_1484, ((V)(((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(id_1491) * 2.3) + 1D))))) - 0.5) * 2.8)))), ((V)((ToNum(s_1485) * (0.9 + (ToNum(Call(rnd_22, V.Undef, id_1491)) * 0.25))))), ((V)((6D + (ToNum(Call(rnd_22, V.Undef, Add(id_1491, ((V)(9D))))) * 10D)))), InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D))), "map", ref _mc1502[144], FnTup((V _arrowThis1499, int _argc1492, V j_1498, V _a1495, V _a1496, V _a1497, V[] _rest1493) => {
double aa_1500 = 0;
double dd_1501 = 0;
aa_1500 = ((ToNum(j_1498) * 1.257) + (ToNum(Call(rnd_22, V.Undef, Add(((V)((ToNum(id_1491) * 7D))), j_1498))) * 0.6));
dd_1501 = (1.7 + (ToNum(Call(rnd_22, V.Undef, Add(((V)((ToNum(id_1491) * 5D))), j_1498))) * 0.9));
return new Tup(((V)((FdLibm.Cos(aa_1500) * dd_1501))), ((V)((FdLibm.Sin(aa_1500) * dd_1501))), ((V)((2.5 + (ToNum(Call(rnd_22, V.Undef, Add(((V)((ToNum(id_1491) * 3D))), j_1498))) * 1D)))));
return default;
}, 1, "", true))));
i_1488++;
}
}
return default;
}, 5, "", true);
InvokeC(Arr(Arr(((V)(0D)), ((V)(1D)), ((V)(12.5)), ((V)(1.8)), ((V)(0D))), Arr(((V)(6.5)), ((V)(5D)), ((V)(16.5)), ((V)(1.75)), ((V)(0.4))), Arr(((V)(13D)), ((V)(9D)), ((V)(21D)), ((V)(1.75)), ((V)(0.1))), Arr(((V)(19.5)), ((V)(12D)), ((V)(25.5)), ((V)(1.7)), ((V)(0.35))), Arr(((V)(25.5)), ((V)(15D)), ((V)(30D)), ((V)(1.7)), ((V)(0.05))), Arr(((V)(30.5)), ((V)(18D)), ((V)(34.2)), ((V)(1.65)), ((V)(0.25))), Arr(((V)(34.5)), ((V)(21D)), ((V)(38D)), ((V)(1.6)), ((V)(0.15))), Arr(((V)(36.8)), ((V)(12D)), ((V)(38.8)), ((V)(1.5)), ((V)(0.3)))), "forEach", ref _mc1419[146], Fn((V _arrowThis1510, int _argc1503, V a_1509, V _a1506, V _a1507, V _a1508, V[] _rest1504) => {
return CallSpread1(add_1416, V.Undef, a_1509);
}, 1, "", true));
InvokeC(K_1415, "forEach", ref _mc1419[147], Fn((V _arrowThis1518, int _argc1511, V k_1517, V _a1514, V _a1515, V _a1516, V[] _rest1512) => {
IC[] _ic1519 = _ic;
SetC(k_1517, "g", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, KG_1412), ref _ic1519[280]);
SetC(k_1517, "e", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[39], _ln[39], popF_1407), GetC(k_1517, "g", ref _ic1519[281])), ref _ic1519[282]);
SetC(k_1517, "dot", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[40], _ln[40], ((V)("#d89a3a")), ((V)(0.8))), GetC(k_1517, "g", ref _ic1519[283])), ref _ic1519[284]);
SetC(k_1517, "id", ((V)(JsStrBuf.Begin().S("k").V(GetC(k_1517, "id", ref _ic1519[285])).End())), ref _ic1519[286]);
return default;
}, 1, "", true));
return Lit(ref _sh[41], _ln[41], O_1400, rT_1401, ((V)(EL_1402)), K_1415, KG_1412, cl_1411, sh_1408, st_1409, bed_1410, rim_1413, rimL_1414, ((V)(35D)), ((V)(44D)), ((V)(86D)), Fn((V _arrowThis1528, int _argc1520, V dx_1526, V dy_1527, V _a1524, V _a1525, V[] _rest1521) => {
IC[] _ic1530 = _ic;
V r_1529 = default;
r_1529 = Call(rT_1401, V.Undef, Add(GetC(S_1398, "HY", ref _ic1530[287]), dy_1527));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_1529) * ToNum(r_1529)) - (ToNum(dx_1526) * ToNum(dx_1526))))) + 0.3)));
return default;
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self1531, int _argc1532, V B_1538, V D_1539, V _a1536, V _a1537, V[] _rest1533) => {
MC[] _mc1561 = _mc;
IC[] _ic1560 = _ic;
V P3_1540 = default;
V Z3_1541 = default;
V set_1542 = default;
V EL_1543 = default;
V rT_1544 = default;
V pop_1545 = default;
V fz_1546 = default;
V PE_1547 = default;
V hp_1548 = default;
V vis_1549 = default;
JsStrBuf sd_1550 = null;
V ring_1551 = default;
V FR_1552 = default;
V FRb_1553 = default;
V FRl_1554 = default;
V L_1555 = default;
if (_self1531.IsNullish) _self1531 = GlobalV;
{ V _t1556 = D_1539;
if (_t1556.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1556));
{ V _t1557 = Get(_t1556, "P3");
P3_1540 = _t1557; }
{ V _t1558 = Get(_t1556, "Z3");
Z3_1541 = _t1558; }
{ V _t1559 = Get(_t1556, "set");
set_1542 = _t1559; } }
EL_1543 = GetC(B_1538, "EL", ref _ic1560[288]);
rT_1544 = GetC(B_1538, "rT", ref _ic1560[289]);
pop_1545 = Call(clamp_12, V.Undef, InvokeC(D_1539, "bv", ref _mc1561[149], ((V)("pop"))), ((V)(0D)), ((V)(1.6)));
fz_1546 = Call(clamp_12, V.Undef, InvokeC(D_1539, "bv", ref _mc1561[151], ((V)("cfz"))), ((V)(0D)), ((V)(1D)));
PE_1547 = FnTup((V _arrowThis1571, int _argc1562, V x_1568, V y_1569, V z_1570, V _a1567, V[] _rest1563) => {
Tup p_1572 = default;
p_1572 = CallT(P3_1540, V.Undef, x_1568, y_1569, z_1570);
return new Tup(p_1572.Get(0), Add(p_1572.Get(1), ((V)((ToNum(EL_1543) * ToNum(Call(Z3_1541, V.Undef, x_1568, y_1569, z_1570)))))));
return default;
}, 3, "", true);
hp_1548 = Arr();
{
double i_1573 = 0;
i_1573 = 0D;
while (true) {
if (!((i_1573 <= 14D))) break;
double y_1575 = 0;
V r_1576 = default;
y_1575 = (41.5 + ((45.5 * i_1573) / 14D));
r_1576 = Call(rT_1544, V.Undef, ((V)(y_1575)));
{
double k_1577 = 0;
k_1577 = 0D;
while (true) {
if (!((k_1577 < 24D))) break;
double f_1579 = 0;
f_1579 = ((k_1577 / 24D) * TAU_9);
PushC(hp_1548, ref _mc1561[152], Call(PE_1547, V.Undef, ((V)((50D + (ToNum(r_1576) * FdLibm.Sin(f_1579))))), ((V)(y_1575)), ((V)((ToNum(r_1576) * FdLibm.Cos(f_1579))))));
k_1577++;
}
}
i_1573++;
}
}
{
double k_1580 = 0;
k_1580 = 0D;
while (true) {
if (!((k_1580 < 32D))) break;
double f_1582 = 0;
f_1582 = ((k_1580 / 32D) * TAU_9);
PushC(hp_1548, ref _mc1561[153], Call(PE_1547, V.Undef, ((V)((50D + (35.6 * FdLibm.Sin(f_1582))))), ((V)(39.8)), ((V)((35.6 * FdLibm.Cos(f_1582))))));
k_1580++;
}
}
SetC(B_1538, "d", InvokeC(D_1539, "hull", ref _mc1561[154], hp_1548), ref _ic1560[290]);
Call(set_1542, V.Undef, GetC(B_1538, "sh", ref _ic1560[291]), ((V)("d")), GetC(B_1538, "d", ref _ic1560[292]));
vis_1549 = Fn((V _arrowThis1591, int _argc1583, V f_1589, V y_1590, V _a1587, V _a1588, V[] _rest1584) => {
V r_1592 = default;
r_1592 = Call(rT_1544, V.Undef, y_1590);
return (GtN(Invoke(D_1539, "facing", ((V)((50D + (ToNum(r_1592) * FdLibm.Sin(ToNum(f_1589)))))), y_1590, ((V)((ToNum(r_1592) * FdLibm.Cos(ToNum(f_1589))))), ((V)(FdLibm.Sin(ToNum(f_1589)))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(f_1589))))), 0.004) ? V.True : V.False);
return default;
}, 2, "", true);
sd_1550 = JsStrBuf.Local("");
{
double s_1593 = 0;
s_1593 = 0D;
while (true) {
if (!((s_1593 < 8D))) break;
double fc_1595 = 0;
double fa_1596 = 0;
double fb_1597 = 0;
V F_1598 = default;
V Q_1599 = default;
V ys_1600 = default;
fc_1595 = (((s_1593 + 0.5) * TAU_9) / 8D);
fa_1596 = (fc_1595 - (TAU_9 / 32D));
fb_1597 = (fc_1595 + (TAU_9 / 32D));
F_1598 = Arr();
{
double j_1601 = 0;
j_1601 = 0D;
while (true) {
if (!((j_1601 <= 12D))) break;
double f_1603 = 0;
f_1603 = (fa_1596 + (((fb_1597 - fa_1596) * j_1601) / 12D));
if (Truthy(Call(vis_1549, V.Undef, ((V)(f_1603)), ((V)(62D))))) {
PushC(F_1598, ref _mc1561[155], ((V)(f_1603)));
}
j_1601++;
}
}
if (LtN(GetLen(F_1598), 2D)) {
goto _cont1594;
}
Q_1599 = Arr();
ys_1600 = Arr(((V)(44.5)), ((V)(52D)), ((V)(60D)), ((V)(68D)), ((V)(76D)), ((V)(82D)), ((V)(85D)), ((V)(86.8)));
InvokeC(F_1598, "forEach", ref _mc1561[157], Fn((V _arrowThis1611, int _argc1604, V f_1610, V _a1607, V _a1608, V _a1609, V[] _rest1605) => {
MC[] _mc1612 = _mc;
return PushC(Q_1599, ref _mc1612[156], Call(PE_1547, V.Undef, ((V)((50D + (ToNum(Call(rT_1544, V.Undef, ((V)(44.5)))) * FdLibm.Sin(ToNum(f_1610)))))), ((V)(44.5)), ((V)((ToNum(Call(rT_1544, V.Undef, ((V)(44.5)))) * FdLibm.Cos(ToNum(f_1610)))))));
}, 1, "", true));
InvokeC(ys_1600, "forEach", ref _mc1561[159], Fn((V _arrowThis1620, int _argc1613, V y_1619, V _a1616, V _a1617, V _a1618, V[] _rest1614) => {
MC[] _mc1623 = _mc;
V f_1621 = default;
V r_1622 = default;
f_1621 = GetIdx(F_1598, (ToNum(GetLen(F_1598)) - 1D));
r_1622 = Call(rT_1544, V.Undef, y_1619);
PushC(Q_1599, ref _mc1623[158], Call(PE_1547, V.Undef, ((V)((50D + (ToNum(r_1622) * FdLibm.Sin(ToNum(f_1621)))))), y_1619, ((V)((ToNum(r_1622) * FdLibm.Cos(ToNum(f_1621)))))));
return default;
}, 1, "", true));
InvokeC(InvokeC(InvokeC(F_1598, "slice", ref _mc1561[161]), "reverse", ref _mc1561[162]), "forEach", ref _mc1561[163], Fn((V _arrowThis1631, int _argc1624, V f_1630, V _a1627, V _a1628, V _a1629, V[] _rest1625) => {
MC[] _mc1633 = _mc;
V r_1632 = default;
r_1632 = Call(rT_1544, V.Undef, ((V)(86.8)));
PushC(Q_1599, ref _mc1633[160], Call(PE_1547, V.Undef, ((V)((50D + (ToNum(r_1632) * FdLibm.Sin(ToNum(f_1630)))))), ((V)(86.8)), ((V)((ToNum(r_1632) * FdLibm.Cos(ToNum(f_1630)))))));
return default;
}, 1, "", true));
InvokeC(InvokeC(InvokeC(ys_1600, "slice", ref _mc1561[165]), "reverse", ref _mc1561[166]), "forEach", ref _mc1561[167], Fn((V _arrowThis1641, int _argc1634, V y_1640, V _a1637, V _a1638, V _a1639, V[] _rest1635) => {
MC[] _mc1644 = _mc;
V f_1642 = default;
V r_1643 = default;
f_1642 = GetI(F_1598, 0);
r_1643 = Call(rT_1544, V.Undef, y_1640);
PushC(Q_1599, ref _mc1644[164], Call(PE_1547, V.Undef, ((V)((50D + (ToNum(r_1643) * FdLibm.Sin(ToNum(f_1642)))))), y_1640, ((V)((ToNum(r_1643) * FdLibm.Cos(ToNum(f_1642)))))));
return default;
}, 1, "", true));
sd_1550.V(Call(polyW_18, V.Undef, Q_1599));
_cont1594: ;
s_1593++;
}
}
Call(set_1542, V.Undef, GetC(B_1538, "st", ref _ic1560[293]), ((V)("d")), (((V)(sd_1550.Str)) is var _t1645 && Truthy(_t1645) ? _t1645 : ((V)("M0 0"))));
ring_1551 = Fn((V _arrowThis1654, int _argc1646, V r_1652, V y_1653, V _a1650, V _a1651, V[] _rest1647) => {
MC[] _mc1659 = _mc;
V o_1655 = default;
o_1655 = Arr();
{
double k_1656 = 0;
k_1656 = 0D;
while (true) {
if (!((k_1656 < 40D))) break;
double f_1658 = 0;
f_1658 = ((k_1656 / 40D) * TAU_9);
PushC(o_1655, ref _mc1659[168], Call(PE_1547, V.Undef, ((V)((50D + (ToNum(r_1652) * FdLibm.Sin(f_1658))))), y_1653, ((V)((ToNum(r_1652) * FdLibm.Cos(f_1658))))));
k_1656++;
}
}
return o_1655;
return default;
}, 2, "", true);
Call(set_1542, V.Undef, GetC(B_1538, "bed", ref _ic1560[294]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_1551, V.Undef, ((V)(34.2)), ((V)(40.6)))));
FR_1552 = Arr();
FRb_1553 = Arr();
FRl_1554 = Arr();
InvokeC(InvokeC(GetC(SN_45, "h", ref _ic1560[295]), "frontArc", ref _mc1561[172], D_1539, ((V)(36D)), ((V)(41D)), ((V)(60D))), "forEach", ref _mc1561[173], Fn((V _arrowThis1667, int _argc1660, V f_1666, V _a1663, V _a1664, V _a1665, V[] _rest1661) => {
MC[] _mc1668 = _mc;
PushC(FR_1552, ref _mc1668[169], Call(PE_1547, V.Undef, ((V)((50D + (36.8 * FdLibm.Sin(ToNum(f_1666)))))), ((V)(39.2)), ((V)((36.8 * FdLibm.Cos(ToNum(f_1666)))))));
PushC(FRb_1553, ref _mc1668[170], Call(PE_1547, V.Undef, ((V)((50D + (36.1 * FdLibm.Sin(ToNum(f_1666)))))), ((V)(44.2)), ((V)((36.1 * FdLibm.Cos(ToNum(f_1666)))))));
PushC(FRl_1554, ref _mc1668[171], Call(PE_1547, V.Undef, ((V)((50D + (36.3 * FdLibm.Sin(ToNum(f_1666)))))), ((V)(40.5)), ((V)((36.3 * FdLibm.Cos(ToNum(f_1666)))))));
return default;
}, 1, "", true));
Call(set_1542, V.Undef, GetC(B_1538, "rim", ref _ic1560[296]), ((V)("d")), (Call(polyW_18, V.Undef, InvokeC(FR_1552, "concat", ref _mc1561[176], InvokeC(InvokeC(FRb_1553, "slice", ref _mc1561[174]), "reverse", ref _mc1561[175]))) is var _t1669 && Truthy(_t1669) ? _t1669 : ((V)("M0 0"))));
Call(set_1542, V.Undef, GetC(B_1538, "rimL", ref _ic1560[297]), ((V)("d")), (Call(runs_21, V.Undef, FRl_1554, InvokeC(FRl_1554, "map", ref _mc1561[177], Fn((V _arrowThis1676, int _argc1670, V _a1672, V _a1673, V _a1674, V _a1675, V[] _rest1671) => {
return (true ? V.True : V.False);
}, 0, "", true))) is var _t1677 && Truthy(_t1677) ? _t1677 : ((V)("M0 0"))));
if (GtN(GetLen(FR_1552), 2D)) {
V a_1678 = default;
V z_1679 = default;
V L_1680 = default;
a_1678 = GetI(FR_1552, 0);
z_1679 = GetIdx(FR_1552, (ToNum(GetLen(FR_1552)) - 1D));
L_1680 = (Lt(GetI(a_1678, 0), GetI(z_1679, 0)) ? FR_1552 : InvokeC(InvokeC(FR_1552, "slice", ref _mc1561[178]), "reverse", ref _mc1561[179]));
Call(set_1542, V.Undef, GetC(GetC(B_1538, "cl", ref _ic1560[298]), "p", ref _ic1560[299]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H103((ToNum(GetI(GetI(L_1680, 0), 0)) - 40D))).S(" ").N(H103(ToNum(Add(GetI(GetI(L_1680, 0), 1), ((V)(0.6)))))).S("L").N(H103((ToNum(GetI(GetI(L_1680, 0), 0)) - 40D))).S(" -200L").N(H103(ToNum(Add(GetI(GetIdx(L_1680, (ToNum(GetLen(L_1680)) - 1D)), 0), ((V)(40D)))))).S(" -200L").N(H103(ToNum(Add(GetI(GetIdx(L_1680, (ToNum(GetLen(L_1680)) - 1D)), 0), ((V)(40D)))))).S(" ").N(H103(ToNum(Add(GetI(GetIdx(L_1680, (ToNum(GetLen(L_1680)) - 1D)), 1), ((V)(0.6)))))).V(InvokeC(InvokeC(InvokeC(InvokeC(L_1680, "slice", ref _mc1561[180]), "reverse", ref _mc1561[181]), "map", ref _mc1561[182], Fn((V _arrowThis1688, int _argc1681, V p_1687, V _a1684, V _a1685, V _a1686, V[] _rest1682) => {
return ((V)(JsStrBuf.Begin().S("L").N(H103(ToNum(GetI(p_1687, 0)))).S(" ").N(H103(ToNum(Add(GetI(p_1687, 1), ((V)(0.6)))))).End()));
}, 1, "", true)), "join", ref _mc1561[183], ((V)("")))).S("Z").End())));
}
L_1555 = InvokeC(InvokeC(GetC(B_1538, "K", ref _ic1560[324]), "map", ref _mc1561[185], Fn((V _arrowThis1706, int _argc1699, V k_1705, V _a1702, V _a1703, V _a1704, V[] _rest1700) => {
MC[] _mc1723 = _mc;
IC[] _ic1714 = _ic;
double hgt_1707 = 0;
double jp_1708 = 0;
V x_1709 = default;
double y_1710 = 0;
Tup C_1711 = default;
double s_1712 = 0;
JsStrBuf d_1713 = null;
hgt_1707 = H408(((41D - ToNum(GetC(k_1705, "y", ref _ic1714[302]))) / 28D), 0D, 1D);
jp_1708 = (((ToNum(pop_1545) * ToNum(GetC(k_1705, "hk", ref _ic1714[303]))) * (0.6 + (0.4 * FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_1539, "ts", ref _ic1714[304])) * 9D))), GetC(k_1705, "hk", ref _ic1714[305]))))))) + ((ToNum(fz_1546) * FdLibm.Sin(((ToNum(GetC(D_1539, "ts", ref _ic1714[306])) * 37D) + (ToNum(GetC(k_1705, "hk", ref _ic1714[307])) * 3D)))) * 0.6));
x_1709 = Add(Add(GetC(k_1705, "x", ref _ic1714[308]), ((V)(((ToNum(GetC(D_1539, "ox", ref _ic1714[309])) * 0.25) * hgt_1707)))), ((V)(((ToNum(fz_1546) * FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_1539, "ts", ref _ic1714[310])) * 41D))), GetC(k_1705, "hk", ref _ic1714[311]))))) * 0.5))));
y_1710 = ((ToNum(GetC(k_1705, "y", ref _ic1714[312])) - ((ToNum(GetC(D_1539, "oy", ref _ic1714[313])) * 0.3) * hgt_1707)) - Max(0D, jp_1708));
C_1711 = CallT(PE_1547, V.Undef, x_1709, ((V)(y_1710)), GetC(k_1705, "z", ref _ic1714[314]));
s_1712 = (ToNum(GetC(k_1705, "s", ref _ic1714[315])) * ToNum(GetC(D_1539, "kS", ref _ic1714[316])));
d_1713 = new JsStrBuf("");
InvokeC(GetC(k_1705, "B", ref _ic1714[317]), "forEach", ref _mc1723[184], Fn((V _arrowThis1722, int _argc1715, V b_1721, V _a1718, V _a1719, V _a1720, V[] _rest1716) => {
d_1713.V(Call(circD_19, V.Undef, Arr(Add(C_1711.Get(0), ((V)(((ToNum(GetI(b_1721, 0)) * s_1712) * 0.55)))), Add(C_1711.Get(1), ((V)(((ToNum(GetI(b_1721, 1)) * s_1712) * 0.55))))), ((V)(((ToNum(GetI(b_1721, 2)) * s_1712) * 0.55)))));
return default;
}, 1, "", true));
Call(set_1542, V.Undef, GetC(k_1705, "e", ref _ic1714[318]), ((V)("d")), ((V)(d_1713.Str)));
Call(set_1542, V.Undef, GetC(k_1705, "dot", ref _ic1714[319]), ((V)("d")), Call(circD_19, V.Undef, Arr(Add(C_1711.Get(0), ((V)(((ToNum(GetI(GetI(GetC(k_1705, "B", ref _ic1714[320]), 1), 0)) * s_1712) * 0.3)))), Add(C_1711.Get(1), ((V)((0.7 * s_1712))))), ((V)(((0.85 * s_1712) * 0.55)))));
return Lit(ref _sh[42], _ln[42], GetC(k_1705, "id", ref _ic1714[321]), GetC(k_1705, "g", ref _ic1714[322]), Call(Z3_1541, V.Undef, x_1709, ((V)(y_1710)), GetC(k_1705, "z", ref _ic1714[323])));
return default;
}, 1, "", true)), "sort", ref _mc1561[186], Fn((V _arrowThis1697, int _argc1689, V a_1695, V b_1696, V _a1693, V _a1694, V[] _rest1690) => {
IC[] _ic1698 = _ic;
return ((V)((ToNum(GetC(a_1695, "z", ref _ic1698[300])) - ToNum(GetC(b_1696, "z", ref _ic1698[301])))));
}, 2, "", true));
InvokeC(SN_45, "order", ref _mc1561[187], GetC(B_1538, "KG", ref _ic1560[325]), L_1555);
return default;
}, 2, "draw", false)).V, ref _ic52[326]);
SetC(MODELS_44, "nori", NewObj(2).Put("setup", Fn((V _self1724, int _argc1725, V S_1731, V _a1728, V _a1729, V _a1730, V[] _rest1726) => {
MC[] _mc1755 = _mc;
IC[] _ic1836 = _ic;
V sk_1732 = default;
V O_1733 = default;
double T_1734 = 0;
double b_1735 = 0;
V rings_1736 = default;
V zF_1737 = default;
V GG_1738 = default;
V DC_1739 = default;
V BG_1740 = default;
V SG_1741 = default;
V swq_1742 = default;
V sh_1743 = default;
V SW_1744 = default;
V TOP_1745 = default;
V BK_1746 = default;
double n_1747 = 0;
V bkg_1748 = default;
V FL_1749 = default;
V SAL_1750 = default;
V shd_1751 = default;
V FK_1752 = default;
if (_self1724.IsNullish) _self1724 = GlobalV;
{ V _t1753 = S_1731;
if (_t1753.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1753));
{ V _t1754 = Get(_t1753, "sk");
sk_1732 = _t1754; } }
O_1733 = InvokeC(S_1731, "outline", ref _mc1755[188], sk_1732, ((V)(64D)));
T_1734 = 10.5;
b_1735 = 8D;
rings_1736 = Call(pillowRings_42, V.Undef, O_1733, ((V)(T_1734)), ((V)(b_1735)), ((V)(4D)));
zF_1737 = Call(pillowZ_43, V.Undef, O_1733, ((V)(T_1734)), ((V)(b_1735)));
InvokeC(S_1731, "hide", ref _mc1755[194], Fn((V _arrowThis1763, int _argc1756, V q_1762, V _a1759, V _a1760, V _a1761, V[] _rest1757) => {
MC[] _mc1765 = _mc;
IC[] _ic1764 = _ic;
return (GetC(q_1762, "inBody", ref _ic1764[327]) is var _t1770 && !Truthy(_t1770) ? _t1770 : (((InvokeC(S_1731, "dk", ref _mc1765[189], q_1762, ((V)("sal"))) is var _t1767 && Truthy(_t1767) ? _t1767 : ((SEqS(GetC(q_1762, "tag", ref _ic1764[328]), "circle") ? V.True : V.False) is var _t1766 && !Truthy(_t1766) ? _t1766 : InvokeC(NewRegExp(RX2, "^url", ""), "test", ref _mc1765[191], InvokeC(S_1731, "f", ref _mc1765[190], q_1762)))) is var _t1768 && Truthy(_t1768) ? _t1768 : (SEqS(InvokeC(S_1731, "f", ref _mc1765[192], q_1762), "#5aa04a") ? V.True : V.False)) is var _t1769 && Truthy(_t1769) ? _t1769 : (SEqS(InvokeC(S_1731, "s", ref _mc1765[193], q_1762), "#ffd0da") ? V.True : V.False)));
}, 1, "", true));
GG_1738 = InvokeC(S_1731, "g", ref _mc1755[195]);
DC_1739 = InvokeC(S_1731, "decals", ref _mc1755[197], Fn((V _arrowThis1778, int _argc1771, V q_1777, V _a1774, V _a1775, V _a1776, V[] _rest1772) => {
MC[] _mc1780 = _mc;
IC[] _ic1779 = _ic;
return (GetC(q_1777, "inBody", ref _ic1779[329]) is var _t1781 && !Truthy(_t1781) ? _t1781 : InvokeC(S_1731, "dk", ref _mc1780[196], q_1777, ((V)("dc"))));
}, 1, "", true), GG_1738);
BG_1740 = InvokeC(S_1731, "g", ref _mc1755[198]);
SG_1741 = InvokeC(S_1731, "g", ref _mc1755[199]);
swq_1742 = InvokeC(S_1731, "hide", ref _mc1755[201], Fn((V _arrowThis1789, int _argc1782, V q_1788, V _a1785, V _a1786, V _a1787, V[] _rest1783) => {
MC[] _mc1791 = _mc;
IC[] _ic1790 = _ic;
return (GetC(q_1788, "inBody", ref _ic1790[330]) is var _t1792 && !Truthy(_t1792) ? _t1792 : InvokeC(S_1731, "dk", ref _mc1791[200], q_1788, ((V)("sw"))));
}, 1, "", true));
sh_1743 = InvokeC(swq_1742, "find", ref _mc1755[204], Fn((V _arrowThis1800, int _argc1793, V q_1799, V _a1796, V _a1797, V _a1798, V[] _rest1794) => {
MC[] _mc1801 = _mc;
return InvokeC(NewRegExp(RX2, "^url", ""), "test", ref _mc1801[203], InvokeC(S_1731, "f", ref _mc1801[202], q_1799));
}, 1, "", true));
SW_1744 = Lit(ref _sh[48], _ln[48], InvokeC(S_1731, "path", ref _mc1755[206], Lit(ref _sh[43], _ln[43], (Truthy(sh_1743) ? InvokeC(S_1731, "f", ref _mc1755[205], sh_1743) : ((V)("#2b4232")))), SG_1741), InvokeC(S_1731, "path", ref _mc1755[207], Lit(ref _sh[44], _ln[44], ((V)("#0f1c13")), ((V)(0.45))), SG_1741), InvokeC(S_1731, "path", ref _mc1755[208], Lit(ref _sh[45], _ln[45], ((V)("none")), ((V)("#46644e")), ((V)(0.45)), ((V)("round")), ((V)(0.7))), SG_1741), InvokeC(S_1731, "path", ref _mc1755[209], Lit(ref _sh[46], _ln[46], ((V)("none")), ((V)("#86a88c")), ((V)(1.3)), ((V)("round")), ((V)(0.45))), SG_1741), InvokeC(S_1731, "path", ref _mc1755[210], Lit(ref _sh[47], _ln[47], ((V)("none")), ((V)("#122017")), ((V)(0.7)), ((V)("round")), ((V)("round")), ((V)(0.7))), SG_1741));
TOP_1745 = Arr();
InvokeC(Arr(Arr(Arr(((V)(31.5)), ((V)(65.5))), Arr(((V)(41D)), ((V)(64D))), Arr(((V)(50D)), ((V)(64.6)))), Arr(Arr(((V)(50D)), ((V)(64.6))), Arr(((V)(59D)), ((V)(64D))), Arr(((V)(68.5)), ((V)(65.5))))), "forEach", ref _mc1755[212], Fn((V _arrowThis1816, int _argc1802, V _a1804, V h_1808, V _a1806, V _a1807, V[] _rest1803) => {
MC[] _mc1821 = _mc;
V p0_1811 = default;
V c_1813 = default;
V p1_1815 = default;
{ V _t1809 = ListOf(_a1804);
{ V _t1810 = GetIdx(_t1809, 0D);
p0_1811 = _t1810; }
{ V _t1812 = GetIdx(_t1809, 1D);
c_1813 = _t1812; }
{ V _t1814 = GetIdx(_t1809, 2D);
p1_1815 = _t1814; }
}
{
double k_1817 = 0;
k_1817 = (Truthy(h_1808) ? 1D : 0D);
while (true) {
if (!((k_1817 <= 12D))) break;
double t_1819 = 0;
double u_1820 = 0;
t_1819 = (k_1817 / 12D);
u_1820 = (1D - t_1819);
PushC(TOP_1745, ref _mc1821[211], Arr(((V)(((((u_1820 * u_1820) * ToNum(GetI(p0_1811, 0))) + (((2D * u_1820) * t_1819) * ToNum(GetI(c_1813, 0)))) + ((t_1819 * t_1819) * ToNum(GetI(p1_1815, 0)))))), ((V)(((((u_1820 * u_1820) * ToNum(GetI(p0_1811, 1))) + (((2D * u_1820) * t_1819) * ToNum(GetI(c_1813, 1)))) + ((t_1819 * t_1819) * ToNum(GetI(p1_1815, 1))))))));
k_1817++;
}
}
return default;
}, 2, "", true));
SetC(SW_1744, "yt", Fn((V _arrowThis1829, int _argc1822, V x_1828, V _a1825, V _a1826, V _a1827, V[] _rest1823) => {
if (Le(x_1828, GetI(GetI(TOP_1745, 0), 0))) {
return GetI(GetI(TOP_1745, 0), 1);
}
{
double k_1830 = 0;
k_1830 = 1D;
while (true) {
if (!(Lt(((V)(k_1830)), GetLen(TOP_1745)))) break;
if (Le(x_1828, GetI(GetIdx(TOP_1745, k_1830), 0))) {
V a_1832 = default;
V c_1833 = default;
double t_1834 = 0;
a_1832 = GetIdx(TOP_1745, (k_1830 - 1D));
c_1833 = GetIdx(TOP_1745, k_1830);
t_1834 = ((ToNum(x_1828) - ToNum(GetI(a_1832, 0))) / ToNum((((V)((ToNum(GetI(c_1833, 0)) - ToNum(GetI(a_1832, 0))))) is var _t1835 && Truthy(_t1835) ? _t1835 : ((V)(1D)))));
return Add(GetI(a_1832, 1), ((V)(((ToNum(GetI(c_1833, 1)) - ToNum(GetI(a_1832, 1))) * t_1834))));
}
k_1830++;
}
}
return GetI(GetIdx(TOP_1745, (ToNum(GetLen(TOP_1745)) - 1D)), 1);
return default;
}, 1, "", true), ref _ic1836[331]);
BK_1746 = Arr();
n_1747 = 0D;
while ((LtN(GetLen(BK_1746), 12D) && (n_1747 < 400D))) {
double x_1837 = 0;
double y_1838 = 0;
n_1747++;
x_1837 = (31D + (ToNum(Call(rnd_22, V.Undef, ((V)((n_1747 * 3.3))))) * 38D));
y_1838 = (46D + (ToNum(Call(rnd_22, V.Undef, ((V)((n_1747 * 7.1))))) * 18D));
if (Truthy(InvokeC(BK_1746, "some", ref _mc1755[213], Fn((V _arrowThis1846, int _argc1839, V p_1845, V _a1842, V _a1843, V _a1844, V[] _rest1840) => {
return ((Hypot((ToNum(GetI(p_1845, 0)) - x_1837), (ToNum(GetI(p_1845, 1)) - y_1838)) < 4.6) ? V.True : V.False);
}, 1, "", true)))) {
continue;
}
PushC(BK_1746, ref _mc1755[214], Arr(((V)(x_1837)), ((V)(y_1838)), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)((n_1747 * 1.9))))) * System.Math.PI)))));
}
bkg_1748 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[49], _ln[49], ((V)("#ffffff")), ((V)("#ddd5c3")), ((V)(0.35))), BG_1740);
FL_1749 = Arr(Arr(((V)(43.92)), ((V)(18.79)), ((V)(2.48)), ((V)("#f8b897")), ((V)(1D)), ((V)(2.64))), Arr(((V)(46.89)), ((V)(18.71)), ((V)(2.48)), ((V)("#e97c55")), ((V)(1D)), ((V)(2.64))), Arr(((V)(50.17)), ((V)(18.41)), ((V)(2.37)), ((V)("#e97c55")), ((V)(1D)), ((V)(1.22))), Arr(((V)(53.59)), ((V)(18.65)), ((V)(2.2)), ((V)("#ee8a62")), ((V)(1D)), ((V)(2.49))), Arr(((V)(57.12)), ((V)(18.06)), ((V)(2.28)), ((V)("#f39a72")), ((V)(1D)), ((V)(1.32))), Arr(((V)(45.78)), ((V)(15.18)), ((V)(2.06)), ((V)("#f39a72")), ((V)(1D)), ((V)((-1.95)))), Arr(((V)(48.98)), ((V)(15.41)), ((V)(1.85)), ((V)("#f8b897")), ((V)(0D)), ((V)((-0.96)))), Arr(((V)(52.94)), ((V)(15.17)), ((V)(2.03)), ((V)("#f6ad8a")), ((V)(1D)), ((V)((-1.24)))), Arr(((V)(56.3)), ((V)(15.08)), ((V)(2.16)), ((V)("#e97c55")), ((V)(1D)), ((V)((-0.89)))), Arr(((V)(47.11)), ((V)(12.8)), ((V)(1.62)), ((V)("#e97c55")), ((V)(0D)), ((V)(1.24))), Arr(((V)(51.35)), ((V)(12.56)), ((V)(1.67)), ((V)("#f8b897")), ((V)(0D)), ((V)(0.66))), Arr(((V)(54.4)), ((V)(12.22)), ((V)(1.92)), ((V)("#f39a72")), ((V)(1D)), ((V)(1.1))), Arr(((V)(50.85)), ((V)(10.35)), ((V)(1.53)), ((V)("#f8b897")), ((V)(0D)), ((V)(0D))));
SAL_1750 = InvokeC(S_1731, "g", ref _mc1755[215]);
shd_1751 = InvokeC(S_1731, "path", ref _mc1755[216], Lit(ref _sh[50], _ln[50], ((V)("#cfc6b2")), ((V)(0.4))), SAL_1750);
FK_1752 = InvokeC(FL_1749, "map", ref _mc1755[217], Fn((V _arrowThis1867, int _argc1847, V _a1849, V k_1853, V _a1851, V _a1852, V[] _rest1848) => {
V g_1868 = default;
V x_1856 = default;
V y_1858 = default;
V r_1860 = default;
V c_1862 = default;
V ft_1864 = default;
V z_1866 = default;
{ V _t1854 = ListOf(_a1849);
{ V _t1855 = GetIdx(_t1854, 0D);
x_1856 = _t1855; }
{ V _t1857 = GetIdx(_t1854, 1D);
y_1858 = _t1857; }
{ V _t1859 = GetIdx(_t1854, 2D);
r_1860 = _t1859; }
{ V _t1861 = GetIdx(_t1854, 3D);
c_1862 = _t1861; }
{ V _t1863 = GetIdx(_t1854, 4D);
ft_1864 = _t1863; }
{ V _t1865 = GetIdx(_t1854, 5D);
z_1866 = _t1865; }
}
g_1868 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, SAL_1750);
return Lit(ref _sh[53], _ln[53], k_1853, x_1856, y_1858, r_1860, z_1866, ((V)(((ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(k_1853) * 3.1))))) - 0.5) * 1.3))), g_1868, Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[51], _ln[51], c_1862, ((V)("#cf6a44")), ((V)(0.3)), ((V)(0.5))), g_1868), (Truthy(ft_1864) ? Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[52], _ln[52], ((V)("none")), ((V)("#ffe6d8")), ((V)(0.42)), ((V)("round")), ((V)(0.8))), g_1868) : V.Null));
return default;
}, 2, "", true));
return Lit(ref _sh[54], _ln[54], O_1733, ((V)(T_1734)), ((V)(b_1735)), rings_1736, zF_1737, DC_1739, SW_1744, BG_1740, bkg_1748, BK_1746, SAL_1750, shd_1751, FK_1752, ((V)(1D)), ((V)(38D)), ((V)(20D)), ((V)(86D)), Fn((V _arrowThis1876, int _argc1869, V y_1875, V _a1872, V _a1873, V _a1874, V[] _rest1870) => {
return Call(halfW_39, V.Undef, O_1733, y_1875);
}, 1, "rT", true), Fn((V _arrowThis1885, int _argc1877, V x_1883, V y_1884, V _a1881, V _a1882, V[] _rest1878) => {
return Call(zF_1737, V.Undef, x_1883, y_1884);
}, 2, "zAt", true), Fn((V _arrowThis1894, int _argc1886, V dx_1892, V dy_1893, V _a1890, V _a1891, V[] _rest1887) => {
IC[] _ic1895 = _ic;
return Add(Call(zF_1737, V.Undef, Add(GetC(S_1731, "HX", ref _ic1895[332]), dx_1892), Add(GetC(S_1731, "HY", ref _ic1895[333]), dy_1893)), ((V)(0.3)));
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self1896, int _argc1897, V B_1903, V D_1904, V _a1901, V _a1902, V[] _rest1898) => {
MC[] _mc1938 = _mc;
IC[] _ic1937 = _ic;
V P3_1905 = default;
V set_1906 = default;
V zF_1907 = default;
V umeV_1908 = default;
double nw_1909 = 0;
V fr_1910 = default;
double s_1911 = 0;
V S2_1912 = default;
V W_1913 = default;
double YB_1914 = 0;
V xl_1915 = default;
V xr_1916 = default;
double NU_1917 = 0;
double e_1918 = 0;
V nrm_1919 = default;
V line_1920 = default;
V L_1921 = default;
V lerp_1922 = default;
JsStrBuf dS_1923 = null;
JsStrBuf dR_1924 = null;
V fr2_1925 = default;
double ti_1926 = 0;
JsStrBuf fd_1927 = null;
V PS_1928 = default;
Tup sj_1929 = default;
V kS_1930 = default;
V M2_1931 = default;
V flk_1932 = default;
V fatL_1933 = default;
if (_self1896.IsNullish) _self1896 = GlobalV;
{ V _t1934 = D_1904;
if (_t1934.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1934));
{ V _t1935 = Get(_t1934, "P3");
P3_1905 = _t1935; }
{ V _t1936 = Get(_t1934, "set");
set_1906 = _t1936; } }
zF_1907 = GetC(B_1903, "zF", ref _ic1937[334]);
umeV_1908 = Call(clamp_12, V.Undef, InvokeC(D_1904, "bv", ref _mc1938[219], ((V)("ume"))), ((V)(0D)), ((V)(1.2)));
nw_1909 = (ToNum(Call(clamp_12, V.Undef, InvokeC(D_1904, "bv", ref _mc1938[221], ((V)("nwr"))), ((V)((-1D))), ((V)(1D)))) * 3D);
SetC(B_1903, "d", InvokeC(D_1904, "hull", ref _mc1938[222], Call(pillowHull_48, V.Undef, D_1904, GetC(B_1903, "rings", ref _ic1937[335]), ((V)(0D)), ((V)(1D)), Call(pillowHull_48, V.Undef, D_1904, GetC(B_1903, "rings", ref _ic1937[336]), ((V)(0D)), ((V)((-1D)))))), ref _ic1937[337]);
fr_1910 = (GeN(GetC(D_1904, "front", ref _ic1937[338]), 0D) ? V.True : V.False);
s_1911 = (Truthy(fr_1910) ? 1D : (-1D));
S2_1912 = Fn((V _arrowThis1948, int _argc1939, V x_1945, V y_1946, V dz_1947, V _a1944, V[] _rest1940) => {
return Call(P3_1905, V.Undef, x_1945, y_1946, ((V)((s_1911 * ToNum(Add(Call(zF_1907, V.Undef, x_1945, y_1946), dz_1947))))));
}, 3, "", true);
InvokeC(GetC(B_1903, "DC", ref _ic1937[340]), "forEach", ref _mc1938[223], Fn((V _arrowThis1956, int _argc1949, V o_1955, V _a1952, V _a1953, V _a1954, V[] _rest1950) => {
IC[] _ic1957 = _ic;
return Call(set_1906, V.Undef, GetC(o_1955, "e", ref _ic1957[339]), ((V)("d")), Call(decD_26, V.Undef, o_1955, Fn((V _arrowThis1966, int _argc1958, V x_1964, V y_1965, V _a1962, V _a1963, V[] _rest1959) => {
return Call(S2_1912, V.Undef, x_1964, y_1965, ((V)(0.2)));
}, 2, "", true)));
}, 1, "", true));
InvokeC(GetC(B_1903, "BG", ref _ic1937[341]), "setAttribute", ref _mc1938[224], ((V)("opacity")), ((V)((Truthy(fr_1910) ? 0D : 1D))));
if (!(Truthy(fr_1910))) {
Call(set_1906, V.Undef, GetC(B_1903, "bkg", ref _ic1937[342]), ((V)("d")), InvokeC(InvokeC(GetC(B_1903, "BK", ref _ic1937[343]), "map", ref _mc1938[225], Fn((V _arrowThis1980, int _argc1967, V _a1969, V _a1970, V _a1971, V _a1972, V[] _rest1968) => {
V x_1975 = default;
V y_1977 = default;
V a_1979 = default;
{ V _t1973 = ListOf(_a1969);
{ V _t1974 = GetIdx(_t1973, 0D);
x_1975 = _t1974; }
{ V _t1976 = GetIdx(_t1973, 1D);
y_1977 = _t1976; }
{ V _t1978 = GetIdx(_t1973, 2D);
a_1979 = _t1978; }
}
return Call(polyW_18, V.Undef, Array_from(Lit(ref _sh[55], _ln[55], ((V)(10D))), Fn((V _arrowThis1989, int _argc1981, V __1987, V k_1988, V _a1985, V _a1986, V[] _rest1982) => {
double f_1990 = 0;
f_1990 = ((ToNum(k_1988) / 10D) * TAU_9);
return Call(S2_1912, V.Undef, ((V)((ToNum(Add(x_1975, ((V)(((1.65 * FdLibm.Cos(f_1990)) * FdLibm.Cos(ToNum(a_1979))))))) - ((0.8 * FdLibm.Sin(f_1990)) * FdLibm.Sin(ToNum(a_1979)))))), Add(Add(y_1977, ((V)(((1.65 * FdLibm.Cos(f_1990)) * FdLibm.Sin(ToNum(a_1979)))))), ((V)(((0.8 * FdLibm.Sin(f_1990)) * FdLibm.Cos(ToNum(a_1979)))))), ((V)(0.2)));
return default;
}, 2, "", true)));
}, 1, "", true)), "join", ref _mc1938[226], ((V)(""))));
}
W_1913 = GetC(B_1903, "SW", ref _ic1937[344]);
YB_1914 = 87.5;
xl_1915 = Fn((V _arrowThis1998, int _argc1991, V y_1997, V _a1994, V _a1995, V _a1996, V[] _rest1992) => {
return ((V)((31.5 - ((2D * (ToNum(y_1997) - 65.5)) / 22D))));
}, 1, "", true);
xr_1916 = Fn((V _arrowThis2006, int _argc1999, V y_2005, V _a2002, V _a2003, V _a2004, V[] _rest2000) => {
return ((V)((68.5 + ((2D * (ToNum(y_2005) - 65.5)) / 22D))));
}, 1, "", true);
NU_1917 = 16D;
e_1918 = 0.25;
nrm_1919 = FnTup((V _arrowThis2016, int _argc2007, V x_2013, V y_2014, V z_2015, V _a2012, V[] _rest2008) => {
double gx_2017 = 0;
double gy_2018 = 0;
double sg_2019 = 0;
double L__2020 = 0;
if ((System.Math.Abs(ToNum(z_2015)) < 0.05)) {
return new Tup(((V)(0D)), ((V)(1D)), ((V)(0D)));
}
gx_2017 = ((ToNum(Call(zF_1907, V.Undef, Add(x_2013, ((V)(e_1918))), y_2014)) - ToNum(Call(zF_1907, V.Undef, ((V)((ToNum(x_2013) - e_1918))), y_2014))) / (2D * e_1918));
gy_2018 = ((ToNum(Call(zF_1907, V.Undef, x_2013, Add(y_2014, ((V)(e_1918))))) - ToNum(Call(zF_1907, V.Undef, x_2013, ((V)((ToNum(y_2014) - e_1918)))))) / (2D * e_1918));
sg_2019 = (GtN(z_2015, 0D) ? 1D : (-1D));
L__2020 = Hypot(gx_2017, gy_2018, 1D);
return new Tup(((V)((((-gx_2017) * sg_2019) / L__2020))), ((V)((((-gy_2018) * sg_2019) / L__2020))), ((V)((sg_2019 / L__2020))));
return default;
}, 3, "", true);
line_1920 = Fn((V _arrowThis2028, int _argc2021, V u_2027, V _a2024, V _a2025, V _a2026, V[] _rest2022) => {
MC[] _mc2035 = _mc;
IC[] _ic2038 = _ic;
double x0_2029 = 0;
V y0_2030 = default;
V P_2031 = default;
V Y_2032 = default;
x0_2029 = (H2033(65D) + (ToNum(u_2027) * (H2034(65D) - H2033(65D))));
y0_2030 = Add(InvokeC(W_1913, "yt", ref _mc2035[227], ((V)(x0_2029))), ((V)(nw_1909)));
P_2031 = Arr();
Y_2032 = Arr();
{
double j_2036 = 0;
j_2036 = 0D;
while (true) {
if (!((j_2036 <= 6D))) break;
PushC(Y_2032, ref _mc2035[228], Arr(Add(y0_2030, ((V)(((((YB_1914 - ToNum(GetC(B_1903, "b", ref _ic2038[345]))) - ToNum(y0_2030)) * j_2036) / 6D)))), ((V)(1D))));
j_2036++;
}
}
{
double j_2039 = 0;
j_2039 = 1D;
while (true) {
if (!((j_2039 <= 6D))) break;
PushC(Y_2032, ref _mc2035[229], Arr(((V)((YB_1914 - (ToNum(GetC(B_1903, "b", ref _ic2038[346])) * (1D - FdLibm.Cos((((1D - (j_2039 / 6D)) * System.Math.PI) / 2D))))))), ((V)(1D))));
j_2039++;
}
}
{
double j_2041 = 0;
j_2041 = 1D;
while (true) {
if (!((j_2041 <= 6D))) break;
PushC(Y_2032, ref _mc2035[230], Arr(((V)((YB_1914 - (ToNum(GetC(B_1903, "b", ref _ic2038[347])) * (1D - FdLibm.Cos((((j_2041 / 6D) * System.Math.PI) / 2D))))))), ((V)((-1D)))));
j_2041++;
}
}
{
double j_2043 = 0;
j_2043 = 1D;
while (true) {
if (!((j_2043 <= 6D))) break;
PushC(Y_2032, ref _mc2035[231], Arr(((V)(((YB_1914 - ToNum(GetC(B_1903, "b", ref _ic2038[348]))) + (((ToNum(y0_2030) - (YB_1914 - ToNum(GetC(B_1903, "b", ref _ic2038[349])))) * j_2043) / 6D)))), ((V)((-1D)))));
j_2043++;
}
}
InvokeC(Y_2032, "forEach", ref _mc2035[233], Fn((V _arrowThis2057, int _argc2045, V _a2047, V j_2051, V _a2049, V _a2050, V[] _rest2046) => {
MC[] _mc2062 = _mc;
double yy_2058 = 0;
double x_2059 = 0;
double z_2060 = 0;
Tup n_2061 = default;
V y_2054 = default;
V sg_2056 = default;
{ V _t2052 = ListOf(_a2047);
{ V _t2053 = GetIdx(_t2052, 0D);
y_2054 = _t2053; }
{ V _t2055 = GetIdx(_t2052, 1D);
sg_2056 = _t2055; }
}
yy_2058 = Min(ToNum(y_2054), (YB_1914 - 0.02));
x_2059 = (H2033(yy_2058) + (ToNum(u_2027) * (H2034(yy_2058) - H2033(yy_2058))));
z_2060 = (ToNum(sg_2056) * ToNum(Call(zF_1907, V.Undef, ((V)(x_2059)), ((V)(yy_2058)))));
n_2061 = CallT(nrm_1919, V.Undef, ((V)(x_2059)), ((V)(yy_2058)), ((V)(z_2060)));
PushC(P_2031, ref _mc2062[232], Lit(ref _sh[56], _ln[56], Call(P3_1905, V.Undef, ((V)(x_2059)), ((V)(yy_2058)), ((V)(z_2060))), Invoke(D_1904, "facing", ((V)(x_2059)), ((V)(yy_2058)), ((V)(z_2060)), n_2061.Get(0), n_2061.Get(1), n_2061.Get(2)), ((GtN(j_2051, 6D) && LtN(j_2051, 19D)) ? V.True : V.False)));
return default;
}, 2, "", true));
return P_2031;
return default;
}, 1, "", true);
L_1921 = Arr();
{
double i_2063 = 0;
i_2063 = 0D;
while (true) {
if (!((i_2063 <= NU_1917))) break;
PushC(L_1921, ref _mc1938[234], Call(line_1920, V.Undef, ((V)((i_2063 / NU_1917)))));
i_2063++;
}
}
lerp_1922 = FnTup((V _arrowThis2074, int _argc2065, V a_2071, V c_2072, V t_2073, V _a2070, V[] _rest2066) => {
return new Tup(Add(GetI(a_2071, 0), ((V)(((ToNum(GetI(c_2072, 0)) - ToNum(GetI(a_2071, 0))) * ToNum(t_2073))))), Add(GetI(a_2071, 1), ((V)(((ToNum(GetI(c_2072, 1)) - ToNum(GetI(a_2071, 1))) * ToNum(t_2073))))));
}, 3, "", true);
dS_1923 = JsStrBuf.Local("");
dR_1924 = JsStrBuf.Local("");
{
double i_2075 = 0;
i_2075 = 0D;
while (true) {
if (!((i_2075 < NU_1917))) break;
V A_2077 = default;
V C_2078 = default;
V G_2079 = default;
V n_2080 = default;
double G0_2081 = 0;
V j0_2082 = default;
V j1_2083 = default;
V side_2084 = default;
V sa_2085 = default;
V sc_2086 = default;
V ra_2087 = default;
V rc_2088 = default;
A_2077 = GetIdx(L_1921, i_2075);
C_2078 = GetIdx(L_1921, (i_2075 + 1D));
G_2079 = InvokeC(A_2077, "map", ref _mc1938[235], Fn((V _arrowThis2097, int _argc2089, V q_2095, V j_2096, V _a2093, V _a2094, V[] _rest2090) => {
IC[] _ic2098 = _ic;
return ((V)((ToNum(Add(GetC(q_2095, "f", ref _ic2098[350]), GetC(GetK(C_2078, j_2096), "f", ref _ic2098[351]))) / 2D)));
}, 2, "", true));
n_2080 = GetLen(G_2079);
G0_2081 = 0.05;
j0_2082 = InvokeC(G_2079, "findIndex", ref _mc1938[236], Fn((V _arrowThis2106, int _argc2099, V g_2105, V _a2102, V _a2103, V _a2104, V[] _rest2100) => {
return (GtN(g_2105, G0_2081) ? V.True : V.False);
}, 1, "", true));
if (LtN(j0_2082, 0D)) {
goto _cont2076;
}
j1_2083 = j0_2082;
while ((Lt(Add(j1_2083, ((V)(1D))), n_2080) && GtN(GetK(G_2079, Add(j1_2083, ((V)(1D)))), G0_2081))) {
PostInc(ref j1_2083, 1D);
}
side_2084 = Fn((V _arrowThis2115, int _argc2107, V pick_2113, V rimOnly_2114, V _a2111, V _a2112, V[] _rest2108) => {
MC[] _mc2133 = _mc;
IC[] _ic2120 = _ic;
V o_2116 = default;
V a0_2117 = default;
V a1_2118 = default;
V cut_2119 = default;
o_2116 = Arr();
a0_2117 = j0_2082;
a1_2118 = j1_2083;
if (Truthy(rimOnly_2114)) {
while ((Le(a0_2117, a1_2118) && !(Truthy(GetC(GetK(A_2077, a0_2117), "rim", ref _ic2120[352]))))) {
PostInc(ref a0_2117, 1D);
}
while ((Ge(a1_2118, a0_2117) && !(Truthy(GetC(GetK(A_2077, a1_2118), "rim", ref _ic2120[353]))))) {
PostInc(ref a1_2118, -1D);
}
if (Gt(a0_2117, a1_2118)) {
return V.Null;
}
}
cut_2119 = FnTup((V _arrowThis2129, int _argc2121, V j_2127, V k_2128, V _a2125, V _a2126, V[] _rest2122) => {
IC[] _ic2132 = _ic;
double t_2130 = 0;
t_2130 = ((ToNum(GetK(G_2079, j_2127)) - G0_2081) / ToNum((((V)((ToNum(GetK(G_2079, j_2127)) - ToNum(GetK(G_2079, k_2128))))) is var _t2131 && Truthy(_t2131) ? _t2131 : ((V)(1D)))));
return CallT(lerp_1922, V.Undef, GetC(GetK(pick_2113, j_2127), "p", ref _ic2132[354]), GetC(GetK(pick_2113, k_2128), "p", ref _ic2132[355]), ((V)(H408(t_2130, 0D, 1D))));
return default;
}, 2, "", true);
if ((!(Truthy(rimOnly_2114)) && GtN(j0_2082, 0D))) {
PushC(o_2116, ref _mc2133[237], Call(cut_2119, V.Undef, j0_2082, ((V)((ToNum(j0_2082) - 1D)))));
}
{
V j_2134 = default;
j_2134 = a0_2117;
while (true) {
if (!(Le(j_2134, a1_2118))) break;
PushC(o_2116, ref _mc2133[238], GetC(GetK(pick_2113, j_2134), "p", ref _ic2120[356]));
PostInc(ref j_2134, 1D);
}
}
if ((!(Truthy(rimOnly_2114)) && LtN(j1_2083, (ToNum(n_2080) - 1D)))) {
PushC(o_2116, ref _mc2133[239], Call(cut_2119, V.Undef, j1_2083, Add(j1_2083, ((V)(1D)))));
}
return o_2116;
return default;
}, 2, "", true);
sa_2085 = Call(side_2084, V.Undef, A_2077);
sc_2086 = Call(side_2084, V.Undef, C_2078);
dS_1923.V(Call(polyW_18, V.Undef, InvokeC(sa_2085, "concat", ref _mc1938[242], InvokeC(InvokeC(sc_2086, "slice", ref _mc1938[240]), "reverse", ref _mc1938[241]))));
ra_2087 = Call(side_2084, V.Undef, A_2077, ((V)(1D)));
rc_2088 = Call(side_2084, V.Undef, C_2078, ((V)(1D)));
if (Truthy(((ra_2087 is var _t2136 && !Truthy(_t2136) ? _t2136 : rc_2088) is var _t2137 && !Truthy(_t2137) ? _t2137 : (GtN(GetLen(ra_2087), 1D) ? V.True : V.False)))) {
dR_1924.V(Call(polyW_18, V.Undef, InvokeC(ra_2087, "concat", ref _mc1938[245], InvokeC(InvokeC(rc_2088, "slice", ref _mc1938[243]), "reverse", ref _mc1938[244]))));
}
_cont2076: ;
i_2075++;
}
}
Call(set_1906, V.Undef, GetC(W_1913, "st", ref _ic1937[357]), ((V)("d")), (((V)(dS_1923.Str)) is var _t2138 && Truthy(_t2138) ? _t2138 : ((V)("M0 0"))));
Call(set_1906, V.Undef, GetC(W_1913, "rim", ref _ic1937[358]), ((V)("d")), (((V)(dR_1924.Str)) is var _t2139 && Truthy(_t2139) ? _t2139 : ((V)("M0 0"))));
fr2_1925 = (Ge(GetC(GetI(GetIdx(L_1921, ((double)(ToInt32(NU_1917) >> (int)(ToUint32(1D) & 31)))), 0), "f", ref _ic1937[359]), GetC(GetI(GetIdx(L_1921, ((double)(ToInt32(NU_1917) >> (int)(ToUint32(1D) & 31)))), 24), "f", ref _ic1937[360])) ? V.True : V.False);
ti_1926 = (Truthy(fr2_1925) ? 0D : 24D);
Call(set_1906, V.Undef, GetC(W_1913, "edge", ref _ic1937[361]), ((V)("d")), (Call(runs_21, V.Undef, InvokeC(L_1921, "map", ref _mc1938[246], Fn((V _arrowThis2147, int _argc2140, V P_2146, V _a2143, V _a2144, V _a2145, V[] _rest2141) => {
IC[] _ic2148 = _ic;
return GetC(GetIdx(P_2146, ti_1926), "p", ref _ic2148[362]);
}, 1, "", true)), InvokeC(L_1921, "map", ref _mc1938[247], Fn((V _arrowThis2156, int _argc2149, V P_2155, V _a2152, V _a2153, V _a2154, V[] _rest2150) => {
IC[] _ic2157 = _ic;
return (GtN(GetC(GetIdx(P_2155, ti_1926), "f", ref _ic2157[363]), 0.05) ? V.True : V.False);
}, 1, "", true))) is var _t2158 && Truthy(_t2158) ? _t2158 : ((V)("M0 0"))));
fd_1927 = new JsStrBuf("");
InvokeC(Arr(((V)(0.084)), ((V)(0.216)), ((V)(0.354)), ((V)(0.495)), ((V)(0.641)), ((V)(0.781)), ((V)(0.916))), "forEach", ref _mc1938[250], Fn((V _arrowThis2166, int _argc2159, V u_2165, V _a2162, V _a2163, V _a2164, V[] _rest2160) => {
MC[] _mc2177 = _mc;
V P_2167 = default;
P_2167 = Call(line_1920, V.Undef, u_2165);
fd_1927.V(Call(runs_21, V.Undef, InvokeC(P_2167, "map", ref _mc2177[248], Fn((V _arrowThis2175, int _argc2168, V q_2174, V _a2171, V _a2172, V _a2173, V[] _rest2169) => {
IC[] _ic2176 = _ic;
return GetC(q_2174, "p", ref _ic2176[364]);
}, 1, "", true)), InvokeC(P_2167, "map", ref _mc2177[249], Fn((V _arrowThis2186, int _argc2178, V q_2184, V j_2185, V _a2182, V _a2183, V[] _rest2179) => {
IC[] _ic2187 = _ic;
return (((GtN(GetC(q_2184, "f", ref _ic2187[365]), 0.08) && GtN(j_2185, 0D)) && LtN(j_2185, 24D)) ? V.True : V.False);
}, 2, "", true))));
return default;
}, 1, "", true));
Call(set_1906, V.Undef, GetC(W_1913, "fib", ref _ic1937[366]), ((V)("d")), (((V)(fd_1927.Str)) is var _t2188 && Truthy(_t2188) ? _t2188 : ((V)("M0 0"))));
PS_1928 = Call(line_1920, V.Undef, ((V)((Truthy(fr2_1925) ? 0.06 : 0.94))));
sj_1929 = (Truthy(fr2_1925) ? new Tup(((V)(1D)), ((V)(5D))) : new Tup(((V)(19D)), ((V)(23D))));
Call(set_1906, V.Undef, GetC(W_1913, "shn", ref _ic1937[367]), ((V)("d")), (Call(runs_21, V.Undef, InvokeC(PS_1928, "map", ref _mc1938[251], Fn((V _arrowThis2196, int _argc2189, V q_2195, V _a2192, V _a2193, V _a2194, V[] _rest2190) => {
IC[] _ic2197 = _ic;
return GetC(q_2195, "p", ref _ic2197[368]);
}, 1, "", true)), InvokeC(PS_1928, "map", ref _mc1938[252], Fn((V _arrowThis2206, int _argc2198, V q_2204, V j_2205, V _a2202, V _a2203, V[] _rest2199) => {
IC[] _ic2207 = _ic;
return (((GtN(GetC(q_2204, "f", ref _ic2207[369]), 0.05) && Ge(j_2205, sj_1929.Get(0))) && Le(j_2205, sj_1929.Get(1))) ? V.True : V.False);
}, 2, "", true))) is var _t2208 && Truthy(_t2208) ? _t2208 : ((V)("M0 0"))));
kS_1930 = GetC(D_1904, "kS", ref _ic1937[370]);
M2_1931 = FnTup((V _arrowThis2217, int _argc2209, V a_2215, V c_2216, V _a2213, V _a2214, V[] _rest2210) => {
return new Tup(((V)((ToNum(Add(GetI(a_2215, 0), GetI(c_2216, 0))) / 2D))), ((V)((ToNum(Add(GetI(a_2215, 1), GetI(c_2216, 1))) / 2D))));
}, 2, "", true);
flk_1932 = Fn((V _arrowThis2227, int _argc2218, V o_2224, V C_2225, V r_2226, V _a2223, V[] _rest2219) => {
MC[] _mc2237 = _mc;
IC[] _ic2236 = _ic;
V P_2228 = default;
JsStrBuf d_2229 = null;
P_2228 = Arr();
{
double i_2230 = 0;
i_2230 = 0D;
while (true) {
if (!((i_2230 < 7D))) break;
double a_2232 = 0;
double rr_2233 = 0;
double x_2234 = 0;
double y_2235 = 0;
a_2232 = ((i_2230 * TAU_9) / 7D);
rr_2233 = (ToNum(r_2226) * (0.72 + (0.5 * ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(GetC(o_2224, "k", ref _ic2236[371])) * 7D) + i_2230))))))));
x_2234 = ((rr_2233 * FdLibm.Cos(a_2232)) * 1.32);
y_2235 = ((rr_2233 * FdLibm.Sin(a_2232)) * 0.74);
PushC(P_2228, ref _mc2237[253], Arr(((V)((ToNum(Add(GetI(C_2225, 0), ((V)((x_2234 * FdLibm.Cos(ToNum(GetC(o_2224, "rot", ref _ic2236[372])))))))) - (y_2235 * FdLibm.Sin(ToNum(GetC(o_2224, "rot", ref _ic2236[373]))))))), Add(Add(GetI(C_2225, 1), ((V)((x_2234 * FdLibm.Sin(ToNum(GetC(o_2224, "rot", ref _ic2236[374]))))))), ((V)((y_2235 * FdLibm.Cos(ToNum(GetC(o_2224, "rot", ref _ic2236[375])))))))));
i_2230++;
}
}
d_2229 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(pt_15, V.Undef, Call(M2_1931, V.Undef, GetI(P_2228, 6), GetI(P_2228, 0)))).End());
{
double i_2238 = 0;
i_2238 = 0D;
while (true) {
if (!((i_2238 < 7D))) break;
d_2229.S("Q").V(Call(pt_15, V.Undef, GetIdx(P_2228, i_2238))).S(" ").V(Call(pt_15, V.Undef, Call(M2_1931, V.Undef, GetIdx(P_2228, i_2238), GetIdx(P_2228, ((i_2238 + 1D) % 7D)))));
i_2238++;
}
}
return ((V)(string.Concat(d_2229.Str, "Z")));
return default;
}, 3, "", true);
fatL_1933 = Fn((V _arrowThis2249, int _argc2240, V o_2246, V C_2247, V r_2248, V _a2245, V[] _rest2241) => {
V q_2250 = default;
q_2250 = FnTup((V _arrowThis2259, int _argc2251, V x_2257, V y_2258, V _a2255, V _a2256, V[] _rest2252) => {
IC[] _ic2260 = _ic;
return new Tup(((V)((ToNum(Add(GetI(C_2247, 0), ((V)((ToNum(x_2257) * FdLibm.Cos(ToNum(GetC(o_2246, "rot", ref _ic2260[376])))))))) - (ToNum(y_2258) * FdLibm.Sin(ToNum(GetC(o_2246, "rot", ref _ic2260[377]))))))), Add(Add(GetI(C_2247, 1), ((V)((ToNum(x_2257) * FdLibm.Sin(ToNum(GetC(o_2246, "rot", ref _ic2260[378]))))))), ((V)((ToNum(y_2258) * FdLibm.Cos(ToNum(GetC(o_2246, "rot", ref _ic2260[379]))))))));
}, 2, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(pt_15, V.Undef, Call(q_2250, V.Undef, ((V)(((-0.75) * ToNum(r_2248)))), ((V)(((-0.2) * ToNum(r_2248))))))).S("Q").V(Call(pt_15, V.Undef, Call(q_2250, V.Undef, ((V)(0D)), ((V)((0.12 * ToNum(r_2248))))))).S(" ").V(Call(pt_15, V.Undef, Call(q_2250, V.Undef, ((V)((0.72 * ToNum(r_2248)))), ((V)(((-0.14) * ToNum(r_2248))))))).S("M").V(Call(pt_15, V.Undef, Call(q_2250, V.Undef, ((V)(((-0.55) * ToNum(r_2248)))), ((V)((0.22 * ToNum(r_2248))))))).S("Q").V(Call(pt_15, V.Undef, Call(q_2250, V.Undef, ((V)(0D)), ((V)((0.5 * ToNum(r_2248))))))).S(" ").V(Call(pt_15, V.Undef, Call(q_2250, V.Undef, ((V)((0.5 * ToNum(r_2248)))), ((V)((0.26 * ToNum(r_2248))))))).End()));
return default;
}, 3, "", true);
Call(set_1906, V.Undef, GetC(B_1903, "shd", ref _ic1937[380]), ((V)("d")), Call(ellD_20, V.Undef, Call(P3_1905, V.Undef, ((V)(50D)), ((V)(20D)), ((V)(0D))), ((V)((((8.6 * ToNum(kS_1930)) * Max(0.35, System.Math.Abs(ToNum(GetC(D_1904, "front", ref _ic1937[381]))))) + (2.2 * ToNum(kS_1930))))), ((V)((1.7 * ToNum(kS_1930)))), ((V)(0D))));
InvokeC(SN_45, "order", ref _mc1938[257], GetC(B_1903, "SAL", ref _ic1937[382]), InvokeC(InvokeC(GetC(B_1903, "FK", ref _ic1937[397]), "map", ref _mc1938[255], Fn((V _arrowThis2278, int _argc2271, V o_2277, V _a2274, V _a2275, V _a2276, V[] _rest2272) => {
MC[] _mc2285 = _mc;
IC[] _ic2284 = _ic;
double up_2279 = 0;
V x_2280 = default;
double y_2281 = 0;
V C_2282 = default;
double r_2283 = 0;
up_2279 = (ToNum(umeV_1908) * (5D + (3D * ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(GetC(o_2277, "k", ref _ic2284[385])) * 5.3))))))));
x_2280 = Add(GetC(o_2277, "x", ref _ic2284[386]), ((V)((((ToNum(GetC(o_2277, "x", ref _ic2284[387])) - 50D) * 0.18) * ToNum(umeV_1908)))));
y_2281 = (ToNum(GetC(o_2277, "y", ref _ic2284[388])) - up_2279);
C_2282 = Call(P3_1905, V.Undef, x_2280, ((V)(y_2281)), GetC(o_2277, "z", ref _ic2284[389]));
r_2283 = (ToNum(GetC(o_2277, "r", ref _ic2284[390])) * ToNum(kS_1930));
Call(set_1906, V.Undef, GetC(o_2277, "b", ref _ic2284[391]), ((V)("d")), Call(flk_1932, V.Undef, o_2277, C_2282, ((V)(r_2283))));
if (Truthy(GetC(o_2277, "f", ref _ic2284[392]))) {
Call(set_1906, V.Undef, GetC(o_2277, "f", ref _ic2284[393]), ((V)("d")), Call(fatL_1933, V.Undef, o_2277, C_2282, ((V)(r_2283))));
}
return Lit(ref _sh[57], _ln[57], ((V)(JsStrBuf.Begin().S("f").V(GetC(o_2277, "k", ref _ic2284[394])).End())), GetC(o_2277, "g", ref _ic2284[395]), InvokeC(D_1904, "Z3", ref _mc2285[254], x_2280, ((V)(y_2281)), GetC(o_2277, "z", ref _ic2284[396])));
return default;
}, 1, "", true)), "sort", ref _mc1938[256], Fn((V _arrowThis2269, int _argc2261, V a_2267, V b_2268, V _a2265, V _a2266, V[] _rest2262) => {
IC[] _ic2270 = _ic;
return ((V)((ToNum(GetC(a_2267, "z", ref _ic2270[383])) - ToNum(GetC(b_2268, "z", ref _ic2270[384])))));
}, 2, "", true)));
return default;
}, 2, "draw", false)).V, ref _ic52[398]);
slabD_49 = Fn((V _arrowThis2297, int _argc2286, V D_2292, V Q_2293, V zf_2294, V zb_2295, V[] _rest2287) => {
MC[] _mc2311 = _mc;
IC[] _ic2301 = _ic;
V F_2298 = default;
V K_2299 = default;
V d_2300 = default;
V W_2296 = default;
W_2296 = (_argc2286 > 4 ? _rest2287[0] : V.Undef);
W_2296 = (W_2296 is var _t2302 && Truthy(_t2302) ? _t2302 : GetC(D_2292, "P3", ref _ic2301[399]));
F_2298 = InvokeC(Q_2293, "map", ref _mc2311[258], Fn((V _arrowThis2310, int _argc2303, V p_2309, V _a2306, V _a2307, V _a2308, V[] _rest2304) => {
return Call(W_2296, V.Undef, GetI(p_2309, 0), GetI(p_2309, 1), zf_2294);
}, 1, "", true));
K_2299 = InvokeC(Q_2293, "map", ref _mc2311[259], Fn((V _arrowThis2319, int _argc2312, V p_2318, V _a2315, V _a2316, V _a2317, V[] _rest2313) => {
return Call(W_2296, V.Undef, GetI(p_2318, 0), GetI(p_2318, 1), zb_2295);
}, 1, "", true));
d_2300 = Add(Call(polyW_18, V.Undef, F_2298), Call(polyW_18, V.Undef, K_2299));
{
double i_2320 = 0;
i_2320 = 0D;
while (true) {
if (!(Lt(((V)(i_2320)), GetLen(Q_2293)))) break;
double j_2322 = 0;
j_2322 = ((i_2320 + 1D) % ToNum(GetLen(Q_2293)));
d_2300 = Add(d_2300, Call(polyW_18, V.Undef, Arr(GetIdx(F_2298, i_2320), GetIdx(F_2298, j_2322), GetIdx(K_2299, j_2322), GetIdx(K_2299, i_2320))));
i_2320++;
}
}
return d_2300;
return default;
}, 5, "", true);
SetC(GetC(SN_45, "h", ref _ic52[400]), "slabD", slabD_49, ref _ic52[401]);
PEf_50 = Fn((V _arrowThis2332, int _argc2323, V D_2329, V EL_2330, V rT_2331, V _a2328, V[] _rest2324) => {
return FnTup((V _arrowThis2342, int _argc2333, V x_2339, V y_2340, V z_2341, V _a2338, V[] _rest2334) => {
MC[] _mc2344 = _mc;
V p_2343 = default;
p_2343 = InvokeC(D_2329, "P3", ref _mc2344[260], x_2339, y_2340, z_2341);
return new Tup(GetI(p_2343, 0), Add(GetI(p_2343, 1), ((V)((ToNum(EL_2330) * (ToNum(InvokeC(D_2329, "Z3", ref _mc2344[261], x_2339, y_2340, z_2341)) - ToNum(Call(rT_2331, V.Undef, y_2340))))))));
return default;
}, 3, "", true);
}, 3, "", true);
SetC(MODELS_44, "toco", NewObj(2).Put("setup", Fn((V _self2345, int _argc2346, V S_2352, V _a2349, V _a2350, V _a2351, V[] _rest2347) => {
MC[] _mc2371 = _mc;
IC[] _ic2415 = _ic;
V sk_2353 = default;
V O_2354 = default;
double th_2355 = 0;
double W0_2356 = 0;
V Wy_2357 = default;
V lt_2358 = default;
V mt_2359 = default;
V LF_2360 = default;
V MF_2361 = default;
V SG_2362 = default;
V back_2363 = default;
V FG_2364 = default;
V F_2365 = default;
V add_2366 = default;
V sp_2367 = default;
V hl_2368 = default;
if (_self2345.IsNullish) _self2345 = GlobalV;
{ V _t2369 = S_2352;
if (_t2369.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2369));
{ V _t2370 = Get(_t2369, "sk");
sk_2353 = _t2370; } }
O_2354 = InvokeC(S_2352, "outline", ref _mc2371[262], sk_2353, ((V)(64D)));
th_2355 = 1.5;
W0_2356 = 9.5;
Wy_2357 = Fn((V _arrowThis2379, int _argc2372, V y_2378, V _a2375, V _a2376, V _a2377, V[] _rest2373) => {
return ((V)((W0_2356 * Pow(H408(((87.5 - ToNum(y_2378)) / 45.5), 0D, 1D), 0.85))));
}, 1, "", true);
lt_2358 = GetI(InvokeC(S_2352, "hide", ref _mc2371[267], Fn((V _arrowThis2387, int _argc2380, V q_2386, V _a2383, V _a2384, V _a2385, V[] _rest2381) => {
MC[] _mc2389 = _mc;
IC[] _ic2388 = _ic;
return (((GetC(q_2386, "inBody", ref _ic2388[402]) is var _t2390 && !Truthy(_t2390) ? _t2390 : InvokeC(NewRegExp(RX2, "^url", ""), "test", ref _mc2389[264], InvokeC(S_2352, "f", ref _mc2389[263], q_2386))) is var _t2391 && !Truthy(_t2391) ? _t2391 : (SEqS(GetC(q_2386, "tag", ref _ic2388[403]), "path") ? V.True : V.False)) is var _t2392 && !Truthy(_t2392) ? _t2392 : InvokeC(NewRegExp(RX4, "^M12\\.00 88", ""), "test", ref _mc2389[266], InvokeC(S_2352, "d", ref _mc2389[265], q_2386)));
}, 1, "", true)), 0);
mt_2359 = GetI(InvokeC(S_2352, "hide", ref _mc2371[270], Fn((V _arrowThis2400, int _argc2393, V q_2399, V _a2396, V _a2397, V _a2398, V[] _rest2394) => {
MC[] _mc2402 = _mc;
IC[] _ic2401 = _ic;
return (GetC(q_2399, "inBody", ref _ic2401[404]) is var _t2403 && !Truthy(_t2403) ? _t2403 : InvokeC(NewRegExp(RX5, "^M11\\.50 88", ""), "test", ref _mc2402[269], InvokeC(S_2352, "d", ref _mc2402[268], q_2399)));
}, 1, "", true)), 0);
InvokeC(S_2352, "hide", ref _mc2371[274], Fn((V _arrowThis2411, int _argc2404, V q_2410, V _a2407, V _a2408, V _a2409, V[] _rest2405) => {
MC[] _mc2413 = _mc;
IC[] _ic2412 = _ic;
return (GetC(q_2410, "inBody", ref _ic2412[405]) is var _t2414 && !Truthy(_t2414) ? _t2414 : ((((SEqS(GetC(q_2410, "tag", ref _ic2412[406]), "rect") || SEqS(InvokeC(S_2352, "s", ref _mc2413[271], q_2410), "#ffb02e")) || SEqS(InvokeC(S_2352, "f", ref _mc2413[272], q_2410), "#d9952a")) || SEqS(InvokeC(S_2352, "s", ref _mc2413[273], q_2410), "#fff6cf")) ? V.True : V.False));
}, 1, "", true));
LF_2360 = (Truthy(lt_2358) ? InvokeC(S_2352, "f", ref _mc2371[275], lt_2358) : ((V)("#86d24e")));
MF_2361 = (Truthy(mt_2359) ? InvokeC(S_2352, "f", ref _mc2371[276], mt_2359) : ((V)("#8a4526")));
SG_2362 = InvokeC(S_2352, "g", ref _mc2371[277], GetC(S_2352, "par", ref _ic2415[407]), GetC(sk_2353, "e", ref _ic2415[408]));
InvokeC(SG_2362, "appendChild", ref _mc2371[278], GetC(sk_2353, "e", ref _ic2415[409]));
back_2363 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[58], _ln[58], InvokeC(S_2352, "f", ref _mc2371[279], sk_2353)), SG_2362, GetC(sk_2353, "e", ref _ic2415[410]));
FG_2364 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, SG_2362, GetC(sk_2353, "e", ref _ic2415[411]));
F_2365 = Arr();
add_2366 = Fn((V _arrowThis2427, int _argc2416, V a_2422, V kind_2423, V dz_2424, V r_2425, V[] _rest2417) => {
MC[] _mc2428 = _mc;
V id_2426 = default;
id_2426 = (_argc2416 > 4 ? _rest2417[0] : V.Undef);
return PushC(F_2365, ref _mc2428[280], Lit(ref _sh[63], _ln[63], a_2422, kind_2423, dz_2424, r_2425, Add(kind_2423, GetLen(F_2365)), Call(el_14, V.Undef, ((V)("path")), (SEqS(kind_2423, "l") ? Lit(ref _sh[59], _ln[59], LF_2360, ((V)("#4d9a2a")), ((V)(0.45)), ((V)(0.55))) : (SEqS(kind_2423, "m") ? Lit(ref _sh[60], _ln[60], MF_2361) : (SEqS(kind_2423, "t") ? Lit(ref _sh[61], _ln[61], ((V)("#ff5a4a"))) : Lit(ref _sh[62], _ln[62], ((V)("none")), ((V)("#ffb02e")), ((V)(1.5)), ((V)("round")))))), FG_2364)));
}, 5, "", true);
{
double i_2429 = 0;
i_2429 = 0D;
while (true) {
if (!((i_2429 < 13D))) break;
Call(add_2366, V.Undef, ((V)((0.08 + (i_2429 * 0.07)))), ((V)("m")), ((V)(((NumTruthy((i_2429 % 2D)) ? 1D : (-1D)) * 0.3))), ((V)(3.6)));
i_2429++;
}
}
{
double i_2431 = 0;
i_2431 = 0D;
while (true) {
if (!((i_2431 < 30D))) break;
Call(add_2366, V.Undef, ((V)((0.025 + (i_2431 * 0.0328)))), ((V)("l")), GetIdx(Arr(((V)((-0.45))), ((V)(0.1)), ((V)(0.5)), ((V)((-0.1))), ((V)(0.35)), ((V)((-0.35)))), (i_2431 % 6D)), ((V)((3.3 + ((i_2431 % 3D) * 0.45)))));
i_2431++;
}
}
InvokeC(Arr(Arr(((V)(0.16)), ((V)(0.2))), Arr(((V)(0.36)), ((V)((-0.3)))), Arr(((V)(0.62)), ((V)(0.3))), Arr(((V)(0.84)), ((V)((-0.2))))), "forEach", ref _mc2371[281], Fn((V _arrowThis2444, int _argc2433, V _a2435, V _a2436, V _a2437, V _a2438, V[] _rest2434) => {
V a_2441 = default;
V dz_2443 = default;
{ V _t2439 = ListOf(_a2435);
{ V _t2440 = GetIdx(_t2439, 0D);
a_2441 = _t2440; }
{ V _t2442 = GetIdx(_t2439, 1D);
dz_2443 = _t2442; }
}
return Call(add_2366, V.Undef, a_2441, ((V)("t")), dz_2443, ((V)(2.7)));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(0.24)), ((V)(0.1))), Arr(((V)(0.5)), ((V)((-0.2)))), Arr(((V)(0.7)), ((V)(0.25))), Arr(((V)(0.92)), ((V)(0D)))), "forEach", ref _mc2371[282], Fn((V _arrowThis2456, int _argc2445, V _a2447, V _a2448, V _a2449, V _a2450, V[] _rest2446) => {
V a_2453 = default;
V dz_2455 = default;
{ V _t2451 = ListOf(_a2447);
{ V _t2452 = GetIdx(_t2451, 0D);
a_2453 = _t2452; }
{ V _t2454 = GetIdx(_t2451, 1D);
dz_2455 = _t2454; }
}
return Call(add_2366, V.Undef, a_2453, ((V)("c")), dz_2455, ((V)(2.4)));
}, 1, "", true));
sp_2367 = InvokeC(S_2352, "path", ref _mc2371[283], Lit(ref _sh[64], _ln[64], ((V)("#d9952a")), ((V)(0.5))));
hl_2368 = InvokeC(S_2352, "path", ref _mc2371[284], Lit(ref _sh[65], _ln[65], ((V)("none")), ((V)("#fff6cf")), ((V)(1.2)), ((V)(0.7)), ((V)("round"))));
return Lit(ref _sh[66], _ln[66], O_2354, ((V)(th_2355)), Wy_2357, SG_2362, back_2363, FG_2364, F_2365, sp_2367, hl_2368, ((V)(1D)), ((V)(38D)), ((V)(44D)), ((V)(86D)), Fn((V _arrowThis2464, int _argc2457, V y_2463, V _a2460, V _a2461, V _a2462, V[] _rest2458) => {
return Call(halfW_39, V.Undef, O_2354, y_2463);
}, 1, "rT", true), Fn((V _arrowThis2473, int _argc2465, V x_2471, V y_2472, V _a2469, V _a2470, V[] _rest2466) => {
return Add(Call(Wy_2357, V.Undef, y_2472), ((V)(th_2355)));
}, 2, "zAt", true), Fn((V _arrowThis2482, int _argc2474, V dx_2480, V dy_2481, V _a2478, V _a2479, V[] _rest2475) => {
IC[] _ic2483 = _ic;
return Add(Add(Call(Wy_2357, V.Undef, Add(GetC(S_2352, "HY", ref _ic2483[412]), dy_2481)), ((V)(th_2355))), ((V)(0.3)));
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self2484, int _argc2485, V B_2491, V D_2492, V _a2489, V _a2490, V[] _rest2486) => {
MC[] _mc2510 = _mc;
IC[] _ic2520 = _ic;
V P3_2493 = default;
V Z3_2494 = default;
V set_2495 = default;
V snap_2496 = default;
double k_2497 = 0;
V W_2498 = default;
V th_2499 = default;
V fr_2500 = default;
V sh_2501 = default;
V L_2502 = default;
double s_2503 = 0;
V SP_2504 = default;
V hp_2505 = default;
if (_self2484.IsNullish) _self2484 = GlobalV;
{ V _t2506 = D_2492;
if (_t2506.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2506));
{ V _t2507 = Get(_t2506, "P3");
P3_2493 = _t2507; }
{ V _t2508 = Get(_t2506, "Z3");
Z3_2494 = _t2508; }
{ V _t2509 = Get(_t2506, "set");
set_2495 = _t2509; } }
snap_2496 = Call(clamp_12, V.Undef, InvokeC(D_2492, "bv", ref _mc2510[286], ((V)("snap"))), ((V)((-0.8))), ((V)(1.6)));
k_2497 = (1D + (ToNum(snap_2496) * 0.6));
W_2498 = Fn((V _arrowThis2518, int _argc2511, V y_2517, V _a2514, V _a2515, V _a2516, V[] _rest2512) => {
MC[] _mc2519 = _mc;
return ((V)((ToNum(InvokeC(B_2491, "Wy", ref _mc2519[287], y_2517)) * k_2497)));
}, 1, "", true);
th_2499 = GetC(B_2491, "th", ref _ic2520[413]);
fr_2500 = (GeN(GetC(D_2492, "front", ref _ic2520[414]), 0D) ? V.True : V.False);
sh_2501 = Fn((V _arrowThis2528, int _argc2521, V sg_2527, V _a2524, V _a2525, V _a2526, V[] _rest2522) => {
MC[] _mc2541 = _mc;
IC[] _ic2540 = _ic;
V o_2529 = default;
o_2529 = Arr();
InvokeC(GetC(B_2491, "O", ref _ic2540[415]), "forEach", ref _mc2541[290], Fn((V _arrowThis2537, int _argc2530, V p_2536, V _a2533, V _a2534, V _a2535, V[] _rest2531) => {
MC[] _mc2539 = _mc;
V z_2538 = default;
z_2538 = Call(W_2498, V.Undef, GetI(p_2536, 1));
PushC(o_2529, ref _mc2539[288], Call(P3_2493, V.Undef, GetI(p_2536, 0), GetI(p_2536, 1), ((V)((ToNum(sg_2527) * ToNum(z_2538))))));
PushC(o_2529, ref _mc2539[289], Call(P3_2493, V.Undef, GetI(p_2536, 0), GetI(p_2536, 1), ((V)((ToNum(sg_2527) * ToNum(Add(z_2538, th_2499)))))));
return default;
}, 1, "", true));
return InvokeC(D_2492, "hull", ref _mc2541[291], o_2529);
return default;
}, 1, "", true);
SetC(B_2491, "d", Call(sh_2501, V.Undef, ((V)(1D))), ref _ic2520[416]);
Call(set_2495, V.Undef, GetC(B_2491, "back", ref _ic2520[417]), ((V)("d")), Call(sh_2501, V.Undef, ((V)((-1D)))));
L_2502 = InvokeC(InvokeC(GetC(B_2491, "F", ref _ic2520[440]), "map", ref _mc2510[292], Fn((V _arrowThis2560, int _argc2552, V o_2558, V i_2559, V _a2556, V _a2557, V[] _rest2553) => {
IC[] _ic2569 = _ic;
double a_2561 = 0;
double @out_2562 = 0;
double wob_2563 = 0;
double x_2564 = 0;
double y_2565 = 0;
double z_2566 = 0;
V C_2567 = default;
double r_2568 = 0;
a_2561 = (System.Math.PI * (1D - ToNum(GetC(o_2558, "a", ref _ic2569[420]))));
@out_2562 = (SEqS(GetC(o_2558, "kind", ref _ic2569[424]), "l") ? (1.8 + ((ToNum(GetC(o_2558, "r", ref _ic2569[421])) - 3.3) * 1.4)) : (SEqS(GetC(o_2558, "kind", ref _ic2569[423]), "m") ? 1.2 : (SEqS(GetC(o_2558, "kind", ref _ic2569[422]), "t") ? 3.4 : 4.2)));
wob_2563 = ((FdLibm.Sin(((ToNum(GetC(D_2492, "ts", ref _ic2569[425])) * 3D) + (ToNum(i_2559) * 1.7))) * 0.4) + ((ToNum(snap_2496) * FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_2492, "ts", ref _ic2569[426])) * 18D))), i_2559)))) * 0.8));
x_2564 = ((50D + ((38D + @out_2562) * FdLibm.Cos(a_2561))) + (ToNum(GetC(D_2492, "ox", ref _ic2569[427])) * 0.15));
y_2565 = ((86D - (((44D + @out_2562) + wob_2563) * FdLibm.Sin(a_2561))) - (ToNum(GetC(D_2492, "oy", ref _ic2569[428])) * 0.25));
z_2566 = ((ToNum(GetC(o_2558, "dz", ref _ic2569[429])) * ToNum(Call(W_2498, V.Undef, ((V)(y_2565))))) * 1.6);
C_2567 = Call(P3_2493, V.Undef, ((V)(x_2564)), ((V)(y_2565)), ((V)(z_2566)));
r_2568 = ((ToNum(GetC(o_2558, "r", ref _ic2569[430])) * ToNum(GetC(D_2492, "kS", ref _ic2569[431]))) * (SEqS(GetC(o_2558, "kind", ref _ic2569[432]), "l") ? (1D + H408((ToNum(Call(W_2498, V.Undef, ((V)(y_2565)))) / 14D), 0D, 0.4)) : 1D));
if (SEqS(GetC(o_2558, "kind", ref _ic2569[433]), "c")) {
Tup t_2570 = default;
t_2570 = new Tup(((V)(FdLibm.Cos((a_2561 + 1.2)))), ((V)((-FdLibm.Sin((a_2561 + 1.2))))));
Call(set_2495, V.Undef, GetC(o_2558, "e", ref _ic2569[434]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(pt_15, V.Undef, Arr(((V)((ToNum(GetI(C_2567, 0)) - (ToNum(t_2570.Get(0)) * r_2568)))), ((V)((ToNum(GetI(C_2567, 1)) - (ToNum(t_2570.Get(1)) * r_2568))))))).S("L").V(Call(pt_15, V.Undef, Arr(Add(GetI(C_2567, 0), ((V)((ToNum(t_2570.Get(0)) * r_2568)))), Add(GetI(C_2567, 1), ((V)((ToNum(t_2570.Get(1)) * r_2568))))))).End())));
} else {
if (SEqS(GetC(o_2558, "kind", ref _ic2569[435]), "t")) {
Call(set_2495, V.Undef, GetC(o_2558, "e", ref _ic2569[436]), ((V)("d")), Call(ellD_20, V.Undef, C_2567, ((V)(r_2568)), ((V)((r_2568 * 0.9))), ((V)((-a_2561)))));
} else {
Call(set_2495, V.Undef, GetC(o_2558, "e", ref _ic2569[437]), ((V)("d")), Call(circD_19, V.Undef, C_2567, ((V)(r_2568))));
}
}
return Lit(ref _sh[67], _ln[67], GetC(o_2558, "id", ref _ic2569[438]), GetC(o_2558, "e", ref _ic2569[439]), Call(Z3_2494, V.Undef, ((V)(x_2564)), ((V)(y_2565)), ((V)(z_2566))));
return default;
}, 2, "", true)), "sort", ref _mc2510[293], Fn((V _arrowThis2550, int _argc2542, V a_2548, V b_2549, V _a2546, V _a2547, V[] _rest2543) => {
IC[] _ic2551 = _ic;
return ((V)((ToNum(GetC(a_2548, "z", ref _ic2551[418])) - ToNum(GetC(b_2549, "z", ref _ic2551[419])))));
}, 2, "", true));
InvokeC(SN_45, "order", ref _mc2510[294], GetC(B_2491, "FG", ref _ic2520[441]), L_2502);
s_2503 = (Truthy(fr_2500) ? 1D : (-1D));
SP_2504 = Arr(Arr(((V)(24D)), ((V)(78D))), Arr(((V)(76D)), ((V)(79D))), Arr(((V)(31D)), ((V)(84D))), Arr(((V)(69D)), ((V)(84D))), Arr(((V)(22D)), ((V)(64D))), Arr(((V)(78D)), ((V)(63D))), Arr(((V)(36D)), ((V)(49D))), Arr(((V)(64D)), ((V)(48D))), Arr(((V)(45D)), ((V)(70D))), Arr(((V)(57D)), ((V)(77D))));
Call(set_2495, V.Undef, GetC(B_2491, "sp", ref _ic2520[442]), ((V)("d")), InvokeC(InvokeC(SP_2504, "map", ref _mc2510[295], Fn((V _arrowThis2582, int _argc2571, V _a2573, V _a2574, V _a2575, V _a2576, V[] _rest2572) => {
IC[] _ic2583 = _ic;
V x_2579 = default;
V y_2581 = default;
{ V _t2577 = ListOf(_a2573);
{ V _t2578 = GetIdx(_t2577, 0D);
x_2579 = _t2578; }
{ V _t2580 = GetIdx(_t2577, 1D);
y_2581 = _t2580; }
}
return Call(circD_19, V.Undef, Call(P3_2493, V.Undef, x_2579, y_2581, ((V)((s_2503 * ToNum(Add(Add(Call(W_2498, V.Undef, y_2581), th_2499), ((V)(0.1)))))))), ((V)((0.8 * ToNum(GetC(D_2492, "kS", ref _ic2583[443]))))));
}, 1, "", true)), "join", ref _mc2510[296], ((V)(""))));
hp_2505 = Arr();
{
double i_2584 = 0;
i_2584 = 0D;
while (true) {
if (!((i_2584 <= 24D))) break;
double a_2586 = 0;
double x_2587 = 0;
double y_2588 = 0;
a_2586 = ((System.Math.PI * i_2584) / 24D);
x_2587 = (50D + (33.5 * FdLibm.Cos(a_2586)));
y_2588 = (86D - (39.5 * FdLibm.Sin(a_2586)));
PushC(hp_2505, ref _mc2510[297], Call(P3_2493, V.Undef, ((V)(x_2587)), ((V)(y_2588)), ((V)((s_2503 * ToNum(Add(Add(Call(W_2498, V.Undef, ((V)(y_2588))), th_2499), ((V)(0.15)))))))));
i_2584++;
}
}
Call(set_2495, V.Undef, GetC(B_2491, "hl", ref _ic2520[444]), ((V)("d")), Call(runs_21, V.Undef, hp_2505, InvokeC(hp_2505, "map", ref _mc2510[298], Fn((V _arrowThis2595, int _argc2589, V _a2591, V _a2592, V _a2593, V _a2594, V[] _rest2590) => {
return (true ? V.True : V.False);
}, 0, "", true))));
InvokeC(SN_45, "order", ref _mc2510[299], GetC(B_2491, "SG", ref _ic2520[445]), (Truthy(fr_2500) ? Arr(Lit(ref _sh[68], _ln[68], ((V)("b")), GetC(B_2491, "back", ref _ic2520[446])), Lit(ref _sh[69], _ln[69], ((V)("f")), GetC(B_2491, "FG", ref _ic2520[447])), Lit(ref _sh[70], _ln[70], ((V)("s")), GetC(GetC(GetC(B_2491, "S", ref _ic2520[448]), "sk", ref _ic2520[449]), "e", ref _ic2520[450]))) : Arr(Lit(ref _sh[71], _ln[71], ((V)("s")), GetC(GetC(GetC(B_2491, "S", ref _ic2520[451]), "sk", ref _ic2520[452]), "e", ref _ic2520[453])), Lit(ref _sh[72], _ln[72], ((V)("f")), GetC(B_2491, "FG", ref _ic2520[454])), Lit(ref _sh[73], _ln[73], ((V)("b")), GetC(B_2491, "back", ref _ic2520[455])))));
return default;
}, 2, "draw", false)).V, ref _ic52[456]);
SetC(MODELS_44, "churro", NewObj(2).Put("setup", Fn((V _self2596, int _argc2597, V S_2603, V _a2600, V _a2601, V _a2602, V[] _rest2598) => {
MC[] _mc2625 = _mc;
V sk_2604 = default;
V O_2605 = default;
V rT_2606 = default;
V ch_2607 = default;
V CF_2608 = default;
V sh_2609 = default;
V gv_2610 = default;
V cr_2611 = default;
V sug_2612 = default;
V dz_2613 = default;
V dzh_2614 = default;
V cap_2615 = default;
V cg_2616 = default;
V cg2_2617 = default;
V SU_2618 = default;
V DR_2619 = default;
V yd_2620 = default;
V DZ_2621 = default;
V pre_2622 = default;
if (_self2596.IsNullish) _self2596 = GlobalV;
{ V _t2623 = S_2603;
if (_t2623.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2623));
{ V _t2624 = Get(_t2623, "sk");
sk_2604 = _t2624; } }
O_2605 = InvokeC(S_2603, "outline", ref _mc2625[300], sk_2604, ((V)(64D)));
rT_2606 = Fn((V _arrowThis2633, int _argc2626, V y_2632, V _a2629, V _a2630, V _a2631, V[] _rest2627) => {
return Call(halfW_39, V.Undef, O_2605, Call(clamp_12, V.Undef, y_2632, ((V)(12.2)), ((V)(86.8))));
}, 1, "", true);
ch_2607 = GetI(InvokeC(S_2603, "hide", ref _mc2625[303], Fn((V _arrowThis2641, int _argc2634, V q_2640, V _a2637, V _a2638, V _a2639, V[] _rest2635) => {
MC[] _mc2643 = _mc;
IC[] _ic2642 = _ic;
return (GetC(q_2640, "inBody", ref _ic2642[457]) is var _t2644 && !Truthy(_t2644) ? _t2644 : InvokeC(NewRegExp(RX6, "^M29 \\d+ L29 22", ""), "test", ref _mc2643[302], InvokeC(S_2603, "d", ref _mc2643[301], q_2640)));
}, 1, "", true)), 0);
CF_2608 = (Truthy(ch_2607) ? InvokeC(S_2603, "f", ref _mc2625[304], ch_2607) : ((V)("#5e3620")));
InvokeC(S_2603, "hide", ref _mc2625[311], Fn((V _arrowThis2652, int _argc2645, V q_2651, V _a2648, V _a2649, V _a2650, V[] _rest2646) => {
MC[] _mc2654 = _mc;
IC[] _ic2653 = _ic;
return (GetC(q_2651, "inBody", ref _ic2653[458]) is var _t2660 && !Truthy(_t2660) ? _t2660 : (((((InvokeC(S_2603, "dk", ref _mc2654[305], q_2651, ((V)("dz"))) is var _t2655 && Truthy(_t2655) ? _t2655 : (SEqS(InvokeC(S_2603, "s", ref _mc2654[306], q_2651), "#9a5420") ? V.True : V.False)) is var _t2656 && Truthy(_t2656) ? _t2656 : (SEqS(InvokeC(S_2603, "s", ref _mc2654[307], q_2651), "#ffe8c0") ? V.True : V.False)) is var _t2657 && Truthy(_t2657) ? _t2657 : (SEqS(InvokeC(S_2603, "s", ref _mc2654[308], q_2651), "#b8865e") ? V.True : V.False)) is var _t2658 && Truthy(_t2658) ? _t2658 : (SEqS(InvokeC(S_2603, "s", ref _mc2654[309], q_2651), "#a87652") ? V.True : V.False)) is var _t2659 && Truthy(_t2659) ? _t2659 : ((SEqS(GetC(q_2651, "tag", ref _ic2653[459]), "circle") && SEqS(InvokeC(S_2603, "f", ref _mc2654[310], q_2651), "#ffffff")) ? V.True : V.False)));
}, 1, "", true));
sh_2609 = InvokeC(S_2603, "path", ref _mc2625[313], Lit(ref _sh[74], _ln[74], InvokeC(S_2603, "lgrad", ref _mc2625[312], ((V)("crsh")), Arr(Arr(((V)(0D)), ((V)("#6a3410")), ((V)(0.38))), Arr(((V)(0.16)), ((V)("#6a3410")), ((V)(0.08))), Arr(((V)(0.32)), ((V)("#fff2d0")), ((V)(0.34))), Arr(((V)(0.48)), ((V)("#fff2d0")), ((V)(0D))), Arr(((V)(0.78)), ((V)("#4a2008")), ((V)(0.06))), Arr(((V)(1D)), ((V)("#4a2008")), ((V)(0.42)))))));
gv_2610 = InvokeC(S_2603, "path", ref _mc2625[314], Lit(ref _sh[75], _ln[75], ((V)("none")), ((V)("#9a5420")), ((V)(1.1)), ((V)(0.55)), ((V)("round")), ((V)("round"))));
cr_2611 = InvokeC(S_2603, "path", ref _mc2625[315], Lit(ref _sh[76], _ln[76], ((V)("none")), ((V)("#ffe8c0")), ((V)(0.85)), ((V)(0.6)), ((V)("round")), ((V)("round"))));
sug_2612 = InvokeC(S_2603, "path", ref _mc2625[316], Lit(ref _sh[77], _ln[77], ((V)("#ffffff")), ((V)(0.9))));
dz_2613 = InvokeC(S_2603, "path", ref _mc2625[317], Lit(ref _sh[78], _ln[78], ((V)("none")), ((V)("#4e2c18")), ((V)(2.1)), ((V)("round")), ((V)("round"))));
dzh_2614 = InvokeC(S_2603, "path", ref _mc2625[318], Lit(ref _sh[79], _ln[79], ((V)("none")), ((V)("#9a6a48")), ((V)(0.6)), ((V)(0.8)), ((V)("round"))));
cap_2615 = InvokeC(S_2603, "path", ref _mc2625[319], Lit(ref _sh[80], _ln[80], CF_2608));
cg_2616 = InvokeC(S_2603, "path", ref _mc2625[320], Lit(ref _sh[81], _ln[81], ((V)("none")), ((V)("#b8865e")), ((V)(1.1)), ((V)(0.7)), ((V)("round"))));
cg2_2617 = InvokeC(S_2603, "path", ref _mc2625[321], Lit(ref _sh[82], _ln[82], ((V)("none")), ((V)("#a87652")), ((V)(1.2)), ((V)(0.55)), ((V)("round"))));
SU_2618 = InvokeC(Array_from(Lit(ref _sh[83], _ln[83], ((V)(30D))), FnTup((V _arrowThis2681, int _argc2673, V __2679, V i_2680, V _a2677, V _a2678, V[] _rest2674) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_2680) * 3.1))))) * TAU_9))), ((V)((46D + (ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_2680) * 7.7))))) * 38D)))));
}, 2, "", true)), "filter", ref _mc2625[322], Fn((V _arrowThis2672, int _argc2661, V _a2663, V _a2664, V _a2665, V _a2666, V[] _rest2662) => {
V f_2669 = default;
V y_2671 = default;
{ V _t2667 = ListOf(_a2663);
{ V _t2668 = GetIdx(_t2667, 0D);
f_2669 = _t2668; }
{ V _t2670 = GetIdx(_t2667, 1D);
y_2671 = _t2670; }
}
return (!((((System.Math.Abs(FdLibm.Atan2(FdLibm.Sin(ToNum(f_2669)), FdLibm.Cos(ToNum(f_2669)))) < 0.62) && GtN(y_2671, 41D)) && LtN(y_2671, 64D))) ? V.True : V.False);
}, 1, "", true));
DR_2619 = Arr(Arr(((V)(0D)), ((V)(6.5)), ((V)(0.17))), Arr(((V)(0.5)), ((V)(2.2)), ((V)(0.13))), Arr(((V)((-0.5))), ((V)(2.4)), ((V)(0.13))), Arr(((V)(0.98)), ((V)(9.5)), ((V)(0.15))), Arr(((V)((-0.98))), ((V)(10.5)), ((V)(0.15))), Arr(((V)(1.75)), ((V)(7D)), ((V)(0.16))), Arr(((V)((-1.8))), ((V)(8.5)), ((V)(0.14))), Arr(((V)(2.5)), ((V)(10D)), ((V)(0.15))), Arr(((V)((-2.55))), ((V)(6.5)), ((V)(0.16))), Arr(((V)(3.14)), ((V)(9D)), ((V)(0.17))));
yd_2620 = Fn((V _arrowThis2689, int _argc2682, V f_2688, V _a2685, V _a2686, V _a2687, V[] _rest2683) => {
MC[] _mc2706 = _mc;
double y_2690 = 0;
y_2690 = (37D + (1.2 * FdLibm.Sin(((5D * ToNum(f_2688)) + 0.7))));
InvokeC(DR_2619, "forEach", ref _mc2706[323], Fn((V _arrowThis2704, int _argc2691, V _a2693, V _a2694, V _a2695, V _a2696, V[] _rest2692) => {
double d_2705 = 0;
V c_2699 = default;
V L_2701 = default;
V w_2703 = default;
{ V _t2697 = ListOf(_a2693);
{ V _t2698 = GetIdx(_t2697, 0D);
c_2699 = _t2698; }
{ V _t2700 = GetIdx(_t2697, 1D);
L_2701 = _t2700; }
{ V _t2702 = GetIdx(_t2697, 2D);
w_2703 = _t2702; }
}
d_2705 = (FdLibm.Atan2(FdLibm.Sin((ToNum(f_2688) - ToNum(c_2699))), FdLibm.Cos((ToNum(f_2688) - ToNum(c_2699)))) / ToNum(w_2703));
if ((System.Math.Abs(d_2705) < 1D)) {
y_2690 = Max(y_2690, (37D + (ToNum(L_2701) * System.Math.Sqrt((1D - (d_2705 * d_2705))))));
}
return default;
}, 1, "", true));
return ((V)(y_2690));
return default;
}, 1, "", true);
DZ_2621 = Arr(Arr(((V)(67D)), ((V)(0.4)), ((V)(1.1))), Arr(((V)(75.2)), ((V)(2.3)), ((V)(4D))), Arr(((V)(83D)), ((V)(4.3)), ((V)(2.6))));
pre_2622 = Fn((V _arrowThis2714, int _argc2707, V P_2713, V _a2710, V _a2711, V _a2712, V[] _rest2708) => {
IC[] _ic2716 = _ic;
V c_2715 = default;
c_2715 = Call(clamp_12, V.Undef, (((V)(ToNum(GetC(P_2713, "cork", ref _ic2716[461])))) is var _t2718 && Truthy(_t2718) ? _t2718 : ((V)(0D))), ((V)((-1.2))), ((V)(1.2)));
return (Truthy(c_2715) ? Object_assign(NewObj(0).V, P_2713, Lit(ref _sh[84], _ln[84], Add((((V)(ToNum(GetC(P_2713, "spin", ref _ic2716[462])))) is var _t2719 && Truthy(_t2719) ? _t2719 : ((V)(0D))), ((V)((ToNum(c_2715) * 17D)))), Add((((V)(ToNum(GetC(P_2713, "hyaw", ref _ic2716[463])))) is var _t2720 && Truthy(_t2720) ? _t2720 : ((V)(0D))), ((V)((ToNum(c_2715) * 0.2)))))) : P_2713);
return default;
}, 1, "", true);
return Lit(ref _sh[85], _ln[85], O_2605, rT_2606, sh_2609, gv_2610, cr_2611, sug_2612, dz_2613, dzh_2614, cap_2615, cg_2616, cg2_2617, SU_2618, yd_2620, DZ_2621, pre_2622, ((V)(21D)), ((V)(22D)), ((V)(82D)), Fn((V _arrowThis2729, int _argc2721, V dx_2727, V dy_2728, V _a2725, V _a2726, V[] _rest2722) => {
IC[] _ic2731 = _ic;
V r_2730 = default;
r_2730 = Call(rT_2606, V.Undef, Add(GetC(S_2603, "HY", ref _ic2731[464]), dy_2728));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_2730) * ToNum(r_2730)) - (ToNum(dx_2727) * ToNum(dx_2727))))) + 0.3)));
return default;
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self2732, int _argc2733, V B_2739, V D_2740, V _a2737, V _a2738, V[] _rest2734) => {
MC[] _mc2759 = _mc;
IC[] _ic2758 = _ic;
V P3_2741 = default;
V set_2742 = default;
V rT_2743 = default;
V cork_2744 = default;
V P_2745 = default;
V vis_2746 = default;
V hp_2747 = default;
V fz_2748 = default;
V tw_2749 = default;
JsStrBuf gd_2750 = null;
JsStrBuf cd_2751 = null;
JsStrBuf zd_2752 = null;
JsStrBuf zh_2753 = null;
V A_2754 = default;
if (_self2732.IsNullish) _self2732 = GlobalV;
{ V _t2755 = D_2740;
if (_t2755.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2755));
{ V _t2756 = Get(_t2755, "P3");
P3_2741 = _t2756; }
{ V _t2757 = Get(_t2755, "set");
set_2742 = _t2757; } }
rT_2743 = GetC(B_2739, "rT", ref _ic2758[465]);
cork_2744 = Call(clamp_12, V.Undef, InvokeC(D_2740, "bv", ref _mc2759[325], ((V)("cork"))), ((V)((-1.2))), ((V)(1.2)));
P_2745 = Fn((V _arrowThis2769, int _argc2760, V f_2766, V y_2767, V k_2768, V _a2765, V[] _rest2761) => {
double r_2770 = 0;
r_2770 = (ToNum(Call(rT_2743, V.Undef, y_2767)) * ToNum((k_2768 is var _t2771 && Truthy(_t2771) ? _t2771 : ((V)(1D)))));
return Call(P3_2741, V.Undef, ((V)((50D + (r_2770 * FdLibm.Sin(ToNum(f_2766)))))), y_2767, ((V)((r_2770 * FdLibm.Cos(ToNum(f_2766))))));
return default;
}, 3, "", true);
vis_2746 = Fn((V _arrowThis2780, int _argc2772, V f_2778, V y_2779, V _a2776, V _a2777, V[] _rest2773) => {
V r_2781 = default;
r_2781 = Call(rT_2743, V.Undef, y_2779);
return (GtN(Invoke(D_2740, "facing", ((V)((50D + (ToNum(r_2781) * FdLibm.Sin(ToNum(f_2778)))))), y_2779, ((V)((ToNum(r_2781) * FdLibm.Cos(ToNum(f_2778))))), ((V)(FdLibm.Sin(ToNum(f_2778)))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(f_2778))))), 0.01) ? V.True : V.False);
return default;
}, 2, "", true);
hp_2747 = Arr();
{
double i_2782 = 0;
i_2782 = 0D;
while (true) {
if (!((i_2782 <= 18D))) break;
double y_2784 = 0;
y_2784 = (12.2 + ((74.6 * i_2782) / 18D));
{
double k_2785 = 0;
k_2785 = 0D;
while (true) {
if (!((k_2785 < 24D))) break;
PushC(hp_2747, ref _mc2759[326], Call(P_2745, V.Undef, ((V)(((k_2785 / 24D) * TAU_9))), ((V)(y_2784)), ((V)(1.02))));
k_2785++;
}
}
i_2782++;
}
}
SetC(B_2739, "d", InvokeC(D_2740, "hull", ref _mc2759[327], hp_2747), ref _ic2758[466]);
Call(set_2742, V.Undef, GetC(B_2739, "sh", ref _ic2758[467]), ((V)("d")), GetC(B_2739, "d", ref _ic2758[468]));
fz_2748 = Fn((V _arrowThis2795, int _argc2787, V f_2793, V y_2794, V _a2791, V _a2792, V[] _rest2788) => {
return ((((System.Math.Abs(FdLibm.Atan2(FdLibm.Sin(ToNum(f_2793)), FdLibm.Cos(ToNum(f_2793)))) < 0.6) && GtN(y_2794, 40D)) && LtN(y_2794, 66D)) ? V.True : V.False);
}, 2, "", true);
tw_2749 = Fn((V _arrowThis2803, int _argc2796, V y_2802, V _a2799, V _a2800, V _a2801, V[] _rest2797) => {
return ((V)((((ToNum(cork_2744) * 0.9) * (51D - ToNum(y_2802))) / 75D)));
}, 1, "", true);
gd_2750 = JsStrBuf.Local("");
cd_2751 = JsStrBuf.Local("");
{
double k_2804 = 0;
k_2804 = 0D;
while (true) {
if (!((k_2804 < 8D))) break;
V G_2806 = default;
V Go_2807 = default;
V C_2808 = default;
V Co_2809 = default;
G_2806 = Arr();
Go_2807 = Arr();
C_2808 = Arr();
Co_2809 = Arr();
{
double y_2810 = 0;
y_2810 = 39D;
while (true) {
if (!((y_2810 <= 85D))) break;
V fg_2812 = default;
V fc_2813 = default;
fg_2812 = Add(((V)((((k_2804 + 0.5) * TAU_9) / 8D))), Call(tw_2749, V.Undef, ((V)(y_2810))));
fc_2813 = Add(((V)(((k_2804 * TAU_9) / 8D))), Call(tw_2749, V.Undef, ((V)(y_2810))));
PushC(G_2806, ref _mc2759[328], Call(P_2745, V.Undef, fg_2812, ((V)(y_2810)), ((V)(0.985))));
PushC(Go_2807, ref _mc2759[329], (Call(vis_2746, V.Undef, fg_2812, ((V)(y_2810))) is var _t2814 && !Truthy(_t2814) ? _t2814 : (!(Truthy(Call(fz_2748, V.Undef, fg_2812, ((V)(y_2810))))) ? V.True : V.False)));
PushC(C_2808, ref _mc2759[330], Call(P_2745, V.Undef, fc_2813, ((V)(y_2810)), ((V)(1.01))));
PushC(Co_2809, ref _mc2759[331], (Call(vis_2746, V.Undef, fc_2813, ((V)(y_2810))) is var _t2815 && !Truthy(_t2815) ? _t2815 : (!(Truthy(Call(fz_2748, V.Undef, fc_2813, ((V)(y_2810))))) ? V.True : V.False)));
y_2810 = (y_2810 + 2D);
}
}
gd_2750.V(Call(runs_21, V.Undef, G_2806, Go_2807));
cd_2751.V(Call(runs_21, V.Undef, C_2808, Co_2809));
k_2804++;
}
}
Call(set_2742, V.Undef, GetC(B_2739, "gv", ref _ic2758[469]), ((V)("d")), (((V)(gd_2750.Str)) is var _t2816 && Truthy(_t2816) ? _t2816 : ((V)("M0 0"))));
Call(set_2742, V.Undef, GetC(B_2739, "cr", ref _ic2758[470]), ((V)("d")), (((V)(cd_2751.Str)) is var _t2817 && Truthy(_t2817) ? _t2817 : ((V)("M0 0"))));
Call(set_2742, V.Undef, GetC(B_2739, "sug", ref _ic2758[471]), ((V)("d")), (InvokeC(InvokeC(InvokeC(GetC(B_2739, "SU", ref _ic2758[473]), "filter", ref _mc2759[332], Fn((V _arrowThis2842, int _argc2831, V _a2833, V _a2834, V _a2835, V _a2836, V[] _rest2832) => {
V f_2839 = default;
V y_2841 = default;
{ V _t2837 = ListOf(_a2833);
{ V _t2838 = GetIdx(_t2837, 0D);
f_2839 = _t2838; }
{ V _t2840 = GetIdx(_t2837, 1D);
y_2841 = _t2840; }
}
return Call(vis_2746, V.Undef, Add(f_2839, Call(tw_2749, V.Undef, y_2841)), y_2841);
}, 1, "", true)), "map", ref _mc2759[333], Fn((V _arrowThis2829, int _argc2818, V _a2820, V _a2821, V _a2822, V _a2823, V[] _rest2819) => {
IC[] _ic2830 = _ic;
V f_2826 = default;
V y_2828 = default;
{ V _t2824 = ListOf(_a2820);
{ V _t2825 = GetIdx(_t2824, 0D);
f_2826 = _t2825; }
{ V _t2827 = GetIdx(_t2824, 1D);
y_2828 = _t2827; }
}
return Call(circD_19, V.Undef, Call(P_2745, V.Undef, Add(f_2826, Call(tw_2749, V.Undef, y_2828)), y_2828, ((V)(1.02))), ((V)((0.5 * ToNum(GetC(D_2740, "kS", ref _ic2830[472]))))));
}, 1, "", true)), "join", ref _mc2759[334], ((V)(""))) is var _t2843 && Truthy(_t2843) ? _t2843 : ((V)("M0 0"))));
zd_2752 = new JsStrBuf("");
zh_2753 = new JsStrBuf("");
InvokeC(GetC(B_2739, "DZ", ref _ic2758[474]), "forEach", ref _mc2759[339], Fn((V _arrowThis2857, int _argc2844, V _a2846, V _a2847, V _a2848, V _a2849, V[] _rest2845) => {
MC[] _mc2868 = _mc;
V Q_2858 = default;
V ok_2859 = default;
V Qh_2860 = default;
V okh_2861 = default;
V yc_2852 = default;
V p1_2854 = default;
V p2_2856 = default;
{ V _t2850 = ListOf(_a2846);
{ V _t2851 = GetIdx(_t2850, 0D);
yc_2852 = _t2851; }
{ V _t2853 = GetIdx(_t2850, 1D);
p1_2854 = _t2853; }
{ V _t2855 = GetIdx(_t2850, 2D);
p2_2856 = _t2855; }
}
Q_2858 = Arr();
ok_2859 = Arr();
Qh_2860 = Arr();
okh_2861 = Arr();
{
double k_2862 = 0;
k_2862 = 0D;
while (true) {
if (!((k_2862 <= 96D))) break;
double f_2864 = 0;
V y_2865 = default;
V ff_2866 = default;
V v_2867 = default;
f_2864 = ((k_2862 / 96D) * TAU_9);
y_2865 = Add(Add(yc_2852, ((V)((2.3 * FdLibm.Sin(ToNum(Add(((V)((3D * f_2864))), p1_2854))))))), ((V)((0.5 * FdLibm.Sin(ToNum(Add(((V)((7D * f_2864))), p2_2856)))))));
ff_2866 = Add(((V)(f_2864)), Call(tw_2749, V.Undef, y_2865));
v_2867 = Call(vis_2746, V.Undef, ff_2866, y_2865);
PushC(Q_2858, ref _mc2868[335], Call(P_2745, V.Undef, ff_2866, y_2865, ((V)(1.03))));
PushC(ok_2859, ref _mc2868[336], v_2867);
PushC(Qh_2860, ref _mc2868[337], Call(P_2745, V.Undef, ff_2866, ((V)((ToNum(y_2865) - 0.55))), ((V)(1.04))));
PushC(okh_2861, ref _mc2868[338], (v_2867 is var _t2869 && !Truthy(_t2869) ? _t2869 : ((FdLibm.Cos(ToNum(Add(Add(((V)((f_2864 * 3D))), p1_2854), ((V)(0.6))))) > 0.1) ? V.True : V.False)));
k_2862++;
}
}
zd_2752.V(Call(runs_21, V.Undef, Q_2858, ok_2859));
zh_2753.V(Call(runs_21, V.Undef, Qh_2860, okh_2861));
return default;
}, 1, "", true));
Call(set_2742, V.Undef, GetC(B_2739, "dz", ref _ic2758[475]), ((V)("d")), (((V)(zd_2752.Str)) is var _t2870 && Truthy(_t2870) ? _t2870 : ((V)("M0 0"))));
Call(set_2742, V.Undef, GetC(B_2739, "dzh", ref _ic2758[476]), ((V)("d")), (((V)(zh_2753.Str)) is var _t2871 && Truthy(_t2871) ? _t2871 : ((V)("M0 0"))));
A_2754 = InvokeC(GetC(SN_45, "h", ref _ic2758[477]), "frontArc", ref _mc2759[340], D_2740, ((V)(21D)), ((V)(40D)), ((V)(160D)));
if (GtN(GetLen(A_2754), 1D)) {
V t2_2872 = default;
V yd_2873 = default;
V Q_2874 = default;
V fb_2875 = default;
V fa_2876 = default;
t2_2872 = Call(tw_2749, V.Undef, ((V)(42D)));
yd_2873 = Fn((V _arrowThis2884, int _argc2877, V f_2883, V _a2880, V _a2881, V _a2882, V[] _rest2878) => {
MC[] _mc2885 = _mc;
return InvokeC(B_2739, "yd", ref _mc2885[341], ((V)((ToNum(f_2883) - ToNum(t2_2872)))));
}, 1, "", true);
Q_2874 = Arr();
InvokeC(A_2754, "forEach", ref _mc2759[343], Fn((V _arrowThis2893, int _argc2886, V f_2892, V _a2889, V _a2890, V _a2891, V[] _rest2887) => {
MC[] _mc2894 = _mc;
return PushC(Q_2874, ref _mc2894[342], Call(P_2745, V.Undef, f_2892, Call(yd_2873, V.Undef, f_2892), ((V)(1.035))));
}, 1, "", true));
fb_2875 = GetIdx(A_2754, (ToNum(GetLen(A_2754)) - 1D));
fa_2876 = GetI(A_2754, 0);
{
V y_2895 = default;
y_2895 = Call(yd_2873, V.Undef, fb_2875);
while (true) {
if (!(GeN(y_2895, 13D))) break;
PushC(Q_2874, ref _mc2759[344], Call(P_2745, V.Undef, fb_2875, y_2895, ((V)(1.035))));
y_2895 = ((V)((ToNum(y_2895) - 2.5)));
}
}
{
double i_2897 = 0;
i_2897 = (ToNum(GetLen(A_2754)) - 1D);
while (true) {
if (!((i_2897 >= 0D))) break;
PushC(Q_2874, ref _mc2759[345], Call(P_2745, V.Undef, GetIdx(A_2754, i_2897), ((V)(12.4)), ((V)(1.035))));
i_2897 = (i_2897 - 4D);
}
}
PushC(Q_2874, ref _mc2759[346], Call(P_2745, V.Undef, GetI(A_2754, 0), ((V)(12.4)), ((V)(1.035))));
{
double y_2899 = 0;
y_2899 = 13D;
while (true) {
if (!(Le(((V)(y_2899)), Call(yd_2873, V.Undef, fa_2876)))) break;
PushC(Q_2874, ref _mc2759[347], Call(P_2745, V.Undef, fa_2876, ((V)(y_2899)), ((V)(1.035))));
y_2899 = (y_2899 + 2.5);
}
}
Call(set_2742, V.Undef, GetC(B_2739, "cap", ref _ic2758[478]), ((V)("d")), Call(polyW_18, V.Undef, Q_2874));
Call(set_2742, V.Undef, GetC(B_2739, "cg", ref _ic2758[479]), ((V)("d")), Call(runs_21, V.Undef, InvokeC(A_2754, "map", ref _mc2759[348], Fn((V _arrowThis2908, int _argc2901, V f_2907, V _a2904, V _a2905, V _a2906, V[] _rest2902) => {
return Call(P_2745, V.Undef, f_2907, ((V)(17D)), ((V)(1.04)));
}, 1, "", true)), InvokeC(A_2754, "map", ref _mc2759[349], Fn((V _arrowThis2916, int _argc2909, V f_2915, V _a2912, V _a2913, V _a2914, V[] _rest2910) => {
IC[] _ic2917 = _ic;
return ((FdLibm.Cos(ToNum(Add(f_2915, GetC(D_2740, "yh", ref _ic2917[480])))) > 0.35) ? V.True : V.False);
}, 1, "", true))));
Call(set_2742, V.Undef, GetC(B_2739, "cg2", ref _ic2758[481]), ((V)("d")), Call(runs_21, V.Undef, InvokeC(A_2754, "map", ref _mc2759[350], Fn((V _arrowThis2925, int _argc2918, V f_2924, V _a2921, V _a2922, V _a2923, V[] _rest2919) => {
IC[] _ic2926 = _ic;
return Call(P_2745, V.Undef, f_2924, ((V)((22D + (ToNum(Add(Add(f_2924, GetC(D_2740, "yh", ref _ic2926[482])), ((V)(0.9)))) * 8D)))), ((V)(1.045)));
}, 1, "", true)), InvokeC(A_2754, "map", ref _mc2759[351], Fn((V _arrowThis2934, int _argc2927, V f_2933, V _a2930, V _a2931, V _a2932, V[] _rest2928) => {
IC[] _ic2935 = _ic;
return ((System.Math.Abs(ToNum(Add(Add(f_2933, GetC(D_2740, "yh", ref _ic2935[483])), ((V)(0.85))))) < 0.16) ? V.True : V.False);
}, 1, "", true))));
}
return default;
}, 2, "draw", false)).V, ref _ic52[484]);
tiltW_51 = Fn((V _arrowThis2946, int _argc2936, V D_2942, V al_2943, V yc_2944, V zc_2945, V[] _rest2937) => {
IC[] _ic2953 = _ic;
double ca_2947 = 0;
double sa_2948 = 0;
V HX_2949 = default;
V cyh_2950 = default;
V syh_2951 = default;
V R_2952 = default;
ca_2947 = FdLibm.Cos(ToNum(al_2943));
sa_2948 = FdLibm.Sin(ToNum(al_2943));
HX_2949 = GetC(D_2942, "HX", ref _ic2953[485]);
cyh_2950 = GetC(D_2942, "cyh", ref _ic2953[486]);
syh_2951 = GetC(D_2942, "syh", ref _ic2953[487]);
R_2952 = FnTup((V _arrowThis2963, int _argc2954, V x_2960, V y_2961, V z_2962, V _a2959, V[] _rest2955) => {
MC[] _mc2971 = _mc;
IC[] _ic2970 = _ic;
Tup cs_2964 = default;
double dx_2965 = 0;
double x1_2966 = 0;
double z1_2967 = 0;
double u_2968 = 0;
double w_2969 = 0;
cs_2964 = (Truthy(GetC(D_2942, "yawH", ref _ic2970[488])) ? Tup.Of(InvokeC(D_2942, "yawH", ref _mc2971[352], y_2961)) : new Tup(cyh_2950, syh_2951));
dx_2965 = (ToNum(x_2960) - ToNum(HX_2949));
x1_2966 = ((dx_2965 * ToNum(cs_2964.Get(0))) + (ToNum(z_2962) * ToNum(cs_2964.Get(1))));
z1_2967 = (((-dx_2965) * ToNum(cs_2964.Get(1))) + (ToNum(z_2962) * ToNum(cs_2964.Get(0))));
u_2968 = (ToNum(y_2961) - ToNum(yc_2944));
w_2969 = (z1_2967 - ToNum(zc_2945));
return new Tup(Add(HX_2949, ((V)(x1_2966))), Add(Add(yc_2944, ((V)((u_2968 * ca_2947)))), ((V)((w_2969 * sa_2948)))), ((V)(((ToNum(zc_2945) - (u_2968 * sa_2948)) + (w_2969 * ca_2947)))));
return default;
}, 3, "", true);
return Lit(ref _sh[86], _ln[86], Fn((V _arrowThis2981, int _argc2972, V x_2978, V y_2979, V z_2980, V _a2977, V[] _rest2973) => {
MC[] _mc2983 = _mc;
Tup r_2982 = default;
r_2982 = CallT(R_2952, V.Undef, x_2978, y_2979, z_2980);
return InvokeC(D_2942, "headT", ref _mc2983[353], r_2982.Get(0), r_2982.Get(1));
return default;
}, 3, "P", true), Fn((V _arrowThis2993, int _argc2984, V x_2990, V y_2991, V z_2992, V _a2989, V[] _rest2985) => {
return CallT(R_2952, V.Undef, x_2990, y_2991, z_2992).Get(2);
}, 3, "Z", true), Fn((V _arrowThis3006, int _argc2994, V x_3000, V y_3001, V z_3002, V nx_3003, V[] _rest2995) => {
V ny_3004 = default;
V nz_3005 = default;
ny_3004 = (_argc2994 > 4 ? _rest2995[0] : V.Undef);
nz_3005 = (_argc2994 > 5 ? _rest2995[1] : V.Undef);
return ((V)((ToNum(CallT(R_2952, V.Undef, Add(x_3000, nx_3003), Add(y_3001, ny_3004), Add(z_3002, nz_3005)).Get(2)) - ToNum(CallT(R_2952, V.Undef, x_3000, y_3001, z_3002).Get(2)))));
}, 6, "F", true));
return default;
}, 4, "", true);
SetC(GetC(SN_45, "h", ref _ic52[489]), "tiltW", tiltW_51, ref _ic52[490]);
SetC(MODELS_44, "frankie", NewObj(2).Put("setup", Fn((V _self3007, int _argc3008, V S_3014, V _a3011, V _a3012, V _a3013, V[] _rest3009) => {
MC[] _mc3070 = _mc;
IC[] _ic3094 = _ic;
V sk_3015 = default;
double T_3016 = 0;
double b_3017 = 0;
V rr_3018 = default;
V O_3019 = default;
V OF_3020 = default;
V rings_3021 = default;
V ringsF_3022 = default;
V zF_3023 = default;
V sau_3024 = default;
V bi_3025 = default;
V zz_3026 = default;
V SG_3027 = default;
V topY_3028 = default;
V OFi_3029 = default;
V back_3030 = default;
V inB_3031 = default;
V sg_3032 = default;
V sp_3033 = default;
V sh_3034 = default;
V kc_3035 = default;
V ms_3036 = default;
V lip_3037 = default;
V shn_3038 = default;
if (_self3007.IsNullish) _self3007 = GlobalV;
{ V _t3039 = S_3014;
if (_t3039.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3039));
{ V _t3040 = Get(_t3039, "sk");
sk_3015 = _t3040; } }
T_3016 = 11D;
b_3017 = 9.5;
rr_3018 = Fn((V _arrowThis3049, int _argc3041, V y0_3047, V n_3048, V _a3045, V _a3046, V[] _rest3042) => {
MC[] _mc3058 = _mc;
V Q_3050 = default;
Q_3050 = Arr();
{
double k_3051 = 0;
k_3051 = 0D;
while (true) {
if (!((k_3051 < 72D))) break;
double f_3053 = 0;
double c_3054 = 0;
double s_3055 = 0;
double ax_3056 = 0;
double ay_3057 = 0;
f_3053 = ((k_3051 / 72D) * TAU_9);
c_3054 = FdLibm.Cos(f_3053);
s_3055 = FdLibm.Sin(f_3053);
ax_3056 = 42D;
ay_3057 = ((88D - ToNum(y0_3047)) / 2D);
PushC(Q_3050, ref _mc3058[354], Arr(((V)((50D + ((ax_3056 * Sign(c_3054)) * Pow(System.Math.Abs(c_3054), (2D / ToNum(n_3048))))))), ((V)(((ToNum(Add(((V)(88D)), y0_3047)) / 2D) + ((ay_3057 * Sign(s_3055)) * Pow(System.Math.Abs(s_3055), (2D / ToNum(n_3048)))))))));
k_3051++;
}
}
return Q_3050;
return default;
}, 2, "", true);
O_3019 = Call(rr_3018, V.Undef, ((V)(53D)), ((V)(2.8)));
OF_3020 = Call(rr_3018, V.Undef, ((V)(43D)), ((V)(2.8)));
rings_3021 = Call(pillowRings_42, V.Undef, O_3019, ((V)(T_3016)), ((V)(b_3017)), ((V)(5D)));
ringsF_3022 = Call(pillowRings_42, V.Undef, OF_3020, ((V)(T_3016)), ((V)(b_3017)), ((V)(5D)));
zF_3023 = Call(pillowZ_43, V.Undef, O_3019, ((V)(T_3016)), ((V)(b_3017)));
sau_3024 = GetI(InvokeC(S_3014, "hide", ref _mc3070[357], Fn((V _arrowThis3066, int _argc3059, V q_3065, V _a3062, V _a3063, V _a3064, V[] _rest3060) => {
MC[] _mc3068 = _mc;
IC[] _ic3067 = _ic;
return (GetC(q_3065, "inBody", ref _ic3067[491]) is var _t3069 && !Truthy(_t3069) ? _t3069 : InvokeC(NewRegExp(RX7, "^M14 41", ""), "test", ref _mc3068[356], InvokeC(S_3014, "d", ref _mc3068[355], q_3065)));
}, 1, "", true)), 0);
bi_3025 = GetI(InvokeC(S_3014, "hide", ref _mc3070[360], Fn((V _arrowThis3078, int _argc3071, V q_3077, V _a3074, V _a3075, V _a3076, V[] _rest3072) => {
MC[] _mc3080 = _mc;
IC[] _ic3079 = _ic;
return (GetC(q_3077, "inBody", ref _ic3079[492]) is var _t3081 && !Truthy(_t3081) ? _t3081 : InvokeC(NewRegExp(RX8, "^M13 43", ""), "test", ref _mc3080[359], InvokeC(S_3014, "d", ref _mc3080[358], q_3077)));
}, 1, "", true)), 0);
InvokeC(S_3014, "hide", ref _mc3070[364], Fn((V _arrowThis3089, int _argc3082, V q_3088, V _a3085, V _a3086, V _a3087, V[] _rest3083) => {
MC[] _mc3091 = _mc;
IC[] _ic3090 = _ic;
return (GetC(q_3088, "inBody", ref _ic3090[493]) is var _t3093 && !Truthy(_t3093) ? _t3093 : (InvokeC(NewRegExp(RX9, "^M9 50 Q9 31|^M14 43\\.6|^M16 46 L20|^M16 56", ""), "test", ref _mc3091[362], InvokeC(S_3014, "d", ref _mc3091[361], q_3088)) is var _t3092 && Truthy(_t3092) ? _t3092 : (SEqS(InvokeC(S_3014, "s", ref _mc3091[363], q_3088), "#e8402e") ? V.True : V.False)));
}, 1, "", true));
InvokeC(GetC(sk_3015, "e", ref _ic3094[494]), "setAttribute", ref _mc3070[366], ((V)("fill")), InvokeC(S_3014, "lgrad", ref _mc3070[365], ((V)("fkb")), Arr(Arr(((V)(0D)), ((V)("#c9782f"))), Arr(((V)(0.16)), ((V)("#d98f42"))), Arr(((V)(0.42)), ((V)("#eeb265"))), Arr(((V)(0.78)), ((V)("#f6cf92"))), Arr(((V)(1D)), ((V)("#eebd7c")))), Lit(ref _sh[87], _ln[87], ((V)(0D)), ((V)(1D)))));
zz_3026 = Fn((V _arrowThis3102, int _argc3095, V y_3101, V _a3098, V _a3099, V _a3100, V[] _rest3096) => {
return ((V)(H3103(((88D - ToNum(y_3101)) / 26D))));
}, 1, "", true);
SG_3027 = InvokeC(S_3014, "g", ref _mc3070[367], GetC(S_3014, "par", ref _ic3094[495]), GetC(sk_3015, "e", ref _ic3094[496]));
InvokeC(SG_3027, "appendChild", ref _mc3070[368], GetC(sk_3015, "e", ref _ic3094[497]));
topY_3028 = Fn((V _arrowThis3111, int _argc3104, V x_3110, V _a3107, V _a3108, V _a3109, V[] _rest3105) => {
V m_3112 = default;
m_3112 = ((V)(1000000000D));
{
double i_3113 = 0;
i_3113 = 0D;
while (true) {
if (!(Lt(((V)(i_3113)), GetLen(O_3019)))) break;
V a_3115 = default;
V c_3116 = default;
a_3115 = GetIdx(O_3019, i_3113);
c_3116 = GetIdx(O_3019, ((i_3113 + 1D) % ToNum(GetLen(O_3019))));
if (((((ToNum(GetI(a_3115, 0)) - ToNum(x_3110)) * (ToNum(GetI(c_3116, 0)) - ToNum(x_3110))) <= 0D) && !SEq(GetI(a_3115, 0), GetI(c_3116, 0)))) {
V y_3117 = default;
y_3117 = Add(GetI(a_3115, 1), ((V)((((ToNum(GetI(c_3116, 1)) - ToNum(GetI(a_3115, 1))) * (ToNum(x_3110) - ToNum(GetI(a_3115, 0)))) / (ToNum(GetI(c_3116, 0)) - ToNum(GetI(a_3115, 0)))))));
if (Lt(y_3117, m_3112)) {
m_3112 = y_3117;
}
}
i_3113++;
}
}
return m_3112;
return default;
}, 1, "", true);
OFi_3029 = InvokeC(Call(offset_41, V.Undef, OF_3020, ((V)(1.5))), "map", ref _mc3070[369], FnTup((V _arrowThis3125, int _argc3118, V p_3124, V _a3121, V _a3122, V _a3123, V[] _rest3119) => {
return new Tup(GetI(p_3124, 0), ((V)(Min(ToNum(GetI(p_3124, 1)), 62D))));
}, 1, "", true));
back_3030 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[89], _ln[89], InvokeC(S_3014, "lgrad", ref _mc3070[370], ((V)("fkf")), Arr(Arr(((V)(0D)), ((V)("#bf6c28"))), Arr(((V)(0.3)), ((V)("#d48a3e"))), Arr(((V)(1D)), ((V)("#e9ae63")))), Lit(ref _sh[88], _ln[88], ((V)(0D)), ((V)(1D))))), SG_3027, GetC(sk_3015, "e", ref _ic3094[498]));
inB_3031 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[91], _ln[91], InvokeC(S_3014, "rgrad", ref _mc3070[371], ((V)("fki")), Arr(Arr(((V)(0D)), ((V)("#fff8ea"))), Arr(((V)(0.6)), ((V)("#ffeccb"))), Arr(((V)(1D)), ((V)("#f2d29c")))), Lit(ref _sh[90], _ln[90], ((V)("70%"))))), SG_3027, GetC(sk_3015, "e", ref _ic3094[499]));
sg_3032 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, SG_3027, GetC(sk_3015, "e", ref _ic3094[500]));
sp_3033 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[93], _ln[93], InvokeC(S_3014, "lgrad", ref _mc3070[372], ((V)("fks")), Arr(Arr(((V)(0D)), ((V)("#f08660"))), Arr(((V)(0.38)), ((V)("#d85434"))), Arr(((V)(0.78)), ((V)("#b23d26"))), Arr(((V)(1D)), ((V)("#8c2c1c")))), Lit(ref _sh[92], _ln[92], ((V)(0D)), ((V)(1D))))), sg_3032);
sh_3034 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[94], _ln[94], ((V)("none")), ((V)("#ffd8c6")), ((V)(1.3)), ((V)("round")), ((V)(0.75))), sg_3032);
kc_3035 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], ((V)("none")), ((V)("#e8402e")), ((V)(2.1)), ((V)("round")), ((V)("round"))), sg_3032);
ms_3036 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[96], _ln[96], ((V)("none")), ((V)("#ffd43b")), ((V)(1.8)), ((V)("round")), ((V)("round"))), sg_3032);
lip_3037 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], ((V)("none")), ((V)("#fff3dc")), ((V)(1.7)), ((V)(0.85)), ((V)("round"))), SG_3027);
shn_3038 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[98], _ln[98], ((V)("none")), ((V)("#fff4dc")), ((V)(4D)), ((V)(0.2)), ((V)("round"))), SG_3027);
return Lit(ref _sh[99], _ln[99], O_3019, OF_3020, OFi_3029, topY_3028, ((V)(T_3016)), ((V)(b_3017)), rings_3021, ringsF_3022, zF_3023, zz_3026, SG_3027, back_3030, inB_3031, sg_3032, sp_3033, sh_3034, kc_3035, ms_3036, lip_3037, shn_3038, ((V)(4D)), ((V)(0.45)), ((V)(70D)), ((V)(1D)), ((V)(41D)), ((V)(50D)), ((V)(87D)), Fn((V _arrowThis3133, int _argc3126, V y_3132, V _a3129, V _a3130, V _a3131, V[] _rest3127) => {
return Call(halfW_39, V.Undef, O_3019, y_3132);
}, 1, "rT", true), Fn((V _arrowThis3142, int _argc3134, V x_3140, V y_3141, V _a3138, V _a3139, V[] _rest3135) => {
return Add(((V)((4D * H3143(ToNum(y_3141))))), Call(zF_3023, V.Undef, x_3140, y_3141));
}, 2, "zAt", true), Fn((V _arrowThis3152, int _argc3144, V dx_3150, V dy_3151, V _a3148, V _a3149, V[] _rest3145) => {
IC[] _ic3153 = _ic;
return Add(Add(((V)((4D * H3143(ToNum(Add(GetC(S_3014, "HY", ref _ic3153[501]), dy_3151)))))), Call(zF_3023, V.Undef, Add(GetC(S_3014, "HX", ref _ic3153[502]), dx_3150), Add(GetC(S_3014, "HY", ref _ic3153[503]), dy_3151))), ((V)(0.3)));
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self3154, int _argc3155, V B_3161, V D_3162, V _a3159, V _a3160, V[] _rest3156) => {
MC[] _mc3183 = _mc;
IC[] _ic3184 = _ic;
V set_3163 = default;
double slip_3164 = 0;
V hug_3165 = default;
V z0_3166 = default;
V zc_3167 = default;
V W_3168 = default;
V P_3169 = default;
V zz_3170 = default;
V fr_3171 = default;
double s_3172 = 0;
V half_3173 = default;
double r_3174 = 0;
double yS_3175 = 0;
V sph_3176 = default;
V line_3177 = default;
V lp_3178 = default;
V sn_3179 = default;
V L_3180 = default;
if (_self3154.IsNullish) _self3154 = GlobalV;
{ V _t3181 = D_3162;
if (_t3181.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3181));
{ V _t3182 = Get(_t3181, "set");
set_3163 = _t3182; } }
slip_3164 = (ToNum(Call(clamp_12, V.Undef, InvokeC(D_3162, "bv", ref _mc3183[374], ((V)("slip"))), ((V)((-1.3))), ((V)(1.3)))) * 15D);
hug_3165 = Call(clamp_12, V.Undef, InvokeC(D_3162, "bv", ref _mc3183[376], ((V)("hug"))), ((V)((-1D))), ((V)(1.5)));
z0_3166 = Add(GetC(B_3161, "z0", ref _ic3184[504]), ((V)((ToNum(hug_3165) * 3D))));
zc_3167 = Add(z0_3166, GetC(B_3161, "T", ref _ic3184[505]));
W_3168 = Call(tiltW_51, V.Undef, D_3162, GetC(B_3161, "AL", ref _ic3184[506]), GetC(B_3161, "YC", ref _ic3184[507]), zc_3167);
P_3169 = GetC(W_3168, "P", ref _ic3184[508]);
zz_3170 = Fn((V _arrowThis3192, int _argc3185, V y_3191, V _a3188, V _a3189, V _a3190, V[] _rest3186) => {
MC[] _mc3193 = _mc;
return ((V)((ToNum(z0_3166) * ToNum(InvokeC(B_3161, "zz", ref _mc3193[377], y_3191)))));
}, 1, "", true);
fr_3171 = (GeN(GetC(D_3162, "front", ref _ic3184[509]), 0D) ? V.True : V.False);
s_3172 = (Truthy(fr_3171) ? 1D : (-1D));
half_3173 = Fn((V _arrowThis3202, int _argc3194, V sg_3200, V RG_3201, V _a3198, V _a3199, V[] _rest3195) => {
MC[] _mc3224 = _mc;
V o_3203 = default;
o_3203 = Arr();
InvokeC(RG_3201, "forEach", ref _mc3224[380], Fn((V _arrowThis3211, int _argc3204, V R_3210, V _a3207, V _a3208, V _a3209, V[] _rest3205) => {
MC[] _mc3223 = _mc;
IC[] _ic3222 = _ic;
return InvokeC(GetC(R_3210, "Q", ref _ic3222[511]), "forEach", ref _mc3223[379], Fn((V _arrowThis3219, int _argc3212, V p_3218, V _a3215, V _a3216, V _a3217, V[] _rest3213) => {
MC[] _mc3221 = _mc;
IC[] _ic3220 = _ic;
return PushC(o_3203, ref _mc3221[378], Call(P_3169, V.Undef, GetI(p_3218, 0), GetI(p_3218, 1), ((V)((ToNum(sg_3200) * ToNum(Add(Call(zz_3170, V.Undef, GetI(p_3218, 1)), GetC(R_3210, "z", ref _ic3220[510]))))))));
}, 1, "", true));
}, 1, "", true));
return InvokeC(D_3162, "hull", ref _mc3224[381], o_3203);
return default;
}, 2, "", true);
SetC(B_3161, "d", Call(half_3173, V.Undef, ((V)(1D)), (Truthy(fr_3171) ? GetC(B_3161, "rings", ref _ic3184[512]) : GetC(B_3161, "ringsF", ref _ic3184[513]))), ref _ic3184[514]);
Call(set_3163, V.Undef, GetC(B_3161, "back", ref _ic3184[515]), ((V)("d")), Call(half_3173, V.Undef, ((V)((-1D))), (Truthy(fr_3171) ? GetC(B_3161, "ringsF", ref _ic3184[516]) : GetC(B_3161, "rings", ref _ic3184[517]))));
Call(set_3163, V.Undef, GetC(B_3161, "inB", ref _ic3184[518]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(B_3161, "OFi", ref _ic3184[519]), "map", ref _mc3183[382], Fn((V _arrowThis3232, int _argc3225, V p_3231, V _a3228, V _a3229, V _a3230, V[] _rest3226) => {
return Call(P_3169, V.Undef, GetI(p_3231, 0), GetI(p_3231, 1), ((V)(((-s_3172) * (ToNum(Call(zz_3170, V.Undef, GetI(p_3231, 1))) - 0.2)))));
}, 1, "", true))));
r_3174 = (8.4 - (Max(0D, (-ToNum(hug_3165))) * 0.8));
yS_3175 = (52.5 - (Max(0D, (-ToNum(hug_3165))) * 1.5));
sph_3176 = Fn((V _arrowThis3240, int _argc3233, V c_3239, V _a3236, V _a3237, V _a3238, V[] _rest3234) => {
MC[] _mc3249 = _mc;
V o_3241 = default;
o_3241 = Arr();
{
double i_3242 = 0;
i_3242 = 0D;
while (true) {
if (!((i_3242 <= 6D))) break;
double th_3244 = 0;
double cr_3245 = 0;
th_3244 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_3242) / 6D));
cr_3245 = FdLibm.Cos(th_3244);
{
double k_3246 = 0;
k_3246 = 0D;
while (true) {
if (!((k_3246 < 12D))) break;
double f_3248 = 0;
f_3248 = ((k_3246 / 12D) * TAU_9);
PushC(o_3241, ref _mc3249[383], Call(P_3169, V.Undef, Add(GetI(c_3239, 0), ((V)(((r_3174 * cr_3245) * FdLibm.Sin(f_3248))))), Add(GetI(c_3239, 1), ((V)((r_3174 * FdLibm.Sin(th_3244))))), Add(GetI(c_3239, 2), ((V)(((r_3174 * cr_3245) * FdLibm.Cos(f_3248)))))));
k_3246++;
}
}
i_3242++;
}
}
return o_3241;
return default;
}, 1, "", true);
Call(set_3163, V.Undef, GetC(B_3161, "sp", ref _ic3184[520]), ((V)("d")), InvokeC(D_3162, "hull", ref _mc3183[385], InvokeC(Call(sph_3176, V.Undef, Arr(((V)((12D + slip_3164))), ((V)(yS_3175)), ((V)(0D)))), "concat", ref _mc3183[384], Call(sph_3176, V.Undef, Arr(((V)((88D + slip_3164))), ((V)(yS_3175)), ((V)(0D)))))));
line_3177 = Fn((V _arrowThis3260, int _argc3250, V fn_3256, V x0_3257, V x1_3258, V st_3259, V[] _rest3251) => {
MC[] _mc3268 = _mc;
V Q_3261 = default;
V ok_3262 = default;
Q_3261 = Arr();
ok_3262 = Arr();
{
V x_3263 = default;
x_3263 = x0_3257;
while (true) {
if (!(Le(x_3263, x1_3258))) break;
V ph_3265 = default;
double ny_3266 = 0;
double nz_3267 = 0;
ph_3265 = Call(fn_3256, V.Undef, x_3263);
ny_3266 = (-FdLibm.Cos(ToNum(ph_3265)));
nz_3267 = FdLibm.Sin(ToNum(ph_3265));
PushC(Q_3261, ref _mc3268[386], Call(P_3169, V.Undef, Add(x_3263, ((V)(slip_3164))), ((V)((yS_3175 + ((r_3174 * ny_3266) * 1.03)))), ((V)(((r_3174 * nz_3267) * 1.03)))));
PushC(ok_3262, ref _mc3268[387], (GtN(Invoke(W_3168, "F", Add(x_3263, ((V)(slip_3164))), ((V)((yS_3175 + (r_3174 * ny_3266)))), ((V)((r_3174 * nz_3267))), ((V)(((ny_3266 * 0D) + 0D))), ((V)(ny_3266)), ((V)(nz_3267))), 0.02) ? V.True : V.False));
x_3263 = Add(x_3263, st_3259);
}
}
return Call(runs_21, V.Undef, Q_3261, ok_3262);
return default;
}, 4, "", true);
Call(set_3163, V.Undef, GetC(B_3161, "kc", ref _ic3184[521]), ((V)("d")), (Call(line_3177, V.Undef, Fn((V _arrowThis3276, int _argc3269, V x_3275, V _a3272, V _a3273, V _a3274, V[] _rest3270) => {
return ((V)((0.32 + (0.24 * FdLibm.Sin(((ToNum(x_3275) - 15D) * 0.9))))));
}, 1, "", true), ((V)(15D)), ((V)(85D)), ((V)(0.9))) is var _t3277 && Truthy(_t3277) ? _t3277 : ((V)("M0 0"))));
Call(set_3163, V.Undef, GetC(B_3161, "ms", ref _ic3184[522]), ((V)("d")), (Call(line_3177, V.Undef, Fn((V _arrowThis3285, int _argc3278, V x_3284, V _a3281, V _a3282, V _a3283, V[] _rest3279) => {
double u_3286 = 0;
double tri_3287 = 0;
u_3286 = ((ToNum(x_3284) - 16D) / 4D);
tri_3287 = ((System.Math.Abs(((((u_3286 % 2D) + 2D) % 2D) - 1D)) * 2D) - 1D);
return ((V)(((-0.2) + (0.3 * tri_3287))));
return default;
}, 1, "", true), ((V)(16D)), ((V)(84D)), ((V)(1D))) is var _t3288 && Truthy(_t3288) ? _t3288 : ((V)("M0 0"))));
Call(set_3163, V.Undef, GetC(B_3161, "sh", ref _ic3184[523]), ((V)("d")), (Call(line_3177, V.Undef, Fn((V _arrowThis3295, int _argc3289, V _a3291, V _a3292, V _a3293, V _a3294, V[] _rest3290) => {
return ((V)(0.95));
}, 0, "", true), ((V)(18D)), ((V)(82D)), ((V)(4D))) is var _t3296 && Truthy(_t3296) ? _t3296 : ((V)("M0 0"))));
lp_3178 = Arr();
sn_3179 = Arr();
{
double x_3297 = 0;
x_3297 = 12D;
while (true) {
if (!((x_3297 <= 88D))) break;
V ty_3299 = default;
ty_3299 = InvokeC(B_3161, "topY", ref _mc3183[388], ((V)(x_3297)));
if (GtN(ty_3299, 72D)) {
goto _cont3298;
}
PushC(lp_3178, ref _mc3183[389], Call(P_3169, V.Undef, ((V)(x_3297)), Add(ty_3299, ((V)(0.5))), ((V)((s_3172 * ToNum(Add(Call(zz_3170, V.Undef, Add(ty_3299, ((V)(0.5)))), ((V)(0.7)))))))));
if (((x_3297 >= 24D) && (x_3297 <= 76D))) {
PushC(sn_3179, ref _mc3183[390], Call(P_3169, V.Undef, ((V)(x_3297)), Add(ty_3299, ((V)(5.2))), ((V)((s_3172 * ToNum(Add(Call(zz_3170, V.Undef, Add(ty_3299, ((V)(5.2)))), ((V)((ToNum(GetC(B_3161, "T", ref _ic3184[524])) * 0.9))))))))));
}
_cont3298: ;
x_3297 = (x_3297 + 2D);
}
}
Call(set_3163, V.Undef, GetC(B_3161, "lip", ref _ic3184[525]), ((V)("d")), Call(runs_21, V.Undef, lp_3178, InvokeC(lp_3178, "map", ref _mc3183[391], Fn((V _arrowThis3306, int _argc3300, V _a3302, V _a3303, V _a3304, V _a3305, V[] _rest3301) => {
return (true ? V.True : V.False);
}, 0, "", true))));
Call(set_3163, V.Undef, GetC(B_3161, "shn", ref _ic3184[526]), ((V)("d")), Call(runs_21, V.Undef, sn_3179, InvokeC(sn_3179, "map", ref _mc3183[392], Fn((V _arrowThis3313, int _argc3307, V _a3309, V _a3310, V _a3311, V _a3312, V[] _rest3308) => {
return (true ? V.True : V.False);
}, 0, "", true))));
L_3180 = InvokeC(Arr(Lit(ref _sh[100], _ln[100], ((V)("b")), GetC(B_3161, "back", ref _ic3184[529]), InvokeC(W_3168, "Z", ref _mc3183[393], ((V)(50D)), ((V)(68D)), ((V)(((-ToNum(z0_3166)) - 6D))))), Lit(ref _sh[101], _ln[101], ((V)("i")), GetC(B_3161, "inB", ref _ic3184[530]), Add(InvokeC(W_3168, "Z", ref _mc3183[394], ((V)(50D)), ((V)(68D)), ((V)(((-s_3172) * ToNum(z0_3166))))), ((V)((s_3172 * 0.01))))), Lit(ref _sh[102], _ln[102], ((V)("s")), GetC(B_3161, "sg", ref _ic3184[531]), InvokeC(W_3168, "Z", ref _mc3183[395], ((V)((50D + slip_3164))), ((V)(yS_3175)), ((V)(0D)))), Lit(ref _sh[103], _ln[103], ((V)("f")), GetC(GetC(GetC(B_3161, "S", ref _ic3184[532]), "sk", ref _ic3184[533]), "e", ref _ic3184[534]), InvokeC(W_3168, "Z", ref _mc3183[396], ((V)(50D)), ((V)(68D)), Add(z0_3166, ((V)(6D))))), Lit(ref _sh[104], _ln[104], ((V)("l")), GetC(B_3161, "lip", ref _ic3184[535]), Add(InvokeC(W_3168, "Z", ref _mc3183[397], ((V)(50D)), ((V)(68D)), ((V)((s_3172 * ToNum(Add(z0_3166, ((V)(6D)))))))), ((V)(0.01)))), Lit(ref _sh[105], _ln[105], ((V)("h")), GetC(B_3161, "shn", ref _ic3184[536]), Add(InvokeC(W_3168, "Z", ref _mc3183[398], ((V)(50D)), ((V)(68D)), ((V)((s_3172 * ToNum(Add(z0_3166, ((V)(6D)))))))), ((V)(0.02))))), "sort", ref _mc3183[399], Fn((V _arrowThis3322, int _argc3314, V a_3320, V b_3321, V _a3318, V _a3319, V[] _rest3315) => {
IC[] _ic3323 = _ic;
return ((V)((ToNum(GetC(a_3320, "z", ref _ic3323[527])) - ToNum(GetC(b_3321, "z", ref _ic3323[528])))));
}, 2, "", true));
InvokeC(SN_45, "order", ref _mc3183[400], GetC(B_3161, "SG", ref _ic3184[537]), L_3180);
return default;
}, 2, "draw", false)).V, ref _ic52[538]);
SetC(MODELS_44, "peppi", NewObj(2).Put("setup", Fn((V _self3324, int _argc3325, V S_3331, V _a3328, V _a3329, V _a3330, V[] _rest3326) => {
MC[] _mc3350 = _mc;
IC[] _ic3373 = _ic;
V sk_3332 = default;
V O_3333 = default;
double T_3334 = 0;
double b_3335 = 0;
V rings_3336 = default;
V cheese_3337 = default;
V cr_3338 = default;
V CR_3339 = default;
V face_3340 = default;
V dec_3341 = default;
V DC_3342 = default;
V spots_3343 = default;
V strings_3344 = default;
V crust_3345 = default;
V @char_3346 = default;
V cl_3347 = default;
if (_self3324.IsNullish) _self3324 = GlobalV;
{ V _t3348 = S_3331;
if (_t3348.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3348));
{ V _t3349 = Get(_t3348, "sk");
sk_3332 = _t3349; } }
O_3333 = InvokeC(S_3331, "outline", ref _mc3350[401], sk_3332, ((V)(56D)));
T_3334 = 2.3;
b_3335 = 1.4;
rings_3336 = Call(pillowRings_42, V.Undef, O_3333, ((V)(T_3334)), ((V)(b_3335)), ((V)(2D)));
cheese_3337 = InvokeC(S_3331, "f", ref _mc3350[402], sk_3332);
cr_3338 = GetI(InvokeC(S_3331, "hide", ref _mc3350[405], Fn((V _arrowThis3358, int _argc3351, V q_3357, V _a3354, V _a3355, V _a3356, V[] _rest3352) => {
MC[] _mc3360 = _mc;
IC[] _ic3359 = _ic;
return (GetC(q_3357, "inBody", ref _ic3359[539]) is var _t3361 && !Truthy(_t3361) ? _t3361 : InvokeC(NewRegExp(RX10, "^M6\\.5 75\\.5", ""), "test", ref _mc3360[404], InvokeC(S_3331, "d", ref _mc3360[403], q_3357)));
}, 1, "", true)), 0);
CR_3339 = (Truthy(cr_3338) ? InvokeC(S_3331, "f", ref _mc3350[406], cr_3338) : ((V)("#eaa95c")));
InvokeC(S_3331, "hide", ref _mc3350[409], Fn((V _arrowThis3369, int _argc3362, V q_3368, V _a3365, V _a3366, V _a3367, V[] _rest3363) => {
MC[] _mc3371 = _mc;
IC[] _ic3370 = _ic;
return (GetC(q_3368, "inBody", ref _ic3370[540]) is var _t3372 && !Truthy(_t3372) ? _t3372 : InvokeC(NewRegExp(RX11, "^M18 80\\.5", ""), "test", ref _mc3371[408], InvokeC(S_3331, "d", ref _mc3371[407], q_3368)));
}, 1, "", true));
InvokeC(GetC(sk_3332, "e", ref _ic3373[541]), "setAttribute", ref _mc3350[411], ((V)("fill")), InvokeC(S_3331, "rgrad", ref _mc3350[410], ((V)("pzd")), Arr(Arr(((V)(0D)), ((V)("#ffe9bf"))), Arr(((V)(0.6)), ((V)("#f0c886"))), Arr(((V)(1D)), ((V)("#c99450"))))));
face_3340 = InvokeC(S_3331, "path", ref _mc3350[412], Lit(ref _sh[106], _ln[106], cheese_3337));
dec_3341 = InvokeC(S_3331, "g", ref _mc3350[413]);
DC_3342 = InvokeC(S_3331, "decals", ref _mc3350[415], Fn((V _arrowThis3381, int _argc3374, V q_3380, V _a3377, V _a3378, V _a3379, V[] _rest3375) => {
MC[] _mc3383 = _mc;
IC[] _ic3382 = _ic;
return (GetC(q_3380, "inBody", ref _ic3382[542]) is var _t3384 && !Truthy(_t3384) ? _t3384 : InvokeC(S_3331, "dk", ref _mc3383[414], q_3380, ((V)("tp"))));
}, 1, "", true), dec_3341);
spots_3343 = InvokeC(S_3331, "path", ref _mc3350[416], Lit(ref _sh[107], _ln[107], ((V)("#c98a44")), ((V)(0.4))));
strings_3344 = InvokeC(S_3331, "path", ref _mc3350[417], Lit(ref _sh[108], _ln[108], ((V)("none")), ((V)("#ffd45c")), ((V)(1.6)), ((V)("round")), ((V)(0.95))));
crust_3345 = InvokeC(S_3331, "path", ref _mc3350[418], Lit(ref _sh[109], _ln[109], CR_3339));
@char_3346 = InvokeC(S_3331, "path", ref _mc3350[419], Lit(ref _sh[110], _ln[110], ((V)("#a8642a")), ((V)(0.4))));
cl_3347 = InvokeC(S_3331, "path", ref _mc3350[420], Lit(ref _sh[111], _ln[111], ((V)("none")), ((V)("#ffeccc")), ((V)(1.3)), ((V)("round")), ((V)(0.8))));
return Lit(ref _sh[112], _ln[112], O_3333, ((V)(T_3334)), ((V)(b_3335)), rings_3336, face_3340, dec_3341, DC_3342, spots_3343, strings_3344, crust_3345, @char_3346, cl_3347, ((V)(1D)), ((V)(41D)), ((V)(20D)), ((V)(78D)), Fn((V _arrowThis3392, int _argc3385, V y_3391, V _a3388, V _a3389, V _a3390, V[] _rest3386) => {
return Call(halfW_39, V.Undef, O_3333, y_3391);
}, 1, "rT", true), Fn((V _arrowThis3401, int _argc3393, V x_3399, V y_3400, V _a3397, V _a3398, V[] _rest3394) => {
return ((V)((Truthy(Call(inside_35, V.Undef, O_3333, x_3399, y_3400)) ? T_3334 : 0D)));
}, 2, "zAt", true), Fn((V _arrowThis3408, int _argc3402, V _a3404, V _a3405, V _a3406, V _a3407, V[] _rest3403) => {
return ((V)((T_3334 + 0.25)));
}, 0, "zE", true), cheese_3337, InvokeC(S_3331, "rgrad", ref _mc3350[421], ((V)("pzb")), Arr(Arr(((V)(0D)), ((V)("#fff2d2"))), Arr(((V)(0.6)), ((V)("#f2d39a"))), Arr(((V)(1D)), ((V)("#d6a660"))))));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self3409, int _argc3410, V B_3416, V D_3417, V _a3414, V _a3415, V[] _rest3411) => {
MC[] _mc3436 = _mc;
IC[] _ic3435 = _ic;
V P3_3418 = default;
V set_3419 = default;
V T_3420 = default;
V pull_3421 = default;
double flop_3422 = 0;
V W_3423 = default;
V all_3424 = default;
V fr_3425 = default;
double s_3426 = 0;
V cir_3427 = default;
V C_3428 = default;
V R_3429 = default;
V lp_3430 = default;
JsStrBuf sd_3431 = null;
if (_self3409.IsNullish) _self3409 = GlobalV;
{ V _t3432 = D_3417;
if (_t3432.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3432));
{ V _t3433 = Get(_t3432, "P3");
P3_3418 = _t3433; }
{ V _t3434 = Get(_t3432, "set");
set_3419 = _t3434; } }
T_3420 = GetC(B_3416, "T", ref _ic3435[543]);
pull_3421 = Call(clamp_12, V.Undef, InvokeC(D_3417, "bv", ref _mc3436[423], ((V)("pull"))), ((V)(0D)), ((V)(1.2)));
flop_3422 = (ToNum(Call(clamp_12, V.Undef, InvokeC(D_3417, "bv", ref _mc3436[425], ((V)("flop"))), ((V)((-1D))), ((V)(1D)))) * 10D);
W_3423 = Fn((V _arrowThis3446, int _argc3437, V x_3443, V y_3444, V z_3445, V _a3442, V[] _rest3438) => {
double u_3447 = 0;
u_3447 = H408(((46D - ToNum(y_3444)) / 36D), 0D, 1D);
return Call(P3_3418, V.Undef, x_3443, Add(y_3444, ((V)((((System.Math.Abs(flop_3422) * u_3447) * u_3447) * 0.35)))), Add(z_3445, ((V)(((flop_3422 * u_3447) * u_3447)))));
return default;
}, 3, "", true);
all_3424 = Arr();
InvokeC(GetC(B_3416, "rings", ref _ic3435[547]), "forEach", ref _mc3436[429], Fn((V _arrowThis3455, int _argc3448, V R_3454, V _a3451, V _a3452, V _a3453, V[] _rest3449) => {
MC[] _mc3467 = _mc;
IC[] _ic3466 = _ic;
return InvokeC(GetC(R_3454, "Q", ref _ic3466[546]), "forEach", ref _mc3467[428], Fn((V _arrowThis3463, int _argc3456, V p_3462, V _a3459, V _a3460, V _a3461, V[] _rest3457) => {
MC[] _mc3465 = _mc;
IC[] _ic3464 = _ic;
PushC(all_3424, ref _mc3465[426], Call(W_3423, V.Undef, GetI(p_3462, 0), GetI(p_3462, 1), GetC(R_3454, "z", ref _ic3464[544])));
PushC(all_3424, ref _mc3465[427], Call(W_3423, V.Undef, GetI(p_3462, 0), GetI(p_3462, 1), ((V)((-ToNum(GetC(R_3454, "z", ref _ic3464[545])))))));
return default;
}, 1, "", true));
}, 1, "", true));
SetC(B_3416, "d", InvokeC(D_3417, "hull", ref _mc3436[430], all_3424), ref _ic3435[548]);
fr_3425 = (GeN(GetC(D_3417, "front", ref _ic3435[549]), 0D) ? V.True : V.False);
s_3426 = (Truthy(fr_3425) ? 1D : (-1D));
Call(set_3419, V.Undef, GetC(B_3416, "face", ref _ic3435[550]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(GetIdx(GetC(B_3416, "rings", ref _ic3435[551]), (ToNum(GetLen(GetC(B_3416, "rings", ref _ic3435[552]))) - 1D)), "Q", ref _ic3435[553]), "map", ref _mc3436[431], Fn((V _arrowThis3475, int _argc3468, V p_3474, V _a3471, V _a3472, V _a3473, V[] _rest3469) => {
return Call(W_3423, V.Undef, GetI(p_3474, 0), GetI(p_3474, 1), ((V)((s_3426 * ToNum(T_3420)))));
}, 1, "", true))));
Call(set_3419, V.Undef, GetC(B_3416, "face", ref _ic3435[554]), ((V)("fill")), (Truthy(fr_3425) ? GetC(B_3416, "cheese", ref _ic3435[555]) : GetC(B_3416, "back", ref _ic3435[556])));
InvokeC(GetC(B_3416, "dec", ref _ic3435[557]), "setAttribute", ref _mc3436[432], ((V)("opacity")), ((V)((Truthy(fr_3425) ? 1D : 0D))));
Call(set_3419, V.Undef, GetC(B_3416, "spots", ref _ic3435[558]), ((V)("opacity")), ((V)((Truthy(fr_3425) ? 0D : 0.4))));
cir_3427 = Fn((V _arrowThis3487, int _argc3476, V x_3482, V y_3483, V r_3484, V z_3485, V[] _rest3477) => {
V n_3486 = default;
n_3486 = (_argc3476 > 4 ? _rest3477[0] : V.Undef);
return Call(polyW_18, V.Undef, Array_from(Lit(ref _sh[113], _ln[113], (n_3486 is var _t3488 && Truthy(_t3488) ? _t3488 : ((V)(14D)))), Fn((V _arrowThis3497, int _argc3489, V __3495, V k_3496, V _a3493, V _a3494, V[] _rest3490) => {
return Call(W_3423, V.Undef, Add(x_3482, ((V)((ToNum(r_3484) * FdLibm.Cos(((ToNum(k_3496) / ToNum((n_3486 is var _t3498 && Truthy(_t3498) ? _t3498 : ((V)(14D))))) * TAU_9)))))), Add(y_3483, ((V)((ToNum(r_3484) * FdLibm.Sin(((ToNum(k_3496) / ToNum((n_3486 is var _t3499 && Truthy(_t3499) ? _t3499 : ((V)(14D))))) * TAU_9)))))), z_3485);
}, 2, "", true)));
}, 5, "", true);
if (Truthy(fr_3425)) {
InvokeC(GetC(B_3416, "DC", ref _ic3435[560]), "forEach", ref _mc3436[433], Fn((V _arrowThis3508, int _argc3500, V o_3506, V i_3507, V _a3504, V _a3505, V[] _rest3501) => {
IC[] _ic3509 = _ic;
return Call(set_3419, V.Undef, GetC(o_3506, "e", ref _ic3509[559]), ((V)("d")), Call(decD_26, V.Undef, o_3506, Fn((V _arrowThis3518, int _argc3510, V x_3516, V y_3517, V _a3514, V _a3515, V[] _rest3511) => {
return Call(W_3423, V.Undef, x_3516, y_3517, Add(Add(T_3420, ((V)(0.15))), ((V)((ToNum(i_3507) * 0.004)))));
}, 2, "", true)));
}, 2, "", true));
} else {
Call(set_3419, V.Undef, GetC(B_3416, "spots", ref _ic3435[561]), ((V)("d")), InvokeC(InvokeC(Arr(Arr(((V)(44D)), ((V)(40D)), ((V)(1.4))), Arr(((V)(58D)), ((V)(46D)), ((V)(1.3))), Arr(((V)(50D)), ((V)(58D)), ((V)(1.5))), Arr(((V)(40D)), ((V)(62D)), ((V)(1.1))), Arr(((V)(62D)), ((V)(64D)), ((V)(1.2))), Arr(((V)(30D)), ((V)(66D)), ((V)(1D))), Arr(((V)(70D)), ((V)(60D)), ((V)(1.3)))), "map", ref _mc3436[434], Fn((V _arrowThis3532, int _argc3519, V _a3521, V _a3522, V _a3523, V _a3524, V[] _rest3520) => {
V x_3527 = default;
V y_3529 = default;
V r_3531 = default;
{ V _t3525 = ListOf(_a3521);
{ V _t3526 = GetIdx(_t3525, 0D);
x_3527 = _t3526; }
{ V _t3528 = GetIdx(_t3525, 1D);
y_3529 = _t3528; }
{ V _t3530 = GetIdx(_t3525, 2D);
r_3531 = _t3530; }
}
return Call(cir_3427, V.Undef, x_3527, y_3529, r_3531, ((V)(((-ToNum(T_3420)) - 0.15))), ((V)(8D)));
}, 1, "", true)), "join", ref _mc3436[435], ((V)(""))));
}
C_3428 = Arr();
R_3429 = Arr();
{
double i_3533 = 0;
i_3533 = 0D;
while (true) {
if (!((i_3533 <= 10D))) break;
double t_3535 = 0;
double u_3536 = 0;
double x_3537 = 0;
double y_3538 = 0;
t_3535 = (i_3533 / 10D);
u_3536 = (1D - t_3535);
x_3537 = ((((u_3536 * u_3536) * 7.5) + (((2D * u_3536) * t_3535) * 50D)) + ((t_3535 * t_3535) * 92.5));
y_3538 = (((((u_3536 * u_3536) * 80D) + (((2D * u_3536) * t_3535) * 91.5)) + ((t_3535 * t_3535) * 80D)) + (ToNum(pull_3421) * 6D));
PushC(C_3428, ref _mc3436[436], Arr(((V)(x_3537)), ((V)(y_3538)), ((V)(0D))));
PushC(R_3429, ref _mc3436[437], ((V)((4.6 - (0.9 * Pow((System.Math.Abs((t_3535 - 0.5)) * 2D), 3D))))));
i_3533++;
}
}
Call(set_3419, V.Undef, GetC(B_3416, "crust", ref _ic3435[562]), ((V)("d")), Call(tubeD_47, V.Undef, D_3417, C_3428, R_3429));
lp_3430 = InvokeC(InvokeC(C_3428, "slice", ref _mc3436[438], ((V)(1D)), ((V)((-1D)))), "map", ref _mc3436[439], Fn((V _arrowThis3547, int _argc3539, V c_3545, V i_3546, V _a3543, V _a3544, V[] _rest3540) => {
return Call(P3_3418, V.Undef, GetI(c_3545, 0), ((V)((ToNum(GetI(c_3545, 1)) - (ToNum(GetK(R_3429, Add(i_3546, ((V)(1D))))) * 0.72)))), ((V)(((s_3426 * ToNum(GetK(R_3429, Add(i_3546, ((V)(1D)))))) * 0.55))));
}, 2, "", true));
Call(set_3419, V.Undef, GetC(B_3416, "cl", ref _ic3435[563]), ((V)("d")), Call(runs_21, V.Undef, lp_3430, InvokeC(lp_3430, "map", ref _mc3436[440], Fn((V _arrowThis3554, int _argc3548, V _a3550, V _a3551, V _a3552, V _a3553, V[] _rest3549) => {
return (true ? V.True : V.False);
}, 0, "", true))));
Call(set_3419, V.Undef, GetC(B_3416, "char", ref _ic3435[564]), ((V)("d")), InvokeC(InvokeC(Arr(Arr(((V)(1.6)), ((V)((-0.1))), ((V)(1.1))), Arr(((V)(3.2)), ((V)(0.25)), ((V)(0.8))), Arr(((V)(4.6)), ((V)((-0.2))), ((V)(1.2))), Arr(((V)(6.3)), ((V)(0.15)), ((V)(0.9))), Arr(((V)(7.7)), ((V)((-0.15))), ((V)(1D))), Arr(((V)(8.9)), ((V)(0.3)), ((V)(0.7)))), "map", ref _mc3436[441], Fn((V _arrowThis3568, int _argc3555, V _a3557, V _a3558, V _a3559, V _a3560, V[] _rest3556) => {
IC[] _ic3573 = _ic;
double a_3569 = 0;
double f_3570 = 0;
Tup c_3571 = default;
V rr_3572 = default;
V i_3563 = default;
V dy_3565 = default;
V r_3567 = default;
{ V _t3561 = ListOf(_a3557);
{ V _t3562 = GetIdx(_t3561, 0D);
i_3563 = _t3562; }
{ V _t3564 = GetIdx(_t3561, 1D);
dy_3565 = _t3564; }
{ V _t3566 = GetIdx(_t3561, 2D);
r_3567 = _t3566; }
}
a_3569 = System.Math.Floor(ToNum(i_3563));
f_3570 = (ToNum(i_3563) - a_3569);
c_3571 = new Tup(Add(GetI(GetIdx(C_3428, a_3569), 0), ((V)(((ToNum(GetI(GetIdx(C_3428, (a_3569 + 1D)), 0)) - ToNum(GetI(GetIdx(C_3428, a_3569), 0))) * f_3570)))), Add(GetI(GetIdx(C_3428, a_3569), 1), ((V)(((ToNum(GetI(GetIdx(C_3428, (a_3569 + 1D)), 1)) - ToNum(GetI(GetIdx(C_3428, a_3569), 1))) * f_3570)))));
rr_3572 = GetIdx(R_3429, a_3569);
return Call(ellD_20, V.Undef, Call(P3_3418, V.Undef, c_3571.Get(0), Add(c_3571.Get(1), ((V)((ToNum(dy_3565) * ToNum(rr_3572))))), ((V)(((s_3426 * ToNum(rr_3572)) * 0.82)))), ((V)((ToNum(r_3567) * ToNum(GetC(D_3417, "kS", ref _ic3573[565]))))), ((V)(((ToNum(r_3567) * 0.65) * ToNum(GetC(D_3417, "kS", ref _ic3573[566]))))), ((V)(0D)));
return default;
}, 1, "", true)), "join", ref _mc3436[442], ((V)(""))));
sd_3431 = new JsStrBuf("");
if (GtN(pull_3421, 0.02)) {
InvokeC(Arr(((V)(20D)), ((V)(33D)), ((V)(47D)), ((V)(61D)), ((V)(75D))), "forEach", ref _mc3436[443], Fn((V _arrowThis3582, int _argc3574, V x_3580, V i_3581, V _a3578, V _a3579, V[] _rest3575) => {
IC[] _ic3587 = _ic;
double yb_3583 = 0;
V a_3584 = default;
V b_3585 = default;
V m_3586 = default;
yb_3583 = (74D + ((1D - Pow(((ToNum(x_3580) - 50D) / 42D), 2D)) * 5D));
a_3584 = Call(W_3423, V.Undef, x_3580, ((V)((yb_3583 - 1D))), ((V)((s_3426 * ToNum(Add(T_3420, ((V)(0.3))))))));
b_3585 = Call(P3_3418, V.Undef, Add(x_3580, ((V)((FdLibm.Sin((ToNum(i_3581) * 2.1)) * 1.2)))), ((V)(((yb_3583 + 2D) + (ToNum(pull_3421) * 6D)))), ((V)((s_3426 * 1D))));
m_3586 = Call(P3_3418, V.Undef, Add(x_3580, ((V)(((FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_3417, "ts", ref _ic3587[567])) * 6D))), i_3581))) * 0.8) * ToNum(pull_3421))))), ((V)(((yb_3583 + 1D) + (ToNum(pull_3421) * 3D)))), ((V)((s_3426 * ToNum(Add(T_3420, ((V)(0.5))))))));
sd_3431.S("M").V(Call(pt_15, V.Undef, a_3584)).S("Q").V(Call(pt_15, V.Undef, m_3586)).S(" ").V(Call(pt_15, V.Undef, b_3585));
return default;
}, 2, "", true));
}
Call(set_3419, V.Undef, GetC(B_3416, "strings", ref _ic3435[568]), ((V)("d")), (((V)(sd_3431.Str)) is var _t3588 && Truthy(_t3588) ? _t3588 : ((V)("M0 0"))));
Call(set_3419, V.Undef, GetC(B_3416, "strings", ref _ic3435[569]), ((V)("stroke-width")), ((V)(H103((0.6 + (ToNum(pull_3421) * 1.2))))));
return default;
}, 2, "draw", false)).V, ref _ic52[570]);
SetC(MODELS_44, "sunny", NewObj(2).Put("setup", Fn((V _self3589, int _argc3590, V S_3596, V _a3593, V _a3594, V _a3595, V[] _rest3591) => {
MC[] _mc3612 = _mc;
IC[] _ic3632 = _ic;
V sk_3597 = default;
V O_3598 = default;
V rT_3599 = default;
double YK_3600 = 0;
V crack_3601 = default;
V spk_3602 = default;
V open_3603 = default;
V yolk_3604 = default;
V capE_3605 = default;
V capL_3606 = default;
V SP_3607 = default;
V OS_3608 = default;
V roll_3609 = default;
if (_self3589.IsNullish) _self3589 = GlobalV;
{ V _t3610 = S_3596;
if (_t3610.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3610));
{ V _t3611 = Get(_t3610, "sk");
sk_3597 = _t3611; } }
O_3598 = InvokeC(S_3596, "outline", ref _mc3612[444], sk_3597, ((V)(72D)));
rT_3599 = Fn((V _arrowThis3620, int _argc3613, V y_3619, V _a3616, V _a3617, V _a3618, V[] _rest3614) => {
return Call(halfW_39, V.Undef, O_3598, Call(clamp_12, V.Undef, y_3619, ((V)(12.2)), ((V)(91.8))));
}, 1, "", true);
YK_3600 = 31.8;
InvokeC(S_3596, "hide", ref _mc3612[447], Fn((V _arrowThis3628, int _argc3621, V q_3627, V _a3624, V _a3625, V _a3626, V[] _rest3622) => {
MC[] _mc3630 = _mc;
IC[] _ic3629 = _ic;
return (GetC(q_3627, "inBody", ref _ic3629[571]) is var _t3631 && !Truthy(_t3631) ? _t3631 : ((SEqS(InvokeC(S_3596, "s", ref _mc3630[445], q_3627), "#c9a87c") || SEqS(InvokeC(S_3596, "f", ref _mc3630[446], q_3627), "#d8c09c")) ? V.True : V.False));
}, 1, "", true));
crack_3601 = InvokeC(S_3596, "path", ref _mc3612[448], Lit(ref _sh[114], _ln[114], ((V)("none")), ((V)("#c9a87c")), ((V)(0.9)), ((V)("round")), ((V)("round"))));
spk_3602 = InvokeC(S_3596, "path", ref _mc3612[449], Lit(ref _sh[115], _ln[115], ((V)("#d8c09c")), ((V)(0.55))));
open_3603 = InvokeC(S_3596, "path", ref _mc3612[450], Lit(ref _sh[116], _ln[116], ((V)("#fffdf6"))));
yolk_3604 = InvokeC(S_3596, "path", ref _mc3612[452], Lit(ref _sh[118], _ln[118], InvokeC(S_3596, "rgrad", ref _mc3612[451], ((V)("sny")), Arr(Arr(((V)(0D)), ((V)("#fff3a8"))), Arr(((V)(0.6)), ((V)("#ffc42c"))), Arr(((V)(1D)), ((V)("#ef9410")))), Lit(ref _sh[117], _ln[117], ((V)("42%")), ((V)("35%")), ((V)("70%"))))));
capE_3605 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], InvokeC(S_3596, "f", ref _mc3612[453], sk_3597)), GetC(S_3596, "gB", ref _ic3632[572]));
capL_3606 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[120], _ln[120], ((V)("none")), ((V)("#c9a87c")), ((V)(0.8))), GetC(S_3596, "gB", ref _ic3632[573]));
SP_3607 = InvokeC(Array_from(Lit(ref _sh[121], _ln[121], ((V)(18D))), FnTup((V _arrowThis3653, int _argc3645, V __3651, V i_3652, V _a3649, V _a3650, V[] _rest3646) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_3652) * 3.7))))) * TAU_9))), ((V)((16D + (ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_3652) * 5.9))))) * 72D)))));
}, 2, "", true)), "filter", ref _mc3612[454], Fn((V _arrowThis3644, int _argc3633, V _a3635, V _a3636, V _a3637, V _a3638, V[] _rest3634) => {
V f_3641 = default;
V y_3643 = default;
{ V _t3639 = ListOf(_a3635);
{ V _t3640 = GetIdx(_t3639, 0D);
f_3641 = _t3640; }
{ V _t3642 = GetIdx(_t3639, 1D);
y_3643 = _t3642; }
}
return (!((((System.Math.Abs(FdLibm.Atan2(FdLibm.Sin(ToNum(f_3641)), FdLibm.Cos(ToNum(f_3641)))) < 0.55) && GtN(y_3643, 50D)) && LtN(y_3643, 72D))) ? V.True : V.False);
}, 1, "", true));
OS_3608 = InvokeC(O_3598, "filter", ref _mc3612[455], Fn((V _arrowThis3662, int _argc3654, V p_3660, V i_3661, V _a3658, V _a3659, V[] _rest3655) => {
return (((ToNum(i_3661) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true));
roll_3609 = Fn((V _arrowThis3673, int _argc3663, V a_3669, V P_3670, V G_3671, V sy_3672, V[] _rest3664) => {
MC[] _mc3695 = _mc;
IC[] _ic3681 = _ic;
double c_3674 = 0;
double s_3675 = 0;
V lf_3676 = default;
V px_3677 = default;
V cx_3678 = default;
double cy_3679 = 0;
double my_3680 = 0;
c_3674 = FdLibm.Cos(ToNum(a_3669));
s_3675 = FdLibm.Sin(ToNum(a_3669));
lf_3676 = (((V)(ToNum(GetC(P_3670, "lift", ref _ic3681[574])))) is var _t3682 && Truthy(_t3682) ? _t3682 : ((V)(0D)));
px_3677 = (((V)(ToNum(GetC(P_3670, "x", ref _ic3681[575])))) is var _t3683 && Truthy(_t3683) ? _t3683 : ((V)(0D)));
cx_3678 = Add(((V)(50D)), px_3677);
cy_3679 = ((ToNum(G_3671) - ToNum(lf_3676)) - ((ToNum(G_3671) - 56D) * ToNum(sy_3672)));
my_3680 = (-1000000000D);
InvokeC(OS_3608, "forEach", ref _mc3695[456], Fn((V _arrowThis3691, int _argc3684, V p_3690, V _a3687, V _a3688, V _a3689, V[] _rest3685) => {
V gx_3692 = default;
double gy_3693 = 0;
double y_3694 = 0;
gx_3692 = Add(GetI(p_3690, 0), px_3677);
gy_3693 = ((ToNum(G_3671) - ToNum(lf_3676)) - ((ToNum(G_3671) - ToNum(GetI(p_3690, 1))) * ToNum(sy_3672)));
y_3694 = ((cy_3679 + ((ToNum(gx_3692) - ToNum(cx_3678)) * s_3675)) + ((gy_3693 - cy_3679) * c_3674));
if ((y_3694 > my_3680)) {
my_3680 = y_3694;
}
return default;
}, 1, "", true));
return Lit(ref _sh[122], _ln[122], ((V)(c_3674)), ((V)(s_3675)), cx_3678, ((V)(cy_3679)), ((V)((my_3680 - (ToNum(G_3671) - ToNum(lf_3676))))));
return default;
}, 4, "", true);
return Lit(ref _sh[123], _ln[123], O_3598, rT_3599, ((V)(YK_3600)), crack_3601, spk_3602, open_3603, yolk_3604, capE_3605, capL_3606, SP_3607, roll_3609, ((V)(30D)), ((V)(30D)), ((V)(88D)), Fn((V _arrowThis3704, int _argc3696, V dx_3702, V dy_3703, V _a3700, V _a3701, V[] _rest3697) => {
IC[] _ic3706 = _ic;
V r_3705 = default;
r_3705 = Call(rT_3599, V.Undef, Add(GetC(S_3596, "HY", ref _ic3706[576]), dy_3703));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_3705) * ToNum(r_3705)) - (ToNum(dx_3702) * ToNum(dx_3702))))) + 0.3)));
return default;
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self3707, int _argc3708, V B_3714, V D_3715, V _a3712, V _a3713, V[] _rest3709) => {
MC[] _mc3743 = _mc;
IC[] _ic3742 = _ic;
V P3_3716 = default;
V set_3717 = default;
V rT_3718 = default;
V YK_3719 = default;
V cap_3720 = default;
V wob_3721 = default;
V ring_3722 = default;
V y0_3723 = default;
V hp_3724 = default;
V rk_3725 = default;
V CA_3726 = default;
V cq_3727 = default;
double EL_3728 = 0;
V PE_3729 = default;
double yr_3730 = 0;
double yk_3731 = 0;
double lift_3732 = 0;
double tip_3733 = 0;
double ct_3734 = 0;
double st_3735 = 0;
Tup pv_3736 = default;
V cp_3737 = default;
V cl_3738 = default;
if (_self3707.IsNullish) _self3707 = GlobalV;
{ V _t3739 = D_3715;
if (_t3739.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3739));
{ V _t3740 = Get(_t3739, "P3");
P3_3716 = _t3740; }
{ V _t3741 = Get(_t3739, "set");
set_3717 = _t3741; } }
rT_3718 = GetC(B_3714, "rT", ref _ic3742[577]);
YK_3719 = GetC(B_3714, "YK", ref _ic3742[578]);
cap_3720 = Call(clamp_12, V.Undef, InvokeC(D_3715, "bv", ref _mc3743[458], ((V)("cap"))), ((V)(0D)), ((V)(1.2)));
wob_3721 = Call(clamp_12, V.Undef, InvokeC(D_3715, "bv", ref _mc3743[460], ((V)("wob"))), ((V)(0D)), ((V)(1.6)));
ring_3722 = Fn((V _arrowThis3753, int _argc3744, V r_3750, V y_3751, V n_3752, V _a3749, V[] _rest3745) => {
return Array_from(Lit(ref _sh[124], _ln[124], n_3752), Fn((V _arrowThis3762, int _argc3754, V __3760, V k_3761, V _a3758, V _a3759, V[] _rest3755) => {
double f_3763 = 0;
f_3763 = ((ToNum(k_3761) / ToNum(n_3752)) * TAU_9);
return Call(P3_3716, V.Undef, ((V)((50D + (ToNum(r_3750) * FdLibm.Sin(f_3763))))), y_3751, ((V)((ToNum(r_3750) * FdLibm.Cos(f_3763)))));
return default;
}, 2, "", true));
}, 3, "", true);
y0_3723 = (GtN(cap_3720, 0.02) ? YK_3719 : ((V)(12.2)));
hp_3724 = Arr();
{
double i_3764 = 0;
i_3764 = 0D;
while (true) {
if (!((i_3764 <= 18D))) break;
V y_3766 = default;
y_3766 = Add(y0_3723, ((V)((((91.8 - ToNum(y0_3723)) * i_3764) / 18D))));
InvokeSpread(hp_3724, "push", new ArrBuilder().Spread(Call(ring_3722, V.Undef, Call(rT_3718, V.Undef, y_3766), y_3766, ((V)(24D)))).V);
i_3764++;
}
}
SetC(B_3714, "d", InvokeC(D_3715, "hull", ref _mc3743[461], hp_3724), ref _ic3742[579]);
Call(set_3717, V.Undef, GetC(B_3714, "spk", ref _ic3742[580]), ((V)("d")), (InvokeC(InvokeC(InvokeC(GetC(B_3714, "SP", ref _ic3742[582]), "filter", ref _mc3743[462], Fn((V _arrowThis3791, int _argc3780, V _a3782, V _a3783, V _a3784, V _a3785, V[] _rest3781) => {
V f_3788 = default;
V y_3790 = default;
{ V _t3786 = ListOf(_a3782);
{ V _t3787 = GetIdx(_t3786, 0D);
f_3788 = _t3787; }
{ V _t3789 = GetIdx(_t3786, 1D);
y_3790 = _t3789; }
}
return ((Gt(y_3790, Add(y0_3723, ((V)(1D)))) && GtN(Invoke(D_3715, "facing", ((V)((50D + (ToNum(Call(rT_3718, V.Undef, y_3790)) * FdLibm.Sin(ToNum(f_3788)))))), y_3790, ((V)((ToNum(Call(rT_3718, V.Undef, y_3790)) * FdLibm.Cos(ToNum(f_3788))))), ((V)(FdLibm.Sin(ToNum(f_3788)))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(f_3788))))), 0.05)) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc3743[463], Fn((V _arrowThis3778, int _argc3767, V _a3769, V _a3770, V _a3771, V _a3772, V[] _rest3768) => {
IC[] _ic3779 = _ic;
V f_3775 = default;
V y_3777 = default;
{ V _t3773 = ListOf(_a3769);
{ V _t3774 = GetIdx(_t3773, 0D);
f_3775 = _t3774; }
{ V _t3776 = GetIdx(_t3773, 1D);
y_3777 = _t3776; }
}
return Call(circD_19, V.Undef, Call(P3_3716, V.Undef, ((V)((50D + (ToNum(Add(Call(rT_3718, V.Undef, y_3777), ((V)(0.1)))) * FdLibm.Sin(ToNum(f_3775)))))), y_3777, ((V)((ToNum(Add(Call(rT_3718, V.Undef, y_3777), ((V)(0.1)))) * FdLibm.Cos(ToNum(f_3775)))))), ((V)((0.75 * ToNum(GetC(D_3715, "kS", ref _ic3779[581]))))));
}, 1, "", true)), "join", ref _mc3743[464], ((V)(""))) is var _t3792 && Truthy(_t3792) ? _t3792 : ((V)("M0 0"))));
rk_3725 = Call(rT_3718, V.Undef, YK_3719);
CA_3726 = InvokeC(GetC(SN_45, "h", ref _ic3742[583]), "frontArc", ref _mc3743[465], D_3715, rk_3725, YK_3719, ((V)(72D)));
cq_3727 = InvokeC(CA_3726, "map", ref _mc3743[466], Fn((V _arrowThis3801, int _argc3793, V f_3799, V i_3800, V _a3797, V _a3798, V[] _rest3794) => {
return Call(P3_3716, V.Undef, ((V)((50D + (ToNum(Add(rk_3725, ((V)(0.1)))) * FdLibm.Sin(ToNum(f_3799)))))), Add(YK_3719, ((V)((NumTruthy((ToNum(i_3800) % 2D)) ? (-1.6) : 1.4)))), ((V)((ToNum(Add(rk_3725, ((V)(0.1)))) * FdLibm.Cos(ToNum(f_3799))))));
}, 2, "", true));
if (LeN(cap_3720, 0.02)) {
Call(set_3717, V.Undef, GetC(B_3714, "crack", ref _ic3742[584]), ((V)("d")), (Call(runs_21, V.Undef, cq_3727, InvokeC(cq_3727, "map", ref _mc3743[467], Fn((V _arrowThis3808, int _argc3802, V _a3804, V _a3805, V _a3806, V _a3807, V[] _rest3803) => {
return (true ? V.True : V.False);
}, 0, "", true))) is var _t3809 && Truthy(_t3809) ? _t3809 : ((V)("M0 0"))));
InvokeC(Arr(((V)("open")), ((V)("yolk")), ((V)("capE")), ((V)("capL"))), "forEach", ref _mc3743[468], Fn((V _arrowThis3817, int _argc3810, V k_3816, V _a3813, V _a3814, V _a3815, V[] _rest3811) => {
return Call(set_3717, V.Undef, GetK(B_3714, k_3816), ((V)("d")), ((V)("M0 0")));
}, 1, "", true));
return default;
}
Call(set_3717, V.Undef, GetC(B_3714, "crack", ref _ic3742[585]), ((V)("d")), ((V)("M0 0")));
EL_3728 = 0.22;
PE_3729 = FnTup((V _arrowThis3827, int _argc3818, V x_3824, V y_3825, V z_3826, V _a3823, V[] _rest3819) => {
MC[] _mc3829 = _mc;
Tup p_3828 = default;
p_3828 = CallT(P3_3716, V.Undef, x_3824, y_3825, z_3826);
return new Tup(p_3828.Get(0), Add(p_3828.Get(1), ((V)((EL_3728 * (ToNum(InvokeC(D_3715, "Z3", ref _mc3829[469], x_3824, y_3825, z_3826)) - ToNum(rk_3725)))))));
return default;
}, 3, "", true);
Call(set_3717, V.Undef, GetC(B_3714, "open", ref _ic3742[586]), ((V)("d")), Call(polyW_18, V.Undef, Array_from(Lit(ref _sh[125], _ln[125], ((V)(36D))), FnTup((V _arrowThis3838, int _argc3830, V __3836, V k_3837, V _a3834, V _a3835, V[] _rest3831) => {
double f_3839 = 0;
f_3839 = ((ToNum(k_3837) / 36D) * TAU_9);
return CallT(PE_3729, V.Undef, ((V)((50D + (ToNum(rk_3725) * FdLibm.Sin(f_3839))))), YK_3719, ((V)((ToNum(rk_3725) * FdLibm.Cos(f_3839)))));
return default;
}, 2, "", true))));
yr_3730 = ((ToNum(rk_3725) * 0.62) * (1D + ((ToNum(wob_3721) * 0.06) * FdLibm.Sin((ToNum(GetC(D_3715, "ts", ref _ic3742[587])) * 15D)))));
yk_3731 = ((ToNum(YK_3719) - 1.2) - ((ToNum(wob_3721) * 0.6) * FdLibm.Sin((ToNum(GetC(D_3715, "ts", ref _ic3742[588])) * 17D))));
Call(set_3717, V.Undef, GetC(B_3714, "yolk", ref _ic3742[589]), ((V)("d")), Call(polyW_18, V.Undef, Array_from(Lit(ref _sh[126], _ln[126], ((V)(30D))), FnTup((V _arrowThis3848, int _argc3840, V __3846, V k_3847, V _a3844, V _a3845, V[] _rest3841) => {
double f_3849 = 0;
f_3849 = ((ToNum(k_3847) / 30D) * TAU_9);
return CallT(PE_3729, V.Undef, ((V)((50D + (yr_3730 * FdLibm.Sin(f_3849))))), ((V)(yk_3731)), ((V)((yr_3730 * FdLibm.Cos(f_3849)))));
return default;
}, 2, "", true))));
lift_3732 = (ToNum(cap_3720) * 11D);
tip_3733 = (((ToNum(cap_3720) * 58D) * System.Math.PI) / 180D);
ct_3734 = FdLibm.Cos(tip_3733);
st_3735 = FdLibm.Sin(tip_3733);
pv_3736 = new Tup(((V)(50D)), YK_3719, ((V)((-ToNum(rk_3725)))));
cp_3737 = Arr();
{
double i_3850 = 0;
i_3850 = 0D;
while (true) {
if (!((i_3850 <= 8D))) break;
double y_3852 = 0;
V r_3853 = default;
y_3852 = (12.2 + (((ToNum(YK_3719) - 12.2) * i_3850) / 8D));
r_3853 = Call(rT_3718, V.Undef, ((V)(y_3852)));
{
double k_3854 = 0;
k_3854 = 0D;
while (true) {
if (!((k_3854 < 20D))) break;
double f_3856 = 0;
double x_3857 = 0;
double z_3858 = 0;
double vy_3859 = 0;
double vz_3860 = 0;
f_3856 = ((k_3854 / 20D) * TAU_9);
x_3857 = (50D + (ToNum(r_3853) * FdLibm.Sin(f_3856)));
z_3858 = (ToNum(r_3853) * FdLibm.Cos(f_3856));
vy_3859 = (y_3852 - ToNum(pv_3736.Get(1)));
vz_3860 = (z_3858 - ToNum(pv_3736.Get(2)));
PushC(cp_3737, ref _mc3743[470], Call(P3_3716, V.Undef, ((V)(x_3857)), ((V)(((ToNum(Add(pv_3736.Get(1), ((V)((vy_3859 * ct_3734))))) - (vz_3860 * st_3735)) - lift_3732))), Add(Add(pv_3736.Get(2), ((V)((vy_3859 * st_3735)))), ((V)((vz_3860 * ct_3734))))));
k_3854++;
}
}
i_3850++;
}
}
Call(set_3717, V.Undef, GetC(B_3714, "capE", ref _ic3742[590]), ((V)("d")), InvokeC(D_3715, "hull", ref _mc3743[471], cp_3737));
cl_3738 = Arr();
{
double k_3861 = 0;
k_3861 = 0D;
while (true) {
if (!((k_3861 <= 24D))) break;
double f_3863 = 0;
double x_3864 = 0;
double z_3865 = 0;
double vz_3866 = 0;
f_3863 = (((-System.Math.PI) / 2D) + ((System.Math.PI * k_3861) / 24D));
x_3864 = (50D + (ToNum(rk_3725) * FdLibm.Sin(f_3863)));
z_3865 = (ToNum(rk_3725) * FdLibm.Cos(f_3863));
vz_3866 = (z_3865 - ToNum(pv_3736.Get(2)));
PushC(cl_3738, ref _mc3743[472], Call(P3_3716, V.Undef, ((V)(x_3864)), ((V)(((ToNum(pv_3736.Get(1)) - (vz_3866 * st_3735)) - lift_3732))), Add(pv_3736.Get(2), ((V)((vz_3866 * ct_3734))))));
k_3861++;
}
}
Call(set_3717, V.Undef, GetC(B_3714, "capL", ref _ic3742[591]), ((V)("d")), Call(runs_21, V.Undef, cl_3738, InvokeC(cl_3738, "map", ref _mc3743[473], Fn((V _arrowThis3873, int _argc3867, V _a3869, V _a3870, V _a3871, V _a3872, V[] _rest3868) => {
return (true ? V.True : V.False);
}, 0, "", true))));
return default;
}, 2, "draw", false)).V, ref _ic52[592]);
SetC(MODELS_44, "khinki", NewObj(2).Put("setup", Fn((V _self3874, int _argc3875, V S_3881, V _a3878, V _a3879, V _a3880, V[] _rest3876) => {
MC[] _mc3906 = _mc;
V sk_3882 = default;
V O_3883 = default;
V rT_3884 = default;
V KN_3885 = default;
V kn_3886 = default;
V KF_3887 = default;
double Y0_3888 = 0;
double Y1_3889 = 0;
V tw_3890 = default;
V xw_3891 = default;
V dep_3892 = default;
V PG_3893 = default;
V LN_3894 = default;
V knob_3895 = default;
V KG_3896 = default;
V KL_3897 = default;
V pep_3898 = default;
V cone_3899 = default;
V kp_3900 = default;
V PE_3901 = default;
double LC_3902 = 0;
V limb_3903 = default;
if (_self3874.IsNullish) _self3874 = GlobalV;
{ V _t3904 = S_3881;
if (_t3904.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3904));
{ V _t3905 = Get(_t3904, "sk");
sk_3882 = _t3905; } }
O_3883 = InvokeC(S_3881, "outline", ref _mc3906[474], sk_3882, ((V)(80D)));
rT_3884 = Fn((V _arrowThis3914, int _argc3907, V y_3913, V _a3910, V _a3911, V _a3912, V[] _rest3908) => {
return Call(halfW_39, V.Undef, O_3883, Call(clamp_12, V.Undef, y_3913, ((V)(27.6)), ((V)(90.2))));
}, 1, "", true);
KN_3885 = Fn((V _arrowThis3922, int _argc3915, V y_3921, V _a3918, V _a3919, V _a3920, V[] _rest3916) => {
return ((V)((GeN(y_3921, 20.5) ? (6.9 - ((28.5 - ToNum(y_3921)) * 0.16)) : (5.62 * System.Math.Sqrt(Max(0D, (1D - Pow(((20.5 - ToNum(y_3921)) / 3.6), 2D))))))));
}, 1, "", true);
kn_3886 = GetI(InvokeC(S_3881, "hide", ref _mc3906[477], Fn((V _arrowThis3930, int _argc3923, V q_3929, V _a3926, V _a3927, V _a3928, V[] _rest3924) => {
MC[] _mc3932 = _mc;
IC[] _ic3931 = _ic;
return (GetC(q_3929, "inBody", ref _ic3931[593]) is var _t3933 && !Truthy(_t3933) ? _t3933 : InvokeC(NewRegExp(RX12, "^url\\(#k", ""), "test", ref _mc3932[476], InvokeC(S_3881, "f", ref _mc3932[475], q_3929)));
}, 1, "", true)), 0);
KF_3887 = (Truthy(kn_3886) ? InvokeC(S_3881, "f", ref _mc3906[478], kn_3886) : ((V)("#e3c895")));
InvokeC(S_3881, "hide", ref _mc3906[480], Fn((V _arrowThis3941, int _argc3934, V q_3940, V _a3937, V _a3938, V _a3939, V[] _rest3935) => {
MC[] _mc3943 = _mc;
IC[] _ic3942 = _ic;
return (GetC(q_3940, "inBody", ref _ic3942[594]) is var _t3944 && !Truthy(_t3944) ? _t3944 : InvokeC(S_3881, "dk", ref _mc3943[479], q_3940));
}, 1, "", true));
Y0_3888 = 28.2;
Y1_3889 = 90D;
tw_3890 = Fn((V _arrowThis3952, int _argc3945, V y_3951, V _a3948, V _a3949, V _a3950, V[] _rest3946) => {
return ((V)((0.55 * Pow((1D - H408(((ToNum(y_3951) - Y0_3888) / 30.8), 0D, 1D)), 2D))));
}, 1, "", true);
xw_3891 = Fn((V _arrowThis3960, int _argc3953, V y_3959, V _a3956, V _a3957, V _a3958, V[] _rest3954) => {
return ((V)(Pow((1D - H408(((ToNum(y_3959) - Y0_3888) / 44D), 0D, 1D)), 2D)));
}, 1, "", true);
dep_3892 = Fn((V _arrowThis3968, int _argc3961, V y_3967, V _a3964, V _a3965, V _a3966, V[] _rest3962) => {
return ((V)((LeN(y_3967, 59D) ? (0.8 + (3D * Pow((1D - H408(((ToNum(y_3967) - Y0_3888) / 30.8), 0D, 1D)), 0.8))) : (LeN(y_3967, 81D) ? (0.8 + (0.55 * FdLibm.Sin(((((ToNum(y_3967) - 59D) / 22D) * System.Math.PI) / 2D)))) : (0.4 + (0.95 * FdLibm.Cos(((H408(((ToNum(y_3967) - 81D) / 9D), 0D, 1D) * System.Math.PI) / 2D))))))));
}, 1, "", true);
PG_3893 = InvokeC(S_3881, "g", ref _mc3906[481]);
LN_3894 = InvokeC(S_3881, "g", ref _mc3906[482]);
knob_3895 = InvokeC(S_3881, "path", ref _mc3906[483], Lit(ref _sh[127], _ln[127], KF_3887));
KG_3896 = InvokeC(S_3881, "g", ref _mc3906[484]);
KL_3897 = InvokeC(S_3881, "g", ref _mc3906[485]);
pep_3898 = InvokeC(S_3881, "path", ref _mc3906[486], Lit(ref _sh[128], _ln[128], ((V)("#3e3028"))));
cone_3899 = Call(longSet_32, V.Undef, S_3881, Lit(ref _sh[129], _ln[129], ((V)(18D)), ((V)(((-TAU_9) / 36D))), rT_3884, ((V)(Y0_3888)), ((V)(Y1_3889)), ((V)(24D)), Arr(((V)(28.2)), ((V)(36D)), ((V)(45D)), ((V)(56D)), ((V)(68D)), ((V)(79D)), ((V)(89.6))), tw_3890, dep_3892, Arr(((V)("#b08c56")), ((V)("#ead6ac")), ((V)("#fdf3dc"))), ((V)("#a68552")), ((V)(0.6)), Arr(Arr(((V)(0D)), ((V)(0.8))), Arr(((V)(0.45)), ((V)(0.55))), Arr(((V)(0.8)), ((V)(0.34))), Arr(((V)(1D)), ((V)(0.2))))), PG_3893, LN_3894);
kp_3900 = Call(pleatSet_29, V.Undef, Lit(ref _sh[130], _ln[130], ((V)(7D)), KN_3885, ((V)(18.2)), ((V)(28.8)), ((V)(28.8)), ((V)(0.3)), Fn((V _arrowThis3976, int _argc3969, V u_3975, V _a3972, V _a3973, V _a3974, V[] _rest3970) => {
return ((V)((1.25 * (1D - ToNum(u_3975)))));
}, 1, "tw", true), Fn((V _arrowThis3983, int _argc3977, V _a3979, V _a3980, V _a3981, V _a3982, V[] _rest3978) => {
return ((V)(1D));
}, 0, "dep", true), Arr(((V)("#a8844e")), ((V)("#e2c896")), ((V)("#fff6e2"))), ((V)("#9c7a48")), ((V)(0.55))), KG_3896, KL_3897);
PE_3901 = InvokeC(Array_from(Lit(ref _sh[132], _ln[132], ((V)(26D))), FnTup((V _arrowThis4013, int _argc4005, V __4011, V i_4012, V _a4009, V _a4010, V[] _rest4006) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_4012) * 4.1))))) * TAU_9))), ((V)((31D + (ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_4012) * 2.3))))) * 22D)))));
}, 2, "", true)), "concat", ref _mc3906[489], InvokeC(InvokeC(Array_from(Lit(ref _sh[131], _ln[131], ((V)(30D))), FnTup((V _arrowThis4004, int _argc3996, V __4002, V i_4003, V _a4000, V _a4001, V[] _rest3997) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4003) * 3.7) + 9D))))) * TAU_9))), ((V)((58D + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4003) * 1.9) + 4D))))) * 29D)))));
}, 2, "", true)), "filter", ref _mc3906[487], Fn((V _arrowThis3995, int _argc3984, V _a3986, V _a3987, V _a3988, V _a3989, V[] _rest3985) => {
V f_3992 = default;
V y_3994 = default;
{ V _t3990 = ListOf(_a3986);
{ V _t3991 = GetIdx(_t3990, 0D);
f_3992 = _t3991; }
{ V _t3993 = GetIdx(_t3990, 1D);
y_3994 = _t3993; }
}
return (!((LtN(y_3994, 84D) && (System.Math.Abs(FdLibm.Atan2(FdLibm.Sin(ToNum(f_3992)), FdLibm.Cos(ToNum(f_3992)))) < 0.75))) ? V.True : V.False);
}, 1, "", true)), "slice", ref _mc3906[488], ((V)(0D)), ((V)(14D))));
LC_3902 = 0D;
limb_3903 = Fn((V _arrowThis4027, int _argc4014, V q_4020, V kind_4021, V c_4022, V ax_4023, V[] _rest4015) => {
MC[] _mc4083 = _mc;
IC[] _ic4044 = _ic;
V ar_4028 = default;
double N_4029 = 0;
double H_4030 = 0;
double ph_4031 = 0;
double th0_4032 = 0;
double th1_4033 = 0;
double NS_4034 = 0;
double BE_4035 = 0;
V S3_4036 = default;
V P2_4037 = default;
V NV_4038 = default;
V BR_4039 = default;
V TH_4040 = default;
JsStrBuf dL_4041 = null;
JsStrBuf dD_4042 = null;
JsStrBuf dG_4043 = null;
V E_4024 = default;
V R_4025 = default;
V glob_4026 = default;
E_4024 = (_argc4014 > 4 ? _rest4015[0] : V.Undef);
R_4025 = (_argc4014 > 5 ? _rest4015[1] : V.Undef);
glob_4026 = (_argc4014 > 6 ? _rest4015[2] : V.Undef);
ar_4028 = (SEqS(kind_4021, "arm") ? V.True : V.False);
if (!(Truthy(GetC(q_4020, "dec", ref _ic4044[595])))) {
V u_4045 = default;
V gr_4046 = default;
V fd_4047 = default;
u_4045 = ((V)(JsStrBuf.Begin().S("kl").N(LC_3902++).V(GetC(S_3881, "u", ref _ic4044[596])).End()));
gr_4046 = Fn((V _arrowThis4057, int _argc4048, V n_4054, V col_4055, V st_4056, V _a4053, V[] _rest4049) => {
MC[] _mc4072 = _mc;
IC[] _ic4059 = _ic;
V g_4058 = default;
g_4058 = Call(el_14, V.Undef, ((V)("linearGradient")), Lit(ref _sh[133], _ln[133], Add(n_4054, u_4045), ((V)("userSpaceOnUse")), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))), GetC(S_3881, "df", ref _ic4059[597]));
InvokeC(st_4056, "forEach", ref _mc4072[490], Fn((V _arrowThis4071, int _argc4060, V _a4062, V _a4063, V _a4064, V _a4065, V[] _rest4061) => {
V o_4068 = default;
V op_4070 = default;
{ V _t4066 = ListOf(_a4062);
{ V _t4067 = GetIdx(_t4066, 0D);
o_4068 = _t4067; }
{ V _t4069 = GetIdx(_t4066, 1D);
op_4070 = _t4069; }
}
return Call(el_14, V.Undef, ((V)("stop")), Lit(ref _sh[134], _ln[134], o_4068, col_4055, op_4070), g_4058);
}, 1, "", true));
return g_4058;
return default;
}, 3, "", true);
fd_4047 = (Truthy(ar_4028) ? Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(0.45)), ((V)(0.85))), Arr(((V)(0.92)), ((V)(0D)))) : Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))));
SetC(q_4020, "dGr", Arr(Call(gr_4046, V.Undef, ((V)("d")), ((V)("#8a6436")), fd_4047), Call(gr_4046, V.Undef, ((V)("l")), ((V)("#fffaf0")), fd_4047), Call(gr_4046, V.Undef, ((V)("g")), ((V)("#a68552")), fd_4047)), ref _ic4044[598]);
SetC(q_4020, "dec", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, GetC(GetC(q_4020, "e", ref _ic4044[599]), "parentNode", ref _ic4044[600]), GetC(GetC(q_4020, "e", ref _ic4044[601]), "nextSibling", ref _ic4044[602])), ref _ic4044[603]);
SetC(q_4020, "dD", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[135], _ln[135], ((V)(JsStrBuf.Begin().S("url(#d").V(u_4045).S(")").End())), ((V)(0.2))), GetC(q_4020, "dec", ref _ic4044[604])), ref _ic4044[605]);
SetC(q_4020, "dL", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[136], _ln[136], ((V)(JsStrBuf.Begin().S("url(#l").V(u_4045).S(")").End())), ((V)(0.45))), GetC(q_4020, "dec", ref _ic4044[606])), ref _ic4044[607]);
SetC(q_4020, "dG", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[137], _ln[137], ((V)("none")), ((V)(JsStrBuf.Begin().S("url(#g").V(u_4045).S(")").End())), ((V)(0.42)), ((V)("round")), ((V)("round")), ((V)(0.7))), GetC(q_4020, "dec", ref _ic4044[608])), ref _ic4044[609]);
}
N_4029 = (Truthy(ar_4028) ? 8D : 10D);
H_4030 = (System.Math.PI / N_4029);
ph_4031 = (Truthy(ar_4028) ? 0D : H_4030);
th0_4032 = (Truthy(ar_4028) ? 0.04 : 0.14);
th1_4033 = (Truthy(ar_4028) ? 0.84 : 0.9);
NS_4034 = 8D;
BE_4035 = 0.38;
{
Tup r0_4073 = default;
Tup t0_4074 = default;
r0_4073 = CallT(glob_4026, V.Undef, ((V)((ToNum(GetI(c_4022, 0)) - ToNum(GetI(GetI(ax_4023, 1), 0))))), ((V)((ToNum(GetI(c_4022, 1)) - ToNum(GetI(GetI(ax_4023, 1), 1))))));
t0_4074 = CallT(glob_4026, V.Undef, Add(GetI(c_4022, 0), GetI(GetI(ax_4023, 1), 0)), Add(GetI(c_4022, 1), GetI(GetI(ax_4023, 1), 1)));
InvokeC(GetC(q_4020, "dGr", ref _ic4044[610]), "forEach", ref _mc4083[491], Fn((V _arrowThis4082, int _argc4075, V g_4081, V _a4078, V _a4079, V _a4080, V[] _rest4076) => {
Call(SA_31, V.Undef, g_4081, ((V)("x1")), ((V)(H103(ToNum(r0_4073.Get(0))))));
Call(SA_31, V.Undef, g_4081, ((V)("y1")), ((V)(H103(ToNum(r0_4073.Get(1))))));
Call(SA_31, V.Undef, g_4081, ((V)("x2")), ((V)(H103(ToNum(t0_4074.Get(0))))));
Call(SA_31, V.Undef, g_4081, ((V)("y2")), ((V)(H103(ToNum(t0_4074.Get(1))))));
return default;
}, 1, "", true));
}
S3_4036 = FnTup((V _arrowThis4092, int _argc4084, V th_4090, V f_4091, V _a4088, V _a4089, V[] _rest4085) => {
return new Tup(((V)((FdLibm.Sin(ToNum(th_4090)) * FdLibm.Sin(ToNum(f_4091))))), ((V)((-FdLibm.Cos(ToNum(th_4090))))), ((V)((FdLibm.Sin(ToNum(th_4090)) * FdLibm.Cos(ToNum(f_4091))))));
}, 2, "", true);
P2_4037 = Fn((V _arrowThis4100, int _argc4093, V s_4099, V _a4096, V _a4097, V _a4098, V[] _rest4094) => {
return Call(glob_4026, V.Undef, Add(Add(Add(GetI(c_4022, 0), ((V)((ToNum(GetI(s_4099, 0)) * ToNum(GetI(GetI(ax_4023, 0), 0)))))), ((V)((ToNum(GetI(s_4099, 1)) * ToNum(GetI(GetI(ax_4023, 1), 0)))))), ((V)((ToNum(GetI(s_4099, 2)) * ToNum(GetI(GetI(ax_4023, 2), 0)))))), Add(Add(Add(GetI(c_4022, 1), ((V)((ToNum(GetI(s_4099, 0)) * ToNum(GetI(GetI(ax_4023, 0), 1)))))), ((V)((ToNum(GetI(s_4099, 1)) * ToNum(GetI(GetI(ax_4023, 1), 1)))))), ((V)((ToNum(GetI(s_4099, 2)) * ToNum(GetI(GetI(ax_4023, 2), 1)))))));
}, 1, "", true);
NV_4038 = FnTup((V _arrowThis4108, int _argc4101, V s_4107, V _a4104, V _a4105, V _a4106, V[] _rest4102) => {
V n_4109 = default;
V l_4110 = default;
n_4109 = Arr(((V)(0D)), ((V)(0D)), ((V)(0D)));
{
double i_4111 = 0;
i_4111 = 0D;
while (true) {
if (!((i_4111 < 3D))) break;
double k_4113 = 0;
k_4113 = (ToNum(GetIdx(s_4107, i_4111)) / ToNum(GetIdx(R_4025, i_4111)));
{
double j_4114 = 0;
j_4114 = 0D;
while (true) {
if (!((j_4114 < 3D))) break;
OpSetK(n_4109, ((V)(j_4114)), 0, ((V)((k_4113 * ToNum(GetIdx(GetIdx(E_4024, i_4111), j_4114))))));
j_4114++;
}
}
i_4111++;
}
}
l_4110 = (((V)(Hypot(ToNum(GetI(n_4109, 0)), ToNum(GetI(n_4109, 1)), ToNum(GetI(n_4109, 2))))) is var _t4116 && Truthy(_t4116) ? _t4116 : ((V)(1D)));
return new Tup(((V)((ToNum(GetI(n_4109, 0)) / ToNum(l_4110)))), ((V)((ToNum(GetI(n_4109, 1)) / ToNum(l_4110)))), ((V)((ToNum(GetI(n_4109, 2)) / ToNum(l_4110)))));
return default;
}, 1, "", true);
BR_4039 = Fn((V _arrowThis4124, int _argc4117, V n_4123, V _a4120, V _a4121, V _a4122, V[] _rest4118) => {
return ((V)((((ToNum(GetI(n_4123, 0)) * ToNum(GetI(LV_27, 0))) + (ToNum(GetI(n_4123, 1)) * ToNum(GetI(LV_27, 1)))) + (ToNum(GetI(n_4123, 2)) * ToNum(GetI(LV_27, 2))))));
}, 1, "", true);
TH_4040 = Array_from(Lit(ref _sh[138], _ln[138], ((V)((NS_4034 + 1D)))), Fn((V _arrowThis4133, int _argc4125, V __4131, V i_4132, V _a4129, V _a4130, V[] _rest4126) => {
return ((V)((System.Math.PI * (th0_4032 + (((th1_4033 - th0_4032) * ToNum(i_4132)) / NS_4034)))));
}, 2, "", true));
dL_4041 = JsStrBuf.Local("");
dD_4042 = JsStrBuf.Local("");
dG_4043 = JsStrBuf.Local("");
{
double k_4134 = 0;
k_4134 = 0D;
while (true) {
if (!((k_4134 < N_4029))) break;
double fg_4136 = 0;
V G3_4137 = default;
fg_4136 = (ph_4031 + ((k_4134 * 2D) * H_4030));
G3_4137 = InvokeC(TH_4040, "map", ref _mc4083[492], FnTup((V _arrowThis4145, int _argc4138, V th_4144, V _a4141, V _a4142, V _a4143, V[] _rest4139) => {
return CallT(S3_4036, V.Undef, th_4144, ((V)(fg_4136)));
}, 1, "", true));
dG_4043.V(Call(runs_21, V.Undef, InvokeC(G3_4137, "map", ref _mc4083[493], P2_4037), InvokeC(G3_4137, "map", ref _mc4083[494], Fn((V _arrowThis4153, int _argc4146, V s_4152, V _a4149, V _a4150, V _a4151, V[] _rest4147) => {
return (GtN(CallT(NV_4038, V.Undef, s_4152).Get(2), 0.03) ? V.True : V.False);
}, 1, "", true))));
{
double side_4154 = 0;
side_4154 = 0D;
while (true) {
if (!((side_4154 < 2D))) break;
double fa_4156 = 0;
double fb_4157 = 0;
double fm_4158 = 0;
V nm_4159 = default;
double d_4160 = 0;
V pd_4161 = default;
fa_4156 = (fg_4136 + (side_4154 * H_4030));
fb_4157 = (fa_4156 + H_4030);
fm_4158 = (fa_4156 + (H_4030 / 2D));
nm_4159 = Call(NV_4038, V.Undef, Call(S3_4036, V.Undef, ((V)((System.Math.PI / 2D))), ((V)(fm_4158))));
if (LtN(GetI(nm_4159, 2), 0.05)) {
goto _cont4155;
}
d_4160 = (ToNum(Call(BR_4039, V.Undef, Call(NV_4038, V.Undef, Call(S3_4036, V.Undef, ((V)((System.Math.PI / 2D))), ((V)((fm_4158 + (NumTruthy(side_4154) ? BE_4035 : (-BE_4035))))))))) - ToNum(Call(BR_4039, V.Undef, nm_4159)));
if ((System.Math.Abs(d_4160) < 0.03)) {
goto _cont4155;
}
pd_4161 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(InvokeC(TH_4040, "map", ref _mc4083[498], Fn((V _arrowThis4177, int _argc4170, V th_4176, V _a4173, V _a4174, V _a4175, V[] _rest4171) => {
return Call(P2_4037, V.Undef, Call(S3_4036, V.Undef, th_4176, ((V)(fa_4156))));
}, 1, "", true)), "concat", ref _mc4083[499], InvokeC(InvokeC(InvokeC(TH_4040, "slice", ref _mc4083[495]), "reverse", ref _mc4083[496]), "map", ref _mc4083[497], Fn((V _arrowThis4169, int _argc4162, V th_4168, V _a4165, V _a4166, V _a4167, V[] _rest4163) => {
return Call(P2_4037, V.Undef, Call(S3_4036, V.Undef, th_4168, ((V)(fb_4157))));
}, 1, "", true))), "map", ref _mc4083[500], pt_15), "join", ref _mc4083[501], ((V)("L")))).S("Z").End()));
if ((d_4160 > 0D)) {
dL_4041.V(pd_4161);
} else {
dD_4042.V(pd_4161);
}
_cont4155: ;
side_4154++;
}
}
k_4134++;
}
}
Call(SA_31, V.Undef, GetC(q_4020, "dL", ref _ic4044[611]), ((V)("d")), (((V)(dL_4041.Str)) is var _t4178 && Truthy(_t4178) ? _t4178 : ((V)("M0 0"))));
Call(SA_31, V.Undef, GetC(q_4020, "dD", ref _ic4044[612]), ((V)("d")), (((V)(dD_4042.Str)) is var _t4179 && Truthy(_t4179) ? _t4179 : ((V)("M0 0"))));
Call(SA_31, V.Undef, GetC(q_4020, "dG", ref _ic4044[613]), ((V)("d")), (((V)(dG_4043.Str)) is var _t4180 && Truthy(_t4180) ? _t4180 : ((V)("M0 0"))));
return default;
}, 7, "", true);
return Lit(ref _sh[139], _ln[139], O_3883, rT_3884, KN_3885, tw_3890, xw_3891, dep_3892, knob_3895, cone_3899, kp_3900, pep_3898, PE_3901, limb_3903, ((V)(37D)), ((V)(44D)), ((V)(88D)), Fn((V _arrowThis4189, int _argc4181, V dx_4187, V dy_4188, V _a4185, V _a4186, V[] _rest4182) => {
IC[] _ic4191 = _ic;
V r_4190 = default;
r_4190 = Call(rT_3884, V.Undef, Add(GetC(S_3881, "HY", ref _ic4191[614]), dy_4188));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_4190) * ToNum(r_4190)) - (ToNum(dx_4187) * ToNum(dx_4187))))) + 0.3)));
return default;
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self4192, int _argc4193, V B_4199, V D_4200, V _a4197, V _a4198, V[] _rest4194) => {
MC[] _mc4218 = _mc;
IC[] _ic4217 = _ic;
V P3_4201 = default;
V Z3_4202 = default;
V set_4203 = default;
V rT_4204 = default;
V kt_4205 = default;
V kq_4206 = default;
V hp_4207 = default;
V TW_4208 = default;
double sw_4209 = 0;
V KP_4210 = default;
V KZ_4211 = default;
V kh_4212 = default;
if (_self4192.IsNullish) _self4192 = GlobalV;
{ V _t4213 = D_4200;
if (_t4213.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4213));
{ V _t4214 = Get(_t4213, "P3");
P3_4201 = _t4214; }
{ V _t4215 = Get(_t4213, "Z3");
Z3_4202 = _t4215; }
{ V _t4216 = Get(_t4213, "set");
set_4203 = _t4216; } }
rT_4204 = GetC(B_4199, "rT", ref _ic4217[615]);
kt_4205 = Call(clamp_12, V.Undef, InvokeC(D_4200, "bv", ref _mc4218[503], ((V)("kt"))), ((V)((-1.2))), ((V)(1.2)));
kq_4206 = Call(clamp_12, V.Undef, InvokeC(D_4200, "bv", ref _mc4218[505], ((V)("knot"))), ((V)((-1.2))), ((V)(1.2)));
hp_4207 = Arr();
{
double i_4219 = 0;
i_4219 = 0D;
while (true) {
if (!((i_4219 <= 20D))) break;
double y_4221 = 0;
V r_4222 = default;
y_4221 = (27.6 + ((62.6 * i_4219) / 20D));
r_4222 = Call(rT_4204, V.Undef, ((V)(y_4221)));
{
double k_4223 = 0;
k_4223 = 0D;
while (true) {
if (!((k_4223 < 24D))) break;
double f_4225 = 0;
f_4225 = ((k_4223 / 24D) * TAU_9);
PushC(hp_4207, ref _mc4218[506], Call(P3_4201, V.Undef, ((V)((50D + (ToNum(r_4222) * FdLibm.Sin(f_4225))))), ((V)(y_4221)), ((V)((ToNum(r_4222) * FdLibm.Cos(f_4225))))));
k_4223++;
}
}
i_4219++;
}
}
SetC(B_4199, "d", InvokeC(D_4200, "hull", ref _mc4218[507], hp_4207), ref _ic4217[616]);
TW_4208 = Fn((V _arrowThis4233, int _argc4226, V y_4232, V _a4229, V _a4230, V _a4231, V[] _rest4227) => {
MC[] _mc4234 = _mc;
return Add(InvokeC(B_4199, "tw", ref _mc4234[508], y_4232), ((V)(((ToNum(kt_4205) * 0.6) * ToNum(InvokeC(B_4199, "xw", ref _mc4234[509], y_4232))))));
}, 1, "", true);
Call(longDraw_33, V.Undef, D_4200, GetC(B_4199, "cone", ref _ic4217[617]), P3_4201, Z3_4202, TW_4208);
Call(set_4203, V.Undef, GetC(B_4199, "pep", ref _ic4217[618]), ((V)("d")), (InvokeC(InvokeC(InvokeC(GetC(B_4199, "PE", ref _ic4217[620]), "filter", ref _mc4218[511], Fn((V _arrowThis4262, int _argc4251, V _a4253, V _a4254, V _a4255, V _a4256, V[] _rest4252) => {
V ff_4263 = default;
V f_4259 = default;
V y_4261 = default;
{ V _t4257 = ListOf(_a4253);
{ V _t4258 = GetIdx(_t4257, 0D);
f_4259 = _t4258; }
{ V _t4260 = GetIdx(_t4257, 1D);
y_4261 = _t4260; }
}
ff_4263 = Add(f_4259, Call(TW_4208, V.Undef, y_4261));
return (GtN(Invoke(D_4200, "facing", ((V)((50D + (ToNum(Call(rT_4204, V.Undef, y_4261)) * FdLibm.Sin(ToNum(ff_4263)))))), y_4261, ((V)((ToNum(Call(rT_4204, V.Undef, y_4261)) * FdLibm.Cos(ToNum(ff_4263))))), ((V)(FdLibm.Sin(ToNum(ff_4263)))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(ff_4263))))), 0.08) ? V.True : V.False);
return default;
}, 1, "", true)), "map", ref _mc4218[512], Fn((V _arrowThis4246, int _argc4235, V _a4237, V _a4238, V _a4239, V _a4240, V[] _rest4236) => {
MC[] _mc4249 = _mc;
IC[] _ic4250 = _ic;
V ff_4247 = default;
V r_4248 = default;
V f_4243 = default;
V y_4245 = default;
{ V _t4241 = ListOf(_a4237);
{ V _t4242 = GetIdx(_t4241, 0D);
f_4243 = _t4242; }
{ V _t4244 = GetIdx(_t4241, 1D);
y_4245 = _t4244; }
}
ff_4247 = Add(f_4243, Call(TW_4208, V.Undef, y_4245));
r_4248 = Add(Call(rT_4204, V.Undef, y_4245), ((V)((ToNum(InvokeC(B_4199, "dep", ref _mc4249[510], y_4245)) * 0.55))));
return Call(circD_19, V.Undef, Call(P3_4201, V.Undef, ((V)((50D + (ToNum(r_4248) * FdLibm.Sin(ToNum(ff_4247)))))), y_4245, ((V)((ToNum(r_4248) * FdLibm.Cos(ToNum(ff_4247)))))), ((V)((0.5 * ToNum(GetC(D_4200, "kS", ref _ic4250[619]))))));
return default;
}, 1, "", true)), "join", ref _mc4218[513], ((V)(""))) is var _t4264 && Truthy(_t4264) ? _t4264 : ((V)("M0 0"))));
sw_4209 = (((FdLibm.Sin((ToNum(GetC(D_4200, "ts", ref _ic4217[621])) * 1.6)) * 0.5) + (ToNum(GetC(D_4200, "ox", ref _ic4217[622])) * 0.25)) + (ToNum(kq_4206) * 3.5));
KP_4210 = Fn((V _arrowThis4274, int _argc4265, V x_4271, V y_4272, V z_4273, V _a4270, V[] _rest4266) => {
IC[] _ic4276 = _ic;
double u_4275 = 0;
u_4275 = H408(((28.8 - ToNum(y_4272)) / 12D), 0D, 1D);
return Call(P3_4201, V.Undef, Add(x_4271, ((V)(((sw_4209 * u_4275) * u_4275)))), ((V)((ToNum(y_4272) - ((ToNum(GetC(D_4200, "oy", ref _ic4276[623])) * 0.25) * u_4275)))), z_4273);
return default;
}, 3, "", true);
KZ_4211 = Fn((V _arrowThis4286, int _argc4277, V x_4283, V y_4284, V z_4285, V _a4282, V[] _rest4278) => {
return Call(Z3_4202, V.Undef, x_4283, y_4284, z_4285);
}, 3, "", true);
kh_4212 = Arr();
{
double i_4287 = 0;
i_4287 = 0D;
while (true) {
if (!((i_4287 <= 12D))) break;
double y_4289 = 0;
V r_4290 = default;
y_4289 = (28.8 - (((28.8 - 16.95) * i_4287) / 12D));
r_4290 = InvokeC(B_4199, "KN", ref _mc4218[514], ((V)(y_4289)));
{
double k_4291 = 0;
k_4291 = 0D;
while (true) {
if (!((k_4291 < 16D))) break;
double f_4293 = 0;
f_4293 = ((k_4291 / 16D) * TAU_9);
PushC(kh_4212, ref _mc4218[515], Call(KP_4210, V.Undef, ((V)((50D + (ToNum(r_4290) * FdLibm.Sin(f_4293))))), ((V)(y_4289)), ((V)((ToNum(r_4290) * FdLibm.Cos(f_4293))))));
k_4291++;
}
}
i_4287++;
}
}
Call(set_4203, V.Undef, GetC(B_4199, "knob", ref _ic4217[624]), ((V)("d")), InvokeC(D_4200, "hull", ref _mc4218[516], kh_4212));
Call(pleatDraw_30, V.Undef, D_4200, GetC(B_4199, "kp", ref _ic4217[625]), KP_4210, KZ_4211, ((V)(((ToNum(kt_4205) * 0.4) + (ToNum(kq_4206) * 0.5)))));
return default;
}, 2, "draw", false)).V, ref _ic52[626]);
SetC(MODELS_44, "maki", NewObj(2).Put("setup", Fn((V _self4294, int _argc4295, V S_4301, V _a4298, V _a4299, V _a4300, V[] _rest4296) => {
MC[] _mc4354 = _mc;
double R0_4302 = 0;
double YT_4303 = 0;
double AL_4304 = 0;
double KF_4305 = 0;
V rT_4306 = default;
V ang_4307 = default;
V face_4308 = default;
V SG_4309 = default;
V TG_4310 = default;
V SS_4311 = default;
V TS_4312 = default;
V NR_4313 = default;
Tup C_4314 = default;
V SCc_4315 = default;
V SM_4316 = default;
V ringXZ_4317 = default;
V clip_4318 = default;
V bed_4319 = default;
V fr_4320 = default;
V shr_4321 = default;
V PC_4322 = default;
V GSH_4323 = default;
V GT_4324 = default;
V ses_4325 = default;
V top_4326 = default;
V tgr_4327 = default;
V tse_4328 = default;
V nori_4329 = default;
V bedE_4330 = default;
V VG_4331 = default;
V scl_4332 = default;
V LGR_4333 = default;
V limb_4334 = default;
if (_self4294.IsNullish) _self4294 = GlobalV;
R0_4302 = 29D;
YT_4303 = 38.6;
AL_4304 = FdLibm.Asin(0.44);
KF_4305 = (21.5 / 17.8);
rT_4306 = Fn((V _arrowThis4342, int _argc4335, V y_4341, V _a4338, V _a4339, V _a4340, V[] _rest4336) => {
return ((V)((GtN(y_4341, 82D) ? ((System.Math.Sqrt(Max(0D, (36D - ((ToNum(y_4341) - 82D) * (ToNum(y_4341) - 82D))))) + R0_4302) - 6D) : R0_4302)));
}, 1, "", true);
InvokeC(S_4301, "hide", ref _mc4354[518], Fn((V _arrowThis4350, int _argc4343, V q_4349, V _a4346, V _a4347, V _a4348, V[] _rest4344) => {
MC[] _mc4352 = _mc;
IC[] _ic4351 = _ic;
return (GetC(q_4349, "inBody", ref _ic4351[627]) is var _t4353 && !Truthy(_t4353) ? _t4353 : InvokeC(S_4301, "dk", ref _mc4352[517], q_4349));
}, 1, "", true));
ang_4307 = Fn((V _arrowThis4362, int _argc4355, V f_4361, V _a4358, V _a4359, V _a4360, V[] _rest4356) => {
return ((V)(FdLibm.Atan2(FdLibm.Sin(ToNum(f_4361)), FdLibm.Cos(ToNum(f_4361)))));
}, 1, "", true);
face_4308 = Fn((V _arrowThis4371, int _argc4363, V f_4369, V y_4370, V _a4367, V _a4368, V[] _rest4364) => {
return ((((System.Math.Abs(H4372(ToNum(f_4369))) < 0.6) && GtN(y_4370, 52D)) && LtN(y_4370, 75D)) ? V.True : V.False);
}, 2, "", true);
SG_4309 = InvokeC(Array_from(Lit(ref _sh[140], _ln[140], ((V)(300D))), FnTup((V _arrowThis4389, int _argc4381, V __4387, V i_4388, V _a4385, V _a4386, V[] _rest4382) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4388) * 2.31) + 1D))))) * TAU_9))), ((V)(((YT_4303 + 2D) + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4388) * 1.73) + 2D))))) * (84D - YT_4303))))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4388) * 3.1) + 5D))))) * System.Math.PI))));
}, 2, "", true)), "filter", ref _mc4354[519], Fn((V _arrowThis4380, int _argc4373, V g_4379, V _a4376, V _a4377, V _a4378, V[] _rest4374) => {
return (!(Truthy(Call(face_4308, V.Undef, GetI(g_4379, 0), GetI(g_4379, 1)))) ? V.True : V.False);
}, 1, "", true));
TG_4310 = Array_from(Lit(ref _sh[141], _ln[141], ((V)(52D))), FnTup((V _arrowThis4398, int _argc4390, V __4396, V i_4397, V _a4394, V _a4395, V[] _rest4391) => {
return new Tup(((V)((24.3 + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4397) * 1.37) + 7D))))) * 4.2)))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4397) * 2.9) + 3D))))) * TAU_9))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4397) * 4.3) + 1D))))) * System.Math.PI))));
}, 2, "", true));
SS_4311 = InvokeC(Array_from(Lit(ref _sh[142], _ln[142], ((V)(34D))), FnTup((V _arrowThis4415, int _argc4407, V __4413, V i_4414, V _a4411, V _a4412, V[] _rest4408) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4414) * 5.1) + 11D))))) * TAU_9))), ((V)(((YT_4303 + 4D) + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4414) * 2.2) + 9D))))) * (80D - YT_4303))))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4414) * 1.9) + 4D))))) * System.Math.PI))));
}, 2, "", true)), "filter", ref _mc4354[520], Fn((V _arrowThis4406, int _argc4399, V g_4405, V _a4402, V _a4403, V _a4404, V[] _rest4400) => {
return (!(Truthy(Call(face_4308, V.Undef, GetI(g_4405, 0), GetI(g_4405, 1)))) ? V.True : V.False);
}, 1, "", true));
TS_4312 = Array_from(Lit(ref _sh[143], _ln[143], ((V)(10D))), FnTup((V _arrowThis4424, int _argc4416, V __4422, V i_4423, V _a4420, V _a4421, V[] _rest4417) => {
return new Tup(((V)((24.5 + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4423) * 3.3) + 2D))))) * 3.8)))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4423) * 1.1) + 8D))))) * TAU_9))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4423) * 2.7) + 6D))))) * System.Math.PI))));
}, 2, "", true));
NR_4313 = Fn((V _arrowThis4432, int _argc4425, V f_4431, V _a4428, V _a4429, V _a4430, V[] _rest4426) => {
return ((V)((KF_4305 * ((17.8 + (0.8 * FdLibm.Sin(((3D * ToNum(f_4431)) + 1.1)))) + (0.45 * FdLibm.Sin(((5D * ToNum(f_4431)) + 0.3)))))));
}, 1, "", true);
C_4314 = new Tup(((V)(50.5)), ((V)((-1.2))));
SCc_4315 = Fn((V _arrowThis4442, int _argc4433, V a_4439, V b_4440, V c_4441, V _a4438, V[] _rest4434) => {
return ((V)((((KF_4305 * ((ToNum(c_4441) - (ToNum(a_4439) * ToNum(C_4314.Get(0)))) - (ToNum(b_4440) * ToNum(C_4314.Get(1))))) + (ToNum(a_4439) * ToNum(C_4314.Get(0)))) + (ToNum(b_4440) * ToNum(C_4314.Get(1))))));
}, 3, "", true);
SM_4316 = FnTup((V _arrowThis4451, int _argc4443, V x_4449, V z_4450, V _a4447, V _a4448, V[] _rest4444) => {
return new Tup(Add(C_4314.Get(0), ((V)(((ToNum(x_4449) - ToNum(C_4314.Get(0))) * KF_4305)))), Add(C_4314.Get(1), ((V)(((ToNum(z_4450) - ToNum(C_4314.Get(1))) * KF_4305)))));
}, 2, "", true);
ringXZ_4317 = Fn((V _arrowThis4460, int _argc4452, V rf_4458, V n_4459, V _a4456, V _a4457, V[] _rest4453) => {
return Array_from(Lit(ref _sh[144], _ln[144], n_4459), FnTup((V _arrowThis4469, int _argc4461, V __4467, V k_4468, V _a4465, V _a4466, V[] _rest4462) => {
double f_4470 = 0;
f_4470 = ((ToNum(k_4468) / ToNum(n_4459)) * TAU_9);
return new Tup(Add(C_4314.Get(0), ((V)((ToNum(Call(rf_4458, V.Undef, ((V)(f_4470)))) * FdLibm.Sin(f_4470))))), Add(C_4314.Get(1), ((V)((ToNum(Call(rf_4458, V.Undef, ((V)(f_4470)))) * FdLibm.Cos(f_4470))))));
return default;
}, 2, "", true));
}, 2, "", true);
clip_4318 = Fn((V _arrowThis4481, int _argc4471, V Q_4477, V a_4478, V b_4479, V c_4480, V[] _rest4472) => {
MC[] _mc4489 = _mc;
V o_4482 = default;
o_4482 = Arr();
{
double i_4483 = 0;
i_4483 = 0D;
while (true) {
if (!(Lt(((V)(i_4483)), GetLen(Q_4477)))) break;
V p_4485 = default;
V q_4486 = default;
double s1_4487 = 0;
double s2_4488 = 0;
p_4485 = GetIdx(Q_4477, i_4483);
q_4486 = GetIdx(Q_4477, ((i_4483 + 1D) % ToNum(GetLen(Q_4477))));
s1_4487 = (((ToNum(a_4478) * ToNum(GetI(p_4485, 0))) + (ToNum(b_4479) * ToNum(GetI(p_4485, 1)))) - ToNum(c_4480));
s2_4488 = (((ToNum(a_4478) * ToNum(GetI(q_4486, 0))) + (ToNum(b_4479) * ToNum(GetI(q_4486, 1)))) - ToNum(c_4480));
if ((s1_4487 <= 0D)) {
PushC(o_4482, ref _mc4489[521], p_4485);
}
if (((s1_4487 * s2_4488) < 0D)) {
double t_4490 = 0;
t_4490 = (s1_4487 / (s1_4487 - s2_4488));
PushC(o_4482, ref _mc4489[522], Arr(Add(GetI(p_4485, 0), ((V)(((ToNum(GetI(q_4486, 0)) - ToNum(GetI(p_4485, 0))) * t_4490)))), Add(GetI(p_4485, 1), ((V)(((ToNum(GetI(q_4486, 1)) - ToNum(GetI(p_4485, 1))) * t_4490))))));
}
i_4483++;
}
}
return o_4482;
return default;
}, 4, "", true);
bed_4319 = Call(ringXZ_4317, V.Undef, Fn((V _arrowThis4498, int _argc4491, V f_4497, V _a4494, V _a4495, V _a4496, V[] _rest4492) => {
return ((V)((ToNum(Call(NR_4313, V.Undef, f_4497)) - 0.7)));
}, 1, "", true), ((V)(64D)));
fr_4320 = Call(clip_4318, V.Undef, bed_4319, ((V)((-0.08))), ((V)((-1D))), Call(SCc_4315, V.Undef, ((V)((-0.08))), ((V)((-1D))), ((V)((-(3.8 + 4D))))));
shr_4321 = Fn((V _arrowThis4507, int _argc4499, V Q_4505, V k_4506, V _a4503, V _a4504, V[] _rest4500) => {
MC[] _mc4519 = _mc;
double cx_4508 = 0;
double cz_4509 = 0;
cx_4508 = (ToNum(InvokeC(Q_4505, "reduce", ref _mc4519[523], Fn((V _arrowThis4518, int _argc4510, V s_4516, V p_4517, V _a4514, V _a4515, V[] _rest4511) => {
return Add(s_4516, GetI(p_4517, 0));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(Q_4505)));
cz_4509 = (ToNum(InvokeC(Q_4505, "reduce", ref _mc4519[524], Fn((V _arrowThis4528, int _argc4520, V s_4526, V p_4527, V _a4524, V _a4525, V[] _rest4521) => {
return Add(s_4526, GetI(p_4527, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(Q_4505)));
return InvokeC(Q_4505, "map", ref _mc4519[525], FnTup((V _arrowThis4536, int _argc4529, V p_4535, V _a4532, V _a4533, V _a4534, V[] _rest4530) => {
return new Tup(((V)((cx_4508 + ((ToNum(GetI(p_4535, 0)) - cx_4508) * ToNum(k_4506))))), ((V)((cz_4509 + ((ToNum(GetI(p_4535, 1)) - cz_4509) * ToNum(k_4506))))));
}, 1, "", true));
return default;
}, 2, "", true);
PC_4322 = Arr(Lit(ref _sh[145], _ln[145], ((V)("s")), Call(clip_4318, V.Undef, bed_4319, ((V)(0.08)), ((V)(1D)), Call(SCc_4315, V.Undef, ((V)(0.08)), ((V)(1D)), ((V)((2.6 + 4D))))), ((V)(2.2)), ((V)("#d9542a")), InvokeC(S_4301, "rgrad", ref _mc4354[526], ((V)("mks")), Arr(Arr(((V)(0D)), ((V)("#ffb894"))), Arr(((V)(0.6)), ((V)("#ff7c4a"))), Arr(((V)(1D)), ((V)("#e65a2c")))))), Lit(ref _sh[146], _ln[146], ((V)("a")), Call(clip_4318, V.Undef, fr_4320, ((V)(1D)), ((V)((-0.3))), Call(SCc_4315, V.Undef, ((V)(1D)), ((V)((-0.3))), ((V)((54.8 - 2.7))))), ((V)(1.7)), ((V)("#5e8e30")), InvokeC(S_4301, "rgrad", ref _mc4354[527], ((V)("mka")), Arr(Arr(((V)(0D)), ((V)("#f8f4ba"))), Arr(((V)(0.6)), ((V)("#e6e690"))), Arr(((V)(1D)), ((V)("#b4c862"))))), ((V)("#eef0b0")), ((V)(0.55)), ((V)(0.8))), Lit(ref _sh[147], _ln[147], ((V)("k")), Call(clip_4318, V.Undef, fr_4320, ((V)((-1D))), ((V)(0.3)), Call(SCc_4315, V.Undef, ((V)((-1D))), ((V)(0.3)), ((V)((-(56.2 - 2.7)))))), ((V)(1.4)), ((V)("#2e6a22")), InvokeC(S_4301, "rgrad", ref _mc4354[528], ((V)("mkk")), Arr(Arr(((V)(0D)), ((V)("#b6ea80"))), Arr(((V)(0.6)), ((V)("#86cc52"))), Arr(((V)(1D)), ((V)("#4f9a2e"))))), ((V)("#e2f6c0")), ((V)(0.5)), ((V)(0.85))));
GSH_4323 = InvokeC(S_4301, "path", ref _mc4354[529], Lit(ref _sh[148], _ln[148], ((V)("#d6ccb7")), ((V)(0.75))));
GT_4324 = Arr(InvokeC(S_4301, "path", ref _mc4354[530], Lit(ref _sh[149], _ln[149], ((V)("#ffffff")), ((V)("#cfc5b0")), ((V)(0.26)))), InvokeC(S_4301, "path", ref _mc4354[531], Lit(ref _sh[150], _ln[150], ((V)("#fbf9f4")), ((V)("#cfc5b0")), ((V)(0.26)))), InvokeC(S_4301, "path", ref _mc4354[532], Lit(ref _sh[151], _ln[151], ((V)("#efeae0")), ((V)("#c4b9a2")), ((V)(0.26)))));
ses_4325 = InvokeC(S_4301, "path", ref _mc4354[533], Lit(ref _sh[152], _ln[152], ((V)("#e6c682")), ((V)("#b48a42")), ((V)(0.24))));
top_4326 = InvokeC(S_4301, "path", ref _mc4354[535], Lit(ref _sh[154], _ln[154], InvokeC(S_4301, "rgrad", ref _mc4354[534], ((V)("mkt")), Arr(Arr(((V)(0D)), ((V)("#fdfbf7"))), Arr(((V)(0.6)), ((V)("#f3efe6"))), Arr(((V)(1D)), ((V)("#ddd5c4")))), Lit(ref _sh[153], _ln[153], ((V)("45%")), ((V)("40%")), ((V)("65%"))))));
tgr_4327 = InvokeC(S_4301, "path", ref _mc4354[536], Lit(ref _sh[155], _ln[155], ((V)("#ffffff")), ((V)("#cfc5b0")), ((V)(0.26))));
tse_4328 = InvokeC(S_4301, "path", ref _mc4354[537], Lit(ref _sh[156], _ln[156], ((V)("#e6c682")), ((V)("#b48a42")), ((V)(0.22))));
nori_4329 = InvokeC(S_4301, "path", ref _mc4354[538], Lit(ref _sh[157], _ln[157], ((V)("#1f3326"))));
bedE_4330 = InvokeC(S_4301, "path", ref _mc4354[539], Lit(ref _sh[158], _ln[158], ((V)("#f1ece0"))));
VG_4331 = InvokeC(S_4301, "g", ref _mc4354[540]);
scl_4332 = InvokeC(S_4301, "clip", ref _mc4354[541], ((V)("mksc")));
InvokeC(PC_4322, "forEach", ref _mc4354[542], Fn((V _arrowThis4545, int _argc4537, V p_4543, V i_4544, V _a4541, V _a4542, V[] _rest4538) => {
IC[] _ic4546 = _ic;
SetC(p_4543, "id", ((V)(JsStrBuf.Begin().S("v").V(i_4544).End())), ref _ic4546[628]);
SetC(p_4543, "sdE", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[159], _ln[159], GetC(p_4543, "sd", ref _ic4546[629])), VG_4331), ref _ic4546[630]);
SetC(p_4543, "e", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[160], _ln[160], GetC(p_4543, "top", ref _ic4546[631])), VG_4331), ref _ic4546[632]);
SetC(p_4543, "ex", (SEqS(GetC(p_4543, "n", ref _ic4546[636]), "s") ? Call(Fn((V _arrowThis4553, int _argc4547, V _a4549, V _a4550, V _a4551, V _a4552, V[] _rest4548) => {
IC[] _ic4555 = _ic;
V g_4554 = default;
g_4554 = Call(el_14, V.Undef, ((V)("g")), Lit(ref _sh[161], _ln[161], GetC(scl_4332, "url", ref _ic4555[633])), VG_4331);
Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[162], _ln[162], ((V)("none")), ((V)("#ffe6d6")), ((V)(2.1)), ((V)("round")), ((V)(0.6))), g_4554);
return g_4554;
return default;
}, 0, "", true), V.Undef) : Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[163], _ln[163], GetC(p_4543, "in", ref _ic4546[634]), GetC(p_4543, "io", ref _ic4546[635])), VG_4331)), ref _ic4546[637]);
SetC(p_4543, "QI", (Truthy(GetC(p_4543, "ik", ref _ic4546[640])) ? Call(shr_4321, V.Undef, GetC(p_4543, "Q", ref _ic4546[638]), GetC(p_4543, "ik", ref _ic4546[639])) : V.Null), ref _ic4546[641]);
return default;
}, 2, "", true));
LGR_4333 = Array_from(Lit(ref _sh[164], _ln[164], ((V)(9D))), FnTup((V _arrowThis4564, int _argc4556, V __4562, V i_4563, V _a4560, V _a4561, V[] _rest4557) => {
return new Tup(((V)((0.22 + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4563) * 2.7) + 1D))))) * 0.62)))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4563) * 1.9) + 3D))))) * TAU_9))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4563) * 3.3) + 2D))))) * System.Math.PI))));
}, 2, "", true));
limb_4334 = Fn((V _arrowThis4578, int _argc4565, V q_4571, V kind_4572, V c_4573, V ax_4574, V[] _rest4566) => {
MC[] _mc4655 = _mc;
IC[] _ic4585 = _ic;
V S3_4579 = default;
V P2_4580 = default;
V NZ_4581 = default;
double RA_4582 = 0;
JsStrBuf dg_4583 = null;
JsStrBuf ds_4584 = null;
V E_4575 = default;
V R_4576 = default;
V glob_4577 = default;
E_4575 = (_argc4565 > 4 ? _rest4566[0] : V.Undef);
R_4576 = (_argc4565 > 5 ? _rest4566[1] : V.Undef);
glob_4577 = (_argc4565 > 6 ? _rest4566[2] : V.Undef);
if (!(Truthy(GetC(q_4571, "dec", ref _ic4585[642])))) {
SetC(q_4571, "dec", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, GetC(GetC(q_4571, "e", ref _ic4585[643]), "parentNode", ref _ic4585[644]), GetC(GetC(q_4571, "e", ref _ic4585[645]), "nextSibling", ref _ic4585[646])), ref _ic4585[647]);
SetC(q_4571, "dG", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[165], _ln[165], ((V)("#ffffff")), ((V)("#cfc5b0")), ((V)(0.24))), GetC(q_4571, "dec", ref _ic4585[648])), ref _ic4585[649]);
SetC(q_4571, "dS", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[166], _ln[166], ((V)("#e6c682")), ((V)("#b48a42")), ((V)(0.22))), GetC(q_4571, "dec", ref _ic4585[650])), ref _ic4585[651]);
}
S3_4579 = FnTup((V _arrowThis4594, int _argc4586, V th_4592, V f_4593, V _a4590, V _a4591, V[] _rest4587) => {
return new Tup(((V)((FdLibm.Sin(ToNum(th_4592)) * FdLibm.Sin(ToNum(f_4593))))), ((V)((-FdLibm.Cos(ToNum(th_4592))))), ((V)((FdLibm.Sin(ToNum(th_4592)) * FdLibm.Cos(ToNum(f_4593))))));
}, 2, "", true);
P2_4580 = Fn((V _arrowThis4602, int _argc4595, V s_4601, V _a4598, V _a4599, V _a4600, V[] _rest4596) => {
return Call(glob_4577, V.Undef, Add(Add(Add(GetI(c_4573, 0), ((V)((ToNum(GetI(s_4601, 0)) * ToNum(GetI(GetI(ax_4574, 0), 0)))))), ((V)((ToNum(GetI(s_4601, 1)) * ToNum(GetI(GetI(ax_4574, 1), 0)))))), ((V)((ToNum(GetI(s_4601, 2)) * ToNum(GetI(GetI(ax_4574, 2), 0)))))), Add(Add(Add(GetI(c_4573, 1), ((V)((ToNum(GetI(s_4601, 0)) * ToNum(GetI(GetI(ax_4574, 0), 1)))))), ((V)((ToNum(GetI(s_4601, 1)) * ToNum(GetI(GetI(ax_4574, 1), 1)))))), ((V)((ToNum(GetI(s_4601, 2)) * ToNum(GetI(GetI(ax_4574, 2), 1)))))));
}, 1, "", true);
NZ_4581 = Fn((V _arrowThis4610, int _argc4603, V s_4609, V _a4606, V _a4607, V _a4608, V[] _rest4604) => {
double n0_4611 = 0;
double n1_4612 = 0;
double n2_4613 = 0;
n0_4611 = 0D;
n1_4612 = 0D;
n2_4613 = 0D;
{
double i_4614 = 0;
i_4614 = 0D;
while (true) {
if (!((i_4614 < 3D))) break;
double k_4616 = 0;
k_4616 = (ToNum(GetIdx(s_4609, i_4614)) / ToNum(GetIdx(R_4576, i_4614)));
n0_4611 = (n0_4611 + (k_4616 * ToNum(GetI(GetIdx(E_4575, i_4614), 0))));
n1_4612 = (n1_4612 + (k_4616 * ToNum(GetI(GetIdx(E_4575, i_4614), 1))));
n2_4613 = (n2_4613 + (k_4616 * ToNum(GetI(GetIdx(E_4575, i_4614), 2))));
i_4614++;
}
}
return ((V)((n2_4613 / ToNum((((V)(Hypot(n0_4611, n1_4612, n2_4613))) is var _t4617 && Truthy(_t4617) ? _t4617 : ((V)(1D)))))));
return default;
}, 1, "", true);
RA_4582 = (ToNum(Add(Add(GetI(R_4576, 0), GetI(R_4576, 1)), GetI(R_4576, 2))) / 3D);
dg_4583 = new JsStrBuf("");
ds_4584 = new JsStrBuf("");
InvokeC(LGR_4333, "forEach", ref _mc4655[545], Fn((V _arrowThis4632, int _argc4618, V _a4620, V i_4624, V _a4622, V _a4623, V[] _rest4619) => {
MC[] _mc4654 = _mc;
double T_4633 = 0;
V s_4634 = default;
V e1_4635 = default;
V e2_4636 = default;
Tup sz_4637 = default;
V Q_4638 = default;
V th_4627 = default;
V f_4629 = default;
V o_4631 = default;
{ V _t4625 = ListOf(_a4620);
{ V _t4626 = GetIdx(_t4625, 0D);
th_4627 = _t4626; }
{ V _t4628 = GetIdx(_t4625, 1D);
f_4629 = _t4628; }
{ V _t4630 = GetIdx(_t4625, 2D);
o_4631 = _t4630; }
}
T_4633 = (ToNum(th_4627) * System.Math.PI);
s_4634 = Call(S3_4579, V.Undef, ((V)(T_4633)), f_4629);
if (LtN(Call(NZ_4581, V.Undef, s_4634), 0.15)) {
return default;
}
e1_4635 = Arr(((V)(FdLibm.Cos(ToNum(f_4629)))), ((V)(0D)), ((V)((-FdLibm.Sin(ToNum(f_4629))))));
e2_4636 = Arr(((V)((FdLibm.Cos(T_4633) * FdLibm.Sin(ToNum(f_4629))))), ((V)(FdLibm.Sin(T_4633))), ((V)((FdLibm.Cos(T_4633) * FdLibm.Cos(ToNum(f_4629))))));
sz_4637 = (SEqN(i_4624, 4D) ? new Tup(((V)(1.1)), ((V)(0.55))) : new Tup(((V)(1.5)), ((V)(0.72))));
Q_4638 = Arr();
{
double k_4639 = 0;
k_4639 = 0D;
while (true) {
if (!((k_4639 < 8D))) break;
double t_4641 = 0;
double a_4642 = 0;
double b_4643 = 0;
double ca_4644 = 0;
double sa_4645 = 0;
t_4641 = ((k_4639 / 8D) * TAU_9);
a_4642 = ((ToNum(sz_4637.Get(0)) / RA_4582) * FdLibm.Cos(t_4641));
b_4643 = ((ToNum(sz_4637.Get(1)) / RA_4582) * FdLibm.Sin(t_4641));
ca_4644 = FdLibm.Cos(ToNum(o_4631));
sa_4645 = FdLibm.Sin(ToNum(o_4631));
PushC(Q_4638, ref _mc4654[544], Call(P2_4580, V.Undef, InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc4654[543], Fn((V _arrowThis4653, int _argc4646, V j_4652, V _a4649, V _a4650, V _a4651, V[] _rest4647) => {
return ((V)((((ToNum(GetK(s_4634, j_4652)) * 1.04) + (((ToNum(GetK(e1_4635, j_4652)) * ca_4644) + (ToNum(GetK(e2_4636, j_4652)) * sa_4645)) * a_4642)) + ((((-ToNum(GetK(e1_4635, j_4652))) * sa_4645) + (ToNum(GetK(e2_4636, j_4652)) * ca_4644)) * b_4643))));
}, 1, "", true))));
k_4639++;
}
}
if (SEqN(i_4624, 4D)) {
ds_4584.V(Call(polyW_18, V.Undef, Q_4638));
} else {
dg_4583.V(Call(polyW_18, V.Undef, Q_4638));
}
return default;
}, 2, "", true));
Call(SA_31, V.Undef, GetC(q_4571, "dG", ref _ic4585[652]), ((V)("d")), (((V)(dg_4583.Str)) is var _t4656 && Truthy(_t4656) ? _t4656 : ((V)("M0 0"))));
Call(SA_31, V.Undef, GetC(q_4571, "dS", ref _ic4585[653]), ((V)("d")), (((V)(ds_4584.Str)) is var _t4657 && Truthy(_t4657) ? _t4657 : ((V)("M0 0"))));
return default;
}, 7, "", true);
return Lit(ref _sh[167], _ln[167], ((V)(R0_4302)), ((V)(YT_4303)), ((V)(AL_4304)), rT_4306, SM_4316, SG_4309, TG_4310, SS_4311, TS_4312, GT_4324, GSH_4323, ses_4325, top_4326, tgr_4327, tse_4328, nori_4329, bedE_4330, VG_4331, PC_4322, scl_4332, Call(ringXZ_4317, V.Undef, Fn((V _arrowThis4665, int _argc4658, V f_4664, V _a4661, V _a4662, V _a4663, V[] _rest4659) => {
return Add(Call(NR_4313, V.Undef, f_4664), ((V)(0.85)));
}, 1, "", true), ((V)(64D))), Call(ringXZ_4317, V.Undef, NR_4313, ((V)(64D))), limb_4334, ((V)(29D)), ((V)(36D)), ((V)(86D)), Fn((V _arrowThis4674, int _argc4666, V dx_4672, V dy_4673, V _a4670, V _a4671, V[] _rest4667) => {
IC[] _ic4676 = _ic;
V r_4675 = default;
r_4675 = Call(rT_4306, V.Undef, Add(GetC(S_4301, "HY", ref _ic4676[654]), dy_4673));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_4675) * ToNum(r_4675)) - (ToNum(dx_4672) * ToNum(dx_4672))))) + 0.3)));
return default;
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self4677, int _argc4678, V B_4684, V D_4685, V _a4682, V _a4683, V[] _rest4679) => {
MC[] _mc4709 = _mc;
IC[] _ic4708 = _ic;
V set_4686 = default;
V W_4687 = default;
V P_4688 = default;
V rT_4689 = default;
V veg_4690 = default;
V YT_4691 = default;
V hp_4692 = default;
V ovalQ_4693 = default;
V oval_4694 = default;
V g3_4695 = default;
JsStrBuf gs_4696 = null;
double dx_4697 = 0;
double dy_4698 = 0;
JsStrBuf sd_4699 = null;
V ring_4700 = default;
V TP_4701 = default;
JsStrBuf tg_4702 = null;
JsStrBuf ts_4703 = null;
V L_4704 = default;
V ord_4705 = default;
if (_self4677.IsNullish) _self4677 = GlobalV;
{ V _t4706 = D_4685;
if (_t4706.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4706));
{ V _t4707 = Get(_t4706, "set");
set_4686 = _t4707; } }
W_4687 = Call(tiltW_51, V.Undef, D_4685, GetC(B_4684, "AL", ref _ic4708[655]), ((V)(60D)), GetC(B_4684, "R0", ref _ic4708[656]));
P_4688 = GetC(W_4687, "P", ref _ic4708[657]);
rT_4689 = GetC(B_4684, "rT", ref _ic4708[658]);
veg_4690 = Call(clamp_12, V.Undef, InvokeC(D_4685, "bv", ref _mc4709[547], ((V)("veg"))), ((V)(0D)), ((V)(1.3)));
YT_4691 = GetC(B_4684, "YT", ref _ic4708[659]);
hp_4692 = Arr();
{
double i_4710 = 0;
i_4710 = 0D;
while (true) {
if (!((i_4710 <= 14D))) break;
V y_4712 = default;
V r_4713 = default;
y_4712 = Add(YT_4691, ((V)((((88D - ToNum(YT_4691)) * i_4710) / 14D))));
r_4713 = Call(rT_4689, V.Undef, y_4712);
{
double k_4714 = 0;
k_4714 = 0D;
while (true) {
if (!((k_4714 < 24D))) break;
double f_4716 = 0;
f_4716 = ((k_4714 / 24D) * TAU_9);
PushC(hp_4692, ref _mc4709[548], Call(P_4688, V.Undef, ((V)((50D + (ToNum(r_4713) * FdLibm.Sin(f_4716))))), y_4712, ((V)((ToNum(r_4713) * FdLibm.Cos(f_4716))))));
k_4714++;
}
}
i_4710++;
}
}
SetC(B_4684, "d", InvokeC(D_4685, "hull", ref _mc4709[549], hp_4692), ref _ic4708[660]);
ovalQ_4693 = Fn((V _arrowThis4729, int _argc4717, V c_4723, V u_4724, V v_4725, V a_4726, V[] _rest4718) => {
MC[] _mc4738 = _mc;
double ca_4730 = 0;
double sa_4731 = 0;
V Q_4732 = default;
V b_4727 = default;
V o_4728 = default;
b_4727 = (_argc4717 > 4 ? _rest4718[0] : V.Undef);
o_4728 = (_argc4717 > 5 ? _rest4718[1] : V.Undef);
ca_4730 = FdLibm.Cos(ToNum(o_4728));
sa_4731 = FdLibm.Sin(ToNum(o_4728));
Q_4732 = Arr();
{
double k_4733 = 0;
k_4733 = 0D;
while (true) {
if (!((k_4733 < 8D))) break;
double t_4735 = 0;
double A_4736 = 0;
double Bb_4737 = 0;
t_4735 = ((k_4733 / 8D) * TAU_9);
A_4736 = (ToNum(a_4726) * FdLibm.Cos(t_4735));
Bb_4737 = (ToNum(b_4727) * FdLibm.Sin(t_4735));
PushC(Q_4732, ref _mc4738[550], Call(P_4688, V.Undef, Add(Add(GetI(c_4723, 0), ((V)((((ToNum(GetI(u_4724, 0)) * ca_4730) + (ToNum(GetI(v_4725, 0)) * sa_4731)) * A_4736)))), ((V)(((((-ToNum(GetI(u_4724, 0))) * sa_4731) + (ToNum(GetI(v_4725, 0)) * ca_4730)) * Bb_4737)))), Add(Add(GetI(c_4723, 1), ((V)((((ToNum(GetI(u_4724, 1)) * ca_4730) + (ToNum(GetI(v_4725, 1)) * sa_4731)) * A_4736)))), ((V)(((((-ToNum(GetI(u_4724, 1))) * sa_4731) + (ToNum(GetI(v_4725, 1)) * ca_4730)) * Bb_4737)))), Add(Add(GetI(c_4723, 2), ((V)((((ToNum(GetI(u_4724, 2)) * ca_4730) + (ToNum(GetI(v_4725, 2)) * sa_4731)) * A_4736)))), ((V)(((((-ToNum(GetI(u_4724, 2))) * sa_4731) + (ToNum(GetI(v_4725, 2)) * ca_4730)) * Bb_4737))))));
k_4733++;
}
}
return Q_4732;
return default;
}, 6, "", true);
oval_4694 = Fn((V _arrowThis4751, int _argc4739, V c_4745, V u_4746, V v_4747, V a_4748, V[] _rest4740) => {
V b_4749 = default;
V o_4750 = default;
b_4749 = (_argc4739 > 4 ? _rest4740[0] : V.Undef);
o_4750 = (_argc4739 > 5 ? _rest4740[1] : V.Undef);
return Call(polyW_18, V.Undef, Call(ovalQ_4693, V.Undef, c_4745, u_4746, v_4747, a_4748, b_4749, o_4750));
}, 6, "", true);
g3_4695 = Arr(((V)("")), ((V)("")), ((V)("")));
gs_4696 = new JsStrBuf("");
dx_4697 = (0.32 * ToNum(GetC(D_4685, "kS", ref _ic4708[661])));
dy_4698 = (0.42 * ToNum(GetC(D_4685, "kS", ref _ic4708[662])));
InvokeC(GetC(B_4684, "SG", ref _ic4708[665]), "forEach", ref _mc4709[552], Fn((V _arrowThis4765, int _argc4752, V _a4754, V _a4755, V _a4756, V _a4757, V[] _rest4753) => {
MC[] _mc4784 = _mc;
IC[] _ic4775 = _ic;
double sf_4766 = 0;
double cf_4767 = 0;
V r_4768 = default;
V c_4769 = default;
V fz_4770 = default;
Tup p0_4771 = default;
Tup p1_4772 = default;
double b_4773 = 0;
V Q_4774 = default;
V f_4760 = default;
V y_4762 = default;
V o_4764 = default;
{ V _t4758 = ListOf(_a4754);
{ V _t4759 = GetIdx(_t4758, 0D);
f_4760 = _t4759; }
{ V _t4761 = GetIdx(_t4758, 1D);
y_4762 = _t4761; }
{ V _t4763 = GetIdx(_t4758, 2D);
o_4764 = _t4763; }
}
sf_4766 = FdLibm.Sin(ToNum(f_4760));
cf_4767 = FdLibm.Cos(ToNum(f_4760));
r_4768 = Add(Call(rT_4689, V.Undef, y_4762), ((V)(0.55)));
c_4769 = Arr(((V)((50D + (ToNum(r_4768) * sf_4766)))), y_4762, ((V)((ToNum(r_4768) * cf_4767))));
fz_4770 = Invoke(W_4687, "F", GetI(c_4769, 0), GetI(c_4769, 1), GetI(c_4769, 2), ((V)(sf_4766)), ((V)(0D)), ((V)(cf_4767)));
if (LtN(fz_4770, 0.02)) {
return default;
}
p0_4771 = CallT(P_4688, V.Undef, GetI(c_4769, 0), GetI(c_4769, 1), GetI(c_4769, 2));
p1_4772 = CallT(P_4688, V.Undef, Add(GetI(c_4769, 0), ((V)(sf_4766))), GetI(c_4769, 1), Add(GetI(c_4769, 2), ((V)(cf_4767))));
b_4773 = (((((ToNum(p1_4772.Get(0)) - ToNum(p0_4771.Get(0))) / ToNum(GetC(D_4685, "kS", ref _ic4775[663]))) * ToNum(GetI(LV_27, 0))) + (((ToNum(p1_4772.Get(1)) - ToNum(p0_4771.Get(1))) / ToNum(GetC(D_4685, "kS", ref _ic4775[664]))) * ToNum(GetI(LV_27, 1)))) + (ToNum(fz_4770) * ToNum(GetI(LV_27, 2))));
Q_4774 = Call(ovalQ_4693, V.Undef, c_4769, Arr(((V)(cf_4767)), ((V)(0D)), ((V)((-sf_4766)))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)(1.85)), ((V)(0.88)), o_4764);
OpSetK(g3_4695, ((V)(((b_4773 > 0.45) ? 0D : ((b_4773 > 0.12) ? 1D : 2D)))), 0, Call(polyW_18, V.Undef, Q_4774));
gs_4696.V(Call(polyW_18, V.Undef, InvokeC(Q_4774, "map", ref _mc4784[551], FnTup((V _arrowThis4783, int _argc4776, V q_4782, V _a4779, V _a4780, V _a4781, V[] _rest4777) => {
return new Tup(Add(GetI(q_4782, 0), ((V)(dx_4697))), Add(GetI(q_4782, 1), ((V)(dy_4698))));
}, 1, "", true))));
return default;
}, 1, "", true));
InvokeC(GetC(B_4684, "GT", ref _ic4708[666]), "forEach", ref _mc4709[553], Fn((V _arrowThis4793, int _argc4785, V e_4791, V i_4792, V _a4789, V _a4790, V[] _rest4786) => {
return Call(set_4686, V.Undef, e_4791, ((V)("d")), (GetK(g3_4695, i_4792) is var _t4794 && Truthy(_t4794) ? _t4794 : ((V)("M0 0"))));
}, 2, "", true));
Call(set_4686, V.Undef, GetC(B_4684, "GSH", ref _ic4708[667]), ((V)("d")), (((V)(gs_4696.Str)) is var _t4795 && Truthy(_t4795) ? _t4795 : ((V)("M0 0"))));
sd_4699 = new JsStrBuf("");
InvokeC(GetC(B_4684, "SS", ref _ic4708[668]), "forEach", ref _mc4709[554], Fn((V _arrowThis4809, int _argc4796, V _a4798, V _a4799, V _a4800, V _a4801, V[] _rest4797) => {
double sf_4810 = 0;
double cf_4811 = 0;
V r_4812 = default;
V c_4813 = default;
V f_4804 = default;
V y_4806 = default;
V o_4808 = default;
{ V _t4802 = ListOf(_a4798);
{ V _t4803 = GetIdx(_t4802, 0D);
f_4804 = _t4803; }
{ V _t4805 = GetIdx(_t4802, 1D);
y_4806 = _t4805; }
{ V _t4807 = GetIdx(_t4802, 2D);
o_4808 = _t4807; }
}
sf_4810 = FdLibm.Sin(ToNum(f_4804));
cf_4811 = FdLibm.Cos(ToNum(f_4804));
r_4812 = Add(Call(rT_4689, V.Undef, y_4806), ((V)(0.5)));
c_4813 = Arr(((V)((50D + (ToNum(r_4812) * sf_4810)))), y_4806, ((V)((ToNum(r_4812) * cf_4811))));
if (LtN(Invoke(W_4687, "F", GetI(c_4813, 0), GetI(c_4813, 1), GetI(c_4813, 2), ((V)(sf_4810)), ((V)(0D)), ((V)(cf_4811))), 0.06)) {
return default;
}
sd_4699.V(Call(oval_4694, V.Undef, c_4813, Arr(((V)(cf_4811)), ((V)(0D)), ((V)((-sf_4810)))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)(1.15)), ((V)(0.55)), o_4808));
return default;
}, 1, "", true));
Call(set_4686, V.Undef, GetC(B_4684, "ses", ref _ic4708[669]), ((V)("d")), (((V)(sd_4699.Str)) is var _t4814 && Truthy(_t4814) ? _t4814 : ((V)("M0 0"))));
ring_4700 = Fn((V _arrowThis4824, int _argc4815, V r_4821, V y_4822, V n_4823, V _a4820, V[] _rest4816) => {
return Array_from(Lit(ref _sh[168], _ln[168], n_4823), Fn((V _arrowThis4833, int _argc4825, V __4831, V k_4832, V _a4829, V _a4830, V[] _rest4826) => {
double f_4834 = 0;
f_4834 = ((ToNum(k_4832) / ToNum(n_4823)) * TAU_9);
return Call(P_4688, V.Undef, ((V)((50D + (ToNum(r_4821) * FdLibm.Sin(f_4834))))), y_4822, ((V)((ToNum(r_4821) * FdLibm.Cos(f_4834)))));
return default;
}, 2, "", true));
}, 3, "", true);
Call(set_4686, V.Undef, GetC(B_4684, "top", ref _ic4708[670]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_4700, V.Undef, GetC(B_4684, "R0", ref _ic4708[671]), YT_4691, ((V)(48D)))));
TP_4701 = Fn((V _arrowThis4844, int _argc4835, V x_4841, V z_4842, V h_4843, V _a4840, V[] _rest4836) => {
return Call(P_4688, V.Undef, x_4841, ((V)((ToNum(YT_4691) - ToNum((h_4843 is var _t4845 && Truthy(_t4845) ? _t4845 : ((V)(0D))))))), z_4842);
}, 3, "", true);
tg_4702 = new JsStrBuf("");
ts_4703 = new JsStrBuf("");
InvokeC(GetC(B_4684, "TG", ref _ic4708[672]), "forEach", ref _mc4709[555], Fn((V _arrowThis4859, int _argc4846, V _a4848, V _a4849, V _a4850, V _a4851, V[] _rest4847) => {
V r_4854 = default;
V f_4856 = default;
V o_4858 = default;
{ V _t4852 = ListOf(_a4848);
{ V _t4853 = GetIdx(_t4852, 0D);
r_4854 = _t4853; }
{ V _t4855 = GetIdx(_t4852, 1D);
f_4856 = _t4855; }
{ V _t4857 = GetIdx(_t4852, 2D);
o_4858 = _t4857; }
}
tg_4702.V(Call(oval_4694, V.Undef, Arr(((V)((50D + (ToNum(r_4854) * FdLibm.Sin(ToNum(f_4856)))))), ((V)((ToNum(YT_4691) - 0.12))), ((V)((ToNum(r_4854) * FdLibm.Cos(ToNum(f_4856)))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(1.65)), ((V)(0.8)), o_4858));
return default;
}, 1, "", true));
InvokeC(GetC(B_4684, "TS", ref _ic4708[673]), "forEach", ref _mc4709[556], Fn((V _arrowThis4873, int _argc4860, V _a4862, V _a4863, V _a4864, V _a4865, V[] _rest4861) => {
V r_4868 = default;
V f_4870 = default;
V o_4872 = default;
{ V _t4866 = ListOf(_a4862);
{ V _t4867 = GetIdx(_t4866, 0D);
r_4868 = _t4867; }
{ V _t4869 = GetIdx(_t4866, 1D);
f_4870 = _t4869; }
{ V _t4871 = GetIdx(_t4866, 2D);
o_4872 = _t4871; }
}
ts_4703.V(Call(oval_4694, V.Undef, Arr(((V)((50D + (ToNum(r_4868) * FdLibm.Sin(ToNum(f_4870)))))), ((V)((ToNum(YT_4691) - 0.14))), ((V)((ToNum(r_4868) * FdLibm.Cos(ToNum(f_4870)))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(1.15)), ((V)(0.55)), o_4872));
return default;
}, 1, "", true));
Call(set_4686, V.Undef, GetC(B_4684, "tgr", ref _ic4708[674]), ((V)("d")), ((V)(tg_4702.Str)));
Call(set_4686, V.Undef, GetC(B_4684, "tse", ref _ic4708[675]), ((V)("d")), ((V)(ts_4703.Str)));
Call(set_4686, V.Undef, GetC(B_4684, "nori", ref _ic4708[676]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(B_4684, "NO", ref _ic4708[677]), "map", ref _mc4709[557], Fn((V _arrowThis4885, int _argc4874, V _a4876, V _a4877, V _a4878, V _a4879, V[] _rest4875) => {
V x_4882 = default;
V z_4884 = default;
{ V _t4880 = ListOf(_a4876);
{ V _t4881 = GetIdx(_t4880, 0D);
x_4882 = _t4881; }
{ V _t4883 = GetIdx(_t4880, 1D);
z_4884 = _t4883; }
}
return Call(TP_4701, V.Undef, x_4882, z_4884, ((V)(0.05)));
}, 1, "", true))));
Call(set_4686, V.Undef, GetC(B_4684, "bedE", ref _ic4708[678]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(B_4684, "BD", ref _ic4708[679]), "map", ref _mc4709[558], Fn((V _arrowThis4897, int _argc4886, V _a4888, V _a4889, V _a4890, V _a4891, V[] _rest4887) => {
V x_4894 = default;
V z_4896 = default;
{ V _t4892 = ListOf(_a4888);
{ V _t4893 = GetIdx(_t4892, 0D);
x_4894 = _t4893; }
{ V _t4895 = GetIdx(_t4892, 1D);
z_4896 = _t4895; }
}
return Call(TP_4701, V.Undef, x_4894, z_4896, ((V)(0.08)));
}, 1, "", true))));
L_4704 = InvokeC(InvokeC(GetC(B_4684, "PC", ref _ic4708[705]), "map", ref _mc4709[571], Fn((V _arrowThis4916, int _argc4908, V p_4914, V i_4915, V _a4912, V _a4913, V[] _rest4909) => {
MC[] _mc4937 = _mc;
IC[] _ic4924 = _ic;
double h_4917 = 0;
double sw_4918 = 0;
V bot_4919 = default;
V tp_4920 = default;
V td_4921 = default;
double cx_4922 = 0;
double cz_4923 = 0;
h_4917 = ((ToNum(GetC(p_4914, "h", ref _ic4924[682])) * (1D + (ToNum(veg_4690) * 0.6))) + ((ToNum(veg_4690) * 1.2) * Max(0D, FdLibm.Sin(((ToNum(GetC(D_4685, "ts", ref _ic4924[683])) * 9D) + (ToNum(i_4915) * 1.7))))));
sw_4918 = ((ToNum(GetC(D_4685, "ox", ref _ic4924[684])) * 0.06) + ((ToNum(veg_4690) * FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_4685, "ts", ref _ic4924[685])) * 11D))), i_4915)))) * 0.5));
bot_4919 = InvokeC(GetC(p_4914, "Q", ref _ic4924[686]), "map", ref _mc4937[559], Fn((V _arrowThis4936, int _argc4925, V _a4927, V _a4928, V _a4929, V _a4930, V[] _rest4926) => {
V x_4933 = default;
V z_4935 = default;
{ V _t4931 = ListOf(_a4927);
{ V _t4932 = GetIdx(_t4931, 0D);
x_4933 = _t4932; }
{ V _t4934 = GetIdx(_t4931, 1D);
z_4935 = _t4934; }
}
return Call(TP_4701, V.Undef, x_4933, z_4935, ((V)(0.1)));
}, 1, "", true));
tp_4920 = InvokeC(GetC(p_4914, "Q", ref _ic4924[687]), "map", ref _mc4937[560], Fn((V _arrowThis4949, int _argc4938, V _a4940, V _a4941, V _a4942, V _a4943, V[] _rest4939) => {
V x_4946 = default;
V z_4948 = default;
{ V _t4944 = ListOf(_a4940);
{ V _t4945 = GetIdx(_t4944, 0D);
x_4946 = _t4945; }
{ V _t4947 = GetIdx(_t4944, 1D);
z_4948 = _t4947; }
}
return Call(TP_4701, V.Undef, Add(x_4946, ((V)(sw_4918))), z_4948, ((V)(h_4917)));
}, 1, "", true));
Call(set_4686, V.Undef, GetC(p_4914, "sdE", ref _ic4924[688]), ((V)("d")), InvokeC(D_4685, "hull", ref _mc4937[562], InvokeC(bot_4919, "concat", ref _mc4937[561], tp_4920)));
td_4921 = Call(polyW_18, V.Undef, tp_4920);
Call(set_4686, V.Undef, GetC(p_4914, "e", ref _ic4924[689]), ((V)("d")), td_4921);
if (SEqS(GetC(p_4914, "n", ref _ic4924[690]), "s")) {
Call(set_4686, V.Undef, GetC(GetC(B_4684, "scl", ref _ic4924[691]), "p", ref _ic4924[692]), ((V)("d")), td_4921);
Call(set_4686, V.Undef, GetC(GetC(p_4914, "ex", ref _ic4924[693]), "firstChild", ref _ic4924[694]), ((V)("d")), InvokeC(InvokeC(Arr(((V)(37.5)), ((V)(46.5))), "map", ref _mc4937[565], Fn((V _arrowThis4957, int _argc4950, V x0_4956, V _a4953, V _a4954, V _a4955, V[] _rest4951) => {
MC[] _mc4969 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Array_from(Lit(ref _sh[169], _ln[169], ((V)(12D))), Fn((V _arrowThis4966, int _argc4958, V __4964, V k_4965, V _a4962, V _a4963, V[] _rest4959) => {
MC[] _mc4968 = _mc;
V q_4967 = default;
q_4967 = InvokeC(B_4684, "SM", ref _mc4968[563], Add(x0_4956, ((V)((ToNum(k_4965) * 1.05)))), ((V)(((-14.5) + (ToNum(k_4965) * 1.45)))));
return Call(pt_15, V.Undef, Call(TP_4701, V.Undef, Add(GetI(q_4967, 0), ((V)(sw_4918))), GetI(q_4967, 1), ((V)((h_4917 + 0.02)))));
return default;
}, 2, "", true)), "join", ref _mc4969[564], ((V)("L")))).End()));
}, 1, "", true)), "join", ref _mc4937[566], ((V)(""))));
} else {
Call(set_4686, V.Undef, GetC(p_4914, "ex", ref _ic4924[695]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(p_4914, "QI", ref _ic4924[696]), "map", ref _mc4937[567], Fn((V _arrowThis4981, int _argc4970, V _a4972, V _a4973, V _a4974, V _a4975, V[] _rest4971) => {
V x_4978 = default;
V z_4980 = default;
{ V _t4976 = ListOf(_a4972);
{ V _t4977 = GetIdx(_t4976, 0D);
x_4978 = _t4977; }
{ V _t4979 = GetIdx(_t4976, 1D);
z_4980 = _t4979; }
}
return Call(TP_4701, V.Undef, Add(x_4978, ((V)(sw_4918))), z_4980, ((V)((h_4917 + 0.02))));
}, 1, "", true))));
}
cx_4922 = (ToNum(InvokeC(GetC(p_4914, "Q", ref _ic4924[697]), "reduce", ref _mc4937[568], Fn((V _arrowThis4990, int _argc4982, V s_4988, V q_4989, V _a4986, V _a4987, V[] _rest4983) => {
return Add(s_4988, GetI(q_4989, 0));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(GetC(p_4914, "Q", ref _ic4924[698]))));
cz_4923 = (ToNum(InvokeC(GetC(p_4914, "Q", ref _ic4924[699]), "reduce", ref _mc4937[569], Fn((V _arrowThis4999, int _argc4991, V s_4997, V q_4998, V _a4995, V _a4996, V[] _rest4992) => {
return Add(s_4997, GetI(q_4998, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(GetC(p_4914, "Q", ref _ic4924[700]))));
return Lit(ref _sh[170], _ln[170], GetC(p_4914, "id", ref _ic4924[701]), GetC(p_4914, "sdE", ref _ic4924[702]), Arr(GetC(p_4914, "e", ref _ic4924[703]), GetC(p_4914, "ex", ref _ic4924[704])), InvokeC(W_4687, "Z", ref _mc4937[570], ((V)(cx_4922)), ((V)((ToNum(YT_4691) - (h_4917 / 2D)))), ((V)(cz_4923))));
return default;
}, 2, "", true)), "sort", ref _mc4709[572], Fn((V _arrowThis4906, int _argc4898, V a_4904, V b_4905, V _a4902, V _a4903, V[] _rest4899) => {
IC[] _ic4907 = _ic;
return ((V)((ToNum(GetC(a_4904, "z", ref _ic4907[680])) - ToNum(GetC(b_4905, "z", ref _ic4907[681])))));
}, 2, "", true));
ord_4705 = Arr();
InvokeC(L_4704, "forEach", ref _mc4709[576], Fn((V _arrowThis5007, int _argc5000, V l_5006, V _a5003, V _a5004, V _a5005, V[] _rest5001) => {
MC[] _mc5008 = _mc;
IC[] _ic5020 = _ic;
PushC(ord_4705, ref _mc5008[573], l_5006);
InvokeC(GetC(l_5006, "ex", ref _ic5020[707]), "forEach", ref _mc5008[575], Fn((V _arrowThis5017, int _argc5009, V e_5015, V j_5016, V _a5013, V _a5014, V[] _rest5010) => {
MC[] _mc5019 = _mc;
IC[] _ic5018 = _ic;
return PushC(ord_4705, ref _mc5019[574], Lit(ref _sh[171], _ln[171], ((V)(JsStrBuf.Begin().V(GetC(l_5006, "id", ref _ic5018[706])).S("x").V(j_5016).End())), e_5015));
}, 2, "", true));
return default;
}, 1, "", true));
InvokeC(SN_45, "order", ref _mc4709[577], GetC(B_4684, "VG", ref _ic4708[708]), ord_4705);
return default;
}, 2, "draw", false)).V, ref _ic52[709]);
SetC(MODELS_44, "noodle", NewObj(2).Put("setup", Fn((V _self5021, int _argc5022, V S_5028, V _a5025, V _a5026, V _a5027, V[] _rest5023) => {
MC[] _mc5062 = _mc;
IC[] _ic5061 = _ic;
double EL_5029 = 0;
V O_5030 = default;
V sid_5031 = default;
V PR_5032 = default;
V Y0_5033 = default;
V Y1_5034 = default;
V rT_5035 = default;
V hid_5036 = default;
V bro_5037 = default;
V BF_5038 = default;
V sk0_5039 = default;
V CK_5040 = default;
V sh_5041 = default;
V bd_5042 = default;
V rm_5043 = default;
V rimB_5044 = default;
V rimI_5045 = default;
V broth_5046 = default;
V FG_5047 = default;
V TG_5048 = default;
V rimF_5049 = default;
V rimL_5050 = default;
V FL_5051 = default;
V box_5052 = default;
V SP_5053 = default;
V hp_5054 = default;
V NS_5055 = default;
V SG_5056 = default;
V hang_5057 = default;
V hang2_5058 = default;
V ck_5059 = default;
V sticks_5060 = default;
if (_self5021.IsNullish) _self5021 = GlobalV;
EL_5029 = 0.178;
O_5030 = InvokeC(S_5028, "outline", ref _mc5062[578], GetC(S_5028, "sk", ref _ic5061[710]), ((V)(96D)));
sid_5031 = Fn((V _arrowThis5070, int _argc5063, V q_5069, V _a5066, V _a5067, V _a5068, V[] _rest5064) => {
MC[] _mc5073 = _mc;
IC[] _ic5072 = _ic;
V g_5071 = default;
g_5071 = (GetC(GetC(q_5069, "e", ref _ic5072[711]), "closest", ref _ic5072[712]) is var _t5074 && !Truthy(_t5074) ? _t5074 : InvokeC(GetC(q_5069, "e", ref _ic5072[713]), "closest", ref _mc5073[579], ((V)("[data-s]"))));
return (Truthy(g_5071) ? InvokeC(g_5071, "getAttribute", ref _mc5073[580], ((V)("data-s"))) : ((V)("")));
return default;
}, 1, "", true);
PR_5032 = Arr();
{
double ys_5075 = 0;
ys_5075 = 46D;
while (true) {
if (!((ys_5075 <= 86.6))) break;
V r_5077 = default;
r_5077 = Call(halfW_39, V.Undef, O_5030, ((V)(ys_5075)));
if (GtN(r_5077, 0.5)) {
PushC(PR_5032, ref _mc5062[581], Arr(((V)((ys_5075 + (EL_5029 * ToNum(r_5077))))), r_5077));
}
ys_5075 = (ys_5075 + 0.4);
}
}
InvokeC(PR_5032, "sort", ref _mc5062[582], Fn((V _arrowThis5086, int _argc5078, V p_5084, V q_5085, V _a5082, V _a5083, V[] _rest5079) => {
return ((V)((ToNum(GetI(p_5084, 0)) - ToNum(GetI(q_5085, 0)))));
}, 2, "", true));
Y0_5033 = GetI(GetI(PR_5032, 0), 0);
Y1_5034 = GetI(GetIdx(PR_5032, (ToNum(GetLen(PR_5032)) - 1D)), 0);
rT_5035 = Fn((V _arrowThis5094, int _argc5087, V y_5093, V _a5090, V _a5091, V _a5092, V[] _rest5088) => {
double i_5095 = 0;
V p_5096 = default;
V q_5097 = default;
double t_5098 = 0;
y_5093 = Call(clamp_12, V.Undef, y_5093, Y0_5033, Y1_5034);
i_5095 = 1D;
while (((i_5095 < (ToNum(GetLen(PR_5032)) - 1D)) && Lt(GetI(GetIdx(PR_5032, i_5095), 0), y_5093))) {
i_5095++;
}
p_5096 = GetIdx(PR_5032, (i_5095 - 1D));
q_5097 = GetIdx(PR_5032, i_5095);
t_5098 = (Gt(GetI(q_5097, 0), GetI(p_5096, 0)) ? ((ToNum(y_5093) - ToNum(GetI(p_5096, 0))) / (ToNum(GetI(q_5097, 0)) - ToNum(GetI(p_5096, 0)))) : 0D);
return Add(GetI(p_5096, 1), ((V)(((ToNum(GetI(q_5097, 1)) - ToNum(GetI(p_5096, 1))) * t_5098))));
return default;
}, 1, "", true);
hid_5036 = InvokeC(S_5028, "hide", ref _mc5062[585], Fn((V _arrowThis5106, int _argc5099, V q_5105, V _a5102, V _a5103, V _a5104, V[] _rest5100) => {
MC[] _mc5108 = _mc;
IC[] _ic5107 = _ic;
return ((GetC(q_5105, "inBody", ref _ic5107[714]) is var _t5109 && !Truthy(_t5109) ? _t5109 : InvokeC(S_5028, "dk", ref _mc5108[583], q_5105, ((V)("top")))) is var _t5110 && !Truthy(_t5110) ? _t5110 : InvokeC(Arr(((V)("rim")), ((V)("broth")), ((V)("lip")), ((V)("sticks"))), "includes", ref _mc5108[584], Call(sid_5031, V.Undef, q_5105)));
}, 1, "", true));
bro_5037 = InvokeC(hid_5036, "find", ref _mc5062[586], Fn((V _arrowThis5118, int _argc5111, V q_5117, V _a5114, V _a5115, V _a5116, V[] _rest5112) => {
return (SEqS(Call(sid_5031, V.Undef, q_5117), "broth") ? V.True : V.False);
}, 1, "", true));
BF_5038 = (Truthy(bro_5037) ? InvokeC(S_5028, "f", ref _mc5062[587], bro_5037) : ((V)("#efb35c")));
sk0_5039 = InvokeC(hid_5036, "find", ref _mc5062[588], Fn((V _arrowThis5126, int _argc5119, V q_5125, V _a5122, V _a5123, V _a5124, V[] _rest5120) => {
return (SEqS(Call(sid_5031, V.Undef, q_5125), "sticks") ? V.True : V.False);
}, 1, "", true));
CK_5040 = (Truthy(sk0_5039) ? InvokeC(S_5028, "f", ref _mc5062[589], sk0_5039) : ((V)("#d9a868")));
InvokeC(S_5028, "hide", ref _mc5062[593], Fn((V _arrowThis5134, int _argc5127, V q_5133, V _a5130, V _a5131, V _a5132, V[] _rest5128) => {
MC[] _mc5136 = _mc;
IC[] _ic5135 = _ic;
return ((GetC(q_5133, "inBody", ref _ic5135[715]) is var _t5137 && !Truthy(_t5137) ? _t5137 : (!(Truthy(InvokeC(S_5028, "dk", ref _mc5136[590], q_5133))) ? V.True : V.False)) is var _t5138 && !Truthy(_t5138) ? _t5138 : ((SEqS(InvokeC(S_5028, "f", ref _mc5136[591], q_5133), "#e2402e") || SEqS(InvokeC(S_5028, "s", ref _mc5136[592], q_5133), "#e2402e")) ? V.True : V.False));
}, 1, "", true));
sh_5041 = InvokeC(S_5028, "path", ref _mc5062[595], Lit(ref _sh[172], _ln[172], InvokeC(S_5028, "lgrad", ref _mc5062[594], ((V)("ndsh")), Arr(Arr(((V)(0D)), ((V)("#8a7a66")), ((V)(0.3))), Arr(((V)(0.15)), ((V)("#8a7a66")), ((V)(0.06))), Arr(((V)(0.3)), ((V)("#ffffff")), ((V)(0.4))), Arr(((V)(0.46)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.76)), ((V)("#6a5a46")), ((V)(0.05))), Arr(((V)(1D)), ((V)("#6a5a46")), ((V)(0.34)))))));
bd_5042 = InvokeC(S_5028, "path", ref _mc5062[596], Lit(ref _sh[173], _ln[173], ((V)("#e2402e"))));
rm_5043 = InvokeC(S_5028, "path", ref _mc5062[597], Lit(ref _sh[174], _ln[174], ((V)("none")), ((V)("#e2402e")), ((V)(1D)), ((V)("round")), ((V)("round"))));
rimB_5044 = InvokeC(S_5028, "path", ref _mc5062[598], Lit(ref _sh[175], _ln[175], ((V)("#fbf3e6"))));
rimI_5045 = InvokeC(S_5028, "path", ref _mc5062[599], Lit(ref _sh[176], _ln[176], ((V)("#efe4d2"))));
broth_5046 = InvokeC(S_5028, "path", ref _mc5062[600], Lit(ref _sh[177], _ln[177], BF_5038));
FG_5047 = InvokeC(S_5028, "g", ref _mc5062[601]);
TG_5048 = InvokeC(S_5028, "g", ref _mc5062[602]);
rimF_5049 = InvokeC(S_5028, "path", ref _mc5062[603], Lit(ref _sh[178], _ln[178], ((V)("#fbf3e6"))));
rimL_5050 = InvokeC(S_5028, "path", ref _mc5062[604], Lit(ref _sh[179], _ln[179], ((V)("none")), ((V)("#ffffff")), ((V)(0.8)), ((V)(0.8))));
FL_5051 = InvokeC(S_5028, "decals", ref _mc5062[605], Fn((V _arrowThis5146, int _argc5139, V q_5145, V _a5142, V _a5143, V _a5144, V[] _rest5140) => {
IC[] _ic5147 = _ic;
return (GetC(q_5145, "inBody", ref _ic5147[716]) is var _t5148 && !Truthy(_t5148) ? _t5148 : (SEqS(Call(sid_5031, V.Undef, q_5145), "flat") ? V.True : V.False));
}, 1, "", true), FG_5047);
box_5052 = Fn((V _arrowThis5156, int _argc5149, V D__5155, V _a5152, V _a5153, V _a5154, V[] _rest5150) => {
MC[] _mc5188 = _mc;
V x0_5157 = default;
V x1_5158 = default;
V y0_5159 = default;
V y1_5160 = default;
x0_5157 = ((V)(1000000000D));
x1_5158 = ((V)((-1000000000D)));
y0_5159 = ((V)(1000000000D));
y1_5160 = ((V)((-1000000000D)));
InvokeC(D__5155, "forEach", ref _mc5188[608], Fn((V _arrowThis5168, int _argc5161, V o_5167, V _a5164, V _a5165, V _a5166, V[] _rest5162) => {
MC[] _mc5187 = _mc;
IC[] _ic5186 = _ic;
return InvokeC(GetC(o_5167, "L", ref _ic5186[717]), "forEach", ref _mc5187[607], Fn((V _arrowThis5176, int _argc5169, V L_5175, V _a5172, V _a5173, V _a5174, V[] _rest5170) => {
MC[] _mc5185 = _mc;
return InvokeC(L_5175, "forEach", ref _mc5185[606], Fn((V _arrowThis5184, int _argc5177, V p_5183, V _a5180, V _a5181, V _a5182, V[] _rest5178) => {
if (Lt(GetI(p_5183, 0), x0_5157)) {
x0_5157 = GetI(p_5183, 0);
}
if (Gt(GetI(p_5183, 0), x1_5158)) {
x1_5158 = GetI(p_5183, 0);
}
if (Lt(GetI(p_5183, 1), y0_5159)) {
y0_5159 = GetI(p_5183, 1);
}
if (Gt(GetI(p_5183, 1), y1_5160)) {
y1_5160 = GetI(p_5183, 1);
}
return default;
}, 1, "", true));
}, 1, "", true));
}, 1, "", true));
return Lit(ref _sh[180], _ln[180], x0_5157, x1_5158, y0_5159, y1_5160);
return default;
}, 1, "", true);
SP_5053 = InvokeC(Arr(((V)("chashu")), ((V)("heap")), ((V)("egg")), ((V)("nar1")), ((V)("nar2"))), "map", ref _mc5062[610], Fn((V _arrowThis5196, int _argc5189, V n_5195, V _a5192, V _a5193, V _a5194, V[] _rest5190) => {
MC[] _mc5211 = _mc;
IC[] _ic5212 = _ic;
V g_5197 = default;
V D__5198 = default;
V b_5199 = default;
double h_5200 = 0;
g_5197 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, TG_5048);
D__5198 = InvokeC(S_5028, "decals", ref _mc5211[609], Fn((V _arrowThis5208, int _argc5201, V q_5207, V _a5204, V _a5205, V _a5206, V[] _rest5202) => {
IC[] _ic5209 = _ic;
return (GetC(q_5207, "inBody", ref _ic5209[718]) is var _t5210 && !Truthy(_t5210) ? _t5210 : (SEq(Call(sid_5031, V.Undef, q_5207), n_5195) ? V.True : V.False));
}, 1, "", true), g_5197);
b_5199 = Call(box_5052, V.Undef, D__5198);
h_5200 = (ToNum(GetC(b_5199, "y1", ref _ic5212[719])) - ToNum(GetC(b_5199, "y0", ref _ic5212[720])));
return Lit(ref _sh[181], _ln[181], n_5195, g_5197, D__5198, ((V)((ToNum(Add(GetC(b_5199, "x0", ref _ic5212[721]), GetC(b_5199, "x1", ref _ic5212[722]))) / 2D))), ((V)((ToNum(GetC(b_5199, "y1", ref _ic5212[723])) - Min(2.2, (h_5200 * 0.3))))), ((V)((SEqS(n_5195, "heap") ? 1D : 0.5))));
return default;
}, 1, "", true));
hp_5054 = InvokeC(SP_5053, "find", ref _mc5062[611], Fn((V _arrowThis5220, int _argc5213, V o_5219, V _a5216, V _a5217, V _a5218, V[] _rest5214) => {
IC[] _ic5221 = _ic;
return (SEqS(GetC(o_5219, "n", ref _ic5221[724]), "heap") ? V.True : V.False);
}, 1, "", true));
SetC(hp_5054, "sl", InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc5062[612], Fn((V _arrowThis5228, int _argc5222, V _a5224, V _a5225, V _a5226, V _a5227, V[] _rest5223) => {
IC[] _ic5229 = _ic;
return Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[182], _ln[182], ((V)("none")), ((V)("#b07c22")), ((V)(2.2)), ((V)("round"))), GetC(hp_5054, "g", ref _ic5229[725]));
}, 0, "", true)), ref _ic5061[726]);
SetC(hp_5054, "sl2", InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc5062[613], Fn((V _arrowThis5236, int _argc5230, V _a5232, V _a5233, V _a5234, V _a5235, V[] _rest5231) => {
IC[] _ic5237 = _ic;
return Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[183], _ln[183], ((V)("none")), ((V)("#ffd65e")), ((V)(1.5)), ((V)("round"))), GetC(hp_5054, "g", ref _ic5237[727]));
}, 0, "", true)), ref _ic5061[728]);
NS_5055 = InvokeC(Arr(((V)("nori1")), ((V)("nori2"))), "map", ref _mc5062[615], Fn((V _arrowThis5245, int _argc5238, V n_5244, V _a5241, V _a5242, V _a5243, V[] _rest5239) => {
MC[] _mc5259 = _mc;
IC[] _ic5260 = _ic;
V g_5246 = default;
V D__5247 = default;
V b_5248 = default;
g_5246 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, TG_5048);
D__5247 = InvokeC(S_5028, "decals", ref _mc5259[614], Fn((V _arrowThis5256, int _argc5249, V q_5255, V _a5252, V _a5253, V _a5254, V[] _rest5250) => {
IC[] _ic5257 = _ic;
return (GetC(q_5255, "inBody", ref _ic5257[729]) is var _t5258 && !Truthy(_t5258) ? _t5258 : (SEq(Call(sid_5031, V.Undef, q_5255), n_5244) ? V.True : V.False));
}, 1, "", true), g_5246);
b_5248 = Call(box_5052, V.Undef, D__5247);
return Lit(ref _sh[184], _ln[184], n_5244, g_5246, D__5247, ((V)((ToNum(GetC(b_5248, "y1", ref _ic5260[730])) - 0.6))), ((V)((ToNum(Add(GetC(b_5248, "x0", ref _ic5260[731]), GetC(b_5248, "x1", ref _ic5260[732]))) / 2D))));
return default;
}, 1, "", true));
SG_5056 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, TG_5048);
hang_5057 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[185], _ln[185], ((V)("none")), ((V)("#b07c22")), ((V)(2.2)), ((V)("round"))), SG_5056);
hang2_5058 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[186], _ln[186], ((V)("none")), ((V)("#ffd65e")), ((V)(1.5)), ((V)("round"))), SG_5056);
ck_5059 = InvokeC(S_5028, "lgrad", ref _mc5062[616], ((V)("ndck")), Arr(Arr(((V)(0D)), ((V)("#f4d6a4"))), Arr(((V)(0.5)), ((V)("#d9a868"))), Arr(((V)(1D)), ((V)("#a87a44")))), Lit(ref _sh[187], _ln[187], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))));
sticks_5060 = InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5062[618], Fn((V _arrowThis5267, int _argc5261, V _a5263, V _a5264, V _a5265, V _a5266, V[] _rest5262) => {
MC[] _mc5268 = _mc;
return Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[188], _ln[188], (Truthy(InvokeC(CK_5040, "startsWith", ref _mc5268[617], ((V)("url")))) ? ck_5059 : CK_5040)), SG_5056);
}, 0, "", true));
return Lit(ref _sh[189], _ln[189], ((V)(EL_5029)), O_5030, rT_5035, Y0_5033, Y1_5034, Y0_5033, Add(Y0_5033, ((V)(0.3))), Call(rT_5035, V.Undef, Y0_5033), sh_5041, bd_5042, rm_5043, rimB_5044, rimI_5045, broth_5046, FG_5047, TG_5048, rimF_5049, rimL_5050, FL_5051, SP_5053, NS_5055, SG_5056, hang_5057, hang2_5058, sticks_5060, ((V)(34D)), ((V)(55D)), ((V)(86D)), Fn((V _arrowThis5277, int _argc5269, V dx_5275, V dy_5276, V _a5273, V _a5274, V[] _rest5270) => {
IC[] _ic5279 = _ic;
V r_5278 = default;
r_5278 = Call(rT_5035, V.Undef, Add(GetC(S_5028, "HY", ref _ic5279[733]), dy_5276));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_5278) * ToNum(r_5278)) - (ToNum(dx_5275) * ToNum(dx_5275))))) + 0.3)));
return default;
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self5280, int _argc5281, V B_5287, V D_5288, V _a5285, V _a5286, V[] _rest5282) => {
MC[] _mc5332 = _mc;
IC[] _ic5333 = _ic;
V Z3_5289 = default;
V set_5290 = default;
V EL_5291 = default;
V rT_5292 = default;
V YR_5293 = default;
V YB_5294 = default;
V R0_5295 = default;
V PE_5296 = default;
V slurp_5297 = default;
V lid_5298 = default;
V ts_5299 = default;
V RP_5300 = default;
V ring_5301 = default;
V hp_5302 = default;
V A_5303 = default;
double yS_5304 = 0;
double hS_5305 = 0;
V rS_5306 = default;
double nS_5307 = 0;
double wS_5308 = 0;
double q_5309 = 0;
V SPI_5310 = default;
JsStrBuf rd_5311 = null;
V zOf_5312 = default;
V L_5313 = default;
V zt_5314 = default;
double ze_5315 = 0;
double lf_5316 = 0;
double dp_5317 = 0;
V T_5318 = default;
V E_5319 = default;
V tips_5320 = default;
JsStrBuf hd_5321 = null;
V FA_5322 = default;
if (_self5280.IsNullish) _self5280 = GlobalV;
{ V _t5323 = D_5288;
if (_t5323.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5323));
{ V _t5324 = Get(_t5323, "Z3");
Z3_5289 = _t5324; }
{ V _t5325 = Get(_t5323, "set");
set_5290 = _t5325; } }
{ V _t5326 = B_5287;
if (_t5326.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5326));
{ V _t5327 = Get(_t5326, "EL");
EL_5291 = _t5327; }
{ V _t5328 = Get(_t5326, "rT");
rT_5292 = _t5328; }
{ V _t5329 = Get(_t5326, "YR");
YR_5293 = _t5329; }
{ V _t5330 = Get(_t5326, "YB");
YB_5294 = _t5330; }
{ V _t5331 = Get(_t5326, "R0");
R0_5295 = _t5331; } }
PE_5296 = Call(PEf_50, V.Undef, D_5288, EL_5291, rT_5292);
slurp_5297 = Call(clamp_12, V.Undef, InvokeC(D_5288, "bv", ref _mc5332[620], ((V)("slurp"))), ((V)(0D)), ((V)(1.2)));
lid_5298 = Call(clamp_12, V.Undef, InvokeC(D_5288, "bv", ref _mc5332[622], ((V)("lid"))), ((V)((-1D))), ((V)(1.2)));
ts_5299 = GetC(D_5288, "ts", ref _ic5333[734]);
RP_5300 = Fn((V _arrowThis5343, int _argc5334, V r_5340, V y_5341, V f_5342, V _a5339, V[] _rest5335) => {
return Call(PE_5296, V.Undef, ((V)((50D + (ToNum(r_5340) * FdLibm.Sin(ToNum(f_5342)))))), y_5341, ((V)((ToNum(r_5340) * FdLibm.Cos(ToNum(f_5342))))));
}, 3, "", true);
ring_5301 = Fn((V _arrowThis5353, int _argc5344, V r_5350, V y_5351, V n_5352, V _a5349, V[] _rest5345) => {
return Array_from(Lit(ref _sh[190], _ln[190], n_5352), Fn((V _arrowThis5362, int _argc5354, V __5360, V i_5361, V _a5358, V _a5359, V[] _rest5355) => {
return Call(RP_5300, V.Undef, r_5350, y_5351, ((V)(((ToNum(i_5361) / ToNum(n_5352)) * TAU_9))));
}, 2, "", true));
}, 3, "", true);
hp_5302 = Arr();
{
double i_5363 = 0;
i_5363 = 0D;
while (true) {
if (!((i_5363 <= 16D))) break;
V y_5365 = default;
y_5365 = Add(GetC(B_5287, "Y0", ref _ic5333[735]), ((V)((((ToNum(GetC(B_5287, "Y1", ref _ic5333[736])) - ToNum(GetC(B_5287, "Y0", ref _ic5333[737]))) * i_5363) / 16D))));
InvokeC(Call(ring_5301, V.Undef, Call(rT_5292, V.Undef, y_5365), y_5365, ((V)(28D))), "forEach", ref _mc5332[624], Fn((V _arrowThis5373, int _argc5366, V p_5372, V _a5369, V _a5370, V _a5371, V[] _rest5367) => {
MC[] _mc5374 = _mc;
return PushC(hp_5302, ref _mc5374[623], p_5372);
}, 1, "", true));
i_5363++;
}
}
SetC(B_5287, "d", InvokeC(D_5288, "hull", ref _mc5332[625], hp_5302), ref _ic5333[738]);
Call(set_5290, V.Undef, GetC(B_5287, "sh", ref _ic5333[739]), ((V)("d")), GetC(B_5287, "d", ref _ic5333[740]));
A_5303 = InvokeC(GetC(SN_45, "h", ref _ic5333[741]), "frontArc", ref _mc5332[626], D_5288, ((V)(34D)), ((V)(58D)), ((V)(72D)));
if (GtN(GetLen(A_5303), 1D)) {
Call(set_5290, V.Undef, GetC(B_5287, "bd", ref _ic5333[742]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(InvokeC(A_5303, "map", ref _mc5332[630], Fn((V _arrowThis5390, int _argc5383, V f_5389, V _a5386, V _a5387, V _a5388, V[] _rest5384) => {
return Call(RP_5300, V.Undef, Add(Call(rT_5292, V.Undef, ((V)(55.4))), ((V)(0.05))), ((V)(55.4)), f_5389);
}, 1, "", true)), "concat", ref _mc5332[631], InvokeC(InvokeC(InvokeC(A_5303, "slice", ref _mc5332[627]), "reverse", ref _mc5332[628]), "map", ref _mc5332[629], Fn((V _arrowThis5382, int _argc5375, V f_5381, V _a5378, V _a5379, V _a5380, V[] _rest5376) => {
return Call(RP_5300, V.Undef, Add(Call(rT_5292, V.Undef, ((V)(57.1))), ((V)(0.05))), ((V)(57.1)), f_5381);
}, 1, "", true)))));
} else {
Call(set_5290, V.Undef, GetC(B_5287, "bd", ref _ic5333[743]), ((V)("d")), ((V)("M0 0")));
}
yS_5304 = 58.8;
hS_5305 = 4D;
rS_5306 = Add(Call(rT_5292, V.Undef, ((V)((yS_5304 + (hS_5305 / 2D))))), ((V)(0.08)));
nS_5307 = Round(((TAU_9 * ToNum(rS_5306)) / 7.4));
wS_5308 = (TAU_9 / nS_5307);
q_5309 = 0.82;
SPI_5310 = Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(0D)), ((V)(0D))), Arr(((V)(q_5309)), ((V)(0D))), Arr(((V)(q_5309)), ((V)(0.8))), Arr(((V)((q_5309 * 0.25))), ((V)(0.8))), Arr(((V)((q_5309 * 0.25))), ((V)(0.3))), Arr(((V)((q_5309 * 0.62))), ((V)(0.3))), Arr(((V)((q_5309 * 0.62))), ((V)(0.55))));
rd_5311 = JsStrBuf.Local("");
{
double i_5391 = 0;
i_5391 = 0D;
while (true) {
if (!((i_5391 < nS_5307))) break;
double f0_5393 = 0;
double fm_5394 = 0;
f0_5393 = ((i_5391 - 0.41) * wS_5308);
fm_5394 = (f0_5393 + (0.41 * wS_5308));
if (LtN(Invoke(D_5288, "facing", ((V)((50D + (ToNum(rS_5306) * FdLibm.Sin(fm_5394))))), ((V)(yS_5304)), ((V)((ToNum(rS_5306) * FdLibm.Cos(fm_5394)))), ((V)(FdLibm.Sin(fm_5394))), ((V)(0D)), ((V)(FdLibm.Cos(fm_5394)))), 0.08)) {
goto _cont5392;
}
rd_5311.S("M").V(InvokeC(InvokeC(SPI_5310, "map", ref _mc5332[632], Fn((V _arrowThis5406, int _argc5395, V _a5397, V _a5398, V _a5399, V _a5400, V[] _rest5396) => {
double f_5407 = 0;
double y_5408 = 0;
V r_5409 = default;
V u_5403 = default;
V v_5405 = default;
{ V _t5401 = ListOf(_a5397);
{ V _t5402 = GetIdx(_t5401, 0D);
u_5403 = _t5402; }
{ V _t5404 = GetIdx(_t5401, 1D);
v_5405 = _t5404; }
}
f_5407 = (f0_5393 + (ToNum(u_5403) * wS_5308));
y_5408 = (yS_5304 + (ToNum(v_5405) * hS_5305));
r_5409 = Add(Call(rT_5292, V.Undef, ((V)(y_5408))), ((V)(0.08)));
return Call(pt_15, V.Undef, Call(RP_5300, V.Undef, r_5409, ((V)(y_5408)), ((V)(f_5407))));
return default;
}, 1, "", true)), "join", ref _mc5332[633], ((V)("L"))));
_cont5392: ;
i_5391++;
}
}
Call(set_5290, V.Undef, GetC(B_5287, "rm", ref _ic5333[744]), ((V)("d")), (((V)(rd_5311.Str)) is var _t5410 && Truthy(_t5410) ? _t5410 : ((V)("M0 0"))));
Call(set_5290, V.Undef, GetC(B_5287, "rimB", ref _ic5333[745]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_5301, V.Undef, ((V)(37D)), YR_5293, ((V)(56D)))));
Call(set_5290, V.Undef, GetC(B_5287, "rimI", ref _ic5333[746]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_5301, V.Undef, ((V)(35.2)), Add(YR_5293, ((V)(0.1))), ((V)(56D)))));
Call(set_5290, V.Undef, GetC(B_5287, "broth", ref _ic5333[747]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_5301, V.Undef, ((V)(33.6)), YB_5294, ((V)(56D)))));
zOf_5312 = Fn((V _arrowThis5418, int _argc5411, V y_5417, V _a5414, V _a5415, V _a5416, V[] _rest5412) => {
return Add(((V)(((ToNum(y_5417) - ToNum(YB_5294)) / ToNum(EL_5291)))), R0_5295);
}, 1, "", true);
InvokeC(GetC(B_5287, "FL", ref _ic5333[749]), "forEach", ref _mc5332[634], Fn((V _arrowThis5426, int _argc5419, V o_5425, V _a5422, V _a5423, V _a5424, V[] _rest5420) => {
IC[] _ic5427 = _ic;
return Call(set_5290, V.Undef, GetC(o_5425, "e", ref _ic5427[748]), ((V)("d")), Call(decD_26, V.Undef, o_5425, Fn((V _arrowThis5436, int _argc5428, V x_5434, V y_5435, V _a5432, V _a5433, V[] _rest5429) => {
return Call(PE_5296, V.Undef, x_5434, YB_5294, Call(zOf_5312, V.Undef, y_5435));
}, 2, "", true)));
}, 1, "", true));
L_5313 = Arr();
InvokeC(GetC(B_5287, "SP", ref _ic5333[767]), "forEach", ref _mc5332[638], Fn((V _arrowThis5444, int _argc5437, V sp_5443, V _a5440, V _a5441, V _a5442, V[] _rest5438) => {
MC[] _mc5472 = _mc;
IC[] _ic5452 = _ic;
Tup A3_5445 = default;
Tup C_5446 = default;
Tup cy_5447 = default;
V kx_5448 = default;
double ky_5449 = 0;
double sy_5450 = 0;
double oy_5451 = 0;
A3_5445 = new Tup(Add(GetC(sp_5443, "ax", ref _ic5452[750]), ((V)(((ToNum(GetC(D_5288, "ox", ref _ic5452[751])) * 0.05) * ToNum(GetC(sp_5443, "lag", ref _ic5452[752])))))), YB_5294, Call(zOf_5312, V.Undef, GetC(sp_5443, "ay", ref _ic5452[753])));
C_5446 = CallT(PE_5296, V.Undef, A3_5445.Get(0), A3_5445.Get(1), A3_5445.Get(2));
cy_5447 = CallT(PE_5296, V.Undef, A3_5445.Get(0), Add(A3_5445.Get(1), ((V)(1D))), A3_5445.Get(2));
kx_5448 = GetC(D_5288, "kS", ref _ic5452[754]);
ky_5449 = Hypot((ToNum(cy_5447.Get(0)) - ToNum(C_5446.Get(0))), (ToNum(cy_5447.Get(1)) - ToNum(C_5446.Get(1))));
sy_5450 = (SEqS(GetC(sp_5443, "n", ref _ic5452[755]), "heap") ? (1D - (0.1 * ToNum(slurp_5297))) : 1D);
oy_5451 = (((-ToNum(GetC(D_5288, "oy", ref _ic5452[756]))) * 0.08) * ToNum(GetC(sp_5443, "lag", ref _ic5452[757])));
InvokeC(GetC(sp_5443, "D", ref _ic5452[761]), "forEach", ref _mc5472[635], Fn((V _arrowThis5460, int _argc5453, V o_5459, V _a5456, V _a5457, V _a5458, V[] _rest5454) => {
IC[] _ic5461 = _ic;
return Call(set_5290, V.Undef, GetC(o_5459, "e", ref _ic5461[758]), ((V)("d")), Call(decD_26, V.Undef, o_5459, FnTup((V _arrowThis5470, int _argc5462, V x_5468, V y_5469, V _a5466, V _a5467, V[] _rest5463) => {
IC[] _ic5471 = _ic;
return new Tup(Add(C_5446.Get(0), ((V)(((ToNum(x_5468) - ToNum(GetC(sp_5443, "ax", ref _ic5471[759]))) * ToNum(kx_5448))))), Add(Add(C_5446.Get(1), ((V)((((ToNum(y_5469) - ToNum(GetC(sp_5443, "ay", ref _ic5471[760]))) * ky_5449) * sy_5450)))), ((V)(oy_5451))));
}, 2, "", true)));
}, 1, "", true));
if (Truthy(GetC(sp_5443, "sl", ref _ic5452[762]))) {
Tup top_5473 = default;
top_5473 = new Tup(C_5446.Get(0), ((V)((ToNum(C_5446.Get(1)) - ((9D * ky_5449) * sy_5450)))));
InvokeC(GetC(sp_5443, "sl", ref _ic5452[764]), "forEach", ref _mc5472[636], Fn((V _arrowThis5482, int _argc5474, V e_5480, V j_5481, V _a5478, V _a5479, V[] _rest5475) => {
IC[] _ic5490 = _ic;
JsStrBuf d_5483 = null;
d_5483 = JsStrBuf.Local("");
if (GtN(slurp_5297, 0.03)) {
double h_5484 = 0;
V x0_5485 = default;
h_5484 = (13D * ToNum(slurp_5297));
x0_5485 = Add(top_5473.Get(0), ((V)((((ToNum(j_5481) - 1D) * 3.2) * ToNum(kx_5448)))));
{
double i_5486 = 0;
i_5486 = 0D;
while (true) {
if (!((i_5486 <= 14D))) break;
double u_5488 = 0;
u_5488 = (i_5486 / 14D);
d_5483.S((NumTruthy(i_5486) ? "L" : "M")).N(H103(ToNum(Add(x0_5485, ((V)(((1.1 * ToNum(kx_5448)) * FdLibm.Sin((((u_5488 * 9D) + (ToNum(j_5481) * 2.1)) + (ToNum(ts_5299) * 9D)))))))))).S(" ").N(H103((ToNum(top_5473.Get(1)) - ((h_5484 * u_5488) * ky_5449))));
i_5486++;
}
}
}
Call(set_5290, V.Undef, e_5480, ((V)("d")), (((V)(d_5483.Str)) is var _t5489 && Truthy(_t5489) ? _t5489 : ((V)("M0 0"))));
Call(set_5290, V.Undef, GetK(GetC(sp_5443, "sl2", ref _ic5490[763]), j_5481), ((V)("d")), (((V)(d_5483.Str)) is var _t5491 && Truthy(_t5491) ? _t5491 : ((V)("M0 0"))));
return default;
}, 2, "", true));
}
PushC(L_5313, ref _mc5472[637], Lit(ref _sh[191], _ln[191], GetC(sp_5443, "n", ref _ic5452[765]), GetC(sp_5443, "g", ref _ic5452[766]), Call(Z3_5289, V.Undef, A3_5445.Get(0), A3_5445.Get(1), A3_5445.Get(2))));
return default;
}, 1, "", true));
InvokeC(GetC(B_5287, "NS", ref _ic5333[776]), "forEach", ref _mc5332[641], Fn((V _arrowThis5499, int _argc5492, V sh_5498, V _a5495, V _a5496, V _a5497, V[] _rest5493) => {
MC[] _mc5523 = _mc;
IC[] _ic5502 = _ic;
V z_5500 = default;
double sw_5501 = 0;
z_5500 = Call(zOf_5312, V.Undef, GetC(sh_5498, "yb", ref _ic5502[768]));
sw_5501 = H408(((-ToNum(GetC(D_5288, "ox", ref _ic5502[769]))) * 0.05), (-0.6), 0.6);
InvokeC(GetC(sh_5498, "D", ref _ic5502[772]), "forEach", ref _mc5523[639], Fn((V _arrowThis5510, int _argc5503, V o_5509, V _a5506, V _a5507, V _a5508, V[] _rest5504) => {
IC[] _ic5511 = _ic;
return Call(set_5290, V.Undef, GetC(o_5509, "e", ref _ic5511[770]), ((V)("d")), Call(decD_26, V.Undef, o_5509, Fn((V _arrowThis5520, int _argc5512, V x_5518, V y_5519, V _a5516, V _a5517, V[] _rest5513) => {
IC[] _ic5522 = _ic;
double up_5521 = 0;
up_5521 = (Max(0D, (ToNum(GetC(sh_5498, "yb", ref _ic5522[771])) - ToNum(y_5519))) / 20D);
return Call(PE_5296, V.Undef, Add(x_5518, ((V)(((sw_5501 * up_5521) * 5D)))), ((V)(((ToNum(y_5519) - (ToNum(EL_5291) * (ToNum(z_5500) - ToNum(R0_5295)))) + ((up_5521 * up_5521) * 0.3)))), ((V)((ToNum(z_5500) - (up_5521 * 1.5)))));
return default;
}, 2, "", true)));
}, 1, "", true));
PushC(L_5313, ref _mc5523[640], Lit(ref _sh[192], _ln[192], GetC(sh_5498, "n", ref _ic5502[773]), GetC(sh_5498, "g", ref _ic5502[774]), ((V)((ToNum(Call(Z3_5289, V.Undef, GetC(sh_5498, "cx", ref _ic5502[775]), ((V)((ToNum(YB_5294) - 8D))), z_5500)) - 4D)))));
return default;
}, 1, "", true));
zt_5314 = Call(zOf_5312, V.Undef, ((V)(46.4)));
ze_5315 = (ToNum(zt_5314) - 9D);
lf_5316 = Max(0D, ToNum(lid_5298));
dp_5317 = Min(0D, ToNum(lid_5298));
T_5318 = Arr(Arr(((V)(53.8)), ((V)(39.6))), Arr(((V)(56.8)), ((V)(41.2))));
E_5319 = Arr(Arr(((V)(88.6)), ((V)(13.4))), Arr(((V)(92.4)), ((V)(17.4))));
tips_5320 = Arr();
InvokeC(GetC(B_5287, "sticks", ref _ic5333[779]), "forEach", ref _mc5332[643], Fn((V _arrowThis5532, int _argc5524, V e_5530, V i_5531, V _a5528, V _a5529, V[] _rest5525) => {
MC[] _mc5546 = _mc;
IC[] _ic5545 = _ic;
V t3_5533 = default;
Tup e3_5534 = default;
Tup a_5535 = default;
Tup b_5536 = default;
double dx_5537 = 0;
double dy_5538 = 0;
V l_5539 = default;
double nx_5540 = 0;
double ny_5541 = 0;
double w0_5542 = 0;
double w1_5543 = 0;
t3_5533 = Arr(((V)((ToNum(GetI(GetK(T_5318, i_5531), 0)) - (2D * lf_5316)))), ((V)((((ToNum(GetI(GetK(T_5318, i_5531), 1)) - (ToNum(EL_5291) * (ToNum(zt_5314) - ToNum(R0_5295)))) - (11D * lf_5316)) - (2.5 * dp_5317)))), zt_5314);
e3_5534 = new Tup(((V)(((ToNum(GetI(GetK(E_5319, i_5531), 0)) - (5D * lf_5316)) + (2D * dp_5317)))), ((V)((((ToNum(GetI(GetK(E_5319, i_5531), 1)) - (ToNum(EL_5291) * (ze_5315 - ToNum(R0_5295)))) - (8D * lf_5316)) - (3D * dp_5317)))), ((V)(ze_5315)));
a_5535 = CallT(PE_5296, V.Undef, GetI(t3_5533, 0), GetI(t3_5533, 1), GetI(t3_5533, 2));
b_5536 = CallT(PE_5296, V.Undef, e3_5534.Get(0), e3_5534.Get(1), e3_5534.Get(2));
dx_5537 = (ToNum(b_5536.Get(0)) - ToNum(a_5535.Get(0)));
dy_5538 = (ToNum(b_5536.Get(1)) - ToNum(a_5535.Get(1)));
l_5539 = (((V)(Hypot(dx_5537, dy_5538))) is var _t5544 && Truthy(_t5544) ? _t5544 : ((V)(1D)));
nx_5540 = ((-dy_5538) / ToNum(l_5539));
ny_5541 = (dx_5537 / ToNum(l_5539));
w0_5542 = (0.72 * ToNum(GetC(D_5288, "kS", ref _ic5545[777])));
w1_5543 = (1.15 * ToNum(GetC(D_5288, "kS", ref _ic5545[778])));
PushC(tips_5320, ref _mc5546[642], t3_5533);
Call(set_5290, V.Undef, e_5530, ((V)("d")), Call(polyD_16, V.Undef, Arr(Arr(Add(a_5535.Get(0), ((V)((nx_5540 * w0_5542)))), Add(a_5535.Get(1), ((V)((ny_5541 * w0_5542))))), Arr(Add(b_5536.Get(0), ((V)((nx_5540 * w1_5543)))), Add(b_5536.Get(1), ((V)((ny_5541 * w1_5543))))), Arr(((V)((ToNum(b_5536.Get(0)) - (nx_5540 * w1_5543)))), ((V)((ToNum(b_5536.Get(1)) - (ny_5541 * w1_5543))))), Arr(((V)((ToNum(a_5535.Get(0)) - (nx_5540 * w0_5542)))), ((V)((ToNum(a_5535.Get(1)) - (ny_5541 * w0_5542))))))));
return default;
}, 2, "", true));
hd_5321 = JsStrBuf.Local("");
if ((lf_5316 > 0.04)) {
Tup m3_5547 = default;
Tup b3_5548 = default;
m3_5547 = new Tup(((V)((ToNum(Add(GetI(GetI(tips_5320, 0), 0), GetI(GetI(tips_5320, 1), 0))) / 2D))), ((V)(((ToNum(Add(GetI(GetI(tips_5320, 0), 1), GetI(GetI(tips_5320, 1), 1))) / 2D) + 0.6))), zt_5314);
b3_5548 = new Tup(((V)(48D)), ((V)((ToNum(YB_5294) - 8D))), Add(zt_5314, ((V)(3D))));
{
double j_5549 = 0;
j_5549 = 0D;
while (true) {
if (!((j_5549 < 4D))) break;
V Q_5551 = default;
Q_5551 = Arr();
{
double i_5552 = 0;
i_5552 = 0D;
while (true) {
if (!((i_5552 <= 16D))) break;
double u_5554 = 0;
V x_5555 = default;
V y_5556 = default;
V z_5557 = default;
u_5554 = (i_5552 / 16D);
x_5555 = Add(Add(Add(m3_5547.Get(0), ((V)(((ToNum(b3_5548.Get(0)) - ToNum(m3_5547.Get(0))) * u_5554)))), ((V)((((j_5549 - 1.5) * 1.1) * u_5554)))), ((V)(((1.2 * FdLibm.Sin((((u_5554 * 10D) + (j_5549 * 1.9)) + (ToNum(ts_5299) * 4D)))) * FdLibm.Sin((u_5554 * System.Math.PI))))));
y_5556 = Add(m3_5547.Get(1), ((V)(((ToNum(b3_5548.Get(1)) - ToNum(m3_5547.Get(1))) * u_5554))));
z_5557 = Add(m3_5547.Get(2), ((V)(((ToNum(b3_5548.Get(2)) - ToNum(m3_5547.Get(2))) * u_5554))));
PushC(Q_5551, ref _mc5332[644], Call(PE_5296, V.Undef, x_5555, y_5556, z_5557));
i_5552++;
}
}
hd_5321.V(Call(runs_21, V.Undef, Q_5551, InvokeC(Q_5551, "map", ref _mc5332[645], Fn((V _arrowThis5564, int _argc5558, V _a5560, V _a5561, V _a5562, V _a5563, V[] _rest5559) => {
return (true ? V.True : V.False);
}, 0, "", true))));
j_5549++;
}
}
}
Call(set_5290, V.Undef, GetC(B_5287, "hang", ref _ic5333[780]), ((V)("d")), (((V)(hd_5321.Str)) is var _t5565 && Truthy(_t5565) ? _t5565 : ((V)("M0 0"))));
Call(set_5290, V.Undef, GetC(B_5287, "hang2", ref _ic5333[781]), ((V)("d")), (((V)(hd_5321.Str)) is var _t5566 && Truthy(_t5566) ? _t5566 : ((V)("M0 0"))));
PushC(L_5313, ref _mc5332[646], Lit(ref _sh[193], _ln[193], ((V)("st")), GetC(B_5287, "SG", ref _ic5333[782]), Add(Call(Z3_5289, V.Undef, ((V)(70D)), ((V)((ToNum(YB_5294) - 12D))), zt_5314), ((V)(1D)))));
InvokeC(L_5313, "sort", ref _mc5332[647], Fn((V _arrowThis5575, int _argc5567, V a_5573, V b_5574, V _a5571, V _a5572, V[] _rest5568) => {
IC[] _ic5576 = _ic;
return ((V)((ToNum(GetC(a_5573, "z", ref _ic5576[783])) - ToNum(GetC(b_5574, "z", ref _ic5576[784])))));
}, 2, "", true));
InvokeC(SN_45, "order", ref _mc5332[648], GetC(B_5287, "TG", ref _ic5333[785]), L_5313);
FA_5322 = InvokeC(GetC(SN_45, "h", ref _ic5333[786]), "frontArc", ref _mc5332[649], D_5288, ((V)(37D)), YR_5293, ((V)(72D)));
Call(set_5290, V.Undef, GetC(B_5287, "rimF", ref _ic5333[787]), ((V)("d")), (GtN(GetLen(FA_5322), 1D) ? Call(polyW_18, V.Undef, InvokeC(InvokeC(FA_5322, "map", ref _mc5332[653], Fn((V _arrowThis5592, int _argc5585, V f_5591, V _a5588, V _a5589, V _a5590, V[] _rest5586) => {
return Call(RP_5300, V.Undef, ((V)(37.2)), YR_5293, f_5591);
}, 1, "", true)), "concat", ref _mc5332[654], InvokeC(InvokeC(InvokeC(FA_5322, "slice", ref _mc5332[650]), "reverse", ref _mc5332[651]), "map", ref _mc5332[652], Fn((V _arrowThis5584, int _argc5577, V f_5583, V _a5580, V _a5581, V _a5582, V[] _rest5578) => {
return Call(RP_5300, V.Undef, ((V)(33.4)), YB_5294, f_5583);
}, 1, "", true)))) : ((V)("M0 0"))));
Call(set_5290, V.Undef, GetC(B_5287, "rimL", ref _ic5333[788]), ((V)("d")), (GtN(GetLen(FA_5322), 1D) ? Call(runs_21, V.Undef, InvokeC(FA_5322, "map", ref _mc5332[655], Fn((V _arrowThis5600, int _argc5593, V f_5599, V _a5596, V _a5597, V _a5598, V[] _rest5594) => {
return Call(RP_5300, V.Undef, ((V)(36.3)), ((V)((ToNum(YR_5293) - 0.05))), f_5599);
}, 1, "", true)), InvokeC(FA_5322, "map", ref _mc5332[656], Fn((V _arrowThis5607, int _argc5601, V _a5603, V _a5604, V _a5605, V _a5606, V[] _rest5602) => {
return (true ? V.True : V.False);
}, 0, "", true))) : ((V)("M0 0"))));
return default;
}, 2, "draw", false)).V, ref _ic52[789]);
SetC(MODELS_44, "flossie", NewObj(2).Put("setup", Fn((V _self5608, int _argc5609, V S_5615, V _a5612, V _a5613, V _a5614, V[] _rest5610) => {
MC[] _mc5651 = _mc;
IC[] _ic5673 = _ic;
V sk_5616 = default;
V C_5617 = default;
double R_5618 = 0;
V pf_5619 = default;
V PF_5620 = default;
V BF_5621 = default;
V fP_5622 = default;
V fB_5623 = default;
V st_5624 = default;
V stick_5625 = default;
V sts_5626 = default;
V BG_5627 = default;
V FG_5628 = default;
V sP_5629 = default;
V sB_5630 = default;
V PU_5631 = default;
double n_5632 = 0;
V wisp_5633 = default;
V wisp2_5634 = default;
V spk_5635 = default;
if (_self5608.IsNullish) _self5608 = GlobalV;
{ V _t5636 = S_5615;
if (_t5636.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5636));
{ V _t5637 = Get(_t5636, "sk");
sk_5616 = _t5637; } }
C_5617 = Arr(((V)(50D)), ((V)(51D)));
R_5618 = 28D;
pf_5619 = InvokeC(S_5615, "hide", ref _mc5651[659], Fn((V _arrowThis5645, int _argc5638, V q_5644, V _a5641, V _a5642, V _a5643, V[] _rest5639) => {
MC[] _mc5649 = _mc;
IC[] _ic5646 = _ic;
return (((GetC(q_5644, "inBody", ref _ic5646[790]) is var _t5647 && !Truthy(_t5647) ? _t5647 : (SEqS(GetC(q_5644, "tag", ref _ic5646[791]), "circle") ? V.True : V.False)) is var _t5648 && !Truthy(_t5648) ? _t5648 : (!SEq(q_5644, GetC(S_5615, "sk", ref _ic5646[792])) ? V.True : V.False)) is var _t5650 && !Truthy(_t5650) ? _t5650 : InvokeC(NewRegExp(RX2, "^url", ""), "test", ref _mc5649[658], InvokeC(S_5615, "f", ref _mc5649[657], q_5644)));
}, 1, "", true));
PF_5620 = (InvokeC(pf_5619, "find", ref _mc5651[664], Fn((V _arrowThis5659, int _argc5652, V q_5658, V _a5655, V _a5656, V _a5657, V[] _rest5653) => {
MC[] _mc5660 = _mc;
return (InvokeC(NewRegExp(RX13, "#p_", ""), "test", ref _mc5660[661], InvokeC(S_5615, "f", ref _mc5660[660], q_5658)) is var _t5661 && Truthy(_t5661) ? _t5661 : InvokeC(NewRegExp(RX14, "url\\(#p", ""), "test", ref _mc5660[663], InvokeC(S_5615, "f", ref _mc5660[662], q_5658)));
}, 1, "", true)) is var _t5662 && Truthy(_t5662) ? _t5662 : NewObj(0).V);
BF_5621 = (InvokeC(pf_5619, "find", ref _mc5651[667], Fn((V _arrowThis5670, int _argc5663, V q_5669, V _a5666, V _a5667, V _a5668, V[] _rest5664) => {
MC[] _mc5671 = _mc;
return InvokeC(NewRegExp(RX15, "url\\(#b", ""), "test", ref _mc5671[666], InvokeC(S_5615, "f", ref _mc5671[665], q_5669));
}, 1, "", true)) is var _t5672 && Truthy(_t5672) ? _t5672 : NewObj(0).V);
fP_5622 = (Truthy(GetC(PF_5620, "e", ref _ic5673[793])) ? InvokeC(S_5615, "f", ref _mc5651[668], PF_5620) : ((V)("#ffbede")));
fB_5623 = (Truthy(GetC(BF_5621, "e", ref _ic5673[794])) ? InvokeC(S_5615, "f", ref _mc5651[669], BF_5621) : ((V)("#b8e0ff")));
st_5624 = GetI(InvokeC(S_5615, "hide", ref _mc5651[672], Fn((V _arrowThis5681, int _argc5674, V q_5680, V _a5677, V _a5678, V _a5679, V[] _rest5675) => {
MC[] _mc5683 = _mc;
IC[] _ic5682 = _ic;
return (GetC(q_5680, "inBody", ref _ic5682[795]) is var _t5684 && !Truthy(_t5684) ? _t5684 : InvokeC(NewRegExp(RX16, "^M46 74", ""), "test", ref _mc5683[671], InvokeC(S_5615, "d", ref _mc5683[670], q_5680)));
}, 1, "", true)), 0);
InvokeC(S_5615, "hide", ref _mc5651[676], Fn((V _arrowThis5692, int _argc5685, V q_5691, V _a5688, V _a5689, V _a5690, V[] _rest5686) => {
MC[] _mc5694 = _mc;
IC[] _ic5693 = _ic;
return (GetC(q_5691, "inBody", ref _ic5693[796]) is var _t5695 && !Truthy(_t5695) ? _t5695 : (((SEqS(InvokeC(S_5615, "s", ref _mc5694[673], q_5691), "#ff8ac4") || SEqS(InvokeC(S_5615, "s", ref _mc5694[674], q_5691), "#ffffff")) || SEqS(InvokeC(S_5615, "s", ref _mc5694[675], q_5691), "#b8e0ff")) ? V.True : V.False));
}, 1, "", true));
InvokeC(S_5615, "hide", ref _mc5651[677], Fn((V _arrowThis5703, int _argc5696, V q_5702, V _a5699, V _a5700, V _a5701, V[] _rest5697) => {
IC[] _ic5704 = _ic;
return ((((!(Truthy(GetC(q_5702, "inBody", ref _ic5704[797]))) && SEqS(GetC(q_5702, "tag", ref _ic5704[798]), "path")) && SEqS(GetC(q_5702, "role", ref _ic5704[799]), "face")) && LtN(GetC(q_5702, "cy", ref _ic5704[800]), 40D)) ? V.True : V.False);
}, 1, "", true));
stick_5625 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[194], _ln[194], (Truthy(st_5624) ? InvokeC(S_5615, "f", ref _mc5651[678], st_5624) : ((V)("#ffffff")))), GetC(S_5615, "gB", ref _ic5673[801]));
sts_5626 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[195], _ln[195], ((V)("none")), ((V)("#ff8ac4")), ((V)(1.3)), ((V)("round"))), GetC(S_5615, "gB", ref _ic5673[802]));
BG_5627 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, GetC(S_5615, "gB", ref _ic5673[803]));
FG_5628 = InvokeC(S_5615, "g", ref _mc5651[679]);
sP_5629 = InvokeC(S_5615, "rgrad", ref _mc5651[680], ((V)("flp")), Arr(Arr(((V)(0D)), ((V)("#fff3f9"))), Arr(((V)(0.55)), ((V)("#ffcbe5"))), Arr(((V)(1D)), ((V)("#f7afd3")))), Lit(ref _sh[196], _ln[196], ((V)("42%")), ((V)("36%")), ((V)("68%"))));
sB_5630 = InvokeC(S_5615, "rgrad", ref _mc5651[681], ((V)("flb")), Arr(Arr(((V)(0D)), ((V)("#f4fbff"))), Arr(((V)(0.55)), ((V)("#cbe8ff"))), Arr(((V)(1D)), ((V)("#a6d2f6")))), Lit(ref _sh[197], _ln[197], ((V)("42%")), ((V)("36%")), ((V)("68%"))));
PU_5631 = Arr();
n_5632 = 34D;
{
double i_5705 = 0;
i_5705 = 0D;
while (true) {
if (!((i_5705 < n_5632))) break;
double yy_5707 = 0;
double rr_5708 = 0;
double a_5709 = 0;
double dx_5710 = 0;
double dz_5711 = 0;
double dy_5712 = 0;
yy_5707 = (1D - ((2D * (i_5705 + 0.5)) / n_5632));
rr_5708 = System.Math.Sqrt((1D - (yy_5707 * yy_5707)));
a_5709 = (i_5705 * 2.39996);
dx_5710 = (rr_5708 * FdLibm.Cos(a_5709));
dz_5711 = (rr_5708 * FdLibm.Sin(a_5709));
dy_5712 = (-yy_5707);
if (((dz_5711 > 0.3) && (dy_5712 > (-0.55)))) {
goto _cont5706;
}
if ((dy_5712 > 0.8)) {
goto _cont5706;
}
PushC(PU_5631, ref _mc5651[682], Lit(ref _sh[198], _ln[198], Arr(((V)(dx_5710)), ((V)(dy_5712)), ((V)(dz_5711))), ((V)(((R_5618 - 3D) + (ToNum(Call(rnd_22, V.Undef, ((V)(i_5705)))) * 3D)))), ((V)((10D + (ToNum(Call(rnd_22, V.Undef, ((V)((i_5705 * 3D))))) * 4D)))), (((i_5705 % 3D) == 1D) ? sB_5630 : sP_5629), ((V)(JsStrBuf.Begin().S("u").N(i_5705).End()))));
_cont5706: ;
i_5705++;
}
}
InvokeC(PU_5631, "forEach", ref _mc5651[683], Fn((V _arrowThis5720, int _argc5713, V o_5719, V _a5716, V _a5717, V _a5718, V[] _rest5714) => {
IC[] _ic5721 = _ic;
SetC(o_5719, "e", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[199], _ln[199], GetC(o_5719, "c", ref _ic5721[804])), BG_5627), ref _ic5721[805]);
return default;
}, 1, "", true));
wisp_5633 = InvokeC(S_5615, "path", ref _mc5651[684], Lit(ref _sh[200], _ln[200], ((V)("none")), ((V)("#ffffff")), ((V)(1.4)), ((V)(0.55)), ((V)("round"))));
wisp2_5634 = InvokeC(S_5615, "path", ref _mc5651[685], Lit(ref _sh[201], _ln[201], ((V)("none")), ((V)("#b8e0ff")), ((V)(1.8)), ((V)(0.85)), ((V)("round"))));
spk_5635 = InvokeC(S_5615, "path", ref _mc5651[686], Lit(ref _sh[202], _ln[202], ((V)("#ffffff")), ((V)(0.95))));
return Lit(ref _sh[203], _ln[203], C_5617, ((V)(R_5618)), PU_5631, BG_5627, FG_5628, stick_5625, sts_5626, wisp_5633, wisp2_5634, spk_5635, ((V)(28D)), ((V)(30D)), ((V)(76D)), Fn((V _arrowThis5729, int _argc5722, V y_5728, V _a5725, V _a5726, V _a5727, V[] _rest5723) => {
return ((V)(System.Math.Sqrt(Max(0D, ((R_5618 * R_5618) - ((ToNum(y_5728) - ToNum(GetI(C_5617, 1))) * (ToNum(y_5728) - ToNum(GetI(C_5617, 1)))))))));
}, 1, "rT", true), Fn((V _arrowThis5738, int _argc5730, V dx_5736, V dy_5737, V _a5734, V _a5735, V[] _rest5731) => {
return ((V)((System.Math.Sqrt(Max(0D, (((R_5618 * R_5618) - (ToNum(dx_5736) * ToNum(dx_5736))) - (ToNum(dy_5737) * ToNum(dy_5737))))) + 0.3)));
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self5739, int _argc5740, V B_5746, V D_5747, V _a5744, V _a5745, V[] _rest5741) => {
MC[] _mc5769 = _mc;
IC[] _ic5770 = _ic;
V P3_5748 = default;
V Z3_5749 = default;
V set_5750 = default;
V C_5751 = default;
V R_5752 = default;
V fl_5753 = default;
double sw_5754 = 0;
V ts_5755 = default;
V sp_5756 = default;
JsStrBuf sd_5757 = null;
V L_5758 = default;
V S3_5759 = default;
V wl_5760 = default;
JsStrBuf kd_5761 = null;
if (_self5739.IsNullish) _self5739 = GlobalV;
{ V _t5762 = D_5747;
if (_t5762.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5762));
{ V _t5763 = Get(_t5762, "P3");
P3_5748 = _t5763; }
{ V _t5764 = Get(_t5762, "Z3");
Z3_5749 = _t5764; }
{ V _t5765 = Get(_t5762, "set");
set_5750 = _t5765; } }
{ V _t5766 = B_5746;
if (_t5766.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5766));
{ V _t5767 = Get(_t5766, "C");
C_5751 = _t5767; }
{ V _t5768 = Get(_t5766, "R");
R_5752 = _t5768; } }
fl_5753 = Call(clamp_12, V.Undef, InvokeC(D_5747, "bv", ref _mc5769[688], ((V)("fluff"))), ((V)(0D)), ((V)(1.6)));
sw_5754 = (ToNum(InvokeC(D_5747, "bv", ref _mc5769[689], ((V)("swirl")))) * TAU_9);
ts_5755 = GetC(D_5747, "ts", ref _ic5770[806]);
sp_5756 = Arr();
{
double i_5771 = 0;
i_5771 = 0D;
while (true) {
if (!((i_5771 <= 8D))) break;
double th_5773 = 0;
double cr_5774 = 0;
th_5773 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_5771) / 8D));
cr_5774 = FdLibm.Cos(th_5773);
{
double k_5775 = 0;
k_5775 = 0D;
while (true) {
if (!((k_5775 < 20D))) break;
double f_5777 = 0;
f_5777 = ((k_5775 / 20D) * TAU_9);
PushC(sp_5756, ref _mc5769[690], Call(P3_5748, V.Undef, Add(GetI(C_5751, 0), ((V)(((ToNum(R_5752) * cr_5774) * FdLibm.Sin(f_5777))))), Add(GetI(C_5751, 1), ((V)((ToNum(R_5752) * FdLibm.Sin(th_5773))))), ((V)(((ToNum(R_5752) * cr_5774) * FdLibm.Cos(f_5777))))));
k_5775++;
}
}
i_5771++;
}
}
SetC(B_5746, "d", InvokeC(D_5747, "hull", ref _mc5769[691], sp_5756), ref _ic5770[807]);
Call(set_5750, V.Undef, GetC(B_5746, "stick", ref _ic5770[808]), ((V)("d")), InvokeC(GetC(SN_45, "h", ref _ic5770[809]), "tubeD", ref _mc5769[692], D_5747, Arr(Arr(((V)(50D)), ((V)(76D)), ((V)(0D))), Arr(((V)(50D)), ((V)(97.4)), ((V)(0D)))), Arr(((V)(3.7)), ((V)(3.3)))));
sd_5757 = new JsStrBuf("");
InvokeC(Arr(((V)(80D)), ((V)(85.5)), ((V)(91D)), ((V)(96D))), "forEach", ref _mc5769[695], Fn((V _arrowThis5785, int _argc5778, V y0_5784, V _a5781, V _a5782, V _a5783, V[] _rest5779) => {
MC[] _mc5793 = _mc;
V Q_5786 = default;
V ok_5787 = default;
Q_5786 = Arr();
ok_5787 = Arr();
{
double j_5788 = 0;
j_5788 = 0D;
while (true) {
if (!((j_5788 <= 8D))) break;
double a_5790 = 0;
V y_5791 = default;
double r_5792 = 0;
a_5790 = ((-1.4) + ((j_5788 / 8D) * 2.8));
y_5791 = Add(y0_5784, ((V)((j_5788 * 0.42))));
r_5792 = 3.75;
PushC(Q_5786, ref _mc5793[693], Call(P3_5748, V.Undef, ((V)((50D + (r_5792 * FdLibm.Sin(a_5790))))), y_5791, ((V)((r_5792 * FdLibm.Cos(a_5790))))));
PushC(ok_5787, ref _mc5793[694], (GtN(Invoke(D_5747, "facing", ((V)((50D + (r_5792 * FdLibm.Sin(a_5790))))), y_5791, ((V)((r_5792 * FdLibm.Cos(a_5790)))), ((V)(FdLibm.Sin(a_5790))), ((V)(0D)), ((V)(FdLibm.Cos(a_5790)))), 0D) ? V.True : V.False));
j_5788++;
}
}
sd_5757.V(Call(runs_21, V.Undef, Q_5786, ok_5787));
return default;
}, 1, "", true));
Call(set_5750, V.Undef, GetC(B_5746, "sts", ref _ic5770[810]), ((V)("d")), (((V)(sd_5757.Str)) is var _t5794 && Truthy(_t5794) ? _t5794 : ((V)("M0 0"))));
L_5758 = InvokeC(InvokeC(GetC(B_5746, "PU", ref _ic5770[827]), "map", ref _mc5769[696], Fn((V _arrowThis5813, int _argc5805, V o_5811, V i_5812, V _a5809, V _a5810, V[] _rest5806) => {
IC[] _ic5825 = _ic;
double ca_5814 = 0;
double sa_5815 = 0;
double dx_5816 = 0;
double dz_5817 = 0;
double rho_5818 = 0;
double up_5819 = 0;
V x_5820 = default;
double y_5821 = 0;
double z_5822 = 0;
V c_5823 = default;
V zz_5824 = default;
ca_5814 = FdLibm.Cos(sw_5754);
sa_5815 = FdLibm.Sin(sw_5754);
dx_5816 = ((ToNum(GetI(GetC(o_5811, "d", ref _ic5825[813]), 0)) * ca_5814) + (ToNum(GetI(GetC(o_5811, "d", ref _ic5825[814]), 2)) * sa_5815));
dz_5817 = (((-ToNum(GetI(GetC(o_5811, "d", ref _ic5825[815]), 0))) * sa_5815) + (ToNum(GetI(GetC(o_5811, "d", ref _ic5825[816]), 2)) * ca_5814));
rho_5818 = ((ToNum(GetC(o_5811, "rho", ref _ic5825[817])) * (1D + (ToNum(fl_5753) * 0.1))) + (FdLibm.Sin(ToNum(Add(((V)((ToNum(ts_5755) * 1.3))), i_5812))) * 0.4));
up_5819 = H408((-ToNum(GetI(GetC(o_5811, "d", ref _ic5825[818]), 1))), 0D, 1D);
x_5820 = Add(Add(GetI(C_5751, 0), ((V)((rho_5818 * dx_5816)))), ((V)(((ToNum(GetC(D_5747, "ox", ref _ic5825[819])) * 0.2) * up_5819))));
y_5821 = (ToNum(Add(GetI(C_5751, 1), ((V)((rho_5818 * ToNum(GetI(GetC(o_5811, "d", ref _ic5825[820]), 1))))))) - ((ToNum(GetC(D_5747, "oy", ref _ic5825[821])) * 0.25) * up_5819));
z_5822 = (rho_5818 * dz_5817);
c_5823 = Call(P3_5748, V.Undef, x_5820, ((V)(y_5821)), ((V)(z_5822)));
zz_5824 = Call(Z3_5749, V.Undef, x_5820, ((V)(y_5821)), ((V)(z_5822)));
Call(set_5750, V.Undef, GetC(o_5811, "e", ref _ic5825[822]), ((V)("d")), Call(circD_19, V.Undef, c_5823, ((V)(((ToNum(GetC(o_5811, "r", ref _ic5825[823])) * (1D + (ToNum(fl_5753) * 0.22))) * ToNum(GetC(D_5747, "kS", ref _ic5825[824])))))));
return Lit(ref _sh[204], _ln[204], GetC(o_5811, "id", ref _ic5825[825]), GetC(o_5811, "e", ref _ic5825[826]), zz_5824);
return default;
}, 2, "", true)), "sort", ref _mc5769[697], Fn((V _arrowThis5803, int _argc5795, V a_5801, V b_5802, V _a5799, V _a5800, V[] _rest5796) => {
IC[] _ic5804 = _ic;
return ((V)((ToNum(GetC(a_5801, "z", ref _ic5804[811])) - ToNum(GetC(b_5802, "z", ref _ic5804[812])))));
}, 2, "", true));
InvokeC(L_5758, "forEach", ref _mc5769[699], Fn((V _arrowThis5833, int _argc5826, V l_5832, V _a5829, V _a5830, V _a5831, V[] _rest5827) => {
MC[] _mc5836 = _mc;
IC[] _ic5835 = _ic;
V tg_5834 = default;
tg_5834 = (GtN(GetC(l_5832, "z", ref _ic5835[830]), 6D) ? GetC(B_5746, "FG", ref _ic5835[828]) : GetC(B_5746, "BG", ref _ic5835[829]));
if (!SEq(GetC(GetC(l_5832, "e", ref _ic5835[831]), "parentNode", ref _ic5835[832]), tg_5834)) {
InvokeC(tg_5834, "appendChild", ref _mc5836[698], GetC(l_5832, "e", ref _ic5835[833]));
}
return default;
}, 1, "", true));
InvokeC(SN_45, "order", ref _mc5769[701], GetC(B_5746, "BG", ref _ic5770[834]), InvokeC(L_5758, "filter", ref _mc5769[700], Fn((V _arrowThis5844, int _argc5837, V l_5843, V _a5840, V _a5841, V _a5842, V[] _rest5838) => {
IC[] _ic5845 = _ic;
return (LeN(GetC(l_5843, "z", ref _ic5845[835]), 6D) ? V.True : V.False);
}, 1, "", true)));
InvokeC(SN_45, "order", ref _mc5769[703], GetC(B_5746, "FG", ref _ic5770[836]), InvokeC(L_5758, "filter", ref _mc5769[702], Fn((V _arrowThis5853, int _argc5846, V l_5852, V _a5849, V _a5850, V _a5851, V[] _rest5847) => {
IC[] _ic5854 = _ic;
return (GtN(GetC(l_5852, "z", ref _ic5854[837]), 6D) ? V.True : V.False);
}, 1, "", true)));
S3_5759 = FnTup((V _arrowThis5863, int _argc5855, V x_5861, V y_5862, V _a5859, V _a5860, V[] _rest5856) => {
double dz_5864 = 0;
dz_5864 = System.Math.Sqrt(Max(0D, (((ToNum(R_5752) * ToNum(R_5752)) - ((ToNum(x_5861) - ToNum(GetI(C_5751, 0))) * (ToNum(x_5861) - ToNum(GetI(C_5751, 0))))) - ((ToNum(y_5862) - ToNum(GetI(C_5751, 1))) * (ToNum(y_5862) - ToNum(GetI(C_5751, 1)))))));
return new Tup(Call(P3_5748, V.Undef, x_5861, y_5862, ((V)((dz_5864 + 0.2)))), (GtN(Invoke(D_5747, "facing", x_5861, y_5862, ((V)(dz_5864)), ((V)((ToNum(x_5861) - ToNum(GetI(C_5751, 0))))), ((V)((ToNum(y_5862) - ToNum(GetI(C_5751, 1))))), ((V)(dz_5864))), 0.5) ? V.True : V.False));
return default;
}, 2, "", true);
wl_5760 = Fn((V _arrowThis5872, int _argc5865, V pts_5871, V _a5868, V _a5869, V _a5870, V[] _rest5866) => {
MC[] _mc5882 = _mc;
V Q_5873 = default;
Q_5873 = InvokeC(pts_5871, "map", ref _mc5882[704], FnTup((V _arrowThis5881, int _argc5874, V p_5880, V _a5877, V _a5878, V _a5879, V[] _rest5875) => {
return CallT(S3_5759, V.Undef, GetI(p_5880, 0), GetI(p_5880, 1));
}, 1, "", true));
return Call(runs_21, V.Undef, InvokeC(Q_5873, "map", ref _mc5882[705], Fn((V _arrowThis5890, int _argc5883, V q_5889, V _a5886, V _a5887, V _a5888, V[] _rest5884) => {
return GetI(q_5889, 0);
}, 1, "", true)), InvokeC(Q_5873, "map", ref _mc5882[706], Fn((V _arrowThis5898, int _argc5891, V q_5897, V _a5894, V _a5895, V _a5896, V[] _rest5892) => {
return GetI(q_5897, 1);
}, 1, "", true)));
return default;
}, 1, "", true);
Call(set_5750, V.Undef, GetC(B_5746, "wisp", ref _ic5770[838]), ((V)("d")), (Call(wl_5760, V.Undef, Arr(Arr(((V)(33D)), ((V)(40D))), Arr(((V)(38D)), ((V)(36D))), Arr(((V)(44D)), ((V)(34.5))), Arr(((V)(50D)), ((V)(35.5))), Arr(((V)(56D)), ((V)(37.5))), Arr(((V)(61D)), ((V)(37D))), Arr(((V)(66D)), ((V)(34D))))) is var _t5899 && Truthy(_t5899) ? _t5899 : ((V)("M0 0"))));
Call(set_5750, V.Undef, GetC(B_5746, "wisp2", ref _ic5770[839]), ((V)("d")), (Call(wl_5760, V.Undef, Arr(Arr(((V)(28D)), ((V)(70D))), Arr(((V)(33D)), ((V)(73D))), Arr(((V)(38D)), ((V)(74.5))), Arr(((V)(43D)), ((V)(73D))), Arr(((V)(47D)), ((V)(71D))))) is var _t5900 && Truthy(_t5900) ? _t5900 : ((V)("M0 0"))));
kd_5761 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)(24D)), ((V)(20D)), ((V)(0D))), Arr(((V)(78D)), ((V)(16D)), ((V)(1.7))), Arr(((V)(88D)), ((V)(36D)), ((V)(3.1)))), "forEach", ref _mc5769[707], Fn((V _arrowThis5914, int _argc5901, V _a5903, V _a5904, V _a5905, V _a5906, V[] _rest5902) => {
IC[] _ic5918 = _ic;
double a_5915 = 0;
double s_5916 = 0;
Tup p_5917 = default;
V x_5909 = default;
V y_5911 = default;
V ph_5913 = default;
{ V _t5907 = ListOf(_a5903);
{ V _t5908 = GetIdx(_t5907, 0D);
x_5909 = _t5908; }
{ V _t5910 = GetIdx(_t5907, 1D);
y_5911 = _t5910; }
{ V _t5912 = GetIdx(_t5907, 2D);
ph_5913 = _t5912; }
}
a_5915 = Max(0D, FdLibm.Sin(ToNum(Add(((V)((ToNum(ts_5755) * 2.1))), ph_5913))));
s_5916 = ((1.2 + (1.4 * a_5915)) * ToNum(GetC(D_5747, "kS", ref _ic5918[840])));
p_5917 = CallT(P3_5748, V.Undef, x_5909, y_5911, ((V)(0D)));
if ((a_5915 > 0.05)) {
kd_5761.S("M").N(H103(ToNum(p_5917.Get(0)))).S(" ").N(H103((ToNum(p_5917.Get(1)) - s_5916))).S("L").N(H103(ToNum(Add(p_5917.Get(0), ((V)((s_5916 * 0.3))))))).S(" ").N(H103((ToNum(p_5917.Get(1)) - (s_5916 * 0.3)))).S("L").N(H103(ToNum(Add(p_5917.Get(0), ((V)(s_5916)))))).S(" ").N(H103(ToNum(p_5917.Get(1)))).S("L").N(H103(ToNum(Add(p_5917.Get(0), ((V)((s_5916 * 0.3))))))).S(" ").N(H103(ToNum(Add(p_5917.Get(1), ((V)((s_5916 * 0.3))))))).S("L").N(H103(ToNum(p_5917.Get(0)))).S(" ").N(H103(ToNum(Add(p_5917.Get(1), ((V)(s_5916)))))).S("L").N(H103((ToNum(p_5917.Get(0)) - (s_5916 * 0.3)))).S(" ").N(H103(ToNum(Add(p_5917.Get(1), ((V)((s_5916 * 0.3))))))).S("L").N(H103((ToNum(p_5917.Get(0)) - s_5916))).S(" ").N(H103(ToNum(p_5917.Get(1)))).S("L").N(H103((ToNum(p_5917.Get(0)) - (s_5916 * 0.3)))).S(" ").N(H103((ToNum(p_5917.Get(1)) - (s_5916 * 0.3)))).S("Z");
}
return default;
}, 1, "", true));
Call(set_5750, V.Undef, GetC(B_5746, "spk", ref _ic5770[841]), ((V)("d")), (((V)(kd_5761.Str)) is var _t5919 && Truthy(_t5919) ? _t5919 : ((V)("M0 0"))));
return default;
}, 2, "draw", false)).V, ref _ic52[842]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
