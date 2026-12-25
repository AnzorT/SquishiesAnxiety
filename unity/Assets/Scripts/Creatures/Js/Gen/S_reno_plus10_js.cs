// reno-plus10.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_reno_plus10_js
    {
        static System.Text.RegularExpressions.Regex RX0;
        // f1 (reno-plus10.js:11), called directly
        static double H214(double v_215) { return (Round((v_215 * 100D)) / 100D); }
        // n4 (reno-plus10.js:11), called directly
        static double H640(double v_451) { return (Round((v_451 * 10000D)) / 10000D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
RX0 = JsRegExp.Compile("play", "");
_ic = NewIC(140);
_mc = NewMC(111);
_sh = new Shape[88];
_ln = new string[][] {
new string[] { "v", "rt", "L", "k", "id", "n", "b", "S" },
new string[] { "k", "n", "O", "U", "W" },
new string[] { "k", "n", "O", "U", "W" },
new string[] { "k", "n", "O", "U", "W" },
new string[] { "k", "n", "O", "U", "W" },
new string[] { "mat", "cap", "olw" },
new string[] { "mat", "noCap", "olw" },
new string[] { "length" },
new string[] { "foam", "mesh", "brush", "noise" },
new string[] { "plastic", "gloss", "metal", "chrome", "matte" },
new string[] { "w", "d", "build" },
new string[] { "t", "u", "f", "r" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "mat", "dec", "olw", "olo" },
new string[] { "f", "r" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "dec", "olw", "olo" },
new string[] { "defs", "front", "bb" },
new string[] { "i", "s" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "gl", "op", "olc", "olw", "olo", "edge" },
new string[] { "z", "s" },
new string[] { "z", "s" },
new string[] { "t" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "gl", "dec", "olw" },
new string[] { "z", "s" },
new string[] { "z", "s" },
new string[] { "t" },
new string[] { "hole" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "f", "b" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "gl", "dec", "olw" },
new string[] { "mat", "olw" },
new string[] { "r" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "dec", "olw" },
new string[] { "defs", "front", "bb" },
new string[] { "f" },
new string[] { "r", "f" },
new string[] { "hole", "dec" },
new string[] { "i", "s" },
new string[] { "defs", "front", "bb" },
new string[] { "x", "z" },
new string[] { "w", "d", "mount", "elev", "act", "use" },
new string[] { "scr", "r", "emit", "noOut", "op" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "olw" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "f", "t", "r" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "dec", "olc", "olw", "edge" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "mount", "build" },
new string[] { "f", "t", "r" },
new string[] { "c", "w", "h", "d", "r", "col", "gl", "mat", "dec", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "cap", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "mat", "olw" },
new string[] { "cap", "olw" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "mat", "ol" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "gl", "dec", "olc", "olw", "edge" },
new string[] { "f", "t" },
new string[] { "c", "w", "h", "d", "r", "col", "mat", "tpat", "gl", "dec", "olc", "olw", "edge" },
new string[] { "defs", "front", "bb" },
new string[] { "w", "d", "build" },
new string[] { "mat", "olw" },
new string[] { "mat", "noCap", "olw" },
new string[] { "mat", "olw" },
new string[] { "r2", "mat", "op", "noCap", "olc", "olw", "olo" },
new string[] { "c", "ax", "w", "h", "d", "r", "col", "op", "gl", "olc", "olw", "olo", "edge" },
new string[] { "r2", "mat", "olw", "cap" },
new string[] { "r2", "mat", "noCap", "olw" },
new string[] { "x", "z", "y", "r" },
new string[] { "defs", "front", "bb" },
new string[] { "play", "playL", "stopL", "playS", "idleS", "live", "note" },
new string[] { "name" },
new string[] { "spec" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "note" },
new string[] { "spec", "live", "note" },
new string[] { "spec" },
new string[] { "MOV-002", "MOV-014", "MOV-022", "MOV-026", "MOV-030", "MOV-031", "MOV-034" }
};
Call(Named(boot_433 => Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic429 = _ic;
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
IC[] _ic82 = _ic;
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
p0_71 = GetC(ctx_70, "p", ref _ic82[0]);
o_72 = CallT(p0_71, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(0D)));
e1_73 = CallT(p0_71, V.Undef, ((V)(1D)), ((V)(0D)), ((V)(0D)));
e2_74 = CallT(p0_71, V.Undef, ((V)(0D)), ((V)(1D)), ((V)(0D)));
e3_75 = CallT(p0_71, V.Undef, ((V)(0D)), ((V)(0D)), ((V)(1D)));
Xr_76 = Arr(((V)((ToNum(e1_73.Get(0)) - ToNum(o_72.Get(0))))), ((V)((ToNum(e2_74.Get(0)) - ToNum(o_72.Get(0))))), ((V)((ToNum(e3_75.Get(0)) - ToNum(o_72.Get(0))))));
Yr_77 = Arr(((V)((ToNum(e1_73.Get(1)) - ToNum(o_72.Get(1))))), ((V)((ToNum(e2_74.Get(1)) - ToNum(o_72.Get(1))))), ((V)((ToNum(e3_75.Get(1)) - ToNum(o_72.Get(1))))));
v_78 = Call(nrm_25, V.Undef, Call(cross_24, V.Undef, Xr_76, Yr_77));
if (LtN(GetI(v_78, 1), 0D)) {
v_78 = Call(mul_22, V.Undef, v_78, ((V)((-1D))));
}
rt_79 = Call(nrm_25, V.Undef, Arr(GetI(Xr_76, 0), ((V)(0D)), GetI(Xr_76, 2)));
L_80 = Call(nrm_25, V.Undef, Call(add_20, V.Undef, Call(add_20, V.Undef, Call(mul_22, V.Undef, rt_79, ((V)((-0.7)))), Arr(((V)(0D)), ((V)(1.2)), ((V)(0D)))), Call(mul_22, V.Undef, v_78, ((V)(0.55)))));
C_81 = Lit(ref _sh[0], _ln[0], v_78, rt_79, L_80, ((V)(Hypot(ToNum(GetI(Xr_76, 0)), ToNum(GetI(Xr_76, 2))))), ((V)(JsStrBuf.Begin().S("q").N(++UID_38).S("_").End())), ((V)(0D)), Arr(((V)(1000000000D)), ((V)(1000000000D)), ((V)((-1000000000D))), ((V)((-1000000000D)))), GetC(ctx_70, "S", ref _ic82[1]));
SetC(C_81, "p", Fn((V _arrowThis92, int _argc83, V x_89, V y_90, V z_91, V _a88, V[] _rest84) => {
IC[] _ic94 = _ic;
V q_93 = default;
q_93 = Call(p0_71, V.Undef, x_89, y_90, z_91);
if (Lt(GetI(q_93, 0), GetI(GetC(C_81, "b", ref _ic94[2]), 0))) {
SetIdx(GetC(C_81, "b", ref _ic94[3]), 0D, GetI(q_93, 0));
}
if (Lt(GetI(q_93, 1), GetI(GetC(C_81, "b", ref _ic94[4]), 1))) {
SetIdx(GetC(C_81, "b", ref _ic94[5]), 1D, GetI(q_93, 1));
}
if (Gt(GetI(q_93, 0), GetI(GetC(C_81, "b", ref _ic94[6]), 2))) {
SetIdx(GetC(C_81, "b", ref _ic94[7]), 2D, GetI(q_93, 0));
}
if (Gt(GetI(q_93, 1), GetI(GetC(C_81, "b", ref _ic94[8]), 3))) {
SetIdx(GetC(C_81, "b", ref _ic94[9]), 3D, GetI(q_93, 1));
}
return q_93;
return default;
}, 3, "", true), ref _ic82[10]);
SetC(C_81, "P", Fn((V _arrowThis102, int _argc95, V q_101, V _a98, V _a99, V _a100, V[] _rest96) => {
MC[] _mc103 = _mc;
return InvokeC(C_81, "p", ref _mc103[0], GetI(q_101, 0), GetI(q_101, 1), GetI(q_101, 2));
}, 1, "", true), ref _ic82[11]);
SetC(C_81, "bb", Fn((V _arrowThis111, int _argc104, V m_110, V _a107, V _a108, V _a109, V[] _rest105) => {
IC[] _ic112 = _ic;
return Arr(((V)((ToNum(GetI(GetC(C_81, "b", ref _ic112[12]), 0)) - ToNum(m_110)))), ((V)((ToNum(GetI(GetC(C_81, "b", ref _ic112[13]), 1)) - ToNum(m_110)))), Add(GetI(GetC(C_81, "b", ref _ic112[14]), 2), m_110), Add(GetI(GetC(C_81, "b", ref _ic112[15]), 3), m_110));
}, 1, "", true), ref _ic82[16]);
SetC(C_81, "u", Fn((V _arrowThis120, int _argc113, V s_119, V _a116, V _a117, V _a118, V[] _rest114) => {
IC[] _ic121 = _ic;
return Add(Add(GetC(C_81, "id", ref _ic121[17]), s_119), ((V)(IncM(C_81, "n", 1D, true))));
}, 1, "", true), ref _ic82[18]);
SetC(C_81, "thV", ((V)(FdLibm.Atan2(ToNum(GetI(v_78, 0)), ToNum(GetI(v_78, 2))))), ref _ic82[19]);
return C_81;
return default;
}, 1, "cam", false);
box3_48 = Fn((V _self122, int _argc123, V C_129, V o_130, V _a127, V _a128, V[] _rest124) => {
MC[] _mc196 = _mc;
IC[] _ic152 = _ic;
V A_131 = default;
V c_132 = default;
V w_133 = default;
V h_134 = default;
V d_135 = default;
double hw_136 = 0;
double hd_137 = 0;
double r_138 = 0;
V col_139 = default;
V dec_140 = default;
V skip_141 = default;
V F0_142 = default;
V P_143 = default;
V Vd_144 = default;
V pat_145 = default;
V tp_146 = default;
V op_147 = default;
V gl_148 = default;
JsStrBuf s_149 = null;
V rrp_150 = default;
V cap_151 = default;
if (_self122.IsNullish) _self122 = GlobalV;
A_131 = (GetC(o_130, "ax", ref _ic152[20]) is var _t153 && Truthy(_t153) ? _t153 : I3_47);
c_132 = GetC(o_130, "c", ref _ic152[21]);
w_133 = GetC(o_130, "w", ref _ic152[22]);
h_134 = GetC(o_130, "h", ref _ic152[23]);
d_135 = GetC(o_130, "d", ref _ic152[24]);
hw_136 = (ToNum(w_133) / 2D);
hd_137 = (ToNum(d_135) / 2D);
r_138 = Max(0D, Min(ToNum((GetC(o_130, "r", ref _ic152[25]) is var _t154 && Truthy(_t154) ? _t154 : ((V)(0D)))), (hw_136 - 0.05), (hd_137 - 0.05)));
col_139 = GetC(o_130, "col", ref _ic152[26]);
dec_140 = (GetC(o_130, "dec", ref _ic152[27]) is var _t155 && Truthy(_t155) ? _t155 : NewObj(0).V);
skip_141 = (GetC(o_130, "skip", ref _ic152[28]) is var _t156 && Truthy(_t156) ? _t156 : NewObj(0).V);
F0_142 = (GetC(o_130, "f", ref _ic152[29]) is var _t157 && Truthy(_t157) ? _t157 : ((V)(1D)));
P_143 = FnTup((V _arrowThis167, int _argc158, V u_164, V v_165, V s_166, V _a163, V[] _rest159) => {
return CallT(add_20, V.Undef, c_132, Call(add_20, V.Undef, Call(add_20, V.Undef, Call(mul_22, V.Undef, GetI(A_131, 0), u_164), Call(mul_22, V.Undef, GetI(A_131, 1), v_165)), Call(mul_22, V.Undef, GetI(A_131, 2), s_166)));
}, 3, "", true);
Vd_144 = Call(mul_22, V.Undef, GetI(A_131, 1), ((V)((-1D))));
pat_145 = GetK(PAT_46, GetC(o_130, "mat", ref _ic152[30]));
tp_146 = (SEq(GetC(o_130, "tpat", ref _ic152[32]), V.Undef) ? pat_145 : GetK(PAT_46, GetC(o_130, "tpat", ref _ic152[31])));
op_147 = ((V)((GetC(o_130, "op", ref _ic152[34]).IsNullish ? "" : string.Concat(" opacity=\"", ToStr(GetC(o_130, "op", ref _ic152[33])), "\""))));
gl_148 = (GetC(o_130, "gl", ref _ic152[35]) is var _t168 && Truthy(_t168) ? _t168 : ((V)(0D)));
s_149 = new JsStrBuf("");
if ((r_138 > 0.05)) {
InvokeC(Arr(Arr(((V)(1D)), ((V)(1D)), ((V)(0D))), Arr(((V)(1D)), ((V)((-1D))), ((V)(1D))), Arr(((V)((-1D))), ((V)((-1D))), ((V)(2D))), Arr(((V)((-1D))), ((V)(1D)), ((V)(3D)))), "forEach", ref _mc196[2], Fn((V _arrowThis182, int _argc169, V _a171, V _a172, V _a173, V _a174, V[] _rest170) => {
MC[] _mc195 = _mc;
IC[] _ic194 = _ic;
double cu_183 = 0;
double cs_184 = 0;
V su_177 = default;
V ss_179 = default;
V qd_181 = default;
{ V _t175 = ListOf(_a171);
{ V _t176 = GetIdx(_t175, 0D);
su_177 = _t176; }
{ V _t178 = GetIdx(_t175, 1D);
ss_179 = _t178; }
{ V _t180 = GetIdx(_t175, 2D);
qd_181 = _t180; }
}
cu_183 = (ToNum(su_177) * (hw_136 - r_138));
cs_184 = (ToNum(ss_179) * (hd_137 - r_138));
{
double i_185 = 0;
i_185 = 0D;
while (true) {
if (!((i_185 < 4D))) break;
double a0_187 = 0;
double a1_188 = 0;
double am_189 = 0;
V n_190 = default;
Tup q0_191 = default;
Tup q1_192 = default;
V fc_193 = default;
a0_187 = ((ToNum(Add(qd_181, ((V)((i_185 / 4D))))) * PI_15) / 2D);
a1_188 = ((ToNum(Add(qd_181, ((V)(((i_185 + 1D) / 4D))))) * PI_15) / 2D);
am_189 = ((a0_187 + a1_188) / 2D);
n_190 = Call(nrm_25, V.Undef, Call(add_20, V.Undef, Call(mul_22, V.Undef, GetI(A_131, 0), ((V)(FdLibm.Sin(am_189)))), Call(mul_22, V.Undef, GetI(A_131, 2), ((V)(FdLibm.Cos(am_189))))));
if (!(Truthy(Call(vis_41, V.Undef, C_129, n_190)))) {
goto _cont186;
}
q0_191 = new Tup(((V)((cu_183 + (r_138 * FdLibm.Sin(a0_187))))), ((V)((cs_184 + (r_138 * FdLibm.Cos(a0_187))))));
q1_192 = new Tup(((V)((cu_183 + (r_138 * FdLibm.Sin(a1_188))))), ((V)((cs_184 + (r_138 * FdLibm.Cos(a1_188))))));
fc_193 = Call(shade_12, V.Undef, col_139, ((V)((ToNum(Call(lit_40, V.Undef, C_129, n_190)) * ToNum(F0_142)))));
s_149.S(string.Concat("<path d=\"", ToStr(Call(pth_28, V.Undef, InvokeC(Arr(Call(P_143, V.Undef, q0_191.Get(0), h_134, q0_191.Get(1)), Call(P_143, V.Undef, q1_192.Get(0), h_134, q1_192.Get(1)), Call(P_143, V.Undef, q1_192.Get(0), ((V)(0D)), q1_192.Get(1)), Call(P_143, V.Undef, q0_191.Get(0), ((V)(0D)), q0_191.Get(1))), "map", ref _mc195[1], GetC(C_129, "P", ref _ic194[36])))), "\" fill=\"", ToStr(fc_193), "\" stroke=\"", ToStr(fc_193), "\" stroke-width=\"0.3\"", ToStr(op_147), "/>"));
_cont186: ;
i_185++;
}
}
return default;
}, 1, "", true));
}
InvokeC(Arr(Lit(ref _sh[1], _ln[1], ((V)("f")), GetI(A_131, 2), Call(P_143, V.Undef, ((V)((-hw_136))), h_134, ((V)(hd_137))), GetI(A_131, 0), w_133), Lit(ref _sh[2], _ln[2], ((V)("r")), GetI(A_131, 0), Call(P_143, V.Undef, ((V)(hw_136)), h_134, ((V)(hd_137))), Call(mul_22, V.Undef, GetI(A_131, 2), ((V)((-1D)))), d_135), Lit(ref _sh[3], _ln[3], ((V)("b")), Call(mul_22, V.Undef, GetI(A_131, 2), ((V)((-1D)))), Call(P_143, V.Undef, ((V)(hw_136)), h_134, ((V)((-hd_137)))), Call(mul_22, V.Undef, GetI(A_131, 0), ((V)((-1D)))), w_133), Lit(ref _sh[4], _ln[4], ((V)("l")), Call(mul_22, V.Undef, GetI(A_131, 0), ((V)((-1D)))), Call(P_143, V.Undef, ((V)((-hw_136))), h_134, ((V)((-hd_137)))), GetI(A_131, 2), d_135)), "forEach", ref _mc196[3], Fn((V _arrowThis204, int _argc197, V F_203, V _a200, V _a201, V _a202, V[] _rest198) => {
IC[] _ic211 = _ic;
V fc_205 = default;
double x0_206 = 0;
double W_207 = 0;
V ho_208 = default;
V shp_209 = default;
V fl_210 = default;
if (Truthy((GetK(skip_141, GetC(F_203, "k", ref _ic211[37])) is var _t212 && Truthy(_t212) ? _t212 : (!(Truthy(Call(vis_41, V.Undef, C_129, GetC(F_203, "n", ref _ic211[38])))) ? V.True : V.False)))) {
return default;
}
fc_205 = Call(shade_12, V.Undef, col_139, ((V)((ToNum(Call(lit_40, V.Undef, C_129, GetC(F_203, "n", ref _ic211[39]))) * ToNum(F0_142)))));
x0_206 = r_138;
W_207 = (ToNum(GetC(F_203, "W", ref _ic211[40])) - (2D * r_138));
ho_208 = (GetC(o_130, "hole", ref _ic211[41]) is var _t213 && !Truthy(_t213) ? _t213 : GetK(GetC(o_130, "hole", ref _ic211[42]), GetC(F_203, "k", ref _ic211[43])));
shp_209 = ((V)(string.Concat(string.Concat("M", NumStr(H214(x0_206)), " 0H", NumStr(H214((x0_206 + W_207))), "V", NumStr(H214(ToNum(h_134))), "H", NumStr(H214(x0_206)), "Z"), (Truthy(ho_208) ? string.Concat("M", NumStr(H214(ToNum(GetI(ho_208, 0)))), " ", NumStr(H214(ToNum(GetI(ho_208, 1)))), "V", NumStr(H214((ToNum(h_134) - ToNum(GetI(ho_208, 3))))), "H", NumStr(H214((ToNum(GetC(F_203, "W", ref _ic211[44])) - ToNum(GetI(ho_208, 2))))), "V", NumStr(H214(ToNum(GetI(ho_208, 1)))), "Z") : ""))));
fl_210 = Fn((V _arrowThis223, int _argc216, V u_222, V _a219, V _a220, V _a221, V[] _rest217) => {
return ((V)(string.Concat("<path d=\"", ToStr(shp_209), "\" fill=\"", ToStr(u_222), "\" fill-rule=\"evenodd\"/>")));
}, 1, "", true);
s_149.S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_129, GetC(F_203, "O", ref _ic211[45]), GetC(F_203, "U", ref _ic211[46]), Vd_144)), "\"", ToStr(op_147), "><path d=\"", ToStr(shp_209), "\" fill=\"", ToStr(fc_205), "\" fill-rule=\"evenodd\"", (Truthy(ho_208) ? "" : string.Concat(" stroke=\"", ToStr(fc_205), "\" stroke-width=\"0.25\"")), "/>")).V(Call(fl_210, V.Undef, ((V)("url(#m10v)")))).V((Truthy(pat_145) ? Call(fl_210, V.Undef, ((V)(string.Concat("url(#", ToStr(pat_145), ")")))) : ((V)("")))).S((Truthy(gl_148) ? string.Concat("<g opacity=\"", ToStr(gl_148), "\">", ToStr(Call(fl_210, V.Undef, ((V)("url(#m10s)")))), "</g>") : "")).S((!SEqN(GetC(o_130, "edge", ref _ic211[48]), 0D) ? string.Concat("<path d=\"M", NumStr(H214(x0_206)), " 0.3H", NumStr(H214((x0_206 + W_207))), "\" stroke=\"#ffffff\" stroke-opacity=\"", ToStr((GetC(o_130, "edge", ref _ic211[47]) is var _t224 && Truthy(_t224) ? _t224 : ((V)(0.35)))), "\" stroke-width=\"0.45\"/>") : "")).V((GetK(dec_140, GetC(F_203, "k", ref _ic211[49])) is var _t225 && Truthy(_t225) ? _t225 : ((V)("")))).S("</g>");
return default;
}, 1, "", true));
rrp_150 = Fn((V _arrowThis235, int _argc226, V W_232, V Dd_233, V th_234, V _a231, V[] _rest227) => {
return ((V)(string.Concat(string.Concat("M", NumStr(H214(r_138)), " 0H", NumStr(H214((ToNum(W_232) - r_138))), "Q", NumStr(H214(ToNum(W_232))), " 0 ", NumStr(H214(ToNum(W_232))), " ", NumStr(H214(r_138)), "V", NumStr(H214((ToNum(Dd_233) - r_138))), "Q", NumStr(H214(ToNum(W_232))), " ", NumStr(H214(ToNum(Dd_233))), " ", NumStr(H214((ToNum(W_232) - r_138))), " ", NumStr(H214(ToNum(Dd_233))), "H", NumStr(H214(r_138)), "Q0 ", NumStr(H214(ToNum(Dd_233))), " 0 ", NumStr(H214((ToNum(Dd_233) - r_138))), "V", NumStr(H214(r_138)), "Q0 0 ", NumStr(H214(r_138)), " 0Z"), (Truthy(th_234) ? string.Concat("M", ToStr(th_234), " ", ToStr(th_234), "V", NumStr(H214((ToNum(Dd_233) - ToNum(th_234)))), "H", NumStr(H214((ToNum(W_232) - ToNum(th_234)))), "V", ToStr(th_234), "Z") : ""))));
}, 3, "", true);
cap_151 = Fn((V _arrowThis246, int _argc236, V n_242, V M_243, V k_244, V th_245, V[] _rest237) => {
V fc_247 = default;
V sh_248 = default;
V fl_249 = default;
fc_247 = Call(shade_12, V.Undef, col_139, ((V)((ToNum(Call(lit_40, V.Undef, C_129, n_242)) * ToNum(F0_142)))));
sh_248 = Call(rrp_150, V.Undef, w_133, d_135, th_245);
fl_249 = Fn((V _arrowThis257, int _argc250, V u_256, V _a253, V _a254, V _a255, V[] _rest251) => {
return ((V)(string.Concat("<path d=\"", ToStr(sh_248), "\" fill=\"", ToStr(u_256), "\" fill-rule=\"evenodd\"/>")));
}, 1, "", true);
return ((V)(JsStrBuf.Begin().S(string.Concat("<g transform=\"", ToStr(M_243), "\"", ToStr(op_147), ">")).V(Call(fl_249, V.Undef, fc_247)).V(Call(fl_249, V.Undef, ((V)("url(#m10t)")))).V((Truthy(tp_146) ? Call(fl_249, V.Undef, ((V)(string.Concat("url(#", ToStr(tp_146), ")")))) : ((V)("")))).S((Truthy(gl_148) ? string.Concat("<g opacity=\"", ToStr(gl_148), "\">", ToStr(Call(fl_249, V.Undef, ((V)("url(#m10s)")))), "</g>") : "")).V((GetK(dec_140, k_244) is var _t258 && Truthy(_t258) ? _t258 : ((V)("")))).S("</g>").End()));
return default;
}, 4, "", true);
if (Truthy(((!(Truthy(GetC(skip_141, "t", ref _ic152[50]))) ? V.True : V.False) is var _t259 && !Truthy(_t259) ? _t259 : Call(vis_41, V.Undef, C_129, GetI(A_131, 1))))) {
s_149.V(Call(cap_151, V.Undef, GetI(A_131, 1), Call(FR_42, V.Undef, C_129, Call(P_143, V.Undef, ((V)((-hw_136))), h_134, ((V)((-hd_137)))), GetI(A_131, 0), GetI(A_131, 2)), ((V)("t")), (GetC(o_130, "hole", ref _ic152[51]) is var _t260 && !Truthy(_t260) ? _t260 : GetC(GetC(o_130, "hole", ref _ic152[52]), "t", ref _ic152[53]))));
}
if (Truthy(((!(Truthy(GetC(skip_141, "u", ref _ic152[54]))) ? V.True : V.False) is var _t261 && !Truthy(_t261) ? _t261 : Call(vis_41, V.Undef, C_129, Call(mul_22, V.Undef, GetI(A_131, 1), ((V)((-1D)))))))) {
s_149.V(Call(cap_151, V.Undef, Call(mul_22, V.Undef, GetI(A_131, 1), ((V)((-1D)))), Call(FR_42, V.Undef, C_129, Call(P_143, V.Undef, ((V)((-hw_136))), ((V)(0D)), ((V)(hd_137))), GetI(A_131, 0), Call(mul_22, V.Undef, GetI(A_131, 2), ((V)((-1D))))), ((V)("u"))));
}
if (!SEqN(GetC(o_130, "ol", ref _ic152[55]), 0D)) {
V sec_262 = default;
V pts_263 = default;
sec_262 = ((r_138 > 0.05) ? Call(rep_18, V.Undef, ((V)(16D)), FnTup((V _arrowThis271, int _argc264, V i_270, V _a267, V _a268, V _a269, V[] _rest265) => {
double qd_272 = 0;
double a_273 = 0;
qd_272 = System.Math.Floor((ToNum(i_270) / 4D));
a_273 = (((qd_272 + ((ToNum(i_270) % 4D) / 3D)) * PI_15) / 2D);
return new Tup(((V)(((ToNum(GetIdx(Arr(((V)(1D)), ((V)(1D)), ((V)((-1D))), ((V)((-1D)))), qd_272)) * (hw_136 - r_138)) + (r_138 * FdLibm.Sin(a_273))))), ((V)(((ToNum(GetIdx(Arr(((V)(1D)), ((V)((-1D))), ((V)((-1D))), ((V)(1D))), qd_272)) * (hd_137 - r_138)) + (r_138 * FdLibm.Cos(a_273))))));
return default;
}, 1, "", true)) : Arr(Arr(((V)(hw_136)), ((V)(hd_137))), Arr(((V)(hw_136)), ((V)((-hd_137)))), Arr(((V)((-hw_136))), ((V)((-hd_137)))), Arr(((V)((-hw_136))), ((V)(hd_137)))));
pts_263 = Arr();
InvokeC(Arr(((V)(0D)), h_134), "forEach", ref _mc196[7], Fn((V _arrowThis281, int _argc274, V v_280, V _a277, V _a278, V _a279, V[] _rest275) => {
MC[] _mc291 = _mc;
return InvokeC(sec_262, "forEach", ref _mc291[6], Fn((V _arrowThis289, int _argc282, V q_288, V _a285, V _a286, V _a287, V[] _rest283) => {
MC[] _mc290 = _mc;
return PushC(pts_263, ref _mc290[5], InvokeC(C_129, "P", ref _mc290[4], Call(P_143, V.Undef, GetI(q_288, 0), v_280, GetI(q_288, 1))));
}, 1, "", true));
}, 1, "", true));
s_149.S(string.Concat("<path d=\"", ToStr(Call(pth_28, V.Undef, Call(hull_27, V.Undef, pts_263))), "\" fill=\"none\" stroke=\"", ToStr((GetC(o_130, "olc", ref _ic152[56]) is var _t292 && Truthy(_t292) ? _t292 : Call(shade_12, V.Undef, col_139, ((V)(0.4))))), "\" stroke-width=\"", ToStr((GetC(o_130, "olw", ref _ic152[57]) is var _t293 && Truthy(_t293) ? _t293 : ((V)(0.5)))), "\" stroke-opacity=\"", ToStr((GetC(o_130, "olo", ref _ic152[58]) is var _t294 && Truthy(_t294) ? _t294 : ((V)(0.75)))), "\" stroke-linejoin=\"round\"/>"));
}
return ((V)(s_149.Str));
return default;
}, 2, "box3", false);
cyl3_50 = Fn((V _self295, int _argc296, V C_302, V a_303, V b_304, V r_305, V[] _rest297) => {
MC[] _mc360 = _mc;
IC[] _ic339 = _ic;
V r2_308 = default;
V dz_309 = default;
V @ref_310 = default;
V e1_311 = default;
V e2_312 = default;
V n_313 = default;
V ring_314 = default;
V RA_315 = default;
V RB_316 = default;
V A2_317 = default;
V B2_318 = default;
double dx_319 = 0;
double dy_320 = 0;
double dl_321 = 0;
double nx_322 = 0;
double ny_323 = 0;
double cx_324 = 0;
double cy_325 = 0;
V H_326 = default;
double m_327 = 0;
V id_328 = default;
V f0_329 = default;
V op_330 = default;
JsStrBuf s_331 = null;
V dv_332 = default;
V capB_333 = default;
V cn_334 = default;
V cq_335 = default;
V cr_336 = default;
V CR_337 = default;
V col_306 = default;
V o_307 = default;
if (_self295.IsNullish) _self295 = GlobalV;
col_306 = (_argc296 > 4 ? _rest297[0] : V.Undef);
o_307 = (_argc296 > 5 ? _rest297[1] : V.Undef);
o_307 = (o_307 is var _t338 && Truthy(_t338) ? _t338 : NewObj(0).V);
r2_308 = (GetC(o_307, "r2", ref _ic339[60]).IsNullish ? r_305 : GetC(o_307, "r2", ref _ic339[59]));
dz_309 = Call(nrm_25, V.Undef, Call(sub_21, V.Undef, b_304, a_303));
@ref_310 = ((System.Math.Abs(ToNum(GetI(dz_309, 1))) < 0.9) ? Arr(((V)(0D)), ((V)(1D)), ((V)(0D))) : Arr(((V)(1D)), ((V)(0D)), ((V)(0D))));
e1_311 = Call(nrm_25, V.Undef, Call(cross_24, V.Undef, dz_309, @ref_310));
e2_312 = Call(cross_24, V.Undef, dz_309, e1_311);
n_313 = (GetC(o_307, "n", ref _ic339[61]) is var _t340 && Truthy(_t340) ? _t340 : ((V)(28D)));
ring_314 = Fn((V _arrowThis349, int _argc341, V q_347, V rr_348, V _a345, V _a346, V[] _rest342) => {
return Call(rep_18, V.Undef, n_313, Fn((V _arrowThis357, int _argc350, V i_356, V _a353, V _a354, V _a355, V[] _rest351) => {
MC[] _mc359 = _mc;
double t_358 = 0;
t_358 = (((ToNum(i_356) / ToNum(n_313)) * 2D) * PI_15);
return InvokeC(C_302, "P", ref _mc359[8], Call(add_20, V.Undef, q_347, Call(add_20, V.Undef, Call(mul_22, V.Undef, e1_311, ((V)((FdLibm.Cos(t_358) * ToNum(rr_348))))), Call(mul_22, V.Undef, e2_312, ((V)((FdLibm.Sin(t_358) * ToNum(rr_348))))))));
return default;
}, 1, "", true));
}, 2, "", true);
RA_315 = Call(ring_314, V.Undef, a_303, r_305);
RB_316 = Call(ring_314, V.Undef, b_304, r2_308);
A2_317 = InvokeC(C_302, "P", ref _mc360[9], a_303);
B2_318 = InvokeC(C_302, "P", ref _mc360[10], b_304);
dx_319 = (ToNum(GetI(B2_318, 0)) - ToNum(GetI(A2_317, 0)));
dy_320 = (ToNum(GetI(B2_318, 1)) - ToNum(GetI(A2_317, 1)));
dl_321 = Hypot(dx_319, dy_320);
nx_322 = (-0.6);
ny_323 = (-0.8);
if ((dl_321 > 0.05)) {
nx_322 = ((-dy_320) / dl_321);
ny_323 = (dx_319 / dl_321);
if ((((nx_322 * (-0.6)) + (ny_323 * (-0.8))) < 0D)) {
nx_322 = (-nx_322);
ny_323 = (-ny_323);
}
}
cx_324 = (ToNum(Add(GetI(A2_317, 0), GetI(B2_318, 0))) / 2D);
cy_325 = (ToNum(Add(GetI(A2_317, 1), GetI(B2_318, 1))) / 2D);
H_326 = Call(hull_27, V.Undef, InvokeC(RA_315, "concat", ref _mc360[11], RB_316));
m_327 = 0.2;
InvokeC(H_326, "forEach", ref _mc360[12], Fn((V _arrowThis368, int _argc361, V q_367, V _a364, V _a365, V _a366, V[] _rest362) => {
return ((V)((m_327 = Max(m_327, System.Math.Abs((((ToNum(GetI(q_367, 0)) - cx_324) * nx_322) + ((ToNum(GetI(q_367, 1)) - cy_325) * ny_323)))))));
}, 1, "", true));
id_328 = InvokeC(C_302, "u", ref _mc360[13], ((V)("c")));
f0_329 = (GetC(o_307, "f", ref _ic339[62]) is var _t369 && Truthy(_t369) ? _t369 : ((V)(1D)));
op_330 = ((V)((GetC(o_307, "op", ref _ic339[64]).IsNullish ? "" : string.Concat(" opacity=\"", ToStr(GetC(o_307, "op", ref _ic339[63])), "\""))));
s_331 = JsStrBuf.Local(string.Concat("<defs><linearGradient id=\"", ToStr(id_328), "\" gradientUnits=\"userSpaceOnUse\" x1=\"", NumStr(H214((cx_324 + (nx_322 * m_327)))), "\" y1=\"", NumStr(H214((cy_325 + (ny_323 * m_327)))), "\" x2=\"", NumStr(H214((cx_324 - (nx_322 * m_327)))), "\" y2=\"", NumStr(H214((cy_325 - (ny_323 * m_327)))), "\">", ToStr(InvokeC(InvokeC((GetK(CYS_49, GetC(o_307, "mat", ref _ic339[65])) is var _t382 && Truthy(_t382) ? _t382 : GetC(CYS_49, "plastic", ref _ic339[66])), "map", ref _mc360[14], Fn((V _arrowThis381, int _argc370, V _a372, V _a373, V _a374, V _a375, V[] _rest371) => {
V t_378 = default;
V f_380 = default;
{ V _t376 = ListOf(_a372);
{ V _t377 = GetIdx(_t376, 0D);
t_378 = _t377; }
{ V _t379 = GetIdx(_t376, 1D);
f_380 = _t379; }
}
return ((V)(string.Concat("<stop offset=\"", ToStr(t_378), "\" stop-color=\"", ToStr(Call(shade_12, V.Undef, col_306, ((V)((ToNum(f_380) * ToNum(f0_329)))))), "\"/>")));
}, 1, "", true)), "join", ref _mc360[15], ((V)("")))), "</linearGradient></defs>"));
if (!(Truthy(GetC(o_307, "noSide", ref _ic339[67])))) {
s_331.S(string.Concat("<path d=\"", ToStr(Call(pth_28, V.Undef, H_326)), "\" fill=\"url(#", ToStr(id_328), ")\"", ToStr(op_330), "/>")).S((Truthy(GetC(o_307, "pat", ref _ic339[69])) ? string.Concat("<path d=\"", ToStr(Call(pth_28, V.Undef, H_326)), "\" fill=\"url(#", ToStr(GetC(o_307, "pat", ref _ic339[68])), ")\"", ToStr(op_330), "/>") : ""));
}
dv_332 = Call(dot_23, V.Undef, dz_309, GetC(C_302, "v", ref _ic339[70]));
capB_333 = (GtN(dv_332, 0D) ? V.True : V.False);
cn_334 = (Truthy(capB_333) ? dz_309 : Call(mul_22, V.Undef, dz_309, ((V)((-1D)))));
cq_335 = (Truthy(capB_333) ? b_304 : a_303);
cr_336 = (Truthy(capB_333) ? r2_308 : r_305);
CR_337 = (Truthy(capB_333) ? RB_316 : RA_315);
if (((System.Math.Abs(ToNum(dv_332)) > 0.02) && !(Truthy(GetC(o_307, "noCap", ref _ic339[71]))))) {
s_331.S(string.Concat("<path d=\"", ToStr(Call(pth_28, V.Undef, CR_337)), "\" fill=\"", ToStr((GetC(o_307, "capCol", ref _ic339[72]) is var _t383 && Truthy(_t383) ? _t383 : Call(shade_12, V.Undef, col_306, ((V)((ToNum(Call(lit_40, V.Undef, C_302, cn_334)) * ToNum(f0_329))))))), "\"", ToStr(op_330), "/><path d=\"", ToStr(Call(pth_28, V.Undef, CR_337)), "\" fill=\"url(#m10cap)\"", ToStr(op_330), "/>"));
if (Truthy(GetC(o_307, "cap", ref _ic339[73]))) {
V u_384 = default;
V w_385 = default;
u_384 = Call(sub_21, V.Undef, GetC(C_302, "rt", ref _ic339[74]), Call(mul_22, V.Undef, cn_334, Call(dot_23, V.Undef, GetC(C_302, "rt", ref _ic339[75]), cn_334)));
if ((Hypot(ToNum(GetI(u_384, 0)), ToNum(GetI(u_384, 1)), ToNum(GetI(u_384, 2))) < 0.2)) {
u_384 = e1_311;
}
u_384 = Call(nrm_25, V.Undef, u_384);
w_385 = Call(nrm_25, V.Undef, Call(cross_24, V.Undef, cn_334, u_384));
if (Lt(GetI(InvokeC(C_302, "P", ref _mc360[16], Call(add_20, V.Undef, cq_335, w_385)), 1), GetI(InvokeC(C_302, "P", ref _mc360[17], cq_335), 1))) {
w_385 = Call(mul_22, V.Undef, w_385, ((V)((-1D))));
}
s_331.S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_302, cq_335, u_384, w_385)), "\">", ToStr(InvokeC(o_307, "cap", ref _mc360[18], cr_336)), "</g>"));
}
}
if (!SEqN(GetC(o_307, "ol", ref _ic339[76]), 0D)) {
s_331.S(string.Concat("<path d=\"", ToStr(Call(pth_28, V.Undef, H_326)), "\" fill=\"none\" stroke=\"", ToStr((GetC(o_307, "olc", ref _ic339[77]) is var _t386 && Truthy(_t386) ? _t386 : Call(shade_12, V.Undef, col_306, ((V)(0.4))))), "\" stroke-width=\"", ToStr((GetC(o_307, "olw", ref _ic339[78]) is var _t387 && Truthy(_t387) ? _t387 : ((V)(0.45)))), "\" stroke-opacity=\"", ToStr((GetC(o_307, "olo", ref _ic339[79]) is var _t388 && Truthy(_t388) ? _t388 : ((V)(0.7)))), "\" stroke-linejoin=\"round\"/>"));
}
return ((V)(s_331.Str));
return default;
}, 6, "cyl3", false);
sph_51 = Fn((V _self389, int _argc390, V C_396, V q_397, V r_398, V col_399, V[] _rest391) => {
MC[] _mc405 = _mc;
IC[] _ic406 = _ic;
V c_401 = default;
double R_402 = 0;
V id_403 = default;
V o_400 = default;
if (_self389.IsNullish) _self389 = GlobalV;
o_400 = (_argc390 > 4 ? _rest391[0] : V.Undef);
o_400 = (o_400 is var _t404 && Truthy(_t404) ? _t404 : NewObj(0).V);
c_401 = InvokeC(C_396, "P", ref _mc405[19], q_397);
R_402 = (ToNum(r_398) * ToNum(GetC(C_396, "k", ref _ic406[80])));
id_403 = InvokeC(C_396, "u", ref _mc405[20], ((V)("s")));
InvokeC(C_396, "p", ref _mc405[21], ((V)((ToNum(GetI(q_397, 0)) - ToNum(r_398)))), ((V)((ToNum(GetI(q_397, 1)) - ToNum(r_398)))), GetI(q_397, 2));
InvokeC(C_396, "p", ref _mc405[22], Add(GetI(q_397, 0), r_398), Add(GetI(q_397, 1), r_398), GetI(q_397, 2));
return ((V)(string.Concat("<defs><radialGradient id=\"", ToStr(id_403), "\" cx=\"36%\" cy=\"30%\" r=\"72%\"><stop offset=\"0\" stop-color=\"", ToStr(Call(shade_12, V.Undef, col_399, ((V)(1.55)))), "\"/><stop offset=\"0.3\" stop-color=\"", ToStr(Call(shade_12, V.Undef, col_399, ((V)(1.08)))), "\"/><stop offset=\"0.75\" stop-color=\"", ToStr(Call(shade_12, V.Undef, col_399, ((V)(0.72)))), "\"/><stop offset=\"1\" stop-color=\"", ToStr(Call(shade_12, V.Undef, col_399, ((V)(0.5)))), "\"/></radialGradient></defs><circle cx=\"", NumStr(H214(ToNum(GetI(c_401, 0)))), "\" cy=\"", NumStr(H214(ToNum(GetI(c_401, 1)))), "\" r=\"", NumStr(H214(R_402)), "\" fill=\"url(#", ToStr(id_403), ")\"", (!GetC(o_400, "op", ref _ic406[82]).IsNullish ? string.Concat(" opacity=\"", ToStr(GetC(o_400, "op", ref _ic406[81])), "\"") : ""), "/>")));
return default;
}, 5, "sph", false);
can3_58 = Fn((V _self407, int _argc408, V C_414, V x_415, V y_416, V z_417, V[] _rest409) => {
IC[] _ic428 = _ic;
V c_421 = default;
V b_422 = default;
V th_423 = default;
V r_418 = default;
V h_419 = default;
V ci_420 = default;
if (_self407.IsNullish) _self407 = GlobalV;
r_418 = (_argc408 > 4 ? _rest409[0] : V.Undef);
h_419 = (_argc408 > 5 ? _rest409[1] : V.Undef);
ci_420 = (_argc408 > 6 ? _rest409[2] : V.Undef);
{ V _t424 = GetIdx(CANS_56, (ToNum(ci_420) % ToNum(GetLen(CANS_56))));
{ V _t425 = ListOf(_t424);
{ V _t426 = GetIdx(_t425, 0D);
c_421 = _t426; }
{ V _t427 = GetIdx(_t425, 1D);
b_422 = _t427; }
} }
th_423 = GetC(C_414, "thV", ref _ic428[83]);
return ((V)(JsStrBuf.Begin().V(Add(Call(cyl3_50, V.Undef, C_414, Arr(x_415, y_416, z_417), Arr(x_415, Add(y_416, h_419), z_417), r_418, c_421, Lit(ref _sh[5], _ln[5], ((V)("gloss")), canTop_57, ((V)(0.35)))), Call(cyl3_50, V.Undef, C_414, Arr(x_415, ((V)((ToNum(Add(y_416, h_419)) - 0.2))), z_417), Arr(x_415, Add(Add(y_416, h_419), ((V)(0.5))), z_417), ((V)((ToNum(r_418) * 0.86))), ((V)("#c9ced2")), Lit(ref _sh[6], _ln[6], ((V)("chrome")), ((V)(1D)), ((V)(0.25)))))).S(string.Concat("<g transform=\"", ToStr(Call(tanF_43, V.Undef, C_414, x_415, z_417, r_418, th_423, Add(y_416, ((V)((ToNum(h_419) * 0.62)))))), "\"><path d=\"M", NumStr(H214(((-ToNum(r_418)) * 0.9))), " 0q", NumStr(H214((ToNum(r_418) * 0.45))), " -1.2 ", NumStr(H214((ToNum(r_418) * 0.9))), " 0t", NumStr(H214((ToNum(r_418) * 0.9))), " 0\" stroke=\"", ToStr(b_422), "\" stroke-width=\"", NumStr(H214((ToNum(h_419) * 0.08))), "\" fill=\"none\" opacity=\"0.9\"/></g>")).End()));
return default;
}, 7, "can3", false);
RD_8 = GetC(GV("window", ref _ic429[84]), "RenoDraw", ref _ic429[85]);
X_9 = GetC(GV("window", ref _ic429[86]), "House3D", ref _ic429[87]);
if (!(Truthy((((RD_8 is var _t430 && !Truthy(_t430) ? _t430 : GetC(RD_8, "PLUS9", ref _ic429[88])) is var _t431 && !Truthy(_t431) ? _t431 : X_9) is var _t432 && !Truthy(_t432) ? _t432 : GetC(X_9, "K", ref _ic429[89]))))) {
Call(GV("setTimeout", ref _ic429[90]), V.Undef, boot_433.v, ((V)(30D)));
return default;
}
if (Truthy(GetC(RD_8, "PLUS10", ref _ic429[91]))) {
return default;
}
K_10 = GetC(X_9, "K", ref _ic429[92]);
{ V _t434 = K_10;
if (_t434.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t434));
{ V _t435 = Get(_t434, "slab");
slab_11 = _t435; }
{ V _t436 = Get(_t434, "shade");
shade_12 = _t436; }
{ V _t437 = Get(_t434, "mix");
mix_13 = _t437; } }
N_14 = GetC(RD_8, "N", ref _ic429[93]);
PI_15 = System.Math.PI;
f1_16 = Fn((V _arrowThis444, int _argc438, V v_215, V _a441, V _a442, V _a443, V[] _rest439) => {
return ((V)((Round((ToNum(v_215) * 100D)) / 100D)));
}, 1, "", true);
n4_17 = Fn((V _arrowThis452, int _argc445, V v_451, V _a448, V _a449, V _a450, V[] _rest446) => {
return ((V)((Round((ToNum(v_451) * 10000D)) / 10000D)));
}, 1, "", true);
rep_18 = Fn((V _arrowThis461, int _argc453, V n_459, V f_460, V _a457, V _a458, V[] _rest454) => {
return Array_from(Lit(ref _sh[7], _ln[7], n_459), Fn((V _arrowThis470, int _argc462, V __468, V i_469, V _a466, V _a467, V[] _rest463) => {
return Call(f_460, V.Undef, i_469);
}, 2, "", true));
}, 2, "", true);
P2_19 = Fn((V _arrowThis478, int _argc471, V q_477, V _a474, V _a475, V _a476, V[] _rest472) => {
return ((V)(JsStrBuf.Begin().N(H214(ToNum(GetI(q_477, 0)))).S(" ").N(H214(ToNum(GetI(q_477, 1)))).End()));
}, 1, "", true);
add_20 = FnTup((V _arrowThis487, int _argc479, V a_485, V b_486, V _a483, V _a484, V[] _rest480) => {
return new Tup(Add(GetI(a_485, 0), GetI(b_486, 0)), Add(GetI(a_485, 1), GetI(b_486, 1)), Add(GetI(a_485, 2), GetI(b_486, 2)));
}, 2, "", true);
sub_21 = FnTup((V _arrowThis496, int _argc488, V a_494, V b_495, V _a492, V _a493, V[] _rest489) => {
return new Tup(((V)((ToNum(GetI(a_494, 0)) - ToNum(GetI(b_495, 0))))), ((V)((ToNum(GetI(a_494, 1)) - ToNum(GetI(b_495, 1))))), ((V)((ToNum(GetI(a_494, 2)) - ToNum(GetI(b_495, 2))))));
}, 2, "", true);
mul_22 = FnTup((V _arrowThis505, int _argc497, V a_503, V s_504, V _a501, V _a502, V[] _rest498) => {
return new Tup(((V)((ToNum(GetI(a_503, 0)) * ToNum(s_504)))), ((V)((ToNum(GetI(a_503, 1)) * ToNum(s_504)))), ((V)((ToNum(GetI(a_503, 2)) * ToNum(s_504)))));
}, 2, "", true);
dot_23 = Fn((V _arrowThis514, int _argc506, V a_512, V b_513, V _a510, V _a511, V[] _rest507) => {
return ((V)((((ToNum(GetI(a_512, 0)) * ToNum(GetI(b_513, 0))) + (ToNum(GetI(a_512, 1)) * ToNum(GetI(b_513, 1)))) + (ToNum(GetI(a_512, 2)) * ToNum(GetI(b_513, 2))))));
}, 2, "", true);
cross_24 = FnTup((V _arrowThis523, int _argc515, V a_521, V b_522, V _a519, V _a520, V[] _rest516) => {
return new Tup(((V)(((ToNum(GetI(a_521, 1)) * ToNum(GetI(b_522, 2))) - (ToNum(GetI(a_521, 2)) * ToNum(GetI(b_522, 1)))))), ((V)(((ToNum(GetI(a_521, 2)) * ToNum(GetI(b_522, 0))) - (ToNum(GetI(a_521, 0)) * ToNum(GetI(b_522, 2)))))), ((V)(((ToNum(GetI(a_521, 0)) * ToNum(GetI(b_522, 1))) - (ToNum(GetI(a_521, 1)) * ToNum(GetI(b_522, 0)))))));
}, 2, "", true);
nrm_25 = FnTup((V _arrowThis531, int _argc524, V a_530, V _a527, V _a528, V _a529, V[] _rest525) => {
V l_532 = default;
l_532 = (((V)(Hypot(ToNum(GetI(a_530, 0)), ToNum(GetI(a_530, 1)), ToNum(GetI(a_530, 2))))) is var _t533 && Truthy(_t533) ? _t533 : ((V)(1D)));
return new Tup(((V)((ToNum(GetI(a_530, 0)) / ToNum(l_532)))), ((V)((ToNum(GetI(a_530, 1)) / ToNum(l_532)))), ((V)((ToNum(GetI(a_530, 2)) / ToNum(l_532)))));
return default;
}, 1, "", true);
mtx_26 = Fn((V _arrowThis543, int _argc534, V o_540, V a_541, V b_542, V _a539, V[] _rest535) => {
MC[] _mc544 = _mc;
return ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(Arr(((V)((ToNum(GetI(a_541, 0)) - ToNum(GetI(o_540, 0))))), ((V)((ToNum(GetI(a_541, 1)) - ToNum(GetI(o_540, 1))))), ((V)((ToNum(GetI(b_542, 0)) - ToNum(GetI(o_540, 0))))), ((V)((ToNum(GetI(b_542, 1)) - ToNum(GetI(o_540, 1))))), GetI(o_540, 0), GetI(o_540, 1)), "map", ref _mc544[23], n4_17), "join", ref _mc544[24], ((V)(" ")))).S(")").End()));
}, 3, "", true);
hull_27 = Fn((V _arrowThis552, int _argc545, V P_551, V _a548, V _a549, V _a550, V[] _rest546) => {
MC[] _mc567 = _mc;
V a_553 = default;
V cr_554 = default;
V lo_555 = default;
V up_556 = default;
a_553 = InvokeC(InvokeC(P_551, "slice", ref _mc567[25]), "sort", ref _mc567[26], Fn((V _arrowThis565, int _argc557, V p_563, V q_564, V _a561, V _a562, V[] _rest558) => {
return (((V)((ToNum(GetI(p_563, 0)) - ToNum(GetI(q_564, 0))))) is var _t566 && Truthy(_t566) ? _t566 : ((V)((ToNum(GetI(p_563, 1)) - ToNum(GetI(q_564, 1))))));
}, 2, "", true));
if (LtN(GetLen(a_553), 3D)) {
return a_553;
}
cr_554 = Fn((V _arrowThis577, int _argc568, V o_574, V p_575, V q_576, V _a573, V[] _rest569) => {
return ((V)((((ToNum(GetI(p_575, 0)) - ToNum(GetI(o_574, 0))) * (ToNum(GetI(q_576, 1)) - ToNum(GetI(o_574, 1)))) - ((ToNum(GetI(p_575, 1)) - ToNum(GetI(o_574, 1))) * (ToNum(GetI(q_576, 0)) - ToNum(GetI(o_574, 0)))))));
}, 3, "", true);
lo_555 = Arr();
up_556 = Arr();
{
foreach (V _k578 in new JsIter(a_553)) {
V q_579 = default;
q_579 = _k578;
while ((GeN(GetLen(lo_555), 2D) && LeN(Call(cr_554, V.Undef, GetIdx(lo_555, (ToNum(GetLen(lo_555)) - 2D)), GetIdx(lo_555, (ToNum(GetLen(lo_555)) - 1D)), q_579), 0D))) {
InvokeC(lo_555, "pop", ref _mc567[27]);
}
PushC(lo_555, ref _mc567[28], q_579);
}
}
{
double i_580 = 0;
i_580 = (ToNum(GetLen(a_553)) - 1D);
while (true) {
if (!((i_580 >= 0D))) break;
V q_582 = default;
q_582 = GetIdx(a_553, i_580);
while ((GeN(GetLen(up_556), 2D) && LeN(Call(cr_554, V.Undef, GetIdx(up_556, (ToNum(GetLen(up_556)) - 2D)), GetIdx(up_556, (ToNum(GetLen(up_556)) - 1D)), q_582), 0D))) {
InvokeC(up_556, "pop", ref _mc567[29]);
}
PushC(up_556, ref _mc567[30], q_582);
i_580--;
}
}
return InvokeC(InvokeC(lo_555, "slice", ref _mc567[32], ((V)(0D)), ((V)((-1D)))), "concat", ref _mc567[33], InvokeC(up_556, "slice", ref _mc567[31], ((V)(0D)), ((V)((-1D)))));
return default;
}, 1, "", true);
pth_28 = Fn((V _arrowThis590, int _argc583, V P_589, V _a586, V _a587, V _a588, V[] _rest584) => {
MC[] _mc591 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(P_589, "map", ref _mc591[34], P2_19), "join", ref _mc591[35], ((V)("L")))).S("Z").End()));
}, 1, "", true);
hash_29 = Fn((V _arrowThis599, int _argc592, V s_598, V _a595, V _a596, V _a597, V[] _rest593) => {
MC[] _mc603 = _mc;
double h_600 = 0;
h_600 = 7D;
{
foreach (V _k601 in new JsIter(((V)(ToStrS(s_598))))) {
V ch_602 = default;
ch_602 = _k601;
h_600 = ((double)(ToInt32(ToNum(Add(((V)((h_600 * 31D))), InvokeC(ch_602, "charCodeAt", ref _mc603[36], ((V)(0D)))))) | ToInt32(0D)));
}
}
return ((V)(System.Math.Abs(h_600)));
return default;
}, 1, "", true);
rng_30 = Fn((V _arrowThis611, int _argc604, V s_610, V _a607, V _a608, V _a609, V[] _rest605) => {
V h_612 = default;
h_612 = (Call(hash_29, V.Undef, s_610) is var _t613 && Truthy(_t613) ? _t613 : ((V)(1D)));
return Fn((V _arrowThis620, int _argc614, V _a616, V _a617, V _a618, V _a619, V[] _rest615) => {
h_612 = ((V)(((double)(ToInt32(((ToNum(h_612) * 1103515245D) + 12345D)) | ToInt32(0D)))));
return ((V)((((double)(ToInt32(((double)(ToUint32(ToNum(h_612)) >> (int)(ToUint32(8D) & 31)))) & ToInt32(65535D))) / 65536D)));
return default;
}, 0, "", true);
return default;
}, 1, "", true);
isPlay_31 = Fn((V _arrowThis628, int _argc621, V S_627, V _a624, V _a625, V _a626, V[] _rest622) => {
MC[] _mc631 = _mc;
IC[] _ic629 = _ic;
return InvokeC(NewRegExp(RX0, "play", ""), "test", ref _mc631[37], (GetC(S_627, "st", ref _ic629[94]) is var _t630 && Truthy(_t630) ? _t630 : ((V)(""))));
}, 1, "", true);
B_32 = Fn((V _arrowThis639, int _argc632, V b_638, V _a635, V _a636, V _a637, V[] _rest633) => {
return ((V)((Truthy(b_638) ? string.Concat(" begin=\"", NumStr(H640(ToNum(b_638))), "s\"") : "")));
}, 1, "", true);
an_33 = Fn((V _arrowThis652, int _argc641, V a_647, V v_648, V d_649, V b_650, V[] _rest642) => {
V x_651 = default;
x_651 = (_argc641 > 4 ? _rest642[0] : V.Undef);
return ((V)(string.Concat("<animate attributeName=\"", ToStr(a_647), "\" values=\"", ToStr(v_648), "\" dur=\"", NumStr(H640(ToNum(d_649))), "s\"", ToStr(Call(B_32, V.Undef, b_650)), " repeatCount=\"indefinite\"", ToStr((x_651 is var _t653 && Truthy(_t653) ? _t653 : ((V)("")))), "/>")));
}, 5, "", true);
at_34 = Fn((V _arrowThis665, int _argc654, V t_660, V v_661, V d_662, V b_663, V[] _rest655) => {
V x_664 = default;
x_664 = (_argc654 > 4 ? _rest655[0] : V.Undef);
return ((V)(string.Concat("<animateTransform attributeName=\"transform\" type=\"", ToStr(t_660), "\" values=\"", ToStr(v_661), "\" dur=\"", NumStr(H640(ToNum(d_662))), "s\"", ToStr(Call(B_32, V.Undef, b_663)), " repeatCount=\"indefinite\"", ToStr((x_664 is var _t666 && Truthy(_t666) ? _t666 : ((V)("")))), "/>")));
}, 5, "", true);
SPL_35 = Fn((V _arrowThis674, int _argc667, V n_673, V _a670, V _a671, V _a672, V[] _rest668) => {
MC[] _mc683 = _mc;
return ((V)(string.Concat(" calcMode=\"spline\" keyTimes=\"", ToStr(InvokeC(Call(rep_18, V.Undef, Add(n_673, ((V)(1D))), Fn((V _arrowThis682, int _argc675, V i_681, V _a678, V _a679, V _a680, V[] _rest676) => {
return ((V)(H640((ToNum(i_681) / ToNum(n_673)))));
}, 1, "", true)), "join", ref _mc683[38], ((V)(";")))), "\" keySplines=\"", ToStr(InvokeC(Call(rep_18, V.Undef, n_673, Fn((V _arrowThis690, int _argc684, V _a686, V _a687, V _a688, V _a689, V[] _rest685) => {
return ((V)("0.45 0 0.55 1"));
}, 0, "", true)), "join", ref _mc683[39], ((V)(";")))), "\"")));
}, 1, "", true);
FONT_36 = ((V)("font-family=\"Arial,Helvetica,sans-serif\" font-weight=\"700\""));
DEF10_37 = ((V)(JsStrBuf.Begin().S("<linearGradient id=\"m10v\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.13\"/><stop offset=\"0.45\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.22\"/></linearGradient>").S("<linearGradient id=\"m10t\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.2\"/><stop offset=\"0.55\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.1\"/></linearGradient>").S("<linearGradient id=\"m10s\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"0.6\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.3\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.36\" stop-color=\"#ffffff\" stop-opacity=\"0.34\"/><stop offset=\"0.44\" stop-color=\"#ffffff\" stop-opacity=\"0.05\"/><stop offset=\"0.52\" stop-color=\"#ffffff\" stop-opacity=\"0.17\"/><stop offset=\"0.58\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></linearGradient>").S("<linearGradient id=\"m10in\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.04\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.38\"/></linearGradient>").S("<radialGradient id=\"m10sh\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#000000\" stop-opacity=\"0.45\"/><stop offset=\"0.55\" stop-color=\"#000000\" stop-opacity=\"0.18\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0\"/></radialGradient>").S("<radialGradient id=\"m10cap\" cx=\"38%\" cy=\"32%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.32\"/><stop offset=\"0.6\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#000000\" stop-opacity=\"0.16\"/></radialGradient>").S("<radialGradient id=\"m10cold\" cx=\"45%\" cy=\"25%\" r=\"80%\"><stop offset=\"0\" stop-color=\"#e8f8ff\" stop-opacity=\"0.75\"/><stop offset=\"0.5\" stop-color=\"#bfe8ff\" stop-opacity=\"0.2\"/><stop offset=\"1\" stop-color=\"#bfe8ff\" stop-opacity=\"0\"/></radialGradient>").S("<pattern id=\"m10foam\" width=\"2.6\" height=\"2.3\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.7\" cy=\"0.6\" r=\"0.62\" fill=\"none\" stroke=\"#6a6250\" stroke-opacity=\"0.16\" stroke-width=\"0.18\"/><circle cx=\"2\" cy=\"1.75\" r=\"0.6\" fill=\"none\" stroke=\"#6a6250\" stroke-opacity=\"0.13\" stroke-width=\"0.18\"/><circle cx=\"0.55\" cy=\"0.45\" r=\"0.22\" fill=\"#ffffff\" fill-opacity=\"0.7\"/><circle cx=\"1.85\" cy=\"1.6\" r=\"0.2\" fill=\"#ffffff\" fill-opacity=\"0.6\"/></pattern>").S("<pattern id=\"m10mesh\" width=\"1.1\" height=\"1.1\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0.28H1.1M0 0.83H1.1\" stroke=\"#000000\" stroke-opacity=\"0.35\" stroke-width=\"0.22\"/><path d=\"M0.28 0V1.1M0.83 0V1.1\" stroke=\"#ffffff\" stroke-opacity=\"0.07\" stroke-width=\"0.22\"/></pattern>").S("<pattern id=\"m10perf\" width=\"1.7\" height=\"1.5\" patternUnits=\"userSpaceOnUse\"><circle cx=\"0.85\" cy=\"0.75\" r=\"0.42\" fill=\"#0a0a0c\" fill-opacity=\"0.8\"/><circle cx=\"0.7\" cy=\"0.62\" r=\"0.14\" fill=\"#ffffff\" fill-opacity=\"0.25\"/></pattern>").S("<pattern id=\"m10brush\" width=\"30\" height=\"1.6\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 0.4H18M6 1.2H30\" stroke=\"#ffffff\" stroke-opacity=\"0.2\" stroke-width=\"0.25\"/><path d=\"M12 0.8H28\" stroke=\"#000000\" stroke-opacity=\"0.08\" stroke-width=\"0.25\"/></pattern>").S("<pattern id=\"m10noise\" width=\"5\" height=\"5\" patternUnits=\"userSpaceOnUse\"><circle cx=\"1\" cy=\"1.4\" r=\"0.25\" fill=\"#000000\" fill-opacity=\"0.07\"/><circle cx=\"3.6\" cy=\"0.8\" r=\"0.2\" fill=\"#ffffff\" fill-opacity=\"0.12\"/><circle cx=\"2.6\" cy=\"3.5\" r=\"0.28\" fill=\"#000000\" fill-opacity=\"0.06\"/><circle cx=\"4.4\" cy=\"4.1\" r=\"0.18\" fill=\"#ffffff\" fill-opacity=\"0.1\"/><circle cx=\"0.6\" cy=\"4.2\" r=\"0.2\" fill=\"#000000\" fill-opacity=\"0.05\"/></pattern>").S("<radialGradient id=\"m10mst\" cx=\"50%\" cy=\"50%\" r=\"50%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.9\"/><stop offset=\"0.5\" stop-color=\"#ffffff\" stop-opacity=\"0.45\"/><stop offset=\"1\" stop-color=\"#ffffff\" stop-opacity=\"0\"/></radialGradient>").S("<filter id=\"m10b1\" x=\"-50%\" y=\"-50%\" width=\"200%\" height=\"200%\"><feGaussianBlur stdDeviation=\"0.9\"/></filter><filter id=\"m10b2\" x=\"-60%\" y=\"-60%\" width=\"220%\" height=\"220%\"><feGaussianBlur stdDeviation=\"2.2\"/></filter><filter id=\"m10b3\" x=\"-30%\" y=\"-30%\" width=\"160%\" height=\"160%\"><feGaussianBlur stdDeviation=\"3.2\"/></filter>").End()));
UID_38 = 0D;
lit_40 = Fn((V _arrowThis699, int _argc691, V C_697, V n_698, V _a695, V _a696, V[] _rest692) => {
IC[] _ic700 = _ic;
return ((V)(Max(0.4, Min(1.22, ((0.5 + (0.56 * Max(0D, ToNum(Call(dot_23, V.Undef, n_698, GetC(C_697, "L", ref _ic700[95])))))) + (0.12 * Max(0D, ToNum(Call(dot_23, V.Undef, n_698, GetC(C_697, "v", ref _ic700[96]))))))))));
}, 2, "", true);
vis_41 = Fn((V _arrowThis709, int _argc701, V C_707, V n_708, V _a705, V _a706, V[] _rest702) => {
IC[] _ic710 = _ic;
return (GtN(Call(dot_23, V.Undef, n_708, GetC(C_707, "v", ref _ic710[97])), 0.004) ? V.True : V.False);
}, 2, "", true);
FR_42 = Fn((V _arrowThis721, int _argc711, V C_717, V O_718, V U_719, V V_720, V[] _rest712) => {
MC[] _mc722 = _mc;
return Call(mtx_26, V.Undef, InvokeC(C_717, "P", ref _mc722[40], O_718), InvokeC(C_717, "P", ref _mc722[41], Call(add_20, V.Undef, O_718, U_719)), InvokeC(C_717, "P", ref _mc722[42], Call(add_20, V.Undef, O_718, V_720)));
}, 4, "", true);
tanF_43 = Fn((V _arrowThis735, int _argc723, V C_729, V cx_730, V cz_731, V R_732, V[] _rest724) => {
double s_736 = 0;
double c_737 = 0;
V th_733 = default;
V y_734 = default;
th_733 = (_argc723 > 4 ? _rest724[0] : V.Undef);
y_734 = (_argc723 > 5 ? _rest724[1] : V.Undef);
s_736 = FdLibm.Sin(ToNum(th_733));
c_737 = FdLibm.Cos(ToNum(th_733));
return Call(FR_42, V.Undef, C_729, Arr(Add(cx_730, ((V)((ToNum(R_732) * s_736)))), y_734, Add(cz_731, ((V)((ToNum(R_732) * c_737))))), Arr(((V)(c_737)), ((V)(0D)), ((V)((-s_736)))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))));
return default;
}, 6, "", true);
shadow_44 = Fn((V _arrowThis751, int _argc738, V C_744, V x_745, V z_746, V rx_747, V[] _rest739) => {
V rz_748 = default;
V op_749 = default;
V y_750 = default;
rz_748 = (_argc738 > 4 ? _rest739[0] : V.Undef);
op_749 = (_argc738 > 5 ? _rest739[1] : V.Undef);
y_750 = (_argc738 > 6 ? _rest739[2] : V.Undef);
return ((V)(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_744, Arr(x_745, (y_750 is var _t752 && Truthy(_t752) ? _t752 : ((V)(0.05))), z_746), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><ellipse rx=\"", ToStr(rx_747), "\" ry=\"", ToStr(rz_748), "\" fill=\"url(#m10sh)\" opacity=\"", ToStr((op_749 is var _t753 && Truthy(_t753) ? _t753 : ((V)(1D)))), "\"/></g>")));
}, 7, "", true);
yawA_45 = FnTup((V _arrowThis761, int _argc754, V t_760, V _a757, V _a758, V _a759, V[] _rest755) => {
return new Tup(Arr(((V)(FdLibm.Cos(ToNum(t_760)))), ((V)(0D)), ((V)((-FdLibm.Sin(ToNum(t_760)))))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), Arr(((V)(FdLibm.Sin(ToNum(t_760)))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(t_760))))));
}, 1, "", true);
PAT_46 = Lit(ref _sh[8], _ln[8], ((V)("m10foam")), ((V)("m10mesh")), ((V)("m10brush")), ((V)("m10noise")));
I3_47 = Arr(Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
CYS_49 = Lit(ref _sh[9], _ln[9], Arr(Arr(((V)(0D)), ((V)(0.95))), Arr(((V)(0.2)), ((V)(1.12))), Arr(((V)(0.45)), ((V)(1D))), Arr(((V)(0.78)), ((V)(0.76))), Arr(((V)(1D)), ((V)(0.6)))), Arr(Arr(((V)(0D)), ((V)(0.82))), Arr(((V)(0.14)), ((V)(1.5))), Arr(((V)(0.22)), ((V)(1.1))), Arr(((V)(0.5)), ((V)(0.9))), Arr(((V)(0.85)), ((V)(0.6))), Arr(((V)(0.95)), ((V)(0.74))), Arr(((V)(1D)), ((V)(0.62)))), Arr(Arr(((V)(0D)), ((V)(0.72))), Arr(((V)(0.12)), ((V)(1.55))), Arr(((V)(0.26)), ((V)(0.95))), Arr(((V)(0.45)), ((V)(1.2))), Arr(((V)(0.64)), ((V)(0.68))), Arr(((V)(0.84)), ((V)(1.08))), Arr(((V)(1D)), ((V)(0.55)))), Arr(Arr(((V)(0D)), ((V)(0.5))), Arr(((V)(0.1)), ((V)(1.75))), Arr(((V)(0.2)), ((V)(0.95))), Arr(((V)(0.36)), ((V)(0.42))), Arr(((V)(0.52)), ((V)(1.35))), Arr(((V)(0.7)), ((V)(0.62))), Arr(((V)(0.86)), ((V)(1.45))), Arr(((V)(1D)), ((V)(0.5)))), Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(0.3)), ((V)(1.04))), Arr(((V)(0.7)), ((V)(0.82))), Arr(((V)(1D)), ((V)(0.64)))));
KV_52 = Fn((V _arrowThis769, int _argc762, V P_768, V _a765, V _a766, V _a767, V[] _rest763) => {
MC[] _mc780 = _mc;
V Q_770 = default;
Q_770 = InvokeC(P_768, "filter", ref _mc780[43], Fn((V _arrowThis779, int _argc771, V p_777, V k_778, V _a775, V _a776, V[] _rest772) => {
return (!(((GtN(k_778, 0D) && SEq(GetI(p_777, 0), GetI(GetIdx(P_768, (ToNum(k_778) - 1D)), 0))) && SEq(GetI(p_777, 1), GetI(GetIdx(P_768, (ToNum(k_778) - 1D)), 1)))) ? V.True : V.False);
}, 2, "", true));
return ((V)(string.Concat("values=\"", ToStr(InvokeC(InvokeC(Q_770, "map", ref _mc780[44], Fn((V _arrowThis788, int _argc781, V p_787, V _a784, V _a785, V _a786, V[] _rest782) => {
return GetI(p_787, 1);
}, 1, "", true)), "join", ref _mc780[45], ((V)(";")))), "\" keyTimes=\"", ToStr(InvokeC(InvokeC(Q_770, "map", ref _mc780[46], Fn((V _arrowThis796, int _argc789, V p_795, V _a792, V _a793, V _a794, V[] _rest790) => {
return ((V)(H640(ToNum(GetI(p_795, 0)))));
}, 1, "", true)), "join", ref _mc780[47], ((V)(";")))), "\"")));
return default;
}, 1, "", true);
flip_53 = Fn((V _arrowThis807, int _argc797, V frames_803, V n_804, V T_805, V b0_806, V[] _rest798) => {
MC[] _mc822 = _mc;
double m_808 = 0;
m_808 = Max(1D, (ToNum(n_804) - 1D));
return InvokeC(InvokeC(frames_803, "map", ref _mc822[48], Fn((V _arrowThis819, int _argc809, V _a811, V _a812, V _a813, V _a814, V[] _rest810) => {
V last_820 = default;
V P_821 = default;
V i_816 = default;
V s_818 = default;
if (_a811.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_a811));
{ V _t815 = Get(_a811, "i");
i_816 = _t815; }
{ V _t817 = Get(_a811, "s");
s_818 = _t817; }
last_820 = (SEqN(i_816, (ToNum(n_804) - 1D)) ? V.True : V.False);
P_821 = (SEqN(i_816, 0D) ? Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)((0.5 / m_808))), ((V)(1D))), Arr(((V)((1D / m_808))), ((V)(0D))), Arr(((V)(1D)), ((V)(0D)))) : (Truthy(last_820) ? Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(((m_808 - 1D) / m_808))), ((V)(0D))), Arr(((V)(((m_808 - 0.5) / m_808))), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))) : Arr(Arr(((V)(0D)), ((V)(0D))), Arr(((V)(((ToNum(i_816) - 1D) / m_808))), ((V)(0D))), Arr(((V)(((ToNum(i_816) - 0.5) / m_808))), ((V)(1D))), Arr(((V)((ToNum(Add(i_816, ((V)(0.5)))) / m_808))), ((V)(1D))), Arr(((V)((ToNum(Add(i_816, ((V)(1D)))) / m_808))), ((V)(0D))), Arr(((V)(1D)), ((V)(0D))))));
return ((V)(string.Concat("<g opacity=\"", NumStr((Truthy(last_820) ? 1D : 0D)), "\"><animate attributeName=\"opacity\" ", ToStr(Call(KV_52, V.Undef, P_821)), " dur=\"", ToStr(T_805), "s\"", ToStr(Call(B_32, V.Undef, b0_806)), " fill=\"freeze\"/>", ToStr(s_818), "</g>")));
return default;
}, 1, "", true)), "join", ref _mc822[49], ((V)("")));
return default;
}, 4, "", true);
easeA_54 = Fn((V _arrowThis832, int _argc823, V a1_829, V n_830, V a0_831, V _a828, V[] _rest824) => {
return Call(rep_18, V.Undef, n_830, Fn((V _arrowThis840, int _argc833, V k_839, V _a836, V _a837, V _a838, V[] _rest834) => {
double t_841 = 0;
t_841 = (ToNum(Add(k_839, ((V)(1D)))) / ToNum(n_830));
return Add((a0_831 is var _t842 && Truthy(_t842) ? _t842 : ((V)(0D))), ((V)(((ToNum(a1_829) - ToNum((a0_831 is var _t843 && Truthy(_t843) ? _t843 : ((V)(0D))))) * (1D - ((1D - t_841) * (1D - t_841)))))));
return default;
}, 1, "", true));
}, 3, "", true);
mist_55 = Fn((V _arrowThis856, int _argc844, V C_850, V x_851, V y_852, V z_853, V[] _rest845) => {
MC[] _mc858 = _mc;
IC[] _ic859 = _ic;
V q_857 = default;
V n_854 = default;
V sz_855 = default;
n_854 = (_argc844 > 4 ? _rest845[0] : V.Undef);
sz_855 = (_argc844 > 5 ? _rest845[1] : V.Undef);
q_857 = InvokeC(C_850, "p", ref _mc858[50], x_851, y_852, z_853);
return ((V)(JsStrBuf.Begin().S(string.Concat("<g transform=\"translate(", ToStr(Call(P2_19, V.Undef, q_857)), ") scale(", NumStr(H640((ToNum(GetC(C_850, "k", ref _ic859[98])) * ToNum((sz_855 is var _t860 && Truthy(_t860) ? _t860 : ((V)(1D))))))), ")\" >")).V(InvokeC(Call(rep_18, V.Undef, (n_854 is var _t861 && Truthy(_t861) ? _t861 : ((V)(4D))), Fn((V _arrowThis869, int _argc862, V i_868, V _a865, V _a866, V _a867, V[] _rest863) => {
double d_870 = 0;
double b_871 = 0;
double dx_872 = 0;
d_870 = (2.6 + (ToNum(i_868) * 0.4));
b_871 = (((-ToNum(i_868)) * d_870) / ToNum((n_854 is var _t873 && Truthy(_t873) ? _t873 : ((V)(4D)))));
dx_872 = ((NumTruthy((ToNum(i_868) % 2D)) ? 1D : (-1D)) * (3D + (ToNum(i_868) * 2D)));
return ((V)(string.Concat("<ellipse rx=\"7.5\" ry=\"4\" fill=\"url(#m10mst)\" opacity=\"0\">", ToStr(Call(an_33, V.Undef, ((V)("opacity")), ((V)("0;0.5;0")), ((V)(d_870)), ((V)(b_871)))), "<animateTransform attributeName=\"transform\" type=\"translate\" values=\"", NumStr((dx_872 * 0.3)), " 0;", NumStr(dx_872), " -16\" dur=\"", NumStr(d_870), "s\"", ToStr(Call(B_32, V.Undef, ((V)(b_871)))), " repeatCount=\"indefinite\"/></ellipse>")));
return default;
}, 1, "", true)), "join", ref _mc858[51], ((V)("")))).S("</g>").End()));
return default;
}, 6, "", true);
CANS_56 = Arr(Arr(((V)("#d8322f")), ((V)("#ffffff"))), Arr(((V)("#e6ebee")), ((V)("#d8322f"))), Arr(((V)("#2f9d4a")), ((V)("#f6e24a"))), Arr(((V)("#f08a24")), ((V)("#ffffff"))), Arr(((V)("#2b5fc4")), ((V)("#ffffff"))), Arr(((V)("#7a2a8f")), ((V)("#f5c542"))));
canTop_57 = Fn((V _arrowThis881, int _argc874, V cr_880, V _a877, V _a878, V _a879, V[] _rest875) => {
return ((V)(string.Concat("<circle r=\"", NumStr(H214(ToNum(cr_880))), "\" fill=\"#c3c9cd\"/><circle r=\"", NumStr(H214((ToNum(cr_880) * 0.84))), "\" fill=\"#d9dee1\" stroke=\"#8d949a\" stroke-width=\"0.28\"/><circle r=\"", NumStr(H214((ToNum(cr_880) * 0.62))), "\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.6\" stroke-width=\"0.2\"/><path d=\"M", NumStr(H214(((-ToNum(cr_880)) * 0.3))), " ", NumStr(H214(((-ToNum(cr_880)) * 0.55))), "h", NumStr(H214((ToNum(cr_880) * 0.6))), "v", NumStr(H214((ToNum(cr_880) * 0.5))), "a", NumStr(H214((ToNum(cr_880) * 0.3))), " ", NumStr(H214((ToNum(cr_880) * 0.3))), " 0 0 1 ", NumStr(H214(((-ToNum(cr_880)) * 0.6))), " 0z\" fill=\"#a9b0b5\" stroke=\"#7d848a\" stroke-width=\"0.2\"/><ellipse cx=\"", NumStr(H214((ToNum(cr_880) * 0.2))), "\" cy=\"", NumStr(H214((ToNum(cr_880) * 0.35))), "\" rx=\"", NumStr(H214((ToNum(cr_880) * 0.26))), "\" ry=\"", NumStr(H214((ToNum(cr_880) * 0.15))), "\" fill=\"#5a6066\"/>")));
}, 1, "", true);
PUFF_59 = ((V)("<circle cx=\"-1\" cy=\"0.3\" r=\"1.25\" fill=\"#fff8e4\"/><circle cx=\"0.9\" cy=\"0.1\" r=\"1.15\" fill=\"#fffaf0\"/><circle cx=\"0\" cy=\"-0.9\" r=\"1.1\" fill=\"#fff4d6\"/><circle cx=\"0.25\" cy=\"0.95\" r=\"0.85\" fill=\"#efd696\"/><circle cx=\"-0.55\" cy=\"-1.15\" r=\"0.42\" fill=\"#ffffff\"/><path d=\"M-1.7 0.7q1.7 1 3.4 0\" stroke=\"#c99a48\" stroke-width=\"0.32\" fill=\"none\" opacity=\"0.7\"/>"));
puffAt_60 = Fn((V _arrowThis892, int _argc882, V C_888, V q_889, V s_890, V rot_891, V[] _rest883) => {
MC[] _mc894 = _mc;
IC[] _ic896 = _ic;
V c_893 = default;
c_893 = InvokeC(C_888, "P", ref _mc894[52], q_889);
return ((V)(string.Concat("<g transform=\"translate(", ToStr(Call(P2_19, V.Undef, c_893)), ") rotate(", NumStr(H214(ToNum((rot_891 is var _t895 && Truthy(_t895) ? _t895 : ((V)(0D)))))), ") scale(", NumStr(H640((ToNum(GetC(C_888, "k", ref _ic896[99])) * ToNum((s_890 is var _t897 && Truthy(_t897) ? _t897 : ((V)(1D))))))), ")\">", ToStr(PUFF_59), "</g>")));
return default;
}, 4, "", true);
SetC(N_14, "cool10", Fn((V _arrowThis905, int _argc898, V S_904, V _a901, V _a902, V _a903, V[] _rest899) => {
IC[] _ic1066 = _ic;
V open_906 = default;
V FO_907 = default;
double W_908 = 0;
double Dd_909 = 0;
double H_910 = 0;
double LH_911 = 0;
double T_912 = 0;
V D_913 = default;
V bandF_914 = default;
V bodyF_915 = default;
V bodyR_916 = default;
V lidTop_917 = default;
V lidU_918 = default;
V lidE_919 = default;
V lidAt_920 = default;
open_906 = Call(isPlay_31, V.Undef, S_904);
FO_907 = ((V)("#f3f1ea"));
W_908 = 60D;
Dd_909 = 38D;
H_910 = 32D;
LH_911 = 6.5;
T_912 = 3.2;
D_913 = Lit(ref _sh[10], _ln[10], ((V)(66D)), ((V)(46D)), Fn((V _arrowThis927, int _argc921, V _a923, V _a924, V _a925, V _a926, V[] _rest922) => {
return Arr();
}, 0, "build", true));
bandF_914 = Fn((V _arrowThis935, int _argc928, V W_934, V _a931, V _a932, V _a933, V[] _rest929) => {
return ((V)(string.Concat("<path d=\"M2 4.3H", NumStr((ToNum(W_934) - 2D)), "\" stroke=\"#000000\" stroke-opacity=\"0.1\" stroke-width=\"0.6\"/><path d=\"M2 4.9H", NumStr((ToNum(W_934) - 2D)), "\" stroke=\"#ffffff\" stroke-opacity=\"0.85\" stroke-width=\"0.4\"/><path d=\"M1.5 28.7H", NumStr((ToNum(W_934) - 1.5)), "\" stroke=\"#000000\" stroke-opacity=\"0.1\" stroke-width=\"0.6\"/><path d=\"M1.5 29.3H", NumStr((ToNum(W_934) - 1.5)), "\" stroke=\"#ffffff\" stroke-opacity=\"0.7\" stroke-width=\"0.35\"/>")));
}, 1, "", true);
bodyF_915 = ((V)(JsStrBuf.Begin().V(Call(bandF_914, V.Undef, ((V)(W_908)))).S(string.Concat("<g transform=\"translate(30 16.5)\"><ellipse rx=\"11.5\" ry=\"5.2\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.09\" stroke-width=\"0.7\"/><ellipse rx=\"11.5\" ry=\"5.2\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.8\" stroke-width=\"0.4\" transform=\"translate(-0.35 -0.35)\"/><text y=\"1.5\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"4.2\" fill=\"#2f6fb0\" fill-opacity=\"0.78\" letter-spacing=\"0.3\">COOL\u00b7PAK</text></g><path d=\"M45 21.5l3.4 1.6M47 20.6l1.2 2.6\" stroke=\"#8a7f66\" stroke-opacity=\"0.28\" stroke-width=\"0.35\"/>")).End()));
bodyR_916 = ((V)(JsStrBuf.Begin().V(Call(bandF_914, V.Undef, ((V)(Dd_909)))).S(string.Concat("<rect x=\"11\" y=\"7\" width=\"16\" height=\"4.6\" rx=\"2.3\" fill=\"#000000\" fill-opacity=\"0.14\"/><rect x=\"11\" y=\"7\" width=\"16\" height=\"2\" rx=\"1\" fill=\"#000000\" fill-opacity=\"0.12\"/><path d=\"M11.8 11.4H26.2\" stroke=\"#ffffff\" stroke-opacity=\"0.85\" stroke-width=\"0.4\"/>", "")).End()));
lidTop_917 = ((V)(string.Concat("<rect x=\"7\" y=\"6\" width=\"48\" height=\"28\" rx=\"3\" fill=\"#000000\" fill-opacity=\"0.03\" stroke=\"#000000\" stroke-opacity=\"0.09\" stroke-width=\"0.8\"/><rect x=\"7.5\" y=\"6.5\" width=\"47\" height=\"27\" rx=\"2.6\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.85\" stroke-width=\"0.45\"/><text x=\"31\" y=\"22\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"3.4\" fill=\"#000000\" fill-opacity=\"0.07\" letter-spacing=\"1\">KEEP COLD</text>")));
lidU_918 = ((V)(string.Concat("<rect x=\"3.6\" y=\"3.6\" width=\"54.8\" height=\"32.8\" rx=\"2.4\" fill=\"#000000\" fill-opacity=\"0.07\"/><rect x=\"4\" y=\"4\" width=\"54\" height=\"32\" rx=\"2.2\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.7\" stroke-width=\"0.4\"/><rect x=\"9\" y=\"9\" width=\"44\" height=\"22\" rx=\"2\" fill=\"#000000\" fill-opacity=\"0.04\"/>", "")));
lidE_919 = Fn((V _arrowThis943, int _argc936, V W_942, V _a939, V _a940, V _a941, V[] _rest937) => {
return ((V)(string.Concat("<path d=\"M0.5 3.5H", NumStr((ToNum(W_942) - 0.5)), "\" stroke=\"#000000\" stroke-opacity=\"0.13\" stroke-width=\"0.5\"/>")));
}, 1, "", true);
lidAt_920 = Fn((V _arrowThis952, int _argc944, V C_950, V th_951, V _a948, V _a949, V[] _rest945) => {
double t_953 = 0;
V ey_954 = default;
V ez_955 = default;
V hinge_956 = default;
t_953 = ((ToNum(th_951) * PI_15) / 180D);
ey_954 = Arr(((V)(0D)), ((V)(FdLibm.Cos(t_953))), ((V)((-FdLibm.Sin(t_953)))));
ez_955 = Arr(((V)(0D)), ((V)(FdLibm.Sin(t_953))), ((V)(FdLibm.Cos(t_953))));
hinge_956 = Arr(((V)(0D)), ((V)(H_910)), ((V)((((-Dd_909) / 2D) - 1D))));
return Call(box3_48, V.Undef, C_950, Lit(ref _sh[12], _ln[12], Call(add_20, V.Undef, hinge_956, Call(mul_22, V.Undef, ez_955, ((V)(((Dd_909 / 2D) + 1D))))), Arr(Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ey_954, ez_955), ((V)((W_908 + 2D))), ((V)(LH_911)), ((V)((Dd_909 + 2D))), ((V)(4.6)), FO_907, ((V)("foam")), Lit(ref _sh[11], _ln[11], lidTop_917, lidU_918, Call(lidE_919, V.Undef, ((V)((W_908 + 2D)))), Call(lidE_919, V.Undef, ((V)((Dd_909 + 2D))))), ((V)(0.4)), ((V)(0.55))));
return default;
}, 2, "", true);
SetC(D_913, "fx", Fn((V _arrowThis964, int _argc957, V ctx_963, V _a960, V _a961, V _a962, V[] _rest958) => {
MC[] _mc988 = _mc;
V C_965 = default;
V s_966 = default;
V body_967 = default;
V ANG_968 = default;
V bk_969 = default;
V fr_970 = default;
double x0_971 = 0;
double z0_972 = 0;
double IW_973 = 0;
double ID_974 = 0;
double IY_975 = 0;
V IN_976 = default;
V R_977 = default;
V its_978 = default;
V pack_979 = default;
C_965 = Call(cam_39, V.Undef, ctx_963);
s_966 = Call(shadow_44, V.Undef, C_965, ((V)(1D)), ((V)(3D)), ((V)(40D)), ((V)(26D)), ((V)(0.85)));
body_967 = Fn((V _arrowThis987, int _argc980, V o_986, V _a983, V _a984, V _a985, V[] _rest981) => {
return Call(box3_48, V.Undef, C_965, Object_assign(Lit(ref _sh[14], _ln[14], Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)(W_908)), ((V)(H_910)), ((V)(Dd_909)), ((V)(4D)), FO_907, ((V)("foam")), Lit(ref _sh[13], _ln[13], bodyF_915, bodyR_916), ((V)(0.45)), ((V)(0.55))), o_986));
}, 1, "", true);
if (!(Truthy(open_906))) {
return Lit(ref _sh[15], _ln[15], DEF10_37, ((V)(JsStrBuf.Begin().V(Add(s_966, Call(body_967, V.Undef))).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_965, Arr(((V)(((-W_908) / 2D))), ((V)(H_910)), ((V)((Dd_909 / 2D)))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect x=\"2\" y=\"-0.2\" width=\"", NumStr((W_908 - 4D)), "\" height=\"1.4\" fill=\"#000000\" opacity=\"0.12\"/></g>")).V(Call(lidAt_920, V.Undef, C_965, ((V)(0D)))).End())), InvokeC(C_965, "bb", ref _mc988[53], ((V)(4D))));
}
ANG_968 = Call(easeA_54, V.Undef, ((V)(106D)), ((V)(11D)));
bk_969 = Arr();
fr_970 = Arr();
InvokeC(ANG_968, "forEach", ref _mc988[55], Fn((V _arrowThis997, int _argc989, V a_995, V i_996, V _a993, V _a994, V[] _rest990) => {
MC[] _mc998 = _mc;
return PushC((GeN(a_995, 72D) ? bk_969 : fr_970), ref _mc998[54], Lit(ref _sh[16], _ln[16], i_996, Call(lidAt_920, V.Undef, C_965, a_995)));
}, 2, "", true));
s_966 = Add(s_966, Call(flip_53, V.Undef, bk_969, GetLen(ANG_968), ((V)(0.85))));
x0_971 = (((-W_908) / 2D) + T_912);
z0_972 = (((-Dd_909) / 2D) + T_912);
IW_973 = (W_908 - (2D * T_912));
ID_974 = (Dd_909 - (2D * T_912));
IY_975 = 19.5;
IN_976 = ((V)("#ebe8df"));
s_966 = ((V)(JsStrBuf.Begin().V(s_966).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_965, Arr(((V)(x0_971)), ((V)(H_910)), ((V)(z0_972))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", NumStr(IW_973), "\" height=\"", NumStr((H_910 - 2D)), "\" fill=\"", ToStr(Call(shade_12, V.Undef, IN_976, Call(lit_40, V.Undef, C_965, Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))))), "\"/><rect width=\"", NumStr(IW_973), "\" height=\"", NumStr((H_910 - 2D)), "\" fill=\"url(#m10foam)\"/><rect width=\"", NumStr(IW_973), "\" height=\"", NumStr((H_910 - 2D)), "\" fill=\"url(#m10in)\"/></g>")).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_965, Arr(((V)(x0_971)), ((V)(H_910)), ((V)(z0_972))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", NumStr(ID_974), "\" height=\"", NumStr((H_910 - 2D)), "\" fill=\"", ToStr(Call(shade_12, V.Undef, IN_976, ((V)((ToNum(Call(lit_40, V.Undef, C_965, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))))) * 0.92))))), "\"/><rect width=\"", NumStr(ID_974), "\" height=\"", NumStr((H_910 - 2D)), "\" fill=\"url(#m10foam)\"/><rect width=\"", NumStr(ID_974), "\" height=\"", NumStr((H_910 - 2D)), "\" fill=\"url(#m10in)\"/></g>")).End()));
R_977 = Call(rng_30, V.Undef, ((V)("cool10")));
its_978 = Arr();
s_966 = ((V)(JsStrBuf.Begin().V(s_966).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_965, Arr(((V)(x0_971)), ((V)(IY_975)), ((V)(z0_972))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><rect width=\"", NumStr(IW_973), "\" height=\"", NumStr(ID_974), "\" fill=\"#d6ebf2\"/><rect width=\"", NumStr(IW_973), "\" height=\"", NumStr(ID_974), "\" fill=\"url(#m10t)\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(26D)), Fn((V _arrowThis1005, int _argc999, V _a1001, V _a1002, V _a1003, V _a1004, V[] _rest1000) => {
return ((V)(string.Concat("<circle cx=\"", NumStr(H214((ToNum(Call(R_977, V.Undef)) * IW_973))), "\" cy=\"", NumStr(H214((ToNum(Call(R_977, V.Undef)) * ID_974))), "\" r=\"", NumStr(H214((0.8 + (ToNum(Call(R_977, V.Undef)) * 1.6)))), "\" fill=\"#ffffff\" opacity=\"", NumStr(H640((0.35 + (ToNum(Call(R_977, V.Undef)) * 0.4)))), "\"/>")));
}, 0, "", true)), "join", ref _mc988[56], ((V)("")))).S("</g>").End()));
Call(rep_18, V.Undef, ((V)(18D)), Fn((V _arrowThis1013, int _argc1006, V i_1012, V _a1009, V _a1010, V _a1011, V[] _rest1007) => {
MC[] _mc1017 = _mc;
double x_1014 = 0;
double z_1015 = 0;
double sz_1016 = 0;
x_1014 = ((x0_971 + 3D) + (ToNum(Call(R_977, V.Undef)) * (IW_973 - 6D)));
z_1015 = ((z0_972 + 3D) + (ToNum(Call(R_977, V.Undef)) * (ID_974 - 6D)));
sz_1016 = (3.4 + (ToNum(Call(R_977, V.Undef)) * 2.4));
PushC(its_978, ref _mc1017[57], Lit(ref _sh[18], _ln[18], ((V)((z_1015 + (x_1014 * 0.02)))), Call(box3_48, V.Undef, C_965, Lit(ref _sh[17], _ln[17], Arr(((V)(x_1014)), ((V)(((IY_975 - 1.2) + (ToNum(Call(R_977, V.Undef)) * 1.4)))), ((V)(z_1015))), Call(yawA_45, V.Undef, ((V)((ToNum(Call(R_977, V.Undef)) * PI_15)))), ((V)(sz_1016)), ((V)((sz_1016 * 0.8))), ((V)((sz_1016 * 0.9))), ((V)(0.8)), ((V)("#e6f5fb")), ((V)(0.8)), ((V)(0.92)), ((V)("#8fb7c8")), ((V)(0.3)), ((V)(0.8)), ((V)(0.7))))));
return default;
}, 1, "", true));
InvokeC(Arr(Arr(((V)((-17D))), ((V)((-9D))), ((V)(0D))), Arr(((V)((-7.5))), ((V)((-10D))), ((V)(1D))), Arr(((V)((-19D))), ((V)(3D)), ((V)(2D))), Arr(((V)(4D)), ((V)((-9.5))), ((V)(3D)))), "forEach", ref _mc988[59], Fn((V _arrowThis1031, int _argc1018, V _a1020, V _a1021, V _a1022, V _a1023, V[] _rest1019) => {
MC[] _mc1032 = _mc;
V x_1026 = default;
V z_1028 = default;
V ci_1030 = default;
{ V _t1024 = ListOf(_a1020);
{ V _t1025 = GetIdx(_t1024, 0D);
x_1026 = _t1025; }
{ V _t1027 = GetIdx(_t1024, 1D);
z_1028 = _t1027; }
{ V _t1029 = GetIdx(_t1024, 2D);
ci_1030 = _t1029; }
}
return PushC(its_978, ref _mc1032[58], Lit(ref _sh[19], _ln[19], z_1028, Call(can3_58, V.Undef, C_965, x_1026, ((V)((IY_975 - 6D))), z_1028, ((V)(3.2)), ((V)(12.5)), ci_1030)));
}, 1, "", true));
pack_979 = Fn((V _arrowThis1044, int _argc1033, V x_1039, V y_1040, V z_1041, V yw_1042, V[] _rest1034) => {
Tup A_1045 = default;
V ax_1046 = default;
V tl_1043 = default;
tl_1043 = (_argc1033 > 4 ? _rest1034[0] : V.Undef);
A_1045 = CallT(yawA_45, V.Undef, yw_1042);
ax_1046 = Arr(A_1045.Get(0), Call(add_20, V.Undef, Call(mul_22, V.Undef, A_1045.Get(1), ((V)(FdLibm.Cos(ToNum(tl_1043))))), Call(mul_22, V.Undef, A_1045.Get(2), ((V)(FdLibm.Sin(ToNum(tl_1043)))))), Call(sub_21, V.Undef, Call(mul_22, V.Undef, A_1045.Get(2), ((V)(FdLibm.Cos(ToNum(tl_1043))))), Call(mul_22, V.Undef, A_1045.Get(1), ((V)(FdLibm.Sin(ToNum(tl_1043)))))));
return Call(box3_48, V.Undef, C_965, Lit(ref _sh[21], _ln[21], Arr(x_1039, y_1040, z_1041), ax_1046, ((V)(17D)), ((V)(3.4)), ((V)(11D)), ((V)(2.4)), ((V)("#2470d0")), ((V)(0.85)), Lit(ref _sh[20], _ln[20], ((V)(string.Concat("<text x=\"8.5\" y=\"6.4\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"2.6\" fill=\"#ffffff\" fill-opacity=\"0.92\">ICE PACK</text><text x=\"8.5\" y=\"8.6\" text-anchor=\"middle\" font-family=\"Arial\" font-size=\"1.4\" fill=\"#cfe4ff\">reusable gel</text>")))), ((V)(0.35))));
return default;
}, 5, "", true);
InvokeC(its_978, "push", ref _mc988[60], Lit(ref _sh[22], _ln[22], ((V)((-6D))), Call(pack_979, V.Undef, ((V)(14D)), ((V)((IY_975 - 0.6))), ((V)((-7D))), ((V)(0.25)), ((V)(0.18)))), Lit(ref _sh[23], _ln[23], ((V)(7D)), Call(pack_979, V.Undef, ((V)(9D)), ((V)((IY_975 - 0.2))), ((V)(7D)), ((V)((-0.35))), ((V)((-0.12))))));
InvokeC(InvokeC(its_978, "sort", ref _mc988[61], Fn((V _arrowThis1064, int _argc1056, V a_1062, V b_1063, V _a1060, V _a1061, V[] _rest1057) => {
IC[] _ic1065 = _ic;
return ((V)((ToNum(GetC(a_1062, "z", ref _ic1065[101])) - ToNum(GetC(b_1063, "z", ref _ic1065[102])))));
}, 2, "", true)), "forEach", ref _mc988[62], Fn((V _arrowThis1054, int _argc1047, V q_1053, V _a1050, V _a1051, V _a1052, V[] _rest1048) => {
IC[] _ic1055 = _ic;
return (s_966 = Add(s_966, GetC(q_1053, "s", ref _ic1055[100])));
}, 1, "", true));
s_966 = Add(s_966, Call(mist_55, V.Undef, C_965, ((V)(0D)), ((V)((IY_975 + 4D))), ((V)(0D)), ((V)(4D)), ((V)(1.2))));
s_966 = Add(s_966, Add(Call(body_967, V.Undef, Lit(ref _sh[25], _ln[25], Lit(ref _sh[24], _ln[24], ((V)(T_912))))), Call(flip_53, V.Undef, fr_970, GetLen(ANG_968), ((V)(0.85)))));
return Lit(ref _sh[26], _ln[26], DEF10_37, s_966, InvokeC(C_965, "bb", ref _mc988[63], ((V)(8D))));
return default;
}, 1, "", true), ref _ic1066[103]);
return D_913;
return default;
}, 1, "", true), ref _ic429[104]);
SetC(N_14, "mfr10", Fn((V _arrowThis1074, int _argc1067, V S_1073, V _a1070, V _a1071, V _a1072, V[] _rest1068) => {
MC[] _mc1105 = _mc;
IC[] _ic1211 = _ic;
V open_1075 = default;
V BC_1076 = default;
double W_1077 = 0;
double Dd_1078 = 0;
double H_1079 = 0;
double FT_1080 = 0;
double DT_1081 = 0;
double Z0_1082 = 0;
double ZF_1083 = 0;
double ID_1084 = 0;
V D_1085 = default;
V doorF_1086 = default;
V sideR_1087 = default;
V liner_1088 = default;
V doorAt_1089 = default;
open_1075 = Call(isPlay_31, V.Undef, S_1073);
BC_1076 = ((V)("#cfe8db"));
W_1077 = 34D;
Dd_1078 = 28D;
H_1079 = 40D;
FT_1080 = 1.6;
DT_1081 = 3D;
Z0_1082 = (-15D);
ZF_1083 = 13D;
ID_1084 = 2.6;
D_1085 = Lit(ref _sh[27], _ln[27], ((V)(40D)), ((V)(40D)), Fn((V _arrowThis1096, int _argc1090, V _a1092, V _a1093, V _a1094, V _a1095, V[] _rest1091) => {
return Arr();
}, 0, "build", true));
doorF_1086 = ((V)(string.Concat(string.Concat("<rect x=\"0.7\" y=\"0.7\" width=\"", NumStr((W_1077 - 1.4)), "\" height=\"", NumStr((H_1079 - 1.4)), "\" rx=\"1.6\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.07\" stroke-width=\"0.5\"/><rect x=\"8\" y=\"2.4\" width=\"18\" height=\"2.8\" rx=\"1.4\" fill=\"#000000\" fill-opacity=\"0.24\"/><rect x=\"8\" y=\"2.4\" width=\"18\" height=\"1.2\" rx=\"0.6\" fill=\"#000000\" fill-opacity=\"0.2\"/><path d=\"M8.6 5H25.4\" stroke=\"#ffffff\" stroke-opacity=\"0.75\" stroke-width=\"0.4\"/>"), string.Concat("<rect x=\"20.5\" y=\"8.5\" width=\"9.5\" height=\"5.2\" rx=\"1.1\" fill=\"#12161a\" stroke=\"#6f8a80\" stroke-width=\"0.3\"/><text x=\"25.25\" y=\"12.35\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"3.3\" fill=\"#7fd6ff\">4\u00b0C</text><rect x=\"20.5\" y=\"8.5\" width=\"9.5\" height=\"2.2\" rx=\"1\" fill=\"#ffffff\" opacity=\"0.08\"/>"), string.Concat("<text x=\"17\" y=\"36.4\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"2.9\" fill=\"#5d8475\" letter-spacing=\"0.7\">chill\u00b76</text>"))));
sideR_1087 = ((V)(JsStrBuf.Begin().V(InvokeC(Call(rep_18, V.Undef, ((V)(7D)), Fn((V _arrowThis1104, int _argc1097, V i_1103, V _a1100, V _a1101, V _a1102, V[] _rest1098) => {
return ((V)(string.Concat("<rect x=\"", NumStr(H214((16D + (ToNum(i_1103) * 1.6)))), "\" y=\"30\" width=\"0.75\" height=\"6.5\" rx=\"0.37\" fill=\"#000000\" fill-opacity=\"0.3\"/>")));
}, 1, "", true)), "join", ref _mc1105[64], ((V)("")))).S(string.Concat("<path d=\"M1 0.6H", NumStr((Dd_1078 - 1D)), "\" stroke=\"#ffffff\" stroke-opacity=\"0.4\" stroke-width=\"0.4\"/>")).End()));
liner_1088 = ((V)(string.Concat(string.Concat("<rect x=\"2\" y=\"2\" width=\"", NumStr((W_1077 - 4D)), "\" height=\"", NumStr((H_1079 - 4D)), "\" rx=\"2\" fill=\"#eef4f2\"/><rect x=\"2\" y=\"2\" width=\"", NumStr((W_1077 - 4D)), "\" height=\"", NumStr((H_1079 - 4D)), "\" rx=\"2\" fill=\"none\" stroke=\"#9aaba5\" stroke-width=\"1.2\"/><rect x=\"5\" y=\"5\" width=\"", NumStr((W_1077 - 10D)), "\" height=\"", NumStr((H_1079 - 10D)), "\" rx=\"1.6\" fill=\"#000000\" fill-opacity=\"0.05\"/>"), string.Concat("<rect x=\"6\" y=\"28\" width=\"", NumStr((W_1077 - 12D)), "\" height=\"5\" rx=\"1\" fill=\"#dfe8e5\" stroke=\"#b5c2bd\" stroke-width=\"0.4\"/><rect x=\"14\" y=\"19.5\" width=\"6.4\" height=\"11\" rx=\"1.2\" fill=\"#2f9d4a\"/><rect x=\"14\" y=\"19.5\" width=\"6.4\" height=\"1.4\" rx=\"0.6\" fill=\"#c9ced2\"/><rect x=\"15\" y=\"21\" width=\"1.2\" height=\"9\" fill=\"#ffffff\" opacity=\"0.35\"/><rect x=\"6\" y=\"28\" width=\"", NumStr((W_1077 - 12D)), "\" height=\"1.2\" fill=\"#ffffff\" opacity=\"0.5\"/>"))));
doorAt_1089 = Fn((V _arrowThis1114, int _argc1106, V C_1112, V th_1113, V _a1110, V _a1111, V[] _rest1107) => {
double t_1115 = 0;
V ex_1116 = default;
V ez_1117 = default;
t_1115 = ((ToNum(th_1113) * PI_15) / 180D);
ex_1116 = Arr(((V)(FdLibm.Cos(t_1115))), ((V)(0D)), ((V)(FdLibm.Sin(t_1115))));
ez_1117 = Arr(((V)((-FdLibm.Sin(t_1115)))), ((V)(0D)), ((V)(FdLibm.Cos(t_1115))));
return Call(box3_48, V.Undef, C_1112, Lit(ref _sh[29], _ln[29], Call(add_20, V.Undef, Arr(((V)(((-W_1077) / 2D))), ((V)(FT_1080)), ((V)(ZF_1083))), Call(add_20, V.Undef, Call(mul_22, V.Undef, ex_1116, ((V)((W_1077 / 2D)))), Call(mul_22, V.Undef, ez_1117, ((V)((DT_1081 / 2D)))))), Arr(ex_1116, Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ez_1117), ((V)(W_1077)), ((V)(H_1079)), ((V)(DT_1081)), ((V)(1.2)), Call(shade_12, V.Undef, BC_1076, ((V)(1.04))), ((V)(0.55)), Lit(ref _sh[28], _ln[28], doorF_1086, liner_1088), ((V)(0.45))));
return default;
}, 2, "", true);
SetC(D_1085, "fx", Fn((V _arrowThis1125, int _argc1118, V ctx_1124, V _a1121, V _a1122, V _a1123, V[] _rest1119) => {
MC[] _mc1151 = _mc;
V C_1126 = default;
V s_1127 = default;
V body_1128 = default;
double xi_1129 = 0;
double yb_1130 = 0;
double yt_1131 = 0;
double zi_1132 = 0;
double IW_1133 = 0;
double IH_1134 = 0;
double IDp_1135 = 0;
V IN_1136 = default;
double SY_1137 = 0;
V ANG_1138 = default;
C_1126 = Call(cam_39, V.Undef, ctx_1124);
s_1127 = Call(shadow_44, V.Undef, C_1126, ((V)(0D)), ((V)(1D)), ((V)(24D)), ((V)(22D)), ((V)(0.85)));
InvokeC(Arr(Arr(((V)((-13D))), ((V)((-11D)))), Arr(((V)(13D)), ((V)((-11D)))), Arr(((V)((-13D))), ((V)(13D))), Arr(((V)(13D)), ((V)(13D)))), "forEach", ref _mc1151[65], Fn((V _arrowThis1150, int _argc1139, V _a1141, V _a1142, V _a1143, V _a1144, V[] _rest1140) => {
V x_1147 = default;
V z_1149 = default;
{ V _t1145 = ListOf(_a1141);
{ V _t1146 = GetIdx(_t1145, 0D);
x_1147 = _t1146; }
{ V _t1148 = GetIdx(_t1145, 1D);
z_1149 = _t1148; }
}
return (s_1127 = Add(s_1127, Call(cyl3_50, V.Undef, C_1126, Arr(x_1147, ((V)(0D)), z_1149), Arr(x_1147, ((V)(FT_1080)), z_1149), ((V)(1.6)), ((V)("#2c2e31")), Lit(ref _sh[30], _ln[30], ((V)("matte")), ((V)(0.3))))));
}, 1, "", true));
body_1128 = Fn((V _arrowThis1159, int _argc1152, V o_1158, V _a1155, V _a1156, V _a1157, V[] _rest1153) => {
return Call(box3_48, V.Undef, C_1126, Object_assign(Lit(ref _sh[32], _ln[32], Arr(((V)(0D)), ((V)(FT_1080)), ((V)(((Z0_1082 + ZF_1083) / 2D)))), ((V)(W_1077)), ((V)(H_1079)), ((V)((ZF_1083 - Z0_1082))), ((V)(3.2)), BC_1076, ((V)(0.3)), Lit(ref _sh[31], _ln[31], sideR_1087), ((V)(0.45))), o_1158));
}, 1, "", true);
if (!(Truthy(open_1075))) {
return Lit(ref _sh[33], _ln[33], DEF10_37, Add(Add(s_1127, Call(body_1128, V.Undef)), Call(doorAt_1089, V.Undef, C_1126, ((V)(0D)))), InvokeC(C_1126, "bb", ref _mc1151[66], ((V)(4D))));
}
xi_1129 = (((-W_1077) / 2D) + ID_1084);
yb_1130 = (FT_1080 + ID_1084);
yt_1131 = ((FT_1080 + H_1079) - ID_1084);
zi_1132 = (Z0_1082 + ID_1084);
IW_1133 = (W_1077 - (2D * ID_1084));
IH_1134 = (yt_1131 - yb_1130);
IDp_1135 = (ZF_1083 - zi_1132);
IN_1136 = ((V)("#eef4f6"));
SY_1137 = (FT_1080 + 19.5);
s_1127 = ((V)(JsStrBuf.Begin().V(s_1127).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_1126, Arr(((V)(xi_1129)), ((V)(yt_1131)), ((V)(zi_1132))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", NumStr(IW_1133), "\" height=\"", NumStr(IH_1134), "\" fill=\"", ToStr(Call(shade_12, V.Undef, IN_1136, Call(lit_40, V.Undef, C_1126, Arr(((V)(0D)), ((V)(0D)), ((V)(1D)))))), "\"/><rect width=\"", NumStr(IW_1133), "\" height=\"", NumStr(IH_1134), "\" fill=\"url(#m10in)\" opacity=\"0.6\"/><rect x=\"2\" y=\"0.8\" width=\"", NumStr((IW_1133 - 4D)), "\" height=\"1\" rx=\"0.5\" fill=\"#bfeaff\"/>")).S(string.Concat("<g transform=\"translate(", NumStr((IW_1133 / 2D)), " ", NumStr((IH_1134 * 0.3)), ")\"><circle r=\"5.2\" fill=\"#dfe6e9\" stroke=\"#a9b4b9\" stroke-width=\"0.5\"/><g>", ToStr(Call(at_34, V.Undef, ((V)("rotate")), ((V)("0;360")), ((V)(0.6)))), ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis1167, int _argc1160, V i_1166, V _a1163, V _a1164, V _a1165, V[] _rest1161) => {
return ((V)(string.Concat("<path d=\"M0 0Q2 -1.6 1.2 -4.4L-0.6 -4.2Q0.4 -2 0 0Z\" fill=\"#8f9aa0\" transform=\"rotate(", NumStr((ToNum(i_1166) * 72D)), ")\"/>")));
}, 1, "", true)), "join", ref _mc1151[67], ((V)("")))), "</g><circle r=\"1.1\" fill=\"#6f7a80\"/>", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis1175, int _argc1168, V i_1174, V _a1171, V _a1172, V _a1173, V[] _rest1169) => {
return ((V)(string.Concat("<circle r=\"", NumStr(H214((1.9 + (ToNum(i_1174) * 1.3)))), "\" fill=\"none\" stroke=\"#7d888e\" stroke-width=\"0.35\"/>")));
}, 1, "", true)), "join", ref _mc1151[68], ((V)("")))), "</g></g>")).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_1126, Arr(((V)(xi_1129)), ((V)(yt_1131)), ((V)(zi_1132))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", NumStr(IDp_1135), "\" height=\"", NumStr(IH_1134), "\" fill=\"", ToStr(Call(shade_12, V.Undef, IN_1136, ((V)((ToNum(Call(lit_40, V.Undef, C_1126, Arr(((V)(1D)), ((V)(0D)), ((V)(0D))))) * 0.94))))), "\"/><rect width=\"", NumStr(IDp_1135), "\" height=\"", NumStr(IH_1134), "\" fill=\"url(#m10in)\" opacity=\"0.6\"/><path d=\"M0 ", NumStr(H214((yt_1131 - SY_1137))), "H", NumStr(IDp_1135), "\" stroke=\"#b9c6cc\" stroke-width=\"0.8\"/></g>")).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_1126, Arr(((V)(xi_1129)), ((V)(yb_1130)), ((V)(zi_1132))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\"><rect width=\"", NumStr(IW_1133), "\" height=\"", NumStr(IDp_1135), "\" fill=\"", ToStr(Call(shade_12, V.Undef, IN_1136, ((V)((ToNum(Call(lit_40, V.Undef, C_1126, Arr(((V)(0D)), ((V)(1D)), ((V)(0D))))) * 0.9))))), "\"/><rect width=\"", NumStr(IW_1133), "\" height=\"", NumStr(IDp_1135), "\" fill=\"url(#m10t)\"/></g>")).End()));
InvokeC(Arr(((V)((-9.5))), ((V)(0D)), ((V)(9.5))), "forEach", ref _mc1151[69], Fn((V _arrowThis1184, int _argc1176, V x_1182, V i_1183, V _a1180, V _a1181, V[] _rest1177) => {
return (s_1127 = Add(s_1127, Call(can3_58, V.Undef, C_1126, x_1182, ((V)(yb_1130)), ((V)((-2D))), ((V)(4D)), ((V)(13.5)), GetK(Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), i_1183))));
}, 2, "", true));
s_1127 = ((V)(JsStrBuf.Begin().V(s_1127).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_1126, Arr(((V)(xi_1129)), ((V)(SY_1137)), ((V)(zi_1132))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))))), "\">")).V(InvokeC(Call(rep_18, V.Undef, ((V)(13D)), Fn((V _arrowThis1192, int _argc1185, V i_1191, V _a1188, V _a1189, V _a1190, V[] _rest1186) => {
return ((V)(string.Concat("<path d=\"M", NumStr(H214((0.6 + (ToNum(i_1191) * 2.33)))), " 0.4V", NumStr(H214((IDp_1135 - 0.6))), "\" stroke=\"#7d868c\" stroke-width=\"0.55\"/><path d=\"M", NumStr(H214((0.45 + (ToNum(i_1191) * 2.33)))), " 0.4V", NumStr(H214((IDp_1135 - 0.6))), "\" stroke=\"#e8eef1\" stroke-width=\"0.28\"/>")));
}, 1, "", true)), "join", ref _mc1151[70], ((V)("")))).S(string.Concat("<path d=\"M0 1H", NumStr(IW_1133), "M0 ", NumStr(H214((IDp_1135 - 1D))), "H", NumStr(IW_1133), "\" stroke=\"#d5dde2\" stroke-width=\"0.9\"/></g>")).End()));
InvokeC(Arr(((V)((-9.5))), ((V)(0D)), ((V)(9.5))), "forEach", ref _mc1151[71], Fn((V _arrowThis1201, int _argc1193, V x_1199, V i_1200, V _a1197, V _a1198, V[] _rest1194) => {
return (s_1127 = Add(s_1127, Call(can3_58, V.Undef, C_1126, x_1199, ((V)(SY_1137)), ((V)((-2D))), ((V)(4D)), ((V)(13.5)), GetK(Arr(((V)(2D)), ((V)(3D)), ((V)(4D))), i_1200))));
}, 2, "", true));
s_1127 = ((V)(JsStrBuf.Begin().V(s_1127).S(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_1126, Arr(((V)(xi_1129)), ((V)(yt_1131)), ((V)(ZF_1083))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect width=\"", NumStr(IW_1133), "\" height=\"", NumStr(IH_1134), "\" fill=\"url(#m10cold)\">", ToStr(Call(an_33, V.Undef, ((V)("opacity")), ((V)("0.85;1;0.85")), ((V)(3D)))), "</rect></g>")).V(Call(mist_55, V.Undef, C_1126, ((V)(0D)), ((V)((FT_1080 + 8D))), ((V)((ZF_1083 + 2D))), ((V)(3D)), ((V)(0.8)))).End()));
s_1127 = Add(s_1127, Call(body_1128, V.Undef, Lit(ref _sh[36], _ln[36], Lit(ref _sh[34], _ln[34], Arr(((V)(ID_1084)), ((V)(ID_1084)), ((V)(ID_1084)), ((V)(ID_1084)))), Lit(ref _sh[35], _ln[35], sideR_1087, ((V)(string.Concat("<rect x=\"", NumStr(ID_1084), "\" y=\"", NumStr(ID_1084), "\" width=\"", NumStr(IW_1133), "\" height=\"", NumStr(IH_1134), "\" fill=\"none\" stroke=\"#a9b8b2\" stroke-width=\"0.9\"/>")))))));
ANG_1138 = Call(easeA_54, V.Undef, ((V)(108D)), ((V)(10D)));
s_1127 = Add(s_1127, Call(flip_53, V.Undef, InvokeC(ANG_1138, "map", ref _mc1151[72], Fn((V _arrowThis1210, int _argc1202, V a_1208, V i_1209, V _a1206, V _a1207, V[] _rest1203) => {
return Lit(ref _sh[37], _ln[37], i_1209, Call(doorAt_1089, V.Undef, C_1126, a_1208));
}, 2, "", true)), GetLen(ANG_1138), ((V)(0.7))));
return Lit(ref _sh[38], _ln[38], DEF10_37, s_1127, InvokeC(C_1126, "bb", ref _mc1151[73], ((V)(6D))));
return default;
}, 1, "", true), ref _ic1211[105]);
return D_1085;
return default;
}, 1, "", true), ref _ic429[106]);
SetC(N_14, "plas10", Fn((V _arrowThis1219, int _argc1212, V S_1218, V _a1215, V _a1216, V _a1217, V[] _rest1213) => {
MC[] _mc1245 = _mc;
IC[] _ic1236 = _ic;
double TW_1220 = 0;
double TH_1221 = 0;
double TD_1222 = 0;
double ZB_1223 = 0;
double ZF_1224 = 0;
V D_1225 = default;
V front_1226 = default;
V top_1227 = default;
V side_1228 = default;
TW_1220 = 140D;
TH_1221 = 84D;
TD_1222 = 7D;
ZB_1223 = 4.5;
ZF_1224 = (ZB_1223 + TD_1222);
D_1225 = Lit(ref _sh[40], _ln[40], ((V)(150D)), ((V)(14D)), ((V)("wall")), ((V)(40D)), ((V)("watch")), Lit(ref _sh[39], _ln[39], ((V)(0D)), ((V)(150D))));
SetC(D_1225, "build", FnTup((V _arrowThis1235, int _argc1229, V _a1231, V _a1232, V _a1233, V _a1234, V[] _rest1230) => {
return new Tup(Call(slab_11, V.Undef, ((V)(0D)), ((V)((TH_1221 - 75D))), ((V)((ZF_1224 + 0.05))), ((V)(124D)), ((V)(70D)), ((V)(0.2)), ((V)("#000000")), Lit(ref _sh[41], _ln[41], ((V)(1D)), ((V)(0.5)), ((V)(1D)), ((V)(1D)), ((V)(0D)))));
}, 0, "", true), ref _ic1236[107]);
front_1226 = ((V)(string.Concat(string.Concat("<defs><linearGradient id=\"pl10s\" x1=\"0\" y1=\"0\" x2=\"0.9\" y2=\"1\"><stop offset=\"0\" stop-color=\"#2b3036\"/><stop offset=\"0.55\" stop-color=\"#15181c\"/><stop offset=\"1\" stop-color=\"#0b0c0f\"/></linearGradient><linearGradient id=\"pl10k\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop offset=\"0\" stop-color=\"#e3e6e8\"/><stop offset=\"0.5\" stop-color=\"#b9bec2\"/><stop offset=\"1\" stop-color=\"#8e9499\"/></linearGradient></defs>", ""), string.Concat("<rect x=\"7.4\" y=\"4.4\" width=\"125.2\" height=\"71.2\" rx=\"0.6\" fill=\"#050506\"/><rect x=\"8\" y=\"5\" width=\"124\" height=\"70\" fill=\"url(#pl10s)\"/><path d=\"M71 5H101L79 75H49Z\" fill=\"#ffffff\" opacity=\"0.045\"/><path d=\"M104 5H112L90 75H82Z\" fill=\"#ffffff\" opacity=\"0.03\"/><rect x=\"8\" y=\"5\" width=\"124\" height=\"16\" fill=\"#ffffff\" opacity=\"0.025\"/>", ""), string.Concat("<path d=\"M8 5.3H132\" stroke=\"#ffffff\" stroke-opacity=\"0.12\" stroke-width=\"0.4\"/><rect x=\"0\" y=\"76.4\" width=\"", NumStr(TW_1220), "\" height=\"", NumStr((TH_1221 - 76.4)), "\" fill=\"url(#pl10k)\"/><rect x=\"4\" y=\"77.6\" width=\"52\" height=\"5.2\" fill=\"url(#m10perf)\"/><rect x=\"84\" y=\"77.6\" width=\"52\" height=\"5.2\" fill=\"url(#m10perf)\"/><path d=\"M0 76.5H", NumStr(TW_1220), "\" stroke=\"#ffffff\" stroke-opacity=\"0.8\" stroke-width=\"0.35\"/>"), string.Concat("<rect x=\"61\" y=\"78.2\" width=\"18\" height=\"4\" rx=\"0.6\" fill=\"#ced3d6\" stroke=\"#8e9499\" stroke-width=\"0.25\"/><text x=\"70\" y=\"81.2\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"2.6\" letter-spacing=\"1\" fill=\"#3b3f44\">PLASMA</text><circle cx=\"58.4\" cy=\"80.2\" r=\"0.62\" fill=\"#ff4a3a\"/><circle cx=\"58.4\" cy=\"80.2\" r=\"1.6\" fill=\"#ff4a3a\" opacity=\"0.25\"/>"))));
top_1227 = InvokeC(Call(rep_18, V.Undef, ((V)(34D)), Fn((V _arrowThis1244, int _argc1237, V i_1243, V _a1240, V _a1241, V _a1242, V[] _rest1238) => {
return ((V)(string.Concat("<rect x=\"", NumStr(H214((8D + (ToNum(i_1243) * 3.6)))), "\" y=\"2.2\" width=\"2.2\" height=\"2.6\" rx=\"0.4\" fill=\"#000000\" fill-opacity=\"0.55\"/>")));
}, 1, "", true)), "join", ref _mc1245[74], ((V)("")));
side_1228 = InvokeC(Call(rep_18, V.Undef, ((V)(4D)), Fn((V _arrowThis1253, int _argc1246, V i_1252, V _a1249, V _a1250, V _a1251, V[] _rest1247) => {
return ((V)(string.Concat("<rect x=\"2.3\" y=\"", NumStr(H214((18D + (ToNum(i_1252) * 4.6)))), "\" width=\"2.4\" height=\"2.8\" rx=\"0.6\" fill=\"#2c2f34\" stroke=\"#000000\" stroke-width=\"0.2\"/>")));
}, 1, "", true)), "join", ref _mc1245[75], ((V)("")));
SetC(D_1225, "fx", Fn((V _arrowThis1261, int _argc1254, V ctx_1260, V _a1257, V _a1258, V _a1259, V[] _rest1255) => {
MC[] _mc1274 = _mc;
V C_1262 = default;
JsStrBuf s_1263 = null;
V cb_1264 = default;
V cd_1265 = default;
C_1262 = Call(cam_39, V.Undef, ctx_1260);
s_1263 = new JsStrBuf(string.Concat("<g transform=\"", ToStr(Call(FR_42, V.Undef, C_1262, Arr(((V)(((-TW_1220) / 2D))), ((V)(TH_1221)), ((V)(0.2))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)((-1D))), ((V)(0D))))), "\"><rect x=\"3\" y=\"5\" width=\"", NumStr(TW_1220), "\" height=\"", NumStr(TH_1221), "\" rx=\"3\" fill=\"#000000\" opacity=\"0.3\" filter=\"url(#m10b3)\"/></g>"));
s_1263.V(Call(box3_48, V.Undef, C_1262, Lit(ref _sh[42], _ln[42], Arr(((V)(62D)), ((V)(18D)), ((V)((ZB_1223 / 2D)))), ((V)(3D)), ((V)(44D)), ((V)(ZB_1223)), ((V)(0.6)), ((V)("#2a2c30")), ((V)("brush")), ((V)(0.35)))));
InvokeC(Arr(((V)((-34D))), ((V)(34D))), "forEach", ref _mc1274[76], Fn((V _arrowThis1273, int _argc1266, V x_1272, V _a1269, V _a1270, V _a1271, V[] _rest1267) => {
s_1263.V(Add(Call(box3_48, V.Undef, C_1262, Lit(ref _sh[43], _ln[43], Arr(x_1272, ((V)((-7D))), ((V)(2.4))), ((V)(3.2)), ((V)(22D)), ((V)(3D)), ((V)(0.5)), ((V)("#26282c")), ((V)("brush")), ((V)(0.35)))), Call(cyl3_50, V.Undef, C_1262, Arr(x_1272, ((V)((-5.5))), ((V)(3.9))), Arr(x_1272, ((V)((-5.5))), ((V)(6.4))), ((V)(1.3)), ((V)("#3b3e43")), Lit(ref _sh[44], _ln[44], ((V)("metal")), ((V)(0.3))))));
return default;
}, 1, "", true));
cb_1264 = InvokeC(Arr(Arr(((V)(54D)), ((V)(1D)), ((V)(6D))), Arr(((V)(55D)), ((V)((-8D))), ((V)(6.5))), Arr(((V)(57.5)), ((V)((-16D))), ((V)(4.5))), Arr(((V)(56D)), ((V)((-26D))), ((V)(2D)))), "map", ref _mc1274[77], Fn((V _arrowThis1282, int _argc1275, V q_1281, V _a1278, V _a1279, V _a1280, V[] _rest1276) => {
return InvokeSpread(C_1262, "p", new ArrBuilder().Spread(q_1281).V);
}, 1, "", true));
cd_1265 = ((V)(string.Concat("M", ToStr(Call(P2_19, V.Undef, GetI(cb_1264, 0))), "C", ToStr(Call(P2_19, V.Undef, GetI(cb_1264, 1))), " ", ToStr(Call(P2_19, V.Undef, GetI(cb_1264, 2))), " ", ToStr(Call(P2_19, V.Undef, GetI(cb_1264, 3))))));
s_1263.S(string.Concat("<path d=\"", ToStr(cd_1265), "\" stroke=\"#0e0f11\" stroke-width=\"2.1\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"", ToStr(cd_1265), "\" stroke=\"#4a4d52\" stroke-width=\"0.6\" fill=\"none\" stroke-linecap=\"round\" transform=\"translate(-0.5 -0.3)\"/>"));
s_1263.V(Call(box3_48, V.Undef, C_1262, Lit(ref _sh[46], _ln[46], Arr(((V)(0D)), ((V)(0D)), ((V)((ZB_1223 + (TD_1222 / 2D))))), ((V)(TW_1220)), ((V)(TH_1221)), ((V)(TD_1222)), ((V)(1.4)), ((V)("#17181c")), ((V)(0.9)), Lit(ref _sh[45], _ln[45], front_1226, top_1227, side_1228), ((V)("#050506")), ((V)(0.6)), ((V)(0.25)))));
return Lit(ref _sh[47], _ln[47], DEF10_37, ((V)(s_1263.Str)), InvokeC(C_1262, "bb", ref _mc1274[78], ((V)(6D))));
return default;
}, 1, "", true), ref _ic1236[108]);
return D_1225;
return default;
}, 1, "", true), ref _ic429[109]);
SetC(N_14, "cproj10", Fn((V _arrowThis1290, int _argc1283, V S_1289, V _a1286, V _a1287, V _a1288, V[] _rest1284) => {
MC[] _mc1324 = _mc;
IC[] _ic1390 = _ic;
double PW_1291 = 0;
double PH_1292 = 0;
double PD_1293 = 0;
double LX_1294 = 0;
double LY_1295 = 0;
V D_1296 = default;
V lens_1297 = default;
V front_1298 = default;
V top_1299 = default;
V side_1300 = default;
PW_1291 = 42D;
PH_1292 = 13D;
PD_1293 = 34D;
LX_1294 = (-10D);
LY_1295 = 6.6;
D_1296 = Lit(ref _sh[48], _ln[48], ((V)(50D)), ((V)(40D)), ((V)("ceil")), Fn((V _arrowThis1307, int _argc1301, V _a1303, V _a1304, V _a1305, V _a1306, V[] _rest1302) => {
return Arr();
}, 0, "build", true));
lens_1297 = Fn((V _arrowThis1315, int _argc1308, V cr_1314, V _a1311, V _a1312, V _a1313, V[] _rest1309) => {
return ((V)(string.Concat("<defs><radialGradient id=\"cp10g\" cx=\"42%\" cy=\"38%\" r=\"62%\"><stop offset=\"0\" stop-color=\"#4b4f9a\"/><stop offset=\"0.45\" stop-color=\"#1d2244\"/><stop offset=\"1\" stop-color=\"#05060a\"/></radialGradient></defs><circle r=\"", NumStr(H214(ToNum(cr_1314))), "\" fill=\"#111215\"/><circle r=\"", NumStr(H214((ToNum(cr_1314) * 0.8))), "\" fill=\"url(#cp10g)\"/><circle r=\"", NumStr(H214((ToNum(cr_1314) * 0.8))), "\" fill=\"none\" stroke=\"#3a3d44\" stroke-width=\"0.3\"/><path d=\"M", NumStr(H214(((-ToNum(cr_1314)) * 0.62))), " ", NumStr(H214(((-ToNum(cr_1314)) * 0.1))), "A", NumStr(H214((ToNum(cr_1314) * 0.64))), " ", NumStr(H214((ToNum(cr_1314) * 0.64))), " 0 0 1 ", NumStr(H214((ToNum(cr_1314) * 0.1))), " ", NumStr(H214(((-ToNum(cr_1314)) * 0.62))), "\" stroke=\"#7affc8\" stroke-opacity=\"0.45\" stroke-width=\"0.35\" fill=\"none\"/><path d=\"M", NumStr(H214((ToNum(cr_1314) * 0.5))), " ", NumStr(H214((ToNum(cr_1314) * 0.2))), "A", NumStr(H214((ToNum(cr_1314) * 0.55))), " ", NumStr(H214((ToNum(cr_1314) * 0.55))), " 0 0 1 ", NumStr(H214(((-ToNum(cr_1314)) * 0.1))), " ", NumStr(H214((ToNum(cr_1314) * 0.55))), "\" stroke=\"#ff7ae0\" stroke-opacity=\"0.35\" stroke-width=\"0.3\" fill=\"none\"/><ellipse cx=\"", NumStr(H214(((-ToNum(cr_1314)) * 0.28))), "\" cy=\"", NumStr(H214(((-ToNum(cr_1314)) * 0.3))), "\" rx=\"", NumStr(H214((ToNum(cr_1314) * 0.22))), "\" ry=\"", NumStr(H214((ToNum(cr_1314) * 0.13))), "\" fill=\"#ffffff\" opacity=\"0.75\" transform=\"rotate(-35 ", NumStr(H214(((-ToNum(cr_1314)) * 0.28))), " ", NumStr(H214(((-ToNum(cr_1314)) * 0.3))), ")\"/>")));
}, 1, "", true);
front_1298 = ((V)(JsStrBuf.Begin().S(string.Concat("<circle cx=\"", NumStr(((PW_1291 / 2D) + LX_1294)), "\" cy=\"", NumStr((PH_1292 - LY_1295)), "\" r=\"6.6\" fill=\"#1b1d20\"/><circle cx=\"", NumStr(((PW_1291 / 2D) + LX_1294)), "\" cy=\"", NumStr((PH_1292 - LY_1295)), "\" r=\"6.6\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.5\" stroke-width=\"0.35\"/>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis1323, int _argc1316, V i_1322, V _a1319, V _a1320, V _a1321, V[] _rest1317) => {
return ((V)(string.Concat("<rect x=\"", NumStr(H214((24D + (ToNum(i_1322) * 1.65)))), "\" y=\"2.6\" width=\"0.8\" height=\"7.8\" rx=\"0.4\" fill=\"#000000\" fill-opacity=\"0.42\"/>")));
}, 1, "", true)), "join", ref _mc1324[79], ((V)("")))).S(string.Concat("<text x=\"31\" y=\"12.1\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"1.5\" fill=\"#9aa1a6\" letter-spacing=\"0.3\">FULL HD 1080p</text>")).End()));
top_1299 = ((V)(string.Concat(string.Concat("<circle cx=\"31\" cy=\"23\" r=\"4.2\" fill=\"#e2e5e5\" stroke=\"#b9bfc1\" stroke-width=\"0.35\"/><circle cx=\"31\" cy=\"23\" r=\"1.5\" fill=\"#f4f5f5\" stroke=\"#aab0b3\" stroke-width=\"0.3\"/>", ToStr(InvokeC(InvokeC(Arr(((V)(0D)), ((V)(90D)), ((V)(180D)), ((V)(270D))), "map", ref _mc1324[80], Fn((V _arrowThis1332, int _argc1325, V a_1331, V _a1328, V _a1329, V _a1330, V[] _rest1326) => {
return ((V)(string.Concat("<path d=\"M31 19.6l0.9 1.1h-1.8z\" fill=\"#8f979b\" transform=\"rotate(", ToStr(a_1331), " 31 23)\"/>")));
}, 1, "", true)), "join", ref _mc1324[81], ((V)("")))), "<circle cx=\"37\" cy=\"29.5\" r=\"1.3\" fill=\"#e7eaea\" stroke=\"#aab0b3\" stroke-width=\"0.3\"/><circle cx=\"37\" cy=\"27.3\" r=\"0.45\" fill=\"#3fd0ff\">", ToStr(Call(an_33, V.Undef, ((V)("opacity")), ((V)("1;0.25;1")), ((V)(2.4)))), "</circle>"), string.Concat("<rect x=\"5.5\" y=\"24\" width=\"10\" height=\"2\" rx=\"1\" fill=\"#c9cecf\"/><rect x=\"9\" y=\"23.6\" width=\"2.4\" height=\"2.8\" rx=\"0.6\" fill=\"#8f979b\"/><text x=\"21\" y=\"9\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"2.6\" fill=\"#b5bbbd\" letter-spacing=\"1.2\">LUMINA</text>"))));
side_1300 = InvokeC(Call(rep_18, V.Undef, ((V)(11D)), Fn((V _arrowThis1340, int _argc1333, V i_1339, V _a1336, V _a1337, V _a1338, V[] _rest1334) => {
return ((V)(string.Concat("<rect x=\"", NumStr(H214((5D + (ToNum(i_1339) * 2.2)))), "\" y=\"2.4\" width=\"1.1\" height=\"8.4\" rx=\"0.55\" fill=\"#000000\" fill-opacity=\"0.4\"/>")));
}, 1, "", true)), "join", ref _mc1324[82], ((V)("")));
SetC(D_1296, "fx", Fn((V _arrowThis1348, int _argc1341, V ctx_1347, V _a1344, V _a1345, V _a1346, V[] _rest1342) => {
MC[] _mc1372 = _mc;
V C_1349 = default;
JsStrBuf s_1350 = null;
C_1349 = Call(cam_39, V.Undef, ctx_1347);
s_1350 = new JsStrBuf("");
s_1350.V(Call(box3_48, V.Undef, C_1349, Lit(ref _sh[50], _ln[50], Arr(((V)(0D)), ((V)(0D)), ((V)(0D))), ((V)(PW_1291)), ((V)(PH_1292)), ((V)(PD_1293)), ((V)(5D)), ((V)("#eceeed")), ((V)(0.35)), ((V)("noise")), Lit(ref _sh[49], _ln[49], front_1298, top_1299, side_1300), ((V)(0.45)))));
s_1350.V(Add(Call(cyl3_50, V.Undef, C_1349, Arr(((V)(LX_1294)), ((V)(LY_1295)), ((V)(((PD_1293 / 2D) - 0.3)))), Arr(((V)(LX_1294)), ((V)(LY_1295)), ((V)(((PD_1293 / 2D) + 2.2)))), ((V)(5.9)), ((V)("#2b2d31")), Lit(ref _sh[51], _ln[51], ((V)("metal")), ((V)(0.35)))), Call(cyl3_50, V.Undef, C_1349, Arr(((V)(LX_1294)), ((V)(LY_1295)), ((V)(((PD_1293 / 2D) + 2.2)))), Arr(((V)(LX_1294)), ((V)(LY_1295)), ((V)(((PD_1293 / 2D) + 4.2)))), ((V)(5.3)), ((V)("#1a1b1e")), Lit(ref _sh[52], _ln[52], ((V)("gloss")), lens_1297, ((V)(0.35))))));
InvokeC(InvokeC(Arr(Arr(((V)((-14D))), ((V)((-11D)))), Arr(((V)(14D)), ((V)((-11D)))), Arr(((V)((-14D))), ((V)(11D))), Arr(((V)(14D)), ((V)(11D)))), "sort", ref _mc1372[83], Fn((V _arrowThis1371, int _argc1363, V a_1369, V b_1370, V _a1367, V _a1368, V[] _rest1364) => {
return ((V)((ToNum(GetI(a_1369, 1)) - ToNum(GetI(b_1370, 1)))));
}, 2, "", true)), "forEach", ref _mc1372[84], Fn((V _arrowThis1362, int _argc1351, V _a1353, V _a1354, V _a1355, V _a1356, V[] _rest1352) => {
V x_1359 = default;
V z_1361 = default;
{ V _t1357 = ListOf(_a1353);
{ V _t1358 = GetIdx(_t1357, 0D);
x_1359 = _t1358; }
{ V _t1360 = GetIdx(_t1357, 1D);
z_1361 = _t1360; }
}
return ((V)(s_1350.V(Add(Call(cyl3_50, V.Undef, C_1349, Arr(((V)((ToNum(x_1359) * 0.4))), ((V)((PH_1292 + 2.6))), ((V)((ToNum(z_1361) * 0.4)))), Arr(x_1359, ((V)((PH_1292 + 0.2))), z_1361), ((V)(0.75)), ((V)("#2b2d31")), Lit(ref _sh[53], _ln[53], ((V)("metal")), ((V)(0.25)))), Call(cyl3_50, V.Undef, C_1349, Arr(x_1359, ((V)(PH_1292)), z_1361), Arr(x_1359, ((V)((PH_1292 + 0.8))), z_1361), ((V)(1.5)), ((V)("#2b2d31")), Lit(ref _sh[54], _ln[54], ((V)("metal")), ((V)(0.25)))))).Str));
}, 1, "", true));
s_1350.V(Add(Call(cyl3_50, V.Undef, C_1349, Arr(((V)(0D)), ((V)((PH_1292 + 1.6))), ((V)(0D))), Arr(((V)(0D)), ((V)((PH_1292 + 4D))), ((V)(0D))), ((V)(3.4)), ((V)("#232428")), Lit(ref _sh[55], _ln[55], ((V)("metal")), ((V)(0.35)))), Call(cyl3_50, V.Undef, C_1349, Arr(((V)(0D)), ((V)((PH_1292 + 4D))), ((V)(0D))), Arr(((V)(0D)), ((V)(34D)), ((V)(0D))), ((V)(1.25)), ((V)("#cdd3d7")), Lit(ref _sh[56], _ln[56], ((V)("chrome")), ((V)(0.3))))));
s_1350.V(Add(Add(Call(cyl3_50, V.Undef, C_1349, Arr(((V)(0D)), ((V)(32.5)), ((V)(0D))), Arr(((V)(0D)), ((V)(35.5)), ((V)(0D))), ((V)(2.3)), ((V)("#232428")), Lit(ref _sh[57], _ln[57], ((V)("metal")), ((V)(0.3)))), Call(cyl3_50, V.Undef, C_1349, Arr(((V)(2.1)), ((V)(34D)), ((V)(0D))), Arr(((V)(4.6)), ((V)(34D)), ((V)(0D))), ((V)(0.7)), ((V)("#3b3e43")), Lit(ref _sh[58], _ln[58], ((V)("metal")), ((V)(0.25))))), Call(cyl3_50, V.Undef, C_1349, Arr(((V)(0D)), ((V)(35.5)), ((V)(0D))), Arr(((V)(0D)), ((V)(49D)), ((V)(0D))), ((V)(1.75)), ((V)("#cdd3d7")), Lit(ref _sh[59], _ln[59], ((V)("chrome")), ((V)(0.3))))));
s_1350.V(Call(cyl3_50, V.Undef, C_1349, Arr(((V)(0D)), ((V)(49D)), ((V)(0D))), Arr(((V)(0D)), ((V)(51D)), ((V)(0D))), ((V)(8.5)), ((V)("#eceeed")), Lit(ref _sh[60], _ln[60], Fn((V _arrowThis1380, int _argc1373, V cr_1379, V _a1376, V _a1377, V _a1378, V[] _rest1374) => {
MC[] _mc1389 = _mc;
return InvokeC(InvokeC(Arr(((V)(0D)), ((V)(120D)), ((V)(240D))), "map", ref _mc1389[85], Fn((V _arrowThis1388, int _argc1381, V a_1387, V _a1384, V _a1385, V _a1386, V[] _rest1382) => {
return ((V)(string.Concat("<circle cx=\"", NumStr(H214(((ToNum(cr_1379) * 0.68) * FdLibm.Cos(((ToNum(a_1387) * PI_15) / 180D))))), "\" cy=\"", NumStr(H214(((ToNum(cr_1379) * 0.68) * FdLibm.Sin(((ToNum(a_1387) * PI_15) / 180D))))), "\" r=\"0.7\" fill=\"#b9bfc1\" stroke=\"#8f979b\" stroke-width=\"0.2\"/>")));
}, 1, "", true)), "join", ref _mc1389[86], ((V)("")));
}, 1, "cap", true), ((V)(0.35)))));
return Lit(ref _sh[61], _ln[61], DEF10_37, ((V)(s_1350.Str)), InvokeC(C_1349, "bb", ref _mc1372[87], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1390[110]);
return D_1296;
return default;
}, 1, "", true), ref _ic429[111]);
SetC(N_14, "sbar10", Fn((V _arrowThis1398, int _argc1391, V S_1397, V _a1394, V _a1395, V _a1396, V[] _rest1392) => {
MC[] _mc1426 = _mc;
IC[] _ic1470 = _ic;
V on_1399 = default;
double BW_1400 = 0;
double BH_1401 = 0;
double BD_1402 = 0;
double WW_1403 = 0;
double WH_1404 = 0;
double WD_1405 = 0;
V D_1406 = default;
V pump_1407 = default;
V wF_1408 = default;
V bF_1409 = default;
V bT_1410 = default;
on_1399 = Call(isPlay_31, V.Undef, S_1397);
BW_1400 = 86D;
BH_1401 = 7.2;
BD_1402 = 9D;
WW_1403 = 24D;
WH_1404 = 30D;
WD_1405 = 27D;
D_1406 = Lit(ref _sh[62], _ln[62], ((V)(116D)), ((V)(46D)), Fn((V _arrowThis1417, int _argc1411, V _a1413, V _a1414, V _a1415, V _a1416, V[] _rest1412) => {
return Arr();
}, 0, "build", true));
pump_1407 = (Truthy(on_1399) ? Call(at_34, V.Undef, ((V)("scale")), ((V)("1;1.07;0.98;1")), ((V)(0.42)), ((V)(0D)), Call(SPL_35, V.Undef, ((V)(3D)))) : ((V)("")));
wF_1408 = ((V)(string.Concat(string.Concat("<defs><radialGradient id=\"sb10c\" cx=\"45%\" cy=\"40%\" r=\"60%\"><stop offset=\"0\" stop-color=\"#4a4d53\"/><stop offset=\"0.7\" stop-color=\"#1c1d21\"/><stop offset=\"1\" stop-color=\"#0c0c0e\"/></radialGradient><radialGradient id=\"sb10d\" cx=\"38%\" cy=\"32%\" r=\"70%\"><stop offset=\"0\" stop-color=\"#9aa0a8\"/><stop offset=\"0.45\" stop-color=\"#3a3d43\"/><stop offset=\"1\" stop-color=\"#101113\"/></radialGradient></defs>", ""), string.Concat("<circle cx=\"12\" cy=\"12.5\" r=\"9.9\" fill=\"#070708\"/><circle cx=\"12\" cy=\"12.5\" r=\"9.9\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.18\" stroke-width=\"0.35\"/><g transform=\"translate(12 12.5)\"><g>", ToStr(pump_1407), "<circle r=\"9.1\" fill=\"#26272b\"/><circle r=\"9.1\" fill=\"none\" stroke=\"#3d3f44\" stroke-width=\"1.2\"/><path d=\"M-6.5 -6.5A9.2 9.2 0 0 1 6.5 -6.5\" stroke=\"#ffffff\" stroke-opacity=\"0.22\" stroke-width=\"0.7\" fill=\"none\"/><circle r=\"7.6\" fill=\"url(#sb10c)\"/><circle r=\"7.6\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.5\" stroke-width=\"0.4\"/>", ToStr(InvokeC(Call(rep_18, V.Undef, ((V)(3D)), Fn((V _arrowThis1425, int _argc1418, V i_1424, V _a1421, V _a1422, V _a1423, V[] _rest1419) => {
return ((V)(string.Concat("<circle r=\"", NumStr(H214((3.8 + (ToNum(i_1424) * 1.2)))), "\" fill=\"none\" stroke=\"#000000\" stroke-opacity=\"0.18\" stroke-width=\"0.25\"/>")));
}, 1, "", true)), "join", ref _mc1426[88], ((V)("")))), "<circle r=\"2.9\" fill=\"url(#sb10d)\"/></g></g>"), string.Concat("<rect x=\"6\" y=\"25\" width=\"12\" height=\"2.8\" rx=\"1.4\" fill=\"#040405\"/><path d=\"M6.8 27.6H17.2\" stroke=\"#ffffff\" stroke-opacity=\"0.2\" stroke-width=\"0.3\"/><text x=\"12\" y=\"1.9\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"1.3\" fill=\"#8f949a\" letter-spacing=\"0.6\">SUB\u00b72.1</text>"))));
bF_1409 = ((V)(JsStrBuf.Begin().S(string.Concat("<text x=\"", NumStr((BW_1400 / 2D)), "\" y=\"3.6\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"1.6\" fill=\"#a9aeb3\" letter-spacing=\"0.8\">SOUNDBAR</text>")).V(InvokeC(Call(rep_18, V.Undef, ((V)(5D)), Fn((V _arrowThis1434, int _argc1427, V i_1433, V _a1430, V _a1431, V _a1432, V[] _rest1428) => {
return ((V)(string.Concat("<circle cx=\"", NumStr(H214((((BW_1400 / 2D) - 4D) + (ToNum(i_1433) * 2D)))), "\" cy=\"5.6\" r=\"0.36\" fill=\"#ffffff\" opacity=\"", NumStr((Truthy(on_1399) ? 0.9 : 0.25)), "\">", ToStr((Truthy(on_1399) ? Call(an_33, V.Undef, ((V)("opacity")), GetIdx(Arr(((V)("0.2;0.95;0.4;0.9;0.2")), ((V)("0.6;0.2;0.95;0.3;0.6")), ((V)("0.9;0.4;0.2;0.95;0.9"))), (ToNum(i_1433) % 3D)), ((V)((0.9 + (ToNum(i_1433) * 0.07)))), ((V)(((-ToNum(i_1433)) * 0.13)))) : ((V)("")))), "</circle>")));
}, 1, "", true)), "join", ref _mc1426[89], ((V)("")))).End()));
bT_1410 = ((V)(JsStrBuf.Begin().V(InvokeC(InvokeC(Arr(Arr(((V)("\u23fb")), ((V)(62D))), Arr(((V)("\u2013")), ((V)(67D))), Arr(((V)("+")), ((V)(72D))), Arr(((V)("\u25e6")), ((V)(77D)))), "map", ref _mc1426[90], Fn((V _arrowThis1446, int _argc1435, V _a1437, V _a1438, V _a1439, V _a1440, V[] _rest1436) => {
V g_1443 = default;
V x_1445 = default;
{ V _t1441 = ListOf(_a1437);
{ V _t1442 = GetIdx(_t1441, 0D);
g_1443 = _t1442; }
{ V _t1444 = GetIdx(_t1441, 1D);
x_1445 = _t1444; }
}
return ((V)(string.Concat("<circle cx=\"", ToStr(x_1445), "\" cy=\"4.5\" r=\"1.5\" fill=\"#17181b\" stroke=\"#3a3c41\" stroke-width=\"0.3\"/><circle cx=\"", NumStr((ToNum(x_1445) - 0.3)), "\" cy=\"4.2\" r=\"1.1\" fill=\"#ffffff\" opacity=\"0.06\"/><text x=\"", ToStr(x_1445), "\" y=\"5.15\" text-anchor=\"middle\" font-family=\"Arial\" font-size=\"1.7\" fill=\"#9aa0a6\">", ToStr(g_1443), "</text>")));
}, 1, "", true)), "join", ref _mc1426[91], ((V)("")))).S(string.Concat("<circle cx=\"10\" cy=\"4.5\" r=\"0.55\" fill=\"", (Truthy(on_1399) ? "#3fa8ff" : "#2a4a6a"), "\"/>")).End()));
SetC(D_1406, "fx", Fn((V _arrowThis1454, int _argc1447, V ctx_1453, V _a1450, V _a1451, V _a1452, V[] _rest1448) => {
MC[] _mc1469 = _mc;
V C_1455 = default;
V s_1456 = default;
C_1455 = Call(cam_39, V.Undef, ctx_1453);
s_1456 = Add(Call(shadow_44, V.Undef, C_1455, ((V)(34D)), ((V)((-6D))), ((V)(20D)), ((V)(20D)), ((V)(0.8))), Call(shadow_44, V.Undef, C_1455, ((V)((-16D))), ((V)(13D)), ((V)(48D)), ((V)(9D)), ((V)(0.7))));
InvokeC(Arr(Arr(((V)(24D)), ((V)((-17D)))), Arr(((V)(44D)), ((V)((-17D)))), Arr(((V)(24D)), ((V)(5D))), Arr(((V)(44D)), ((V)(5D)))), "forEach", ref _mc1469[92], Fn((V _arrowThis1468, int _argc1457, V _a1459, V _a1460, V _a1461, V _a1462, V[] _rest1458) => {
V x_1465 = default;
V z_1467 = default;
{ V _t1463 = ListOf(_a1459);
{ V _t1464 = GetIdx(_t1463, 0D);
x_1465 = _t1464; }
{ V _t1466 = GetIdx(_t1463, 1D);
z_1467 = _t1466; }
}
return (s_1456 = Add(s_1456, Call(cyl3_50, V.Undef, C_1455, Arr(x_1465, ((V)(0D)), z_1467), Arr(x_1465, ((V)(1.2)), z_1467), ((V)(1.5)), ((V)("#151517")), Lit(ref _sh[63], _ln[63], ((V)("matte")), ((V)(0D))))));
}, 1, "", true));
s_1456 = Add(s_1456, Call(box3_48, V.Undef, C_1455, Lit(ref _sh[65], _ln[65], Arr(((V)(34D)), ((V)(1.2)), ((V)((-6D)))), ((V)(WW_1403)), ((V)(WH_1404)), ((V)(WD_1405)), ((V)(1.8)), ((V)("#1d1e22")), ((V)("noise")), ((V)(0.15)), Lit(ref _sh[64], _ln[64], wF_1408, ((V)(string.Concat("<text x=\"12\" y=\"25\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"1.6\" fill=\"#55585e\" letter-spacing=\"1\">BASS</text>")))), ((V)("#060607")), ((V)(0.5)), ((V)(0.18)))));
s_1456 = Add(s_1456, Call(box3_48, V.Undef, C_1455, Lit(ref _sh[67], _ln[67], Arr(((V)((-16D))), ((V)(0.6)), ((V)(13D))), ((V)(BW_1400)), ((V)(BH_1401)), ((V)(BD_1402)), ((V)(3.6)), ((V)("#232428")), ((V)("mesh")), ((V)("noise")), ((V)(0.1)), Lit(ref _sh[66], _ln[66], bF_1409, bT_1410), ((V)("#060607")), ((V)(0.5)), ((V)(0.2)))));
return Lit(ref _sh[68], _ln[68], DEF10_37, s_1456, InvokeC(C_1455, "bb", ref _mc1469[93], ((V)(4D))));
return default;
}, 1, "", true), ref _ic1470[112]);
return D_1406;
return default;
}, 1, "", true), ref _ic429[113]);
SetC(N_14, "popr10", Fn((V _arrowThis1478, int _argc1471, V S_1477, V _a1474, V _a1475, V _a1476, V[] _rest1472) => {
IC[] _ic1608 = _ic;
double BZ_1479 = 0;
double BR_1480 = 0;
double HR_1481 = 0;
double BX_1482 = 0;
double BWZ_1483 = 0;
V D_1484 = default;
BZ_1479 = (-4D);
BR_1480 = 12D;
HR_1481 = 10.6;
BX_1482 = 0D;
BWZ_1483 = 24D;
D_1484 = Lit(ref _sh[69], _ln[69], ((V)(44D)), ((V)(62D)), Fn((V _arrowThis1491, int _argc1485, V _a1487, V _a1488, V _a1489, V _a1490, V[] _rest1486) => {
return Arr();
}, 0, "build", true));
SetC(D_1484, "fx", Fn((V _arrowThis1499, int _argc1492, V ctx_1498, V _a1495, V _a1496, V _a1497, V[] _rest1493) => {
MC[] _mc1526 = _mc;
IC[] _ic1517 = _ic;
V C_1500 = default;
V th_1501 = default;
V R_1502 = default;
V s_1503 = default;
V kc_1504 = default;
double rx_1505 = 0;
double ry_1506 = 0;
V ring_1507 = default;
double tl_1508 = 0;
V ey_1509 = default;
V ez_1510 = default;
V H_1511 = default;
double hx_1512 = 0;
V rimP_1513 = default;
V heap_1514 = default;
V rimF_1515 = default;
V m0_1516 = default;
C_1500 = Call(cam_39, V.Undef, ctx_1498);
th_1501 = GetC(C_1500, "thV", ref _ic1517[114]);
R_1502 = Call(rng_30, V.Undef, ((V)("popr10")));
s_1503 = Add(Call(shadow_44, V.Undef, C_1500, ((V)(0D)), ((V)(BZ_1479)), ((V)(17D)), ((V)(15D)), ((V)(0.85))), Call(shadow_44, V.Undef, C_1500, ((V)(BX_1482)), ((V)(BWZ_1483)), ((V)(17D)), ((V)(13D)), ((V)(0.8))));
s_1503 = Add(s_1503, Add(Add(Call(cyl3_50, V.Undef, C_1500, Arr(((V)(0D)), ((V)(0D)), ((V)(BZ_1479))), Arr(((V)(0D)), ((V)(1.6)), ((V)(BZ_1479))), ((V)((BR_1480 + 0.4))), ((V)("#3a3b3f")), Lit(ref _sh[70], _ln[70], ((V)("matte")), ((V)(0.35)))), Call(cyl3_50, V.Undef, C_1500, Arr(((V)(0D)), ((V)(1.6)), ((V)(BZ_1479))), Arr(((V)(0D)), ((V)(12.6)), ((V)(BZ_1479))), ((V)(BR_1480)), ((V)("#f4f1ea")), Lit(ref _sh[71], _ln[71], ((V)("gloss")), ((V)(1D)), ((V)(0.4))))), Call(cyl3_50, V.Undef, C_1500, Arr(((V)(0D)), ((V)(12.4)), ((V)(BZ_1479))), Arr(((V)(0D)), ((V)(15.2)), ((V)(BZ_1479))), ((V)((BR_1480 + 0.15))), ((V)("#cf2f2a")), Lit(ref _sh[72], _ln[72], ((V)("gloss")), ((V)(0.4))))));
InvokeC(Arr(((V)((-0.95))), ((V)((-0.7))), ((V)((-0.45))), ((V)(0.45)), ((V)(0.7)), ((V)(0.95))), "forEach", ref _mc1526[94], Fn((V _arrowThis1525, int _argc1518, V dt_1524, V _a1521, V _a1522, V _a1523, V[] _rest1519) => {
return (s_1503 = ((V)(JsStrBuf.Begin().V(s_1503).S(string.Concat("<g transform=\"", ToStr(Call(tanF_43, V.Undef, C_1500, ((V)(0D)), ((V)(BZ_1479)), ((V)((BR_1480 + 0.05))), Add(th_1501, dt_1524), ((V)(11.4)))), "\"><rect x=\"-0.45\" width=\"0.9\" height=\"6.4\" rx=\"0.45\" fill=\"#000000\" opacity=\"0.4\"/><path d=\"M0.35 0.4V6\" stroke=\"#ffffff\" stroke-opacity=\"0.5\" stroke-width=\"0.2\"/></g>")).End())));
}, 1, "", true));
s_1503 = ((V)(JsStrBuf.Begin().V(s_1503).S(string.Concat("<g transform=\"", ToStr(Call(tanF_43, V.Undef, C_1500, ((V)(0D)), ((V)(BZ_1479)), ((V)((BR_1480 + 0.05))), th_1501, ((V)(8.6)))), "\"><rect x=\"-3\" y=\"0\" width=\"6\" height=\"4.2\" rx=\"1\" fill=\"#2a2b2e\"/><rect x=\"-2.4\" y=\"0.5\" width=\"4.8\" height=\"3.2\" rx=\"0.8\" fill=\"#d8322f\"/><rect x=\"-2.4\" y=\"0.5\" width=\"4.8\" height=\"1.4\" rx=\"0.6\" fill=\"#ffffff\" opacity=\"0.3\"/><text y=\"6.2\" text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"1.3\" fill=\"#8a857c\">ON \u00b7 OFF</text></g>")).S(string.Concat("<g transform=\"", ToStr(Call(tanF_43, V.Undef, C_1500, ((V)(0D)), ((V)(BZ_1479)), ((V)((BR_1480 + 0.05))), ((V)((ToNum(th_1501) - 0.12))), ((V)(3.6)))), "\"><text text-anchor=\"middle\" ", ToStr(FONT_36), " font-size=\"1.8\" fill=\"#cf2f2a\" letter-spacing=\"0.6\">POP\u00b7AIR</text></g>")).End()));
s_1503 = Add(s_1503, Call(cyl3_50, V.Undef, C_1500, Arr(((V)(0D)), ((V)(15.2)), ((V)(BZ_1479))), Arr(((V)(0D)), ((V)(26D)), ((V)(BZ_1479))), ((V)(HR_1481)), ((V)("#f2c142")), Lit(ref _sh[73], _ln[73], ((V)(9.3)), ((V)("gloss")), ((V)(0.34)), ((V)(1D)), ((V)("#a8781c")), ((V)(0.4)), ((V)(0.6)))));
kc_1504 = InvokeC(C_1500, "p", ref _mc1526[95], ((V)(0D)), ((V)(18.5)), ((V)(BZ_1479)));
rx_1505 = ((HR_1481 * ToNum(GetC(C_1500, "k", ref _ic1517[115]))) * 0.8);
ry_1506 = ((HR_1481 * ToNum(GetC(C_1500, "k", ref _ic1517[116]))) * 0.3);
ring_1507 = ((V)(string.Concat("M", NumStr(H214((ToNum(GetI(kc_1504, 0)) - rx_1505))), " ", NumStr(H214(ToNum(GetI(kc_1504, 1)))), "a", NumStr(H214(rx_1505)), " ", NumStr(H214(ry_1506)), " 0 1 0 ", NumStr(H214((2D * rx_1505))), " 0a", NumStr(H214(rx_1505)), " ", NumStr(H214(ry_1506)), " 0 1 0 ", NumStr(H214(((-2D) * rx_1505))), " 0")));
s_1503 = Add(s_1503, InvokeC(Call(rep_18, V.Undef, ((V)(9D)), Fn((V _arrowThis1534, int _argc1527, V i_1533, V _a1530, V _a1531, V _a1532, V[] _rest1528) => {
IC[] _ic1535 = _ic;
return ((V)(string.Concat("<ellipse rx=\"", NumStr(H214((0.9 * ToNum(GetC(C_1500, "k", ref _ic1535[117]))))), "\" ry=\"", NumStr(H214((0.65 * ToNum(GetC(C_1500, "k", ref _ic1535[118]))))), "\" fill=\"", (NumTruthy((ToNum(i_1533) % 3D)) ? "#e8a73a" : "#fff4d6"), "\" stroke=\"#9a6a1c\" stroke-width=\"0.2\"><animateMotion dur=\"", NumStr(H640((0.5 + ((ToNum(i_1533) % 4D) * 0.08)))), "s\" begin=\"", NumStr(H640(((-ToNum(i_1533)) * 0.13))), "s\" repeatCount=\"indefinite\" path=\"", ToStr(ring_1507), "\"/>", ToStr(Call(an_33, V.Undef, ((V)("cy")), ((V)(string.Concat("0;", NumStr(H214(((-3D) - ((ToNum(i_1533) % 3D) * 2D)))), ";0"))), ((V)((0.31 + ((ToNum(i_1533) % 3D) * 0.07)))), ((V)(((-ToNum(i_1533)) * 0.05))))), "</ellipse>")));
}, 1, "", true)), "join", ref _mc1526[96], ((V)(""))));
tl_1508 = 0.42;
ey_1509 = Arr(((V)(0D)), ((V)(FdLibm.Cos(tl_1508))), ((V)(FdLibm.Sin(tl_1508))));
ez_1510 = Arr(((V)(0D)), ((V)((-FdLibm.Sin(tl_1508)))), ((V)(FdLibm.Cos(tl_1508))));
s_1503 = Add(s_1503, Call(box3_48, V.Undef, C_1500, Lit(ref _sh[74], _ln[74], Arr(((V)(0D)), ((V)(18.4)), ((V)((BZ_1479 + 9.4)))), Arr(Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), ey_1509, ez_1510), ((V)(12D)), ((V)(5.6)), ((V)(11D)), ((V)(2D)), ((V)("#f2c142")), ((V)(0.38)), ((V)(0.9)), ((V)("#a8781c")), ((V)(0.4)), ((V)(0.6)), ((V)(0.6)))));
H_1511 = InvokeC(C_1500, "p", ref _mc1526[97], ((V)(0D)), ((V)(26D)), ((V)(BZ_1479)));
hx_1512 = (9.3 * ToNum(GetC(C_1500, "k", ref _ic1517[119])));
s_1503 = ((V)(JsStrBuf.Begin().V(s_1503).S(string.Concat("<path d=\"M", NumStr(H214(((ToNum(GetI(H_1511, 0)) - hx_1512) + 1.2))), " ", NumStr(H214(ToNum(Add(GetI(H_1511, 1), ((V)(1D)))))), "Q", NumStr(H214(((ToNum(GetI(H_1511, 0)) - hx_1512) - 0.6))), " ", NumStr(H214(ToNum(Add(GetI(H_1511, 1), ((V)(14D)))))), " ", NumStr(H214(((ToNum(GetI(H_1511, 0)) - hx_1512) + 1.6))), " ", NumStr(H214(ToNum(Add(GetI(H_1511, 1), ((V)(22D)))))), "\" stroke=\"#ffffff\" stroke-opacity=\"0.6\" stroke-width=\"1.1\" fill=\"none\" stroke-linecap=\"round\"/>")).End()));
s_1503 = Add(s_1503, Call(cyl3_50, V.Undef, C_1500, Arr(((V)(0D)), ((V)(26D)), ((V)(BZ_1479))), Arr(((V)(0D)), ((V)(30.2)), ((V)(BZ_1479))), ((V)(7.3)), ((V)("#f2c230")), Lit(ref _sh[75], _ln[75], ((V)(8.2)), ((V)("gloss")), ((V)(0.4)), Fn((V _arrowThis1543, int _argc1536, V cr_1542, V _a1539, V _a1540, V _a1541, V[] _rest1537) => {
return ((V)(string.Concat("<circle r=\"", NumStr(H214((ToNum(cr_1542) * 0.86))), "\" fill=\"#c98f12\"/><circle r=\"", NumStr(H214((ToNum(cr_1542) * 0.86))), "\" fill=\"url(#m10in)\"/><rect x=\"-2.2\" y=\"-1.4\" width=\"4.4\" height=\"3\" rx=\"0.6\" fill=\"#fff1a8\" transform=\"rotate(-12)\"/><path d=\"M", NumStr(H214(((-ToNum(cr_1542)) * 0.6))), " ", NumStr(H214((ToNum(cr_1542) * 0.6))), "h3\" stroke=\"#a8761a\" stroke-width=\"0.35\"/>")));
}, 1, "cap", true))));
s_1503 = Add(s_1503, Call(cyl3_50, V.Undef, C_1500, Arr(((V)(BX_1482)), ((V)(0D)), ((V)(BWZ_1483))), Arr(((V)(BX_1482)), ((V)(9.5)), ((V)(BWZ_1483))), ((V)(7.5)), ((V)("#c8392f")), Lit(ref _sh[76], _ln[76], ((V)(13.5)), ((V)("gloss")), ((V)(1D)), ((V)(0.45)))));
rimP_1513 = Call(rep_18, V.Undef, ((V)(40D)), Fn((V _arrowThis1551, int _argc1544, V i_1550, V _a1547, V _a1548, V _a1549, V[] _rest1545) => {
MC[] _mc1553 = _mc;
double t_1552 = 0;
t_1552 = (((ToNum(i_1550) / 40D) * 2D) * PI_15);
return InvokeC(C_1500, "p", ref _mc1553[98], ((V)((BX_1482 + (13.5 * FdLibm.Cos(t_1552))))), ((V)(9.5)), ((V)((BWZ_1483 + (13.5 * FdLibm.Sin(t_1552))))));
return default;
}, 1, "", true));
s_1503 = ((V)(JsStrBuf.Begin().V(s_1503).S(string.Concat("<path d=\"", ToStr(Call(pth_28, V.Undef, rimP_1513)), "\" fill=\"#6e1a14\"/><path d=\"", ToStr(Call(pth_28, V.Undef, rimP_1513)), "\" fill=\"url(#m10in)\"/>")).End()));
heap_1514 = InvokeC(Call(rep_18, V.Undef, ((V)(46D)), Fn((V _arrowThis1570, int _argc1564, V _a1566, V _a1567, V _a1568, V _a1569, V[] _rest1565) => {
double a_1571 = 0;
double d_1572 = 0;
double x_1573 = 0;
double z_1574 = 0;
a_1571 = ((ToNum(Call(R_1502, V.Undef)) * 2D) * PI_15);
d_1572 = (System.Math.Sqrt(ToNum(Call(R_1502, V.Undef))) * 11.6);
x_1573 = (BX_1482 + (d_1572 * FdLibm.Cos(a_1571)));
z_1574 = (BWZ_1483 + (d_1572 * FdLibm.Sin(a_1571)));
return Lit(ref _sh[77], _ln[77], ((V)(x_1573)), ((V)(z_1574)), ((V)(((9.4 + (4.6 * (1D - Pow((d_1572 / 12.5), 2D)))) + (ToNum(Call(R_1502, V.Undef)) * 1.2)))), ((V)((ToNum(Call(R_1502, V.Undef)) * 360D))));
return default;
}, 0, "", true)), "sort", ref _mc1526[99], Fn((V _arrowThis1562, int _argc1554, V a_1560, V b_1561, V _a1558, V _a1559, V[] _rest1555) => {
IC[] _ic1563 = _ic;
return ((V)((ToNum(Add(GetC(a_1560, "z", ref _ic1563[120]), ((V)((ToNum(GetC(a_1560, "y", ref _ic1563[121])) * 0.3))))) - ToNum(Add(GetC(b_1561, "z", ref _ic1563[122]), ((V)((ToNum(GetC(b_1561, "y", ref _ic1563[123])) * 0.3))))))));
}, 2, "", true));
InvokeC(heap_1514, "forEach", ref _mc1526[100], Fn((V _arrowThis1582, int _argc1575, V q_1581, V _a1578, V _a1579, V _a1580, V[] _rest1576) => {
IC[] _ic1583 = _ic;
return (s_1503 = Add(s_1503, Call(puffAt_60, V.Undef, C_1500, Arr(GetC(q_1581, "x", ref _ic1583[124]), GetC(q_1581, "y", ref _ic1583[125]), GetC(q_1581, "z", ref _ic1583[126])), ((V)((0.95 + (ToNum(Call(R_1502, V.Undef)) * 0.25)))), GetC(q_1581, "r", ref _ic1583[127]))));
}, 1, "", true));
rimF_1515 = Call(rep_18, V.Undef, ((V)(21D)), Fn((V _arrowThis1591, int _argc1584, V i_1590, V _a1587, V _a1588, V _a1589, V[] _rest1585) => {
MC[] _mc1593 = _mc;
double t_1592 = 0;
t_1592 = ((ToNum(i_1590) / 20D) * PI_15);
return InvokeC(C_1500, "p", ref _mc1593[101], ((V)((BX_1482 + (13.5 * FdLibm.Cos(t_1592))))), ((V)(9.5)), ((V)((BWZ_1483 + (13.5 * FdLibm.Sin(t_1592))))));
return default;
}, 1, "", true));
s_1503 = ((V)(JsStrBuf.Begin().V(s_1503).S(string.Concat("<path d=\"M", ToStr(InvokeC(InvokeC(rimF_1515, "map", ref _mc1526[102], P2_19), "join", ref _mc1526[103], ((V)("L")))), "\" stroke=\"#e45a4e\" stroke-width=\"1.1\" fill=\"none\" stroke-linecap=\"round\"/><path d=\"M", ToStr(InvokeC(InvokeC(rimF_1515, "map", ref _mc1526[104], P2_19), "join", ref _mc1526[105], ((V)("L")))), "\" stroke=\"#ffffff\" stroke-opacity=\"0.35\" stroke-width=\"0.4\" fill=\"none\" transform=\"translate(0 -0.4)\"/>")).End()));
m0_1516 = InvokeC(C_1500, "p", ref _mc1526[106], ((V)(0D)), ((V)(17.8)), ((V)((BZ_1479 + 14.4))));
s_1503 = Add(s_1503, InvokeC(Call(rep_18, V.Undef, ((V)(6D)), Fn((V _arrowThis1601, int _argc1594, V i_1600, V _a1597, V _a1598, V _a1599, V[] _rest1595) => {
MC[] _mc1606 = _mc;
IC[] _ic1607 = _ic;
V e_1602 = default;
V c_1603 = default;
double d_1604 = 0;
double b_1605 = 0;
e_1602 = InvokeC(C_1500, "p", ref _mc1606[107], ((V)((BX_1482 + ((ToNum(Call(R_1502, V.Undef)) - 0.5) * 14D)))), ((V)((13.5 + (ToNum(Call(R_1502, V.Undef)) * 2D)))), ((V)((BWZ_1483 + ((ToNum(Call(R_1502, V.Undef)) - 0.5) * 12D)))));
c_1603 = Arr(((V)(((ToNum(Add(GetI(m0_1516, 0), GetI(e_1602, 0))) / 2D) + ((ToNum(Call(R_1502, V.Undef)) - 0.5) * 6D)))), ((V)(((Min(ToNum(GetI(m0_1516, 1)), ToNum(GetI(e_1602, 1))) - 6D) - (ToNum(Call(R_1502, V.Undef)) * 5D)))));
d_1604 = (0.9 + (ToNum(Call(R_1502, V.Undef)) * 0.5));
b_1605 = ((-ToNum(i_1600)) * 0.27);
return ((V)(string.Concat("<g opacity=\"0\"><animate attributeName=\"opacity\" values=\"0;1;1;0\" keyTimes=\"0;0.08;0.85;1\" dur=\"", NumStr(H640(d_1604)), "s\" begin=\"", NumStr(H640(b_1605)), "s\" repeatCount=\"indefinite\"/><animateMotion dur=\"", NumStr(H640(d_1604)), "s\" begin=\"", NumStr(H640(b_1605)), "s\" repeatCount=\"indefinite\" path=\"M", ToStr(Call(P2_19, V.Undef, m0_1516)), "Q", ToStr(Call(P2_19, V.Undef, c_1603)), " ", ToStr(Call(P2_19, V.Undef, e_1602)), "\"/><g transform=\"scale(", NumStr(H640(ToNum(GetC(C_1500, "k", ref _ic1607[128])))), ")\"><g>", ToStr(Call(at_34, V.Undef, ((V)("rotate")), ((V)(string.Concat("0;", NumStr((GtN(Call(R_1502, V.Undef), 0.5) ? 360D : (-360D)))))), ((V)((d_1604 * 0.9))))), ToStr(PUFF_59), "</g></g></g>")));
return default;
}, 1, "", true)), "join", ref _mc1526[108], ((V)(""))));
return Lit(ref _sh[78], _ln[78], DEF10_37, s_1503, InvokeC(C_1500, "bb", ref _mc1526[109], ((V)(8D))));
return default;
}, 1, "", true), ref _ic1608[129]);
return D_1484;
return default;
}, 1, "", true), ref _ic429[130]);
OPEN_61 = Fn((V _arrowThis1619, int _argc1609, V l_1615, V s_1616, V note_1617, V ex_1618, V[] _rest1610) => {
return Object_assign(Lit(ref _sh[79], _ln[79], ((V)("open")), ((V)(JsStrBuf.Begin().S("Open the ").V(l_1615).End())), ((V)(JsStrBuf.Begin().S("Close the ").V(l_1615).End())), s_1616, ((V)(JsStrBuf.Begin().S("Tap to open the ").V(l_1615).End())), ((V)("Opens")), note_1617), (ex_1618 is var _t1620 && Truthy(_t1620) ? _t1620 : NewObj(0).V));
}, 4, "", true);
SetC(RD_8, "SET10", Lit(ref _sh[87], _ln[87], Lit(ref _sh[80], _ln[80], ((V)("Wrinkled Bedsheet Projector Screen Tacked to Wall"))), Object_assign(Lit(ref _sh[81], _ln[81], ((V)("cool10"))), Call(OPEN_61, V.Undef, ((V)("lid")), ((V)("Lid open \u00b7 ice cold \u00b7 tap to close")), ((V)("A beaded white styrofoam cooler with molded bands, hand grips and a fitted lid. Tap it: the lid swings back onto its hinge edge, showing cans of soda buried in ice with two blue gel ice packs, and cold mist rolls out. Tap again to close it.")))), Lit(ref _sh[82], _ln[82], ((V)("plas10")), ((V)("A thick 42-inch piano-black plasma with a silver speaker strip, perforated grilles, a red standby light and a glossy glass screen. It hangs on a steel tilt bracket (rails and safety knobs peek out underneath) with its power cable dangling down the wall."))), Lit(ref _sh[83], _ln[83], ((V)("cproj10")), ((V)("A satin-white 1080p home projector hanging from a telescoping chrome ceiling pole on a spider cradle. Coated glass lens with focus ring, exhaust louvres, a control pad on top and a blinking status light."))), Lit(ref _sh[84], _ln[84], ((V)("sbar10")), ((V)("A fabric-wrapped 2.1 soundbar with top touch buttons and a row of status lights, plus a compact black subwoofer with an exposed driver and bass port. Tap it to play music: the woofer cone pumps and the lights dance."))), Lit(ref _sh[85], _ln[85], ((V)("popr10")), ((V)("Pops live")), ((V)("A red-and-white hot-air popper with a clear amber chute, a yellow butter cup on top and an ON/OFF rocker. Kernels whirl inside the chute and fluffy popcorn shoots out into a red bowl heaped with popcorn."))), Object_assign(Lit(ref _sh[86], _ln[86], ((V)("mfr10"))), Call(OPEN_61, V.Undef, ((V)("door")), ((V)("Door open \u00b7 cold light on \u00b7 tap to close")), ((V)("A glossy mint 6-can thermoelectric mini fridge with a recessed handle and a blue 4\u00b0C display. Tap it: the door swings open on its hinge to show two rows of three cans on a wire shelf, a spinning cooling fan and a cool blue glow. Tap again to close it."))))), ref _ic429[131]);
edit9_62 = GetC(RD_8, "edit", ref _ic429[132]);
SetC(RD_8, "edit", Fn((V _arrowThis1628, int _argc1621, V rows_1627, V _a1624, V _a1625, V _a1626, V[] _rest1622) => {
MC[] _mc1638 = _mc;
return InvokeC(Call(edit9_62, V.Undef, rows_1627), "map", ref _mc1638[110], Fn((V _arrowThis1636, int _argc1629, V r_1635, V _a1632, V _a1633, V _a1634, V[] _rest1630) => {
IC[] _ic1637 = _ic;
return (Truthy(GetK(GetC(RD_8, "SET10", ref _ic1637[135]), GetC(r_1635, "id", ref _ic1637[136]))) ? Object_assign(NewObj(0).V, r_1635, GetK(GetC(RD_8, "SET10", ref _ic1637[133]), GetC(r_1635, "id", ref _ic1637[134]))) : r_1635);
}, 1, "", true));
}, 1, "", true), ref _ic429[137]);
SetC(RD_8, "H10", NewObj(37).Put("PAT", PAT_46).Put("cam", cam_39).Put("box3", box3_48).Put("cyl3", cyl3_50).Put("sph", sph_51).Put("shadow", shadow_44).Put("tanF", tanF_43).Put("FR", FR_42).Put("flip", flip_53).Put("KV", KV_52).Put("easeA", easeA_54).Put("mist", mist_55).Put("lit", lit_40).Put("vis", vis_41).Put("yawA", yawA_45).Put("DEF10", DEF10_37).Put("can3", can3_58).Put("puffAt", puffAt_60).Put("PUFF", PUFF_59).Put("hull", hull_27).Put("pth", pth_28).Put("add", add_20).Put("sub", sub_21).Put("mul", mul_22).Put("dot", dot_23).Put("cross", cross_24).Put("nrm", nrm_25).Put("rng", rng_30).Put("isPlay", isPlay_31).Put("an", an_33).Put("at", at_34).Put("SPL", SPL_35).Put("f1", f1_16).Put("n4", n4_17).Put("rep", rep_18).Put("P2", P2_19).Put("FONT", FONT_36).V, ref _ic429[138]);
SetC(RD_8, "PLUS10", ((V)(1D)), ref _ic429[139]);
return default;
}, 0, "boot", false)), V.Undef);
        }
    }
}
