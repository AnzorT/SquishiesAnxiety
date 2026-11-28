// house4.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_house4_js
    {

        // f1 (house4.js:10), called directly
        static double H836(double v_837) { return (Round((v_837 * 10D)) / 10D); }
        // edge0 (house4.js:9), called directly
        static double H904(double y_894) { return ((y_894 < 262D) ? (100D - (((y_894 - 100D) * 100D) / 162D)) : 0D); }
        static readonly IC[] _ic = new IC[397];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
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
V p_80 = default;
V cr_81 = default;
V lo_82 = default;
V up_83 = default;
if (_self72.IsNullish) _self72 = GlobalV;
p_80 = InvokeC(InvokeC(pts_79, "slice", ref _ic[0]), "sort", ref _ic[1], Fn((V _arrowThis92, int _argc84, V a_90, V b_91, V _a88, V _a89, V[] _rest85) => {
return (((V)((ToNum(GetIdx(a_90, 0D)) - ToNum(GetIdx(b_91, 0D))))) is var _t93 && Truthy(_t93) ? _t93 : ((V)((ToNum(GetIdx(a_90, 1D)) - ToNum(GetIdx(b_91, 1D))))));
}, 2, "", true));
if (LtN(GetC(p_80, "length", ref _ic[2]), 3D)) {
return p_80;
}
cr_81 = Fn((V _arrowThis103, int _argc94, V o_100, V a_101, V b_102, V _a99, V[] _rest95) => {
return ((V)((((ToNum(GetIdx(a_101, 0D)) - ToNum(GetIdx(o_100, 0D))) * (ToNum(GetIdx(b_102, 1D)) - ToNum(GetIdx(o_100, 1D)))) - ((ToNum(GetIdx(a_101, 1D)) - ToNum(GetIdx(o_100, 1D))) * (ToNum(GetIdx(b_102, 0D)) - ToNum(GetIdx(o_100, 0D)))))));
}, 3, "", true);
lo_82 = Arr();
up_83 = Arr();
{
foreach (V _k104 in new JsIter(p_80)) {
V q_105 = default;
q_105 = _k104;
while ((GeN(GetC(lo_82, "length", ref _ic[3]), 2D) && LeN(Call(cr_81, V.Undef, GetIdx(lo_82, (ToNum(GetC(lo_82, "length", ref _ic[4])) - 2D)), GetIdx(lo_82, (ToNum(GetC(lo_82, "length", ref _ic[5])) - 1D)), q_105), 0D))) {
InvokeC(lo_82, "pop", ref _ic[6]);
}
InvokeC(lo_82, "push", ref _ic[7], q_105);
}
}
{
double i_106 = 0;
i_106 = (ToNum(GetC(p_80, "length", ref _ic[8])) - 1D);
while (true) {
if (!((i_106 >= 0D))) break;
V q_108 = default;
q_108 = GetIdx(p_80, i_106);
while ((GeN(GetC(up_83, "length", ref _ic[9]), 2D) && LeN(Call(cr_81, V.Undef, GetIdx(up_83, (ToNum(GetC(up_83, "length", ref _ic[10])) - 2D)), GetIdx(up_83, (ToNum(GetC(up_83, "length", ref _ic[11])) - 1D)), q_108), 0D))) {
InvokeC(up_83, "pop", ref _ic[12]);
}
InvokeC(up_83, "push", ref _ic[13], q_108);
i_106--;
}
}
InvokeC(up_83, "pop", ref _ic[14]);
InvokeC(lo_82, "pop", ref _ic[15]);
return InvokeC(lo_82, "concat", ref _ic[16], up_83);
return default;
}, 1, "hull", false);
ring_31 = Fn((V _self109, int _argc110, V o_116, V ins_117, V sc_118, V _a115, V[] _rest111) => {
double Aa_119 = 0;
double Bb_120 = 0;
double rt_121 = 0;
double rb_122 = 0;
double S_123 = 0;
V r_124 = default;
if (_self109.IsNullish) _self109 = GlobalV;
if (SEqS(GetC(o_116, "sh", ref _ic[17]), "poly")) {
V P_125 = default;
double A_126 = 0;
P_125 = InvokeC(GetC(o_116, "pts", ref _ic[18]), "map", ref _ic[19], FnTup((V _arrowThis134, int _argc127, V p_133, V _a130, V _a131, V _a132, V[] _rest128) => {
return new Tup(((V)((ToNum(GetIdx(p_133, 0D)) * ToNum(sc_118)))), ((V)((ToNum(GetIdx(p_133, 1D)) * ToNum(sc_118)))));
}, 1, "", true));
A_126 = 0D;
{
double i_135 = 0;
i_135 = 0D;
while (true) {
if (!(Lt(((V)(i_135)), GetC(P_125, "length", ref _ic[20])))) break;
double j_137 = 0;
j_137 = ((i_135 + 1D) % ToNum(GetC(P_125, "length", ref _ic[21])));
A_126 = (A_126 + ((ToNum(GetIdx(GetIdx(P_125, i_135), 0D)) * ToNum(GetIdx(GetIdx(P_125, j_137), 1D))) - (ToNum(GetIdx(GetIdx(P_125, j_137), 0D)) * ToNum(GetIdx(GetIdx(P_125, i_135), 1D)))));
i_135++;
}
}
if ((A_126 < 0D)) {
P_125 = InvokeC(P_125, "reverse", ref _ic[22]);
}
return P_125;
}
if (SEqS(GetC(o_116, "sh", ref _ic[23]), "arc")) {
V N_138 = default;
V @out_139 = default;
V inn_140 = default;
N_138 = (GetC(o_116, "n", ref _ic[24]) is var _t141 && Truthy(_t141) ? _t141 : ((V)(6D)));
@out_139 = Arr();
inn_140 = Arr();
{
double i_142 = 0;
i_142 = 0D;
while (true) {
if (!(Le(((V)(i_142)), N_138))) break;
V t_144 = default;
t_144 = Add(GetC(o_116, "a0", ref _ic[25]), ((V)((((ToNum(GetC(o_116, "a1", ref _ic[26])) - ToNum(GetC(o_116, "a0", ref _ic[27]))) * i_142) / ToNum(N_138)))));
InvokeC(@out_139, "push", ref _ic[30], Arr(((V)((ToNum(GetC(o_116, "a", ref _ic[28])) * FdLibm.Cos(ToNum(t_144))))), ((V)((ToNum(GetC(o_116, "b", ref _ic[29])) * FdLibm.Sin(ToNum(t_144)))))));
InvokeC(inn_140, "push", ref _ic[35], Arr(((V)(((ToNum(GetC(o_116, "a", ref _ic[31])) - ToNum(GetC(o_116, "th", ref _ic[32]))) * FdLibm.Cos(ToNum(t_144))))), ((V)(((ToNum(GetC(o_116, "b", ref _ic[33])) - ToNum(GetC(o_116, "th", ref _ic[34]))) * FdLibm.Sin(ToNum(t_144)))))));
i_142++;
}
}
return InvokeC(@out_139, "concat", ref _ic[37], InvokeC(inn_140, "reverse", ref _ic[36]));
}
Aa_119 = Max(0.05, ((ToNum(GetC(o_116, "a", ref _ic[38])) - ToNum(ins_117)) * ToNum(sc_118)));
Bb_120 = Max(0.05, ((ToNum(GetC(o_116, "b", ref _ic[39])) - ToNum(ins_117)) * ToNum(sc_118)));
if (SEqS(GetC(o_116, "sh", ref _ic[40]), "el")) {
V N_145 = default;
V r_146 = default;
N_145 = (GetC(o_116, "n", ref _ic[41]) is var _t147 && Truthy(_t147) ? _t147 : ((V)(16D)));
r_146 = Arr();
{
double i_148 = 0;
i_148 = 0D;
while (true) {
if (!(Lt(((V)(i_148)), N_145))) break;
double t_150 = 0;
t_150 = (((i_148 / ToNum(N_145)) * 2D) * System.Math.PI);
InvokeC(r_146, "push", ref _ic[42], Arr(((V)((Aa_119 * FdLibm.Cos(t_150)))), ((V)((Bb_120 * FdLibm.Sin(t_150))))));
i_148++;
}
}
return r_146;
}
rt_121 = Max(0D, Min(((ToNum((GetC(o_116, "r", ref _ic[43]) is var _t151 && Truthy(_t151) ? _t151 : ((V)(0D)))) - ToNum(ins_117)) * ToNum(sc_118)), Aa_119, Bb_120));
rb_122 = Max(0D, Min(((ToNum(((GetC(o_116, "rb", ref _ic[44]) is var _t152 && !_t152.IsNullish ? _t152 : GetC(o_116, "r", ref _ic[45])) is var _t153 && !_t153.IsNullish ? _t153 : ((V)(0D)))) - ToNum(ins_117)) * ToNum(sc_118)), Aa_119, Bb_120));
S_123 = 5D;
r_124 = Arr();
InvokeC(Arr(Arr(((V)(Aa_119)), ((V)(Bb_120)), ((V)(0D)), ((V)(rt_121))), Arr(((V)((-Aa_119))), ((V)(Bb_120)), ((V)(90D)), ((V)(rt_121))), Arr(((V)((-Aa_119))), ((V)((-Bb_120))), ((V)(180D)), ((V)(rb_122))), Arr(((V)(Aa_119)), ((V)((-Bb_120))), ((V)(270D)), ((V)(rb_122)))), "forEach", ref _ic[47], Fn((V _arrowThis169, int _argc154, V _a156, V _a157, V _a158, V _a159, V[] _rest155) => {
double ox_170 = 0;
double oy_171 = 0;
V cx_162 = default;
V cy_164 = default;
V a0_166 = default;
V R_168 = default;
{ V _t160 = ListOf(_a156);
{ V _t161 = GetIdx(_t160, 0D);
cx_162 = _t161; }
{ V _t163 = GetIdx(_t160, 1D);
cy_164 = _t163; }
{ V _t165 = GetIdx(_t160, 2D);
a0_166 = _t165; }
{ V _t167 = GetIdx(_t160, 3D);
R_168 = _t167; }
}
ox_170 = (ToNum(cx_162) - (Sign(ToNum(cx_162)) * ToNum(R_168)));
oy_171 = (ToNum(cy_164) - (Sign(ToNum(cy_164)) * ToNum(R_168)));
{
double i_172 = 0;
i_172 = 0D;
while (true) {
if (!((i_172 <= S_123))) break;
double t_174 = 0;
t_174 = ((ToNum(Add(a0_166, ((V)(((90D * i_172) / S_123))))) * System.Math.PI) / 180D);
InvokeC(r_124, "push", ref _ic[46], Arr(((V)((ox_170 + (ToNum(R_168) * FdLibm.Cos(t_174))))), ((V)((oy_171 + (ToNum(R_168) * FdLibm.Sin(t_174)))))));
i_172++;
}
}
return default;
}, 1, "", true));
return r_124;
return default;
}, 3, "ring", false);
newell_32 = Fn((V _self175, int _argc176, V q_182, V _a179, V _a180, V _a181, V[] _rest177) => {
V n_183 = default;
if (_self175.IsNullish) _self175 = GlobalV;
n_183 = Arr(((V)(0D)), ((V)(0D)), ((V)(0D)));
{
double i_184 = 0;
i_184 = 0D;
while (true) {
if (!(Lt(((V)(i_184)), GetC(q_182, "length", ref _ic[48])))) break;
V a_186 = default;
V b_187 = default;
a_186 = GetIdx(q_182, i_184);
b_187 = GetIdx(q_182, ((i_184 + 1D) % ToNum(GetC(q_182, "length", ref _ic[49]))));
OpSetK(n_183, ((V)(0D)), 0, ((V)(((ToNum(GetIdx(a_186, 1D)) - ToNum(GetIdx(b_187, 1D))) * ToNum(Add(GetIdx(a_186, 2D), GetIdx(b_187, 2D)))))));
OpSetK(n_183, ((V)(1D)), 0, ((V)(((ToNum(GetIdx(a_186, 2D)) - ToNum(GetIdx(b_187, 2D))) * ToNum(Add(GetIdx(a_186, 0D), GetIdx(b_187, 0D)))))));
OpSetK(n_183, ((V)(2D)), 0, ((V)(((ToNum(GetIdx(a_186, 0D)) - ToNum(GetIdx(b_187, 0D))) * ToNum(Add(GetIdx(a_186, 1D), GetIdx(b_187, 1D)))))));
i_184++;
}
}
return n_183;
return default;
}, 1, "newell", false);
solid_34 = Fn((V _self188, int _argc189, V o_195, V _a192, V _a193, V _a194, V[] _rest190) => {
V ax_196 = default;
V cu_197 = default;
V cv_198 = default;
V yw_199 = default;
double cy_200 = 0;
double sy_201 = 0;
V m3_202 = default;
V n3_203 = default;
V axis_204 = default;
V R2_205 = default;
V R3_206 = default;
V faces_207 = default;
double l_208 = 0;
if (_self188.IsNullish) _self188 = GlobalV;
ax_196 = (GetC(o_195, "ax", ref _ic[50]) is var _t209 && Truthy(_t209) ? _t209 : ((V)("y")));
cu_197 = GetIdx(GetC(o_195, "c", ref _ic[51]), 0D);
cv_198 = GetIdx(GetC(o_195, "c", ref _ic[52]), 1D);
yw_199 = (GetC(o_195, "yaw", ref _ic[53]) is var _t210 && Truthy(_t210) ? _t210 : ((V)(0D)));
cy_200 = FdLibm.Cos(ToNum(yw_199));
sy_201 = FdLibm.Sin(ToNum(yw_199));
m3_202 = FnTup((V _arrowThis220, int _argc211, V u_217, V v_218, V t_219, V _a216, V[] _rest212) => {
return (SEqS(ax_196, "y") ? new Tup(((V)((ToNum(Add(cu_197, ((V)((ToNum(u_217) * cy_200))))) - (ToNum(v_218) * sy_201)))), t_219, Add(Add(cv_198, ((V)((ToNum(u_217) * sy_201)))), ((V)((ToNum(v_218) * cy_200))))) : (SEqS(ax_196, "z") ? new Tup(Add(cu_197, u_217), Add(cv_198, v_218), t_219) : new Tup(t_219, Add(cv_198, v_218), Add(cu_197, u_217))));
}, 3, "", true);
n3_203 = FnTup((V _arrowThis229, int _argc221, V u_227, V v_228, V _a225, V _a226, V[] _rest222) => {
return (SEqS(ax_196, "y") ? new Tup(((V)(((ToNum(u_227) * cy_200) - (ToNum(v_228) * sy_201)))), ((V)(0D)), ((V)(((ToNum(u_227) * sy_201) + (ToNum(v_228) * cy_200))))) : (SEqS(ax_196, "z") ? new Tup(u_227, v_228, ((V)(0D))) : new Tup(((V)(0D)), v_228, u_227)));
}, 2, "", true);
axis_204 = (SEqS(ax_196, "y") ? Arr(((V)(0D)), ((V)(1D)), ((V)(0D))) : (SEqS(ax_196, "z") ? Arr(((V)(0D)), ((V)(0D)), ((V)(1D))) : Arr(((V)(1D)), ((V)(0D)), ((V)(0D)))));
R2_205 = InvokeC(GetC(o_195, "rings", ref _ic[54]), "map", ref _ic[55], Fn((V _arrowThis237, int _argc230, V r_236, V _a233, V _a234, V _a235, V[] _rest231) => {
return Call(ring_31, V.Undef, o_195, (GetIdx(r_236, 1D) is var _t238 && Truthy(_t238) ? _t238 : ((V)(0D))), (GetIdx(r_236, 2D) is var _t239 && !_t239.IsNullish ? _t239 : ((V)(1D))));
}, 1, "", true));
R3_206 = InvokeC(GetC(o_195, "rings", ref _ic[57]), "map", ref _ic[58], Fn((V _arrowThis248, int _argc240, V r_246, V k_247, V _a244, V _a245, V[] _rest241) => {
return InvokeC(GetK(R2_205, k_247), "map", ref _ic[56], FnTup((V _arrowThis260, int _argc249, V _a251, V _a252, V _a253, V _a254, V[] _rest250) => {
V u_257 = default;
V v_259 = default;
{ V _t255 = ListOf(_a251);
{ V _t256 = GetIdx(_t255, 0D);
u_257 = _t256; }
{ V _t258 = GetIdx(_t255, 1D);
v_259 = _t258; }
}
return CallT(m3_202, V.Undef, u_257, v_259, GetIdx(r_246, 0D));
}, 1, "", true));
}, 2, "", true));
faces_207 = Arr();
{
double k_261 = 0;
k_261 = 0D;
while (true) {
if (!((k_261 < (ToNum(GetC(R3_206, "length", ref _ic[59])) - 1D)))) break;
V a_263 = default;
V b_264 = default;
V a2_265 = default;
V b2_266 = default;
V N_267 = default;
a_263 = GetIdx(R3_206, k_261);
b_264 = GetIdx(R3_206, (k_261 + 1D));
a2_265 = GetIdx(R2_205, k_261);
b2_266 = GetIdx(R2_205, (k_261 + 1D));
N_267 = GetC(a_263, "length", ref _ic[60]);
{
double i_268 = 0;
i_268 = 0D;
while (true) {
if (!(Lt(((V)(i_268)), N_267))) break;
double j_270 = 0;
V q_271 = default;
V nn_272 = default;
double L_273 = 0;
double du_274 = 0;
double dv_275 = 0;
j_270 = ((i_268 + 1D) % ToNum(N_267));
q_271 = Arr(GetIdx(a_263, i_268), GetIdx(a_263, j_270), GetIdx(b_264, j_270), GetIdx(b_264, i_268));
nn_272 = Call(newell_32, V.Undef, q_271);
L_273 = Hypot(ToNum(GetIdx(nn_272, 0D)), ToNum(GetIdx(nn_272, 1D)), ToNum(GetIdx(nn_272, 2D)));
if ((L_273 < 0.02)) {
goto _cont269;
}
nn_272 = InvokeC(nn_272, "map", ref _ic[61], Fn((V _arrowThis283, int _argc276, V v_282, V _a279, V _a280, V _a281, V[] _rest277) => {
return ((V)((ToNum(v_282) / L_273)));
}, 1, "", true));
du_274 = (ToNum(GetIdx(GetIdx(a2_265, j_270), 0D)) - ToNum(GetIdx(GetIdx(a2_265, i_268), 0D)));
dv_275 = (ToNum(GetIdx(GetIdx(a2_265, j_270), 1D)) - ToNum(GetIdx(GetIdx(a2_265, i_268), 1D)));
if (((System.Math.Abs(du_274) + System.Math.Abs(dv_275)) < 0.000001)) {
du_274 = (ToNum(GetIdx(GetIdx(b2_266, j_270), 0D)) - ToNum(GetIdx(GetIdx(b2_266, i_268), 0D)));
dv_275 = (ToNum(GetIdx(GetIdx(b2_266, j_270), 1D)) - ToNum(GetIdx(GetIdx(b2_266, i_268), 1D)));
}
if (LtN(Call(dot_26, V.Undef, nn_272, Call(n3_203, V.Undef, ((V)(dv_275)), ((V)((-du_274))))), 0D)) {
nn_272 = InvokeC(nn_272, "map", ref _ic[62], Fn((V _arrowThis291, int _argc284, V v_290, V _a287, V _a288, V _a289, V[] _rest285) => {
return ((V)((-ToNum(v_290))));
}, 1, "", true));
}
InvokeC(faces_207, "push", ref _ic[63], NewObj(2).Put("q", q_271).Put("n", nn_272).V);
_cont269: ;
i_268++;
}
}
k_261++;
}
}
if (GtN(Call(area2_33, V.Undef, GetIdx(R2_205, 0D)), 0.5)) {
InvokeC(faces_207, "push", ref _ic[65], NewObj(3).Put("q", GetIdx(R3_206, 0D)).Put("n", InvokeC(axis_204, "map", ref _ic[64], Fn((V _arrowThis299, int _argc292, V v_298, V _a295, V _a296, V _a297, V[] _rest293) => {
return ((V)((-ToNum(v_298))));
}, 1, "", true))).Put("cap", ((V)(1D))).V);
}
l_208 = (ToNum(GetC(R2_205, "length", ref _ic[66])) - 1D);
if (GtN(Call(area2_33, V.Undef, GetIdx(R2_205, l_208)), 0.5)) {
InvokeC(faces_207, "push", ref _ic[67], NewObj(3).Put("q", GetIdx(R3_206, l_208)).Put("n", axis_204).Put("cap", ((V)(2D))).V);
}
return NewObj(17).Put("faces", faces_207).Put("pts", InvokeSpread(Arr(), "concat", new ArrBuilder().Spread(R3_206).V)).Put("col", GetC(o_195, "col", ref _ic[68])).Put("soft", GetC(o_195, "soft", ref _ic[69])).Put("shine", GetC(o_195, "shine", ref _ic[70])).Put("org", GetC(o_195, "org", ref _ic[71])).Put("emit", GetC(o_195, "emit", ref _ic[72])).Put("cv", ((V)(((SEqS(GetC(o_195, "sh", ref _ic[73]), "arc") || SEqN(GetC(o_195, "cv", ref _ic[74]), 0D)) ? 0D : 1D)))).Put("zb", (GetC(o_195, "zb", ref _ic[75]) is var _t300 && Truthy(_t300) ? _t300 : ((V)(0D)))).Put("noOut", GetC(o_195, "noOut", ref _ic[76])).Put("part", GetC(o_195, "part", ref _ic[77])).Put("op", GetC(o_195, "op", ref _ic[78])).Put("mat", GetC(o_195, "mat", ref _ic[79])).Put("scr", (Truthy(GetC(o_195, "scr", ref _ic[81])) ? NewObj(1).Put("r", (GetC(o_195, "r", ref _ic[80]) is var _t301 && Truthy(_t301) ? _t301 : ((V)(0D)))).V : V.Null)).Put("tex", GetC(o_195, "tex", ref _ic[82])).Put("texTop", GetC(o_195, "texTop", ref _ic[83])).Put("texO", GetC(o_195, "texO", ref _ic[84])).V;
return default;
}, 1, "solid", false);
gref_57 = Fn((V _self302, int _argc303, V t_309, V col_310, V set_311, V _a308, V[] _rest304) => {
V id_312 = default;
if (_self302.IsNullish) _self302 = GlobalV;
id_312 = ((V)(JsStrBuf.Begin().S("h").V(t_309).V(InvokeC(col_310, "replace", ref _ic[85], ((V)("#")), ((V)("")))).End()));
if (!(Truthy(InvokeC(GR_56, "has", ref _ic[86], id_312)))) {
InvokeC(GR_56, "set", ref _ic[87], id_312, (SEqS(t_309, "S") ? NewObj(4).Put("id", id_312).Put("t", t_309).Put("c0", Call(shade_24, V.Undef, col_310, ((V)(1.1)))).Put("c1", Call(shade_24, V.Undef, col_310, ((V)(0.7)))).V : (SEqS(t_309, "T") ? NewObj(4).Put("id", id_312).Put("t", t_309).Put("c0", Call(shade_24, V.Undef, col_310, ((V)(1.22)))).Put("c1", Call(shade_24, V.Undef, col_310, ((V)(1.02)))).V : NewObj(4).Put("id", id_312).Put("t", t_309).Put("c0", Call(shade_24, V.Undef, col_310, ((V)(1.3)))).Put("c1", Call(shade_24, V.Undef, col_310, ((V)(0.66)))).V)));
}
InvokeC(set_311, "add", ref _ic[88], id_312);
return ((V)(JsStrBuf.Begin().S("url(#").V(id_312).S(")").End()));
return default;
}, 3, "gref", false);
render_65 = Fn((V _self313, int _argc314, V t_320, V rot_321, V ci_322, V v_323, V[] _rest315) => {
V key_324 = default;
V hit_325 = default;
V D_326 = default;
V sol_327 = default;
double tr_328 = 0;
double c_329 = 0;
double s_330 = 0;
V Z_331 = default;
V Rn_332 = default;
V Rf_333 = default;
V R_334 = default;
V pr_335 = default;
V gs_336 = default;
V hi_337 = default;
V sd_338 = default;
V SQ_339 = default;
double vwx_340 = 0;
double vwz_341 = 0;
V inFr_342 = default;
V KID_343 = default;
V roots_344 = default;
double nf_345 = 0;
V list_346 = default;
V @out_347 = default;
V x0_348 = default;
V y0_349 = default;
V x1_350 = default;
V y1_351 = default;
V grow_352 = default;
V FR_353 = default;
V fpR_354 = default;
V shP_355 = default;
V ftP_356 = default;
V ctP_357 = default;
V face_358 = default;
V glow_359 = default;
V G_360 = default;
V pv_361 = default;
V screen_362 = default;
V res_363 = default;
if (_self313.IsNullish) _self313 = GlobalV;
key_324 = ((V)(JsStrBuf.Begin().V(t_320).S("|").V(rot_321).S("|").V(ci_322).S("|").V((v_323 is var _t364 && Truthy(_t364) ? _t364 : ((V)("")))).End()));
hit_325 = InvokeC(CACHE_64, "get", ref _ic[89], key_324);
if (Truthy(hit_325)) {
return hit_325;
}
D_326 = GetK(CAT_71, t_320);
if (!(Truthy(D_326))) {
return V.Null;
}
sol_327 = InvokeC(D_326, "build", ref _ic[90], Call(pal_54, V.Undef, D_326, (ci_322 is var _t365 && Truthy(_t365) ? _t365 : ((V)(0D)))), (v_323 is var _t366 && Truthy(_t366) ? _t366 : ((V)(""))));
tr_328 = ((ToNum(rot_321) * System.Math.PI) / 180D);
c_329 = FdLibm.Cos(tr_328);
s_330 = FdLibm.Sin(tr_328);
Z_331 = (GetC(D_326, "zs", ref _ic[91]) is var _t367 && Truthy(_t367) ? _t367 : ((V)(1D)));
Rn_332 = FnTup((V _arrowThis375, int _argc368, V p_374, V _a371, V _a372, V _a373, V[] _rest369) => {
return new Tup(((V)(((ToNum(GetIdx(p_374, 0D)) * c_329) + (ToNum(GetIdx(p_374, 2D)) * s_330)))), GetIdx(p_374, 1D), ((V)((((-ToNum(GetIdx(p_374, 0D))) * s_330) + (ToNum(GetIdx(p_374, 2D)) * c_329)))));
}, 1, "", true);
Rf_333 = FnTup((V _arrowThis383, int _argc376, V p_382, V _a379, V _a380, V _a381, V[] _rest377) => {
return new Tup(((V)((((ToNum(GetIdx(p_382, 0D)) * c_329) + (ToNum(GetIdx(p_382, 2D)) * s_330)) * FS_55))), ((V)((ToNum(GetIdx(p_382, 1D)) * FS_55))), ((V)(((((-ToNum(GetIdx(p_382, 0D))) * s_330) + (ToNum(GetIdx(p_382, 2D)) * c_329)) * FS_55))));
}, 1, "", true);
R_334 = FnTup((V _arrowThis391, int _argc384, V p_390, V _a387, V _a388, V _a389, V[] _rest385) => {
return new Tup(((V)(((((ToNum(GetIdx(p_390, 0D)) * c_329) + (ToNum(GetIdx(p_390, 2D)) * s_330)) * FS_55) * ToNum(Z_331)))), ((V)(((ToNum(GetIdx(p_390, 1D)) * FS_55) * ToNum(Z_331)))), ((V)((((((-ToNum(GetIdx(p_390, 0D))) * s_330) + (ToNum(GetIdx(p_390, 2D)) * c_329)) * FS_55) * ToNum(Z_331)))));
}, 1, "", true);
pr_335 = FnTup((V _arrowThis399, int _argc392, V p_398, V _a395, V _a396, V _a397, V[] _rest393) => {
return new Tup(GetIdx(p_398, 0D), ((V)(((ToNum(GetIdx(p_398, 2D)) * SA_9) - (ToNum(GetIdx(p_398, 1D)) * CA_10)))));
}, 1, "", true);
gs_336 = New(G("Set"));
hi_337 = Fn((V _arrowThis409, int _argc400, V P_406, V L_407, V o_408, V _a405, V[] _rest401) => {
double a_410 = 0;
double b_411 = 0;
double cc_412 = 0;
double d_413 = 0;
double w_414 = 0;
double hh_415 = 0;
a_410 = 1000000000D;
b_411 = 1000000000D;
cc_412 = (-1000000000D);
d_413 = (-1000000000D);
InvokeC(P_406, "forEach", ref _ic[92], Fn((V _arrowThis423, int _argc416, V q_422, V _a419, V _a420, V _a421, V[] _rest417) => {
a_410 = Min(a_410, ToNum(GetIdx(q_422, 0D)));
cc_412 = Max(cc_412, ToNum(GetIdx(q_422, 0D)));
b_411 = Min(b_411, ToNum(GetIdx(q_422, 1D)));
d_413 = Max(d_413, ToNum(GetIdx(q_422, 1D)));
return default;
}, 1, "", true));
w_414 = (cc_412 - a_410);
hh_415 = (d_413 - b_411);
if (((w_414 < 8D) || ((ToNum(Call(area2_33, V.Undef, P_406)) / 2D) < ((w_414 * hh_415) * 0.5)))) {
return default;
}
InvokeC(L_407, "push", ref _ic[93], NewObj(5).Put("d", Call(ell_29, V.Undef, ((V)((a_410 + (w_414 * 0.36)))), ((V)((b_411 + (hh_415 * 0.32)))), ((V)((w_414 * 0.24))), ((V)((hh_415 * 0.18))))).Put("f", ((V)("url(#hiW)"))).Put("s", ((V)("none"))).Put("w", ((V)(0D))).Put("o", o_408).V);
return default;
}, 3, "", true);
sd_338 = V.Null;
if (Truthy(GetC(D_326, "inside", ref _ic[94]))) {
Tup q_424 = default;
q_424 = CallT(R_334, V.Undef, GetC(D_326, "inside", ref _ic[95]));
sd_338 = ((V)(((ToNum(q_424.Get(1)) * SA_9) + (ToNum(q_424.Get(2)) * CA_10))));
}
SQ_339 = (Truthy((((((sd_338.IsNullish && !(Truthy(GetC(D_326, "roam", ref _ic[103])))) && !(Truthy(GetC(D_326, "noFront", ref _ic[104])))) ? V.True : V.False) is var _t434 && !Truthy(_t434) ? _t434 : GetC(D_326, "seats", ref _ic[105])) is var _t435 && !Truthy(_t435) ? _t435 : GetC(GetC(D_326, "seats", ref _ic[106]), "length", ref _ic[107]))) ? InvokeC(GetC(D_326, "seats", ref _ic[101]), "map", ref _ic[102], Fn((V _arrowThis432, int _argc425, V q_431, V _a428, V _a429, V _a430, V[] _rest426) => {
return NewObj(4).Put("x", GetC(q_431, "x", ref _ic[96])).Put("z", GetC(q_431, "z", ref _ic[97])).Put("h", GetC(q_431, "h", ref _ic[98])).Put("m", ((V)((SEqS((GetC(q_431, "k", ref _ic[99]) is var _t433 && Truthy(_t433) ? _t433 : GetC(D_326, "act", ref _ic[100])), "nap") ? 34D : 8D)))).V;
}, 1, "", true)) : V.Null);
vwx_340 = (-s_330);
vwz_341 = c_329;
inFr_342 = Fn((V _arrowThis443, int _argc436, V B_442, V _a439, V _a440, V _a441, V[] _rest437) => {
double cx_444 = 0;
double cz_445 = 0;
V q_446 = default;
double bd_447 = 0;
if ((!(Truthy(SQ_339)) || !(Truthy(B_442)))) {
return (false ? V.True : V.False);
}
cx_444 = (ToNum(Add(GetIdx(B_442, 0D), GetIdx(B_442, 1D))) / 2D);
cz_445 = (ToNum(Add(GetIdx(B_442, 4D), GetIdx(B_442, 5D))) / 2D);
q_446 = GetIdx(SQ_339, 0D);
bd_447 = 1000000000000000000D;
InvokeC(SQ_339, "forEach", ref _ic[112], Fn((V _arrowThis455, int _argc448, V p_454, V _a451, V _a452, V _a453, V[] _rest449) => {
double d_456 = 0;
d_456 = (((ToNum(GetC(p_454, "x", ref _ic[108])) - cx_444) * (ToNum(GetC(p_454, "x", ref _ic[109])) - cx_444)) + ((ToNum(GetC(p_454, "z", ref _ic[110])) - cz_445) * (ToNum(GetC(p_454, "z", ref _ic[111])) - cz_445)));
if ((d_456 < bd_447)) {
bd_447 = d_456;
q_446 = p_454;
}
return default;
}, 1, "", true));
if (Lt(GetIdx(B_442, 3D), Add(GetC(q_446, "h", ref _ic[113]), ((V)(6D))))) {
return (false ? V.True : V.False);
}
return ((((((vwz_341 > 0.3) && Gt(GetIdx(B_442, 4D), Add(GetC(q_446, "z", ref _ic[114]), GetC(q_446, "m", ref _ic[115])))) || ((vwz_341 < (-0.3)) && LtN(GetIdx(B_442, 5D), (ToNum(GetC(q_446, "z", ref _ic[116])) - ToNum(GetC(q_446, "m", ref _ic[117])))))) || ((vwx_340 > 0.3) && Gt(GetIdx(B_442, 0D), Add(GetC(q_446, "x", ref _ic[118]), GetC(q_446, "m", ref _ic[119]))))) || ((vwx_340 < (-0.3)) && LtN(GetIdx(B_442, 1D), (ToNum(GetC(q_446, "x", ref _ic[120])) - ToNum(GetC(q_446, "m", ref _ic[121])))))) ? V.True : V.False);
return default;
}, 1, "", true);
KID_343 = New(G("Map"));
roots_344 = Arr();
InvokeC(sol_327, "forEach", ref _ic[133], Fn((V _arrowThis464, int _argc457, V S_463, V _a460, V _a461, V _a462, V[] _rest458) => {
if (Truthy((GetC(S_463, "par", ref _ic[122]) is var _t465 && !Truthy(_t465) ? _t465 : InvokeC(sol_327, "includes", ref _ic[124], GetC(S_463, "par", ref _ic[123]))))) {
if (!(Truthy(InvokeC(KID_343, "has", ref _ic[126], GetC(S_463, "par", ref _ic[125]))))) {
InvokeC(KID_343, "set", ref _ic[128], GetC(S_463, "par", ref _ic[127]), Arr());
}
InvokeC(InvokeC(KID_343, "get", ref _ic[130], GetC(S_463, "par", ref _ic[129])), "push", ref _ic[131], S_463);
} else {
InvokeC(roots_344, "push", ref _ic[132], S_463);
}
return default;
}, 1, "", true));
nf_345 = 0D;
list_346 = InvokeC(roots_344, "map", ref _ic[139], Fn((V _arrowThis473, int _argc466, V S_472, V _a469, V _a470, V _a471, V[] _rest467) => {
V pts_474 = default;
V C0_475 = default;
V C1_476 = default;
V C2_477 = default;
V n_478 = default;
pts_474 = InvokeC(GetC(S_472, "pts", ref _ic[134]), "map", ref _ic[135], R_334);
C0_475 = ((V)(0D));
C1_476 = ((V)(0D));
C2_477 = ((V)(0D));
InvokeC(pts_474, "forEach", ref _ic[136], Fn((V _arrowThis486, int _argc479, V p_485, V _a482, V _a483, V _a484, V[] _rest480) => {
C0_475 = Add(C0_475, GetIdx(p_485, 0D));
C1_476 = Add(C1_476, GetIdx(p_485, 1D));
C2_477 = Add(C2_477, GetIdx(p_485, 2D));
return default;
}, 1, "", true));
n_478 = GetC(pts_474, "length", ref _ic[137]);
return NewObj(3).Put("S", S_472).Put("pts", pts_474).Put("dep", Add(((V)((((ToNum(C1_476) / ToNum(n_478)) * SA_9) + ((ToNum(C2_477) / ToNum(n_478)) * CA_10)))), GetC(S_472, "zb", ref _ic[138]))).V;
return default;
}, 1, "", true));
InvokeC(list_346, "sort", ref _ic[142], Fn((V _arrowThis495, int _argc487, V a_493, V b_494, V _a491, V _a492, V[] _rest488) => {
return ((V)((ToNum(GetC(a_493, "dep", ref _ic[140])) - ToNum(GetC(b_494, "dep", ref _ic[141])))));
}, 2, "", true));
{
V n_496 = default;
double EP_497 = 0;
double wx_498 = 0;
double wz_499 = 0;
V after_500 = default;
V indeg_501 = default;
V inS_502 = default;
V done_503 = default;
V out2_504 = default;
n_496 = GetC(list_346, "length", ref _ic[143]);
EP_497 = 4D;
wx_498 = (-s_330);
wz_499 = c_329;
InvokeC(list_346, "forEach", ref _ic[149], Fn((V _arrowThis512, int _argc505, V e_511, V _a508, V _a509, V _a510, V[] _rest506) => {
V L_513 = default;
V a_514 = default;
V b_515 = default;
double u0_516 = 0;
double u1_517 = 0;
double md_518 = 0;
L_513 = Arr(((V)(1000000000D)), ((V)((-1000000000D))), ((V)(1000000000D)), ((V)((-1000000000D))), ((V)(1000000000D)), ((V)((-1000000000D))));
InvokeC(GetC(GetC(e_511, "S", ref _ic[144]), "pts", ref _ic[145]), "forEach", ref _ic[146], Fn((V _arrowThis526, int _argc519, V p_525, V _a522, V _a523, V _a524, V[] _rest520) => {
if (Lt(GetIdx(p_525, 0D), GetIdx(L_513, 0D))) {
SetIdx(L_513, 0D, GetIdx(p_525, 0D));
}
if (Gt(GetIdx(p_525, 0D), GetIdx(L_513, 1D))) {
SetIdx(L_513, 1D, GetIdx(p_525, 0D));
}
if (Lt(GetIdx(p_525, 1D), GetIdx(L_513, 2D))) {
SetIdx(L_513, 2D, GetIdx(p_525, 1D));
}
if (Gt(GetIdx(p_525, 1D), GetIdx(L_513, 3D))) {
SetIdx(L_513, 3D, GetIdx(p_525, 1D));
}
if (Lt(GetIdx(p_525, 2D), GetIdx(L_513, 4D))) {
SetIdx(L_513, 4D, GetIdx(p_525, 2D));
}
if (Gt(GetIdx(p_525, 2D), GetIdx(L_513, 5D))) {
SetIdx(L_513, 5D, GetIdx(p_525, 2D));
}
return default;
}, 1, "", true));
a_514 = ((V)(1000000000D));
b_515 = ((V)((-1000000000D)));
u0_516 = 1000000000D;
u1_517 = (-1000000000D);
md_518 = (-1000000000D);
InvokeC(GetC(e_511, "pts", ref _ic[147]), "forEach", ref _ic[148], Fn((V _arrowThis534, int _argc527, V p_533, V _a530, V _a531, V _a532, V[] _rest528) => {
double sy_535 = 0;
double dd_536 = 0;
if (Lt(GetIdx(p_533, 0D), a_514)) {
a_514 = GetIdx(p_533, 0D);
}
if (Gt(GetIdx(p_533, 0D), b_515)) {
b_515 = GetIdx(p_533, 0D);
}
sy_535 = ((ToNum(GetIdx(p_533, 2D)) * SA_9) - (ToNum(GetIdx(p_533, 1D)) * CA_10));
dd_536 = ((ToNum(GetIdx(p_533, 1D)) * SA_9) + (ToNum(GetIdx(p_533, 2D)) * CA_10));
if ((sy_535 < u0_516)) {
u0_516 = sy_535;
}
if ((sy_535 > u1_517)) {
u1_517 = sy_535;
}
if ((dd_536 > md_518)) {
md_518 = dd_536;
}
return default;
}, 1, "", true));
Set(e_511, "L", L_513);
Set(e_511, "sb", Arr(a_514, b_515, ((V)(u0_516)), ((V)(u1_517))));
Set(e_511, "md", ((V)(md_518)));
return default;
}, 1, "", true));
after_500 = Array_from(NewObj(1).Put("length", n_496).V, Fn((V _arrowThis543, int _argc537, V _a539, V _a540, V _a541, V _a542, V[] _rest538) => {
return Arr();
}, 0, "", true));
indeg_501 = InvokeC(New(G("Array"), n_496), "fill", ref _ic[150], ((V)(0D)));
inS_502 = InvokeC(New(G("Array"), n_496), "fill", ref _ic[151], ((V)(0D)));
{
double i_544 = 0;
i_544 = 0D;
while (true) {
if (!(Lt(((V)(i_544)), n_496))) break;
{
double j_546 = 0;
j_546 = (i_544 + 1D);
while (true) {
if (!(Lt(((V)(j_546)), n_496))) break;
V A_548 = default;
V B_549 = default;
V P_550 = default;
V Q_551 = default;
V a_552 = default;
V b_553 = default;
V ax_554 = default;
V f_555 = default;
double st_556 = 0;
A_548 = GetIdx(list_346, i_544);
B_549 = GetIdx(list_346, j_546);
P_550 = GetC(A_548, "sb", ref _ic[152]);
Q_551 = GetC(B_549, "sb", ref _ic[153]);
if ((((LtN(GetIdx(P_550, 1D), (ToNum(GetIdx(Q_551, 0D)) - 2.5)) || LtN(GetIdx(Q_551, 1D), (ToNum(GetIdx(P_550, 0D)) - 2.5))) || LtN(GetIdx(P_550, 3D), (ToNum(GetIdx(Q_551, 2D)) - 2.5))) || LtN(GetIdx(Q_551, 3D), (ToNum(GetIdx(P_550, 2D)) - 2.5)))) {
goto _cont547;
}
a_552 = GetC(A_548, "L", ref _ic[154]);
b_553 = GetC(B_549, "L", ref _ic[155]);
ax_554 = Arr(Arr(((V)(Max((ToNum(GetIdx(a_552, 2D)) - ToNum(GetIdx(b_553, 3D))), (ToNum(GetIdx(b_553, 2D)) - ToNum(GetIdx(a_552, 3D)))))), ((V)(1D)), ((V)((Gt(GetIdx(a_552, 2D), GetIdx(b_553, 2D)) ? 1D : (-1D))))));
if ((System.Math.Abs(wx_498) > 0.15)) {
InvokeC(ax_554, "push", ref _ic[156], Arr(((V)(Max((ToNum(GetIdx(a_552, 0D)) - ToNum(GetIdx(b_553, 1D))), (ToNum(GetIdx(b_553, 0D)) - ToNum(GetIdx(a_552, 1D)))))), ((V)(0D)), ((V)(((Gt(GetIdx(a_552, 0D), GetIdx(b_553, 0D)) ? 1D : (-1D)) * Sign(wx_498))))));
}
if ((System.Math.Abs(wz_499) > 0.15)) {
InvokeC(ax_554, "push", ref _ic[157], Arr(((V)(Max((ToNum(GetIdx(a_552, 4D)) - ToNum(GetIdx(b_553, 5D))), (ToNum(GetIdx(b_553, 4D)) - ToNum(GetIdx(a_552, 5D)))))), ((V)(0D)), ((V)(((Gt(GetIdx(a_552, 4D), GetIdx(b_553, 4D)) ? 1D : (-1D)) * Sign(wz_499))))));
}
if (Truthy((InvokeC(ax_554, "some", ref _ic[158], Fn((V _arrowThis564, int _argc557, V p_563, V _a560, V _a561, V _a562, V[] _rest558) => {
return ((GtN(GetIdx(p_563, 0D), 0D) && SEqN(GetIdx(p_563, 2D), 1D)) ? V.True : V.False);
}, 1, "", true)) is var _t573 && !Truthy(_t573) ? _t573 : InvokeC(ax_554, "some", ref _ic[159], Fn((V _arrowThis572, int _argc565, V p_571, V _a568, V _a569, V _a570, V[] _rest566) => {
return ((GtN(GetIdx(p_571, 0D), 0D) && SEqN(GetIdx(p_571, 2D), (-1D))) ? V.True : V.False);
}, 1, "", true))))) {
goto _cont547;
}
InvokeC(ax_554, "sort", ref _ic[160], Fn((V _arrowThis582, int _argc574, V p_580, V q_581, V _a578, V _a579, V[] _rest575) => {
return ((V)((ToNum(GetIdx(q_581, 0D)) - ToNum(GetIdx(p_580, 0D)))));
}, 2, "", true));
f_555 = (GtN(GetIdx(GetIdx(ax_554, 0D), 0D), (-EP_497)) ? GetIdx(GetIdx(ax_554, 0D), 2D) : ((V)(0D)));
st_556 = (Truthy((f_555 is var _t583 && !Truthy(_t583) ? _t583 : (GtN(GetIdx(GetIdx(ax_554, 0D), 0D), 0D) ? V.True : V.False))) ? 1D : 0D);
if ((!(Truthy(f_555)) && (System.Math.Abs((ToNum(GetC(A_548, "md", ref _ic[161])) - ToNum(GetC(B_549, "md", ref _ic[162])))) > 1D))) {
f_555 = ((V)((Gt(GetC(A_548, "md", ref _ic[163]), GetC(B_549, "md", ref _ic[164])) ? 1D : (-1D))));
}
if (SEqN(f_555, 1D)) {
InvokeC(GetIdx(after_500, j_546), "push", ref _ic[165], Arr(((V)(i_544)), ((V)(st_556))));
IncK(indeg_501, ((V)(i_544)), 1D, false);
OpSetK(inS_502, ((V)(i_544)), 0, ((V)(st_556)));
} else {
if (SEqN(f_555, (-1D))) {
InvokeC(GetIdx(after_500, i_544), "push", ref _ic[166], Arr(((V)(j_546)), ((V)(st_556))));
IncK(indeg_501, ((V)(j_546)), 1D, false);
OpSetK(inS_502, ((V)(j_546)), 0, ((V)(st_556)));
}
}
_cont547: ;
j_546++;
}
}
i_544++;
}
}
done_503 = InvokeC(New(G("Array"), n_496), "fill", ref _ic[167], (false ? V.True : V.False));
out2_504 = Arr();
{
double k_584 = 0;
k_584 = 0D;
while (true) {
if (!(Lt(((V)(k_584)), n_496))) break;
double pick_586 = 0;
pick_586 = (-1D);
{
double i_587 = 0;
i_587 = 0D;
while (true) {
if (!(Lt(((V)(i_587)), n_496))) break;
if ((!(Truthy(GetIdx(done_503, i_587))) && SEqN(GetIdx(indeg_501, i_587), 0D))) {
pick_586 = i_587;
break;
}
i_587++;
}
}
if ((pick_586 < 0D)) {
V bs_589 = default;
V bd_590 = default;
nf_345++;
bs_589 = ((V)(1000000000D));
bd_590 = ((V)(1000000000D));
{
double i_591 = 0;
i_591 = 0D;
while (true) {
if (!(Lt(((V)(i_591)), n_496))) break;
if ((!(Truthy(GetIdx(done_503, i_591))) && (Lt(GetIdx(inS_502, i_591), bs_589) || (SEq(GetIdx(inS_502, i_591), bs_589) && Lt(GetIdx(indeg_501, i_591), bd_590))))) {
bs_589 = GetIdx(inS_502, i_591);
bd_590 = GetIdx(indeg_501, i_591);
pick_586 = i_591;
}
i_591++;
}
}
}
SetIdx(done_503, pick_586, (true ? V.True : V.False));
InvokeC(out2_504, "push", ref _ic[168], GetIdx(list_346, pick_586));
InvokeC(GetIdx(after_500, pick_586), "forEach", ref _ic[169], Fn((V _arrowThis604, int _argc593, V _a595, V _a596, V _a597, V _a598, V[] _rest594) => {
V q_601 = default;
V st_603 = default;
{ V _t599 = ListOf(_a595);
{ V _t600 = GetIdx(_t599, 0D);
q_601 = _t600; }
{ V _t602 = GetIdx(_t599, 1D);
st_603 = _t602; }
}
IncK(indeg_501, q_601, -1D, false);
OpSetK(inS_502, q_601, 1, st_603);
return default;
}, 1, "", true));
k_584++;
}
}
Set(list_346, "length", ((V)(0D)));
InvokeC(out2_504, "forEach", ref _ic[171], Fn((V _arrowThis612, int _argc605, V e_611, V _a608, V _a609, V _a610, V[] _rest606) => {
return InvokeC(list_346, "push", ref _ic[170], e_611);
}, 1, "", true));
}
@out_347 = NewObj(4).Put("back", Arr()).Put("part", Arr()).Put("front", Arr()).Put("nf", ((V)(nf_345))).V;
x0_348 = ((V)(1000000000D));
y0_349 = ((V)(1000000000D));
x1_350 = ((V)((-1000000000D)));
y1_351 = ((V)((-1000000000D)));
grow_352 = Fn((V _arrowThis620, int _argc613, V P_619, V _a616, V _a617, V _a618, V[] _rest614) => {
return InvokeC(P_619, "forEach", ref _ic[172], Fn((V _arrowThis628, int _argc621, V p_627, V _a624, V _a625, V _a626, V[] _rest622) => {
if (Lt(GetIdx(p_627, 0D), x0_348)) {
x0_348 = GetIdx(p_627, 0D);
}
if (Gt(GetIdx(p_627, 0D), x1_350)) {
x1_350 = GetIdx(p_627, 0D);
}
if (Lt(GetIdx(p_627, 1D), y0_349)) {
y0_349 = GetIdx(p_627, 1D);
}
if (Gt(GetIdx(p_627, 1D), y1_351)) {
y1_351 = GetIdx(p_627, 1D);
}
return default;
}, 1, "", true));
}, 1, "", true);
FR_353 = New(G("Set"));
if (Truthy(SQ_339)) {
V near_629 = default;
V ov_630 = default;
near_629 = Fn((V _arrowThis638, int _argc631, V B_637, V _a634, V _a635, V _a636, V[] _rest632) => {
double cx_639 = 0;
double cz_640 = 0;
V k_641 = default;
double bd_642 = 0;
cx_639 = (ToNum(Add(GetIdx(B_637, 0D), GetIdx(B_637, 1D))) / 2D);
cz_640 = (ToNum(Add(GetIdx(B_637, 4D), GetIdx(B_637, 5D))) / 2D);
k_641 = ((V)(0D));
bd_642 = 1000000000000000000D;
InvokeC(SQ_339, "forEach", ref _ic[177], Fn((V _arrowThis651, int _argc643, V p_649, V i_650, V _a647, V _a648, V[] _rest644) => {
double d_652 = 0;
d_652 = (((ToNum(GetC(p_649, "x", ref _ic[173])) - cx_639) * (ToNum(GetC(p_649, "x", ref _ic[174])) - cx_639)) + ((ToNum(GetC(p_649, "z", ref _ic[175])) - cz_640) * (ToNum(GetC(p_649, "z", ref _ic[176])) - cz_640)));
if ((d_652 < bd_642)) {
bd_642 = d_652;
k_641 = i_650;
}
return default;
}, 2, "", true));
return k_641;
return default;
}, 1, "", true);
ov_630 = Fn((V _arrowThis661, int _argc653, V P_659, V Q_660, V _a657, V _a658, V[] _rest654) => {
return ((((LtN(GetIdx(P_659, 0D), (ToNum(GetIdx(Q_660, 1D)) - 1D)) && LtN(GetIdx(Q_660, 0D), (ToNum(GetIdx(P_659, 1D)) - 1D))) && LtN(GetIdx(P_659, 2D), (ToNum(GetIdx(Q_660, 3D)) - 1D))) && LtN(GetIdx(Q_660, 2D), (ToNum(GetIdx(P_659, 3D)) - 1D))) ? V.True : V.False);
}, 2, "", true);
InvokeC(list_346, "forEach", ref _ic[190], Fn((V _arrowThis669, int _argc662, V e_668, V _a665, V _a666, V _a667, V[] _rest663) => {
V k_670 = default;
if (Truthy(GetC(GetC(e_668, "S", ref _ic[178]), "part", ref _ic[179]))) {
return default;
}
if (Truthy(Call(inFr_342, V.Undef, GetC(e_668, "L", ref _ic[180])))) {
Set(e_668, "nk", Call(near_629, V.Undef, GetC(e_668, "L", ref _ic[181])));
InvokeC(FR_353, "add", ref _ic[182], e_668);
return default;
}
if (!(Truthy(GetC(FR_353, "size", ref _ic[183])))) {
return default;
}
k_670 = Call(near_629, V.Undef, GetC(e_668, "L", ref _ic[184]));
{
foreach (V _k671 in new JsIter(FR_353)) {
V f_672 = default;
f_672 = _k671;
if (Truthy(((GetC(f_672, "cl", ref _ic[185]) is var _t673 && Truthy(_t673) ? _t673 : (!SEq(GetC(f_672, "nk", ref _ic[186]), k_670) ? V.True : V.False)) is var _t674 && !Truthy(_t674) ? _t674 : Call(ov_630, V.Undef, GetC(e_668, "sb", ref _ic[187]), GetC(f_672, "sb", ref _ic[188]))))) {
Set(e_668, "nk", k_670);
Set(e_668, "cl", ((V)(1D)));
InvokeC(FR_353, "add", ref _ic[189], e_668);
return default;
}
}
}
return default;
}, 1, "", true));
}
if (Truthy(GetC(KID_343, "size", ref _ic[191]))) {
V ex_675 = default;
V add_676 = default;
ex_675 = Arr();
add_676 = Fn((V _arrowThis684, int _argc677, V e_683, V _a680, V _a681, V _a682, V[] _rest678) => {
InvokeC(ex_675, "push", ref _ic[192], e_683);
InvokeC((InvokeC(KID_343, "get", ref _ic[197], GetC(e_683, "S", ref _ic[196])) is var _t693 && Truthy(_t693) ? _t693 : Arr()), "forEach", ref _ic[198], Fn((V _arrowThis692, int _argc685, V S_691, V _a688, V _a689, V _a690, V[] _rest686) => {
return Call(add_676, V.Undef, NewObj(4).Put("S", S_691).Put("pts", InvokeC(GetC(S_691, "pts", ref _ic[193]), "map", ref _ic[194], R_334)).Put("dep", GetC(e_683, "dep", ref _ic[195])).Put("pe", e_683).V);
}, 1, "", true));
return default;
}, 1, "", true);
InvokeC(list_346, "forEach", ref _ic[199], add_676);
Set(list_346, "length", ((V)(0D)));
InvokeC(ex_675, "forEach", ref _ic[201], Fn((V _arrowThis701, int _argc694, V e_700, V _a697, V _a698, V _a699, V[] _rest695) => {
return InvokeC(list_346, "push", ref _ic[200], e_700);
}, 1, "", true));
}
InvokeC(list_346, "forEach", ref _ic[273], Fn((V _arrowThis709, int _argc702, V E_708, V _a705, V _a706, V _a707, V[] _rest703) => {
V S_710 = default;
V pts_711 = default;
V dep_712 = default;
V vis_713 = default;
V L_714 = default;
V oc_715 = default;
double ow_716 = 0;
V op_717 = default;
{ V _t718 = E_708;
if (_t718.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t718));
{ V _t719 = Get(_t718, "S");
S_710 = _t719; }
{ V _t720 = Get(_t718, "pts");
pts_711 = _t720; }
{ V _t721 = Get(_t718, "dep");
dep_712 = _t721; } }
Set(E_708, "lay", (Truthy(GetC(E_708, "pe", ref _ic[210])) ? (GetC(GetC(E_708, "pe", ref _ic[202]), "lay", ref _ic[203]) is var _t722 && Truthy(_t722) ? _t722 : GetC(@out_347, "back", ref _ic[204])) : (Truthy(GetC(S_710, "part", ref _ic[209])) ? GetC(@out_347, "part", ref _ic[205]) : (Truthy((((!sd_338.IsNullish && Gt(dep_712, Add(sd_338, ((V)(4D))))) ? V.True : V.False) is var _t723 && Truthy(_t723) ? _t723 : InvokeC(FR_353, "has", ref _ic[208], E_708))) ? GetC(@out_347, "front", ref _ic[206]) : GetC(@out_347, "back", ref _ic[207])))));
if (Truthy((GetC(E_708, "pe", ref _ic[211]) is var _t724 && !Truthy(_t724) ? _t724 : GetC(S_710, "fn", ref _ic[212])))) {
Tup n_725 = default;
n_725 = CallT(Rn_332, V.Undef, GetC(S_710, "fn", ref _ic[213]));
if ((((ToNum(n_725.Get(1)) * SA_9) + (ToNum(n_725.Get(2)) * CA_10)) <= 0.05)) {
return default;
}
}
vis_713 = Arr();
InvokeC(GetC(S_710, "faces", ref _ic[220]), "forEach", ref _ic[221], Fn((V _arrowThis733, int _argc726, V F_732, V _a729, V _a730, V _a731, V[] _rest727) => {
V n_734 = default;
double dv_735 = 0;
n_734 = Call(Rn_332, V.Undef, GetC(F_732, "n", ref _ic[214]));
dv_735 = ((ToNum(GetIdx(n_734, 1D)) * SA_9) + (ToNum(GetIdx(n_734, 2D)) * CA_10));
if ((dv_735 <= 0.02)) {
return default;
}
InvokeC(vis_713, "push", ref _ic[219], NewObj(4).Put("P2", InvokeC(GetC(F_732, "q", ref _ic[215]), "map", ref _ic[216], FnTup((V _arrowThis743, int _argc736, V p_742, V _a739, V _a740, V _a741, V[] _rest737) => {
return CallT(pr_335, V.Undef, Call(R_334, V.Undef, p_742));
}, 1, "", true))).Put("n", n_734).Put("cap", GetC(F_732, "cap", ref _ic[217])).Put("k", ((V)((Truthy(GetC(S_710, "emit", ref _ic[218])) ? 1D : ((0.62 + (0.42 * Max(0D, ToNum(Call(dot_26, V.Undef, n_734, LT_12))))) + (0.05 * dv_735)))))).V);
return default;
}, 1, "", true));
if (!(Truthy(GetC(vis_713, "length", ref _ic[222])))) {
return default;
}
L_714 = GetC(E_708, "lay", ref _ic[223]);
oc_715 = (Truthy(GetC(S_710, "noOut", ref _ic[225])) ? ((V)("none")) : Call(shade_24, V.Undef, GetC(S_710, "col", ref _ic[224]), ((V)(0.58))));
ow_716 = (Truthy(GetC(S_710, "noOut", ref _ic[226])) ? 0D : 1.15);
op_717 = (GetC(S_710, "op", ref _ic[227]) is var _t744 && !_t744.IsNullish ? _t744 : ((V)(1D)));
if (Truthy(GetC(S_710, "cv", ref _ic[228]))) {
V H_745 = default;
V HP_746 = default;
V m_747 = default;
V bx0_748 = default;
V bx1_749 = default;
V by0_750 = default;
V by1_751 = default;
double bw_752 = 0;
double bh_753 = 0;
V big_754 = default;
H_745 = Call(hull_30, V.Undef, InvokeC(pts_711, "map", ref _ic[229], pr_335));
Call(grow_352, V.Undef, H_745);
HP_746 = Call(pathOf_27, V.Undef, H_745);
m_747 = Call(matOf_60, V.Undef, S_710);
bx0_748 = ((V)(1000000000D));
bx1_749 = ((V)((-1000000000D)));
by0_750 = ((V)(1000000000D));
by1_751 = ((V)((-1000000000D)));
InvokeC(H_745, "forEach", ref _ic[230], Fn((V _arrowThis762, int _argc755, V p_761, V _a758, V _a759, V _a760, V[] _rest756) => {
if (Lt(GetIdx(p_761, 0D), bx0_748)) {
bx0_748 = GetIdx(p_761, 0D);
}
if (Gt(GetIdx(p_761, 0D), bx1_749)) {
bx1_749 = GetIdx(p_761, 0D);
}
if (Lt(GetIdx(p_761, 1D), by0_750)) {
by0_750 = GetIdx(p_761, 1D);
}
if (Gt(GetIdx(p_761, 1D), by1_751)) {
by1_751 = GetIdx(p_761, 1D);
}
return default;
}, 1, "", true));
bw_752 = (ToNum(bx1_749) - ToNum(bx0_748));
bh_753 = (ToNum(by1_751) - ToNum(by0_750));
big_754 = ((((bw_752 > 5D) && (bh_753 > 5D)) && GtN(op_717, 0.5)) ? V.True : V.False);
if (Truthy(GetC(S_710, "emit", ref _ic[231]))) {
InvokeC(L_714, "push", ref _ic[233], NewObj(5).Put("d", HP_746).Put("f", Call(shade_24, V.Undef, GetC(S_710, "col", ref _ic[232]), ((V)(1.04)))).Put("s", oc_715).Put("w", ((V)(ow_716))).Put("o", op_717).V);
if (Truthy((big_754 is var _t763 && !Truthy(_t763) ? _t763 : (!(Truthy(GetC(S_710, "noOut", ref _ic[234]))) ? V.True : V.False)))) {
InvokeC(L_714, "push", ref _ic[235], NewObj(5).Put("d", HP_746).Put("f", ((V)("url(#mVol) none"))).Put("s", ((V)("none"))).Put("w", ((V)(0D))).Put("o", ((V)(0.35))).V);
}
} else {
if (Truthy((GetC(S_710, "shine", ref _ic[236]) is var _t764 && Truthy(_t764) ? _t764 : GetC(S_710, "org", ref _ic[237])))) {
InvokeC(L_714, "push", ref _ic[239], NewObj(5).Put("d", HP_746).Put("f", Call(gref_57, V.Undef, ((V)("R")), GetC(S_710, "col", ref _ic[238]), gs_336)).Put("s", oc_715).Put("w", ((V)(ow_716))).Put("o", op_717).V);
if (Truthy(big_754)) {
InvokeC(L_714, "push", ref _ic[240], NewObj(5).Put("d", HP_746).Put("f", ((V)("url(#mVol) none"))).Put("s", ((V)("none"))).Put("w", ((V)(0D))).Put("o", ((V)(0.6))).V);
}
if (!(Truthy(GetC(S_710, "noOut", ref _ic[241])))) {
Call(hi_337, V.Undef, H_745, L_714, ((V)(0.9)));
}
} else {
V tp_765 = default;
V T_766 = default;
InvokeC(L_714, "push", ref _ic[243], NewObj(5).Put("d", HP_746).Put("f", Call(gref_57, V.Undef, ((V)("S")), GetC(S_710, "col", ref _ic[242]), gs_336)).Put("s", oc_715).Put("w", ((V)(ow_716))).Put("o", op_717).V);
tp_765 = Arr();
InvokeC(vis_713, "forEach", ref _ic[248], Fn((V _arrowThis774, int _argc767, V F_773, V _a770, V _a771, V _a772, V[] _rest768) => {
if (GtN(GetIdx(GetC(F_773, "n", ref _ic[244]), 1D), 0.42)) {
InvokeC(GetC(F_773, "P2", ref _ic[246]), "forEach", ref _ic[247], Fn((V _arrowThis782, int _argc775, V p_781, V _a778, V _a779, V _a780, V[] _rest776) => {
return InvokeC(tp_765, "push", ref _ic[245], p_781);
}, 1, "", true));
}
return default;
}, 1, "", true));
T_766 = V.Null;
if (GeN(GetC(tp_765, "length", ref _ic[249]), 3D)) {
T_766 = Call(hull_30, V.Undef, tp_765);
InvokeC(L_714, "push", ref _ic[251], NewObj(5).Put("d", Call(pathOf_27, V.Undef, T_766)).Put("f", Call(gref_57, V.Undef, ((V)("T")), GetC(S_710, "col", ref _ic[250]), gs_336)).Put("s", ((V)("none"))).Put("w", ((V)(0D))).Put("o", op_717).V);
}
if (Truthy(big_754)) {
if (Truthy((GetK(TEX_61, m_747) is var _t783 && !Truthy(_t783) ? _t783 : (((bw_752 * bh_753) > 120D) ? V.True : V.False)))) {
InvokeC(L_714, "push", ref _ic[252], NewObj(5).Put("d", HP_746).Put("f", GetK(TEX_61, m_747)).Put("s", ((V)("none"))).Put("w", ((V)(0D))).Put("o", ((V)(1D))).V);
}
InvokeC(L_714, "push", ref _ic[253], NewObj(5).Put("d", HP_746).Put("f", ((V)("url(#mVol) none"))).Put("s", ((V)("none"))).Put("w", ((V)(0D))).Put("o", ((V)((SEqS(m_747, "cer") ? 0.65 : 1D)))).V);
}
if (Truthy(GetC(S_710, "soft", ref _ic[254]))) {
Call(hi_337, V.Undef, (T_766 is var _t784 && Truthy(_t784) ? _t784 : H_745), L_714, ((V)((Truthy(T_766) ? 0.75 : 0.6))));
} else {
if ((SEqS(m_747, "metal") || SEqS(m_747, "cer"))) {
Call(hi_337, V.Undef, (T_766 is var _t785 && Truthy(_t785) ? _t785 : H_745), L_714, ((V)(0.5)));
}
}
}
}
} else {
InvokeC(vis_713, "forEach", ref _ic[260], Fn((V _arrowThis793, int _argc786, V F_792, V _a789, V _a790, V _a791, V[] _rest787) => {
V fc_794 = default;
Call(grow_352, V.Undef, GetC(F_792, "P2", ref _ic[255]));
fc_794 = Call(shade_24, V.Undef, GetC(S_710, "col", ref _ic[256]), GetC(F_792, "k", ref _ic[257]));
InvokeC(L_714, "push", ref _ic[259], NewObj(5).Put("d", Call(pathOf_27, V.Undef, GetC(F_792, "P2", ref _ic[258]))).Put("f", fc_794).Put("s", fc_794).Put("w", ((V)(0.8))).Put("o", op_717).V);
return default;
}, 1, "", true));
}
if (Truthy(GetC(S_710, "tex", ref _ic[261]))) {
V HH_795 = default;
HH_795 = V.Null;
if (Truthy(GetC(S_710, "texTop", ref _ic[262]))) {
V tq_796 = default;
tq_796 = Arr();
InvokeC(vis_713, "forEach", ref _ic[267], Fn((V _arrowThis804, int _argc797, V F_803, V _a800, V _a801, V _a802, V[] _rest798) => {
if (GtN(GetIdx(GetC(F_803, "n", ref _ic[263]), 1D), 0.42)) {
InvokeC(GetC(F_803, "P2", ref _ic[265]), "forEach", ref _ic[266], Fn((V _arrowThis812, int _argc805, V p_811, V _a808, V _a809, V _a810, V[] _rest806) => {
return InvokeC(tq_796, "push", ref _ic[264], p_811);
}, 1, "", true));
}
return default;
}, 1, "", true));
if (GeN(GetC(tq_796, "length", ref _ic[268]), 3D)) {
HH_795 = Call(hull_30, V.Undef, tq_796);
}
} else {
HH_795 = Call(hull_30, V.Undef, InvokeC(pts_711, "map", ref _ic[269], pr_335));
}
if (Truthy(HH_795)) {
InvokeC(L_714, "push", ref _ic[272], NewObj(5).Put("d", Call(pathOf_27, V.Undef, HH_795)).Put("f", GetC(S_710, "tex", ref _ic[270])).Put("s", ((V)("none"))).Put("w", ((V)(0D))).Put("o", (GetC(S_710, "texO", ref _ic[271]) is var _t813 && !_t813.IsNullish ? _t813 : ((V)(1D)))).V);
}
}
return default;
}, 1, "", true));
fpR_354 = Fn((V _arrowThis821, int _argc814, V k_820, V _a817, V _a818, V _a819, V[] _rest815) => {
return InvokeC(Call(ring_31, V.Undef, NewObj(5).Put("sh", ((V)((Truthy(GetC(D_326, "round", ref _ic[274])) ? "el" : "rr")))).Put("a", ((V)(((ToNum(GetC(D_326, "w", ref _ic[275])) / 2D) * ToNum(k_820))))).Put("b", ((V)(((ToNum(GetC(D_326, "d", ref _ic[276])) / 2D) * ToNum(k_820))))).Put("r", ((V)((Min(ToNum(GetC(D_326, "w", ref _ic[277])), ToNum(GetC(D_326, "d", ref _ic[278]))) * 0.22)))).Put("n", ((V)(20D))).V, ((V)(0D)), ((V)(1D))), "map", ref _ic[279], FnTup((V _arrowThis833, int _argc822, V _a824, V _a825, V _a826, V _a827, V[] _rest823) => {
V u_830 = default;
V v_832 = default;
{ V _t828 = ListOf(_a824);
{ V _t829 = GetIdx(_t828, 0D);
u_830 = _t829; }
{ V _t831 = GetIdx(_t828, 1D);
v_832 = _t831; }
}
return CallT(pr_335, V.Undef, Call(Rf_333, V.Undef, Arr(u_830, ((V)(0D)), v_832)));
}, 1, "", true));
}, 1, "", true);
shP_355 = Call(hull_30, V.Undef, Call(fpR_354, V.Undef, ((V)(1.04))));
ftP_356 = Call(hull_30, V.Undef, Call(fpR_354, V.Undef, ((V)(1.14))));
ctP_357 = Call(hull_30, V.Undef, Call(fpR_354, V.Undef, ((V)(0.9))));
Call(grow_352, V.Undef, ftP_356);
face_358 = V.Null;
if (Truthy(GetC(D_326, "face", ref _ic[280]))) {
Tup q_834 = default;
double k_835 = 0;
q_834 = CallT(pr_335, V.Undef, Call(R_334, V.Undef, Arr(((V)(0D)), GetC(GetC(D_326, "face", ref _ic[281]), "y", ref _ic[282]), GetC(GetC(D_326, "face", ref _ic[283]), "z", ref _ic[284]))));
k_835 = (FS_55 * ToNum(Z_331));
face_358 = NewObj(7).Put("x", ((V)(H836(ToNum(q_834.Get(0)))))).Put("y", ((V)(H836(ToNum(q_834.Get(1)))))).Put("a", ((V)((c_329 * k_835)))).Put("b", ((V)((((-s_330) * SA_9) * k_835)))).Put("d", ((V)((CA_10 * k_835)))).Put("w", GetC(GetC(D_326, "face", ref _ic[285]), "w", ref _ic[286])).Put("h", GetC(GetC(D_326, "face", ref _ic[287]), "h", ref _ic[288])).V;
}
glow_359 = V.Null;
G_360 = (GetC(D_326, "glow", ref _ic[289]) is var _t839 && !Truthy(_t839) ? _t839 : InvokeC(D_326, "glow", ref _ic[290], (v_323 is var _t838 && Truthy(_t838) ? _t838 : ((V)("")))));
if (Truthy(G_360)) {
Tup q_840 = default;
double gr_841 = 0;
q_840 = CallT(pr_335, V.Undef, Call(R_334, V.Undef, Arr(((V)(0D)), GetC(G_360, "y", ref _ic[291]), ((V)(0D)))));
gr_841 = (ToNum(GetC(G_360, "r", ref _ic[292])) * ToNum(Z_331));
glow_359 = NewObj(2).Put("d", Call(circ_28, V.Undef, q_840.Get(0), q_840.Get(1), ((V)(gr_841)))).Put("f", (GetC(G_360, "c", ref _ic[293]) is var _t842 && Truthy(_t842) ? _t842 : ((V)("url(#gWarm)")))).V;
Call(grow_352, V.Undef, Arr(Arr(((V)((ToNum(q_840.Get(0)) - gr_841))), ((V)((ToNum(q_840.Get(1)) - gr_841)))), Arr(Add(q_840.Get(0), ((V)(gr_841))), Add(q_840.Get(1), ((V)(gr_841))))));
}
pv_361 = (Truthy(GetC(D_326, "pivot", ref _ic[295])) ? Call(pr_335, V.Undef, Call(R_334, V.Undef, GetC(D_326, "pivot", ref _ic[294]))) : Arr(((V)(0D)), ((V)(0D))));
screen_362 = V.Null;
{
V SC_843 = default;
Tup nf_844 = default;
SC_843 = InvokeC(sol_327, "find", ref _ic[297], Fn((V _arrowThis852, int _argc845, V S_851, V _a848, V _a849, V _a850, V[] _rest846) => {
return GetC(S_851, "scr", ref _ic[296]);
}, 1, "", true));
nf_844 = CallT(Rn_332, V.Undef, Arr(((V)(0D)), ((V)(0D)), ((V)(1D))));
if (Truthy((SC_843 is var _t853 && !Truthy(_t853) ? _t853 : ((((ToNum(nf_844.Get(1)) * SA_9) + (ToNum(nf_844.Get(2)) * CA_10)) > 0.05) ? V.True : V.False)))) {
double a_854 = 0;
double b_855 = 0;
double lo_856 = 0;
double hi2_857 = 0;
double zf_858 = 0;
Tup TL_859 = default;
Tup TR_860 = default;
Tup BL_861 = default;
double W_862 = 0;
double H_863 = 0;
a_854 = 1000000000D;
b_855 = (-1000000000D);
lo_856 = 1000000000D;
hi2_857 = (-1000000000D);
zf_858 = (-1000000000D);
InvokeC(GetC(SC_843, "pts", ref _ic[298]), "forEach", ref _ic[299], Fn((V _arrowThis871, int _argc864, V p_870, V _a867, V _a868, V _a869, V[] _rest865) => {
a_854 = Min(a_854, ToNum(GetIdx(p_870, 0D)));
b_855 = Max(b_855, ToNum(GetIdx(p_870, 0D)));
lo_856 = Min(lo_856, ToNum(GetIdx(p_870, 1D)));
hi2_857 = Max(hi2_857, ToNum(GetIdx(p_870, 1D)));
zf_858 = Max(zf_858, ToNum(GetIdx(p_870, 2D)));
return default;
}, 1, "", true));
TL_859 = CallT(pr_335, V.Undef, Call(R_334, V.Undef, Arr(((V)(a_854)), ((V)(hi2_857)), ((V)(zf_858)))));
TR_860 = CallT(pr_335, V.Undef, Call(R_334, V.Undef, Arr(((V)(b_855)), ((V)(hi2_857)), ((V)(zf_858)))));
BL_861 = CallT(pr_335, V.Undef, Call(R_334, V.Undef, Arr(((V)(a_854)), ((V)(lo_856)), ((V)(zf_858)))));
W_862 = (b_855 - a_854);
H_863 = (hi2_857 - lo_856);
if (((W_862 > 1D) && (H_863 > 1D))) {
screen_362 = NewObj(4).Put("w", ((V)(H836(W_862)))).Put("h", ((V)(H836(H_863)))).Put("r", ((V)(H836(Min(ToNum(GetC(GetC(SC_843, "scr", ref _ic[300]), "r", ref _ic[301])), (W_862 / 2D), (H_863 / 2D)))))).Put("m", ((V)(JsStrBuf.Begin().S("matrix(").V(InvokeC(InvokeC(Arr(((V)(((ToNum(TR_860.Get(0)) - ToNum(TL_859.Get(0))) / W_862))), ((V)(((ToNum(TR_860.Get(1)) - ToNum(TL_859.Get(1))) / W_862))), ((V)(((ToNum(BL_861.Get(0)) - ToNum(TL_859.Get(0))) / H_863))), ((V)(((ToNum(BL_861.Get(1)) - ToNum(TL_859.Get(1))) / H_863))), TL_859.Get(0), TL_859.Get(1)), "map", ref _ic[303], Fn((V _arrowThis879, int _argc872, V q_878, V _a875, V _a876, V _a877, V[] _rest873) => {
return InvokeC(q_878, "toFixed", ref _ic[302], ((V)(4D)));
}, 1, "", true)), "join", ref _ic[304], ((V)(" ")))).S(")").End()))).V;
}
}
}
x0_348 = ((V)((ToNum(x0_348) - 6D)));
y0_349 = ((V)((ToNum(y0_349) - 6D)));
x1_350 = Add(x1_350, ((V)(6D)));
y1_351 = Add(y1_351, ((V)(6D)));
res_363 = NewObj(14).Put("nf", ((V)(nf_345))).Put("gids", new ArrBuilder().Spread(gs_336).V).Put("back", GetC(@out_347, "back", ref _ic[305])).Put("part", GetC(@out_347, "part", ref _ic[306])).Put("front", GetC(@out_347, "front", ref _ic[307])).Put("glow", glow_359).Put("shadow", Call(pathOf_27, V.Undef, shP_355)).Put("contact", Call(pathOf_27, V.Undef, ctP_357)).Put("foot", Call(pathOf_27, V.Undef, ftP_356)).Put("pv", pv_361).Put("face", face_358).Put("screen", screen_362).Put("bb", NewObj(4).Put("x", ((V)(H836(ToNum(x0_348))))).Put("y", ((V)(H836(ToNum(y0_349))))).Put("w", ((V)(H836((ToNum(x1_350) - ToNum(x0_348)))))).Put("h", ((V)(H836((ToNum(y1_351) - ToNum(y0_349)))))).V).Put("vb", ((V)(JsStrBuf.Begin().N(H836(ToNum(x0_348))).S(" ").N(H836(ToNum(y0_349))).S(" ").N(H836((ToNum(x1_350) - ToNum(x0_348)))).S(" ").N(H836((ToNum(y1_351) - ToNum(y0_349)))).End()))).V;
InvokeC(CACHE_64, "set", ref _ic[308], key_324, res_363);
return res_363;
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
RM_16 = NewObj(2).Put("s", ((V)(1D))).Put("e", V.Null).V;
SK_17 = 0.7;
sAt_18 = Fn((V _arrowThis887, int _argc880, V y_886, V _a883, V _a884, V _a885, V[] _rest881) => {
return ((V)((((0.6 + ((0.24 * (ToNum(y_886) - 128D)) / 228D)) * SK_17) * ToNum(GetC(RM_16, "s", ref _ic[309])))));
}, 1, "", true);
edge0_19 = Fn((V _arrowThis895, int _argc888, V y_894, V _a891, V _a892, V _a893, V[] _rest889) => {
return ((V)((LtN(y_894, 262D) ? (100D - (((ToNum(y_894) - 100D) * 100D) / 162D)) : 0D)));
}, 1, "", true);
edge_20 = Fn((V _arrowThis903, int _argc896, V y_902, V _a899, V _a900, V _a901, V[] _rest897) => {
return (Truthy(GetC(RM_16, "e", ref _ic[311])) ? InvokeC(RM_16, "e", ref _ic[310], y_902) : ((V)(H904(ToNum(y_902)))));
}, 1, "", true);
f1_21 = Fn((V _arrowThis911, int _argc905, V v_837, V _a908, V _a909, V _a910, V[] _rest906) => {
return ((V)((Round((ToNum(v_837) * 10D)) / 10D)));
}, 1, "", true);
hx_22 = FnTup((V _arrowThis919, int _argc912, V h_918, V _a915, V _a916, V _a917, V[] _rest913) => {
double n_920 = 0;
h_918 = InvokeC(h_918, "replace", ref _ic[312], ((V)("#")), ((V)("")));
if (SEqN(GetC(h_918, "length", ref _ic[313]), 3D)) {
h_918 = InvokeC(InvokeC(InvokeC(h_918, "split", ref _ic[314], ((V)(""))), "map", ref _ic[315], Fn((V _arrowThis928, int _argc921, V c_927, V _a924, V _a925, V _a926, V[] _rest922) => {
return Add(c_927, c_927);
}, 1, "", true)), "join", ref _ic[316], ((V)("")));
}
n_920 = ParseInt(h_918, ((V)(16D)));
return new Tup(((V)(((double)(ToInt32(((double)(ToInt32(n_920) >> (int)(ToUint32(16D) & 31)))) & ToInt32(255D))))), ((V)(((double)(ToInt32(((double)(ToInt32(n_920) >> (int)(ToUint32(8D) & 31)))) & ToInt32(255D))))), ((V)(((double)(ToInt32(n_920) & ToInt32(255D))))));
return default;
}, 1, "", true);
th_23 = Fn((V _arrowThis936, int _argc929, V c_935, V _a932, V _a933, V _a934, V[] _rest930) => {
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(c_935, "map", ref _ic[319], Fn((V _arrowThis944, int _argc937, V v_943, V _a940, V _a941, V _a942, V[] _rest938) => {
return InvokeC(InvokeC(((V)(Max(0D, Min(255D, Round(ToNum(v_943)))))), "toString", ref _ic[317], ((V)(16D))), "padStart", ref _ic[318], ((V)(2D)), ((V)("0")));
}, 1, "", true)), "join", ref _ic[320], ((V)("")))).End()));
}, 1, "", true);
shade_24 = Fn((V _arrowThis953, int _argc945, V h_951, V k_952, V _a949, V _a950, V[] _rest946) => {
V c_954 = default;
c_954 = Call(hx_22, V.Undef, h_951);
return Call(th_23, V.Undef, (LeN(k_952, 1D) ? InvokeC(c_954, "map", ref _ic[321], Fn((V _arrowThis962, int _argc955, V v_961, V _a958, V _a959, V _a960, V[] _rest956) => {
return ((V)((ToNum(v_961) * ToNum(k_952))));
}, 1, "", true)) : InvokeC(c_954, "map", ref _ic[322], Fn((V _arrowThis970, int _argc963, V v_969, V _a966, V _a967, V _a968, V[] _rest964) => {
return Add(v_969, ((V)(((255D - ToNum(v_969)) * (ToNum(k_952) - 1D)))));
}, 1, "", true))));
return default;
}, 2, "", true);
mix_25 = Fn((V _arrowThis980, int _argc971, V a_977, V b_978, V t_979, V _a976, V[] _rest972) => {
V x_981 = default;
V y_982 = default;
x_981 = Call(hx_22, V.Undef, a_977);
y_982 = Call(hx_22, V.Undef, b_978);
return Call(th_23, V.Undef, InvokeC(x_981, "map", ref _ic[323], Fn((V _arrowThis991, int _argc983, V v_989, V i_990, V _a987, V _a988, V[] _rest984) => {
return Add(v_989, ((V)(((ToNum(GetK(y_982, i_990)) - ToNum(v_989)) * ToNum(t_979)))));
}, 2, "", true)));
return default;
}, 3, "", true);
dot_26 = Fn((V _arrowThis1000, int _argc992, V a_998, V b_999, V _a996, V _a997, V[] _rest993) => {
return ((V)((((ToNum(GetIdx(a_998, 0D)) * ToNum(GetIdx(b_999, 0D))) + (ToNum(GetIdx(a_998, 1D)) * ToNum(GetIdx(b_999, 1D)))) + (ToNum(GetIdx(a_998, 2D)) * ToNum(GetIdx(b_999, 2D))))));
}, 2, "", true);
pathOf_27 = Fn((V _arrowThis1008, int _argc1001, V P_1007, V _a1004, V _a1005, V _a1006, V[] _rest1002) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(P_1007, "map", ref _ic[324], Fn((V _arrowThis1016, int _argc1009, V p_1015, V _a1012, V _a1013, V _a1014, V[] _rest1010) => {
return ((V)(JsStrBuf.Begin().N(H836(ToNum(GetIdx(p_1015, 0D)))).S(" ").N(H836(ToNum(GetIdx(p_1015, 1D)))).End()));
}, 1, "", true)), "join", ref _ic[325], ((V)("L")))).S("Z").End()));
}, 1, "", true);
circ_28 = Fn((V _arrowThis1026, int _argc1017, V cx_1023, V cy_1024, V r_1025, V _a1022, V[] _rest1018) => {
return ((V)(JsStrBuf.Begin().S("M").N(H836((ToNum(cx_1023) - ToNum(r_1025)))).S(" ").N(H836(ToNum(cy_1024))).S("a").V(r_1025).S(" ").V(r_1025).S(" 0 1 0 ").N((2D * ToNum(r_1025))).S(" 0a").V(r_1025).S(" ").V(r_1025).S(" 0 1 0 ").N(((-2D) * ToNum(r_1025))).S(" 0Z").End()));
}, 3, "", true);
ell_29 = Fn((V _arrowThis1037, int _argc1027, V cx_1033, V cy_1034, V rx_1035, V ry_1036, V[] _rest1028) => {
return ((V)(JsStrBuf.Begin().S("M").N(H836((ToNum(cx_1033) - ToNum(rx_1035)))).S(" ").N(H836(ToNum(cy_1034))).S("a").N(H836(ToNum(rx_1035))).S(" ").N(H836(ToNum(ry_1036))).S(" 0 1 0 ").N(H836((2D * ToNum(rx_1035)))).S(" 0a").N(H836(ToNum(rx_1035))).S(" ").N(H836(ToNum(ry_1036))).S(" 0 1 0 ").N(H836(((-2D) * ToNum(rx_1035)))).S(" 0Z").End()));
}, 4, "", true);
area2_33 = Fn((V _arrowThis1045, int _argc1038, V p_1044, V _a1041, V _a1042, V _a1043, V[] _rest1039) => {
double s_1046 = 0;
s_1046 = 0D;
{
double i_1047 = 0;
i_1047 = 0D;
while (true) {
if (!(Lt(((V)(i_1047)), GetC(p_1044, "length", ref _ic[326])))) break;
double j_1049 = 0;
j_1049 = ((i_1047 + 1D) % ToNum(GetC(p_1044, "length", ref _ic[327])));
s_1046 = (s_1046 + ((ToNum(GetIdx(GetIdx(p_1044, i_1047), 0D)) * ToNum(GetIdx(GetIdx(p_1044, j_1049), 1D))) - (ToNum(GetIdx(GetIdx(p_1044, j_1049), 0D)) * ToNum(GetIdx(GetIdx(p_1044, i_1047), 1D)))));
i_1047++;
}
}
return ((V)(System.Math.Abs(s_1046)));
return default;
}, 1, "", true);
box_35 = Fn((V _arrowThis1065, int _argc1050, V x_1056, V y_1057, V z_1058, V w_1059, V[] _rest1051) => {
V h_1060 = default;
V d_1061 = default;
V col_1062 = default;
V o_1064 = default;
h_1060 = (_argc1050 > 4 ? _rest1051[0] : V.Undef);
d_1061 = (_argc1050 > 5 ? _rest1051[1] : V.Undef);
col_1062 = (_argc1050 > 6 ? _rest1051[2] : V.Undef);
{ V _t1063 = (_argc1050 > 7 ? _rest1051[3] : V.Undef); if (_t1063.IsUndef) _t1063 = NewObj(0).V;
o_1064 = _t1063; }
return Call(solid_34, V.Undef, Object_assign(NewObj(8).Put("ax", ((V)("y"))).Put("sh", ((V)("rr"))).Put("c", Arr(x_1056, z_1058)).Put("a", ((V)((ToNum(w_1059) / 2D)))).Put("b", ((V)((ToNum(d_1061) / 2D)))).Put("r", ((V)(3D))).Put("rings", (Truthy(GetC(o_1064, "bev", ref _ic[330])) ? Arr(Arr(y_1057, ((V)(0D))), Arr(((V)((ToNum(Add(y_1057, h_1060)) - ToNum(GetC(o_1064, "bev", ref _ic[328]))))), ((V)(0D))), Arr(Add(y_1057, h_1060), GetC(o_1064, "bev", ref _ic[329]))) : Arr(Arr(y_1057, ((V)(0D))), Arr(Add(y_1057, h_1060), ((V)(0D)))))).Put("col", col_1062).V, o_1064));
}, 8, "", true);
cush_36 = Fn((V _arrowThis1081, int _argc1066, V x_1072, V y_1073, V z_1074, V w_1075, V[] _rest1067) => {
double e_1082 = 0;
V h_1076 = default;
V d_1077 = default;
V col_1078 = default;
V o_1080 = default;
h_1076 = (_argc1066 > 4 ? _rest1067[0] : V.Undef);
d_1077 = (_argc1066 > 5 ? _rest1067[1] : V.Undef);
col_1078 = (_argc1066 > 6 ? _rest1067[2] : V.Undef);
{ V _t1079 = (_argc1066 > 7 ? _rest1067[3] : V.Undef); if (_t1079.IsUndef) _t1079 = NewObj(0).V;
o_1080 = _t1079; }
e_1082 = Min(6D, (ToNum(h_1076) * 0.45));
return Call(solid_34, V.Undef, Object_assign(NewObj(9).Put("ax", ((V)("y"))).Put("sh", ((V)("rr"))).Put("c", Arr(x_1072, z_1074)).Put("a", ((V)((ToNum(w_1075) / 2D)))).Put("b", ((V)((ToNum(d_1077) / 2D)))).Put("r", ((V)(10D))).Put("rings", Arr(Arr(y_1073, ((V)(2.5))), Arr(Add(y_1073, ((V)(2.5))), ((V)(0D))), Arr(((V)((ToNum(Add(y_1073, h_1076)) - e_1082))), ((V)(0D))), Arr(Add(y_1073, h_1076), ((V)(e_1082))))).Put("col", col_1078).Put("soft", ((V)(1D))).V, o_1080));
return default;
}, 8, "", true);
cyl_37 = Fn((V _arrowThis1097, int _argc1083, V x_1089, V y_1090, V z_1091, V rx_1092, V[] _rest1084) => {
V h_1093 = default;
V col_1094 = default;
V o_1096 = default;
h_1093 = (_argc1083 > 4 ? _rest1084[0] : V.Undef);
col_1094 = (_argc1083 > 5 ? _rest1084[1] : V.Undef);
{ V _t1095 = (_argc1083 > 6 ? _rest1084[2] : V.Undef); if (_t1095.IsUndef) _t1095 = NewObj(0).V;
o_1096 = _t1095; }
return Call(solid_34, V.Undef, Object_assign(NewObj(8).Put("ax", ((V)("y"))).Put("sh", ((V)("el"))).Put("c", Arr(x_1089, z_1091)).Put("a", rx_1092).Put("b", (GetC(o_1096, "rz", ref _ic[331]) is var _t1098 && !_t1098.IsNullish ? _t1098 : rx_1092)).Put("n", ((V)(16D))).Put("rings", (Truthy(GetC(o_1096, "rg", ref _ic[335])) ? InvokeC(GetC(o_1096, "rg", ref _ic[332]), "map", ref _ic[333], FnTup((V _arrowThis1106, int _argc1099, V r_1105, V _a1102, V _a1103, V _a1104, V[] _rest1100) => {
return new Tup(Add(y_1090, GetIdx(r_1105, 0D)), (GetIdx(r_1105, 1D) is var _t1107 && Truthy(_t1107) ? _t1107 : ((V)(0D))), (GetIdx(r_1105, 2D) is var _t1108 && !_t1108.IsNullish ? _t1108 : ((V)(1D))));
}, 1, "", true)) : Arr(Arr(y_1090, ((V)(0D))), Arr(Add(y_1090, h_1093), (GetC(o_1096, "top", ref _ic[334]) is var _t1109 && Truthy(_t1109) ? _t1109 : ((V)(0D))))))).Put("col", col_1094).V, o_1096));
}, 7, "", true);
ball_38 = Fn((V _arrowThis1123, int _argc1110, V x_1116, V y_1117, V z_1118, V r_1119, V[] _rest1111) => {
V sx_1124 = default;
V sy_1125 = default;
V sz_1126 = default;
V K_1127 = default;
V rg_1128 = default;
V col_1120 = default;
V o_1122 = default;
col_1120 = (_argc1110 > 4 ? _rest1111[0] : V.Undef);
{ V _t1121 = (_argc1110 > 5 ? _rest1111[1] : V.Undef); if (_t1121.IsUndef) _t1121 = NewObj(0).V;
o_1122 = _t1121; }
sx_1124 = (GetC(o_1122, "sx", ref _ic[336]) is var _t1129 && Truthy(_t1129) ? _t1129 : ((V)(1D)));
sy_1125 = (GetC(o_1122, "sy", ref _ic[337]) is var _t1130 && Truthy(_t1130) ? _t1130 : ((V)(1D)));
sz_1126 = (GetC(o_1122, "sz", ref _ic[338]) is var _t1131 && Truthy(_t1131) ? _t1131 : ((V)(1D)));
K_1127 = (GetC(o_1122, "k", ref _ic[339]) is var _t1132 && Truthy(_t1132) ? _t1132 : ((V)(5D)));
rg_1128 = Arr();
{
double i_1133 = 0;
i_1133 = 0D;
while (true) {
if (!(Le(((V)(i_1133)), K_1127))) break;
double an_1135 = 0;
an_1135 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_1133) / ToNum(K_1127)));
InvokeC(rg_1128, "push", ref _ic[340], Arr(Add(y_1117, ((V)(((ToNum(r_1119) * ToNum(sy_1125)) * (1D + FdLibm.Sin(an_1135)))))), ((V)(0D)), ((V)(Max(0.04, FdLibm.Cos(an_1135))))));
i_1133++;
}
}
return Call(solid_34, V.Undef, Object_assign(NewObj(9).Put("ax", ((V)("y"))).Put("sh", ((V)("el"))).Put("c", Arr(x_1116, z_1118)).Put("a", ((V)((ToNum(r_1119) * ToNum(sx_1124))))).Put("b", ((V)((ToNum(r_1119) * ToNum(sz_1126))))).Put("n", ((V)(12D))).Put("rings", rg_1128).Put("col", col_1120).Put("shine", ((V)(1D))).V, o_1122));
return default;
}, 6, "", true);
slab_39 = Fn((V _arrowThis1151, int _argc1136, V x_1142, V y_1143, V z_1144, V w_1145, V[] _rest1137) => {
V h_1146 = default;
V d_1147 = default;
V col_1148 = default;
V o_1150 = default;
h_1146 = (_argc1136 > 4 ? _rest1137[0] : V.Undef);
d_1147 = (_argc1136 > 5 ? _rest1137[1] : V.Undef);
col_1148 = (_argc1136 > 6 ? _rest1137[2] : V.Undef);
{ V _t1149 = (_argc1136 > 7 ? _rest1137[3] : V.Undef); if (_t1149.IsUndef) _t1149 = NewObj(0).V;
o_1150 = _t1149; }
return Call(solid_34, V.Undef, Object_assign(NewObj(9).Put("ax", ((V)("z"))).Put("sh", ((V)("rr"))).Put("c", Arr(x_1142, Add(y_1143, ((V)((ToNum(h_1146) / 2D)))))).Put("a", ((V)((ToNum(w_1145) / 2D)))).Put("b", ((V)((ToNum(h_1146) / 2D)))).Put("r", ((V)(8D))).Put("rb", ((V)(0D))).Put("rings", (Truthy(GetC(o_1150, "soft", ref _ic[341])) ? Arr(Arr(((V)((ToNum(z_1144) - (ToNum(d_1147) / 2D)))), ((V)(2D))), Arr(((V)(((ToNum(z_1144) - (ToNum(d_1147) / 2D)) + 2D))), ((V)(0D))), Arr(((V)((ToNum(Add(z_1144, ((V)((ToNum(d_1147) / 2D))))) - 2D))), ((V)(0D))), Arr(Add(z_1144, ((V)((ToNum(d_1147) / 2D)))), ((V)(2D)))) : Arr(Arr(((V)((ToNum(z_1144) - (ToNum(d_1147) / 2D)))), ((V)(0D))), Arr(Add(z_1144, ((V)((ToNum(d_1147) / 2D)))), ((V)(0D)))))).Put("col", col_1148).V, o_1150));
}, 8, "", true);
slabX_40 = Fn((V _arrowThis1167, int _argc1152, V x_1158, V y_1159, V z_1160, V w_1161, V[] _rest1153) => {
V h_1162 = default;
V d_1163 = default;
V col_1164 = default;
V o_1166 = default;
h_1162 = (_argc1152 > 4 ? _rest1153[0] : V.Undef);
d_1163 = (_argc1152 > 5 ? _rest1153[1] : V.Undef);
col_1164 = (_argc1152 > 6 ? _rest1153[2] : V.Undef);
{ V _t1165 = (_argc1152 > 7 ? _rest1153[3] : V.Undef); if (_t1165.IsUndef) _t1165 = NewObj(0).V;
o_1166 = _t1165; }
return Call(solid_34, V.Undef, Object_assign(NewObj(8).Put("ax", ((V)("x"))).Put("sh", ((V)("rr"))).Put("c", Arr(z_1160, Add(y_1159, ((V)((ToNum(h_1162) / 2D)))))).Put("a", ((V)((ToNum(d_1163) / 2D)))).Put("b", ((V)((ToNum(h_1162) / 2D)))).Put("r", ((V)(3D))).Put("rings", Arr(Arr(((V)((ToNum(x_1158) - (ToNum(w_1161) / 2D)))), ((V)(0D))), Arr(Add(x_1158, ((V)((ToNum(w_1161) / 2D)))), ((V)(0D))))).Put("col", col_1164).V, o_1166));
}, 8, "", true);
arcW_41 = Fn((V _arrowThis1186, int _argc1168, V x_1174, V y_1175, V z_1176, V a_1177, V[] _rest1169) => {
V b_1178 = default;
V t_1179 = default;
V h_1180 = default;
V a0_1181 = default;
V a1_1182 = default;
V col_1183 = default;
V o_1185 = default;
b_1178 = (_argc1168 > 4 ? _rest1169[0] : V.Undef);
t_1179 = (_argc1168 > 5 ? _rest1169[1] : V.Undef);
h_1180 = (_argc1168 > 6 ? _rest1169[2] : V.Undef);
a0_1181 = (_argc1168 > 7 ? _rest1169[3] : V.Undef);
a1_1182 = (_argc1168 > 8 ? _rest1169[4] : V.Undef);
col_1183 = (_argc1168 > 9 ? _rest1169[5] : V.Undef);
{ V _t1184 = (_argc1168 > 10 ? _rest1169[6] : V.Undef); if (_t1184.IsUndef) _t1184 = NewObj(0).V;
o_1185 = _t1184; }
return Call(solid_34, V.Undef, Object_assign(NewObj(11).Put("ax", ((V)("y"))).Put("sh", ((V)("arc"))).Put("c", Arr(x_1174, z_1176)).Put("a", a_1177).Put("b", b_1178).Put("th", t_1179).Put("a0", a0_1181).Put("a1", a1_1182).Put("n", ((V)(5D))).Put("rings", Arr(Arr(y_1175, ((V)(0D))), Arr(Add(y_1175, h_1180), ((V)(0D))))).Put("col", col_1183).V, o_1185));
}, 11, "", true);
disc_42 = Fn((V _arrowThis1201, int _argc1187, V x_1193, V y_1194, V z_1195, V r_1196, V[] _rest1188) => {
V d_1197 = default;
V col_1198 = default;
V o_1200 = default;
d_1197 = (_argc1187 > 4 ? _rest1188[0] : V.Undef);
col_1198 = (_argc1187 > 5 ? _rest1188[1] : V.Undef);
{ V _t1199 = (_argc1187 > 6 ? _rest1188[2] : V.Undef); if (_t1199.IsUndef) _t1199 = NewObj(0).V;
o_1200 = _t1199; }
return Call(solid_34, V.Undef, Object_assign(NewObj(8).Put("ax", ((V)("z"))).Put("sh", ((V)("el"))).Put("c", Arr(x_1193, y_1194)).Put("a", r_1196).Put("b", r_1196).Put("n", ((V)(14D))).Put("rings", Arr(Arr(z_1195, ((V)(0D))), Arr(Add(z_1195, d_1197), (GetC(o_1200, "top", ref _ic[342]) is var _t1202 && Truthy(_t1202) ? _t1202 : ((V)(0D)))))).Put("col", col_1198).V, o_1200));
}, 7, "", true);
pillowY_43 = Fn((V _arrowThis1218, int _argc1203, V x_1209, V y_1210, V z_1211, V w_1212, V[] _rest1204) => {
V hh_1213 = default;
V d_1214 = default;
V col_1215 = default;
V o_1217 = default;
hh_1213 = (_argc1203 > 4 ? _rest1204[0] : V.Undef);
d_1214 = (_argc1203 > 5 ? _rest1204[1] : V.Undef);
col_1215 = (_argc1203 > 6 ? _rest1204[2] : V.Undef);
{ V _t1216 = (_argc1203 > 7 ? _rest1204[3] : V.Undef); if (_t1216.IsUndef) _t1216 = NewObj(0).V;
o_1217 = _t1216; }
return Call(solid_34, V.Undef, Object_assign(NewObj(9).Put("ax", ((V)("y"))).Put("sh", ((V)("rr"))).Put("c", Arr(x_1209, z_1211)).Put("a", ((V)((ToNum(w_1212) / 2D)))).Put("b", ((V)((ToNum(d_1214) / 2D)))).Put("r", ((V)((Min(ToNum(w_1212), ToNum(d_1214)) * 0.3)))).Put("rings", Arr(Arr(y_1210, ((V)(4D)), ((V)(0.9))), Arr(Add(y_1210, ((V)(3D))), ((V)(0D)), ((V)(0.99))), Arr(((V)((ToNum(Add(y_1210, hh_1213)) - 5D))), ((V)(0D)), ((V)(1D))), Arr(((V)((ToNum(Add(y_1210, hh_1213)) - 1.5))), ((V)(4D)), ((V)(0.95))), Arr(Add(y_1210, hh_1213), ((V)(9D)), ((V)(0.82))))).Put("col", col_1215).Put("soft", ((V)(1D))).V, o_1217));
}, 8, "", true);
pillowZ_44 = Fn((V _arrowThis1234, int _argc1219, V x_1225, V y_1226, V z_1227, V w_1228, V[] _rest1220) => {
V hh_1229 = default;
V d_1230 = default;
V col_1231 = default;
V o_1233 = default;
hh_1229 = (_argc1219 > 4 ? _rest1220[0] : V.Undef);
d_1230 = (_argc1219 > 5 ? _rest1220[1] : V.Undef);
col_1231 = (_argc1219 > 6 ? _rest1220[2] : V.Undef);
{ V _t1232 = (_argc1219 > 7 ? _rest1220[3] : V.Undef); if (_t1232.IsUndef) _t1232 = NewObj(0).V;
o_1233 = _t1232; }
return Call(solid_34, V.Undef, Object_assign(NewObj(9).Put("ax", ((V)("z"))).Put("sh", ((V)("rr"))).Put("c", Arr(x_1225, Add(y_1226, ((V)((ToNum(hh_1229) / 2D)))))).Put("a", ((V)((ToNum(w_1228) / 2D)))).Put("b", ((V)((ToNum(hh_1229) / 2D)))).Put("r", ((V)((Min(ToNum(w_1228), ToNum(hh_1229)) * 0.4)))).Put("rings", Arr(Arr(((V)((ToNum(z_1227) - (ToNum(d_1230) / 2D)))), ((V)(5D)), ((V)(0.86))), Arr(((V)(((ToNum(z_1227) - (ToNum(d_1230) / 2D)) + 3D))), ((V)(0D)), ((V)(0.97))), Arr(((V)((ToNum(Add(z_1227, ((V)((ToNum(d_1230) / 2D))))) - 3D))), ((V)(0D)), ((V)(1D))), Arr(Add(z_1227, ((V)((ToNum(d_1230) / 2D)))), ((V)(5D)), ((V)(0.88))))).Put("col", col_1231).Put("soft", ((V)(1D))).V, o_1233));
}, 8, "", true);
legs4_45 = Fn((V _arrowThis1249, int _argc1235, V x_1241, V z_1242, V h_1243, V col_1244, V[] _rest1236) => {
V r_1246 = default;
V y_1248 = default;
{ V _t1245 = (_argc1235 > 4 ? _rest1236[0] : V.Undef); if (_t1245.IsUndef) _t1245 = ((V)(4D));
r_1246 = _t1245; }
{ V _t1247 = (_argc1235 > 5 ? _rest1236[1] : V.Undef); if (_t1247.IsUndef) _t1247 = ((V)(0D));
y_1248 = _t1247; }
return Arr(Call(cyl_37, V.Undef, ((V)((-ToNum(x_1241)))), y_1248, ((V)((-ToNum(z_1242)))), r_1246, h_1243, col_1244, NewObj(1).Put("n", ((V)(8D))).V), Call(cyl_37, V.Undef, x_1241, y_1248, ((V)((-ToNum(z_1242)))), r_1246, h_1243, col_1244, NewObj(1).Put("n", ((V)(8D))).V), Call(cyl_37, V.Undef, ((V)((-ToNum(x_1241)))), y_1248, z_1242, r_1246, h_1243, col_1244, NewObj(1).Put("n", ((V)(8D))).V), Call(cyl_37, V.Undef, x_1241, y_1248, z_1242, r_1246, h_1243, col_1244, NewObj(1).Put("n", ((V)(8D))).V));
}, 6, "", true);
quarters_46 = Fn((V _arrowThis1257, int _argc1250, V fn_1256, V _a1253, V _a1254, V _a1255, V[] _rest1251) => {
return InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D))), "map", ref _ic[343], Fn((V _arrowThis1265, int _argc1258, V q_1264, V _a1261, V _a1262, V _a1263, V[] _rest1259) => {
return Call(fn_1256, V.Undef, ((V)(((ToNum(q_1264) * System.Math.PI) / 2D))), ((V)(((ToNum(Add(q_1264, ((V)(1D)))) * System.Math.PI) / 2D))));
}, 1, "", true));
}, 1, "", true);
CR_47 = ((V)("#fffaf1"));
WH_48 = ((V)("#ffffff"));
MT_49 = ((V)("#c9d3d8"));
GOLD_50 = ((V)("#e2b14a"));
NEON_51 = Arr(((V)("#4fe0d0")), ((V)("#ffd66b")), ((V)("#ff9d4a")), ((V)("#a6f06a")), ((V)("#6ac8ff")), ((V)("#8f7bff")));
FAB_52 = Arr(NewObj(2).Put("a", ((V)("#84b6c9"))).Put("b", ((V)("#e3946a"))).V, NewObj(2).Put("a", ((V)("#e3946a"))).Put("b", ((V)("#f2c255"))).V, NewObj(2).Put("a", ((V)("#9fc684"))).Put("b", ((V)("#fffaf1"))).V, NewObj(2).Put("a", ((V)("#f2c255"))).Put("b", ((V)("#84b6c9"))).V, NewObj(2).Put("a", ((V)("#8f86c9"))).Put("b", ((V)("#f2c255"))).V);
WOOD_53 = Arr(NewObj(3).Put("w", ((V)("#d49a60"))).Put("a", ((V)("#84b6c9"))).Put("b", ((V)("#e3946a"))).V, NewObj(3).Put("w", ((V)("#a86b36"))).Put("a", ((V)("#f2c255"))).Put("b", ((V)("#9fc684"))).V, NewObj(3).Put("w", ((V)("#f0d2a4"))).Put("a", ((V)("#9fc684"))).Put("b", ((V)("#84b6c9"))).V, NewObj(3).Put("w", ((V)("#e3946a"))).Put("a", ((V)("#fffaf1"))).Put("b", ((V)("#f2c255"))).V);
pal_54 = Fn((V _arrowThis1274, int _argc1266, V D_1272, V ci_1273, V _a1270, V _a1271, V[] _rest1267) => {
V c_1275 = default;
V a_1276 = default;
V b_1277 = default;
V w_1278 = default;
c_1275 = ((GetC(D_1272, "cols", ref _ic[344]) is var _t1279 && !Truthy(_t1279) ? _t1279 : GetIdx(GetC(D_1272, "cols", ref _ic[345]), (ToNum(ci_1273) % ToNum(GetC(GetC(D_1272, "cols", ref _ic[346]), "length", ref _ic[347]))))) is var _t1280 && Truthy(_t1280) ? _t1280 : NewObj(0).V);
a_1276 = Call(mix_25, V.Undef, (GetC(c_1275, "a", ref _ic[348]) is var _t1281 && Truthy(_t1281) ? _t1281 : ((V)("#84b6c9"))), ((V)("#ffffff")), ((V)(0.1)));
b_1277 = Call(mix_25, V.Undef, (GetC(c_1275, "b", ref _ic[349]) is var _t1282 && Truthy(_t1282) ? _t1282 : ((V)("#f2c255"))), ((V)("#ffffff")), ((V)(0.08)));
w_1278 = Call(mix_25, V.Undef, (GetC(c_1275, "w", ref _ic[350]) is var _t1283 && Truthy(_t1283) ? _t1283 : ((V)("#d49a60"))), ((V)("#ffffff")), ((V)(0.1)));
return NewObj(11).Put("a", a_1276).Put("b", b_1277).Put("aL", Call(mix_25, V.Undef, a_1276, ((V)("#ffffff")), ((V)(0.22)))).Put("aD", Call(shade_24, V.Undef, a_1276, ((V)(0.86)))).Put("bL", Call(mix_25, V.Undef, b_1277, ((V)("#ffffff")), ((V)(0.2)))).Put("bD", Call(shade_24, V.Undef, b_1277, ((V)(0.86)))).Put("w", w_1278).Put("wD", Call(shade_24, V.Undef, w_1278, ((V)(0.76)))).Put("wL", Call(mix_25, V.Undef, w_1278, ((V)("#ffffff")), ((V)(0.25)))).Put("m", (GetC(c_1275, "m", ref _ic[351]) is var _t1284 && Truthy(_t1284) ? _t1284 : ((V)("#d5dde2")))).Put("c", c_1275).V;
return default;
}, 2, "", true);
FS_55 = 1.16;
GR_56 = ((GetC(G("window"), "House3D", ref _ic[352]) is var _t1285 && !Truthy(_t1285) ? _t1285 : GetC(GetC(G("window"), "House3D", ref _ic[353]), "_GR", ref _ic[354])) is var _t1286 && Truthy(_t1286) ? _t1286 : New(G("Map")));
HSL_58 = FnTup((V _arrowThis1294, int _argc1287, V h_1293, V _a1290, V _a1291, V _a1292, V[] _rest1288) => {
V r_1295 = default;
V g_1296 = default;
V b_1297 = default;
double mx_1298 = 0;
double mn_1299 = 0;
double l_1300 = 0;
double d_1301 = 0;
double hh_1302 = 0;
double s_1303 = 0;
{ V _t1304 = InvokeC(Call(hx_22, V.Undef, h_1293), "map", ref _ic[355], Fn((V _arrowThis1312, int _argc1305, V v_1311, V _a1308, V _a1309, V _a1310, V[] _rest1306) => {
return ((V)((ToNum(v_1311) / 255D)));
}, 1, "", true));
{ V _t1313 = ListOf(_t1304);
{ V _t1314 = GetIdx(_t1313, 0D);
r_1295 = _t1314; }
{ V _t1315 = GetIdx(_t1313, 1D);
g_1296 = _t1315; }
{ V _t1316 = GetIdx(_t1313, 2D);
b_1297 = _t1316; }
} }
mx_1298 = Max(ToNum(r_1295), ToNum(g_1296), ToNum(b_1297));
mn_1299 = Min(ToNum(r_1295), ToNum(g_1296), ToNum(b_1297));
l_1300 = ((mx_1298 + mn_1299) / 2D);
d_1301 = (mx_1298 - mn_1299);
hh_1302 = 0D;
s_1303 = 0D;
if ((d_1301 > 0.000001)) {
s_1303 = (d_1301 / (1D - System.Math.Abs(((2D * l_1300) - 1D))));
hh_1302 = (SEqN(r_1295, mx_1298) ? (((ToNum(g_1296) - ToNum(b_1297)) / d_1301) % 6D) : (SEqN(g_1296, mx_1298) ? (((ToNum(b_1297) - ToNum(r_1295)) / d_1301) + 2D) : (((ToNum(r_1295) - ToNum(g_1296)) / d_1301) + 4D)));
hh_1302 = (hh_1302 * 60D);
if ((hh_1302 < 0D)) {
hh_1302 = (hh_1302 + 360D);
}
}
return new Tup(((V)(hh_1302)), ((V)(s_1303)), ((V)(l_1300)));
return default;
}, 1, "", true);
MATC_59 = New(G("Map"));
matOf_60 = Fn((V _arrowThis1324, int _argc1317, V S_1323, V _a1320, V _a1321, V _a1322, V[] _rest1318) => {
V c_1325 = default;
V h_1326 = default;
V s_1327 = default;
V l_1328 = default;
JsStrBuf m_1329 = null;
if (Truthy(GetC(S_1323, "mat", ref _ic[356]))) {
return GetC(S_1323, "mat", ref _ic[357]);
}
if (Truthy(GetC(S_1323, "emit", ref _ic[358]))) {
return ((V)("emit"));
}
if (Truthy((GetC(S_1323, "shine", ref _ic[359]) is var _t1330 && Truthy(_t1330) ? _t1330 : GetC(S_1323, "org", ref _ic[360])))) {
return ((V)("gloss"));
}
if (Truthy(GetC(S_1323, "soft", ref _ic[361]))) {
return ((V)("fab"));
}
c_1325 = GetC(S_1323, "col", ref _ic[362]);
if (Truthy(InvokeC(MATC_59, "has", ref _ic[363], c_1325))) {
return InvokeC(MATC_59, "get", ref _ic[364], c_1325);
}
{ Tup _t1331 = CallT(HSL_58, V.Undef, c_1325).Listed();
h_1326 = _t1331.Get(0);
s_1327 = _t1331.Get(1);
l_1328 = _t1331.Get(2);
}
m_1329 = JsStrBuf.Local("paint");
if (LtN(s_1327, 0.18)) {
m_1329.Set((GtN(l_1328, 0.9) ? "cer" : (GtN(l_1328, 0.3) ? "metal" : "paint")));
} else {
if (((((GeN(h_1326, 38D) && LeN(h_1326, 54D)) && GtN(s_1327, 0.55)) && GtN(l_1328, 0.45)) && LtN(l_1328, 0.78))) {
m_1329.Set("metal");
} else {
if ((((((GeN(h_1326, 16D) && LeN(h_1326, 42D)) && GeN(s_1327, 0.2)) && LeN(s_1327, 0.62)) && GeN(l_1328, 0.22)) && LeN(l_1328, 0.72))) {
m_1329.Set("wood");
}
}
}
InvokeC(MATC_59, "set", ref _ic[365], c_1325, ((V)(m_1329.Str)));
return ((V)(m_1329.Str));
return default;
}, 1, "", true);
TEX_61 = NewObj(4).Put("wood", ((V)("url(#mtWood) none"))).Put("fab", ((V)("url(#mtFab) none"))).Put("metal", ((V)("url(#mtMetal) none"))).Put("paint", ((V)("url(#mtPaint) none"))).V;
MDEFS_62 = ((V)(JsStrBuf.Begin().S("<pattern id=\"mtWood\" width=\"64\" height=\"14\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 3Q16 1.6 32 3.2T64 3M0 9.5Q20 11 40 9T64 9.8\" fill=\"none\" stroke=\"#3b1d08\" stroke-opacity=\"0.2\" stroke-width=\"0.8\"/><path d=\"M6 6.2q10-1.4 22 0M38 12.2q8 1 18-0.4\" fill=\"none\" stroke=\"#3b1d08\" stroke-opacity=\"0.13\" stroke-width=\"0.6\"/><path d=\"M0 5.6Q24 4.4 64 6\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\"0.13\" stroke-width=\"0.7\"/><ellipse cx=\"50\" cy=\"6.4\" rx=\"2.6\" ry=\"1.2\" fill=\"none\" stroke=\"#3b1d08\" stroke-opacity=\"0.2\" stroke-width=\"0.6\"/></pattern>").S("<pattern id=\"mtFab\" width=\"5\" height=\"5\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 1.2H5M0 3.7H5\" stroke=\"#000000\" stroke-opacity=\"0.06\" stroke-width=\"1\"/><path d=\"M1.2 0V5M3.7 0V5\" stroke=\"#ffffff\" stroke-opacity=\"0.08\" stroke-width=\"0.9\"/></pattern>").S("<pattern id=\"mtMetal\" width=\"46\" height=\"5\" patternUnits=\"userSpaceOnUse\"><path d=\"M0 1H30M8 3.4H46\" stroke=\"#ffffff\" stroke-opacity=\"0.24\" stroke-width=\"0.6\"/><path d=\"M14 2.2H40M0 4.4H12\" stroke=\"#000000\" stroke-opacity=\"0.08\" stroke-width=\"0.5\"/></pattern>").S("<pattern id=\"mtPaint\" width=\"14\" height=\"14\" patternUnits=\"userSpaceOnUse\"><circle cx=\"3\" cy=\"4\" r=\"0.7\" fill=\"#000000\" fill-opacity=\"0.08\"/><circle cx=\"10\" cy=\"2\" r=\"0.5\" fill=\"#ffffff\" fill-opacity=\"0.14\"/><circle cx=\"8\" cy=\"10\" r=\"0.8\" fill=\"#000000\" fill-opacity=\"0.06\"/><circle cx=\"12.5\" cy=\"12\" r=\"0.5\" fill=\"#ffffff\" fill-opacity=\"0.12\"/><circle cx=\"1.5\" cy=\"11\" r=\"0.6\" fill=\"#000000\" fill-opacity=\"0.07\"/></pattern>").S("<radialGradient id=\"mVol\" cx=\"34%\" cy=\"26%\" r=\"82%\"><stop offset=\"0\" stop-color=\"#ffffff\" stop-opacity=\"0.26\"/><stop offset=\"0.38\" stop-color=\"#ffffff\" stop-opacity=\"0\"/><stop offset=\"0.7\" stop-color=\"#1a0c04\" stop-opacity=\"0\"/><stop offset=\"1\" stop-color=\"#1a0c04\" stop-opacity=\"0.3\"/></radialGradient>").End()));
grads_63 = Fn((V _arrowThis1339, int _argc1332, V ids_1338, V _a1335, V _a1336, V _a1337, V[] _rest1333) => {
V lin_1340 = default;
V rad_1341 = default;
lin_1340 = Arr();
rad_1341 = Arr();
InvokeC(ids_1338, "forEach", ref _ic[370], Fn((V _arrowThis1349, int _argc1342, V id_1348, V _a1345, V _a1346, V _a1347, V[] _rest1343) => {
V g_1350 = default;
g_1350 = InvokeC(GR_56, "get", ref _ic[366], id_1348);
if (!(Truthy(g_1350))) {
return default;
}
InvokeC((SEqS(GetC(g_1350, "t", ref _ic[368]), "R") ? rad_1341 : lin_1340), "push", ref _ic[369], (SEqS(GetC(g_1350, "t", ref _ic[367]), "T") ? Object_assign(NewObj(2).Put("x2", ((V)("1"))).Put("y2", ((V)("0.7"))).V, g_1350) : Object_assign(NewObj(2).Put("x2", ((V)("0.85"))).Put("y2", ((V)("1"))).V, g_1350)));
return default;
}, 1, "", true));
return NewObj(2).Put("lin", lin_1340).Put("rad", rad_1341).V;
return default;
}, 1, "", true);
CACHE_64 = ((GetC(G("window"), "House3D", ref _ic[371]) is var _t1351 && !Truthy(_t1351) ? _t1351 : GetC(GetC(G("window"), "House3D", ref _ic[372]), "CACHE", ref _ic[373])) is var _t1352 && Truthy(_t1352) ? _t1352 : New(G("Map")));
seatXY_66 = Fn((V _arrowThis1362, int _argc1353, V D_1359, V rot_1360, V k_1361, V _a1358, V[] _rest1354) => {
V s_1363 = default;
double tr_1364 = 0;
double c_1365 = 0;
double sn_1366 = 0;
s_1363 = GetK(GetC(D_1359, "seats", ref _ic[374]), k_1361);
tr_1364 = ((ToNum(rot_1360) * System.Math.PI) / 180D);
c_1365 = FdLibm.Cos(tr_1364);
sn_1366 = FdLibm.Sin(tr_1364);
return NewObj(5).Put("x", ((V)((((ToNum(GetC(s_1363, "x", ref _ic[375])) * c_1365) + (ToNum(GetC(s_1363, "z", ref _ic[376])) * sn_1366)) * FS_55)))).Put("z", ((V)(((((-ToNum(GetC(s_1363, "x", ref _ic[377]))) * sn_1366) + (ToNum(GetC(s_1363, "z", ref _ic[378])) * c_1365)) * FS_55)))).Put("h", ((V)((ToNum(GetC(s_1363, "h", ref _ic[379])) * FS_55)))).Put("f", (GetC(s_1363, "f", ref _ic[380]) is var _t1367 && Truthy(_t1367) ? _t1367 : ((V)(0D)))).Put("k", (GetC(s_1363, "k", ref _ic[381]) is var _t1368 && Truthy(_t1368) ? _t1368 : GetC(D_1359, "act", ref _ic[382]))).V;
return default;
}, 3, "", true);
useXY_67 = Fn((V _arrowThis1377, int _argc1369, V D_1375, V rot_1376, V _a1373, V _a1374, V[] _rest1370) => {
V u_1378 = default;
double tr_1379 = 0;
double c_1380 = 0;
double sn_1381 = 0;
u_1378 = GetC(D_1375, "use", ref _ic[383]);
tr_1379 = ((ToNum(rot_1376) * System.Math.PI) / 180D);
c_1380 = FdLibm.Cos(tr_1379);
sn_1381 = FdLibm.Sin(tr_1379);
return NewObj(3).Put("x", ((V)((((ToNum(GetC(u_1378, "x", ref _ic[384])) * c_1380) + (ToNum(GetC(u_1378, "z", ref _ic[385])) * sn_1381)) * FS_55)))).Put("z", ((V)(((((-ToNum(GetC(u_1378, "x", ref _ic[386]))) * sn_1381) + (ToNum(GetC(u_1378, "z", ref _ic[387])) * c_1380)) * FS_55)))).Put("inside", GetC(u_1378, "inside", ref _ic[388])).V;
return default;
}, 2, "", true);
half_68 = Fn((V _arrowThis1390, int _argc1382, V D_1388, V rot_1389, V _a1386, V _a1387, V[] _rest1383) => {
double tr_1391 = 0;
double c_1392 = 0;
double s_1393 = 0;
tr_1391 = ((ToNum(rot_1389) * System.Math.PI) / 180D);
c_1392 = System.Math.Abs(FdLibm.Cos(tr_1391));
s_1393 = System.Math.Abs(FdLibm.Sin(tr_1391));
return NewObj(2).Put("hx", ((V)(((((ToNum(GetC(D_1388, "w", ref _ic[389])) / 2D) * c_1392) + ((ToNum(GetC(D_1388, "d", ref _ic[390])) / 2D) * s_1393)) * FS_55)))).Put("hz", ((V)(((((ToNum(GetC(D_1388, "w", ref _ic[391])) / 2D) * s_1393) + ((ToNum(GetC(D_1388, "d", ref _ic[392])) / 2D) * c_1392)) * FS_55)))).V;
return default;
}, 2, "", true);
prism_69 = Fn((V _arrowThis1406, int _argc1394, V x0_1400, V x1_1401, V pts_1402, V col_1403, V[] _rest1395) => {
V o_1405 = default;
{ V _t1404 = (_argc1394 > 4 ? _rest1395[0] : V.Undef); if (_t1404.IsUndef) _t1404 = NewObj(0).V;
o_1405 = _t1404; }
return Call(solid_34, V.Undef, Object_assign(NewObj(6).Put("ax", ((V)("x"))).Put("sh", ((V)("poly"))).Put("c", Arr(((V)(0D)), ((V)(0D)))).Put("pts", pts_1402).Put("rings", Arr(Arr(x0_1400, ((V)(0D))), Arr(x1_1401, ((V)(0D))))).Put("col", col_1403).V, o_1405));
}, 5, "", true);
prismZ_70 = Fn((V _arrowThis1419, int _argc1407, V z0_1413, V z1_1414, V pts_1415, V col_1416, V[] _rest1408) => {
V o_1418 = default;
{ V _t1417 = (_argc1407 > 4 ? _rest1408[0] : V.Undef); if (_t1417.IsUndef) _t1417 = NewObj(0).V;
o_1418 = _t1417; }
return Call(solid_34, V.Undef, Object_assign(NewObj(6).Put("ax", ((V)("z"))).Put("sh", ((V)("poly"))).Put("c", Arr(((V)(0D)), ((V)(0D)))).Put("pts", pts_1415).Put("rings", Arr(Arr(z0_1413, ((V)(0D))), Arr(z1_1414, ((V)(0D))))).Put("col", col_1416).V, o_1418));
}, 5, "", true);
CAT_71 = ((GetC(G("window"), "House3D", ref _ic[393]) is var _t1420 && !Truthy(_t1420) ? _t1420 : GetC(GetC(G("window"), "House3D", ref _ic[394]), "CAT", ref _ic[395])) is var _t1421 && Truthy(_t1421) ? _t1421 : NewObj(0).V);
Set(G("window"), "House3D", Object_assign((GetC(G("window"), "House3D", ref _ic[396]) is var _t1422 && Truthy(_t1422) ? _t1422 : NewObj(0).V), NewObj(22).Put("MDEFS", MDEFS_62).Put("matOf", matOf_60).Put("grads", grads_63).Put("FS", ((V)(FS_55))).Put("SA", ((V)(SA_9))).Put("CA", ((V)(CA_10))).Put("VW", ((V)(VW_13))).Put("FY0", ((V)(FY0_14))).Put("FY1", ((V)(FY1_15))).Put("sAt", sAt_18).Put("edge", edge_20).Put("edge0", edge0_19).Put("RM", RM_16).Put("CAT", CAT_71).Put("render", render_65).Put("seatXY", seatXY_66).Put("useXY", useXY_67).Put("half", half_68).Put("pal", pal_54).Put("CACHE", CACHE_64).Put("_GR", GR_56).Put("K", NewObj(27).Put("solid", solid_34).Put("box", box_35).Put("cush", cush_36).Put("cyl", cyl_37).Put("ball", ball_38).Put("slab", slab_39).Put("slabX", slabX_40).Put("arcW", arcW_41).Put("disc", disc_42).Put("pillowY", pillowY_43).Put("pillowZ", pillowZ_44).Put("legs4", legs4_45).Put("quarters", quarters_46).Put("mix", mix_25).Put("shade", shade_24).Put("prism", prism_69).Put("prismZ", prismZ_70).Put("hull", hull_30).Put("pathOf", pathOf_27).Put("circ", circ_28).Put("ell", ell_29).Put("f1", f1_21).Put("NEON", NEON_51).Put("CR", CR_47).Put("WH", WH_48).Put("MT", MT_49).Put("GOLD", GOLD_50).V).V));
return default;
}, 0, "", false), V.Undef);
        }
    }
}
