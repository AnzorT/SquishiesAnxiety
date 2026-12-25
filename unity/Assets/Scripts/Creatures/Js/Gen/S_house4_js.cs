// house4.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house4_js
    {

        // f1 (house4.js:10), called directly
        static double H883(double v_884) { return (Round((v_884 * 10D)) / 10D); }
        // edge0 (house4.js:9), called directly
        static double H955(double y_944) { return ((y_944 < 262D) ? (100D - (((y_944 - 100D) * 100D) / 162D)) : 0D); }
        static IC[] _ic; static MC[] _mc; static Shape[] _sh; static string[][] _ln;
        public static void Run()
        {
_ic = NewIC(265);
_mc = NewMC(134);
_sh = new Shape[67];
_ln = new string[][] {
new string[] { "q", "n" },
new string[] { "q", "n", "cap" },
new string[] { "q", "n", "cap" },
new string[] { "r" },
new string[] { "faces", "pts", "col", "soft", "shine", "org", "emit", "cv", "zb", "noOut", "part", "op", "mat", "scr", "tex", "texTop", "texO" },
new string[] { "id", "t", "c0", "c1" },
new string[] { "id", "t", "c0", "c1" },
new string[] { "id", "t", "c0", "c1" },
new string[] { "d", "f", "s", "w", "o" },
new string[] { "x", "z", "h", "m" },
new string[] { "S", "pts", "dep" },
new string[] { "length" },
new string[] { "back", "part", "front", "nf" },
new string[] { "S", "pts", "dep", "pe" },
new string[] { "P2", "n", "cap", "k" },
new string[] { "d", "f", "s", "w", "o" },
new string[] { "d", "f", "s", "w", "o" },
new string[] { "d", "f", "s", "w", "o" },
new string[] { "d", "f", "s", "w", "o" },
new string[] { "d", "f", "s", "w", "o" },
new string[] { "d", "f", "s", "w", "o" },
new string[] { "d", "f", "s", "w", "o" },
new string[] { "d", "f", "s", "w", "o" },
new string[] { "d", "f", "s", "w", "o" },
new string[] { "d", "f", "s", "w", "o" },
new string[] { "sh", "a", "b", "r", "n" },
new string[] { "x", "y", "a", "b", "d", "w", "h" },
new string[] { "d", "f" },
new string[] { "w", "h", "r", "m" },
new string[] { "x", "y", "w", "h" },
new string[] { "nf", "gids", "back", "part", "front", "glow", "shadow", "contact", "foot", "pv", "face", "screen", "bb", "vb" },
new string[] { "s", "e" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rings", "col" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rings", "col", "soft" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col", "shine" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rb", "rings", "col" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rings", "col" },
new string[] { "ax", "sh", "c", "a", "b", "th", "a0", "a1", "n", "rings", "col" },
new string[] { "ax", "sh", "c", "a", "b", "n", "rings", "col" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rings", "col", "soft" },
new string[] { "ax", "sh", "c", "a", "b", "r", "rings", "col", "soft" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "n" },
new string[] { "a", "b" },
new string[] { "a", "b" },
new string[] { "a", "b" },
new string[] { "a", "b" },
new string[] { "a", "b" },
new string[] { "w", "a", "b" },
new string[] { "w", "a", "b" },
new string[] { "w", "a", "b" },
new string[] { "w", "a", "b" },
new string[] { "a", "b", "aL", "aD", "bL", "bD", "w", "wD", "wL", "m", "c" },
new string[] { "wood", "fab", "metal", "paint" },
new string[] { "x2", "y2" },
new string[] { "x2", "y2" },
new string[] { "lin", "rad" },
new string[] { "x", "z", "h", "f", "k" },
new string[] { "x", "z", "inside" },
new string[] { "hx", "hz" },
new string[] { "ax", "sh", "c", "pts", "rings", "col" },
new string[] { "ax", "sh", "c", "pts", "rings", "col" },
new string[] { "solid", "box", "cush", "cyl", "ball", "slab", "slabX", "arcW", "disc", "pillowY", "pillowZ", "legs4", "quarters", "mix", "shade", "prism", "prismZ", "hull", "pathOf", "circ", "ell", "f1", "NEON", "CR", "WH", "MT", "GOLD" },
new string[] { "MDEFS", "matOf", "grads", "FS", "SA", "CA", "VW", "FY0", "FY1", "sAt", "edge", "edge0", "RM", "CAT", "render", "seatXY", "useXY", "half", "pal", "CACHE", "_GR", "K" }
};
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
IC[] _ic1352 = _ic;
double A_8 = 0;
double SA_9 = 0;
double CA_10 = 0;
double LN_11 = 0;
V LT_12 = default;
double VW_13 = 0;
double FY0_14 = 0;
double FY1_15 = 0;
V RM_16 = default;
double SK_17 = 0;
V sAt_18 = default;
V edge0_19 = default;
V edge_20 = default;
V f1_21 = default;
V hx_22 = default;
V th_23 = default;
V shade_24 = default;
V mix_25 = default;
V dot_26 = default;
V pathOf_27 = default;
V circ_28 = default;
V ell_29 = default;
V hull_30 = default;
V ring_31 = default;
V newell_32 = default;
V area2_33 = default;
V solid_34 = default;
V box_35 = default;
V cush_36 = default;
V cyl_37 = default;
V ball_38 = default;
V slab_39 = default;
V slabX_40 = default;
V arcW_41 = default;
V disc_42 = default;
V pillowY_43 = default;
V pillowZ_44 = default;
V legs4_45 = default;
V quarters_46 = default;
V CR_47 = default;
V WH_48 = default;
V MT_49 = default;
V GOLD_50 = default;
V NEON_51 = default;
V FAB_52 = default;
V WOOD_53 = default;
V pal_54 = default;
double FS_55 = 0;
V GR_56 = default;
V gref_57 = default;
V HSL_58 = default;
V MATC_59 = default;
V matOf_60 = default;
V TEX_61 = default;
V MDEFS_62 = default;
V grads_63 = default;
V CACHE_64 = default;
V render_65 = default;
V seatXY_66 = default;
V useXY_67 = default;
V half_68 = default;
V prism_69 = default;
V prismZ_70 = default;
V CAT_71 = default;
if (_self1.IsNullish) _self1 = GlobalV;
hull_30 = Fn((V _self72, int _argc73, V pts_79, V _a76, V _a77, V _a78, V[] _rest74) => {
MC[] _mc94 = _mc;
V p_80 = default;
V cr_81 = default;
V lo_82 = default;
V up_83 = default;
if (_self72.IsNullish) _self72 = GlobalV;
p_80 = InvokeC(InvokeC(pts_79, "slice", ref _mc94[0]), "sort", ref _mc94[1], Fn((V _arrowThis92, int _argc84, V a_90, V b_91, V _a88, V _a89, V[] _rest85) => {
return (((V)((ToNum(GetI(a_90, 0)) - ToNum(GetI(b_91, 0))))) is var _t93 && Truthy(_t93) ? _t93 : ((V)((ToNum(GetI(a_90, 1)) - ToNum(GetI(b_91, 1))))));
}, 2, "", true));
if (LtN(GetLen(p_80), 3D)) {
return p_80;
}
cr_81 = Fn((V _arrowThis104, int _argc95, V o_101, V a_102, V b_103, V _a100, V[] _rest96) => {
return ((V)((((ToNum(GetI(a_102, 0)) - ToNum(GetI(o_101, 0))) * (ToNum(GetI(b_103, 1)) - ToNum(GetI(o_101, 1)))) - ((ToNum(GetI(a_102, 1)) - ToNum(GetI(o_101, 1))) * (ToNum(GetI(b_103, 0)) - ToNum(GetI(o_101, 0)))))));
}, 3, "", true);
lo_82 = Arr();
up_83 = Arr();
{
foreach (V _k105 in new JsIter(p_80)) {
V q_106 = default;
q_106 = _k105;
while ((GeN(GetLen(lo_82), 2D) && LeN(Call(cr_81, V.Undef, GetIdx(lo_82, (ToNum(GetLen(lo_82)) - 2D)), GetIdx(lo_82, (ToNum(GetLen(lo_82)) - 1D)), q_106), 0D))) {
InvokeC(lo_82, "pop", ref _mc94[2]);
}
PushC(lo_82, ref _mc94[3], q_106);
}
}
{
double i_107 = 0;
i_107 = (ToNum(GetLen(p_80)) - 1D);
while (true) {
if (!((i_107 >= 0D))) break;
V q_109 = default;
q_109 = GetIdx(p_80, i_107);
while ((GeN(GetLen(up_83), 2D) && LeN(Call(cr_81, V.Undef, GetIdx(up_83, (ToNum(GetLen(up_83)) - 2D)), GetIdx(up_83, (ToNum(GetLen(up_83)) - 1D)), q_109), 0D))) {
InvokeC(up_83, "pop", ref _mc94[4]);
}
PushC(up_83, ref _mc94[5], q_109);
i_107--;
}
}
InvokeC(up_83, "pop", ref _mc94[6]);
InvokeC(lo_82, "pop", ref _mc94[7]);
return InvokeC(lo_82, "concat", ref _mc94[8], up_83);
return default;
}, 1, "hull", false);
ring_31 = Fn((V _self110, int _argc111, V o_117, V ins_118, V sc_119, V _a116, V[] _rest112) => {
MC[] _mc137 = _mc;
IC[] _ic126 = _ic;
double Aa_120 = 0;
double Bb_121 = 0;
double rt_122 = 0;
double rb_123 = 0;
double S_124 = 0;
V r_125 = default;
if (_self110.IsNullish) _self110 = GlobalV;
if (SEqS(GetC(o_117, "sh", ref _ic126[0]), "poly")) {
V P_127 = default;
double A_128 = 0;
P_127 = InvokeC(GetC(o_117, "pts", ref _ic126[1]), "map", ref _mc137[9], FnTup((V _arrowThis136, int _argc129, V p_135, V _a132, V _a133, V _a134, V[] _rest130) => {
return new Tup(((V)((ToNum(GetI(p_135, 0)) * ToNum(sc_119)))), ((V)((ToNum(GetI(p_135, 1)) * ToNum(sc_119)))));
}, 1, "", true));
A_128 = 0D;
{
double i_138 = 0;
i_138 = 0D;
while (true) {
if (!(Lt(((V)(i_138)), GetLen(P_127)))) break;
double j_140 = 0;
j_140 = ((i_138 + 1D) % ToNum(GetLen(P_127)));
A_128 = (A_128 + ((ToNum(GetI(GetIdx(P_127, i_138), 0)) * ToNum(GetI(GetIdx(P_127, j_140), 1))) - (ToNum(GetI(GetIdx(P_127, j_140), 0)) * ToNum(GetI(GetIdx(P_127, i_138), 1)))));
i_138++;
}
}
if ((A_128 < 0D)) {
P_127 = InvokeC(P_127, "reverse", ref _mc137[10]);
}
return P_127;
}
if (SEqS(GetC(o_117, "sh", ref _ic126[2]), "arc")) {
V N_141 = default;
V @out_142 = default;
V inn_143 = default;
N_141 = (GetC(o_117, "n", ref _ic126[3]) is var _t144 && Truthy(_t144) ? _t144 : ((V)(6D)));
@out_142 = Arr();
inn_143 = Arr();
{
double i_145 = 0;
i_145 = 0D;
while (true) {
if (!(Le(((V)(i_145)), N_141))) break;
V t_147 = default;
t_147 = Add(GetC(o_117, "a0", ref _ic126[4]), ((V)((((ToNum(GetC(o_117, "a1", ref _ic126[5])) - ToNum(GetC(o_117, "a0", ref _ic126[6]))) * i_145) / ToNum(N_141)))));
PushC(@out_142, ref _mc137[11], Arr(((V)((ToNum(GetC(o_117, "a", ref _ic126[7])) * FdLibm.Cos(ToNum(t_147))))), ((V)((ToNum(GetC(o_117, "b", ref _ic126[8])) * FdLibm.Sin(ToNum(t_147)))))));
PushC(inn_143, ref _mc137[12], Arr(((V)(((ToNum(GetC(o_117, "a", ref _ic126[9])) - ToNum(GetC(o_117, "th", ref _ic126[10]))) * FdLibm.Cos(ToNum(t_147))))), ((V)(((ToNum(GetC(o_117, "b", ref _ic126[11])) - ToNum(GetC(o_117, "th", ref _ic126[12]))) * FdLibm.Sin(ToNum(t_147)))))));
i_145++;
}
}
return InvokeC(@out_142, "concat", ref _mc137[14], InvokeC(inn_143, "reverse", ref _mc137[13]));
}
Aa_120 = Max(0.05, ((ToNum(GetC(o_117, "a", ref _ic126[13])) - ToNum(ins_118)) * ToNum(sc_119)));
Bb_121 = Max(0.05, ((ToNum(GetC(o_117, "b", ref _ic126[14])) - ToNum(ins_118)) * ToNum(sc_119)));
if (SEqS(GetC(o_117, "sh", ref _ic126[15]), "el")) {
V N_148 = default;
V r_149 = default;
N_148 = (GetC(o_117, "n", ref _ic126[16]) is var _t150 && Truthy(_t150) ? _t150 : ((V)(16D)));
r_149 = Arr();
{
double i_151 = 0;
i_151 = 0D;
while (true) {
if (!(Lt(((V)(i_151)), N_148))) break;
double t_153 = 0;
t_153 = (((i_151 / ToNum(N_148)) * 2D) * System.Math.PI);
PushC(r_149, ref _mc137[15], Arr(((V)((Aa_120 * FdLibm.Cos(t_153)))), ((V)((Bb_121 * FdLibm.Sin(t_153))))));
i_151++;
}
}
return r_149;
}
rt_122 = Max(0D, Min(((ToNum((GetC(o_117, "r", ref _ic126[17]) is var _t154 && Truthy(_t154) ? _t154 : ((V)(0D)))) - ToNum(ins_118)) * ToNum(sc_119)), Aa_120, Bb_121));
rb_123 = Max(0D, Min(((ToNum(((GetC(o_117, "rb", ref _ic126[18]) is var _t155 && !_t155.IsNullish ? _t155 : GetC(o_117, "r", ref _ic126[19])) is var _t156 && !_t156.IsNullish ? _t156 : ((V)(0D)))) - ToNum(ins_118)) * ToNum(sc_119)), Aa_120, Bb_121));
S_124 = 5D;
r_125 = Arr();
InvokeC(Arr(Arr(((V)(Aa_120)), ((V)(Bb_121)), ((V)(0D)), ((V)(rt_122))), Arr(((V)((-Aa_120))), ((V)(Bb_121)), ((V)(90D)), ((V)(rt_122))), Arr(((V)((-Aa_120))), ((V)((-Bb_121))), ((V)(180D)), ((V)(rb_123))), Arr(((V)(Aa_120)), ((V)((-Bb_121))), ((V)(270D)), ((V)(rb_123)))), "forEach", ref _mc137[17], Fn((V _arrowThis172, int _argc157, V _a159, V _a160, V _a161, V _a162, V[] _rest158) => {
MC[] _mc178 = _mc;
double ox_173 = 0;
double oy_174 = 0;
V cx_165 = default;
V cy_167 = default;
V a0_169 = default;
V R_171 = default;
{ V _t163 = ListOf(_a159);
{ V _t164 = GetIdx(_t163, 0D);
cx_165 = _t164; }
{ V _t166 = GetIdx(_t163, 1D);
cy_167 = _t166; }
{ V _t168 = GetIdx(_t163, 2D);
a0_169 = _t168; }
{ V _t170 = GetIdx(_t163, 3D);
R_171 = _t170; }
}
ox_173 = (ToNum(cx_165) - (Sign(ToNum(cx_165)) * ToNum(R_171)));
oy_174 = (ToNum(cy_167) - (Sign(ToNum(cy_167)) * ToNum(R_171)));
{
double i_175 = 0;
i_175 = 0D;
while (true) {
if (!((i_175 <= S_124))) break;
double t_177 = 0;
t_177 = ((ToNum(Add(a0_169, ((V)(((90D * i_175) / S_124))))) * System.Math.PI) / 180D);
PushC(r_125, ref _mc178[16], Arr(((V)((ox_173 + (ToNum(R_171) * FdLibm.Cos(t_177))))), ((V)((oy_174 + (ToNum(R_171) * FdLibm.Sin(t_177)))))));
i_175++;
}
}
return default;
}, 1, "", true));
return r_125;
return default;
}, 3, "ring", false);
newell_32 = Fn((V _self179, int _argc180, V q_186, V _a183, V _a184, V _a185, V[] _rest181) => {
V n_187 = default;
if (_self179.IsNullish) _self179 = GlobalV;
n_187 = Arr(((V)(0D)), ((V)(0D)), ((V)(0D)));
{
double i_188 = 0;
i_188 = 0D;
while (true) {
if (!(Lt(((V)(i_188)), GetLen(q_186)))) break;
V a_190 = default;
V b_191 = default;
a_190 = GetIdx(q_186, i_188);
b_191 = GetIdx(q_186, ((i_188 + 1D) % ToNum(GetLen(q_186))));
OpSetK(n_187, ((V)(0D)), 0, ((V)(((ToNum(GetI(a_190, 1)) - ToNum(GetI(b_191, 1))) * ToNum(Add(GetI(a_190, 2), GetI(b_191, 2)))))));
OpSetK(n_187, ((V)(1D)), 0, ((V)(((ToNum(GetI(a_190, 2)) - ToNum(GetI(b_191, 2))) * ToNum(Add(GetI(a_190, 0), GetI(b_191, 0)))))));
OpSetK(n_187, ((V)(2D)), 0, ((V)(((ToNum(GetI(a_190, 0)) - ToNum(GetI(b_191, 0))) * ToNum(Add(GetI(a_190, 1), GetI(b_191, 1)))))));
i_188++;
}
}
return n_187;
return default;
}, 1, "newell", false);
solid_34 = Fn((V _self192, int _argc193, V o_199, V _a196, V _a197, V _a198, V[] _rest194) => {
MC[] _mc245 = _mc;
IC[] _ic213 = _ic;
V ax_200 = default;
V cu_201 = default;
V cv_202 = default;
V yw_203 = default;
double cy_204 = 0;
double sy_205 = 0;
V m3_206 = default;
V n3_207 = default;
V axis_208 = default;
V R2_209 = default;
V R3_210 = default;
V faces_211 = default;
double l_212 = 0;
if (_self192.IsNullish) _self192 = GlobalV;
ax_200 = (GetC(o_199, "ax", ref _ic213[20]) is var _t214 && Truthy(_t214) ? _t214 : ((V)("y")));
cu_201 = GetI(GetC(o_199, "c", ref _ic213[21]), 0);
cv_202 = GetI(GetC(o_199, "c", ref _ic213[22]), 1);
yw_203 = (GetC(o_199, "yaw", ref _ic213[23]) is var _t215 && Truthy(_t215) ? _t215 : ((V)(0D)));
cy_204 = FdLibm.Cos(ToNum(yw_203));
sy_205 = FdLibm.Sin(ToNum(yw_203));
m3_206 = FnTup((V _arrowThis225, int _argc216, V u_222, V v_223, V t_224, V _a221, V[] _rest217) => {
return (SEqS(ax_200, "y") ? new Tup(((V)((ToNum(Add(cu_201, ((V)((ToNum(u_222) * cy_204))))) - (ToNum(v_223) * sy_205)))), t_224, Add(Add(cv_202, ((V)((ToNum(u_222) * sy_205)))), ((V)((ToNum(v_223) * cy_204))))) : (SEqS(ax_200, "z") ? new Tup(Add(cu_201, u_222), Add(cv_202, v_223), t_224) : new Tup(t_224, Add(cv_202, v_223), Add(cu_201, u_222))));
}, 3, "", true);
n3_207 = FnTup((V _arrowThis234, int _argc226, V u_232, V v_233, V _a230, V _a231, V[] _rest227) => {
return (SEqS(ax_200, "y") ? new Tup(((V)(((ToNum(u_232) * cy_204) - (ToNum(v_233) * sy_205)))), ((V)(0D)), ((V)(((ToNum(u_232) * sy_205) + (ToNum(v_233) * cy_204))))) : (SEqS(ax_200, "z") ? new Tup(u_232, v_233, ((V)(0D))) : new Tup(((V)(0D)), v_233, u_232)));
}, 2, "", true);
axis_208 = (SEqS(ax_200, "y") ? Arr(((V)(0D)), ((V)(1D)), ((V)(0D))) : (SEqS(ax_200, "z") ? Arr(((V)(0D)), ((V)(0D)), ((V)(1D))) : Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))));
R2_209 = InvokeC(GetC(o_199, "rings", ref _ic213[24]), "map", ref _mc245[18], Fn((V _arrowThis242, int _argc235, V r_241, V _a238, V _a239, V _a240, V[] _rest236) => {
return Call(ring_31, V.Undef, o_199, (GetI(r_241, 1) is var _t243 && Truthy(_t243) ? _t243 : ((V)(0D))), (GetI(r_241, 2) is var _t244 && !_t244.IsNullish ? _t244 : ((V)(1D))));
}, 1, "", true));
R3_210 = InvokeC(GetC(o_199, "rings", ref _ic213[25]), "map", ref _mc245[20], Fn((V _arrowThis254, int _argc246, V r_252, V k_253, V _a250, V _a251, V[] _rest247) => {
MC[] _mc267 = _mc;
return InvokeC(GetK(R2_209, k_253), "map", ref _mc267[19], FnTup((V _arrowThis266, int _argc255, V _a257, V _a258, V _a259, V _a260, V[] _rest256) => {
V u_263 = default;
V v_265 = default;
{ V _t261 = ListOf(_a257);
{ V _t262 = GetIdx(_t261, 0D);
u_263 = _t262; }
{ V _t264 = GetIdx(_t261, 1D);
v_265 = _t264; }
}
return CallT(m3_206, V.Undef, u_263, v_265, GetI(r_252, 0));
}, 1, "", true));
}, 2, "", true));
faces_211 = Arr();
{
double k_268 = 0;
k_268 = 0D;
while (true) {
if (!((k_268 < (ToNum(GetLen(R3_210)) - 1D)))) break;
V a_270 = default;
V b_271 = default;
V a2_272 = default;
V b2_273 = default;
V N_274 = default;
a_270 = GetIdx(R3_210, k_268);
b_271 = GetIdx(R3_210, (k_268 + 1D));
a2_272 = GetIdx(R2_209, k_268);
b2_273 = GetIdx(R2_209, (k_268 + 1D));
N_274 = GetLen(a_270);
{
double i_275 = 0;
i_275 = 0D;
while (true) {
if (!(Lt(((V)(i_275)), N_274))) break;
double j_277 = 0;
V q_278 = default;
V nn_279 = default;
double L_280 = 0;
double du_281 = 0;
double dv_282 = 0;
j_277 = ((i_275 + 1D) % ToNum(N_274));
q_278 = Arr(GetIdx(a_270, i_275), GetIdx(a_270, j_277), GetIdx(b_271, j_277), GetIdx(b_271, i_275));
nn_279 = Call(newell_32, V.Undef, q_278);
L_280 = Hypot(ToNum(GetI(nn_279, 0)), ToNum(GetI(nn_279, 1)), ToNum(GetI(nn_279, 2)));
if ((L_280 < 0.02)) {
goto _cont276;
}
nn_279 = InvokeC(nn_279, "map", ref _mc245[21], Fn((V _arrowThis290, int _argc283, V v_289, V _a286, V _a287, V _a288, V[] _rest284) => {
return ((V)((ToNum(v_289) / L_280)));
}, 1, "", true));
du_281 = (ToNum(GetI(GetIdx(a2_272, j_277), 0)) - ToNum(GetI(GetIdx(a2_272, i_275), 0)));
dv_282 = (ToNum(GetI(GetIdx(a2_272, j_277), 1)) - ToNum(GetI(GetIdx(a2_272, i_275), 1)));
if (((System.Math.Abs(du_281) + System.Math.Abs(dv_282)) < 0.000001)) {
du_281 = (ToNum(GetI(GetIdx(b2_273, j_277), 0)) - ToNum(GetI(GetIdx(b2_273, i_275), 0)));
dv_282 = (ToNum(GetI(GetIdx(b2_273, j_277), 1)) - ToNum(GetI(GetIdx(b2_273, i_275), 1)));
}
if (LtN(Call(dot_26, V.Undef, nn_279, Call(n3_207, V.Undef, ((V)(dv_282)), ((V)((-du_281))))), 0D)) {
nn_279 = InvokeC(nn_279, "map", ref _mc245[22], Fn((V _arrowThis298, int _argc291, V v_297, V _a294, V _a295, V _a296, V[] _rest292) => {
return ((V)((-ToNum(v_297))));
}, 1, "", true));
}
PushC(faces_211, ref _mc245[23], Lit(ref _sh[0], _ln[0], q_278, nn_279));
_cont276: ;
i_275++;
}
}
k_268++;
}
}
if (GtN(Call(area2_33, V.Undef, GetI(R2_209, 0)), 0.5)) {
PushC(faces_211, ref _mc245[25], Lit(ref _sh[1], _ln[1], GetI(R3_210, 0), InvokeC(axis_208, "map", ref _mc245[24], Fn((V _arrowThis306, int _argc299, V v_305, V _a302, V _a303, V _a304, V[] _rest300) => {
return ((V)((-ToNum(v_305))));
}, 1, "", true)), ((V)(1D))));
}
l_212 = (ToNum(GetLen(R2_209)) - 1D);
if (GtN(Call(area2_33, V.Undef, GetIdx(R2_209, l_212)), 0.5)) {
PushC(faces_211, ref _mc245[26], Lit(ref _sh[2], _ln[2], GetIdx(R3_210, l_212), axis_208, ((V)(2D))));
}
return Lit(ref _sh[4], _ln[4], faces_211, InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(R3_210).V), GetC(o_199, "col", ref _ic213[26]), GetC(o_199, "soft", ref _ic213[27]), GetC(o_199, "shine", ref _ic213[28]), GetC(o_199, "org", ref _ic213[29]), GetC(o_199, "emit", ref _ic213[30]), ((V)(((SEqS(GetC(o_199, "sh", ref _ic213[31]), "arc") || SEqN(GetC(o_199, "cv", ref _ic213[32]), 0D)) ? 0D : 1D))), (GetC(o_199, "zb", ref _ic213[33]) is var _t307 && Truthy(_t307) ? _t307 : ((V)(0D))), GetC(o_199, "noOut", ref _ic213[34]), GetC(o_199, "part", ref _ic213[35]), GetC(o_199, "op", ref _ic213[36]), GetC(o_199, "mat", ref _ic213[37]), (Truthy(GetC(o_199, "scr", ref _ic213[39])) ? Lit(ref _sh[3], _ln[3], (GetC(o_199, "r", ref _ic213[38]) is var _t308 && Truthy(_t308) ? _t308 : ((V)(0D)))) : V.Null), GetC(o_199, "tex", ref _ic213[40]), GetC(o_199, "texTop", ref _ic213[41]), GetC(o_199, "texO", ref _ic213[42]));
return default;
}, 1, "solid", false);
gref_57 = Fn((V _self309, int _argc310, V t_316, V col_317, V set_318, V _a315, V[] _rest311) => {
MC[] _mc320 = _mc;
V id_319 = default;
if (_self309.IsNullish) _self309 = GlobalV;
id_319 = ((V)(JsStrBuf.Begin().S("h").V(t_316).V(InvokeC(col_317, "replace", ref _mc320[27], ((V)("#")), ((V)("")))).End()));
if (!(Truthy(InvokeC(GR_56, "has", ref _mc320[28], id_319)))) {
InvokeC(GR_56, "set", ref _mc320[29], id_319, (SEqS(t_316, "S") ? Lit(ref _sh[5], _ln[5], id_319, t_316, Call(shade_24, V.Undef, col_317, ((V)(1.1))), Call(shade_24, V.Undef, col_317, ((V)(0.7)))) : (SEqS(t_316, "T") ? Lit(ref _sh[6], _ln[6], id_319, t_316, Call(shade_24, V.Undef, col_317, ((V)(1.22))), Call(shade_24, V.Undef, col_317, ((V)(1.02)))) : Lit(ref _sh[7], _ln[7], id_319, t_316, Call(shade_24, V.Undef, col_317, ((V)(1.3))), Call(shade_24, V.Undef, col_317, ((V)(0.66)))))));
}
InvokeC(set_318, "add", ref _mc320[30], id_319);
return ((V)(JsStrBuf.Begin().S("url(#").V(id_319).S(")").End()));
return default;
}, 3, "gref", false);
render_65 = Fn((V _self321, int _argc322, V t_328, V rot_329, V ci_330, V v_331, V[] _rest323) => {
MC[] _mc373 = _mc;
IC[] _ic376 = _ic;
V key_332 = default;
V hit_333 = default;
V D_334 = default;
V sol_335 = default;
double tr_336 = 0;
double c_337 = 0;
double s_338 = 0;
V Z_339 = default;
V Rn_340 = default;
V Rf_341 = default;
V R_342 = default;
V pr_343 = default;
V gs_344 = default;
V hi_345 = default;
V sd_346 = default;
V SQ_347 = default;
double vwx_348 = 0;
double vwz_349 = 0;
V inFr_350 = default;
V KID_351 = default;
V roots_352 = default;
double nf_353 = 0;
V list_354 = default;
V @out_355 = default;
V x0_356 = default;
V y0_357 = default;
V x1_358 = default;
V y1_359 = default;
V grow_360 = default;
V FR_361 = default;
V fpR_362 = default;
V shP_363 = default;
V ftP_364 = default;
V ctP_365 = default;
V face_366 = default;
V glow_367 = default;
V G_368 = default;
V pv_369 = default;
V screen_370 = default;
V res_371 = default;
if (_self321.IsNullish) _self321 = GlobalV;
key_332 = ((V)(JsStrBuf.Begin().V(t_328).S("|").V(rot_329).S("|").V(ci_330).S("|").V((v_331 is var _t372 && Truthy(_t372) ? _t372 : ((V)("")))).End()));
hit_333 = InvokeC(CACHE_64, "get", ref _mc373[31], key_332);
if (Truthy(hit_333)) {
return hit_333;
}
D_334 = GetK(CAT_71, t_328);
if (!(Truthy(D_334))) {
return V.Null;
}
sol_335 = InvokeC(D_334, "build", ref _mc373[32], Call(pal_54, V.Undef, D_334, (ci_330 is var _t374 && Truthy(_t374) ? _t374 : ((V)(0D)))), (v_331 is var _t375 && Truthy(_t375) ? _t375 : ((V)(""))));
tr_336 = ((ToNum(rot_329) * System.Math.PI) / 180D);
c_337 = FdLibm.Cos(tr_336);
s_338 = FdLibm.Sin(tr_336);
Z_339 = (GetC(D_334, "zs", ref _ic376[43]) is var _t377 && Truthy(_t377) ? _t377 : ((V)(1D)));
Rn_340 = FnTup((V _arrowThis385, int _argc378, V p_384, V _a381, V _a382, V _a383, V[] _rest379) => {
return new Tup(((V)(((ToNum(GetI(p_384, 0)) * c_337) + (ToNum(GetI(p_384, 2)) * s_338)))), GetI(p_384, 1), ((V)((((-ToNum(GetI(p_384, 0))) * s_338) + (ToNum(GetI(p_384, 2)) * c_337)))));
}, 1, "", true);
Rf_341 = FnTup((V _arrowThis393, int _argc386, V p_392, V _a389, V _a390, V _a391, V[] _rest387) => {
return new Tup(((V)((((ToNum(GetI(p_392, 0)) * c_337) + (ToNum(GetI(p_392, 2)) * s_338)) * FS_55))), ((V)((ToNum(GetI(p_392, 1)) * FS_55))), ((V)(((((-ToNum(GetI(p_392, 0))) * s_338) + (ToNum(GetI(p_392, 2)) * c_337)) * FS_55))));
}, 1, "", true);
R_342 = FnTup((V _arrowThis401, int _argc394, V p_400, V _a397, V _a398, V _a399, V[] _rest395) => {
return new Tup(((V)(((((ToNum(GetI(p_400, 0)) * c_337) + (ToNum(GetI(p_400, 2)) * s_338)) * FS_55) * ToNum(Z_339)))), ((V)(((ToNum(GetI(p_400, 1)) * FS_55) * ToNum(Z_339)))), ((V)((((((-ToNum(GetI(p_400, 0))) * s_338) + (ToNum(GetI(p_400, 2)) * c_337)) * FS_55) * ToNum(Z_339)))));
}, 1, "", true);
pr_343 = FnTup((V _arrowThis409, int _argc402, V p_408, V _a405, V _a406, V _a407, V[] _rest403) => {
return new Tup(GetI(p_408, 0), ((V)(((ToNum(GetI(p_408, 2)) * SA_9) - (ToNum(GetI(p_408, 1)) * CA_10)))));
}, 1, "", true);
gs_344 = New(GV("Set", ref _ic376[44]));
hi_345 = Fn((V _arrowThis419, int _argc410, V P_416, V L_417, V o_418, V _a415, V[] _rest411) => {
MC[] _mc434 = _mc;
double a_420 = 0;
double b_421 = 0;
double cc_422 = 0;
double d_423 = 0;
double w_424 = 0;
double hh_425 = 0;
a_420 = 1000000000D;
b_421 = 1000000000D;
cc_422 = (-1000000000D);
d_423 = (-1000000000D);
InvokeC(P_416, "forEach", ref _mc434[33], Fn((V _arrowThis433, int _argc426, V q_432, V _a429, V _a430, V _a431, V[] _rest427) => {
a_420 = Min(a_420, ToNum(GetI(q_432, 0)));
cc_422 = Max(cc_422, ToNum(GetI(q_432, 0)));
b_421 = Min(b_421, ToNum(GetI(q_432, 1)));
d_423 = Max(d_423, ToNum(GetI(q_432, 1)));
return default;
}, 1, "", true));
w_424 = (cc_422 - a_420);
hh_425 = (d_423 - b_421);
if (((w_424 < 8D) || ((ToNum(Call(area2_33, V.Undef, P_416)) / 2D) < ((w_424 * hh_425) * 0.5)))) {
return default;
}
PushC(L_417, ref _mc434[34], Lit(ref _sh[8], _ln[8], Call(ell_29, V.Undef, ((V)((a_420 + (w_424 * 0.36)))), ((V)((b_421 + (hh_425 * 0.32)))), ((V)((w_424 * 0.24))), ((V)((hh_425 * 0.18)))), ((V)("url(#hiW)")), ((V)("none")), ((V)(0D)), o_418));
return default;
}, 3, "", true);
sd_346 = V.Null;
if (Truthy(GetC(D_334, "inside", ref _ic376[45]))) {
Tup q_435 = default;
q_435 = CallT(R_342, V.Undef, GetC(D_334, "inside", ref _ic376[46]));
sd_346 = ((V)(((ToNum(q_435.Get(1)) * SA_9) + (ToNum(q_435.Get(2)) * CA_10))));
}
SQ_347 = (Truthy((((((sd_346.IsNullish && !(Truthy(GetC(D_334, "roam", ref _ic376[53])))) && !(Truthy(GetC(D_334, "noFront", ref _ic376[54])))) ? V.True : V.False) is var _t446 && !Truthy(_t446) ? _t446 : GetC(D_334, "seats", ref _ic376[55])) is var _t447 && !Truthy(_t447) ? _t447 : GetLen(GetC(D_334, "seats", ref _ic376[56])))) ? InvokeC(GetC(D_334, "seats", ref _ic376[52]), "map", ref _mc373[35], Fn((V _arrowThis443, int _argc436, V q_442, V _a439, V _a440, V _a441, V[] _rest437) => {
IC[] _ic444 = _ic;
return Lit(ref _sh[9], _ln[9], GetC(q_442, "x", ref _ic444[47]), GetC(q_442, "z", ref _ic444[48]), GetC(q_442, "h", ref _ic444[49]), ((V)((SEqS((GetC(q_442, "k", ref _ic444[50]) is var _t445 && Truthy(_t445) ? _t445 : GetC(D_334, "act", ref _ic444[51])), "nap") ? 34D : 8D))));
}, 1, "", true)) : V.Null);
vwx_348 = (-s_338);
vwz_349 = c_337;
inFr_350 = Fn((V _arrowThis455, int _argc448, V B_454, V _a451, V _a452, V _a453, V[] _rest449) => {
MC[] _mc470 = _mc;
IC[] _ic471 = _ic;
double cx_456 = 0;
double cz_457 = 0;
V q_458 = default;
double bd_459 = 0;
if ((!(Truthy(SQ_347)) || !(Truthy(B_454)))) {
return (false ? V.True : V.False);
}
cx_456 = (ToNum(Add(GetI(B_454, 0), GetI(B_454, 1))) / 2D);
cz_457 = (ToNum(Add(GetI(B_454, 4), GetI(B_454, 5))) / 2D);
q_458 = GetI(SQ_347, 0);
bd_459 = 1000000000000000000D;
InvokeC(SQ_347, "forEach", ref _mc470[36], Fn((V _arrowThis467, int _argc460, V p_466, V _a463, V _a464, V _a465, V[] _rest461) => {
IC[] _ic469 = _ic;
double d_468 = 0;
d_468 = (((ToNum(GetC(p_466, "x", ref _ic469[57])) - cx_456) * (ToNum(GetC(p_466, "x", ref _ic469[58])) - cx_456)) + ((ToNum(GetC(p_466, "z", ref _ic469[59])) - cz_457) * (ToNum(GetC(p_466, "z", ref _ic469[60])) - cz_457)));
if ((d_468 < bd_459)) {
bd_459 = d_468;
q_458 = p_466;
}
return default;
}, 1, "", true));
if (Lt(GetI(B_454, 3), Add(GetC(q_458, "h", ref _ic471[61]), ((V)(6D))))) {
return (false ? V.True : V.False);
}
return ((((((vwz_349 > 0.3) && Gt(GetI(B_454, 4), Add(GetC(q_458, "z", ref _ic471[62]), GetC(q_458, "m", ref _ic471[63])))) || ((vwz_349 < (-0.3)) && LtN(GetI(B_454, 5), (ToNum(GetC(q_458, "z", ref _ic471[64])) - ToNum(GetC(q_458, "m", ref _ic471[65])))))) || ((vwx_348 > 0.3) && Gt(GetI(B_454, 0), Add(GetC(q_458, "x", ref _ic471[66]), GetC(q_458, "m", ref _ic471[67]))))) || ((vwx_348 < (-0.3)) && LtN(GetI(B_454, 1), (ToNum(GetC(q_458, "x", ref _ic471[68])) - ToNum(GetC(q_458, "m", ref _ic471[69])))))) ? V.True : V.False);
return default;
}, 1, "", true);
KID_351 = New(GV("Map", ref _ic376[70]));
roots_352 = Arr();
InvokeC(sol_335, "forEach", ref _mc373[43], Fn((V _arrowThis479, int _argc472, V S_478, V _a475, V _a476, V _a477, V[] _rest473) => {
MC[] _mc481 = _mc;
IC[] _ic480 = _ic;
if (Truthy((GetC(S_478, "par", ref _ic480[71]) is var _t482 && !Truthy(_t482) ? _t482 : InvokeC(sol_335, "includes", ref _mc481[37], GetC(S_478, "par", ref _ic480[72]))))) {
if (!(Truthy(InvokeC(KID_351, "has", ref _mc481[38], GetC(S_478, "par", ref _ic480[73]))))) {
InvokeC(KID_351, "set", ref _mc481[39], GetC(S_478, "par", ref _ic480[74]), Arr());
}
PushC(InvokeC(KID_351, "get", ref _mc481[40], GetC(S_478, "par", ref _ic480[75])), ref _mc481[41], S_478);
} else {
PushC(roots_352, ref _mc481[42], S_478);
}
return default;
}, 1, "", true));
nf_353 = 0D;
list_354 = InvokeC(roots_352, "map", ref _mc373[46], Fn((V _arrowThis490, int _argc483, V S_489, V _a486, V _a487, V _a488, V[] _rest484) => {
MC[] _mc497 = _mc;
IC[] _ic496 = _ic;
V pts_491 = default;
V C0_492 = default;
V C1_493 = default;
V C2_494 = default;
V n_495 = default;
pts_491 = InvokeC(GetC(S_489, "pts", ref _ic496[76]), "map", ref _mc497[44], R_342);
C0_492 = ((V)(0D));
C1_493 = ((V)(0D));
C2_494 = ((V)(0D));
InvokeC(pts_491, "forEach", ref _mc497[45], Fn((V _arrowThis505, int _argc498, V p_504, V _a501, V _a502, V _a503, V[] _rest499) => {
C0_492 = Add(C0_492, GetI(p_504, 0));
C1_493 = Add(C1_493, GetI(p_504, 1));
C2_494 = Add(C2_494, GetI(p_504, 2));
return default;
}, 1, "", true));
n_495 = GetLen(pts_491);
return Lit(ref _sh[10], _ln[10], S_489, pts_491, Add(((V)((((ToNum(C1_493) / ToNum(n_495)) * SA_9) + ((ToNum(C2_494) / ToNum(n_495)) * CA_10)))), GetC(S_489, "zb", ref _ic496[77])));
return default;
}, 1, "", true));
InvokeC(list_354, "sort", ref _mc373[47], Fn((V _arrowThis514, int _argc506, V a_512, V b_513, V _a510, V _a511, V[] _rest507) => {
IC[] _ic515 = _ic;
return ((V)((ToNum(GetC(a_512, "dep", ref _ic515[78])) - ToNum(GetC(b_513, "dep", ref _ic515[79])))));
}, 2, "", true));
{
V n_516 = default;
double EP_517 = 0;
double wx_518 = 0;
double wz_519 = 0;
V after_520 = default;
V indeg_521 = default;
V inS_522 = default;
V done_523 = default;
V out2_524 = default;
n_516 = GetLen(list_354);
EP_517 = 4D;
wx_518 = (-s_338);
wz_519 = c_337;
InvokeC(list_354, "forEach", ref _mc373[50], Fn((V _arrowThis532, int _argc525, V e_531, V _a528, V _a529, V _a530, V[] _rest526) => {
MC[] _mc548 = _mc;
IC[] _ic547 = _ic;
V L_533 = default;
V a_534 = default;
V b_535 = default;
double u0_536 = 0;
double u1_537 = 0;
double md_538 = 0;
L_533 = Arr(((V)(1000000000D)), ((V)((-1000000000D))), ((V)(1000000000D)), ((V)((-1000000000D))), ((V)(1000000000D)), ((V)((-1000000000D))));
InvokeC(GetC(GetC(e_531, "S", ref _ic547[80]), "pts", ref _ic547[81]), "forEach", ref _mc548[48], Fn((V _arrowThis546, int _argc539, V p_545, V _a542, V _a543, V _a544, V[] _rest540) => {
if (Lt(GetI(p_545, 0), GetI(L_533, 0))) {
SetIdx(L_533, 0D, GetI(p_545, 0));
}
if (Gt(GetI(p_545, 0), GetI(L_533, 1))) {
SetIdx(L_533, 1D, GetI(p_545, 0));
}
if (Lt(GetI(p_545, 1), GetI(L_533, 2))) {
SetIdx(L_533, 2D, GetI(p_545, 1));
}
if (Gt(GetI(p_545, 1), GetI(L_533, 3))) {
SetIdx(L_533, 3D, GetI(p_545, 1));
}
if (Lt(GetI(p_545, 2), GetI(L_533, 4))) {
SetIdx(L_533, 4D, GetI(p_545, 2));
}
if (Gt(GetI(p_545, 2), GetI(L_533, 5))) {
SetIdx(L_533, 5D, GetI(p_545, 2));
}
return default;
}, 1, "", true));
a_534 = ((V)(1000000000D));
b_535 = ((V)((-1000000000D)));
u0_536 = 1000000000D;
u1_537 = (-1000000000D);
md_538 = (-1000000000D);
InvokeC(GetC(e_531, "pts", ref _ic547[82]), "forEach", ref _mc548[49], Fn((V _arrowThis556, int _argc549, V p_555, V _a552, V _a553, V _a554, V[] _rest550) => {
double sy_557 = 0;
double dd_558 = 0;
if (Lt(GetI(p_555, 0), a_534)) {
a_534 = GetI(p_555, 0);
}
if (Gt(GetI(p_555, 0), b_535)) {
b_535 = GetI(p_555, 0);
}
sy_557 = ((ToNum(GetI(p_555, 2)) * SA_9) - (ToNum(GetI(p_555, 1)) * CA_10));
dd_558 = ((ToNum(GetI(p_555, 1)) * SA_9) + (ToNum(GetI(p_555, 2)) * CA_10));
if ((sy_557 < u0_536)) {
u0_536 = sy_557;
}
if ((sy_557 > u1_537)) {
u1_537 = sy_557;
}
if ((dd_558 > md_538)) {
md_538 = dd_558;
}
return default;
}, 1, "", true));
SetC(e_531, "L", L_533, ref _ic547[83]);
SetC(e_531, "sb", Arr(a_534, b_535, ((V)(u0_536)), ((V)(u1_537))), ref _ic547[84]);
SetC(e_531, "md", ((V)(md_538)), ref _ic547[85]);
return default;
}, 1, "", true));
after_520 = Array_from(Lit(ref _sh[11], _ln[11], n_516), Fn((V _arrowThis565, int _argc559, V _a561, V _a562, V _a563, V _a564, V[] _rest560) => {
return Arr();
}, 0, "", true));
indeg_521 = InvokeC(New(GV("Array", ref _ic376[86]), n_516), "fill", ref _mc373[51], ((V)(0D)));
inS_522 = InvokeC(New(GV("Array", ref _ic376[87]), n_516), "fill", ref _mc373[52], ((V)(0D)));
{
double i_566 = 0;
i_566 = 0D;
while (true) {
if (!(Lt(((V)(i_566)), n_516))) break;
{
double j_568 = 0;
j_568 = (i_566 + 1D);
while (true) {
if (!(Lt(((V)(j_568)), n_516))) break;
V A_570 = default;
V B_571 = default;
V P_572 = default;
V Q_573 = default;
V a_574 = default;
V b_575 = default;
V ax_576 = default;
V f_577 = default;
double st_578 = 0;
A_570 = GetIdx(list_354, i_566);
B_571 = GetIdx(list_354, j_568);
P_572 = GetC(A_570, "sb", ref _ic376[88]);
Q_573 = GetC(B_571, "sb", ref _ic376[89]);
if ((((LtN(GetI(P_572, 1), (ToNum(GetI(Q_573, 0)) - 2.5)) || LtN(GetI(Q_573, 1), (ToNum(GetI(P_572, 0)) - 2.5))) || LtN(GetI(P_572, 3), (ToNum(GetI(Q_573, 2)) - 2.5))) || LtN(GetI(Q_573, 3), (ToNum(GetI(P_572, 2)) - 2.5)))) {
goto _cont569;
}
a_574 = GetC(A_570, "L", ref _ic376[90]);
b_575 = GetC(B_571, "L", ref _ic376[91]);
ax_576 = Arr(Arr(((V)(Max((ToNum(GetI(a_574, 2)) - ToNum(GetI(b_575, 3))), (ToNum(GetI(b_575, 2)) - ToNum(GetI(a_574, 3)))))), ((V)(1D)), ((V)((Gt(GetI(a_574, 2), GetI(b_575, 2)) ? 1D : (-1D))))));
if ((System.Math.Abs(wx_518) > 0.15)) {
PushC(ax_576, ref _mc373[53], Arr(((V)(Max((ToNum(GetI(a_574, 0)) - ToNum(GetI(b_575, 1))), (ToNum(GetI(b_575, 0)) - ToNum(GetI(a_574, 1)))))), ((V)(0D)), ((V)(((Gt(GetI(a_574, 0), GetI(b_575, 0)) ? 1D : (-1D)) * Sign(wx_518))))));
}
if ((System.Math.Abs(wz_519) > 0.15)) {
PushC(ax_576, ref _mc373[54], Arr(((V)(Max((ToNum(GetI(a_574, 4)) - ToNum(GetI(b_575, 5))), (ToNum(GetI(b_575, 4)) - ToNum(GetI(a_574, 5)))))), ((V)(0D)), ((V)(((Gt(GetI(a_574, 4), GetI(b_575, 4)) ? 1D : (-1D)) * Sign(wz_519))))));
}
if (Truthy((InvokeC(ax_576, "some", ref _mc373[55], Fn((V _arrowThis586, int _argc579, V p_585, V _a582, V _a583, V _a584, V[] _rest580) => {
return ((GtN(GetI(p_585, 0), 0D) && SEqN(GetI(p_585, 2), 1D)) ? V.True : V.False);
}, 1, "", true)) is var _t595 && !Truthy(_t595) ? _t595 : InvokeC(ax_576, "some", ref _mc373[56], Fn((V _arrowThis594, int _argc587, V p_593, V _a590, V _a591, V _a592, V[] _rest588) => {
return ((GtN(GetI(p_593, 0), 0D) && SEqN(GetI(p_593, 2), (-1D))) ? V.True : V.False);
}, 1, "", true))))) {
goto _cont569;
}
InvokeC(ax_576, "sort", ref _mc373[57], Fn((V _arrowThis604, int _argc596, V p_602, V q_603, V _a600, V _a601, V[] _rest597) => {
return ((V)((ToNum(GetI(q_603, 0)) - ToNum(GetI(p_602, 0)))));
}, 2, "", true));
f_577 = (GtN(GetI(GetI(ax_576, 0), 0), (-EP_517)) ? GetI(GetI(ax_576, 0), 2) : ((V)(0D)));
st_578 = (Truthy((f_577 is var _t605 && !Truthy(_t605) ? _t605 : (GtN(GetI(GetI(ax_576, 0), 0), 0D) ? V.True : V.False))) ? 1D : 0D);
if ((!(Truthy(f_577)) && (System.Math.Abs((ToNum(GetC(A_570, "md", ref _ic376[92])) - ToNum(GetC(B_571, "md", ref _ic376[93])))) > 1D))) {
f_577 = ((V)((Gt(GetC(A_570, "md", ref _ic376[94]), GetC(B_571, "md", ref _ic376[95])) ? 1D : (-1D))));
}
if (SEqN(f_577, 1D)) {
PushC(GetIdx(after_520, j_568), ref _mc373[58], Arr(((V)(i_566)), ((V)(st_578))));
IncK(indeg_521, ((V)(i_566)), 1D, false);
OpSetK(inS_522, ((V)(i_566)), 0, ((V)(st_578)));
} else {
if (SEqN(f_577, (-1D))) {
PushC(GetIdx(after_520, i_566), ref _mc373[59], Arr(((V)(j_568)), ((V)(st_578))));
IncK(indeg_521, ((V)(j_568)), 1D, false);
OpSetK(inS_522, ((V)(j_568)), 0, ((V)(st_578)));
}
}
_cont569: ;
j_568++;
}
}
i_566++;
}
}
done_523 = InvokeC(New(GV("Array", ref _ic376[96]), n_516), "fill", ref _mc373[60], (false ? V.True : V.False));
out2_524 = Arr();
{
double k_606 = 0;
k_606 = 0D;
while (true) {
if (!(Lt(((V)(k_606)), n_516))) break;
double pick_608 = 0;
pick_608 = (-1D);
{
double i_609 = 0;
i_609 = 0D;
while (true) {
if (!(Lt(((V)(i_609)), n_516))) break;
if ((!(Truthy(GetIdx(done_523, i_609))) && SEqN(GetIdx(indeg_521, i_609), 0D))) {
pick_608 = i_609;
break;
}
i_609++;
}
}
if ((pick_608 < 0D)) {
V bs_611 = default;
V bd_612 = default;
nf_353++;
bs_611 = ((V)(1000000000D));
bd_612 = ((V)(1000000000D));
{
double i_613 = 0;
i_613 = 0D;
while (true) {
if (!(Lt(((V)(i_613)), n_516))) break;
if ((!(Truthy(GetIdx(done_523, i_613))) && (Lt(GetIdx(inS_522, i_613), bs_611) || (SEq(GetIdx(inS_522, i_613), bs_611) && Lt(GetIdx(indeg_521, i_613), bd_612))))) {
bs_611 = GetIdx(inS_522, i_613);
bd_612 = GetIdx(indeg_521, i_613);
pick_608 = i_613;
}
i_613++;
}
}
}
SetIdx(done_523, pick_608, (true ? V.True : V.False));
PushC(out2_524, ref _mc373[61], GetIdx(list_354, pick_608));
InvokeC(GetIdx(after_520, pick_608), "forEach", ref _mc373[62], Fn((V _arrowThis626, int _argc615, V _a617, V _a618, V _a619, V _a620, V[] _rest616) => {
V q_623 = default;
V st_625 = default;
{ V _t621 = ListOf(_a617);
{ V _t622 = GetIdx(_t621, 0D);
q_623 = _t622; }
{ V _t624 = GetIdx(_t621, 1D);
st_625 = _t624; }
}
IncK(indeg_521, q_623, -1D, false);
OpSetK(inS_522, q_623, 1, st_625);
return default;
}, 1, "", true));
k_606++;
}
}
SetC(list_354, "length", ((V)(0D)), ref _ic376[97]);
InvokeC(out2_524, "forEach", ref _mc373[64], Fn((V _arrowThis634, int _argc627, V e_633, V _a630, V _a631, V _a632, V[] _rest628) => {
MC[] _mc635 = _mc;
return PushC(list_354, ref _mc635[63], e_633);
}, 1, "", true));
}
@out_355 = Lit(ref _sh[12], _ln[12], Arr(), Arr(), Arr(), ((V)(nf_353)));
x0_356 = ((V)(1000000000D));
y0_357 = ((V)(1000000000D));
x1_358 = ((V)((-1000000000D)));
y1_359 = ((V)((-1000000000D)));
grow_360 = Fn((V _arrowThis643, int _argc636, V P_642, V _a639, V _a640, V _a641, V[] _rest637) => {
MC[] _mc652 = _mc;
return InvokeC(P_642, "forEach", ref _mc652[65], Fn((V _arrowThis651, int _argc644, V p_650, V _a647, V _a648, V _a649, V[] _rest645) => {
if (Lt(GetI(p_650, 0), x0_356)) {
x0_356 = GetI(p_650, 0);
}
if (Gt(GetI(p_650, 0), x1_358)) {
x1_358 = GetI(p_650, 0);
}
if (Lt(GetI(p_650, 1), y0_357)) {
y0_357 = GetI(p_650, 1);
}
if (Gt(GetI(p_650, 1), y1_359)) {
y1_359 = GetI(p_650, 1);
}
return default;
}, 1, "", true));
}, 1, "", true);
FR_361 = New(GV("Set", ref _ic376[98]));
if (Truthy(SQ_347)) {
V near_653 = default;
V ov_654 = default;
near_653 = Fn((V _arrowThis662, int _argc655, V B_661, V _a658, V _a659, V _a660, V[] _rest656) => {
MC[] _mc678 = _mc;
double cx_663 = 0;
double cz_664 = 0;
V k_665 = default;
double bd_666 = 0;
cx_663 = (ToNum(Add(GetI(B_661, 0), GetI(B_661, 1))) / 2D);
cz_664 = (ToNum(Add(GetI(B_661, 4), GetI(B_661, 5))) / 2D);
k_665 = ((V)(0D));
bd_666 = 1000000000000000000D;
InvokeC(SQ_347, "forEach", ref _mc678[66], Fn((V _arrowThis675, int _argc667, V p_673, V i_674, V _a671, V _a672, V[] _rest668) => {
IC[] _ic677 = _ic;
double d_676 = 0;
d_676 = (((ToNum(GetC(p_673, "x", ref _ic677[99])) - cx_663) * (ToNum(GetC(p_673, "x", ref _ic677[100])) - cx_663)) + ((ToNum(GetC(p_673, "z", ref _ic677[101])) - cz_664) * (ToNum(GetC(p_673, "z", ref _ic677[102])) - cz_664)));
if ((d_676 < bd_666)) {
bd_666 = d_676;
k_665 = i_674;
}
return default;
}, 2, "", true));
return k_665;
return default;
}, 1, "", true);
ov_654 = Fn((V _arrowThis687, int _argc679, V P_685, V Q_686, V _a683, V _a684, V[] _rest680) => {
return ((((LtN(GetI(P_685, 0), (ToNum(GetI(Q_686, 1)) - 1D)) && LtN(GetI(Q_686, 0), (ToNum(GetI(P_685, 1)) - 1D))) && LtN(GetI(P_685, 2), (ToNum(GetI(Q_686, 3)) - 1D))) && LtN(GetI(Q_686, 2), (ToNum(GetI(P_685, 3)) - 1D))) ? V.True : V.False);
}, 2, "", true);
InvokeC(list_354, "forEach", ref _mc373[69], Fn((V _arrowThis695, int _argc688, V e_694, V _a691, V _a692, V _a693, V[] _rest689) => {
MC[] _mc698 = _mc;
IC[] _ic697 = _ic;
V k_696 = default;
if (Truthy(GetC(GetC(e_694, "S", ref _ic697[103]), "part", ref _ic697[104]))) {
return default;
}
if (Truthy(Call(inFr_350, V.Undef, GetC(e_694, "L", ref _ic697[105])))) {
SetC(e_694, "nk", Call(near_653, V.Undef, GetC(e_694, "L", ref _ic697[106])), ref _ic697[107]);
InvokeC(FR_361, "add", ref _mc698[67], e_694);
return default;
}
if (!(Truthy(GetC(FR_361, "size", ref _ic697[108])))) {
return default;
}
k_696 = Call(near_653, V.Undef, GetC(e_694, "L", ref _ic697[109]));
{
foreach (V _k699 in new JsIter(FR_361)) {
V f_700 = default;
f_700 = _k699;
if (Truthy(((GetC(f_700, "cl", ref _ic697[110]) is var _t701 && Truthy(_t701) ? _t701 : (!SEq(GetC(f_700, "nk", ref _ic697[111]), k_696) ? V.True : V.False)) is var _t702 && !Truthy(_t702) ? _t702 : Call(ov_654, V.Undef, GetC(e_694, "sb", ref _ic697[112]), GetC(f_700, "sb", ref _ic697[113]))))) {
SetC(e_694, "nk", k_696, ref _ic697[114]);
SetC(e_694, "cl", ((V)(1D)), ref _ic697[115]);
InvokeC(FR_361, "add", ref _mc698[68], e_694);
return default;
}
}
}
return default;
}, 1, "", true));
}
if (Truthy(GetC(KID_351, "size", ref _ic376[116]))) {
V ex_703 = default;
V add_704 = default;
ex_703 = Arr();
add_704 = Fn((V _arrowThis712, int _argc705, V e_711, V _a708, V _a709, V _a710, V[] _rest706) => {
MC[] _mc713 = _mc;
IC[] _ic724 = _ic;
PushC(ex_703, ref _mc713[70], e_711);
InvokeC((InvokeC(KID_351, "get", ref _mc713[72], GetC(e_711, "S", ref _ic724[119])) is var _t725 && Truthy(_t725) ? _t725 : Arr()), "forEach", ref _mc713[73], Fn((V _arrowThis721, int _argc714, V S_720, V _a717, V _a718, V _a719, V[] _rest715) => {
MC[] _mc723 = _mc;
IC[] _ic722 = _ic;
return Call(add_704, V.Undef, Lit(ref _sh[13], _ln[13], S_720, InvokeC(GetC(S_720, "pts", ref _ic722[117]), "map", ref _mc723[71], R_342), GetC(e_711, "dep", ref _ic722[118]), e_711));
}, 1, "", true));
return default;
}, 1, "", true);
InvokeC(list_354, "forEach", ref _mc373[74], add_704);
SetC(list_354, "length", ((V)(0D)), ref _ic376[120]);
InvokeC(ex_703, "forEach", ref _mc373[76], Fn((V _arrowThis733, int _argc726, V e_732, V _a729, V _a730, V _a731, V[] _rest727) => {
MC[] _mc734 = _mc;
return PushC(list_354, ref _mc734[75], e_732);
}, 1, "", true));
}
InvokeC(list_354, "forEach", ref _mc373[101], Fn((V _arrowThis742, int _argc735, V E_741, V _a738, V _a739, V _a740, V[] _rest736) => {
MC[] _mc757 = _mc;
IC[] _ic755 = _ic;
V S_743 = default;
V pts_744 = default;
V dep_745 = default;
V vis_746 = default;
V L_747 = default;
V oc_748 = default;
double ow_749 = 0;
V op_750 = default;
{ V _t751 = E_741;
if (_t751.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t751));
{ V _t752 = Get(_t751, "S");
S_743 = _t752; }
{ V _t753 = Get(_t751, "pts");
pts_744 = _t753; }
{ V _t754 = Get(_t751, "dep");
dep_745 = _t754; } }
SetC(E_741, "lay", (Truthy(GetC(E_741, "pe", ref _ic755[128])) ? (GetC(GetC(E_741, "pe", ref _ic755[121]), "lay", ref _ic755[122]) is var _t756 && Truthy(_t756) ? _t756 : GetC(@out_355, "back", ref _ic755[123])) : (Truthy(GetC(S_743, "part", ref _ic755[127])) ? GetC(@out_355, "part", ref _ic755[124]) : (Truthy((((!sd_346.IsNullish && Gt(dep_745, Add(sd_346, ((V)(4D))))) ? V.True : V.False) is var _t758 && Truthy(_t758) ? _t758 : InvokeC(FR_361, "has", ref _mc757[77], E_741))) ? GetC(@out_355, "front", ref _ic755[125]) : GetC(@out_355, "back", ref _ic755[126])))), ref _ic755[129]);
if (Truthy((GetC(E_741, "pe", ref _ic755[130]) is var _t759 && !Truthy(_t759) ? _t759 : GetC(S_743, "fn", ref _ic755[131])))) {
Tup n_760 = default;
n_760 = CallT(Rn_340, V.Undef, GetC(S_743, "fn", ref _ic755[132]));
if ((((ToNum(n_760.Get(1)) * SA_9) + (ToNum(n_760.Get(2)) * CA_10)) <= 0.05)) {
return default;
}
}
vis_746 = Arr();
InvokeC(GetC(S_743, "faces", ref _ic755[137]), "forEach", ref _mc757[80], Fn((V _arrowThis768, int _argc761, V F_767, V _a764, V _a765, V _a766, V[] _rest762) => {
MC[] _mc780 = _mc;
IC[] _ic771 = _ic;
V n_769 = default;
double dv_770 = 0;
n_769 = Call(Rn_340, V.Undef, GetC(F_767, "n", ref _ic771[133]));
dv_770 = ((ToNum(GetI(n_769, 1)) * SA_9) + (ToNum(GetI(n_769, 2)) * CA_10));
if ((dv_770 <= 0.02)) {
return default;
}
PushC(vis_746, ref _mc780[79], Lit(ref _sh[14], _ln[14], InvokeC(GetC(F_767, "q", ref _ic771[134]), "map", ref _mc780[78], FnTup((V _arrowThis779, int _argc772, V p_778, V _a775, V _a776, V _a777, V[] _rest773) => {
return CallT(pr_343, V.Undef, Call(R_342, V.Undef, p_778));
}, 1, "", true)), n_769, GetC(F_767, "cap", ref _ic771[135]), ((V)((Truthy(GetC(S_743, "emit", ref _ic771[136])) ? 1D : ((0.62 + (0.42 * Max(0D, ToNum(Call(dot_26, V.Undef, n_769, LT_12))))) + (0.05 * dv_770)))))));
return default;
}, 1, "", true));
if (!(Truthy(GetLen(vis_746)))) {
return default;
}
L_747 = GetC(E_741, "lay", ref _ic755[138]);
oc_748 = (Truthy(GetC(S_743, "noOut", ref _ic755[140])) ? ((V)("none")) : Call(shade_24, V.Undef, GetC(S_743, "col", ref _ic755[139]), ((V)(0.58))));
ow_749 = (Truthy(GetC(S_743, "noOut", ref _ic755[141])) ? 0D : 1.15);
op_750 = (GetC(S_743, "op", ref _ic755[142]) is var _t781 && !_t781.IsNullish ? _t781 : ((V)(1D)));
if (Truthy(GetC(S_743, "cv", ref _ic755[143]))) {
V H_782 = default;
V HP_783 = default;
V m_784 = default;
V bx0_785 = default;
V bx1_786 = default;
V by0_787 = default;
V by1_788 = default;
double bw_789 = 0;
double bh_790 = 0;
V big_791 = default;
H_782 = Call(hull_30, V.Undef, InvokeC(pts_744, "map", ref _mc757[81], pr_343));
Call(grow_360, V.Undef, H_782);
HP_783 = Call(pathOf_27, V.Undef, H_782);
m_784 = Call(matOf_60, V.Undef, S_743);
bx0_785 = ((V)(1000000000D));
bx1_786 = ((V)((-1000000000D)));
by0_787 = ((V)(1000000000D));
by1_788 = ((V)((-1000000000D)));
InvokeC(H_782, "forEach", ref _mc757[82], Fn((V _arrowThis799, int _argc792, V p_798, V _a795, V _a796, V _a797, V[] _rest793) => {
if (Lt(GetI(p_798, 0), bx0_785)) {
bx0_785 = GetI(p_798, 0);
}
if (Gt(GetI(p_798, 0), bx1_786)) {
bx1_786 = GetI(p_798, 0);
}
if (Lt(GetI(p_798, 1), by0_787)) {
by0_787 = GetI(p_798, 1);
}
if (Gt(GetI(p_798, 1), by1_788)) {
by1_788 = GetI(p_798, 1);
}
return default;
}, 1, "", true));
bw_789 = (ToNum(bx1_786) - ToNum(bx0_785));
bh_790 = (ToNum(by1_788) - ToNum(by0_787));
big_791 = ((((bw_789 > 5D) && (bh_790 > 5D)) && GtN(op_750, 0.5)) ? V.True : V.False);
if (Truthy(GetC(S_743, "emit", ref _ic755[144]))) {
PushC(L_747, ref _mc757[83], Lit(ref _sh[15], _ln[15], HP_783, Call(shade_24, V.Undef, GetC(S_743, "col", ref _ic755[145]), ((V)(1.04))), oc_748, ((V)(ow_749)), op_750));
if (Truthy((big_791 is var _t800 && !Truthy(_t800) ? _t800 : (!(Truthy(GetC(S_743, "noOut", ref _ic755[146]))) ? V.True : V.False)))) {
PushC(L_747, ref _mc757[84], Lit(ref _sh[16], _ln[16], HP_783, ((V)("url(#mVol) none")), ((V)("none")), ((V)(0D)), ((V)(0.35))));
}
} else {
if (Truthy((GetC(S_743, "shine", ref _ic755[147]) is var _t801 && Truthy(_t801) ? _t801 : GetC(S_743, "org", ref _ic755[148])))) {
PushC(L_747, ref _mc757[85], Lit(ref _sh[17], _ln[17], HP_783, Call(gref_57, V.Undef, ((V)("R")), GetC(S_743, "col", ref _ic755[149]), gs_344), oc_748, ((V)(ow_749)), op_750));
if (Truthy(big_791)) {
PushC(L_747, ref _mc757[86], Lit(ref _sh[18], _ln[18], HP_783, ((V)("url(#mVol) none")), ((V)("none")), ((V)(0D)), ((V)(0.6))));
}
if (!(Truthy(GetC(S_743, "noOut", ref _ic755[150])))) {
Call(hi_345, V.Undef, H_782, L_747, ((V)(0.9)));
}
} else {
V tp_802 = default;
V T_803 = default;
PushC(L_747, ref _mc757[87], Lit(ref _sh[19], _ln[19], HP_783, Call(gref_57, V.Undef, ((V)("S")), GetC(S_743, "col", ref _ic755[151]), gs_344), oc_748, ((V)(ow_749)), op_750));
tp_802 = Arr();
InvokeC(vis_746, "forEach", ref _mc757[90], Fn((V _arrowThis811, int _argc804, V F_810, V _a807, V _a808, V _a809, V[] _rest805) => {
MC[] _mc822 = _mc;
IC[] _ic812 = _ic;
if (GtN(GetI(GetC(F_810, "n", ref _ic812[152]), 1), 0.42)) {
InvokeC(GetC(F_810, "P2", ref _ic812[153]), "forEach", ref _mc822[89], Fn((V _arrowThis820, int _argc813, V p_819, V _a816, V _a817, V _a818, V[] _rest814) => {
MC[] _mc821 = _mc;
return PushC(tp_802, ref _mc821[88], p_819);
}, 1, "", true));
}
return default;
}, 1, "", true));
T_803 = V.Null;
if (GeN(GetLen(tp_802), 3D)) {
T_803 = Call(hull_30, V.Undef, tp_802);
PushC(L_747, ref _mc757[91], Lit(ref _sh[20], _ln[20], Call(pathOf_27, V.Undef, T_803), Call(gref_57, V.Undef, ((V)("T")), GetC(S_743, "col", ref _ic755[154]), gs_344), ((V)("none")), ((V)(0D)), op_750));
}
if (Truthy(big_791)) {
if (Truthy((GetK(TEX_61, m_784) is var _t823 && !Truthy(_t823) ? _t823 : (((bw_789 * bh_790) > 120D) ? V.True : V.False)))) {
PushC(L_747, ref _mc757[92], Lit(ref _sh[21], _ln[21], HP_783, GetK(TEX_61, m_784), ((V)("none")), ((V)(0D)), ((V)(1D))));
}
PushC(L_747, ref _mc757[93], Lit(ref _sh[22], _ln[22], HP_783, ((V)("url(#mVol) none")), ((V)("none")), ((V)(0D)), ((V)((SEqS(m_784, "cer") ? 0.65 : 1D)))));
}
if (Truthy(GetC(S_743, "soft", ref _ic755[155]))) {
Call(hi_345, V.Undef, (T_803 is var _t824 && Truthy(_t824) ? _t824 : H_782), L_747, ((V)((Truthy(T_803) ? 0.75 : 0.6))));
} else {
if ((SEqS(m_784, "metal") || SEqS(m_784, "cer"))) {
Call(hi_345, V.Undef, (T_803 is var _t825 && Truthy(_t825) ? _t825 : H_782), L_747, ((V)(0.5)));
}
}
}
}
} else {
InvokeC(vis_746, "forEach", ref _mc757[95], Fn((V _arrowThis833, int _argc826, V F_832, V _a829, V _a830, V _a831, V[] _rest827) => {
MC[] _mc836 = _mc;
IC[] _ic835 = _ic;
V fc_834 = default;
Call(grow_360, V.Undef, GetC(F_832, "P2", ref _ic835[156]));
fc_834 = Call(shade_24, V.Undef, GetC(S_743, "col", ref _ic835[157]), GetC(F_832, "k", ref _ic835[158]));
PushC(L_747, ref _mc836[94], Lit(ref _sh[23], _ln[23], Call(pathOf_27, V.Undef, GetC(F_832, "P2", ref _ic835[159])), fc_834, fc_834, ((V)(0.8)), op_750));
return default;
}, 1, "", true));
}
if (Truthy(GetC(S_743, "tex", ref _ic755[160]))) {
V HH_837 = default;
HH_837 = V.Null;
if (Truthy(GetC(S_743, "texTop", ref _ic755[161]))) {
V tq_838 = default;
tq_838 = Arr();
InvokeC(vis_746, "forEach", ref _mc757[98], Fn((V _arrowThis846, int _argc839, V F_845, V _a842, V _a843, V _a844, V[] _rest840) => {
MC[] _mc857 = _mc;
IC[] _ic847 = _ic;
if (GtN(GetI(GetC(F_845, "n", ref _ic847[162]), 1), 0.42)) {
InvokeC(GetC(F_845, "P2", ref _ic847[163]), "forEach", ref _mc857[97], Fn((V _arrowThis855, int _argc848, V p_854, V _a851, V _a852, V _a853, V[] _rest849) => {
MC[] _mc856 = _mc;
return PushC(tq_838, ref _mc856[96], p_854);
}, 1, "", true));
}
return default;
}, 1, "", true));
if (GeN(GetLen(tq_838), 3D)) {
HH_837 = Call(hull_30, V.Undef, tq_838);
}
} else {
HH_837 = Call(hull_30, V.Undef, InvokeC(pts_744, "map", ref _mc757[99], pr_343));
}
if (Truthy(HH_837)) {
PushC(L_747, ref _mc757[100], Lit(ref _sh[24], _ln[24], Call(pathOf_27, V.Undef, HH_837), GetC(S_743, "tex", ref _ic755[164]), ((V)("none")), ((V)(0D)), (GetC(S_743, "texO", ref _ic755[165]) is var _t858 && !_t858.IsNullish ? _t858 : ((V)(1D)))));
}
}
return default;
}, 1, "", true));
fpR_362 = Fn((V _arrowThis866, int _argc859, V k_865, V _a862, V _a863, V _a864, V[] _rest860) => {
MC[] _mc880 = _mc;
IC[] _ic879 = _ic;
return InvokeC(Call(ring_31, V.Undef, Lit(ref _sh[25], _ln[25], ((V)((Truthy(GetC(D_334, "round", ref _ic879[166])) ? "el" : "rr"))), ((V)(((ToNum(GetC(D_334, "w", ref _ic879[167])) / 2D) * ToNum(k_865)))), ((V)(((ToNum(GetC(D_334, "d", ref _ic879[168])) / 2D) * ToNum(k_865)))), ((V)((Min(ToNum(GetC(D_334, "w", ref _ic879[169])), ToNum(GetC(D_334, "d", ref _ic879[170]))) * 0.22))), ((V)(20D))), ((V)(0D)), ((V)(1D))), "map", ref _mc880[102], FnTup((V _arrowThis878, int _argc867, V _a869, V _a870, V _a871, V _a872, V[] _rest868) => {
V u_875 = default;
V v_877 = default;
{ V _t873 = ListOf(_a869);
{ V _t874 = GetIdx(_t873, 0D);
u_875 = _t874; }
{ V _t876 = GetIdx(_t873, 1D);
v_877 = _t876; }
}
return CallT(pr_343, V.Undef, Call(Rf_341, V.Undef, Arr(u_875, ((V)(0D)), v_877)));
}, 1, "", true));
}, 1, "", true);
shP_363 = Call(hull_30, V.Undef, Call(fpR_362, V.Undef, ((V)(1.04))));
ftP_364 = Call(hull_30, V.Undef, Call(fpR_362, V.Undef, ((V)(1.14))));
ctP_365 = Call(hull_30, V.Undef, Call(fpR_362, V.Undef, ((V)(0.9))));
Call(grow_360, V.Undef, ftP_364);
face_366 = V.Null;
if (Truthy(GetC(D_334, "face", ref _ic376[171]))) {
Tup q_881 = default;
double k_882 = 0;
q_881 = CallT(pr_343, V.Undef, Call(R_342, V.Undef, Arr(((V)(0D)), GetC(GetC(D_334, "face", ref _ic376[172]), "y", ref _ic376[173]), GetC(GetC(D_334, "face", ref _ic376[174]), "z", ref _ic376[175]))));
k_882 = (FS_55 * ToNum(Z_339));
face_366 = Lit(ref _sh[26], _ln[26], ((V)(H883(ToNum(q_881.Get(0))))), ((V)(H883(ToNum(q_881.Get(1))))), ((V)((c_337 * k_882))), ((V)((((-s_338) * SA_9) * k_882))), ((V)((CA_10 * k_882))), GetC(GetC(D_334, "face", ref _ic376[176]), "w", ref _ic376[177]), GetC(GetC(D_334, "face", ref _ic376[178]), "h", ref _ic376[179]));
}
glow_367 = V.Null;
G_368 = (GetC(D_334, "glow", ref _ic376[180]) is var _t886 && !Truthy(_t886) ? _t886 : InvokeC(D_334, "glow", ref _mc373[103], (v_331 is var _t885 && Truthy(_t885) ? _t885 : ((V)("")))));
if (Truthy(G_368)) {
Tup q_887 = default;
double gr_888 = 0;
q_887 = CallT(pr_343, V.Undef, Call(R_342, V.Undef, Arr(((V)(0D)), GetC(G_368, "y", ref _ic376[181]), ((V)(0D)))));
gr_888 = (ToNum(GetC(G_368, "r", ref _ic376[182])) * ToNum(Z_339));
glow_367 = Lit(ref _sh[27], _ln[27], Call(circ_28, V.Undef, q_887.Get(0), q_887.Get(1), ((V)(gr_888))), (GetC(G_368, "c", ref _ic376[183]) is var _t889 && Truthy(_t889) ? _t889 : ((V)("url(#gWarm)"))));
Call(grow_360, V.Undef, Arr(Arr(((V)((ToNum(q_887.Get(0)) - gr_888))), ((V)((ToNum(q_887.Get(1)) - gr_888)))), Arr(Add(q_887.Get(0), ((V)(gr_888))), Add(q_887.Get(1), ((V)(gr_888))))));
}
pv_369 = (Truthy(GetC(D_334, "pivot", ref _ic376[185])) ? Call(pr_343, V.Undef, Call(R_342, V.Undef, GetC(D_334, "pivot", ref _ic376[184]))) : Arr(((V)(0D)), ((V)(0D))));
screen_370 = V.Null;
{
V SC_890 = default;
Tup nf_891 = default;
SC_890 = InvokeC(sol_335, "find", ref _mc373[104], Fn((V _arrowThis899, int _argc892, V S_898, V _a895, V _a896, V _a897, V[] _rest893) => {
IC[] _ic900 = _ic;
return GetC(S_898, "scr", ref _ic900[186]);
}, 1, "", true));
nf_891 = CallT(Rn_340, V.Undef, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
if (Truthy((SC_890 is var _t901 && !Truthy(_t901) ? _t901 : ((((ToNum(nf_891.Get(1)) * SA_9) + (ToNum(nf_891.Get(2)) * CA_10)) > 0.05) ? V.True : V.False)))) {
double a_902 = 0;
double b_903 = 0;
double lo_904 = 0;
double hi2_905 = 0;
double zf_906 = 0;
Tup TL_907 = default;
Tup TR_908 = default;
Tup BL_909 = default;
double W_910 = 0;
double H_911 = 0;
a_902 = 1000000000D;
b_903 = (-1000000000D);
lo_904 = 1000000000D;
hi2_905 = (-1000000000D);
zf_906 = (-1000000000D);
InvokeC(GetC(SC_890, "pts", ref _ic376[187]), "forEach", ref _mc373[105], Fn((V _arrowThis919, int _argc912, V p_918, V _a915, V _a916, V _a917, V[] _rest913) => {
a_902 = Min(a_902, ToNum(GetI(p_918, 0)));
b_903 = Max(b_903, ToNum(GetI(p_918, 0)));
lo_904 = Min(lo_904, ToNum(GetI(p_918, 1)));
hi2_905 = Max(hi2_905, ToNum(GetI(p_918, 1)));
zf_906 = Max(zf_906, ToNum(GetI(p_918, 2)));
return default;
}, 1, "", true));
TL_907 = CallT(pr_343, V.Undef, Call(R_342, V.Undef, Arr(((V)(a_902)), ((V)(hi2_905)), ((V)(zf_906)))));
TR_908 = CallT(pr_343, V.Undef, Call(R_342, V.Undef, Arr(((V)(b_903)), ((V)(hi2_905)), ((V)(zf_906)))));
BL_909 = CallT(pr_343, V.Undef, Call(R_342, V.Undef, Arr(((V)(a_902)), ((V)(lo_904)), ((V)(zf_906)))));
W_910 = (b_903 - a_902);
H_911 = (hi2_905 - lo_904);
if (((W_910 > 1D) && (H_911 > 1D))) {
screen_370 = Lit(ref _sh[28], _ln[28], ((V)(H883(W_910))), ((V)(H883(H_911))), ((V)(H883(Min(ToNum(GetC(GetC(SC_890, "scr", ref _ic376[188]), "r", ref _ic376[189])), (W_910 / 2D), (H_911 / 2D))))), ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(Arr(((V)(((ToNum(TR_908.Get(0)) - ToNum(TL_907.Get(0))) / W_910))), ((V)(((ToNum(TR_908.Get(1)) - ToNum(TL_907.Get(1))) / W_910))), ((V)(((ToNum(BL_909.Get(0)) - ToNum(TL_907.Get(0))) / H_911))), ((V)(((ToNum(BL_909.Get(1)) - ToNum(TL_907.Get(1))) / H_911))), TL_907.Get(0), TL_907.Get(1)), "map", ref _mc373[107], Fn((V _arrowThis927, int _argc920, V q_926, V _a923, V _a924, V _a925, V[] _rest921) => {
MC[] _mc928 = _mc;
return InvokeC(q_926, "toFixed", ref _mc928[106], ((V)(4D)));
}, 1, "", true)), "join", ref _mc373[108], ((V)(" ")))).S(")").End())));
}
}
}
x0_356 = ((V)((ToNum(x0_356) - 6D)));
y0_357 = ((V)((ToNum(y0_357) - 6D)));
x1_358 = Add(x1_358, ((V)(6D)));
y1_359 = Add(y1_359, ((V)(6D)));
res_371 = Lit(ref _sh[30], _ln[30], ((V)(nf_353)), new ArrBuilder().Spread(gs_344).V, GetC(@out_355, "back", ref _ic376[190]), GetC(@out_355, "part", ref _ic376[191]), GetC(@out_355, "front", ref _ic376[192]), glow_367, Call(pathOf_27, V.Undef, shP_363), Call(pathOf_27, V.Undef, ctP_365), Call(pathOf_27, V.Undef, ftP_364), pv_369, face_366, screen_370, Lit(ref _sh[29], _ln[29], ((V)(H883(ToNum(x0_356)))), ((V)(H883(ToNum(y0_357)))), ((V)(H883((ToNum(x1_358) - ToNum(x0_356))))), ((V)(H883((ToNum(y1_359) - ToNum(y0_357)))))), ((V)(JsStrBuf.Begin().N(H883(ToNum(x0_356))).S(" ").N(H883(ToNum(y0_357))).S(" ").N(H883((ToNum(x1_358) - ToNum(x0_356)))).S(" ").N(H883((ToNum(y1_359) - ToNum(y0_357)))).End())));
InvokeC(CACHE_64, "set", ref _mc373[109], key_332, res_371);
return res_371;
return default;
}, 4, "render", false);
A_8 = ((38D * System.Math.PI) / 180D);
SA_9 = FdLibm.Sin(A_8);
CA_10 = FdLibm.Cos(A_8);
LN_11 = Hypot(0.5, 1D, 0.55);
LT_12 = Arr(((V)(((-0.5) / LN_11))), ((V)((1D / LN_11))), ((V)((0.55 / LN_11))));
VW_13 = 852D;
FY0_14 = 128D;
FY1_15 = 334D;
RM_16 = Lit(ref _sh[31], _ln[31], ((V)(1D)), V.Null);
SK_17 = 0.7;
sAt_18 = Fn((V _arrowThis936, int _argc929, V y_935, V _a932, V _a933, V _a934, V[] _rest930) => {
IC[] _ic937 = _ic;
return ((V)((((0.6 + ((0.24 * (ToNum(y_935) - 128D)) / 228D)) * SK_17) * ToNum(GetC(RM_16, "s", ref _ic937[193])))));
}, 1, "", true);
edge0_19 = Fn((V _arrowThis945, int _argc938, V y_944, V _a941, V _a942, V _a943, V[] _rest939) => {
return ((V)((LtN(y_944, 262D) ? (100D - (((ToNum(y_944) - 100D) * 100D) / 162D)) : 0D)));
}, 1, "", true);
edge_20 = Fn((V _arrowThis953, int _argc946, V y_952, V _a949, V _a950, V _a951, V[] _rest947) => {
MC[] _mc954 = _mc;
IC[] _ic956 = _ic;
return (Truthy(GetC(RM_16, "e", ref _ic956[194])) ? InvokeC(RM_16, "e", ref _mc954[110], y_952) : ((V)(H955(ToNum(y_952)))));
}, 1, "", true);
f1_21 = Fn((V _arrowThis963, int _argc957, V v_884, V _a960, V _a961, V _a962, V[] _rest958) => {
return ((V)((Round((ToNum(v_884) * 10D)) / 10D)));
}, 1, "", true);
hx_22 = FnTup((V _arrowThis971, int _argc964, V h_970, V _a967, V _a968, V _a969, V[] _rest965) => {
MC[] _mc973 = _mc;
double n_972 = 0;
h_970 = InvokeC(h_970, "replace", ref _mc973[111], ((V)("#")), ((V)("")));
if (SEqN(GetLen(h_970), 3D)) {
h_970 = InvokeC(InvokeC(InvokeC(h_970, "split", ref _mc973[112], ((V)(""))), "map", ref _mc973[113], Fn((V _arrowThis981, int _argc974, V c_980, V _a977, V _a978, V _a979, V[] _rest975) => {
return Add(c_980, c_980);
}, 1, "", true)), "join", ref _mc973[114], ((V)("")));
}
n_972 = ParseInt(h_970, ((V)(16D)));
return new Tup(((V)(((double)(ToInt32(((double)(ToInt32(n_972) >> (int)(ToUint32(16D) & 31)))) & ToInt32(255D))))), ((V)(((double)(ToInt32(((double)(ToInt32(n_972) >> (int)(ToUint32(8D) & 31)))) & ToInt32(255D))))), ((V)(((double)(ToInt32(n_972) & ToInt32(255D))))));
return default;
}, 1, "", true);
th_23 = Fn((V _arrowThis989, int _argc982, V c_988, V _a985, V _a986, V _a987, V[] _rest983) => {
MC[] _mc999 = _mc;
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(c_988, "map", ref _mc999[117], Fn((V _arrowThis997, int _argc990, V v_996, V _a993, V _a994, V _a995, V[] _rest991) => {
MC[] _mc998 = _mc;
return InvokeC(InvokeC(((V)(Max(0D, Min(255D, Round(ToNum(v_996)))))), "toString", ref _mc998[115], ((V)(16D))), "padStart", ref _mc998[116], ((V)(2D)), ((V)("0")));
}, 1, "", true)), "join", ref _mc999[118], ((V)("")))).End()));
}, 1, "", true);
shade_24 = Fn((V _arrowThis1008, int _argc1000, V h_1006, V k_1007, V _a1004, V _a1005, V[] _rest1001) => {
MC[] _mc1018 = _mc;
V c_1009 = default;
c_1009 = Call(hx_22, V.Undef, h_1006);
return Call(th_23, V.Undef, (LeN(k_1007, 1D) ? InvokeC(c_1009, "map", ref _mc1018[119], Fn((V _arrowThis1017, int _argc1010, V v_1016, V _a1013, V _a1014, V _a1015, V[] _rest1011) => {
return ((V)((ToNum(v_1016) * ToNum(k_1007))));
}, 1, "", true)) : InvokeC(c_1009, "map", ref _mc1018[120], Fn((V _arrowThis1026, int _argc1019, V v_1025, V _a1022, V _a1023, V _a1024, V[] _rest1020) => {
return Add(v_1025, ((V)(((255D - ToNum(v_1025)) * (ToNum(k_1007) - 1D)))));
}, 1, "", true))));
return default;
}, 2, "", true);
mix_25 = Fn((V _arrowThis1036, int _argc1027, V a_1033, V b_1034, V t_1035, V _a1032, V[] _rest1028) => {
MC[] _mc1048 = _mc;
V x_1037 = default;
V y_1038 = default;
x_1037 = Call(hx_22, V.Undef, a_1033);
y_1038 = Call(hx_22, V.Undef, b_1034);
return Call(th_23, V.Undef, InvokeC(x_1037, "map", ref _mc1048[121], Fn((V _arrowThis1047, int _argc1039, V v_1045, V i_1046, V _a1043, V _a1044, V[] _rest1040) => {
return Add(v_1045, ((V)(((ToNum(GetK(y_1038, i_1046)) - ToNum(v_1045)) * ToNum(t_1035)))));
}, 2, "", true)));
return default;
}, 3, "", true);
dot_26 = Fn((V _arrowThis1057, int _argc1049, V a_1055, V b_1056, V _a1053, V _a1054, V[] _rest1050) => {
return ((V)((((ToNum(GetI(a_1055, 0)) * ToNum(GetI(b_1056, 0))) + (ToNum(GetI(a_1055, 1)) * ToNum(GetI(b_1056, 1)))) + (ToNum(GetI(a_1055, 2)) * ToNum(GetI(b_1056, 2))))));
}, 2, "", true);
pathOf_27 = Fn((V _arrowThis1065, int _argc1058, V P_1064, V _a1061, V _a1062, V _a1063, V[] _rest1059) => {
MC[] _mc1074 = _mc;
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(P_1064, "map", ref _mc1074[122], Fn((V _arrowThis1073, int _argc1066, V p_1072, V _a1069, V _a1070, V _a1071, V[] _rest1067) => {
return ((V)(JsStrBuf.Begin().N(H883(ToNum(GetI(p_1072, 0)))).S(" ").N(H883(ToNum(GetI(p_1072, 1)))).End()));
}, 1, "", true)), "join", ref _mc1074[123], ((V)("L")))).S("Z").End()));
}, 1, "", true);
circ_28 = Fn((V _arrowThis1084, int _argc1075, V cx_1081, V cy_1082, V r_1083, V _a1080, V[] _rest1076) => {
return ((V)(JsStrBuf.Begin().S("M").N(H883((ToNum(cx_1081) - ToNum(r_1083)))).S(" ").N(H883(ToNum(cy_1082))).S("a").V(r_1083).S(" ").V(r_1083).S(" 0 1 0 ").N((2D * ToNum(r_1083))).S(" 0a").V(r_1083).S(" ").V(r_1083).S(" 0 1 0 ").N(((-2D) * ToNum(r_1083))).S(" 0Z").End()));
}, 3, "", true);
ell_29 = Fn((V _arrowThis1095, int _argc1085, V cx_1091, V cy_1092, V rx_1093, V ry_1094, V[] _rest1086) => {
return ((V)(JsStrBuf.Begin().S("M").N(H883((ToNum(cx_1091) - ToNum(rx_1093)))).S(" ").N(H883(ToNum(cy_1092))).S("a").N(H883(ToNum(rx_1093))).S(" ").N(H883(ToNum(ry_1094))).S(" 0 1 0 ").N(H883((2D * ToNum(rx_1093)))).S(" 0a").N(H883(ToNum(rx_1093))).S(" ").N(H883(ToNum(ry_1094))).S(" 0 1 0 ").N(H883(((-2D) * ToNum(rx_1093)))).S(" 0Z").End()));
}, 4, "", true);
area2_33 = Fn((V _arrowThis1103, int _argc1096, V p_1102, V _a1099, V _a1100, V _a1101, V[] _rest1097) => {
double s_1104 = 0;
s_1104 = 0D;
{
double i_1105 = 0;
i_1105 = 0D;
while (true) {
if (!(Lt(((V)(i_1105)), GetLen(p_1102)))) break;
double j_1107 = 0;
j_1107 = ((i_1105 + 1D) % ToNum(GetLen(p_1102)));
s_1104 = (s_1104 + ((ToNum(GetI(GetIdx(p_1102, i_1105), 0)) * ToNum(GetI(GetIdx(p_1102, j_1107), 1))) - (ToNum(GetI(GetIdx(p_1102, j_1107), 0)) * ToNum(GetI(GetIdx(p_1102, i_1105), 1)))));
i_1105++;
}
}
return ((V)(System.Math.Abs(s_1104)));
return default;
}, 1, "", true);
box_35 = Fn((V _arrowThis1123, int _argc1108, V x_1114, V y_1115, V z_1116, V w_1117, V[] _rest1109) => {
IC[] _ic1124 = _ic;
V h_1118 = default;
V d_1119 = default;
V col_1120 = default;
V o_1122 = default;
h_1118 = (_argc1108 > 4 ? _rest1109[0] : V.Undef);
d_1119 = (_argc1108 > 5 ? _rest1109[1] : V.Undef);
col_1120 = (_argc1108 > 6 ? _rest1109[2] : V.Undef);
{ V _t1121 = (_argc1108 > 7 ? _rest1109[3] : V.Undef); if (_t1121.IsUndef) _t1121 = NewObj(0).V;
o_1122 = _t1121; }
return Call(solid_34, V.Undef, Object_assign(Lit(ref _sh[32], _ln[32], ((V)("y")), ((V)("rr")), Arr(x_1114, z_1116), ((V)((ToNum(w_1117) / 2D))), ((V)((ToNum(d_1119) / 2D))), ((V)(3D)), (Truthy(GetC(o_1122, "bev", ref _ic1124[197])) ? Arr(Arr(y_1115, ((V)(0D))), Arr(((V)((ToNum(Add(y_1115, h_1118)) - ToNum(GetC(o_1122, "bev", ref _ic1124[195]))))), ((V)(0D))), Arr(Add(y_1115, h_1118), GetC(o_1122, "bev", ref _ic1124[196]))) : Arr(Arr(y_1115, ((V)(0D))), Arr(Add(y_1115, h_1118), ((V)(0D))))), col_1120), o_1122));
}, 8, "", true);
cush_36 = Fn((V _arrowThis1140, int _argc1125, V x_1131, V y_1132, V z_1133, V w_1134, V[] _rest1126) => {
double e_1141 = 0;
V h_1135 = default;
V d_1136 = default;
V col_1137 = default;
V o_1139 = default;
h_1135 = (_argc1125 > 4 ? _rest1126[0] : V.Undef);
d_1136 = (_argc1125 > 5 ? _rest1126[1] : V.Undef);
col_1137 = (_argc1125 > 6 ? _rest1126[2] : V.Undef);
{ V _t1138 = (_argc1125 > 7 ? _rest1126[3] : V.Undef); if (_t1138.IsUndef) _t1138 = NewObj(0).V;
o_1139 = _t1138; }
e_1141 = Min(6D, (ToNum(h_1135) * 0.45));
return Call(solid_34, V.Undef, Object_assign(Lit(ref _sh[33], _ln[33], ((V)("y")), ((V)("rr")), Arr(x_1131, z_1133), ((V)((ToNum(w_1134) / 2D))), ((V)((ToNum(d_1136) / 2D))), ((V)(10D)), Arr(Arr(y_1132, ((V)(2.5))), Arr(Add(y_1132, ((V)(2.5))), ((V)(0D))), Arr(((V)((ToNum(Add(y_1132, h_1135)) - e_1141))), ((V)(0D))), Arr(Add(y_1132, h_1135), ((V)(e_1141)))), col_1137, ((V)(1D))), o_1139));
return default;
}, 8, "", true);
cyl_37 = Fn((V _arrowThis1156, int _argc1142, V x_1148, V y_1149, V z_1150, V rx_1151, V[] _rest1143) => {
MC[] _mc1169 = _mc;
IC[] _ic1157 = _ic;
V h_1152 = default;
V col_1153 = default;
V o_1155 = default;
h_1152 = (_argc1142 > 4 ? _rest1143[0] : V.Undef);
col_1153 = (_argc1142 > 5 ? _rest1143[1] : V.Undef);
{ V _t1154 = (_argc1142 > 6 ? _rest1143[2] : V.Undef); if (_t1154.IsUndef) _t1154 = NewObj(0).V;
o_1155 = _t1154; }
return Call(solid_34, V.Undef, Object_assign(Lit(ref _sh[34], _ln[34], ((V)("y")), ((V)("el")), Arr(x_1148, z_1150), rx_1151, (GetC(o_1155, "rz", ref _ic1157[198]) is var _t1158 && !_t1158.IsNullish ? _t1158 : rx_1151), ((V)(16D)), (Truthy(GetC(o_1155, "rg", ref _ic1157[201])) ? InvokeC(GetC(o_1155, "rg", ref _ic1157[199]), "map", ref _mc1169[124], FnTup((V _arrowThis1166, int _argc1159, V r_1165, V _a1162, V _a1163, V _a1164, V[] _rest1160) => {
return new Tup(Add(y_1149, GetI(r_1165, 0)), (GetI(r_1165, 1) is var _t1167 && Truthy(_t1167) ? _t1167 : ((V)(0D))), (GetI(r_1165, 2) is var _t1168 && !_t1168.IsNullish ? _t1168 : ((V)(1D))));
}, 1, "", true)) : Arr(Arr(y_1149, ((V)(0D))), Arr(Add(y_1149, h_1152), (GetC(o_1155, "top", ref _ic1157[200]) is var _t1170 && Truthy(_t1170) ? _t1170 : ((V)(0D)))))), col_1153), o_1155));
}, 7, "", true);
ball_38 = Fn((V _arrowThis1184, int _argc1171, V x_1177, V y_1178, V z_1179, V r_1180, V[] _rest1172) => {
MC[] _mc1198 = _mc;
IC[] _ic1190 = _ic;
V sx_1185 = default;
V sy_1186 = default;
V sz_1187 = default;
V K_1188 = default;
V rg_1189 = default;
V col_1181 = default;
V o_1183 = default;
col_1181 = (_argc1171 > 4 ? _rest1172[0] : V.Undef);
{ V _t1182 = (_argc1171 > 5 ? _rest1172[1] : V.Undef); if (_t1182.IsUndef) _t1182 = NewObj(0).V;
o_1183 = _t1182; }
sx_1185 = (GetC(o_1183, "sx", ref _ic1190[202]) is var _t1191 && Truthy(_t1191) ? _t1191 : ((V)(1D)));
sy_1186 = (GetC(o_1183, "sy", ref _ic1190[203]) is var _t1192 && Truthy(_t1192) ? _t1192 : ((V)(1D)));
sz_1187 = (GetC(o_1183, "sz", ref _ic1190[204]) is var _t1193 && Truthy(_t1193) ? _t1193 : ((V)(1D)));
K_1188 = (GetC(o_1183, "k", ref _ic1190[205]) is var _t1194 && Truthy(_t1194) ? _t1194 : ((V)(5D)));
rg_1189 = Arr();
{
double i_1195 = 0;
i_1195 = 0D;
while (true) {
if (!(Le(((V)(i_1195)), K_1188))) break;
double an_1197 = 0;
an_1197 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_1195) / ToNum(K_1188)));
PushC(rg_1189, ref _mc1198[125], Arr(Add(y_1178, ((V)(((ToNum(r_1180) * ToNum(sy_1186)) * (1D + FdLibm.Sin(an_1197)))))), ((V)(0D)), ((V)(Max(0.04, FdLibm.Cos(an_1197))))));
i_1195++;
}
}
return Call(solid_34, V.Undef, Object_assign(Lit(ref _sh[35], _ln[35], ((V)("y")), ((V)("el")), Arr(x_1177, z_1179), ((V)((ToNum(r_1180) * ToNum(sx_1185)))), ((V)((ToNum(r_1180) * ToNum(sz_1187)))), ((V)(12D)), rg_1189, col_1181, ((V)(1D))), o_1183));
return default;
}, 6, "", true);
slab_39 = Fn((V _arrowThis1214, int _argc1199, V x_1205, V y_1206, V z_1207, V w_1208, V[] _rest1200) => {
IC[] _ic1215 = _ic;
V h_1209 = default;
V d_1210 = default;
V col_1211 = default;
V o_1213 = default;
h_1209 = (_argc1199 > 4 ? _rest1200[0] : V.Undef);
d_1210 = (_argc1199 > 5 ? _rest1200[1] : V.Undef);
col_1211 = (_argc1199 > 6 ? _rest1200[2] : V.Undef);
{ V _t1212 = (_argc1199 > 7 ? _rest1200[3] : V.Undef); if (_t1212.IsUndef) _t1212 = NewObj(0).V;
o_1213 = _t1212; }
return Call(solid_34, V.Undef, Object_assign(Lit(ref _sh[36], _ln[36], ((V)("z")), ((V)("rr")), Arr(x_1205, Add(y_1206, ((V)((ToNum(h_1209) / 2D))))), ((V)((ToNum(w_1208) / 2D))), ((V)((ToNum(h_1209) / 2D))), ((V)(8D)), ((V)(0D)), (Truthy(GetC(o_1213, "soft", ref _ic1215[206])) ? Arr(Arr(((V)((ToNum(z_1207) - (ToNum(d_1210) / 2D)))), ((V)(2D))), Arr(((V)(((ToNum(z_1207) - (ToNum(d_1210) / 2D)) + 2D))), ((V)(0D))), Arr(((V)((ToNum(Add(z_1207, ((V)((ToNum(d_1210) / 2D))))) - 2D))), ((V)(0D))), Arr(Add(z_1207, ((V)((ToNum(d_1210) / 2D)))), ((V)(2D)))) : Arr(Arr(((V)((ToNum(z_1207) - (ToNum(d_1210) / 2D)))), ((V)(0D))), Arr(Add(z_1207, ((V)((ToNum(d_1210) / 2D)))), ((V)(0D))))), col_1211), o_1213));
}, 8, "", true);
slabX_40 = Fn((V _arrowThis1231, int _argc1216, V x_1222, V y_1223, V z_1224, V w_1225, V[] _rest1217) => {
V h_1226 = default;
V d_1227 = default;
V col_1228 = default;
V o_1230 = default;
h_1226 = (_argc1216 > 4 ? _rest1217[0] : V.Undef);
d_1227 = (_argc1216 > 5 ? _rest1217[1] : V.Undef);
col_1228 = (_argc1216 > 6 ? _rest1217[2] : V.Undef);
{ V _t1229 = (_argc1216 > 7 ? _rest1217[3] : V.Undef); if (_t1229.IsUndef) _t1229 = NewObj(0).V;
o_1230 = _t1229; }
return Call(solid_34, V.Undef, Object_assign(Lit(ref _sh[37], _ln[37], ((V)("x")), ((V)("rr")), Arr(z_1224, Add(y_1223, ((V)((ToNum(h_1226) / 2D))))), ((V)((ToNum(d_1227) / 2D))), ((V)((ToNum(h_1226) / 2D))), ((V)(3D)), Arr(Arr(((V)((ToNum(x_1222) - (ToNum(w_1225) / 2D)))), ((V)(0D))), Arr(Add(x_1222, ((V)((ToNum(w_1225) / 2D)))), ((V)(0D)))), col_1228), o_1230));
}, 8, "", true);
arcW_41 = Fn((V _arrowThis1250, int _argc1232, V x_1238, V y_1239, V z_1240, V a_1241, V[] _rest1233) => {
V b_1242 = default;
V t_1243 = default;
V h_1244 = default;
V a0_1245 = default;
V a1_1246 = default;
V col_1247 = default;
V o_1249 = default;
b_1242 = (_argc1232 > 4 ? _rest1233[0] : V.Undef);
t_1243 = (_argc1232 > 5 ? _rest1233[1] : V.Undef);
h_1244 = (_argc1232 > 6 ? _rest1233[2] : V.Undef);
a0_1245 = (_argc1232 > 7 ? _rest1233[3] : V.Undef);
a1_1246 = (_argc1232 > 8 ? _rest1233[4] : V.Undef);
col_1247 = (_argc1232 > 9 ? _rest1233[5] : V.Undef);
{ V _t1248 = (_argc1232 > 10 ? _rest1233[6] : V.Undef); if (_t1248.IsUndef) _t1248 = NewObj(0).V;
o_1249 = _t1248; }
return Call(solid_34, V.Undef, Object_assign(Lit(ref _sh[38], _ln[38], ((V)("y")), ((V)("arc")), Arr(x_1238, z_1240), a_1241, b_1242, t_1243, a0_1245, a1_1246, ((V)(5D)), Arr(Arr(y_1239, ((V)(0D))), Arr(Add(y_1239, h_1244), ((V)(0D)))), col_1247), o_1249));
}, 11, "", true);
disc_42 = Fn((V _arrowThis1265, int _argc1251, V x_1257, V y_1258, V z_1259, V r_1260, V[] _rest1252) => {
IC[] _ic1266 = _ic;
V d_1261 = default;
V col_1262 = default;
V o_1264 = default;
d_1261 = (_argc1251 > 4 ? _rest1252[0] : V.Undef);
col_1262 = (_argc1251 > 5 ? _rest1252[1] : V.Undef);
{ V _t1263 = (_argc1251 > 6 ? _rest1252[2] : V.Undef); if (_t1263.IsUndef) _t1263 = NewObj(0).V;
o_1264 = _t1263; }
return Call(solid_34, V.Undef, Object_assign(Lit(ref _sh[39], _ln[39], ((V)("z")), ((V)("el")), Arr(x_1257, y_1258), r_1260, r_1260, ((V)(14D)), Arr(Arr(z_1259, ((V)(0D))), Arr(Add(z_1259, d_1261), (GetC(o_1264, "top", ref _ic1266[207]) is var _t1267 && Truthy(_t1267) ? _t1267 : ((V)(0D))))), col_1262), o_1264));
}, 7, "", true);
pillowY_43 = Fn((V _arrowThis1283, int _argc1268, V x_1274, V y_1275, V z_1276, V w_1277, V[] _rest1269) => {
V hh_1278 = default;
V d_1279 = default;
V col_1280 = default;
V o_1282 = default;
hh_1278 = (_argc1268 > 4 ? _rest1269[0] : V.Undef);
d_1279 = (_argc1268 > 5 ? _rest1269[1] : V.Undef);
col_1280 = (_argc1268 > 6 ? _rest1269[2] : V.Undef);
{ V _t1281 = (_argc1268 > 7 ? _rest1269[3] : V.Undef); if (_t1281.IsUndef) _t1281 = NewObj(0).V;
o_1282 = _t1281; }
return Call(solid_34, V.Undef, Object_assign(Lit(ref _sh[40], _ln[40], ((V)("y")), ((V)("rr")), Arr(x_1274, z_1276), ((V)((ToNum(w_1277) / 2D))), ((V)((ToNum(d_1279) / 2D))), ((V)((Min(ToNum(w_1277), ToNum(d_1279)) * 0.3))), Arr(Arr(y_1275, ((V)(4D)), ((V)(0.9))), Arr(Add(y_1275, ((V)(3D))), ((V)(0D)), ((V)(0.99))), Arr(((V)((ToNum(Add(y_1275, hh_1278)) - 5D))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(Add(y_1275, hh_1278)) - 1.5))), ((V)(4D)), ((V)(0.95))), Arr(Add(y_1275, hh_1278), ((V)(9D)), ((V)(0.82)))), col_1280, ((V)(1D))), o_1282));
}, 8, "", true);
pillowZ_44 = Fn((V _arrowThis1299, int _argc1284, V x_1290, V y_1291, V z_1292, V w_1293, V[] _rest1285) => {
V hh_1294 = default;
V d_1295 = default;
V col_1296 = default;
V o_1298 = default;
hh_1294 = (_argc1284 > 4 ? _rest1285[0] : V.Undef);
d_1295 = (_argc1284 > 5 ? _rest1285[1] : V.Undef);
col_1296 = (_argc1284 > 6 ? _rest1285[2] : V.Undef);
{ V _t1297 = (_argc1284 > 7 ? _rest1285[3] : V.Undef); if (_t1297.IsUndef) _t1297 = NewObj(0).V;
o_1298 = _t1297; }
return Call(solid_34, V.Undef, Object_assign(Lit(ref _sh[41], _ln[41], ((V)("z")), ((V)("rr")), Arr(x_1290, Add(y_1291, ((V)((ToNum(hh_1294) / 2D))))), ((V)((ToNum(w_1293) / 2D))), ((V)((ToNum(hh_1294) / 2D))), ((V)((Min(ToNum(w_1293), ToNum(hh_1294)) * 0.4))), Arr(Arr(((V)((ToNum(z_1292) - (ToNum(d_1295) / 2D)))), ((V)(5D)), ((V)(0.86))), Arr(((V)(((ToNum(z_1292) - (ToNum(d_1295) / 2D)) + 3D))), ((V)(0D)), ((V)(0.97))), Arr(((V)((ToNum(Add(z_1292, ((V)((ToNum(d_1295) / 2D))))) - 3D))), ((V)(0D)), ((V)(1D))), Arr(Add(z_1292, ((V)((ToNum(d_1295) / 2D)))), ((V)(5D)), ((V)(0.88)))), col_1296, ((V)(1D))), o_1298));
}, 8, "", true);
legs4_45 = Fn((V _arrowThis1314, int _argc1300, V x_1306, V z_1307, V h_1308, V col_1309, V[] _rest1301) => {
V r_1311 = default;
V y_1313 = default;
{ V _t1310 = (_argc1300 > 4 ? _rest1301[0] : V.Undef); if (_t1310.IsUndef) _t1310 = ((V)(4D));
r_1311 = _t1310; }
{ V _t1312 = (_argc1300 > 5 ? _rest1301[1] : V.Undef); if (_t1312.IsUndef) _t1312 = ((V)(0D));
y_1313 = _t1312; }
return Arr(Call(cyl_37, V.Undef, ((V)((-ToNum(x_1306)))), y_1313, ((V)((-ToNum(z_1307)))), r_1311, h_1308, col_1309, Lit(ref _sh[42], _ln[42], ((V)(8D)))), Call(cyl_37, V.Undef, x_1306, y_1313, ((V)((-ToNum(z_1307)))), r_1311, h_1308, col_1309, Lit(ref _sh[43], _ln[43], ((V)(8D)))), Call(cyl_37, V.Undef, ((V)((-ToNum(x_1306)))), y_1313, z_1307, r_1311, h_1308, col_1309, Lit(ref _sh[44], _ln[44], ((V)(8D)))), Call(cyl_37, V.Undef, x_1306, y_1313, z_1307, r_1311, h_1308, col_1309, Lit(ref _sh[45], _ln[45], ((V)(8D)))));
}, 6, "", true);
quarters_46 = Fn((V _arrowThis1322, int _argc1315, V fn_1321, V _a1318, V _a1319, V _a1320, V[] _rest1316) => {
MC[] _mc1331 = _mc;
return InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _mc1331[126], Fn((V _arrowThis1330, int _argc1323, V q_1329, V _a1326, V _a1327, V _a1328, V[] _rest1324) => {
return Call(fn_1321, V.Undef, ((V)(((ToNum(q_1329) * System.Math.PI) / 2D))), ((V)(((ToNum(Add(q_1329, ((V)(1D)))) * System.Math.PI) / 2D))));
}, 1, "", true));
}, 1, "", true);
CR_47 = ((V)("#fffaf1"));
WH_48 = ((V)("#ffffff"));
MT_49 = ((V)("#c9d3d8"));
GOLD_50 = ((V)("#e2b14a"));
NEON_51 = Arr(((V)("#4fe0d0")), ((V)("#ffd66b")), ((V)("#ff9d4a")), ((V)("#a6f06a")), ((V)("#6ac8ff")), ((V)("#8f7bff")));
FAB_52 = Arr(Lit(ref _sh[46], _ln[46], ((V)("#84b6c9")), ((V)("#e3946a"))), Lit(ref _sh[47], _ln[47], ((V)("#e3946a")), ((V)("#f2c255"))), Lit(ref _sh[48], _ln[48], ((V)("#9fc684")), ((V)("#fffaf1"))), Lit(ref _sh[49], _ln[49], ((V)("#f2c255")), ((V)("#84b6c9"))), Lit(ref _sh[50], _ln[50], ((V)("#8f86c9")), ((V)("#f2c255"))));
WOOD_53 = Arr(Lit(ref _sh[51], _ln[51], ((V)("#d49a60")), ((V)("#84b6c9")), ((V)("#e3946a"))), Lit(ref _sh[52], _ln[52], ((V)("#a86b36")), ((V)("#f2c255")), ((V)("#9fc684"))), Lit(ref _sh[53], _ln[53], ((V)("#f0d2a4")), ((V)("#9fc684")), ((V)("#84b6c9"))), Lit(ref _sh[54], _ln[54], ((V)("#e3946a")), ((V)("#fffaf1")), ((V)("#f2c255"))));
pal_54 = Fn((V _arrowThis1340, int _argc1332, V D_1338, V ci_1339, V _a1336, V _a1337, V[] _rest1333) => {
IC[] _ic1345 = _ic;
V c_1341 = default;
V a_1342 = default;
V b_1343 = default;
V w_1344 = default;
c_1341 = ((GetC(D_1338, "cols", ref _ic1345[208]) is var _t1346 && !Truthy(_t1346) ? _t1346 : GetIdx(GetC(D_1338, "cols", ref _ic1345[209]), (ToNum(ci_1339) % ToNum(GetLen(GetC(D_1338, "cols", ref _ic1345[210])))))) is var _t1347 && Truthy(_t1347) ? _t1347 : NewObj(0).V);
a_1342 = Call(mix_25, V.Undef, (GetC(c_1341, "a", ref _ic1345[211]) is var _t1348 && Truthy(_t1348) ? _t1348 : ((V)("#84b6c9"))), ((V)("#ffffff")), ((V)(0.1)));
b_1343 = Call(mix_25, V.Undef, (GetC(c_1341, "b", ref _ic1345[212]) is var _t1349 && Truthy(_t1349) ? _t1349 : ((V)("#f2c255"))), ((V)("#ffffff")), ((V)(0.08)));
w_1344 = Call(mix_25, V.Undef, (GetC(c_1341, "w", ref _ic1345[213]) is var _t1350 && Truthy(_t1350) ? _t1350 : ((V)("#d49a60"))), ((V)("#ffffff")), ((V)(0.1)));
return Lit(ref _sh[55], _ln[55], a_1342, b_1343, Call(mix_25, V.Undef, a_1342, ((V)("#ffffff")), ((V)(0.22))), Call(shade_24, V.Undef, a_1342, ((V)(0.86))), Call(mix_25, V.Undef, b_1343, ((V)("#ffffff")), ((V)(0.2))), Call(shade_24, V.Undef, b_1343, ((V)(0.86))), w_1344, Call(shade_24, V.Undef, w_1344, ((V)(0.76))), Call(mix_25, V.Undef, w_1344, ((V)("#ffffff")), ((V)(0.25))), (GetC(c_1341, "m", ref _ic1345[214]) is var _t1351 && Truthy(_t1351) ? _t1351 : ((V)("#d5dde2"))), c_1341);
return default;
}, 2, "", true);
FS_55 = 1.16;
GR_56 = ((GetC(GV("window", ref _ic1352[215]), "House3D", ref _ic1352[216]) is var _t1353 && !Truthy(_t1353) ? _t1353 : GetC(GetC(GV("window", ref _ic1352[217]), "House3D", ref _ic1352[218]), "_GR", ref _ic1352[219])) is var _t1354 && Truthy(_t1354) ? _t1354 : New(GV("Map", ref _ic1352[220])));
HSL_58 = FnTup((V _arrowThis1362, int _argc1355, V h_1361, V _a1358, V _a1359, V _a1360, V[] _rest1356) => {
MC[] _mc1381 = _mc;
V r_1363 = default;
V g_1364 = default;
V b_1365 = default;
double mx_1366 = 0;
double mn_1367 = 0;
double l_1368 = 0;
double d_1369 = 0;
double hh_1370 = 0;
double s_1371 = 0;
{ V _t1372 = InvokeC(Call(hx_22, V.Undef, h_1361), "map", ref _mc1381[127], Fn((V _arrowThis1380, int _argc1373, V v_1379, V _a1376, V _a1377, V _a1378, V[] _rest1374) => {
return ((V)((ToNum(v_1379) / 255D)));
}, 1, "", true));
{ V _t1382 = ListOf(_t1372);
{ V _t1383 = GetIdx(_t1382, 0D);
r_1363 = _t1383; }
{ V _t1384 = GetIdx(_t1382, 1D);
g_1364 = _t1384; }
{ V _t1385 = GetIdx(_t1382, 2D);
b_1365 = _t1385; }
} }
mx_1366 = Max(ToNum(r_1363), ToNum(g_1364), ToNum(b_1365));
mn_1367 = Min(ToNum(r_1363), ToNum(g_1364), ToNum(b_1365));
l_1368 = ((mx_1366 + mn_1367) / 2D);
d_1369 = (mx_1366 - mn_1367);
hh_1370 = 0D;
s_1371 = 0D;
if ((d_1369 > 0.000001)) {
s_1371 = (d_1369 / (1D - System.Math.Abs(((2D * l_1368) - 1D))));
hh_1370 = (SEqN(r_1363, mx_1366) ? (((ToNum(g_1364) - ToNum(b_1365)) / d_1369) % 6D) : (SEqN(g_1364, mx_1366) ? (((ToNum(b_1365) - ToNum(r_1363)) / d_1369) + 2D) : (((ToNum(r_1363) - ToNum(g_1364)) / d_1369) + 4D)));
hh_1370 = (hh_1370 * 60D);
if ((hh_1370 < 0D)) {
hh_1370 = (hh_1370 + 360D);
}
}
return new Tup(((V)(hh_1370)), ((V)(s_1371)), ((V)(l_1368)));
return default;
}, 1, "", true);
MATC_59 = New(GV("Map", ref _ic1352[221]));
matOf_60 = Fn((V _arrowThis1393, int _argc1386, V S_1392, V _a1389, V _a1390, V _a1391, V[] _rest1387) => {
MC[] _mc1401 = _mc;
IC[] _ic1399 = _ic;
V c_1394 = default;
V h_1395 = default;
V s_1396 = default;
V l_1397 = default;
JsStrBuf m_1398 = null;
if (Truthy(GetC(S_1392, "mat", ref _ic1399[222]))) {
return GetC(S_1392, "mat", ref _ic1399[223]);
}
if (Truthy(GetC(S_1392, "emit", ref _ic1399[224]))) {
return ((V)("emit"));
}
if (Truthy((GetC(S_1392, "shine", ref _ic1399[225]) is var _t1400 && Truthy(_t1400) ? _t1400 : GetC(S_1392, "org", ref _ic1399[226])))) {
return ((V)("gloss"));
}
if (Truthy(GetC(S_1392, "soft", ref _ic1399[227]))) {
return ((V)("fab"));
}
c_1394 = GetC(S_1392, "col", ref _ic1399[228]);
if (Truthy(InvokeC(MATC_59, "has", ref _mc1401[128], c_1394))) {
return InvokeC(MATC_59, "get", ref _mc1401[129], c_1394);
}
{ Tup _t1402 = CallT(HSL_58, V.Undef, c_1394).Listed();
h_1395 = _t1402.Get(0);
s_1396 = _t1402.Get(1);
l_1397 = _t1402.Get(2);
}
m_1398 = JsStrBuf.Local("paint");
if (LtN(s_1396, 0.18)) {
m_1398.Set((GtN(l_1397, 0.9) ? "cer" : (GtN(l_1397, 0.3) ? "metal" : "paint")));
} else {
if (((((GeN(h_1395, 38D) && LeN(h_1395, 54D)) && GtN(s_1396, 0.55)) && GtN(l_1397, 0.45)) && LtN(l_1397, 0.78))) {
m_1398.Set("metal");
} else {
if ((((((GeN(h_1395, 16D) && LeN(h_1395, 42D)) && GeN(s_1396, 0.2)) && LeN(s_1396, 0.62)) && GeN(l_1397, 0.22)) && LeN(l_1397, 0.72))) {
m_1398.Set("wood");
}
}
}
InvokeC(MATC_59, "set", ref _mc1401[130], c_1394, ((V)(m_1398.Str)));
return ((V)(m_1398.Str));
return default;
}, 1, "", true);
TEX_61 = Lit(ref _sh[56], _ln[56], ((V)("url(#mtWood) none")), ((V)("url(#mtFab) none")), ((V)("url(#mtMetal) none")), ((V)("url(#mtPaint) none")));
MDEFS_62 = ((V)(JsStrBuf.Begin().S("<pattern id=\"mtWood\" width=\"64\" height=\"14\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 3Q16 1.6 32 3.2T64 3M0 9.5Q20 11 40 9T64 9.8\" fill=\"none\" stroke=\"#3b1d08\" stroke-opacity=\"0.2\" stroke-width=\"0.8\"/><path d=\"M6 6.2q10-1.4 22 0M38 12.2q8 1 18-0.4\" fill=\"none\" stroke=\"#3b1d08\" stroke-opacity=\"0.13\" stroke-width=\"0.6\"/><path d=\"M0 5.6Q24 4.4 64 6\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.13\" stroke-width=\"0.7\"/><ellipse cx=\"50\" cy=\"6.4\" rx=\"2.6\" ry=\"1.2\" fill=\"none\" stroke=\"#3b1d08\" stroke-opacity=\"0.2\" stroke-width=\"0.6\"/></pattern>").S("<pattern id=\"mtFab\" width=\"5\" height=\"5\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 1.2H5M0 3.7H5\" stroke=\"#000000\" stroke-opacity=\"0.06\" stroke-width=\"1\"/><path d=\"M1.2 0V5M3.7 0V5\" stroke=\"#ffffff\" stroke-opacity=\"0.08\" stroke-width=\"0.9\"/></pattern>").S("<pattern id=\"mtMetal\" width=\"46\" height=\"5\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 1H30M8 3.4H46\" stroke=\"#ffffff\" stroke-opacity=\"0.24\" stroke-width=\"0.6\"/><path d=\"M14 2.2H40M0 4.4H12\" stroke=\"#000000\" stroke-opacity=\"0.08\" stroke-width=\"0.5\"/></pattern>").S("<pattern id=\"mtPaint\" width=\"14\" height=\"14\" patternUnits=\"userSpaceOnUse\"><circle cx=\"3\" cy=\"4\" r=\"0.7\" fill=\"#000000\" fill-opacity=\"0.08\"/><circle cx=\"10\" cy=\"2\" r=\"0.5\" fill=\"#ffffff\" fill-opacity=\"0.14\"/><circle cx=\"8\" cy=\"10\" r=\"0.8\" fill=\"#000000\" fill-opacity=\"0.06\"/><circle cx=\"12.5\" cy=\"12\" r=\"0.5\" fill=\"#ffffff\" fill-opacity=\"0.12\"/><circle cx=\"1.5\" cy=\"11\" r=\"0.6\" fill=\"#000000\" fill-opacity=\"0.07\"/></pattern>").S("<radialGradient id=\"mVol\" cx=\"34%\" cy=\"26%\" r=\"82%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.26\"/><stop offset=\"0.38\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.7\" stop-color=\"#1a0c04\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#1a0c04\" stop-opacity=\"0.3\"/></radialGradient>").End()));
grads_63 = Fn((V _arrowThis1410, int _argc1403, V ids_1409, V _a1406, V _a1407, V _a1408, V[] _rest1404) => {
MC[] _mc1424 = _mc;
V lin_1411 = default;
V rad_1412 = default;
lin_1411 = Arr();
rad_1412 = Arr();
InvokeC(ids_1409, "forEach", ref _mc1424[133], Fn((V _arrowThis1420, int _argc1413, V id_1419, V _a1416, V _a1417, V _a1418, V[] _rest1414) => {
MC[] _mc1422 = _mc;
IC[] _ic1423 = _ic;
V g_1421 = default;
g_1421 = InvokeC(GR_56, "get", ref _mc1422[131], id_1419);
if (!(Truthy(g_1421))) {
return default;
}
PushC((SEqS(GetC(g_1421, "t", ref _ic1423[230]), "R") ? rad_1412 : lin_1411), ref _mc1422[132], (SEqS(GetC(g_1421, "t", ref _ic1423[229]), "T") ? Object_assign(Lit(ref _sh[57], _ln[57], ((V)("1")), ((V)("0.7"))), g_1421) : Object_assign(Lit(ref _sh[58], _ln[58], ((V)("0.85")), ((V)("1"))), g_1421)));
return default;
}, 1, "", true));
return Lit(ref _sh[59], _ln[59], lin_1411, rad_1412);
return default;
}, 1, "", true);
CACHE_64 = ((GetC(GV("window", ref _ic1352[231]), "House3D", ref _ic1352[232]) is var _t1425 && !Truthy(_t1425) ? _t1425 : GetC(GetC(GV("window", ref _ic1352[233]), "House3D", ref _ic1352[234]), "CACHE", ref _ic1352[235])) is var _t1426 && Truthy(_t1426) ? _t1426 : New(GV("Map", ref _ic1352[236])));
seatXY_66 = Fn((V _arrowThis1436, int _argc1427, V D_1433, V rot_1434, V k_1435, V _a1432, V[] _rest1428) => {
IC[] _ic1441 = _ic;
V s_1437 = default;
double tr_1438 = 0;
double c_1439 = 0;
double sn_1440 = 0;
s_1437 = GetK(GetC(D_1433, "seats", ref _ic1441[237]), k_1435);
tr_1438 = ((ToNum(rot_1434) * System.Math.PI) / 180D);
c_1439 = FdLibm.Cos(tr_1438);
sn_1440 = FdLibm.Sin(tr_1438);
return Lit(ref _sh[60], _ln[60], ((V)((((ToNum(GetC(s_1437, "x", ref _ic1441[238])) * c_1439) + (ToNum(GetC(s_1437, "z", ref _ic1441[239])) * sn_1440)) * FS_55))), ((V)(((((-ToNum(GetC(s_1437, "x", ref _ic1441[240]))) * sn_1440) + (ToNum(GetC(s_1437, "z", ref _ic1441[241])) * c_1439)) * FS_55))), ((V)((ToNum(GetC(s_1437, "h", ref _ic1441[242])) * FS_55))), (GetC(s_1437, "f", ref _ic1441[243]) is var _t1442 && Truthy(_t1442) ? _t1442 : ((V)(0D))), (GetC(s_1437, "k", ref _ic1441[244]) is var _t1443 && Truthy(_t1443) ? _t1443 : GetC(D_1433, "act", ref _ic1441[245])));
return default;
}, 3, "", true);
useXY_67 = Fn((V _arrowThis1452, int _argc1444, V D_1450, V rot_1451, V _a1448, V _a1449, V[] _rest1445) => {
IC[] _ic1457 = _ic;
V u_1453 = default;
double tr_1454 = 0;
double c_1455 = 0;
double sn_1456 = 0;
u_1453 = GetC(D_1450, "use", ref _ic1457[246]);
tr_1454 = ((ToNum(rot_1451) * System.Math.PI) / 180D);
c_1455 = FdLibm.Cos(tr_1454);
sn_1456 = FdLibm.Sin(tr_1454);
return Lit(ref _sh[61], _ln[61], ((V)((((ToNum(GetC(u_1453, "x", ref _ic1457[247])) * c_1455) + (ToNum(GetC(u_1453, "z", ref _ic1457[248])) * sn_1456)) * FS_55))), ((V)(((((-ToNum(GetC(u_1453, "x", ref _ic1457[249]))) * sn_1456) + (ToNum(GetC(u_1453, "z", ref _ic1457[250])) * c_1455)) * FS_55))), GetC(u_1453, "inside", ref _ic1457[251]));
return default;
}, 2, "", true);
half_68 = Fn((V _arrowThis1466, int _argc1458, V D_1464, V rot_1465, V _a1462, V _a1463, V[] _rest1459) => {
IC[] _ic1470 = _ic;
double tr_1467 = 0;
double c_1468 = 0;
double s_1469 = 0;
tr_1467 = ((ToNum(rot_1465) * System.Math.PI) / 180D);
c_1468 = System.Math.Abs(FdLibm.Cos(tr_1467));
s_1469 = System.Math.Abs(FdLibm.Sin(tr_1467));
return Lit(ref _sh[62], _ln[62], ((V)(((((ToNum(GetC(D_1464, "w", ref _ic1470[252])) / 2D) * c_1468) + ((ToNum(GetC(D_1464, "d", ref _ic1470[253])) / 2D) * s_1469)) * FS_55))), ((V)(((((ToNum(GetC(D_1464, "w", ref _ic1470[254])) / 2D) * s_1469) + ((ToNum(GetC(D_1464, "d", ref _ic1470[255])) / 2D) * c_1468)) * FS_55))));
return default;
}, 2, "", true);
prism_69 = Fn((V _arrowThis1483, int _argc1471, V x0_1477, V x1_1478, V pts_1479, V col_1480, V[] _rest1472) => {
V o_1482 = default;
{ V _t1481 = (_argc1471 > 4 ? _rest1472[0] : V.Undef); if (_t1481.IsUndef) _t1481 = NewObj(0).V;
o_1482 = _t1481; }
return Call(solid_34, V.Undef, Object_assign(Lit(ref _sh[63], _ln[63], ((V)("x")), ((V)("poly")), Arr(((V)(0D)), ((V)(0D))), pts_1479, Arr(Arr(x0_1477, ((V)(0D))), Arr(x1_1478, ((V)(0D)))), col_1480), o_1482));
}, 5, "", true);
prismZ_70 = Fn((V _arrowThis1496, int _argc1484, V z0_1490, V z1_1491, V pts_1492, V col_1493, V[] _rest1485) => {
V o_1495 = default;
{ V _t1494 = (_argc1484 > 4 ? _rest1485[0] : V.Undef); if (_t1494.IsUndef) _t1494 = NewObj(0).V;
o_1495 = _t1494; }
return Call(solid_34, V.Undef, Object_assign(Lit(ref _sh[64], _ln[64], ((V)("z")), ((V)("poly")), Arr(((V)(0D)), ((V)(0D))), pts_1492, Arr(Arr(z0_1490, ((V)(0D))), Arr(z1_1491, ((V)(0D)))), col_1493), o_1495));
}, 5, "", true);
CAT_71 = ((GetC(GV("window", ref _ic1352[256]), "House3D", ref _ic1352[257]) is var _t1497 && !Truthy(_t1497) ? _t1497 : GetC(GetC(GV("window", ref _ic1352[258]), "House3D", ref _ic1352[259]), "CAT", ref _ic1352[260])) is var _t1498 && Truthy(_t1498) ? _t1498 : NewObj(0).V);
SetC(GV("window", ref _ic1352[263]), "House3D", Object_assign((GetC(GV("window", ref _ic1352[261]), "House3D", ref _ic1352[262]) is var _t1499 && Truthy(_t1499) ? _t1499 : NewObj(0).V), Lit(ref _sh[66], _ln[66], MDEFS_62, matOf_60, grads_63, ((V)(FS_55)), ((V)(SA_9)), ((V)(CA_10)), ((V)(VW_13)), ((V)(FY0_14)), ((V)(FY1_15)), sAt_18, edge_20, edge0_19, RM_16, CAT_71, render_65, seatXY_66, useXY_67, half_68, pal_54, CACHE_64, GR_56, Lit(ref _sh[65], _ln[65], solid_34, box_35, cush_36, cyl_37, ball_38, slab_39, slabX_40, arcW_41, disc_42, pillowY_43, pillowZ_44, legs4_45, quarters_46, mix_25, shade_24, prism_69, prismZ_70, hull_30, pathOf_27, circ_28, ell_29, f1_21, NEON_51, CR_47, WH_48, MT_49, GOLD_50))), ref _ic1352[264]);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
