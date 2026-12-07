// dj-crew.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_dj_crew_js
    {
        static System.Text.RegularExpressions.Regex RX0;

        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("<metadata>[\\s\\S]*?<\\/metadata>", "");
_ic = NewIC(70);
_mc = NewMC(21);
_sh = new Shape[10];
_ln = new string[][] {
new string[] { "ey", "ex", "er", "cy", "hw", "ht", "my", "nk", "sy", "sx", "c", "bean" },
new string[] { "ey", "ex", "er", "cy", "hw", "ht", "my", "sy", "sx", "c" },
new string[] { "ey", "ex", "er", "cy", "hw", "ht", "my", "sy", "sx", "clip", "c" },
new string[] { "ey", "ex", "er", "cy", "hw", "ht", "my", "sy", "sx", "clip", "c", "flip" },
new string[] { "ey", "ex", "er", "cy", "hw", "ht", "my", "sy", "sx", "c" },
new string[] { "ey", "ex", "er", "cy", "hw", "ht", "my", "sy", "sx", "clip", "c" },
new string[] { "ey", "ex", "er", "cy", "hw", "ht", "my", "nk", "sy", "sx", "clip", "c" },
new string[] { "ey", "ex", "er", "cy", "hw", "ht", "my", "sy", "sx", "c" },
new string[] { "mittens", "mochi", "boba", "pip", "kiwi", "floof", "gumdrop", "mallow" },
new string[] { "ey", "ex", "er", "cy", "hw", "ht", "my", "sy", "sx", "c" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic154 = _ic;
V f1_8 = default;
double BEAT_9 = 0;
V A_10 = default;
V GEN_11 = default;
V RAW_12 = default;
V OUT_13 = default;
V SUBS_14 = default;
V load_15 = default;
V spl_16 = default;
V atr_17 = default;
V rects_18 = default;
V arm_19 = default;
V build_20 = default;
if (_self1.IsNullish) _self1 = GlobalV;
arm_19 = Fn((V _self21, int _argc22, V q_28, V R_29, V P_30, V tk_31, V[] _rest23) => {
MC[] _mc61 = _mc;
IC[] _ic47 = _ic;
V c_33 = default;
double dx_34 = 0;
double dy_35 = 0;
V L_36 = default;
double ux_37 = 0;
double uy_38 = 0;
double nx_39 = 0;
double ny_40 = 0;
double sg_41 = 0;
V d_42 = default;
double hx_43 = 0;
double hy_44 = 0;
double pr_45 = 0;
JsStrBuf s_46 = null;
V kind_32 = default;
if (_self21.IsNullish) _self21 = GlobalV;
kind_32 = (_argc22 > 4 ? _rest23[0] : V.Undef);
c_33 = GetC(q_28, "c", ref _ic47[0]);
dx_34 = (ToNum(GetI(P_30, 0)) - ToNum(GetI(R_29, 0)));
dy_35 = (ToNum(GetI(P_30, 1)) - ToNum(GetI(R_29, 1)));
L_36 = (((V)(Hypot(dx_34, dy_35))) is var _t48 && Truthy(_t48) ? _t48 : ((V)(1D)));
ux_37 = (dx_34 / ToNum(L_36));
uy_38 = (dy_35 / ToNum(L_36));
nx_39 = (-uy_38);
ny_40 = ux_37;
sg_41 = (((nx_39 + ny_40) < 0D) ? 1D : (-1D));
d_42 = ((V)(JsStrBuf.Begin().S("M").V(Call(f1_8, V.Undef, GetI(R_29, 0))).S(" ").V(Call(f1_8, V.Undef, GetI(R_29, 1))).S("L").V(Call(f1_8, V.Undef, GetI(P_30, 0))).S(" ").V(Call(f1_8, V.Undef, GetI(P_30, 1))).End()));
hx_43 = (((nx_39 * sg_41) * ToNum(tk_31)) * 0.2);
hy_44 = (((ny_40 * sg_41) * ToNum(tk_31)) * 0.2);
pr_45 = (ToNum(tk_31) * (Truthy(GetC(q_28, "flip", ref _ic47[1])) ? 0.55 : 0.66));
s_46 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"").V(d_42).S("\" stroke=\"").V(GetI(c_33, 2)).S("\" stroke-width=\"").V(Call(f1_8, V.Undef, Add(tk_31, ((V)(1.2))))).S("\" stroke-linecap=\"round\" fill=\"none\"/><path d=\"").V(d_42).S("\" stroke=\"url(#djAg)\" stroke-width=\"").V(Call(f1_8, V.Undef, tk_31)).S("\" stroke-linecap=\"round\" fill=\"none\"/>").S("<path d=\"M").V(Call(f1_8, V.Undef, Add(Add(GetI(R_29, 0), ((V)(hx_43))), ((V)((ux_37 * 2D)))))).S(" ").V(Call(f1_8, V.Undef, Add(Add(GetI(R_29, 1), ((V)(hy_44))), ((V)((uy_38 * 2D)))))).S("L").V(Call(f1_8, V.Undef, ((V)((ToNum(Add(GetI(P_30, 0), ((V)(hx_43)))) - (ux_37 * pr_45)))))).S(" ").V(Call(f1_8, V.Undef, ((V)((ToNum(Add(GetI(P_30, 1), ((V)(hy_44)))) - (uy_38 * pr_45)))))).S("\" stroke=\"").V(GetI(c_33, 0)).S("\" stroke-width=\"").V(Call(f1_8, V.Undef, ((V)((ToNum(tk_31) * 0.32))))).S("\" stroke-linecap=\"round\" opacity=\"0.7\" fill=\"none\"/>").End());
s_46.S("<circle cx=\"").V(Call(f1_8, V.Undef, GetI(P_30, 0))).S("\" cy=\"").V(Call(f1_8, V.Undef, GetI(P_30, 1))).S("\" r=\"").V(Call(f1_8, V.Undef, ((V)(pr_45)))).S("\" fill=\"url(#djPw)\" stroke=\"").V(GetI(c_33, 2)).S("\" stroke-width=\"0.6\"/><ellipse cx=\"").V(Call(f1_8, V.Undef, ((V)((ToNum(GetI(P_30, 0)) - (pr_45 * 0.32)))))).S("\" cy=\"").V(Call(f1_8, V.Undef, ((V)((ToNum(GetI(P_30, 1)) - (pr_45 * 0.38)))))).S("\" rx=\"").V(Call(f1_8, V.Undef, ((V)((pr_45 * 0.34))))).S("\" ry=\"").V(Call(f1_8, V.Undef, ((V)((pr_45 * 0.22))))).S("\" fill=\"#ffffff\" opacity=\"0.55\"/>");
if (!(Truthy(GetC(q_28, "flip", ref _ic47[2])))) {
double ax_49 = 0;
double ay_50 = 0;
ax_49 = (SEqS(kind_32, "fist") ? ux_37 : ((-nx_39) * sg_41));
ay_50 = (SEqS(kind_32, "fist") ? uy_38 : ((-ny_40) * sg_41));
InvokeC(Arr(((V)((-1D))), ((V)(0D)), ((V)(1D))), "forEach", ref _mc61[0], Fn((V _arrowThis58, int _argc51, V i_57, V _a54, V _a55, V _a56, V[] _rest52) => {
V bx_59 = default;
V by_60 = default;
bx_59 = Add(Add(GetI(P_30, 0), ((V)(((ax_49 * pr_45) * 0.55)))), ((V)(((((-ay_50) * ToNum(i_57)) * pr_45) * 0.36))));
by_60 = Add(Add(GetI(P_30, 1), ((V)(((ay_50 * pr_45) * 0.55)))), ((V)((((ax_49 * ToNum(i_57)) * pr_45) * 0.36))));
s_46.S("<path d=\"M").V(Call(f1_8, V.Undef, ((V)((ToNum(bx_59) - ((ax_49 * pr_45) * 0.32)))))).S(" ").V(Call(f1_8, V.Undef, ((V)((ToNum(by_60) - ((ay_50 * pr_45) * 0.32)))))).S("L").V(Call(f1_8, V.Undef, bx_59)).S(" ").V(Call(f1_8, V.Undef, by_60)).S("\" stroke=\"").V(GetI(c_33, 2)).S("\" stroke-width=\"0.55\" stroke-linecap=\"round\" opacity=\"0.7\"/>");
return default;
}, 1, "", true));
if (Truthy((GetC(q_28, "bean", ref _ic47[3]) is var _t62 && !Truthy(_t62) ? _t62 : (!SEqS(kind_32, "fist") ? V.True : V.False)))) {
s_46.S("<ellipse cx=\"").V(Call(f1_8, V.Undef, ((V)((ToNum(GetI(P_30, 0)) - ((ax_49 * pr_45) * 0.1)))))).S("\" cy=\"").V(Call(f1_8, V.Undef, ((V)((ToNum(GetI(P_30, 1)) - ((ay_50 * pr_45) * 0.1)))))).S("\" rx=\"").V(Call(f1_8, V.Undef, ((V)((pr_45 * 0.3))))).S("\" ry=\"").V(Call(f1_8, V.Undef, ((V)((pr_45 * 0.24))))).S("\" fill=\"").V(GetC(q_28, "bean", ref _ic47[4])).S("\" opacity=\"0.8\"/>");
}
}
return ((V)(s_46.Str));
return default;
}, 5, "arm", false);
build_20 = Fn((V _self63, int _argc64, V k_70, V raw_71, V _a68, V _a69, V[] _rest65) => {
MC[] _mc143 = _mc;
IC[] _ic107 = _ic;
V q_72 = default;
V c_73 = default;
V er_74 = default;
double xL_75 = 0;
V xR_76 = default;
double ch_77 = 0;
double cw_78 = 0;
JsStrBuf defs_79 = null;
V neck_80 = default;
double yT_81 = 0;
double y0_82 = 0;
double yc_83 = 0;
V band_84 = default;
JsStrBuf hs_85 = null;
V cup_86 = default;
double lw_87 = 0;
double lh_88 = 0;
V lens_89 = default;
double lx_90 = 0;
V rx_91 = default;
double tY_92 = 0;
JsStrBuf sh_93 = null;
JsStrBuf mo_94 = null;
double tk_95 = 0;
V R1_96 = default;
V P1_97 = default;
V R2_98 = default;
V P2_99 = default;
V pump_100 = default;
V hold_101 = default;
V use_102 = default;
V nod_103 = default;
V body_104 = default;
V svg_105 = default;
if (_self63.IsNullish) _self63 = GlobalV;
q_72 = (GetK(A_10, k_70) is var _t106 && Truthy(_t106) ? _t106 : GEN_11);
c_73 = GetC(q_72, "c", ref _ic107[5]);
er_74 = GetC(q_72, "er", ref _ic107[6]);
xL_75 = (50D - ToNum(GetC(q_72, "hw", ref _ic107[7])));
xR_76 = Add(((V)(50D)), GetC(q_72, "hw", ref _ic107[8]));
ch_77 = (ToNum(er_74) * 1.65);
cw_78 = (ToNum(er_74) * 1.25);
defs_79 = JsStrBuf.Local(JsStrBuf.Begin().S("<g id=\"djC\">").V(raw_71).S("</g>").S("<linearGradient id=\"djAg\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"").V(GetI(c_73, 0)).S("\"/><stop offset=\"0.55\" stop-color=\"").V(GetI(c_73, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(c_73, 2)).S("\"/></linearGradient>").S("<radialGradient id=\"djPw\" cx=\"36%\" cy=\"32%\" r=\"72%\"><stop offset=\"0\" stop-color=\"").V(GetI(c_73, 0)).S("\"/><stop offset=\"0.6\" stop-color=\"").V(GetI(c_73, 1)).S("\"/><stop offset=\"1\" stop-color=\"").V(GetI(c_73, 2)).S("\"/></radialGradient>").S("<radialGradient id=\"djCup\" cx=\"34%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#5a5e6c\"/><stop offset=\"0.5\" stop-color=\"#26272f\"/><stop offset=\"1\" stop-color=\"#0c0c10\"/></radialGradient>").S("<linearGradient id=\"djBand\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#4a4d5a\"/><stop offset=\"0.5\" stop-color=\"#1d1e25\"/><stop offset=\"1\" stop-color=\"#0c0c10\"/></linearGradient>").S("<linearGradient id=\"djLens\" x1=\"0\" y1=\"0\" x2=\"0.3\" y2=\"1\"><stop offset=\"0\" stop-color=\"#3a3350\"/><stop offset=\"0.55\" stop-color=\"#14121c\"/><stop offset=\"1\" stop-color=\"#050508\"/></linearGradient>").S("<linearGradient id=\"djGold\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0b8\"/><stop offset=\"0.5\" stop-color=\"#e2b14a\"/><stop offset=\"1\" stop-color=\"#9a6a1a\"/></linearGradient>").S("<filter id=\"djGl\" x=\"-60%\" y=\"-60%\" width=\"220%\" height=\"220%\"><feGaussianBlur stdDeviation=\"0.9\"/></filter>").End());
neck_80 = (!GetC(q_72, "nk", ref _ic107[9]).IsNullish ? V.True : V.False);
if (Truthy(neck_80)) {
defs_79.S("<clipPath id=\"djBc\" clipPathUnits=\"userSpaceOnUse\">").V(Call(rects_18, V.Undef, q_72, ((V)((ToNum(GetC(q_72, "nk", ref _ic107[10])) - 1D))), ((V)(110D)))).S("</clipPath><clipPath id=\"djHc\" clipPathUnits=\"userSpaceOnUse\">").V(Call(rects_18, V.Undef, q_72, ((V)((-10D))), Add(GetC(q_72, "nk", ref _ic107[11]), ((V)(3D))))).S("</clipPath>");
} else {
if (Truthy(GetC(q_72, "clip", ref _ic107[12]))) {
defs_79.S("<clipPath id=\"djBc\" clipPathUnits=\"userSpaceOnUse\">").V(Call(rects_18, V.Undef, q_72, ((V)((-10D))), ((V)(110D)))).S("</clipPath>");
}
}
yT_81 = (ToNum(GetC(q_72, "ht", ref _ic107[13])) - 3.2);
y0_82 = (ToNum(GetC(q_72, "cy", ref _ic107[14])) - (ch_77 * 0.9));
yc_83 = (((4D * yT_81) - y0_82) / 3D);
band_84 = ((V)(JsStrBuf.Begin().S("M").V(Call(f1_8, V.Undef, ((V)(xL_75)))).S(" ").V(Call(f1_8, V.Undef, ((V)(y0_82)))).S("C").V(Call(f1_8, V.Undef, ((V)((xL_75 - 1D))))).S(" ").V(Call(f1_8, V.Undef, ((V)(yc_83)))).S(" ").V(Call(f1_8, V.Undef, Add(xR_76, ((V)(1D))))).S(" ").V(Call(f1_8, V.Undef, ((V)(yc_83)))).S(" ").V(Call(f1_8, V.Undef, xR_76)).S(" ").V(Call(f1_8, V.Undef, ((V)(y0_82)))).End()));
hs_85 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(band_84).S("\" fill=\"none\" stroke=\"#0c0c10\" stroke-width=\"5.6\" stroke-linecap=\"round\"/><path d=\"").V(band_84).S("\" fill=\"none\" stroke=\"url(#djBand)\" stroke-width=\"4.4\" stroke-linecap=\"round\"/>").S("<path d=\"").V(band_84).S("\" fill=\"none\" stroke=\"#6a6e7c\" stroke-width=\"0.7\" stroke-linecap=\"round\" stroke-dasharray=\"1.4 1.2\" opacity=\"0.8\" transform=\"translate(0 -0.9)\"/>").S("<path d=\"").V(band_84).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.9\" stroke-linecap=\"round\" pathLength=\"100\" stroke-dasharray=\"0 22 56 22\" opacity=\"0.3\" transform=\"translate(0 -1.3)\"/>").End());
cup_86 = Fn((V _arrowThis116, int _argc108, V x_114, V side_115, V _a112, V _a113, V[] _rest109) => {
IC[] _ic119 = _ic;
V cx_117 = default;
V s_118 = default;
cx_117 = Add(x_114, ((V)((ToNum(side_115) * 1.2))));
s_118 = ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_8, V.Undef, ((V)((ToNum(x_114) - (ToNum(side_115) * 0.6)))))).S(" ").V(Call(f1_8, V.Undef, ((V)((y0_82 - 1.6))))).S("V").V(Call(f1_8, V.Undef, ((V)((ToNum(GetC(q_72, "cy", ref _ic119[15])) - (ch_77 * 0.55)))))).S("\" stroke=\"#d5dde2\" stroke-width=\"1.6\" stroke-linecap=\"round\"/>").S("<path d=\"M").V(Call(f1_8, V.Undef, ((V)((ToNum(cx_117) - (cw_78 * 0.95)))))).S(" ").V(Call(f1_8, V.Undef, ((V)((ToNum(GetC(q_72, "cy", ref _ic119[16])) - (ch_77 * 0.25)))))).S("Q").V(Call(f1_8, V.Undef, ((V)((ToNum(cx_117) - (cw_78 * 0.95)))))).S(" ").V(Call(f1_8, V.Undef, ((V)((ToNum(GetC(q_72, "cy", ref _ic119[17])) - (ch_77 * 1.05)))))).S(" ").V(Call(f1_8, V.Undef, cx_117)).S(" ").V(Call(f1_8, V.Undef, ((V)((ToNum(GetC(q_72, "cy", ref _ic119[18])) - (ch_77 * 1.05)))))).S("Q").V(Call(f1_8, V.Undef, Add(cx_117, ((V)((cw_78 * 0.95)))))).S(" ").V(Call(f1_8, V.Undef, ((V)((ToNum(GetC(q_72, "cy", ref _ic119[19])) - (ch_77 * 1.05)))))).S(" ").V(Call(f1_8, V.Undef, Add(cx_117, ((V)((cw_78 * 0.95)))))).S(" ").V(Call(f1_8, V.Undef, ((V)((ToNum(GetC(q_72, "cy", ref _ic119[20])) - (ch_77 * 0.25)))))).S("\" fill=\"none\" stroke=\"#b9c0c8\" stroke-width=\"0.9\"/>").S("<ellipse cx=\"").V(Call(f1_8, V.Undef, ((V)((ToNum(cx_117) - (ToNum(side_115) * 1.1)))))).S("\" cy=\"").V(Call(f1_8, V.Undef, GetC(q_72, "cy", ref _ic119[21]))).S("\" rx=\"").V(Call(f1_8, V.Undef, ((V)((cw_78 * 0.75))))).S("\" ry=\"").V(Call(f1_8, V.Undef, ((V)((ch_77 * 0.96))))).S("\" fill=\"#141418\"/>").S("<ellipse cx=\"").V(Call(f1_8, V.Undef, cx_117)).S("\" cy=\"").V(Call(f1_8, V.Undef, GetC(q_72, "cy", ref _ic119[22]))).S("\" rx=\"").V(Call(f1_8, V.Undef, ((V)(cw_78)))).S("\" ry=\"").V(Call(f1_8, V.Undef, ((V)(ch_77)))).S("\" fill=\"url(#djCup)\" stroke=\"#07070a\" stroke-width=\"0.7\"/>").S("<ellipse cx=\"").V(Call(f1_8, V.Undef, cx_117)).S("\" cy=\"").V(Call(f1_8, V.Undef, GetC(q_72, "cy", ref _ic119[23]))).S("\" rx=\"").V(Call(f1_8, V.Undef, ((V)((cw_78 * 0.66))))).S("\" ry=\"").V(Call(f1_8, V.Undef, ((V)((ch_77 * 0.66))))).S("\" fill=\"none\" stroke=\"#d5dde2\" stroke-width=\"0.7\"/>").S("<ellipse cx=\"").V(Call(f1_8, V.Undef, cx_117)).S("\" cy=\"").V(Call(f1_8, V.Undef, GetC(q_72, "cy", ref _ic119[24]))).S("\" rx=\"").V(Call(f1_8, V.Undef, ((V)((cw_78 * 0.66))))).S("\" ry=\"").V(Call(f1_8, V.Undef, ((V)((ch_77 * 0.66))))).S("\" fill=\"none\" stroke=\"#3ff0ff\" stroke-width=\"1.6\" filter=\"url(#djGl)\"><animate attributeName=\"opacity\" values=\"1;0.35;1\" dur=\"").N(BEAT_9).S("s\" repeatCount=\"indefinite\"/><animate attributeName=\"stroke\" values=\"#3ff0ff;#ff4fb8;#ffe14f;#3ff0ff\" dur=\"").N((BEAT_9 * 8D)).S("s\" repeatCount=\"indefinite\"/></ellipse>").S("<circle cx=\"").V(Call(f1_8, V.Undef, cx_117)).S("\" cy=\"").V(Call(f1_8, V.Undef, GetC(q_72, "cy", ref _ic119[25]))).S("\" r=\"").V(Call(f1_8, V.Undef, ((V)((ToNum(er_74) * 0.42))))).S("\" fill=\"#202128\" stroke=\"#5a5e6c\" stroke-width=\"0.35\"/><path d=\"M").V(Call(f1_8, V.Undef, ((V)((ToNum(cx_117) - (ToNum(er_74) * 0.2)))))).S(" ").V(Call(f1_8, V.Undef, Add(GetC(q_72, "cy", ref _ic119[26]), ((V)((ToNum(er_74) * 0.18)))))).S("L").V(Call(f1_8, V.Undef, cx_117)).S(" ").V(Call(f1_8, V.Undef, ((V)((ToNum(GetC(q_72, "cy", ref _ic119[27])) - (ToNum(er_74) * 0.26)))))).S("L").V(Call(f1_8, V.Undef, Add(cx_117, ((V)((ToNum(er_74) * 0.2)))))).S(" ").V(Call(f1_8, V.Undef, Add(GetC(q_72, "cy", ref _ic119[28]), ((V)((ToNum(er_74) * 0.18)))))).S("\" fill=\"none\" stroke=\"#e2b14a\" stroke-width=\"0.45\"/>").S("<ellipse cx=\"").V(Call(f1_8, V.Undef, ((V)((ToNum(cx_117) - (cw_78 * 0.35)))))).S("\" cy=\"").V(Call(f1_8, V.Undef, ((V)((ToNum(GetC(q_72, "cy", ref _ic119[29])) - (ch_77 * 0.5)))))).S("\" rx=\"").V(Call(f1_8, V.Undef, ((V)((cw_78 * 0.32))))).S("\" ry=\"").V(Call(f1_8, V.Undef, ((V)((ch_77 * 0.2))))).S("\" fill=\"#ffffff\" opacity=\"0.32\"/>").End()));
return s_118;
return default;
}, 2, "", true);
hs_85.V(Add(Call(cup_86, V.Undef, ((V)(xL_75)), ((V)((-1D)))), Call(cup_86, V.Undef, xR_76, ((V)(1D)))));
lw_87 = (ToNum(er_74) * 3D);
lh_88 = (ToNum(er_74) * 2.1);
lens_89 = Fn((V _arrowThis127, int _argc120, V cx_126, V _a123, V _a124, V _a125, V[] _rest121) => {
IC[] _ic132 = _ic;
double l_128 = 0;
V r_129 = default;
double t_130 = 0;
V b_131 = default;
l_128 = (ToNum(cx_126) - (lw_87 / 2D));
r_129 = Add(cx_126, ((V)((lw_87 / 2D))));
t_130 = (ToNum(GetC(q_72, "ey", ref _ic132[30])) - (lh_88 * 0.45));
b_131 = Add(GetC(q_72, "ey", ref _ic132[31]), ((V)((lh_88 * 0.55))));
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_8, V.Undef, ((V)(l_128)))).S(" ").V(Call(f1_8, V.Undef, ((V)(t_130)))).S("H").V(Call(f1_8, V.Undef, r_129)).S("Q").V(Call(f1_8, V.Undef, Add(r_129, ((V)(0.4))))).S(" ").V(Call(f1_8, V.Undef, b_131)).S(" ").V(Call(f1_8, V.Undef, Add(cx_126, ((V)((lw_87 * 0.18)))))).S(" ").V(Call(f1_8, V.Undef, b_131)).S("H").V(Call(f1_8, V.Undef, ((V)((ToNum(cx_126) - (lw_87 * 0.18)))))).S("Q").V(Call(f1_8, V.Undef, ((V)((l_128 - 0.4))))).S(" ").V(Call(f1_8, V.Undef, b_131)).S(" ").V(Call(f1_8, V.Undef, ((V)(l_128)))).S(" ").V(Call(f1_8, V.Undef, ((V)(t_130)))).S("Z").End()));
return default;
}, 1, "", true);
lx_90 = (50D - ToNum(GetC(q_72, "ex", ref _ic107[32])));
rx_91 = Add(((V)(50D)), GetC(q_72, "ex", ref _ic107[33]));
tY_92 = (ToNum(GetC(q_72, "ey", ref _ic107[34])) - (lh_88 * 0.45));
sh_93 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_8, V.Undef, ((V)((lx_90 - (lw_87 / 2D)))))).S(" ").V(Call(f1_8, V.Undef, ((V)((tY_92 + 0.6))))).S("L").V(Call(f1_8, V.Undef, ((V)((xL_75 + 1.5))))).S(" ").V(Call(f1_8, V.Undef, ((V)((ToNum(GetC(q_72, "cy", ref _ic107[35])) - 0.6))))).S("M").V(Call(f1_8, V.Undef, Add(rx_91, ((V)((lw_87 / 2D)))))).S(" ").V(Call(f1_8, V.Undef, ((V)((tY_92 + 0.6))))).S("L").V(Call(f1_8, V.Undef, ((V)((ToNum(xR_76) - 1.5))))).S(" ").V(Call(f1_8, V.Undef, ((V)((ToNum(GetC(q_72, "cy", ref _ic107[36])) - 0.6))))).S("\" stroke=\"#16161c\" stroke-width=\"1.1\" stroke-linecap=\"round\"/>").End());
InvokeC(Arr(((V)(lx_90)), rx_91), "forEach", ref _mc143[1], Fn((V _arrowThis141, int _argc133, V cx_139, V i_140, V _a137, V _a138, V[] _rest134) => {
IC[] _ic142 = _ic;
sh_93.S("<path d=\"").V(Call(lens_89, V.Undef, cx_139)).S("\" fill=\"url(#djLens)\" stroke=\"url(#djGold)\" stroke-width=\"0.75\"/>").S("<path d=\"M").V(Call(f1_8, V.Undef, ((V)((ToNum(cx_139) - (lw_87 * 0.32)))))).S(" ").V(Call(f1_8, V.Undef, ((V)((tY_92 + (lh_88 * 0.75)))))).S("L").V(Call(f1_8, V.Undef, ((V)((ToNum(cx_139) - (lw_87 * 0.05)))))).S(" ").V(Call(f1_8, V.Undef, ((V)((tY_92 + 0.5))))).S("L").V(Call(f1_8, V.Undef, Add(cx_139, ((V)((lw_87 * 0.12)))))).S(" ").V(Call(f1_8, V.Undef, ((V)((tY_92 + 0.5))))).S("L").V(Call(f1_8, V.Undef, ((V)((ToNum(cx_139) - (lw_87 * 0.16)))))).S(" ").V(Call(f1_8, V.Undef, ((V)((tY_92 + (lh_88 * 0.82)))))).S("Z\" fill=\"#ffffff\" opacity=\"0.28\"/>").S("<ellipse cx=\"").V(Call(f1_8, V.Undef, Add(cx_139, ((V)((lw_87 * 0.22)))))).S("\" cy=\"").V(Call(f1_8, V.Undef, Add(GetC(q_72, "ey", ref _ic142[37]), ((V)((lh_88 * 0.2)))))).S("\" rx=\"").V(Call(f1_8, V.Undef, ((V)((lw_87 * 0.13))))).S("\" ry=\"").V(Call(f1_8, V.Undef, ((V)((lh_88 * 0.1))))).S("\" fill=\"#3ff0ff\" opacity=\"0.6\"><animate attributeName=\"fill\" values=\"#3ff0ff;#ff4fb8;#ffe14f;#3ff0ff\" dur=\"").N((BEAT_9 * 8D)).S("s\" begin=\"").N((((-ToNum(i_140)) * BEAT_9) * 2D)).S("s\" repeatCount=\"indefinite\"/></ellipse>");
return default;
}, 2, "", true));
sh_93.S("<path d=\"M").V(Call(f1_8, V.Undef, ((V)(((lx_90 - (lw_87 / 2D)) - 0.4))))).S(" ").V(Call(f1_8, V.Undef, ((V)(tY_92)))).S("H").V(Call(f1_8, V.Undef, Add(Add(rx_91, ((V)((lw_87 / 2D)))), ((V)(0.4))))).S("\" stroke=\"url(#djGold)\" stroke-width=\"1.5\" stroke-linecap=\"round\"/><path d=\"M").V(Call(f1_8, V.Undef, ((V)((lx_90 + (lw_87 / 2D)))))).S(" ").V(Call(f1_8, V.Undef, ((V)((tY_92 + 1.2))))).S("Q50 ").V(Call(f1_8, V.Undef, ((V)((tY_92 - 0.6))))).S(" ").V(Call(f1_8, V.Undef, ((V)((ToNum(rx_91) - (lw_87 / 2D)))))).S(" ").V(Call(f1_8, V.Undef, ((V)((tY_92 + 1.2))))).S("\" fill=\"none\" stroke=\"url(#djGold)\" stroke-width=\"0.9\"/>");
mo_94 = JsStrBuf.Local("");
if (!GetC(q_72, "my", ref _ic107[38]).IsNullish) {
double w_144 = 0;
V my_145 = default;
w_144 = (ToNum(er_74) * 0.78);
my_145 = GetC(q_72, "my", ref _ic107[39]);
mo_94.Set(JsStrBuf.Begin().S("<g transform=\"translate(50 ").V(Call(f1_8, V.Undef, ((V)((ToNum(my_145) - 1D))))).S(")\"><g>").V(Call(atr_17, V.Undef, ((V)("scale")), ((V)("1 1;1 0.72;1 1")), ((V)("0;0.5;1")), ((V)(BEAT_9)))).S("<path d=\"M").V(Call(f1_8, V.Undef, ((V)((-w_144))))).S(" 0Q0 ").V(Call(f1_8, V.Undef, ((V)((w_144 * 1.55))))).S(" ").V(Call(f1_8, V.Undef, ((V)(w_144)))).S(" 0Q0 ").V(Call(f1_8, V.Undef, ((V)((w_144 * 0.28))))).S(" ").V(Call(f1_8, V.Undef, ((V)((-w_144))))).S(" 0Z\" fill=\"#5c1f30\" stroke=\"#3a1420\" stroke-width=\"0.35\"/>").S("<ellipse cx=\"0\" cy=\"").V(Call(f1_8, V.Undef, ((V)((w_144 * 0.68))))).S("\" rx=\"").V(Call(f1_8, V.Undef, ((V)((w_144 * 0.5))))).S("\" ry=\"").V(Call(f1_8, V.Undef, ((V)((w_144 * 0.28))))).S("\" fill=\"#ff7f9a\"/></g></g>").End());
}
tk_95 = (Truthy(GetC(q_72, "flip", ref _ic107[40])) ? 8.4 : 9.6);
R1_96 = Arr(((V)((50D - (ToNum(GetC(q_72, "sx", ref _ic107[41])) * 0.78)))), ((V)((ToNum(GetC(q_72, "sy", ref _ic107[42])) - 6D))));
P1_97 = Arr(((V)((xL_75 - 4.5))), Add(GetC(q_72, "ht", ref _ic107[43]), ((V)(3D))));
R2_98 = Arr(Add(((V)(50D)), GetC(q_72, "sx", ref _ic107[44])), GetC(q_72, "sy", ref _ic107[45]));
P2_99 = Arr(Add(xR_76, ((V)(2.6))), Add(GetC(q_72, "cy", ref _ic107[46]), ((V)((ch_77 * 0.45)))));
pump_100 = ((V)(JsStrBuf.Begin().S("<g>").V(Call(atr_17, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().S("0 ").V(Call(f1_8, V.Undef, GetI(R1_96, 0))).S(" ").V(Call(f1_8, V.Undef, GetI(R1_96, 1))).S(";9 ").V(Call(f1_8, V.Undef, GetI(R1_96, 0))).S(" ").V(Call(f1_8, V.Undef, GetI(R1_96, 1))).S(";0 ").V(Call(f1_8, V.Undef, GetI(R1_96, 0))).S(" ").V(Call(f1_8, V.Undef, GetI(R1_96, 1))).End())), ((V)("0;0.32;1")), ((V)(BEAT_9)))).V(Call(arm_19, V.Undef, q_72, R1_96, P1_97, ((V)(tk_95)), ((V)("fist")))).S("</g>").End()));
hold_101 = Call(arm_19, V.Undef, q_72, R2_98, P2_99, ((V)(tk_95)), ((V)("cup")));
use_102 = Fn((V _arrowThis153, int _argc146, V cp_152, V _a149, V _a150, V _a151, V[] _rest147) => {
return ((V)(string.Concat("<use href=\"#djC\"", (Truthy(cp_152) ? JsStrBuf.Begin().S(" clip-path=\"url(#").V(cp_152).S(")\"").End() : ""), "/>")));
}, 1, "", true);
nod_103 = ((V)((Truthy(neck_80) ? JsStrBuf.Begin().S("<g>").V(Call(atr_17, V.Undef, ((V)("translate")), ((V)("0 0;0 2;0 0")), ((V)("0;0.45;1")), ((V)(BEAT_9)), ((V)(" begin=\"-0.06s\"")))).S("<g>").V(Call(atr_17, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().S("0 50 ").V(GetC(q_72, "nk", ref _ic107[47])).S(";-3 50 ").V(GetC(q_72, "nk", ref _ic107[48])).S(";0 50 ").V(GetC(q_72, "nk", ref _ic107[49])).S(";3 50 ").V(GetC(q_72, "nk", ref _ic107[50])).S(";0 50 ").V(GetC(q_72, "nk", ref _ic107[51])).End())), ((V)("0;0.25;0.5;0.75;1")), ((V)((BEAT_9 * 4D))))).End() : "<g><g>")));
body_104 = Add(pump_100, (Truthy(neck_80) ? Call(use_102, V.Undef, ((V)("djBc"))) : Call(use_102, V.Undef, ((V)((Truthy(GetC(q_72, "clip", ref _ic107[52])) ? "djBc" : ""))))));
body_104 = ((V)(JsStrBuf.Begin().V(body_104).V(Add(nod_103, (Truthy(neck_80) ? Call(use_102, V.Undef, ((V)("djHc"))) : ((V)(""))))).S(mo_94.Str).S(hs_85.Str).S(sh_93.Str).V(hold_101).S("</g></g>").End()));
svg_105 = ((V)(JsStrBuf.Begin().S("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"-10 -10 120 120\" width=\"240\" height=\"240\"><defs>").S(defs_79.Str).S("</defs>").S("<g transform=\"translate(50 96)\"><g>").V(Call(atr_17, V.Undef, ((V)("scale")), ((V)("1 1;1.025 0.965;1 1")), ((V)("0;0.4;1")), ((V)(BEAT_9)))).S("<g>").V(Call(atr_17, V.Undef, ((V)("rotate")), ((V)("0;-2.5;0;2.5;0")), ((V)("0;0.25;0.5;0.75;1")), ((V)((BEAT_9 * 4D))))).S("<g transform=\"translate(-50 -96)\">").V(body_104).S("</g></g></g></g></svg>").End()));
return ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic107[53]), V.Undef, svg_105)).End()));
return default;
}, 2, "build", false);
if (Truthy(GetC(GV("window", ref _ic154[54]), "DJCrew", ref _ic154[55]))) {
return default;
}
f1_8 = Fn((V _arrowThis162, int _argc155, V n_161, V _a158, V _a159, V _a160, V[] _rest156) => {
MC[] _mc163 = _mc;
return InvokeC(((V)((Round((ToNum(n_161) * 10D)) / 10D))), "toString", ref _mc163[2]);
}, 1, "", true);
BEAT_9 = 0.5;
A_10 = Lit(ref _sh[8], _ln[8], Lit(ref _sh[0], _ln[0], ((V)(47D)), ((V)(12D)), ((V)(5.4)), ((V)(46D)), ((V)(29.5)), ((V)(16D)), ((V)(58D)), ((V)(65D)), ((V)(69D)), ((V)(23D)), Arr(((V)("#ffd9a8")), ((V)("#eba45e")), ((V)("#a35a24"))), ((V)("#ff9fb0"))), Lit(ref _sh[1], _ln[1], ((V)(62D)), ((V)(10D)), ((V)(4.6)), ((V)(58D)), ((V)(34.5)), ((V)(36D)), ((V)(69D)), ((V)(71D)), ((V)(36D)), Arr(((V)("#ffffff")), ((V)("#f3e9ef")), ((V)("#c4b0bd")))), Lit(ref _sh[2], _ln[2], ((V)(50D)), ((V)(10D)), ((V)(4.6)), ((V)(46D)), ((V)(26.5)), ((V)(28D)), ((V)(56D)), ((V)(59D)), ((V)(25D)), Arr(((V)(40D)), ((V)(23.6)), ((V)(76.4))), Arr(((V)("#fff4e4")), ((V)("#efd2a8")), ((V)("#b48656")))), Lit(ref _sh[3], _ln[3], ((V)(47D)), ((V)(9D)), ((V)(4.8)), ((V)(44D)), ((V)(31.5)), ((V)(16D)), V.Null, ((V)(57D)), ((V)(30D)), Arr(((V)(50D)), ((V)(18.6)), ((V)(81.4))), Arr(((V)("#7484ad")), ((V)("#3e4c78")), ((V)("#1f2740"))), ((V)(1D))), Lit(ref _sh[4], _ln[4], ((V)(50D)), ((V)(10D)), ((V)(4.6)), ((V)(46D)), ((V)(34.5)), ((V)(23D)), ((V)(57D)), ((V)(62D)), ((V)(35D)), Arr(((V)("#b08a5e")), ((V)("#8a6038")), ((V)("#553a1e")))), Lit(ref _sh[5], _ln[5], ((V)(53D)), ((V)(9D)), ((V)(4.6)), ((V)(49D)), ((V)(32D)), ((V)(24D)), ((V)(60D)), ((V)(64D)), ((V)(30D)), Arr(((V)(57D)), ((V)(17.5)), ((V)(82.5))), Arr(((V)("#ffffff")), ((V)("#e3e6f4")), ((V)("#a3a9cb")))), Lit(ref _sh[6], _ln[6], ((V)(40D)), ((V)(9D)), ((V)(4.5)), ((V)(39D)), ((V)(24.5)), ((V)(16D)), ((V)(49.5)), ((V)(62D)), ((V)(60D)), ((V)(19D)), Arr(((V)(55D)), ((V)(28.6)), ((V)(71.4))), Arr(((V)("#ff9aa6")), ((V)("#f04a5e")), ((V)("#a81e34")))), Lit(ref _sh[7], _ln[7], ((V)(62D)), ((V)(10D)), ((V)(4.6)), ((V)(58D)), ((V)(37.5)), ((V)(32D)), ((V)(69D)), ((V)(71D)), ((V)(37D)), Arr(((V)("#fff4f7")), ((V)("#f6d3de")), ((V)("#c4919f")))));
GEN_11 = Lit(ref _sh[9], _ln[9], ((V)(48D)), ((V)(11D)), ((V)(5D)), ((V)(46D)), ((V)(30D)), ((V)(18D)), ((V)(57D)), ((V)(66D)), ((V)(28D)), Arr(((V)("#ffffff")), ((V)("#dcdcdc")), ((V)("#9a9a9a"))));
RAW_12 = NewObj(0).V;
OUT_13 = NewObj(0).V;
SUBS_14 = New(GV("Set", ref _ic154[56]));
load_15 = Fn((V _arrowThis171, int _argc164, V k_170, V _a167, V _a168, V _a169, V[] _rest165) => {
MC[] _mc211 = _mc;
IC[] _ic208 = _ic;
if (!SEq(GetK(RAW_12, k_170), V.Undef)) {
return default;
}
SetK(RAW_12, k_170, V.Null);
InvokeC(InvokeC(InvokeC(Call(GV("fetch", ref _ic208[64]), V.Undef, ((V)(JsStrBuf.Begin().V((GetC(GV("window", ref _ic208[62]), "DJ_BASE", ref _ic208[63]) is var _t210 && Truthy(_t210) ? _t210 : ((V)("")))).S("export/tripo/").V(k_170).S("/").V(k_170).S("-front.svg").End()))), "then", ref _mc211[11], Fn((V _arrowThis205, int _argc198, V r_204, V _a201, V _a202, V _a203, V[] _rest199) => {
MC[] _mc206 = _mc;
IC[] _ic207 = _ic;
return (Truthy(GetC(r_204, "ok", ref _ic207[59])) ? InvokeC(r_204, "text", ref _mc206[9]) : InvokeC(GV("Promise", ref _ic207[58]), "reject", ref _mc206[10], GetC(r_204, "status", ref _ic207[57])));
}, 1, "", true)), "then", ref _mc211[12], Fn((V _arrowThis186, int _argc179, V t_185, V _a182, V _a183, V _a184, V[] _rest180) => {
MC[] _mc189 = _mc;
V a_187 = default;
V b_188 = default;
t_185 = InvokeC(t_185, "replace", ref _mc189[3], NewRegExp(RX0, "<metadata>[\\s\\S]*?<\\/metadata>", ""), ((V)("")));
a_187 = Add(InvokeC(t_185, "indexOf", ref _mc189[5], ((V)(">")), InvokeC(t_185, "indexOf", ref _mc189[4], ((V)("<svg")))), ((V)(1D)));
b_188 = InvokeC(t_185, "lastIndexOf", ref _mc189[6], ((V)("</svg>")));
SetK(RAW_12, k_170, InvokeC(t_185, "slice", ref _mc189[7], a_187, b_188));
InvokeC(SUBS_14, "forEach", ref _mc189[8], Fn((V _arrowThis197, int _argc190, V fn_196, V _a193, V _a194, V _a195, V[] _rest191) => {
return Call(fn_196, V.Undef, k_170);
}, 1, "", true));
return default;
}, 1, "", true)), "catch", ref _mc211[13], Fn((V _arrowThis178, int _argc172, V _a174, V _a175, V _a176, V _a177, V[] _rest173) => {
SetK(RAW_12, k_170, ((V)("")));
return default;
}, 0, "", true));
return default;
}, 1, "", true);
spl_16 = Fn((V _arrowThis222, int _argc212, V vals_218, V kt_219, V d_220, V extra_221, V[] _rest213) => {
MC[] _mc230 = _mc;
return ((V)(JsStrBuf.Begin().S(" values=\"").V(vals_218).S("\" keyTimes=\"").V(kt_219).S("\" calcMode=\"spline\" keySplines=\"").V(InvokeC(InvokeC(InvokeC(InvokeC(kt_219, "split", ref _mc230[14], ((V)(";"))), "slice", ref _mc230[15], ((V)(1D))), "map", ref _mc230[16], Fn((V _arrowThis229, int _argc223, V _a225, V _a226, V _a227, V _a228, V[] _rest224) => {
return ((V)("0.45 0 0.55 1"));
}, 0, "", true)), "join", ref _mc230[17], ((V)(";")))).S("\" dur=\"").V(d_220).S("s\" repeatCount=\"indefinite\"").V((extra_221 is var _t231 && Truthy(_t231) ? _t231 : ((V)("")))).End()));
}, 4, "", true);
atr_17 = Fn((V _arrowThis243, int _argc232, V type_238, V vals_239, V kt_240, V d_241, V[] _rest233) => {
V extra_242 = default;
extra_242 = (_argc232 > 4 ? _rest233[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"").V(type_238).S("\"").V(Call(spl_16, V.Undef, vals_239, kt_240, d_241, extra_242)).S("/>").End()));
}, 5, "", true);
rects_18 = Fn((V _arrowThis253, int _argc244, V q_250, V yA_251, V yB_252, V _a249, V[] _rest245) => {
IC[] _ic269 = _ic;
V r_254 = default;
V cy_255 = default;
V x0_256 = default;
V x1_257 = default;
r_254 = Fn((V _arrowThis268, int _argc258, V x_264, V y_265, V w_266, V h_267, V[] _rest259) => {
return ((V)((GtN(h_267, 0D) ? JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_8, V.Undef, x_264)).S("\" y=\"").V(Call(f1_8, V.Undef, y_265)).S("\" width=\"").V(Call(f1_8, V.Undef, w_266)).S("\" height=\"").V(Call(f1_8, V.Undef, h_267)).S("\"/>").End() : "")));
}, 4, "", true);
if (!(Truthy(GetC(q_250, "clip", ref _ic269[65])))) {
return Call(r_254, V.Undef, ((V)((-10D))), yA_251, ((V)(120D)), ((V)((ToNum(yB_252) - ToNum(yA_251)))));
}
{ V _t270 = GetC(q_250, "clip", ref _ic269[66]);
{ V _t271 = ListOf(_t270);
{ V _t272 = GetIdx(_t271, 0D);
cy_255 = _t272; }
{ V _t273 = GetIdx(_t271, 1D);
x0_256 = _t273; }
{ V _t274 = GetIdx(_t271, 2D);
x1_257 = _t274; }
} }
return Add(Call(r_254, V.Undef, ((V)((-10D))), yA_251, ((V)(120D)), ((V)((Min(ToNum(yB_252), ToNum(cy_255)) - ToNum(yA_251))))), Call(r_254, V.Undef, x0_256, ((V)(Max(ToNum(yA_251), ToNum(cy_255)))), ((V)((ToNum(x1_257) - ToNum(x0_256)))), ((V)((ToNum(yB_252) - Max(ToNum(yA_251), ToNum(cy_255)))))));
return default;
}, 3, "", true);
SetC(GV("window", ref _ic154[68]), "DJCrew", NewObj(3).Put("get", Fn((V _self275, int _argc276, V k_282, V _a279, V _a280, V _a281, V[] _rest277) => {
MC[] _mc287 = _mc;
IC[] _ic286 = _ic;
V raw_283 = default;
if (_self275.IsNullish) _self275 = GlobalV;
if (Truthy(GetK(OUT_13, k_282))) {
return GetK(OUT_13, k_282);
}
Call(load_15, V.Undef, k_282);
raw_283 = GetK(RAW_12, k_282);
if (!(Truthy(raw_283))) {
return V.Null;
}
try {
SetK(OUT_13, k_282, Call(build_20, V.Undef, k_282, raw_283));
} catch (System.Exception _ex284) {
V e_285 = default;
e_285 = Caught(_ex284);
InvokeC(GV("console", ref _ic286[67]), "warn", ref _mc287[18], ((V)("dj crew")), k_282, e_285);
SetK(OUT_13, k_282, V.Null);
}
return GetK(OUT_13, k_282);
return default;
}, 1, "get", false)).Put("sub", Fn((V _self288, int _argc289, V fn_295, V _a292, V _a293, V _a294, V[] _rest290) => {
MC[] _mc296 = _mc;
if (_self288.IsNullish) _self288 = GlobalV;
InvokeC(SUBS_14, "add", ref _mc296[19], fn_295);
return Fn((V _arrowThis303, int _argc297, V _a299, V _a300, V _a301, V _a302, V[] _rest298) => {
MC[] _mc304 = _mc;
return InvokeC(SUBS_14, "delete", ref _mc304[20], fn_295);
}, 0, "", true);
return default;
}, 1, "sub", false)).Put("A", A_10).V, ref _ic154[69]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
