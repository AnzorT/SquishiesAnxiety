// reno-plus13.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus13_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        // wk (reno-plus13.js:15), called directly
        static double H84(double v_85) { return ((52D + (28D * v_85)) / 80D); }
        // gv (reno-plus13.js:16), called directly
        static double H110(double t_111) { return (t_111 * (0.7 + (0.3 * t_111))); }
        // ginv (reno-plus13.js:13), called directly
        static double H462(double v_450) { return (((-0.7) + System.Math.Sqrt((0.49 + (1.2 * Max(0D, v_450))))) / 0.6); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("#ffd34a", "");
_ic = NewIC(52);
_mc = NewMC(56);
_sh = new Shape[21];
_ln = new string[][] {
new string[] { "conc", "tile", "crim", "teak", "glass" },
new string[] { "w", "d", "flat", "noBlock", "build" },
new string[] { "round" },
new string[] { "defs", "front", "bb" },
new string[] { "defs", "front", "bb" },
new string[] { "defs", "front", "bb" },
new string[] { "defs", "front", "bb" },
new string[] { "round" },
new string[] { "defs", "front", "bb" },
new string[] { "s3", "f13", "note" },
new string[] { "f13", "note" },
new string[] { "f13", "live", "note" },
new string[] { "f13", "live", "note" },
new string[] { "f13", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec", "live", "note" },
new string[] { "MOV-005", "MOV-025", "MOV-045", "MOV-065", "MOV-085", "MOV-020", "MOV-040", "MOV-060", "MOV-080", "MOV-100" },
new string[] { "px", "quad", "lineUV", "crv", "fblot", "FL", "slab", "top", "face", "ellP", "rrP", "dP" }
};
Call(Named(boot_429 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic422 = _ic;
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
MC[] _mc82 = _mc;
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
}, 0, "", true)), "join", ref _mc82[0], ((V)(""))));
{
Tup p_83 = default;
p_83 = CallT(px_30, V.Undef, ((V)(0.72)), ((V)(0.3)));
s_64.S(string.Concat("<g filter=\"url(#fb1)\"><ellipse cx=\"", ToStr(Call(f1_23, V.Undef, p_83.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_83.Get(1))), "\" rx=\"", ToStr(Call(f1_23, V.Undef, ((V)((7.5 * H84(0.3)))))), "\" ry=\"2.8\" fill=\"#5c5950\" opacity=\"0.32\"/><ellipse cx=\"", ToStr(Call(f1_23, V.Undef, Add(p_83.Get(0), ((V)(2D))))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, Add(p_83.Get(1), ((V)(0.6))))), "\" rx=\"", ToStr(Call(f1_23, V.Undef, ((V)((3.6 * H84(0.3)))))), "\" ry=\"1.4\" fill=\"#4a473f\" opacity=\"0.3\"/></g>"));
}
J_65 = Fn((V _arrowThis93, int _argc86, V pts_92, V _a89, V _a90, V _a91, V[] _rest87) => {
return ((V)(string.Concat("<path d=\"", ToStr(Call(lineUV_35, V.Undef, pts_92)), "\" stroke=\"#d6d4cd\" stroke-width=\"0.3\" fill=\"none\" transform=\"translate(0.25 0.3)\"/><path d=\"", ToStr(Call(lineUV_35, V.Undef, pts_92)), "\" stroke=\"#7a7871\" stroke-width=\"0.4\" fill=\"none\"/>")));
}, 1, "", true);
Call(rep_25, V.Undef, ((V)(4D)), Fn((V _arrowThis101, int _argc94, V k_100, V _a97, V _a98, V _a99, V[] _rest95) => {
return ((V)(s_64.V(Call(J_65, V.Undef, Arr(Arr(((V)((ToNum(Add(k_100, ((V)(1D)))) / 5D))), ((V)(0D))), Arr(((V)((ToNum(Add(k_100, ((V)(1D)))) / 5D))), ((V)(1D)))))).Str));
}, 1, "", true));
InvokeC(Arr(((V)(1D)), ((V)(2D)), ((V)(3D))), "forEach", ref _mc82[1], Fn((V _arrowThis109, int _argc102, V k_108, V _a105, V _a106, V _a107, V[] _rest103) => {
return ((V)(s_64.V(Call(J_65, V.Undef, Arr(Arr(((V)(0D)), ((V)(H110((ToNum(k_108) / 4D))))), Arr(((V)(1D)), ((V)(H110((ToNum(k_108) / 4D)))))))).Str));
}, 1, "", true));
ck_66 = Arr(Arr(((V)(0.1)), ((V)(0.58))), Arr(((V)(0.16)), ((V)(0.63))), Arr(((V)(0.21)), ((V)(0.61))), Arr(((V)(0.26)), ((V)(0.7))), Arr(((V)(0.31)), ((V)(0.72))), Arr(((V)(0.33)), ((V)(0.82))), Arr(((V)(0.4)), ((V)(0.87))), Arr(((V)(0.45)), ((V)(1.02))));
br_67 = Arr(Arr(((V)(0.26)), ((V)(0.7))), Arr(((V)(0.21)), ((V)(0.79))), Arr(((V)(0.23)), ((V)(0.87))));
br2_68 = Arr(Arr(((V)(0.16)), ((V)(0.63))), Arr(((V)(0.14)), ((V)(0.7))));
s_64.S(string.Concat("<g fill=\"none\" stroke-linejoin=\"round\" stroke-linecap=\"round\"><path d=\"", ToStr(Call(lineUV_35, V.Undef, ck_66)), "\" stroke=\"#e2e0d9\" stroke-width=\"1\" transform=\"translate(0.35 0.4)\" opacity=\"0.8\"/><path d=\"", ToStr(Call(lineUV_35, V.Undef, ck_66)), "\" stroke=\"#54524c\" stroke-width=\"0.75\"/><path d=\"", ToStr(Call(lineUV_35, V.Undef, br_67)), "\" stroke=\"#54524c\" stroke-width=\"0.45\"/><path d=\"", ToStr(Call(lineUV_35, V.Undef, br2_68)), "\" stroke=\"#54524c\" stroke-width=\"0.35\"/></g>"));
s_64.S(string.Concat("<path d=\"", ToStr(Call(lineUV_35, V.Undef, Arr(Arr(((V)(0.3)), ((V)(0.73))), Arr(((V)(0.36)), ((V)(0.71))), Arr(((V)(0.375)), ((V)(0.77))), Arr(((V)(0.33)), ((V)(0.795)))))), "Z\" fill=\"#9a978e\" stroke=\"#6e6b64\" stroke-width=\"0.35\" stroke-linejoin=\"round\"/><path d=\"", ToStr(Call(lineUV_35, V.Undef, Arr(Arr(((V)(0.31)), ((V)(0.735))), Arr(((V)(0.355)), ((V)(0.72)))))), "\" stroke=\"#c9c7c0\" stroke-width=\"0.35\"/>"));
cab_69 = Fn((V _arrowThis121, int _argc112, V pts_118, V col_119, V w_120, V _a117, V[] _rest113) => {
V d_122 = default;
d_122 = Call(crv_36, V.Undef, pts_118);
return ((V)(string.Concat("<path d=\"", ToStr(d_122), "\" stroke=\"#000000\" stroke-opacity=\"0.28\" stroke-width=\"", ToStr(Add(w_120, ((V)(0.8)))), "\" fill=\"none\" stroke-linecap=\"round\" transform=\"translate(0.5 1)\" filter=\"url(#fb1)\"/><path d=\"", ToStr(d_122), "\" stroke=\"", ToStr(Call(shade_11, V.Undef, col_119, ((V)(0.6)))), "\" stroke-width=\"", ToStr(Add(w_120, ((V)(0.4)))), "\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"", ToStr(d_122), "\" stroke=\"", ToStr(col_119), "\" stroke-width=\"", ToStr(w_120), "\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"", ToStr(d_122), "\" stroke=\"#ffffff\" stroke-opacity=\"0.35\" stroke-width=\"", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(w_120) * 0.28))))), "\" fill=\"none\" transform=\"translate(-0.15 -0.35)\"/>")));
return default;
}, 3, "", true);
A_70 = Arr(Arr(((V)((-0.05))), ((V)(0.52))), Arr(((V)(0.15)), ((V)(0.48))), Arr(((V)(0.35)), ((V)(0.56))), Arr(((V)(0.55)), ((V)(0.5))), Arr(((V)(0.75)), ((V)(0.6))), Arr(((V)(1.05)), ((V)(0.55))));
B_71 = Arr(Arr(((V)((-0.05))), ((V)(0.7))), Arr(((V)(0.2)), ((V)(0.77))), Arr(((V)(0.45)), ((V)(0.7))), Arr(((V)(0.62)), ((V)(0.81))), Arr(((V)(0.85)), ((V)(0.74))), Arr(((V)(1.05)), ((V)(0.83))));
s_64.V(Add(Call(cab_69, V.Undef, A_70, ((V)("#2b2c31")), ((V)(0.8))), Call(cab_69, V.Undef, B_71, ((V)("#e2783a")), ((V)(0.95)))));
tape_72 = Fn((V _arrowThis132, int _argc123, V u_129, V v_130, V sk_131, V _a128, V[] _rest124) => {
MC[] _mc147 = _mc;
V Q_133 = default;
V d_134 = default;
Q_133 = Arr(Arr(((V)((ToNum(u_129) - 0.018))), ((V)((ToNum(v_130) - 0.042)))), Arr(Add(Add(u_129, ((V)(0.017))), sk_131), ((V)((ToNum(v_130) - 0.04)))), Arr(Add(Add(u_129, ((V)(0.02))), sk_131), Add(v_130, ((V)(0.042)))), Arr(((V)((ToNum(u_129) - 0.016))), Add(v_130, ((V)(0.045)))));
d_134 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Q_133, "map", ref _mc147[2], Fn((V _arrowThis146, int _argc135, V _a137, V _a138, V _a139, V _a140, V[] _rest136) => {
V a_143 = default;
V b_145 = default;
{ V _t141 = ListOf(_a137);
{ V _t142 = GetIdx(_t141, 0D);
a_143 = _t142; }
{ V _t144 = GetIdx(_t141, 1D);
b_145 = _t144; }
}
return Call(PP_31, V.Undef, a_143, b_145);
}, 1, "", true)), "join", ref _mc147[3], ((V)("L")))).S("Z").End()));
return ((V)(string.Concat("<path d=\"", ToStr(d_134), "\" fill=\"#000000\" opacity=\"0.25\" transform=\"translate(0.4 0.8)\" filter=\"url(#fb1)\"/><path d=\"", ToStr(d_134), "\" fill=\"#c2c6cb\" stroke=\"#868b92\" stroke-width=\"0.3\" stroke-linejoin=\"round\"/><path d=\"", ToStr(Call(lineUV_35, V.Undef, Arr(Arr(((V)((ToNum(u_129) - 0.012))), ((V)((ToNum(v_130) - 0.034)))), Arr(Add(Add(u_129, ((V)(0.012))), sk_131), ((V)((ToNum(v_130) - 0.032))))))), "\" stroke=\"#f1f3f5\" stroke-width=\"0.3\"/><path d=\"", ToStr(Call(lineUV_35, V.Undef, Arr(Arr(((V)((ToNum(u_129) - 0.006))), ((V)((ToNum(v_130) - 0.018)))), Arr(Add(u_129, ((V)(0.006))), Add(v_130, ((V)(0.02))))))), "\" stroke=\"#9a9fa6\" stroke-width=\"0.2\"/>")));
return default;
}, 3, "", true);
mid_73 = FnTup((V _arrowThis156, int _argc148, V P_154, V i_155, V _a152, V _a153, V[] _rest149) => {
return new Tup(((V)((ToNum(Add(GetI(GetK(P_154, i_155), 0), GetI(GetK(P_154, Add(i_155, ((V)(1D)))), 0))) / 2D))), ((V)((ToNum(Add(GetI(GetK(P_154, i_155), 1), GetI(GetK(P_154, Add(i_155, ((V)(1D)))), 1))) / 2D))));
}, 2, "", true);
InvokeC(Arr(Arr(A_70, ((V)(1D)), ((V)(0.006))), Arr(A_70, ((V)(3D)), ((V)((-0.004)))), Arr(B_71, ((V)(1D)), ((V)(0.004))), Arr(B_71, ((V)(3D)), ((V)((-0.006)))), Arr(B_71, ((V)(4D)), ((V)(0.005)))), "forEach", ref _mc82[4], Fn((V _arrowThis170, int _argc157, V _a159, V _a160, V _a161, V _a162, V[] _rest158) => {
Tup m_171 = default;
V P_165 = default;
V i_167 = default;
V sk_169 = default;
{ V _t163 = ListOf(_a159);
{ V _t164 = GetIdx(_t163, 0D);
P_165 = _t164; }
{ V _t166 = GetIdx(_t163, 1D);
i_167 = _t166; }
{ V _t168 = GetIdx(_t163, 2D);
sk_169 = _t168; }
}
m_171 = CallT(mid_73, V.Undef, P_165, i_167);
s_64.V(Call(tape_72, V.Undef, m_171.Get(0), m_171.Get(1), sk_169));
return default;
}, 1, "", true));
return Call(FL_38, V.Undef, ((V)(s_64.Str)));
return default;
}, 0, "fConc", false);
fTile_41 = Fn((V _self172, int _argc173, V _a175, V _a176, V _a177, V _a178, V[] _rest174) => {
double NU_179 = 0;
double NV_180 = 0;
V V_181 = default;
JsStrBuf s_182 = null;
JsStrBuf pile_183 = null;
JsStrBuf seam_184 = null;
double cu_185 = 0;
V cv_186 = default;
V a_187 = default;
V b_188 = default;
V c_189 = default;
V tp_190 = default;
V P_191 = default;
if (_self172.IsNullish) _self172 = GlobalV;
NU_179 = 14D;
NV_180 = 8D;
V_181 = Call(rep_25, V.Undef, ((V)((NV_180 + 1D))), Fn((V _arrowThis199, int _argc192, V k_198, V _a195, V _a196, V _a197, V[] _rest193) => {
return ((V)(H110((ToNum(k_198) / NV_180))));
}, 1, "", true));
s_182 = JsStrBuf.Local("<rect width=\"80\" height=\"56\" fill=\"#8a8f96\"/>");
pile_183 = new JsStrBuf("");
seam_184 = JsStrBuf.Local("");
{
double v_200 = 0;
v_200 = 0D;
while (true) {
if (!((v_200 < NV_180))) break;
{
V u_202 = default;
u_202 = ((V)(0D));
while (true) {
V u_202_it = u_202;
if (!(LtN(u_202_it, NU_179))) break;
double odd_204 = 0;
V col_205 = default;
V v0_206 = default;
V v1_207 = default;
odd_204 = (ToNum(Add(u_202_it, ((V)(v_200)))) % 2D);
col_205 = ((V)((((SEqN(u_202_it, 9D) && (v_200 == 2D)) || (SEqN(u_202_it, 3D) && (v_200 == 6D))) ? "#7d8997" : (NumTruthy(odd_204) ? "#83888f" : "#8f949b"))));
v0_206 = GetIdx(V_181, v_200);
v1_207 = GetIdx(V_181, (v_200 + 1D));
s_182.S(string.Concat("<path d=\"", ToStr(Call(quad_34, V.Undef, ((V)((ToNum(u_202_it) / NU_179))), v0_206, ((V)((ToNum(Add(u_202_it, ((V)(1D)))) / NU_179))), v1_207)), "\" fill=\"", ToStr(col_205), "\"/>"));
Call(rep_25, V.Undef, ((V)(3D)), Fn((V _arrowThis215, int _argc208, V k_214, V _a211, V _a212, V _a213, V[] _rest209) => {
pile_183.V((NumTruthy(odd_204) ? Call(lineUV_35, V.Undef, Arr(Arr(((V)((ToNum(u_202_it) / NU_179))), Add(v0_206, ((V)((((ToNum(v1_207) - ToNum(v0_206)) * ToNum(Add(k_214, ((V)(0.5))))) / 3D))))), Arr(((V)((ToNum(Add(u_202_it, ((V)(1D)))) / NU_179))), Add(v0_206, ((V)((((ToNum(v1_207) - ToNum(v0_206)) * ToNum(Add(k_214, ((V)(0.5))))) / 3D))))))) : Call(lineUV_35, V.Undef, Arr(Arr(((V)((ToNum(Add(u_202_it, ((V)((ToNum(Add(k_214, ((V)(0.5)))) / 3D))))) / NU_179))), v0_206), Arr(((V)((ToNum(Add(u_202_it, ((V)((ToNum(Add(k_214, ((V)(0.5)))) / 3D))))) / NU_179))), v1_207)))));
return default;
}, 1, "", true));
u_202 = u_202_it;
PostInc(ref u_202, 1D);
}
}
v_200++;
}
}
s_182.S(string.Concat("<path d=\"", pile_183.Str, "\" stroke=\"#000000\" stroke-opacity=\"0.07\" stroke-width=\"0.3\" fill=\"none\"/>")).V(Call(fblot_39, V.Undef, ((V)("ct")), ((V)(18D)), Arr(((V)("#9ca1a8")), ((V)("#777c83"))), ((V)(0.4)), ((V)(9D))));
s_182.S(string.Concat("<path d=\"", ToStr(Call(quad_34, V.Undef, ((V)(0.38)), ((V)(0D)), ((V)(0.62)), ((V)(1D)))), "\" fill=\"#a5aab0\" opacity=\"0.35\" filter=\"url(#fb3)\"/>"));
{
Tup p_216 = default;
p_216 = CallT(px_30, V.Undef, ((V)(0.78)), ((V)(0.66)));
s_182.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_23, V.Undef, p_216.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_216.Get(1))), "\" rx=\"", ToStr(Call(f1_23, V.Undef, ((V)((3D * H84(0.66)))))), "\" ry=\"1.6\" fill=\"#6a6258\" opacity=\"0.28\" filter=\"url(#fb1)\"/>"));
}
{
double u_217 = 0;
u_217 = 1D;
while (true) {
if (!((u_217 < NU_179))) break;
seam_184.V(Call(lineUV_35, V.Undef, Arr(Arr(((V)((u_217 / NU_179))), ((V)(0D))), Arr(((V)((u_217 / NU_179))), ((V)(1D))))));
u_217++;
}
}
{
double v_219 = 0;
v_219 = 1D;
while (true) {
if (!((v_219 < NV_180))) break;
seam_184.V(Call(lineUV_35, V.Undef, Arr(Arr(((V)(0D)), GetIdx(V_181, v_219)), Arr(((V)(1D)), GetIdx(V_181, v_219)))));
v_219++;
}
}
s_182.S(string.Concat("<path d=\"", seam_184.Str, "\" stroke=\"#a9aeb4\" stroke-width=\"0.25\" fill=\"none\" transform=\"translate(0.2 0.25)\"/><path d=\"", seam_184.Str, "\" stroke=\"#5c6168\" stroke-width=\"0.32\" fill=\"none\"/>"));
cu_185 = (5D / 14D);
cv_186 = GetI(V_181, 6);
a_187 = Call(px_30, V.Undef, ((V)(cu_185)), ((V)((ToNum(cv_186) - 0.04))));
b_188 = Call(px_30, V.Undef, ((V)((cu_185 - 0.024))), cv_186);
c_189 = Call(px_30, V.Undef, ((V)(cu_185)), cv_186);
tp_190 = Arr(((V)(((ToNum(Add(GetI(a_187, 0), GetI(b_188, 0))) / 2D) - 0.6))), ((V)(((ToNum(Add(GetI(a_187, 1), GetI(b_188, 1))) / 2D) - 0.9))));
P_191 = Fn((V _arrowThis228, int _argc221, V q_227, V _a224, V _a225, V _a226, V[] _rest222) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(q_227, 0))).S(" ").V(Call(f1_23, V.Undef, GetI(q_227, 1))).End()));
}, 1, "", true);
s_182.S(string.Concat("<path d=\"M", ToStr(Call(P_191, V.Undef, a_187)), "L", ToStr(Call(P_191, V.Undef, c_189)), "L", ToStr(Call(P_191, V.Undef, b_188)), "Z\" fill=\"#3e4146\"/><path d=\"M", ToStr(Call(P_191, V.Undef, a_187)), "L", ToStr(Call(P_191, V.Undef, tp_190)), "L", ToStr(Call(P_191, V.Undef, b_188)), "Z\" fill=\"#000000\" opacity=\"0.3\" transform=\"translate(0.5 1)\" filter=\"url(#fb1)\"/><path d=\"M", ToStr(Call(P_191, V.Undef, a_187)), "Q", ToStr(Call(f1_23, V.Undef, Add(GetI(tp_190, 0), ((V)(1.4))))), " ", ToStr(Call(f1_23, V.Undef, Add(GetI(tp_190, 1), ((V)(0.4))))), " ", ToStr(Call(P_191, V.Undef, tp_190)), "Q", ToStr(Call(f1_23, V.Undef, Add(GetI(tp_190, 0), ((V)(0.4))))), " ", ToStr(Call(f1_23, V.Undef, Add(GetI(tp_190, 1), ((V)(1.6))))), " ", ToStr(Call(P_191, V.Undef, b_188)), "Z\" fill=\"#a4a9af\" stroke=\"#5c6168\" stroke-width=\"0.3\" stroke-linejoin=\"round\"/>"));
return Call(FL_38, V.Undef, ((V)(s_182.Str)));
return default;
}, 0, "fTile", false);
fCrim_42 = Fn((V _self229, int _argc230, V _a232, V _a233, V _a234, V _a235, V[] _rest231) => {
MC[] _mc243 = _mc;
JsStrBuf s_236 = null;
JsStrBuf lat_237 = null;
JsStrBuf dots_238 = null;
double a_239 = 0;
V CS_240 = default;
if (_self229.IsNullish) _self229 = GlobalV;
s_236 = new JsStrBuf(JsStrBuf.Begin().S("<rect width=\"80\" height=\"56\" fill=\"#9a1d2c\"/>").V(Call(fblot_39, V.Undef, ((V)("crim")), ((V)(24D)), Arr(((V)("#b02a3c")), ((V)("#7e1626"))), ((V)(0.5)), ((V)(8D)))).End());
lat_237 = new JsStrBuf("");
dots_238 = new JsStrBuf("");
a_239 = 0.5;
CS_240 = Arr();
{
double c_241 = 0;
c_241 = (-0.56);
while (true) {
if (!((c_241 <= 1.06))) break;
PushC(CS_240, ref _mc243[5], ((V)(c_241)));
c_241 = (c_241 + (1D / 16D));
}
}
InvokeC(CS_240, "forEach", ref _mc243[6], Fn((V _arrowThis251, int _argc244, V c_250, V _a247, V _a248, V _a249, V[] _rest245) => {
lat_237.V(Add(Call(lineUV_35, V.Undef, Arr(Arr(c_250, ((V)(0D))), Arr(Add(c_250, ((V)(a_239))), ((V)(1D))))), Call(lineUV_35, V.Undef, Arr(Arr(Add(c_250, ((V)(a_239))), ((V)(0D))), Arr(c_250, ((V)(1D)))))));
return default;
}, 1, "", true));
InvokeC(CS_240, "forEach", ref _mc243[8], Fn((V _arrowThis259, int _argc252, V c1_258, V _a255, V _a256, V _a257, V[] _rest253) => {
MC[] _mc272 = _mc;
return InvokeC(CS_240, "forEach", ref _mc272[7], Fn((V _arrowThis267, int _argc260, V c2_266, V _a263, V _a264, V _a265, V[] _rest261) => {
double v_268 = 0;
V u_269 = default;
Tup p_270 = default;
double z_271 = 0;
v_268 = ((ToNum(Add(c2_266, ((V)(a_239)))) - ToNum(c1_258)) / (2D * a_239));
u_269 = Add(c1_258, ((V)((a_239 * v_268))));
if (((((v_268 < 0D) || (v_268 > 1D)) || LtN(u_269, (-0.03))) || GtN(u_269, 1.03))) {
return default;
}
p_270 = CallT(px_30, V.Undef, u_269, ((V)(v_268)));
z_271 = (0.55 * H84(v_268));
dots_238.S(string.Concat("<path d=\"M", ToStr(Call(f1_23, V.Undef, p_270.Get(0))), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(p_270.Get(1)) - (z_271 * 0.62)))))), "L", ToStr(Call(f1_23, V.Undef, Add(p_270.Get(0), ((V)(z_271))))), " ", ToStr(Call(f1_23, V.Undef, p_270.Get(1))), "L", ToStr(Call(f1_23, V.Undef, p_270.Get(0))), " ", ToStr(Call(f1_23, V.Undef, Add(p_270.Get(1), ((V)((z_271 * 0.62)))))), "L", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(p_270.Get(0)) - z_271))))), " ", ToStr(Call(f1_23, V.Undef, p_270.Get(1))), "Z\"/>"));
return default;
}, 1, "", true));
}, 1, "", true));
s_236.S(string.Concat("<path d=\"", lat_237.Str, "\" stroke=\"#e8b850\" stroke-opacity=\"0.2\" stroke-width=\"0.25\" fill=\"none\"/><g fill=\"#efc25a\" opacity=\"0.6\">", dots_238.Str, "</g>"));
InvokeC(Arr(((V)(0.2)), ((V)(0.8))), "forEach", ref _mc243[10], Fn((V _arrowThis280, int _argc273, V u_279, V _a276, V _a277, V _a278, V[] _rest274) => {
MC[] _mc294 = _mc;
V ln_281 = default;
ln_281 = Call(lineUV_35, V.Undef, Arr(Arr(u_279, ((V)(1D))), Arr(u_279, ((V)(0D)))));
s_236.S(string.Concat("<path d=\"", ToStr(ln_281), "\" stroke=\"#ffb347\" stroke-width=\"3\" opacity=\"0.3\" filter=\"url(#fb2)\"/><path d=\"", ToStr(Call(quad_34, V.Undef, ((V)((ToNum(u_279) - 0.011))), ((V)(0D)), Add(u_279, ((V)(0.011))), ((V)(1D)))), "\" fill=\"#241a1e\" stroke=\"#c9a24a\" stroke-width=\"0.25\"/>"));
s_236.V(InvokeC(Call(rep_25, V.Undef, ((V)(26D)), Fn((V _arrowThis289, int _argc282, V i_288, V _a285, V _a286, V _a287, V[] _rest283) => {
double v_290 = 0;
Tup p_291 = default;
double r_292 = 0;
V b_293 = default;
v_290 = H110((ToNum(Add(i_288, ((V)(0.5)))) / 26D));
p_291 = CallT(px_30, V.Undef, u_279, ((V)(v_290)));
r_292 = ((0.3 * H84(v_290)) + 0.1);
b_293 = Call(n4_24, V.Undef, ((V)(((-(ToNum(i_288) / 26D)) * 1.8))));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_23, V.Undef, p_291.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_291.Get(1))), "\" r=\"", ToStr(Call(f1_23, V.Undef, ((V)((r_292 * 3.2))))), "\" fill=\"#ffb347\" opacity=\"0.05\" filter=\"url(#fb1)\">", ToStr(Call(an_20, V.Undef, ((V)("opacity")), ((V)("0.05;0.45;0.05")), ((V)(1.8)), b_293)), "</circle><circle cx=\"", ToStr(Call(f1_23, V.Undef, p_291.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_291.Get(1))), "\" r=\"", ToStr(Call(f1_23, V.Undef, ((V)(r_292)))), "\" fill=\"#ffe0a0\" opacity=\"0.35\">", ToStr(Call(an_20, V.Undef, ((V)("opacity")), ((V)("0.35;1;0.35")), ((V)(1.8)), b_293)), "</circle>")));
return default;
}, 1, "", true)), "join", ref _mc294[9], ((V)(""))));
return default;
}, 1, "", true));
return Call(FL_38, V.Undef, ((V)(s_236.Str)));
return default;
}, 0, "fCrim", false);
fTeak_43 = Fn((V _self295, int _argc296, V _a298, V _a299, V _a300, V _a301, V[] _rest297) => {
MC[] _mc313 = _mc;
double NP_302 = 0;
V R_303 = default;
V PC_304 = default;
JsStrBuf s_305 = null;
JsStrBuf lines_306 = null;
if (_self295.IsNullish) _self295 = GlobalV;
NP_302 = 26D;
R_303 = Call(rng_19, V.Undef, ((V)("teak13")));
PC_304 = Arr(((V)("#5e3722")), ((V)("#683d24")), ((V)("#52311e")), ((V)("#6f4227")), ((V)("#5a3421")));
s_305 = new JsStrBuf("<defs><radialGradient id=\"tkh\" cx=\"50%\" cy=\"72%\" r=\"60%\"><stop offset=\"0\" stop-color=\"#ff9a3a\" stop-opacity=\"0.24\"/><stop offset=\"1\" stop-color=\"#ff9a3a\" stop-opacity=\"0\"/></radialGradient></defs><rect width=\"80\" height=\"56\" fill=\"#4e2e1b\"/>");
lines_306 = JsStrBuf.Local("");
{
double i_307 = 0;
i_307 = 0D;
while (true) {
if (!((i_307 < NP_302))) break;
double u0_309 = 0;
double u1_310 = 0;
V cuts_311 = default;
double cv_312 = 0;
u0_309 = (i_307 / NP_302);
u1_310 = ((i_307 + 1D) / NP_302);
cuts_311 = Arr(((V)(0D)));
cv_312 = (ToNum(Call(R_303, V.Undef)) * 0.25);
while ((cv_312 < 0.94)) {
PushC(cuts_311, ref _mc313[11], ((V)(H110(cv_312))));
cv_312 = (cv_312 + (0.2 + (ToNum(Call(R_303, V.Undef)) * 0.16)));
}
PushC(cuts_311, ref _mc313[12], ((V)(1D)));
{
double j_314 = 0;
j_314 = 0D;
while (true) {
if (!((j_314 < (ToNum(GetLen(cuts_311)) - 1D)))) break;
s_305.S(string.Concat("<path d=\"", ToStr(Call(quad_34, V.Undef, ((V)(u0_309)), GetIdx(cuts_311, j_314), ((V)(u1_310)), GetIdx(cuts_311, (j_314 + 1D)))), "\" fill=\"", ToStr(Call(shade_11, V.Undef, GetIdx(PC_304, (((i_307 * 2D) + j_314) % 5D)), ((V)((0.92 + (ToNum(Call(R_303, V.Undef)) * 0.16)))))), "\"/>"));
if (NumTruthy(j_314)) {
lines_306.S(string.Concat("<path d=\"", ToStr(Call(lineUV_35, V.Undef, Arr(Arr(((V)(u0_309)), GetIdx(cuts_311, j_314)), Arr(((V)(u1_310)), GetIdx(cuts_311, j_314))))), "\" stroke=\"#2a160b\" stroke-width=\"0.3\"/>"));
}
j_314++;
}
}
{
double ub_316 = 0;
double ph_317 = 0;
V pts_318 = default;
ub_316 = (u0_309 + ((0.5 + ((ToNum(Call(R_303, V.Undef)) - 0.5) * 0.3)) / NP_302));
ph_317 = (ToNum(Call(R_303, V.Undef)) * 6D);
pts_318 = Call(rep_25, V.Undef, ((V)(9D)), FnTup((V _arrowThis326, int _argc319, V j_325, V _a322, V _a323, V _a324, V[] _rest320) => {
return new Tup(((V)((ub_316 + (0.003 * FdLibm.Sin(((ToNum(j_325) * 1.3) + ph_317)))))), ((V)((ToNum(j_325) / 8D))));
}, 1, "", true));
s_305.S(string.Concat("<path d=\"", ToStr(Call(crv_36, V.Undef, pts_318)), "\" stroke=\"#2c170b\" stroke-opacity=\"0.24\" stroke-width=\"0.22\" fill=\"none\"/><path d=\"", ToStr(Call(crv_36, V.Undef, InvokeC(pts_318, "map", ref _mc313[13], FnTup((V _arrowThis338, int _argc327, V _a329, V _a330, V _a331, V _a332, V[] _rest328) => {
V x_335 = default;
V y_337 = default;
{ V _t333 = ListOf(_a329);
{ V _t334 = GetIdx(_t333, 0D);
x_335 = _t334; }
{ V _t336 = GetIdx(_t333, 1D);
y_337 = _t336; }
}
return new Tup(Add(x_335, ((V)(0.004))), y_337);
}, 1, "", true)))), "\" stroke=\"#c88a58\" stroke-opacity=\"0.16\" stroke-width=\"0.25\" fill=\"none\"/>"));
}
lines_306.S(string.Concat("<path d=\"", ToStr(Call(lineUV_35, V.Undef, Arr(Arr(((V)(u0_309)), ((V)(0D))), Arr(((V)(u0_309)), ((V)(1D)))))), "\" stroke=\"#231208\" stroke-width=\"0.32\"/>"));
i_307++;
}
}
s_305.V(Call(fblot_39, V.Undef, ((V)("teak")), ((V)(16D)), Arr(((V)("#80502f")), ((V)("#3a2112"))), ((V)(0.3)), ((V)(8D)))).S(lines_306.Str);
s_305.S(string.Concat("<g filter=\"url(#fb3)\"><ellipse cx=\"40\" cy=\"9\" rx=\"17\" ry=\"3.2\" fill=\"#ffe9c8\" opacity=\"0.22\"/><path d=\"", ToStr(Call(quad_34, V.Undef, ((V)(0.42)), ((V)(0.05)), ((V)(0.58)), ((V)(0.55)))), "\" fill=\"#ffe6c0\" opacity=\"0.08\"/></g>"));
s_305.S(string.Concat("<path d=\"", ToStr(TR_28), "\" fill=\"url(#tkh)\">", ToStr(Call(an_20, V.Undef, ((V)("opacity")), ((V)("0.55;1;0.55")), ((V)(6D)), ((V)(0D)), Call(SPL_22, V.Undef, ((V)(2D))))), "</path>"));
InvokeC(Arr(((V)(0.07)), ((V)(0.93))), "forEach", ref _mc313[14], Fn((V _arrowThis347, int _argc339, V u_345, V i_346, V _a343, V _a344, V[] _rest340) => {
V ln_348 = default;
ln_348 = Call(lineUV_35, V.Undef, Arr(Arr(u_345, ((V)(1D))), Arr(u_345, ((V)(0D)))));
s_305.S(string.Concat("<path d=\"", ToStr(Call(quad_34, V.Undef, ((V)((ToNum(u_345) - 0.008))), ((V)(0D)), Add(u_345, ((V)(0.008))), ((V)(1D)))), "\" fill=\"#160b05\"/><path d=\"", ToStr(ln_348), "\" stroke=\"#ffcf7a\" stroke-width=\"3\" opacity=\"0.45\" filter=\"url(#fb2)\">", ToStr(Call(an_20, V.Undef, ((V)("opacity")), ((V)("0.35;0.65;0.35")), ((V)(4D)), ((V)(((-ToNum(i_346)) * 2D))), Call(SPL_22, V.Undef, ((V)(2D))))), "</path><path d=\"", ToStr(ln_348), "\" stroke=\"#ffe7b8\" stroke-width=\"0.55\"/>")).S(string.Concat("<path d=\"", ToStr(ln_348), "\" stroke=\"#ffffff\" stroke-width=\"1.1\" stroke-linecap=\"round\" stroke-dasharray=\"5 66\" opacity=\"0.9\"><animate attributeName=\"stroke-dashoffset\" values=\"0;-71\" dur=\"3s\" begin=\"", NumStr(((-ToNum(i_346)) * 1.5)), "s\" repeatCount=\"indefinite\"/></path>"));
return default;
}, 2, "", true));
return Call(FL_38, V.Undef, ((V)(s_305.Str)), ((V)(1D)));
return default;
}, 0, "fTeak", false);
fGlass_44 = Fn((V _self349, int _argc350, V _a352, V _a353, V _a354, V _a355, V[] _rest351) => {
MC[] _mc381 = _mc;
double NU_356 = 0;
double NV_357 = 0;
V V_358 = default;
V R_359 = default;
V CL_360 = default;
double m_361 = 0;
JsStrBuf s_362 = null;
JsStrBuf seam_363 = null;
if (_self349.IsNullish) _self349 = GlobalV;
NU_356 = 12D;
NV_357 = 7D;
V_358 = Call(rep_25, V.Undef, ((V)((NV_357 + 1D))), Fn((V _arrowThis371, int _argc364, V k_370, V _a367, V _a368, V _a369, V[] _rest365) => {
return ((V)(H110((ToNum(k_370) / NV_357))));
}, 1, "", true));
R_359 = Call(rng_19, V.Undef, ((V)("hg13")));
CL_360 = Arr(((V)("#00d8ff")), ((V)("#8a2cff")), ((V)("#ff1f9a")));
m_361 = 0.005;
s_362 = new JsStrBuf("<defs><linearGradient id=\"hgt\" x1=\"0\" y1=\"0\" x2=\"0.4\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2a1470\"/><stop offset=\"1\" stop-color=\"#120838\"/></linearGradient><linearGradient id=\"hgs\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.16\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient></defs><rect width=\"80\" height=\"56\" fill=\"#0e0b1e\"/>");
seam_363 = JsStrBuf.Local("");
s_362.V(InvokeC(Call(rep_25, V.Undef, ((V)(46D)), Fn((V _arrowThis379, int _argc372, V i_378, V _a375, V _a376, V _a377, V[] _rest373) => {
Tup p_380 = default;
p_380 = CallT(px_30, V.Undef, Call(R_359, V.Undef), Call(R_359, V.Undef));
return ((V)(string.Concat("<circle cx=\"", ToStr(Call(f1_23, V.Undef, p_380.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_380.Get(1))), "\" r=\"", ToStr(Call(f1_23, V.Undef, ((V)((0.18 + (ToNum(Call(R_359, V.Undef)) * 0.22)))))), "\" fill=\"", (NumTruthy((ToNum(i_378) % 3D)) ? "#fff4dc" : "#cfe6ff"), "\" opacity=\"0.4\">", ToStr(Call(an_20, V.Undef, ((V)("opacity")), ((V)("0.15;0.95;0.15")), Call(n4_24, V.Undef, ((V)((1.8 + (ToNum(Call(R_359, V.Undef)) * 2.6))))), Call(n4_24, V.Undef, ((V)(((-ToNum(Call(R_359, V.Undef))) * 3D)))))), "</circle>")));
return default;
}, 1, "", true)), "join", ref _mc381[15], ((V)(""))));
{
double v_382 = 0;
v_382 = 0D;
while (true) {
if (!((v_382 < NV_357))) break;
{
double u_384 = 0;
u_384 = 0D;
while (true) {
if (!((u_384 < NU_356))) break;
double u0_386 = 0;
double u1_387 = 0;
V v0_388 = default;
double v1_389 = 0;
V q_390 = default;
double d_391 = 0;
u0_386 = ((u_384 / NU_356) + m_361);
u1_387 = (((u_384 + 1D) / NU_356) - m_361);
v0_388 = Add(GetIdx(V_358, v_382), ((V)((m_361 * 1.4))));
v1_389 = (ToNum(GetIdx(V_358, (v_382 + 1D))) - (m_361 * 1.4));
q_390 = Call(quad_34, V.Undef, ((V)(u0_386)), v0_388, ((V)(u1_387)), ((V)(v1_389)));
d_391 = (Hypot((u_384 - 5.5), ((v_382 - 3D) * 1.6)) * 0.45);
s_362.S(string.Concat("<path d=\"", ToStr(q_390), "\" fill=\"url(#hgt)\"/><path d=\"", ToStr(q_390), "\" fill=\"", ToStr(GetIdx(CL_360, ((u_384 + v_382) % 3D))), "\" opacity=\"0.55\"><animate attributeName=\"opacity\" values=\"0.55;1;0.75;0.55\" keyTimes=\"0;0.1;0.4;1\" dur=\"2.4s\" begin=\"", ToStr(Call(n4_24, V.Undef, ((V)(((d_391 * 0.22) - 2.4))))), "s\" repeatCount=\"indefinite\"/></path>")).S(string.Concat("<path d=\"", ToStr(Call(lineUV_35, V.Undef, Arr(Arr(((V)(u0_386)), ((V)(v1_389))), Arr(((V)(u0_386)), v0_388), Arr(((V)(u1_387)), v0_388)))), "\" stroke=\"#b49cff\" stroke-opacity=\"0.75\" stroke-width=\"0.22\" fill=\"none\"/>"));
u_384++;
}
}
v_382++;
}
}
{
double u_392 = 0;
u_392 = 1D;
while (true) {
if (!((u_392 < NU_356))) break;
seam_363.V(Call(lineUV_35, V.Undef, Arr(Arr(((V)((u_392 / NU_356))), ((V)(0D))), Arr(((V)((u_392 / NU_356))), ((V)(1D))))));
u_392++;
}
}
{
double v_394 = 0;
v_394 = 1D;
while (true) {
if (!((v_394 < NV_357))) break;
seam_363.V(Call(lineUV_35, V.Undef, Arr(Arr(((V)(0D)), GetIdx(V_358, v_394)), Arr(((V)(1D)), GetIdx(V_358, v_394)))));
v_394++;
}
}
s_362.S(string.Concat("<path d=\"", seam_363.Str, "\" stroke=\"#6a3cff\" stroke-width=\"0.9\" fill=\"none\" opacity=\"0.5\" filter=\"url(#fb1)\">", ToStr(Call(an_20, V.Undef, ((V)("opacity")), ((V)("0.3;0.8;0.3")), ((V)(1.2)))), "</path><path d=\"", seam_363.Str, "\" stroke=\"#8f6bff\" stroke-opacity=\"0.9\" stroke-width=\"0.24\" fill=\"none\"/>"));
InvokeC(Arr(), "forEach", ref _mc381[17], Fn((V _arrowThis409, int _argc396, V _a398, V _a399, V _a400, V _a401, V[] _rest397) => {
MC[] _mc421 = _mc;
Tup p_410 = default;
double RR_411 = 0;
V u_404 = default;
V v_406 = default;
V b_408 = default;
{ V _t402 = ListOf(_a398);
{ V _t403 = GetIdx(_t402, 0D);
u_404 = _t403; }
{ V _t405 = GetIdx(_t402, 1D);
v_406 = _t405; }
{ V _t407 = GetIdx(_t402, 2D);
b_408 = _t407; }
}
p_410 = CallT(px_30, V.Undef, u_404, v_406);
RR_411 = (24D * H84(ToNum(v_406)));
s_362.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_23, V.Undef, p_410.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_410.Get(1))), "\" rx=\"", ToStr(Call(f1_23, V.Undef, ((V)((4D * H84(ToNum(v_406))))))), "\" ry=\"", ToStr(Call(f1_23, V.Undef, ((V)((2.2 * H84(ToNum(v_406))))))), "\" fill=\"#8ff6ff\" opacity=\"0\" filter=\"url(#fb2)\"><animate attributeName=\"opacity\" values=\"0.7;0;0\" keyTimes=\"0;0.3;1\" dur=\"2.4s\" begin=\"", ToStr(Call(n4_24, V.Undef, ((V)((-ToNum(b_408)))))), "s\" repeatCount=\"indefinite\"/></ellipse>"));
s_362.V(InvokeC(Call(rep_25, V.Undef, ((V)(3D)), Fn((V _arrowThis419, int _argc412, V k_418, V _a415, V _a416, V _a417, V[] _rest413) => {
V bg_420 = default;
bg_420 = Call(n4_24, V.Undef, ((V)(((-ToNum(b_408)) - (ToNum(k_418) * 0.8)))));
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_23, V.Undef, p_410.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_410.Get(1))), "\" rx=\"0.5\" ry=\"0.3\" fill=\"none\" stroke=\"#8ff6ff\" stroke-width=\"0.7\" opacity=\"0\"><animate attributeName=\"rx\" values=\"0.5;", ToStr(Call(f1_23, V.Undef, ((V)(RR_411)))), "\" dur=\"2.4s\" begin=\"", ToStr(bg_420), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"ry\" values=\"0.3;", ToStr(Call(f1_23, V.Undef, ((V)((RR_411 * 0.55))))), "\" dur=\"2.4s\" begin=\"", ToStr(bg_420), "s\" repeatCount=\"indefinite\"/><animate attributeName=\"opacity\" values=\"0.9;0\" dur=\"2.4s\" begin=\"", ToStr(bg_420), "s\" repeatCount=\"indefinite\"/></ellipse>")));
return default;
}, 1, "", true)), "join", ref _mc421[16], ((V)(""))));
return default;
}, 1, "", true));
s_362.S(string.Concat("<path d=\"M-30 0H-12L-22 56H-40Z\" fill=\"url(#hgs)\">", ToStr(Call(at_21, V.Undef, ((V)("translate")), ((V)("0 0;0 0;130 0")), ((V)(6D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.4;1\"")))), "</path>"));
return Call(FL_38, V.Undef, ((V)(s_362.Str)), ((V)(1D)));
return default;
}, 0, "fGlass", false);
RD_8 = GetC(GV("window", ref _ic422[0]), "RenoDraw", ref _ic422[1]);
X_9 = GetC(GV("window", ref _ic422[2]), "House3D", ref _ic422[3]);
if (!(Truthy(((((((RD_8 is var _t423 && !Truthy(_t423) ? _t423 : GetC(RD_8, "PLUS12", ref _ic422[4])) is var _t424 && !Truthy(_t424) ? _t424 : GetC(RD_8, "H12", ref _ic422[5])) is var _t425 && !Truthy(_t425) ? _t425 : GetC(RD_8, "H11", ref _ic422[6])) is var _t426 && !Truthy(_t426) ? _t426 : GetC(RD_8, "H10", ref _ic422[7])) is var _t427 && !Truthy(_t427) ? _t427 : X_9) is var _t428 && !Truthy(_t428) ? _t428 : GetC(X_9, "K", ref _ic422[8]))))) {
Call(GV("setTimeout", ref _ic422[9]), V.Undef, boot_429.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS13", ref _ic422[10]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic422[11]);
shade_11 = GetC(K_10, "shade", ref _ic422[12]);
N_12 = GetC(RD_8, "N", ref _ic422[13]);
PI_13 = System.Math.PI;
H_14 = GetC(RD_8, "H10", ref _ic422[14]);
{ V _t430 = H_14;
if (_t430.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t430));
{ V _t431 = Get(_t430, "cam");
cam_15 = _t431; }
{ V _t432 = Get(_t430, "FR");
FR_16 = _t432; }
{ V _t433 = Get(_t430, "vis");
vis_17 = _t433; }
{ V _t434 = Get(_t430, "lit");
lit_18 = _t434; }
{ V _t435 = Get(_t430, "rng");
rng_19 = _t435; }
{ V _t436 = Get(_t430, "an");
an_20 = _t436; }
{ V _t437 = Get(_t430, "at");
at_21 = _t437; }
{ V _t438 = Get(_t430, "SPL");
SPL_22 = _t438; }
{ V _t439 = Get(_t430, "f1");
f1_23 = _t439; }
{ V _t440 = Get(_t430, "n4");
n4_24 = _t440; }
{ V _t441 = Get(_t430, "rep");
rep_25 = _t441; }
{ V _t442 = Get(_t430, "pth");
pth_26 = _t442; }
{ V _t443 = Get(_t430, "FONT");
FONT_27 = _t443; } }
TR_28 = ((V)("M14 0H66L80 56H0Z"));
ginv_29 = Fn((V _arrowThis451, int _argc444, V v_450, V _a447, V _a448, V _a449, V[] _rest445) => {
return ((V)((((-0.7) + System.Math.Sqrt((0.49 + (1.2 * Max(0D, ToNum(v_450)))))) / 0.6)));
}, 1, "", true);
px_30 = FnTup((V _arrowThis460, int _argc452, V u_458, V v_459, V _a456, V _a457, V[] _rest453) => {
IC[] _ic461 = _ic;
return (Truthy(GetC(RD_8, "_FLAT", ref _ic461[15])) ? new Tup(((V)((80D * ToNum(u_458)))), ((V)((56D * H462(ToNum(v_459)))))) : new Tup(((V)(((14D - (14D * ToNum(v_459))) + ((52D + (28D * ToNum(v_459))) * ToNum(u_458))))), ((V)((56D * ToNum(v_459))))));
}, 2, "", true);
PP_31 = Fn((V _arrowThis471, int _argc463, V u_469, V v_470, V _a467, V _a468, V[] _rest464) => {
Tup p_472 = default;
p_472 = CallT(px_30, V.Undef, u_469, v_470);
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, p_472.Get(0))).S(" ").V(Call(f1_23, V.Undef, p_472.Get(1))).End()));
return default;
}, 2, "", true);
wk_32 = Fn((V _arrowThis479, int _argc473, V v_85, V _a476, V _a477, V _a478, V[] _rest474) => {
return ((V)(((52D + (28D * ToNum(v_85))) / 80D)));
}, 1, "", true);
gv_33 = Fn((V _arrowThis486, int _argc480, V t_111, V _a483, V _a484, V _a485, V[] _rest481) => {
return ((V)((ToNum(t_111) * (0.7 + (0.3 * ToNum(t_111))))));
}, 1, "", true);
quad_34 = Fn((V _arrowThis497, int _argc487, V u0_493, V v0_494, V u1_495, V v1_496, V[] _rest488) => {
return ((V)(JsStrBuf.Begin().S("M").V(Call(PP_31, V.Undef, u0_493, v0_494)).S("L").V(Call(PP_31, V.Undef, u1_495, v0_494)).S("L").V(Call(PP_31, V.Undef, u1_495, v1_496)).S("L").V(Call(PP_31, V.Undef, u0_493, v1_496)).S("Z").End()));
}, 4, "", true);
lineUV_35 = Fn((V _arrowThis505, int _argc498, V pts_504, V _a501, V _a502, V _a503, V[] _rest499) => {
MC[] _mc518 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(pts_504, "map", ref _mc518[18], Fn((V _arrowThis517, int _argc506, V _a508, V _a509, V _a510, V _a511, V[] _rest507) => {
V u_514 = default;
V v_516 = default;
{ V _t512 = ListOf(_a508);
{ V _t513 = GetIdx(_t512, 0D);
u_514 = _t513; }
{ V _t515 = GetIdx(_t512, 1D);
v_516 = _t515; }
}
return Call(PP_31, V.Undef, u_514, v_516);
}, 1, "", true)), "join", ref _mc518[19], ((V)("L")))).End()));
}, 1, "", true);
crv_36 = Fn((V _arrowThis526, int _argc519, V pts_525, V _a522, V _a523, V _a524, V[] _rest520) => {
MC[] _mc542 = _mc;
V P_527 = default;
JsStrBuf d_528 = null;
V l_529 = default;
P_527 = InvokeC(pts_525, "map", ref _mc542[20], FnTup((V _arrowThis541, int _argc530, V _a532, V _a533, V _a534, V _a535, V[] _rest531) => {
V u_538 = default;
V v_540 = default;
{ V _t536 = ListOf(_a532);
{ V _t537 = GetIdx(_t536, 0D);
u_538 = _t537; }
{ V _t539 = GetIdx(_t536, 1D);
v_540 = _t539; }
}
return CallT(px_30, V.Undef, u_538, v_540);
}, 1, "", true));
d_528 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(f1_23, V.Undef, GetI(GetI(P_527, 0), 0))).S(" ").V(Call(f1_23, V.Undef, GetI(GetI(P_527, 0), 1))).End());
{
double i_543 = 0;
i_543 = 1D;
while (true) {
if (!((i_543 < (ToNum(GetLen(P_527)) - 1D)))) break;
d_528.S("Q").V(Call(f1_23, V.Undef, GetI(GetIdx(P_527, i_543), 0))).S(" ").V(Call(f1_23, V.Undef, GetI(GetIdx(P_527, i_543), 1))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(GetI(GetIdx(P_527, i_543), 0), GetI(GetIdx(P_527, (i_543 + 1D)), 0))) / 2D))))).S(" ").V(Call(f1_23, V.Undef, ((V)((ToNum(Add(GetI(GetIdx(P_527, i_543), 1), GetI(GetIdx(P_527, (i_543 + 1D)), 1))) / 2D)))));
i_543++;
}
}
l_529 = GetIdx(P_527, (ToNum(GetLen(P_527)) - 1D));
return ((V)(JsStrBuf.Begin().S(d_528.Str).S("L").V(Call(f1_23, V.Undef, GetI(l_529, 0))).S(" ").V(Call(f1_23, V.Undef, GetI(l_529, 1))).End()));
return default;
}, 1, "", true);
FDEF_37 = ((V)(JsStrBuf.Begin().S("<filter id=\"fb3\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"2.4\"/></filter><filter id=\"fb2\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"1.2\"/></filter><filter id=\"fb1\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.6\"/></filter>").S("<clipPath id=\"ftc\"><path d=\"").V(TR_28).S("\"/></clipPath>").S("<linearGradient id=\"fsh\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.32\"/><stop offset=\"0.12\" stop-color=\"#000000\" stop-opacity=\"0.06\"/><stop offset=\"0.55\" stop-color=\"#ffffff\" stop-opacity=\"0.05\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.14\"/></linearGradient>").S("<radialGradient id=\"fpl\" cx=\"50%\" cy=\"60%\" r=\"55%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.12\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></radialGradient>").S("<linearGradient id=\"fsd\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.2\"/><stop offset=\"0.16\" stop-color=\"#000000\" stop-opacity=\"0\"/><stop offset=\"0.84\" stop-color=\"#000000\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.2\"/></linearGradient>").End()));
FL_38 = Fn((V _arrowThis553, int _argc545, V body_551, V dk_552, V _a549, V _a550, V[] _rest546) => {
IC[] _ic554 = _ic;
return ((V)((Truthy(GetC(RD_8, "_FLAT", ref _ic554[16])) ? JsStrBuf.Begin().S("<defs>").V(FDEF_37).S("</defs>").V(body_551).End() : JsStrBuf.Begin().S("<defs>").V(FDEF_37).S("</defs><g clip-path=\"url(#ftc)\">").V(body_551).S(string.Concat("<path d=\"", ToStr(TR_28), "\" fill=\"url(#fsh)\"/><path d=\"", ToStr(TR_28), "\" fill=\"url(#fpl)\" opacity=\"", NumStr((Truthy(dk_552) ? 0.4 : 1D)), "\"/><path d=\"", ToStr(TR_28), "\" fill=\"url(#fsd)\"/></g>")).End())));
}, 2, "", true);
fblot_39 = Fn((V _arrowThis566, int _argc555, V seed_561, V n_562, V cols_563, V op_564, V[] _rest556) => {
V R_567 = default;
JsStrBuf o_568 = null;
V sz_565 = default;
sz_565 = (_argc555 > 4 ? _rest556[0] : V.Undef);
R_567 = Call(rng_19, V.Undef, seed_561);
o_568 = new JsStrBuf("<g filter=\"url(#fb3)\">");
Call(rep_25, V.Undef, n_562, Fn((V _arrowThis576, int _argc569, V i_575, V _a572, V _a573, V _a574, V[] _rest570) => {
double u_577 = 0;
V v_578 = default;
Tup p_579 = default;
double rx_580 = 0;
u_577 = ((ToNum(Call(R_567, V.Undef)) * 1.1) - 0.05);
v_578 = Call(R_567, V.Undef);
p_579 = CallT(px_30, V.Undef, ((V)(u_577)), v_578);
rx_580 = ((ToNum((sz_565 is var _t581 && Truthy(_t581) ? _t581 : ((V)(7D)))) * (0.6 + (ToNum(Call(R_567, V.Undef)) * 0.8))) * H84(ToNum(v_578)));
o_568.S(string.Concat("<ellipse cx=\"", ToStr(Call(f1_23, V.Undef, p_579.Get(0))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, p_579.Get(1))), "\" rx=\"", ToStr(Call(f1_23, V.Undef, ((V)(rx_580)))), "\" ry=\"", ToStr(Call(f1_23, V.Undef, ((V)((rx_580 * (0.45 + (0.2 * ToNum(v_578)))))))), "\" fill=\"", ToStr(GetIdx(cols_563, (ToNum(i_575) % ToNum(GetLen(cols_563))))), "\" opacity=\"", ToStr(op_564), "\"/>"));
return default;
}, 1, "", true));
return ((V)(string.Concat(o_568.Str, "</g>")));
return default;
}, 5, "", true);
FLOOR13_45 = Lit(ref _sh[0], _ln[0], fConc_40, fTile_41, fCrim_42, fTeak_43, fGlass_44);
draw12_46 = GetC(RD_8, "draw", ref _ic422[17]);
SetC(RD_8, "draw", Fn((V _arrowThis590, int _argc582, V r_588, V o_589, V _a586, V _a587, V[] _rest583) => {
MC[] _mc597 = _mc;
IC[] _ic592 = _ic;
V res_591 = default;
res_591 = Call(draw12_46, V.Undef, r_588, o_589);
if (Truthy(((!(Truthy(res_591)) ? V.True : V.False) is var _t593 && Truthy(_t593) ? _t593 : GetC(res_591, "_p13", ref _ic592[18])))) {
return res_591;
}
try {
V f_594 = default;
f_594 = (GetC(r_588, "f13", ref _ic592[19]) is var _t595 && !Truthy(_t595) ? _t595 : GetK(FLOOR13_45, GetC(r_588, "f13", ref _ic592[20])));
if (Truthy((f_594 is var _t596 && !Truthy(_t596) ? _t596 : GetC(res_591, "surf", ref _ic592[21])))) {
SetC(res_591, "_p13", ((V)(1D)), ref _ic592[22]);
SetC(res_591, "vb", ((V)("0 0 80 56")), ref _ic592[23]);
SetC(res_591, "svg", InvokeC(RD_8, "svgDoc", ref _mc597[21], ((V)("0 0 80 56")), Arr(), Call(f_594, V.Undef)), ref _ic592[24]);
SetC(res_591, "src", ((V)(JsStrBuf.Begin().S("data:image/svg+xml,").V(Call(GV("encodeURIComponent", ref _ic592[27]), V.Undef, GetC(res_591, "svg", ref _ic592[26]))).End())), ref _ic592[28]);
}
} catch (System.Exception _ex598) {
V e_599 = default;
e_599 = Caught(_ex598);
InvokeC(GV("console", ref _ic592[30]), "warn", ref _mc597[22], ((V)("reno plus13")), GetC(r_588, "id", ref _ic592[29]), e_599);
}
return res_591;
return default;
}, 2, "", true), ref _ic422[31]);
DEF13_47 = ((V)("<filter id=\"r13b\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"1.6\"/></filter><filter id=\"r13s\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"0.5\"/></filter>"));
ellP_48 = Fn((V _arrowThis609, int _argc600, V a_606, V b_607, V n_608, V _a605, V[] _rest601) => {
return Call(rep_25, V.Undef, n_608, FnTup((V _arrowThis617, int _argc610, V i_616, V _a613, V _a614, V _a615, V[] _rest611) => {
double t_618 = 0;
t_618 = (((ToNum(i_616) / ToNum(n_608)) * 2D) * PI_13);
return new Tup(((V)((ToNum(a_606) * FdLibm.Cos(t_618)))), ((V)((ToNum(b_607) * FdLibm.Sin(t_618)))));
return default;
}, 1, "", true));
}, 3, "", true);
rrP_49 = Fn((V _arrowThis628, int _argc619, V w_625, V d_626, V r_627, V _a624, V[] _rest620) => {
MC[] _mc648 = _mc;
V o_629 = default;
o_629 = Arr();
InvokeC(Arr(Arr(((V)(((ToNum(w_625) / 2D) - ToNum(r_627)))), ((V)(((ToNum(d_626) / 2D) - ToNum(r_627)))), ((V)(0D))), Arr(Add(((V)(((-ToNum(w_625)) / 2D))), r_627), ((V)(((ToNum(d_626) / 2D) - ToNum(r_627)))), ((V)((PI_13 / 2D)))), Arr(Add(((V)(((-ToNum(w_625)) / 2D))), r_627), Add(((V)(((-ToNum(d_626)) / 2D))), r_627), ((V)(PI_13))), Arr(((V)(((ToNum(w_625) / 2D) - ToNum(r_627)))), Add(((V)(((-ToNum(d_626)) / 2D))), r_627), ((V)((1.5 * PI_13))))), "forEach", ref _mc648[24], Fn((V _arrowThis643, int _argc630, V _a632, V _a633, V _a634, V _a635, V[] _rest631) => {
MC[] _mc647 = _mc;
V cx_638 = default;
V cz_640 = default;
V a0_642 = default;
{ V _t636 = ListOf(_a632);
{ V _t637 = GetIdx(_t636, 0D);
cx_638 = _t637; }
{ V _t639 = GetIdx(_t636, 1D);
cz_640 = _t639; }
{ V _t641 = GetIdx(_t636, 2D);
a0_642 = _t641; }
}
{
double k_644 = 0;
k_644 = 0D;
while (true) {
if (!((k_644 <= 6D))) break;
V a_646 = default;
a_646 = Add(a0_642, ((V)((((k_644 / 6D) * PI_13) / 2D))));
PushC(o_629, ref _mc647[23], Arr(Add(cx_638, ((V)((ToNum(r_627) * FdLibm.Cos(ToNum(a_646)))))), Add(cz_640, ((V)((ToNum(r_627) * FdLibm.Sin(ToNum(a_646))))))));
k_644++;
}
}
return default;
}, 1, "", true));
return o_629;
return default;
}, 3, "", true);
dP_50 = Fn((V _arrowThis656, int _argc649, V P_655, V _a652, V _a653, V _a654, V[] _rest650) => {
MC[] _mc665 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(P_655, "map", ref _mc665[25], Fn((V _arrowThis664, int _argc657, V q_663, V _a660, V _a661, V _a662, V[] _rest658) => {
return ((V)(JsStrBuf.Begin().V(Call(f1_23, V.Undef, GetI(q_663, 0))).S(" ").V(Call(f1_23, V.Undef, GetI(q_663, 1))).End()));
}, 1, "", true)), "join", ref _mc665[26], ((V)("L")))).S("Z").End()));
}, 1, "", true);
slab_51 = Fn((V _arrowThis676, int _argc666, V C_672, V P_673, V t_674, V side_675, V[] _rest667) => {
MC[] _mc688 = _mc;
V cx_677 = default;
V cz_678 = default;
JsStrBuf s_679 = null;
cx_677 = ((V)(0D));
cz_678 = ((V)(0D));
InvokeC(P_673, "forEach", ref _mc688[27], Fn((V _arrowThis687, int _argc680, V q_686, V _a683, V _a684, V _a685, V[] _rest681) => {
cx_677 = Add(cx_677, GetI(q_686, 0));
cz_678 = Add(cz_678, GetI(q_686, 1));
return default;
}, 1, "", true));
cx_677 = ((V)((ToNum(cx_677) / ToNum(GetLen(P_673)))));
cz_678 = ((V)((ToNum(cz_678) / ToNum(GetLen(P_673)))));
s_679 = new JsStrBuf(string.Concat("<g transform=\"", ToStr(Call(FR_16, V.Undef, C_672, Arr(((V)(0D)), ((V)(0.03)), ((V)(0D))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><path d=\"", ToStr(Call(dP_50, V.Undef, InvokeC(P_673, "map", ref _mc688[28], FnTup((V _arrowThis696, int _argc689, V q_695, V _a692, V _a693, V _a694, V[] _rest690) => {
return new Tup(((V)(((ToNum(GetI(q_695, 0)) * 1.02) + 2D))), ((V)(((ToNum(GetI(q_695, 1)) * 1.02) + 3D))));
}, 1, "", true)))), "\" fill=\"#000000\" opacity=\"0.3\" filter=\"url(#r13b)\"/></g>"));
InvokeC(P_673, "forEach", ref _mc688[30], Fn((V _arrowThis705, int _argc697, V a_703, V i_704, V _a701, V _a702, V[] _rest698) => {
MC[] _mc715 = _mc;
IC[] _ic714 = _ic;
V b_706 = default;
double dx_707 = 0;
double dz_708 = 0;
V L_709 = default;
V n_710 = default;
V Q_711 = default;
V c_712 = default;
b_706 = GetIdx(P_673, (ToNum(Add(i_704, ((V)(1D)))) % ToNum(GetLen(P_673))));
dx_707 = (ToNum(GetI(b_706, 0)) - ToNum(GetI(a_703, 0)));
dz_708 = (ToNum(GetI(b_706, 1)) - ToNum(GetI(a_703, 1)));
L_709 = (((V)(Hypot(dx_707, dz_708))) is var _t713 && Truthy(_t713) ? _t713 : ((V)(1D)));
n_710 = Arr(((V)((dz_708 / ToNum(L_709)))), ((V)(0D)), ((V)(((-dx_707) / ToNum(L_709)))));
if ((((ToNum(GetI(n_710, 0)) * ((ToNum(Add(GetI(a_703, 0), GetI(b_706, 0))) / 2D) - ToNum(cx_677))) + (ToNum(GetI(n_710, 2)) * ((ToNum(Add(GetI(a_703, 1), GetI(b_706, 1))) / 2D) - ToNum(cz_678)))) < 0D)) {
n_710 = Arr(((V)((-ToNum(GetI(n_710, 0))))), ((V)(0D)), ((V)((-ToNum(GetI(n_710, 2))))));
}
Q_711 = InvokeC(Arr(Arr(GetI(a_703, 0), ((V)(0D)), GetI(a_703, 1)), Arr(GetI(b_706, 0), ((V)(0D)), GetI(b_706, 1)), Arr(GetI(b_706, 0), t_674, GetI(b_706, 1)), Arr(GetI(a_703, 0), t_674, GetI(a_703, 1))), "map", ref _mc715[29], GetC(C_672, "P", ref _ic714[32]));
if (!(Truthy(Call(vis_17, V.Undef, C_672, n_710)))) {
return default;
}
c_712 = Call(shade_11, V.Undef, side_675, Call(lit_18, V.Undef, C_672, n_710));
s_679.S(string.Concat("<path d=\"", ToStr(Call(pth_26, V.Undef, Q_711)), "\" fill=\"", ToStr(c_712), "\" stroke=\"", ToStr(c_712), "\" stroke-width=\"0.3\"/>"));
return default;
}, 2, "", true));
return ((V)(s_679.Str));
return default;
}, 4, "", true);
top_52 = Fn((V _arrowThis725, int _argc716, V C_722, V t_723, V svg_724, V _a721, V[] _rest717) => {
return ((V)(string.Concat("<g transform=\"", ToStr(Call(FR_16, V.Undef, C_722, Arr(((V)(0D)), t_723, ((V)(0D))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\">", ToStr(svg_724), "</g>")));
}, 3, "", true);
face_53 = Fn((V _arrowThis736, int _argc726, V id_732, V P_733, V art_734, V rim_735, V[] _rest727) => {
return ((V)(string.Concat(string.Concat("<defs><clipPath id=\"", ToStr(id_732), "c\"><path d=\"", ToStr(Call(dP_50, V.Undef, P_733)), "\"/></clipPath><linearGradient id=\"", ToStr(id_732), "l\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.16\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.16\"/></linearGradient></defs>"), string.Concat("<g clip-path=\"url(#", ToStr(id_732), "c)\">", ToStr(art_734), "<path d=\"", ToStr(Call(dP_50, V.Undef, P_733)), "\" fill=\"url(#", ToStr(id_732), "l)\"/><path d=\"", ToStr(Call(dP_50, V.Undef, P_733)), "\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"", ToStr((rim_735.IsNullish ? ((V)(0.28)) : rim_735)), "\" stroke-width=\"5\" filter=\"url(#r13b)\"/></g>"))));
}, 4, "", true);
RUG_54 = Fn((V _arrowThis746, int _argc737, V w_743, V d_744, V o_745, V _a742, V[] _rest738) => {
return Object_assign(Lit(ref _sh[1], _ln[1], w_743, d_744, ((V)(1D)), ((V)(1D)), Fn((V _arrowThis753, int _argc747, V _a749, V _a750, V _a751, V _a752, V[] _rest748) => {
return Arr();
}, 0, "build", true)), (o_745 is var _t754 && Truthy(_t754) ? _t754 : NewObj(0).V));
}, 3, "", true);
SetC(N_12, "rag13", Fn((V _arrowThis762, int _argc755, V S_761, V _a758, V _a759, V _a760, V[] _rest756) => {
IC[] _ic810 = _ic;
double A_763 = 0;
double B_764 = 0;
double T_765 = 0;
V P_766 = default;
V COLS_767 = default;
V D_768 = default;
A_763 = 84D;
B_764 = 56D;
T_765 = 2.2;
P_766 = Call(ellP_48, V.Undef, ((V)(A_763)), ((V)(B_764)), ((V)(60D)));
COLS_767 = Arr(((V)("#c8553d")), ((V)("#e8b04a")), ((V)("#4f7cac")), ((V)("#7fa65a")), ((V)("#e9dcc4")), ((V)("#9a5a8a")), ((V)("#d97a4a")));
D_768 = Call(RUG_54, V.Undef, ((V)(180D)), ((V)(124D)), Lit(ref _sh[2], _ln[2], ((V)(1D))));
SetC(D_768, "fx", Fn((V _arrowThis776, int _argc769, V ctx_775, V _a772, V _a773, V _a774, V[] _rest770) => {
MC[] _mc809 = _mc;
V C_777 = default;
V R_778 = default;
JsStrBuf art_779 = null;
double k_780 = 0;
JsStrBuf fr_781 = null;
double t0_782 = 0;
double rx0_783 = 0;
double rz0_784 = 0;
double ang_785 = 0;
V strand_786 = default;
V s_787 = default;
C_777 = Call(cam_15, V.Undef, ctx_775);
R_778 = Call(rng_19, V.Undef, ((V)("rag13")));
art_779 = JsStrBuf.Local(string.Concat("<ellipse rx=\"", NumStr(A_763), "\" ry=\"", NumStr(B_764), "\" fill=\"#6a4a3a\"/>"));
k_780 = 0D;
{
while (true) {
double rx_789 = 0;
double ry_790 = 0;
V c_791 = default;
rx_789 = ((A_763 - 2.6) - (5D * k_780));
ry_790 = ((B_764 - 2.6) - (5D * k_780));
if ((ry_790 < 3D)) {
break;
}
c_791 = GetIdx(COLS_767, (k_780 % 7D));
art_779.S(string.Concat("<ellipse rx=\"", ToStr(Call(f1_23, V.Undef, ((V)(rx_789)))), "\" ry=\"", ToStr(Call(f1_23, V.Undef, ((V)(ry_790)))), "\" fill=\"none\" stroke=\"", ToStr(c_791), "\" stroke-width=\"4.9\"/><ellipse rx=\"", ToStr(Call(f1_23, V.Undef, ((V)(rx_789)))), "\" ry=\"", ToStr(Call(f1_23, V.Undef, ((V)(ry_790)))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_11, V.Undef, c_791, ((V)(0.66)))), "\" stroke-width=\"4.9\" stroke-dasharray=\"1.1 2.3\" opacity=\"0.6\"/>")).S(string.Concat("<ellipse rx=\"", ToStr(Call(f1_23, V.Undef, ((V)((rx_789 - 1D))))), "\" ry=\"", ToStr(Call(f1_23, V.Undef, ((V)((ry_790 - 1D))))), "\" fill=\"none\" stroke=\"", ToStr(Call(shade_11, V.Undef, c_791, ((V)(1.25)))), "\" stroke-width=\"0.6\" stroke-dasharray=\"1.6 1.8\" opacity=\"0.7\"/><ellipse rx=\"", ToStr(Call(f1_23, V.Undef, ((V)((rx_789 + 2.45))))), "\" ry=\"", ToStr(Call(f1_23, V.Undef, ((V)((ry_790 + 2.45))))), "\" fill=\"none\" stroke=\"#3a2418\" stroke-width=\"0.4\" opacity=\"0.45\"/>"));
k_780++;
}
}
{
double rx_792 = 0;
double ry_793 = 0;
rx_792 = (((A_763 - 2.6) - (5D * k_780)) + 2.4);
ry_793 = (((B_764 - 2.6) - (5D * k_780)) + 2.4);
if ((ry_793 > 0.5)) {
art_779.S(string.Concat("<ellipse rx=\"", ToStr(Call(f1_23, V.Undef, ((V)(rx_792)))), "\" ry=\"", ToStr(Call(f1_23, V.Undef, ((V)(ry_793)))), "\" fill=\"", ToStr(GetIdx(COLS_767, (k_780 % 7D))), "\"/><path d=\"M", ToStr(Call(f1_23, V.Undef, ((V)(((-rx_792) * 0.8))))), " 0H", ToStr(Call(f1_23, V.Undef, ((V)((rx_792 * 0.8))))), "\" stroke=\"", ToStr(Call(shade_11, V.Undef, GetIdx(COLS_767, (k_780 % 7D)), ((V)(0.66)))), "\" stroke-width=\"", ToStr(Call(f1_23, V.Undef, ((V)((ry_793 * 1.2))))), "\" stroke-dasharray=\"1.1 2.3\" opacity=\"0.5\"/>"));
}
}
fr_781 = new JsStrBuf("");
Call(rep_25, V.Undef, ((V)(54D)), Fn((V _arrowThis800, int _argc794, V _a796, V _a797, V _a798, V _a799, V[] _rest795) => {
double t_801 = 0;
double x_802 = 0;
double z_803 = 0;
double nx_804 = 0;
double nz_805 = 0;
double nl_806 = 0;
double a_807 = 0;
double L_808 = 0;
t_801 = ((ToNum(Call(R_778, V.Undef)) * 2D) * PI_13);
x_802 = (A_763 * FdLibm.Cos(t_801));
z_803 = (B_764 * FdLibm.Sin(t_801));
nx_804 = (FdLibm.Cos(t_801) / A_763);
nz_805 = (FdLibm.Sin(t_801) / B_764);
nl_806 = Hypot(nx_804, nz_805);
a_807 = (FdLibm.Atan2((nz_805 / nl_806), (nx_804 / nl_806)) + ((ToNum(Call(R_778, V.Undef)) - 0.5) * 0.9));
L_808 = (1.4 + (ToNum(Call(R_778, V.Undef)) * 2D));
fr_781.S(string.Concat("<path d=\"M", ToStr(Call(f1_23, V.Undef, ((V)(x_802)))), " ", ToStr(Call(f1_23, V.Undef, ((V)(z_803)))), "l", ToStr(Call(f1_23, V.Undef, ((V)((L_808 * FdLibm.Cos(a_807)))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((L_808 * FdLibm.Sin(a_807)))))), "\" stroke=\"", ToStr((LtN(Call(R_778, V.Undef), 0.75) ? GetI(COLS_767, 0) : ((V)("#e9dcc4")))), "\" stroke-width=\"0.5\" stroke-linecap=\"round\"/>"));
return default;
}, 0, "", true));
t0_782 = 0.55;
rx0_783 = (A_763 * FdLibm.Cos(t0_782));
rz0_784 = (B_764 * FdLibm.Sin(t0_782));
ang_785 = ((FdLibm.Atan2((FdLibm.Sin(t0_782) / B_764), (FdLibm.Cos(t0_782) / A_763)) * 180D) / PI_13);
strand_786 = ((V)(string.Concat("<g><animateTransform attributeName=\"transform\" type=\"rotate\" values=\"-12 ", ToStr(Call(f1_23, V.Undef, ((V)(rx0_783)))), " ", ToStr(Call(f1_23, V.Undef, ((V)(rz0_784)))), ";14 ", ToStr(Call(f1_23, V.Undef, ((V)(rx0_783)))), " ", ToStr(Call(f1_23, V.Undef, ((V)(rz0_784)))), ";-12 ", ToStr(Call(f1_23, V.Undef, ((V)(rx0_783)))), " ", ToStr(Call(f1_23, V.Undef, ((V)(rz0_784)))), "\" dur=\"3.6s\" repeatCount=\"indefinite\"", ToStr(Call(SPL_22, V.Undef, ((V)(2D)))), "/><g transform=\"translate(", ToStr(Call(f1_23, V.Undef, ((V)(rx0_783)))), " ", ToStr(Call(f1_23, V.Undef, ((V)(rz0_784)))), ") rotate(", ToStr(Call(f1_23, V.Undef, ((V)(ang_785)))), ")\"><path d=\"M-1 0q4 2.6 7.5 0.6q3.4 -2 6.5 1.2q1.6 1.6 3 1\" stroke=\"", ToStr(Call(shade_11, V.Undef, GetI(COLS_767, 0), ((V)(0.7)))), "\" stroke-width=\"1.5\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M-1 0q4 2.6 7.5 0.6q3.4 -2 6.5 1.2q1.6 1.6 3 1\" stroke=\"", ToStr(GetI(COLS_767, 0)), "\" stroke-width=\"1\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M15.8 2.6l1.6 0.2M15.6 2.9l1.2 1\" stroke=\"", ToStr(GetI(COLS_767, 0)), "\" stroke-width=\"0.4\" stroke-linecap=\"round\"/></g></g>")));
s_787 = Add(Call(slab_51, V.Undef, C_777, P_766, ((V)(T_765)), ((V)("#8a3a2a"))), Call(top_52, V.Undef, C_777, ((V)(T_765)), ((V)(JsStrBuf.Begin().V(Call(face_53, V.Undef, ((V)("rg")), P_766, ((V)(art_779.Str)))).S(fr_781.Str).V(strand_786).End()))));
return Lit(ref _sh[3], _ln[3], DEF13_47, s_787, InvokeC(C_777, "bb", ref _mc809[31], ((V)(5D))));
return default;
}, 1, "", true), ref _ic810[33]);
return D_768;
return default;
}, 1, "", true), ref _ic422[34]);
SetC(N_12, "film13", Fn((V _arrowThis818, int _argc811, V S_817, V _a814, V _a815, V _a816, V[] _rest812) => {
IC[] _ic901 = _ic;
double W_819 = 0;
double Dd_820 = 0;
double T_821 = 0;
V P_822 = default;
V D_823 = default;
V ico_824 = default;
W_819 = 240D;
Dd_820 = 64D;
T_821 = 1.4;
P_822 = Call(rrP_49, V.Undef, ((V)(W_819)), ((V)(Dd_820)), ((V)(3D)));
D_823 = Call(RUG_54, V.Undef, ((V)(250D)), ((V)(70D)));
ico_824 = Fn((V _arrowThis833, int _argc825, V i_831, V cx_832, V _a829, V _a830, V[] _rest826) => {
MC[] _mc867 = _mc;
V B_834 = default;
V star_835 = default;
B_834 = Fn((V _arrowThis844, int _argc836, V y_842, V sq_843, V _a840, V _a841, V[] _rest837) => {
return ((V)(string.Concat("<g transform=\"translate(", ToStr(cx_832), " ", ToStr(y_842), ") scale(", (Truthy(sq_843) ? "1.2 0.8" : "1 1"), ")\"><path d=\"M-7 4C-7.4 -3 -4 -7 0 -7C4 -7 7.4 -3 7 4Z\" fill=\"#a46bff\"/><ellipse cx=\"-2.6\" cy=\"-4.4\" rx=\"1.8\" ry=\"1\" fill=\"#ffffff\" opacity=\"0.45\"/><circle cx=\"-2.4\" cy=\"-1\" r=\"1.3\" fill=\"#ffffff\"/><circle cx=\"2.4\" cy=\"-1\" r=\"1.3\" fill=\"#ffffff\"/><circle cx=\"-2.2\" cy=\"-0.8\" r=\"0.7\" fill=\"#2a1450\"/><circle cx=\"2.6\" cy=\"-0.8\" r=\"0.7\" fill=\"#2a1450\"/><path d=\"M-1.4 1.6Q0 2.8 1.4 1.6\" stroke=\"#2a1450\" stroke-width=\"0.5\" fill=\"none\"/></g>")));
}, 2, "", true);
star_835 = Fn((V _arrowThis853, int _argc845, V r_851, V y_852, V _a849, V _a850, V[] _rest846) => {
JsStrBuf d_854 = null;
d_854 = JsStrBuf.Local("");
{
double k_855 = 0;
k_855 = 0D;
while (true) {
if (!((k_855 < 10D))) break;
double a_857 = 0;
V rr_858 = default;
a_857 = (((-PI_13) / 2D) + ((k_855 * PI_13) / 5D));
rr_858 = (NumTruthy((k_855 % 2D)) ? ((V)((ToNum(r_851) * 0.45))) : r_851);
d_854.S((NumTruthy(k_855) ? "L" : "M")).V(Call(f1_23, V.Undef, Add(cx_832, ((V)((ToNum(rr_858) * FdLibm.Cos(a_857))))))).S(" ").V(Call(f1_23, V.Undef, Add(y_852, ((V)((ToNum(rr_858) * FdLibm.Sin(a_857)))))));
k_855++;
}
}
return ((V)(string.Concat("<path d=\"", d_854.Str, "Z\" fill=\"#ffd34a\" stroke=\"#c98a1a\" stroke-width=\"0.4\"/>")));
return default;
}, 2, "", true);
if (SEqN(i_831, 0D)) {
return ((V)(JsStrBuf.Begin().V(Call(B_834, V.Undef, ((V)(4D)))).S(string.Concat("<ellipse cx=\"", ToStr(cx_832), "\" cy=\"9.5\" rx=\"7\" ry=\"1.2\" fill=\"#000000\" opacity=\"0.3\"/>")).End()));
}
if (SEqN(i_831, 1D)) {
return ((V)(JsStrBuf.Begin().V(Call(B_834, V.Undef, ((V)(5D)), ((V)(1D)))).S(string.Concat("<ellipse cx=\"", ToStr(cx_832), "\" cy=\"9.5\" rx=\"8\" ry=\"1.2\" fill=\"#000000\" opacity=\"0.35\"/>")).End()));
}
if (SEqN(i_831, 2D)) {
return ((V)(JsStrBuf.Begin().V(Call(B_834, V.Undef, ((V)((-5D))))).S(string.Concat("<ellipse cx=\"", ToStr(cx_832), "\" cy=\"9.5\" rx=\"4\" ry=\"0.8\" fill=\"#000000\" opacity=\"0.2\"/><path d=\"M", NumStr((ToNum(cx_832) - 8D)), " 6l2 1M", ToStr(Add(cx_832, ((V)(8D)))), " 6l-2 1\" stroke=\"#ffffff\" stroke-width=\"0.6\"/>")).End()));
}
if (SEqN(i_831, 3D)) {
return Add(Add(Call(star_835, V.Undef, ((V)(9D)), ((V)(0D))), Call(star_835, V.Undef, ((V)(2.6)), ((V)((-10D))))), Call(star_835, V.Undef, ((V)(2D)), ((V)(9D))));
}
if (SEqN(i_831, 4D)) {
return ((V)(JsStrBuf.Begin().S(string.Concat("<path d=\"M", NumStr((ToNum(cx_832) - 6D)), " -4L", NumStr((ToNum(cx_832) - 4D)), " 10H", ToStr(Add(cx_832, ((V)(4D)))), "L", ToStr(Add(cx_832, ((V)(6D)))), " -4Z\" fill=\"#f4efe6\"/><path d=\"M", NumStr((ToNum(cx_832) - 4.5)), " -4L", NumStr((ToNum(cx_832) - 3D)), " 10M", ToStr(cx_832), " -4V10M", ToStr(Add(cx_832, ((V)(4.5)))), " -4L", ToStr(Add(cx_832, ((V)(3D)))), " 10\" stroke=\"#e0383e\" stroke-width=\"1.4\"/>")).V(InvokeC(Call(rep_25, V.Undef, ((V)(7D)), Fn((V _arrowThis866, int _argc859, V k_865, V _a862, V _a863, V _a864, V[] _rest860) => {
return ((V)(string.Concat("<circle cx=\"", NumStr(((ToNum(cx_832) - 5D) + (ToNum(k_865) * 1.7))), "\" cy=\"", NumStr(((-5D) - ((ToNum(k_865) % 2D) * 1.6))), "\" r=\"2\" fill=\"#fff6d8\" stroke=\"#e8c27a\" stroke-width=\"0.3\"/>")));
}, 1, "", true)), "join", ref _mc867[32], ((V)("")))).End()));
}
if (SEqN(i_831, 5D)) {
return ((V)(JsStrBuf.Begin().S(string.Concat("<circle cx=\"", ToStr(Add(cx_832, ((V)(2D)))), "\" cy=\"-2\" r=\"7\" fill=\"#fff1c8\"/><circle cx=\"", ToStr(Add(cx_832, ((V)(5D)))), "\" cy=\"-4\" r=\"6\" fill=\"#33467a\"/>")).V(InvokeC(Call(star_835, V.Undef, ((V)(1.6)), ((V)(8D))), "replace", ref _mc867[33], NewRegExp(RX0, "#ffd34a", ""), ((V)("#fff1c8")))).End()));
}
if (SEqN(i_831, 6D)) {
return ((V)(JsStrBuf.Begin().V(Call(B_834, V.Undef, ((V)(4D)))).S(string.Concat("<path d=\"M", ToStr(Add(cx_832, ((V)(6D)))), " -8c-1.6 -2.4 -4.6 -0.6 -2.8 1.4l2.8 2.8l2.8 -2.8c1.8 -2 -1.2 -3.8 -2.8 -1.4Z\" fill=\"#ff5f8a\"/>")).End()));
}
return ((V)(string.Concat("<text x=\"", ToStr(cx_832), "\" y=\"1.8\" text-anchor=\"middle\" ", ToStr(FONT_27), " font-size=\"5\" fill=\"#f1e4c4\" letter-spacing=\"0.4\">THE</text><text x=\"", ToStr(cx_832), "\" y=\"8\" text-anchor=\"middle\" ", ToStr(FONT_27), " font-size=\"5\" fill=\"#f1e4c4\" letter-spacing=\"0.4\">END</text>")));
return default;
}, 2, "", true);
SetC(D_823, "fx", Fn((V _arrowThis875, int _argc868, V ctx_874, V _a871, V _a872, V _a873, V[] _rest869) => {
MC[] _mc890 = _mc;
V C_876 = default;
V BG_877 = default;
JsStrBuf art_878 = null;
V s_879 = default;
C_876 = Call(cam_15, V.Undef, ctx_874);
BG_877 = Arr(((V)("#3b5a8a")), ((V)("#5a3b7a")), ((V)("#2f6f6a")), ((V)("#7a4a3a")), ((V)("#3b5a8a")), ((V)("#25305a")), ((V)("#5a3b7a")), ((V)("#2a2a30")));
art_878 = new JsStrBuf(string.Concat("<defs><linearGradient id=\"fms\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.14\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient></defs><rect x=\"", NumStr(((-W_819) / 2D)), "\" y=\"", NumStr(((-Dd_820) / 2D)), "\" width=\"", NumStr(W_819), "\" height=\"", NumStr(Dd_820), "\" fill=\"#1c1b21\"/>"));
{
V x_880 = default;
x_880 = ((V)((((-W_819) / 2D) + 4D)));
while (true) {
V x_880_it = x_880;
if (!(LeN(x_880_it, ((W_819 / 2D) - 4D)))) break;
InvokeC(Arr(((V)((((-Dd_820) / 2D) + 4.6))), ((V)(((Dd_820 / 2D) - 7.4)))), "forEach", ref _mc890[34], Fn((V _arrowThis889, int _argc882, V z_888, V _a885, V _a886, V _a887, V[] _rest883) => {
return ((V)(art_878.S(string.Concat("<rect x=\"", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(x_880_it) - 1.8))))), "\" y=\"", ToStr(Call(f1_23, V.Undef, z_888)), "\" width=\"3.6\" height=\"2.8\" rx=\"0.7\" fill=\"#e8e2d4\"/>")).Str));
}, 1, "", true));
x_880 = x_880_it;
x_880 = Add(x_880, ((V)(7.25)));
}
}
Call(rep_25, V.Undef, ((V)(8D)), Fn((V _arrowThis898, int _argc891, V i_897, V _a894, V _a895, V _a896, V[] _rest892) => {
double x0_899 = 0;
double cx_900 = 0;
x0_899 = ((-114.5) + (ToNum(i_897) * 29D));
cx_900 = (x0_899 + 13D);
art_878.S(string.Concat("<rect x=\"", ToStr(Call(f1_23, V.Undef, ((V)(x0_899)))), "\" y=\"-20\" width=\"26\" height=\"40\" rx=\"1.2\" fill=\"", ToStr(GetK(BG_877, i_897)), "\"/><clipPath id=\"fmc", ToStr(i_897), "\"><rect x=\"", ToStr(Call(f1_23, V.Undef, ((V)(x0_899)))), "\" y=\"-20\" width=\"26\" height=\"40\" rx=\"1.2\"/></clipPath><g clip-path=\"url(#fmc", ToStr(i_897), ")\"><rect x=\"", ToStr(Call(f1_23, V.Undef, ((V)(x0_899)))), "\" y=\"10\" width=\"26\" height=\"10\" fill=\"#000000\" opacity=\"0.18\"/>", ToStr(Call(ico_824, V.Undef, i_897, ((V)(cx_900)))), "</g><rect x=\"", ToStr(Call(f1_23, V.Undef, ((V)(x0_899)))), "\" y=\"-20\" width=\"26\" height=\"40\" rx=\"1.2\" fill=\"none\" stroke=\"#0e0d12\" stroke-width=\"0.6\"/><rect x=\"", ToStr(Call(f1_23, V.Undef, ((V)((x0_899 + 0.6))))), "\" y=\"-19.4\" width=\"24.8\" height=\"38.8\" rx=\"0.8\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.15\" stroke-width=\"0.4\"/>"));
return default;
}, 1, "", true));
art_878.S(string.Concat("<rect x=\"", ToStr(Call(f1_23, V.Undef, ((V)((((-W_819) / 2D) + 0.7))))), "\" y=\"", ToStr(Call(f1_23, V.Undef, ((V)((((-Dd_820) / 2D) + 0.7))))), "\" width=\"", NumStr((W_819 - 1.4)), "\" height=\"", NumStr((Dd_820 - 1.4)), "\" rx=\"2.4\" fill=\"none\" stroke=\"#4a4a52\" stroke-width=\"1.2\"/>"));
art_878.S(string.Concat("<rect x=\"-150\" y=\"-40\" width=\"44\" height=\"80\" fill=\"url(#fms)\" transform=\"skewX(-25)\">", ToStr(Call(at_21, V.Undef, ((V)("translate")), ((V)("0 0;0 0;330 0")), ((V)(8D)), ((V)(0D)), ((V)(" keyTimes=\"0;0.45;1\" additive=\"sum\"")))), "</rect>"));
s_879 = Add(Call(slab_51, V.Undef, C_876, P_822, ((V)(T_821)), ((V)("#2a2a30"))), Call(top_52, V.Undef, C_876, ((V)(T_821)), Call(face_53, V.Undef, ((V)("fm")), P_822, ((V)(art_878.Str)), ((V)(0.22)))));
return Lit(ref _sh[4], _ln[4], DEF13_47, s_879, InvokeC(C_876, "bb", ref _mc890[35], ((V)(4D))));
return default;
}, 1, "", true), ref _ic901[35]);
return D_823;
return default;
}, 1, "", true), ref _ic422[36]);
SetC(N_12, "shag13", Fn((V _arrowThis909, int _argc902, V S_908, V _a905, V _a906, V _a907, V[] _rest903) => {
IC[] _ic1021 = _ic;
double W_910 = 0;
double Dd_911 = 0;
double RC_912 = 0;
double T_913 = 0;
V P_914 = default;
V PAL_915 = default;
V D_916 = default;
V inside_917 = default;
W_910 = 172D;
Dd_911 = 124D;
RC_912 = 20D;
T_913 = 4D;
P_914 = Call(rrP_49, V.Undef, ((V)(W_910)), ((V)(Dd_911)), ((V)(RC_912)));
PAL_915 = Arr(((V)("#3a3a42")), ((V)("#232328")), ((V)("#45454e")), ((V)("#1c1c20")), ((V)("#2e2e35")));
D_916 = Call(RUG_54, V.Undef, ((V)(180D)), ((V)(130D)));
inside_917 = Fn((V _arrowThis926, int _argc918, V x_924, V z_925, V _a922, V _a923, V[] _rest919) => {
double ax_927 = 0;
double az_928 = 0;
ax_927 = (System.Math.Abs(ToNum(x_924)) - ((W_910 / 2D) - RC_912));
az_928 = (System.Math.Abs(ToNum(z_925)) - ((Dd_911 / 2D) - RC_912));
return ((((System.Math.Abs(ToNum(x_924)) <= (W_910 / 2D)) && (System.Math.Abs(ToNum(z_925)) <= (Dd_911 / 2D))) && (((ax_927 <= 0D) || (az_928 <= 0D)) || (((ax_927 * ax_927) + (az_928 * az_928)) <= (RC_912 * RC_912)))) ? V.True : V.False);
return default;
}, 2, "", true);
SetC(D_916, "fx", Fn((V _arrowThis936, int _argc929, V ctx_935, V _a932, V _a933, V _a934, V[] _rest930) => {
MC[] _mc949 = _mc;
V C_937 = default;
V R_938 = default;
V tf_939 = default;
V tuft_940 = default;
V art_941 = default;
JsStrBuf fr_942 = null;
V per_943 = default;
V s_944 = default;
C_937 = Call(cam_15, V.Undef, ctx_935);
R_938 = Call(rng_19, V.Undef, ((V)("shag13")));
tf_939 = Arr();
{
double i_945 = 0;
i_945 = 0D;
while (true) {
if (!((i_945 < 640D))) break;
double x_947 = 0;
double z_948 = 0;
x_947 = ((ToNum(Call(R_938, V.Undef)) - 0.5) * W_910);
z_948 = ((ToNum(Call(R_938, V.Undef)) - 0.5) * Dd_911);
if (!(Truthy(Call(inside_917, V.Undef, ((V)(x_947)), ((V)(z_948)))))) {
goto _cont946;
}
PushC(tf_939, ref _mc949[36], Arr(((V)(x_947)), ((V)(z_948)), ((V)((2.6 + (ToNum(Call(R_938, V.Undef)) * 2D)))), ((V)(((PI_13 / 2D) + ((ToNum(Call(R_938, V.Undef)) - 0.5) * 1.8)))), GetIdx(PAL_915, ((double)(ToInt32((ToNum(Call(R_938, V.Undef)) * 5D)) | ToInt32(0D)))), Call(R_938, V.Undef)));
_cont946: ;
i_945++;
}
}
InvokeC(tf_939, "sort", ref _mc949[37], Fn((V _arrowThis958, int _argc950, V a_956, V b_957, V _a954, V _a955, V[] _rest951) => {
return ((V)((ToNum(GetI(a_956, 1)) - ToNum(GetI(b_957, 1)))));
}, 2, "", true));
tuft_940 = Fn((V _arrowThis979, int _argc959, V _a961, V w_965, V _a963, V _a964, V[] _rest960) => {
V ex_980 = default;
V ez_981 = default;
V mx_982 = default;
V mz_983 = default;
V x_968 = default;
V z_970 = default;
V L_972 = default;
V a_974 = default;
V c_976 = default;
V h_978 = default;
{ V _t966 = ListOf(_a961);
{ V _t967 = GetIdx(_t966, 0D);
x_968 = _t967; }
{ V _t969 = GetIdx(_t966, 1D);
z_970 = _t969; }
{ V _t971 = GetIdx(_t966, 2D);
L_972 = _t971; }
{ V _t973 = GetIdx(_t966, 3D);
a_974 = _t973; }
{ V _t975 = GetIdx(_t966, 4D);
c_976 = _t975; }
{ V _t977 = GetIdx(_t966, 5D);
h_978 = _t977; }
}
ex_980 = Add(x_968, ((V)((ToNum(L_972) * FdLibm.Cos(ToNum(a_974))))));
ez_981 = Add(z_970, ((V)((ToNum(L_972) * FdLibm.Sin(ToNum(a_974))))));
mx_982 = Add(x_968, ((V)(((ToNum(L_972) * 0.5) * FdLibm.Cos((ToNum(a_974) - 0.5))))));
mz_983 = Add(z_970, ((V)(((ToNum(L_972) * 0.5) * FdLibm.Sin((ToNum(a_974) - 0.5))))));
return ((V)(string.Concat(string.Concat("<path d=\"M", ToStr(Call(f1_23, V.Undef, x_968)), " ", ToStr(Call(f1_23, V.Undef, z_970)), "Q", ToStr(Call(f1_23, V.Undef, mx_982)), " ", ToStr(Call(f1_23, V.Undef, mz_983)), " ", ToStr(Call(f1_23, V.Undef, ex_980)), " ", ToStr(Call(f1_23, V.Undef, ez_981)), "\" stroke=\"", ToStr(c_976), "\" stroke-width=\"", ToStr((w_965 is var _t984 && Truthy(_t984) ? _t984 : ((V)(1.6)))), "\" fill=\"none\" stroke-linecap=\"round\"/>"), (GtN(h_978, 0.7) ? string.Concat("<path d=\"M", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(x_968) - 0.3))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(z_970) - 0.3))))), "Q", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(mx_982) - 0.3))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(mz_983) - 0.3))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(ex_980) - 0.2))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(ez_981) - 0.2))))), "\" stroke=\"#5c5c66\" stroke-width=\"0.45\" fill=\"none\" stroke-linecap=\"round\" opacity=\"0.8\"/>") : ""))));
return default;
}, 2, "", true);
art_941 = ((V)(JsStrBuf.Begin().S(string.Concat("<path d=\"", ToStr(Call(dP_50, V.Undef, P_914)), "\" fill=\"#26262c\"/>")).V(InvokeC(InvokeC(tf_939, "map", ref _mc949[38], Fn((V _arrowThis992, int _argc985, V q_991, V _a988, V _a989, V _a990, V[] _rest986) => {
return Call(tuft_940, V.Undef, q_991);
}, 1, "", true)), "join", ref _mc949[39], ((V)("")))).End()));
fr_942 = new JsStrBuf("");
per_943 = Arr();
InvokeC(P_914, "forEach", ref _mc949[41], Fn((V _arrowThis1001, int _argc993, V a_999, V i_1000, V _a997, V _a998, V[] _rest994) => {
MC[] _mc1007 = _mc;
V b_1002 = default;
double L_1003 = 0;
double n_1004 = 0;
b_1002 = GetIdx(P_914, (ToNum(Add(i_1000, ((V)(1D)))) % ToNum(GetLen(P_914))));
L_1003 = Hypot((ToNum(GetI(b_1002, 0)) - ToNum(GetI(a_999, 0))), (ToNum(GetI(b_1002, 1)) - ToNum(GetI(a_999, 1))));
n_1004 = Max(1D, Round((L_1003 / 2.4)));
{
double k_1005 = 0;
k_1005 = 0D;
while (true) {
if (!((k_1005 < n_1004))) break;
PushC(per_943, ref _mc1007[40], Arr(Add(GetI(a_999, 0), ((V)((((ToNum(GetI(b_1002, 0)) - ToNum(GetI(a_999, 0))) * k_1005) / n_1004)))), Add(GetI(a_999, 1), ((V)((((ToNum(GetI(b_1002, 1)) - ToNum(GetI(a_999, 1))) * k_1005) / n_1004))))));
k_1005++;
}
}
return default;
}, 2, "", true));
InvokeC(per_943, "forEach", ref _mc949[42], Fn((V _arrowThis1019, int _argc1008, V _a1010, V _a1011, V _a1012, V _a1013, V[] _rest1009) => {
double a_1020 = 0;
V x_1016 = default;
V z_1018 = default;
{ V _t1014 = ListOf(_a1010);
{ V _t1015 = GetIdx(_t1014, 0D);
x_1016 = _t1015; }
{ V _t1017 = GetIdx(_t1014, 1D);
z_1018 = _t1017; }
}
a_1020 = (FdLibm.Atan2((ToNum(z_1018) / Dd_911), (ToNum(x_1016) / W_910)) + ((ToNum(Call(R_938, V.Undef)) - 0.5) * 0.9));
fr_942.V(Call(tuft_940, V.Undef, Arr(((V)((ToNum(x_1016) - (FdLibm.Cos(a_1020) * 1.2)))), ((V)((ToNum(z_1018) - (FdLibm.Sin(a_1020) * 1.2)))), ((V)((2.4 + (ToNum(Call(R_938, V.Undef)) * 2.2)))), ((V)(a_1020)), GetIdx(PAL_915, ((double)(ToInt32((ToNum(Call(R_938, V.Undef)) * 5D)) | ToInt32(0D)))), Call(R_938, V.Undef)), ((V)(1.5))));
return default;
}, 1, "", true));
s_944 = Add(Add(Call(slab_51, V.Undef, C_937, P_914, ((V)(T_913)), ((V)("#1f1f24"))), Call(top_52, V.Undef, C_937, ((V)((T_913 * 0.45))), ((V)(fr_942.Str)))), Call(top_52, V.Undef, C_937, ((V)(T_913)), ((V)(JsStrBuf.Begin().V(Call(face_53, V.Undef, ((V)("sh")), P_914, art_941, ((V)(0.4)))).S(fr_942.Str).End()))));
return Lit(ref _sh[5], _ln[5], DEF13_47, s_944, InvokeC(C_937, "bb", ref _mc949[43], ((V)(6D))));
return default;
}, 1, "", true), ref _ic1021[37]);
return D_916;
return default;
}, 1, "", true), ref _ic422[38]);
SetC(N_12, "deco13", Fn((V _arrowThis1029, int _argc1022, V S_1028, V _a1025, V _a1026, V _a1027, V[] _rest1023) => {
IC[] _ic1135 = _ic;
double W_1030 = 0;
double Dd_1031 = 0;
double T_1032 = 0;
V P_1033 = default;
V D_1034 = default;
V G_1035 = default;
W_1030 = 196D;
Dd_1031 = 126D;
T_1032 = 1.8;
P_1033 = Call(rrP_49, V.Undef, ((V)(W_1030)), ((V)(Dd_1031)), ((V)(2D)));
D_1034 = Call(RUG_54, V.Undef, ((V)(200D)), ((V)(130D)));
G_1035 = Fn((V _arrowThis1045, int _argc1036, V st_1042, V fl_1043, V k_1044, V _a1041, V[] _rest1037) => {
MC[] _mc1069 = _mc;
V w_1046 = default;
JsStrBuf g_1047 = null;
w_1046 = Fn((V _arrowThis1055, int _argc1048, V x_1054, V _a1051, V _a1052, V _a1053, V[] _rest1049) => {
return Call(f1_23, V.Undef, ((V)((ToNum(x_1054) * ToNum((k_1044 is var _t1056 && Truthy(_t1056) ? _t1056 : ((V)(1D))))))));
}, 1, "", true);
g_1047 = new JsStrBuf(string.Concat("<g fill=\"none\" stroke=\"", ToStr(st_1042), "\" stroke-linejoin=\"miter\">"));
g_1047.S(string.Concat("<rect x=\"", NumStr((((-W_1030) / 2D) + 4.5)), "\" y=\"", NumStr((((-Dd_1031) / 2D) + 4.5)), "\" width=\"", NumStr((W_1030 - 9D)), "\" height=\"", NumStr((Dd_1031 - 9D)), "\" stroke-width=\"", ToStr(Call(w_1046, V.Undef, ((V)(3.2)))), "\"/><rect x=\"", NumStr((((-W_1030) / 2D) + 10D)), "\" y=\"", NumStr((((-Dd_1031) / 2D) + 10D)), "\" width=\"", NumStr((W_1030 - 20D)), "\" height=\"", NumStr((Dd_1031 - 20D)), "\" stroke-width=\"", ToStr(Call(w_1046, V.Undef, ((V)(0.9)))), "\"/><rect x=\"", NumStr((((-W_1030) / 2D) + 13D)), "\" y=\"", NumStr((((-Dd_1031) / 2D) + 13D)), "\" width=\"", NumStr((W_1030 - 26D)), "\" height=\"", NumStr((Dd_1031 - 26D)), "\" stroke-width=\"", ToStr(Call(w_1046, V.Undef, ((V)(0.5)))), "\"/>"));
InvokeC(Arr(Arr(((V)((-1D))), ((V)((-1D)))), Arr(((V)(1D)), ((V)((-1D)))), Arr(((V)((-1D))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))), "forEach", ref _mc1069[44], Fn((V _arrowThis1068, int _argc1057, V _a1059, V _a1060, V _a1061, V _a1062, V[] _rest1058) => {
V sx_1065 = default;
V sz_1067 = default;
{ V _t1063 = ListOf(_a1059);
{ V _t1064 = GetIdx(_t1063, 0D);
sx_1065 = _t1064; }
{ V _t1066 = GetIdx(_t1063, 1D);
sz_1067 = _t1066; }
}
return ((V)(g_1047.S(string.Concat("<g transform=\"translate(", NumStr((ToNum(sx_1065) * ((W_1030 / 2D) - 13D))), " ", NumStr((ToNum(sz_1067) * ((Dd_1031 / 2D) - 13D))), ") scale(", NumStr((-ToNum(sx_1065))), " ", NumStr((-ToNum(sz_1067))), ")\"><path d=\"M0 18V0H18M4 13V8H8V4H13\" stroke-width=\"", ToStr(Call(w_1046, V.Undef, ((V)(1.2)))), "\"/><path d=\"M4 4h3v3h-3z\" fill=\"", ToStr(fl_1043), "\" stroke=\"none\"/></g>")).Str));
}, 1, "", true));
g_1047.S(string.Concat("<circle r=\"27\" stroke-width=\"", ToStr(Call(w_1046, V.Undef, ((V)(1.6)))), "\"/><circle r=\"23\" stroke-width=\"", ToStr(Call(w_1046, V.Undef, ((V)(0.6)))), "\"/>")).V(InvokeC(Call(rep_25, V.Undef, ((V)(24D)), Fn((V _arrowThis1077, int _argc1070, V i_1076, V _a1073, V _a1074, V _a1075, V[] _rest1071) => {
double a_1078 = 0;
double r1_1079 = 0;
a_1078 = ((ToNum(i_1076) * PI_13) / 12D);
r1_1079 = (NumTruthy((ToNum(i_1076) % 2D)) ? 18D : 22.4);
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_23, V.Undef, ((V)((9D * FdLibm.Cos(a_1078)))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((9D * FdLibm.Sin(a_1078)))))), "L", ToStr(Call(f1_23, V.Undef, ((V)((r1_1079 * FdLibm.Cos(a_1078)))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((r1_1079 * FdLibm.Sin(a_1078)))))), "\" stroke-width=\"", ToStr(Call(w_1046, V.Undef, ((V)((NumTruthy((ToNum(i_1076) % 2D)) ? 0.6 : 1D))))), "\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1069[45], ((V)("")))).S(string.Concat("<circle r=\"7.2\" fill=\"", ToStr(fl_1043), "\" stroke=\"none\"/>"));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1069[46], Fn((V _arrowThis1087, int _argc1080, V sx_1086, V _a1083, V _a1084, V _a1085, V[] _rest1081) => {
return Call(rep_25, V.Undef, ((V)(3D)), Fn((V _arrowThis1095, int _argc1088, V k_1094, V _a1091, V _a1092, V _a1093, V[] _rest1089) => {
return ((V)(g_1047.S(string.Concat("<path d=\"M", NumStr((ToNum(sx_1086) * (52D + (ToNum(k_1094) * 7D)))), " -20L", NumStr((ToNum(sx_1086) * (64D + (ToNum(k_1094) * 7D)))), " 0L", NumStr((ToNum(sx_1086) * (52D + (ToNum(k_1094) * 7D)))), " 20\" stroke-width=\"", ToStr(Call(w_1046, V.Undef, ((V)(1.4)))), "\"/>")).Str));
}, 1, "", true));
}, 1, "", true));
InvokeC(Arr(((V)((-1D))), ((V)(1D))), "forEach", ref _mc1069[48], Fn((V _arrowThis1103, int _argc1096, V sz_1102, V _a1099, V _a1100, V _a1101, V[] _rest1097) => {
MC[] _mc1113 = _mc;
return ((V)(g_1047.S(string.Concat("<g transform=\"translate(0 ", NumStr((ToNum(sz_1102) * ((Dd_1031 / 2D) - 13D))), ") scale(1 ", ToStr(sz_1102), ")\"><path d=\"M-13 0A13 13 0 0 1 13 0M-8.5 0A8.5 8.5 0 0 1 8.5 0\" stroke-width=\"", ToStr(Call(w_1046, V.Undef, ((V)(1D)))), "\"/>", ToStr(InvokeC(Call(rep_25, V.Undef, ((V)(7D)), Fn((V _arrowThis1111, int _argc1104, V i_1110, V _a1107, V _a1108, V _a1109, V[] _rest1105) => {
double a_1112 = 0;
a_1112 = (PI_13 + ((ToNum(Add(i_1110, ((V)(0.5)))) * PI_13) / 7D));
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_23, V.Undef, ((V)((3.4 * FdLibm.Cos(a_1112)))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((3.4 * FdLibm.Sin(a_1112)))))), "L", ToStr(Call(f1_23, V.Undef, ((V)((8D * FdLibm.Cos(a_1112)))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((8D * FdLibm.Sin(a_1112)))))), "\" stroke-width=\"", ToStr(Call(w_1046, V.Undef, ((V)(0.7)))), "\"/>")));
return default;
}, 1, "", true)), "join", ref _mc1113[47], ((V)("")))), "</g>")).Str));
}, 1, "", true));
return ((V)(string.Concat(g_1047.Str, "</g>")));
return default;
}, 3, "", true);
SetC(D_1034, "fx", Fn((V _arrowThis1121, int _argc1114, V ctx_1120, V _a1117, V _a1118, V _a1119, V[] _rest1115) => {
MC[] _mc1134 = _mc;
V C_1122 = default;
V R_1123 = default;
JsStrBuf art_1124 = null;
V s_1125 = default;
C_1122 = Call(cam_15, V.Undef, ctx_1120);
R_1123 = Call(rng_19, V.Undef, ((V)("deco13")));
art_1124 = JsStrBuf.Local(string.Concat(string.Concat("<defs><linearGradient id=\"dgl\" gradientUnits=\"userSpaceOnUse\" x1=\"-60\" y1=\"-40\" x2=\"-20\" y2=\"40\"><stop offset=\"0\" stop-color=\"#fff6c8\" stop-opacity=\"0\"/><stop offset=\"0.5\" stop-color=\"#fff6c8\" stop-opacity=\"0.95\"/><stop offset=\"1\" stop-color=\"#fff6c8\" stop-opacity=\"0\"/><animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"-120 0;-120 0;240 0\" keyTimes=\"0;0.35;1\" dur=\"5s\" repeatCount=\"indefinite\"/></linearGradient></defs>", ""), string.Concat("<rect x=\"", NumStr(((-W_1030) / 2D)), "\" y=\"", NumStr(((-Dd_1031) / 2D)), "\" width=\"", NumStr(W_1030), "\" height=\"", NumStr(Dd_1031), "\" fill=\"#8c1a2b\"/><rect x=\"", NumStr((((-W_1030) / 2D) + 13D)), "\" y=\"", NumStr((((-Dd_1031) / 2D) + 13D)), "\" width=\"", NumStr((W_1030 - 26D)), "\" height=\"", NumStr((Dd_1031 - 26D)), "\" fill=\"#7a1525\"/>")));
art_1124.S("<g filter=\"url(#r13b)\">").V(InvokeC(Call(rep_25, V.Undef, ((V)(12D)), Fn((V _arrowThis1133, int _argc1126, V i_1132, V _a1129, V _a1130, V _a1131, V[] _rest1127) => {
return ((V)(string.Concat("<ellipse cx=\"", ToStr(Call(f1_23, V.Undef, ((V)(((ToNum(Call(R_1123, V.Undef)) - 0.5) * W_1030))))), "\" cy=\"", ToStr(Call(f1_23, V.Undef, ((V)(((ToNum(Call(R_1123, V.Undef)) - 0.5) * Dd_1031))))), "\" rx=\"", ToStr(Call(f1_23, V.Undef, ((V)((10D + (ToNum(Call(R_1123, V.Undef)) * 14D)))))), "\" ry=\"", ToStr(Call(f1_23, V.Undef, ((V)((7D + (ToNum(Call(R_1123, V.Undef)) * 9D)))))), "\" fill=\"", (NumTruthy((ToNum(i_1132) % 2D)) ? "#a02436" : "#5e0f1b"), "\" opacity=\"0.35\"/>")));
}, 1, "", true)), "join", ref _mc1134[49], ((V)("")))).S("</g>");
art_1124.S(string.Concat("<circle r=\"7.2\" fill=\"#d9a441\"/><circle r=\"3.6\" fill=\"#8c1a2b\"/>", ""));
art_1124.S(string.Concat("<g transform=\"translate(0.5 0.7)\" opacity=\"0.7\" filter=\"url(#r13s)\">", ToStr(Call(G_1035, V.Undef, ((V)("#3e0912")), ((V)("#3e0912")))), "</g>")).V(Call(G_1035, V.Undef, ((V)("#d9a441")), ((V)("#d9a441")))).S(string.Concat("<g transform=\"translate(-0.25 -0.3)\" opacity=\"0.45\">", ToStr(Call(G_1035, V.Undef, ((V)("#ffe7a0")), ((V)("none")), ((V)(0.4)))), "</g>")).V(Call(G_1035, V.Undef, ((V)("url(#dgl)")), ((V)("url(#dgl)")))).S(string.Concat("<circle r=\"3.6\" fill=\"#8c1a2b\"/>", ""));
s_1125 = Add(Call(slab_51, V.Undef, C_1122, P_1033, ((V)(T_1032)), ((V)("#6e1220"))), Call(top_52, V.Undef, C_1122, ((V)(T_1032)), Call(face_53, V.Undef, ((V)("dc")), P_1033, ((V)(art_1124.Str)), ((V)(0.24)))));
return Lit(ref _sh[6], _ln[6], DEF13_47, s_1125, InvokeC(C_1122, "bb", ref _mc1134[50], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1135[39]);
return D_1034;
return default;
}, 1, "", true), ref _ic422[40]);
SetC(N_12, "cloud13", Fn((V _arrowThis1143, int _argc1136, V S_1142, V _a1139, V _a1140, V _a1141, V[] _rest1137) => {
IC[] _ic1214 = _ic;
double A_1144 = 0;
double B_1145 = 0;
double T_1146 = 0;
V cl_1147 = default;
V P_1148 = default;
V D_1149 = default;
V spk_1150 = default;
A_1144 = 92D;
B_1145 = 64D;
T_1146 = 3.2;
cl_1147 = Fn((V _arrowThis1158, int _argc1151, V k_1157, V _a1154, V _a1155, V _a1156, V[] _rest1152) => {
return Call(rep_25, V.Undef, ((V)(120D)), FnTup((V _arrowThis1166, int _argc1159, V i_1165, V _a1162, V _a1163, V _a1164, V[] _rest1160) => {
double t_1167 = 0;
double r_1168 = 0;
t_1167 = (((ToNum(i_1165) / 120D) * 2D) * PI_13);
r_1168 = ((0.88 + (0.12 * System.Math.Abs(FdLibm.Sin((4D * t_1167))))) * ToNum(k_1157));
return new Tup(((V)(((A_1144 * r_1168) * FdLibm.Cos(t_1167)))), ((V)(((B_1145 * r_1168) * FdLibm.Sin(t_1167)))));
return default;
}, 1, "", true));
}, 1, "", true);
P_1148 = Call(cl_1147, V.Undef, ((V)(1D)));
D_1149 = Call(RUG_54, V.Undef, ((V)(200D)), ((V)(140D)), Lit(ref _sh[7], _ln[7], ((V)(1D))));
spk_1150 = Fn((V _arrowThis1179, int _argc1169, V x_1175, V z_1176, V r_1177, V b_1178, V[] _rest1170) => {
return ((V)(string.Concat("<path d=\"M", ToStr(Call(f1_23, V.Undef, x_1175)), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(z_1176) - ToNum(r_1177)))))), "Q", ToStr(Call(f1_23, V.Undef, Add(x_1175, ((V)((ToNum(r_1177) * 0.18)))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(z_1176) - (ToNum(r_1177) * 0.18)))))), " ", ToStr(Call(f1_23, V.Undef, Add(x_1175, r_1177))), " ", ToStr(Call(f1_23, V.Undef, z_1176)), "Q", ToStr(Call(f1_23, V.Undef, Add(x_1175, ((V)((ToNum(r_1177) * 0.18)))))), " ", ToStr(Call(f1_23, V.Undef, Add(z_1176, ((V)((ToNum(r_1177) * 0.18)))))), " ", ToStr(Call(f1_23, V.Undef, x_1175)), " ", ToStr(Call(f1_23, V.Undef, Add(z_1176, r_1177))), "Q", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(x_1175) - (ToNum(r_1177) * 0.18)))))), " ", ToStr(Call(f1_23, V.Undef, Add(z_1176, ((V)((ToNum(r_1177) * 0.18)))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(x_1175) - ToNum(r_1177)))))), " ", ToStr(Call(f1_23, V.Undef, z_1176)), "Q", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(x_1175) - (ToNum(r_1177) * 0.18)))))), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(z_1176) - (ToNum(r_1177) * 0.18)))))), " ", ToStr(Call(f1_23, V.Undef, x_1175)), " ", ToStr(Call(f1_23, V.Undef, ((V)((ToNum(z_1176) - ToNum(r_1177)))))), "Z\" fill=\"#ffffff\">", ToStr(Call(an_20, V.Undef, ((V)("opacity")), ((V)("0.2;1;0.2")), ((V)(0.9)), b_1178)), "</path>")));
}, 4, "", true);
SetC(D_1149, "fx", Fn((V _arrowThis1187, int _argc1180, V ctx_1186, V _a1183, V _a1184, V _a1185, V[] _rest1181) => {
MC[] _mc1200 = _mc;
V C_1188 = default;
JsStrBuf art_1189 = null;
V s_1190 = default;
C_1188 = Call(cam_15, V.Undef, ctx_1186);
art_1189 = new JsStrBuf(string.Concat(string.Concat("<defs><linearGradient id=\"csg\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#f6efff\"/><stop offset=\"0.5\" stop-color=\"#e4eaff\"/><stop offset=\"1\" stop-color=\"#fbe4f1\"/></linearGradient>", ""), string.Concat("<linearGradient id=\"csh\" gradientUnits=\"userSpaceOnUse\" x1=\"-60\" y1=\"0\" x2=\"60\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffd6f0\" stop-opacity=\"0\"/><stop offset=\"0.35\" stop-color=\"#ffc8ea\" stop-opacity=\"0.55\"/><stop offset=\"0.65\" stop-color=\"#bfe8ff\" stop-opacity=\"0.55\"/><stop offset=\"1\" stop-color=\"#bfe8ff\" stop-opacity=\"0\"/><animateTransform attributeName=\"gradientTransform\" type=\"translate\" values=\"-150 0;150 0\" dur=\"7s\" repeatCount=\"indefinite\"/></linearGradient>", ""), string.Concat("<linearGradient id=\"csw\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0.5\"/></linearGradient></defs>", ""), string.Concat("<path d=\"", ToStr(Call(dP_50, V.Undef, P_1148)), "\" fill=\"url(#csg)\"/><rect x=\"-100\" y=\"-70\" width=\"200\" height=\"140\" fill=\"url(#csh)\"/>")));
InvokeC(Arr(((V)(0.76)), ((V)(0.52)), ((V)(0.28))), "forEach", ref _mc1200[51], Fn((V _arrowThis1198, int _argc1191, V k_1197, V _a1194, V _a1195, V _a1196, V[] _rest1192) => {
V d_1199 = default;
d_1199 = Call(dP_50, V.Undef, Call(cl_1147, V.Undef, k_1197));
art_1189.S(string.Concat("<path d=\"", ToStr(d_1199), "\" fill=\"none\" stroke=\"#ffffff\" stroke-width=\"0.7\" transform=\"translate(-0.5 -0.6)\"/><path d=\"", ToStr(d_1199), "\" fill=\"none\" stroke=\"#bfb0e2\" stroke-width=\"0.8\"/>"));
return default;
}, 1, "", true));
art_1189.S(string.Concat("<g>", ToStr(Call(at_21, V.Undef, ((V)("translate")), ((V)("-120 0;120 0")), ((V)(4.5)))), "<rect x=\"-16\" y=\"-70\" width=\"16\" height=\"140\" fill=\"url(#csw)\" transform=\"skewX(-12)\"/>")).V(InvokeC(InvokeC(Arr(Arr(((V)((-56D))), ((V)(2.4))), Arr(((V)((-38D))), ((V)(1.6))), Arr(((V)((-20D))), ((V)(2.8))), Arr(((V)((-2D))), ((V)(1.8))), Arr(((V)(16D)), ((V)(2.6))), Arr(((V)(34D)), ((V)(1.5))), Arr(((V)(52D)), ((V)(2.2)))), "map", ref _mc1200[52], Fn((V _arrowThis1213, int _argc1201, V _a1203, V i_1207, V _a1205, V _a1206, V[] _rest1202) => {
V z_1210 = default;
V r_1212 = default;
{ V _t1208 = ListOf(_a1203);
{ V _t1209 = GetIdx(_t1208, 0D);
z_1210 = _t1209; }
{ V _t1211 = GetIdx(_t1208, 1D);
r_1212 = _t1211; }
}
return Call(spk_1150, V.Undef, ((V)(((ToNum(z_1210) * 0.21) - 2D))), z_1210, r_1212, Call(n4_24, V.Undef, ((V)(((-ToNum(i_1207)) * 0.13)))));
}, 2, "", true)), "join", ref _mc1200[53], ((V)("")))).S("</g>");
s_1190 = Add(Call(slab_51, V.Undef, C_1188, P_1148, ((V)(T_1146)), ((V)("#d6cdea"))), Call(top_52, V.Undef, C_1188, ((V)(T_1146)), Call(face_53, V.Undef, ((V)("cl")), P_1148, ((V)(art_1189.Str)), ((V)(0.16)))));
return Lit(ref _sh[8], _ln[8], DEF13_47, s_1190, InvokeC(C_1188, "bb", ref _mc1200[54], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1214[41]);
return D_1149;
return default;
}, 1, "", true), ref _ic422[42]);
SetC(RD_8, "SET13", Lit(ref _sh[19], _ln[19], Lit(ref _sh[9], _ln[9], V.Null, ((V)("conc")), ((V)("Bare grey concrete with saw-cut joints, a long crack with a chipped edge, an old oil stain and paint specks. A black cable and an orange extension cord snake across it, held down with strips of silver duct tape."))), Lit(ref _sh[10], _ln[10], ((V)("tile")), ((V)("Low-pile grey carpet squares laid with the pile turned every other way, a worn path down the middle, one bluer replacement tile and a corner that has started to curl up."))), Lit(ref _sh[11], _ln[11], ((V)("crim")), ((V)("Chasing aisle lights")), ((V)("Plush crimson cinema carpet with a gold diamond pattern. Two aisle strips run toward the screen, with little amber lights that chase forward like in a real theatre."))), Lit(ref _sh[12], _ln[12], ((V)("teak")), ((V)("Glowing guides")), ((V)("Long dark teak planks with soft grain and staggered joints, polished so the screen glow shows in them. Warm LED guide strips are set into both sides with a pulse of light running toward the screen, and the heated floor glows softly."))), Lit(ref _sh[13], _ln[13], ((V)("glass")), ((V)("Bass glow")), ((V)("Dark obsidian glass tiles with tiny stars underneath. Panels light up in waves of cyan, violet and pink with every bass hit."))), Lit(ref _sh[14], _ln[14], ((V)("rag13")), ((V)("Loose thread sways")), ((V)("An oval rag rug braided from strips of old fabric in red, mustard, denim, green, cream and plum. The edge is frayed, and one loose strand sticks out and sways."))), Lit(ref _sh[15], _ln[15], ((V)("film13")), ((V)("A long black nylon runner printed like a film strip: sprocket holes along both edges and eight frames telling a tiny story about a bouncing Squish, ending with THE END. A soft sheen slides across the nylon."))), Lit(ref _sh[16], _ln[16], ((V)("shag13")), ((V)("A thick charcoal shag rug with deep, floppy tufts that spill over the edges. It soaks up sound and light so the room stays dark and quiet."))), Lit(ref _sh[17], _ln[17], ((V)("deco13")), ((V)("Gold shimmer")), ((V)("A hand-tufted crimson rug with a carved gold Art Deco design: a sunburst medallion, stepped corners, fan motifs and chevrons. A soft shimmer runs across the gold."))), Lit(ref _sh[18], _ln[18], ((V)("cloud13")), ((V)("Self-cleaning sparkle")), ((V)("A cloud-shaped silk rug with quilted sound-soaking channels. Its pearly sheen shifts between pink and blue, and a sweep of sparkles keeps gliding across it to clean it.")))), ref _ic422[43]);
edit12_55 = GetC(RD_8, "edit", ref _ic422[44]);
SetC(RD_8, "edit", Fn((V _arrowThis1222, int _argc1215, V rows_1221, V _a1218, V _a1219, V _a1220, V[] _rest1216) => {
MC[] _mc1232 = _mc;
return InvokeC(Call(edit12_55, V.Undef, rows_1221), "map", ref _mc1232[55], Fn((V _arrowThis1230, int _argc1223, V r_1229, V _a1226, V _a1227, V _a1228, V[] _rest1224) => {
IC[] _ic1231 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET13", ref _ic1231[47]), GetC(r_1229, "id", ref _ic1231[48]))) ? Object_assign(NewObj(0).V, r_1229, GetK(GetC(RD_8, "SET13", ref _ic1231[45]), GetC(r_1229, "id", ref _ic1231[46]))) : r_1229);
}, 1, "", true));
}, 1, "", true), ref _ic422[49]);
SetC(RD_8, "H13", Lit(ref _sh[20], _ln[20], px_30, quad_34, lineUV_35, crv_36, fblot_39, FL_38, slab_51, top_52, face_53, ellP_48, rrP_49, dP_50), ref _ic422[50]);
SetC(RD_8, "PLUS13", ((V)(1D)), ref _ic422[51]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
