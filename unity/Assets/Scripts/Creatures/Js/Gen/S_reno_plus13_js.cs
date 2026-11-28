// reno-plus13.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus13_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("#ffd34a", "");
        // wk (reno-plus13.js:15), called directly
        static double H83(double v_84) { return ((52D + (28D * v_84)) / 80D); }
        // gv (reno-plus13.js:16), called directly
        static double H109(double t_110) { return (t_110 * (0.7 + (0.3 * t_110))); }
        // ginv (reno-plus13.js:13), called directly
        static double H452(double v_441) { return (((-0.7) + System.Math.Sqrt((0.49 + (1.2 * Max(0D, v_441))))) / 0.6); }
        static readonly IC[] _ic = new IC[92];
        public static void Run()
        {
Call(Named(boot_420 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V shade_11 = default;
V N_12 = default;
double PI_13 = 0;
V H_14 = default;
V cam_15 = default;
V FR_16 = default;
V vis_17 = default;
V lit_18 = default;
V rng_19 = default;
V an_20 = default;
V at_21 = default;
V SPL_22 = default;
V f1_23 = default;
V n4_24 = default;
V rep_25 = default;
V pth_26 = default;
V FONT_27 = default;
V TR_28 = default;
V ginv_29 = default;
V px_30 = default;
V PP_31 = default;
V wk_32 = default;
V gv_33 = default;
V quad_34 = default;
V lineUV_35 = default;
V crv_36 = default;
V FDEF_37 = default;
V FL_38 = default;
V fblot_39 = default;
V fConc_40 = default;
V fTile_41 = default;
V fCrim_42 = default;
V fTeak_43 = default;
V fGlass_44 = default;
V FLOOR13_45 = default;
V draw12_46 = default;
V DEF13_47 = default;
V ellP_48 = default;
V rrP_49 = default;
V dP_50 = default;
V slab_51 = default;
V top_52 = default;
V face_53 = default;
V RUG_54 = default;
V edit12_55 = default;
if (_self1.IsNullish) _self1 = GlobalV;
fConc_40 = Fn((V _self56, int _argc57, V _a59, V _a60, V _a61, V _a62, V[] _rest58) => {
V R_63 = default;
JsStrBuf s_64 = null;
V J_65 = default;
V ck_66 = default;
V br_67 = default;
V br2_68 = default;
V cab_69 = default;
V A_70 = default;
V B_71 = default;
V tape_72 = default;
V mid_73 = default;
if (_self56.IsNullish) _self56 = GlobalV;
R_63 = Call(rng_19, V.Undef, ((V)("conc13")));
s_64 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#b3b1aa\"/>").V(Call(fblot_39, V.Undef, ((V)("conc")), ((V)(26D)), Arr(((V)("#c6c4bd")), ((V)("#9c9a93")), ((V)("#aba9a1"))), ((V)(0.55)), ((V)(8D)))).End());
s_64.V(InvokeC(Call(rep_25, V.Undef, ((V)(70D)), Fn((V _arrowThis80, int _argc74, V _a76, V _a77, V _a78, V _a79, V[] _rest75) => {
Tup p_81 = default;
p_81 = CallT(px_30, V.Undef, Call(R_63, V.Undef), Call(R_63, V.Undef));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_23, V.Undef, p_81.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_81.Get(1))), "\" r=\"", ToStr(Call(f1_23, V.Undef, ((V)((0.22 + (ToNum(Call(R_63, V.Undef)) * 0.3)))))), "\" fill=\"", (LtN(Call(R_63, V.Undef), 0.55) ? "#8d8b84" : "#d4d2cb"), "\" opacity=\"0.75\"/>")));
return default;
}, 0, "", true)), "join", ref _ic[0], ((V)(""))));
{
Tup p_82 = default;
p_82 = CallT(px_30, V.Undef, ((V)(0.72)), ((V)(0.3)));
s_64.S(string.Concat("<g filter=\"url(#fb1)\"><ellipse cx=\"", ToStr(Call(f1_23, V.Undef, p_82.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_82.Get(1))), "\" rx=\"", ToStr(Call(f1_23, V.Undef, ((V)((7.5 * H83(0.3)))))), "\" ry=\"2.8\" fill=\"#5c5950\" opacity=\"0.32\"/><ellipse cx=\"", ToStr(Call(f1_23, V.Undef, Add(p_82.Get(0), ((V)(2D))))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, Add(p_82.Get(1), ((V)(0.6))))), "\" rx=\"", ToStr(Call(f1_23, V.Undef, ((V)((3.6 * H83(0.3)))))), "\" ry=\"1.4\" fill=\"#4a473f\" opacity=\"0.3\"/></g>"));
}
J_65 = Fn((V _arrowThis92, int _argc85, V pts_91, V _a88, V _a89, V _a90, V[] _rest86) => {
return ((V)(string.Concat("<path d=\"", ToStr(Call(lineUV_35, V.Undef, pts_91)), "\" stroke=\"#d6d4cd\" stroke-width=\"0.3\" fill=\"none\" transform=\"translate(0.25 0.3)\"/><path d=\"", ToStr(Call(lineUV_35, V.Undef, pts_91)), "\" stroke=\"#7a7871\" stroke-width=\"0.4\" fill=\"none\"/>")));
}, 1, "", true);
Call(rep_25, V.Undef, ((V)(4D)), Fn((V _arrowThis100, int _argc93, V k_99, V _a96, V _a97, V _a98, V[] _rest94) => {
return ((V)(s_64.V(Call(J_65, V.Undef, Arr(Arr(((V)((ToNum(Add(k_99, ((V)(1D)))) / 5D))), ((V)(0D))), Arr(((V)((ToNum(Add(k_99, ((V)(1D)))) / 5D))), ((V)(1D)))))).Str));
}, 1, "", true));
InvokeC(Arr(((V)(1D)), ((V)(2D)), ((V)(3D))), "forEach", ref _ic[1], Fn((V _arrowThis108, int _argc101, V k_107, V _a104, V _a105, V _a106, V[] _rest102) => {
return ((V)(s_64.V(Call(J_65, V.Undef, Arr(Arr(((V)(0D)), ((V)(H109((ToNum(k_107) / 4D))))), Arr(((V)(1D)), ((V)(H109((ToNum(k_107) / 4D)))))))).Str));
}, 1, "", true));
ck_66 = Arr(Arr(((V)(0.1)), ((V)(0.58))), Arr(((V)(0.16)), ((V)(0.63))), Arr(((V)(0.21)), ((V)(0.61))), Arr(((V)(0.26)), ((V)(0.7))), Arr(((V)(0.31)), ((V)(0.72))), Arr(((V)(0.33)), ((V)(0.82))), Arr(((V)(0.4)), ((V)(0.87))), Arr(((V)(0.45)), ((V)(1.02))));
br_67 = Arr(Arr(((V)(0.26)), ((V)(0.7))), Arr(((V)(0.21)), ((V)(0.79))), Arr(((V)(0.23)), ((V)(0.87))));
br2_68 = Arr(Arr(((V)(0.16)), ((V)(0.63))), Arr(((V)(0.14)), ((V)(0.7))));
s_64.S(string.Concat("<g fill=\"none\" stroke-linejoin=\"round\" stroke-linecap=\"round\"><path d=\"", ToStr(Call(lineUV_35, V.Undef, ck_66)), "\" stroke=\"#e2e0d9\" stroke-width=\"1\" transform=\"translate(0.35 0.4)\" opacity=\"0.8\"/><path d=\"", ToStr(Call(lineUV_35, V.Undef, ck_66)), "\" stroke=\"#54524c\" stroke-width=\"0.75\"/><path d=\"", ToStr(Call(lineUV_35, V.Undef, br_67)), "\" stroke=\"#54524c\" stroke-width=\"0.45\"/><path d=\"", ToStr(Call(lineUV_35, V.Undef, br2_68)), "\" stroke=\"#54524c\" stroke-width=\"0.35\"/></g>"));
s_64.S(string.Concat("<path d=\"", ToStr(Call(lineUV_35, V.Undef, Arr(Arr(((V)(0.3)), ((V)(0.73))), Arr(((V)(0.36)), ((V)(0.71))), Arr(((V)(0.375)), ((V)(0.77))), Arr(((V)(0.33)), ((V)(0.795)))))), "Z\" fill=\"#9a978e\" stroke=\"#6e6b64\" stroke-width=\"0.35\" stroke-linejoin=\"round\"/><path d=\"", ToStr(Call(lineUV_35, V.Undef, Arr(Arr(((V)(0.31)), ((V)(0.735))), Arr(((V)(0.355)), ((V)(0.72)))))), "\" stroke=\"#c9c7c0\" stroke-width=\"0.35\"/>"));
cab_69 = Fn((V _arrowThis120, int _argc111, V pts_117, V col_118, V w_119, V _a116, V[] _rest112) => {
V d_121 = default;
d_121 = Call(crv_36, V.Undef, pts_117);
return ((V)(string.Concat("<path d=\"", ToStr(d_121), "\" stroke=\"#000000\" stroke-opacity=\"0.28\" stroke-width=\"", ToStr(Add(w_119, ((V)(0.8)))), "\" fill=\"none\" stroke-linecap=\"round\" transform=\"translate(0.5 1)\" filter=\"url(#fb1)\"/><path d=\"", ToStr(d_121), "\" stroke=\"", ToStr(Call(shade_11, V.Undef, col_118, ((V)(0.6)))), "\" stroke-width=\"", ToStr(Add(w_119, ((V)(0.4)))), "\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"", ToStr(d_121), "\" stroke=\"", ToStr(col_118), "\" stroke-width=\"", ToStr(w_119), "\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"", ToStr(d_121), "\" stroke=\"#ffffff\" stroke-opacity=\"0.35\" stroke-width=\"", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(w_119) * 0.28))))), "\" fill=\"none\" transform=\"translate(-0.15 -0.35)\"/>")));
return default;
}, 3, "", true);
A_70 = Arr(Arr(((V)((-0.05))), ((V)(0.52))), Arr(((V)(0.15)), ((V)(0.48))), Arr(((V)(0.35)), ((V)(0.56))), Arr(((V)(0.55)), ((V)(0.5))), Arr(((V)(0.75)), ((V)(0.6))), Arr(((V)(1.05)), ((V)(0.55))));
B_71 = Arr(Arr(((V)((-0.05))), ((V)(0.7))), Arr(((V)(0.2)), ((V)(0.77))), Arr(((V)(0.45)), ((V)(0.7))), Arr(((V)(0.62)), ((V)(0.81))), Arr(((V)(0.85)), ((V)(0.74))), Arr(((V)(1.05)), ((V)(0.83))));
s_64.V(Add(Call(cab_69, V.Undef, A_70, ((V)("#2b2c31")), ((V)(0.8))), Call(cab_69, V.Undef, B_71, ((V)("#e2783a")), ((V)(0.95)))));
tape_72 = Fn((V _arrowThis131, int _argc122, V u_128, V v_129, V sk_130, V _a127, V[] _rest123) => {
V Q_132 = default;
V d_133 = default;
Q_132 = Arr(Arr(((V)((ToNum(u_128) - 0.018))), ((V)((ToNum(v_129) - 0.042)))), Arr(Add(Add(u_128, ((V)(0.017))), sk_130), ((V)((ToNum(v_129) - 0.04)))), Arr(Add(Add(u_128, ((V)(0.02))), sk_130), Add(v_129, ((V)(0.042)))), Arr(((V)((ToNum(u_128) - 0.016))), Add(v_129, ((V)(0.045)))));
d_133 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Q_132, "map", ref _ic[2], Fn((V _arrowThis145, int _argc134, V _a136, V _a137, V _a138, V _a139, V[] _rest135) => {
V a_142 = default;
V b_144 = default;
{ V _t140 = ListOf(_a136);
{ V _t141 = GetIdx(_t140, 0D);
a_142 = _t141; }
{ V _t143 = GetIdx(_t140, 1D);
b_144 = _t143; }
}
return Call(PP_31, V.Undef, a_142, b_144);
}, 1, "", true)), "join", ref _ic[3], ((V)("L")))).S("Z").End()));
return ((V)(string.Concat("<path d=\"", ToStr(d_133), "\" fill=\"#000000\" opacity=\"0.25\" transform=\"translate(0.4 0.8)\" filter=\"url(#fb1)\"/><path d=\"", ToStr(d_133), "\" fill=\"#c2c6cb\" stroke=\"#868b92\" stroke-width=\"0.3\" stroke-linejoin=\"round\"/><path d=\"", ToStr(Call(lineUV_35, V.Undef, Arr(Arr(((V)((ToNum(u_128) - 0.012))), ((V)((ToNum(v_129) - 0.034)))), Arr(Add(Add(u_128, ((V)(0.012))), sk_130), ((V)((ToNum(v_129) - 0.032))))))), "\" stroke=\"#f1f3f5\" stroke-width=\"0.3\"/><path d=\"", ToStr(Call(lineUV_35, V.Undef, Arr(Arr(((V)((ToNum(u_128) - 0.006))), ((V)((ToNum(v_129) - 0.018)))), Arr(Add(u_128, ((V)(0.006))), Add(v_129, ((V)(0.02))))))), "\" stroke=\"#9a9fa6\" stroke-width=\"0.2\"/>")));
return default;
}, 3, "", true);
mid_73 = FnTup((V _arrowThis154, int _argc146, V P_152, V i_153, V _a150, V _a151, V[] _rest147) => {
return new Tup(((V)((ToNum(Add(GetIdx(GetK(P_152, i_153), 0D), GetIdx(GetK(P_152, Add(i_153, ((V)(1D)))), 0D))) / 2D))), ((V)((ToNum(Add(GetIdx(GetK(P_152, i_153), 1D), GetIdx(GetK(P_152, Add(i_153, ((V)(1D)))), 1D))) / 2D))));
}, 2, "", true);
InvokeC(Arr(Arr(A_70, ((V)(1D)), ((V)(0.006))), Arr(A_70, ((V)(3D)), ((V)((-0.004)))), Arr(B_71, ((V)(1D)), ((V)(0.004))), Arr(B_71, ((V)(3D)), ((V)((-0.006)))), Arr(B_71, ((V)(4D)), ((V)(0.005)))), "forEach", ref _ic[4], Fn((V _arrowThis168, int _argc155, V _a157, V _a158, V _a159, V _a160, V[] _rest156) => {
Tup m_169 = default;
V P_163 = default;
V i_165 = default;
V sk_167 = default;
{ V _t161 = ListOf(_a157);
{ V _t162 = GetIdx(_t161, 0D);
P_163 = _t162; }
{ V _t164 = GetIdx(_t161, 1D);
i_165 = _t164; }
{ V _t166 = GetIdx(_t161, 2D);
sk_167 = _t166; }
}
m_169 = CallT(mid_73, V.Undef, P_163, i_165);
s_64.V(Call(tape_72, V.Undef, m_169.Get(0), m_169.Get(1), sk_167));
return default;
}, 1, "", true));
return Call(FL_38, V.Undef, ((V)(s_64.Str)));
return default;
}, 0, "fConc", false);
fTile_41 = Fn((V _self170, int _argc171, V _a173, V _a174, V _a175, V _a176, V[] _rest172) => {
double NU_177 = 0;
double NV_178 = 0;
V V_179 = default;
JsStrBuf s_180 = null;
JsStrBuf pile_181 = null;
JsStrBuf seam_182 = null;
double cu_183 = 0;
V cv_184 = default;
V a_185 = default;
V b_186 = default;
V c_187 = default;
V tp_188 = default;
V P_189 = default;
if (_self170.IsNullish) _self170 = GlobalV;
NU_177 = 14D;
NV_178 = 8D;
V_179 = Call(rep_25, V.Undef, ((V)((NV_178 + 1D))), Fn((V _arrowThis197, int _argc190, V k_196, V _a193, V _a194, V _a195, V[] _rest191) => {
return ((V)(H109((ToNum(k_196) / NV_178))));
}, 1, "", true));
s_180 = JsStrBuf.Local("<rect width=\"80\" height=\"56\" fill=\"#8a8f96\"/>");
pile_181 = new JsStrBuf("");
seam_182 = JsStrBuf.Local("");
{
double v_198 = 0;
v_198 = 0D;
while (true) {
if (!((v_198 < NV_178))) break;
{
V u_200 = default;
u_200 = ((V)(0D));
while (true) {
V u_200_it = u_200;
if (!(LtN(u_200_it, NU_177))) break;
double odd_202 = 0;
V col_203 = default;
V v0_204 = default;
V v1_205 = default;
odd_202 = (ToNum(Add(u_200_it, ((V)(v_198)))) % 2D);
col_203 = ((V)((((SEqN(u_200_it, 9D) && (v_198 == 2D)) || (SEqN(u_200_it, 3D) && (v_198 == 6D))) ? "#7d8997" : (NumTruthy(odd_202) ? "#83888f" : "#8f949b"))));
v0_204 = GetIdx(V_179, v_198);
v1_205 = GetIdx(V_179, (v_198 + 1D));
s_180.S(string.Concat("<path d=\"", ToStr(Call(quad_34, V.Undef, ((V)((ToNum(u_200_it) / NU_177))), v0_204, ((V)((ToNum(Add(u_200_it, ((V)(1D)))) / NU_177))), v1_205)), "\" fill=\"", ToStr(col_203), "\"/>"));
Call(rep_25, V.Undef, ((V)(3D)), Fn((V _arrowThis213, int _argc206, V k_212, V _a209, V _a210, V _a211, V[] _rest207) => {
pile_181.V((NumTruthy(odd_202) ? Call(lineUV_35, V.Undef, Arr(Arr(((V)((ToNum(u_200_it) / NU_177))), Add(v0_204, ((V)((((ToNum(v1_205) - ToNum(v0_204)) * ToNum(Add(k_212, ((V)(0.5))))) / 3D))))), Arr(((V)((ToNum(Add(u_200_it, ((V)(1D)))) / NU_177))), Add(v0_204, ((V)((((ToNum(v1_205) - ToNum(v0_204)) * ToNum(Add(k_212, ((V)(0.5))))) / 3D))))))) : Call(lineUV_35, V.Undef, Arr(Arr(((V)((ToNum(Add(u_200_it, ((V)((ToNum(Add(k_212, ((V)(0.5)))) / 3D))))) / NU_177))), v0_204), Arr(((V)((ToNum(Add(u_200_it, ((V)((ToNum(Add(k_212, ((V)(0.5)))) / 3D))))) / NU_177))), v1_205)))));
return default;
}, 1, "", true));
u_200 = u_200_it;
PostInc(ref u_200, 1D);
}
}
v_198++;
}
}
s_180.S(string.Concat("<path d=\"", pile_181.Str, "\" stroke=\"#000000\" stroke-opacity=\"0.07\" stroke-width=\"0.3\" fill=\"none\"/>")).V(Call(fblot_39, V.Undef, ((V)("ct")), ((V)(18D)), Arr(((V)("#9ca1a8")), ((V)("#777c83"))), ((V)(0.4)), ((V)(9D))));
s_180.S(string.Concat("<path d=\"", ToStr(Call(quad_34, V.Undef, ((V)(0.38)), ((V)(0D)), ((V)(0.62)), ((V)(1D)))), "\" fill=\"#a5aab0\" opacity=\"0.35\" filter=\"url(#fb3)\"/>"));
{
Tup p_214 = default;
p_214 = CallT(px_30, V.Undef, ((V)(0.78)), ((V)(0.66)));
s_180.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_23, V.Undef, p_214.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_214.Get(1))), "\" rx=\"", ToStr(Call(f1_23, V.Undef, ((V)((3D * H83(0.66)))))), "\" ry=\"1.6\" fill=\"#6a6258\" opacity=\"0.28\" filter=\"url(#fb1)\"/>"));
}
{
double u_215 = 0;
u_215 = 1D;
while (true) {
if (!((u_215 < NU_177))) break;
seam_182.V(Call(lineUV_35, V.Undef, Arr(Arr(((V)((u_215 / NU_177))), ((V)(0D))), Arr(((V)((u_215 / NU_177))), ((V)(1D))))));
u_215++;
}
}
{
double v_217 = 0;
v_217 = 1D;
while (true) {
if (!((v_217 < NV_178))) break;
seam_182.V(Call(lineUV_35, V.Undef, Arr(Arr(((V)(0D)), GetIdx(V_179, v_217)), Arr(((V)(1D)), GetIdx(V_179, v_217)))));
v_217++;
}
}
s_180.S(string.Concat("<path d=\"", seam_182.Str, "\" stroke=\"#a9aeb4\" stroke-width=\"0.25\" fill=\"none\" transform=\"translate(0.2 0.25)\"/><path d=\"", seam_182.Str, "\" stroke=\"#5c6168\" stroke-width=\"0.32\" fill=\"none\"/>"));
cu_183 = (5D / 14D);
cv_184 = GetIdx(V_179, 6D);
a_185 = Call(px_30, V.Undef, ((V)(cu_183)), ((V)((ToNum(cv_184) - 0.04))));
b_186 = Call(px_30, V.Undef, ((V)((cu_183 - 0.024))), cv_184);
c_187 = Call(px_30, V.Undef, ((V)(cu_183)), cv_184);
tp_188 = Arr(((V)(((ToNum(Add(GetIdx(a_185, 0D), GetIdx(b_186, 0D))) / 2D) - 0.6))), ((V)(((ToNum(Add(GetIdx(a_185, 1D), GetIdx(b_186, 1D))) / 2D) - 0.9))));
P_189 = Fn((V _arrowThis226, int _argc219, V q_225, V _a222, V _a223, V _a224, V[] _rest220) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(q_225, 0D))).S(" ").V(Call(f1_23, V.Undef, GetIdx(q_225, 1D))).End()));
}, 1, "", true);
s_180.S(string.Concat("<path d=\"M", ToStr(Call(P_189, V.Undef, a_185)), "L", ToStr(Call(P_189, V.Undef, c_187)), "L", ToStr(Call(P_189, V.Undef, b_186)), "Z\" fill=\"#3e4146\"/><path d=\"M", ToStr(Call(P_189, V.Undef, a_185)), "L", ToStr(Call(P_189, V.Undef, tp_188)), "L", ToStr(Call(P_189, V.Undef, b_186)), "Z\" fill=\"#000000\" opacity=\"0.3\" transform=\"translate(0.5 1)\" filter=\"url(#fb1)\"/><path d=\"M", ToStr(Call(P_189, V.Undef, a_185)), "Q", ToStr(Call(f1_23, V.Undef, Add(GetIdx(tp_188, 0D), ((V)(1.4))))), " ", ToStr(Call(f1_23, V.Undef, Add(GetIdx(tp_188, 1D), ((V)(0.4))))), " ", ToStr(Call(P_189, V.Undef, tp_188)), "Q", ToStr(Call(f1_23, V.Undef, Add(GetIdx(tp_188, 0D), ((V)(0.4))))), " ", ToStr(Call(f1_23, V.Undef, Add(GetIdx(tp_188, 1D), ((V)(1.6))))), " ", ToStr(Call(P_189, V.Undef, b_186)), "Z\" fill=\"#a4a9af\" stroke=\"#5c6168\" stroke-width=\"0.3\" stroke-linejoin=\"round\"/>"));
return Call(FL_38, V.Undef, ((V)(s_180.Str)));
return default;
}, 0, "fTile", false);
fCrim_42 = Fn((V _self227, int _argc228, V _a230, V _a231, V _a232, V _a233, V[] _rest229) => {
JsStrBuf s_234 = null;
JsStrBuf lat_235 = null;
JsStrBuf dots_236 = null;
double a_237 = 0;
V CS_238 = default;
if (_self227.IsNullish) _self227 = GlobalV;
s_234 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#9a1d2c\"/>").V(Call(fblot_39, V.Undef, ((V)("crim")), ((V)(24D)), Arr(((V)("#b02a3c")), ((V)("#7e1626"))), ((V)(0.5)), ((V)(8D)))).End());
lat_235 = new JsStrBuf("");
dots_236 = new JsStrBuf("");
a_237 = 0.5;
CS_238 = Arr();
{
double c_239 = 0;
c_239 = (-0.56);
while (true) {
if (!((c_239 <= 1.06))) break;
InvokeC(CS_238, "push", ref _ic[5], ((V)(c_239)));
c_239 = (c_239 + (1D / 16D));
}
}
InvokeC(CS_238, "forEach", ref _ic[6], Fn((V _arrowThis248, int _argc241, V c_247, V _a244, V _a245, V _a246, V[] _rest242) => {
lat_235.V(Add(Call(lineUV_35, V.Undef, Arr(Arr(c_247, ((V)(0D))), Arr(Add(c_247, ((V)(a_237))), ((V)(1D))))), Call(lineUV_35, V.Undef, Arr(Arr(Add(c_247, ((V)(a_237))), ((V)(0D))), Arr(c_247, ((V)(1D)))))));
return default;
}, 1, "", true));
InvokeC(CS_238, "forEach", ref _ic[8], Fn((V _arrowThis256, int _argc249, V c1_255, V _a252, V _a253, V _a254, V[] _rest250) => {
return InvokeC(CS_238, "forEach", ref _ic[7], Fn((V _arrowThis264, int _argc257, V c2_263, V _a260, V _a261, V _a262, V[] _rest258) => {
double v_265 = 0;
V u_266 = default;
Tup p_267 = default;
double z_268 = 0;
v_265 = ((ToNum(Add(c2_263, ((V)(a_237)))) - ToNum(c1_255)) / (2D * a_237));
u_266 = Add(c1_255, ((V)((a_237 * v_265))));
if (((((v_265 < 0D) || (v_265 > 1D)) || LtN(u_266, (-0.03))) || GtN(u_266, 1.03))) {
return default;
}
p_267 = CallT(px_30, V.Undef, u_266, ((V)(v_265)));
z_268 = (0.55 * H83(v_265));
dots_236.S(string.Concat("<path d=\"M", ToStr(Call(f1_23, V.Undef, p_267.Get(0))), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(p_267.Get(1)) - (z_268 * 0.62)))))), "L", ToStr(Call(f1_23, V.Undef, Add(p_267.Get(0), ((V)(z_268))))), " ", ToStr(Call(f1_23, V.Undef, p_267.Get(1))), "L", ToStr(Call(f1_23, V.Undef, p_267.Get(0))), " ", ToStr(Call(f1_23, V.Undef, Add(p_267.Get(1), ((V)((z_268 * 0.62)))))), "L", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(p_267.Get(0)) - z_268))))), " ", ToStr(Call(f1_23, V.Undef, p_267.Get(1))), "Z\"/>"));
return default;
}, 1, "", true));
}, 1, "", true));
s_234.S(string.Concat("<path d=\"", lat_235.Str, "\" stroke=\"#e8b850\" stroke-opacity=\"0.2\" stroke-width=\"0.25\" fill=\"none\"/><g fill=\"#efc25a\" opacity=\"0.6\">", dots_236.Str, "</g>"));
InvokeC(Arr(((V)(0.2)), ((V)(0.8))), "forEach", ref _ic[10], Fn((V _arrowThis276, int _argc269, V u_275, V _a272, V _a273, V _a274, V[] _rest270) => {
V ln_277 = default;
ln_277 = Call(lineUV_35, V.Undef, Arr(Arr(u_275, ((V)(1D))), Arr(u_275, ((V)(0D)))));
s_234.S(string.Concat("<path d=\"", ToStr(ln_277), "\" stroke=\"#ffb347\" stroke-width=\"3\" opacity=\"0.3\" filter=\"url(#fb2)\"/><path d=\"", ToStr(Call(quad_34, V.Undef, ((V)((ToNum(u_275) - 0.011))), ((V)(0D)), Add(u_275, ((V)(0.011))), ((V)(1D)))), "\" fill=\"#241a1e\" stroke=\"#c9a24a\" stroke-width=\"0.25\"/>"));
s_234.V(InvokeC(Call(rep_25, V.Undef, ((V)(26D)), Fn((V _arrowThis285, int _argc278, V i_284, V _a281, V _a282, V _a283, V[] _rest279) => {
double v_286 = 0;
Tup p_287 = default;
double r_288 = 0;
V b_289 = default;
v_286 = H109((ToNum(Add(i_284, ((V)(0.5)))) / 26D));
p_287 = CallT(px_30, V.Undef, u_275, ((V)(v_286)));
r_288 = ((0.3 * H83(v_286)) + 0.1);
b_289 = Call(n4_24, V.Undef, ((V)(((-(ToNum(i_284) / 26D)) * 1.8))));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_23, V.Undef, p_287.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_287.Get(1))), "\" r=\"", ToStr(Call(f1_23, V.Undef, ((V)((r_288 * 3.2))))), "\" fill=\"#ffb347\" opacity=\"0.05\" filter=\"url(#fb1)\">", ToStr(Call(an_20, V.Undef, ((V)("opacity")), ((V)("0.05;0.45;0.05")), ((V)(1.8)), b_289)), "</circle><circle cx=\"", ToStr(Call(f1_23, V.Undef, p_287.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_287.Get(1))), "\" r=\"", ToStr(Call(f1_23, V.Undef, ((V)(r_288)))), "\" fill=\"#ffe0a0\" opacity=\"0.35\">", ToStr(Call(an_20, V.Undef, ((V)("opacity")), ((V)("0.35;1;0.35")), ((V)(1.8)), b_289)), "</circle>")));
return default;
}, 1, "", true)), "join", ref _ic[9], ((V)(""))));
return default;
}, 1, "", true));
return Call(FL_38, V.Undef, ((V)(s_234.Str)));
return default;
}, 0, "fCrim", false);
fTeak_43 = Fn((V _self290, int _argc291, V _a293, V _a294, V _a295, V _a296, V[] _rest292) => {
double NP_297 = 0;
V R_298 = default;
V PC_299 = default;
JsStrBuf s_300 = null;
JsStrBuf lines_301 = null;
if (_self290.IsNullish) _self290 = GlobalV;
NP_297 = 26D;
R_298 = Call(rng_19, V.Undef, ((V)("teak13")));
PC_299 = Arr(((V)("#5e3722")), ((V)("#683d24")), ((V)("#52311e")), ((V)("#6f4227")), ((V)("#5a3421")));
s_300 = new JsStrBuf("<defs><radialGradient id=\"tkh\" cx=\"50%\" cy=\"72%\" r=\"60%\"><stop offset=\"0\" stop-color=\"#ff9a3a\" stop-opacity=\"0.24\"/><stop offset=\"1\" stop-color=\"#ff9a3a\" stop-opacity=\"0\"/></radialGradient></defs><rect width=\"80\" height=\"56\" fill=\"#4e2e1b\"/>");
lines_301 = JsStrBuf.Local("");
{
double i_302 = 0;
i_302 = 0D;
while (true) {
if (!((i_302 < NP_297))) break;
double u0_304 = 0;
double u1_305 = 0;
V cuts_306 = default;
double cv_307 = 0;
u0_304 = (i_302 / NP_297);
u1_305 = ((i_302 + 1D) / NP_297);
cuts_306 = Arr(((V)(0D)));
cv_307 = (ToNum(Call(R_298, V.Undef)) * 0.25);
while ((cv_307 < 0.94)) {
InvokeC(cuts_306, "push", ref _ic[11], ((V)(H109(cv_307))));
cv_307 = (cv_307 + (0.2 + (ToNum(Call(R_298, V.Undef)) * 0.16)));
}
InvokeC(cuts_306, "push", ref _ic[12], ((V)(1D)));
{
double j_308 = 0;
j_308 = 0D;
while (true) {
if (!((j_308 < (ToNum(GetC(cuts_306, "length", ref _ic[13])) - 1D)))) break;
s_300.S(string.Concat("<path d=\"", ToStr(Call(quad_34, V.Undef, ((V)(u0_304)), GetIdx(cuts_306, j_308), ((V)(u1_305)), GetIdx(cuts_306, (j_308 + 1D)))), "\" fill=\"", ToStr(Call(shade_11, V.Undef, GetIdx(PC_299, (((i_302 * 2D) + j_308) % 5D)), ((V)((0.92 + (ToNum(Call(R_298, V.Undef)) * 0.16)))))), "\"/>"));
if (NumTruthy(j_308)) {
lines_301.S(string.Concat("<path d=\"", ToStr(Call(lineUV_35, V.Undef, Arr(Arr(((V)(u0_304)), GetIdx(cuts_306, j_308)), Arr(((V)(u1_305)), GetIdx(cuts_306, j_308))))), "\" stroke=\"#2a160b\" stroke-width=\"0.3\"/>"));
}
j_308++;
}
}
{
double ub_310 = 0;
double ph_311 = 0;
V pts_312 = default;
ub_310 = (u0_304 + ((0.5 + ((ToNum(Call(R_298, V.Undef)) - 0.5) * 0.3)) / NP_297));
ph_311 = (ToNum(Call(R_298, V.Undef)) * 6D);
pts_312 = Call(rep_25, V.Undef, ((V)(9D)), FnTup((V _arrowThis320, int _argc313, V j_319, V _a316, V _a317, V _a318, V[] _rest314) => {
return new Tup(((V)((ub_310 + (0.003 * FdLibm.Sin(((ToNum(j_319) * 1.3) + ph_311)))))), ((V)((ToNum(j_319) / 8D))));
}, 1, "", true));
s_300.S(string.Concat("<path d=\"", ToStr(Call(crv_36, V.Undef, pts_312)), "\" stroke=\"#2c170b\" stroke-opacity=\"0.24\" stroke-width=\"0.22\" fill=\"none\"/><path d=\"", ToStr(Call(crv_36, V.Undef, InvokeC(pts_312, "map", ref _ic[14], FnTup((V _arrowThis332, int _argc321, V _a323, V _a324, V _a325, V _a326, V[] _rest322) => {
V x_329 = default;
V y_331 = default;
{ V _t327 = ListOf(_a323);
{ V _t328 = GetIdx(_t327, 0D);
x_329 = _t328; }
{ V _t330 = GetIdx(_t327, 1D);
y_331 = _t330; }
}
return new Tup(Add(x_329, ((V)(0.004))), y_331);
}, 1, "", true)))), "\" stroke=\"#c88a58\" stroke-opacity=\"0.16\" stroke-width=\"0.25\" fill=\"none\"/>"));
}
lines_301.S(string.Concat("<path d=\"", ToStr(Call(lineUV_35, V.Undef, Arr(Arr(((V)(u0_304)), ((V)(0D))), Arr(((V)(u0_304)), ((V)(1D)))))), "\" stroke=\"#231208\" stroke-width=\"0.32\"/>"));
i_302++;
}
}
s_300.V(Call(fblot_39, V.Undef, ((V)("teak")), ((V)(16D)), Arr(((V)("#80502f")), ((V)("#3a2112"))), ((V)(0.3)), ((V)(8D)))).S(lines_301.Str);
s_300.S(string.Concat("<g filter=\"url(#fb3)\"><ellipse cx=\"40\" cy=\"9\" rx=\"17\" ry=\"3.2\" fill=\"#ffe9c8\" opacity=\"0.22\"/><path d=\"", ToStr(Call(quad_34, V.Undef, ((V)(0.42)), ((V)(0.05)), ((V)(0.58)), ((V)(0.55)))), "\" fill=\"#ffe6c0\" opacity=\"0.08\"/></g>"));
s_300.S(string.Concat("<path d=\"", ToStr(TR_28), "\" fill=\"url(#tkh)\">", ToStr(Call(an_20, V.Undef, ((V)("opacity")), ((V)("0.55;1;0.55")), ((V)(6D)), ((V)(0D)), Call(SPL_22, V.Undef, ((V)(2D))))), "</path>"));
InvokeC(Arr(((V)(0.07)), ((V)(0.93))), "forEach", ref _ic[15], Fn((V _arrowThis341, int _argc333, V u_339, V i_340, V _a337, V _a338, V[] _rest334) => {
V ln_342 = default;
ln_342 = Call(lineUV_35, V.Undef, Arr(Arr(u_339, ((V)(1D))), Arr(u_339, ((V)(0D)))));
s_300.S(string.Concat("<path d=\"", ToStr(Call(quad_34, V.Undef, ((V)((ToNum(u_339) - 0.008))), ((V)(0D)), Add(u_339, ((V)(0.008))), ((V)(1D)))), "\" fill=\"#160b05\"/><path d=\"", ToStr(ln_342), "\" stroke=\"#ffcf7a\" stroke-width=\"3\" opacity=\"0.45\" filter=\"url(#fb2)\">", ToStr(Call(an_20, V.Undef, ((V)("opacity")), ((V)("0.35;0.65;0.35")), ((V)(4D)), ((V)(((-ToNum(i_340)) * 2D))), Call(SPL_22, V.Undef, ((V)(2D))))), "</path><path d=\"", ToStr(ln_342), "\" stroke=\"#ffe7b8\" stroke-width=\"0.55\"/>")).S(string.Concat("<path d=\"", ToStr(ln_342), "\" stroke=\"#ffffff\" stroke-width=\"1.1\" stroke-linecap=\"round\" stroke-dasharray=\"5 66\" opacity=\"0.9\"><animate attributeName=\"stroke-dashoffset\" values=\"0;-71\" dur=\"3s\" begin=\"", NumStr(((-ToNum(i_340)) * 1.5)), "s\" repeatCount=\"indefinite\"/></path>"));
return default;
}, 2, "", true));
return Call(FL_38, V.Undef, ((V)(s_300.Str)), ((V)(1D)));
return default;
}, 0, "fTeak", false);
fGlass_44 = Fn((V _self343, int _argc344, V _a346, V _a347, V _a348, V _a349, V[] _rest345) => {
double NU_350 = 0;
double NV_351 = 0;
V V_352 = default;
V R_353 = default;
V CL_354 = default;
double m_355 = 0;
JsStrBuf s_356 = null;
JsStrBuf seam_357 = null;
if (_self343.IsNullish) _self343 = GlobalV;
NU_350 = 12D;
NV_351 = 7D;
V_352 = Call(rep_25, V.Undef, ((V)((NV_351 + 1D))), Fn((V _arrowThis365, int _argc358, V k_364, V _a361, V _a362, V _a363, V[] _rest359) => {
return ((V)(H109((ToNum(k_364) / NV_351))));
}, 1, "", true));
R_353 = Call(rng_19, V.Undef, ((V)("hg13")));
CL_354 = Arr(((V)("#00d8ff")), ((V)("#8a2cff")), ((V)("#ff1f9a")));
m_355 = 0.005;
s_356 = new JsStrBuf("<defs><linearGradient id=\"hgt\" x1=\"0\" y1=\"0\" x2=\"0.4\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2a1470\"/><stop offset=\"1\" stop-color=\"#120838\"/></linearGradient><linearGradient id=\"hgs\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.16\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient></defs><rect width=\"80\" height=\"56\" fill=\"#0e0b1e\"/>");
seam_357 = JsStrBuf.Local("");
s_356.V(InvokeC(Call(rep_25, V.Undef, ((V)(46D)), Fn((V _arrowThis373, int _argc366, V i_372, V _a369, V _a370, V _a371, V[] _rest367) => {
Tup p_374 = default;
p_374 = CallT(px_30, V.Undef, Call(R_353, V.Undef), Call(R_353, V.Undef));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_23, V.Undef, p_374.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_374.Get(1))), "\" r=\"", ToStr(Call(f1_23, V.Undef, ((V)((0.18 + (ToNum(Call(R_353, V.Undef)) * 0.22)))))), "\" fill=\"", (NumTruthy((ToNum(i_372) % 3D)) ? "#fff4dc" : "#cfe6ff"), "\" opacity=\"0.4\">", ToStr(Call(an_20, V.Undef, ((V)("opacity")), ((V)("0.15;0.95;0.15")), Call(n4_24, V.Undef, ((V)((1.8 + (ToNum(Call(R_353, V.Undef)) * 2.6))))), Call(n4_24, V.Undef, ((V)(((-ToNum(Call(R_353, V.Undef))) * 3D)))))), "</circle>")));
return default;
}, 1, "", true)), "join", ref _ic[16], ((V)(""))));
{
double v_375 = 0;
v_375 = 0D;
while (true) {
if (!((v_375 < NV_351))) break;
{
double u_377 = 0;
u_377 = 0D;
while (true) {
if (!((u_377 < NU_350))) break;
double u0_379 = 0;
double u1_380 = 0;
V v0_381 = default;
double v1_382 = 0;
V q_383 = default;
double d_384 = 0;
u0_379 = ((u_377 / NU_350) + m_355);
u1_380 = (((u_377 + 1D) / NU_350) - m_355);
v0_381 = Add(GetIdx(V_352, v_375), ((V)((m_355 * 1.4))));
v1_382 = (ToNum(GetIdx(V_352, (v_375 + 1D))) - (m_355 * 1.4));
q_383 = Call(quad_34, V.Undef, ((V)(u0_379)), v0_381, ((V)(u1_380)), ((V)(v1_382)));
d_384 = (Hypot((u_377 - 5.5), ((v_375 - 3D) * 1.6)) * 0.45);
s_356.S(string.Concat("<path d=\"", ToStr(q_383), "\" fill=\"url(#hgt)\"/><path d=\"", ToStr(q_383), "\" fill=\"", ToStr(GetIdx(CL_354, ((u_377 + v_375) % 3D))), "\" opacity=\"0.55\"><animate attributeName=\"opacity\" values=\"0.55;1;0.75;0.55\" keyTimes=\"0;0.1;0.4;1\" dur=\"2.4s\" begin=\"", ToStr(Call(n4_24, V.Undef, ((V)(((d_384 * 0.22) - 2.4))))), "s\" repeatCount=\"indefinite\"/></path>")).S(string.Concat("<path d=\"", ToStr(Call(lineUV_35, V.Undef, Arr(Arr(((V)(u0_379)), ((V)(v1_382))), Arr(((V)(u0_379)), v0_381), Arr(((V)(u1_380)), v0_381)))), "\" stroke=\"#b49cff\" stroke-opacity=\"0.75\" stroke-width=\"0.22\" fill=\"none\"/>"));
u_377++;
}
}
v_375++;
}
}
{
double u_385 = 0;
u_385 = 1D;
while (true) {
if (!((u_385 < NU_350))) break;
seam_357.V(Call(lineUV_35, V.Undef, Arr(Arr(((V)((u_385 / NU_350))), ((V)(0D))), Arr(((V)((u_385 / NU_350))), ((V)(1D))))));
u_385++;
}
}
{
double v_387 = 0;
v_387 = 1D;
while (true) {
if (!((v_387 < NV_351))) break;
seam_357.V(Call(lineUV_35, V.Undef, Arr(Arr(((V)(0D)), GetIdx(V_352, v_387)), Arr(((V)(1D)), GetIdx(V_352, v_387)))));
v_387++;
}
}
s_356.S(string.Concat("<path d=\"", seam_357.Str, "\" stroke=\"#6a3cff\" stroke-width=\"0.9\" fill=\"none\" opacity=\"0.5\" filter=\"url(#fb1)\">", ToStr(Call(an_20, V.Undef, ((V)("opacity")), ((V)("0.3;0.8;0.3")), ((V)(1.2)))), "</path><path d=\"", seam_357.Str, "\" stroke=\"#8f6bff\" stroke-opacity=\"0.9\" stroke-width=\"0.24\" fill=\"none\"/>"));
InvokeC(Arr(), "forEach", ref _ic[18], Fn((V _arrowThis402, int _argc389, V _a391, V _a392, V _a393, V _a394, V[] _rest390) => {
Tup p_403 = default;
double RR_404 = 0;
V u_397 = default;
V v_399 = default;
V b_401 = default;
{ V _t395 = ListOf(_a391);
{ V _t396 = GetIdx(_t395, 0D);
u_397 = _t396; }
{ V _t398 = GetIdx(_t395, 1D);
v_399 = _t398; }
{ V _t400 = GetIdx(_t395, 2D);
b_401 = _t400; }
}
p_403 = CallT(px_30, V.Undef, u_397, v_399);
RR_404 = (24D * H83(ToNum(v_399)));
s_356.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_23, V.Undef, p_403.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_403.Get(1))), "\" rx=\"", ToStr(Call(f1_23, V.Undef, ((V)((4D * H83(ToNum(v_399))))))), "\" ry=\"", ToStr(Call(f1_23, V.Undef, ((V)((2.2 * H83(ToNum(v_399))))))), "\" fill=\"#8ff6ff\" opacity=\"0\" filter=\"url(#fb2)\"><animate attributeName=\"opacity\" values=\"0.7;0;0\" keyTimes=\"0;0.3;1\" dur=\"2.4s\" begin=\"", ToStr(Call(n4_24, V.Undef, ((V)((-ToNum(b_401)))))), "s\" repeatCount=\"indefinite\"/></ellipse>"));
s_356.V(InvokeC(Call(rep_25, V.Undef, ((V)(3D)), Fn((V _arrowThis412, int _argc405, V k_411, V _a408, V _a409, V _a410, V[] _rest406) => {
V bg_413 = default;
bg_413 = Call(n4_24, V.Undef, ((V)(((-ToNum(b_401)) - (ToNum(k_411) * 0.8)))));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_23, V.Undef, p_403.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_403.Get(1))), "\" rx=\"0.5\" ry=\"0.3\" fill=\"none\" stroke=\"#8ff6ff\" stroke-width=\"0.7\" opacity=\"0\"><animate attributeName=\"rx\" values=\"0.5;", ToStr(Call(f1_23, V.Undef, ((V)(RR_404)))), "\" dur=\"2.4s\" begin=\"", ToStr(bg_413), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"ry\" values=\"0.3;", ToStr(Call(f1_23, V.Undef, ((V)((RR_404 * 0.55))))), "\" dur=\"2.4s\" begin=\"", ToStr(bg_413), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.9;0\" dur=\"2.4s\" begin=\"", ToStr(bg_413), "s\" repeatCount=\"indefinite\"/></ellipse>")));
return default;
}, 1, "", true)), "join", ref _ic[17], ((V)(""))));
return default;
}, 1, "", true));
s_356.S(string.Concat("<path d=\"M-30 0H-12L-22 56H-40Z\" fill=\"url(#hgs)\">", ToStr(Call(at_21, V.Undef, ((V)("translate")), ((V)("0 0;0 0;130 0")), ((V)(6D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.4;1\"")))), "</path>"));
return Call(FL_38, V.Undef, ((V)(s_356.Str)), ((V)(1D)));
return default;
}, 0, "fGlass", false);
RD_8 = GetC(G("window"), "RenoDraw", ref _ic[19]);
X_9 = GetC(G("window"), "House3D", ref _ic[20]);
if (!(Truthy(((((((RD_8 is var _t414 && !Truthy(_t414) ? _t414 : GetC(RD_8, "PLUS12", ref _ic[21])) is var _t415 && !Truthy(_t415) ? _t415 : GetC(RD_8, "H12", ref _ic[22])) is var _t416 && !Truthy(_t416) ? _t416 : GetC(RD_8, "H11", ref _ic[23])) is var _t417 && !Truthy(_t417) ? _t417 : GetC(RD_8, "H10", ref _ic[24])) is var _t418 && !Truthy(_t418) ? _t418 : X_9) is var _t419 && !Truthy(_t419) ? _t419 : GetC(X_9, "K", ref _ic[25]))))) {
Call(G("setTimeout"), V.Undef, boot_420.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS13", ref _ic[26]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic[27]);
shade_11 = GetC(K_10, "shade", ref _ic[28]);
N_12 = GetC(RD_8, "N", ref _ic[29]);
PI_13 = System.Math.PI;
H_14 = GetC(RD_8, "H10", ref _ic[30]);
{ V _t421 = H_14;
if (_t421.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t421));
{ V _t422 = Get(_t421, "cam");
cam_15 = _t422; }
{ V _t423 = Get(_t421, "FR");
FR_16 = _t423; }
{ V _t424 = Get(_t421, "vis");
vis_17 = _t424; }
{ V _t425 = Get(_t421, "lit");
lit_18 = _t425; }
{ V _t426 = Get(_t421, "rng");
rng_19 = _t426; }
{ V _t427 = Get(_t421, "an");
an_20 = _t427; }
{ V _t428 = Get(_t421, "at");
at_21 = _t428; }
{ V _t429 = Get(_t421, "SPL");
SPL_22 = _t429; }
{ V _t430 = Get(_t421, "f1");
f1_23 = _t430; }
{ V _t431 = Get(_t421, "n4");
n4_24 = _t431; }
{ V _t432 = Get(_t421, "rep");
rep_25 = _t432; }
{ V _t433 = Get(_t421, "pth");
pth_26 = _t433; }
{ V _t434 = Get(_t421, "FONT");
FONT_27 = _t434; } }
TR_28 = ((V)("M14 0H66L80 56H0Z"));
ginv_29 = Fn((V _arrowThis442, int _argc435, V v_441, V _a438, V _a439, V _a440, V[] _rest436) => {
return ((V)((((-0.7) + System.Math.Sqrt((0.49 + (1.2 * Max(0D, ToNum(v_441)))))) / 0.6)));
}, 1, "", true);
px_30 = FnTup((V _arrowThis451, int _argc443, V u_449, V v_450, V _a447, V _a448, V[] _rest444) => {
return (Truthy(GetC(RD_8, "_FLAT", ref _ic[31])) ? new Tup(((V)((80D * ToNum(u_449)))), ((V)((56D * H452(ToNum(v_450)))))) : new Tup(((V)(((14D - (14D * ToNum(v_450))) + ((52D + (28D * ToNum(v_450))) * ToNum(u_449))))), ((V)((56D * ToNum(v_450))))));
}, 2, "", true);
PP_31 = Fn((V _arrowThis461, int _argc453, V u_459, V v_460, V _a457, V _a458, V[] _rest454) => {
Tup p_462 = default;
p_462 = CallT(px_30, V.Undef, u_459, v_460);
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, p_462.Get(0))).S(" ").V(Call(f1_23, V.Undef, p_462.Get(1))).End()));
return default;
}, 2, "", true);
wk_32 = Fn((V _arrowThis469, int _argc463, V v_84, V _a466, V _a467, V _a468, V[] _rest464) => {
return ((V)(((52D + (28D * ToNum(v_84))) / 80D)));
}, 1, "", true);
gv_33 = Fn((V _arrowThis476, int _argc470, V t_110, V _a473, V _a474, V _a475, V[] _rest471) => {
return ((V)((ToNum(t_110) * (0.7 + (0.3 * ToNum(t_110))))));
}, 1, "", true);
quad_34 = Fn((V _arrowThis487, int _argc477, V u0_483, V v0_484, V u1_485, V v1_486, V[] _rest478) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(PP_31, V.Undef, u0_483, v0_484)).S("L").V(Call(PP_31, V.Undef, u1_485, v0_484)).S("L").V(Call(PP_31, V.Undef, u1_485, v1_486)).S("L").V(Call(PP_31, V.Undef, u0_483, v1_486)).S("Z").End()));
}, 4, "", true);
lineUV_35 = Fn((V _arrowThis495, int _argc488, V pts_494, V _a491, V _a492, V _a493, V[] _rest489) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_494, "map", ref _ic[32], Fn((V _arrowThis507, int _argc496, V _a498, V _a499, V _a500, V _a501, V[] _rest497) => {
V u_504 = default;
V v_506 = default;
{ V _t502 = ListOf(_a498);
{ V _t503 = GetIdx(_t502, 0D);
u_504 = _t503; }
{ V _t505 = GetIdx(_t502, 1D);
v_506 = _t505; }
}
return Call(PP_31, V.Undef, u_504, v_506);
}, 1, "", true)), "join", ref _ic[33], ((V)("L")))).End()));
}, 1, "", true);
crv_36 = Fn((V _arrowThis515, int _argc508, V pts_514, V _a511, V _a512, V _a513, V[] _rest509) => {
V P_516 = default;
JsStrBuf d_517 = null;
V l_518 = default;
P_516 = InvokeC(pts_514, "map", ref _ic[34], FnTup((V _arrowThis530, int _argc519, V _a521, V _a522, V _a523, V _a524, V[] _rest520) => {
V u_527 = default;
V v_529 = default;
{ V _t525 = ListOf(_a521);
{ V _t526 = GetIdx(_t525, 0D);
u_527 = _t526; }
{ V _t528 = GetIdx(_t525, 1D);
v_529 = _t528; }
}
return CallT(px_30, V.Undef, u_527, v_529);
}, 1, "", true));
d_517 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(f1_23, V.Undef, GetIdx(GetIdx(P_516, 0D), 0D))).S(" ").V(Call(f1_23, V.Undef, GetIdx(GetIdx(P_516, 0D), 1D))).End());
{
double i_531 = 0;
i_531 = 1D;
while (true) {
if (!((i_531 < (ToNum(GetC(P_516, "length", ref _ic[35])) - 1D)))) break;
d_517.S("Q").V(Call(f1_23, V.Undef, GetIdx(GetIdx(P_516, i_531), 0D))).S(" ").V(Call(f1_23, V.Undef, GetIdx(GetIdx(P_516, i_531), 1D))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(GetIdx(GetIdx(P_516, i_531), 0D), GetIdx(GetIdx(P_516, (i_531 + 1D)), 0D))) / 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(GetIdx(GetIdx(P_516, i_531), 1D), GetIdx(GetIdx(P_516, (i_531 + 1D)), 1D))) / 2D)))));
i_531++;
}
}
l_518 = GetIdx(P_516, (ToNum(GetC(P_516, "length", ref _ic[36])) - 1D));
return ((V)(JsStrBuf.Begin().S(d_517.Str).S("L").V(Call(f1_23, V.Undef, GetIdx(l_518, 0D))).S(" ").V(Call(f1_23, V.Undef, GetIdx(l_518, 1D))).End()));
return default;
}, 1, "", true);
FDEF_37 = ((V)(JsStrBuf.Begin().S("<filter id=\"fb3\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"2.4\"/></filter><filter id=\"fb2\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"1.2\"/></filter><filter id=\"fb1\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.6\"/></filter>").S("<clipPath id=\"ftc\"><path d=\"").V(TR_28).S("\"/></clipPath>").S("<linearGradient id=\"fsh\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.32\"/><stop offset=\"0.12\" stop-color=\"#000000\" stop-opacity=\"0.06\"/><stop offset=\"0.55\" stop-color=\"#ffffff\" stop-opacity=\"0.05\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.14\"/></linearGradient>").S("<radialGradient id=\"fpl\" cx=\"50%\" cy=\"60%\" r=\"55%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.12\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"fsd\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.2\"/><stop offset=\"0.16\" stop-color=\"#000000\" stop-opacity=\"0\"/><stop offset=\"0.84\" stop-color=\"#000000\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.2\"/></linearGradient>").End()));
FL_38 = Fn((V _arrowThis541, int _argc533, V body_539, V dk_540, V _a537, V _a538, V[] _rest534) => {
return ((V)((Truthy(GetC(RD_8, "_FLAT", ref _ic[37])) ? JsStrBuf.Begin().S("<defs>").V(FDEF_37).S("</defs>").V(body_539).End() : JsStrBuf.Begin().S("<defs>").V(FDEF_37).S("</defs><g clip-path=\"url(#ftc)\">").V(body_539).S(string.Concat("<path d=\"", ToStr(TR_28), "\" fill=\"url(#fsh)\"/><path d=\"", ToStr(TR_28), "\" fill=\"url(#fpl)\" opacity=\"", NumStr((Truthy(dk_540) ? 0.4 : 1D)), "\"/><path d=\"", ToStr(TR_28), "\" fill=\"url(#fsd)\"/></g>")).End())));
}, 2, "", true);
fblot_39 = Fn((V _arrowThis553, int _argc542, V seed_548, V n_549, V cols_550, V op_551, V[] _rest543) => {
V R_554 = default;
JsStrBuf o_555 = null;
V sz_552 = default;
sz_552 = (_argc542 > 4 ? _rest543[0] : V.Undef);
R_554 = Call(rng_19, V.Undef, seed_548);
o_555 = new JsStrBuf("<g filter=\"url(#fb3)\">");
Call(rep_25, V.Undef, n_549, Fn((V _arrowThis563, int _argc556, V i_562, V _a559, V _a560, V _a561, V[] _rest557) => {
double u_564 = 0;
V v_565 = default;
Tup p_566 = default;
double rx_567 = 0;
u_564 = ((ToNum(Call(R_554, V.Undef)) * 1.1) - 0.05);
v_565 = Call(R_554, V.Undef);
p_566 = CallT(px_30, V.Undef, ((V)(u_564)), v_565);
rx_567 = ((ToNum((sz_552 is var _t568 && Truthy(_t568) ? _t568 : ((V)(7D)))) * (0.6 + (ToNum(Call(R_554, V.Undef)) * 0.8))) * H83(ToNum(v_565)));
o_555.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_23, V.Undef, p_566.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_566.Get(1))), "\" rx=\"", ToStr(Call(f1_23, V.Undef, ((V)(rx_567)))), "\" ry=\"", ToStr(Call(f1_23, V.Undef, ((V)((rx_567 * (0.45 + (0.2 * ToNum(v_565)))))))), "\" fill=\"", ToStr(GetIdx(cols_550, (ToNum(i_562) % ToNum(GetC(cols_550, "length", ref _ic[38]))))), "\" opacity=\"", ToStr(op_551), "\"/>"));
return default;
}, 1, "", true));
return ((V)(string.Concat(o_555.Str, "</g>")));
return default;
}, 5, "", true);
FLOOR13_45 = NewObj(5).Put("conc", fConc_40).Put("tile", fTile_41).Put("crim", fCrim_42).Put("teak", fTeak_43).Put("glass", fGlass_44).V;
draw12_46 = GetC(RD_8, "draw", ref _ic[39]);
Set(RD_8, "draw", Fn((V _arrowThis577, int _argc569, V r_575, V o_576, V _a573, V _a574, V[] _rest570) => {
V res_578 = default;
res_578 = Call(draw12_46, V.Undef, r_575, o_576);
if (Truthy(((!(Truthy(res_578)) ? V.True : V.False) is var _t579 && Truthy(_t579) ? _t579 : GetC(res_578, "_p13", ref _ic[40])))) {
return res_578;
}
try {
V f_580 = default;
f_580 = (GetC(r_575, "f13", ref _ic[41]) is var _t581 && !Truthy(_t581) ? _t581 : GetK(FLOOR13_45, GetC(r_575, "f13", ref _ic[42])));
if (Truthy((f_580 is var _t582 && !Truthy(_t582) ? _t582 : GetC(res_578, "surf", ref _ic[43])))) {
Set(res_578, "_p13", ((V)(1D)));
Set(res_578, "vb", ((V)("0 0 80 56")));
Set(res_578, "svg", InvokeC(RD_8, "svgDoc", ref _ic[44], ((V)("0 0 80 56")), Arr(), Call(f_580, V.Undef)));
Set(res_578, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(G("encodeURIComponent"), V.Undef, GetC(res_578, "svg", ref _ic[46]))).End())));
}
} catch (System.Exception _ex583) {
V e_584 = default;
e_584 = Caught(_ex583);
InvokeC(G("console"), "warn", ref _ic[48], ((V)("reno plus13")), GetC(r_575, "id", ref _ic[47]), e_584);
}
return res_578;
return default;
}, 2, "", true));
DEF13_47 = ((V)("<filter id=\"r13b\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"1.6\"/></filter><filter id=\"r13s\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.5\"/></filter>"));
ellP_48 = Fn((V _arrowThis594, int _argc585, V a_591, V b_592, V n_593, V _a590, V[] _rest586) => {
return Call(rep_25, V.Undef, n_593, FnTup((V _arrowThis602, int _argc595, V i_601, V _a598, V _a599, V _a600, V[] _rest596) => {
double t_603 = 0;
t_603 = (((ToNum(i_601) / ToNum(n_593)) * 2D) * PI_13);
return new Tup(((V)((ToNum(a_591) * FdLibm.Cos(t_603)))), ((V)((ToNum(b_592) * FdLibm.Sin(t_603)))));
return default;
}, 1, "", true));
}, 3, "", true);
rrP_49 = Fn((V _arrowThis613, int _argc604, V w_610, V d_611, V r_612, V _a609, V[] _rest605) => {
V o_614 = default;
o_614 = Arr();
InvokeC(Arr(Arr(((V)(((ToNum(w_610) / 2D) - ToNum(r_612)))), ((V)(((ToNum(d_611) / 2D) - ToNum(r_612)))), ((V)(0D))), Arr(Add(((V)(((-ToNum(w_610)) / 2D))), r_612), ((V)(((ToNum(d_611) / 2D) - ToNum(r_612)))), ((V)((PI_13 / 2D)))), Arr(Add(((V)(((-ToNum(w_610)) / 2D))), r_612), Add(((V)(((-ToNum(d_611)) / 2D))), r_612), ((V)(PI_13))), Arr(((V)(((ToNum(w_610) / 2D) - ToNum(r_612)))), Add(((V)(((-ToNum(d_611)) / 2D))), r_612), ((V)((1.5 * PI_13))))), "forEach", ref _ic[50], Fn((V _arrowThis628, int _argc615, V _a617, V _a618, V _a619, V _a620, V[] _rest616) => {
V cx_623 = default;
V cz_625 = default;
V a0_627 = default;
{ V _t621 = ListOf(_a617);
{ V _t622 = GetIdx(_t621, 0D);
cx_623 = _t622; }
{ V _t624 = GetIdx(_t621, 1D);
cz_625 = _t624; }
{ V _t626 = GetIdx(_t621, 2D);
a0_627 = _t626; }
}
{
double k_629 = 0;
k_629 = 0D;
while (true) {
if (!((k_629 <= 6D))) break;
V a_631 = default;
a_631 = Add(a0_627, ((V)((((k_629 / 6D) * PI_13) / 2D))));
InvokeC(o_614, "push", ref _ic[49], Arr(Add(cx_623, ((V)((ToNum(r_612) * FdLibm.Cos(ToNum(a_631)))))), Add(cz_625, ((V)((ToNum(r_612) * FdLibm.Sin(ToNum(a_631))))))));
k_629++;
}
}
return default;
}, 1, "", true));
return o_614;
return default;
}, 3, "", true);
dP_50 = Fn((V _arrowThis639, int _argc632, V P_638, V _a635, V _a636, V _a637, V[] _rest633) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(P_638, "map", ref _ic[51], Fn((V _arrowThis647, int _argc640, V q_646, V _a643, V _a644, V _a645, V[] _rest641) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetIdx(q_646, 0D))).S(" ").V(Call(f1_23, V.Undef, GetIdx(q_646, 1D))).End()));
}, 1, "", true)), "join", ref _ic[52], ((V)("L")))).S("Z").End()));
}, 1, "", true);
slab_51 = Fn((V _arrowThis658, int _argc648, V C_654, V P_655, V t_656, V side_657, V[] _rest649) => {
V cx_659 = default;
V cz_660 = default;
JsStrBuf s_661 = null;
cx_659 = ((V)(0D));
cz_660 = ((V)(0D));
InvokeC(P_655, "forEach", ref _ic[53], Fn((V _arrowThis669, int _argc662, V q_668, V _a665, V _a666, V _a667, V[] _rest663) => {
cx_659 = Add(cx_659, GetIdx(q_668, 0D));
cz_660 = Add(cz_660, GetIdx(q_668, 1D));
return default;
}, 1, "", true));
cx_659 = ((V)((ToNum(cx_659) / ToNum(GetC(P_655, "length", ref _ic[54])))));
cz_660 = ((V)((ToNum(cz_660) / ToNum(GetC(P_655, "length", ref _ic[55])))));
s_661 = new JsStrBuf(string.Concat("<g transform=\"", ToStr(Call(FR_16, V.Undef, C_654, Arr(((V)(0D)), ((V)(0.03)), ((V)(0D))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><path d=\"", ToStr(Call(dP_50, V.Undef, InvokeC(P_655, "map", ref _ic[56], FnTup((V _arrowThis677, int _argc670, V q_676, V _a673, V _a674, V _a675, V[] _rest671) => {
return new Tup(((V)(((ToNum(GetIdx(q_676, 0D)) * 1.02) + 2D))), ((V)(((ToNum(GetIdx(q_676, 1D)) * 1.02) + 3D))));
}, 1, "", true)))), "\" fill=\"#000000\" opacity=\"0.3\" filter=\"url(#r13b)\"/></g>"));
InvokeC(P_655, "forEach", ref _ic[60], Fn((V _arrowThis686, int _argc678, V a_684, V i_685, V _a682, V _a683, V[] _rest679) => {
V b_687 = default;
double dx_688 = 0;
double dz_689 = 0;
V L_690 = default;
V n_691 = default;
V Q_692 = default;
V c_693 = default;
b_687 = GetIdx(P_655, (ToNum(Add(i_685, ((V)(1D)))) % ToNum(GetC(P_655, "length", ref _ic[57]))));
dx_688 = (ToNum(GetIdx(b_687, 0D)) - ToNum(GetIdx(a_684, 0D)));
dz_689 = (ToNum(GetIdx(b_687, 1D)) - ToNum(GetIdx(a_684, 1D)));
L_690 = (((V)(Hypot(dx_688, dz_689))) is var _t694 && Truthy(_t694) ? _t694 : ((V)(1D)));
n_691 = Arr(((V)((dz_689 / ToNum(L_690)))), ((V)(0D)), ((V)(((-dx_688) / ToNum(L_690)))));
if ((((ToNum(GetIdx(n_691, 0D)) * ((ToNum(Add(GetIdx(a_684, 0D), GetIdx(b_687, 0D))) / 2D) - ToNum(cx_659))) + (ToNum(GetIdx(n_691, 2D)) * ((ToNum(Add(GetIdx(a_684, 1D), GetIdx(b_687, 1D))) / 2D) - ToNum(cz_660)))) < 0D)) {
n_691 = Arr(((V)((-ToNum(GetIdx(n_691, 0D))))), ((V)(0D)), ((V)((-ToNum(GetIdx(n_691, 2D))))));
}
Q_692 = InvokeC(Arr(Arr(GetIdx(a_684, 0D), ((V)(0D)), GetIdx(a_684, 1D)), Arr(GetIdx(b_687, 0D), ((V)(0D)), GetIdx(b_687, 1D)), Arr(GetIdx(b_687, 0D), t_656, GetIdx(b_687, 1D)), Arr(GetIdx(a_684, 0D), t_656, GetIdx(a_684, 1D))), "map", ref _ic[59], GetC(C_654, "P", ref _ic[58]));
if (!(Truthy(Call(vis_17, V.Undef, C_654, n_691)))) {
return default;
}
c_693 = Call(shade_11, V.Undef, side_657, Call(lit_18, V.Undef, C_654, n_691));
s_661.S(string.Concat("<path d=\"", ToStr(Call(pth_26, V.Undef, Q_692)), "\" fill=\"", ToStr(c_693), "\" stroke=\"", ToStr(c_693), "\" stroke-width=\"0.3\"/>"));
return default;
}, 2, "", true));
return ((V)(s_661.Str));
return default;
}, 4, "", true);
top_52 = Fn((V _arrowThis704, int _argc695, V C_701, V t_702, V svg_703, V _a700, V[] _rest696) => {
return ((V)(string.Concat("<g transform=\"", ToStr(Call(FR_16, V.Undef, C_701, Arr(((V)(0D)), t_702, ((V)(0D))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\">", ToStr(svg_703), "</g>")));
}, 3, "", true);
face_53 = Fn((V _arrowThis715, int _argc705, V id_711, V P_712, V art_713, V rim_714, V[] _rest706) => {
return ((V)(string.Concat(string.Concat("<defs><clipPath id=\"", ToStr(id_711), "c\"><path d=\"", ToStr(Call(dP_50, V.Undef, P_712)), "\"/></clipPath><linearGradient id=\"", ToStr(id_711), "l\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.16\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.16\"/></linearGradient></defs>"), string.Concat("<g clip-path=\"url(#", ToStr(id_711), "c)\">", ToStr(art_713), "<path d=\"", ToStr(Call(dP_50, V.Undef, P_712)), "\" fill=\"url(#", ToStr(id_711), "l)\"/><path d=\"", ToStr(Call(dP_50, V.Undef, P_712)), "\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"", ToStr((rim_714.IsNullish ? ((V)(0.28)) : rim_714)), "\" stroke-width=\"5\" filter=\"url(#r13b)\"/></g>"))));
}, 4, "", true);
RUG_54 = Fn((V _arrowThis725, int _argc716, V w_722, V d_723, V o_724, V _a721, V[] _rest717) => {
return Object_assign(NewObj(5).Put("w", w_722).Put("d", d_723).Put("flat", ((V)(1D))).Put("noBlock", ((V)(1D))).Put("build", Fn((V _arrowThis732, int _argc726, V _a728, V _a729, V _a730, V _a731, V[] _rest727) => {
return Arr();
}, 0, "build", true)).V, (o_724 is var _t733 && Truthy(_t733) ? _t733 : NewObj(0).V));
}, 3, "", true);
Set(N_12, "rag13", Fn((V _arrowThis741, int _argc734, V S_740, V _a737, V _a738, V _a739, V[] _rest735) => {
double A_742 = 0;
double B_743 = 0;
double T_744 = 0;
V P_745 = default;
V COLS_746 = default;
V D_747 = default;
A_742 = 84D;
B_743 = 56D;
T_744 = 2.2;
P_745 = Call(ellP_48, V.Undef, ((V)(A_742)), ((V)(B_743)), ((V)(60D)));
COLS_746 = Arr(((V)("#c8553d")), ((V)("#e8b04a")), ((V)("#4f7cac")), ((V)("#7fa65a")), ((V)("#e9dcc4")), ((V)("#9a5a8a")), ((V)("#d97a4a")));
D_747 = Call(RUG_54, V.Undef, ((V)(180D)), ((V)(124D)), NewObj(1).Put("round", ((V)(1D))).V);
Set(D_747, "fx", Fn((V _arrowThis755, int _argc748, V ctx_754, V _a751, V _a752, V _a753, V[] _rest749) => {
V C_756 = default;
V R_757 = default;
JsStrBuf art_758 = null;
double k_759 = 0;
JsStrBuf fr_760 = null;
double t0_761 = 0;
double rx0_762 = 0;
double rz0_763 = 0;
double ang_764 = 0;
V strand_765 = default;
V s_766 = default;
C_756 = Call(cam_15, V.Undef, ctx_754);
R_757 = Call(rng_19, V.Undef, ((V)("rag13")));
art_758 = JsStrBuf.Local(string.Concat("<ellipse rx=\"", NumStr(A_742), "\" ry=\"", NumStr(B_743), "\" fill=\"#6a4a3a\"/>"));
k_759 = 0D;
{
while (true) {
double rx_768 = 0;
double ry_769 = 0;
V c_770 = default;
rx_768 = ((A_742 - 2.6) - (5D * k_759));
ry_769 = ((B_743 - 2.6) - (5D * k_759));
if ((ry_769 < 3D)) {
break;
}
c_770 = GetIdx(COLS_746, (k_759 % 7D));
art_758.S(string.Concat("<ellipse rx=\"", ToStr(Call(f1_23, V.Undef, ((V)(rx_768)))), "\" ry=\"", ToStr(Call(f1_23, V.Undef, ((V)(ry_769)))), "\" fill=\"none\" stroke=\"", ToStr(c_770), "\" stroke-width=\"4.9\"/><ellipse rx=\"", ToStr(Call(f1_23, V.Undef, ((V)(rx_768)))), "\" ry=\"", ToStr(Call(f1_23, V.Undef, ((V)(ry_769)))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_11, V.Undef, c_770, ((V)(0.66)))), "\" stroke-width=\"4.9\" stroke-dasharray=\"1.1 2.3\" opacity=\"0.6\"/>")).S(string.Concat("<ellipse rx=\"", ToStr(Call(f1_23, V.Undef, ((V)((rx_768 - 1D))))), "\" ry=\"", ToStr(Call(f1_23, V.Undef, ((V)((ry_769 - 1D))))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_11, V.Undef, c_770, ((V)(1.25)))), "\" stroke-width=\"0.6\" stroke-dasharray=\"1.6 1.8\" opacity=\"0.7\"/><ellipse rx=\"", ToStr(Call(f1_23, V.Undef, ((V)((rx_768 + 2.45))))), "\" ry=\"", ToStr(Call(f1_23, V.Undef, ((V)((ry_769 + 2.45))))), "\" fill=\"none\" stroke=\"#3a2418\" stroke-width=\"0.4\" opacity=\"0.45\"/>"));
k_759++;
}
}
{
double rx_771 = 0;
double ry_772 = 0;
rx_771 = (((A_742 - 2.6) - (5D * k_759)) + 2.4);
ry_772 = (((B_743 - 2.6) - (5D * k_759)) + 2.4);
if ((ry_772 > 0.5)) {
art_758.S(string.Concat("<ellipse rx=\"", ToStr(Call(f1_23, V.Undef, ((V)(rx_771)))), "\" ry=\"", ToStr(Call(f1_23, V.Undef, ((V)(ry_772)))), "\" fill=\"", ToStr(GetIdx(COLS_746, (k_759 % 7D))), "\"/><path d=\"M", ToStr(Call(f1_23, V.Undef, ((V)(((-rx_771) * 0.8))))), " 0H", ToStr(Call(f1_23, V.Undef, ((V)((rx_771 * 0.8))))), "\" stroke=\"", ToStr(Call(shade_11, V.Undef, GetIdx(COLS_746, (k_759 % 7D)), ((V)(0.66)))), "\" stroke-width=\"", ToStr(Call(f1_23, V.Undef, ((V)((ry_772 * 1.2))))), "\" stroke-dasharray=\"1.1 2.3\" opacity=\"0.5\"/>"));
}
}
fr_760 = new JsStrBuf("");
Call(rep_25, V.Undef, ((V)(54D)), Fn((V _arrowThis779, int _argc773, V _a775, V _a776, V _a777, V _a778, V[] _rest774) => {
double t_780 = 0;
double x_781 = 0;
double z_782 = 0;
double nx_783 = 0;
double nz_784 = 0;
double nl_785 = 0;
double a_786 = 0;
double L_787 = 0;
t_780 = ((ToNum(Call(R_757, V.Undef)) * 2D) * PI_13);
x_781 = (A_742 * FdLibm.Cos(t_780));
z_782 = (B_743 * FdLibm.Sin(t_780));
nx_783 = (FdLibm.Cos(t_780) / A_742);
nz_784 = (FdLibm.Sin(t_780) / B_743);
nl_785 = Hypot(nx_783, nz_784);
a_786 = (FdLibm.Atan2((nz_784 / nl_785), (nx_783 / nl_785)) + ((ToNum(Call(R_757, V.Undef)) - 0.5) * 0.9));
L_787 = (1.4 + (ToNum(Call(R_757, V.Undef)) * 2D));
fr_760.S(string.Concat("<path d=\"M", ToStr(Call(f1_23, V.Undef, ((V)(x_781)))), " ", ToStr(Call(f1_23, V.Undef, ((V)(z_782)))), "l", ToStr(Call(f1_23, V.Undef, ((V)((L_787 * FdLibm.Cos(a_786)))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((L_787 * FdLibm.Sin(a_786)))))), "\" stroke=\"", ToStr((LtN(Call(R_757, V.Undef), 0.75) ? GetIdx(COLS_746, 0D) : ((V)("#e9dcc4")))), "\" stroke-width=\"0.5\" stroke-linecap=\"round\"/>"));
return default;
}, 0, "", true));
t0_761 = 0.55;
rx0_762 = (A_742 * FdLibm.Cos(t0_761));
rz0_763 = (B_743 * FdLibm.Sin(t0_761));
ang_764 = ((FdLibm.Atan2((FdLibm.Sin(t0_761) / B_743), (FdLibm.Cos(t0_761) / A_742)) * 180D) / PI_13);
strand_765 = ((V)(string.Concat("<g><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"-12 ", ToStr(Call(f1_23, V.Undef, ((V)(rx0_762)))), " ", ToStr(Call(f1_23, V.Undef, ((V)(rz0_763)))), ";14 ", ToStr(Call(f1_23, V.Undef, ((V)(rx0_762)))), " ", ToStr(Call(f1_23, V.Undef, ((V)(rz0_763)))), ";-12 ", ToStr(Call(f1_23, V.Undef, ((V)(rx0_762)))), " ", ToStr(Call(f1_23, V.Undef, ((V)(rz0_763)))), "\" dur=\"3.6s\" repeatCount=\"indefinite\"", ToStr(Call(SPL_22, V.Undef, ((V)(2D)))), "/><g transform=\"translate(", ToStr(Call(f1_23, V.Undef, ((V)(rx0_762)))), " ", ToStr(Call(f1_23, V.Undef, ((V)(rz0_763)))), ") rotate(", ToStr(Call(f1_23, V.Undef, ((V)(ang_764)))), ")\"><path d=\"M-1 0q4 2.6 7.5 0.6q3.4 -2 6.5 1.2q1.6 1.6 3 1\" stroke=\"", ToStr(Call(shade_11, V.Undef, GetIdx(COLS_746, 0D), ((V)(0.7)))), "\" stroke-width=\"1.5\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M-1 0q4 2.6 7.5 0.6q3.4 -2 6.5 1.2q1.6 1.6 3 1\" stroke=\"", ToStr(GetIdx(COLS_746, 0D)), "\" stroke-width=\"1\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M15.8 2.6l1.6 0.2M15.6 2.9l1.2 1\" stroke=\"", ToStr(GetIdx(COLS_746, 0D)), "\" stroke-width=\"0.4\" stroke-linecap=\"round\"/></g></g>")));
s_766 = Add(Call(slab_51, V.Undef, C_756, P_745, ((V)(T_744)), ((V)("#8a3a2a"))), Call(top_52, V.Undef, C_756, ((V)(T_744)), ((V)(JsStrBuf.Begin().V(Call(face_53, V.Undef, ((V)("rg")), P_745, ((V)(art_758.Str)))).S(fr_760.Str).V(strand_765).End()))));
return NewObj(3).Put("defs", DEF13_47).Put("front", s_766).Put("bb", InvokeC(C_756, "bb", ref _ic[61], ((V)(5D)))).V;
return default;
}, 1, "", true));
return D_747;
return default;
}, 1, "", true));
Set(N_12, "film13", Fn((V _arrowThis795, int _argc788, V S_794, V _a791, V _a792, V _a793, V[] _rest789) => {
double W_796 = 0;
double Dd_797 = 0;
double T_798 = 0;
V P_799 = default;
V D_800 = default;
V ico_801 = default;
W_796 = 240D;
Dd_797 = 64D;
T_798 = 1.4;
P_799 = Call(rrP_49, V.Undef, ((V)(W_796)), ((V)(Dd_797)), ((V)(3D)));
D_800 = Call(RUG_54, V.Undef, ((V)(250D)), ((V)(70D)));
ico_801 = Fn((V _arrowThis810, int _argc802, V i_808, V cx_809, V _a806, V _a807, V[] _rest803) => {
V B_811 = default;
V star_812 = default;
B_811 = Fn((V _arrowThis821, int _argc813, V y_819, V sq_820, V _a817, V _a818, V[] _rest814) => {
return ((V)(string.Concat("<g transform=\"translate(", ToStr(cx_809), " ", ToStr(y_819), ") scale(", (Truthy(sq_820) ? "1.2 0.8" : "1 1"), ")\"><path d=\"M-7 4C-7.4 -3 -4 -7 0 -7C4 -7 7.4 -3 7 4Z\" fill=\"#a46bff\"/><ellipse cx=\"-2.6\" cy=\"-4.4\" rx=\"1.8\" ry=\"1\" fill=\"#ffffff\" opacity=\"0.45\"/><circle cx=\"-2.4\" cy=\"-1\" r=\"1.3\" fill=\"#ffffff\"/><circle cx=\"2.4\" cy=\"-1\" r=\"1.3\" fill=\"#ffffff\"/><circle cx=\"-2.2\" cy=\"-0.8\" r=\"0.7\" fill=\"#2a1450\"/><circle cx=\"2.6\" cy=\"-0.8\" r=\"0.7\" fill=\"#2a1450\"/><path d=\"M-1.4 1.6Q0 2.8 1.4 1.6\" stroke=\"#2a1450\" stroke-width=\"0.5\" fill=\"none\"/></g>")));
}, 2, "", true);
star_812 = Fn((V _arrowThis830, int _argc822, V r_828, V y_829, V _a826, V _a827, V[] _rest823) => {
JsStrBuf d_831 = null;
d_831 = JsStrBuf.Local("");
{
double k_832 = 0;
k_832 = 0D;
while (true) {
if (!((k_832 < 10D))) break;
double a_834 = 0;
V rr_835 = default;
a_834 = (((-PI_13) / 2D) + ((k_832 * PI_13) / 5D));
rr_835 = (NumTruthy((k_832 % 2D)) ? ((V)((ToNum(r_828) * 0.45))) : r_828);
d_831.S((NumTruthy(k_832) ? "L" : "M")).V(Call(f1_23, V.Undef, Add(cx_809, ((V)((ToNum(rr_835) * FdLibm.Cos(a_834))))))).S(" ").V(Call(f1_23, V.Undef, Add(y_829, ((V)((ToNum(rr_835) * FdLibm.Sin(a_834)))))));
k_832++;
}
}
return ((V)(string.Concat("<path d=\"", d_831.Str, "Z\" fill=\"#ffd34a\" stroke=\"#c98a1a\" stroke-width=\"0.4\"/>")));
return default;
}, 2, "", true);
if (SEqN(i_808, 0D)) {
return ((V)(JsStrBuf.Begin().V(Call(B_811, V.Undef, ((V)(4D)))).S(string.Concat("<ellipse cx=\"", ToStr(cx_809), "\" cy=\"9.5\" rx=\"7\" ry=\"1.2\" fill=\"#000000\" opacity=\"0.3\"/>")).End()));
}
if (SEqN(i_808, 1D)) {
return ((V)(JsStrBuf.Begin().V(Call(B_811, V.Undef, ((V)(5D)), ((V)(1D)))).S(string.Concat("<ellipse cx=\"", ToStr(cx_809), "\" cy=\"9.5\" rx=\"8\" ry=\"1.2\" fill=\"#000000\" opacity=\"0.35\"/>")).End()));
}
if (SEqN(i_808, 2D)) {
return ((V)(JsStrBuf.Begin().V(Call(B_811, V.Undef, ((V)((-5D))))).S(string.Concat("<ellipse cx=\"", ToStr(cx_809), "\" cy=\"9.5\" rx=\"4\" ry=\"0.8\" fill=\"#000000\" opacity=\"0.2\"/><path d=\"M", NumStr((ToNum(cx_809) - 8D)), " 6l2 1M", ToStr(Add(cx_809, ((V)(8D)))), " 6l-2 1\" stroke=\"#ffffff\" stroke-width=\"0.6\"/>")).End()));
}
if (SEqN(i_808, 3D)) {
return Add(Add(Call(star_812, V.Undef, ((V)(9D)), ((V)(0D))), Call(star_812, V.Undef, ((V)(2.6)), ((V)((-10D))))), Call(star_812, V.Undef, ((V)(2D)), ((V)(9D))));
}
if (SEqN(i_808, 4D)) {
return ((V)(JsStrBuf.Begin().S(string.Concat("<path d=\"M", NumStr((ToNum(cx_809) - 6D)), " -4L", NumStr((ToNum(cx_809) - 4D)), " 10H", ToStr(Add(cx_809, ((V)(4D)))), "L", ToStr(Add(cx_809, ((V)(6D)))), " -4Z\" fill=\"#f4efe6\"/><path d=\"M", NumStr((ToNum(cx_809) - 4.5)), " -4L", NumStr((ToNum(cx_809) - 3D)), " 10M", ToStr(cx_809), " -4V10M", ToStr(Add(cx_809, ((V)(4.5)))), " -4L", ToStr(Add(cx_809, ((V)(3D)))), " 10\" stroke=\"#e0383e\" stroke-width=\"1.4\"/>")).V(InvokeC(Call(rep_25, V.Undef, ((V)(7D)), Fn((V _arrowThis843, int _argc836, V k_842, V _a839, V _a840, V _a841, V[] _rest837) => {
return ((V)(string.Concat("<circle cx=\"", NumStr(((ToNum(cx_809) - 5D) + (ToNum(k_842) * 1.7))), "\" cy=\"", NumStr(((-5D) - ((ToNum(k_842) % 2D) * 1.6))), "\" r=\"2\" fill=\"#fff6d8\" stroke=\"#e8c27a\" stroke-width=\"0.3\"/>")));
}, 1, "", true)), "join", ref _ic[62], ((V)("")))).End()));
}
if (SEqN(i_808, 5D)) {
return ((V)(JsStrBuf.Begin().S(string.Concat("<circle cx=\"", ToStr(Add(cx_809, ((V)(2D)))), "\" cy=\"-2\" r=\"7\" fill=\"#fff1c8\"/><circle cx=\"", ToStr(Add(cx_809, ((V)(5D)))), "\" cy=\"-4\" r=\"6\" fill=\"#33467a\"/>")).V(InvokeC(Call(star_812, V.Undef, ((V)(1.6)), ((V)(8D))), "replace", ref _ic[63], NewRegExp(RX0, "#ffd34a", ""), ((V)("#fff1c8")))).End()));
}
if (SEqN(i_808, 6D)) {
return ((V)(JsStrBuf.Begin().V(Call(B_811, V.Undef, ((V)(4D)))).S(string.Concat("<path d=\"M", ToStr(Add(cx_809, ((V)(6D)))), " -8c-1.6 -2.4 -4.6 -0.6 -2.8 1.4l2.8 2.8l2.8 -2.8c1.8 -2 -1.2 -3.8 -2.8 -1.4Z\" fill=\"#ff5f8a\"/>")).End()));
}
return ((V)(string.Concat("<text x=\"", ToStr(cx_809), "\" y=\"1.8\" text-anchor=\"middle\" ", ToStr(FONT_27), " font-size=\"5\" fill=\"#f1e4c4\" letter-spacing=\"0.4\">THE</text><text x=\"", ToStr(cx_809), "\" y=\"8\" text-anchor=\"middle\" ", ToStr(FONT_27), " font-size=\"5\" fill=\"#f1e4c4\" letter-spacing=\"0.4\">END</text>")));
return default;
}, 2, "", true);
Set(D_800, "fx", Fn((V _arrowThis851, int _argc844, V ctx_850, V _a847, V _a848, V _a849, V[] _rest845) => {
V C_852 = default;
V BG_853 = default;
JsStrBuf art_854 = null;
V s_855 = default;
C_852 = Call(cam_15, V.Undef, ctx_850);
BG_853 = Arr(((V)("#3b5a8a")), ((V)("#5a3b7a")), ((V)("#2f6f6a")), ((V)("#7a4a3a")), ((V)("#3b5a8a")), ((V)("#25305a")), ((V)("#5a3b7a")), ((V)("#2a2a30")));
art_854 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"fms\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.14\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient></defs><rect x=\"", NumStr(((-W_796) / 2D)), "\" y=\"", NumStr(((-Dd_797) / 2D)), "\" width=\"", NumStr(W_796), "\" height=\"", NumStr(Dd_797), "\" fill=\"#1c1b21\"/>"));
{
V x_856 = default;
x_856 = ((V)((((-W_796) / 2D) + 4D)));
while (true) {
V x_856_it = x_856;
if (!(LeN(x_856_it, ((W_796 / 2D) - 4D)))) break;
InvokeC(Arr(((V)((((-Dd_797) / 2D) + 4.6))), ((V)(((Dd_797 / 2D) - 7.4)))), "forEach", ref _ic[64], Fn((V _arrowThis865, int _argc858, V z_864, V _a861, V _a862, V _a863, V[] _rest859) => {
return ((V)(art_854.S(string.Concat("<rect x=\"", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(x_856_it) - 1.8))))), "\" y=\"", ToStr(Call(f1_23, V.Undef, z_864)), "\" width=\"3.6\" height=\"2.8\" rx=\"0.7\" fill=\"#e8e2d4\"/>")).Str));
}, 1, "", true));
x_856 = x_856_it;
x_856 = Add(x_856, ((V)(7.25)));
}
}
Call(rep_25, V.Undef, ((V)(8D)), Fn((V _arrowThis873, int _argc866, V i_872, V _a869, V _a870, V _a871, V[] _rest867) => {
double x0_874 = 0;
double cx_875 = 0;
x0_874 = ((-114.5) + (ToNum(i_872) * 29D));
cx_875 = (x0_874 + 13D);
art_854.S(string.Concat("<rect x=\"", ToStr(Call(f1_23, V.Undef, ((V)(x0_874)))), "\" y=\"-20\" width=\"26\" height=\"40\" rx=\"1.2\" fill=\"", ToStr(GetK(BG_853, i_872)), "\"/><clipPath id=\"fmc", ToStr(i_872), "\"><rect x=\"", ToStr(Call(f1_23, V.Undef, ((V)(x0_874)))), "\" y=\"-20\" width=\"26\" height=\"40\" rx=\"1.2\"/></clipPath><g clip-path=\"url(#fmc", ToStr(i_872), ")\"><rect x=\"", ToStr(Call(f1_23, V.Undef, ((V)(x0_874)))), "\" y=\"10\" width=\"26\" height=\"10\" fill=\"#000000\" opacity=\"0.18\"/>", ToStr(Call(ico_801, V.Undef, i_872, ((V)(cx_875)))), "</g><rect x=\"", ToStr(Call(f1_23, V.Undef, ((V)(x0_874)))), "\" y=\"-20\" width=\"26\" height=\"40\" rx=\"1.2\" fill=\"none\" stroke=\"#0e0d12\" stroke-width=\"0.6\"/><rect x=\"", ToStr(Call(f1_23, V.Undef, ((V)((x0_874 + 0.6))))), "\" y=\"-19.4\" width=\"24.8\" height=\"38.8\" rx=\"0.8\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.15\" stroke-width=\"0.4\"/>"));
return default;
}, 1, "", true));
art_854.S(string.Concat("<rect x=\"", ToStr(Call(f1_23, V.Undef, ((V)((((-W_796) / 2D) + 0.7))))), "\" y=\"", ToStr(Call(f1_23, V.Undef, ((V)((((-Dd_797) / 2D) + 0.7))))), "\" width=\"", NumStr((W_796 - 1.4)), "\" height=\"", NumStr((Dd_797 - 1.4)), "\" rx=\"2.4\" fill=\"none\" stroke=\"#4a4a52\" stroke-width=\"1.2\"/>"));
art_854.S(string.Concat("<rect x=\"-150\" y=\"-40\" width=\"44\" height=\"80\" fill=\"url(#fms)\" transform=\"skewX(-25)\">", ToStr(Call(at_21, V.Undef, ((V)("translate")), ((V)("0 0;0 0;330 0")), ((V)(8D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.45;1\" additive=\"sum\"")))), "</rect>"));
s_855 = Add(Call(slab_51, V.Undef, C_852, P_799, ((V)(T_798)), ((V)("#2a2a30"))), Call(top_52, V.Undef, C_852, ((V)(T_798)), Call(face_53, V.Undef, ((V)("fm")), P_799, ((V)(art_854.Str)), ((V)(0.22)))));
return NewObj(3).Put("defs", DEF13_47).Put("front", s_855).Put("bb", InvokeC(C_852, "bb", ref _ic[65], ((V)(4D)))).V;
return default;
}, 1, "", true));
return D_800;
return default;
}, 1, "", true));
Set(N_12, "shag13", Fn((V _arrowThis883, int _argc876, V S_882, V _a879, V _a880, V _a881, V[] _rest877) => {
double W_884 = 0;
double Dd_885 = 0;
double RC_886 = 0;
double T_887 = 0;
V P_888 = default;
V PAL_889 = default;
V D_890 = default;
V inside_891 = default;
W_884 = 172D;
Dd_885 = 124D;
RC_886 = 20D;
T_887 = 4D;
P_888 = Call(rrP_49, V.Undef, ((V)(W_884)), ((V)(Dd_885)), ((V)(RC_886)));
PAL_889 = Arr(((V)("#3a3a42")), ((V)("#232328")), ((V)("#45454e")), ((V)("#1c1c20")), ((V)("#2e2e35")));
D_890 = Call(RUG_54, V.Undef, ((V)(180D)), ((V)(130D)));
inside_891 = Fn((V _arrowThis900, int _argc892, V x_898, V z_899, V _a896, V _a897, V[] _rest893) => {
double ax_901 = 0;
double az_902 = 0;
ax_901 = (System.Math.Abs(ToNum(x_898)) - ((W_884 / 2D) - RC_886));
az_902 = (System.Math.Abs(ToNum(z_899)) - ((Dd_885 / 2D) - RC_886));
return ((((System.Math.Abs(ToNum(x_898)) <= (W_884 / 2D)) && (System.Math.Abs(ToNum(z_899)) <= (Dd_885 / 2D))) && (((ax_901 <= 0D) || (az_902 <= 0D)) || (((ax_901 * ax_901) + (az_902 * az_902)) <= (RC_886 * RC_886)))) ? V.True : V.False);
return default;
}, 2, "", true);
Set(D_890, "fx", Fn((V _arrowThis910, int _argc903, V ctx_909, V _a906, V _a907, V _a908, V[] _rest904) => {
V C_911 = default;
V R_912 = default;
V tf_913 = default;
V tuft_914 = default;
V art_915 = default;
JsStrBuf fr_916 = null;
V per_917 = default;
V s_918 = default;
C_911 = Call(cam_15, V.Undef, ctx_909);
R_912 = Call(rng_19, V.Undef, ((V)("shag13")));
tf_913 = Arr();
{
double i_919 = 0;
i_919 = 0D;
while (true) {
if (!((i_919 < 640D))) break;
double x_921 = 0;
double z_922 = 0;
x_921 = ((ToNum(Call(R_912, V.Undef)) - 0.5) * W_884);
z_922 = ((ToNum(Call(R_912, V.Undef)) - 0.5) * Dd_885);
if (!(Truthy(Call(inside_891, V.Undef, ((V)(x_921)), ((V)(z_922)))))) {
goto _cont920;
}
InvokeC(tf_913, "push", ref _ic[66], Arr(((V)(x_921)), ((V)(z_922)), ((V)((2.6 + (ToNum(Call(R_912, V.Undef)) * 2D)))), ((V)(((PI_13 / 2D) + ((ToNum(Call(R_912, V.Undef)) - 0.5) * 1.8)))), GetIdx(PAL_889, ((double)(ToInt32((ToNum(Call(R_912, V.Undef)) * 5D)) | ToInt32(0D)))), Call(R_912, V.Undef)));
_cont920: ;
i_919++;
}
}
InvokeC(tf_913, "sort", ref _ic[67], Fn((V _arrowThis931, int _argc923, V a_929, V b_930, V _a927, V _a928, V[] _rest924) => {
return ((V)((ToNum(GetIdx(a_929, 1D)) - ToNum(GetIdx(b_930, 1D)))));
}, 2, "", true));
tuft_914 = Fn((V _arrowThis952, int _argc932, V _a934, V w_938, V _a936, V _a937, V[] _rest933) => {
V ex_953 = default;
V ez_954 = default;
V mx_955 = default;
V mz_956 = default;
V x_941 = default;
V z_943 = default;
V L_945 = default;
V a_947 = default;
V c_949 = default;
V h_951 = default;
{ V _t939 = ListOf(_a934);
{ V _t940 = GetIdx(_t939, 0D);
x_941 = _t940; }
{ V _t942 = GetIdx(_t939, 1D);
z_943 = _t942; }
{ V _t944 = GetIdx(_t939, 2D);
L_945 = _t944; }
{ V _t946 = GetIdx(_t939, 3D);
a_947 = _t946; }
{ V _t948 = GetIdx(_t939, 4D);
c_949 = _t948; }
{ V _t950 = GetIdx(_t939, 5D);
h_951 = _t950; }
}
ex_953 = Add(x_941, ((V)((ToNum(L_945) * FdLibm.Cos(ToNum(a_947))))));
ez_954 = Add(z_943, ((V)((ToNum(L_945) * FdLibm.Sin(ToNum(a_947))))));
mx_955 = Add(x_941, ((V)(((ToNum(L_945) * 0.5) * FdLibm.Cos((ToNum(a_947) - 0.5))))));
mz_956 = Add(z_943, ((V)(((ToNum(L_945) * 0.5) * FdLibm.Sin((ToNum(a_947) - 0.5))))));
return ((V)(string.Concat(string.Concat("<path d=\"M", ToStr(Call(f1_23, V.Undef, x_941)), " ", ToStr(Call(f1_23, V.Undef, z_943)), "Q", ToStr(Call(f1_23, V.Undef, mx_955)), " ", ToStr(Call(f1_23, V.Undef, mz_956)), " ", ToStr(Call(f1_23, V.Undef, ex_953)), " ", ToStr(Call(f1_23, V.Undef, ez_954)), "\" stroke=\"", ToStr(c_949), "\" stroke-width=\"", ToStr((w_938 is var _t957 && Truthy(_t957) ? _t957 : ((V)(1.6)))), "\" fill=\"none\" stroke-linecap=\"round\"/>"), (GtN(h_951, 0.7) ? string.Concat("<path d=\"M", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(x_941) - 0.3))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(z_943) - 0.3))))), "Q", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(mx_955) - 0.3))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(mz_956) - 0.3))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(ex_953) - 0.2))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(ez_954) - 0.2))))), "\" stroke=\"#5c5c66\" stroke-width=\"0.45\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.8\"/>") : ""))));
return default;
}, 2, "", true);
art_915 = ((V)(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(Call(dP_50, V.Undef, P_888)), "\" fill=\"#26262c\"/>")).V(InvokeC(InvokeC(tf_913, "map", ref _ic[68], Fn((V _arrowThis965, int _argc958, V q_964, V _a961, V _a962, V _a963, V[] _rest959) => {
return Call(tuft_914, V.Undef, q_964);
}, 1, "", true)), "join", ref _ic[69], ((V)("")))).End()));
fr_916 = new JsStrBuf("");
per_917 = Arr();
InvokeC(P_888, "forEach", ref _ic[72], Fn((V _arrowThis974, int _argc966, V a_972, V i_973, V _a970, V _a971, V[] _rest967) => {
V b_975 = default;
double L_976 = 0;
double n_977 = 0;
b_975 = GetIdx(P_888, (ToNum(Add(i_973, ((V)(1D)))) % ToNum(GetC(P_888, "length", ref _ic[70]))));
L_976 = Hypot((ToNum(GetIdx(b_975, 0D)) - ToNum(GetIdx(a_972, 0D))), (ToNum(GetIdx(b_975, 1D)) - ToNum(GetIdx(a_972, 1D))));
n_977 = Max(1D, Round((L_976 / 2.4)));
{
double k_978 = 0;
k_978 = 0D;
while (true) {
if (!((k_978 < n_977))) break;
InvokeC(per_917, "push", ref _ic[71], Arr(Add(GetIdx(a_972, 0D), ((V)((((ToNum(GetIdx(b_975, 0D)) - ToNum(GetIdx(a_972, 0D))) * k_978) / n_977)))), Add(GetIdx(a_972, 1D), ((V)((((ToNum(GetIdx(b_975, 1D)) - ToNum(GetIdx(a_972, 1D))) * k_978) / n_977))))));
k_978++;
}
}
return default;
}, 2, "", true));
InvokeC(per_917, "forEach", ref _ic[73], Fn((V _arrowThis991, int _argc980, V _a982, V _a983, V _a984, V _a985, V[] _rest981) => {
double a_992 = 0;
V x_988 = default;
V z_990 = default;
{ V _t986 = ListOf(_a982);
{ V _t987 = GetIdx(_t986, 0D);
x_988 = _t987; }
{ V _t989 = GetIdx(_t986, 1D);
z_990 = _t989; }
}
a_992 = (FdLibm.Atan2((ToNum(z_990) / Dd_885), (ToNum(x_988) / W_884)) + ((ToNum(Call(R_912, V.Undef)) - 0.5) * 0.9));
fr_916.V(Call(tuft_914, V.Undef, Arr(((V)((ToNum(x_988) - (FdLibm.Cos(a_992) * 1.2)))), ((V)((ToNum(z_990) - (FdLibm.Sin(a_992) * 1.2)))), ((V)((2.4 + (ToNum(Call(R_912, V.Undef)) * 2.2)))), ((V)(a_992)), GetIdx(PAL_889, ((double)(ToInt32((ToNum(Call(R_912, V.Undef)) * 5D)) | ToInt32(0D)))), Call(R_912, V.Undef)), ((V)(1.5))));
return default;
}, 1, "", true));
s_918 = Add(Add(Call(slab_51, V.Undef, C_911, P_888, ((V)(T_887)), ((V)("#1f1f24"))), Call(top_52, V.Undef, C_911, ((V)((T_887 * 0.45))), ((V)(fr_916.Str)))), Call(top_52, V.Undef, C_911, ((V)(T_887)), ((V)(JsStrBuf.Begin().V(Call(face_53, V.Undef, ((V)("sh")), P_888, art_915, ((V)(0.4)))).S(fr_916.Str).End()))));
return NewObj(3).Put("defs", DEF13_47).Put("front", s_918).Put("bb", InvokeC(C_911, "bb", ref _ic[74], ((V)(6D)))).V;
return default;
}, 1, "", true));
return D_890;
return default;
}, 1, "", true));
Set(N_12, "deco13", Fn((V _arrowThis1000, int _argc993, V S_999, V _a996, V _a997, V _a998, V[] _rest994) => {
double W_1001 = 0;
double Dd_1002 = 0;
double T_1003 = 0;
V P_1004 = default;
V D_1005 = default;
V G_1006 = default;
W_1001 = 196D;
Dd_1002 = 126D;
T_1003 = 1.8;
P_1004 = Call(rrP_49, V.Undef, ((V)(W_1001)), ((V)(Dd_1002)), ((V)(2D)));
D_1005 = Call(RUG_54, V.Undef, ((V)(200D)), ((V)(130D)));
G_1006 = Fn((V _arrowThis1016, int _argc1007, V st_1013, V fl_1014, V k_1015, V _a1012, V[] _rest1008) => {
V w_1017 = default;
JsStrBuf g_1018 = null;
w_1017 = Fn((V _arrowThis1026, int _argc1019, V x_1025, V _a1022, V _a1023, V _a1024, V[] _rest1020) => {
return Call(f1_23, V.Undef, ((V)((ToNum(x_1025) * ToNum((k_1015 is var _t1027 && Truthy(_t1027) ? _t1027 : ((V)(1D))))))));
}, 1, "", true);
g_1018 = new JsStrBuf(string.Concat("<g fill=\"none\" stroke=\"", ToStr(st_1013), "\" stroke-linejoin=\"miter\">"));
g_1018.S(string.Concat("<rect x=\"", NumStr((((-W_1001) / 2D) + 4.5)), "\" y=\"", NumStr((((-Dd_1002) / 2D) + 4.5)), "\" width=\"", NumStr((W_1001 - 9D)), "\" height=\"", NumStr((Dd_1002 - 9D)), "\" stroke-width=\"", ToStr(Call(w_1017, V.Undef, ((V)(3.2)))), "\"/><rect x=\"", NumStr((((-W_1001) / 2D) + 10D)), "\" y=\"", NumStr((((-Dd_1002) / 2D) + 10D)), "\" width=\"", NumStr((W_1001 - 20D)), "\" height=\"", NumStr((Dd_1002 - 20D)), "\" stroke-width=\"", ToStr(Call(w_1017, V.Undef, ((V)(0.9)))), "\"/><rect x=\"", NumStr((((-W_1001) / 2D) + 13D)), "\" y=\"", NumStr((((-Dd_1002) / 2D) + 13D)), "\" width=\"", NumStr((W_1001 - 26D)), "\" height=\"", NumStr((Dd_1002 - 26D)), "\" stroke-width=\"", ToStr(Call(w_1017, V.Undef, ((V)(0.5)))), "\"/>"));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _ic[75], Fn((V _arrowThis1039, int _argc1028, V _a1030, V _a1031, V _a1032, V _a1033, V[] _rest1029) => {
V sx_1036 = default;
V sz_1038 = default;
{ V _t1034 = ListOf(_a1030);
{ V _t1035 = GetIdx(_t1034, 0D);
sx_1036 = _t1035; }
{ V _t1037 = GetIdx(_t1034, 1D);
sz_1038 = _t1037; }
}
return ((V)(g_1018.S(string.Concat("<g transform=\"translate(", NumStr((ToNum(sx_1036) * ((W_1001 / 2D) - 13D))), " ", NumStr((ToNum(sz_1038) * ((Dd_1002 / 2D) - 13D))), ") scale(", NumStr((-ToNum(sx_1036))), " ", NumStr((-ToNum(sz_1038))), ")\"><path d=\"M0 18V0H18M4 13V8H8V4H13\" stroke-width=\"", ToStr(Call(w_1017, V.Undef, ((V)(1.2)))), "\"/><path d=\"M4 4h3v3h-3z\" fill=\"", ToStr(fl_1014), "\" stroke=\"none\"/></g>")).Str));
}, 1, "", true));
g_1018.S(string.Concat("<circle r=\"27\" stroke-width=\"", ToStr(Call(w_1017, V.Undef, ((V)(1.6)))), "\"/><circle r=\"23\" stroke-width=\"", ToStr(Call(w_1017, V.Undef, ((V)(0.6)))), "\"/>")).V(InvokeC(Call(rep_25, V.Undef, ((V)(24D)), Fn((V _arrowThis1047, int _argc1040, V i_1046, V _a1043, V _a1044, V _a1045, V[] _rest1041) => {
double a_1048 = 0;
double r1_1049 = 0;
a_1048 = ((ToNum(i_1046) * PI_13) / 12D);
r1_1049 = (NumTruthy((ToNum(i_1046) % 2D)) ? 18D : 22.4);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_23, V.Undef, ((V)((9D * FdLibm.Cos(a_1048)))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((9D * FdLibm.Sin(a_1048)))))), "L", ToStr(Call(f1_23, V.Undef, ((V)((r1_1049 * FdLibm.Cos(a_1048)))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((r1_1049 * FdLibm.Sin(a_1048)))))), "\" stroke-width=\"", ToStr(Call(w_1017, V.Undef, ((V)((NumTruthy((ToNum(i_1046) % 2D)) ? 0.6 : 1D))))), "\"/>")));
return default;
}, 1, "", true)), "join", ref _ic[76], ((V)("")))).S(string.Concat("<circle r=\"7.2\" fill=\"", ToStr(fl_1014), "\" stroke=\"none\"/>"));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[77], Fn((V _arrowThis1057, int _argc1050, V sx_1056, V _a1053, V _a1054, V _a1055, V[] _rest1051) => {
return Call(rep_25, V.Undef, ((V)(3D)), Fn((V _arrowThis1065, int _argc1058, V k_1064, V _a1061, V _a1062, V _a1063, V[] _rest1059) => {
return ((V)(g_1018.S(string.Concat("<path d=\"M", NumStr((ToNum(sx_1056) * (52D + (ToNum(k_1064) * 7D)))), " -20L", NumStr((ToNum(sx_1056) * (64D + (ToNum(k_1064) * 7D)))), " 0L", NumStr((ToNum(sx_1056) * (52D + (ToNum(k_1064) * 7D)))), " 20\" stroke-width=\"", ToStr(Call(w_1017, V.Undef, ((V)(1.4)))), "\"/>")).Str));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _ic[79], Fn((V _arrowThis1073, int _argc1066, V sz_1072, V _a1069, V _a1070, V _a1071, V[] _rest1067) => {
return ((V)(g_1018.S(string.Concat("<g transform=\"translate(0 ", NumStr((ToNum(sz_1072) * ((Dd_1002 / 2D) - 13D))), ") scale(1 ", ToStr(sz_1072), ")\"><path d=\"M-13 0A13 13 0 0 1 13 0M-8.5 0A8.5 8.5 0 0 1 8.5 0\" stroke-width=\"", ToStr(Call(w_1017, V.Undef, ((V)(1D)))), "\"/>", ToStr(InvokeC(Call(rep_25, V.Undef, ((V)(7D)), Fn((V _arrowThis1081, int _argc1074, V i_1080, V _a1077, V _a1078, V _a1079, V[] _rest1075) => {
double a_1082 = 0;
a_1082 = (PI_13 + ((ToNum(Add(i_1080, ((V)(0.5)))) * PI_13) / 7D));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_23, V.Undef, ((V)((3.4 * FdLibm.Cos(a_1082)))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((3.4 * FdLibm.Sin(a_1082)))))), "L", ToStr(Call(f1_23, V.Undef, ((V)((8D * FdLibm.Cos(a_1082)))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((8D * FdLibm.Sin(a_1082)))))), "\" stroke-width=\"", ToStr(Call(w_1017, V.Undef, ((V)(0.7)))), "\"/>")));
return default;
}, 1, "", true)), "join", ref _ic[78], ((V)("")))), "</g>")).Str));
}, 1, "", true));
return ((V)(string.Concat(g_1018.Str, "</g>")));
return default;
}, 3, "", true);
Set(D_1005, "fx", Fn((V _arrowThis1090, int _argc1083, V ctx_1089, V _a1086, V _a1087, V _a1088, V[] _rest1084) => {
V C_1091 = default;
V R_1092 = default;
JsStrBuf art_1093 = null;
V s_1094 = default;
C_1091 = Call(cam_15, V.Undef, ctx_1089);
R_1092 = Call(rng_19, V.Undef, ((V)("deco13")));
art_1093 = JsStrBuf.Local(string.Concat(string.Concat("<defs><linearGradient id=\"dgl\" gradientUnits=\"userSpaceOnUse\" x1=\"-60\" y1=\"-40\" x2=\"-20\" y2=\"40\"><stop offset=\"0\" stop-color=\"#fff6c8\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#fff6c8\" stop-opacity=\"0.95\"/><stop offset=\"1\" stop-color=\"#fff6c8\" stop-opacity=\"0\"/><animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"-120 0;-120 0;240 0\" keyTimes=\"0;0.35;1\" dur=\"5s\" repeatCount=\"indefinite\"/></linearGradient></defs>", ""), string.Concat("<rect x=\"", NumStr(((-W_1001) / 2D)), "\" y=\"", NumStr(((-Dd_1002) / 2D)), "\" width=\"", NumStr(W_1001), "\" height=\"", NumStr(Dd_1002), "\" fill=\"#8c1a2b\"/><rect x=\"", NumStr((((-W_1001) / 2D) + 13D)), "\" y=\"", NumStr((((-Dd_1002) / 2D) + 13D)), "\" width=\"", NumStr((W_1001 - 26D)), "\" height=\"", NumStr((Dd_1002 - 26D)), "\" fill=\"#7a1525\"/>")));
art_1093.S("<g filter=\"url(#r13b)\">").V(InvokeC(Call(rep_25, V.Undef, ((V)(12D)), Fn((V _arrowThis1102, int _argc1095, V i_1101, V _a1098, V _a1099, V _a1100, V[] _rest1096) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_23, V.Undef, ((V)(((ToNum(Call(R_1092, V.Undef)) - 0.5) * W_1001))))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, ((V)(((ToNum(Call(R_1092, V.Undef)) - 0.5) * Dd_1002))))), "\" rx=\"", ToStr(Call(f1_23, V.Undef, ((V)((10D + (ToNum(Call(R_1092, V.Undef)) * 14D)))))), "\" ry=\"", ToStr(Call(f1_23, V.Undef, ((V)((7D + (ToNum(Call(R_1092, V.Undef)) * 9D)))))), "\" fill=\"", (NumTruthy((ToNum(i_1101) % 2D)) ? "#a02436" : "#5e0f1b"), "\" opacity=\"0.35\"/>")));
}, 1, "", true)), "join", ref _ic[80], ((V)("")))).S("</g>");
art_1093.S(string.Concat("<circle r=\"7.2\" fill=\"#d9a441\"/><circle r=\"3.6\" fill=\"#8c1a2b\"/>", ""));
art_1093.S(string.Concat("<g transform=\"translate(0.5 0.7)\" opacity=\"0.7\" filter=\"url(#r13s)\">", ToStr(Call(G_1006, V.Undef, ((V)("#3e0912")), ((V)("#3e0912")))), "</g>")).V(Call(G_1006, V.Undef, ((V)("#d9a441")), ((V)("#d9a441")))).S(string.Concat("<g transform=\"translate(-0.25 -0.3)\" opacity=\"0.45\">", ToStr(Call(G_1006, V.Undef, ((V)("#ffe7a0")), ((V)("none")), ((V)(0.4)))), "</g>")).V(Call(G_1006, V.Undef, ((V)("url(#dgl)")), ((V)("url(#dgl)")))).S(string.Concat("<circle r=\"3.6\" fill=\"#8c1a2b\"/>", ""));
s_1094 = Add(Call(slab_51, V.Undef, C_1091, P_1004, ((V)(T_1003)), ((V)("#6e1220"))), Call(top_52, V.Undef, C_1091, ((V)(T_1003)), Call(face_53, V.Undef, ((V)("dc")), P_1004, ((V)(art_1093.Str)), ((V)(0.24)))));
return NewObj(3).Put("defs", DEF13_47).Put("front", s_1094).Put("bb", InvokeC(C_1091, "bb", ref _ic[81], ((V)(4D)))).V;
return default;
}, 1, "", true));
return D_1005;
return default;
}, 1, "", true));
Set(N_12, "cloud13", Fn((V _arrowThis1110, int _argc1103, V S_1109, V _a1106, V _a1107, V _a1108, V[] _rest1104) => {
double A_1111 = 0;
double B_1112 = 0;
double T_1113 = 0;
V cl_1114 = default;
V P_1115 = default;
V D_1116 = default;
V spk_1117 = default;
A_1111 = 92D;
B_1112 = 64D;
T_1113 = 3.2;
cl_1114 = Fn((V _arrowThis1125, int _argc1118, V k_1124, V _a1121, V _a1122, V _a1123, V[] _rest1119) => {
return Call(rep_25, V.Undef, ((V)(120D)), FnTup((V _arrowThis1133, int _argc1126, V i_1132, V _a1129, V _a1130, V _a1131, V[] _rest1127) => {
double t_1134 = 0;
double r_1135 = 0;
t_1134 = (((ToNum(i_1132) / 120D) * 2D) * PI_13);
r_1135 = ((0.88 + (0.12 * System.Math.Abs(FdLibm.Sin((4D * t_1134))))) * ToNum(k_1124));
return new Tup(((V)(((A_1111 * r_1135) * FdLibm.Cos(t_1134)))), ((V)(((B_1112 * r_1135) * FdLibm.Sin(t_1134)))));
return default;
}, 1, "", true));
}, 1, "", true);
P_1115 = Call(cl_1114, V.Undef, ((V)(1D)));
D_1116 = Call(RUG_54, V.Undef, ((V)(200D)), ((V)(140D)), NewObj(1).Put("round", ((V)(1D))).V);
spk_1117 = Fn((V _arrowThis1146, int _argc1136, V x_1142, V z_1143, V r_1144, V b_1145, V[] _rest1137) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_23, V.Undef, x_1142)), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(z_1143) - ToNum(r_1144)))))), "Q", ToStr(Call(f1_23, V.Undef, Add(x_1142, ((V)((ToNum(r_1144) * 0.18)))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(z_1143) - (ToNum(r_1144) * 0.18)))))), " ", ToStr(Call(f1_23, V.Undef, Add(x_1142, r_1144))), " ", ToStr(Call(f1_23, V.Undef, z_1143)), "Q", ToStr(Call(f1_23, V.Undef, Add(x_1142, ((V)((ToNum(r_1144) * 0.18)))))), " ", ToStr(Call(f1_23, V.Undef, Add(z_1143, ((V)((ToNum(r_1144) * 0.18)))))), " ", ToStr(Call(f1_23, V.Undef, x_1142)), " ", ToStr(Call(f1_23, V.Undef, Add(z_1143, r_1144))), "Q", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(x_1142) - (ToNum(r_1144) * 0.18)))))), " ", ToStr(Call(f1_23, V.Undef, Add(z_1143, ((V)((ToNum(r_1144) * 0.18)))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(x_1142) - ToNum(r_1144)))))), " ", ToStr(Call(f1_23, V.Undef, z_1143)), "Q", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(x_1142) - (ToNum(r_1144) * 0.18)))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(z_1143) - (ToNum(r_1144) * 0.18)))))), " ", ToStr(Call(f1_23, V.Undef, x_1142)), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(z_1143) - ToNum(r_1144)))))), "Z\" fill=\"#ffffff\">", ToStr(Call(an_20, V.Undef, ((V)("opacity")), ((V)("0.2;1;0.2")), ((V)(0.9)), b_1145)), "</path>")));
}, 4, "", true);
Set(D_1116, "fx", Fn((V _arrowThis1154, int _argc1147, V ctx_1153, V _a1150, V _a1151, V _a1152, V[] _rest1148) => {
V C_1155 = default;
JsStrBuf art_1156 = null;
V s_1157 = default;
C_1155 = Call(cam_15, V.Undef, ctx_1153);
art_1156 = new JsStrBuf(string.Concat(string.Concat("<defs><linearGradient id=\"csg\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f6efff\"/><stop offset=\"0.5\" stop-color=\"#e4eaff\"/><stop offset=\"1\" stop-color=\"#fbe4f1\"/></linearGradient>", ""), string.Concat("<linearGradient id=\"csh\" gradientUnits=\"userSpaceOnUse\" x1=\"-60\" y1=\"0\" x2=\"60\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffd6f0\" stop-opacity=\"0\"/><stop offset=\"0.35\" stop-color=\"#ffc8ea\" stop-opacity=\"0.55\"/><stop offset=\"0.65\" stop-color=\"#bfe8ff\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#bfe8ff\" stop-opacity=\"0\"/><animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"-150 0;150 0\" dur=\"7s\" repeatCount=\"indefinite\"/></linearGradient>", ""), string.Concat("<linearGradient id=\"csw\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0.5\"/></linearGradient></defs>", ""), string.Concat("<path d=\"", ToStr(Call(dP_50, V.Undef, P_1115)), "\" fill=\"url(#csg)\"/><rect x=\"-100\" y=\"-70\" width=\"200\" height=\"140\" fill=\"url(#csh)\"/>")));
InvokeC(Arr(((V)(0.76)), ((V)(0.52)), ((V)(0.28))), "forEach", ref _ic[82], Fn((V _arrowThis1165, int _argc1158, V k_1164, V _a1161, V _a1162, V _a1163, V[] _rest1159) => {
V d_1166 = default;
d_1166 = Call(dP_50, V.Undef, Call(cl_1114, V.Undef, k_1164));
art_1156.S(string.Concat("<path d=\"", ToStr(d_1166), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.7\" transform=\"translate(-0.5 -0.6)\"/><path d=\"", ToStr(d_1166), "\" fill=\"none\" stroke=\"#bfb0e2\" stroke-width=\"0.8\"/>"));
return default;
}, 1, "", true));
art_1156.S(string.Concat("<g>", ToStr(Call(at_21, V.Undef, ((V)("translate")), ((V)("-120 0;120 0")), ((V)(4.5)))), "<rect x=\"-16\" y=\"-70\" width=\"16\" height=\"140\" fill=\"url(#csw)\" transform=\"skewX(-12)\"/>")).V(InvokeC(InvokeC(Arr(Arr(((V)((-56D))), ((V)(2.4))), Arr(((V)((-38D))), ((V)(1.6))), Arr(((V)((-20D))), ((V)(2.8))), Arr(((V)((-2D))), ((V)(1.8))), Arr(((V)(16D)), ((V)(2.6))), Arr(((V)(34D)), ((V)(1.5))), Arr(((V)(52D)), ((V)(2.2)))), "map", ref _ic[83], Fn((V _arrowThis1179, int _argc1167, V _a1169, V i_1173, V _a1171, V _a1172, V[] _rest1168) => {
V z_1176 = default;
V r_1178 = default;
{ V _t1174 = ListOf(_a1169);
{ V _t1175 = GetIdx(_t1174, 0D);
z_1176 = _t1175; }
{ V _t1177 = GetIdx(_t1174, 1D);
r_1178 = _t1177; }
}
return Call(spk_1117, V.Undef, ((V)(((ToNum(z_1176) * 0.21) - 2D))), z_1176, r_1178, Call(n4_24, V.Undef, ((V)(((-ToNum(i_1173)) * 0.13)))));
}, 2, "", true)), "join", ref _ic[84], ((V)("")))).S("</g>");
s_1157 = Add(Call(slab_51, V.Undef, C_1155, P_1115, ((V)(T_1113)), ((V)("#d6cdea"))), Call(top_52, V.Undef, C_1155, ((V)(T_1113)), Call(face_53, V.Undef, ((V)("cl")), P_1115, ((V)(art_1156.Str)), ((V)(0.16)))));
return NewObj(3).Put("defs", DEF13_47).Put("front", s_1157).Put("bb", InvokeC(C_1155, "bb", ref _ic[85], ((V)(4D)))).V;
return default;
}, 1, "", true));
return D_1116;
return default;
}, 1, "", true));
Set(RD_8, "SET13", NewObj(10).Put("MOV-005", NewObj(3).Put("s3", V.Null).Put("f13", ((V)("conc"))).Put("note", ((V)("Bare grey concrete with saw-cut joints, a long crack with a chipped edge, an old oil stain and paint specks. A black cable and an orange extension cord snake across it, held down with strips of silver duct tape."))).V).Put("MOV-025", NewObj(2).Put("f13", ((V)("tile"))).Put("note", ((V)("Low-pile grey carpet squares laid with the pile turned every other way, a worn path down the middle, one bluer replacement tile and a corner that has started to curl up."))).V).Put("MOV-045", NewObj(3).Put("f13", ((V)("crim"))).Put("live", ((V)("Chasing aisle lights"))).Put("note", ((V)("Plush crimson cinema carpet with a gold diamond pattern. Two aisle strips run toward the screen, with little amber lights that chase forward like in a real theatre."))).V).Put("MOV-065", NewObj(3).Put("f13", ((V)("teak"))).Put("live", ((V)("Glowing guides"))).Put("note", ((V)("Long dark teak planks with soft grain and staggered joints, polished so the screen glow shows in them. Warm LED guide strips are set into both sides with a pulse of light running toward the screen, and the heated floor glows softly."))).V).Put("MOV-085", NewObj(3).Put("f13", ((V)("glass"))).Put("live", ((V)("Bass glow"))).Put("note", ((V)("Dark obsidian glass tiles with tiny stars underneath. Panels light up in waves of cyan, violet and pink with every bass hit."))).V).Put("MOV-020", NewObj(3).Put("spec", ((V)("rag13"))).Put("live", ((V)("Loose thread sways"))).Put("note", ((V)("An oval rag rug braided from strips of old fabric in red, mustard, denim, green, cream and plum. The edge is frayed, and one loose strand sticks out and sways."))).V).Put("MOV-040", NewObj(2).Put("spec", ((V)("film13"))).Put("note", ((V)("A long black nylon runner printed like a film strip: sprocket holes along both edges and eight frames telling a tiny story about a bouncing Squish, ending with THE END. A soft sheen slides across the nylon."))).V).Put("MOV-060", NewObj(2).Put("spec", ((V)("shag13"))).Put("note", ((V)("A thick charcoal shag rug with deep, floppy tufts that spill over the edges. It soaks up sound and light so the room stays dark and quiet."))).V).Put("MOV-080", NewObj(3).Put("spec", ((V)("deco13"))).Put("live", ((V)("Gold shimmer"))).Put("note", ((V)("A hand-tufted crimson rug with a carved gold Art Deco design: a sunburst medallion, stepped corners, fan motifs and chevrons. A soft shimmer runs across the gold."))).V).Put("MOV-100", NewObj(3).Put("spec", ((V)("cloud13"))).Put("live", ((V)("Self-cleaning sparkle"))).Put("note", ((V)("A cloud-shaped silk rug with quilted sound-soaking channels. Its pearly sheen shifts between pink and blue, and a sweep of sparkles keeps gliding across it to clean it."))).V).V);
edit12_55 = GetC(RD_8, "edit", ref _ic[86]);
Set(RD_8, "edit", Fn((V _arrowThis1187, int _argc1180, V rows_1186, V _a1183, V _a1184, V _a1185, V[] _rest1181) => {
return InvokeC(Call(edit12_55, V.Undef, rows_1186), "map", ref _ic[91], Fn((V _arrowThis1195, int _argc1188, V r_1194, V _a1191, V _a1192, V _a1193, V[] _rest1189) => {
return (Truthy(GetK(GetC(RD_8, "SET13", ref _ic[89]), GetC(r_1194, "id", ref _ic[90]))) ? Object_assign(NewObj(0).V, r_1194, GetK(GetC(RD_8, "SET13", ref _ic[87]), GetC(r_1194, "id", ref _ic[88]))) : r_1194);
}, 1, "", true));
}, 1, "", true));
Set(RD_8, "H13", NewObj(12).Put("px", px_30).Put("quad", quad_34).Put("lineUV", lineUV_35).Put("crv", crv_36).Put("fblot", fblot_39).Put("FL", FL_38).Put("slab", slab_51).Put("top", top_52).Put("face", face_53).Put("ellP", ellP_48).Put("rrP", rrP_49).Put("dP", dP_50).V);
Set(RD_8, "PLUS13", ((V)(1D)));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
