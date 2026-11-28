// reno-plus27.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus27_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("<ellipse[^>]*\\/>", "g");
        static readonly System.Text.RegularExpressions.Regex RX1 = JsRegExp.Compile("<circle[^>]*\\/>", "");
        static readonly System.Text.RegularExpressions.Regex RX2 = JsRegExp.Compile("\"", "g");
        static readonly System.Text.RegularExpressions.Regex RX3 = JsRegExp.Compile(">", "g");
        static readonly System.Text.RegularExpressions.Regex RX4 = JsRegExp.Compile("<", "g");
        static readonly System.Text.RegularExpressions.Regex RX5 = JsRegExp.Compile("&", "g");
        // gk (reno-plus27.js:220), called directly
        static double H771(double u_749, double t_750) { return Max(0D, (1D - Hypot(((u_749 - 0.18) / 0.26), ((t_750 - 0.72) / 0.45)))); }
        // gv (reno-plus27.js:12), called directly
        static double H1454(double t_1444) { return (t_1444 * (0.7 + (0.3 * t_1444))); }
        // wk (reno-plus27.js:12), called directly
        static double H1455(double v_1436) { return ((52D + (28D * v_1436)) / 80D); }
        // sm (reno-plus27.js:901), called directly
        static double H3906(double x_3902) { return ((x_3902 * x_3902) * (3D - (2D * x_3902))); }
        static readonly IC[] _ic = new IC[1029];
        public static void Run()
        {
Call(Named(boot_1413 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V RD_8 = default;
V X_9 = default;
V shade_10 = default;
double PI_11 = 0;
V H_12 = default;
V rng_13 = default;
V an_14 = default;
V SPL_15 = default;
V f1_16 = default;
V n4_17 = default;
V rep_18 = default;
V FL_19 = default;
V fblot_20 = default;
V W_21 = default;
V polyW_22 = default;
V lineW_23 = default;
V crvW_24 = default;
V chip_25 = default;
V TR_26 = default;
V wk_27 = default;
V gv_28 = default;
V K_29 = default;
V pt_30 = default;
V quadW_31 = default;
V dot_32 = default;
V dotD_33 = default;
V rrW_34 = default;
V refl_35 = default;
V walk_36 = default;
V heel_37 = default;
V fYlino_38 = default;
V fDiner_39 = default;
V fQuarry_40 = default;
V fOak_41 = default;
V fCush_42 = default;
V band_43 = default;
V mould_44 = default;
V mkV_45 = default;
V CFRM_46 = default;
V at_47 = default;
V P2_48 = default;
V cE_49 = default;
V cHi_50 = default;
V cD_51 = default;
V cEl_52 = default;
V cShade_53 = default;
V cDoc_54 = default;
V cBlots_55 = default;
V cStain_56 = default;
V cWeb_57 = default;
V cAcou_58 = default;
V cBead_59 = default;
V cPots_60 = default;
V cTray_61 = default;
V cOnyx_62 = default;
V CEIL27_63 = default;
V CMEMO_64 = default;
V WALL27_65 = default;
V CB27_66 = default;
V BRASS_67 = default;
V HOOD27_68 = default;
V cardOf27_69 = default;
V N_70 = default;
V cam_71 = default;
V DEF11_72 = default;
V zsort_73 = default;
V lbox_74 = default;
V lcyl_75 = default;
V lsph_76 = default;
V DEF27_77 = default;
V lglow_78 = default;
V lring_79 = default;
V lswing_80 = default;
V lrot_81 = default;
V FLK27_82 = default;
V tube27_83 = default;
V front_84 = default;
V FLOOR27_85 = default;
V MEMO_86 = default;
V draw26_87 = default;
V WMEMO27_88 = default;
V edit26_89 = default;
if (_self1.IsNullish) _self1 = GlobalV;
fYlino_38 = Fn((V _self90, int _argc91, V _a93, V _a94, V _a95, V _a96, V[] _rest92) => {
V R_97 = default;
double NU_98 = 0;
double NV_99 = 0;
double gu_100 = 0;
double gy_101 = 0;
V T_102 = default;
V MISS_103 = default;
V CURL_104 = default;
V CRACK_105 = default;
JsStrBuf s_106 = null;
JsStrBuf hi_107 = null;
JsStrBuf lo_108 = null;
JsStrBuf mL_109 = null;
JsStrBuf mD_110 = null;
JsStrBuf ov_111 = null;
JsStrBuf cr_112 = null;
V miss_113 = default;
V curls_114 = default;
V path_115 = default;
if (_self90.IsNullish) _self90 = GlobalV;
R_97 = Call(rng_13, V.Undef, ((V)("ylino27")));
NU_98 = 12D;
NV_99 = 8D;
gu_100 = 0.0025;
gy_101 = 0.004;
T_102 = Arr(((V)("#e9c75e")), ((V)("#e3bd50")), ((V)("#efcd6a")), ((V)("#dcb348")), ((V)("#e6c25a")), ((V)("#f0d274")));
MISS_103 = ((V)("7,5"));
CURL_104 = NewObj(4).Put("10,7", ((V)(2D))).Put("2,3", ((V)(1D))).Put("5,0", ((V)(3D))).Put("0,6", ((V)(2D))).V;
CRACK_105 = Arr(((V)("3,6")), ((V)("8,2")), ((V)("9,5")), ((V)("1,1")), ((V)("6,4")), ((V)("11,3")));
s_106 = JsStrBuf.Local("<rect width=\"80\" height=\"56\" fill=\"#6a5124\"/>");
hi_107 = JsStrBuf.Local("");
lo_108 = JsStrBuf.Local("");
mL_109 = JsStrBuf.Local("");
mD_110 = JsStrBuf.Local("");
ov_111 = new JsStrBuf("");
cr_112 = JsStrBuf.Local("");
miss_113 = V.Null;
curls_114 = Arr();
{
double j_116 = 0;
j_116 = 0D;
while (true) {
if (!((j_116 < NV_99))) break;
{
double i_118 = 0;
i_118 = 0D;
while (true) {
if (!((i_118 < NU_98))) break;
V key_120 = default;
double u0_121 = 0;
double u1_122 = 0;
double y0_123 = 0;
double y1_124 = 0;
V col_125 = default;
double fl_126 = 0;
key_120 = ((V)(JsStrBuf.Begin().N(i_118).S(",").N(j_116).End()));
u0_121 = ((i_118 / NU_98) + gu_100);
u1_122 = (((i_118 + 1D) / NU_98) - gu_100);
y0_123 = ((j_116 / NV_99) + gy_101);
y1_124 = (((j_116 + 1D) / NV_99) - gy_101);
if (SEq(key_120, MISS_103)) {
miss_113 = Arr(((V)(u0_121)), ((V)(y0_123)), ((V)(u1_122)), ((V)(y1_124)));
goto _cont119;
}
col_125 = Call(shade_10, V.Undef, GetIdx(T_102, ((((i_118 * 5D) + (j_116 * 3D)) + ((double)(ToInt32((ToNum(Call(R_97, V.Undef)) * 4D)) | ToInt32(0D)))) % ToNum(GetC(T_102, "length", ref _ic[0])))), ((V)((0.94 + (ToNum(Call(R_97, V.Undef)) * 0.09)))));
fl_126 = ((i_118 + j_116) % 2D);
s_106.S(string.Concat("<path d=\"", ToStr(Call(quadW_31, V.Undef, ((V)(u0_121)), ((V)(y0_123)), ((V)(u1_122)), ((V)(y1_124)))), "\" fill=\"", ToStr(col_125), "\"/>"));
{
double n_127 = 0;
n_127 = 0D;
while (true) {
if (!((n_127 < 4D))) break;
double a_129 = 0;
double b_130 = 0;
double ph_131 = 0;
V P_132 = default;
a_129 = (0.12 + (ToNum(Call(R_97, V.Undef)) * 0.76));
b_130 = (a_129 + ((ToNum(Call(R_97, V.Undef)) - 0.5) * 0.5));
ph_131 = (ToNum(Call(R_97, V.Undef)) * 6D);
P_132 = Call(rep_18, V.Undef, ((V)(6D)), FnTup((V _arrowThis140, int _argc133, V q_139, V _a136, V _a137, V _a138, V[] _rest134) => {
double t_141 = 0;
double m_142 = 0;
double tu_143 = 0;
double ty_144 = 0;
t_141 = (ToNum(q_139) / 5D);
m_142 = Min(0.95, Max(0.05, ((a_129 + ((b_130 - a_129) * t_141)) + (0.07 * FdLibm.Sin(((t_141 * 7D) + ph_131))))));
tu_143 = (NumTruthy(fl_126) ? m_142 : (0.04 + (t_141 * 0.92)));
ty_144 = (NumTruthy(fl_126) ? (0.04 + (t_141 * 0.92)) : m_142);
return new Tup(((V)((u0_121 + ((u1_122 - u0_121) * tu_143)))), ((V)((y0_123 + ((y1_124 - y0_123) * ty_144)))));
return default;
}, 1, "", true));
if ((n_127 < 2D)) {
mL_109.V(Call(crvW_24, V.Undef, P_132));
} else {
mD_110.V(Call(crvW_24, V.Undef, P_132));
}
n_127++;
}
}
hi_107.V(Call(lineW_23, V.Undef, Arr(Arr(((V)(u0_121)), ((V)(y1_124))), Arr(((V)(u0_121)), ((V)(y0_123))), Arr(((V)(u1_122)), ((V)(y0_123))))));
lo_108.V(Call(lineW_23, V.Undef, Arr(Arr(((V)(u1_122)), ((V)(y0_123))), Arr(((V)(u1_122)), ((V)(y1_124))), Arr(((V)(u0_121)), ((V)(y1_124))))));
if (!GetK(CURL_104, key_120).IsNullish) {
InvokeC(curls_114, "push", ref _ic[1], Arr(((V)(u0_121)), ((V)(y0_123)), ((V)(u1_122)), ((V)(y1_124)), GetK(CURL_104, key_120), col_125));
}
if (Truthy(InvokeC(CRACK_105, "includes", ref _ic[2], key_120))) {
V P_145 = default;
V q_146 = default;
P_145 = Call(walk_36, V.Undef, R_97, ((V)((u0_121 + ((u1_122 - u0_121) * (0.2 + (ToNum(Call(R_97, V.Undef)) * 0.6)))))), ((V)(y0_123)), ((V)(((ToNum(Call(R_97, V.Undef)) - 0.5) * 0.006))), ((V)(((y1_124 - y0_123) / 5D))), ((V)(5D)), ((V)(0.012)));
SetIdx(GetIdx(P_145, (ToNum(GetC(P_145, "length", ref _ic[3])) - 1D)), 1D, ((V)(y1_124)));
cr_112.S(string.Concat("<path d=\"", ToStr(Call(lineW_23, V.Undef, P_145)), "\" stroke=\"#fff0b8\" stroke-width=\"0.2\" fill=\"none\" stroke-linejoin=\"round\" opacity=\"0.8\" transform=\"translate(0.18 0.12)\"/><path d=\"", ToStr(Call(lineW_23, V.Undef, P_145)), "\" stroke=\"#4a3412\" stroke-width=\"0.3\" fill=\"none\" stroke-linejoin=\"round\"/>"));
if (LtN(Call(R_97, V.Undef), 0.6)) {
V q_147 = default;
q_147 = GetIdx(P_145, 2D);
cr_112.S(string.Concat("<path d=\"", ToStr(Call(chip_25, V.Undef, R_97, GetIdx(q_147, 0D), GetIdx(q_147, 1D), ((V)(0.45)), ((V)(5D)))), "\" fill=\"#2c2214\"/>"));
}
q_146 = GetIdx(P_145, 3D);
cr_112.S(string.Concat("<path d=\"", ToStr(Call(lineW_23, V.Undef, Call(walk_36, V.Undef, R_97, GetIdx(q_146, 0D), GetIdx(q_146, 1D), ((V)(((LtN(Call(R_97, V.Undef), 0.5) ? (-1D) : 1D) * 0.008))), ((V)(0.012)), ((V)(2D)), ((V)(0.008))))), "\" stroke=\"#4a3412\" stroke-width=\"0.18\" fill=\"none\"/>"));
}
_cont119: ;
i_118++;
}
}
j_116++;
}
}
s_106.S(string.Concat("<path d=\"", mL_109.Str, "\" stroke=\"#fbe49a\" stroke-width=\"0.5\" fill=\"none\" opacity=\"0.55\" stroke-linecap=\"round\"/><path d=\"", mD_110.Str, "\" stroke=\"#b88a28\" stroke-width=\"0.22\" fill=\"none\" opacity=\"0.5\" stroke-linecap=\"round\"/>"));
s_106.V(InvokeC(Call(rep_18, V.Undef, ((V)(420D)), Fn((V _arrowThis154, int _argc148, V _a150, V _a151, V _a152, V _a153, V[] _rest149) => {
V u_155 = default;
V y_156 = default;
Tup p_157 = default;
u_155 = Call(R_97, V.Undef);
y_156 = Call(R_97, V.Undef);
p_157 = CallT(W_21, V.Undef, u_155, y_156);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, p_157.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, p_157.Get(1))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)(((0.08 + (ToNum(Call(R_97, V.Undef)) * 0.14)) * ToNum(Call(K_29, V.Undef, y_156))))))), "\" fill=\"", (LtN(Call(R_97, V.Undef), 0.6) ? "#a9822c" : "#fff3c4"), "\" opacity=\"0.7\"/>")));
return default;
}, 0, "", true)), "join", ref _ic[4], ((V)(""))));
s_106.V(Call(fblot_20, V.Undef, ((V)("ylino")), ((V)(26D)), Arr(((V)("#f6dc80")), ((V)("#b8902e")), ((V)("#e0bb52"))), ((V)(0.35)), ((V)(6D))));
s_106.S(string.Concat("<path d=\"", hi_107.Str, "\" stroke=\"#fff0b0\" stroke-width=\"0.26\" fill=\"none\" opacity=\"0.75\"/><path d=\"", lo_108.Str, "\" stroke=\"#5e4518\" stroke-width=\"0.34\" fill=\"none\" opacity=\"0.75\"/>")).S(cr_112.Str);
s_106.S(string.Concat("<path d=\"", ToStr(TR_26), "\" fill=\"none\" stroke=\"#6e4e14\" stroke-width=\"8\" opacity=\"0.28\" filter=\"url(#fb3)\"/>"));
s_106.S("<g filter=\"url(#fb2)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis164, int _argc158, V _a160, V _a161, V _a162, V _a163, V[] _rest159) => {
return Call(dot_32, V.Undef, ((V)((0.08 + (ToNum(Call(R_97, V.Undef)) * 0.28)))), ((V)((0.03 + (ToNum(Call(R_97, V.Undef)) * 0.22)))), ((V)((2D + (ToNum(Call(R_97, V.Undef)) * 3D)))), ((V)(string.Concat("fill=\"#8a5414\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.14 + (ToNum(Call(R_97, V.Undef)) * 0.12)))))), "\""))));
}, 0, "", true)), "join", ref _ic[5], ((V)("")))).S("</g>");
s_106.V(InvokeC(Call(rep_18, V.Undef, ((V)(26D)), Fn((V _arrowThis171, int _argc165, V _a167, V _a168, V _a169, V _a170, V[] _rest166) => {
return Call(dot_32, V.Undef, ((V)((0.06 + (ToNum(Call(R_97, V.Undef)) * 0.34)))), ((V)((0.02 + (ToNum(Call(R_97, V.Undef)) * 0.3)))), ((V)((0.15 + (ToNum(Call(R_97, V.Undef)) * 0.35)))), ((V)(string.Concat("fill=\"#6e3e0c\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_97, V.Undef)) * 0.3)))))), "\""))));
}, 0, "", true)), "join", ref _ic[6], ((V)(""))));
s_106.V(Add(Call(dot_32, V.Undef, ((V)(0.3)), ((V)(0.2)), ((V)(2.3)), ((V)("fill=\"none\" stroke=\"#5a3410\" stroke-width=\"0.35\" opacity=\"0.45\""))), Call(dot_32, V.Undef, ((V)(0.3)), ((V)(0.2)), ((V)(2D)), ((V)("fill=\"none\" stroke=\"#5a3410\" stroke-width=\"0.18\" opacity=\"0.3\"")))));
path_115 = Call(crvW_24, V.Undef, Arr(Arr(((V)(0.46)), ((V)(1.08))), Arr(((V)(0.5)), ((V)(0.75))), Arr(((V)(0.56)), ((V)(0.45))), Arr(((V)(0.6)), ((V)(0.15))), Arr(((V)(0.6)), ((V)((-0.05))))));
s_106.S(string.Concat("<g filter=\"url(#fb3)\"><path d=\"", ToStr(path_115), "\" stroke=\"#8a6a22\" stroke-width=\"15\" fill=\"none\" opacity=\"0.14\"/><path d=\"", ToStr(path_115), "\" stroke=\"#fff4c8\" stroke-width=\"8\" fill=\"none\" opacity=\"0.32\"/></g>")).V(Call(heel_37, V.Undef, R_97, ((V)(18D)), ((V)(0.35)), ((V)(0.68))));
if (Truthy(miss_113)) {
V u0_172 = default;
V y0_173 = default;
V u1_174 = default;
V y1_175 = default;
JsStrBuf tw_176 = null;
{ V _t177 = miss_113;
{ V _t178 = ListOf(_t177);
{ V _t179 = GetIdx(_t178, 0D);
u0_172 = _t179; }
{ V _t180 = GetIdx(_t178, 1D);
y0_173 = _t180; }
{ V _t181 = GetIdx(_t178, 2D);
u1_174 = _t181; }
{ V _t182 = GetIdx(_t178, 3D);
y1_175 = _t182; }
} }
tw_176 = JsStrBuf.Local("");
{
V n_183 = default;
n_183 = ((V)(0D));
while (true) {
V n_183_it = n_183;
if (!(LtN(n_183_it, 7D))) break;
V yy_185 = default;
yy_185 = Add(y0_173, ((V)((((ToNum(y1_175) - ToNum(y0_173)) * ToNum(Add(n_183_it, ((V)(0.5))))) / 7D))));
tw_176.V(Call(crvW_24, V.Undef, Call(rep_18, V.Undef, ((V)(6D)), FnTup((V _arrowThis193, int _argc186, V q_192, V _a189, V _a190, V _a191, V[] _rest187) => {
return new Tup(Add(u0_172, ((V)((((ToNum(u1_174) - ToNum(u0_172)) * ToNum(q_192)) / 5D)))), Add(yy_185, ((V)((0.006 * FdLibm.Sin(ToNum(Add(((V)((ToNum(q_192) * 1.3))), n_183_it))))))));
}, 1, "", true))));
n_183 = n_183_it;
PostInc(ref n_183, 1D);
}
}
ov_111.S(string.Concat("<path d=\"", ToStr(Call(quadW_31, V.Undef, ((V)((ToNum(u0_172) - gu_100))), ((V)((ToNum(y0_173) - gy_101))), Add(u1_174, ((V)(gu_100))), Add(y1_175, ((V)(gy_101))))), "\" fill=\"#241b10\"/><path d=\"", tw_176.Str, "\" stroke=\"#4a3a22\" stroke-width=\"0.4\" fill=\"none\"/><path d=\"", tw_176.Str, "\" stroke=\"#6a5634\" stroke-width=\"0.12\" fill=\"none\" transform=\"translate(0 -0.2)\"/>"));
ov_111.V(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis200, int _argc194, V _a196, V _a197, V _a198, V _a199, V[] _rest195) => {
V e_201 = default;
double side_202 = 0;
V u_203 = default;
V y_204 = default;
e_201 = Call(R_97, V.Undef);
side_202 = ((double)(ToInt32((ToNum(Call(R_97, V.Undef)) * 4D)) | ToInt32(0D)));
u_203 = ((side_202 == 0D) ? Add(u0_172, ((V)(0.004))) : ((side_202 == 1D) ? ((V)((ToNum(u1_174) - 0.004))) : Add(u0_172, ((V)(((ToNum(u1_174) - ToNum(u0_172)) * ToNum(e_201)))))));
y_204 = ((side_202 == 2D) ? Add(y0_173, ((V)(0.006))) : ((side_202 == 3D) ? ((V)((ToNum(y1_175) - 0.006))) : Add(y0_173, ((V)(((ToNum(y1_175) - ToNum(y0_173)) * ToNum(e_201)))))));
return ((V)(string.Concat("<path d=\"", ToStr(Call(chip_25, V.Undef, R_97, u_203, y_204, ((V)((0.6 + (ToNum(Call(R_97, V.Undef)) * 0.5)))), ((V)(6D)))), "\" fill=\"", ToStr(GetIdx(T_102, ((double)(ToInt32((ToNum(Call(R_97, V.Undef)) * 6D)) | ToInt32(0D))))), "\" stroke=\"#fff0b8\" stroke-width=\"0.12\"/>")));
return default;
}, 0, "", true)), "join", ref _ic[7], ((V)(""))));
ov_111.V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis211, int _argc205, V _a207, V _a208, V _a209, V _a210, V[] _rest206) => {
return Call(dot_32, V.Undef, Add(u0_172, ((V)(((ToNum(u1_174) - ToNum(u0_172)) * ToNum(Call(R_97, V.Undef)))))), Add(y0_173, ((V)(((ToNum(y1_175) - ToNum(y0_173)) * ToNum(Call(R_97, V.Undef)))))), ((V)((0.12 + (ToNum(Call(R_97, V.Undef)) * 0.16)))), ((V)(string.Concat("fill=\"", (LtN(Call(R_97, V.Undef), 0.5) ? "#9a8a6a" : "#e8c460"), "\""))));
}, 0, "", true)), "join", ref _ic[8], ((V)(""))));
ov_111.S(string.Concat("<path d=\"", ToStr(Call(lineW_23, V.Undef, Arr(Arr(((V)((ToNum(u0_172) - gu_100))), Add(y1_175, ((V)(gy_101)))), Arr(((V)((ToNum(u0_172) - gu_100))), ((V)((ToNum(y0_173) - gy_101)))), Arr(Add(u1_174, ((V)(gu_100))), ((V)((ToNum(y0_173) - gy_101))))))), "\" stroke=\"#000000\" stroke-width=\"0.5\" fill=\"none\" opacity=\"0.4\"/>"));
}
InvokeC(curls_114, "forEach", ref _ic[11], Fn((V _arrowThis231, int _argc212, V _a214, V _a215, V _a216, V _a217, V[] _rest213) => {
double cu_232 = 0;
double cy_233 = 0;
double sx_234 = 0;
double sy_235 = 0;
V tu_236 = default;
V ty_237 = default;
V A_238 = default;
V B_239 = default;
V Pa_240 = default;
V Pb_241 = default;
V Pt_242 = default;
V k_243 = default;
V T2_244 = default;
V lerp_245 = default;
V c1_246 = default;
V c2_247 = default;
V fl_248 = default;
V t1_249 = default;
V t2_250 = default;
V u0_220 = default;
V y0_222 = default;
V u1_224 = default;
V y1_226 = default;
V c_228 = default;
V col_230 = default;
{ V _t218 = ListOf(_a214);
{ V _t219 = GetIdx(_t218, 0D);
u0_220 = _t219; }
{ V _t221 = GetIdx(_t218, 1D);
y0_222 = _t221; }
{ V _t223 = GetIdx(_t218, 2D);
u1_224 = _t223; }
{ V _t225 = GetIdx(_t218, 3D);
y1_226 = _t225; }
{ V _t227 = GetIdx(_t218, 4D);
c_228 = _t227; }
{ V _t229 = GetIdx(_t218, 5D);
col_230 = _t229; }
}
cu_232 = ((ToNum(u1_224) - ToNum(u0_220)) * 0.55);
cy_233 = ((ToNum(y1_226) - ToNum(y0_222)) * 0.55);
sx_234 = ((SEqN(c_228, 1D) || SEqN(c_228, 2D)) ? (-1D) : 1D);
sy_235 = (GeN(c_228, 2D) ? (-1D) : 1D);
tu_236 = ((sx_234 < 0D) ? u1_224 : u0_220);
ty_237 = ((sy_235 < 0D) ? y1_226 : y0_222);
A_238 = Arr(Add(tu_236, ((V)((sx_234 * cu_232)))), ty_237);
B_239 = Arr(tu_236, Add(ty_237, ((V)((sy_235 * cy_233)))));
Pa_240 = CallSpread(W_21, V.Undef, new ArrBuilder().Spread(A_238).V);
Pb_241 = CallSpread(W_21, V.Undef, new ArrBuilder().Spread(B_239).V);
Pt_242 = Call(W_21, V.Undef, tu_236, ty_237);
k_243 = Call(K_29, V.Undef, ty_237);
T2_244 = Arr(Add(GetIdx(Pt_242, 0D), ((V)(((sx_234 * 0.9) * ToNum(k_243))))), ((V)((ToNum(GetIdx(Pt_242, 1D)) - (3.4 * ToNum(k_243))))));
lerp_245 = FnTup((V _arrowThis260, int _argc251, V p_257, V q_258, V t_259, V _a256, V[] _rest252) => {
return new Tup(Add(GetIdx(p_257, 0D), ((V)(((ToNum(GetIdx(q_258, 0D)) - ToNum(GetIdx(p_257, 0D))) * ToNum(t_259))))), Add(GetIdx(p_257, 1D), ((V)(((ToNum(GetIdx(q_258, 1D)) - ToNum(GetIdx(p_257, 1D))) * ToNum(t_259))))));
}, 3, "", true);
ov_111.S(string.Concat("<path d=\"", ToStr(Call(polyW_22, V.Undef, Arr(A_238, Arr(tu_236, ty_237), B_239))), "\" fill=\"#2a2012\"/>")).V(InvokeC(InvokeC(Arr(((V)(0.3)), ((V)(0.55)), ((V)(0.8))), "map", ref _ic[9], Fn((V _arrowThis268, int _argc261, V t_267, V _a264, V _a265, V _a266, V[] _rest262) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(pt_30, V.Undef, Call(lerp_245, V.Undef, Pa_240, Pt_242, t_267))), "L", ToStr(Call(pt_30, V.Undef, Call(lerp_245, V.Undef, Pb_241, Pt_242, t_267))), "\" stroke=\"#4e3c20\" stroke-width=\"0.22\"/>")));
}, 1, "", true)), "join", ref _ic[10], ((V)(""))));
ov_111.S(string.Concat("<path d=\"M", ToStr(Call(pt_30, V.Undef, Pa_240)), "L", ToStr(Call(f1_16, V.Undef, Add(GetIdx(Pt_242, 0D), ((V)(((sx_234 * 0.4) * ToNum(k_243))))))), " ", ToStr(Call(f1_16, V.Undef, Add(GetIdx(Pt_242, 1D), ((V)((0.4 * ToNum(k_243))))))), "L", ToStr(Call(pt_30, V.Undef, Pb_241)), "Z\" fill=\"#000000\" opacity=\"0.4\" filter=\"url(#fb1)\"/>"));
c1_246 = Call(lerp_245, V.Undef, Pa_240, T2_244, ((V)(0.5)));
c2_247 = Call(lerp_245, V.Undef, Pb_241, T2_244, ((V)(0.5)));
fl_248 = ((V)(string.Concat("M", ToStr(Call(pt_30, V.Undef, Pa_240)), "Q", ToStr(Call(f1_16, V.Undef, GetIdx(c1_246, 0D))), " ", ToStr(Call(f1_16, V.Undef, Add(GetIdx(c1_246, 1D), ((V)((0.5 * ToNum(k_243))))))), " ", ToStr(Call(pt_30, V.Undef, T2_244)), "Q", ToStr(Call(f1_16, V.Undef, GetIdx(c2_247, 0D))), " ", ToStr(Call(f1_16, V.Undef, Add(GetIdx(c2_247, 1D), ((V)((0.5 * ToNum(k_243))))))), " ", ToStr(Call(pt_30, V.Undef, Pb_241)), "Z")));
ov_111.S(string.Concat("<path d=\"", ToStr(fl_248), "\" fill=\"#8a6a2a\" transform=\"translate(0 0.35)\"/><path d=\"", ToStr(fl_248), "\" fill=\"", ToStr(Call(shade_10, V.Undef, col_230, ((V)(1.07)))), "\"/>"));
t1_249 = Call(lerp_245, V.Undef, T2_244, c1_246, ((V)(0.35)));
t2_250 = Call(lerp_245, V.Undef, T2_244, c2_247, ((V)(0.35)));
ov_111.S(string.Concat("<path d=\"M", ToStr(Call(pt_30, V.Undef, T2_244)), "L", ToStr(Call(pt_30, V.Undef, t1_249)), "Q", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Add(GetIdx(t1_249, 0D), GetIdx(t2_250, 0D))) / 2D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(Add(GetIdx(t1_249, 1D), GetIdx(t2_250, 1D))) / 2D) - (0.5 * ToNum(k_243))))))), " ", ToStr(Call(pt_30, V.Undef, t2_250)), "Z\" fill=\"#8c867a\"/><path d=\"M", ToStr(Call(pt_30, V.Undef, Pa_240)), "Q", ToStr(Call(f1_16, V.Undef, GetIdx(c1_246, 0D))), " ", ToStr(Call(f1_16, V.Undef, Add(GetIdx(c1_246, 1D), ((V)((0.5 * ToNum(k_243))))))), " ", ToStr(Call(pt_30, V.Undef, T2_244)), "\" stroke=\"#fff4c8\" stroke-width=\"0.2\" fill=\"none\" opacity=\"0.8\"/>"));
return default;
}, 1, "", true));
return Call(FL_19, V.Undef, ((V)(string.Concat(s_106.Str, ov_111.Str))));
return default;
}, 0, "fYlino", false);
fDiner_39 = Fn((V _self269, int _argc270, V _a272, V _a273, V _a274, V _a275, V[] _rest271) => {
V R_276 = default;
double NU_277 = 0;
double NV_278 = 0;
double bu_279 = 0;
double by_280 = 0;
double ua_281 = 0;
double ub_282 = 0;
double ya_283 = 0;
V WT_284 = default;
V BK_285 = default;
double cu_286 = 0;
double cy_287 = 0;
JsStrBuf wh_288 = null;
JsStrBuf bk_289 = null;
JsStrBuf sw_290 = null;
JsStrBuf sb_291 = null;
JsStrBuf hi_292 = null;
JsStrBuf lo_293 = null;
JsStrBuf sc_294 = null;
JsStrBuf s_295 = null;
V RD1_296 = default;
V band_297 = default;
V trim_298 = default;
if (_self269.IsNullish) _self269 = GlobalV;
R_276 = Call(rng_13, V.Undef, ((V)("diner27")));
NU_277 = 12D;
NV_278 = 8D;
bu_279 = 0.032;
by_280 = 0.05;
ua_281 = (bu_279 + 0.008);
ub_282 = ((1D - bu_279) - 0.008);
ya_283 = (by_280 + 0.012);
WT_284 = Arr(((V)("#f4f1e9")), ((V)("#efebe1")), ((V)("#f7f5ef")), ((V)("#ebe6db")));
BK_285 = Arr(((V)("#1d1d21")), ((V)("#232328")), ((V)("#18181b")), ((V)("#28282d")));
cu_286 = ((ub_282 - ua_281) / NU_277);
cy_287 = ((1.03 - ya_283) / NV_278);
wh_288 = JsStrBuf.Local("");
bk_289 = JsStrBuf.Local("");
sw_290 = JsStrBuf.Local("");
sb_291 = JsStrBuf.Local("");
hi_292 = JsStrBuf.Local("");
lo_293 = JsStrBuf.Local("");
sc_294 = JsStrBuf.Local("");
s_295 = JsStrBuf.Local(string.Concat("<defs><clipPath id=\"d27f\"><path d=\"", ToStr(Call(quadW_31, V.Undef, ((V)(ua_281)), ((V)(ya_283)), ((V)(ub_282)), ((V)(1.06)))), "\"/></clipPath></defs><rect width=\"80\" height=\"56\" fill=\"#9a958c\"/>"));
{
double j_299 = 0;
j_299 = 0D;
while (true) {
if (!((j_299 < NV_278))) break;
{
double i_301 = 0;
i_301 = 0D;
while (true) {
if (!((i_301 < NU_277))) break;
double u0_303 = 0;
double u1_304 = 0;
double y0_305 = 0;
double y1_306 = 0;
V w_307 = default;
u0_303 = ((ua_281 + (i_301 * cu_286)) + 0.0015);
u1_304 = ((ua_281 + ((i_301 + 1D) * cu_286)) - 0.0015);
y0_305 = ((ya_283 + (j_299 * cy_287)) + 0.0022);
y1_306 = ((ya_283 + ((j_299 + 1D) * cy_287)) - 0.0022);
w_307 = ((((i_301 + j_299) % 2D) == 0D) ? V.True : V.False);
s_295.S(string.Concat("<path d=\"", ToStr(Call(quadW_31, V.Undef, ((V)(u0_303)), ((V)(y0_305)), ((V)(u1_304)), ((V)(y1_306)))), "\" fill=\"", ToStr((Truthy(w_307) ? Call(shade_10, V.Undef, GetIdx(WT_284, ((double)(ToInt32((ToNum(Call(R_276, V.Undef)) * 4D)) | ToInt32(0D)))), ((V)((0.98 + (ToNum(Call(R_276, V.Undef)) * 0.03))))) : GetIdx(BK_285, ((double)(ToInt32((ToNum(Call(R_276, V.Undef)) * 4D)) | ToInt32(0D)))))), "\"/>"));
{
double n_308 = 0;
n_308 = 0D;
while (true) {
if (!((n_308 < (Truthy(w_307) ? 14D : 8D)))) break;
double u_310 = 0;
double y_311 = 0;
V d_312 = default;
u_310 = (u0_303 + ((u1_304 - u0_303) * (0.06 + (ToNum(Call(R_276, V.Undef)) * 0.88))));
y_311 = (y0_305 + ((y1_306 - y0_305) * (0.06 + (ToNum(Call(R_276, V.Undef)) * 0.88))));
d_312 = Call(dotD_33, V.Undef, ((V)(u_310)), ((V)(y_311)), ((V)((0.08 + (ToNum(Call(R_276, V.Undef)) * 0.12)))));
if (Truthy(w_307)) {
if (LtN(Call(R_276, V.Undef), 0.7)) {
wh_288.V(d_312);
} else {
bk_289.V(d_312);
}
} else {
if (LtN(Call(R_276, V.Undef), 0.7)) {
sw_290.V(d_312);
} else {
sb_291.V(d_312);
}
}
n_308++;
}
}
hi_292.V(Call(lineW_23, V.Undef, Arr(Arr(((V)(u0_303)), ((V)(y1_306))), Arr(((V)(u0_303)), ((V)(y0_305))), Arr(((V)(u1_304)), ((V)(y0_305))))));
lo_293.V(Call(lineW_23, V.Undef, Arr(Arr(((V)(u1_304)), ((V)(y0_305))), Arr(((V)(u1_304)), ((V)(y1_306))), Arr(((V)(u0_303)), ((V)(y1_306))))));
if ((!(Truthy(w_307)) && LtN(Call(R_276, V.Undef), 0.35))) {
double u_313 = 0;
double y_314 = 0;
V p_315 = default;
V k_316 = default;
double l_317 = 0;
u_313 = (u0_303 + ((u1_304 - u0_303) * (0.2 + (ToNum(Call(R_276, V.Undef)) * 0.5))));
y_314 = (y0_305 + ((y1_306 - y0_305) * (0.2 + (ToNum(Call(R_276, V.Undef)) * 0.6))));
p_315 = Call(W_21, V.Undef, ((V)(u_313)), ((V)(y_314)));
k_316 = Call(K_29, V.Undef, ((V)(y_314)));
l_317 = ((1D + (ToNum(Call(R_276, V.Undef)) * 1.6)) * ToNum(k_316));
sc_294.S(string.Concat("<path d=\"M", ToStr(Call(pt_30, V.Undef, p_315)), "q", ToStr(Call(f1_16, V.Undef, ((V)((l_317 * 0.5))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.5) * ToNum(k_316)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(l_317)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(Call(R_276, V.Undef)) - 0.5) * ToNum(k_316)))))), "\" stroke=\"#8a8a90\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.12 * ToNum(k_316)))))), "\" fill=\"none\" opacity=\"0.5\"/>"));
}
i_301++;
}
}
j_299++;
}
}
s_295.S(string.Concat("<g clip-path=\"url(#d27f)\"><path d=\"", wh_288.Str, "\" fill=\"#c9c2b2\"/><path d=\"", bk_289.Str, "\" fill=\"#8f897c\"/><path d=\"", sw_290.Str, "\" fill=\"#3e3e45\"/><path d=\"", sb_291.Str, "\" fill=\"#55555c\"/>")).S(string.Concat("<path d=\"", hi_292.Str, "\" stroke=\"#ffffff\" stroke-width=\"0.22\" fill=\"none\" opacity=\"0.45\"/><path d=\"", lo_293.Str, "\" stroke=\"#000000\" stroke-width=\"0.22\" fill=\"none\" opacity=\"0.35\"/>", sc_294.Str, "</g>"));
RD1_296 = ((V)("#c42d36"));
band_297 = Arr(Arr(Arr(((V)(0D)), ((V)((-0.03)))), Arr(((V)(1D)), ((V)((-0.03)))), Arr(((V)((1D - bu_279))), ((V)(by_280))), Arr(((V)(bu_279)), ((V)(by_280)))), Arr(Arr(((V)(0D)), ((V)((-0.03)))), Arr(((V)(bu_279)), ((V)(by_280))), Arr(((V)(bu_279)), ((V)(1.06))), Arr(((V)(0D)), ((V)(1.06)))), Arr(Arr(((V)(1D)), ((V)((-0.03)))), Arr(((V)(1D)), ((V)(1.06))), Arr(((V)((1D - bu_279))), ((V)(1.06))), Arr(((V)((1D - bu_279))), ((V)(by_280)))));
s_295.V(Add(InvokeC(InvokeC(band_297, "map", ref _ic[12], Fn((V _arrowThis325, int _argc318, V P_324, V _a321, V _a322, V _a323, V[] _rest319) => {
return ((V)(string.Concat("<path d=\"", ToStr(Call(polyW_22, V.Undef, P_324)), "\" fill=\"", ToStr(RD1_296), "\"/>")));
}, 1, "", true)), "join", ref _ic[13], ((V)(""))), InvokeC(Call(rep_18, V.Undef, ((V)(140D)), Fn((V _arrowThis332, int _argc326, V _a328, V _a329, V _a330, V _a331, V[] _rest327) => {
double side_333 = 0;
double y_334 = 0;
V u_335 = default;
side_333 = ((double)(ToInt32((ToNum(Call(R_276, V.Undef)) * 3D)) | ToInt32(0D)));
y_334 = (NumTruthy(side_333) ? (ToNum(Call(R_276, V.Undef)) * 1.05) : ((-0.02) + (ToNum(Call(R_276, V.Undef)) * (by_280 + 0.01))));
u_335 = ((side_333 == 1D) ? ((V)((ToNum(Call(R_276, V.Undef)) * bu_279))) : ((side_333 == 2D) ? ((V)((1D - (ToNum(Call(R_276, V.Undef)) * bu_279)))) : Call(R_276, V.Undef)));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, CallT(W_21, V.Undef, u_335, ((V)(y_334))).Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, CallT(W_21, V.Undef, u_335, ((V)(y_334))).Get(1))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.1 * ToNum(Call(K_29, V.Undef, ((V)(y_334))))))))), "\" fill=\"#e86a70\" opacity=\"0.6\"/>")));
return default;
}, 0, "", true)), "join", ref _ic[14], ((V)("")))));
trim_298 = Call(lineW_23, V.Undef, Arr(Arr(((V)((ua_281 - 0.004))), ((V)(1.06))), Arr(((V)((ua_281 - 0.004))), ((V)((ya_283 - 0.006)))), Arr(((V)((ub_282 + 0.004))), ((V)((ya_283 - 0.006)))), Arr(((V)((ub_282 + 0.004))), ((V)(1.06)))));
s_295.S(string.Concat("<path d=\"", ToStr(trim_298), "\" stroke=\"#55585e\" stroke-width=\"0.95\" fill=\"none\" stroke-linejoin=\"miter\"/><path d=\"", ToStr(trim_298), "\" stroke=\"#d7dbe0\" stroke-width=\"0.6\" fill=\"none\"/><path d=\"", ToStr(trim_298), "\" stroke=\"#ffffff\" stroke-width=\"0.18\" fill=\"none\" transform=\"translate(-0.1 -0.12)\"/>"));
s_295.S(string.Concat("<path d=\"", ToStr(Call(lineW_23, V.Undef, Arr(Arr(((V)(0D)), ((V)((-0.03)))), Arr(((V)(bu_279)), ((V)(by_280)))))), "M", ToStr(Call(pt_30, V.Undef, Call(W_21, V.Undef, ((V)(1D)), ((V)((-0.03)))))), "L", ToStr(Call(pt_30, V.Undef, Call(W_21, V.Undef, ((V)((1D - bu_279))), ((V)(by_280))))), "\" stroke=\"#8a1c24\" stroke-width=\"0.2\"/>"));
s_295.V(Add(Add(Add(Call(heel_37, V.Undef, R_276, ((V)(22D)), ((V)(0.25)), ((V)(0.75))), Call(fblot_20, V.Undef, ((V)("diner")), ((V)(10D)), Arr(((V)("#ffffff")), ((V)("#cfcac0"))), ((V)(0.12)), ((V)(9D)))), Call(refl_35, V.Undef, ((V)(0.36)))), Call(refl_35, V.Undef, ((V)(0.12)), ((V)("#ff9aa0")))));
return Call(FL_19, V.Undef, ((V)(s_295.Str)));
return default;
}, 0, "fDiner", false);
fQuarry_40 = Fn((V _self336, int _argc337, V _a339, V _a340, V _a341, V _a342, V[] _rest338) => {
V R_343 = default;
double NU_344 = 0;
double NV_345 = 0;
double gu_346 = 0;
double gy_347 = 0;
V TC_348 = default;
JsStrBuf s_349 = null;
JsStrBuf tiles_350 = null;
JsStrBuf fx_351 = null;
JsStrBuf hi_352 = null;
JsStrBuf lo_353 = null;
V pits_354 = default;
V paw_355 = default;
if (_self336.IsNullish) _self336 = GlobalV;
R_343 = Call(rng_13, V.Undef, ((V)("quarry27")));
NU_344 = 15D;
NV_345 = 10D;
gu_346 = 0.0055;
gy_347 = 0.0085;
TC_348 = Arr(((V)("#b85a34")), ((V)("#c4663c")), ((V)("#a94f2e")), ((V)("#cf7448")), ((V)("#b9603a")), ((V)("#9e4a2c")), ((V)("#c86d40")), ((V)("#d27c52")));
s_349 = JsStrBuf.Local(string.Concat("<defs><radialGradient id=\"q27f\"><stop offset=\"0\" stop-color=\"#5a2410\" stop-opacity=\"0.38\"/><stop offset=\"1\" stop-color=\"#5a2410\" stop-opacity=\"0\"/></radialGradient><radialGradient id=\"q27l\"><stop offset=\"0\" stop-color=\"#ffc08a\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#ffc08a\" stop-opacity=\"0\"/></radialGradient></defs><rect width=\"80\" height=\"56\" fill=\"#d6bc94\"/>", ""));
s_349.V(InvokeC(Call(rep_18, V.Undef, ((V)(500D)), Fn((V _arrowThis362, int _argc356, V _a358, V _a359, V _a360, V _a361, V[] _rest357) => {
V u_363 = default;
V y_364 = default;
Tup p_365 = default;
u_363 = Call(R_343, V.Undef);
y_364 = Call(R_343, V.Undef);
p_365 = CallT(W_21, V.Undef, u_363, y_364);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, p_365.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, p_365.Get(1))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.1 * ToNum(Call(K_29, V.Undef, y_364))))))), "\" fill=\"", (LtN(Call(R_343, V.Undef), 0.5) ? "#b89a70" : "#efdcbc"), "\"/>")));
return default;
}, 0, "", true)), "join", ref _ic[15], ((V)(""))));
tiles_350 = JsStrBuf.Local("");
fx_351 = JsStrBuf.Local("");
hi_352 = JsStrBuf.Local("");
lo_353 = JsStrBuf.Local("");
pits_354 = Arr(((V)("")), ((V)("")));
{
double j_366 = 0;
j_366 = 0D;
while (true) {
if (!((j_366 < NV_345))) break;
{
double i_368 = 0;
i_368 = 0D;
while (true) {
if (!((i_368 < NU_344))) break;
double u0_370 = 0;
double u1_371 = 0;
double y0_372 = 0;
double y1_373 = 0;
double ju_374 = 0;
double jy_375 = 0;
V J_376 = default;
V P_377 = default;
V col_378 = default;
double fu_379 = 0;
double fy_380 = 0;
Tup pf_381 = default;
V k_382 = default;
u0_370 = ((i_368 / NU_344) + gu_346);
u1_371 = (((i_368 + 1D) / NU_344) - gu_346);
y0_372 = ((j_366 / NV_345) + gy_347);
y1_373 = (((j_366 + 1D) / NV_345) - gy_347);
ju_374 = (gu_346 * 0.45);
jy_375 = (gy_347 * 0.45);
J_376 = Fn((V _arrowThis389, int _argc383, V _a385, V _a386, V _a387, V _a388, V[] _rest384) => {
return ((V)(((ToNum(Call(R_343, V.Undef)) - 0.5) * 2D)));
}, 0, "", true);
P_377 = Arr(Arr(((V)((u0_370 + (ToNum(Call(J_376, V.Undef)) * ju_374)))), ((V)((y0_372 + (ToNum(Call(J_376, V.Undef)) * jy_375))))), Arr(((V)((((u0_370 + u1_371) / 2D) + (ToNum(Call(J_376, V.Undef)) * ju_374)))), ((V)((y0_372 + ((ToNum(Call(J_376, V.Undef)) * jy_375) * 0.7))))), Arr(((V)((u1_371 + (ToNum(Call(J_376, V.Undef)) * ju_374)))), ((V)((y0_372 + (ToNum(Call(J_376, V.Undef)) * jy_375))))), Arr(((V)((u1_371 + ((ToNum(Call(J_376, V.Undef)) * ju_374) * 0.7)))), ((V)((((y0_372 + y1_373) / 2D) + (ToNum(Call(J_376, V.Undef)) * jy_375))))), Arr(((V)((u1_371 + (ToNum(Call(J_376, V.Undef)) * ju_374)))), ((V)((y1_373 + (ToNum(Call(J_376, V.Undef)) * jy_375))))), Arr(((V)((((u0_370 + u1_371) / 2D) + (ToNum(Call(J_376, V.Undef)) * ju_374)))), ((V)((y1_373 + ((ToNum(Call(J_376, V.Undef)) * jy_375) * 0.7))))), Arr(((V)((u0_370 + (ToNum(Call(J_376, V.Undef)) * ju_374)))), ((V)((y1_373 + (ToNum(Call(J_376, V.Undef)) * jy_375))))), Arr(((V)((u0_370 + ((ToNum(Call(J_376, V.Undef)) * ju_374) * 0.7)))), ((V)((((y0_372 + y1_373) / 2D) + (ToNum(Call(J_376, V.Undef)) * jy_375))))));
col_378 = Call(shade_10, V.Undef, GetIdx(TC_348, ((double)(ToInt32((ToNum(Call(R_343, V.Undef)) * ToNum(GetC(TC_348, "length", ref _ic[16])))) | ToInt32(0D)))), ((V)((0.93 + (ToNum(Call(R_343, V.Undef)) * 0.12)))));
tiles_350.S(string.Concat("<path d=\"", ToStr(Call(polyW_22, V.Undef, P_377)), "\" fill=\"", ToStr(col_378), "\"/>"));
hi_352.V(Call(lineW_23, V.Undef, Arr(GetIdx(P_377, 6D), GetIdx(P_377, 7D), GetIdx(P_377, 0D), GetIdx(P_377, 1D), GetIdx(P_377, 2D))));
lo_353.V(Call(lineW_23, V.Undef, Arr(GetIdx(P_377, 2D), GetIdx(P_377, 3D), GetIdx(P_377, 4D), GetIdx(P_377, 5D), GetIdx(P_377, 6D))));
fu_379 = (u0_370 + ((u1_371 - u0_370) * (LtN(Call(R_343, V.Undef), 0.5) ? 0.25 : 0.75)));
fy_380 = (y0_372 + ((y1_373 - y0_372) * (LtN(Call(R_343, V.Undef), 0.5) ? 0.25 : 0.75)));
pf_381 = CallT(W_21, V.Undef, ((V)(fu_379)), ((V)(fy_380)));
k_382 = Call(K_29, V.Undef, ((V)(fy_380)));
fx_351.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, pf_381.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, pf_381.Get(1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.4 * ToNum(k_382)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.9 * ToNum(k_382)))))), "\" fill=\"url(#q27f)\"/>"));
if (LtN(Call(R_343, V.Undef), 0.4)) {
Tup pl_390 = default;
pl_390 = CallT(W_21, V.Undef, ((V)((u0_370 + ((u1_371 - u0_370) * (0.3 + (ToNum(Call(R_343, V.Undef)) * 0.4)))))), ((V)((y0_372 + ((y1_373 - y0_372) * (0.3 + (ToNum(Call(R_343, V.Undef)) * 0.4)))))));
fx_351.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, pl_390.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, pl_390.Get(1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.2 * ToNum(k_382)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.7 * ToNum(k_382)))))), "\" fill=\"url(#q27l)\"/>"));
}
{
double n_391 = 0;
n_391 = 0D;
while (true) {
if (!((n_391 < 4D))) break;
OpSetK(pits_354, ((V)((n_391 % 2D))), 0, Call(dotD_33, V.Undef, ((V)((u0_370 + ((u1_371 - u0_370) * (0.1 + (ToNum(Call(R_343, V.Undef)) * 0.8)))))), ((V)((y0_372 + ((y1_373 - y0_372) * (0.1 + (ToNum(Call(R_343, V.Undef)) * 0.8)))))), ((V)((0.07 + (ToNum(Call(R_343, V.Undef)) * 0.09))))));
n_391++;
}
}
i_368++;
}
}
j_366++;
}
}
s_349.S(tiles_350.Str).S(fx_351.Str).S(string.Concat("<path d=\"", ToStr(GetIdx(pits_354, 0D)), "\" fill=\"#5a2612\" opacity=\"0.6\"/><path d=\"", ToStr(GetIdx(pits_354, 1D)), "\" fill=\"#f6dcc0\" opacity=\"0.5\"/>"));
s_349.S(string.Concat("<path d=\"", hi_352.Str, "\" stroke=\"#f0a070\" stroke-width=\"0.26\" fill=\"none\" opacity=\"0.6\" stroke-linejoin=\"round\"/><path d=\"", lo_353.Str, "\" stroke=\"#6a2a12\" stroke-width=\"0.32\" fill=\"none\" opacity=\"0.55\" stroke-linejoin=\"round\"/>"));
s_349.S("<g filter=\"url(#fb1)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis399, int _argc393, V _a395, V _a396, V _a397, V _a398, V[] _rest394) => {
return Call(dot_32, V.Undef, Call(R_343, V.Undef), ((V)((0.1 + (ToNum(Call(R_343, V.Undef)) * 0.9)))), ((V)((0.5 + (ToNum(Call(R_343, V.Undef)) * 0.9)))), ((V)(string.Concat("fill=\"#f4e6d4\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.18 + (ToNum(Call(R_343, V.Undef)) * 0.15)))))), "\""))));
}, 0, "", true)), "join", ref _ic[17], ((V)("")))).S("</g>");
paw_355 = Fn((V _arrowThis409, int _argc400, V u_406, V y_407, V a_408, V _a405, V[] _rest401) => {
V p_410 = default;
double k_411 = 0;
double sq_412 = 0;
p_410 = Call(W_21, V.Undef, u_406, y_407);
k_411 = (ToNum(Call(K_29, V.Undef, y_407)) * 1.35);
sq_412 = 0.62;
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(pt_30, V.Undef, p_410)), ") scale(", ToStr(Call(n4_17, V.Undef, ((V)(k_411)))), " ", ToStr(Call(n4_17, V.Undef, ((V)((k_411 * sq_412))))), ") rotate(", ToStr(a_408), ")\" fill=\"#6a2810\" opacity=\"0.78\"><ellipse cx=\"0\" cy=\"0.5\" rx=\"0.9\" ry=\"0.75\"/><ellipse cx=\"-1\" cy=\"-0.6\" rx=\"0.32\" ry=\"0.42\"/><ellipse cx=\"-0.36\" cy=\"-1.05\" rx=\"0.32\" ry=\"0.42\"/><ellipse cx=\"0.36\" cy=\"-1.05\" rx=\"0.32\" ry=\"0.42\"/><ellipse cx=\"1\" cy=\"-0.6\" rx=\"0.32\" ry=\"0.42\"/></g>")));
return default;
}, 3, "", true);
s_349.V(Add(Add(Call(paw_355, V.Undef, ((V)(0.62)), ((V)(0.55)), ((V)(20D))), Call(paw_355, V.Undef, ((V)(0.67)), ((V)(0.42)), ((V)(30D)))), Call(paw_355, V.Undef, ((V)(0.71)), ((V)(0.29)), ((V)(22D)))));
s_349.V(Add(Call(fblot_20, V.Undef, ((V)("quarry")), ((V)(18D)), Arr(((V)("#e08a5a")), ((V)("#7a3418"))), ((V)(0.16)), ((V)(8D))), Call(refl_35, V.Undef, ((V)(0.15)), ((V)("#ffe2c8")))));
return Call(FL_19, V.Undef, ((V)(s_349.Str)));
return default;
}, 0, "fQuarry", false);
fOak_41 = Fn((V _self413, int _argc414, V _a416, V _a417, V _a418, V _a419, V[] _rest415) => {
V R_420 = default;
double NP_421 = 0;
V PC_422 = default;
JsStrBuf s_423 = null;
JsStrBuf gr_424 = null;
JsStrBuf br_425 = null;
JsStrBuf cat_426 = null;
JsStrBuf kn_427 = null;
JsStrBuf ends_428 = null;
JsStrBuf pegs_429 = null;
JsStrBuf sc_430 = null;
JsStrBuf dn_431 = null;
JsStrBuf wh_432 = null;
JsStrBuf ck_433 = null;
if (_self413.IsNullish) _self413 = GlobalV;
R_420 = Call(rng_13, V.Undef, ((V)("oak27")));
NP_421 = 10D;
PC_422 = Arr(((V)("#a88664")), ((V)("#9c7a58")), ((V)("#b39270")), ((V)("#8f6e50")), ((V)("#a5835f")), ((V)("#b99a78")), ((V)("#987454")));
s_423 = JsStrBuf.Local("<rect width=\"80\" height=\"56\" fill=\"#2e1e12\"/>");
gr_424 = new JsStrBuf("");
br_425 = new JsStrBuf("");
cat_426 = JsStrBuf.Local("");
kn_427 = JsStrBuf.Local("");
ends_428 = JsStrBuf.Local("");
pegs_429 = new JsStrBuf("");
sc_430 = JsStrBuf.Local("");
dn_431 = new JsStrBuf("");
wh_432 = new JsStrBuf("");
ck_433 = new JsStrBuf("");
{
double i_434 = 0;
i_434 = 0D;
while (true) {
if (!((i_434 < NP_421))) break;
double u0_436 = 0;
double u1_437 = 0;
double cw_438 = 0;
double y_439 = 0;
u0_436 = (i_434 / NP_421);
u1_437 = ((i_434 + 1D) / NP_421);
cw_438 = (u1_437 - u0_436);
y_439 = ((-ToNum(Call(R_420, V.Undef))) * 0.6);
while ((y_439 < 1.03)) {
double L_440 = 0;
double ya_441 = 0;
double yb_442 = 0;
V Q_443 = default;
L_440 = (0.45 + (ToNum(Call(R_420, V.Undef)) * 0.75));
ya_441 = Max(y_439, (-0.02));
yb_442 = Min((y_439 + L_440), 1.04);
Q_443 = Call(rng_13, V.Undef, ((V)(JsStrBuf.Begin().S("oakp").N(i_434).S("_").V(Call(f1_16, V.Undef, ((V)(y_439)))).End())));
s_423.S(string.Concat("<path d=\"", ToStr(Call(quadW_31, V.Undef, ((V)((u0_436 + 0.0025))), ((V)(ya_441)), ((V)((u1_437 - 0.0025))), ((V)(yb_442)))), "\" fill=\"", ToStr(Call(shade_10, V.Undef, GetIdx(PC_422, ((double)(ToInt32((ToNum(Call(Q_443, V.Undef)) * ToNum(GetC(PC_422, "length", ref _ic[18])))) | ToInt32(0D)))), ((V)((0.94 + (ToNum(Call(Q_443, V.Undef)) * 0.1)))))), "\"/>"));
Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis450, int _argc444, V _a446, V _a447, V _a448, V _a449, V[] _rest445) => {
double f_451 = 0;
double a_452 = 0;
double ph_453 = 0;
double w_454 = 0;
f_451 = (0.08 + (ToNum(Call(Q_443, V.Undef)) * 0.84));
a_452 = (0.02 + (ToNum(Call(Q_443, V.Undef)) * 0.05));
ph_453 = (ToNum(Call(Q_443, V.Undef)) * 6D);
w_454 = (1D + (ToNum(Call(Q_443, V.Undef)) * 2D));
gr_424.V(Call(crvW_24, V.Undef, Call(rep_18, V.Undef, ((V)(8D)), FnTup((V _arrowThis462, int _argc455, V j_461, V _a458, V _a459, V _a460, V[] _rest456) => {
double t_463 = 0;
t_463 = (ToNum(j_461) / 7D);
return new Tup(((V)((u0_436 + (cw_438 * Min(0.96, Max(0.04, (f_451 + (a_452 * FdLibm.Sin((((t_463 * w_454) * 3D) + ph_453)))))))))), ((V)((ya_441 + (t_463 * (yb_442 - ya_441))))));
return default;
}, 1, "", true))));
return default;
}, 0, "", true));
Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis470, int _argc464, V _a466, V _a467, V _a468, V _a469, V[] _rest465) => {
double f_471 = 0;
double t0_472 = 0;
double l_473 = 0;
f_471 = (0.05 + (ToNum(Call(Q_443, V.Undef)) * 0.9));
t0_472 = (ToNum(Call(Q_443, V.Undef)) * 0.8);
l_473 = (0.05 + (ToNum(Call(Q_443, V.Undef)) * 0.2));
br_425.V(Call(lineW_23, V.Undef, Arr(Arr(((V)((u0_436 + (cw_438 * f_471)))), ((V)((ya_441 + ((yb_442 - ya_441) * t0_472))))), Arr(((V)((u0_436 + (cw_438 * (f_471 + ((ToNum(Call(Q_443, V.Undef)) - 0.5) * 0.02)))))), ((V)((ya_441 + ((yb_442 - ya_441) * Min(1D, (t0_472 + l_473))))))))));
return default;
}, 0, "", true));
if (LtN(Call(Q_443, V.Undef), 0.45)) {
double uc_474 = 0;
double yc_475 = 0;
uc_474 = (u0_436 + (cw_438 * (0.3 + (ToNum(Call(Q_443, V.Undef)) * 0.4))));
yc_475 = (ya_441 + ((yb_442 - ya_441) * (0.2 + (ToNum(Call(Q_443, V.Undef)) * 0.5))));
{
double n_476 = 0;
n_476 = 1D;
while (true) {
if (!((n_476 <= 4D))) break;
double w_478 = 0;
double h_479 = 0;
w_478 = ((cw_438 * 0.09) * n_476);
h_479 = (0.035 * n_476);
cat_426.V(Call(crvW_24, V.Undef, Arr(Arr(((V)((uc_474 - w_478))), ((V)((yc_475 + h_479)))), Arr(((V)((uc_474 - (w_478 * 0.55)))), ((V)((yc_475 + (h_479 * 0.3))))), Arr(((V)(uc_474)), ((V)(yc_475))), Arr(((V)((uc_474 + (w_478 * 0.55)))), ((V)((yc_475 + (h_479 * 0.3))))), Arr(((V)((uc_474 + w_478))), ((V)((yc_475 + h_479)))))));
n_476++;
}
}
}
if (LtN(Call(Q_443, V.Undef), 0.4)) {
double ku_480 = 0;
double ky_481 = 0;
double r_482 = 0;
ku_480 = (u0_436 + (cw_438 * (0.25 + (ToNum(Call(Q_443, V.Undef)) * 0.5))));
ky_481 = (ya_441 + ((yb_442 - ya_441) * (0.2 + (ToNum(Call(Q_443, V.Undef)) * 0.6))));
r_482 = (0.45 + (ToNum(Call(Q_443, V.Undef)) * 0.35));
kn_427.V(Add(Add(Add(Call(dot_32, V.Undef, ((V)(ku_480)), ((V)(ky_481)), ((V)((r_482 * 1.6))), ((V)("fill=\"#6a4a30\" opacity=\"0.45\""))), Call(dot_32, V.Undef, ((V)(ku_480)), ((V)(ky_481)), ((V)(r_482)), ((V)("fill=\"#3e2616\"")))), Call(dot_32, V.Undef, ((V)(ku_480)), ((V)(ky_481)), ((V)((r_482 * 0.55))), ((V)("fill=\"#26160c\"")))), Call(dot_32, V.Undef, ((V)(ku_480)), ((V)(ky_481)), ((V)((r_482 * 1.25))), ((V)("fill=\"none\" stroke=\"#4a3020\" stroke-width=\"0.18\" opacity=\"0.7\"")))));
Call(rep_18, V.Undef, ((V)(2D)), Fn((V _arrowThis489, int _argc483, V _a485, V _a486, V _a487, V _a488, V[] _rest484) => {
ck_433.V(Call(lineW_23, V.Undef, Call(walk_36, V.Undef, Q_443, ((V)(ku_480)), ((V)(ky_481)), ((V)(((ToNum(Call(Q_443, V.Undef)) - 0.5) * 0.004))), ((V)(((LtN(Call(Q_443, V.Undef), 0.5) ? (-1D) : 1D) * 0.014))), ((V)(3D)), ((V)(0.004)))));
return default;
}, 0, "", true));
}
if (LtN(Call(Q_443, V.Undef), 0.35)) {
double cu_490 = 0;
double cy0_491 = 0;
cu_490 = (u0_436 + (cw_438 * (0.2 + (ToNum(Call(Q_443, V.Undef)) * 0.6))));
cy0_491 = (ya_441 + (((yb_442 - ya_441) * ToNum(Call(Q_443, V.Undef))) * 0.5));
ck_433.V(Call(lineW_23, V.Undef, Call(walk_36, V.Undef, Q_443, ((V)(cu_490)), ((V)(cy0_491)), ((V)(((ToNum(Call(Q_443, V.Undef)) - 0.5) * 0.003))), ((V)(0.025)), ((V)(4D)), ((V)(0.003)))));
}
{
double t_492 = 0;
t_492 = 0.12;
while (true) {
if (!((t_492 < 1D))) break;
double yy_494 = 0;
double h_495 = 0;
yy_494 = (ya_441 + ((yb_442 - ya_441) * t_492));
h_495 = (0.02 + (ToNum(Call(Q_443, V.Undef)) * 0.015));
sc_430.S(string.Concat("<path d=\"", ToStr(Call(quadW_31, V.Undef, ((V)((u0_436 + 0.003))), ((V)(yy_494)), ((V)((u1_437 - 0.003))), ((V)((yy_494 + h_495))))), "\" fill=\"", (LtN(Call(Q_443, V.Undef), 0.5) ? "#f4dcb8" : "#3a2414"), "\" opacity=\"0.08\"/>"));
t_492 = (t_492 + (0.14 + (ToNum(Call(Q_443, V.Undef)) * 0.08)));
}
}
Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis502, int _argc496, V _a498, V _a499, V _a500, V _a501, V[] _rest497) => {
V p_503 = default;
V k_504 = default;
p_503 = Call(W_21, V.Undef, ((V)((u0_436 + (cw_438 * (0.15 + (ToNum(Call(Q_443, V.Undef)) * 0.7)))))), ((V)((ya_441 + ((yb_442 - ya_441) * ToNum(Call(Q_443, V.Undef)))))));
k_504 = Call(K_29, V.Undef, ((V)((ya_441 + ((yb_442 - ya_441) * 0.5)))));
dn_431.S(string.Concat("<path d=\"M", ToStr(Call(pt_30, V.Undef, p_503)), "q", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_504)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_504)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.8 * ToNum(k_504)))))), " 0\" stroke=\"#3e2818\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.2 * ToNum(k_504)))))), "\" fill=\"none\" opacity=\"0.6\"/>"));
return default;
}, 0, "", true));
if (LtN(Call(Q_443, V.Undef), 0.3)) {
double wu_505 = 0;
double wy_506 = 0;
wu_505 = (u0_436 + (cw_438 * (0.2 + (ToNum(Call(Q_443, V.Undef)) * 0.6))));
wy_506 = (ya_441 + ((yb_442 - ya_441) * ToNum(Call(Q_443, V.Undef))));
Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis513, int _argc507, V _a509, V _a510, V _a511, V _a512, V[] _rest508) => {
return ((V)(wh_432.V(Call(dotD_33, V.Undef, ((V)((wu_505 + ((ToNum(Call(Q_443, V.Undef)) - 0.5) * 0.02)))), ((V)((wy_506 + ((ToNum(Call(Q_443, V.Undef)) - 0.5) * 0.04)))), ((V)(0.09)))).Str));
}, 0, "", true));
}
if ((y_439 > 0D)) {
ends_428.V(Call(lineW_23, V.Undef, Arr(Arr(((V)(u0_436)), ((V)(y_439))), Arr(((V)(u1_437)), ((V)(y_439))))));
}
InvokeC(Arr(((V)(y_439)), ((V)((y_439 + L_440)))), "forEach", ref _ic[20], Fn((V _arrowThis521, int _argc514, V ye_520, V _a517, V _a518, V _a519, V[] _rest515) => {
if ((GtN(ye_520, 0D) && LtN(ye_520, 1.02))) {
InvokeC(Arr(((V)(0.3)), ((V)(0.7))), "forEach", ref _ic[19], Fn((V _arrowThis529, int _argc522, V f_528, V _a525, V _a526, V _a527, V[] _rest523) => {
V ey_530 = default;
ey_530 = Add(ye_520, ((V)((SEqN(ye_520, y_439) ? 0.018 : (-0.018)))));
pegs_429.V(Call(polyW_22, V.Undef, Arr(Arr(((V)(((u0_436 + (cw_438 * ToNum(f_528))) - 0.004))), ((V)((ToNum(ey_530) - 0.006)))), Arr(((V)(((u0_436 + (cw_438 * ToNum(f_528))) + 0.004))), ((V)((ToNum(ey_530) - 0.006)))), Arr(((V)(((u0_436 + (cw_438 * ToNum(f_528))) + 0.004))), Add(ey_530, ((V)(0.006)))), Arr(((V)(((u0_436 + (cw_438 * ToNum(f_528))) - 0.004))), Add(ey_530, ((V)(0.006)))))));
return default;
}, 1, "", true));
}
return default;
}, 1, "", true));
y_439 = (y_439 + L_440);
}
i_434++;
}
}
s_423.S(sc_430.Str).S(string.Concat("<path d=\"", gr_424.Str, "\" stroke=\"#5a3c24\" stroke-width=\"0.17\" fill=\"none\" opacity=\"0.3\"/><path d=\"", br_425.Str, "\" stroke=\"#e2cfae\" stroke-width=\"0.1\" fill=\"none\" opacity=\"0.35\"/><path d=\"", cat_426.Str, "\" stroke=\"#5a3c24\" stroke-width=\"0.2\" fill=\"none\" opacity=\"0.32\"/>"));
s_423.S(kn_427.Str).S(string.Concat("<path d=\"", ck_433.Str, "\" stroke=\"#2a1a0e\" stroke-width=\"0.24\" fill=\"none\" stroke-linejoin=\"round\"/><path d=\"", ck_433.Str, "\" stroke=\"#c9a878\" stroke-width=\"0.1\" fill=\"none\" transform=\"translate(0.15 0.1)\" opacity=\"0.6\"/>")).S(dn_431.Str).S(string.Concat("<path d=\"", wh_432.Str, "\" fill=\"#24140a\"/>"));
s_423.S(string.Concat("<path d=\"", pegs_429.Str, "\" fill=\"#5a3a22\" stroke=\"#2e1c10\" stroke-width=\"0.15\"/>"));
s_423.V(Call(fblot_20, V.Undef, ((V)("oak")), ((V)(20D)), Arr(((V)("#c8b8a0")), ((V)("#6e5440")), ((V)("#b89a74"))), ((V)(0.22)), ((V)(8D))));
s_423.S(string.Concat("<path d=\"", ends_428.Str, "\" stroke=\"#2a1a0e\" stroke-width=\"0.32\" opacity=\"0.9\"/><path d=\"", ends_428.Str, "\" stroke=\"#e8cfa6\" stroke-width=\"0.12\" opacity=\"0.35\" transform=\"translate(0 0.22)\"/>"));
s_423.S(string.Concat("<path d=\"", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)((NP_421 - 1D))), Fn((V _arrowThis538, int _argc531, V i_537, V _a534, V _a535, V _a536, V[] _rest532) => {
return Call(lineW_23, V.Undef, Arr(Arr(((V)((ToNum(Add(i_537, ((V)(1D)))) / NP_421))), ((V)((-0.02)))), Arr(((V)((ToNum(Add(i_537, ((V)(1D)))) / NP_421))), ((V)(1.04)))));
}, 1, "", true)), "join", ref _ic[21], ((V)("")))), "\" stroke=\"#e8cfa6\" stroke-width=\"0.14\" opacity=\"0.3\" transform=\"translate(0.26 0)\"/>"));
s_423.V(Call(refl_35, V.Undef, ((V)(0.1)), ((V)("#fff0d8"))));
return Call(FL_19, V.Undef, ((V)(s_423.Str)));
return default;
}, 0, "fOak", false);
fCush_42 = Fn((V _self539, int _argc540, V _a542, V _a543, V _a544, V _a545, V[] _rest541) => {
V R_546 = default;
double NU_547 = 0;
double NV_548 = 0;
double y00_549 = 0;
double gu_550 = 0;
double gy_551 = 0;
double ru_552 = 0;
double ry_553 = 0;
V yj_554 = default;
V SC_555 = default;
JsStrBuf s_556 = null;
JsStrBuf gl_557 = null;
JsStrBuf pads_558 = null;
JsStrBuf clip_559 = null;
V vein_560 = default;
JsStrBuf cloud_561 = null;
JsStrBuf grey_562 = null;
JsStrBuf gold_563 = null;
JsStrBuf fine_564 = null;
if (_self539.IsNullish) _self539 = GlobalV;
R_546 = Call(rng_13, V.Undef, ((V)("cush27b")));
NU_547 = 4D;
NV_548 = 3D;
y00_549 = 0.05;
gu_550 = 0.0045;
gy_551 = 0.008;
ru_552 = 0.012;
ry_553 = 0.022;
yj_554 = Fn((V _arrowThis572, int _argc565, V j_571, V _a568, V _a569, V _a570, V[] _rest566) => {
return ((V)((y00_549 + ((ToNum(j_571) * (1D - y00_549)) / NV_548))));
}, 1, "", true);
SC_555 = Arr(((V)("#f4eee4")), ((V)("#f1eadf")), ((V)("#f6f1e8")), ((V)("#efe7da")));
s_556 = new JsStrBuf(string.Concat("<defs><radialGradient id=\"c27h\" cx=\"50%\" cy=\"62%\" r=\"65%\"><stop offset=\"0\" stop-color=\"#ffb062\" stop-opacity=\"0.2\"/><stop offset=\"1\" stop-color=\"#ffb062\" stop-opacity=\"0\"/></radialGradient>", "<linearGradient id=\"c27b\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8a5f1e\"/><stop offset=\"0.3\" stop-color=\"#f2cf7a\"/><stop offset=\"0.5\" stop-color=\"#fff0b8\"/><stop offset=\"0.7\" stop-color=\"#d9a84a\"/><stop offset=\"1\" stop-color=\"#8a5f1e\"/></linearGradient>", "<linearGradient id=\"c27g\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"0\" x2=\"30\" y2=\"0\"><stop offset=\"0\" stop-color=\"#fff4c8\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#fff4c8\" stop-opacity=\"0.95\"/><stop offset=\"1\" stop-color=\"#fff4c8\" stop-opacity=\"0\"/>", "<animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"-40 0;-40 0;110 0\" keyTimes=\"0;0.45;1\" dur=\"9s\" repeatCount=\"indefinite\"/></linearGradient></defs><rect width=\"80\" height=\"56\" fill=\"#a87a32\"/>"));
gl_557 = JsStrBuf.Local("");
{
double i_573 = 0;
i_573 = 0D;
while (true) {
if (!((i_573 <= NU_547))) break;
gl_557.V(Call(lineW_23, V.Undef, Arr(Arr(((V)((i_573 / NU_547))), ((V)(y00_549))), Arr(((V)((i_573 / NU_547))), ((V)(1.05))))));
i_573++;
}
}
{
double j_575 = 0;
j_575 = 0D;
while (true) {
if (!((j_575 <= NV_548))) break;
gl_557.V(Call(lineW_23, V.Undef, Arr(Arr(((V)((-0.02))), Call(yj_554, V.Undef, ((V)(j_575)))), Arr(((V)(1.02)), Call(yj_554, V.Undef, ((V)(j_575)))))));
j_575++;
}
}
s_556.S(string.Concat("<path d=\"", gl_557.Str, "\" stroke=\"url(#c27b)\" stroke-width=\"0.9\" fill=\"none\"/><path d=\"", gl_557.Str, "\" stroke=\"#ffb45a\" stroke-width=\"2.6\" fill=\"none\" opacity=\"0.18\" filter=\"url(#fb2)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.08;0.3;0.08")), ((V)(7D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path>"));
pads_558 = JsStrBuf.Local("");
clip_559 = JsStrBuf.Local("");
{
double j_577 = 0;
j_577 = 0D;
while (true) {
if (!((j_577 < NV_548))) break;
{
double i_579 = 0;
i_579 = 0D;
while (true) {
if (!((i_579 < NU_547))) break;
double u0_581 = 0;
double u1_582 = 0;
V y0_583 = default;
double y1_584 = 0;
double du_585 = 0;
double dy_586 = 0;
V col_587 = default;
u0_581 = ((i_579 / NU_547) + gu_550);
u1_582 = (((i_579 + 1D) / NU_547) - gu_550);
y0_583 = Add(Call(yj_554, V.Undef, ((V)(j_577))), ((V)(gy_551)));
y1_584 = (ToNum(Call(yj_554, V.Undef, ((V)((j_577 + 1D))))) - gy_551);
du_585 = (u1_582 - u0_581);
dy_586 = (y1_584 - ToNum(y0_583));
col_587 = Call(shade_10, V.Undef, GetIdx(SC_555, ((i_579 + (j_577 * 2D)) % 4D)), ((V)((0.99 + (ToNum(Call(R_546, V.Undef)) * 0.02)))));
pads_558.S(string.Concat("<path d=\"", ToStr(Call(rrW_34, V.Undef, ((V)(u0_581)), y0_583, ((V)(u1_582)), ((V)(y1_584)), ((V)(ru_552)), ((V)(ry_553)))), "\" fill=\"", ToStr(Call(shade_10, V.Undef, col_587, ((V)(0.8)))), "\"/><path d=\"", ToStr(Call(rrW_34, V.Undef, ((V)(u0_581)), y0_583, ((V)((u1_582 - (du_585 * 0.012)))), ((V)((y1_584 - (dy_586 * 0.03)))), ((V)(ru_552)), ((V)(ry_553)))), "\" fill=\"", ToStr(Call(shade_10, V.Undef, col_587, ((V)(0.92)))), "\"/>")).S(string.Concat("<path d=\"", ToStr(Call(rrW_34, V.Undef, ((V)((u0_581 + (du_585 * 0.016)))), Add(y0_583, ((V)((dy_586 * 0.025)))), ((V)((u1_582 - (du_585 * 0.02)))), ((V)((y1_584 - (dy_586 * 0.055)))), ((V)(ru_552)), ((V)(ry_553)))), "\" fill=\"", ToStr(col_587), "\"/>"));
clip_559.V(Call(rrW_34, V.Undef, ((V)((u0_581 + (du_585 * 0.016)))), Add(y0_583, ((V)((dy_586 * 0.025)))), ((V)((u1_582 - (du_585 * 0.02)))), ((V)((y1_584 - (dy_586 * 0.055)))), ((V)(ru_552)), ((V)(ry_553))));
i_579++;
}
}
j_577++;
}
}
s_556.S(string.Concat("<defs><clipPath id=\"c27c\"><path d=\"", clip_559.Str, "\"/></clipPath></defs>")).S(pads_558.Str);
vein_560 = Fn((V _arrowThis599, int _argc588, V c_594, V ph_595, V ph2_596, V amp_597, V[] _rest589) => {
V side_598 = default;
side_598 = (_argc588 > 4 ? _rest589[0] : V.Undef);
return Call(rep_18, V.Undef, ((V)(13D)), FnTup((V _arrowThis607, int _argc600, V q_606, V _a603, V _a604, V _a605, V[] _rest601) => {
double y_608 = 0;
V x_609 = default;
y_608 = ((-0.05) + (ToNum(q_606) * 0.095));
x_609 = Add(Add(Add(c_594, ((V)((ToNum(amp_597) * FdLibm.Sin(ToNum(Add(((V)((y_608 * 3.2))), ph_595))))))), ((V)((0.03 * FdLibm.Sin(ToNum(Add(((V)((y_608 * 9D))), ph2_596))))))), ((V)((0.12 * y_608))));
return new Tup((Truthy(side_598) ? ((V)((1D - ToNum(x_609)))) : x_609), ((V)(y_608)));
return default;
}, 1, "", true));
}, 5, "", true);
cloud_561 = new JsStrBuf("");
grey_562 = new JsStrBuf("");
gold_563 = new JsStrBuf("");
fine_564 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis617, int _argc610, V k_616, V _a613, V _a614, V _a615, V[] _rest611) => {
double c_618 = 0;
double ph_619 = 0;
double ph2_620 = 0;
double amp_621 = 0;
c_618 = ((0.06 + (ToNum(k_616) * 0.11)) + (ToNum(Call(R_546, V.Undef)) * 0.04));
ph_619 = (ToNum(Call(R_546, V.Undef)) * 6D);
ph2_620 = (ToNum(Call(R_546, V.Undef)) * 6D);
amp_621 = (0.04 + (ToNum(Call(R_546, V.Undef)) * 0.05));
InvokeC(Arr(((V)(0D)), ((V)(1D))), "forEach", ref _ic[23], Fn((V _arrowThis629, int _argc622, V sd_628, V _a625, V _a626, V _a627, V[] _rest623) => {
V d_630 = default;
d_630 = Call(crvW_24, V.Undef, Call(vein_560, V.Undef, ((V)(c_618)), ((V)(ph_619)), ((V)(ph2_620)), ((V)(amp_621)), sd_628));
cloud_561.V(d_630);
if (((ToNum(k_616) % 2D) == 0D)) {
gold_563.V(d_630);
} else {
grey_562.V(d_630);
}
Call(rep_18, V.Undef, ((V)(2D)), Fn((V _arrowThis637, int _argc631, V _a633, V _a634, V _a635, V _a636, V[] _rest632) => {
V P_638 = default;
double st_639 = 0;
P_638 = Call(vein_560, V.Undef, ((V)((c_618 + ((ToNum(Call(R_546, V.Undef)) - 0.5) * 0.05)))), ((V)((ph_619 + 0.4))), ((V)((ph2_620 + 1D))), ((V)((amp_621 * 0.6))), sd_628);
st_639 = (2D + ((double)(ToInt32((ToNum(Call(R_546, V.Undef)) * 6D)) | ToInt32(0D))));
fine_564.V(Call(crvW_24, V.Undef, InvokeC(P_638, "slice", ref _ic[22], ((V)(st_639)), ((V)((st_639 + 4D))))));
return default;
}, 0, "", true));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
s_556.S(string.Concat("<g clip-path=\"url(#c27c)\"><g filter=\"url(#fb2)\"><path d=\"", cloud_561.Str, "\" stroke=\"#b9b2a8\" stroke-width=\"2.2\" fill=\"none\" opacity=\"0.35\"/></g><path d=\"", grey_562.Str, "\" stroke=\"#8e877e\" stroke-width=\"0.32\" fill=\"none\" opacity=\"0.75\"/>")).S(string.Concat("<path d=\"", gold_563.Str, "\" stroke=\"#b8893a\" stroke-width=\"0.5\" fill=\"none\" opacity=\"0.5\" filter=\"url(#fb1)\"/><path d=\"", gold_563.Str, "\" stroke=\"#c99a44\" stroke-width=\"0.22\" fill=\"none\"/><path d=\"", fine_564.Str, "\" stroke=\"#9a938a\" stroke-width=\"0.13\" fill=\"none\" opacity=\"0.6\"/>")).V(Call(fblot_20, V.Undef, ((V)("cush27")), ((V)(16D)), Arr(((V)("#ffffff")), ((V)("#e8dfd0"))), ((V)(0.35)), ((V)(9D)))).S("</g>");
{
double j_640 = 0;
j_640 = 0D;
while (true) {
if (!((j_640 < NV_548))) break;
{
double i_642 = 0;
i_642 = 0D;
while (true) {
if (!((i_642 < NU_547))) break;
double u0_644 = 0;
double u1_645 = 0;
V y0_646 = default;
double y1_647 = 0;
double du_648 = 0;
double dy_649 = 0;
u0_644 = ((i_642 / NU_547) + gu_550);
u1_645 = (((i_642 + 1D) / NU_547) - gu_550);
y0_646 = Add(Call(yj_554, V.Undef, ((V)(j_640))), ((V)(gy_551)));
y1_647 = (ToNum(Call(yj_554, V.Undef, ((V)((j_640 + 1D))))) - gy_551);
du_648 = (u1_645 - u0_644);
dy_649 = (y1_647 - ToNum(y0_646));
s_556.S(string.Concat("<path d=\"", ToStr(Call(rrW_34, V.Undef, ((V)((u0_644 + (du_648 * 0.1)))), Add(y0_646, ((V)((dy_649 * 0.1)))), ((V)((u1_645 - (du_648 * 0.2)))), ((V)((y1_647 - (dy_649 * 0.32)))), ((V)((ru_552 * 3D))), ((V)((ry_553 * 3D))))), "\" fill=\"#ffffff\" opacity=\"0.22\" filter=\"url(#fb2)\"/>")).S(string.Concat("<path d=\"", ToStr(Call(lineW_23, V.Undef, Arr(Arr(((V)((u0_644 + (du_648 * 0.018)))), ((V)((y1_647 - (dy_649 * 0.15))))), Arr(((V)((u0_644 + (du_648 * 0.018)))), Add(y0_646, ((V)((dy_649 * 0.06))))), Arr(((V)((u0_644 + (du_648 * 0.05)))), Add(y0_646, ((V)((dy_649 * 0.028))))), Arr(((V)((u1_645 - (du_648 * 0.06)))), Add(y0_646, ((V)((dy_649 * 0.028)))))))), "\" stroke=\"#ffffff\" stroke-width=\"0.32\" fill=\"none\" opacity=\"0.8\" stroke-linecap=\"round\"/>"));
i_642++;
}
}
j_640++;
}
}
s_556.S(string.Concat("<path d=\"", gl_557.Str, "\" stroke=\"#fff3c8\" stroke-width=\"0.14\" fill=\"none\" opacity=\"0.8\" transform=\"translate(-0.08 -0.1)\"/><path d=\"", gl_557.Str, "\" stroke=\"url(#c27g)\" stroke-width=\"0.6\" fill=\"none\"/>"));
{
double j_650 = 0;
j_650 = 1D;
while (true) {
if (!((j_650 < NV_548))) break;
{
double i_652 = 0;
i_652 = 1D;
while (true) {
if (!((i_652 < NU_547))) break;
double u_654 = 0;
V y_655 = default;
double a_656 = 0;
double b2_657 = 0;
V D_658 = default;
V di_659 = default;
Tup p_660 = default;
V k_661 = default;
u_654 = (i_652 / NU_547);
y_655 = Call(yj_554, V.Undef, ((V)(j_650)));
a_656 = 0.016;
b2_657 = 0.03;
D_658 = Call(polyW_22, V.Undef, Arr(Arr(((V)(u_654)), ((V)((ToNum(y_655) - b2_657)))), Arr(((V)((u_654 + a_656))), y_655), Arr(((V)(u_654)), Add(y_655, ((V)(b2_657)))), Arr(((V)((u_654 - a_656))), y_655)));
di_659 = Call(polyW_22, V.Undef, Arr(Arr(((V)(u_654)), ((V)((ToNum(y_655) - (b2_657 * 0.5))))), Arr(((V)((u_654 + (a_656 * 0.5)))), y_655), Arr(((V)(u_654)), Add(y_655, ((V)((b2_657 * 0.5))))), Arr(((V)((u_654 - (a_656 * 0.5)))), y_655)));
p_660 = CallT(W_21, V.Undef, ((V)(u_654)), y_655);
k_661 = Call(K_29, V.Undef, y_655);
s_556.S(string.Concat("<path d=\"", ToStr(D_658), "\" fill=\"#000000\" opacity=\"0.25\" transform=\"translate(0.25 0.3)\" filter=\"url(#fb1)\"/><path d=\"", ToStr(D_658), "\" fill=\"url(#c27b)\" stroke=\"#7a5418\" stroke-width=\"0.15\"/><path d=\"", ToStr(di_659), "\" fill=\"#f6efe2\"/>")).S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(p_660.Get(0)) - (1.6 * ToNum(k_661))))))), " ", ToStr(Call(f1_16, V.Undef, p_660.Get(1))), "H", ToStr(Call(f1_16, V.Undef, Add(p_660.Get(0), ((V)((1.6 * ToNum(k_661))))))), "M", ToStr(Call(f1_16, V.Undef, p_660.Get(0))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(p_660.Get(1)) - (0.9 * ToNum(k_661))))))), "V", ToStr(Call(f1_16, V.Undef, Add(p_660.Get(1), ((V)((0.9 * ToNum(k_661))))))), "\" stroke=\"#ffffff\" stroke-width=\"0.2\" stroke-linecap=\"round\" opacity=\"0\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0;0;0.95;0")), ((V)(6D)), ((V)(((-(i_652 + j_650)) * 1.3))), ((V)(" keyTimes=\"0;0.7;0.8;1\"")))), "</path>"));
i_652++;
}
}
j_650++;
}
}
s_556.S(string.Concat("<path d=\"", ToStr(TR_26), "\" fill=\"url(#c27h)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.35;1;0.35")), ((V)(8D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path>"));
InvokeC(Arr(Arr(((V)(0.4)), ((V)(0.66)), ((V)(0D))), Arr(((V)(0.72)), ((V)(0.4)), ((V)(3D)))), "forEach", ref _ic[24], Fn((V _arrowThis675, int _argc662, V _a664, V _a665, V _a666, V _a667, V[] _rest663) => {
Tup p_676 = default;
V k_677 = default;
V KT_678 = default;
V A_679 = default;
V u_670 = default;
V y_672 = default;
V b_674 = default;
{ V _t668 = ListOf(_a664);
{ V _t669 = GetIdx(_t668, 0D);
u_670 = _t669; }
{ V _t671 = GetIdx(_t668, 1D);
y_672 = _t671; }
{ V _t673 = GetIdx(_t668, 2D);
b_674 = _t673; }
}
p_676 = CallT(W_21, V.Undef, u_670, y_672);
k_677 = Call(K_29, V.Undef, y_672);
KT_678 = ((V)(" keyTimes=\"0;0.2;0.55;1\""));
A_679 = Fn((V _arrowThis688, int _argc680, V at_686, V v_687, V _a684, V _a685, V[] _rest681) => {
return ((V)(string.Concat("<animate attributeName=\"", ToStr(at_686), "\" values=\"", ToStr(v_687), "\"", ToStr(KT_678), " dur=\"6s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)((-ToNum(b_674)))))), "s\" repeatCount=\"indefinite\"/>")));
}, 2, "", true);
s_556.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, p_676.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, p_676.Get(1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((2.2 * ToNum(k_677)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D * ToNum(k_677)))))), "\" fill=\"#8a7a62\" opacity=\"0\" filter=\"url(#fb1)\">", ToStr(Call(A_679, V.Undef, ((V)("opacity")), ((V)("0;0.22;0;0")))), "</ellipse>")).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, p_676.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, p_676.Get(1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_677)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.28 * ToNum(k_677)))))), "\" fill=\"none\" stroke=\"#ffe2a8\" stroke-width=\"0.28\" opacity=\"0\">", ToStr(Call(A_679, V.Undef, ((V)("rx")), ((V)(string.Concat(ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_677)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_677)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((3.8 * ToNum(k_677)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((3.8 * ToNum(k_677))))))))))), ToStr(Call(A_679, V.Undef, ((V)("ry")), ((V)(string.Concat(ToStr(Call(f1_16, V.Undef, ((V)((0.28 * ToNum(k_677)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((0.28 * ToNum(k_677)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((1.8 * ToNum(k_677)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((1.8 * ToNum(k_677))))))))))), ToStr(Call(A_679, V.Undef, ((V)("opacity")), ((V)("0;0.8;0;0")))), "</ellipse>"));
return default;
}, 1, "", true));
s_556.S(string.Concat("<path d=\"", ToStr(Call(quadW_31, V.Undef, ((V)((-0.02))), ((V)((-0.03))), ((V)(1.02)), ((V)((y00_549 - 0.006))))), "\" fill=\"#2a1e14\"/><path d=\"", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(90D)), Fn((V _arrowThis696, int _argc689, V i_695, V _a692, V _a693, V _a694, V[] _rest690) => {
return Call(lineW_23, V.Undef, Arr(Arr(((V)(((ToNum(i_695) / 90D) + 0.003))), ((V)(0.006))), Arr(((V)(((ToNum(i_695) / 90D) + 0.003))), ((V)((y00_549 - 0.014))))));
}, 1, "", true)), "join", ref _ic[25], ((V)("")))), "\" stroke=\"#b8893a\" stroke-width=\"0.14\" opacity=\"0.7\"/>")).S(string.Concat("<path d=\"", ToStr(Call(lineW_23, V.Undef, Arr(Arr(((V)((-0.02))), ((V)(0.003))), Arr(((V)(1.02)), ((V)(0.003)))))), "\" stroke=\"#d9a84a\" stroke-width=\"0.3\"/><path d=\"", ToStr(Call(lineW_23, V.Undef, Arr(Arr(((V)((-0.02))), ((V)((y00_549 - 0.006)))), Arr(((V)(1.02)), ((V)((y00_549 - 0.006))))))), "\" stroke=\"url(#c27b)\" stroke-width=\"0.6\"/>"));
s_556.S(string.Concat("<path d=\"", ToStr(Call(lineW_23, V.Undef, Arr(Arr(((V)(0D)), ((V)((y00_549 - 0.002)))), Arr(((V)(1D)), ((V)((y00_549 - 0.002))))))), "\" stroke=\"#ffd99a\" stroke-width=\"1.8\" opacity=\"0.35\" filter=\"url(#fb2)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.2;0.5;0.2")), ((V)(4D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path><path d=\"", ToStr(Call(lineW_23, V.Undef, Arr(Arr(((V)(0D)), ((V)((y00_549 - 0.002)))), Arr(((V)(1D)), ((V)((y00_549 - 0.002))))))), "\" stroke=\"#fff1cf\" stroke-width=\"0.2\"/>"));
Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis704, int _argc697, V i_703, V _a700, V _a701, V _a702, V[] _rest698) => {
double u_705 = 0;
V d_706 = default;
double dur_707 = 0;
double b_708 = 0;
u_705 = ((0.08 + (ToNum(i_703) * 0.14)) + ((ToNum(Call(R_546, V.Undef)) - 0.5) * 0.04));
d_706 = Call(crvW_24, V.Undef, Arr(Arr(((V)(u_705)), ((V)(0.95))), Arr(((V)((u_705 + ((0.5 - u_705) * 0.12)))), ((V)(0.6))), Arr(((V)((u_705 + ((0.5 - u_705) * 0.06)))), ((V)(0.3))), Arr(((V)(u_705)), ((V)((y00_549 + 0.008))))));
dur_707 = (5D + (ToNum(Call(R_546, V.Undef)) * 2D));
b_708 = ((-ToNum(Call(R_546, V.Undef))) * dur_707);
Call(rep_18, V.Undef, ((V)(2D)), Fn((V _arrowThis716, int _argc709, V q_715, V _a712, V _a713, V _a714, V[] _rest710) => {
double bb_717 = 0;
bb_717 = (b_708 - ((ToNum(q_715) * dur_707) / 2D));
s_556.S(string.Concat("<circle r=\"0.26\" fill=\"#ffe7a8\"><animateMotion path=\"", ToStr(d_706), "\" dur=\"", ToStr(Call(n4_17, V.Undef, ((V)(dur_707)))), "s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)(bb_717)))), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"r\" values=\"0.3;0.22;0.08\" dur=\"", ToStr(Call(n4_17, V.Undef, ((V)(dur_707)))), "s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)(bb_717)))), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0;0.9;0.9;0\" keyTimes=\"0;0.12;0.85;1\" dur=\"", ToStr(Call(n4_17, V.Undef, ((V)(dur_707)))), "s\" begin=\"", ToStr(Call(n4_17, V.Undef, ((V)(bb_717)))), "s\" repeatCount=\"indefinite\"/></circle>"));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
s_556.V(Call(refl_35, V.Undef, ((V)(0.34)), ((V)("#fffaf0"))));
return Call(FL_19, V.Undef, ((V)(s_556.Str)));
return default;
}, 0, "fCush", false);
cAcou_58 = Fn((V _self718, int _argc719, V G_725, V _a722, V _a723, V _a724, V[] _rest720) => {
V R_726 = default;
double NU_727 = 0;
double NT_728 = 0;
double du_729 = 0;
double dt_730 = 0;
V TC_731 = default;
V gk_732 = default;
V MI_733 = default;
V SG_734 = default;
V FN_735 = default;
JsStrBuf s_736 = null;
JsStrBuf fis_737 = null;
JsStrBuf pin_738 = null;
JsStrBuf eD_739 = null;
JsStrBuf eL_740 = null;
JsStrBuf ov_741 = null;
JsStrBuf gu_742 = null;
if (_self718.IsNullish) _self718 = GlobalV;
R_726 = Call(rng_13, V.Undef, ((V)("acou27")));
NU_727 = 14D;
NT_728 = 5D;
du_729 = (1D / NU_727);
dt_730 = (1D / NT_728);
TC_731 = Arr(((V)("#e8e2cf")), ((V)("#e3dcc6")), ((V)("#ece7d7")), ((V)("#ded6bf")));
gk_732 = Fn((V _arrowThis751, int _argc743, V u_749, V t_750, V _a747, V _a748, V[] _rest744) => {
return ((V)(Max(0D, (1D - Hypot(((ToNum(u_749) - 0.18) / 0.26), ((ToNum(t_750) - 0.72) / 0.45))))));
}, 2, "", true);
MI_733 = Arr(((V)(4D)), ((V)(2D)));
SG_734 = Arr(((V)(9D)), ((V)(3D)));
FN_735 = Arr(((V)(2D)), ((V)(3D)));
s_736 = JsStrBuf.Local(string.Concat("<path d=\"", ToStr(GetC(G_725, "tr", ref _ic[26])), "\" fill=\"#1c1813\"/>"));
fis_737 = new JsStrBuf("");
pin_738 = new JsStrBuf("");
eD_739 = JsStrBuf.Local("");
eL_740 = JsStrBuf.Local("");
ov_741 = JsStrBuf.Local("");
{
V j_752 = default;
j_752 = ((V)(0D));
while (true) {
V j_752_it = j_752;
if (!(LtN(j_752_it, NT_728))) break;
{
V i_754 = default;
i_754 = ((V)(0D));
while (true) {
V i_754_it = i_754;
if (!(LtN(i_754_it, NU_727))) break;
double u0_756 = 0;
double u1_757 = 0;
double t0_758 = 0;
double t1_759 = 0;
V @is_760 = default;
u0_756 = (ToNum(i_754_it) * du_729);
u1_757 = (u0_756 + du_729);
t0_758 = (ToNum(j_752_it) * dt_730);
t1_759 = (t0_758 + dt_730);
@is_760 = Fn((V _arrowThis768, int _argc761, V A_767, V _a764, V _a765, V _a766, V[] _rest762) => {
return ((SEq(GetIdx(A_767, 0D), i_754_it) && SEq(GetIdx(A_767, 1D), j_752_it)) ? V.True : V.False);
}, 1, "", true);
if (Truthy(((Call(@is_760, V.Undef, MI_733) is var _t769 && Truthy(_t769) ? _t769 : Call(@is_760, V.Undef, FN_735)) is var _t770 && Truthy(_t770) ? _t770 : Call(@is_760, V.Undef, SG_734)))) {
goto _cont755;
}
s_736.S(string.Concat("<path d=\"", ToStr(InvokeC(G_725, "quad", ref _ic[27], ((V)(u0_756)), ((V)(t0_758)), ((V)(u1_757)), ((V)(t1_759)))), "\" fill=\"", ToStr(Call(shade_10, V.Undef, GetIdx(TC_731, ((double)(ToInt32((ToNum(Call(R_726, V.Undef)) * 4D)) | ToInt32(0D)))), ((V)(((1D - (0.14 * H771((u0_756 + (du_729 / 2D)), (t0_758 + (dt_730 / 2D))))) - (ToNum(Call(R_726, V.Undef)) * 0.03)))))), "\"/>"));
Call(rep_18, V.Undef, ((V)(11D)), Fn((V _arrowThis778, int _argc772, V _a774, V _a775, V _a776, V _a777, V[] _rest773) => {
V P_779 = default;
double l_780 = 0;
double a_781 = 0;
P_779 = Call(cE_49, V.Undef, G_725, ((V)((u0_756 + (du_729 * (0.06 + (ToNum(Call(R_726, V.Undef)) * 0.88)))))), ((V)((t0_758 + (dt_730 * (0.1 + (ToNum(Call(R_726, V.Undef)) * 0.8)))))));
l_780 = ((1.4 + (ToNum(Call(R_726, V.Undef)) * 2.2)) * ToNum(GetC(P_779, "z", ref _ic[28])));
a_781 = (ToNum(Call(R_726, V.Undef)) * PI_11);
fis_737.S(string.Concat("M", ToStr(Call(f1_16, V.Undef, GetC(P_779, "x", ref _ic[29]))), " ", ToStr(Call(f1_16, V.Undef, GetC(P_779, "y", ref _ic[30]))), "q", ToStr(Call(f1_16, V.Undef, ((V)((((FdLibm.Cos(a_781) * l_780) * 0.5) + ((ToNum(Call(R_726, V.Undef)) - 0.5) * ToNum(GetC(P_779, "z", ref _ic[31])))))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((((FdLibm.Sin(a_781) * l_780) * 0.5) * ToNum(GetC(P_779, "q", ref _ic[32]))))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((FdLibm.Cos(a_781) * l_780))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((FdLibm.Sin(a_781) * l_780) * ToNum(GetC(P_779, "q", ref _ic[33])))))))));
return default;
}, 0, "", true));
Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis788, int _argc782, V _a784, V _a785, V _a786, V _a787, V[] _rest783) => {
V P_789 = default;
P_789 = Call(cE_49, V.Undef, G_725, ((V)((u0_756 + (du_729 * (0.05 + (ToNum(Call(R_726, V.Undef)) * 0.9)))))), ((V)((t0_758 + (dt_730 * (0.08 + (ToNum(Call(R_726, V.Undef)) * 0.84)))))));
pin_738.V(Call(cD_51, V.Undef, GetC(P_789, "x", ref _ic[34]), GetC(P_789, "y", ref _ic[35]), ((V)((0.22 * ToNum(GetC(P_789, "z", ref _ic[36]))))), ((V)(((0.22 * ToNum(GetC(P_789, "z", ref _ic[37]))) * ToNum(GetC(P_789, "q", ref _ic[38])))))));
return default;
}, 0, "", true));
eD_739.S("M").V(InvokeC(G_725, "P", ref _ic[39], ((V)(u0_756)), ((V)((t0_758 + (dt_730 * 0.05)))))).S("L").V(InvokeC(G_725, "P", ref _ic[40], ((V)(u1_757)), ((V)((t0_758 + (dt_730 * 0.05))))));
eL_740.S("M").V(InvokeC(G_725, "P", ref _ic[41], ((V)(u0_756)), ((V)((t1_759 - (dt_730 * 0.05)))))).S("L").V(InvokeC(G_725, "P", ref _ic[42], ((V)(u1_757)), ((V)((t1_759 - (dt_730 * 0.05))))));
_cont755: ;
i_754 = i_754_it;
PostInc(ref i_754, 1D);
}
}
j_752 = j_752_it;
PostInc(ref j_752, 1D);
}
}
s_736.S(string.Concat("<path d=\"", fis_737.Str, "\" stroke=\"#a59a80\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.42 * ToNum(GetC(G_725, "s", ref _ic[43]))))))), "\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.75\"/><path d=\"", pin_738.Str, "\" fill=\"#9d927a\" opacity=\"0.7\"/>")).S(string.Concat("<path d=\"", eD_739.Str, "\" stroke=\"#a89c80\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.7 * ToNum(GetC(G_725, "s", ref _ic[44]))))))), "\" opacity=\"0.5\"/><path d=\"", eL_740.Str, "\" stroke=\"#fbf8ef\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(GetC(G_725, "s", ref _ic[45]))))))), "\" opacity=\"0.6\"/>"));
s_736.V(Add(Add(Call(cStain_56, V.Undef, G_725, ((V)(0.47)), ((V)(0.58)), ((V)(30D)), ((V)("ks1"))), Call(cStain_56, V.Undef, G_725, ((V)(0.83)), ((V)(0.3)), ((V)(20D)), ((V)("ks2")))), Call(cStain_56, V.Undef, G_725, ((V)(0.58)), ((V)(0.2)), ((V)(12D)), ((V)("ks4")))));
s_736.S("<g filter=\"url(#cb6)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis796, int _argc790, V _a792, V _a793, V _a794, V _a795, V[] _rest791) => {
V P_797 = default;
P_797 = Call(cE_49, V.Undef, G_725, ((V)((0.04 + (ToNum(Call(R_726, V.Undef)) * 0.32)))), ((V)((0.5 + (ToNum(Call(R_726, V.Undef)) * 0.5)))));
return Call(cEl_52, V.Undef, P_797, ((V)(((14D + (ToNum(Call(R_726, V.Undef)) * 20D)) * ToNum(GetC(P_797, "z", ref _ic[46]))))), ((V)(((3D + (ToNum(Call(R_726, V.Undef)) * 3D)) * ToNum(GetC(P_797, "z", ref _ic[47]))))), ((V)(string.Concat("fill=\"#a07a34\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.12 + (ToNum(Call(R_726, V.Undef)) * 0.12)))))), "\""))));
return default;
}, 0, "", true)), "join", ref _ic[48], ((V)("")))).S("</g>");
s_736.V(InvokeC(Call(rep_18, V.Undef, ((V)(80D)), Fn((V _arrowThis804, int _argc798, V _a800, V _a801, V _a802, V _a803, V[] _rest799) => {
double u_805 = 0;
double t_806 = 0;
V P_807 = default;
u_805 = (0.02 + (ToNum(Call(R_726, V.Undef)) * 0.38));
t_806 = (0.42 + (ToNum(Call(R_726, V.Undef)) * 0.58));
P_807 = Call(cE_49, V.Undef, G_725, ((V)(u_805)), ((V)(t_806)));
return ((H771(u_805, t_806) > (ToNum(Call(R_726, V.Undef)) * 0.8)) ? Call(cEl_52, V.Undef, P_807, ((V)((0.3 * ToNum(GetC(P_807, "z", ref _ic[49]))))), ((V)(((0.3 * ToNum(GetC(P_807, "z", ref _ic[50]))) * ToNum(GetC(P_807, "q", ref _ic[51]))))), ((V)("fill=\"#6e4c1a\" opacity=\"0.6\""))) : ((V)("")));
return default;
}, 0, "", true)), "join", ref _ic[52], ((V)(""))));
{
double u0_808 = 0;
double t0_809 = 0;
V A_810 = default;
V a_811 = default;
V b_812 = default;
V z_813 = default;
V w_814 = default;
u0_808 = (ToNum(GetIdx(MI_733, 0D)) * du_729);
t0_809 = (ToNum(GetIdx(MI_733, 1D)) * dt_730);
A_810 = Fn((V _arrowThis823, int _argc815, V f_821, V g_822, V _a819, V _a820, V[] _rest816) => {
return Call(cE_49, V.Undef, G_725, ((V)((u0_808 + (du_729 * ToNum(f_821))))), ((V)((t0_809 + (dt_730 * ToNum(g_822))))));
}, 2, "", true);
s_736.S(string.Concat("<path d=\"", ToStr(InvokeC(G_725, "quad", ref _ic[53], ((V)((u0_808 - 0.01))), ((V)((t0_809 + (dt_730 * 0.2)))), ((V)(((u0_808 + du_729) + 0.01))), ((V)((t0_809 + (dt_730 * 0.46)))))), "\" fill=\"#5c5850\"/><path d=\"M", ToStr(InvokeC(G_725, "P", ref _ic[54], ((V)(u0_808)), ((V)((t0_809 + (dt_730 * 0.2)))))), "L", ToStr(InvokeC(G_725, "P", ref _ic[55], ((V)((u0_808 + du_729))), ((V)((t0_809 + (dt_730 * 0.2)))))), "\" stroke=\"#9a958a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(GetC(G_725, "s", ref _ic[56]))))))), "\"/>")).S("<g filter=\"url(#cb1)\">").V(InvokeC(InvokeC(Arr(Arr(((V)(0.08)), ((V)(0.75))), Arr(((V)(0.9)), ((V)(0.8))), Arr(((V)(0.2)), ((V)(0.95)))), "map", ref _ic[59], Fn((V _arrowThis835, int _argc824, V _a826, V _a827, V _a828, V _a829, V[] _rest825) => {
V P_836 = default;
V f_832 = default;
V g_834 = default;
{ V _t830 = ListOf(_a826);
{ V _t831 = GetIdx(_t830, 0D);
f_832 = _t831; }
{ V _t833 = GetIdx(_t830, 1D);
g_834 = _t833; }
}
P_836 = Call(A_810, V.Undef, f_832, g_834);
return Call(cEl_52, V.Undef, P_836, ((V)((4D * ToNum(GetC(P_836, "z", ref _ic[57]))))), ((V)((1.4 * ToNum(GetC(P_836, "z", ref _ic[58]))))), ((V)("fill=\"#e6a49a\" opacity=\"0.8\"")));
return default;
}, 1, "", true)), "join", ref _ic[60], ((V)("")))).S("</g>");
a_811 = Call(A_810, V.Undef, ((V)(0.25)), ((V)(0.55)));
b_812 = Call(A_810, V.Undef, ((V)(0.7)), ((V)(0.62)));
z_813 = GetC(a_811, "z", ref _ic[61]);
w_814 = ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, GetC(a_811, "x", ref _ic[62]))), " ", ToStr(Call(f1_16, V.Undef, GetC(a_811, "y", ref _ic[63]))), "C", ToStr(Call(f1_16, V.Undef, Add(GetC(a_811, "x", ref _ic[64]), ((V)((5D * ToNum(z_813))))))), " ", ToStr(Call(f1_16, V.Undef, Add(GetC(a_811, "y", ref _ic[65]), ((V)((13D * ToNum(z_813))))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetC(b_812, "x", ref _ic[66])) - (4D * ToNum(z_813))))))), " ", ToStr(Call(f1_16, V.Undef, Add(GetC(b_812, "y", ref _ic[67]), ((V)((15D * ToNum(z_813))))))), " ", ToStr(Call(f1_16, V.Undef, GetC(b_812, "x", ref _ic[68]))), " ", ToStr(Call(f1_16, V.Undef, GetC(b_812, "y", ref _ic[69]))))));
ov_741.S(string.Concat("<g>", ToStr(Call(at_47, V.Undef, ((V)("rotate")), ((V)(string.Concat("-4 ", ToStr(Call(f1_16, V.Undef, GetC(a_811, "x", ref _ic[70]))), " ", ToStr(Call(f1_16, V.Undef, GetC(a_811, "y", ref _ic[71]))), ";5 ", ToStr(Call(f1_16, V.Undef, GetC(a_811, "x", ref _ic[72]))), " ", ToStr(Call(f1_16, V.Undef, GetC(a_811, "y", ref _ic[73]))), ";-4 ", ToStr(Call(f1_16, V.Undef, GetC(a_811, "x", ref _ic[74]))), " ", ToStr(Call(f1_16, V.Undef, GetC(a_811, "y", ref _ic[75])))))), ((V)(6.5)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "<path d=\"", ToStr(w_814), "\" stroke=\"#2e2a24\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.3 * ToNum(z_813)))))), "\" fill=\"none\"/><path d=\"", ToStr(w_814), "\" stroke=\"#d9d2c0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.8 * ToNum(z_813)))))), "\" fill=\"none\"/></g>"));
}
{
double u0_837 = 0;
double t0_838 = 0;
double ua_839 = 0;
double ub_840 = 0;
double ta_841 = 0;
double tb_842 = 0;
V c_843 = default;
V z_844 = default;
double w_845 = 0;
double h_846 = 0;
double rb_847 = 0;
double sy_848 = 0;
V bl_849 = default;
V blades_850 = default;
JsStrBuf L_851 = null;
V box_852 = default;
V dp_853 = default;
V y0_854 = default;
V KT_855 = default;
u0_837 = (ToNum(GetIdx(FN_735, 0D)) * du_729);
t0_838 = (ToNum(GetIdx(FN_735, 1D)) * dt_730);
ua_839 = (u0_837 + (du_729 * 0.13));
ub_840 = (u0_837 + (du_729 * 0.87));
ta_841 = (t0_838 + (dt_730 * 0.2));
tb_842 = (t0_838 + (dt_730 * 0.8));
c_843 = Call(cE_49, V.Undef, G_725, ((V)((u0_837 + (du_729 / 2D)))), ((V)((t0_838 + (dt_730 / 2D)))));
z_844 = GetC(c_843, "z", ref _ic[76]);
w_845 = (ToNum(InvokeC(G_725, "x", ref _ic[78], ((V)(ub_840)), GetC(c_843, "y", ref _ic[77]))) - ToNum(InvokeC(G_725, "x", ref _ic[80], ((V)(ua_839)), GetC(c_843, "y", ref _ic[79]))));
h_846 = (ToNum(InvokeC(G_725, "y", ref _ic[81], ((V)(tb_842)))) - ToNum(InvokeC(G_725, "y", ref _ic[82], ((V)(ta_841)))));
rb_847 = (w_845 * 0.42);
sy_848 = (h_846 / w_845);
bl_849 = ((V)(string.Concat("M0 0C", ToStr(Call(f1_16, V.Undef, ((V)(((-0.42) * rb_847))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.25) * rb_847))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.36) * rb_847))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.95) * rb_847))))), " 0 ", ToStr(Call(f1_16, V.Undef, ((V)((-rb_847))))), "C", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * rb_847))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.92) * rb_847))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.22 * rb_847))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.3) * rb_847))))), " 0 0Z")));
blades_850 = InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis863, int _argc856, V k_862, V _a859, V _a860, V _a861, V[] _rest857) => {
return ((V)(string.Concat("<path d=\"", ToStr(bl_849), "\" transform=\"rotate(", NumStr((ToNum(k_862) * 90D)), ")\" fill=\"#7e6c4c\" stroke=\"#4a3c26\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(z_844)))))), "\"/>")));
}, 1, "", true)), "join", ref _ic[83], ((V)("")));
L_851 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis871, int _argc864, V k_870, V _a867, V _a868, V _a869, V[] _rest865) => {
double t_872 = 0;
t_872 = (ta_841 + (((tb_842 - ta_841) * ToNum(Add(k_870, ((V)(1D))))) / 6D));
L_851.S("M").V(InvokeC(G_725, "P", ref _ic[84], ((V)(ua_839)), ((V)(t_872)))).S("L").V(InvokeC(G_725, "P", ref _ic[85], ((V)(ub_840)), ((V)(t_872))));
return default;
}, 1, "", true));
box_852 = ((V)(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(InvokeC(G_725, "quad", ref _ic[86], ((V)(u0_837)), ((V)(t0_838)), ((V)((u0_837 + du_729))), ((V)((t0_838 + dt_730))))), "\" fill=\"#d2c7a8\" stroke=\"#8c7a52\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(GetC(G_725, "s", ref _ic[87]))))))), "\"/><path d=\"", ToStr(InvokeC(G_725, "quad", ref _ic[88], ((V)((u0_837 + (du_729 * 0.05)))), ((V)((t0_838 + (dt_730 * 0.09)))), ((V)((u0_837 + (du_729 * 0.95)))), ((V)((t0_838 + (dt_730 * 0.91)))))), "\" fill=\"none\" stroke=\"#f0e8d0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(GetC(G_725, "s", ref _ic[89]))))))), "\"/>")).S(string.Concat("<defs><clipPath id=\"k27f\"><path d=\"", ToStr(InvokeC(G_725, "quad", ref _ic[90], ((V)(ua_839)), ((V)(ta_841)), ((V)(ub_840)), ((V)(tb_842)))), "\"/></clipPath></defs><path d=\"", ToStr(InvokeC(G_725, "quad", ref _ic[91], ((V)(ua_839)), ((V)(ta_841)), ((V)(ub_840)), ((V)(tb_842)))), "\" fill=\"#1e1810\"/>")).S(string.Concat("<g clip-path=\"url(#k27f)\"><g transform=\"translate(", ToStr(Call(f1_16, V.Undef, GetC(c_843, "x", ref _ic[92]))), " ", ToStr(Call(f1_16, V.Undef, GetC(c_843, "y", ref _ic[93]))), ") scale(1 ", ToStr(Call(n4_17, V.Undef, ((V)(sy_848)))), ")\"><circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)(rb_847)))), "\" fill=\"#8a7650\" opacity=\"0.22\"/><g>", ToStr(Call(at_47, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(0.9)), ((V)(0D)), ((V)("")))), ToStr(blades_850), "</g><circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((rb_847 * 0.17))))), "\" fill=\"#3a3024\" stroke=\"#9a8660\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(z_844)))))), "\"/></g></g>")).S(string.Concat("<path d=\"", L_851.Str, "\" stroke=\"#4a3a20\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.5 * ToNum(z_844)))))), "\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(z_844)))))), ")\"/><path d=\"", L_851.Str, "\" stroke=\"#c9bc98\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D * ToNum(z_844)))))), "\"/><path d=\"", L_851.Str, "\" stroke=\"#efe6cc\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(z_844)))))), "\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.3) * ToNum(z_844)))))), ")\"/>")).S("<g filter=\"url(#cb1)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis879, int _argc873, V _a875, V _a876, V _a877, V _a878, V[] _rest874) => {
V P_880 = default;
P_880 = Call(cE_49, V.Undef, G_725, ((V)((ua_839 + ((ub_840 - ua_839) * ToNum(Call(R_726, V.Undef)))))), ((V)((ta_841 + ((tb_842 - ta_841) * ToNum(Call(R_726, V.Undef)))))));
return Call(cEl_52, V.Undef, P_880, ((V)(((1.5 + (ToNum(Call(R_726, V.Undef)) * 2D)) * ToNum(GetC(P_880, "z", ref _ic[94]))))), ((V)((0.6 * ToNum(GetC(P_880, "z", ref _ic[95]))))), ((V)(string.Concat("fill=\"#6a4e1e\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 + (ToNum(Call(R_726, V.Undef)) * 0.3)))))), "\""))));
return default;
}, 0, "", true)), "join", ref _ic[96], ((V)("")))).S("</g>").End()));
s_736.S(string.Concat("<g>", ToStr(Call(at_47, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;0 0;", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(z_844)))))), " 0;", ToStr(Call(f1_16, V.Undef, ((V)(((-0.4) * ToNum(z_844)))))), " 0;", ToStr(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(z_844)))))), " 0;0 0"))), ((V)(3.4)), ((V)(0D)), ((V)(" keyTimes=\"0;0.72;0.78;0.84;0.9;1\"")))), ToStr(box_852), "</g>"));
dp_853 = Call(cE_49, V.Undef, G_725, ((V)((u0_837 + (du_729 * 0.6)))), ((V)((t0_838 + dt_730))));
y0_854 = GetC(dp_853, "y", ref _ic[97]);
KT_855 = ((V)(" keyTimes=\"0;0.7;0.86;0.87;1\" dur=\"7s\" repeatCount=\"indefinite\""));
ov_741.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetC(dp_853, "x", ref _ic[98]))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y0_854)), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.55 * ToNum(z_844)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(z_844)))))), "\" fill=\"#8a6420\"><animate attributeName=\"ry\" values=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(z_844)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((0.9 * ToNum(z_844)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((1.1 * ToNum(z_844)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(z_844)))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(z_844)))))), "\"", ToStr(KT_855), "/><animate attributeName=\"cy\" values=\"", ToStr(Call(f1_16, V.Undef, y0_854)), ";", ToStr(Call(f1_16, V.Undef, Add(y0_854, ((V)((0.5 * ToNum(z_844))))))), ";", ToStr(Call(f1_16, V.Undef, Add(y0_854, ((V)((9D * ToNum(z_844))))))), ";", ToStr(Call(f1_16, V.Undef, y0_854)), ";", ToStr(Call(f1_16, V.Undef, y0_854)), "\"", ToStr(KT_855), "/><animate attributeName=\"opacity\" values=\"0.9;0.95;0;0;0.9\"", ToStr(KT_855), "/></ellipse>"));
}
gu_742 = JsStrBuf.Local("");
{
double i_881 = 0;
i_881 = 0D;
while (true) {
if (!((i_881 <= NU_727))) break;
gu_742.S("M").V(InvokeC(G_725, "P", ref _ic[99], ((V)((i_881 * du_729))), ((V)(0D)))).S("L").V(InvokeC(G_725, "P", ref _ic[100], ((V)((i_881 * du_729))), ((V)(1D))));
i_881++;
}
}
s_736.S(string.Concat("<path d=\"", gu_742.Str, "\" stroke=\"#7a6e56\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.6 * ToNum(GetC(G_725, "s", ref _ic[101]))))))), "\" opacity=\"0.45\" transform=\"translate(", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(GetC(G_725, "s", ref _ic[102]))))))), " 0)\"/><path d=\"", gu_742.Str, "\" stroke=\"#e9e2cc\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.1 * ToNum(GetC(G_725, "s", ref _ic[103]))))))), "\"/>"));
{
double j_883 = 0;
j_883 = 1D;
while (true) {
if (!((j_883 < NT_728))) break;
V y_885 = default;
V z_886 = default;
V d_887 = default;
y_885 = InvokeC(G_725, "y", ref _ic[104], ((V)((j_883 * dt_730))));
z_886 = InvokeC(G_725, "z", ref _ic[105], y_885);
d_887 = InvokeC(G_725, "hl", ref _ic[106], y_885);
s_736.S(string.Concat("<path d=\"", ToStr(d_887), "\" stroke=\"#7a6e56\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.5 * ToNum(z_886)))))), "\" opacity=\"0.45\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(z_886)))))), ")\"/><path d=\"", ToStr(d_887), "\" stroke=\"#ece5d0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.1 * ToNum(z_886)))))), "\"/><path d=\"", ToStr(d_887), "\" stroke=\"#fffbf0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(z_886)))))), "\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.3) * ToNum(z_886)))))), ")\"/>"));
j_883++;
}
}
s_736.S("<g filter=\"url(#cb6)\">").V(InvokeC(InvokeC(Arr(Arr(((V)(0.16)), ((V)(0.75)), ((V)(30D))), Arr(((V)(0.3)), ((V)(0.92)), ((V)(22D))), Arr(((V)(0.06)), ((V)(0.55)), ((V)(18D)))), "map", ref _ic[109], Fn((V _arrowThis901, int _argc888, V _a890, V _a891, V _a892, V _a893, V[] _rest889) => {
V P_902 = default;
V u_896 = default;
V t_898 = default;
V r_900 = default;
{ V _t894 = ListOf(_a890);
{ V _t895 = GetIdx(_t894, 0D);
u_896 = _t895; }
{ V _t897 = GetIdx(_t894, 1D);
t_898 = _t897; }
{ V _t899 = GetIdx(_t894, 2D);
r_900 = _t899; }
}
P_902 = Call(cE_49, V.Undef, G_725, u_896, t_898);
return Call(cEl_52, V.Undef, P_902, ((V)((ToNum(r_900) * ToNum(GetC(P_902, "z", ref _ic[107]))))), ((V)((5D * ToNum(GetC(P_902, "z", ref _ic[108]))))), ((V)("fill=\"#8a6424\" opacity=\"0.16\"")));
return default;
}, 1, "", true)), "join", ref _ic[110], ((V)("")))).S("</g>");
{
double u0_903 = 0;
double u1_904 = 0;
double t0_905 = 0;
double t1_906 = 0;
V A_907 = default;
V B_908 = default;
V C2_909 = default;
V D2_910 = default;
double d_911 = 0;
V m_912 = default;
V poly_913 = default;
V ed_914 = default;
u0_903 = (ToNum(GetIdx(SG_734, 0D)) * du_729);
u1_904 = (u0_903 + du_729);
t0_905 = (ToNum(GetIdx(SG_734, 1D)) * dt_730);
t1_906 = (t0_905 + dt_730);
A_907 = Call(cE_49, V.Undef, G_725, ((V)(u0_903)), ((V)(t0_905)));
B_908 = Call(cE_49, V.Undef, G_725, ((V)(u1_904)), ((V)(t0_905)));
C2_909 = Call(cE_49, V.Undef, G_725, ((V)(u1_904)), ((V)(t1_906)));
D2_910 = Call(cE_49, V.Undef, G_725, ((V)(u0_903)), ((V)(t1_906)));
d_911 = (4.5 * ToNum(GetC(B_908, "z", ref _ic[111])));
m_912 = Call(cE_49, V.Undef, G_725, ((V)((u0_903 + (du_729 * 0.62)))), ((V)((t0_905 + (dt_730 * 0.45)))));
poly_913 = ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, GetC(A_907, "x", ref _ic[112]))), " ", ToStr(Call(f1_16, V.Undef, GetC(A_907, "y", ref _ic[113]))), "L", ToStr(Call(f1_16, V.Undef, GetC(B_908, "x", ref _ic[114]))), " ", ToStr(Call(f1_16, V.Undef, Add(GetC(B_908, "y", ref _ic[115]), ((V)(d_911))))), "L", ToStr(Call(f1_16, V.Undef, GetC(C2_909, "x", ref _ic[116]))), " ", ToStr(Call(f1_16, V.Undef, GetC(C2_909, "y", ref _ic[117]))), "L", ToStr(Call(f1_16, V.Undef, GetC(D2_910, "x", ref _ic[118]))), " ", ToStr(Call(f1_16, V.Undef, GetC(D2_910, "y", ref _ic[119]))), "Z")));
ed_914 = ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, GetC(A_907, "x", ref _ic[120]))), " ", ToStr(Call(f1_16, V.Undef, GetC(A_907, "y", ref _ic[121]))), "L", ToStr(Call(f1_16, V.Undef, GetC(B_908, "x", ref _ic[122]))), " ", ToStr(Call(f1_16, V.Undef, Add(GetC(B_908, "y", ref _ic[123]), ((V)(d_911))))))));
ov_741.S(string.Concat("<defs><radialGradient id=\"k27w\" gradientUnits=\"userSpaceOnUse\" cx=\"", ToStr(Call(f1_16, V.Undef, GetC(m_912, "x", ref _ic[124]))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetC(m_912, "y", ref _ic[125]))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(GetC(B_908, "x", ref _ic[126])) - ToNum(GetC(A_907, "x", ref _ic[127]))) * 0.6))))), "\"><stop offset=\"0\" stop-color=\"#b3935a\"/><stop offset=\"0.6\" stop-color=\"#cdb98e\"/><stop offset=\"1\" stop-color=\"#ddd2b6\"/></radialGradient></defs>")).S(string.Concat("<path d=\"", ToStr(poly_913), "\" fill=\"#000000\" opacity=\"0.25\" filter=\"url(#cb1)\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)((0.8 * ToNum(GetC(B_908, "z", ref _ic[128]))))))), ")\"/><path d=\"", ToStr(poly_913), "\" fill=\"url(#k27w)\"/>")).S(string.Concat("<path d=\"", ToStr(ed_914), "\" stroke=\"#8a7a5c\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(GetC(B_908, "z", ref _ic[129]))))))), "\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)((0.7 * ToNum(GetC(B_908, "z", ref _ic[130]))))))), ")\"/><path d=\"", ToStr(ed_914), "\" stroke=\"#f4eedf\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D * ToNum(GetC(B_908, "z", ref _ic[131]))))))), "\"/>")).V(Call(cStain_56, V.Undef, G_725, ((V)((u0_903 + (du_729 * 0.55)))), ((V)((t0_905 + (dt_730 * 0.55)))), ((V)(10D)), ((V)("ks3")))).S(string.Concat("<path d=\"M", ToStr(InvokeC(G_725, "P", ref _ic[132], ((V)((u0_903 + (du_729 * 0.3)))), ((V)((t0_905 + (dt_730 * 0.25)))))), "L", ToStr(InvokeC(G_725, "P", ref _ic[133], ((V)((u0_903 + (du_729 * 0.42)))), ((V)((t0_905 + (dt_730 * 0.5)))))), "L", ToStr(InvokeC(G_725, "P", ref _ic[134], ((V)((u0_903 + (du_729 * 0.38)))), ((V)((t0_905 + (dt_730 * 0.7)))))), "L", ToStr(InvokeC(G_725, "P", ref _ic[135], ((V)((u0_903 + (du_729 * 0.5)))), ((V)((t1_906 - (dt_730 * 0.05)))))), "\" stroke=\"#6e5a38\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(GetC(G_725, "s", ref _ic[136]))))))), "\" fill=\"none\"/>"));
}
ov_741.V(Add(Call(cWeb_57, V.Undef, G_725, ((V)(0.995)), ((V)(1D)), ((V)(1.1)), ((V)(1D)), ((V)("#d8cfb6"))), Call(cWeb_57, V.Undef, G_725, ((V)(0.008)), ((V)(0.99)), ((V)(0.9)), ((V)(0D)), ((V)("#d8cfb6")))));
{
V P_915 = default;
V z_916 = default;
V c_917 = default;
P_915 = Call(cE_49, V.Undef, G_725, ((V)(0.93)), ((V)(0.62)));
z_916 = GetC(P_915, "z", ref _ic[137]);
c_917 = ((V)(string.Concat(ToStr(Call(f1_16, V.Undef, GetC(P_915, "x", ref _ic[138]))), " ", ToStr(Call(f1_16, V.Undef, GetC(P_915, "y", ref _ic[139]))))));
ov_741.S(string.Concat("<g>", ToStr(Call(at_47, V.Undef, ((V)("rotate")), ((V)(string.Concat("-8 ", ToStr(c_917), ";8 ", ToStr(c_917), ";-8 ", ToStr(c_917)))), ((V)(4.6)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "<path d=\"M", ToStr(c_917), "q", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(z_916)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((4D * ToNum(z_916)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.3) * ToNum(z_916)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((8D * ToNum(z_916)))))), "\" stroke=\"#7a6a4a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(z_916)))))), "\" fill=\"none\" opacity=\"0.7\"/><ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetC(P_915, "x", ref _ic[140])) - (0.3 * ToNum(z_916))))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, Add(GetC(P_915, "y", ref _ic[141]), ((V)((8D * ToNum(z_916))))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.8 * ToNum(z_916)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(z_916)))))), "\" fill=\"#6a5a3e\" opacity=\"0.7\"/></g>"));
}
return ((V)(JsStrBuf.Begin().S(s_736.Str).S(ov_741.Str).V(Call(cShade_53, V.Undef, G_725, ((V)(0.32)), ((V)(0.05)))).V(Call(mould_44, V.Undef, G_725, ((V)(2.4)), Arr(((V)("#ddd5bd"))), ((V)("#f8f3e4")))).End()));
return default;
}, 1, "cAcou", false);
cBead_59 = Fn((V _self918, int _argc919, V G_925, V _a922, V _a923, V _a924, V[] _rest920) => {
V R_926 = default;
double NB_927 = 0;
V BC_928 = default;
JsStrBuf s_929 = null;
JsStrBuf gv_930 = null;
JsStrBuf hl_931 = null;
JsStrBuf cg_932 = null;
JsStrBuf ch_933 = null;
JsStrBuf jn_934 = null;
JsStrBuf nl_935 = null;
JsStrBuf bL_936 = null;
JsStrBuf bD_937 = null;
JsStrBuf dr_938 = null;
if (_self918.IsNullish) _self918 = GlobalV;
R_926 = Call(rng_13, V.Undef, ((V)("bead27")));
NB_927 = 46D;
BC_928 = Arr(((V)("#f4ecd6")), ((V)("#f1e8d0")), ((V)("#f6efdc")), ((V)("#efe5cb")));
s_929 = new JsStrBuf(string.Concat("<path d=\"", ToStr(GetC(G_925, "tr", ref _ic[142])), "\" fill=\"#f2e9d2\"/>"));
gv_930 = JsStrBuf.Local("");
hl_931 = JsStrBuf.Local("");
cg_932 = JsStrBuf.Local("");
ch_933 = JsStrBuf.Local("");
jn_934 = JsStrBuf.Local("");
nl_935 = new JsStrBuf("");
bL_936 = new JsStrBuf("");
bD_937 = new JsStrBuf("");
dr_938 = JsStrBuf.Local("");
{
double i_939 = 0;
i_939 = 0D;
while (true) {
if (!((i_939 < NB_927))) break;
double u0_941 = 0;
double u1_942 = 0;
double cu_943 = 0;
double bw_944 = 0;
u0_941 = (((i_939 / NB_927) * 1.1) - 0.05);
u1_942 = ((((i_939 + 1D) / NB_927) * 1.1) - 0.05);
cu_943 = ((u0_941 + u1_942) / 2D);
bw_944 = (u1_942 - u0_941);
s_929.S(string.Concat("<path d=\"", ToStr(InvokeC(G_925, "quad", ref _ic[143], ((V)(u0_941)), ((V)(0D)), ((V)(u1_942)), ((V)(1D)))), "\" fill=\"", ToStr(Call(shade_10, V.Undef, GetIdx(BC_928, (((i_939 * 3D) + ((double)(ToInt32((ToNum(Call(R_926, V.Undef)) * 3D)) | ToInt32(0D)))) % 4D)), ((V)((0.985 + (ToNum(Call(R_926, V.Undef)) * 0.03)))))), "\"/>"));
gv_930.S("M").V(InvokeC(G_925, "P", ref _ic[144], ((V)(u0_941)), ((V)(0D)))).S("L").V(InvokeC(G_925, "P", ref _ic[145], ((V)(u0_941)), ((V)(1D))));
hl_931.S("M").V(InvokeC(G_925, "P", ref _ic[146], ((V)((u0_941 + (bw_944 * 0.12)))), ((V)(0D)))).S("L").V(InvokeC(G_925, "P", ref _ic[147], ((V)((u0_941 + (bw_944 * 0.12)))), ((V)(1D))));
cg_932.S("M").V(InvokeC(G_925, "P", ref _ic[148], ((V)(cu_943)), ((V)(0D)))).S("L").V(InvokeC(G_925, "P", ref _ic[149], ((V)(cu_943)), ((V)(1D))));
ch_933.S("M").V(InvokeC(G_925, "P", ref _ic[150], ((V)((cu_943 + (bw_944 * 0.1)))), ((V)(0D)))).S("L").V(InvokeC(G_925, "P", ref _ic[151], ((V)((cu_943 + (bw_944 * 0.1)))), ((V)(1D))));
if (((i_939 % 3D) == 1D)) {
double t_945 = 0;
t_945 = (0.15 + (ToNum(Call(R_926, V.Undef)) * 0.7));
jn_934.S("M").V(InvokeC(G_925, "P", ref _ic[152], ((V)(u0_941)), ((V)(t_945)))).S("L").V(InvokeC(G_925, "P", ref _ic[153], ((V)(u1_942)), ((V)(t_945))));
}
if (((i_939 % 2D) == 0D)) {
InvokeC(Arr(((V)(0.2)), ((V)(0.5)), ((V)(0.82))), "forEach", ref _ic[159], Fn((V _arrowThis953, int _argc946, V t_952, V _a949, V _a950, V _a951, V[] _rest947) => {
V P_954 = default;
P_954 = Call(cE_49, V.Undef, G_925, ((V)((u0_941 + (bw_944 * 0.3)))), t_952);
nl_935.V(Call(cD_51, V.Undef, GetC(P_954, "x", ref _ic[154]), GetC(P_954, "y", ref _ic[155]), ((V)((0.32 * ToNum(GetC(P_954, "z", ref _ic[156]))))), ((V)(((0.32 * ToNum(GetC(P_954, "z", ref _ic[157]))) * ToNum(GetC(P_954, "q", ref _ic[158])))))));
return default;
}, 1, "", true));
}
Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis961, int _argc955, V _a957, V _a958, V _a959, V _a960, V[] _rest956) => {
double u_962 = 0;
double t_963 = 0;
V d_964 = default;
u_962 = (u0_941 + (bw_944 * (0.2 + (ToNum(Call(R_926, V.Undef)) * 0.6))));
t_963 = (ToNum(Call(R_926, V.Undef)) * 0.9);
d_964 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(G_925, "P", ref _ic[160], ((V)(u_962)), ((V)(t_963)))).S("L").V(InvokeC(G_925, "P", ref _ic[161], ((V)((u_962 + ((ToNum(Call(R_926, V.Undef)) - 0.5) * 0.002)))), ((V)(((t_963 + 0.04) + (ToNum(Call(R_926, V.Undef)) * 0.12)))))).End()));
if (LtN(Call(R_926, V.Undef), 0.5)) {
bL_936.V(d_964);
} else {
bD_937.V(d_964);
}
return default;
}, 0, "", true));
if (LtN(Call(R_926, V.Undef), 0.14)) {
V P_965 = default;
P_965 = Call(cE_49, V.Undef, G_925, ((V)(u0_941)), ((V)((0.1 + (ToNum(Call(R_926, V.Undef)) * 0.8)))));
dr_938.V(Call(cEl_52, V.Undef, P_965, ((V)((0.6 * ToNum(GetC(P_965, "z", ref _ic[162]))))), ((V)(((1.1 * ToNum(GetC(P_965, "z", ref _ic[163]))) * ToNum(GetC(P_965, "q", ref _ic[164]))))), ((V)(string.Concat("fill=\"#f8f1de\" stroke=\"#d6c8a6\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.2 * ToNum(GetC(P_965, "z", ref _ic[165]))))))), "\"")))));
}
i_939++;
}
}
s_929.S("<g filter=\"url(#cb1)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis972, int _argc966, V _a968, V _a969, V _a970, V _a971, V[] _rest967) => {
V P_973 = default;
P_973 = Call(cE_49, V.Undef, G_925, Call(R_926, V.Undef), ((V)((0.08 + (ToNum(Call(R_926, V.Undef)) * 0.85)))));
return Call(cEl_52, V.Undef, P_973, ((V)((1.6 * ToNum(GetC(P_973, "z", ref _ic[166]))))), ((V)((0.9 * ToNum(GetC(P_973, "z", ref _ic[167]))))), ((V)("fill=\"#c9ae78\" opacity=\"0.28\"")));
return default;
}, 0, "", true)), "join", ref _ic[168], ((V)("")))).S("</g>");
s_929.S(string.Concat("<path d=\"", bL_936.Str, "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(GetC(G_925, "s", ref _ic[169]))))))), "\" opacity=\"0.4\"/><path d=\"", bD_937.Str, "\" stroke=\"#d9cba8\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(GetC(G_925, "s", ref _ic[170]))))))), "\" opacity=\"0.4\"/>")).S(string.Concat("<path d=\"", cg_932.Str, "\" stroke=\"#cbb98f\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.55 * ToNum(GetC(G_925, "s", ref _ic[171]))))))), "\"/><path d=\"", ch_933.Str, "\" stroke=\"#fffaf0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(GetC(G_925, "s", ref _ic[172]))))))), "\" opacity=\"0.8\"/>")).S(string.Concat("<path d=\"", gv_930.Str, "\" stroke=\"#b4a27a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D * ToNum(GetC(G_925, "s", ref _ic[173]))))))), "\"/><path d=\"", hl_931.Str, "\" stroke=\"#fffaf0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.7 * ToNum(GetC(G_925, "s", ref _ic[174]))))))), "\"/><path d=\"", jn_934.Str, "\" stroke=\"#b4a27a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(GetC(G_925, "s", ref _ic[175]))))))), "\"/>")).S(string.Concat("<path d=\"", nl_935.Str, "\" fill=\"#a8987a\"/>", dr_938.Str));
Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis981, int _argc974, V i_980, V _a977, V _a978, V _a979, V[] _rest975) => {
double u_982 = 0;
V a_983 = default;
V b_984 = default;
V m_985 = default;
double dur_986 = 0;
V bg_987 = default;
V KT_988 = default;
V d_989 = default;
u_982 = (0.26 + ((ToNum(i_980) % 3D) * 0.04));
a_983 = Call(cE_49, V.Undef, G_925, ((V)(u_982)), ((V)(0.99)));
b_984 = Call(cE_49, V.Undef, G_925, ((V)((u_982 + (NumTruthy((ToNum(i_980) % 2D)) ? 0.05 : (-0.04))))), ((V)((0.48 + ((ToNum(i_980) % 3D) * 0.06)))));
m_985 = Call(cE_49, V.Undef, G_925, ((V)(u_982)), ((V)(0.8)));
dur_986 = 8D;
bg_987 = Call(n4_17, V.Undef, ((V)((((-ToNum(i_980)) * dur_986) / 7D))));
KT_988 = ((V)(string.Concat(" keyTimes=\"0;0.25;1\" dur=\"", NumStr(dur_986), "s\" begin=\"", ToStr(bg_987), "s\" repeatCount=\"indefinite\"")));
d_989 = ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, GetC(a_983, "x", ref _ic[176]))), " ", ToStr(Call(f1_16, V.Undef, GetC(a_983, "y", ref _ic[177]))), "Q", ToStr(Call(f1_16, V.Undef, Add(GetC(m_985, "x", ref _ic[178]), ((V)(((NumTruthy((ToNum(i_980) % 2D)) ? 6D : (-6D)) * ToNum(GetC(m_985, "z", ref _ic[179])))))))), " ", ToStr(Call(f1_16, V.Undef, GetC(m_985, "y", ref _ic[180]))), " ", ToStr(Call(f1_16, V.Undef, GetC(b_984, "x", ref _ic[181]))), " ", ToStr(Call(f1_16, V.Undef, GetC(b_984, "y", ref _ic[182]))))));
s_929.S(string.Concat("<ellipse cx=\"0\" cy=\"0\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((5D * ToNum(GetC(a_983, "z", ref _ic[183]))))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.6 * ToNum(GetC(a_983, "z", ref _ic[184]))))))), "\" fill=\"#ffffff\" filter=\"url(#cb3)\" opacity=\"0\"><animateMotion path=\"", ToStr(d_989), "\" dur=\"", NumStr(dur_986), "s\" begin=\"", ToStr(bg_987), "s\" repeatCount=\"indefinite\"/>")).S(string.Concat("<animate attributeName=\"rx\" values=\"", ToStr(Call(f1_16, V.Undef, ((V)((4D * ToNum(GetC(a_983, "z", ref _ic[185]))))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((9D * ToNum(GetC(a_983, "z", ref _ic[186]))))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((18D * ToNum(GetC(b_984, "z", ref _ic[187]))))))), "\"", ToStr(KT_988), "/><animate attributeName=\"ry\" values=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.4 * ToNum(GetC(a_983, "z", ref _ic[188]))))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((2.4 * ToNum(GetC(a_983, "z", ref _ic[189]))))))), ";", ToStr(Call(f1_16, V.Undef, ((V)((4.5 * ToNum(GetC(b_984, "z", ref _ic[190]))))))), "\"", ToStr(KT_988), "/><animate attributeName=\"opacity\" values=\"0;0.7;0\"", ToStr(KT_988), "/></ellipse>"));
return default;
}, 1, "", true));
{
V P_990 = default;
V z_991 = default;
V hx_992 = default;
V hy_993 = default;
V ty_994 = default;
V Rr_995 = default;
JsStrBuf sp_996 = null;
P_990 = Call(cE_49, V.Undef, G_925, ((V)(0.7)), ((V)(0.36)));
z_991 = GetC(P_990, "z", ref _ic[191]);
hx_992 = GetC(P_990, "x", ref _ic[192]);
hy_993 = GetC(P_990, "y", ref _ic[193]);
ty_994 = Add(hy_993, ((V)((4.5 * ToNum(z_991)))));
Rr_995 = Call(rng_13, V.Undef, ((V)("herb27")));
sp_996 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(11D)), Fn((V _arrowThis1004, int _argc997, V k_1003, V _a1000, V _a1001, V _a1002, V[] _rest998) => {
double a_1005 = 0;
double L_1006 = 0;
V ex_1007 = default;
V ey_1008 = default;
V col_1009 = default;
a_1005 = (((ToNum(k_1003) - 5D) * 0.11) + ((ToNum(Call(Rr_995, V.Undef)) - 0.5) * 0.06));
L_1006 = ((7D + (ToNum(Call(Rr_995, V.Undef)) * 4D)) * ToNum(z_991));
ex_1007 = Add(hx_992, ((V)((FdLibm.Sin(a_1005) * L_1006))));
ey_1008 = Add(ty_994, ((V)((FdLibm.Cos(a_1005) * L_1006))));
col_1009 = GetIdx(Arr(((V)("#5e7a44")), ((V)("#6d8a4e")), ((V)("#7f9a58")), ((V)("#56703e"))), (ToNum(k_1003) % 4D));
sp_996.S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, hx_992)), " ", ToStr(Call(f1_16, V.Undef, ty_994)), "Q", ToStr(Call(f1_16, V.Undef, Add(Add(hx_992, ((V)(((FdLibm.Sin(a_1005) * L_1006) * 0.5)))), ((V)(((ToNum(Call(Rr_995, V.Undef)) - 0.5) * ToNum(z_991))))))), " ", ToStr(Call(f1_16, V.Undef, Add(ty_994, ((V)((L_1006 * 0.5)))))), " ", ToStr(Call(f1_16, V.Undef, ex_1007)), " ", ToStr(Call(f1_16, V.Undef, ey_1008)), "\" stroke=\"", ToStr(col_1009), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(z_991)))))), "\" fill=\"none\" stroke-linecap=\"round\"/>"));
Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis1017, int _argc1010, V q_1016, V _a1013, V _a1014, V _a1015, V[] _rest1011) => {
double f_1018 = 0;
V x_1019 = default;
V y_1020 = default;
f_1018 = (0.3 + (ToNum(q_1016) * 0.17));
x_1019 = Add(hx_992, ((V)(((ToNum(ex_1007) - ToNum(hx_992)) * f_1018))));
y_1020 = Add(ty_994, ((V)(((ToNum(ey_1008) - ToNum(ty_994)) * f_1018))));
sp_996.S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, x_1019)), " ", ToStr(Call(f1_16, V.Undef, y_1020)), "l", ToStr(Call(f1_16, V.Undef, ((V)((((NumTruthy((ToNum(q_1016) % 2D)) ? 1D : (-1D)) * 1.1) * ToNum(z_991)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.7 * ToNum(z_991)))))), "\" stroke=\"", ToStr(col_1009), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(z_991)))))), "\" stroke-linecap=\"round\"/>"));
return default;
}, 1, "", true));
if (((ToNum(k_1003) % 3D) == 0D)) {
sp_996.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ex_1007)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ey_1008)), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(z_991)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.1 * ToNum(z_991)))))), "\" fill=\"#8e7bb0\" transform=\"rotate(", ToStr(Call(f1_16, V.Undef, ((V)(((-a_1005) * 57D))))), " ", ToStr(Call(f1_16, V.Undef, ex_1007)), " ", ToStr(Call(f1_16, V.Undef, ey_1008)), ")\"/>"));
}
return default;
}, 1, "", true));
s_929.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, hx_992)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, hy_993)), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.8 * ToNum(z_991)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(z_991)))))), "\" fill=\"none\" stroke=\"#b08a4a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(z_991)))))), "\"/><g>", ToStr(Call(at_47, V.Undef, ((V)("rotate")), ((V)(string.Concat("-3 ", ToStr(Call(f1_16, V.Undef, hx_992)), " ", ToStr(Call(f1_16, V.Undef, hy_993)), ";3 ", ToStr(Call(f1_16, V.Undef, hx_992)), " ", ToStr(Call(f1_16, V.Undef, hy_993)), ";-3 ", ToStr(Call(f1_16, V.Undef, hx_992)), " ", ToStr(Call(f1_16, V.Undef, hy_993))))), ((V)(5.2)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))))).S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, hx_992)), " ", ToStr(Call(f1_16, V.Undef, hy_993)), "V", ToStr(Call(f1_16, V.Undef, ty_994)), "\" stroke=\"#b89466\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(z_991)))))), "\"/>", sp_996.Str, "<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(hx_992) - (1.1 * ToNum(z_991))))))), " ", ToStr(Call(f1_16, V.Undef, Add(ty_994, ((V)((0.6 * ToNum(z_991))))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((2.2 * ToNum(z_991)))))), "\" stroke=\"#c9a46a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.9 * ToNum(z_991)))))), "\" stroke-linecap=\"round\"/></g>"));
}
return ((V)(JsStrBuf.Begin().S(s_929.Str).V(Call(cShade_53, V.Undef, G_925, ((V)(0.24)), ((V)(0.05)))).V(Call(mould_44, V.Undef, G_925, ((V)(3.4)), Arr(((V)("#e6dcc0")), ((V)("#f4ecd8")), ((V)("#fffbf1"))), ((V)("#ffffff")))).End()));
return default;
}, 1, "cBead", false);
cPots_60 = Fn((V _self1021, int _argc1022, V G_1028, V _a1025, V _a1026, V _a1027, V[] _rest1023) => {
JsStrBuf s_1029 = null;
V can_1030 = default;
if (_self1021.IsNullish) _self1021 = GlobalV;
s_1029 = new JsStrBuf(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(GetC(G_1028, "tr", ref _ic[194])), "\" fill=\"#f4f3ef\"/>")).V(Call(cBlots_55, V.Undef, G_1028, ((V)("pot27b")), ((V)(8D)), Arr(((V)("#ffffff")), ((V)("#e7e5df"))), ((V)(0.5)), ((V)(90D)))).S(string.Concat("<defs><linearGradient id=\"k27v\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0.45\" stop-color=\"#9caf8b\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#9caf8b\" stop-opacity=\"0.2\"/></linearGradient>", "")).S("<radialGradient id=\"k27l\"><stop offset=\"0\" stop-color=\"#fffdf6\"/><stop offset=\"0.55\" stop-color=\"#fff3d2\"/><stop offset=\"1\" stop-color=\"#f2d9a0\"/></radialGradient><radialGradient id=\"k27h\"><stop offset=\"0\" stop-color=\"#fff2d2\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#fff2d2\" stop-opacity=\"0\"/></radialGradient></defs>").S(string.Concat("<path d=\"", ToStr(GetC(G_1028, "tr", ref _ic[195])), "\" fill=\"url(#k27v)\"/>")).End());
can_1030 = Fn((V _arrowThis1039, int _argc1031, V u_1037, V t_1038, V _a1035, V _a1036, V[] _rest1032) => {
V P_1040 = default;
V z_1041 = default;
double r_1042 = 0;
double ry_1043 = 0;
V L_1044 = default;
P_1040 = Call(cE_49, V.Undef, G_1028, u_1037, t_1038);
z_1041 = GetC(P_1040, "z", ref _ic[196]);
r_1042 = (10D * ToNum(z_1041));
ry_1043 = (r_1042 * ToNum(GetC(P_1040, "q", ref _ic[197])));
L_1044 = NewObj(4).Put("x", GetC(P_1040, "x", ref _ic[198])).Put("y", Call(cHi_50, V.Undef, G_1028, GetC(P_1040, "y", ref _ic[199]), ((V)(1.02)))).Put("z", z_1041).Put("q", GetC(P_1040, "q", ref _ic[200])).V;
return Add(Add(Add(Add(Add(Add(Add(Call(cEl_52, V.Undef, P_1040, ((V)((r_1042 * 2.6))), ((V)((ry_1043 * 2.6))), ((V)("fill=\"url(#k27h)\""))), Call(cEl_52, V.Undef, P_1040, ((V)((r_1042 * 1.04))), ((V)((ry_1043 * 1.04))), ((V)("fill=\"#000000\" opacity=\"0.12\"")), ((V)((0.5 * ToNum(z_1041)))))), Call(cEl_52, V.Undef, P_1040, ((V)(r_1042)), ((V)(ry_1043)), ((V)(string.Concat("fill=\"#fbfaf7\" stroke=\"#cdc9c0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(GetC(G_1028, "s", ref _ic[201]))))))), "\""))))), Call(cEl_52, V.Undef, P_1040, ((V)((r_1042 * 0.8))), ((V)((ry_1043 * 0.8))), ((V)("fill=\"#d6d2c8\"")))), InvokeC(InvokeC(Arr(((V)(0.74)), ((V)(0.66)), ((V)(0.58))), "map", ref _ic[207], Fn((V _arrowThis1053, int _argc1045, V k_1051, V i_1052, V _a1049, V _a1050, V[] _rest1046) => {
return Call(cEl_52, V.Undef, NewObj(2).Put("x", GetC(P_1040, "x", ref _ic[202])).Put("y", Add(GetC(P_1040, "y", ref _ic[203]), ((V)((((ToNum(GetC(L_1044, "y", ref _ic[204])) - ToNum(GetC(P_1040, "y", ref _ic[205]))) * ToNum(Add(i_1052, ((V)(1D))))) / 4D))))).V, ((V)((r_1042 * ToNum(k_1051)))), ((V)((ry_1043 * ToNum(k_1051)))), ((V)(string.Concat("fill=\"none\" stroke=\"#bcb7ac\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(GetC(G_1028, "s", ref _ic[206]))))))), "\""))));
}, 2, "", true)), "join", ref _ic[208], ((V)("")))), Call(cEl_52, V.Undef, L_1044, ((V)((r_1042 * 0.6))), ((V)((ry_1043 * 0.6))), ((V)("fill=\"#fff6dc\" opacity=\"0.7\" filter=\"url(#cb1)\"")))), Call(cEl_52, V.Undef, L_1044, ((V)((r_1042 * 0.44))), ((V)((ry_1043 * 0.44))), ((V)("fill=\"url(#k27l)\"")))), Call(cEl_52, V.Undef, NewObj(2).Put("x", ((V)((ToNum(GetC(L_1044, "x", ref _ic[209])) - (r_1042 * 0.15))))).Put("y", ((V)((ToNum(GetC(L_1044, "y", ref _ic[210])) - (ry_1043 * 0.12))))).V, ((V)((r_1042 * 0.14))), ((V)((ry_1043 * 0.1))), ((V)("fill=\"#ffffff\""))));
return default;
}, 2, "", true);
InvokeC(Arr(((V)(0.3)), ((V)(0.7))), "forEach", ref _ic[212], Fn((V _arrowThis1061, int _argc1054, V t_1060, V _a1057, V _a1058, V _a1059, V[] _rest1055) => {
return InvokeC(Arr(((V)(0.14)), ((V)(0.38)), ((V)(0.62)), ((V)(0.86))), "forEach", ref _ic[211], Fn((V _arrowThis1069, int _argc1062, V u_1068, V _a1065, V _a1066, V _a1067, V[] _rest1063) => {
return ((V)(s_1029.V(Call(can_1030, V.Undef, u_1068, t_1060)).Str));
}, 1, "", true));
}, 1, "", true));
{
V P_1070 = default;
V z_1071 = default;
double r_1072 = 0;
double ry_1073 = 0;
JsStrBuf h_1074 = null;
P_1070 = Call(cE_49, V.Undef, G_1028, ((V)(0.5)), ((V)(0.5)));
z_1071 = GetC(P_1070, "z", ref _ic[213]);
r_1072 = (11D * ToNum(z_1071));
ry_1073 = (r_1072 * ToNum(GetC(P_1070, "q", ref _ic[214])));
h_1074 = JsStrBuf.Local("");
{
double a_1075 = 0;
a_1075 = (-1D);
while (true) {
if (!((a_1075 <= 1.001))) break;
{
double b_1077 = 0;
b_1077 = (-1D);
while (true) {
if (!((b_1077 <= 1.001))) break;
if ((((a_1075 * a_1075) + (b_1077 * b_1077)) < 0.86)) {
h_1074.V(Call(cD_51, V.Undef, Add(GetC(P_1070, "x", ref _ic[215]), ((V)((a_1075 * r_1072)))), Add(GetC(P_1070, "y", ref _ic[216]), ((V)((b_1077 * ry_1073)))), ((V)((0.18 * ToNum(z_1071)))), ((V)(((0.18 * ToNum(z_1071)) * ToNum(GetC(P_1070, "q", ref _ic[217])))))));
}
b_1077 = (b_1077 + 0.11);
}
}
a_1075 = (a_1075 + 0.085);
}
}
s_1029.V(Add(Call(cEl_52, V.Undef, P_1070, ((V)((r_1072 * 1.06))), ((V)((ry_1073 * 1.06))), ((V)("fill=\"#000000\" opacity=\"0.1\"")), ((V)((0.4 * ToNum(z_1071))))), Call(cEl_52, V.Undef, P_1070, ((V)(r_1072)), ((V)(ry_1073)), ((V)(string.Concat("fill=\"#fbfaf7\" stroke=\"#cfcbc2\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(GetC(G_1028, "s", ref _ic[218]))))))), "\"")))))).S(string.Concat("<path d=\"", h_1074.Str, "\" fill=\"#bfbab0\"/>"));
}
s_1029.S(string.Concat("<path d=\"", ToStr(InvokeC(G_1028, "quad", ref _ic[219], ((V)(0.28)), ((V)(0.885)), ((V)(0.72)), ((V)(0.915)))), "\" fill=\"#2c2c2c\" stroke=\"#e6e4de\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(GetC(G_1028, "s", ref _ic[220]))))))), "\"/><path d=\"M", ToStr(InvokeC(G_1028, "P", ref _ic[221], ((V)(0.285)), ((V)(0.895)))), "L", ToStr(InvokeC(G_1028, "P", ref _ic[222], ((V)(0.715)), ((V)(0.895)))), "M", ToStr(InvokeC(G_1028, "P", ref _ic[223], ((V)(0.285)), ((V)(0.905)))), "L", ToStr(InvokeC(G_1028, "P", ref _ic[224], ((V)(0.715)), ((V)(0.905)))), "\" stroke=\"#f4f3ef\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(GetC(G_1028, "s", ref _ic[225]))))))), "\"/>"));
return ((V)(JsStrBuf.Begin().S(s_1029.Str).V(Call(cShade_53, V.Undef, G_1028, ((V)(0.22)), ((V)(0.05)))).V(Call(mould_44, V.Undef, G_1028, ((V)(1.4)), Arr(((V)("#4a4946"))), ((V)("#e9e7e1")))).End()));
return default;
}, 1, "cPots", false);
cTray_61 = Fn((V _self1079, int _argc1080, V G_1086, V _a1083, V _a1084, V _a1085, V[] _rest1081) => {
V R_1087 = default;
double u0_1088 = 0;
double u1_1089 = 0;
double t0_1090 = 0;
double t1_1091 = 0;
double mt_1092 = 0;
V O_1093 = default;
V hp_1094 = default;
V TS_1095 = default;
V US_1096 = default;
JsStrBuf s_1097 = null;
JsStrBuf sw_1098 = null;
JsStrBuf bn_1099 = null;
JsStrBuf v_1100 = null;
double NL_1101 = 0;
double NM_1102 = 0;
V GC_1103 = default;
double su_1104 = 0;
double st_1105 = 0;
JsStrBuf le_1106 = null;
JsStrBuf cr_1107 = null;
V side_1108 = default;
V rim_1109 = default;
if (_self1079.IsNullish) _self1079 = GlobalV;
R_1087 = Call(rng_13, V.Undef, ((V)("tray27")));
u0_1088 = 0.2;
u1_1089 = 0.8;
t0_1090 = 0.24;
t1_1091 = 0.8;
mt_1092 = 1.07;
O_1093 = InvokeC(G_1086, "quad", ref _ic[226], ((V)(u0_1088)), ((V)(t0_1090)), ((V)(u1_1089)), ((V)(t1_1091)));
hp_1094 = FnTup((V _arrowThis1119, int _argc1110, V u_1116, V t_1117, V m_1118, V _a1115, V[] _rest1111) => {
V y_1120 = default;
y_1120 = InvokeC(G_1086, "y", ref _ic[227], t_1117);
return new Tup(InvokeC(G_1086, "x", ref _ic[228], u_1116, y_1120), Call(cHi_50, V.Undef, G_1086, y_1120, m_1118));
return default;
}, 3, "", true);
TS_1095 = Call(rep_18, V.Undef, ((V)(13D)), Fn((V _arrowThis1128, int _argc1121, V i_1127, V _a1124, V _a1125, V _a1126, V[] _rest1122) => {
return ((V)((t0_1090 + (((t1_1091 - t0_1090) * ToNum(i_1127)) / 12D))));
}, 1, "", true));
US_1096 = Call(rep_18, V.Undef, ((V)(25D)), Fn((V _arrowThis1136, int _argc1129, V i_1135, V _a1132, V _a1133, V _a1134, V[] _rest1130) => {
return ((V)((u0_1088 + (((u1_1089 - u0_1088) * ToNum(i_1135)) / 24D))));
}, 1, "", true));
s_1097 = JsStrBuf.Local(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(GetC(G_1086, "tr", ref _ic[229])), "\" fill=\"#eee2cc\"/>")).V(Call(cBlots_55, V.Undef, G_1086, ((V)("tray27b")), ((V)(10D)), Arr(((V)("#f8f0e2")), ((V)("#dccbb0")), ((V)("#f3e8d6"))), ((V)(0.55)), ((V)(60D)))).End());
sw_1098 = new JsStrBuf("");
bn_1099 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(80D)), Fn((V _arrowThis1143, int _argc1137, V _a1139, V _a1140, V _a1141, V _a1142, V[] _rest1138) => {
V P_1144 = default;
double rx_1145 = 0;
double a0_1146 = 0;
double a1_1147 = 0;
V d_1148 = default;
P_1144 = Call(cE_49, V.Undef, G_1086, ((V)(((ToNum(Call(R_1087, V.Undef)) * 1.1) - 0.05))), ((V)((0.03 + (ToNum(Call(R_1087, V.Undef)) * 0.95)))));
rx_1145 = ((8D + (ToNum(Call(R_1087, V.Undef)) * 18D)) * ToNum(GetC(P_1144, "z", ref _ic[230])));
a0_1146 = ((ToNum(Call(R_1087, V.Undef)) * 2D) * PI_11);
a1_1147 = ((a0_1146 + 0.9) + (ToNum(Call(R_1087, V.Undef)) * 1.3));
d_1148 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis1156, int _argc1149, V k_1155, V _a1152, V _a1153, V _a1154, V[] _rest1150) => {
double a_1157 = 0;
a_1157 = (a0_1146 + (((a1_1147 - a0_1146) * ToNum(k_1155)) / 8D));
return Call(P2_48, V.Undef, Arr(Add(GetC(P_1144, "x", ref _ic[231]), ((V)((FdLibm.Cos(a_1157) * rx_1145)))), Add(GetC(P_1144, "y", ref _ic[232]), ((V)(((FdLibm.Sin(a_1157) * rx_1145) * ToNum(GetC(P_1144, "q", ref _ic[233]))))))));
return default;
}, 1, "", true)), "join", ref _ic[234], ((V)("L")))).End()));
if (LtN(Call(R_1087, V.Undef), 0.75)) {
sw_1098.S(string.Concat("<path d=\"", ToStr(d_1148), "\" stroke=\"", (LtN(Call(R_1087, V.Undef), 0.5) ? "#fbf4e6" : "#d6c4a4"), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)(((2D + (ToNum(Call(R_1087, V.Undef)) * 3.5)) * ToNum(GetC(P_1144, "z", ref _ic[235]))))))), "\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.3\"/>"));
} else {
bn_1099.V(d_1148);
}
return default;
}, 0, "", true));
s_1097.S(string.Concat("<g filter=\"url(#cb3)\">", sw_1098.Str, "</g><path d=\"", bn_1099.Str, "\" stroke=\"#fffaf0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(GetC(G_1086, "s", ref _ic[236]))))))), "\" fill=\"none\" opacity=\"0.6\" stroke-linecap=\"round\"/>")).S("<g filter=\"url(#cb6)\">").V(InvokeC(InvokeC(Arr(Arr(((V)(0.1)), ((V)(0.3))), Arr(((V)(0.9)), ((V)(0.55))), Arr(((V)(0.5)), ((V)(0.93)))), "map", ref _ic[239], Fn((V _arrowThis1169, int _argc1158, V _a1160, V _a1161, V _a1162, V _a1163, V[] _rest1159) => {
V P_1170 = default;
V u_1166 = default;
V t_1168 = default;
{ V _t1164 = ListOf(_a1160);
{ V _t1165 = GetIdx(_t1164, 0D);
u_1166 = _t1165; }
{ V _t1167 = GetIdx(_t1164, 1D);
t_1168 = _t1167; }
}
P_1170 = Call(cE_49, V.Undef, G_1086, u_1166, t_1168);
return Call(cEl_52, V.Undef, P_1170, ((V)((40D * ToNum(GetC(P_1170, "z", ref _ic[237]))))), ((V)((6D * ToNum(GetC(P_1170, "z", ref _ic[238]))))), ((V)("fill=\"#ffffff\" opacity=\"0.28\"")));
return default;
}, 1, "", true)), "join", ref _ic[240], ((V)("")))).S("</g>");
v_1100 = JsStrBuf.Local(string.Concat(string.Concat("<defs><linearGradient id=\"k27g\" gradientUnits=\"userSpaceOnUse\" x1=\"0\" y1=\"0\" x2=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetC(G_1086, "W", ref _ic[241])) * 0.12))))), "\" y2=\"0\"><stop offset=\"0\" stop-color=\"#fff6d0\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#fff6d0\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"#fff6d0\" stop-opacity=\"0\"/>"), string.Concat("<animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(GetC(G_1086, "W", ref _ic[242]))) * 0.2))))), " 0;", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(GetC(G_1086, "W", ref _ic[243]))) * 0.2))))), " 0;", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetC(G_1086, "W", ref _ic[244])) * 1.1))))), " 0\" keyTimes=\"0;0.5;1\" dur=\"11s\" repeatCount=\"indefinite\"/></linearGradient></defs><rect x=\"0\" y=\"0\" width=\"", ToStr(Call(f1_16, V.Undef, GetC(G_1086, "W", ref _ic[245]))), "\" height=\"", ToStr(Call(f1_16, V.Undef, GetC(G_1086, "H", ref _ic[246]))), "\" fill=\"#c9a24e\"/>")));
NL_1101 = 18D;
NM_1102 = 6D;
GC_1103 = Arr(((V)("#dcb862")), ((V)("#e2bf68")), ((V)("#d6b15a")), ((V)("#e8c872")), ((V)("#dfbb64")));
su_1104 = (((u1_1089 - u0_1088) + 0.04) / NL_1101);
st_1105 = (((t1_1091 - t0_1090) + 0.02) / NM_1102);
le_1106 = JsStrBuf.Local("");
cr_1107 = JsStrBuf.Local("");
{
double j_1171 = 0;
j_1171 = 0D;
while (true) {
if (!((j_1171 < NM_1102))) break;
{
double i_1173 = 0;
i_1173 = 0D;
while (true) {
if (!((i_1173 < NL_1101))) break;
double a_1175 = 0;
double b_1176 = 0;
double c_1177 = 0;
double d_1178 = 0;
V J_1179 = default;
V Q_1180 = default;
a_1175 = ((u0_1088 - 0.02) + (su_1104 * i_1173));
b_1176 = (a_1175 + su_1104);
c_1177 = (t0_1090 + (st_1105 * j_1171));
d_1178 = (c_1177 + st_1105);
J_1179 = Fn((V _arrowThis1187, int _argc1181, V _a1183, V _a1184, V _a1185, V _a1186, V[] _rest1182) => {
return ((V)(((ToNum(Call(R_1087, V.Undef)) - 0.5) * 0.004)));
}, 0, "", true);
Q_1180 = Arr(Call(hp_1094, V.Undef, Add(((V)(a_1175)), Call(J_1179, V.Undef)), Add(((V)(c_1177)), Call(J_1179, V.Undef)), ((V)(mt_1092))), Call(hp_1094, V.Undef, Add(((V)((b_1176 + 0.003))), Call(J_1179, V.Undef)), Add(((V)(c_1177)), Call(J_1179, V.Undef)), ((V)(mt_1092))), Call(hp_1094, V.Undef, Add(((V)((b_1176 + 0.003))), Call(J_1179, V.Undef)), ((V)((d_1178 + 0.008))), ((V)(mt_1092))), Call(hp_1094, V.Undef, Add(((V)(a_1175)), Call(J_1179, V.Undef)), ((V)((d_1178 + 0.008))), ((V)(mt_1092))));
v_1100.S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(Q_1180, "map", ref _ic[247], P2_48), "join", ref _ic[248], ((V)("L")))), "Z\" fill=\"", ToStr(Call(shade_10, V.Undef, GetIdx(GC_1103, ((double)(ToInt32((ToNum(Call(R_1087, V.Undef)) * ToNum(GetC(GC_1103, "length", ref _ic[249])))) | ToInt32(0D)))), ((V)((0.98 + (ToNum(Call(R_1087, V.Undef)) * 0.04)))))), "\"/>"));
le_1106.S("M").V(Call(P2_48, V.Undef, GetIdx(Q_1180, 3D))).S("L").V(Call(P2_48, V.Undef, GetIdx(Q_1180, 0D))).S("L").V(Call(P2_48, V.Undef, GetIdx(Q_1180, 1D)));
if (LtN(Call(R_1087, V.Undef), 0.55)) {
V p1_1188 = default;
V p2_1189 = default;
V p3_1190 = default;
p1_1188 = Call(hp_1094, V.Undef, ((V)((a_1175 + (su_1104 * ToNum(Call(R_1087, V.Undef)))))), ((V)((c_1177 + (st_1105 * 0.1)))), ((V)(mt_1092)));
p2_1189 = Call(hp_1094, V.Undef, ((V)((a_1175 + (su_1104 * ToNum(Call(R_1087, V.Undef)))))), ((V)((c_1177 + (st_1105 * 0.5)))), ((V)(mt_1092)));
p3_1190 = Call(hp_1094, V.Undef, ((V)((a_1175 + (su_1104 * ToNum(Call(R_1087, V.Undef)))))), ((V)((c_1177 + (st_1105 * 0.9)))), ((V)(mt_1092)));
cr_1107.S(string.Concat("M", ToStr(Call(P2_48, V.Undef, p1_1188)), "L", ToStr(Call(P2_48, V.Undef, p2_1189)), "L", ToStr(Call(P2_48, V.Undef, p3_1190))));
}
i_1173++;
}
}
j_1171++;
}
}
v_1100.S(string.Concat("<path d=\"", le_1106.Str, "\" stroke=\"#fff0b0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(GetC(G_1086, "s", ref _ic[250]))))))), "\" fill=\"none\" opacity=\"0.7\"/><path d=\"", cr_1107.Str, "\" stroke=\"#9a7428\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(GetC(G_1086, "s", ref _ic[251]))))))), "\" fill=\"none\" opacity=\"0.6\"/><rect x=\"0\" y=\"0\" width=\"", ToStr(Call(f1_16, V.Undef, GetC(G_1086, "W", ref _ic[252]))), "\" height=\"", ToStr(Call(f1_16, V.Undef, GetC(G_1086, "H", ref _ic[253]))), "\" fill=\"url(#k27g)\"/>"));
side_1108 = Fn((V _arrowThis1199, int _argc1191, V u_1197, V col_1198, V _a1195, V _a1196, V[] _rest1192) => {
return ((V)(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(TS_1095, "map", ref _ic[254], Fn((V _arrowThis1207, int _argc1200, V t_1206, V _a1203, V _a1204, V _a1205, V[] _rest1201) => {
return Call(P2_48, V.Undef, Call(hp_1094, V.Undef, u_1197, t_1206, ((V)(1D))));
}, 1, "", true)), "join", ref _ic[255], ((V)("L")))), "L", ToStr(InvokeC(InvokeC(InvokeC(InvokeC(TS_1095, "slice", ref _ic[256]), "reverse", ref _ic[257]), "map", ref _ic[258], Fn((V _arrowThis1215, int _argc1208, V t_1214, V _a1211, V _a1212, V _a1213, V[] _rest1209) => {
return Call(P2_48, V.Undef, Call(hp_1094, V.Undef, u_1197, t_1214, ((V)(mt_1092))));
}, 1, "", true)), "join", ref _ic[259], ((V)("L")))), "Z\" fill=\"", ToStr(col_1198), "\"/>")));
}, 2, "", true);
v_1100.V(Add(Call(side_1108, V.Undef, ((V)(u0_1088)), ((V)("#f4e9d6"))), Call(side_1108, V.Undef, ((V)(u1_1089)), ((V)("#e0d0b4"))))).S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(US_1096, "map", ref _ic[260], Fn((V _arrowThis1223, int _argc1216, V u_1222, V _a1219, V _a1220, V _a1221, V[] _rest1217) => {
return Call(P2_48, V.Undef, Call(hp_1094, V.Undef, u_1222, ((V)(t1_1091)), ((V)(1D))));
}, 1, "", true)), "join", ref _ic[261], ((V)("L")))), "L", ToStr(InvokeC(InvokeC(InvokeC(InvokeC(US_1096, "slice", ref _ic[262]), "reverse", ref _ic[263]), "map", ref _ic[264], Fn((V _arrowThis1231, int _argc1224, V u_1230, V _a1227, V _a1228, V _a1229, V[] _rest1225) => {
return Call(P2_48, V.Undef, Call(hp_1094, V.Undef, u_1230, ((V)(t1_1091)), ((V)(mt_1092))));
}, 1, "", true)), "join", ref _ic[265], ((V)("L")))), "Z\" fill=\"#fbf1de\"/>"));
rim_1109 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(TS_1095, "map", ref _ic[266], Fn((V _arrowThis1239, int _argc1232, V t_1238, V _a1235, V _a1236, V _a1237, V[] _rest1233) => {
return Call(P2_48, V.Undef, Call(hp_1094, V.Undef, ((V)(u0_1088)), t_1238, ((V)(mt_1092))));
}, 1, "", true)), "join", ref _ic[267], ((V)("L")))).S("L").V(InvokeC(InvokeC(US_1096, "map", ref _ic[268], Fn((V _arrowThis1247, int _argc1240, V u_1246, V _a1243, V _a1244, V _a1245, V[] _rest1241) => {
return Call(P2_48, V.Undef, Call(hp_1094, V.Undef, u_1246, ((V)(t1_1091)), ((V)(mt_1092))));
}, 1, "", true)), "join", ref _ic[269], ((V)("L")))).S("L").V(InvokeC(InvokeC(InvokeC(InvokeC(TS_1095, "slice", ref _ic[270]), "reverse", ref _ic[271]), "map", ref _ic[272], Fn((V _arrowThis1255, int _argc1248, V t_1254, V _a1251, V _a1252, V _a1253, V[] _rest1249) => {
return Call(P2_48, V.Undef, Call(hp_1094, V.Undef, ((V)(u1_1089)), t_1254, ((V)(mt_1092))));
}, 1, "", true)), "join", ref _ic[273], ((V)("L")))).End()));
v_1100.S(string.Concat("<path d=\"", ToStr(rim_1109), "\" stroke=\"#ffc874\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((7D * ToNum(GetC(G_1086, "s", ref _ic[274]))))))), "\" fill=\"none\" filter=\"url(#cb3)\" opacity=\"0.6\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.4;0.8;0.4")), ((V)(7D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path><path d=\"", ToStr(rim_1109), "\" stroke=\"#fff2d0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(GetC(G_1086, "s", ref _ic[275]))))))), "\" fill=\"none\"/>"));
s_1097.S(string.Concat("<path d=\"", ToStr(O_1093), "\" fill=\"none\" stroke=\"#ffd9a0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((12D * ToNum(GetC(G_1086, "s", ref _ic[276]))))))), "\" opacity=\"0.25\" filter=\"url(#cb6)\"/><defs><clipPath id=\"k27t\"><path d=\"", ToStr(O_1093), "\"/></clipPath></defs><g clip-path=\"url(#k27t)\">", v_1100.Str, "</g>"));
s_1097.S(string.Concat("<path d=\"", ToStr(O_1093), "\" fill=\"none\" stroke=\"#fbf6ec\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((4D * ToNum(GetC(G_1086, "s", ref _ic[277]))))))), "\"/><path d=\"", ToStr(O_1093), "\" fill=\"none\" stroke=\"#9e7424\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((2.2 * ToNum(GetC(G_1086, "s", ref _ic[278]))))))), "\"/><path d=\"", ToStr(O_1093), "\" fill=\"none\" stroke=\"#e2b552\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.3 * ToNum(GetC(G_1086, "s", ref _ic[279]))))))), "\"/><path d=\"", ToStr(O_1093), "\" fill=\"none\" stroke=\"#fff0b8\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(GetC(G_1086, "s", ref _ic[280]))))))), "\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.4) * ToNum(GetC(G_1086, "s", ref _ic[281]))))))), ")\"/>"));
return ((V)(JsStrBuf.Begin().S(s_1097.Str).V(Call(cShade_53, V.Undef, G_1086, ((V)(0.2)), ((V)(0.05)))).V(Call(mould_44, V.Undef, G_1086, ((V)(6D)), Arr(((V)("#dccdb2")), ((V)("#f6eee0")), ((V)("#d2c1a3")), ((V)("#fbf5ea")), ((V)("#e6d9c2"))), ((V)("#ffffff")), ((V)(string.Concat("<path d=\"", ToStr(GetC(Call(band_43, V.Undef, G_1086, ((V)(6D)), ((V)(0D)), ((V)(1D))), "lip", ref _ic[282])), "\" stroke=\"#d4a548\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(GetC(G_1086, "s", ref _ic[283]))))))), "\" fill=\"none\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(GetC(G_1086, "s", ref _ic[284]))))))), ")\"/>"))))).End()));
return default;
}, 1, "cTray", false);
cOnyx_62 = Fn((V _self1256, int _argc1257, V G_1263, V _a1260, V _a1261, V _a1262, V[] _rest1258) => {
V R_1264 = default;
double NU_1265 = 0;
double NT_1266 = 0;
double du_1267 = 0;
double dt_1268 = 0;
V SL_1269 = default;
JsStrBuf s_1270 = null;
JsStrBuf bw_1271 = null;
JsStrBuf bands_1272 = null;
JsStrBuf gl_1273 = null;
if (_self1256.IsNullish) _self1256 = GlobalV;
R_1264 = Call(rng_13, V.Undef, ((V)("onyx27")));
NU_1265 = 4D;
NT_1266 = 3D;
du_1267 = (1D / NU_1265);
dt_1268 = (1D / NT_1266);
SL_1269 = Arr(((V)("#f6dfb2")), ((V)("#f3d7a2")), ((V)("#f8e5c0")), ((V)("#f1d29c")));
s_1270 = JsStrBuf.Local(string.Concat("<defs><linearGradient id=\"k27b\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8a5f1e\"/><stop offset=\"0.35\" stop-color=\"#f2cf7a\"/><stop offset=\"0.5\" stop-color=\"#fff0b8\"/><stop offset=\"0.7\" stop-color=\"#d9a84a\"/><stop offset=\"1\" stop-color=\"#7a5418\"/></linearGradient>", "<radialGradient id=\"k27o\"><stop offset=\"0\" stop-color=\"#fffaf0\" stop-opacity=\"0.75\"/><stop offset=\"0.5\" stop-color=\"#ffe2a8\" stop-opacity=\"0.3\"/><stop offset=\"1\" stop-color=\"#ffd080\" stop-opacity=\"0\"/></radialGradient>", string.Concat("<radialGradient id=\"k27n\" cx=\"0.4\" cy=\"0.35\" r=\"0.7\"><stop offset=\"0\" stop-color=\"#fff6d8\"/><stop offset=\"0.4\" stop-color=\"#e8bc62\"/><stop offset=\"1\" stop-color=\"#8a5f1e\"/></radialGradient></defs><path d=\"", ToStr(GetC(G_1263, "tr", ref _ic[285])), "\" fill=\"#e8c890\"/>")));
{
double j_1274 = 0;
j_1274 = 0D;
while (true) {
if (!((j_1274 < NT_1266))) break;
{
double i_1276 = 0;
i_1276 = 0D;
while (true) {
if (!((i_1276 < NU_1265))) break;
s_1270.S(string.Concat("<path d=\"", ToStr(InvokeC(G_1263, "quad", ref _ic[286], ((V)(((i_1276 * du_1267) - (NumTruthy(i_1276) ? 0D : 0.05)))), ((V)((j_1274 * dt_1268))), ((V)((((i_1276 + 1D) * du_1267) + ((i_1276 == (NU_1265 - 1D)) ? 0.05 : 0D)))), ((V)(((j_1274 + 1D) * dt_1268))))), "\" fill=\"", ToStr(GetIdx(SL_1269, ((i_1276 + (j_1274 * 2D)) % 4D))), "\"/>"));
i_1276++;
}
}
j_1274++;
}
}
s_1270.V(Call(cBlots_55, V.Undef, G_1263, ((V)("onx1")), ((V)(12D)), Arr(((V)("#e2a556")), ((V)("#fff4dc")), ((V)("#d99a4c"))), ((V)(0.45)), ((V)(70D))));
bw_1271 = new JsStrBuf("");
bands_1272 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis1285, int _argc1278, V f_1284, V _a1281, V _a1282, V _a1283, V[] _rest1279) => {
double c_1286 = 0;
double A_1287 = 0;
double fr_1288 = 0;
double ph_1289 = 0;
double A2_1290 = 0;
c_1286 = (((-0.05) + (ToNum(f_1284) * 0.22)) + (ToNum(Call(R_1264, V.Undef)) * 0.06));
A_1287 = (0.05 + (ToNum(Call(R_1264, V.Undef)) * 0.08));
fr_1288 = (4D + (ToNum(Call(R_1264, V.Undef)) * 5D));
ph_1289 = (ToNum(Call(R_1264, V.Undef)) * 6D);
A2_1290 = (0.02 + (ToNum(Call(R_1264, V.Undef)) * 0.02));
Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis1298, int _argc1291, V k_1297, V _a1294, V _a1295, V _a1296, V[] _rest1292) => {
double off_1299 = 0;
V col_1300 = default;
double w_1301 = 0;
V d_1302 = default;
off_1299 = (ToNum(k_1297) * (0.008 + (ToNum(Call(R_1264, V.Undef)) * 0.012)));
col_1300 = GetK(Arr(((V)("#fff3da")), ((V)("#d49a50")), ((V)("#f8e4bc")), ((V)("#bf8640")), ((V)("#ffffff")), ((V)("#e3b06a")), ((V)("#fff8ea"))), k_1297);
w_1301 = ((0.3 + (ToNum(Call(R_1264, V.Undef)) * 1.6)) * ToNum(GetC(G_1263, "s", ref _ic[287])));
d_1302 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_18, V.Undef, ((V)(27D)), Fn((V _arrowThis1310, int _argc1303, V q_1309, V _a1306, V _a1307, V _a1308, V[] _rest1304) => {
double u_1311 = 0;
double x_1312 = 0;
u_1311 = ((-0.05) + (ToNum(q_1309) * 0.0423));
x_1312 = System.Math.Abs((u_1311 - 0.5));
return InvokeC(G_1263, "P", ref _ic[288], ((V)(u_1311)), ((V)((((c_1286 + off_1299) + (A_1287 * FdLibm.Sin(((x_1312 * fr_1288) + ph_1289)))) + (A2_1290 * FdLibm.Sin(((x_1312 * 17D) + (ph_1289 * 2D))))))));
return default;
}, 1, "", true)), "join", ref _ic[289], ((V)("L")))).End()));
bands_1272.S(string.Concat("<path d=\"", ToStr(d_1302), "\" stroke=\"", ToStr(col_1300), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)(w_1301)))), "\" fill=\"none\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 + (ToNum(Call(R_1264, V.Undef)) * 0.4)))))), "\" stroke-linejoin=\"round\"/>"));
if (SEqN(k_1297, 2D)) {
bw_1271.V(d_1302);
}
return default;
}, 1, "", true));
return default;
}, 1, "", true));
s_1270.S(string.Concat("<g filter=\"url(#cb1)\"><path d=\"", bw_1271.Str, "\" stroke=\"#d08c3c\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((5D * ToNum(GetC(G_1263, "s", ref _ic[290]))))))), "\" fill=\"none\" opacity=\"0.35\"/></g>")).S(bands_1272.Str);
s_1270.V(InvokeC(Call(rep_18, V.Undef, ((V)(110D)), Fn((V _arrowThis1319, int _argc1313, V _a1315, V _a1316, V _a1317, V _a1318, V[] _rest1314) => {
V P_1320 = default;
P_1320 = Call(cE_49, V.Undef, G_1263, Call(R_1264, V.Undef), Call(R_1264, V.Undef));
return Call(cEl_52, V.Undef, P_1320, ((V)((0.3 * ToNum(GetC(P_1320, "z", ref _ic[291]))))), ((V)(((0.3 * ToNum(GetC(P_1320, "z", ref _ic[292]))) * ToNum(GetC(P_1320, "q", ref _ic[293]))))), ((V)(string.Concat("fill=\"", (LtN(Call(R_1264, V.Undef), 0.6) ? "#fffaf0" : "#b77a34"), "\" opacity=\"0.55\""))));
return default;
}, 0, "", true)), "join", ref _ic[294], ((V)(""))));
{
double j_1321 = 0;
j_1321 = 0D;
while (true) {
if (!((j_1321 < NT_1266))) break;
{
double i_1323 = 0;
i_1323 = 0D;
while (true) {
if (!((i_1323 < NU_1265))) break;
V P_1325 = default;
double w_1326 = 0;
double h_1327 = 0;
P_1325 = Call(cE_49, V.Undef, G_1263, ((V)(((i_1323 + 0.5) * du_1267))), ((V)(((j_1321 + 0.5) * dt_1268))));
w_1326 = (ToNum(InvokeC(G_1263, "x", ref _ic[296], ((V)(((i_1323 + 1D) * du_1267))), GetC(P_1325, "y", ref _ic[295]))) - ToNum(InvokeC(G_1263, "x", ref _ic[298], ((V)((i_1323 * du_1267))), GetC(P_1325, "y", ref _ic[297]))));
h_1327 = (ToNum(InvokeC(G_1263, "y", ref _ic[299], ((V)(((j_1321 + 1D) * dt_1268))))) - ToNum(InvokeC(G_1263, "y", ref _ic[300], ((V)((j_1321 * dt_1268))))));
s_1270.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetC(P_1325, "x", ref _ic[301]))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetC(P_1325, "y", ref _ic[302]))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((w_1326 * 0.6))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((h_1327 * 0.7))))), "\" fill=\"url(#k27o)\" opacity=\"0.6\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.45;0.85;0.45")), ((V)(9D)), ((V)((-((i_1323 * 2D) + (j_1321 * 3D))))), Call(SPL_15, V.Undef, ((V)(2D))))), "</ellipse>"));
i_1323++;
}
}
j_1321++;
}
}
s_1270.S(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(GetC(G_1263, "W", ref _ic[303]))) * 0.4))))), "\" y=\"0\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetC(G_1263, "W", ref _ic[304])) * 0.1))))), "\" height=\"", ToStr(Call(f1_16, V.Undef, GetC(G_1263, "H", ref _ic[305]))), "\" fill=\"#ffffff\" opacity=\"0.14\" transform=\"skewX(-25)\">", ToStr(Call(at_47, V.Undef, ((V)("translate")), ((V)(string.Concat("0 0;0 0;", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetC(G_1263, "W", ref _ic[306])) * 1.7))))), " 0"))), ((V)(13D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.6;1\"")))), "</rect>"));
gl_1273 = JsStrBuf.Local("");
{
double i_1328 = 0;
i_1328 = 1D;
while (true) {
if (!((i_1328 < NU_1265))) break;
gl_1273.S("M").V(InvokeC(G_1263, "P", ref _ic[307], ((V)((i_1328 * du_1267))), ((V)((-0.02))))).S("L").V(InvokeC(G_1263, "P", ref _ic[308], ((V)((i_1328 * du_1267))), ((V)(1.02))));
i_1328++;
}
}
{
double j_1330 = 0;
j_1330 = 1D;
while (true) {
if (!((j_1330 < NT_1266))) break;
gl_1273.V(InvokeC(G_1263, "hl", ref _ic[310], InvokeC(G_1263, "y", ref _ic[309], ((V)((j_1330 * dt_1268))))));
j_1330++;
}
}
s_1270.S(string.Concat("<path d=\"", gl_1273.Str, "\" stroke=\"#7a5418\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.5 * ToNum(GetC(G_1263, "s", ref _ic[311]))))))), "\" fill=\"none\"/><path d=\"", gl_1273.Str, "\" stroke=\"url(#k27b)\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D * ToNum(GetC(G_1263, "s", ref _ic[312]))))))), "\" fill=\"none\"/><path d=\"", gl_1273.Str, "\" stroke=\"#fff3c8\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(GetC(G_1263, "s", ref _ic[313]))))))), "\" fill=\"none\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.25) * ToNum(GetC(G_1263, "s", ref _ic[314]))))))), ")\"/>"));
{
V P_1332 = default;
V z_1333 = default;
V q_1334 = default;
double R0_1335 = 0;
V cx_1336 = default;
V cy_1337 = default;
V D_1338 = default;
JsStrBuf v_1339 = null;
V pp_1340 = default;
V vn_1341 = default;
V c1_1342 = default;
double rr_1343 = 0;
P_1332 = Call(cE_49, V.Undef, G_1263, ((V)(0.5)), ((V)(0.42)));
z_1333 = GetC(P_1332, "z", ref _ic[315]);
q_1334 = GetC(P_1332, "q", ref _ic[316]);
R0_1335 = (20D * ToNum(z_1333));
cx_1336 = GetC(P_1332, "x", ref _ic[317]);
cy_1337 = GetC(P_1332, "y", ref _ic[318]);
D_1338 = Fn((V _arrowThis1351, int _argc1344, V m_1350, V _a1347, V _a1348, V _a1349, V[] _rest1345) => {
return NewObj(2).Put("x", cx_1336).Put("y", Call(cHi_50, V.Undef, G_1263, cy_1337, m_1350)).V;
}, 1, "", true);
v_1339 = new JsStrBuf(JsStrBuf.Begin().V(Add(Add(Add(Add(Call(cEl_52, V.Undef, P_1332, ((V)((R0_1335 * 1.2))), ((V)(((R0_1335 * 1.2) * ToNum(q_1334)))), ((V)("fill=\"#000000\" opacity=\"0.18\" filter=\"url(#cb3)\"")), ((V)((0.8 * ToNum(z_1333))))), Call(cEl_52, V.Undef, P_1332, ((V)((R0_1335 * 1.1))), ((V)(((R0_1335 * 1.1) * ToNum(q_1334)))), ((V)(string.Concat("fill=\"url(#k27b)\" stroke=\"#6a4612\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(z_1333)))))), "\""))))), Call(cEl_52, V.Undef, P_1332, ((V)((R0_1335 * 0.96))), ((V)(((R0_1335 * 0.96) * ToNum(q_1334)))), ((V)("fill=\"#3a2410\"")))), Call(cEl_52, V.Undef, Call(D_1338, V.Undef, ((V)(1.025))), ((V)((R0_1335 * 0.8))), ((V)(((R0_1335 * 0.8) * ToNum(q_1334)))), ((V)("fill=\"#24160a\"")))), Call(cEl_52, V.Undef, Call(D_1338, V.Undef, ((V)(1.05))), ((V)((R0_1335 * 0.55))), ((V)(((R0_1335 * 0.55) * ToNum(q_1334)))), ((V)("fill=\"#160d05\""))))).S(string.Concat("<g>", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.3;0.75;0.3")), ((V)(5D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), ToStr(Call(cEl_52, V.Undef, Call(D_1338, V.Undef, ((V)(1.05))), ((V)((R0_1335 * 0.5))), ((V)(((R0_1335 * 0.5) * ToNum(q_1334)))), ((V)("fill=\"#ffd99a\" filter=\"url(#cb3)\"")))), "</g>")).End());
pp_1340 = Fn((V _arrowThis1360, int _argc1352, V r_1358, V b_1359, V _a1356, V _a1357, V[] _rest1353) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, ((V)((FdLibm.Cos(ToNum(b_1359)) * ToNum(r_1358)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((FdLibm.Sin(ToNum(b_1359)) * ToNum(r_1358)))))).End()));
}, 2, "", true);
vn_1341 = InvokeC(Call(rep_18, V.Undef, ((V)(20D)), Fn((V _arrowThis1368, int _argc1361, V k_1367, V _a1364, V _a1365, V _a1366, V[] _rest1362) => {
double a_1369 = 0;
a_1369 = (((ToNum(k_1367) / 20D) * 2D) * PI_11);
return ((V)(string.Concat("M", ToStr(Call(pp_1340, V.Undef, ((V)((R0_1335 * 0.28))), ((V)(a_1369)))), "Q", ToStr(Call(pp_1340, V.Undef, ((V)((R0_1335 * 0.62))), ((V)((a_1369 + 0.32))))), " ", ToStr(Call(pp_1340, V.Undef, ((V)((R0_1335 * 0.9))), ((V)((a_1369 + 0.75))))))));
return default;
}, 1, "", true)), "join", ref _ic[319], ((V)("")));
c1_1342 = Call(D_1338, V.Undef, ((V)(1.015)));
v_1339.S(string.Concat("<g transform=\"translate(", ToStr(Call(f1_16, V.Undef, GetC(c1_1342, "x", ref _ic[320]))), " ", ToStr(Call(f1_16, V.Undef, GetC(c1_1342, "y", ref _ic[321]))), ") scale(1 ", ToStr(Call(n4_17, V.Undef, q_1334)), ")\"><g>", ToStr(Call(at_47, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(18D)), ((V)(0D)), ((V)("")))), "<path d=\"", ToStr(vn_1341), "\" stroke=\"#6a4612\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.6 * ToNum(z_1333)))))), "\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"", ToStr(vn_1341), "\" stroke=\"#d4a548\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.05 * ToNum(z_1333)))))), "\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"", ToStr(vn_1341), "\" stroke=\"#fff0b8\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(z_1333)))))), "\" fill=\"none\" stroke-linecap=\"round\" transform=\"translate(", ToStr(Call(f1_16, V.Undef, ((V)(((-0.3) * ToNum(z_1333)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.3) * ToNum(z_1333)))))), ")\"/></g>")).S(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((R0_1335 * 0.22))))), "\" fill=\"url(#k27n)\" stroke=\"#7a5418\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(z_1333)))))), "\"/><ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)(((-R0_1335) * 0.07))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(((-R0_1335) * 0.08))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((R0_1335 * 0.08))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((R0_1335 * 0.05))))), "\" fill=\"#ffffff\" opacity=\"0.8\"/></g>"));
rr_1343 = (R0_1335 * 1.03);
v_1339.S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cx_1336) - rr_1343))))), " ", ToStr(Call(f1_16, V.Undef, cy_1337)), "A", ToStr(Call(f1_16, V.Undef, ((V)(rr_1343)))), " ", ToStr(Call(f1_16, V.Undef, ((V)((rr_1343 * ToNum(q_1334)))))), " 0 0 1 ", ToStr(Call(f1_16, V.Undef, Add(cx_1336, ((V)((rr_1343 * 0.3)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cy_1337) - ((rr_1343 * ToNum(q_1334)) * 0.95)))))), "\" stroke=\"#fff6d0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(z_1333)))))), "\" fill=\"none\" stroke-linecap=\"round\"/>"));
Call(rep_18, V.Undef, ((V)(12D)), Fn((V _arrowThis1377, int _argc1370, V i_1376, V _a1373, V _a1374, V _a1375, V[] _rest1371) => {
double a0_1378 = 0;
V d_1379 = default;
double dur_1380 = 0;
V b_1381 = default;
a0_1378 = (((ToNum(i_1376) / 12D) * 2D) * PI_11);
d_1379 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis1389, int _argc1382, V k_1388, V _a1385, V _a1386, V _a1387, V[] _rest1383) => {
double f_1390 = 0;
double r_1391 = 0;
double a_1392 = 0;
f_1390 = (ToNum(k_1388) / 15D);
r_1391 = (R0_1335 * (3.2 - (2.9 * f_1390)));
a_1392 = (a0_1378 + (f_1390 * 2.2));
return Call(P2_48, V.Undef, Arr(Add(cx_1336, ((V)((FdLibm.Cos(a_1392) * r_1391)))), Add(cy_1337, ((V)(((FdLibm.Sin(a_1392) * r_1391) * ToNum(q_1334)))))));
return default;
}, 1, "", true)), "join", ref _ic[322], ((V)("L")))).End()));
dur_1380 = (6D + (ToNum(i_1376) % 4D));
b_1381 = Call(n4_17, V.Undef, ((V)(((-ToNum(i_1376)) * 0.7))));
v_1339.S(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(z_1333)))))), "\" fill=\"#ffe7a8\" opacity=\"0\"><animateMotion path=\"", ToStr(d_1379), "\" dur=\"", NumStr(dur_1380), "s\" begin=\"", ToStr(b_1381), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0;0.95;0.9;0\" keyTimes=\"0;0.15;0.8;1\" dur=\"", NumStr(dur_1380), "s\" begin=\"", ToStr(b_1381), "s\" repeatCount=\"indefinite\"/></circle>"));
return default;
}, 1, "", true));
s_1270.S(v_1339.Str);
}
s_1270.V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis1400, int _argc1393, V i_1399, V _a1396, V _a1397, V _a1398, V[] _rest1394) => {
V P_1401 = default;
V z_1402 = default;
P_1401 = Call(cE_49, V.Undef, G_1263, ((V)((0.05 + (ToNum(Call(R_1264, V.Undef)) * 0.9)))), ((V)((0.05 + (ToNum(Call(R_1264, V.Undef)) * 0.9)))));
z_1402 = GetC(P_1401, "z", ref _ic[323]);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetC(P_1401, "x", ref _ic[324])) - (1.4 * ToNum(z_1402))))))), " ", ToStr(Call(f1_16, V.Undef, GetC(P_1401, "y", ref _ic[325]))), "H", ToStr(Call(f1_16, V.Undef, Add(GetC(P_1401, "x", ref _ic[326]), ((V)((1.4 * ToNum(z_1402))))))), "M", ToStr(Call(f1_16, V.Undef, GetC(P_1401, "x", ref _ic[327]))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetC(P_1401, "y", ref _ic[328])) - (0.9 * ToNum(z_1402))))))), "V", ToStr(Call(f1_16, V.Undef, Add(GetC(P_1401, "y", ref _ic[329]), ((V)((0.9 * ToNum(z_1402))))))), "\" stroke=\"#fff8e0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(z_1402)))))), "\" stroke-linecap=\"round\" opacity=\"0\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0;0;0.9;0")), ((V)((5D + (ToNum(i_1399) % 4D)))), ((V)(((-ToNum(i_1399)) * 0.9))), ((V)(" keyTimes=\"0;0.7;0.8;1\"")))), "</path>")));
return default;
}, 1, "", true)), "join", ref _ic[330], ((V)(""))));
return ((V)(JsStrBuf.Begin().S(s_1270.Str).V(Call(cShade_53, V.Undef, G_1263, ((V)(0.1)), ((V)(0.04)))).V(Call(mould_44, V.Undef, G_1263, ((V)(2.6)), Arr(((V)("#2a1e14")), ((V)("#7a5a2c")), ((V)("#c99a44"))), ((V)("#fff0c8")), ((V)(string.Concat("<path d=\"", ToStr(GetC(Call(band_43, V.Undef, G_1263, ((V)(2.6)), ((V)(0D)), ((V)(1D))), "lip", ref _ic[331])), "\" stroke=\"#ffd99a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((3D * ToNum(GetC(G_1263, "s", ref _ic[332]))))))), "\" fill=\"none\" filter=\"url(#cb3)\" opacity=\"0.5\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.3;0.65;0.3")), ((V)(6D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path>"))))).End()));
return default;
}, 1, "cOnyx", false);
RD_8 = GetC(G("window"), "RenoDraw", ref _ic[333]);
X_9 = GetC(G("window"), "House3D", ref _ic[334]);
if (!(Truthy(((((((((((RD_8 is var _t1403 && !Truthy(_t1403) ? _t1403 : GetC(RD_8, "PLUS26", ref _ic[335])) is var _t1404 && !Truthy(_t1404) ? _t1404 : GetC(RD_8, "H20", ref _ic[336])) is var _t1405 && !Truthy(_t1405) ? _t1405 : GetC(RD_8, "H21", ref _ic[337])) is var _t1406 && !Truthy(_t1406) ? _t1406 : GetC(RD_8, "H14", ref _ic[338])) is var _t1407 && !Truthy(_t1407) ? _t1407 : GetC(RD_8, "H11", ref _ic[339])) is var _t1408 && !Truthy(_t1408) ? _t1408 : GetC(RD_8, "N", ref _ic[340])) is var _t1409 && !Truthy(_t1409) ? _t1409 : GetC(RD_8, "H13", ref _ic[341])) is var _t1410 && !Truthy(_t1410) ? _t1410 : GetC(RD_8, "H10", ref _ic[342])) is var _t1411 && !Truthy(_t1411) ? _t1411 : X_9) is var _t1412 && !Truthy(_t1412) ? _t1412 : GetC(X_9, "K", ref _ic[343]))))) {
Call(G("setTimeout"), V.Undef, boot_1413.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS27", ref _ic[344]))) {
return default;
}
shade_10 = GetC(GetC(X_9, "K", ref _ic[345]), "shade", ref _ic[346]);
PI_11 = System.Math.PI;
H_12 = GetC(RD_8, "H10", ref _ic[347]);
{ V _t1414 = H_12;
if (_t1414.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1414));
{ V _t1415 = Get(_t1414, "rng");
rng_13 = _t1415; }
{ V _t1416 = Get(_t1414, "an");
an_14 = _t1416; }
{ V _t1417 = Get(_t1414, "SPL");
SPL_15 = _t1417; }
{ V _t1418 = Get(_t1414, "f1");
f1_16 = _t1418; }
{ V _t1419 = Get(_t1414, "n4");
n4_17 = _t1419; }
{ V _t1420 = Get(_t1414, "rep");
rep_18 = _t1420; } }
{ V _t1421 = GetC(RD_8, "H13", ref _ic[348]);
if (_t1421.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1421));
{ V _t1422 = Get(_t1421, "FL");
FL_19 = _t1422; }
{ V _t1423 = Get(_t1421, "fblot");
fblot_20 = _t1423; } }
{ V _t1424 = GetC(RD_8, "H20", ref _ic[349]);
if (_t1424.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1424));
{ V _t1425 = Get(_t1424, "W");
W_21 = _t1425; }
{ V _t1426 = Get(_t1424, "polyW");
polyW_22 = _t1426; }
{ V _t1427 = Get(_t1424, "lineW");
lineW_23 = _t1427; }
{ V _t1428 = Get(_t1424, "crvW");
crvW_24 = _t1428; }
{ V _t1429 = Get(_t1424, "chip");
chip_25 = _t1429; } }
TR_26 = ((V)("M14 0H66L80 56H0Z"));
wk_27 = Fn((V _arrowThis1437, int _argc1430, V v_1436, V _a1433, V _a1434, V _a1435, V[] _rest1431) => {
return ((V)(((52D + (28D * ToNum(v_1436))) / 80D)));
}, 1, "", true);
gv_28 = Fn((V _arrowThis1445, int _argc1438, V t_1444, V _a1441, V _a1442, V _a1443, V[] _rest1439) => {
return ((V)((ToNum(t_1444) * (0.7 + (0.3 * ToNum(t_1444))))));
}, 1, "", true);
K_29 = Fn((V _arrowThis1453, int _argc1446, V y_1452, V _a1449, V _a1450, V _a1451, V[] _rest1447) => {
return ((V)((Truthy(GetC(RD_8, "_FLAT", ref _ic[350])) ? 0.82 : H1455(H1454(ToNum(y_1452))))));
}, 1, "", true);
pt_30 = Fn((V _arrowThis1463, int _argc1456, V p_1462, V _a1459, V _a1460, V _a1461, V[] _rest1457) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, GetIdx(p_1462, 0D))).S(" ").V(Call(f1_16, V.Undef, GetIdx(p_1462, 1D))).End()));
}, 1, "", true);
quadW_31 = Fn((V _arrowThis1474, int _argc1464, V u0_1470, V y0_1471, V u1_1472, V y1_1473, V[] _rest1465) => {
return Call(polyW_22, V.Undef, Arr(Arr(u0_1470, y0_1471), Arr(u1_1472, y0_1471), Arr(u1_1472, y1_1473), Arr(u0_1470, y1_1473)));
}, 4, "", true);
dot_32 = Fn((V _arrowThis1485, int _argc1475, V u_1481, V y_1482, V r_1483, V ex_1484, V[] _rest1476) => {
Tup p_1486 = default;
V k_1487 = default;
p_1486 = CallT(W_21, V.Undef, u_1481, y_1482);
k_1487 = Call(K_29, V.Undef, y_1482);
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, p_1486.Get(0))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, p_1486.Get(1))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_1483) * ToNum(k_1487)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(r_1483) * ToNum(k_1487)) * (0.55 + (0.2 * H1454(ToNum(y_1482))))))))), "\" ", ToStr(ex_1484), "/>")));
return default;
}, 4, "", true);
dotD_33 = Fn((V _arrowThis1497, int _argc1488, V u_1494, V y_1495, V r_1496, V _a1493, V[] _rest1489) => {
Tup p_1498 = default;
V k_1499 = default;
double rx_1500 = 0;
double ry_1501 = 0;
p_1498 = CallT(W_21, V.Undef, u_1494, y_1495);
k_1499 = Call(K_29, V.Undef, y_1495);
rx_1500 = (ToNum(r_1496) * ToNum(k_1499));
ry_1501 = (rx_1500 * (0.55 + (0.2 * H1454(ToNum(y_1495)))));
return ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(p_1498.Get(0)) - rx_1500))))), " ", ToStr(Call(f1_16, V.Undef, p_1498.Get(1))), "a", ToStr(Call(f1_16, V.Undef, ((V)(rx_1500)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(ry_1501)))), " 0 1 0 ", ToStr(Call(f1_16, V.Undef, ((V)((2D * rx_1500))))), " 0a", ToStr(Call(f1_16, V.Undef, ((V)(rx_1500)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(ry_1501)))), " 0 1 0 ", ToStr(Call(f1_16, V.Undef, ((V)(((-2D) * rx_1500))))), " 0Z")));
return default;
}, 3, "", true);
rrW_34 = Fn((V _arrowThis1514, int _argc1502, V u0_1508, V y0_1509, V u1_1510, V y1_1511, V[] _rest1503) => {
V P_1515 = default;
V ru_1512 = default;
V ry_1513 = default;
ru_1512 = (_argc1502 > 4 ? _rest1503[0] : V.Undef);
ry_1513 = (_argc1502 > 5 ? _rest1503[1] : V.Undef);
P_1515 = Arr();
InvokeC(Arr(Arr(((V)((ToNum(u1_1510) - ToNum(ru_1512)))), Add(y0_1509, ry_1513), ((V)(((-PI_11) / 2D)))), Arr(((V)((ToNum(u1_1510) - ToNum(ru_1512)))), ((V)((ToNum(y1_1511) - ToNum(ry_1513)))), ((V)(0D))), Arr(Add(u0_1508, ru_1512), ((V)((ToNum(y1_1511) - ToNum(ry_1513)))), ((V)((PI_11 / 2D)))), Arr(Add(u0_1508, ru_1512), Add(y0_1509, ry_1513), ((V)(PI_11)))), "forEach", ref _ic[352], Fn((V _arrowThis1529, int _argc1516, V _a1518, V _a1519, V _a1520, V _a1521, V[] _rest1517) => {
V cu_1524 = default;
V cy_1526 = default;
V a0_1528 = default;
{ V _t1522 = ListOf(_a1518);
{ V _t1523 = GetIdx(_t1522, 0D);
cu_1524 = _t1523; }
{ V _t1525 = GetIdx(_t1522, 1D);
cy_1526 = _t1525; }
{ V _t1527 = GetIdx(_t1522, 2D);
a0_1528 = _t1527; }
}
{
double i_1530 = 0;
i_1530 = 0D;
while (true) {
if (!((i_1530 <= 4D))) break;
V a_1532 = default;
a_1532 = Add(a0_1528, ((V)(((i_1530 / 8D) * PI_11))));
InvokeC(P_1515, "push", ref _ic[351], Arr(Add(cu_1524, ((V)((ToNum(ru_1512) * FdLibm.Cos(ToNum(a_1532)))))), Add(cy_1526, ((V)((ToNum(ry_1513) * FdLibm.Sin(ToNum(a_1532))))))));
i_1530++;
}
}
return default;
}, 1, "", true));
return Call(polyW_22, V.Undef, P_1515);
return default;
}, 6, "", true);
refl_35 = Fn((V _arrowThis1541, int _argc1533, V op_1539, V col_1540, V _a1537, V _a1538, V[] _rest1534) => {
return ((V)(string.Concat("<g filter=\"url(#fb3)\"><path d=\"", ToStr(Call(polyW_22, V.Undef, Arr(Arr(((V)(0.17)), ((V)(0D))), Arr(((V)(0.33)), ((V)(0D))), Arr(((V)(0.37)), ((V)(0.5))), Arr(((V)(0.14)), ((V)(0.5)))))), "\" fill=\"", ToStr((col_1540 is var _t1542 && Truthy(_t1542) ? _t1542 : ((V)("#ffffff")))), "\" opacity=\"", ToStr(op_1539), "\"/><path d=\"", ToStr(Call(polyW_22, V.Undef, Arr(Arr(((V)(0.2)), ((V)(0D))), Arr(((V)(0.3)), ((V)(0D))), Arr(((V)(0.32)), ((V)(0.3))), Arr(((V)(0.18)), ((V)(0.3)))))), "\" fill=\"", ToStr((col_1540 is var _t1543 && Truthy(_t1543) ? _t1543 : ((V)("#ffffff")))), "\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(op_1539) * 0.8))))), "\"/>", ToStr(Call(dot_32, V.Undef, ((V)(0.55)), ((V)(0.22)), ((V)(7D)), ((V)(string.Concat("fill=\"", ToStr((col_1540 is var _t1544 && Truthy(_t1544) ? _t1544 : ((V)("#ffffff")))), "\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(op_1539) * 0.7))))), "\""))))), "</g>")));
}, 2, "", true);
walk_36 = Fn((V _arrowThis1558, int _argc1545, V R_1551, V u_1552, V y_1553, V du_1554, V[] _rest1546) => {
V P_1559 = default;
V dy_1555 = default;
V n_1556 = default;
V jit_1557 = default;
dy_1555 = (_argc1545 > 4 ? _rest1546[0] : V.Undef);
n_1556 = (_argc1545 > 5 ? _rest1546[1] : V.Undef);
jit_1557 = (_argc1545 > 6 ? _rest1546[2] : V.Undef);
P_1559 = Arr(Arr(u_1552, y_1553));
{
double i_1560 = 0;
i_1560 = 0D;
while (true) {
if (!(Lt(((V)(i_1560)), n_1556))) break;
u_1552 = Add(u_1552, Add(du_1554, ((V)(((ToNum(Call(R_1551, V.Undef)) - 0.5) * ToNum(jit_1557))))));
y_1553 = Add(y_1553, Add(dy_1555, ((V)((((ToNum(Call(R_1551, V.Undef)) - 0.5) * ToNum(jit_1557)) * 1.4)))));
InvokeC(P_1559, "push", ref _ic[353], Arr(u_1552, y_1553));
i_1560++;
}
}
return P_1559;
return default;
}, 7, "", true);
heel_37 = Fn((V _arrowThis1572, int _argc1562, V R_1568, V n_1569, V u0_1570, V u1_1571, V[] _rest1563) => {
return InvokeC(Call(rep_18, V.Undef, n_1569, Fn((V _arrowThis1579, int _argc1573, V _a1575, V _a1576, V _a1577, V _a1578, V[] _rest1574) => {
double y_1580 = 0;
V u_1581 = default;
V p_1582 = default;
V k_1583 = default;
double l_1584 = 0;
double a_1585 = 0;
y_1580 = (0.15 + (ToNum(Call(R_1568, V.Undef)) * 0.85));
u_1581 = Add(u0_1570, ((V)((ToNum(Call(R_1568, V.Undef)) * (ToNum(u1_1571) - ToNum(u0_1570))))));
p_1582 = Call(W_21, V.Undef, u_1581, ((V)(y_1580)));
k_1583 = Call(K_29, V.Undef, ((V)(y_1580)));
l_1584 = ((1D + (ToNum(Call(R_1568, V.Undef)) * 2.2)) * ToNum(k_1583));
a_1585 = ((ToNum(Call(R_1568, V.Undef)) - 0.5) * 1.4);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(pt_30, V.Undef, p_1582)), "q", ToStr(Call(f1_16, V.Undef, ((V)(((l_1584 * 0.5) * FdLibm.Cos(a_1585)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.4) * ToNum(k_1583)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((l_1584 * FdLibm.Cos(a_1585)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((l_1584 * FdLibm.Sin(a_1585)) * 0.5))))), "\" stroke=\"#2e2a26\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)(((0.14 + (ToNum(Call(R_1568, V.Undef)) * 0.22)) * ToNum(k_1583)))))), "\" stroke-linecap=\"round\" fill=\"none\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_1568, V.Undef)) * 0.35)))))), "\"/>")));
return default;
}, 0, "", true)), "join", ref _ic[354], ((V)("")));
}, 4, "", true);
{ V _t1586 = GetC(RD_8, "H21", ref _ic[355]);
if (_t1586.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1586));
{ V _t1587 = Get(_t1586, "band");
band_43 = _t1587; }
{ V _t1588 = Get(_t1586, "mould");
mould_44 = _t1588; }
{ V _t1589 = Get(_t1586, "mkV");
mkV_45 = _t1589; } }
CFRM_46 = GetC(GetC(RD_8, "H14", ref _ic[356]), "FRM", ref _ic[357]);
{ V _t1590 = H_12;
if (_t1590.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1590));
{ V _t1591 = Get(_t1590, "at");
at_47 = _t1591; }
{ V _t1592 = Get(_t1590, "P2");
P2_48 = _t1592; } }
cE_49 = Fn((V _arrowThis1602, int _argc1593, V G_1599, V u_1600, V t_1601, V _a1598, V[] _rest1594) => {
V y_1603 = default;
y_1603 = InvokeC(G_1599, "y", ref _ic[358], t_1601);
return NewObj(4).Put("x", InvokeC(G_1599, "x", ref _ic[359], u_1600, y_1603)).Put("y", y_1603).Put("z", InvokeC(G_1599, "z", ref _ic[360], y_1603)).Put("q", ((V)((0.28 + (0.22 * (1D - (ToNum(y_1603) / ToNum(GetC(G_1599, "H", ref _ic[361]))))))))).V;
return default;
}, 3, "", true);
cHi_50 = Fn((V _arrowThis1613, int _argc1604, V G_1610, V y_1611, V m_1612, V _a1609, V[] _rest1605) => {
return ((V)((ToNum(GetC(G_1610, "VY", ref _ic[362])) - ((ToNum(GetC(G_1610, "VY", ref _ic[363])) - ToNum(y_1611)) * ToNum(m_1612)))));
}, 3, "", true);
cD_51 = Fn((V _arrowThis1624, int _argc1614, V x_1620, V y_1621, V rx_1622, V ry_1623, V[] _rest1615) => {
return ((V)(string.Concat("M", ToStr(Call(n4_17, V.Undef, ((V)((ToNum(x_1620) - ToNum(rx_1622)))))), " ", ToStr(Call(n4_17, V.Undef, y_1621)), "a", ToStr(Call(n4_17, V.Undef, rx_1622)), " ", ToStr(Call(n4_17, V.Undef, ry_1623)), " 0 1 0 ", ToStr(Call(n4_17, V.Undef, ((V)((2D * ToNum(rx_1622)))))), " 0a", ToStr(Call(n4_17, V.Undef, rx_1622)), " ", ToStr(Call(n4_17, V.Undef, ry_1623)), " 0 1 0 ", ToStr(Call(n4_17, V.Undef, ((V)(((-2D) * ToNum(rx_1622)))))), " 0")));
}, 4, "", true);
cEl_52 = Fn((V _arrowThis1636, int _argc1625, V P_1631, V rx_1632, V ry_1633, V ex_1634, V[] _rest1626) => {
V dy_1635 = default;
dy_1635 = (_argc1625 > 4 ? _rest1626[0] : V.Undef);
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetC(P_1631, "x", ref _ic[364]))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, Add(GetC(P_1631, "y", ref _ic[365]), (dy_1635 is var _t1637 && Truthy(_t1637) ? _t1637 : ((V)(0D)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, rx_1632)), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ry_1633)), "\" ", ToStr(ex_1634), "/>")));
}, 5, "", true);
cShade_53 = Fn((V _arrowThis1647, int _argc1638, V G_1644, V a_1645, V b_1646, V _a1643, V[] _rest1639) => {
return ((V)(string.Concat("<defs><linearGradient id=\"k27s\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"", ToStr(a_1645), "\"/><stop offset=\"0.7\" stop-color=\"#000000\" stop-opacity=\"0\"/><stop offset=\"0.92\" stop-color=\"#ffffff\" stop-opacity=\"", ToStr((b_1646 is var _t1648 && Truthy(_t1648) ? _t1648 : ((V)(0.05)))), "\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient></defs><path d=\"", ToStr(GetC(G_1644, "tr", ref _ic[366])), "\" fill=\"url(#k27s)\"/>")));
}, 3, "", true);
cDoc_54 = Fn((V _arrowThis1657, int _argc1649, V G_1655, V body_1656, V _a1653, V _a1654, V[] _rest1650) => {
return ((V)(string.Concat("<defs><clipPath id=\"k27c\"><path d=\"", ToStr(GetC(G_1655, "tr", ref _ic[367])), "\"/></clipPath>", ToStr(InvokeC(G_1655, "b", ref _ic[368], ((V)(1D)))), ToStr(InvokeC(G_1655, "b", ref _ic[369], ((V)(3D)))), ToStr(InvokeC(G_1655, "b", ref _ic[370], ((V)(6D)))), "</defs><g clip-path=\"url(#k27c)\">", ToStr(body_1656), "</g>")));
}, 2, "", true);
cBlots_55 = Fn((V _arrowThis1670, int _argc1658, V G_1664, V sd_1665, V n_1666, V cols_1667, V[] _rest1659) => {
V R_1671 = default;
V op_1668 = default;
V w_1669 = default;
op_1668 = (_argc1658 > 4 ? _rest1659[0] : V.Undef);
w_1669 = (_argc1658 > 5 ? _rest1659[1] : V.Undef);
R_1671 = Call(rng_13, V.Undef, sd_1665);
return ((V)(JsStrBuf.Begin().S(string.Concat("<g filter=\"url(#cb6)\" opacity=\"", ToStr(op_1668), "\">")).V(InvokeC(Call(rep_18, V.Undef, n_1666, Fn((V _arrowThis1679, int _argc1672, V i_1678, V _a1675, V _a1676, V _a1677, V[] _rest1673) => {
double t_1680 = 0;
V y_1681 = default;
V z_1682 = default;
t_1680 = (0.05 + (ToNum(Call(R_1671, V.Undef)) * 0.92));
y_1681 = InvokeC(G_1664, "y", ref _ic[371], ((V)(t_1680)));
z_1682 = InvokeC(G_1664, "z", ref _ic[372], y_1681);
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, InvokeC(G_1664, "x", ref _ic[373], ((V)(((ToNum(Call(R_1671, V.Undef)) * 1.1) - 0.05))), y_1681))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y_1681)), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Add(w_1669, ((V)((ToNum(Call(R_1671, V.Undef)) * ToNum(w_1669)))))) * ToNum(z_1682)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)(((4D + (ToNum(Call(R_1671, V.Undef)) * 5D)) * ToNum(z_1682)))))), "\" fill=\"", ToStr(GetIdx(cols_1667, (ToNum(i_1678) % ToNum(GetC(cols_1667, "length", ref _ic[374]))))), "\"/>")));
return default;
}, 1, "", true)), "join", ref _ic[375], ((V)("")))).S("</g>").End()));
return default;
}, 6, "", true);
cStain_56 = Fn((V _arrowThis1694, int _argc1683, V G_1689, V u_1690, V t_1691, V rw_1692, V[] _rest1684) => {
V P_1695 = default;
V Rr_1696 = default;
V pts_1697 = default;
V d_1698 = default;
V d2_1699 = default;
V sd_1693 = default;
sd_1693 = (_argc1683 > 4 ? _rest1684[0] : V.Undef);
P_1695 = Call(cE_49, V.Undef, G_1689, u_1690, t_1691);
Rr_1696 = Call(rng_13, V.Undef, sd_1693);
pts_1697 = Call(rep_18, V.Undef, ((V)(22D)), FnTup((V _arrowThis1707, int _argc1700, V i_1706, V _a1703, V _a1704, V _a1705, V[] _rest1701) => {
double a_1708 = 0;
double k_1709 = 0;
a_1708 = (((ToNum(i_1706) / 22D) * 2D) * PI_11);
k_1709 = ((ToNum(rw_1692) * ToNum(GetC(P_1695, "z", ref _ic[376]))) * (0.78 + (ToNum(Call(Rr_1696, V.Undef)) * 0.4)));
return new Tup(Add(GetC(P_1695, "x", ref _ic[377]), ((V)((FdLibm.Cos(a_1708) * k_1709)))), Add(GetC(P_1695, "y", ref _ic[378]), ((V)(((FdLibm.Sin(a_1708) * k_1709) * ToNum(GetC(P_1695, "q", ref _ic[379])))))));
return default;
}, 1, "", true));
d_1698 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_1697, "map", ref _ic[380], P2_48), "join", ref _ic[381], ((V)("L")))).S("Z").End()));
d2_1699 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(pts_1697, "map", ref _ic[386], FnTup((V _arrowThis1721, int _argc1710, V _a1712, V _a1713, V _a1714, V _a1715, V[] _rest1711) => {
V x_1718 = default;
V y_1720 = default;
{ V _t1716 = ListOf(_a1712);
{ V _t1717 = GetIdx(_t1716, 0D);
x_1718 = _t1717; }
{ V _t1719 = GetIdx(_t1716, 1D);
y_1720 = _t1719; }
}
return new Tup(Add(GetC(P_1695, "x", ref _ic[382]), ((V)(((ToNum(x_1718) - ToNum(GetC(P_1695, "x", ref _ic[383]))) * 0.6)))), Add(GetC(P_1695, "y", ref _ic[384]), ((V)(((ToNum(y_1720) - ToNum(GetC(P_1695, "y", ref _ic[385]))) * 0.6)))));
}, 1, "", true)), "map", ref _ic[387], P2_48), "join", ref _ic[388], ((V)("L")))).S("Z").End()));
return ((V)(string.Concat("<path d=\"", ToStr(d_1698), "\" fill=\"#cdb078\" opacity=\"0.38\"/><path d=\"", ToStr(d_1698), "\" fill=\"none\" stroke=\"#9c7642\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.1 * ToNum(GetC(P_1695, "z", ref _ic[389]))))))), "\" opacity=\"0.55\"/><path d=\"", ToStr(d2_1699), "\" fill=\"#c4a264\" opacity=\"0.2\"/><path d=\"", ToStr(d2_1699), "\" fill=\"none\" stroke=\"#a8844e\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.7 * ToNum(GetC(P_1695, "z", ref _ic[390]))))))), "\" opacity=\"0.42\"/>")));
return default;
}, 5, "", true);
cWeb_57 = Fn((V _arrowThis1734, int _argc1722, V G_1728, V u_1729, V t_1730, V r_1731, V[] _rest1723) => {
V P_1735 = default;
double z_1736 = 0;
V A_1737 = default;
double sx_1738 = 0;
V d_1739 = default;
V fl_1732 = default;
V col_1733 = default;
fl_1732 = (_argc1722 > 4 ? _rest1723[0] : V.Undef);
col_1733 = (_argc1722 > 5 ? _rest1723[1] : V.Undef);
P_1735 = Call(cE_49, V.Undef, G_1728, u_1729, t_1730);
z_1736 = (ToNum(GetC(P_1735, "z", ref _ic[391])) * ToNum(r_1731));
A_1737 = Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis1747, int _argc1740, V k_1746, V _a1743, V _a1744, V _a1745, V[] _rest1741) => {
return ((V)((((ToNum(k_1746) / 5D) * PI_11) / 2D)));
}, 1, "", true));
sx_1738 = (Truthy(fl_1732) ? (-1D) : 1D);
d_1739 = InvokeC(InvokeC(A_1737, "map", ref _ic[394], Fn((V _arrowThis1755, int _argc1748, V a_1754, V _a1751, V _a1752, V _a1753, V[] _rest1749) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_16, V.Undef, GetC(P_1735, "x", ref _ic[392]))).S(" ").V(Call(f1_16, V.Undef, GetC(P_1735, "y", ref _ic[393]))).S("l").V(Call(f1_16, V.Undef, ((V)((((sx_1738 * FdLibm.Cos(ToNum(a_1754))) * 9D) * z_1736))))).S(" ").V(Call(f1_16, V.Undef, ((V)((((-FdLibm.Sin(ToNum(a_1754))) * 5D) * z_1736))))).End()));
}, 1, "", true)), "join", ref _ic[395], ((V)("")));
InvokeC(Arr(((V)(0.35)), ((V)(0.65)), ((V)(0.95))), "forEach", ref _ic[400], Fn((V _arrowThis1763, int _argc1756, V k_1762, V _a1759, V _a1760, V _a1761, V[] _rest1757) => {
d_1739 = ((V)(JsStrBuf.Begin().V(d_1739).S("M").V(InvokeC(InvokeC(A_1737, "map", ref _ic[398], Fn((V _arrowThis1771, int _argc1764, V a_1770, V _a1767, V _a1768, V _a1769, V[] _rest1765) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, Add(GetC(P_1735, "x", ref _ic[396]), ((V)(((((sx_1738 * FdLibm.Cos(ToNum(a_1770))) * 9D) * z_1736) * ToNum(k_1762))))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetC(P_1735, "y", ref _ic[397])) - (((FdLibm.Sin(ToNum(a_1770)) * 5D) * z_1736) * ToNum(k_1762))))))).End()));
}, 1, "", true)), "join", ref _ic[399], ((V)("L")))).End()));
return default;
}, 1, "", true));
return ((V)(string.Concat("<path d=\"", ToStr(d_1739), "\" stroke=\"", ToStr(col_1733), "\" stroke-opacity=\"0.75\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(GetC(G_1728, "s", ref _ic[401]))))))), "\" fill=\"none\"/>")));
return default;
}, 6, "", true);
CEIL27_63 = NewObj(5).Put("acou", cAcou_58).Put("bead", cBead_59).Put("pots", cPots_60).Put("tray", cTray_61).Put("onyx", cOnyx_62).V;
CMEMO_64 = NewObj(0).V;
WALL27_65 = NewObj(5).Put("acou", ((V)("#ddd0b0"))).Put("bead", ((V)("#e9dec4"))).Put("pots", ((V)("#a8b79b"))).Put("tray", ((V)("#d6c3a3"))).Put("onyx", ((V)("#ebe5da"))).V;
CB27_66 = NewObj(5).Put("acou", Arr(((V)("#e6dfca")), ((V)("#e4dcc6")))).Put("bead", Arr(((V)("#f2e9d2")), ((V)("#f4ecd8")))).Put("pots", Arr(((V)("#f4f3ef")), ((V)("#4a4946")))).Put("tray", Arr(((V)("#eee2cc")), ((V)("#f6eee0")))).Put("onyx", Arr(((V)("#f2d7a6")), ((V)("#c99a44")))).V;
BRASS_67 = ((V)("<stop offset=\"0\" stop-color=\"#8a5f1e\"/><stop offset=\"0.35\" stop-color=\"#f2cf7a\"/><stop offset=\"0.5\" stop-color=\"#fff0b8\"/><stop offset=\"0.7\" stop-color=\"#d9a84a\"/><stop offset=\"1\" stop-color=\"#8a5f1e\"/>"));
HOOD27_68 = NewObj(5).Put("acou", ((V)("<path d=\"M16 26H64V31H16Z\" fill=\"#8a6a2a\" opacity=\"0.14\"/>"))).Put("bead", ((V)(string.Concat("<rect x=\"27\" y=\"26\" width=\"26\" height=\"9\" fill=\"#f7f3ea\" stroke=\"#c4b99f\" stroke-width=\"0.3\"/><path d=\"M40 26V35M28.2 27.2H38.8V33.8H28.2ZM41.2 27.2H51.8V33.8H41.2Z\" stroke=\"#d2c8b0\" stroke-width=\"0.25\" fill=\"none\"/><circle cx=\"38.2\" cy=\"33\" r=\"0.35\" fill=\"#b08a4a\"/><circle cx=\"41.8\" cy=\"33\" r=\"0.35\" fill=\"#b08a4a\"/>", "<rect x=\"28\" y=\"35\" width=\"24\" height=\"2.6\" fill=\"#e6e6e2\" stroke=\"#9a9a96\" stroke-width=\"0.25\"/><rect x=\"28\" y=\"37\" width=\"24\" height=\"0.7\" fill=\"#55585a\"/><circle cx=\"49.5\" cy=\"36\" r=\"0.35\" fill=\"#7a7e80\"/><circle cx=\"48.3\" cy=\"36\" r=\"0.35\" fill=\"#7a7e80\"/><ellipse cx=\"40\" cy=\"39.4\" rx=\"9\" ry=\"1.4\" fill=\"#fff4d2\" opacity=\"0.6\"/>")))).Put("pots", ((V)(string.Concat("<defs><linearGradient id=\"k27m\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#868c91\"/><stop offset=\"0.35\" stop-color=\"#e9edf0\"/><stop offset=\"0.6\" stop-color=\"#b9bfc4\"/><stop offset=\"1\" stop-color=\"#787e83\"/></linearGradient></defs><rect x=\"36.4\" y=\"26\" width=\"7.2\" height=\"11.5\" fill=\"url(#k27m)\" stroke=\"#6c7276\" stroke-width=\"0.25\"/>", "<path d=\"M29.5 41.5L36.4 37.5H43.6L50.5 41.5Z\" fill=\"url(#k27m)\" stroke=\"#6c7276\" stroke-width=\"0.25\"/><rect x=\"29.5\" y=\"41.5\" width=\"21\" height=\"1.1\" fill=\"#5e6468\"/><path d=\"M38 27V37M42 27V37\" stroke=\"#ffffff\" stroke-width=\"0.15\" opacity=\"0.6\"/><ellipse cx=\"40\" cy=\"44\" rx=\"9.5\" ry=\"1.4\" fill=\"#fff4d2\" opacity=\"0.55\"/>")))).Put("tray", ((V)(JsStrBuf.Begin().S("<defs><linearGradient id=\"k27p\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#d6c6aa\"/><stop offset=\"0.4\" stop-color=\"#f6eddd\"/><stop offset=\"1\" stop-color=\"#c9b594\"/></linearGradient><linearGradient id=\"k27q\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\">").V(BRASS_67).S("</linearGradient></defs>").S("<path d=\"M34 26H46C46 32 49.5 36.5 53 40H27C30.5 36.5 34 32 34 26Z\" fill=\"url(#k27p)\" stroke=\"#b8a482\" stroke-width=\"0.25\"/><path d=\"M37 26C37 32 34.5 36.5 31.5 40M43 26C43 32 45.5 36.5 48.5 40\" stroke=\"#c99a44\" stroke-width=\"0.9\" fill=\"none\"/><path d=\"M36.8 26C36.8 32 34.3 36.5 31.3 40M42.8 26C42.8 32 45.3 36.5 48.3 40\" stroke=\"#fff0b8\" stroke-width=\"0.2\" fill=\"none\"/>").S("<rect x=\"26.4\" y=\"40\" width=\"27.2\" height=\"2.4\" rx=\"0.4\" fill=\"url(#k27q)\" stroke=\"#7a5418\" stroke-width=\"0.2\"/><path d=\"M27 40.5H53\" stroke=\"#fff3c8\" stroke-width=\"0.2\"/><ellipse cx=\"40\" cy=\"44.6\" rx=\"11\" ry=\"1.5\" fill=\"#fff0c8\" opacity=\"0.6\"/>").End()))).Put("onyx", ((V)("<defs><linearGradient id=\"k27x\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffd99a\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#ffd99a\" stop-opacity=\"0\"/></linearGradient></defs><rect x=\"16\" y=\"26\" width=\"48\" height=\"10\" fill=\"url(#k27x)\"/>"))).V;
cardOf27_69 = Fn((V _arrowThis1779, int _argc1772, V k_1778, V _a1775, V _a1776, V _a1777, V[] _rest1773) => {
V G_1780 = default;
V w_1781 = default;
G_1780 = Call(mkV_45, V.Undef, GetC(CFRM_46, "card", ref _ic[402]));
w_1781 = GetK(WALL27_65, k_1778);
return ((V)(JsStrBuf.Begin().S(string.Concat("<path d=\"M16 26H64V56H16Z\" fill=\"", ToStr(w_1781), "\"/><path d=\"M0 0L16 26V56H0Z\" fill=\"", ToStr(Call(shade_10, V.Undef, w_1781, ((V)(0.88)))), "\"/><path d=\"M80 0L64 26V56H80Z\" fill=\"", ToStr(Call(shade_10, V.Undef, w_1781, ((V)(0.8)))), "\"/><path d=\"M16 26V56M64 26V56\" stroke=\"#000000\" stroke-opacity=\"0.2\" stroke-width=\"0.6\"/>")).V(Call(cDoc_54, V.Undef, G_1780, InvokeK(CEIL27_63, k_1778, G_1780))).S(string.Concat("<path d=\"", ToStr(GetC(G_1780, "tr", ref _ic[403])), "\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.25\" stroke-width=\"0.5\"/>")).V(GetK(HOOD27_68, k_1778)).End()));
return default;
}, 1, "", true);
N_70 = GetC(RD_8, "N", ref _ic[404]);
{ V _t1782 = H_12;
if (_t1782.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1782));
{ V _t1783 = Get(_t1782, "cam");
cam_71 = _t1783; } }
{ V _t1784 = GetC(RD_8, "H11", ref _ic[405]);
if (_t1784.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1784));
{ V _t1785 = Get(_t1784, "DEF11");
DEF11_72 = _t1785; }
{ V _t1786 = Get(_t1784, "zsort");
zsort_73 = _t1786; } }
lbox_74 = Fn((V _arrowThis1795, int _argc1787, V C_1793, V o_1794, V _a1791, V _a1792, V[] _rest1788) => {
return InvokeC(H_12, "box3", ref _ic[409], C_1793, Object_assign(NewObj(0).V, o_1794, NewObj(7).Put("mat", V.Null).Put("tpat", V.Null).Put("gl", ((V)((Truthy(GetC(o_1794, "gl", ref _ic[407])) ? Min(ToNum(GetC(o_1794, "gl", ref _ic[406])), 0.2) : 0D)))).Put("olw", ((V)(1D))).Put("olo", ((V)(0.95))).Put("olc", Call(shade_10, V.Undef, GetC(o_1794, "col", ref _ic[408]), ((V)(0.32)))).Put("edge", ((V)(0.5))).V));
}, 2, "", true);
lcyl_75 = Fn((V _arrowThis1808, int _argc1796, V C_1802, V a_1803, V b_1804, V r_1805, V[] _rest1797) => {
V col_1806 = default;
V o_1807 = default;
col_1806 = (_argc1796 > 4 ? _rest1797[0] : V.Undef);
o_1807 = (_argc1796 > 5 ? _rest1797[1] : V.Undef);
return Invoke(H_12, "cyl3", C_1802, a_1803, b_1804, r_1805, col_1806, Object_assign(NewObj(1).Put("olw", ((V)(0.8))).V, (o_1807 is var _t1809 && Truthy(_t1809) ? _t1809 : NewObj(0).V), NewObj(3).Put("mat", ((o_1807 is var _t1810 && !Truthy(_t1810) ? _t1810 : GetC(o_1807, "mat", ref _ic[410])) is var _t1811 && Truthy(_t1811) ? _t1811 : ((V)("plastic")))).Put("pat", V.Null).Put("olo", ((V)(0.95))).V));
}, 6, "", true);
lsph_76 = Fn((V _arrowThis1823, int _argc1812, V C_1818, V q_1819, V r_1820, V col_1821, V[] _rest1813) => {
V c_1824 = default;
V o_1822 = default;
o_1822 = (_argc1812 > 4 ? _rest1813[0] : V.Undef);
c_1824 = InvokeC(C_1818, "P", ref _ic[411], q_1819);
return ((V)(JsStrBuf.Begin().V(Invoke(H_12, "sph", C_1818, q_1819, r_1820, col_1821, o_1822)).S(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, GetIdx(c_1824, 0D))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetIdx(c_1824, 1D))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_1820) * ToNum(GetC(C_1818, "k", ref _ic[412]))))))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_10, V.Undef, col_1821, ((V)(0.35)))), "\" stroke-width=\"0.5\"/>")).End()));
return default;
}, 5, "", true);
DEF27_77 = ((V)(JsStrBuf.Begin().V(DEF11_72).S("<filter id=\"l27b1\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.8\"/></filter><filter id=\"l27b3\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"3\"/></filter>").S("<radialGradient id=\"l27w\"><stop offset=\"0\" stop-color=\"#fff0c0\" stop-opacity=\"0.85\"/><stop offset=\"0.35\" stop-color=\"#ffd27a\" stop-opacity=\"0.35\"/><stop offset=\"1\" stop-color=\"#ffc060\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"l27c\"><stop offset=\"0\" stop-color=\"#f2fbff\" stop-opacity=\"0.85\"/><stop offset=\"0.35\" stop-color=\"#d8efff\" stop-opacity=\"0.3\"/><stop offset=\"1\" stop-color=\"#c4e4ff\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"l27a\"><stop offset=\"0\" stop-color=\"#fff6e2\" stop-opacity=\"0.9\"/><stop offset=\"0.4\" stop-color=\"#ffdca6\" stop-opacity=\"0.4\"/><stop offset=\"1\" stop-color=\"#ffc880\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"l27g\"><stop offset=\"0\" stop-color=\"#fff4d6\" stop-opacity=\"0.8\"/><stop offset=\"0.4\" stop-color=\"#ffe0a4\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#ffd08a\" stop-opacity=\"0\"/></radialGradient>").End()));
lglow_78 = Fn((V _arrowThis1837, int _argc1825, V C_1831, V q_1832, V r_1833, V op_1834, V[] _rest1826) => {
V c_1838 = default;
V A_1835 = default;
V g_1836 = default;
A_1835 = (_argc1825 > 4 ? _rest1826[0] : V.Undef);
g_1836 = (_argc1825 > 5 ? _rest1826[1] : V.Undef);
c_1838 = InvokeC(C_1831, "P", ref _ic[413], q_1832);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, GetIdx(c_1838, 0D))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetIdx(c_1838, 1D))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_1833) * ToNum(GetC(C_1831, "k", ref _ic[414]))))))), "\" fill=\"url(#", ToStr((g_1836 is var _t1839 && Truthy(_t1839) ? _t1839 : ((V)("l27w")))), ")\" opacity=\"", ToStr(op_1834), "\">", ToStr((A_1835 is var _t1840 && Truthy(_t1840) ? _t1840 : ((V)("")))), "</circle>")));
return default;
}, 6, "", true);
lring_79 = Fn((V _arrowThis1853, int _argc1841, V C_1847, V y_1848, V r_1849, V a0_1850, V[] _rest1842) => {
V a1_1851 = default;
V n_1852 = default;
a1_1851 = (_argc1841 > 4 ? _rest1842[0] : V.Undef);
n_1852 = (_argc1841 > 5 ? _rest1842[1] : V.Undef);
return Call(rep_18, V.Undef, Add(n_1852, ((V)(1D))), Fn((V _arrowThis1861, int _argc1854, V i_1860, V _a1857, V _a1858, V _a1859, V[] _rest1855) => {
V a_1862 = default;
a_1862 = Add(a0_1850, ((V)((((ToNum(a1_1851) - ToNum(a0_1850)) * ToNum(i_1860)) / ToNum(n_1852)))));
return InvokeC(C_1847, "p", ref _ic[415], ((V)((ToNum(r_1849) * FdLibm.Sin(ToNum(a_1862))))), y_1848, ((V)((ToNum(r_1849) * FdLibm.Cos(ToNum(a_1862))))));
return default;
}, 1, "", true));
}, 6, "", true);
lswing_80 = Fn((V _arrowThis1874, int _argc1863, V C_1869, V q_1870, V deg_1871, V T_1872, V[] _rest1864) => {
V c_1875 = default;
V b_1873 = default;
b_1873 = (_argc1863 > 4 ? _rest1864[0] : V.Undef);
c_1875 = Call(P2_48, V.Undef, InvokeC(C_1869, "P", ref _ic[416], q_1870));
return ((V)(string.Concat("<animateTransform attributeName=\"transform\" type=\"rotate\" values=\"", NumStr((-ToNum(deg_1871))), " ", ToStr(c_1875), ";", ToStr(deg_1871), " ", ToStr(c_1875), ";", NumStr((-ToNum(deg_1871))), " ", ToStr(c_1875), "\" dur=\"", ToStr(Call(n4_17, V.Undef, T_1872)), "s\" begin=\"", ToStr(Call(n4_17, V.Undef, (b_1873 is var _t1876 && Truthy(_t1876) ? _t1876 : ((V)(0D))))), "s\" repeatCount=\"indefinite\"", ToStr(Call(SPL_15, V.Undef, ((V)(2D)))), "/>")));
return default;
}, 5, "", true);
lrot_81 = Fn((V _arrowThis1887, int _argc1877, V p_1883, V deg_1884, V T_1885, V b_1886, V[] _rest1878) => {
V c_1888 = default;
c_1888 = Call(P2_48, V.Undef, p_1883);
return Call(at_47, V.Undef, ((V)("rotate")), ((V)(string.Concat(NumStr((-ToNum(deg_1884))), " ", ToStr(c_1888), ";", ToStr(deg_1884), " ", ToStr(c_1888), ";", NumStr((-ToNum(deg_1884))), " ", ToStr(c_1888)))), Call(n4_17, V.Undef, T_1885), Call(n4_17, V.Undef, (b_1886 is var _t1889 && Truthy(_t1889) ? _t1889 : ((V)(0D)))), Call(SPL_15, V.Undef, ((V)(2D))));
return default;
}, 4, "", true);
FLK27_82 = Fn((V _arrowThis1898, int _argc1890, V T_1896, V b_1897, V _a1894, V _a1895, V[] _rest1891) => {
return Call(an_14, V.Undef, ((V)("opacity")), ((V)("1;1;0.3;1;0.55;1;1")), T_1896, b_1897, ((V)(" keyTimes=\"0;0.6;0.62;0.64;0.66;0.69;1\"")));
}, 2, "", true);
tube27_83 = Fn((V _arrowThis1910, int _argc1899, V C_1905, V P_1906, V w_1907, V col_1908, V[] _rest1900) => {
V d_1911 = default;
V k_1912 = default;
V hi_1909 = default;
hi_1909 = (_argc1899 > 4 ? _rest1900[0] : V.Undef);
d_1911 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(P_1906, "map", ref _ic[417], P2_48), "join", ref _ic[418], ((V)("L")))).End()));
k_1912 = GetC(C_1905, "k", ref _ic[419]);
return ((V)(string.Concat("<path d=\"", ToStr(d_1911), "\" stroke=\"", ToStr(Call(shade_10, V.Undef, col_1908, ((V)(0.45)))), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(w_1907) * 1.35) * ToNum(k_1912)))))), "\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"", ToStr(d_1911), "\" stroke=\"", ToStr(col_1908), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(w_1907) * ToNum(k_1912)))))), "\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/><path d=\"", ToStr(d_1911), "\" stroke=\"", ToStr((hi_1909 is var _t1913 && Truthy(_t1913) ? _t1913 : ((V)("#fff0b8")))), "\" stroke-opacity=\"0.6\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(w_1907) * 0.3) * ToNum(k_1912)))))), "\" fill=\"none\" stroke-linecap=\"round\" transform=\"translate(0 ", ToStr(Call(f1_16, V.Undef, ((V)((((-ToNum(w_1907)) * 0.28) * ToNum(k_1912)))))), ")\"/>")));
return default;
}, 5, "", true);
front_84 = Fn((V _arrowThis1923, int _argc1914, V C_1920, V x_1921, V z_1922, V _a1919, V[] _rest1915) => {
return ((((ToNum(x_1921) * ToNum(GetIdx(GetC(C_1920, "v", ref _ic[420]), 0D))) + (ToNum(z_1922) * ToNum(GetIdx(GetC(C_1920, "v", ref _ic[421]), 2D)))) > 0D) ? V.True : V.False);
}, 3, "", true);
Set(N_70, "fluor27", Fn((V _arrowThis1931, int _argc1924, V S_1930, V _a1927, V _a1928, V _a1929, V[] _rest1925) => {
double T_1932 = 0;
double Y_1933 = 0;
double L_1934 = 0;
V D_1935 = default;
T_1932 = 40D;
Y_1933 = 22D;
L_1934 = 28D;
D_1935 = NewObj(5).Put("w", ((V)(64D))).Put("d", ((V)(14D))).Put("zs", ((V)(1.5))).Put("mount", ((V)("ceil"))).Put("build", Fn((V _arrowThis1942, int _argc1936, V _a1938, V _a1939, V _a1940, V _a1941, V[] _rest1937) => {
return Arr();
}, 0, "build", true)).V;
Set(D_1935, "fx", Fn((V _arrowThis1950, int _argc1943, V ctx_1949, V _a1946, V _a1947, V _a1948, V[] _rest1944) => {
V C_1951 = default;
V k_1952 = default;
V s_1953 = default;
C_1951 = Call(cam_71, V.Undef, ctx_1949);
k_1952 = GetC(C_1951, "k", ref _ic[422]);
s_1953 = Call(lglow_78, V.Undef, C_1951, Arr(((V)(0D)), ((V)((Y_1933 - 6D))), ((V)(0D))), ((V)(48D)), ((V)(0.5)), Call(FLK27_82, V.Undef, ((V)(7.3)), ((V)(0D))), ((V)("l27c")));
InvokeC(Arr(((V)((-22D))), ((V)(22D))), "forEach", ref _ic[425], Fn((V _arrowThis1961, int _argc1954, V x_1960, V _a1957, V _a1958, V _a1959, V[] _rest1955) => {
V a_1962 = default;
V b_1963 = default;
V d_1964 = default;
V da_1965 = default;
a_1962 = InvokeC(C_1951, "p", ref _ic[423], x_1960, ((V)((T_1932 - 0.6))), ((V)(0D)));
b_1963 = InvokeC(C_1951, "p", ref _ic[424], x_1960, ((V)((Y_1933 + 3D))), ((V)(0D)));
d_1964 = ((V)(string.Concat("M", ToStr(Call(P2_48, V.Undef, a_1962)), "L", ToStr(Call(P2_48, V.Undef, b_1963)))));
da_1965 = ((V)(string.Concat(ToStr(Call(f1_16, V.Undef, ((V)((1.2 * ToNum(k_1952)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(k_1952)))))))));
s_1953 = ((V)(JsStrBuf.Begin().V(s_1953).V(Call(lsph_76, V.Undef, C_1951, Arr(x_1960, ((V)((T_1932 - 0.6))), ((V)(0D))), ((V)(0.7)), ((V)("#8a867e")))).S(string.Concat("<path d=\"", ToStr(d_1964), "\" stroke=\"#4e4a44\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D * ToNum(k_1952)))))), "\" stroke-dasharray=\"", ToStr(da_1965), "\"/><path d=\"", ToStr(d_1964), "\" stroke=\"#c4beb2\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(k_1952)))))), "\" stroke-dasharray=\"", ToStr(da_1965), "\"/>")).End()));
return default;
}, 1, "", true));
{
V a_1966 = default;
V m_1967 = default;
V b_1968 = default;
a_1966 = InvokeC(C_1951, "p", ref _ic[426], ((V)((L_1934 - 2D))), ((V)((Y_1933 + 3D))), ((V)((-1.5))));
m_1967 = InvokeC(C_1951, "p", ref _ic[427], ((V)((L_1934 + 7D))), ((V)((Y_1933 + 2D))), ((V)((-2D))));
b_1968 = InvokeC(C_1951, "p", ref _ic[428], ((V)((L_1934 + 3D))), ((V)(T_1932)), ((V)((-2D))));
s_1953 = ((V)(JsStrBuf.Begin().V(s_1953).S(string.Concat("<path d=\"M", ToStr(Call(P2_48, V.Undef, a_1966)), "Q", ToStr(Call(P2_48, V.Undef, m_1967)), " ", ToStr(Call(P2_48, V.Undef, b_1968)), "\" stroke=\"#8a867c\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.75 * ToNum(k_1952)))))), "\" fill=\"none\"/><path d=\"M", ToStr(Call(P2_48, V.Undef, a_1966)), "Q", ToStr(Call(P2_48, V.Undef, m_1967)), " ", ToStr(Call(P2_48, V.Undef, b_1968)), "\" stroke=\"#d8d3c6\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(k_1952)))))), "\" fill=\"none\"/>")).End()));
}
s_1953 = Add(s_1953, Call(lbox_74, V.Undef, C_1951, NewObj(6).Put("c", Arr(((V)(0D)), ((V)(Y_1933)), ((V)(0D)))).Put("w", ((V)((2D * L_1934)))).Put("h", ((V)(3D))).Put("d", ((V)(5.4))).Put("col", ((V)("#e2dfd4"))).Put("r", ((V)(0.6))).V));
s_1953 = Add(s_1953, InvokeC(Call(rep_18, V.Undef, ((V)(14D)), Fn((V _arrowThis1976, int _argc1969, V i_1975, V _a1972, V _a1973, V _a1974, V[] _rest1970) => {
V p_1977 = default;
p_1977 = InvokeC(C_1951, "p", ref _ic[429], ((V)(((((-L_1934) + 3D) + (ToNum(i_1975) * 4D)) + (ToNum(i_1975) % 3D)))), ((V)((Y_1933 + 3D))), ((V)(((NumTruthy((ToNum(i_1975) % 2D)) ? 1D : (-1D)) * 1.2))));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetIdx(p_1977, 0D))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetIdx(p_1977, 1D))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.4 * ToNum(k_1952)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(k_1952)))))), "\" fill=\"#8a7a5a\" opacity=\"0.3\"/>")));
return default;
}, 1, "", true)), "join", ref _ic[430], ((V)(""))));
InvokeC(Arr(((V)(((-L_1934) + 0.8))), ((V)((L_1934 - 0.8)))), "forEach", ref _ic[431], Fn((V _arrowThis1985, int _argc1978, V x_1984, V _a1981, V _a1982, V _a1983, V[] _rest1979) => {
return (s_1953 = Add(s_1953, Call(lbox_74, V.Undef, C_1951, NewObj(5).Put("c", Arr(x_1984, ((V)((Y_1933 - 2.4))), ((V)(0D)))).Put("w", ((V)(1.6))).Put("h", ((V)(2.4))).Put("d", ((V)(4.8))).Put("col", ((V)("#d6d2c4"))).V)));
}, 1, "", true));
InvokeC(Arr(((V)((-1.25))), ((V)(1.25))), "forEach", ref _ic[434], Fn((V _arrowThis1994, int _argc1986, V z_1992, V i_1993, V _a1990, V _a1991, V[] _rest1987) => {
V a_1995 = default;
V b_1996 = default;
V e_1997 = default;
V ln_1998 = default;
a_1995 = Arr(((V)(((-L_1934) + 1.6))), ((V)((Y_1933 - 1.5))), z_1992);
b_1996 = Arr(((V)((L_1934 - 1.6))), ((V)((Y_1933 - 1.5))), z_1992);
e_1997 = Arr(((V)((L_1934 - 4.6))), ((V)((Y_1933 - 1.5))), z_1992);
s_1953 = Add(s_1953, Add(Add(Call(lcyl_75, V.Undef, C_1951, a_1995, b_1996, ((V)(1.05)), ((V)("#eef4f6")), NewObj(1).Put("olw", ((V)(0.3))).V), Call(lcyl_75, V.Undef, C_1951, a_1995, Arr(Add(GetIdx(a_1995, 0D), ((V)(1.6))), GetIdx(a_1995, 1D), z_1992), ((V)(1.1)), ((V)("#9aa0a2")), NewObj(1).Put("olw", ((V)(0.3))).V)), Call(lcyl_75, V.Undef, C_1951, Arr(((V)((ToNum(GetIdx(b_1996, 0D)) - 1.6))), GetIdx(b_1996, 1D), z_1992), b_1996, ((V)(1.1)), ((V)("#9aa0a2")), NewObj(1).Put("olw", ((V)(0.3))).V)));
if (Truthy(i_1993)) {
s_1953 = Add(s_1953, Add(Call(lcyl_75, V.Undef, C_1951, e_1997, Arr(((V)((ToNum(GetIdx(b_1996, 0D)) - 1.6))), GetIdx(b_1996, 1D), z_1992), ((V)(1.07)), ((V)("#5c544a")), NewObj(2).Put("ol", ((V)(0D))).Put("op", ((V)(0.7))).V), Call(lcyl_75, V.Undef, C_1951, Arr(Add(GetIdx(a_1995, 0D), ((V)(1.6))), GetIdx(a_1995, 1D), z_1992), Arr(Add(GetIdx(a_1995, 0D), ((V)(3D))), GetIdx(a_1995, 1D), z_1992), ((V)(1.07)), ((V)("#8a8274")), NewObj(2).Put("ol", ((V)(0D))).Put("op", ((V)(0.5))).V)));
}
ln_1998 = ((V)(string.Concat("M", ToStr(Call(P2_48, V.Undef, InvokeC(C_1951, "P", ref _ic[432], Arr(Add(GetIdx(a_1995, 0D), ((V)(2.4))), GetIdx(a_1995, 1D), z_1992)))), "L", ToStr(Call(P2_48, V.Undef, InvokeC(C_1951, "P", ref _ic[433], Arr(((V)((ToNum((Truthy(i_1993) ? GetIdx(e_1997, 0D) : GetIdx(b_1996, 0D))) - 0.8))), GetIdx(b_1996, 1D), z_1992)))))));
s_1953 = ((V)(JsStrBuf.Begin().V(s_1953).S(string.Concat("<g>", ToStr((Truthy(i_1993) ? Call(FLK27_82, V.Undef, ((V)(4.1)), ((V)((-1D)))) : ((V)("")))), "<path d=\"", ToStr(ln_1998), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.5 * ToNum(k_1952)))))), "\" stroke-linecap=\"round\" opacity=\"0.85\" filter=\"url(#l27b1)\"/><path d=\"", ToStr(ln_1998), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(k_1952)))))), "\" stroke-linecap=\"round\"/></g>")).End()));
return default;
}, 2, "", true));
InvokeC(Arr(Arr(((V)((-9D))), ((V)((-1.25)))), Arr(((V)(14D)), ((V)(1.25)))), "forEach", ref _ic[436], Fn((V _arrowThis2010, int _argc1999, V _a2001, V _a2002, V _a2003, V _a2004, V[] _rest2000) => {
V p_2011 = default;
V x_2007 = default;
V z_2009 = default;
{ V _t2005 = ListOf(_a2001);
{ V _t2006 = GetIdx(_t2005, 0D);
x_2007 = _t2006; }
{ V _t2008 = GetIdx(_t2005, 1D);
z_2009 = _t2008; }
}
p_2011 = InvokeC(C_1951, "p", ref _ic[435], x_2007, ((V)((Y_1933 - 2.2))), z_2009);
s_1953 = ((V)(JsStrBuf.Begin().V(s_1953).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetIdx(p_2011, 0D))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetIdx(p_2011, 1D))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(k_1952)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_1952)))))), "\" fill=\"#3a3026\" opacity=\"0.7\"/>")).End()));
return default;
}, 1, "", true));
{
V q_2012 = default;
V p_2013 = default;
V b_2014 = default;
q_2012 = Arr(((V)(5D)), ((V)((Y_1933 - 0.2))), ((V)(2.7)));
p_2013 = InvokeC(C_1951, "P", ref _ic[437], q_2012);
b_2014 = InvokeC(C_1951, "p", ref _ic[438], ((V)(5D)), ((V)((Y_1933 - 9D))), ((V)(2.7)));
s_1953 = ((V)(JsStrBuf.Begin().V(s_1953).S(string.Concat("<g>", ToStr(Call(lrot_81, V.Undef, p_2013, ((V)(6D)), ((V)(2.8)), ((V)((-0.4))))), "<path d=\"M", ToStr(Call(P2_48, V.Undef, p_2013)), "L", ToStr(Call(P2_48, V.Undef, b_2014)), "\" stroke=\"#8e8a80\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(k_1952)))))), "\" stroke-dasharray=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_1952)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(k_1952)))))), "\" stroke-linecap=\"round\"/>", ToStr(Call(lsph_76, V.Undef, C_1951, Arr(((V)(5D)), ((V)((Y_1933 - 9.6))), ((V)(2.7))), ((V)(0.6)), ((V)("#b8b2a6")))), "</g>")).End()));
}
return NewObj(3).Put("defs", DEF27_77).Put("front", s_1953).Put("bb", InvokeC(C_1951, "bb", ref _ic[439], ((V)(5D)))).V;
return default;
}, 1, "", true));
return D_1935;
return default;
}, 1, "", true));
Set(N_70, "barn27", Fn((V _arrowThis2022, int _argc2015, V S_2021, V _a2018, V _a2019, V _a2020, V[] _rest2016) => {
double T_2023 = 0;
V GR_2024 = default;
V D_2025 = default;
V prof_2026 = default;
V rr_2027 = default;
T_2023 = 56D;
GR_2024 = ((V)("#2f5f4c"));
D_2025 = NewObj(5).Put("w", ((V)(36D))).Put("d", ((V)(36D))).Put("zs", ((V)(1.6))).Put("mount", ((V)("ceil"))).Put("build", Fn((V _arrowThis2034, int _argc2028, V _a2030, V _a2031, V _a2032, V _a2033, V[] _rest2029) => {
return Arr();
}, 0, "build", true)).V;
prof_2026 = Arr(Arr(((V)((T_2023 - 20D))), ((V)(2.6))), Arr(((V)((T_2023 - 21.6))), ((V)(4.8))), Arr(((V)((T_2023 - 24D))), ((V)(9D))), Arr(((V)((T_2023 - 27.5))), ((V)(13.2))), Arr(((V)((T_2023 - 30D))), ((V)(15.6))), Arr(((V)((T_2023 - 31D))), ((V)(16.2))));
rr_2027 = Fn((V _arrowThis2042, int _argc2035, V y_2041, V _a2038, V _a2039, V _a2040, V[] _rest2036) => {
{
double i_2043 = 0;
i_2043 = 1D;
while (true) {
if (!(Lt(((V)(i_2043)), GetC(prof_2026, "length", ref _ic[440])))) break;
V ya_2045 = default;
V ra_2046 = default;
V yb_2047 = default;
V rb_2048 = default;
{ V _t2049 = GetIdx(prof_2026, (i_2043 - 1D));
{ V _t2050 = ListOf(_t2049);
{ V _t2051 = GetIdx(_t2050, 0D);
ya_2045 = _t2051; }
{ V _t2052 = GetIdx(_t2050, 1D);
ra_2046 = _t2052; }
} }
{ V _t2053 = GetIdx(prof_2026, i_2043);
{ V _t2054 = ListOf(_t2053);
{ V _t2055 = GetIdx(_t2054, 0D);
yb_2047 = _t2055; }
{ V _t2056 = GetIdx(_t2054, 1D);
rb_2048 = _t2056; }
} }
if (Ge(y_2041, yb_2047)) {
return Add(ra_2046, ((V)((((ToNum(rb_2048) - ToNum(ra_2046)) * (ToNum(ya_2045) - ToNum(y_2041))) / (ToNum(ya_2045) - ToNum(yb_2047))))));
}
i_2043++;
}
}
return ((V)(16.2));
return default;
}, 1, "", true);
Set(D_2025, "fx", Fn((V _arrowThis2064, int _argc2057, V ctx_2063, V _a2060, V _a2061, V _a2062, V[] _rest2058) => {
V C_2065 = default;
V k_2066 = default;
V R_2067 = default;
V sh_2068 = default;
V rim_2069 = default;
C_2065 = Call(cam_71, V.Undef, ctx_2063);
k_2066 = GetC(C_2065, "k", ref _ic[441]);
R_2067 = Call(rng_13, V.Undef, ((V)("barn27")));
sh_2068 = Call(lglow_78, V.Undef, C_2065, Arr(((V)(0D)), ((V)((T_2023 - 36D))), ((V)(0D))), ((V)(30D)), ((V)(0.7)), Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.6;0.85;0.6")), ((V)(5D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D)))));
{
V a_2070 = default;
V b_2071 = default;
V d_2072 = default;
a_2070 = InvokeC(C_2065, "p", ref _ic[442], ((V)(0D)), ((V)((T_2023 - 1.4))), ((V)(0D)));
b_2071 = InvokeC(C_2065, "p", ref _ic[443], ((V)(0D)), ((V)((T_2023 - 17D))), ((V)(0D)));
d_2072 = ((V)(string.Concat("M", ToStr(Call(P2_48, V.Undef, a_2070)), "L", ToStr(Call(P2_48, V.Undef, b_2071)))));
sh_2068 = ((V)(JsStrBuf.Begin().V(sh_2068).S(string.Concat("<path d=\"", ToStr(d_2072), "\" stroke=\"#3a2a1e\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D * ToNum(k_2066)))))), "\"/><path d=\"", ToStr(d_2072), "\" stroke=\"#c9b08a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.75 * ToNum(k_2066)))))), "\" stroke-dasharray=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(k_2066)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_2066)))))), "\"/>")).End()));
}
sh_2068 = Add(sh_2068, Add(Call(lcyl_75, V.Undef, C_2065, Arr(((V)(0D)), ((V)((T_2023 - 17D))), ((V)(0D))), Arr(((V)(0D)), ((V)((T_2023 - 20.4))), ((V)(0D))), ((V)(2.2)), ((V)("#9a9c98")), NewObj(2).Put("mat", ((V)("metal"))).Put("olw", ((V)(0.4))).V), Call(lcyl_75, V.Undef, C_2065, Arr(((V)(0D)), ((V)((T_2023 - 19.6))), ((V)(0D))), Arr(((V)(0D)), ((V)((T_2023 - 20.6))), ((V)(0D))), ((V)(3D)), ((V)("#8a8c88")), NewObj(2).Put("mat", ((V)("metal"))).Put("olw", ((V)(0.4))).V)));
{
double i_2073 = 0;
i_2073 = 1D;
while (true) {
if (!(Lt(((V)(i_2073)), GetC(prof_2026, "length", ref _ic[444])))) break;
sh_2068 = Add(sh_2068, Call(lcyl_75, V.Undef, C_2065, Arr(((V)(0D)), GetIdx(GetIdx(prof_2026, (i_2073 - 1D)), 0D), ((V)(0D))), Arr(((V)(0D)), GetIdx(GetIdx(prof_2026, i_2073), 0D), ((V)(0D))), GetIdx(GetIdx(prof_2026, (i_2073 - 1D)), 1D), GR_2024, NewObj(3).Put("r2", GetIdx(GetIdx(prof_2026, i_2073), 1D)).Put("ol", ((V)(0D))).Put("mat", ((V)("gloss"))).V));
i_2073++;
}
}
{
V H2_2075 = default;
H2_2075 = Arr();
InvokeC(prof_2026, "forEach", ref _ic[449], Fn((V _arrowThis2087, int _argc2076, V _a2078, V _a2079, V _a2080, V _a2081, V[] _rest2077) => {
V y_2084 = default;
V r_2086 = default;
{ V _t2082 = ListOf(_a2078);
{ V _t2083 = GetIdx(_t2082, 0D);
y_2084 = _t2083; }
{ V _t2085 = GetIdx(_t2082, 1D);
r_2086 = _t2085; }
}
InvokeC(H2_2075, "push", ref _ic[448], InvokeC(C_2065, "p", ref _ic[447], ((V)((ToNum(r_2086) * FdLibm.Sin((ToNum(GetC(C_2065, "thV", ref _ic[445])) - (PI_11 / 2D)))))), y_2084, ((V)((ToNum(r_2086) * FdLibm.Cos((ToNum(GetC(C_2065, "thV", ref _ic[446])) - (PI_11 / 2D))))))));
return default;
}, 1, "", true));
InvokeC(InvokeC(InvokeC(prof_2026, "slice", ref _ic[454]), "reverse", ref _ic[455]), "forEach", ref _ic[456], Fn((V _arrowThis2099, int _argc2088, V _a2090, V _a2091, V _a2092, V _a2093, V[] _rest2089) => {
V y_2096 = default;
V r_2098 = default;
{ V _t2094 = ListOf(_a2090);
{ V _t2095 = GetIdx(_t2094, 0D);
y_2096 = _t2095; }
{ V _t2097 = GetIdx(_t2094, 1D);
r_2098 = _t2097; }
}
return InvokeC(H2_2075, "push", ref _ic[453], InvokeC(C_2065, "p", ref _ic[452], ((V)((ToNum(r_2098) * FdLibm.Sin(ToNum(Add(GetC(C_2065, "thV", ref _ic[450]), ((V)((PI_11 / 2D))))))))), y_2096, ((V)((ToNum(r_2098) * FdLibm.Cos(ToNum(Add(GetC(C_2065, "thV", ref _ic[451]), ((V)((PI_11 / 2D)))))))))));
}, 1, "", true));
sh_2068 = ((V)(JsStrBuf.Begin().V(sh_2068).S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(H2_2075, "map", ref _ic[457], P2_48), "join", ref _ic[458], ((V)("L")))), "Z\" fill=\"none\" stroke=\"#16302a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_2066)))))), "\" stroke-linejoin=\"round\"/>")).End()));
}
Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis2107, int _argc2100, V i_2106, V _a2103, V _a2104, V _a2105, V[] _rest2101) => {
V a_2108 = default;
double y_2109 = 0;
V r0_2110 = default;
V p_2111 = default;
double w_2112 = 0;
a_2108 = Add(GetC(C_2065, "thV", ref _ic[459]), ((V)(((ToNum(Call(R_2067, V.Undef)) - 0.5) * 2.4))));
y_2109 = (LtN(i_2106, 5D) ? ((T_2023 - 30.2) + (ToNum(Call(R_2067, V.Undef)) * 1.2)) : ((T_2023 - 22D) - (ToNum(Call(R_2067, V.Undef)) * 5D)));
r0_2110 = Add(Call(rr_2027, V.Undef, ((V)(y_2109))), ((V)(0.08)));
p_2111 = InvokeC(C_2065, "p", ref _ic[460], ((V)((ToNum(r0_2110) * FdLibm.Sin(ToNum(a_2108))))), ((V)(y_2109)), ((V)((ToNum(r0_2110) * FdLibm.Cos(ToNum(a_2108))))));
w_2112 = (((0.45 + (ToNum(Call(R_2067, V.Undef)) * 0.6)) * ToNum(k_2066)) * FdLibm.Cos((ToNum(a_2108) - ToNum(GetC(C_2065, "thV", ref _ic[461])))));
sh_2068 = ((V)(JsStrBuf.Begin().V(sh_2068).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetIdx(p_2111, 0D))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetIdx(p_2111, 1D))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((w_2112 + (0.25 * ToNum(k_2066))))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.55 * ToNum(k_2066)))))), "\" fill=\"#9fb8aa\" opacity=\"0.5\"/><ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetIdx(p_2111, 0D))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetIdx(p_2111, 1D))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)(w_2112)))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.38 * ToNum(k_2066)))))), "\" fill=\"#1a1c1a\"/>")).End()));
return default;
}, 1, "", true));
{
V P_2113 = default;
P_2113 = Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis2121, int _argc2114, V i_2120, V _a2117, V _a2118, V _a2119, V[] _rest2115) => {
double y_2122 = 0;
y_2122 = ((T_2023 - 20.6) - (ToNum(i_2120) * 1.2));
return InvokeC(C_2065, "p", ref _ic[464], ((V)((ToNum(Call(rr_2027, V.Undef, ((V)(y_2122)))) * FdLibm.Sin((ToNum(GetC(C_2065, "thV", ref _ic[462])) - 0.55))))), ((V)(y_2122)), ((V)((ToNum(Call(rr_2027, V.Undef, ((V)(y_2122)))) * FdLibm.Cos((ToNum(GetC(C_2065, "thV", ref _ic[463])) - 0.55))))));
return default;
}, 1, "", true));
sh_2068 = ((V)(JsStrBuf.Begin().V(sh_2068).S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(P_2113, "map", ref _ic[465], P2_48), "join", ref _ic[466], ((V)("L")))), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.8 * ToNum(k_2066)))))), "\" fill=\"none\" opacity=\"0.5\" stroke-linecap=\"round\"/>")).End()));
}
rim_2069 = Fn((V _arrowThis2133, int _argc2123, V y_2129, V r0_2130, V w_2131, V col_2132, V[] _rest2124) => {
V P_2134 = default;
P_2134 = Call(lring_79, V.Undef, C_2065, y_2129, r0_2130, ((V)(((ToNum(GetC(C_2065, "thV", ref _ic[467])) - (PI_11 / 2D)) - 0.15))), Add(Add(GetC(C_2065, "thV", ref _ic[468]), ((V)((PI_11 / 2D)))), ((V)(0.15))), ((V)(26D)));
return ((V)(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(P_2134, "map", ref _ic[469], P2_48), "join", ref _ic[470], ((V)("L")))), "\" stroke=\"", ToStr(col_2132), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(w_2131) * ToNum(k_2066)))))), "\" fill=\"none\" stroke-linecap=\"round\"/>")));
return default;
}, 4, "", true);
sh_2068 = Add(sh_2068, Add(Add(Call(rim_2069, V.Undef, ((V)((T_2023 - 31.1))), ((V)(16.3)), ((V)(1.9)), ((V)("#cfcabe"))), Call(rim_2069, V.Undef, ((V)((T_2023 - 31D))), ((V)(16.3)), ((V)(1.4)), ((V)("#f1eee6")))), Call(rim_2069, V.Undef, ((V)((T_2023 - 30.7))), ((V)(16.4)), ((V)(0.45)), ((V)("#ffffff")))));
sh_2068 = ((V)(JsStrBuf.Begin().V(sh_2068).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetIdx(InvokeC(C_2065, "p", ref _ic[471], ((V)(0D)), ((V)((T_2023 - 32.2))), ((V)(0D))), 0D))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetIdx(InvokeC(C_2065, "p", ref _ic[472], ((V)(0D)), ((V)((T_2023 - 32.2))), ((V)(0D))), 1D))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((11D * ToNum(k_2066)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.6 * ToNum(k_2066)))))), "\" fill=\"#fff2c8\" opacity=\"0.55\" filter=\"url(#l27b1)\"/>")).End()));
return NewObj(3).Put("defs", DEF27_77).Put("front", ((V)(JsStrBuf.Begin().V(Call(lcyl_75, V.Undef, C_2065, Arr(((V)(0D)), ((V)((T_2023 - 1.4))), ((V)(0D))), Arr(((V)(0D)), ((V)(T_2023)), ((V)(0D))), ((V)(3.6)), ((V)("#9a9c98")), NewObj(1).Put("mat", ((V)("metal"))).V)).S(string.Concat("<g>", ToStr(Call(lswing_80, V.Undef, C_2065, Arr(((V)(0D)), ((V)((T_2023 - 1.4))), ((V)(0D))), ((V)(1.8)), ((V)(6D)))), ToStr(sh_2068), "</g>")).End()))).Put("bb", InvokeC(C_2065, "bb", ref _ic[473], ((V)(5D)))).V;
return default;
}, 1, "", true));
return D_2025;
return default;
}, 1, "", true));
Set(N_70, "globe27", Fn((V _arrowThis2142, int _argc2135, V S_2141, V _a2138, V _a2139, V _a2140, V[] _rest2136) => {
double T_2143 = 0;
V GD_2144 = default;
V XS_2145 = default;
double YC_2146 = 0;
double RG_2147 = 0;
V D_2148 = default;
T_2143 = 50D;
GD_2144 = ((V)("#c9a04a"));
XS_2145 = Arr(((V)((-20D))), ((V)(0D)), ((V)(20D)));
YC_2146 = 22D;
RG_2147 = 7.2;
D_2148 = NewObj(5).Put("w", ((V)(62D))).Put("d", ((V)(20D))).Put("zs", ((V)(1.5))).Put("mount", ((V)("ceil"))).Put("build", Fn((V _arrowThis2155, int _argc2149, V _a2151, V _a2152, V _a2153, V _a2154, V[] _rest2150) => {
return Arr();
}, 0, "build", true)).V;
Set(D_2148, "fx", Fn((V _arrowThis2163, int _argc2156, V ctx_2162, V _a2159, V _a2160, V _a2161, V[] _rest2157) => {
V C_2164 = default;
V k_2165 = default;
V v_2166 = default;
V s_2167 = default;
V L_2168 = default;
C_2164 = Call(cam_71, V.Undef, ctx_2162);
k_2165 = GetC(C_2164, "k", ref _ic[474]);
v_2166 = GetC(C_2164, "v", ref _ic[475]);
s_2167 = Call(lbox_74, V.Undef, C_2164, NewObj(7).Put("c", Arr(((V)(0D)), ((V)((T_2143 - 1.6))), ((V)(0D)))).Put("w", ((V)(50D))).Put("h", ((V)(1.6))).Put("d", ((V)(5D))).Put("col", GD_2144).Put("r", ((V)(1.2))).Put("gl", ((V)(0.2))).V);
L_2168 = InvokeC(XS_2145, "map", ref _ic[482], Fn((V _arrowThis2177, int _argc2169, V x_2175, V i_2176, V _a2173, V _a2174, V[] _rest2170) => {
V top_2178 = default;
V cap_2179 = default;
V c_2180 = default;
double Rr_2181 = 0;
JsStrBuf g_2182 = null;
JsStrBuf rb_2183 = null;
JsStrBuf rf_2184 = null;
V bq_2185 = default;
V b_2186 = default;
V fl_2187 = default;
top_2178 = Arr(x_2175, ((V)((T_2143 - 1.6))), ((V)(0D)));
cap_2179 = Arr(x_2175, ((V)(((YC_2146 + RG_2147) + 2.2))), ((V)(0D)));
c_2180 = InvokeC(C_2164, "P", ref _ic[476], Arr(x_2175, ((V)(YC_2146)), ((V)(0D))));
Rr_2181 = (RG_2147 * ToNum(k_2165));
g_2182 = JsStrBuf.Local(JsStrBuf.Begin().V(Call(lglow_78, V.Undef, C_2164, Arr(x_2175, ((V)((YC_2146 - 2D))), ((V)(0D))), ((V)(20D)), ((V)(0.55)), Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.45;0.75;0.45")), Add(((V)(4D)), i_2176), ((V)((-ToNum(i_2176)))), Call(SPL_15, V.Undef, ((V)(2D)))))).S(string.Concat("<path d=\"M", ToStr(Call(P2_48, V.Undef, InvokeC(C_2164, "P", ref _ic[477], top_2178))), "L", ToStr(Call(P2_48, V.Undef, InvokeC(C_2164, "P", ref _ic[478], cap_2179))), "\" stroke=\"#1e1a16\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(k_2165)))))), "\"/>")).End());
rb_2183 = new JsStrBuf("");
rf_2184 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(18D)), Fn((V _arrowThis2195, int _argc2188, V j_2194, V _a2191, V _a2192, V _a2193, V[] _rest2189) => {
double a_2196 = 0;
V d_2197 = default;
a_2196 = (((ToNum(j_2194) / 18D) * 2D) * PI_11);
d_2197 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Call(rep_18, V.Undef, ((V)(13D)), Fn((V _arrowThis2205, int _argc2198, V m_2204, V _a2201, V _a2202, V _a2203, V[] _rest2199) => {
double lat_2206 = 0;
lat_2206 = ((-1.25) + ((2.5 * ToNum(m_2204)) / 12D));
return Call(P2_48, V.Undef, InvokeC(C_2164, "P", ref _ic[479], Arr(Add(x_2175, ((V)(((RG_2147 * FdLibm.Cos(lat_2206)) * FdLibm.Sin(a_2196))))), ((V)((YC_2146 + (RG_2147 * FdLibm.Sin(lat_2206))))), ((V)(((RG_2147 * FdLibm.Cos(lat_2206)) * FdLibm.Cos(a_2196)))))));
return default;
}, 1, "", true)), "join", ref _ic[480], ((V)("L")))).End()));
if (Truthy(Call(front_84, V.Undef, C_2164, ((V)(FdLibm.Sin(a_2196))), ((V)(FdLibm.Cos(a_2196)))))) {
rf_2184.V(d_2197);
} else {
rb_2183.V(d_2197);
}
return default;
}, 1, "", true));
g_2182.S(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, GetIdx(c_2180, 0D))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetIdx(c_2180, 1D))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)(Rr_2181)))), "\" fill=\"#eef6f3\" opacity=\"0.16\"/><path d=\"", rb_2183.Str, "\" stroke=\"#b8c8c2\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_2165)))))), "\" fill=\"none\" opacity=\"0.45\"/>"));
bq_2185 = Arr(x_2175, ((V)((YC_2146 + 0.6))), ((V)(0D)));
b_2186 = InvokeC(C_2164, "P", ref _ic[481], bq_2185);
fl_2187 = ((V)(string.Concat("M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(b_2186, 0D)) - (1.2 * ToNum(k_2165))))))), " ", ToStr(Call(f1_16, V.Undef, Add(GetIdx(b_2186, 1D), ((V)((0.5 * ToNum(k_2165))))))), "L", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(b_2186, 0D)) - (0.6 * ToNum(k_2165))))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(b_2186, 1D)) - (0.8 * ToNum(k_2165))))))), "L", ToStr(Call(f1_16, V.Undef, GetIdx(b_2186, 0D))), " ", ToStr(Call(f1_16, V.Undef, Add(GetIdx(b_2186, 1D), ((V)((0.5 * ToNum(k_2165))))))), "L", ToStr(Call(f1_16, V.Undef, Add(GetIdx(b_2186, 0D), ((V)((0.6 * ToNum(k_2165))))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(b_2186, 1D)) - (0.8 * ToNum(k_2165))))))), "L", ToStr(Call(f1_16, V.Undef, Add(GetIdx(b_2186, 0D), ((V)((1.2 * ToNum(k_2165))))))), " ", ToStr(Call(f1_16, V.Undef, Add(GetIdx(b_2186, 1D), ((V)((0.5 * ToNum(k_2165))))))))));
g_2182.V(Add(Call(lcyl_75, V.Undef, C_2164, Arr(x_2175, ((V)((YC_2146 + 5.2))), ((V)(0D))), Arr(x_2175, ((V)((YC_2146 + 3D))), ((V)(0D))), ((V)(0.9)), ((V)("#d9c08a")), NewObj(2).Put("op", ((V)(0.6))).Put("olw", ((V)(0.2))).V), Call(lsph_76, V.Undef, C_2164, bq_2185, ((V)(2.6)), ((V)("#f6d590")), NewObj(1).Put("op", ((V)(0.5))).V))).S(string.Concat("<g>", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.85;1;0.85")), ((V)((2.2 + (ToNum(i_2176) * 0.4)))), ((V)(((-ToNum(i_2176)) * 0.5))), Call(SPL_15, V.Undef, ((V)(2D))))), "<path d=\"", ToStr(fl_2187), "\" stroke=\"#ff9a2a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D * ToNum(k_2165)))))), "\" fill=\"none\" opacity=\"0.7\" filter=\"url(#l27b1)\"/><path d=\"", ToStr(fl_2187), "\" stroke=\"#ffe08a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.28 * ToNum(k_2165)))))), "\" fill=\"none\" stroke-linejoin=\"round\"/></g>"));
g_2182.S(string.Concat("<path d=\"", rf_2184.Str, "\" stroke=\"#8ea29b\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.55 * ToNum(k_2165)))))), "\" fill=\"none\" opacity=\"0.35\" transform=\"translate(", ToStr(Call(f1_16, V.Undef, ((V)((0.2 * ToNum(k_2165)))))), " 0)\"/><path d=\"", rf_2184.Str, "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_2165)))))), "\" fill=\"none\" opacity=\"0.6\"/>")).S(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, GetIdx(c_2180, 0D))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetIdx(c_2180, 1D))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)(Rr_2181)))), "\" fill=\"none\" stroke=\"#9fb2ac\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_2165)))))), "\" opacity=\"0.8\"/>")).S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(c_2180, 0D)) - (Rr_2181 * 0.78)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(c_2180, 1D)) - (Rr_2181 * 0.2)))))), "A", ToStr(Call(f1_16, V.Undef, ((V)((Rr_2181 * 0.82))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((Rr_2181 * 0.82))))), " 0 0 1 ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(c_2180, 0D)) - (Rr_2181 * 0.1)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(c_2180, 1D)) - (Rr_2181 * 0.8)))))), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.9 * ToNum(k_2165)))))), "\" fill=\"none\" opacity=\"0.7\" stroke-linecap=\"round\"/><circle cx=\"", ToStr(Call(f1_16, V.Undef, Add(GetIdx(c_2180, 0D), ((V)((Rr_2181 * 0.35)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(c_2180, 1D)) - (Rr_2181 * 0.5)))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(k_2165)))))), "\" fill=\"#ffffff\" opacity=\"0.85\"/>"));
g_2182.V(Add(Call(lcyl_75, V.Undef, C_2164, Arr(x_2175, ((V)((YC_2146 + (RG_2147 * 0.93)))), ((V)(0D))), Arr(x_2175, ((V)(((YC_2146 + RG_2147) + 0.2))), ((V)(0D))), ((V)(2.4)), ((V)("#e8f0ec")), NewObj(2).Put("op", ((V)(0.5))).Put("olw", ((V)(0.3))).V), Call(lcyl_75, V.Undef, C_2164, Arr(x_2175, ((V)(((YC_2146 + RG_2147) + 2.4))), ((V)(0D))), Arr(x_2175, ((V)(((YC_2146 + RG_2147) - 0.2))), ((V)(0D))), ((V)(1.7)), GD_2144, NewObj(2).Put("mat", ((V)("metal"))).Put("olw", ((V)(0.4))).V)));
return NewObj(2).Put("q", Arr(x_2175, ((V)(YC_2146)), ((V)(0D)))).Put("s", ((V)(string.Concat("<g>", ToStr(Call(lswing_80, V.Undef, C_2164, top_2178, ((V)(1.4)), ((V)((5.5 + (ToNum(i_2176) * 0.8)))), ((V)(((-ToNum(i_2176)) * 1.3))))), g_2182.Str, "</g>")))).V;
return default;
}, 2, "", true));
return NewObj(3).Put("defs", DEF27_77).Put("front", Add(s_2167, Call(zsort_73, V.Undef, C_2164, L_2168))).Put("bb", InvokeC(C_2164, "bb", ref _ic[483], ((V)(5D)))).V;
return default;
}, 1, "", true));
return D_2148;
return default;
}, 1, "", true));
Set(N_70, "alab27", Fn((V _arrowThis2214, int _argc2207, V S_2213, V _a2210, V _a2211, V _a2212, V[] _rest2208) => {
double T_2215 = 0;
double YB_2216 = 0;
double L_2217 = 0;
V GD_2218 = default;
V XS_2219 = default;
V D_2220 = default;
T_2215 = 54D;
YB_2216 = 30D;
L_2217 = 30D;
GD_2218 = ((V)("#c9a04a"));
XS_2219 = Arr(((V)((-24D))), ((V)((-12D))), ((V)(0D)), ((V)(12D)), ((V)(24D)));
D_2220 = NewObj(5).Put("w", ((V)(70D))).Put("d", ((V)(22D))).Put("zs", ((V)(1.5))).Put("mount", ((V)("ceil"))).Put("build", Fn((V _arrowThis2227, int _argc2221, V _a2223, V _a2224, V _a2225, V _a2226, V[] _rest2222) => {
return Arr();
}, 0, "build", true)).V;
Set(D_2220, "fx", Fn((V _arrowThis2235, int _argc2228, V ctx_2234, V _a2231, V _a2232, V _a2233, V[] _rest2229) => {
V C_2236 = default;
V k_2237 = default;
V R_2238 = default;
V s_2239 = default;
V Ls_2240 = default;
C_2236 = Call(cam_71, V.Undef, ctx_2234);
k_2237 = GetC(C_2236, "k", ref _ic[484]);
R_2238 = Call(rng_13, V.Undef, ((V)("alab27")));
s_2239 = Call(lglow_78, V.Undef, C_2236, Arr(((V)(0D)), ((V)((YB_2216 - 14D))), ((V)(0D))), ((V)(52D)), ((V)(0.5)), Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.4;0.6;0.4")), ((V)(7D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D)))), ((V)("l27a")));
InvokeC(Arr(((V)(((-L_2217) + 6D))), ((V)((L_2217 - 6D)))), "forEach", ref _ic[485], Fn((V _arrowThis2248, int _argc2241, V x_2247, V _a2244, V _a2245, V _a2246, V[] _rest2242) => {
s_2239 = Add(s_2239, Add(Call(lcyl_75, V.Undef, C_2236, Arr(x_2247, ((V)((T_2215 - 1.4))), ((V)(0D))), Arr(x_2247, ((V)(T_2215)), ((V)(0D))), ((V)(3.4)), GD_2218, NewObj(1).Put("mat", ((V)("metal"))).V), Call(lcyl_75, V.Undef, C_2236, Arr(x_2247, ((V)((YB_2216 + 1.8))), ((V)(0D))), Arr(x_2247, ((V)((T_2215 - 1.4))), ((V)(0D))), ((V)(0.45)), GD_2218, NewObj(2).Put("mat", ((V)("metal"))).Put("olw", ((V)(0.35))).V)));
return default;
}, 1, "", true));
s_2239 = Add(s_2239, Call(lbox_74, V.Undef, C_2236, NewObj(6).Put("c", Arr(((V)(0D)), ((V)(YB_2216)), ((V)(0D)))).Put("w", ((V)((2D * L_2217)))).Put("h", ((V)(1.8))).Put("d", ((V)(1.8))).Put("col", ((V)("#c39a46"))).Put("gl", ((V)(0.2))).V));
s_2239 = Add(s_2239, InvokeC(Call(rep_18, V.Undef, ((V)(30D)), Fn((V _arrowThis2256, int _argc2249, V i_2255, V _a2252, V _a2253, V _a2254, V[] _rest2250) => {
V p_2257 = default;
p_2257 = InvokeC(C_2236, "p", ref _ic[486], Add(((V)((((-L_2217) + 1D) + (ToNum(i_2255) * 2D)))), Call(R_2238, V.Undef)), ((V)(((YB_2216 + 0.3) + (ToNum(Call(R_2238, V.Undef)) * 1.2)))), ((V)(0.95)));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, GetIdx(p_2257, 0D))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetIdx(p_2257, 1D))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(k_2237)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_2237)))))), "\" fill=\"", (NumTruthy((ToNum(i_2255) % 2D)) ? "#8a6420" : "#ffe6a0"), "\" opacity=\"0.55\"/>")));
return default;
}, 1, "", true)), "join", ref _ic[487], ((V)(""))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[489], Fn((V _arrowThis2265, int _argc2258, V sg_2264, V _a2261, V _a2262, V _a2263, V[] _rest2259) => {
V c_2266 = default;
c_2266 = InvokeC(C_2236, "P", ref _ic[488], Arr(((V)((ToNum(sg_2264) * L_2217))), ((V)((YB_2216 + 0.9))), ((V)(0D))));
s_2239 = ((V)(JsStrBuf.Begin().V(s_2239).S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, GetIdx(c_2266, 0D))), " ", ToStr(Call(f1_16, V.Undef, GetIdx(c_2266, 1D))), "c", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(sg_2264) * 1.6) * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.4) * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(sg_2264) * 2.4) * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((1.4 * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(sg_2264) * 1.6) * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((2.4 * ToNum(k_2237)))))), "c", ToStr(Call(f1_16, V.Undef, ((V)((((-ToNum(sg_2264)) * 0.8) * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.9 * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((((-ToNum(sg_2264)) * 1.8) * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.1 * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((((-ToNum(sg_2264)) * 1.4) * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.8) * ToNum(k_2237)))))), "\" stroke=\"#6a4612\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.3 * ToNum(k_2237)))))), "\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, GetIdx(c_2266, 0D))), " ", ToStr(Call(f1_16, V.Undef, GetIdx(c_2266, 1D))), "c", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(sg_2264) * 1.6) * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.4) * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(sg_2264) * 2.4) * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((1.4 * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(sg_2264) * 1.6) * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((2.4 * ToNum(k_2237)))))), "c", ToStr(Call(f1_16, V.Undef, ((V)((((-ToNum(sg_2264)) * 0.8) * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.9 * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((((-ToNum(sg_2264)) * 1.8) * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.1 * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((((-ToNum(sg_2264)) * 1.4) * ToNum(k_2237)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.8) * ToNum(k_2237)))))), "\" stroke=\"", ToStr(GD_2218), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.85 * ToNum(k_2237)))))), "\" fill=\"none\" stroke-linecap=\"round\"/>")).End()));
return default;
}, 1, "", true));
{
V a_2267 = default;
V b_2268 = default;
a_2267 = InvokeC(C_2236, "p", ref _ic[490], ((V)(((-L_2217) + 2D))), ((V)((YB_2216 + 1.6))), ((V)(0.9)));
b_2268 = InvokeC(C_2236, "p", ref _ic[491], ((V)((L_2217 - 2D))), ((V)((YB_2216 + 1.6))), ((V)(0.9)));
s_2239 = ((V)(JsStrBuf.Begin().V(s_2239).S(string.Concat("<ellipse cx=\"0\" cy=\"0\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((2.2 * ToNum(k_2237)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_2237)))))), "\" fill=\"#fff6d0\" opacity=\"0\"><animateMotion path=\"M", ToStr(Call(P2_48, V.Undef, a_2267)), "L", ToStr(Call(P2_48, V.Undef, b_2268)), "\" dur=\"9s\" repeatCount=\"indefinite\" keyPoints=\"0;0;1\" keyTimes=\"0;0.55;1\" calcMode=\"linear\"/><animate attributeName=\"opacity\" values=\"0;0;0.9;0\" keyTimes=\"0;0.55;0.8;1\" dur=\"9s\" repeatCount=\"indefinite\"/></ellipse>")).End()));
}
Ls_2240 = InvokeC(XS_2219, "map", ref _ic[503], Fn((V _arrowThis2277, int _argc2269, V x_2275, V i_2276, V _a2273, V _a2274, V[] _rest2270) => {
double y0_2278 = 0;
double y1_2279 = 0;
V a0_2280 = default;
V g_2281 = default;
JsStrBuf vn_2282 = null;
y0_2278 = (YB_2216 - 4D);
y1_2279 = (YB_2216 - 12.5);
a0_2280 = GetC(C_2236, "thV", ref _ic[492]);
g_2281 = Call(lglow_78, V.Undef, C_2236, Arr(x_2275, ((V)((y1_2279 - 2D))), ((V)(0D))), ((V)(15D)), ((V)(0.6)), Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.45;0.85;0.45")), ((V)(6D)), ((V)(((-ToNum(i_2276)) * 1.1))), Call(SPL_15, V.Undef, ((V)(2D)))), ((V)("l27a")));
g_2281 = Add(g_2281, Add(Call(lcyl_75, V.Undef, C_2236, Arr(x_2275, ((V)(YB_2216)), ((V)(0D))), Arr(x_2275, ((V)((y0_2278 + 0.7))), ((V)(0D))), ((V)(0.4)), GD_2218, NewObj(2).Put("mat", ((V)("metal"))).Put("olw", ((V)(0.3))).V), Call(lcyl_75, V.Undef, C_2236, Arr(x_2275, ((V)((y0_2278 + 0.9))), ((V)(0D))), Arr(x_2275, ((V)(y0_2278)), ((V)(0D))), ((V)(2.6)), GD_2218, NewObj(3).Put("mat", ((V)("metal"))).Put("r2", ((V)(3.6))).Put("olw", ((V)(0.35))).V)));
g_2281 = Add(g_2281, Call(lcyl_75, V.Undef, C_2236, Arr(x_2275, ((V)(y0_2278)), ((V)(0D))), Arr(x_2275, ((V)(y1_2279)), ((V)(0D))), ((V)(4.4)), ((V)("#f4e8d4")), NewObj(3).Put("r2", ((V)(5.6))).Put("olw", ((V)(0.5))).Put("olc", ((V)("#b89e7a"))).V));
vn_2282 = new JsStrBuf("");
Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis2290, int _argc2283, V m_2289, V _a2286, V _a2287, V _a2288, V[] _rest2284) => {
V b0_2291 = default;
V d_2292 = default;
b0_2291 = Add(a0_2280, ((V)(((ToNum(Call(R_2238, V.Undef)) - 0.5) * 2.2))));
d_2292 = InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis2300, int _argc2293, V q_2299, V _a2296, V _a2297, V _a2298, V[] _rest2294) => {
double f_2301 = 0;
double y_2302 = 0;
double r0_2303 = 0;
V a_2304 = default;
f_2301 = (ToNum(q_2299) / 8D);
y_2302 = (y0_2278 - ((y0_2278 - y1_2279) * f_2301));
r0_2303 = (4.45 + (1.2 * f_2301));
a_2304 = Add(b0_2291, ((V)((0.45 * FdLibm.Sin(((f_2301 * 4D) + (ToNum(m_2289) * 1.7)))))));
return ((FdLibm.Cos((ToNum(a_2304) - ToNum(a0_2280))) > 0.15) ? InvokeC(C_2236, "p", ref _ic[493], Add(x_2275, ((V)((r0_2303 * FdLibm.Sin(ToNum(a_2304)))))), ((V)(y_2302)), ((V)((r0_2303 * FdLibm.Cos(ToNum(a_2304)))))) : V.Null);
return default;
}, 1, "", true)), "filter", ref _ic[494], G("Boolean"));
if (GtN(GetC(d_2292, "length", ref _ic[495]), 2D)) {
vn_2282.S("M").V(InvokeC(InvokeC(d_2292, "map", ref _ic[496], P2_48), "join", ref _ic[497], ((V)("L"))));
}
return default;
}, 1, "", true));
g_2281 = ((V)(JsStrBuf.Begin().V(g_2281).S(string.Concat("<path d=\"", vn_2282.Str, "\" stroke=\"#c8a676\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_2237)))))), "\" fill=\"none\" opacity=\"0.6\" stroke-linejoin=\"round\"/><path d=\"", vn_2282.Str, "\" stroke=\"#fffaf0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_2237)))))), "\" fill=\"none\" opacity=\"0.25\" transform=\"translate(", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_2237)))))), " 0)\"/>")).End()));
g_2281 = ((V)(JsStrBuf.Begin().V(g_2281).S(string.Concat("<g>", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.25;0.55;0.25")), ((V)(6D)), ((V)(((-ToNum(i_2276)) * 1.1))), Call(SPL_15, V.Undef, ((V)(2D))))), ToStr(Call(lcyl_75, V.Undef, C_2236, Arr(x_2275, ((V)(y0_2278)), ((V)(0D))), Arr(x_2275, ((V)(y1_2279)), ((V)(0D))), ((V)(4.42)), ((V)("#ffd9a0")), NewObj(3).Put("r2", ((V)(5.62))).Put("ol", ((V)(0D))).Put("noCap", ((V)(1D))).V)), "</g>")).End()));
{
V P_2305 = default;
P_2305 = InvokeC(Call(lring_79, V.Undef, C_2236, ((V)(y1_2279)), ((V)(5.7)), ((V)((ToNum(a0_2280) - (PI_11 / 2D)))), Add(a0_2280, ((V)((PI_11 / 2D)))), ((V)(22D))), "map", ref _ic[502], FnTup((V _arrowThis2313, int _argc2306, V q_2312, V _a2309, V _a2310, V _a2311, V[] _rest2307) => {
return new Tup(((V)((ToNum(Add(GetIdx(q_2312, 0D), GetIdx(InvokeC(C_2236, "p", ref _ic[498], x_2275, ((V)(0D)), ((V)(0D))), 0D))) - ToNum(GetIdx(InvokeC(C_2236, "p", ref _ic[499], ((V)(0D)), ((V)(0D)), ((V)(0D))), 0D))))), ((V)((ToNum(Add(GetIdx(q_2312, 1D), GetIdx(InvokeC(C_2236, "p", ref _ic[500], x_2275, ((V)(0D)), ((V)(0D))), 1D))) - ToNum(GetIdx(InvokeC(C_2236, "p", ref _ic[501], ((V)(0D)), ((V)(0D)), ((V)(0D))), 1D))))));
}, 1, "", true));
g_2281 = Add(g_2281, Call(tube27_83, V.Undef, C_2236, P_2305, ((V)(0.55)), GD_2218));
}
return NewObj(2).Put("q", Arr(x_2275, ((V)(y0_2278)), ((V)(0D)))).Put("s", g_2281).V;
return default;
}, 2, "", true));
return NewObj(3).Put("defs", DEF27_77).Put("front", Add(s_2239, Call(zsort_73, V.Undef, C_2236, Ls_2240))).Put("bb", InvokeC(C_2236, "bb", ref _ic[504], ((V)(5D)))).V;
return default;
}, 1, "", true));
return D_2220;
return default;
}, 1, "", true));
Set(N_70, "herb27", Fn((V _arrowThis2321, int _argc2314, V S_2320, V _a2317, V _a2318, V _a2319, V[] _rest2315) => {
double T_2322 = 0;
double YR_2323 = 0;
double RR_2324 = 0;
V GD_2325 = default;
V D_2326 = default;
T_2322 = 56D;
YR_2323 = 24D;
RR_2324 = 24D;
GD_2325 = ((V)("#c9a04a"));
D_2326 = NewObj(5).Put("w", ((V)(60D))).Put("d", ((V)(60D))).Put("zs", ((V)(1.4))).Put("mount", ((V)("ceil"))).Put("build", Fn((V _arrowThis2333, int _argc2327, V _a2329, V _a2330, V _a2331, V _a2332, V[] _rest2328) => {
return Arr();
}, 0, "build", true)).V;
Set(D_2326, "fx", Fn((V _arrowThis2341, int _argc2334, V ctx_2340, V _a2337, V _a2338, V _a2339, V[] _rest2335) => {
V C_2342 = default;
V k_2343 = default;
V R_2344 = default;
V th_2345 = default;
V LC_2346 = default;
V tufts_2347 = default;
V vines_2348 = default;
V dew_2349 = default;
V s_2350 = default;
V soil_2351 = default;
V ul_2352 = default;
V ud_2353 = default;
C_2342 = Call(cam_71, V.Undef, ctx_2340);
k_2343 = GetC(C_2342, "k", ref _ic[505]);
R_2344 = Call(rng_13, V.Undef, ((V)("herb27b")));
th_2345 = GetC(C_2342, "thV", ref _ic[506]);
LC_2346 = Arr(Arr(((V)("#5f8f3e")), ((V)("#7fae4e")), ((V)("#4e7a34"))), Arr(((V)("#6a4a6e")), ((V)("#83607e")), ((V)("#55385a"))), Arr(((V)("#4e6e48")), ((V)("#6a8a5a")), ((V)("#3e5a3a"))), Arr(((V)("#6f9a4a")), ((V)("#8fb85e")), ((V)("#5a8a3c"))));
tufts_2347 = NewObj(2).Put("f", ((V)(""))).Put("b", ((V)(""))).V;
vines_2348 = NewObj(2).Put("f", ((V)(""))).Put("b", ((V)(""))).V;
dew_2349 = Arr();
Call(rep_18, V.Undef, ((V)(40D)), Fn((V _arrowThis2361, int _argc2354, V i_2360, V _a2357, V _a2358, V _a2359, V[] _rest2355) => {
double a_2362 = 0;
double r0_2363 = 0;
V q_2364 = default;
V p_2365 = default;
double kd_2366 = 0;
V cl_2367 = default;
JsStrBuf g_2368 = null;
a_2362 = ((((ToNum(i_2360) / 40D) * 2D) * PI_11) + (ToNum(Call(R_2344, V.Undef)) * 0.08));
r0_2363 = (RR_2324 + ((ToNum(Call(R_2344, V.Undef)) - 0.5) * 2.2));
q_2364 = Arr(((V)((r0_2363 * FdLibm.Sin(a_2362)))), ((V)((YR_2323 + 1.4))), ((V)((r0_2363 * FdLibm.Cos(a_2362)))));
p_2365 = InvokeC(C_2342, "P", ref _ic[507], q_2364);
kd_2366 = (((ToNum(i_2360) % 7D) == 3D) ? 1D : (((ToNum(i_2360) % 3D) == 0D) ? 2D : (((ToNum(i_2360) % 5D) == 1D) ? 3D : 0D)));
cl_2367 = GetIdx(LC_2346, kd_2366);
g_2368 = new JsStrBuf("");
if ((kd_2366 == 2D)) {
Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis2376, int _argc2369, V j_2375, V _a2372, V _a2373, V _a2374, V[] _rest2370) => {
double an2_2377 = 0;
double l_2378 = 0;
V ex_2379 = default;
double ey_2380 = 0;
an2_2377 = (((ToNum(j_2375) - 2.5) * 0.22) + ((ToNum(Call(R_2344, V.Undef)) - 0.5) * 0.1));
l_2378 = ((3D + (ToNum(Call(R_2344, V.Undef)) * 1.6)) * ToNum(k_2343));
ex_2379 = Add(GetIdx(p_2365, 0D), ((V)((FdLibm.Sin(an2_2377) * l_2378))));
ey_2380 = (ToNum(GetIdx(p_2365, 1D)) - (FdLibm.Cos(an2_2377) * l_2378));
g_2368.S(string.Concat("<path d=\"M", ToStr(Call(P2_48, V.Undef, p_2365)), "L", ToStr(Call(f1_16, V.Undef, ex_2379)), " ", ToStr(Call(f1_16, V.Undef, ((V)(ey_2380)))), "\" stroke=\"", ToStr(GetIdx(cl_2367, 2D)), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_2343)))))), "\"/>"));
Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis2388, int _argc2381, V m_2387, V _a2384, V _a2385, V _a2386, V[] _rest2382) => {
double f_2389 = 0;
V x_2390 = default;
V y_2391 = default;
f_2389 = (0.3 + (ToNum(m_2387) * 0.18));
x_2390 = Add(GetIdx(p_2365, 0D), ((V)(((ToNum(ex_2379) - ToNum(GetIdx(p_2365, 0D))) * f_2389))));
y_2391 = Add(GetIdx(p_2365, 1D), ((V)(((ey_2380 - ToNum(GetIdx(p_2365, 1D))) * f_2389))));
g_2368.S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_2390) - (0.6 * ToNum(k_2343))))))), " ", ToStr(Call(f1_16, V.Undef, Add(y_2391, ((V)((0.3 * ToNum(k_2343))))))), "L", ToStr(Call(f1_16, V.Undef, x_2390)), " ", ToStr(Call(f1_16, V.Undef, y_2391)), "L", ToStr(Call(f1_16, V.Undef, Add(x_2390, ((V)((0.6 * ToNum(k_2343))))))), " ", ToStr(Call(f1_16, V.Undef, Add(y_2391, ((V)((0.3 * ToNum(k_2343))))))), "\" stroke=\"", ToStr(GetIdx(cl_2367, (ToNum(m_2387) % 2D))), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(k_2343)))))), "\" fill=\"none\"/>"));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
} else {
Call(rep_18, V.Undef, ((V)(((kd_2366 == 3D) ? 9D : 6D))), Fn((V _arrowThis2399, int _argc2392, V j_2398, V _a2395, V _a2396, V _a2397, V[] _rest2393) => {
double an2_2400 = 0;
double l_2401 = 0;
V cx_2402 = default;
double cy_2403 = 0;
double rx_2404 = 0;
double ry_2405 = 0;
an2_2400 = (((ToNum(j_2398) - ((kd_2366 == 3D) ? 4D : 2.5)) * ((kd_2366 == 3D) ? 0.3 : 0.45)) + ((ToNum(Call(R_2344, V.Undef)) - 0.5) * 0.2));
l_2401 = ((((kd_2366 == 3D) ? 1.6 : 2.4) * ToNum(k_2343)) * (0.7 + (ToNum(Call(R_2344, V.Undef)) * 0.6)));
cx_2402 = Add(GetIdx(p_2365, 0D), ((V)((FdLibm.Sin(an2_2400) * l_2401))));
cy_2403 = (ToNum(GetIdx(p_2365, 1D)) - ((FdLibm.Cos(an2_2400) * l_2401) * 0.9));
rx_2404 = (((kd_2366 == 3D) ? 0.45 : 0.85) * ToNum(k_2343));
ry_2405 = (((kd_2366 == 3D) ? 0.7 : 1.4) * ToNum(k_2343));
g_2368.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, cx_2402)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(cy_2403)))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)(rx_2404)))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)(ry_2405)))), "\" fill=\"", ToStr(GetIdx(cl_2367, (ToNum(j_2398) % 3D))), "\" transform=\"rotate(", ToStr(Call(f1_16, V.Undef, ((V)((an2_2400 * 57D))))), " ", ToStr(Call(f1_16, V.Undef, cx_2402)), " ", ToStr(Call(f1_16, V.Undef, ((V)(cy_2403)))), ")\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, cx_2402)), " ", ToStr(Call(f1_16, V.Undef, ((V)((cy_2403 + (ry_2405 * 0.8)))))), "L", ToStr(Call(f1_16, V.Undef, cx_2402)), " ", ToStr(Call(f1_16, V.Undef, ((V)((cy_2403 - (ry_2405 * 0.7)))))), "\" stroke=\"", ToStr(Call(shade_10, V.Undef, GetIdx(cl_2367, (ToNum(j_2398) % 3D)), ((V)(1.3)))), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.12 * ToNum(k_2343)))))), "\" transform=\"rotate(", ToStr(Call(f1_16, V.Undef, ((V)((an2_2400 * 57D))))), " ", ToStr(Call(f1_16, V.Undef, cx_2402)), " ", ToStr(Call(f1_16, V.Undef, ((V)(cy_2403)))), ")\"/>"));
if ((SEqN(j_2398, 2D) && ((ToNum(i_2360) % 4D) == 0D))) {
InvokeC(dew_2349, "push", ref _ic[508], Arr(cx_2402, ((V)((cy_2403 - (ry_2405 * 0.3))))));
}
return default;
}, 1, "", true));
}
if (((ToNum(i_2360) % 9D) == 4D)) {
g_2368.S(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, GetIdx(p_2365, 0D))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(p_2365, 1D)) - (3.4 * ToNum(k_2343))))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_2343)))))), "\" fill=\"#f4efff\"/>"));
}
OpSetK(tufts_2347, ((V)((Truthy(Call(front_84, V.Undef, C_2342, ((V)(FdLibm.Sin(a_2362))), ((V)(FdLibm.Cos(a_2362))))) ? "f" : "b"))), 0, ((V)(string.Concat("<g>", ToStr(Call(lrot_81, V.Undef, p_2365, ((V)((4D + (ToNum(Call(R_2344, V.Undef)) * 3D)))), ((V)((3D + (ToNum(Call(R_2344, V.Undef)) * 2.4)))), ((V)(((-ToNum(Call(R_2344, V.Undef))) * 3D))))), g_2368.Str, "</g>"))));
return default;
}, 1, "", true));
Call(rep_18, V.Undef, ((V)(12D)), Fn((V _arrowThis2413, int _argc2406, V i_2412, V _a2409, V _a2410, V _a2411, V[] _rest2407) => {
double a_2414 = 0;
V q_2415 = default;
V p_2416 = default;
double len_2417 = 0;
V P_2418 = default;
JsStrBuf g_2419 = null;
a_2414 = ((((ToNum(i_2412) / 12D) * 2D) * PI_11) + 0.26);
q_2415 = Arr(((V)(((RR_2324 + 1.8) * FdLibm.Sin(a_2414)))), ((V)((YR_2323 + 0.6))), ((V)(((RR_2324 + 1.8) * FdLibm.Cos(a_2414)))));
p_2416 = InvokeC(C_2342, "P", ref _ic[509], q_2415);
len_2417 = ((8D + ((ToNum(i_2412) * 7D) % 9D)) * ToNum(k_2343));
P_2418 = Call(rep_18, V.Undef, ((V)(7D)), FnTup((V _arrowThis2427, int _argc2420, V m_2426, V _a2423, V _a2424, V _a2425, V[] _rest2421) => {
return new Tup(Add(GetIdx(p_2416, 0D), ((V)(((FdLibm.Sin(ToNum(Add(((V)((ToNum(m_2426) * 0.9))), i_2412))) * 0.7) * ToNum(k_2343))))), Add(GetIdx(p_2416, 1D), ((V)(((len_2417 * ToNum(m_2426)) / 6D)))));
}, 1, "", true));
g_2419 = new JsStrBuf(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(P_2418, "map", ref _ic[510], P2_48), "join", ref _ic[511], ((V)("L")))), "\" stroke=\"#4e6e3a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(k_2343)))))), "\" fill=\"none\"/>"));
InvokeC(InvokeC(P_2418, "slice", ref _ic[512], ((V)(1D))), "forEach", ref _ic[513], Fn((V _arrowThis2436, int _argc2428, V pp_2434, V m_2435, V _a2432, V _a2433, V[] _rest2429) => {
g_2419.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, Add(GetIdx(pp_2434, 0D), ((V)(((NumTruthy((ToNum(m_2435) % 2D)) ? 0.5 : (-0.5)) * ToNum(k_2343))))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetIdx(pp_2434, 1D))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.42 * ToNum(k_2343)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_2343)))))), "\" fill=\"", (NumTruthy((ToNum(m_2435) % 2D)) ? "#7fa05a" : "#5e8a44"), "\"/>"));
return default;
}, 2, "", true));
OpSetK(vines_2348, ((V)((Truthy(Call(front_84, V.Undef, C_2342, ((V)(FdLibm.Sin(a_2414))), ((V)(FdLibm.Cos(a_2414))))) ? "f" : "b"))), 0, ((V)(string.Concat("<g>", ToStr(Call(lrot_81, V.Undef, p_2416, ((V)(3D)), ((V)((4D + ((ToNum(i_2412) % 4D) * 0.6)))), ((V)(((-ToNum(i_2412)) * 0.5))))), g_2419.Str, "</g>"))));
return default;
}, 1, "", true));
s_2350 = Call(lglow_78, V.Undef, C_2342, Arr(((V)(0D)), ((V)((YR_2323 - 8D))), ((V)(0D))), ((V)(46D)), ((V)(0.55)), Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.4;0.65;0.4")), ((V)(6D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D)))), ((V)("l27g")));
s_2350 = Add(s_2350, InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis2444, int _argc2437, V i_2443, V _a2440, V _a2441, V _a2442, V[] _rest2438) => {
double a_2445 = 0;
V b_2446 = default;
V t_2447 = default;
a_2445 = (((ToNum(i_2443) * PI_11) / 2D) + (PI_11 / 4D));
b_2446 = InvokeC(C_2342, "p", ref _ic[514], ((V)((RR_2324 * FdLibm.Sin(a_2445)))), ((V)((YR_2323 + 1D))), ((V)((RR_2324 * FdLibm.Cos(a_2445)))));
t_2447 = InvokeC(C_2342, "p", ref _ic[515], ((V)(0D)), ((V)((T_2322 - 1.4))), ((V)(0D)));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(P2_48, V.Undef, t_2447)), "L", ToStr(Call(P2_48, V.Undef, b_2446)), "\" stroke=\"#b8893a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.22 * ToNum(k_2343)))))), "\"/>")));
return default;
}, 1, "", true)), "join", ref _ic[516], ((V)(""))));
soil_2351 = Call(lring_79, V.Undef, C_2342, ((V)((YR_2323 + 1.2))), ((V)(RR_2324)), ((V)(0D)), ((V)((2D * PI_11))), ((V)(48D)));
s_2350 = ((V)(JsStrBuf.Begin().V(s_2350).V(GetC(vines_2348, "b", ref _ic[517])).S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(soil_2351, "map", ref _ic[518], P2_48), "join", ref _ic[519], ((V)("L")))), "Z\" stroke=\"#3a2a1c\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((3.4 * ToNum(k_2343)))))), "\" fill=\"none\"/>")).End()));
s_2350 = Add(s_2350, Add(Add(Call(tube27_83, V.Undef, C_2342, Call(lring_79, V.Undef, C_2342, ((V)((YR_2323 + 1D))), ((V)((RR_2324 + 1.8))), Add(th_2345, ((V)((PI_11 / 2D)))), Add(th_2345, ((V)(((3D * PI_11) / 2D)))), ((V)(30D))), ((V)(1.3)), GD_2325), Call(tube27_83, V.Undef, C_2342, Call(lring_79, V.Undef, C_2342, ((V)((YR_2323 + 1D))), ((V)((RR_2324 - 1.8))), Add(th_2345, ((V)((PI_11 / 2D)))), Add(th_2345, ((V)(((3D * PI_11) / 2D)))), ((V)(30D))), ((V)(1D)), GD_2325)), GetC(tufts_2347, "b", ref _ic[520])));
ul_2352 = Call(lring_79, V.Undef, C_2342, ((V)((YR_2323 - 0.4))), ((V)(RR_2324)), ((V)((ToNum(th_2345) - (PI_11 / 2D)))), Add(th_2345, ((V)((PI_11 / 2D)))), ((V)(30D)));
ud_2353 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(ul_2352, "map", ref _ic[521], P2_48), "join", ref _ic[522], ((V)("L")))).End()));
s_2350 = ((V)(JsStrBuf.Begin().V(s_2350).S(string.Concat("<path d=\"", ToStr(ud_2353), "\" stroke=\"#ffd58a\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((3D * ToNum(k_2343)))))), "\" fill=\"none\" filter=\"url(#l27b1)\" opacity=\"0.6\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.4;0.75;0.4")), ((V)(6D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</path>")).End()));
s_2350 = ((V)(JsStrBuf.Begin().V(s_2350).V(Add(Add(Call(tube27_83, V.Undef, C_2342, Call(lring_79, V.Undef, C_2342, ((V)((YR_2323 + 1D))), ((V)((RR_2324 - 1.8))), ((V)((ToNum(th_2345) - (PI_11 / 2D)))), Add(th_2345, ((V)((PI_11 / 2D)))), ((V)(30D))), ((V)(1D)), GD_2325), GetC(tufts_2347, "f", ref _ic[523])), Call(tube27_83, V.Undef, C_2342, Call(lring_79, V.Undef, C_2342, ((V)((YR_2323 + 1D))), ((V)((RR_2324 + 1.8))), ((V)((ToNum(th_2345) - (PI_11 / 2D)))), Add(th_2345, ((V)((PI_11 / 2D)))), ((V)(30D))), ((V)(1.3)), GD_2325))).S(string.Concat("<path d=\"", ToStr(ud_2353), "\" stroke=\"#fff3d4\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_2343)))))), "\" fill=\"none\"/>")).V(GetC(vines_2348, "f", ref _ic[524])).End()));
s_2350 = Add(s_2350, InvokeC(InvokeC(dew_2349, "map", ref _ic[525], Fn((V _arrowThis2460, int _argc2448, V _a2450, V i_2454, V _a2452, V _a2453, V[] _rest2449) => {
V x_2457 = default;
V y_2459 = default;
{ V _t2455 = ListOf(_a2450);
{ V _t2456 = GetIdx(_t2455, 0D);
x_2457 = _t2456; }
{ V _t2458 = GetIdx(_t2455, 1D);
y_2459 = _t2458; }
}
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_2457) - (0.8 * ToNum(k_2343))))))), " ", ToStr(Call(f1_16, V.Undef, y_2459)), "H", ToStr(Call(f1_16, V.Undef, Add(x_2457, ((V)((0.8 * ToNum(k_2343))))))), "M", ToStr(Call(f1_16, V.Undef, x_2457)), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(y_2459) - (0.8 * ToNum(k_2343))))))), "V", ToStr(Call(f1_16, V.Undef, Add(y_2459, ((V)((0.8 * ToNum(k_2343))))))), "\" stroke=\"#ffffff\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.2 * ToNum(k_2343)))))), "\" stroke-linecap=\"round\" opacity=\"0\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0;0;1;0")), ((V)((4D + (ToNum(i_2454) % 3D)))), ((V)(((-ToNum(i_2454)) * 0.8))), ((V)(" keyTimes=\"0;0.7;0.8;1\"")))), "</path>")));
}, 2, "", true)), "join", ref _ic[526], ((V)(""))));
return NewObj(3).Put("defs", DEF27_77).Put("front", Add(Call(lcyl_75, V.Undef, C_2342, Arr(((V)(0D)), ((V)((T_2322 - 1.4))), ((V)(0D))), Arr(((V)(0D)), ((V)(T_2322)), ((V)(0D))), ((V)(4.6)), GD_2325, NewObj(1).Put("mat", ((V)("metal"))).V), s_2350)).Put("bb", InvokeC(C_2342, "bb", ref _ic[527], ((V)(6D)))).V;
return default;
}, 1, "", true));
return D_2326;
return default;
}, 1, "", true));
FLOOR27_85 = NewObj(5).Put("ylino", fYlino_38).Put("diner", fDiner_39).Put("quarry", fQuarry_40).Put("oak", fOak_41).Put("cush", fCush_42).V;
MEMO_86 = NewObj(0).V;
draw26_87 = GetC(RD_8, "draw", ref _ic[528]);
Set(RD_8, "draw", Fn((V _arrowThis2469, int _argc2461, V r_2467, V o_2468, V _a2465, V _a2466, V[] _rest2462) => {
V res_2470 = default;
res_2470 = Call(draw26_87, V.Undef, r_2467, o_2468);
if (Truthy(((!(Truthy(res_2470)) ? V.True : V.False) is var _t2471 && Truthy(_t2471) ? _t2471 : GetC(res_2470, "_p27", ref _ic[529])))) {
return res_2470;
}
try {
V f_2472 = default;
V c_2473 = default;
f_2472 = (GetC(r_2467, "f27", ref _ic[530]) is var _t2474 && !Truthy(_t2474) ? _t2474 : GetK(FLOOR27_85, GetC(r_2467, "f27", ref _ic[531])));
if (Truthy((f_2472 is var _t2475 && !Truthy(_t2475) ? _t2475 : GetC(res_2470, "surf", ref _ic[532])))) {
Set(res_2470, "_p27", ((V)(1D)));
Set(res_2470, "vb", ((V)("0 0 80 56")));
Set(res_2470, "svg", (GetK(MEMO_86, GetC(r_2467, "f27", ref _ic[533])) is var _t2476 && Truthy(_t2476) ? _t2476 : SetK(MEMO_86, GetC(r_2467, "f27", ref _ic[535]), InvokeC(RD_8, "svgDoc", ref _ic[534], ((V)("0 0 80 56")), Arr(), Call(f_2472, V.Undef)))));
Set(res_2470, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(G("encodeURIComponent"), V.Undef, GetC(res_2470, "svg", ref _ic[537]))).End())));
}
c_2473 = (GetC(r_2467, "c27", ref _ic[538]) is var _t2477 && !Truthy(_t2477) ? _t2477 : GetK(CEIL27_63, GetC(r_2467, "c27", ref _ic[539])));
if (Truthy((c_2473 is var _t2478 && !Truthy(_t2478) ? _t2478 : GetC(res_2470, "surf", ref _ic[540])))) {
V M_2479 = default;
Set(res_2470, "_p27", ((V)(1D)));
Set(res_2470, "vb", ((V)("0 0 80 56")));
M_2479 = (GetK(CMEMO_64, GetC(r_2467, "c27", ref _ic[541])) is var _t2488 && Truthy(_t2488) ? _t2488 : SetK(CMEMO_64, GetC(r_2467, "c27", ref _ic[548]), Call(Fn((V _arrowThis2486, int _argc2480, V _a2482, V _a2483, V _a2484, V _a2485, V[] _rest2481) => {
V G_2487 = default;
G_2487 = Call(mkV_45, V.Undef, GetC(CFRM_46, "room", ref _ic[542]));
return NewObj(2).Put("svg", InvokeC(RD_8, "svgDoc", ref _ic[544], ((V)("0 0 80 56")), Arr(), Call(cardOf27_69, V.Undef, GetC(r_2467, "c27", ref _ic[543])))).Put("room", InvokeC(RD_8, "svgDoc", ref _ic[547], ((V)(JsStrBuf.Begin().S("0 0 ").V(GetC(G_2487, "W", ref _ic[545])).S(" ").V(GetC(G_2487, "H", ref _ic[546])).End())), Arr(), Call(cDoc_54, V.Undef, G_2487, Call(c_2473, V.Undef, G_2487)))).V;
return default;
}, 0, "", true), V.Undef)));
Set(res_2470, "svg", GetC(M_2479, "svg", ref _ic[549]));
Set(res_2470, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(G("encodeURIComponent"), V.Undef, GetC(M_2479, "svg", ref _ic[551]))).End())));
Set(res_2470, "ceilRoom", GetC(M_2479, "room", ref _ic[552]));
Set(res_2470, "ceilBase", GetIdx(GetK(CB27_66, GetC(r_2467, "c27", ref _ic[553])), 0D));
Set(res_2470, "ceilTrim", GetIdx(GetK(CB27_66, GetC(r_2467, "c27", ref _ic[554])), 1D));
}
} catch (System.Exception _ex2489) {
V e_2490 = default;
e_2490 = Caught(_ex2489);
InvokeC(G("console"), "warn", ref _ic[556], ((V)("reno plus27")), GetC(r_2467, "id", ref _ic[555]), e_2490);
}
return res_2470;
return default;
}, 2, "", true));
WMEMO27_88 = NewObj(0).V;
{
V blot_2491 = default;
V outlet_2492 = default;
V BB_2493 = default;
V SURF12_2494 = default;
double BT_2495 = 0;
double SR_2496 = 0;
V memo_2497 = default;
V capB_2498 = default;
V scf_2499 = default;
V bandC_2500 = default;
V lblot_2501 = default;
V wrapX_2502 = default;
V kDry_2503 = default;
V kVinyl_2504 = default;
V kHerr_2505 = default;
V kCop_2506 = default;
V kQtz_2507 = default;
V draw27w_2508 = default;
{ V _t2509 = GetC(RD_8, "H12", ref _ic[557]);
if (_t2509.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2509));
{ V _t2510 = Get(_t2509, "blot");
blot_2491 = _t2510; }
{ V _t2511 = Get(_t2509, "outlet");
outlet_2492 = _t2511; }
{ V _t2512 = Get(_t2509, "BB");
BB_2493 = _t2512; }
{ V _t2513 = Get(_t2509, "SURF12");
SURF12_2494 = _t2513; } }
BT_2495 = 24D;
SR_2496 = 1.4142135623730951D;
memo_2497 = Fn((V _arrowThis2522, int _argc2514, V k_2520, V f_2521, V _a2518, V _a2519, V[] _rest2515) => {
return Fn((V _arrowThis2529, int _argc2523, V _a2525, V _a2526, V _a2527, V _a2528, V[] _rest2524) => {
return (GetK(WMEMO27_88, k_2520) is var _t2530 && Truthy(_t2530) ? _t2530 : SetK(WMEMO27_88, k_2520, Call(f_2521, V.Undef)));
}, 0, "", true);
}, 2, "", true);
capB_2498 = Fn((V _arrowThis2539, int _argc2531, V col_2537, V h_2538, V _a2535, V _a2536, V[] _rest2532) => {
double t_2540 = 0;
t_2540 = (ToNum(BB_2493) - ToNum(h_2538));
return ((V)(string.Concat("<rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((t_2540 - 0.9))))), "\" width=\"80\" height=\"0.9\" fill=\"#000000\" opacity=\"0.14\" filter=\"url(#wb1)\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)(t_2540)))), "\" width=\"80\" height=\"", ToStr(Call(f1_16, V.Undef, h_2538)), "\" fill=\"", ToStr(col_2537), "\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)(t_2540)))), "\" width=\"80\" height=\"0.35\" fill=\"", ToStr(Call(shade_10, V.Undef, col_2537, ((V)(1.14)))), "\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((t_2540 + 0.55))))), "\" width=\"80\" height=\"0.2\" fill=\"", ToStr(Call(shade_10, V.Undef, col_2537, ((V)(0.8)))), "\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(BB_2493) - 0.25))))), "\" width=\"80\" height=\"0.25\" fill=\"", ToStr(Call(shade_10, V.Undef, col_2537, ((V)(0.86)))), "\"/>")));
return default;
}, 2, "", true);
scf_2499 = Fn((V _arrowThis2551, int _argc2541, V seed_2547, V n_2548, V a_2549, V b_2550, V[] _rest2542) => {
V R_2552 = default;
R_2552 = Call(rng_13, V.Undef, seed_2547);
return InvokeC(Call(rep_18, V.Undef, n_2548, Fn((V _arrowThis2559, int _argc2553, V _a2555, V _a2556, V _a2557, V _a2558, V[] _rest2554) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_2552, V.Undef)) * 78D))))), " ", ToStr(Call(f1_16, V.Undef, Add(Add(BB_2493, ((V)(0.5))), ((V)((ToNum(Call(R_2552, V.Undef)) * 1.6)))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((0.6 + (ToNum(Call(R_2552, V.Undef)) * 1.6)))))), "\" stroke=\"", ToStr((LtN(Call(R_2552, V.Undef), 0.5) ? a_2549 : b_2550)), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.12 + (ToNum(Call(R_2552, V.Undef)) * 0.16)))))), "\" stroke-linecap=\"round\" opacity=\"0.6\"/>")));
}, 0, "", true)), "join", ref _ic[558], ((V)("")));
return default;
}, 4, "", true);
bandC_2500 = Fn((V _arrowThis2567, int _argc2560, V id_2566, V _a2563, V _a2564, V _a2565, V[] _rest2561) => {
return ((V)(string.Concat("<clipPath id=\"", ToStr(id_2566), "\"><rect y=\"", NumStr(BT_2495), "\" width=\"80\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(BB_2493) - BT_2495))))), "\"/></clipPath>")));
}, 1, "", true);
lblot_2501 = Fn((V _arrowThis2581, int _argc2568, V seed_2574, V n_2575, V cols_2576, V op_2577, V[] _rest2569) => {
V R_2582 = default;
JsStrBuf o_2583 = null;
V sz_2578 = default;
V y0_2579 = default;
V y1_2580 = default;
sz_2578 = (_argc2568 > 4 ? _rest2569[0] : V.Undef);
y0_2579 = (_argc2568 > 5 ? _rest2569[1] : V.Undef);
y1_2580 = (_argc2568 > 6 ? _rest2569[2] : V.Undef);
R_2582 = Call(rng_13, V.Undef, seed_2574);
o_2583 = new JsStrBuf("<g filter=\"url(#wb2)\">");
Call(rep_18, V.Undef, n_2575, Fn((V _arrowThis2591, int _argc2584, V i_2590, V _a2587, V _a2588, V _a2589, V[] _rest2585) => {
double x_2592 = 0;
V y_2593 = default;
double rx_2594 = 0;
double ry_2595 = 0;
x_2592 = (ToNum(Call(R_2582, V.Undef)) * 80D);
y_2593 = Add(y0_2579, ((V)((ToNum(Call(R_2582, V.Undef)) * (ToNum(y1_2580) - ToNum(y0_2579))))));
rx_2594 = (ToNum(sz_2578) * (0.6 + (ToNum(Call(R_2582, V.Undef)) * 0.9)));
ry_2595 = (rx_2594 * (0.5 + (ToNum(Call(R_2582, V.Undef)) * 0.3)));
InvokeC(Arr(((V)((-80D))), ((V)(0D)), ((V)(80D))), "forEach", ref _ic[560], Fn((V _arrowThis2603, int _argc2596, V dx_2602, V _a2599, V _a2600, V _a2601, V[] _rest2597) => {
V cx_2604 = default;
cx_2604 = Add(((V)(x_2592)), dx_2602);
if ((LtN(Add(cx_2604, ((V)(rx_2594))), (-3D)) || ((ToNum(cx_2604) - rx_2594) > 83D))) {
return default;
}
o_2583.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, cx_2604)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y_2593)), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)(rx_2594)))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)(ry_2595)))), "\" fill=\"", ToStr(GetIdx(cols_2576, (ToNum(i_2590) % ToNum(GetC(cols_2576, "length", ref _ic[559]))))), "\" opacity=\"", ToStr(op_2577), "\"/>"));
return default;
}, 1, "", true));
return default;
}, 1, "", true));
return ((V)(string.Concat(o_2583.Str, "</g>")));
return default;
}, 7, "", true);
wrapX_2502 = Fn((V _arrowThis2614, int _argc2605, V x_2611, V w_2612, V f_2613, V _a2610, V[] _rest2606) => {
return InvokeC(InvokeC(InvokeC(Arr(((V)((-80D))), ((V)(0D)), ((V)(80D))), "filter", ref _ic[561], Fn((V _arrowThis2630, int _argc2623, V dx_2629, V _a2626, V _a2627, V _a2628, V[] _rest2624) => {
return ((GtN(Add(Add(x_2611, dx_2629), w_2612), (-1D)) && ((ToNum(Add(x_2611, dx_2629)) - ToNum(w_2612)) < 81D)) ? V.True : V.False);
}, 1, "", true)), "map", ref _ic[562], Fn((V _arrowThis2622, int _argc2615, V dx_2621, V _a2618, V _a2619, V _a2620, V[] _rest2616) => {
return Call(f_2613, V.Undef, Add(x_2611, dx_2621));
}, 1, "", true)), "join", ref _ic[563], ((V)("")));
}, 3, "", true);
kDry_2503 = Call(memo_2497, V.Undef, ((V)("k01")), Fn((V _arrowThis2637, int _argc2631, V _a2633, V _a2634, V _a2635, V _a2636, V[] _rest2632) => {
V R_2638 = default;
JsStrBuf s_2639 = null;
V sup_2640 = default;
V SP_2641 = default;
V run_2642 = default;
V board_2643 = default;
R_2638 = Call(rng_13, V.Undef, ((V)("kd01")));
s_2639 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#dcd2bd\"/>").V(Call(blot_2491, V.Undef, ((V)("kd01")), ((V)(32D)), Arr(((V)("#e3dac7")), ((V)("#d2c7b0")), ((V)("#d8cdb7"))), ((V)(0.4)), ((V)(3D)))).End());
InvokeC(Arr(((V)(0D)), ((V)(40D)), ((V)(80D))), "forEach", ref _ic[564], Fn((V _arrowThis2651, int _argc2644, V x_2650, V _a2647, V _a2648, V _a2649, V[] _rest2645) => {
return ((V)(s_2639.S(string.Concat("<rect x=\"", NumStr((ToNum(x_2650) - 2.6)), "\" width=\"5.2\" height=\"56\" fill=\"#e7dfcd\" opacity=\"0.6\" filter=\"url(#wb2)\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_2650) - 1.05))))), " 0V56M", ToStr(Call(f1_16, V.Undef, Add(x_2650, ((V)(1.05))))), " 0V56\" stroke=\"#bdb197\" stroke-width=\"0.1\" opacity=\"0.55\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, Add(x_2650, ((V)(0.2))))), " 0V56\" stroke=\"#c9bea6\" stroke-width=\"0.08\" opacity=\"0.5\"/>")).Str));
}, 1, "", true));
s_2639.S("<rect y=\"26.4\" width=\"80\" height=\"4.2\" fill=\"#e7dfcd\" opacity=\"0.5\" filter=\"url(#wb2)\"/><path d=\"M0 27.6H80M0 29.4H80\" stroke=\"#bdb197\" stroke-width=\"0.08\" opacity=\"0.45\"/>");
{
double x_2652 = 0;
x_2652 = 4D;
while (true) {
if (!((x_2652 < 80D))) break;
{
double y_2654 = 0;
y_2654 = 4D;
while (true) {
if (!((y_2654 < 52D))) break;
double px_2656 = 0;
double py_2657 = 0;
if (LtN(Call(R_2638, V.Undef), 0.3)) {
goto _cont2655;
}
px_2656 = (x_2652 + ((ToNum(Call(R_2638, V.Undef)) - 0.5) * 0.6));
py_2657 = (y_2654 + ((ToNum(Call(R_2638, V.Undef)) - 0.5) * 0.6));
s_2639.S(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)(px_2656)))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(py_2657)))), "\" r=\"0.34\" fill=\"#cbbfa6\"/><circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((px_2656 - 0.08))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((py_2657 - 0.1))))), "\" r=\"0.19\" fill=\"#efe8da\"/>")).S((LtN(Call(R_2638, V.Undef), 0.15) ? string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)(px_2656)))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(py_2657)))), "\" r=\"0.62\" fill=\"none\" stroke=\"#a99c82\" stroke-width=\"0.08\" opacity=\"0.7\"/>") : ""));
_cont2655: ;
y_2654 = (y_2654 + 6D);
}
}
x_2652 = (x_2652 + 8D);
}
}
s_2639.S("<path d=\"M10.6 17.4Q12.4 15.8 15.6 16.6Q17.6 17.8 16.8 20.4Q15.4 22.4 12.2 21.8Q10 20.6 10.6 17.4Z\" fill=\"#e8e1d2\" opacity=\"0.75\"/><path d=\"M11.6 18.2q1.6 -1 3.4 -0.2M11.4 19.8q2 -0.8 4.6 0.2M12.4 21q1.4 -0.4 3 0\" stroke=\"#d9d0bd\" stroke-width=\"0.14\" fill=\"none\"/><path d=\"M10.6 17.4Q12.4 15.8 15.6 16.6\" stroke=\"#ffffff\" stroke-width=\"0.16\" fill=\"none\" opacity=\"0.8\"/>");
s_2639.S("<path d=\"M70.4 0L71 2.2L70.6 3.6L71.8 5.4L71.4 7.2L72.6 9.4\" stroke=\"#8f826a\" stroke-width=\"0.16\" fill=\"none\" stroke-linejoin=\"bevel\"/><path d=\"M70.6 0.2L71.2 2.3L70.8 3.7L72 5.5\" stroke=\"#ffffff\" stroke-width=\"0.08\" fill=\"none\" opacity=\"0.5\"/>");
InvokeC(Arr(Arr(((V)(24.6)), ((V)(12.2))), Arr(((V)(55.2)), ((V)(9.8))), Arr(((V)(57.1)), ((V)(10.1)))), "forEach", ref _ic[565], Fn((V _arrowThis2669, int _argc2658, V _a2660, V _a2661, V _a2662, V _a2663, V[] _rest2659) => {
V x_2666 = default;
V y_2668 = default;
{ V _t2664 = ListOf(_a2660);
{ V _t2665 = GetIdx(_t2664, 0D);
x_2666 = _t2665; }
{ V _t2667 = GetIdx(_t2664, 1D);
y_2668 = _t2667; }
}
return ((V)(s_2639.S(string.Concat("<circle cx=\"", ToStr(x_2666), "\" cy=\"", ToStr(y_2668), "\" r=\"0.2\" fill=\"#5a4c38\"/><circle cx=\"", ToStr(Add(x_2666, ((V)(0.07)))), "\" cy=\"", ToStr(Add(y_2668, ((V)(0.07)))), "\" r=\"0.27\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.06\" opacity=\"0.6\"/>")).Str));
}, 1, "", true));
sup_2640 = ((V)(string.Concat(s_2639.Str, "<rect width=\"80\" height=\"56\" fill=\"url(#kdy)\"/>")));
s_2639.S("<rect width=\"80\" height=\"56\" fill=\"url(#kdy)\"/>");
s_2639.V(Add(Call(lblot_2501, V.Undef, ((V)("kdg")), ((V)(22D)), Arr(((V)("#b89048")), ((V)("#a07a38")), ((V)("#c49d58"))), ((V)(0.16)), ((V)(5D)), ((V)(22D)), ((V)(42D))), Call(lblot_2501, V.Undef, ((V)("kdg2")), ((V)(10D)), Arr(((V)("#94702f")), ((V)("#7a5a26"))), ((V)(0.14)), ((V)(3.4)), ((V)(28D)), ((V)(40D)))));
SP_2641 = Arr(((V)("#9a7434")), ((V)("#a8823e")), ((V)("#7a5a26")), ((V)("#b89250")), ((V)("#6a4c20")));
s_2639.V(InvokeC(Call(rep_18, V.Undef, ((V)(260D)), Fn((V _arrowThis2676, int _argc2670, V _a2672, V _a2673, V _a2674, V _a2675, V[] _rest2671) => {
double x_2677 = 0;
double y_2678 = 0;
double r_2679 = 0;
V op_2680 = default;
x_2677 = (ToNum(Call(R_2638, V.Undef)) * 80D);
y_2678 = (32D + ((ToNum(Add(Add(Call(R_2638, V.Undef), Call(R_2638, V.Undef)), Call(R_2638, V.Undef))) - 1.5) * 9D));
r_2679 = (0.06 + ((ToNum(Call(R_2638, V.Undef)) * ToNum(Call(R_2638, V.Undef))) * 0.5));
op_2680 = Call(f1_16, V.Undef, ((V)((0.25 + (ToNum(Call(R_2638, V.Undef)) * 0.45)))));
return Call(wrapX_2502, V.Undef, ((V)(x_2677)), ((V)(r_2679)), Fn((V _arrowThis2688, int _argc2681, V x_2687, V _a2684, V _a2685, V _a2686, V[] _rest2682) => {
return ((V)(string.Concat(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, x_2687)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(y_2678)))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)(r_2679)))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((r_2679 * (0.8 + (ToNum(Call(R_2638, V.Undef)) * 0.4))))))), "\" fill=\"", ToStr(GetIdx(SP_2641, System.Math.Floor((ToNum(Call(R_2638, V.Undef)) * 5D)))), "\" opacity=\"", ToStr(op_2680), "\"/>"), ((r_2679 > 0.28) ? string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_2687) - (r_2679 * 0.3)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((y_2678 - (r_2679 * 0.35)))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((r_2679 * 0.32))))), "\" fill=\"#fff6dc\" opacity=\"0.55\"/>") : ""))));
}, 1, "", true));
return default;
}, 0, "", true)), "join", ref _ic[566], ((V)(""))));
run_2642 = Fn((V _arrowThis2700, int _argc2689, V x_2695, V y0_2696, V l_2697, V w_2698, V[] _rest2690) => {
V c_2699 = default;
c_2699 = (_argc2689 > 4 ? _rest2690[0] : V.Undef);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_2695) - (ToNum(w_2698) / 2D)))))), " ", ToStr(y0_2696), "V", ToStr(Call(f1_16, V.Undef, Add(y0_2696, l_2697))), "a", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(w_2698) / 2D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(w_2698) * 0.7))))), " 0 0 0 ", ToStr(Call(f1_16, V.Undef, w_2698)), " 0V", ToStr(y0_2696), "Z\" fill=\"", ToStr(c_2699), "\" opacity=\"0.5\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_2695) - (ToNum(w_2698) * 0.18)))))), " ", ToStr(Call(f1_16, V.Undef, Add(y0_2696, ((V)(0.3))))), "V", ToStr(Call(f1_16, V.Undef, Add(y0_2696, l_2697))), "\" stroke=\"#fff2cc\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(w_2698) * 0.18))))), "\" opacity=\"0.5\"/>")));
}, 5, "", true);
InvokeC(Arr(Arr(((V)(6.4)), ((V)(31D)), ((V)(3.2)), ((V)(0.3))), Arr(((V)(19.2)), ((V)(29.6)), ((V)(5.2)), ((V)(0.4))), Arr(((V)(35.2)), ((V)(31.6)), ((V)(6.8)), ((V)(0.5))), Arr(((V)(38.6)), ((V)(30.4)), ((V)(2.6)), ((V)(0.28))), Arr(((V)(47D)), ((V)(28.6)), ((V)(9.6)), ((V)(0.5))), Arr(((V)(58.6)), ((V)(32.2)), ((V)(3.6)), ((V)(0.32))), Arr(((V)(71.8)), ((V)(30D)), ((V)(4.6)), ((V)(0.38)))), "forEach", ref _ic[567], Fn((V _arrowThis2717, int _argc2701, V _a2703, V i_2707, V _a2705, V _a2706, V[] _rest2702) => {
V x_2710 = default;
V y_2712 = default;
V l_2714 = default;
V w_2716 = default;
{ V _t2708 = ListOf(_a2703);
{ V _t2709 = GetIdx(_t2708, 0D);
x_2710 = _t2709; }
{ V _t2711 = GetIdx(_t2708, 1D);
y_2712 = _t2711; }
{ V _t2713 = GetIdx(_t2708, 2D);
l_2714 = _t2713; }
{ V _t2715 = GetIdx(_t2708, 3D);
w_2716 = _t2715; }
}
return ((V)(s_2639.V(Call(run_2642, V.Undef, x_2710, y_2712, l_2714, w_2716, GetIdx(SP_2641, (ToNum(i_2707) % 5D)))).Str));
}, 2, "", true));
s_2639.S(string.Concat("<g opacity=\"0\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0;0.8;0.8;0")), ((V)(11D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.15;0.85;1\"")))), "<ellipse cx=\"47\" cy=\"38.9\" rx=\"0.36\" ry=\"0.48\" fill=\"#8a6428\">", ToStr(Call(an_14, V.Undef, ((V)("cy")), ((V)("38.7;39.3;39.3;45")), ((V)(11D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.6;0.82;1\" calcMode=\"spline\" keySplines=\"0.4 0 0.6 1;0 0 1 1;0.6 0 1 1\"")))), ToStr(Call(an_14, V.Undef, ((V)("ry")), ((V)("0.3;0.62;0.62;0.42")), ((V)(11D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.6;0.82;1\"")))), "</ellipse></g>"));
s_2639.S("<g filter=\"url(#wb2)\"><ellipse cx=\"27\" cy=\"40.6\" rx=\"3.6\" ry=\"2.4\" fill=\"#2a2018\" opacity=\"0.32\"/><ellipse cx=\"26.4\" cy=\"38.6\" rx=\"2\" ry=\"3.4\" fill=\"#2a2018\" opacity=\"0.2\"/></g><path d=\"M25 41.4q1.6 -2.4 1.2 -5.2q1.4 2.6 1 5.4\" stroke=\"#3a2c1e\" stroke-width=\"0.14\" fill=\"none\" opacity=\"0.4\"/>");
s_2639.V(Call(outlet_2492, V.Undef, ((V)(61.6)), ((V)(44.4)), ((V)("#e8e0cc")), ((V)("#5a5244")))).S("<rect x=\"61.6\" y=\"44.4\" width=\"1.5\" height=\"2.3\" rx=\"0.22\" fill=\"#9a7434\" opacity=\"0.3\"/><path d=\"M62.2 44.5l0.5 0.8l-0.3 0.5\" stroke=\"#8a806c\" stroke-width=\"0.07\" fill=\"none\"/><circle cx=\"62.35\" cy=\"45.55\" r=\"0.08\" fill=\"#c8c0ac\"/>");
board_2643 = ((V)("#7e6e58"));
return NewObj(6).Put("mat", ((V)(s_2639.Str))).Put("sup", sup_2640).Put("smat", Add(sup_2640, Call(outlet_2492, V.Undef, ((V)(61.6)), ((V)(44.4)), ((V)("#e8e0cc")), ((V)("#5a5244"))))).Put("board", board_2643).Put("defs", ((V)("<linearGradient id=\"kdy\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c49d52\" stop-opacity=\"0.26\"/><stop offset=\"0.5\" stop-color=\"#c49d52\" stop-opacity=\"0.06\"/><stop offset=\"1\" stop-color=\"#c49d52\" stop-opacity=\"0\"/></linearGradient>"))).Put("ro", NewObj(3).Put("top", ((V)(0.05))).Put("ao", ((V)(0.17))).Put("board", ((V)(JsStrBuf.Begin().S(string.Concat("<rect y=\"", ToStr(BB_2493), "\" width=\"80\" height=\"0.55\" fill=\"", ToStr(Call(shade_10, V.Undef, board_2643, ((V)(1.25)))), "\"/>")).S("<path d=\"M18.2 53.6Q20.6 52.8 23.4 53.6Z\" fill=\"#9c8a6e\"/><path d=\"M18.2 53.6Q20.6 52.9 23.4 53.6\" stroke=\"#5a4c38\" stroke-width=\"0.1\" fill=\"none\"/><rect x=\"18.4\" y=\"53.6\" width=\"4.8\" height=\"0.4\" fill=\"#2a2018\" opacity=\"0.35\" filter=\"url(#wb1)\"/>").V(Call(scf_2499, V.Undef, ((V)("kdb")), ((V)(22D)), ((V)("#4e4232")), ((V)("#a8977a")))).S(string.Concat("<rect y=\"", ToStr(Call(f1_16, V.Undef, Add(BB_2493, ((V)(0.9))))), "\" width=\"80\" height=\"0.3\" fill=\"#9a7434\" opacity=\"0.35\"/>")).End()))).V).V;
return default;
}, 0, "", true));
kVinyl_2504 = Call(memo_2497, V.Undef, ((V)("k21")), Fn((V _arrowThis2724, int _argc2718, V _a2720, V _a2721, V _a2722, V _a2723, V[] _rest2719) => {
V R_2725 = default;
V PT_2726 = default;
JsStrBuf up_2727 = null;
V s_2728 = default;
JsStrBuf b_2729 = null;
V OFF_2730 = default;
V board_2731 = default;
R_2725 = Call(rng_13, V.Undef, ((V)("kv21")));
PT_2726 = ((V)("#f1ede3"));
up_2727 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#d3e6d8\"/>").V(Call(blot_2491, V.Undef, ((V)("kv21")), ((V)(26D)), Arr(((V)("#dcecdf")), ((V)("#c8dccd")), ((V)("#d6e8da"))), ((V)(0.4)), ((V)(3D)))).End());
{
double i_2732 = 0;
i_2732 = 0D;
while (true) {
if (!((i_2732 < 40D))) break;
up_2727.S(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, Add(((V)((i_2732 * 2D))), Call(R_2725, V.Undef)))), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1D + (ToNum(Call(R_2725, V.Undef)) * 2D)))))), "\" height=\"56\" fill=\"", (LtN(Call(R_2725, V.Undef), 0.5) ? "#ffffff" : "#9ab8a2"), "\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.03 + (ToNum(Call(R_2725, V.Undef)) * 0.04)))))), "\"/>"));
i_2732++;
}
}
up_2727.V(InvokeC(Call(rep_18, V.Undef, ((V)(70D)), Fn((V _arrowThis2740, int _argc2734, V _a2736, V _a2737, V _a2738, V _a2739, V[] _rest2735) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_2725, V.Undef)) * 80D))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_2725, V.Undef)) * 56D))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.1 + (ToNum(Call(R_2725, V.Undef)) * 0.12)))))), "\" fill=\"#b6cfbd\" opacity=\"0.5\"/>")));
}, 0, "", true)), "join", ref _ic[568], ((V)(""))));
s_2728 = ((V)(up_2727.Str));
b_2729 = new JsStrBuf("");
OFF_2730 = Arr(((V)(0D)), ((V)(0.42)), ((V)((-0.26))), ((V)(0.18)));
InvokeC(OFF_2730, "forEach", ref _ic[569], Fn((V _arrowThis2749, int _argc2741, V o_2747, V i_2748, V _a2745, V _a2746, V[] _rest2742) => {
return ((V)(b_2729.S(string.Concat("<g transform=\"translate(0 ", ToStr(o_2747), ")\"><rect x=\"", NumStr((ToNum(i_2748) * 20D)), "\" y=\"", NumStr((BT_2495 - 1D)), "\" width=\"20\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(BB_2493) - BT_2495) + 2D))))), "\" fill=\"url(#kvp)\"/></g>")).Str));
}, 2, "", true));
b_2729.S("<rect y=\"").N(BT_2495).S("\" width=\"80\" height=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(BB_2493) - BT_2495))))).S("\" fill=\"url(#kvs)\"/>");
InvokeC(Arr(((V)(0D)), ((V)(20D)), ((V)(40D)), ((V)(60D)), ((V)(80D))), "forEach", ref _ic[570], Fn((V _arrowThis2758, int _argc2750, V x_2756, V i_2757, V _a2754, V _a2755, V[] _rest2751) => {
return ((V)(b_2729.S(string.Concat("<path d=\"M", ToStr(x_2756), " ", NumStr(BT_2495), "V", ToStr(BB_2493), "\" stroke=\"#8f8a7e\" stroke-width=\"0.16\" opacity=\"0.7\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, Add(x_2756, ((V)(0.14))))), " ", NumStr(BT_2495), "V", ToStr(BB_2493), "\" stroke=\"#ffffff\" stroke-width=\"0.12\" opacity=\"0.8\"/>")).S((SEqN(i_2757, 2D) ? string.Concat("<rect x=\"", NumStr((ToNum(x_2756) - 0.12)), "\" y=\"", NumStr(BT_2495), "\" width=\"0.24\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(BB_2493) - BT_2495))))), "\" fill=\"#d3e6d8\"/>") : "")).Str));
}, 2, "", true));
InvokeC(Arr(Arr(((V)(12.6)), ((V)(33.4)), ((V)(1.3))), Arr(((V)(50.2)), ((V)(41.8)), ((V)(0.9))), Arr(((V)(27.4)), ((V)(46.6)), ((V)(1.1))), Arr(((V)(69D)), ((V)(30.2)), ((V)(0.8)))), "forEach", ref _ic[571], Fn((V _arrowThis2772, int _argc2759, V _a2761, V _a2762, V _a2763, V _a2764, V[] _rest2760) => {
V x_2767 = default;
V y_2769 = default;
V r_2771 = default;
{ V _t2765 = ListOf(_a2761);
{ V _t2766 = GetIdx(_t2765, 0D);
x_2767 = _t2766; }
{ V _t2768 = GetIdx(_t2765, 1D);
y_2769 = _t2768; }
{ V _t2770 = GetIdx(_t2765, 2D);
r_2771 = _t2770; }
}
return ((V)(b_2729.S(string.Concat("<ellipse cx=\"", ToStr(x_2767), "\" cy=\"", ToStr(Call(f1_16, V.Undef, Add(y_2769, ((V)((ToNum(r_2771) * 0.25)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_2771) * 1.1))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_2771) * 0.75))))), "\" fill=\"#000000\" opacity=\"0.08\" filter=\"url(#wb1)\"/><ellipse cx=\"", ToStr(x_2767), "\" cy=\"", ToStr(y_2769), "\" rx=\"", ToStr(r_2771), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_2771) * 0.7))))), "\" fill=\"url(#kvb)\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_2767) - (ToNum(r_2771) * 0.6)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(y_2769) - (ToNum(r_2771) * 0.2)))))), "q", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_2771) * 0.4))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(r_2771)) * 0.45))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_2771) * 0.9))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(r_2771)) * 0.35))))), "\" stroke=\"#ffffff\" stroke-width=\"0.16\" fill=\"none\" opacity=\"0.85\"/>")).Str));
}, 1, "", true));
b_2729.S("<path d=\"M58.6 43.6L61.9 43.4L62.1 47.3L58.5 47.5Z\" fill=\"#d3e6d8\"/><path d=\"M58.6 43.6L60.2 43.5L61.9 43.4L62 45.2L62.1 47.3L60.4 47.4L58.5 47.5L58.6 45.6Z\" fill=\"none\" stroke=\"#8f8a7e\" stroke-width=\"0.1\"/>").V(Call(outlet_2492, V.Undef, ((V)(59.5)), ((V)(44.2)), ((V)("#f4f1e8")), ((V)("#5a5850"))));
b_2729.S("<ellipse cx=\"33\" cy=\"38\" rx=\"0.9\" ry=\"1.2\" fill=\"#c8b48a\" opacity=\"0.18\"/>");
b_2729.S("<path d=\"M40.12 24L45.4 24L40.12 30.2Z\" fill=\"#e8deb4\"/><path d=\"M40.6 24.6l3 0.3M40.6 25.8l2.2 0.6M40.5 27.2l1.4 0.4\" stroke=\"#cdbf8a\" stroke-width=\"0.1\" opacity=\"0.8\"/>").S(string.Concat("<g>", ToStr(Call(at_47, V.Undef, ((V)("rotate")), ((V)("0 40.2 24.4;-4 40.2 24.4;1 40.2 24.4;0 40.2 24.4")), ((V)(6.5)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(3D))))), "<path d=\"M45.4 24Q43.4 27.6 40.12 30.2Q42.6 30.4 44.6 29.2Q46.6 27 45.4 24Z\" fill=\"#000000\" opacity=\"0.18\" filter=\"url(#wb1)\"/><path d=\"M45.4 24Q43.4 27.6 40.12 30.2Q42 29.6 43.6 28.4Q45.6 26.6 45.4 24Z\" fill=\"#faf8f2\"/><path d=\"M45.4 24Q43.4 27.6 40.12 30.2\" stroke=\"#b8b2a4\" stroke-width=\"0.12\" fill=\"none\"/><path d=\"M44.6 25.6Q43.4 27.6 41.6 29.2\" stroke=\"#e0dbd0\" stroke-width=\"0.25\" fill=\"none\"/></g>"));
s_2728 = ((V)(JsStrBuf.Begin().V(s_2728).S(string.Concat("<g clip-path=\"url(#kvc)\">", b_2729.Str, "</g>")).End()));
s_2728 = ((V)(JsStrBuf.Begin().V(s_2728).S(string.Concat("<rect y=\"", NumStr(BT_2495), "\" width=\"80\" height=\"0.9\" fill=\"#000000\" opacity=\"0.12\" filter=\"url(#wb1)\"/><rect y=\"", NumStr((BT_2495 - 0.8)), "\" width=\"80\" height=\"0.9\" fill=\"#f6f4ee\"/><rect y=\"", NumStr((BT_2495 - 0.8)), "\" width=\"80\" height=\"0.25\" fill=\"#ffffff\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((BT_2495 - 0.05))))), "\" width=\"80\" height=\"0.15\" fill=\"#b9b4a8\"/>")).End()));
board_2731 = ((V)("#b5262c"));
return NewObj(6).Put("mat", s_2728).Put("sup", ((V)(up_2727.Str))).Put("smat", ((V)(up_2727.Str))).Put("board", board_2731).Put("defs", ((V)(JsStrBuf.Begin().V(Call(bandC_2500, V.Undef, ((V)("kvc")))).S("<pattern id=\"kvp\" width=\"4\" height=\"4\" patternUnits=\"userSpaceOnUse\"><rect width=\"4\" height=\"4\" fill=\"#bdb8ac\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)(0.11)), ((V)(0.11)), ((V)(3.78))), Arr(((V)((-1.89))), ((V)(2.11)), ((V)(3.78))), Arr(((V)(2.11)), ((V)(2.11)), ((V)(3.78)))), "map", ref _ic[572], Fn((V _arrowThis2786, int _argc2773, V _a2775, V _a2776, V _a2777, V _a2778, V[] _rest2774) => {
V x_2781 = default;
V y_2783 = default;
V w_2785 = default;
{ V _t2779 = ListOf(_a2775);
{ V _t2780 = GetIdx(_t2779, 0D);
x_2781 = _t2780; }
{ V _t2782 = GetIdx(_t2779, 1D);
y_2783 = _t2782; }
{ V _t2784 = GetIdx(_t2779, 2D);
w_2785 = _t2784; }
}
return ((V)(string.Concat("<rect x=\"", ToStr(x_2781), "\" y=\"", ToStr(y_2783), "\" width=\"", ToStr(w_2785), "\" height=\"1.78\" fill=\"", ToStr(PT_2726), "\"/><rect x=\"", ToStr(x_2781), "\" y=\"", ToStr(y_2783), "\" width=\"", ToStr(w_2785), "\" height=\"0.18\" fill=\"#ffffff\" opacity=\"0.8\"/><rect x=\"", ToStr(x_2781), "\" y=\"", ToStr(Call(f1_16, V.Undef, Add(y_2783, ((V)(1.56))))), "\" width=\"", ToStr(w_2785), "\" height=\"0.22\" fill=\"#cfcabd\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, Add(x_2781, ((V)(0.6))))), " ", ToStr(Call(f1_16, V.Undef, Add(y_2783, ((V)(1.2))))), "l0.9 -0.8M", ToStr(Call(f1_16, V.Undef, Add(x_2781, ((V)(1.1))))), " ", ToStr(Call(f1_16, V.Undef, Add(y_2783, ((V)(1.3))))), "l0.5 -0.45\" stroke=\"#ffffff\" stroke-width=\"0.16\" opacity=\"0.9\"/>")));
}, 1, "", true)), "join", ref _ic[573], ((V)("")))).S("</pattern>").S("<linearGradient id=\"kvs\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0.4\"><stop offset=\"0.15\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.3\" stop-color=\"#ffffff\" stop-opacity=\"0.16\"/><stop offset=\"0.45\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.7\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.8\" stop-color=\"#ffffff\" stop-opacity=\"0.1\"/><stop offset=\"0.9\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"kvb\" cx=\"40%\" cy=\"35%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.7\"/><stop offset=\"0.6\" stop-color=\"#f1ede3\" stop-opacity=\"0.2\"/><stop offset=\"1\" stop-color=\"#8f8a7e\" stop-opacity=\"0.35\"/></radialGradient>").End()))).Put("ro", NewObj(3).Put("top", ((V)(0.06))).Put("ao", ((V)(0.12))).Put("board", ((V)(JsStrBuf.Begin().S(string.Concat("<rect y=\"", ToStr(BB_2493), "\" width=\"80\" height=\"0.5\" fill=\"#e0545a\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, Add(BB_2493, ((V)(0.7))))), "\" width=\"80\" height=\"0.2\" fill=\"#ffffff\" opacity=\"0.35\"/>")).V(Call(scf_2499, V.Undef, ((V)("kvb")), ((V)(12D)), ((V)("#5a1014")), ((V)("#e87a7e")))).End()))).V).V;
return default;
}, 0, "", true));
kHerr_2505 = Call(memo_2497, V.Undef, ((V)("k41")), Fn((V _arrowThis2793, int _argc2787, V _a2789, V _a2790, V _a2791, V _a2792, V[] _rest2788) => {
V R_2794 = default;
double sc_2795 = 0;
double g_2796 = 0;
V WH_2797 = default;
V up_2798 = default;
V s_2799 = default;
JsStrBuf b_2800 = null;
V rp_2801 = default;
V brick_2802 = default;
V board_2803 = default;
R_2794 = Call(rng_13, V.Undef, ((V)("kh41")));
sc_2795 = (80D / ((18D * 2D) * SR_2496));
g_2796 = 0.11;
WH_2797 = Arr(((V)("#fbfcfa")), ((V)("#f5f7f4")), ((V)("#eff2ef")), ((V)("#f8f9f6")), ((V)("#f2f4f1")));
up_2798 = ((V)(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#a9b698\"/>").V(Call(blot_2491, V.Undef, ((V)("kh41")), ((V)(30D)), Arr(((V)("#b3bfa3")), ((V)("#9fad8f")), ((V)("#aab798"))), ((V)(0.4)), ((V)(3.4)))).V(InvokeC(Call(rep_18, V.Undef, ((V)(60D)), Fn((V _arrowThis2810, int _argc2804, V _a2806, V _a2807, V _a2808, V _a2809, V[] _rest2805) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_2794, V.Undef)) * 80D))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_2794, V.Undef)) * 56D))))), "\" r=\"0.12\" fill=\"#c4cfb6\" opacity=\"0.5\"/>")));
}, 0, "", true)), "join", ref _ic[574], ((V)("")))).End()));
s_2799 = up_2798;
b_2800 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect y=\"").N(BT_2495).S("\" width=\"80\" height=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(BB_2493) - BT_2495))))).S("\" fill=\"#c9cdc6\"/>").End());
rp_2801 = Fn((V _arrowThis2821, int _argc2811, V x0_2817, V y0_2818, V x1_2819, V y1_2820, V[] _rest2812) => {
return InvokeC(Arr(Arr(Add(x0_2817, ((V)(g_2796))), Add(y0_2818, ((V)(g_2796)))), Arr(((V)((ToNum(x1_2819) - g_2796))), Add(y0_2818, ((V)(g_2796)))), Arr(((V)((ToNum(x1_2819) - g_2796))), ((V)((ToNum(y1_2820) - g_2796)))), Arr(Add(x0_2817, ((V)(g_2796))), ((V)((ToNum(y1_2820) - g_2796))))), "map", ref _ic[575], FnTup((V _arrowThis2833, int _argc2822, V _a2824, V _a2825, V _a2826, V _a2827, V[] _rest2823) => {
V x_2830 = default;
V y_2832 = default;
{ V _t2828 = ListOf(_a2824);
{ V _t2829 = GetIdx(_t2828, 0D);
x_2830 = _t2829; }
{ V _t2831 = GetIdx(_t2828, 1D);
y_2832 = _t2831; }
}
return new Tup(((V)((((ToNum(x_2830) - ToNum(y_2832)) / SR_2496) * sc_2795))), ((V)(((((ToNum(Add(x_2830, y_2832)) / SR_2496) * sc_2795) + BT_2495) - 4D))));
}, 1, "", true));
}, 4, "", true);
brick_2802 = Fn((V _arrowThis2841, int _argc2834, V Q_2840, V _a2837, V _a2838, V _a2839, V[] _rest2835) => {
V xs_2842 = default;
V ys_2843 = default;
V d_2844 = default;
V c_2845 = default;
xs_2842 = InvokeC(Q_2840, "map", ref _ic[576], Fn((V _arrowThis2853, int _argc2846, V p_2852, V _a2849, V _a2850, V _a2851, V[] _rest2847) => {
return GetIdx(p_2852, 0D);
}, 1, "", true));
ys_2843 = InvokeC(Q_2840, "map", ref _ic[577], Fn((V _arrowThis2861, int _argc2854, V p_2860, V _a2857, V _a2858, V _a2859, V[] _rest2855) => {
return GetIdx(p_2860, 1D);
}, 1, "", true));
if ((((LtN(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(xs_2842).V), (-0.5)) || GtN(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(xs_2842).V), 80.5)) || LtN(InvokeSpread(G("Math"), "max", new ArrBuilder().Spread(ys_2843).V), (BT_2495 - 0.5))) || Gt(InvokeSpread(G("Math"), "min", new ArrBuilder().Spread(ys_2843).V), Add(BB_2493, ((V)(0.5)))))) {
return ((V)(""));
}
d_2844 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Q_2840, "map", ref _ic[578], pt_30), "join", ref _ic[579], ((V)("L")))).S("Z").End()));
c_2845 = GetIdx(WH_2797, System.Math.Floor((ToNum(Call(R_2794, V.Undef)) * 5D)));
return ((V)(string.Concat("<path d=\"", ToStr(d_2844), "\" fill=\"", ToStr(c_2845), "\"/><path d=\"", ToStr(d_2844), "\" fill=\"url(#khg)\"/><path d=\"M", ToStr(Call(pt_30, V.Undef, GetIdx(Q_2840, 3D))), "L", ToStr(Call(pt_30, V.Undef, GetIdx(Q_2840, 0D))), "L", ToStr(Call(pt_30, V.Undef, GetIdx(Q_2840, 1D))), "\" stroke=\"#ffffff\" stroke-width=\"0.14\" fill=\"none\"/><path d=\"M", ToStr(Call(pt_30, V.Undef, GetIdx(Q_2840, 1D))), "L", ToStr(Call(pt_30, V.Undef, GetIdx(Q_2840, 2D))), "L", ToStr(Call(pt_30, V.Undef, GetIdx(Q_2840, 3D))), "\" stroke=\"#c2c7c0\" stroke-width=\"0.12\" fill=\"none\"/>")));
return default;
}, 1, "", true);
{
double k_2862 = 0;
k_2862 = (-3D);
while (true) {
if (!((k_2862 < 21D))) break;
{
double n_2864 = 0;
n_2864 = (-6D);
while (true) {
if (!((n_2864 < 26D))) break;
double ox_2866 = 0;
double oy_2867 = 0;
ox_2866 = (n_2864 + (2D * k_2862));
oy_2867 = (n_2864 - (2D * k_2862));
b_2800.V(Add(Call(brick_2802, V.Undef, Call(rp_2801, V.Undef, ((V)(ox_2866)), ((V)(oy_2867)), ((V)((ox_2866 + 2D))), ((V)((oy_2867 + 1D))))), Call(brick_2802, V.Undef, Call(rp_2801, V.Undef, ((V)((ox_2866 + 2D))), ((V)((oy_2867 - 1D))), ((V)((ox_2866 + 3D))), ((V)((oy_2867 + 1D)))))));
n_2864++;
}
}
k_2862++;
}
}
b_2800.S("<g filter=\"url(#wb2)\"><path d=\"M12 26L20 26L14 52L6 52Z\" fill=\"#ffffff\" opacity=\"0.2\"/><path d=\"M52 26L57 26L51 52L46 52Z\" fill=\"#ffffff\" opacity=\"0.14\"/></g>");
b_2800.S(string.Concat("<rect x=\"-30\" y=\"", NumStr(BT_2495), "\" width=\"14\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(BB_2493) - BT_2495))))), "\" fill=\"url(#khs)\" transform=\"skewX(-18)\">", ToStr(Call(an_14, V.Undef, ((V)("x")), ((V)("-30;110;110")), ((V)(15D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.45;1\"")))), "</rect>"));
b_2800.V(Call(outlet_2492, V.Undef, ((V)(65.4)), ((V)(44.2)), ((V)("#fbfbf8")), ((V)("#7a7e78"))));
s_2799 = ((V)(JsStrBuf.Begin().V(s_2799).S(string.Concat("<g clip-path=\"url(#khc)\">", b_2800.Str, "</g>")).End()));
s_2799 = ((V)(JsStrBuf.Begin().V(s_2799).S(string.Concat("<rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((BT_2495 + 0.4))))), "\" width=\"80\" height=\"0.8\" fill=\"#000000\" opacity=\"0.14\" filter=\"url(#wb1)\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((BT_2495 - 1D))))), "\" width=\"80\" height=\"1.3\" rx=\"0.6\" fill=\"url(#khb)\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((BT_2495 - 0.85))))), "\" width=\"80\" height=\"0.22\" fill=\"#ffffff\" opacity=\"0.9\"/>")).End()));
board_2803 = ((V)("#efeee8"));
return NewObj(6).Put("mat", s_2799).Put("sup", up_2798).Put("smat", up_2798).Put("board", board_2803).Put("defs", ((V)(JsStrBuf.Begin().V(Call(bandC_2500, V.Undef, ((V)("khc")))).S("<linearGradient id=\"khg\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.75\"/><stop offset=\"0.35\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.8\" stop-color=\"#9aa39c\" stop-opacity=\"0.08\"/><stop offset=\"1\" stop-color=\"#7d867f\" stop-opacity=\"0.2\"/></linearGradient>").S("<linearGradient id=\"khb\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\"/><stop offset=\"0.5\" stop-color=\"#f1f3ef\"/><stop offset=\"1\" stop-color=\"#c8cdc6\"/></linearGradient>").S("<linearGradient id=\"khs\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.3\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>").End()))).Put("ro", NewObj(3).Put("top", ((V)(0.07))).Put("ao", ((V)(0.12))).Put("board", Add(Call(capB_2498, V.Undef, board_2803, ((V)(1.1))), Call(scf_2499, V.Undef, ((V)("khb")), ((V)(6D)), ((V)("#c9c8c0")), ((V)("#ffffff"))))).V).V;
return default;
}, 0, "", true));
kCop_2506 = Call(memo_2497, V.Undef, ((V)("k61")), Fn((V _arrowThis2874, int _argc2868, V _a2870, V _a2871, V _a2872, V _a2873, V[] _rest2869) => {
V R_2875 = default;
JsStrBuf up_2876 = null;
V s_2877 = default;
JsStrBuf b_2878 = null;
JsStrBuf dk_2879 = null;
JsStrBuf lt_2880 = null;
V board_2881 = default;
R_2875 = Call(rng_13, V.Undef, ((V)("kc61")));
up_2876 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#e7dac2\"/>").V(Call(blot_2491, V.Undef, ((V)("kc61")), ((V)(30D)), Arr(((V)("#efe4d0")), ((V)("#dccdb2")), ((V)("#e9dcc4")), ((V)("#d6c5a6"))), ((V)(0.45)), ((V)(3.6)))).S("<g filter=\"url(#wb1)\">").End());
up_2876.V(InvokeC(Call(rep_18, V.Undef, ((V)(90D)), Fn((V _arrowThis2888, int _argc2882, V _a2884, V _a2885, V _a2886, V _a2887, V[] _rest2883) => {
double x_2889 = 0;
double y_2890 = 0;
double l_2891 = 0;
double h_2892 = 0;
double w_2893 = 0;
V lt_2894 = default;
x_2889 = ((ToNum(Call(R_2875, V.Undef)) * 84D) - 2D);
y_2890 = ((ToNum(Call(R_2875, V.Undef)) * 58D) - 1D);
l_2891 = (3D + (ToNum(Call(R_2875, V.Undef)) * 7D));
h_2892 = ((ToNum(Call(R_2875, V.Undef)) - 0.5) * 3D);
w_2893 = (0.6 + (ToNum(Call(R_2875, V.Undef)) * 1.8));
lt_2894 = (LtN(Call(R_2875, V.Undef), 0.55) ? V.True : V.False);
return Call(wrapX_2502, V.Undef, ((V)(x_2889)), ((V)(l_2891)), Fn((V _arrowThis2902, int _argc2895, V xx_2901, V _a2898, V _a2899, V _a2900, V[] _rest2896) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, xx_2901)), " ", ToStr(Call(f1_16, V.Undef, ((V)(y_2890)))), "q", ToStr(Call(f1_16, V.Undef, ((V)((l_2891 / 2D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(h_2892)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(l_2891)))), " ", ToStr(Call(f1_16, V.Undef, ((V)((h_2892 * 0.3))))), "\" stroke=\"", (Truthy(lt_2894) ? "#f8f1e4" : "#cdbb9a"), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)(w_2893)))), "\" stroke-linecap=\"round\" fill=\"none\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((Truthy(lt_2894) ? 0.35 : 0.22))))), "\"/>")));
}, 1, "", true));
return default;
}, 0, "", true)), "join", ref _ic[580], ((V)("")))).S("</g>");
up_2876.V(InvokeC(Call(rep_18, V.Undef, ((V)(40D)), Fn((V _arrowThis2909, int _argc2903, V _a2905, V _a2906, V _a2907, V _a2908, V[] _rest2904) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_2875, V.Undef)) * 80D))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_2875, V.Undef)) * 56D))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_2875, V.Undef)) * 0.9)))))), "\" ry=\"0.18\" fill=\"#ffffff\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.2 + (ToNum(Call(R_2875, V.Undef)) * 0.3)))))), "\"/>")));
}, 0, "", true)), "join", ref _ic[581], ((V)(""))));
s_2877 = ((V)(up_2876.Str));
b_2878 = new JsStrBuf(JsStrBuf.Begin().S(string.Concat("<rect y=\"", NumStr(BT_2495), "\" width=\"80\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(BB_2493) - BT_2495))))), "\" fill=\"url(#kcb)\"/>")).V(Call(lblot_2501, V.Undef, ((V)("kc61b")), ((V)(26D)), Arr(((V)("#d8996c")), ((V)("#93502e")), ((V)("#e8b07e")), ((V)("#7a3e24")), ((V)("#c07850")), ((V)("#b88a5a"))), ((V)(0.4)), ((V)(3.4)), ((V)(BT_2495)), BB_2493)).End());
dk_2879 = JsStrBuf.Local("");
lt_2880 = JsStrBuf.Local("");
{
double y_2910 = 0;
double j_2911 = 0;
y_2910 = (BT_2495 - 0.4);
j_2911 = 0D;
while (true) {
if (!(Lt(((V)(y_2910)), Add(BB_2493, ((V)(1.2)))))) break;
{
double x_2913 = 0;
x_2913 = ((j_2911 % 2D) * 0.82);
while (true) {
if (!((x_2913 < 80D))) break;
double px_2915 = 0;
double py_2916 = 0;
double r_2917 = 0;
V o1_2918 = default;
V o2_2919 = default;
px_2915 = (x_2913 + ((ToNum(Call(R_2875, V.Undef)) - 0.5) * 0.6));
py_2916 = (y_2910 + ((ToNum(Call(R_2875, V.Undef)) - 0.5) * 0.5));
r_2917 = (0.85 + (ToNum(Call(R_2875, V.Undef)) * 0.35));
o1_2918 = Call(f1_16, V.Undef, ((V)((0.25 + (ToNum(Call(R_2875, V.Undef)) * 0.25)))));
o2_2919 = Call(f1_16, V.Undef, ((V)((0.25 + (ToNum(Call(R_2875, V.Undef)) * 0.3)))));
dk_2879.V(Call(wrapX_2502, V.Undef, ((V)(px_2915)), ((V)(r_2917)), Fn((V _arrowThis2927, int _argc2920, V xx_2926, V _a2923, V _a2924, V _a2925, V[] _rest2921) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(xx_2926) - (r_2917 * 0.28)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((py_2916 - (r_2917 * 0.3)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((r_2917 * 0.62))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((r_2917 * 0.5))))), "\" opacity=\"", ToStr(o1_2918), "\"/>")));
}, 1, "", true)));
lt_2880.V(Call(wrapX_2502, V.Undef, ((V)(px_2915)), ((V)(r_2917)), Fn((V _arrowThis2935, int _argc2928, V xx_2934, V _a2931, V _a2932, V _a2933, V[] _rest2929) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, Add(xx_2934, ((V)((r_2917 * 0.3)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((py_2916 + (r_2917 * 0.32)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((r_2917 * 0.55))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((r_2917 * 0.42))))), "\" opacity=\"", ToStr(o2_2919), "\"/>")));
}, 1, "", true)));
x_2913 = (x_2913 + 1.64);
}
}
y_2910 = (y_2910 + 1.42);
j_2911++;
}
}
b_2878.S(string.Concat("<g filter=\"url(#kcf)\"><g fill=\"#5a2a12\">", dk_2879.Str, "</g><g fill=\"#ffd2a2\">", lt_2880.Str, "</g></g>"));
InvokeC(Arr(((V)(0D)), ((V)(20D)), ((V)(40D)), ((V)(60D)), ((V)(80D))), "forEach", ref _ic[582], Fn((V _arrowThis2943, int _argc2936, V x_2942, V _a2939, V _a2940, V _a2941, V[] _rest2937) => {
b_2878.S(string.Concat("<rect x=\"", NumStr((ToNum(x_2942) - 0.45)), "\" y=\"", NumStr(BT_2495), "\" width=\"0.9\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(BB_2493) - BT_2495))))), "\" fill=\"url(#kcs)\"/><rect x=\"", ToStr(Call(f1_16, V.Undef, Add(x_2942, ((V)(0.45))))), "\" y=\"", NumStr(BT_2495), "\" width=\"0.5\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(BB_2493) - BT_2495))))), "\" fill=\"#5a2c14\" opacity=\"0.25\" filter=\"url(#wb1)\"/>"));
{
double y_2944 = 0;
y_2944 = (BT_2495 + 1.6);
while (true) {
if (!(Lt(((V)(y_2944)), BB_2493))) break;
b_2878.S(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, Add(x_2942, ((V)(0.15))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((y_2944 + 0.15))))), "\" r=\"0.42\" fill=\"#4a2410\" opacity=\"0.35\"/><circle cx=\"", ToStr(x_2942), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(y_2944)))), "\" r=\"0.36\" fill=\"url(#kcr)\"/>"));
y_2944 = (y_2944 + 3.2);
}
}
return default;
}, 1, "", true));
b_2878.V(Call(outlet_2492, V.Undef, ((V)(67.4)), ((V)(44.2)), ((V)("#c27a48")), ((V)("#3a1c0c")))).S("<rect x=\"67.4\" y=\"44.2\" width=\"1.5\" height=\"2.3\" rx=\"0.22\" fill=\"url(#kcg2)\"/>");
s_2877 = ((V)(JsStrBuf.Begin().V(s_2877).S(string.Concat("<g clip-path=\"url(#kcc)\">", b_2878.Str, "</g>")).End()));
s_2877 = ((V)(JsStrBuf.Begin().V(s_2877).S(string.Concat("<rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((BT_2495 + 0.5))))), "\" width=\"80\" height=\"1\" fill=\"#3a1a08\" opacity=\"0.3\" filter=\"url(#wb1)\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((BT_2495 - 1.1))))), "\" width=\"80\" height=\"1.6\" rx=\"0.8\" fill=\"url(#kch)\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((BT_2495 - 0.85))))), "\" width=\"80\" height=\"0.2\" fill=\"#ffe6c4\" opacity=\"0.9\"/>")).End()));
board_2881 = ((V)("#4e3b2a"));
return NewObj(6).Put("mat", s_2877).Put("sup", ((V)(up_2876.Str))).Put("smat", ((V)(up_2876.Str))).Put("board", board_2881).Put("defs", ((V)(JsStrBuf.Begin().V(Call(bandC_2500, V.Undef, ((V)("kcc")))).S("<filter id=\"kcf\" x=\"-5%\" y=\"-5%\" width=\"110%\" height=\"110%\"><feGaussianBlur stdDeviation=\"0.2\"/></filter><linearGradient id=\"kcb\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c07a50\"/><stop offset=\"0.5\" stop-color=\"#a9623c\"/><stop offset=\"1\" stop-color=\"#8a4c2c\"/></linearGradient>").S("<radialGradient id=\"kcd\" cx=\"50%\" cy=\"50%\" r=\"50%\" fx=\"62%\" fy=\"64%\"><stop offset=\"0\" stop-color=\"#c47646\" stop-opacity=\"0\"/><stop offset=\"0.45\" stop-color=\"#e8a878\" stop-opacity=\"0.35\"/><stop offset=\"0.78\" stop-color=\"#ffd2a4\" stop-opacity=\"0.75\"/><stop offset=\"0.86\" stop-color=\"#8a4626\" stop-opacity=\"0.65\"/><stop offset=\"1\" stop-color=\"#5e2e14\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"kcr\" cx=\"35%\" cy=\"32%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffe2bc\"/><stop offset=\"0.5\" stop-color=\"#c87a48\"/><stop offset=\"1\" stop-color=\"#6e3a1e\"/></radialGradient>").S("<linearGradient id=\"kcs\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8a4a28\"/><stop offset=\"0.4\" stop-color=\"#f2b482\"/><stop offset=\"0.7\" stop-color=\"#c47646\"/><stop offset=\"1\" stop-color=\"#7a3e20\"/></linearGradient>").S("<linearGradient id=\"kch\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffd8a8\"/><stop offset=\"0.35\" stop-color=\"#e09460\"/><stop offset=\"0.7\" stop-color=\"#a85c32\"/><stop offset=\"1\" stop-color=\"#6e3a1e\"/></linearGradient>").S("<linearGradient id=\"kcg\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffe0b0\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffe0b0\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#ffe0b0\" stop-opacity=\"0\"/></linearGradient>").S("<linearGradient id=\"kcg2\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffd8a8\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#6e3a1e\" stop-opacity=\"0.3\"/></linearGradient>").End()))).Put("ro", NewObj(3).Put("top", ((V)(0.06))).Put("ao", ((V)(0.14))).Put("board", Add(Add(Call(capB_2498, V.Undef, board_2881, ((V)(1.3))), InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis2953, int _argc2946, V i_2952, V _a2949, V _a2950, V _a2951, V[] _rest2947) => {
return ((V)(string.Concat("<path d=\"M0 ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(BB_2493) - 1.1) + (ToNum(i_2952) * 0.22)))))), "H80\" stroke=\"#2e2216\" stroke-width=\"0.06\" opacity=\"0.4\"/>")));
}, 1, "", true)), "join", ref _ic[583], ((V)("")))), Call(scf_2499, V.Undef, ((V)("kcb2")), ((V)(8D)), ((V)("#2e2216")), ((V)("#7a624a"))))).V).V;
return default;
}, 0, "", true));
kQtz_2507 = Call(memo_2497, V.Undef, ((V)("k81")), Fn((V _arrowThis2960, int _argc2954, V _a2956, V _a2957, V _a2958, V _a2959, V[] _rest2955) => {
V R_2961 = default;
JsStrBuf h_2962 = null;
V CL_2963 = default;
V PAL_2964 = default;
V vein_2965 = default;
V sv_2966 = default;
V half_2967 = default;
V stone_2968 = default;
double DX_2969 = 0;
double DY_2970 = 0;
double DW_2971 = 0;
double DH_2972 = 0;
V RCP_2973 = default;
V ic_2974 = default;
JsStrBuf pg_2975 = null;
V disp_2976 = default;
V board_2977 = default;
R_2961 = Call(rng_13, V.Undef, ((V)("kq81")));
h_2962 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"40\" height=\"56\" fill=\"#efe8db\"/>").S(string.Concat("<g clip-path=\"url(#kqh)\">", "")).V(Call(lblot_2501, V.Undef, ((V)("kq81")), ((V)(18D)), Arr(((V)("#f8f4ec")), ((V)("#e6dcc8")), ((V)("#f2ead8"))), ((V)(0.6)), ((V)(4D)), ((V)((-2D))), ((V)(58D)))).End());
CL_2963 = Arr(Arr(((V)(9D)), ((V)(8D)), ((V)(6D)), ((V)("a"))), Arr(((V)(27D)), ((V)(15D)), ((V)(5D)), ((V)("d"))), Arr(((V)(6D)), ((V)(29D)), ((V)(7D)), ((V)("d"))), Arr(((V)(22D)), ((V)(34D)), ((V)(4D)), ((V)("g"))), Arr(((V)(33D)), ((V)(42D)), ((V)(6D)), ((V)("a"))), Arr(((V)(12D)), ((V)(47D)), ((V)(5D)), ((V)("g"))), Arr(((V)(31D)), ((V)(4D)), ((V)(4D)), ((V)("g"))), Arr(((V)(17D)), ((V)(21D)), ((V)(3.4)), ((V)("a"))), Arr(((V)(37D)), ((V)(26D)), ((V)(3D)), ((V)("d"))), Arr(((V)(3D)), ((V)(52D)), ((V)(3.4)), ((V)("a"))));
PAL_2964 = NewObj(3).Put("a", Arr(((V)("#c48a4c")), ((V)("#d9a868")), ((V)("#a86a36")), ((V)("#e8c58e")), ((V)("#b47a40")))).Put("d", Arr(((V)("#2b2724")), ((V)("#4f4740")), ((V)("#6d655c")), ((V)("#857b70")), ((V)("#3a332e")))).Put("g", Arr(((V)("#8f877c")), ((V)("#b3aca0")), ((V)("#6e6760")), ((V)("#cfc8bc")))).V;
h_2962.S("<g filter=\"url(#wb2)\">").V(InvokeC(InvokeC(CL_2963, "map", ref _ic[584], Fn((V _arrowThis2993, int _argc2978, V _a2980, V _a2981, V _a2982, V _a2983, V[] _rest2979) => {
V x_2986 = default;
V y_2988 = default;
V r_2990 = default;
V t_2992 = default;
{ V _t2984 = ListOf(_a2980);
{ V _t2985 = GetIdx(_t2984, 0D);
x_2986 = _t2985; }
{ V _t2987 = GetIdx(_t2984, 1D);
y_2988 = _t2987; }
{ V _t2989 = GetIdx(_t2984, 2D);
r_2990 = _t2989; }
{ V _t2991 = GetIdx(_t2984, 3D);
t_2992 = _t2991; }
}
return ((V)(string.Concat("<ellipse cx=\"", ToStr(x_2986), "\" cy=\"", ToStr(y_2988), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_2990) * 1.5))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_2990) * 1.1))))), "\" fill=\"", (SEqS(t_2992, "a") ? "#e0b070" : (SEqS(t_2992, "d") ? "#a89e94" : "#cdc5b8")), "\" opacity=\"", NumStr((SEqS(t_2992, "a") ? 0.4 : 0.26)), "\"/>")));
}, 1, "", true)), "join", ref _ic[585], ((V)("")))).S("</g>");
vein_2965 = Fn((V _arrowThis3004, int _argc2994, V P_3000, V c_3001, V w_3002, V op_3003, V[] _rest2995) => {
return ((V)(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(P_3000, "map", ref _ic[586], Fn((V _arrowThis3012, int _argc3005, V p_3011, V _a3008, V _a3009, V _a3010, V[] _rest3006) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, GetIdx(p_3011, 0D))).S(" ").V(Call(f1_16, V.Undef, GetIdx(p_3011, 1D))).End()));
}, 1, "", true)), "join", ref _ic[587], ((V)("L")))), "\" stroke=\"", ToStr(c_3001), "\" stroke-width=\"", ToStr(w_3002), "\" fill=\"none\" stroke-linejoin=\"round\" opacity=\"", ToStr(op_3003), "\"/>")));
}, 4, "", true);
sv_2966 = Fn((V _arrowThis3023, int _argc3013, V P_3019, V c_3020, V w_3021, V op_3022, V[] _rest3014) => {
JsStrBuf d_3024 = null;
d_3024 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(pt_30, V.Undef, GetIdx(P_3019, 0D))).End());
{
double j_3025 = 0;
j_3025 = 1D;
while (true) {
if (!((j_3025 < (ToNum(GetC(P_3019, "length", ref _ic[588])) - 1D)))) break;
d_3024.S("Q").V(Call(pt_30, V.Undef, GetIdx(P_3019, j_3025))).S(" ").V(Call(pt_30, V.Undef, Arr(((V)((ToNum(Add(GetIdx(GetIdx(P_3019, j_3025), 0D), GetIdx(GetIdx(P_3019, (j_3025 + 1D)), 0D))) / 2D))), ((V)((ToNum(Add(GetIdx(GetIdx(P_3019, j_3025), 1D), GetIdx(GetIdx(P_3019, (j_3025 + 1D)), 1D))) / 2D))))));
j_3025++;
}
}
return ((V)(string.Concat("<path d=\"", d_3024.Str, "L", ToStr(Call(pt_30, V.Undef, GetIdx(P_3019, (ToNum(GetC(P_3019, "length", ref _ic[589])) - 1D)))), "\" stroke=\"", ToStr(c_3020), "\" stroke-width=\"", ToStr(w_3021), "\" fill=\"none\" stroke-linecap=\"round\" opacity=\"", ToStr(op_3022), "\"/>")));
return default;
}, 4, "", true);
{
double i_3027 = 0;
i_3027 = 0D;
while (true) {
if (!((i_3027 < (ToNum(GetC(CL_2963, "length", ref _ic[590])) - 1D)))) break;
V A_3029 = default;
V B_3030 = default;
V P_3031 = default;
A_3029 = GetIdx(CL_2963, i_3027);
B_3030 = GetIdx(CL_2963, ((i_3027 + 3D) % ToNum(GetC(CL_2963, "length", ref _ic[591]))));
P_3031 = Arr();
{
double j_3032 = 0;
j_3032 = 0D;
while (true) {
if (!((j_3032 <= 6D))) break;
double t_3034 = 0;
t_3034 = (j_3032 / 6D);
InvokeC(P_3031, "push", ref _ic[592], Arr(Add(Add(GetIdx(A_3029, 0D), ((V)(((ToNum(GetIdx(B_3030, 0D)) - ToNum(GetIdx(A_3029, 0D))) * t_3034)))), ((V)(((ToNum(Call(R_2961, V.Undef)) - 0.5) * 4D)))), Add(Add(GetIdx(A_3029, 1D), ((V)(((ToNum(GetIdx(B_3030, 1D)) - ToNum(GetIdx(A_3029, 1D))) * t_3034)))), ((V)(((ToNum(Call(R_2961, V.Undef)) - 0.5) * 2.4))))));
j_3032++;
}
}
h_2962.S(string.Concat("<g filter=\"url(#wb1)\">", ToStr(Call(sv_2966, V.Undef, P_3031, ((V)("#cfc3ae")), ((V)(1.2)), ((V)(0.35)))), "</g>")).V(Call(sv_2966, V.Undef, P_3031, ((V)("#7a7064")), Call(f1_16, V.Undef, ((V)((0.08 + (ToNum(Call(R_2961, V.Undef)) * 0.14))))), ((V)(0.4)))).V(Call(sv_2966, V.Undef, InvokeC(P_3031, "map", ref _ic[593], FnTup((V _arrowThis3042, int _argc3035, V p_3041, V _a3038, V _a3039, V _a3040, V[] _rest3036) => {
return new Tup(Add(GetIdx(p_3041, 0D), ((V)(0.25))), Add(GetIdx(p_3041, 1D), ((V)(0.18))));
}, 1, "", true)), ((V)("#ffffff")), ((V)(0.1)), ((V)(0.55))));
i_3027++;
}
}
InvokeC(CL_2963, "forEach", ref _ic[600], Fn((V _arrowThis3058, int _argc3043, V _a3045, V _a3046, V _a3047, V _a3048, V[] _rest3044) => {
V C_3059 = default;
V cx_3051 = default;
V cy_3053 = default;
V r_3055 = default;
V t_3057 = default;
{ V _t3049 = ListOf(_a3045);
{ V _t3050 = GetIdx(_t3049, 0D);
cx_3051 = _t3050; }
{ V _t3052 = GetIdx(_t3049, 1D);
cy_3053 = _t3052; }
{ V _t3054 = GetIdx(_t3049, 2D);
r_3055 = _t3054; }
{ V _t3056 = GetIdx(_t3049, 3D);
t_3057 = _t3056; }
}
C_3059 = GetK(PAL_2964, t_3057);
h_2962.S("<g filter=\"url(#wb1)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(14D)), Fn((V _arrowThis3066, int _argc3060, V _a3062, V _a3063, V _a3064, V _a3065, V[] _rest3061) => {
double a_3067 = 0;
double d_3068 = 0;
a_3067 = ((ToNum(Call(R_2961, V.Undef)) * 2D) * PI_11);
d_3068 = (Pow(ToNum(Call(R_2961, V.Undef)), 0.7) * ToNum(r_3055));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, Add(cx_3051, ((V)(((FdLibm.Cos(a_3067) * d_3068) * 1.3)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, Add(cy_3053, ((V)((FdLibm.Sin(a_3067) * d_3068)))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.5 + (ToNum(Call(R_2961, V.Undef)) * 1.1)))))), "\" fill=\"", ToStr(GetIdx(C_3059, System.Math.Floor((ToNum(Call(R_2961, V.Undef)) * ToNum(GetC(C_3059, "length", ref _ic[594])))))), "\" opacity=\"0.35\"/>")));
return default;
}, 0, "", true)), "join", ref _ic[595], ((V)("")))).S("</g>");
h_2962.V(InvokeC(Call(rep_18, V.Undef, ((V)(Round((26D + (ToNum(r_3055) * 5D))))), Fn((V _arrowThis3075, int _argc3069, V _a3071, V _a3072, V _a3073, V _a3074, V[] _rest3070) => {
double a_3076 = 0;
double d_3077 = 0;
V x_3078 = default;
V y_3079 = default;
double sz_3080 = 0;
double nv_3081 = 0;
double a0_3082 = 0;
V P_3083 = default;
V c_3084 = default;
V d2_3085 = default;
a_3076 = ((ToNum(Call(R_2961, V.Undef)) * 2D) * PI_11);
d_3077 = (Pow(ToNum(Call(R_2961, V.Undef)), 0.65) * ToNum(r_3055));
x_3078 = Add(cx_3051, ((V)(((FdLibm.Cos(a_3076) * d_3077) * 1.3))));
y_3079 = Add(cy_3053, ((V)((FdLibm.Sin(a_3076) * d_3077))));
sz_3080 = (0.18 + (((ToNum(Call(R_2961, V.Undef)) * ToNum(Call(R_2961, V.Undef))) * (0.5 + (ToNum(r_3055) * 0.11))) * (1.2 - ((d_3077 / ToNum(r_3055)) * 0.6))));
nv_3081 = (4D + System.Math.Floor((ToNum(Call(R_2961, V.Undef)) * 3D)));
a0_3082 = (ToNum(Call(R_2961, V.Undef)) * PI_11);
P_3083 = Call(rep_18, V.Undef, ((V)(nv_3081)), FnTup((V _arrowThis3093, int _argc3086, V k_3092, V _a3089, V _a3090, V _a3091, V[] _rest3087) => {
double aa_3094 = 0;
double rr_3095 = 0;
aa_3094 = ((a0_3082 + (((ToNum(k_3092) / nv_3081) * 2D) * PI_11)) + ((ToNum(Call(R_2961, V.Undef)) - 0.5) * 0.6));
rr_3095 = (sz_3080 * (0.55 + (ToNum(Call(R_2961, V.Undef)) * 0.6)));
return new Tup(Add(x_3078, ((V)(((FdLibm.Cos(aa_3094) * rr_3095) * 1.25)))), Add(y_3079, ((V)((FdLibm.Sin(aa_3094) * rr_3095)))));
return default;
}, 1, "", true));
c_3084 = GetIdx(C_3059, System.Math.Floor((ToNum(Call(R_2961, V.Undef)) * ToNum(GetC(C_3059, "length", ref _ic[596])))));
d2_3085 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(P_3083, "map", ref _ic[597], pt_30), "join", ref _ic[598], ((V)("L")))).S("Z").End()));
return ((V)(string.Concat((LtN(Call(R_2961, V.Undef), 0.22) ? string.Concat("<path d=\"", ToStr(d2_3085), "\" fill=\"#fbf8f0\" opacity=\"0.7\"/>") : string.Concat("<path d=\"", ToStr(d2_3085), "\" fill=\"", ToStr(c_3084), "\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.45 + (ToNum(Call(R_2961, V.Undef)) * 0.4)))))), "\"/>")), string.Concat("<path d=\"M", ToStr(Call(pt_30, V.Undef, GetIdx(P_3083, 0D))), "L", ToStr(Call(pt_30, V.Undef, GetIdx(P_3083, 1D))), "\" stroke=\"", ToStr(Call(shade_10, V.Undef, c_3084, ((V)(1.45)))), "\" stroke-width=\"0.08\" opacity=\"0.6\"/>"), (LtN(Call(R_2961, V.Undef), 0.2) ? string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, x_3078)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y_3079)), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((sz_3080 * 0.18))))), "\" fill=\"#ffffff\" opacity=\"0.8\"/>") : ""))));
return default;
}, 0, "", true)), "join", ref _ic[599], ((V)(""))));
return default;
}, 1, "", true));
h_2962.V(InvokeC(Call(rep_18, V.Undef, ((V)(120D)), Fn((V _arrowThis3102, int _argc3096, V _a3098, V _a3099, V _a3100, V _a3101, V[] _rest3097) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_2961, V.Undef)) * 40D))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_2961, V.Undef)) * 56D))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.06 + (ToNum(Call(R_2961, V.Undef)) * 0.14)))))), "\" fill=\"", (LtN(Call(R_2961, V.Undef), 0.6) ? "#3a332e" : "#c48a4c"), "\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_2961, V.Undef)) * 0.4)))))), "\"/>")));
}, 0, "", true)), "join", ref _ic[601], ((V)("")))).S("</g>");
half_2967 = ((V)(string.Concat("<g id=\"kqH\">", h_2962.Str, "</g>")));
stone_2968 = ((V)(JsStrBuf.Begin().V(half_2967).S("<use href=\"#kqH\" transform=\"translate(80 0) scale(-1 1)\"/>").S(string.Concat("<rect width=\"80\" height=\"56\" fill=\"url(#kqg)\" opacity=\"0.5\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.35;0.7;0.35")), ((V)(9D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</rect><rect width=\"80\" height=\"56\" fill=\"url(#kqs)\"/>")).V(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(40D)), ((V)(80D))), "map", ref _ic[602], Fn((V _arrowThis3110, int _argc3103, V x_3109, V _a3106, V _a3107, V _a3108, V[] _rest3104) => {
return ((V)(string.Concat("<rect x=\"", NumStr((ToNum(x_3109) - 0.22)), "\" width=\"0.44\" height=\"56\" fill=\"url(#kqb)\"/>")));
}, 1, "", true)), "join", ref _ic[603], ((V)("")))).End()));
DX_2969 = 29D;
DY_2970 = 19.4;
DW_2971 = 22D;
DH_2972 = 13D;
RCP_2973 = Arr(Arr(((V)("Honey Cake")), ((V)("Step 2 of 5")), ((V)("#f0c46a"))), Arr(((V)("Lemon Pasta")), ((V)("Step 3 of 4")), ((V)("#f3e27a"))), Arr(((V)("Berry Tart")), ((V)("Step 1 of 6")), ((V)("#e88a9a"))));
ic_2974 = Arr(((V)(string.Concat("<ellipse cx=\"0\" cy=\"0.6\" rx=\"2.1\" ry=\"1\" fill=\"none\" stroke=\"#f2d9a0\" stroke-width=\"0.22\"/><path d=\"M-2.1 0.6Q-2 2.6 0 2.8Q2 2.6 2.1 0.6\" fill=\"none\" stroke=\"#f2d9a0\" stroke-width=\"0.22\"/><path d=\"M-0.6 -1.8l0.8 2.2M0.8 -2l-0.4 2.4\" stroke=\"#f0c46a\" stroke-width=\"0.2\"/>", ""))), ((V)(string.Concat("<circle r=\"2.1\" fill=\"none\" stroke=\"#f2d9a0\" stroke-width=\"0.22\"/><path d=\"M-1.2 -0.4q0.6 -0.8 1.2 0t1.2 0M-1.3 0.6q0.6 -0.8 1.2 0t1.2 0\" stroke=\"#f3e27a\" stroke-width=\"0.2\" fill=\"none\"/>", ""))), ((V)(string.Concat("<path d=\"M-2.2 0.4H2.2L1.6 2.2H-1.6Z\" fill=\"none\" stroke=\"#f2d9a0\" stroke-width=\"0.22\"/><circle cx=\"-0.9\" cy=\"-0.2\" r=\"0.5\" fill=\"#e88a9a\"/><circle cx=\"0.3\" cy=\"-0.5\" r=\"0.5\" fill=\"#d0607a\"/><circle cx=\"1.2\" cy=\"-0.1\" r=\"0.45\" fill=\"#e88a9a\"/>", ""))));
pg_2975 = new JsStrBuf("");
InvokeC(RCP_2973, "forEach", ref _ic[606], Fn((V _arrowThis3125, int _argc3111, V _a3113, V i_3117, V _a3115, V _a3116, V[] _rest3112) => {
V ov_3126 = default;
V t_3120 = default;
V st_3122 = default;
V c_3124 = default;
{ V _t3118 = ListOf(_a3113);
{ V _t3119 = GetIdx(_t3118, 0D);
t_3120 = _t3119; }
{ V _t3121 = GetIdx(_t3118, 1D);
st_3122 = _t3121; }
{ V _t3123 = GetIdx(_t3118, 2D);
c_3124 = _t3123; }
}
ov_3126 = GetK(Arr(((V)("1;1;0;0;0;0;1")), ((V)("0;0;1;1;0;0;0")), ((V)("0;0;0;0;1;1;0"))), i_3117);
pg_2975.S(string.Concat("<g opacity=\"", NumStr((Truthy(i_3117) ? 0D : 1D)), "\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ov_3126, ((V)(30D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.3;0.333;0.633;0.667;0.967;1\"")))), "<g transform=\"translate(", NumStr((DX_2969 + 3.6)), " ", NumStr((DY_2970 + 4.6)), ")\">", ToStr(GetK(ic_2974, i_3117)), "</g><text x=\"", NumStr((DX_2969 + 7D)), "\" y=\"", NumStr((DY_2970 + 3.8)), "\" font-family=\"Georgia,'Times New Roman',serif\" font-size=\"2\" fill=\"#f6e4b8\" font-style=\"italic\">", ToStr(t_3120), "</text><text x=\"", NumStr((DX_2969 + 7D)), "\" y=\"", NumStr((DY_2970 + 5.6)), "\" font-family=\"Arial,Helvetica,sans-serif\" font-size=\"0.9\" fill=\"#c9b48a\" letter-spacing=\"0.08\">", ToStr(InvokeC(st_3122, "toUpperCase", ref _ic[604])), "</text>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis3134, int _argc3127, V k_3133, V _a3130, V _a3131, V _a3132, V[] _rest3128) => {
return ((V)(string.Concat("<circle cx=\"", NumStr((DX_2969 + 7.3)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(((DY_2970 + 7.2) + (ToNum(k_3133) * 1.15)))))), "\" r=\"0.2\" fill=\"", ToStr(c_3124), "\"/><rect x=\"", NumStr((DX_2969 + 8D)), "\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)(((DY_2970 + 6.95) + (ToNum(k_3133) * 1.15)))))), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((5D + (((ToNum(k_3133) * 7D) + (ToNum(i_3117) * 3D)) % 6D)))))), "\" height=\"0.45\" rx=\"0.22\" fill=\"#e9d6aa\" opacity=\"0.55\"/>")));
}, 1, "", true)), "join", ref _ic[605], ((V)("")))).S(string.Concat("<rect x=\"", NumStr((DX_2969 + 1.4)), "\" y=\"", NumStr(((DY_2970 + DH_2972) - 1.6)), "\" width=\"", NumStr((DW_2971 - 2.8)), "\" height=\"0.35\" rx=\"0.17\" fill=\"#ffffff\" opacity=\"0.12\"/><rect x=\"", NumStr((DX_2969 + 1.4)), "\" y=\"", NumStr(((DY_2970 + DH_2972) - 1.6)), "\" width=\"1\" height=\"0.35\" rx=\"0.17\" fill=\"", ToStr(c_3124), "\">", ToStr(Call(an_14, V.Undef, ((V)("width")), ((V)(string.Concat("1;", NumStr((DW_2971 - 2.8))))), ((V)(10D)), ((V)((ToNum(i_3117) * 10D))))), "</rect></g>"));
return default;
}, 2, "", true));
disp_2976 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect x=\"", NumStr((DX_2969 - 0.5)), "\" y=\"", NumStr((DY_2970 - 0.5)), "\" width=\"", NumStr((DW_2971 + 1D)), "\" height=\"", NumStr((DH_2972 + 1D)), "\" rx=\"0.9\" fill=\"#000000\" opacity=\"0.3\" filter=\"url(#wb1)\"/><rect x=\"", NumStr((DX_2969 - 0.25)), "\" y=\"", NumStr((DY_2970 - 0.25)), "\" width=\"", NumStr((DW_2971 + 0.5)), "\" height=\"", NumStr((DH_2972 + 0.5)), "\" rx=\"0.8\" fill=\"url(#kqb)\"/><rect x=\"", NumStr(DX_2969), "\" y=\"", NumStr(DY_2970), "\" width=\"", NumStr(DW_2971), "\" height=\"", NumStr(DH_2972), "\" rx=\"0.6\" fill=\"#17130e\"/><rect x=\"", NumStr(DX_2969), "\" y=\"", NumStr(DY_2970), "\" width=\"", NumStr(DW_2971), "\" height=\"", NumStr(DH_2972), "\" rx=\"0.6\" fill=\"url(#kqd)\"/>")).S(pg_2975.Str).S(string.Concat("<g transform=\"translate(", NumStr(((DX_2969 + DW_2971) - 2.4)), " ", NumStr((DY_2970 + 2.4)), ")\"><circle r=\"1.3\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.2\" opacity=\"0.15\"/><circle r=\"1.3\" fill=\"none\" stroke=\"#f0c46a\" stroke-width=\"0.22\" stroke-dasharray=\"8.17\" stroke-dashoffset=\"0\" transform=\"rotate(-90)\">", ToStr(Call(an_14, V.Undef, ((V)("stroke-dashoffset")), ((V)("0;8.17")), ((V)(10D)))), "</circle><text y=\"0.32\" text-anchor=\"middle\" font-family=\"Arial,Helvetica,sans-serif\" font-size=\"0.85\" fill=\"#f6e4b8\">12</text></g>")).S(string.Concat("<circle cx=\"", NumStr((DX_2969 + 15D)), "\" cy=\"", NumStr((DY_2970 + 9D)), "\" r=\"0.4\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.16\" opacity=\"0\">", ToStr(Call(an_14, V.Undef, ((V)("r")), ((V)("0.4;0.4;3")), ((V)(10D)), ((V)(9.4)), ((V)(" keyTimes=\"0;0.9;1\"")))), ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0;0;0.6;0")), ((V)(10D)), ((V)(9.4)), ((V)(" keyTimes=\"0;0.9;0.92;1\"")))), "</circle>")).S(string.Concat("<path d=\"M", NumStr((DX_2969 + 0.6)), " ", NumStr((DY_2970 + 0.6)), "H", NumStr((DX_2969 + 9D)), "L", NumStr((DX_2969 + 4D)), " ", NumStr(((DY_2970 + DH_2972) - 0.6)), "H", NumStr((DX_2969 + 0.6)), "Z\" fill=\"#ffffff\" opacity=\"0.06\"/>")).S(string.Concat("<g filter=\"url(#wb2)\"><rect x=\"", NumStr((DX_2969 - 1.5)), "\" y=\"", NumStr((DY_2970 + DH_2972)), "\" width=\"", NumStr((DW_2971 + 3D)), "\" height=\"2.4\" fill=\"#ffd89a\" opacity=\"0.2\"/></g>")).End()));
board_2977 = ((V)("#7c5c30"));
return NewObj(7).Put("mat", stone_2968).Put("one", disp_2976).Put("sup", stone_2968).Put("smat", stone_2968).Put("board", board_2977).Put("defs", ((V)(string.Concat("<clipPath id=\"kqh\"><rect width=\"40\" height=\"56\"/></clipPath><radialGradient id=\"kqg\" cx=\"50%\" cy=\"45%\" r=\"65%\"><stop offset=\"0\" stop-color=\"#fff2d0\" stop-opacity=\"0.5\"/><stop offset=\"1\" stop-color=\"#ffe2a8\" stop-opacity=\"0\"/></radialGradient>", "<linearGradient id=\"kqs\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.14\"/><stop offset=\"0.4\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#5a4020\" stop-opacity=\"0.08\"/></linearGradient>", "<linearGradient id=\"kqb\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0b8\"/><stop offset=\"0.4\" stop-color=\"#d8ac58\"/><stop offset=\"1\" stop-color=\"#8a6420\"/></linearGradient>", "<linearGradient id=\"kqd\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#3a2c1a\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0\"/></linearGradient>")))).Put("ro", NewObj(3).Put("top", ((V)(0.04))).Put("ao", ((V)(0.1))).Put("board", ((V)(JsStrBuf.Begin().S(string.Concat("<rect y=\"", ToStr(BB_2493), "\" width=\"80\" height=\"0.4\" fill=\"#f2d58a\"/><rect y=\"", ToStr(Call(f1_16, V.Undef, Add(BB_2493, ((V)(0.4))))), "\" width=\"80\" height=\"0.3\" fill=\"#fff0c0\" opacity=\"0.7\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis3142, int _argc3135, V i_3141, V _a3138, V _a3139, V _a3140, V[] _rest3136) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(i_3141) * 5D) + 1D))))), "\" y=\"", ToStr(Call(f1_16, V.Undef, Add(BB_2493, ((V)(1D))))), "\" width=\"3\" height=\"0.9\" rx=\"0.2\" fill=\"#5a3e1a\" opacity=\"0.6\"/>")));
}, 1, "", true)), "join", ref _ic[607], ((V)("")))).S(string.Concat("<rect y=\"", ToStr(Call(f1_16, V.Undef, ((V)((56D - 0.4))))), "\" width=\"80\" height=\"0.4\" fill=\"#ffe2a0\" opacity=\"0.6\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.45;0.75;0.45")), ((V)(6D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</rect>")).End()))).V).V;
return default;
}, 0, "", true));
Object_assign(SURF12_2494, NewObj(5).Put("k01dry", kDry_2503).Put("k21vin", kVinyl_2504).Put("k41herr", kHerr_2505).Put("k61cop", kCop_2506).Put("k81qtz", kQtz_2507).V);
draw27w_2508 = GetC(RD_8, "draw", ref _ic[608]);
Set(RD_8, "draw", Fn((V _arrowThis3151, int _argc3143, V r_3149, V o_3150, V _a3147, V _a3148, V[] _rest3144) => {
V res_3152 = default;
res_3152 = Call(draw27w_2508, V.Undef, r_3149, o_3150);
if (Truthy(((((!(Truthy(res_3152)) || !(Truthy(GetC(res_3152, "tile", ref _ic[609])))) || !(Truthy(GetC(r_3149, "s12", ref _ic[610])))) ? V.True : V.False) is var _t3153 && Truthy(_t3153) ? _t3153 : GetC(res_3152, "_one", ref _ic[611])))) {
return res_3152;
}
try {
V f_3154 = default;
V S_3155 = default;
f_3154 = GetK(SURF12_2494, GetC(r_3149, "s12", ref _ic[612]));
S_3155 = (f_3154 is var _t3156 && !Truthy(_t3156) ? _t3156 : Call(f_3154, V.Undef));
if (Truthy((S_3155 is var _t3157 && !Truthy(_t3157) ? _t3157 : GetC(S_3155, "one", ref _ic[613])))) {
V M_3158 = default;
Set(res_3152, "_one", ((V)(1D)));
M_3158 = (GetK(WMEMO27_88, ((V)(JsStrBuf.Begin().V(GetC(r_3149, "s12", ref _ic[614])).S("|one").End()))) is var _t3161 && Truthy(_t3161) ? _t3161 : SetK(WMEMO27_88, ((V)(JsStrBuf.Begin().V(GetC(r_3149, "s12", ref _ic[629])).S("|one").End())), NewObj(2).Put("card", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(G("encodeURIComponent"), V.Undef, InvokeC(RD_8, "svgDoc", ref _ic[624], ((V)("0 0 80 56")), Arr(), InvokeC(GetC(RD_8, "H12", ref _ic[622]), "tile", ref _ic[623], Object_assign(NewObj(0).V, S_3155, NewObj(1).Put("mat", Add(GetC(S_3155, "mat", ref _ic[620]), GetC(S_3155, "one", ref _ic[621]))).V))))).End()))).Put("one", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(G("encodeURIComponent"), V.Undef, ((V)(JsStrBuf.Begin().S("<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 80 56\" preserveAspectRatio=\"none\"><defs><filter id=\"wb2\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"1.3\"/></filter><filter id=\"wb1\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.45\"/></filter>").V((GetC(S_3155, "defs", ref _ic[627]) is var _t3160 && Truthy(_t3160) ? _t3160 : ((V)("")))).S("</defs>").V(GetC(S_3155, "one", ref _ic[628])).S("</svg>").End())))).End()))).V));
Set(res_3152, "src", GetC(M_3158, "card", ref _ic[630]));
Set(res_3152, "wallOne", GetC(M_3158, "one", ref _ic[631]));
}
} catch (System.Exception _ex3162) {
V e_3163 = default;
e_3163 = Caught(_ex3162);
InvokeC(G("console"), "warn", ref _ic[633], ((V)("reno plus27 wallOne")), GetC(r_3149, "id", ref _ic[632]), e_3163);
}
return res_3152;
return default;
}, 2, "", true));
}
{
V WIN_3164 = default;
V WDEF_3165 = default;
V bev_3166 = default;
V ring_3167 = default;
V reveal_3168 = default;
V sill_3169 = default;
V cloud_3170 = default;
V drift_3171 = default;
V sway_3172 = default;
V tree_3173 = default;
V glassRef_3174 = default;
V pot_3175 = default;
V HB_3176 = default;
V herb_3177 = default;
V lblotW_3178 = default;
lblotW_3178 = Fn((V _self3179, int _argc3180, V R_3186, V _a3183, V _a3184, V _a3185, V[] _rest3181) => {
if (_self3179.IsNullish) _self3179 = GlobalV;
return ((V)(JsStrBuf.Begin().S("<g filter=\"url(#b1)\">").V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis3193, int _argc3187, V _a3189, V _a3190, V _a3191, V _a3192, V[] _rest3188) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)(((-24D) + (ToNum(Call(R_3186, V.Undef)) * 48D)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(((-27D) + (ToNum(Call(R_3186, V.Undef)) * 18D)))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((1D + (ToNum(Call(R_3186, V.Undef)) * 2.4)))))).S("\" ry=\"").V(Call(f1_16, V.Undef, Add(((V)(0.6)), Call(R_3186, V.Undef)))).S("\" fill=\"#8a4a20\" opacity=\"0.28\"/>").End()));
}, 0, "", true)), "join", ref _ic[634], ((V)("")))).S("</g>").S("<path d=\"M-6 -20.4q0.8 -0.6 1.4 0.2t1.2 0.4M10 -12.8q0.6 0.8 1.4 0\" stroke=\"#3a2a1a\" stroke-width=\"0.14\" fill=\"none\"/><ellipse cx=\"-4.8\" cy=\"-20\" rx=\"1.2\" ry=\"0.9\" fill=\"#1e1a14\" opacity=\"0.5\"/>").End()));
return default;
}, 1, "lblotW", false);
WIN_3164 = GetC(GetC(RD_8, "H19", ref _ic[635]), "WIN19", ref _ic[636]);
WDEF_3165 = ((V)(string.Concat("<filter id=\"b1\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.6\"/></filter><filter id=\"b2\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"1.6\"/></filter>", "<linearGradient id=\"gref\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.22\"/><stop offset=\"0.35\" stop-color=\"#ffffff\" stop-opacity=\"0.02\"/><stop offset=\"0.6\" stop-color=\"#ffffff\" stop-opacity=\"0.1\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>", "<linearGradient id=\"tc\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8e4426\"/><stop offset=\"0.35\" stop-color=\"#d4804e\"/><stop offset=\"0.6\" stop-color=\"#c06a3e\"/><stop offset=\"1\" stop-color=\"#7e3a20\"/></linearGradient>")));
bev_3166 = Fn((V _arrowThis3206, int _argc3194, V x_3200, V y_3201, V w_3202, V h_3203, V[] _rest3195) => {
V c_3204 = default;
V t_3205 = default;
c_3204 = (_argc3194 > 4 ? _rest3195[0] : V.Undef);
t_3205 = (_argc3194 > 5 ? _rest3195[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_16, V.Undef, x_3200)).S("\" y=\"").V(Call(f1_16, V.Undef, y_3201)).S("\" width=\"").V(Call(f1_16, V.Undef, w_3202)).S("\" height=\"").V(Call(f1_16, V.Undef, h_3203)).S("\" fill=\"").V(c_3204).S("\"/><path d=\"M").V(Call(f1_16, V.Undef, x_3200)).S(" ").V(Call(f1_16, V.Undef, y_3201)).S("h").V(Call(f1_16, V.Undef, w_3202)).S("l").N((-ToNum(t_3205))).S(" ").V(t_3205).S("h").V(Call(f1_16, V.Undef, ((V)((-(ToNum(w_3202) - (2D * ToNum(t_3205)))))))).S("v").V(Call(f1_16, V.Undef, ((V)((ToNum(h_3203) - (2D * ToNum(t_3205))))))).S("l").N((-ToNum(t_3205))).S(" ").V(t_3205).S("Z\" fill=\"#ffffff\" opacity=\"0.38\"/><path d=\"M").V(Call(f1_16, V.Undef, Add(x_3200, w_3202))).S(" ").V(Call(f1_16, V.Undef, Add(y_3201, h_3203))).S("h").V(Call(f1_16, V.Undef, ((V)((-ToNum(w_3202)))))).S("l").V(t_3205).S(" ").N((-ToNum(t_3205))).S("h").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3202) - (2D * ToNum(t_3205))))))).S("v").V(Call(f1_16, V.Undef, ((V)((-(ToNum(h_3203) - (2D * ToNum(t_3205)))))))).S("l").V(t_3205).S(" ").N((-ToNum(t_3205))).S("Z\" fill=\"#000000\" opacity=\"0.2\"/>").End()));
}, 6, "", true);
ring_3167 = Fn((V _arrowThis3220, int _argc3207, V x0_3213, V y0_3214, V x1_3215, V y1_3216, V[] _rest3208) => {
V t_3217 = default;
V c_3218 = default;
V e_3219 = default;
t_3217 = (_argc3207 > 4 ? _rest3208[0] : V.Undef);
c_3218 = (_argc3207 > 5 ? _rest3208[1] : V.Undef);
e_3219 = (_argc3207 > 6 ? _rest3208[2] : V.Undef);
return Add(Add(Add(Call(bev_3166, V.Undef, x0_3213, y0_3214, ((V)((ToNum(x1_3215) - ToNum(x0_3213)))), t_3217, c_3218, e_3219), Call(bev_3166, V.Undef, x0_3213, ((V)((ToNum(y1_3216) - ToNum(t_3217)))), ((V)((ToNum(x1_3215) - ToNum(x0_3213)))), t_3217, c_3218, e_3219)), Call(bev_3166, V.Undef, x0_3213, Add(y0_3214, t_3217), t_3217, ((V)(((ToNum(y1_3216) - ToNum(y0_3214)) - (2D * ToNum(t_3217))))), c_3218, e_3219)), Call(bev_3166, V.Undef, ((V)((ToNum(x1_3215) - ToNum(t_3217)))), Add(y0_3214, t_3217), t_3217, ((V)(((ToNum(y1_3216) - ToNum(y0_3214)) - (2D * ToNum(t_3217))))), c_3218, e_3219));
}, 7, "", true);
reveal_3168 = Fn((V _arrowThis3233, int _argc3221, V x0_3227, V y0_3228, V x1_3229, V y1_3230, V[] _rest3222) => {
V d_3231 = default;
V c_3232 = default;
d_3231 = (_argc3221 > 4 ? _rest3222[0] : V.Undef);
c_3232 = (_argc3221 > 5 ? _rest3222[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(x0_3227).S(" ").V(y0_3228).S("H").V(x1_3229).S("L").N((ToNum(x1_3229) - ToNum(d_3231))).S(" ").V(Add(y0_3228, d_3231)).S("H").V(Add(x0_3227, d_3231)).S("Z\" fill=\"").V(Call(shade_10, V.Undef, c_3232, ((V)(0.62)))).S("\"/><path d=\"M").V(x0_3227).S(" ").V(y0_3228).S("L").V(Add(x0_3227, d_3231)).S(" ").V(Add(y0_3228, d_3231)).S("V").N((ToNum(y1_3230) - ToNum(d_3231))).S("L").V(x0_3227).S(" ").V(y1_3230).S("Z\" fill=\"").V(Call(shade_10, V.Undef, c_3232, ((V)(0.78)))).S("\"/><path d=\"M").V(x1_3229).S(" ").V(y0_3228).S("V").V(y1_3230).S("L").N((ToNum(x1_3229) - ToNum(d_3231))).S(" ").N((ToNum(y1_3230) - ToNum(d_3231))).S("V").V(Add(y0_3228, d_3231)).S("Z\" fill=\"").V(Call(shade_10, V.Undef, c_3232, ((V)(0.95)))).S("\"/><path d=\"M").V(x0_3227).S(" ").V(y1_3230).S("L").V(Add(x0_3227, d_3231)).S(" ").N((ToNum(y1_3230) - ToNum(d_3231))).S("H").N((ToNum(x1_3229) - ToNum(d_3231))).S("L").V(x1_3229).S(" ").V(y1_3230).S("Z\" fill=\"").V(Call(shade_10, V.Undef, c_3232, ((V)(1.06)))).S("\"/>").End()));
}, 6, "", true);
sill_3169 = Fn((V _arrowThis3245, int _argc3234, V x0_3240, V x1_3241, V y_3242, V c_3243, V[] _rest3235) => {
V d_3244 = default;
d_3244 = (_argc3234 > 4 ? _rest3235[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(x0_3240).S("\" y=\"").V(Add(y_3242, ((V)(2.6)))).S("\" width=\"").N((ToNum(x1_3241) - ToNum(x0_3240))).S("\" height=\"2\" fill=\"#000000\" opacity=\"0.22\" filter=\"url(#b1)\"/><path d=\"M").V(Add(x0_3240, d_3244)).S(" ").N((ToNum(y_3242) - ToNum(d_3244))).S("H").N((ToNum(x1_3241) - ToNum(d_3244))).S("L").V(x1_3241).S(" ").V(y_3242).S("H").V(x0_3240).S("Z\" fill=\"").V(Call(shade_10, V.Undef, c_3243, ((V)(1.08)))).S("\"/><rect x=\"").V(x0_3240).S("\" y=\"").V(y_3242).S("\" width=\"").N((ToNum(x1_3241) - ToNum(x0_3240))).S("\" height=\"3\" fill=\"").V(c_3243).S("\"/><rect x=\"").V(x0_3240).S("\" y=\"").V(y_3242).S("\" width=\"").N((ToNum(x1_3241) - ToNum(x0_3240))).S("\" height=\"0.4\" fill=\"#ffffff\" opacity=\"0.5\"/><rect x=\"").V(x0_3240).S("\" y=\"").V(Add(y_3242, ((V)(2.6)))).S("\" width=\"").N((ToNum(x1_3241) - ToNum(x0_3240))).S("\" height=\"0.4\" fill=\"#000000\" opacity=\"0.2\"/>").End()));
}, 5, "", true);
cloud_3170 = Fn((V _arrowThis3256, int _argc3246, V x_3252, V y_3253, V k_3254, V c_3255, V[] _rest3247) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(f1_16, V.Undef, x_3252)).S(" ").V(Call(f1_16, V.Undef, y_3253)).S(") scale(").V(Call(n4_17, V.Undef, k_3254)).S(")\"><ellipse cx=\"0.6\" cy=\"1.4\" rx=\"7\" ry=\"2.2\" fill=\"").V(Call(shade_10, V.Undef, c_3255, ((V)(0.86)))).S("\"/><ellipse rx=\"7\" ry=\"2.6\" fill=\"").V(c_3255).S("\"/><circle cx=\"-3\" cy=\"-1.6\" r=\"3\" fill=\"").V(c_3255).S("\"/><circle cx=\"1.4\" cy=\"-2.8\" r=\"3.8\" fill=\"").V(c_3255).S("\"/><circle cx=\"4.8\" cy=\"-0.9\" r=\"2.5\" fill=\"").V(c_3255).S("\"/><circle cx=\"0.4\" cy=\"-3.6\" r=\"1.6\" fill=\"#ffffff\" opacity=\"0.6\"/></g>").End()));
}, 4, "", true);
drift_3171 = Fn((V _arrowThis3266, int _argc3257, V q_3263, V w_3264, V d_3265, V _a3262, V[] _rest3258) => {
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(at_47, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;").V(Call(f1_16, V.Undef, w_3264)).S(" 0").End())), d_3265)).V(q_3263).S("<g transform=\"translate(").V(Call(f1_16, V.Undef, ((V)((-ToNum(w_3264)))))).S(" 0)\">").V(q_3263).S("</g></g>").End()));
}, 3, "", true);
sway_3172 = Fn((V _arrowThis3280, int _argc3267, V x_3273, V y_3274, V k_3275, V a_3276, V[] _rest3268) => {
V d_3277 = default;
V ph_3278 = default;
V inner_3279 = default;
d_3277 = (_argc3267 > 4 ? _rest3268[0] : V.Undef);
ph_3278 = (_argc3267 > 5 ? _rest3268[1] : V.Undef);
inner_3279 = (_argc3267 > 6 ? _rest3268[2] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(f1_16, V.Undef, x_3273)).S(" ").V(Call(f1_16, V.Undef, y_3274)).S(") scale(").V(Call(n4_17, V.Undef, k_3275)).S(")\"><g>").V(Call(at_47, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().N((-ToNum(a_3276))).S(" 0 0;").V(a_3276).S(" 0 0;").N((-ToNum(a_3276))).S(" 0 0").End())), d_3277, ((V)((-ToNum(ph_3278)))), Call(SPL_15, V.Undef, ((V)(2D))))).V(inner_3279).S("</g></g>").End()));
}, 7, "", true);
tree_3173 = Fn((V _arrowThis3292, int _argc3281, V x_3287, V y_3288, V k_3289, V c_3290, V[] _rest3282) => {
V ph_3291 = default;
ph_3291 = (_argc3281 > 4 ? _rest3282[0] : V.Undef);
return Add(Call(sway_3172, V.Undef, x_3287, y_3288, k_3289, ((V)(0D)), ((V)(1D)), ((V)(0D)), ((V)("<path d=\"M-1 0L-0.7 -10H0.7L1 0Z\" fill=\"#6a4a2e\"/>"))), Call(sway_3172, V.Undef, x_3287, ((V)((ToNum(y_3288) - (8D * ToNum(k_3289))))), k_3289, ((V)(2.5)), Add(((V)(5D)), ph_3291), ph_3291, ((V)(JsStrBuf.Begin().S("<circle cx=\"-3.6\" cy=\"-3\" r=\"4.6\" fill=\"").V(Call(shade_10, V.Undef, c_3290, ((V)(0.85)))).S("\"/><circle cx=\"3.4\" cy=\"-3.6\" r=\"4.4\" fill=\"").V(Call(shade_10, V.Undef, c_3290, ((V)(0.9)))).S("\"/><circle cy=\"-7\" r=\"5.4\" fill=\"").V(c_3290).S("\"/><circle cx=\"-1.6\" cy=\"-8.6\" r=\"2.2\" fill=\"").V(Call(shade_10, V.Undef, c_3290, ((V)(1.2)))).S("\"/><circle cx=\"2.6\" cy=\"-5\" r=\"1.8\" fill=\"").V(Call(shade_10, V.Undef, c_3290, ((V)(1.12)))).S("\"/>").End()))));
}, 5, "", true);
glassRef_3174 = Fn((V _arrowThis3303, int _argc3293, V x_3299, V y_3300, V w_3301, V h_3302, V[] _rest3294) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(x_3299).S("\" y=\"").V(y_3300).S("\" width=\"").V(w_3301).S("\" height=\"").V(h_3302).S("\" fill=\"url(#gref)\"/><path d=\"M").V(Call(f1_16, V.Undef, Add(x_3299, ((V)((ToNum(w_3301) * 0.2)))))).S(" ").V(y_3300).S("L").V(Call(f1_16, V.Undef, Add(x_3299, ((V)((ToNum(w_3301) * 0.05)))))).S(" ").V(Add(y_3300, h_3302)).S("H").V(Call(f1_16, V.Undef, Add(x_3299, ((V)((ToNum(w_3301) * 0.12)))))).S("L").V(Call(f1_16, V.Undef, Add(x_3299, ((V)((ToNum(w_3301) * 0.27)))))).S(" ").V(y_3300).S("Z\" fill=\"#ffffff\" opacity=\"0.08\"/>").End()));
}, 4, "", true);
pot_3175 = Fn((V _arrowThis3315, int _argc3304, V x_3310, V y_3311, V w_3312, V h_3313, V[] _rest3305) => {
double t_3316 = 0;
V rim_3314 = default;
rim_3314 = (_argc3304 > 4 ? _rest3305[0] : V.Undef);
t_3316 = (ToNum(w_3312) * 0.8);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, x_3310)).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(y_3311, h_3313))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3312) * 0.55))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3312) * 0.12))))).S("\" fill=\"#000000\" opacity=\"0.28\" filter=\"url(#b1)\"/><path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3310) - (ToNum(w_3312) / 2D)))))).S(" ").V(Call(f1_16, V.Undef, y_3311)).S("L").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3310) - (t_3316 / 2D)))))).S(" ").V(Call(f1_16, V.Undef, Add(y_3311, h_3313))).S("H").V(Call(f1_16, V.Undef, Add(x_3310, ((V)((t_3316 / 2D)))))).S("L").V(Call(f1_16, V.Undef, Add(x_3310, ((V)((ToNum(w_3312) / 2D)))))).S(" ").V(Call(f1_16, V.Undef, y_3311)).S("Z\" fill=\"url(#tc)\"/>").S("<rect x=\"").V(Call(f1_16, V.Undef, ((V)(((ToNum(x_3310) - (ToNum(w_3312) / 2D)) - (ToNum(w_3312) * 0.06)))))).S("\" y=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(y_3311) - (ToNum(h_3313) * 0.2)))))).S("\" width=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3312) * 1.12))))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(h_3313) * 0.24))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3312) * 0.04))))).S("\" fill=\"").V((rim_3314 is var _t3317 && Truthy(_t3317) ? _t3317 : ((V)("#c8744a")))).S("\"/><rect x=\"").V(Call(f1_16, V.Undef, ((V)(((ToNum(x_3310) - (ToNum(w_3312) / 2D)) - (ToNum(w_3312) * 0.06)))))).S("\" y=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(y_3311) - (ToNum(h_3313) * 0.2)))))).S("\" width=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3312) * 1.12))))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(h_3313) * 0.06))))).S("\" fill=\"#f0b088\" opacity=\"0.7\"/><rect x=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3310) - (ToNum(w_3312) / 2D)))))).S("\" y=\"").V(Call(f1_16, V.Undef, Add(y_3311, ((V)((ToNum(h_3313) * 0.04)))))).S("\" width=\"").V(Call(f1_16, V.Undef, w_3312)).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(h_3313) * 0.08))))).S("\" fill=\"#000000\" opacity=\"0.18\"/>").S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3310) - (ToNum(w_3312) * 0.18)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(y_3311, ((V)((ToNum(h_3313) * 0.55)))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3312) * 0.08))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(h_3313) * 0.25))))).S("\" fill=\"#f4b890\" opacity=\"0.35\"/><ellipse cx=\"").V(Call(f1_16, V.Undef, Add(x_3310, ((V)((ToNum(w_3312) * 0.2)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(y_3311, ((V)((ToNum(h_3313) * 0.7)))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3312) * 0.12))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(h_3313) * 0.12))))).S("\" fill=\"#e8e4d4\" opacity=\"0.25\"/>").End()));
return default;
}, 5, "", true);
HB_3176 = NewObj(6).Put("basil", Fn((V _arrowThis3324, int _argc3318, V _a3320, V _a3321, V _a3322, V _a3323, V[] _rest3319) => {
JsStrBuf o_3325 = null;
o_3325 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-2.4))), ((V)((-3D))), ((V)((-40D)))), Arr(((V)(2.4)), ((V)((-3.4))), ((V)(40D))), Arr(((V)((-1.6))), ((V)((-6D))), ((V)((-25D)))), Arr(((V)(1.8)), ((V)((-6.4))), ((V)(25D))), Arr(((V)(0D)), ((V)((-8.8))), ((V)(0D))), Arr(((V)((-3.2))), ((V)((-1.4))), ((V)((-70D)))), Arr(((V)(3.2)), ((V)((-1.6))), ((V)(70D))), Arr(((V)((-0.6))), ((V)((-4.6))), ((V)((-8D))))), "forEach", ref _ic[637], Fn((V _arrowThis3340, int _argc3326, V _a3328, V i_3332, V _a3330, V _a3331, V[] _rest3327) => {
V x_3335 = default;
V y_3337 = default;
V a_3339 = default;
{ V _t3333 = ListOf(_a3328);
{ V _t3334 = GetIdx(_t3333, 0D);
x_3335 = _t3334; }
{ V _t3336 = GetIdx(_t3333, 1D);
y_3337 = _t3336; }
{ V _t3338 = GetIdx(_t3333, 2D);
a_3339 = _t3338; }
}
return ((V)(o_3325.S("<path d=\"M0 0Q").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3335) * 0.3))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(y_3337) * 0.6))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3335) * 0.8))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(y_3337) * 0.9))))).S("\" stroke=\"#4a7e32\" stroke-width=\"0.3\" fill=\"none\"/><g transform=\"translate(").V(x_3335).S(" ").V(y_3337).S(") rotate(").V(a_3339).S(")\"><ellipse rx=\"1.5\" ry=\"2.3\" fill=\"").S((NumTruthy((ToNum(i_3332) % 3D)) ? "#5fae42" : "#4e9a36")).S("\"/><path d=\"M0 2.1V-2\" stroke=\"#88c86a\" stroke-width=\"0.18\"/><ellipse cx=\"-0.5\" cy=\"-0.6\" rx=\"0.5\" ry=\"1\" fill=\"#9ad47a\" opacity=\"0.5\"/></g>").Str));
}, 2, "", true));
return ((V)(o_3325.Str));
return default;
}, 0, "basil", true)).Put("rose", Fn((V _arrowThis3347, int _argc3341, V _a3343, V _a3344, V _a3345, V _a3346, V[] _rest3342) => {
JsStrBuf o_3348 = null;
o_3348 = new JsStrBuf("");
InvokeC(Arr(((V)((-24D))), ((V)((-11D))), ((V)(0D)), ((V)(12D)), ((V)(25D))), "forEach", ref _ic[638], Fn((V _arrowThis3357, int _argc3349, V a_3355, V i_3356, V _a3353, V _a3354, V[] _rest3350) => {
double L_3358 = 0;
double r_3359 = 0;
JsStrBuf d_3360 = null;
L_3358 = (9D + ((ToNum(i_3356) % 2D) * 2D));
r_3359 = ((ToNum(a_3355) * PI_11) / 180D);
d_3360 = JsStrBuf.Local("");
{
double t_3361 = 0;
t_3361 = 1.4;
while (true) {
if (!((t_3361 < L_3358))) break;
double x_3363 = 0;
double y_3364 = 0;
x_3363 = (FdLibm.Sin(r_3359) * t_3361);
y_3364 = ((-FdLibm.Cos(r_3359)) * t_3361);
d_3360.S("M").V(Call(f1_16, V.Undef, ((V)(x_3363)))).S(" ").V(Call(f1_16, V.Undef, ((V)(y_3364)))).S("l").V(Call(f1_16, V.Undef, ((V)((((-1.1) * FdLibm.Cos(r_3359)) - (0.5 * FdLibm.Sin(r_3359))))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((((-1.1) * FdLibm.Sin(r_3359)) + (0.5 * FdLibm.Cos(r_3359))) - 0.6))))).S("M").V(Call(f1_16, V.Undef, ((V)(x_3363)))).S(" ").V(Call(f1_16, V.Undef, ((V)(y_3364)))).S("l").V(Call(f1_16, V.Undef, ((V)(((1.1 * FdLibm.Cos(r_3359)) - (0.5 * FdLibm.Sin(r_3359))))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((((1.1 * FdLibm.Sin(r_3359)) - (0.5 * FdLibm.Cos(r_3359))) + 0.2) - 0.6))))).S("");
t_3361 = (t_3361 + 0.8);
}
}
o_3348.S("<path d=\"M0 0L").V(Call(f1_16, V.Undef, ((V)((FdLibm.Sin(r_3359) * L_3358))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-FdLibm.Cos(r_3359)) * L_3358))))).S("\" stroke=\"#6a5a3e\" stroke-width=\"0.35\"/><path d=\"").S(d_3360.Str).S("\" stroke=\"").S((NumTruthy((ToNum(i_3356) % 2D)) ? "#47664c" : "#56785a")).S("\" stroke-width=\"0.34\" stroke-linecap=\"round\"/>");
return default;
}, 2, "", true));
return ((V)(o_3348.Str));
return default;
}, 0, "rose", true)).Put("chive", Fn((V _arrowThis3371, int _argc3365, V _a3367, V _a3368, V _a3369, V _a3370, V[] _rest3366) => {
JsStrBuf o_3372 = null;
o_3372 = new JsStrBuf("");
{
double i_3373 = 0;
i_3373 = 0D;
while (true) {
if (!((i_3373 < 12D))) break;
double a_3375 = 0;
double L_3376 = 0;
a_3375 = ((i_3373 - 5.5) * 0.12);
L_3376 = (8D + ((i_3373 * 7D) % 4D));
o_3372.S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(((i_3373 - 5.5) * 0.25))))).S(" 0Q").V(Call(f1_16, V.Undef, ((V)(((FdLibm.Sin(a_3375) * L_3376) * 0.5))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-L_3376) * 0.6))))).S(" ").V(Call(f1_16, V.Undef, ((V)((FdLibm.Sin(a_3375) * L_3376))))).S(" ").V(Call(f1_16, V.Undef, ((V)((-L_3376))))).S("\" stroke=\"").S((NumTruthy((i_3373 % 3D)) ? "#5c9a3c" : "#4c8a30")).S("\" stroke-width=\"0.42\" fill=\"none\" stroke-linecap=\"round\"/>");
i_3373++;
}
}
InvokeC(Arr(Arr(((V)((-1.6))), ((V)((-10.2)))), Arr(((V)(1.4)), ((V)((-11D))))), "forEach", ref _ic[639], Fn((V _arrowThis3388, int _argc3377, V _a3379, V _a3380, V _a3381, V _a3382, V[] _rest3378) => {
V x_3385 = default;
V y_3387 = default;
{ V _t3383 = ListOf(_a3379);
{ V _t3384 = GetIdx(_t3383, 0D);
x_3385 = _t3384; }
{ V _t3386 = GetIdx(_t3383, 1D);
y_3387 = _t3386; }
}
return ((V)(o_3372.S("<circle cx=\"").V(x_3385).S("\" cy=\"").V(y_3387).S("\" r=\"1.3\" fill=\"#b07ac2\"/><circle cx=\"").N((ToNum(x_3385) - 0.4)).S("\" cy=\"").N((ToNum(y_3387) - 0.4)).S("\" r=\"0.6\" fill=\"#d4a8e0\"/>").Str));
}, 1, "", true));
return ((V)(o_3372.Str));
return default;
}, 0, "chive", true)).Put("thyme", Fn((V _arrowThis3395, int _argc3389, V _a3391, V _a3392, V _a3393, V _a3394, V[] _rest3390) => {
V Q_3396 = default;
JsStrBuf o_3397 = null;
Q_3396 = Call(rng_13, V.Undef, ((V)("thy")));
o_3397 = JsStrBuf.Local("");
{
double i_3398 = 0;
i_3398 = 0D;
while (true) {
if (!((i_3398 < 46D))) break;
double a_3400 = 0;
double d_3401 = 0;
a_3400 = (PI_11 * (0.08 + (0.84 * ToNum(Call(Q_3396, V.Undef)))));
d_3401 = (System.Math.Sqrt(ToNum(Call(Q_3396, V.Undef))) * 4.6);
o_3397.S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)((((-FdLibm.Cos(a_3400)) * d_3401) * 1.2))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(((-FdLibm.Sin(a_3400)) * d_3401))))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.42 + (ToNum(Call(Q_3396, V.Undef)) * 0.3)))))).S("\" fill=\"").S((LtN(Call(Q_3396, V.Undef), 0.5) ? "#6f8f4a" : "#8aa65a")).S("\"/>");
i_3398++;
}
}
{
double i_3402 = 0;
i_3402 = 0D;
while (true) {
if (!((i_3402 < 6D))) break;
o_3397.S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(((ToNum(Call(Q_3396, V.Undef)) - 0.5) * 8D))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(((-2.5) - (ToNum(Call(Q_3396, V.Undef)) * 2.4)))))).S("\" r=\"0.35\" fill=\"#e2b8d8\"/>");
i_3402++;
}
}
return ((V)(o_3397.Str));
return default;
}, 0, "thyme", true)).Put("mint", Fn((V _arrowThis3410, int _argc3404, V _a3406, V _a3407, V _a3408, V _a3409, V[] _rest3405) => {
JsStrBuf o_3411 = null;
o_3411 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-2.6))), ((V)((-2.6))), ((V)((-45D)))), Arr(((V)(2.6)), ((V)((-2.8))), ((V)(45D))), Arr(((V)((-1.4))), ((V)((-6.2))), ((V)((-20D)))), Arr(((V)(1.6)), ((V)((-6.6))), ((V)(22D))), Arr(((V)(0D)), ((V)((-9.4))), ((V)(0D))), Arr(((V)((-3.4))), ((V)((-5D))), ((V)((-55D))))), "forEach", ref _ic[640], Fn((V _arrowThis3425, int _argc3412, V _a3414, V _a3415, V _a3416, V _a3417, V[] _rest3413) => {
V x_3420 = default;
V y_3422 = default;
V a_3424 = default;
{ V _t3418 = ListOf(_a3414);
{ V _t3419 = GetIdx(_t3418, 0D);
x_3420 = _t3419; }
{ V _t3421 = GetIdx(_t3418, 1D);
y_3422 = _t3421; }
{ V _t3423 = GetIdx(_t3418, 2D);
a_3424 = _t3423; }
}
return ((V)(o_3411.S("<path d=\"M0 0L").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3420) * 0.7))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(y_3422) * 0.8))))).S("\" stroke=\"#5a8a3a\" stroke-width=\"0.35\"/><g transform=\"translate(").V(x_3420).S(" ").V(y_3422).S(") rotate(").V(a_3424).S(")\"><ellipse rx=\"1.8\" ry=\"2.4\" fill=\"#72c46a\"/><ellipse rx=\"1.8\" ry=\"2.4\" fill=\"none\" stroke=\"#a8e0a0\" stroke-width=\"0.25\" stroke-dasharray=\"0.5 0.4\"/><path d=\"M0 2.2V-2.2M0 -0.4l-1 -0.8M0 0.6l1 -0.8\" stroke=\"#4a8a40\" stroke-width=\"0.16\"/></g>").Str));
}, 1, "", true));
return ((V)(o_3411.Str));
return default;
}, 0, "mint", true)).Put("pars", Fn((V _arrowThis3432, int _argc3426, V _a3428, V _a3429, V _a3430, V _a3431, V[] _rest3427) => {
JsStrBuf o_3433 = null;
o_3433 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-3D))), ((V)((-6D)))), Arr(((V)((-1.2))), ((V)((-8.6)))), Arr(((V)(1D)), ((V)((-9D)))), Arr(((V)(3D)), ((V)((-6.4)))), Arr(((V)(0D)), ((V)((-5D))))), "forEach", ref _ic[642], Fn((V _arrowThis3446, int _argc3434, V _a3436, V i_3440, V _a3438, V _a3439, V[] _rest3435) => {
V x_3443 = default;
V y_3445 = default;
{ V _t3441 = ListOf(_a3436);
{ V _t3442 = GetIdx(_t3441, 0D);
x_3443 = _t3442; }
{ V _t3444 = GetIdx(_t3441, 1D);
y_3445 = _t3444; }
}
o_3433.S("<path d=\"M0 0Q").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3443) * 0.4))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(y_3445) * 0.5))))).S(" ").V(x_3443).S(" ").V(y_3445).S("\" stroke=\"#4e8a36\" stroke-width=\"0.3\" fill=\"none\"/>");
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)((-1D))), ((V)(0.5))), Arr(((V)(1D)), ((V)(0.4))), Arr(((V)((-0.5))), ((V)((-0.9)))), Arr(((V)(0.6)), ((V)((-0.8)))), Arr(((V)(0D)), ((V)(1D)))), "forEach", ref _ic[641], Fn((V _arrowThis3458, int _argc3447, V _a3449, V _a3450, V _a3451, V _a3452, V[] _rest3448) => {
V dx_3455 = default;
V dy_3457 = default;
{ V _t3453 = ListOf(_a3449);
{ V _t3454 = GetIdx(_t3453, 0D);
dx_3455 = _t3454; }
{ V _t3456 = GetIdx(_t3453, 1D);
dy_3457 = _t3456; }
}
return ((V)(o_3433.S("<circle cx=\"").V(Call(f1_16, V.Undef, Add(x_3443, ((V)((ToNum(dx_3455) * 1.2)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(y_3445, ((V)((ToNum(dy_3457) * 1.1)))))).S("\" r=\"0.85\" fill=\"").S((NumTruthy((ToNum(i_3440) % 2D)) ? "#3f8f3a" : "#4a9c42")).S("\"/>").Str));
}, 1, "", true));
o_3433.S("<circle cx=\"").N((ToNum(x_3443) - 0.4)).S("\" cy=\"").N((ToNum(y_3445) - 0.6)).S("\" r=\"0.4\" fill=\"#8fcf70\" opacity=\"0.6\"/>");
return default;
}, 2, "", true));
return ((V)(o_3433.Str));
return default;
}, 0, "pars", true)).V;
herb_3177 = Fn((V _arrowThis3470, int _argc3459, V k_3465, V x_3466, V y_3467, V sc_3468, V[] _rest3460) => {
V ph_3469 = default;
ph_3469 = (_argc3459 > 4 ? _rest3460[0] : V.Undef);
return Call(sway_3172, V.Undef, x_3466, y_3467, sc_3468, ((V)((2.2 + (ToNum(ph_3469) % 1.3)))), ((V)((4.2 + (ToNum(ph_3469) * 0.7)))), ph_3469, InvokeK(HB_3176, k_3465));
}, 5, "", true);
Set(WIN_3164, "khop", Fn((V _arrowThis3477, int _argc3471, V _a3473, V _a3474, V _a3475, V _a3476, V[] _rest3472) => {
V FC_3478 = default;
V R_3479 = default;
double GX_3480 = 0;
double GY0_3481 = 0;
double GY1_3482 = 0;
JsStrBuf s_3483 = null;
JsStrBuf sc_3484 = null;
FC_3478 = ((V)("#7a8270"));
R_3479 = Call(rng_13, V.Undef, ((V)("khop")));
GX_3480 = 25.6;
GY0_3481 = (-27.6);
GY1_3482 = (-8.4);
s_3483 = new JsStrBuf(JsStrBuf.Begin().S("<defs>").V(WDEF_3165).S("<linearGradient id=\"k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c3ccce\"/><stop offset=\"1\" stop-color=\"#e4e6da\"/></linearGradient><linearGradient id=\"gr\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8a8468\" stop-opacity=\"0.05\"/><stop offset=\"1\" stop-color=\"#6a6248\" stop-opacity=\"0.4\"/></linearGradient>").S("<pattern id=\"ms\" width=\"0.7\" height=\"0.7\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0.35H0.7M0.35 0V0.7\" stroke=\"#5a4030\" stroke-width=\"0.1\" stroke-opacity=\"0.55\"/></pattern><clipPath id=\"gc\"><rect x=\"").N((-GX_3480)).S("\" y=\"").N(GY0_3481).S("\" width=\"").N((2D * GX_3480)).S("\" height=\"").N((GY1_3482 - GY0_3481)).S("\"/></clipPath><clipPath id=\"sc\"><path d=\"M-25.6 -27.6H18L25.6 -21V-8.4H-25.6Z\"/></clipPath></defs>").End());
s_3483.S("<g filter=\"url(#b2)\"><path d=\"M-22 -2Q-21 3 -22.6 7M-8 -2Q-7.4 2 -8.6 5M14 -2Q15 4 13.6 8M26 -2Q26.6 1 25.8 4\" stroke=\"#9a5a2a\" stroke-width=\"1.6\" fill=\"none\" opacity=\"0.45\"/></g><path d=\"M-22 -2Q-21 3 -22.6 7M14 -2Q15 4 13.6 8\" stroke=\"#7a3e18\" stroke-width=\"0.4\" fill=\"none\" opacity=\"0.5\"/>");
s_3483.S("<rect x=\"-34\" y=\"-36\" width=\"68\" height=\"36\" fill=\"#000000\" opacity=\"0.2\" filter=\"url(#b2)\"/>").V(Call(ring_3167, V.Undef, ((V)((-33D))), ((V)((-35D))), ((V)(33D)), ((V)((-1.6))), ((V)(3.4)), FC_3478, ((V)(0.8)))).V(Call(reveal_3168, V.Undef, ((V)((-29.6))), ((V)((-31.6))), ((V)(29.6)), ((V)((-5D))), ((V)(3.4)), ((V)("#a19b90"))));
sc_3484 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-27\" y=\"-29\" width=\"54\" height=\"22\" fill=\"url(#k)\"/>").V(Call(drift_3171, V.Undef, Add(Call(cloud_3170, V.Undef, ((V)((-14D))), ((V)((-25D))), ((V)(0.7)), ((V)("#eef0ee"))), Call(cloud_3170, V.Undef, ((V)(12D)), ((V)((-26.4))), ((V)(0.5)), ((V)("#e8ebea")))), ((V)(54D)), ((V)(52D)))).End());
sc_3484.S("<path d=\"M-27 -17Q-14 -18.4 0 -17.2T27 -17.6V-7H-27Z\" fill=\"#5a4632\"/><path d=\"M-27 -14Q-10 -15 4 -14.2T27 -14.6V-7H-27Z\" fill=\"#4a3826\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis3491, int _argc3485, V _a3487, V _a3488, V _a3489, V _a3490, V[] _rest3486) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(((-27D) + (ToNum(Call(R_3479, V.Undef)) * 54D)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(((-14D) + (ToNum(Call(R_3479, V.Undef)) * 6D)))))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_3479, V.Undef)) * 0.5)))))).S("\" fill=\"").S((LtN(Call(R_3479, V.Undef), 0.5) ? "#6e5a44" : "#3a2c1e")).S("\"/>").End()));
}, 0, "", true)), "join", ref _ic[643], ((V)(""))));
sc_3484.S("<g>").V(Call(at_47, V.Undef, ((V)("translate")), ((V)("-40 0;-40 0;40 0;40 0")), ((V)(26D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.35;0.85;1\"")))).S("<g transform=\"translate(0 -17.2)\"><path d=\"M0 0l-0.4 1.4M1 0l0.4 1.4\" stroke=\"#d07a7a\" stroke-width=\"0.3\"/><ellipse cy=\"-1.6\" rx=\"2.6\" ry=\"1.7\" fill=\"#8a8e98\"/><path d=\"M-2.4 -1.8L-4.4 -1.2L-2.2 -0.6Z\" fill=\"#5a5e68\"/><path d=\"M-1.2 -2.2Q0 -2.8 1.2 -2\" stroke=\"#6a6e78\" stroke-width=\"0.5\" fill=\"none\"/>").S("<g>").V(Call(at_47, V.Undef, ((V)("translate")), ((V)("0 0;0.6 0.5;0 0")), ((V)(0.6)))).S("<path d=\"M1.4 -2.4Q2.2 -3.4 2.4 -4\" stroke=\"#5a8a7a\" stroke-width=\"1.1\" fill=\"none\"/><circle cx=\"2.6\" cy=\"-4.4\" r=\"0.95\" fill=\"#7a7e88\"/><circle cx=\"2.9\" cy=\"-4.6\" r=\"0.2\" fill=\"#e88a30\"/><path d=\"M3.4 -4.3l0.7 0.2l-0.7 0.2Z\" fill=\"#3a3a3a\"/></g></g></g>");
sc_3484.S("<g>").V(Call(at_47, V.Undef, ((V)("translate")), ((V)("-20 0;20 0")), ((V)(70D)))).S("<g transform=\"translate(0 -16.6)\"><path d=\"M-1.4 0H1.6Q2.2 -0.6 2 -1\" stroke=\"#a89a7a\" stroke-width=\"0.6\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"-0.2\" cy=\"-0.9\" r=\"1\" fill=\"#9a6a3a\"/><path d=\"M-0.2 -0.9m-0.5 0a0.5 0.5 0 1 1 0.7 0.3\" stroke=\"#6a4420\" stroke-width=\"0.2\" fill=\"none\"/><path d=\"M1.9 -1l0.4 -0.7M2.1 -0.9l0.6 -0.4\" stroke=\"#a89a7a\" stroke-width=\"0.12\"/></g></g>");
{
double i_3492 = 0;
i_3492 = 0D;
while (true) {
if (!((i_3492 < 26D))) break;
V x_3494 = default;
double h_3495 = 0;
double b_3496 = 0;
x_3494 = Add(((V)(((-26D) + (i_3492 * 2.05)))), Call(R_3479, V.Undef));
h_3495 = (2.5 + (ToNum(Call(R_3479, V.Undef)) * 5.5));
b_3496 = ((ToNum(Call(R_3479, V.Undef)) - 0.5) * 2D);
sc_3484.V(Call(sway_3172, V.Undef, x_3494, ((V)(((-16.4) + (ToNum(Call(R_3479, V.Undef)) * 0.8)))), ((V)(1D)), ((V)((4D + (ToNum(Call(R_3479, V.Undef)) * 3D)))), ((V)((2.6 + (ToNum(Call(R_3479, V.Undef)) * 2D)))), ((V)((ToNum(Call(R_3479, V.Undef)) * 3D))), ((V)(JsStrBuf.Begin().S("<path d=\"M-0.35 0Q").V(Call(f1_16, V.Undef, ((V)((b_3496 * 0.5))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-h_3495) * 0.6))))).S(" ").V(Call(f1_16, V.Undef, ((V)(b_3496)))).S(" ").V(Call(f1_16, V.Undef, ((V)((-h_3495))))).S("Q").V(Call(f1_16, V.Undef, ((V)(((b_3496 * 0.4) + 0.3))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-h_3495) * 0.5))))).S(" 0.35 0Z\" fill=\"").S((NumTruthy((i_3492 % 3D)) ? "#6e9a48" : "#5a8a3a")).S("\"/>").End()))));
i_3492++;
}
}
sc_3484.V(Call(sway_3172, V.Undef, ((V)((-9D))), ((V)((-16D))), ((V)(1D)), ((V)(5D)), ((V)(3.4)), ((V)(0.4)), ((V)(JsStrBuf.Begin().S("<path d=\"M0 0Q0.6 -4 0.2 -8\" stroke=\"#7a9a4a\" stroke-width=\"0.3\" fill=\"none\"/><circle cx=\"0.2\" cy=\"-8.6\" r=\"1.9\" fill=\"#ffffff\" opacity=\"0.55\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(12D)), Fn((V _arrowThis3504, int _argc3497, V i_3503, V _a3500, V _a3501, V _a3502, V[] _rest3498) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0.2 -8.6l").V(Call(f1_16, V.Undef, ((V)((1.8 * FdLibm.Cos(((ToNum(i_3503) * PI_11) / 6D))))))).S(" ").V(Call(f1_16, V.Undef, ((V)((1.8 * FdLibm.Sin(((ToNum(i_3503) * PI_11) / 6D))))))).S("\" stroke=\"#ffffff\" stroke-width=\"0.1\" opacity=\"0.8\"/>").End()));
}, 1, "", true)), "join", ref _ic[644], ((V)("")))).S("<circle cx=\"0.2\" cy=\"-8.6\" r=\"0.4\" fill=\"#b8a878\"/>").End()))));
sc_3484.V(Call(sway_3172, V.Undef, ((V)(17D)), ((V)((-16.2))), ((V)(1D)), ((V)(3D)), ((V)(4D)), ((V)(1D)), ((V)(JsStrBuf.Begin().S("<path d=\"M0 0V-4.6\" stroke=\"#6a8a3a\" stroke-width=\"0.3\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis3512, int _argc3505, V i_3511, V _a3508, V _a3509, V _a3510, V[] _rest3506) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)((0.9 * FdLibm.Cos(((ToNum(i_3511) * PI_11) / 5D))))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(((-5.2) + (0.9 * FdLibm.Sin(((ToNum(i_3511) * PI_11) / 5D)))))))).S("\" rx=\"0.55\" ry=\"0.3\" transform=\"rotate(").N((ToNum(i_3511) * 36D)).S(" ").V(Call(f1_16, V.Undef, ((V)((0.9 * FdLibm.Cos(((ToNum(i_3511) * PI_11) / 5D))))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-5.2) + (0.9 * FdLibm.Sin(((ToNum(i_3511) * PI_11) / 5D)))))))).S(")\" fill=\"#f2c83a\"/>").End()));
}, 1, "", true)), "join", ref _ic[645], ((V)("")))).S("<circle cy=\"-5.2\" r=\"0.55\" fill=\"#d89a2a\"/>").End()))));
sc_3484.S("<g clip-path=\"url(#sc)\"><rect x=\"-26\" y=\"-28\" width=\"52\" height=\"20\" fill=\"url(#ms)\"/><rect x=\"-26\" y=\"-28\" width=\"52\" height=\"20\" fill=\"#6a4a30\" opacity=\"0.1\"/>").V(Call(lblotW_3178, V.Undef, R_3479)).S("</g><path d=\"M18 -27.6L25.6 -21L21.8 -22.4Q19.6 -25 18 -27.6Z\" fill=\"url(#ms)\" stroke=\"#6a4a30\" stroke-width=\"0.12\"/><path d=\"M18 -27.6L25.6 -21\" stroke=\"#5a4030\" stroke-width=\"0.12\" stroke-dasharray=\"0.3 0.25\"/>");
s_3483.S("<g clip-path=\"url(#gc)\">").S(sc_3484.Str).S("<rect x=\"-27\" y=\"-29\" width=\"54\" height=\"22\" fill=\"url(#gr)\"/><rect x=\"-27\" y=\"-29\" width=\"54\" height=\"22\" fill=\"#a49c7c\" opacity=\"0.14\"/>").V(Call(glassRef_3174, V.Undef, ((V)((-25.6))), ((V)((-27.6))), ((V)(51.2)), ((V)(19.2)))).V(InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis3519, int _argc3513, V _a3515, V _a3516, V _a3517, V _a3518, V[] _rest3514) => {
double x_3520 = 0;
x_3520 = ((-24D) + (ToNum(Call(R_3479, V.Undef)) * 48D));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(x_3520)))).S(" -27.4Q").V(Call(f1_16, V.Undef, ((V)((x_3520 + 0.3))))).S(" -20 ").V(Call(f1_16, V.Undef, ((V)((x_3520 - 0.2))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-14D) + (ToNum(Call(R_3479, V.Undef)) * 5D)))))).S("\" stroke=\"#8a7e5a\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_3479, V.Undef)) * 0.4)))))).S("\" fill=\"none\" opacity=\"0.18\"/>").End()));
return default;
}, 0, "", true)), "join", ref _ic[646], ((V)("")))).S("</g>");
s_3483.S("<rect x=\"-25.6\" y=\"-27.6\" width=\"51.2\" height=\"1.4\" fill=\"#2a2a24\" opacity=\"0.5\"/>").V(Call(ring_3167, V.Undef, ((V)((-26.2))), ((V)((-26.4))), ((V)(26.2)), ((V)((-8D))), ((V)(1.9)), Call(shade_10, V.Undef, FC_3478, ((V)(0.95))), ((V)(0.5)))).V(Call(bev_3166, V.Undef, ((V)((-26.6))), ((V)((-27.4))), ((V)(53.2)), ((V)(2.4)), Call(shade_10, V.Undef, FC_3478, ((V)(1.05))), ((V)(0.5))));
InvokeC(Arr(((V)((-24.4))), ((V)(24.4))), "forEach", ref _ic[647], Fn((V _arrowThis3528, int _argc3521, V x_3527, V _a3524, V _a3525, V _a3526, V[] _rest3522) => {
return ((V)(s_3483.S("<path d=\"M").V(x_3527).S(" -26L").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3527) * 1.06))))).S(" -29.2\" stroke=\"#4a4a44\" stroke-width=\"0.55\"/><circle cx=\"").V(x_3527).S("\" cy=\"-26\" r=\"0.4\" fill=\"#3a3a34\"/>").Str));
}, 1, "", true));
s_3483.S("<g transform=\"translate(0 -26.2)\"><rect x=\"-2.4\" y=\"-0.8\" width=\"4.8\" height=\"1.6\" rx=\"0.4\" fill=\"#8a7a5a\"/><path d=\"M-1.6 0.8Q0 2.4 1.6 0.8\" stroke=\"#6a5a3a\" stroke-width=\"0.6\" fill=\"none\"/><circle r=\"0.35\" fill=\"#4a3a20\"/></g>");
s_3483.V(InvokeC(Call(rep_18, V.Undef, ((V)(18D)), Fn((V _arrowThis3535, int _argc3529, V _a3531, V _a3532, V _a3533, V _a3534, V[] _rest3530) => {
V side_3536 = default;
double x_3537 = 0;
double y_3538 = 0;
side_3536 = Call(R_3479, V.Undef);
x_3537 = (LtN(side_3536, 0.5) ? ((-33D) + (ToNum(Call(R_3479, V.Undef)) * 66D)) : (LtN(Call(R_3479, V.Undef), 0.5) ? ((-32.4) + (ToNum(Call(R_3479, V.Undef)) * 2.4)) : (30D + (ToNum(Call(R_3479, V.Undef)) * 2.4))));
y_3538 = (LtN(side_3536, 0.5) ? (LtN(Call(R_3479, V.Undef), 0.5) ? ((-34.6) + (ToNum(Call(R_3479, V.Undef)) * 2.6)) : ((-4.6) + (ToNum(Call(R_3479, V.Undef)) * 2.6))) : ((-32D) + (ToNum(Call(R_3479, V.Undef)) * 28D)));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(x_3537)))).S(" ").V(Call(f1_16, V.Undef, ((V)(y_3538)))).S("l").V(Call(f1_16, V.Undef, ((V)((0.5 + (ToNum(Call(R_3479, V.Undef)) * 0.8)))))).S(" 0.2l-0.2 ").V(Call(f1_16, V.Undef, ((V)((0.5 + (ToNum(Call(R_3479, V.Undef)) * 0.5)))))).S("l").V(Call(f1_16, V.Undef, ((V)(((-0.6) - (ToNum(Call(R_3479, V.Undef)) * 0.8)))))).S(" -0.2Z\" fill=\"").S((LtN(Call(R_3479, V.Undef), 0.5) ? "#8a5a32" : "#9a948a")).S("\" opacity=\"0.85\"/>").End()));
return default;
}, 0, "", true)), "join", ref _ic[648], ((V)(""))));
s_3483.S("<path d=\"M-29.4 -31.4L-22 -31.4M-29.4 -31.4L-29.4 -24.6M-29.4 -31.4L-23.4 -26.2M-27 -31.4Q-27.4 -29 -29.4 -28.6M-24.6 -31.4Q-25.6 -27.6 -29.4 -26.6\" stroke=\"#ffffff\" stroke-width=\"0.1\" fill=\"none\" opacity=\"0.6\"/>");
s_3483.V(Call(sill_3169, V.Undef, ((V)((-35D))), ((V)(35D)), ((V)((-1.6))), ((V)("#aaa49a")), ((V)(1.2)))).S("<g transform=\"translate(8 -2)\"><ellipse rx=\"0.7\" ry=\"0.35\" fill=\"#2a2a26\"/><path d=\"M-0.2 -0.2l-0.8 -0.6M0.2 -0.2l0.8 -0.6\" stroke=\"#b8c4c8\" stroke-width=\"0.35\" opacity=\"0.7\"/></g>");
return NewObj(2).Put("vb", Arr(((V)((-36D))), ((V)((-38D))), ((V)(72D)), ((V)(44D)))).Put("s", ((V)(s_3483.Str))).V;
return default;
}, 0, "", true));
Set(WIN_3164, "kging", Fn((V _arrowThis3545, int _argc3539, V _a3541, V _a3542, V _a3543, V _a3544, V[] _rest3540) => {
V FC_3546 = default;
V R_3547 = default;
JsStrBuf s_3548 = null;
JsStrBuf sc_3549 = null;
V PEG_3550 = default;
JsStrBuf val_3551 = null;
V cur_3552 = default;
FC_3546 = ((V)("#fbf8f1"));
R_3547 = Call(rng_13, V.Undef, ((V)("kgn")));
s_3548 = new JsStrBuf(JsStrBuf.Begin().S("<defs>").V(WDEF_3165).S("<linearGradient id=\"k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#7fbbe8\"/><stop offset=\"1\" stop-color=\"#d6eefa\"/></linearGradient><radialGradient id=\"sun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff8d0\"/><stop offset=\"0.35\" stop-color=\"#fff0a0\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#fff0a0\" stop-opacity=\"0\"/></radialGradient>").S("<pattern id=\"gh\" width=\"2.4\" height=\"2.4\" patternUnits=\"userSpaceOnUse\"><rect width=\"2.4\" height=\"2.4\" fill=\"#fbf6f0\"/><rect width=\"1.2\" height=\"2.4\" fill=\"#d83a3a\" opacity=\"0.5\"/><rect width=\"2.4\" height=\"1.2\" fill=\"#d83a3a\" opacity=\"0.5\"/></pattern>").S("<pattern id=\"fo\" width=\"5\" height=\"40\" patternUnits=\"userSpaceOnUse\"><rect width=\"5\" height=\"40\" fill=\"url(#fg)\"/></pattern><linearGradient id=\"fg\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.2\"/><stop offset=\"0.35\" stop-color=\"#ffffff\" stop-opacity=\"0.16\"/><stop offset=\"0.6\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.22\"/></linearGradient>").S("<linearGradient id=\"br\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0b8\"/><stop offset=\"0.5\" stop-color=\"#d8a848\"/><stop offset=\"1\" stop-color=\"#8a6420\"/></linearGradient><clipPath id=\"gc\"><rect x=\"-36.6\" y=\"-4.6\" width=\"73.2\" height=\"62.6\"/></clipPath></defs>").End());
s_3548.S("<rect x=\"-42\" y=\"-11\" width=\"88\" height=\"80\" fill=\"#000000\" opacity=\"0.18\" filter=\"url(#b2)\"/>").V(Call(ring_3167, V.Undef, ((V)((-43D))), ((V)((-11D))), ((V)(43D)), ((V)(63D)), ((V)(5D)), FC_3546, ((V)(1.2)))).V(Call(bev_3166, V.Undef, ((V)((-46D))), ((V)((-15D))), ((V)(92D)), ((V)(4.6)), FC_3546, ((V)(0.8)))).V(Call(reveal_3168, V.Undef, ((V)((-38D))), ((V)((-6D))), ((V)(38D)), ((V)(63D)), ((V)(1.4)), ((V)("#e3ddd0"))));
sc_3549 = new JsStrBuf(JsStrBuf.Begin().S("<rect x=\"-37\" y=\"-5\" width=\"74\" height=\"64\" fill=\"url(#k)\"/><circle cx=\"-22\" cy=\"2\" r=\"14\" fill=\"url(#sun)\"/><circle cx=\"-22\" cy=\"2\" r=\"3.8\" fill=\"#fff6c8\"/>").V(Call(drift_3171, V.Undef, Add(Call(cloud_3170, V.Undef, ((V)((-6D))), ((V)(8D)), ((V)(0.9)), ((V)("#ffffff"))), Call(cloud_3170, V.Undef, ((V)(24D)), ((V)(3D)), ((V)(0.7)), ((V)("#ffffff")))), ((V)(74D)), ((V)(60D)))).End());
sc_3549.S("<path d=\"M-37 34Q-16 28 2 33T37 30V59H-37Z\" fill=\"#a6d0a0\"/><path d=\"M-37 42Q-8 37 14 42T37 40V59H-37Z\" fill=\"#86b77e\"/>");
sc_3549.V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis3560, int _argc3553, V i_3559, V _a3556, V _a3557, V _a3558, V[] _rest3554) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-36D) + (ToNum(i_3559) * 7.6))).S("\" y=\"35\" width=\"2.2\" height=\"11\" fill=\"#f6f2e8\"/><path d=\"M").N(((-36D) + (ToNum(i_3559) * 7.6))).S(" 35l1.1 -1.4l1.1 1.4\" fill=\"#f6f2e8\"/>").End()));
}, 1, "", true)), "join", ref _ic[649], ((V)("")))).S("<rect x=\"-37\" y=\"38\" width=\"74\" height=\"1.2\" fill=\"#eeeae0\"/><rect x=\"-37\" y=\"43\" width=\"74\" height=\"1.2\" fill=\"#eeeae0\"/>");
sc_3549.V(Call(tree_3173, V.Undef, ((V)(27D)), ((V)(42D)), ((V)(2D)), ((V)("#5f9a4e")), ((V)(0.6))));
sc_3549.S("<g transform=\"translate(20 14)\"><g>").V(Call(at_47, V.Undef, ((V)("rotate")), ((V)("-6 0 0;6 0 0;-6 0 0")), ((V)(3.6)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))).S("<path d=\"M0 0V5\" stroke=\"#6a5a40\" stroke-width=\"0.2\"/><path d=\"M-2.6 6.4L0 4.6L2.6 6.4Z\" fill=\"#b8542e\"/><rect x=\"-1.8\" y=\"6.4\" width=\"3.6\" height=\"3.2\" fill=\"#e8d8a8\" opacity=\"0.9\"/><rect x=\"-1.8\" y=\"8.4\" width=\"3.6\" height=\"1.2\" fill=\"#c8a058\"/><rect x=\"-2.4\" y=\"9.6\" width=\"4.8\" height=\"0.6\" fill=\"#8a5a30\"/>").S("<g opacity=\"0\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0;0;1;1;0;0")), ((V)(14D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.4;0.45;0.75;0.8;1\"")))).S("<g transform=\"translate(-2.6 9.4)\"><ellipse cy=\"-1\" rx=\"1.3\" ry=\"0.9\" fill=\"#3a6ab8\"/><circle cx=\"-0.8\" cy=\"-1.8\" r=\"0.65\" fill=\"#3a6ab8\"/><ellipse cx=\"-0.2\" cy=\"-0.7\" rx=\"0.8\" ry=\"0.5\" fill=\"#f2e8d8\"/><path d=\"M-1.4 -1.8l-0.6 0.2l0.6 0.2Z\" fill=\"#2a2a2a\"/><path d=\"M1 -1l1.4 0.6\" stroke=\"#2a4a88\" stroke-width=\"0.5\"/></g></g></g></g>");
sc_3549.S("<path d=\"M-34 10V34M-34 10H-31\" stroke=\"#8a7a62\" stroke-width=\"0.8\"/><path d=\"M-32 11Q-12 17 10 12\" stroke=\"#ece6da\" stroke-width=\"0.18\" fill=\"none\"/>");
PEG_3550 = Fn((V _arrowThis3569, int _argc3561, V x_3567, V y_3568, V _a3565, V _a3566, V[] _rest3562) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(x_3567) - 0.25))))).S("\" y=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(y_3568) - 0.6))))).S("\" width=\"0.5\" height=\"1.4\" fill=\"#c49a5a\"/>").End()));
}, 2, "", true);
InvokeC(Arr(Arr(((V)((-26D))), ((V)(12.6)), ((V)("shirt"))), Arr(((V)((-16D))), ((V)(14.2)), ((V)("sock"))), Arr(((V)((-12D))), ((V)(14.6)), ((V)("sock"))), Arr(((V)((-4D))), ((V)(14.4)), ((V)("towel")))), "forEach", ref _ic[650], Fn((V _arrowThis3584, int _argc3570, V _a3572, V i_3576, V _a3574, V _a3575, V[] _rest3571) => {
V p_3585 = default;
V x_3579 = default;
V y_3581 = default;
V k_3583 = default;
{ V _t3577 = ListOf(_a3572);
{ V _t3578 = GetIdx(_t3577, 0D);
x_3579 = _t3578; }
{ V _t3580 = GetIdx(_t3577, 1D);
y_3581 = _t3580; }
{ V _t3582 = GetIdx(_t3577, 2D);
k_3583 = _t3582; }
}
p_3585 = V.Undef;
if (SEqS(k_3583, "shirt")) {
p_3585 = ((V)("<path d=\"M-3 0L-5 1.6L-4 3.2L-2.6 2.6V8H2.6V2.6L4 3.2L5 1.6L3 0Q0 1.4 -3 0Z\" fill=\"#f2c14a\"/><path d=\"M-1 0.6Q0 1.6 1 0.6\" stroke=\"#d8a030\" stroke-width=\"0.2\" fill=\"none\"/><path d=\"M-2.6 5H2.6\" stroke=\"#e8b038\" stroke-width=\"0.3\" opacity=\"0.6\"/>"));
} else {
if (SEqS(k_3583, "sock")) {
p_3585 = ((V)(string.Concat("<path d=\"M-0.8 0H0.8V3.8Q0.8 5 2.2 5.2V6.4Q-0.8 6.6 -0.8 4.4Z\" fill=\"", (SEqN(i_3576, 1D) ? "#e86a6a" : "#6aa8e8"), "\"/><rect x=\"-0.8\" width=\"1.6\" height=\"0.8\" fill=\"#ffffff\" opacity=\"0.6\"/>")));
} else {
p_3585 = ((V)("<rect x=\"-3.2\" width=\"6.4\" height=\"8.4\" fill=\"#8cc8c0\"/><rect x=\"-3.2\" y=\"6.6\" width=\"6.4\" height=\"0.8\" fill=\"#ffffff\" opacity=\"0.7\"/><rect x=\"-3.2\" y=\"7.6\" width=\"6.4\" height=\"0.3\" fill=\"#ffffff\" opacity=\"0.7\"/>"));
}
}
sc_3549.S("<g transform=\"translate(").V(x_3579).S(" ").V(y_3581).S(")\"><g>").V(Call(at_47, V.Undef, ((V)("rotate")), ((V)("-5 0 0;6 0 0;-5 0 0")), ((V)((3D + (ToNum(i_3576) * 0.4)))), ((V)(((-ToNum(i_3576)) * 0.7))), Call(SPL_15, V.Undef, ((V)(2D))))).V(p_3585).S("</g>").V(Call(PEG_3550, V.Undef, ((V)((-0.6))), ((V)(0D)))).S("</g>");
return default;
}, 2, "", true));
s_3548.S("<g clip-path=\"url(#gc)\">").S(sc_3549.Str).V(Call(glassRef_3174, V.Undef, ((V)((-37D))), ((V)((-5D))), ((V)(74D)), ((V)(64D)))).S("</g>");
s_3548.V(Add(Add(Add(Call(ring_3167, V.Undef, ((V)((-36.6))), ((V)((-4.6))), ((V)(36.6)), ((V)(27.4)), ((V)(2.8)), FC_3546, ((V)(0.7))), Call(bev_3166, V.Undef, ((V)((-1D))), ((V)((-1.8))), ((V)(2D)), ((V)(26.4)), FC_3546, ((V)(0.4)))), Call(ring_3167, V.Undef, ((V)((-36.6))), ((V)(25D)), ((V)(36.6)), ((V)(58D)), ((V)(2.8)), FC_3546, ((V)(0.7)))), Call(bev_3166, V.Undef, ((V)((-36.6))), ((V)(24.6)), ((V)(73.2)), ((V)(3.4)), Call(shade_10, V.Undef, FC_3546, ((V)(0.98))), ((V)(0.6)))));
s_3548.S("<g transform=\"translate(0 26.2)\"><ellipse rx=\"3\" ry=\"1.1\" fill=\"#b8892e\"/><path d=\"M-2.2 -0.4Q0 -2.4 2.6 -1\" stroke=\"#e8c062\" stroke-width=\"0.8\" fill=\"none\" stroke-linecap=\"round\"/><circle cx=\"2.6\" cy=\"-1\" r=\"0.7\" fill=\"#f2d07a\"/></g>");
val_3551 = JsStrBuf.Local("<rect x=\"-40\" y=\"-8\" width=\"80\" height=\"9\" fill=\"url(#gh)\"/><rect x=\"-40\" y=\"-8\" width=\"80\" height=\"9\" fill=\"url(#fo)\"/>");
val_3551.S("<path d=\"M-40 1").V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis3593, int _argc3586, V i_3592, V _a3589, V _a3590, V _a3591, V[] _rest3587) => {
return ((V)(JsStrBuf.Begin().S("Q").N(((-36D) + (ToNum(i_3592) * 8D))).S(" 4.6 ").N(((-32D) + (ToNum(i_3592) * 8D))).S(" 1").End()));
}, 1, "", true)), "join", ref _ic[651], ((V)("")))).S("V-8H-40Z\" fill=\"url(#gh)\"/><path d=\"M-40 1").V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis3601, int _argc3594, V i_3600, V _a3597, V _a3598, V _a3599, V[] _rest3595) => {
return ((V)(JsStrBuf.Begin().S("Q").N(((-36D) + (ToNum(i_3600) * 8D))).S(" 4.6 ").N(((-32D) + (ToNum(i_3600) * 8D))).S(" 1").End()));
}, 1, "", true)), "join", ref _ic[652], ((V)("")))).S("V-8H-40Z\" fill=\"url(#fo)\"/><path d=\"M-40 1").V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis3609, int _argc3602, V i_3608, V _a3605, V _a3606, V _a3607, V[] _rest3603) => {
return ((V)(JsStrBuf.Begin().S("Q").N(((-36D) + (ToNum(i_3608) * 8D))).S(" 4.6 ").N(((-32D) + (ToNum(i_3608) * 8D))).S(" 1").End()));
}, 1, "", true)), "join", ref _ic[653], ((V)("")))).S("\" stroke=\"#ffffff\" stroke-width=\"0.6\" fill=\"none\"/>");
s_3548.S("<rect x=\"-40\" y=\"1\" width=\"80\" height=\"3\" fill=\"#000000\" opacity=\"0.14\" filter=\"url(#b1)\"/>").S(val_3551.Str).S("<rect x=\"-41\" y=\"-8.6\" width=\"82\" height=\"1.2\" rx=\"0.6\" fill=\"url(#br)\"/>");
cur_3552 = Fn((V _arrowThis3619, int _argc3610, V x0_3616, V w_3617, V flip_3618, V _a3615, V[] _rest3611) => {
JsStrBuf o_3620 = null;
o_3620 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"").V(x0_3616).S("\" width=\"").V(w_3617).S("\" height=\"27\" fill=\"url(#gh)\"/><rect x=\"").V(x0_3616).S("\" width=\"").V(w_3617).S("\" height=\"27\" fill=\"url(#fo)\"/>").End());
o_3620.S("<path d=\"M").V(x0_3616).S(" 27").V(InvokeC(Call(rep_18, V.Undef, ((V)(Round((ToNum(w_3617) / 5D)))), Fn((V _arrowThis3628, int _argc3621, V i_3627, V _a3624, V _a3625, V _a3626, V[] _rest3622) => {
return ((V)("q1.25 1 2.5 0t2.5 0"));
}, 1, "", true)), "join", ref _ic[654], ((V)("")))).S("V25H").V(x0_3616).S("Z\" fill=\"url(#gh)\"/><rect x=\"").V(x0_3616).S("\" y=\"25.4\" width=\"").V(w_3617).S("\" height=\"0.5\" fill=\"#ffffff\" opacity=\"0.7\"/>");
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(0 30)\"><g>").V(Call(at_47, V.Undef, ((V)("skewX")), ((V)(JsStrBuf.Begin().S("0;").N((Truthy(flip_3618) ? (-1.4) : 1.4)).S(";0;").N((Truthy(flip_3618) ? 0.8 : (-0.8))).S(";0").End())), ((V)((7D + (Truthy(flip_3618) ? 1.3 : 0D)))), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(4D))))).S(o_3620.Str).S("</g></g>").End()));
return default;
}, 3, "", true);
s_3548.S("<rect x=\"-38\" y=\"31\" width=\"76\" height=\"27\" fill=\"#000000\" opacity=\"0.1\" filter=\"url(#b1)\"/>").V(Call(cur_3552, V.Undef, ((V)((-37.5))), ((V)(36D)), ((V)(0D)))).V(Call(cur_3552, V.Undef, ((V)(1.5)), ((V)(36D)), ((V)(1D)))).S("<rect x=\"-39\" y=\"29.4\" width=\"78\" height=\"1.2\" rx=\"0.6\" fill=\"url(#br)\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(14D)), Fn((V _arrowThis3636, int _argc3629, V i_3635, V _a3632, V _a3633, V _a3634, V[] _rest3630) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(((-36D) + (ToNum(i_3635) * 5.5)))))).S("\" cy=\"30\" r=\"0.8\" fill=\"none\" stroke=\"#c8983a\" stroke-width=\"0.35\"/>").End()));
}, 1, "", true)), "join", ref _ic[655], ((V)(""))));
s_3548.S("<path d=\"M-14 -0.4V7\" stroke=\"#e8e2d4\" stroke-width=\"0.12\"/><g transform=\"translate(-14 8.6)\"><g>").V(Call(at_47, V.Undef, ((V)("rotate")), ((V)("-10 0 -1.6;10 0 -1.6;-10 0 -1.6")), ((V)(4.4)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))).S("<path d=\"M0 -1.6L1.6 0L0 1.6L-1.6 0Z\" fill=\"#e8f4ff\" opacity=\"0.7\" stroke=\"#ffffff\" stroke-width=\"0.12\"/><path d=\"M0 -1.6L0.6 0L0 1.6\" fill=\"#b8d8ff\" opacity=\"0.5\"/></g></g>");
InvokeC(Arr(Arr(((V)("#ff8a8a")), ((V)((-30D))), ((V)(61D))), Arr(((V)("#ffd27a")), ((V)((-27.6))), ((V)(61.6))), Arr(((V)("#9ae0a8")), ((V)((-25D))), ((V)(61.2))), Arr(((V)("#9ab8ff")), ((V)(30D)), ((V)(3D)))), "forEach", ref _ic[656], Fn((V _arrowThis3651, int _argc3637, V _a3639, V i_3643, V _a3641, V _a3642, V[] _rest3638) => {
V c_3646 = default;
V x_3648 = default;
V y_3650 = default;
{ V _t3644 = ListOf(_a3639);
{ V _t3645 = GetIdx(_t3644, 0D);
c_3646 = _t3645; }
{ V _t3647 = GetIdx(_t3644, 1D);
x_3648 = _t3647; }
{ V _t3649 = GetIdx(_t3644, 2D);
y_3650 = _t3649; }
}
return ((V)(s_3548.S("<ellipse cx=\"").V(x_3648).S("\" cy=\"").V(y_3650).S("\" rx=\"1\" ry=\"0.5\" fill=\"").V(c_3646).S("\" opacity=\"0.4\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.1;0.6;0.1")), ((V)(4.4)), ((V)((ToNum(i_3643) * 0.6))), Call(SPL_15, V.Undef, ((V)(2D))))).S("</ellipse>").Str));
}, 2, "", true));
s_3548.V(Add(Call(sill_3169, V.Undef, ((V)((-47D))), ((V)(47D)), ((V)(63D)), ((V)("#f1ece0")), ((V)(2D))), Call(bev_3166, V.Undef, ((V)((-39D))), ((V)(66D)), ((V)(78D)), ((V)(4D)), FC_3546, ((V)(0.7)))));
s_3548.V(Add(Call(pot_3175, V.Undef, ((V)(28D)), ((V)(58D)), ((V)(7D)), ((V)(5D)), ((V)("#c8744a"))), Call(sway_3172, V.Undef, ((V)(28D)), ((V)(57.4)), ((V)(1D)), ((V)(2D)), ((V)(5D)), ((V)(0.3)), ((V)(JsStrBuf.Begin().S("<path d=\"M0 0Q-2 -3 -3 -6M0 0Q1 -4 2.6 -7M0 0Q0 -3 -0.4 -4\" stroke=\"#5a7a3a\" stroke-width=\"0.35\" fill=\"none\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-3.6))), ((V)((-1.6)))), Arr(((V)(3.2)), ((V)((-2D)))), Arr(((V)((-1D))), ((V)((-3D)))), Arr(((V)(1.8)), ((V)((-0.8))))), "map", ref _ic[657], Fn((V _arrowThis3663, int _argc3652, V _a3654, V _a3655, V _a3656, V _a3657, V[] _rest3653) => {
V x_3660 = default;
V y_3662 = default;
{ V _t3658 = ListOf(_a3654);
{ V _t3659 = GetIdx(_t3658, 0D);
x_3660 = _t3659; }
{ V _t3661 = GetIdx(_t3658, 1D);
y_3662 = _t3661; }
}
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(x_3660).S("\" cy=\"").V(y_3662).S("\" r=\"1.8\" fill=\"#5f9a46\"/><circle cx=\"").V(x_3660).S("\" cy=\"").V(y_3662).S("\" r=\"1\" fill=\"none\" stroke=\"#8a6a3a\" stroke-width=\"0.25\" opacity=\"0.5\"/>").End()));
}, 1, "", true)), "join", ref _ic[658], ((V)("")))).V(InvokeC(InvokeC(Arr(Arr(((V)((-3D))), ((V)((-6.4)))), Arr(((V)(2.6)), ((V)((-7.4))))), "map", ref _ic[660], Fn((V _arrowThis3675, int _argc3664, V _a3666, V _a3667, V _a3668, V _a3669, V[] _rest3665) => {
V x_3672 = default;
V y_3674 = default;
{ V _t3670 = ListOf(_a3666);
{ V _t3671 = GetIdx(_t3670, 0D);
x_3672 = _t3671; }
{ V _t3673 = GetIdx(_t3670, 1D);
y_3674 = _t3673; }
}
return ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis3683, int _argc3676, V i_3682, V _a3679, V _a3680, V _a3681, V[] _rest3677) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_16, V.Undef, Add(x_3672, ((V)((1.2 * FdLibm.Cos((ToNum(i_3682) * 0.9)))))))).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(y_3674, ((V)((1D * FdLibm.Sin((ToNum(i_3682) * 0.9)))))))).S("\" r=\"0.75\" fill=\"").S((NumTruthy((ToNum(i_3682) % 2D)) ? "#e8384a" : "#f0505e")).S("\"/>").End()));
}, 1, "", true)), "join", ref _ic[659], ((V)("")))).S("<circle cx=\"").N((ToNum(x_3672) - 0.3)).S("\" cy=\"").N((ToNum(y_3674) - 0.4)).S("\" r=\"0.4\" fill=\"#ff8a90\"/>").End()));
}, 1, "", true)), "join", ref _ic[661], ((V)("")))).End())))));
return NewObj(2).Put("vb", Arr(((V)((-48D))), ((V)((-16D))), ((V)(96D)), ((V)(88D)))).Put("s", ((V)(s_3548.Str))).V;
return default;
}, 0, "", true));
Set(WIN_3164, "kgreen", Fn((V _arrowThis3690, int _argc3684, V _a3686, V _a3687, V _a3688, V _a3689, V[] _rest3685) => {
V R_3691 = default;
V O_3692 = default;
V F_3693 = default;
V FC_3694 = default;
V P_3695 = default;
V Q_3696 = default;
V shelf_3697 = default;
JsStrBuf s_3698 = null;
JsStrBuf sc_3699 = null;
V bar_3700 = default;
V potAt_3701 = default;
double v2_3702 = 0;
R_3691 = Call(rng_13, V.Undef, ((V)("kgr")));
O_3692 = Arr(((V)((-46D))), ((V)(46D)), ((V)((-22D))), ((V)(58D)));
F_3693 = Arr(((V)((-34D))), ((V)(34D)), ((V)((-16D))), ((V)(40D)));
FC_3694 = ((V)("#f4f2ea"));
P_3695 = FnTup((V _arrowThis3712, int _argc3703, V sx_3709, V u_3710, V v_3711, V _a3708, V[] _rest3704) => {
V ox_3713 = default;
V fx_3714 = default;
V oy_3715 = default;
V fy_3716 = default;
ox_3713 = Add(GetIdx(O_3692, 0D), ((V)(((ToNum(GetIdx(O_3692, 1D)) - ToNum(GetIdx(O_3692, 0D))) * ToNum(sx_3709)))));
fx_3714 = Add(GetIdx(F_3693, 0D), ((V)(((ToNum(GetIdx(F_3693, 1D)) - ToNum(GetIdx(F_3693, 0D))) * ToNum(sx_3709)))));
oy_3715 = Add(GetIdx(O_3692, 2D), ((V)(((ToNum(GetIdx(O_3692, 3D)) - ToNum(GetIdx(O_3692, 2D))) * ToNum(v_3711)))));
fy_3716 = Add(GetIdx(F_3693, 2D), ((V)(((ToNum(GetIdx(F_3693, 3D)) - ToNum(GetIdx(F_3693, 2D))) * ToNum(v_3711)))));
return new Tup(Add(ox_3713, ((V)(((ToNum(fx_3714) - ToNum(ox_3713)) * ToNum(u_3710))))), Add(oy_3715, ((V)(((ToNum(fy_3716) - ToNum(oy_3715)) * ToNum(u_3710))))));
return default;
}, 3, "", true);
Q_3696 = Fn((V _arrowThis3727, int _argc3717, V a_3723, V b_3724, V c_3725, V d_3726, V[] _rest3718) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Arr(a_3723, b_3724, c_3725, d_3726), "map", ref _ic[662], pt_30), "join", ref _ic[663], ((V)("L")))).S("Z").End()));
}, 4, "", true);
shelf_3697 = Fn((V _arrowThis3735, int _argc3728, V v_3734, V _a3731, V _a3732, V _a3733, V[] _rest3729) => {
return Call(Q_3696, V.Undef, Call(P_3695, V.Undef, ((V)(0D)), ((V)(0D)), v_3734), Call(P_3695, V.Undef, ((V)(1D)), ((V)(0D)), v_3734), Call(P_3695, V.Undef, ((V)(1D)), ((V)(1D)), v_3734), Call(P_3695, V.Undef, ((V)(0D)), ((V)(1D)), v_3734));
}, 1, "", true);
s_3698 = new JsStrBuf(JsStrBuf.Begin().S("<defs>").V(WDEF_3165).S("<linearGradient id=\"k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8cc4ea\"/><stop offset=\"1\" stop-color=\"#e2f2f6\"/></linearGradient><radialGradient id=\"sun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fffbe0\"/><stop offset=\"0.4\" stop-color=\"#fff2b0\" stop-opacity=\"0.6\"/><stop offset=\"1\" stop-color=\"#fff2b0\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"zn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9aa4a6\"/><stop offset=\"1\" stop-color=\"#c8cfd0\"/></linearGradient><linearGradient id=\"bm\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff6c8\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#fff6c8\" stop-opacity=\"0\"/></linearGradient>").S("<linearGradient id=\"br\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0b8\"/><stop offset=\"0.5\" stop-color=\"#d8a848\"/><stop offset=\"1\" stop-color=\"#8a6420\"/></linearGradient><clipPath id=\"oc\"><rect x=\"-46\" y=\"-22\" width=\"92\" height=\"80\"/></clipPath></defs>").End());
s_3698.S("<rect x=\"-52\" y=\"-28\" width=\"104\" height=\"94\" fill=\"#000000\" opacity=\"0.18\" filter=\"url(#b2)\"/>");
sc_3699 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-46\" y=\"-22\" width=\"92\" height=\"80\" fill=\"url(#k)\"/><circle cx=\"26\" cy=\"-10\" r=\"22\" fill=\"url(#sun)\"/>").V(Call(drift_3171, V.Undef, Add(Call(cloud_3170, V.Undef, ((V)((-20D))), ((V)((-12D))), ((V)(0.9)), ((V)("#ffffff"))), Call(cloud_3170, V.Undef, ((V)(14D)), ((V)((-4D))), ((V)(0.6)), ((V)("#ffffff")))), ((V)(92D)), ((V)(70D)))).End());
sc_3699.S("<path d=\"M-46 22Q-24 14 0 20T46 16V58H-46Z\" fill=\"#a8d29a\"/><path d=\"M-46 30Q-20 24 6 30T46 27V58H-46Z\" fill=\"#88bd78\"/>").V(Call(tree_3173, V.Undef, ((V)((-30D))), ((V)(26D)), ((V)(1.8)), ((V)("#5f9a4e")), ((V)(0.2)))).V(Call(tree_3173, V.Undef, ((V)(36D)), ((V)(22D)), ((V)(1.4)), ((V)("#6fa85a")), ((V)(1.1))));
sc_3699.V(InvokeC(Call(rep_18, V.Undef, ((V)(30D)), Fn((V _arrowThis3742, int _argc3736, V _a3738, V _a3739, V _a3740, V _a3741, V[] _rest3737) => {
double x_3743 = 0;
double y_3744 = 0;
x_3743 = ((-44D) + (ToNum(Call(R_3691, V.Undef)) * 88D));
y_3744 = (30D + (ToNum(Call(R_3691, V.Undef)) * 10D));
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(x_3743)))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(y_3744)))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.5 + (ToNum(Call(R_3691, V.Undef)) * 0.5)))))).S("\" fill=\"").V(GetIdx(Arr(((V)("#f2a0c0")), ((V)("#ffffff")), ((V)("#f2d24a")), ((V)("#b8a0f0"))), System.Math.Floor((ToNum(Call(R_3691, V.Undef)) * 4D)))).S("\"/>").End()));
return default;
}, 0, "", true)), "join", ref _ic[664], ((V)(""))));
sc_3699.S("<g>").V(Call(at_47, V.Undef, ((V)("translate")), ((V)("-30 6;-10 -2;8 4;24 -4;8 2;-14 -4;-30 6")), ((V)(18D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(6D))))).S("<g>").V(Call(at_47, V.Undef, ((V)("scale")), ((V)("1 1;0.2 1;1 1")), ((V)(0.3)))).S("<path d=\"M0 0Q-2.4 -2.6 -2.6 -0.4Q-2 1.4 0 0Q2 1.4 2.6 -0.4Q2.4 -2.6 0 0Z\" fill=\"#f2a63a\"/><path d=\"M0 0Q-1.4 -1.4 -1.6 -0.4M0 0Q1.4 -1.4 1.6 -0.4\" stroke=\"#3a2a1a\" stroke-width=\"0.15\" fill=\"none\"/></g><path d=\"M0 -0.8V0.8\" stroke=\"#3a2a1a\" stroke-width=\"0.35\"/></g>");
s_3698.S("<g clip-path=\"url(#oc)\">").S(sc_3699.Str).S("</g>");
s_3698.S("<path d=\"").V(Call(Q_3696, V.Undef, Arr(GetIdx(O_3692, 0D), GetIdx(O_3692, 2D)), Arr(GetIdx(F_3693, 0D), GetIdx(F_3693, 2D)), Arr(GetIdx(F_3693, 0D), GetIdx(F_3693, 3D)), Arr(GetIdx(O_3692, 0D), GetIdx(O_3692, 3D)))).S("\" fill=\"#e6f2ea\" opacity=\"0.22\"/><path d=\"").V(Call(Q_3696, V.Undef, Arr(GetIdx(O_3692, 1D), GetIdx(O_3692, 2D)), Arr(GetIdx(F_3693, 1D), GetIdx(F_3693, 2D)), Arr(GetIdx(F_3693, 1D), GetIdx(F_3693, 3D)), Arr(GetIdx(O_3692, 1D), GetIdx(O_3692, 3D)))).S("\" fill=\"#ffffff\" opacity=\"0.14\"/><path d=\"").V(Call(Q_3696, V.Undef, Arr(GetIdx(O_3692, 0D), GetIdx(O_3692, 2D)), Arr(GetIdx(O_3692, 1D), GetIdx(O_3692, 2D)), Arr(GetIdx(F_3693, 1D), GetIdx(F_3693, 2D)), Arr(GetIdx(F_3693, 0D), GetIdx(F_3693, 2D)))).S("\" fill=\"#f6fbf8\" opacity=\"0.4\"/>").V(Call(glassRef_3174, V.Undef, GetIdx(F_3693, 0D), GetIdx(F_3693, 2D), ((V)((ToNum(GetIdx(F_3693, 1D)) - ToNum(GetIdx(F_3693, 0D))))), ((V)((ToNum(GetIdx(F_3693, 3D)) - ToNum(GetIdx(F_3693, 2D)))))));
bar_3700 = Fn((V _arrowThis3754, int _argc3745, V a_3751, V b_3752, V w_3753, V _a3750, V[] _rest3746) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(pt_30, V.Undef, a_3751)).S("L").V(Call(pt_30, V.Undef, b_3752)).S("\" stroke=\"").V(Call(shade_10, V.Undef, FC_3694, ((V)(0.8)))).S("\" stroke-width=\"").V(w_3753).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(pt_30, V.Undef, a_3751)).S("L").V(Call(pt_30, V.Undef, b_3752)).S("\" stroke=\"").V(FC_3694).S("\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_3753) * 0.6))))).S("\" stroke-linecap=\"round\"/>").End()));
}, 3, "", true);
s_3698.V(Add(Add(Add(Add(Call(bar_3700, V.Undef, Arr(GetIdx(F_3693, 0D), GetIdx(F_3693, 2D)), Arr(GetIdx(F_3693, 1D), GetIdx(F_3693, 2D)), ((V)(1.6))), Call(bar_3700, V.Undef, Arr(GetIdx(F_3693, 0D), GetIdx(F_3693, 3D)), Arr(GetIdx(F_3693, 1D), GetIdx(F_3693, 3D)), ((V)(1.6)))), Call(bar_3700, V.Undef, Arr(GetIdx(F_3693, 0D), GetIdx(F_3693, 2D)), Arr(GetIdx(F_3693, 0D), GetIdx(F_3693, 3D)), ((V)(1.6)))), Call(bar_3700, V.Undef, Arr(GetIdx(F_3693, 1D), GetIdx(F_3693, 2D)), Arr(GetIdx(F_3693, 1D), GetIdx(F_3693, 3D)), ((V)(1.6)))), Call(bar_3700, V.Undef, Arr(((V)(0D)), GetIdx(F_3693, 2D)), Arr(((V)(0D)), GetIdx(F_3693, 3D)), ((V)(1.2)))));
InvokeC(Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(1D)), ((V)(0D)))), "forEach", ref _ic[665], Fn((V _arrowThis3764, int _argc3755, V _a3757, V _a3758, V _a3759, V _a3760, V[] _rest3756) => {
V sx_3763 = default;
{ V _t3761 = ListOf(_a3757);
{ V _t3762 = GetIdx(_t3761, 0D);
sx_3763 = _t3762; }
}
s_3698.V(Add(Add(Call(bar_3700, V.Undef, Call(P_3695, V.Undef, sx_3763, ((V)(0D)), ((V)(0D))), Call(P_3695, V.Undef, sx_3763, ((V)(1D)), ((V)(0D))), ((V)(1.6))), Call(bar_3700, V.Undef, Call(P_3695, V.Undef, sx_3763, ((V)(0D)), ((V)(1D))), Call(P_3695, V.Undef, sx_3763, ((V)(1D)), ((V)(1D))), ((V)(1.6)))), Call(bar_3700, V.Undef, Call(P_3695, V.Undef, sx_3763, ((V)(0.5)), ((V)(0D))), Call(P_3695, V.Undef, sx_3763, ((V)(0.5)), ((V)(1D))), ((V)(1D)))));
return default;
}, 1, "", true));
s_3698.S("<path d=\"").V(Call(shelf_3697, V.Undef, ((V)(1D)))).S("\" fill=\"url(#zn)\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(70D)), Fn((V _arrowThis3771, int _argc3765, V _a3767, V _a3768, V _a3769, V _a3770, V[] _rest3766) => {
V sx_3772 = default;
V u_3773 = default;
Tup p_3774 = default;
double k_3775 = 0;
sx_3772 = Call(R_3691, V.Undef);
u_3773 = Call(R_3691, V.Undef);
p_3774 = CallT(P_3695, V.Undef, sx_3772, u_3773, ((V)(1D)));
k_3775 = (1D - (0.27 * ToNum(u_3773)));
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, p_3774.Get(0))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(p_3774.Get(1)) - 0.3))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)(((0.5 + (ToNum(Call(R_3691, V.Undef)) * 0.5)) * k_3775))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)(((0.3 + (ToNum(Call(R_3691, V.Undef)) * 0.25)) * k_3775))))).S("\" fill=\"").V(GetIdx(Arr(((V)("#d8d0c0")), ((V)("#b8b0a2")), ((V)("#e8e2d6")), ((V)("#a09888"))), System.Math.Floor((ToNum(Call(R_3691, V.Undef)) * 4D)))).S("\"/>").End()));
return default;
}, 0, "", true)), "join", ref _ic[666], ((V)(""))));
potAt_3701 = Fn((V _arrowThis3787, int _argc3776, V sx_3782, V u_3783, V v_3784, V h_3785, V[] _rest3777) => {
Tup p_3788 = default;
double k_3789 = 0;
V ph_3786 = default;
ph_3786 = (_argc3776 > 4 ? _rest3777[0] : V.Undef);
p_3788 = CallT(P_3695, V.Undef, sx_3782, u_3783, v_3784);
k_3789 = (1D - (0.27 * ToNum(u_3783)));
return Add(Call(pot_3175, V.Undef, p_3788.Get(0), ((V)((ToNum(p_3788.Get(1)) - (4.6 * k_3789)))), ((V)((6.4 * k_3789))), ((V)((4.6 * k_3789)))), Call(herb_3177, V.Undef, h_3785, p_3788.Get(0), ((V)((ToNum(p_3788.Get(1)) - (5.6 * k_3789)))), ((V)((0.95 * k_3789))), ph_3786));
return default;
}, 5, "", true);
s_3698.V(Add(Add(Call(potAt_3701, V.Undef, ((V)(0.22)), ((V)(0.85)), ((V)(1D)), ((V)("chive")), ((V)(0.4))), Call(potAt_3701, V.Undef, ((V)(0.5)), ((V)(0.85)), ((V)(1D)), ((V)("rose")), ((V)(1.1)))), Call(potAt_3701, V.Undef, ((V)(0.78)), ((V)(0.85)), ((V)(1D)), ((V)("mint")), ((V)(2D)))));
v2_3702 = 0.52;
s_3698.S("<path d=\"").V(Call(shelf_3697, V.Undef, ((V)(v2_3702)))).S("\" fill=\"#e8f6f4\" opacity=\"0.4\"/><path d=\"M").V(Call(pt_30, V.Undef, Call(P_3695, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(v2_3702))))).S("L").V(Call(pt_30, V.Undef, Call(P_3695, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(v2_3702))))).S("\" stroke=\"#bfe0dc\" stroke-width=\"0.9\"/><path d=\"M").V(Call(pt_30, V.Undef, Call(P_3695, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(v2_3702))))).S("L").V(Call(pt_30, V.Undef, Call(P_3695, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(v2_3702))))).S("\" stroke=\"#ffffff\" stroke-width=\"0.25\" transform=\"translate(0 -0.3)\"/>").V(InvokeC(InvokeC(Arr(((V)(0.02)), ((V)(0.98))), "map", ref _ic[667], Fn((V _arrowThis3797, int _argc3790, V sx_3796, V _a3793, V _a3794, V _a3795, V[] _rest3791) => {
Tup p_3798 = default;
p_3798 = CallT(P_3695, V.Undef, sx_3796, ((V)(0.2)), ((V)(v2_3702)));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, p_3798.Get(0))).S(" ").V(Call(f1_16, V.Undef, Add(p_3798.Get(1), ((V)(0.4))))).S("l").N((LtN(sx_3796, 0.5) ? 1.6 : (-1.6))).S(" 2.4\" stroke=\"url(#br)\" stroke-width=\"0.7\"/>").End()));
return default;
}, 1, "", true)), "join", ref _ic[668], ((V)(""))));
s_3698.V(Add(Add(Call(potAt_3701, V.Undef, ((V)(0.25)), ((V)(0.5)), ((V)(v2_3702)), ((V)("thyme")), ((V)(0.8))), Call(potAt_3701, V.Undef, ((V)(0.5)), ((V)(0.5)), ((V)(v2_3702)), ((V)("pars")), ((V)(1.7)))), Call(potAt_3701, V.Undef, ((V)(0.75)), ((V)(0.5)), ((V)(v2_3702)), ((V)("basil")), ((V)(2.6)))));
s_3698.V(Add(Add(Call(potAt_3701, V.Undef, ((V)(0.18)), ((V)(0.22)), ((V)(1D)), ((V)("basil")), ((V)(0.2))), Call(potAt_3701, V.Undef, ((V)(0.5)), ((V)(0.22)), ((V)(1D)), ((V)("thyme")), ((V)(1.4)))), Call(potAt_3701, V.Undef, ((V)(0.82)), ((V)(0.22)), ((V)(1D)), ((V)("pars")), ((V)(2.2)))));
InvokeC(Arr(Arr(((V)(0.18)), ((V)("BASIL"))), Arr(((V)(0.82)), ((V)("PARSLEY")))), "forEach", ref _ic[669], Fn((V _arrowThis3810, int _argc3799, V _a3801, V _a3802, V _a3803, V _a3804, V[] _rest3800) => {
Tup p_3811 = default;
V sx_3807 = default;
V t_3809 = default;
{ V _t3805 = ListOf(_a3801);
{ V _t3806 = GetIdx(_t3805, 0D);
sx_3807 = _t3806; }
{ V _t3808 = GetIdx(_t3805, 1D);
t_3809 = _t3808; }
}
p_3811 = CallT(P_3695, V.Undef, sx_3807, ((V)(0.22)), ((V)(1D)));
s_3698.S("<g transform=\"translate(").V(Call(f1_16, V.Undef, Add(p_3811.Get(0), ((V)(2.4))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(p_3811.Get(1)) - 8.6))))).S(")\"><path d=\"M0 0V3.4\" stroke=\"#c8b088\" stroke-width=\"0.3\"/><rect x=\"-2.2\" y=\"-1.4\" width=\"4.4\" height=\"1.6\" rx=\"0.2\" fill=\"#f4ecd8\"/><text y=\"-0.2\" text-anchor=\"middle\" font-family=\"Arial,Helvetica,sans-serif\" font-weight=\"700\" font-size=\"0.9\" fill=\"#6a5a3a\">").V(t_3809).S("</text></g>");
return default;
}, 1, "", true));
s_3698.S("<g opacity=\"0.7\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.5;0.85;0.5")), ((V)(8D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))).S("<path d=\"M34 -16L46 -22L10 58L-4 58Z\" fill=\"url(#bm)\"/><path d=\"M18 -16L26 -16L-14 58L-22 58Z\" fill=\"url(#bm)\" opacity=\"0.6\"/></g>");
s_3698.S("<g>").V(Call(at_47, V.Undef, ((V)("translate")), ((V)("0 0;0 0;0 18")), ((V)(16D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.5;1\" calcMode=\"spline\" keySplines=\"0 0 1 1;0.5 0 1 1\"")))).S("<ellipse cx=\"-20\" cy=\"-8\" rx=\"0.5\" ry=\"0.7\" fill=\"#ffffff\" opacity=\"0.7\"/><path d=\"M-20 -8.4V-14\" stroke=\"#ffffff\" stroke-width=\"0.3\" opacity=\"0.3\"/></g>").V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis3818, int _argc3812, V _a3814, V _a3815, V _a3816, V _a3817, V[] _rest3813) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_16, V.Undef, Add(GetIdx(F_3693, 0D), ((V)((ToNum(Call(R_3691, V.Undef)) * 68D)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(GetIdx(F_3693, 2D), ((V)((ToNum(Call(R_3691, V.Undef)) * 18D)))))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.15 + (ToNum(Call(R_3691, V.Undef)) * 0.2)))))).S("\" fill=\"#ffffff\" opacity=\"0.5\"/>").End()));
}, 0, "", true)), "join", ref _ic[670], ((V)(""))));
s_3698.V(Add(Add(Call(ring_3167, V.Undef, ((V)((-50D))), ((V)((-26D))), ((V)(50D)), ((V)(61D)), ((V)(4D)), FC_3694, ((V)(1D))), Call(sill_3169, V.Undef, ((V)((-54D))), ((V)(54D)), ((V)(60D)), ((V)("#e8e2d4")), ((V)(2D)))), Call(bev_3166, V.Undef, ((V)((-46D))), ((V)(63D)), ((V)(92D)), ((V)(3.6)), FC_3694, ((V)(0.6)))));
s_3698.S("<g transform=\"translate(-40 55.8)\"><ellipse cx=\"2\" cy=\"4.4\" rx=\"4\" ry=\"0.8\" fill=\"#000000\" opacity=\"0.22\" filter=\"url(#b1)\"/><path d=\"M0 0H4.4L4.8 4.2H-0.4Z\" fill=\"url(#br)\"/><path d=\"M4.4 1.2L8.4 -2.6\" stroke=\"url(#br)\" stroke-width=\"0.9\" stroke-linecap=\"round\"/><ellipse cx=\"8.6\" cy=\"-2.8\" rx=\"0.7\" ry=\"1\" fill=\"#c8983a\" transform=\"rotate(40 8.6 -2.8)\"/><path d=\"M0 0Q2.2 -3.4 4.4 0\" stroke=\"#b8892e\" stroke-width=\"0.5\" fill=\"none\"/><rect x=\"0.6\" y=\"0.6\" width=\"0.6\" height=\"3\" fill=\"#fff4c8\" opacity=\"0.6\"/></g>");
return NewObj(2).Put("vb", Arr(((V)((-56D))), ((V)((-30D))), ((V)(112D)), ((V)(98D)))).Put("s", ((V)(s_3698.Str))).V;
return default;
}, 0, "", true));
Set(WIN_3164, "kaccord", Fn((V _arrowThis3825, int _argc3819, V _a3821, V _a3822, V _a3823, V _a3824, V[] _rest3820) => {
V R_3826 = default;
double N_3827 = 0;
double X0_3828 = 0;
double X1_3829 = 0;
double WP_3830 = 0;
double YT_3831 = 0;
double YB_3832 = 0;
double YC_3833 = 0;
double YM_3834 = 0;
V ST_3835 = default;
JsStrBuf s_3836 = null;
JsStrBuf sc_3837 = null;
JsStrBuf li_3838 = null;
V sm_3839 = default;
V KF_3840 = default;
V KT_3841 = default;
V E_3842 = default;
V vals_3843 = default;
V coupe_3844 = default;
R_3826 = Call(rng_13, V.Undef, ((V)("kac")));
N_3827 = 6D;
X0_3828 = (-62D);
X1_3829 = 62D;
WP_3830 = ((X1_3829 - X0_3828) / N_3827);
YT_3831 = (-22D);
YB_3832 = 40D;
YC_3833 = 9D;
YM_3834 = (YT_3831 + ((YB_3832 - YT_3831) * 0.36));
ST_3835 = ((V)("#1d1e20"));
s_3836 = JsStrBuf.Local(JsStrBuf.Begin().S("<defs>").V(WDEF_3165).S("<linearGradient id=\"k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#9cc0da\"/><stop offset=\"0.55\" stop-color=\"#f4d6a8\"/><stop offset=\"1\" stop-color=\"#f8c88a\"/></linearGradient><radialGradient id=\"sun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff4d0\"/><stop offset=\"0.3\" stop-color=\"#ffd48a\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffc06a\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"wn\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#8a5a36\"/><stop offset=\"1\" stop-color=\"#5a3620\"/></linearGradient><linearGradient id=\"wf\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#7a4a2a\"/><stop offset=\"0.2\" stop-color=\"#5e3a22\"/><stop offset=\"1\" stop-color=\"#3e2414\"/></linearGradient>").S("<linearGradient id=\"gl\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.3\"/><stop offset=\"0.4\" stop-color=\"#ffffff\" stop-opacity=\"0.05\"/><stop offset=\"1\" stop-color=\"#2a3a4a\" stop-opacity=\"0.12\"/></linearGradient>").S("<linearGradient id=\"br\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0b8\"/><stop offset=\"0.5\" stop-color=\"#d8a848\"/><stop offset=\"1\" stop-color=\"#8a6420\"/></linearGradient><radialGradient id=\"bl\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff2c0\"/><stop offset=\"1\" stop-color=\"#ffd27a\" stop-opacity=\"0\"/></radialGradient><clipPath id=\"oc\"><rect x=\"-62\" y=\"-22\" width=\"124\" height=\"62\"/></clipPath></defs>").End());
s_3836.S("<rect x=\"-68\" y=\"-28\" width=\"138\" height=\"84\" fill=\"#000000\" opacity=\"0.18\" filter=\"url(#b2)\"/>");
sc_3837 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-62\" y=\"-22\" width=\"124\" height=\"62\" fill=\"url(#k)\"/><circle cx=\"34\" cy=\"12\" r=\"22\" fill=\"url(#sun)\"/><circle cx=\"34\" cy=\"12\" r=\"4.2\" fill=\"#fff2c8\"/>").V(Call(drift_3171, V.Undef, Add(Call(cloud_3170, V.Undef, ((V)((-30D))), ((V)((-14D))), ((V)(0.8)), ((V)("#fbe8d0"))), Call(cloud_3170, V.Undef, ((V)(10D)), ((V)((-17D))), ((V)(0.6)), ((V)("#fbe8d0")))), ((V)(124D)), ((V)(90D)))).End());
sc_3837.S("<path d=\"M-62 14Q-40 6 -20 12T20 9T62 12V40H-62Z\" fill=\"#c8a68a\"/><path d=\"M-62 18Q-34 13 -6 18T62 16V40H-62Z\" fill=\"#a88e76\"/>");
sc_3837.S("<path d=\"M-62 26H62V40H-62Z\" fill=\"#e8d6b8\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis3852, int _argc3845, V i_3851, V _a3848, V _a3849, V _a3850, V[] _rest3846) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((-62D) + (ToNum(i_3851) * 16D))).S(" 26L").V(Call(f1_16, V.Undef, ((V)((((-62D) + (ToNum(i_3851) * 16D)) + (((ToNum(i_3851) * 16D) - 62D) * 0.3)))))).S(" 40\" stroke=\"#cdb894\" stroke-width=\"0.2\"/>").End()));
}, 1, "", true)), "join", ref _ic[671], ((V)("")))).S("<path d=\"M-62 31H62M-62 36H62\" stroke=\"#cdb894\" stroke-width=\"0.2\"/>");
sc_3837.V(Call(sway_3172, V.Undef, ((V)((-46D))), ((V)(30D)), ((V)(1D)), ((V)(1.5)), ((V)(6D)), ((V)(0.4)), ((V)(JsStrBuf.Begin().S("<path d=\"M-1 0L-0.6 -14H0.6L1 0Z\" fill=\"#6a5a46\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(14D)), Fn((V _arrowThis3860, int _argc3853, V i_3859, V _a3856, V _a3857, V _a3858, V[] _rest3854) => {
double a_3861 = 0;
double d_3862 = 0;
a_3861 = (((-PI_11) / 2D) + ((ToNum(i_3859) - 6.5) * 0.22));
d_3862 = (7D + ((ToNum(i_3859) % 3D) * 2D));
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)(((FdLibm.Cos(a_3861) * d_3862) * 0.8))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((((-14D) + ((FdLibm.Sin(a_3861) * d_3862) * 0.5)) + 4D))))).S("\" rx=\"3.6\" ry=\"1.8\" fill=\"").S((NumTruthy((ToNum(i_3859) % 2D)) ? "#8a9a6e" : "#7a8a5e")).S("\"/>").End()));
return default;
}, 1, "", true)), "join", ref _ic[672], ((V)("")))).End())))).S("<path d=\"M-51 30H-41L-42 37H-50Z\" fill=\"#c8b8a0\"/><rect x=\"-51.6\" y=\"29\" width=\"11.2\" height=\"1.6\" fill=\"#ddd0b8\"/>");
li_3838 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-62D))), ((V)((-16D))), ((V)(0D)), ((V)((-10D))), ((V)("a"))), Arr(((V)(0D)), ((V)((-10D))), ((V)(62D)), ((V)((-18D))), ((V)("b")))), "forEach", ref _ic[673], Fn((V _arrowThis3881, int _argc3863, V _a3865, V j_3869, V _a3867, V _a3868, V[] _rest3864) => {
double my_3882 = 0;
V x0_3872 = default;
V y0_3874 = default;
V x1_3876 = default;
V y1_3878 = default;
V k_3880 = default;
{ V _t3870 = ListOf(_a3865);
{ V _t3871 = GetIdx(_t3870, 0D);
x0_3872 = _t3871; }
{ V _t3873 = GetIdx(_t3870, 1D);
y0_3874 = _t3873; }
{ V _t3875 = GetIdx(_t3870, 2D);
x1_3876 = _t3875; }
{ V _t3877 = GetIdx(_t3870, 3D);
y1_3878 = _t3877; }
{ V _t3879 = GetIdx(_t3870, 4D);
k_3880 = _t3879; }
}
my_3882 = (Max(ToNum(y0_3874), ToNum(y1_3878)) + 5D);
li_3838.S("<path d=\"M").V(x0_3872).S(" ").V(y0_3874).S("Q").V(Call(f1_16, V.Undef, ((V)((ToNum(Add(x0_3872, x1_3876)) / 2D))))).S(" ").V(Call(f1_16, V.Undef, ((V)((my_3882 + 3D))))).S(" ").V(x1_3876).S(" ").V(y1_3878).S("\" stroke=\"#3a3028\" stroke-width=\"0.25\" fill=\"none\"/>");
{
double i_3883 = 0;
i_3883 = 1D;
while (true) {
if (!((i_3883 < 9D))) break;
double t_3885 = 0;
double x_3886 = 0;
double y_3887 = 0;
t_3885 = (i_3883 / 9D);
x_3886 = (((((1D - t_3885) * (1D - t_3885)) * ToNum(x0_3872)) + ((((2D * t_3885) * (1D - t_3885)) * ToNum(Add(x0_3872, x1_3876))) / 2D)) + ((t_3885 * t_3885) * ToNum(x1_3876)));
y_3887 = (((((1D - t_3885) * (1D - t_3885)) * ToNum(y0_3874)) + (((2D * t_3885) * (1D - t_3885)) * (my_3882 + 3D))) + ((t_3885 * t_3885) * ToNum(y1_3878)));
li_3838.S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(x_3886)))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((y_3887 + 1.6))))).S("\" r=\"2.4\" fill=\"url(#bl)\" opacity=\"0.6\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.4;0.75;0.4")), ((V)((3D + (i_3883 % 3D)))), Add(((V)((i_3883 * 0.4))), j_3869), Call(SPL_15, V.Undef, ((V)(2D))))).S("</circle><path d=\"M").V(Call(f1_16, V.Undef, ((V)(x_3886)))).S(" ").V(Call(f1_16, V.Undef, ((V)(y_3887)))).S("v0.6\" stroke=\"#3a3028\" stroke-width=\"0.4\"/><ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)(x_3886)))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((y_3887 + 1.4))))).S("\" rx=\"0.55\" ry=\"0.8\" fill=\"#fff0c0\"/>");
i_3883++;
}
}
return default;
}, 2, "", true));
sc_3837.S("<g>").V(Call(at_47, V.Undef, ((V)("rotate")), ((V)("-0.6 0 -20;0.6 0 -20;-0.6 0 -20")), ((V)(7D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))).S(li_3838.Str).S("</g>");
sc_3837.V(InvokeC(InvokeC(Arr(((V)((-14D))), ((V)(14D))), "map", ref _ic[674], Fn((V _arrowThis3895, int _argc3888, V x_3894, V _a3891, V _a3892, V _a3893, V[] _rest3889) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(x_3894).S(" 34)\"><path d=\"M-3 0L-3.6 6M3 0L3.6 6M-2.6 3.4H2.6\" stroke=\"#3a3028\" stroke-width=\"0.4\"/><ellipse rx=\"3.6\" ry=\"1.1\" fill=\"#c8a878\"/><ellipse cy=\"-0.2\" rx=\"3.2\" ry=\"0.8\" fill=\"#dcc090\"/><path d=\"M-3 -0.2H3M-2.4 0.3H2.4\" stroke=\"#a8885a\" stroke-width=\"0.12\"/></g>").End()));
}, 1, "", true)), "join", ref _ic[675], ((V)(""))));
s_3836.S("<g clip-path=\"url(#oc)\">").S(sc_3837.Str).S("</g>");
s_3836.S("<path d=\"M-64 35H64L64 40H-64Z\" fill=\"url(#wn)\"/><path d=\"M-64 35H64\" stroke=\"#b07a4a\" stroke-width=\"0.3\"/>");
s_3836.V(Call(ring_3167, V.Undef, ((V)((-66D))), ((V)((-26D))), ((V)(66D)), ((V)(41D)), ((V)(4D)), ST_3835, ((V)(0.6)))).S("<rect x=\"-62\" y=\"-22.2\" width=\"124\" height=\"1\" fill=\"#3a3c40\"/><rect x=\"-62\" y=\"39.6\" width=\"124\" height=\"0.6\" fill=\"#3a3c40\"/>");
sm_3839 = Fn((V _arrowThis3903, int _argc3896, V x_3902, V _a3899, V _a3900, V _a3901, V[] _rest3897) => {
return ((V)(((ToNum(x_3902) * ToNum(x_3902)) * (3D - (2D * ToNum(x_3902))))));
}, 1, "", true);
KF_3840 = Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(0.14)), ((V)(0D))));
{
double i_3904 = 0;
i_3904 = 1D;
while (true) {
if (!((i_3904 <= 8D))) break;
InvokeC(KF_3840, "push", ref _ic[676], Arr(((V)((0.14 + ((0.2 * i_3904) / 8D)))), ((V)(H3906((i_3904 / 8D))))));
i_3904++;
}
}
InvokeC(KF_3840, "push", ref _ic[677], Arr(((V)(0.62)), ((V)(1D))));
{
double i_3907 = 0;
i_3907 = 1D;
while (true) {
if (!((i_3907 <= 8D))) break;
InvokeC(KF_3840, "push", ref _ic[678], Arr(((V)((0.62 + ((0.2 * i_3907) / 8D)))), ((V)((1D - H3906((i_3907 / 8D)))))));
i_3907++;
}
}
InvokeC(KF_3840, "push", ref _ic[679], Arr(((V)(1D)), ((V)(0D))));
KT_3841 = ((V)(JsStrBuf.Begin().S(" keyTimes=\"").V(InvokeC(InvokeC(KF_3840, "map", ref _ic[680], Fn((V _arrowThis3916, int _argc3909, V k_3915, V _a3912, V _a3913, V _a3914, V[] _rest3910) => {
return Call(n4_17, V.Undef, GetIdx(k_3915, 0D));
}, 1, "", true)), "join", ref _ic[681], ((V)(";")))).S("\"").End()));
E_3842 = Fn((V _arrowThis3925, int _argc3917, V j_3923, V f_3924, V _a3921, V _a3922, V[] _rest3918) => {
double th_3926 = 0;
double x_3927 = 0;
double d_3928 = 0;
double k_3929 = 0;
th_3926 = (ToNum(f_3924) * 1.38);
x_3927 = (X0_3828 + ((ToNum(j_3923) * WP_3830) * FdLibm.Cos(th_3926)));
d_3928 = (((ToNum(j_3923) % 2D) * WP_3830) * FdLibm.Sin(th_3926));
k_3929 = (1D + (d_3928 * 0.0045));
return Arr(((V)(x_3927)), ((V)((YC_3833 + ((YT_3831 - YC_3833) * k_3929)))), ((V)((YC_3833 + ((YB_3832 - YC_3833) * k_3929)))), ((V)((YC_3833 + ((YM_3834 - YC_3833) * k_3929)))));
return default;
}, 2, "", true);
vals_3843 = Fn((V _arrowThis3937, int _argc3930, V fn_3936, V _a3933, V _a3934, V _a3935, V[] _rest3931) => {
return InvokeC(InvokeC(KF_3840, "map", ref _ic[682], Fn((V _arrowThis3947, int _argc3938, V _a3940, V _a3941, V _a3942, V _a3943, V[] _rest3939) => {
V f_3946 = default;
{ V _t3944 = ListOf(_a3940);
{ V _t3945 = GetIdx(_t3944, 1D);
f_3946 = _t3945; }
}
return Call(fn_3936, V.Undef, f_3946);
}, 1, "", true)), "join", ref _ic[683], ((V)(";")));
}, 1, "", true);
{
V i_3948 = default;
i_3948 = ((V)(0D));
while (true) {
V i_3948_it = i_3948;
if (!(LtN(i_3948_it, N_3827))) break;
V dP_3950 = default;
V dM_3951 = default;
V d0_3952 = default;
V A_3953 = default;
dP_3950 = Fn((V _arrowThis3961, int _argc3954, V f_3960, V _a3957, V _a3958, V _a3959, V[] _rest3955) => {
Tup a_3962 = default;
Tup b_3963 = default;
a_3962 = CallT(E_3842, V.Undef, i_3948_it, f_3960);
b_3963 = CallT(E_3842, V.Undef, Add(i_3948_it, ((V)(1D))), f_3960);
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_16, V.Undef, a_3962.Get(0))).S(" ").V(Call(f1_16, V.Undef, a_3962.Get(1))).S("L").V(Call(f1_16, V.Undef, b_3963.Get(0))).S(" ").V(Call(f1_16, V.Undef, b_3963.Get(1))).S("L").V(Call(f1_16, V.Undef, b_3963.Get(0))).S(" ").V(Call(f1_16, V.Undef, b_3963.Get(2))).S("L").V(Call(f1_16, V.Undef, a_3962.Get(0))).S(" ").V(Call(f1_16, V.Undef, a_3962.Get(2))).S("Z").End()));
return default;
}, 1, "", true);
dM_3951 = Fn((V _arrowThis3971, int _argc3964, V f_3970, V _a3967, V _a3968, V _a3969, V[] _rest3965) => {
Tup a_3972 = default;
Tup b_3973 = default;
a_3972 = CallT(E_3842, V.Undef, i_3948_it, f_3970);
b_3973 = CallT(E_3842, V.Undef, Add(i_3948_it, ((V)(1D))), f_3970);
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_16, V.Undef, a_3972.Get(0))).S(" ").V(Call(f1_16, V.Undef, a_3972.Get(3))).S("L").V(Call(f1_16, V.Undef, b_3973.Get(0))).S(" ").V(Call(f1_16, V.Undef, b_3973.Get(3))).End()));
return default;
}, 1, "", true);
d0_3952 = Call(dP_3950, V.Undef, ((V)(0D)));
A_3953 = Fn((V _arrowThis3982, int _argc3974, V nm_3980, V fn_3981, V _a3978, V _a3979, V[] _rest3975) => {
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"").V(nm_3980).S("\" values=\"").V(Call(vals_3843, V.Undef, fn_3981)).S("\" dur=\"36s\"").V(KT_3841).S(" repeatCount=\"indefinite\"/>").End()));
}, 2, "", true);
s_3836.S("<path d=\"").V(d0_3952).S("\" fill=\"#b8d0dc\" opacity=\"0.12\">").V(Call(A_3953, V.Undef, ((V)("d")), dP_3950)).S("</path><path d=\"").V(d0_3952).S("\" fill=\"url(#gl)\">").V(Call(A_3953, V.Undef, ((V)("d")), dP_3950)).S("</path><path d=\"").V(d0_3952).S("\" fill=\"#ffffff\" opacity=\"0.04\">").V(Call(A_3953, V.Undef, ((V)("d")), dP_3950)).V(Call(A_3953, V.Undef, ((V)("opacity")), Fn((V _arrowThis3990, int _argc3983, V f_3989, V _a3986, V _a3987, V _a3988, V[] _rest3984) => {
return Call(n4_17, V.Undef, ((V)((0.04 + ((NumTruthy((ToNum(i_3948_it) % 2D)) ? 0.05 : 0.3) * FdLibm.Sin((ToNum(f_3989) * 1.38)))))));
}, 1, "", true))).S("</path>").S("<path d=\"").V(d0_3952).S("\" fill=\"none\" stroke=\"").V(ST_3835).S("\" stroke-width=\"1.5\" stroke-linejoin=\"round\">").V(Call(A_3953, V.Undef, ((V)("d")), dP_3950)).S("</path><path d=\"").V(Call(dM_3951, V.Undef, ((V)(0D)))).S("\" stroke=\"").V(ST_3835).S("\" stroke-width=\"0.9\">").V(Call(A_3953, V.Undef, ((V)("d")), dM_3951)).S("</path><path d=\"").V(d0_3952).S("\" fill=\"none\" stroke=\"#5a5e66\" stroke-width=\"0.2\" transform=\"translate(-0.35 -0.35)\">").V(Call(A_3953, V.Undef, ((V)("d")), dP_3950)).S("</path>");
i_3948 = i_3948_it;
PostInc(ref i_3948, 1D);
}
}
{
V hP_3991 = default;
hP_3991 = Fn((V _arrowThis3999, int _argc3992, V f_3998, V _a3995, V _a3996, V _a3997, V[] _rest3993) => {
Tup e_4000 = default;
double k_4001 = 0;
e_4000 = CallT(E_3842, V.Undef, ((V)(N_3827)), f_3998);
k_4001 = ((ToNum(e_4000.Get(2)) - ToNum(e_4000.Get(1))) / (YB_3832 - YT_3831));
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_16, V.Undef, ((V)((ToNum(e_4000.Get(0)) - 1.4))))).S(" ").V(Call(f1_16, V.Undef, ((V)((YC_3833 - (5D * k_4001)))))).S("V").V(Call(f1_16, V.Undef, ((V)((YC_3833 + (5D * k_4001)))))).End()));
return default;
}, 1, "", true);
s_3836.S("<path d=\"").V(Call(hP_3991, V.Undef, ((V)(0D)))).S("\" stroke=\"url(#br)\" stroke-width=\"0.9\" stroke-linecap=\"round\"><animate attributeName=\"d\" values=\"").V(Call(vals_3843, V.Undef, hP_3991)).S("\" dur=\"36s\"").V(KT_3841).S(" repeatCount=\"indefinite\"/></path>");
}
s_3836.S("<path d=\"M-66 40H66L68 44H-68Z\" fill=\"url(#wn)\"/><path d=\"M-66 40.2H66\" stroke=\"#c08a58\" stroke-width=\"0.25\" opacity=\"0.8\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis4008, int _argc4002, V _a4004, V _a4005, V _a4006, V _a4007, V[] _rest4003) => {
double y_4009 = 0;
y_4009 = (40.6 + (ToNum(Call(R_3826, V.Undef)) * 3D));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(((-66D) + (ToNum(Call(R_3826, V.Undef)) * 40D)))))).S(" ").V(Call(f1_16, V.Undef, ((V)(y_4009)))).S("h").V(Call(f1_16, V.Undef, ((V)((20D + (ToNum(Call(R_3826, V.Undef)) * 60D)))))).S("\" stroke=\"#4a2a16\" stroke-width=\"0.12\" opacity=\"0.4\"/>").End()));
return default;
}, 0, "", true)), "join", ref _ic[684], ((V)("")))).S("<rect x=\"-68\" y=\"44\" width=\"136\" height=\"4.6\" fill=\"url(#wf)\"/><rect x=\"-68\" y=\"44\" width=\"136\" height=\"0.4\" fill=\"#d8a070\" opacity=\"0.7\"/><rect x=\"-68\" y=\"48.6\" width=\"136\" height=\"2\" fill=\"#000000\" opacity=\"0.25\" filter=\"url(#b1)\"/>");
s_3836.S("<g filter=\"url(#b2)\"><ellipse cx=\"0\" cy=\"42.4\" rx=\"40\" ry=\"1.8\" fill=\"#ffd89a\" opacity=\"0.25\"/></g>");
coupe_3844 = Fn((V _arrowThis4018, int _argc4010, V x_4016, V c_4017, V _a4014, V _a4015, V[] _rest4011) => {
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(x_4016).S(" 42.6)\"><ellipse rx=\"2\" ry=\"0.4\" fill=\"#000000\" opacity=\"0.25\"/><path d=\"M-1.4 0H1.4L0.2 -0.4V-4L2.8 -5.6Q0 -7.2 -2.8 -5.6L-0.2 -4V-0.4Z\" fill=\"#ffffff\" opacity=\"0.35\" stroke=\"#ffffff\" stroke-width=\"0.15\" stroke-opacity=\"0.8\"/><path d=\"M-2.6 -5.6Q0 -4.4 2.6 -5.6Q0 -6.4 -2.6 -5.6Z\" fill=\"").V(c_4017).S("\" opacity=\"0.85\"/><circle cx=\"2.2\" cy=\"-6\" r=\"0.7\" fill=\"#f0a030\"/><path d=\"M-2 -5.8L-1 -6.6\" stroke=\"#ffffff\" stroke-width=\"0.2\" opacity=\"0.8\"/></g>").End()));
}, 2, "", true);
s_3836.V(Add(Call(coupe_3844, V.Undef, ((V)((-12D))), ((V)("#f08a4a"))), Call(coupe_3844, V.Undef, ((V)((-6D))), ((V)("#e8603a"))))).S("<g transform=\"translate(16 42.6)\"><ellipse rx=\"4.4\" ry=\"0.6\" fill=\"#000000\" opacity=\"0.25\"/><path d=\"M-4 -2.4Q0 0.8 4 -2.4Z\" fill=\"url(#br)\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)((-2D))), ((V)((-2.6)))), Arr(((V)(0.4)), ((V)((-3D)))), Arr(((V)(2.4)), ((V)((-2.5)))), Arr(((V)((-0.8))), ((V)((-3.9)))), Arr(((V)(1.4)), ((V)((-4D))))), "map", ref _ic[685], Fn((V _arrowThis4030, int _argc4019, V _a4021, V _a4022, V _a4023, V _a4024, V[] _rest4020) => {
V x_4027 = default;
V y_4029 = default;
{ V _t4025 = ListOf(_a4021);
{ V _t4026 = GetIdx(_t4025, 0D);
x_4027 = _t4026; }
{ V _t4028 = GetIdx(_t4025, 1D);
y_4029 = _t4028; }
}
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(x_4027).S("\" cy=\"").V(y_4029).S("\" rx=\"1.4\" ry=\"1.1\" fill=\"#f2d43a\"/><ellipse cx=\"").N((ToNum(x_4027) - 0.4)).S("\" cy=\"").N((ToNum(y_4029) - 0.4)).S("\" rx=\"0.5\" ry=\"0.35\" fill=\"#fff4a0\"/>").End()));
}, 1, "", true)), "join", ref _ic[686], ((V)("")))).S("<path d=\"M-1 -4.8q1 -1.2 2 -0.6\" stroke=\"#4a7a2a\" stroke-width=\"0.4\" fill=\"none\"/></g>");
return NewObj(2).Put("vb", Arr(((V)((-72D))), ((V)((-30D))), ((V)(144D)), ((V)(84D)))).Put("s", ((V)(s_3836.Str))).V;
return default;
}, 0, "", true));
Set(WIN_3164, "khydro", Fn((V _arrowThis4037, int _argc4031, V _a4033, V _a4034, V _a4035, V _a4036, V[] _rest4032) => {
V R_4038 = default;
double GX_4039 = 0;
double GT_4040 = 0;
double GB_4041 = 0;
V ROWS_4042 = default;
JsStrBuf s_4043 = null;
JsStrBuf sc_4044 = null;
V lettuce_4045 = default;
V kale_4046 = default;
V straw_4047 = default;
V ROWP_4048 = default;
R_4038 = Call(rng_13, V.Undef, ((V)("khy")));
GX_4039 = 76D;
GT_4040 = (-40D);
GB_4041 = 90D;
ROWS_4042 = Arr(((V)((-16D))), ((V)(12D)), ((V)(40D)), ((V)(68D)));
s_4043 = new JsStrBuf(JsStrBuf.Begin().S("<defs>").V(WDEF_3165).S("<linearGradient id=\"k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#a8c8e0\"/><stop offset=\"0.5\" stop-color=\"#f6dcb0\"/><stop offset=\"0.75\" stop-color=\"#f8c890\"/><stop offset=\"1\" stop-color=\"#e8b47a\"/></linearGradient><radialGradient id=\"sun\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#fff6d8\"/><stop offset=\"0.3\" stop-color=\"#ffdc98\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#ffc878\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"bg\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff2c0\"/><stop offset=\"0.35\" stop-color=\"#e8bc62\"/><stop offset=\"0.7\" stop-color=\"#b08032\"/><stop offset=\"1\" stop-color=\"#7a5418\"/></linearGradient><linearGradient id=\"bv\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8a6420\"/><stop offset=\"0.45\" stop-color=\"#f6dc96\"/><stop offset=\"1\" stop-color=\"#9a7228\"/></linearGradient>").S("<linearGradient id=\"gw\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffe2a0\" stop-opacity=\"0.32\"/><stop offset=\"1\" stop-color=\"#ffe2a0\" stop-opacity=\"0\"/></linearGradient><linearGradient id=\"bz\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#7a5a34\"/><stop offset=\"1\" stop-color=\"#3a2a18\"/></linearGradient>").S("<radialGradient id=\"lt\" cx=\"50%\" cy=\"70%\" r=\"60%\"><stop offset=\"0\" stop-color=\"#d8f0a0\"/><stop offset=\"0.6\" stop-color=\"#9ccc5a\"/><stop offset=\"1\" stop-color=\"#6a9a3a\"/></radialGradient><clipPath id=\"gc\"><rect x=\"-76\" y=\"-40\" width=\"152\" height=\"130\"/></clipPath></defs>").End());
s_4043.S("<rect x=\"-80\" y=\"-44\" width=\"160\" height=\"142\" fill=\"#000000\" opacity=\"0.16\" filter=\"url(#b2)\"/>");
sc_4044 = JsStrBuf.Local(JsStrBuf.Begin().S("<rect x=\"-76\" y=\"-40\" width=\"152\" height=\"130\" fill=\"url(#k)\"/><circle cx=\"-34\" cy=\"34\" r=\"34\" fill=\"url(#sun)\"/><circle cx=\"-34\" cy=\"34\" r=\"5\" fill=\"#fff4d0\"/>").V(Call(drift_3171, V.Undef, Add(Add(Call(cloud_3170, V.Undef, ((V)((-50D))), ((V)((-28D))), ((V)(1.1)), ((V)("#fbeedc"))), Call(cloud_3170, V.Undef, ((V)(10D)), ((V)((-32D))), ((V)(0.8)), ((V)("#fbeedc")))), Call(cloud_3170, V.Undef, ((V)(46D)), ((V)((-20D))), ((V)(0.7)), ((V)("#f8e6d0")))), ((V)(152D)), ((V)(120D)))).End());
sc_4044.S("<g>").V(Call(at_47, V.Undef, ((V)("translate")), ((V)("-90 0;90 -10")), ((V)(40D)))).V(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis4056, int _argc4049, V i_4055, V _a4052, V _a4053, V _a4054, V[] _rest4050) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N((ToNum(i_4055) * 5D)).S(" ").N(((ToNum(i_4055) * 2D) - 22D)).S("q1 -1 2 0q1 -1 2 0\" stroke=\"#5a4a3a\" stroke-width=\"0.3\" fill=\"none\"/>").End()));
}, 1, "", true)), "join", ref _ic[687], ((V)("")))).S("</g>");
sc_4044.S("<path d=\"M-76 30Q-50 20 -26 28T22 22T76 26V90H-76Z\" fill=\"#b8a8a8\" opacity=\"0.7\"/><path d=\"M-76 38Q-40 32 0 37T76 35V90H-76Z\" fill=\"#9ab0b8\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis4064, int _argc4057, V i_4063, V _a4060, V _a4061, V _a4062, V[] _rest4058) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((-60D) + (ToNum(i_4063) * 22D))).S(" ").N((40D + (ToNum(i_4063) % 2D))).S("h").N((8D + ((ToNum(i_4063) % 3D) * 3D))).S("\" stroke=\"#fff2d0\" stroke-width=\"0.4\" opacity=\"0.5\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.2;0.6;0.2")), Add(((V)(5D)), i_4063), i_4063, Call(SPL_15, V.Undef, ((V)(2D))))).S("</path>").End()));
}, 1, "", true)), "join", ref _ic[688], ((V)(""))));
sc_4044.S("<path d=\"M-76 50Q-30 42 10 48T76 46V90H-76Z\" fill=\"#a8b06a\"/><path d=\"M-76 62Q-20 54 30 60T76 58V90H-76Z\" fill=\"#8a9a52\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(14D)), Fn((V _arrowThis4072, int _argc4065, V i_4071, V _a4068, V _a4069, V _a4070, V[] _rest4066) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M-76 ").N((52D + (ToNum(i_4071) * 2.8))).S("Q0 ").N((44D + (ToNum(i_4071) * 3D))).S(" 76 ").N((50D + (ToNum(i_4071) * 2.8))).S("\" stroke=\"#6a7a3a\" stroke-width=\"0.3\" fill=\"none\" opacity=\"0.45\"/>").End()));
}, 1, "", true)), "join", ref _ic[689], ((V)(""))));
sc_4044.V(InvokeC(InvokeC(Arr(Arr(((V)((-62D))), ((V)(50D))), Arr(((V)((-56D))), ((V)(52D))), Arr(((V)(48D)), ((V)(48D))), Arr(((V)(56D)), ((V)(50D))), Arr(((V)(62D)), ((V)(49D)))), "map", ref _ic[690], Fn((V _arrowThis4085, int _argc4073, V _a4075, V i_4079, V _a4077, V _a4078, V[] _rest4074) => {
V x_4082 = default;
V y_4084 = default;
{ V _t4080 = ListOf(_a4075);
{ V _t4081 = GetIdx(_t4080, 0D);
x_4082 = _t4081; }
{ V _t4083 = GetIdx(_t4080, 1D);
y_4084 = _t4083; }
}
return Call(sway_3172, V.Undef, x_4082, y_4084, ((V)(1D)), ((V)(1.2)), Add(((V)(5D)), i_4079), i_4079, ((V)("<path d=\"M0 0Q-1.6 -6 0 -12Q1.6 -6 0 0Z\" fill=\"#4a6a3a\"/><path d=\"M0 0Q-0.6 -6 0 -11\" stroke=\"#6a8a4a\" stroke-width=\"0.3\" fill=\"none\"/>")));
}, 2, "", true)), "join", ref _ic[691], ((V)(""))));
s_4043.S("<g clip-path=\"url(#gc)\">").S(sc_4044.Str).S("<rect x=\"-76\" y=\"-40\" width=\"152\" height=\"130\" fill=\"url(#gref)\" opacity=\"0.6\"/></g>");
InvokeC(Arr(((V)((-56D))), ((V)((-19D))), ((V)(19D)), ((V)(56D))), "forEach", ref _ic[692], Fn((V _arrowThis4093, int _argc4086, V x_4092, V _a4089, V _a4090, V _a4091, V[] _rest4087) => {
return ((V)(s_4043.S("<rect x=\"").N((ToNum(x_4092) - 0.5)).S("\" y=\"-40\" width=\"1\" height=\"130\" fill=\"url(#bv)\"/>").Str));
}, 1, "", true));
lettuce_4045 = Fn((V _arrowThis4100, int _argc4094, V _a4096, V _a4097, V _a4098, V _a4099, V[] _rest4095) => {
JsStrBuf o_4101 = null;
o_4101 = JsStrBuf.Local("");
{
double i_4102 = 0;
i_4102 = 0D;
while (true) {
if (!((i_4102 < 9D))) break;
double a_4104 = 0;
double d_4105 = 0;
a_4104 = (((-PI_11) / 2D) + ((i_4102 - 4D) * 0.36));
d_4105 = (NumTruthy((i_4102 % 2D)) ? 2.4 : 3.2);
o_4101.S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)((FdLibm.Cos(a_4104) * d_4105))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((((FdLibm.Sin(a_4104) * d_4105) * 0.8) - 1D))))).S("\" rx=\"2.2\" ry=\"1.7\" transform=\"rotate(").V(Call(f1_16, V.Undef, ((V)((((a_4104 * 180D) / PI_11) + 90D))))).S(" ").V(Call(f1_16, V.Undef, ((V)((FdLibm.Cos(a_4104) * d_4105))))).S(" ").V(Call(f1_16, V.Undef, ((V)((((FdLibm.Sin(a_4104) * d_4105) * 0.8) - 1D))))).S(")\" fill=\"url(#lt)\" stroke=\"#c8e890\" stroke-width=\"0.2\"/>");
i_4102++;
}
}
return ((V)(string.Concat(o_4101.Str, "<ellipse cy=\"-2.2\" rx=\"1.6\" ry=\"1.2\" fill=\"#e0f4b0\"/>")));
return default;
}, 0, "", true);
kale_4046 = Fn((V _arrowThis4112, int _argc4106, V _a4108, V _a4109, V _a4110, V _a4111, V[] _rest4107) => {
return InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis4120, int _argc4113, V i_4119, V _a4116, V _a4117, V _a4118, V[] _rest4114) => {
double a_4121 = 0;
a_4121 = ((ToNum(i_4119) - 2.5) * 0.3);
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0Q").V(Call(f1_16, V.Undef, ((V)(((FdLibm.Sin(a_4121) * 4D) - 1D))))).S(" ").V(Call(f1_16, V.Undef, ((V)((-4D))))).S(" ").V(Call(f1_16, V.Undef, ((V)((FdLibm.Sin(a_4121) * 6D))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-7D) - (ToNum(i_4119) % 2D)))))).S("Q").V(Call(f1_16, V.Undef, ((V)(((FdLibm.Sin(a_4121) * 4D) + 1.4))))).S(" -3 0 0Z\" fill=\"").S((NumTruthy((ToNum(i_4119) % 2D)) ? "#3a6a5a" : "#4a7a64")).S("\" stroke=\"#6a9a84\" stroke-width=\"0.25\" stroke-dasharray=\"0.5 0.3\"/>").End()));
return default;
}, 1, "", true)), "join", ref _ic[693], ((V)("")));
}, 0, "", true);
straw_4047 = Fn((V _arrowThis4129, int _argc4122, V j_4128, V _a4125, V _a4126, V _a4127, V[] _rest4123) => {
V o_4130 = default;
V berry_4131 = default;
o_4130 = InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis4139, int _argc4132, V i_4138, V _a4135, V _a4136, V _a4137, V[] _rest4133) => {
double a_4140 = 0;
a_4140 = ((ToNum(i_4138) - 1D) * 0.7);
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 0L").V(Call(f1_16, V.Undef, ((V)((FdLibm.Sin(a_4140) * 3D))))).S(" ").V(Call(f1_16, V.Undef, ((V)((-3.4))))).S("\" stroke=\"#4a7a2a\" stroke-width=\"0.3\"/><ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)((FdLibm.Sin(a_4140) * 3D))))).S("\" cy=\"-3.8\" rx=\"1.5\" ry=\"1.1\" fill=\"#4e8a34\" stroke=\"#3a6a24\" stroke-width=\"0.15\"/>").End()));
return default;
}, 1, "", true)), "join", ref _ic[694], ((V)("")));
o_4130 = ((V)(JsStrBuf.Begin().V(o_4130).S("<path d=\"M0.6 0.4Q2.6 3 2.2 6.4M-0.4 0.4Q-1.6 2.4 -1.2 4.6\" stroke=\"#6a8a3a\" stroke-width=\"0.25\" fill=\"none\"/>").End()));
berry_4131 = Fn((V _arrowThis4151, int _argc4141, V x_4147, V y_4148, V c_4149, V ani_4150, V[] _rest4142) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(x_4147).S(" ").N((ToNum(y_4148) - 0.6)).S("q1.2 0 1 1.2q-0.3 1.4 -1 1.8q-0.7 -0.4 -1 -1.8q-0.2 -1.2 1 -1.2Z\" fill=\"").V(c_4149).S("\">").V((Truthy(ani_4150) ? Call(an_14, V.Undef, ((V)("fill")), ((V)("#b8d86a;#e8463c;#d8303a;#b8d86a")), ((V)(24D)), ((V)((ToNum(j_4128) * 3D))), ((V)(" keyTimes=\"0;0.4;0.85;1\""))) : ((V)("")))).S("</path><circle cx=\"").N((ToNum(x_4147) - 0.3)).S("\" cy=\"").V(Add(y_4148, ((V)(0.2)))).S("\" r=\"0.12\" fill=\"#fff4b0\"/><circle cx=\"").V(Add(x_4147, ((V)(0.3)))).S("\" cy=\"").V(Add(y_4148, ((V)(0.6)))).S("\" r=\"0.12\" fill=\"#fff4b0\"/><path d=\"M").N((ToNum(x_4147) - 0.6)).S(" ").N((ToNum(y_4148) - 0.6)).S("l0.6 0.3l0.6 -0.3\" stroke=\"#4a8a2a\" stroke-width=\"0.3\" fill=\"none\"/>").End()));
}, 4, "", true);
o_4130 = ((V)(JsStrBuf.Begin().V(o_4130).V(Add(Call(berry_4131, V.Undef, ((V)(2.2)), ((V)(6.6)), ((V)("#e8463c")), ((V)((ToNum(j_4128) % 2D)))), Call(berry_4131, V.Undef, ((V)((-1.2))), ((V)(4.8)), ((V)("#d8303a")), ((V)(0D))))).S("<circle cx=\"-2\" cy=\"-1\" r=\"0.7\" fill=\"#ffffff\"/><circle cx=\"-2\" cy=\"-1\" r=\"0.25\" fill=\"#f2c83a\"/>").End()));
return o_4130;
return default;
}, 1, "", true);
ROWP_4048 = Arr(Arr(((V)("L")), ((V)("basil"))), Arr(((V)("S"))), Arr(((V)("K")), ((V)("pars"))), Arr(((V)("basil")), ((V)("thyme")), ((V)("mint")), ((V)("L"))));
InvokeC(ROWS_4042, "forEach", ref _ic[697], Fn((V _arrowThis4160, int _argc4152, V y_4158, V ri_4159, V _a4156, V _a4157, V[] _rest4153) => {
V kinds_4161 = default;
kinds_4161 = GetK(ROWP_4048, ri_4159);
s_4043.S("<g filter=\"url(#b2)\"><path d=\"M-74 ").V(Add(y_4158, ((V)(3.6)))).S("H74L80 ").V(Add(y_4158, ((V)(26D)))).S("H-80Z\" fill=\"url(#gw)\" opacity=\"0.9\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.7;1;0.7")), ((V)(7D)), ((V)((ToNum(ri_4159) * 1.4))), Call(SPL_15, V.Undef, ((V)(2D))))).S("</path></g>");
{
double i_4162 = 0;
i_4162 = 0D;
while (true) {
if (!((i_4162 < 10D))) break;
double x_4164 = 0;
V k_4165 = default;
double ph_4166 = 0;
x_4164 = ((-67.5) + (i_4162 * 15D));
k_4165 = GetIdx(kinds_4161, (i_4162 % ToNum(GetC(kinds_4161, "length", ref _ic[695]))));
ph_4166 = (((i_4162 * 0.37) + (ToNum(ri_4159) * 0.6)) % 3D);
s_4043.S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)(x_4164)))).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(y_4158, ((V)(0.2))))).S("\" rx=\"2.6\" ry=\"0.6\" fill=\"#2a2014\"/>");
s_4043.V((SEqS(k_4165, "L") ? Call(sway_3172, V.Undef, ((V)(x_4164)), y_4158, ((V)(1.75)), ((V)(1.2)), ((V)((5D + ph_4166))), ((V)(ph_4166)), Call(lettuce_4045, V.Undef)) : (SEqS(k_4165, "K") ? Call(sway_3172, V.Undef, ((V)(x_4164)), y_4158, ((V)(1.6)), ((V)(1.8)), ((V)((4.6 + ph_4166))), ((V)(ph_4166)), Call(kale_4046, V.Undef)) : (SEqS(k_4165, "S") ? Call(sway_3172, V.Undef, ((V)(x_4164)), y_4158, ((V)(1.7)), ((V)(2.4)), ((V)((5D + ph_4166))), ((V)(ph_4166)), Call(straw_4047, V.Undef, ((V)(i_4162)))) : Call(herb_3177, V.Undef, k_4165, ((V)(x_4164)), y_4158, ((V)(1.15)), ((V)(ph_4166)))))));
i_4162++;
}
}
s_4043.S("<rect x=\"-76\" y=\"").V(y_4158).S("\" width=\"152\" height=\"3.4\" rx=\"1.2\" fill=\"url(#bg)\"/><rect x=\"-76\" y=\"").V(Add(y_4158, ((V)(0.4)))).S("\" width=\"152\" height=\"0.4\" fill=\"#fff6d0\" opacity=\"0.8\"/><rect x=\"-76\" y=\"").V(Add(y_4158, ((V)(3.4)))).S("\" width=\"152\" height=\"0.9\" fill=\"#3a2a14\" opacity=\"0.5\"/>");
s_4043.S("<rect x=\"-72\" y=\"").V(Add(y_4158, ((V)(4.4)))).S("\" width=\"144\" height=\"0.9\" rx=\"0.45\" fill=\"#8a6420\"/><rect x=\"-71\" y=\"").V(Add(y_4158, ((V)(5D)))).S("\" width=\"142\" height=\"0.35\" rx=\"0.18\" fill=\"#fff2c8\"/>");
if (LtN(ri_4159, 3D)) {
double x_4167 = 0;
x_4167 = (NumTruthy((ToNum(ri_4159) % 2D)) ? (-73D) : 73D);
s_4043.S("<path d=\"M").N(x_4167).S(" ").V(Add(y_4158, ((V)(3.4)))).S("V").V(GetK(ROWS_4042, Add(ri_4159, ((V)(1D))))).S("\" stroke=\"#e8f2f4\" stroke-width=\"0.5\" stroke-dasharray=\"1.2 0.9\" opacity=\"0.6\"><animate attributeName=\"stroke-dashoffset\" values=\"0;-4.2\" dur=\"0.9s\" repeatCount=\"indefinite\"/></path>");
}
InvokeC(Arr(((V)((-38D))), ((V)(0D)), ((V)(38D))), "forEach", ref _ic[696], Fn((V _arrowThis4176, int _argc4168, V x_4174, V j_4175, V _a4172, V _a4173, V[] _rest4169) => {
return ((V)(s_4043.S("<ellipse cx=\"").V(Add(x_4174, ((V)((ToNum(ri_4159) * 4D))))).S("\" cy=\"").N((ToNum(y_4158) - 4D)).S("\" rx=\"1\" ry=\"0.6\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0;0;0.45;0")), ((V)(9D)), ((V)(((ToNum(ri_4159) * 1.7) + (ToNum(j_4175) * 2.9)))), ((V)(" keyTimes=\"0;0.8;0.86;1\"")))).V(Call(an_14, V.Undef, ((V)("rx")), ((V)("1;1;1;7")), ((V)(9D)), ((V)(((ToNum(ri_4159) * 1.7) + (ToNum(j_4175) * 2.9)))), ((V)(" keyTimes=\"0;0.8;0.86;1\"")))).V(Call(an_14, V.Undef, ((V)("ry")), ((V)("0.6;0.6;0.6;3")), ((V)(9D)), ((V)(((ToNum(ri_4159) * 1.7) + (ToNum(j_4175) * 2.9)))), ((V)(" keyTimes=\"0;0.8;0.86;1\"")))).S("</ellipse>").Str));
}, 2, "", true));
return default;
}, 2, "", true));
s_4043.S("<rect x=\"-78\" y=\"84\" width=\"156\" height=\"12\" fill=\"url(#bz)\"/><rect x=\"-78\" y=\"84\" width=\"156\" height=\"0.6\" fill=\"#d8b070\"/><rect x=\"-78\" y=\"95.4\" width=\"156\" height=\"0.6\" fill=\"#ffe2a0\" opacity=\"0.7\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.5;0.8;0.5")), ((V)(6D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))).S("</rect>");
s_4043.V(InvokeC(Call(rep_18, V.Undef, ((V)(26D)), Fn((V _arrowThis4184, int _argc4177, V i_4183, V _a4180, V _a4181, V _a4182, V[] _rest4178) => {
return ((V)(JsStrBuf.Begin().S("<rect x=\"").N(((-75D) + (ToNum(i_4183) * 5.8))).S("\" y=\"86.2\" width=\"0.5\" height=\"7\" fill=\"#2a1e10\" opacity=\"0.5\"/>").End()));
}, 1, "", true)), "join", ref _ic[698], ((V)("")))).S("<rect x=\"46\" y=\"87\" width=\"24\" height=\"5.6\" rx=\"0.6\" fill=\"url(#bv)\"/><text x=\"58\" y=\"90.8\" text-anchor=\"middle\" font-family=\"Georgia,'Times New Roman',serif\" font-size=\"2\" fill=\"#4a3210\" letter-spacing=\"0.1\">pH 6.1 \u00b7 22\u00b0C</text>");
s_4043.S("<rect x=\"-77\" y=\"-41\" width=\"154\" height=\"132\" fill=\"none\" stroke=\"url(#bv)\" stroke-width=\"1.2\"/><rect x=\"-78.4\" y=\"-42.4\" width=\"156.8\" height=\"134.8\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.2\" stroke-width=\"0.6\"/>");
return NewObj(2).Put("vb", Arr(((V)((-82D))), ((V)((-46D))), ((V)(164D)), ((V)(144D)))).Put("s", ((V)(s_4043.Str))).V;
return default;
}, 0, "", true));
}
{
V camW_4185 = default;
V tanF_4186 = default;
V FR_4187 = default;
V box3_4188 = default;
V cyl3_4189 = default;
V WD_4190 = default;
V ext_4191 = default;
V DEF19_4192 = default;
V PP_4193 = default;
V poly3_4194 = default;
V line3_4195 = default;
V swayAt_4196 = default;
V ryOf_4197 = default;
V ell3_4198 = default;
V jar_4199 = default;
V mugH_4200 = default;
V mugC_4201 = default;
{ V _t4202 = H_12;
if (_t4202.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4202));
{ V _t4203 = Get(_t4202, "cam");
camW_4185 = _t4203; }
{ V _t4204 = Get(_t4202, "tanF");
tanF_4186 = _t4204; }
{ V _t4205 = Get(_t4202, "FR");
FR_4187 = _t4205; } }
{ V _t4206 = GetC(RD_8, "H15", ref _ic[699]);
if (_t4206.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4206));
{ V _t4207 = Get(_t4206, "box3");
box3_4188 = _t4207; }
{ V _t4208 = Get(_t4206, "cyl3");
cyl3_4189 = _t4208; } }
{ V _t4209 = GetC(RD_8, "H12", ref _ic[700]);
if (_t4209.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4209));
{ V _t4210 = Get(_t4209, "WD");
WD_4190 = _t4210; } }
{ V _t4211 = GetC(RD_8, "H11", ref _ic[701]);
if (_t4211.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4211));
{ V _t4212 = Get(_t4211, "ext");
ext_4191 = _t4212; } }
DEF19_4192 = GetC(GetC(RD_8, "H19", ref _ic[702]), "DEF19", ref _ic[703]);
PP_4193 = Fn((V _arrowThis4221, int _argc4213, V C_4219, V p_4220, V _a4217, V _a4218, V[] _rest4214) => {
V q_4222 = default;
q_4222 = InvokeC(C_4219, "P", ref _ic[704], p_4220);
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, GetIdx(q_4222, 0D))).S(" ").V(Call(f1_16, V.Undef, GetIdx(q_4222, 1D))).End()));
return default;
}, 2, "", true);
poly3_4194 = Fn((V _arrowThis4233, int _argc4223, V C_4229, V P_4230, V fill_4231, V ex_4232, V[] _rest4224) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(P_4230, "map", ref _ic[705], Fn((V _arrowThis4241, int _argc4234, V p_4240, V _a4237, V _a4238, V _a4239, V[] _rest4235) => {
return Call(PP_4193, V.Undef, C_4229, p_4240);
}, 1, "", true)), "join", ref _ic[706], ((V)("L")))).S("Z\" fill=\"").V(fill_4231).S("\"").S((Truthy(ex_4232) ? JsStrBuf.Begin().S(" ").V(ex_4232).End() : "")).S("/>").End()));
}, 4, "", true);
line3_4195 = Fn((V _arrowThis4253, int _argc4242, V C_4248, V P_4249, V w_4250, V col_4251, V[] _rest4243) => {
V ex_4252 = default;
ex_4252 = (_argc4242 > 4 ? _rest4243[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(InvokeC(InvokeC(P_4249, "map", ref _ic[707], Fn((V _arrowThis4261, int _argc4254, V p_4260, V _a4257, V _a4258, V _a4259, V[] _rest4255) => {
return Call(PP_4193, V.Undef, C_4248, p_4260);
}, 1, "", true)), "join", ref _ic[708], ((V)("L")))).S("\" stroke=\"").V(col_4251).S("\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_4250) * ToNum(GetC(C_4248, "k", ref _ic[709]))))))).S("\" fill=\"none\" stroke-linecap=\"round\" stroke-linejoin=\"round\"").S((Truthy(ex_4252) ? JsStrBuf.Begin().S(" ").V(ex_4252).End() : "")).S("/>").End()));
}, 5, "", true);
swayAt_4196 = Fn((V _arrowThis4274, int _argc4262, V C_4268, V p_4269, V a_4270, V d_4271, V[] _rest4263) => {
V q_4275 = default;
V o_4276 = default;
V ph_4272 = default;
V inner_4273 = default;
ph_4272 = (_argc4262 > 4 ? _rest4263[0] : V.Undef);
inner_4273 = (_argc4262 > 5 ? _rest4263[1] : V.Undef);
q_4275 = InvokeC(C_4268, "P", ref _ic[710], p_4269);
o_4276 = ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, GetIdx(q_4275, 0D))).S(" ").V(Call(f1_16, V.Undef, GetIdx(q_4275, 1D))).End()));
return ((V)(JsStrBuf.Begin().S("<g>").V(Call(at_47, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().N((-ToNum(a_4270))).S(" ").V(o_4276).S(";").V(a_4270).S(" ").V(o_4276).S(";").N((-ToNum(a_4270))).S(" ").V(o_4276).End())), d_4271, ((V)((-ToNum(ph_4272)))), Call(SPL_15, V.Undef, ((V)(2D))))).V(inner_4273).S("</g>").End()));
return default;
}, 6, "", true);
ryOf_4197 = Fn((V _arrowThis4288, int _argc4277, V C_4283, V x_4284, V y_4285, V z_4286, V[] _rest4278) => {
V a_4289 = default;
V b_4290 = default;
V r_4287 = default;
r_4287 = (_argc4277 > 4 ? _rest4278[0] : V.Undef);
a_4289 = InvokeC(C_4283, "P", ref _ic[711], Arr(x_4284, y_4285, z_4286));
b_4290 = InvokeC(C_4283, "P", ref _ic[712], Arr(x_4284, y_4285, Add(z_4286, r_4287)));
return ((V)(System.Math.Abs((ToNum(GetIdx(b_4290, 1D)) - ToNum(GetIdx(a_4289, 1D))))));
return default;
}, 5, "", true);
ell3_4198 = Fn((V _arrowThis4304, int _argc4291, V C_4297, V x_4298, V y_4299, V z_4300, V[] _rest4292) => {
V q_4305 = default;
V r_4301 = default;
V fill_4302 = default;
V ex_4303 = default;
r_4301 = (_argc4291 > 4 ? _rest4292[0] : V.Undef);
fill_4302 = (_argc4291 > 5 ? _rest4292[1] : V.Undef);
ex_4303 = (_argc4291 > 6 ? _rest4292[2] : V.Undef);
q_4305 = InvokeC(C_4297, "P", ref _ic[713], Arr(x_4298, y_4299, z_4300));
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, GetIdx(q_4305, 0D))).S("\" cy=\"").V(Call(f1_16, V.Undef, GetIdx(q_4305, 1D))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(r_4301) * ToNum(GetC(C_4297, "k", ref _ic[714]))))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)(Max(0.2, ToNum(Call(ryOf_4197, V.Undef, C_4297, x_4298, y_4299, z_4300, r_4301))))))).S("\" fill=\"").V(fill_4302).S("\"").S((Truthy(ex_4303) ? JsStrBuf.Begin().S(" ").V(ex_4303).End() : "")).S("/>").End()));
return default;
}, 7, "", true);
jar_4199 = Fn((V _arrowThis4320, int _argc4306, V C_4312, V x_4313, V y_4314, V z_4315, V[] _rest4307) => {
V b_4321 = default;
V t_4322 = default;
double rx_4323 = 0;
double ry_4324 = 0;
V g_4325 = default;
V body_4326 = default;
V r_4316 = default;
V h_4317 = default;
V inner_4318 = default;
V tint_4319 = default;
r_4316 = (_argc4306 > 4 ? _rest4307[0] : V.Undef);
h_4317 = (_argc4306 > 5 ? _rest4307[1] : V.Undef);
inner_4318 = (_argc4306 > 6 ? _rest4307[2] : V.Undef);
tint_4319 = (_argc4306 > 7 ? _rest4307[3] : V.Undef);
b_4321 = InvokeC(C_4312, "P", ref _ic[715], Arr(x_4313, y_4314, z_4315));
t_4322 = InvokeC(C_4312, "P", ref _ic[716], Arr(x_4313, Add(y_4314, h_4317), z_4315));
rx_4323 = (ToNum(r_4316) * ToNum(GetC(C_4312, "k", ref _ic[717])));
ry_4324 = Max(0.3, ToNum(Call(ryOf_4197, V.Undef, C_4312, x_4313, y_4314, z_4315, r_4316)));
g_4325 = (tint_4319 is var _t4327 && Truthy(_t4327) ? _t4327 : ((V)("#dcefee")));
body_4326 = ((V)(JsStrBuf.Begin().S("M").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(t_4322, 0D)) - rx_4323))))).S(" ").V(Call(f1_16, V.Undef, GetIdx(t_4322, 1D))).S("L").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(b_4321, 0D)) - rx_4323))))).S(" ").V(Call(f1_16, V.Undef, GetIdx(b_4321, 1D))).S("A").V(Call(f1_16, V.Undef, ((V)(rx_4323)))).S(" ").V(Call(f1_16, V.Undef, ((V)(ry_4324)))).S(" 0 0 0 ").V(Call(f1_16, V.Undef, Add(GetIdx(b_4321, 0D), ((V)(rx_4323))))).S(" ").V(Call(f1_16, V.Undef, GetIdx(b_4321, 1D))).S("L").V(Call(f1_16, V.Undef, Add(GetIdx(t_4322, 0D), ((V)(rx_4323))))).S(" ").V(Call(f1_16, V.Undef, GetIdx(t_4322, 1D))).S("A").V(Call(f1_16, V.Undef, ((V)(rx_4323)))).S(" ").V(Call(f1_16, V.Undef, ((V)(ry_4324)))).S(" 0 0 1 ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(t_4322, 0D)) - rx_4323))))).S(" ").V(Call(f1_16, V.Undef, GetIdx(t_4322, 1D))).S("Z").End()));
return ((V)(JsStrBuf.Begin().V((inner_4318 is var _t4328 && Truthy(_t4328) ? _t4328 : ((V)("")))).S("<path d=\"").V(body_4326).S("\" fill=\"").V(g_4325).S("\" opacity=\"0.32\"/><path d=\"").V(body_4326).S("\" fill=\"none\" stroke=\"#9fbcbc\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(GetC(C_4312, "k", ref _ic[718]))))))).S("\" opacity=\"0.8\"/>").S("<ellipse cx=\"").V(Call(f1_16, V.Undef, GetIdx(t_4322, 0D))).S("\" cy=\"").V(Call(f1_16, V.Undef, GetIdx(t_4322, 1D))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)(rx_4323)))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)(ry_4324)))).S("\" fill=\"none\" stroke=\"#f4fbfb\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.45 * ToNum(GetC(C_4312, "k", ref _ic[719]))))))).S("\" opacity=\"0.9\"/>").S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(b_4321, 0D)) - (rx_4323 * 0.62)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(b_4321, 1D)) - (0.6 * ToNum(GetC(C_4312, "k", ref _ic[720])))))))).S("L").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(t_4322, 0D)) - (rx_4323 * 0.62)))))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(t_4322, 1D), ((V)((0.8 * ToNum(GetC(C_4312, "k", ref _ic[721])))))))).S("\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.55 * ToNum(GetC(C_4312, "k", ref _ic[722]))))))).S("\" opacity=\"0.75\"/><path d=\"M").V(Call(f1_16, V.Undef, Add(GetIdx(b_4321, 0D), ((V)((rx_4323 * 0.5)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(b_4321, 1D)) - (1D * ToNum(GetC(C_4312, "k", ref _ic[723])))))))).S("L").V(Call(f1_16, V.Undef, Add(GetIdx(t_4322, 0D), ((V)((rx_4323 * 0.5)))))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(t_4322, 1D), ((V)((2D * ToNum(GetC(C_4312, "k", ref _ic[724])))))))).S("\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(GetC(C_4312, "k", ref _ic[725]))))))).S("\" opacity=\"0.5\"/>").End()));
return default;
}, 8, "", true);
mugH_4200 = Fn((V _arrowThis4343, int _argc4329, V C_4335, V x_4336, V y_4337, V z_4338, V[] _rest4330) => {
V P_4344 = default;
V r_4339 = default;
V h_4340 = default;
V col_4341 = default;
V side_4342 = default;
r_4339 = (_argc4329 > 4 ? _rest4330[0] : V.Undef);
h_4340 = (_argc4329 > 5 ? _rest4330[1] : V.Undef);
col_4341 = (_argc4329 > 6 ? _rest4330[2] : V.Undef);
side_4342 = (_argc4329 > 7 ? _rest4330[3] : V.Undef);
P_4344 = Call(rep_18, V.Undef, ((V)(9D)), FnTup((V _arrowThis4352, int _argc4345, V i_4351, V _a4348, V _a4349, V _a4350, V[] _rest4346) => {
double a_4353 = 0;
a_4353 = (((-PI_11) / 2D) + ((ToNum(i_4351) / 8D) * PI_11));
return new Tup(Add(x_4336, ((V)((ToNum(side_4342) * ToNum(Add(r_4339, ((V)(((FdLibm.Cos(a_4353) * ToNum(h_4340)) * 0.28))))))))), Add(Add(y_4337, ((V)((ToNum(h_4340) * 0.5)))), ((V)(((FdLibm.Sin(a_4353) * ToNum(h_4340)) * 0.3)))), z_4338);
return default;
}, 1, "", true));
return Add(Call(line3_4195, V.Undef, C_4335, P_4344, ((V)(0.9)), Call(shade_10, V.Undef, col_4341, ((V)(0.6)))), Call(line3_4195, V.Undef, C_4335, P_4344, ((V)(0.55)), col_4341));
return default;
}, 8, "", true);
mugC_4201 = Fn((V _arrowThis4368, int _argc4354, V C_4360, V x_4361, V y_4362, V z_4363, V[] _rest4355) => {
V r_4364 = default;
V h_4365 = default;
V col_4366 = default;
V inner_4367 = default;
r_4364 = (_argc4354 > 4 ? _rest4355[0] : V.Undef);
h_4365 = (_argc4354 > 5 ? _rest4355[1] : V.Undef);
col_4366 = (_argc4354 > 6 ? _rest4355[2] : V.Undef);
inner_4367 = (_argc4354 > 7 ? _rest4355[3] : V.Undef);
return Call(cyl3_4189, V.Undef, C_4360, Arr(x_4361, y_4362, z_4363), Arr(x_4361, Add(y_4362, h_4365), z_4363), r_4364, col_4366, NewObj(4).Put("n", ((V)(20D))).Put("mat", ((V)("gloss"))).Put("capCol", col_4366).Put("cap", Fn((V _arrowThis4376, int _argc4369, V cr_4375, V _a4372, V _a4373, V _a4374, V[] _rest4370) => {
return ((V)(JsStrBuf.Begin().S("<circle r=\"").V(Call(f1_16, V.Undef, cr_4375)).S("\" fill=\"").V(Call(shade_10, V.Undef, col_4366, ((V)(1.08)))).S("\"/><circle r=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(cr_4375) * 0.84))))).S("\" fill=\"").V((inner_4367 is var _t4377 && Truthy(_t4377) ? _t4377 : Call(shade_10, V.Undef, col_4366, ((V)(0.72))))).S("\"/>").End()));
}, 1, "cap", true)).V);
}, 8, "", true);
Set(N_70, "pine27", Fn((V _arrowThis4385, int _argc4378, V S_4384, V _a4381, V _a4382, V _a4383, V[] _rest4379) => {
V D_4386 = default;
D_4386 = NewObj(5).Put("w", ((V)(98D))).Put("d", ((V)(26D))).Put("mount", ((V)("wall"))).Put("elev", ((V)(46D))).Put("build", Fn((V _arrowThis4393, int _argc4387, V _a4389, V _a4390, V _a4391, V _a4392, V[] _rest4388) => {
return Arr();
}, 0, "build", true)).V;
Set(D_4386, "fx", Fn((V _arrowThis4401, int _argc4394, V ctx_4400, V _a4397, V _a4398, V _a4399, V[] _rest4395) => {
V C_4402 = default;
V R_4403 = default;
double PY_4404 = 0;
double PT_4405 = 0;
double PZ_4406 = 0;
V PN_4407 = default;
V RU_4408 = default;
V s_4409 = default;
V rust_4410 = default;
V gr_4411 = default;
V knot_4412 = default;
V top_4413 = default;
V front_4414 = default;
V hk_4415 = default;
V hq_4416 = default;
V k_4417 = default;
V tw_4418 = default;
V sp_4419 = default;
double Y_4420 = 0;
V sp1_4421 = default;
double A_4422 = 0;
V ax_4423 = default;
double PX_4424 = 0;
double PZp_4425 = 0;
V leaf_4426 = default;
JsStrBuf pl_4427 = null;
C_4402 = Call(camW_4185, V.Undef, ctx_4400);
R_4403 = Call(rng_13, V.Undef, ((V)("pine27")));
PY_4404 = 14D;
PT_4405 = (PY_4404 + 2.6);
PZ_4406 = 17.4;
PN_4407 = ((V)("#dab27a"));
RU_4408 = ((V)("#6e3f26"));
Call(ext_4191, V.Undef, C_4402, Arr(Arr(((V)((-50D))), ((V)((PT_4405 + 22D))), ((V)(0D))), Arr(((V)(50D)), ((V)((-16D))), ((V)(0D)))));
s_4409 = Call(WD_4190, V.Undef, C_4402, ((V)((-47D))), ((V)((PY_4404 - 0.6))), ((V)(0.05)), ((V)("<rect width=\"94\" height=\"5\" rx=\"2\" fill=\"#000000\" opacity=\"0.32\" filter=\"url(#m10b3)\"/>")));
InvokeC(Arr(((V)((-32D))), ((V)(32D))), "forEach", ref _ic[726], Fn((V _arrowThis4435, int _argc4428, V x_4434, V _a4431, V _a4432, V _a4433, V[] _rest4429) => {
s_4409 = Add(s_4409, Call(WD_4190, V.Undef, C_4402, ((V)((ToNum(x_4434) - 1.6))), ((V)((-8D))), ((V)(0.05)), ((V)("<path d=\"M0.4 0Q0.2 6 1.2 10Q0.6 16 1.6 22\" stroke=\"#8a4a22\" stroke-width=\"1.4\" fill=\"none\" opacity=\"0.32\" filter=\"url(#m12b1)\"/><path d=\"M2 0Q2.6 5 2.2 9\" stroke=\"#a85a28\" stroke-width=\"0.6\" fill=\"none\" opacity=\"0.3\"/>"))));
return default;
}, 1, "", true));
s_4409 = Add(s_4409, Call(WD_4190, V.Undef, C_4402, ((V)((-44D))), ((V)(6D)), ((V)(0.05)), ((V)("<path d=\"M0 0H18\" stroke=\"#5a5a5a\" stroke-width=\"0.25\" opacity=\"0.4\"/><circle cx=\"62\" cy=\"-3\" r=\"0.35\" fill=\"#4a4036\" opacity=\"0.7\"/><circle cx=\"66\" cy=\"-2.6\" r=\"0.35\" fill=\"#4a4036\" opacity=\"0.7\"/>"))));
rust_4410 = Fn((V _arrowThis4444, int _argc4436, V w_4442, V h_4443, V _a4440, V _a4441, V[] _rest4437) => {
return InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis4451, int _argc4445, V _a4447, V _a4448, V _a4449, V _a4450, V[] _rest4446) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_4403, V.Undef)) * ToNum(w_4442)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_4403, V.Undef)) * ToNum(h_4443)))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_4403, V.Undef)) * 0.5)))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((0.3 + (ToNum(Call(R_4403, V.Undef)) * 0.7)))))).S("\" fill=\"").S((LtN(Call(R_4403, V.Undef), 0.5) ? "#b8622e" : "#3a2416")).S("\" opacity=\"0.7\"/>").End()));
}, 0, "", true)), "join", ref _ic[727], ((V)("")));
}, 2, "", true);
InvokeC(Arr(((V)((-32D))), ((V)(32D))), "forEach", ref _ic[729], Fn((V _arrowThis4459, int _argc4452, V x_4458, V _a4455, V _a4456, V _a4457, V[] _rest4453) => {
Tup a_4460 = default;
Tup b_4461 = default;
Tup dv_4462 = default;
double L_4463 = 0;
V u_4464 = default;
s_4409 = Add(s_4409, Call(box3_4188, V.Undef, C_4402, NewObj(7).Put("c", Arr(x_4458, ((V)((-9D))), ((V)(1.2)))).Put("w", ((V)(1.9))).Put("h", ((V)((PY_4404 + 8.8)))).Put("d", ((V)(1.2))).Put("col", RU_4408).Put("r", ((V)(0.2))).Put("dec", NewObj(1).Put("f", Call(rust_4410, V.Undef, ((V)(1.9)), ((V)((PY_4404 + 9D))))).V).V));
InvokeC(Arr(((V)((-6D))), ((V)(2D)), ((V)(9D))), "forEach", ref _ic[728], Fn((V _arrowThis4472, int _argc4465, V y_4471, V _a4468, V _a4469, V _a4470, V[] _rest4466) => {
return (s_4409 = Add(s_4409, Call(cyl3_4189, V.Undef, C_4402, Arr(x_4458, y_4471, ((V)(1.8))), Arr(x_4458, y_4471, ((V)(2.3))), ((V)(0.55)), ((V)("#5a5048")), NewObj(1).Put("n", ((V)(10D))).V)));
}, 1, "", true));
a_4460 = new Tup(((V)(0D)), ((V)((-7D))), ((V)(1.8)));
b_4461 = new Tup(((V)(0D)), ((V)((PY_4404 - 1.6))), ((V)(14.4)));
dv_4462 = new Tup(((V)(0D)), ((V)((ToNum(b_4461.Get(1)) - ToNum(a_4460.Get(1))))), ((V)((ToNum(b_4461.Get(2)) - ToNum(a_4460.Get(2))))));
L_4463 = Hypot(ToNum(dv_4462.Get(1)), ToNum(dv_4462.Get(2)));
u_4464 = Arr(((V)(0D)), ((V)((ToNum(dv_4462.Get(1)) / L_4463))), ((V)((ToNum(dv_4462.Get(2)) / L_4463))));
s_4409 = Add(s_4409, Call(box3_4188, V.Undef, C_4402, NewObj(8).Put("c", Arr(x_4458, a_4460.Get(1), a_4460.Get(2))).Put("ax", Arr(Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), u_4464, Arr(((V)(0D)), ((V)((-ToNum(GetIdx(u_4464, 2D))))), GetIdx(u_4464, 1D)))).Put("w", ((V)(1.4))).Put("h", ((V)(L_4463))).Put("d", ((V)(0.9))).Put("col", Call(shade_10, V.Undef, RU_4408, ((V)(0.9)))).Put("r", ((V)(0.1))).Put("dec", NewObj(1).Put("f", Call(rust_4410, V.Undef, ((V)(1.4)), ((V)(L_4463)))).V).V));
s_4409 = Add(s_4409, Call(box3_4188, V.Undef, C_4402, NewObj(7).Put("c", Arr(x_4458, ((V)((PY_4404 - 1.6))), ((V)(8.6)))).Put("w", ((V)(1.9))).Put("h", ((V)(1.6))).Put("d", ((V)(14D))).Put("col", RU_4408).Put("r", ((V)(0.2))).Put("dec", NewObj(2).Put("f", Call(rust_4410, V.Undef, ((V)(14D)), ((V)(1.6)))).Put("t", Call(rust_4410, V.Undef, ((V)(1.9)), ((V)(14D)))).V).V));
return default;
}, 1, "", true));
gr_4411 = Fn((V _arrowThis4483, int _argc4473, V w_4479, V h_4480, V n_4481, V sd_4482, V[] _rest4474) => {
V Q_4484 = default;
JsStrBuf o_4485 = null;
Q_4484 = Call(rng_13, V.Undef, sd_4482);
o_4485 = JsStrBuf.Local("");
{
double i_4486 = 0;
i_4486 = 0D;
while (true) {
if (!(Lt(((V)(i_4486)), n_4481))) break;
double y_4488 = 0;
double a_4489 = 0;
y_4488 = (ToNum(Call(Q_4484, V.Undef)) * ToNum(h_4480));
a_4489 = ((ToNum(Call(Q_4484, V.Undef)) - 0.5) * 0.6);
o_4485.S("<path d=\"M0 ").V(Call(f1_16, V.Undef, ((V)(y_4488)))).S("Q").V(Call(f1_16, V.Undef, ((V)((ToNum(w_4479) * 0.3))))).S(" ").V(Call(f1_16, V.Undef, ((V)((y_4488 + a_4489))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(w_4479) * 0.55))))).S(" ").V(Call(f1_16, V.Undef, ((V)((y_4488 - (a_4489 * 0.6)))))).S("T").V(Call(f1_16, V.Undef, w_4479)).S(" ").V(Call(f1_16, V.Undef, ((V)((y_4488 + (a_4489 * 0.3)))))).S("\" stroke=\"").S((LtN(Call(Q_4484, V.Undef), 0.5) ? "#a8783e" : "#c2914e")).S("\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.06 + (ToNum(Call(Q_4484, V.Undef)) * 0.12)))))).S("\" fill=\"none\" opacity=\"0.7\"/>");
i_4486++;
}
}
return ((V)(o_4485.Str));
return default;
}, 4, "", true);
knot_4412 = Fn((V _arrowThis4499, int _argc4490, V x_4496, V y_4497, V r_4498, V _a4495, V[] _rest4491) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(x_4496).S("\" cy=\"").V(y_4497).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(r_4498) * 1.7))))).S("\" ry=\"").V(r_4498).S("\" fill=\"#a8743a\" opacity=\"0.6\"/><ellipse cx=\"").V(x_4496).S("\" cy=\"").V(y_4497).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(r_4498) * 0.9))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(r_4498) * 0.55))))).S("\" fill=\"#6a4220\"/><ellipse cx=\"").N((ToNum(x_4496) - 0.2)).S("\" cy=\"").N((ToNum(y_4497) - 0.1)).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(r_4498) * 0.4))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(r_4498) * 0.25))))).S("\" fill=\"#3a2410\"/>").End()));
}, 3, "", true);
top_4413 = ((V)(JsStrBuf.Begin().V(Add(Add(Call(gr_4411, V.Undef, ((V)(94D)), ((V)(16.4)), ((V)(26D)), ((V)("pt"))), Call(knot_4412, V.Undef, ((V)(18D)), ((V)(6D)), ((V)(1.2)))), Call(knot_4412, V.Undef, ((V)(70D)), ((V)(11D)), ((V)(0.9))))).S("<circle cx=\"54\" cy=\"9\" r=\"3.6\" fill=\"none\" stroke=\"#6a4220\" stroke-width=\"0.7\" opacity=\"0.4\"/><circle cx=\"54\" cy=\"9\" r=\"3.2\" fill=\"#4a2a10\" opacity=\"0.12\"/>").S("<circle cx=\"31\" cy=\"12\" r=\"2.2\" fill=\"none\" stroke=\"#7a4a22\" stroke-width=\"0.25\" opacity=\"0.5\"/><path d=\"M8 14l6 -0.4M80 3l7 0.3\" stroke=\"#8a6438\" stroke-width=\"0.15\" opacity=\"0.6\"/>").End()));
front_4414 = ((V)(JsStrBuf.Begin().V(Call(gr_4411, V.Undef, ((V)(94D)), ((V)(2.6)), ((V)(4D)), ((V)("pf")))).S("<path d=\"M0 0.2H94\" stroke=\"#f2d4a0\" stroke-width=\"0.25\" opacity=\"0.8\"/>").V(Call(knot_4412, V.Undef, ((V)(40D)), ((V)(1.3)), ((V)(0.6)))).V(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis4506, int _argc4500, V _a4502, V _a4503, V _a4504, V _a4505, V[] _rest4501) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_4403, V.Undef)) * 92D))))).S(" ").V(Call(f1_16, V.Undef, ((V)((0.6 + (ToNum(Call(R_4403, V.Undef)) * 1.4)))))).S("l").V(Call(f1_16, V.Undef, ((V)((1D + (ToNum(Call(R_4403, V.Undef)) * 2D)))))).S(" 0.2\" stroke=\"#8a5a2a\" stroke-width=\"0.12\"/>").End()));
}, 0, "", true)), "join", ref _ic[730], ((V)("")))).End()));
s_4409 = Add(s_4409, Call(box3_4188, V.Undef, C_4402, NewObj(7).Put("c", Arr(((V)(0D)), ((V)(PY_4404)), ((V)((0.6 + 8.4))))).Put("w", ((V)(94D))).Put("h", ((V)(2.6))).Put("d", ((V)(16.8))).Put("col", PN_4407).Put("r", ((V)(0.3))).Put("dec", NewObj(2).Put("f", front_4414).Put("t", top_4413).V).V));
InvokeC(Arr(((V)((-44.2))), ((V)(44.2))), "forEach", ref _ic[731], Fn((V _arrowThis4514, int _argc4507, V x_4513, V _a4510, V _a4511, V _a4512, V[] _rest4508) => {
return (s_4409 = Add(s_4409, Call(box3_4188, V.Undef, C_4402, NewObj(6).Put("c", Arr(x_4513, ((V)(PY_4404)), ((V)((0.6 + 8.4))))).Put("w", ((V)(0.1))).Put("h", ((V)(2.6))).Put("d", ((V)(16.8))).Put("col", ((V)("#c8986a"))).Put("r", ((V)(0D))).V)));
}, 1, "", true));
hk_4415 = Arr(((V)(41D)), ((V)(PY_4404)), ((V)((PZ_4406 - 1.6))));
hq_4416 = InvokeC(C_4402, "P", ref _ic[732], hk_4415);
k_4417 = GetC(C_4402, "k", ref _ic[733]);
tw_4418 = ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(hq_4416, 0D)) - (4.6 * ToNum(k_4417))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(hq_4416, 1D), ((V)((1D * ToNum(k_4417))))))).S("L").V(Call(f1_16, V.Undef, Add(GetIdx(hq_4416, 0D), ((V)((4.6 * ToNum(k_4417))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(hq_4416, 1D), ((V)((1D * ToNum(k_4417))))))).S("L").V(Call(f1_16, V.Undef, Add(GetIdx(hq_4416, 0D), ((V)((4.2 * ToNum(k_4417))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(hq_4416, 1D), ((V)((13D * ToNum(k_4417))))))).S("Q").V(Call(f1_16, V.Undef, GetIdx(hq_4416, 0D))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(hq_4416, 1D), ((V)((13.8 * ToNum(k_4417))))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(hq_4416, 0D)) - (4.2 * ToNum(k_4417))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(hq_4416, 1D), ((V)((13D * ToNum(k_4417))))))).S("Z\" fill=\"url(#pnTw)\"/>").S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(hq_4416, 0D)) - (4.6 * ToNum(k_4417))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(hq_4416, 1D), ((V)((1D * ToNum(k_4417))))))).S("Q").V(Call(f1_16, V.Undef, GetIdx(hq_4416, 0D))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(hq_4416, 1D)) - (0.4 * ToNum(k_4417))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(hq_4416, 0D), ((V)((4.6 * ToNum(k_4417))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(hq_4416, 1D), ((V)((1D * ToNum(k_4417))))))).S("Q").V(Call(f1_16, V.Undef, GetIdx(hq_4416, 0D))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(hq_4416, 1D), ((V)((2.6 * ToNum(k_4417))))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(hq_4416, 0D)) - (4.6 * ToNum(k_4417))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(hq_4416, 1D), ((V)((1D * ToNum(k_4417))))))).S("Z\" fill=\"#b82a2a\"/>").S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(hq_4416, 0D)) - (4.2 * ToNum(k_4417))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(hq_4416, 1D), ((V)((11.6 * ToNum(k_4417))))))).S("H").V(Call(f1_16, V.Undef, Add(GetIdx(hq_4416, 0D), ((V)((4.2 * ToNum(k_4417))))))).S("\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(k_4417)))))).S("\" opacity=\"0.8\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis4522, int _argc4515, V i_4521, V _a4518, V _a4519, V _a4520, V[] _rest4516) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(((ToNum(GetIdx(hq_4416, 0D)) - (4D * ToNum(k_4417))) + ((ToNum(i_4521) * 1.33) * ToNum(k_4417))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(hq_4416, 1D), ((V)((13D * ToNum(k_4417))))))).S("v").V(Call(f1_16, V.Undef, ((V)((0.9 * ToNum(k_4417)))))).S("\" stroke=\"#e8d8c8\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.18 * ToNum(k_4417)))))).S("\"/>").End()));
}, 1, "", true)), "join", ref _ic[734], ((V)("")))).End()));
s_4409 = Add(s_4409, Add(Call(swayAt_4196, V.Undef, C_4402, hk_4415, ((V)(3D)), ((V)(4.6)), ((V)(0.3)), tw_4418), Call(line3_4195, V.Undef, C_4402, Arr(Arr(((V)(41D)), ((V)(PY_4404)), ((V)((PZ_4406 - 1.6)))), Arr(((V)(41D)), ((V)((PY_4404 - 0.8))), ((V)((PZ_4406 - 1.6)))), Arr(((V)(41.6)), ((V)((PY_4404 - 1.4))), ((V)((PZ_4406 - 1.2))))), ((V)(0.3)), ((V)("#c8a048")))));
sp_4419 = InvokeC(C_4402, "P", ref _ic[735], Arr(((V)((-10D))), ((V)(PY_4404)), ((V)(10D))));
s_4409 = ((V)(JsStrBuf.Begin().V(s_4409).S("<g>").V(Call(at_47, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").V(Call(f1_16, V.Undef, ((V)((4D * ToNum(k_4417)))))).S(";0 ").V(Call(f1_16, V.Undef, ((V)((1.4 * ToNum(k_4417)))))).S(";0 0").End())), ((V)(9D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(3D))))).S("<path d=\"M").V(Call(f1_16, V.Undef, GetIdx(sp_4419, 0D))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(sp_4419, 1D)) - (9D * ToNum(k_4417))))))).S("V").V(Call(f1_16, V.Undef, Add(GetIdx(sp_4419, 1D), ((V)((6D * ToNum(k_4417))))))).S("\" stroke=\"#ffffff\" stroke-width=\"0.12\" opacity=\"0.7\"/><g transform=\"translate(").V(Call(f1_16, V.Undef, GetIdx(sp_4419, 0D))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(sp_4419, 1D), ((V)((6.6 * ToNum(k_4417))))))).S(") scale(").V(Call(f1_16, V.Undef, k_4417)).S(")\"><path d=\"M-1.4 -0.6l-0.8 -0.6M-1.4 0l-1 0M-1.4 0.6l-0.8 0.6M1.4 -0.6l0.8 -0.6M1.4 0l1 0M1.4 0.6l0.8 0.6\" stroke=\"#2a2420\" stroke-width=\"0.18\"/><ellipse rx=\"1\" ry=\"0.8\" fill=\"#2a2420\"/><circle cy=\"-0.8\" r=\"0.5\" fill=\"#3a3430\"/></g></g>").End()));
Y_4420 = PT_4405;
sp1_4421 = Add(Add(Add(Add(Call(line3_4195, V.Undef, C_4402, Arr(Arr(((V)((-40D))), ((V)((Y_4420 + 1D))), ((V)(6D))), Arr(((V)((-41.6))), ((V)((Y_4420 + 16D))), ((V)(5.4)))), ((V)(0.7)), ((V)("#c8945a"))), Call(ell3_4198, V.Undef, C_4402, ((V)((-41.7))), ((V)((Y_4420 + 16.6))), ((V)(5.4)), ((V)(1.4)), ((V)("#c8945a")))), Call(line3_4195, V.Undef, C_4402, Arr(Arr(((V)((-38.4))), ((V)((Y_4420 + 1D))), ((V)(6.6))), Arr(((V)((-37.4))), ((V)((Y_4420 + 14.4))), ((V)(7D)))), ((V)(0.6)), ((V)("#a87444")))), Call(poly3_4194, V.Undef, C_4402, Arr(Arr(((V)((-38.6))), ((V)((Y_4420 + 13.4))), ((V)(7D))), Arr(((V)((-35.6))), ((V)((Y_4420 + 13.8))), ((V)(7D))), Arr(((V)((-36D))), ((V)((Y_4420 + 18D))), ((V)(7D))), Arr(((V)((-38.4))), ((V)((Y_4420 + 17.4))), ((V)(7D)))), ((V)("#3a3a3a")))), Call(line3_4195, V.Undef, C_4402, Arr(Arr(((V)((-39D))), ((V)((Y_4420 + 1D))), ((V)(7.4))), Arr(((V)((-39.6))), ((V)((Y_4420 + 13D))), ((V)(7.8)))), ((V)(0.5)), ((V)("#d8a86a"))));
s_4409 = Add(s_4409, Add(Call(jar_4199, V.Undef, C_4402, ((V)((-39D))), ((V)(Y_4420)), ((V)(7D)), ((V)(3.6)), ((V)(9.4)), sp1_4421), Call(cyl3_4189, V.Undef, C_4402, Arr(((V)((-39D))), ((V)((Y_4420 + 9.4))), ((V)(7D))), Arr(((V)((-39D))), ((V)((Y_4420 + 10.4))), ((V)(7D))), ((V)(3.7)), ((V)("#b8b4a8")), NewObj(1).Put("n", ((V)(18D))).V)));
s_4409 = Add(s_4409, Call(WD_4190, V.Undef, C_4402, ((V)((-41.6))), ((V)((Y_4420 + 6.6))), ((V)(10.75)), ((V)(string.Concat("<rect width=\"5\" height=\"3.4\" rx=\"0.3\" fill=\"#f4ecd4\" opacity=\"0.9\"/><text x=\"2.5\" y=\"2.2\" text-anchor=\"middle\" font-family=\"", "'Segoe Print','Comic Sans MS',cursive", "\" font-size=\"1.3\" fill=\"#5a3a22\">spoons</text>")))));
s_4409 = Add(s_4409, Add(Add(Add(Call(mugH_4200, V.Undef, C_4402, ((V)((-27.6))), ((V)(Y_4420)), ((V)(7.6)), ((V)(3.2)), ((V)(7D)), ((V)("#f6f2ea")), ((V)((-1D)))), Call(mugC_4201, V.Undef, C_4402, ((V)((-27.6))), ((V)(Y_4420)), ((V)(7.6)), ((V)(3.2)), ((V)(7D)), ((V)("#f6f2ea")), ((V)("#6a4020")))), Call(WD_4190, V.Undef, C_4402, ((V)((-30.2))), ((V)((Y_4420 + 5.4))), ((V)(10.85)), ((V)("<text x=\"2.6\" y=\"1.4\" text-anchor=\"middle\" font-family=\"Arial,Helvetica,sans-serif\" font-weight=\"700\" font-size=\"1.6\" fill=\"#c83a2a\">#1 COOK</text>")))), Call(poly3_4194, V.Undef, C_4402, Arr(Arr(((V)((-25.4))), ((V)((Y_4420 + 7D))), ((V)(10.1))), Arr(((V)((-24.6))), ((V)((Y_4420 + 6.2))), ((V)(10.2))), Arr(((V)((-24.8))), ((V)((Y_4420 + 7D))), ((V)(10D)))), ((V)("#c8b8a0")))));
s_4409 = Add(s_4409, Add(Call(mugC_4201, V.Undef, C_4402, ((V)((-20D))), ((V)(Y_4420)), ((V)(5D)), ((V)(2.9)), ((V)(6.2)), ((V)("#e0a030"))), Call(mugH_4200, V.Undef, C_4402, ((V)((-20D))), ((V)(Y_4420)), ((V)(5D)), ((V)(2.9)), ((V)(6.2)), ((V)("#e0a030")), ((V)(1D)))));
s_4409 = Add(s_4409, Add(Add(Call(cyl3_4189, V.Undef, C_4402, Arr(((V)((-11.4))), ((V)(Y_4420)), ((V)(6.4))), Arr(((V)((-11.4))), ((V)((Y_4420 + 7D))), ((V)(6.4))), ((V)(2.8)), ((V)("#c4c8cc")), NewObj(2).Put("n", ((V)(18D))).Put("mat", ((V)("gloss"))).V), Call(cyl3_4189, V.Undef, C_4402, Arr(((V)((-11.4))), ((V)((Y_4420 + 1.2))), ((V)(6.4))), Arr(((V)((-11.4))), ((V)((Y_4420 + 5.8))), ((V)(6.4))), ((V)(2.86)), ((V)("#c8402e")), NewObj(1).Put("n", ((V)(18D))).V)), Call(WD_4190, V.Undef, C_4402, ((V)((-13.6))), ((V)((Y_4420 + 4.6))), ((V)(9.3)), ((V)("<text x=\"2.2\" y=\"0.6\" text-anchor=\"middle\" font-family=\"Georgia,serif\" font-weight=\"700\" font-size=\"1.5\" fill=\"#f6e8c0\">BEANS</text><ellipse cx=\"3.6\" cy=\"-0.6\" rx=\"0.9\" ry=\"1.6\" fill=\"#000000\" opacity=\"0.18\"/>")))));
A_4422 = 0.2;
ax_4423 = Arr(Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(FdLibm.Cos(A_4422))), ((V)((-FdLibm.Sin(A_4422))))), Arr(((V)(0D)), ((V)(FdLibm.Sin(A_4422))), ((V)(FdLibm.Cos(A_4422)))));
s_4409 = Add(s_4409, Call(box3_4188, V.Undef, C_4402, NewObj(8).Put("c", Arr(((V)(1D)), ((V)(Y_4420)), ((V)(3.4)))).Put("ax", ax_4423).Put("w", ((V)(12D))).Put("h", ((V)(15.6))).Put("d", ((V)(1.8))).Put("col", ((V)("#7a2a2a"))).Put("r", ((V)(0.3))).Put("dec", NewObj(2).Put("f", ((V)("<rect x=\"1\" y=\"1\" width=\"10\" height=\"13.6\" rx=\"0.4\" fill=\"none\" stroke=\"#e8c87a\" stroke-width=\"0.25\"/><text x=\"6\" y=\"5\" text-anchor=\"middle\" font-family=\"Georgia,serif\" font-style=\"italic\" font-size=\"1.7\" fill=\"#f2dca0\">Grandma's</text><text x=\"6\" y=\"7.2\" text-anchor=\"middle\" font-family=\"Georgia,serif\" font-size=\"1.5\" fill=\"#f2dca0\">Recipes</text><ellipse cx=\"4\" cy=\"11.6\" rx=\"1.6\" ry=\"1\" fill=\"#3a1414\" opacity=\"0.4\"/><rect y=\"9.4\" width=\"1.4\" height=\"1\" fill=\"#f6e8c0\"/>"))).Put("t", ((V)("<rect width=\"12\" height=\"1.8\" fill=\"#f2ead4\"/>"))).V).V));
s_4409 = Add(s_4409, Add(Call(cyl3_4189, V.Undef, C_4402, Arr(((V)(10.4)), ((V)(Y_4420)), ((V)(8D))), Arr(((V)(10.4)), ((V)((Y_4420 + 7D))), ((V)(8D))), ((V)(2.6)), ((V)("#2f5ba8")), NewObj(3).Put("n", ((V)(18D))).Put("mat", ((V)("gloss"))).Put("capCol", ((V)("#f4f4f0"))).V), Call(WD_4190, V.Undef, C_4402, ((V)(8.3)), ((V)((Y_4420 + 4.8))), ((V)(10.65)), ((V)("<text x=\"2.1\" y=\"0.6\" text-anchor=\"middle\" font-family=\"Arial,Helvetica,sans-serif\" font-weight=\"700\" font-size=\"1.4\" fill=\"#ffffff\">SALT</text><path d=\"M0.6 1.6h3\" stroke=\"#f2d04a\" stroke-width=\"0.4\"/>")))));
PX_4424 = 24D;
PZp_4425 = 9D;
s_4409 = Add(s_4409, Add(Call(cyl3_4189, V.Undef, C_4402, Arr(((V)(PX_4424)), ((V)(Y_4420)), ((V)(PZp_4425))), Arr(((V)(PX_4424)), ((V)((Y_4420 + 4.8))), ((V)(PZp_4425))), ((V)(3.4)), ((V)("#c06a3c")), NewObj(2).Put("n", ((V)(18D))).Put("capCol", ((V)("#4a3020"))).V), Call(cyl3_4189, V.Undef, C_4402, Arr(((V)(PX_4424)), ((V)((Y_4420 + 4.2))), ((V)(PZp_4425))), Arr(((V)(PX_4424)), ((V)((Y_4420 + 5.4))), ((V)(PZp_4425))), ((V)(3.8)), ((V)("#c8744a")), NewObj(2).Put("n", ((V)(18D))).Put("capCol", ((V)("#3a2618"))).V)));
leaf_4426 = Fn((V _arrowThis4535, int _argc4523, V x_4529, V y_4530, V z_4531, V sc_4532, V[] _rest4524) => {
V q_4536 = default;
V rot_4533 = default;
V c_4534 = default;
rot_4533 = (_argc4523 > 4 ? _rest4524[0] : V.Undef);
c_4534 = (_argc4523 > 5 ? _rest4524[1] : V.Undef);
q_4536 = InvokeC(C_4402, "P", ref _ic[736], Arr(x_4529, y_4530, z_4531));
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(f1_16, V.Undef, GetIdx(q_4536, 0D))).S(" ").V(Call(f1_16, V.Undef, GetIdx(q_4536, 1D))).S(") rotate(").V(rot_4533).S(") scale(").V(Call(f1_16, V.Undef, ((V)((ToNum(GetC(C_4402, "k", ref _ic[737])) * ToNum(sc_4532)))))).S(")\"><path d=\"M0 0C-1.6 -0.6 -1.8 -2.6 0 -3.4C1.8 -2.6 1.6 -0.6 0 0Z\" fill=\"").V(c_4534).S("\"/><path d=\"M0 -0.2V-3\" stroke=\"#d8e8a0\" stroke-width=\"0.12\" opacity=\"0.7\"/><path d=\"M-0.6 -2.2Q0 -2 0.4 -1.2\" stroke=\"#e8f0b0\" stroke-width=\"0.2\" opacity=\"0.5\"/></g>").End()));
return default;
}, 6, "", true);
pl_4427 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)((-1.6))), ((V)(8D)), ((V)(0.4)), ((V)((-30D)))), Arr(((V)(1.8)), ((V)(8.6)), ((V)(0.2)), ((V)(25D))), Arr(((V)(0D)), ((V)(10D)), ((V)((-0.6))), ((V)(0D))), Arr(((V)((-2.8))), ((V)(6.4)), ((V)(1D)), ((V)((-60D)))), Arr(((V)(2.8)), ((V)(6.8)), ((V)(0.8)), ((V)(55D))), Arr(((V)((-0.6))), ((V)(7D)), ((V)(1.6)), ((V)((-10D)))), Arr(((V)(1D)), ((V)(9.2)), ((V)(1D)), ((V)(15D)))), "forEach", ref _ic[738], Fn((V _arrowThis4553, int _argc4537, V _a4539, V i_4543, V _a4541, V _a4542, V[] _rest4538) => {
V dx_4546 = default;
V dy_4548 = default;
V dz_4550 = default;
V r_4552 = default;
{ V _t4544 = ListOf(_a4539);
{ V _t4545 = GetIdx(_t4544, 0D);
dx_4546 = _t4545; }
{ V _t4547 = GetIdx(_t4544, 1D);
dy_4548 = _t4547; }
{ V _t4549 = GetIdx(_t4544, 2D);
dz_4550 = _t4549; }
{ V _t4551 = GetIdx(_t4544, 3D);
r_4552 = _t4551; }
}
return ((V)(pl_4427.V(Call(leaf_4426, V.Undef, Add(((V)(PX_4424)), dx_4546), Add(((V)(Y_4420)), dy_4548), Add(((V)(PZp_4425)), dz_4550), ((V)(1.1)), r_4552, ((V)((NumTruthy((ToNum(i_4543) % 3D)) ? "#5aa04a" : "#7ab85a"))))).Str));
}, 2, "", true));
s_4409 = ((V)(JsStrBuf.Begin().V(s_4409).S(pl_4427.Str).End()));
InvokeC(Arr(Arr(((V)((PX_4424 + 1.6))), ((V)(6D)), ((V)(0.4)), ((V)(0D))), Arr(((V)((PX_4424 + 3.4))), ((V)(4D)), ((V)(1.2)), ((V)(1.6)))), "forEach", ref _ic[741], Fn((V _arrowThis4569, int _argc4554, V _a4556, V _a4557, V _a4558, V _a4559, V[] _rest4555) => {
V root_4570 = default;
Tup tip_4571 = default;
V P_4572 = default;
V v_4573 = default;
V vx_4562 = default;
V n_4564 = default;
V dz_4566 = default;
V ph_4568 = default;
{ V _t4560 = ListOf(_a4556);
{ V _t4561 = GetIdx(_t4560, 0D);
vx_4562 = _t4561; }
{ V _t4563 = GetIdx(_t4560, 1D);
n_4564 = _t4563; }
{ V _t4565 = GetIdx(_t4560, 2D);
dz_4566 = _t4565; }
{ V _t4567 = GetIdx(_t4560, 3D);
ph_4568 = _t4567; }
}
root_4570 = Arr(vx_4562, ((V)((Y_4420 + 4D))), ((V)((PZp_4425 + 3D))));
tip_4571 = new Tup(Add(vx_4562, ((V)(1.4))), Add(((V)((PY_4404 - 14D))), n_4564), Add(((V)((PZ_4406 + 0.6))), dz_4566));
P_4572 = Call(rep_18, V.Undef, ((V)(7D)), FnTup((V _arrowThis4581, int _argc4574, V i_4580, V _a4577, V _a4578, V _a4579, V[] _rest4575) => {
double t_4582 = 0;
t_4582 = (ToNum(i_4580) / 6D);
return new Tup(Add(Add(GetIdx(root_4570, 0D), ((V)(((ToNum(tip_4571.Get(0)) - ToNum(GetIdx(root_4570, 0D))) * t_4582)))), ((V)((FdLibm.Sin((t_4582 * 4D)) * 0.6)))), Add(Add(GetIdx(root_4570, 1D), ((V)(((((ToNum(tip_4571.Get(1)) - ToNum(GetIdx(root_4570, 1D))) * t_4582) * t_4582) * 0.9)))), ((V)(((t_4582 > 0.3) ? 0D : (1.6 * t_4582))))), Add(GetIdx(root_4570, 2D), ((V)(((ToNum(tip_4571.Get(2)) - ToNum(GetIdx(root_4570, 2D))) * Min(1D, (t_4582 * 2.4)))))));
return default;
}, 1, "", true));
v_4573 = Call(line3_4195, V.Undef, C_4402, P_4572, ((V)(0.32)), ((V)("#4a7a32")));
InvokeC(InvokeC(P_4572, "slice", ref _ic[739], ((V)(1D))), "forEach", ref _ic[740], Fn((V _arrowThis4591, int _argc4583, V p_4589, V i_4590, V _a4587, V _a4588, V[] _rest4584) => {
return (v_4573 = Add(v_4573, Call(leaf_4426, V.Undef, Add(GetIdx(p_4589, 0D), ((V)((NumTruthy((ToNum(i_4590) % 2D)) ? 0.6 : (-0.6))))), GetIdx(p_4589, 1D), GetIdx(p_4589, 2D), ((V)(0.85)), ((V)((NumTruthy((ToNum(i_4590) % 2D)) ? 50D : ((-40D) + ((180D * (((ToNum(i_4590) % 3D) == 2D) ? 1D : 0D)) * 0D))))), ((V)((NumTruthy((ToNum(i_4590) % 2D)) ? "#62a84e" : "#4e9440"))))));
}, 2, "", true));
s_4409 = Add(s_4409, Call(swayAt_4196, V.Undef, C_4402, root_4570, ((V)(2.4)), Add(((V)(5.4)), ph_4568), ph_4568, v_4573));
return default;
}, 1, "", true));
s_4409 = Add(s_4409, Add(Add(Call(cyl3_4189, V.Undef, C_4402, Arr(((V)(36D)), ((V)(Y_4420)), ((V)(8D))), Arr(((V)(36D)), ((V)((Y_4420 + 2.6))), ((V)(8D))), ((V)(4.2)), ((V)("#e8e2d0")), NewObj(3).Put("n", ((V)(20D))).Put("mat", ((V)("gloss"))).Put("capCol", ((V)("#e0d8c4"))).V), Call(cyl3_4189, V.Undef, C_4402, Arr(((V)(36D)), ((V)((Y_4420 + 2.6))), ((V)(8D))), Arr(((V)(36D)), ((V)((Y_4420 + 4.6))), ((V)(8D))), ((V)(3.8)), ((V)("#9ab8a8")), NewObj(3).Put("n", ((V)(20D))).Put("mat", ((V)("gloss"))).Put("capCol", ((V)("#8aa898"))).V)), Call(ell3_4198, V.Undef, C_4402, ((V)(36D)), ((V)((Y_4420 + 4.6))), ((V)(8D)), ((V)(1.4)), ((V)("#7a9888")))));
return NewObj(3).Put("defs", ((V)(JsStrBuf.Begin().V(DEF19_4192).S("<defs><pattern id=\"pnTw\" width=\"2.4\" height=\"2.4\" patternUnits=\"userSpaceOnUse\"><rect width=\"2.4\" height=\"2.4\" fill=\"#f4ece0\"/><rect width=\"1.2\" height=\"2.4\" fill=\"#c83030\" opacity=\"0.6\"/><rect width=\"2.4\" height=\"1.2\" fill=\"#c83030\" opacity=\"0.6\"/></pattern></defs>").End()))).Put("front", s_4409).Put("bb", InvokeC(C_4402, "bb", ref _ic[742], ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_4386;
return default;
}, 1, "", true));
Set(N_70, "lam27", Fn((V _arrowThis4599, int _argc4592, V S_4598, V _a4595, V _a4596, V _a4597, V[] _rest4593) => {
V D_4600 = default;
D_4600 = NewObj(5).Put("w", ((V)(98D))).Put("d", ((V)(26D))).Put("mount", ((V)("wall"))).Put("elev", ((V)(46D))).Put("build", Fn((V _arrowThis4607, int _argc4601, V _a4603, V _a4604, V _a4605, V _a4606, V[] _rest4602) => {
return Arr();
}, 0, "build", true)).V;
Set(D_4600, "fx", Fn((V _arrowThis4615, int _argc4608, V ctx_4614, V _a4611, V _a4612, V _a4613, V[] _rest4609) => {
V C_4616 = default;
V R_4617 = default;
V WH_4618 = default;
V EB_4619 = default;
double Y0_4620 = 0;
double HH_4621 = 0;
double DZ_4622 = 0;
V k_4623 = default;
V s_4624 = default;
V spk_4625 = default;
V fp_4626 = default;
double L0_4627 = 0;
double L1_4628 = 0;
double LW_4629 = 0;
double LC_4630 = 0;
V topDust_4631 = default;
V door_4632 = default;
V pc_4633 = default;
double R0x_4634 = 0;
double R1x_4635 = 0;
double RW_4636 = 0;
double RC_4637 = 0;
V IN_4638 = default;
V CARC_4639 = default;
double iz0_4640 = 0;
double iz1_4641 = 0;
double ix0_4642 = 0;
double ix1_4643 = 0;
double iy0_4644 = 0;
double iy1_4645 = 0;
double mid_4646 = 0;
V can_4647 = default;
double th_4648 = 0;
double hx_4649 = 0;
double hz_4650 = 0;
double dw_4651 = 0;
V ux_4652 = default;
V nz_4653 = default;
double cx_4654 = 0;
double cz_4655 = 0;
V AX_4656 = default;
V dFace_4657 = default;
V dBack_4658 = default;
double TY_4659 = 0;
C_4616 = Call(camW_4185, V.Undef, ctx_4614);
R_4617 = Call(rng_13, V.Undef, ((V)("lam27")));
WH_4618 = ((V)("#f2f1ea"));
EB_4619 = ((V)("#e8e2c8"));
Y0_4620 = 4D;
HH_4621 = 32D;
DZ_4622 = 14D;
k_4623 = GetC(C_4616, "k", ref _ic[743]);
Call(ext_4191, V.Undef, C_4616, Arr(Arr(((V)((-50D))), ((V)(((Y0_4620 + HH_4621) + 12D))), ((V)(0D))), Arr(((V)(50D)), ((V)((Y0_4620 - 14D))), ((V)(0D)))));
s_4624 = Call(WD_4190, V.Undef, C_4616, ((V)((-48D))), ((V)(((Y0_4620 + HH_4621) + 1D))), ((V)(0.05)), ((V)(JsStrBuf.Begin().S("<rect width=\"96\" height=\"").N((HH_4621 + 3D)).S("\" rx=\"2\" fill=\"#000000\" opacity=\"0.3\" filter=\"url(#m10b3)\"/>").End())));
s_4624 = Add(s_4624, Call(WD_4190, V.Undef, C_4616, ((V)((-44D))), ((V)((Y0_4620 - 0.6))), ((V)(0.06)), ((V)(JsStrBuf.Begin().S("<rect width=\"54\" height=\"14\" fill=\"url(#lmGl)\" opacity=\"0.9\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.9;0.9;0.3;0.9;0.5;0.9;0.9")), ((V)(13D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.7;0.71;0.73;0.74;0.76;1\"")))).S("</rect>").End()))));
spk_4625 = Fn((V _arrowThis4669, int _argc4660, V w_4666, V h_4667, V n_4668, V _a4665, V[] _rest4661) => {
return InvokeC(Call(rep_18, V.Undef, n_4668, Fn((V _arrowThis4676, int _argc4670, V _a4672, V _a4673, V _a4674, V _a4675, V[] _rest4671) => {
return ((V)(JsStrBuf.Begin().S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_4617, V.Undef)) * ToNum(w_4666)))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_4617, V.Undef)) * ToNum(h_4667)))))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.07 + (ToNum(Call(R_4617, V.Undef)) * 0.08)))))).S("\" fill=\"#b8b4a4\" opacity=\"0.5\"/>").End()));
}, 0, "", true)), "join", ref _ic[744], ((V)("")));
}, 3, "", true);
fp_4626 = Fn((V _arrowThis4685, int _argc4677, V x_4683, V y_4684, V _a4681, V _a4682, V[] _rest4678) => {
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(x_4683).S("\" cy=\"").V(y_4684).S("\" rx=\"0.7\" ry=\"0.95\" fill=\"#c8b890\" opacity=\"0.14\"/><ellipse cx=\"").V(Add(x_4683, ((V)(1.1)))).S("\" cy=\"").N((ToNum(y_4684) - 0.4)).S("\" rx=\"0.6\" ry=\"0.85\" fill=\"#c8b890\" opacity=\"0.12\"/>").End()));
}, 2, "", true);
L0_4627 = (-46D);
L1_4628 = 14D;
LW_4629 = (L1_4628 - L0_4627);
LC_4630 = ((L0_4627 + L1_4628) / 2D);
topDust_4631 = Fn((V _arrowThis4693, int _argc4686, V w_4692, V _a4689, V _a4690, V _a4691, V[] _rest4687) => {
return ((V)(JsStrBuf.Begin().S("<rect width=\"").V(w_4692).S("\" height=\"").N(DZ_4622).S("\" fill=\"#d8d2bc\" opacity=\"0.35\"/>").V(Call(spk_4625, V.Undef, w_4692, ((V)(DZ_4622)), ((V)(40D)))).S("<rect x=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_4692) * 0.3))))).S("\" y=\"2\" width=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_4692) * 0.3))))).S("\" height=\"").N((DZ_4622 - 4D)).S("\" fill=\"#ffffff\" opacity=\"0.18\"/>").End()));
}, 1, "", true);
s_4624 = Add(s_4624, Call(box3_4188, V.Undef, C_4616, NewObj(7).Put("c", Arr(((V)(LC_4630)), ((V)(Y0_4620)), ((V)((DZ_4622 / 2D))))).Put("w", ((V)(LW_4629))).Put("h", ((V)(HH_4621))).Put("d", ((V)(DZ_4622))).Put("col", WH_4618).Put("r", ((V)(0.2))).Put("dec", NewObj(3).Put("f", ((V)(JsStrBuf.Begin().S("<rect width=\"").N(LW_4629).S("\" height=\"").N(HH_4621).S("\" fill=\"none\" stroke=\"").V(EB_4619).S("\" stroke-width=\"0.8\"/>").End()))).Put("t", Call(topDust_4631, V.Undef, ((V)(LW_4629)))).Put("r", ((V)(JsStrBuf.Begin().S("<rect width=\"").N(DZ_4622).S("\" height=\"").N(HH_4621).S("\" fill=\"").V(EB_4619).S("\" opacity=\"0.4\"/>").V(Call(spk_4625, V.Undef, ((V)(DZ_4622)), ((V)(HH_4621)), ((V)(20D)))).End()))).V).V));
door_4632 = Fn((V _arrowThis4705, int _argc4694, V x0_4700, V w_4701, V sag_4702, V pull_4703, V[] _rest4695) => {
V cx_4706 = default;
V ax_4707 = default;
V ex_4704 = default;
ex_4704 = (_argc4694 > 4 ? _rest4695[0] : V.Undef);
cx_4706 = Add(x0_4700, ((V)((ToNum(w_4701) / 2D))));
ax_4707 = Arr(Arr(((V)(FdLibm.Cos(ToNum(sag_4702)))), ((V)(FdLibm.Sin(ToNum(sag_4702)))), ((V)(0D))), Arr(((V)((-FdLibm.Sin(ToNum(sag_4702))))), ((V)(FdLibm.Cos(ToNum(sag_4702)))), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return Add(Add(Call(box3_4188, V.Undef, C_4616, NewObj(9).Put("c", Arr(cx_4706, ((V)((Y0_4620 + 0.4))), ((V)((DZ_4622 + 0.45))))).Put("ax", ax_4707).Put("w", ((V)((ToNum(w_4701) - 0.6)))).Put("h", ((V)((HH_4621 - 0.8)))).Put("d", ((V)(0.9))).Put("col", WH_4618).Put("r", ((V)(0.1))).Put("edge", ((V)(0.5))).Put("dec", NewObj(1).Put("f", ((V)(JsStrBuf.Begin().S("<rect width=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_4701) - 0.6))))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((HH_4621 - 0.8))))).S("\" fill=\"url(#lmS)\"/>").V(Call(spk_4625, V.Undef, w_4701, ((V)(HH_4621)), ((V)(30D)))).S("<rect width=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(w_4701) - 0.6))))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((HH_4621 - 0.8))))).S("\" fill=\"none\" stroke=\"").V(EB_4619).S("\" stroke-width=\"0.35\"/>").V((ex_4704 is var _t4708 && Truthy(_t4708) ? _t4708 : ((V)("")))).End()))).V).V), Call(box3_4188, V.Undef, C_4616, NewObj(7).Put("c", Arr(Add(cx_4706, pull_4703), ((V)((Y0_4620 + 3D))), ((V)((DZ_4622 + 1.6))))).Put("ax", ax_4707).Put("w", ((V)(0.7))).Put("h", ((V)(8D))).Put("d", ((V)(0.6))).Put("col", ((V)("#c8ccd0"))).Put("r", ((V)(0.2))).V)), InvokeC(InvokeC(Arr(((V)((Y0_4620 + 3.6))), ((V)((Y0_4620 + 10.4)))), "map", ref _ic[745], Fn((V _arrowThis4716, int _argc4709, V y_4715, V _a4712, V _a4713, V _a4714, V[] _rest4710) => {
return Call(cyl3_4189, V.Undef, C_4616, Arr(Add(cx_4706, pull_4703), y_4715, ((V)((DZ_4622 + 0.9)))), Arr(Add(cx_4706, pull_4703), y_4715, ((V)((DZ_4622 + 1.4)))), ((V)(0.35)), ((V)("#a8acb0")), NewObj(1).Put("n", ((V)(8D))).V);
}, 1, "", true)), "join", ref _ic[746], ((V)(""))));
return default;
}, 5, "", true);
s_4624 = Add(s_4624, Add(Call(door_4632, V.Undef, ((V)(L0_4627)), ((V)((LW_4629 / 2D))), ((V)(0.012)), ((V)(((LW_4629 / 4D) - 2.2))), ((V)(JsStrBuf.Begin().V(Call(fp_4626, V.Undef, ((V)(25D)), ((V)(22D)))).S("<ellipse cx=\"8\" cy=\"9\" rx=\"3\" ry=\"1.6\" fill=\"#d0b070\" opacity=\"0.12\"/>").End()))), Call(door_4632, V.Undef, ((V)(LC_4630)), ((V)((LW_4629 / 2D))), ((V)(0D)), ((V)((-((LW_4629 / 4D) - 2.2)))), ((V)(JsStrBuf.Begin().V(Call(fp_4626, V.Undef, ((V)(4D)), ((V)(24D)))).S("<g transform=\"translate(16 9) rotate(-8)\"><path d=\"M-3 1.6Q-3.4 -1 -1 -1.6Q0 -3.4 1.6 -2.4Q2.4 -1 3.2 -0.8Q3.8 0.6 2.6 1.6Z\" fill=\"#7ac860\"/><circle cx=\"1.6\" cy=\"-2\" r=\"0.25\" fill=\"#2a2a2a\"/><path d=\"M-2.4 1.6v1M1.6 1.6v1\" stroke=\"#5aa840\" stroke-width=\"0.6\"/><path d=\"M-1 -1.2l0.6 -0.8l0.6 0.8\" fill=\"#f2d04a\"/></g>").End())))));
pc_4633 = InvokeC(C_4616, "P", ref _ic[747], Arr(((V)((L0_4627 + 0.4))), ((V)((Y0_4620 + 0.4))), ((V)((DZ_4622 + 0.95)))));
s_4624 = ((V)(JsStrBuf.Begin().V(s_4624).S("<g>").V(Call(at_47, V.Undef, ((V)("rotate")), ((V)(JsStrBuf.Begin().S("0 ").V(Call(f1_16, V.Undef, GetIdx(pc_4633, 0D))).S(" ").V(Call(f1_16, V.Undef, GetIdx(pc_4633, 1D))).S(";-3 ").V(Call(f1_16, V.Undef, GetIdx(pc_4633, 0D))).S(" ").V(Call(f1_16, V.Undef, GetIdx(pc_4633, 1D))).S(";0 ").V(Call(f1_16, V.Undef, GetIdx(pc_4633, 0D))).S(" ").V(Call(f1_16, V.Undef, GetIdx(pc_4633, 1D))).End())), ((V)(7D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))).S("<path d=\"M").V(Call(f1_16, V.Undef, Add(GetIdx(pc_4633, 0D), ((V)((0.2 * ToNum(k_4623))))))).S(" ").V(Call(f1_16, V.Undef, GetIdx(pc_4633, 1D))).S("Q").V(Call(f1_16, V.Undef, Add(GetIdx(pc_4633, 0D), ((V)((3D * ToNum(k_4623))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(pc_4633, 1D), ((V)((1.6 * ToNum(k_4623))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(pc_4633, 0D), ((V)((6D * ToNum(k_4623))))))).S(" ").V(Call(f1_16, V.Undef, Add(GetIdx(pc_4633, 1D), ((V)((0.8 * ToNum(k_4623))))))).S("q0.6 -0.8 -0.2 -1\" stroke=\"").V(EB_4619).S("\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_4623)))))).S("\" fill=\"none\" stroke-linecap=\"round\"/></g>").S("<path d=\"M").V(Call(f1_16, V.Undef, Add(GetIdx(pc_4633, 0D), ((V)((0.3 * ToNum(k_4623))))))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(GetIdx(pc_4633, 1D)) - (0.2 * ToNum(k_4623))))))).S("h").V(Call(f1_16, V.Undef, ((V)((5.6 * ToNum(k_4623)))))).S("\" stroke=\"#b8a888\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_4623)))))).S("\" opacity=\"0.8\"/>").End()));
R0x_4634 = 16D;
R1x_4635 = 46D;
RW_4636 = (R1x_4635 - R0x_4634);
RC_4637 = ((R0x_4634 + R1x_4635) / 2D);
IN_4638 = ((V)("#e6e4da"));
CARC_4639 = Call(box3_4188, V.Undef, C_4616, NewObj(8).Put("c", Arr(((V)(RC_4637)), ((V)(Y0_4620)), ((V)((DZ_4622 / 2D))))).Put("w", ((V)(RW_4636))).Put("h", ((V)(HH_4621))).Put("d", ((V)(DZ_4622))).Put("col", WH_4618).Put("r", ((V)(0.2))).Put("hole", NewObj(1).Put("f", Arr(((V)(1.4)), ((V)(1.4)), ((V)(1.4)), ((V)(1.4)))).V).Put("dec", NewObj(2).Put("t", Call(topDust_4631, V.Undef, ((V)(RW_4636)))).Put("r", ((V)(JsStrBuf.Begin().S("<rect width=\"").N(DZ_4622).S("\" height=\"").N(HH_4621).S("\" fill=\"").V(EB_4619).S("\" opacity=\"0.4\"/>").End()))).V).V);
iz0_4640 = 0.8;
iz1_4641 = DZ_4622;
ix0_4642 = (R0x_4634 + 1.4);
ix1_4643 = (R1x_4635 - 1.4);
iy0_4644 = (Y0_4620 + 1.4);
iy1_4645 = ((Y0_4620 + HH_4621) - 1.4);
mid_4646 = (Y0_4620 + (HH_4621 / 2D));
s_4624 = Add(s_4624, Add(Call(poly3_4194, V.Undef, C_4616, Arr(Arr(((V)(ix0_4642)), ((V)(iy0_4644)), ((V)(iz0_4640))), Arr(((V)(ix1_4643)), ((V)(iy0_4644)), ((V)(iz0_4640))), Arr(((V)(ix1_4643)), ((V)(iy1_4645)), ((V)(iz0_4640))), Arr(((V)(ix0_4642)), ((V)(iy1_4645)), ((V)(iz0_4640)))), Call(shade_10, V.Undef, IN_4638, ((V)(0.86)))), Invoke(GetC(RD_8, "H12", ref _ic[748]), "innerW", C_4616, ((V)(ix0_4642)), ((V)(ix1_4643)), ((V)(iy0_4644)), ((V)(iy1_4645)), ((V)(iz0_4640)), ((V)(iz1_4641)), IN_4638, ((V)(0.9)))));
s_4624 = Add(s_4624, Call(box3_4188, V.Undef, C_4616, NewObj(6).Put("c", Arr(((V)(RC_4637)), ((V)((mid_4646 - 0.6))), ((V)(((iz0_4640 + iz1_4641) / 2D))))).Put("w", ((V)((ix1_4643 - ix0_4642)))).Put("h", ((V)(1.2))).Put("d", ((V)(((iz1_4641 - iz0_4640) - 0.6)))).Put("col", WH_4618).Put("r", ((V)(0D))).V));
can_4647 = Fn((V _arrowThis4730, int _argc4717, V x_4723, V y_4724, V z_4725, V r_4726, V[] _rest4718) => {
V h_4727 = default;
V c_4728 = default;
V lbl_4729 = default;
h_4727 = (_argc4717 > 4 ? _rest4718[0] : V.Undef);
c_4728 = (_argc4717 > 5 ? _rest4718[1] : V.Undef);
lbl_4729 = (_argc4717 > 6 ? _rest4718[2] : V.Undef);
return Add(Add(Call(cyl3_4189, V.Undef, C_4616, Arr(x_4723, y_4724, z_4725), Arr(x_4723, Add(y_4724, h_4727), z_4725), r_4726, ((V)("#c4c8cc")), NewObj(2).Put("n", ((V)(16D))).Put("mat", ((V)("gloss"))).V), Call(cyl3_4189, V.Undef, C_4616, Arr(x_4723, Add(y_4724, ((V)((ToNum(h_4727) * 0.2)))), z_4725), Arr(x_4723, Add(y_4724, ((V)((ToNum(h_4727) * 0.82)))), z_4725), Add(r_4726, ((V)(0.05))), c_4728, NewObj(1).Put("n", ((V)(16D))).V)), (Truthy(lbl_4729) ? Call(WD_4190, V.Undef, C_4616, ((V)((ToNum(x_4723) - ToNum(r_4726)))), Add(y_4724, ((V)((ToNum(h_4727) * 0.62)))), Add(Add(z_4725, r_4726), ((V)(0.05))), ((V)(JsStrBuf.Begin().S("<text x=\"").V(r_4726).S("\" text-anchor=\"middle\" font-family=\"Arial,Helvetica,sans-serif\" font-weight=\"700\" font-size=\"1\" fill=\"#ffffff\">").V(lbl_4729).S("</text>").End()))) : ((V)(""))));
}, 7, "", true);
s_4624 = Add(s_4624, Add(Add(Add(Call(can_4647, V.Undef, ((V)(20.6)), ((V)(iy0_4644)), ((V)(5D)), ((V)(2.2)), ((V)(5.4)), ((V)("#2f7a3a")), ((V)("PEAS"))), Call(can_4647, V.Undef, ((V)(25.8)), ((V)(iy0_4644)), ((V)(6.4)), ((V)(2.2)), ((V)(5.4)), ((V)("#c8402e")), ((V)("SOUP")))), Call(cyl3_4189, V.Undef, C_4616, Arr(((V)(31.6)), ((V)(iy0_4644)), ((V)(6D))), Arr(((V)(31.6)), ((V)((iy0_4644 + 5.6))), ((V)(6D))), ((V)(2.6)), ((V)("#e8b86a")), NewObj(2).Put("n", ((V)(16D))).Put("capCol", ((V)("#c83a2a"))).V)), Call(cyl3_4189, V.Undef, C_4616, Arr(((V)(31.6)), ((V)((iy0_4644 + 5.6))), ((V)(6D))), Arr(((V)(31.6)), ((V)((iy0_4644 + 6.8))), ((V)(6D))), ((V)(2.7)), ((V)("#c83a2a")), NewObj(1).Put("n", ((V)(16D))).V)));
s_4624 = Add(s_4624, Call(box3_4188, V.Undef, C_4616, NewObj(7).Put("c", Arr(((V)(24D)), ((V)(mid_4646)), ((V)(6D)))).Put("w", ((V)(7D))).Put("h", ((V)(12D))).Put("d", ((V)(3D))).Put("col", ((V)("#f2c040"))).Put("r", ((V)(0.2))).Put("dec", NewObj(1).Put("f", ((V)("<rect width=\"7\" height=\"12\" fill=\"#f2c040\"/><circle cx=\"3.5\" cy=\"7\" r=\"2.4\" fill=\"#ffffff\"/><circle cx=\"3.5\" cy=\"7\" r=\"1.8\" fill=\"#d8903a\"/><text x=\"3.5\" y=\"3\" text-anchor=\"middle\" font-family=\"Arial,Helvetica,sans-serif\" font-weight=\"700\" font-size=\"1.4\" fill=\"#c83a2a\">O's</text>"))).V).V));
InvokeC(Arr(Arr(((V)(30D)), ((V)("#c83a2a"))), Arr(((V)(33D)), ((V)("#6a8a3a"))), Arr(((V)(36D)), ((V)("#e0a030")))), "forEach", ref _ic[749], Fn((V _arrowThis4742, int _argc4731, V _a4733, V _a4734, V _a4735, V _a4736, V[] _rest4732) => {
V x_4739 = default;
V c_4741 = default;
{ V _t4737 = ListOf(_a4733);
{ V _t4738 = GetIdx(_t4737, 0D);
x_4739 = _t4738; }
{ V _t4740 = GetIdx(_t4737, 1D);
c_4741 = _t4740; }
}
return (s_4624 = Add(s_4624, Add(Call(cyl3_4189, V.Undef, C_4616, Arr(x_4739, ((V)(mid_4646)), ((V)(8.4))), Arr(x_4739, ((V)((mid_4646 + 4D))), ((V)(8.4))), ((V)(1.2)), ((V)("#f2f0e8")), NewObj(1).Put("n", ((V)(12D))).V), Call(cyl3_4189, V.Undef, C_4616, Arr(x_4739, ((V)((mid_4646 + 4D))), ((V)(8.4))), Arr(x_4739, ((V)((mid_4646 + 5D))), ((V)(8.4))), ((V)(1.25)), c_4741, NewObj(1).Put("n", ((V)(12D))).V))));
}, 1, "", true));
s_4624 = Add(s_4624, CARC_4639);
s_4624 = Add(s_4624, Add(Call(box3_4188, V.Undef, C_4616, NewObj(6).Put("c", Arr(((V)((-16D))), ((V)((Y0_4620 - 1.2))), ((V)(11D)))).Put("w", ((V)(50D))).Put("h", ((V)(1.2))).Put("d", ((V)(2D))).Put("col", ((V)("#e8e8e2"))).Put("r", ((V)(0.3))).V), Call(poly3_4194, V.Undef, C_4616, Arr(Arr(((V)((-40.6))), ((V)((Y0_4620 - 1.25))), ((V)(10.4))), Arr(((V)(8.6)), ((V)((Y0_4620 - 1.25))), ((V)(10.4))), Arr(((V)(8.6)), ((V)((Y0_4620 - 1.25))), ((V)(11.6))), Arr(((V)((-40.6))), ((V)((Y0_4620 - 1.25))), ((V)(11.6)))), ((V)("#fffbe6")), ((V)("opacity=\"0.9\"")))));
InvokeC(Arr(Arr(((V)((-38D))), ((V)("#e86a5a")), ((V)(0D))), Arr(((V)((-30D))), ((V)("#5a9ad8")), ((V)(1.1))), Arr(((V)((-22D))), ((V)("#f2f2ea")), ((V)(2D)))), "forEach", ref _ic[750], Fn((V _arrowThis4756, int _argc4743, V _a4745, V _a4746, V _a4747, V _a4748, V[] _rest4744) => {
V hk_4757 = default;
V m_4758 = default;
V x_4751 = default;
V c_4753 = default;
V ph_4755 = default;
{ V _t4749 = ListOf(_a4745);
{ V _t4750 = GetIdx(_t4749, 0D);
x_4751 = _t4750; }
{ V _t4752 = GetIdx(_t4749, 1D);
c_4753 = _t4752; }
{ V _t4754 = GetIdx(_t4749, 2D);
ph_4755 = _t4754; }
}
hk_4757 = Arr(x_4751, ((V)(Y0_4620)), ((V)((DZ_4622 - 2.6))));
m_4758 = Add(Call(mugC_4201, V.Undef, C_4616, x_4751, ((V)((Y0_4620 - 7.8))), ((V)((DZ_4622 - 2.6))), ((V)(2.4)), ((V)(5.4)), c_4753), Call(mugH_4200, V.Undef, C_4616, x_4751, ((V)((Y0_4620 - 7.8))), ((V)((DZ_4622 - 2.6))), ((V)(2.4)), ((V)(5.4)), c_4753, ((V)(1D))));
s_4624 = Add(s_4624, Add(Call(line3_4195, V.Undef, C_4616, Arr(Arr(x_4751, ((V)(Y0_4620)), ((V)((DZ_4622 - 2.6)))), Arr(x_4751, ((V)((Y0_4620 - 1D))), ((V)((DZ_4622 - 2.6)))), Arr(Add(x_4751, ((V)(0.8))), ((V)((Y0_4620 - 1.6))), ((V)((DZ_4622 - 2.4))))), ((V)(0.28)), ((V)("#b8bcc0"))), Call(swayAt_4196, V.Undef, C_4616, Arr(Add(x_4751, ((V)(2.8))), ((V)((Y0_4620 - 1.4))), ((V)((DZ_4622 - 2.6)))), ((V)(3.2)), ((V)((3.8 + (ToNum(ph_4755) * 0.5)))), ph_4755, m_4758)));
return default;
}, 1, "", true));
th_4648 = 1.95;
hx_4649 = (R0x_4634 + 0.2);
hz_4650 = (DZ_4622 + 0.45);
dw_4651 = (RW_4636 - 0.6);
ux_4652 = Arr(((V)(FdLibm.Cos(th_4648))), ((V)(0D)), ((V)(FdLibm.Sin(th_4648))));
nz_4653 = Arr(((V)((-FdLibm.Sin(th_4648)))), ((V)(0D)), ((V)(FdLibm.Cos(th_4648))));
cx_4654 = (hx_4649 + ((ToNum(GetIdx(ux_4652, 0D)) * dw_4651) / 2D));
cz_4655 = (hz_4650 + ((ToNum(GetIdx(ux_4652, 2D)) * dw_4651) / 2D));
AX_4656 = Arr(ux_4652, Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), nz_4653);
dFace_4657 = ((V)(JsStrBuf.Begin().S("<rect width=\"").V(Call(f1_16, V.Undef, ((V)(dw_4651)))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((HH_4621 - 0.8))))).S("\" fill=\"url(#lmS)\"/>").V(Call(spk_4625, V.Undef, ((V)(dw_4651)), ((V)(HH_4621)), ((V)(26D)))).S("<rect width=\"").V(Call(f1_16, V.Undef, ((V)(dw_4651)))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((HH_4621 - 0.8))))).S("\" fill=\"none\" stroke=\"").V(EB_4619).S("\" stroke-width=\"0.35\"/>").V(Call(fp_4626, V.Undef, ((V)((dw_4651 - 4D))), ((V)(20D)))).End()));
dBack_4658 = ((V)(JsStrBuf.Begin().S("<rect width=\"").V(Call(f1_16, V.Undef, ((V)(dw_4651)))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((HH_4621 - 0.8))))).S("\" fill=\"#e2e0d6\"/><circle cx=\"").V(Call(f1_16, V.Undef, ((V)((dw_4651 - 2D))))).S("\" cy=\"4\" r=\"0.8\" fill=\"#b8bcc0\"/><circle cx=\"").V(Call(f1_16, V.Undef, ((V)((dw_4651 - 2D))))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)((HH_4621 - 5D))))).S("\" r=\"0.8\" fill=\"#b8bcc0\"/><rect x=\"").V(Call(f1_16, V.Undef, ((V)((dw_4651 - 3.4))))).S("\" y=\"3\" width=\"2.8\" height=\"2\" fill=\"#c8ccd0\"/><rect x=\"").V(Call(f1_16, V.Undef, ((V)((dw_4651 - 3.4))))).S("\" y=\"").V(Call(f1_16, V.Undef, ((V)((HH_4621 - 6D))))).S("\" width=\"2.8\" height=\"2\" fill=\"#c8ccd0\"/>").End()));
s_4624 = Add(s_4624, Call(box3_4188, V.Undef, C_4616, NewObj(8).Put("c", Arr(((V)(cx_4654)), ((V)((Y0_4620 + 0.4))), ((V)(cz_4655)))).Put("ax", AX_4656).Put("w", ((V)(dw_4651))).Put("h", ((V)((HH_4621 - 0.8)))).Put("d", ((V)(0.9))).Put("col", WH_4618).Put("r", ((V)(0.1))).Put("dec", NewObj(2).Put("f", dFace_4657).Put("b", dBack_4658).V).V));
{
double px_4759 = 0;
double pz_4760 = 0;
px_4759 = ((cx_4654 + (ToNum(GetIdx(ux_4652, 0D)) * ((dw_4651 / 2D) - 2.4))) + (ToNum(GetIdx(nz_4653, 0D)) * 1.2));
pz_4760 = ((cz_4655 + (ToNum(GetIdx(ux_4652, 2D)) * ((dw_4651 / 2D) - 2.4))) + (ToNum(GetIdx(nz_4653, 2D)) * 1.2));
s_4624 = Add(s_4624, Call(box3_4188, V.Undef, C_4616, NewObj(7).Put("c", Arr(((V)(px_4759)), ((V)((Y0_4620 + 3D))), ((V)(pz_4760)))).Put("ax", AX_4656).Put("w", ((V)(0.7))).Put("h", ((V)(8D))).Put("d", ((V)(0.6))).Put("col", ((V)("#c8ccd0"))).Put("r", ((V)(0.2))).V));
}
InvokeC(Arr(((V)((Y0_4620 + 3D))), ((V)(((Y0_4620 + HH_4621) - 5D)))), "forEach", ref _ic[751], Fn((V _arrowThis4768, int _argc4761, V y_4767, V _a4764, V _a4765, V _a4766, V[] _rest4762) => {
return (s_4624 = Add(s_4624, Call(box3_4188, V.Undef, C_4616, NewObj(6).Put("c", Arr(((V)((R0x_4634 + 0.9))), y_4767, ((V)((DZ_4622 + 0.2))))).Put("w", ((V)(1.4))).Put("h", ((V)(2.2))).Put("d", ((V)(1D))).Put("col", ((V)("#b8bcc0"))).Put("r", ((V)(0.2))).V)));
}, 1, "", true));
TY_4659 = (Y0_4620 + HH_4621);
s_4624 = Add(s_4624, Call(box3_4188, V.Undef, C_4616, NewObj(7).Put("c", Arr(((V)((-30D))), ((V)(TY_4659)), ((V)(7D)))).Put("w", ((V)(14D))).Put("h", ((V)(6D))).Put("d", ((V)(9D))).Put("col", ((V)("#c8a060"))).Put("r", ((V)(0.8))).Put("dec", NewObj(2).Put("f", Add(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis4776, int _argc4769, V i_4775, V _a4772, V _a4773, V _a4774, V[] _rest4770) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M0 ").V(Add(i_4775, ((V)(0.5)))).S("H14\" stroke=\"#8a6430\" stroke-width=\"0.3\"/>").End()));
}, 1, "", true)), "join", ref _ic[752], ((V)(""))), InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis4784, int _argc4777, V i_4783, V _a4780, V _a4781, V _a4782, V[] _rest4778) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").N(((ToNum(i_4783) * 1.4) + 0.7)).S(" 0V6\" stroke=\"#a87e44\" stroke-width=\"0.2\"/>").End()));
}, 1, "", true)), "join", ref _ic[753], ((V)(""))))).Put("t", ((V)("<rect x=\"1\" y=\"1\" width=\"12\" height=\"7\" fill=\"#5a3e20\" opacity=\"0.5\"/>"))).V).V));
s_4624 = Add(s_4624, Add(Call(cyl3_4189, V.Undef, C_4616, Arr(((V)((-12D))), ((V)(TY_4659)), ((V)(7D))), Arr(((V)((-12D))), ((V)((TY_4659 + 4D))), ((V)(7D))), ((V)(4.6)), ((V)("#2e5a8a")), NewObj(4).Put("n", ((V)(22D))).Put("mat", ((V)("gloss"))).Put("capCol", ((V)("#2e5a8a"))).Put("cap", Fn((V _arrowThis4792, int _argc4785, V cr_4791, V _a4788, V _a4789, V _a4790, V[] _rest4786) => {
return ((V)(JsStrBuf.Begin().S("<circle r=\"").V(Call(f1_16, V.Undef, cr_4791)).S("\" fill=\"#3a6a9a\"/><circle r=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(cr_4791) * 0.7))))).S("\" fill=\"none\" stroke=\"#e8c870\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(cr_4791) * 0.05))))).S("\"/><circle r=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(cr_4791) * 0.3))))).S("\" fill=\"#e8c870\" opacity=\"0.6\"/>").End()));
}, 1, "cap", true)).V), Call(WD_4190, V.Undef, C_4616, ((V)((-15.4))), ((V)((TY_4659 + 2.6))), ((V)(11.65)), ((V)("<text x=\"3.4\" text-anchor=\"middle\" font-family=\"Georgia,serif\" font-weight=\"700\" font-size=\"1.2\" fill=\"#f2dc98\">BUTTER</text>")))));
return NewObj(3).Put("defs", ((V)(JsStrBuf.Begin().V(DEF19_4192).S("<defs><linearGradient id=\"lmS\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.5\"/><stop offset=\"0.3\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.75\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#c8c4b0\" stop-opacity=\"0.25\"/></linearGradient><linearGradient id=\"lmGl\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff6d4\" stop-opacity=\"0.8\"/><stop offset=\"1\" stop-color=\"#fff6d4\" stop-opacity=\"0\"/></linearGradient></defs>").End()))).Put("front", s_4624).Put("bb", InvokeC(C_4616, "bb", ref _ic[754], ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_4600;
return default;
}, 1, "", true));
{
V K2_4793 = default;
V box_4794 = default;
V cyl_4795 = default;
V ball_4796 = default;
V slab_4797 = default;
V slabX_4798 = default;
V disc_4799 = default;
V W__4800 = default;
V M__4801 = default;
V PL_4802 = default;
V em_4803 = default;
V rod_4804 = default;
V glue_4805 = default;
V face_4806 = default;
V qd_4807 = default;
K2_4793 = GetC(X_9, "K", ref _ic[755]);
{ V _t4808 = K2_4793;
if (_t4808.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4808));
{ V _t4809 = Get(_t4808, "box");
box_4794 = _t4809; }
{ V _t4810 = Get(_t4808, "cyl");
cyl_4795 = _t4810; }
{ V _t4811 = Get(_t4808, "ball");
ball_4796 = _t4811; }
{ V _t4812 = Get(_t4808, "slab");
slab_4797 = _t4812; }
{ V _t4813 = Get(_t4808, "slabX");
slabX_4798 = _t4813; }
{ V _t4814 = Get(_t4808, "disc");
disc_4799 = _t4814; } }
{ V _t4815 = GetC(RD_8, "H16", ref _ic[756]);
if (_t4815.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4815));
{ V _t4816 = Get(_t4815, "W_");
W__4800 = _t4816; }
{ V _t4817 = Get(_t4815, "M_");
M__4801 = _t4817; }
{ V _t4818 = Get(_t4815, "PL");
PL_4802 = _t4818; }
{ V _t4819 = Get(_t4815, "em");
em_4803 = _t4819; }
{ V _t4820 = Get(_t4815, "rod");
rod_4804 = _t4820; } }
{ V _t4821 = GetC(RD_8, "H22", ref _ic[757]);
if (_t4821.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4821));
{ V _t4822 = Get(_t4821, "glue");
glue_4805 = _t4822; } }
{ V _t4823 = GetC(RD_8, "H23", ref _ic[758]);
if (_t4823.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4823));
{ V _t4824 = Get(_t4823, "face");
face_4806 = _t4824; }
{ V _t4825 = Get(_t4823, "qd");
qd_4807 = _t4825; } }
Set(N_70, "china27", Fn((V _arrowThis4833, int _argc4826, V S_4832, V _a4829, V _a4830, V _a4831, V[] _rest4827) => {
V PA_4834 = default;
V PD_4835 = default;
V MB_4836 = default;
V BR2_4837 = default;
double W_4838 = 0;
double Dp_4839 = 0;
double WU_4840 = 0;
double DU_4841 = 0;
double ZU_4842 = 0;
double Y1_4843 = 0;
double HU_4844 = 0;
double ZF_4845 = 0;
double BW_4846 = 0;
V SH_4847 = default;
V BAYS_4848 = default;
PA_4834 = ((V)("#ece6d6"));
PD_4835 = Call(shade_10, V.Undef, PA_4834, ((V)(0.9)));
MB_4836 = ((V)("#e9e6e0"));
BR2_4837 = ((V)("#c99a3e"));
W_4838 = 100D;
Dp_4839 = 40D;
WU_4840 = 96D;
DU_4841 = 20D;
ZU_4842 = ((((-Dp_4839) / 2D) + (DU_4841 / 2D)) + 1D);
Y1_4843 = 46D;
HU_4844 = 84D;
ZF_4845 = (ZU_4842 + (DU_4841 / 2D));
BW_4846 = ((WU_4840 - 8D) / 2D);
SH_4847 = Arr(((V)(76D)), ((V)(104D)));
BAYS_4848 = Arr();
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[761], Fn((V _arrowThis4856, int _argc4849, V sg_4855, V _a4852, V _a4853, V _a4854, V[] _rest4850) => {
return InvokeC(Arr(((V)((Y1_4843 + 2D))), Add(GetIdx(SH_4847, 0D), ((V)(1.6))), Add(GetIdx(SH_4847, 1D), ((V)(1.6)))), "forEach", ref _ic[760], Fn((V _arrowThis4865, int _argc4857, V b_4863, V j_4864, V _a4861, V _a4862, V[] _rest4858) => {
return InvokeC(BAYS_4848, "push", ref _ic[759], NewObj(4).Put("cx", ((V)((ToNum(sg_4855) * ((BW_4846 / 2D) + 0.75))))).Put("b", b_4863).Put("t", (LtN(j_4864, 2D) ? GetK(SH_4847, j_4864) : ((V)(((Y1_4843 + 2D) + HU_4844))))).Put("j", j_4864).V);
}, 2, "", true));
}, 1, "", true));
return NewObj(4).Put("w", ((V)(104D))).Put("d", ((V)(46D))).Put("build", Fn((V _arrowThis4872, int _argc4866, V _a4868, V _a4869, V _a4870, V _a4871, V[] _rest4867) => {
V o_4873 = default;
V on_4874 = default;
V LC_4875 = default;
V CT_4876 = default;
V BS_4877 = default;
V TB_4878 = default;
V SB_4879 = default;
V BOT_4880 = default;
V plate_4881 = default;
V ST_4882 = default;
V fr_4883 = default;
o_4873 = Arr();
on_4874 = Call(glue_4805, V.Undef, o_4873);
InvokeC(o_4873, "push", ref _ic[762], Call(box_4794, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_4838 - 8D))), ((V)(5D)), ((V)((Dp_4839 - 8D))), ((V)("#3a3630")), Call(W__4800, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
LC_4875 = Call(box_4794, V.Undef, ((V)(0D)), ((V)(5D)), ((V)(0D)), ((V)(W_4838)), ((V)(38D)), ((V)(Dp_4839)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V));
InvokeC(o_4873, "push", ref _ic[763], LC_4875);
InvokeC(Arr(((V)((-34.5))), ((V)(34.5))), "forEach", ref _ic[764], Fn((V _arrowThis4891, int _argc4884, V x_4890, V _a4887, V _a4888, V _a4889, V[] _rest4885) => {
V DR_4892 = default;
DR_4892 = CallT(on_4874, V.Undef, LC_4875, Arr(Call(box_4794, V.Undef, x_4890, ((V)(7D)), ((V)(((Dp_4839 / 2D) + 0.45))), ((V)(28D)), ((V)(34D)), ((V)(0.8)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_4874, V.Undef, DR_4892, Arr(Call(box_4794, V.Undef, x_4890, ((V)(7D)), ((V)(((Dp_4839 / 2D) + 1.15))), ((V)(28D)), ((V)(3D)), ((V)(0.6)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(box_4794, V.Undef, x_4890, ((V)(38D)), ((V)(((Dp_4839 / 2D) + 1.15))), ((V)(28D)), ((V)(3D)), ((V)(0.6)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(box_4794, V.Undef, ((V)((ToNum(x_4890) - 12.5))), ((V)(10D)), ((V)(((Dp_4839 / 2D) + 1.15))), ((V)(3D)), ((V)(28D)), ((V)(0.6)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(box_4794, V.Undef, Add(x_4890, ((V)(12.5))), ((V)(10D)), ((V)(((Dp_4839 / 2D) + 1.15))), ((V)(3D)), ((V)(28D)), ((V)(0.6)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(box_4794, V.Undef, x_4890, ((V)(10D)), ((V)(((Dp_4839 / 2D) + 0.95))), ((V)(22D)), ((V)(28D)), ((V)(0.1)), PD_4835, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(ball_4796, V.Undef, Add(x_4890, ((V)((LtN(x_4890, 0D) ? 10.6 : (-10.6))))), ((V)(23D)), ((V)(((Dp_4839 / 2D) + 1.9))), ((V)(1.1)), BR2_4837, Call(M__4801, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(9D)), ((V)(20.4)), ((V)(31.8))), "forEach", ref _ic[765], Fn((V _arrowThis4900, int _argc4893, V y_4899, V _a4896, V _a4897, V _a4898, V[] _rest4894) => {
V DW_4901 = default;
DW_4901 = CallT(on_4874, V.Undef, LC_4875, Arr(Call(box_4794, V.Undef, ((V)(0D)), y_4899, ((V)(((Dp_4839 / 2D) + 0.45))), ((V)(36D)), ((V)(10.4)), ((V)(0.8)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.5))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_4874, V.Undef, DW_4901, Arr(Call(box_4794, V.Undef, ((V)(0D)), Add(y_4899, ((V)(1.6))), ((V)(((Dp_4839 / 2D) + 0.95))), ((V)(30D)), ((V)(7.2)), ((V)(0.1)), PD_4835, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(slabX_4798, V.Undef, ((V)(0D)), Add(y_4899, ((V)(5.2))), ((V)(((Dp_4839 / 2D) + 1.5))), ((V)(7D)), ((V)(1.4)), ((V)(1D)), BR2_4837, Call(M__4801, V.Undef, NewObj(2).Put("r", ((V)(0.5))).Put("shine", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
CT_4876 = Call(box_4794, V.Undef, ((V)(0D)), ((V)(43D)), ((V)(0D)), ((V)((W_4838 + 4D))), ((V)(3D)), ((V)((Dp_4839 + 2D))), MB_4836, NewObj(3).Put("r", ((V)(0.8))).Put("mat", ((V)("cer"))).Put("shine", ((V)(1D))).V);
InvokeC(o_4873, "push", ref _ic[766], CT_4876);
Call(on_4874, V.Undef, CT_4876, Arr(Call(slabX_4798, V.Undef, ((V)(0D)), ((V)(44.2)), ((V)(((Dp_4839 / 2D) + 1.05))), ((V)((W_4838 + 2D))), ((V)(0.2)), ((V)(0.05)), ((V)("#c8c2b8")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(cyl_4795, V.Undef, ((V)(28D)), ((V)(46D)), ((V)(13D)), ((V)(2D)), ((V)(6D)), ((V)("#f6f4ee")), NewObj(3).Put("n", ((V)(14D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1.6))), Arr(((V)(1D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(6D)), ((V)(0D)), ((V)(0.7))))).V), Call(cyl_4795, V.Undef, ((V)(28D)), ((V)(52D)), ((V)(13D)), ((V)(7.4)), ((V)(0.8)), ((V)("#f6f4ee")), NewObj(2).Put("n", ((V)(20D))).Put("mat", ((V)("cer"))).V), Call(cyl_4795, V.Undef, ((V)(28D)), ((V)(52.8)), ((V)(13D)), ((V)(5.6)), ((V)(4.6)), ((V)("#f2dc8a")), NewObj(2).Put("n", ((V)(20D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(4.2)), ((V)(0D)), ((V)(1D))), Arr(((V)(4.6)), ((V)(0D)), ((V)(0.92))))).V), Call(cyl_4795, V.Undef, ((V)(28D)), ((V)(57.4)), ((V)(13D)), ((V)(5.2)), ((V)(0.6)), ((V)("#fbf6e6")), NewObj(1).Put("n", ((V)(18D))).V), Call(ball_4796, V.Undef, ((V)(26D)), ((V)(58D)), ((V)(11.4)), ((V)(0.9)), ((V)("#f2d43a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), Call(ball_4796, V.Undef, ((V)(30D)), ((V)(58D)), ((V)(14D)), ((V)(0.9)), ((V)("#f2d43a")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V), Call(cyl_4795, V.Undef, ((V)((-30D))), ((V)(46D)), ((V)(12D)), ((V)(5.6)), ((V)(1.2)), ((V)("#2f5ba8")), NewObj(2).Put("n", ((V)(18D))).Put("mat", ((V)("cer"))).V), Call(cyl_4795, V.Undef, ((V)((-30D))), ((V)(47.2)), ((V)(12D)), ((V)(3.6)), ((V)(5.4)), ((V)("#f6f4ee")), NewObj(3).Put("n", ((V)(18D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(2.6)), ((V)(0D)), ((V)(1D))), Arr(((V)(5D)), ((V)(0D)), ((V)(0.62))), Arr(((V)(5.4)), ((V)(0D)), ((V)(0.66))))).V), Call(ball_4796, V.Undef, ((V)((-30D))), ((V)(52.4)), ((V)(12D)), ((V)(1D)), ((V)("#2f5ba8")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
InvokeC(o_4873, "push", ref _ic[767], Call(box_4794, V.Undef, ((V)(0D)), ((V)(Y1_4843)), ((V)(ZU_4842)), ((V)(WU_4840)), ((V)(2D)), ((V)(DU_4841)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[769], Fn((V _arrowThis4909, int _argc4902, V sg_4908, V _a4905, V _a4906, V _a4907, V[] _rest4903) => {
return InvokeC(o_4873, "push", ref _ic[768], Call(box_4794, V.Undef, ((V)((ToNum(sg_4908) * ((WU_4840 / 2D) - 2D)))), ((V)((Y1_4843 + 2D))), ((V)(ZU_4842)), ((V)(4D)), ((V)(HU_4844)), ((V)(DU_4841)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
}, 1, "", true));
BS_4877 = Call(slab_4797, V.Undef, ((V)(0D)), ((V)((Y1_4843 + 2D))), ((V)(((ZU_4842 - (DU_4841 / 2D)) + 1D))), ((V)((WU_4840 - 8D))), ((V)(HU_4844)), ((V)(2D)), ((V)("#f4ead2")), Call(W__4800, V.Undef, NewObj(1).Put("r", ((V)(0D))).V));
InvokeC(o_4873, "push", ref _ic[770], BS_4877);
TB_4878 = Call(box_4794, V.Undef, ((V)(0D)), ((V)(((Y1_4843 + 2D) + HU_4844))), ((V)(ZU_4842)), ((V)(WU_4840)), ((V)(4D)), ((V)(DU_4841)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V));
InvokeC(o_4873, "push", ref _ic[771], TB_4878);
InvokeC(o_4873, "push", ref _ic[772], Call(box_4794, V.Undef, ((V)(0D)), ((V)(((Y1_4843 + 6D) + HU_4844))), ((V)((ZU_4842 + 0.8))), ((V)((WU_4840 + 6D))), ((V)(2.6)), ((V)((DU_4841 + 3.6))), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.6))).V)), Call(box_4794, V.Undef, ((V)(0D)), ((V)(((Y1_4843 + 8.6) + HU_4844))), ((V)((ZU_4842 + 1.2))), ((V)((WU_4840 + 10D))), ((V)(3D)), ((V)((DU_4841 + 6D))), Call(shade_10, V.Undef, PA_4834, ((V)(1.03))), Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.8))).V)));
InvokeC(BAYS_4848, "forEach", ref _ic[777], Fn((V _arrowThis4917, int _argc4910, V B_4916, V _a4913, V _a4914, V _a4915, V[] _rest4911) => {
return Call(on_4874, V.Undef, BS_4877, Arr(Call(box_4794, V.Undef, GetC(B_4916, "cx", ref _ic[773]), Add(GetC(B_4916, "b", ref _ic[774]), ((V)(1D))), ((V)(((ZU_4842 - (DU_4841 / 2D)) + 2.05))), ((V)((BW_4846 - 3D))), ((V)(((ToNum(GetC(B_4916, "t", ref _ic[775])) - ToNum(GetC(B_4916, "b", ref _ic[776]))) - 2.4))), ((V)(0.1)), ((V)("#fff1cc")), Call(em_4803, V.Undef, NewObj(2).Put("r", ((V)(1D))).Put("op", ((V)(0.55))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
}, 1, "", true));
SB_4879 = InvokeC(SH_4847, "map", ref _ic[779], Fn((V _arrowThis4925, int _argc4918, V y_4924, V _a4921, V _a4922, V _a4923, V[] _rest4919) => {
V Q_4926 = default;
Q_4926 = Call(box_4794, V.Undef, ((V)(0D)), y_4924, ((V)((ZU_4842 + 1D))), ((V)((WU_4840 - 8D))), ((V)(1.6)), ((V)((DU_4841 - 2D))), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V));
InvokeC(o_4873, "push", ref _ic[778], Q_4926);
return Q_4926;
return default;
}, 1, "", true));
BOT_4880 = GetIdx(o_4873, (ToNum(InvokeC(o_4873, "indexOf", ref _ic[780], BS_4877)) - 3D));
plate_4881 = Fn((V _arrowThis4938, int _argc4927, V x_4933, V y_4934, V z_4935, V r_4936, V[] _rest4928) => {
V P_4939 = default;
V par_4937 = default;
par_4937 = (_argc4927 > 4 ? _rest4928[0] : V.Undef);
P_4939 = Call(disc_4799, V.Undef, x_4933, Add(y_4934, r_4936), z_4935, r_4936, ((V)(0.7)), ((V)("#2f5ba8")), NewObj(3).Put("n", ((V)(20D))).Put("mat", ((V)("cer"))).Put("shine", ((V)(1D))).V);
Call(on_4874, V.Undef, par_4937, Arr(P_4939));
Call(on_4874, V.Undef, P_4939, Arr(Call(disc_4799, V.Undef, x_4933, Add(y_4934, r_4936), Add(z_4935, ((V)(0.7))), ((V)((ToNum(r_4936) * 0.9))), ((V)(0.05)), ((V)("#f8f6f0")), NewObj(2).Put("n", ((V)(20D))).Put("noOut", ((V)(1D))).V), Call(disc_4799, V.Undef, x_4933, Add(y_4934, r_4936), Add(z_4935, ((V)(0.75))), ((V)((ToNum(r_4936) * 0.62))), ((V)(0.05)), ((V)("#7a9ad0")), NewObj(2).Put("n", ((V)(18D))).Put("noOut", ((V)(1D))).V), Call(disc_4799, V.Undef, x_4933, Add(y_4934, r_4936), Add(z_4935, ((V)(0.8))), ((V)((ToNum(r_4936) * 0.5))), ((V)(0.05)), ((V)("#f8f6f0")), NewObj(2).Put("n", ((V)(18D))).Put("noOut", ((V)(1D))).V), Call(disc_4799, V.Undef, x_4933, Add(y_4934, r_4936), Add(z_4935, ((V)(0.85))), ((V)((ToNum(r_4936) * 0.26))), ((V)(0.05)), ((V)("#2f5ba8")), NewObj(2).Put("n", ((V)(12D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 5, "", true);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[783], Fn((V _arrowThis4947, int _argc4940, V sg_4946, V _a4943, V _a4944, V _a4945, V[] _rest4941) => {
double bx_4948 = 0;
double yb_4949 = 0;
bx_4948 = (ToNum(sg_4946) * ((BW_4846 / 2D) + 0.75));
InvokeC(Arr(((V)((-14D))), ((V)(0D)), ((V)(14D))), "forEach", ref _ic[781], Fn((V _arrowThis4957, int _argc4950, V dx_4956, V _a4953, V _a4954, V _a4955, V[] _rest4951) => {
return Call(plate_4881, V.Undef, Add(((V)(bx_4948)), dx_4956), Add(GetIdx(SH_4847, 1D), ((V)(1.6))), ((V)(((ZU_4842 - (DU_4841 / 2D)) + 2.4))), ((V)(6.4)), GetIdx(SB_4879, 1D));
}, 1, "", true));
Call(on_4874, V.Undef, GetIdx(SB_4879, 1D), Arr(Call(rod_4804, V.Undef, Arr(((V)(((bx_4948 - (BW_4846 / 2D)) + 0.4))), Add(GetIdx(SH_4847, 1D), ((V)(4.4))), ((V)(((ZU_4842 - (DU_4841 / 2D)) + 4.6)))), Arr(((V)(((bx_4948 + (BW_4846 / 2D)) - 0.4))), Add(GetIdx(SH_4847, 1D), ((V)(4.4))), ((V)(((ZU_4842 - (DU_4841 / 2D)) + 4.6)))), ((V)(0.35)), BR2_4837, Call(M__4801, V.Undef, NewObj(2).Put("n", ((V)(8D))).Put("shine", ((V)(1D))).V))));
InvokeC(Arr(((V)((-13D))), ((V)(0D)), ((V)(13D))), "forEach", ref _ic[782], Fn((V _arrowThis4966, int _argc4958, V dx_4964, V i_4965, V _a4962, V _a4963, V[] _rest4959) => {
V x_4967 = default;
V yb_4968 = default;
x_4967 = Add(((V)(bx_4948)), dx_4964);
yb_4968 = Add(GetIdx(SH_4847, 0D), ((V)(1.6)));
Call(on_4874, V.Undef, GetIdx(SB_4879, 0D), Arr(Call(cyl_4795, V.Undef, x_4967, yb_4968, ((V)((ZU_4842 - 4D))), ((V)(5.2)), ((V)(1.3)), ((V)("#f6f4ee")), NewObj(2).Put("n", ((V)(18D))).Put("mat", ((V)("cer"))).V), Call(cyl_4795, V.Undef, x_4967, Add(yb_4968, ((V)(1.3))), ((V)((ZU_4842 - 4D))), ((V)(4.6)), ((V)(1.3)), ((V)("#f6f4ee")), NewObj(2).Put("n", ((V)(18D))).Put("mat", ((V)("cer"))).V), Call(cyl_4795, V.Undef, x_4967, Add(yb_4968, ((V)(2.6))), ((V)((ZU_4842 - 4D))), ((V)(4D)), ((V)(1.3)), ((V)("#f6f4ee")), NewObj(2).Put("n", ((V)(18D))).Put("mat", ((V)("cer"))).V)));
Call(on_4874, V.Undef, GetIdx(SB_4879, 0D), Arr(Call(cyl_4795, V.Undef, x_4967, yb_4968, ((V)((ZU_4842 + 5D))), ((V)(4D)), ((V)(0.6)), ((V)("#f6f4ee")), NewObj(2).Put("n", ((V)(18D))).Put("mat", ((V)("cer"))).V), Call(cyl_4795, V.Undef, x_4967, Add(yb_4968, ((V)(0.6))), ((V)((ZU_4842 + 5D))), ((V)(2.6)), ((V)(4D)), ((V)((SEqN(i_4965, 1D) ? "#2f5ba8" : "#f6f4ee"))), NewObj(3).Put("n", ((V)(16D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(1.2)), ((V)(0D)), ((V)(0.9))), Arr(((V)(4D)), ((V)(0D)), ((V)(1D))))).V), Call(cyl_4795, V.Undef, x_4967, Add(yb_4968, ((V)(4.4))), ((V)((ZU_4842 + 5D))), ((V)(2.4)), ((V)(0.2)), ((V)("#7a5030")), NewObj(2).Put("n", ((V)(14D))).Put("noOut", ((V)(1D))).V)));
return default;
}, 2, "", true));
yb_4949 = (Y1_4843 + 2D);
Call(on_4874, V.Undef, BOT_4880, Arr(Call(cyl_4795, V.Undef, ((V)((bx_4948 - 12D))), ((V)(yb_4949)), ((V)((ZU_4842 - 3D))), ((V)(6.6)), ((V)(1D)), ((V)("#f6f4ee")), NewObj(2).Put("n", ((V)(20D))).Put("mat", ((V)("cer"))).V), Call(cyl_4795, V.Undef, ((V)((bx_4948 - 12D))), ((V)((yb_4949 + 1D))), ((V)((ZU_4842 - 3D))), ((V)(6.6)), ((V)(1D)), ((V)("#2f5ba8")), NewObj(2).Put("n", ((V)(20D))).Put("mat", ((V)("cer"))).V), Call(cyl_4795, V.Undef, ((V)((bx_4948 - 12D))), ((V)((yb_4949 + 2D))), ((V)((ZU_4842 - 3D))), ((V)(6.6)), ((V)(1D)), ((V)("#f6f4ee")), NewObj(2).Put("n", ((V)(20D))).Put("mat", ((V)("cer"))).V), Call(cyl_4795, V.Undef, ((V)((bx_4948 - 12D))), ((V)((yb_4949 + 3D))), ((V)((ZU_4842 - 3D))), ((V)(6.6)), ((V)(1D)), ((V)("#f6f4ee")), NewObj(2).Put("n", ((V)(20D))).Put("mat", ((V)("cer"))).V)));
if (LtN(sg_4946, 0D)) {
Call(on_4874, V.Undef, BOT_4880, Arr(Call(cyl_4795, V.Undef, ((V)((bx_4948 + 8D))), ((V)(yb_4949)), ((V)((ZU_4842 - 1D))), ((V)(6D)), ((V)(9D)), ((V)("#f6f4ee")), NewObj(3).Put("n", ((V)(20D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.6))), Arr(((V)(1D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(5D)), ((V)(0D)), ((V)(1D))), Arr(((V)(8D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.5))))).V), Call(ball_4796, V.Undef, ((V)((bx_4948 + 8D))), ((V)((yb_4949 + 9D))), ((V)((ZU_4842 - 1D))), ((V)(1.2)), ((V)("#2f5ba8")), NewObj(2).Put("k", ((V)(3D))).Put("n", ((V)(8D))).V)));
} else {
Call(on_4874, V.Undef, BOT_4880, Arr(Call(cyl_4795, V.Undef, ((V)((bx_4948 + 8D))), ((V)(yb_4949)), ((V)((ZU_4842 - 1D))), ((V)(4.2)), ((V)(14D)), ((V)("#f6f4ee")), NewObj(3).Put("n", ((V)(18D))).Put("mat", ((V)("cer"))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(6D)), ((V)(0D)), ((V)(1D))), Arr(((V)(11D)), ((V)(0D)), ((V)(0.62))), Arr(((V)(14D)), ((V)(0D)), ((V)(0.8))))).V), Call(cyl_4795, V.Undef, ((V)((bx_4948 + 8D))), ((V)((yb_4949 + 5D))), ((V)((ZU_4842 - 1D))), ((V)(4.25)), ((V)(2D)), ((V)("#2f5ba8")), NewObj(2).Put("n", ((V)(18D))).Put("noOut", ((V)(1D))).V)));
}
return default;
}, 1, "", true));
ST_4882 = Call(box_4794, V.Undef, ((V)(0D)), ((V)((Y1_4843 + 2D))), ((V)((ZF_4845 - 0.4))), ((V)(3.4)), ((V)(HU_4844)), ((V)(1.2)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V));
InvokeC(o_4873, "push", ref _ic[784], ST_4882);
fr_4883 = Arr();
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[791], Fn((V _arrowThis4976, int _argc4969, V sg_4975, V _a4972, V _a4973, V _a4974, V[] _rest4970) => {
double x0_4977 = 0;
double x1_4978 = 0;
double cx_4979 = 0;
double w_4980 = 0;
double zf_4981 = 0;
x0_4977 = (GtN(sg_4975, 0D) ? 1.7 : (-((WU_4840 / 2D) - 4D)));
x1_4978 = (GtN(sg_4975, 0D) ? ((WU_4840 / 2D) - 4D) : (-1.7));
cx_4979 = ((x0_4977 + x1_4978) / 2D);
w_4980 = (x1_4978 - x0_4977);
zf_4981 = (ZF_4845 + 0.25);
InvokeC(fr_4883, "push", ref _ic[785], Call(box_4794, V.Undef, ((V)(cx_4979)), ((V)((Y1_4843 + 2D))), ((V)(zf_4981)), ((V)(w_4980)), ((V)(2.6)), ((V)(0.6)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V)), Call(box_4794, V.Undef, ((V)(cx_4979)), ((V)(((Y1_4843 + HU_4844) - 0.6))), ((V)(zf_4981)), ((V)(w_4980)), ((V)(2.6)), ((V)(0.6)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V)), Call(box_4794, V.Undef, ((V)((x0_4977 + 1.2))), ((V)((Y1_4843 + 4.6))), ((V)(zf_4981)), ((V)(2.4)), ((V)((HU_4844 - 5.2))), ((V)(0.6)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V)), Call(box_4794, V.Undef, ((V)((x1_4978 - 1.2))), ((V)((Y1_4843 + 4.6))), ((V)(zf_4981)), ((V)(2.4)), ((V)((HU_4844 - 5.2))), ((V)(0.6)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V)));
InvokeC(SH_4847, "forEach", ref _ic[787], Fn((V _arrowThis4989, int _argc4982, V y_4988, V _a4985, V _a4986, V _a4987, V[] _rest4983) => {
return InvokeC(fr_4883, "push", ref _ic[786], Call(box_4794, V.Undef, ((V)(cx_4979)), ((V)((ToNum(y_4988) - 0.4))), ((V)(zf_4981)), ((V)((w_4980 - 4.8))), ((V)(2.4)), ((V)(0.6)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.2))).V)));
}, 1, "", true));
InvokeC(Arr(Arr(((V)((Y1_4843 + 4.6))), ((V)((ToNum(GetIdx(SH_4847, 0D)) - 0.4)))), Arr(Add(GetIdx(SH_4847, 0D), ((V)(2D))), ((V)((ToNum(GetIdx(SH_4847, 1D)) - 0.4)))), Arr(Add(GetIdx(SH_4847, 1D), ((V)(2D))), ((V)(((Y1_4843 + HU_4844) - 0.6))))), "forEach", ref _ic[789], Fn((V _arrowThis5001, int _argc4990, V _a4992, V _a4993, V _a4994, V _a4995, V[] _rest4991) => {
V a_4998 = default;
V b_5000 = default;
{ V _t4996 = ListOf(_a4992);
{ V _t4997 = GetIdx(_t4996, 0D);
a_4998 = _t4997; }
{ V _t4999 = GetIdx(_t4996, 1D);
b_5000 = _t4999; }
}
return InvokeC(fr_4883, "push", ref _ic[788], Call(box_4794, V.Undef, ((V)(cx_4979)), a_4998, ((V)((zf_4981 + 0.1))), ((V)(1.4)), ((V)((ToNum(b_5000) - ToNum(a_4998)))), ((V)(0.4)), PA_4834, Call(PL_4802, V.Undef, NewObj(1).Put("r", ((V)(0.1))).V)));
}, 1, "", true));
InvokeC(fr_4883, "push", ref _ic[790], Call(ball_4796, V.Undef, ((V)((GtN(sg_4975, 0D) ? (x0_4977 + 2.6) : (x1_4978 - 2.6)))), ((V)((Y1_4843 + (HU_4844 / 2D)))), ((V)((zf_4981 + 1.2))), ((V)(0.9)), BR2_4837, Call(M__4801, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(1D))).V)));
return default;
}, 1, "", true));
Call(on_4874, V.Undef, ST_4882, fr_4883, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return o_4873;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis5009, int _argc5002, V c_5008, V _a5005, V _a5006, V _a5007, V[] _rest5003) => {
V f0_5010 = default;
JsStrBuf f_5011 = null;
f0_5010 = Call(face_4806, V.Undef, c_5008, ((V)(0D)), ((V)(1D)));
if (LtN(f0_5010, 0.08)) {
return NewObj(0).V;
}
f_5011 = new JsStrBuf("");
InvokeC(BAYS_4848, "forEach", ref _ic[798], Fn((V _arrowThis5020, int _argc5012, V B_5018, V i_5019, V _a5016, V _a5017, V[] _rest5013) => {
double x0_5021 = 0;
double x1_5022 = 0;
double z_5023 = 0;
x0_5021 = ((ToNum(GetC(B_5018, "cx", ref _ic[792])) - (BW_4846 / 2D)) + 0.6);
x1_5022 = (ToNum(Add(GetC(B_5018, "cx", ref _ic[793]), ((V)((BW_4846 / 2D))))) - 0.6);
z_5023 = ((ZU_4842 - (DU_4841 / 2D)) + 2.2);
f_5011.S("<path d=\"").V(Call(qd_4807, V.Undef, c_5008, Arr(Arr(((V)((x0_5021 + 4D))), ((V)((ToNum(GetC(B_5018, "t", ref _ic[794])) - 0.3))), ((V)((z_5023 + 1D)))), Arr(((V)((x1_5022 - 4D))), ((V)((ToNum(GetC(B_5018, "t", ref _ic[795])) - 0.3))), ((V)((z_5023 + 1D)))), Arr(((V)(x1_5022)), Add(GetC(B_5018, "b", ref _ic[796]), ((V)(0.4))), ((V)((ZF_4845 - 1D)))), Arr(((V)(x0_5021)), Add(GetC(B_5018, "b", ref _ic[797]), ((V)(0.4))), ((V)((ZF_4845 - 1D))))))).S("\" fill=\"url(#c54L)\" opacity=\"0.6\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.5;0.72;0.5")), ((V)(8D)), Call(n4_17, V.Undef, ((V)(((-ToNum(i_5019)) * 1.3)))), Call(SPL_15, V.Undef, ((V)(2D))))).S("</path>");
return default;
}, 2, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[799], Fn((V _arrowThis5031, int _argc5024, V sg_5030, V _a5027, V _a5028, V _a5029, V[] _rest5025) => {
double x0_5032 = 0;
double x1_5033 = 0;
double z_5034 = 0;
double y0_5035 = 0;
double y1_5036 = 0;
double w_5037 = 0;
x0_5032 = (GtN(sg_5030, 0D) ? 1.7 : (-((WU_4840 / 2D) - 4D)));
x1_5033 = (GtN(sg_5030, 0D) ? ((WU_4840 / 2D) - 4D) : (-1.7));
z_5034 = (ZF_4845 + 0.3);
y0_5035 = (Y1_4843 + 2D);
y1_5036 = ((Y1_4843 + 2D) + HU_4844);
f_5011.S("<path d=\"").V(Call(qd_4807, V.Undef, c_5008, Arr(Arr(((V)(x0_5032)), ((V)(y1_5036)), ((V)(z_5034))), Arr(((V)(x1_5033)), ((V)(y1_5036)), ((V)(z_5034))), Arr(((V)(x1_5033)), ((V)(y0_5035)), ((V)(z_5034))), Arr(((V)(x0_5032)), ((V)(y0_5035)), ((V)(z_5034)))))).S("\" fill=\"#e6f4f6\" opacity=\"").V(Call(n4_17, V.Undef, ((V)((0.08 * ToNum(f0_5010)))))).S("\"/>");
w_5037 = (x1_5033 - x0_5032);
f_5011.S("<path d=\"").V(Call(qd_4807, V.Undef, c_5008, Arr(Arr(((V)((x0_5032 + (w_5037 * 0.12)))), ((V)(y1_5036)), ((V)(z_5034))), Arr(((V)((x0_5032 + (w_5037 * 0.3)))), ((V)(y1_5036)), ((V)(z_5034))), Arr(((V)((x0_5032 + (w_5037 * 0.08)))), ((V)(y0_5035)), ((V)(z_5034))), Arr(((V)(((x0_5032 - (w_5037 * 0.02)) + 0.2))), ((V)(y0_5035)), ((V)(z_5034)))))).S("\" fill=\"#ffffff\" opacity=\"").V(Call(n4_17, V.Undef, ((V)((0.12 * ToNum(f0_5010)))))).S("\"/><path d=\"").V(Call(qd_4807, V.Undef, c_5008, Arr(Arr(((V)((x0_5032 + (w_5037 * 0.42)))), ((V)(y1_5036)), ((V)(z_5034))), Arr(((V)((x0_5032 + (w_5037 * 0.47)))), ((V)(y1_5036)), ((V)(z_5034))), Arr(((V)((x0_5032 + (w_5037 * 0.3)))), ((V)(y0_5035)), ((V)(z_5034))), Arr(((V)((x0_5032 + (w_5037 * 0.25)))), ((V)(y0_5035)), ((V)(z_5034)))))).S("\" fill=\"#ffffff\" opacity=\"").V(Call(n4_17, V.Undef, ((V)((0.08 * ToNum(f0_5010)))))).S("\"/>");
return default;
}, 1, "", true));
return NewObj(2).Put("defs", ((V)("<linearGradient id=\"c54L\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff2c8\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#fff2c8\" stop-opacity=\"0\"/></linearGradient>"))).Put("front", ((V)(f_5011.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
}
{
V K2_5038 = default;
V box_5039 = default;
V cyl_5040 = default;
V ball_5041 = default;
V slab_5042 = default;
V slabX_5043 = default;
V disc_5044 = default;
V W__5045 = default;
V M__5046 = default;
V PL_5047 = default;
V em_5048 = default;
V rod_5049 = default;
V frame_5050 = default;
V glue_5051 = default;
V R0w_5052 = default;
V face_5053 = default;
V qd_5054 = default;
V FP_5055 = default;
V vY_5056 = default;
V KT_5057 = default;
V carousel_5058 = default;
V DEF74_5059 = default;
K2_5038 = GetC(X_9, "K", ref _ic[800]);
{ V _t5060 = K2_5038;
if (_t5060.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5060));
{ V _t5061 = Get(_t5060, "box");
box_5039 = _t5061; }
{ V _t5062 = Get(_t5060, "cyl");
cyl_5040 = _t5062; }
{ V _t5063 = Get(_t5060, "ball");
ball_5041 = _t5063; }
{ V _t5064 = Get(_t5060, "slab");
slab_5042 = _t5064; }
{ V _t5065 = Get(_t5060, "slabX");
slabX_5043 = _t5065; }
{ V _t5066 = Get(_t5060, "disc");
disc_5044 = _t5066; } }
{ V _t5067 = GetC(RD_8, "H16", ref _ic[801]);
if (_t5067.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5067));
{ V _t5068 = Get(_t5067, "W_");
W__5045 = _t5068; }
{ V _t5069 = Get(_t5067, "M_");
M__5046 = _t5069; }
{ V _t5070 = Get(_t5067, "PL");
PL_5047 = _t5070; }
{ V _t5071 = Get(_t5067, "em");
em_5048 = _t5071; }
{ V _t5072 = Get(_t5067, "rod");
rod_5049 = _t5072; }
{ V _t5073 = Get(_t5067, "frame");
frame_5050 = _t5073; } }
{ V _t5074 = GetC(RD_8, "H22", ref _ic[802]);
if (_t5074.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5074));
{ V _t5075 = Get(_t5074, "glue");
glue_5051 = _t5075; }
{ V _t5076 = Get(_t5074, "R0");
R0w_5052 = _t5076; } }
{ V _t5077 = GetC(RD_8, "H23", ref _ic[803]);
if (_t5077.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5077));
{ V _t5078 = Get(_t5077, "face");
face_5053 = _t5078; }
{ V _t5079 = Get(_t5077, "qd");
qd_5054 = _t5079; } }
FP_5055 = FnTup((V _arrowThis5088, int _argc5080, V c_5086, V P_5087, V _a5084, V _a5085, V[] _rest5081) => {
V q_5089 = default;
q_5089 = InvokeC(c_5086, "p", ref _ic[804], GetIdx(P_5087, 0D), GetIdx(P_5087, 1D), GetIdx(P_5087, 2D));
return new Tup(GetIdx(q_5089, 0D), GetIdx(q_5089, 1D));
return default;
}, 2, "", true);
vY_5056 = FnTup((V _arrowThis5097, int _argc5090, V c_5096, V _a5093, V _a5094, V _a5095, V[] _rest5091) => {
V a_5098 = default;
V b_5099 = default;
a_5098 = InvokeC(c_5096, "p", ref _ic[805], ((V)(0D)), ((V)(0D)), ((V)(0D)));
b_5099 = InvokeC(c_5096, "p", ref _ic[806], ((V)(0D)), ((V)(1D)), ((V)(0D)));
return new Tup(((V)((ToNum(GetIdx(b_5099, 0D)) - ToNum(GetIdx(a_5098, 0D))))), ((V)((ToNum(GetIdx(b_5099, 1D)) - ToNum(GetIdx(a_5098, 1D))))));
return default;
}, 1, "", true);
KT_5057 = Fn((V _arrowThis5107, int _argc5100, V n_5106, V _a5103, V _a5104, V _a5105, V[] _rest5101) => {
return ((V)(JsStrBuf.Begin().S(" keyTimes=\"").V(InvokeC(Call(rep_18, V.Undef, Add(n_5106, ((V)(1D))), Fn((V _arrowThis5115, int _argc5108, V i_5114, V _a5111, V _a5112, V _a5113, V[] _rest5109) => {
return Call(n4_17, V.Undef, ((V)((ToNum(i_5114) / ToNum(n_5106)))));
}, 1, "", true)), "join", ref _ic[807], ((V)(";")))).S("\"").End()));
}, 1, "", true);
carousel_5058 = Fn((V _arrowThis5129, int _argc5116, V c_5122, V cx_5123, V y0_5124, V cz_5125, V[] _rest5117) => {
double NK_5130 = 0;
V k_5131 = default;
Tup vy_5132 = default;
Tup C0_5133 = default;
V back_5134 = default;
V front_5135 = default;
JsStrBuf @base_5136 = null;
V tier_5137 = default;
V t1_5138 = default;
V t2_5139 = default;
Tup pa_5140 = default;
Tup pb_5141 = default;
V post_5142 = default;
V b1_5143 = default;
V bs_5144 = default;
V base1_5145 = default;
V base2_5146 = default;
V T_5126 = default;
V ph_5127 = default;
V cols_5128 = default;
T_5126 = (_argc5116 > 4 ? _rest5117[0] : V.Undef);
ph_5127 = (_argc5116 > 5 ? _rest5117[1] : V.Undef);
cols_5128 = (_argc5116 > 6 ? _rest5117[2] : V.Undef);
NK_5130 = 24D;
k_5131 = GetC(c_5122, "k", ref _ic[808]);
vy_5132 = CallT(vY_5056, V.Undef, c_5122);
C0_5133 = CallT(FP_5055, V.Undef, c_5122, Arr(cx_5123, y0_5124, cz_5125));
back_5134 = ((V)(""));
front_5135 = ((V)(""));
@base_5136 = new JsStrBuf("");
tier_5137 = FnTup((V _arrowThis5159, int _argc5147, V y_5153, V r_5154, V n_5155, V jr_5156, V[] _rest5148) => {
JsStrBuf b_5160 = null;
JsStrBuf f_5161 = null;
Tup ctr_5162 = default;
double ry_5163 = 0;
V jh_5157 = default;
V ti_5158 = default;
jh_5157 = (_argc5147 > 4 ? _rest5148[0] : V.Undef);
ti_5158 = (_argc5147 > 5 ? _rest5148[1] : V.Undef);
b_5160 = JsStrBuf.Local("");
f_5161 = JsStrBuf.Local("");
ctr_5162 = CallT(FP_5055, V.Undef, c_5122, Arr(cx_5123, y_5153, cz_5125));
ry_5163 = System.Math.Abs((ToNum(CallT(FP_5055, V.Undef, c_5122, Arr(cx_5123, y_5153, Add(cz_5125, r_5154))).Get(1)) - ToNum(ctr_5162.Get(1))));
@base_5136.S("<ellipse cx=\"").V(Call(f1_16, V.Undef, ctr_5162.Get(0))).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(ctr_5162.Get(1), ((V)((0.5 * ToNum(k_5131))))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(Add(r_5154, ((V)(1.6)))) * ToNum(k_5131)))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((((ry_5163 * ToNum(Add(r_5154, ((V)(1.6))))) / ToNum(r_5154)) + (0.5 * ToNum(k_5131))))))).S("\" fill=\"#6a4a14\"/><ellipse cx=\"").V(Call(f1_16, V.Undef, ctr_5162.Get(0))).S("\" cy=\"").V(Call(f1_16, V.Undef, ctr_5162.Get(1))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(Add(r_5154, ((V)(1.6)))) * ToNum(k_5131)))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)(((ry_5163 * ToNum(Add(r_5154, ((V)(1.6))))) / ToNum(r_5154)))))).S("\" fill=\"url(#k74b)\"/><ellipse cx=\"").V(Call(f1_16, V.Undef, ctr_5162.Get(0))).S("\" cy=\"").V(Call(f1_16, V.Undef, ctr_5162.Get(1))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((ToNum(Add(r_5154, ((V)(1.2)))) * ToNum(k_5131)))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)(((ry_5163 * ToNum(Add(r_5154, ((V)(1.2))))) / ToNum(r_5154)))))).S("\" fill=\"none\" stroke=\"#fff2c0\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(k_5131)))))).S("\" opacity=\"0.7\"/>");
{
double i_5164 = 0;
i_5164 = 0D;
while (true) {
if (!(Lt(((V)(i_5164)), n_5155))) break;
V pos_5166 = default;
V fr_5167 = default;
V col_5168 = default;
double hh_5169 = 0;
double rx_5170 = 0;
double ry2_5171 = 0;
V J_5172 = default;
V mv_5173 = default;
V op_5174 = default;
pos_5166 = Arr();
fr_5167 = Arr();
{
double j_5175 = 0;
j_5175 = 0D;
while (true) {
if (!((j_5175 <= NK_5130))) break;
V a_5177 = default;
Tup q_5178 = default;
a_5177 = Add(ph_5127, ((V)(((2D * PI_11) * ((i_5164 / ToNum(n_5155)) + (j_5175 / NK_5130))))));
q_5178 = CallT(FP_5055, V.Undef, c_5122, Arr(Add(cx_5123, ((V)((FdLibm.Sin(ToNum(a_5177)) * ToNum(r_5154))))), y_5153, Add(cz_5125, ((V)((FdLibm.Cos(ToNum(a_5177)) * ToNum(r_5154)))))));
InvokeC(pos_5166, "push", ref _ic[809], ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, q_5178.Get(0))).S(" ").V(Call(f1_16, V.Undef, q_5178.Get(1))).End())));
InvokeC(fr_5167, "push", ref _ic[810], ((V)((Gt(q_5178.Get(1), ctr_5162.Get(1)) ? 1D : 0D))));
j_5175++;
}
}
col_5168 = GetIdx(cols_5128, ((i_5164 + (ToNum(ti_5158) * 3D)) % ToNum(GetC(cols_5128, "length", ref _ic[811]))));
hh_5169 = (ToNum(jh_5157) * Hypot(ToNum(vy_5132.Get(0)), ToNum(vy_5132.Get(1))));
rx_5170 = (ToNum(jr_5156) * ToNum(k_5131));
ry2_5171 = Max(0.3, ((ry_5163 * ToNum(jr_5156)) / ToNum(r_5154)));
J_5172 = ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((-rx_5170))))).S(" 0V").V(Call(f1_16, V.Undef, ((V)((-hh_5169))))).S("H").V(Call(f1_16, V.Undef, ((V)(rx_5170)))).S("V0A").V(Call(f1_16, V.Undef, ((V)(rx_5170)))).S(" ").V(Call(f1_16, V.Undef, ((V)(ry2_5171)))).S(" 0 0 1 ").V(Call(f1_16, V.Undef, ((V)((-rx_5170))))).S(" 0Z\" fill=\"").V(col_5168).S("\"/><path d=\"M").V(Call(f1_16, V.Undef, ((V)((-rx_5170))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-hh_5169) * 0.82))))).S("V").V(Call(f1_16, V.Undef, ((V)((-hh_5169))))).S("H").V(Call(f1_16, V.Undef, ((V)(rx_5170)))).S("V").V(Call(f1_16, V.Undef, ((V)(((-hh_5169) * 0.82))))).S("Z\" fill=\"#f4f4ee\" opacity=\"0.5\"/>").S("<rect x=\"").V(Call(f1_16, V.Undef, ((V)((-rx_5170))))).S("\" y=\"").V(Call(f1_16, V.Undef, ((V)(((-hh_5169) * 0.6))))).S("\" width=\"").V(Call(f1_16, V.Undef, ((V)((2D * rx_5170))))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((hh_5169 * 0.28))))).S("\" fill=\"#f6efdc\"/><path d=\"M").V(Call(f1_16, V.Undef, ((V)(((-rx_5170) * 0.6))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-hh_5169) * 0.47))))).S("h").V(Call(f1_16, V.Undef, ((V)((rx_5170 * 1.2))))).S("\" stroke=\"#5a4020\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.18 * ToNum(k_5131)))))).S("\"/>").S("<ellipse cy=\"").V(Call(f1_16, V.Undef, ((V)((-hh_5169))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((rx_5170 * 1.05))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((ry2_5171 * 1.05))))).S("\" fill=\"url(#k74b)\"/><rect x=\"").V(Call(f1_16, V.Undef, ((V)(((-rx_5170) * 1.05))))).S("\" y=\"").V(Call(f1_16, V.Undef, ((V)(((-hh_5169) - (0.9 * ToNum(k_5131))))))).S("\" width=\"").V(Call(f1_16, V.Undef, ((V)((rx_5170 * 2.1))))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((0.9 * ToNum(k_5131)))))).S("\" fill=\"url(#k74v)\"/><ellipse cy=\"").V(Call(f1_16, V.Undef, ((V)(((-hh_5169) - (0.9 * ToNum(k_5131))))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((rx_5170 * 1.05))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((ry2_5171 * 1.05))))).S("\" fill=\"#e8c46a\"/>").S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(((-rx_5170) * 0.6))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-hh_5169) * 0.1))))).S("V").V(Call(f1_16, V.Undef, ((V)(((-hh_5169) * 0.78))))).S("\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_5131)))))).S("\" opacity=\"0.55\"/>").End()));
mv_5173 = ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"").V(InvokeC(pos_5166, "join", ref _ic[812], ((V)(";")))).S("\" dur=\"").V(T_5126).S("s\"").V(Call(KT_5057, V.Undef, ((V)(NK_5130)))).S(" repeatCount=\"indefinite\"/>").End()));
op_5174 = Fn((V _arrowThis5186, int _argc5179, V v_5185, V _a5182, V _a5183, V _a5184, V[] _rest5180) => {
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"opacity\" values=\"").V(InvokeC(InvokeC(fr_5167, "map", ref _ic[813], Fn((V _arrowThis5194, int _argc5187, V x_5193, V _a5190, V _a5191, V _a5192, V[] _rest5188) => {
return ((V)((SEq(x_5193, v_5185) ? 1D : 0D)));
}, 1, "", true)), "join", ref _ic[814], ((V)(";")))).S("\" dur=\"").V(T_5126).S("s\"").V(Call(KT_5057, V.Undef, ((V)(NK_5130)))).S(" calcMode=\"discrete\" repeatCount=\"indefinite\"/>").End()));
}, 1, "", true);
b_5160.S("<g opacity=\"").N((Truthy(GetIdx(fr_5167, 0D)) ? 0D : 1D)).S("\">").V(Call(op_5174, V.Undef, ((V)(0D)))).S("<g>").V(mv_5173).V(J_5172).S("</g></g>");
f_5161.S("<g opacity=\"").V(GetIdx(fr_5167, 0D)).S("\">").V(Call(op_5174, V.Undef, ((V)(1D)))).S("<g>").V(mv_5173).V(J_5172).S("</g></g>");
i_5164++;
}
}
return new Tup(((V)(b_5160.Str)), ((V)(f_5161.Str)));
return default;
}, 6, "", true);
t1_5138 = Call(tier_5137, V.Undef, Add(y0_5124, ((V)(0.6))), ((V)(7.4)), ((V)(8D)), ((V)(1.5)), ((V)(4.4)), ((V)(0D)));
t2_5139 = Call(tier_5137, V.Undef, Add(y0_5124, ((V)(8.6))), ((V)(5.4)), ((V)(6D)), ((V)(1.3)), ((V)(3.8)), ((V)(1D)));
pa_5140 = CallT(FP_5055, V.Undef, c_5122, Arr(cx_5123, y0_5124, cz_5125));
pb_5141 = CallT(FP_5055, V.Undef, c_5122, Arr(cx_5123, Add(y0_5124, ((V)(15D))), cz_5125));
post_5142 = ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, pa_5140.Get(0))).S(" ").V(Call(f1_16, V.Undef, pa_5140.Get(1))).S("L").V(Call(f1_16, V.Undef, pb_5141.Get(0))).S(" ").V(Call(f1_16, V.Undef, pb_5141.Get(1))).S("\" stroke=\"#8a6420\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((1.3 * ToNum(k_5131)))))).S("\"/><path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(pa_5140.Get(0)) - (0.3 * ToNum(k_5131))))))).S(" ").V(Call(f1_16, V.Undef, pa_5140.Get(1))).S("L").V(Call(f1_16, V.Undef, ((V)((ToNum(pb_5141.Get(0)) - (0.3 * ToNum(k_5131))))))).S(" ").V(Call(f1_16, V.Undef, pb_5141.Get(1))).S("\" stroke=\"#fff0b8\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_5131)))))).S("\"/><circle cx=\"").V(Call(f1_16, V.Undef, pb_5141.Get(0))).S("\" cy=\"").V(Call(f1_16, V.Undef, pb_5141.Get(1))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((1.3 * ToNum(k_5131)))))).S("\" fill=\"url(#k74b)\"/>").End()));
b1_5143 = GetC(InvokeC(((V)(@base_5136.Str)), "split", ref _ic[815], ((V)("<ellipse"))), "length", ref _ic[816]);
_ = b1_5143;
bs_5144 = (InvokeC(((V)(@base_5136.Str)), "match", ref _ic[817], NewRegExp(RX0, "<ellipse[^>]*\\/>", "g")) is var _t5195 && Truthy(_t5195) ? _t5195 : Arr());
base1_5145 = InvokeC(InvokeC(bs_5144, "slice", ref _ic[818], ((V)(0D)), ((V)(3D))), "join", ref _ic[819], ((V)("")));
base2_5146 = InvokeC(InvokeC(bs_5144, "slice", ref _ic[820], ((V)(3D))), "join", ref _ic[821], ((V)("")));
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, C0_5133.Get(0))).S("\" cy=\"").V(Call(f1_16, V.Undef, Add(C0_5133.Get(1), ((V)((1D * ToNum(k_5131))))))).S("\" rx=\"").V(Call(f1_16, V.Undef, ((V)((10D * ToNum(k_5131)))))).S("\" ry=\"").V(Call(f1_16, V.Undef, ((V)((3D * ToNum(k_5131)))))).S("\" fill=\"#000000\" opacity=\"0.25\" filter=\"url(#k74f)\"/>").V(base1_5145).V(GetIdx(t1_5138, 0D)).V(InvokeC(post_5142, "replace", ref _ic[822], NewRegExp(RX1, "<circle[^>]*\\/>", ""), ((V)("")))).V(GetIdx(t1_5138, 1D)).V(base2_5146).V(GetIdx(t2_5139, 0D)).V(GetIdx(InvokeC(post_5142, "match", ref _ic[823], NewRegExp(RX1, "<circle[^>]*\\/>", "")), 0D)).V(GetIdx(t2_5139, 1D)).End()));
return default;
}, 7, "", true);
DEF74_5059 = ((V)("<linearGradient id=\"k74b\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0b8\"/><stop offset=\"0.45\" stop-color=\"#d8a848\"/><stop offset=\"1\" stop-color=\"#8a6420\"/></linearGradient><linearGradient id=\"k74v\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8a6420\"/><stop offset=\"0.4\" stop-color=\"#f6dc96\"/><stop offset=\"1\" stop-color=\"#9a7228\"/></linearGradient><filter id=\"k74f\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"1\"/></filter>"));
Set(N_70, "butler27", Fn((V _arrowThis5203, int _argc5196, V S_5202, V _a5199, V _a5200, V _a5201, V[] _rest5197) => {
V GR_5204 = default;
V GL_5205 = default;
V BR2_5206 = default;
V WAL_5207 = default;
V MB_5208 = default;
double W_5209 = 0;
double Dp_5210 = 0;
double WU_5211 = 0;
double DU_5212 = 0;
double ZU_5213 = 0;
double Y1_5214 = 0;
double HU_5215 = 0;
double ZF_5216 = 0;
V SH_5217 = default;
GR_5204 = ((V)("#2f4a3c"));
GL_5205 = Call(shade_10, V.Undef, GR_5204, ((V)(1.12)));
BR2_5206 = ((V)("#c99a3e"));
WAL_5207 = ((V)("#5a3820"));
MB_5208 = ((V)("#f2efe9"));
W_5209 = 100D;
Dp_5210 = 40D;
WU_5211 = 98D;
DU_5212 = 22D;
ZU_5213 = ((((-Dp_5210) / 2D) + (DU_5212 / 2D)) + 1D);
Y1_5214 = 46D;
HU_5215 = 84D;
ZF_5216 = (ZU_5213 + (DU_5212 / 2D));
SH_5217 = Arr(((V)(70D)), ((V)(94D)));
return NewObj(4).Put("w", ((V)(104D))).Put("d", ((V)(46D))).Put("build", Fn((V _arrowThis5224, int _argc5218, V _a5220, V _a5221, V _a5222, V _a5223, V[] _rest5219) => {
V o_5225 = default;
V on_5226 = default;
V R_5227 = default;
V LC_5228 = default;
V CT_5229 = default;
V vein_5230 = default;
V BS_5231 = default;
V TB_5232 = default;
V SB_5233 = default;
V BOT_5234 = default;
V can_5235 = default;
double yb_5236 = 0;
V RL_5237 = default;
o_5225 = Arr();
on_5226 = Call(glue_5051, V.Undef, o_5225);
R_5227 = Call(R0w_5052, V.Undef, ((V)("but27")));
InvokeC(o_5225, "push", ref _ic[824], Call(box_5039, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_5209 - 6D))), ((V)(4D)), ((V)((Dp_5210 - 6D))), ((V)("#1e2a22")), Call(PL_5047, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)));
LC_5228 = Call(box_5039, V.Undef, ((V)(0D)), ((V)(4D)), ((V)(0D)), ((V)(W_5209)), ((V)(39D)), ((V)(Dp_5210)), GR_5204, Call(PL_5047, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("shine", ((V)(1D))).V));
InvokeC(o_5225, "push", ref _ic[825], LC_5228);
Call(on_5226, V.Undef, LC_5228, Arr(Call(slabX_5043, V.Undef, ((V)(0D)), ((V)(4.6)), ((V)(((Dp_5210 / 2D) + 0.05))), ((V)((W_5209 - 2D))), ((V)(0.6)), ((V)(0.1)), BR2_5206, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(Arr(((V)((-33D))), ((V)(33D))), "forEach", ref _ic[826], Fn((V _arrowThis5245, int _argc5238, V x_5244, V _a5241, V _a5242, V _a5243, V[] _rest5239) => {
V DR_5246 = default;
DR_5246 = CallT(on_5226, V.Undef, LC_5228, Arr(Call(box_5039, V.Undef, x_5244, ((V)(7D)), ((V)(((Dp_5210 / 2D) + 0.45))), ((V)(32D)), ((V)(34D)), ((V)(0.8)), GR_5204, Call(PL_5047, V.Undef, NewObj(2).Put("r", ((V)(0.5))).Put("shine", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_5226, V.Undef, DR_5246, Arr(Call(box_5039, V.Undef, x_5244, ((V)(7D)), ((V)(((Dp_5210 / 2D) + 1.15))), ((V)(32D)), ((V)(3D)), ((V)(0.6)), GL_5205, Call(PL_5047, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(box_5039, V.Undef, x_5244, ((V)(38D)), ((V)(((Dp_5210 / 2D) + 1.15))), ((V)(32D)), ((V)(3D)), ((V)(0.6)), GL_5205, Call(PL_5047, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(box_5039, V.Undef, ((V)((ToNum(x_5244) - 14.5))), ((V)(10D)), ((V)(((Dp_5210 / 2D) + 1.15))), ((V)(3D)), ((V)(28D)), ((V)(0.6)), GL_5205, Call(PL_5047, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(box_5039, V.Undef, Add(x_5244, ((V)(14.5))), ((V)(10D)), ((V)(((Dp_5210 / 2D) + 1.15))), ((V)(3D)), ((V)(28D)), ((V)(0.6)), GL_5205, Call(PL_5047, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)), Call(box_5039, V.Undef, x_5244, ((V)(10D)), ((V)(((Dp_5210 / 2D) + 0.95))), ((V)(26D)), ((V)(28D)), ((V)(0.1)), Call(shade_10, V.Undef, GR_5204, ((V)(0.9))), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(box_5039, V.Undef, Add(x_5244, ((V)((LtN(x_5244, 0D) ? 11D : (-11D))))), ((V)(30D)), ((V)(((Dp_5210 / 2D) + 1.75))), ((V)(1D)), ((V)(6D)), ((V)(0.8)), BR2_5206, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0.3))).Put("shine", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)(8D)), ((V)(19.6)), ((V)(31.2))), "forEach", ref _ic[828], Fn((V _arrowThis5255, int _argc5247, V y_5253, V j_5254, V _a5251, V _a5252, V[] _rest5248) => {
return InvokeC(Arr(((V)((-8.4))), ((V)(8.4))), "forEach", ref _ic[827], Fn((V _arrowThis5263, int _argc5256, V x_5262, V _a5259, V _a5260, V _a5261, V[] _rest5257) => {
V DW_5264 = default;
DW_5264 = CallT(on_5226, V.Undef, LC_5228, Arr(Call(box_5039, V.Undef, x_5262, y_5253, ((V)(((Dp_5210 / 2D) + 0.45))), ((V)(16D)), ((V)(10.6)), ((V)(0.8)), GR_5204, Call(PL_5047, V.Undef, NewObj(2).Put("r", ((V)(0.5))).Put("shine", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_5226, V.Undef, DW_5264, Arr(Call(box_5039, V.Undef, x_5262, Add(y_5253, ((V)(6.4))), ((V)(((Dp_5210 / 2D) + 0.95))), ((V)(6D)), ((V)(2.6)), ((V)(0.2)), BR2_5206, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0.2))).Put("shine", ((V)(1D))).V)), Call(box_5039, V.Undef, x_5262, Add(y_5253, ((V)(6.8))), ((V)(((Dp_5210 / 2D) + 1.2))), ((V)(4.6)), ((V)(1.8)), ((V)(0.05)), ((V)("#f6efdc")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(slabX_5043, V.Undef, x_5262, Add(y_5253, ((V)(2.6))), ((V)(((Dp_5210 / 2D) + 1.4))), ((V)(6D)), ((V)(1.4)), ((V)(1D)), BR2_5206, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0.5))).Put("shine", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
}, 2, "", true));
CT_5229 = Call(box_5039, V.Undef, ((V)(0D)), ((V)(43D)), ((V)(0D)), ((V)((W_5209 + 4D))), ((V)(3D)), ((V)((Dp_5210 + 2D))), MB_5208, NewObj(3).Put("r", ((V)(0.8))).Put("mat", ((V)("cer"))).Put("shine", ((V)(1D))).V);
InvokeC(o_5225, "push", ref _ic[829], CT_5229);
vein_5230 = Arr();
InvokeC(Arr(Arr(((V)((-40D))), ((V)(3D)), ((V)(0.5)), ((V)(22D))), Arr(((V)((-6D))), ((V)((-8D))), ((V)((-0.3))), ((V)(30D))), Arr(((V)(20D)), ((V)(8D)), ((V)(0.7)), ((V)(18D))), Arr(((V)(36D)), ((V)((-4D))), ((V)((-0.6))), ((V)(20D)))), "forEach", ref _ic[831], Fn((V _arrowThis5280, int _argc5265, V _a5267, V _a5268, V _a5269, V _a5270, V[] _rest5266) => {
V x_5273 = default;
V z_5275 = default;
V yaw_5277 = default;
V L_5279 = default;
{ V _t5271 = ListOf(_a5267);
{ V _t5272 = GetIdx(_t5271, 0D);
x_5273 = _t5272; }
{ V _t5274 = GetIdx(_t5271, 1D);
z_5275 = _t5274; }
{ V _t5276 = GetIdx(_t5271, 2D);
yaw_5277 = _t5276; }
{ V _t5278 = GetIdx(_t5271, 3D);
L_5279 = _t5278; }
}
return InvokeC(vein_5230, "push", ref _ic[830], Call(box_5039, V.Undef, x_5273, ((V)(46.02)), z_5275, L_5279, ((V)(0.04)), ((V)(0.35)), ((V)("#b8b0a4")), NewObj(3).Put("r", ((V)(0D))).Put("yaw", yaw_5277).Put("noOut", ((V)(1D))).V), Call(box_5039, V.Undef, Add(x_5273, ((V)(4D))), ((V)(46.03)), Add(z_5275, ((V)(1.2))), ((V)((ToNum(L_5279) * 0.5))), ((V)(0.04)), ((V)(0.2)), ((V)("#c8a868")), NewObj(3).Put("r", ((V)(0D))).Put("yaw", Add(yaw_5277, ((V)(0.3)))).Put("noOut", ((V)(1D))).V));
}, 1, "", true));
Call(on_5226, V.Undef, CT_5229, InvokeC(vein_5230, "concat", ref _ic[832], Arr(Call(slabX_5043, V.Undef, ((V)(0D)), ((V)(44.2)), ((V)(((Dp_5210 / 2D) + 1.05))), ((V)((W_5209 + 2D))), ((V)(0.2)), ((V)(0.05)), ((V)("#c8c2b8")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V))));
InvokeC(o_5225, "push", ref _ic[833], Call(box_5039, V.Undef, ((V)(0D)), ((V)(Y1_5214)), ((V)(ZU_5213)), ((V)(WU_5211)), ((V)(2D)), ((V)(DU_5212)), GR_5204, Call(PL_5047, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V)));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[835], Fn((V _arrowThis5288, int _argc5281, V sg_5287, V _a5284, V _a5285, V _a5286, V[] _rest5282) => {
return InvokeC(o_5225, "push", ref _ic[834], Call(box_5039, V.Undef, ((V)((ToNum(sg_5287) * ((WU_5211 / 2D) - 2D)))), ((V)((Y1_5214 + 2D))), ((V)(ZU_5213)), ((V)(4D)), ((V)(HU_5215)), ((V)(DU_5212)), GR_5204, Call(PL_5047, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("shine", ((V)(1D))).V)));
}, 1, "", true));
BS_5231 = Call(slab_5042, V.Undef, ((V)(0D)), ((V)((Y1_5214 + 2D))), ((V)(((ZU_5213 - (DU_5212 / 2D)) + 1D))), ((V)((WU_5211 - 8D))), ((V)(HU_5215)), ((V)(2D)), ((V)("#24382e")), Call(PL_5047, V.Undef, NewObj(1).Put("r", ((V)(0D))).V));
InvokeC(o_5225, "push", ref _ic[836], BS_5231);
Call(on_5226, V.Undef, BS_5231, Arr(Call(slabX_5043, V.Undef, ((V)(0D)), ((V)((Y1_5214 + 9D))), ((V)(((ZU_5213 - (DU_5212 / 2D)) + 2.05))), ((V)((WU_5211 - 10D))), ((V)(0.5)), ((V)(0.1)), BR2_5206, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
TB_5232 = Call(box_5039, V.Undef, ((V)(0D)), ((V)(((Y1_5214 + 2D) + HU_5215))), ((V)(ZU_5213)), ((V)(WU_5211)), ((V)(4D)), ((V)(DU_5212)), GR_5204, Call(PL_5047, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V));
InvokeC(o_5225, "push", ref _ic[837], TB_5232);
InvokeC(o_5225, "push", ref _ic[838], Call(box_5039, V.Undef, ((V)(0D)), ((V)(((Y1_5214 + 6D) + HU_5215))), ((V)((ZU_5213 + 0.8))), ((V)((WU_5211 + 6D))), ((V)(2.6)), ((V)((DU_5212 + 3.6))), GR_5204, Call(PL_5047, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("shine", ((V)(1D))).V)), Call(box_5039, V.Undef, ((V)(0D)), ((V)(((Y1_5214 + 8.6) + HU_5215))), ((V)((ZU_5213 + 1.2))), ((V)((WU_5211 + 10D))), ((V)(3D)), ((V)((DU_5212 + 6D))), GL_5205, Call(PL_5047, V.Undef, NewObj(2).Put("r", ((V)(0.8))).Put("shine", ((V)(1D))).V)));
Call(on_5226, V.Undef, TB_5232, Arr(Call(slabX_5043, V.Undef, ((V)(0D)), ((V)(((Y1_5214 + 5.4) + HU_5215))), ((V)(((ZU_5213 + (DU_5212 / 2D)) + 0.05))), ((V)(WU_5211)), ((V)(0.5)), ((V)(0.1)), BR2_5206, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
SB_5233 = InvokeC(SH_5217, "map", ref _ic[840], Fn((V _arrowThis5296, int _argc5289, V y_5295, V _a5292, V _a5293, V _a5294, V[] _rest5290) => {
V Q_5297 = default;
Q_5297 = Call(box_5039, V.Undef, ((V)(0D)), y_5295, ((V)((ZU_5213 + 1D))), ((V)((WU_5211 - 8D))), ((V)(2.2)), ((V)((DU_5212 - 2D))), WAL_5207, Call(W__5045, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V));
InvokeC(o_5225, "push", ref _ic[839], Q_5297);
Call(on_5226, V.Undef, Q_5297, Arr(Call(slabX_5043, V.Undef, ((V)(0D)), ((V)((ToNum(y_5295) - 0.05))), ((V)(((ZU_5213 + (DU_5212 / 2D)) - 2.6))), ((V)((WU_5211 - 10D))), ((V)(0.3)), ((V)(0.8)), ((V)("#fff1c4")), Call(em_5048, V.Undef, NewObj(1).Put("r", ((V)(0D))).V)), Call(slabX_5043, V.Undef, ((V)(0D)), Add(y_5295, ((V)(0.4))), ((V)(((ZU_5213 + (DU_5212 / 2D)) + 0.05))), ((V)((WU_5211 - 8D))), ((V)(1.4)), ((V)(0.1)), BR2_5206, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return Q_5297;
return default;
}, 1, "", true));
BOT_5234 = InvokeC(o_5225, "find", ref _ic[845], Fn((V _arrowThis5305, int _argc5298, V q_5304, V _a5301, V _a5302, V _a5303, V[] _rest5299) => {
return (((SEq(GetC(q_5304, "col", ref _ic[841]), GR_5204) && (System.Math.Abs((ToNum(GetIdx(GetIdx(GetC(q_5304, "pts", ref _ic[842]), 0D), 1D)) - Y1_5214)) < 0.01)) ? V.True : V.False) is var _t5314 && !Truthy(_t5314) ? _t5314 : InvokeC(GetC(q_5304, "pts", ref _ic[843]), "some", ref _ic[844], Fn((V _arrowThis5313, int _argc5306, V p_5312, V _a5309, V _a5310, V _a5311, V[] _rest5307) => {
return ((System.Math.Abs((ToNum(GetIdx(p_5312, 1D)) - (Y1_5214 + 2D))) < 0.01) ? V.True : V.False);
}, 1, "", true)));
}, 1, "", true));
can_5235 = Fn((V _arrowThis5328, int _argc5315, V par_5321, V x_5322, V y_5323, V z_5324, V[] _rest5316) => {
V G_5329 = default;
V r_5325 = default;
V h_5326 = default;
V fill_5327 = default;
r_5325 = (_argc5315 > 4 ? _rest5316[0] : V.Undef);
h_5326 = (_argc5315 > 5 ? _rest5316[1] : V.Undef);
fill_5327 = (_argc5315 > 6 ? _rest5316[2] : V.Undef);
G_5329 = Call(cyl_5040, V.Undef, x_5322, y_5323, z_5324, r_5325, h_5326, fill_5327, NewObj(3).Put("n", ((V)(16D))).Put("mat", ((V)("cer"))).Put("shine", ((V)(1D))).V);
Call(on_5226, V.Undef, par_5321, Arr(G_5329));
Call(on_5226, V.Undef, G_5329, Arr(Call(cyl_5040, V.Undef, x_5322, Add(y_5323, h_5326), z_5324, ((V)((ToNum(r_5325) * 1.04))), ((V)(1.4)), WAL_5207, Call(W__5045, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(ball_5041, V.Undef, x_5322, Add(Add(y_5323, h_5326), ((V)(1.4))), z_5324, ((V)(0.7)), BR2_5206, Call(M__5046, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(8D))).Put("shine", ((V)(1D))).V)), Call(box_5039, V.Undef, x_5322, Add(y_5323, ((V)((ToNum(h_5326) * 0.42)))), Add(Add(z_5324, r_5325), ((V)(0.05))), ((V)((ToNum(r_5325) * 1.1))), ((V)((ToNum(h_5326) * 0.28))), ((V)(0.05)), ((V)("#f6efdc")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)));
return default;
}, 7, "", true);
InvokeC(Arr(Arr(((V)((-38D))), ((V)("#f2d48a")), ((V)(11D))), Arr(((V)((-29D))), ((V)("#f6f2e6")), ((V)(9D))), Arr(((V)((-20.4))), ((V)("#8a4a2a")), ((V)(10D))), Arr(((V)((-12D))), ((V)("#e0c890")), ((V)(8.6))), Arr(((V)(12D)), ((V)("#f2d48a")), ((V)(9.6))), Arr(((V)(20.4)), ((V)("#c86a3a")), ((V)(8D))), Arr(((V)(29D)), ((V)("#6a8a3a")), ((V)(10.4))), Arr(((V)(38D)), ((V)("#e8d8b0")), ((V)(9D)))), "forEach", ref _ic[846], Fn((V _arrowThis5344, int _argc5330, V _a5332, V i_5336, V _a5334, V _a5335, V[] _rest5331) => {
V x_5339 = default;
V col_5341 = default;
V h_5343 = default;
{ V _t5337 = ListOf(_a5332);
{ V _t5338 = GetIdx(_t5337, 0D);
x_5339 = _t5338; }
{ V _t5340 = GetIdx(_t5337, 1D);
col_5341 = _t5340; }
{ V _t5342 = GetIdx(_t5337, 2D);
h_5343 = _t5342; }
}
return Call(can_5235, V.Undef, GetIdx(SB_5233, 0D), x_5339, Add(GetIdx(SH_5217, 0D), ((V)(2.2))), ((V)(((ZU_5213 - 2D) + ((ToNum(i_5336) % 2D) * 3D)))), ((V)(3.2)), h_5343, col_5341);
}, 2, "", true));
InvokeC(Arr(Arr(((V)((-30D))), ((V)("#c87a4a")), ((V)(6.4)), ((V)(9D))), Arr(((V)((-14D))), ((V)("#b86a3a")), ((V)(5D)), ((V)(7D))), Arr(((V)(30D)), ((V)("#c87a4a")), ((V)(5.6)), ((V)(8D)))), "forEach", ref _ic[847], Fn((V _arrowThis5360, int _argc5345, V _a5347, V _a5348, V _a5349, V _a5350, V[] _rest5346) => {
V P_5361 = default;
V x_5353 = default;
V col_5355 = default;
V r_5357 = default;
V h_5359 = default;
{ V _t5351 = ListOf(_a5347);
{ V _t5352 = GetIdx(_t5351, 0D);
x_5353 = _t5352; }
{ V _t5354 = GetIdx(_t5351, 1D);
col_5355 = _t5354; }
{ V _t5356 = GetIdx(_t5351, 2D);
r_5357 = _t5356; }
{ V _t5358 = GetIdx(_t5351, 3D);
h_5359 = _t5358; }
}
P_5361 = Call(cyl_5040, V.Undef, x_5353, Add(GetIdx(SH_5217, 1D), ((V)(2.2))), ((V)(ZU_5213)), r_5357, h_5359, col_5355, Call(M__5046, V.Undef, NewObj(2).Put("n", ((V)(20D))).Put("shine", ((V)(1D))).V));
Call(on_5226, V.Undef, GetIdx(SB_5233, 1D), Arr(P_5361));
Call(on_5226, V.Undef, P_5361, Arr(Call(cyl_5040, V.Undef, x_5353, ((V)((ToNum(Add(Add(GetIdx(SH_5217, 1D), ((V)(2.2))), h_5359)) - 0.8))), ((V)(ZU_5213)), Add(r_5357, ((V)(0.3))), ((V)(0.8)), ((V)("#e8a070")), Call(M__5046, V.Undef, NewObj(1).Put("n", ((V)(20D))).V)), Call(rod_5049, V.Undef, Arr(((V)(((ToNum(x_5353) - ToNum(r_5357)) - 2.6))), ((V)((ToNum(Add(Add(GetIdx(SH_5217, 1D), ((V)(2.2))), h_5359)) - 2D))), ((V)(ZU_5213))), Arr(((V)((ToNum(x_5353) - ToNum(r_5357)))), ((V)((ToNum(Add(Add(GetIdx(SH_5217, 1D), ((V)(2.2))), h_5359)) - 2D))), ((V)(ZU_5213))), ((V)(0.5)), ((V)("#3a3a3a")), Call(M__5046, V.Undef, NewObj(1).Put("n", ((V)(6D))).V)), Call(rod_5049, V.Undef, Arr(Add(x_5353, r_5357), ((V)((ToNum(Add(Add(GetIdx(SH_5217, 1D), ((V)(2.2))), h_5359)) - 2D))), ((V)(ZU_5213))), Arr(Add(Add(x_5353, r_5357), ((V)(2.6))), ((V)((ToNum(Add(Add(GetIdx(SH_5217, 1D), ((V)(2.2))), h_5359)) - 2D))), ((V)(ZU_5213))), ((V)(0.5)), ((V)("#3a3a3a")), Call(M__5046, V.Undef, NewObj(1).Put("n", ((V)(6D))).V))));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)(0D)), ((V)("#7a2a2a")), ((V)(13D))), Arr(((V)(2.6)), ((V)("#2f4a6a")), ((V)(12D))), Arr(((V)(5D)), ((V)("#e8dcc0")), ((V)(13.4))), Arr(((V)(7.4)), ((V)("#3a5a3a")), ((V)(11.6))), Arr(((V)(9.8)), ((V)("#c89a3a")), ((V)(12.6)))), "forEach", ref _ic[848], Fn((V _arrowThis5375, int _argc5362, V _a5364, V _a5365, V _a5366, V _a5367, V[] _rest5363) => {
V B_5376 = default;
V dx_5370 = default;
V col_5372 = default;
V h_5374 = default;
{ V _t5368 = ListOf(_a5364);
{ V _t5369 = GetIdx(_t5368, 0D);
dx_5370 = _t5369; }
{ V _t5371 = GetIdx(_t5368, 1D);
col_5372 = _t5371; }
{ V _t5373 = GetIdx(_t5368, 2D);
h_5374 = _t5373; }
}
B_5376 = Call(box_5039, V.Undef, Add(((V)(4D)), dx_5370), Add(GetIdx(SH_5217, 1D), ((V)(2.2))), ((V)((ZU_5213 - 2D))), ((V)(2.2)), h_5374, ((V)(9D)), col_5372, Call(PL_5047, V.Undef, NewObj(1).Put("r", ((V)(0.3))).V));
Call(on_5226, V.Undef, GetIdx(SB_5233, 1D), Arr(B_5376));
Call(on_5226, V.Undef, B_5376, Arr(Call(box_5039, V.Undef, Add(((V)(4D)), dx_5370), Add(Add(GetIdx(SH_5217, 1D), ((V)(2.2))), ((V)((ToNum(h_5374) * 0.7)))), ((V)((ZU_5213 + 2.55))), ((V)(1.4)), ((V)(1D)), ((V)(0.05)), ((V)("#e8c870")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
yb_5236 = (Y1_5214 + 2D);
InvokeC(Arr(Arr(((V)((-36D))), ((V)("#3a5a2a")), ((V)(16D))), Arr(((V)((-31D))), ((V)("#4a2a3a")), ((V)(15D))), Arr(((V)((-26D))), ((V)("#3a5a2a")), ((V)(16.4)))), "forEach", ref _ic[849], Fn((V _arrowThis5390, int _argc5377, V _a5379, V _a5380, V _a5381, V _a5382, V[] _rest5378) => {
V B_5391 = default;
V x_5385 = default;
V col_5387 = default;
V h_5389 = default;
{ V _t5383 = ListOf(_a5379);
{ V _t5384 = GetIdx(_t5383, 0D);
x_5385 = _t5384; }
{ V _t5386 = GetIdx(_t5383, 1D);
col_5387 = _t5386; }
{ V _t5388 = GetIdx(_t5383, 2D);
h_5389 = _t5388; }
}
B_5391 = Call(cyl_5040, V.Undef, x_5385, ((V)(yb_5236)), ((V)((ZU_5213 - 1D))), ((V)(2D)), ((V)((ToNum(h_5389) * 0.65))), col_5387, NewObj(3).Put("n", ((V)(14D))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(h_5389) * 0.65))), ((V)(0D)), ((V)(1D))))).V);
Call(on_5226, V.Undef, BOT_5234, Arr(B_5391));
Call(on_5226, V.Undef, B_5391, Arr(Call(cyl_5040, V.Undef, x_5385, ((V)((yb_5236 + (ToNum(h_5389) * 0.65)))), ((V)((ZU_5213 - 1D))), ((V)(2D)), ((V)((ToNum(h_5389) * 0.35))), col_5387, NewObj(3).Put("n", ((V)(14D))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(h_5389) * 0.12))), ((V)(0D)), ((V)(0.45))), Arr(((V)((ToNum(h_5389) * 0.35))), ((V)(0D)), ((V)(0.4))))).V), Call(box_5039, V.Undef, x_5385, ((V)((yb_5236 + (ToNum(h_5389) * 0.3)))), ((V)((ZU_5213 + 1.05))), ((V)(2.6)), ((V)(3.6)), ((V)(0.05)), ((V)("#f2e8d0")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)));
return default;
}, 1, "", true));
Call(on_5226, V.Undef, BOT_5234, Arr(Call(cyl_5040, V.Undef, ((V)(30D)), ((V)(yb_5236)), ((V)((ZU_5213 - 1D))), ((V)(6D)), ((V)(11D)), ((V)("#e8e0cc")), NewObj(4).Put("n", ((V)(18D))).Put("mat", ((V)("cer"))).Put("shine", ((V)(1D))).Put("rg", Arr(Arr(((V)(0D)), ((V)(0D)), ((V)(0.8))), Arr(((V)(3D)), ((V)(0D)), ((V)(1D))), Arr(((V)(9D)), ((V)(0D)), ((V)(0.9))), Arr(((V)(11D)), ((V)(0D)), ((V)(0.7))))).V)));
{
V L_5392 = default;
L_5392 = GetIdx(o_5225, (ToNum(GetC(o_5225, "length", ref _ic[850])) - 1D));
Call(on_5226, V.Undef, L_5392, Arr(Call(cyl_5040, V.Undef, ((V)(30D)), ((V)((yb_5236 + 11D))), ((V)((ZU_5213 - 1D))), ((V)(4.4)), ((V)(1.2)), WAL_5207, Call(W__5045, V.Undef, NewObj(1).Put("n", ((V)(16D))).V)), Call(box_5039, V.Undef, ((V)(30D)), ((V)((yb_5236 + 5D))), ((V)((ZU_5213 + 5.05))), ((V)(6D)), ((V)(2.6)), ((V)(0.05)), ((V)("#2f4a3c")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V)));
}
RL_5237 = Call(rod_5049, V.Undef, Arr(((V)((-44D))), ((V)(60D)), ((V)(((ZU_5213 - (DU_5212 / 2D)) + 3.6)))), Arr(((V)(44D)), ((V)(60D)), ((V)(((ZU_5213 - (DU_5212 / 2D)) + 3.6)))), ((V)(0.6)), BR2_5206, Call(M__5046, V.Undef, NewObj(2).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).V));
Call(on_5226, V.Undef, BS_5231, Arr(RL_5237));
Call(on_5226, V.Undef, BS_5231, InvokeC(Arr(((V)((-40D))), ((V)(40D))), "map", ref _ic[851], Fn((V _arrowThis5400, int _argc5393, V x_5399, V _a5396, V _a5397, V _a5398, V[] _rest5394) => {
return Call(rod_5049, V.Undef, Arr(x_5399, ((V)(60D)), ((V)(((ZU_5213 - (DU_5212 / 2D)) + 2D)))), Arr(x_5399, ((V)(60D)), ((V)(((ZU_5213 - (DU_5212 / 2D)) + 3.6)))), ((V)(0.5)), BR2_5206, Call(M__5046, V.Undef, NewObj(1).Put("n", ((V)(6D))).V));
}, 1, "", true)));
InvokeC(Arr(((V)((-18D))), ((V)((-12D))), ((V)((-6D)))), "forEach", ref _ic[852], Fn((V _arrowThis5409, int _argc5401, V x_5407, V i_5408, V _a5405, V _a5406, V[] _rest5402) => {
return Call(on_5226, V.Undef, RL_5237, Arr(Call(rod_5049, V.Undef, Arr(x_5407, ((V)(59.4)), ((V)(((ZU_5213 - (DU_5212 / 2D)) + 3.6)))), Arr(x_5407, Add(((V)(49D)), i_5408), ((V)(((ZU_5213 - (DU_5212 / 2D)) + 3.6)))), ((V)(0.4)), ((V)("#c87a4a")), Call(M__5046, V.Undef, NewObj(2).Put("n", ((V)(6D))).Put("shine", ((V)(1D))).V)), Call(ball_5041, V.Undef, x_5407, Add(((V)(47.6)), i_5408), ((V)(((ZU_5213 - (DU_5212 / 2D)) + 3.6))), ((V)(1.6)), ((V)("#c87a4a")), Call(M__5046, V.Undef, NewObj(4).Put("k", ((V)(4D))).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).Put("sy", ((V)(0.6))).V))));
}, 2, "", true));
return o_5225;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis5417, int _argc5410, V c_5416, V _a5413, V _a5414, V _a5415, V[] _rest5411) => {
V f_5418 = default;
JsStrBuf g_5419 = null;
if (LtN(Call(face_5053, V.Undef, c_5416, ((V)(0D)), ((V)(1D))), 0.1)) {
return NewObj(0).V;
}
f_5418 = Add(Call(carousel_5058, V.Undef, c_5416, ((V)((-28D))), ((V)(46D)), ((V)(8D)), ((V)(30D)), ((V)(0D)), Arr(((V)("#c84a2a")), ((V)("#e8a030")), ((V)("#6a8a3a")), ((V)("#8a4a2a")), ((V)("#d8c070")), ((V)("#a83a2a")), ((V)("#4a6a2a")), ((V)("#e8c890")))), Call(carousel_5058, V.Undef, c_5416, ((V)(28D)), ((V)(46D)), ((V)(8D)), ((V)(36D)), ((V)(1.3)), Arr(((V)("#e8a030")), ((V)("#8a4a2a")), ((V)("#c84a2a")), ((V)("#4a6a2a")), ((V)("#d8c070")), ((V)("#6a3a2a")))));
g_5419 = new JsStrBuf("");
InvokeC(Arr(((V)((-24D))), ((V)(0D)), ((V)(24D))), "forEach", ref _ic[853], Fn((V _arrowThis5428, int _argc5420, V x_5426, V i_5427, V _a5424, V _a5425, V[] _rest5421) => {
return ((V)(g_5419.S("<path d=\"").V(Call(qd_5054, V.Undef, c_5416, Arr(Arr(((V)((ToNum(x_5426) - 12D))), ((V)((ToNum(GetIdx(SH_5217, 0D)) - 0.2))), ((V)((ZU_5213 + 6D)))), Arr(Add(x_5426, ((V)(12D))), ((V)((ToNum(GetIdx(SH_5217, 0D)) - 0.2))), ((V)((ZU_5213 + 6D)))), Arr(Add(x_5426, ((V)(18D))), ((V)((ToNum(GetIdx(SH_5217, 0D)) - 12D))), ((V)(ZF_5216))), Arr(((V)((ToNum(x_5426) - 18D))), ((V)((ToNum(GetIdx(SH_5217, 0D)) - 12D))), ((V)(ZF_5216)))))).S("\" fill=\"url(#k74L)\" opacity=\"0.2\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.14;0.26;0.14")), ((V)(9D)), Call(n4_17, V.Undef, ((V)(((-ToNum(i_5427)) * 2D)))), Call(SPL_15, V.Undef, ((V)(2D))))).S("</path>").Str));
}, 2, "", true));
return NewObj(2).Put("defs", ((V)(JsStrBuf.Begin().V(DEF74_5059).S("<linearGradient id=\"k74L\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff2c8\" stop-opacity=\"0.7\"/><stop offset=\"1\" stop-color=\"#fff2c8\" stop-opacity=\"0\"/></linearGradient>").End()))).Put("front", ((V)(JsStrBuf.Begin().S(g_5419.Str).V(f_5418).End()))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
Set(N_70, "patis27", Fn((V _arrowThis5436, int _argc5429, V S_5435, V _a5432, V _a5433, V _a5434, V[] _rest5430) => {
V CR_5437 = default;
V BR2_5438 = default;
V BZ_5439 = default;
V PK_5440 = default;
double W_5441 = 0;
double Dp_5442 = 0;
double YB_5443 = 0;
double SW_5444 = 0;
double HS_5445 = 0;
double HC_5446 = 0;
double ZS_5447 = 0;
double ZC_5448 = 0;
double XS_5449 = 0;
V VO_5450 = default;
V SO_5451 = default;
V sx_5452 = default;
V sOp_5453 = default;
CR_5437 = ((V)("#f4ead9"));
BR2_5438 = ((V)("#c99a3e"));
BZ_5439 = ((V)("#4e3a22"));
PK_5440 = ((V)("#f4b6c4"));
W_5441 = 104D;
Dp_5442 = 42D;
YB_5443 = 6D;
SW_5444 = 26D;
HS_5445 = 104D;
HC_5446 = 120D;
ZS_5447 = (Dp_5442 / 2D);
ZC_5448 = ((Dp_5442 / 2D) + 1.5);
XS_5449 = ((W_5441 / 2D) - (SW_5444 / 2D));
VO_5450 = NewObj(5).Put("x0", ((V)((-20D)))).Put("x1", ((V)(20D))).Put("y0", ((V)((YB_5443 + 28D)))).Put("yA", ((V)((YB_5443 + 84D)))).Put("r", ((V)(20D))).V;
SO_5451 = NewObj(3).Put("y0", ((V)((YB_5443 + 40D)))).Put("y1", ((V)(((YB_5443 + HS_5445) - 7D)))).Put("i", ((V)(3.2))).V;
sx_5452 = Fn((V _arrowThis5461, int _argc5454, V sg_5460, V _a5457, V _a5458, V _a5459, V[] _rest5455) => {
return ((V)((ToNum(sg_5460) * XS_5449)));
}, 1, "", true);
sOp_5453 = FnTup((V _arrowThis5469, int _argc5462, V sg_5468, V _a5465, V _a5466, V _a5467, V[] _rest5463) => {
return new Tup(Add(((V)((ToNum(Call(sx_5452, V.Undef, sg_5468)) - (SW_5444 / 2D)))), GetC(SO_5451, "i", ref _ic[854])), ((V)((ToNum(Add(Call(sx_5452, V.Undef, sg_5468), ((V)((SW_5444 / 2D))))) - ToNum(GetC(SO_5451, "i", ref _ic[855]))))));
}, 1, "", true);
return NewObj(4).Put("w", ((V)(108D))).Put("d", ((V)(46D))).Put("build", Fn((V _arrowThis5476, int _argc5470, V _a5472, V _a5473, V _a5474, V _a5475, V[] _rest5471) => {
V o_5477 = default;
V on_5478 = default;
V PLN_5479 = default;
V C_5480 = default;
V SU_5481 = default;
V CAP_5482 = default;
o_5477 = Arr();
on_5478 = Call(glue_5051, V.Undef, o_5477);
PLN_5479 = Call(box_5039, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)), ((V)((W_5441 - 2D))), ((V)(YB_5443)), ((V)((Dp_5442 - 2D))), BZ_5439, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("shine", ((V)(1D))).V));
InvokeC(o_5477, "push", ref _ic[856], PLN_5479);
Call(on_5478, V.Undef, PLN_5479, Arr(Call(slabX_5043, V.Undef, ((V)(0D)), ((V)(0.6)), ((V)(((Dp_5442 / 2D) - 0.95))), ((V)((W_5441 - 4D))), ((V)(0.5)), ((V)(0.1)), ((V)("#ffe2a0")), Call(em_5048, V.Undef, NewObj(1).Put("r", ((V)(0D))).V)), Call(slabX_5043, V.Undef, ((V)(0D)), ((V)((YB_5443 - 0.8))), ((V)(((Dp_5442 / 2D) - 0.95))), ((V)((W_5441 - 4D))), ((V)(0.4)), ((V)(0.1)), ((V)("#f2d58a")), Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
C_5480 = Call(box_5039, V.Undef, ((V)(0D)), ((V)(YB_5443)), ((V)(0D)), ((V)(52D)), ((V)(HC_5446)), ((V)((Dp_5442 + 3D))), CR_5437, Call(PL_5047, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("shine", ((V)(1D))).V));
InvokeC(o_5477, "push", ref _ic[857], C_5480);
SU_5481 = InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _ic[859], Fn((V _arrowThis5490, int _argc5483, V sg_5489, V _a5486, V _a5487, V _a5488, V[] _rest5484) => {
V B_5491 = default;
B_5491 = Call(box_5039, V.Undef, Call(sx_5452, V.Undef, sg_5489), ((V)(YB_5443)), ((V)(0D)), ((V)(SW_5444)), ((V)(HS_5445)), ((V)(Dp_5442)), CR_5437, Call(PL_5047, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("shine", ((V)(1D))).V));
InvokeC(o_5477, "push", ref _ic[858], B_5491);
return B_5491;
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[861], Fn((V _arrowThis5499, int _argc5492, V sg_5498, V _a5495, V _a5496, V _a5497, V[] _rest5493) => {
double x_5500 = 0;
x_5500 = (ToNum(sg_5498) * 39.5);
InvokeC(o_5477, "push", ref _ic[860], Call(box_5039, V.Undef, ((V)(x_5500)), ((V)((YB_5443 + HS_5445))), ((V)(0.5)), ((V)(27D)), ((V)(3D)), ((V)((Dp_5442 + 1D))), CR_5437, Call(PL_5047, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(box_5039, V.Undef, ((V)(x_5500)), ((V)(((YB_5443 + HS_5445) + 3D))), ((V)(0.5)), ((V)(27D)), ((V)(1.6)), ((V)((Dp_5442 + 2D))), BR2_5438, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("shine", ((V)(1D))).V)), Call(box_5039, V.Undef, ((V)(x_5500)), ((V)(((YB_5443 + HS_5445) + 4.6))), ((V)(0.5)), ((V)(27D)), ((V)(2.2)), ((V)((Dp_5442 + 3D))), CR_5437, Call(PL_5047, V.Undef, NewObj(2).Put("r", ((V)(0.6))).Put("shine", ((V)(1D))).V)));
return default;
}, 1, "", true));
InvokeC(o_5477, "push", ref _ic[862], Call(box_5039, V.Undef, ((V)(0D)), ((V)((YB_5443 + HC_5446))), ((V)(0D)), ((V)(56D)), ((V)(3D)), ((V)((Dp_5442 + 5D))), CR_5437, Call(PL_5047, V.Undef, NewObj(1).Put("r", ((V)(0.4))).V)), Call(box_5039, V.Undef, ((V)(0D)), ((V)(((YB_5443 + HC_5446) + 3D))), ((V)(0D)), ((V)(58D)), ((V)(1.8)), ((V)((Dp_5442 + 6D))), BR2_5438, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0.4))).Put("shine", ((V)(1D))).V)));
CAP_5482 = Call(box_5039, V.Undef, ((V)(0D)), ((V)(((YB_5443 + HC_5446) + 4.8))), ((V)(0D)), ((V)(60D)), ((V)(2.6)), ((V)((Dp_5442 + 7D))), CR_5437, Call(PL_5047, V.Undef, NewObj(2).Put("r", ((V)(0.8))).Put("shine", ((V)(1D))).V));
InvokeC(o_5477, "push", ref _ic[863], CAP_5482);
Call(on_5478, V.Undef, CAP_5482, Arr(Call(cyl_5040, V.Undef, ((V)(0D)), ((V)(((YB_5443 + HC_5446) + 7.4))), ((V)(0D)), ((V)(3.2)), ((V)(1.2)), BR2_5438, Call(M__5046, V.Undef, NewObj(2).Put("n", ((V)(16D))).Put("shine", ((V)(1D))).V)), Call(ball_5041, V.Undef, ((V)(0D)), ((V)(((YB_5443 + HC_5446) + 10.4))), ((V)(0D)), ((V)(2.4)), BR2_5438, Call(M__5046, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(12D))).Put("shine", ((V)(1D))).V)), Call(ball_5041, V.Undef, ((V)(0D)), ((V)(((YB_5443 + HC_5446) + 13.4))), ((V)(0D)), ((V)(1.1)), ((V)("#d8283a")), Call(M__5046, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).V))));
Call(on_5478, V.Undef, C_5480, InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _ic[864], Fn((V _arrowThis5508, int _argc5501, V sg_5507, V _a5504, V _a5505, V _a5506, V[] _rest5502) => {
return Call(box_5039, V.Undef, ((V)((ToNum(sg_5507) * 24.4))), ((V)((YB_5443 + 2D))), ((V)((ZC_5448 + 0.4))), ((V)(1.6)), ((V)((HC_5446 - 4D))), ((V)(0.8)), BR2_5438, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0.2))).Put("shine", ((V)(1D))).V));
}, 1, "", true)), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[865], Fn((V _arrowThis5516, int _argc5509, V sg_5515, V _a5512, V _a5513, V _a5514, V[] _rest5510) => {
double x_5517 = 0;
V DW_5518 = default;
x_5517 = (ToNum(sg_5515) * 11.6);
DW_5518 = CallT(on_5478, V.Undef, C_5480, Arr(Call(box_5039, V.Undef, ((V)(x_5517)), ((V)((YB_5443 + 4D))), ((V)((ZC_5448 + 0.45))), ((V)(21D)), ((V)(19D)), ((V)(0.9)), CR_5437, Call(PL_5047, V.Undef, NewObj(2).Put("r", ((V)(0.5))).Put("shine", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_5478, V.Undef, DW_5518, Arr(Call(box_5039, V.Undef, ((V)(x_5517)), ((V)((YB_5443 + 16.4))), ((V)((ZC_5448 + 1.05))), ((V)(8D)), ((V)(2.8)), ((V)(0.3)), BR2_5438, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0.2))).Put("shine", ((V)(1D))).V)), Call(box_5039, V.Undef, ((V)(x_5517)), ((V)((YB_5443 + 16.75))), ((V)((ZC_5448 + 1.25))), ((V)(6.6)), ((V)(2.1)), ((V)(0.05)), ((V)("#fff6ea")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(slabX_5043, V.Undef, ((V)(x_5517)), ((V)((YB_5443 + 8.6))), ((V)((ZC_5448 + 1.6))), ((V)(7.4)), ((V)(1.5)), ((V)(1.1)), BR2_5438, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0.5))).Put("shine", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
InvokeC(SU_5481, "forEach", ref _ic[869], Fn((V _arrowThis5527, int _argc5519, V B_5525, V j_5526, V _a5523, V _a5524, V[] _rest5520) => {
double sg_5528 = 0;
V x_5529 = default;
V x0_5530 = default;
V x1_5531 = default;
V y0_5532 = default;
V y1_5533 = default;
double z_5534 = 0;
double b_5535 = 0;
sg_5528 = (Truthy(j_5526) ? 1D : (-1D));
x_5529 = Call(sx_5452, V.Undef, ((V)(sg_5528)));
{ Tup _t5536 = CallT(sOp_5453, V.Undef, ((V)(sg_5528))).Listed();
x0_5530 = _t5536.Get(0);
x1_5531 = _t5536.Get(1);
}
y0_5532 = GetC(SO_5451, "y0", ref _ic[866]);
y1_5533 = GetC(SO_5451, "y1", ref _ic[867]);
z_5534 = (ZS_5447 + 0.05);
b_5535 = 0.8;
Call(on_5478, V.Undef, B_5525, Arr(Call(slabX_5043, V.Undef, x_5529, y1_5533, ((V)(z_5534)), ((V)(((ToNum(x1_5531) - ToNum(x0_5530)) + (2D * b_5535)))), ((V)(b_5535)), ((V)(0.3)), BR2_5438, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("shine", ((V)(1D))).V)), Call(slabX_5043, V.Undef, x_5529, ((V)((ToNum(y0_5532) - b_5535))), ((V)(z_5534)), ((V)(((ToNum(x1_5531) - ToNum(x0_5530)) + (2D * b_5535)))), ((V)(b_5535)), ((V)(0.3)), BR2_5438, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("shine", ((V)(1D))).V)), Call(box_5039, V.Undef, ((V)((ToNum(x0_5530) - (b_5535 / 2D)))), y0_5532, ((V)((z_5534 + 0.15))), ((V)(b_5535)), ((V)((ToNum(y1_5533) - ToNum(y0_5532)))), ((V)(0.3)), BR2_5438, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("shine", ((V)(1D))).V)), Call(box_5039, V.Undef, Add(x1_5531, ((V)((b_5535 / 2D)))), y0_5532, ((V)((z_5534 + 0.15))), ((V)(b_5535)), ((V)((ToNum(y1_5533) - ToNum(y0_5532)))), ((V)(0.3)), BR2_5438, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0D))).Put("shine", ((V)(1D))).V)), Call(ball_5041, V.Undef, ((sg_5528 < 0D) ? Add(x1_5531, ((V)(1.7))) : ((V)((ToNum(x0_5530) - 1.7)))), ((V)((ToNum(Add(y0_5532, y1_5533)) / 2D))), ((V)((ZS_5447 + 0.8))), ((V)(0.85)), BR2_5438, Call(M__5046, V.Undef, NewObj(3).Put("k", ((V)(3D))).Put("n", ((V)(10D))).Put("shine", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
InvokeC(Arr(((V)((YB_5443 + 3D))), ((V)((YB_5443 + 14.6))), ((V)((YB_5443 + 26.2)))), "forEach", ref _ic[868], Fn((V _arrowThis5544, int _argc5537, V y_5543, V _a5540, V _a5541, V _a5542, V[] _rest5538) => {
V DW_5545 = default;
DW_5545 = CallT(on_5478, V.Undef, B_5525, Arr(Call(box_5039, V.Undef, x_5529, y_5543, ((V)((ZS_5447 + 0.45))), ((V)(21D)), ((V)(10.6)), ((V)(0.9)), CR_5437, Call(PL_5047, V.Undef, NewObj(2).Put("r", ((V)(0.5))).Put("shine", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(0);
Call(on_5478, V.Undef, DW_5545, Arr(Call(box_5039, V.Undef, x_5529, Add(y_5543, ((V)(6.6))), ((V)((ZS_5447 + 1.05))), ((V)(8D)), ((V)(2.6)), ((V)(0.3)), BR2_5438, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0.2))).Put("shine", ((V)(1D))).V)), Call(box_5039, V.Undef, x_5529, Add(y_5543, ((V)(6.9))), ((V)((ZS_5447 + 1.25))), ((V)(6.6)), ((V)(2D)), ((V)(0.05)), ((V)("#fff6ea")), NewObj(2).Put("r", ((V)(0D))).Put("noOut", ((V)(1D))).V), Call(slabX_5043, V.Undef, x_5529, Add(y_5543, ((V)(2.4))), ((V)((ZS_5447 + 1.6))), ((V)(6.6)), ((V)(1.4)), ((V)(1.1)), BR2_5438, Call(M__5046, V.Undef, NewObj(2).Put("r", ((V)(0.5))).Put("shine", ((V)(1D))).V))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
return default;
}, 1, "", true));
return default;
}, 2, "", true));
return o_5477;
return default;
}, 0, "build", true)).Put("fx", Fn((V _arrowThis5553, int _argc5546, V c_5552, V _a5549, V _a5550, V _a5551, V[] _rest5547) => {
V f0_5554 = default;
V id_5555 = default;
V k_5556 = default;
Tup vy_5557 = default;
double hv_5558 = 0;
double eyS_5559 = 0;
V R_5560 = default;
JsStrBuf defs_5561 = null;
V P2_5562 = default;
V poly_5563 = default;
V RG_5564 = default;
V CY_5565 = default;
V el_5566 = default;
V el2_5567 = default;
V rc_5568 = default;
V shd_5569 = default;
V tw_5570 = default;
V walls_5571 = default;
V FR_5572 = default;
V WR_5573 = default;
V SPR_5574 = default;
V cup_5575 = default;
V MC_5576 = default;
V mac_5577 = default;
V CK_5578 = default;
V cake_5579 = default;
V GB_5580 = default;
V MS_5581 = default;
V jar_5582 = default;
V stand_5583 = default;
JsStrBuf @out_5584 = null;
V txt_5585 = default;
f0_5554 = Call(face_5053, V.Undef, c_5552, ((V)(0D)), ((V)(1D)));
if (LtN(f0_5554, 0.12)) {
return NewObj(0).V;
}
id_5555 = ((V)(JsStrBuf.Begin().S("k94").N(Round((ToNum(InvokeC(G("Math"), "random", ref _ic[870])) * 1000000D))).End()));
k_5556 = GetC(c_5552, "k", ref _ic[871]);
vy_5557 = CallT(vY_5056, V.Undef, c_5552);
hv_5558 = Hypot(ToNum(vy_5557.Get(0)), ToNum(vy_5557.Get(1)));
eyS_5559 = System.Math.Abs((ToNum(CallT(FP_5055, V.Undef, c_5552, Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))).Get(1)) - ToNum(CallT(FP_5055, V.Undef, c_5552, Arr(((V)(0D)), ((V)(0D)), ((V)(0D)))).Get(1))));
R_5560 = Call(rng_13, V.Undef, ((V)("patis27")));
defs_5561 = new JsStrBuf(JsStrBuf.Begin().V(DEF74_5059).S("<linearGradient id=\"").V(id_5555).S("y\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.4\"/><stop offset=\"0.35\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.7\" stop-color=\"#000000\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#3a1a10\" stop-opacity=\"0.3\"/></linearGradient>").S("<radialGradient id=\"").V(id_5555).S("r\" cx=\"35%\" cy=\"30%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.55\"/><stop offset=\"0.45\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#3a1a10\" stop-opacity=\"0.3\"/></radialGradient>").S("<linearGradient id=\"").V(id_5555).S("w\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fbe4e6\"/><stop offset=\"1\" stop-color=\"#f0c0ca\"/></linearGradient>").S("<radialGradient id=\"").V(id_5555).S("g\" cx=\"50%\" cy=\"10%\" r=\"85%\"><stop offset=\"0\" stop-color=\"#fff6dc\" stop-opacity=\"0.8\"/><stop offset=\"1\" stop-color=\"#ffd8c8\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"").V(id_5555).S("a\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.28\"/><stop offset=\"1\" stop-color=\"#5a2030\" stop-opacity=\"0.2\"/></linearGradient>").S("<filter id=\"").V(id_5555).S("f\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.9\"/></filter>").End());
P2_5562 = Fn((V _arrowThis5593, int _argc5586, V P_5592, V _a5589, V _a5590, V _a5591, V[] _rest5587) => {
Tup q_5594 = default;
q_5594 = CallT(FP_5055, V.Undef, c_5552, P_5592);
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, q_5594.Get(0))).S(" ").V(Call(f1_16, V.Undef, q_5594.Get(1))).End()));
return default;
}, 1, "", true);
poly_5563 = Fn((V _arrowThis5602, int _argc5595, V Ps_5601, V _a5598, V _a5599, V _a5600, V[] _rest5596) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Ps_5601, "map", ref _ic[872], P2_5562), "join", ref _ic[873], ((V)("L")))).S("Z").End()));
}, 1, "", true);
RG_5564 = ((V)(JsStrBuf.Begin().S("url(#").V(id_5555).S("r)").End()));
CY_5565 = ((V)(JsStrBuf.Begin().S("url(#").V(id_5555).S("y)").End()));
el_5566 = Fn((V _arrowThis5615, int _argc5603, V cx_5609, V cy_5610, V rx_5611, V ry_5612, V[] _rest5604) => {
V fill_5613 = default;
V ex_5614 = default;
fill_5613 = (_argc5603 > 4 ? _rest5604[0] : V.Undef);
ex_5614 = (_argc5603 > 5 ? _rest5604[1] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<ellipse cx=\"").V(Call(f1_16, V.Undef, cx_5609)).S("\" cy=\"").V(Call(f1_16, V.Undef, cy_5610)).S("\" rx=\"").V(Call(f1_16, V.Undef, rx_5611)).S("\" ry=\"").V(Call(f1_16, V.Undef, ry_5612)).S("\" fill=\"").V(fill_5613).S("\"").V((ex_5614 is var _t5616 && Truthy(_t5616) ? _t5616 : ((V)("")))).S("/>").End()));
}, 6, "", true);
el2_5567 = Fn((V _arrowThis5628, int _argc5617, V cx_5623, V cy_5624, V rx_5625, V ry_5626, V[] _rest5618) => {
V fill_5627 = default;
fill_5627 = (_argc5617 > 4 ? _rest5618[0] : V.Undef);
return Add(Call(el_5566, V.Undef, cx_5623, cy_5624, rx_5625, ry_5626, fill_5627), Call(el_5566, V.Undef, cx_5623, cy_5624, rx_5625, ry_5626, RG_5564));
}, 5, "", true);
rc_5568 = Fn((V _arrowThis5642, int _argc5629, V x_5635, V y_5636, V w_5637, V h_5638, V[] _rest5630) => {
V rr_5639 = default;
V fill_5640 = default;
V ex_5641 = default;
rr_5639 = (_argc5629 > 4 ? _rest5630[0] : V.Undef);
fill_5640 = (_argc5629 > 5 ? _rest5630[1] : V.Undef);
ex_5641 = (_argc5629 > 6 ? _rest5630[2] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_16, V.Undef, x_5635)).S("\" y=\"").V(Call(f1_16, V.Undef, y_5636)).S("\" width=\"").V(Call(f1_16, V.Undef, w_5637)).S("\" height=\"").V(Call(f1_16, V.Undef, h_5638)).S("\" rx=\"").V(Call(f1_16, V.Undef, rr_5639)).S("\" fill=\"").V(fill_5640).S("\"").V((ex_5641 is var _t5643 && Truthy(_t5643) ? _t5643 : ((V)("")))).S("/>").End()));
}, 7, "", true);
shd_5569 = Fn((V _arrowThis5651, int _argc5644, V r_5650, V _a5647, V _a5648, V _a5649, V[] _rest5645) => {
return Call(el_5566, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((ToNum(r_5650) * ToNum(k_5556)))), ((V)((ToNum(r_5650) * eyS_5559))), ((V)("#5a2a1a")), ((V)(" opacity=\"0.18\"")));
}, 1, "", true);
tw_5570 = Fn((V _arrowThis5662, int _argc5652, V q_5658, V sz_5659, V dur_5660, V beg_5661, V[] _rest5653) => {
double z_5663 = 0;
double h_5664 = 0;
z_5663 = (ToNum(sz_5659) * ToNum(k_5556));
h_5664 = (z_5663 * 0.25);
return ((V)(JsStrBuf.Begin().S("<path transform=\"translate(").V(Call(f1_16, V.Undef, GetIdx(q_5658, 0D))).S(" ").V(Call(f1_16, V.Undef, GetIdx(q_5658, 1D))).S(")\" d=\"M0 ").V(Call(f1_16, V.Undef, ((V)((-z_5663))))).S("L").V(Call(f1_16, V.Undef, ((V)(h_5664)))).S(" ").V(Call(f1_16, V.Undef, ((V)((-h_5664))))).S("L").V(Call(f1_16, V.Undef, ((V)(z_5663)))).S(" 0L").V(Call(f1_16, V.Undef, ((V)(h_5664)))).S(" ").V(Call(f1_16, V.Undef, ((V)(h_5664)))).S("L0 ").V(Call(f1_16, V.Undef, ((V)(z_5663)))).S("L").V(Call(f1_16, V.Undef, ((V)((-h_5664))))).S(" ").V(Call(f1_16, V.Undef, ((V)(h_5664)))).S("L").V(Call(f1_16, V.Undef, ((V)((-z_5663))))).S(" 0L").V(Call(f1_16, V.Undef, ((V)((-h_5664))))).S(" ").V(Call(f1_16, V.Undef, ((V)((-h_5664))))).S("Z\" fill=\"#ffffff\" opacity=\"0\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0;0.95;0")), dur_5660, Call(n4_17, V.Undef, beg_5661), Call(SPL_15, V.Undef, ((V)(2D))))).S("</path>").End()));
return default;
}, 4, "", true);
walls_5571 = Fn((V _arrowThis5678, int _argc5665, V x0_5671, V x1_5672, V y0_5673, V y1_5674, V[] _rest5666) => {
JsStrBuf w_5679 = null;
V za_5675 = default;
V zb2_5676 = default;
V col_5677 = default;
za_5675 = (_argc5665 > 4 ? _rest5666[0] : V.Undef);
zb2_5676 = (_argc5665 > 5 ? _rest5666[1] : V.Undef);
col_5677 = (_argc5665 > 6 ? _rest5666[2] : V.Undef);
w_5679 = JsStrBuf.Local("");
if (GtN(Call(face_5053, V.Undef, c_5552, ((V)(1D)), ((V)(0D))), 0D)) {
w_5679.S("<path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(x0_5671, y1_5674, za_5675), Arr(x0_5671, y1_5674, zb2_5676), Arr(x0_5671, y0_5673, zb2_5676), Arr(x0_5671, y0_5673, za_5675)))).S("\" fill=\"").V(Call(shade_10, V.Undef, col_5677, ((V)(0.8)))).S("\"/>");
}
if (GtN(Call(face_5053, V.Undef, c_5552, ((V)((-1D))), ((V)(0D))), 0D)) {
w_5679.S("<path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(x1_5672, y1_5674, za_5675), Arr(x1_5672, y1_5674, zb2_5676), Arr(x1_5672, y0_5673, zb2_5676), Arr(x1_5672, y0_5673, za_5675)))).S("\" fill=\"").V(Call(shade_10, V.Undef, col_5677, ((V)(0.92)))).S("\"/>");
}
return ((V)(JsStrBuf.Begin().S(w_5679.Str).S("<path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(x0_5671, y0_5673, za_5675), Arr(x1_5672, y0_5673, za_5675), Arr(x1_5672, y0_5673, zb2_5676), Arr(x0_5671, y0_5673, zb2_5676)))).S("\" fill=\"").V(Call(shade_10, V.Undef, col_5677, ((V)(1.04)))).S("\"/>").End()));
return default;
}, 7, "", true);
FR_5572 = Arr(((V)("#f8bccb")), ((V)("#c4ead6")), ((V)("#dccaf2")), ((V)("#fff2d4")), ((V)("#9a5e3e")), ((V)("#ffd2ac")));
WR_5573 = Arr(((V)("#f08aa0")), ((V)("#7cc8a8")), ((V)("#b49ae0")), ((V)("#e8c070")));
SPR_5574 = Arr(((V)("#f04a5a")), ((V)("#4ab0f0")), ((V)("#f6c040")), ((V)("#7cd07a")), ((V)("#ffffff")));
cup_5575 = Fn((V _arrowThis5687, int _argc5680, V i_5686, V _a5683, V _a5684, V _a5685, V[] _rest5681) => {
double h_5688 = 0;
double b_5689 = 0;
double t_5690 = 0;
V w_5691 = default;
V f_5692 = default;
V wp_5693 = default;
JsStrBuf s_5694 = null;
h_5688 = (3.4 * hv_5558);
b_5689 = (1.9 * ToNum(k_5556));
t_5690 = (2.5 * ToNum(k_5556));
w_5691 = GetIdx(WR_5573, (ToNum(i_5686) % 4D));
f_5692 = GetIdx(FR_5572, (ToNum(i_5686) % 6D));
wp_5693 = ((V)(JsStrBuf.Begin().S("M").V(Call(f1_16, V.Undef, ((V)((-b_5689))))).S(" 0L").V(Call(f1_16, V.Undef, ((V)((-t_5690))))).S(" ").V(Call(f1_16, V.Undef, ((V)((-h_5688))))).S("H").V(Call(f1_16, V.Undef, ((V)(t_5690)))).S("L").V(Call(f1_16, V.Undef, ((V)(b_5689)))).S(" 0Z").End()));
s_5694 = JsStrBuf.Local(JsStrBuf.Begin().V(Call(shd_5569, V.Undef, ((V)(2.4)))).S("<path d=\"").V(wp_5693).S("\" fill=\"").V(w_5691).S("\"/>").V(InvokeC(InvokeC(Arr(((V)((-0.6))), ((V)((-0.2))), ((V)(0.2)), ((V)(0.6))), "map", ref _ic[874], Fn((V _arrowThis5702, int _argc5695, V u_5701, V _a5698, V _a5699, V _a5700, V[] _rest5696) => {
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(u_5701) * b_5689))))).S(" 0L").V(Call(f1_16, V.Undef, ((V)((ToNum(u_5701) * t_5690))))).S(" ").V(Call(f1_16, V.Undef, ((V)((-h_5688))))).S("\" stroke=\"").V(Call(shade_10, V.Undef, w_5691, ((V)(0.78)))).S("\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.22 * ToNum(k_5556)))))).S("\"/>").End()));
}, 1, "", true)), "join", ref _ic[875], ((V)("")))).S("<path d=\"").V(wp_5693).S("\" fill=\"").V(CY_5565).S("\"/>").End());
s_5694.V(Add(Add(Call(el2_5567, V.Undef, ((V)(0D)), ((V)(((-h_5688) - (0.8 * hv_5558)))), ((V)((2.9 * ToNum(k_5556)))), ((V)((1.3 * hv_5558))), f_5692), Call(el2_5567, V.Undef, ((V)(0D)), ((V)(((-h_5688) - (2.1 * hv_5558)))), ((V)((2.2 * ToNum(k_5556)))), ((V)((1.15 * hv_5558))), f_5692)), Call(el2_5567, V.Undef, ((V)(0D)), ((V)(((-h_5688) - (3.2 * hv_5558)))), ((V)((1.35 * ToNum(k_5556)))), ((V)((0.95 * hv_5558))), f_5692)));
if (((ToNum(i_5686) % 2D) == 0D)) {
s_5694.S("<path d=\"M0 ").V(Call(f1_16, V.Undef, ((V)(((-h_5688) - (4.6 * hv_5558)))))).S("q").V(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_5556)))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-1D) * hv_5558))))).S(" ").V(Call(f1_16, V.Undef, ((V)((1.1 * ToNum(k_5556)))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-1.4) * hv_5558))))).S("\" stroke=\"#5a7a2a\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.22 * ToNum(k_5556)))))).S("\" fill=\"none\"/>").V(Call(el2_5567, V.Undef, ((V)(0D)), ((V)(((-h_5688) - (4.3 * hv_5558)))), ((V)((0.95 * ToNum(k_5556)))), ((V)((0.95 * ToNum(k_5556)))), ((V)("#d8283a"))));
} else {
s_5694.V(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis5710, int _argc5703, V j_5709, V _a5706, V _a5707, V _a5708, V[] _rest5704) => {
V a_5711 = default;
double r2_5712 = 0;
double x_5713 = 0;
double y_5714 = 0;
a_5711 = Add(((V)((ToNum(j_5709) * 1.05))), i_5686);
r2_5712 = (0.9 + ((ToNum(j_5709) % 3D) * 0.5));
x_5713 = ((FdLibm.Cos(ToNum(a_5711)) * r2_5712) * ToNum(k_5556));
y_5714 = ((-h_5688) - ((1.3 + ((ToNum(j_5709) % 3D) * 0.9)) * hv_5558));
return ((V)(JsStrBuf.Begin().S("<rect x=\"").V(Call(f1_16, V.Undef, ((V)((x_5713 - (0.3 * ToNum(k_5556))))))).S("\" y=\"").V(Call(f1_16, V.Undef, ((V)(y_5714)))).S("\" width=\"").V(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_5556)))))).S("\" height=\"").V(Call(f1_16, V.Undef, ((V)((0.22 * ToNum(k_5556)))))).S("\" fill=\"").V(GetIdx(SPR_5574, (ToNum(j_5709) % 5D))).S("\" transform=\"rotate(").N(((ToNum(j_5709) * 47D) % 180D)).S(" ").V(Call(f1_16, V.Undef, ((V)(x_5713)))).S(" ").V(Call(f1_16, V.Undef, ((V)(y_5714)))).S(")\"/>").End()));
return default;
}, 1, "", true)), "join", ref _ic[876], ((V)(""))));
}
return ((V)(s_5694.Str));
return default;
}, 1, "", true);
MC_5576 = Arr(((V)("#f8bccb")), ((V)("#c4ead6")), ((V)("#dccaf2")), ((V)("#fff0a8")), ((V)("#ffc8a0")), ((V)("#b4dcf4")), ((V)("#c89a70")));
mac_5577 = Fn((V _arrowThis5722, int _argc5715, V i_5721, V _a5718, V _a5719, V _a5720, V[] _rest5716) => {
double rx_5723 = 0;
double sh_5724 = 0;
double fl_5725 = 0;
double st_5726 = 0;
V s_5727 = default;
double top_5728 = 0;
rx_5723 = (2.3 * ToNum(k_5556));
sh_5724 = (1.05 * hv_5558);
fl_5725 = (0.5 * hv_5558);
st_5726 = (((2D * sh_5724) + fl_5725) + (0.2 * hv_5558));
s_5727 = Call(shd_5569, V.Undef, ((V)(2.4)));
top_5728 = 0D;
{
double j_5729 = 0;
j_5729 = 0D;
while (true) {
if (!((j_5729 < 3D))) break;
V col_5731 = default;
double yb_5732 = 0;
V d2_5733 = default;
V da_5734 = default;
col_5731 = GetIdx(MC_5576, (ToNum(Add(i_5721, ((V)((j_5729 * 3D))))) % ToNum(GetC(MC_5576, "length", ref _ic[877]))));
yb_5732 = ((-j_5729) * st_5726);
d2_5733 = Call(shade_10, V.Undef, col_5731, ((V)(0.82)));
da_5734 = ((V)(JsStrBuf.Begin().S(" stroke=\"").V(d2_5733).S("\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_5556)))))).S("\" stroke-dasharray=\"").V(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_5556)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(k_5556)))))).S("\" fill=\"none\"/>").End()));
s_5727 = ((V)(JsStrBuf.Begin().V(s_5727).V(Add(Add(Add(Add(Call(rc_5568, V.Undef, ((V)((-rx_5723))), ((V)((yb_5732 - sh_5724))), ((V)((2D * rx_5723))), ((V)(sh_5724)), ((V)((sh_5724 / 2D))), col_5731), Call(rc_5568, V.Undef, ((V)((-rx_5723))), ((V)((yb_5732 - sh_5724))), ((V)((2D * rx_5723))), ((V)(sh_5724)), ((V)((sh_5724 / 2D))), CY_5565)), Call(rc_5568, V.Undef, ((V)(((-rx_5723) * 0.92))), ((V)(((yb_5732 - sh_5724) - fl_5725))), ((V)((rx_5723 * 1.84))), ((V)(fl_5725)), ((V)((fl_5725 / 2D))), ((V)("#fff8ee")))), Call(rc_5568, V.Undef, ((V)((-rx_5723))), ((V)(((yb_5732 - (2D * sh_5724)) - fl_5725))), ((V)((2D * rx_5723))), ((V)(sh_5724)), ((V)((sh_5724 / 2D))), col_5731)), Call(rc_5568, V.Undef, ((V)((-rx_5723))), ((V)(((yb_5732 - (2D * sh_5724)) - fl_5725))), ((V)((2D * rx_5723))), ((V)(sh_5724)), ((V)((sh_5724 / 2D))), CY_5565))).S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(((-rx_5723) * 0.85))))).S(" ").V(Call(f1_16, V.Undef, ((V)((yb_5732 - (sh_5724 * 1.02)))))).S("H").V(Call(f1_16, V.Undef, ((V)((rx_5723 * 0.85))))).S("\"").V(da_5734).S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)(((-rx_5723) * 0.85))))).S(" ").V(Call(f1_16, V.Undef, ((V)((((yb_5732 - sh_5724) - fl_5725) + (0.1 * hv_5558)))))).S("H").V(Call(f1_16, V.Undef, ((V)((rx_5723 * 0.85))))).S("\"").V(da_5734).End()));
top_5728 = ((yb_5732 - (2D * sh_5724)) - fl_5725);
j_5729++;
}
}
return Add(s_5727, Call(el_5566, V.Undef, ((V)(((-0.4) * ToNum(k_5556)))), ((V)((top_5728 + (sh_5724 * 0.3)))), ((V)((rx_5723 * 0.6))), ((V)((sh_5724 * 0.2))), ((V)("#ffffff")), ((V)(" opacity=\"0.55\""))));
return default;
}, 1, "", true);
CK_5578 = Arr(Arr(((V)("#fff2f6")), ((V)("#f4a0b4"))), Arr(((V)("#fff6dc")), ((V)("#9a5e3e"))), Arr(((V)("#ecf8f0")), ((V)("#8ad0b0"))), Arr(((V)("#f6eeff")), ((V)("#c0a8e8"))), Arr(((V)("#fff2e2")), ((V)("#f2a868"))));
cake_5579 = Fn((V _arrowThis5743, int _argc5735, V i_5741, V sc_5742, V _a5739, V _a5740, V[] _rest5736) => {
V ic_5744 = default;
V sp_5745 = default;
double rx_5746 = 0;
double ry_5747 = 0;
double h_5748 = 0;
double d_5749 = 0;
V arc_5750 = default;
JsStrBuf s_5751 = null;
double by_5752 = 0;
double bw_5753 = 0;
double bh_5754 = 0;
V bp_5755 = default;
{ V _t5756 = GetIdx(CK_5578, (ToNum(i_5741) % 5D));
{ V _t5757 = ListOf(_t5756);
{ V _t5758 = GetIdx(_t5757, 0D);
ic_5744 = _t5758; }
{ V _t5759 = GetIdx(_t5757, 1D);
sp_5745 = _t5759; }
} }
rx_5746 = ((2.5 * ToNum(k_5556)) * ToNum(sc_5742));
ry_5747 = ((2.5 * eyS_5559) * ToNum(sc_5742));
h_5748 = ((3.2 * hv_5558) * ToNum(sc_5742));
d_5749 = ((1.1 * hv_5558) * ToNum(sc_5742));
arc_5750 = Fn((V _arrowThis5767, int _argc5760, V y_5766, V _a5763, V _a5764, V _a5765, V[] _rest5761) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(f1_16, V.Undef, ((V)((-rx_5746))))).S(" ").V(Call(f1_16, V.Undef, y_5766)).S("A").V(Call(f1_16, V.Undef, ((V)(rx_5746)))).S(" ").V(Call(f1_16, V.Undef, ((V)(ry_5747)))).S(" 0 0 0 ").V(Call(f1_16, V.Undef, ((V)(rx_5746)))).S(" ").V(Call(f1_16, V.Undef, y_5766)).End()));
}, 1, "", true);
s_5751 = JsStrBuf.Local(JsStrBuf.Begin().V(Add(Add(Call(shd_5569, V.Undef, ((V)((2.8 * ToNum(sc_5742))))), Call(el_5566, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(rx_5746)), ((V)(ry_5747)), sp_5745)), Call(rc_5568, V.Undef, ((V)((-rx_5746))), ((V)((-h_5748))), ((V)((2D * rx_5746))), ((V)(h_5748)), ((V)(0D)), sp_5745))).S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((-rx_5746))))).S(" ").V(Call(f1_16, V.Undef, ((V)((-h_5748))))).S("V0A").V(Call(f1_16, V.Undef, ((V)(rx_5746)))).S(" ").V(Call(f1_16, V.Undef, ((V)(ry_5747)))).S(" 0 0 0 ").V(Call(f1_16, V.Undef, ((V)(rx_5746)))).S(" 0V").V(Call(f1_16, V.Undef, ((V)((-h_5748))))).S("Z\" fill=\"").V(CY_5565).S("\"/>").S("<path d=\"").V(Call(arc_5750, V.Undef, ((V)(((-h_5748) * 0.45))))).S("\" stroke=\"").V(ic_5744).S("\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)(((0.45 * hv_5558) * ToNum(sc_5742)))))).S("\" fill=\"none\"/>").V(Call(el_5566, V.Undef, ((V)(0D)), ((V)((-h_5748))), ((V)(rx_5746)), ((V)(ry_5747)), ic_5744)).S("<path d=\"").V(Call(arc_5750, V.Undef, ((V)((-h_5748))))).S("\" stroke=\"").V(ic_5744).S("\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((d_5749 * 0.7))))).S("\" fill=\"none\"/>").End());
{
double j_5768 = 0;
j_5768 = 0D;
while (true) {
if (!((j_5768 < 5D))) break;
double t_5770 = 0;
t_5770 = (PI_11 * (0.1 + (0.2 * j_5768)));
s_5751.V(Call(el_5566, V.Undef, ((V)(((-rx_5746) * FdLibm.Cos(t_5770)))), ((V)((((-h_5748) + (ry_5747 * FdLibm.Sin(t_5770))) + (d_5749 * (0.35 + (0.35 * (j_5768 % 2D))))))), ((V)(((0.42 * ToNum(k_5556)) * ToNum(sc_5742)))), ((V)((d_5749 * 0.55))), ic_5744));
j_5768++;
}
}
s_5751.V(Call(el_5566, V.Undef, ((V)(0D)), ((V)((-h_5748))), ((V)(rx_5746)), ((V)(ry_5747)), RG_5564));
by_5752 = ((-h_5748) - ((0.1 * hv_5558) * ToNum(sc_5742)));
bw_5753 = ((1.2 * ToNum(k_5556)) * ToNum(sc_5742));
bh_5754 = ((2.2 * hv_5558) * ToNum(sc_5742));
bp_5755 = ((V)(JsStrBuf.Begin().S("M0 ").V(Call(f1_16, V.Undef, ((V)(by_5752)))).S("C").V(Call(f1_16, V.Undef, ((V)(((-bw_5753) * 1.3))))).S(" ").V(Call(f1_16, V.Undef, ((V)((by_5752 - (bh_5754 * 0.15)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((-bw_5753))))).S(" ").V(Call(f1_16, V.Undef, ((V)((by_5752 - bh_5754))))).S(" 0 ").V(Call(f1_16, V.Undef, ((V)((by_5752 - bh_5754))))).S("C").V(Call(f1_16, V.Undef, ((V)(bw_5753)))).S(" ").V(Call(f1_16, V.Undef, ((V)((by_5752 - bh_5754))))).S(" ").V(Call(f1_16, V.Undef, ((V)((bw_5753 * 1.3))))).S(" ").V(Call(f1_16, V.Undef, ((V)((by_5752 - (bh_5754 * 0.15)))))).S(" 0 ").V(Call(f1_16, V.Undef, ((V)(by_5752)))).S("Z").End()));
s_5751.S("<path d=\"").V(bp_5755).S("\" fill=\"#e0303e\"/><path d=\"").V(bp_5755).S("\" fill=\"").V(RG_5564).S("\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis5778, int _argc5771, V j_5777, V _a5774, V _a5775, V _a5776, V[] _rest5772) => {
return Call(el_5566, V.Undef, ((V)(((((ToNum(j_5777) % 2D) - 0.5) * bw_5753) * 0.8))), ((V)((by_5752 - (bh_5754 * (0.3 + (ToNum(j_5777) * 0.15)))))), ((V)(((0.12 * ToNum(k_5556)) * ToNum(sc_5742)))), ((V)(((0.16 * ToNum(k_5556)) * ToNum(sc_5742)))), ((V)("#fff0a0")));
}, 1, "", true)), "join", ref _ic[878], ((V)("")))).V(Call(el_5566, V.Undef, ((V)(((-0.4) * bw_5753))), ((V)((by_5752 - (bh_5754 * 1.02)))), ((V)((bw_5753 * 0.55))), ((V)(((0.3 * ToNum(k_5556)) * ToNum(sc_5742)))), ((V)("#5aa040")))).V(Call(el_5566, V.Undef, ((V)((0.4 * bw_5753))), ((V)((by_5752 - (bh_5754 * 1.02)))), ((V)((bw_5753 * 0.55))), ((V)(((0.3 * ToNum(k_5556)) * ToNum(sc_5742)))), ((V)("#4a9038"))));
return ((V)(s_5751.Str));
return default;
}, 2, "", true);
GB_5580 = Arr(((V)("#f04a5a")), ((V)("#f6c040")), ((V)("#4ab0f0")), ((V)("#7cd07a")), ((V)("#f08ad0")), ((V)("#ffffff")), ((V)("#ff9a4a")));
MS_5581 = Arr(((V)("#fff6f8")), ((V)("#f8d0dc")), ((V)("#d8f0e4")), ((V)("#fff0c8")));
jar_5582 = Fn((V _arrowThis5786, int _argc5779, V kind_5785, V _a5782, V _a5783, V _a5784, V[] _rest5780) => {
double rx_5787 = 0;
double h_5788 = 0;
double ery_5789 = 0;
double lvl_5790 = 0;
V lol_5791 = default;
V s_5792 = default;
JsStrBuf cn_5793 = null;
rx_5787 = (3.3 * ToNum(k_5556));
h_5788 = (9D * hv_5558);
ery_5789 = (3.3 * eyS_5559);
lvl_5790 = (h_5788 * 0.78);
lol_5791 = (SEqS(kind_5785, "lolly") ? V.True : V.False);
s_5792 = Add(Call(shd_5569, V.Undef, ((V)(3.4))), Call(rc_5568, V.Undef, ((V)((-rx_5787))), ((V)((-h_5788))), ((V)((2D * rx_5787))), ((V)(h_5788)), ((V)((0.9 * ToNum(k_5556)))), ((V)("#e8f4f2")), ((V)(" opacity=\"0.45\""))));
cn_5793 = JsStrBuf.Local("");
if (SEqS(kind_5785, "gum")) {
{
double r_5794 = 0;
r_5794 = 0D;
while (true) {
if (!((r_5794 < 5D))) break;
{
double q_5796 = 0;
q_5796 = (-2D);
while (true) {
if (!((q_5796 <= 2D))) break;
double x_5798 = 0;
x_5798 = ((((q_5796 + ((r_5794 % 2D) * 0.5)) - 0.25) * 1.25) * ToNum(k_5556));
if ((System.Math.Abs(x_5798) > (rx_5787 - (0.7 * ToNum(k_5556))))) {
goto _cont5797;
}
cn_5793.V(Call(el2_5567, V.Undef, ((V)(x_5798)), ((V)(((-(0.8 + (r_5794 * 1.35))) * hv_5558))), ((V)((0.68 * ToNum(k_5556)))), ((V)((0.68 * ToNum(k_5556)))), GetIdx(GB_5580, ((((r_5794 * 3D) + q_5796) + 7D) % 7D))));
_cont5797: ;
q_5796++;
}
}
r_5794++;
}
}
}
if (SEqS(kind_5785, "bean")) {
V B_5799 = default;
B_5799 = InvokeC(Call(rep_18, V.Undef, ((V)(22D)), Fn((V _arrowThis5815, int _argc5809, V _a5811, V _a5812, V _a5813, V _a5814, V[] _rest5810) => {
return Arr(((V)((((ToNum(Call(R_5560, V.Undef)) - 0.5) * 2D) * (rx_5787 - (0.8 * ToNum(k_5556)))))), ((V)(((-(0.6 + (ToNum(Call(R_5560, V.Undef)) * ((lvl_5790 / hv_5558) - 1.2)))) * hv_5558))), ((V)((ToNum(Call(R_5560, V.Undef)) * 180D))), GetIdx(GB_5580, ((double)(ToInt32((ToNum(Call(R_5560, V.Undef)) * 7D)) | ToInt32(0D)))));
}, 0, "", true)), "sort", ref _ic[879], Fn((V _arrowThis5808, int _argc5800, V p_5806, V q_5807, V _a5804, V _a5805, V[] _rest5801) => {
return ((V)((ToNum(GetIdx(q_5807, 1D)) - ToNum(GetIdx(p_5806, 1D)))));
}, 2, "", true));
cn_5793.V(InvokeC(InvokeC(B_5799, "map", ref _ic[880], Fn((V _arrowThis5831, int _argc5816, V _a5818, V _a5819, V _a5820, V _a5821, V[] _rest5817) => {
V x_5824 = default;
V y_5826 = default;
V a_5828 = default;
V col_5830 = default;
{ V _t5822 = ListOf(_a5818);
{ V _t5823 = GetIdx(_t5822, 0D);
x_5824 = _t5823; }
{ V _t5825 = GetIdx(_t5822, 1D);
y_5826 = _t5825; }
{ V _t5827 = GetIdx(_t5822, 2D);
a_5828 = _t5827; }
{ V _t5829 = GetIdx(_t5822, 3D);
col_5830 = _t5829; }
}
return ((V)(JsStrBuf.Begin().S("<g transform=\"translate(").V(Call(f1_16, V.Undef, x_5824)).S(" ").V(Call(f1_16, V.Undef, y_5826)).S(") rotate(").V(Call(f1_16, V.Undef, a_5828)).S(")\">").V(Call(el_5566, V.Undef, ((V)(0D)), ((V)(0D)), ((V)((0.78 * ToNum(k_5556)))), ((V)((0.46 * ToNum(k_5556)))), col_5830)).V(Call(el_5566, V.Undef, ((V)(((-0.2) * ToNum(k_5556)))), ((V)(((-0.15) * ToNum(k_5556)))), ((V)((0.35 * ToNum(k_5556)))), ((V)((0.12 * ToNum(k_5556)))), ((V)("#ffffff")), ((V)(" opacity=\"0.6\"")))).S("</g>").End()));
}, 1, "", true)), "join", ref _ic[881], ((V)(""))));
}
if (SEqS(kind_5785, "mint")) {
{
double r_5832 = 0;
r_5832 = 0D;
while (true) {
if (!((r_5832 < 4D))) break;
{
double q_5834 = 0;
q_5834 = (-1D);
while (true) {
if (!((q_5834 <= 1D))) break;
double x_5836 = 0;
double y_5837 = 0;
x_5836 = ((((q_5834 + ((r_5832 % 2D) * 0.4)) - 0.2) * 1.9) * ToNum(k_5556));
y_5837 = ((-(1D + (r_5832 * 1.65))) * hv_5558);
cn_5793.V(Call(el_5566, V.Undef, ((V)(x_5836)), ((V)(y_5837)), ((V)((0.9 * ToNum(k_5556)))), ((V)((0.9 * ToNum(k_5556)))), ((V)("#ffffff")))).S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(x_5836)))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(y_5837)))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(k_5556)))))).S("\" fill=\"none\" stroke=\"#e83a4a\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_5556)))))).S("\" stroke-dasharray=\"").V(Call(f1_16, V.Undef, ((V)((0.52 * ToNum(k_5556)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((0.52 * ToNum(k_5556)))))).S("\"/>").V(Call(el_5566, V.Undef, ((V)(x_5836)), ((V)(y_5837)), ((V)((0.9 * ToNum(k_5556)))), ((V)((0.9 * ToNum(k_5556)))), RG_5564));
q_5834++;
}
}
r_5832++;
}
}
}
if (SEqS(kind_5785, "cookie")) {
{
double j_5838 = 0;
j_5838 = 0D;
while (true) {
if (!((j_5838 < 6D))) break;
double y_5840 = 0;
y_5840 = ((-(0.7 + (j_5838 * 1.05))) * hv_5558);
cn_5793.V(Add(Add(Call(el_5566, V.Undef, ((V)(0D)), ((V)(y_5840)), ((V)((2.7 * ToNum(k_5556)))), ((V)(Max((0.3 * ToNum(k_5556)), (2.7 * eyS_5559)))), ((V)("#b87a3e"))), Call(el_5566, V.Undef, ((V)(0D)), ((V)((y_5840 - (0.3 * hv_5558)))), ((V)((2.6 * ToNum(k_5556)))), ((V)(Max((0.28 * ToNum(k_5556)), (2.6 * eyS_5559)))), ((V)("#dca868")))), InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis5848, int _argc5841, V q_5847, V _a5844, V _a5845, V _a5846, V[] _rest5842) => {
return Call(el_5566, V.Undef, ((V)((((ToNum(q_5847) - 1D) * 1.1) * ToNum(k_5556)))), ((V)(((y_5840 - (0.3 * hv_5558)) + ((((ToNum(q_5847) % 2D) - 0.5) * 0.4) * eyS_5559)))), ((V)((0.28 * ToNum(k_5556)))), ((V)((0.2 * ToNum(k_5556)))), ((V)("#4a2a18")));
}, 1, "", true)), "join", ref _ic[882], ((V)("")))));
j_5838++;
}
}
}
if (SEqS(kind_5785, "marsh")) {
{
double r_5849 = 0;
r_5849 = 0D;
while (true) {
if (!((r_5849 < 4D))) break;
{
double q_5851 = 0;
q_5851 = (-1D);
while (true) {
if (!((q_5851 <= 1D))) break;
double x_5853 = 0;
double y_5854 = 0;
x_5853 = ((((q_5851 + ((r_5849 % 2D) * 0.3)) - 0.15) * 1.85) * ToNum(k_5556));
y_5854 = ((-(0.4 + (r_5849 * 1.6))) * hv_5558);
cn_5793.V(Add(Call(rc_5568, V.Undef, ((V)((x_5853 - (0.8 * ToNum(k_5556))))), ((V)((y_5854 - (1.3 * hv_5558)))), ((V)((1.6 * ToNum(k_5556)))), ((V)((1.3 * hv_5558))), ((V)((0.45 * ToNum(k_5556)))), GetIdx(MS_5581, (((r_5849 + q_5851) + 4D) % 4D))), Call(rc_5568, V.Undef, ((V)((x_5853 - (0.8 * ToNum(k_5556))))), ((V)((y_5854 - (1.3 * hv_5558)))), ((V)((1.6 * ToNum(k_5556)))), ((V)((1.3 * hv_5558))), ((V)((0.45 * ToNum(k_5556)))), RG_5564)));
q_5851++;
}
}
r_5849++;
}
}
}
if (Truthy(lol_5791)) {
cn_5793.V(Add(Call(rc_5568, V.Undef, ((V)(((-rx_5787) + (0.3 * ToNum(k_5556))))), ((V)(((-lvl_5790) * 0.45))), ((V)(((2D * rx_5787) - (0.6 * ToNum(k_5556))))), ((V)((lvl_5790 * 0.45))), ((V)((0.6 * ToNum(k_5556)))), ((V)("#f8d0dc"))), InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis5862, int _argc5855, V j_5861, V _a5858, V _a5859, V _a5860, V[] _rest5856) => {
return Call(el_5566, V.Undef, ((V)((((ToNum(Call(R_5560, V.Undef)) - 0.5) * 2D) * (rx_5787 - (0.8 * ToNum(k_5556)))))), ((V)(((-(0.3 + (ToNum(Call(R_5560, V.Undef)) * 0.35))) * lvl_5790))), ((V)((0.35 * ToNum(k_5556)))), ((V)((0.35 * ToNum(k_5556)))), GetIdx(GB_5580, (ToNum(j_5861) % 7D)));
}, 1, "", true)), "join", ref _ic[883], ((V)("")))));
}
s_5792 = ((V)(JsStrBuf.Begin().V(s_5792).S(cn_5793.Str).V(Call(rc_5568, V.Undef, ((V)((-rx_5787))), ((V)((-h_5788))), ((V)((2D * rx_5787))), ((V)(h_5788)), ((V)((0.9 * ToNum(k_5556)))), CY_5565, ((V)(" opacity=\"0.7\"")))).V(Call(rc_5568, V.Undef, ((V)(((-rx_5787) * 0.68))), ((V)(((-h_5788) * 0.92))), ((V)((0.5 * ToNum(k_5556)))), ((V)((h_5788 * 0.8))), ((V)((0.25 * ToNum(k_5556)))), ((V)("#ffffff")), ((V)(" opacity=\"0.5\"")))).V(Call(el_5566, V.Undef, ((V)(0D)), ((V)((-h_5788))), ((V)(rx_5787)), ((V)(ery_5789)), ((V)("none")), ((V)(JsStrBuf.Begin().S(" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.25 * ToNum(k_5556)))))).S("\" opacity=\"0.7\"").End())))).End()));
if (Truthy(lol_5791)) {
s_5792 = Add(s_5792, InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis5870, int _argc5863, V j_5869, V _a5866, V _a5867, V _a5868, V[] _rest5864) => {
double x_5871 = 0;
double ty_5872 = 0;
V col_5873 = default;
x_5871 = (((ToNum(j_5869) - 1D) * 1.6) * ToNum(k_5556));
ty_5872 = ((-h_5788) - ((2.4 + ((ToNum(j_5869) % 2D) * 1.5)) * hv_5558));
col_5873 = GetK(Arr(((V)("#f04a5a")), ((V)("#f6c040")), ((V)("#7cc8f0"))), j_5869);
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, ((V)((x_5871 * 0.5))))).S(" ").V(Call(f1_16, V.Undef, ((V)(((-lvl_5790) * 0.5))))).S("L").V(Call(f1_16, V.Undef, ((V)(x_5871)))).S(" ").V(Call(f1_16, V.Undef, ((V)(ty_5872)))).S("\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.36 * ToNum(k_5556)))))).S("\"/>").V(Call(el_5566, V.Undef, ((V)(x_5871)), ((V)(ty_5872)), ((V)((1.6 * ToNum(k_5556)))), ((V)((1.6 * ToNum(k_5556)))), col_5873)).S("<circle cx=\"").V(Call(f1_16, V.Undef, ((V)(x_5871)))).S("\" cy=\"").V(Call(f1_16, V.Undef, ((V)(ty_5872)))).S("\" r=\"").V(Call(f1_16, V.Undef, ((V)((0.95 * ToNum(k_5556)))))).S("\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.36 * ToNum(k_5556)))))).S("\" stroke-dasharray=\"").V(Call(f1_16, V.Undef, ((V)((1D * ToNum(k_5556)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_5556)))))).S("\"/>").V(Call(el_5566, V.Undef, ((V)(x_5871)), ((V)(ty_5872)), ((V)((1.6 * ToNum(k_5556)))), ((V)((1.6 * ToNum(k_5556)))), RG_5564)).End()));
return default;
}, 1, "", true)), "join", ref _ic[884], ((V)(""))));
} else {
s_5792 = Add(s_5792, Add(Add(Add(Add(Call(rc_5568, V.Undef, ((V)((-rx_5787))), ((V)(((-h_5788) + (0.2 * hv_5558)))), ((V)((2D * rx_5787))), ((V)((0.8 * hv_5558))), ((V)(0D)), ((V)("#f4a0b4"))), Call(el2_5567, V.Undef, ((V)((rx_5787 * 0.55))), ((V)(((-h_5788) + (0.6 * hv_5558)))), ((V)((0.6 * ToNum(k_5556)))), ((V)((0.45 * ToNum(k_5556)))), ((V)("#f08aa0")))), Call(rc_5568, V.Undef, ((V)(((-rx_5787) * 1.04))), ((V)(((-h_5788) - (1.2 * hv_5558)))), ((V)((2.08 * rx_5787))), ((V)((1.2 * hv_5558))), ((V)((0.3 * ToNum(k_5556)))), ((V)("url(#k74v)")))), Call(el_5566, V.Undef, ((V)(0D)), ((V)(((-h_5788) - (1.2 * hv_5558)))), ((V)((rx_5787 * 1.04))), ((V)((ery_5789 * 1.04))), ((V)("#e8c46a")))), Call(el2_5567, V.Undef, ((V)(0D)), ((V)((((-h_5788) - (1.2 * hv_5558)) - (0.7 * ToNum(k_5556))))), ((V)((0.9 * ToNum(k_5556)))), ((V)((0.9 * ToNum(k_5556)))), ((V)("#d8aa4e")))));
}
return s_5792;
return default;
}, 1, "", true);
stand_5583 = Fn((V _arrowThis5884, int _argc5874, V cx_5880, V y0_5881, V cz_5882, V T_5883, V[] _rest5875) => {
double NK_5885 = 0;
V post_5886 = default;
V pl_5887 = default;
V TI_5888 = default;
V YT_5889 = default;
Tup q0_5890 = default;
V s_5891 = default;
Tup qt_5892 = default;
NK_5885 = 24D;
post_5886 = Fn((V _arrowThis5901, int _argc5893, V ya_5899, V yb_5900, V _a5897, V _a5898, V[] _rest5894) => {
Tup a_5902 = default;
Tup b_5903 = default;
a_5902 = CallT(FP_5055, V.Undef, c_5552, Arr(cx_5880, ya_5899, cz_5882));
b_5903 = CallT(FP_5055, V.Undef, c_5552, Arr(cx_5880, yb_5900, cz_5882));
return ((V)(JsStrBuf.Begin().S("<path d=\"M").V(Call(f1_16, V.Undef, a_5902.Get(0))).S(" ").V(Call(f1_16, V.Undef, a_5902.Get(1))).S("L").V(Call(f1_16, V.Undef, b_5903.Get(0))).S(" ").V(Call(f1_16, V.Undef, b_5903.Get(1))).S("\" stroke=\"#a87a2a\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((1.2 * ToNum(k_5556)))))).S("\"/><path d=\"M").V(Call(f1_16, V.Undef, ((V)((ToNum(a_5902.Get(0)) - (0.3 * ToNum(k_5556))))))).S(" ").V(Call(f1_16, V.Undef, a_5902.Get(1))).S("L").V(Call(f1_16, V.Undef, ((V)((ToNum(b_5903.Get(0)) - (0.3 * ToNum(k_5556))))))).S(" ").V(Call(f1_16, V.Undef, b_5903.Get(1))).S("\" stroke=\"#fff0b8\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_5556)))))).S("\"/>").End()));
return default;
}, 2, "", true);
pl_5887 = Fn((V _arrowThis5912, int _argc5904, V y_5910, V r_5911, V _a5908, V _a5909, V[] _rest5905) => {
Tup q_5913 = default;
V rr_5914 = default;
q_5913 = CallT(FP_5055, V.Undef, c_5552, Arr(cx_5880, y_5910, cz_5882));
rr_5914 = Add(r_5911, ((V)(1.2)));
return Add(Add(Add(Call(el_5566, V.Undef, q_5913.Get(0), Add(q_5913.Get(1), ((V)((0.9 * ToNum(k_5556))))), ((V)((ToNum(rr_5914) * ToNum(k_5556)))), ((V)((ToNum(rr_5914) * eyS_5559))), ((V)("#7a5418"))), Call(el_5566, V.Undef, q_5913.Get(0), q_5913.Get(1), ((V)((ToNum(rr_5914) * ToNum(k_5556)))), ((V)((ToNum(rr_5914) * eyS_5559))), ((V)("url(#k74b)")))), Call(el_5566, V.Undef, q_5913.Get(0), q_5913.Get(1), ((V)((ToNum(r_5911) * ToNum(k_5556)))), ((V)((ToNum(r_5911) * eyS_5559))), ((V)("#fff8f0")))), Call(el_5566, V.Undef, q_5913.Get(0), q_5913.Get(1), ((V)(((ToNum(r_5911) - 0.8) * ToNum(k_5556)))), ((V)(((ToNum(r_5911) - 0.8) * eyS_5559))), ((V)("none")), ((V)(JsStrBuf.Begin().S(" stroke=\"#f2c4cc\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_5556)))))).S("\" stroke-dasharray=\"").V(Call(f1_16, V.Undef, ((V)((0.5 * ToNum(k_5556)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_5556)))))).S("\"").End()))));
return default;
}, 2, "", true);
TI_5888 = Arr(Arr(Add(y0_5881, ((V)(3D))), ((V)(14D)), ((V)(8D)), cup_5575, ((V)(1D)), ((V)(0.78))), Arr(Add(y0_5881, ((V)(21D))), ((V)(11D)), ((V)(7D)), mac_5577, ((V)((-1D))), ((V)(0.78))), Arr(Add(y0_5881, ((V)(37D))), ((V)(8.5)), ((V)(5D)), Fn((V _arrowThis5922, int _argc5915, V i_5921, V _a5918, V _a5919, V _a5920, V[] _rest5916) => {
return Call(cake_5579, V.Undef, i_5921, ((V)(1D)));
}, 1, "", true), ((V)(1D)), ((V)(0.68))));
YT_5889 = Add(y0_5881, ((V)(51D)));
q0_5890 = CallT(FP_5055, V.Undef, c_5552, Arr(cx_5880, y0_5881, cz_5882));
s_5891 = Add(Add(Call(el_5566, V.Undef, q0_5890.Get(0), Add(q0_5890.Get(1), ((V)((0.6 * ToNum(k_5556))))), ((V)((8D * ToNum(k_5556)))), ((V)((8D * eyS_5559))), ((V)("#5a2a1a")), ((V)(JsStrBuf.Begin().S(" opacity=\"0.22\" filter=\"url(#").V(id_5555).S("f)\"").End()))), Call(el_5566, V.Undef, q0_5890.Get(0), q0_5890.Get(1), ((V)((5D * ToNum(k_5556)))), ((V)((5D * eyS_5559))), ((V)("url(#k74b)")))), Call(post_5886, V.Undef, y0_5881, GetIdx(GetIdx(TI_5888, 0D), 0D)));
InvokeC(TI_5888, "forEach", ref _ic[890], Fn((V _arrowThis5943, int _argc5923, V _a5925, V ti_5929, V _a5927, V _a5928, V[] _rest5924) => {
Tup ctr_5944 = default;
V yN_5945 = default;
JsStrBuf b_5946 = null;
JsStrBuf f_5947 = null;
V y_5932 = default;
V r_5934 = default;
V n_5936 = default;
V it_5938 = default;
V dir_5940 = default;
V ins_5942 = default;
{ V _t5930 = ListOf(_a5925);
{ V _t5931 = GetIdx(_t5930, 0D);
y_5932 = _t5931; }
{ V _t5933 = GetIdx(_t5930, 1D);
r_5934 = _t5933; }
{ V _t5935 = GetIdx(_t5930, 2D);
n_5936 = _t5935; }
{ V _t5937 = GetIdx(_t5930, 3D);
it_5938 = _t5937; }
{ V _t5939 = GetIdx(_t5930, 4D);
dir_5940 = _t5939; }
{ V _t5941 = GetIdx(_t5930, 5D);
ins_5942 = _t5941; }
}
ctr_5944 = CallT(FP_5055, V.Undef, c_5552, Arr(cx_5880, y_5932, cz_5882));
yN_5945 = (LtN(ti_5929, 2D) ? GetIdx(GetK(TI_5888, Add(ti_5929, ((V)(1D)))), 0D) : YT_5889);
b_5946 = JsStrBuf.Local("");
f_5947 = JsStrBuf.Local("");
{
double i_5948 = 0;
i_5948 = 0D;
while (true) {
if (!(Lt(((V)(i_5948)), n_5936))) break;
V pos_5950 = default;
V fr_5951 = default;
V spr_5952 = default;
V mv_5953 = default;
V op_5954 = default;
pos_5950 = Arr();
fr_5951 = Arr();
spr_5952 = Call(it_5938, V.Undef, ((V)(i_5948)));
{
double j_5955 = 0;
j_5955 = 0D;
while (true) {
if (!((j_5955 <= NK_5885))) break;
V a_5957 = default;
Tup q_5958 = default;
a_5957 = Add(((V)((((ToNum(dir_5940) * 2D) * PI_11) * ((i_5948 / ToNum(n_5936)) + (j_5955 / NK_5885))))), ti_5929);
q_5958 = CallT(FP_5055, V.Undef, c_5552, Arr(Add(cx_5880, ((V)(((FdLibm.Sin(ToNum(a_5957)) * ToNum(r_5934)) * ToNum(ins_5942))))), y_5932, Add(cz_5882, ((V)(((FdLibm.Cos(ToNum(a_5957)) * ToNum(r_5934)) * ToNum(ins_5942)))))));
InvokeC(pos_5950, "push", ref _ic[885], ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, q_5958.Get(0))).S(" ").V(Call(f1_16, V.Undef, q_5958.Get(1))).End())));
InvokeC(fr_5951, "push", ref _ic[886], ((V)((Gt(q_5958.Get(1), ctr_5944.Get(1)) ? 1D : 0D))));
j_5955++;
}
}
mv_5953 = ((V)(JsStrBuf.Begin().S("<animateTransform attributeName=\"transform\" type=\"translate\" values=\"").V(InvokeC(pos_5950, "join", ref _ic[887], ((V)(";")))).S("\" dur=\"").V(T_5883).S("s\"").V(Call(KT_5057, V.Undef, ((V)(NK_5885)))).S(" repeatCount=\"indefinite\"/>").End()));
op_5954 = Fn((V _arrowThis5966, int _argc5959, V v_5965, V _a5962, V _a5963, V _a5964, V[] _rest5960) => {
return ((V)(JsStrBuf.Begin().S("<animate attributeName=\"opacity\" values=\"").V(InvokeC(InvokeC(fr_5951, "map", ref _ic[888], Fn((V _arrowThis5974, int _argc5967, V x_5973, V _a5970, V _a5971, V _a5972, V[] _rest5968) => {
return ((V)((SEq(x_5973, v_5965) ? 1D : 0D)));
}, 1, "", true)), "join", ref _ic[889], ((V)(";")))).S("\" dur=\"").V(T_5883).S("s\"").V(Call(KT_5057, V.Undef, ((V)(NK_5885)))).S(" calcMode=\"discrete\" repeatCount=\"indefinite\"/>").End()));
}, 1, "", true);
b_5946.S("<g opacity=\"").N((Truthy(GetIdx(fr_5951, 0D)) ? 0D : 1D)).S("\">").V(Call(op_5954, V.Undef, ((V)(0D)))).S("<g>").V(mv_5953).V(spr_5952).S("</g></g>");
f_5947.S("<g opacity=\"").V(GetIdx(fr_5951, 0D)).S("\">").V(Call(op_5954, V.Undef, ((V)(1D)))).S("<g>").V(mv_5953).V(spr_5952).S("</g></g>");
i_5948++;
}
}
s_5891 = ((V)(JsStrBuf.Begin().V(s_5891).V(Call(pl_5887, V.Undef, y_5932, r_5934)).S(b_5946.Str).V(Call(post_5886, V.Undef, y_5932, yN_5945)).S(f_5947.Str).End()));
return default;
}, 2, "", true));
qt_5892 = CallT(FP_5055, V.Undef, c_5552, Arr(cx_5880, YT_5889, cz_5882));
return ((V)(JsStrBuf.Begin().V(Add(s_5891, Call(pl_5887, V.Undef, YT_5889, ((V)(5.6))))).S("<g transform=\"translate(").V(Call(f1_16, V.Undef, qt_5892.Get(0))).S(" ").V(Call(f1_16, V.Undef, qt_5892.Get(1))).S(")\">").V(Call(cake_5579, V.Undef, ((V)(0D)), ((V)(1.7)))).S("</g>").End()));
return default;
}, 4, "", true);
@out_5584 = new JsStrBuf("");
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[896], Fn((V _arrowThis5982, int _argc5975, V sg_5981, V _a5978, V _a5979, V _a5980, V[] _rest5976) => {
V x0_5983 = default;
V x1_5984 = default;
V y0_5985 = default;
V y1_5986 = default;
double z0_5987 = 0;
double zb_5988 = 0;
V cp_5989 = default;
JsStrBuf s_5990 = null;
V KS_5991 = default;
{ Tup _t5992 = CallT(sOp_5453, V.Undef, sg_5981).Listed();
x0_5983 = _t5992.Get(0);
x1_5984 = _t5992.Get(1);
}
y0_5985 = GetC(SO_5451, "y0", ref _ic[891]);
y1_5986 = GetC(SO_5451, "y1", ref _ic[892]);
z0_5987 = (ZS_5447 + 0.02);
zb_5988 = (ZS_5447 - 20D);
cp_5989 = ((V)(JsStrBuf.Begin().V(id_5555).S("c").N((GtN(sg_5981, 0D) ? 1D : 0D)).End()));
defs_5561.S("<clipPath id=\"").V(cp_5989).S("\"><path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(x0_5983, y1_5986, ((V)(z0_5987))), Arr(x1_5984, y1_5986, ((V)(z0_5987))), Arr(x1_5984, y0_5985, ((V)(z0_5987))), Arr(x0_5983, y0_5985, ((V)(z0_5987)))))).S("\"/></clipPath>");
s_5990 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(((V)((ToNum(x0_5983) - 8D))), Add(y1_5986, ((V)(8D))), ((V)(zb_5988))), Arr(Add(x1_5984, ((V)(8D))), Add(y1_5986, ((V)(8D))), ((V)(zb_5988))), Arr(Add(x1_5984, ((V)(8D))), ((V)((ToNum(y0_5985) - 8D))), ((V)(zb_5988))), Arr(((V)((ToNum(x0_5983) - 8D))), ((V)((ToNum(y0_5985) - 8D))), ((V)(zb_5988)))))).S("\" fill=\"url(#").V(id_5555).S("w)\"/>").End());
{
double x_5993 = 0;
x_5993 = (ToNum(x0_5983) - 8D);
while (true) {
if (!(Lt(((V)(x_5993)), Add(x1_5984, ((V)(8D)))))) break;
s_5990.S("<path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(((V)(x_5993)), Add(y1_5986, ((V)(8D))), ((V)((zb_5988 + 0.02)))), Arr(((V)((x_5993 + 1D))), Add(y1_5986, ((V)(8D))), ((V)((zb_5988 + 0.02)))), Arr(((V)((x_5993 + 1D))), ((V)((ToNum(y0_5985) - 8D))), ((V)((zb_5988 + 0.02)))), Arr(((V)(x_5993)), ((V)((ToNum(y0_5985) - 8D))), ((V)((zb_5988 + 0.02))))))).S("\" fill=\"#fff4f4\" opacity=\"0.5\"/>");
x_5993 = (x_5993 + 2.6);
}
}
s_5990.V(Call(walls_5571, V.Undef, x0_5983, x1_5984, y0_5985, y1_5986, ((V)(zb_5988)), ((V)(z0_5987)), ((V)("#f2c8d0")))).S("<path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(x0_5983, y1_5986, ((V)(zb_5988))), Arr(x1_5984, y1_5986, ((V)(zb_5988))), Arr(x1_5984, y0_5985, ((V)(zb_5988))), Arr(x0_5983, y0_5985, ((V)(zb_5988)))))).S("\" fill=\"url(#").V(id_5555).S("g)\"/>");
KS_5991 = (LtN(sg_5981, 0D) ? Arr(Arr(((V)("gum")), ((V)("lolly"))), Arr(((V)("mint")), ((V)("cookie"))), Arr(((V)("bean")), ((V)("marsh")))) : Arr(Arr(((V)("marsh")), ((V)("gum"))), Arr(((V)("cookie")), ((V)("bean"))), Arr(((V)("lolly")), ((V)("mint")))));
InvokeC(Arr(y0_5985, Add(y0_5985, ((V)(19D))), Add(y0_5985, ((V)(38D)))), "forEach", ref _ic[894], Fn((V _arrowThis6003, int _argc5995, V y_6001, V si_6002, V _a5999, V _a6000, V[] _rest5996) => {
if (Truthy(si_6002)) {
s_5990.S("<path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(x0_5983, y_6001, ((V)(zb_5988))), Arr(x1_5984, y_6001, ((V)(zb_5988))), Arr(x1_5984, y_6001, ((V)((z0_5987 - 1D)))), Arr(x0_5983, y_6001, ((V)((z0_5987 - 1D))))))).S("\" fill=\"#eaf6f4\" opacity=\"0.45\"/><path d=\"M").V(Call(P2_5562, V.Undef, Arr(x0_5983, y_6001, ((V)((z0_5987 - 1D)))))).S("L").V(Call(P2_5562, V.Undef, Arr(x1_5984, y_6001, ((V)((z0_5987 - 1D)))))).S("\" stroke=\"#ffffff\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_5556)))))).S("\" opacity=\"0.85\"/>");
}
InvokeC(GetIdx(KS_5991, (2D - ToNum(si_6002))), "forEach", ref _ic[893], Fn((V _arrowThis6012, int _argc6004, V kd_6010, V ji_6011, V _a6008, V _a6009, V[] _rest6005) => {
Tup q_6013 = default;
q_6013 = CallT(FP_5055, V.Undef, c_5552, Arr(Add(x0_5983, ((V)(((ToNum(x1_5984) - ToNum(x0_5983)) * (Truthy(ji_6011) ? 0.73 : 0.27))))), y_6001, ((V)((zb_5988 + 9D)))));
s_5990.S("<g transform=\"translate(").V(Call(f1_16, V.Undef, q_6013.Get(0))).S(" ").V(Call(f1_16, V.Undef, q_6013.Get(1))).S(")\">").V(Call(jar_5582, V.Undef, kd_6010)).S("</g>");
return default;
}, 2, "", true));
return default;
}, 2, "", true));
s_5990.V(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis6021, int _argc6014, V i_6020, V _a6017, V _a6018, V _a6019, V[] _rest6015) => {
return Call(tw_5570, V.Undef, Call(FP_5055, V.Undef, c_5552, Arr(Add(Add(x0_5983, ((V)(3D))), ((V)((ToNum(Call(R_5560, V.Undef)) * ((ToNum(x1_5984) - ToNum(x0_5983)) - 6D))))), Add(Add(y0_5985, ((V)(6D))), ((V)((ToNum(Call(R_5560, V.Undef)) * ((ToNum(y1_5986) - ToNum(y0_5985)) - 12D))))), ((V)(z0_5987)))), ((V)(1.1)), ((V)((3.4 + (ToNum(i_6020) * 0.7)))), ((V)((-((ToNum(i_6020) * 1.7) + (GtN(sg_5981, 0D) ? 0.9 : 0D))))));
}, 1, "", true)), "join", ref _ic[895], ((V)(""))));
s_5990.S("<path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(x0_5983, y1_5986, ((V)(z0_5987))), Arr(x1_5984, y1_5986, ((V)(z0_5987))), Arr(x1_5984, y0_5985, ((V)(z0_5987))), Arr(x0_5983, y0_5985, ((V)(z0_5987)))))).S("\" fill=\"#fff6f0\" opacity=\"0.08\"/><path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(Add(x0_5983, ((V)(3D))), y1_5986, ((V)(z0_5987))), Arr(Add(x0_5983, ((V)(7D))), y1_5986, ((V)(z0_5987))), Arr(Add(x0_5983, ((V)(1D))), y0_5985, ((V)(z0_5987))), Arr(((V)((ToNum(x0_5983) - 3D))), y0_5985, ((V)(z0_5987)))))).S("\" fill=\"#ffffff\" opacity=\"0.1\"/><path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(Add(x0_5983, ((V)(9D))), y1_5986, ((V)(z0_5987))), Arr(Add(x0_5983, ((V)(10.4))), y1_5986, ((V)(z0_5987))), Arr(Add(x0_5983, ((V)(4.4))), y0_5985, ((V)(z0_5987))), Arr(Add(x0_5983, ((V)(3D))), y0_5985, ((V)(z0_5987)))))).S("\" fill=\"#ffffff\" opacity=\"0.07\"/>");
@out_5584.S("<g clip-path=\"url(#").V(cp_5989).S(")\">").S(s_5990.Str).S("</g>");
return default;
}, 1, "", true));
{
V x0_6022 = default;
V x1_6023 = default;
V y0_6024 = default;
V yA_6025 = default;
V r_6026 = default;
double z0_6027 = 0;
double zb_6028 = 0;
V cp_6029 = default;
V AR_6030 = default;
JsStrBuf s_6031 = null;
V bz_6032 = default;
Tup kq_6033 = default;
{ V _t6034 = VO_5450;
if (_t6034.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t6034));
{ V _t6035 = Get(_t6034, "x0");
x0_6022 = _t6035; }
{ V _t6036 = Get(_t6034, "x1");
x1_6023 = _t6036; }
{ V _t6037 = Get(_t6034, "y0");
y0_6024 = _t6037; }
{ V _t6038 = Get(_t6034, "yA");
yA_6025 = _t6038; }
{ V _t6039 = Get(_t6034, "r");
r_6026 = _t6039; } }
z0_6027 = (ZC_5448 + 0.02);
zb_6028 = (ZC_5448 - 34D);
cp_6029 = ((V)(JsStrBuf.Begin().V(id_5555).S("cv").End()));
AR_6030 = InvokeC(InvokeC(Arr(Arr(x0_6022, y0_6024, ((V)(z0_6027))), Arr(x1_6023, y0_6024, ((V)(z0_6027))), Arr(x1_6023, yA_6025, ((V)(z0_6027)))), "concat", ref _ic[897], Call(rep_18, V.Undef, ((V)(17D)), FnTup((V _arrowThis6047, int _argc6040, V i_6046, V _a6043, V _a6044, V _a6045, V[] _rest6041) => {
double a_6048 = 0;
a_6048 = ((ToNum(i_6046) / 16D) * PI_11);
return new Tup(((V)((ToNum(r_6026) * FdLibm.Cos(a_6048)))), Add(yA_6025, ((V)((ToNum(r_6026) * FdLibm.Sin(a_6048))))), ((V)(z0_6027)));
return default;
}, 1, "", true))), "concat", ref _ic[898], Arr(Arr(x0_6022, yA_6025, ((V)(z0_6027)))));
defs_5561.S("<clipPath id=\"").V(cp_6029).S("\"><path d=\"").V(Call(poly_5563, V.Undef, AR_6030)).S("\"/></clipPath>");
s_6031 = JsStrBuf.Local(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(((V)((ToNum(x0_6022) - 12D))), Add(Add(yA_6025, r_6026), ((V)(12D))), ((V)(zb_6028))), Arr(Add(x1_6023, ((V)(12D))), Add(Add(yA_6025, r_6026), ((V)(12D))), ((V)(zb_6028))), Arr(Add(x1_6023, ((V)(12D))), ((V)((ToNum(y0_6024) - 12D))), ((V)(zb_6028))), Arr(((V)((ToNum(x0_6022) - 12D))), ((V)((ToNum(y0_6024) - 12D))), ((V)(zb_6028)))))).S("\" fill=\"url(#").V(id_5555).S("w)\"/>").End());
{
double x_6049 = 0;
x_6049 = (ToNum(x0_6022) - 12D);
while (true) {
if (!(Lt(((V)(x_6049)), Add(x1_6023, ((V)(12D)))))) break;
s_6031.S("<path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(((V)(x_6049)), Add(Add(yA_6025, r_6026), ((V)(12D))), ((V)((zb_6028 + 0.02)))), Arr(((V)((x_6049 + 1.2))), Add(Add(yA_6025, r_6026), ((V)(12D))), ((V)((zb_6028 + 0.02)))), Arr(((V)((x_6049 + 1.2))), ((V)((ToNum(y0_6024) - 12D))), ((V)((zb_6028 + 0.02)))), Arr(((V)(x_6049)), ((V)((ToNum(y0_6024) - 12D))), ((V)((zb_6028 + 0.02))))))).S("\" fill=\"#fff4f4\" opacity=\"0.45\"/>");
x_6049 = (x_6049 + 3D);
}
}
s_6031.V(Call(walls_5571, V.Undef, x0_6022, x1_6023, y0_6024, Add(yA_6025, r_6026), ((V)(zb_6028)), ((V)(z0_6027)), ((V)("#f2c8d0")))).S("<path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(x0_6022, Add(yA_6025, r_6026), ((V)(zb_6028))), Arr(x1_6023, Add(yA_6025, r_6026), ((V)(zb_6028))), Arr(x1_6023, y0_6024, ((V)(zb_6028))), Arr(x0_6022, y0_6024, ((V)(zb_6028)))))).S("\" fill=\"url(#").V(id_5555).S("g)\">").V(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.75;1;0.75")), ((V)(7D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))).S("</path>");
s_6031.V(Add(Call(stand_5583, V.Undef, ((V)(0D)), y0_6024, ((V)((ZC_5448 - 17D))), ((V)(48D))), InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis6058, int _argc6051, V i_6057, V _a6054, V _a6055, V _a6056, V[] _rest6052) => {
return Call(tw_5570, V.Undef, Call(FP_5055, V.Undef, c_5552, Arr(Add(Add(x0_6022, ((V)(4D))), ((V)((ToNum(Call(R_5560, V.Undef)) * 32D)))), Add(Add(y0_6024, ((V)(10D))), ((V)((ToNum(Call(R_5560, V.Undef)) * 60D)))), ((V)(z0_6027)))), ((V)(1.3)), ((V)((3D + (ToNum(i_6057) * 0.6)))), ((V)(((-ToNum(i_6057)) * 1.3))));
}, 1, "", true)), "join", ref _ic[899], ((V)("")))));
s_6031.S("<path d=\"").V(Call(poly_5563, V.Undef, AR_6030)).S("\" fill=\"#fff6f0\" opacity=\"0.07\"/><path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(Add(x0_6022, ((V)(5D))), Add(yA_6025, ((V)(18D))), ((V)(z0_6027))), Arr(Add(x0_6022, ((V)(11D))), Add(yA_6025, ((V)(18D))), ((V)(z0_6027))), Arr(Add(x0_6022, ((V)(3D))), y0_6024, ((V)(z0_6027))), Arr(((V)((ToNum(x0_6022) - 3D))), y0_6024, ((V)(z0_6027)))))).S("\" fill=\"#ffffff\" opacity=\"0.09\"/><path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(Add(x0_6022, ((V)(15D))), Add(yA_6025, ((V)(18D))), ((V)(z0_6027))), Arr(Add(x0_6022, ((V)(17D))), Add(yA_6025, ((V)(18D))), ((V)(z0_6027))), Arr(Add(x0_6022, ((V)(9D))), y0_6024, ((V)(z0_6027))), Arr(Add(x0_6022, ((V)(7D))), y0_6024, ((V)(z0_6027)))))).S("\" fill=\"#ffffff\" opacity=\"0.06\"/>");
@out_5584.S("<g clip-path=\"url(#").V(cp_6029).S(")\">").S(s_6031.Str).S("</g>");
bz_6032 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(AR_6030, "map", ref _ic[900], P2_5562), "join", ref _ic[901], ((V)("L")))).S("Z").End()));
@out_5584.S("<path d=\"").V(bz_6032).S("\" fill=\"none\" stroke=\"#b8882e\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((1.5 * ToNum(k_5556)))))).S("\" stroke-linejoin=\"round\"/><path d=\"").V(bz_6032).S("\" fill=\"none\" stroke=\"#f6dc96\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_5556)))))).S("\" stroke-linejoin=\"round\"/>");
kq_6033 = CallT(FP_5055, V.Undef, c_5552, Arr(((V)(0D)), Add(Add(yA_6025, r_6026), ((V)(0.4))), ((V)((z0_6027 + 0.4)))));
@out_5584.V(Call(el_5566, V.Undef, kq_6033.Get(0), kq_6033.Get(1), ((V)((1.3 * ToNum(k_5556)))), ((V)((1.3 * ToNum(k_5556)))), ((V)("url(#k74b)"))));
}
txt_5585 = Fn((V _arrowThis6070, int _argc6059, V x_6065, V y_6066, V z_6067, V t_6068, V[] _rest6060) => {
V sz_6069 = default;
sz_6069 = (_argc6059 > 4 ? _rest6060[0] : V.Undef);
return ((V)(JsStrBuf.Begin().S("<g transform=\"").V(Call(frame_5050, V.Undef, GetC(c_5552, "p", ref _ic[902]), Arr(x_6065, y_6066, z_6067), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))).S("\"><text text-anchor=\"middle\" font-family=\"Georgia,'Times New Roman',serif\" font-size=\"").V(sz_6069).S("\" fill=\"#8a5a3a\" letter-spacing=\"0.1\">").V(t_6068).S("</text></g>").End()));
}, 5, "", true);
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[904], Fn((V _arrowThis6078, int _argc6071, V sg_6077, V _a6074, V _a6075, V _a6076, V[] _rest6072) => {
return InvokeC((LtN(sg_6077, 0D) ? Arr(((V)("COCOA")), ((V)("SPRINKLES")), ((V)("COOKIES"))) : Arr(((V)("FUDGE")), ((V)("MINTS")), ((V)("TOFFEE")))), "forEach", ref _ic[903], Fn((V _arrowThis6087, int _argc6079, V t_6085, V i_6086, V _a6083, V _a6084, V[] _rest6080) => {
return ((V)(@out_5584.V(Call(txt_5585, V.Undef, Call(sx_5452, V.Undef, sg_6077), ((V)((((YB_5443 + 3D) + (ToNum(i_6086) * 11.6)) + 7.35))), ((V)((ZS_5447 + 1.3))), t_6085, ((V)(1.25)))).Str));
}, 2, "", true));
}, 1, "", true));
@out_5584.V(Add(Call(txt_5585, V.Undef, ((V)((-11.6))), ((V)((YB_5443 + 17.35))), ((V)((ZC_5448 + 1.3))), ((V)("CAKES")), ((V)(1.4))), Call(txt_5585, V.Undef, ((V)(11.6)), ((V)((YB_5443 + 17.35))), ((V)((ZC_5448 + 1.3))), ((V)("TARTS")), ((V)(1.4)))));
{
double xa_6088 = 0;
double xb_6089 = 0;
double N_6090 = 0;
double yT_6091 = 0;
double yBt_6092 = 0;
double zT_6093 = 0;
double zB_6094 = 0;
double sc_6095 = 0;
JsStrBuf a_6096 = null;
Tup ra_6097 = default;
Tup rb_6098 = default;
xa_6088 = (-28D);
xb_6089 = 28D;
N_6090 = 8D;
yT_6091 = ((YB_5443 + HC_5446) - 1D);
yBt_6092 = ((YB_5443 + HC_5446) - 10D);
zT_6093 = (ZC_5448 + 0.2);
zB_6094 = (ZC_5448 + 8D);
sc_6095 = 2.4;
a_6096 = new JsStrBuf(JsStrBuf.Begin().S("<path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(((V)((xa_6088 + 2D))), ((V)((yBt_6092 - 0.5))), ((V)((ZC_5448 + 0.05)))), Arr(((V)((xb_6089 - 2D))), ((V)((yBt_6092 - 0.5))), ((V)((ZC_5448 + 0.05)))), Arr(((V)((xb_6089 - 2D))), ((V)((yBt_6092 - 7D))), ((V)((ZC_5448 + 0.05)))), Arr(((V)((xa_6088 + 2D))), ((V)((yBt_6092 - 7D))), ((V)((ZC_5448 + 0.05))))))).S("\" fill=\"#5a2030\" opacity=\"0.16\" filter=\"url(#").V(id_5555).S("f)\"/>").End());
InvokeC(Arr(Arr(((V)(xa_6088)), Call(face_5053, V.Undef, c_5552, ((V)((-1D))), ((V)(0D)))), Arr(((V)(xb_6089)), Call(face_5053, V.Undef, c_5552, ((V)(1D)), ((V)(0D))))), "forEach", ref _ic[905], Fn((V _arrowThis6110, int _argc6099, V _a6101, V _a6102, V _a6103, V _a6104, V[] _rest6100) => {
V x_6107 = default;
V fv_6109 = default;
{ V _t6105 = ListOf(_a6101);
{ V _t6106 = GetIdx(_t6105, 0D);
x_6107 = _t6106; }
{ V _t6108 = GetIdx(_t6105, 1D);
fv_6109 = _t6108; }
}
if (GtN(fv_6109, 0D)) {
a_6096.S("<path d=\"").V(Call(poly_5563, V.Undef, Arr(Arr(x_6107, ((V)(yT_6091)), ((V)(zT_6093))), Arr(x_6107, ((V)(yBt_6092)), ((V)(zB_6094))), Arr(x_6107, ((V)(yBt_6092)), ((V)(zT_6093)))))).S("\" fill=\"").V(Call(shade_10, V.Undef, PK_5440, ((V)(0.8)))).S("\"/>");
}
return default;
}, 1, "", true));
{
double i_6111 = 0;
i_6111 = 0D;
while (true) {
if (!((i_6111 < N_6090))) break;
double u0_6113 = 0;
double u1_6114 = 0;
V col_6115 = default;
V d_6116 = default;
u0_6113 = (xa_6088 + (((xb_6089 - xa_6088) * i_6111) / N_6090));
u1_6114 = (xa_6088 + (((xb_6089 - xa_6088) * (i_6111 + 1D)) / N_6090));
col_6115 = (NumTruthy((i_6111 % 2D)) ? ((V)("#fff7ec")) : PK_5440);
d_6116 = Call(poly_5563, V.Undef, InvokeC(Arr(Arr(((V)(u0_6113)), ((V)(yT_6091)), ((V)(zT_6093))), Arr(((V)(u1_6114)), ((V)(yT_6091)), ((V)(zT_6093)))), "concat", ref _ic[906], Call(rep_18, V.Undef, ((V)(9D)), FnTup((V _arrowThis6124, int _argc6117, V j_6123, V _a6120, V _a6121, V _a6122, V[] _rest6118) => {
double t_6125 = 0;
t_6125 = ((ToNum(j_6123) / 8D) * PI_11);
return new Tup(((V)((u1_6114 - ((u1_6114 - u0_6113) * (0.5 - (0.5 * FdLibm.Cos(t_6125))))))), ((V)((yBt_6092 - (FdLibm.Sin(t_6125) * sc_6095)))), ((V)(zB_6094)));
return default;
}, 1, "", true))));
a_6096.S("<path d=\"").V(d_6116).S("\" fill=\"").V(col_6115).S("\"/><path d=\"").V(d_6116).S("\" fill=\"url(#").V(id_5555).S("a)\"/>");
i_6111++;
}
}
a_6096.S("<path d=\"M").V(Call(P2_5562, V.Undef, Arr(((V)(xa_6088)), ((V)(yBt_6092)), ((V)(zB_6094))))).S("L").V(Call(P2_5562, V.Undef, Arr(((V)(xb_6089)), ((V)(yBt_6092)), ((V)(zB_6094))))).S("\" stroke=\"#e890a4\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_5556)))))).S("\" opacity=\"0.7\"/>");
ra_6097 = CallT(FP_5055, V.Undef, c_5552, Arr(((V)((xa_6088 - 1.2))), ((V)(yT_6091)), ((V)((zT_6093 + 0.3)))));
rb_6098 = CallT(FP_5055, V.Undef, c_5552, Arr(((V)((xb_6089 + 1.2))), ((V)(yT_6091)), ((V)((zT_6093 + 0.3)))));
a_6096.S("<path d=\"M").V(Call(f1_16, V.Undef, ra_6097.Get(0))).S(" ").V(Call(f1_16, V.Undef, ra_6097.Get(1))).S("L").V(Call(f1_16, V.Undef, rb_6098.Get(0))).S(" ").V(Call(f1_16, V.Undef, rb_6098.Get(1))).S("\" stroke=\"#b8882e\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((1.1 * ToNum(k_5556)))))).S("\" stroke-linecap=\"round\"/><path d=\"M").V(Call(f1_16, V.Undef, ra_6097.Get(0))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(ra_6097.Get(1)) - (0.3 * ToNum(k_5556))))))).S("L").V(Call(f1_16, V.Undef, rb_6098.Get(0))).S(" ").V(Call(f1_16, V.Undef, ((V)((ToNum(rb_6098.Get(1)) - (0.3 * ToNum(k_5556))))))).S("\" stroke=\"#fff0b8\" stroke-width=\"").V(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_5556)))))).S("\" opacity=\"0.8\"/>").V(Call(el_5566, V.Undef, ra_6097.Get(0), ra_6097.Get(1), ((V)((1D * ToNum(k_5556)))), ((V)((1D * ToNum(k_5556)))), ((V)("url(#k74b)")))).V(Call(el_5566, V.Undef, rb_6098.Get(0), rb_6098.Get(1), ((V)((1D * ToNum(k_5556)))), ((V)((1D * ToNum(k_5556)))), ((V)("url(#k74b)"))));
@out_5584.S(a_6096.Str);
}
return NewObj(2).Put("defs", ((V)(defs_5561.Str))).Put("front", ((V)(@out_5584.Str))).V;
return default;
}, 1, "fx", true)).V;
return default;
}, 1, "", true));
}
{
V sp3_6126 = default;
V xe_6127 = default;
V SERIF_6128 = default;
V HAND_6129 = default;
V SANS_6130 = default;
V shW_6131 = default;
V sHook_6132 = default;
sp3_6126 = Fn((V _arrowThis6143, int _argc6133, V C_6139, V q_6140, V r_6141, V col_6142, V[] _rest6134) => {
V c_6144 = default;
c_6144 = InvokeC(C_6139, "P", ref _ic[907], q_6140);
return ((V)(JsStrBuf.Begin().V(InvokeC(H_12, "sph", ref _ic[908], C_6139, q_6140, r_6141, col_6142)).S(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, GetIdx(c_6144, 0D))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, GetIdx(c_6144, 1D))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_6141) * ToNum(GetC(C_6139, "k", ref _ic[909]))))))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_10, V.Undef, col_6142, ((V)(0.4)))), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.22 * ToNum(GetC(C_6139, "k", ref _ic[910]))))))), "\" opacity=\"0.7\"/>")).End()));
return default;
}, 4, "", true);
xe_6127 = Fn((V _arrowThis6152, int _argc6145, V s_6151, V _a6148, V _a6149, V _a6150, V[] _rest6146) => {
return InvokeC(InvokeC(InvokeC(InvokeC(((V)(ToStrS(s_6151))), "replace", ref _ic[911], NewRegExp(RX5, "&", "g"), ((V)("&amp;"))), "replace", ref _ic[912], NewRegExp(RX4, "<", "g"), ((V)("&lt;"))), "replace", ref _ic[913], NewRegExp(RX3, ">", "g"), ((V)("&gt;"))), "replace", ref _ic[914], NewRegExp(RX2, "\"", "g"), ((V)("&quot;")));
}, 1, "", true);
SERIF_6128 = ((V)("Georgia,'Times New Roman',serif"));
HAND_6129 = ((V)("'Segoe Print','Comic Sans MS','Marker Felt',cursive"));
SANS_6130 = ((V)("Arial,Helvetica,sans-serif"));
shW_6131 = Fn((V _arrowThis6166, int _argc6153, V C_6159, V x_6160, V y_6161, V w_6162, V[] _rest6154) => {
V h_6163 = default;
V rx_6164 = default;
V op_6165 = default;
h_6163 = (_argc6153 > 4 ? _rest6154[0] : V.Undef);
rx_6164 = (_argc6153 > 5 ? _rest6154[1] : V.Undef);
op_6165 = (_argc6153 > 6 ? _rest6154[2] : V.Undef);
return Call(WD_4190, V.Undef, C_6159, Add(x_6160, ((V)(1.4))), ((V)((ToNum(y_6161) - 2.2))), ((V)(0.05)), ((V)(string.Concat("<rect width=\"", ToStr(Call(f1_16, V.Undef, w_6162)), "\" height=\"", ToStr(Call(f1_16, V.Undef, h_6163)), "\" rx=\"", ToStr((rx_6164 is var _t6167 && Truthy(_t6167) ? _t6167 : ((V)(1D)))), "\" fill=\"#000000\" opacity=\"", ToStr((op_6165 is var _t6168 && Truthy(_t6168) ? _t6168 : ((V)(0.3)))), "\" filter=\"url(#m10b3)\"/>"))));
}, 7, "", true);
sHook_6132 = Fn((V _arrowThis6181, int _argc6169, V C_6175, V x_6176, V yT_6177, V z_6178, V[] _rest6170) => {
V sc_6179 = default;
V col_6180 = default;
sc_6179 = (_argc6169 > 4 ? _rest6170[0] : V.Undef);
col_6180 = (_argc6169 > 5 ? _rest6170[1] : V.Undef);
return Call(WD_4190, V.Undef, C_6175, x_6176, yT_6177, z_6178, ((V)(string.Concat("<g transform=\"scale(", ToStr(sc_6179), ")\"><path d=\"M-1.2 1.4C-1.2 -0.4 1.2 -0.4 1.2 1.2V3.6C1.2 5.8 -1.2 5.8 -1.2 4.2\" stroke=\"", ToStr(col_6180), "\" stroke-width=\"0.5\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M-0.9 1.2C-0.9 0 0.9 0 0.9 1\" stroke=\"#ffffff\" stroke-width=\"0.15\" fill=\"none\" opacity=\"0.4\"/></g>"))));
}, 6, "", true);
Set(N_70, "menus27", Fn((V _arrowThis6189, int _argc6182, V S_6188, V _a6185, V _a6186, V _a6187, V[] _rest6183) => {
V D_6190 = default;
D_6190 = NewObj(5).Put("w", ((V)(86D))).Put("d", ((V)(12D))).Put("mount", ((V)("wall"))).Put("elev", ((V)(44D))).Put("build", Fn((V _arrowThis6197, int _argc6191, V _a6193, V _a6194, V _a6195, V _a6196, V[] _rest6192) => {
return Arr();
}, 0, "build", true)).V;
Set(D_6190, "fx", Fn((V _arrowThis6205, int _argc6198, V ctx_6204, V _a6201, V _a6202, V _a6203, V[] _rest6199) => {
V C_6206 = default;
V R_6207 = default;
V k_6208 = default;
double RY_6209 = 0;
double RZ_6210 = 0;
double RR_6211 = 0;
V ln_6212 = default;
V pr_6213 = default;
V paper_6214 = default;
V pin_6215 = default;
V s_6216 = default;
V A_6217 = default;
V B_6218 = default;
V Cf_6219 = default;
V Dc_6220 = default;
V rollCap_6221 = default;
V flw_6222 = default;
double SW_6223 = 0;
double SHh_6224 = 0;
V tear_6225 = default;
V sh_6226 = default;
C_6206 = Call(camW_4185, V.Undef, ctx_6204);
R_6207 = Call(rng_13, V.Undef, ((V)("menus27")));
k_6208 = GetC(C_6206, "k", ref _ic[915]);
RY_6209 = 6D;
RZ_6210 = 6.4;
RR_6211 = 5.2;
Call(ext_4191, V.Undef, C_6206, Arr(Arr(((V)((-44D))), ((V)(50D)), ((V)(0D))), Arr(((V)(44D)), ((V)((-17D))), ((V)(0D))), Arr(((V)(44D)), ((V)((-17D))), ((V)(12D)))));
ln_6212 = Fn((V _arrowThis6239, int _argc6227, V x_6233, V y_6234, V w_6235, V n_6236, V[] _rest6228) => {
V dy_6237 = default;
V col_6238 = default;
dy_6237 = (_argc6227 > 4 ? _rest6228[0] : V.Undef);
col_6238 = (_argc6227 > 5 ? _rest6228[1] : V.Undef);
return InvokeC(Call(rep_18, V.Undef, n_6236, Fn((V _arrowThis6247, int _argc6240, V i_6246, V _a6243, V _a6244, V _a6245, V[] _rest6241) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, x_6233)), "\" y=\"", ToStr(Call(f1_16, V.Undef, Add(y_6234, ((V)((ToNum(i_6246) * ToNum(dy_6237))))))), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(w_6235) * (0.5 + (ToNum(Call(R_6207, V.Undef)) * 0.5))))))), "\" height=\"0.42\" fill=\"", ToStr((col_6238 is var _t6248 && Truthy(_t6248) ? _t6248 : ((V)("#3a3430")))), "\" opacity=\"0.55\"/>")));
}, 1, "", true)), "join", ref _ic[916], ((V)("")));
}, 6, "", true);
pr_6213 = Fn((V _arrowThis6259, int _argc6249, V x_6255, V y_6256, V n_6257, V dy_6258, V[] _rest6250) => {
return InvokeC(Call(rep_18, V.Undef, n_6257, Fn((V _arrowThis6267, int _argc6260, V i_6266, V _a6263, V _a6264, V _a6265, V[] _rest6261) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, x_6255)), "\" y=\"", ToStr(Call(f1_16, V.Undef, Add(y_6256, ((V)((ToNum(i_6266) * ToNum(dy_6258))))))), "\" width=\"1.8\" height=\"0.42\" fill=\"#3a3430\" opacity=\"0.65\"/>")));
}, 1, "", true)), "join", ref _ic[917], ((V)("")));
}, 4, "", true);
paper_6214 = Fn((V _arrowThis6281, int _argc6268, V x_6274, V y_6275, V z_6276, V w_6277, V[] _rest6269) => {
V h_6278 = default;
V rot_6279 = default;
V body_6280 = default;
h_6278 = (_argc6268 > 4 ? _rest6269[0] : V.Undef);
rot_6279 = (_argc6268 > 5 ? _rest6269[1] : V.Undef);
body_6280 = (_argc6268 > 6 ? _rest6269[2] : V.Undef);
return Call(WD_4190, V.Undef, C_6206, x_6274, y_6275, z_6276, ((V)(string.Concat("<g transform=\"rotate(", ToStr(rot_6279), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(w_6277) / 2D))))), " 0)\"><rect x=\"0.5\" y=\"0.9\" width=\"", ToStr(w_6277), "\" height=\"", ToStr(h_6278), "\" fill=\"#000000\" opacity=\"0.22\" filter=\"url(#m12b1)\"/>", ToStr(body_6280), "</g>"))));
}, 7, "", true);
pin_6215 = Fn((V _arrowThis6291, int _argc6282, V x_6288, V y_6289, V col_6290, V _a6287, V[] _rest6283) => {
return Add(Add(Call(cyl3_4189, V.Undef, C_6206, Arr(x_6288, y_6289, ((V)(0.2))), Arr(x_6288, y_6289, ((V)(0.9))), ((V)(0.22)), ((V)("#c8ccd0")), NewObj(1).Put("n", ((V)(8D))).V), Call(cyl3_4189, V.Undef, C_6206, Arr(x_6288, y_6289, ((V)(0.9))), Arr(x_6288, y_6289, ((V)(2D))), ((V)(0.95)), col_6290, NewObj(3).Put("n", ((V)(14D))).Put("mat", ((V)("gloss"))).Put("r2", ((V)(0.7))).V)), Call(sp3_6126, V.Undef, C_6206, Arr(x_6288, y_6289, ((V)(2.3))), ((V)(0.85)), col_6290));
}, 3, "", true);
s_6216 = Call(WD_4190, V.Undef, C_6206, ((V)((-34D))), ((V)(33D)), ((V)(0.04)), ((V)("<circle r=\"0.35\" fill=\"#3a3028\" opacity=\"0.6\"/><circle cx=\"0.7\" cy=\"0.5\" r=\"0.6\" fill=\"#000000\" opacity=\"0.06\"/>")));
A_6217 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect width=\"22\" height=\"30\" fill=\"#f8f4ea\"/><rect width=\"22\" height=\"7\" fill=\"#c8302a\"/><text x=\"11\" y=\"4.2\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_6128), "\" font-weight=\"700\" font-size=\"3\" fill=\"#fff6e0\">TONY'S</text><text x=\"11\" y=\"6.3\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6130), "\" font-weight=\"700\" font-size=\"1.5\" fill=\"#ffe08a\" letter-spacing=\"0.3\">PIZZA \u00b7 SUBS</text>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(11D)), Fn((V _arrowThis6299, int _argc6292, V i_6298, V _a6295, V _a6296, V _a6297, V[] _rest6293) => {
return ((V)(string.Concat("<rect x=\"", NumStr((ToNum(i_6298) * 2D)), "\" y=\"7\" width=\"1\" height=\"1\" fill=\"#2f7a3a\"/><rect x=\"", NumStr(((ToNum(i_6298) * 2D) + 1D)), "\" y=\"7\" width=\"1\" height=\"1\" fill=\"#ffffff\"/>")));
}, 1, "", true)), "join", ref _ic[918], ((V)("")))).S("<circle cx=\"6.5\" cy=\"13\" r=\"3.6\" fill=\"#e0a040\"/><circle cx=\"6.5\" cy=\"13\" r=\"3\" fill=\"#d84a2a\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis6307, int _argc6300, V i_6306, V _a6303, V _a6304, V _a6305, V[] _rest6301) => {
double a_6308 = 0;
a_6308 = (((ToNum(i_6306) / 6D) * PI_11) * 2D);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((6.5 + (FdLibm.Cos(a_6308) * 1.7)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((13D + (FdLibm.Sin(a_6308) * 1.7)))))), "\" r=\"0.55\" fill=\"#9a2018\"/>")));
return default;
}, 1, "", true)), "join", ref _ic[919], ((V)("")))).S("<circle cx=\"6.5\" cy=\"13\" r=\"0.7\" fill=\"#f6e0a0\"/>").V(Call(ln_6212, V.Undef, ((V)(11.5)), ((V)(10.5)), ((V)(8D)), ((V)(5D)), ((V)(1.4)))).V(Call(ln_6212, V.Undef, ((V)(2D)), ((V)(18.5)), ((V)(14D)), ((V)(8D)), ((V)(1.3)))).V(Call(pr_6213, V.Undef, ((V)(18.2)), ((V)(18.5)), ((V)(8D)), ((V)(1.3)))).S("<rect x=\"7.33\" width=\"7.34\" height=\"30\" fill=\"#000000\" opacity=\"0.05\"/><path d=\"M7.33 0V30M14.67 0V30\" stroke=\"#c8bca4\" stroke-width=\"0.25\"/>").S("<ellipse cx=\"16\" cy=\"24\" rx=\"3.4\" ry=\"2.4\" fill=\"#d89a3a\" opacity=\"0.3\"/><ellipse cx=\"16.6\" cy=\"24.4\" rx=\"2\" ry=\"1.4\" fill=\"#c88a2a\" opacity=\"0.25\"/>").S(string.Concat("<text x=\"11\" y=\"28.6\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6130), "\" font-weight=\"700\" font-size=\"1.5\" fill=\"#c8302a\">555-0142</text>")).End()));
s_6216 = Add(s_6216, Call(paper_6214, V.Undef, ((V)((-41D))), ((V)(46D)), ((V)(0.1)), ((V)(22D)), ((V)(30D)), ((V)((-3D))), A_6217));
B_6218 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect width=\"20\" height=\"27\" fill=\"#c42a24\"/><rect x=\"1\" y=\"1\" width=\"18\" height=\"25\" fill=\"none\" stroke=\"#e8c050\" stroke-width=\"0.4\"/><rect x=\"2\" y=\"7.4\" width=\"16\" height=\"17.4\" fill=\"#fbf2dc\"/>", "")).S(string.Concat("<text x=\"10\" y=\"4.4\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_6128), "\" font-weight=\"700\" font-size=\"2.8\" fill=\"#f4d060\">GOLDEN WOK</text><text x=\"10\" y=\"6.4\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6130), "\" font-size=\"1.2\" fill=\"#f8e0a0\" letter-spacing=\"0.2\">FREE DELIVERY</text>")).S("<path d=\"M13.2 9.4h4.2l-0.6 4.2h-3z\" fill=\"#ffffff\" stroke=\"#8a2a20\" stroke-width=\"0.2\"/><path d=\"M14.4 9.4q0.9 -1.6 1.8 0\" stroke=\"#8a2a20\" stroke-width=\"0.2\" fill=\"none\"/>").V(Call(ln_6212, V.Undef, ((V)(3D)), ((V)(9.4)), ((V)(9D)), ((V)(4D)), ((V)(1.2)))).V(Call(ln_6212, V.Undef, ((V)(3D)), ((V)(15D)), ((V)(11D)), ((V)(7D)), ((V)(1.3)))).V(Call(pr_6213, V.Undef, ((V)(15.4)), ((V)(15D)), ((V)(7D)), ((V)(1.3)))).S(string.Concat("<text x=\"10\" y=\"25.4\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6130), "\" font-weight=\"700\" font-size=\"1.3\" fill=\"#f4d060\">LUNCH SPECIAL #7</text>")).End()));
s_6216 = Add(s_6216, Call(paper_6214, V.Undef, ((V)((-19D))), ((V)(47D)), ((V)(0.15)), ((V)(20D)), ((V)(27D)), ((V)(4D)), B_6218));
Cf_6219 = ((V)(JsStrBuf.Begin().S(string.Concat("<g>", ToStr(Call(at_47, V.Undef, ((V)("rotate")), ((V)("-0.6 9 0;0.8 9 0;-0.6 9 0")), ((V)(7D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "<rect width=\"18\" height=\"16.4\" fill=\"#f6d84a\"/><text x=\"9\" y=\"4.6\" text-anchor=\"middle\" font-family=\"", ToStr(HAND_6129), "\" font-weight=\"700\" font-size=\"3.3\" fill=\"#2f7a3a\">Taco Loco</text>")).S("<path d=\"M4 12a5 5 0 0 1 10 0z\" fill=\"#e8b040\" stroke=\"#b07a20\" stroke-width=\"0.3\"/><path d=\"M5 11.6q1 -2.4 2 -1.2q1 -2 2 -0.4q1 -1.8 2.2 0q0.8 -1 1.8 1.6\" fill=\"#6ab04a\"/><circle cx=\"7.2\" cy=\"10.4\" r=\"0.6\" fill=\"#d84a2a\"/><circle cx=\"10.6\" cy=\"10.2\" r=\"0.6\" fill=\"#d84a2a\"/>").V(Call(ln_6212, V.Undef, ((V)(2.4)), ((V)(13.4)), ((V)(13D)), ((V)(2D)), ((V)(1.2)), ((V)("#2a3a20")))).S(string.Concat("<g>", ToStr(Call(at_47, V.Undef, ((V)("rotate")), ((V)("0 0 16.4;4 0 16.4;-1 0 16.4;0 0 16.4")), ((V)(5.2)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(3D))))), "<path d=\"M0 16.4H18V21.4L16.6 22L15 21.3L13 22H0Z\" fill=\"#f8e070\"/><path d=\"M0 16.5H18\" stroke=\"#3a3020\" stroke-width=\"0.2\" stroke-dasharray=\"0.6 0.4\"/><text x=\"9\" y=\"19.4\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6130), "\" font-weight=\"700\" font-size=\"1.9\" fill=\"#c83a2a\">$2 OFF</text><text x=\"9\" y=\"21\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6130), "\" font-size=\"0.9\" fill=\"#3a3020\">any 3 tacos \u00b7 Tue only</text></g>")).S("<rect x=\"5\" y=\"-1.4\" width=\"8\" height=\"3\" fill=\"#f2eedc\" opacity=\"0.6\" transform=\"rotate(-4 9 0)\"/><path d=\"M5.2 -1.2v2.8M12.8 -1.6v2.8\" stroke=\"#ffffff\" stroke-width=\"0.15\" opacity=\"0.7\"/></g>").End()));
s_6216 = Add(s_6216, Call(paper_6214, V.Undef, ((V)((-1D))), ((V)(42D)), ((V)(0.2)), ((V)(18D)), ((V)(16.4)), ((V)((-5D))), Cf_6219));
Dc_6220 = ((V)(string.Concat("<rect width=\"14\" height=\"9\" fill=\"#fff8ee\"/><rect x=\"0.4\" y=\"0.4\" width=\"13.2\" height=\"8.2\" fill=\"none\" stroke=\"#c83a2a\" stroke-width=\"0.3\" stroke-dasharray=\"0.8 0.5\"/><text x=\"7\" y=\"3.4\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_6128), "\" font-weight=\"700\" font-size=\"1.8\" fill=\"#6a3a1a\">BURGER BARN</text><text x=\"7\" y=\"6.4\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6130), "\" font-weight=\"700\" font-size=\"2.2\" fill=\"#c83a2a\">2 for $5</text><path d=\"M10 7.6l2.6 -1\" stroke=\"#8a6a4a\" stroke-width=\"0.2\" opacity=\"0.5\"/>")));
s_6216 = Add(s_6216, Call(paper_6214, V.Undef, ((V)(19D)), ((V)(45D)), ((V)(0.25)), ((V)(14D)), ((V)(9D)), ((V)(7D)), Dc_6220));
s_6216 = Add(s_6216, Call(paper_6214, V.Undef, ((V)(25D)), ((V)(33D)), ((V)(0.3)), ((V)(9D)), ((V)(9D)), ((V)((-4D))), ((V)(string.Concat("<rect width=\"9\" height=\"9\" fill=\"#f6a8c4\"/><rect width=\"9\" height=\"1.6\" fill=\"#e890b0\"/><text x=\"4.5\" y=\"4.6\" text-anchor=\"middle\" font-family=\"", ToStr(HAND_6129), "\" font-size=\"1.7\" fill=\"#3a2a6a\">pizza</text><text x=\"4.5\" y=\"7\" text-anchor=\"middle\" font-family=\"", ToStr(HAND_6129), "\" font-weight=\"700\" font-size=\"2\" fill=\"#3a2a6a\">Fri!</text>")))));
s_6216 = Add(s_6216, Add(Add(Call(pin_6215, V.Undef, ((V)((-30D))), ((V)(44.4)), ((V)("#d83a2a"))), Call(pin_6215, V.Undef, ((V)((-8.6))), ((V)(45.4)), ((V)("#2f6ad0")))), Call(pin_6215, V.Undef, ((V)(26D)), ((V)(43.4)), ((V)("#3aa050")))));
s_6216 = Add(s_6216, Call(shW_6131, V.Undef, C_6206, ((V)((-19D))), ((V)((RY_6209 + 4D))), ((V)(38D)), ((V)(10D)), ((V)(4D)), ((V)(0.2))));
InvokeC(Arr(((V)((-21D))), ((V)(21D))), "forEach", ref _ic[920], Fn((V _arrowThis6316, int _argc6309, V x_6315, V _a6312, V _a6313, V _a6314, V[] _rest6310) => {
s_6216 = Add(s_6216, Add(Add(Call(box3_4188, V.Undef, C_6206, NewObj(7).Put("c", Arr(x_6315, ((V)((RY_6209 - 5D))), ((V)(0.6)))).Put("w", ((V)(3.6))).Put("h", ((V)(9D))).Put("d", ((V)(1.2))).Put("col", ((V)("#eceae0"))).Put("r", ((V)(0.6))).Put("dec", (GtN(x_6315, 0D) ? NewObj(1).Put("f", ((V)("<path d=\"M0.6 2.6L1.6 4.2L1.2 5.4L2.4 7\" stroke=\"#7a766e\" stroke-width=\"0.2\" fill=\"none\"/>"))).V : V.Null)).V), Call(cyl3_4189, V.Undef, C_6206, Arr(x_6315, ((V)((RY_6209 - 7.4))), ((V)(1.2))), Arr(x_6315, ((V)((RY_6209 - 7.4))), ((V)(1.5))), ((V)(0.5)), ((V)("#b8bcc0")), NewObj(1).Put("n", ((V)(10D))).V)), Call(box3_4188, V.Undef, C_6206, NewObj(6).Put("c", Arr(x_6315, ((V)((RY_6209 - 1.3))), ((V)(3.8)))).Put("w", ((V)(2.2))).Put("h", ((V)(2.6))).Put("d", ((V)(5.2))).Put("col", ((V)("#eceae0"))).Put("r", ((V)(0.4))).V)));
return default;
}, 1, "", true));
s_6216 = Add(s_6216, Call(box3_4188, V.Undef, C_6206, NewObj(7).Put("c", Arr(((V)(21D)), ((V)((RY_6209 - 1.6))), ((V)(3.6)))).Put("w", ((V)(2.7))).Put("h", ((V)(3.2))).Put("d", ((V)(4.2))).Put("col", ((V)("#9ea1a6"))).Put("r", ((V)(0.3))).Put("dec", NewObj(2).Put("f", ((V)("<path d=\"M0.2 0.8L2.4 1.2M0.3 2.2L2.5 1.9\" stroke=\"#ffffff\" stroke-width=\"0.15\" opacity=\"0.5\"/>"))).Put("t", ((V)("<path d=\"M0.4 0.6L2.2 1.4M0.3 2.8L2.4 2.4\" stroke=\"#6a6c70\" stroke-width=\"0.15\"/>"))).V).V));
s_6216 = Add(s_6216, Call(cyl3_4189, V.Undef, C_6206, Arr(((V)((-21D))), ((V)(RY_6209)), ((V)(RZ_6210))), Arr(((V)(21D)), ((V)(RY_6209)), ((V)(RZ_6210))), ((V)(0.55)), ((V)("#d8d6cc")), NewObj(1).Put("n", ((V)(10D))).V));
rollCap_6221 = Fn((V _arrowThis6324, int _argc6317, V cr_6323, V _a6320, V _a6321, V _a6322, V[] _rest6318) => {
return ((V)(JsStrBuf.Begin().S(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, cr_6323)), "\" fill=\"#f2efe6\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis6332, int _argc6325, V i_6331, V _a6328, V _a6329, V _a6330, V[] _rest6326) => {
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6323) * (0.36 + (ToNum(i_6331) * 0.12))))))), "\" fill=\"none\" stroke=\"#d6d0c2\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6323) * 0.015))))), "\"/>")));
}, 1, "", true)), "join", ref _ic[921], ((V)("")))).S(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6323) * 0.3))))), "\" fill=\"#b88a58\"/><circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6323) * 0.23))))), "\" fill=\"#4a3628\"/>")).End()));
}, 1, "", true);
s_6216 = Add(s_6216, Call(cyl3_4189, V.Undef, C_6206, Arr(((V)((-18.4))), ((V)(RY_6209)), ((V)(RZ_6210))), Arr(((V)(18.4)), ((V)(RY_6209)), ((V)(RZ_6210))), ((V)(RR_6211)), ((V)("#f8f6f0")), NewObj(3).Put("n", ((V)(30D))).Put("capCol", ((V)("#f0ede4"))).Put("cap", rollCap_6221).V));
flw_6222 = Fn((V _arrowThis6342, int _argc6333, V x_6339, V y_6340, V sc_6341, V _a6338, V[] _rest6334) => {
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(f1_16, V.Undef, x_6339)), " ", ToStr(Call(f1_16, V.Undef, y_6340)), ") scale(", ToStr(Call(f1_16, V.Undef, sc_6341)), ")\"><circle cx=\"-0.35\" r=\"0.3\" fill=\"#8aa6d8\"/><circle cx=\"0.35\" r=\"0.3\" fill=\"#8aa6d8\"/><circle cy=\"-0.35\" r=\"0.3\" fill=\"#8aa6d8\"/><circle cy=\"0.35\" r=\"0.3\" fill=\"#8aa6d8\"/><circle r=\"0.22\" fill=\"#f2d04a\"/></g>")));
}, 3, "", true);
s_6216 = Add(s_6216, InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis6349, int _argc6343, V _a6345, V _a6346, V _a6347, V _a6348, V[] _rest6344) => {
double x_6350 = 0;
double a_6351 = 0;
V p_6352 = default;
x_6350 = ((-17D) + (ToNum(Call(R_6207, V.Undef)) * 34D));
a_6351 = ((ToNum(Call(R_6207, V.Undef)) - 0.3) * 1.8);
p_6352 = InvokeC(C_6206, "P", ref _ic[922], Arr(((V)(x_6350)), ((V)((RY_6209 + (RR_6211 * FdLibm.Sin(a_6351))))), ((V)((RZ_6210 + (RR_6211 * FdLibm.Cos(a_6351)))))));
return Call(flw_6222, V.Undef, GetIdx(p_6352, 0D), GetIdx(p_6352, 1D), ((V)((ToNum(k_6208) * (0.5 + (0.5 * FdLibm.Cos(a_6351)))))));
return default;
}, 0, "", true)), "join", ref _ic[923], ((V)(""))));
s_6216 = Add(s_6216, Call(line3_4195, V.Undef, C_6206, Arr(Arr(((V)((-18.4))), ((V)((RY_6209 + (RR_6211 * FdLibm.Sin(1D))))), ((V)((RZ_6210 + (RR_6211 * FdLibm.Cos(1D)))))), Arr(((V)(18.4)), ((V)((RY_6209 + (RR_6211 * FdLibm.Sin(1D))))), ((V)((RZ_6210 + (RR_6211 * FdLibm.Cos(1D))))))), ((V)(0.14)), ((V)("#c8c2b4")), ((V)(string.Concat("stroke-dasharray=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_6208)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(k_6208)))))), "\"")))));
SW_6223 = 36.8;
SHh_6224 = 19D;
tear_6225 = Call(rep_18, V.Undef, ((V)(13D)), FnTup((V _arrowThis6360, int _argc6353, V i_6359, V _a6356, V _a6357, V _a6358, V[] _rest6354) => {
return new Tup(((V)((SW_6223 - ((ToNum(i_6359) * SW_6223) / 12D)))), ((V)(((SHh_6224 + (NumTruthy((ToNum(i_6359) % 2D)) ? 0.9 : 0D)) + (ToNum(Call(R_6207, V.Undef)) * 0.7)))));
}, 1, "", true));
sh_6226 = ((V)(JsStrBuf.Begin().S(string.Concat("<path d=\"M0 0H", NumStr(SW_6223), ToStr(InvokeC(InvokeC(tear_6225, "map", ref _ic[924], Fn((V _arrowThis6368, int _argc6361, V p_6367, V _a6364, V _a6365, V _a6366, V[] _rest6362) => {
return ((V)(JsStrBuf.Begin().S("L").V(Call(f1_16, V.Undef, GetIdx(p_6367, 0D))).S(" ").V(Call(f1_16, V.Undef, GetIdx(p_6367, 1D))).End()));
}, 1, "", true)), "join", ref _ic[925], ((V)("")))), "Z\" fill=\"#faf8f2\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(60D)), Fn((V _arrowThis6376, int _argc6369, V i_6375, V _a6372, V _a6373, V _a6374, V[] _rest6370) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.5 + ((ToNum(i_6375) % 12D) * 3.05)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.6 + (System.Math.Floor((ToNum(i_6375) / 12D)) * 3.4)))))), "\" r=\"0.2\" fill=\"#e4e0d4\"/>")));
}, 1, "", true)), "join", ref _ic[926], ((V)("")))).V(InvokeC(Call(rep_18, V.Undef, ((V)(10D)), Fn((V _arrowThis6383, int _argc6377, V _a6379, V _a6380, V _a6381, V _a6382, V[] _rest6378) => {
return Call(flw_6222, V.Undef, ((V)((1.5 + (ToNum(Call(R_6207, V.Undef)) * 33.8)))), ((V)((2D + (ToNum(Call(R_6207, V.Undef)) * 15.6)))), ((V)(0.9)));
}, 0, "", true)), "join", ref _ic[927], ((V)("")))).S(string.Concat("<path d=\"M0 9.6H", NumStr(SW_6223), "\" stroke=\"#c8c2b4\" stroke-width=\"0.16\" stroke-dasharray=\"0.6 0.4\"/>")).S(string.Concat("<rect width=\"", NumStr(SW_6223), "\" height=\"2.6\" fill=\"url(#k04s)\"/><ellipse cx=\"27\" cy=\"13.6\" rx=\"1.3\" ry=\"1.7\" fill=\"#d8b060\" opacity=\"0.22\"/><path d=\"M", NumStr((SW_6223 - 0.2)), " 0V", NumStr(SHh_6224), "\" stroke=\"#d8d4c8\" stroke-width=\"0.3\"/>")).End()));
s_6216 = Add(s_6216, Call(swayAt_4196, V.Undef, C_6206, Arr(((V)(0D)), ((V)(RY_6209)), ((V)((RZ_6210 + RR_6211)))), ((V)(1.4)), ((V)(5.2)), ((V)(0.4)), Call(WD_4190, V.Undef, C_6206, ((V)(((-SW_6223) / 2D))), ((V)(RY_6209)), ((V)(((RZ_6210 + RR_6211) + 0.05))), sh_6226)));
return NewObj(3).Put("defs", ((V)(JsStrBuf.Begin().V(DEF19_4192).S("<defs><linearGradient id=\"k04s\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.2\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0\"/></linearGradient></defs>").End()))).Put("front", s_6216).Put("bb", InvokeC(C_6206, "bb", ref _ic[928], ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_6190;
return default;
}, 1, "", true));
Set(N_70, "knife27", Fn((V _arrowThis6391, int _argc6384, V S_6390, V _a6387, V _a6388, V _a6389, V[] _rest6385) => {
V D_6392 = default;
D_6392 = NewObj(5).Put("w", ((V)(100D))).Put("d", ((V)(10D))).Put("mount", ((V)("wall"))).Put("elev", ((V)(44D))).Put("build", Fn((V _arrowThis6399, int _argc6393, V _a6395, V _a6396, V _a6397, V _a6398, V[] _rest6394) => {
return Arr();
}, 0, "build", true)).V;
Set(D_6392, "fx", Fn((V _arrowThis6407, int _argc6400, V ctx_6406, V _a6403, V _a6404, V _a6405, V[] _rest6401) => {
V C_6408 = default;
V R_6409 = default;
V id_6410 = default;
double Y0_6411 = 0;
V PN_6412 = default;
V NL_6413 = default;
V CH_6414 = default;
V items_6415 = default;
JsStrBuf chalk_6416 = null;
V ghost_6417 = default;
V msk_6418 = default;
V grain_6419 = default;
V face_6420 = default;
V bd_6421 = default;
V tw_6422 = default;
V s_6423 = default;
V bg_6424 = default;
V KN_6425 = default;
C_6408 = Call(camW_4185, V.Undef, ctx_6406);
R_6409 = Call(rng_13, V.Undef, ((V)("knife27")));
id_6410 = InvokeC(C_6408, "u", ref _ic[929], ((V)("k24")));
Y0_6411 = 10D;
PN_6412 = ((V)("#c8965a"));
NL_6413 = Arr(((V)((-25D))), ((V)(54D)), ((V)(1.4)));
Call(ext_4191, V.Undef, C_6408, Arr(Arr(((V)((-48D))), ((V)(56D)), ((V)(0D))), Arr(((V)(48D)), ((V)(8D)), ((V)(0D))), Arr(((V)(48D)), ((V)(8D)), ((V)(8D)))));
CH_6414 = ((V)("#f2f0e8"));
items_6415 = Arr(Arr(((V)("Pancakes")), ((V)("#f6b8c8")), ((V)("$2"))), Arr(((V)("Tomato Soup")), ((V)("#f6e08a")), ((V)("$3"))), Arr(((V)("Mac & Cheese")), ((V)("#a8e0c0")), ((V)("$3"))), Arr(((V)("Apple Pie")), ((V)("#a8c8f0")), ((V)("$2"))));
chalk_6416 = new JsStrBuf(string.Concat("<text x=\"20\" y=\"8.4\" text-anchor=\"middle\" font-family=\"", ToStr(HAND_6129), "\" font-weight=\"700\" font-size=\"3.3\" fill=\"", ToStr(CH_6414), "\">Today's Menu</text><path d=\"M9 9.9q11 1.6 22 -0.4\" stroke=\"", ToStr(CH_6414), "\" stroke-width=\"0.35\" fill=\"none\" stroke-linecap=\"round\"/>"));
InvokeC(items_6415, "forEach", ref _ic[930], Fn((V _arrowThis6440, int _argc6426, V _a6428, V i_6432, V _a6430, V _a6431, V[] _rest6427) => {
double y_6441 = 0;
V t_6435 = default;
V c_6437 = default;
V p_6439 = default;
{ V _t6433 = ListOf(_a6428);
{ V _t6434 = GetIdx(_t6433, 0D);
t_6435 = _t6434; }
{ V _t6436 = GetIdx(_t6433, 1D);
c_6437 = _t6436; }
{ V _t6438 = GetIdx(_t6433, 2D);
p_6439 = _t6438; }
}
y_6441 = (13.6 + (ToNum(i_6432) * 3.6));
chalk_6416.S(string.Concat("<path d=\"M0 0.6C-1 -0.2 -0.6 -1 0 -0.5C0.6 -1 1 -0.2 0 0.6Z\" transform=\"translate(5.6 ", ToStr(Call(f1_16, V.Undef, ((V)((y_6441 - 0.7))))), ")\" fill=\"none\" stroke=\"", ToStr(c_6437), "\" stroke-width=\"0.3\"/><text x=\"7.2\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)(y_6441)))), "\" font-family=\"", ToStr(HAND_6129), "\" font-size=\"2.1\" fill=\"", ToStr(CH_6414), "\">", ToStr(Call(xe_6127, V.Undef, t_6435)), "</text><text x=\"26.4\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)(y_6441)))), "\" text-anchor=\"end\" font-family=\"", ToStr(HAND_6129), "\" font-size=\"2\" fill=\"", ToStr(c_6437), "\">", ToStr(p_6439), "</text>"));
return default;
}, 2, "", true));
chalk_6416.S("<path d=\"M30.6 21.8h4l-0.7 3.6h-2.6z\" fill=\"none\" stroke=\"#f6b8c8\" stroke-width=\"0.3\"/><path d=\"M31.4 22.4l0.2 2.6M32.6 22.4v2.8M33.8 22.4l-0.2 2.6\" stroke=\"#f6b8c8\" stroke-width=\"0.15\"/><path d=\"M30.2 21.8q-0.2 -1.6 1.4 -1.6q0.4 -1.4 2 -0.8q1.6 -0.2 1.4 1.4q0.4 0.6 -0.4 1z\" fill=\"none\" stroke=\"").V(CH_6414).S("\" stroke-width=\"0.3\"/><circle cx=\"32.8\" cy=\"18.8\" r=\"0.6\" fill=\"none\" stroke=\"#f08080\" stroke-width=\"0.3\"/>").S("<path d=\"M31 13.6h3.2v2.6q0 1 -1 1h-1.2q-1 0 -1 -1z\" fill=\"none\" stroke=\"#a8c8f0\" stroke-width=\"0.3\"/><path d=\"M34.2 14.2q1.2 0 1.2 0.9q0 0.9 -1.2 0.9\" fill=\"none\" stroke=\"#a8c8f0\" stroke-width=\"0.3\"/><path d=\"M31.8 12.8q-0.6 -0.8 0 -1.6q0.6 -0.8 0 -1.6M33.4 12.8q-0.6 -0.8 0 -1.6q0.6 -0.8 0 -1.6\" fill=\"none\" stroke=\"").V(CH_6414).S("\" stroke-width=\"0.22\" opacity=\"0.8\"/>");
ghost_6417 = ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis6448, int _argc6442, V _a6444, V _a6445, V _a6446, V _a6447, V[] _rest6443) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((6D + (ToNum(Call(R_6409, V.Undef)) * 28D)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((5D + (ToNum(Call(R_6409, V.Undef)) * 22D)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((4D + (ToNum(Call(R_6409, V.Undef)) * 5D)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.2 + (ToNum(Call(R_6409, V.Undef)) * 1.6)))))), "\" transform=\"rotate(", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(Call(R_6409, V.Undef)) - 0.5) * 30D))))), " 20 16)\" fill=\"#ffffff\" opacity=\"0.06\"/>")));
}, 0, "", true)), "join", ref _ic[931], ((V)("")))).S(string.Concat("<text x=\"20\" y=\"28\" text-anchor=\"middle\" font-family=\"", ToStr(HAND_6129), "\" font-size=\"1.8\" fill=\"#ffffff\" opacity=\"0.1\">Tues: tacos!</text>")).End()));
msk_6418 = ((V)(string.Concat("<defs><mask id=\"", ToStr(id_6410), "m\"><rect x=\"-2\" y=\"-2\" width=\"44\" height=\"36\" fill=\"#ffffff\"/>", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(110D)), Fn((V _arrowThis6455, int _argc6449, V _a6451, V _a6452, V _a6453, V _a6454, V[] _rest6450) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6409, V.Undef)) * 40D))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6409, V.Undef)) * 32D))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.1 + (ToNum(Call(R_6409, V.Undef)) * 0.28)))))), "\" fill=\"#000000\"/>")));
}, 0, "", true)), "join", ref _ic[932], ((V)("")))), "</mask></defs>")));
grain_6419 = InvokeC(Call(rep_18, V.Undef, ((V)(14D)), Fn((V _arrowThis6462, int _argc6456, V _a6458, V _a6459, V _a6460, V _a6461, V[] _rest6457) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6409, V.Undef)) * 33D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6409, V.Undef)) * 32D))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((2D + (ToNum(Call(R_6409, V.Undef)) * 5D)))))), "\" stroke=\"#9a6a3a\" stroke-width=\"0.15\" opacity=\"0.6\"/>")));
}, 0, "", true)), "join", ref _ic[933], ((V)("")));
face_6420 = ((V)(JsStrBuf.Begin().V(grain_6419).S("<path d=\"M0 0L2.4 2.4M40 0L37.6 2.4M0 32L2.4 29.6M40 32L37.6 29.6\" stroke=\"#8a6034\" stroke-width=\"0.2\"/><rect x=\"2.4\" y=\"2.4\" width=\"35.2\" height=\"27.2\" fill=\"#2c302e\"/>").V(ghost_6417).V(msk_6418).S(string.Concat("<g mask=\"url(#", ToStr(id_6410), "m)\" opacity=\"0.92\">", chalk_6416.Str, "</g>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(30D)), Fn((V _arrowThis6469, int _argc6463, V _a6465, V _a6466, V _a6467, V _a6468, V[] _rest6464) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((3D + (ToNum(Call(R_6409, V.Undef)) * 34D)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((28.4 + (ToNum(Call(R_6409, V.Undef)) * 1D)))))), "\" r=\"0.12\" fill=\"#ffffff\" opacity=\"0.3\"/>")));
}, 0, "", true)), "join", ref _ic[934], ((V)("")))).S("<rect x=\"2.4\" y=\"2.4\" width=\"35.2\" height=\"27.2\" fill=\"none\" stroke=\"#000000\" stroke-width=\"0.5\" opacity=\"0.4\"/>").End()));
bd_6421 = Call(shW_6131, V.Undef, C_6408, ((V)((-45D))), ((V)((Y0_6411 + 32D))), ((V)(40D)), ((V)(34D)), ((V)(1D)), ((V)(0.34)));
bd_6421 = Add(bd_6421, Call(box3_4188, V.Undef, C_6408, NewObj(7).Put("c", Arr(((V)((-25D))), ((V)(Y0_6411)), ((V)(1.2)))).Put("w", ((V)(40D))).Put("h", ((V)(32D))).Put("d", ((V)(2.4))).Put("col", PN_6412).Put("r", ((V)(0.4))).Put("dec", NewObj(2).Put("f", face_6420).Put("t", InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis6476, int _argc6470, V _a6472, V _a6473, V _a6474, V _a6475, V[] _rest6471) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6409, V.Undef)) * 30D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.4 + (ToNum(Call(R_6409, V.Undef)) * 1.6)))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((3D + (ToNum(Call(R_6409, V.Undef)) * 5D)))))), "\" stroke=\"#9a6a3a\" stroke-width=\"0.15\" opacity=\"0.6\"/>")));
}, 0, "", true)), "join", ref _ic[935], ((V)("")))).V).V));
bd_6421 = Add(bd_6421, Call(box3_4188, V.Undef, C_6408, NewObj(7).Put("c", Arr(((V)((-25D))), ((V)((Y0_6411 - 2D))), ((V)(2D)))).Put("w", ((V)(38D))).Put("h", ((V)(2D))).Put("d", ((V)(4D))).Put("col", Call(shade_10, V.Undef, PN_6412, ((V)(0.95)))).Put("r", ((V)(0.3))).Put("dec", NewObj(1).Put("t", InvokeC(Call(rep_18, V.Undef, ((V)(24D)), Fn((V _arrowThis6483, int _argc6477, V _a6479, V _a6480, V _a6481, V _a6482, V[] _rest6478) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6409, V.Undef)) * 38D))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6409, V.Undef)) * 4D))))), "\" r=\"0.14\" fill=\"#ffffff\" opacity=\"0.35\"/>")));
}, 0, "", true)), "join", ref _ic[936], ((V)("")))).V).V));
bd_6421 = Add(bd_6421, Add(Call(cyl3_4189, V.Undef, C_6408, Arr(((V)((-38D))), ((V)((Y0_6411 + 0.55))), ((V)(3D))), Arr(((V)((-33D))), ((V)((Y0_6411 + 0.55))), ((V)(3D))), ((V)(0.55)), ((V)("#f6f4ee")), NewObj(1).Put("n", ((V)(12D))).V), Call(cyl3_4189, V.Undef, C_6408, Arr(((V)((-31D))), ((V)((Y0_6411 + 0.5))), ((V)(2.6))), Arr(((V)((-27.6))), ((V)((Y0_6411 + 0.5))), ((V)(2.6))), ((V)(0.5)), ((V)("#f2a8c0")), NewObj(1).Put("n", ((V)(12D))).V)));
bd_6421 = Add(bd_6421, Add(Call(box3_4188, V.Undef, C_6408, NewObj(6).Put("c", Arr(((V)((-16D))), ((V)(Y0_6411)), ((V)(2.4)))).Put("w", ((V)(6.4))).Put("h", ((V)(1.1))).Put("d", ((V)(2.6))).Put("col", ((V)("#4a4f5a"))).Put("r", ((V)(0.2))).V), Call(box3_4188, V.Undef, C_6408, NewObj(7).Put("c", Arr(((V)((-16D))), ((V)((Y0_6411 + 1.1))), ((V)(2.4)))).Put("w", ((V)(6.4))).Put("h", ((V)(1.5))).Put("d", ((V)(2.6))).Put("col", ((V)("#d8b078"))).Put("r", ((V)(0.3))).Put("dec", NewObj(1).Put("f", ((V)(string.Concat("<text x=\"3.2\" y=\"1.1\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6130), "\" font-weight=\"700\" font-size=\"0.9\" fill=\"#7a4a22\">ERASER</text>")))).V).V)));
InvokeC(Arr(((V)((-41D))), ((V)((-9D)))), "forEach", ref _ic[937], Fn((V _arrowThis6491, int _argc6484, V x_6490, V _a6487, V _a6488, V _a6489, V[] _rest6485) => {
return (bd_6421 = Add(bd_6421, Call(WD_4190, V.Undef, C_6408, x_6490, ((V)((Y0_6411 + 32.8))), ((V)(1.5)), ((V)("<circle r=\"0.6\" fill=\"none\" stroke=\"#b8a070\" stroke-width=\"0.3\"/>")))));
}, 1, "", true));
tw_6422 = Arr(Arr(((V)((-41D))), ((V)((Y0_6411 + 32.6))), ((V)(1.6))), NL_6413, Arr(((V)((-9D))), ((V)((Y0_6411 + 32.6))), ((V)(1.6))));
bd_6421 = Add(bd_6421, Add(Call(line3_4195, V.Undef, C_6408, tw_6422, ((V)(0.6)), ((V)("#a8844e"))), Call(line3_4195, V.Undef, C_6408, tw_6422, ((V)(0.3)), ((V)("#d8b884")), ((V)(string.Concat("stroke-dasharray=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(GetC(C_6408, "k", ref _ic[938]))))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.4 * ToNum(GetC(C_6408, "k", ref _ic[939]))))))), "\""))))));
s_6423 = Add(Add(Call(swayAt_4196, V.Undef, C_6408, NL_6413, ((V)(0.8)), ((V)(6.4)), ((V)(0D)), bd_6421), Call(cyl3_4189, V.Undef, C_6408, Arr(GetIdx(NL_6413, 0D), GetIdx(NL_6413, 1D), ((V)(0D))), Arr(GetIdx(NL_6413, 0D), GetIdx(NL_6413, 1D), ((V)(2.3))), ((V)(0.32)), ((V)("#8a8f96")), NewObj(1).Put("n", ((V)(8D))).V)), Call(sp3_6126, V.Undef, C_6408, Arr(GetIdx(NL_6413, 0D), GetIdx(NL_6413, 1D), ((V)(2.4))), ((V)(0.7)), ((V)("#9aa0a8"))));
bg_6424 = InvokeC(Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis6498, int _argc6492, V _a6494, V _a6495, V _a6496, V _a6497, V[] _rest6493) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6409, V.Undef)) * 30D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.4 + (ToNum(Call(R_6409, V.Undef)) * 4.2)))))), "q", ToStr(Call(f1_16, V.Undef, ((V)((3D + (ToNum(Call(R_6409, V.Undef)) * 4D)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(Call(R_6409, V.Undef)) - 0.5) * 0.6))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((8D + (ToNum(Call(R_6409, V.Undef)) * 6D)))))), " 0\" stroke=\"#6a3a1c\" stroke-width=\"0.15\" fill=\"none\" opacity=\"0.55\"/>")));
}, 0, "", true)), "join", ref _ic[940], ((V)("")));
s_6423 = Add(s_6423, Add(Call(shW_6131, V.Undef, C_6408, ((V)(2D)), ((V)(35D)), ((V)(44D)), ((V)(5D)), ((V)(1D)), ((V)(0.3))), Call(box3_4188, V.Undef, C_6408, NewObj(7).Put("c", Arr(((V)(24D)), ((V)(30D)), ((V)(1.4)))).Put("w", ((V)(44D))).Put("h", ((V)(5D))).Put("d", ((V)(2.8))).Put("col", ((V)("#9a5f34"))).Put("r", ((V)(0.5))).Put("dec", NewObj(2).Put("f", ((V)(JsStrBuf.Begin().V(bg_6424).S("<circle cx=\"2.4\" cy=\"2.5\" r=\"0.7\" fill=\"#c9a24a\"/><path d=\"M1.9 2.5h1\" stroke=\"#7a5a1a\" stroke-width=\"0.2\"/><circle cx=\"41.6\" cy=\"2.5\" r=\"0.7\" fill=\"#c9a24a\"/><path d=\"M41.1 2.5h1\" stroke=\"#7a5a1a\" stroke-width=\"0.2\"/>").End()))).Put("t", InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis6505, int _argc6499, V _a6501, V _a6502, V _a6503, V _a6504, V[] _rest6500) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6409, V.Undef)) * 32D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.4 + (ToNum(Call(R_6409, V.Undef)) * 2D)))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((4D + (ToNum(Call(R_6409, V.Undef)) * 6D)))))), "\" stroke=\"#6a3a1c\" stroke-width=\"0.15\" opacity=\"0.55\"/>")));
}, 0, "", true)), "join", ref _ic[941], ((V)("")))).V).V)));
KN_6425 = Arr(Arr(((V)(5.6)), ((V)(27D)), ((V)("M0 0V-17.6Q0 -20.6 1 -23Q3.4 -19.4 4.4 -13Q4.8 -5 4.6 0Z")), ((V)("M0.3 1.3H4.3L4.1 12.2Q2.3 13.4 0.5 12.2Z")), ((V)("#2a2624")), ((V)("<rect width=\"4.6\" height=\"1.3\" fill=\"#aab2b8\"/><circle cx=\"2.3\" cy=\"4\" r=\"0.42\" fill=\"#dfe3e6\"/><circle cx=\"2.3\" cy=\"7.4\" r=\"0.42\" fill=\"#dfe3e6\"/><circle cx=\"2.3\" cy=\"10.6\" r=\"0.42\" fill=\"#dfe3e6\"/><path d=\"M3.4 -0.4Q3.8 -6 3.5 -12.4Q2.8 -18 1.3 -21.6\" stroke=\"#ffffff\" stroke-width=\"0.3\" fill=\"none\" opacity=\"0.55\"/>"))), Arr(((V)(12.4)), ((V)(27.6)), ((V)("M0 0V-19.6Q0.2 -21.4 1.6 -21.6H3.1V0Z")), ((V)("M0 0.6H3.1V11Q1.55 12 0 11Z")), ((V)("#8a5a30")), ((V)(JsStrBuf.Begin().S("<rect width=\"3.1\" height=\"0.6\" fill=\"#c8ccd0\"/><path d=\"M3.1 -21").V(InvokeC(Call(rep_18, V.Undef, ((V)(23D)), Fn((V _arrowThis6512, int _argc6506, V _a6508, V _a6509, V _a6510, V _a6511, V[] _rest6507) => {
return ((V)("q-0.5 0.45 0 0.9"));
}, 0, "", true)), "join", ref _ic[942], ((V)("")))).S("\" stroke=\"#88929a\" stroke-width=\"0.18\" fill=\"none\"/><path d=\"M0.8 2v8M2 3v7\" stroke=\"#6a4020\" stroke-width=\"0.15\"/>").End()))), Arr(((V)(18.8)), ((V)(27D)), ((V)("M0 0V-13Q0 -15.4 2.4 -15.4Q4 -15.2 4.4 -13V0Z")), ((V)("M0.3 1.2H4.1V11.4Q2.2 12.4 0.3 11.4Z")), ((V)("#d8b07a")), ((V)(JsStrBuf.Begin().S("<rect width=\"4.4\" height=\"1.2\" fill=\"#2a2624\"/>").V(InvokeC(InvokeC(Arr(((V)((-2.5))), ((V)((-5.5))), ((V)((-8.5))), ((V)((-11.5)))), "map", ref _ic[943], Fn((V _arrowThis6520, int _argc6513, V y_6519, V _a6516, V _a6517, V _a6518, V[] _rest6514) => {
return ((V)(string.Concat("<ellipse cx=\"3.2\" cy=\"", ToStr(y_6519), "\" rx=\"0.45\" ry=\"0.9\" fill=\"#9aa4ac\" opacity=\"0.6\"/>")));
}, 1, "", true)), "join", ref _ic[944], ((V)("")))).S("<path d=\"M1.2 3v7M2.8 3v7\" stroke=\"#b08a50\" stroke-width=\"0.15\"/>").End()))), Arr(((V)(25.6)), ((V)(28.6)), ((V)("M0 0V-7.6Q0.2 -9.4 2.8 -9.8Q2.9 -5 2.8 0Z")), ((V)("M0 0.2H2.8V7Q1.4 7.8 0 7Z")), ((V)("#c83a2a")), ((V)("<path d=\"M0.5 1v5.4\" stroke=\"#f08070\" stroke-width=\"0.3\" opacity=\"0.6\"/>"))), Arr(((V)(31.2)), ((V)(28.4)), ((V)("M0.2 0L0.9 -10.8Q1.3 -11.4 1.6 -10.8L2 0ZM1.6 0L2.4 -10.2Q2.8 -10.6 3 -10L3.4 0Z")), ((V)("")), ((V)("")), ((V)("<circle cx=\"1.8\" cy=\"0.4\" r=\"0.55\" fill=\"#6a7278\"/><ellipse cx=\"0.6\" cy=\"3.6\" rx=\"1.4\" ry=\"2.4\" fill=\"none\" stroke=\"#e8772a\" stroke-width=\"0.9\"/><ellipse cx=\"3\" cy=\"3.4\" rx=\"1.3\" ry=\"2.2\" fill=\"none\" stroke=\"#e8772a\" stroke-width=\"0.9\"/>"))));
InvokeC(KN_6425, "forEach", ref _ic[945], Fn((V _arrowThis6540, int _argc6521, V _a6523, V _a6524, V _a6525, V _a6526, V[] _rest6522) => {
V x_6529 = default;
V y_6531 = default;
V bl_6533 = default;
V hd_6535 = default;
V hc_6537 = default;
V ex_6539 = default;
{ V _t6527 = ListOf(_a6523);
{ V _t6528 = GetIdx(_t6527, 0D);
x_6529 = _t6528; }
{ V _t6530 = GetIdx(_t6527, 1D);
y_6531 = _t6530; }
{ V _t6532 = GetIdx(_t6527, 2D);
bl_6533 = _t6532; }
{ V _t6534 = GetIdx(_t6527, 3D);
hd_6535 = _t6534; }
{ V _t6536 = GetIdx(_t6527, 4D);
hc_6537 = _t6536; }
{ V _t6538 = GetIdx(_t6527, 5D);
ex_6539 = _t6538; }
}
return (s_6423 = Add(s_6423, Call(WD_4190, V.Undef, C_6408, x_6529, y_6531, ((V)(2.85)), ((V)(string.Concat("<g transform=\"translate(0.45 0.7)\" opacity=\"0.28\" filter=\"url(#m12b1)\"><path d=\"", ToStr(bl_6533), "\" fill=\"#000000\"/>", (Truthy(hd_6535) ? string.Concat("<path d=\"", ToStr(hd_6535), "\" fill=\"#000000\"/>") : ""), "</g><path d=\"", ToStr(bl_6533), "\" fill=\"url(#k24st)\" stroke=\"#6a747c\" stroke-width=\"0.15\"/>", (Truthy(hd_6535) ? string.Concat("<path d=\"", ToStr(hd_6535), "\" fill=\"", ToStr(hc_6537), "\" stroke=\"", ToStr(Call(shade_10, V.Undef, hc_6537, ((V)(0.6)))), "\" stroke-width=\"0.15\"/>") : ""), ToStr(ex_6539)))))));
}, 1, "", true));
s_6423 = Add(s_6423, Add(Add(Call(cyl3_4189, V.Undef, C_6408, Arr(((V)(40.6)), ((V)(12D)), ((V)(3.4))), Arr(((V)(40.6)), ((V)(20D)), ((V)(3.4))), ((V)(0.9)), ((V)("#2a2624")), NewObj(1).Put("n", ((V)(12D))).V), Call(cyl3_4189, V.Undef, C_6408, Arr(((V)(40.6)), ((V)(19.8)), ((V)(3.4))), Arr(((V)(40.6)), ((V)(20.4)), ((V)(3.4))), ((V)(1.4)), ((V)("#b8c0c6")), NewObj(2).Put("n", ((V)(14D))).Put("mat", ((V)("gloss"))).V)), Call(cyl3_4189, V.Undef, C_6408, Arr(((V)(40.6)), ((V)(20.4)), ((V)(3.4))), Arr(((V)(40.6)), ((V)(44D)), ((V)(3.4))), ((V)(0.55)), ((V)("#8a9098")), NewObj(2).Put("n", ((V)(12D))).Put("mat", ((V)("gloss"))).V)));
return NewObj(3).Put("defs", ((V)(JsStrBuf.Begin().V(DEF19_4192).S("<defs><linearGradient id=\"k24st\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#8e98a0\"/><stop offset=\"0.45\" stop-color=\"#e8edf0\"/><stop offset=\"0.7\" stop-color=\"#c4ccd2\"/><stop offset=\"1\" stop-color=\"#f6f8fa\"/></linearGradient></defs>").End()))).Put("front", s_6423).Put("bb", InvokeC(C_6408, "bb", ref _ic[946], ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_6392;
return default;
}, 1, "", true));
Set(N_70, "copper27", Fn((V _arrowThis6548, int _argc6541, V S_6547, V _a6544, V _a6545, V _a6546, V[] _rest6542) => {
V D_6549 = default;
D_6549 = NewObj(5).Put("w", ((V)(110D))).Put("d", ((V)(22D))).Put("mount", ((V)("wall"))).Put("elev", ((V)(50D))).Put("build", Fn((V _arrowThis6556, int _argc6550, V _a6552, V _a6553, V _a6554, V _a6555, V[] _rest6551) => {
return Arr();
}, 0, "build", true)).V;
Set(D_6549, "fx", Fn((V _arrowThis6564, int _argc6557, V ctx_6563, V _a6560, V _a6561, V _a6562, V[] _rest6558) => {
V C_6565 = default;
V R_6566 = default;
double RY_6567 = 0;
double RZ_6568 = 0;
V IR_6569 = default;
V CU_6570 = default;
V BR_6571 = default;
double HY_6572 = 0;
V mkD_6573 = default;
V capCu_6574 = default;
V PANS_6575 = default;
V s_6576 = default;
C_6565 = Call(camW_4185, V.Undef, ctx_6563);
R_6566 = Call(rng_13, V.Undef, ((V)("copper27")));
RY_6567 = 32D;
RZ_6568 = 7.2;
IR_6569 = ((V)("#2b2724"));
CU_6570 = ((V)("#b8683a"));
BR_6571 = ((V)("#c99a3e"));
HY_6572 = (RY_6567 - 4.3);
Call(ext_4191, V.Undef, C_6565, Arr(Arr(((V)((-55D))), ((V)((RY_6567 + 4D))), ((V)(0D))), Arr(((V)(55D)), ((V)((-5D))), ((V)(0D))), Arr(((V)(55D)), ((V)((-5D))), ((V)(14D)))));
mkD_6573 = Fn((V _arrowThis6583, int _argc6577, V _a6579, V _a6580, V _a6581, V _a6582, V[] _rest6578) => {
return Call(rep_18, V.Undef, ((V)(22D)), FnTup((V _arrowThis6590, int _argc6584, V _a6586, V _a6587, V _a6588, V _a6589, V[] _rest6585) => {
double a_6591 = 0;
double d_6592 = 0;
a_6591 = ((ToNum(Call(R_6566, V.Undef)) * 2D) * PI_11);
d_6592 = (System.Math.Sqrt(ToNum(Call(R_6566, V.Undef))) * 0.82);
return new Tup(((V)((FdLibm.Cos(a_6591) * d_6592))), ((V)((FdLibm.Sin(a_6591) * d_6592))), ((V)((0.04 + (ToNum(Call(R_6566, V.Undef)) * 0.05)))));
return default;
}, 0, "", true));
}, 0, "", true);
capCu_6574 = Fn((V _arrowThis6600, int _argc6593, V dn_6599, V _a6596, V _a6597, V _a6598, V[] _rest6594) => {
return Fn((V _arrowThis6608, int _argc6601, V cr_6607, V _a6604, V _a6605, V _a6606, V[] _rest6602) => {
return ((V)(JsStrBuf.Begin().S(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, cr_6607)), "\" fill=\"url(#k44cu)\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis6616, int _argc6609, V i_6615, V _a6612, V _a6613, V _a6614, V[] _rest6610) => {
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6607) * (0.24 + (ToNum(i_6615) * 0.19))))))), "\" fill=\"none\" stroke=\"", (NumTruthy((ToNum(i_6615) % 2D)) ? "#f6b882" : "#8a4424"), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6607) * 0.014))))), "\" opacity=\"0.45\"/>")));
}, 1, "", true)), "join", ref _ic[947], ((V)("")))).V(InvokeC(InvokeC(dn_6599, "map", ref _ic[948], Fn((V _arrowThis6630, int _argc6617, V _a6619, V _a6620, V _a6621, V _a6622, V[] _rest6618) => {
V x_6625 = default;
V y_6627 = default;
V r_6629 = default;
{ V _t6623 = ListOf(_a6619);
{ V _t6624 = GetIdx(_t6623, 0D);
x_6625 = _t6624; }
{ V _t6626 = GetIdx(_t6623, 1D);
y_6627 = _t6626; }
{ V _t6628 = GetIdx(_t6623, 2D);
r_6629 = _t6628; }
}
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_6625) * ToNum(cr_6607)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(y_6627) * ToNum(cr_6607)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(r_6629) * ToNum(cr_6607)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(r_6629) * ToNum(cr_6607)) * 0.8))))), "\" fill=\"#7a3a1c\" opacity=\"0.25\"/><ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(x_6625) - (ToNum(r_6629) * 0.5)) * ToNum(cr_6607)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(y_6627) - (ToNum(r_6629) * 0.5)) * ToNum(cr_6607)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(r_6629) * ToNum(cr_6607)) * 0.6))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(r_6629) * ToNum(cr_6607)) * 0.45))))), "\" fill=\"#ffd0a0\" opacity=\"0.35\"/>")));
}, 1, "", true)), "join", ref _ic[949], ((V)("")))).S(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6607) * 0.2))))), "\" fill=\"none\" stroke=\"#7a3a1e\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6607) * 0.016))))), "\" opacity=\"0.6\"/><text y=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6607) * 0.035))))), "\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_6128), "\" font-size=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6607) * 0.085))))), "\" fill=\"#6a3018\" opacity=\"0.7\">CUIVRE</text>")).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(cr_6607)) * 0.36))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(cr_6607)) * 0.4))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6607) * 0.34))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6607) * 0.15))))), "\" transform=\"rotate(-38 ", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(cr_6607)) * 0.36))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-ToNum(cr_6607)) * 0.4))))), ")\" fill=\"#ffe4c4\" opacity=\"0.4\"/><circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6607) * 0.97))))), "\" fill=\"none\" stroke=\"#6a2e16\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6607) * 0.03))))), "\" opacity=\"0.5\"/>")).End()));
}, 1, "", true);
}, 1, "", true);
PANS_6575 = Arr(Arr(((V)((-40D))), ((V)(9D)), ((V)(3.6)), ((V)(11D)), ((V)(0.8)), ((V)(6.2)), ((V)(0D))), Arr(((V)((-20.5))), ((V)(7D)), ((V)(6D)), ((V)(8D)), ((V)(1D)), ((V)(5.4)), ((V)(1.2))), Arr(((V)((-3.5))), ((V)(6D)), ((V)(5.4)), ((V)(7D)), ((V)(1D)), ((V)(5D)), ((V)(2.1))), Arr(((V)(11D)), ((V)(5D)), ((V)(4.6)), ((V)(6D)), ((V)(1.2)), ((V)(4.6)), ((V)(0.6))), Arr(((V)(23.5)), ((V)(3.4)), ((V)(3.6)), ((V)(7D)), ((V)(1.4)), ((V)(4.2)), ((V)(1.7))));
s_6576 = Call(shW_6131, V.Undef, C_6565, ((V)((-50D))), ((V)((RY_6567 + 1D))), ((V)(100D)), ((V)(2D)), ((V)(1D)), ((V)(0.25)));
InvokeC(PANS_6575, "forEach", ref _ic[950], Fn((V _arrowThis6646, int _argc6631, V _a6633, V _a6634, V _a6635, V _a6636, V[] _rest6632) => {
double cy_6647 = 0;
V x_6639 = default;
V r_6641 = default;
V d_6643 = default;
V Lh_6645 = default;
{ V _t6637 = ListOf(_a6633);
{ V _t6638 = GetIdx(_t6637, 0D);
x_6639 = _t6638; }
{ V _t6640 = GetIdx(_t6637, 1D);
r_6641 = _t6640; }
{ V _t6642 = GetIdx(_t6637, 2D);
d_6643 = _t6642; }
{ V _t6644 = GetIdx(_t6637, 3D);
Lh_6645 = _t6644; }
}
cy_6647 = ((HY_6572 - ToNum(Lh_6645)) - ToNum(r_6641));
s_6576 = Add(s_6576, Call(WD_4190, V.Undef, C_6565, ((V)(((ToNum(x_6639) - ToNum(r_6641)) + 1.4))), ((V)((ToNum(Add(((V)(cy_6647)), r_6641)) - 2.6))), ((V)(0.05)), ((V)(string.Concat("<circle cx=\"", ToStr(r_6641), "\" cy=\"", ToStr(r_6641), "\" r=\"", ToStr(r_6641), "\" fill=\"#000000\" opacity=\"0.2\" filter=\"url(#m10b3)\"/>")))));
return default;
}, 1, "", true));
InvokeC(Arr(((V)((-46D))), ((V)(46D))), "forEach", ref _ic[951], Fn((V _arrowThis6655, int _argc6648, V x_6654, V _a6651, V _a6652, V _a6653, V[] _rest6649) => {
s_6576 = Add(s_6576, Add(Add(Add(Call(cyl3_4189, V.Undef, C_6565, Arr(x_6654, ((V)(RY_6567)), ((V)(0D))), Arr(x_6654, ((V)(RY_6567)), ((V)(0.8))), ((V)(2.2)), IR_6569, NewObj(3).Put("n", ((V)(18D))).Put("capCol", Call(shade_10, V.Undef, IR_6569, ((V)(1.3)))).Put("cap", Fn((V _arrowThis6663, int _argc6656, V cr_6662, V _a6659, V _a6660, V _a6661, V[] _rest6657) => {
return ((V)(string.Concat("<circle r=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6662) * 0.6))))), "\" fill=\"none\" stroke=\"#4a4440\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cr_6662) * 0.1))))), "\"/>")));
}, 1, "cap", true)).V), Call(cyl3_4189, V.Undef, C_6565, Arr(x_6654, ((V)((RY_6567 - 5.4))), ((V)(0D))), Arr(x_6654, ((V)((RY_6567 - 5.4))), ((V)(0.6))), ((V)(1.1)), IR_6569, NewObj(1).Put("n", ((V)(14D))).V)), Call(line3_4195, V.Undef, C_6565, Arr(Arr(x_6654, ((V)((RY_6567 - 5.4))), ((V)(0.5))), Arr(x_6654, ((V)((RY_6567 - 4.2))), ((V)(2.6))), Arr(x_6654, ((V)((RY_6567 - 2.4))), ((V)(4.6))), Arr(x_6654, ((V)((RY_6567 - 0.8))), ((V)((RZ_6568 - 0.4))))), ((V)(0.45)), IR_6569)), Call(cyl3_4189, V.Undef, C_6565, Arr(x_6654, ((V)(RY_6567)), ((V)(0.8))), Arr(x_6654, ((V)(RY_6567)), ((V)(RZ_6568))), ((V)(0.55)), IR_6569, NewObj(1).Put("n", ((V)(10D))).V)));
return default;
}, 1, "", true));
s_6576 = Add(s_6576, Call(cyl3_4189, V.Undef, C_6565, Arr(((V)((-50D))), ((V)(RY_6567)), ((V)(RZ_6568))), Arr(((V)(50D)), ((V)(RY_6567)), ((V)(RZ_6568))), ((V)(0.85)), IR_6569, NewObj(2).Put("n", ((V)(14D))).Put("mat", ((V)("gloss"))).V));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[952], Fn((V _arrowThis6671, int _argc6664, V sg_6670, V _a6667, V _a6668, V _a6669, V[] _rest6665) => {
return (s_6576 = Add(s_6576, Add(Call(cyl3_4189, V.Undef, C_6565, Arr(((V)((ToNum(sg_6670) * 50D))), ((V)(RY_6567)), ((V)(RZ_6568))), Arr(((V)((ToNum(sg_6670) * 51D))), ((V)(RY_6567)), ((V)(RZ_6568))), ((V)(1.1)), BR_6571, NewObj(2).Put("n", ((V)(14D))).Put("mat", ((V)("gloss"))).V), Call(sp3_6126, V.Undef, C_6565, Arr(((V)((ToNum(sg_6670) * 52.3))), ((V)(RY_6567)), ((V)(RZ_6568))), ((V)(1.4)), BR_6571))));
}, 1, "", true));
InvokeC(PANS_6575, "forEach", ref _ic[955], Fn((V _arrowThis6693, int _argc6672, V _a6674, V _a6675, V _a6676, V _a6677, V[] _rest6673) => {
double cy_6694 = 0;
double z0_6695 = 0;
double z1_6696 = 0;
V g_6697 = default;
V x_6680 = default;
V r_6682 = default;
V d_6684 = default;
V Lh_6686 = default;
V a_6688 = default;
V du_6690 = default;
V ph_6692 = default;
{ V _t6678 = ListOf(_a6674);
{ V _t6679 = GetIdx(_t6678, 0D);
x_6680 = _t6679; }
{ V _t6681 = GetIdx(_t6678, 1D);
r_6682 = _t6681; }
{ V _t6683 = GetIdx(_t6678, 2D);
d_6684 = _t6683; }
{ V _t6685 = GetIdx(_t6678, 3D);
Lh_6686 = _t6685; }
{ V _t6687 = GetIdx(_t6678, 4D);
a_6688 = _t6687; }
{ V _t6689 = GetIdx(_t6678, 5D);
du_6690 = _t6689; }
{ V _t6691 = GetIdx(_t6678, 6D);
ph_6692 = _t6691; }
}
cy_6694 = ((HY_6572 - ToNum(Lh_6686)) - ToNum(r_6682));
z0_6695 = (RZ_6568 - (ToNum(d_6684) / 2D));
z1_6696 = (RZ_6568 + (ToNum(d_6684) / 2D));
g_6697 = Add(Add(Add(Add(Add(Call(cyl3_4189, V.Undef, C_6565, Arr(x_6680, ((V)(cy_6694)), ((V)(z0_6695))), Arr(x_6680, ((V)(cy_6694)), ((V)((z0_6695 + 0.7)))), Add(r_6682, ((V)(0.45))), Call(shade_10, V.Undef, CU_6570, ((V)(0.9))), NewObj(2).Put("n", ((V)(30D))).Put("mat", ((V)("gloss"))).V), Call(cyl3_4189, V.Undef, C_6565, Arr(x_6680, ((V)(cy_6694)), ((V)((z0_6695 + 0.7)))), Arr(x_6680, ((V)(cy_6694)), ((V)(z1_6696))), r_6682, CU_6570, NewObj(3).Put("n", ((V)(30D))).Put("mat", ((V)("gloss"))).Put("cap", Call(capCu_6574, V.Undef, Call(mkD_6573, V.Undef))).V)), InvokeC(InvokeC(Arr(((V)((-1D))), ((V)(1D))), "map", ref _ic[953], Fn((V _arrowThis6705, int _argc6698, V sg_6704, V _a6701, V _a6702, V _a6703, V[] _rest6699) => {
return Call(sp3_6126, V.Undef, C_6565, Arr(Add(x_6680, ((V)((ToNum(sg_6704) * 1.1)))), Add(Add(((V)(cy_6694)), r_6682), ((V)(0.1))), ((V)((z0_6695 + 1.5)))), ((V)(0.38)), Call(shade_10, V.Undef, CU_6570, ((V)(1.1))));
}, 1, "", true)), "join", ref _ic[954], ((V)("")))), Call(line3_4195, V.Undef, C_6565, Arr(Arr(x_6680, ((V)(HY_6572)), ((V)(RZ_6568))), Arr(x_6680, Add(Add(((V)(cy_6694)), r_6682), ((V)(0.4))), ((V)((z0_6695 + 1.5))))), ((V)(1.9)), IR_6569)), Call(line3_4195, V.Undef, C_6565, Arr(Arr(((V)((ToNum(x_6680) - 0.4))), ((V)((HY_6572 - 1.4))), ((V)((RZ_6568 + 0.1)))), Arr(((V)((ToNum(x_6680) - 0.4))), Add(Add(((V)(cy_6694)), r_6682), ((V)(0.9))), ((V)((z0_6695 + 1.6))))), ((V)(0.35)), ((V)("#6a625c")))), Call(WD_4190, V.Undef, C_6565, x_6680, ((V)(HY_6572)), ((V)((RZ_6568 + 0.3))), ((V)("<circle r=\"0.7\" fill=\"#14110f\"/>"))));
s_6576 = Add(s_6576, Call(swayAt_4196, V.Undef, C_6565, Arr(x_6680, ((V)((HY_6572 + 0.4))), ((V)(RZ_6568))), a_6688, du_6690, ph_6692, g_6697));
return default;
}, 1, "", true));
s_6576 = Add(s_6576, Call(swayAt_4196, V.Undef, C_6565, Arr(((V)(33.5)), ((V)((HY_6572 + 0.4))), ((V)(RZ_6568))), ((V)(1.3)), ((V)(4.4)), ((V)(0.9)), Add(Add(Add(Call(line3_4195, V.Undef, C_6565, Arr(Arr(((V)(33.5)), ((V)(HY_6572)), ((V)(RZ_6568))), Arr(((V)(33.5)), ((V)((HY_6572 - 13D))), ((V)((RZ_6568 + 0.8))))), ((V)(1.1)), IR_6569), Call(WD_4190, V.Undef, C_6565, ((V)(33.5)), ((V)(HY_6572)), ((V)((RZ_6568 + 0.2))), ((V)("<circle r=\"0.45\" fill=\"#14110f\"/>")))), Call(sp3_6126, V.Undef, C_6565, Arr(((V)(33.5)), ((V)((HY_6572 - 15.6))), ((V)((RZ_6568 + 1.2)))), ((V)(2.9)), CU_6570)), Call(line3_4195, V.Undef, C_6565, Arr(Arr(((V)(31D)), ((V)((HY_6572 - 14.9))), ((V)((RZ_6568 + 1.4)))), Arr(((V)(36D)), ((V)((HY_6572 - 14.9))), ((V)((RZ_6568 + 1.4))))), ((V)(0.3)), Call(shade_10, V.Undef, CU_6570, ((V)(1.3)))))));
{
double x_6706 = 0;
V g_6707 = default;
x_6706 = 43.5;
g_6707 = Add(Call(WD_4190, V.Undef, C_6565, ((V)(x_6706)), ((V)((HY_6572 - 0.2))), ((V)((RZ_6568 + 0.1))), ((V)(string.Concat("<circle r=\"0.8\" fill=\"none\" stroke=\"", ToStr(BR_6571), "\" stroke-width=\"0.35\"/>")))), Call(cyl3_4189, V.Undef, C_6565, Arr(((V)(x_6706)), ((V)((HY_6572 - 1D))), ((V)(RZ_6568))), Arr(((V)(x_6706)), ((V)((HY_6572 - 8D))), ((V)(RZ_6568))), ((V)(0.62)), BR_6571, NewObj(2).Put("n", ((V)(12D))).Put("mat", ((V)("gloss"))).V));
g_6707 = Add(g_6707, Call(WD_4190, V.Undef, C_6565, ((V)(x_6706)), ((V)((HY_6572 - 8D))), ((V)((RZ_6568 + 0.3))), InvokeC(InvokeC(Arr(((V)(3.2)), ((V)(2.2)), ((V)(1.1)), ((V)(0.25))), "map", ref _ic[956], Fn((V _arrowThis6716, int _argc6708, V w_6714, V i_6715, V _a6712, V _a6713, V[] _rest6709) => {
return ((V)(string.Concat("<path d=\"M0 0C", NumStr((-ToNum(w_6714))), " 3.6 ", NumStr((-ToNum(w_6714))), " 9 0 10.4C", ToStr(w_6714), " 9 ", ToStr(w_6714), " 3.6 0 0Z\" fill=\"none\" stroke=\"", (NumTruthy((ToNum(i_6715) % 2D)) ? "#b8bec4" : "#e4e8ec"), "\" stroke-width=\"0.24\"/>")));
}, 2, "", true)), "join", ref _ic[957], ((V)("")))));
s_6576 = Add(s_6576, Call(swayAt_4196, V.Undef, C_6565, Arr(((V)(x_6706)), ((V)((HY_6572 + 0.4))), ((V)(RZ_6568))), ((V)(1.5)), ((V)(3.9)), ((V)(2.4)), g_6707));
}
InvokeC(Arr(((V)((-40D))), ((V)((-20.5))), ((V)((-3.5))), ((V)(11D)), ((V)(23.5)), ((V)(33.5)), ((V)(43.5))), "forEach", ref _ic[958], Fn((V _arrowThis6724, int _argc6717, V x_6723, V _a6720, V _a6721, V _a6722, V[] _rest6718) => {
return (s_6576 = Add(s_6576, Call(sHook_6132, V.Undef, C_6565, x_6723, ((V)((RY_6567 + 1D))), ((V)((RZ_6568 + 0.95))), ((V)(1D)), ((V)("#3a3532")))));
}, 1, "", true));
return NewObj(3).Put("defs", ((V)(JsStrBuf.Begin().V(DEF19_4192).S("<defs><radialGradient id=\"k44cu\" cx=\"38%\" cy=\"32%\" r=\"75%\"><stop offset=\"0\" stop-color=\"#f6b886\"/><stop offset=\"0.35\" stop-color=\"#d07a48\"/><stop offset=\"0.75\" stop-color=\"#a85630\"/><stop offset=\"1\" stop-color=\"#7a3a20\"/></radialGradient></defs>").End()))).Put("front", s_6576).Put("bb", InvokeC(C_6565, "bb", ref _ic[959], ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_6549;
return default;
}, 1, "", true));
Set(N_70, "winemap27", Fn((V _arrowThis6732, int _argc6725, V S_6731, V _a6728, V _a6729, V _a6730, V[] _rest6726) => {
V D_6733 = default;
D_6733 = NewObj(5).Put("w", ((V)(112D))).Put("d", ((V)(14D))).Put("mount", ((V)("wall"))).Put("elev", ((V)(50D))).Put("build", Fn((V _arrowThis6740, int _argc6734, V _a6736, V _a6737, V _a6738, V _a6739, V[] _rest6735) => {
return Arr();
}, 0, "build", true)).V;
Set(D_6733, "fx", Fn((V _arrowThis6748, int _argc6741, V ctx_6747, V _a6744, V _a6745, V _a6746, V[] _rest6742) => {
V C_6749 = default;
V R_6750 = default;
V BR_6751 = default;
double FW_6752 = 0;
double FH_6753 = 0;
double Y0_6754 = 0;
double RY_6755 = 0;
double RZ_6756 = 0;
double HY_6757 = 0;
V mapArt_6758 = default;
JsStrBuf s_6759 = null;
C_6749 = Call(camW_4185, V.Undef, ctx_6747);
R_6750 = Call(rng_13, V.Undef, ((V)("winemap27")));
BR_6751 = ((V)("#c99a3e"));
FW_6752 = 42D;
FH_6753 = 30D;
Y0_6754 = 16D;
RY_6755 = 9D;
RZ_6756 = 4.2;
HY_6757 = (RY_6755 - 2.5);
Call(ext_4191, V.Undef, C_6749, Arr(Arr(((V)((-54D))), ((V)(((Y0_6754 + FH_6753) + 7D))), ((V)(0D))), Arr(((V)(54D)), ((V)((-14D))), ((V)(0D))), Arr(((V)(54D)), ((V)((-14D))), ((V)(8D)))));
mapArt_6758 = Fn((V _arrowThis6767, int _argc6760, V kd_6766, V _a6763, V _a6764, V _a6765, V[] _rest6761) => {
double W2_6768 = 0;
double H2_6769 = 0;
JsStrBuf m_6770 = null;
V vil_6771 = default;
V parc_6772 = default;
V PC_6773 = default;
V cart_6774 = default;
V rose_6775 = default;
W2_6768 = 28.4;
H2_6769 = 18D;
m_6770 = new JsStrBuf(JsStrBuf.Begin().S(string.Concat("<rect width=\"", NumStr(W2_6768), "\" height=\"", NumStr(H2_6769), "\" fill=\"#ead8ae\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis6782, int _argc6776, V _a6778, V _a6779, V _a6780, V _a6781, V[] _rest6777) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6750, V.Undef)) * W2_6768))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6750, V.Undef)) * H2_6769))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.15 + (ToNum(Call(R_6750, V.Undef)) * 0.45)))))), "\" fill=\"#c09a5e\" opacity=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.15 + (ToNum(Call(R_6750, V.Undef)) * 0.25)))))), "\"/>")));
}, 0, "", true)), "join", ref _ic[960], ((V)("")))).End());
vil_6771 = Fn((V _arrowThis6793, int _argc6783, V x_6789, V y_6790, V n_6791, V e_6792, V[] _rest6784) => {
return ((V)(string.Concat("<circle cx=\"", ToStr(x_6789), "\" cy=\"", ToStr(y_6790), "\" r=\"0.32\" fill=\"#5a3a22\"/><text x=\"", ToStr(Call(f1_16, V.Undef, Add(x_6789, ((V)((Truthy(e_6792) ? (-0.6) : 0.6)))))), "\" y=\"", ToStr(Call(f1_16, V.Undef, Add(y_6790, ((V)(0.3))))), "\" text-anchor=\"", (Truthy(e_6792) ? "end" : "start"), "\" font-family=\"", ToStr(SERIF_6128), "\" font-style=\"italic\" font-size=\"0.85\" fill=\"#4a3020\">", ToStr(n_6791), "</text>")));
}, 4, "", true);
parc_6772 = Fn((V _arrowThis6806, int _argc6794, V x_6800, V y_6801, V w_6802, V h_6803, V[] _rest6795) => {
V r_6804 = default;
V c_6805 = default;
r_6804 = (_argc6794 > 4 ? _rest6795[0] : V.Undef);
c_6805 = (_argc6794 > 5 ? _rest6795[1] : V.Undef);
return ((V)(string.Concat("<g transform=\"rotate(", ToStr(r_6804), " ", ToStr(x_6800), " ", ToStr(y_6801), ")\"><rect x=\"", ToStr(x_6800), "\" y=\"", ToStr(y_6801), "\" width=\"", ToStr(w_6802), "\" height=\"", ToStr(h_6803), "\" fill=\"", ToStr(c_6805), "\" opacity=\"0.75\"/><rect x=\"", ToStr(x_6800), "\" y=\"", ToStr(y_6801), "\" width=\"", ToStr(w_6802), "\" height=\"", ToStr(h_6803), "\" fill=\"url(#k64h)\"/><rect x=\"", ToStr(x_6800), "\" y=\"", ToStr(y_6801), "\" width=\"", ToStr(w_6802), "\" height=\"", ToStr(h_6803), "\" fill=\"none\" stroke=\"#6a5030\" stroke-width=\"0.08\"/></g>")));
}, 6, "", true);
PC_6773 = Arr(((V)("#b4a06a")), ((V)("#a6ae78")), ((V)("#c49a7a")), ((V)("#b8946a")));
cart_6774 = Fn((V _arrowThis6816, int _argc6807, V x_6813, V t_6814, V sub_6815, V _a6812, V[] _rest6808) => {
return ((V)(string.Concat("<rect x=\"", ToStr(x_6813), "\" y=\"1\" width=\"11.4\" height=\"5\" fill=\"#f2e4c0\" stroke=\"#6a4a2a\" stroke-width=\"0.2\"/><rect x=\"", ToStr(Call(f1_16, V.Undef, Add(x_6813, ((V)(0.4))))), "\" y=\"1.4\" width=\"10.6\" height=\"4.2\" fill=\"none\" stroke=\"#6a4a2a\" stroke-width=\"0.1\"/><text x=\"", ToStr(Call(f1_16, V.Undef, Add(x_6813, ((V)(5.7))))), "\" y=\"3.5\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_6128), "\" font-style=\"italic\" font-weight=\"700\" font-size=\"1.6\" fill=\"#5a2a1e\">", ToStr(t_6814), "</text><text x=\"", ToStr(Call(f1_16, V.Undef, Add(x_6813, ((V)(5.7))))), "\" y=\"4.9\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_6128), "\" font-size=\"0.7\" fill=\"#5a3a22\" letter-spacing=\"0.08\">", ToStr(sub_6815), "</text>")));
}, 3, "", true);
rose_6775 = Fn((V _arrowThis6825, int _argc6817, V x_6823, V y_6824, V _a6821, V _a6822, V[] _rest6818) => {
return ((V)(string.Concat("<g transform=\"translate(", ToStr(x_6823), " ", ToStr(y_6824), ")\"><circle r=\"1.3\" fill=\"none\" stroke=\"#5a3a22\" stroke-width=\"0.1\"/><path d=\"M0 -2L0.4 -0.4L2 0L0.4 0.4L0 2L-0.4 0.4L-2 0L-0.4 -0.4Z\" fill=\"#5a3a22\"/><path d=\"M0 -2L0.4 -0.4L0 0ZM2 0L0.4 0.4L0 0ZM0 2L-0.4 0.4L0 0ZM-2 0L-0.4 -0.4L0 0Z\" fill=\"#f2e4c0\"/><text y=\"-2.3\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_6128), "\" font-size=\"0.7\" fill=\"#5a3a22\">N</text></g>")));
}, 2, "", true);
if (SEqS(kd_6766, "bdx")) {
m_6770.V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis6833, int _argc6826, V i_6832, V _a6829, V _a6830, V _a6831, V[] _rest6827) => {
return ((V)(string.Concat("<path d=\"M0 ", ToStr(Call(f1_16, V.Undef, ((V)((1D + (ToNum(i_6832) * 1.8)))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((1.4 + (ToNum(Call(R_6750, V.Undef)) * 1.6)))))), "\" stroke=\"#7a9aa0\" stroke-width=\"0.18\" opacity=\"0.6\"/>")));
}, 1, "", true)), "join", ref _ic[961], ((V)(""))));
InvokeC(Arr(Arr(((V)(5.4)), ((V)(4.6)), ((V)(2D)), ((V)(1.1)), ((V)(30D))), Arr(((V)(7.6)), ((V)(6D)), ((V)(2.2)), ((V)(1D)), ((V)(36D))), Arr(((V)(9.4)), ((V)(8D)), ((V)(1.8)), ((V)(1.2)), ((V)(42D))), Arr(((V)(12.4)), ((V)(8.4)), ((V)(2D)), ((V)(1D)), ((V)(38D))), Arr(((V)(13.8)), ((V)(10.6)), ((V)(2.2)), ((V)(1.1)), ((V)(30D))), Arr(((V)(16.4)), ((V)(11.8)), ((V)(1.8)), ((V)(1D)), ((V)(28D))), Arr(((V)(10D)), ((V)(11.2)), ((V)(2D)), ((V)(1D)), ((V)(40D))), Arr(((V)(17.6)), ((V)(15.6)), ((V)(2.2)), ((V)(1.2)), ((V)(10D))), Arr(((V)(22.4)), ((V)(12.4)), ((V)(2D)), ((V)(1.1)), ((V)((-10D)))), Arr(((V)(25D)), ((V)(13.2)), ((V)(2.2)), ((V)(1D)), ((V)((-6D)))), Arr(((V)(23D)), ((V)(16.6)), ((V)(2D)), ((V)(1D)), ((V)(4D))), Arr(((V)(19.6)), ((V)(9.6)), ((V)(1.8)), ((V)(1D)), ((V)(32D)))), "forEach", ref _ic[962], Fn((V _arrowThis6852, int _argc6834, V _a6836, V i_6840, V _a6838, V _a6839, V[] _rest6835) => {
V x_6843 = default;
V y_6845 = default;
V w_6847 = default;
V h_6849 = default;
V r_6851 = default;
{ V _t6841 = ListOf(_a6836);
{ V _t6842 = GetIdx(_t6841, 0D);
x_6843 = _t6842; }
{ V _t6844 = GetIdx(_t6841, 1D);
y_6845 = _t6844; }
{ V _t6846 = GetIdx(_t6841, 2D);
w_6847 = _t6846; }
{ V _t6848 = GetIdx(_t6841, 3D);
h_6849 = _t6848; }
{ V _t6850 = GetIdx(_t6841, 4D);
r_6851 = _t6850; }
}
return ((V)(m_6770.V(Call(parc_6772, V.Undef, x_6843, y_6845, w_6847, h_6849, r_6851, GetIdx(PC_6773, (ToNum(i_6840) % 4D)))).Str));
}, 2, "", true));
m_6770.S("<path d=\"M0 2.4C4 3.6 8 5.4 11 8.6C13.4 11 16.4 12.6 19.6 14.4\" stroke=\"#9ab2b2\" stroke-width=\"1.8\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M19.6 14.4C22 15.4 25 15.8 28.4 16.4M19.6 14.4C20.6 15.8 21.2 16.8 21.6 18\" stroke=\"#9ab2b2\" stroke-width=\"0.8\" fill=\"none\"/><path d=\"M0 2.4C4 3.6 8 5.4 11 8.6C13.4 11 16.4 12.6 19.6 14.4\" stroke=\"#6a8a90\" stroke-width=\"0.12\" fill=\"none\" opacity=\"0.6\"/>");
m_6770.V(Add(Add(Add(Add(Add(Add(Call(vil_6771, V.Undef, ((V)(6.4)), ((V)(4D)), ((V)("St-Est\u00e8phe"))), Call(vil_6771, V.Undef, ((V)(8.8)), ((V)(7.2)), ((V)("Pauillac")))), Call(vil_6771, V.Undef, ((V)(13.4)), ((V)(12.6)), ((V)("Margaux")), ((V)(1D)))), Call(vil_6771, V.Undef, ((V)(17.4)), ((V)(17.2)), ((V)("Pessac")), ((V)(1D)))), Call(vil_6771, V.Undef, ((V)(23.4)), ((V)(12D)), ((V)("St-\u00c9milion")))), Call(cart_6774, V.Undef, ((V)(16.2)), ((V)("Bordeaux")), ((V)("CARTE DES VIGNOBLES")))), Call(rose_6775, V.Undef, ((V)(3.6)), ((V)(15D)))));
} else {
m_6770.V(InvokeC(Call(rep_18, V.Undef, ((V)(26D)), Fn((V _arrowThis6859, int _argc6853, V _a6855, V _a6856, V _a6857, V _a6858, V[] _rest6854) => {
double x_6860 = 0;
double y_6861 = 0;
x_6860 = (1D + (ToNum(Call(R_6750, V.Undef)) * 9D));
y_6861 = (7D + (ToNum(Call(R_6750, V.Undef)) * 10D));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)(x_6860)))), " ", ToStr(Call(f1_16, V.Undef, ((V)(y_6861)))), "l", ToStr(Call(f1_16, V.Undef, ((V)((0.4 + (ToNum(Call(R_6750, V.Undef)) * 0.4)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-0.8) - (ToNum(Call(R_6750, V.Undef)) * 0.4)))))), "\" stroke=\"#8a6a44\" stroke-width=\"0.12\" opacity=\"0.55\"/>")));
return default;
}, 0, "", true)), "join", ref _ic[963], ((V)(""))));
m_6770.S("<path d=\"M28.4 4C26 7 27.6 10 25.6 13C24 15.6 25.4 17 24.6 18\" stroke=\"#9ab2b2\" stroke-width=\"0.9\" fill=\"none\"/><path d=\"M24 1C21 5 17 8.4 13.6 11.4C11 13.6 8 15.6 5 17.6\" stroke=\"#8a5a3a\" stroke-width=\"0.3\" stroke-dasharray=\"0.8 0.4\" fill=\"none\"/>");
Call(rep_18, V.Undef, ((V)(12D)), Fn((V _arrowThis6869, int _argc6862, V i_6868, V _a6865, V _a6866, V _a6867, V[] _rest6863) => {
double t_6870 = 0;
double x_6871 = 0;
double y_6872 = 0;
t_6870 = (ToNum(i_6868) / 11D);
x_6871 = ((24D - (19D * t_6870)) + 1.2);
y_6872 = (1.4 + (16D * t_6870));
m_6770.V(Call(parc_6772, V.Undef, Call(f1_16, V.Undef, ((V)(x_6871))), Call(f1_16, V.Undef, ((V)(y_6872))), ((V)(2.4)), ((V)(1.1)), ((V)((-38D))), GetIdx(PC_6773, (ToNum(i_6868) % 4D))));
return default;
}, 1, "", true));
m_6770.V(Add(Add(Add(Add(Add(Call(vil_6771, V.Undef, ((V)(21.4)), ((V)(3.8)), ((V)("Gevrey")), ((V)(1D))), Call(vil_6771, V.Undef, ((V)(17.2)), ((V)(7.6)), ((V)("Nuits")), ((V)(1D)))), Call(vil_6771, V.Undef, ((V)(12.4)), ((V)(11.8)), ((V)("Beaune")), ((V)(1D)))), Call(vil_6771, V.Undef, ((V)(8.8)), ((V)(15D)), ((V)("Meursault")), ((V)(1D)))), Call(cart_6774, V.Undef, ((V)(1D)), ((V)("Bourgogne")), ((V)("C\u00d4TE D'OR")))), Call(rose_6775, V.Undef, ((V)(26.2)), ((V)(2.8)))));
}
return ((V)(string.Concat(m_6770.Str, string.Concat("<rect width=\"", NumStr(W2_6768), "\" height=\"", NumStr(H2_6769), "\" fill=\"url(#k64v)\"/><rect width=\"", NumStr(W2_6768), "\" height=\"", NumStr(H2_6769), "\" fill=\"none\" stroke=\"#6a4a2a\" stroke-width=\"0.25\"/>"))));
return default;
}, 1, "", true);
s_6759 = new JsStrBuf("");
InvokeC(Arr(((V)((-25D))), ((V)(25D))), "forEach", ref _ic[967], Fn((V _arrowThis6881, int _argc6873, V cx_6879, V j_6880, V _a6877, V _a6878, V[] _rest6874) => {
double LY_6882 = 0;
V grain_6883 = default;
V face_6884 = default;
LY_6882 = ((Y0_6754 + FH_6753) + 3.6);
s_6759.V(Call(WD_4190, V.Undef, C_6749, ((V)(((ToNum(cx_6879) - (FW_6752 / 2D)) - 8D))), ((V)(((Y0_6754 + FH_6753) + 6D))), ((V)(0.04)), ((V)(string.Concat("<ellipse cx=\"", NumStr(((FW_6752 / 2D) + 8D)), "\" cy=\"14\" rx=\"", NumStr(((FW_6752 / 2D) + 5D)), "\" ry=\"16\" fill=\"#ffd890\" opacity=\"0.18\" filter=\"url(#m11b8)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.14;0.24;0.14")), ((V)(9D)), ((V)((ToNum(j_6880) * 2D))), Call(SPL_15, V.Undef, ((V)(2D))))), "</ellipse>")))));
s_6759.V(Call(shW_6131, V.Undef, C_6749, ((V)((ToNum(cx_6879) - (FW_6752 / 2D)))), ((V)((Y0_6754 + FH_6753))), ((V)(FW_6752)), ((V)(FH_6753)), ((V)(0.6)), ((V)(0.38))));
grain_6883 = InvokeC(Call(rep_18, V.Undef, ((V)(18D)), Fn((V _arrowThis6891, int _argc6885, V _a6887, V _a6888, V _a6889, V _a6890, V[] _rest6886) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6750, V.Undef)) * (FW_6752 - 8D)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6750, V.Undef)) * FH_6753))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((2D + (ToNum(Call(R_6750, V.Undef)) * 6D)))))), "\" stroke=\"#2e1a0e\" stroke-width=\"0.18\" opacity=\"0.5\"/>")));
}, 0, "", true)), "join", ref _ic[964], ((V)("")));
face_6884 = ((V)(JsStrBuf.Begin().S(string.Concat("<rect width=\"", NumStr(FW_6752), "\" height=\"", NumStr(FH_6753), "\" fill=\"url(#k64w)\"/>", ToStr(grain_6883), "<path d=\"M0 0L2.2 2.2M", NumStr(FW_6752), " 0L", NumStr((FW_6752 - 2.2)), " 2.2M0 ", NumStr(FH_6753), "L2.2 ", NumStr((FH_6753 - 2.2)), "M", NumStr(FW_6752), " ", NumStr(FH_6753), "L", NumStr((FW_6752 - 2.2)), " ", NumStr((FH_6753 - 2.2)), "\" stroke=\"#1e1008\" stroke-width=\"0.2\"/><rect x=\"0.25\" y=\"0.25\" width=\"", NumStr((FW_6752 - 0.5)), "\" height=\"", NumStr((FH_6753 - 0.5)), "\" fill=\"none\" stroke=\"#7a5236\" stroke-width=\"0.3\"/>")).S(string.Concat("<rect x=\"2.2\" y=\"2.2\" width=\"", NumStr((FW_6752 - 4.4)), "\" height=\"", NumStr((FH_6753 - 4.4)), "\" fill=\"none\" stroke=\"url(#k64g)\" stroke-width=\"0.9\"/><rect x=\"2.65\" y=\"2.65\" width=\"", NumStr((FW_6752 - 5.3)), "\" height=\"", NumStr((FH_6753 - 5.3)), "\" fill=\"#efe6d2\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(16D)), Fn((V _arrowThis6899, int _argc6892, V i_6898, V _a6895, V _a6896, V _a6897, V[] _rest6893) => {
return ((V)(string.Concat("<path d=\"M2.7 ", ToStr(Call(f1_16, V.Undef, ((V)((3D + (ToNum(i_6898) * 1.55)))))), "H", NumStr((FW_6752 - 2.7)), "\" stroke=\"#d8ccb2\" stroke-width=\"0.08\" opacity=\"0.45\"/>")));
}, 1, "", true)), "join", ref _ic[965], ((V)("")))).S(string.Concat("<rect x=\"6.3\" y=\"5.7\" width=\"29.4\" height=\"18.6\" fill=\"#fbf6ea\"/><g transform=\"translate(6.8 6.2)\">", ToStr(Call(mapArt_6758, V.Undef, ((V)((Truthy(j_6880) ? "bgn" : "bdx"))))), "</g><path d=\"M2.65 2.65H14L6 27.35H2.65Z\" fill=\"#ffffff\" opacity=\"0.07\"/><path d=\"M17 2.65H20L12 27.35H9Z\" fill=\"#ffffff\" opacity=\"0.05\"/>")).End()));
s_6759.V(Call(box3_4188, V.Undef, C_6749, NewObj(7).Put("c", Arr(cx_6879, ((V)(Y0_6754)), ((V)(1.3)))).Put("w", ((V)(FW_6752))).Put("h", ((V)(FH_6753))).Put("d", ((V)(2.6))).Put("col", ((V)("#4a2a18"))).Put("r", ((V)(0.3))).Put("dec", NewObj(2).Put("f", face_6884).Put("t", InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis6906, int _argc6900, V _a6902, V _a6903, V _a6904, V _a6905, V[] _rest6901) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_6750, V.Undef)) * 32D))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.4 + (ToNum(Call(R_6750, V.Undef)) * 1.8)))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((3D + (ToNum(Call(R_6750, V.Undef)) * 5D)))))), "\" stroke=\"#2e1a0e\" stroke-width=\"0.18\" opacity=\"0.5\"/>")));
}, 0, "", true)), "join", ref _ic[966], ((V)("")))).V).V));
s_6759.V(Call(WD_4190, V.Undef, C_6749, ((V)((ToNum(cx_6879) - (FW_6752 / 2D)))), ((V)(((Y0_6754 + FH_6753) + 0.2))), ((V)(2.65)), ((V)(string.Concat("<path d=\"M9 0H", NumStr((FW_6752 - 9D)), "L", NumStr(FW_6752), " ", NumStr(FH_6753), "H0Z\" fill=\"url(#k64l)\" opacity=\"0.5\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.42;0.58;0.42")), ((V)(9D)), ((V)((ToNum(j_6880) * 2D))), Call(SPL_15, V.Undef, ((V)(2D))))), "</path>")))));
s_6759.V(Add(Add(Add(Call(cyl3_4189, V.Undef, C_6749, Arr(cx_6879, ((V)((LY_6882 + 1D))), ((V)(0D))), Arr(cx_6879, ((V)((LY_6882 + 1D))), ((V)(0.6))), ((V)(1.5)), BR_6751, NewObj(2).Put("n", ((V)(16D))).Put("mat", ((V)("gloss"))).V), Call(line3_4195, V.Undef, C_6749, Arr(Arr(cx_6879, ((V)((LY_6882 + 1D))), ((V)(0.6))), Arr(cx_6879, ((V)((LY_6882 + 2.4))), ((V)(2.2))), Arr(cx_6879, ((V)((LY_6882 + 1.4))), ((V)(4.2)))), ((V)(0.55)), Call(shade_10, V.Undef, BR_6751, ((V)(0.85))))), Call(cyl3_4189, V.Undef, C_6749, Arr(((V)((ToNum(cx_6879) - 10D))), ((V)(LY_6882)), ((V)(4.6))), Arr(Add(cx_6879, ((V)(10D))), ((V)(LY_6882)), ((V)(4.6))), ((V)(1.25)), BR_6751, NewObj(3).Put("n", ((V)(16D))).Put("mat", ((V)("gloss"))).Put("capCol", Call(shade_10, V.Undef, BR_6751, ((V)(1.1)))).V)), Call(line3_4195, V.Undef, C_6749, Arr(Arr(((V)((ToNum(cx_6879) - 9.4))), ((V)((LY_6882 - 1D))), ((V)(5.35))), Arr(Add(cx_6879, ((V)(9.4))), ((V)((LY_6882 - 1D))), ((V)(5.35)))), ((V)(0.4)), ((V)("#fff2c4")), ((V)("opacity=\"0.9\"")))));
return default;
}, 2, "", true));
s_6759.V(Call(shW_6131, V.Undef, C_6749, ((V)((-48D))), ((V)((RY_6755 + 1D))), ((V)(96D)), ((V)(2D)), ((V)(1D)), ((V)(0.25))));
InvokeC(Arr(((V)((-40D))), ((V)(40D))), "forEach", ref _ic[968], Fn((V _arrowThis6914, int _argc6907, V x_6913, V _a6910, V _a6911, V _a6912, V[] _rest6908) => {
return ((V)(s_6759.V(Add(Call(cyl3_4189, V.Undef, C_6749, Arr(x_6913, ((V)(RY_6755)), ((V)(0D))), Arr(x_6913, ((V)(RY_6755)), ((V)(0.6))), ((V)(1.4)), BR_6751, NewObj(2).Put("n", ((V)(16D))).Put("mat", ((V)("gloss"))).V), Call(cyl3_4189, V.Undef, C_6749, Arr(x_6913, ((V)(RY_6755)), ((V)(0.6))), Arr(x_6913, ((V)(RY_6755)), ((V)(RZ_6756))), ((V)(0.4)), BR_6751, NewObj(1).Put("n", ((V)(10D))).V))).Str));
}, 1, "", true));
s_6759.V(Call(cyl3_4189, V.Undef, C_6749, Arr(((V)((-48D))), ((V)(RY_6755)), ((V)(RZ_6756))), Arr(((V)(48D)), ((V)(RY_6755)), ((V)(RZ_6756))), ((V)(0.7)), BR_6751, NewObj(2).Put("n", ((V)(14D))).Put("mat", ((V)("gloss"))).V));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[969], Fn((V _arrowThis6922, int _argc6915, V sg_6921, V _a6918, V _a6919, V _a6920, V[] _rest6916) => {
return ((V)(s_6759.V(Add(Call(cyl3_4189, V.Undef, C_6749, Arr(((V)((ToNum(sg_6921) * 48D))), ((V)(RY_6755)), ((V)(RZ_6756))), Arr(((V)((ToNum(sg_6921) * 48.8))), ((V)(RY_6755)), ((V)(RZ_6756))), ((V)(1D)), BR_6751, NewObj(2).Put("n", ((V)(14D))).Put("mat", ((V)("gloss"))).V), Call(sp3_6126, V.Undef, C_6749, Arr(((V)((ToNum(sg_6921) * 49.9))), ((V)(RY_6755)), ((V)(RZ_6756))), ((V)(1.1)), BR_6751))).Str));
}, 1, "", true));
InvokeC(Arr(((V)("ladle")), ((V)("skim")), ((V)("slot")), ((V)("whisk")), ((V)("fish")), ((V)("fork")), ((V)("brush"))), "forEach", ref _ic[977], Fn((V _arrowThis6931, int _argc6923, V u_6929, V i_6930, V _a6927, V _a6928, V[] _rest6924) => {
double x_6932 = 0;
double y1_6933 = 0;
double zH_6934 = 0;
V g_6935 = default;
V nk_6936 = default;
x_6932 = ((-39D) + (ToNum(i_6930) * 13D));
y1_6933 = (HY_6757 - 8.8);
zH_6934 = (RZ_6756 + 0.6);
g_6935 = Add(Add(Add(Call(WD_4190, V.Undef, C_6749, ((V)(x_6932)), ((V)(HY_6757)), ((V)((RZ_6756 + 0.2))), ((V)(string.Concat("<circle r=\"0.75\" fill=\"none\" stroke=\"", ToStr(BR_6751), "\" stroke-width=\"0.32\"/>")))), Call(line3_4195, V.Undef, C_6749, Arr(Arr(((V)(x_6932)), ((V)((HY_6757 - 0.6))), ((V)(RZ_6756))), Arr(((V)(x_6932)), ((V)((HY_6757 - 7.6))), ((V)((RZ_6756 + 0.25))))), ((V)(1.35)), ((V)("#8a6438")))), Call(line3_4195, V.Undef, C_6749, Arr(Arr(((V)((x_6932 - 0.32))), ((V)((HY_6757 - 1D))), ((V)((RZ_6756 + 0.1)))), Arr(((V)((x_6932 - 0.32))), ((V)((HY_6757 - 7.2))), ((V)((RZ_6756 + 0.35))))), ((V)(0.35)), ((V)("#c8a070")), ((V)("opacity=\"0.8\"")))), Call(cyl3_4189, V.Undef, C_6749, Arr(((V)(x_6932)), ((V)((HY_6757 - 7.6))), ((V)((RZ_6756 + 0.25)))), Arr(((V)(x_6932)), ((V)(y1_6933)), ((V)((RZ_6756 + 0.3)))), ((V)((SEqS(u_6929, "brush") ? 1.05 : 0.78))), BR_6751, NewObj(2).Put("n", ((V)(12D))).Put("mat", ((V)("gloss"))).V));
nk_6936 = Fn((V _arrowThis6944, int _argc6937, V L_6943, V _a6940, V _a6941, V _a6942, V[] _rest6938) => {
return Add(Call(line3_4195, V.Undef, C_6749, Arr(Arr(((V)(x_6932)), ((V)(y1_6933)), ((V)((RZ_6756 + 0.3)))), Arr(((V)(x_6932)), ((V)((y1_6933 - ToNum(L_6943)))), ((V)(zH_6934)))), ((V)(0.55)), Call(shade_10, V.Undef, BR_6751, ((V)(0.9)))), Call(line3_4195, V.Undef, C_6749, Arr(Arr(((V)((x_6932 - 0.12))), ((V)(y1_6933)), ((V)((RZ_6756 + 0.35)))), Arr(((V)((x_6932 - 0.12))), ((V)((y1_6933 - ToNum(L_6943)))), ((V)(zH_6934)))), ((V)(0.15)), ((V)("#fff0c0")), ((V)("opacity=\"0.7\""))));
}, 1, "", true);
if (SEqS(u_6929, "ladle")) {
g_6935 = Add(g_6935, Add(Add(Call(nk_6936, V.Undef, ((V)(4.4))), Call(sp3_6126, V.Undef, C_6749, Arr(((V)(x_6932)), ((V)((y1_6933 - 6.8))), ((V)((RZ_6756 + 1.2)))), ((V)(2.5)), BR_6751)), Call(line3_4195, V.Undef, C_6749, Arr(Arr(((V)((x_6932 - 2.2))), ((V)((y1_6933 - 6.2))), ((V)((RZ_6756 + 1.4)))), Arr(((V)((x_6932 + 2.2))), ((V)((y1_6933 - 6.2))), ((V)((RZ_6756 + 1.4))))), ((V)(0.25)), ((V)("#fff0c0")))));
} else {
if (SEqS(u_6929, "skim")) {
double r_6945 = 0;
JsStrBuf m_6946 = null;
g_6935 = Add(g_6935, Call(nk_6936, V.Undef, ((V)(4D))));
r_6945 = 3.1;
m_6946 = JsStrBuf.Local("");
{
double q_6947 = 0;
q_6947 = (-2.4);
while (true) {
if (!((q_6947 <= 2.41))) break;
double h_6949 = 0;
h_6949 = System.Math.Sqrt(((r_6945 * r_6945) - (q_6947 * q_6947)));
m_6946.S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)(q_6947)))), " ", ToStr(Call(f1_16, V.Undef, ((V)((-h_6949))))), "V", ToStr(Call(f1_16, V.Undef, ((V)(h_6949)))), "M", ToStr(Call(f1_16, V.Undef, ((V)((-h_6949))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(q_6947)))), "H", ToStr(Call(f1_16, V.Undef, ((V)(h_6949)))), "\" stroke=\"", ToStr(BR_6751), "\" stroke-width=\"0.14\"/>"));
q_6947 = (q_6947 + 0.8);
}
}
g_6935 = Add(g_6935, Call(WD_4190, V.Undef, C_6749, ((V)(x_6932)), ((V)(((y1_6933 - 4D) - r_6945))), ((V)(zH_6934)), ((V)(string.Concat("<circle r=\"", NumStr(r_6945), "\" fill=\"#2a1a0c\" opacity=\"0.15\"/>", m_6946.Str, "<circle r=\"", NumStr(r_6945), "\" fill=\"none\" stroke=\"url(#k64b)\" stroke-width=\"0.55\"/>")))));
} else {
if (SEqS(u_6929, "slot")) {
g_6935 = Add(g_6935, Add(Call(nk_6936, V.Undef, ((V)(3.4))), Call(WD_4190, V.Undef, C_6749, ((V)(x_6932)), ((V)((y1_6933 - 6.6))), ((V)(zH_6934)), ((V)(string.Concat("<ellipse rx=\"2.3\" ry=\"3.3\" fill=\"url(#k64b)\" stroke=\"#8a6420\" stroke-width=\"0.2\"/>", ToStr(InvokeC(InvokeC(Arr(((V)((-1.1))), ((V)(0D)), ((V)(1.1))), "map", ref _ic[970], Fn((V _arrowThis6957, int _argc6950, V sx_6956, V _a6953, V _a6954, V _a6955, V[] _rest6951) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(sx_6956) - 0.25))))), "\" y=\"-1.8\" width=\"0.5\" height=\"3.2\" rx=\"0.25\" fill=\"#3a2810\"/>")));
}, 1, "", true)), "join", ref _ic[971], ((V)("")))), "<ellipse cx=\"-0.9\" cy=\"-1.8\" rx=\"0.6\" ry=\"1\" fill=\"#ffffff\" opacity=\"0.35\"/>"))))));
} else {
if (SEqS(u_6929, "whisk")) {
g_6935 = Add(g_6935, Call(WD_4190, V.Undef, C_6749, ((V)(x_6932)), ((V)(y1_6933)), ((V)(zH_6934)), InvokeC(InvokeC(Arr(((V)(2.6)), ((V)(1.8)), ((V)(0.9)), ((V)(0.2))), "map", ref _ic[972], Fn((V _arrowThis6966, int _argc6958, V w_6964, V j_6965, V _a6962, V _a6963, V[] _rest6959) => {
return ((V)(string.Concat("<path d=\"M0 0C", NumStr((-ToNum(w_6964))), " 3 ", NumStr((-ToNum(w_6964))), " 7.6 0 8.8C", ToStr(w_6964), " 7.6 ", ToStr(w_6964), " 3 0 0Z\" fill=\"none\" stroke=\"", (NumTruthy((ToNum(j_6965) % 2D)) ? "#b8bec4" : "#e4e8ec"), "\" stroke-width=\"0.22\"/>")));
}, 2, "", true)), "join", ref _ic[973], ((V)("")))));
} else {
if (SEqS(u_6929, "fish")) {
g_6935 = Add(g_6935, Add(Call(nk_6936, V.Undef, ((V)(3D))), Call(WD_4190, V.Undef, C_6749, ((V)(x_6932)), ((V)((y1_6933 - 3D))), ((V)(zH_6934)), ((V)(string.Concat("<path d=\"M-1.4 0H1.4L2.8 8.2Q0 9.2 -2.8 8.2Z\" fill=\"url(#k64b)\" stroke=\"#8a6420\" stroke-width=\"0.2\"/>", ToStr(InvokeC(InvokeC(Arr(((V)((-1.2))), ((V)((-0.4))), ((V)(0.4)), ((V)(1.2))), "map", ref _ic[974], Fn((V _arrowThis6974, int _argc6967, V sx_6973, V _a6970, V _a6971, V _a6972, V[] _rest6968) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(sx_6973) * 0.8))))), " 1.6L", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(sx_6973) * 1.3))))), " 7\" stroke=\"#3a2810\" stroke-width=\"0.4\" stroke-linecap=\"round\"/>")));
}, 1, "", true)), "join", ref _ic[975], ((V)(""))))))))));
} else {
if (SEqS(u_6929, "fork")) {
g_6935 = Add(g_6935, Add(Call(nk_6936, V.Undef, ((V)(1.2))), Call(WD_4190, V.Undef, C_6749, ((V)(x_6932)), ((V)((y1_6933 - 1.2))), ((V)(zH_6934)), ((V)("<path d=\"M-1.3 0H1.3V1.2H-1.3Z\" fill=\"url(#k64b)\"/><path d=\"M-1.1 1.2V8.4L-0.75 9.4L-0.4 8.4V1.2ZM0.4 1.2V8.4L0.75 9.4L1.1 8.4V1.2Z\" fill=\"url(#k64b)\" stroke=\"#8a6420\" stroke-width=\"0.12\"/>")))));
} else {
g_6935 = Add(g_6935, Call(WD_4190, V.Undef, C_6749, ((V)(x_6932)), ((V)(y1_6933)), ((V)(zH_6934)), ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis6982, int _argc6975, V j_6981, V _a6978, V _a6979, V _a6980, V[] _rest6976) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)(((-0.9) + (ToNum(j_6981) * 0.22)))))), " 0L", ToStr(Call(f1_16, V.Undef, ((V)(((-1.3) + (ToNum(j_6981) * 0.32)))))), " 5.6\" stroke=\"", (NumTruthy((ToNum(j_6981) % 2D)) ? "#e8d8b0" : "#d8c494"), "\" stroke-width=\"0.3\" stroke-linecap=\"round\"/>")));
}, 1, "", true)), "join", ref _ic[976], ((V)("")))).S("<path d=\"M-1.3 5.2H1.3\" stroke=\"#c8a868\" stroke-width=\"0.4\" opacity=\"0.6\"/>").End()))));
}
}
}
}
}
}
s_6759.V(Call(swayAt_4196, V.Undef, C_6749, Arr(((V)(x_6932)), ((V)((HY_6757 + 0.4))), ((V)(RZ_6756))), ((V)(1.1)), ((V)((4.8 + (ToNum(i_6930) * 0.37)))), ((V)((ToNum(i_6930) * 0.7))), g_6935));
return default;
}, 2, "", true));
InvokeC(Arr(((V)((-39D))), ((V)((-26D))), ((V)((-13D))), ((V)(0D)), ((V)(13D)), ((V)(26D)), ((V)(39D))), "forEach", ref _ic[978], Fn((V _arrowThis6990, int _argc6983, V x_6989, V _a6986, V _a6987, V _a6988, V[] _rest6984) => {
return ((V)(s_6759.V(Call(sHook_6132, V.Undef, C_6749, x_6989, ((V)((RY_6755 + 0.85))), ((V)((RZ_6756 + 0.75))), ((V)(0.75)), ((V)("#b88a32")))).Str));
}, 1, "", true));
return NewObj(3).Put("defs", ((V)(JsStrBuf.Begin().V(DEF19_4192).S("<defs><linearGradient id=\"k64w\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#6a3e22\"/><stop offset=\"0.5\" stop-color=\"#4a2a18\"/><stop offset=\"1\" stop-color=\"#341c0e\"/></linearGradient>").S("<linearGradient id=\"k64g\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0b0\"/><stop offset=\"0.35\" stop-color=\"#e2b456\"/><stop offset=\"0.7\" stop-color=\"#b38432\"/><stop offset=\"1\" stop-color=\"#f2d488\"/></linearGradient>").S("<linearGradient id=\"k64b\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0.4\"><stop offset=\"0\" stop-color=\"#a87a2a\"/><stop offset=\"0.4\" stop-color=\"#f6dc8a\"/><stop offset=\"0.7\" stop-color=\"#c99a3e\"/><stop offset=\"1\" stop-color=\"#8a6420\"/></linearGradient>").S("<linearGradient id=\"k64l\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffe6a8\" stop-opacity=\"0.65\"/><stop offset=\"0.55\" stop-color=\"#ffe0a0\" stop-opacity=\"0.18\"/><stop offset=\"1\" stop-color=\"#ffe0a0\" stop-opacity=\"0\"/></linearGradient>").S("<radialGradient id=\"k64v\" cx=\"50%\" cy=\"50%\" r=\"70%\"><stop offset=\"0.55\" stop-color=\"#8a5a2a\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#8a5a2a\" stop-opacity=\"0.45\"/></radialGradient>").S("<pattern id=\"k64h\" width=\"0.5\" height=\"0.5\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0.5L0.5 0\" stroke=\"#5a4020\" stroke-width=\"0.06\" opacity=\"0.6\"/></pattern></defs>").End()))).Put("front", ((V)(s_6759.Str))).Put("bb", InvokeC(C_6749, "bb", ref _ic[979], ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_6733;
return default;
}, 1, "", true));
Set(N_70, "smart27", Fn((V _arrowThis6998, int _argc6991, V S_6997, V _a6994, V _a6995, V _a6996, V[] _rest6992) => {
V D_6999 = default;
D_6999 = NewObj(5).Put("w", ((V)(122D))).Put("d", ((V)(14D))).Put("mount", ((V)("wall"))).Put("elev", ((V)(40D))).Put("build", Fn((V _arrowThis7006, int _argc7000, V _a7002, V _a7003, V _a7004, V _a7005, V[] _rest7001) => {
return Arr();
}, 0, "build", true)).V;
Set(D_6999, "fx", Fn((V _arrowThis7014, int _argc7007, V ctx_7013, V _a7010, V _a7011, V _a7012, V[] _rest7008) => {
V C_7015 = default;
V k_7016 = default;
double PX_7017 = 0;
double PW_7018 = 0;
double PY0_7019 = 0;
double PH_7020 = 0;
V CH_7021 = default;
V s_7022 = default;
V RC_7023 = default;
V dish_7024 = default;
V KT_7025 = default;
JsStrBuf ui_7026 = null;
V orb_7027 = default;
V SP_7028 = default;
C_7015 = Call(camW_4185, V.Undef, ctx_7013);
k_7016 = GetC(C_7015, "k", ref _ic[980]);
PX_7017 = (-58D);
PW_7018 = 64D;
PY0_7019 = 12D;
PH_7020 = 42D;
CH_7021 = ((V)("#d8b878"));
Call(ext_4191, V.Undef, C_7015, Arr(Arr(((V)((-62D))), ((V)(((PY0_7019 + PH_7020) + 6D))), ((V)(0D))), Arr(((V)(60D)), ((V)(8D)), ((V)(0D))), Arr(((V)(60D)), ((V)(8D)), ((V)(12D)))));
s_7022 = Add(Call(WD_4190, V.Undef, C_7015, ((V)((PX_7017 - 5D))), ((V)(((PY0_7019 + PH_7020) + 5D))), ((V)(0.04)), ((V)(string.Concat("<rect width=\"", NumStr((PW_7018 + 10D)), "\" height=\"", NumStr((PH_7020 + 10D)), "\" rx=\"6\" fill=\"#ffcf7a\" opacity=\"0.2\" filter=\"url(#m11b8)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.16;0.26;0.16")), ((V)(8D)), ((V)(0D)), Call(SPL_15, V.Undef, ((V)(2D))))), "</rect>")))), Call(shW_6131, V.Undef, C_7015, ((V)(PX_7017)), ((V)((PY0_7019 + PH_7020))), ((V)(PW_7018)), ((V)(PH_7020)), ((V)(0.8)), ((V)(0.35))));
RC_7023 = Arr(NewObj(5).Put("t", ((V)("Saffron Risotto"))).Put("m", ((V)("4 servings \u00b7 35 min"))).Put("st", Arr(((V)("Toast the rice in butter")), ((V)("Ladle in warm stock")), ((V)("Fold in saffron + parmesan")))).Put("tm", ((V)("18:00"))).Put("ing", Arr(((V)("Arborio")), ((V)("Saffron")), ((V)("Parmesan")), ((V)("Shallot")))).V, NewObj(5).Put("t", ((V)("Lemon Meringue Tart"))).Put("m", ((V)("8 slices \u00b7 1 h 10"))).Put("st", Arr(((V)("Blind-bake the pastry")), ((V)("Whisk the lemon curd")), ((V)("Torch the meringue")))).Put("tm", ((V)("25:00"))).Put("ing", Arr(((V)("Lemons")), ((V)("Eggs")), ((V)("Butter")), ((V)("Sugar")))).V, NewObj(5).Put("t", ((V)("Coq au Vin"))).Put("m", ((V)("6 servings \u00b7 2 h"))).Put("st", Arr(((V)("Brown the chicken")), ((V)("Deglaze with Burgundy")), ((V)("Simmer with mushrooms")))).Put("tm", ((V)("90:00"))).Put("ing", Arr(((V)("Chicken")), ((V)("Burgundy")), ((V)("Mushrooms")), ((V)("Onions")))).V);
dish_7024 = Fn((V _arrowThis7036, int _argc7029, V i_7035, V _a7032, V _a7033, V _a7034, V[] _rest7030) => {
V Q_7037 = default;
V pt_7038 = default;
JsStrBuf o_7039 = null;
Q_7037 = Call(rng_13, V.Undef, ((V)(JsStrBuf.Begin().S("dish27").V(i_7035).End())));
pt_7038 = FnTup((V _arrowThis7048, int _argc7040, V rx_7046, V ry_7047, V _a7044, V _a7045, V[] _rest7041) => {
double a_7049 = 0;
double d_7050 = 0;
a_7049 = ((ToNum(Call(Q_7037, V.Undef)) * 2D) * PI_11);
d_7050 = (System.Math.Sqrt(ToNum(Call(Q_7037, V.Undef))) * 0.88);
return new Tup(((V)((13D + ((FdLibm.Cos(a_7049) * ToNum(rx_7046)) * d_7050)))), ((V)((22D + ((FdLibm.Sin(a_7049) * ToNum(ry_7047)) * d_7050)))));
return default;
}, 2, "", true);
o_7039 = JsStrBuf.Local(string.Concat("<circle cx=\"13.4\" cy=\"22.6\" r=\"8.2\" fill=\"#000000\" opacity=\"0.35\" filter=\"url(#m12b1)\"/><circle cx=\"13\" cy=\"22\" r=\"8\" fill=\"#efe4cc\"/><circle cx=\"13\" cy=\"22\" r=\"7.7\" fill=\"none\" stroke=\"", ToStr(CH_7021), "\" stroke-width=\"0.25\"/><circle cx=\"13\" cy=\"22\" r=\"5.6\" fill=\"#f8f0de\"/>"));
if (SEqN(i_7035, 0D)) {
o_7039.S("<ellipse cx=\"13\" cy=\"22.2\" rx=\"4.6\" ry=\"3.8\" fill=\"#e6b648\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(40D)), Fn((V _arrowThis7057, int _argc7051, V _a7053, V _a7054, V _a7055, V _a7056, V[] _rest7052) => {
V x_7058 = default;
V y_7059 = default;
{ Tup _t7060 = CallT(pt_7038, V.Undef, ((V)(4.4)), ((V)(3.6))).Listed();
x_7058 = _t7060.Get(0);
y_7059 = _t7060.Get(1);
}
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, x_7058)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y_7059)), "\" rx=\"0.42\" ry=\"0.22\" fill=\"#f6dc8a\"/>")));
return default;
}, 0, "", true)), "join", ref _ic[981], ((V)("")))).V(InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis7067, int _argc7061, V _a7063, V _a7064, V _a7065, V _a7066, V[] _rest7062) => {
V x_7068 = default;
V y_7069 = default;
{ Tup _t7070 = CallT(pt_7038, V.Undef, ((V)(3.6)), ((V)(3D))).Listed();
x_7068 = _t7070.Get(0);
y_7069 = _t7070.Get(1);
}
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, x_7068)), " ", ToStr(Call(f1_16, V.Undef, y_7069)), "l", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(Call(Q_7037, V.Undef)) - 0.5) * 1.4))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((ToNum(Call(Q_7037, V.Undef)) - 0.5) * 1D))))), "\" stroke=\"#c83a1e\" stroke-width=\"0.18\"/>")));
return default;
}, 0, "", true)), "join", ref _ic[982], ((V)("")))).S("<path d=\"M11 20.6l1.6 -0.4l0.4 1.2l-1.4 0.3z M14.6 23l1.4 0.2l-0.2 1.1l-1.3 -0.3z\" fill=\"#fbf6ea\" opacity=\"0.9\"/><ellipse cx=\"14.4\" cy=\"20.6\" rx=\"0.9\" ry=\"0.45\" transform=\"rotate(-30 14.4 20.6)\" fill=\"#5a8a3a\"/><ellipse cx=\"15.2\" cy=\"21\" rx=\"0.8\" ry=\"0.4\" transform=\"rotate(20 15.2 21)\" fill=\"#6a9a4a\"/>");
} else {
if (SEqN(i_7035, 1D)) {
o_7039.S("<circle cx=\"13\" cy=\"22\" r=\"4.9\" fill=\"#cf9a58\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(22D)), Fn((V _arrowThis7078, int _argc7071, V j_7077, V _a7074, V _a7075, V _a7076, V[] _rest7072) => {
double a_7079 = 0;
a_7079 = (((ToNum(j_7077) / 22D) * 2D) * PI_11);
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((13D + (FdLibm.Cos(a_7079) * 4.9)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((22D + (FdLibm.Sin(a_7079) * 4.9)))))), "\" r=\"0.55\" fill=\"#b88040\"/>")));
return default;
}, 1, "", true)), "join", ref _ic[983], ((V)("")))).S("<circle cx=\"13\" cy=\"22\" r=\"4.1\" fill=\"#f0cc3a\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(2D)), ((V)((-1.2)))), Arr(((V)((-2D))), ((V)((-1.2)))), Arr(((V)(2D)), ((V)(1.4))), Arr(((V)((-2D))), ((V)(1.4))), Arr(((V)(0D)), ((V)(2.6))), Arr(((V)(0D)), ((V)((-2.6))))), "map", ref _ic[984], Fn((V _arrowThis7091, int _argc7080, V _a7082, V _a7083, V _a7084, V _a7085, V[] _rest7081) => {
V dx_7088 = default;
V dy_7090 = default;
{ V _t7086 = ListOf(_a7082);
{ V _t7087 = GetIdx(_t7086, 0D);
dx_7088 = _t7087; }
{ V _t7089 = GetIdx(_t7086, 1D);
dy_7090 = _t7089; }
}
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, Add(((V)(13D)), dx_7088))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, Add(((V)(22D)), dy_7090))), "\" r=\"1\" fill=\"#fbf6ea\"/><circle cx=\"", ToStr(Call(f1_16, V.Undef, Add(((V)(12.7)), dx_7088))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, Add(((V)(21.6)), dy_7090))), "\" r=\"0.38\" fill=\"#d8a060\"/>")));
}, 1, "", true)), "join", ref _ic[985], ((V)(""))));
} else {
o_7039.S("<ellipse cx=\"13\" cy=\"22\" rx=\"4.8\" ry=\"4\" fill=\"#5e1a1e\"/><ellipse cx=\"11.8\" cy=\"20.6\" rx=\"2.2\" ry=\"0.9\" fill=\"#8a3036\" opacity=\"0.6\"/>").V(InvokeC(InvokeC(Arr(Arr(((V)(11.4)), ((V)(22.4)), ((V)(1.8)), ((V)(1.1))), Arr(((V)(14.6)), ((V)(21.2)), ((V)(1.6)), ((V)(1D))), Arr(((V)(13.6)), ((V)(24D)), ((V)(1.5)), ((V)(0.9)))), "map", ref _ic[986], Fn((V _arrowThis7107, int _argc7092, V _a7094, V _a7095, V _a7096, V _a7097, V[] _rest7093) => {
V x_7100 = default;
V y_7102 = default;
V a_7104 = default;
V b_7106 = default;
{ V _t7098 = ListOf(_a7094);
{ V _t7099 = GetIdx(_t7098, 0D);
x_7100 = _t7099; }
{ V _t7101 = GetIdx(_t7098, 1D);
y_7102 = _t7101; }
{ V _t7103 = GetIdx(_t7098, 2D);
a_7104 = _t7103; }
{ V _t7105 = GetIdx(_t7098, 3D);
b_7106 = _t7105; }
}
return ((V)(string.Concat("<ellipse cx=\"", ToStr(x_7100), "\" cy=\"", ToStr(y_7102), "\" rx=\"", ToStr(a_7104), "\" ry=\"", ToStr(b_7106), "\" fill=\"#b87448\"/><ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_7100) - 0.3))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(y_7102) - 0.3))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(a_7104) * 0.5))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(b_7106) * 0.4))))), "\" fill=\"#d89a6a\"/>")));
}, 1, "", true)), "join", ref _ic[987], ((V)("")))).S("<path d=\"M15.6 23.4a0.9 0.9 0 0 1 1.8 0z M10 20.4a0.8 0.8 0 0 1 1.6 0z\" fill=\"#e0d0b0\"/><circle cx=\"10.4\" cy=\"23.8\" r=\"0.5\" fill=\"#e07a30\"/><circle cx=\"16.4\" cy=\"21.4\" r=\"0.45\" fill=\"#e07a30\"/><circle cx=\"12.4\" cy=\"19.4\" r=\"0.55\" fill=\"#f2ead8\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis7114, int _argc7108, V _a7110, V _a7111, V _a7112, V _a7113, V[] _rest7109) => {
V x_7115 = default;
V y_7116 = default;
{ Tup _t7117 = CallT(pt_7038, V.Undef, ((V)(4.2)), ((V)(3.4))).Listed();
x_7115 = _t7117.Get(0);
y_7116 = _t7117.Get(1);
}
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, x_7115)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y_7116)), "\" r=\"0.2\" fill=\"#6a9a4a\"/>")));
return default;
}, 0, "", true)), "join", ref _ic[988], ((V)(""))));
}
}
return ((V)(o_7039.Str));
return default;
}, 1, "", true);
KT_7025 = Arr(Arr(((V)("1;1;0;0;1")), ((V)("0;0.31;0.333;0.977;1"))), Arr(((V)("0;0;1;1;0;0")), ((V)("0;0.333;0.356;0.643;0.666;1"))), Arr(((V)("0;0;1;1;0")), ((V)("0;0.666;0.689;0.977;1"))));
ui_7026 = new JsStrBuf(string.Concat(string.Concat("<rect width=\"", NumStr(PW_7018), "\" height=\"", NumStr(PH_7020), "\" fill=\"url(#k84g)\"/><text x=\"3\" y=\"4\" font-family=\"", ToStr(SANS_6130), "\" font-size=\"1.3\" fill=\"#c8a868\" letter-spacing=\"0.35\">CHEF'S TABLE</text><text x=\"61\" y=\"4\" text-anchor=\"end\" font-family=\"", ToStr(SANS_6130), "\" font-size=\"1.3\" fill=\"#c8a868\">18:42</text><path d=\"M3 5.6H61\" stroke=\"#5a4a32\" stroke-width=\"0.12\"/>"), string.Concat("<g>", ToStr(Call(at_47, V.Undef, ((V)("translate")), ((V)("0 0;0 0;0 4.4;0 4.4;0 8.8;0 8.8;0 0")), ((V)(10D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.3;0.34;0.63;0.67;0.97;1\"")))), "<rect x=\"24.2\" y=\"17.3\" width=\"25.4\" height=\"3.2\" rx=\"0.6\" fill=\"#f2c66a\" opacity=\"0.13\"/></g>"), string.Concat("<circle cx=\"55\" cy=\"22\" r=\"4.4\" fill=\"none\" stroke=\"#3a3024\" stroke-width=\"0.7\"/><circle cx=\"55\" cy=\"22\" r=\"4.4\" fill=\"none\" stroke=\"#f2c66a\" stroke-width=\"0.7\" stroke-linecap=\"round\" stroke-dasharray=\"27.65\" transform=\"rotate(-90 55 22)\">", ToStr(Call(an_14, V.Undef, ((V)("stroke-dashoffset")), ((V)("27.65;0")), ((V)(10D)), ((V)(0D)))), "</circle>"), string.Concat("<rect x=\"3\" y=\"33.4\" width=\"58\" height=\"0.5\" rx=\"0.25\" fill=\"#3a3024\"/><rect x=\"3\" y=\"33.4\" width=\"20\" height=\"0.5\" rx=\"0.25\" fill=\"#f2c66a\">", ToStr(Call(an_14, V.Undef, ((V)("width")), ((V)("0;58")), ((V)(10D)), ((V)(0D)))), "</rect>")));
InvokeC(RC_7023, "forEach", ref _ic[996], Fn((V _arrowThis7126, int _argc7118, V r_7124, V i_7125, V _a7122, V _a7123, V[] _rest7119) => {
JsStrBuf g_7127 = null;
g_7127 = new JsStrBuf(JsStrBuf.Begin().V(Call(dish_7024, V.Undef, i_7125)).S(string.Concat("<text x=\"25\" y=\"11.6\" font-family=\"", ToStr(SERIF_6128), "\" font-style=\"italic\" font-size=\"3.2\" fill=\"#f6e2a8\">", ToStr(Call(xe_6127, V.Undef, GetC(r_7124, "t", ref _ic[989]))), "</text><text x=\"25\" y=\"14.4\" font-family=\"", ToStr(SANS_6130), "\" font-size=\"1.3\" fill=\"#b89a60\" letter-spacing=\"0.1\">", ToStr(Call(xe_6127, V.Undef, GetC(r_7124, "m", ref _ic[990]))), "</text>")).End());
InvokeC(GetC(r_7124, "st", ref _ic[991]), "forEach", ref _ic[992], Fn((V _arrowThis7136, int _argc7128, V t_7134, V j_7135, V _a7132, V _a7133, V[] _rest7129) => {
double y_7137 = 0;
y_7137 = (19.4 + (ToNum(j_7135) * 4.4));
g_7127.S(string.Concat("<circle cx=\"26\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((y_7137 - 0.5))))), "\" r=\"1.1\" fill=\"none\" stroke=\"", ToStr(CH_7021), "\" stroke-width=\"0.2\"/><text x=\"26\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)(y_7137)))), "\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6130), "\" font-size=\"1.2\" fill=\"", ToStr(CH_7021), "\">", ToStr(Add(j_7135, ((V)(1D)))), "</text><text x=\"28\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)(y_7137)))), "\" font-family=\"", ToStr(SANS_6130), "\" font-size=\"1.45\" fill=\"#ecd8a6\">", ToStr(Call(xe_6127, V.Undef, t_7134)), "</text>"));
return default;
}, 2, "", true));
g_7127.S(string.Concat("<text x=\"55\" y=\"22.6\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6130), "\" font-size=\"1.9\" fill=\"#f6e2a8\">", ToStr(GetC(r_7124, "tm", ref _ic[993])), "</text><text x=\"55\" y=\"24.4\" text-anchor=\"middle\" font-family=\"", ToStr(SANS_6130), "\" font-size=\"0.8\" fill=\"#b89a60\" letter-spacing=\"0.2\">MIN</text>"));
InvokeC(GetC(r_7124, "ing", ref _ic[994]), "forEach", ref _ic[995], Fn((V _arrowThis7146, int _argc7138, V t_7144, V j_7145, V _a7142, V _a7143, V[] _rest7139) => {
double x_7147 = 0;
x_7147 = (3D + (ToNum(j_7145) * 14.6));
g_7127.S(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)(x_7147)))), "\" y=\"36.4\" width=\"13.4\" height=\"3\" rx=\"1.5\" fill=\"#241d16\" stroke=\"#6a5638\" stroke-width=\"0.18\"/><circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((x_7147 + 1.6))))), "\" cy=\"37.9\" r=\"0.62\" fill=\"", (LtN(j_7145, 2D) ? "#f2c66a" : "none"), "\" stroke=\"#f2c66a\" stroke-width=\"0.18\"/>", (LtN(j_7145, 2D) ? string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((x_7147 + 1.25))))), " 37.9l0.3 0.3l0.55 -0.6\" stroke=\"#1c1712\" stroke-width=\"0.2\" fill=\"none\"/>") : ""), "<text x=\"", ToStr(Call(f1_16, V.Undef, ((V)((x_7147 + 2.8))))), "\" y=\"38.4\" font-family=\"", ToStr(SANS_6130), "\" font-size=\"1.2\" fill=\"#d8c090\">", ToStr(Call(xe_6127, V.Undef, t_7144)), "</text>"));
return default;
}, 2, "", true));
ui_7026.S(string.Concat("<g opacity=\"", NumStr((Truthy(i_7125) ? 0D : 1D)), "\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), GetIdx(GetK(KT_7025, i_7125), 0D), ((V)(30D)), ((V)(0D)), ((V)(JsStrBuf.Begin().S(" keyTimes=\"").V(GetIdx(GetK(KT_7025, i_7125), 1D)).S("\"").End())))), g_7127.Str, "</g>"));
return default;
}, 2, "", true));
ui_7026.S(string.Concat("<path d=\"M12 0H20L6 ", NumStr(PH_7020), "H0Z\" fill=\"#ffffff\" opacity=\"0.04\"/><rect x=\"0.3\" y=\"0.3\" width=\"", NumStr((PW_7018 - 0.6)), "\" height=\"", NumStr((PH_7020 - 0.6)), "\" rx=\"0.6\" fill=\"none\" stroke=\"url(#k84b)\" stroke-width=\"0.6\"/>"));
s_7022 = Add(s_7022, Call(box3_4188, V.Undef, C_7015, NewObj(7).Put("c", Arr(((V)((PX_7017 + (PW_7018 / 2D)))), ((V)(PY0_7019)), ((V)(0.7)))).Put("w", ((V)(PW_7018))).Put("h", ((V)(PH_7020))).Put("d", ((V)(1.4))).Put("col", ((V)("#1c1712"))).Put("r", ((V)(0.3))).Put("dec", NewObj(1).Put("f", ((V)(ui_7026.Str))).V).V));
InvokeC(Arr(Arr(((V)((PX_7017 + 2.4))), ((V)((PY0_7019 + 2.4)))), Arr(((V)(((PX_7017 + PW_7018) - 2.4))), ((V)((PY0_7019 + 2.4)))), Arr(((V)((PX_7017 + 2.4))), ((V)(((PY0_7019 + PH_7020) - 2.4)))), Arr(((V)(((PX_7017 + PW_7018) - 2.4))), ((V)(((PY0_7019 + PH_7020) - 2.4))))), "forEach", ref _ic[997], Fn((V _arrowThis7159, int _argc7148, V _a7150, V _a7151, V _a7152, V _a7153, V[] _rest7149) => {
V x_7156 = default;
V y_7158 = default;
{ V _t7154 = ListOf(_a7150);
{ V _t7155 = GetIdx(_t7154, 0D);
x_7156 = _t7155; }
{ V _t7157 = GetIdx(_t7154, 1D);
y_7158 = _t7157; }
}
return (s_7022 = Add(s_7022, Call(cyl3_4189, V.Undef, C_7015, Arr(x_7156, y_7158, ((V)(1.4))), Arr(x_7156, y_7158, ((V)(1.9))), ((V)(0.85)), CH_7021, NewObj(2).Put("n", ((V)(14D))).Put("mat", ((V)("gloss"))).V)));
}, 1, "", true));
orb_7027 = Fn((V _arrowThis7171, int _argc7160, V q_7166, V r_7167, V sp_7168, V ph_7169, V[] _rest7161) => {
V col_7172 = default;
V ty_7173 = default;
V c_7174 = default;
V cx_7175 = default;
V cy_7176 = default;
double Rr_7177 = 0;
V id_7178 = default;
V Q_7179 = default;
JsStrBuf fl_7180 = null;
V body_7181 = default;
V du_7170 = default;
du_7170 = (_argc7160 > 4 ? _rest7161[0] : V.Undef);
{ V _t7182 = sp_7168;
{ V _t7183 = ListOf(_t7182);
{ V _t7184 = GetIdx(_t7183, 0D);
col_7172 = _t7184; }
{ V _t7185 = GetIdx(_t7183, 1D);
ty_7173 = _t7185; }
} }
c_7174 = InvokeC(C_7015, "P", ref _ic[998], q_7166);
cx_7175 = GetIdx(c_7174, 0D);
cy_7176 = GetIdx(c_7174, 1D);
Rr_7177 = (ToNum(r_7167) * ToNum(k_7016));
id_7178 = InvokeC(C_7015, "u", ref _ic[999], ((V)("ob")));
Q_7179 = Call(rng_13, V.Undef, ((V)(JsStrBuf.Begin().S("orb").V(col_7172).End())));
fl_7180 = JsStrBuf.Local(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cx_7175) - Rr_7177))))), "\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cy_7176) - (Rr_7177 * 0.08)))))), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((2D * Rr_7177))))), "\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7177 * 1.1))))), "\" fill=\"", ToStr(col_7172), "\"/>"));
fl_7180.V(InvokeC(Call(rep_18, V.Undef, ((V)((SEqS(ty_7173, "bd") ? 18D : 36D))), Fn((V _arrowThis7192, int _argc7186, V _a7188, V _a7189, V _a7190, V _a7191, V[] _rest7187) => {
V x_7193 = default;
V y_7194 = default;
V sc_7195 = default;
x_7193 = Add(cx_7175, ((V)((((ToNum(Call(Q_7179, V.Undef)) - 0.5) * 1.8) * Rr_7177))));
y_7194 = Add(cy_7176, ((V)(((ToNum(Call(Q_7179, V.Undef)) * Rr_7177) * 0.95))));
sc_7195 = Call(shade_10, V.Undef, col_7172, ((V)((0.75 + (ToNum(Call(Q_7179, V.Undef)) * 0.5)))));
if (SEqS(ty_7173, "th")) {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, x_7193)), " ", ToStr(Call(f1_16, V.Undef, y_7194)), "l", ToStr(Call(f1_16, V.Undef, ((V)((((ToNum(Call(Q_7179, V.Undef)) - 0.5) * 1.4) * ToNum(k_7016)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((((ToNum(Call(Q_7179, V.Undef)) - 0.5) * 0.9) * ToNum(k_7016)))))), "\" stroke=\"", (LtN(Call(Q_7179, V.Undef), 0.5) ? "#e85a2a" : "#8a1e10"), "\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.14 * ToNum(k_7016)))))), "\"/>")));
}
if (SEqS(ty_7173, "bd")) {
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, x_7193)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y_7194)), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.42 * ToNum(k_7016)))))), "\" fill=\"", ToStr(sc_7195), "\"/><circle cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_7193) - (0.12 * ToNum(k_7016))))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(y_7194) - (0.12 * ToNum(k_7016))))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.12 * ToNum(k_7016)))))), "\" fill=\"#ffffff\" opacity=\"0.4\"/>")));
}
if (SEqS(ty_7173, "pd")) {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, x_7193)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y_7194)), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 * ToNum(k_7016)))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.32 * ToNum(k_7016)))))), "\" transform=\"rotate(", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(Q_7179, V.Undef)) * 180D))))), " ", ToStr(Call(f1_16, V.Undef, x_7193)), " ", ToStr(Call(f1_16, V.Undef, y_7194)), ")\" fill=\"", ToStr(sc_7195), "\"/>")));
}
if (SEqS(ty_7173, "cr")) {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, x_7193)), "\" y=\"", ToStr(Call(f1_16, V.Undef, y_7194)), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_7016)))))), "\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.3 * ToNum(k_7016)))))), "\" transform=\"rotate(", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(Q_7179, V.Undef)) * 90D))))), " ", ToStr(Call(f1_16, V.Undef, x_7193)), " ", ToStr(Call(f1_16, V.Undef, y_7194)), ")\" fill=\"#ffffff\" stroke=\"#c8c4bc\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.04 * ToNum(k_7016)))))), "\"/>")));
}
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, x_7193)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, y_7194)), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.12 * ToNum(k_7016)))))), "\" fill=\"", ToStr(sc_7195), "\"/>")));
return default;
}, 0, "", true)), "join", ref _ic[1000], ((V)(""))));
fl_7180.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, cx_7175)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cy_7176) - (Rr_7177 * 0.08)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7177 * 0.92))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7177 * 0.2))))), "\" fill=\"", ToStr(Call(shade_10, V.Undef, col_7172, ((V)(1.18)))), "\"/>"));
body_7181 = ((V)(JsStrBuf.Begin().S(string.Concat("<defs><clipPath id=\"", ToStr(id_7178), "\"><circle cx=\"", ToStr(Call(f1_16, V.Undef, cx_7175)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, cy_7176)), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7177 * 0.93))))), "\"/></clipPath></defs><circle cx=\"", ToStr(Call(f1_16, V.Undef, cx_7175)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, cy_7176)), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)(Rr_7177)))), "\" fill=\"#fff4dc\" opacity=\"0.12\"/>")).S(string.Concat("<g clip-path=\"url(#", ToStr(id_7178), ")\">", fl_7180.Str, "<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cx_7175) - Rr_7177))))), "\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cy_7176) - Rr_7177))))), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((2D * Rr_7177))))), "\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((2D * Rr_7177))))), "\" fill=\"url(#k84s)\"/></g>")).S(string.Concat("<circle cx=\"", ToStr(Call(f1_16, V.Undef, cx_7175)), "\" cy=\"", ToStr(Call(f1_16, V.Undef, cy_7176)), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)(Rr_7177)))), "\" fill=\"none\" stroke=\"#f6ead0\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.28 * ToNum(k_7016)))))), "\" opacity=\"0.75\"/><path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cx_7175) - (Rr_7177 * 0.72)))))), " ", ToStr(Call(f1_16, V.Undef, Add(cy_7176, ((V)((Rr_7177 * 0.6)))))), "Q", ToStr(Call(f1_16, V.Undef, cx_7175)), " ", ToStr(Call(f1_16, V.Undef, Add(cy_7176, ((V)((Rr_7177 * 1.06)))))), " ", ToStr(Call(f1_16, V.Undef, Add(cx_7175, ((V)((Rr_7177 * 0.72)))))), " ", ToStr(Call(f1_16, V.Undef, Add(cy_7176, ((V)((Rr_7177 * 0.6)))))), "\" stroke=\"#ffd890\" stroke-width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.35 * ToNum(k_7016)))))), "\" fill=\"none\" opacity=\"0.7\"/>")).S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cx_7175) - (Rr_7177 * 0.38)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cy_7176) - (Rr_7177 * 0.44)))))), "\" rx=\"", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7177 * 0.3))))), "\" ry=\"", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7177 * 0.15))))), "\" transform=\"rotate(-38 ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cx_7175) - (Rr_7177 * 0.38)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cy_7176) - (Rr_7177 * 0.44)))))), ")\" fill=\"#ffffff\" opacity=\"0.7\"/><circle cx=\"", ToStr(Call(f1_16, V.Undef, Add(cx_7175, ((V)((Rr_7177 * 0.42)))))), "\" cy=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cy_7176) - (Rr_7177 * 0.2)))))), "\" r=\"", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7177 * 0.06))))), "\" fill=\"#ffffff\" opacity=\"0.8\"/>")).S(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cx_7175) - (Rr_7177 * 0.26)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(cy_7176) - (Rr_7177 * 0.9)))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7177 * 0.52))))), "v", ToStr(Call(f1_16, V.Undef, ((V)(((-Rr_7177) * 0.24))))), "q0 ", ToStr(Call(f1_16, V.Undef, ((V)(((-Rr_7177) * 0.12))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-Rr_7177) * 0.1))))), " ", ToStr(Call(f1_16, V.Undef, ((V)(((-Rr_7177) * 0.12))))), "h", ToStr(Call(f1_16, V.Undef, ((V)(((-Rr_7177) * 0.32))))), "q", ToStr(Call(f1_16, V.Undef, ((V)(((-Rr_7177) * 0.1))))), " 0 ", ToStr(Call(f1_16, V.Undef, ((V)(((-Rr_7177) * 0.1))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((Rr_7177 * 0.12))))), "Z\" fill=\"url(#k84b)\"/>")).End()));
return ((V)(string.Concat("<g>", ToStr(Call(at_47, V.Undef, ((V)("translate")), ((V)(JsStrBuf.Begin().S("0 0;0 ").V(Call(f1_16, V.Undef, ((V)(((-1.5) * ToNum(k_7016)))))).S(";0 0").End())), du_7170, ((V)((-ToNum(ph_7169)))), Call(SPL_15, V.Undef, ((V)(2D))))), ToStr(body_7181), "</g>")));
return default;
}, 5, "", true);
SP_7028 = Arr(Arr(((V)("#c8401e")), ((V)("th"))), Arr(((V)("#b8321e")), ((V)("pw"))), Arr(((V)("#e0a020")), ((V)("pw"))), Arr(((V)("#d86a7a")), ((V)("bd"))), Arr(((V)("#8aa060")), ((V)("pd"))), Arr(((V)("#2e2826")), ((V)("bd"))), Arr(((V)("#f2efe8")), ((V)("cr"))), Arr(((V)("#7a2a30")), ((V)("pw"))));
InvokeC(Arr(((V)(14D)), ((V)(34D))), "forEach", ref _ic[1006], Fn((V _arrowThis7204, int _argc7196, V SY_7202, V row_7203, V _a7200, V _a7201, V[] _rest7197) => {
V XS_7205 = default;
V PH2_7206 = default;
JsStrBuf top_7207 = null;
XS_7205 = InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _ic[1001], Fn((V _arrowThis7215, int _argc7208, V i_7214, V _a7211, V _a7212, V _a7213, V[] _rest7209) => {
return ((V)((17.5 + (ToNum(i_7214) * 11D))));
}, 1, "", true));
PH2_7206 = InvokeC(XS_7205, "map", ref _ic[1002], FnTup((V _arrowThis7224, int _argc7216, V x_7222, V i_7223, V _a7220, V _a7221, V[] _rest7217) => {
return new Tup(((V)((ToNum(Add(((V)((ToNum(row_7203) * 4D))), i_7223)) * 0.9))), ((V)((5.2 + ((ToNum(Add(((V)((ToNum(row_7203) * 4D))), i_7223)) % 3D) * 0.6)))));
}, 2, "", true));
top_7207 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"44\" height=\"9\" fill=\"url(#k84w)\"/>").V(InvokeC(Call(rep_18, V.Undef, ((V)(8D)), Fn((V _arrowThis7232, int _argc7225, V j_7231, V _a7228, V _a7229, V _a7230, V[] _rest7226) => {
return ((V)(string.Concat("<path d=\"M0 ", ToStr(Call(f1_16, V.Undef, ((V)((0.6 + (ToNum(j_7231) * 1.1)))))), "q14 0.3 22 -0.1t22 0.2\" stroke=\"#2a160c\" stroke-width=\"0.12\" fill=\"none\" opacity=\"0.5\"/>")));
}, 1, "", true)), "join", ref _ic[1003], ((V)("")))).End());
InvokeC(XS_7205, "forEach", ref _ic[1004], Fn((V _arrowThis7241, int _argc7233, V x_7239, V i_7240, V _a7237, V _a7238, V[] _rest7234) => {
return ((V)(top_7207.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(x_7239) - 12D))))), "\" cy=\"4.5\" rx=\"3.2\" ry=\"2.4\" fill=\"url(#k84o)\">", ToStr(Call(an_14, V.Undef, ((V)("opacity")), ((V)("0.95;0.55;0.95")), GetIdx(GetK(PH2_7206, i_7240), 1D), ((V)((-ToNum(GetIdx(GetK(PH2_7206, i_7240), 0D))))), Call(SPL_15, V.Undef, ((V)(2D))))), "</ellipse>")).Str));
}, 2, "", true));
s_7022 = Add(s_7022, Add(Call(shW_6131, V.Undef, C_7015, ((V)(12D)), Add(SY_7202, ((V)(1.8))), ((V)(44D)), ((V)(2.6)), ((V)(0.6)), ((V)(0.3))), Call(box3_4188, V.Undef, C_7015, NewObj(7).Put("c", Arr(((V)(34D)), SY_7202, ((V)(4.5)))).Put("w", ((V)(44D))).Put("h", ((V)(1.8))).Put("d", ((V)(9D))).Put("col", ((V)("#4a2c1a"))).Put("r", ((V)(0.3))).Put("dec", NewObj(2).Put("f", ((V)(string.Concat("<rect width=\"44\" height=\"1.8\" fill=\"url(#k84w)\"/><rect width=\"44\" height=\"0.4\" fill=\"", ToStr(CH_7021), "\"/><rect y=\"1.5\" width=\"44\" height=\"0.3\" fill=\"#2a160c\" opacity=\"0.6\"/>")))).Put("t", ((V)(top_7207.Str))).V).V)));
InvokeC(XS_7205, "forEach", ref _ic[1005], Fn((V _arrowThis7250, int _argc7242, V x_7248, V i_7249, V _a7246, V _a7247, V[] _rest7243) => {
return (s_7022 = Add(s_7022, Call(orb_7027, V.Undef, Arr(x_7248, Add(SY_7202, ((V)(7.9))), ((V)(4.5))), ((V)(3.6)), GetK(SP_7028, Add(((V)((ToNum(row_7203) * 4D))), i_7249)), GetIdx(GetK(PH2_7206, i_7249), 0D), GetIdx(GetK(PH2_7206, i_7249), 1D))));
}, 2, "", true));
return default;
}, 2, "", true));
return NewObj(3).Put("defs", ((V)(JsStrBuf.Begin().V(DEF19_4192).S(string.Concat("<defs><linearGradient id=\"k84g\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2e251b\"/><stop offset=\"1\" stop-color=\"#120e0a\"/></linearGradient><linearGradient id=\"k84b\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#fff0c8\"/><stop offset=\"0.5\" stop-color=\"#d8b878\"/><stop offset=\"1\" stop-color=\"#9a7a40\"/></linearGradient><linearGradient id=\"k84w\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#5a3420\"/><stop offset=\"1\" stop-color=\"#3e2214\"/></linearGradient><radialGradient id=\"k84o\"><stop offset=\"0\" stop-color=\"#ffd88a\" stop-opacity=\"0.85\"/><stop offset=\"1\" stop-color=\"#ffd88a\" stop-opacity=\"0\"/></radialGradient><radialGradient id=\"k84s\" cx=\"40%\" cy=\"35%\" r=\"70%\"><stop offset=\"0.3\" stop-color=\"#000000\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#2a1a0a\" stop-opacity=\"0.5\"/></radialGradient></defs>", "")).End()))).Put("front", s_7022).Put("bb", InvokeC(C_7015, "bb", ref _ic[1007], ((V)(3D)))).V;
return default;
}, 1, "", true));
return D_6999;
return default;
}, 1, "", true));
Set(N_70, "ksign27", Fn((V _arrowThis7258, int _argc7251, V S_7257, V _a7254, V _a7255, V _a7256, V[] _rest7252) => {
V t_7259 = default;
double W_7260 = 0;
double Hh_7261 = 0;
double Y0_7262 = 0;
double YT_7263 = 0;
double NY_7264 = 0;
double DP_7265 = 0;
double ex_7266 = 0;
V D_7267 = default;
t_7259 = InvokeC(((GetC(S_7257, "txt", ref _ic[1008]) is var _t7269 && Truthy(_t7269) ? _t7269 : (GetC(S_7257, "row", ref _ic[1009]) is var _t7268 && !Truthy(_t7268) ? _t7268 : GetC(GetC(S_7257, "row", ref _ic[1010]), "txt0", ref _ic[1011]))) is var _t7270 && Truthy(_t7270) ? _t7270 : ((V)("Kitchen"))), "slice", ref _ic[1012], ((V)(0D)), ((V)(26D)));
W_7260 = Max(54D, Min(150D, (30D + (ToNum(GetC(t_7259, "length", ref _ic[1013])) * 6.2))));
Hh_7261 = 18D;
Y0_7262 = 20D;
YT_7263 = (Y0_7262 + Hh_7261);
NY_7264 = (YT_7263 + 10D);
DP_7265 = 3D;
ex_7266 = ((W_7260 / 2D) - 7D);
D_7267 = NewObj(5).Put("w", ((V)((W_7260 + 10D)))).Put("d", ((V)(6D))).Put("mount", ((V)("wall"))).Put("elev", ((V)(48D))).Put("build", Fn((V _arrowThis7277, int _argc7271, V _a7273, V _a7274, V _a7275, V _a7276, V[] _rest7272) => {
return Arr();
}, 0, "build", true)).V;
Set(D_7267, "fx", Fn((V _arrowThis7285, int _argc7278, V ctx_7284, V _a7281, V _a7282, V _a7283, V[] _rest7279) => {
V C_7286 = default;
V R_7287 = default;
V id_7288 = default;
V k_7289 = default;
JsStrBuf f_7290 = null;
V g_7291 = default;
V rb_7292 = default;
V s_7293 = default;
C_7286 = Call(camW_4185, V.Undef, ctx_7284);
R_7287 = Call(rng_13, V.Undef, ((V)(JsStrBuf.Begin().S("ks").V(t_7259).End())));
id_7288 = InvokeC(C_7286, "u", ref _ic[1014], ((V)("ks")));
k_7289 = GetC(C_7286, "k", ref _ic[1015]);
Call(ext_4191, V.Undef, C_7286, Arr(Arr(((V)((((-W_7260) / 2D) - 2D))), ((V)((NY_7264 + 3D))), ((V)(0D))), Arr(((V)(((W_7260 / 2D) + 2D))), ((V)((Y0_7262 - 3D))), ((V)(0D))), Arr(((V)((W_7260 / 2D))), ((V)(Y0_7262)), ((V)(6D)))));
f_7290 = JsStrBuf.Local(JsStrBuf.Begin().S(string.Concat("<rect width=\"", ToStr(Call(f1_16, V.Undef, ((V)(W_7260)))), "\" height=\"", NumStr(Hh_7261), "\" fill=\"url(#k101p)\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(18D)), Fn((V _arrowThis7300, int _argc7294, V _a7296, V _a7297, V _a7298, V _a7299, V[] _rest7295) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_7287, V.Undef)) * (W_7260 - 16D)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.6 + (ToNum(Call(R_7287, V.Undef)) * (Hh_7261 - 1.2))))))), "h", ToStr(Call(f1_16, V.Undef, ((V)((4D + (ToNum(Call(R_7287, V.Undef)) * 12D)))))), "\" stroke=\"", (LtN(Call(R_7287, V.Undef), 0.5) ? "#ffffff" : "#d4c8aa"), "\" stroke-width=\"0.3\" opacity=\"0.35\"/>")));
}, 0, "", true)), "join", ref _ic[1016], ((V)("")))).End());
f_7290.V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis7307, int _argc7301, V _a7303, V _a7304, V _a7305, V _a7306, V[] _rest7302) => {
V e_7308 = default;
double x_7309 = 0;
double y_7310 = 0;
double rr_7311 = 0;
V P_7312 = default;
e_7308 = Call(R_7287, V.Undef);
x_7309 = (LtN(e_7308, 0.5) ? (1D + (ToNum(Call(R_7287, V.Undef)) * (W_7260 - 2D))) : (LtN(e_7308, 0.75) ? 0.8 : (W_7260 - 0.8)));
y_7310 = (LtN(e_7308, 0.25) ? 0.8 : (LtN(e_7308, 0.5) ? (Hh_7261 - 0.8) : (2D + (ToNum(Call(R_7287, V.Undef)) * (Hh_7261 - 4D)))));
rr_7311 = (0.6 + (ToNum(Call(R_7287, V.Undef)) * 1.1));
P_7312 = Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis7320, int _argc7313, V j_7319, V _a7316, V _a7317, V _a7318, V[] _rest7314) => {
double a_7321 = 0;
double q_7322 = 0;
a_7321 = (((ToNum(j_7319) / 6D) * 2D) * PI_11);
q_7322 = (rr_7311 * (0.6 + (ToNum(Call(R_7287, V.Undef)) * 0.6)));
return ((V)(JsStrBuf.Begin().V(Call(f1_16, V.Undef, ((V)((x_7309 + ((FdLibm.Cos(a_7321) * q_7322) * 1.4)))))).S(" ").V(Call(f1_16, V.Undef, ((V)((y_7310 + (FdLibm.Sin(a_7321) * q_7322)))))).End()));
return default;
}, 1, "", true));
return ((V)(string.Concat("<path d=\"M", ToStr(InvokeC(P_7312, "join", ref _ic[1017], ((V)("L")))), "Z\" fill=\"#c8965a\" stroke=\"#9a6a3a\" stroke-width=\"0.15\"/>")));
return default;
}, 0, "", true)), "join", ref _ic[1018], ((V)(""))));
f_7290.S(string.Concat("<rect x=\"1.8\" y=\"1.8\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((W_7260 - 3.6))))), "\" height=\"", NumStr((Hh_7261 - 3.6)), "\" rx=\"1\" fill=\"none\" stroke=\"#8aa08a\" stroke-width=\"0.55\"/>"));
f_7290.S(string.Concat("<defs><mask id=\"", ToStr(id_7288), "m\"><rect width=\"", ToStr(Call(f1_16, V.Undef, ((V)(W_7260)))), "\" height=\"", NumStr(Hh_7261), "\" fill=\"#ffffff\"/>", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(70D)), Fn((V _arrowThis7329, int _argc7323, V _a7325, V _a7326, V _a7327, V _a7328, V[] _rest7324) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_7287, V.Undef)) * W_7260))))), "\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_7287, V.Undef)) * Hh_7261))))), "\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.6 + (ToNum(Call(R_7287, V.Undef)) * 1.4)))))), "\" height=\"0.22\" fill=\"#000000\" opacity=\"0.8\"/>")));
}, 0, "", true)), "join", ref _ic[1019], ((V)("")))), "</mask></defs>")).S(string.Concat("<g mask=\"url(#", ToStr(id_7288), "m)\"><text x=\"", ToStr(Call(f1_16, V.Undef, ((V)((W_7260 / 2D))))), "\" y=\"", ToStr(Call(f1_16, V.Undef, ((V)(((Hh_7261 / 2D) + 3.2))))), "\" text-anchor=\"middle\" font-family=\"", ToStr(SERIF_6128), "\" font-weight=\"700\" font-size=\"9\" letter-spacing=\"0.4\" textLength=\"", ToStr(Call(f1_16, V.Undef, ((V)((W_7260 - 26D))))), "\" lengthAdjust=\"spacingAndGlyphs\" fill=\"#9a3324\">", ToStr(Call(xe_6127, V.Undef, t_7259)), "</text></g>"));
f_7290.S(string.Concat("<g transform=\"translate(6.6 ", NumStr((Hh_7261 / 2D)), ")\" fill=\"#7a5a3a\"><g transform=\"rotate(30)\"><ellipse cy=\"-3.6\" rx=\"1.2\" ry=\"1.8\"/><rect x=\"-0.3\" y=\"-2\" width=\"0.6\" height=\"6\" rx=\"0.3\"/></g><g transform=\"rotate(-30)\"><path d=\"M-1.1 -5.4V-3.4Q-1.1 -2.4 -0.3 -2.2V3.8H0.3V-2.2Q1.1 -2.4 1.1 -3.4V-5.4H0.7V-3.6H0.2V-5.4H-0.2V-3.6H-0.7V-5.4Z\"/></g></g>")).S(string.Concat("<path d=\"M0 1C-1.6 -0.4 -1 -1.8 0 -1C1 -1.8 1.6 -0.4 0 1Z\" transform=\"translate(", ToStr(Call(f1_16, V.Undef, ((V)((W_7260 - 6.6))))), " ", NumStr((Hh_7261 / 2D)), ") scale(1.4)\" fill=\"#b84a3a\"/>"));
g_7291 = Call(shW_6131, V.Undef, C_7286, ((V)(((-W_7260) / 2D))), ((V)(YT_7263)), ((V)(W_7260)), ((V)(Hh_7261)), ((V)(2D)), ((V)(0.36)));
g_7291 = Add(g_7291, Call(box3_4188, V.Undef, C_7286, NewObj(7).Put("c", Arr(((V)(0D)), ((V)(Y0_7262)), ((V)((DP_7265 / 2D))))).Put("w", ((V)(W_7260))).Put("h", ((V)(Hh_7261))).Put("d", ((V)(DP_7265))).Put("col", ((V)("#efe5cc"))).Put("r", ((V)(1D))).Put("dec", NewObj(2).Put("f", ((V)(f_7290.Str))).Put("t", InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis7336, int _argc7330, V _a7332, V _a7333, V _a7334, V _a7335, V[] _rest7331) => {
return ((V)(string.Concat("<rect x=\"", ToStr(Call(f1_16, V.Undef, ((V)((ToNum(Call(R_7287, V.Undef)) * (W_7260 - 6D)))))), "\" y=\"0.4\" width=\"", ToStr(Call(f1_16, V.Undef, ((V)((1.5 + (ToNum(Call(R_7287, V.Undef)) * 4D)))))), "\" height=\"", ToStr(Call(f1_16, V.Undef, ((V)((DP_7265 - 0.8))))), "\" rx=\"0.4\" fill=\"#c8965a\"/>")));
}, 0, "", true)), "join", ref _ic[1020], ((V)("")))).V).V));
InvokeC(Arr(((V)((-ex_7266))), ((V)(ex_7266))), "forEach", ref _ic[1021], Fn((V _arrowThis7344, int _argc7337, V x_7343, V _a7340, V _a7341, V _a7342, V[] _rest7338) => {
return (g_7291 = Add(g_7291, Call(WD_4190, V.Undef, C_7286, x_7343, ((V)((YT_7263 + 0.9))), ((V)(1.5)), ((V)("<circle r=\"0.7\" fill=\"none\" stroke=\"#c99a3e\" stroke-width=\"0.32\"/>")))));
}, 1, "", true));
rb_7292 = Arr(Arr(((V)((-ex_7266))), ((V)((YT_7263 + 0.9))), ((V)(2.2))), Arr(((V)(0D)), ((V)((NY_7264 - 0.6))), ((V)(2.2))), Arr(((V)(ex_7266)), ((V)((YT_7263 + 0.9))), ((V)(2.2))));
g_7291 = Add(g_7291, Add(Call(line3_4195, V.Undef, C_7286, rb_7292, ((V)(1.3)), ((V)("#c8302a"))), Call(line3_4195, V.Undef, C_7286, rb_7292, ((V)(0.55)), ((V)("#ffffff")), ((V)(string.Concat("stroke-dasharray=\"", ToStr(Call(f1_16, V.Undef, ((V)((0.7 * ToNum(k_7289)))))), " ", ToStr(Call(f1_16, V.Undef, ((V)((0.7 * ToNum(k_7289)))))), "\" opacity=\"0.85\""))))));
g_7291 = Add(g_7291, Call(WD_4190, V.Undef, C_7286, ((V)(0D)), ((V)((NY_7264 + 0.6))), ((V)(2.6)), ((V)("<path d=\"M0 1.6C-3 -0.6 -4.4 2.4 -3.6 3.4C-2.6 4.4 -1 3 0 1.8ZM0 1.6C3 -0.6 4.4 2.4 3.6 3.4C2.6 4.4 1 3 0 1.8Z\" fill=\"#c8302a\" stroke=\"#8a1e1a\" stroke-width=\"0.15\"/><path d=\"M-2.4 1.6L-2 3.2M-1.2 1.2L-1 2.8M2.4 1.6L2 3.2M1.2 1.2L1 2.8\" stroke=\"#ffffff\" stroke-width=\"0.35\" opacity=\"0.8\"/><path d=\"M-0.4 2.2L-2.2 6.4L-1.2 6M0.4 2.2L1.8 6.6L2.6 5.8\" stroke=\"#c8302a\" stroke-width=\"1\" fill=\"none\" stroke-linejoin=\"round\"/><circle cy=\"1.8\" r=\"0.9\" fill=\"#a8241e\"/>"))));
s_7293 = Add(Add(Call(swayAt_4196, V.Undef, C_7286, Arr(((V)(0D)), ((V)(NY_7264)), ((V)(1.6))), ((V)(0.9)), ((V)(5.6)), ((V)(0D)), g_7291), Call(cyl3_4189, V.Undef, C_7286, Arr(((V)(0D)), ((V)(NY_7264)), ((V)(0D))), Arr(((V)(0D)), ((V)(NY_7264)), ((V)(3D))), ((V)(0.4)), ((V)("#7d838b")), NewObj(1).Put("n", ((V)(8D))).V)), Call(sp3_6126, V.Undef, C_7286, Arr(((V)(0D)), ((V)(NY_7264)), ((V)(3.1))), ((V)(0.9)), ((V)("#8a8f96"))));
return NewObj(3).Put("defs", ((V)(JsStrBuf.Begin().V(DEF19_4192).S("<defs><linearGradient id=\"k101p\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f8f0da\"/><stop offset=\"1\" stop-color=\"#e4d8ba\"/></linearGradient></defs>").End()))).Put("front", s_7293).Put("bb", InvokeC(C_7286, "bb", ref _ic[1022], ((V)(4D)))).V;
return default;
}, 1, "", true));
return D_7267;
return default;
}, 1, "", true));
}
}
Set(RD_8, "SET27", NewObj(36).Put("KIT-004", NewObj(3).Put("spec", ((V)("menus27"))).Put("live", ((V)("Fluttering coupon"))).Put("note", ((V)("Takeout menus tacked straight onto the wall with plastic push pins: Tony's Pizza (with a grease spot), the Golden Wok, a taped-up Taco Loco flyer whose half-torn coupon flutters, a Burger Barn coupon and a \"pizza Fri!\" sticky note. Below, a cheap white plastic paper-towel holder, one arm cracked and patched with duct tape; the hanging sheet sways."))).V).Put("KIT-024", NewObj(3).Put("spec", ((V)("knife27"))).Put("live", ((V)("Swaying board"))).Put("note", ((V)("A pine-framed chalkboard hung on jute twine from a nail, swaying a little: \"Today's Menu\" in chalk with pastel hearts, a cupcake and a steaming mug, old eraser smudges, chalk and a felt eraser on its ledge. Beside it an acacia magnetic strip holds a chef's knife, bread knife, santoku, a red paring knife, kitchen shears and a honing steel."))).V).Put("KIT-044", NewObj(3).Put("spec", ((V)("copper27"))).Put("live", ((V)("Swaying pans"))).Put("note", ((V)("A black wrought-iron rail on scrolled brackets with polished brass finials. Hammered French copper hangs from S-hooks on long iron handles: a wide skillet, three graded saucepans and a little butter warmer, plus a copper ladle and a brass whisk. Each piece sways gently, its hammered bottom catching the light."))).V).Put("KIT-064", NewObj(3).Put("spec", ((V)("winemap27"))).Put("live", ((V)("Picture lights"))).Put("note", ((V)("Two antique wine maps of Bordeaux and Burgundy on aged parchment, in walnut frames with a gilt fillet and linen mats, each lit by a polished brass picture light whose warm glow softly breathes. Below, a brass gallery rail holds olive-wood and brass utensils: ladle, skimmer, slotted spoon, whisk, fish slice, carving fork and pastry brush."))).V).Put("KIT-084", NewObj(3).Put("spec", ((V)("smart27"))).Put("live", ((V)("Floating orbs"))).Put("note", ((V)("A frameless smoked-glass recipe wall in a champagne-brass bezel, glowing warm. It pages through Saffron Risotto, Lemon Meringue Tart and Coq au Vin with the current step lit, a timer ring and the ingredients. Beside it, two floating walnut shelves of glass spice orbs (saffron, paprika, turmeric, pink pepper, cardamom, black pepper, fleur de sel, sumac) bob over soft pools of light."))).V).Put("KIT-101", NewObj(3).Put("spec", ((V)("ksign27"))).Put("live", ((V)("Swaying sign"))).Put("note", ((V)("A hand-painted pine board in soft cream, chipped to bare wood at the edges, with your word painted in barn red inside a sage border, a crossed spoon and fork and a little heart. It hangs on a red gingham ribbon tied in a bow on a nail and sways a little. Tap to change the writing."))).V).Put("KIT-001", NewObj(3).Put("s12", ((V)("k01dry"))).Put("live", ((V)("Dripping grease"))).Put("note", ((V)("Builder-beige drywall behind the stove: taped and mudded joints, screw pops, an unpainted spackle patch, a yellow haze from years of frying and amber grease splatter with runs (one drip slowly forms and falls), a scorch mark and a greasy outlet. The vinyl base is peeling."))).V).Put("KIT-021", NewObj(3).Put("s12", ((V)("k21vin"))).Put("live", ((V)("Peeling corner"))).Put("note", ((V)("Peel-and-stick vinyl \"subway tile\" sheets over mint paint. The grout lines are printed flat and every tile has the same printed shine. The sheet seams do not quite line up, there are air bubbles, a rough cut round the outlet and one corner peeling off its sticky back. Cherry-red vinyl base."))).V).Put("KIT-041", NewObj(3).Put("s12", ((V)("k41herr"))).Put("live", ((V)("Glinting glaze"))).Put("note", ((V)("Glossy white subway tile laid in a true 45 degree herringbone, every tile a slightly different white with a glazed bevel, under eggshell sage walls, finished with a bullnose cap. A soft glint slides over the glaze."))).V).Put("KIT-061", NewObj(2).Put("s12", ((V)("k61cop"))).Put("note", ((V)("Hand-hammered copper sheets with hundreds of little dents catching the light in rose, gold and brown, joined by standing seams with domed copper rivets and a polished half-round cap, under soft troweled Venetian lime plaster."))).V).Put("KIT-081", NewObj(3).Put("s12", ((V)("k81qtz"))).Put("live", ((V)("Recipe display"))).Put("note", ((V)("Floor-to-ceiling book-matched Patagonia quartzite lit from behind: milky quartz with clusters of black, smoky and caramel crystals, mirrored at a brass seam. A frameless smoked-glass display set into the stone pages through recipes with a timer ring. Bronze plinth with a champagne light line."))).V).Put("KIT-012", NewObj(3).Put("w19", ((V)("khop"))).Put("live", ((V)("Passing pigeon"))).Put("note", ((V)("A tiny hopper window high up in a deep concrete well, the steel frame chipped and rusting down the wall. The sash tilts in on two arms, the insect screen is rusty and torn at a corner, and through the grimy glass you see the grass at ground level: a dandelion clock sways, a pigeon struts past, a snail creeps along."))).V).Put("KIT-032", NewObj(3).Put("w19", ((V)("kging"))).Put("live", ((V)("Swaying curtains"))).Put("note", ((V)("A white double-hung window with red gingham cafe curtains on a brass tension rod and a gathered valance. Outside, laundry sways on the line and a little bird visits the swinging feeder. A geranium sits on the sill and a glass suncatcher throws rainbow spots."))).V).Put("KIT-052", NewObj(3).Put("w19", ((V)("kgreen"))).Put("live", ((V)("Swaying herbs"))).Put("note", ((V)("A glass greenhouse box pushed out past the wall, with a glass shelf and a zinc pebble tray full of terracotta pots: basil, rosemary, chives, thyme, mint and parsley all swaying in the sun. Sunbeams fall through the panes, a butterfly flits in the garden and a brass watering can waits on the stone sill."))).V).Put("KIT-072", NewObj(3).Put("w19", ((V)("kaccord"))).Put("live", ((V)("Folding panels"))).Put("note", ((V)("Six thin black-steel glass panels that fold open like an accordion and close again, turning the window into a pass-through bar. The walnut bar top runs out onto the patio ledge, with cocktail coupes and a brass bowl of lemons; outside, string lights twinkle over a golden-hour terrace."))).V).Put("KIT-092", NewObj(3).Put("w19", ((V)("khydro"))).Put("live", ((V)("Living farm"))).Put("note", ((V)("Frameless floor-to-ceiling glass on a golden-hour valley, lined with polished brass gutters on fine hangers: butterhead lettuce, basil, kale, herbs and strawberries that slowly ripen. Warm grow-light bars glow down, water trickles gutter to gutter, mist puffs now and then, over a bronze planter base with a champagne light line."))).V).Put("KIT-014", NewObj(3).Put("spec", ((V)("pine27"))).Put("live", ((V)("Swaying towel"))).Put("note", ((V)("A knotty pine plank on bent, rusty iron brackets that have left drip stains on the wall. On it: a mason jar of wooden spoons, a chipped \"#1 COOK\" mug, a dented can of beans, a blue salt tub, Grandma's recipe book and a pothos trailing down. A plaid tea towel sways on a cup hook and a tiny spider bobs on its thread."))).V).Put("KIT-034", NewObj(3).Put("spec", ((V)("lam27"))).Put("live", ((V)("Swaying mugs"))).Put("note", ((V)("Cheap white laminate wall cabinets with yellowed edge banding (one strip peeling), chrome bar pulls and a left door that sags a little. The right door is left ajar on cans, peanut butter and cereal. A dusty basket and cookie tin sit on top, a strip light flickers underneath and three mugs sway on hooks."))).V).Put("KIT-054", NewObj(3).Put("spec", ((V)("china27"))).Put("live", ((V)("Glowing cabinet"))).Put("note", ((V)("A creamy painted shaker hutch with brass knobs and cup pulls under a honed marble counter with a lemon cake on a stand. Above, two glass doors with mullions show a warm-lit interior: blue-and-white plates on a brass plate rail, teacups on saucers, bowl stacks, a tureen and a pitcher."))).V).Put("KIT-074", NewObj(3).Put("spec", ((V)("butler27"))).Put("live", ((V)("Turning carousels"))).Put("note", ((V)("A butler's pantry in deep green lacquer with brass bin pulls and little labelled spice drawers under a Calacatta marble counter. Open walnut shelves lit by warm strips hold glass canisters, copper pots and cookbooks, copper ladles hang from a brass rail, and two brass spice carousels slowly turn on the counter."))).V).Put("KIT-094", NewObj(4).Put("name", ((V)("Patisserie Pantry"))).Put("spec", ((V)("patis27"))).Put("live", ((V)("Turning cake stand"))).Put("note", ((V)("A cream lacquer and polished brass patisserie cabinet on a bronze plinth with a champagne light line, under a blush-and-cream scalloped awning. In the middle an arched glass vitrine glows pink, and a three-tier brass cake stand slowly turns: cupcakes, macaron towers and little cakes, with a strawberry cake on top. On each side a glass candy cabinet of apothecary jars (gumballs, lollipops, jelly beans, peppermints, cookies, marshmallows) twinkles over labelled drawers."))).V).Put("KIT-005", NewObj(2).Put("f27", ((V)("ylino"))).Put("note", ((V)("Old mustard-yellow vinyl squares with a marbled swirl, laid quarter-turned. Grime in the seams, cracked tiles, four corners curling up off the black glue, one tile missing (combed tar and stuck bits), grease spots in front of the stove and a scorched pot ring."))).V).Put("KIT-025", NewObj(2).Put("f27", ((V)("diner"))).Put("note", ((V)("Glossy black and white vinyl checkerboard like a 50s diner, each tile flecked with little chips, framed by a cherry-red border and a polished chrome strip. Waxed to a shine, with a few heel scuffs."))).V).Put("KIT-045", NewObj(2).Put("f27", ((V)("quarry"))).Put("note", ((V)("Hand-made terracotta quarry tiles in fired orange to brick-brown, with wavy edges, darker kiln flashing, pits and chalky bloom, set in warm sandy grout. A cat walked over three of them before they were fired."))).V).Put("KIT-065", NewObj(2).Put("f27", ((V)("oak"))).Put("note", ((V)("Wide smoky French oak planks of random lengths: wire-brushed grain, cracked knots, hand-scraped ripples, old dents and wormholes, square oak pegs at the board ends and dark open joints, finished with a low oiled sheen."))).V).Put("KIT-085", NewObj(3).Put("f27", ((V)("cush"))).Put("live", ((V)("Self-sweeping"))).Put("note", ((V)("Large book-matched cream Calacatta slabs with soft pillowed edges that spring back underfoot, their grey and gold veins flowing from slab to slab. Polished brass seams glow warm from the heating, brass keystones glint at the corners, and gold dust drifts into a bronze-and-brass vacuum plinth under a champagne light."))).V).Put("KIT-009", NewObj(3).Put("c27", ((V)("acou"))).Put("live", ((V)("Rattling fan"))).Put("note", ((V)("An old drop ceiling of fissured acoustic tiles in a yellowed metal grid. Brown leak rings, one soggy tile sagging out of the grid, one tile missing with a wire loop hanging out, and over the stove a grease-caked exhaust fan that spins, rattles and drips."))).V).Put("KIT-029", NewObj(3).Put("c27", ((V)("bead"))).Put("live", ((V)("Steam curls"))).Put("note", ((V)("A cosy painted beadboard ceiling in soft buttercream: tongue-and-groove boards with rounded beads, nail heads and brush marks, a bundle of drying herbs on a brass hook, and steam from the under-cabinet hood curling along the boards."))).V).Put("KIT-049", NewObj(2).Put("c27", ((V)("pots"))).Put("note", ((V)("A smooth matte white ceiling with eight recessed pot lights glowing warm in their grooved trims, a flush speaker grille, a slim slot vent by the stainless chimney hood and a crisp shadow-gap edge."))).V).Put("KIT-069", NewObj(3).Put("c27", ((V)("tray"))).Put("live", ((V)("Glowing cove"))).Put("note", ((V)("Hand-troweled Venetian lime plaster with soft burnished sweeps. Above the island a recessed tray lined with hand-laid gold leaf glows from a hidden warm cove, edged in polished brass, under a deep plaster crown that goes with the brass canopy hood."))).V).Put("KIT-017", NewObj(4).Put("spec", ((V)("fluor27"))).Put("s3", V.Null).Put("live", ((V)("Flickering tube"))).Put("note", ((V)("A bare fluorescent strip hung on two chains: a grubby enamel channel with two tubes, one burnt black at the end with a couple of dead bugs inside. The old tube stutters now and then and the pull-chain sways."))).V).Put("KIT-037", NewObj(4).Put("spec", ((V)("barn27"))).Put("s3", V.Null).Put("live", ((V)("Swaying shade"))).Put("note", ((V)("A farmhouse barn pendant in glossy green porcelain enamel with a wide rolled white rim, chipped to black steel in a few spots, on a braided cloth cord. It sways gently with the bulb peeking under the rim."))).V).Put("KIT-057", NewObj(4).Put("spec", ((V)("globe27"))).Put("s3", V.Null).Put("live", ((V)("Glowing filaments"))).Put("note", ((V)("Three ribbed clear glass globes on a slim brass canopy bar. Through the fine ribs you see an amber Edison bulb in each, its looped filament glowing, and every globe sways on its own cord."))).V).Put("KIT-077", NewObj(4).Put("spec", ((V)("alab27"))).Put("s3", V.Null).Put("live", ((V)("Glowing alabaster"))).Put("note", ((V)("A long hand-forged brass bar with scrolled ends, hammer marks catching the light, holding five veined alabaster drums in brass cups. Each stone glows warm from inside and a glint slides along the brass."))).V).Put("KIT-097", NewObj(4).Put("spec", ((V)("herb27"))).Put("s3", V.Null).Put("live", ((V)("Living herbs"))).Put("note", ((V)("A polished brass halo on four fine cables, planted all round with living basil, purple basil, rosemary and thyme. Trailing thyme hangs over the edge, a warm grow-light glows under the ring and dew twinkles on the leaves."))).V).Put("KIT-089", NewObj(3).Put("c27", ((V)("onyx"))).Put("live", ((V)("Whisper vortex"))).Put("note", ((V)("Book-matched slabs of honey onyx lit from behind so the whole ceiling glows warm, joined by polished brass seams. In the middle a brass-rimmed vortex slowly turns its brass vanes, drawing in drifting gold motes without a sound."))).V).V);
edit26_89 = GetC(RD_8, "edit", ref _ic[1023]);
Set(RD_8, "edit", Fn((V _arrowThis7352, int _argc7345, V rows_7351, V _a7348, V _a7349, V _a7350, V[] _rest7346) => {
return InvokeC(Call(edit26_89, V.Undef, rows_7351), "map", ref _ic[1028], Fn((V _arrowThis7360, int _argc7353, V r_7359, V _a7356, V _a7357, V _a7358, V[] _rest7354) => {
return (Truthy(GetK(GetC(RD_8, "SET27", ref _ic[1026]), GetC(r_7359, "id", ref _ic[1027]))) ? Object_assign(NewObj(0).V, r_7359, GetK(GetC(RD_8, "SET27", ref _ic[1024]), GetC(r_7359, "id", ref _ic[1025]))) : r_7359);
}, 1, "", true));
}, 1, "", true));
Set(RD_8, "H27", NewObj(11).Put("FLOOR27", FLOOR27_85).Put("CEIL27", CEIL27_63).Put("rrW", rrW_34).Put("quadW", quadW_31).Put("dot", dot_32).Put("dotD", dotD_33).Put("walk", walk_36).Put("cE", cE_49).Put("cHi", cHi_50).Put("cDoc", cDoc_54).Put("cShade", cShade_53).V);
Set(RD_8, "PLUS27", ((V)(1D)));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
