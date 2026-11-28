// reno-plus10.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus10_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("play", "");
        // f1 (reno-plus10.js:11), called directly
        static double H204(double v_205) { return (Round((v_205 * 100D)) / 100D); }
        // n4 (reno-plus10.js:11), called directly
        static double H615(double v_432) { return (Round((v_432 * 10000D)) / 10000D); }
        static readonly IC[] _ic = new IC[238];
        public static void Run()
        {
Call(Named(boot_414 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
V RD_8 = default;
V X_9 = default;
V K_10 = default;
V slab_11 = default;
V shade_12 = default;
V mix_13 = default;
V N_14 = default;
double PI_15 = 0;
V f1_16 = default;
V n4_17 = default;
V rep_18 = default;
V P2_19 = default;
V add_20 = default;
V sub_21 = default;
V mul_22 = default;
V dot_23 = default;
V cross_24 = default;
V nrm_25 = default;
V mtx_26 = default;
V hull_27 = default;
V pth_28 = default;
V hash_29 = default;
V rng_30 = default;
V isPlay_31 = default;
V B_32 = default;
V an_33 = default;
V at_34 = default;
V SPL_35 = default;
V FONT_36 = default;
V DEF10_37 = default;
double UID_38 = 0;
V cam_39 = default;
V lit_40 = default;
V vis_41 = default;
V FR_42 = default;
V tanF_43 = default;
V shadow_44 = default;
V yawA_45 = default;
V PAT_46 = default;
V I3_47 = default;
V box3_48 = default;
V CYS_49 = default;
V cyl3_50 = default;
V sph_51 = default;
V KV_52 = default;
V flip_53 = default;
V easeA_54 = default;
V mist_55 = default;
V CANS_56 = default;
V canTop_57 = default;
V can3_58 = default;
V PUFF_59 = default;
V puffAt_60 = default;
V OPEN_61 = default;
V edit9_62 = default;
if (_self1.IsNullish) _self1 = GlobalV;
cam_39 = Fn((V _self63, int _argc64, V ctx_70, V _a67, V _a68, V _a69, V[] _rest65) => {
V p0_71 = default;
Tup o_72 = default;
Tup e1_73 = default;
Tup e2_74 = default;
Tup e3_75 = default;
V Xr_76 = default;
V Yr_77 = default;
V v_78 = default;
V rt_79 = default;
V L_80 = default;
V C_81 = default;
if (_self63.IsNullish) _self63 = GlobalV;
p0_71 = GetC(ctx_70, "p", ref _ic[0]);
o_72 = CallT(p0_71, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
e1_73 = CallT(p0_71, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D)));
e2_74 = CallT(p0_71, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D)));
e3_75 = CallT(p0_71, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)));
Xr_76 = Arr(((V)((ToNum(e1_73.Get(0)) - ToNum(o_72.Get(0))))), ((V)((ToNum(e2_74.Get(0)) - ToNum(o_72.Get(0))))), ((V)((ToNum(e3_75.Get(0)) - ToNum(o_72.Get(0))))));
Yr_77 = Arr(((V)((ToNum(e1_73.Get(1)) - ToNum(o_72.Get(1))))), ((V)((ToNum(e2_74.Get(1)) - ToNum(o_72.Get(1))))), ((V)((ToNum(e3_75.Get(1)) - ToNum(o_72.Get(1))))));
v_78 = Call(nrm_25, V.Undef, Call(cross_24, V.Undef, Xr_76, Yr_77));
if (LtN(GetIdx(v_78, 1D), 0D)) {
v_78 = Call(mul_22, V.Undef, v_78, ((V)((-1D))));
}
rt_79 = Call(nrm_25, V.Undef, Arr(GetIdx(Xr_76, 0D), ((V)(0D)), GetIdx(Xr_76, 2D)));
L_80 = Call(nrm_25, V.Undef, Call(add_20, V.Undef, Call(add_20, V.Undef, Call(mul_22, V.Undef, rt_79, ((V)((-0.7)))), Arr(((V)(0D)), ((V)(1.2)), ((V)(0D)))), Call(mul_22, V.Undef, v_78, ((V)(0.55)))));
C_81 = NewObj(8).Put("v", v_78).Put("rt", rt_79).Put("L", L_80).Put("k", ((V)(Hypot(ToNum(GetIdx(Xr_76, 0D)), ToNum(GetIdx(Xr_76, 2D)))))).Put("id", ((V)(JsStrBuf.Begin().S("q").N(++UID_38).S("_").End()))).Put("n", ((V)(0D))).Put("b", Arr(((V)(1000000000D)), ((V)(1000000000D)), ((V)((-1000000000D))), ((V)((-1000000000D))))).Put("S", GetC(ctx_70, "S", ref _ic[1])).V;
Set(C_81, "p", Fn((V _arrowThis91, int _argc82, V x_88, V y_89, V z_90, V _a87, V[] _rest83) => {
V q_92 = default;
q_92 = Call(p0_71, V.Undef, x_88, y_89, z_90);
if (Lt(GetIdx(q_92, 0D), GetIdx(GetC(C_81, "b", ref _ic[2]), 0D))) {
SetIdx(GetC(C_81, "b", ref _ic[3]), 0D, GetIdx(q_92, 0D));
}
if (Lt(GetIdx(q_92, 1D), GetIdx(GetC(C_81, "b", ref _ic[4]), 1D))) {
SetIdx(GetC(C_81, "b", ref _ic[5]), 1D, GetIdx(q_92, 1D));
}
if (Gt(GetIdx(q_92, 0D), GetIdx(GetC(C_81, "b", ref _ic[6]), 2D))) {
SetIdx(GetC(C_81, "b", ref _ic[7]), 2D, GetIdx(q_92, 0D));
}
if (Gt(GetIdx(q_92, 1D), GetIdx(GetC(C_81, "b", ref _ic[8]), 3D))) {
SetIdx(GetC(C_81, "b", ref _ic[9]), 3D, GetIdx(q_92, 1D));
}
return q_92;
return default;
}, 3, "", true));
Set(C_81, "P", Fn((V _arrowThis100, int _argc93, V q_99, V _a96, V _a97, V _a98, V[] _rest94) => {
return InvokeC(C_81, "p", ref _ic[10], GetIdx(q_99, 0D), GetIdx(q_99, 1D), GetIdx(q_99, 2D));
}, 1, "", true));
Set(C_81, "bb", Fn((V _arrowThis108, int _argc101, V m_107, V _a104, V _a105, V _a106, V[] _rest102) => {
return Arr(((V)((ToNum(GetIdx(GetC(C_81, "b", ref _ic[11]), 0D)) - ToNum(m_107)))), ((V)((ToNum(GetIdx(GetC(C_81, "b", ref _ic[12]), 1D)) - ToNum(m_107)))), Add(GetIdx(GetC(C_81, "b", ref _ic[13]), 2D), m_107), Add(GetIdx(GetC(C_81, "b", ref _ic[14]), 3D), m_107));
}, 1, "", true));
Set(C_81, "u", Fn((V _arrowThis116, int _argc109, V s_115, V _a112, V _a113, V _a114, V[] _rest110) => {
return Add(Add(GetC(C_81, "id", ref _ic[15]), s_115), ((V)(IncM(C_81, "n", 1D, true))));
}, 1, "", true));
Set(C_81, "thV", ((V)(FdLibm.Atan2(ToNum(GetIdx(v_78, 0D)), ToNum(GetIdx(v_78, 2D))))));
return C_81;
return default;
}, 1, "cam", false);
box3_48 = Fn((V _self117, int _argc118, V C_124, V o_125, V _a122, V _a123, V[] _rest119) => {
V A_126 = default;
V c_127 = default;
V w_128 = default;
V h_129 = default;
V d_130 = default;
double hw_131 = 0;
double hd_132 = 0;
double r_133 = 0;
V col_134 = default;
V dec_135 = default;
V skip_136 = default;
V F0_137 = default;
V P_138 = default;
V Vd_139 = default;
V pat_140 = default;
V tp_141 = default;
V op_142 = default;
V gl_143 = default;
JsStrBuf s_144 = null;
V rrp_145 = default;
V cap_146 = default;
if (_self117.IsNullish) _self117 = GlobalV;
A_126 = (GetC(o_125, "ax", ref _ic[16]) is var _t147 && Truthy(_t147) ? _t147 : I3_47);
c_127 = GetC(o_125, "c", ref _ic[17]);
w_128 = GetC(o_125, "w", ref _ic[18]);
h_129 = GetC(o_125, "h", ref _ic[19]);
d_130 = GetC(o_125, "d", ref _ic[20]);
hw_131 = (ToNum(w_128) / 2D);
hd_132 = (ToNum(d_130) / 2D);
r_133 = Max(0D, Min(ToNum((GetC(o_125, "r", ref _ic[21]) is var _t148 && Truthy(_t148) ? _t148 : ((V)(0D)))), (hw_131 - 0.05), (hd_132 - 0.05)));
col_134 = GetC(o_125, "col", ref _ic[22]);
dec_135 = (GetC(o_125, "dec", ref _ic[23]) is var _t149 && Truthy(_t149) ? _t149 : NewObj(0).V);
skip_136 = (GetC(o_125, "skip", ref _ic[24]) is var _t150 && Truthy(_t150) ? _t150 : NewObj(0).V);
F0_137 = (GetC(o_125, "f", ref _ic[25]) is var _t151 && Truthy(_t151) ? _t151 : ((V)(1D)));
P_138 = FnTup((V _arrowThis161, int _argc152, V u_158, V v_159, V s_160, V _a157, V[] _rest153) => {
return CallT(add_20, V.Undef, c_127, Call(add_20, V.Undef, Call(add_20, V.Undef, Call(mul_22, V.Undef, GetIdx(A_126, 0D), u_158), Call(mul_22, V.Undef, GetIdx(A_126, 1D), v_159)), Call(mul_22, V.Undef, GetIdx(A_126, 2D), s_160)));
}, 3, "", true);
Vd_139 = Call(mul_22, V.Undef, GetIdx(A_126, 1D), ((V)((-1D))));
pat_140 = GetK(PAT_46, GetC(o_125, "mat", ref _ic[26]));
tp_141 = (SEq(GetC(o_125, "tpat", ref _ic[28]), V.Undef) ? pat_140 : GetK(PAT_46, GetC(o_125, "tpat", ref _ic[27])));
op_142 = ((V)((GetC(o_125, "op", ref _ic[30]).IsNullish ? "" : string.Concat(" opacity=\"", ToStr(GetC(o_125, "op", ref _ic[29])), "\""))));
gl_143 = (GetC(o_125, "gl", ref _ic[31]) is var _t162 && Truthy(_t162) ? _t162 : ((V)(0D)));
s_144 = new JsStrBuf("");
if ((r_133 > 0.05)) {
InvokeC(Arr(Arr(((V)(1D)), ((V)(1D)), ((V)(0D))), Arr(((V)(1D)), ((V)((-1D))), ((V)(1D))), Arr(((V)((-1D))), ((V)((-1D))), ((V)(2D))), Arr(((V)((-1D))), ((V)(1D)), ((V)(3D)))), "forEach", ref _ic[34], Fn((V _arrowThis176, int _argc163, V _a165, V _a166, V _a167, V _a168, V[] _rest164) => {
double cu_177 = 0;
double cs_178 = 0;
V su_171 = default;
V ss_173 = default;
V qd_175 = default;
{ V _t169 = ListOf(_a165);
{ V _t170 = GetIdx(_t169, 0D);
su_171 = _t170; }
{ V _t172 = GetIdx(_t169, 1D);
ss_173 = _t172; }
{ V _t174 = GetIdx(_t169, 2D);
qd_175 = _t174; }
}
cu_177 = (ToNum(su_171) * (hw_131 - r_133));
cs_178 = (ToNum(ss_173) * (hd_132 - r_133));
{
double i_179 = 0;
i_179 = 0D;
while (true) {
if (!((i_179 < 4D))) break;
double a0_181 = 0;
double a1_182 = 0;
double am_183 = 0;
V n_184 = default;
Tup q0_185 = default;
Tup q1_186 = default;
V fc_187 = default;
a0_181 = ((ToNum(Add(qd_175, ((V)((i_179 / 4D))))) * PI_15) / 2D);
a1_182 = ((ToNum(Add(qd_175, ((V)(((i_179 + 1D) / 4D))))) * PI_15) / 2D);
am_183 = ((a0_181 + a1_182) / 2D);
n_184 = Call(nrm_25, V.Undef, Call(add_20, V.Undef, Call(mul_22, V.Undef, GetIdx(A_126, 0D), ((V)(FdLibm.Sin(am_183)))), Call(mul_22, V.Undef, GetIdx(A_126, 2D), ((V)(FdLibm.Cos(am_183))))));
if (!(Truthy(Call(vis_41, V.Undef, C_124, n_184)))) {
goto _cont180;
}
q0_185 = new Tup(((V)((cu_177 + (r_133 * FdLibm.Sin(a0_181))))), ((V)((cs_178 + (r_133 * FdLibm.Cos(a0_181))))));
q1_186 = new Tup(((V)((cu_177 + (r_133 * FdLibm.Sin(a1_182))))), ((V)((cs_178 + (r_133 * FdLibm.Cos(a1_182))))));
fc_187 = Call(shade_12, V.Undef, col_134, ((V)((ToNum(Call(lit_40, V.Undef, C_124, n_184)) * ToNum(F0_137)))));
s_144.S(string.Concat("<path d=\"", ToStr(Call(pth_28, V.Undef, InvokeC(Arr(Call(P_138, V.Undef, q0_185.Get(0), h_129, q0_185.Get(1)), Call(P_138, V.Undef, q1_186.Get(0), h_129, q1_186.Get(1)), Call(P_138, V.Undef, q1_186.Get(0), ((V)(0D)), q1_186.Get(1)), Call(P_138, V.Undef, q0_185.Get(0), ((V)(0D)), q0_185.Get(1))), "map", ref _ic[33], GetC(C_124, "P", ref _ic[32])))), "\" fill=\"", ToStr(fc_187), "\" stroke=\"", ToStr(fc_187), "\" stroke-width=\"0.3\"", ToStr(op_142), "/>"));
_cont180: ;
i_179++;
}
}
return default;
}, 1, "", true));
}
InvokeC(Arr(NewObj(5).Put("k", ((V)("f"))).Put("n", GetIdx(A_126, 2D)).Put("O", Call(P_138, V.Undef, ((V)((-hw_131))), h_129, ((V)(hd_132)))).Put("U", GetIdx(A_126, 0D)).Put("W", w_128).V, NewObj(5).Put("k", ((V)("r"))).Put("n", GetIdx(A_126, 0D)).Put("O", Call(P_138, V.Undef, ((V)(hw_131)), h_129, ((V)(hd_132)))).Put("U", Call(mul_22, V.Undef, GetIdx(A_126, 2D), ((V)((-1D))))).Put("W", d_130).V, NewObj(5).Put("k", ((V)("b"))).Put("n", Call(mul_22, V.Undef, GetIdx(A_126, 2D), ((V)((-1D))))).Put("O", Call(P_138, V.Undef, ((V)(hw_131)), h_129, ((V)((-hd_132))))).Put("U", Call(mul_22, V.Undef, GetIdx(A_126, 0D), ((V)((-1D))))).Put("W", w_128).V, NewObj(5).Put("k", ((V)("l"))).Put("n", Call(mul_22, V.Undef, GetIdx(A_126, 0D), ((V)((-1D))))).Put("O", Call(P_138, V.Undef, ((V)((-hw_131))), h_129, ((V)((-hd_132))))).Put("U", GetIdx(A_126, 2D)).Put("W", d_130).V), "forEach", ref _ic[48], Fn((V _arrowThis195, int _argc188, V F_194, V _a191, V _a192, V _a193, V[] _rest189) => {
V fc_196 = default;
double x0_197 = 0;
double W_198 = 0;
V ho_199 = default;
V shp_200 = default;
V fl_201 = default;
if (Truthy((GetK(skip_136, GetC(F_194, "k", ref _ic[35])) is var _t202 && Truthy(_t202) ? _t202 : (!(Truthy(Call(vis_41, V.Undef, C_124, GetC(F_194, "n", ref _ic[36])))) ? V.True : V.False)))) {
return default;
}
fc_196 = Call(shade_12, V.Undef, col_134, ((V)((ToNum(Call(lit_40, V.Undef, C_124, GetC(F_194, "n", ref _ic[37]))) * ToNum(F0_137)))));
x0_197 = r_133;
W_198 = (ToNum(GetC(F_194, "W", ref _ic[38])) - (2D * r_133));
ho_199 = (GetC(o_125, "hole", ref _ic[39]) is var _t203 && !Truthy(_t203) ? _t203 : GetK(GetC(o_125, "hole", ref _ic[40]), GetC(F_194, "k", ref _ic[41])));
shp_200 = ((V)(string.Concat(string.Concat("M", NumStr(H204(x0_197)), " 0H", NumStr(H204((x0_197 + W_198))), "V", NumStr(H204(ToNum(h_129))), "H", NumStr(H204(x0_197)), "Z"), (Truthy(ho_199) ? string.Concat("M", NumStr(H204(ToNum(GetIdx(ho_199, 0D)))), " ", NumStr(H204(ToNum(GetIdx(ho_199, 1D)))), "V", NumStr(H204((ToNum(h_129) - ToNum(GetIdx(ho_199, 3D))))), "H", NumStr(H204((ToNum(GetC(F_194, "W", ref _ic[42])) - ToNum(GetIdx(ho_199, 2D))))), "V", NumStr(H204(ToNum(GetIdx(ho_199, 1D)))), "Z") : ""))));
fl_201 = Fn((V _arrowThis213, int _argc206, V u_212, V _a209, V _a210, V _a211, V[] _rest207) => {
return ((V)(string.Concat("<path d=\"", ToStr(shp_200), "\" fill=\"", ToStr(u_212), "\" fill-rule=\"evenodd\"/>")));
}, 1, "", true);
s_144.S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_124, GetC(F_194, "O", ref _ic[43]), GetC(F_194, "U", ref _ic[44]), Vd_139)), "\"", ToStr(op_142), "><path d=\"", ToStr(shp_200), "\" fill=\"", ToStr(fc_196), "\" fill-rule=\"evenodd\"", (Truthy(ho_199) ? "" : string.Concat(" stroke=\"", ToStr(fc_196), "\" stroke-width=\"0.25\"")), "/>")).V(Call(fl_201, V.Undef, ((V)("url(#m10v)")))).V((Truthy(pat_140) ? Call(fl_201, V.Undef, ((V)(string.Concat("url(#", ToStr(pat_140), ")")))) : ((V)("")))).S((Truthy(gl_143) ? string.Concat("<g opacity=\"", ToStr(gl_143), "\">", ToStr(Call(fl_201, V.Undef, ((V)("url(#m10s)")))), "</g>") : "")).S((!SEqN(GetC(o_125, "edge", ref _ic[46]), 0D) ? string.Concat("<path d=\"M", NumStr(H204(x0_197)), " 0.3H", NumStr(H204((x0_197 + W_198))), "\" stroke=\"#ffffff\" stroke-opacity=\"", ToStr((GetC(o_125, "edge", ref _ic[45]) is var _t214 && Truthy(_t214) ? _t214 : ((V)(0.35)))), "\" stroke-width=\"0.45\"/>") : "")).V((GetK(dec_135, GetC(F_194, "k", ref _ic[47])) is var _t215 && Truthy(_t215) ? _t215 : ((V)("")))).S("</g>");
return default;
}, 1, "", true));
rrp_145 = Fn((V _arrowThis225, int _argc216, V W_222, V Dd_223, V th_224, V _a221, V[] _rest217) => {
return ((V)(string.Concat(string.Concat("M", NumStr(H204(r_133)), " 0H", NumStr(H204((ToNum(W_222) - r_133))), "Q", NumStr(H204(ToNum(W_222))), " 0 ", NumStr(H204(ToNum(W_222))), " ", NumStr(H204(r_133)), "V", NumStr(H204((ToNum(Dd_223) - r_133))), "Q", NumStr(H204(ToNum(W_222))), " ", NumStr(H204(ToNum(Dd_223))), " ", NumStr(H204((ToNum(W_222) - r_133))), " ", NumStr(H204(ToNum(Dd_223))), "H", NumStr(H204(r_133)), "Q0 ", NumStr(H204(ToNum(Dd_223))), " 0 ", NumStr(H204((ToNum(Dd_223) - r_133))), "V", NumStr(H204(r_133)), "Q0 0 ", NumStr(H204(r_133)), " 0Z"), (Truthy(th_224) ? string.Concat("M", ToStr(th_224), " ", ToStr(th_224), "V", NumStr(H204((ToNum(Dd_223) - ToNum(th_224)))), "H", NumStr(H204((ToNum(W_222) - ToNum(th_224)))), "V", ToStr(th_224), "Z") : ""))));
}, 3, "", true);
cap_146 = Fn((V _arrowThis236, int _argc226, V n_232, V M_233, V k_234, V th_235, V[] _rest227) => {
V fc_237 = default;
V sh_238 = default;
V fl_239 = default;
fc_237 = Call(shade_12, V.Undef, col_134, ((V)((ToNum(Call(lit_40, V.Undef, C_124, n_232)) * ToNum(F0_137)))));
sh_238 = Call(rrp_145, V.Undef, w_128, d_130, th_235);
fl_239 = Fn((V _arrowThis247, int _argc240, V u_246, V _a243, V _a244, V _a245, V[] _rest241) => {
return ((V)(string.Concat("<path d=\"", ToStr(sh_238), "\" fill=\"", ToStr(u_246), "\" fill-rule=\"evenodd\"/>")));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S(string.Concat("<g transform=\"", ToStr(M_233), "\"", ToStr(op_142), ">")).V(Call(fl_239, V.Undef, fc_237)).V(Call(fl_239, V.Undef, ((V)("url(#m10t)")))).V((Truthy(tp_141) ? Call(fl_239, V.Undef, ((V)(string.Concat("url(#", ToStr(tp_141), ")")))) : ((V)("")))).S((Truthy(gl_143) ? string.Concat("<g opacity=\"", ToStr(gl_143), "\">", ToStr(Call(fl_239, V.Undef, ((V)("url(#m10s)")))), "</g>") : "")).V((GetK(dec_135, k_234) is var _t248 && Truthy(_t248) ? _t248 : ((V)("")))).S("</g>").End()));
return default;
}, 4, "", true);
if (Truthy(((!(Truthy(GetC(skip_136, "t", ref _ic[49]))) ? V.True : V.False) is var _t249 && !Truthy(_t249) ? _t249 : Call(vis_41, V.Undef, C_124, GetIdx(A_126, 1D))))) {
s_144.V(Call(cap_146, V.Undef, GetIdx(A_126, 1D), Call(FR_42, V.Undef, C_124, Call(P_138, V.Undef, ((V)((-hw_131))), h_129, ((V)((-hd_132)))), GetIdx(A_126, 0D), GetIdx(A_126, 2D)), ((V)("t")), (GetC(o_125, "hole", ref _ic[50]) is var _t250 && !Truthy(_t250) ? _t250 : GetC(GetC(o_125, "hole", ref _ic[51]), "t", ref _ic[52]))));
}
if (Truthy(((!(Truthy(GetC(skip_136, "u", ref _ic[53]))) ? V.True : V.False) is var _t251 && !Truthy(_t251) ? _t251 : Call(vis_41, V.Undef, C_124, Call(mul_22, V.Undef, GetIdx(A_126, 1D), ((V)((-1D)))))))) {
s_144.V(Call(cap_146, V.Undef, Call(mul_22, V.Undef, GetIdx(A_126, 1D), ((V)((-1D)))), Call(FR_42, V.Undef, C_124, Call(P_138, V.Undef, ((V)((-hw_131))), ((V)(0D)), ((V)(hd_132))), GetIdx(A_126, 0D), Call(mul_22, V.Undef, GetIdx(A_126, 2D), ((V)((-1D))))), ((V)("u"))));
}
if (!SEqN(GetC(o_125, "ol", ref _ic[54]), 0D)) {
V sec_252 = default;
V pts_253 = default;
sec_252 = ((r_133 > 0.05) ? Call(rep_18, V.Undef, ((V)(16D)), FnTup((V _arrowThis261, int _argc254, V i_260, V _a257, V _a258, V _a259, V[] _rest255) => {
double qd_262 = 0;
double a_263 = 0;
qd_262 = System.Math.Floor((ToNum(i_260) / 4D));
a_263 = (((qd_262 + ((ToNum(i_260) % 4D) / 3D)) * PI_15) / 2D);
return new Tup(((V)(((ToNum(GetIdx(Arr(((V)(1D)), ((V)(1D)), ((V)((-1D))), ((V)((-1D)))), qd_262)) * (hw_131 - r_133)) + (r_133 * FdLibm.Sin(a_263))))), ((V)(((ToNum(GetIdx(Arr(((V)(1D)), ((V)((-1D))), ((V)((-1D))), ((V)(1D))), qd_262)) * (hd_132 - r_133)) + (r_133 * FdLibm.Cos(a_263))))));
return default;
}, 1, "", true)) : Arr(Arr(((V)(hw_131)), ((V)(hd_132))), Arr(((V)(hw_131)), ((V)((-hd_132)))), Arr(((V)((-hw_131))), ((V)((-hd_132)))), Arr(((V)((-hw_131))), ((V)(hd_132)))));
pts_253 = Arr();
InvokeC(Arr(((V)(0D)), h_129), "forEach", ref _ic[58], Fn((V _arrowThis271, int _argc264, V v_270, V _a267, V _a268, V _a269, V[] _rest265) => {
return InvokeC(sec_252, "forEach", ref _ic[57], Fn((V _arrowThis279, int _argc272, V q_278, V _a275, V _a276, V _a277, V[] _rest273) => {
return InvokeC(pts_253, "push", ref _ic[56], InvokeC(C_124, "P", ref _ic[55], Call(P_138, V.Undef, GetIdx(q_278, 0D), v_270, GetIdx(q_278, 1D))));
}, 1, "", true));
}, 1, "", true));
s_144.S(string.Concat("<path d=\"", ToStr(Call(pth_28, V.Undef, Call(hull_27, V.Undef, pts_253))), "\" fill=\"none\" stroke=\"", ToStr((GetC(o_125, "olc", ref _ic[59]) is var _t280 && Truthy(_t280) ? _t280 : Call(shade_12, V.Undef, col_134, ((V)(0.4))))), "\" stroke-width=\"", ToStr((GetC(o_125, "olw", ref _ic[60]) is var _t281 && Truthy(_t281) ? _t281 : ((V)(0.5)))), "\" stroke-opacity=\"", ToStr((GetC(o_125, "olo", ref _ic[61]) is var _t282 && Truthy(_t282) ? _t282 : ((V)(0.75)))), "\" stroke-linejoin=\"round\"/>"));
}
return ((V)(s_144.Str));
return default;
}, 2, "box3", false);
cyl3_50 = Fn((V _self283, int _argc284, V C_290, V a_291, V b_292, V r_293, V[] _rest285) => {
V r2_296 = default;
V dz_297 = default;
V @ref_298 = default;
V e1_299 = default;
V e2_300 = default;
V n_301 = default;
V ring_302 = default;
V RA_303 = default;
V RB_304 = default;
V A2_305 = default;
V B2_306 = default;
double dx_307 = 0;
double dy_308 = 0;
double dl_309 = 0;
double nx_310 = 0;
double ny_311 = 0;
double cx_312 = 0;
double cy_313 = 0;
V H_314 = default;
double m_315 = 0;
V id_316 = default;
V f0_317 = default;
V op_318 = default;
JsStrBuf s_319 = null;
V dv_320 = default;
V capB_321 = default;
V cn_322 = default;
V cq_323 = default;
V cr_324 = default;
V CR_325 = default;
V col_294 = default;
V o_295 = default;
if (_self283.IsNullish) _self283 = GlobalV;
col_294 = (_argc284 > 4 ? _rest285[0] : V.Undef);
o_295 = (_argc284 > 5 ? _rest285[1] : V.Undef);
o_295 = (o_295 is var _t326 && Truthy(_t326) ? _t326 : NewObj(0).V);
r2_296 = (GetC(o_295, "r2", ref _ic[63]).IsNullish ? r_293 : GetC(o_295, "r2", ref _ic[62]));
dz_297 = Call(nrm_25, V.Undef, Call(sub_21, V.Undef, b_292, a_291));
@ref_298 = ((System.Math.Abs(ToNum(GetIdx(dz_297, 1D))) < 0.9) ? Arr(((V)(0D)), ((V)(1D)), ((V)(0D))) : Arr(((V)(1D)), ((V)(0D)), ((V)(0D))));
e1_299 = Call(nrm_25, V.Undef, Call(cross_24, V.Undef, dz_297, @ref_298));
e2_300 = Call(cross_24, V.Undef, dz_297, e1_299);
n_301 = (GetC(o_295, "n", ref _ic[64]) is var _t327 && Truthy(_t327) ? _t327 : ((V)(28D)));
ring_302 = Fn((V _arrowThis336, int _argc328, V q_334, V rr_335, V _a332, V _a333, V[] _rest329) => {
return Call(rep_18, V.Undef, n_301, Fn((V _arrowThis344, int _argc337, V i_343, V _a340, V _a341, V _a342, V[] _rest338) => {
double t_345 = 0;
t_345 = (((ToNum(i_343) / ToNum(n_301)) * 2D) * PI_15);
return InvokeC(C_290, "P", ref _ic[65], Call(add_20, V.Undef, q_334, Call(add_20, V.Undef, Call(mul_22, V.Undef, e1_299, ((V)((FdLibm.Cos(t_345) * ToNum(rr_335))))), Call(mul_22, V.Undef, e2_300, ((V)((FdLibm.Sin(t_345) * ToNum(rr_335))))))));
return default;
}, 1, "", true));
}, 2, "", true);
RA_303 = Call(ring_302, V.Undef, a_291, r_293);
RB_304 = Call(ring_302, V.Undef, b_292, r2_296);
A2_305 = InvokeC(C_290, "P", ref _ic[66], a_291);
B2_306 = InvokeC(C_290, "P", ref _ic[67], b_292);
dx_307 = (ToNum(GetIdx(B2_306, 0D)) - ToNum(GetIdx(A2_305, 0D)));
dy_308 = (ToNum(GetIdx(B2_306, 1D)) - ToNum(GetIdx(A2_305, 1D)));
dl_309 = Hypot(dx_307, dy_308);
nx_310 = (-0.6);
ny_311 = (-0.8);
if ((dl_309 > 0.05)) {
nx_310 = ((-dy_308) / dl_309);
ny_311 = (dx_307 / dl_309);
if ((((nx_310 * (-0.6)) + (ny_311 * (-0.8))) < 0D)) {
nx_310 = (-nx_310);
ny_311 = (-ny_311);
}
}
cx_312 = (ToNum(Add(GetIdx(A2_305, 0D), GetIdx(B2_306, 0D))) / 2D);
cy_313 = (ToNum(Add(GetIdx(A2_305, 1D), GetIdx(B2_306, 1D))) / 2D);
H_314 = Call(hull_27, V.Undef, InvokeC(RA_303, "concat", ref _ic[68], RB_304));
m_315 = 0.2;
InvokeC(H_314, "forEach", ref _ic[69], Fn((V _arrowThis353, int _argc346, V q_352, V _a349, V _a350, V _a351, V[] _rest347) => {
return ((V)((m_315 = Max(m_315, System.Math.Abs((((ToNum(GetIdx(q_352, 0D)) - cx_312) * nx_310) + ((ToNum(GetIdx(q_352, 1D)) - cy_313) * ny_311)))))));
}, 1, "", true));
id_316 = InvokeC(C_290, "u", ref _ic[70], ((V)("c")));
f0_317 = (GetC(o_295, "f", ref _ic[71]) is var _t354 && Truthy(_t354) ? _t354 : ((V)(1D)));
op_318 = ((V)((GetC(o_295, "op", ref _ic[73]).IsNullish ? "" : string.Concat(" opacity=\"", ToStr(GetC(o_295, "op", ref _ic[72])), "\""))));
s_319 = JsStrBuf.Local(string.Concat("<defs><linearGradient id=\"", ToStr(id_316), "\" gradientUnits=\"userSpaceOnUse\" x1=\"", NumStr(H204((cx_312 + (nx_310 * m_315)))), "\" y1=\"", NumStr(H204((cy_313 + (ny_311 * m_315)))), "\" x2=\"", NumStr(H204((cx_312 - (nx_310 * m_315)))), "\" y2=\"", NumStr(H204((cy_313 - (ny_311 * m_315)))), "\">", ToStr(InvokeC(InvokeC((GetK(CYS_49, GetC(o_295, "mat", ref _ic[74])) is var _t367 && Truthy(_t367) ? _t367 : GetC(CYS_49, "plastic", ref _ic[75])), "map", ref _ic[76], Fn((V _arrowThis366, int _argc355, V _a357, V _a358, V _a359, V _a360, V[] _rest356) => {
V t_363 = default;
V f_365 = default;
{ V _t361 = ListOf(_a357);
{ V _t362 = GetIdx(_t361, 0D);
t_363 = _t362; }
{ V _t364 = GetIdx(_t361, 1D);
f_365 = _t364; }
}
return ((V)(string.Concat("<stop offset=\"", ToStr(t_363), "\" stop-color=\"", ToStr(Call(shade_12, V.Undef, col_294, ((V)((ToNum(f_365) * ToNum(f0_317)))))), "\"/>")));
}, 1, "", true)), "join", ref _ic[77], ((V)("")))), "</linearGradient></defs>"));
if (!(Truthy(GetC(o_295, "noSide", ref _ic[78])))) {
s_319.S(string.Concat("<path d=\"", ToStr(Call(pth_28, V.Undef, H_314)), "\" fill=\"url(#", ToStr(id_316), ")\"", ToStr(op_318), "/>")).S((Truthy(GetC(o_295, "pat", ref _ic[80])) ? string.Concat("<path d=\"", ToStr(Call(pth_28, V.Undef, H_314)), "\" fill=\"url(#", ToStr(GetC(o_295, "pat", ref _ic[79])), ")\"", ToStr(op_318), "/>") : ""));
}
dv_320 = Call(dot_23, V.Undef, dz_297, GetC(C_290, "v", ref _ic[81]));
capB_321 = (GtN(dv_320, 0D) ? V.True : V.False);
cn_322 = (Truthy(capB_321) ? dz_297 : Call(mul_22, V.Undef, dz_297, ((V)((-1D)))));
cq_323 = (Truthy(capB_321) ? b_292 : a_291);
cr_324 = (Truthy(capB_321) ? r2_296 : r_293);
CR_325 = (Truthy(capB_321) ? RB_304 : RA_303);
if (((System.Math.Abs(ToNum(dv_320)) > 0.02) && !(Truthy(GetC(o_295, "noCap", ref _ic[82]))))) {
s_319.S(string.Concat("<path d=\"", ToStr(Call(pth_28, V.Undef, CR_325)), "\" fill=\"", ToStr((GetC(o_295, "capCol", ref _ic[83]) is var _t368 && Truthy(_t368) ? _t368 : Call(shade_12, V.Undef, col_294, ((V)((ToNum(Call(lit_40, V.Undef, C_290, cn_322)) * ToNum(f0_317))))))), "\"", ToStr(op_318), "/><path d=\"", ToStr(Call(pth_28, V.Undef, CR_325)), "\" fill=\"url(#m10cap)\"", ToStr(op_318), "/>"));
if (Truthy(GetC(o_295, "cap", ref _ic[84]))) {
V u_369 = default;
V w_370 = default;
u_369 = Call(sub_21, V.Undef, GetC(C_290, "rt", ref _ic[85]), Call(mul_22, V.Undef, cn_322, Call(dot_23, V.Undef, GetC(C_290, "rt", ref _ic[86]), cn_322)));
if ((Hypot(ToNum(GetIdx(u_369, 0D)), ToNum(GetIdx(u_369, 1D)), ToNum(GetIdx(u_369, 2D))) < 0.2)) {
u_369 = e1_299;
}
u_369 = Call(nrm_25, V.Undef, u_369);
w_370 = Call(nrm_25, V.Undef, Call(cross_24, V.Undef, cn_322, u_369));
if (Lt(GetIdx(InvokeC(C_290, "P", ref _ic[87], Call(add_20, V.Undef, cq_323, w_370)), 1D), GetIdx(InvokeC(C_290, "P", ref _ic[88], cq_323), 1D))) {
w_370 = Call(mul_22, V.Undef, w_370, ((V)((-1D))));
}
s_319.S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_290, cq_323, u_369, w_370)), "\">", ToStr(InvokeC(o_295, "cap", ref _ic[89], cr_324)), "</g>"));
}
}
if (!SEqN(GetC(o_295, "ol", ref _ic[90]), 0D)) {
s_319.S(string.Concat("<path d=\"", ToStr(Call(pth_28, V.Undef, H_314)), "\" fill=\"none\" stroke=\"", ToStr((GetC(o_295, "olc", ref _ic[91]) is var _t371 && Truthy(_t371) ? _t371 : Call(shade_12, V.Undef, col_294, ((V)(0.4))))), "\" stroke-width=\"", ToStr((GetC(o_295, "olw", ref _ic[92]) is var _t372 && Truthy(_t372) ? _t372 : ((V)(0.45)))), "\" stroke-opacity=\"", ToStr((GetC(o_295, "olo", ref _ic[93]) is var _t373 && Truthy(_t373) ? _t373 : ((V)(0.7)))), "\" stroke-linejoin=\"round\"/>"));
}
return ((V)(s_319.Str));
return default;
}, 6, "cyl3", false);
sph_51 = Fn((V _self374, int _argc375, V C_381, V q_382, V r_383, V col_384, V[] _rest376) => {
V c_386 = default;
double R_387 = 0;
V id_388 = default;
V o_385 = default;
if (_self374.IsNullish) _self374 = GlobalV;
o_385 = (_argc375 > 4 ? _rest376[0] : V.Undef);
o_385 = (o_385 is var _t389 && Truthy(_t389) ? _t389 : NewObj(0).V);
c_386 = InvokeC(C_381, "P", ref _ic[94], q_382);
R_387 = (ToNum(r_383) * ToNum(GetC(C_381, "k", ref _ic[95])));
id_388 = InvokeC(C_381, "u", ref _ic[96], ((V)("s")));
InvokeC(C_381, "p", ref _ic[97], ((V)((ToNum(GetIdx(q_382, 0D)) - ToNum(r_383)))), ((V)((ToNum(GetIdx(q_382, 1D)) - ToNum(r_383)))), GetIdx(q_382, 2D));
InvokeC(C_381, "p", ref _ic[98], Add(GetIdx(q_382, 0D), r_383), Add(GetIdx(q_382, 1D), r_383), GetIdx(q_382, 2D));
return ((V)(string.Concat("<defs><radialGradient id=\"", ToStr(id_388), "\" cx=\"36%\" cy=\"30%\" r=\"72%\"><stop offset=\"0\" stop-color=\"", ToStr(Call(shade_12, V.Undef, col_384, ((V)(1.55)))), "\"/><stop offset=\"0.3\" stop-color=\"", ToStr(Call(shade_12, V.Undef, col_384, ((V)(1.08)))), "\"/><stop offset=\"0.75\" stop-color=\"", ToStr(Call(shade_12, V.Undef, col_384, ((V)(0.72)))), "\"/><stop offset=\"1\" stop-color=\"", ToStr(Call(shade_12, V.Undef, col_384, ((V)(0.5)))), "\"/></radialGradient></defs><circle cx=\"", NumStr(H204(ToNum(GetIdx(c_386, 0D)))), "\" cy=\"", NumStr(H204(ToNum(GetIdx(c_386, 1D)))), "\" r=\"", NumStr(H204(R_387)), "\" fill=\"url(#", ToStr(id_388), ")\"", (!GetC(o_385, "op", ref _ic[100]).IsNullish ? string.Concat(" opacity=\"", ToStr(GetC(o_385, "op", ref _ic[99])), "\"") : ""), "/>")));
return default;
}, 5, "sph", false);
can3_58 = Fn((V _self390, int _argc391, V C_397, V x_398, V y_399, V z_400, V[] _rest392) => {
V c_404 = default;
V b_405 = default;
V th_406 = default;
V r_401 = default;
V h_402 = default;
V ci_403 = default;
if (_self390.IsNullish) _self390 = GlobalV;
r_401 = (_argc391 > 4 ? _rest392[0] : V.Undef);
h_402 = (_argc391 > 5 ? _rest392[1] : V.Undef);
ci_403 = (_argc391 > 6 ? _rest392[2] : V.Undef);
{ V _t407 = GetIdx(CANS_56, (ToNum(ci_403) % ToNum(GetC(CANS_56, "length", ref _ic[101]))));
{ V _t408 = ListOf(_t407);
{ V _t409 = GetIdx(_t408, 0D);
c_404 = _t409; }
{ V _t410 = GetIdx(_t408, 1D);
b_405 = _t410; }
} }
th_406 = GetC(C_397, "thV", ref _ic[102]);
return ((V)(JsStrBuf.Begin().V(Add(Call(cyl3_50, V.Undef, C_397, Arr(x_398, y_399, z_400), Arr(x_398, Add(y_399, h_402), z_400), r_401, c_404, NewObj(3).Put("mat", ((V)("gloss"))).Put("cap", canTop_57).Put("olw", ((V)(0.35))).V), Call(cyl3_50, V.Undef, C_397, Arr(x_398, ((V)((ToNum(Add(y_399, h_402)) - 0.2))), z_400), Arr(x_398, Add(Add(y_399, h_402), ((V)(0.5))), z_400), ((V)((ToNum(r_401) * 0.86))), ((V)("#c9ced2")), NewObj(3).Put("mat", ((V)("chrome"))).Put("noCap", ((V)(1D))).Put("olw", ((V)(0.25))).V))).S(string.Concat("<g transform=\"", ToStr(Call(tanF_43, V.Undef, C_397, x_398, z_400, r_401, th_406, Add(y_399, ((V)((ToNum(h_402) * 0.62)))))), "\"><path d=\"M", NumStr(H204(((-ToNum(r_401)) * 0.9))), " 0q", NumStr(H204((ToNum(r_401) * 0.45))), " -1.2 ", NumStr(H204((ToNum(r_401) * 0.9))), " 0t", NumStr(H204((ToNum(r_401) * 0.9))), " 0\" stroke=\"", ToStr(b_405), "\" stroke-width=\"", NumStr(H204((ToNum(h_402) * 0.08))), "\" fill=\"none\" opacity=\"0.9\"/></g>")).End()));
return default;
}, 7, "can3", false);
RD_8 = GetC(G("window"), "RenoDraw", ref _ic[103]);
X_9 = GetC(G("window"), "House3D", ref _ic[104]);
if (!(Truthy((((RD_8 is var _t411 && !Truthy(_t411) ? _t411 : GetC(RD_8, "PLUS9", ref _ic[105])) is var _t412 && !Truthy(_t412) ? _t412 : X_9) is var _t413 && !Truthy(_t413) ? _t413 : GetC(X_9, "K", ref _ic[106]))))) {
Call(G("setTimeout"), V.Undef, boot_414.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS10", ref _ic[107]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic[108]);
{ V _t415 = K_10;
if (_t415.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t415));
{ V _t416 = Get(_t415, "slab");
slab_11 = _t416; }
{ V _t417 = Get(_t415, "shade");
shade_12 = _t417; }
{ V _t418 = Get(_t415, "mix");
mix_13 = _t418; } }
N_14 = GetC(RD_8, "N", ref _ic[109]);
PI_15 = System.Math.PI;
f1_16 = Fn((V _arrowThis425, int _argc419, V v_205, V _a422, V _a423, V _a424, V[] _rest420) => {
return ((V)((Round((ToNum(v_205) * 100D)) / 100D)));
}, 1, "", true);
n4_17 = Fn((V _arrowThis433, int _argc426, V v_432, V _a429, V _a430, V _a431, V[] _rest427) => {
return ((V)((Round((ToNum(v_432) * 10000D)) / 10000D)));
}, 1, "", true);
rep_18 = Fn((V _arrowThis442, int _argc434, V n_440, V f_441, V _a438, V _a439, V[] _rest435) => {
return Array_from(NewObj(1).Put("length", n_440).V, Fn((V _arrowThis451, int _argc443, V __449, V i_450, V _a447, V _a448, V[] _rest444) => {
return Call(f_441, V.Undef, i_450);
}, 2, "", true));
}, 2, "", true);
P2_19 = Fn((V _arrowThis459, int _argc452, V q_458, V _a455, V _a456, V _a457, V[] _rest453) => {
return ((V)(JsStrBuf.Begin().N(H204(ToNum(GetIdx(q_458, 0D)))).S(" ").N(H204(ToNum(GetIdx(q_458, 1D)))).End()));
}, 1, "", true);
add_20 = FnTup((V _arrowThis468, int _argc460, V a_466, V b_467, V _a464, V _a465, V[] _rest461) => {
return new Tup(Add(GetIdx(a_466, 0D), GetIdx(b_467, 0D)), Add(GetIdx(a_466, 1D), GetIdx(b_467, 1D)), Add(GetIdx(a_466, 2D), GetIdx(b_467, 2D)));
}, 2, "", true);
sub_21 = FnTup((V _arrowThis477, int _argc469, V a_475, V b_476, V _a473, V _a474, V[] _rest470) => {
return new Tup(((V)((ToNum(GetIdx(a_475, 0D)) - ToNum(GetIdx(b_476, 0D))))), ((V)((ToNum(GetIdx(a_475, 1D)) - ToNum(GetIdx(b_476, 1D))))), ((V)((ToNum(GetIdx(a_475, 2D)) - ToNum(GetIdx(b_476, 2D))))));
}, 2, "", true);
mul_22 = FnTup((V _arrowThis486, int _argc478, V a_484, V s_485, V _a482, V _a483, V[] _rest479) => {
return new Tup(((V)((ToNum(GetIdx(a_484, 0D)) * ToNum(s_485)))), ((V)((ToNum(GetIdx(a_484, 1D)) * ToNum(s_485)))), ((V)((ToNum(GetIdx(a_484, 2D)) * ToNum(s_485)))));
}, 2, "", true);
dot_23 = Fn((V _arrowThis495, int _argc487, V a_493, V b_494, V _a491, V _a492, V[] _rest488) => {
return ((V)((((ToNum(GetIdx(a_493, 0D)) * ToNum(GetIdx(b_494, 0D))) + (ToNum(GetIdx(a_493, 1D)) * ToNum(GetIdx(b_494, 1D)))) + (ToNum(GetIdx(a_493, 2D)) * ToNum(GetIdx(b_494, 2D))))));
}, 2, "", true);
cross_24 = FnTup((V _arrowThis504, int _argc496, V a_502, V b_503, V _a500, V _a501, V[] _rest497) => {
return new Tup(((V)(((ToNum(GetIdx(a_502, 1D)) * ToNum(GetIdx(b_503, 2D))) - (ToNum(GetIdx(a_502, 2D)) * ToNum(GetIdx(b_503, 1D)))))), ((V)(((ToNum(GetIdx(a_502, 2D)) * ToNum(GetIdx(b_503, 0D))) - (ToNum(GetIdx(a_502, 0D)) * ToNum(GetIdx(b_503, 2D)))))), ((V)(((ToNum(GetIdx(a_502, 0D)) * ToNum(GetIdx(b_503, 1D))) - (ToNum(GetIdx(a_502, 1D)) * ToNum(GetIdx(b_503, 0D)))))));
}, 2, "", true);
nrm_25 = FnTup((V _arrowThis512, int _argc505, V a_511, V _a508, V _a509, V _a510, V[] _rest506) => {
V l_513 = default;
l_513 = (((V)(Hypot(ToNum(GetIdx(a_511, 0D)), ToNum(GetIdx(a_511, 1D)), ToNum(GetIdx(a_511, 2D))))) is var _t514 && Truthy(_t514) ? _t514 : ((V)(1D)));
return new Tup(((V)((ToNum(GetIdx(a_511, 0D)) / ToNum(l_513)))), ((V)((ToNum(GetIdx(a_511, 1D)) / ToNum(l_513)))), ((V)((ToNum(GetIdx(a_511, 2D)) / ToNum(l_513)))));
return default;
}, 1, "", true);
mtx_26 = Fn((V _arrowThis524, int _argc515, V o_521, V a_522, V b_523, V _a520, V[] _rest516) => {
return ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(Arr(((V)((ToNum(GetIdx(a_522, 0D)) - ToNum(GetIdx(o_521, 0D))))), ((V)((ToNum(GetIdx(a_522, 1D)) - ToNum(GetIdx(o_521, 1D))))), ((V)((ToNum(GetIdx(b_523, 0D)) - ToNum(GetIdx(o_521, 0D))))), ((V)((ToNum(GetIdx(b_523, 1D)) - ToNum(GetIdx(o_521, 1D))))), GetIdx(o_521, 0D), GetIdx(o_521, 1D)), "map", ref _ic[110], n4_17), "join", ref _ic[111], ((V)(" ")))).S(")").End()));
}, 3, "", true);
hull_27 = Fn((V _arrowThis532, int _argc525, V P_531, V _a528, V _a529, V _a530, V[] _rest526) => {
V a_533 = default;
V cr_534 = default;
V lo_535 = default;
V up_536 = default;
a_533 = InvokeC(InvokeC(P_531, "slice", ref _ic[112]), "sort", ref _ic[113], Fn((V _arrowThis545, int _argc537, V p_543, V q_544, V _a541, V _a542, V[] _rest538) => {
return (((V)((ToNum(GetIdx(p_543, 0D)) - ToNum(GetIdx(q_544, 0D))))) is var _t546 && Truthy(_t546) ? _t546 : ((V)((ToNum(GetIdx(p_543, 1D)) - ToNum(GetIdx(q_544, 1D))))));
}, 2, "", true));
if (LtN(GetC(a_533, "length", ref _ic[114]), 3D)) {
return a_533;
}
cr_534 = Fn((V _arrowThis556, int _argc547, V o_553, V p_554, V q_555, V _a552, V[] _rest548) => {
return ((V)((((ToNum(GetIdx(p_554, 0D)) - ToNum(GetIdx(o_553, 0D))) * (ToNum(GetIdx(q_555, 1D)) - ToNum(GetIdx(o_553, 1D)))) - ((ToNum(GetIdx(p_554, 1D)) - ToNum(GetIdx(o_553, 1D))) * (ToNum(GetIdx(q_555, 0D)) - ToNum(GetIdx(o_553, 0D)))))));
}, 3, "", true);
lo_535 = Arr();
up_536 = Arr();
{
foreach (V _k557 in new JsIter(a_533)) {
V q_558 = default;
q_558 = _k557;
while ((GeN(GetC(lo_535, "length", ref _ic[115]), 2D) && LeN(Call(cr_534, V.Undef, GetIdx(lo_535, (ToNum(GetC(lo_535, "length", ref _ic[116])) - 2D)), GetIdx(lo_535, (ToNum(GetC(lo_535, "length", ref _ic[117])) - 1D)), q_558), 0D))) {
InvokeC(lo_535, "pop", ref _ic[118]);
}
InvokeC(lo_535, "push", ref _ic[119], q_558);
}
}
{
double i_559 = 0;
i_559 = (ToNum(GetC(a_533, "length", ref _ic[120])) - 1D);
while (true) {
if (!((i_559 >= 0D))) break;
V q_561 = default;
q_561 = GetIdx(a_533, i_559);
while ((GeN(GetC(up_536, "length", ref _ic[121]), 2D) && LeN(Call(cr_534, V.Undef, GetIdx(up_536, (ToNum(GetC(up_536, "length", ref _ic[122])) - 2D)), GetIdx(up_536, (ToNum(GetC(up_536, "length", ref _ic[123])) - 1D)), q_561), 0D))) {
InvokeC(up_536, "pop", ref _ic[124]);
}
InvokeC(up_536, "push", ref _ic[125], q_561);
i_559--;
}
}
return InvokeC(InvokeC(lo_535, "slice", ref _ic[127], ((V)(0D)), ((V)((-1D)))), "concat", ref _ic[128], InvokeC(up_536, "slice", ref _ic[126], ((V)(0D)), ((V)((-1D)))));
return default;
}, 1, "", true);
pth_28 = Fn((V _arrowThis569, int _argc562, V P_568, V _a565, V _a566, V _a567, V[] _rest563) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(P_568, "map", ref _ic[129], P2_19), "join", ref _ic[130], ((V)("L")))).S("Z").End()));
}, 1, "", true);
hash_29 = Fn((V _arrowThis577, int _argc570, V s_576, V _a573, V _a574, V _a575, V[] _rest571) => {
double h_578 = 0;
h_578 = 7D;
{
foreach (V _k579 in new JsIter(((V)(ToStrS(s_576))))) {
V ch_580 = default;
ch_580 = _k579;
h_578 = ((double)(ToInt32(ToNum(Add(((V)((h_578 * 31D))), InvokeC(ch_580, "charCodeAt", ref _ic[131], ((V)(0D)))))) | ToInt32(0D)));
}
}
return ((V)(System.Math.Abs(h_578)));
return default;
}, 1, "", true);
rng_30 = Fn((V _arrowThis588, int _argc581, V s_587, V _a584, V _a585, V _a586, V[] _rest582) => {
V h_589 = default;
h_589 = (Call(hash_29, V.Undef, s_587) is var _t590 && Truthy(_t590) ? _t590 : ((V)(1D)));
return Fn((V _arrowThis597, int _argc591, V _a593, V _a594, V _a595, V _a596, V[] _rest592) => {
h_589 = ((V)(((double)(ToInt32(((ToNum(h_589) * 1103515245D) + 12345D)) | ToInt32(0D)))));
return ((V)((((double)(ToInt32(((double)(ToUint32(ToNum(h_589)) >> (int)(ToUint32(8D) & 31)))) & ToInt32(65535D))) / 65536D)));
return default;
}, 0, "", true);
return default;
}, 1, "", true);
isPlay_31 = Fn((V _arrowThis605, int _argc598, V S_604, V _a601, V _a602, V _a603, V[] _rest599) => {
return InvokeC(NewRegExp(RX0, "play", ""), "test", ref _ic[133], (GetC(S_604, "st", ref _ic[132]) is var _t606 && Truthy(_t606) ? _t606 : ((V)(""))));
}, 1, "", true);
B_32 = Fn((V _arrowThis614, int _argc607, V b_613, V _a610, V _a611, V _a612, V[] _rest608) => {
return ((V)((Truthy(b_613) ? string.Concat(" begin=\"", NumStr(H615(ToNum(b_613))), "s\"") : "")));
}, 1, "", true);
an_33 = Fn((V _arrowThis627, int _argc616, V a_622, V v_623, V d_624, V b_625, V[] _rest617) => {
V x_626 = default;
x_626 = (_argc616 > 4 ? _rest617[0] : V.Undef);
return ((V)(string.Concat("<animate attributeName=\"", ToStr(a_622), "\" values=\"", ToStr(v_623), "\" dur=\"", NumStr(H615(ToNum(d_624))), "s\"", ToStr(Call(B_32, V.Undef, b_625)), " repeatCount=\"indefinite\"", ToStr((x_626 is var _t628 && Truthy(_t628) ? _t628 : ((V)("")))), "/>")));
}, 5, "", true);
at_34 = Fn((V _arrowThis640, int _argc629, V t_635, V v_636, V d_637, V b_638, V[] _rest630) => {
V x_639 = default;
x_639 = (_argc629 > 4 ? _rest630[0] : V.Undef);
return ((V)(string.Concat("<animateTransform attributeName=\"transform\" type=\"", ToStr(t_635), "\" values=\"", ToStr(v_636), "\" dur=\"", NumStr(H615(ToNum(d_637))), "s\"", ToStr(Call(B_32, V.Undef, b_638)), " repeatCount=\"indefinite\"", ToStr((x_639 is var _t641 && Truthy(_t641) ? _t641 : ((V)("")))), "/>")));
}, 5, "", true);
SPL_35 = Fn((V _arrowThis649, int _argc642, V n_648, V _a645, V _a646, V _a647, V[] _rest643) => {
return ((V)(string.Concat(" calcMode=\"spline\" keyTimes=\"", ToStr(InvokeC(Call(rep_18, V.Undef, Add(n_648, ((V)(1D))), Fn((V _arrowThis657, int _argc650, V i_656, V _a653, V _a654, V _a655, V[] _rest651) => {
return ((V)(H615((ToNum(i_656) / ToNum(n_648)))));
}, 1, "", true)), "join", ref _ic[134], ((V)(";")))), "\" keySplines=\"", ToStr(InvokeC(Call(rep_18, V.Undef, n_648, Fn((V _arrowThis664, int _argc658, V _a660, V _a661, V _a662, V _a663, V[] _rest659) => {
return ((V)("0.45 0 0.55 1"));
}, 0, "", true)), "join", ref _ic[135], ((V)(";")))), "\"")));
}, 1, "", true);
FONT_36 = ((V)("font-family=\"Arial,Helvetica,sans-serif\" font-weight=\"700\""));
DEF10_37 = ((V)(JsStrBuf.Begin().S("<linearGradient id=\"m10v\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.13\"/><stop offset=\"0.45\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.22\"/></linearGradient>").S("<linearGradient id=\"m10t\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.2\"/><stop offset=\"0.55\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.1\"/></linearGradient>").S("<linearGradient id=\"m10s\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0.6\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.3\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.36\" stop-color=\"#ffffff\" stop-opacity=\"0.34\"/><stop offset=\"0.44\" stop-color=\"#ffffff\" stop-opacity=\"0.05\"/><stop offset=\"0.52\" stop-color=\"#ffffff\" stop-opacity=\"0.17\"/><stop offset=\"0.58\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>").S("<linearGradient id=\"m10in\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.04\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.38\"/></linearGradient>").S("<radialGradient id=\"m10sh\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.45\"/><stop offset=\"0.55\" stop-color=\"#000000\" stop-opacity=\"0.18\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"m10cap\" cx=\"38%\" cy=\"32%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.32\"/><stop offset=\"0.6\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.16\"/></radialGradient>").S("<radialGradient id=\"m10cold\" cx=\"45%\" cy=\"25%\" r=\"80%\"><stop offset=\"0\" stop-color=\"#e8f8ff\" stop-opacity=\"0.75\"/><stop offset=\"0.5\" stop-color=\"#bfe8ff\" stop-opacity=\"0.2\"/><stop offset=\"1\" stop-color=\"#bfe8ff\" stop-opacity=\"0\"/></radialGradient>").S("<pattern id=\"m10foam\" width=\"2.6\" height=\"2.3\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.7\" cy=\"0.6\" r=\"0.62\" fill=\"none\" stroke=\"#6a6250\" stroke-opacity=\"0.16\" stroke-width=\"0.18\"/><circle cx=\"2\" cy=\"1.75\" r=\"0.6\" fill=\"none\" stroke=\"#6a6250\" stroke-opacity=\"0.13\" stroke-width=\"0.18\"/><circle cx=\"0.55\" cy=\"0.45\" r=\"0.22\" fill=\"#ffffff\" fill-opacity=\"0.7\"/><circle cx=\"1.85\" cy=\"1.6\" r=\"0.2\" fill=\"#ffffff\" fill-opacity=\"0.6\"/></pattern>").S("<pattern id=\"m10mesh\" width=\"1.1\" height=\"1.1\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0.28H1.1M0 0.83H1.1\" stroke=\"#000000\" stroke-opacity=\"0.35\" stroke-width=\"0.22\"/><path d=\"M0.28 0V1.1M0.83 0V1.1\" stroke=\"#ffffff\" stroke-opacity=\"0.07\" stroke-width=\"0.22\"/></pattern>").S("<pattern id=\"m10perf\" width=\"1.7\" height=\"1.5\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.85\" cy=\"0.75\" r=\"0.42\" fill=\"#0a0a0c\" fill-opacity=\"0.8\"/><circle cx=\"0.7\" cy=\"0.62\" r=\"0.14\" fill=\"#ffffff\" fill-opacity=\"0.25\"/></pattern>").S("<pattern id=\"m10brush\" width=\"30\" height=\"1.6\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0.4H18M6 1.2H30\" stroke=\"#ffffff\" stroke-opacity=\"0.2\" stroke-width=\"0.25\"/><path d=\"M12 0.8H28\" stroke=\"#000000\" stroke-opacity=\"0.08\" stroke-width=\"0.25\"/></pattern>").S("<pattern id=\"m10noise\" width=\"5\" height=\"5\" patternUnits=\"userSpaceOnUse\"><circle cx=\"1\" cy=\"1.4\" r=\"0.25\" fill=\"#000000\" fill-opacity=\"0.07\"/><circle cx=\"3.6\" cy=\"0.8\" r=\"0.2\" fill=\"#ffffff\" fill-opacity=\"0.12\"/><circle cx=\"2.6\" cy=\"3.5\" r=\"0.28\" fill=\"#000000\" fill-opacity=\"0.06\"/><circle cx=\"4.4\" cy=\"4.1\" r=\"0.18\" fill=\"#ffffff\" fill-opacity=\"0.1\"/><circle cx=\"0.6\" cy=\"4.2\" r=\"0.2\" fill=\"#000000\" fill-opacity=\"0.05\"/></pattern>").S("<radialGradient id=\"m10mst\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.9\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></radialGradient>").S("<filter id=\"m10b1\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.9\"/></filter><filter id=\"m10b2\" x=\"-60%\" y=\"-60%\" width=\"220%\" height=\"220%\"><feGaussianBlur stdDeviation=\"2.2\"/></filter><filter id=\"m10b3\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"3.2\"/></filter>").End()));
UID_38 = 0D;
lit_40 = Fn((V _arrowThis673, int _argc665, V C_671, V n_672, V _a669, V _a670, V[] _rest666) => {
return ((V)(Max(0.4, Min(1.22, ((0.5 + (0.56 * Max(0D, ToNum(Call(dot_23, V.Undef, n_672, GetC(C_671, "L", ref _ic[136])))))) + (0.12 * Max(0D, ToNum(Call(dot_23, V.Undef, n_672, GetC(C_671, "v", ref _ic[137]))))))))));
}, 2, "", true);
vis_41 = Fn((V _arrowThis682, int _argc674, V C_680, V n_681, V _a678, V _a679, V[] _rest675) => {
return (GtN(Call(dot_23, V.Undef, n_681, GetC(C_680, "v", ref _ic[138])), 0.004) ? V.True : V.False);
}, 2, "", true);
FR_42 = Fn((V _arrowThis693, int _argc683, V C_689, V O_690, V U_691, V V_692, V[] _rest684) => {
return Call(mtx_26, V.Undef, InvokeC(C_689, "P", ref _ic[139], O_690), InvokeC(C_689, "P", ref _ic[140], Call(add_20, V.Undef, O_690, U_691)), InvokeC(C_689, "P", ref _ic[141], Call(add_20, V.Undef, O_690, V_692)));
}, 4, "", true);
tanF_43 = Fn((V _arrowThis706, int _argc694, V C_700, V cx_701, V cz_702, V R_703, V[] _rest695) => {
double s_707 = 0;
double c_708 = 0;
V th_704 = default;
V y_705 = default;
th_704 = (_argc694 > 4 ? _rest695[0] : V.Undef);
y_705 = (_argc694 > 5 ? _rest695[1] : V.Undef);
s_707 = FdLibm.Sin(ToNum(th_704));
c_708 = FdLibm.Cos(ToNum(th_704));
return Call(FR_42, V.Undef, C_700, Arr(Add(cx_701, ((V)((ToNum(R_703) * s_707)))), y_705, Add(cz_702, ((V)((ToNum(R_703) * c_708))))), Arr(((V)(c_708)), ((V)(0D)), ((V)((-s_707)))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
return default;
}, 6, "", true);
shadow_44 = Fn((V _arrowThis722, int _argc709, V C_715, V x_716, V z_717, V rx_718, V[] _rest710) => {
V rz_719 = default;
V op_720 = default;
V y_721 = default;
rz_719 = (_argc709 > 4 ? _rest710[0] : V.Undef);
op_720 = (_argc709 > 5 ? _rest710[1] : V.Undef);
y_721 = (_argc709 > 6 ? _rest710[2] : V.Undef);
return ((V)(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_715, Arr(x_716, (y_721 is var _t723 && Truthy(_t723) ? _t723 : ((V)(0.05))), z_717), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><ellipse rx=\"", ToStr(rx_718), "\" ry=\"", ToStr(rz_719), "\" fill=\"url(#m10sh)\" opacity=\"", ToStr((op_720 is var _t724 && Truthy(_t724) ? _t724 : ((V)(1D)))), "\"/></g>")));
}, 7, "", true);
yawA_45 = FnTup((V _arrowThis732, int _argc725, V t_731, V _a728, V _a729, V _a730, V[] _rest726) => {
return new Tup(Arr(((V)(FdLibm.Cos(ToNum(t_731)))), ((V)(0D)), ((V)((-FdLibm.Sin(ToNum(t_731)))))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), Arr(((V)(FdLibm.Sin(ToNum(t_731)))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(t_731))))));
}, 1, "", true);
PAT_46 = NewObj(4).Put("foam", ((V)("m10foam"))).Put("mesh", ((V)("m10mesh"))).Put("brush", ((V)("m10brush"))).Put("noise", ((V)("m10noise"))).V;
I3_47 = Arr(Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
CYS_49 = NewObj(5).Put("plastic", Arr(Arr(((V)(0D)), ((V)(0.95))), Arr(((V)(0.2)), ((V)(1.12))), Arr(((V)(0.45)), ((V)(1D))), Arr(((V)(0.78)), ((V)(0.76))), Arr(((V)(1D)), ((V)(0.6))))).Put("gloss", Arr(Arr(((V)(0D)), ((V)(0.82))), Arr(((V)(0.14)), ((V)(1.5))), Arr(((V)(0.22)), ((V)(1.1))), Arr(((V)(0.5)), ((V)(0.9))), Arr(((V)(0.85)), ((V)(0.6))), Arr(((V)(0.95)), ((V)(0.74))), Arr(((V)(1D)), ((V)(0.62))))).Put("metal", Arr(Arr(((V)(0D)), ((V)(0.72))), Arr(((V)(0.12)), ((V)(1.55))), Arr(((V)(0.26)), ((V)(0.95))), Arr(((V)(0.45)), ((V)(1.2))), Arr(((V)(0.64)), ((V)(0.68))), Arr(((V)(0.84)), ((V)(1.08))), Arr(((V)(1D)), ((V)(0.55))))).Put("chrome", Arr(Arr(((V)(0D)), ((V)(0.5))), Arr(((V)(0.1)), ((V)(1.75))), Arr(((V)(0.2)), ((V)(0.95))), Arr(((V)(0.36)), ((V)(0.42))), Arr(((V)(0.52)), ((V)(1.35))), Arr(((V)(0.7)), ((V)(0.62))), Arr(((V)(0.86)), ((V)(1.45))), Arr(((V)(1D)), ((V)(0.5))))).Put("matte", Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(0.3)), ((V)(1.04))), Arr(((V)(0.7)), ((V)(0.82))), Arr(((V)(1D)), ((V)(0.64))))).V;
KV_52 = Fn((V _arrowThis740, int _argc733, V P_739, V _a736, V _a737, V _a738, V[] _rest734) => {
V Q_741 = default;
Q_741 = InvokeC(P_739, "filter", ref _ic[142], Fn((V _arrowThis750, int _argc742, V p_748, V k_749, V _a746, V _a747, V[] _rest743) => {
return (!(((GtN(k_749, 0D) && SEq(GetIdx(p_748, 0D), GetIdx(GetIdx(P_739, (ToNum(k_749) - 1D)), 0D))) && SEq(GetIdx(p_748, 1D), GetIdx(GetIdx(P_739, (ToNum(k_749) - 1D)), 1D)))) ? V.True : V.False);
}, 2, "", true));
return ((V)(string.Concat("values=\"", ToStr(InvokeC(InvokeC(Q_741, "map", ref _ic[143], Fn((V _arrowThis758, int _argc751, V p_757, V _a754, V _a755, V _a756, V[] _rest752) => {
return GetIdx(p_757, 1D);
}, 1, "", true)), "join", ref _ic[144], ((V)(";")))), "\" keyTimes=\"", ToStr(InvokeC(InvokeC(Q_741, "map", ref _ic[145], Fn((V _arrowThis766, int _argc759, V p_765, V _a762, V _a763, V _a764, V[] _rest760) => {
return ((V)(H615(ToNum(GetIdx(p_765, 0D)))));
}, 1, "", true)), "join", ref _ic[146], ((V)(";")))), "\"")));
return default;
}, 1, "", true);
flip_53 = Fn((V _arrowThis777, int _argc767, V frames_773, V n_774, V T_775, V b0_776, V[] _rest768) => {
double m_778 = 0;
m_778 = Max(1D, (ToNum(n_774) - 1D));
return InvokeC(InvokeC(frames_773, "map", ref _ic[147], Fn((V _arrowThis789, int _argc779, V _a781, V _a782, V _a783, V _a784, V[] _rest780) => {
V last_790 = default;
V P_791 = default;
V i_786 = default;
V s_788 = default;
if (_a781.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a781));
{ V _t785 = Get(_a781, "i");
i_786 = _t785; }
{ V _t787 = Get(_a781, "s");
s_788 = _t787; }
last_790 = (SEqN(i_786, (ToNum(n_774) - 1D)) ? V.True : V.False);
P_791 = (SEqN(i_786, 0D) ? Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)((0.5 / m_778))), ((V)(1D))), Arr(((V)((1D / m_778))), ((V)(0D))), Arr(((V)(1D)), ((V)(0D)))) : (Truthy(last_790) ? Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(((m_778 - 1D) / m_778))), ((V)(0D))), Arr(((V)(((m_778 - 0.5) / m_778))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))) : Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(((ToNum(i_786) - 1D) / m_778))), ((V)(0D))), Arr(((V)(((ToNum(i_786) - 0.5) / m_778))), ((V)(1D))), Arr(((V)((ToNum(Add(i_786, ((V)(0.5)))) / m_778))), ((V)(1D))), Arr(((V)((ToNum(Add(i_786, ((V)(1D)))) / m_778))), ((V)(0D))), Arr(((V)(1D)), ((V)(0D))))));
return ((V)(string.Concat("<g opacity=\"", NumStr((Truthy(last_790) ? 1D : 0D)), "\"><animate attributeName=\"opacity\" ", ToStr(Call(KV_52, V.Undef, P_791)), " dur=\"", ToStr(T_775), "s\"", ToStr(Call(B_32, V.Undef, b0_776)), " fill=\"freeze\"/>", ToStr(s_788), "</g>")));
return default;
}, 1, "", true)), "join", ref _ic[148], ((V)("")));
return default;
}, 4, "", true);
easeA_54 = Fn((V _arrowThis801, int _argc792, V a1_798, V n_799, V a0_800, V _a797, V[] _rest793) => {
return Call(rep_18, V.Undef, n_799, Fn((V _arrowThis809, int _argc802, V k_808, V _a805, V _a806, V _a807, V[] _rest803) => {
double t_810 = 0;
t_810 = (ToNum(Add(k_808, ((V)(1D)))) / ToNum(n_799));
return Add((a0_800 is var _t811 && Truthy(_t811) ? _t811 : ((V)(0D))), ((V)(((ToNum(a1_798) - ToNum((a0_800 is var _t812 && Truthy(_t812) ? _t812 : ((V)(0D))))) * (1D - ((1D - t_810) * (1D - t_810)))))));
return default;
}, 1, "", true));
}, 3, "", true);
mist_55 = Fn((V _arrowThis825, int _argc813, V C_819, V x_820, V y_821, V z_822, V[] _rest814) => {
V q_826 = default;
V n_823 = default;
V sz_824 = default;
n_823 = (_argc813 > 4 ? _rest814[0] : V.Undef);
sz_824 = (_argc813 > 5 ? _rest814[1] : V.Undef);
q_826 = InvokeC(C_819, "p", ref _ic[149], x_820, y_821, z_822);
return ((V)(JsStrBuf.Begin().S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_19, V.Undef, q_826)), ") scale(", NumStr(H615((ToNum(GetC(C_819, "k", ref _ic[150])) * ToNum((sz_824 is var _t827 && Truthy(_t827) ? _t827 : ((V)(1D))))))), ")\" >")).V(InvokeC(Call(rep_18, V.Undef, (n_823 is var _t828 && Truthy(_t828) ? _t828 : ((V)(4D))), Fn((V _arrowThis836, int _argc829, V i_835, V _a832, V _a833, V _a834, V[] _rest830) => {
double d_837 = 0;
double b_838 = 0;
double dx_839 = 0;
d_837 = (2.6 + (ToNum(i_835) * 0.4));
b_838 = (((-ToNum(i_835)) * d_837) / ToNum((n_823 is var _t840 && Truthy(_t840) ? _t840 : ((V)(4D)))));
dx_839 = ((NumTruthy((ToNum(i_835) % 2D)) ? 1D : (-1D)) * (3D + (ToNum(i_835) * 2D)));
return ((V)(string.Concat("<ellipse rx=\"7.5\" ry=\"4\" fill=\"url(#m10mst)\" opacity=\"0\">", ToStr(Call(an_33, V.Undef, ((V)("opacity")), ((V)("0;0.5;0")), ((V)(d_837)), ((V)(b_838)))), "<animateTransform attributeName=\"transform\" type=\"translate\" values=\"", NumStr((dx_839 * 0.3)), " 0;", NumStr(dx_839), " -16\" dur=\"", NumStr(d_837), "s\"", ToStr(Call(B_32, V.Undef, ((V)(b_838)))), " repeatCount=\"indefinite\"/></ellipse>")));
return default;
}, 1, "", true)), "join", ref _ic[151], ((V)("")))).S("</g>").End()));
return default;
}, 6, "", true);
CANS_56 = Arr(Arr(((V)("#d8322f")), ((V)("#ffffff"))), Arr(((V)("#e6ebee")), ((V)("#d8322f"))), Arr(((V)("#2f9d4a")), ((V)("#f6e24a"))), Arr(((V)("#f08a24")), ((V)("#ffffff"))), Arr(((V)("#2b5fc4")), ((V)("#ffffff"))), Arr(((V)("#7a2a8f")), ((V)("#f5c542"))));
canTop_57 = Fn((V _arrowThis848, int _argc841, V cr_847, V _a844, V _a845, V _a846, V[] _rest842) => {
return ((V)(string.Concat("<circle r=\"", NumStr(H204(ToNum(cr_847))), "\" fill=\"#c3c9cd\"/><circle r=\"", NumStr(H204((ToNum(cr_847) * 0.84))), "\" fill=\"#d9dee1\" stroke=\"#8d949a\" stroke-width=\"0.28\"/><circle r=\"", NumStr(H204((ToNum(cr_847) * 0.62))), "\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.6\" stroke-width=\"0.2\"/><path d=\"M", NumStr(H204(((-ToNum(cr_847)) * 0.3))), " ", NumStr(H204(((-ToNum(cr_847)) * 0.55))), "h", NumStr(H204((ToNum(cr_847) * 0.6))), "v", NumStr(H204((ToNum(cr_847) * 0.5))), "a", NumStr(H204((ToNum(cr_847) * 0.3))), " ", NumStr(H204((ToNum(cr_847) * 0.3))), " 0 0 1 ", NumStr(H204(((-ToNum(cr_847)) * 0.6))), " 0z\" fill=\"#a9b0b5\" stroke=\"#7d848a\" stroke-width=\"0.2\"/><ellipse cx=\"", NumStr(H204((ToNum(cr_847) * 0.2))), "\" cy=\"", NumStr(H204((ToNum(cr_847) * 0.35))), "\" rx=\"", NumStr(H204((ToNum(cr_847) * 0.26))), "\" ry=\"", NumStr(H204((ToNum(cr_847) * 0.15))), "\" fill=\"#5a6066\"/>")));
}, 1, "", true);
PUFF_59 = ((V)("<circle cx=\"-1\" cy=\"0.3\" r=\"1.25\" fill=\"#fff8e4\"/><circle cx=\"0.9\" cy=\"0.1\" r=\"1.15\" fill=\"#fffaf0\"/><circle cx=\"0\" cy=\"-0.9\" r=\"1.1\" fill=\"#fff4d6\"/><circle cx=\"0.25\" cy=\"0.95\" r=\"0.85\" fill=\"#efd696\"/><circle cx=\"-0.55\" cy=\"-1.15\" r=\"0.42\" fill=\"#ffffff\"/><path d=\"M-1.7 0.7q1.7 1 3.4 0\" stroke=\"#c99a48\" stroke-width=\"0.32\" fill=\"none\" opacity=\"0.7\"/>"));
puffAt_60 = Fn((V _arrowThis859, int _argc849, V C_855, V q_856, V s_857, V rot_858, V[] _rest850) => {
V c_860 = default;
c_860 = InvokeC(C_855, "P", ref _ic[152], q_856);
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_19, V.Undef, c_860)), ") rotate(", NumStr(H204(ToNum((rot_858 is var _t861 && Truthy(_t861) ? _t861 : ((V)(0D)))))), ") scale(", NumStr(H615((ToNum(GetC(C_855, "k", ref _ic[153])) * ToNum((s_857 is var _t862 && Truthy(_t862) ? _t862 : ((V)(1D))))))), ")\">", ToStr(PUFF_59), "</g>")));
return default;
}, 4, "", true);
Set(N_14, "cool10", Fn((V _arrowThis870, int _argc863, V S_869, V _a866, V _a867, V _a868, V[] _rest864) => {
V open_871 = default;
V FO_872 = default;
double W_873 = 0;
double Dd_874 = 0;
double H_875 = 0;
double LH_876 = 0;
double T_877 = 0;
V D_878 = default;
V bandF_879 = default;
V bodyF_880 = default;
V bodyR_881 = default;
V lidTop_882 = default;
V lidU_883 = default;
V lidE_884 = default;
V lidAt_885 = default;
open_871 = Call(isPlay_31, V.Undef, S_869);
FO_872 = ((V)("#f3f1ea"));
W_873 = 60D;
Dd_874 = 38D;
H_875 = 32D;
LH_876 = 6.5;
T_877 = 3.2;
D_878 = NewObj(3).Put("w", ((V)(66D))).Put("d", ((V)(46D))).Put("build", Fn((V _arrowThis892, int _argc886, V _a888, V _a889, V _a890, V _a891, V[] _rest887) => {
return Arr();
}, 0, "build", true)).V;
bandF_879 = Fn((V _arrowThis900, int _argc893, V W_899, V _a896, V _a897, V _a898, V[] _rest894) => {
return ((V)(string.Concat("<path d=\"M2 4.3H", NumStr((ToNum(W_899) - 2D)), "\" stroke=\"#000000\" stroke-opacity=\"0.1\" stroke-width=\"0.6\"/><path d=\"M2 4.9H", NumStr((ToNum(W_899) - 2D)), "\" stroke=\"#ffffff\" stroke-opacity=\"0.85\" stroke-width=\"0.4\"/><path d=\"M1.5 28.7H", NumStr((ToNum(W_899) - 1.5)), "\" stroke=\"#000000\" stroke-opacity=\"0.1\" stroke-width=\"0.6\"/><path d=\"M1.5 29.3H", NumStr((ToNum(W_899) - 1.5)), "\" stroke=\"#ffffff\" stroke-opacity=\"0.7\" stroke-width=\"0.35\"/>")));
}, 1, "", true);
bodyF_880 = ((V)(JsStrBuf.Begin().V(Call(bandF_879, V.Undef, ((V)(W_873)))).S(string.Concat("<g transform=\"translate(30 16.5)\"><ellipse rx=\"11.5\" ry=\"5.2\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.09\" stroke-width=\"0.7\"/><ellipse rx=\"11.5\" ry=\"5.2\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.8\" stroke-width=\"0.4\" transform=\"translate(-0.35 -0.35)\"/><text y=\"1.5\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"4.2\" fill=\"#2f6fb0\" fill-opacity=\"0.78\" letter-spacing=\"0.3\">COOL\u00b7PAK</text></g><path d=\"M45 21.5l3.4 1.6M47 20.6l1.2 2.6\" stroke=\"#8a7f66\" stroke-opacity=\"0.28\" stroke-width=\"0.35\"/>")).End()));
bodyR_881 = ((V)(JsStrBuf.Begin().V(Call(bandF_879, V.Undef, ((V)(Dd_874)))).S(string.Concat("<rect x=\"11\" y=\"7\" width=\"16\" height=\"4.6\" rx=\"2.3\" fill=\"#000000\" fill-opacity=\"0.14\"/><rect x=\"11\" y=\"7\" width=\"16\" height=\"2\" rx=\"1\" fill=\"#000000\" fill-opacity=\"0.12\"/><path d=\"M11.8 11.4H26.2\" stroke=\"#ffffff\" stroke-opacity=\"0.85\" stroke-width=\"0.4\"/>", "")).End()));
lidTop_882 = ((V)(string.Concat("<rect x=\"7\" y=\"6\" width=\"48\" height=\"28\" rx=\"3\" fill=\"#000000\" fill-opacity=\"0.03\" stroke=\"#000000\" stroke-opacity=\"0.09\" stroke-width=\"0.8\"/><rect x=\"7.5\" y=\"6.5\" width=\"47\" height=\"27\" rx=\"2.6\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.85\" stroke-width=\"0.45\"/><text x=\"31\" y=\"22\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"3.4\" fill=\"#000000\" fill-opacity=\"0.07\" letter-spacing=\"1\">KEEP COLD</text>")));
lidU_883 = ((V)(string.Concat("<rect x=\"3.6\" y=\"3.6\" width=\"54.8\" height=\"32.8\" rx=\"2.4\" fill=\"#000000\" fill-opacity=\"0.07\"/><rect x=\"4\" y=\"4\" width=\"54\" height=\"32\" rx=\"2.2\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.7\" stroke-width=\"0.4\"/><rect x=\"9\" y=\"9\" width=\"44\" height=\"22\" rx=\"2\" fill=\"#000000\" fill-opacity=\"0.04\"/>", "")));
lidE_884 = Fn((V _arrowThis908, int _argc901, V W_907, V _a904, V _a905, V _a906, V[] _rest902) => {
return ((V)(string.Concat("<path d=\"M0.5 3.5H", NumStr((ToNum(W_907) - 0.5)), "\" stroke=\"#000000\" stroke-opacity=\"0.13\" stroke-width=\"0.5\"/>")));
}, 1, "", true);
lidAt_885 = Fn((V _arrowThis917, int _argc909, V C_915, V th_916, V _a913, V _a914, V[] _rest910) => {
double t_918 = 0;
V ey_919 = default;
V ez_920 = default;
V hinge_921 = default;
t_918 = ((ToNum(th_916) * PI_15) / 180D);
ey_919 = Arr(((V)(0D)), ((V)(FdLibm.Cos(t_918))), ((V)((-FdLibm.Sin(t_918)))));
ez_920 = Arr(((V)(0D)), ((V)(FdLibm.Sin(t_918))), ((V)(FdLibm.Cos(t_918))));
hinge_921 = Arr(((V)(0D)), ((V)(H_875)), ((V)((((-Dd_874) / 2D) - 1D))));
return Call(box3_48, V.Undef, C_915, NewObj(11).Put("c", Call(add_20, V.Undef, hinge_921, Call(mul_22, V.Undef, ez_920, ((V)(((Dd_874 / 2D) + 1D)))))).Put("ax", Arr(Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ey_919, ez_920)).Put("w", ((V)((W_873 + 2D)))).Put("h", ((V)(LH_876))).Put("d", ((V)((Dd_874 + 2D)))).Put("r", ((V)(4.6))).Put("col", FO_872).Put("mat", ((V)("foam"))).Put("dec", NewObj(4).Put("t", lidTop_882).Put("u", lidU_883).Put("f", Call(lidE_884, V.Undef, ((V)((W_873 + 2D))))).Put("r", Call(lidE_884, V.Undef, ((V)((Dd_874 + 2D))))).V).Put("olw", ((V)(0.4))).Put("olo", ((V)(0.55))).V);
return default;
}, 2, "", true);
Set(D_878, "fx", Fn((V _arrowThis929, int _argc922, V ctx_928, V _a925, V _a926, V _a927, V[] _rest923) => {
V C_930 = default;
V s_931 = default;
V body_932 = default;
V ANG_933 = default;
V bk_934 = default;
V fr_935 = default;
double x0_936 = 0;
double z0_937 = 0;
double IW_938 = 0;
double ID_939 = 0;
double IY_940 = 0;
V IN_941 = default;
V R_942 = default;
V its_943 = default;
V pack_944 = default;
C_930 = Call(cam_39, V.Undef, ctx_928);
s_931 = Call(shadow_44, V.Undef, C_930, ((V)(1D)), ((V)(3D)), ((V)(40D)), ((V)(26D)), ((V)(0.85)));
body_932 = Fn((V _arrowThis952, int _argc945, V o_951, V _a948, V _a949, V _a950, V[] _rest946) => {
return Call(box3_48, V.Undef, C_930, Object_assign(NewObj(10).Put("c", Arr(((V)(0D)), ((V)(0D)), ((V)(0D)))).Put("w", ((V)(W_873))).Put("h", ((V)(H_875))).Put("d", ((V)(Dd_874))).Put("r", ((V)(4D))).Put("col", FO_872).Put("mat", ((V)("foam"))).Put("dec", NewObj(2).Put("f", bodyF_880).Put("r", bodyR_881).V).Put("olw", ((V)(0.45))).Put("olo", ((V)(0.55))).V, o_951));
}, 1, "", true);
if (!(Truthy(open_871))) {
return NewObj(3).Put("defs", DEF10_37).Put("front", ((V)(JsStrBuf.Begin().V(Add(s_931, Call(body_932, V.Undef))).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_930, Arr(((V)(((-W_873) / 2D))), ((V)(H_875)), ((V)((Dd_874 / 2D)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect x=\"2\" y=\"-0.2\" width=\"", NumStr((W_873 - 4D)), "\" height=\"1.4\" fill=\"#000000\" opacity=\"0.12\"/></g>")).V(Call(lidAt_885, V.Undef, C_930, ((V)(0D)))).End()))).Put("bb", InvokeC(C_930, "bb", ref _ic[154], ((V)(4D)))).V;
}
ANG_933 = Call(easeA_54, V.Undef, ((V)(106D)), ((V)(11D)));
bk_934 = Arr();
fr_935 = Arr();
InvokeC(ANG_933, "forEach", ref _ic[156], Fn((V _arrowThis961, int _argc953, V a_959, V i_960, V _a957, V _a958, V[] _rest954) => {
return InvokeC((GeN(a_959, 72D) ? bk_934 : fr_935), "push", ref _ic[155], NewObj(2).Put("i", i_960).Put("s", Call(lidAt_885, V.Undef, C_930, a_959)).V);
}, 2, "", true));
s_931 = Add(s_931, Call(flip_53, V.Undef, bk_934, GetC(ANG_933, "length", ref _ic[157]), ((V)(0.85))));
x0_936 = (((-W_873) / 2D) + T_877);
z0_937 = (((-Dd_874) / 2D) + T_877);
IW_938 = (W_873 - (2D * T_877));
ID_939 = (Dd_874 - (2D * T_877));
IY_940 = 19.5;
IN_941 = ((V)("#ebe8df"));
s_931 = ((V)(JsStrBuf.Begin().V(s_931).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_930, Arr(((V)(x0_936)), ((V)(H_875)), ((V)(z0_937))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", NumStr(IW_938), "\" height=\"", NumStr((H_875 - 2D)), "\" fill=\"", ToStr(Call(shade_12, V.Undef, IN_941, Call(lit_40, V.Undef, C_930, Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))))), "\"/><rect width=\"", NumStr(IW_938), "\" height=\"", NumStr((H_875 - 2D)), "\" fill=\"url(#m10foam)\"/><rect width=\"", NumStr(IW_938), "\" height=\"", NumStr((H_875 - 2D)), "\" fill=\"url(#m10in)\"/></g>")).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_930, Arr(((V)(x0_936)), ((V)(H_875)), ((V)(z0_937))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", NumStr(ID_939), "\" height=\"", NumStr((H_875 - 2D)), "\" fill=\"", ToStr(Call(shade_12, V.Undef, IN_941, ((V)((ToNum(Call(lit_40, V.Undef, C_930, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))))) * 0.92))))), "\"/><rect width=\"", NumStr(ID_939), "\" height=\"", NumStr((H_875 - 2D)), "\" fill=\"url(#m10foam)\"/><rect width=\"", NumStr(ID_939), "\" height=\"", NumStr((H_875 - 2D)), "\" fill=\"url(#m10in)\"/></g>")).End()));
R_942 = Call(rng_30, V.Undef, ((V)("cool10")));
its_943 = Arr();
s_931 = ((V)(JsStrBuf.Begin().V(s_931).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_930, Arr(((V)(x0_936)), ((V)(IY_940)), ((V)(z0_937))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><rect width=\"", NumStr(IW_938), "\" height=\"", NumStr(ID_939), "\" fill=\"#d6ebf2\"/><rect width=\"", NumStr(IW_938), "\" height=\"", NumStr(ID_939), "\" fill=\"url(#m10t)\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(26D)), Fn((V _arrowThis968, int _argc962, V _a964, V _a965, V _a966, V _a967, V[] _rest963) => {
return ((V)(string.Concat("<circle cx=\"", NumStr(H204((ToNum(Call(R_942, V.Undef)) * IW_938))), "\" cy=\"", NumStr(H204((ToNum(Call(R_942, V.Undef)) * ID_939))), "\" r=\"", NumStr(H204((0.8 + (ToNum(Call(R_942, V.Undef)) * 1.6)))), "\" fill=\"#ffffff\" opacity=\"", NumStr(H615((0.35 + (ToNum(Call(R_942, V.Undef)) * 0.4)))), "\"/>")));
}, 0, "", true)), "join", ref _ic[158], ((V)("")))).S("</g>").End()));
Call(rep_18, V.Undef, ((V)(18D)), Fn((V _arrowThis976, int _argc969, V i_975, V _a972, V _a973, V _a974, V[] _rest970) => {
double x_977 = 0;
double z_978 = 0;
double sz_979 = 0;
x_977 = ((x0_936 + 3D) + (ToNum(Call(R_942, V.Undef)) * (IW_938 - 6D)));
z_978 = ((z0_937 + 3D) + (ToNum(Call(R_942, V.Undef)) * (ID_939 - 6D)));
sz_979 = (3.4 + (ToNum(Call(R_942, V.Undef)) * 2.4));
InvokeC(its_943, "push", ref _ic[159], NewObj(2).Put("z", ((V)((z_978 + (x_977 * 0.02))))).Put("s", Call(box3_48, V.Undef, C_930, NewObj(13).Put("c", Arr(((V)(x_977)), ((V)(((IY_940 - 1.2) + (ToNum(Call(R_942, V.Undef)) * 1.4)))), ((V)(z_978)))).Put("ax", Call(yawA_45, V.Undef, ((V)((ToNum(Call(R_942, V.Undef)) * PI_15))))).Put("w", ((V)(sz_979))).Put("h", ((V)((sz_979 * 0.8)))).Put("d", ((V)((sz_979 * 0.9)))).Put("r", ((V)(0.8))).Put("col", ((V)("#e6f5fb"))).Put("gl", ((V)(0.8))).Put("op", ((V)(0.92))).Put("olc", ((V)("#8fb7c8"))).Put("olw", ((V)(0.3))).Put("olo", ((V)(0.8))).Put("edge", ((V)(0.7))).V)).V);
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-17D))), ((V)((-9D))), ((V)(0D))), Arr(((V)((-7.5))), ((V)((-10D))), ((V)(1D))), Arr(((V)((-19D))), ((V)(3D)), ((V)(2D))), Arr(((V)(4D)), ((V)((-9.5))), ((V)(3D)))), "forEach", ref _ic[161], Fn((V _arrowThis993, int _argc980, V _a982, V _a983, V _a984, V _a985, V[] _rest981) => {
V x_988 = default;
V z_990 = default;
V ci_992 = default;
{ V _t986 = ListOf(_a982);
{ V _t987 = GetIdx(_t986, 0D);
x_988 = _t987; }
{ V _t989 = GetIdx(_t986, 1D);
z_990 = _t989; }
{ V _t991 = GetIdx(_t986, 2D);
ci_992 = _t991; }
}
return InvokeC(its_943, "push", ref _ic[160], NewObj(2).Put("z", z_990).Put("s", Call(can3_58, V.Undef, C_930, x_988, ((V)((IY_940 - 6D))), z_990, ((V)(3.2)), ((V)(12.5)), ci_992)).V);
}, 1, "", true));
pack_944 = Fn((V _arrowThis1005, int _argc994, V x_1000, V y_1001, V z_1002, V yw_1003, V[] _rest995) => {
Tup A_1006 = default;
V ax_1007 = default;
V tl_1004 = default;
tl_1004 = (_argc994 > 4 ? _rest995[0] : V.Undef);
A_1006 = CallT(yawA_45, V.Undef, yw_1003);
ax_1007 = Arr(A_1006.Get(0), Call(add_20, V.Undef, Call(mul_22, V.Undef, A_1006.Get(1), ((V)(FdLibm.Cos(ToNum(tl_1004))))), Call(mul_22, V.Undef, A_1006.Get(2), ((V)(FdLibm.Sin(ToNum(tl_1004)))))), Call(sub_21, V.Undef, Call(mul_22, V.Undef, A_1006.Get(2), ((V)(FdLibm.Cos(ToNum(tl_1004))))), Call(mul_22, V.Undef, A_1006.Get(1), ((V)(FdLibm.Sin(ToNum(tl_1004)))))));
return Call(box3_48, V.Undef, C_930, NewObj(10).Put("c", Arr(x_1000, y_1001, z_1002)).Put("ax", ax_1007).Put("w", ((V)(17D))).Put("h", ((V)(3.4))).Put("d", ((V)(11D))).Put("r", ((V)(2.4))).Put("col", ((V)("#2470d0"))).Put("gl", ((V)(0.85))).Put("dec", NewObj(1).Put("t", ((V)(string.Concat("<text x=\"8.5\" y=\"6.4\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"2.6\" fill=\"#ffffff\" fill-opacity=\"0.92\">ICE PACK</text><text x=\"8.5\" y=\"8.6\" text-anchor=\"middle\" font-family=\"Arial\" font-size=\"1.4\" fill=\"#cfe4ff\">reusable gel</text>")))).V).Put("olw", ((V)(0.35))).V);
return default;
}, 5, "", true);
InvokeC(its_943, "push", ref _ic[162], NewObj(2).Put("z", ((V)((-6D)))).Put("s", Call(pack_944, V.Undef, ((V)(14D)), ((V)((IY_940 - 0.6))), ((V)((-7D))), ((V)(0.25)), ((V)(0.18)))).V, NewObj(2).Put("z", ((V)(7D))).Put("s", Call(pack_944, V.Undef, ((V)(9D)), ((V)((IY_940 - 0.2))), ((V)(7D)), ((V)((-0.35))), ((V)((-0.12))))).V);
InvokeC(InvokeC(its_943, "sort", ref _ic[166], Fn((V _arrowThis1024, int _argc1016, V a_1022, V b_1023, V _a1020, V _a1021, V[] _rest1017) => {
return ((V)((ToNum(GetC(a_1022, "z", ref _ic[164])) - ToNum(GetC(b_1023, "z", ref _ic[165])))));
}, 2, "", true)), "forEach", ref _ic[167], Fn((V _arrowThis1015, int _argc1008, V q_1014, V _a1011, V _a1012, V _a1013, V[] _rest1009) => {
return (s_931 = Add(s_931, GetC(q_1014, "s", ref _ic[163])));
}, 1, "", true));
s_931 = Add(s_931, Call(mist_55, V.Undef, C_930, ((V)(0D)), ((V)((IY_940 + 4D))), ((V)(0D)), ((V)(4D)), ((V)(1.2))));
s_931 = Add(s_931, Add(Call(body_932, V.Undef, NewObj(1).Put("hole", NewObj(1).Put("t", ((V)(T_877))).V).V), Call(flip_53, V.Undef, fr_935, GetC(ANG_933, "length", ref _ic[168]), ((V)(0.85)))));
return NewObj(3).Put("defs", DEF10_37).Put("front", s_931).Put("bb", InvokeC(C_930, "bb", ref _ic[169], ((V)(8D)))).V;
return default;
}, 1, "", true));
return D_878;
return default;
}, 1, "", true));
Set(N_14, "mfr10", Fn((V _arrowThis1032, int _argc1025, V S_1031, V _a1028, V _a1029, V _a1030, V[] _rest1026) => {
V open_1033 = default;
V BC_1034 = default;
double W_1035 = 0;
double Dd_1036 = 0;
double H_1037 = 0;
double FT_1038 = 0;
double DT_1039 = 0;
double Z0_1040 = 0;
double ZF_1041 = 0;
double ID_1042 = 0;
V D_1043 = default;
V doorF_1044 = default;
V sideR_1045 = default;
V liner_1046 = default;
V doorAt_1047 = default;
open_1033 = Call(isPlay_31, V.Undef, S_1031);
BC_1034 = ((V)("#cfe8db"));
W_1035 = 34D;
Dd_1036 = 28D;
H_1037 = 40D;
FT_1038 = 1.6;
DT_1039 = 3D;
Z0_1040 = (-15D);
ZF_1041 = 13D;
ID_1042 = 2.6;
D_1043 = NewObj(3).Put("w", ((V)(40D))).Put("d", ((V)(40D))).Put("build", Fn((V _arrowThis1054, int _argc1048, V _a1050, V _a1051, V _a1052, V _a1053, V[] _rest1049) => {
return Arr();
}, 0, "build", true)).V;
doorF_1044 = ((V)(string.Concat(string.Concat("<rect x=\"0.7\" y=\"0.7\" width=\"", NumStr((W_1035 - 1.4)), "\" height=\"", NumStr((H_1037 - 1.4)), "\" rx=\"1.6\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.07\" stroke-width=\"0.5\"/><rect x=\"8\" y=\"2.4\" width=\"18\" height=\"2.8\" rx=\"1.4\" fill=\"#000000\" fill-opacity=\"0.24\"/><rect x=\"8\" y=\"2.4\" width=\"18\" height=\"1.2\" rx=\"0.6\" fill=\"#000000\" fill-opacity=\"0.2\"/><path d=\"M8.6 5H25.4\" stroke=\"#ffffff\" stroke-opacity=\"0.75\" stroke-width=\"0.4\"/>"), string.Concat("<rect x=\"20.5\" y=\"8.5\" width=\"9.5\" height=\"5.2\" rx=\"1.1\" fill=\"#12161a\" stroke=\"#6f8a80\" stroke-width=\"0.3\"/><text x=\"25.25\" y=\"12.35\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"3.3\" fill=\"#7fd6ff\">4\u00b0C</text><rect x=\"20.5\" y=\"8.5\" width=\"9.5\" height=\"2.2\" rx=\"1\" fill=\"#ffffff\" opacity=\"0.08\"/>"), string.Concat("<text x=\"17\" y=\"36.4\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"2.9\" fill=\"#5d8475\" letter-spacing=\"0.7\">chill\u00b76</text>"))));
sideR_1045 = ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis1062, int _argc1055, V i_1061, V _a1058, V _a1059, V _a1060, V[] _rest1056) => {
return ((V)(string.Concat("<rect x=\"", NumStr(H204((16D + (ToNum(i_1061) * 1.6)))), "\" y=\"30\" width=\"0.75\" height=\"6.5\" rx=\"0.37\" fill=\"#000000\" fill-opacity=\"0.3\"/>")));
}, 1, "", true)), "join", ref _ic[170], ((V)("")))).S(string.Concat("<path d=\"M1 0.6H", NumStr((Dd_1036 - 1D)), "\" stroke=\"#ffffff\" stroke-opacity=\"0.4\" stroke-width=\"0.4\"/>")).End()));
liner_1046 = ((V)(string.Concat(string.Concat("<rect x=\"2\" y=\"2\" width=\"", NumStr((W_1035 - 4D)), "\" height=\"", NumStr((H_1037 - 4D)), "\" rx=\"2\" fill=\"#eef4f2\"/><rect x=\"2\" y=\"2\" width=\"", NumStr((W_1035 - 4D)), "\" height=\"", NumStr((H_1037 - 4D)), "\" rx=\"2\" fill=\"none\" stroke=\"#9aaba5\" stroke-width=\"1.2\"/><rect x=\"5\" y=\"5\" width=\"", NumStr((W_1035 - 10D)), "\" height=\"", NumStr((H_1037 - 10D)), "\" rx=\"1.6\" fill=\"#000000\" fill-opacity=\"0.05\"/>"), string.Concat("<rect x=\"6\" y=\"28\" width=\"", NumStr((W_1035 - 12D)), "\" height=\"5\" rx=\"1\" fill=\"#dfe8e5\" stroke=\"#b5c2bd\" stroke-width=\"0.4\"/><rect x=\"14\" y=\"19.5\" width=\"6.4\" height=\"11\" rx=\"1.2\" fill=\"#2f9d4a\"/><rect x=\"14\" y=\"19.5\" width=\"6.4\" height=\"1.4\" rx=\"0.6\" fill=\"#c9ced2\"/><rect x=\"15\" y=\"21\" width=\"1.2\" height=\"9\" fill=\"#ffffff\" opacity=\"0.35\"/><rect x=\"6\" y=\"28\" width=\"", NumStr((W_1035 - 12D)), "\" height=\"1.2\" fill=\"#ffffff\" opacity=\"0.5\"/>"))));
doorAt_1047 = Fn((V _arrowThis1071, int _argc1063, V C_1069, V th_1070, V _a1067, V _a1068, V[] _rest1064) => {
double t_1072 = 0;
V ex_1073 = default;
V ez_1074 = default;
t_1072 = ((ToNum(th_1070) * PI_15) / 180D);
ex_1073 = Arr(((V)(FdLibm.Cos(t_1072))), ((V)(0D)), ((V)(FdLibm.Sin(t_1072))));
ez_1074 = Arr(((V)((-FdLibm.Sin(t_1072)))), ((V)(0D)), ((V)(FdLibm.Cos(t_1072))));
return Call(box3_48, V.Undef, C_1069, NewObj(10).Put("c", Call(add_20, V.Undef, Arr(((V)(((-W_1035) / 2D))), ((V)(FT_1038)), ((V)(ZF_1041))), Call(add_20, V.Undef, Call(mul_22, V.Undef, ex_1073, ((V)((W_1035 / 2D)))), Call(mul_22, V.Undef, ez_1074, ((V)((DT_1039 / 2D))))))).Put("ax", Arr(ex_1073, Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ez_1074)).Put("w", ((V)(W_1035))).Put("h", ((V)(H_1037))).Put("d", ((V)(DT_1039))).Put("r", ((V)(1.2))).Put("col", Call(shade_12, V.Undef, BC_1034, ((V)(1.04)))).Put("gl", ((V)(0.55))).Put("dec", NewObj(2).Put("f", doorF_1044).Put("b", liner_1046).V).Put("olw", ((V)(0.45))).V);
return default;
}, 2, "", true);
Set(D_1043, "fx", Fn((V _arrowThis1082, int _argc1075, V ctx_1081, V _a1078, V _a1079, V _a1080, V[] _rest1076) => {
V C_1083 = default;
V s_1084 = default;
V body_1085 = default;
double xi_1086 = 0;
double yb_1087 = 0;
double yt_1088 = 0;
double zi_1089 = 0;
double IW_1090 = 0;
double IH_1091 = 0;
double IDp_1092 = 0;
V IN_1093 = default;
double SY_1094 = 0;
V ANG_1095 = default;
C_1083 = Call(cam_39, V.Undef, ctx_1081);
s_1084 = Call(shadow_44, V.Undef, C_1083, ((V)(0D)), ((V)(1D)), ((V)(24D)), ((V)(22D)), ((V)(0.85)));
InvokeC(Arr(Arr(((V)((-13D))), ((V)((-11D)))), Arr(((V)(13D)), ((V)((-11D)))), Arr(((V)((-13D))), ((V)(13D))), Arr(((V)(13D)), ((V)(13D)))), "forEach", ref _ic[171], Fn((V _arrowThis1107, int _argc1096, V _a1098, V _a1099, V _a1100, V _a1101, V[] _rest1097) => {
V x_1104 = default;
V z_1106 = default;
{ V _t1102 = ListOf(_a1098);
{ V _t1103 = GetIdx(_t1102, 0D);
x_1104 = _t1103; }
{ V _t1105 = GetIdx(_t1102, 1D);
z_1106 = _t1105; }
}
return (s_1084 = Add(s_1084, Call(cyl3_50, V.Undef, C_1083, Arr(x_1104, ((V)(0D)), z_1106), Arr(x_1104, ((V)(FT_1038)), z_1106), ((V)(1.6)), ((V)("#2c2e31")), NewObj(2).Put("mat", ((V)("matte"))).Put("olw", ((V)(0.3))).V)));
}, 1, "", true));
body_1085 = Fn((V _arrowThis1115, int _argc1108, V o_1114, V _a1111, V _a1112, V _a1113, V[] _rest1109) => {
return Call(box3_48, V.Undef, C_1083, Object_assign(NewObj(9).Put("c", Arr(((V)(0D)), ((V)(FT_1038)), ((V)(((Z0_1040 + ZF_1041) / 2D))))).Put("w", ((V)(W_1035))).Put("h", ((V)(H_1037))).Put("d", ((V)((ZF_1041 - Z0_1040)))).Put("r", ((V)(3.2))).Put("col", BC_1034).Put("gl", ((V)(0.3))).Put("dec", NewObj(1).Put("r", sideR_1045).V).Put("olw", ((V)(0.45))).V, o_1114));
}, 1, "", true);
if (!(Truthy(open_1033))) {
return NewObj(3).Put("defs", DEF10_37).Put("front", Add(Add(s_1084, Call(body_1085, V.Undef)), Call(doorAt_1047, V.Undef, C_1083, ((V)(0D))))).Put("bb", InvokeC(C_1083, "bb", ref _ic[172], ((V)(4D)))).V;
}
xi_1086 = (((-W_1035) / 2D) + ID_1042);
yb_1087 = (FT_1038 + ID_1042);
yt_1088 = ((FT_1038 + H_1037) - ID_1042);
zi_1089 = (Z0_1040 + ID_1042);
IW_1090 = (W_1035 - (2D * ID_1042));
IH_1091 = (yt_1088 - yb_1087);
IDp_1092 = (ZF_1041 - zi_1089);
IN_1093 = ((V)("#eef4f6"));
SY_1094 = (FT_1038 + 19.5);
s_1084 = ((V)(JsStrBuf.Begin().V(s_1084).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_1083, Arr(((V)(xi_1086)), ((V)(yt_1088)), ((V)(zi_1089))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", NumStr(IW_1090), "\" height=\"", NumStr(IH_1091), "\" fill=\"", ToStr(Call(shade_12, V.Undef, IN_1093, Call(lit_40, V.Undef, C_1083, Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))))), "\"/><rect width=\"", NumStr(IW_1090), "\" height=\"", NumStr(IH_1091), "\" fill=\"url(#m10in)\" opacity=\"0.6\"/><rect x=\"2\" y=\"0.8\" width=\"", NumStr((IW_1090 - 4D)), "\" height=\"1\" rx=\"0.5\" fill=\"#bfeaff\"/>")).S(string.Concat("<g transform=\"translate(", NumStr((IW_1090 / 2D)), " ", NumStr((IH_1091 * 0.3)), ")\"><circle r=\"5.2\" fill=\"#dfe6e9\" stroke=\"#a9b4b9\" stroke-width=\"0.5\"/><g>", ToStr(Call(at_34, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(0.6)))), ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis1123, int _argc1116, V i_1122, V _a1119, V _a1120, V _a1121, V[] _rest1117) => {
return ((V)(string.Concat("<path d=\"M0 0Q2 -1.6 1.2 -4.4L-0.6 -4.2Q0.4 -2 0 0Z\" fill=\"#8f9aa0\" transform=\"rotate(", NumStr((ToNum(i_1122) * 72D)), ")\"/>")));
}, 1, "", true)), "join", ref _ic[173], ((V)("")))), "</g><circle r=\"1.1\" fill=\"#6f7a80\"/>", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis1131, int _argc1124, V i_1130, V _a1127, V _a1128, V _a1129, V[] _rest1125) => {
return ((V)(string.Concat("<circle r=\"", NumStr(H204((1.9 + (ToNum(i_1130) * 1.3)))), "\" fill=\"none\" stroke=\"#7d888e\" stroke-width=\"0.35\"/>")));
}, 1, "", true)), "join", ref _ic[174], ((V)("")))), "</g></g>")).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_1083, Arr(((V)(xi_1086)), ((V)(yt_1088)), ((V)(zi_1089))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", NumStr(IDp_1092), "\" height=\"", NumStr(IH_1091), "\" fill=\"", ToStr(Call(shade_12, V.Undef, IN_1093, ((V)((ToNum(Call(lit_40, V.Undef, C_1083, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))))) * 0.94))))), "\"/><rect width=\"", NumStr(IDp_1092), "\" height=\"", NumStr(IH_1091), "\" fill=\"url(#m10in)\" opacity=\"0.6\"/><path d=\"M0 ", NumStr(H204((yt_1088 - SY_1094))), "H", NumStr(IDp_1092), "\" stroke=\"#b9c6cc\" stroke-width=\"0.8\"/></g>")).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_1083, Arr(((V)(xi_1086)), ((V)(yb_1087)), ((V)(zi_1089))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><rect width=\"", NumStr(IW_1090), "\" height=\"", NumStr(IDp_1092), "\" fill=\"", ToStr(Call(shade_12, V.Undef, IN_1093, ((V)((ToNum(Call(lit_40, V.Undef, C_1083, Arr(((V)(0D)), ((V)(1D)), ((V)(0D))))) * 0.9))))), "\"/><rect width=\"", NumStr(IW_1090), "\" height=\"", NumStr(IDp_1092), "\" fill=\"url(#m10t)\"/></g>")).End()));
InvokeC(Arr(((V)((-9.5))), ((V)(0D)), ((V)(9.5))), "forEach", ref _ic[175], Fn((V _arrowThis1140, int _argc1132, V x_1138, V i_1139, V _a1136, V _a1137, V[] _rest1133) => {
return (s_1084 = Add(s_1084, Call(can3_58, V.Undef, C_1083, x_1138, ((V)(yb_1087)), ((V)((-2D))), ((V)(4D)), ((V)(13.5)), GetK(Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), i_1139))));
}, 2, "", true));
s_1084 = ((V)(JsStrBuf.Begin().V(s_1084).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_1083, Arr(((V)(xi_1086)), ((V)(SY_1094)), ((V)(zi_1089))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\">")).V(InvokeC(Call(rep_18, V.Undef, ((V)(13D)), Fn((V _arrowThis1148, int _argc1141, V i_1147, V _a1144, V _a1145, V _a1146, V[] _rest1142) => {
return ((V)(string.Concat("<path d=\"M", NumStr(H204((0.6 + (ToNum(i_1147) * 2.33)))), " 0.4V", NumStr(H204((IDp_1092 - 0.6))), "\" stroke=\"#7d868c\" stroke-width=\"0.55\"/><path d=\"M", NumStr(H204((0.45 + (ToNum(i_1147) * 2.33)))), " 0.4V", NumStr(H204((IDp_1092 - 0.6))), "\" stroke=\"#e8eef1\" stroke-width=\"0.28\"/>")));
}, 1, "", true)), "join", ref _ic[176], ((V)("")))).S(string.Concat("<path d=\"M0 1H", NumStr(IW_1090), "M0 ", NumStr(H204((IDp_1092 - 1D))), "H", NumStr(IW_1090), "\" stroke=\"#d5dde2\" stroke-width=\"0.9\"/></g>")).End()));
InvokeC(Arr(((V)((-9.5))), ((V)(0D)), ((V)(9.5))), "forEach", ref _ic[177], Fn((V _arrowThis1157, int _argc1149, V x_1155, V i_1156, V _a1153, V _a1154, V[] _rest1150) => {
return (s_1084 = Add(s_1084, Call(can3_58, V.Undef, C_1083, x_1155, ((V)(SY_1094)), ((V)((-2D))), ((V)(4D)), ((V)(13.5)), GetK(Arr(((V)(2D)), ((V)(3D)), ((V)(4D))), i_1156))));
}, 2, "", true));
s_1084 = ((V)(JsStrBuf.Begin().V(s_1084).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_1083, Arr(((V)(xi_1086)), ((V)(yt_1088)), ((V)(ZF_1041))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", NumStr(IW_1090), "\" height=\"", NumStr(IH_1091), "\" fill=\"url(#m10cold)\">", ToStr(Call(an_33, V.Undef, ((V)("opacity")), ((V)("0.85;1;0.85")), ((V)(3D)))), "</rect></g>")).V(Call(mist_55, V.Undef, C_1083, ((V)(0D)), ((V)((FT_1038 + 8D))), ((V)((ZF_1041 + 2D))), ((V)(3D)), ((V)(0.8)))).End()));
s_1084 = Add(s_1084, Call(body_1085, V.Undef, NewObj(2).Put("hole", NewObj(1).Put("f", Arr(((V)(ID_1042)), ((V)(ID_1042)), ((V)(ID_1042)), ((V)(ID_1042)))).V).Put("dec", NewObj(2).Put("r", sideR_1045).Put("f", ((V)(string.Concat("<rect x=\"", NumStr(ID_1042), "\" y=\"", NumStr(ID_1042), "\" width=\"", NumStr(IW_1090), "\" height=\"", NumStr(IH_1091), "\" fill=\"none\" stroke=\"#a9b8b2\" stroke-width=\"0.9\"/>")))).V).V));
ANG_1095 = Call(easeA_54, V.Undef, ((V)(108D)), ((V)(10D)));
s_1084 = Add(s_1084, Call(flip_53, V.Undef, InvokeC(ANG_1095, "map", ref _ic[178], Fn((V _arrowThis1166, int _argc1158, V a_1164, V i_1165, V _a1162, V _a1163, V[] _rest1159) => {
return NewObj(2).Put("i", i_1165).Put("s", Call(doorAt_1047, V.Undef, C_1083, a_1164)).V;
}, 2, "", true)), GetC(ANG_1095, "length", ref _ic[179]), ((V)(0.7))));
return NewObj(3).Put("defs", DEF10_37).Put("front", s_1084).Put("bb", InvokeC(C_1083, "bb", ref _ic[180], ((V)(6D)))).V;
return default;
}, 1, "", true));
return D_1043;
return default;
}, 1, "", true));
Set(N_14, "plas10", Fn((V _arrowThis1174, int _argc1167, V S_1173, V _a1170, V _a1171, V _a1172, V[] _rest1168) => {
double TW_1175 = 0;
double TH_1176 = 0;
double TD_1177 = 0;
double ZB_1178 = 0;
double ZF_1179 = 0;
V D_1180 = default;
V front_1181 = default;
V top_1182 = default;
V side_1183 = default;
TW_1175 = 140D;
TH_1176 = 84D;
TD_1177 = 7D;
ZB_1178 = 4.5;
ZF_1179 = (ZB_1178 + TD_1177);
D_1180 = NewObj(6).Put("w", ((V)(150D))).Put("d", ((V)(14D))).Put("mount", ((V)("wall"))).Put("elev", ((V)(40D))).Put("act", ((V)("watch"))).Put("use", NewObj(2).Put("x", ((V)(0D))).Put("z", ((V)(150D))).V).V;
Set(D_1180, "build", FnTup((V _arrowThis1190, int _argc1184, V _a1186, V _a1187, V _a1188, V _a1189, V[] _rest1185) => {
return new Tup(Call(slab_11, V.Undef, ((V)(0D)), ((V)((TH_1176 - 75D))), ((V)((ZF_1179 + 0.05))), ((V)(124D)), ((V)(70D)), ((V)(0.2)), ((V)("#000000")), NewObj(5).Put("scr", ((V)(1D))).Put("r", ((V)(0.5))).Put("emit", ((V)(1D))).Put("noOut", ((V)(1D))).Put("op", ((V)(0D))).V));
}, 0, "", true));
front_1181 = ((V)(string.Concat(string.Concat("<defs><linearGradient id=\"pl10s\" x1=\"0\" y1=\"0\" x2=\"0.9\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2b3036\"/><stop offset=\"0.55\" stop-color=\"#15181c\"/><stop offset=\"1\" stop-color=\"#0b0c0f\"/></linearGradient><linearGradient id=\"pl10k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e3e6e8\"/><stop offset=\"0.5\" stop-color=\"#b9bec2\"/><stop offset=\"1\" stop-color=\"#8e9499\"/></linearGradient></defs>", ""), string.Concat("<rect x=\"7.4\" y=\"4.4\" width=\"125.2\" height=\"71.2\" rx=\"0.6\" fill=\"#050506\"/><rect x=\"8\" y=\"5\" width=\"124\" height=\"70\" fill=\"url(#pl10s)\"/><path d=\"M71 5H101L79 75H49Z\" fill=\"#ffffff\" opacity=\"0.045\"/><path d=\"M104 5H112L90 75H82Z\" fill=\"#ffffff\" opacity=\"0.03\"/><rect x=\"8\" y=\"5\" width=\"124\" height=\"16\" fill=\"#ffffff\" opacity=\"0.025\"/>", ""), string.Concat("<path d=\"M8 5.3H132\" stroke=\"#ffffff\" stroke-opacity=\"0.12\" stroke-width=\"0.4\"/><rect x=\"0\" y=\"76.4\" width=\"", NumStr(TW_1175), "\" height=\"", NumStr((TH_1176 - 76.4)), "\" fill=\"url(#pl10k)\"/><rect x=\"4\" y=\"77.6\" width=\"52\" height=\"5.2\" fill=\"url(#m10perf)\"/><rect x=\"84\" y=\"77.6\" width=\"52\" height=\"5.2\" fill=\"url(#m10perf)\"/><path d=\"M0 76.5H", NumStr(TW_1175), "\" stroke=\"#ffffff\" stroke-opacity=\"0.8\" stroke-width=\"0.35\"/>"), string.Concat("<rect x=\"61\" y=\"78.2\" width=\"18\" height=\"4\" rx=\"0.6\" fill=\"#ced3d6\" stroke=\"#8e9499\" stroke-width=\"0.25\"/><text x=\"70\" y=\"81.2\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"2.6\" letter-spacing=\"1\" fill=\"#3b3f44\">PLASMA</text><circle cx=\"58.4\" cy=\"80.2\" r=\"0.62\" fill=\"#ff4a3a\"/><circle cx=\"58.4\" cy=\"80.2\" r=\"1.6\" fill=\"#ff4a3a\" opacity=\"0.25\"/>"))));
top_1182 = InvokeC(Call(rep_18, V.Undef, ((V)(34D)), Fn((V _arrowThis1198, int _argc1191, V i_1197, V _a1194, V _a1195, V _a1196, V[] _rest1192) => {
return ((V)(string.Concat("<rect x=\"", NumStr(H204((8D + (ToNum(i_1197) * 3.6)))), "\" y=\"2.2\" width=\"2.2\" height=\"2.6\" rx=\"0.4\" fill=\"#000000\" fill-opacity=\"0.55\"/>")));
}, 1, "", true)), "join", ref _ic[181], ((V)("")));
side_1183 = InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis1206, int _argc1199, V i_1205, V _a1202, V _a1203, V _a1204, V[] _rest1200) => {
return ((V)(string.Concat("<rect x=\"2.3\" y=\"", NumStr(H204((18D + (ToNum(i_1205) * 4.6)))), "\" width=\"2.4\" height=\"2.8\" rx=\"0.6\" fill=\"#2c2f34\" stroke=\"#000000\" stroke-width=\"0.2\"/>")));
}, 1, "", true)), "join", ref _ic[182], ((V)("")));
Set(D_1180, "fx", Fn((V _arrowThis1214, int _argc1207, V ctx_1213, V _a1210, V _a1211, V _a1212, V[] _rest1208) => {
V C_1215 = default;
JsStrBuf s_1216 = null;
V cb_1217 = default;
V cd_1218 = default;
C_1215 = Call(cam_39, V.Undef, ctx_1213);
s_1216 = new JsStrBuf(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_1215, Arr(((V)(((-TW_1175) / 2D))), ((V)(TH_1176)), ((V)(0.2))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect x=\"3\" y=\"5\" width=\"", NumStr(TW_1175), "\" height=\"", NumStr(TH_1176), "\" rx=\"3\" fill=\"#000000\" opacity=\"0.3\" filter=\"url(#m10b3)\"/></g>"));
s_1216.V(Call(box3_48, V.Undef, C_1215, NewObj(8).Put("c", Arr(((V)(62D)), ((V)(18D)), ((V)((ZB_1178 / 2D))))).Put("w", ((V)(3D))).Put("h", ((V)(44D))).Put("d", ((V)(ZB_1178))).Put("r", ((V)(0.6))).Put("col", ((V)("#2a2c30"))).Put("mat", ((V)("brush"))).Put("olw", ((V)(0.35))).V));
InvokeC(Arr(((V)((-34D))), ((V)(34D))), "forEach", ref _ic[183], Fn((V _arrowThis1226, int _argc1219, V x_1225, V _a1222, V _a1223, V _a1224, V[] _rest1220) => {
s_1216.V(Add(Call(box3_48, V.Undef, C_1215, NewObj(8).Put("c", Arr(x_1225, ((V)((-7D))), ((V)(2.4)))).Put("w", ((V)(3.2))).Put("h", ((V)(22D))).Put("d", ((V)(3D))).Put("r", ((V)(0.5))).Put("col", ((V)("#26282c"))).Put("mat", ((V)("brush"))).Put("olw", ((V)(0.35))).V), Call(cyl3_50, V.Undef, C_1215, Arr(x_1225, ((V)((-5.5))), ((V)(3.9))), Arr(x_1225, ((V)((-5.5))), ((V)(6.4))), ((V)(1.3)), ((V)("#3b3e43")), NewObj(2).Put("mat", ((V)("metal"))).Put("olw", ((V)(0.3))).V)));
return default;
}, 1, "", true));
cb_1217 = InvokeC(Arr(Arr(((V)(54D)), ((V)(1D)), ((V)(6D))), Arr(((V)(55D)), ((V)((-8D))), ((V)(6.5))), Arr(((V)(57.5)), ((V)((-16D))), ((V)(4.5))), Arr(((V)(56D)), ((V)((-26D))), ((V)(2D)))), "map", ref _ic[184], Fn((V _arrowThis1234, int _argc1227, V q_1233, V _a1230, V _a1231, V _a1232, V[] _rest1228) => {
return InvokeSpread(C_1215, "p", new ArrBuilder().Spread(q_1233).V);
}, 1, "", true));
cd_1218 = ((V)(string.Concat("M", ToStr(Call(P2_19, V.Undef, GetIdx(cb_1217, 0D))), "C", ToStr(Call(P2_19, V.Undef, GetIdx(cb_1217, 1D))), " ", ToStr(Call(P2_19, V.Undef, GetIdx(cb_1217, 2D))), " ", ToStr(Call(P2_19, V.Undef, GetIdx(cb_1217, 3D))))));
s_1216.S(string.Concat("<path d=\"", ToStr(cd_1218), "\" stroke=\"#0e0f11\" stroke-width=\"2.1\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"", ToStr(cd_1218), "\" stroke=\"#4a4d52\" stroke-width=\"0.6\" fill=\"none\" stroke-linecap=\"round\" transform=\"translate(-0.5 -0.3)\"/>"));
s_1216.V(Call(box3_48, V.Undef, C_1215, NewObj(11).Put("c", Arr(((V)(0D)), ((V)(0D)), ((V)((ZB_1178 + (TD_1177 / 2D)))))).Put("w", ((V)(TW_1175))).Put("h", ((V)(TH_1176))).Put("d", ((V)(TD_1177))).Put("r", ((V)(1.4))).Put("col", ((V)("#17181c"))).Put("gl", ((V)(0.9))).Put("dec", NewObj(3).Put("f", front_1181).Put("t", top_1182).Put("r", side_1183).V).Put("olc", ((V)("#050506"))).Put("olw", ((V)(0.6))).Put("edge", ((V)(0.25))).V));
return NewObj(3).Put("defs", DEF10_37).Put("front", ((V)(s_1216.Str))).Put("bb", InvokeC(C_1215, "bb", ref _ic[185], ((V)(6D)))).V;
return default;
}, 1, "", true));
return D_1180;
return default;
}, 1, "", true));
Set(N_14, "cproj10", Fn((V _arrowThis1242, int _argc1235, V S_1241, V _a1238, V _a1239, V _a1240, V[] _rest1236) => {
double PW_1243 = 0;
double PH_1244 = 0;
double PD_1245 = 0;
double LX_1246 = 0;
double LY_1247 = 0;
V D_1248 = default;
V lens_1249 = default;
V front_1250 = default;
V top_1251 = default;
V side_1252 = default;
PW_1243 = 42D;
PH_1244 = 13D;
PD_1245 = 34D;
LX_1246 = (-10D);
LY_1247 = 6.6;
D_1248 = NewObj(4).Put("w", ((V)(50D))).Put("d", ((V)(40D))).Put("mount", ((V)("ceil"))).Put("build", Fn((V _arrowThis1259, int _argc1253, V _a1255, V _a1256, V _a1257, V _a1258, V[] _rest1254) => {
return Arr();
}, 0, "build", true)).V;
lens_1249 = Fn((V _arrowThis1267, int _argc1260, V cr_1266, V _a1263, V _a1264, V _a1265, V[] _rest1261) => {
return ((V)(string.Concat("<defs><radialGradient id=\"cp10g\" cx=\"42%\" cy=\"38%\" r=\"62%\"><stop offset=\"0\" stop-color=\"#4b4f9a\"/><stop offset=\"0.45\" stop-color=\"#1d2244\"/><stop offset=\"1\" stop-color=\"#05060a\"/></radialGradient></defs><circle r=\"", NumStr(H204(ToNum(cr_1266))), "\" fill=\"#111215\"/><circle r=\"", NumStr(H204((ToNum(cr_1266) * 0.8))), "\" fill=\"url(#cp10g)\"/><circle r=\"", NumStr(H204((ToNum(cr_1266) * 0.8))), "\" fill=\"none\" stroke=\"#3a3d44\" stroke-width=\"0.3\"/><path d=\"M", NumStr(H204(((-ToNum(cr_1266)) * 0.62))), " ", NumStr(H204(((-ToNum(cr_1266)) * 0.1))), "A", NumStr(H204((ToNum(cr_1266) * 0.64))), " ", NumStr(H204((ToNum(cr_1266) * 0.64))), " 0 0 1 ", NumStr(H204((ToNum(cr_1266) * 0.1))), " ", NumStr(H204(((-ToNum(cr_1266)) * 0.62))), "\" stroke=\"#7affc8\" stroke-opacity=\"0.45\" stroke-width=\"0.35\" fill=\"none\"/><path d=\"M", NumStr(H204((ToNum(cr_1266) * 0.5))), " ", NumStr(H204((ToNum(cr_1266) * 0.2))), "A", NumStr(H204((ToNum(cr_1266) * 0.55))), " ", NumStr(H204((ToNum(cr_1266) * 0.55))), " 0 0 1 ", NumStr(H204(((-ToNum(cr_1266)) * 0.1))), " ", NumStr(H204((ToNum(cr_1266) * 0.55))), "\" stroke=\"#ff7ae0\" stroke-opacity=\"0.35\" stroke-width=\"0.3\" fill=\"none\"/><ellipse cx=\"", NumStr(H204(((-ToNum(cr_1266)) * 0.28))), "\" cy=\"", NumStr(H204(((-ToNum(cr_1266)) * 0.3))), "\" rx=\"", NumStr(H204((ToNum(cr_1266) * 0.22))), "\" ry=\"", NumStr(H204((ToNum(cr_1266) * 0.13))), "\" fill=\"#ffffff\" opacity=\"0.75\" transform=\"rotate(-35 ", NumStr(H204(((-ToNum(cr_1266)) * 0.28))), " ", NumStr(H204(((-ToNum(cr_1266)) * 0.3))), ")\"/>")));
}, 1, "", true);
front_1250 = ((V)(JsStrBuf.Begin().S(string.Concat("<circle cx=\"", NumStr(((PW_1243 / 2D) + LX_1246)), "\" cy=\"", NumStr((PH_1244 - LY_1247)), "\" r=\"6.6\" fill=\"#1b1d20\"/><circle cx=\"", NumStr(((PW_1243 / 2D) + LX_1246)), "\" cy=\"", NumStr((PH_1244 - LY_1247)), "\" r=\"6.6\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.5\" stroke-width=\"0.35\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis1275, int _argc1268, V i_1274, V _a1271, V _a1272, V _a1273, V[] _rest1269) => {
return ((V)(string.Concat("<rect x=\"", NumStr(H204((24D + (ToNum(i_1274) * 1.65)))), "\" y=\"2.6\" width=\"0.8\" height=\"7.8\" rx=\"0.4\" fill=\"#000000\" fill-opacity=\"0.42\"/>")));
}, 1, "", true)), "join", ref _ic[186], ((V)("")))).S(string.Concat("<text x=\"31\" y=\"12.1\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"1.5\" fill=\"#9aa1a6\" letter-spacing=\"0.3\">FULL HD 1080p</text>")).End()));
top_1251 = ((V)(string.Concat(string.Concat("<circle cx=\"31\" cy=\"23\" r=\"4.2\" fill=\"#e2e5e5\" stroke=\"#b9bfc1\" stroke-width=\"0.35\"/><circle cx=\"31\" cy=\"23\" r=\"1.5\" fill=\"#f4f5f5\" stroke=\"#aab0b3\" stroke-width=\"0.3\"/>", ToStr(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(90D)), ((V)(180D)), ((V)(270D))), "map", ref _ic[187], Fn((V _arrowThis1283, int _argc1276, V a_1282, V _a1279, V _a1280, V _a1281, V[] _rest1277) => {
return ((V)(string.Concat("<path d=\"M31 19.6l0.9 1.1h-1.8z\" fill=\"#8f979b\" transform=\"rotate(", ToStr(a_1282), " 31 23)\"/>")));
}, 1, "", true)), "join", ref _ic[188], ((V)("")))), "<circle cx=\"37\" cy=\"29.5\" r=\"1.3\" fill=\"#e7eaea\" stroke=\"#aab0b3\" stroke-width=\"0.3\"/><circle cx=\"37\" cy=\"27.3\" r=\"0.45\" fill=\"#3fd0ff\">", ToStr(Call(an_33, V.Undef, ((V)("opacity")), ((V)("1;0.25;1")), ((V)(2.4)))), "</circle>"), string.Concat("<rect x=\"5.5\" y=\"24\" width=\"10\" height=\"2\" rx=\"1\" fill=\"#c9cecf\"/><rect x=\"9\" y=\"23.6\" width=\"2.4\" height=\"2.8\" rx=\"0.6\" fill=\"#8f979b\"/><text x=\"21\" y=\"9\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"2.6\" fill=\"#b5bbbd\" letter-spacing=\"1.2\">LUMINA</text>"))));
side_1252 = InvokeC(Call(rep_18, V.Undef, ((V)(11D)), Fn((V _arrowThis1291, int _argc1284, V i_1290, V _a1287, V _a1288, V _a1289, V[] _rest1285) => {
return ((V)(string.Concat("<rect x=\"", NumStr(H204((5D + (ToNum(i_1290) * 2.2)))), "\" y=\"2.4\" width=\"1.1\" height=\"8.4\" rx=\"0.55\" fill=\"#000000\" fill-opacity=\"0.4\"/>")));
}, 1, "", true)), "join", ref _ic[189], ((V)("")));
Set(D_1248, "fx", Fn((V _arrowThis1299, int _argc1292, V ctx_1298, V _a1295, V _a1296, V _a1297, V[] _rest1293) => {
V C_1300 = default;
JsStrBuf s_1301 = null;
C_1300 = Call(cam_39, V.Undef, ctx_1298);
s_1301 = new JsStrBuf("");
s_1301.V(Call(box3_48, V.Undef, C_1300, NewObj(10).Put("c", Arr(((V)(0D)), ((V)(0D)), ((V)(0D)))).Put("w", ((V)(PW_1243))).Put("h", ((V)(PH_1244))).Put("d", ((V)(PD_1245))).Put("r", ((V)(5D))).Put("col", ((V)("#eceeed"))).Put("gl", ((V)(0.35))).Put("mat", ((V)("noise"))).Put("dec", NewObj(3).Put("f", front_1250).Put("t", top_1251).Put("r", side_1252).V).Put("olw", ((V)(0.45))).V));
s_1301.V(Add(Call(cyl3_50, V.Undef, C_1300, Arr(((V)(LX_1246)), ((V)(LY_1247)), ((V)(((PD_1245 / 2D) - 0.3)))), Arr(((V)(LX_1246)), ((V)(LY_1247)), ((V)(((PD_1245 / 2D) + 2.2)))), ((V)(5.9)), ((V)("#2b2d31")), NewObj(2).Put("mat", ((V)("metal"))).Put("olw", ((V)(0.35))).V), Call(cyl3_50, V.Undef, C_1300, Arr(((V)(LX_1246)), ((V)(LY_1247)), ((V)(((PD_1245 / 2D) + 2.2)))), Arr(((V)(LX_1246)), ((V)(LY_1247)), ((V)(((PD_1245 / 2D) + 4.2)))), ((V)(5.3)), ((V)("#1a1b1e")), NewObj(3).Put("mat", ((V)("gloss"))).Put("cap", lens_1249).Put("olw", ((V)(0.35))).V)));
InvokeC(InvokeC(Arr(Arr(((V)((-14D))), ((V)((-11D)))), Arr(((V)(14D)), ((V)((-11D)))), Arr(((V)((-14D))), ((V)(11D))), Arr(((V)(14D)), ((V)(11D)))), "sort", ref _ic[190], Fn((V _arrowThis1322, int _argc1314, V a_1320, V b_1321, V _a1318, V _a1319, V[] _rest1315) => {
return ((V)((ToNum(GetIdx(a_1320, 1D)) - ToNum(GetIdx(b_1321, 1D)))));
}, 2, "", true)), "forEach", ref _ic[191], Fn((V _arrowThis1313, int _argc1302, V _a1304, V _a1305, V _a1306, V _a1307, V[] _rest1303) => {
V x_1310 = default;
V z_1312 = default;
{ V _t1308 = ListOf(_a1304);
{ V _t1309 = GetIdx(_t1308, 0D);
x_1310 = _t1309; }
{ V _t1311 = GetIdx(_t1308, 1D);
z_1312 = _t1311; }
}
return ((V)(s_1301.V(Add(Call(cyl3_50, V.Undef, C_1300, Arr(((V)((ToNum(x_1310) * 0.4))), ((V)((PH_1244 + 2.6))), ((V)((ToNum(z_1312) * 0.4)))), Arr(x_1310, ((V)((PH_1244 + 0.2))), z_1312), ((V)(0.75)), ((V)("#2b2d31")), NewObj(2).Put("mat", ((V)("metal"))).Put("olw", ((V)(0.25))).V), Call(cyl3_50, V.Undef, C_1300, Arr(x_1310, ((V)(PH_1244)), z_1312), Arr(x_1310, ((V)((PH_1244 + 0.8))), z_1312), ((V)(1.5)), ((V)("#2b2d31")), NewObj(2).Put("mat", ((V)("metal"))).Put("olw", ((V)(0.25))).V))).Str));
}, 1, "", true));
s_1301.V(Add(Call(cyl3_50, V.Undef, C_1300, Arr(((V)(0D)), ((V)((PH_1244 + 1.6))), ((V)(0D))), Arr(((V)(0D)), ((V)((PH_1244 + 4D))), ((V)(0D))), ((V)(3.4)), ((V)("#232428")), NewObj(2).Put("mat", ((V)("metal"))).Put("olw", ((V)(0.35))).V), Call(cyl3_50, V.Undef, C_1300, Arr(((V)(0D)), ((V)((PH_1244 + 4D))), ((V)(0D))), Arr(((V)(0D)), ((V)(34D)), ((V)(0D))), ((V)(1.25)), ((V)("#cdd3d7")), NewObj(2).Put("mat", ((V)("chrome"))).Put("olw", ((V)(0.3))).V)));
s_1301.V(Add(Add(Call(cyl3_50, V.Undef, C_1300, Arr(((V)(0D)), ((V)(32.5)), ((V)(0D))), Arr(((V)(0D)), ((V)(35.5)), ((V)(0D))), ((V)(2.3)), ((V)("#232428")), NewObj(2).Put("mat", ((V)("metal"))).Put("olw", ((V)(0.3))).V), Call(cyl3_50, V.Undef, C_1300, Arr(((V)(2.1)), ((V)(34D)), ((V)(0D))), Arr(((V)(4.6)), ((V)(34D)), ((V)(0D))), ((V)(0.7)), ((V)("#3b3e43")), NewObj(2).Put("mat", ((V)("metal"))).Put("olw", ((V)(0.25))).V)), Call(cyl3_50, V.Undef, C_1300, Arr(((V)(0D)), ((V)(35.5)), ((V)(0D))), Arr(((V)(0D)), ((V)(49D)), ((V)(0D))), ((V)(1.75)), ((V)("#cdd3d7")), NewObj(2).Put("mat", ((V)("chrome"))).Put("olw", ((V)(0.3))).V)));
s_1301.V(Call(cyl3_50, V.Undef, C_1300, Arr(((V)(0D)), ((V)(49D)), ((V)(0D))), Arr(((V)(0D)), ((V)(51D)), ((V)(0D))), ((V)(8.5)), ((V)("#eceeed")), NewObj(2).Put("cap", Fn((V _arrowThis1330, int _argc1323, V cr_1329, V _a1326, V _a1327, V _a1328, V[] _rest1324) => {
return InvokeC(InvokeC(Arr(((V)(0D)), ((V)(120D)), ((V)(240D))), "map", ref _ic[192], Fn((V _arrowThis1338, int _argc1331, V a_1337, V _a1334, V _a1335, V _a1336, V[] _rest1332) => {
return ((V)(string.Concat("<circle cx=\"", NumStr(H204(((ToNum(cr_1329) * 0.68) * FdLibm.Cos(((ToNum(a_1337) * PI_15) / 180D))))), "\" cy=\"", NumStr(H204(((ToNum(cr_1329) * 0.68) * FdLibm.Sin(((ToNum(a_1337) * PI_15) / 180D))))), "\" r=\"0.7\" fill=\"#b9bfc1\" stroke=\"#8f979b\" stroke-width=\"0.2\"/>")));
}, 1, "", true)), "join", ref _ic[193], ((V)("")));
}, 1, "cap", true)).Put("olw", ((V)(0.35))).V));
return NewObj(3).Put("defs", DEF10_37).Put("front", ((V)(s_1301.Str))).Put("bb", InvokeC(C_1300, "bb", ref _ic[194], ((V)(4D)))).V;
return default;
}, 1, "", true));
return D_1248;
return default;
}, 1, "", true));
Set(N_14, "sbar10", Fn((V _arrowThis1346, int _argc1339, V S_1345, V _a1342, V _a1343, V _a1344, V[] _rest1340) => {
V on_1347 = default;
double BW_1348 = 0;
double BH_1349 = 0;
double BD_1350 = 0;
double WW_1351 = 0;
double WH_1352 = 0;
double WD_1353 = 0;
V D_1354 = default;
V pump_1355 = default;
V wF_1356 = default;
V bF_1357 = default;
V bT_1358 = default;
on_1347 = Call(isPlay_31, V.Undef, S_1345);
BW_1348 = 86D;
BH_1349 = 7.2;
BD_1350 = 9D;
WW_1351 = 24D;
WH_1352 = 30D;
WD_1353 = 27D;
D_1354 = NewObj(3).Put("w", ((V)(116D))).Put("d", ((V)(46D))).Put("build", Fn((V _arrowThis1365, int _argc1359, V _a1361, V _a1362, V _a1363, V _a1364, V[] _rest1360) => {
return Arr();
}, 0, "build", true)).V;
pump_1355 = (Truthy(on_1347) ? Call(at_34, V.Undef, ((V)("scale")), ((V)("1;1.07;0.98;1")), ((V)(0.42)), ((V)(0D)), Call(SPL_35, V.Undef, ((V)(3D)))) : ((V)("")));
wF_1356 = ((V)(string.Concat(string.Concat("<defs><radialGradient id=\"sb10c\" cx=\"45%\" cy=\"40%\" r=\"60%\"><stop offset=\"0\" stop-color=\"#4a4d53\"/><stop offset=\"0.7\" stop-color=\"#1c1d21\"/><stop offset=\"1\" stop-color=\"#0c0c0e\"/></radialGradient><radialGradient id=\"sb10d\" cx=\"38%\" cy=\"32%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#9aa0a8\"/><stop offset=\"0.45\" stop-color=\"#3a3d43\"/><stop offset=\"1\" stop-color=\"#101113\"/></radialGradient></defs>", ""), string.Concat("<circle cx=\"12\" cy=\"12.5\" r=\"9.9\" fill=\"#070708\"/><circle cx=\"12\" cy=\"12.5\" r=\"9.9\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.18\" stroke-width=\"0.35\"/><g transform=\"translate(12 12.5)\"><g>", ToStr(pump_1355), "<circle r=\"9.1\" fill=\"#26272b\"/><circle r=\"9.1\" fill=\"none\" stroke=\"#3d3f44\" stroke-width=\"1.2\"/><path d=\"M-6.5 -6.5A9.2 9.2 0 0 1 6.5 -6.5\" stroke=\"#ffffff\" stroke-opacity=\"0.22\" stroke-width=\"0.7\" fill=\"none\"/><circle r=\"7.6\" fill=\"url(#sb10c)\"/><circle r=\"7.6\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.5\" stroke-width=\"0.4\"/>", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis1373, int _argc1366, V i_1372, V _a1369, V _a1370, V _a1371, V[] _rest1367) => {
return ((V)(string.Concat("<circle r=\"", NumStr(H204((3.8 + (ToNum(i_1372) * 1.2)))), "\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.18\" stroke-width=\"0.25\"/>")));
}, 1, "", true)), "join", ref _ic[195], ((V)("")))), "<circle r=\"2.9\" fill=\"url(#sb10d)\"/></g></g>"), string.Concat("<rect x=\"6\" y=\"25\" width=\"12\" height=\"2.8\" rx=\"1.4\" fill=\"#040405\"/><path d=\"M6.8 27.6H17.2\" stroke=\"#ffffff\" stroke-opacity=\"0.2\" stroke-width=\"0.3\"/><text x=\"12\" y=\"1.9\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"1.3\" fill=\"#8f949a\" letter-spacing=\"0.6\">SUB\u00b72.1</text>"))));
bF_1357 = ((V)(JsStrBuf.Begin().S(string.Concat("<text x=\"", NumStr((BW_1348 / 2D)), "\" y=\"3.6\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"1.6\" fill=\"#a9aeb3\" letter-spacing=\"0.8\">SOUNDBAR</text>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis1381, int _argc1374, V i_1380, V _a1377, V _a1378, V _a1379, V[] _rest1375) => {
return ((V)(string.Concat("<circle cx=\"", NumStr(H204((((BW_1348 / 2D) - 4D) + (ToNum(i_1380) * 2D)))), "\" cy=\"5.6\" r=\"0.36\" fill=\"#ffffff\" opacity=\"", NumStr((Truthy(on_1347) ? 0.9 : 0.25)), "\">", ToStr((Truthy(on_1347) ? Call(an_33, V.Undef, ((V)("opacity")), GetIdx(Arr(((V)("0.2;0.95;0.4;0.9;0.2")), ((V)("0.6;0.2;0.95;0.3;0.6")), ((V)("0.9;0.4;0.2;0.95;0.9"))), (ToNum(i_1380) % 3D)), ((V)((0.9 + (ToNum(i_1380) * 0.07)))), ((V)(((-ToNum(i_1380)) * 0.13)))) : ((V)("")))), "</circle>")));
}, 1, "", true)), "join", ref _ic[196], ((V)("")))).End()));
bT_1358 = ((V)(JsStrBuf.Begin().V(InvokeC(InvokeC(Arr(Arr(((V)("\u23fb")), ((V)(62D))), Arr(((V)("\u2013")), ((V)(67D))), Arr(((V)("+")), ((V)(72D))), Arr(((V)("\u25e6")), ((V)(77D)))), "map", ref _ic[197], Fn((V _arrowThis1393, int _argc1382, V _a1384, V _a1385, V _a1386, V _a1387, V[] _rest1383) => {
V g_1390 = default;
V x_1392 = default;
{ V _t1388 = ListOf(_a1384);
{ V _t1389 = GetIdx(_t1388, 0D);
g_1390 = _t1389; }
{ V _t1391 = GetIdx(_t1388, 1D);
x_1392 = _t1391; }
}
return ((V)(string.Concat("<circle cx=\"", ToStr(x_1392), "\" cy=\"4.5\" r=\"1.5\" fill=\"#17181b\" stroke=\"#3a3c41\" stroke-width=\"0.3\"/><circle cx=\"", NumStr((ToNum(x_1392) - 0.3)), "\" cy=\"4.2\" r=\"1.1\" fill=\"#ffffff\" opacity=\"0.06\"/><text x=\"", ToStr(x_1392), "\" y=\"5.15\" text-anchor=\"middle\" font-family=\"Arial\" font-size=\"1.7\" fill=\"#9aa0a6\">", ToStr(g_1390), "</text>")));
}, 1, "", true)), "join", ref _ic[198], ((V)("")))).S(string.Concat("<circle cx=\"10\" cy=\"4.5\" r=\"0.55\" fill=\"", (Truthy(on_1347) ? "#3fa8ff" : "#2a4a6a"), "\"/>")).End()));
Set(D_1354, "fx", Fn((V _arrowThis1401, int _argc1394, V ctx_1400, V _a1397, V _a1398, V _a1399, V[] _rest1395) => {
V C_1402 = default;
V s_1403 = default;
C_1402 = Call(cam_39, V.Undef, ctx_1400);
s_1403 = Add(Call(shadow_44, V.Undef, C_1402, ((V)(34D)), ((V)((-6D))), ((V)(20D)), ((V)(20D)), ((V)(0.8))), Call(shadow_44, V.Undef, C_1402, ((V)((-16D))), ((V)(13D)), ((V)(48D)), ((V)(9D)), ((V)(0.7))));
InvokeC(Arr(Arr(((V)(24D)), ((V)((-17D)))), Arr(((V)(44D)), ((V)((-17D)))), Arr(((V)(24D)), ((V)(5D))), Arr(((V)(44D)), ((V)(5D)))), "forEach", ref _ic[199], Fn((V _arrowThis1415, int _argc1404, V _a1406, V _a1407, V _a1408, V _a1409, V[] _rest1405) => {
V x_1412 = default;
V z_1414 = default;
{ V _t1410 = ListOf(_a1406);
{ V _t1411 = GetIdx(_t1410, 0D);
x_1412 = _t1411; }
{ V _t1413 = GetIdx(_t1410, 1D);
z_1414 = _t1413; }
}
return (s_1403 = Add(s_1403, Call(cyl3_50, V.Undef, C_1402, Arr(x_1412, ((V)(0D)), z_1414), Arr(x_1412, ((V)(1.2)), z_1414), ((V)(1.5)), ((V)("#151517")), NewObj(2).Put("mat", ((V)("matte"))).Put("ol", ((V)(0D))).V)));
}, 1, "", true));
s_1403 = Add(s_1403, Call(box3_48, V.Undef, C_1402, NewObj(12).Put("c", Arr(((V)(34D)), ((V)(1.2)), ((V)((-6D))))).Put("w", ((V)(WW_1351))).Put("h", ((V)(WH_1352))).Put("d", ((V)(WD_1353))).Put("r", ((V)(1.8))).Put("col", ((V)("#1d1e22"))).Put("mat", ((V)("noise"))).Put("gl", ((V)(0.15))).Put("dec", NewObj(2).Put("f", wF_1356).Put("t", ((V)(string.Concat("<text x=\"12\" y=\"25\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"1.6\" fill=\"#55585e\" letter-spacing=\"1\">BASS</text>")))).V).Put("olc", ((V)("#060607"))).Put("olw", ((V)(0.5))).Put("edge", ((V)(0.18))).V));
s_1403 = Add(s_1403, Call(box3_48, V.Undef, C_1402, NewObj(13).Put("c", Arr(((V)((-16D))), ((V)(0.6)), ((V)(13D)))).Put("w", ((V)(BW_1348))).Put("h", ((V)(BH_1349))).Put("d", ((V)(BD_1350))).Put("r", ((V)(3.6))).Put("col", ((V)("#232428"))).Put("mat", ((V)("mesh"))).Put("tpat", ((V)("noise"))).Put("gl", ((V)(0.1))).Put("dec", NewObj(2).Put("f", bF_1357).Put("t", bT_1358).V).Put("olc", ((V)("#060607"))).Put("olw", ((V)(0.5))).Put("edge", ((V)(0.2))).V));
return NewObj(3).Put("defs", DEF10_37).Put("front", s_1403).Put("bb", InvokeC(C_1402, "bb", ref _ic[200], ((V)(4D)))).V;
return default;
}, 1, "", true));
return D_1354;
return default;
}, 1, "", true));
Set(N_14, "popr10", Fn((V _arrowThis1423, int _argc1416, V S_1422, V _a1419, V _a1420, V _a1421, V[] _rest1417) => {
double BZ_1424 = 0;
double BR_1425 = 0;
double HR_1426 = 0;
double BX_1427 = 0;
double BWZ_1428 = 0;
V D_1429 = default;
BZ_1424 = (-4D);
BR_1425 = 12D;
HR_1426 = 10.6;
BX_1427 = 0D;
BWZ_1428 = 24D;
D_1429 = NewObj(3).Put("w", ((V)(44D))).Put("d", ((V)(62D))).Put("build", Fn((V _arrowThis1436, int _argc1430, V _a1432, V _a1433, V _a1434, V _a1435, V[] _rest1431) => {
return Arr();
}, 0, "build", true)).V;
Set(D_1429, "fx", Fn((V _arrowThis1444, int _argc1437, V ctx_1443, V _a1440, V _a1441, V _a1442, V[] _rest1438) => {
V C_1445 = default;
V th_1446 = default;
V R_1447 = default;
V s_1448 = default;
V kc_1449 = default;
double rx_1450 = 0;
double ry_1451 = 0;
V ring_1452 = default;
double tl_1453 = 0;
V ey_1454 = default;
V ez_1455 = default;
V H_1456 = default;
double hx_1457 = 0;
V rimP_1458 = default;
V heap_1459 = default;
V rimF_1460 = default;
V m0_1461 = default;
C_1445 = Call(cam_39, V.Undef, ctx_1443);
th_1446 = GetC(C_1445, "thV", ref _ic[201]);
R_1447 = Call(rng_30, V.Undef, ((V)("popr10")));
s_1448 = Add(Call(shadow_44, V.Undef, C_1445, ((V)(0D)), ((V)(BZ_1424)), ((V)(17D)), ((V)(15D)), ((V)(0.85))), Call(shadow_44, V.Undef, C_1445, ((V)(BX_1427)), ((V)(BWZ_1428)), ((V)(17D)), ((V)(13D)), ((V)(0.8))));
s_1448 = Add(s_1448, Add(Add(Call(cyl3_50, V.Undef, C_1445, Arr(((V)(0D)), ((V)(0D)), ((V)(BZ_1424))), Arr(((V)(0D)), ((V)(1.6)), ((V)(BZ_1424))), ((V)((BR_1425 + 0.4))), ((V)("#3a3b3f")), NewObj(2).Put("mat", ((V)("matte"))).Put("olw", ((V)(0.35))).V), Call(cyl3_50, V.Undef, C_1445, Arr(((V)(0D)), ((V)(1.6)), ((V)(BZ_1424))), Arr(((V)(0D)), ((V)(12.6)), ((V)(BZ_1424))), ((V)(BR_1425)), ((V)("#f4f1ea")), NewObj(3).Put("mat", ((V)("gloss"))).Put("noCap", ((V)(1D))).Put("olw", ((V)(0.4))).V)), Call(cyl3_50, V.Undef, C_1445, Arr(((V)(0D)), ((V)(12.4)), ((V)(BZ_1424))), Arr(((V)(0D)), ((V)(15.2)), ((V)(BZ_1424))), ((V)((BR_1425 + 0.15))), ((V)("#cf2f2a")), NewObj(2).Put("mat", ((V)("gloss"))).Put("olw", ((V)(0.4))).V)));
InvokeC(Arr(((V)((-0.95))), ((V)((-0.7))), ((V)((-0.45))), ((V)(0.45)), ((V)(0.7)), ((V)(0.95))), "forEach", ref _ic[202], Fn((V _arrowThis1469, int _argc1462, V dt_1468, V _a1465, V _a1466, V _a1467, V[] _rest1463) => {
return (s_1448 = ((V)(JsStrBuf.Begin().V(s_1448).S(string.Concat("<g transform=\"", ToStr(Call(tanF_43, V.Undef, C_1445, ((V)(0D)), ((V)(BZ_1424)), ((V)((BR_1425 + 0.05))), Add(th_1446, dt_1468), ((V)(11.4)))), "\"><rect x=\"-0.45\" width=\"0.9\" height=\"6.4\" rx=\"0.45\" fill=\"#000000\" opacity=\"0.4\"/><path d=\"M0.35 0.4V6\" stroke=\"#ffffff\" stroke-opacity=\"0.5\" stroke-width=\"0.2\"/></g>")).End())));
}, 1, "", true));
s_1448 = ((V)(JsStrBuf.Begin().V(s_1448).S(string.Concat("<g transform=\"", ToStr(Call(tanF_43, V.Undef, C_1445, ((V)(0D)), ((V)(BZ_1424)), ((V)((BR_1425 + 0.05))), th_1446, ((V)(8.6)))), "\"><rect x=\"-3\" y=\"0\" width=\"6\" height=\"4.2\" rx=\"1\" fill=\"#2a2b2e\"/><rect x=\"-2.4\" y=\"0.5\" width=\"4.8\" height=\"3.2\" rx=\"0.8\" fill=\"#d8322f\"/><rect x=\"-2.4\" y=\"0.5\" width=\"4.8\" height=\"1.4\" rx=\"0.6\" fill=\"#ffffff\" opacity=\"0.3\"/><text y=\"6.2\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"1.3\" fill=\"#8a857c\">ON \u00b7 OFF</text></g>")).S(string.Concat("<g transform=\"", ToStr(Call(tanF_43, V.Undef, C_1445, ((V)(0D)), ((V)(BZ_1424)), ((V)((BR_1425 + 0.05))), ((V)((ToNum(th_1446) - 0.12))), ((V)(3.6)))), "\"><text text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"1.8\" fill=\"#cf2f2a\" letter-spacing=\"0.6\">POP\u00b7AIR</text></g>")).End()));
s_1448 = Add(s_1448, Call(cyl3_50, V.Undef, C_1445, Arr(((V)(0D)), ((V)(15.2)), ((V)(BZ_1424))), Arr(((V)(0D)), ((V)(26D)), ((V)(BZ_1424))), ((V)(HR_1426)), ((V)("#f2c142")), NewObj(7).Put("r2", ((V)(9.3))).Put("mat", ((V)("gloss"))).Put("op", ((V)(0.34))).Put("noCap", ((V)(1D))).Put("olc", ((V)("#a8781c"))).Put("olw", ((V)(0.4))).Put("olo", ((V)(0.6))).V));
kc_1449 = InvokeC(C_1445, "p", ref _ic[203], ((V)(0D)), ((V)(18.5)), ((V)(BZ_1424)));
rx_1450 = ((HR_1426 * ToNum(GetC(C_1445, "k", ref _ic[204]))) * 0.8);
ry_1451 = ((HR_1426 * ToNum(GetC(C_1445, "k", ref _ic[205]))) * 0.3);
ring_1452 = ((V)(string.Concat("M", NumStr(H204((ToNum(GetIdx(kc_1449, 0D)) - rx_1450))), " ", NumStr(H204(ToNum(GetIdx(kc_1449, 1D)))), "a", NumStr(H204(rx_1450)), " ", NumStr(H204(ry_1451)), " 0 1 0 ", NumStr(H204((2D * rx_1450))), " 0a", NumStr(H204(rx_1450)), " ", NumStr(H204(ry_1451)), " 0 1 0 ", NumStr(H204(((-2D) * rx_1450))), " 0")));
s_1448 = Add(s_1448, InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis1477, int _argc1470, V i_1476, V _a1473, V _a1474, V _a1475, V[] _rest1471) => {
return ((V)(string.Concat("<ellipse rx=\"", NumStr(H204((0.9 * ToNum(GetC(C_1445, "k", ref _ic[206]))))), "\" ry=\"", NumStr(H204((0.65 * ToNum(GetC(C_1445, "k", ref _ic[207]))))), "\" fill=\"", (NumTruthy((ToNum(i_1476) % 3D)) ? "#e8a73a" : "#fff4d6"), "\" stroke=\"#9a6a1c\" stroke-width=\"0.2\"><animateMotion dur=\"", NumStr(H615((0.5 + ((ToNum(i_1476) % 4D) * 0.08)))), "s\" begin=\"", NumStr(H615(((-ToNum(i_1476)) * 0.13))), "s\" repeatCount=\"indefinite\" path=\"", ToStr(ring_1452), "\"/>", ToStr(Call(an_33, V.Undef, ((V)("cy")), ((V)(string.Concat("0;", NumStr(H204(((-3D) - ((ToNum(i_1476) % 3D) * 2D)))), ";0"))), ((V)((0.31 + ((ToNum(i_1476) % 3D) * 0.07)))), ((V)(((-ToNum(i_1476)) * 0.05))))), "</ellipse>")));
}, 1, "", true)), "join", ref _ic[208], ((V)(""))));
tl_1453 = 0.42;
ey_1454 = Arr(((V)(0D)), ((V)(FdLibm.Cos(tl_1453))), ((V)(FdLibm.Sin(tl_1453))));
ez_1455 = Arr(((V)(0D)), ((V)((-FdLibm.Sin(tl_1453)))), ((V)(FdLibm.Cos(tl_1453))));
s_1448 = Add(s_1448, Call(box3_48, V.Undef, C_1445, NewObj(13).Put("c", Arr(((V)(0D)), ((V)(18.4)), ((V)((BZ_1424 + 9.4))))).Put("ax", Arr(Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ey_1454, ez_1455)).Put("w", ((V)(12D))).Put("h", ((V)(5.6))).Put("d", ((V)(11D))).Put("r", ((V)(2D))).Put("col", ((V)("#f2c142"))).Put("op", ((V)(0.38))).Put("gl", ((V)(0.9))).Put("olc", ((V)("#a8781c"))).Put("olw", ((V)(0.4))).Put("olo", ((V)(0.6))).Put("edge", ((V)(0.6))).V));
H_1456 = InvokeC(C_1445, "p", ref _ic[209], ((V)(0D)), ((V)(26D)), ((V)(BZ_1424)));
hx_1457 = (9.3 * ToNum(GetC(C_1445, "k", ref _ic[210])));
s_1448 = ((V)(JsStrBuf.Begin().V(s_1448).S(string.Concat("<path d=\"M", NumStr(H204(((ToNum(GetIdx(H_1456, 0D)) - hx_1457) + 1.2))), " ", NumStr(H204(ToNum(Add(GetIdx(H_1456, 1D), ((V)(1D)))))), "Q", NumStr(H204(((ToNum(GetIdx(H_1456, 0D)) - hx_1457) - 0.6))), " ", NumStr(H204(ToNum(Add(GetIdx(H_1456, 1D), ((V)(14D)))))), " ", NumStr(H204(((ToNum(GetIdx(H_1456, 0D)) - hx_1457) + 1.6))), " ", NumStr(H204(ToNum(Add(GetIdx(H_1456, 1D), ((V)(22D)))))), "\" stroke=\"#ffffff\" stroke-opacity=\"0.6\" stroke-width=\"1.1\" fill=\"none\" stroke-linecap=\"round\"/>")).End()));
s_1448 = Add(s_1448, Call(cyl3_50, V.Undef, C_1445, Arr(((V)(0D)), ((V)(26D)), ((V)(BZ_1424))), Arr(((V)(0D)), ((V)(30.2)), ((V)(BZ_1424))), ((V)(7.3)), ((V)("#f2c230")), NewObj(4).Put("r2", ((V)(8.2))).Put("mat", ((V)("gloss"))).Put("olw", ((V)(0.4))).Put("cap", Fn((V _arrowThis1485, int _argc1478, V cr_1484, V _a1481, V _a1482, V _a1483, V[] _rest1479) => {
return ((V)(string.Concat("<circle r=\"", NumStr(H204((ToNum(cr_1484) * 0.86))), "\" fill=\"#c98f12\"/><circle r=\"", NumStr(H204((ToNum(cr_1484) * 0.86))), "\" fill=\"url(#m10in)\"/><rect x=\"-2.2\" y=\"-1.4\" width=\"4.4\" height=\"3\" rx=\"0.6\" fill=\"#fff1a8\" transform=\"rotate(-12)\"/><path d=\"M", NumStr(H204(((-ToNum(cr_1484)) * 0.6))), " ", NumStr(H204((ToNum(cr_1484) * 0.6))), "h3\" stroke=\"#a8761a\" stroke-width=\"0.35\"/>")));
}, 1, "cap", true)).V));
s_1448 = Add(s_1448, Call(cyl3_50, V.Undef, C_1445, Arr(((V)(BX_1427)), ((V)(0D)), ((V)(BWZ_1428))), Arr(((V)(BX_1427)), ((V)(9.5)), ((V)(BWZ_1428))), ((V)(7.5)), ((V)("#c8392f")), NewObj(4).Put("r2", ((V)(13.5))).Put("mat", ((V)("gloss"))).Put("noCap", ((V)(1D))).Put("olw", ((V)(0.45))).V));
rimP_1458 = Call(rep_18, V.Undef, ((V)(40D)), Fn((V _arrowThis1493, int _argc1486, V i_1492, V _a1489, V _a1490, V _a1491, V[] _rest1487) => {
double t_1494 = 0;
t_1494 = (((ToNum(i_1492) / 40D) * 2D) * PI_15);
return InvokeC(C_1445, "p", ref _ic[211], ((V)((BX_1427 + (13.5 * FdLibm.Cos(t_1494))))), ((V)(9.5)), ((V)((BWZ_1428 + (13.5 * FdLibm.Sin(t_1494))))));
return default;
}, 1, "", true));
s_1448 = ((V)(JsStrBuf.Begin().V(s_1448).S(string.Concat("<path d=\"", ToStr(Call(pth_28, V.Undef, rimP_1458)), "\" fill=\"#6e1a14\"/><path d=\"", ToStr(Call(pth_28, V.Undef, rimP_1458)), "\" fill=\"url(#m10in)\"/>")).End()));
heap_1459 = InvokeC(Call(rep_18, V.Undef, ((V)(46D)), Fn((V _arrowThis1510, int _argc1504, V _a1506, V _a1507, V _a1508, V _a1509, V[] _rest1505) => {
double a_1511 = 0;
double d_1512 = 0;
double x_1513 = 0;
double z_1514 = 0;
a_1511 = ((ToNum(Call(R_1447, V.Undef)) * 2D) * PI_15);
d_1512 = (System.Math.Sqrt(ToNum(Call(R_1447, V.Undef))) * 11.6);
x_1513 = (BX_1427 + (d_1512 * FdLibm.Cos(a_1511)));
z_1514 = (BWZ_1428 + (d_1512 * FdLibm.Sin(a_1511)));
return NewObj(4).Put("x", ((V)(x_1513))).Put("z", ((V)(z_1514))).Put("y", ((V)(((9.4 + (4.6 * (1D - Pow((d_1512 / 12.5), 2D)))) + (ToNum(Call(R_1447, V.Undef)) * 1.2))))).Put("r", ((V)((ToNum(Call(R_1447, V.Undef)) * 360D)))).V;
return default;
}, 0, "", true)), "sort", ref _ic[216], Fn((V _arrowThis1503, int _argc1495, V a_1501, V b_1502, V _a1499, V _a1500, V[] _rest1496) => {
return ((V)((ToNum(Add(GetC(a_1501, "z", ref _ic[212]), ((V)((ToNum(GetC(a_1501, "y", ref _ic[213])) * 0.3))))) - ToNum(Add(GetC(b_1502, "z", ref _ic[214]), ((V)((ToNum(GetC(b_1502, "y", ref _ic[215])) * 0.3))))))));
}, 2, "", true));
InvokeC(heap_1459, "forEach", ref _ic[221], Fn((V _arrowThis1522, int _argc1515, V q_1521, V _a1518, V _a1519, V _a1520, V[] _rest1516) => {
return (s_1448 = Add(s_1448, Call(puffAt_60, V.Undef, C_1445, Arr(GetC(q_1521, "x", ref _ic[217]), GetC(q_1521, "y", ref _ic[218]), GetC(q_1521, "z", ref _ic[219])), ((V)((0.95 + (ToNum(Call(R_1447, V.Undef)) * 0.25)))), GetC(q_1521, "r", ref _ic[220]))));
}, 1, "", true));
rimF_1460 = Call(rep_18, V.Undef, ((V)(21D)), Fn((V _arrowThis1530, int _argc1523, V i_1529, V _a1526, V _a1527, V _a1528, V[] _rest1524) => {
double t_1531 = 0;
t_1531 = ((ToNum(i_1529) / 20D) * PI_15);
return InvokeC(C_1445, "p", ref _ic[222], ((V)((BX_1427 + (13.5 * FdLibm.Cos(t_1531))))), ((V)(9.5)), ((V)((BWZ_1428 + (13.5 * FdLibm.Sin(t_1531))))));
return default;
}, 1, "", true));
s_1448 = ((V)(JsStrBuf.Begin().V(s_1448).S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(rimF_1460, "map", ref _ic[223], P2_19), "join", ref _ic[224], ((V)("L")))), "\" stroke=\"#e45a4e\" stroke-width=\"1.1\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M", ToStr(InvokeC(InvokeC(rimF_1460, "map", ref _ic[225], P2_19), "join", ref _ic[226], ((V)("L")))), "\" stroke=\"#ffffff\" stroke-opacity=\"0.35\" stroke-width=\"0.4\" fill=\"none\" transform=\"translate(0 -0.4)\"/>")).End()));
m0_1461 = InvokeC(C_1445, "p", ref _ic[227], ((V)(0D)), ((V)(17.8)), ((V)((BZ_1424 + 14.4))));
s_1448 = Add(s_1448, InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis1539, int _argc1532, V i_1538, V _a1535, V _a1536, V _a1537, V[] _rest1533) => {
V e_1540 = default;
V c_1541 = default;
double d_1542 = 0;
double b_1543 = 0;
e_1540 = InvokeC(C_1445, "p", ref _ic[228], ((V)((BX_1427 + ((ToNum(Call(R_1447, V.Undef)) - 0.5) * 14D)))), ((V)((13.5 + (ToNum(Call(R_1447, V.Undef)) * 2D)))), ((V)((BWZ_1428 + ((ToNum(Call(R_1447, V.Undef)) - 0.5) * 12D)))));
c_1541 = Arr(((V)(((ToNum(Add(GetIdx(m0_1461, 0D), GetIdx(e_1540, 0D))) / 2D) + ((ToNum(Call(R_1447, V.Undef)) - 0.5) * 6D)))), ((V)(((Min(ToNum(GetIdx(m0_1461, 1D)), ToNum(GetIdx(e_1540, 1D))) - 6D) - (ToNum(Call(R_1447, V.Undef)) * 5D)))));
d_1542 = (0.9 + (ToNum(Call(R_1447, V.Undef)) * 0.5));
b_1543 = ((-ToNum(i_1538)) * 0.27);
return ((V)(string.Concat("<g opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;1;1;0\" keyTimes=\"0;0.08;0.85;1\" dur=\"", NumStr(H615(d_1542)), "s\" begin=\"", NumStr(H615(b_1543)), "s\" repeatCount=\"indefinite\"/><animateMotion dur=\"", NumStr(H615(d_1542)), "s\" begin=\"", NumStr(H615(b_1543)), "s\" repeatCount=\"indefinite\" path=\"M", ToStr(Call(P2_19, V.Undef, m0_1461)), "Q", ToStr(Call(P2_19, V.Undef, c_1541)), " ", ToStr(Call(P2_19, V.Undef, e_1540)), "\"/><g transform=\"scale(", NumStr(H615(ToNum(GetC(C_1445, "k", ref _ic[229])))), ")\"><g>", ToStr(Call(at_34, V.Undef, ((V)("rotate")), ((V)(string.Concat("0;", NumStr((GtN(Call(R_1447, V.Undef), 0.5) ? 360D : (-360D)))))), ((V)((d_1542 * 0.9))))), ToStr(PUFF_59), "</g></g></g>")));
return default;
}, 1, "", true)), "join", ref _ic[230], ((V)(""))));
return NewObj(3).Put("defs", DEF10_37).Put("front", s_1448).Put("bb", InvokeC(C_1445, "bb", ref _ic[231], ((V)(8D)))).V;
return default;
}, 1, "", true));
return D_1429;
return default;
}, 1, "", true));
OPEN_61 = Fn((V _arrowThis1554, int _argc1544, V l_1550, V s_1551, V note_1552, V ex_1553, V[] _rest1545) => {
return Object_assign(NewObj(7).Put("play", ((V)("open"))).Put("playL", ((V)(JsStrBuf.Begin().S("Open the ").V(l_1550).End()))).Put("stopL", ((V)(JsStrBuf.Begin().S("Close the ").V(l_1550).End()))).Put("playS", s_1551).Put("idleS", ((V)(JsStrBuf.Begin().S("Tap to open the ").V(l_1550).End()))).Put("live", ((V)("Opens"))).Put("note", note_1552).V, (ex_1553 is var _t1555 && Truthy(_t1555) ? _t1555 : NewObj(0).V));
}, 4, "", true);
Set(RD_8, "SET10", NewObj(7).Put("MOV-002", NewObj(1).Put("name", ((V)("Wrinkled Bedsheet Projector Screen Tacked to Wall"))).V).Put("MOV-014", Object_assign(NewObj(1).Put("spec", ((V)("cool10"))).V, Call(OPEN_61, V.Undef, ((V)("lid")), ((V)("Lid open \u00b7 ice cold \u00b7 tap to close")), ((V)("A beaded white styrofoam cooler with molded bands, hand grips and a fitted lid. Tap it: the lid swings back onto its hinge edge, showing cans of soda buried in ice with two blue gel ice packs, and cold mist rolls out. Tap again to close it."))))).Put("MOV-022", NewObj(2).Put("spec", ((V)("plas10"))).Put("note", ((V)("A thick 42-inch piano-black plasma with a silver speaker strip, perforated grilles, a red standby light and a glossy glass screen. It hangs on a steel tilt bracket (rails and safety knobs peek out underneath) with its power cable dangling down the wall."))).V).Put("MOV-026", NewObj(2).Put("spec", ((V)("cproj10"))).Put("note", ((V)("A satin-white 1080p home projector hanging from a telescoping chrome ceiling pole on a spider cradle. Coated glass lens with focus ring, exhaust louvres, a control pad on top and a blinking status light."))).V).Put("MOV-030", NewObj(2).Put("spec", ((V)("sbar10"))).Put("note", ((V)("A fabric-wrapped 2.1 soundbar with top touch buttons and a row of status lights, plus a compact black subwoofer with an exposed driver and bass port. Tap it to play music: the woofer cone pumps and the lights dance."))).V).Put("MOV-031", NewObj(3).Put("spec", ((V)("popr10"))).Put("live", ((V)("Pops live"))).Put("note", ((V)("A red-and-white hot-air popper with a clear amber chute, a yellow butter cup on top and an ON/OFF rocker. Kernels whirl inside the chute and fluffy popcorn shoots out into a red bowl heaped with popcorn."))).V).Put("MOV-034", Object_assign(NewObj(1).Put("spec", ((V)("mfr10"))).V, Call(OPEN_61, V.Undef, ((V)("door")), ((V)("Door open \u00b7 cold light on \u00b7 tap to close")), ((V)("A glossy mint 6-can thermoelectric mini fridge with a recessed handle and a blue 4\u00b0C display. Tap it: the door swings open on its hinge to show two rows of three cans on a wire shelf, a spinning cooling fan and a cool blue glow. Tap again to close it."))))).V);
edit9_62 = GetC(RD_8, "edit", ref _ic[232]);
Set(RD_8, "edit", Fn((V _arrowThis1563, int _argc1556, V rows_1562, V _a1559, V _a1560, V _a1561, V[] _rest1557) => {
return InvokeC(Call(edit9_62, V.Undef, rows_1562), "map", ref _ic[237], Fn((V _arrowThis1571, int _argc1564, V r_1570, V _a1567, V _a1568, V _a1569, V[] _rest1565) => {
return (Truthy(GetK(GetC(RD_8, "SET10", ref _ic[235]), GetC(r_1570, "id", ref _ic[236]))) ? Object_assign(NewObj(0).V, r_1570, GetK(GetC(RD_8, "SET10", ref _ic[233]), GetC(r_1570, "id", ref _ic[234]))) : r_1570);
}, 1, "", true));
}, 1, "", true));
Set(RD_8, "H10", NewObj(37).Put("PAT", PAT_46).Put("cam", cam_39).Put("box3", box3_48).Put("cyl3", cyl3_50).Put("sph", sph_51).Put("shadow", shadow_44).Put("tanF", tanF_43).Put("FR", FR_42).Put("flip", flip_53).Put("KV", KV_52).Put("easeA", easeA_54).Put("mist", mist_55).Put("lit", lit_40).Put("vis", vis_41).Put("yawA", yawA_45).Put("DEF10", DEF10_37).Put("can3", can3_58).Put("puffAt", puffAt_60).Put("PUFF", PUFF_59).Put("hull", hull_27).Put("pth", pth_28).Put("add", add_20).Put("sub", sub_21).Put("mul", mul_22).Put("dot", dot_23).Put("cross", cross_24).Put("nrm", nrm_25).Put("rng", rng_30).Put("isPlay", isPlay_31).Put("an", an_33).Put("at", at_34).Put("SPL", SPL_35).Put("f1", f1_16).Put("n4", n4_17).Put("rep", rep_18).Put("P2", P2_19).Put("FONT", FONT_36).V);
Set(RD_8, "PLUS10", ((V)(1D)));
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
