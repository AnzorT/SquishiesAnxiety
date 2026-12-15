// reno-plus19.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus19_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        static System.Text.RegularExpressions.Regex RX1;
        static System.Text.RegularExpressions.Regex RX2;
        static System.Text.RegularExpressions.Regex RX3;
        static System.Text.RegularExpressions.Regex RX4;
        static System.Text.RegularExpressions.Regex RX5;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("\"", "g");
RX1 = JsRegExp.Compile(">", "g");
RX2 = JsRegExp.Compile("<", "g");
RX3 = JsRegExp.Compile("&", "g");
RX4 = JsRegExp.Compile("stroke=\"#bdb3a0\"", "");
RX5 = JsRegExp.Compile("fill=\"[^\"]*\"", "g");
_ic = NewIC(104);
_mc = NewMC(134);
_sh = new Shape[76];
_ln = new string[][] {
new string[] { "top", "ao", "board" },
new string[] { "mat", "sup", "defs", "board", "ro" },
new string[] { "top", "ao", "board" },
new string[] { "mat", "sup", "defs", "board", "ro" },
new string[] { "top", "ao", "board" },
new string[] { "mat", "sup", "board", "ro" },
new string[] { "top", "ao", "board" },
new string[] { "mat", "smat", "defs", "board", "ro" },
new string[] { "top", "ao", "board" },
new string[] { "mat", "defs", "board", "ro" },
new string[] { "vb", "s" },
new string[] { "vb", "s" },
new string[] { "vb", "s" },
new string[] { "vb", "s" },
new string[] { "vb", "s" },
new string[] { "g", "e", "t" },
new string[] { "lpaper", "lsage", "lwain", "lherr", "lmarb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "dx", "dy", "op" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "mat", "n", "capCol", "cap" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "dx", "dy", "op" },
new string[] { "f", "r", "l", "t" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "dx", "dy", "op" },
new string[] { "f" },
new string[] { "f" },
new string[] { "c", "w", "h", "d", "r", "col", "hole", "dec" },
new string[] { "t", "g", "e" },
new string[] { "mat", "n" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "c", "w", "h", "d", "r", "col" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "r", "col", "dec" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "elev", "build" },
new string[] { "c", "w", "h", "d", "r", "col", "op", "olc", "olw", "olo", "edge" },
new string[] { "defs", "front", "bb" },
new string[] { "crack", "hung", "bay", "tint", "holo" },
new string[] { "vb", "svg" },
new string[] { "s12", "note" },
new string[] { "s12", "note" },
new string[] { "s12", "note" },
new string[] { "s12", "note" },
new string[] { "s12", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "w19", "live", "note" },
new string[] { "w19", "live", "note" },
new string[] { "w19", "live", "note" },
new string[] { "w19", "live", "note" },
new string[] { "w19", "live", "note" },
new string[] { "LIV-001", "LIV-021", "LIV-041", "LIV-061", "LIV-081", "LIV-004", "LIV-024", "LIV-044", "LIV-064", "LIV-084", "LIV-101", "LIV-102", "LIV-103", "LIV-104", "LIV-105", "LIV-012", "LIV-032", "LIV-052", "LIV-072", "LIV-092" },
new string[] { "DEF19", "WIN19", "winArt" }
};
Call(Named(boot_718 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic708 = _ic;
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V shade_11 = default;
V N_12 = default;
V H_13 = default;
double PI_14 = 0;
V cam_15 = default;
V an_16 = default;
V at_17 = default;
V SPL_18 = default;
V f1_19 = default;
V n4_20 = default;
V rep_21 = default;
V P2_22 = default;
V rng_23 = default;
V ext_24 = default;
V DEF12_25 = default;
V WD_26 = default;
V wsh_27 = default;
V innerW_28 = default;
V tile_29 = default;
V blot_30 = default;
V outlet_31 = default;
V BB_32 = default;
V SURF12_33 = default;
V box3_34 = default;
V cyl3_35 = default;
V sph_36 = default;
V pane_37 = default;
V xe_38 = default;
V T_39 = default;
V SCRIPT_40 = default;
V HAND_41 = default;
V SERIF_42 = default;
V DEF19_43 = default;
V capBoard_44 = default;
V swPlate_45 = default;
V scuffs_46 = default;
V sPaper_47 = default;
V sSage_48 = default;
V sWain_49 = default;
V sHerr_50 = default;
V sMarb_51 = default;
V MONTHS_52 = default;
V DAYS_53 = default;
V pizzaPhoto_54 = default;
V triArt_55 = default;
V archPts_56 = default;
V archD_57 = default;
V qt_58 = default;
V qw_59 = default;
V WDEF_60 = default;
V bev_61 = default;
V ring_62 = default;
V reveal_63 = default;
V sill_64 = default;
V cloud_65 = default;
V drift_66 = default;
V tree_67 = default;
V glassRef_68 = default;
V w12_69 = default;
V w32_70 = default;
V w52_71 = default;
V w72_72 = default;
V w92_73 = default;
V WIN19_74 = default;
V WMEMO_75 = default;
V winArt_76 = default;
V draw18_77 = default;
V edit18_78 = default;
if (_self1.IsNullish) _self1 = GlobalV;
sPaper_47 = Fn((V _self79, int _argc80, V _a82, V _a83, V _a84, V _a85, V[] _rest81) => {
MC[] _mc115 = _mc;
V R_86 = default;
JsStrBuf s_87 = null;
V sprig_88 = default;
V stain_89 = default;
V sup_90 = default;
if (_self79.IsNullish) _self79 = GlobalV;
R_86 = Call(rng_23, V.Undef, ((V)("lp19")));
s_87 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#ebe2ca\"/>").V(Call(blot_30, V.Undef, ((V)("lp19")), ((V)(30D)), Arr(((V)("#f1e9d4")), ((V)("#e1d6ba")), ((V)("#e8dec4"))), ((V)(0.3)), ((V)(3D)))).End());
{
double i_91 = 0;
i_91 = 0D;
while (true) {
if (!((i_91 < 10D))) break;
double x_93 = 0;
x_93 = (i_91 * 8D);
s_87.S(string.Concat("<rect x=\"", NumStr((x_93 + 0.6)), "\" width=\"3\" height=\"56\" fill=\"#d9cba8\" opacity=\"0.32\"/><rect x=\"", NumStr((x_93 + 5.3)), "\" width=\"0.2\" height=\"56\" fill=\"#c4b088\" opacity=\"0.5\"/><rect x=\"", NumStr((x_93 + 6.1)), "\" width=\"0.2\" height=\"56\" fill=\"#c4b088\" opacity=\"0.5\"/>"));
i_91++;
}
}
sprig_88 = Fn((V _arrowThis102, int _argc94, V x_100, V y_101, V _a98, V _a99, V[] _rest95) => {
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(f1_19, V.Undef, x_100)), " ", ToStr(Call(f1_19, V.Undef, y_101)), ")\"><path d=\"M0 1.3Q0.2 0.3 0 -0.6M0 0.5Q-0.6 0.2 -0.9 -0.3M0 0.7Q0.6 0.5 0.8 0\" stroke=\"#93a07a\" stroke-width=\"0.16\" fill=\"none\" opacity=\"0.75\"/><circle cy=\"-0.8\" r=\"0.45\" fill=\"#d39c98\" opacity=\"0.7\"/><circle cx=\"-0.95\" cy=\"-0.45\" r=\"0.3\" fill=\"#d39c98\" opacity=\"0.6\"/><circle cx=\"0.85\" cy=\"-0.1\" r=\"0.3\" fill=\"#d39c98\" opacity=\"0.6\"/><circle cy=\"-0.8\" r=\"0.14\" fill=\"#f3e2b0\"/></g>")));
}, 2, "", true);
{
double i_103 = 0;
i_103 = 0D;
while (true) {
if (!((i_103 < 10D))) break;
{
double j_105 = 0;
j_105 = (-1D);
while (true) {
if (!((j_105 < 8D))) break;
s_87.V(Call(sprig_88, V.Undef, ((V)(((i_103 * 8D) + 4.4))), ((V)((((j_105 * 8D) + ((i_103 % 2D) * 4D)) + 3D)))));
j_105++;
}
}
i_103++;
}
}
s_87.S("<rect width=\"80\" height=\"22\" fill=\"url(#lpy)\"/>");
InvokeC(Arr(((V)(0D)), ((V)(26.67)), ((V)(53.33)), ((V)(80D))), "forEach", ref _mc115[0], Fn((V _arrowThis114, int _argc107, V x_113, V _a110, V _a111, V _a112, V[] _rest108) => {
return ((V)(s_87.S(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, x_113)), " 0V56\" stroke=\"#b3a482\" stroke-width=\"0.14\" opacity=\"0.65\"/><path d=\"M", ToStr(Call(f1_19, V.Undef, Add(x_113, ((V)(0.18))))), " 0V56\" stroke=\"#ffffff\" stroke-width=\"0.12\" opacity=\"0.45\"/>")).Str));
}, 1, "", true));
s_87.S("<path d=\"M53.33 0V8.5L52.7 0Z\" fill=\"#000000\" opacity=\"0.18\" filter=\"url(#wb1)\"/><path d=\"M53.33 0V8Q54.3 4.6 55.6 0Z\" fill=\"#f7f0de\" stroke=\"#b3a482\" stroke-width=\"0.12\"/><path d=\"M53.6 0.6Q54.2 3.4 53.5 6.4\" stroke=\"#d8cba8\" stroke-width=\"0.14\" fill=\"none\"/>");
stain_89 = Fn((V _arrowThis126, int _argc116, V cx_122, V w_123, V h_124, V sd_125, V[] _rest117) => {
V Q_127 = default;
JsStrBuf d_128 = null;
Q_127 = Call(rng_23, V.Undef, sd_125);
d_128 = JsStrBuf.Local(string.Concat("M", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(cx_122) - (ToNum(w_123) / 2D)))))), " 0"));
{
double i_129 = 0;
i_129 = 1D;
while (true) {
if (!((i_129 < 10D))) break;
double t_131 = 0;
t_131 = (i_129 / 10D);
d_128.S(string.Concat("L", ToStr(Call(f1_19, V.Undef, ((V)(((ToNum(cx_122) - (ToNum(w_123) / 2D)) + (ToNum(w_123) * t_131)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)(((ToNum(h_124) * FdLibm.Sin((PI_14 * t_131))) * (0.72 + (0.4 * ToNum(Call(Q_127, V.Undef)))))))))));
i_129++;
}
}
return ((V)(string.Concat(d_128.Str, string.Concat("L", ToStr(Call(f1_19, V.Undef, Add(cx_122, ((V)((ToNum(w_123) / 2D)))))), " 0Z"))));
return default;
}, 4, "", true);
InvokeC(Arr(Arr(((V)(16D)), ((V)(15D)), ((V)(14D)), ((V)("st1"))), Arr(((V)(65D)), ((V)(9D)), ((V)(8D)), ((V)("st2")))), "forEach", ref _mc115[1], Fn((V _arrowThis147, int _argc132, V _a134, V _a135, V _a136, V _a137, V[] _rest133) => {
V d1_148 = default;
V d2_149 = default;
V cx_140 = default;
V w_142 = default;
V h_144 = default;
V sd_146 = default;
{ V _t138 = ListOf(_a134);
{ V _t139 = GetIdx(_t138, 0D);
cx_140 = _t139; }
{ V _t141 = GetIdx(_t138, 1D);
w_142 = _t141; }
{ V _t143 = GetIdx(_t138, 2D);
h_144 = _t143; }
{ V _t145 = GetIdx(_t138, 3D);
sd_146 = _t145; }
}
d1_148 = Call(stain_89, V.Undef, cx_140, w_142, h_144, sd_146);
d2_149 = Call(stain_89, V.Undef, Add(cx_140, ((V)(1D))), ((V)((ToNum(w_142) * 0.62))), ((V)((ToNum(h_144) * 0.6))), ((V)(JsStrBuf.Begin().V(sd_146).S("b").End())));
s_87.S(string.Concat("<path d=\"", ToStr(d1_148), "\" fill=\"#c4a670\" opacity=\"0.26\" filter=\"url(#wb2)\"/><path d=\"", ToStr(d1_148), "\" fill=\"none\" stroke=\"#977a46\" stroke-width=\"0.35\" opacity=\"0.42\" filter=\"url(#wb1)\"/><path d=\"", ToStr(d2_149), "\" fill=\"#b5955c\" opacity=\"0.2\" filter=\"url(#wb1)\"/><path d=\"", ToStr(d2_149), "\" fill=\"none\" stroke=\"#86683a\" stroke-width=\"0.22\" opacity=\"0.38\"/>"));
return default;
}, 1, "", true));
s_87.S("<path d=\"M31.2 22.6L32.6 21.4L34.4 22L35.2 23.8L33.8 25.2L31.8 24.6Z\" fill=\"#c9c2b2\"/><path d=\"M31.2 22.6L32.6 21.4L34.4 22L35.2 23.8L33.8 25.2L31.8 24.6Z\" fill=\"none\" stroke=\"#f7f0de\" stroke-width=\"0.22\"/><path d=\"M32.2 23.6l1.2 0.3\" stroke=\"#aaa294\" stroke-width=\"0.12\"/>");
InvokeC(Arr(Arr(((V)(40.5)), ((V)(15.2))), Arr(((V)(12.2)), ((V)(30.4))), Arr(((V)(45.6)), ((V)(15.4)))), "forEach", ref _mc115[2], Fn((V _arrowThis161, int _argc150, V _a152, V _a153, V _a154, V _a155, V[] _rest151) => {
V x_158 = default;
V y_160 = default;
{ V _t156 = ListOf(_a152);
{ V _t157 = GetIdx(_t156, 0D);
x_158 = _t157; }
{ V _t159 = GetIdx(_t156, 1D);
y_160 = _t159; }
}
return ((V)(s_87.S(string.Concat("<circle cx=\"", ToStr(x_158), "\" cy=\"", ToStr(y_160), "\" r=\"0.2\" fill=\"#5a4c38\"/><circle cx=\"", ToStr(Add(x_158, ((V)(0.06)))), "\" cy=\"", ToStr(Add(y_160, ((V)(0.06)))), "\" r=\"0.26\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.06\" opacity=\"0.6\"/>")).Str));
}, 1, "", true));
sup_90 = ((V)(s_87.Str));
s_87.V(Call(outlet_31, V.Undef, ((V)(47.4)), ((V)(46.3)), ((V)("#efe7d4")), ((V)("#5a5244"))));
return Lit(ref _sh[1], _ln[1], ((V)(s_87.Str)), sup_90, ((V)("<linearGradient id=\"lpy\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#cdb27a\" stop-opacity=\"0.16\"/><stop offset=\"1\" stop-color=\"#cdb27a\" stop-opacity=\"0\"/></linearGradient>")), ((V)("#dcd1b9")), Lit(ref _sh[0], _ln[0], ((V)(0.06)), ((V)(0.15)), Add(Call(capBoard_44, V.Undef, ((V)("#dcd1b9")), ((V)(0.9))), Call(scuffs_46, V.Undef, ((V)("lpb")), ((V)(16D)), ((V)("#9c917c")), ((V)("#ece4d2"))))));
return default;
}, 0, "sPaper", false);
sSage_48 = Fn((V _self162, int _argc163, V _a165, V _a166, V _a167, V _a168, V[] _rest164) => {
V R_169 = default;
JsStrBuf s_170 = null;
V sup_171 = default;
if (_self162.IsNullish) _self162 = GlobalV;
R_169 = Call(rng_23, V.Undef, ((V)("sg19")));
s_170 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#9caf8b\"/>").V(Call(blot_30, V.Undef, ((V)("sg19")), ((V)(30D)), Arr(((V)("#a7b996")), ((V)("#90a381")), ((V)("#a1b391"))), ((V)(0.32)), ((V)(3.4)))).End());
{
double i_172 = 0;
i_172 = 0D;
while (true) {
if (!((i_172 < 16D))) break;
s_170.S(string.Concat("<rect x=\"", NumStr((i_172 * 5D)), "\" width=\"5\" height=\"56\" fill=\"", (NumTruthy((i_172 % 2D)) ? "#ffffff" : "#000000"), "\" opacity=\"", ToStr(Call(f1_19, V.Undef, ((V)((0.008 + (ToNum(Call(R_169, V.Undef)) * 0.012)))))), "\"/>"));
i_172++;
}
}
s_170.S("<rect width=\"80\" height=\"56\" fill=\"url(#sgs)\"/>");
sup_171 = ((V)(s_170.Str));
s_170.V(Call(outlet_31, V.Undef, ((V)(36.2)), ((V)(46.4)), ((V)("#f3efe5")), ((V)("#6a665c"))));
if (NumTruthy(0D)) {
s_170.S("<g transform=\"translate(10.6 27.4)\"><circle cx=\"0.25\" cy=\"0.35\" r=\"1.3\" fill=\"#000000\" opacity=\"0.2\" filter=\"url(#wb1)\"/><circle r=\"1.2\" fill=\"#f3efe5\" stroke=\"#b9b3a2\" stroke-width=\"0.1\"/><circle r=\"0.78\" fill=\"#2d3b3f\"/><circle r=\"0.78\" fill=\"none\" stroke=\"#f0a64a\" stroke-width=\"0.14\" stroke-dasharray=\"1.5 3.4\"/><rect x=\"-0.34\" y=\"-0.16\" width=\"0.68\" height=\"0.3\" rx=\"0.06\" fill=\"#8fe8c4\"/><circle cx=\"-0.35\" cy=\"-0.5\" r=\"0.3\" fill=\"#ffffff\" opacity=\"0.3\"/></g>");
}
return Lit(ref _sh[3], _ln[3], ((V)(s_170.Str)), sup_171, ((V)("<pattern id=\"sgs\" width=\"1.5\" height=\"1.5\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.4\" cy=\"0.5\" r=\"0.2\" fill=\"#000000\" fill-opacity=\"0.06\"/><circle cx=\"1.1\" cy=\"1.1\" r=\"0.17\" fill=\"#ffffff\" fill-opacity=\"0.07\"/></pattern>")), ((V)("#f2eee3")), Lit(ref _sh[2], _ln[2], ((V)(0.07)), ((V)(0.12)), Add(Call(capBoard_44, V.Undef, ((V)("#f2eee3")), ((V)(1.4))), Call(scuffs_46, V.Undef, ((V)("sgb")), ((V)(8D)), ((V)("#c9c3b4")), ((V)("#ffffff"))))));
return default;
}, 0, "sSage", false);
sWain_49 = Fn((V _self174, int _argc175, V _a177, V _a178, V _a179, V _a180, V[] _rest176) => {
V UP_181 = default;
V PN_182 = default;
double CR_183 = 0;
double y0_184 = 0;
double y1_185 = 0;
V sup_186 = default;
JsStrBuf s_187 = null;
if (_self174.IsNullish) _self174 = GlobalV;
UP_181 = ((V)("#eee2c6"));
PN_182 = ((V)("#f2ede2"));
CR_183 = 31.2;
y0_184 = (CR_183 + 2.8);
y1_185 = (ToNum(BB_32) - 2.2);
sup_186 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect width=\"80\" height=\"56\" fill=\"", ToStr(UP_181), "\"/>")).V(Call(blot_30, V.Undef, ((V)("wn19")), ((V)(26D)), Arr(((V)("#f4ead2")), ((V)("#e5d8b8")), ((V)("#ebdfc2"))), ((V)(0.3)), ((V)(3D)))).End()));
s_187 = JsStrBuf.Local(JsStrBuf.Begin().V(sup_186).S(string.Concat("<rect y=\"", NumStr(CR_183), "\" width=\"80\" height=\"", NumStr((56D - CR_183)), "\" fill=\"", ToStr(PN_182), "\"/>")).End());
{
double i_188 = 0;
i_188 = 0D;
while (true) {
if (!((i_188 < 8D))) break;
double a_190 = 0;
double b_191 = 0;
double e_192 = 0;
a_190 = ((i_188 * 10D) + 1.7);
b_191 = ((i_188 * 10D) + 8.3);
e_192 = 0.55;
s_187.S(string.Concat("<rect x=\"", NumStr(a_190), "\" y=\"", NumStr(y0_184), "\" width=\"", ToStr(Call(f1_19, V.Undef, ((V)((b_191 - a_190))))), "\" height=\"", ToStr(Call(f1_19, V.Undef, ((V)((y1_185 - y0_184))))), "\" fill=\"", ToStr(Call(shade_11, V.Undef, PN_182, ((V)(0.96)))), "\"/>")).S(string.Concat("<path d=\"M", NumStr(a_190), " ", NumStr(y0_184), "H", NumStr(b_191), "L", ToStr(Call(f1_19, V.Undef, ((V)((b_191 - e_192))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((y0_184 + e_192))))), "H", ToStr(Call(f1_19, V.Undef, ((V)((a_190 + e_192))))), "Z\" fill=\"", ToStr(Call(shade_11, V.Undef, PN_182, ((V)(0.8)))), "\"/><path d=\"M", NumStr(a_190), " ", NumStr(y0_184), "V", ToStr(Call(f1_19, V.Undef, ((V)(y1_185)))), "L", ToStr(Call(f1_19, V.Undef, ((V)((a_190 + e_192))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((y1_185 - e_192))))), "V", ToStr(Call(f1_19, V.Undef, ((V)((y0_184 + e_192))))), "Z\" fill=\"", ToStr(Call(shade_11, V.Undef, PN_182, ((V)(0.87)))), "\"/>")).S(string.Concat("<path d=\"M", NumStr(b_191), " ", NumStr(y0_184), "V", ToStr(Call(f1_19, V.Undef, ((V)(y1_185)))), "L", ToStr(Call(f1_19, V.Undef, ((V)((b_191 - e_192))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((y1_185 - e_192))))), "V", ToStr(Call(f1_19, V.Undef, ((V)((y0_184 + e_192))))), "Z\" fill=\"#ffffff\" opacity=\"0.75\"/><path d=\"M", NumStr(a_190), " ", ToStr(Call(f1_19, V.Undef, ((V)(y1_185)))), "H", NumStr(b_191), "L", ToStr(Call(f1_19, V.Undef, ((V)((b_191 - e_192))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((y1_185 - e_192))))), "H", ToStr(Call(f1_19, V.Undef, ((V)((a_190 + e_192))))), "Z\" fill=\"", ToStr(Call(shade_11, V.Undef, PN_182, ((V)(1.04)))), "\"/>")).S(string.Concat("<rect x=\"", ToStr(Call(f1_19, V.Undef, ((V)((a_190 + e_192))))), "\" y=\"", ToStr(Call(f1_19, V.Undef, ((V)((y0_184 + e_192))))), "\" width=\"", ToStr(Call(f1_19, V.Undef, ((V)(((b_191 - a_190) - (2D * e_192)))))), "\" height=\"1.6\" fill=\"#000000\" opacity=\"0.05\"/>"));
i_188++;
}
}
s_187.S(string.Concat("<rect y=\"", ToStr(Call(f1_19, V.Undef, ((V)((CR_183 + 1.6))))), "\" width=\"80\" height=\"1.1\" fill=\"#000000\" opacity=\"0.16\" filter=\"url(#wb1)\"/><rect y=\"", NumStr(CR_183), "\" width=\"80\" height=\"1.7\" fill=\"#f6f2ea\"/><rect y=\"", NumStr(CR_183), "\" width=\"80\" height=\"0.35\" fill=\"#ffffff\"/><rect y=\"", ToStr(Call(f1_19, V.Undef, ((V)((CR_183 + 0.8))))), "\" width=\"80\" height=\"0.18\" fill=\"", ToStr(Call(shade_11, V.Undef, PN_182, ((V)(0.82)))), "\"/><rect y=\"", ToStr(Call(f1_19, V.Undef, ((V)((CR_183 + 1.5))))), "\" width=\"80\" height=\"0.2\" fill=\"", ToStr(Call(shade_11, V.Undef, PN_182, ((V)(0.72)))), "\"/><rect y=\"", ToStr(Call(f1_19, V.Undef, ((V)((CR_183 - 0.5))))), "\" width=\"80\" height=\"0.5\" fill=\"#000000\" opacity=\"0.06\"/>"));
s_187.V(Call(outlet_31, V.Undef, ((V)(9.25)), ((V)(45.6)), ((V)("#f6f2ea")), ((V)("#6a665c"))));
return Lit(ref _sh[5], _ln[5], ((V)(s_187.Str)), sup_186, ((V)("#f1ece0")), Lit(ref _sh[4], _ln[4], ((V)(0.07)), ((V)(0.12)), Add(Call(capBoard_44, V.Undef, ((V)("#f1ece0")), ((V)(1.2))), Call(scuffs_46, V.Undef, ((V)("wnb")), ((V)(6D)), ((V)("#cfc8b8")), ((V)("#ffffff"))))));
return default;
}, 0, "sWain", false);
sHerr_50 = Fn((V _self193, int _argc194, V _a196, V _a197, V _a198, V _a199, V[] _rest195) => {
MC[] _mc214 = _mc;
V R_200 = default;
V PC_201 = default;
V ds_202 = default;
JsStrBuf gr_203 = null;
V s_204 = default;
JsStrBuf m_205 = null;
V Q_206 = default;
if (_self193.IsNullish) _self193 = GlobalV;
R_200 = Call(rng_23, V.Undef, ((V)("hb19")));
PC_201 = Arr(((V)("#b98a58")), ((V)("#a87a4a")), ((V)("#c69866")), ((V)("#9c6f42")), ((V)("#b48252")), ((V)("#cfa574")));
ds_202 = InvokeC(PC_201, "map", ref _mc214[3], Fn((V _arrowThis213, int _argc207, V _a209, V _a210, V _a211, V _a212, V[] _rest208) => {
return ((V)(""));
}, 0, "", true));
gr_203 = JsStrBuf.Local("");
{
double c_215 = 0;
c_215 = 0D;
while (true) {
if (!((c_215 < 10D))) break;
{
double r_217 = 0;
r_217 = (-3D);
while (true) {
if (!((r_217 < 29D))) break;
double x_219 = 0;
double y_220 = 0;
double j_221 = 0;
x_219 = (c_215 * 8D);
y_220 = (r_217 * 2D);
OpSetK(ds_202, ((V)(System.Math.Floor((ToNum(Call(R_200, V.Undef)) * 6D)))), 0, ((V)(string.Concat("M", NumStr(x_219), " ", NumStr((y_220 + 4D)), "L", NumStr((x_219 + 4D)), " ", NumStr(y_220), "V", NumStr((y_220 + 2D)), "L", NumStr(x_219), " ", NumStr((y_220 + 6D)), "Z"))));
OpSetK(ds_202, ((V)(System.Math.Floor((ToNum(Call(R_200, V.Undef)) * 6D)))), 0, ((V)(string.Concat("M", NumStr((x_219 + 4D)), " ", NumStr(y_220), "L", NumStr((x_219 + 8D)), " ", NumStr((y_220 + 4D)), "V", NumStr((y_220 + 6D)), "L", NumStr((x_219 + 4D)), " ", NumStr((y_220 + 2D)), "Z"))));
j_221 = (ToNum(Call(R_200, V.Undef)) * 0.5);
gr_203.S(string.Concat("M", ToStr(Call(f1_19, V.Undef, ((V)(((x_219 + 0.5) + j_221))))), " ", ToStr(Call(f1_19, V.Undef, ((V)(((y_220 + 4.5) - j_221))))), "L", ToStr(Call(f1_19, V.Undef, ((V)((x_219 + 3.3))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((y_220 + 1.7))))), "M", ToStr(Call(f1_19, V.Undef, ((V)((x_219 + 4.7))))), " ", ToStr(Call(f1_19, V.Undef, ((V)(((y_220 + 1.4) + j_221))))), "L", ToStr(Call(f1_19, V.Undef, ((V)(((x_219 + 7.4) - j_221))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((y_220 + 4.1)))))));
r_217++;
}
}
c_215++;
}
}
s_204 = ((V)(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#3a2414\"/>").V(InvokeC(InvokeC(ds_202, "map", ref _mc214[4], Fn((V _arrowThis230, int _argc222, V d_228, V i_229, V _a226, V _a227, V[] _rest223) => {
return ((V)(string.Concat("<path d=\"", ToStr(d_228), "\" fill=\"", ToStr(GetK(PC_201, i_229)), "\" stroke=\"#4a2c16\" stroke-width=\"0.16\" stroke-opacity=\"0.75\"/>")));
}, 2, "", true)), "join", ref _mc214[5], ((V)("")))).S(string.Concat("<path d=\"", gr_203.Str, "\" stroke=\"#6a4224\" stroke-width=\"0.12\" opacity=\"0.32\" fill=\"none\"/>")).V(InvokeC(Call(rep_21, V.Undef, ((V)(10D)), Fn((V _arrowThis238, int _argc231, V c_237, V _a234, V _a235, V _a236, V[] _rest232) => {
return ((V)(string.Concat("<path d=\"M", NumStr(((ToNum(c_237) * 8D) + 4D)), " 0V56\" stroke=\"#2a1608\" stroke-width=\"0.14\" opacity=\"0.35\"/>")));
}, 1, "", true)), "join", ref _mc214[6], ((V)("")))).S("<rect width=\"80\" height=\"56\" fill=\"url(#hbg)\"/>").V(Call(blot_30, V.Undef, ((V)("hb19")), ((V)(18D)), Arr(((V)("#ffe0b0")), ((V)("#5a3418"))), ((V)(0.12)), ((V)(5D)))).End()));
m_205 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#dcd3c3\"/>").V(Call(blot_30, V.Undef, ((V)("lw19")), ((V)(26D)), Arr(((V)("#e9e2d6")), ((V)("#cbc0ad")), ((V)("#d6ccbb")), ((V)("#ece6db"))), ((V)(0.55)), ((V)(6D)))).End());
Q_206 = Call(rng_23, V.Undef, ((V)("lwb")));
m_205.S("<g filter=\"url(#wb1)\">").V(InvokeC(Call(rep_21, V.Undef, ((V)(26D)), Fn((V _arrowThis245, int _argc239, V _a241, V _a242, V _a243, V _a244, V[] _rest240) => {
double x_246 = 0;
double y_247 = 0;
double l_248 = 0;
double b_249 = 0;
x_246 = (4D + (ToNum(Call(Q_206, V.Undef)) * 72D));
y_247 = (4D + (ToNum(Call(Q_206, V.Undef)) * 46D));
l_248 = (4D + (ToNum(Call(Q_206, V.Undef)) * 8D));
b_249 = ((ToNum(Call(Q_206, V.Undef)) - 0.5) * 4D);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)(x_246)))), " ", ToStr(Call(f1_19, V.Undef, ((V)(y_247)))), "q", ToStr(Call(f1_19, V.Undef, ((V)((l_248 / 2D))))), " ", ToStr(Call(f1_19, V.Undef, ((V)(b_249)))), " ", ToStr(Call(f1_19, V.Undef, ((V)(l_248)))), " ", ToStr(Call(f1_19, V.Undef, ((V)(((ToNum(Call(Q_206, V.Undef)) - 0.5) * 2D))))), "\" stroke=\"", (LtN(Call(Q_206, V.Undef), 0.5) ? "#f2ede4" : "#c2b6a2"), "\" stroke-width=\"", ToStr(Call(f1_19, V.Undef, ((V)((0.8 + (ToNum(Call(Q_206, V.Undef)) * 1.2)))))), "\" stroke-linecap=\"round\" fill=\"none\" opacity=\"0.4\"/>")));
return default;
}, 0, "", true)), "join", ref _mc214[7], ((V)("")))).S("</g>");
return Lit(ref _sh[7], _ln[7], s_204, ((V)(m_205.Str)), ((V)("<linearGradient id=\"hbg\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.1\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.1\"/></linearGradient>")), ((V)("#3d2a1c")), Lit(ref _sh[6], _ln[6], ((V)(0.05)), ((V)(0.12)), ((V)(string.Concat("<rect y=\"", ToStr(BB_32), "\" width=\"80\" height=\"0.35\" fill=\"#1a110a\"/>")))));
return default;
}, 0, "sHerr", false);
sMarb_51 = Fn((V _self250, int _argc251, V _a253, V _a254, V _a255, V _a256, V[] _rest252) => {
MC[] _mc295 = _mc;
V R_257 = default;
V wav_258 = default;
JsStrBuf v_259 = null;
V main_260 = default;
V slab_261 = default;
JsStrBuf s_262 = null;
if (_self250.IsNullish) _self250 = GlobalV;
R_257 = Call(rng_23, V.Undef, ((V)("mv19")));
wav_258 = Fn((V _arrowThis276, int _argc263, V x0_269, V a_270, V p1_271, V b_272, V[] _rest264) => {
MC[] _mc286 = _mc;
V p2_273 = default;
V c_274 = default;
V p3_275 = default;
p2_273 = (_argc263 > 4 ? _rest264[0] : V.Undef);
c_274 = (_argc263 > 5 ? _rest264[1] : V.Undef);
p3_275 = (_argc263 > 6 ? _rest264[2] : V.Undef);
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_21, V.Undef, ((V)(30D)), Fn((V _arrowThis284, int _argc277, V j_283, V _a280, V _a281, V _a282, V[] _rest278) => {
double y_285 = 0;
y_285 = ((-2D) + (ToNum(j_283) * 2D));
return ((V)(JsStrBuf.Begin().V(Call(f1_19, V.Undef, Add(Add(Add(x0_269, ((V)((ToNum(a_270) * FdLibm.Sin(ToNum(Add(((V)((((2D * PI_14) * y_285) / 56D))), p1_271))))))), ((V)((ToNum(b_272) * FdLibm.Sin(ToNum(Add(((V)((((4D * PI_14) * y_285) / 56D))), p2_273))))))), ((V)((ToNum(c_274) * FdLibm.Sin(ToNum(Add(((V)((((6D * PI_14) * y_285) / 56D))), p3_275))))))))).S(" ").N(y_285).End()));
return default;
}, 1, "", true)), "join", ref _mc286[8], ((V)("L")))).End()));
}, 7, "", true);
v_259 = JsStrBuf.Local(JsStrBuf.Begin().S("<g filter=\"url(#wb2)\">").V(InvokeC(InvokeC(Arr(Arr(((V)(12D)), ((V)(6D)), ((V)(0.4)), ((V)(3D)), ((V)(1.2)), ((V)(1D)), ((V)(2D))), Arr(((V)(28D)), ((V)(5D)), ((V)(2.4)), ((V)(2D)), ((V)(0.3)), ((V)(1.2)), ((V)(1D)))), "map", ref _mc295[9], Fn((V _arrowThis294, int _argc287, V p_293, V _a290, V _a291, V _a292, V[] _rest288) => {
return ((V)(string.Concat("<path d=\"", ToStr(CallSpread1(wav_258, V.Undef, p_293)), "\" stroke=\"#c9c4bc\" stroke-width=\"3.4\" fill=\"none\" opacity=\"0.18\"/>")));
}, 1, "", true)), "join", ref _mc295[10], ((V)("")))).S("</g>").End());
main_260 = Arr(Arr(((V)(10D)), ((V)(7D)), ((V)(0.3)), ((V)(3D)), ((V)(1.1)), ((V)(1.2)), ((V)(2.2))), Arr(((V)(24D)), ((V)(6D)), ((V)(2.2)), ((V)(2.4)), ((V)(0.4)), ((V)(1.4)), ((V)(1D))), Arr(((V)(33D)), ((V)(3D)), ((V)(4D)), ((V)(1.6)), ((V)(2D)), ((V)(0.8)), ((V)(0.2))));
v_259.S("<g filter=\"url(#wb1)\">").V(InvokeC(InvokeC(main_260, "map", ref _mc295[11], Fn((V _arrowThis303, int _argc296, V p_302, V _a299, V _a300, V _a301, V[] _rest297) => {
return ((V)(string.Concat("<path d=\"", ToStr(CallSpread1(wav_258, V.Undef, p_302)), "\" stroke=\"#b4aea4\" stroke-width=\"1\" fill=\"none\" opacity=\"0.28\"/>")));
}, 1, "", true)), "join", ref _mc295[12], ((V)("")))).S("</g>").V(InvokeC(InvokeC(main_260, "map", ref _mc295[13], Fn((V _arrowThis311, int _argc304, V p_310, V _a307, V _a308, V _a309, V[] _rest305) => {
return ((V)(string.Concat("<path d=\"", ToStr(CallSpread1(wav_258, V.Undef, p_310)), "\" stroke=\"#9a948a\" stroke-width=\"0.3\" fill=\"none\" opacity=\"0.6\"/>")));
}, 1, "", true)), "join", ref _mc295[14], ((V)(""))));
v_259.V(InvokeC(Call(rep_21, V.Undef, ((V)(7D)), Fn((V _arrowThis318, int _argc312, V _a314, V _a315, V _a316, V _a317, V[] _rest313) => {
double x_319 = 0;
double y_320 = 0;
double l_321 = 0;
double a_322 = 0;
x_319 = (3D + (ToNum(Call(R_257, V.Undef)) * 34D));
y_320 = (ToNum(Call(R_257, V.Undef)) * 50D);
l_321 = (3D + (ToNum(Call(R_257, V.Undef)) * 6D));
a_322 = ((ToNum(Call(R_257, V.Undef)) - 0.5) * 2.4);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)(x_319)))), " ", ToStr(Call(f1_19, V.Undef, ((V)(y_320)))), "q", ToStr(Call(f1_19, V.Undef, ((V)((l_321 * 0.4))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((l_321 * 0.5))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((l_321 * FdLibm.Sin(a_322)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)(l_321)))), "\" stroke=\"#a8a297\" stroke-width=\"0.18\" fill=\"none\" opacity=\"0.6\"/>")));
return default;
}, 0, "", true)), "join", ref _mc295[15], ((V)(""))));
v_259.V(InvokeC(Call(rep_21, V.Undef, ((V)(4D)), Fn((V _arrowThis329, int _argc323, V _a325, V _a326, V _a327, V _a328, V[] _rest324) => {
return ((V)(string.Concat("<path d=\"", ToStr(Call(wav_258, V.Undef, ((V)((4D + (ToNum(Call(R_257, V.Undef)) * 32D)))), ((V)((2D + (ToNum(Call(R_257, V.Undef)) * 4D)))), ((V)((ToNum(Call(R_257, V.Undef)) * 6D))), Add(((V)(1D)), Call(R_257, V.Undef)), ((V)((ToNum(Call(R_257, V.Undef)) * 6D))), ((V)(0.5)), ((V)((ToNum(Call(R_257, V.Undef)) * 6D))))), "\" stroke=\"#d8cfa8\" stroke-width=\"0.12\" fill=\"none\" opacity=\"0.7\"/>")));
}, 0, "", true)), "join", ref _mc295[16], ((V)(""))));
slab_261 = ((V)(string.Concat("<g clip-path=\"url(#mvc)\">", v_259.Str, "</g>")));
s_262 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#f2f0ec\"/>").V(Call(blot_30, V.Undef, ((V)("mv19")), ((V)(26D)), Arr(((V)("#f7f5f1")), ((V)("#e6e2dc")), ((V)("#eeebe6"))), ((V)(0.35)), ((V)(4D)))).End());
s_262.S("<rect x=\"0\" width=\"80\" height=\"56\" fill=\"url(#mvr)\"/>");
s_262.V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(40D)), ((V)(80D))), "map", ref _mc295[17], Fn((V _arrowThis337, int _argc330, V x_336, V _a333, V _a334, V _a335, V[] _rest331) => {
return ((V)(string.Concat("<rect x=\"", NumStr((ToNum(x_336) - 0.38)), "\" width=\"0.76\" height=\"56\" fill=\"url(#mvb)\"/><rect x=\"", NumStr((ToNum(x_336) - 0.12)), "\" width=\"0.18\" height=\"56\" fill=\"#fff6d0\" opacity=\"0.8\"/>")));
}, 1, "", true)), "join", ref _mc295[18], ((V)(""))));
return Lit(ref _sh[9], _ln[9], ((V)(s_262.Str)), ((V)(string.Concat("<clipPath id=\"mvc\"><rect width=\"40\" height=\"56\"/></clipPath><linearGradient id=\"mvb\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8a6420\"/><stop offset=\"0.5\" stop-color=\"#f2d58a\"/><stop offset=\"1\" stop-color=\"#9a7228\"/></linearGradient>", "<linearGradient id=\"mvr\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0.2\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.3\" stop-color=\"#ffffff\" stop-opacity=\"0.16\"/><stop offset=\"0.36\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.7\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.76\" stop-color=\"#ffffff\" stop-opacity=\"0.12\"/><stop offset=\"0.8\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>", "<linearGradient id=\"mvs\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.38\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>"))), ((V)("#b48a42")), Lit(ref _sh[8], _ln[8], ((V)(0.05)), ((V)(0.1)), ((V)(string.Concat("<rect y=\"", ToStr(BB_32), "\" width=\"80\" height=\"0.5\" fill=\"#f2d58a\"/><rect y=\"", ToStr(Call(f1_19, V.Undef, Add(BB_32, ((V)(0.9))))), "\" width=\"80\" height=\"0.25\" fill=\"#fff0b8\" opacity=\"0.6\"/>")))));
return default;
}, 0, "sMarb", false);
w12_69 = Fn((V _self338, int _argc339, V _a341, V _a342, V _a343, V _a344, V[] _rest340) => {
MC[] _mc358 = _mc;
V FC_345 = default;
V R_346 = default;
JsStrBuf s_347 = null;
JsStrBuf sc_348 = null;
JsStrBuf bl_349 = null;
if (_self338.IsNullish) _self338 = GlobalV;
FC_345 = ((V)("#e7ddc6"));
R_346 = Call(rng_23, V.Undef, ((V)("w12")));
s_347 = JsStrBuf.Local(string.Concat("<defs>", ToStr(WDEF_60), "<linearGradient id=\"k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#aebfca\"/><stop offset=\"1\" stop-color=\"#e3e8e2\"/></linearGradient><clipPath id=\"gc\"><rect x=\"-34.5\" y=\"9.5\" width=\"69\" height=\"51\"/></clipPath></defs>"));
s_347.S("<rect x=\"-43\" y=\"3\" width=\"88\" height=\"67\" fill=\"#000000\" opacity=\"0.2\" filter=\"url(#b2)\"/>").V(Call(ring_62, V.Undef, ((V)((-44D))), ((V)(1D)), ((V)(44D)), ((V)(66D)), ((V)(5D)), FC_345, ((V)(1.2)))).V(Call(reveal_63, V.Undef, ((V)((-39D))), ((V)(6D)), ((V)(39D)), ((V)(66D)), ((V)(2D)), ((V)("#cfc5ae"))));
sc_348 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-35\" y=\"8\" width=\"70\" height=\"54\" fill=\"url(#k)\"/>").V(Call(drift_66, V.Undef, Add(Call(cloud_65, V.Undef, ((V)((-20D))), ((V)(18D)), ((V)(1.2)), ((V)("#eef1f2"))), Call(cloud_65, V.Undef, ((V)(14D)), ((V)(14D)), ((V)(0.9)), ((V)("#e6eaec")))), ((V)(70D)), ((V)(46D)))).End());
sc_348.S("<path d=\"M-35 44L-26 38L-17 44V40H-8V44L2 36L12 44V39H20V44H35V62H-35Z\" fill=\"#8e99a5\"/><path d=\"M-35 50L-22 46L-12 50L0 47L14 51L35 48V62H-35Z\" fill=\"#7a8592\"/>").V(InvokeC(Call(rep_21, V.Undef, ((V)(6D)), Fn((V _arrowThis357, int _argc350, V i_356, V _a353, V _a354, V _a355, V[] _rest351) => {
return ((V)(string.Concat("<rect x=\"", NumStr(((-31D) + (ToNum(i_356) * 11D))), "\" y=\"52\" width=\"2.2\" height=\"2.6\" fill=\"#f2d48a\" opacity=\"", NumStr((NumTruthy((ToNum(i_356) % 2D)) ? 0.8 : 0.3)), "\"/>")));
}, 1, "", true)), "join", ref _mc358[19], ((V)(""))));
sc_348.S("<rect x=\"21\" y=\"18\" width=\"1.4\" height=\"44\" fill=\"#6a5a4a\"/><path d=\"M17 22H27\" stroke=\"#6a5a4a\" stroke-width=\"1\"/><path d=\"M-35 25Q-8 32 22 22Q30 20 35 23M-35 29Q-6 36 22 25\" stroke=\"#3a3a3e\" stroke-width=\"0.3\" fill=\"none\"/>");
sc_348.S(string.Concat("<g transform=\"translate(-6 30.2)\"><g>", ToStr(Call(at_17, V.Undef, ((V)("translate")), ((V)("0 0;0 -0.6;0 0;0 0")), ((V)(1.6)), ((V)(0D)), ((V)(" keyTimes=\"0;0.1;0.2;1\"")))), "<ellipse rx=\"1.4\" ry=\"1\" fill=\"#3a3330\"/><circle cx=\"1\" cy=\"-0.8\" r=\"0.7\" fill=\"#3a3330\"/><path d=\"M1.6 -0.8l0.8 0.2l-0.8 0.2Z\" fill=\"#e8a040\"/></g></g>"));
s_347.S(string.Concat("<g clip-path=\"url(#gc)\">", sc_348.Str, "<rect x=\"-35\" y=\"8\" width=\"70\" height=\"54\" fill=\"#d8cdb0\" opacity=\"0.12\"/>")).V(Call(glassRef_68, V.Undef, ((V)((-35D))), ((V)(8D)), ((V)(70D)), ((V)(54D)))).S("<path d=\"M-29 58L-21 50L-23 44L-15 36M-21 50L-11 52L-5 47M-23 44L-31 40M-15 36L-9 30\" stroke=\"#ffffff\" stroke-width=\"0.45\" fill=\"none\" opacity=\"0.85\"/><path d=\"M-28.6 58.4L-20.6 50.4L-22.6 44.4L-14.6 36.4\" stroke=\"#5a6470\" stroke-width=\"0.2\" fill=\"none\" opacity=\"0.5\"/>").S("<g transform=\"translate(-19 46) rotate(-42)\"><rect x=\"-9\" y=\"-1.8\" width=\"18\" height=\"3.6\" fill=\"#a7adb3\" opacity=\"0.92\"/><path d=\"M-9 -1.8V1.8M9 -1.8V1.8\" stroke=\"#7d848c\" stroke-width=\"0.3\" stroke-dasharray=\"0.4 0.4\"/><rect x=\"-8\" y=\"-1.2\" width=\"14\" height=\"0.6\" fill=\"#ffffff\" opacity=\"0.35\"/></g></g>");
s_347.V(Call(ring_62, V.Undef, ((V)((-37D))), ((V)(7.5)), ((V)(37D)), ((V)(62.5)), ((V)(2.6)), FC_345, ((V)(0.8))));
s_347.V(InvokeC(Call(rep_21, V.Undef, ((V)(14D)), Fn((V _arrowThis365, int _argc359, V _a361, V _a362, V _a363, V _a364, V[] _rest360) => {
double x_366 = 0;
double y_367 = 0;
x_366 = ((-43D) + (ToNum(Call(R_346, V.Undef)) * 86D));
y_367 = (LtN(Call(R_346, V.Undef), 0.5) ? (2D + (ToNum(Call(R_346, V.Undef)) * 3.5)) : (61.5 + (ToNum(Call(R_346, V.Undef)) * 3.5)));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)(x_366)))), " ", ToStr(Call(f1_19, V.Undef, ((V)(y_367)))), "l", ToStr(Call(f1_19, V.Undef, Add(((V)(0.6)), Call(R_346, V.Undef)))), " ", ToStr(Call(f1_19, V.Undef, ((V)(0.2)))), "l-0.2 ", ToStr(Call(f1_19, V.Undef, ((V)((0.7 + (ToNum(Call(R_346, V.Undef)) * 0.5)))))), "l", ToStr(Call(f1_19, V.Undef, ((V)(((-0.8) - ToNum(Call(R_346, V.Undef))))))), " -0.2Z\" fill=\"#a98a5e\" opacity=\"0.8\"/>")));
return default;
}, 0, "", true)), "join", ref _mc358[20], ((V)(""))));
bl_349 = JsStrBuf.Local("<path d=\"M-24 10V48M0 10V48M24 10V48\" stroke=\"#d6cdb8\" stroke-width=\"0.3\"/>");
{
double i_368 = 0;
i_368 = 0D;
while (true) {
if (!((i_368 < 14D))) break;
double y_370 = 0;
V d_371 = default;
y_370 = (11.2 + (i_368 * 2.6));
if ((i_368 == 11D)) {
goto _cont369;
}
d_371 = ((V)(((i_368 == 5D) ? string.Concat("M-34.5 ", NumStr(y_370), "H-6L-2 ", NumStr((y_370 + 1.6)), "L2 ", NumStr((y_370 + 0.3)), "H34.5V", NumStr((y_370 + 2D)), "H2L-2 ", NumStr((y_370 + 3.5)), "L-6 ", NumStr((y_370 + 1.9)), "H-34.5Z") : ((i_368 == 8D) ? string.Concat("M-34.5 ", NumStr(y_370), "L34.5 ", NumStr((y_370 + 1.4)), "V", NumStr((y_370 + 3.3)), "L-34.5 ", NumStr((y_370 + 1.9)), "Z") : string.Concat("M-34.5 ", NumStr(y_370), "H34.5V", NumStr((y_370 + 1.9)), "H-34.5Z")))));
bl_349.S(string.Concat("<path d=\"", ToStr(d_371), "\" fill=\"#efe9d8\"/><path d=\"M-34.5 ", NumStr((y_370 + 0.15)), "H34.5\" stroke=\"#ffffff\" stroke-width=\"0.25\" opacity=\"0.8\"/><path d=\"", ToStr(d_371), "\" fill=\"none\" stroke=\"#b9b09a\" stroke-width=\"0.18\"/>"));
_cont369: ;
i_368++;
}
}
s_347.S(bl_349.Str).V(Call(bev_61, V.Undef, ((V)((-35.5))), ((V)(8.6)), ((V)(71D)), ((V)(2.8)), ((V)("#ebe5d4")), ((V)(0.5)))).S(string.Concat("<g>", ToStr(Call(at_17, V.Undef, ((V)("rotate")), ((V)("-2.6 -34 48;-1.6 -34 48;-2.6 -34 48")), ((V)(3.6)), ((V)(0D)), Call(SPL_18, V.Undef, ((V)(2D))))), ToStr(Call(bev_61, V.Undef, ((V)((-35D))), ((V)(47.6)), ((V)(70D)), ((V)(2.4)), ((V)("#e4ddca")), ((V)(0.5)))), "</g>"));
s_347.S("<path d=\"M32.5 10.6V58\" stroke=\"#e8e2d2\" stroke-width=\"0.5\"/><path d=\"M32.5 58l-0.9 2.8h1.8Z\" fill=\"#e0d8c2\" stroke=\"#b9b09a\" stroke-width=\"0.15\"/><path d=\"M-32 10.6V30\" stroke=\"#cfc6b0\" stroke-width=\"0.8\" stroke-linecap=\"round\"/>");
s_347.V(Add(Call(sill_64, V.Undef, ((V)((-47D))), ((V)(47D)), ((V)(66D)), ((V)("#ddd2b9")), ((V)(2D))), Call(bev_61, V.Undef, ((V)((-40D))), ((V)(69D)), ((V)(80D)), ((V)(4D)), ((V)("#ddd2b9")), ((V)(0.6)))));
return Lit(ref _sh[10], _ln[10], Arr(((V)((-48D))), ((V)(0D)), ((V)(96D)), ((V)(75D))), ((V)(s_347.Str)));
return default;
}, 0, "w12", false);
w32_70 = Fn((V _self372, int _argc373, V _a375, V _a376, V _a377, V _a378, V[] _rest374) => {
MC[] _mc391 = _mc;
V FC_379 = default;
JsStrBuf s_380 = null;
JsStrBuf sc_381 = null;
JsStrBuf sh_382 = null;
if (_self372.IsNullish) _self372 = GlobalV;
FC_379 = ((V)("#f6f2ea"));
s_380 = new JsStrBuf(string.Concat(string.Concat("<defs>", ToStr(WDEF_60), "<linearGradient id=\"k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#7fbbe8\"/><stop offset=\"1\" stop-color=\"#d6eefa\"/></linearGradient><radialGradient id=\"sun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff8d0\"/><stop offset=\"0.35\" stop-color=\"#fff0a0\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#fff0a0\" stop-opacity=\"0\"/></radialGradient>"), "<linearGradient id=\"fd\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f6eedd\"/><stop offset=\"0.7\" stop-color=\"#e6dbc4\"/><stop offset=\"1\" stop-color=\"#c9bb9e\"/></linearGradient><pattern id=\"ln\" width=\"2\" height=\"0.7\" patternUnits=\"userSpaceOnUse\"><rect width=\"2\" height=\"0.18\" fill=\"#8a7a5a\" fill-opacity=\"0.12\"/></pattern><clipPath id=\"gc\"><rect x=\"-36.6\" y=\"-4.6\" width=\"73.2\" height=\"76.6\"/></clipPath></defs>"));
s_380.S("<rect x=\"-42\" y=\"-11\" width=\"88\" height=\"90\" fill=\"#000000\" opacity=\"0.18\" filter=\"url(#b2)\"/>").V(Call(ring_62, V.Undef, ((V)((-43D))), ((V)((-11D))), ((V)(43D)), ((V)(74D)), ((V)(5D)), FC_379, ((V)(1.2)))).V(Call(bev_61, V.Undef, ((V)((-46D))), ((V)((-15D))), ((V)(92D)), ((V)(4.6)), FC_379, ((V)(0.8)))).S("<rect x=\"-43\" y=\"-10.4\" width=\"86\" height=\"0.8\" fill=\"#000000\" opacity=\"0.15\"/>").V(Call(reveal_63, V.Undef, ((V)((-38D))), ((V)((-6D))), ((V)(38D)), ((V)(74D)), ((V)(1.4)), ((V)("#e3ddd0"))));
sc_381 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-37\" y=\"-5\" width=\"74\" height=\"78\" fill=\"url(#k)\"/><circle cx=\"24\" cy=\"2\" r=\"16\" fill=\"url(#sun)\"/><circle cx=\"24\" cy=\"2\" r=\"4.2\" fill=\"#fff6c8\"/>").V(Call(drift_66, V.Undef, Add(Call(cloud_65, V.Undef, ((V)((-18D))), ((V)(10D)), ((V)(1D)), ((V)("#ffffff"))), Call(cloud_65, V.Undef, ((V)(16D)), ((V)(20D)), ((V)(0.8)), ((V)("#ffffff")))), ((V)(74D)), ((V)(52D)))).End());
sc_381.S("<path d=\"M-37 46Q-18 38 0 44T37 40V73H-37Z\" fill=\"#9cc79e\"/><path d=\"M-37 54Q-10 48 12 54T37 52V73H-37Z\" fill=\"#7fb07a\"/>").V(Call(tree_67, V.Undef, ((V)((-24D))), ((V)(60D)), ((V)(1.6)), ((V)("#5f9a4e")), ((V)(0D)))).V(Call(tree_67, V.Undef, ((V)(26D)), ((V)(56D)), ((V)(1.1)), ((V)("#6fa85a")), ((V)(1.3))));
sc_381.V(InvokeC(Call(rep_21, V.Undef, ((V)(9D)), Fn((V _arrowThis390, int _argc383, V i_389, V _a386, V _a387, V _a388, V[] _rest384) => {
return ((V)(string.Concat("<rect x=\"", NumStr(((-36D) + (ToNum(i_389) * 8.6))), "\" y=\"60\" width=\"2.4\" height=\"13\" fill=\"#ffffff\"/><path d=\"M", NumStr(((-36D) + (ToNum(i_389) * 8.6))), " 60l1.2 -1.6l1.2 1.6\" fill=\"#ffffff\"/>")));
}, 1, "", true)), "join", ref _mc391[21], ((V)("")))).S("<rect x=\"-37\" y=\"63\" width=\"74\" height=\"1.4\" fill=\"#f2f2f2\"/><rect x=\"-37\" y=\"68\" width=\"74\" height=\"1.4\" fill=\"#f2f2f2\"/>");
s_380.S(string.Concat("<g clip-path=\"url(#gc)\">", sc_381.Str, ToStr(Call(glassRef_68, V.Undef, ((V)((-37D))), ((V)((-5D))), ((V)(74D)), ((V)(78D)))), "</g>"));
s_380.V(Add(Add(Add(Add(Call(ring_62, V.Undef, ((V)((-36.6))), ((V)((-4.6))), ((V)(36.6)), ((V)(34D)), ((V)(2.8)), FC_379, ((V)(0.7))), Call(bev_61, V.Undef, ((V)((-1D))), ((V)((-1.8))), ((V)(2D)), ((V)(33D)), FC_379, ((V)(0.4)))), Call(ring_62, V.Undef, ((V)((-36.6))), ((V)(31D)), ((V)(36.6)), ((V)(72D)), ((V)(2.8)), FC_379, ((V)(0.7)))), Call(bev_61, V.Undef, ((V)((-1D))), ((V)(33.8)), ((V)(2D)), ((V)(35.4)), FC_379, ((V)(0.4)))), Call(bev_61, V.Undef, ((V)((-36.6))), ((V)(30.8)), ((V)(73.2)), ((V)(3.4)), Call(shade_11, V.Undef, FC_379, ((V)(0.98))), ((V)(0.6)))));
s_380.S("<g transform=\"translate(0 32.4)\"><ellipse rx=\"3\" ry=\"1.1\" fill=\"#b8892e\"/><path d=\"M-2.2 -0.4Q0 -2.4 2.6 -1\" stroke=\"#e8c062\" stroke-width=\"0.8\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"2.6\" cy=\"-1\" r=\"0.7\" fill=\"#f2d07a\"/></g>");
InvokeC(Arr(((V)((-20D))), ((V)(20D))), "forEach", ref _mc391[22], Fn((V _arrowThis399, int _argc392, V x_398, V _a395, V _a396, V _a397, V[] _rest393) => {
return ((V)(s_380.S(string.Concat("<path d=\"M", NumStr((ToNum(x_398) - 2.4)), " 70.4Q", ToStr(x_398), " 73.4 ", ToStr(Add(x_398, ((V)(2.4)))), " 70.4\" stroke=\"#c99a3e\" stroke-width=\"0.7\" fill=\"none\"/>")).Str));
}, 1, "", true));
sh_382 = new JsStrBuf("<rect x=\"-36.6\" y=\"-4.6\" width=\"73.2\" height=\"6\" fill=\"url(#fd)\"/>");
InvokeC(Arr(Arr(((V)(1.4)), ((V)(6.8))), Arr(((V)(6.8)), ((V)(12.2))), Arr(((V)(12.2)), ((V)(17.6)))), "forEach", ref _mc391[23], Fn((V _arrowThis411, int _argc400, V _a402, V _a403, V _a404, V _a405, V[] _rest401) => {
V a_408 = default;
V b_410 = default;
{ V _t406 = ListOf(_a402);
{ V _t407 = GetIdx(_t406, 0D);
a_408 = _t407; }
{ V _t409 = GetIdx(_t406, 1D);
b_410 = _t409; }
}
return ((V)(sh_382.S(string.Concat("<path d=\"M-37.2 ", ToStr(a_408), "H37.2Q37.8 ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(Add(a_408, b_410)) / 2D))))), " 37.2 ", ToStr(b_410), "H-37.2Q-37.8 ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(Add(a_408, b_410)) / 2D))))), " -37.2 ", ToStr(a_408), "Z\" fill=\"url(#fd)\"/><path d=\"M-37.2 ", ToStr(b_410), "H37.2\" stroke=\"#a89878\" stroke-width=\"0.3\"/><path d=\"M-36 ", ToStr(Call(f1_19, V.Undef, Add(a_408, ((V)(0.6))))), "H36\" stroke=\"#ffffff\" stroke-width=\"0.35\" opacity=\"0.6\"/>")).Str));
}, 1, "", true));
sh_382.S("<rect x=\"-37\" y=\"17.4\" width=\"74\" height=\"1.6\" rx=\"0.6\" fill=\"#e2d7bf\"/><rect x=\"-36.6\" y=\"-4.6\" width=\"73.2\" height=\"23.6\" fill=\"url(#ln)\"/>");
s_380.S(string.Concat("<rect x=\"-37\" y=\"18.6\" width=\"74\" height=\"2\" fill=\"#000000\" opacity=\"0.14\" filter=\"url(#b1)\"/>", sh_382.Str));
s_380.S("<path d=\"M35 19V41Q35 43 38 43.4L41.2 44\" stroke=\"#efe8d8\" stroke-width=\"0.45\" fill=\"none\"/><rect x=\"40.4\" y=\"42.4\" width=\"1.6\" height=\"3.6\" rx=\"0.4\" fill=\"#c99a3e\"/><path d=\"M41.2 44.4l1.6 2.2\" stroke=\"#efe8d8\" stroke-width=\"0.45\"/>");
s_380.V(Add(Call(sill_64, V.Undef, ((V)((-47D))), ((V)(47D)), ((V)(74D)), ((V)("#f1ece0")), ((V)(2D))), Call(bev_61, V.Undef, ((V)((-39D))), ((V)(77D)), ((V)(78D)), ((V)(5D)), FC_379, ((V)(0.7)))));
return Lit(ref _sh[11], _ln[11], Arr(((V)((-48D))), ((V)((-16D))), ((V)(96D)), ((V)(99D))), ((V)(s_380.Str)));
return default;
}, 0, "w32", false);
w52_71 = Fn((V _self412, int _argc413, V _a415, V _a416, V _a417, V _a418, V[] _rest414) => {
MC[] _mc471 = _mc;
V FC_419 = default;
V O_420 = default;
double cpX_421 = 0;
double cpT_422 = 0;
double cpB_423 = 0;
V L_424 = default;
V Rr_425 = default;
V quad_426 = default;
JsStrBuf s_427 = null;
JsStrBuf sc_428 = null;
V drape_429 = default;
if (_self412.IsNullish) _self412 = GlobalV;
FC_419 = ((V)("#f4f0e8"));
O_420 = Arr(((V)((-82D))), ((V)((-40D))), ((V)(82D)), ((V)(98D)));
cpX_421 = 44D;
cpT_422 = (-30D);
cpB_423 = 86D;
L_424 = FnTup((V _arrowThis438, int _argc430, V u_436, V v_437, V _a434, V _a435, V[] _rest431) => {
return new Tup(((V)(((-82D) + (38D * ToNum(u_436))))), ((V)((((-40D) + (10D * ToNum(u_436))) + (ToNum(v_437) * ((98D - (12D * ToNum(u_436))) - ((-40D) + (10D * ToNum(u_436)))))))));
}, 2, "", true);
Rr_425 = FnTup((V _arrowThis447, int _argc439, V u_445, V v_446, V _a443, V _a444, V[] _rest440) => {
Tup p_448 = default;
p_448 = CallT(L_424, V.Undef, u_445, v_446);
return new Tup(((V)((-ToNum(p_448.Get(0))))), p_448.Get(1));
return default;
}, 2, "", true);
quad_426 = Fn((V _arrowThis462, int _argc449, V F_455, V u0_456, V u1_457, V v0_458, V[] _rest450) => {
V v1_459 = default;
V c_460 = default;
V o_461 = default;
v1_459 = (_argc449 > 4 ? _rest450[0] : V.Undef);
c_460 = (_argc449 > 5 ? _rest450[1] : V.Undef);
o_461 = (_argc449 > 6 ? _rest450[2] : V.Undef);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, Call(F_455, V.Undef, u0_456, v0_458))), "L", ToStr(Call(P2_22, V.Undef, Call(F_455, V.Undef, u1_457, v0_458))), "L", ToStr(Call(P2_22, V.Undef, Call(F_455, V.Undef, u1_457, v1_459))), "L", ToStr(Call(P2_22, V.Undef, Call(F_455, V.Undef, u0_456, v1_459))), "Z\" fill=\"", ToStr(c_460), "\"", (Truthy(o_461) ? string.Concat(" opacity=\"", ToStr(o_461), "\"") : ""), "/>")));
}, 7, "", true);
s_427 = new JsStrBuf(string.Concat(string.Concat("<defs>", ToStr(WDEF_60), "<linearGradient id=\"k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6fb2e6\"/><stop offset=\"0.6\" stop-color=\"#bfe2f6\"/><stop offset=\"1\" stop-color=\"#e8f5fa\"/></linearGradient><radialGradient id=\"sun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff8d0\"/><stop offset=\"0.35\" stop-color=\"#fff0a0\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#fff0a0\" stop-opacity=\"0\"/></radialGradient>"), "<linearGradient id=\"dr\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#d9cfbc\"/><stop offset=\"0.5\" stop-color=\"#f4ede0\"/><stop offset=\"1\" stop-color=\"#cfc4ae\"/></linearGradient><linearGradient id=\"cl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#d6cfc0\"/><stop offset=\"1\" stop-color=\"#ece6da\"/></linearGradient></defs>"));
s_427.S("<rect x=\"-84\" y=\"-42\" width=\"170\" height=\"142\" fill=\"#000000\" opacity=\"0.14\" filter=\"url(#b2)\"/>");
sc_428 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-82\" y=\"-40\" width=\"164\" height=\"138\" fill=\"url(#k)\"/><circle cx=\"54\" cy=\"-20\" r=\"26\" fill=\"url(#sun)\"/><circle cx=\"54\" cy=\"-20\" r=\"5.4\" fill=\"#fff6c8\"/>").V(Call(drift_66, V.Undef, Add(Add(Call(cloud_65, V.Undef, ((V)((-50D))), ((V)((-18D))), ((V)(1.3)), ((V)("#ffffff"))), Call(cloud_65, V.Undef, ((V)(4D)), ((V)((-26D))), ((V)(1D)), ((V)("#ffffff")))), Call(cloud_65, V.Undef, ((V)(40D)), ((V)(0D)), ((V)(0.8)), ((V)("#ffffff")))), ((V)(164D)), ((V)(70D)))).End());
sc_428.S("<path d=\"M-82 34Q-60 22 -36 30T10 26T50 30T82 24V98H-82Z\" fill=\"#8fbf8a\"/>").V(InvokeC(Call(rep_21, V.Undef, ((V)(12D)), Fn((V _arrowThis470, int _argc463, V i_469, V _a466, V _a467, V _a468, V[] _rest464) => {
return Call(tree_67, V.Undef, ((V)(((-80D) + (ToNum(i_469) * 14.5)))), ((V)((34D - (ToNum(i_469) % 3D)))), ((V)((0.9 + ((ToNum(i_469) % 2D) * 0.25)))), GetIdx(Arr(((V)("#5f9a4e")), ((V)("#6aa65a")), ((V)("#548c46"))), (ToNum(i_469) % 3D)), ((V)((ToNum(i_469) * 0.4))));
}, 1, "", true)), "join", ref _mc471[24], ((V)(""))));
sc_428.S("<path d=\"M-82 44Q0 38 82 44V98H-82Z\" fill=\"#9fd17e\"/>").V(InvokeC(Call(rep_21, V.Undef, ((V)(8D)), Fn((V _arrowThis479, int _argc472, V i_478, V _a475, V _a476, V _a477, V[] _rest473) => {
return ((V)(string.Concat("<path d=\"M", NumStr(((-82D) + (ToNum(i_478) * 22D))), " 98L", NumStr(((-60D) + (ToNum(i_478) * 22D))), " 44H", NumStr(((-49D) + (ToNum(i_478) * 22D))), "L", NumStr(((-71D) + (ToNum(i_478) * 22D))), " 98Z\" fill=\"#ffffff\" opacity=\"0.06\"/>")));
}, 1, "", true)), "join", ref _mc471[25], ((V)("")))).V(Call(tree_67, V.Undef, ((V)(58D)), ((V)(70D)), ((V)(2.6)), ((V)("#5a9448")), ((V)(0.8))));
sc_428.V(InvokeC(Call(rep_21, V.Undef, ((V)(16D)), Fn((V _arrowThis487, int _argc480, V i_486, V _a483, V _a484, V _a485, V[] _rest481) => {
return ((V)(string.Concat("<circle cx=\"", NumStr(((-64D) + (ToNum(i_486) * 8D))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)((76D + ((ToNum(i_486) % 3D) * 1.6)))))), "\" r=\"1.5\" fill=\"", ToStr(GetIdx(Arr(((V)("#ef8f7f")), ((V)("#f2c94c")), ((V)("#ffffff")), ((V)("#b9a6e0"))), (ToNum(i_486) % 4D))), "\"/><circle cx=\"", NumStr(((-64D) + (ToNum(i_486) * 8D))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)((78.4 + ((ToNum(i_486) % 3D) * 1.6)))))), "\" r=\"1.2\" fill=\"#4f8a3e\"/>")));
}, 1, "", true)), "join", ref _mc471[26], ((V)(""))));
s_427.S(sc_428.Str).V(Call(glassRef_68, V.Undef, ((V)((-82D))), ((V)((-40D))), ((V)(164D)), ((V)(138D))));
s_427.S("<path d=\"M-82 -40H82L44 -30H-44Z\" fill=\"url(#cl)\"/><path d=\"M-44 -30H44\" stroke=\"#bdb4a2\" stroke-width=\"0.4\"/>");
s_427.S("<path d=\"M-82 98H82L44 86H-44Z\" fill=\"#c4976a\"/>").V(InvokeC(Call(rep_21, V.Undef, ((V)(9D)), Fn((V _arrowThis495, int _argc488, V i_494, V _a491, V _a492, V _a493, V[] _rest489) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)(((-82D) + (ToNum(i_494) * 20.5)))))), " 98L", ToStr(Call(f1_19, V.Undef, ((V)(((-44D) + (ToNum(i_494) * 11D)))))), " 86\" stroke=\"#9a7048\" stroke-width=\"0.3\"/>")));
}, 1, "", true)), "join", ref _mc471[27], ((V)("")))).S("<path d=\"M-44 86H44\" stroke=\"#8a6440\" stroke-width=\"0.5\"/>");
s_427.S(string.Concat("<g>", ToStr(Call(an_16, V.Undef, ((V)("opacity")), ((V)("0.5;0.75;0.5")), ((V)(6D)), ((V)(0D)), Call(SPL_18, V.Undef, ((V)(2D))))), "<path d=\"M-20 97L-8 87H14L4 97Z\" fill=\"#fff4cc\" opacity=\"0.5\"/><path d=\"M14 97L22 87H36L32 97Z\" fill=\"#fff4cc\" opacity=\"0.4\"/></g>"));
InvokeC(Arr(Arr(L_424, ((V)(0.9))), Arr(Rr_425, ((V)(1.06)))), "forEach", ref _mc471[28], Fn((V _arrowThis507, int _argc496, V _a498, V _a499, V _a500, V _a501, V[] _rest497) => {
V c_508 = default;
V F_504 = default;
V k_506 = default;
{ V _t502 = ListOf(_a498);
{ V _t503 = GetIdx(_t502, 0D);
F_504 = _t503; }
{ V _t505 = GetIdx(_t502, 1D);
k_506 = _t505; }
}
c_508 = Call(shade_11, V.Undef, FC_419, k_506);
s_427.V(Add(Add(Add(Add(Add(Add(Call(quad_426, V.Undef, F_504, ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)(0.03)), c_508), Call(quad_426, V.Undef, F_504, ((V)(0D)), ((V)(1D)), ((V)(0.965)), ((V)(1D)), c_508)), Call(quad_426, V.Undef, F_504, ((V)(0D)), ((V)(0.05)), ((V)(0D)), ((V)(1D)), c_508)), Call(quad_426, V.Undef, F_504, ((V)(0.95)), ((V)(1D)), ((V)(0D)), ((V)(1D)), c_508)), Call(quad_426, V.Undef, F_504, ((V)(0.47)), ((V)(0.53)), ((V)(0D)), ((V)(1D)), c_508)), Call(quad_426, V.Undef, F_504, ((V)(0D)), ((V)(1D)), ((V)(0.2)), ((V)(0.215)), c_508)), Call(quad_426, V.Undef, F_504, ((V)(0D)), ((V)(1D)), ((V)(0.965)), ((V)(1D)), ((V)("#000000")), ((V)(0.12)))));
return default;
}, 1, "", true));
s_427.V(Add(Add(Call(ring_62, V.Undef, ((V)((-cpX_421))), ((V)(cpT_422)), ((V)(cpX_421)), ((V)(cpB_423)), ((V)(2.4)), FC_419, ((V)(0.5))), Call(bev_61, V.Undef, ((V)((-1.2))), ((V)((cpT_422 + 2.4))), ((V)(2.4)), ((V)(((cpB_423 - cpT_422) - 4.8))), FC_419, ((V)(0.4)))), Call(bev_61, V.Undef, ((V)(((-cpX_421) + 2.4))), ((V)((-6D))), ((V)(((2D * cpX_421) - 4.8))), ((V)(1.8)), FC_419, ((V)(0.4)))));
InvokeC(Arr(((V)((-6D))), ((V)(6D))), "forEach", ref _mc471[29], Fn((V _arrowThis516, int _argc509, V x_515, V _a512, V _a513, V _a514, V[] _rest510) => {
return ((V)(s_427.S(string.Concat("<rect x=\"", NumStr((ToNum(x_515) - 0.5)), "\" y=\"40\" width=\"1\" height=\"5\" rx=\"0.4\" fill=\"#c99a3e\"/>")).Str));
}, 1, "", true));
s_427.V(Call(ring_62, V.Undef, ((V)((-86D))), ((V)((-44D))), ((V)(86D)), ((V)(102D)), ((V)(4D)), FC_419, ((V)(1D)))).S("<rect x=\"-86\" y=\"98\" width=\"172\" height=\"4\" fill=\"#efe9dc\"/>");
s_427.S("<rect x=\"-100\" y=\"-48.4\" width=\"200\" height=\"2.6\" rx=\"1.3\" fill=\"url(#br19)\"/><circle cx=\"-100\" cy=\"-47.1\" r=\"2.4\" fill=\"#e2b456\" stroke=\"#8a6420\" stroke-width=\"0.3\"/><circle cx=\"100\" cy=\"-47.1\" r=\"2.4\" fill=\"#e2b456\" stroke=\"#8a6420\" stroke-width=\"0.3\"/>");
drape_429 = Fn((V _arrowThis526, int _argc517, V x0_523, V w_524, V sg_525, V _a522, V[] _rest518) => {
MC[] _mc541 = _mc;
double pl_527 = 0;
JsStrBuf d_528 = null;
pl_527 = 6D;
d_528 = JsStrBuf.Local(string.Concat("<g>", ToStr(Call(at_17, V.Undef, ((V)("rotate")), ((V)(string.Concat("0 ", ToStr(Add(x0_523, ((V)((ToNum(w_524) / 2D))))), " -46;", NumStr((ToNum(sg_525) * 0.9)), " ", ToStr(Add(x0_523, ((V)((ToNum(w_524) / 2D))))), " -46;0 ", ToStr(Add(x0_523, ((V)((ToNum(w_524) / 2D))))), " -46"))), ((V)(7D)), ((V)(0D)), Call(SPL_18, V.Undef, ((V)(2D))))), "<path d=\"M", ToStr(x0_523), " -46H", ToStr(Add(x0_523, w_524)), "V100H", NumStr((ToNum(x0_523) - (ToNum(sg_525) * 1.6))), "Z\" fill=\"#000000\" opacity=\"0.15\" transform=\"translate(", NumStr((ToNum(sg_525) * 1.4)), " 1)\" filter=\"url(#b1)\"/><path d=\"M", ToStr(x0_523), " -46H", ToStr(Add(x0_523, w_524)), "L", ToStr(Add(Add(x0_523, w_524), ((V)((ToNum(sg_525) * 0.6))))), " 100H", NumStr((ToNum(x0_523) - (ToNum(sg_525) * 1.2))), "Z\" fill=\"#ede5d6\"/>"));
{
double i_529 = 0;
i_529 = 0D;
while (true) {
if (!((i_529 < pl_527))) break;
V a_531 = default;
V b_532 = default;
a_531 = Add(x0_523, ((V)(((i_529 * ToNum(w_524)) / pl_527))));
b_532 = Add(a_531, ((V)((ToNum(w_524) / pl_527))));
d_528.S(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, a_531)), " -46H", ToStr(Call(f1_19, V.Undef, b_532)), "L", ToStr(Call(f1_19, V.Undef, Add(Add(b_532, ((V)((ToNum(sg_525) * 0.3)))), ((V)(((i_529 - (pl_527 / 2D)) * 0.3)))))), " 100H", ToStr(Call(f1_19, V.Undef, Add(a_531, ((V)(((i_529 - (pl_527 / 2D)) * 0.3)))))), "Z\" fill=\"url(#dr)\" opacity=\"0.9\"/>"));
i_529++;
}
}
d_528.V(InvokeC(Call(rep_21, V.Undef, ((V)((pl_527 + 1D))), Fn((V _arrowThis540, int _argc533, V i_539, V _a536, V _a537, V _a538, V[] _rest534) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_19, V.Undef, Add(x0_523, ((V)(((ToNum(i_539) * ToNum(w_524)) / pl_527)))))), "\" cy=\"-47\" r=\"1.2\" fill=\"none\" stroke=\"#b38432\" stroke-width=\"0.5\"/>")));
}, 1, "", true)), "join", ref _mc541[30], ((V)("")))).S(string.Concat("<rect x=\"", NumStr((ToNum(x0_523) - 1D)), "\" y=\"96.6\" width=\"", ToStr(Add(w_524, ((V)(2D)))), "\" height=\"1.2\" fill=\"#d6ccb8\" opacity=\"0.8\"/></g>"));
return ((V)(d_528.Str));
return default;
}, 3, "", true);
s_427.V(Add(Call(drape_429, V.Undef, ((V)((-99D))), ((V)(24D)), ((V)((-1D)))), Call(drape_429, V.Undef, ((V)(75D)), ((V)(24D)), ((V)(1D)))));
return Lit(ref _sh[12], _ln[12], Arr(((V)((-102D))), ((V)((-51D))), ((V)(204D)), ((V)(153D))), ((V)(s_427.Str)));
return default;
}, 0, "w52", false);
w72_72 = Fn((V _self542, int _argc543, V _a545, V _a546, V _a547, V _a548, V[] _rest544) => {
MC[] _mc573 = _mc;
V FC_549 = default;
JsStrBuf s_550 = null;
JsStrBuf sc_551 = null;
V R_552 = default;
if (_self542.IsNullish) _self542 = GlobalV;
FC_549 = ((V)("#2a2c31"));
s_550 = JsStrBuf.Local(string.Concat(string.Concat("<defs>", ToStr(WDEF_60), "<linearGradient id=\"k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#7cbbe8\"/><stop offset=\"0.65\" stop-color=\"#cfe6f2\"/><stop offset=\"1\" stop-color=\"#fbe2c0\"/></linearGradient><radialGradient id=\"sun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff8d0\"/><stop offset=\"0.35\" stop-color=\"#ffe7a0\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe7a0\" stop-opacity=\"0\"/></radialGradient>"), "<linearGradient id=\"tn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#1c2840\" stop-opacity=\"0.78\"/><stop offset=\"0.9\" stop-color=\"#2a3a58\" stop-opacity=\"0.62\"/><stop offset=\"1\" stop-color=\"#7fb8ff\" stop-opacity=\"0.5\"/></linearGradient><clipPath id=\"gc\"><rect x=\"-118\" y=\"-38\" width=\"236\" height=\"124\"/></clipPath></defs>"));
s_550.S("<rect x=\"-120\" y=\"-40\" width=\"244\" height=\"132\" fill=\"#000000\" opacity=\"0.16\" filter=\"url(#b2)\"/>").V(Call(reveal_63, V.Undef, ((V)((-121D))), ((V)((-41D))), ((V)(121D)), ((V)(87D)), ((V)(3D)), ((V)("#e8e4dc"))));
sc_551 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-118\" y=\"-38\" width=\"236\" height=\"124\" fill=\"url(#k)\"/><circle cx=\"80\" cy=\"-6\" r=\"30\" fill=\"url(#sun)\"/><circle cx=\"80\" cy=\"-6\" r=\"6\" fill=\"#fff4c8\"/>").V(Call(drift_66, V.Undef, Add(Add(Call(cloud_65, V.Undef, ((V)((-90D))), ((V)((-24D))), ((V)(1.3)), ((V)("#ffffff"))), Call(cloud_65, V.Undef, ((V)((-20D))), ((V)((-30D))), ((V)(1D)), ((V)("#ffffff")))), Call(cloud_65, V.Undef, ((V)(50D)), ((V)((-18D))), ((V)(0.9)), ((V)("#ffffff")))), ((V)(236D)), ((V)(90D)))).End());
sc_551.S("<path d=\"M-118 26L-90 8L-66 20L-40 2L-12 18L14 6L42 22L70 4L96 18L118 8V60H-118Z\" fill=\"#9db8d4\"/><path d=\"M-118 34L-80 22L-50 32L-20 20L20 32L60 22L118 32V60H-118Z\" fill=\"#82a2c2\"/>");
R_552 = Call(rng_23, V.Undef, ((V)("w72")));
sc_551.V(InvokeC(Call(rep_21, V.Undef, ((V)(30D)), Fn((V _arrowThis560, int _argc553, V i_559, V _a556, V _a557, V _a558, V[] _rest554) => {
MC[] _mc572 = _mc;
double x_561 = 0;
double h_562 = 0;
double w_563 = 0;
x_561 = ((-116D) + (ToNum(i_559) * 7.9));
h_562 = (8D + (ToNum(Call(R_552, V.Undef)) * 22D));
w_563 = (4D + (ToNum(Call(R_552, V.Undef)) * 3.4));
return ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"", ToStr(Call(f1_19, V.Undef, ((V)(x_561)))), "\" y=\"", ToStr(Call(f1_19, V.Undef, ((V)((52D - h_562))))), "\" width=\"", ToStr(Call(f1_19, V.Undef, ((V)(w_563)))), "\" height=\"", ToStr(Call(f1_19, V.Undef, ((V)((h_562 + 10D))))), "\" fill=\"", ToStr(GetIdx(Arr(((V)("#6f86a2")), ((V)("#7d93ae")), ((V)("#61789a"))), (ToNum(i_559) % 3D))), "\"/>")).V(InvokeC(Call(rep_21, V.Undef, ((V)(System.Math.Floor((h_562 / 3D)))), Fn((V _arrowThis571, int _argc564, V j_570, V _a567, V _a568, V _a569, V[] _rest565) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_19, V.Undef, ((V)((x_561 + 0.9))))), "\" y=\"", ToStr(Call(f1_19, V.Undef, ((V)(((54D - h_562) + (ToNum(j_570) * 3D)))))), "\" width=\"", ToStr(Call(f1_19, V.Undef, ((V)((w_563 - 1.8))))), "\" height=\"0.8\" fill=\"#dfe9f2\" opacity=\"0.4\"/>")));
}, 1, "", true)), "join", ref _mc572[31], ((V)("")))).End()));
return default;
}, 1, "", true)), "join", ref _mc573[32], ((V)(""))));
sc_551.S("<path d=\"M-118 60Q-60 50 0 58T118 54V86H-118Z\" fill=\"#7fae6e\"/>").V(InvokeC(Call(rep_21, V.Undef, ((V)(14D)), Fn((V _arrowThis581, int _argc574, V i_580, V _a577, V _a578, V _a579, V[] _rest575) => {
return Call(tree_67, V.Undef, ((V)(((-114D) + (ToNum(i_580) * 17.4)))), ((V)((72D + ((ToNum(i_580) % 2D) * 4D)))), ((V)((1.1 + ((ToNum(i_580) % 3D) * 0.2)))), GetIdx(Arr(((V)("#4f8a42")), ((V)("#5c9a4c")), ((V)("#477e3a"))), (ToNum(i_580) % 3D)), ((V)((ToNum(i_580) * 0.5))));
}, 1, "", true)), "join", ref _mc573[33], ((V)(""))));
sc_551.V(InvokeC(Call(rep_21, V.Undef, ((V)(3D)), Fn((V _arrowThis589, int _argc582, V i_588, V _a585, V _a586, V _a587, V[] _rest583) => {
return ((V)(string.Concat("<g><animateMotion dur=\"", NumStr((14D + (ToNum(i_588) * 3D))), "s\" begin=\"", NumStr(((-ToNum(i_588)) * 5D)), "s\" repeatCount=\"indefinite\" path=\"M-130 ", NumStr(((-10D) + (ToNum(i_588) * 8D))), "Q0 ", NumStr(((-26D) + (ToNum(i_588) * 6D))), " 130 ", NumStr(((-6D) + (ToNum(i_588) * 4D))), "\"/><path d=\"M-1.6 0Q-0.8 -1 0 0Q0.8 -1 1.6 0\" stroke=\"#3a3e48\" stroke-width=\"0.4\" fill=\"none\"/></g>")));
}, 1, "", true)), "join", ref _mc573[34], ((V)(""))));
sc_551.S(string.Concat("<rect x=\"-118\" y=\"-38\" width=\"236\" height=\"0\" fill=\"url(#tn)\">", ToStr(Call(an_16, V.Undef, ((V)("height")), ((V)("0;124;124;0;0")), ((V)(18D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.3;0.55;0.85;1\"")))), "</rect><rect x=\"-118\" y=\"-38\" width=\"236\" height=\"1\" fill=\"#bfe4ff\" opacity=\"0.8\">", ToStr(Call(an_16, V.Undef, ((V)("y")), ((V)("-38;86;86;-38;-38")), ((V)(18D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.3;0.55;0.85;1\"")))), "</rect>"));
s_550.S(string.Concat("<g clip-path=\"url(#gc)\">", sc_551.Str, ToStr(Call(glassRef_68, V.Undef, ((V)((-118D))), ((V)((-38D))), ((V)(236D)), ((V)(124D)))), "</g>"));
s_550.V(Add(Add(Call(ring_62, V.Undef, ((V)((-119D))), ((V)((-39D))), ((V)(119D)), ((V)(87D)), ((V)(2.2)), FC_549, ((V)(0.4))), InvokeC(InvokeC(Arr(((V)((-59D))), ((V)(0D)), ((V)(59D))), "map", ref _mc573[35], Fn((V _arrowThis597, int _argc590, V x_596, V _a593, V _a594, V _a595, V[] _rest591) => {
return Call(bev_61, V.Undef, ((V)((ToNum(x_596) - 1D))), ((V)((-37D))), ((V)(2D)), ((V)(122D)), FC_549, ((V)(0.3)));
}, 1, "", true)), "join", ref _mc573[36], ((V)("")))), Call(bev_61, V.Undef, ((V)((-117D))), ((V)(58D)), ((V)(234D)), ((V)(1.8)), FC_549, ((V)(0.3)))));
s_550.V(InvokeC(InvokeC(Arr(((V)((-30D))), ((V)(30D)), ((V)(88D)), ((V)((-88D)))), "map", ref _mc573[37], Fn((V _arrowThis605, int _argc598, V x_604, V _a601, V _a602, V _a603, V[] _rest599) => {
return ((V)(string.Concat("<rect x=\"", NumStr((ToNum(x_604) - 0.4)), "\" y=\"66\" width=\"0.8\" height=\"7\" rx=\"0.3\" fill=\"#8a8f96\"/>")));
}, 1, "", true)), "join", ref _mc573[38], ((V)(""))));
s_550.V(Call(sill_64, V.Undef, ((V)((-123D))), ((V)(123D)), ((V)(88D)), ((V)("#d9d5cc")), ((V)(2.4))));
s_550.S(string.Concat("<rect x=\"102\" y=\"64\" width=\"12\" height=\"7\" rx=\"1\" fill=\"#14161b\" stroke=\"#3a3e46\" stroke-width=\"0.3\"/><text x=\"108\" y=\"66.6\" text-anchor=\"middle\" font-family=\"Arial,Helvetica,sans-serif\" font-weight=\"700\" font-size=\"1.6\" fill=\"#9fdcff\">TINT</text><rect x=\"103.6\" y=\"68\" width=\"8.8\" height=\"1.4\" rx=\"0.7\" fill=\"#2a2e36\"/><rect x=\"103.6\" y=\"68\" width=\"1\" height=\"1.4\" rx=\"0.7\" fill=\"#5fd0ff\">", ToStr(Call(an_16, V.Undef, ((V)("width")), ((V)("1;8.8;8.8;1;1")), ((V)(18D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.3;0.55;0.85;1\"")))), "</rect>"));
return Lit(ref _sh[13], _ln[13], Arr(((V)((-124D))), ((V)((-44D))), ((V)(248D)), ((V)(137D))), ((V)(s_550.Str)));
return default;
}, 0, "w72", false);
w92_73 = Fn((V _self606, int _argc607, V _a609, V _a610, V _a611, V _a612, V[] _rest608) => {
MC[] _mc644 = _mc;
V KT_613 = default;
V VA_614 = default;
V cyc_615 = default;
double x0_616 = 0;
double y0_617 = 0;
double w_618 = 0;
double h_619 = 0;
V R_620 = default;
JsStrBuf s_621 = null;
JsStrBuf sc_622 = null;
JsStrBuf sky_623 = null;
JsStrBuf lit_624 = null;
V rain_625 = default;
V snow_626 = default;
V icons_627 = default;
if (_self606.IsNullish) _self606 = GlobalV;
KT_613 = ((V)(" keyTimes=\"0;0.2;0.25;0.45;0.5;0.7;0.75;0.95;1\""));
VA_614 = Arr(((V)("1;1;0;0;0;0;0;0;1")), ((V)("0;0;1;1;0;0;0;0;0")), ((V)("0;0;0;0;1;1;0;0;0")), ((V)("0;0;0;0;0;0;1;1;0")));
cyc_615 = Fn((V _arrowThis635, int _argc628, V i_634, V _a631, V _a632, V _a633, V[] _rest629) => {
return Call(an_16, V.Undef, ((V)("opacity")), GetK(VA_614, i_634), ((V)(32D)), ((V)(0D)), KT_613);
}, 1, "", true);
x0_616 = (-128D);
y0_617 = (-42D);
w_618 = 256D;
h_619 = 132D;
R_620 = Call(rng_23, V.Undef, ((V)("w92")));
s_621 = new JsStrBuf(string.Concat(string.Concat("<defs>", ToStr(WDEF_60), "<linearGradient id=\"s0\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#5fb0f0\"/><stop offset=\"1\" stop-color=\"#d4f0ff\"/></linearGradient><linearGradient id=\"s1\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#4f5c6c\"/><stop offset=\"1\" stop-color=\"#93a2b0\"/></linearGradient><linearGradient id=\"s2\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#070b26\"/><stop offset=\"1\" stop-color=\"#2c2664\"/></linearGradient><linearGradient id=\"s3\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9fb0c2\"/><stop offset=\"1\" stop-color=\"#e6edf3\"/></linearGradient>"), "<radialGradient id=\"sun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff8d0\"/><stop offset=\"0.35\" stop-color=\"#ffe7a0\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffe7a0\" stop-opacity=\"0\"/></radialGradient><pattern id=\"scn\" width=\"4\" height=\"1.4\" patternUnits=\"userSpaceOnUse\"><rect width=\"4\" height=\"0.45\" fill=\"#9ff8ff\" fill-opacity=\"0.07\"/></pattern>", string.Concat("<linearGradient id=\"shm\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#9ff8ff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#dffcff\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#9ff8ff\" stop-opacity=\"0\"/></linearGradient><clipPath id=\"gc\"><rect x=\"", NumStr(x0_616), "\" y=\"", NumStr(y0_617), "\" width=\"", NumStr(w_618), "\" height=\"", NumStr(h_619), "\" rx=\"5\"/></clipPath></defs>")));
s_621.S(string.Concat("<rect x=\"", NumStr((x0_616 - 6D)), "\" y=\"", NumStr((y0_617 - 6D)), "\" width=\"", NumStr((w_618 + 12D)), "\" height=\"", NumStr((h_619 + 12D)), "\" rx=\"12\" fill=\"#3fd0ff\" opacity=\"0.3\" filter=\"url(#b2)\">", ToStr(Call(an_16, V.Undef, ((V)("opacity")), ((V)("0.22;0.38;0.22")), ((V)(4D)))), "</rect><rect x=\"", NumStr((x0_616 - 2D)), "\" y=\"", NumStr((y0_617 - 1D)), "\" width=\"", NumStr((w_618 + 6D)), "\" height=\"", NumStr((h_619 + 5D)), "\" rx=\"6\" fill=\"#000000\" opacity=\"0.2\" filter=\"url(#b2)\"/>"));
sc_622 = JsStrBuf.Local(string.Concat("<g>", ToStr(Call(cyc_615, V.Undef, ((V)(0D)))), "<rect x=\"", NumStr(x0_616), "\" y=\"", NumStr(y0_617), "\" width=\"", NumStr(w_618), "\" height=\"", NumStr(h_619), "\" fill=\"url(#s0)\"/><circle cx=\"70\" cy=\"-14\" r=\"26\" fill=\"url(#sun)\"/><circle cx=\"70\" cy=\"-14\" r=\"6\" fill=\"#fff6c8\"/>", ToStr(Call(drift_66, V.Undef, Add(Call(cloud_65, V.Undef, ((V)((-90D))), ((V)((-20D))), ((V)(1.2)), ((V)("#ffffff"))), Call(cloud_65, V.Undef, ((V)(0D)), ((V)((-28D))), ((V)(1D)), ((V)("#ffffff")))), ((V)(w_618)), ((V)(80D)))), "</g>"));
sc_622.S(string.Concat("<g opacity=\"0\">", ToStr(Call(cyc_615, V.Undef, ((V)(1D)))), "<rect x=\"", NumStr(x0_616), "\" y=\"", NumStr(y0_617), "\" width=\"", NumStr(w_618), "\" height=\"", NumStr(h_619), "\" fill=\"url(#s1)\"/>", ToStr(Call(drift_66, V.Undef, Add(Add(Call(cloud_65, V.Undef, ((V)((-100D))), ((V)((-26D))), ((V)(2D)), ((V)("#7a8696"))), Call(cloud_65, V.Undef, ((V)((-30D))), ((V)((-30D))), ((V)(2.4)), ((V)("#6e7a8a")))), Call(cloud_65, V.Undef, ((V)(50D)), ((V)((-24D))), ((V)(2D)), ((V)("#7a8696")))), ((V)(w_618)), ((V)(60D)))), "</g>"));
sc_622.S(string.Concat("<g opacity=\"0\">", ToStr(Call(cyc_615, V.Undef, ((V)(2D)))), "<rect x=\"", NumStr(x0_616), "\" y=\"", NumStr(y0_617), "\" width=\"", NumStr(w_618), "\" height=\"", NumStr(h_619), "\" fill=\"url(#s2)\"/>", ToStr(InvokeC(Call(rep_21, V.Undef, ((V)(60D)), Fn((V _arrowThis643, int _argc636, V i_642, V _a639, V _a640, V _a641, V[] _rest637) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_19, V.Undef, ((V)((x0_616 + (ToNum(Call(R_620, V.Undef)) * w_618)))))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)((y0_617 + (ToNum(Call(R_620, V.Undef)) * 70D)))))), "\" r=\"", ToStr(Call(f1_19, V.Undef, ((V)((0.25 + (ToNum(Call(R_620, V.Undef)) * 0.45)))))), "\" fill=\"#ffffff\">", ToStr(Call(an_16, V.Undef, ((V)("opacity")), ((V)("0.3;1;0.3")), ((V)((1.5 + (ToNum(Call(R_620, V.Undef)) * 3D)))), ((V)(((-ToNum(Call(R_620, V.Undef))) * 3D))))), "</circle>")));
}, 1, "", true)), "join", ref _mc644[39], ((V)("")))), "<circle cx=\"-70\" cy=\"-20\" r=\"8\" fill=\"#fff4d6\"/><circle cx=\"-66\" cy=\"-23\" r=\"7\" fill=\"#11163a\"/></g>"));
sc_622.S(string.Concat("<g opacity=\"0\">", ToStr(Call(cyc_615, V.Undef, ((V)(3D)))), "<rect x=\"", NumStr(x0_616), "\" y=\"", NumStr(y0_617), "\" width=\"", NumStr(w_618), "\" height=\"", NumStr(h_619), "\" fill=\"url(#s3)\"/></g>"));
sky_623 = JsStrBuf.Local("");
lit_624 = JsStrBuf.Local("");
{
double i_645 = 0;
i_645 = 0D;
while (true) {
if (!((i_645 < 26D))) break;
double bx_647 = 0;
double bw_648 = 0;
double bh_649 = 0;
double top_650 = 0;
V c_651 = default;
bx_647 = ((x0_616 + (i_645 * 10D)) + (ToNum(Call(R_620, V.Undef)) * 2D));
bw_648 = (6D + (ToNum(Call(R_620, V.Undef)) * 4D));
bh_649 = (26D + (ToNum(Call(R_620, V.Undef)) * 64D));
top_650 = (90D - bh_649);
c_651 = GetIdx(Arr(((V)("#34425f")), ((V)("#3c4b6a")), ((V)("#2c3a56"))), (i_645 % 3D));
sky_623.S(string.Concat("<rect x=\"", ToStr(Call(f1_19, V.Undef, ((V)(bx_647)))), "\" y=\"", ToStr(Call(f1_19, V.Undef, ((V)(top_650)))), "\" width=\"", ToStr(Call(f1_19, V.Undef, ((V)(bw_648)))), "\" height=\"", ToStr(Call(f1_19, V.Undef, ((V)(bh_649)))), "\" fill=\"", ToStr(c_651), "\"/><rect x=\"", ToStr(Call(f1_19, V.Undef, ((V)(bx_647)))), "\" y=\"", ToStr(Call(f1_19, V.Undef, ((V)(top_650)))), "\" width=\"", ToStr(Call(f1_19, V.Undef, ((V)((bw_648 * 0.3))))), "\" height=\"", ToStr(Call(f1_19, V.Undef, ((V)(bh_649)))), "\" fill=\"#ffffff\" opacity=\"0.06\"/>"));
if (((i_645 % 4D) == 1D)) {
sky_623.S(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)((bx_647 + (bw_648 / 2D)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((top_650 - 8D))))), "V", ToStr(Call(f1_19, V.Undef, ((V)(top_650)))), "\" stroke=\"", ToStr(c_651), "\" stroke-width=\"0.8\"/><circle cx=\"", ToStr(Call(f1_19, V.Undef, ((V)((bx_647 + (bw_648 / 2D)))))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)((top_650 - 8D))))), "\" r=\"0.7\" fill=\"#ff5a5a\">", ToStr(Call(an_16, V.Undef, ((V)("opacity")), ((V)("1;0.2;1")), ((V)(1.4)), ((V)(((-i_645) * 0.2))))), "</circle>"));
}
if (((i_645 % 5D) == 3D)) {
sky_623.S(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)(bx_647)))), " ", ToStr(Call(f1_19, V.Undef, ((V)(top_650)))), "Q", ToStr(Call(f1_19, V.Undef, ((V)((bx_647 + (bw_648 / 2D)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((top_650 - 5D))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((bx_647 + bw_648))))), " ", ToStr(Call(f1_19, V.Undef, ((V)(top_650)))), "Z\" fill=\"", ToStr(c_651), "\"/>"));
}
{
double j_652 = 0;
j_652 = 0D;
while (true) {
if (!((j_652 < ((bh_649 / 4D) - 1D)))) break;
{
double q_654 = 0;
q_654 = 0D;
while (true) {
if (!((q_654 < 2D))) break;
V on_656 = default;
on_656 = (LtN(Call(R_620, V.Undef), 0.55) ? V.True : V.False);
sky_623.S(string.Concat("<rect x=\"", ToStr(Call(f1_19, V.Undef, ((V)(((bx_647 + 1D) + (q_654 * (bw_648 / 2D))))))), "\" y=\"", ToStr(Call(f1_19, V.Undef, ((V)(((top_650 + 2D) + (j_652 * 4D)))))), "\" width=\"", ToStr(Call(f1_19, V.Undef, ((V)(((bw_648 / 2D) - 2D))))), "\" height=\"1.4\" fill=\"#cfe6ff\" opacity=\"0.22\"/>"));
if (Truthy(on_656)) {
lit_624.S(string.Concat("<rect x=\"", ToStr(Call(f1_19, V.Undef, ((V)(((bx_647 + 1D) + (q_654 * (bw_648 / 2D))))))), "\" y=\"", ToStr(Call(f1_19, V.Undef, ((V)(((top_650 + 2D) + (j_652 * 4D)))))), "\" width=\"", ToStr(Call(f1_19, V.Undef, ((V)(((bw_648 / 2D) - 2D))))), "\" height=\"1.4\" fill=\"#ffd77a\"/>"));
}
q_654++;
}
}
j_652++;
}
}
i_645++;
}
}
sc_622.S(sky_623.Str).S(string.Concat("<g opacity=\"0\">", ToStr(Call(cyc_615, V.Undef, ((V)(2D)))), "<rect x=\"", NumStr(x0_616), "\" y=\"", NumStr(y0_617), "\" width=\"", NumStr(w_618), "\" height=\"", NumStr(h_619), "\" fill=\"#0b1030\" opacity=\"0.35\"/>", lit_624.Str, "</g>"));
rain_625 = InvokeC(Call(rep_21, V.Undef, ((V)(70D)), Fn((V _arrowThis663, int _argc657, V _a659, V _a660, V _a661, V _a662, V[] _rest658) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)((x0_616 + (ToNum(Call(R_620, V.Undef)) * w_618)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((y0_617 + (ToNum(Call(R_620, V.Undef)) * h_619)))))), "l-1.2 4\" stroke=\"#cfe0f0\" stroke-width=\"0.35\" opacity=\"0.7\"/>")));
}, 0, "", true)), "join", ref _mc644[40], ((V)("")));
sc_622.S(string.Concat("<g opacity=\"0\">", ToStr(Call(cyc_615, V.Undef, ((V)(1D)))), "<g>", ToStr(Call(at_17, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;-6 ", NumStr(h_619)))), ((V)(0.9)))), ToStr(rain_625), "<g transform=\"translate(6 ", NumStr((-h_619)), ")\">", ToStr(rain_625), "</g></g></g>"));
snow_626 = InvokeC(Call(rep_21, V.Undef, ((V)(60D)), Fn((V _arrowThis670, int _argc664, V _a666, V _a667, V _a668, V _a669, V[] _rest665) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_19, V.Undef, ((V)((x0_616 + (ToNum(Call(R_620, V.Undef)) * w_618)))))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)((y0_617 + (ToNum(Call(R_620, V.Undef)) * h_619)))))), "\" r=\"", ToStr(Call(f1_19, V.Undef, ((V)((0.4 + (ToNum(Call(R_620, V.Undef)) * 0.6)))))), "\" fill=\"#ffffff\"/>")));
}, 0, "", true)), "join", ref _mc644[41], ((V)("")));
sc_622.S(string.Concat("<g opacity=\"0\">", ToStr(Call(cyc_615, V.Undef, ((V)(3D)))), "<g>", ToStr(Call(at_17, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;8 ", NumStr(h_619)))), ((V)(9D)))), ToStr(snow_626), "<g transform=\"translate(-8 ", NumStr((-h_619)), ")\">", ToStr(snow_626), "</g></g><rect x=\"", NumStr(x0_616), "\" y=\"86\" width=\"", NumStr(w_618), "\" height=\"4\" fill=\"#ffffff\" opacity=\"0.9\"/></g>"));
sc_622.V(InvokeC(Call(rep_21, V.Undef, ((V)(3D)), Fn((V _arrowThis678, int _argc671, V i_677, V _a674, V _a675, V _a676, V[] _rest672) => {
return ((V)(string.Concat("<g><animateMotion dur=\"", NumStr((9D + (ToNum(i_677) * 4D))), "s\" begin=\"", NumStr(((-ToNum(i_677)) * 3D)), "s\" repeatCount=\"indefinite\" path=\"M", NumStr((x0_616 - 10D)), " ", NumStr(((-4D) + (ToNum(i_677) * 12D))), "Q0 ", NumStr(((-14D) + (ToNum(i_677) * 10D))), " ", NumStr(((x0_616 + w_618) + 10D)), " ", NumStr((2D + (ToNum(i_677) * 10D))), "\"/><rect x=\"-2.6\" y=\"-0.9\" width=\"5.2\" height=\"1.8\" rx=\"0.9\" fill=\"#d8e4f0\"/><circle cx=\"2.4\" r=\"0.6\" fill=\"#ffe680\"/><circle cx=\"-2.4\" r=\"0.5\" fill=\"#ff5a6a\"/></g>")));
}, 1, "", true)), "join", ref _mc644[42], ((V)(""))));
sc_622.S(string.Concat("<rect x=\"", NumStr(x0_616), "\" y=\"", NumStr(y0_617), "\" width=\"", NumStr(w_618), "\" height=\"", NumStr(h_619), "\" fill=\"url(#scn)\"/><rect x=\"", NumStr((x0_616 - 60D)), "\" y=\"", NumStr(y0_617), "\" width=\"40\" height=\"", NumStr(h_619), "\" fill=\"url(#shm)\" transform=\"skewX(-14)\">", ToStr(Call(at_17, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;0 0;", NumStr((w_618 + 120D)), " 0"))), ((V)(7D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.4;1\" additive=\"sum\"")))), "</rect>"));
s_621.S(string.Concat("<g clip-path=\"url(#gc)\">", sc_622.Str, ToStr(Call(glassRef_68, V.Undef, ((V)(x0_616)), ((V)(y0_617)), ((V)(w_618)), ((V)(h_619)))), "</g>"));
s_621.S(string.Concat("<rect x=\"", NumStr(x0_616), "\" y=\"", NumStr(y0_617), "\" width=\"", NumStr(w_618), "\" height=\"", NumStr(h_619), "\" rx=\"5\" fill=\"none\" stroke=\"#12141a\" stroke-width=\"2.4\"/><rect x=\"", NumStr((x0_616 + 1.4)), "\" y=\"", NumStr((y0_617 + 1.4)), "\" width=\"", NumStr((w_618 - 2.8)), "\" height=\"", NumStr((h_619 - 2.8)), "\" rx=\"4\" fill=\"none\" stroke=\"#5ff0ff\" stroke-width=\"0.6\">", ToStr(Call(an_16, V.Undef, ((V)("opacity")), ((V)("0.5;1;0.5")), ((V)(2.6)))), "</rect>"));
InvokeC(Arr(Arr(((V)(x0_616)), ((V)(y0_617))), Arr(((V)((x0_616 + w_618))), ((V)(y0_617))), Arr(((V)(x0_616)), ((V)((y0_617 + h_619)))), Arr(((V)((x0_616 + w_618))), ((V)((y0_617 + h_619))))), "forEach", ref _mc644[43], Fn((V _arrowThis690, int _argc679, V _a681, V _a682, V _a683, V _a684, V[] _rest680) => {
V x_687 = default;
V y_689 = default;
{ V _t685 = ListOf(_a681);
{ V _t686 = GetIdx(_t685, 0D);
x_687 = _t686; }
{ V _t688 = GetIdx(_t685, 1D);
y_689 = _t688; }
}
return ((V)(s_621.S(string.Concat("<circle cx=\"", ToStr(x_687), "\" cy=\"", ToStr(y_689), "\" r=\"1.6\" fill=\"#1a1d24\" stroke=\"#5ff0ff\" stroke-width=\"0.4\"/>")).Str));
}, 1, "", true));
icons_627 = Arr(((V)(JsStrBuf.Begin().S("<circle r=\"2.6\" fill=\"#ffd34a\"/>").V(InvokeC(Call(rep_21, V.Undef, ((V)(8D)), Fn((V _arrowThis698, int _argc691, V i_697, V _a694, V _a695, V _a696, V[] _rest692) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)((3.4 * FdLibm.Cos(((ToNum(i_697) * PI_14) / 4D))))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((3.4 * FdLibm.Sin(((ToNum(i_697) * PI_14) / 4D))))))), "l", ToStr(Call(f1_19, V.Undef, ((V)((1.2 * FdLibm.Cos(((ToNum(i_697) * PI_14) / 4D))))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((1.2 * FdLibm.Sin(((ToNum(i_697) * PI_14) / 4D))))))), "\" stroke=\"#ffd34a\" stroke-width=\"0.6\"/>")));
}, 1, "", true)), "join", ref _mc644[44], ((V)("")))).End())), ((V)("<ellipse cy=\"-0.6\" rx=\"3.8\" ry=\"2\" fill=\"#cfd8e2\"/><path d=\"M-2 2l-0.6 2M0 2l-0.6 2M2 2l-0.6 2\" stroke=\"#8fd0ff\" stroke-width=\"0.5\"/>")), ((V)("<circle r=\"3\" fill=\"#fff4d6\"/><circle cx=\"1.4\" cy=\"-1\" r=\"2.6\" fill=\"#0b1a2a\"/>")), ((V)("<path d=\"M0 -3.4V3.4M-3 -1.7L3 1.7M-3 1.7L3 -1.7\" stroke=\"#ffffff\" stroke-width=\"0.6\"/>")));
s_621.S(string.Concat("<g transform=\"translate(", NumStr((x0_616 + 6D)), " ", NumStr((y0_617 + 6D)), ")\"><rect width=\"38\" height=\"12\" rx=\"3\" fill=\"#0b1a2a\" opacity=\"0.6\" stroke=\"#5ff0ff\" stroke-width=\"0.35\"/>")).V(InvokeC(InvokeC(icons_627, "map", ref _mc644[45], Fn((V _arrowThis707, int _argc699, V ic_705, V i_706, V _a703, V _a704, V[] _rest700) => {
return ((V)(string.Concat("<g opacity=\"", NumStr((Truthy(i_706) ? 0D : 1D)), "\">", ToStr(Call(cyc_615, V.Undef, i_706)), "<g transform=\"translate(6.4 6)\">", ToStr(ic_705), "</g><text x=\"14\" y=\"7.6\" font-family=\"Arial,Helvetica,sans-serif\" font-weight=\"700\" font-size=\"4.2\" fill=\"#e8feff\">", ToStr(GetK(Arr(((V)("24\u00b0")), ((V)("17\u00b0")), ((V)("9\u00b0")), ((V)("-2\u00b0"))), i_706)), "</text></g>")));
}, 2, "", true)), "join", ref _mc644[46], ((V)("")))).S("<text x=\"35\" y=\"4.6\" text-anchor=\"end\" font-family=\"Arial,Helvetica,sans-serif\" font-weight=\"700\" font-size=\"1.8\" fill=\"#5ff0ff\">LIVE SKY</text></g>");
return Lit(ref _sh[14], _ln[14], Arr(((V)((-136D))), ((V)((-50D))), ((V)(272D)), ((V)(148D))), ((V)(s_621.Str)));
return default;
}, 0, "w92", false);
RD_8 = GetC(GV("window", ref _ic708[0]), "RenoDraw", ref _ic708[1]);
X_9 = GetC(GV("window", ref _ic708[2]), "House3D", ref _ic708[3]);
if (!(Truthy((((((((((RD_8 is var _t709 && !Truthy(_t709) ? _t709 : GetC(RD_8, "PLUS18", ref _ic708[4])) is var _t710 && !Truthy(_t710) ? _t710 : GetC(RD_8, "H12", ref _ic708[5])) is var _t711 && !Truthy(_t711) ? _t711 : GetC(GetC(RD_8, "H12", ref _ic708[6]), "tile", ref _ic708[7])) is var _t712 && !Truthy(_t712) ? _t712 : GetC(RD_8, "H15", ref _ic708[8])) is var _t713 && !Truthy(_t713) ? _t713 : GetC(RD_8, "H11", ref _ic708[9])) is var _t714 && !Truthy(_t714) ? _t714 : GetC(RD_8, "H10", ref _ic708[10])) is var _t715 && !Truthy(_t715) ? _t715 : X_9) is var _t716 && !Truthy(_t716) ? _t716 : GetC(X_9, "K", ref _ic708[11])) is var _t717 && !Truthy(_t717) ? _t717 : GetC(X_9, "SPEC", ref _ic708[12]))))) {
Call(GV("setTimeout", ref _ic708[13]), V.Undef, boot_718.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS19", ref _ic708[14]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic708[15]);
shade_11 = GetC(K_10, "shade", ref _ic708[16]);
N_12 = GetC(RD_8, "N", ref _ic708[17]);
H_13 = GetC(RD_8, "H10", ref _ic708[18]);
PI_14 = System.Math.PI;
{ V _t719 = H_13;
if (_t719.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t719));
{ V _t720 = Get(_t719, "cam");
cam_15 = _t720; }
{ V _t721 = Get(_t719, "an");
an_16 = _t721; }
{ V _t722 = Get(_t719, "at");
at_17 = _t722; }
{ V _t723 = Get(_t719, "SPL");
SPL_18 = _t723; }
{ V _t724 = Get(_t719, "f1");
f1_19 = _t724; }
{ V _t725 = Get(_t719, "n4");
n4_20 = _t725; }
{ V _t726 = Get(_t719, "rep");
rep_21 = _t726; }
{ V _t727 = Get(_t719, "P2");
P2_22 = _t727; }
{ V _t728 = Get(_t719, "rng");
rng_23 = _t728; } }
{ V _t729 = GetC(RD_8, "H11", ref _ic708[19]);
if (_t729.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t729));
{ V _t730 = Get(_t729, "ext");
ext_24 = _t730; } }
{ V _t731 = GetC(RD_8, "H12", ref _ic708[20]);
if (_t731.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t731));
{ V _t732 = Get(_t731, "DEF12");
DEF12_25 = _t732; }
{ V _t733 = Get(_t731, "WD");
WD_26 = _t733; }
{ V _t734 = Get(_t731, "wsh");
wsh_27 = _t734; }
{ V _t735 = Get(_t731, "innerW");
innerW_28 = _t735; }
{ V _t736 = Get(_t731, "tile");
tile_29 = _t736; }
{ V _t737 = Get(_t731, "blot");
blot_30 = _t737; }
{ V _t738 = Get(_t731, "outlet");
outlet_31 = _t738; }
{ V _t739 = Get(_t731, "BB");
BB_32 = _t739; }
{ V _t740 = Get(_t731, "SURF12");
SURF12_33 = _t740; } }
{ V _t741 = GetC(RD_8, "H15", ref _ic708[21]);
if (_t741.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t741));
{ V _t742 = Get(_t741, "box3");
box3_34 = _t742; }
{ V _t743 = Get(_t741, "cyl3");
cyl3_35 = _t743; } }
sph_36 = Fn((V _arrowThis755, int _argc744, V C_750, V q_751, V r_752, V col_753, V[] _rest745) => {
MC[] _mc757 = _mc;
IC[] _ic758 = _ic;
V c_756 = default;
V o_754 = default;
o_754 = (_argc744 > 4 ? _rest745[0] : V.Undef);
c_756 = InvokeC(C_750, "P", ref _mc757[47], q_751);
return ((V)(JsStrBuf.Begin().V(Invoke(H_13, "sph", C_750, q_751, r_752, col_753, o_754)).S(string.Concat("<circle cx=\"", ToStr(Call(f1_19, V.Undef, GetI(c_756, 0))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, GetI(c_756, 1))), "\" r=\"", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(r_752) * ToNum(GetC(C_750, "k", ref _ic758[22]))))))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_11, V.Undef, col_753, ((V)(0.35)))), "\" stroke-width=\"0.5\"/>")).End()));
return default;
}, 5, "", true);
pane_37 = Fn((V _arrowThis772, int _argc759, V C_765, V O_766, V U_767, V V_768, V[] _rest760) => {
IC[] _ic773 = _ic;
V w_769 = default;
V h_770 = default;
V o_771 = default;
w_769 = (_argc759 > 4 ? _rest760[0] : V.Undef);
h_770 = (_argc759 > 5 ? _rest760[1] : V.Undef);
o_771 = (_argc759 > 6 ? _rest760[2] : V.Undef);
return Invoke(GetC(RD_8, "H11", ref _ic773[23]), "pane", C_765, O_766, U_767, V_768, w_769, h_770, Object_assign(NewObj(0).V, o_771, Lit(ref _sh[15], _ln[15], ((V)(0.3)), ((V)(0.12)), ((V)(0.03)))));
}, 7, "", true);
xe_38 = Fn((V _arrowThis781, int _argc774, V s_780, V _a777, V _a778, V _a779, V[] _rest775) => {
MC[] _mc782 = _mc;
return InvokeC(InvokeC(InvokeC(InvokeC(((V)(ToStrS(s_780))), "replace", ref _mc782[48], NewRegExp(RX3, "&", "g"), ((V)("&amp;"))), "replace", ref _mc782[49], NewRegExp(RX2, "<", "g"), ((V)("&lt;"))), "replace", ref _mc782[50], NewRegExp(RX1, ">", "g"), ((V)("&gt;"))), "replace", ref _mc782[51], NewRegExp(RX0, "\"", "g"), ((V)("&quot;")));
}, 1, "", true);
T_39 = Fn((V _arrowThis795, int _argc783, V x_789, V y_790, V sz_791, V col_792, V[] _rest784) => {
V txt_793 = default;
V ex_794 = default;
txt_793 = (_argc783 > 4 ? _rest784[0] : V.Undef);
ex_794 = (_argc783 > 5 ? _rest784[1] : V.Undef);
return ((V)(string.Concat("<text x=\"", ToStr(Call(f1_19, V.Undef, x_789)), "\" y=\"", ToStr(Call(f1_19, V.Undef, y_790)), "\" text-anchor=\"middle\" font-family=\"Arial,Helvetica,sans-serif\" font-weight=\"700\" font-size=\"", ToStr(Call(f1_19, V.Undef, sz_791)), "\" fill=\"", ToStr(col_792), "\"", (Truthy(ex_794) ? JsStrBuf.Begin().S(" ").V(ex_794).End() : ""), ">", ToStr(txt_793), "</text>")));
}, 6, "", true);
SCRIPT_40 = ((V)("'Brush Script MT','Segoe Script','Lucida Handwriting',cursive"));
HAND_41 = ((V)("'Segoe Print','Comic Sans MS','Marker Felt',cursive"));
SERIF_42 = ((V)("Georgia,'Times New Roman',serif"));
DEF19_43 = ((V)(JsStrBuf.Begin().V(DEF12_25).S("<pattern id=\"tw19\" width=\"0.9\" height=\"0.9\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0.45H0.9M0.45 0V0.9\" stroke=\"#5a4a30\" stroke-opacity=\"0.12\" stroke-width=\"0.18\"/></pattern>").S("<linearGradient id=\"br19\" x1=\"0\" y1=\"0\" x2=\"0.3\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0b0\"/><stop offset=\"0.35\" stop-color=\"#e2b456\"/><stop offset=\"0.7\" stop-color=\"#b38432\"/><stop offset=\"1\" stop-color=\"#7a5418\"/></linearGradient>").S("<linearGradient id=\"gd19\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff3c0\" stop-opacity=\"0.55\"/><stop offset=\"0.4\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.75\" stop-color=\"#5a3a08\" stop-opacity=\"0.18\"/><stop offset=\"1\" stop-color=\"#5a3a08\" stop-opacity=\"0.32\"/></linearGradient>").End()));
capBoard_44 = Fn((V _arrowThis804, int _argc796, V col_802, V h_803, V _a800, V _a801, V[] _rest797) => {
double t_805 = 0;
t_805 = (ToNum(BB_32) - ToNum(h_803));
return ((V)(string.Concat("<rect y=\"", ToStr(Call(f1_19, V.Undef, ((V)((t_805 - 0.9))))), "\" width=\"80\" height=\"0.9\" fill=\"#000000\" opacity=\"0.14\" filter=\"url(#wb1)\"/><rect y=\"", ToStr(Call(f1_19, V.Undef, ((V)(t_805)))), "\" width=\"80\" height=\"", ToStr(Call(f1_19, V.Undef, h_803)), "\" fill=\"", ToStr(col_802), "\"/><rect y=\"", ToStr(Call(f1_19, V.Undef, ((V)(t_805)))), "\" width=\"80\" height=\"0.35\" fill=\"", ToStr(Call(shade_11, V.Undef, col_802, ((V)(1.12)))), "\"/><rect y=\"", ToStr(Call(f1_19, V.Undef, ((V)((t_805 + 0.55))))), "\" width=\"80\" height=\"0.2\" fill=\"", ToStr(Call(shade_11, V.Undef, col_802, ((V)(0.8)))), "\"/><rect y=\"", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(BB_32) - 0.25))))), "\" width=\"80\" height=\"0.25\" fill=\"", ToStr(Call(shade_11, V.Undef, col_802, ((V)(0.86)))), "\"/>")));
return default;
}, 2, "", true);
swPlate_45 = Fn((V _arrowThis815, int _argc806, V x_812, V y_813, V col_814, V _a811, V[] _rest807) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_19, V.Undef, Add(x_812, ((V)(0.25))))), "\" y=\"", ToStr(Call(f1_19, V.Undef, Add(y_813, ((V)(0.35))))), "\" width=\"1.6\" height=\"2.5\" rx=\"0.2\" fill=\"#000000\" opacity=\"0.2\" filter=\"url(#wb1)\"/><rect x=\"", ToStr(x_812), "\" y=\"", ToStr(y_813), "\" width=\"1.6\" height=\"2.5\" rx=\"0.2\" fill=\"", ToStr(col_814), "\" stroke=\"", ToStr(Call(shade_11, V.Undef, col_814, ((V)(0.72)))), "\" stroke-width=\"0.1\"/><rect x=\"", ToStr(Call(f1_19, V.Undef, Add(x_812, ((V)(0.58))))), "\" y=\"", ToStr(Call(f1_19, V.Undef, Add(y_813, ((V)(0.7))))), "\" width=\"0.44\" height=\"1.1\" rx=\"0.12\" fill=\"", ToStr(Call(shade_11, V.Undef, col_814, ((V)(0.93)))), "\" stroke=\"", ToStr(Call(shade_11, V.Undef, col_814, ((V)(0.7)))), "\" stroke-width=\"0.08\"/><rect x=\"", ToStr(Call(f1_19, V.Undef, Add(x_812, ((V)(0.6))))), "\" y=\"", ToStr(Call(f1_19, V.Undef, Add(y_813, ((V)(0.72))))), "\" width=\"0.4\" height=\"0.45\" fill=\"#ffffff\" opacity=\"0.7\"/>")));
}, 3, "", true);
scuffs_46 = Fn((V _arrowThis826, int _argc816, V seed_822, V n_823, V a_824, V b_825, V[] _rest817) => {
MC[] _mc835 = _mc;
V R_827 = default;
R_827 = Call(rng_23, V.Undef, seed_822);
return InvokeC(Call(rep_21, V.Undef, n_823, Fn((V _arrowThis834, int _argc828, V _a830, V _a831, V _a832, V _a833, V[] _rest829) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(Call(R_827, V.Undef)) * 78D))))), " ", ToStr(Call(f1_19, V.Undef, Add(Add(BB_32, ((V)(0.5))), ((V)((ToNum(Call(R_827, V.Undef)) * 1.6)))))), "h", ToStr(Call(f1_19, V.Undef, ((V)((0.6 + (ToNum(Call(R_827, V.Undef)) * 1.6)))))), "\" stroke=\"", ToStr((LtN(Call(R_827, V.Undef), 0.5) ? a_824 : b_825)), "\" stroke-width=\"", ToStr(Call(f1_19, V.Undef, ((V)((0.12 + (ToNum(Call(R_827, V.Undef)) * 0.16)))))), "\" stroke-linecap=\"round\" opacity=\"0.6\"/>")));
}, 0, "", true)), "join", ref _mc835[52], ((V)("")));
return default;
}, 4, "", true);
Object_assign(SURF12_33, Lit(ref _sh[16], _ln[16], sPaper_47, sSage_48, sWain_49, sHerr_50, sMarb_51));
MONTHS_52 = Arr(((V)("JANUARY")), ((V)("FEBRUARY")), ((V)("MARCH")), ((V)("APRIL")), ((V)("MAY")), ((V)("JUNE")), ((V)("JULY")), ((V)("AUGUST")), ((V)("SEPTEMBER")), ((V)("OCTOBER")), ((V)("NOVEMBER")), ((V)("DECEMBER")));
DAYS_53 = Arr(((V)("Sun")), ((V)("Mon")), ((V)("Tue")), ((V)("Wed")), ((V)("Thu")), ((V)("Fri")), ((V)("Sat")));
pizzaPhoto_54 = Fn((V _arrowThis845, int _argc836, V p_842, V w_843, V h_844, V _a841, V[] _rest837) => {
MC[] _mc895 = _mc;
double cx_846 = 0;
double cy_847 = 0;
double r_848 = 0;
double a0_849 = 0;
double a1_850 = 0;
V wedge_851 = default;
V sl_852 = default;
double sx_853 = 0;
double sy_854 = 0;
V R_855 = default;
V pep_856 = default;
cx_846 = (ToNum(w_843) * 0.4);
cy_847 = (ToNum(h_844) * 0.56);
r_848 = (ToNum(h_844) * 0.42);
a0_849 = (-0.45);
a1_850 = 0.35;
wedge_851 = Fn((V _arrowThis864, int _argc857, V rr_863, V _a860, V _a861, V _a862, V[] _rest858) => {
return ((V)(string.Concat("M", ToStr(Call(f1_19, V.Undef, ((V)(cx_846)))), " ", ToStr(Call(f1_19, V.Undef, ((V)(cy_847)))), "L", ToStr(Call(f1_19, V.Undef, ((V)((cx_846 + (ToNum(rr_863) * FdLibm.Cos(a1_850))))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((cy_847 + (ToNum(rr_863) * FdLibm.Sin(a1_850))))))), "A", ToStr(Call(f1_19, V.Undef, rr_863)), " ", ToStr(Call(f1_19, V.Undef, rr_863)), " 0 1 1 ", ToStr(Call(f1_19, V.Undef, ((V)((cx_846 + (ToNum(rr_863) * FdLibm.Cos(a0_849))))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((cy_847 + (ToNum(rr_863) * FdLibm.Sin(a0_849))))))), "Z")));
}, 1, "", true);
sl_852 = Fn((V _arrowThis872, int _argc865, V rr_871, V _a868, V _a869, V _a870, V[] _rest866) => {
return ((V)(string.Concat("M0 0L", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(rr_871) * FdLibm.Cos(a0_849)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(rr_871) * FdLibm.Sin(a0_849)))))), "A", ToStr(Call(f1_19, V.Undef, rr_871)), " ", ToStr(Call(f1_19, V.Undef, rr_871)), " 0 0 1 ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(rr_871) * FdLibm.Cos(a1_850)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(rr_871) * FdLibm.Sin(a1_850)))))), "Z")));
}, 1, "", true);
sx_853 = (cx_846 + (r_848 * 0.42));
sy_854 = (cy_847 - (r_848 * 0.18));
R_855 = Call(rng_23, V.Undef, ((V)(JsStrBuf.Begin().S("pz").V(p_842).End())));
pep_856 = Fn((V _arrowThis882, int _argc873, V x_879, V y_880, V k_881, V _a878, V[] _rest874) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_19, V.Undef, x_879)), "\" cy=\"", ToStr(Call(f1_19, V.Undef, y_880)), "\" r=\"", ToStr(Call(f1_19, V.Undef, ((V)(((r_848 * 0.13) * ToNum(k_881)))))), "\" fill=\"#b8352a\"/><circle cx=\"", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(x_879) - (r_848 * 0.03)))))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(y_880) - (r_848 * 0.03)))))), "\" r=\"", ToStr(Call(f1_19, V.Undef, ((V)(((r_848 * 0.05) * ToNum(k_881)))))), "\" fill=\"#e2675a\" opacity=\"0.7\"/>")));
}, 3, "", true);
return ((V)(JsStrBuf.Begin().S(string.Concat("<defs><pattern id=\"", ToStr(p_842), "t\" width=\"3\" height=\"3\" patternUnits=\"userSpaceOnUse\"><rect width=\"3\" height=\"3\" fill=\"#f4eee4\"/><rect width=\"1.5\" height=\"1.5\" fill=\"#d9483b\"/><rect x=\"1.5\" y=\"1.5\" width=\"1.5\" height=\"1.5\" fill=\"#d9483b\"/></pattern><radialGradient id=\"", ToStr(p_842), "c\" cx=\"45%\" cy=\"40%\" r=\"62%\"><stop offset=\"0\" stop-color=\"#ffe58a\"/><stop offset=\"1\" stop-color=\"#eab348\"/></radialGradient><clipPath id=\"", ToStr(p_842), "k\"><rect width=\"", ToStr(Call(f1_19, V.Undef, w_843)), "\" height=\"", ToStr(Call(f1_19, V.Undef, h_844)), "\"/></clipPath></defs>")).S(string.Concat("<g clip-path=\"url(#", ToStr(p_842), "k)\"><rect width=\"", ToStr(Call(f1_19, V.Undef, w_843)), "\" height=\"", ToStr(Call(f1_19, V.Undef, h_844)), "\" fill=\"url(#", ToStr(p_842), "t)\"/><ellipse cx=\"", ToStr(Call(f1_19, V.Undef, ((V)((cx_846 + 1D))))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)((cy_847 + 1.4))))), "\" rx=\"", ToStr(Call(f1_19, V.Undef, ((V)((r_848 * 1.02))))), "\" ry=\"", ToStr(Call(f1_19, V.Undef, ((V)((r_848 * 0.98))))), "\" fill=\"#000000\" opacity=\"0.2\"/>")).S(string.Concat("<path d=\"", ToStr(Call(wedge_851, V.Undef, ((V)(r_848)))), "\" fill=\"#d9974c\"/><path d=\"", ToStr(Call(wedge_851, V.Undef, ((V)((r_848 * 0.88))))), "\" fill=\"#c8452e\"/><path d=\"", ToStr(Call(wedge_851, V.Undef, ((V)((r_848 * 0.82))))), "\" fill=\"url(#", ToStr(p_842), "c)\"/>")).V(InvokeC(InvokeC(Arr(Arr(((V)((-0.5))), ((V)((-0.4)))), Arr(((V)(0.2)), ((V)((-0.62)))), Arr(((V)((-0.6))), ((V)(0.3))), Arr(((V)((-0.05))), ((V)(0.08))), Arr(((V)(0.15)), ((V)(0.6))), Arr(((V)((-0.35))), ((V)(0.68)))), "map", ref _mc895[53], Fn((V _arrowThis894, int _argc883, V _a885, V _a886, V _a887, V _a888, V[] _rest884) => {
V a_891 = default;
V b_893 = default;
{ V _t889 = ListOf(_a885);
{ V _t890 = GetIdx(_t889, 0D);
a_891 = _t890; }
{ V _t892 = GetIdx(_t889, 1D);
b_893 = _t892; }
}
return Call(pep_856, V.Undef, ((V)((cx_846 + (ToNum(a_891) * r_848)))), ((V)((cy_847 + (ToNum(b_893) * r_848)))), ((V)(1D)));
}, 1, "", true)), "join", ref _mc895[54], ((V)("")))).V(InvokeC(Call(rep_21, V.Undef, ((V)(5D)), Fn((V _arrowThis903, int _argc896, V i_902, V _a899, V _a900, V _a901, V[] _rest897) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_19, V.Undef, ((V)((cx_846 + ((ToNum(Call(R_855, V.Undef)) - 0.6) * r_848)))))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)((cy_847 + ((ToNum(Call(R_855, V.Undef)) - 0.5) * r_848)))))), "\" rx=\"", ToStr(Call(f1_19, V.Undef, ((V)((r_848 * 0.08))))), "\" ry=\"", ToStr(Call(f1_19, V.Undef, ((V)((r_848 * 0.04))))), "\" fill=\"#3f8a3a\" transform=\"rotate(", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(Call(R_855, V.Undef)) * 180D))))), " ", ToStr(Call(f1_19, V.Undef, ((V)(cx_846)))), " ", ToStr(Call(f1_19, V.Undef, ((V)(cy_847)))), ")\"/>")));
}, 1, "", true)), "join", ref _mc895[55], ((V)("")))).S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_19, V.Undef, ((V)((sx_853 + (r_848 * 0.3)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((sy_854 - (r_848 * 0.08)))))), ") rotate(-8)\"><path d=\"", ToStr(Call(sl_852, V.Undef, ((V)(r_848)))), "\" fill=\"#d9974c\"/><path d=\"", ToStr(Call(sl_852, V.Undef, ((V)((r_848 * 0.88))))), "\" fill=\"#c8452e\"/><path d=\"", ToStr(Call(sl_852, V.Undef, ((V)((r_848 * 0.82))))), "\" fill=\"url(#", ToStr(p_842), "c)\"/>", ToStr(Call(pep_856, V.Undef, ((V)((r_848 * 0.5))), ((V)(((-r_848) * 0.04))), ((V)(0.9)))), "</g>")).V(InvokeC(Call(rep_21, V.Undef, ((V)(3D)), Fn((V _arrowThis911, int _argc904, V i_910, V _a907, V _a908, V _a909, V[] _rest905) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)((cx_846 + (r_848 * 0.8)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((cy_847 - (r_848 * (0.2 - (ToNum(i_910) * 0.14)))))))), "q", ToStr(Call(f1_19, V.Undef, ((V)((r_848 * 0.12))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((r_848 * 0.05))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((r_848 * 0.3))))), " ", ToStr(Call(f1_19, V.Undef, ((V)(((-r_848) * 0.04))))), "\" stroke=\"#ffe58a\" stroke-width=\"", ToStr(Call(f1_19, V.Undef, ((V)((r_848 * 0.05))))), "\" fill=\"none\" stroke-linecap=\"round\"/>")));
}, 1, "", true)), "join", ref _mc895[56], ((V)("")))).V(InvokeC(Call(rep_21, V.Undef, ((V)(3D)), Fn((V _arrowThis919, int _argc912, V i_918, V _a915, V _a916, V _a917, V[] _rest913) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)(((cx_846 - (r_848 * 0.3)) + ((ToNum(i_918) * r_848) * 0.3)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((cy_847 - (r_848 * 1.08)))))), "q", ToStr(Call(f1_19, V.Undef, ((V)(((-r_848) * 0.12))))), " ", ToStr(Call(f1_19, V.Undef, ((V)(((-r_848) * 0.15))))), " 0 ", ToStr(Call(f1_19, V.Undef, ((V)(((-r_848) * 0.3))))), "t0 ", ToStr(Call(f1_19, V.Undef, ((V)(((-r_848) * 0.3))))), "\" stroke=\"#ffffff\" stroke-width=\"0.3\" fill=\"none\" opacity=\"0.7\"/>")));
}, 1, "", true)), "join", ref _mc895[57], ((V)("")))).S(string.Concat("<rect width=\"", ToStr(Call(f1_19, V.Undef, w_843)), "\" height=\"", ToStr(Call(f1_19, V.Undef, h_844)), "\" fill=\"#ffe9b0\" opacity=\"0.16\"/></g><rect width=\"", ToStr(Call(f1_19, V.Undef, w_843)), "\" height=\"", ToStr(Call(f1_19, V.Undef, h_844)), "\" fill=\"none\" stroke=\"#cbbd9c\" stroke-width=\"0.3\"/>")).End()));
return default;
}, 3, "", true);
SetC(N_12, "cal19", Fn((V _arrowThis927, int _argc920, V S_926, V _a923, V _a924, V _a925, V[] _rest921) => {
IC[] _ic1022 = _ic;
double W_928 = 0;
double Hh_929 = 0;
double PH_930 = 0;
double Y0_931 = 0;
double YT_932 = 0;
double X0_933 = 0;
V D_934 = default;
W_928 = 44D;
Hh_929 = 72D;
PH_930 = 29D;
Y0_931 = 6D;
YT_932 = (Y0_931 + Hh_929);
X0_933 = ((-W_928) / 2D);
D_934 = Lit(ref _sh[17], _ln[17], ((V)(56D)), ((V)(4D)), ((V)("wall")), ((V)(44D)), Fn((V _arrowThis941, int _argc935, V _a937, V _a938, V _a939, V _a940, V[] _rest936) => {
return Arr();
}, 0, "build", true));
SetC(D_934, "fx", Fn((V _arrowThis949, int _argc942, V ctx_948, V _a945, V _a946, V _a947, V[] _rest943) => {
MC[] _mc976 = _mc;
IC[] _ic975 = _ic;
V C_950 = default;
V d_951 = default;
V Yr_952 = default;
V Mo_953 = default;
V td_954 = default;
V f0_955 = default;
V nd_956 = default;
V mk_957 = default;
V p_958 = default;
double gy_959 = 0;
V pg_960 = default;
JsStrBuf g_961 = null;
double cw_962 = 0;
V cx_963 = default;
double rows_964 = 0;
V c1_965 = default;
V c2_966 = default;
V fl_967 = default;
V d1_968 = default;
V d2_969 = default;
double nx_970 = 0;
double ny_971 = 0;
V pen_972 = default;
V s_973 = default;
V pv_974 = default;
C_950 = Call(cam_15, V.Undef, ctx_948);
d_951 = New(GV("Date", ref _ic975[24]));
Yr_952 = InvokeC(d_951, "getFullYear", ref _mc976[58]);
Mo_953 = InvokeC(d_951, "getMonth", ref _mc976[59]);
td_954 = InvokeC(d_951, "getDate", ref _mc976[60]);
f0_955 = InvokeC(New(GV("Date", ref _ic975[25]), Yr_952, Mo_953, ((V)(1D))), "getDay", ref _mc976[61]);
nd_956 = InvokeC(New(GV("Date", ref _ic975[26]), Yr_952, Add(Mo_953, ((V)(1D))), ((V)(0D))), "getDate", ref _mc976[62]);
mk_957 = New(GV("Set", ref _ic975[30]), InvokeC(InvokeC(InvokeC(((V)(ToStrS((GetC(S_926, "ex", ref _ic975[29]) is var _t977 && Truthy(_t977) ? _t977 : ((V)("")))))), "split", ref _mc976[63], ((V)(","))), "filter", ref _mc976[64], GV("Boolean", ref _ic975[28])), "map", ref _mc976[65], GV("Number", ref _ic975[27])));
p_958 = InvokeC(C_950, "u", ref _mc976[66], ((V)("cl")));
gy_959 = (PH_930 + 1D);
pg_960 = ((V)(string.Concat("M0 ", NumStr(gy_959), "H", NumStr(W_928), "V", NumStr((Hh_929 - 6.5)), "L", NumStr((W_928 - 6.5)), " ", NumStr(Hh_929), "H0Z")));
g_961 = new JsStrBuf(JsStrBuf.Begin().S(string.Concat("<rect x=\"0.8\" y=\"", NumStr((gy_959 + 0.5)), "\" width=\"", NumStr((W_928 - 0.3)), "\" height=\"", NumStr((Hh_929 - gy_959)), "\" fill=\"#d6c9ab\"/><rect x=\"0.4\" y=\"", NumStr((gy_959 + 0.25)), "\" width=\"", NumStr((W_928 - 0.1)), "\" height=\"", NumStr((Hh_929 - gy_959)), "\" fill=\"#e8ddc3\"/>")).S(string.Concat("<rect width=\"", NumStr(W_928), "\" height=\"", NumStr(PH_930), "\" fill=\"#f8f1de\"/><g transform=\"translate(2.2 2.2)\">", ToStr(Call(pizzaPhoto_54, V.Undef, p_958, ((V)((W_928 - 4.4))), ((V)((PH_930 - 8.4))))), "</g>")).V(Call(T_39, V.Undef, ((V)((W_928 / 2D))), ((V)((PH_930 - 3.3))), ((V)(3.2)), ((V)("#c8342a")), ((V)("SQUISH PIZZA")), ((V)("letter-spacing=\"0.2\"")))).V(Call(T_39, V.Undef, ((V)((W_928 / 2D))), ((V)((PH_930 - 1D))), ((V)(1.4)), ((V)("#6b5a48")), ((V)("FREE DELIVERY \u00b7 CALL 555-0199")))).S(string.Concat("<circle cx=\"", NumStr((W_928 / 2D)), "\" cy=\"1.8\" r=\"0.95\" fill=\"#4a3a28\" opacity=\"0.7\"/><rect width=\"", NumStr(W_928), "\" height=\"", NumStr(PH_930), "\" fill=\"#e8cf8a\" opacity=\"0.12\"/>")).S(string.Concat("<path d=\"", ToStr(pg_960), "\" fill=\"#fbf6e7\"/><rect x=\"1.4\" y=\"", NumStr((gy_959 + 1.4)), "\" width=\"", NumStr((W_928 - 2.8)), "\" height=\"4.8\" fill=\"#d9483b\"/>")).V(Call(T_39, V.Undef, ((V)((W_928 / 2D))), ((V)((gy_959 + 4.9))), ((V)(2.9)), ((V)("#ffffff")), ((V)(JsStrBuf.Begin().V(GetK(MONTHS_52, Mo_953)).S(" ").V(Yr_952).End())), ((V)("letter-spacing=\"0.25\"")))).End());
cw_962 = ((W_928 - 4D) / 7D);
cx_963 = Fn((V _arrowThis985, int _argc978, V i_984, V _a981, V _a982, V _a983, V[] _rest979) => {
return ((V)((2D + (cw_962 * ToNum(Add(i_984, ((V)(0.5))))))));
}, 1, "", true);
rows_964 = System.Math.Ceiling((ToNum(Add(f0_955, nd_956)) / 7D));
InvokeC(InvokeC(((V)("SMTWTFS")), "split", ref _mc976[67], ((V)(""))), "forEach", ref _mc976[68], Fn((V _arrowThis994, int _argc986, V w_992, V i_993, V _a990, V _a991, V[] _rest987) => {
return ((V)(g_961.V(Call(T_39, V.Undef, Call(cx_963, V.Undef, i_993), ((V)((gy_959 + 9.4))), ((V)(1.9)), ((V)((Truthy(i_993) ? "#6b4426" : "#d9483b"))), w_992)).Str));
}, 2, "", true));
{
double r_995 = 0;
r_995 = 0D;
while (true) {
if (!((r_995 <= rows_964))) break;
g_961.S(string.Concat("<path d=\"M2 ", ToStr(Call(f1_19, V.Undef, ((V)(((gy_959 + 10.5) + (r_995 * 4.5)))))), "H", NumStr(((r_995 == rows_964) ? (W_928 - 7D) : (W_928 - 2D))), "\" stroke=\"#ddcfae\" stroke-width=\"0.18\"/>"));
r_995++;
}
}
{
double i_997 = 0;
i_997 = 0D;
while (true) {
if (!(Lt(((V)(i_997)), nd_956))) break;
V cell_999 = default;
V x_1000 = default;
double y_1001 = 0;
double day_1002 = 0;
cell_999 = Add(f0_955, ((V)(i_997)));
x_1000 = Call(cx_963, V.Undef, ((V)((ToNum(cell_999) % 7D))));
y_1001 = ((gy_959 + 13.9) + (System.Math.Floor((ToNum(cell_999) / 7D)) * 4.5));
day_1002 = (i_997 + 1D);
if (SEqN(td_954, day_1002)) {
g_961.S(string.Concat("<circle cx=\"", ToStr(Call(f1_19, V.Undef, x_1000)), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)((y_1001 - 0.8))))), "\" r=\"2\" fill=\"none\" stroke=\"#d9483b\" stroke-width=\"0.5\">", ToStr(Call(an_16, V.Undef, ((V)("r")), ((V)("2;2.35;2")), ((V)(1.6)))), "</circle>"));
}
g_961.V(Call(T_39, V.Undef, x_1000, ((V)(y_1001)), ((V)(2.3)), ((V)((SEqN(td_954, day_1002) ? "#d9483b" : "#3b2614"))), ((V)(day_1002))));
if (Lt(((V)(day_1002)), td_954)) {
g_961.S(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(x_1000) - 1.5))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((y_1001 - 2.4))))), "L", ToStr(Call(f1_19, V.Undef, Add(x_1000, ((V)(1.5))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((y_1001 + 0.5))))), "M", ToStr(Call(f1_19, V.Undef, Add(x_1000, ((V)(1.4))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((y_1001 - 2.5))))), "L", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(x_1000) - 1.4))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((y_1001 + 0.6))))), "\" stroke=\"#d9483b\" stroke-width=\"0.32\" stroke-linecap=\"round\" opacity=\"0.6\"/>"));
}
if (Truthy(InvokeC(mk_957, "has", ref _mc976[69], ((V)(day_1002))))) {
g_961.S(string.Concat("<circle cx=\"", ToStr(Call(f1_19, V.Undef, Add(x_1000, ((V)(1.9))))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)((y_1001 - 2.6))))), "\" r=\"0.95\" fill=\"#3f9a5a\" stroke=\"#ffffff\" stroke-width=\"0.25\"/>"));
}
i_997++;
}
}
g_961.V(Call(T_39, V.Undef, ((V)(((W_928 / 2D) - 3D))), ((V)((Hh_929 - 1.2))), ((V)(1.6)), ((V)("#8a5a34")), ((V)(JsStrBuf.Begin().S("Today \u00b7 ").V(GetK(DAYS_53, InvokeC(d_951, "getDay", ref _mc976[70]))).S(" ").V(td_954).End()))));
g_961.S(string.Concat("<circle cx=\"", NumStr((W_928 * 0.72)), "\" cy=\"", NumStr((gy_959 + 23D)), "\" r=\"4\" fill=\"none\" stroke=\"#a0703c\" stroke-width=\"0.45\" opacity=\"0.22\" stroke-dasharray=\"16 2 5 1.5\"/>"));
g_961.V(InvokeC(Call(rep_21, V.Undef, ((V)(12D)), Fn((V _arrowThis1010, int _argc1003, V i_1009, V _a1006, V _a1007, V _a1008, V[] _rest1004) => {
double x_1011 = 0;
x_1011 = (3D + (ToNum(i_1009) * 3.45));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_19, V.Undef, ((V)((x_1011 + 0.4))))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)((PH_930 - 1D))))), "\" rx=\"0.45\" ry=\"0.32\" fill=\"#4a3a28\"/><ellipse cx=\"", ToStr(Call(f1_19, V.Undef, ((V)((x_1011 + 0.4))))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)((gy_959 + 1.1))))), "\" rx=\"0.45\" ry=\"0.32\" fill=\"#4a3a28\"/><path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)((x_1011 + 0.4))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((gy_959 + 1.1))))), "C", ToStr(Call(f1_19, V.Undef, ((V)((x_1011 - 1D))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((gy_959 + 0.5))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((x_1011 - 1D))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((PH_930 - 0.4))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((x_1011 + 0.4))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((PH_930 - 1D))))), "\" stroke=\"#6d747c\" stroke-width=\"0.55\" fill=\"none\"/><path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)((x_1011 + 0.1))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((gy_959 + 0.7))))), "C", ToStr(Call(f1_19, V.Undef, ((V)((x_1011 - 0.6))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((gy_959 + 0.3))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((x_1011 - 0.6))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((PH_930 - 0.1))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((x_1011 + 0.1))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((PH_930 - 0.6))))), "\" stroke=\"#e6eaee\" stroke-width=\"0.16\" fill=\"none\"/>")));
return default;
}, 1, "", true)), "join", ref _mc976[71], ((V)(""))));
c1_965 = Arr(((V)((W_928 - 6.5))), ((V)(Hh_929)));
c2_966 = Arr(((V)(W_928)), ((V)((Hh_929 - 6.5))));
fl_967 = Fn((V _arrowThis1021, int _argc1012, V t_1018, V q1_1019, V q2_1020, V _a1017, V[] _rest1013) => {
return ((V)(string.Concat("M", ToStr(Call(P2_22, V.Undef, c1_965)), "L", ToStr(Call(P2_22, V.Undef, c2_966)), "Q", ToStr(Call(P2_22, V.Undef, q1_1019)), " ", ToStr(Call(P2_22, V.Undef, t_1018)), "Q", ToStr(Call(P2_22, V.Undef, q2_1020)), " ", ToStr(Call(P2_22, V.Undef, c1_965)), "Z")));
}, 3, "", true);
d1_968 = Call(fl_967, V.Undef, Arr(((V)((W_928 - 5.6))), ((V)((Hh_929 - 5.6)))), Arr(((V)((W_928 - 2.6))), ((V)((Hh_929 - 5.2)))), Arr(((V)((W_928 - 5.2))), ((V)((Hh_929 - 2.6)))));
d2_969 = Call(fl_967, V.Undef, Arr(((V)((W_928 - 4.4))), ((V)((Hh_929 - 4.6)))), Arr(((V)((W_928 - 2D))), ((V)((Hh_929 - 4.2)))), Arr(((V)((W_928 - 4.2))), ((V)((Hh_929 - 2D)))));
g_961.S(string.Concat("<path d=\"", ToStr(d1_968), "\" fill=\"#000000\" opacity=\"0.25\" transform=\"translate(-0.5 -0.6)\" filter=\"url(#m12b1)\"/><path d=\"", ToStr(d1_968), "\" fill=\"#efe6cf\" stroke=\"#cbbd9c\" stroke-width=\"0.2\"><animate attributeName=\"d\" values=\"", ToStr(d1_968), ";", ToStr(d2_969), ";", ToStr(d1_968), "\" dur=\"3.8s\" repeatCount=\"indefinite\"", ToStr(Call(SPL_18, V.Undef, ((V)(2D)))), "/></path>"));
g_961.S(string.Concat("<path d=\"M0 0H", NumStr(W_928), "V", NumStr((Hh_929 - 6.5)), "L", NumStr((W_928 - 6.5)), " ", NumStr(Hh_929), "H0Z\" fill=\"url(#m12gl)\" opacity=\"0.5\"/>"));
nx_970 = (W_928 / 2D);
ny_971 = (-1.4);
pen_972 = ((V)(string.Concat("<path d=\"M", NumStr(nx_970), " ", NumStr(ny_971), "Q", NumStr((W_928 + 2.4)), " 8 ", NumStr((W_928 + 3.2)), " 24\" stroke=\"#bdb3a0\" stroke-width=\"0.24\" fill=\"none\"/><g transform=\"translate(", NumStr((W_928 + 2.4)), " 24)\"><rect width=\"1.6\" height=\"1.6\" rx=\"0.4\" fill=\"#ef8f9c\"/><rect y=\"1.5\" width=\"1.6\" height=\"1.2\" fill=\"#c9ccd0\"/><path d=\"M0 2.1H1.6\" stroke=\"#8a8f96\" stroke-width=\"0.15\"/><rect y=\"2.7\" width=\"1.6\" height=\"10.6\" fill=\"#f2c230\"/><rect x=\"0.55\" y=\"2.7\" width=\"0.5\" height=\"10.6\" fill=\"#ffdd6a\"/><rect x=\"1.2\" y=\"2.7\" width=\"0.4\" height=\"10.6\" fill=\"#d4a21a\"/><path d=\"M0 13.3H1.6L0.8 15.6Z\" fill=\"#ecc38a\"/><path d=\"M0.5 14.7H1.1L0.8 15.6Z\" fill=\"#3a3a3a\"/></g>")));
s_973 = Call(wsh_27, V.Undef, C_950, ((V)(X0_933)), ((V)(YT_932)), ((V)(W_928)), ((V)(Hh_929)), Lit(ref _sh[18], _ln[18], ((V)(1.2)), ((V)(2.2)), ((V)(0.36))));
s_973 = Add(s_973, Call(WD_26, V.Undef, C_950, ((V)(X0_933)), ((V)(YT_932)), ((V)(0.06)), ((V)(string.Concat("<g opacity=\"0.22\" filter=\"url(#m12b1)\" transform=\"translate(1 1.6)\">", ToStr(InvokeC(InvokeC(pen_972, "replace", ref _mc976[72], NewRegExp(RX5, "fill=\"[^\"]*\"", "g"), ((V)("fill=\"#000000\""))), "replace", ref _mc976[73], NewRegExp(RX4, "stroke=\"#bdb3a0\"", ""), ((V)("stroke=\"#000000\"")))), "</g>")))));
s_973 = Add(s_973, Call(WD_26, V.Undef, C_950, ((V)(X0_933)), ((V)(YT_932)), ((V)(0.7)), ((V)(g_961.Str)), ((V)(W_928)), ((V)(Hh_929))));
pv_974 = ((V)(string.Concat(ToStr(Call(f1_19, V.Undef, ((V)(nx_970)))), " ", ToStr(Call(f1_19, V.Undef, ((V)(ny_971)))))));
s_973 = Add(s_973, Call(WD_26, V.Undef, C_950, ((V)(X0_933)), ((V)(YT_932)), ((V)(1.1)), ((V)(string.Concat("<g>", ToStr(Call(at_17, V.Undef, ((V)("rotate")), ((V)(string.Concat("-3 ", ToStr(pv_974), ";4 ", ToStr(pv_974), ";-3 ", ToStr(pv_974)))), ((V)(4.6)), ((V)(0D)), Call(SPL_18, V.Undef, ((V)(2D))))), ToStr(pen_972), "</g>")))));
Call(ext_24, V.Undef, C_950, Arr(Arr(((V)(((X0_933 + W_928) + 5D))), ((V)((YT_932 - 42D))), ((V)(1.1)))));
s_973 = Add(s_973, Add(Call(cyl3_35, V.Undef, C_950, Arr(((V)(0D)), ((V)((YT_932 + 1.4))), ((V)(0D))), Arr(((V)(0D)), ((V)((YT_932 + 1.4))), ((V)(1.8))), ((V)(0.35)), ((V)("#8a8f96"))), Call(sph_36, V.Undef, C_950, Arr(((V)(0D)), ((V)((YT_932 + 1.4))), ((V)(1.9))), ((V)(0.85)), ((V)("#9aa0a8")))));
return Lit(ref _sh[19], _ln[19], DEF19_43, s_973, InvokeC(C_950, "bb", ref _mc976[74], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1022[31]);
return D_934;
return default;
}, 1, "", true), ref _ic708[32]);
SetC(N_12, "rmir19", Fn((V _arrowThis1030, int _argc1023, V S_1029, V _a1026, V _a1027, V _a1028, V[] _rest1024) => {
IC[] _ic1067 = _ic;
double R0_1031 = 0;
double CY_1032 = 0;
V BR_1033 = default;
V LE_1034 = default;
double PY_1035 = 0;
V D_1036 = default;
R0_1031 = 19D;
CY_1032 = 30D;
BR_1033 = ((V)("#c99a3e"));
LE_1034 = ((V)("#7a4a26"));
PY_1035 = ((CY_1032 + R0_1031) + 13D);
D_1036 = Lit(ref _sh[20], _ln[20], ((V)(46D)), ((V)(6D)), ((V)("wall")), ((V)(52D)), Fn((V _arrowThis1043, int _argc1037, V _a1039, V _a1040, V _a1041, V _a1042, V[] _rest1038) => {
return Arr();
}, 0, "build", true));
SetC(D_1036, "fx", Fn((V _arrowThis1051, int _argc1044, V ctx_1050, V _a1047, V _a1048, V _a1049, V[] _rest1045) => {
MC[] _mc1057 = _mc;
V C_1052 = default;
V id_1053 = default;
double top_1054 = 0;
V strap_1055 = default;
V s_1056 = default;
C_1052 = Call(cam_15, V.Undef, ctx_1050);
id_1053 = InvokeC(C_1052, "u", ref _mc1057[75], ((V)("rm")));
top_1054 = (-((CY_1032 + R0_1031) - 4.5));
strap_1055 = ((V)(string.Concat("M-10.5 ", ToStr(Call(f1_19, V.Undef, ((V)(top_1054)))), "L0 ", NumStr((-PY_1035)), "L10.5 ", ToStr(Call(f1_19, V.Undef, ((V)(top_1054)))))));
s_1056 = Call(WD_26, V.Undef, C_1052, ((V)(0D)), ((V)(0D)), ((V)(0.06)), ((V)(string.Concat("<circle cx=\"1.6\" cy=\"", NumStr(((-CY_1032) + 2.6)), "\" r=\"", NumStr(R0_1031), "\" fill=\"#000000\" opacity=\"0.38\" filter=\"url(#m10b3)\"/><path d=\"", ToStr(strap_1055), "\" transform=\"translate(0.8 1.6)\" stroke=\"#000000\" stroke-width=\"3\" fill=\"none\" opacity=\"0.22\" stroke-linejoin=\"round\" filter=\"url(#m12b1)\"/>"))));
s_1056 = Add(s_1056, Call(WD_26, V.Undef, C_1052, ((V)(0D)), ((V)(0D)), ((V)(1.6)), ((V)(string.Concat("<path d=\"", ToStr(strap_1055), "\" stroke=\"", ToStr(LE_1034), "\" stroke-width=\"3.2\" fill=\"none\" stroke-linejoin=\"round\"/><path d=\"", ToStr(strap_1055), "\" stroke=\"", ToStr(Call(shade_11, V.Undef, LE_1034, ((V)(1.25)))), "\" stroke-width=\"2.2\" fill=\"none\" stroke-linejoin=\"round\"/><path d=\"", ToStr(strap_1055), "\" stroke=\"#f0d2a4\" stroke-width=\"0.22\" stroke-dasharray=\"0.8 0.6\" fill=\"none\" stroke-linejoin=\"round\" opacity=\"0.8\"/><path d=\"M-9 ", ToStr(Call(f1_19, V.Undef, ((V)((top_1054 - 1.4))))), "L-1.4 ", NumStr(((-PY_1035) + 1.6)), "\" stroke=\"#ffffff\" stroke-width=\"0.4\" opacity=\"0.25\"/>")))));
Call(ext_24, V.Undef, C_1052, Arr(Arr(((V)((-12D))), ((V)((PY_1035 + 2D))), ((V)(0D))), Arr(((V)(12D)), ((V)((CY_1032 - R0_1031))), ((V)(0D)))));
s_1056 = Add(s_1056, Add(Call(cyl3_35, V.Undef, C_1052, Arr(((V)(0D)), ((V)(PY_1035)), ((V)(0D))), Arr(((V)(0D)), ((V)(PY_1035)), ((V)(3.2))), ((V)(1.2)), BR_1033), Call(sph_36, V.Undef, C_1052, Arr(((V)(0D)), ((V)(PY_1035)), ((V)(3.6))), ((V)(1.9)), BR_1033)));
s_1056 = Add(s_1056, Call(cyl3_35, V.Undef, C_1052, Arr(((V)(0D)), ((V)(CY_1032)), ((V)(0.5))), Arr(((V)(0D)), ((V)(CY_1032)), ((V)(3.6))), ((V)(R0_1031)), BR_1033, Lit(ref _sh[21], _ln[21], ((V)("gloss")), ((V)(44D)), BR_1033, Fn((V _arrowThis1065, int _argc1058, V cr_1064, V _a1061, V _a1062, V _a1063, V[] _rest1059) => {
double rg_1066 = 0;
rg_1066 = (ToNum(cr_1064) * 0.84);
return ((V)(JsStrBuf.Begin().S(string.Concat("<defs><radialGradient id=\"", ToStr(id_1053), "r\" cx=\"35%\" cy=\"28%\" r=\"80%\"><stop offset=\"0\" stop-color=\"#fff2c4\"/><stop offset=\"0.45\" stop-color=\"#dcaa4c\"/><stop offset=\"1\" stop-color=\"#8a6420\"/></radialGradient><linearGradient id=\"", ToStr(id_1053), "g\" x1=\"0\" y1=\"0\" x2=\"0.35\" y2=\"1\"><stop offset=\"0\" stop-color=\"#eef3f4\"/><stop offset=\"0.5\" stop-color=\"#c3cfd4\"/><stop offset=\"1\" stop-color=\"#93a3aa\"/></linearGradient><linearGradient id=\"", ToStr(id_1053), "s\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient><clipPath id=\"", ToStr(id_1053), "c\"><circle r=\"", ToStr(Call(f1_19, V.Undef, ((V)(rg_1066)))), "\"/></clipPath></defs>")).S(string.Concat("<circle r=\"", ToStr(Call(f1_19, V.Undef, cr_1064)), "\" fill=\"url(#", ToStr(id_1053), "r)\"/><circle r=\"", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(cr_1064) * 0.955))))), "\" fill=\"none\" stroke=\"#fff3c8\" stroke-width=\"", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(cr_1064) * 0.02))))), "\" opacity=\"0.75\"/><circle r=\"", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(cr_1064) * 0.885))))), "\" fill=\"none\" stroke=\"#7a5418\" stroke-width=\"", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(cr_1064) * 0.035))))), "\"/>")).S(string.Concat("<g clip-path=\"url(#", ToStr(id_1053), "c)\"><circle r=\"", ToStr(Call(f1_19, V.Undef, ((V)(rg_1066)))), "\" fill=\"url(#", ToStr(id_1053), "g)\"/><rect x=\"", ToStr(Call(f1_19, V.Undef, ((V)((-rg_1066))))), "\" y=\"", ToStr(Call(f1_19, V.Undef, ((V)((-rg_1066))))), "\" width=\"", ToStr(Call(f1_19, V.Undef, ((V)((2D * rg_1066))))), "\" height=\"", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 1.15))))), "\" fill=\"#e9dcc0\" opacity=\"0.4\"/><rect x=\"", ToStr(Call(f1_19, V.Undef, ((V)((-rg_1066))))), "\" y=\"", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 0.18))))), "\" width=\"", ToStr(Call(f1_19, V.Undef, ((V)((2D * rg_1066))))), "\" height=\"", ToStr(Call(f1_19, V.Undef, ((V)(rg_1066)))), "\" fill=\"#b98a58\" opacity=\"0.4\"/>")).S(string.Concat("<rect x=\"", ToStr(Call(f1_19, V.Undef, ((V)(((-rg_1066) * 0.72))))), "\" y=\"", ToStr(Call(f1_19, V.Undef, ((V)(((-rg_1066) * 0.82))))), "\" width=\"", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 0.5))))), "\" height=\"", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 0.72))))), "\" fill=\"#ffffff\" opacity=\"0.6\"/><path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)(((-rg_1066) * 0.47))))), " ", ToStr(Call(f1_19, V.Undef, ((V)(((-rg_1066) * 0.82))))), "V", ToStr(Call(f1_19, V.Undef, ((V)(((-rg_1066) * 0.1))))), "M", ToStr(Call(f1_19, V.Undef, ((V)(((-rg_1066) * 0.72))))), " ", ToStr(Call(f1_19, V.Undef, ((V)(((-rg_1066) * 0.46))))), "H", ToStr(Call(f1_19, V.Undef, ((V)(((-rg_1066) * 0.22))))), "\" stroke=\"#d9cdb4\" stroke-width=\"", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 0.04))))), "\"/>")).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 0.4))))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 0.35))))), "\" rx=\"", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 0.32))))), "\" ry=\"", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 0.2))))), "\" fill=\"#7f9a6e\" opacity=\"0.4\"/><g transform=\"rotate(28)\"><rect x=\"", ToStr(Call(f1_19, V.Undef, ((V)(((-rg_1066) * 2D))))), "\" y=\"", ToStr(Call(f1_19, V.Undef, ((V)(((-rg_1066) * 1.4))))), "\" width=\"", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 0.4))))), "\" height=\"", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 2.8))))), "\" fill=\"url(#", ToStr(id_1053), "s)\">", ToStr(Call(at_17, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;0 0;", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 3.6))))), " 0"))), ((V)(7.5)), ((V)(0D)), ((V)(" keyTimes=\"0;0.5;1\"")))), "</rect></g>")).S(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)(((-rg_1066) * 0.75))))), " ", ToStr(Call(f1_19, V.Undef, ((V)(((-rg_1066) * 0.2))))), "A", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 0.78))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 0.78))))), " 0 0 1 ", ToStr(Call(f1_19, V.Undef, ((V)(((-rg_1066) * 0.2))))), " ", ToStr(Call(f1_19, V.Undef, ((V)(((-rg_1066) * 0.75))))), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 0.05))))), "\" fill=\"none\" opacity=\"0.55\" stroke-linecap=\"round\"/></g>")).S(string.Concat("<circle r=\"", ToStr(Call(f1_19, V.Undef, ((V)(rg_1066)))), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 0.04))))), "\" opacity=\"0.6\"/><circle r=\"", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 0.97))))), "\" fill=\"none\" stroke=\"#5a6a70\" stroke-width=\"", ToStr(Call(f1_19, V.Undef, ((V)((rg_1066 * 0.015))))), "\" opacity=\"0.5\"/>")).End()));
return default;
}, 1, "cap", true))));
return Lit(ref _sh[22], _ln[22], DEF19_43, s_1056, InvokeC(C_1052, "bb", ref _mc1057[76], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1067[33]);
return D_1036;
return default;
}, 1, "", true), ref _ic708[34]);
triArt_55 = Fn((V _arrowThis1074, int _argc1068, V _a1070, V _a1071, V _a1072, V _a1073, V[] _rest1069) => {
MC[] _mc1104 = _mc;
V R_1075 = default;
V imp_1076 = default;
JsStrBuf s_1077 = null;
R_1075 = Call(rng_23, V.Undef, ((V)("tri19")));
imp_1076 = Fn((V _arrowThis1089, int _argc1078, V x_1084, V y_1085, V l_1086, V a_1087, V[] _rest1079) => {
double dx_1090 = 0;
double dy_1091 = 0;
V d_1092 = default;
V col_1088 = default;
col_1088 = (_argc1078 > 4 ? _rest1079[0] : V.Undef);
dx_1090 = (ToNum(l_1086) * FdLibm.Cos(ToNum(a_1087)));
dy_1091 = (ToNum(l_1086) * FdLibm.Sin(ToNum(a_1087)));
d_1092 = ((V)(string.Concat("M", ToStr(Call(f1_19, V.Undef, x_1084)), " ", ToStr(Call(f1_19, V.Undef, y_1085)), "q", ToStr(Call(f1_19, V.Undef, ((V)(((dx_1090 / 2D) - (dy_1091 * 0.2)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)(((dy_1091 / 2D) + (dx_1090 * 0.2)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)(dx_1090)))), " ", ToStr(Call(f1_19, V.Undef, ((V)(dy_1091)))))));
return ((V)(string.Concat("<path d=\"", ToStr(d_1092), "\" stroke=\"#000000\" stroke-opacity=\"0.2\" stroke-width=\"1.5\" fill=\"none\" stroke-linecap=\"round\" transform=\"translate(0.3 0.35)\"/><path d=\"", ToStr(d_1092), "\" stroke=\"", ToStr(col_1088), "\" stroke-width=\"1.35\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"", ToStr(d_1092), "\" stroke=\"#ffffff\" stroke-opacity=\"0.4\" stroke-width=\"0.4\" fill=\"none\" stroke-linecap=\"round\" transform=\"translate(-0.25 -0.3)\"/>")));
return default;
}, 5, "", true);
s_1077 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect width=\"100\" height=\"44\" fill=\"#efe5d1\"/>").V(InvokeC(Call(rep_21, V.Undef, ((V)(46D)), Fn((V _arrowThis1099, int _argc1093, V _a1095, V _a1096, V _a1097, V _a1098, V[] _rest1094) => {
double x_1100 = 0;
double y_1101 = 0;
double l_1102 = 0;
double a_1103 = 0;
x_1100 = (ToNum(Call(R_1075, V.Undef)) * 100D);
y_1101 = (ToNum(Call(R_1075, V.Undef)) * 44D);
l_1102 = (3D + (ToNum(Call(R_1075, V.Undef)) * 6D));
a_1103 = ((ToNum(Call(R_1075, V.Undef)) - 0.5) * 0.6);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)(x_1100)))), " ", ToStr(Call(f1_19, V.Undef, ((V)(y_1101)))), "l", ToStr(Call(f1_19, V.Undef, ((V)((l_1102 * FdLibm.Cos(a_1103)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((l_1102 * FdLibm.Sin(a_1103)))))), "\" stroke=\"", (LtN(Call(R_1075, V.Undef), 0.5) ? "#f8f0e1" : "#dfd2b8"), "\" stroke-width=\"", ToStr(Call(f1_19, V.Undef, ((V)((0.6 + (ToNum(Call(R_1075, V.Undef)) * 0.9)))))), "\" stroke-linecap=\"round\" opacity=\"0.75\"/>")));
return default;
}, 0, "", true)), "join", ref _mc1104[77], ((V)("")))).End());
s_1077.S("<rect x=\"64\" y=\"21\" width=\"32\" height=\"23\" fill=\"#d6a03c\"/><path d=\"M5 44A25 25 0 0 1 55 44Z\" fill=\"#c25f3b\"/><path d=\"M14 44A16 16 0 0 1 46 44\" fill=\"none\" stroke=\"#e48f69\" stroke-width=\"3\"/><circle cx=\"58\" cy=\"15\" r=\"10\" fill=\"#8ca584\"/><circle cx=\"84\" cy=\"11\" r=\"4.4\" fill=\"#e7b39e\"/><path d=\"M76 34H100\" stroke=\"#efe5d1\" stroke-width=\"1.2\"/>");
{
double i_1105 = 0;
i_1105 = 0D;
while (true) {
if (!((i_1105 < 14D))) break;
double th_1107 = 0;
double rr_1108 = 0;
th_1107 = (PI_14 + (ToNum(Call(R_1075, V.Undef)) * PI_14));
rr_1108 = (5D + (ToNum(Call(R_1075, V.Undef)) * 18D));
s_1077.V(Call(imp_1076, V.Undef, ((V)((30D + (rr_1108 * FdLibm.Cos(th_1107))))), ((V)((44D + (rr_1108 * FdLibm.Sin(th_1107))))), ((V)((2.4 + (ToNum(Call(R_1075, V.Undef)) * 3D)))), ((V)((th_1107 + (PI_14 / 2D)))), Call(shade_11, V.Undef, ((V)("#c25f3b")), ((V)((0.88 + (ToNum(Call(R_1075, V.Undef)) * 0.3)))))));
i_1105++;
}
}
{
double i_1109 = 0;
i_1109 = 0D;
while (true) {
if (!((i_1109 < 8D))) break;
double th_1111 = 0;
double rr_1112 = 0;
th_1111 = ((ToNum(Call(R_1075, V.Undef)) * 2D) * PI_14);
rr_1112 = (ToNum(Call(R_1075, V.Undef)) * 8D);
s_1077.V(Call(imp_1076, V.Undef, ((V)((58D + (rr_1112 * FdLibm.Cos(th_1111))))), ((V)((15D + (rr_1112 * FdLibm.Sin(th_1111))))), ((V)((2D + (ToNum(Call(R_1075, V.Undef)) * 2.4)))), ((V)((th_1111 + (PI_14 / 2D)))), Call(shade_11, V.Undef, ((V)("#8ca584")), ((V)((0.88 + (ToNum(Call(R_1075, V.Undef)) * 0.3)))))));
i_1109++;
}
}
{
double i_1113 = 0;
i_1113 = 0D;
while (true) {
if (!((i_1113 < 9D))) break;
s_1077.V(Call(imp_1076, V.Undef, ((V)((66D + (ToNum(Call(R_1075, V.Undef)) * 26D)))), ((V)((23D + (ToNum(Call(R_1075, V.Undef)) * 18D)))), ((V)((3D + (ToNum(Call(R_1075, V.Undef)) * 3D)))), ((V)(((ToNum(Call(R_1075, V.Undef)) - 0.5) * 0.5))), Call(shade_11, V.Undef, ((V)("#d6a03c")), ((V)((0.86 + (ToNum(Call(R_1075, V.Undef)) * 0.3)))))));
i_1113++;
}
}
s_1077.S("<path d=\"M3 11C30 2 50 31 97 15\" fill=\"none\" stroke=\"#2c3b5a\" stroke-width=\"1.15\" stroke-linecap=\"round\"/><path d=\"M3 11C30 2 50 31 97 15\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.3\" stroke-opacity=\"0.35\" transform=\"translate(-0.2 -0.3)\"/>");
s_1077.V(Add(InvokeC(Call(rep_21, V.Undef, ((V)(9D)), Fn((V _arrowThis1121, int _argc1115, V _a1117, V _a1118, V _a1119, V _a1120, V[] _rest1116) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(Call(R_1075, V.Undef)) * 100D))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(Call(R_1075, V.Undef)) * 44D))))), "l0.9 -0.4l0.5 0.8l-0.8 0.5Z\" fill=\"#e8c35a\"/>")));
}, 0, "", true)), "join", ref _mc1104[78], ((V)(""))), InvokeC(Call(rep_21, V.Undef, ((V)(12D)), Fn((V _arrowThis1128, int _argc1122, V _a1124, V _a1125, V _a1126, V _a1127, V[] _rest1123) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(Call(R_1075, V.Undef)) * 100D))))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(Call(R_1075, V.Undef)) * 44D))))), "\" r=\"", ToStr(Call(f1_19, V.Undef, ((V)((0.25 + (ToNum(Call(R_1075, V.Undef)) * 0.35)))))), "\" fill=\"#2c3b5a\" opacity=\"0.8\"/>")));
}, 0, "", true)), "join", ref _mc1104[79], ((V)("")))));
return ((V)(string.Concat(s_1077.Str, "<rect width=\"100\" height=\"44\" fill=\"url(#tw19)\"/>")));
return default;
}, 0, "", true);
SetC(N_12, "trip19", Fn((V _arrowThis1136, int _argc1129, V S_1135, V _a1132, V _a1133, V _a1134, V[] _rest1130) => {
IC[] _ic1181 = _ic;
V FS_1137 = default;
double CW_1138 = 0;
double Hh_1139 = 0;
double Y0_1140 = 0;
double DP_1141 = 0;
V D_1142 = default;
FS_1137 = Arr(((V)((-35D))), ((V)(0D)), ((V)(35D)));
CW_1138 = 30D;
Hh_1139 = 44D;
Y0_1140 = 6D;
DP_1141 = 3.2;
D_1142 = Lit(ref _sh[23], _ln[23], ((V)(108D)), ((V)(6D)), ((V)("wall")), ((V)(46D)), Fn((V _arrowThis1149, int _argc1143, V _a1145, V _a1146, V _a1147, V _a1148, V[] _rest1144) => {
return Arr();
}, 0, "build", true));
SetC(D_1142, "fx", Fn((V _arrowThis1157, int _argc1150, V ctx_1156, V _a1153, V _a1154, V _a1155, V[] _rest1151) => {
MC[] _mc1163 = _mc;
V C_1158 = default;
V aid_1159 = default;
V art_1160 = default;
JsStrBuf s_1161 = null;
JsStrBuf defs_1162 = null;
C_1158 = Call(cam_15, V.Undef, ctx_1156);
aid_1159 = InvokeC(C_1158, "u", ref _mc1163[80], ((V)("ta")));
art_1160 = ((V)(string.Concat("<use href=\"#", ToStr(aid_1159), "\"/>")));
s_1161 = new JsStrBuf("");
defs_1162 = new JsStrBuf(string.Concat("<g id=\"", ToStr(aid_1159), "\">", ToStr(Call(triArt_55, V.Undef)), "</g>"));
InvokeC(FS_1137, "forEach", ref _mc1163[82], Fn((V _arrowThis1172, int _argc1164, V x_1170, V i_1171, V _a1168, V _a1169, V[] _rest1165) => {
MC[] _mc1180 = _mc;
double ox_1173 = 0;
V p_1174 = default;
V sideCol_1175 = default;
V face_1176 = default;
V sideR_1177 = default;
V sideL_1178 = default;
V topF_1179 = default;
ox_1173 = (ToNum(i_1171) * 35D);
p_1174 = InvokeC(C_1158, "u", ref _mc1180[81], ((V)("tc")));
sideCol_1175 = ((V)("#000000"));
defs_1162.S(string.Concat("<clipPath id=\"", ToStr(p_1174), "\"><rect width=\"", NumStr(CW_1138), "\" height=\"", NumStr(Hh_1139), "\"/></clipPath><clipPath id=\"", ToStr(p_1174), "s\"><rect width=\"", NumStr(DP_1141), "\" height=\"", NumStr(Hh_1139), "\"/></clipPath><clipPath id=\"", ToStr(p_1174), "t\"><rect width=\"", NumStr(CW_1138), "\" height=\"", NumStr(DP_1141), "\"/></clipPath>"));
face_1176 = ((V)(string.Concat("<g clip-path=\"url(#", ToStr(p_1174), ")\"><g transform=\"translate(", NumStr((-ox_1173)), " 0)\">", ToStr(art_1160), "</g></g><rect width=\"", NumStr(CW_1138), "\" height=\"", NumStr(Hh_1139), "\" fill=\"url(#m12gl)\" opacity=\"0.35\"/>")));
sideR_1177 = ((V)(string.Concat("<g clip-path=\"url(#", ToStr(p_1174), "s)\"><g transform=\"matrix(", NumStr((-DP_1141)), " 0 0 1 ", ToStr(Call(f1_19, V.Undef, ((V)(((ox_1173 + CW_1138) * DP_1141))))), " 0)\">", ToStr(art_1160), "</g></g><rect width=\"", NumStr(DP_1141), "\" height=\"", NumStr(Hh_1139), "\" fill=\"", ToStr(sideCol_1175), "\" opacity=\"0.16\"/>")));
sideL_1178 = ((V)(string.Concat("<g clip-path=\"url(#", ToStr(p_1174), "s)\"><g transform=\"matrix(", NumStr((-DP_1141)), " 0 0 1 ", ToStr(Call(f1_19, V.Undef, ((V)(((ox_1173 + 1D) * DP_1141))))), " 0)\">", ToStr(art_1160), "</g></g><rect width=\"", NumStr(DP_1141), "\" height=\"", NumStr(Hh_1139), "\" fill=\"", ToStr(sideCol_1175), "\" opacity=\"0.28\"/>")));
topF_1179 = ((V)(string.Concat("<g clip-path=\"url(#", ToStr(p_1174), "t)\"><g transform=\"matrix(1 0 0 ", NumStr((-DP_1141)), " ", NumStr((-ox_1173)), " ", NumStr(DP_1141), ")\">", ToStr(art_1160), "</g></g><rect width=\"", NumStr(CW_1138), "\" height=\"", NumStr(DP_1141), "\" fill=\"#ffffff\" opacity=\"0.12\"/>")));
s_1161.V(Call(wsh_27, V.Undef, C_1158, ((V)((ToNum(x_1170) - (CW_1138 / 2D)))), ((V)((Y0_1140 + Hh_1139))), ((V)(CW_1138)), ((V)(Hh_1139)), Lit(ref _sh[24], _ln[24], ((V)(1.8)), ((V)(2.8)), ((V)(0.42)))));
s_1161.V(Call(box3_34, V.Undef, C_1158, Lit(ref _sh[26], _ln[26], Arr(x_1170, ((V)(Y0_1140)), ((V)((DP_1141 / 2D)))), ((V)(CW_1138)), ((V)(Hh_1139)), ((V)(DP_1141)), ((V)(0.2)), ((V)("#e7dcc6")), Lit(ref _sh[25], _ln[25], face_1176, sideR_1177, sideL_1178, topF_1179))));
return default;
}, 2, "", true));
return Lit(ref _sh[27], _ln[27], ((V)(JsStrBuf.Begin().V(DEF19_43).S(string.Concat("<defs>", defs_1162.Str, "</defs>")).End())), ((V)(s_1161.Str)), InvokeC(C_1158, "bb", ref _mc1163[83], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1181[35]);
return D_1142;
return default;
}, 1, "", true), ref _ic708[36]);
archPts_56 = Fn((V _arrowThis1193, int _argc1182, V x0_1188, V y0_1189, V w_1190, V h_1191, V[] _rest1183) => {
double r_1194 = 0;
double L_1195 = 0;
double A_1196 = 0;
double tot_1197 = 0;
V n_1192 = default;
n_1192 = (_argc1182 > 4 ? _rest1183[0] : V.Undef);
r_1194 = (ToNum(w_1190) / 2D);
L_1195 = (ToNum(h_1191) - r_1194);
A_1196 = (PI_14 * r_1194);
tot_1197 = ((2D * L_1195) + A_1196);
return Call(rep_21, V.Undef, Add(n_1192, ((V)(1D))), FnTup((V _arrowThis1205, int _argc1198, V i_1204, V _a1201, V _a1202, V _a1203, V[] _rest1199) => {
double s_1206 = 0;
s_1206 = ((tot_1197 * ToNum(i_1204)) / ToNum(n_1192));
if ((s_1206 <= L_1195)) {
return new Tup(x0_1188, ((V)((ToNum(Add(y0_1189, h_1191)) - s_1206))));
}
if ((s_1206 <= (L_1195 + A_1196))) {
double a_1207 = 0;
a_1207 = (PI_14 - ((s_1206 - L_1195) / r_1194));
return new Tup(Add(Add(x0_1188, ((V)(r_1194))), ((V)((r_1194 * FdLibm.Cos(a_1207))))), ((V)((ToNum(Add(y0_1189, ((V)(r_1194)))) - (r_1194 * FdLibm.Sin(a_1207))))));
}
return new Tup(Add(x0_1188, w_1190), Add(Add(y0_1189, ((V)(r_1194))), ((V)(((s_1206 - L_1195) - A_1196)))));
return default;
}, 1, "", true));
return default;
}, 5, "", true);
archD_57 = Fn((V _arrowThis1218, int _argc1208, V x0_1214, V y0_1215, V w_1216, V h_1217, V[] _rest1209) => {
return ((V)(string.Concat("M", ToStr(Call(f1_19, V.Undef, x0_1214)), " ", ToStr(Call(f1_19, V.Undef, Add(y0_1215, h_1217))), "V", ToStr(Call(f1_19, V.Undef, Add(y0_1215, ((V)((ToNum(w_1216) / 2D)))))), "A", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(w_1216) / 2D))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(w_1216) / 2D))))), " 0 0 1 ", ToStr(Call(f1_19, V.Undef, Add(x0_1214, w_1216))), " ", ToStr(Call(f1_19, V.Undef, Add(y0_1215, ((V)((ToNum(w_1216) / 2D)))))), "V", ToStr(Call(f1_19, V.Undef, Add(y0_1215, h_1217))), "Z")));
}, 4, "", true);
SetC(N_12, "venet19", Fn((V _arrowThis1226, int _argc1219, V S_1225, V _a1222, V _a1223, V _a1224, V[] _rest1220) => {
IC[] _ic1321 = _ic;
double W_1227 = 0;
double Hh_1228 = 0;
double Y0_1229 = 0;
double BW_1230 = 0;
double X0_1231 = 0;
double YT_1232 = 0;
V D_1233 = default;
W_1227 = 52D;
Hh_1228 = 74D;
Y0_1229 = 6D;
BW_1230 = 7.5;
X0_1231 = ((-W_1227) / 2D);
YT_1232 = (Y0_1229 + Hh_1228);
D_1233 = Lit(ref _sh[28], _ln[28], ((V)(58D)), ((V)(8D)), ((V)("wall")), ((V)(46D)), Fn((V _arrowThis1240, int _argc1234, V _a1236, V _a1237, V _a1238, V _a1239, V[] _rest1235) => {
return Arr();
}, 0, "build", true));
SetC(D_1233, "fx", Fn((V _arrowThis1248, int _argc1241, V ctx_1247, V _a1244, V _a1245, V _a1246, V[] _rest1242) => {
MC[] _mc1265 = _mc;
V C_1249 = default;
V id_1250 = default;
V oD_1251 = default;
V iD_1252 = default;
double n_1253 = 0;
V Po_1254 = default;
V Pi_1255 = default;
V s_1256 = default;
JsStrBuf seg_1257 = null;
V crest_1258 = default;
double fs_1259 = 0;
double tw_1260 = 0;
double ty_1261 = 0;
V txt_1262 = default;
V heart_1263 = default;
V FLK_1264 = default;
C_1249 = Call(cam_15, V.Undef, ctx_1247);
id_1250 = InvokeC(C_1249, "u", ref _mc1265[84], ((V)("vn")));
oD_1251 = Call(archD_57, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(W_1227)), ((V)(Hh_1228)));
iD_1252 = Call(archD_57, V.Undef, ((V)(BW_1230)), ((V)(BW_1230)), ((V)((W_1227 - (2D * BW_1230)))), ((V)((Hh_1228 - (2D * BW_1230)))));
n_1253 = 22D;
Po_1254 = Call(archPts_56, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(W_1227)), ((V)(Hh_1228)), ((V)(n_1253)));
Pi_1255 = Call(archPts_56, V.Undef, ((V)(BW_1230)), ((V)(BW_1230)), ((V)((W_1227 - (2D * BW_1230)))), ((V)((Hh_1228 - (2D * BW_1230)))), ((V)(n_1253)));
s_1256 = Call(WD_26, V.Undef, C_1249, ((V)((X0_1231 - 12D))), ((V)((YT_1232 + 12D))), ((V)(0.05)), ((V)(string.Concat("<rect width=\"", NumStr((W_1227 + 24D)), "\" height=\"", NumStr((Hh_1228 + 24D)), "\" rx=\"26\" fill=\"#ff4fa0\" opacity=\"0.32\" filter=\"url(#m11b8)\">", ToStr(Call(an_16, V.Undef, ((V)("opacity")), ((V)("0.24;0.38;0.26;0.36;0.24")), ((V)(3.4)))), "</rect>"))));
s_1256 = Add(s_1256, Call(WD_26, V.Undef, C_1249, ((V)(X0_1231)), ((V)(YT_1232)), ((V)(0.06)), ((V)(string.Concat("<path d=\"", ToStr(oD_1251), "\" fill=\"#000000\" opacity=\"0.4\" transform=\"translate(1.4 2.2)\" filter=\"url(#m12b1)\"/>")))));
InvokeC(Arr(((V)(0.3)), ((V)(0.7))), "forEach", ref _mc1265[85], Fn((V _arrowThis1274, int _argc1266, V z_1272, V i_1273, V _a1270, V _a1271, V[] _rest1267) => {
return (s_1256 = Add(s_1256, Call(WD_26, V.Undef, C_1249, ((V)(X0_1231)), ((V)(YT_1232)), z_1272, ((V)(string.Concat("<path d=\"", ToStr(oD_1251), "\" fill=\"", (Truthy(i_1273) ? "#5f666c" : "#3c4146"), "\"/>"))))));
}, 2, "", true));
seg_1257 = JsStrBuf.Local(string.Concat(string.Concat("<defs><linearGradient id=\"", ToStr(id_1250), "a\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f4f8fa\"/><stop offset=\"0.5\" stop-color=\"#b9c6cc\"/><stop offset=\"1\" stop-color=\"#e3eaee\"/></linearGradient><linearGradient id=\"", ToStr(id_1250), "b\" x1=\"1\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#d8e2e6\"/><stop offset=\"0.5\" stop-color=\"#93a4ac\"/><stop offset=\"1\" stop-color=\"#c6d2d7\"/></linearGradient>"), string.Concat("<linearGradient id=\"", ToStr(id_1250), "m\" x1=\"0\" y1=\"0\" x2=\"0.4\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e6edf0\"/><stop offset=\"0.55\" stop-color=\"#b6c4cb\"/><stop offset=\"1\" stop-color=\"#8f9fa7\"/></linearGradient><radialGradient id=\"", ToStr(id_1250), "p\" cx=\"50%\" cy=\"55%\" r=\"60%\"><stop offset=\"0\" stop-color=\"#ff7fbf\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#ff7fbf\" stop-opacity=\"0\"/></radialGradient>"), string.Concat("<linearGradient id=\"", ToStr(id_1250), "s\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient><clipPath id=\"", ToStr(id_1250), "c\"><path d=\"", ToStr(iD_1252), "\"/></clipPath></defs>")));
{
double i_1275 = 0;
i_1275 = 0D;
while (true) {
if (!((i_1275 < n_1253))) break;
V a_1277 = default;
V b_1278 = default;
V c_1279 = default;
V e_1280 = default;
V m_1281 = default;
a_1277 = GetIdx(Po_1254, i_1275);
b_1278 = GetIdx(Po_1254, (i_1275 + 1D));
c_1279 = GetIdx(Pi_1255, (i_1275 + 1D));
e_1280 = GetIdx(Pi_1255, i_1275);
m_1281 = Arr(((V)((ToNum(Add(Add(Add(GetI(a_1277, 0), GetI(b_1278, 0)), GetI(c_1279, 0)), GetI(e_1280, 0))) / 4D))), ((V)((ToNum(Add(Add(Add(GetI(a_1277, 1), GetI(b_1278, 1)), GetI(c_1279, 1)), GetI(e_1280, 1))) / 4D))));
seg_1257.S(string.Concat("<path d=\"M", ToStr(Call(P2_22, V.Undef, a_1277)), "L", ToStr(Call(P2_22, V.Undef, b_1278)), "L", ToStr(Call(P2_22, V.Undef, c_1279)), "L", ToStr(Call(P2_22, V.Undef, e_1280)), "Z\" fill=\"url(#", ToStr(id_1250), (NumTruthy((i_1275 % 2D)) ? "a" : "b"), ")\" stroke=\"#6f7c84\" stroke-width=\"0.22\"/><path d=\"M", ToStr(Call(P2_22, V.Undef, a_1277)), "L", ToStr(Call(P2_22, V.Undef, b_1278)), "\" stroke=\"#ffffff\" stroke-width=\"0.35\" opacity=\"0.8\"/>")).S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_22, V.Undef, m_1281)), ")\" stroke=\"#ffffff\" stroke-width=\"0.22\" fill=\"none\" opacity=\"0.75\"><path d=\"M0 -1.6Q1 0 0 1.6Q-1 0 0 -1.6ZM-1.6 0Q0 1 1.6 0Q0 -1 -1.6 0Z\"/><circle r=\"0.35\"/></g>"));
i_1275++;
}
}
seg_1257.S(string.Concat("<g clip-path=\"url(#", ToStr(id_1250), "c)\"><path d=\"", ToStr(iD_1252), "\" fill=\"url(#", ToStr(id_1250), "m)\"/><rect x=\"", NumStr(BW_1230), "\" y=\"", NumStr((Hh_1228 * 0.55)), "\" width=\"", NumStr((W_1227 - (2D * BW_1230))), "\" height=\"", NumStr((Hh_1228 * 0.45)), "\" fill=\"#c9a77a\" opacity=\"0.28\"/><rect width=\"", NumStr(W_1227), "\" height=\"", NumStr(Hh_1228), "\" fill=\"url(#", ToStr(id_1250), "p)\"/>")).S(string.Concat("<g transform=\"rotate(24)\"><rect x=\"-40\" y=\"-20\" width=\"9\" height=\"", NumStr((Hh_1228 + 40D)), "\" fill=\"url(#", ToStr(id_1250), "s)\">", ToStr(Call(at_17, V.Undef, ((V)("translate")), ((V)("0 0;0 0;80 0")), ((V)(8D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.55;1\"")))), "</rect></g></g>")).S(string.Concat("<path d=\"", ToStr(iD_1252), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.6\" opacity=\"0.7\"/><path d=\"", ToStr(Call(archD_57, V.Undef, ((V)((BW_1230 + 1.6))), ((V)((BW_1230 + 1.6))), ((V)(((W_1227 - (2D * BW_1230)) - 3.2))), ((V)(((Hh_1228 - (2D * BW_1230)) - 3.2))))), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.25\" stroke-dasharray=\"0.5 0.8\" opacity=\"0.7\"/>")).S(string.Concat("<path d=\"", ToStr(oD_1251), "\" fill=\"none\" stroke=\"#56636a\" stroke-width=\"0.4\"/>"));
s_1256 = Add(s_1256, Call(WD_26, V.Undef, C_1249, ((V)(X0_1231)), ((V)(YT_1232)), ((V)(1.1)), ((V)(seg_1257.Str)), ((V)(W_1227)), ((V)(Hh_1228))));
crest_1258 = ((V)(string.Concat("M", NumStr(((W_1227 / 2D) - 9D)), " 3Q", NumStr(((W_1227 / 2D) - 8D)), " -3 ", NumStr(((W_1227 / 2D) - 4D)), " -2Q", NumStr(((W_1227 / 2D) - 3D)), " -7 ", NumStr((W_1227 / 2D)), " -7.6Q", NumStr(((W_1227 / 2D) + 3D)), " -7 ", NumStr(((W_1227 / 2D) + 4D)), " -2Q", NumStr(((W_1227 / 2D) + 8D)), " -3 ", NumStr(((W_1227 / 2D) + 9D)), " 3Z")));
s_1256 = Add(s_1256, Call(WD_26, V.Undef, C_1249, ((V)(X0_1231)), ((V)(YT_1232)), ((V)(1.3)), ((V)(string.Concat("<path d=\"", ToStr(crest_1258), "\" fill=\"url(#", ToStr(id_1250), "a)\" stroke=\"#6f7c84\" stroke-width=\"0.25\"/><path d=\"M", NumStr(((W_1227 / 2D) - 4D)), " -2Q", NumStr((W_1227 / 2D)), " 0 ", NumStr(((W_1227 / 2D) + 4D)), " -2M", NumStr((W_1227 / 2D)), " -6.4V-1\" stroke=\"#ffffff\" stroke-width=\"0.3\" fill=\"none\" opacity=\"0.8\"/>")))));
Call(ext_24, V.Undef, C_1249, Arr(Arr(((V)(0D)), ((V)((YT_1232 + 8D))), ((V)(1.3)))));
InvokeC(InvokeC(Po_1254, "filter", ref _mc1265[86], Fn((V _arrowThis1298, int _argc1290, V q_1296, V i_1297, V _a1294, V _a1295, V[] _rest1291) => {
return (((ToNum(i_1297) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true)), "forEach", ref _mc1265[87], Fn((V _arrowThis1289, int _argc1282, V q_1288, V _a1285, V _a1286, V _a1287, V[] _rest1283) => {
return (s_1256 = Add(s_1256, Call(sph_36, V.Undef, C_1249, Arr(Add(((V)(X0_1231)), GetI(q_1288, 0)), ((V)((YT_1232 - ToNum(GetI(q_1288, 1))))), ((V)(1.5))), ((V)(0.8)), ((V)("#dfe8ec")))));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-12D))), ((V)(30D))), Arr(((V)(12D)), ((V)(30D))), Arr(((V)((-12D))), ((V)(58D))), Arr(((V)(12D)), ((V)(58D)))), "forEach", ref _mc1265[88], Fn((V _arrowThis1310, int _argc1299, V _a1301, V _a1302, V _a1303, V _a1304, V[] _rest1300) => {
V x_1307 = default;
V y_1309 = default;
{ V _t1305 = ListOf(_a1301);
{ V _t1306 = GetIdx(_t1305, 0D);
x_1307 = _t1306; }
{ V _t1308 = GetIdx(_t1305, 1D);
y_1309 = _t1308; }
}
return (s_1256 = Add(s_1256, Call(cyl3_35, V.Undef, C_1249, Arr(x_1307, Add(((V)(Y0_1229)), y_1309), ((V)(1.2))), Arr(x_1307, Add(((V)(Y0_1229)), y_1309), ((V)(3.3))), ((V)(0.5)), ((V)("#d9dce0")))));
}, 1, "", true));
fs_1259 = 10.5;
tw_1260 = ((W_1227 - (2D * BW_1230)) - 4D);
ty_1261 = (Hh_1228 * 0.52);
txt_1262 = Fn((V _arrowThis1319, int _argc1311, V st_1317, V ex_1318, V _a1315, V _a1316, V[] _rest1312) => {
return ((V)(string.Concat("<text x=\"", NumStr((W_1227 / 2D)), "\" y=\"", ToStr(Call(f1_19, V.Undef, ((V)(ty_1261)))), "\" text-anchor=\"middle\" font-family=\"", ToStr(SCRIPT_40), "\" font-size=\"", NumStr(fs_1259), "\" textLength=\"", ToStr(Call(f1_19, V.Undef, ((V)(tw_1260)))), "\" lengthAdjust=\"spacingAndGlyphs\" ", ToStr(st_1317), ">", ToStr((ex_1318 is var _t1320 && Truthy(_t1320) ? _t1320 : ((V)("")))), "hey cutie</text>")));
}, 2, "", true);
heart_1263 = ((V)(string.Concat("M", NumStr((W_1227 / 2D)), " ", ToStr(Call(f1_19, V.Undef, ((V)((ty_1261 + 9.6))))), "C", NumStr(((W_1227 / 2D) - 3.6)), " ", ToStr(Call(f1_19, V.Undef, ((V)((ty_1261 + 6.8))))), " ", NumStr(((W_1227 / 2D) - 3D)), " ", ToStr(Call(f1_19, V.Undef, ((V)((ty_1261 + 3.4))))), " ", NumStr((W_1227 / 2D)), " ", ToStr(Call(f1_19, V.Undef, ((V)((ty_1261 + 5D))))), "C", NumStr(((W_1227 / 2D) + 3D)), " ", ToStr(Call(f1_19, V.Undef, ((V)((ty_1261 + 3.4))))), " ", NumStr(((W_1227 / 2D) + 3.6)), " ", ToStr(Call(f1_19, V.Undef, ((V)((ty_1261 + 6.8))))), " ", NumStr((W_1227 / 2D)), " ", ToStr(Call(f1_19, V.Undef, ((V)((ty_1261 + 9.6))))), "Z")));
FLK_1264 = Call(an_16, V.Undef, ((V)("opacity")), ((V)("1;1;0.3;1;0.5;1;1")), ((V)(7D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.78;0.79;0.81;0.82;0.84;1\"")));
s_1256 = Add(s_1256, Call(WD_26, V.Undef, C_1249, ((V)(X0_1231)), ((V)(YT_1232)), ((V)(3.4)), ((V)(JsStrBuf.Begin().S(string.Concat("<g filter=\"url(#m12b2)\" opacity=\"0.65\">", ToStr(Call(txt_1262, V.Undef, ((V)("fill=\"none\" stroke=\"#ff4fa0\" stroke-width=\"2.4\"")))), "<path d=\"", ToStr(heart_1263), "\" fill=\"none\" stroke=\"#5ff0ff\" stroke-width=\"2.2\"/></g>")).V(Call(txt_1262, V.Undef, ((V)("fill=\"#ff6fb4\" stroke=\"#ff4fa0\" stroke-width=\"0.5\"")))).V(Call(txt_1262, V.Undef, ((V)("fill=\"#ffe2f1\" opacity=\"0.7\"")))).S(string.Concat("<g>", ToStr(FLK_1264), "<path d=\"", ToStr(heart_1263), "\" fill=\"none\" stroke=\"#5ff0ff\" stroke-width=\"0.9\"/><path d=\"", ToStr(heart_1263), "\" fill=\"none\" stroke=\"#e8feff\" stroke-width=\"0.3\"/></g>")).End()))));
return Lit(ref _sh[29], _ln[29], DEF19_43, s_1256, InvokeC(C_1249, "bb", ref _mc1265[89], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1321[37]);
return D_1233;
return default;
}, 1, "", true), ref _ic708[38]);
SetC(N_12, "master19", Fn((V _arrowThis1329, int _argc1322, V S_1328, V _a1325, V _a1326, V _a1327, V[] _rest1323) => {
IC[] _ic1444 = _ic;
double FW_1330 = 0;
double FH_1331 = 0;
double HL_1332 = 0;
double HT_1333 = 0;
double HB_1334 = 0;
double Dp_1335 = 0;
V GOLD_1336 = default;
V D_1337 = default;
V orn_1338 = default;
FW_1330 = 128D;
FH_1331 = 102D;
HL_1332 = 12.5;
HT_1333 = 13.5;
HB_1334 = 11.5;
Dp_1335 = 6D;
GOLD_1336 = ((V)("#d2a23e"));
D_1337 = Lit(ref _sh[30], _ln[30], ((V)(132D)), ((V)(18D)), ((V)("wall")), ((V)(34D)), Fn((V _arrowThis1345, int _argc1339, V _a1341, V _a1342, V _a1343, V _a1344, V[] _rest1340) => {
return Arr();
}, 0, "build", true));
orn_1338 = Fn((V _arrowThis1352, int _argc1346, V _a1348, V _a1349, V _a1350, V _a1351, V[] _rest1347) => {
MC[] _mc1416 = _mc;
IC[] _ic1417 = _ic;
JsStrBuf o_1353 = null;
V beads_1354 = default;
double bi_1355 = 0;
V leaf_1356 = default;
o_1353 = new JsStrBuf(string.Concat("<path d=\"M0 0H", NumStr(FW_1330), "V", NumStr(FH_1331), "H0ZM", NumStr(HL_1332), " ", NumStr(HT_1333), "V", NumStr((FH_1331 - HB_1334)), "H", NumStr((FW_1330 - HL_1332)), "V", NumStr(HT_1333), "Z\" fill=\"url(#gd19)\" fill-rule=\"evenodd\"/>"));
o_1353.S(string.Concat("<rect x=\"2.4\" y=\"2.4\" width=\"", NumStr((FW_1330 - 4.8)), "\" height=\"", NumStr((FH_1331 - 4.8)), "\" fill=\"none\" stroke=\"#8a6420\" stroke-width=\"0.5\"/><rect x=\"", NumStr((HL_1332 - 2.6)), "\" y=\"", NumStr((HT_1333 - 2.6)), "\" width=\"", NumStr(((FW_1330 - (2D * HL_1332)) + 5.2)), "\" height=\"", NumStr((((FH_1331 - HT_1333) - HB_1334) + 5.2)), "\" fill=\"none\" stroke=\"#fff1b0\" stroke-width=\"0.5\" opacity=\"0.8\"/>"));
beads_1354 = Fn((V _arrowThis1368, int _argc1357, V x0_1363, V y0_1364, V x1_1365, V y1_1366, V[] _rest1358) => {
MC[] _mc1380 = _mc;
V n_1367 = default;
n_1367 = (_argc1357 > 4 ? _rest1358[0] : V.Undef);
return InvokeC(Call(rep_21, V.Undef, n_1367, Fn((V _arrowThis1376, int _argc1369, V i_1375, V _a1372, V _a1373, V _a1374, V[] _rest1370) => {
double t_1377 = 0;
V x_1378 = default;
V y_1379 = default;
t_1377 = (ToNum(Add(i_1375, ((V)(0.5)))) / ToNum(n_1367));
x_1378 = Add(x0_1363, ((V)(((ToNum(x1_1365) - ToNum(x0_1363)) * t_1377))));
y_1379 = Add(y0_1364, ((V)(((ToNum(y1_1366) - ToNum(y0_1364)) * t_1377))));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_19, V.Undef, x_1378)), "\" cy=\"", ToStr(Call(f1_19, V.Undef, y_1379)), "\" r=\"0.65\" fill=\"#f6dc8a\" stroke=\"#8a6420\" stroke-width=\"0.18\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1380[90], ((V)("")));
}, 5, "", true);
bi_1355 = (HL_1332 - 1.3);
o_1353.V(Add(Add(Add(Call(beads_1354, V.Undef, ((V)(bi_1355)), ((V)((HT_1333 - 1.3))), ((V)((FW_1330 - bi_1355))), ((V)((HT_1333 - 1.3))), ((V)(46D))), Call(beads_1354, V.Undef, ((V)(bi_1355)), ((V)(((FH_1331 - HB_1334) + 1.3))), ((V)((FW_1330 - bi_1355))), ((V)(((FH_1331 - HB_1334) + 1.3))), ((V)(46D)))), Call(beads_1354, V.Undef, ((V)(bi_1355)), ((V)((HT_1333 - 1.3))), ((V)(bi_1355)), ((V)(((FH_1331 - HB_1334) + 1.3))), ((V)(36D)))), Call(beads_1354, V.Undef, ((V)((FW_1330 - bi_1355))), ((V)((HT_1333 - 1.3))), ((V)((FW_1330 - bi_1355))), ((V)(((FH_1331 - HB_1334) + 1.3))), ((V)(36D)))));
leaf_1356 = Fn((V _arrowThis1390, int _argc1381, V x_1387, V y_1388, V rot_1389, V _a1386, V[] _rest1382) => {
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(f1_19, V.Undef, x_1387)), " ", ToStr(Call(f1_19, V.Undef, y_1388)), ") rotate(", ToStr(rot_1389), ")\"><path d=\"M-2.2 0Q-2 -2.6 0 -3.2Q2 -2.6 2.2 0Q1 -0.6 0 0.4Q-1 -0.6 -2.2 0Z\" fill=\"#e8c062\" stroke=\"#8a6420\" stroke-width=\"0.2\"/><path d=\"M0 -2.8V0\" stroke=\"#8a6420\" stroke-width=\"0.2\"/></g>")));
}, 3, "", true);
{
double x_1391 = 0;
x_1391 = 10D;
while (true) {
if (!((x_1391 < (FW_1330 - 8D)))) break;
o_1353.V(Add(Call(leaf_1356, V.Undef, ((V)(x_1391)), ((V)(7.2)), ((V)(0D))), Call(leaf_1356, V.Undef, ((V)(x_1391)), ((V)((FH_1331 - 5.2))), ((V)(180D)))));
x_1391 = (x_1391 + 5.4);
}
}
{
double y_1393 = 0;
y_1393 = 12D;
while (true) {
if (!((y_1393 < (FH_1331 - 10D)))) break;
o_1353.V(Add(Call(leaf_1356, V.Undef, ((V)(5.2)), ((V)(y_1393)), ((V)(270D))), Call(leaf_1356, V.Undef, ((V)((FW_1330 - 5.2))), ((V)(y_1393)), ((V)(90D)))));
y_1393 = (y_1393 + 5.4);
}
}
InvokeC(Arr(Arr(((V)(6D)), ((V)(6D))), Arr(((V)((FW_1330 - 6D))), ((V)(6D))), Arr(((V)(6D)), ((V)((FH_1331 - 6D)))), Arr(((V)((FW_1330 - 6D))), ((V)((FH_1331 - 6D))))), "forEach", ref _mc1416[92], Fn((V _arrowThis1406, int _argc1395, V _a1397, V _a1398, V _a1399, V _a1400, V[] _rest1396) => {
MC[] _mc1415 = _mc;
V x_1403 = default;
V y_1405 = default;
{ V _t1401 = ListOf(_a1397);
{ V _t1402 = GetIdx(_t1401, 0D);
x_1403 = _t1402; }
{ V _t1404 = GetIdx(_t1401, 1D);
y_1405 = _t1404; }
}
return ((V)(o_1353.S(string.Concat("<circle cx=\"", ToStr(x_1403), "\" cy=\"", ToStr(y_1405), "\" r=\"4.4\" fill=\"#e8c062\" stroke=\"#8a6420\" stroke-width=\"0.3\"/>")).V(InvokeC(Call(rep_21, V.Undef, ((V)(8D)), Fn((V _arrowThis1414, int _argc1407, V i_1413, V _a1410, V _a1411, V _a1412, V[] _rest1408) => {
return ((V)(string.Concat("<path d=\"M", ToStr(x_1403), " ", ToStr(y_1405), "l", ToStr(Call(f1_19, V.Undef, ((V)((4D * FdLibm.Cos(((ToNum(i_1413) * PI_14) / 4D))))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((4D * FdLibm.Sin(((ToNum(i_1413) * PI_14) / 4D))))))), "\" stroke=\"#8a6420\" stroke-width=\"0.25\"/>")));
}, 1, "", true)), "join", ref _mc1415[91], ((V)("")))).S(string.Concat("<circle cx=\"", ToStr(x_1403), "\" cy=\"", ToStr(y_1405), "\" r=\"1.6\" fill=\"#fff1b0\" stroke=\"#8a6420\" stroke-width=\"0.25\"/>")).Str));
}, 1, "", true));
o_1353.S(string.Concat("<path d=\"M", NumStr(((FW_1330 / 2D) - 12D)), " 2.6Q", NumStr(((FW_1330 / 2D) - 6D)), " -1 ", NumStr((FW_1330 / 2D)), " 1.4Q", NumStr(((FW_1330 / 2D) + 6D)), " -1 ", NumStr(((FW_1330 / 2D) + 12D)), " 2.6Q", NumStr(((FW_1330 / 2D) + 6D)), " 6 ", NumStr((FW_1330 / 2D)), " 9Q", NumStr(((FW_1330 / 2D) - 6D)), " 6 ", NumStr(((FW_1330 / 2D) - 12D)), " 2.6Z\" fill=\"#f2d07a\" stroke=\"#8a6420\" stroke-width=\"0.3\"/><circle cx=\"", NumStr((FW_1330 / 2D)), "\" cy=\"4.6\" r=\"1.8\" fill=\"#fff1b0\" stroke=\"#8a6420\" stroke-width=\"0.25\"/>"));
o_1353.S(string.Concat("<rect x=\"", NumStr(((FW_1330 / 2D) - 15D)), "\" y=\"", NumStr((FH_1331 - 9.4)), "\" width=\"30\" height=\"5\" rx=\"0.6\" fill=\"url(#br19)\" stroke=\"#7a5418\" stroke-width=\"0.2\"/>")).V(Call(T_39, V.Undef, ((V)((FW_1330 / 2D))), ((V)((FH_1331 - 6D))), ((V)(2.4)), ((V)("#4a3410")), InvokeC((GetC(S_1328, "st", ref _ic1417[39]) is var _t1418 && Truthy(_t1418) ? _t1418 : ((V)("Sunset Sea"))), "toUpperCase", ref _mc1416[93]), ((V)("letter-spacing=\"0.2\""))));
return ((V)(o_1353.Str));
return default;
}, 0, "", true);
SetC(D_1337, "fx", Fn((V _arrowThis1426, int _argc1419, V ctx_1425, V _a1422, V _a1423, V _a1424, V[] _rest1420) => {
MC[] _mc1431 = _mc;
IC[] _ic1433 = _ic;
V C_1427 = default;
V F0_1428 = default;
JsStrBuf s_1429 = null;
V lq_1430 = default;
C_1427 = Call(cam_15, V.Undef, ctx_1425);
F0_1428 = (InvokeC(InvokeC(N_12, "masterpiece", ref _mc1431[94], S_1328), "fx", ref _mc1431[95], ctx_1425) is var _t1432 && Truthy(_t1432) ? _t1432 : NewObj(0).V);
s_1429 = new JsStrBuf("");
s_1429.V(Call(WD_26, V.Undef, C_1427, ((V)((((-FW_1330) / 2D) - 6D))), ((V)((FH_1331 + 14D))), ((V)(0.05)), ((V)(string.Concat("<path d=\"M", NumStr(((FW_1330 / 2D) - 14D)), " 0H", NumStr(((FW_1330 / 2D) + 32D)), "L", NumStr((FW_1330 + 12D)), " ", NumStr((FH_1331 * 0.75)), "H0Z\" fill=\"#fff0c8\" opacity=\"0.16\" filter=\"url(#m12b2)\">", ToStr(Call(an_16, V.Undef, ((V)("opacity")), ((V)("0.12;0.2;0.12")), ((V)(5D)), ((V)(0D)), Call(SPL_18, V.Undef, ((V)(2D))))), "</path>")))));
s_1429.V(Call(wsh_27, V.Undef, C_1427, ((V)(((-FW_1330) / 2D))), ((V)(FH_1331)), ((V)(FW_1330)), ((V)(FH_1331)), Lit(ref _sh[31], _ln[31], ((V)(2.8)), ((V)(3.6)), ((V)(0.5)))));
s_1429.V(Call(WD_26, V.Undef, C_1427, ((V)((-54D))), ((V)(91D)), ((V)(2.6)), ((V)("<rect width=\"108\" height=\"82\" fill=\"#2a2440\"/>"))));
s_1429.V((GetC(F0_1428, "front", ref _ic1433[40]) is var _t1434 && Truthy(_t1434) ? _t1434 : ((V)(""))));
s_1429.V(Call(innerW_28, V.Undef, C_1427, ((V)((((-FW_1330) / 2D) + HL_1332))), ((V)(((FW_1330 / 2D) - HL_1332))), ((V)(HB_1334)), ((V)((FH_1331 - HT_1333))), ((V)(2.9)), ((V)(Dp_1335)), ((V)("#b88a30")), ((V)(0.9))));
s_1429.V(Call(box3_34, V.Undef, C_1427, Lit(ref _sh[34], _ln[34], Arr(((V)(0D)), ((V)(0D)), ((V)((Dp_1335 / 2D)))), ((V)(FW_1330)), ((V)(FH_1331)), ((V)(Dp_1335)), ((V)(0.6)), GOLD_1336, Lit(ref _sh[32], _ln[32], Arr(((V)(HL_1332)), ((V)(HT_1333)), ((V)(HL_1332)), ((V)(HB_1334)))), Lit(ref _sh[33], _ln[33], Call(orn_1338, V.Undef)))));
s_1429.V(Call(pane_37, V.Undef, C_1427, Arr(((V)((((-FW_1330) / 2D) + HL_1332))), ((V)((FH_1331 - HT_1333))), ((V)((Dp_1335 - 0.6)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))), ((V)((FW_1330 - (2D * HL_1332)))), ((V)(((FH_1331 - HT_1333) - HB_1334))), Lit(ref _sh[35], _ln[35], ((V)(0.03)), ((V)(0.7)), ((V)(0.2)))));
InvokeC(Arr(((V)((-22D))), ((V)(22D))), "forEach", ref _mc1431[96], Fn((V _arrowThis1442, int _argc1435, V x_1441, V _a1438, V _a1439, V _a1440, V[] _rest1436) => {
return ((V)(s_1429.V(Call(cyl3_35, V.Undef, C_1427, Arr(x_1441, ((V)((FH_1331 - 1D))), ((V)(3D))), Arr(x_1441, ((V)((FH_1331 + 5.5))), ((V)(11.5))), ((V)(0.55)), ((V)("#c99a3e")))).Str));
}, 1, "", true));
s_1429.V(Add(Add(Call(cyl3_35, V.Undef, C_1427, Arr(((V)((-30D))), ((V)((FH_1331 + 6.4))), ((V)(12.6))), Arr(((V)(30D)), ((V)((FH_1331 + 6.4))), ((V)(12.6))), ((V)(2.6)), ((V)("#c99a3e")), Lit(ref _sh[36], _ln[36], ((V)("gloss")), ((V)(20D)))), Call(sph_36, V.Undef, C_1427, Arr(((V)((-30.6))), ((V)((FH_1331 + 6.4))), ((V)(12.6))), ((V)(2.7)), ((V)("#c99a3e")))), Call(sph_36, V.Undef, C_1427, Arr(((V)(30.6)), ((V)((FH_1331 + 6.4))), ((V)(12.6))), ((V)(2.7)), ((V)("#c99a3e")))));
lq_1430 = InvokeC(C_1427, "p", ref _mc1431[97], ((V)(0D)), ((V)((FH_1331 + 4D))), ((V)(12.6)));
s_1429.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_19, V.Undef, GetI(lq_1430, 0))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, Add(GetI(lq_1430, 1), GetC(C_1427, "k", ref _ic1433[41])))), "\" rx=\"", ToStr(Call(f1_19, V.Undef, ((V)((28D * ToNum(GetC(C_1427, "k", ref _ic1433[42]))))))), "\" ry=\"", ToStr(Call(f1_19, V.Undef, ((V)((1.3 * ToNum(GetC(C_1427, "k", ref _ic1433[43]))))))), "\" fill=\"#fff4c8\" opacity=\"0.85\">", ToStr(Call(an_16, V.Undef, ((V)("opacity")), ((V)("0.7;0.95;0.7")), ((V)(5D)), ((V)(0D)), Call(SPL_18, V.Undef, ((V)(2D))))), "</ellipse>"));
s_1429.V(Call(WD_26, V.Undef, C_1427, ((V)((((-FW_1330) / 2D) + HL_1332))), ((V)((FH_1331 - HT_1333))), ((V)(3D)), ((V)(string.Concat("<defs><linearGradient id=\"mpw19\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0c0\" stop-opacity=\"0.32\"/><stop offset=\"0.55\" stop-color=\"#fff0c0\" stop-opacity=\"0.05\"/><stop offset=\"1\" stop-color=\"#fff0c0\" stop-opacity=\"0\"/></linearGradient></defs><path d=\"M", NumStr((((FW_1330 - (2D * HL_1332)) / 2D) - 30D)), " 0H", NumStr((((FW_1330 - (2D * HL_1332)) / 2D) + 30D)), "L", NumStr((FW_1330 - (2D * HL_1332))), " ", NumStr((((FH_1331 - HT_1333) - HB_1334) * 0.8)), "H0Z\" fill=\"url(#mpw19)\"/>")))));
return Lit(ref _sh[37], _ln[37], Add(DEF19_43, (GetC(F0_1428, "defs", ref _ic1433[44]) is var _t1443 && Truthy(_t1443) ? _t1443 : ((V)("")))), ((V)(s_1429.Str)), InvokeC(C_1427, "bb", ref _mc1431[98], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1444[45]);
return D_1337;
return default;
}, 1, "", true), ref _ic708[46]);
qt_58 = Fn((V _arrowThis1452, int _argc1445, V S_1451, V _a1448, V _a1449, V _a1450, V[] _rest1446) => {
MC[] _mc1457 = _mc;
IC[] _ic1453 = _ic;
return InvokeC(((GetC(S_1451, "txt", ref _ic1453[47]) is var _t1455 && Truthy(_t1455) ? _t1455 : (GetC(S_1451, "row", ref _ic1453[48]) is var _t1454 && !Truthy(_t1454) ? _t1454 : GetC(GetC(S_1451, "row", ref _ic1453[49]), "txt0", ref _ic1453[50]))) is var _t1456 && Truthy(_t1456) ? _t1456 : ((V)("Home Sweet Home"))), "slice", ref _mc1457[99], ((V)(0D)), ((V)(26D)));
}, 1, "", true);
qw_59 = Fn((V _arrowThis1468, int _argc1458, V t_1464, V k_1465, V a_1466, V b_1467, V[] _rest1459) => {
return ((V)(Max(ToNum(a_1466), Min(ToNum(b_1467), (24D + (ToNum(GetLen(t_1464)) * ToNum(k_1465)))))));
}, 4, "", true);
SetC(N_12, "qPaper19", Fn((V _arrowThis1476, int _argc1469, V S_1475, V _a1472, V _a1473, V _a1474, V[] _rest1470) => {
IC[] _ic1579 = _ic;
V t_1477 = default;
V W_1478 = default;
double Hh_1479 = 0;
double Y0_1480 = 0;
double YT_1481 = 0;
double X0_1482 = 0;
V D_1483 = default;
t_1477 = Call(qt_58, V.Undef, S_1475);
W_1478 = Call(qw_59, V.Undef, t_1477, ((V)(5.8)), ((V)(62D)), ((V)(150D)));
Hh_1479 = 22D;
Y0_1480 = 22D;
YT_1481 = (Y0_1480 + Hh_1479);
X0_1482 = ((-ToNum(W_1478)) / 2D);
D_1483 = Lit(ref _sh[38], _ln[38], Add(W_1478, ((V)(18D))), ((V)(4D)), ((V)("wall")), ((V)(50D)), Fn((V _arrowThis1490, int _argc1484, V _a1486, V _a1487, V _a1488, V _a1489, V[] _rest1485) => {
return Arr();
}, 0, "build", true));
SetC(D_1483, "fx", Fn((V _arrowThis1498, int _argc1491, V ctx_1497, V _a1494, V _a1495, V _a1496, V[] _rest1492) => {
MC[] _mc1554 = _mc;
V C_1499 = default;
V ban_1500 = default;
V tw_1501 = default;
double fs_1502 = 0;
double tl_1503 = 0;
V tx_1504 = default;
V star_1505 = default;
V hrt_1506 = default;
V b_1507 = default;
V pins_1508 = default;
V sw_1509 = default;
V pv_1510 = default;
V pq_1511 = default;
V s_1512 = default;
C_1499 = Call(cam_15, V.Undef, ctx_1497);
ban_1500 = ((V)(string.Concat("M0 0H", ToStr(W_1478), "L", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1478) - 5D))))), " ", NumStr((Hh_1479 / 2D)), "L", ToStr(W_1478), " ", NumStr(Hh_1479), "H0L5 ", NumStr((Hh_1479 / 2D)), "Z")));
tw_1501 = ((V)(string.Concat("M-9 -5Q", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1478) / 2D))))), " 5 ", ToStr(Call(f1_19, V.Undef, Add(W_1478, ((V)(9D))))), " -5")));
fs_1502 = 10D;
tl_1503 = (ToNum(W_1478) - 20D);
tx_1504 = Fn((V _arrowThis1521, int _argc1513, V st_1519, V dx_1520, V _a1517, V _a1518, V[] _rest1514) => {
return ((V)(string.Concat("<text x=\"", ToStr(Call(f1_19, V.Undef, Add(((V)((ToNum(W_1478) / 2D))), (dx_1520 is var _t1522 && Truthy(_t1522) ? _t1522 : ((V)(0D)))))), "\" y=\"", ToStr(Call(f1_19, V.Undef, Add(((V)(((Hh_1479 / 2D) + 3.4))), (dx_1520 is var _t1523 && Truthy(_t1523) ? _t1523 : ((V)(0D)))))), "\" text-anchor=\"middle\" font-family=\"", ToStr(HAND_41), "\" font-weight=\"700\" font-size=\"", NumStr(fs_1502), "\" textLength=\"", ToStr(Call(f1_19, V.Undef, ((V)(tl_1503)))), "\" lengthAdjust=\"spacingAndGlyphs\" ", ToStr(st_1519), ">", ToStr(Call(xe_38, V.Undef, t_1477)), "</text>")));
}, 2, "", true);
star_1505 = Fn((V _arrowThis1534, int _argc1524, V x_1530, V y_1531, V r_1532, V c_1533, V[] _rest1525) => {
return ((V)(string.Concat("<path d=\"M", ToStr(x_1530), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(y_1531) - ToNum(r_1532)))))), "L", ToStr(Call(f1_19, V.Undef, Add(x_1530, ((V)((ToNum(r_1532) * 0.3)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(y_1531) - (ToNum(r_1532) * 0.3)))))), "L", ToStr(Call(f1_19, V.Undef, Add(x_1530, r_1532))), " ", ToStr(y_1531), "L", ToStr(Call(f1_19, V.Undef, Add(x_1530, ((V)((ToNum(r_1532) * 0.3)))))), " ", ToStr(Call(f1_19, V.Undef, Add(y_1531, ((V)((ToNum(r_1532) * 0.3)))))), "L", ToStr(x_1530), " ", ToStr(Call(f1_19, V.Undef, Add(y_1531, r_1532))), "L", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(x_1530) - (ToNum(r_1532) * 0.3)))))), " ", ToStr(Call(f1_19, V.Undef, Add(y_1531, ((V)((ToNum(r_1532) * 0.3)))))), "L", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(x_1530) - ToNum(r_1532)))))), " ", ToStr(y_1531), "L", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(x_1530) - (ToNum(r_1532) * 0.3)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(y_1531) - (ToNum(r_1532) * 0.3)))))), "Z\" fill=\"", ToStr(c_1533), "\"/>")));
}, 4, "", true);
hrt_1506 = Fn((V _arrowThis1545, int _argc1535, V x_1541, V y_1542, V r_1543, V c_1544, V[] _rest1536) => {
return ((V)(string.Concat("<path d=\"M", ToStr(x_1541), " ", ToStr(Call(f1_19, V.Undef, Add(y_1542, r_1543))), "C", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(x_1541) - (ToNum(r_1543) * 1.4)))))), " ", ToStr(Call(f1_19, V.Undef, y_1542)), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(x_1541) - ToNum(r_1543)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(y_1542) - (ToNum(r_1543) * 1.2)))))), " ", ToStr(x_1541), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(y_1542) - (ToNum(r_1543) * 0.4)))))), "C", ToStr(Call(f1_19, V.Undef, Add(x_1541, r_1543))), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(y_1542) - (ToNum(r_1543) * 1.2)))))), " ", ToStr(Call(f1_19, V.Undef, Add(x_1541, ((V)((ToNum(r_1543) * 1.4)))))), " ", ToStr(y_1542), " ", ToStr(x_1541), " ", ToStr(Call(f1_19, V.Undef, Add(y_1542, r_1543))), "Z\" fill=\"", ToStr(c_1544), "\"/>")));
}, 4, "", true);
b_1507 = ((V)(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(ban_1500), "\" fill=\"#fbf6ea\" stroke=\"#d9cdb2\" stroke-width=\"0.3\"/>")).V(InvokeC(Call(rep_21, V.Undef, ((V)(6D)), Fn((V _arrowThis1553, int _argc1546, V i_1552, V _a1549, V _a1550, V _a1551, V[] _rest1547) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_19, V.Undef, ((V)((5D + ((ToNum(i_1552) * (ToNum(W_1478) - 10D)) / 6D)))))), "\" width=\"", ToStr(Call(f1_19, V.Undef, ((V)(((ToNum(W_1478) - 10D) / 12D))))), "\" height=\"", NumStr(Hh_1479), "\" fill=\"#000000\" opacity=\"0.025\"/>")));
}, 1, "", true)), "join", ref _mc1554[100], ((V)("")))).V(InvokeC(InvokeC(Arr(((V)((ToNum(W_1478) / 3D))), ((V)(((2D * ToNum(W_1478)) / 3D)))), "map", ref _mc1554[101], Fn((V _arrowThis1562, int _argc1555, V x_1561, V _a1558, V _a1559, V _a1560, V[] _rest1556) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, x_1561)), " 0.4V", NumStr((Hh_1479 - 0.4)), "\" stroke=\"#000000\" stroke-opacity=\"0.1\" stroke-width=\"0.35\"/><path d=\"M", ToStr(Call(f1_19, V.Undef, Add(x_1561, ((V)(0.35))))), " 0.4V", NumStr((Hh_1479 - 0.4)), "\" stroke=\"#ffffff\" stroke-width=\"0.3\"/>")));
}, 1, "", true)), "join", ref _mc1554[102], ((V)("")))).V(Call(tx_1504, V.Undef, ((V)("fill=\"#ff9fb4\"")), ((V)(0.55)))).V(Call(tx_1504, V.Undef, ((V)("fill=\"#3654a8\"")))).S(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1478) * 0.2))))), " ", NumStr((Hh_1479 - 3D)), "q", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1478) * 0.05))))), " -1.4 ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1478) * 0.1))))), " 0t", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1478) * 0.1))))), " 0t", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1478) * 0.1))))), " 0t", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1478) * 0.1))))), " 0t", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1478) * 0.1))))), " 0t", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1478) * 0.1))))), " 0\" stroke=\"#e0533a\" stroke-width=\"0.55\" fill=\"none\" stroke-linecap=\"round\"/>")).V(Call(star_1505, V.Undef, ((V)(8.6)), ((V)(4.2)), ((V)(1.6)), ((V)("#f2b632")))).V(Call(star_1505, V.Undef, ((V)((ToNum(W_1478) - 8.6))), ((V)(4.4)), ((V)(1.4)), ((V)("#f2b632")))).V(Call(hrt_1506, V.Undef, ((V)(8.8)), ((V)((Hh_1479 - 5D))), ((V)(1.6)), ((V)("#e0533a")))).V(Call(hrt_1506, V.Undef, ((V)((ToNum(W_1478) - 8.8))), ((V)((Hh_1479 - 5D))), ((V)(1.4)), ((V)("#e0533a")))).S(string.Concat("<path d=\"", ToStr(ban_1500), "\" fill=\"url(#m12gl)\" opacity=\"0.5\"/>")).End()));
pins_1508 = Arr(((V)((ToNum(W_1478) * 0.2))), ((V)((ToNum(W_1478) * 0.8))));
sw_1509 = Add(Call(WD_26, V.Undef, C_1499, ((V)(X0_1482)), ((V)(YT_1481)), ((V)(1.4)), b_1507, W_1478, ((V)(Hh_1479))), Call(WD_26, V.Undef, C_1499, ((V)(X0_1482)), ((V)(YT_1481)), ((V)(1.9)), ((V)(string.Concat("<path d=\"", ToStr(tw_1501), "\" stroke=\"#a8875a\" stroke-width=\"0.55\" fill=\"none\"/><path d=\"", ToStr(tw_1501), "\" stroke=\"#e2c79a\" stroke-width=\"0.2\" stroke-dasharray=\"0.6 0.6\" fill=\"none\"/>")))));
InvokeC(pins_1508, "forEach", ref _mc1554[103], Fn((V _arrowThis1570, int _argc1563, V x_1569, V _a1566, V _a1567, V _a1568, V[] _rest1564) => {
return (sw_1509 = Add(sw_1509, Add(Call(box3_34, V.Undef, C_1499, Lit(ref _sh[39], _ln[39], Arr(Add(((V)(X0_1482)), x_1569), ((V)((YT_1481 - 3.2))), ((V)(2.1))), ((V)(1.9)), ((V)(6D)), ((V)(1.3)), ((V)(0.3)), ((V)("#d9b27a")))), Call(cyl3_35, V.Undef, C_1499, Arr(((V)((ToNum(Add(((V)(X0_1482)), x_1569)) - 1.05))), ((V)((YT_1481 + 0.6))), ((V)(2.1))), Arr(Add(Add(((V)(X0_1482)), x_1569), ((V)(1.05))), ((V)((YT_1481 + 0.6))), ((V)(2.1))), ((V)(0.35)), ((V)("#b8bcc2"))))));
}, 1, "", true));
pv_1510 = InvokeC(C_1499, "p", ref _mc1554[104], ((V)(0D)), ((V)((YT_1481 + 1D))), ((V)(1.6)));
pq_1511 = Call(P2_22, V.Undef, pv_1510);
s_1512 = Call(WD_26, V.Undef, C_1499, ((V)(X0_1482)), ((V)(YT_1481)), ((V)(0.06)), ((V)(string.Concat("<path d=\"", ToStr(ban_1500), "\" fill=\"#000000\" opacity=\"0.28\" transform=\"translate(1 2)\" filter=\"url(#m12b1)\"/><path d=\"", ToStr(tw_1501), "\" stroke=\"#000000\" stroke-width=\"0.6\" opacity=\"0.18\" fill=\"none\" transform=\"translate(0.6 1.2)\"/>"))));
InvokeC(Arr(((V)((-9D))), Add(W_1478, ((V)(9D)))), "forEach", ref _mc1554[105], Fn((V _arrowThis1578, int _argc1571, V x_1577, V _a1574, V _a1575, V _a1576, V[] _rest1572) => {
return (s_1512 = Add(s_1512, Call(sph_36, V.Undef, C_1499, Arr(Add(((V)(X0_1482)), x_1577), ((V)((YT_1481 + 5D))), ((V)(0.8))), ((V)(1D)), ((V)("#d9483b")))));
}, 1, "", true));
s_1512 = ((V)(JsStrBuf.Begin().V(s_1512).S(string.Concat("<g>", ToStr(Call(at_17, V.Undef, ((V)("rotate")), ((V)(string.Concat("-0.7 ", ToStr(pq_1511), ";0.7 ", ToStr(pq_1511), ";-0.7 ", ToStr(pq_1511)))), ((V)(4.4)), ((V)(0D)), Call(SPL_18, V.Undef, ((V)(2D))))), ToStr(sw_1509), "</g>")).End()));
return Lit(ref _sh[40], _ln[40], DEF19_43, s_1512, InvokeC(C_1499, "bb", ref _mc1554[106], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1579[51]);
return D_1483;
return default;
}, 1, "", true), ref _ic708[52]);
SetC(N_12, "qDrift19", Fn((V _arrowThis1587, int _argc1580, V S_1586, V _a1583, V _a1584, V _a1585, V[] _rest1581) => {
IC[] _ic1694 = _ic;
V t_1588 = default;
V W_1589 = default;
double Hh_1590 = 0;
double Y0_1591 = 0;
double YT_1592 = 0;
double NY_1593 = 0;
double DP_1594 = 0;
V WC_1595 = default;
V D_1596 = default;
t_1588 = Call(qt_58, V.Undef, S_1586);
W_1589 = Call(qw_59, V.Undef, t_1588, ((V)(6D)), ((V)(66D)), ((V)(156D)));
Hh_1590 = 20D;
Y0_1591 = 20D;
YT_1592 = (Y0_1591 + Hh_1590);
NY_1593 = (YT_1592 + 13D);
DP_1594 = 3.4;
WC_1595 = ((V)("#b8a68b"));
D_1596 = Lit(ref _sh[41], _ln[41], Add(W_1589, ((V)(10D))), ((V)(6D)), ((V)("wall")), ((V)(48D)), Fn((V _arrowThis1603, int _argc1597, V _a1599, V _a1600, V _a1601, V _a1602, V[] _rest1598) => {
return Arr();
}, 0, "build", true));
SetC(D_1596, "fx", Fn((V _arrowThis1611, int _argc1604, V ctx_1610, V _a1607, V _a1608, V _a1609, V[] _rest1605) => {
MC[] _mc1626 = _mc;
IC[] _ic1678 = _ic;
V C_1612 = default;
V R_1613 = default;
V id_1614 = default;
V gr_1615 = default;
double fs_1616 = 0;
V txt_1617 = default;
V starF_1618 = default;
double ex_1619 = 0;
V rope_1620 = default;
V ropeL_1621 = default;
V sw_1622 = default;
V rp_1623 = default;
V pq_1624 = default;
V s_1625 = default;
C_1612 = Call(cam_15, V.Undef, ctx_1610);
R_1613 = Call(rng_23, V.Undef, ((V)(JsStrBuf.Begin().S("dw").V(W_1589).End())));
id_1614 = InvokeC(C_1612, "u", ref _mc1626[107], ((V)("dw")));
gr_1615 = InvokeC(Call(rep_21, V.Undef, ((V)(9D)), Fn((V _arrowThis1634, int _argc1627, V i_1633, V _a1630, V _a1631, V _a1632, V[] _rest1628) => {
double y_1635 = 0;
y_1635 = ((2D + (ToNum(i_1633) * 2D)) + (ToNum(Call(R_1613, V.Undef)) - 0.5));
return ((V)(string.Concat("<path d=\"M0 ", ToStr(Call(f1_19, V.Undef, ((V)(y_1635)))), "C", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1589) * 0.25))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((y_1635 + ((ToNum(Call(R_1613, V.Undef)) - 0.5) * 2.4)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1589) * 0.6))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((y_1635 + ((ToNum(Call(R_1613, V.Undef)) - 0.5) * 2.4)))))), " ", ToStr(W_1589), " ", ToStr(Call(f1_19, V.Undef, ((V)((y_1635 + (ToNum(Call(R_1613, V.Undef)) - 0.5)))))), "\" stroke=\"", ToStr(Call(shade_11, V.Undef, WC_1595, ((V)(0.72)))), "\" stroke-width=\"", ToStr(Call(f1_19, V.Undef, ((V)((0.2 + (ToNum(Call(R_1613, V.Undef)) * 0.25)))))), "\" fill=\"none\" opacity=\"0.6\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1626[108], ((V)("")));
gr_1615 = Add(gr_1615, InvokeC(Call(rep_21, V.Undef, ((V)(3D)), Fn((V _arrowThis1642, int _argc1636, V _a1638, V _a1639, V _a1640, V _a1641, V[] _rest1637) => {
double x_1643 = 0;
double y_1644 = 0;
x_1643 = (6D + (ToNum(Call(R_1613, V.Undef)) * (ToNum(W_1589) - 12D)));
y_1644 = (4D + (ToNum(Call(R_1613, V.Undef)) * 12D));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_19, V.Undef, ((V)(x_1643)))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)(y_1644)))), "\" rx=\"", ToStr(Call(f1_19, V.Undef, Add(((V)(1.6)), Call(R_1613, V.Undef)))), "\" ry=\"", ToStr(Call(f1_19, V.Undef, ((V)((0.8 + (ToNum(Call(R_1613, V.Undef)) * 0.4)))))), "\" fill=\"", ToStr(Call(shade_11, V.Undef, WC_1595, ((V)(0.7)))), "\"/><ellipse cx=\"", ToStr(Call(f1_19, V.Undef, ((V)(x_1643)))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)(y_1644)))), "\" rx=\"", ToStr(Call(f1_19, V.Undef, Add(((V)(2.8)), Call(R_1613, V.Undef)))), "\" ry=\"", ToStr(Call(f1_19, V.Undef, ((V)(1.5)))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_11, V.Undef, WC_1595, ((V)(0.78)))), "\" stroke-width=\"0.25\"/>")));
return default;
}, 0, "", true)), "join", ref _mc1626[109], ((V)(""))));
gr_1615 = Add(gr_1615, InvokeC(Call(rep_21, V.Undef, ((V)(14D)), Fn((V _arrowThis1651, int _argc1645, V _a1647, V _a1648, V _a1649, V _a1650, V[] _rest1646) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(Call(R_1613, V.Undef)) * ToNum(W_1589)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(Call(R_1613, V.Undef)) * Hh_1590))))), "h", ToStr(Call(f1_19, V.Undef, ((V)((2D + (ToNum(Call(R_1613, V.Undef)) * 5D)))))), "\" stroke=\"#ffffff\" stroke-width=\"0.35\" opacity=\"0.25\"/>")));
}, 0, "", true)), "join", ref _mc1626[110], ((V)(""))));
fs_1616 = 9.6;
txt_1617 = ((V)(string.Concat("<defs><mask id=\"", ToStr(id_1614), "m\"><rect width=\"", ToStr(W_1589), "\" height=\"", NumStr(Hh_1590), "\" fill=\"#ffffff\"/>", ToStr(InvokeC(Call(rep_21, V.Undef, ((V)(60D)), Fn((V _arrowThis1658, int _argc1652, V _a1654, V _a1655, V _a1656, V _a1657, V[] _rest1653) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(Call(R_1613, V.Undef)) * ToNum(W_1589)))))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(Call(R_1613, V.Undef)) * Hh_1590))))), "\" r=\"", ToStr(Call(f1_19, V.Undef, ((V)((0.2 + (ToNum(Call(R_1613, V.Undef)) * 0.5)))))), "\" fill=\"#000000\"/>")));
}, 0, "", true)), "join", ref _mc1626[111], ((V)("")))), "</mask></defs><g mask=\"url(#", ToStr(id_1614), "m)\"><text x=\"", NumStr((ToNum(W_1589) / 2D)), "\" y=\"", ToStr(Call(f1_19, V.Undef, ((V)(((Hh_1590 / 2D) + 3.3))))), "\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_42), "\" font-style=\"italic\" font-weight=\"700\" font-size=\"", NumStr(fs_1616), "\" textLength=\"", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1589) - 18D))))), "\" lengthAdjust=\"spacingAndGlyphs\" fill=\"#fbf8f0\">", ToStr(Call(xe_38, V.Undef, t_1588)), "</text></g>")));
starF_1618 = ((V)(string.Concat("<g transform=\"translate(", NumStr((ToNum(W_1589) - 6.5)), " ", NumStr((Hh_1590 - 5.2)), ") rotate(12)\"><path d=\"", ToStr(InvokeC(Call(rep_21, V.Undef, ((V)(10D)), Fn((V _arrowThis1666, int _argc1659, V i_1665, V _a1662, V _a1663, V _a1664, V[] _rest1660) => {
double a_1667 = 0;
double r_1668 = 0;
a_1667 = (((-PI_14) / 2D) + ((ToNum(i_1665) * PI_14) / 5D));
r_1668 = (NumTruthy((ToNum(i_1665) % 2D)) ? 1.2 : 3D);
return ((V)(JsStrBuf.Begin().S((Truthy(i_1665) ? "L" : "M")).V(Call(f1_19, V.Undef, ((V)((r_1668 * FdLibm.Cos(a_1667)))))).S(" ").V(Call(f1_19, V.Undef, ((V)((r_1668 * FdLibm.Sin(a_1667)))))).End()));
return default;
}, 1, "", true)), "join", ref _mc1626[112], ((V)("")))), "Z\" fill=\"#e88a4a\" stroke=\"#a8552a\" stroke-width=\"0.25\" stroke-linejoin=\"round\"/>", ToStr(InvokeC(Call(rep_21, V.Undef, ((V)(5D)), Fn((V _arrowThis1676, int _argc1669, V i_1675, V _a1672, V _a1673, V _a1674, V[] _rest1670) => {
double a_1677 = 0;
a_1677 = (((-PI_14) / 2D) + (((ToNum(i_1675) * 2D) * PI_14) / 5D));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_19, V.Undef, ((V)((1.6 * FdLibm.Cos(a_1677)))))), "\" cy=\"", ToStr(Call(f1_19, V.Undef, ((V)((1.6 * FdLibm.Sin(a_1677)))))), "\" r=\"0.3\" fill=\"#ffd2a8\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1626[113], ((V)("")))), "</g>")));
ex_1619 = ((ToNum(W_1589) / 2D) - 7D);
rope_1620 = ((V)(string.Concat("M", NumStr((-ex_1619)), " ", NumStr((YT_1592 - 0.6)), "L0 ", NumStr(NY_1593), "L", NumStr(ex_1619), " ", NumStr((YT_1592 - 0.6)))));
ropeL_1621 = InvokeC(Arr(Arr(((V)((-ex_1619))), ((V)((YT_1592 - 0.6))), ((V)(2.4))), Arr(((V)(0D)), ((V)(NY_1593)), ((V)(2.4))), Arr(((V)(ex_1619)), ((V)((YT_1592 - 0.6))), ((V)(2.4)))), "map", ref _mc1626[114], GetC(C_1612, "P", ref _ic1678[53]));
sw_1622 = Call(box3_34, V.Undef, C_1612, Lit(ref _sh[43], _ln[43], Arr(((V)(0D)), ((V)(Y0_1591)), ((V)((DP_1594 / 2D)))), W_1589, ((V)(Hh_1590)), ((V)(DP_1594)), ((V)(1.6)), WC_1595, Lit(ref _sh[42], _ln[42], Add(Add(gr_1615, txt_1617), starF_1618), InvokeC(Call(rep_21, V.Undef, ((V)(5D)), Fn((V _arrowThis1685, int _argc1679, V _a1681, V _a1682, V _a1683, V _a1684, V[] _rest1680) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(Call(R_1613, V.Undef)) * ToNum(W_1589)))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(Call(R_1613, V.Undef)) * DP_1594))))), "h", ToStr(Call(f1_19, V.Undef, ((V)((3D + (ToNum(Call(R_1613, V.Undef)) * 6D)))))), "\" stroke=\"", ToStr(Call(shade_11, V.Undef, WC_1595, ((V)(0.7)))), "\" stroke-width=\"0.25\"/>")));
}, 0, "", true)), "join", ref _mc1626[115], ((V)(""))))));
rp_1623 = ((V)(string.Concat("M", ToStr(Call(P2_22, V.Undef, GetI(ropeL_1621, 0))), "L", ToStr(Call(P2_22, V.Undef, GetI(ropeL_1621, 1))), "L", ToStr(Call(P2_22, V.Undef, GetI(ropeL_1621, 2))))));
sw_1622 = ((V)(JsStrBuf.Begin().V(sw_1622).S(string.Concat("<path d=\"", ToStr(rp_1623), "\" stroke=\"#8a6a3e\" stroke-width=\"", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(GetC(C_1612, "k", ref _ic1678[54])) * 0.9))))), "\" fill=\"none\" stroke-linejoin=\"round\" stroke-linecap=\"round\"/><path d=\"", ToStr(rp_1623), "\" stroke=\"#d8b884\" stroke-width=\"", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(GetC(C_1612, "k", ref _ic1678[55])) * 0.5))))), "\" stroke-dasharray=\"", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(GetC(C_1612, "k", ref _ic1678[56])) * 0.5))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(GetC(C_1612, "k", ref _ic1678[57])) * 0.5))))), "\" fill=\"none\"/>")).End()));
InvokeC(Arr(((V)((-ex_1619))), ((V)(ex_1619))), "forEach", ref _mc1626[116], Fn((V _arrowThis1693, int _argc1686, V x_1692, V _a1689, V _a1690, V _a1691, V[] _rest1687) => {
return (sw_1622 = Add(sw_1622, Call(sph_36, V.Undef, C_1612, Arr(x_1692, ((V)((YT_1592 - 0.4))), ((V)(2.4))), ((V)(0.9)), ((V)("#9aa0a8")))));
}, 1, "", true));
pq_1624 = Call(P2_22, V.Undef, InvokeC(C_1612, "p", ref _mc1626[117], ((V)(0D)), ((V)(NY_1593)), ((V)(1.6))));
s_1625 = Add(Call(WD_26, V.Undef, C_1612, ((V)(((-ToNum(W_1589)) / 2D))), ((V)(YT_1592)), ((V)(0.06)), ((V)(string.Concat("<rect x=\"1.8\" y=\"2.8\" width=\"", ToStr(W_1589), "\" height=\"", NumStr(Hh_1590), "\" rx=\"2\" fill=\"#000000\" opacity=\"0.38\" filter=\"url(#m10b3)\"/>")))), Call(WD_26, V.Undef, C_1612, ((V)(0D)), ((V)(0D)), ((V)(0.06)), ((V)(string.Concat("<path d=\"M", NumStr((-ex_1619)), " ", NumStr((-YT_1592)), "L0 ", NumStr((-NY_1593)), "L", NumStr(ex_1619), " ", NumStr((-YT_1592)), "\" transform=\"translate(1 2)\" stroke=\"#000000\" stroke-width=\"0.8\" opacity=\"0.2\" fill=\"none\"/>")))));
s_1625 = ((V)(JsStrBuf.Begin().V(s_1625).S(string.Concat("<g>", ToStr(Call(at_17, V.Undef, ((V)("rotate")), ((V)(string.Concat("-1.1 ", ToStr(pq_1624), ";1.1 ", ToStr(pq_1624), ";-1.1 ", ToStr(pq_1624)))), ((V)(5.2)), ((V)(0D)), Call(SPL_18, V.Undef, ((V)(2D))))), ToStr(sw_1622), "</g>")).End()));
s_1625 = Add(s_1625, Add(Call(cyl3_35, V.Undef, C_1612, Arr(((V)(0D)), ((V)(NY_1593)), ((V)(0D))), Arr(((V)(0D)), ((V)(NY_1593)), ((V)(3D))), ((V)(0.4)), ((V)("#7d838b"))), Call(sph_36, V.Undef, C_1612, Arr(((V)(0D)), ((V)(NY_1593)), ((V)(3.1))), ((V)(1D)), ((V)("#8a8f96")))));
return Lit(ref _sh[44], _ln[44], DEF19_43, s_1625, InvokeC(C_1612, "bb", ref _mc1626[118], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1694[58]);
return D_1596;
return default;
}, 1, "", true), ref _ic708[59]);
SetC(N_12, "qVinyl19", Fn((V _arrowThis1702, int _argc1695, V S_1701, V _a1698, V _a1699, V _a1700, V[] _rest1696) => {
IC[] _ic1754 = _ic;
V t_1703 = default;
V W_1704 = default;
double Hh_1705 = 0;
double Y0_1706 = 0;
double YT_1707 = 0;
V D_1708 = default;
t_1703 = Call(qt_58, V.Undef, S_1701);
W_1704 = Call(qw_59, V.Undef, t_1703, ((V)(7D)), ((V)(70D)), ((V)(168D)));
Hh_1705 = 30D;
Y0_1706 = 18D;
YT_1707 = (Y0_1706 + Hh_1705);
D_1708 = Lit(ref _sh[45], _ln[45], Add(W_1704, ((V)(6D))), ((V)(2D)), ((V)("wall")), ((V)(54D)), Fn((V _arrowThis1715, int _argc1709, V _a1711, V _a1712, V _a1713, V _a1714, V[] _rest1710) => {
return Arr();
}, 0, "build", true));
SetC(D_1708, "fx", Fn((V _arrowThis1723, int _argc1716, V ctx_1722, V _a1719, V _a1720, V _a1721, V[] _rest1717) => {
MC[] _mc1735 = _mc;
V C_1724 = default;
V id_1725 = default;
double fs_1726 = 0;
double tl_1727 = 0;
V tx_1728 = default;
V fl_1729 = default;
V leaf_1730 = default;
V sprig_1731 = default;
V body_1732 = default;
JsStrBuf g_1733 = null;
V s_1734 = default;
C_1724 = Call(cam_15, V.Undef, ctx_1722);
id_1725 = InvokeC(C_1724, "u", ref _mc1735[119], ((V)("vy")));
fs_1726 = 15D;
tl_1727 = (ToNum(W_1704) - 10D);
tx_1728 = Fn((V _arrowThis1743, int _argc1736, V st_1742, V _a1739, V _a1740, V _a1741, V[] _rest1737) => {
return ((V)(string.Concat("<text x=\"", NumStr((ToNum(W_1704) / 2D)), "\" y=\"", ToStr(Call(f1_19, V.Undef, ((V)((Hh_1705 * 0.56))))), "\" text-anchor=\"middle\" font-family=\"", ToStr(SCRIPT_40), "\" font-size=\"", NumStr(fs_1726), "\" textLength=\"", ToStr(Call(f1_19, V.Undef, ((V)(tl_1727)))), "\" lengthAdjust=\"spacingAndGlyphs\" ", ToStr(st_1742), ">", ToStr(Call(xe_38, V.Undef, t_1703)), "</text>")));
}, 1, "", true);
fl_1729 = ((V)(string.Concat("M", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1704) * 0.14))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((Hh_1705 * 0.8))))), "C", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1704) * 0.3))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((Hh_1705 * 0.95))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1704) * 0.42))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((Hh_1705 * 0.66))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1704) * 0.5))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((Hh_1705 * 0.8))))), "S", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1704) * 0.72))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((Hh_1705 * 0.95))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1704) * 0.84))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((Hh_1705 * 0.76))))))));
leaf_1730 = Fn((V _arrowThis1753, int _argc1744, V x_1750, V y_1751, V r_1752, V _a1749, V[] _rest1745) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_19, V.Undef, x_1750)), "\" cy=\"", ToStr(Call(f1_19, V.Undef, y_1751)), "\" rx=\"2\" ry=\"0.9\" transform=\"rotate(", ToStr(r_1752), " ", ToStr(Call(f1_19, V.Undef, x_1750)), " ", ToStr(Call(f1_19, V.Undef, y_1751)), ")\" fill=\"#2f2a28\"/>")));
}, 3, "", true);
sprig_1731 = ((V)(JsStrBuf.Begin().S(string.Concat("<path d=\"M", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1704) * 0.84))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((Hh_1705 * 0.76))))), "q2.6 -1.4 5 -4.6\" stroke=\"#2f2a28\" stroke-width=\"0.5\" fill=\"none\"/>")).V(Call(leaf_1730, V.Undef, ((V)(((ToNum(W_1704) * 0.84) + 2.6))), ((V)(((Hh_1705 * 0.76) - 2.2))), ((V)((-40D))))).V(Call(leaf_1730, V.Undef, ((V)(((ToNum(W_1704) * 0.84) + 4.4))), ((V)(((Hh_1705 * 0.76) - 4.6))), ((V)((-70D))))).V(Call(leaf_1730, V.Undef, ((V)(((ToNum(W_1704) * 0.84) + 1.2))), ((V)(((Hh_1705 * 0.76) - 1.4))), ((V)(20D)))).End()));
body_1732 = ((V)(JsStrBuf.Begin().V(Call(tx_1728, V.Undef, ((V)("")))).S(string.Concat("<path d=\"", ToStr(fl_1729), "\" stroke-width=\"0.8\" fill=\"none\" stroke-linecap=\"round\"/>")).V(sprig_1731).End()));
g_1733 = JsStrBuf.Local(string.Concat("<defs><linearGradient id=\"", ToStr(id_1725), "g\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#3d3532\"/><stop offset=\"1\" stop-color=\"#1f1a19\"/></linearGradient><linearGradient id=\"", ToStr(id_1725), "s\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient><clipPath id=\"", ToStr(id_1725), "c\">", ToStr(Call(tx_1728, V.Undef, ((V)("")))), "</clipPath></defs>"));
g_1733.S(string.Concat("<g fill=\"#000000\" stroke=\"#000000\" opacity=\"0.22\" transform=\"translate(0.16 0.26)\">", ToStr(body_1732), "</g><g fill=\"url(#", ToStr(id_1725), "g)\" stroke=\"#2f2a28\">", ToStr(body_1732), "</g>"));
g_1733.S(string.Concat("<g clip-path=\"url(#", ToStr(id_1725), "c)\"><rect x=\"-20\" y=\"0\" width=\"14\" height=\"", NumStr(Hh_1705), "\" fill=\"url(#", ToStr(id_1725), "s)\" transform=\"skewX(-20)\">", ToStr(Call(at_17, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;0 0;", ToStr(Call(f1_19, V.Undef, Add(W_1704, ((V)(40D))))), " 0"))), ((V)(9D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.6;1\" additive=\"sum\"")))), "</rect></g>"));
s_1734 = Call(WD_26, V.Undef, C_1724, ((V)(((-ToNum(W_1704)) / 2D))), ((V)(YT_1707)), ((V)(0.08)), ((V)(g_1733.Str)), W_1704, ((V)(Hh_1705)));
return Lit(ref _sh[46], _ln[46], DEF19_43, s_1734, InvokeC(C_1724, "bb", ref _mc1735[120], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1754[60]);
return D_1708;
return default;
}, 1, "", true), ref _ic708[61]);
SetC(N_12, "qBrass19", Fn((V _arrowThis1762, int _argc1755, V S_1761, V _a1758, V _a1759, V _a1760, V[] _rest1756) => {
IC[] _ic1829 = _ic;
V t_1763 = default;
V W_1764 = default;
double Hh_1765 = 0;
double Y0_1766 = 0;
double YT_1767 = 0;
V D_1768 = default;
t_1763 = Call(qt_58, V.Undef, S_1761);
W_1764 = Call(qw_59, V.Undef, t_1763, ((V)(7D)), ((V)(70D)), ((V)(168D)));
Hh_1765 = 28D;
Y0_1766 = 18D;
YT_1767 = (Y0_1766 + Hh_1765);
D_1768 = Lit(ref _sh[47], _ln[47], Add(W_1764, ((V)(6D))), ((V)(4D)), ((V)("wall")), ((V)(54D)), Fn((V _arrowThis1775, int _argc1769, V _a1771, V _a1772, V _a1773, V _a1774, V[] _rest1770) => {
return Arr();
}, 0, "build", true));
SetC(D_1768, "fx", Fn((V _arrowThis1783, int _argc1776, V ctx_1782, V _a1779, V _a1780, V _a1781, V[] _rest1777) => {
MC[] _mc1810 = _mc;
V C_1784 = default;
double fs_1785 = 0;
double tl_1786 = 0;
V tx_1787 = default;
V s_1788 = default;
V gl_1789 = default;
C_1784 = Call(cam_15, V.Undef, ctx_1782);
fs_1785 = 15D;
tl_1786 = (ToNum(W_1764) - 8D);
tx_1787 = Fn((V _arrowThis1797, int _argc1790, V st_1796, V _a1793, V _a1794, V _a1795, V[] _rest1791) => {
return ((V)(string.Concat("<text x=\"", NumStr((ToNum(W_1764) / 2D)), "\" y=\"", ToStr(Call(f1_19, V.Undef, ((V)((Hh_1765 * 0.62))))), "\" text-anchor=\"middle\" font-family=\"", ToStr(SCRIPT_40), "\" font-size=\"", NumStr(fs_1785), "\" textLength=\"", ToStr(Call(f1_19, V.Undef, ((V)(tl_1786)))), "\" lengthAdjust=\"spacingAndGlyphs\" ", ToStr(st_1796), ">", ToStr(Call(xe_38, V.Undef, t_1763)), "</text>")));
}, 1, "", true);
s_1788 = Call(WD_26, V.Undef, C_1784, ((V)(((-ToNum(W_1764)) / 2D))), ((V)(YT_1767)), ((V)(0.06)), ((V)(string.Concat("<g filter=\"url(#m12b1)\" opacity=\"0.4\" transform=\"translate(0.9 1.5)\">", ToStr(Call(tx_1787, V.Undef, ((V)("fill=\"#000000\"")))), "</g>"))), W_1764, ((V)(Hh_1765)));
InvokeC(Arr(Arr(((V)(0.4)), ((V)("#6a4a18"))), Arr(((V)(0.8)), ((V)("#8a6424"))), Arr(((V)(1.2)), ((V)("#a07a30")))), "forEach", ref _mc1810[121], Fn((V _arrowThis1809, int _argc1798, V _a1800, V _a1801, V _a1802, V _a1803, V[] _rest1799) => {
V z_1806 = default;
V c_1808 = default;
{ V _t1804 = ListOf(_a1800);
{ V _t1805 = GetIdx(_t1804, 0D);
z_1806 = _t1805; }
{ V _t1807 = GetIdx(_t1804, 1D);
c_1808 = _t1807; }
}
return (s_1788 = Add(s_1788, Call(WD_26, V.Undef, C_1784, ((V)(((-ToNum(W_1764)) / 2D))), ((V)(YT_1767)), z_1806, Call(tx_1787, V.Undef, ((V)(string.Concat("fill=\"", ToStr(c_1808), "\"")))))));
}, 1, "", true));
gl_1789 = InvokeC(Call(rep_21, V.Undef, ((V)(4D)), Fn((V _arrowThis1818, int _argc1811, V i_1817, V _a1814, V _a1815, V _a1816, V[] _rest1812) => {
double x_1819 = 0;
double y_1820 = 0;
x_1819 = (ToNum(W_1764) * (0.16 + (ToNum(i_1817) * 0.22)));
y_1820 = (Hh_1765 * (0.36 + ((ToNum(i_1817) % 2D) * 0.16)));
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(f1_19, V.Undef, ((V)(x_1819)))), " ", ToStr(Call(f1_19, V.Undef, ((V)(y_1820)))), ")\" opacity=\"0\">", ToStr(Call(an_16, V.Undef, ((V)("opacity")), ((V)("0;0;1;0;0")), ((V)(4.8)), ((V)(((-ToNum(i_1817)) * 1.2))), ((V)(" keyTimes=\"0;0.6;0.68;0.76;1\"")))), "<path d=\"M0 -2.2L0.35 -0.35L2.2 0L0.35 0.35L0 2.2L-0.35 0.35L-2.2 0L-0.35 -0.35Z\" fill=\"#ffffff\"/><circle r=\"0.6\" fill=\"#fff6d0\"/></g>")));
return default;
}, 1, "", true)), "join", ref _mc1810[122], ((V)("")));
s_1788 = Add(s_1788, Call(WD_26, V.Undef, C_1784, ((V)(((-ToNum(W_1764)) / 2D))), ((V)(YT_1767)), ((V)(1.6)), Add(Add(Call(tx_1787, V.Undef, ((V)("fill=\"url(#br19)\" stroke=\"#7a5418\" stroke-width=\"0.22\""))), Call(tx_1787, V.Undef, ((V)("fill=\"none\" stroke=\"#fff4c8\" stroke-width=\"0.18\" opacity=\"0.6\" transform=\"translate(-0.15 -0.2)\"")))), gl_1789)));
InvokeC(Arr(((V)((((-ToNum(W_1764)) / 2D) + 3D))), ((V)(((ToNum(W_1764) / 2D) - 3D)))), "forEach", ref _mc1810[123], Fn((V _arrowThis1828, int _argc1821, V x_1827, V _a1824, V _a1825, V _a1826, V[] _rest1822) => {
return (s_1788 = Add(s_1788, Call(sph_36, V.Undef, C_1784, Arr(x_1827, ((V)((Y0_1766 + (Hh_1765 * 0.45)))), ((V)(1.2))), ((V)(0.5)), ((V)("#d9b25a")))));
}, 1, "", true));
return Lit(ref _sh[48], _ln[48], DEF19_43, s_1788, InvokeC(C_1784, "bb", ref _mc1810[124], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1829[62]);
return D_1768;
return default;
}, 1, "", true), ref _ic708[63]);
SetC(N_12, "qNeon19", Fn((V _arrowThis1837, int _argc1830, V S_1836, V _a1833, V _a1834, V _a1835, V[] _rest1831) => {
IC[] _ic1900 = _ic;
V t_1838 = default;
V W_1839 = default;
double Hh_1840 = 0;
double Y0_1841 = 0;
double YT_1842 = 0;
V COL_1843 = default;
V D_1844 = default;
t_1838 = Call(qt_58, V.Undef, S_1836);
W_1839 = Call(qw_59, V.Undef, t_1838, ((V)(7D)), ((V)(74D)), ((V)(172D)));
Hh_1840 = 32D;
Y0_1841 = 18D;
YT_1842 = (Y0_1841 + Hh_1840);
COL_1843 = ((V)("#ff5fa8"));
D_1844 = Lit(ref _sh[49], _ln[49], Add(W_1839, ((V)(10D))), ((V)(6D)), ((V)("wall")), ((V)(52D)), Fn((V _arrowThis1851, int _argc1845, V _a1847, V _a1848, V _a1849, V _a1850, V[] _rest1846) => {
return Arr();
}, 0, "build", true));
SetC(D_1844, "fx", Fn((V _arrowThis1859, int _argc1852, V ctx_1858, V _a1855, V _a1856, V _a1857, V[] _rest1853) => {
MC[] _mc1887 = _mc;
V C_1860 = default;
double fs_1861 = 0;
double tl_1862 = 0;
V tx_1863 = default;
V und_1864 = default;
V FLK_1865 = default;
V s_1866 = default;
C_1860 = Call(cam_15, V.Undef, ctx_1858);
fs_1861 = 15.5;
tl_1862 = (ToNum(W_1839) - 14D);
tx_1863 = Fn((V _arrowThis1874, int _argc1867, V st_1873, V _a1870, V _a1871, V _a1872, V[] _rest1868) => {
return ((V)(string.Concat("<text x=\"", NumStr((ToNum(W_1839) / 2D)), "\" y=\"", ToStr(Call(f1_19, V.Undef, ((V)((Hh_1840 * 0.6))))), "\" text-anchor=\"middle\" font-family=\"", ToStr(SCRIPT_40), "\" font-size=\"", NumStr(fs_1861), "\" textLength=\"", ToStr(Call(f1_19, V.Undef, ((V)(tl_1862)))), "\" lengthAdjust=\"spacingAndGlyphs\" ", ToStr(st_1873), ">", ToStr(Call(xe_38, V.Undef, t_1838)), "</text>")));
}, 1, "", true);
und_1864 = ((V)(string.Concat("M", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1839) * 0.22))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((Hh_1840 * 0.8))))), "Q", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1839) * 0.5))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((Hh_1840 * 0.9))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(W_1839) * 0.78))))), " ", ToStr(Call(f1_19, V.Undef, ((V)((Hh_1840 * 0.8))))))));
FLK_1865 = Call(an_16, V.Undef, ((V)("opacity")), ((V)("1;1;0.25;1;0.45;1;1")), ((V)(6.5)), ((V)(0D)), ((V)(" keyTimes=\"0;0.82;0.83;0.85;0.86;0.88;1\"")));
s_1866 = Call(WD_26, V.Undef, C_1860, ((V)((((-ToNum(W_1839)) / 2D) - 14D))), ((V)((YT_1842 + 14D))), ((V)(0.05)), ((V)(string.Concat("<rect width=\"", ToStr(Add(W_1839, ((V)(28D)))), "\" height=\"", NumStr((Hh_1840 + 28D)), "\" rx=\"24\" fill=\"", ToStr(COL_1843), "\" opacity=\"0.4\" filter=\"url(#m11b8)\">", ToStr(Call(an_16, V.Undef, ((V)("opacity")), ((V)("0.32;0.46;0.34;0.44;0.32")), ((V)(3.6)))), "</rect>"))));
s_1866 = Add(s_1866, Call(WD_26, V.Undef, C_1860, ((V)(((-ToNum(W_1839)) / 2D))), ((V)(YT_1842)), ((V)(0.06)), ((V)(string.Concat("<rect x=\"1\" y=\"1.6\" width=\"", ToStr(W_1839), "\" height=\"", NumStr(Hh_1840), "\" rx=\"3\" fill=\"#000000\" opacity=\"0.12\" filter=\"url(#m12b1)\"/><path d=\"M", NumStr((ToNum(W_1839) - 6D)), " ", NumStr(Hh_1840), "Q", NumStr((ToNum(W_1839) - 4D)), " ", NumStr((Hh_1840 + 6D)), " ", NumStr((ToNum(W_1839) - 7D)), " ", NumStr((Hh_1840 + 12D)), "\" stroke=\"#2a2a2e\" stroke-width=\"0.6\" fill=\"none\"/>")))));
Call(ext_24, V.Undef, C_1860, Arr(Arr(((V)(((ToNum(W_1839) / 2D) - 9D))), ((V)((Y0_1841 - 13D))), ((V)(0D)))));
s_1866 = Add(s_1866, Call(WD_26, V.Undef, C_1860, ((V)((((-ToNum(W_1839)) / 2D) + 0.5))), ((V)((Y0_1841 - 11D))), ((V)(0.4)), ((V)("<rect width=\"6\" height=\"3.4\" rx=\"0.6\" fill=\"#24252a\"/><circle cx=\"4.6\" cy=\"1.7\" r=\"0.45\" fill=\"#7fffb0\"/>"))));
InvokeC(Arr(Arr(((V)((((-ToNum(W_1839)) / 2D) + 4D))), ((V)((Y0_1841 + 4D)))), Arr(((V)(((ToNum(W_1839) / 2D) - 4D))), ((V)((Y0_1841 + 4D)))), Arr(((V)((((-ToNum(W_1839)) / 2D) + 4D))), ((V)((YT_1842 - 4D)))), Arr(((V)(((ToNum(W_1839) / 2D) - 4D))), ((V)((YT_1842 - 4D))))), "forEach", ref _mc1887[125], Fn((V _arrowThis1886, int _argc1875, V _a1877, V _a1878, V _a1879, V _a1880, V[] _rest1876) => {
V x_1883 = default;
V y_1885 = default;
{ V _t1881 = ListOf(_a1877);
{ V _t1882 = GetIdx(_t1881, 0D);
x_1883 = _t1882; }
{ V _t1884 = GetIdx(_t1881, 1D);
y_1885 = _t1884; }
}
return (s_1866 = Add(s_1866, Call(cyl3_35, V.Undef, C_1860, Arr(x_1883, y_1885, ((V)(0D))), Arr(x_1883, y_1885, ((V)(2.4))), ((V)(0.9)), ((V)("#d9dce0")))));
}, 1, "", true));
s_1866 = Add(s_1866, InvokeC(H_13, "box3", ref _mc1887[126], C_1860, Lit(ref _sh[50], _ln[50], Arr(((V)(0D)), ((V)(Y0_1841)), ((V)(2D))), W_1839, ((V)(Hh_1840)), ((V)(0.9)), ((V)(3D)), ((V)("#e2f3ff")), ((V)(0.28)), ((V)("#a9c4d4")), ((V)(0.5)), ((V)(0.8)), ((V)(0.6)))));
InvokeC(Arr(Arr(((V)((((-ToNum(W_1839)) / 2D) + 4D))), ((V)((Y0_1841 + 4D)))), Arr(((V)(((ToNum(W_1839) / 2D) - 4D))), ((V)((Y0_1841 + 4D)))), Arr(((V)((((-ToNum(W_1839)) / 2D) + 4D))), ((V)((YT_1842 - 4D)))), Arr(((V)(((ToNum(W_1839) / 2D) - 4D))), ((V)((YT_1842 - 4D))))), "forEach", ref _mc1887[127], Fn((V _arrowThis1899, int _argc1888, V _a1890, V _a1891, V _a1892, V _a1893, V[] _rest1889) => {
V x_1896 = default;
V y_1898 = default;
{ V _t1894 = ListOf(_a1890);
{ V _t1895 = GetIdx(_t1894, 0D);
x_1896 = _t1895; }
{ V _t1897 = GetIdx(_t1894, 1D);
y_1898 = _t1897; }
}
return (s_1866 = Add(s_1866, Call(sph_36, V.Undef, C_1860, Arr(x_1896, y_1898, ((V)(3.1))), ((V)(1.1)), ((V)("#e6e8ec")))));
}, 1, "", true));
s_1866 = Add(s_1866, Call(WD_26, V.Undef, C_1860, ((V)(((-ToNum(W_1839)) / 2D))), ((V)(YT_1842)), ((V)(3.3)), ((V)(string.Concat(string.Concat("<g>", ToStr(FLK_1865), "<g filter=\"url(#m12b2)\" opacity=\"0.7\">", ToStr(Call(tx_1863, V.Undef, ((V)(string.Concat("fill=\"none\" stroke=\"", ToStr(COL_1843), "\" stroke-width=\"2.6\""))))), "<path d=\"", ToStr(und_1864), "\" stroke=\"#5ff0ff\" stroke-width=\"2.4\" fill=\"none\"/></g>", ToStr(Call(tx_1863, V.Undef, ((V)(string.Concat("fill=\"", ToStr(COL_1843), "\" stroke=\"", ToStr(COL_1843), "\" stroke-width=\"0.6\""))))), ToStr(Call(tx_1863, V.Undef, ((V)("fill=\"#ffe6f3\" opacity=\"0.75\"")))), "</g>"), string.Concat("<path d=\"", ToStr(und_1864), "\" stroke=\"#5ff0ff\" stroke-width=\"1\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"", ToStr(und_1864), "\" stroke=\"#eaffff\" stroke-width=\"0.3\" fill=\"none\" stroke-linecap=\"round\"/>")))), W_1839, ((V)(Hh_1840))));
return Lit(ref _sh[51], _ln[51], DEF19_43, s_1866, InvokeC(C_1860, "bb", ref _mc1887[128], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1900[64]);
return D_1844;
return default;
}, 1, "", true), ref _ic708[65]);
WDEF_60 = ((V)(string.Concat("<filter id=\"b1\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.6\"/></filter><filter id=\"b2\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"1.6\"/></filter>", "<linearGradient id=\"gref\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.22\"/><stop offset=\"0.35\" stop-color=\"#ffffff\" stop-opacity=\"0.02\"/><stop offset=\"0.6\" stop-color=\"#ffffff\" stop-opacity=\"0.1\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>")));
bev_61 = Fn((V _arrowThis1913, int _argc1901, V x_1907, V y_1908, V w_1909, V h_1910, V[] _rest1902) => {
V c_1911 = default;
V t_1912 = default;
c_1911 = (_argc1901 > 4 ? _rest1902[0] : V.Undef);
t_1912 = (_argc1901 > 5 ? _rest1902[1] : V.Undef);
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_19, V.Undef, x_1907)), "\" y=\"", ToStr(Call(f1_19, V.Undef, y_1908)), "\" width=\"", ToStr(Call(f1_19, V.Undef, w_1909)), "\" height=\"", ToStr(Call(f1_19, V.Undef, h_1910)), "\" fill=\"", ToStr(c_1911), "\"/><path d=\"M", ToStr(Call(f1_19, V.Undef, x_1907)), " ", ToStr(Call(f1_19, V.Undef, y_1908)), "h", ToStr(Call(f1_19, V.Undef, w_1909)), "l", NumStr((-ToNum(t_1912))), " ", ToStr(t_1912), "h", ToStr(Call(f1_19, V.Undef, ((V)((-(ToNum(w_1909) - (2D * ToNum(t_1912)))))))), "v", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(h_1910) - (2D * ToNum(t_1912))))))), "l", NumStr((-ToNum(t_1912))), " ", ToStr(t_1912), "Z\" fill=\"#ffffff\" opacity=\"0.38\"/><path d=\"M", ToStr(Call(f1_19, V.Undef, Add(x_1907, w_1909))), " ", ToStr(Call(f1_19, V.Undef, Add(y_1908, h_1910))), "h", ToStr(Call(f1_19, V.Undef, ((V)((-ToNum(w_1909)))))), "l", ToStr(t_1912), " ", NumStr((-ToNum(t_1912))), "h", ToStr(Call(f1_19, V.Undef, ((V)((ToNum(w_1909) - (2D * ToNum(t_1912))))))), "v", ToStr(Call(f1_19, V.Undef, ((V)((-(ToNum(h_1910) - (2D * ToNum(t_1912)))))))), "l", ToStr(t_1912), " ", NumStr((-ToNum(t_1912))), "Z\" fill=\"#000000\" opacity=\"0.2\"/>")));
}, 6, "", true);
ring_62 = Fn((V _arrowThis1927, int _argc1914, V x0_1920, V y0_1921, V x1_1922, V y1_1923, V[] _rest1915) => {
V t_1924 = default;
V c_1925 = default;
V e_1926 = default;
t_1924 = (_argc1914 > 4 ? _rest1915[0] : V.Undef);
c_1925 = (_argc1914 > 5 ? _rest1915[1] : V.Undef);
e_1926 = (_argc1914 > 6 ? _rest1915[2] : V.Undef);
return Add(Add(Add(Call(bev_61, V.Undef, x0_1920, y0_1921, ((V)((ToNum(x1_1922) - ToNum(x0_1920)))), t_1924, c_1925, e_1926), Call(bev_61, V.Undef, x0_1920, ((V)((ToNum(y1_1923) - ToNum(t_1924)))), ((V)((ToNum(x1_1922) - ToNum(x0_1920)))), t_1924, c_1925, e_1926)), Call(bev_61, V.Undef, x0_1920, Add(y0_1921, t_1924), t_1924, ((V)(((ToNum(y1_1923) - ToNum(y0_1921)) - (2D * ToNum(t_1924))))), c_1925, e_1926)), Call(bev_61, V.Undef, ((V)((ToNum(x1_1922) - ToNum(t_1924)))), Add(y0_1921, t_1924), t_1924, ((V)(((ToNum(y1_1923) - ToNum(y0_1921)) - (2D * ToNum(t_1924))))), c_1925, e_1926));
}, 7, "", true);
reveal_63 = Fn((V _arrowThis1940, int _argc1928, V x0_1934, V y0_1935, V x1_1936, V y1_1937, V[] _rest1929) => {
V d_1938 = default;
V c_1939 = default;
d_1938 = (_argc1928 > 4 ? _rest1929[0] : V.Undef);
c_1939 = (_argc1928 > 5 ? _rest1929[1] : V.Undef);
return ((V)(string.Concat("<path d=\"M", ToStr(x0_1934), " ", ToStr(y0_1935), "H", ToStr(x1_1936), "L", NumStr((ToNum(x1_1936) - ToNum(d_1938))), " ", ToStr(Add(y0_1935, d_1938)), "H", ToStr(Add(x0_1934, d_1938)), "Z\" fill=\"", ToStr(Call(shade_11, V.Undef, c_1939, ((V)(0.62)))), "\"/><path d=\"M", ToStr(x0_1934), " ", ToStr(y0_1935), "L", ToStr(Add(x0_1934, d_1938)), " ", ToStr(Add(y0_1935, d_1938)), "V", NumStr((ToNum(y1_1937) - ToNum(d_1938))), "L", ToStr(x0_1934), " ", ToStr(y1_1937), "Z\" fill=\"", ToStr(Call(shade_11, V.Undef, c_1939, ((V)(0.78)))), "\"/><path d=\"M", ToStr(x1_1936), " ", ToStr(y0_1935), "V", ToStr(y1_1937), "L", NumStr((ToNum(x1_1936) - ToNum(d_1938))), " ", NumStr((ToNum(y1_1937) - ToNum(d_1938))), "V", ToStr(Add(y0_1935, d_1938)), "Z\" fill=\"", ToStr(Call(shade_11, V.Undef, c_1939, ((V)(0.95)))), "\"/><path d=\"M", ToStr(x0_1934), " ", ToStr(y1_1937), "L", ToStr(Add(x0_1934, d_1938)), " ", NumStr((ToNum(y1_1937) - ToNum(d_1938))), "H", NumStr((ToNum(x1_1936) - ToNum(d_1938))), "L", ToStr(x1_1936), " ", ToStr(y1_1937), "Z\" fill=\"", ToStr(Call(shade_11, V.Undef, c_1939, ((V)(1.06)))), "\"/>")));
}, 6, "", true);
sill_64 = Fn((V _arrowThis1952, int _argc1941, V x0_1947, V x1_1948, V y_1949, V c_1950, V[] _rest1942) => {
V d_1951 = default;
d_1951 = (_argc1941 > 4 ? _rest1942[0] : V.Undef);
return ((V)(string.Concat("<rect x=\"", ToStr(x0_1947), "\" y=\"", ToStr(Add(y_1949, ((V)(2.6)))), "\" width=\"", NumStr((ToNum(x1_1948) - ToNum(x0_1947))), "\" height=\"2\" fill=\"#000000\" opacity=\"0.22\" filter=\"url(#b1)\"/><path d=\"M", ToStr(Add(x0_1947, d_1951)), " ", NumStr((ToNum(y_1949) - ToNum(d_1951))), "H", NumStr((ToNum(x1_1948) - ToNum(d_1951))), "L", ToStr(x1_1948), " ", ToStr(y_1949), "H", ToStr(x0_1947), "Z\" fill=\"", ToStr(Call(shade_11, V.Undef, c_1950, ((V)(1.08)))), "\"/><rect x=\"", ToStr(x0_1947), "\" y=\"", ToStr(y_1949), "\" width=\"", NumStr((ToNum(x1_1948) - ToNum(x0_1947))), "\" height=\"3\" fill=\"", ToStr(c_1950), "\"/><rect x=\"", ToStr(x0_1947), "\" y=\"", ToStr(y_1949), "\" width=\"", NumStr((ToNum(x1_1948) - ToNum(x0_1947))), "\" height=\"0.4\" fill=\"#ffffff\" opacity=\"0.5\"/><rect x=\"", ToStr(x0_1947), "\" y=\"", ToStr(Add(y_1949, ((V)(2.6)))), "\" width=\"", NumStr((ToNum(x1_1948) - ToNum(x0_1947))), "\" height=\"0.4\" fill=\"#000000\" opacity=\"0.2\"/>")));
}, 5, "", true);
cloud_65 = Fn((V _arrowThis1963, int _argc1953, V x_1959, V y_1960, V k_1961, V c_1962, V[] _rest1954) => {
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(f1_19, V.Undef, x_1959)), " ", ToStr(Call(f1_19, V.Undef, y_1960)), ") scale(", ToStr(Call(n4_20, V.Undef, k_1961)), ")\"><ellipse cx=\"0.6\" cy=\"1.4\" rx=\"7\" ry=\"2.2\" fill=\"", ToStr(Call(shade_11, V.Undef, c_1962, ((V)(0.86)))), "\"/><ellipse rx=\"7\" ry=\"2.6\" fill=\"", ToStr(c_1962), "\"/><circle cx=\"-3\" cy=\"-1.6\" r=\"3\" fill=\"", ToStr(c_1962), "\"/><circle cx=\"1.4\" cy=\"-2.8\" r=\"3.8\" fill=\"", ToStr(c_1962), "\"/><circle cx=\"4.8\" cy=\"-0.9\" r=\"2.5\" fill=\"", ToStr(c_1962), "\"/><circle cx=\"0.4\" cy=\"-3.6\" r=\"1.6\" fill=\"#ffffff\" opacity=\"0.6\"/></g>")));
}, 4, "", true);
drift_66 = Fn((V _arrowThis1973, int _argc1964, V s_1970, V w_1971, V d_1972, V _a1969, V[] _rest1965) => {
return ((V)(string.Concat("<g>", ToStr(Call(at_17, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;", ToStr(Call(f1_19, V.Undef, w_1971)), " 0"))), d_1972)), ToStr(s_1970), "<g transform=\"translate(", ToStr(Call(f1_19, V.Undef, ((V)((-ToNum(w_1971)))))), " 0)\">", ToStr(s_1970), "</g></g>")));
}, 3, "", true);
tree_67 = Fn((V _arrowThis1985, int _argc1974, V x_1980, V y_1981, V k_1982, V c_1983, V[] _rest1975) => {
V ph_1984 = default;
ph_1984 = (_argc1974 > 4 ? _rest1975[0] : V.Undef);
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(f1_19, V.Undef, x_1980)), " ", ToStr(Call(f1_19, V.Undef, y_1981)), ") scale(", ToStr(Call(n4_20, V.Undef, k_1982)), ")\"><path d=\"M-1 0L-0.7 -10H0.7L1 0Z\" fill=\"#6a4a2e\"/><g>", ToStr(Call(at_17, V.Undef, ((V)("rotate")), ((V)("-2.5 0 -8;2.5 0 -8;-2.5 0 -8")), Add(((V)(5D)), (ph_1984 is var _t1986 && Truthy(_t1986) ? _t1986 : ((V)(0D)))), ((V)((-ToNum((ph_1984 is var _t1987 && Truthy(_t1987) ? _t1987 : ((V)(0D))))))), Call(SPL_18, V.Undef, ((V)(2D))))), "<circle cx=\"-3.6\" cy=\"-11\" r=\"4.6\" fill=\"", ToStr(Call(shade_11, V.Undef, c_1983, ((V)(0.85)))), "\"/><circle cx=\"3.4\" cy=\"-11.6\" r=\"4.4\" fill=\"", ToStr(Call(shade_11, V.Undef, c_1983, ((V)(0.9)))), "\"/><circle cy=\"-15\" r=\"5.4\" fill=\"", ToStr(c_1983), "\"/><circle cx=\"-1.6\" cy=\"-16.6\" r=\"2.2\" fill=\"", ToStr(Call(shade_11, V.Undef, c_1983, ((V)(1.2)))), "\"/><circle cx=\"2.6\" cy=\"-13\" r=\"1.8\" fill=\"", ToStr(Call(shade_11, V.Undef, c_1983, ((V)(1.12)))), "\"/></g></g>")));
}, 5, "", true);
glassRef_68 = Fn((V _arrowThis1998, int _argc1988, V x_1994, V y_1995, V w_1996, V h_1997, V[] _rest1989) => {
return ((V)(string.Concat("<rect x=\"", ToStr(x_1994), "\" y=\"", ToStr(y_1995), "\" width=\"", ToStr(w_1996), "\" height=\"", ToStr(h_1997), "\" fill=\"url(#gref)\"/><path d=\"M", ToStr(Call(f1_19, V.Undef, Add(x_1994, ((V)((ToNum(w_1996) * 0.2)))))), " ", ToStr(y_1995), "L", ToStr(Call(f1_19, V.Undef, Add(x_1994, ((V)((ToNum(w_1996) * 0.05)))))), " ", ToStr(Add(y_1995, h_1997)), "H", ToStr(Call(f1_19, V.Undef, Add(x_1994, ((V)((ToNum(w_1996) * 0.12)))))), "L", ToStr(Call(f1_19, V.Undef, Add(x_1994, ((V)((ToNum(w_1996) * 0.27)))))), " ", ToStr(y_1995), "Z\" fill=\"#ffffff\" opacity=\"0.08\"/>")));
}, 4, "", true);
WIN19_74 = Lit(ref _sh[52], _ln[52], w12_69, w32_70, w52_71, w72_72, w92_73);
WMEMO_75 = NewObj(0).V;
winArt_76 = Fn((V _arrowThis2006, int _argc1999, V k_2005, V _a2002, V _a2003, V _a2004, V[] _rest2000) => {
return (GetK(WMEMO_75, k_2005) is var _t2017 && Truthy(_t2017) ? _t2017 : SetK(WMEMO_75, k_2005, Call(Fn((V _arrowThis2013, int _argc2007, V _a2009, V _a2010, V _a2011, V _a2012, V[] _rest2008) => {
MC[] _mc2016 = _mc;
IC[] _ic2015 = _ic;
V o_2014 = default;
o_2014 = InvokeK(WIN19_74, k_2005);
return Lit(ref _sh[53], _ln[53], GetC(o_2014, "vb", ref _ic2015[66]), InvokeC(RD_8, "svgDoc", ref _mc2016[130], InvokeC(GetC(o_2014, "vb", ref _ic2015[67]), "join", ref _mc2016[129], ((V)(" "))), Arr(), GetC(o_2014, "s", ref _ic2015[68])));
return default;
}, 0, "", true), V.Undef)));
}, 1, "", true);
draw18_77 = GetC(RD_8, "draw", ref _ic708[69]);
SetC(RD_8, "draw", Fn((V _arrowThis2026, int _argc2018, V r_2024, V o_2025, V _a2022, V _a2023, V[] _rest2019) => {
MC[] _mc2033 = _mc;
IC[] _ic2028 = _ic;
V res_2027 = default;
res_2027 = Call(draw18_77, V.Undef, r_2024, o_2025);
if (Truthy(((!(Truthy(res_2027)) ? V.True : V.False) is var _t2029 && Truthy(_t2029) ? _t2029 : GetC(res_2027, "_p19", ref _ic2028[70])))) {
return res_2027;
}
try {
if (Truthy(((GetC(r_2024, "w19", ref _ic2028[71]) is var _t2030 && !Truthy(_t2030) ? _t2030 : GetK(WIN19_74, GetC(r_2024, "w19", ref _ic2028[72]))) is var _t2031 && !Truthy(_t2031) ? _t2031 : GetC(res_2027, "surf", ref _ic2028[73])))) {
V A_2032 = default;
A_2032 = Call(winArt_76, V.Undef, GetC(r_2024, "w19", ref _ic2028[74]));
SetC(res_2027, "_p19", ((V)(1D)), ref _ic2028[75]);
SetC(res_2027, "svg", GetC(A_2032, "svg", ref _ic2028[76]), ref _ic2028[77]);
SetC(res_2027, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic2028[80]), V.Undef, GetC(A_2032, "svg", ref _ic2028[79]))).End())), ref _ic2028[81]);
SetC(res_2027, "vb", InvokeC(GetC(A_2032, "vb", ref _ic2028[82]), "join", ref _mc2033[131], ((V)(" "))), ref _ic2028[83]);
SetC(res_2027, "win19", GetC(A_2032, "vb", ref _ic2028[84]), ref _ic2028[85]);
}
} catch (System.Exception _ex2034) {
V e_2035 = default;
e_2035 = Caught(_ex2034);
InvokeC(GV("console", ref _ic2028[87]), "warn", ref _mc2033[132], ((V)("reno plus19")), GetC(r_2024, "id", ref _ic2028[86]), e_2035);
}
if (Truthy((GetC(r_2024, "w19", ref _ic2028[88]) is var _t2036 && !Truthy(_t2036) ? _t2036 : GetC(res_2027, "win19", ref _ic2028[89])))) {
V sp_2037 = default;
sp_2037 = GetK(GetC(X_9, "SPEC", ref _ic2028[90]), ((V)(JsStrBuf.Begin().S("rv_").V(GetC(r_2024, "id", ref _ic2028[91])).End())));
if (Truthy(sp_2037)) {
SetC(sp_2037, "ir", GetC(res_2027, "win19", ref _ic2028[92]), ref _ic2028[93]);
}
}
return res_2027;
return default;
}, 2, "", true), ref _ic708[94]);
SetC(RD_8, "SET19", Lit(ref _sh[74], _ln[74], Lit(ref _sh[54], _ln[54], ((V)("lpaper")), ((V)("Old off-white rental wallpaper with faded stripes and tiny rose sprigs. One seam has started to lift, there are brown water stains from a ceiling leak, a few old nail holes and a little torn spot."))), Lit(ref _sh[55], _ln[55], ((V)("lsage")), ((V)("Walls rolled in a soft sage matte paint (you can see the roller texture), with a crisp white skirting board, a light switch and a little round thermostat."))), Lit(ref _sh[56], _ln[56], ((V)("lwain")), ((V)("Cream plaster on top and white shaker panels below a chair rail, every panel a real recessed square with soft shadows."))), Lit(ref _sh[57], _ln[57], ((V)("lherr")), ((V)("A herringbone oak feature wall in mixed honey and walnut planks on the back wall, and chalky limewash plaster on the side walls."))), Lit(ref _sh[58], _ln[58], ((V)("lmarb")), ((V)("Bookmatched smooth white marble with thin brass inlay strips."))), Lit(ref _sh[59], _ln[59], ((V)("cal19")), ((V)("A free calendar from Squish Pizza hanging on a nail. It always shows today, past days get crossed off, and you can tap days to mark them. A pencil on a string swings next to it."))), Lit(ref _sh[60], _ln[60], ((V)("rmir19")), ((V)("Glinting glass")), ((V)("A round mirror with a thick brass rim hanging from a stitched leather strap on a brass peg. A soft glint slides across the glass."))), Lit(ref _sh[61], _ln[61], ((V)("trip19")), ((V)("Three deep gallery-wrapped canvases that make one abstract painting together, with thick raised brush strokes, the paint wrapping round their sides."))), Lit(ref _sh[62], _ln[62], ((V)("venet19")), ((V)("Glowing neon")), ((V)("An arched Venetian mirror made of bevelled, etched glass pieces with little glass rosettes, and a pink \"hey cutie\" neon script glowing on it."))), Lit(ref _sh[63], _ln[63], ((V)("master19")), ((V)("A living painting in a carved gilt frame with a brass picture light. It moves on its own. Tap it to repaint."))), Lit(ref _sh[64], _ln[64], ((V)("qPaper19")), ((V)("Swaying banner")), ((V)("A hand-lettered paper banner clipped to a twine with two wooden clothespins, with marker doodles. Write any words you like."))), Lit(ref _sh[65], _ln[65], ((V)("qDrift19")), ((V)("Swinging sign")), ((V)("A weathered driftwood plank with distressed white painted letters and a little starfish, hanging from a jute rope. Write any words you like."))), Lit(ref _sh[66], _ln[66], ((V)("qVinyl19")), ((V)("A matte script vinyl decal with a flourish and a leaf sprig, stuck straight onto the wall. Write any words you like."))), Lit(ref _sh[67], _ln[67], ((V)("qBrass19")), ((V)("Sparkling brass")), ((V)("Thick cut-brass script letters standing off the wall, with little sparkles running along them. Write any words you like."))), Lit(ref _sh[68], _ln[68], ((V)("qNeon19")), ((V)("Glowing neon")), ((V)("Pink neon script on a clear acrylic panel with chrome standoffs. It lights up the wall and flickers now and then. Write any words you like."))), Lit(ref _sh[69], _ln[69], ((V)("crack")), ((V)("Drifting clouds")), ((V)("A cracked single-pane window with chipped paint and a taped crack. The bent plastic blinds are missing a slat and the bottom rail hangs crooked."))), Lit(ref _sh[70], _ln[70], ((V)("hung")), ((V)("Swaying trees")), ((V)("A white double-hung window with a brass sash lock and a cotton roman shade, looking out on a sunny garden."))), Lit(ref _sh[71], _ln[71], ((V)("bay")), ((V)("Swaying drapes")), ((V)("A floor-to-ceiling bay window with three glass walls, a sunny wood floor and long linen drapes on a brass rod."))), Lit(ref _sh[72], _ln[72], ((V)("tint")), ((V)("Smart tint")), ((V)("A panoramic black-steel window wall over the hills and the city. The smart tint slowly rolls down the glass and back up."))), Lit(ref _sh[73], _ln[73], ((V)("holo")), ((V)("Changing weather")), ((V)("A frameless holographic panorama of a future skyline that changes weather on its own: sunshine, rain, a starry night and snow.")))), ref _ic708[95]);
edit18_78 = GetC(RD_8, "edit", ref _ic708[96]);
SetC(RD_8, "edit", Fn((V _arrowThis2045, int _argc2038, V rows_2044, V _a2041, V _a2042, V _a2043, V[] _rest2039) => {
MC[] _mc2055 = _mc;
return InvokeC(Call(edit18_78, V.Undef, rows_2044), "map", ref _mc2055[133], Fn((V _arrowThis2053, int _argc2046, V r_2052, V _a2049, V _a2050, V _a2051, V[] _rest2047) => {
IC[] _ic2054 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET19", ref _ic2054[99]), GetC(r_2052, "id", ref _ic2054[100]))) ? Object_assign(NewObj(0).V, r_2052, GetK(GetC(RD_8, "SET19", ref _ic2054[97]), GetC(r_2052, "id", ref _ic2054[98]))) : r_2052);
}, 1, "", true));
}, 1, "", true), ref _ic708[101]);
SetC(RD_8, "H19", Lit(ref _sh[75], _ln[75], DEF19_43, WIN19_74, winArt_76), ref _ic708[102]);
SetC(RD_8, "PLUS19", ((V)(1D)), ref _ic708[103]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
