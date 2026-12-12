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
        static double H3105(double t_77) { t_77 = H408(t_77, 0D, 1D); return ((t_77 * t_77) * (3D - (2D * t_77))); }
        // zz (snack-3d.js:351), called directly
        static double H3145(double y_3103) { return H3105(((88D - y_3103) / 26D)); }
        // ang (snack-3d.js:494), called directly
        static double H4374(double f_4363) { return FdLibm.Atan2(FdLibm.Sin(f_4363), FdLibm.Cos(f_4363)); }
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
MC[] _mc2973 = _mc;
IC[] _ic2971 = _ic;
V c0_2964 = default;
V c1_2965 = default;
double dx_2966 = 0;
double x1_2967 = 0;
double z1_2968 = 0;
double u_2969 = 0;
double w_2970 = 0;
c0_2964 = cyh_2950;
c1_2965 = syh_2951;
if (Truthy(GetC(D_2942, "yawH", ref _ic2971[488]))) {
V cs_2972 = default;
cs_2972 = InvokeC(D_2942, "yawH", ref _mc2973[352], y_2961);
c0_2964 = GetI(cs_2972, 0);
c1_2965 = GetI(cs_2972, 1);
}
dx_2966 = (ToNum(x_2960) - ToNum(HX_2949));
x1_2967 = ((dx_2966 * ToNum(c0_2964)) + (ToNum(z_2962) * ToNum(c1_2965)));
z1_2968 = (((-dx_2966) * ToNum(c1_2965)) + (ToNum(z_2962) * ToNum(c0_2964)));
u_2969 = (ToNum(y_2961) - ToNum(yc_2944));
w_2970 = (z1_2968 - ToNum(zc_2945));
return new Tup(Add(HX_2949, ((V)(x1_2967))), Add(Add(yc_2944, ((V)((u_2969 * ca_2947)))), ((V)((w_2970 * sa_2948)))), ((V)(((ToNum(zc_2945) - (u_2969 * sa_2948)) + (w_2970 * ca_2947)))));
return default;
}, 3, "", true);
return Lit(ref _sh[86], _ln[86], Fn((V _arrowThis2983, int _argc2974, V x_2980, V y_2981, V z_2982, V _a2979, V[] _rest2975) => {
MC[] _mc2985 = _mc;
Tup r_2984 = default;
r_2984 = CallT(R_2952, V.Undef, x_2980, y_2981, z_2982);
return InvokeC(D_2942, "headT", ref _mc2985[353], r_2984.Get(0), r_2984.Get(1));
return default;
}, 3, "P", true), Fn((V _arrowThis2995, int _argc2986, V x_2992, V y_2993, V z_2994, V _a2991, V[] _rest2987) => {
return CallT(R_2952, V.Undef, x_2992, y_2993, z_2994).Get(2);
}, 3, "Z", true), Fn((V _arrowThis3008, int _argc2996, V x_3002, V y_3003, V z_3004, V nx_3005, V[] _rest2997) => {
V ny_3006 = default;
V nz_3007 = default;
ny_3006 = (_argc2996 > 4 ? _rest2997[0] : V.Undef);
nz_3007 = (_argc2996 > 5 ? _rest2997[1] : V.Undef);
return ((V)((ToNum(CallT(R_2952, V.Undef, Add(x_3002, nx_3005), Add(y_3003, ny_3006), Add(z_3004, nz_3007)).Get(2)) - ToNum(CallT(R_2952, V.Undef, x_3002, y_3003, z_3004).Get(2)))));
}, 6, "F", true));
return default;
}, 4, "", true);
SetC(GetC(SN_45, "h", ref _ic52[489]), "tiltW", tiltW_51, ref _ic52[490]);
SetC(MODELS_44, "frankie", NewObj(2).Put("setup", Fn((V _self3009, int _argc3010, V S_3016, V _a3013, V _a3014, V _a3015, V[] _rest3011) => {
MC[] _mc3072 = _mc;
IC[] _ic3096 = _ic;
V sk_3017 = default;
double T_3018 = 0;
double b_3019 = 0;
V rr_3020 = default;
V O_3021 = default;
V OF_3022 = default;
V rings_3023 = default;
V ringsF_3024 = default;
V zF_3025 = default;
V sau_3026 = default;
V bi_3027 = default;
V zz_3028 = default;
V SG_3029 = default;
V topY_3030 = default;
V OFi_3031 = default;
V back_3032 = default;
V inB_3033 = default;
V sg_3034 = default;
V sp_3035 = default;
V sh_3036 = default;
V kc_3037 = default;
V ms_3038 = default;
V lip_3039 = default;
V shn_3040 = default;
if (_self3009.IsNullish) _self3009 = GlobalV;
{ V _t3041 = S_3016;
if (_t3041.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3041));
{ V _t3042 = Get(_t3041, "sk");
sk_3017 = _t3042; } }
T_3018 = 11D;
b_3019 = 9.5;
rr_3020 = Fn((V _arrowThis3051, int _argc3043, V y0_3049, V n_3050, V _a3047, V _a3048, V[] _rest3044) => {
MC[] _mc3060 = _mc;
V Q_3052 = default;
Q_3052 = Arr();
{
double k_3053 = 0;
k_3053 = 0D;
while (true) {
if (!((k_3053 < 72D))) break;
double f_3055 = 0;
double c_3056 = 0;
double s_3057 = 0;
double ax_3058 = 0;
double ay_3059 = 0;
f_3055 = ((k_3053 / 72D) * TAU_9);
c_3056 = FdLibm.Cos(f_3055);
s_3057 = FdLibm.Sin(f_3055);
ax_3058 = 42D;
ay_3059 = ((88D - ToNum(y0_3049)) / 2D);
PushC(Q_3052, ref _mc3060[354], Arr(((V)((50D + ((ax_3058 * Sign(c_3056)) * Pow(System.Math.Abs(c_3056), (2D / ToNum(n_3050))))))), ((V)(((ToNum(Add(((V)(88D)), y0_3049)) / 2D) + ((ay_3059 * Sign(s_3057)) * Pow(System.Math.Abs(s_3057), (2D / ToNum(n_3050)))))))));
k_3053++;
}
}
return Q_3052;
return default;
}, 2, "", true);
O_3021 = Call(rr_3020, V.Undef, ((V)(53D)), ((V)(2.8)));
OF_3022 = Call(rr_3020, V.Undef, ((V)(43D)), ((V)(2.8)));
rings_3023 = Call(pillowRings_42, V.Undef, O_3021, ((V)(T_3018)), ((V)(b_3019)), ((V)(5D)));
ringsF_3024 = Call(pillowRings_42, V.Undef, OF_3022, ((V)(T_3018)), ((V)(b_3019)), ((V)(5D)));
zF_3025 = Call(pillowZ_43, V.Undef, O_3021, ((V)(T_3018)), ((V)(b_3019)));
sau_3026 = GetI(InvokeC(S_3016, "hide", ref _mc3072[357], Fn((V _arrowThis3068, int _argc3061, V q_3067, V _a3064, V _a3065, V _a3066, V[] _rest3062) => {
MC[] _mc3070 = _mc;
IC[] _ic3069 = _ic;
return (GetC(q_3067, "inBody", ref _ic3069[491]) is var _t3071 && !Truthy(_t3071) ? _t3071 : InvokeC(NewRegExp(RX7, "^M14 41", ""), "test", ref _mc3070[356], InvokeC(S_3016, "d", ref _mc3070[355], q_3067)));
}, 1, "", true)), 0);
bi_3027 = GetI(InvokeC(S_3016, "hide", ref _mc3072[360], Fn((V _arrowThis3080, int _argc3073, V q_3079, V _a3076, V _a3077, V _a3078, V[] _rest3074) => {
MC[] _mc3082 = _mc;
IC[] _ic3081 = _ic;
return (GetC(q_3079, "inBody", ref _ic3081[492]) is var _t3083 && !Truthy(_t3083) ? _t3083 : InvokeC(NewRegExp(RX8, "^M13 43", ""), "test", ref _mc3082[359], InvokeC(S_3016, "d", ref _mc3082[358], q_3079)));
}, 1, "", true)), 0);
InvokeC(S_3016, "hide", ref _mc3072[364], Fn((V _arrowThis3091, int _argc3084, V q_3090, V _a3087, V _a3088, V _a3089, V[] _rest3085) => {
MC[] _mc3093 = _mc;
IC[] _ic3092 = _ic;
return (GetC(q_3090, "inBody", ref _ic3092[493]) is var _t3095 && !Truthy(_t3095) ? _t3095 : (InvokeC(NewRegExp(RX9, "^M9 50 Q9 31|^M14 43\\.6|^M16 46 L20|^M16 56", ""), "test", ref _mc3093[362], InvokeC(S_3016, "d", ref _mc3093[361], q_3090)) is var _t3094 && Truthy(_t3094) ? _t3094 : (SEqS(InvokeC(S_3016, "s", ref _mc3093[363], q_3090), "#e8402e") ? V.True : V.False)));
}, 1, "", true));
InvokeC(GetC(sk_3017, "e", ref _ic3096[494]), "setAttribute", ref _mc3072[366], ((V)("fill")), InvokeC(S_3016, "lgrad", ref _mc3072[365], ((V)("fkb")), Arr(Arr(((V)(0D)), ((V)("#c9782f"))), Arr(((V)(0.16)), ((V)("#d98f42"))), Arr(((V)(0.42)), ((V)("#eeb265"))), Arr(((V)(0.78)), ((V)("#f6cf92"))), Arr(((V)(1D)), ((V)("#eebd7c")))), Lit(ref _sh[87], _ln[87], ((V)(0D)), ((V)(1D)))));
zz_3028 = Fn((V _arrowThis3104, int _argc3097, V y_3103, V _a3100, V _a3101, V _a3102, V[] _rest3098) => {
return ((V)(H3105(((88D - ToNum(y_3103)) / 26D))));
}, 1, "", true);
SG_3029 = InvokeC(S_3016, "g", ref _mc3072[367], GetC(S_3016, "par", ref _ic3096[495]), GetC(sk_3017, "e", ref _ic3096[496]));
InvokeC(SG_3029, "appendChild", ref _mc3072[368], GetC(sk_3017, "e", ref _ic3096[497]));
topY_3030 = Fn((V _arrowThis3113, int _argc3106, V x_3112, V _a3109, V _a3110, V _a3111, V[] _rest3107) => {
V m_3114 = default;
m_3114 = ((V)(1000000000D));
{
double i_3115 = 0;
i_3115 = 0D;
while (true) {
if (!(Lt(((V)(i_3115)), GetLen(O_3021)))) break;
V a_3117 = default;
V c_3118 = default;
a_3117 = GetIdx(O_3021, i_3115);
c_3118 = GetIdx(O_3021, ((i_3115 + 1D) % ToNum(GetLen(O_3021))));
if (((((ToNum(GetI(a_3117, 0)) - ToNum(x_3112)) * (ToNum(GetI(c_3118, 0)) - ToNum(x_3112))) <= 0D) && !SEq(GetI(a_3117, 0), GetI(c_3118, 0)))) {
V y_3119 = default;
y_3119 = Add(GetI(a_3117, 1), ((V)((((ToNum(GetI(c_3118, 1)) - ToNum(GetI(a_3117, 1))) * (ToNum(x_3112) - ToNum(GetI(a_3117, 0)))) / (ToNum(GetI(c_3118, 0)) - ToNum(GetI(a_3117, 0)))))));
if (Lt(y_3119, m_3114)) {
m_3114 = y_3119;
}
}
i_3115++;
}
}
return m_3114;
return default;
}, 1, "", true);
OFi_3031 = InvokeC(Call(offset_41, V.Undef, OF_3022, ((V)(1.5))), "map", ref _mc3072[369], FnTup((V _arrowThis3127, int _argc3120, V p_3126, V _a3123, V _a3124, V _a3125, V[] _rest3121) => {
return new Tup(GetI(p_3126, 0), ((V)(Min(ToNum(GetI(p_3126, 1)), 62D))));
}, 1, "", true));
back_3032 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[89], _ln[89], InvokeC(S_3016, "lgrad", ref _mc3072[370], ((V)("fkf")), Arr(Arr(((V)(0D)), ((V)("#bf6c28"))), Arr(((V)(0.3)), ((V)("#d48a3e"))), Arr(((V)(1D)), ((V)("#e9ae63")))), Lit(ref _sh[88], _ln[88], ((V)(0D)), ((V)(1D))))), SG_3029, GetC(sk_3017, "e", ref _ic3096[498]));
inB_3033 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[91], _ln[91], InvokeC(S_3016, "rgrad", ref _mc3072[371], ((V)("fki")), Arr(Arr(((V)(0D)), ((V)("#fff8ea"))), Arr(((V)(0.6)), ((V)("#ffeccb"))), Arr(((V)(1D)), ((V)("#f2d29c")))), Lit(ref _sh[90], _ln[90], ((V)("70%"))))), SG_3029, GetC(sk_3017, "e", ref _ic3096[499]));
sg_3034 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, SG_3029, GetC(sk_3017, "e", ref _ic3096[500]));
sp_3035 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[93], _ln[93], InvokeC(S_3016, "lgrad", ref _mc3072[372], ((V)("fks")), Arr(Arr(((V)(0D)), ((V)("#f08660"))), Arr(((V)(0.38)), ((V)("#d85434"))), Arr(((V)(0.78)), ((V)("#b23d26"))), Arr(((V)(1D)), ((V)("#8c2c1c")))), Lit(ref _sh[92], _ln[92], ((V)(0D)), ((V)(1D))))), sg_3034);
sh_3036 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[94], _ln[94], ((V)("none")), ((V)("#ffd8c6")), ((V)(1.3)), ((V)("round")), ((V)(0.75))), sg_3034);
kc_3037 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[95], _ln[95], ((V)("none")), ((V)("#e8402e")), ((V)(2.1)), ((V)("round")), ((V)("round"))), sg_3034);
ms_3038 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[96], _ln[96], ((V)("none")), ((V)("#ffd43b")), ((V)(1.8)), ((V)("round")), ((V)("round"))), sg_3034);
lip_3039 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[97], _ln[97], ((V)("none")), ((V)("#fff3dc")), ((V)(1.7)), ((V)(0.85)), ((V)("round"))), SG_3029);
shn_3040 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[98], _ln[98], ((V)("none")), ((V)("#fff4dc")), ((V)(4D)), ((V)(0.2)), ((V)("round"))), SG_3029);
return Lit(ref _sh[99], _ln[99], O_3021, OF_3022, OFi_3031, topY_3030, ((V)(T_3018)), ((V)(b_3019)), rings_3023, ringsF_3024, zF_3025, zz_3028, SG_3029, back_3032, inB_3033, sg_3034, sp_3035, sh_3036, kc_3037, ms_3038, lip_3039, shn_3040, ((V)(4D)), ((V)(0.45)), ((V)(70D)), ((V)(1D)), ((V)(41D)), ((V)(50D)), ((V)(87D)), Fn((V _arrowThis3135, int _argc3128, V y_3134, V _a3131, V _a3132, V _a3133, V[] _rest3129) => {
return Call(halfW_39, V.Undef, O_3021, y_3134);
}, 1, "rT", true), Fn((V _arrowThis3144, int _argc3136, V x_3142, V y_3143, V _a3140, V _a3141, V[] _rest3137) => {
return Add(((V)((4D * H3145(ToNum(y_3143))))), Call(zF_3025, V.Undef, x_3142, y_3143));
}, 2, "zAt", true), Fn((V _arrowThis3154, int _argc3146, V dx_3152, V dy_3153, V _a3150, V _a3151, V[] _rest3147) => {
IC[] _ic3155 = _ic;
return Add(Add(((V)((4D * H3145(ToNum(Add(GetC(S_3016, "HY", ref _ic3155[501]), dy_3153)))))), Call(zF_3025, V.Undef, Add(GetC(S_3016, "HX", ref _ic3155[502]), dx_3152), Add(GetC(S_3016, "HY", ref _ic3155[503]), dy_3153))), ((V)(0.3)));
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self3156, int _argc3157, V B_3163, V D_3164, V _a3161, V _a3162, V[] _rest3158) => {
MC[] _mc3185 = _mc;
IC[] _ic3186 = _ic;
V set_3165 = default;
double slip_3166 = 0;
V hug_3167 = default;
V z0_3168 = default;
V zc_3169 = default;
V W_3170 = default;
V P_3171 = default;
V zz_3172 = default;
V fr_3173 = default;
double s_3174 = 0;
V half_3175 = default;
double r_3176 = 0;
double yS_3177 = 0;
V sph_3178 = default;
V line_3179 = default;
V lp_3180 = default;
V sn_3181 = default;
V L_3182 = default;
if (_self3156.IsNullish) _self3156 = GlobalV;
{ V _t3183 = D_3164;
if (_t3183.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3183));
{ V _t3184 = Get(_t3183, "set");
set_3165 = _t3184; } }
slip_3166 = (ToNum(Call(clamp_12, V.Undef, InvokeC(D_3164, "bv", ref _mc3185[374], ((V)("slip"))), ((V)((-1.3))), ((V)(1.3)))) * 15D);
hug_3167 = Call(clamp_12, V.Undef, InvokeC(D_3164, "bv", ref _mc3185[376], ((V)("hug"))), ((V)((-1D))), ((V)(1.5)));
z0_3168 = Add(GetC(B_3163, "z0", ref _ic3186[504]), ((V)((ToNum(hug_3167) * 3D))));
zc_3169 = Add(z0_3168, GetC(B_3163, "T", ref _ic3186[505]));
W_3170 = Call(tiltW_51, V.Undef, D_3164, GetC(B_3163, "AL", ref _ic3186[506]), GetC(B_3163, "YC", ref _ic3186[507]), zc_3169);
P_3171 = GetC(W_3170, "P", ref _ic3186[508]);
zz_3172 = Fn((V _arrowThis3194, int _argc3187, V y_3193, V _a3190, V _a3191, V _a3192, V[] _rest3188) => {
MC[] _mc3195 = _mc;
return ((V)((ToNum(z0_3168) * ToNum(InvokeC(B_3163, "zz", ref _mc3195[377], y_3193)))));
}, 1, "", true);
fr_3173 = (GeN(GetC(D_3164, "front", ref _ic3186[509]), 0D) ? V.True : V.False);
s_3174 = (Truthy(fr_3173) ? 1D : (-1D));
half_3175 = Fn((V _arrowThis3204, int _argc3196, V sg_3202, V RG_3203, V _a3200, V _a3201, V[] _rest3197) => {
MC[] _mc3226 = _mc;
V o_3205 = default;
o_3205 = Arr();
InvokeC(RG_3203, "forEach", ref _mc3226[380], Fn((V _arrowThis3213, int _argc3206, V R_3212, V _a3209, V _a3210, V _a3211, V[] _rest3207) => {
MC[] _mc3225 = _mc;
IC[] _ic3224 = _ic;
return InvokeC(GetC(R_3212, "Q", ref _ic3224[511]), "forEach", ref _mc3225[379], Fn((V _arrowThis3221, int _argc3214, V p_3220, V _a3217, V _a3218, V _a3219, V[] _rest3215) => {
MC[] _mc3223 = _mc;
IC[] _ic3222 = _ic;
return PushC(o_3205, ref _mc3223[378], Call(P_3171, V.Undef, GetI(p_3220, 0), GetI(p_3220, 1), ((V)((ToNum(sg_3202) * ToNum(Add(Call(zz_3172, V.Undef, GetI(p_3220, 1)), GetC(R_3212, "z", ref _ic3222[510]))))))));
}, 1, "", true));
}, 1, "", true));
return InvokeC(D_3164, "hull", ref _mc3226[381], o_3205);
return default;
}, 2, "", true);
SetC(B_3163, "d", Call(half_3175, V.Undef, ((V)(1D)), (Truthy(fr_3173) ? GetC(B_3163, "rings", ref _ic3186[512]) : GetC(B_3163, "ringsF", ref _ic3186[513]))), ref _ic3186[514]);
Call(set_3165, V.Undef, GetC(B_3163, "back", ref _ic3186[515]), ((V)("d")), Call(half_3175, V.Undef, ((V)((-1D))), (Truthy(fr_3173) ? GetC(B_3163, "ringsF", ref _ic3186[516]) : GetC(B_3163, "rings", ref _ic3186[517]))));
Call(set_3165, V.Undef, GetC(B_3163, "inB", ref _ic3186[518]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(B_3163, "OFi", ref _ic3186[519]), "map", ref _mc3185[382], Fn((V _arrowThis3234, int _argc3227, V p_3233, V _a3230, V _a3231, V _a3232, V[] _rest3228) => {
return Call(P_3171, V.Undef, GetI(p_3233, 0), GetI(p_3233, 1), ((V)(((-s_3174) * (ToNum(Call(zz_3172, V.Undef, GetI(p_3233, 1))) - 0.2)))));
}, 1, "", true))));
r_3176 = (8.4 - (Max(0D, (-ToNum(hug_3167))) * 0.8));
yS_3177 = (52.5 - (Max(0D, (-ToNum(hug_3167))) * 1.5));
sph_3178 = Fn((V _arrowThis3242, int _argc3235, V c_3241, V _a3238, V _a3239, V _a3240, V[] _rest3236) => {
MC[] _mc3251 = _mc;
V o_3243 = default;
o_3243 = Arr();
{
double i_3244 = 0;
i_3244 = 0D;
while (true) {
if (!((i_3244 <= 6D))) break;
double th_3246 = 0;
double cr_3247 = 0;
th_3246 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_3244) / 6D));
cr_3247 = FdLibm.Cos(th_3246);
{
double k_3248 = 0;
k_3248 = 0D;
while (true) {
if (!((k_3248 < 12D))) break;
double f_3250 = 0;
f_3250 = ((k_3248 / 12D) * TAU_9);
PushC(o_3243, ref _mc3251[383], Call(P_3171, V.Undef, Add(GetI(c_3241, 0), ((V)(((r_3176 * cr_3247) * FdLibm.Sin(f_3250))))), Add(GetI(c_3241, 1), ((V)((r_3176 * FdLibm.Sin(th_3246))))), Add(GetI(c_3241, 2), ((V)(((r_3176 * cr_3247) * FdLibm.Cos(f_3250)))))));
k_3248++;
}
}
i_3244++;
}
}
return o_3243;
return default;
}, 1, "", true);
Call(set_3165, V.Undef, GetC(B_3163, "sp", ref _ic3186[520]), ((V)("d")), InvokeC(D_3164, "hull", ref _mc3185[385], InvokeC(Call(sph_3178, V.Undef, Arr(((V)((12D + slip_3166))), ((V)(yS_3177)), ((V)(0D)))), "concat", ref _mc3185[384], Call(sph_3178, V.Undef, Arr(((V)((88D + slip_3166))), ((V)(yS_3177)), ((V)(0D)))))));
line_3179 = Fn((V _arrowThis3262, int _argc3252, V fn_3258, V x0_3259, V x1_3260, V st_3261, V[] _rest3253) => {
MC[] _mc3270 = _mc;
V Q_3263 = default;
V ok_3264 = default;
Q_3263 = Arr();
ok_3264 = Arr();
{
V x_3265 = default;
x_3265 = x0_3259;
while (true) {
if (!(Le(x_3265, x1_3260))) break;
V ph_3267 = default;
double ny_3268 = 0;
double nz_3269 = 0;
ph_3267 = Call(fn_3258, V.Undef, x_3265);
ny_3268 = (-FdLibm.Cos(ToNum(ph_3267)));
nz_3269 = FdLibm.Sin(ToNum(ph_3267));
PushC(Q_3263, ref _mc3270[386], Call(P_3171, V.Undef, Add(x_3265, ((V)(slip_3166))), ((V)((yS_3177 + ((r_3176 * ny_3268) * 1.03)))), ((V)(((r_3176 * nz_3269) * 1.03)))));
PushC(ok_3264, ref _mc3270[387], (GtN(Invoke(W_3170, "F", Add(x_3265, ((V)(slip_3166))), ((V)((yS_3177 + (r_3176 * ny_3268)))), ((V)((r_3176 * nz_3269))), ((V)(((ny_3268 * 0D) + 0D))), ((V)(ny_3268)), ((V)(nz_3269))), 0.02) ? V.True : V.False));
x_3265 = Add(x_3265, st_3261);
}
}
return Call(runs_21, V.Undef, Q_3263, ok_3264);
return default;
}, 4, "", true);
Call(set_3165, V.Undef, GetC(B_3163, "kc", ref _ic3186[521]), ((V)("d")), (Call(line_3179, V.Undef, Fn((V _arrowThis3278, int _argc3271, V x_3277, V _a3274, V _a3275, V _a3276, V[] _rest3272) => {
return ((V)((0.32 + (0.24 * FdLibm.Sin(((ToNum(x_3277) - 15D) * 0.9))))));
}, 1, "", true), ((V)(15D)), ((V)(85D)), ((V)(0.9))) is var _t3279 && Truthy(_t3279) ? _t3279 : ((V)("M0 0"))));
Call(set_3165, V.Undef, GetC(B_3163, "ms", ref _ic3186[522]), ((V)("d")), (Call(line_3179, V.Undef, Fn((V _arrowThis3287, int _argc3280, V x_3286, V _a3283, V _a3284, V _a3285, V[] _rest3281) => {
double u_3288 = 0;
double tri_3289 = 0;
u_3288 = ((ToNum(x_3286) - 16D) / 4D);
tri_3289 = ((System.Math.Abs(((((u_3288 % 2D) + 2D) % 2D) - 1D)) * 2D) - 1D);
return ((V)(((-0.2) + (0.3 * tri_3289))));
return default;
}, 1, "", true), ((V)(16D)), ((V)(84D)), ((V)(1D))) is var _t3290 && Truthy(_t3290) ? _t3290 : ((V)("M0 0"))));
Call(set_3165, V.Undef, GetC(B_3163, "sh", ref _ic3186[523]), ((V)("d")), (Call(line_3179, V.Undef, Fn((V _arrowThis3297, int _argc3291, V _a3293, V _a3294, V _a3295, V _a3296, V[] _rest3292) => {
return ((V)(0.95));
}, 0, "", true), ((V)(18D)), ((V)(82D)), ((V)(4D))) is var _t3298 && Truthy(_t3298) ? _t3298 : ((V)("M0 0"))));
lp_3180 = Arr();
sn_3181 = Arr();
{
double x_3299 = 0;
x_3299 = 12D;
while (true) {
if (!((x_3299 <= 88D))) break;
V ty_3301 = default;
ty_3301 = InvokeC(B_3163, "topY", ref _mc3185[388], ((V)(x_3299)));
if (GtN(ty_3301, 72D)) {
goto _cont3300;
}
PushC(lp_3180, ref _mc3185[389], Call(P_3171, V.Undef, ((V)(x_3299)), Add(ty_3301, ((V)(0.5))), ((V)((s_3174 * ToNum(Add(Call(zz_3172, V.Undef, Add(ty_3301, ((V)(0.5)))), ((V)(0.7)))))))));
if (((x_3299 >= 24D) && (x_3299 <= 76D))) {
PushC(sn_3181, ref _mc3185[390], Call(P_3171, V.Undef, ((V)(x_3299)), Add(ty_3301, ((V)(5.2))), ((V)((s_3174 * ToNum(Add(Call(zz_3172, V.Undef, Add(ty_3301, ((V)(5.2)))), ((V)((ToNum(GetC(B_3163, "T", ref _ic3186[524])) * 0.9))))))))));
}
_cont3300: ;
x_3299 = (x_3299 + 2D);
}
}
Call(set_3165, V.Undef, GetC(B_3163, "lip", ref _ic3186[525]), ((V)("d")), Call(runs_21, V.Undef, lp_3180, InvokeC(lp_3180, "map", ref _mc3185[391], Fn((V _arrowThis3308, int _argc3302, V _a3304, V _a3305, V _a3306, V _a3307, V[] _rest3303) => {
return (true ? V.True : V.False);
}, 0, "", true))));
Call(set_3165, V.Undef, GetC(B_3163, "shn", ref _ic3186[526]), ((V)("d")), Call(runs_21, V.Undef, sn_3181, InvokeC(sn_3181, "map", ref _mc3185[392], Fn((V _arrowThis3315, int _argc3309, V _a3311, V _a3312, V _a3313, V _a3314, V[] _rest3310) => {
return (true ? V.True : V.False);
}, 0, "", true))));
L_3182 = InvokeC(Arr(Lit(ref _sh[100], _ln[100], ((V)("b")), GetC(B_3163, "back", ref _ic3186[529]), InvokeC(W_3170, "Z", ref _mc3185[393], ((V)(50D)), ((V)(68D)), ((V)(((-ToNum(z0_3168)) - 6D))))), Lit(ref _sh[101], _ln[101], ((V)("i")), GetC(B_3163, "inB", ref _ic3186[530]), Add(InvokeC(W_3170, "Z", ref _mc3185[394], ((V)(50D)), ((V)(68D)), ((V)(((-s_3174) * ToNum(z0_3168))))), ((V)((s_3174 * 0.01))))), Lit(ref _sh[102], _ln[102], ((V)("s")), GetC(B_3163, "sg", ref _ic3186[531]), InvokeC(W_3170, "Z", ref _mc3185[395], ((V)((50D + slip_3166))), ((V)(yS_3177)), ((V)(0D)))), Lit(ref _sh[103], _ln[103], ((V)("f")), GetC(GetC(GetC(B_3163, "S", ref _ic3186[532]), "sk", ref _ic3186[533]), "e", ref _ic3186[534]), InvokeC(W_3170, "Z", ref _mc3185[396], ((V)(50D)), ((V)(68D)), Add(z0_3168, ((V)(6D))))), Lit(ref _sh[104], _ln[104], ((V)("l")), GetC(B_3163, "lip", ref _ic3186[535]), Add(InvokeC(W_3170, "Z", ref _mc3185[397], ((V)(50D)), ((V)(68D)), ((V)((s_3174 * ToNum(Add(z0_3168, ((V)(6D)))))))), ((V)(0.01)))), Lit(ref _sh[105], _ln[105], ((V)("h")), GetC(B_3163, "shn", ref _ic3186[536]), Add(InvokeC(W_3170, "Z", ref _mc3185[398], ((V)(50D)), ((V)(68D)), ((V)((s_3174 * ToNum(Add(z0_3168, ((V)(6D)))))))), ((V)(0.02))))), "sort", ref _mc3185[399], Fn((V _arrowThis3324, int _argc3316, V a_3322, V b_3323, V _a3320, V _a3321, V[] _rest3317) => {
IC[] _ic3325 = _ic;
return ((V)((ToNum(GetC(a_3322, "z", ref _ic3325[527])) - ToNum(GetC(b_3323, "z", ref _ic3325[528])))));
}, 2, "", true));
InvokeC(SN_45, "order", ref _mc3185[400], GetC(B_3163, "SG", ref _ic3186[537]), L_3182);
return default;
}, 2, "draw", false)).V, ref _ic52[538]);
SetC(MODELS_44, "peppi", NewObj(2).Put("setup", Fn((V _self3326, int _argc3327, V S_3333, V _a3330, V _a3331, V _a3332, V[] _rest3328) => {
MC[] _mc3352 = _mc;
IC[] _ic3375 = _ic;
V sk_3334 = default;
V O_3335 = default;
double T_3336 = 0;
double b_3337 = 0;
V rings_3338 = default;
V cheese_3339 = default;
V cr_3340 = default;
V CR_3341 = default;
V face_3342 = default;
V dec_3343 = default;
V DC_3344 = default;
V spots_3345 = default;
V strings_3346 = default;
V crust_3347 = default;
V @char_3348 = default;
V cl_3349 = default;
if (_self3326.IsNullish) _self3326 = GlobalV;
{ V _t3350 = S_3333;
if (_t3350.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3350));
{ V _t3351 = Get(_t3350, "sk");
sk_3334 = _t3351; } }
O_3335 = InvokeC(S_3333, "outline", ref _mc3352[401], sk_3334, ((V)(56D)));
T_3336 = 2.3;
b_3337 = 1.4;
rings_3338 = Call(pillowRings_42, V.Undef, O_3335, ((V)(T_3336)), ((V)(b_3337)), ((V)(2D)));
cheese_3339 = InvokeC(S_3333, "f", ref _mc3352[402], sk_3334);
cr_3340 = GetI(InvokeC(S_3333, "hide", ref _mc3352[405], Fn((V _arrowThis3360, int _argc3353, V q_3359, V _a3356, V _a3357, V _a3358, V[] _rest3354) => {
MC[] _mc3362 = _mc;
IC[] _ic3361 = _ic;
return (GetC(q_3359, "inBody", ref _ic3361[539]) is var _t3363 && !Truthy(_t3363) ? _t3363 : InvokeC(NewRegExp(RX10, "^M6\\.5 75\\.5", ""), "test", ref _mc3362[404], InvokeC(S_3333, "d", ref _mc3362[403], q_3359)));
}, 1, "", true)), 0);
CR_3341 = (Truthy(cr_3340) ? InvokeC(S_3333, "f", ref _mc3352[406], cr_3340) : ((V)("#eaa95c")));
InvokeC(S_3333, "hide", ref _mc3352[409], Fn((V _arrowThis3371, int _argc3364, V q_3370, V _a3367, V _a3368, V _a3369, V[] _rest3365) => {
MC[] _mc3373 = _mc;
IC[] _ic3372 = _ic;
return (GetC(q_3370, "inBody", ref _ic3372[540]) is var _t3374 && !Truthy(_t3374) ? _t3374 : InvokeC(NewRegExp(RX11, "^M18 80\\.5", ""), "test", ref _mc3373[408], InvokeC(S_3333, "d", ref _mc3373[407], q_3370)));
}, 1, "", true));
InvokeC(GetC(sk_3334, "e", ref _ic3375[541]), "setAttribute", ref _mc3352[411], ((V)("fill")), InvokeC(S_3333, "rgrad", ref _mc3352[410], ((V)("pzd")), Arr(Arr(((V)(0D)), ((V)("#ffe9bf"))), Arr(((V)(0.6)), ((V)("#f0c886"))), Arr(((V)(1D)), ((V)("#c99450"))))));
face_3342 = InvokeC(S_3333, "path", ref _mc3352[412], Lit(ref _sh[106], _ln[106], cheese_3339));
dec_3343 = InvokeC(S_3333, "g", ref _mc3352[413]);
DC_3344 = InvokeC(S_3333, "decals", ref _mc3352[415], Fn((V _arrowThis3383, int _argc3376, V q_3382, V _a3379, V _a3380, V _a3381, V[] _rest3377) => {
MC[] _mc3385 = _mc;
IC[] _ic3384 = _ic;
return (GetC(q_3382, "inBody", ref _ic3384[542]) is var _t3386 && !Truthy(_t3386) ? _t3386 : InvokeC(S_3333, "dk", ref _mc3385[414], q_3382, ((V)("tp"))));
}, 1, "", true), dec_3343);
spots_3345 = InvokeC(S_3333, "path", ref _mc3352[416], Lit(ref _sh[107], _ln[107], ((V)("#c98a44")), ((V)(0.4))));
strings_3346 = InvokeC(S_3333, "path", ref _mc3352[417], Lit(ref _sh[108], _ln[108], ((V)("none")), ((V)("#ffd45c")), ((V)(1.6)), ((V)("round")), ((V)(0.95))));
crust_3347 = InvokeC(S_3333, "path", ref _mc3352[418], Lit(ref _sh[109], _ln[109], CR_3341));
@char_3348 = InvokeC(S_3333, "path", ref _mc3352[419], Lit(ref _sh[110], _ln[110], ((V)("#a8642a")), ((V)(0.4))));
cl_3349 = InvokeC(S_3333, "path", ref _mc3352[420], Lit(ref _sh[111], _ln[111], ((V)("none")), ((V)("#ffeccc")), ((V)(1.3)), ((V)("round")), ((V)(0.8))));
return Lit(ref _sh[112], _ln[112], O_3335, ((V)(T_3336)), ((V)(b_3337)), rings_3338, face_3342, dec_3343, DC_3344, spots_3345, strings_3346, crust_3347, @char_3348, cl_3349, ((V)(1D)), ((V)(41D)), ((V)(20D)), ((V)(78D)), Fn((V _arrowThis3394, int _argc3387, V y_3393, V _a3390, V _a3391, V _a3392, V[] _rest3388) => {
return Call(halfW_39, V.Undef, O_3335, y_3393);
}, 1, "rT", true), Fn((V _arrowThis3403, int _argc3395, V x_3401, V y_3402, V _a3399, V _a3400, V[] _rest3396) => {
return ((V)((Truthy(Call(inside_35, V.Undef, O_3335, x_3401, y_3402)) ? T_3336 : 0D)));
}, 2, "zAt", true), Fn((V _arrowThis3410, int _argc3404, V _a3406, V _a3407, V _a3408, V _a3409, V[] _rest3405) => {
return ((V)((T_3336 + 0.25)));
}, 0, "zE", true), cheese_3339, InvokeC(S_3333, "rgrad", ref _mc3352[421], ((V)("pzb")), Arr(Arr(((V)(0D)), ((V)("#fff2d2"))), Arr(((V)(0.6)), ((V)("#f2d39a"))), Arr(((V)(1D)), ((V)("#d6a660"))))));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self3411, int _argc3412, V B_3418, V D_3419, V _a3416, V _a3417, V[] _rest3413) => {
MC[] _mc3438 = _mc;
IC[] _ic3437 = _ic;
V P3_3420 = default;
V set_3421 = default;
V T_3422 = default;
V pull_3423 = default;
double flop_3424 = 0;
V W_3425 = default;
V all_3426 = default;
V fr_3427 = default;
double s_3428 = 0;
V cir_3429 = default;
V C_3430 = default;
V R_3431 = default;
V lp_3432 = default;
JsStrBuf sd_3433 = null;
if (_self3411.IsNullish) _self3411 = GlobalV;
{ V _t3434 = D_3419;
if (_t3434.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3434));
{ V _t3435 = Get(_t3434, "P3");
P3_3420 = _t3435; }
{ V _t3436 = Get(_t3434, "set");
set_3421 = _t3436; } }
T_3422 = GetC(B_3418, "T", ref _ic3437[543]);
pull_3423 = Call(clamp_12, V.Undef, InvokeC(D_3419, "bv", ref _mc3438[423], ((V)("pull"))), ((V)(0D)), ((V)(1.2)));
flop_3424 = (ToNum(Call(clamp_12, V.Undef, InvokeC(D_3419, "bv", ref _mc3438[425], ((V)("flop"))), ((V)((-1D))), ((V)(1D)))) * 10D);
W_3425 = Fn((V _arrowThis3448, int _argc3439, V x_3445, V y_3446, V z_3447, V _a3444, V[] _rest3440) => {
double u_3449 = 0;
u_3449 = H408(((46D - ToNum(y_3446)) / 36D), 0D, 1D);
return Call(P3_3420, V.Undef, x_3445, Add(y_3446, ((V)((((System.Math.Abs(flop_3424) * u_3449) * u_3449) * 0.35)))), Add(z_3447, ((V)(((flop_3424 * u_3449) * u_3449)))));
return default;
}, 3, "", true);
all_3426 = Arr();
InvokeC(GetC(B_3418, "rings", ref _ic3437[547]), "forEach", ref _mc3438[429], Fn((V _arrowThis3457, int _argc3450, V R_3456, V _a3453, V _a3454, V _a3455, V[] _rest3451) => {
MC[] _mc3469 = _mc;
IC[] _ic3468 = _ic;
return InvokeC(GetC(R_3456, "Q", ref _ic3468[546]), "forEach", ref _mc3469[428], Fn((V _arrowThis3465, int _argc3458, V p_3464, V _a3461, V _a3462, V _a3463, V[] _rest3459) => {
MC[] _mc3467 = _mc;
IC[] _ic3466 = _ic;
PushC(all_3426, ref _mc3467[426], Call(W_3425, V.Undef, GetI(p_3464, 0), GetI(p_3464, 1), GetC(R_3456, "z", ref _ic3466[544])));
PushC(all_3426, ref _mc3467[427], Call(W_3425, V.Undef, GetI(p_3464, 0), GetI(p_3464, 1), ((V)((-ToNum(GetC(R_3456, "z", ref _ic3466[545])))))));
return default;
}, 1, "", true));
}, 1, "", true));
SetC(B_3418, "d", InvokeC(D_3419, "hull", ref _mc3438[430], all_3426), ref _ic3437[548]);
fr_3427 = (GeN(GetC(D_3419, "front", ref _ic3437[549]), 0D) ? V.True : V.False);
s_3428 = (Truthy(fr_3427) ? 1D : (-1D));
Call(set_3421, V.Undef, GetC(B_3418, "face", ref _ic3437[550]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(GetIdx(GetC(B_3418, "rings", ref _ic3437[551]), (ToNum(GetLen(GetC(B_3418, "rings", ref _ic3437[552]))) - 1D)), "Q", ref _ic3437[553]), "map", ref _mc3438[431], Fn((V _arrowThis3477, int _argc3470, V p_3476, V _a3473, V _a3474, V _a3475, V[] _rest3471) => {
return Call(W_3425, V.Undef, GetI(p_3476, 0), GetI(p_3476, 1), ((V)((s_3428 * ToNum(T_3422)))));
}, 1, "", true))));
Call(set_3421, V.Undef, GetC(B_3418, "face", ref _ic3437[554]), ((V)("fill")), (Truthy(fr_3427) ? GetC(B_3418, "cheese", ref _ic3437[555]) : GetC(B_3418, "back", ref _ic3437[556])));
InvokeC(GetC(B_3418, "dec", ref _ic3437[557]), "setAttribute", ref _mc3438[432], ((V)("opacity")), ((V)((Truthy(fr_3427) ? 1D : 0D))));
Call(set_3421, V.Undef, GetC(B_3418, "spots", ref _ic3437[558]), ((V)("opacity")), ((V)((Truthy(fr_3427) ? 0D : 0.4))));
cir_3429 = Fn((V _arrowThis3489, int _argc3478, V x_3484, V y_3485, V r_3486, V z_3487, V[] _rest3479) => {
V n_3488 = default;
n_3488 = (_argc3478 > 4 ? _rest3479[0] : V.Undef);
return Call(polyW_18, V.Undef, Array_from(Lit(ref _sh[113], _ln[113], (n_3488 is var _t3490 && Truthy(_t3490) ? _t3490 : ((V)(14D)))), Fn((V _arrowThis3499, int _argc3491, V __3497, V k_3498, V _a3495, V _a3496, V[] _rest3492) => {
return Call(W_3425, V.Undef, Add(x_3484, ((V)((ToNum(r_3486) * FdLibm.Cos(((ToNum(k_3498) / ToNum((n_3488 is var _t3500 && Truthy(_t3500) ? _t3500 : ((V)(14D))))) * TAU_9)))))), Add(y_3485, ((V)((ToNum(r_3486) * FdLibm.Sin(((ToNum(k_3498) / ToNum((n_3488 is var _t3501 && Truthy(_t3501) ? _t3501 : ((V)(14D))))) * TAU_9)))))), z_3487);
}, 2, "", true)));
}, 5, "", true);
if (Truthy(fr_3427)) {
InvokeC(GetC(B_3418, "DC", ref _ic3437[560]), "forEach", ref _mc3438[433], Fn((V _arrowThis3510, int _argc3502, V o_3508, V i_3509, V _a3506, V _a3507, V[] _rest3503) => {
IC[] _ic3511 = _ic;
return Call(set_3421, V.Undef, GetC(o_3508, "e", ref _ic3511[559]), ((V)("d")), Call(decD_26, V.Undef, o_3508, Fn((V _arrowThis3520, int _argc3512, V x_3518, V y_3519, V _a3516, V _a3517, V[] _rest3513) => {
return Call(W_3425, V.Undef, x_3518, y_3519, Add(Add(T_3422, ((V)(0.15))), ((V)((ToNum(i_3509) * 0.004)))));
}, 2, "", true)));
}, 2, "", true));
} else {
Call(set_3421, V.Undef, GetC(B_3418, "spots", ref _ic3437[561]), ((V)("d")), InvokeC(InvokeC(Arr(Arr(((V)(44D)), ((V)(40D)), ((V)(1.4))), Arr(((V)(58D)), ((V)(46D)), ((V)(1.3))), Arr(((V)(50D)), ((V)(58D)), ((V)(1.5))), Arr(((V)(40D)), ((V)(62D)), ((V)(1.1))), Arr(((V)(62D)), ((V)(64D)), ((V)(1.2))), Arr(((V)(30D)), ((V)(66D)), ((V)(1D))), Arr(((V)(70D)), ((V)(60D)), ((V)(1.3)))), "map", ref _mc3438[434], Fn((V _arrowThis3534, int _argc3521, V _a3523, V _a3524, V _a3525, V _a3526, V[] _rest3522) => {
V x_3529 = default;
V y_3531 = default;
V r_3533 = default;
{ V _t3527 = ListOf(_a3523);
{ V _t3528 = GetIdx(_t3527, 0D);
x_3529 = _t3528; }
{ V _t3530 = GetIdx(_t3527, 1D);
y_3531 = _t3530; }
{ V _t3532 = GetIdx(_t3527, 2D);
r_3533 = _t3532; }
}
return Call(cir_3429, V.Undef, x_3529, y_3531, r_3533, ((V)(((-ToNum(T_3422)) - 0.15))), ((V)(8D)));
}, 1, "", true)), "join", ref _mc3438[435], ((V)(""))));
}
C_3430 = Arr();
R_3431 = Arr();
{
double i_3535 = 0;
i_3535 = 0D;
while (true) {
if (!((i_3535 <= 10D))) break;
double t_3537 = 0;
double u_3538 = 0;
double x_3539 = 0;
double y_3540 = 0;
t_3537 = (i_3535 / 10D);
u_3538 = (1D - t_3537);
x_3539 = ((((u_3538 * u_3538) * 7.5) + (((2D * u_3538) * t_3537) * 50D)) + ((t_3537 * t_3537) * 92.5));
y_3540 = (((((u_3538 * u_3538) * 80D) + (((2D * u_3538) * t_3537) * 91.5)) + ((t_3537 * t_3537) * 80D)) + (ToNum(pull_3423) * 6D));
PushC(C_3430, ref _mc3438[436], Arr(((V)(x_3539)), ((V)(y_3540)), ((V)(0D))));
PushC(R_3431, ref _mc3438[437], ((V)((4.6 - (0.9 * Pow((System.Math.Abs((t_3537 - 0.5)) * 2D), 3D))))));
i_3535++;
}
}
Call(set_3421, V.Undef, GetC(B_3418, "crust", ref _ic3437[562]), ((V)("d")), Call(tubeD_47, V.Undef, D_3419, C_3430, R_3431));
lp_3432 = InvokeC(InvokeC(C_3430, "slice", ref _mc3438[438], ((V)(1D)), ((V)((-1D)))), "map", ref _mc3438[439], Fn((V _arrowThis3549, int _argc3541, V c_3547, V i_3548, V _a3545, V _a3546, V[] _rest3542) => {
return Call(P3_3420, V.Undef, GetI(c_3547, 0), ((V)((ToNum(GetI(c_3547, 1)) - (ToNum(GetK(R_3431, Add(i_3548, ((V)(1D))))) * 0.72)))), ((V)(((s_3428 * ToNum(GetK(R_3431, Add(i_3548, ((V)(1D)))))) * 0.55))));
}, 2, "", true));
Call(set_3421, V.Undef, GetC(B_3418, "cl", ref _ic3437[563]), ((V)("d")), Call(runs_21, V.Undef, lp_3432, InvokeC(lp_3432, "map", ref _mc3438[440], Fn((V _arrowThis3556, int _argc3550, V _a3552, V _a3553, V _a3554, V _a3555, V[] _rest3551) => {
return (true ? V.True : V.False);
}, 0, "", true))));
Call(set_3421, V.Undef, GetC(B_3418, "char", ref _ic3437[564]), ((V)("d")), InvokeC(InvokeC(Arr(Arr(((V)(1.6)), ((V)((-0.1))), ((V)(1.1))), Arr(((V)(3.2)), ((V)(0.25)), ((V)(0.8))), Arr(((V)(4.6)), ((V)((-0.2))), ((V)(1.2))), Arr(((V)(6.3)), ((V)(0.15)), ((V)(0.9))), Arr(((V)(7.7)), ((V)((-0.15))), ((V)(1D))), Arr(((V)(8.9)), ((V)(0.3)), ((V)(0.7)))), "map", ref _mc3438[441], Fn((V _arrowThis3570, int _argc3557, V _a3559, V _a3560, V _a3561, V _a3562, V[] _rest3558) => {
IC[] _ic3575 = _ic;
double a_3571 = 0;
double f_3572 = 0;
Tup c_3573 = default;
V rr_3574 = default;
V i_3565 = default;
V dy_3567 = default;
V r_3569 = default;
{ V _t3563 = ListOf(_a3559);
{ V _t3564 = GetIdx(_t3563, 0D);
i_3565 = _t3564; }
{ V _t3566 = GetIdx(_t3563, 1D);
dy_3567 = _t3566; }
{ V _t3568 = GetIdx(_t3563, 2D);
r_3569 = _t3568; }
}
a_3571 = System.Math.Floor(ToNum(i_3565));
f_3572 = (ToNum(i_3565) - a_3571);
c_3573 = new Tup(Add(GetI(GetIdx(C_3430, a_3571), 0), ((V)(((ToNum(GetI(GetIdx(C_3430, (a_3571 + 1D)), 0)) - ToNum(GetI(GetIdx(C_3430, a_3571), 0))) * f_3572)))), Add(GetI(GetIdx(C_3430, a_3571), 1), ((V)(((ToNum(GetI(GetIdx(C_3430, (a_3571 + 1D)), 1)) - ToNum(GetI(GetIdx(C_3430, a_3571), 1))) * f_3572)))));
rr_3574 = GetIdx(R_3431, a_3571);
return Call(ellD_20, V.Undef, Call(P3_3420, V.Undef, c_3573.Get(0), Add(c_3573.Get(1), ((V)((ToNum(dy_3567) * ToNum(rr_3574))))), ((V)(((s_3428 * ToNum(rr_3574)) * 0.82)))), ((V)((ToNum(r_3569) * ToNum(GetC(D_3419, "kS", ref _ic3575[565]))))), ((V)(((ToNum(r_3569) * 0.65) * ToNum(GetC(D_3419, "kS", ref _ic3575[566]))))), ((V)(0D)));
return default;
}, 1, "", true)), "join", ref _mc3438[442], ((V)(""))));
sd_3433 = new JsStrBuf("");
if (GtN(pull_3423, 0.02)) {
InvokeC(Arr(((V)(20D)), ((V)(33D)), ((V)(47D)), ((V)(61D)), ((V)(75D))), "forEach", ref _mc3438[443], Fn((V _arrowThis3584, int _argc3576, V x_3582, V i_3583, V _a3580, V _a3581, V[] _rest3577) => {
IC[] _ic3589 = _ic;
double yb_3585 = 0;
V a_3586 = default;
V b_3587 = default;
V m_3588 = default;
yb_3585 = (74D + ((1D - Pow(((ToNum(x_3582) - 50D) / 42D), 2D)) * 5D));
a_3586 = Call(W_3425, V.Undef, x_3582, ((V)((yb_3585 - 1D))), ((V)((s_3428 * ToNum(Add(T_3422, ((V)(0.3))))))));
b_3587 = Call(P3_3420, V.Undef, Add(x_3582, ((V)((FdLibm.Sin((ToNum(i_3583) * 2.1)) * 1.2)))), ((V)(((yb_3585 + 2D) + (ToNum(pull_3423) * 6D)))), ((V)((s_3428 * 1D))));
m_3588 = Call(P3_3420, V.Undef, Add(x_3582, ((V)(((FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_3419, "ts", ref _ic3589[567])) * 6D))), i_3583))) * 0.8) * ToNum(pull_3423))))), ((V)(((yb_3585 + 1D) + (ToNum(pull_3423) * 3D)))), ((V)((s_3428 * ToNum(Add(T_3422, ((V)(0.5))))))));
sd_3433.S("M").V(Call(pt_15, V.Undef, a_3586)).S("Q").V(Call(pt_15, V.Undef, m_3588)).S(" ").V(Call(pt_15, V.Undef, b_3587));
return default;
}, 2, "", true));
}
Call(set_3421, V.Undef, GetC(B_3418, "strings", ref _ic3437[568]), ((V)("d")), (((V)(sd_3433.Str)) is var _t3590 && Truthy(_t3590) ? _t3590 : ((V)("M0 0"))));
Call(set_3421, V.Undef, GetC(B_3418, "strings", ref _ic3437[569]), ((V)("stroke-width")), ((V)(H103((0.6 + (ToNum(pull_3423) * 1.2))))));
return default;
}, 2, "draw", false)).V, ref _ic52[570]);
SetC(MODELS_44, "sunny", NewObj(2).Put("setup", Fn((V _self3591, int _argc3592, V S_3598, V _a3595, V _a3596, V _a3597, V[] _rest3593) => {
MC[] _mc3614 = _mc;
IC[] _ic3634 = _ic;
V sk_3599 = default;
V O_3600 = default;
V rT_3601 = default;
double YK_3602 = 0;
V crack_3603 = default;
V spk_3604 = default;
V open_3605 = default;
V yolk_3606 = default;
V capE_3607 = default;
V capL_3608 = default;
V SP_3609 = default;
V OS_3610 = default;
V roll_3611 = default;
if (_self3591.IsNullish) _self3591 = GlobalV;
{ V _t3612 = S_3598;
if (_t3612.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3612));
{ V _t3613 = Get(_t3612, "sk");
sk_3599 = _t3613; } }
O_3600 = InvokeC(S_3598, "outline", ref _mc3614[444], sk_3599, ((V)(72D)));
rT_3601 = Fn((V _arrowThis3622, int _argc3615, V y_3621, V _a3618, V _a3619, V _a3620, V[] _rest3616) => {
return Call(halfW_39, V.Undef, O_3600, Call(clamp_12, V.Undef, y_3621, ((V)(12.2)), ((V)(91.8))));
}, 1, "", true);
YK_3602 = 31.8;
InvokeC(S_3598, "hide", ref _mc3614[447], Fn((V _arrowThis3630, int _argc3623, V q_3629, V _a3626, V _a3627, V _a3628, V[] _rest3624) => {
MC[] _mc3632 = _mc;
IC[] _ic3631 = _ic;
return (GetC(q_3629, "inBody", ref _ic3631[571]) is var _t3633 && !Truthy(_t3633) ? _t3633 : ((SEqS(InvokeC(S_3598, "s", ref _mc3632[445], q_3629), "#c9a87c") || SEqS(InvokeC(S_3598, "f", ref _mc3632[446], q_3629), "#d8c09c")) ? V.True : V.False));
}, 1, "", true));
crack_3603 = InvokeC(S_3598, "path", ref _mc3614[448], Lit(ref _sh[114], _ln[114], ((V)("none")), ((V)("#c9a87c")), ((V)(0.9)), ((V)("round")), ((V)("round"))));
spk_3604 = InvokeC(S_3598, "path", ref _mc3614[449], Lit(ref _sh[115], _ln[115], ((V)("#d8c09c")), ((V)(0.55))));
open_3605 = InvokeC(S_3598, "path", ref _mc3614[450], Lit(ref _sh[116], _ln[116], ((V)("#fffdf6"))));
yolk_3606 = InvokeC(S_3598, "path", ref _mc3614[452], Lit(ref _sh[118], _ln[118], InvokeC(S_3598, "rgrad", ref _mc3614[451], ((V)("sny")), Arr(Arr(((V)(0D)), ((V)("#fff3a8"))), Arr(((V)(0.6)), ((V)("#ffc42c"))), Arr(((V)(1D)), ((V)("#ef9410")))), Lit(ref _sh[117], _ln[117], ((V)("42%")), ((V)("35%")), ((V)("70%"))))));
capE_3607 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[119], _ln[119], InvokeC(S_3598, "f", ref _mc3614[453], sk_3599)), GetC(S_3598, "gB", ref _ic3634[572]));
capL_3608 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[120], _ln[120], ((V)("none")), ((V)("#c9a87c")), ((V)(0.8))), GetC(S_3598, "gB", ref _ic3634[573]));
SP_3609 = InvokeC(Array_from(Lit(ref _sh[121], _ln[121], ((V)(18D))), FnTup((V _arrowThis3655, int _argc3647, V __3653, V i_3654, V _a3651, V _a3652, V[] _rest3648) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_3654) * 3.7))))) * TAU_9))), ((V)((16D + (ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_3654) * 5.9))))) * 72D)))));
}, 2, "", true)), "filter", ref _mc3614[454], Fn((V _arrowThis3646, int _argc3635, V _a3637, V _a3638, V _a3639, V _a3640, V[] _rest3636) => {
V f_3643 = default;
V y_3645 = default;
{ V _t3641 = ListOf(_a3637);
{ V _t3642 = GetIdx(_t3641, 0D);
f_3643 = _t3642; }
{ V _t3644 = GetIdx(_t3641, 1D);
y_3645 = _t3644; }
}
return (!((((System.Math.Abs(FdLibm.Atan2(FdLibm.Sin(ToNum(f_3643)), FdLibm.Cos(ToNum(f_3643)))) < 0.55) && GtN(y_3645, 50D)) && LtN(y_3645, 72D))) ? V.True : V.False);
}, 1, "", true));
OS_3610 = InvokeC(O_3600, "filter", ref _mc3614[455], Fn((V _arrowThis3664, int _argc3656, V p_3662, V i_3663, V _a3660, V _a3661, V[] _rest3657) => {
return (((ToNum(i_3663) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true));
roll_3611 = Fn((V _arrowThis3675, int _argc3665, V a_3671, V P_3672, V G_3673, V sy_3674, V[] _rest3666) => {
MC[] _mc3697 = _mc;
IC[] _ic3683 = _ic;
double c_3676 = 0;
double s_3677 = 0;
V lf_3678 = default;
V px_3679 = default;
V cx_3680 = default;
double cy_3681 = 0;
double my_3682 = 0;
c_3676 = FdLibm.Cos(ToNum(a_3671));
s_3677 = FdLibm.Sin(ToNum(a_3671));
lf_3678 = (((V)(ToNum(GetC(P_3672, "lift", ref _ic3683[574])))) is var _t3684 && Truthy(_t3684) ? _t3684 : ((V)(0D)));
px_3679 = (((V)(ToNum(GetC(P_3672, "x", ref _ic3683[575])))) is var _t3685 && Truthy(_t3685) ? _t3685 : ((V)(0D)));
cx_3680 = Add(((V)(50D)), px_3679);
cy_3681 = ((ToNum(G_3673) - ToNum(lf_3678)) - ((ToNum(G_3673) - 56D) * ToNum(sy_3674)));
my_3682 = (-1000000000D);
InvokeC(OS_3610, "forEach", ref _mc3697[456], Fn((V _arrowThis3693, int _argc3686, V p_3692, V _a3689, V _a3690, V _a3691, V[] _rest3687) => {
V gx_3694 = default;
double gy_3695 = 0;
double y_3696 = 0;
gx_3694 = Add(GetI(p_3692, 0), px_3679);
gy_3695 = ((ToNum(G_3673) - ToNum(lf_3678)) - ((ToNum(G_3673) - ToNum(GetI(p_3692, 1))) * ToNum(sy_3674)));
y_3696 = ((cy_3681 + ((ToNum(gx_3694) - ToNum(cx_3680)) * s_3677)) + ((gy_3695 - cy_3681) * c_3676));
if ((y_3696 > my_3682)) {
my_3682 = y_3696;
}
return default;
}, 1, "", true));
return Lit(ref _sh[122], _ln[122], ((V)(c_3676)), ((V)(s_3677)), cx_3680, ((V)(cy_3681)), ((V)((my_3682 - (ToNum(G_3673) - ToNum(lf_3678))))));
return default;
}, 4, "", true);
return Lit(ref _sh[123], _ln[123], O_3600, rT_3601, ((V)(YK_3602)), crack_3603, spk_3604, open_3605, yolk_3606, capE_3607, capL_3608, SP_3609, roll_3611, ((V)(30D)), ((V)(30D)), ((V)(88D)), Fn((V _arrowThis3706, int _argc3698, V dx_3704, V dy_3705, V _a3702, V _a3703, V[] _rest3699) => {
IC[] _ic3708 = _ic;
V r_3707 = default;
r_3707 = Call(rT_3601, V.Undef, Add(GetC(S_3598, "HY", ref _ic3708[576]), dy_3705));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_3707) * ToNum(r_3707)) - (ToNum(dx_3704) * ToNum(dx_3704))))) + 0.3)));
return default;
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self3709, int _argc3710, V B_3716, V D_3717, V _a3714, V _a3715, V[] _rest3711) => {
MC[] _mc3745 = _mc;
IC[] _ic3744 = _ic;
V P3_3718 = default;
V set_3719 = default;
V rT_3720 = default;
V YK_3721 = default;
V cap_3722 = default;
V wob_3723 = default;
V ring_3724 = default;
V y0_3725 = default;
V hp_3726 = default;
V rk_3727 = default;
V CA_3728 = default;
V cq_3729 = default;
double EL_3730 = 0;
V PE_3731 = default;
double yr_3732 = 0;
double yk_3733 = 0;
double lift_3734 = 0;
double tip_3735 = 0;
double ct_3736 = 0;
double st_3737 = 0;
Tup pv_3738 = default;
V cp_3739 = default;
V cl_3740 = default;
if (_self3709.IsNullish) _self3709 = GlobalV;
{ V _t3741 = D_3717;
if (_t3741.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3741));
{ V _t3742 = Get(_t3741, "P3");
P3_3718 = _t3742; }
{ V _t3743 = Get(_t3741, "set");
set_3719 = _t3743; } }
rT_3720 = GetC(B_3716, "rT", ref _ic3744[577]);
YK_3721 = GetC(B_3716, "YK", ref _ic3744[578]);
cap_3722 = Call(clamp_12, V.Undef, InvokeC(D_3717, "bv", ref _mc3745[458], ((V)("cap"))), ((V)(0D)), ((V)(1.2)));
wob_3723 = Call(clamp_12, V.Undef, InvokeC(D_3717, "bv", ref _mc3745[460], ((V)("wob"))), ((V)(0D)), ((V)(1.6)));
ring_3724 = Fn((V _arrowThis3755, int _argc3746, V r_3752, V y_3753, V n_3754, V _a3751, V[] _rest3747) => {
return Array_from(Lit(ref _sh[124], _ln[124], n_3754), Fn((V _arrowThis3764, int _argc3756, V __3762, V k_3763, V _a3760, V _a3761, V[] _rest3757) => {
double f_3765 = 0;
f_3765 = ((ToNum(k_3763) / ToNum(n_3754)) * TAU_9);
return Call(P3_3718, V.Undef, ((V)((50D + (ToNum(r_3752) * FdLibm.Sin(f_3765))))), y_3753, ((V)((ToNum(r_3752) * FdLibm.Cos(f_3765)))));
return default;
}, 2, "", true));
}, 3, "", true);
y0_3725 = (GtN(cap_3722, 0.02) ? YK_3721 : ((V)(12.2)));
hp_3726 = Arr();
{
double i_3766 = 0;
i_3766 = 0D;
while (true) {
if (!((i_3766 <= 18D))) break;
V y_3768 = default;
y_3768 = Add(y0_3725, ((V)((((91.8 - ToNum(y0_3725)) * i_3766) / 18D))));
InvokeSpread(hp_3726, "push", new ArrBuilder().Spread(Call(ring_3724, V.Undef, Call(rT_3720, V.Undef, y_3768), y_3768, ((V)(24D)))).V);
i_3766++;
}
}
SetC(B_3716, "d", InvokeC(D_3717, "hull", ref _mc3745[461], hp_3726), ref _ic3744[579]);
Call(set_3719, V.Undef, GetC(B_3716, "spk", ref _ic3744[580]), ((V)("d")), (InvokeC(InvokeC(InvokeC(GetC(B_3716, "SP", ref _ic3744[582]), "filter", ref _mc3745[462], Fn((V _arrowThis3793, int _argc3782, V _a3784, V _a3785, V _a3786, V _a3787, V[] _rest3783) => {
V f_3790 = default;
V y_3792 = default;
{ V _t3788 = ListOf(_a3784);
{ V _t3789 = GetIdx(_t3788, 0D);
f_3790 = _t3789; }
{ V _t3791 = GetIdx(_t3788, 1D);
y_3792 = _t3791; }
}
return ((Gt(y_3792, Add(y0_3725, ((V)(1D)))) && GtN(Invoke(D_3717, "facing", ((V)((50D + (ToNum(Call(rT_3720, V.Undef, y_3792)) * FdLibm.Sin(ToNum(f_3790)))))), y_3792, ((V)((ToNum(Call(rT_3720, V.Undef, y_3792)) * FdLibm.Cos(ToNum(f_3790))))), ((V)(FdLibm.Sin(ToNum(f_3790)))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(f_3790))))), 0.05)) ? V.True : V.False);
}, 1, "", true)), "map", ref _mc3745[463], Fn((V _arrowThis3780, int _argc3769, V _a3771, V _a3772, V _a3773, V _a3774, V[] _rest3770) => {
IC[] _ic3781 = _ic;
V f_3777 = default;
V y_3779 = default;
{ V _t3775 = ListOf(_a3771);
{ V _t3776 = GetIdx(_t3775, 0D);
f_3777 = _t3776; }
{ V _t3778 = GetIdx(_t3775, 1D);
y_3779 = _t3778; }
}
return Call(circD_19, V.Undef, Call(P3_3718, V.Undef, ((V)((50D + (ToNum(Add(Call(rT_3720, V.Undef, y_3779), ((V)(0.1)))) * FdLibm.Sin(ToNum(f_3777)))))), y_3779, ((V)((ToNum(Add(Call(rT_3720, V.Undef, y_3779), ((V)(0.1)))) * FdLibm.Cos(ToNum(f_3777)))))), ((V)((0.75 * ToNum(GetC(D_3717, "kS", ref _ic3781[581]))))));
}, 1, "", true)), "join", ref _mc3745[464], ((V)(""))) is var _t3794 && Truthy(_t3794) ? _t3794 : ((V)("M0 0"))));
rk_3727 = Call(rT_3720, V.Undef, YK_3721);
CA_3728 = InvokeC(GetC(SN_45, "h", ref _ic3744[583]), "frontArc", ref _mc3745[465], D_3717, rk_3727, YK_3721, ((V)(72D)));
cq_3729 = InvokeC(CA_3728, "map", ref _mc3745[466], Fn((V _arrowThis3803, int _argc3795, V f_3801, V i_3802, V _a3799, V _a3800, V[] _rest3796) => {
return Call(P3_3718, V.Undef, ((V)((50D + (ToNum(Add(rk_3727, ((V)(0.1)))) * FdLibm.Sin(ToNum(f_3801)))))), Add(YK_3721, ((V)((NumTruthy((ToNum(i_3802) % 2D)) ? (-1.6) : 1.4)))), ((V)((ToNum(Add(rk_3727, ((V)(0.1)))) * FdLibm.Cos(ToNum(f_3801))))));
}, 2, "", true));
if (LeN(cap_3722, 0.02)) {
Call(set_3719, V.Undef, GetC(B_3716, "crack", ref _ic3744[584]), ((V)("d")), (Call(runs_21, V.Undef, cq_3729, InvokeC(cq_3729, "map", ref _mc3745[467], Fn((V _arrowThis3810, int _argc3804, V _a3806, V _a3807, V _a3808, V _a3809, V[] _rest3805) => {
return (true ? V.True : V.False);
}, 0, "", true))) is var _t3811 && Truthy(_t3811) ? _t3811 : ((V)("M0 0"))));
InvokeC(Arr(((V)("open")), ((V)("yolk")), ((V)("capE")), ((V)("capL"))), "forEach", ref _mc3745[468], Fn((V _arrowThis3819, int _argc3812, V k_3818, V _a3815, V _a3816, V _a3817, V[] _rest3813) => {
return Call(set_3719, V.Undef, GetK(B_3716, k_3818), ((V)("d")), ((V)("M0 0")));
}, 1, "", true));
return default;
}
Call(set_3719, V.Undef, GetC(B_3716, "crack", ref _ic3744[585]), ((V)("d")), ((V)("M0 0")));
EL_3730 = 0.22;
PE_3731 = FnTup((V _arrowThis3829, int _argc3820, V x_3826, V y_3827, V z_3828, V _a3825, V[] _rest3821) => {
MC[] _mc3831 = _mc;
Tup p_3830 = default;
p_3830 = CallT(P3_3718, V.Undef, x_3826, y_3827, z_3828);
return new Tup(p_3830.Get(0), Add(p_3830.Get(1), ((V)((EL_3730 * (ToNum(InvokeC(D_3717, "Z3", ref _mc3831[469], x_3826, y_3827, z_3828)) - ToNum(rk_3727)))))));
return default;
}, 3, "", true);
Call(set_3719, V.Undef, GetC(B_3716, "open", ref _ic3744[586]), ((V)("d")), Call(polyW_18, V.Undef, Array_from(Lit(ref _sh[125], _ln[125], ((V)(36D))), FnTup((V _arrowThis3840, int _argc3832, V __3838, V k_3839, V _a3836, V _a3837, V[] _rest3833) => {
double f_3841 = 0;
f_3841 = ((ToNum(k_3839) / 36D) * TAU_9);
return CallT(PE_3731, V.Undef, ((V)((50D + (ToNum(rk_3727) * FdLibm.Sin(f_3841))))), YK_3721, ((V)((ToNum(rk_3727) * FdLibm.Cos(f_3841)))));
return default;
}, 2, "", true))));
yr_3732 = ((ToNum(rk_3727) * 0.62) * (1D + ((ToNum(wob_3723) * 0.06) * FdLibm.Sin((ToNum(GetC(D_3717, "ts", ref _ic3744[587])) * 15D)))));
yk_3733 = ((ToNum(YK_3721) - 1.2) - ((ToNum(wob_3723) * 0.6) * FdLibm.Sin((ToNum(GetC(D_3717, "ts", ref _ic3744[588])) * 17D))));
Call(set_3719, V.Undef, GetC(B_3716, "yolk", ref _ic3744[589]), ((V)("d")), Call(polyW_18, V.Undef, Array_from(Lit(ref _sh[126], _ln[126], ((V)(30D))), FnTup((V _arrowThis3850, int _argc3842, V __3848, V k_3849, V _a3846, V _a3847, V[] _rest3843) => {
double f_3851 = 0;
f_3851 = ((ToNum(k_3849) / 30D) * TAU_9);
return CallT(PE_3731, V.Undef, ((V)((50D + (yr_3732 * FdLibm.Sin(f_3851))))), ((V)(yk_3733)), ((V)((yr_3732 * FdLibm.Cos(f_3851)))));
return default;
}, 2, "", true))));
lift_3734 = (ToNum(cap_3722) * 11D);
tip_3735 = (((ToNum(cap_3722) * 58D) * System.Math.PI) / 180D);
ct_3736 = FdLibm.Cos(tip_3735);
st_3737 = FdLibm.Sin(tip_3735);
pv_3738 = new Tup(((V)(50D)), YK_3721, ((V)((-ToNum(rk_3727)))));
cp_3739 = Arr();
{
double i_3852 = 0;
i_3852 = 0D;
while (true) {
if (!((i_3852 <= 8D))) break;
double y_3854 = 0;
V r_3855 = default;
y_3854 = (12.2 + (((ToNum(YK_3721) - 12.2) * i_3852) / 8D));
r_3855 = Call(rT_3720, V.Undef, ((V)(y_3854)));
{
double k_3856 = 0;
k_3856 = 0D;
while (true) {
if (!((k_3856 < 20D))) break;
double f_3858 = 0;
double x_3859 = 0;
double z_3860 = 0;
double vy_3861 = 0;
double vz_3862 = 0;
f_3858 = ((k_3856 / 20D) * TAU_9);
x_3859 = (50D + (ToNum(r_3855) * FdLibm.Sin(f_3858)));
z_3860 = (ToNum(r_3855) * FdLibm.Cos(f_3858));
vy_3861 = (y_3854 - ToNum(pv_3738.Get(1)));
vz_3862 = (z_3860 - ToNum(pv_3738.Get(2)));
PushC(cp_3739, ref _mc3745[470], Call(P3_3718, V.Undef, ((V)(x_3859)), ((V)(((ToNum(Add(pv_3738.Get(1), ((V)((vy_3861 * ct_3736))))) - (vz_3862 * st_3737)) - lift_3734))), Add(Add(pv_3738.Get(2), ((V)((vy_3861 * st_3737)))), ((V)((vz_3862 * ct_3736))))));
k_3856++;
}
}
i_3852++;
}
}
Call(set_3719, V.Undef, GetC(B_3716, "capE", ref _ic3744[590]), ((V)("d")), InvokeC(D_3717, "hull", ref _mc3745[471], cp_3739));
cl_3740 = Arr();
{
double k_3863 = 0;
k_3863 = 0D;
while (true) {
if (!((k_3863 <= 24D))) break;
double f_3865 = 0;
double x_3866 = 0;
double z_3867 = 0;
double vz_3868 = 0;
f_3865 = (((-System.Math.PI) / 2D) + ((System.Math.PI * k_3863) / 24D));
x_3866 = (50D + (ToNum(rk_3727) * FdLibm.Sin(f_3865)));
z_3867 = (ToNum(rk_3727) * FdLibm.Cos(f_3865));
vz_3868 = (z_3867 - ToNum(pv_3738.Get(2)));
PushC(cl_3740, ref _mc3745[472], Call(P3_3718, V.Undef, ((V)(x_3866)), ((V)(((ToNum(pv_3738.Get(1)) - (vz_3868 * st_3737)) - lift_3734))), Add(pv_3738.Get(2), ((V)((vz_3868 * ct_3736))))));
k_3863++;
}
}
Call(set_3719, V.Undef, GetC(B_3716, "capL", ref _ic3744[591]), ((V)("d")), Call(runs_21, V.Undef, cl_3740, InvokeC(cl_3740, "map", ref _mc3745[473], Fn((V _arrowThis3875, int _argc3869, V _a3871, V _a3872, V _a3873, V _a3874, V[] _rest3870) => {
return (true ? V.True : V.False);
}, 0, "", true))));
return default;
}, 2, "draw", false)).V, ref _ic52[592]);
SetC(MODELS_44, "khinki", NewObj(2).Put("setup", Fn((V _self3876, int _argc3877, V S_3883, V _a3880, V _a3881, V _a3882, V[] _rest3878) => {
MC[] _mc3908 = _mc;
V sk_3884 = default;
V O_3885 = default;
V rT_3886 = default;
V KN_3887 = default;
V kn_3888 = default;
V KF_3889 = default;
double Y0_3890 = 0;
double Y1_3891 = 0;
V tw_3892 = default;
V xw_3893 = default;
V dep_3894 = default;
V PG_3895 = default;
V LN_3896 = default;
V knob_3897 = default;
V KG_3898 = default;
V KL_3899 = default;
V pep_3900 = default;
V cone_3901 = default;
V kp_3902 = default;
V PE_3903 = default;
double LC_3904 = 0;
V limb_3905 = default;
if (_self3876.IsNullish) _self3876 = GlobalV;
{ V _t3906 = S_3883;
if (_t3906.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3906));
{ V _t3907 = Get(_t3906, "sk");
sk_3884 = _t3907; } }
O_3885 = InvokeC(S_3883, "outline", ref _mc3908[474], sk_3884, ((V)(80D)));
rT_3886 = Fn((V _arrowThis3916, int _argc3909, V y_3915, V _a3912, V _a3913, V _a3914, V[] _rest3910) => {
return Call(halfW_39, V.Undef, O_3885, Call(clamp_12, V.Undef, y_3915, ((V)(27.6)), ((V)(90.2))));
}, 1, "", true);
KN_3887 = Fn((V _arrowThis3924, int _argc3917, V y_3923, V _a3920, V _a3921, V _a3922, V[] _rest3918) => {
return ((V)((GeN(y_3923, 20.5) ? (6.9 - ((28.5 - ToNum(y_3923)) * 0.16)) : (5.62 * System.Math.Sqrt(Max(0D, (1D - Pow(((20.5 - ToNum(y_3923)) / 3.6), 2D))))))));
}, 1, "", true);
kn_3888 = GetI(InvokeC(S_3883, "hide", ref _mc3908[477], Fn((V _arrowThis3932, int _argc3925, V q_3931, V _a3928, V _a3929, V _a3930, V[] _rest3926) => {
MC[] _mc3934 = _mc;
IC[] _ic3933 = _ic;
return (GetC(q_3931, "inBody", ref _ic3933[593]) is var _t3935 && !Truthy(_t3935) ? _t3935 : InvokeC(NewRegExp(RX12, "^url\\(#k", ""), "test", ref _mc3934[476], InvokeC(S_3883, "f", ref _mc3934[475], q_3931)));
}, 1, "", true)), 0);
KF_3889 = (Truthy(kn_3888) ? InvokeC(S_3883, "f", ref _mc3908[478], kn_3888) : ((V)("#e3c895")));
InvokeC(S_3883, "hide", ref _mc3908[480], Fn((V _arrowThis3943, int _argc3936, V q_3942, V _a3939, V _a3940, V _a3941, V[] _rest3937) => {
MC[] _mc3945 = _mc;
IC[] _ic3944 = _ic;
return (GetC(q_3942, "inBody", ref _ic3944[594]) is var _t3946 && !Truthy(_t3946) ? _t3946 : InvokeC(S_3883, "dk", ref _mc3945[479], q_3942));
}, 1, "", true));
Y0_3890 = 28.2;
Y1_3891 = 90D;
tw_3892 = Fn((V _arrowThis3954, int _argc3947, V y_3953, V _a3950, V _a3951, V _a3952, V[] _rest3948) => {
return ((V)((0.55 * Pow((1D - H408(((ToNum(y_3953) - Y0_3890) / 30.8), 0D, 1D)), 2D))));
}, 1, "", true);
xw_3893 = Fn((V _arrowThis3962, int _argc3955, V y_3961, V _a3958, V _a3959, V _a3960, V[] _rest3956) => {
return ((V)(Pow((1D - H408(((ToNum(y_3961) - Y0_3890) / 44D), 0D, 1D)), 2D)));
}, 1, "", true);
dep_3894 = Fn((V _arrowThis3970, int _argc3963, V y_3969, V _a3966, V _a3967, V _a3968, V[] _rest3964) => {
return ((V)((LeN(y_3969, 59D) ? (0.8 + (3D * Pow((1D - H408(((ToNum(y_3969) - Y0_3890) / 30.8), 0D, 1D)), 0.8))) : (LeN(y_3969, 81D) ? (0.8 + (0.55 * FdLibm.Sin(((((ToNum(y_3969) - 59D) / 22D) * System.Math.PI) / 2D)))) : (0.4 + (0.95 * FdLibm.Cos(((H408(((ToNum(y_3969) - 81D) / 9D), 0D, 1D) * System.Math.PI) / 2D))))))));
}, 1, "", true);
PG_3895 = InvokeC(S_3883, "g", ref _mc3908[481]);
LN_3896 = InvokeC(S_3883, "g", ref _mc3908[482]);
knob_3897 = InvokeC(S_3883, "path", ref _mc3908[483], Lit(ref _sh[127], _ln[127], KF_3889));
KG_3898 = InvokeC(S_3883, "g", ref _mc3908[484]);
KL_3899 = InvokeC(S_3883, "g", ref _mc3908[485]);
pep_3900 = InvokeC(S_3883, "path", ref _mc3908[486], Lit(ref _sh[128], _ln[128], ((V)("#3e3028"))));
cone_3901 = Call(longSet_32, V.Undef, S_3883, Lit(ref _sh[129], _ln[129], ((V)(18D)), ((V)(((-TAU_9) / 36D))), rT_3886, ((V)(Y0_3890)), ((V)(Y1_3891)), ((V)(24D)), Arr(((V)(28.2)), ((V)(36D)), ((V)(45D)), ((V)(56D)), ((V)(68D)), ((V)(79D)), ((V)(89.6))), tw_3892, dep_3894, Arr(((V)("#b08c56")), ((V)("#ead6ac")), ((V)("#fdf3dc"))), ((V)("#a68552")), ((V)(0.6)), Arr(Arr(((V)(0D)), ((V)(0.8))), Arr(((V)(0.45)), ((V)(0.55))), Arr(((V)(0.8)), ((V)(0.34))), Arr(((V)(1D)), ((V)(0.2))))), PG_3895, LN_3896);
kp_3902 = Call(pleatSet_29, V.Undef, Lit(ref _sh[130], _ln[130], ((V)(7D)), KN_3887, ((V)(18.2)), ((V)(28.8)), ((V)(28.8)), ((V)(0.3)), Fn((V _arrowThis3978, int _argc3971, V u_3977, V _a3974, V _a3975, V _a3976, V[] _rest3972) => {
return ((V)((1.25 * (1D - ToNum(u_3977)))));
}, 1, "tw", true), Fn((V _arrowThis3985, int _argc3979, V _a3981, V _a3982, V _a3983, V _a3984, V[] _rest3980) => {
return ((V)(1D));
}, 0, "dep", true), Arr(((V)("#a8844e")), ((V)("#e2c896")), ((V)("#fff6e2"))), ((V)("#9c7a48")), ((V)(0.55))), KG_3898, KL_3899);
PE_3903 = InvokeC(Array_from(Lit(ref _sh[132], _ln[132], ((V)(26D))), FnTup((V _arrowThis4015, int _argc4007, V __4013, V i_4014, V _a4011, V _a4012, V[] _rest4008) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_4014) * 4.1))))) * TAU_9))), ((V)((31D + (ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_4014) * 2.3))))) * 22D)))));
}, 2, "", true)), "concat", ref _mc3908[489], InvokeC(InvokeC(Array_from(Lit(ref _sh[131], _ln[131], ((V)(30D))), FnTup((V _arrowThis4006, int _argc3998, V __4004, V i_4005, V _a4002, V _a4003, V[] _rest3999) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4005) * 3.7) + 9D))))) * TAU_9))), ((V)((58D + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4005) * 1.9) + 4D))))) * 29D)))));
}, 2, "", true)), "filter", ref _mc3908[487], Fn((V _arrowThis3997, int _argc3986, V _a3988, V _a3989, V _a3990, V _a3991, V[] _rest3987) => {
V f_3994 = default;
V y_3996 = default;
{ V _t3992 = ListOf(_a3988);
{ V _t3993 = GetIdx(_t3992, 0D);
f_3994 = _t3993; }
{ V _t3995 = GetIdx(_t3992, 1D);
y_3996 = _t3995; }
}
return (!((LtN(y_3996, 84D) && (System.Math.Abs(FdLibm.Atan2(FdLibm.Sin(ToNum(f_3994)), FdLibm.Cos(ToNum(f_3994)))) < 0.75))) ? V.True : V.False);
}, 1, "", true)), "slice", ref _mc3908[488], ((V)(0D)), ((V)(14D))));
LC_3904 = 0D;
limb_3905 = Fn((V _arrowThis4029, int _argc4016, V q_4022, V kind_4023, V c_4024, V ax_4025, V[] _rest4017) => {
MC[] _mc4085 = _mc;
IC[] _ic4046 = _ic;
V ar_4030 = default;
double N_4031 = 0;
double H_4032 = 0;
double ph_4033 = 0;
double th0_4034 = 0;
double th1_4035 = 0;
double NS_4036 = 0;
double BE_4037 = 0;
V S3_4038 = default;
V P2_4039 = default;
V NV_4040 = default;
V BR_4041 = default;
V TH_4042 = default;
JsStrBuf dL_4043 = null;
JsStrBuf dD_4044 = null;
JsStrBuf dG_4045 = null;
V E_4026 = default;
V R_4027 = default;
V glob_4028 = default;
E_4026 = (_argc4016 > 4 ? _rest4017[0] : V.Undef);
R_4027 = (_argc4016 > 5 ? _rest4017[1] : V.Undef);
glob_4028 = (_argc4016 > 6 ? _rest4017[2] : V.Undef);
ar_4030 = (SEqS(kind_4023, "arm") ? V.True : V.False);
if (!(Truthy(GetC(q_4022, "dec", ref _ic4046[595])))) {
V u_4047 = default;
V gr_4048 = default;
V fd_4049 = default;
u_4047 = ((V)(JsStrBuf.Begin().S("kl").N(LC_3904++).V(GetC(S_3883, "u", ref _ic4046[596])).End()));
gr_4048 = Fn((V _arrowThis4059, int _argc4050, V n_4056, V col_4057, V st_4058, V _a4055, V[] _rest4051) => {
MC[] _mc4074 = _mc;
IC[] _ic4061 = _ic;
V g_4060 = default;
g_4060 = Call(el_14, V.Undef, ((V)("linearGradient")), Lit(ref _sh[133], _ln[133], Add(n_4056, u_4047), ((V)("userSpaceOnUse")), ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))), GetC(S_3883, "df", ref _ic4061[597]));
InvokeC(st_4058, "forEach", ref _mc4074[490], Fn((V _arrowThis4073, int _argc4062, V _a4064, V _a4065, V _a4066, V _a4067, V[] _rest4063) => {
V o_4070 = default;
V op_4072 = default;
{ V _t4068 = ListOf(_a4064);
{ V _t4069 = GetIdx(_t4068, 0D);
o_4070 = _t4069; }
{ V _t4071 = GetIdx(_t4068, 1D);
op_4072 = _t4071; }
}
return Call(el_14, V.Undef, ((V)("stop")), Lit(ref _sh[134], _ln[134], o_4070, col_4057, op_4072), g_4060);
}, 1, "", true));
return g_4060;
return default;
}, 3, "", true);
fd_4049 = (Truthy(ar_4030) ? Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(0.45)), ((V)(0.85))), Arr(((V)(0.92)), ((V)(0D)))) : Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))));
SetC(q_4022, "dGr", Arr(Call(gr_4048, V.Undef, ((V)("d")), ((V)("#8a6436")), fd_4049), Call(gr_4048, V.Undef, ((V)("l")), ((V)("#fffaf0")), fd_4049), Call(gr_4048, V.Undef, ((V)("g")), ((V)("#a68552")), fd_4049)), ref _ic4046[598]);
SetC(q_4022, "dec", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, GetC(GetC(q_4022, "e", ref _ic4046[599]), "parentNode", ref _ic4046[600]), GetC(GetC(q_4022, "e", ref _ic4046[601]), "nextSibling", ref _ic4046[602])), ref _ic4046[603]);
SetC(q_4022, "dD", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[135], _ln[135], ((V)(JsStrBuf.Begin().S("url(#d").V(u_4047).S(")").End())), ((V)(0.2))), GetC(q_4022, "dec", ref _ic4046[604])), ref _ic4046[605]);
SetC(q_4022, "dL", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[136], _ln[136], ((V)(JsStrBuf.Begin().S("url(#l").V(u_4047).S(")").End())), ((V)(0.45))), GetC(q_4022, "dec", ref _ic4046[606])), ref _ic4046[607]);
SetC(q_4022, "dG", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[137], _ln[137], ((V)("none")), ((V)(JsStrBuf.Begin().S("url(#g").V(u_4047).S(")").End())), ((V)(0.42)), ((V)("round")), ((V)("round")), ((V)(0.7))), GetC(q_4022, "dec", ref _ic4046[608])), ref _ic4046[609]);
}
N_4031 = (Truthy(ar_4030) ? 8D : 10D);
H_4032 = (System.Math.PI / N_4031);
ph_4033 = (Truthy(ar_4030) ? 0D : H_4032);
th0_4034 = (Truthy(ar_4030) ? 0.04 : 0.14);
th1_4035 = (Truthy(ar_4030) ? 0.84 : 0.9);
NS_4036 = 8D;
BE_4037 = 0.38;
{
Tup r0_4075 = default;
Tup t0_4076 = default;
r0_4075 = CallT(glob_4028, V.Undef, ((V)((ToNum(GetI(c_4024, 0)) - ToNum(GetI(GetI(ax_4025, 1), 0))))), ((V)((ToNum(GetI(c_4024, 1)) - ToNum(GetI(GetI(ax_4025, 1), 1))))));
t0_4076 = CallT(glob_4028, V.Undef, Add(GetI(c_4024, 0), GetI(GetI(ax_4025, 1), 0)), Add(GetI(c_4024, 1), GetI(GetI(ax_4025, 1), 1)));
InvokeC(GetC(q_4022, "dGr", ref _ic4046[610]), "forEach", ref _mc4085[491], Fn((V _arrowThis4084, int _argc4077, V g_4083, V _a4080, V _a4081, V _a4082, V[] _rest4078) => {
Call(SA_31, V.Undef, g_4083, ((V)("x1")), ((V)(H103(ToNum(r0_4075.Get(0))))));
Call(SA_31, V.Undef, g_4083, ((V)("y1")), ((V)(H103(ToNum(r0_4075.Get(1))))));
Call(SA_31, V.Undef, g_4083, ((V)("x2")), ((V)(H103(ToNum(t0_4076.Get(0))))));
Call(SA_31, V.Undef, g_4083, ((V)("y2")), ((V)(H103(ToNum(t0_4076.Get(1))))));
return default;
}, 1, "", true));
}
S3_4038 = FnTup((V _arrowThis4094, int _argc4086, V th_4092, V f_4093, V _a4090, V _a4091, V[] _rest4087) => {
return new Tup(((V)((FdLibm.Sin(ToNum(th_4092)) * FdLibm.Sin(ToNum(f_4093))))), ((V)((-FdLibm.Cos(ToNum(th_4092))))), ((V)((FdLibm.Sin(ToNum(th_4092)) * FdLibm.Cos(ToNum(f_4093))))));
}, 2, "", true);
P2_4039 = Fn((V _arrowThis4102, int _argc4095, V s_4101, V _a4098, V _a4099, V _a4100, V[] _rest4096) => {
return Call(glob_4028, V.Undef, Add(Add(Add(GetI(c_4024, 0), ((V)((ToNum(GetI(s_4101, 0)) * ToNum(GetI(GetI(ax_4025, 0), 0)))))), ((V)((ToNum(GetI(s_4101, 1)) * ToNum(GetI(GetI(ax_4025, 1), 0)))))), ((V)((ToNum(GetI(s_4101, 2)) * ToNum(GetI(GetI(ax_4025, 2), 0)))))), Add(Add(Add(GetI(c_4024, 1), ((V)((ToNum(GetI(s_4101, 0)) * ToNum(GetI(GetI(ax_4025, 0), 1)))))), ((V)((ToNum(GetI(s_4101, 1)) * ToNum(GetI(GetI(ax_4025, 1), 1)))))), ((V)((ToNum(GetI(s_4101, 2)) * ToNum(GetI(GetI(ax_4025, 2), 1)))))));
}, 1, "", true);
NV_4040 = FnTup((V _arrowThis4110, int _argc4103, V s_4109, V _a4106, V _a4107, V _a4108, V[] _rest4104) => {
V n_4111 = default;
V l_4112 = default;
n_4111 = Arr(((V)(0D)), ((V)(0D)), ((V)(0D)));
{
double i_4113 = 0;
i_4113 = 0D;
while (true) {
if (!((i_4113 < 3D))) break;
double k_4115 = 0;
k_4115 = (ToNum(GetIdx(s_4109, i_4113)) / ToNum(GetIdx(R_4027, i_4113)));
{
double j_4116 = 0;
j_4116 = 0D;
while (true) {
if (!((j_4116 < 3D))) break;
OpSetK(n_4111, ((V)(j_4116)), 0, ((V)((k_4115 * ToNum(GetIdx(GetIdx(E_4026, i_4113), j_4116))))));
j_4116++;
}
}
i_4113++;
}
}
l_4112 = (((V)(Hypot(ToNum(GetI(n_4111, 0)), ToNum(GetI(n_4111, 1)), ToNum(GetI(n_4111, 2))))) is var _t4118 && Truthy(_t4118) ? _t4118 : ((V)(1D)));
return new Tup(((V)((ToNum(GetI(n_4111, 0)) / ToNum(l_4112)))), ((V)((ToNum(GetI(n_4111, 1)) / ToNum(l_4112)))), ((V)((ToNum(GetI(n_4111, 2)) / ToNum(l_4112)))));
return default;
}, 1, "", true);
BR_4041 = Fn((V _arrowThis4126, int _argc4119, V n_4125, V _a4122, V _a4123, V _a4124, V[] _rest4120) => {
return ((V)((((ToNum(GetI(n_4125, 0)) * ToNum(GetI(LV_27, 0))) + (ToNum(GetI(n_4125, 1)) * ToNum(GetI(LV_27, 1)))) + (ToNum(GetI(n_4125, 2)) * ToNum(GetI(LV_27, 2))))));
}, 1, "", true);
TH_4042 = Array_from(Lit(ref _sh[138], _ln[138], ((V)((NS_4036 + 1D)))), Fn((V _arrowThis4135, int _argc4127, V __4133, V i_4134, V _a4131, V _a4132, V[] _rest4128) => {
return ((V)((System.Math.PI * (th0_4034 + (((th1_4035 - th0_4034) * ToNum(i_4134)) / NS_4036)))));
}, 2, "", true));
dL_4043 = JsStrBuf.Local("");
dD_4044 = JsStrBuf.Local("");
dG_4045 = JsStrBuf.Local("");
{
double k_4136 = 0;
k_4136 = 0D;
while (true) {
if (!((k_4136 < N_4031))) break;
double fg_4138 = 0;
V G3_4139 = default;
fg_4138 = (ph_4033 + ((k_4136 * 2D) * H_4032));
G3_4139 = InvokeC(TH_4042, "map", ref _mc4085[492], FnTup((V _arrowThis4147, int _argc4140, V th_4146, V _a4143, V _a4144, V _a4145, V[] _rest4141) => {
return CallT(S3_4038, V.Undef, th_4146, ((V)(fg_4138)));
}, 1, "", true));
dG_4045.V(Call(runs_21, V.Undef, InvokeC(G3_4139, "map", ref _mc4085[493], P2_4039), InvokeC(G3_4139, "map", ref _mc4085[494], Fn((V _arrowThis4155, int _argc4148, V s_4154, V _a4151, V _a4152, V _a4153, V[] _rest4149) => {
return (GtN(CallT(NV_4040, V.Undef, s_4154).Get(2), 0.03) ? V.True : V.False);
}, 1, "", true))));
{
double side_4156 = 0;
side_4156 = 0D;
while (true) {
if (!((side_4156 < 2D))) break;
double fa_4158 = 0;
double fb_4159 = 0;
double fm_4160 = 0;
V nm_4161 = default;
double d_4162 = 0;
V pd_4163 = default;
fa_4158 = (fg_4138 + (side_4156 * H_4032));
fb_4159 = (fa_4158 + H_4032);
fm_4160 = (fa_4158 + (H_4032 / 2D));
nm_4161 = Call(NV_4040, V.Undef, Call(S3_4038, V.Undef, ((V)((System.Math.PI / 2D))), ((V)(fm_4160))));
if (LtN(GetI(nm_4161, 2), 0.05)) {
goto _cont4157;
}
d_4162 = (ToNum(Call(BR_4041, V.Undef, Call(NV_4040, V.Undef, Call(S3_4038, V.Undef, ((V)((System.Math.PI / 2D))), ((V)((fm_4160 + (NumTruthy(side_4156) ? BE_4037 : (-BE_4037))))))))) - ToNum(Call(BR_4041, V.Undef, nm_4161)));
if ((System.Math.Abs(d_4162) < 0.03)) {
goto _cont4157;
}
pd_4163 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(InvokeC(TH_4042, "map", ref _mc4085[498], Fn((V _arrowThis4179, int _argc4172, V th_4178, V _a4175, V _a4176, V _a4177, V[] _rest4173) => {
return Call(P2_4039, V.Undef, Call(S3_4038, V.Undef, th_4178, ((V)(fa_4158))));
}, 1, "", true)), "concat", ref _mc4085[499], InvokeC(InvokeC(InvokeC(TH_4042, "slice", ref _mc4085[495]), "reverse", ref _mc4085[496]), "map", ref _mc4085[497], Fn((V _arrowThis4171, int _argc4164, V th_4170, V _a4167, V _a4168, V _a4169, V[] _rest4165) => {
return Call(P2_4039, V.Undef, Call(S3_4038, V.Undef, th_4170, ((V)(fb_4159))));
}, 1, "", true))), "map", ref _mc4085[500], pt_15), "join", ref _mc4085[501], ((V)("L")))).S("Z").End()));
if ((d_4162 > 0D)) {
dL_4043.V(pd_4163);
} else {
dD_4044.V(pd_4163);
}
_cont4157: ;
side_4156++;
}
}
k_4136++;
}
}
Call(SA_31, V.Undef, GetC(q_4022, "dL", ref _ic4046[611]), ((V)("d")), (((V)(dL_4043.Str)) is var _t4180 && Truthy(_t4180) ? _t4180 : ((V)("M0 0"))));
Call(SA_31, V.Undef, GetC(q_4022, "dD", ref _ic4046[612]), ((V)("d")), (((V)(dD_4044.Str)) is var _t4181 && Truthy(_t4181) ? _t4181 : ((V)("M0 0"))));
Call(SA_31, V.Undef, GetC(q_4022, "dG", ref _ic4046[613]), ((V)("d")), (((V)(dG_4045.Str)) is var _t4182 && Truthy(_t4182) ? _t4182 : ((V)("M0 0"))));
return default;
}, 7, "", true);
return Lit(ref _sh[139], _ln[139], O_3885, rT_3886, KN_3887, tw_3892, xw_3893, dep_3894, knob_3897, cone_3901, kp_3902, pep_3900, PE_3903, limb_3905, ((V)(37D)), ((V)(44D)), ((V)(88D)), Fn((V _arrowThis4191, int _argc4183, V dx_4189, V dy_4190, V _a4187, V _a4188, V[] _rest4184) => {
IC[] _ic4193 = _ic;
V r_4192 = default;
r_4192 = Call(rT_3886, V.Undef, Add(GetC(S_3883, "HY", ref _ic4193[614]), dy_4190));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_4192) * ToNum(r_4192)) - (ToNum(dx_4189) * ToNum(dx_4189))))) + 0.3)));
return default;
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self4194, int _argc4195, V B_4201, V D_4202, V _a4199, V _a4200, V[] _rest4196) => {
MC[] _mc4220 = _mc;
IC[] _ic4219 = _ic;
V P3_4203 = default;
V Z3_4204 = default;
V set_4205 = default;
V rT_4206 = default;
V kt_4207 = default;
V kq_4208 = default;
V hp_4209 = default;
V TW_4210 = default;
double sw_4211 = 0;
V KP_4212 = default;
V KZ_4213 = default;
V kh_4214 = default;
if (_self4194.IsNullish) _self4194 = GlobalV;
{ V _t4215 = D_4202;
if (_t4215.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4215));
{ V _t4216 = Get(_t4215, "P3");
P3_4203 = _t4216; }
{ V _t4217 = Get(_t4215, "Z3");
Z3_4204 = _t4217; }
{ V _t4218 = Get(_t4215, "set");
set_4205 = _t4218; } }
rT_4206 = GetC(B_4201, "rT", ref _ic4219[615]);
kt_4207 = Call(clamp_12, V.Undef, InvokeC(D_4202, "bv", ref _mc4220[503], ((V)("kt"))), ((V)((-1.2))), ((V)(1.2)));
kq_4208 = Call(clamp_12, V.Undef, InvokeC(D_4202, "bv", ref _mc4220[505], ((V)("knot"))), ((V)((-1.2))), ((V)(1.2)));
hp_4209 = Arr();
{
double i_4221 = 0;
i_4221 = 0D;
while (true) {
if (!((i_4221 <= 20D))) break;
double y_4223 = 0;
V r_4224 = default;
y_4223 = (27.6 + ((62.6 * i_4221) / 20D));
r_4224 = Call(rT_4206, V.Undef, ((V)(y_4223)));
{
double k_4225 = 0;
k_4225 = 0D;
while (true) {
if (!((k_4225 < 24D))) break;
double f_4227 = 0;
f_4227 = ((k_4225 / 24D) * TAU_9);
PushC(hp_4209, ref _mc4220[506], Call(P3_4203, V.Undef, ((V)((50D + (ToNum(r_4224) * FdLibm.Sin(f_4227))))), ((V)(y_4223)), ((V)((ToNum(r_4224) * FdLibm.Cos(f_4227))))));
k_4225++;
}
}
i_4221++;
}
}
SetC(B_4201, "d", InvokeC(D_4202, "hull", ref _mc4220[507], hp_4209), ref _ic4219[616]);
TW_4210 = Fn((V _arrowThis4235, int _argc4228, V y_4234, V _a4231, V _a4232, V _a4233, V[] _rest4229) => {
MC[] _mc4236 = _mc;
return Add(InvokeC(B_4201, "tw", ref _mc4236[508], y_4234), ((V)(((ToNum(kt_4207) * 0.6) * ToNum(InvokeC(B_4201, "xw", ref _mc4236[509], y_4234))))));
}, 1, "", true);
Call(longDraw_33, V.Undef, D_4202, GetC(B_4201, "cone", ref _ic4219[617]), P3_4203, Z3_4204, TW_4210);
Call(set_4205, V.Undef, GetC(B_4201, "pep", ref _ic4219[618]), ((V)("d")), (InvokeC(InvokeC(InvokeC(GetC(B_4201, "PE", ref _ic4219[620]), "filter", ref _mc4220[511], Fn((V _arrowThis4264, int _argc4253, V _a4255, V _a4256, V _a4257, V _a4258, V[] _rest4254) => {
V ff_4265 = default;
V f_4261 = default;
V y_4263 = default;
{ V _t4259 = ListOf(_a4255);
{ V _t4260 = GetIdx(_t4259, 0D);
f_4261 = _t4260; }
{ V _t4262 = GetIdx(_t4259, 1D);
y_4263 = _t4262; }
}
ff_4265 = Add(f_4261, Call(TW_4210, V.Undef, y_4263));
return (GtN(Invoke(D_4202, "facing", ((V)((50D + (ToNum(Call(rT_4206, V.Undef, y_4263)) * FdLibm.Sin(ToNum(ff_4265)))))), y_4263, ((V)((ToNum(Call(rT_4206, V.Undef, y_4263)) * FdLibm.Cos(ToNum(ff_4265))))), ((V)(FdLibm.Sin(ToNum(ff_4265)))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(ff_4265))))), 0.08) ? V.True : V.False);
return default;
}, 1, "", true)), "map", ref _mc4220[512], Fn((V _arrowThis4248, int _argc4237, V _a4239, V _a4240, V _a4241, V _a4242, V[] _rest4238) => {
MC[] _mc4251 = _mc;
IC[] _ic4252 = _ic;
V ff_4249 = default;
V r_4250 = default;
V f_4245 = default;
V y_4247 = default;
{ V _t4243 = ListOf(_a4239);
{ V _t4244 = GetIdx(_t4243, 0D);
f_4245 = _t4244; }
{ V _t4246 = GetIdx(_t4243, 1D);
y_4247 = _t4246; }
}
ff_4249 = Add(f_4245, Call(TW_4210, V.Undef, y_4247));
r_4250 = Add(Call(rT_4206, V.Undef, y_4247), ((V)((ToNum(InvokeC(B_4201, "dep", ref _mc4251[510], y_4247)) * 0.55))));
return Call(circD_19, V.Undef, Call(P3_4203, V.Undef, ((V)((50D + (ToNum(r_4250) * FdLibm.Sin(ToNum(ff_4249)))))), y_4247, ((V)((ToNum(r_4250) * FdLibm.Cos(ToNum(ff_4249)))))), ((V)((0.5 * ToNum(GetC(D_4202, "kS", ref _ic4252[619]))))));
return default;
}, 1, "", true)), "join", ref _mc4220[513], ((V)(""))) is var _t4266 && Truthy(_t4266) ? _t4266 : ((V)("M0 0"))));
sw_4211 = (((FdLibm.Sin((ToNum(GetC(D_4202, "ts", ref _ic4219[621])) * 1.6)) * 0.5) + (ToNum(GetC(D_4202, "ox", ref _ic4219[622])) * 0.25)) + (ToNum(kq_4208) * 3.5));
KP_4212 = Fn((V _arrowThis4276, int _argc4267, V x_4273, V y_4274, V z_4275, V _a4272, V[] _rest4268) => {
IC[] _ic4278 = _ic;
double u_4277 = 0;
u_4277 = H408(((28.8 - ToNum(y_4274)) / 12D), 0D, 1D);
return Call(P3_4203, V.Undef, Add(x_4273, ((V)(((sw_4211 * u_4277) * u_4277)))), ((V)((ToNum(y_4274) - ((ToNum(GetC(D_4202, "oy", ref _ic4278[623])) * 0.25) * u_4277)))), z_4275);
return default;
}, 3, "", true);
KZ_4213 = Fn((V _arrowThis4288, int _argc4279, V x_4285, V y_4286, V z_4287, V _a4284, V[] _rest4280) => {
return Call(Z3_4204, V.Undef, x_4285, y_4286, z_4287);
}, 3, "", true);
kh_4214 = Arr();
{
double i_4289 = 0;
i_4289 = 0D;
while (true) {
if (!((i_4289 <= 12D))) break;
double y_4291 = 0;
V r_4292 = default;
y_4291 = (28.8 - (((28.8 - 16.95) * i_4289) / 12D));
r_4292 = InvokeC(B_4201, "KN", ref _mc4220[514], ((V)(y_4291)));
{
double k_4293 = 0;
k_4293 = 0D;
while (true) {
if (!((k_4293 < 16D))) break;
double f_4295 = 0;
f_4295 = ((k_4293 / 16D) * TAU_9);
PushC(kh_4214, ref _mc4220[515], Call(KP_4212, V.Undef, ((V)((50D + (ToNum(r_4292) * FdLibm.Sin(f_4295))))), ((V)(y_4291)), ((V)((ToNum(r_4292) * FdLibm.Cos(f_4295))))));
k_4293++;
}
}
i_4289++;
}
}
Call(set_4205, V.Undef, GetC(B_4201, "knob", ref _ic4219[624]), ((V)("d")), InvokeC(D_4202, "hull", ref _mc4220[516], kh_4214));
Call(pleatDraw_30, V.Undef, D_4202, GetC(B_4201, "kp", ref _ic4219[625]), KP_4212, KZ_4213, ((V)(((ToNum(kt_4207) * 0.4) + (ToNum(kq_4208) * 0.5)))));
return default;
}, 2, "draw", false)).V, ref _ic52[626]);
SetC(MODELS_44, "maki", NewObj(2).Put("setup", Fn((V _self4296, int _argc4297, V S_4303, V _a4300, V _a4301, V _a4302, V[] _rest4298) => {
MC[] _mc4356 = _mc;
double R0_4304 = 0;
double YT_4305 = 0;
double AL_4306 = 0;
double KF_4307 = 0;
V rT_4308 = default;
V ang_4309 = default;
V face_4310 = default;
V SG_4311 = default;
V TG_4312 = default;
V SS_4313 = default;
V TS_4314 = default;
V NR_4315 = default;
Tup C_4316 = default;
V SCc_4317 = default;
V SM_4318 = default;
V ringXZ_4319 = default;
V clip_4320 = default;
V bed_4321 = default;
V fr_4322 = default;
V shr_4323 = default;
V PC_4324 = default;
V GSH_4325 = default;
V GT_4326 = default;
V ses_4327 = default;
V top_4328 = default;
V tgr_4329 = default;
V tse_4330 = default;
V nori_4331 = default;
V bedE_4332 = default;
V VG_4333 = default;
V scl_4334 = default;
V LGR_4335 = default;
V limb_4336 = default;
if (_self4296.IsNullish) _self4296 = GlobalV;
R0_4304 = 29D;
YT_4305 = 38.6;
AL_4306 = FdLibm.Asin(0.44);
KF_4307 = (21.5 / 17.8);
rT_4308 = Fn((V _arrowThis4344, int _argc4337, V y_4343, V _a4340, V _a4341, V _a4342, V[] _rest4338) => {
return ((V)((GtN(y_4343, 82D) ? ((System.Math.Sqrt(Max(0D, (36D - ((ToNum(y_4343) - 82D) * (ToNum(y_4343) - 82D))))) + R0_4304) - 6D) : R0_4304)));
}, 1, "", true);
InvokeC(S_4303, "hide", ref _mc4356[518], Fn((V _arrowThis4352, int _argc4345, V q_4351, V _a4348, V _a4349, V _a4350, V[] _rest4346) => {
MC[] _mc4354 = _mc;
IC[] _ic4353 = _ic;
return (GetC(q_4351, "inBody", ref _ic4353[627]) is var _t4355 && !Truthy(_t4355) ? _t4355 : InvokeC(S_4303, "dk", ref _mc4354[517], q_4351));
}, 1, "", true));
ang_4309 = Fn((V _arrowThis4364, int _argc4357, V f_4363, V _a4360, V _a4361, V _a4362, V[] _rest4358) => {
return ((V)(FdLibm.Atan2(FdLibm.Sin(ToNum(f_4363)), FdLibm.Cos(ToNum(f_4363)))));
}, 1, "", true);
face_4310 = Fn((V _arrowThis4373, int _argc4365, V f_4371, V y_4372, V _a4369, V _a4370, V[] _rest4366) => {
return ((((System.Math.Abs(H4374(ToNum(f_4371))) < 0.6) && GtN(y_4372, 52D)) && LtN(y_4372, 75D)) ? V.True : V.False);
}, 2, "", true);
SG_4311 = InvokeC(Array_from(Lit(ref _sh[140], _ln[140], ((V)(300D))), FnTup((V _arrowThis4391, int _argc4383, V __4389, V i_4390, V _a4387, V _a4388, V[] _rest4384) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4390) * 2.31) + 1D))))) * TAU_9))), ((V)(((YT_4305 + 2D) + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4390) * 1.73) + 2D))))) * (84D - YT_4305))))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4390) * 3.1) + 5D))))) * System.Math.PI))));
}, 2, "", true)), "filter", ref _mc4356[519], Fn((V _arrowThis4382, int _argc4375, V g_4381, V _a4378, V _a4379, V _a4380, V[] _rest4376) => {
return (!(Truthy(Call(face_4310, V.Undef, GetI(g_4381, 0), GetI(g_4381, 1)))) ? V.True : V.False);
}, 1, "", true));
TG_4312 = Array_from(Lit(ref _sh[141], _ln[141], ((V)(52D))), FnTup((V _arrowThis4400, int _argc4392, V __4398, V i_4399, V _a4396, V _a4397, V[] _rest4393) => {
return new Tup(((V)((24.3 + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4399) * 1.37) + 7D))))) * 4.2)))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4399) * 2.9) + 3D))))) * TAU_9))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4399) * 4.3) + 1D))))) * System.Math.PI))));
}, 2, "", true));
SS_4313 = InvokeC(Array_from(Lit(ref _sh[142], _ln[142], ((V)(34D))), FnTup((V _arrowThis4417, int _argc4409, V __4415, V i_4416, V _a4413, V _a4414, V[] _rest4410) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4416) * 5.1) + 11D))))) * TAU_9))), ((V)(((YT_4305 + 4D) + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4416) * 2.2) + 9D))))) * (80D - YT_4305))))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4416) * 1.9) + 4D))))) * System.Math.PI))));
}, 2, "", true)), "filter", ref _mc4356[520], Fn((V _arrowThis4408, int _argc4401, V g_4407, V _a4404, V _a4405, V _a4406, V[] _rest4402) => {
return (!(Truthy(Call(face_4310, V.Undef, GetI(g_4407, 0), GetI(g_4407, 1)))) ? V.True : V.False);
}, 1, "", true));
TS_4314 = Array_from(Lit(ref _sh[143], _ln[143], ((V)(10D))), FnTup((V _arrowThis4426, int _argc4418, V __4424, V i_4425, V _a4422, V _a4423, V[] _rest4419) => {
return new Tup(((V)((24.5 + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4425) * 3.3) + 2D))))) * 3.8)))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4425) * 1.1) + 8D))))) * TAU_9))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4425) * 2.7) + 6D))))) * System.Math.PI))));
}, 2, "", true));
NR_4315 = Fn((V _arrowThis4434, int _argc4427, V f_4433, V _a4430, V _a4431, V _a4432, V[] _rest4428) => {
return ((V)((KF_4307 * ((17.8 + (0.8 * FdLibm.Sin(((3D * ToNum(f_4433)) + 1.1)))) + (0.45 * FdLibm.Sin(((5D * ToNum(f_4433)) + 0.3)))))));
}, 1, "", true);
C_4316 = new Tup(((V)(50.5)), ((V)((-1.2))));
SCc_4317 = Fn((V _arrowThis4444, int _argc4435, V a_4441, V b_4442, V c_4443, V _a4440, V[] _rest4436) => {
return ((V)((((KF_4307 * ((ToNum(c_4443) - (ToNum(a_4441) * ToNum(C_4316.Get(0)))) - (ToNum(b_4442) * ToNum(C_4316.Get(1))))) + (ToNum(a_4441) * ToNum(C_4316.Get(0)))) + (ToNum(b_4442) * ToNum(C_4316.Get(1))))));
}, 3, "", true);
SM_4318 = FnTup((V _arrowThis4453, int _argc4445, V x_4451, V z_4452, V _a4449, V _a4450, V[] _rest4446) => {
return new Tup(Add(C_4316.Get(0), ((V)(((ToNum(x_4451) - ToNum(C_4316.Get(0))) * KF_4307)))), Add(C_4316.Get(1), ((V)(((ToNum(z_4452) - ToNum(C_4316.Get(1))) * KF_4307)))));
}, 2, "", true);
ringXZ_4319 = Fn((V _arrowThis4462, int _argc4454, V rf_4460, V n_4461, V _a4458, V _a4459, V[] _rest4455) => {
return Array_from(Lit(ref _sh[144], _ln[144], n_4461), FnTup((V _arrowThis4471, int _argc4463, V __4469, V k_4470, V _a4467, V _a4468, V[] _rest4464) => {
double f_4472 = 0;
f_4472 = ((ToNum(k_4470) / ToNum(n_4461)) * TAU_9);
return new Tup(Add(C_4316.Get(0), ((V)((ToNum(Call(rf_4460, V.Undef, ((V)(f_4472)))) * FdLibm.Sin(f_4472))))), Add(C_4316.Get(1), ((V)((ToNum(Call(rf_4460, V.Undef, ((V)(f_4472)))) * FdLibm.Cos(f_4472))))));
return default;
}, 2, "", true));
}, 2, "", true);
clip_4320 = Fn((V _arrowThis4483, int _argc4473, V Q_4479, V a_4480, V b_4481, V c_4482, V[] _rest4474) => {
MC[] _mc4491 = _mc;
V o_4484 = default;
o_4484 = Arr();
{
double i_4485 = 0;
i_4485 = 0D;
while (true) {
if (!(Lt(((V)(i_4485)), GetLen(Q_4479)))) break;
V p_4487 = default;
V q_4488 = default;
double s1_4489 = 0;
double s2_4490 = 0;
p_4487 = GetIdx(Q_4479, i_4485);
q_4488 = GetIdx(Q_4479, ((i_4485 + 1D) % ToNum(GetLen(Q_4479))));
s1_4489 = (((ToNum(a_4480) * ToNum(GetI(p_4487, 0))) + (ToNum(b_4481) * ToNum(GetI(p_4487, 1)))) - ToNum(c_4482));
s2_4490 = (((ToNum(a_4480) * ToNum(GetI(q_4488, 0))) + (ToNum(b_4481) * ToNum(GetI(q_4488, 1)))) - ToNum(c_4482));
if ((s1_4489 <= 0D)) {
PushC(o_4484, ref _mc4491[521], p_4487);
}
if (((s1_4489 * s2_4490) < 0D)) {
double t_4492 = 0;
t_4492 = (s1_4489 / (s1_4489 - s2_4490));
PushC(o_4484, ref _mc4491[522], Arr(Add(GetI(p_4487, 0), ((V)(((ToNum(GetI(q_4488, 0)) - ToNum(GetI(p_4487, 0))) * t_4492)))), Add(GetI(p_4487, 1), ((V)(((ToNum(GetI(q_4488, 1)) - ToNum(GetI(p_4487, 1))) * t_4492))))));
}
i_4485++;
}
}
return o_4484;
return default;
}, 4, "", true);
bed_4321 = Call(ringXZ_4319, V.Undef, Fn((V _arrowThis4500, int _argc4493, V f_4499, V _a4496, V _a4497, V _a4498, V[] _rest4494) => {
return ((V)((ToNum(Call(NR_4315, V.Undef, f_4499)) - 0.7)));
}, 1, "", true), ((V)(64D)));
fr_4322 = Call(clip_4320, V.Undef, bed_4321, ((V)((-0.08))), ((V)((-1D))), Call(SCc_4317, V.Undef, ((V)((-0.08))), ((V)((-1D))), ((V)((-(3.8 + 4D))))));
shr_4323 = Fn((V _arrowThis4509, int _argc4501, V Q_4507, V k_4508, V _a4505, V _a4506, V[] _rest4502) => {
MC[] _mc4521 = _mc;
double cx_4510 = 0;
double cz_4511 = 0;
cx_4510 = (ToNum(InvokeC(Q_4507, "reduce", ref _mc4521[523], Fn((V _arrowThis4520, int _argc4512, V s_4518, V p_4519, V _a4516, V _a4517, V[] _rest4513) => {
return Add(s_4518, GetI(p_4519, 0));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(Q_4507)));
cz_4511 = (ToNum(InvokeC(Q_4507, "reduce", ref _mc4521[524], Fn((V _arrowThis4530, int _argc4522, V s_4528, V p_4529, V _a4526, V _a4527, V[] _rest4523) => {
return Add(s_4528, GetI(p_4529, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(Q_4507)));
return InvokeC(Q_4507, "map", ref _mc4521[525], FnTup((V _arrowThis4538, int _argc4531, V p_4537, V _a4534, V _a4535, V _a4536, V[] _rest4532) => {
return new Tup(((V)((cx_4510 + ((ToNum(GetI(p_4537, 0)) - cx_4510) * ToNum(k_4508))))), ((V)((cz_4511 + ((ToNum(GetI(p_4537, 1)) - cz_4511) * ToNum(k_4508))))));
}, 1, "", true));
return default;
}, 2, "", true);
PC_4324 = Arr(Lit(ref _sh[145], _ln[145], ((V)("s")), Call(clip_4320, V.Undef, bed_4321, ((V)(0.08)), ((V)(1D)), Call(SCc_4317, V.Undef, ((V)(0.08)), ((V)(1D)), ((V)((2.6 + 4D))))), ((V)(2.2)), ((V)("#d9542a")), InvokeC(S_4303, "rgrad", ref _mc4356[526], ((V)("mks")), Arr(Arr(((V)(0D)), ((V)("#ffb894"))), Arr(((V)(0.6)), ((V)("#ff7c4a"))), Arr(((V)(1D)), ((V)("#e65a2c")))))), Lit(ref _sh[146], _ln[146], ((V)("a")), Call(clip_4320, V.Undef, fr_4322, ((V)(1D)), ((V)((-0.3))), Call(SCc_4317, V.Undef, ((V)(1D)), ((V)((-0.3))), ((V)((54.8 - 2.7))))), ((V)(1.7)), ((V)("#5e8e30")), InvokeC(S_4303, "rgrad", ref _mc4356[527], ((V)("mka")), Arr(Arr(((V)(0D)), ((V)("#f8f4ba"))), Arr(((V)(0.6)), ((V)("#e6e690"))), Arr(((V)(1D)), ((V)("#b4c862"))))), ((V)("#eef0b0")), ((V)(0.55)), ((V)(0.8))), Lit(ref _sh[147], _ln[147], ((V)("k")), Call(clip_4320, V.Undef, fr_4322, ((V)((-1D))), ((V)(0.3)), Call(SCc_4317, V.Undef, ((V)((-1D))), ((V)(0.3)), ((V)((-(56.2 - 2.7)))))), ((V)(1.4)), ((V)("#2e6a22")), InvokeC(S_4303, "rgrad", ref _mc4356[528], ((V)("mkk")), Arr(Arr(((V)(0D)), ((V)("#b6ea80"))), Arr(((V)(0.6)), ((V)("#86cc52"))), Arr(((V)(1D)), ((V)("#4f9a2e"))))), ((V)("#e2f6c0")), ((V)(0.5)), ((V)(0.85))));
GSH_4325 = InvokeC(S_4303, "path", ref _mc4356[529], Lit(ref _sh[148], _ln[148], ((V)("#d6ccb7")), ((V)(0.75))));
GT_4326 = Arr(InvokeC(S_4303, "path", ref _mc4356[530], Lit(ref _sh[149], _ln[149], ((V)("#ffffff")), ((V)("#cfc5b0")), ((V)(0.26)))), InvokeC(S_4303, "path", ref _mc4356[531], Lit(ref _sh[150], _ln[150], ((V)("#fbf9f4")), ((V)("#cfc5b0")), ((V)(0.26)))), InvokeC(S_4303, "path", ref _mc4356[532], Lit(ref _sh[151], _ln[151], ((V)("#efeae0")), ((V)("#c4b9a2")), ((V)(0.26)))));
ses_4327 = InvokeC(S_4303, "path", ref _mc4356[533], Lit(ref _sh[152], _ln[152], ((V)("#e6c682")), ((V)("#b48a42")), ((V)(0.24))));
top_4328 = InvokeC(S_4303, "path", ref _mc4356[535], Lit(ref _sh[154], _ln[154], InvokeC(S_4303, "rgrad", ref _mc4356[534], ((V)("mkt")), Arr(Arr(((V)(0D)), ((V)("#fdfbf7"))), Arr(((V)(0.6)), ((V)("#f3efe6"))), Arr(((V)(1D)), ((V)("#ddd5c4")))), Lit(ref _sh[153], _ln[153], ((V)("45%")), ((V)("40%")), ((V)("65%"))))));
tgr_4329 = InvokeC(S_4303, "path", ref _mc4356[536], Lit(ref _sh[155], _ln[155], ((V)("#ffffff")), ((V)("#cfc5b0")), ((V)(0.26))));
tse_4330 = InvokeC(S_4303, "path", ref _mc4356[537], Lit(ref _sh[156], _ln[156], ((V)("#e6c682")), ((V)("#b48a42")), ((V)(0.22))));
nori_4331 = InvokeC(S_4303, "path", ref _mc4356[538], Lit(ref _sh[157], _ln[157], ((V)("#1f3326"))));
bedE_4332 = InvokeC(S_4303, "path", ref _mc4356[539], Lit(ref _sh[158], _ln[158], ((V)("#f1ece0"))));
VG_4333 = InvokeC(S_4303, "g", ref _mc4356[540]);
scl_4334 = InvokeC(S_4303, "clip", ref _mc4356[541], ((V)("mksc")));
InvokeC(PC_4324, "forEach", ref _mc4356[542], Fn((V _arrowThis4547, int _argc4539, V p_4545, V i_4546, V _a4543, V _a4544, V[] _rest4540) => {
IC[] _ic4548 = _ic;
SetC(p_4545, "id", ((V)(JsStrBuf.Begin().S("v").V(i_4546).End())), ref _ic4548[628]);
SetC(p_4545, "sdE", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[159], _ln[159], GetC(p_4545, "sd", ref _ic4548[629])), VG_4333), ref _ic4548[630]);
SetC(p_4545, "e", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[160], _ln[160], GetC(p_4545, "top", ref _ic4548[631])), VG_4333), ref _ic4548[632]);
SetC(p_4545, "ex", (SEqS(GetC(p_4545, "n", ref _ic4548[636]), "s") ? Call(Fn((V _arrowThis4555, int _argc4549, V _a4551, V _a4552, V _a4553, V _a4554, V[] _rest4550) => {
IC[] _ic4557 = _ic;
V g_4556 = default;
g_4556 = Call(el_14, V.Undef, ((V)("g")), Lit(ref _sh[161], _ln[161], GetC(scl_4334, "url", ref _ic4557[633])), VG_4333);
Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[162], _ln[162], ((V)("none")), ((V)("#ffe6d6")), ((V)(2.1)), ((V)("round")), ((V)(0.6))), g_4556);
return g_4556;
return default;
}, 0, "", true), V.Undef) : Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[163], _ln[163], GetC(p_4545, "in", ref _ic4548[634]), GetC(p_4545, "io", ref _ic4548[635])), VG_4333)), ref _ic4548[637]);
SetC(p_4545, "QI", (Truthy(GetC(p_4545, "ik", ref _ic4548[640])) ? Call(shr_4323, V.Undef, GetC(p_4545, "Q", ref _ic4548[638]), GetC(p_4545, "ik", ref _ic4548[639])) : V.Null), ref _ic4548[641]);
return default;
}, 2, "", true));
LGR_4335 = Array_from(Lit(ref _sh[164], _ln[164], ((V)(9D))), FnTup((V _arrowThis4566, int _argc4558, V __4564, V i_4565, V _a4562, V _a4563, V[] _rest4559) => {
return new Tup(((V)((0.22 + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4565) * 2.7) + 1D))))) * 0.62)))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4565) * 1.9) + 3D))))) * TAU_9))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4565) * 3.3) + 2D))))) * System.Math.PI))));
}, 2, "", true));
limb_4336 = Fn((V _arrowThis4580, int _argc4567, V q_4573, V kind_4574, V c_4575, V ax_4576, V[] _rest4568) => {
MC[] _mc4657 = _mc;
IC[] _ic4587 = _ic;
V S3_4581 = default;
V P2_4582 = default;
V NZ_4583 = default;
double RA_4584 = 0;
JsStrBuf dg_4585 = null;
JsStrBuf ds_4586 = null;
V E_4577 = default;
V R_4578 = default;
V glob_4579 = default;
E_4577 = (_argc4567 > 4 ? _rest4568[0] : V.Undef);
R_4578 = (_argc4567 > 5 ? _rest4568[1] : V.Undef);
glob_4579 = (_argc4567 > 6 ? _rest4568[2] : V.Undef);
if (!(Truthy(GetC(q_4573, "dec", ref _ic4587[642])))) {
SetC(q_4573, "dec", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, GetC(GetC(q_4573, "e", ref _ic4587[643]), "parentNode", ref _ic4587[644]), GetC(GetC(q_4573, "e", ref _ic4587[645]), "nextSibling", ref _ic4587[646])), ref _ic4587[647]);
SetC(q_4573, "dG", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[165], _ln[165], ((V)("#ffffff")), ((V)("#cfc5b0")), ((V)(0.24))), GetC(q_4573, "dec", ref _ic4587[648])), ref _ic4587[649]);
SetC(q_4573, "dS", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[166], _ln[166], ((V)("#e6c682")), ((V)("#b48a42")), ((V)(0.22))), GetC(q_4573, "dec", ref _ic4587[650])), ref _ic4587[651]);
}
S3_4581 = FnTup((V _arrowThis4596, int _argc4588, V th_4594, V f_4595, V _a4592, V _a4593, V[] _rest4589) => {
return new Tup(((V)((FdLibm.Sin(ToNum(th_4594)) * FdLibm.Sin(ToNum(f_4595))))), ((V)((-FdLibm.Cos(ToNum(th_4594))))), ((V)((FdLibm.Sin(ToNum(th_4594)) * FdLibm.Cos(ToNum(f_4595))))));
}, 2, "", true);
P2_4582 = Fn((V _arrowThis4604, int _argc4597, V s_4603, V _a4600, V _a4601, V _a4602, V[] _rest4598) => {
return Call(glob_4579, V.Undef, Add(Add(Add(GetI(c_4575, 0), ((V)((ToNum(GetI(s_4603, 0)) * ToNum(GetI(GetI(ax_4576, 0), 0)))))), ((V)((ToNum(GetI(s_4603, 1)) * ToNum(GetI(GetI(ax_4576, 1), 0)))))), ((V)((ToNum(GetI(s_4603, 2)) * ToNum(GetI(GetI(ax_4576, 2), 0)))))), Add(Add(Add(GetI(c_4575, 1), ((V)((ToNum(GetI(s_4603, 0)) * ToNum(GetI(GetI(ax_4576, 0), 1)))))), ((V)((ToNum(GetI(s_4603, 1)) * ToNum(GetI(GetI(ax_4576, 1), 1)))))), ((V)((ToNum(GetI(s_4603, 2)) * ToNum(GetI(GetI(ax_4576, 2), 1)))))));
}, 1, "", true);
NZ_4583 = Fn((V _arrowThis4612, int _argc4605, V s_4611, V _a4608, V _a4609, V _a4610, V[] _rest4606) => {
double n0_4613 = 0;
double n1_4614 = 0;
double n2_4615 = 0;
n0_4613 = 0D;
n1_4614 = 0D;
n2_4615 = 0D;
{
double i_4616 = 0;
i_4616 = 0D;
while (true) {
if (!((i_4616 < 3D))) break;
double k_4618 = 0;
k_4618 = (ToNum(GetIdx(s_4611, i_4616)) / ToNum(GetIdx(R_4578, i_4616)));
n0_4613 = (n0_4613 + (k_4618 * ToNum(GetI(GetIdx(E_4577, i_4616), 0))));
n1_4614 = (n1_4614 + (k_4618 * ToNum(GetI(GetIdx(E_4577, i_4616), 1))));
n2_4615 = (n2_4615 + (k_4618 * ToNum(GetI(GetIdx(E_4577, i_4616), 2))));
i_4616++;
}
}
return ((V)((n2_4615 / ToNum((((V)(Hypot(n0_4613, n1_4614, n2_4615))) is var _t4619 && Truthy(_t4619) ? _t4619 : ((V)(1D)))))));
return default;
}, 1, "", true);
RA_4584 = (ToNum(Add(Add(GetI(R_4578, 0), GetI(R_4578, 1)), GetI(R_4578, 2))) / 3D);
dg_4585 = new JsStrBuf("");
ds_4586 = new JsStrBuf("");
InvokeC(LGR_4335, "forEach", ref _mc4657[545], Fn((V _arrowThis4634, int _argc4620, V _a4622, V i_4626, V _a4624, V _a4625, V[] _rest4621) => {
MC[] _mc4656 = _mc;
double T_4635 = 0;
V s_4636 = default;
V e1_4637 = default;
V e2_4638 = default;
Tup sz_4639 = default;
V Q_4640 = default;
V th_4629 = default;
V f_4631 = default;
V o_4633 = default;
{ V _t4627 = ListOf(_a4622);
{ V _t4628 = GetIdx(_t4627, 0D);
th_4629 = _t4628; }
{ V _t4630 = GetIdx(_t4627, 1D);
f_4631 = _t4630; }
{ V _t4632 = GetIdx(_t4627, 2D);
o_4633 = _t4632; }
}
T_4635 = (ToNum(th_4629) * System.Math.PI);
s_4636 = Call(S3_4581, V.Undef, ((V)(T_4635)), f_4631);
if (LtN(Call(NZ_4583, V.Undef, s_4636), 0.15)) {
return default;
}
e1_4637 = Arr(((V)(FdLibm.Cos(ToNum(f_4631)))), ((V)(0D)), ((V)((-FdLibm.Sin(ToNum(f_4631))))));
e2_4638 = Arr(((V)((FdLibm.Cos(T_4635) * FdLibm.Sin(ToNum(f_4631))))), ((V)(FdLibm.Sin(T_4635))), ((V)((FdLibm.Cos(T_4635) * FdLibm.Cos(ToNum(f_4631))))));
sz_4639 = (SEqN(i_4626, 4D) ? new Tup(((V)(1.1)), ((V)(0.55))) : new Tup(((V)(1.5)), ((V)(0.72))));
Q_4640 = Arr();
{
double k_4641 = 0;
k_4641 = 0D;
while (true) {
if (!((k_4641 < 8D))) break;
double t_4643 = 0;
double a_4644 = 0;
double b_4645 = 0;
double ca_4646 = 0;
double sa_4647 = 0;
t_4643 = ((k_4641 / 8D) * TAU_9);
a_4644 = ((ToNum(sz_4639.Get(0)) / RA_4584) * FdLibm.Cos(t_4643));
b_4645 = ((ToNum(sz_4639.Get(1)) / RA_4584) * FdLibm.Sin(t_4643));
ca_4646 = FdLibm.Cos(ToNum(o_4633));
sa_4647 = FdLibm.Sin(ToNum(o_4633));
PushC(Q_4640, ref _mc4656[544], Call(P2_4582, V.Undef, InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc4656[543], Fn((V _arrowThis4655, int _argc4648, V j_4654, V _a4651, V _a4652, V _a4653, V[] _rest4649) => {
return ((V)((((ToNum(GetK(s_4636, j_4654)) * 1.04) + (((ToNum(GetK(e1_4637, j_4654)) * ca_4646) + (ToNum(GetK(e2_4638, j_4654)) * sa_4647)) * a_4644)) + ((((-ToNum(GetK(e1_4637, j_4654))) * sa_4647) + (ToNum(GetK(e2_4638, j_4654)) * ca_4646)) * b_4645))));
}, 1, "", true))));
k_4641++;
}
}
if (SEqN(i_4626, 4D)) {
ds_4586.V(Call(polyW_18, V.Undef, Q_4640));
} else {
dg_4585.V(Call(polyW_18, V.Undef, Q_4640));
}
return default;
}, 2, "", true));
Call(SA_31, V.Undef, GetC(q_4573, "dG", ref _ic4587[652]), ((V)("d")), (((V)(dg_4585.Str)) is var _t4658 && Truthy(_t4658) ? _t4658 : ((V)("M0 0"))));
Call(SA_31, V.Undef, GetC(q_4573, "dS", ref _ic4587[653]), ((V)("d")), (((V)(ds_4586.Str)) is var _t4659 && Truthy(_t4659) ? _t4659 : ((V)("M0 0"))));
return default;
}, 7, "", true);
return Lit(ref _sh[167], _ln[167], ((V)(R0_4304)), ((V)(YT_4305)), ((V)(AL_4306)), rT_4308, SM_4318, SG_4311, TG_4312, SS_4313, TS_4314, GT_4326, GSH_4325, ses_4327, top_4328, tgr_4329, tse_4330, nori_4331, bedE_4332, VG_4333, PC_4324, scl_4334, Call(ringXZ_4319, V.Undef, Fn((V _arrowThis4667, int _argc4660, V f_4666, V _a4663, V _a4664, V _a4665, V[] _rest4661) => {
return Add(Call(NR_4315, V.Undef, f_4666), ((V)(0.85)));
}, 1, "", true), ((V)(64D))), Call(ringXZ_4319, V.Undef, NR_4315, ((V)(64D))), limb_4336, ((V)(29D)), ((V)(36D)), ((V)(86D)), Fn((V _arrowThis4676, int _argc4668, V dx_4674, V dy_4675, V _a4672, V _a4673, V[] _rest4669) => {
IC[] _ic4678 = _ic;
V r_4677 = default;
r_4677 = Call(rT_4308, V.Undef, Add(GetC(S_4303, "HY", ref _ic4678[654]), dy_4675));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_4677) * ToNum(r_4677)) - (ToNum(dx_4674) * ToNum(dx_4674))))) + 0.3)));
return default;
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self4679, int _argc4680, V B_4686, V D_4687, V _a4684, V _a4685, V[] _rest4681) => {
MC[] _mc4711 = _mc;
IC[] _ic4710 = _ic;
V set_4688 = default;
V W_4689 = default;
V P_4690 = default;
V rT_4691 = default;
V veg_4692 = default;
V YT_4693 = default;
V hp_4694 = default;
V ovalQ_4695 = default;
V oval_4696 = default;
V g3_4697 = default;
JsStrBuf gs_4698 = null;
double dx_4699 = 0;
double dy_4700 = 0;
JsStrBuf sd_4701 = null;
V ring_4702 = default;
V TP_4703 = default;
JsStrBuf tg_4704 = null;
JsStrBuf ts_4705 = null;
V L_4706 = default;
V ord_4707 = default;
if (_self4679.IsNullish) _self4679 = GlobalV;
{ V _t4708 = D_4687;
if (_t4708.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4708));
{ V _t4709 = Get(_t4708, "set");
set_4688 = _t4709; } }
W_4689 = Call(tiltW_51, V.Undef, D_4687, GetC(B_4686, "AL", ref _ic4710[655]), ((V)(60D)), GetC(B_4686, "R0", ref _ic4710[656]));
P_4690 = GetC(W_4689, "P", ref _ic4710[657]);
rT_4691 = GetC(B_4686, "rT", ref _ic4710[658]);
veg_4692 = Call(clamp_12, V.Undef, InvokeC(D_4687, "bv", ref _mc4711[547], ((V)("veg"))), ((V)(0D)), ((V)(1.3)));
YT_4693 = GetC(B_4686, "YT", ref _ic4710[659]);
hp_4694 = Arr();
{
double i_4712 = 0;
i_4712 = 0D;
while (true) {
if (!((i_4712 <= 14D))) break;
V y_4714 = default;
V r_4715 = default;
y_4714 = Add(YT_4693, ((V)((((88D - ToNum(YT_4693)) * i_4712) / 14D))));
r_4715 = Call(rT_4691, V.Undef, y_4714);
{
double k_4716 = 0;
k_4716 = 0D;
while (true) {
if (!((k_4716 < 24D))) break;
double f_4718 = 0;
f_4718 = ((k_4716 / 24D) * TAU_9);
PushC(hp_4694, ref _mc4711[548], Call(P_4690, V.Undef, ((V)((50D + (ToNum(r_4715) * FdLibm.Sin(f_4718))))), y_4714, ((V)((ToNum(r_4715) * FdLibm.Cos(f_4718))))));
k_4716++;
}
}
i_4712++;
}
}
SetC(B_4686, "d", InvokeC(D_4687, "hull", ref _mc4711[549], hp_4694), ref _ic4710[660]);
ovalQ_4695 = Fn((V _arrowThis4731, int _argc4719, V c_4725, V u_4726, V v_4727, V a_4728, V[] _rest4720) => {
MC[] _mc4740 = _mc;
double ca_4732 = 0;
double sa_4733 = 0;
V Q_4734 = default;
V b_4729 = default;
V o_4730 = default;
b_4729 = (_argc4719 > 4 ? _rest4720[0] : V.Undef);
o_4730 = (_argc4719 > 5 ? _rest4720[1] : V.Undef);
ca_4732 = FdLibm.Cos(ToNum(o_4730));
sa_4733 = FdLibm.Sin(ToNum(o_4730));
Q_4734 = Arr();
{
double k_4735 = 0;
k_4735 = 0D;
while (true) {
if (!((k_4735 < 8D))) break;
double t_4737 = 0;
double A_4738 = 0;
double Bb_4739 = 0;
t_4737 = ((k_4735 / 8D) * TAU_9);
A_4738 = (ToNum(a_4728) * FdLibm.Cos(t_4737));
Bb_4739 = (ToNum(b_4729) * FdLibm.Sin(t_4737));
PushC(Q_4734, ref _mc4740[550], Call(P_4690, V.Undef, Add(Add(GetI(c_4725, 0), ((V)((((ToNum(GetI(u_4726, 0)) * ca_4732) + (ToNum(GetI(v_4727, 0)) * sa_4733)) * A_4738)))), ((V)(((((-ToNum(GetI(u_4726, 0))) * sa_4733) + (ToNum(GetI(v_4727, 0)) * ca_4732)) * Bb_4739)))), Add(Add(GetI(c_4725, 1), ((V)((((ToNum(GetI(u_4726, 1)) * ca_4732) + (ToNum(GetI(v_4727, 1)) * sa_4733)) * A_4738)))), ((V)(((((-ToNum(GetI(u_4726, 1))) * sa_4733) + (ToNum(GetI(v_4727, 1)) * ca_4732)) * Bb_4739)))), Add(Add(GetI(c_4725, 2), ((V)((((ToNum(GetI(u_4726, 2)) * ca_4732) + (ToNum(GetI(v_4727, 2)) * sa_4733)) * A_4738)))), ((V)(((((-ToNum(GetI(u_4726, 2))) * sa_4733) + (ToNum(GetI(v_4727, 2)) * ca_4732)) * Bb_4739))))));
k_4735++;
}
}
return Q_4734;
return default;
}, 6, "", true);
oval_4696 = Fn((V _arrowThis4753, int _argc4741, V c_4747, V u_4748, V v_4749, V a_4750, V[] _rest4742) => {
V b_4751 = default;
V o_4752 = default;
b_4751 = (_argc4741 > 4 ? _rest4742[0] : V.Undef);
o_4752 = (_argc4741 > 5 ? _rest4742[1] : V.Undef);
return Call(polyW_18, V.Undef, Call(ovalQ_4695, V.Undef, c_4747, u_4748, v_4749, a_4750, b_4751, o_4752));
}, 6, "", true);
g3_4697 = Arr(((V)("")), ((V)("")), ((V)("")));
gs_4698 = new JsStrBuf("");
dx_4699 = (0.32 * ToNum(GetC(D_4687, "kS", ref _ic4710[661])));
dy_4700 = (0.42 * ToNum(GetC(D_4687, "kS", ref _ic4710[662])));
InvokeC(GetC(B_4686, "SG", ref _ic4710[665]), "forEach", ref _mc4711[552], Fn((V _arrowThis4767, int _argc4754, V _a4756, V _a4757, V _a4758, V _a4759, V[] _rest4755) => {
MC[] _mc4786 = _mc;
IC[] _ic4777 = _ic;
double sf_4768 = 0;
double cf_4769 = 0;
V r_4770 = default;
V c_4771 = default;
V fz_4772 = default;
Tup p0_4773 = default;
Tup p1_4774 = default;
double b_4775 = 0;
V Q_4776 = default;
V f_4762 = default;
V y_4764 = default;
V o_4766 = default;
{ V _t4760 = ListOf(_a4756);
{ V _t4761 = GetIdx(_t4760, 0D);
f_4762 = _t4761; }
{ V _t4763 = GetIdx(_t4760, 1D);
y_4764 = _t4763; }
{ V _t4765 = GetIdx(_t4760, 2D);
o_4766 = _t4765; }
}
sf_4768 = FdLibm.Sin(ToNum(f_4762));
cf_4769 = FdLibm.Cos(ToNum(f_4762));
r_4770 = Add(Call(rT_4691, V.Undef, y_4764), ((V)(0.55)));
c_4771 = Arr(((V)((50D + (ToNum(r_4770) * sf_4768)))), y_4764, ((V)((ToNum(r_4770) * cf_4769))));
fz_4772 = Invoke(W_4689, "F", GetI(c_4771, 0), GetI(c_4771, 1), GetI(c_4771, 2), ((V)(sf_4768)), ((V)(0D)), ((V)(cf_4769)));
if (LtN(fz_4772, 0.02)) {
return default;
}
p0_4773 = CallT(P_4690, V.Undef, GetI(c_4771, 0), GetI(c_4771, 1), GetI(c_4771, 2));
p1_4774 = CallT(P_4690, V.Undef, Add(GetI(c_4771, 0), ((V)(sf_4768))), GetI(c_4771, 1), Add(GetI(c_4771, 2), ((V)(cf_4769))));
b_4775 = (((((ToNum(p1_4774.Get(0)) - ToNum(p0_4773.Get(0))) / ToNum(GetC(D_4687, "kS", ref _ic4777[663]))) * ToNum(GetI(LV_27, 0))) + (((ToNum(p1_4774.Get(1)) - ToNum(p0_4773.Get(1))) / ToNum(GetC(D_4687, "kS", ref _ic4777[664]))) * ToNum(GetI(LV_27, 1)))) + (ToNum(fz_4772) * ToNum(GetI(LV_27, 2))));
Q_4776 = Call(ovalQ_4695, V.Undef, c_4771, Arr(((V)(cf_4769)), ((V)(0D)), ((V)((-sf_4768)))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)(1.85)), ((V)(0.88)), o_4766);
OpSetK(g3_4697, ((V)(((b_4775 > 0.45) ? 0D : ((b_4775 > 0.12) ? 1D : 2D)))), 0, Call(polyW_18, V.Undef, Q_4776));
gs_4698.V(Call(polyW_18, V.Undef, InvokeC(Q_4776, "map", ref _mc4786[551], FnTup((V _arrowThis4785, int _argc4778, V q_4784, V _a4781, V _a4782, V _a4783, V[] _rest4779) => {
return new Tup(Add(GetI(q_4784, 0), ((V)(dx_4699))), Add(GetI(q_4784, 1), ((V)(dy_4700))));
}, 1, "", true))));
return default;
}, 1, "", true));
InvokeC(GetC(B_4686, "GT", ref _ic4710[666]), "forEach", ref _mc4711[553], Fn((V _arrowThis4795, int _argc4787, V e_4793, V i_4794, V _a4791, V _a4792, V[] _rest4788) => {
return Call(set_4688, V.Undef, e_4793, ((V)("d")), (GetK(g3_4697, i_4794) is var _t4796 && Truthy(_t4796) ? _t4796 : ((V)("M0 0"))));
}, 2, "", true));
Call(set_4688, V.Undef, GetC(B_4686, "GSH", ref _ic4710[667]), ((V)("d")), (((V)(gs_4698.Str)) is var _t4797 && Truthy(_t4797) ? _t4797 : ((V)("M0 0"))));
sd_4701 = new JsStrBuf("");
InvokeC(GetC(B_4686, "SS", ref _ic4710[668]), "forEach", ref _mc4711[554], Fn((V _arrowThis4811, int _argc4798, V _a4800, V _a4801, V _a4802, V _a4803, V[] _rest4799) => {
double sf_4812 = 0;
double cf_4813 = 0;
V r_4814 = default;
V c_4815 = default;
V f_4806 = default;
V y_4808 = default;
V o_4810 = default;
{ V _t4804 = ListOf(_a4800);
{ V _t4805 = GetIdx(_t4804, 0D);
f_4806 = _t4805; }
{ V _t4807 = GetIdx(_t4804, 1D);
y_4808 = _t4807; }
{ V _t4809 = GetIdx(_t4804, 2D);
o_4810 = _t4809; }
}
sf_4812 = FdLibm.Sin(ToNum(f_4806));
cf_4813 = FdLibm.Cos(ToNum(f_4806));
r_4814 = Add(Call(rT_4691, V.Undef, y_4808), ((V)(0.5)));
c_4815 = Arr(((V)((50D + (ToNum(r_4814) * sf_4812)))), y_4808, ((V)((ToNum(r_4814) * cf_4813))));
if (LtN(Invoke(W_4689, "F", GetI(c_4815, 0), GetI(c_4815, 1), GetI(c_4815, 2), ((V)(sf_4812)), ((V)(0D)), ((V)(cf_4813))), 0.06)) {
return default;
}
sd_4701.V(Call(oval_4696, V.Undef, c_4815, Arr(((V)(cf_4813)), ((V)(0D)), ((V)((-sf_4812)))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)(1.15)), ((V)(0.55)), o_4810));
return default;
}, 1, "", true));
Call(set_4688, V.Undef, GetC(B_4686, "ses", ref _ic4710[669]), ((V)("d")), (((V)(sd_4701.Str)) is var _t4816 && Truthy(_t4816) ? _t4816 : ((V)("M0 0"))));
ring_4702 = Fn((V _arrowThis4826, int _argc4817, V r_4823, V y_4824, V n_4825, V _a4822, V[] _rest4818) => {
return Array_from(Lit(ref _sh[168], _ln[168], n_4825), Fn((V _arrowThis4835, int _argc4827, V __4833, V k_4834, V _a4831, V _a4832, V[] _rest4828) => {
double f_4836 = 0;
f_4836 = ((ToNum(k_4834) / ToNum(n_4825)) * TAU_9);
return Call(P_4690, V.Undef, ((V)((50D + (ToNum(r_4823) * FdLibm.Sin(f_4836))))), y_4824, ((V)((ToNum(r_4823) * FdLibm.Cos(f_4836)))));
return default;
}, 2, "", true));
}, 3, "", true);
Call(set_4688, V.Undef, GetC(B_4686, "top", ref _ic4710[670]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_4702, V.Undef, GetC(B_4686, "R0", ref _ic4710[671]), YT_4693, ((V)(48D)))));
TP_4703 = Fn((V _arrowThis4846, int _argc4837, V x_4843, V z_4844, V h_4845, V _a4842, V[] _rest4838) => {
return Call(P_4690, V.Undef, x_4843, ((V)((ToNum(YT_4693) - ToNum((h_4845 is var _t4847 && Truthy(_t4847) ? _t4847 : ((V)(0D))))))), z_4844);
}, 3, "", true);
tg_4704 = new JsStrBuf("");
ts_4705 = new JsStrBuf("");
InvokeC(GetC(B_4686, "TG", ref _ic4710[672]), "forEach", ref _mc4711[555], Fn((V _arrowThis4861, int _argc4848, V _a4850, V _a4851, V _a4852, V _a4853, V[] _rest4849) => {
V r_4856 = default;
V f_4858 = default;
V o_4860 = default;
{ V _t4854 = ListOf(_a4850);
{ V _t4855 = GetIdx(_t4854, 0D);
r_4856 = _t4855; }
{ V _t4857 = GetIdx(_t4854, 1D);
f_4858 = _t4857; }
{ V _t4859 = GetIdx(_t4854, 2D);
o_4860 = _t4859; }
}
tg_4704.V(Call(oval_4696, V.Undef, Arr(((V)((50D + (ToNum(r_4856) * FdLibm.Sin(ToNum(f_4858)))))), ((V)((ToNum(YT_4693) - 0.12))), ((V)((ToNum(r_4856) * FdLibm.Cos(ToNum(f_4858)))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(1.65)), ((V)(0.8)), o_4860));
return default;
}, 1, "", true));
InvokeC(GetC(B_4686, "TS", ref _ic4710[673]), "forEach", ref _mc4711[556], Fn((V _arrowThis4875, int _argc4862, V _a4864, V _a4865, V _a4866, V _a4867, V[] _rest4863) => {
V r_4870 = default;
V f_4872 = default;
V o_4874 = default;
{ V _t4868 = ListOf(_a4864);
{ V _t4869 = GetIdx(_t4868, 0D);
r_4870 = _t4869; }
{ V _t4871 = GetIdx(_t4868, 1D);
f_4872 = _t4871; }
{ V _t4873 = GetIdx(_t4868, 2D);
o_4874 = _t4873; }
}
ts_4705.V(Call(oval_4696, V.Undef, Arr(((V)((50D + (ToNum(r_4870) * FdLibm.Sin(ToNum(f_4872)))))), ((V)((ToNum(YT_4693) - 0.14))), ((V)((ToNum(r_4870) * FdLibm.Cos(ToNum(f_4872)))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(1.15)), ((V)(0.55)), o_4874));
return default;
}, 1, "", true));
Call(set_4688, V.Undef, GetC(B_4686, "tgr", ref _ic4710[674]), ((V)("d")), ((V)(tg_4704.Str)));
Call(set_4688, V.Undef, GetC(B_4686, "tse", ref _ic4710[675]), ((V)("d")), ((V)(ts_4705.Str)));
Call(set_4688, V.Undef, GetC(B_4686, "nori", ref _ic4710[676]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(B_4686, "NO", ref _ic4710[677]), "map", ref _mc4711[557], Fn((V _arrowThis4887, int _argc4876, V _a4878, V _a4879, V _a4880, V _a4881, V[] _rest4877) => {
V x_4884 = default;
V z_4886 = default;
{ V _t4882 = ListOf(_a4878);
{ V _t4883 = GetIdx(_t4882, 0D);
x_4884 = _t4883; }
{ V _t4885 = GetIdx(_t4882, 1D);
z_4886 = _t4885; }
}
return Call(TP_4703, V.Undef, x_4884, z_4886, ((V)(0.05)));
}, 1, "", true))));
Call(set_4688, V.Undef, GetC(B_4686, "bedE", ref _ic4710[678]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(B_4686, "BD", ref _ic4710[679]), "map", ref _mc4711[558], Fn((V _arrowThis4899, int _argc4888, V _a4890, V _a4891, V _a4892, V _a4893, V[] _rest4889) => {
V x_4896 = default;
V z_4898 = default;
{ V _t4894 = ListOf(_a4890);
{ V _t4895 = GetIdx(_t4894, 0D);
x_4896 = _t4895; }
{ V _t4897 = GetIdx(_t4894, 1D);
z_4898 = _t4897; }
}
return Call(TP_4703, V.Undef, x_4896, z_4898, ((V)(0.08)));
}, 1, "", true))));
L_4706 = InvokeC(InvokeC(GetC(B_4686, "PC", ref _ic4710[705]), "map", ref _mc4711[571], Fn((V _arrowThis4918, int _argc4910, V p_4916, V i_4917, V _a4914, V _a4915, V[] _rest4911) => {
MC[] _mc4939 = _mc;
IC[] _ic4926 = _ic;
double h_4919 = 0;
double sw_4920 = 0;
V bot_4921 = default;
V tp_4922 = default;
V td_4923 = default;
double cx_4924 = 0;
double cz_4925 = 0;
h_4919 = ((ToNum(GetC(p_4916, "h", ref _ic4926[682])) * (1D + (ToNum(veg_4692) * 0.6))) + ((ToNum(veg_4692) * 1.2) * Max(0D, FdLibm.Sin(((ToNum(GetC(D_4687, "ts", ref _ic4926[683])) * 9D) + (ToNum(i_4917) * 1.7))))));
sw_4920 = ((ToNum(GetC(D_4687, "ox", ref _ic4926[684])) * 0.06) + ((ToNum(veg_4692) * FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_4687, "ts", ref _ic4926[685])) * 11D))), i_4917)))) * 0.5));
bot_4921 = InvokeC(GetC(p_4916, "Q", ref _ic4926[686]), "map", ref _mc4939[559], Fn((V _arrowThis4938, int _argc4927, V _a4929, V _a4930, V _a4931, V _a4932, V[] _rest4928) => {
V x_4935 = default;
V z_4937 = default;
{ V _t4933 = ListOf(_a4929);
{ V _t4934 = GetIdx(_t4933, 0D);
x_4935 = _t4934; }
{ V _t4936 = GetIdx(_t4933, 1D);
z_4937 = _t4936; }
}
return Call(TP_4703, V.Undef, x_4935, z_4937, ((V)(0.1)));
}, 1, "", true));
tp_4922 = InvokeC(GetC(p_4916, "Q", ref _ic4926[687]), "map", ref _mc4939[560], Fn((V _arrowThis4951, int _argc4940, V _a4942, V _a4943, V _a4944, V _a4945, V[] _rest4941) => {
V x_4948 = default;
V z_4950 = default;
{ V _t4946 = ListOf(_a4942);
{ V _t4947 = GetIdx(_t4946, 0D);
x_4948 = _t4947; }
{ V _t4949 = GetIdx(_t4946, 1D);
z_4950 = _t4949; }
}
return Call(TP_4703, V.Undef, Add(x_4948, ((V)(sw_4920))), z_4950, ((V)(h_4919)));
}, 1, "", true));
Call(set_4688, V.Undef, GetC(p_4916, "sdE", ref _ic4926[688]), ((V)("d")), InvokeC(D_4687, "hull", ref _mc4939[562], InvokeC(bot_4921, "concat", ref _mc4939[561], tp_4922)));
td_4923 = Call(polyW_18, V.Undef, tp_4922);
Call(set_4688, V.Undef, GetC(p_4916, "e", ref _ic4926[689]), ((V)("d")), td_4923);
if (SEqS(GetC(p_4916, "n", ref _ic4926[690]), "s")) {
Call(set_4688, V.Undef, GetC(GetC(B_4686, "scl", ref _ic4926[691]), "p", ref _ic4926[692]), ((V)("d")), td_4923);
Call(set_4688, V.Undef, GetC(GetC(p_4916, "ex", ref _ic4926[693]), "firstChild", ref _ic4926[694]), ((V)("d")), InvokeC(InvokeC(Arr(((V)(37.5)), ((V)(46.5))), "map", ref _mc4939[565], Fn((V _arrowThis4959, int _argc4952, V x0_4958, V _a4955, V _a4956, V _a4957, V[] _rest4953) => {
MC[] _mc4971 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Array_from(Lit(ref _sh[169], _ln[169], ((V)(12D))), Fn((V _arrowThis4968, int _argc4960, V __4966, V k_4967, V _a4964, V _a4965, V[] _rest4961) => {
MC[] _mc4970 = _mc;
V q_4969 = default;
q_4969 = InvokeC(B_4686, "SM", ref _mc4970[563], Add(x0_4958, ((V)((ToNum(k_4967) * 1.05)))), ((V)(((-14.5) + (ToNum(k_4967) * 1.45)))));
return Call(pt_15, V.Undef, Call(TP_4703, V.Undef, Add(GetI(q_4969, 0), ((V)(sw_4920))), GetI(q_4969, 1), ((V)((h_4919 + 0.02)))));
return default;
}, 2, "", true)), "join", ref _mc4971[564], ((V)("L")))).End()));
}, 1, "", true)), "join", ref _mc4939[566], ((V)(""))));
} else {
Call(set_4688, V.Undef, GetC(p_4916, "ex", ref _ic4926[695]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(p_4916, "QI", ref _ic4926[696]), "map", ref _mc4939[567], Fn((V _arrowThis4983, int _argc4972, V _a4974, V _a4975, V _a4976, V _a4977, V[] _rest4973) => {
V x_4980 = default;
V z_4982 = default;
{ V _t4978 = ListOf(_a4974);
{ V _t4979 = GetIdx(_t4978, 0D);
x_4980 = _t4979; }
{ V _t4981 = GetIdx(_t4978, 1D);
z_4982 = _t4981; }
}
return Call(TP_4703, V.Undef, Add(x_4980, ((V)(sw_4920))), z_4982, ((V)((h_4919 + 0.02))));
}, 1, "", true))));
}
cx_4924 = (ToNum(InvokeC(GetC(p_4916, "Q", ref _ic4926[697]), "reduce", ref _mc4939[568], Fn((V _arrowThis4992, int _argc4984, V s_4990, V q_4991, V _a4988, V _a4989, V[] _rest4985) => {
return Add(s_4990, GetI(q_4991, 0));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(GetC(p_4916, "Q", ref _ic4926[698]))));
cz_4925 = (ToNum(InvokeC(GetC(p_4916, "Q", ref _ic4926[699]), "reduce", ref _mc4939[569], Fn((V _arrowThis5001, int _argc4993, V s_4999, V q_5000, V _a4997, V _a4998, V[] _rest4994) => {
return Add(s_4999, GetI(q_5000, 1));
}, 2, "", true), ((V)(0D)))) / ToNum(GetLen(GetC(p_4916, "Q", ref _ic4926[700]))));
return Lit(ref _sh[170], _ln[170], GetC(p_4916, "id", ref _ic4926[701]), GetC(p_4916, "sdE", ref _ic4926[702]), Arr(GetC(p_4916, "e", ref _ic4926[703]), GetC(p_4916, "ex", ref _ic4926[704])), InvokeC(W_4689, "Z", ref _mc4939[570], ((V)(cx_4924)), ((V)((ToNum(YT_4693) - (h_4919 / 2D)))), ((V)(cz_4925))));
return default;
}, 2, "", true)), "sort", ref _mc4711[572], Fn((V _arrowThis4908, int _argc4900, V a_4906, V b_4907, V _a4904, V _a4905, V[] _rest4901) => {
IC[] _ic4909 = _ic;
return ((V)((ToNum(GetC(a_4906, "z", ref _ic4909[680])) - ToNum(GetC(b_4907, "z", ref _ic4909[681])))));
}, 2, "", true));
ord_4707 = Arr();
InvokeC(L_4706, "forEach", ref _mc4711[576], Fn((V _arrowThis5009, int _argc5002, V l_5008, V _a5005, V _a5006, V _a5007, V[] _rest5003) => {
MC[] _mc5010 = _mc;
IC[] _ic5022 = _ic;
PushC(ord_4707, ref _mc5010[573], l_5008);
InvokeC(GetC(l_5008, "ex", ref _ic5022[707]), "forEach", ref _mc5010[575], Fn((V _arrowThis5019, int _argc5011, V e_5017, V j_5018, V _a5015, V _a5016, V[] _rest5012) => {
MC[] _mc5021 = _mc;
IC[] _ic5020 = _ic;
return PushC(ord_4707, ref _mc5021[574], Lit(ref _sh[171], _ln[171], ((V)(JsStrBuf.Begin().V(GetC(l_5008, "id", ref _ic5020[706])).S("x").V(j_5018).End())), e_5017));
}, 2, "", true));
return default;
}, 1, "", true));
InvokeC(SN_45, "order", ref _mc4711[577], GetC(B_4686, "VG", ref _ic4710[708]), ord_4707);
return default;
}, 2, "draw", false)).V, ref _ic52[709]);
SetC(MODELS_44, "noodle", NewObj(2).Put("setup", Fn((V _self5023, int _argc5024, V S_5030, V _a5027, V _a5028, V _a5029, V[] _rest5025) => {
MC[] _mc5064 = _mc;
IC[] _ic5063 = _ic;
double EL_5031 = 0;
V O_5032 = default;
V sid_5033 = default;
V PR_5034 = default;
V Y0_5035 = default;
V Y1_5036 = default;
V rT_5037 = default;
V hid_5038 = default;
V bro_5039 = default;
V BF_5040 = default;
V sk0_5041 = default;
V CK_5042 = default;
V sh_5043 = default;
V bd_5044 = default;
V rm_5045 = default;
V rimB_5046 = default;
V rimI_5047 = default;
V broth_5048 = default;
V FG_5049 = default;
V TG_5050 = default;
V rimF_5051 = default;
V rimL_5052 = default;
V FL_5053 = default;
V box_5054 = default;
V SP_5055 = default;
V hp_5056 = default;
V NS_5057 = default;
V SG_5058 = default;
V hang_5059 = default;
V hang2_5060 = default;
V ck_5061 = default;
V sticks_5062 = default;
if (_self5023.IsNullish) _self5023 = GlobalV;
EL_5031 = 0.178;
O_5032 = InvokeC(S_5030, "outline", ref _mc5064[578], GetC(S_5030, "sk", ref _ic5063[710]), ((V)(96D)));
sid_5033 = Fn((V _arrowThis5072, int _argc5065, V q_5071, V _a5068, V _a5069, V _a5070, V[] _rest5066) => {
MC[] _mc5075 = _mc;
IC[] _ic5074 = _ic;
V g_5073 = default;
g_5073 = (GetC(GetC(q_5071, "e", ref _ic5074[711]), "closest", ref _ic5074[712]) is var _t5076 && !Truthy(_t5076) ? _t5076 : InvokeC(GetC(q_5071, "e", ref _ic5074[713]), "closest", ref _mc5075[579], ((V)("[data-s]"))));
return (Truthy(g_5073) ? InvokeC(g_5073, "getAttribute", ref _mc5075[580], ((V)("data-s"))) : ((V)("")));
return default;
}, 1, "", true);
PR_5034 = Arr();
{
double ys_5077 = 0;
ys_5077 = 46D;
while (true) {
if (!((ys_5077 <= 86.6))) break;
V r_5079 = default;
r_5079 = Call(halfW_39, V.Undef, O_5032, ((V)(ys_5077)));
if (GtN(r_5079, 0.5)) {
PushC(PR_5034, ref _mc5064[581], Arr(((V)((ys_5077 + (EL_5031 * ToNum(r_5079))))), r_5079));
}
ys_5077 = (ys_5077 + 0.4);
}
}
InvokeC(PR_5034, "sort", ref _mc5064[582], Fn((V _arrowThis5088, int _argc5080, V p_5086, V q_5087, V _a5084, V _a5085, V[] _rest5081) => {
return ((V)((ToNum(GetI(p_5086, 0)) - ToNum(GetI(q_5087, 0)))));
}, 2, "", true));
Y0_5035 = GetI(GetI(PR_5034, 0), 0);
Y1_5036 = GetI(GetIdx(PR_5034, (ToNum(GetLen(PR_5034)) - 1D)), 0);
rT_5037 = Fn((V _arrowThis5096, int _argc5089, V y_5095, V _a5092, V _a5093, V _a5094, V[] _rest5090) => {
double i_5097 = 0;
V p_5098 = default;
V q_5099 = default;
double t_5100 = 0;
y_5095 = Call(clamp_12, V.Undef, y_5095, Y0_5035, Y1_5036);
i_5097 = 1D;
while (((i_5097 < (ToNum(GetLen(PR_5034)) - 1D)) && Lt(GetI(GetIdx(PR_5034, i_5097), 0), y_5095))) {
i_5097++;
}
p_5098 = GetIdx(PR_5034, (i_5097 - 1D));
q_5099 = GetIdx(PR_5034, i_5097);
t_5100 = (Gt(GetI(q_5099, 0), GetI(p_5098, 0)) ? ((ToNum(y_5095) - ToNum(GetI(p_5098, 0))) / (ToNum(GetI(q_5099, 0)) - ToNum(GetI(p_5098, 0)))) : 0D);
return Add(GetI(p_5098, 1), ((V)(((ToNum(GetI(q_5099, 1)) - ToNum(GetI(p_5098, 1))) * t_5100))));
return default;
}, 1, "", true);
hid_5038 = InvokeC(S_5030, "hide", ref _mc5064[585], Fn((V _arrowThis5108, int _argc5101, V q_5107, V _a5104, V _a5105, V _a5106, V[] _rest5102) => {
MC[] _mc5110 = _mc;
IC[] _ic5109 = _ic;
return ((GetC(q_5107, "inBody", ref _ic5109[714]) is var _t5111 && !Truthy(_t5111) ? _t5111 : InvokeC(S_5030, "dk", ref _mc5110[583], q_5107, ((V)("top")))) is var _t5112 && !Truthy(_t5112) ? _t5112 : InvokeC(Arr(((V)("rim")), ((V)("broth")), ((V)("lip")), ((V)("sticks"))), "includes", ref _mc5110[584], Call(sid_5033, V.Undef, q_5107)));
}, 1, "", true));
bro_5039 = InvokeC(hid_5038, "find", ref _mc5064[586], Fn((V _arrowThis5120, int _argc5113, V q_5119, V _a5116, V _a5117, V _a5118, V[] _rest5114) => {
return (SEqS(Call(sid_5033, V.Undef, q_5119), "broth") ? V.True : V.False);
}, 1, "", true));
BF_5040 = (Truthy(bro_5039) ? InvokeC(S_5030, "f", ref _mc5064[587], bro_5039) : ((V)("#efb35c")));
sk0_5041 = InvokeC(hid_5038, "find", ref _mc5064[588], Fn((V _arrowThis5128, int _argc5121, V q_5127, V _a5124, V _a5125, V _a5126, V[] _rest5122) => {
return (SEqS(Call(sid_5033, V.Undef, q_5127), "sticks") ? V.True : V.False);
}, 1, "", true));
CK_5042 = (Truthy(sk0_5041) ? InvokeC(S_5030, "f", ref _mc5064[589], sk0_5041) : ((V)("#d9a868")));
InvokeC(S_5030, "hide", ref _mc5064[593], Fn((V _arrowThis5136, int _argc5129, V q_5135, V _a5132, V _a5133, V _a5134, V[] _rest5130) => {
MC[] _mc5138 = _mc;
IC[] _ic5137 = _ic;
return ((GetC(q_5135, "inBody", ref _ic5137[715]) is var _t5139 && !Truthy(_t5139) ? _t5139 : (!(Truthy(InvokeC(S_5030, "dk", ref _mc5138[590], q_5135))) ? V.True : V.False)) is var _t5140 && !Truthy(_t5140) ? _t5140 : ((SEqS(InvokeC(S_5030, "f", ref _mc5138[591], q_5135), "#e2402e") || SEqS(InvokeC(S_5030, "s", ref _mc5138[592], q_5135), "#e2402e")) ? V.True : V.False));
}, 1, "", true));
sh_5043 = InvokeC(S_5030, "path", ref _mc5064[595], Lit(ref _sh[172], _ln[172], InvokeC(S_5030, "lgrad", ref _mc5064[594], ((V)("ndsh")), Arr(Arr(((V)(0D)), ((V)("#8a7a66")), ((V)(0.3))), Arr(((V)(0.15)), ((V)("#8a7a66")), ((V)(0.06))), Arr(((V)(0.3)), ((V)("#ffffff")), ((V)(0.4))), Arr(((V)(0.46)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.76)), ((V)("#6a5a46")), ((V)(0.05))), Arr(((V)(1D)), ((V)("#6a5a46")), ((V)(0.34)))))));
bd_5044 = InvokeC(S_5030, "path", ref _mc5064[596], Lit(ref _sh[173], _ln[173], ((V)("#e2402e"))));
rm_5045 = InvokeC(S_5030, "path", ref _mc5064[597], Lit(ref _sh[174], _ln[174], ((V)("none")), ((V)("#e2402e")), ((V)(1D)), ((V)("round")), ((V)("round"))));
rimB_5046 = InvokeC(S_5030, "path", ref _mc5064[598], Lit(ref _sh[175], _ln[175], ((V)("#fbf3e6"))));
rimI_5047 = InvokeC(S_5030, "path", ref _mc5064[599], Lit(ref _sh[176], _ln[176], ((V)("#efe4d2"))));
broth_5048 = InvokeC(S_5030, "path", ref _mc5064[600], Lit(ref _sh[177], _ln[177], BF_5040));
FG_5049 = InvokeC(S_5030, "g", ref _mc5064[601]);
TG_5050 = InvokeC(S_5030, "g", ref _mc5064[602]);
rimF_5051 = InvokeC(S_5030, "path", ref _mc5064[603], Lit(ref _sh[178], _ln[178], ((V)("#fbf3e6"))));
rimL_5052 = InvokeC(S_5030, "path", ref _mc5064[604], Lit(ref _sh[179], _ln[179], ((V)("none")), ((V)("#ffffff")), ((V)(0.8)), ((V)(0.8))));
FL_5053 = InvokeC(S_5030, "decals", ref _mc5064[605], Fn((V _arrowThis5148, int _argc5141, V q_5147, V _a5144, V _a5145, V _a5146, V[] _rest5142) => {
IC[] _ic5149 = _ic;
return (GetC(q_5147, "inBody", ref _ic5149[716]) is var _t5150 && !Truthy(_t5150) ? _t5150 : (SEqS(Call(sid_5033, V.Undef, q_5147), "flat") ? V.True : V.False));
}, 1, "", true), FG_5049);
box_5054 = Fn((V _arrowThis5158, int _argc5151, V D__5157, V _a5154, V _a5155, V _a5156, V[] _rest5152) => {
MC[] _mc5190 = _mc;
V x0_5159 = default;
V x1_5160 = default;
V y0_5161 = default;
V y1_5162 = default;
x0_5159 = ((V)(1000000000D));
x1_5160 = ((V)((-1000000000D)));
y0_5161 = ((V)(1000000000D));
y1_5162 = ((V)((-1000000000D)));
InvokeC(D__5157, "forEach", ref _mc5190[608], Fn((V _arrowThis5170, int _argc5163, V o_5169, V _a5166, V _a5167, V _a5168, V[] _rest5164) => {
MC[] _mc5189 = _mc;
IC[] _ic5188 = _ic;
return InvokeC(GetC(o_5169, "L", ref _ic5188[717]), "forEach", ref _mc5189[607], Fn((V _arrowThis5178, int _argc5171, V L_5177, V _a5174, V _a5175, V _a5176, V[] _rest5172) => {
MC[] _mc5187 = _mc;
return InvokeC(L_5177, "forEach", ref _mc5187[606], Fn((V _arrowThis5186, int _argc5179, V p_5185, V _a5182, V _a5183, V _a5184, V[] _rest5180) => {
if (Lt(GetI(p_5185, 0), x0_5159)) {
x0_5159 = GetI(p_5185, 0);
}
if (Gt(GetI(p_5185, 0), x1_5160)) {
x1_5160 = GetI(p_5185, 0);
}
if (Lt(GetI(p_5185, 1), y0_5161)) {
y0_5161 = GetI(p_5185, 1);
}
if (Gt(GetI(p_5185, 1), y1_5162)) {
y1_5162 = GetI(p_5185, 1);
}
return default;
}, 1, "", true));
}, 1, "", true));
}, 1, "", true));
return Lit(ref _sh[180], _ln[180], x0_5159, x1_5160, y0_5161, y1_5162);
return default;
}, 1, "", true);
SP_5055 = InvokeC(Arr(((V)("chashu")), ((V)("heap")), ((V)("egg")), ((V)("nar1")), ((V)("nar2"))), "map", ref _mc5064[610], Fn((V _arrowThis5198, int _argc5191, V n_5197, V _a5194, V _a5195, V _a5196, V[] _rest5192) => {
MC[] _mc5213 = _mc;
IC[] _ic5214 = _ic;
V g_5199 = default;
V D__5200 = default;
V b_5201 = default;
double h_5202 = 0;
g_5199 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, TG_5050);
D__5200 = InvokeC(S_5030, "decals", ref _mc5213[609], Fn((V _arrowThis5210, int _argc5203, V q_5209, V _a5206, V _a5207, V _a5208, V[] _rest5204) => {
IC[] _ic5211 = _ic;
return (GetC(q_5209, "inBody", ref _ic5211[718]) is var _t5212 && !Truthy(_t5212) ? _t5212 : (SEq(Call(sid_5033, V.Undef, q_5209), n_5197) ? V.True : V.False));
}, 1, "", true), g_5199);
b_5201 = Call(box_5054, V.Undef, D__5200);
h_5202 = (ToNum(GetC(b_5201, "y1", ref _ic5214[719])) - ToNum(GetC(b_5201, "y0", ref _ic5214[720])));
return Lit(ref _sh[181], _ln[181], n_5197, g_5199, D__5200, ((V)((ToNum(Add(GetC(b_5201, "x0", ref _ic5214[721]), GetC(b_5201, "x1", ref _ic5214[722]))) / 2D))), ((V)((ToNum(GetC(b_5201, "y1", ref _ic5214[723])) - Min(2.2, (h_5202 * 0.3))))), ((V)((SEqS(n_5197, "heap") ? 1D : 0.5))));
return default;
}, 1, "", true));
hp_5056 = InvokeC(SP_5055, "find", ref _mc5064[611], Fn((V _arrowThis5222, int _argc5215, V o_5221, V _a5218, V _a5219, V _a5220, V[] _rest5216) => {
IC[] _ic5223 = _ic;
return (SEqS(GetC(o_5221, "n", ref _ic5223[724]), "heap") ? V.True : V.False);
}, 1, "", true));
SetC(hp_5056, "sl", InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc5064[612], Fn((V _arrowThis5230, int _argc5224, V _a5226, V _a5227, V _a5228, V _a5229, V[] _rest5225) => {
IC[] _ic5231 = _ic;
return Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[182], _ln[182], ((V)("none")), ((V)("#b07c22")), ((V)(2.2)), ((V)("round"))), GetC(hp_5056, "g", ref _ic5231[725]));
}, 0, "", true)), ref _ic5063[726]);
SetC(hp_5056, "sl2", InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _mc5064[613], Fn((V _arrowThis5238, int _argc5232, V _a5234, V _a5235, V _a5236, V _a5237, V[] _rest5233) => {
IC[] _ic5239 = _ic;
return Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[183], _ln[183], ((V)("none")), ((V)("#ffd65e")), ((V)(1.5)), ((V)("round"))), GetC(hp_5056, "g", ref _ic5239[727]));
}, 0, "", true)), ref _ic5063[728]);
NS_5057 = InvokeC(Arr(((V)("nori1")), ((V)("nori2"))), "map", ref _mc5064[615], Fn((V _arrowThis5247, int _argc5240, V n_5246, V _a5243, V _a5244, V _a5245, V[] _rest5241) => {
MC[] _mc5261 = _mc;
IC[] _ic5262 = _ic;
V g_5248 = default;
V D__5249 = default;
V b_5250 = default;
g_5248 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, TG_5050);
D__5249 = InvokeC(S_5030, "decals", ref _mc5261[614], Fn((V _arrowThis5258, int _argc5251, V q_5257, V _a5254, V _a5255, V _a5256, V[] _rest5252) => {
IC[] _ic5259 = _ic;
return (GetC(q_5257, "inBody", ref _ic5259[729]) is var _t5260 && !Truthy(_t5260) ? _t5260 : (SEq(Call(sid_5033, V.Undef, q_5257), n_5246) ? V.True : V.False));
}, 1, "", true), g_5248);
b_5250 = Call(box_5054, V.Undef, D__5249);
return Lit(ref _sh[184], _ln[184], n_5246, g_5248, D__5249, ((V)((ToNum(GetC(b_5250, "y1", ref _ic5262[730])) - 0.6))), ((V)((ToNum(Add(GetC(b_5250, "x0", ref _ic5262[731]), GetC(b_5250, "x1", ref _ic5262[732]))) / 2D))));
return default;
}, 1, "", true));
SG_5058 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, TG_5050);
hang_5059 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[185], _ln[185], ((V)("none")), ((V)("#b07c22")), ((V)(2.2)), ((V)("round"))), SG_5058);
hang2_5060 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[186], _ln[186], ((V)("none")), ((V)("#ffd65e")), ((V)(1.5)), ((V)("round"))), SG_5058);
ck_5061 = InvokeC(S_5030, "lgrad", ref _mc5064[616], ((V)("ndck")), Arr(Arr(((V)(0D)), ((V)("#f4d6a4"))), Arr(((V)(0.5)), ((V)("#d9a868"))), Arr(((V)(1D)), ((V)("#a87a44")))), Lit(ref _sh[187], _ln[187], ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)(1D))));
sticks_5062 = InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _mc5064[618], Fn((V _arrowThis5269, int _argc5263, V _a5265, V _a5266, V _a5267, V _a5268, V[] _rest5264) => {
MC[] _mc5270 = _mc;
return Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[188], _ln[188], (Truthy(InvokeC(CK_5042, "startsWith", ref _mc5270[617], ((V)("url")))) ? ck_5061 : CK_5042)), SG_5058);
}, 0, "", true));
return Lit(ref _sh[189], _ln[189], ((V)(EL_5031)), O_5032, rT_5037, Y0_5035, Y1_5036, Y0_5035, Add(Y0_5035, ((V)(0.3))), Call(rT_5037, V.Undef, Y0_5035), sh_5043, bd_5044, rm_5045, rimB_5046, rimI_5047, broth_5048, FG_5049, TG_5050, rimF_5051, rimL_5052, FL_5053, SP_5055, NS_5057, SG_5058, hang_5059, hang2_5060, sticks_5062, ((V)(34D)), ((V)(55D)), ((V)(86D)), Fn((V _arrowThis5279, int _argc5271, V dx_5277, V dy_5278, V _a5275, V _a5276, V[] _rest5272) => {
IC[] _ic5281 = _ic;
V r_5280 = default;
r_5280 = Call(rT_5037, V.Undef, Add(GetC(S_5030, "HY", ref _ic5281[733]), dy_5278));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_5280) * ToNum(r_5280)) - (ToNum(dx_5277) * ToNum(dx_5277))))) + 0.3)));
return default;
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self5282, int _argc5283, V B_5289, V D_5290, V _a5287, V _a5288, V[] _rest5284) => {
MC[] _mc5334 = _mc;
IC[] _ic5335 = _ic;
V Z3_5291 = default;
V set_5292 = default;
V EL_5293 = default;
V rT_5294 = default;
V YR_5295 = default;
V YB_5296 = default;
V R0_5297 = default;
V PE_5298 = default;
V slurp_5299 = default;
V lid_5300 = default;
V ts_5301 = default;
V RP_5302 = default;
V ring_5303 = default;
V hp_5304 = default;
V A_5305 = default;
double yS_5306 = 0;
double hS_5307 = 0;
V rS_5308 = default;
double nS_5309 = 0;
double wS_5310 = 0;
double q_5311 = 0;
V SPI_5312 = default;
JsStrBuf rd_5313 = null;
V zOf_5314 = default;
V L_5315 = default;
V zt_5316 = default;
double ze_5317 = 0;
double lf_5318 = 0;
double dp_5319 = 0;
V T_5320 = default;
V E_5321 = default;
V tips_5322 = default;
JsStrBuf hd_5323 = null;
V FA_5324 = default;
if (_self5282.IsNullish) _self5282 = GlobalV;
{ V _t5325 = D_5290;
if (_t5325.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5325));
{ V _t5326 = Get(_t5325, "Z3");
Z3_5291 = _t5326; }
{ V _t5327 = Get(_t5325, "set");
set_5292 = _t5327; } }
{ V _t5328 = B_5289;
if (_t5328.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5328));
{ V _t5329 = Get(_t5328, "EL");
EL_5293 = _t5329; }
{ V _t5330 = Get(_t5328, "rT");
rT_5294 = _t5330; }
{ V _t5331 = Get(_t5328, "YR");
YR_5295 = _t5331; }
{ V _t5332 = Get(_t5328, "YB");
YB_5296 = _t5332; }
{ V _t5333 = Get(_t5328, "R0");
R0_5297 = _t5333; } }
PE_5298 = Call(PEf_50, V.Undef, D_5290, EL_5293, rT_5294);
slurp_5299 = Call(clamp_12, V.Undef, InvokeC(D_5290, "bv", ref _mc5334[620], ((V)("slurp"))), ((V)(0D)), ((V)(1.2)));
lid_5300 = Call(clamp_12, V.Undef, InvokeC(D_5290, "bv", ref _mc5334[622], ((V)("lid"))), ((V)((-1D))), ((V)(1.2)));
ts_5301 = GetC(D_5290, "ts", ref _ic5335[734]);
RP_5302 = Fn((V _arrowThis5345, int _argc5336, V r_5342, V y_5343, V f_5344, V _a5341, V[] _rest5337) => {
return Call(PE_5298, V.Undef, ((V)((50D + (ToNum(r_5342) * FdLibm.Sin(ToNum(f_5344)))))), y_5343, ((V)((ToNum(r_5342) * FdLibm.Cos(ToNum(f_5344))))));
}, 3, "", true);
ring_5303 = Fn((V _arrowThis5355, int _argc5346, V r_5352, V y_5353, V n_5354, V _a5351, V[] _rest5347) => {
return Array_from(Lit(ref _sh[190], _ln[190], n_5354), Fn((V _arrowThis5364, int _argc5356, V __5362, V i_5363, V _a5360, V _a5361, V[] _rest5357) => {
return Call(RP_5302, V.Undef, r_5352, y_5353, ((V)(((ToNum(i_5363) / ToNum(n_5354)) * TAU_9))));
}, 2, "", true));
}, 3, "", true);
hp_5304 = Arr();
{
double i_5365 = 0;
i_5365 = 0D;
while (true) {
if (!((i_5365 <= 16D))) break;
V y_5367 = default;
y_5367 = Add(GetC(B_5289, "Y0", ref _ic5335[735]), ((V)((((ToNum(GetC(B_5289, "Y1", ref _ic5335[736])) - ToNum(GetC(B_5289, "Y0", ref _ic5335[737]))) * i_5365) / 16D))));
InvokeC(Call(ring_5303, V.Undef, Call(rT_5294, V.Undef, y_5367), y_5367, ((V)(28D))), "forEach", ref _mc5334[624], Fn((V _arrowThis5375, int _argc5368, V p_5374, V _a5371, V _a5372, V _a5373, V[] _rest5369) => {
MC[] _mc5376 = _mc;
return PushC(hp_5304, ref _mc5376[623], p_5374);
}, 1, "", true));
i_5365++;
}
}
SetC(B_5289, "d", InvokeC(D_5290, "hull", ref _mc5334[625], hp_5304), ref _ic5335[738]);
Call(set_5292, V.Undef, GetC(B_5289, "sh", ref _ic5335[739]), ((V)("d")), GetC(B_5289, "d", ref _ic5335[740]));
A_5305 = InvokeC(GetC(SN_45, "h", ref _ic5335[741]), "frontArc", ref _mc5334[626], D_5290, ((V)(34D)), ((V)(58D)), ((V)(72D)));
if (GtN(GetLen(A_5305), 1D)) {
Call(set_5292, V.Undef, GetC(B_5289, "bd", ref _ic5335[742]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(InvokeC(A_5305, "map", ref _mc5334[630], Fn((V _arrowThis5392, int _argc5385, V f_5391, V _a5388, V _a5389, V _a5390, V[] _rest5386) => {
return Call(RP_5302, V.Undef, Add(Call(rT_5294, V.Undef, ((V)(55.4))), ((V)(0.05))), ((V)(55.4)), f_5391);
}, 1, "", true)), "concat", ref _mc5334[631], InvokeC(InvokeC(InvokeC(A_5305, "slice", ref _mc5334[627]), "reverse", ref _mc5334[628]), "map", ref _mc5334[629], Fn((V _arrowThis5384, int _argc5377, V f_5383, V _a5380, V _a5381, V _a5382, V[] _rest5378) => {
return Call(RP_5302, V.Undef, Add(Call(rT_5294, V.Undef, ((V)(57.1))), ((V)(0.05))), ((V)(57.1)), f_5383);
}, 1, "", true)))));
} else {
Call(set_5292, V.Undef, GetC(B_5289, "bd", ref _ic5335[743]), ((V)("d")), ((V)("M0 0")));
}
yS_5306 = 58.8;
hS_5307 = 4D;
rS_5308 = Add(Call(rT_5294, V.Undef, ((V)((yS_5306 + (hS_5307 / 2D))))), ((V)(0.08)));
nS_5309 = Round(((TAU_9 * ToNum(rS_5308)) / 7.4));
wS_5310 = (TAU_9 / nS_5309);
q_5311 = 0.82;
SPI_5312 = Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(0D)), ((V)(0D))), Arr(((V)(q_5311)), ((V)(0D))), Arr(((V)(q_5311)), ((V)(0.8))), Arr(((V)((q_5311 * 0.25))), ((V)(0.8))), Arr(((V)((q_5311 * 0.25))), ((V)(0.3))), Arr(((V)((q_5311 * 0.62))), ((V)(0.3))), Arr(((V)((q_5311 * 0.62))), ((V)(0.55))));
rd_5313 = JsStrBuf.Local("");
{
double i_5393 = 0;
i_5393 = 0D;
while (true) {
if (!((i_5393 < nS_5309))) break;
double f0_5395 = 0;
double fm_5396 = 0;
f0_5395 = ((i_5393 - 0.41) * wS_5310);
fm_5396 = (f0_5395 + (0.41 * wS_5310));
if (LtN(Invoke(D_5290, "facing", ((V)((50D + (ToNum(rS_5308) * FdLibm.Sin(fm_5396))))), ((V)(yS_5306)), ((V)((ToNum(rS_5308) * FdLibm.Cos(fm_5396)))), ((V)(FdLibm.Sin(fm_5396))), ((V)(0D)), ((V)(FdLibm.Cos(fm_5396)))), 0.08)) {
goto _cont5394;
}
rd_5313.S("M").V(InvokeC(InvokeC(SPI_5312, "map", ref _mc5334[632], Fn((V _arrowThis5408, int _argc5397, V _a5399, V _a5400, V _a5401, V _a5402, V[] _rest5398) => {
double f_5409 = 0;
double y_5410 = 0;
V r_5411 = default;
V u_5405 = default;
V v_5407 = default;
{ V _t5403 = ListOf(_a5399);
{ V _t5404 = GetIdx(_t5403, 0D);
u_5405 = _t5404; }
{ V _t5406 = GetIdx(_t5403, 1D);
v_5407 = _t5406; }
}
f_5409 = (f0_5395 + (ToNum(u_5405) * wS_5310));
y_5410 = (yS_5306 + (ToNum(v_5407) * hS_5307));
r_5411 = Add(Call(rT_5294, V.Undef, ((V)(y_5410))), ((V)(0.08)));
return Call(pt_15, V.Undef, Call(RP_5302, V.Undef, r_5411, ((V)(y_5410)), ((V)(f_5409))));
return default;
}, 1, "", true)), "join", ref _mc5334[633], ((V)("L"))));
_cont5394: ;
i_5393++;
}
}
Call(set_5292, V.Undef, GetC(B_5289, "rm", ref _ic5335[744]), ((V)("d")), (((V)(rd_5313.Str)) is var _t5412 && Truthy(_t5412) ? _t5412 : ((V)("M0 0"))));
Call(set_5292, V.Undef, GetC(B_5289, "rimB", ref _ic5335[745]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_5303, V.Undef, ((V)(37D)), YR_5295, ((V)(56D)))));
Call(set_5292, V.Undef, GetC(B_5289, "rimI", ref _ic5335[746]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_5303, V.Undef, ((V)(35.2)), Add(YR_5295, ((V)(0.1))), ((V)(56D)))));
Call(set_5292, V.Undef, GetC(B_5289, "broth", ref _ic5335[747]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_5303, V.Undef, ((V)(33.6)), YB_5296, ((V)(56D)))));
zOf_5314 = Fn((V _arrowThis5420, int _argc5413, V y_5419, V _a5416, V _a5417, V _a5418, V[] _rest5414) => {
return Add(((V)(((ToNum(y_5419) - ToNum(YB_5296)) / ToNum(EL_5293)))), R0_5297);
}, 1, "", true);
InvokeC(GetC(B_5289, "FL", ref _ic5335[749]), "forEach", ref _mc5334[634], Fn((V _arrowThis5428, int _argc5421, V o_5427, V _a5424, V _a5425, V _a5426, V[] _rest5422) => {
IC[] _ic5429 = _ic;
return Call(set_5292, V.Undef, GetC(o_5427, "e", ref _ic5429[748]), ((V)("d")), Call(decD_26, V.Undef, o_5427, Fn((V _arrowThis5438, int _argc5430, V x_5436, V y_5437, V _a5434, V _a5435, V[] _rest5431) => {
return Call(PE_5298, V.Undef, x_5436, YB_5296, Call(zOf_5314, V.Undef, y_5437));
}, 2, "", true)));
}, 1, "", true));
L_5315 = Arr();
InvokeC(GetC(B_5289, "SP", ref _ic5335[767]), "forEach", ref _mc5334[638], Fn((V _arrowThis5446, int _argc5439, V sp_5445, V _a5442, V _a5443, V _a5444, V[] _rest5440) => {
MC[] _mc5474 = _mc;
IC[] _ic5454 = _ic;
Tup A3_5447 = default;
Tup C_5448 = default;
Tup cy_5449 = default;
V kx_5450 = default;
double ky_5451 = 0;
double sy_5452 = 0;
double oy_5453 = 0;
A3_5447 = new Tup(Add(GetC(sp_5445, "ax", ref _ic5454[750]), ((V)(((ToNum(GetC(D_5290, "ox", ref _ic5454[751])) * 0.05) * ToNum(GetC(sp_5445, "lag", ref _ic5454[752])))))), YB_5296, Call(zOf_5314, V.Undef, GetC(sp_5445, "ay", ref _ic5454[753])));
C_5448 = CallT(PE_5298, V.Undef, A3_5447.Get(0), A3_5447.Get(1), A3_5447.Get(2));
cy_5449 = CallT(PE_5298, V.Undef, A3_5447.Get(0), Add(A3_5447.Get(1), ((V)(1D))), A3_5447.Get(2));
kx_5450 = GetC(D_5290, "kS", ref _ic5454[754]);
ky_5451 = Hypot((ToNum(cy_5449.Get(0)) - ToNum(C_5448.Get(0))), (ToNum(cy_5449.Get(1)) - ToNum(C_5448.Get(1))));
sy_5452 = (SEqS(GetC(sp_5445, "n", ref _ic5454[755]), "heap") ? (1D - (0.1 * ToNum(slurp_5299))) : 1D);
oy_5453 = (((-ToNum(GetC(D_5290, "oy", ref _ic5454[756]))) * 0.08) * ToNum(GetC(sp_5445, "lag", ref _ic5454[757])));
InvokeC(GetC(sp_5445, "D", ref _ic5454[761]), "forEach", ref _mc5474[635], Fn((V _arrowThis5462, int _argc5455, V o_5461, V _a5458, V _a5459, V _a5460, V[] _rest5456) => {
IC[] _ic5463 = _ic;
return Call(set_5292, V.Undef, GetC(o_5461, "e", ref _ic5463[758]), ((V)("d")), Call(decD_26, V.Undef, o_5461, FnTup((V _arrowThis5472, int _argc5464, V x_5470, V y_5471, V _a5468, V _a5469, V[] _rest5465) => {
IC[] _ic5473 = _ic;
return new Tup(Add(C_5448.Get(0), ((V)(((ToNum(x_5470) - ToNum(GetC(sp_5445, "ax", ref _ic5473[759]))) * ToNum(kx_5450))))), Add(Add(C_5448.Get(1), ((V)((((ToNum(y_5471) - ToNum(GetC(sp_5445, "ay", ref _ic5473[760]))) * ky_5451) * sy_5452)))), ((V)(oy_5453))));
}, 2, "", true)));
}, 1, "", true));
if (Truthy(GetC(sp_5445, "sl", ref _ic5454[762]))) {
Tup top_5475 = default;
top_5475 = new Tup(C_5448.Get(0), ((V)((ToNum(C_5448.Get(1)) - ((9D * ky_5451) * sy_5452)))));
InvokeC(GetC(sp_5445, "sl", ref _ic5454[764]), "forEach", ref _mc5474[636], Fn((V _arrowThis5484, int _argc5476, V e_5482, V j_5483, V _a5480, V _a5481, V[] _rest5477) => {
IC[] _ic5492 = _ic;
JsStrBuf d_5485 = null;
d_5485 = JsStrBuf.Local("");
if (GtN(slurp_5299, 0.03)) {
double h_5486 = 0;
V x0_5487 = default;
h_5486 = (13D * ToNum(slurp_5299));
x0_5487 = Add(top_5475.Get(0), ((V)((((ToNum(j_5483) - 1D) * 3.2) * ToNum(kx_5450)))));
{
double i_5488 = 0;
i_5488 = 0D;
while (true) {
if (!((i_5488 <= 14D))) break;
double u_5490 = 0;
u_5490 = (i_5488 / 14D);
d_5485.S((NumTruthy(i_5488) ? "L" : "M")).N(H103(ToNum(Add(x0_5487, ((V)(((1.1 * ToNum(kx_5450)) * FdLibm.Sin((((u_5490 * 9D) + (ToNum(j_5483) * 2.1)) + (ToNum(ts_5301) * 9D)))))))))).S(" ").N(H103((ToNum(top_5475.Get(1)) - ((h_5486 * u_5490) * ky_5451))));
i_5488++;
}
}
}
Call(set_5292, V.Undef, e_5482, ((V)("d")), (((V)(d_5485.Str)) is var _t5491 && Truthy(_t5491) ? _t5491 : ((V)("M0 0"))));
Call(set_5292, V.Undef, GetK(GetC(sp_5445, "sl2", ref _ic5492[763]), j_5483), ((V)("d")), (((V)(d_5485.Str)) is var _t5493 && Truthy(_t5493) ? _t5493 : ((V)("M0 0"))));
return default;
}, 2, "", true));
}
PushC(L_5315, ref _mc5474[637], Lit(ref _sh[191], _ln[191], GetC(sp_5445, "n", ref _ic5454[765]), GetC(sp_5445, "g", ref _ic5454[766]), Call(Z3_5291, V.Undef, A3_5447.Get(0), A3_5447.Get(1), A3_5447.Get(2))));
return default;
}, 1, "", true));
InvokeC(GetC(B_5289, "NS", ref _ic5335[776]), "forEach", ref _mc5334[641], Fn((V _arrowThis5501, int _argc5494, V sh_5500, V _a5497, V _a5498, V _a5499, V[] _rest5495) => {
MC[] _mc5525 = _mc;
IC[] _ic5504 = _ic;
V z_5502 = default;
double sw_5503 = 0;
z_5502 = Call(zOf_5314, V.Undef, GetC(sh_5500, "yb", ref _ic5504[768]));
sw_5503 = H408(((-ToNum(GetC(D_5290, "ox", ref _ic5504[769]))) * 0.05), (-0.6), 0.6);
InvokeC(GetC(sh_5500, "D", ref _ic5504[772]), "forEach", ref _mc5525[639], Fn((V _arrowThis5512, int _argc5505, V o_5511, V _a5508, V _a5509, V _a5510, V[] _rest5506) => {
IC[] _ic5513 = _ic;
return Call(set_5292, V.Undef, GetC(o_5511, "e", ref _ic5513[770]), ((V)("d")), Call(decD_26, V.Undef, o_5511, Fn((V _arrowThis5522, int _argc5514, V x_5520, V y_5521, V _a5518, V _a5519, V[] _rest5515) => {
IC[] _ic5524 = _ic;
double up_5523 = 0;
up_5523 = (Max(0D, (ToNum(GetC(sh_5500, "yb", ref _ic5524[771])) - ToNum(y_5521))) / 20D);
return Call(PE_5298, V.Undef, Add(x_5520, ((V)(((sw_5503 * up_5523) * 5D)))), ((V)(((ToNum(y_5521) - (ToNum(EL_5293) * (ToNum(z_5502) - ToNum(R0_5297)))) + ((up_5523 * up_5523) * 0.3)))), ((V)((ToNum(z_5502) - (up_5523 * 1.5)))));
return default;
}, 2, "", true)));
}, 1, "", true));
PushC(L_5315, ref _mc5525[640], Lit(ref _sh[192], _ln[192], GetC(sh_5500, "n", ref _ic5504[773]), GetC(sh_5500, "g", ref _ic5504[774]), ((V)((ToNum(Call(Z3_5291, V.Undef, GetC(sh_5500, "cx", ref _ic5504[775]), ((V)((ToNum(YB_5296) - 8D))), z_5502)) - 4D)))));
return default;
}, 1, "", true));
zt_5316 = Call(zOf_5314, V.Undef, ((V)(46.4)));
ze_5317 = (ToNum(zt_5316) - 9D);
lf_5318 = Max(0D, ToNum(lid_5300));
dp_5319 = Min(0D, ToNum(lid_5300));
T_5320 = Arr(Arr(((V)(53.8)), ((V)(39.6))), Arr(((V)(56.8)), ((V)(41.2))));
E_5321 = Arr(Arr(((V)(88.6)), ((V)(13.4))), Arr(((V)(92.4)), ((V)(17.4))));
tips_5322 = Arr();
InvokeC(GetC(B_5289, "sticks", ref _ic5335[779]), "forEach", ref _mc5334[643], Fn((V _arrowThis5534, int _argc5526, V e_5532, V i_5533, V _a5530, V _a5531, V[] _rest5527) => {
MC[] _mc5548 = _mc;
IC[] _ic5547 = _ic;
V t3_5535 = default;
Tup e3_5536 = default;
Tup a_5537 = default;
Tup b_5538 = default;
double dx_5539 = 0;
double dy_5540 = 0;
V l_5541 = default;
double nx_5542 = 0;
double ny_5543 = 0;
double w0_5544 = 0;
double w1_5545 = 0;
t3_5535 = Arr(((V)((ToNum(GetI(GetK(T_5320, i_5533), 0)) - (2D * lf_5318)))), ((V)((((ToNum(GetI(GetK(T_5320, i_5533), 1)) - (ToNum(EL_5293) * (ToNum(zt_5316) - ToNum(R0_5297)))) - (11D * lf_5318)) - (2.5 * dp_5319)))), zt_5316);
e3_5536 = new Tup(((V)(((ToNum(GetI(GetK(E_5321, i_5533), 0)) - (5D * lf_5318)) + (2D * dp_5319)))), ((V)((((ToNum(GetI(GetK(E_5321, i_5533), 1)) - (ToNum(EL_5293) * (ze_5317 - ToNum(R0_5297)))) - (8D * lf_5318)) - (3D * dp_5319)))), ((V)(ze_5317)));
a_5537 = CallT(PE_5298, V.Undef, GetI(t3_5535, 0), GetI(t3_5535, 1), GetI(t3_5535, 2));
b_5538 = CallT(PE_5298, V.Undef, e3_5536.Get(0), e3_5536.Get(1), e3_5536.Get(2));
dx_5539 = (ToNum(b_5538.Get(0)) - ToNum(a_5537.Get(0)));
dy_5540 = (ToNum(b_5538.Get(1)) - ToNum(a_5537.Get(1)));
l_5541 = (((V)(Hypot(dx_5539, dy_5540))) is var _t5546 && Truthy(_t5546) ? _t5546 : ((V)(1D)));
nx_5542 = ((-dy_5540) / ToNum(l_5541));
ny_5543 = (dx_5539 / ToNum(l_5541));
w0_5544 = (0.72 * ToNum(GetC(D_5290, "kS", ref _ic5547[777])));
w1_5545 = (1.15 * ToNum(GetC(D_5290, "kS", ref _ic5547[778])));
PushC(tips_5322, ref _mc5548[642], t3_5535);
Call(set_5292, V.Undef, e_5532, ((V)("d")), Call(polyD_16, V.Undef, Arr(Arr(Add(a_5537.Get(0), ((V)((nx_5542 * w0_5544)))), Add(a_5537.Get(1), ((V)((ny_5543 * w0_5544))))), Arr(Add(b_5538.Get(0), ((V)((nx_5542 * w1_5545)))), Add(b_5538.Get(1), ((V)((ny_5543 * w1_5545))))), Arr(((V)((ToNum(b_5538.Get(0)) - (nx_5542 * w1_5545)))), ((V)((ToNum(b_5538.Get(1)) - (ny_5543 * w1_5545))))), Arr(((V)((ToNum(a_5537.Get(0)) - (nx_5542 * w0_5544)))), ((V)((ToNum(a_5537.Get(1)) - (ny_5543 * w0_5544))))))));
return default;
}, 2, "", true));
hd_5323 = JsStrBuf.Local("");
if ((lf_5318 > 0.04)) {
Tup m3_5549 = default;
Tup b3_5550 = default;
m3_5549 = new Tup(((V)((ToNum(Add(GetI(GetI(tips_5322, 0), 0), GetI(GetI(tips_5322, 1), 0))) / 2D))), ((V)(((ToNum(Add(GetI(GetI(tips_5322, 0), 1), GetI(GetI(tips_5322, 1), 1))) / 2D) + 0.6))), zt_5316);
b3_5550 = new Tup(((V)(48D)), ((V)((ToNum(YB_5296) - 8D))), Add(zt_5316, ((V)(3D))));
{
double j_5551 = 0;
j_5551 = 0D;
while (true) {
if (!((j_5551 < 4D))) break;
V Q_5553 = default;
Q_5553 = Arr();
{
double i_5554 = 0;
i_5554 = 0D;
while (true) {
if (!((i_5554 <= 16D))) break;
double u_5556 = 0;
V x_5557 = default;
V y_5558 = default;
V z_5559 = default;
u_5556 = (i_5554 / 16D);
x_5557 = Add(Add(Add(m3_5549.Get(0), ((V)(((ToNum(b3_5550.Get(0)) - ToNum(m3_5549.Get(0))) * u_5556)))), ((V)((((j_5551 - 1.5) * 1.1) * u_5556)))), ((V)(((1.2 * FdLibm.Sin((((u_5556 * 10D) + (j_5551 * 1.9)) + (ToNum(ts_5301) * 4D)))) * FdLibm.Sin((u_5556 * System.Math.PI))))));
y_5558 = Add(m3_5549.Get(1), ((V)(((ToNum(b3_5550.Get(1)) - ToNum(m3_5549.Get(1))) * u_5556))));
z_5559 = Add(m3_5549.Get(2), ((V)(((ToNum(b3_5550.Get(2)) - ToNum(m3_5549.Get(2))) * u_5556))));
PushC(Q_5553, ref _mc5334[644], Call(PE_5298, V.Undef, x_5557, y_5558, z_5559));
i_5554++;
}
}
hd_5323.V(Call(runs_21, V.Undef, Q_5553, InvokeC(Q_5553, "map", ref _mc5334[645], Fn((V _arrowThis5566, int _argc5560, V _a5562, V _a5563, V _a5564, V _a5565, V[] _rest5561) => {
return (true ? V.True : V.False);
}, 0, "", true))));
j_5551++;
}
}
}
Call(set_5292, V.Undef, GetC(B_5289, "hang", ref _ic5335[780]), ((V)("d")), (((V)(hd_5323.Str)) is var _t5567 && Truthy(_t5567) ? _t5567 : ((V)("M0 0"))));
Call(set_5292, V.Undef, GetC(B_5289, "hang2", ref _ic5335[781]), ((V)("d")), (((V)(hd_5323.Str)) is var _t5568 && Truthy(_t5568) ? _t5568 : ((V)("M0 0"))));
PushC(L_5315, ref _mc5334[646], Lit(ref _sh[193], _ln[193], ((V)("st")), GetC(B_5289, "SG", ref _ic5335[782]), Add(Call(Z3_5291, V.Undef, ((V)(70D)), ((V)((ToNum(YB_5296) - 12D))), zt_5316), ((V)(1D)))));
InvokeC(L_5315, "sort", ref _mc5334[647], Fn((V _arrowThis5577, int _argc5569, V a_5575, V b_5576, V _a5573, V _a5574, V[] _rest5570) => {
IC[] _ic5578 = _ic;
return ((V)((ToNum(GetC(a_5575, "z", ref _ic5578[783])) - ToNum(GetC(b_5576, "z", ref _ic5578[784])))));
}, 2, "", true));
InvokeC(SN_45, "order", ref _mc5334[648], GetC(B_5289, "TG", ref _ic5335[785]), L_5315);
FA_5324 = InvokeC(GetC(SN_45, "h", ref _ic5335[786]), "frontArc", ref _mc5334[649], D_5290, ((V)(37D)), YR_5295, ((V)(72D)));
Call(set_5292, V.Undef, GetC(B_5289, "rimF", ref _ic5335[787]), ((V)("d")), (GtN(GetLen(FA_5324), 1D) ? Call(polyW_18, V.Undef, InvokeC(InvokeC(FA_5324, "map", ref _mc5334[653], Fn((V _arrowThis5594, int _argc5587, V f_5593, V _a5590, V _a5591, V _a5592, V[] _rest5588) => {
return Call(RP_5302, V.Undef, ((V)(37.2)), YR_5295, f_5593);
}, 1, "", true)), "concat", ref _mc5334[654], InvokeC(InvokeC(InvokeC(FA_5324, "slice", ref _mc5334[650]), "reverse", ref _mc5334[651]), "map", ref _mc5334[652], Fn((V _arrowThis5586, int _argc5579, V f_5585, V _a5582, V _a5583, V _a5584, V[] _rest5580) => {
return Call(RP_5302, V.Undef, ((V)(33.4)), YB_5296, f_5585);
}, 1, "", true)))) : ((V)("M0 0"))));
Call(set_5292, V.Undef, GetC(B_5289, "rimL", ref _ic5335[788]), ((V)("d")), (GtN(GetLen(FA_5324), 1D) ? Call(runs_21, V.Undef, InvokeC(FA_5324, "map", ref _mc5334[655], Fn((V _arrowThis5602, int _argc5595, V f_5601, V _a5598, V _a5599, V _a5600, V[] _rest5596) => {
return Call(RP_5302, V.Undef, ((V)(36.3)), ((V)((ToNum(YR_5295) - 0.05))), f_5601);
}, 1, "", true)), InvokeC(FA_5324, "map", ref _mc5334[656], Fn((V _arrowThis5609, int _argc5603, V _a5605, V _a5606, V _a5607, V _a5608, V[] _rest5604) => {
return (true ? V.True : V.False);
}, 0, "", true))) : ((V)("M0 0"))));
return default;
}, 2, "draw", false)).V, ref _ic52[789]);
SetC(MODELS_44, "flossie", NewObj(2).Put("setup", Fn((V _self5610, int _argc5611, V S_5617, V _a5614, V _a5615, V _a5616, V[] _rest5612) => {
MC[] _mc5653 = _mc;
IC[] _ic5675 = _ic;
V sk_5618 = default;
V C_5619 = default;
double R_5620 = 0;
V pf_5621 = default;
V PF_5622 = default;
V BF_5623 = default;
V fP_5624 = default;
V fB_5625 = default;
V st_5626 = default;
V stick_5627 = default;
V sts_5628 = default;
V BG_5629 = default;
V FG_5630 = default;
V sP_5631 = default;
V sB_5632 = default;
V PU_5633 = default;
double n_5634 = 0;
V wisp_5635 = default;
V wisp2_5636 = default;
V spk_5637 = default;
if (_self5610.IsNullish) _self5610 = GlobalV;
{ V _t5638 = S_5617;
if (_t5638.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5638));
{ V _t5639 = Get(_t5638, "sk");
sk_5618 = _t5639; } }
C_5619 = Arr(((V)(50D)), ((V)(51D)));
R_5620 = 28D;
pf_5621 = InvokeC(S_5617, "hide", ref _mc5653[659], Fn((V _arrowThis5647, int _argc5640, V q_5646, V _a5643, V _a5644, V _a5645, V[] _rest5641) => {
MC[] _mc5651 = _mc;
IC[] _ic5648 = _ic;
return (((GetC(q_5646, "inBody", ref _ic5648[790]) is var _t5649 && !Truthy(_t5649) ? _t5649 : (SEqS(GetC(q_5646, "tag", ref _ic5648[791]), "circle") ? V.True : V.False)) is var _t5650 && !Truthy(_t5650) ? _t5650 : (!SEq(q_5646, GetC(S_5617, "sk", ref _ic5648[792])) ? V.True : V.False)) is var _t5652 && !Truthy(_t5652) ? _t5652 : InvokeC(NewRegExp(RX2, "^url", ""), "test", ref _mc5651[658], InvokeC(S_5617, "f", ref _mc5651[657], q_5646)));
}, 1, "", true));
PF_5622 = (InvokeC(pf_5621, "find", ref _mc5653[664], Fn((V _arrowThis5661, int _argc5654, V q_5660, V _a5657, V _a5658, V _a5659, V[] _rest5655) => {
MC[] _mc5662 = _mc;
return (InvokeC(NewRegExp(RX13, "#p_", ""), "test", ref _mc5662[661], InvokeC(S_5617, "f", ref _mc5662[660], q_5660)) is var _t5663 && Truthy(_t5663) ? _t5663 : InvokeC(NewRegExp(RX14, "url\\(#p", ""), "test", ref _mc5662[663], InvokeC(S_5617, "f", ref _mc5662[662], q_5660)));
}, 1, "", true)) is var _t5664 && Truthy(_t5664) ? _t5664 : NewObj(0).V);
BF_5623 = (InvokeC(pf_5621, "find", ref _mc5653[667], Fn((V _arrowThis5672, int _argc5665, V q_5671, V _a5668, V _a5669, V _a5670, V[] _rest5666) => {
MC[] _mc5673 = _mc;
return InvokeC(NewRegExp(RX15, "url\\(#b", ""), "test", ref _mc5673[666], InvokeC(S_5617, "f", ref _mc5673[665], q_5671));
}, 1, "", true)) is var _t5674 && Truthy(_t5674) ? _t5674 : NewObj(0).V);
fP_5624 = (Truthy(GetC(PF_5622, "e", ref _ic5675[793])) ? InvokeC(S_5617, "f", ref _mc5653[668], PF_5622) : ((V)("#ffbede")));
fB_5625 = (Truthy(GetC(BF_5623, "e", ref _ic5675[794])) ? InvokeC(S_5617, "f", ref _mc5653[669], BF_5623) : ((V)("#b8e0ff")));
st_5626 = GetI(InvokeC(S_5617, "hide", ref _mc5653[672], Fn((V _arrowThis5683, int _argc5676, V q_5682, V _a5679, V _a5680, V _a5681, V[] _rest5677) => {
MC[] _mc5685 = _mc;
IC[] _ic5684 = _ic;
return (GetC(q_5682, "inBody", ref _ic5684[795]) is var _t5686 && !Truthy(_t5686) ? _t5686 : InvokeC(NewRegExp(RX16, "^M46 74", ""), "test", ref _mc5685[671], InvokeC(S_5617, "d", ref _mc5685[670], q_5682)));
}, 1, "", true)), 0);
InvokeC(S_5617, "hide", ref _mc5653[676], Fn((V _arrowThis5694, int _argc5687, V q_5693, V _a5690, V _a5691, V _a5692, V[] _rest5688) => {
MC[] _mc5696 = _mc;
IC[] _ic5695 = _ic;
return (GetC(q_5693, "inBody", ref _ic5695[796]) is var _t5697 && !Truthy(_t5697) ? _t5697 : (((SEqS(InvokeC(S_5617, "s", ref _mc5696[673], q_5693), "#ff8ac4") || SEqS(InvokeC(S_5617, "s", ref _mc5696[674], q_5693), "#ffffff")) || SEqS(InvokeC(S_5617, "s", ref _mc5696[675], q_5693), "#b8e0ff")) ? V.True : V.False));
}, 1, "", true));
InvokeC(S_5617, "hide", ref _mc5653[677], Fn((V _arrowThis5705, int _argc5698, V q_5704, V _a5701, V _a5702, V _a5703, V[] _rest5699) => {
IC[] _ic5706 = _ic;
return ((((!(Truthy(GetC(q_5704, "inBody", ref _ic5706[797]))) && SEqS(GetC(q_5704, "tag", ref _ic5706[798]), "path")) && SEqS(GetC(q_5704, "role", ref _ic5706[799]), "face")) && LtN(GetC(q_5704, "cy", ref _ic5706[800]), 40D)) ? V.True : V.False);
}, 1, "", true));
stick_5627 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[194], _ln[194], (Truthy(st_5626) ? InvokeC(S_5617, "f", ref _mc5653[678], st_5626) : ((V)("#ffffff")))), GetC(S_5617, "gB", ref _ic5675[801]));
sts_5628 = Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[195], _ln[195], ((V)("none")), ((V)("#ff8ac4")), ((V)(1.3)), ((V)("round"))), GetC(S_5617, "gB", ref _ic5675[802]));
BG_5629 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, GetC(S_5617, "gB", ref _ic5675[803]));
FG_5630 = InvokeC(S_5617, "g", ref _mc5653[679]);
sP_5631 = InvokeC(S_5617, "rgrad", ref _mc5653[680], ((V)("flp")), Arr(Arr(((V)(0D)), ((V)("#fff3f9"))), Arr(((V)(0.55)), ((V)("#ffcbe5"))), Arr(((V)(1D)), ((V)("#f7afd3")))), Lit(ref _sh[196], _ln[196], ((V)("42%")), ((V)("36%")), ((V)("68%"))));
sB_5632 = InvokeC(S_5617, "rgrad", ref _mc5653[681], ((V)("flb")), Arr(Arr(((V)(0D)), ((V)("#f4fbff"))), Arr(((V)(0.55)), ((V)("#cbe8ff"))), Arr(((V)(1D)), ((V)("#a6d2f6")))), Lit(ref _sh[197], _ln[197], ((V)("42%")), ((V)("36%")), ((V)("68%"))));
PU_5633 = Arr();
n_5634 = 34D;
{
double i_5707 = 0;
i_5707 = 0D;
while (true) {
if (!((i_5707 < n_5634))) break;
double yy_5709 = 0;
double rr_5710 = 0;
double a_5711 = 0;
double dx_5712 = 0;
double dz_5713 = 0;
double dy_5714 = 0;
yy_5709 = (1D - ((2D * (i_5707 + 0.5)) / n_5634));
rr_5710 = System.Math.Sqrt((1D - (yy_5709 * yy_5709)));
a_5711 = (i_5707 * 2.39996);
dx_5712 = (rr_5710 * FdLibm.Cos(a_5711));
dz_5713 = (rr_5710 * FdLibm.Sin(a_5711));
dy_5714 = (-yy_5709);
if (((dz_5713 > 0.3) && (dy_5714 > (-0.55)))) {
goto _cont5708;
}
if ((dy_5714 > 0.8)) {
goto _cont5708;
}
PushC(PU_5633, ref _mc5653[682], Lit(ref _sh[198], _ln[198], Arr(((V)(dx_5712)), ((V)(dy_5714)), ((V)(dz_5713))), ((V)(((R_5620 - 3D) + (ToNum(Call(rnd_22, V.Undef, ((V)(i_5707)))) * 3D)))), ((V)((10D + (ToNum(Call(rnd_22, V.Undef, ((V)((i_5707 * 3D))))) * 4D)))), (((i_5707 % 3D) == 1D) ? sB_5632 : sP_5631), ((V)(JsStrBuf.Begin().S("u").N(i_5707).End()))));
_cont5708: ;
i_5707++;
}
}
InvokeC(PU_5633, "forEach", ref _mc5653[683], Fn((V _arrowThis5722, int _argc5715, V o_5721, V _a5718, V _a5719, V _a5720, V[] _rest5716) => {
IC[] _ic5723 = _ic;
SetC(o_5721, "e", Call(el_14, V.Undef, ((V)("path")), Lit(ref _sh[199], _ln[199], GetC(o_5721, "c", ref _ic5723[804])), BG_5629), ref _ic5723[805]);
return default;
}, 1, "", true));
wisp_5635 = InvokeC(S_5617, "path", ref _mc5653[684], Lit(ref _sh[200], _ln[200], ((V)("none")), ((V)("#ffffff")), ((V)(1.4)), ((V)(0.55)), ((V)("round"))));
wisp2_5636 = InvokeC(S_5617, "path", ref _mc5653[685], Lit(ref _sh[201], _ln[201], ((V)("none")), ((V)("#b8e0ff")), ((V)(1.8)), ((V)(0.85)), ((V)("round"))));
spk_5637 = InvokeC(S_5617, "path", ref _mc5653[686], Lit(ref _sh[202], _ln[202], ((V)("#ffffff")), ((V)(0.95))));
return Lit(ref _sh[203], _ln[203], C_5619, ((V)(R_5620)), PU_5633, BG_5629, FG_5630, stick_5627, sts_5628, wisp_5635, wisp2_5636, spk_5637, ((V)(28D)), ((V)(30D)), ((V)(76D)), Fn((V _arrowThis5731, int _argc5724, V y_5730, V _a5727, V _a5728, V _a5729, V[] _rest5725) => {
return ((V)(System.Math.Sqrt(Max(0D, ((R_5620 * R_5620) - ((ToNum(y_5730) - ToNum(GetI(C_5619, 1))) * (ToNum(y_5730) - ToNum(GetI(C_5619, 1)))))))));
}, 1, "rT", true), Fn((V _arrowThis5740, int _argc5732, V dx_5738, V dy_5739, V _a5736, V _a5737, V[] _rest5733) => {
return ((V)((System.Math.Sqrt(Max(0D, (((R_5620 * R_5620) - (ToNum(dx_5738) * ToNum(dx_5738))) - (ToNum(dy_5739) * ToNum(dy_5739))))) + 0.3)));
}, 2, "zE", true));
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self5741, int _argc5742, V B_5748, V D_5749, V _a5746, V _a5747, V[] _rest5743) => {
MC[] _mc5771 = _mc;
IC[] _ic5772 = _ic;
V P3_5750 = default;
V Z3_5751 = default;
V set_5752 = default;
V C_5753 = default;
V R_5754 = default;
V fl_5755 = default;
double sw_5756 = 0;
V ts_5757 = default;
V sp_5758 = default;
JsStrBuf sd_5759 = null;
V L_5760 = default;
V S3_5761 = default;
V wl_5762 = default;
JsStrBuf kd_5763 = null;
if (_self5741.IsNullish) _self5741 = GlobalV;
{ V _t5764 = D_5749;
if (_t5764.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5764));
{ V _t5765 = Get(_t5764, "P3");
P3_5750 = _t5765; }
{ V _t5766 = Get(_t5764, "Z3");
Z3_5751 = _t5766; }
{ V _t5767 = Get(_t5764, "set");
set_5752 = _t5767; } }
{ V _t5768 = B_5748;
if (_t5768.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5768));
{ V _t5769 = Get(_t5768, "C");
C_5753 = _t5769; }
{ V _t5770 = Get(_t5768, "R");
R_5754 = _t5770; } }
fl_5755 = Call(clamp_12, V.Undef, InvokeC(D_5749, "bv", ref _mc5771[688], ((V)("fluff"))), ((V)(0D)), ((V)(1.6)));
sw_5756 = (ToNum(InvokeC(D_5749, "bv", ref _mc5771[689], ((V)("swirl")))) * TAU_9);
ts_5757 = GetC(D_5749, "ts", ref _ic5772[806]);
sp_5758 = Arr();
{
double i_5773 = 0;
i_5773 = 0D;
while (true) {
if (!((i_5773 <= 8D))) break;
double th_5775 = 0;
double cr_5776 = 0;
th_5775 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_5773) / 8D));
cr_5776 = FdLibm.Cos(th_5775);
{
double k_5777 = 0;
k_5777 = 0D;
while (true) {
if (!((k_5777 < 20D))) break;
double f_5779 = 0;
f_5779 = ((k_5777 / 20D) * TAU_9);
PushC(sp_5758, ref _mc5771[690], Call(P3_5750, V.Undef, Add(GetI(C_5753, 0), ((V)(((ToNum(R_5754) * cr_5776) * FdLibm.Sin(f_5779))))), Add(GetI(C_5753, 1), ((V)((ToNum(R_5754) * FdLibm.Sin(th_5775))))), ((V)(((ToNum(R_5754) * cr_5776) * FdLibm.Cos(f_5779))))));
k_5777++;
}
}
i_5773++;
}
}
SetC(B_5748, "d", InvokeC(D_5749, "hull", ref _mc5771[691], sp_5758), ref _ic5772[807]);
Call(set_5752, V.Undef, GetC(B_5748, "stick", ref _ic5772[808]), ((V)("d")), InvokeC(GetC(SN_45, "h", ref _ic5772[809]), "tubeD", ref _mc5771[692], D_5749, Arr(Arr(((V)(50D)), ((V)(76D)), ((V)(0D))), Arr(((V)(50D)), ((V)(97.4)), ((V)(0D)))), Arr(((V)(3.7)), ((V)(3.3)))));
sd_5759 = new JsStrBuf("");
InvokeC(Arr(((V)(80D)), ((V)(85.5)), ((V)(91D)), ((V)(96D))), "forEach", ref _mc5771[695], Fn((V _arrowThis5787, int _argc5780, V y0_5786, V _a5783, V _a5784, V _a5785, V[] _rest5781) => {
MC[] _mc5795 = _mc;
V Q_5788 = default;
V ok_5789 = default;
Q_5788 = Arr();
ok_5789 = Arr();
{
double j_5790 = 0;
j_5790 = 0D;
while (true) {
if (!((j_5790 <= 8D))) break;
double a_5792 = 0;
V y_5793 = default;
double r_5794 = 0;
a_5792 = ((-1.4) + ((j_5790 / 8D) * 2.8));
y_5793 = Add(y0_5786, ((V)((j_5790 * 0.42))));
r_5794 = 3.75;
PushC(Q_5788, ref _mc5795[693], Call(P3_5750, V.Undef, ((V)((50D + (r_5794 * FdLibm.Sin(a_5792))))), y_5793, ((V)((r_5794 * FdLibm.Cos(a_5792))))));
PushC(ok_5789, ref _mc5795[694], (GtN(Invoke(D_5749, "facing", ((V)((50D + (r_5794 * FdLibm.Sin(a_5792))))), y_5793, ((V)((r_5794 * FdLibm.Cos(a_5792)))), ((V)(FdLibm.Sin(a_5792))), ((V)(0D)), ((V)(FdLibm.Cos(a_5792)))), 0D) ? V.True : V.False));
j_5790++;
}
}
sd_5759.V(Call(runs_21, V.Undef, Q_5788, ok_5789));
return default;
}, 1, "", true));
Call(set_5752, V.Undef, GetC(B_5748, "sts", ref _ic5772[810]), ((V)("d")), (((V)(sd_5759.Str)) is var _t5796 && Truthy(_t5796) ? _t5796 : ((V)("M0 0"))));
L_5760 = InvokeC(InvokeC(GetC(B_5748, "PU", ref _ic5772[827]), "map", ref _mc5771[696], Fn((V _arrowThis5815, int _argc5807, V o_5813, V i_5814, V _a5811, V _a5812, V[] _rest5808) => {
IC[] _ic5827 = _ic;
double ca_5816 = 0;
double sa_5817 = 0;
double dx_5818 = 0;
double dz_5819 = 0;
double rho_5820 = 0;
double up_5821 = 0;
V x_5822 = default;
double y_5823 = 0;
double z_5824 = 0;
V c_5825 = default;
V zz_5826 = default;
ca_5816 = FdLibm.Cos(sw_5756);
sa_5817 = FdLibm.Sin(sw_5756);
dx_5818 = ((ToNum(GetI(GetC(o_5813, "d", ref _ic5827[813]), 0)) * ca_5816) + (ToNum(GetI(GetC(o_5813, "d", ref _ic5827[814]), 2)) * sa_5817));
dz_5819 = (((-ToNum(GetI(GetC(o_5813, "d", ref _ic5827[815]), 0))) * sa_5817) + (ToNum(GetI(GetC(o_5813, "d", ref _ic5827[816]), 2)) * ca_5816));
rho_5820 = ((ToNum(GetC(o_5813, "rho", ref _ic5827[817])) * (1D + (ToNum(fl_5755) * 0.1))) + (FdLibm.Sin(ToNum(Add(((V)((ToNum(ts_5757) * 1.3))), i_5814))) * 0.4));
up_5821 = H408((-ToNum(GetI(GetC(o_5813, "d", ref _ic5827[818]), 1))), 0D, 1D);
x_5822 = Add(Add(GetI(C_5753, 0), ((V)((rho_5820 * dx_5818)))), ((V)(((ToNum(GetC(D_5749, "ox", ref _ic5827[819])) * 0.2) * up_5821))));
y_5823 = (ToNum(Add(GetI(C_5753, 1), ((V)((rho_5820 * ToNum(GetI(GetC(o_5813, "d", ref _ic5827[820]), 1))))))) - ((ToNum(GetC(D_5749, "oy", ref _ic5827[821])) * 0.25) * up_5821));
z_5824 = (rho_5820 * dz_5819);
c_5825 = Call(P3_5750, V.Undef, x_5822, ((V)(y_5823)), ((V)(z_5824)));
zz_5826 = Call(Z3_5751, V.Undef, x_5822, ((V)(y_5823)), ((V)(z_5824)));
Call(set_5752, V.Undef, GetC(o_5813, "e", ref _ic5827[822]), ((V)("d")), Call(circD_19, V.Undef, c_5825, ((V)(((ToNum(GetC(o_5813, "r", ref _ic5827[823])) * (1D + (ToNum(fl_5755) * 0.22))) * ToNum(GetC(D_5749, "kS", ref _ic5827[824])))))));
return Lit(ref _sh[204], _ln[204], GetC(o_5813, "id", ref _ic5827[825]), GetC(o_5813, "e", ref _ic5827[826]), zz_5826);
return default;
}, 2, "", true)), "sort", ref _mc5771[697], Fn((V _arrowThis5805, int _argc5797, V a_5803, V b_5804, V _a5801, V _a5802, V[] _rest5798) => {
IC[] _ic5806 = _ic;
return ((V)((ToNum(GetC(a_5803, "z", ref _ic5806[811])) - ToNum(GetC(b_5804, "z", ref _ic5806[812])))));
}, 2, "", true));
InvokeC(L_5760, "forEach", ref _mc5771[699], Fn((V _arrowThis5835, int _argc5828, V l_5834, V _a5831, V _a5832, V _a5833, V[] _rest5829) => {
MC[] _mc5838 = _mc;
IC[] _ic5837 = _ic;
V tg_5836 = default;
tg_5836 = (GtN(GetC(l_5834, "z", ref _ic5837[830]), 6D) ? GetC(B_5748, "FG", ref _ic5837[828]) : GetC(B_5748, "BG", ref _ic5837[829]));
if (!SEq(GetC(GetC(l_5834, "e", ref _ic5837[831]), "parentNode", ref _ic5837[832]), tg_5836)) {
InvokeC(tg_5836, "appendChild", ref _mc5838[698], GetC(l_5834, "e", ref _ic5837[833]));
}
return default;
}, 1, "", true));
InvokeC(SN_45, "order", ref _mc5771[701], GetC(B_5748, "BG", ref _ic5772[834]), InvokeC(L_5760, "filter", ref _mc5771[700], Fn((V _arrowThis5846, int _argc5839, V l_5845, V _a5842, V _a5843, V _a5844, V[] _rest5840) => {
IC[] _ic5847 = _ic;
return (LeN(GetC(l_5845, "z", ref _ic5847[835]), 6D) ? V.True : V.False);
}, 1, "", true)));
InvokeC(SN_45, "order", ref _mc5771[703], GetC(B_5748, "FG", ref _ic5772[836]), InvokeC(L_5760, "filter", ref _mc5771[702], Fn((V _arrowThis5855, int _argc5848, V l_5854, V _a5851, V _a5852, V _a5853, V[] _rest5849) => {
IC[] _ic5856 = _ic;
return (GtN(GetC(l_5854, "z", ref _ic5856[837]), 6D) ? V.True : V.False);
}, 1, "", true)));
S3_5761 = FnTup((V _arrowThis5865, int _argc5857, V x_5863, V y_5864, V _a5861, V _a5862, V[] _rest5858) => {
double dz_5866 = 0;
dz_5866 = System.Math.Sqrt(Max(0D, (((ToNum(R_5754) * ToNum(R_5754)) - ((ToNum(x_5863) - ToNum(GetI(C_5753, 0))) * (ToNum(x_5863) - ToNum(GetI(C_5753, 0))))) - ((ToNum(y_5864) - ToNum(GetI(C_5753, 1))) * (ToNum(y_5864) - ToNum(GetI(C_5753, 1)))))));
return new Tup(Call(P3_5750, V.Undef, x_5863, y_5864, ((V)((dz_5866 + 0.2)))), (GtN(Invoke(D_5749, "facing", x_5863, y_5864, ((V)(dz_5866)), ((V)((ToNum(x_5863) - ToNum(GetI(C_5753, 0))))), ((V)((ToNum(y_5864) - ToNum(GetI(C_5753, 1))))), ((V)(dz_5866))), 0.5) ? V.True : V.False));
return default;
}, 2, "", true);
wl_5762 = Fn((V _arrowThis5874, int _argc5867, V pts_5873, V _a5870, V _a5871, V _a5872, V[] _rest5868) => {
MC[] _mc5884 = _mc;
V Q_5875 = default;
Q_5875 = InvokeC(pts_5873, "map", ref _mc5884[704], FnTup((V _arrowThis5883, int _argc5876, V p_5882, V _a5879, V _a5880, V _a5881, V[] _rest5877) => {
return CallT(S3_5761, V.Undef, GetI(p_5882, 0), GetI(p_5882, 1));
}, 1, "", true));
return Call(runs_21, V.Undef, InvokeC(Q_5875, "map", ref _mc5884[705], Fn((V _arrowThis5892, int _argc5885, V q_5891, V _a5888, V _a5889, V _a5890, V[] _rest5886) => {
return GetI(q_5891, 0);
}, 1, "", true)), InvokeC(Q_5875, "map", ref _mc5884[706], Fn((V _arrowThis5900, int _argc5893, V q_5899, V _a5896, V _a5897, V _a5898, V[] _rest5894) => {
return GetI(q_5899, 1);
}, 1, "", true)));
return default;
}, 1, "", true);
Call(set_5752, V.Undef, GetC(B_5748, "wisp", ref _ic5772[838]), ((V)("d")), (Call(wl_5762, V.Undef, Arr(Arr(((V)(33D)), ((V)(40D))), Arr(((V)(38D)), ((V)(36D))), Arr(((V)(44D)), ((V)(34.5))), Arr(((V)(50D)), ((V)(35.5))), Arr(((V)(56D)), ((V)(37.5))), Arr(((V)(61D)), ((V)(37D))), Arr(((V)(66D)), ((V)(34D))))) is var _t5901 && Truthy(_t5901) ? _t5901 : ((V)("M0 0"))));
Call(set_5752, V.Undef, GetC(B_5748, "wisp2", ref _ic5772[839]), ((V)("d")), (Call(wl_5762, V.Undef, Arr(Arr(((V)(28D)), ((V)(70D))), Arr(((V)(33D)), ((V)(73D))), Arr(((V)(38D)), ((V)(74.5))), Arr(((V)(43D)), ((V)(73D))), Arr(((V)(47D)), ((V)(71D))))) is var _t5902 && Truthy(_t5902) ? _t5902 : ((V)("M0 0"))));
kd_5763 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)(24D)), ((V)(20D)), ((V)(0D))), Arr(((V)(78D)), ((V)(16D)), ((V)(1.7))), Arr(((V)(88D)), ((V)(36D)), ((V)(3.1)))), "forEach", ref _mc5771[707], Fn((V _arrowThis5916, int _argc5903, V _a5905, V _a5906, V _a5907, V _a5908, V[] _rest5904) => {
IC[] _ic5920 = _ic;
double a_5917 = 0;
double s_5918 = 0;
Tup p_5919 = default;
V x_5911 = default;
V y_5913 = default;
V ph_5915 = default;
{ V _t5909 = ListOf(_a5905);
{ V _t5910 = GetIdx(_t5909, 0D);
x_5911 = _t5910; }
{ V _t5912 = GetIdx(_t5909, 1D);
y_5913 = _t5912; }
{ V _t5914 = GetIdx(_t5909, 2D);
ph_5915 = _t5914; }
}
a_5917 = Max(0D, FdLibm.Sin(ToNum(Add(((V)((ToNum(ts_5757) * 2.1))), ph_5915))));
s_5918 = ((1.2 + (1.4 * a_5917)) * ToNum(GetC(D_5749, "kS", ref _ic5920[840])));
p_5919 = CallT(P3_5750, V.Undef, x_5911, y_5913, ((V)(0D)));
if ((a_5917 > 0.05)) {
kd_5763.S("M").N(H103(ToNum(p_5919.Get(0)))).S(" ").N(H103((ToNum(p_5919.Get(1)) - s_5918))).S("L").N(H103(ToNum(Add(p_5919.Get(0), ((V)((s_5918 * 0.3))))))).S(" ").N(H103((ToNum(p_5919.Get(1)) - (s_5918 * 0.3)))).S("L").N(H103(ToNum(Add(p_5919.Get(0), ((V)(s_5918)))))).S(" ").N(H103(ToNum(p_5919.Get(1)))).S("L").N(H103(ToNum(Add(p_5919.Get(0), ((V)((s_5918 * 0.3))))))).S(" ").N(H103(ToNum(Add(p_5919.Get(1), ((V)((s_5918 * 0.3))))))).S("L").N(H103(ToNum(p_5919.Get(0)))).S(" ").N(H103(ToNum(Add(p_5919.Get(1), ((V)(s_5918)))))).S("L").N(H103((ToNum(p_5919.Get(0)) - (s_5918 * 0.3)))).S(" ").N(H103(ToNum(Add(p_5919.Get(1), ((V)((s_5918 * 0.3))))))).S("L").N(H103((ToNum(p_5919.Get(0)) - s_5918))).S(" ").N(H103(ToNum(p_5919.Get(1)))).S("L").N(H103((ToNum(p_5919.Get(0)) - (s_5918 * 0.3)))).S(" ").N(H103((ToNum(p_5919.Get(1)) - (s_5918 * 0.3)))).S("Z");
}
return default;
}, 1, "", true));
Call(set_5752, V.Undef, GetC(B_5748, "spk", ref _ic5772[841]), ((V)("d")), (((V)(kd_5763.Str)) is var _t5921 && Truthy(_t5921) ? _t5921 : ((V)("M0 0"))));
return default;
}, 2, "draw", false)).V, ref _ic52[842]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
