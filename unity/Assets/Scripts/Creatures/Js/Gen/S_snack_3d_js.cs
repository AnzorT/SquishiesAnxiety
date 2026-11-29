// snack-3d.js, compiled to C# by tools/unity/rig/jsc.mjs from the app's script. Generated: don't edit, re-run jsc.mjs.
#pragma warning disable CS0162, CS0164, CS0168, CS0219, CS8321
using static SquishSquad.Creatures.Js.Rt;

namespace SquishSquad.Creatures.Js.Gen
{
    public static class S_snack_3d_js
    {
        static readonly System.Text.RegularExpressions.Regex RX0 = JsRegExp.Compile("^M15\\.00 41", "");
        static readonly System.Text.RegularExpressions.Regex RX1 = JsRegExp.Compile("translate", "");
        static readonly System.Text.RegularExpressions.Regex RX2 = JsRegExp.Compile("^url", "");
        static readonly System.Text.RegularExpressions.Regex RX3 = JsRegExp.Compile("^(M15\\.00 41|M33\\.90 41|M57\\.00 41|M75\\.90 41|M13\\.5 39\\.5|M15 40\\.6)", "");
        static readonly System.Text.RegularExpressions.Regex RX4 = JsRegExp.Compile("^M12\\.00 88", "");
        static readonly System.Text.RegularExpressions.Regex RX5 = JsRegExp.Compile("^M11\\.50 88", "");
        static readonly System.Text.RegularExpressions.Regex RX6 = JsRegExp.Compile("^M29 \\d+ L29 22", "");
        static readonly System.Text.RegularExpressions.Regex RX7 = JsRegExp.Compile("^M14 41", "");
        static readonly System.Text.RegularExpressions.Regex RX8 = JsRegExp.Compile("^M13 43", "");
        static readonly System.Text.RegularExpressions.Regex RX9 = JsRegExp.Compile("^M9 50 Q9 31|^M14 43\\.6|^M16 46 L20|^M16 56", "");
        static readonly System.Text.RegularExpressions.Regex RX10 = JsRegExp.Compile("^M6\\.5 75\\.5", "");
        static readonly System.Text.RegularExpressions.Regex RX11 = JsRegExp.Compile("^M18 80\\.5", "");
        static readonly System.Text.RegularExpressions.Regex RX12 = JsRegExp.Compile("^url\\(#k", "");
        static readonly System.Text.RegularExpressions.Regex RX13 = JsRegExp.Compile("#p_", "");
        static readonly System.Text.RegularExpressions.Regex RX14 = JsRegExp.Compile("url\\(#p", "");
        static readonly System.Text.RegularExpressions.Regex RX15 = JsRegExp.Compile("url\\(#b", "");
        static readonly System.Text.RegularExpressions.Regex RX16 = JsRegExp.Compile("^M46 74", "");
        // r2 (snack-3d.js:9), called directly
        static double H100(double v_58) { return (Round((v_58 * 100D)) / 100D); }
        // clamp (snack-3d.js:9), called directly
        static double H387(double v_66, double a_67, double b_68) { return ((v_66 < a_67) ? a_67 : ((v_66 > b_68) ? b_68 : v_66)); }
        // r3 (snack-3d.js:61), called directly
        static double H676(double v_584) { return (Round((v_584 * 1000D)) / 1000D); }
        // xl (snack-3d.js:220), called directly
        static double H1900(double y_1864) { return (31.5 - ((2D * (y_1864 - 65.5)) / 22D)); }
        // xr (snack-3d.js:220), called directly
        static double H1901(double y_1872) { return (68.5 + ((2D * (y_1872 - 65.5)) / 22D)); }
        // SM (snack-3d.js:9), called directly
        static double H2898(double t_76) { t_76 = H387(t_76, 0D, 1D); return ((t_76 * t_76) * (3D - (2D * t_76))); }
        // zz (snack-3d.js:351), called directly
        static double H2938(double y_2896) { return H2898(((88D - y_2896) / 26D)); }
        // ang (snack-3d.js:494), called directly
        static double H4108(double f_4097) { return FdLibm.Atan2(FdLibm.Sin(f_4097), FdLibm.Cos(f_4097)); }
        static readonly IC[] _ic = new IC[1512];
        public static void Run()
        {
Call(Fn((V _self1, int _argc2, V _a4, V _a5, V _a6, V _a7, V[] _rest3) => {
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
if (Truthy(GetC(G("window"), "SN3D", ref _ic[0]))) {
return default;
}
NS_8 = ((V)("http://www.w3.org/2000/svg"));
TAU_9 = (System.Math.PI * 2D);
D2R_10 = (System.Math.PI / 180D);
r2_11 = Fn((V _arrowThis59, int _argc52, V v_58, V _a55, V _a56, V _a57, V[] _rest53) => {
return ((V)((Round((ToNum(v_58) * 100D)) / 100D)));
}, 1, "", true);
clamp_12 = Fn((V _arrowThis69, int _argc60, V v_66, V a_67, V b_68, V _a65, V[] _rest61) => {
return (Lt(v_66, a_67) ? a_67 : (Gt(v_66, b_68) ? b_68 : v_66));
}, 3, "", true);
SM_13 = Fn((V _arrowThis77, int _argc70, V t_76, V _a73, V _a74, V _a75, V[] _rest71) => {
t_76 = Call(clamp_12, V.Undef, t_76, ((V)(0D)), ((V)(1D)));
return ((V)(((ToNum(t_76) * ToNum(t_76)) * (3D - (2D * ToNum(t_76))))));
return default;
}, 1, "", true);
el_14 = Fn((V _arrowThis88, int _argc78, V tag_84, V a_85, V par_86, V before_87, V[] _rest79) => {
V e_89 = default;
e_89 = InvokeC(G("document"), "createElementNS", ref _ic[1], NS_8, tag_84);
{
foreach (V _k90 in ForInKeys(a_85)) {
V k_91 = default;
k_91 = _k90;
InvokeC(e_89, "setAttribute", ref _ic[2], k_91, GetK(a_85, k_91));
}
}
if (Truthy(par_86)) {
if (Truthy(before_87)) {
InvokeC(par_86, "insertBefore", ref _ic[3], e_89, before_87);
} else {
InvokeC(par_86, "appendChild", ref _ic[4], e_89);
}
}
return e_89;
return default;
}, 4, "", true);
pt_15 = Fn((V _arrowThis99, int _argc92, V p_98, V _a95, V _a96, V _a97, V[] _rest93) => {
return ((V)(JsStrBuf.Begin().N(H100(ToNum(GetIdx(p_98, 0D)))).S(" ").N(H100(ToNum(GetIdx(p_98, 1D)))).End()));
}, 1, "", true);
polyD_16 = Fn((V _arrowThis108, int _argc101, V Q_107, V _a104, V _a105, V _a106, V[] _rest102) => {
return ((V)((GtN(GetC(Q_107, "length", ref _ic[7]), 2D) ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Q_107, "map", ref _ic[5], pt_15), "join", ref _ic[6], ((V)("L")))).S("Z").End() : "")));
}, 1, "", true);
area_17 = Fn((V _arrowThis116, int _argc109, V Q_115, V _a112, V _a113, V _a114, V[] _rest110) => {
double a_117 = 0;
a_117 = 0D;
{
double i_118 = 0;
i_118 = 0D;
while (true) {
if (!(Lt(((V)(i_118)), GetC(Q_115, "length", ref _ic[8])))) break;
V p_120 = default;
V q_121 = default;
p_120 = GetIdx(Q_115, i_118);
q_121 = GetIdx(Q_115, ((i_118 + 1D) % ToNum(GetC(Q_115, "length", ref _ic[9]))));
a_117 = (a_117 + ((ToNum(GetIdx(p_120, 0D)) * ToNum(GetIdx(q_121, 1D))) - (ToNum(GetIdx(q_121, 0D)) * ToNum(GetIdx(p_120, 1D)))));
i_118++;
}
}
return ((V)((a_117 / 2D)));
return default;
}, 1, "", true);
polyW_18 = Fn((V _arrowThis129, int _argc122, V Q_128, V _a125, V _a126, V _a127, V[] _rest123) => {
V a_130 = default;
if (LtN(GetC(Q_128, "length", ref _ic[10]), 3D)) {
return ((V)(""));
}
a_130 = Call(area_17, V.Undef, Q_128);
if ((System.Math.Abs(ToNum(a_130)) < 0.02)) {
return ((V)(""));
}
return Call(polyD_16, V.Undef, (GtN(a_130, 0D) ? InvokeC(InvokeC(Q_128, "slice", ref _ic[11]), "reverse", ref _ic[12]) : Q_128));
return default;
}, 1, "", true);
circD_19 = Fn((V _arrowThis139, int _argc131, V c_137, V r_138, V _a135, V _a136, V[] _rest132) => {
return ((V)(JsStrBuf.Begin().S("M").N(H100((ToNum(GetIdx(c_137, 0D)) - ToNum(r_138)))).S(" ").N(H100(ToNum(GetIdx(c_137, 1D)))).S("a").N(H100(ToNum(r_138))).S(" ").N(H100(ToNum(r_138))).S(" 0 1 0 ").N(H100((2D * ToNum(r_138)))).S(" 0a").N(H100(ToNum(r_138))).S(" ").N(H100(ToNum(r_138))).S(" 0 1 0 ").N(H100(((-2D) * ToNum(r_138)))).S(" 0Z").End()));
}, 2, "", true);
ellD_20 = Fn((V _arrowThis150, int _argc140, V c_146, V rx_147, V ry_148, V a_149, V[] _rest141) => {
V o_151 = default;
double ca_152 = 0;
double sa_153 = 0;
o_151 = Arr();
ca_152 = FdLibm.Cos(ToNum((a_149 is var _t154 && Truthy(_t154) ? _t154 : ((V)(0D)))));
sa_153 = FdLibm.Sin(ToNum((a_149 is var _t155 && Truthy(_t155) ? _t155 : ((V)(0D)))));
{
double k_156 = 0;
k_156 = 0D;
while (true) {
if (!((k_156 < 16D))) break;
double f_158 = 0;
double x_159 = 0;
double y_160 = 0;
f_158 = ((k_156 / 16D) * TAU_9);
x_159 = (ToNum(rx_147) * FdLibm.Cos(f_158));
y_160 = (ToNum(ry_148) * FdLibm.Sin(f_158));
InvokeC(o_151, "push", ref _ic[13], Arr(((V)((ToNum(Add(GetIdx(c_146, 0D), ((V)((x_159 * ca_152))))) - (y_160 * sa_153)))), Add(Add(GetIdx(c_146, 1D), ((V)((x_159 * sa_153)))), ((V)((y_160 * ca_152))))));
k_156++;
}
}
return Call(polyW_18, V.Undef, o_151);
return default;
}, 4, "", true);
runs_21 = Fn((V _arrowThis169, int _argc161, V pts_167, V ok_168, V _a165, V _a166, V[] _rest162) => {
JsStrBuf d_170 = null;
V pen_171 = default;
d_170 = JsStrBuf.Local("");
pen_171 = (false ? V.True : V.False);
{
double i_172 = 0;
i_172 = 0D;
while (true) {
if (!(Lt(((V)(i_172)), GetC(pts_167, "length", ref _ic[14])))) break;
if (Truthy(GetIdx(ok_168, i_172))) {
d_170.S((Truthy(pen_171) ? "L" : "M")).V(Call(pt_15, V.Undef, GetIdx(pts_167, i_172)));
pen_171 = (true ? V.True : V.False);
} else {
pen_171 = (false ? V.True : V.False);
}
i_172++;
}
}
return ((V)(d_170.Str));
return default;
}, 2, "", true);
rnd_22 = Fn((V _arrowThis181, int _argc174, V s_180, V _a177, V _a178, V _a179, V[] _rest175) => {
double v_182 = 0;
v_182 = (FdLibm.Sin(((ToNum(s_180) * 127.1) + 311.7)) * 43758.5453);
return ((V)((v_182 - System.Math.Floor(v_182))));
return default;
}, 1, "", true);
subs_23 = Fn((V _arrowThis191, int _argc183, V segs_189, V n_190, V _a187, V _a188, V[] _rest184) => {
V @out_192 = default;
V cur_193 = default;
V p_194 = default;
@out_192 = Arr();
cur_193 = V.Null;
p_194 = Arr(((V)(0D)), ((V)(0D)));
{
foreach (V _k195 in new JsIter(segs_189)) {
V g_196 = default;
g_196 = _k195;
V c_197 = default;
c_197 = GetC(g_196, "c", ref _ic[15]);
if (SEqS(c_197, "M")) {
cur_193 = Arr(GetIdx(GetC(g_196, "p", ref _ic[16]), 0D));
InvokeC(@out_192, "push", ref _ic[17], cur_193);
p_194 = GetIdx(GetC(g_196, "p", ref _ic[18]), 0D);
} else {
if (SEqS(c_197, "Z")) {
if (Truthy(cur_193)) {
Set(cur_193, "closed", ((V)(1D)));
}
} else {
if (!(Truthy(cur_193))) {
continue;
} else {
if ((SEqS(c_197, "L") || SEqS(c_197, "T"))) {
InvokeC(cur_193, "push", ref _ic[20], GetIdx(GetC(g_196, "p", ref _ic[19]), 0D));
p_194 = GetIdx(GetC(g_196, "p", ref _ic[21]), 0D);
} else {
if ((SEqS(c_197, "Q") || SEqS(c_197, "S"))) {
V a_198 = default;
V b_199 = default;
a_198 = GetIdx(GetC(g_196, "p", ref _ic[22]), 0D);
b_199 = GetIdx(GetC(g_196, "p", ref _ic[23]), 1D);
{
double k_200 = 0;
k_200 = 1D;
while (true) {
if (!(Le(((V)(k_200)), n_190))) break;
double t_202 = 0;
double u_203 = 0;
t_202 = (k_200 / ToNum(n_190));
u_203 = (1D - t_202);
InvokeC(cur_193, "push", ref _ic[24], Arr(((V)(((((u_203 * u_203) * ToNum(GetIdx(p_194, 0D))) + (((2D * u_203) * t_202) * ToNum(GetIdx(a_198, 0D)))) + ((t_202 * t_202) * ToNum(GetIdx(b_199, 0D)))))), ((V)(((((u_203 * u_203) * ToNum(GetIdx(p_194, 1D))) + (((2D * u_203) * t_202) * ToNum(GetIdx(a_198, 1D)))) + ((t_202 * t_202) * ToNum(GetIdx(b_199, 1D))))))));
k_200++;
}
}
p_194 = b_199;
} else {
if (SEqS(c_197, "C")) {
V a_204 = default;
V b_205 = default;
V e_206 = default;
a_204 = GetIdx(GetC(g_196, "p", ref _ic[25]), 0D);
b_205 = GetIdx(GetC(g_196, "p", ref _ic[26]), 1D);
e_206 = GetIdx(GetC(g_196, "p", ref _ic[27]), 2D);
{
double k_207 = 0;
k_207 = 1D;
while (true) {
if (!(Le(((V)(k_207)), n_190))) break;
double t_209 = 0;
double u_210 = 0;
t_209 = (k_207 / ToNum(n_190));
u_210 = (1D - t_209);
InvokeC(cur_193, "push", ref _ic[28], Arr(((V)(((((((u_210 * u_210) * u_210) * ToNum(GetIdx(p_194, 0D))) + ((((3D * u_210) * u_210) * t_209) * ToNum(GetIdx(a_204, 0D)))) + ((((3D * u_210) * t_209) * t_209) * ToNum(GetIdx(b_205, 0D)))) + (((t_209 * t_209) * t_209) * ToNum(GetIdx(e_206, 0D)))))), ((V)(((((((u_210 * u_210) * u_210) * ToNum(GetIdx(p_194, 1D))) + ((((3D * u_210) * u_210) * t_209) * ToNum(GetIdx(a_204, 1D)))) + ((((3D * u_210) * t_209) * t_209) * ToNum(GetIdx(b_205, 1D)))) + (((t_209 * t_209) * t_209) * ToNum(GetIdx(e_206, 1D))))))));
k_207++;
}
}
p_194 = e_206;
}
}
}
}
}
}
}
}
return @out_192;
return default;
}, 2, "", true);
DA_24 = Arr(((V)("fill")), ((V)("stroke")), ((V)("stroke-width")), ((V)("opacity")), ((V)("stroke-linecap")), ((V)("stroke-linejoin")), ((V)("fill-opacity")), ((V)("stroke-opacity")));
inh_25 = Fn((V _arrowThis219, int _argc211, V e_217, V k_218, V _a215, V _a216, V[] _rest212) => {
{
V n_220 = default;
n_220 = e_217;
while (true) {
if (!(Truthy((n_220 is var _t222 && !Truthy(_t222) ? _t222 : GetC(n_220, "getAttribute", ref _ic[29]))))) break;
V v_223 = default;
if (Truthy(((SEqS(GetC(n_220, "tagName", ref _ic[30]), "g") ? V.True : V.False) is var _t224 && !Truthy(_t224) ? _t224 : InvokeC(n_220, "hasAttribute", ref _ic[31], ((V)("filter")))))) {
break;
}
v_223 = InvokeC(n_220, "getAttribute", ref _ic[32], k_218);
if ((!v_223.IsNullish && !(Truthy((((SEqS(k_218, "opacity") && !SEq(n_220, e_217)) ? V.True : V.False) is var _t225 && !Truthy(_t225) ? _t225 : InvokeC(n_220, "hasAttribute", ref _ic[33], ((V)("data-k")))))))) {
return v_223;
}
n_220 = GetC(n_220, "parentNode", ref _ic[34]);
}
}
return V.Null;
return default;
}, 2, "", true);
decD_26 = Fn((V _arrowThis234, int _argc226, V o_232, V f_233, V _a230, V _a231, V[] _rest227) => {
return (InvokeC(InvokeC(GetC(o_232, "L", ref _ic[39]), "map", ref _ic[40], Fn((V _arrowThis242, int _argc235, V L_241, V _a238, V _a239, V _a240, V[] _rest236) => {
return ((V)((GtN(GetC(L_241, "length", ref _ic[38]), 1D) ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(L_241, "map", ref _ic[35], Fn((V _arrowThis250, int _argc243, V p_249, V _a246, V _a247, V _a248, V[] _rest244) => {
return Call(pt_15, V.Undef, Call(f_233, V.Undef, GetIdx(p_249, 0D), GetIdx(p_249, 1D)));
}, 1, "", true)), "join", ref _ic[36], ((V)("L")))).S((Truthy(GetC(L_241, "closed", ref _ic[37])) ? "Z" : "")).End() : "")));
}, 1, "", true)), "join", ref _ic[41], ((V)(""))) is var _t251 && Truthy(_t251) ? _t251 : ((V)("M0 0")));
}, 2, "", true);
LV_27 = Call(Fn((V _arrowThis259, int _argc252, V v_258, V _a255, V _a256, V _a257, V[] _rest253) => {
double L_260 = 0;
L_260 = Hypot(ToNum(GetIdx(v_258, 0D)), ToNum(GetIdx(v_258, 1D)), ToNum(GetIdx(v_258, 2D)));
return InvokeC(v_258, "map", ref _ic[42], Fn((V _arrowThis268, int _argc261, V c_267, V _a264, V _a265, V _a266, V[] _rest262) => {
return ((V)((ToNum(c_267) / L_260)));
}, 1, "", true));
return default;
}, 1, "", true), V.Undef, Arr(((V)((-0.5))), ((V)((-0.55))), ((V)(0.67))));
pal_28 = Fn((V _arrowThis279, int _argc269, V dark_275, V mid_276, V light_277, V n_278, V[] _rest270) => {
V hx_280 = default;
V A_281 = default;
V M_282 = default;
V L_283 = default;
hx_280 = Fn((V _arrowThis291, int _argc284, V c_290, V _a287, V _a288, V _a289, V[] _rest285) => {
return InvokeC(Arr(((V)(1D)), ((V)(3D)), ((V)(5D))), "map", ref _ic[44], Fn((V _arrowThis299, int _argc292, V i_298, V _a295, V _a296, V _a297, V[] _rest293) => {
return ((V)(ParseInt(InvokeC(c_290, "slice", ref _ic[43], i_298, Add(i_298, ((V)(2D)))), ((V)(16D)))));
}, 1, "", true));
}, 1, "", true);
A_281 = Call(hx_280, V.Undef, dark_275);
M_282 = Call(hx_280, V.Undef, mid_276);
L_283 = Call(hx_280, V.Undef, light_277);
return Array_from(NewObj(1).Put("length", Add(n_278, ((V)(1D)))).V, Fn((V _arrowThis308, int _argc300, V __306, V i_307, V _a304, V _a305, V[] _rest301) => {
double t_309 = 0;
V a_310 = default;
V b_311 = default;
double u_312 = 0;
t_309 = (ToNum(i_307) / ToNum(n_278));
a_310 = ((t_309 < 0.5) ? A_281 : M_282);
b_311 = ((t_309 < 0.5) ? M_282 : L_283);
u_312 = ((t_309 < 0.5) ? (t_309 / 0.5) : ((t_309 - 0.5) / 0.5));
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(a_310, "map", ref _ic[47], Fn((V _arrowThis321, int _argc313, V v_319, V k_320, V _a317, V _a318, V[] _rest314) => {
return InvokeC(InvokeC(((V)(Round(ToNum(Add(v_319, ((V)(((ToNum(GetK(b_311, k_320)) - ToNum(v_319)) * u_312)))))))), "toString", ref _ic[45], ((V)(16D))), "padStart", ref _ic[46], ((V)(2D)), ((V)("0")));
}, 2, "", true)), "join", ref _ic[48], ((V)("")))).End()));
return default;
}, 2, "", true));
return default;
}, 4, "", true);
pleatSet_29 = Fn((V _arrowThis331, int _argc322, V sp_328, V par_329, V linePar_330, V _a327, V[] _rest323) => {
V F_332 = default;
double H_333 = 0;
F_332 = Arr();
H_333 = (TAU_9 / (2D * ToNum(GetC(sp_328, "N", ref _ic[49]))));
{
double k_334 = 0;
k_334 = 0D;
while (true) {
if (!(Lt(((V)(k_334)), GetC(sp_328, "N", ref _ic[50])))) break;
V fg_336 = default;
double j_337 = 0;
fg_336 = Add((GetC(sp_328, "ph", ref _ic[51]) is var _t338 && Truthy(_t338) ? _t338 : ((V)(0D))), ((V)(((k_334 * TAU_9) / ToNum(GetC(sp_328, "N", ref _ic[52]))))));
j_337 = ((ToNum(Call(rnd_22, V.Undef, ((V)((k_334 * 1.7))))) - 0.5) * ToNum((GetC(sp_328, "jit", ref _ic[53]) is var _t339 && Truthy(_t339) ? _t339 : ((V)(0D)))));
{
double side_340 = 0;
side_340 = 0D;
while (true) {
if (!((side_340 < 2D))) break;
InvokeC(F_332, "push", ref _ic[56], NewObj(7).Put("side", ((V)(side_340))).Put("fa", (NumTruthy(side_340) ? Add(fg_336, ((V)(H_333))) : fg_336)).Put("fb", (NumTruthy(side_340) ? Add(fg_336, ((V)((2D * H_333)))) : Add(fg_336, ((V)(H_333))))).Put("yge", Add(GetC(sp_328, "yG", ref _ic[54]), ((V)((j_337 * 0.5))))).Put("yre", Add(GetC(sp_328, "yR", ref _ic[55]), ((V)(j_337)))).Put("id", ((V)(JsStrBuf.Begin().S("p").N(k_334).S("_").N(side_340).End()))).Put("e", Call(el_14, V.Undef, ((V)("path")), NewObj(0).V, par_329)).V);
side_340++;
}
}
k_334++;
}
}
return NewObj(6).Put("sp", sp_328).Put("F", F_332).Put("H", ((V)(H_333))).Put("par", par_329).Put("ln", Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", GetC(sp_328, "lc", ref _ic[57])).Put("stroke-width", GetC(sp_328, "lw", ref _ic[58])).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.75))).V, (linePar_330 is var _t342 && Truthy(_t342) ? _t342 : GetC(par_329, "parentNode", ref _ic[59])))).Put("PAL", Call(pal_28, V.Undef, GetIdx(GetC(sp_328, "cols", ref _ic[60]), 0D), GetIdx(GetC(sp_328, "cols", ref _ic[61]), 1D), GetIdx(GetC(sp_328, "cols", ref _ic[62]), 2D), ((V)(24D)))).V;
return default;
}, 3, "", true);
pleatDraw_30 = Fn((V _arrowThis354, int _argc343, V D_349, V PS_350, V proj_351, V Z_352, V[] _rest344) => {
V sp_355 = default;
V F_356 = default;
V H_357 = default;
V rT_358 = default;
V y0_359 = default;
V yR_360 = default;
V tw_361 = default;
V dep_362 = default;
V U_363 = default;
V TW_364 = default;
V P3d_365 = default;
JsStrBuf gl_366 = null;
JsStrBuf lob_367 = null;
V L_368 = default;
V xt_353 = default;
xt_353 = (_argc343 > 4 ? _rest344[0] : V.Undef);
{ V _t369 = PS_350;
if (_t369.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t369));
{ V _t370 = Get(_t369, "sp");
sp_355 = _t370; }
{ V _t371 = Get(_t369, "F");
F_356 = _t371; }
{ V _t372 = Get(_t369, "H");
H_357 = _t372; } }
{ V _t373 = sp_355;
if (_t373.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t373));
{ V _t374 = Get(_t373, "rT");
rT_358 = _t374; }
{ V _t375 = Get(_t373, "y0");
y0_359 = _t375; }
{ V _t376 = Get(_t373, "yR");
yR_360 = _t376; }
{ V _t377 = Get(_t373, "tw");
tw_361 = _t377; }
{ V _t378 = Get(_t373, "dep");
dep_362 = _t378; } }
U_363 = Fn((V _arrowThis386, int _argc379, V y_385, V _a382, V _a383, V _a384, V[] _rest380) => {
return ((V)(H387(((ToNum(y_385) - ToNum(y0_359)) / (ToNum(yR_360) - ToNum(y0_359))), 0D, 1D)));
}, 1, "", true);
TW_364 = Fn((V _arrowThis395, int _argc388, V u_394, V _a391, V _a392, V _a393, V[] _rest389) => {
return Add(Call(tw_361, V.Undef, u_394), ((V)((ToNum(xt_353) * (1D - ToNum(u_394))))));
}, 1, "", true);
P3d_365 = Fn((V _arrowThis405, int _argc396, V f_402, V y_403, V ridge_404, V _a401, V[] _rest397) => {
V u_406 = default;
V ff_407 = default;
V r_408 = default;
u_406 = Call(U_363, V.Undef, y_403);
ff_407 = Add(f_402, Call(TW_364, V.Undef, u_406));
r_408 = Add(Call(rT_358, V.Undef, y_403), (Truthy(ridge_404) ? Call(dep_362, V.Undef, u_406) : ((V)((-0.25)))));
return Call(proj_351, V.Undef, ((V)((50D + (ToNum(r_408) * FdLibm.Sin(ToNum(ff_407)))))), y_403, ((V)((ToNum(r_408) * FdLibm.Cos(ToNum(ff_407))))));
return default;
}, 3, "", true);
gl_366 = new JsStrBuf("");
lob_367 = new JsStrBuf("");
L_368 = Arr();
InvokeC(F_356, "forEach", ref _ic[108], Fn((V _arrowThis416, int _argc409, V o_415, V _a412, V _a413, V _a414, V[] _rest410) => {
double um_417 = 0;
V ym_418 = default;
V fm_419 = default;
V rm_420 = default;
double be_421 = 0;
V az_422 = default;
double g_423 = 0;
Tup n_424 = default;
Tup m_425 = default;
V fz_426 = default;
Tup p0_427 = default;
Tup p1_428 = default;
double sx_429 = 0;
double sy_430 = 0;
V ln_431 = default;
double b_432 = 0;
V ra_433 = default;
V rb_434 = default;
V ea_435 = default;
V eb_436 = default;
V A_437 = default;
V B_438 = default;
V lo_439 = default;
V c_440 = default;
um_417 = 0.45;
ym_418 = Add(y0_359, ((V)(((ToNum(yR_360) - ToNum(y0_359)) * um_417))));
fm_419 = Add(((V)((ToNum(Add(GetC(o_415, "fa", ref _ic[63]), GetC(o_415, "fb", ref _ic[64]))) / 2D))), Call(TW_364, V.Undef, ((V)(um_417))));
rm_420 = Call(rT_358, V.Undef, ym_418);
be_421 = (FdLibm.Atan2(ToNum(Add(Call(dep_362, V.Undef, ((V)(um_417))), ((V)(0.25)))), (ToNum(rm_420) * ToNum(H_357))) * (Truthy(GetC(o_415, "side", ref _ic[65])) ? 1D : (-1D)));
az_422 = Add(fm_419, ((V)(be_421)));
g_423 = FdLibm.Atan(((ToNum(Call(rT_358, V.Undef, Add(ym_418, ((V)(1D))))) - ToNum(Call(rT_358, V.Undef, ((V)((ToNum(ym_418) - 1D)))))) / 2D));
n_424 = new Tup(((V)((FdLibm.Sin(ToNum(az_422)) * FdLibm.Cos(g_423)))), ((V)((-FdLibm.Sin(g_423)))), ((V)((FdLibm.Cos(ToNum(az_422)) * FdLibm.Cos(g_423)))));
m_425 = new Tup(((V)((50D + (ToNum(rm_420) * FdLibm.Sin(ToNum(fm_419)))))), ym_418, ((V)((ToNum(rm_420) * FdLibm.Cos(ToNum(fm_419))))));
fz_426 = Invoke(D_349, "facing", m_425.Get(0), m_425.Get(1), m_425.Get(2), n_424.Get(0), n_424.Get(1), n_424.Get(2));
if (LeN(fz_426, 0.02)) {
if (!SEqN(GetC(o_415, "on", ref _ic[66]), 0D)) {
Set(o_415, "on", ((V)(0D)));
InvokeC(GetC(o_415, "e", ref _ic[67]), "setAttribute", ref _ic[68], ((V)("d")), ((V)("M0 0")));
}
return default;
}
Set(o_415, "on", ((V)(1D)));
p0_427 = CallT(proj_351, V.Undef, m_425.Get(0), m_425.Get(1), m_425.Get(2));
p1_428 = CallT(proj_351, V.Undef, Add(m_425.Get(0), n_424.Get(0)), Add(m_425.Get(1), n_424.Get(1)), Add(m_425.Get(2), n_424.Get(2)));
sx_429 = ((ToNum(p1_428.Get(0)) - ToNum(p0_427.Get(0))) / ToNum(GetC(D_349, "kS", ref _ic[69])));
sy_430 = ((ToNum(p1_428.Get(1)) - ToNum(p0_427.Get(1))) / ToNum(GetC(D_349, "kS", ref _ic[70])));
ln_431 = (((V)(Hypot(sx_429, sy_430, ToNum(fz_426)))) is var _t441 && Truthy(_t441) ? _t441 : ((V)(1D)));
b_432 = ((((sx_429 * ToNum(GetIdx(LV_27, 0D))) + (sy_430 * ToNum(GetIdx(LV_27, 1D)))) + (ToNum(fz_426) * ToNum(GetIdx(LV_27, 2D)))) / ToNum(ln_431));
ra_433 = (SEqN(GetC(o_415, "side", ref _ic[71]), 1D) ? V.True : V.False);
rb_434 = (SEqN(GetC(o_415, "side", ref _ic[72]), 0D) ? V.True : V.False);
ea_435 = (Truthy(ra_433) ? GetC(o_415, "yre", ref _ic[73]) : GetC(o_415, "yge", ref _ic[74]));
eb_436 = (Truthy(rb_434) ? GetC(o_415, "yre", ref _ic[75]) : GetC(o_415, "yge", ref _ic[76]));
A_437 = Arr();
B_438 = Arr();
lo_439 = Arr();
{
double i_442 = 0;
i_442 = 0D;
while (true) {
if (!((i_442 <= 10D))) break;
InvokeC(A_437, "push", ref _ic[78], Call(P3d_365, V.Undef, GetC(o_415, "fa", ref _ic[77]), Add(y0_359, ((V)((((ToNum(ea_435) - ToNum(y0_359)) * i_442) / 10D)))), ra_433));
InvokeC(B_438, "push", ref _ic[80], Call(P3d_365, V.Undef, GetC(o_415, "fb", ref _ic[79]), Add(y0_359, ((V)((((ToNum(eb_436) - ToNum(y0_359)) * i_442) / 10D)))), rb_434));
i_442++;
}
}
{
double i_444 = 0;
i_444 = 1D;
while (true) {
if (!((i_444 <= 5D))) break;
double t_446 = 0;
V f_447 = default;
double s_448 = 0;
V y_449 = default;
V u_450 = default;
double r_451 = 0;
V ff_452 = default;
t_446 = (i_444 / 6D);
f_447 = Add(GetC(o_415, "fa", ref _ic[81]), ((V)(((ToNum(GetC(o_415, "fb", ref _ic[82])) - ToNum(GetC(o_415, "fa", ref _ic[83]))) * t_446))));
s_448 = FdLibm.Sin((((Truthy(GetC(o_415, "side", ref _ic[84])) ? (1D - t_446) : t_446) * System.Math.PI) / 2D));
y_449 = Add(GetC(o_415, "yge", ref _ic[85]), ((V)(((ToNum(GetC(o_415, "yre", ref _ic[86])) - ToNum(GetC(o_415, "yge", ref _ic[87]))) * s_448))));
u_450 = Call(U_363, V.Undef, y_449);
r_451 = ((ToNum(Call(rT_358, V.Undef, y_449)) - 0.25) + (ToNum(Add(Call(dep_362, V.Undef, u_450), ((V)(0.25)))) * s_448));
ff_452 = Add(f_447, Call(TW_364, V.Undef, u_450));
InvokeC(lo_439, "push", ref _ic[88], Call(proj_351, V.Undef, ((V)((50D + (r_451 * FdLibm.Sin(ToNum(ff_452)))))), y_449, ((V)((r_451 * FdLibm.Cos(ToNum(ff_452)))))));
i_444++;
}
}
InvokeC(GetC(o_415, "e", ref _ic[92]), "setAttribute", ref _ic[93], ((V)("d")), Call(polyD_16, V.Undef, InvokeC(A_437, "concat", ref _ic[91], lo_439, InvokeC(InvokeC(B_438, "slice", ref _ic[89]), "reverse", ref _ic[90]))));
c_440 = GetIdx(GetC(PS_350, "PAL", ref _ic[94]), Round((H387((0.3 + (0.95 * b_432)), 0D, 1D) * 24D)));
if (!SEq(GetC(o_415, "c", ref _ic[95]), c_440)) {
Set(o_415, "c", c_440);
InvokeC(GetC(o_415, "e", ref _ic[96]), "setAttribute", ref _ic[97], ((V)("fill")), c_440);
}
if (!(Truthy(GetC(o_415, "side", ref _ic[98])))) {
gl_366.S("M").V(InvokeC(InvokeC(A_437, "map", ref _ic[99], pt_15), "join", ref _ic[100], ((V)("L"))));
}
if (Truthy(GetC(sp_355, "lobe", ref _ic[101]))) {
lob_367.S("M").V(InvokeC(InvokeC(lo_439, "map", ref _ic[103], Fn((V _arrowThis460, int _argc453, V p_459, V _a456, V _a457, V _a458, V[] _rest454) => {
return Call(pt_15, V.Undef, Arr(GetIdx(p_459, 0D), Add(GetIdx(p_459, 1D), ((V)((0.7 * ToNum(GetC(D_349, "kS", ref _ic[102]))))))));
}, 1, "", true)), "join", ref _ic[104], ((V)("L"))));
}
InvokeC(L_368, "push", ref _ic[107], NewObj(3).Put("id", GetC(o_415, "id", ref _ic[105])).Put("e", GetC(o_415, "e", ref _ic[106])).Put("z", Call(Z_352, V.Undef, m_425.Get(0), m_425.Get(1), m_425.Get(2))).V);
return default;
}, 1, "", true));
InvokeC(L_368, "sort", ref _ic[111], Fn((V _arrowThis469, int _argc461, V a_467, V b_468, V _a465, V _a466, V[] _rest462) => {
return ((V)((ToNum(GetC(a_467, "z", ref _ic[109])) - ToNum(GetC(b_468, "z", ref _ic[110])))));
}, 2, "", true));
InvokeC(SN_45, "order", ref _ic[113], GetC(PS_350, "par", ref _ic[112]), L_368);
InvokeC(GetC(PS_350, "ln", ref _ic[114]), "setAttribute", ref _ic[115], ((V)("d")), (((V)(gl_366.Str)) is var _t470 && Truthy(_t470) ? _t470 : ((V)("M0 0"))));
return ((V)(lob_367.Str));
return default;
}, 5, "", true);
SA_31 = Fn((V _arrowThis480, int _argc471, V e_477, V k_478, V v_479, V _a476, V[] _rest472) => {
if (!SEq(GetK(e_477, ((V)(JsStrBuf.Begin().S("_").V(k_478).End()))), v_479)) {
SetK(e_477, ((V)(JsStrBuf.Begin().S("_").V(k_478).End())), v_479);
InvokeC(e_477, "setAttribute", ref _ic[116], k_478, v_479);
}
return default;
}, 3, "", true);
longSet_32 = Fn((V _arrowThis491, int _argc481, V S_487, V sp_488, V par_489, V linePar_490, V[] _rest482) => {
V F_492 = default;
double H_493 = 0;
V u_494 = default;
V LG_495 = default;
V lg_496 = default;
F_492 = Arr();
H_493 = (TAU_9 / (2D * ToNum(GetC(sp_488, "N", ref _ic[117]))));
u_494 = GetC(S_487, "u", ref _ic[118]);
LG_495 = Fn((V _arrowThis505, int _argc497, V id_503, V a_504, V _a501, V _a502, V[] _rest498) => {
return Call(el_14, V.Undef, ((V)("linearGradient")), Object_assign(NewObj(6).Put("id", Add(id_503, u_494)).Put("gradientUnits", ((V)("userSpaceOnUse"))).Put("x1", ((V)(50D))).Put("y1", GetC(sp_488, "y0", ref _ic[119])).Put("x2", ((V)(50D))).Put("y2", GetC(sp_488, "y1", ref _ic[120])).V, (a_504 is var _t506 && Truthy(_t506) ? _t506 : NewObj(0).V)), GetC(S_487, "df", ref _ic[121]));
}, 2, "", true);
{
double k_507 = 0;
k_507 = 0D;
while (true) {
if (!(Lt(((V)(k_507)), GetC(sp_488, "N", ref _ic[122])))) break;
V fg_509 = default;
fg_509 = Add((GetC(sp_488, "ph", ref _ic[123]) is var _t510 && Truthy(_t510) ? _t510 : ((V)(0D))), ((V)(((k_507 * TAU_9) / ToNum(GetC(sp_488, "N", ref _ic[124]))))));
{
double side_511 = 0;
side_511 = 0D;
while (true) {
if (!((side_511 < 2D))) break;
V g_513 = default;
g_513 = Call(LG_495, V.Undef, ((V)(JsStrBuf.Begin().S("lp").N(k_507).S("_").N(side_511).End())));
InvokeC(F_492, "push", ref _ic[128], NewObj(7).Put("side", ((V)(side_511))).Put("fa", (NumTruthy(side_511) ? Add(fg_509, ((V)(H_493))) : fg_509)).Put("fb", (NumTruthy(side_511) ? Add(fg_509, ((V)((2D * H_493)))) : Add(fg_509, ((V)(H_493))))).Put("id", ((V)(JsStrBuf.Begin().S("p").N(k_507).S("_").N(side_511).End()))).Put("g", g_513).Put("st", InvokeC(GetC(sp_488, "SY", ref _ic[126]), "map", ref _ic[127], Fn((V _arrowThis520, int _argc514, V _a516, V _a517, V _a518, V _a519, V[] _rest515) => {
return Call(el_14, V.Undef, ((V)("stop")), NewObj(2).Put("offset", ((V)(0D))).Put("stop-color", GetIdx(GetC(sp_488, "cols", ref _ic[125]), 1D)).V, g_513);
}, 0, "", true))).Put("e", Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", ((V)(JsStrBuf.Begin().S("url(#lp").N(k_507).S("_").N(side_511).V(u_494).S(")").End()))).V, par_489)).V);
side_511++;
}
}
k_507++;
}
}
lg_496 = Call(LG_495, V.Undef, ((V)("lpl")));
InvokeC(GetC(sp_488, "LS", ref _ic[130]), "forEach", ref _ic[131], Fn((V _arrowThis532, int _argc521, V _a523, V _a524, V _a525, V _a526, V[] _rest522) => {
V o_529 = default;
V op_531 = default;
{ V _t527 = ListOf(_a523);
{ V _t528 = GetIdx(_t527, 0D);
o_529 = _t528; }
{ V _t530 = GetIdx(_t527, 1D);
op_531 = _t530; }
}
return Call(el_14, V.Undef, ((V)("stop")), NewObj(3).Put("offset", o_529).Put("stop-color", GetC(sp_488, "lc", ref _ic[129])).Put("stop-opacity", op_531).V, lg_496);
}, 1, "", true));
return NewObj(8).Put("sp", sp_488).Put("F", F_492).Put("H", ((V)(H_493))).Put("par", par_489).Put("lg", lg_496).Put("YS", Array_from(NewObj(1).Put("length", Add(GetC(sp_488, "NY", ref _ic[132]), ((V)(1D)))).V, Fn((V _arrowThis541, int _argc533, V __539, V i_540, V _a537, V _a538, V[] _rest534) => {
return Add(GetC(sp_488, "y0", ref _ic[133]), ((V)((((ToNum(GetC(sp_488, "y1", ref _ic[134])) - ToNum(GetC(sp_488, "y0", ref _ic[135]))) * ToNum(i_540)) / ToNum(GetC(sp_488, "NY", ref _ic[136]))))));
}, 2, "", true))).Put("ln", Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)(JsStrBuf.Begin().S("url(#lpl").V(u_494).S(")").End()))).Put("stroke-width", GetC(sp_488, "lw", ref _ic[137])).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V, (linePar_490 is var _t542 && Truthy(_t542) ? _t542 : GetC(par_489, "parentNode", ref _ic[138])))).Put("PAL", Call(pal_28, V.Undef, GetIdx(GetC(sp_488, "cols", ref _ic[139]), 0D), GetIdx(GetC(sp_488, "cols", ref _ic[140]), 1D), GetIdx(GetC(sp_488, "cols", ref _ic[141]), 2D), ((V)(24D)))).V;
return default;
}, 4, "", true);
longDraw_33 = Fn((V _arrowThis554, int _argc543, V D_549, V PS_550, V proj_551, V Z_552, V[] _rest544) => {
V sp_555 = default;
V F_556 = default;
V H_557 = default;
V YS_558 = default;
V rT_559 = default;
V dep_560 = default;
V SY_561 = default;
V r3_562 = default;
V gT_563 = default;
V X3_564 = default;
JsStrBuf gl_565 = null;
V L_566 = default;
Tup t0_567 = default;
Tup t1_568 = default;
V TW_553 = default;
TW_553 = (_argc543 > 4 ? _rest544[0] : V.Undef);
{ V _t569 = PS_550;
if (_t569.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t569));
{ V _t570 = Get(_t569, "sp");
sp_555 = _t570; }
{ V _t571 = Get(_t569, "F");
F_556 = _t571; }
{ V _t572 = Get(_t569, "H");
H_557 = _t572; }
{ V _t573 = Get(_t569, "YS");
YS_558 = _t573; } }
{ V _t574 = sp_555;
if (_t574.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t574));
{ V _t575 = Get(_t574, "rT");
rT_559 = _t575; }
{ V _t576 = Get(_t574, "dep");
dep_560 = _t576; }
{ V _t577 = Get(_t574, "SY");
SY_561 = _t577; } }
r3_562 = Fn((V _arrowThis585, int _argc578, V v_584, V _a581, V _a582, V _a583, V[] _rest579) => {
return ((V)((Round((ToNum(v_584) * 1000D)) / 1000D)));
}, 1, "", true);
gT_563 = Fn((V _arrowThis593, int _argc586, V y_592, V _a589, V _a590, V _a591, V[] _rest587) => {
return ((V)(FdLibm.Atan(((ToNum(Call(rT_559, V.Undef, Add(y_592, ((V)(1D))))) - ToNum(Call(rT_559, V.Undef, ((V)((ToNum(y_592) - 1D)))))) / 2D))));
}, 1, "", true);
X3_564 = FnTup((V _arrowThis603, int _argc594, V f_600, V y_601, V ridge_602, V _a599, V[] _rest595) => {
V ff_604 = default;
V r_605 = default;
ff_604 = Add(f_600, Call(TW_553, V.Undef, y_601));
r_605 = Add(Call(rT_559, V.Undef, y_601), (Truthy(ridge_602) ? Call(dep_560, V.Undef, y_601) : ((V)((-0.25)))));
return new Tup(((V)((50D + (ToNum(r_605) * FdLibm.Sin(ToNum(ff_604)))))), y_601, ((V)((ToNum(r_605) * FdLibm.Cos(ToNum(ff_604))))));
return default;
}, 3, "", true);
gl_565 = new JsStrBuf("");
L_566 = Arr();
InvokeC(F_556, "forEach", ref _ic[182], Fn((V _arrowThis613, int _argc606, V o_612, V _a609, V _a610, V _a611, V[] _rest607) => {
V vis_614 = default;
V zs_615 = default;
V C_616 = default;
V ra_617 = default;
V A3_618 = default;
V A_619 = default;
V B_620 = default;
V a_621 = default;
V bq_622 = default;
double vx_623 = 0;
double vy_624 = 0;
V vv_625 = default;
double of_626 = 0;
vis_614 = (false ? V.True : V.False);
zs_615 = ((V)(0D));
C_616 = InvokeC(SY_561, "map", ref _ic[148], Fn((V _arrowThis634, int _argc627, V y_633, V _a630, V _a631, V _a632, V[] _rest628) => {
V fm_635 = default;
V rm_636 = default;
double be_637 = 0;
V az_638 = default;
V g_639 = default;
Tup n_640 = default;
Tup m_641 = default;
V fz_642 = default;
V p0_643 = default;
Tup p1_644 = default;
double sx_645 = 0;
double sy_646 = 0;
V ln_647 = default;
double b_648 = 0;
fm_635 = Add(((V)((ToNum(Add(GetC(o_612, "fa", ref _ic[142]), GetC(o_612, "fb", ref _ic[143]))) / 2D))), Call(TW_553, V.Undef, y_633));
rm_636 = Call(rT_559, V.Undef, y_633);
be_637 = (FdLibm.Atan2(ToNum(Add(Call(dep_560, V.Undef, y_633), ((V)(0.25)))), (ToNum(rm_636) * ToNum(H_557))) * (Truthy(GetC(o_612, "side", ref _ic[144])) ? 1D : (-1D)));
az_638 = Add(fm_635, ((V)(be_637)));
g_639 = Call(gT_563, V.Undef, y_633);
n_640 = new Tup(((V)((FdLibm.Sin(ToNum(az_638)) * FdLibm.Cos(ToNum(g_639))))), ((V)((-FdLibm.Sin(ToNum(g_639))))), ((V)((FdLibm.Cos(ToNum(az_638)) * FdLibm.Cos(ToNum(g_639))))));
m_641 = new Tup(((V)((50D + (ToNum(rm_636) * FdLibm.Sin(ToNum(fm_635)))))), y_633, ((V)((ToNum(rm_636) * FdLibm.Cos(ToNum(fm_635))))));
fz_642 = Invoke(D_549, "facing", m_641.Get(0), m_641.Get(1), m_641.Get(2), n_640.Get(0), n_640.Get(1), n_640.Get(2));
if (GtN(fz_642, 0.02)) {
vis_614 = (true ? V.True : V.False);
}
zs_615 = Add(zs_615, Call(Z_552, V.Undef, m_641.Get(0), m_641.Get(1), m_641.Get(2)));
p0_643 = Call(proj_551, V.Undef, m_641.Get(0), m_641.Get(1), m_641.Get(2));
p1_644 = CallT(proj_551, V.Undef, Add(m_641.Get(0), n_640.Get(0)), Add(m_641.Get(1), n_640.Get(1)), Add(m_641.Get(2), n_640.Get(2)));
sx_645 = ((ToNum(p1_644.Get(0)) - ToNum(GetIdx(p0_643, 0D))) / ToNum(GetC(D_549, "kS", ref _ic[145])));
sy_646 = ((ToNum(p1_644.Get(1)) - ToNum(GetIdx(p0_643, 1D))) / ToNum(GetC(D_549, "kS", ref _ic[146])));
ln_647 = (((V)(Hypot(sx_645, sy_646, ToNum(fz_642)))) is var _t649 && Truthy(_t649) ? _t649 : ((V)(1D)));
b_648 = ((((sx_645 * ToNum(GetIdx(LV_27, 0D))) + (sy_646 * ToNum(GetIdx(LV_27, 1D)))) + (ToNum(fz_642) * ToNum(GetIdx(LV_27, 2D)))) / ToNum(ln_647));
return NewObj(2).Put("p", p0_643).Put("c", GetIdx(GetC(PS_550, "PAL", ref _ic[147]), Round((H387((0.3 + (0.95 * b_648)), 0D, 1D) * 24D)))).V;
return default;
}, 1, "", true));
if (!(Truthy(vis_614))) {
if (!SEqN(GetC(o_612, "on", ref _ic[149]), 0D)) {
Set(o_612, "on", ((V)(0D)));
InvokeC(GetC(o_612, "e", ref _ic[150]), "setAttribute", ref _ic[151], ((V)("d")), ((V)("M0 0")));
}
return default;
}
Set(o_612, "on", ((V)(1D)));
ra_617 = (SEqN(GetC(o_612, "side", ref _ic[152]), 1D) ? V.True : V.False);
A3_618 = InvokeC(YS_558, "map", ref _ic[154], FnTup((V _arrowThis657, int _argc650, V y_656, V _a653, V _a654, V _a655, V[] _rest651) => {
return CallT(X3_564, V.Undef, GetC(o_612, "fa", ref _ic[153]), y_656, ra_617);
}, 1, "", true));
A_619 = InvokeC(A3_618, "map", ref _ic[155], Fn((V _arrowThis665, int _argc658, V p_664, V _a661, V _a662, V _a663, V[] _rest659) => {
return Call(proj_551, V.Undef, GetIdx(p_664, 0D), GetIdx(p_664, 1D), GetIdx(p_664, 2D));
}, 1, "", true));
B_620 = InvokeC(YS_558, "map", ref _ic[157], Fn((V _arrowThis673, int _argc666, V y_672, V _a669, V _a670, V _a671, V[] _rest667) => {
Tup p_674 = default;
p_674 = CallT(X3_564, V.Undef, GetC(o_612, "fb", ref _ic[156]), y_672, (!(Truthy(ra_617)) ? V.True : V.False));
return Call(proj_551, V.Undef, p_674.Get(0), p_674.Get(1), p_674.Get(2));
return default;
}, 1, "", true));
InvokeC(GetC(o_612, "e", ref _ic[160]), "setAttribute", ref _ic[161], ((V)("d")), Call(polyD_16, V.Undef, InvokeC(A_619, "concat", ref _ic[159], InvokeC(B_620, "reverse", ref _ic[158]))));
a_621 = GetC(GetIdx(C_616, 0D), "p", ref _ic[162]);
bq_622 = GetC(GetIdx(C_616, (ToNum(GetC(C_616, "length", ref _ic[163])) - 1D)), "p", ref _ic[164]);
vx_623 = (ToNum(GetIdx(bq_622, 0D)) - ToNum(GetIdx(a_621, 0D)));
vy_624 = (ToNum(GetIdx(bq_622, 1D)) - ToNum(GetIdx(a_621, 1D)));
vv_625 = (((V)(((vx_623 * vx_623) + (vy_624 * vy_624)))) is var _t675 && Truthy(_t675) ? _t675 : ((V)(1D)));
Call(SA_31, V.Undef, GetC(o_612, "g", ref _ic[165]), ((V)("x1")), ((V)(H676(ToNum(GetIdx(a_621, 0D))))));
Call(SA_31, V.Undef, GetC(o_612, "g", ref _ic[166]), ((V)("y1")), ((V)(H676(ToNum(GetIdx(a_621, 1D))))));
Call(SA_31, V.Undef, GetC(o_612, "g", ref _ic[167]), ((V)("x2")), ((V)(H676(ToNum(GetIdx(bq_622, 0D))))));
Call(SA_31, V.Undef, GetC(o_612, "g", ref _ic[168]), ((V)("y2")), ((V)(H676(ToNum(GetIdx(bq_622, 1D))))));
of_626 = 0D;
InvokeC(C_616, "forEach", ref _ic[174], Fn((V _arrowThis685, int _argc677, V s_683, V i_684, V _a681, V _a682, V[] _rest678) => {
of_626 = Max(of_626, H387(((((ToNum(GetIdx(GetC(s_683, "p", ref _ic[169]), 0D)) - ToNum(GetIdx(a_621, 0D))) * vx_623) + ((ToNum(GetIdx(GetC(s_683, "p", ref _ic[170]), 1D)) - ToNum(GetIdx(a_621, 1D))) * vy_624)) / ToNum(vv_625)), 0D, 1D));
Call(SA_31, V.Undef, GetK(GetC(o_612, "st", ref _ic[171]), i_684), ((V)("offset")), ((V)(H676(of_626))));
Call(SA_31, V.Undef, GetK(GetC(o_612, "st", ref _ic[172]), i_684), ((V)("stop-color")), GetC(s_683, "c", ref _ic[173]));
return default;
}, 2, "", true));
if (!(Truthy(GetC(o_612, "side", ref _ic[175])))) {
gl_565.V(Call(runs_21, V.Undef, A_619, InvokeC(A3_618, "map", ref _ic[177], Fn((V _arrowThis694, int _argc686, V p_692, V i_693, V _a690, V _a691, V[] _rest687) => {
V ff_695 = default;
V g_696 = default;
ff_695 = Add(GetC(o_612, "fa", ref _ic[176]), Call(TW_553, V.Undef, GetK(YS_558, i_693)));
g_696 = Call(gT_563, V.Undef, GetK(YS_558, i_693));
return (GtN(Invoke(D_549, "facing", GetIdx(p_692, 0D), GetIdx(p_692, 1D), GetIdx(p_692, 2D), ((V)((FdLibm.Sin(ToNum(ff_695)) * FdLibm.Cos(ToNum(g_696))))), ((V)((-FdLibm.Sin(ToNum(g_696))))), ((V)((FdLibm.Cos(ToNum(ff_695)) * FdLibm.Cos(ToNum(g_696)))))), 0.05) ? V.True : V.False);
return default;
}, 2, "", true))));
}
InvokeC(L_566, "push", ref _ic[181], NewObj(3).Put("id", GetC(o_612, "id", ref _ic[178])).Put("e", GetC(o_612, "e", ref _ic[179])).Put("z", ((V)((ToNum(zs_615) / ToNum(GetC(SY_561, "length", ref _ic[180])))))).V);
return default;
}, 1, "", true));
InvokeC(L_566, "sort", ref _ic[185], Fn((V _arrowThis705, int _argc697, V a_703, V b_704, V _a701, V _a702, V[] _rest698) => {
return ((V)((ToNum(GetC(a_703, "z", ref _ic[183])) - ToNum(GetC(b_704, "z", ref _ic[184])))));
}, 2, "", true));
InvokeC(SN_45, "order", ref _ic[187], GetC(PS_550, "par", ref _ic[186]), L_566);
InvokeC(GetC(PS_550, "ln", ref _ic[188]), "setAttribute", ref _ic[189], ((V)("d")), (((V)(gl_565.Str)) is var _t706 && Truthy(_t706) ? _t706 : ((V)("M0 0"))));
t0_567 = CallT(proj_551, V.Undef, ((V)(50D)), GetC(sp_555, "y0", ref _ic[190]), ((V)(0D)));
t1_568 = CallT(proj_551, V.Undef, ((V)(50D)), GetC(sp_555, "y1", ref _ic[191]), ((V)(0D)));
Call(SA_31, V.Undef, GetC(PS_550, "lg", ref _ic[192]), ((V)("x1")), ((V)(H676(ToNum(t0_567.Get(0))))));
Call(SA_31, V.Undef, GetC(PS_550, "lg", ref _ic[193]), ((V)("y1")), ((V)(H676(ToNum(t0_567.Get(1))))));
Call(SA_31, V.Undef, GetC(PS_550, "lg", ref _ic[194]), ((V)("x2")), ((V)(H676(ToNum(t1_568.Get(0))))));
Call(SA_31, V.Undef, GetC(PS_550, "lg", ref _ic[195]), ((V)("y2")), ((V)(H676(ToNum(t1_568.Get(1))))));
return default;
}, 5, "", true);
resample_34 = Fn((V _arrowThis715, int _argc707, V Q_713, V n_714, V _a711, V _a712, V[] _rest708) => {
V L_716 = default;
V tot_717 = default;
V @out_718 = default;
double j_719 = 0;
L_716 = Arr(((V)(0D)));
{
double i_720 = 0;
i_720 = 1D;
while (true) {
if (!(Le(((V)(i_720)), GetC(Q_713, "length", ref _ic[196])))) break;
V a_722 = default;
V b_723 = default;
a_722 = GetIdx(Q_713, (i_720 - 1D));
b_723 = GetIdx(Q_713, (i_720 % ToNum(GetC(Q_713, "length", ref _ic[197]))));
InvokeC(L_716, "push", ref _ic[198], Add(GetIdx(L_716, (i_720 - 1D)), ((V)(Hypot((ToNum(GetIdx(b_723, 0D)) - ToNum(GetIdx(a_722, 0D))), (ToNum(GetIdx(b_723, 1D)) - ToNum(GetIdx(a_722, 1D))))))));
i_720++;
}
}
tot_717 = GetIdx(L_716, (ToNum(GetC(L_716, "length", ref _ic[199])) - 1D));
@out_718 = Arr();
j_719 = 0D;
{
double k_724 = 0;
k_724 = 0D;
while (true) {
if (!(Lt(((V)(k_724)), n_714))) break;
double s_726 = 0;
V a_727 = default;
V b_728 = default;
double u_729 = 0;
s_726 = ((ToNum(tot_717) * k_724) / ToNum(n_714));
while (LtN(GetIdx(L_716, (j_719 + 1D)), s_726)) {
j_719++;
}
a_727 = GetIdx(Q_713, j_719);
b_728 = GetIdx(Q_713, ((j_719 + 1D) % ToNum(GetC(Q_713, "length", ref _ic[200]))));
u_729 = ((s_726 - ToNum(GetIdx(L_716, j_719))) / ToNum((((V)((ToNum(GetIdx(L_716, (j_719 + 1D))) - ToNum(GetIdx(L_716, j_719))))) is var _t730 && Truthy(_t730) ? _t730 : ((V)(1D)))));
InvokeC(@out_718, "push", ref _ic[201], Arr(Add(GetIdx(a_727, 0D), ((V)(((ToNum(GetIdx(b_728, 0D)) - ToNum(GetIdx(a_727, 0D))) * u_729)))), Add(GetIdx(a_727, 1D), ((V)(((ToNum(GetIdx(b_728, 1D)) - ToNum(GetIdx(a_727, 1D))) * u_729))))));
k_724++;
}
}
return @out_718;
return default;
}, 2, "", true);
inside_35 = Fn(Natives.InsideFn, 3, "inside", true);
segDist_36 = Fn(Natives.SegDistFn, 3, "segDist", true);
sdist_37 = Fn((V _arrowThis740, int _argc731, V O_737, V x_738, V y_739, V _a736, V[] _rest732) => {
return ((V)(((Truthy(Call(inside_35, V.Undef, O_737, x_738, y_739)) ? 1D : (-1D)) * ToNum(Call(segDist_36, V.Undef, O_737, x_738, y_739)))));
}, 3, "", true);
HWC_38 = New(G("Map"));
halfW_39 = Fn((V _arrowThis749, int _argc741, V O_747, V y_748, V _a745, V _a746, V[] _rest742) => {
V m_750 = default;
V v_751 = default;
m_750 = InvokeC(HWC_38, "get", ref _ic[202], O_747);
if (!(Truthy(m_750))) {
if (GtN(GetC(HWC_38, "size", ref _ic[203]), 64D)) {
InvokeC(HWC_38, "clear", ref _ic[204]);
}
m_750 = New(G("Map"));
InvokeC(HWC_38, "set", ref _ic[205], O_747, m_750);
}
v_751 = InvokeC(m_750, "get", ref _ic[206], y_748);
if (SEq(v_751, V.Undef)) {
v_751 = Call(halfW0_40, V.Undef, O_747, y_748);
if (LtN(GetC(m_750, "size", ref _ic[207]), 4096D)) {
InvokeC(m_750, "set", ref _ic[208], y_748, v_751);
}
}
return v_751;
return default;
}, 2, "", true);
halfW0_40 = Fn((V _arrowThis760, int _argc752, V O_758, V y_759, V _a756, V _a757, V[] _rest753) => {
V lo_761 = default;
V hi_762 = default;
lo_761 = ((V)(1000000000D));
hi_762 = ((V)((-1000000000D)));
{
double i_763 = 0;
i_763 = 0D;
while (true) {
if (!(Lt(((V)(i_763)), GetC(O_758, "length", ref _ic[209])))) break;
V a_765 = default;
V b_766 = default;
a_765 = GetIdx(O_758, i_763);
b_766 = GetIdx(O_758, ((i_763 + 1D) % ToNum(GetC(O_758, "length", ref _ic[210]))));
if (((((ToNum(GetIdx(a_765, 1D)) - ToNum(y_759)) * (ToNum(GetIdx(b_766, 1D)) - ToNum(y_759))) <= 0D) && !SEq(GetIdx(a_765, 1D), GetIdx(b_766, 1D)))) {
V x_767 = default;
x_767 = Add(GetIdx(a_765, 0D), ((V)((((ToNum(GetIdx(b_766, 0D)) - ToNum(GetIdx(a_765, 0D))) * (ToNum(y_759) - ToNum(GetIdx(a_765, 1D)))) / (ToNum(GetIdx(b_766, 1D)) - ToNum(GetIdx(a_765, 1D)))))));
if (Lt(x_767, lo_761)) {
lo_761 = x_767;
}
if (Gt(x_767, hi_762)) {
hi_762 = x_767;
}
}
i_763++;
}
}
return ((V)((Lt(hi_762, lo_761) ? 0D : ((ToNum(hi_762) - ToNum(lo_761)) / 2D))));
return default;
}, 2, "", true);
offset_41 = Fn((V _arrowThis776, int _argc768, V O_774, V b_775, V _a772, V _a773, V[] _rest769) => {
V n_777 = default;
if (!(Truthy(b_775))) {
return O_774;
}
n_777 = GetC(O_774, "length", ref _ic[211]);
return InvokeC(O_774, "map", ref _ic[212], FnTup((V _arrowThis786, int _argc778, V p_784, V i_785, V _a782, V _a783, V[] _rest779) => {
V a_787 = default;
V c_788 = default;
double tx_789 = 0;
double ty_790 = 0;
V L_791 = default;
double nx_792 = 0;
double ny_793 = 0;
a_787 = GetIdx(O_774, (ToNum(Add(((V)((ToNum(i_785) - 1D))), n_777)) % ToNum(n_777)));
c_788 = GetIdx(O_774, (ToNum(Add(i_785, ((V)(1D)))) % ToNum(n_777)));
tx_789 = (ToNum(GetIdx(c_788, 0D)) - ToNum(GetIdx(a_787, 0D)));
ty_790 = (ToNum(GetIdx(c_788, 1D)) - ToNum(GetIdx(a_787, 1D)));
L_791 = (((V)(Hypot(tx_789, ty_790))) is var _t794 && Truthy(_t794) ? _t794 : ((V)(1D)));
nx_792 = ((-ty_790) / ToNum(L_791));
ny_793 = (tx_789 / ToNum(L_791));
if (!(Truthy(Call(inside_35, V.Undef, O_774, Add(GetIdx(p_784, 0D), ((V)((nx_792 * 0.4)))), Add(GetIdx(p_784, 1D), ((V)((ny_793 * 0.4)))))))) {
nx_792 = (-nx_792);
ny_793 = (-ny_793);
}
return new Tup(Add(GetIdx(p_784, 0D), ((V)((nx_792 * ToNum(b_775))))), Add(GetIdx(p_784, 1D), ((V)((ny_793 * ToNum(b_775))))));
return default;
}, 2, "", true));
return default;
}, 2, "", true);
pillowRings_42 = Fn((V _arrowThis805, int _argc795, V O_801, V T_802, V b_803, V K_804, V[] _rest796) => {
V R_806 = default;
R_806 = Arr();
{
double k_807 = 0;
k_807 = 0D;
while (true) {
if (!(Le(((V)(k_807)), K_804))) break;
double th_809 = 0;
th_809 = (((k_807 / ToNum(K_804)) * System.Math.PI) / 2D);
InvokeC(R_806, "push", ref _ic[213], NewObj(2).Put("z", ((V)((ToNum(T_802) * FdLibm.Sin(th_809))))).Put("Q", Call(offset_41, V.Undef, O_801, ((V)((ToNum(b_803) * (1D - FdLibm.Cos(th_809))))))).V);
k_807++;
}
}
return R_806;
return default;
}, 4, "", true);
pillowZ_43 = Fn((V _arrowThis819, int _argc810, V O_816, V T_817, V b_818, V _a815, V[] _rest811) => {
return Fn((V _arrowThis828, int _argc820, V x_826, V y_827, V _a824, V _a825, V[] _rest821) => {
V d_829 = default;
double u_830 = 0;
d_829 = Call(sdist_37, V.Undef, O_816, x_826, y_827);
if (LeN(d_829, 0D)) {
return ((V)(0D));
}
u_830 = Min(1D, (ToNum(d_829) / ToNum(b_818)));
return ((V)((ToNum(T_817) * System.Math.Sqrt((1D - ((1D - u_830) * (1D - u_830)))))));
return default;
}, 2, "", true);
}, 3, "", true);
MODELS_44 = NewObj(0).V;
SN_45 = Set(G("window"), "SN3D", NewObj(2).Put("MODELS", MODELS_44).Put("h", NewObj(25).Put("el", el_14).Put("pt", pt_15).Put("polyD", polyD_16).Put("polyW", polyW_18).Put("circD", circD_19).Put("ellD", ellD_20).Put("runs", runs_21).Put("resample", resample_34).Put("inside", inside_35).Put("sdist", sdist_37).Put("halfW", halfW_39).Put("offset", offset_41).Put("pillowRings", pillowRings_42).Put("pillowZ", pillowZ_43).Put("clamp", clamp_12).Put("SM", SM_13).Put("r2", r2_11).Put("rnd", rnd_22).Put("subs", subs_23).Put("decD", decD_26).Put("pal", pal_28).Put("pleatSet", pleatSet_29).Put("pleatDraw", pleatDraw_30).Put("longSet", longSet_32).Put("longDraw", longDraw_33).V).V);
Set(SN_45, "setup", Fn((V _arrowThis838, int _argc831, V c_837, V _a834, V _a835, V _a836, V[] _rest832) => {
try {
InvokeC(SN_45, "setup0", ref _ic[214], c_837);
} catch (System.Exception _ex839) {
V e_840 = default;
e_840 = Caught(_ex839);
InvokeC(Set(G("window"), "__SNERR", (GetC(G("window"), "__SNERR", ref _ic[217]) is var _t842 && Truthy(_t842) ? _t842 : Arr())), "push", ref _ic[218], ((V)(JsStrBuf.Begin().S("setup ").V(GetC(c_837, "key", ref _ic[215])).S(" ").V((e_840 is var _t841 && !Truthy(_t841) ? _t841 : GetC(e_840, "message", ref _ic[216]))).End())));
InvokeC(G("console"), "error", ref _ic[221], ((V)("SN3D setup")), GetC(c_837, "key", ref _ic[219]), (e_840 is var _t843 && !Truthy(_t843) ? _t843 : GetC(e_840, "stack", ref _ic[220])));
}
return default;
}, 1, "", true));
Set(SN_45, "setup0", Fn((V _arrowThis851, int _argc844, V c_850, V _a847, V _a848, V _a849, V[] _rest845) => {
V I_852 = default;
V key_853 = default;
V art_854 = default;
V items_855 = default;
V headA_856 = default;
V H_857 = default;
V M_858 = default;
V sk_859 = default;
V par_860 = default;
V df_861 = default;
V dOf_862 = default;
V fOf_863 = default;
V sOf_864 = default;
V S_865 = default;
V B_866 = default;
{ V _t867 = c_850;
if (_t867.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t867));
{ V _t868 = Get(_t867, "I");
I_852 = _t868; }
{ V _t869 = Get(_t867, "key");
key_853 = _t869; }
{ V _t870 = Get(_t867, "art");
art_854 = _t870; }
{ V _t871 = Get(_t867, "items");
items_855 = _t871; }
{ V _t872 = Get(_t867, "headA");
headA_856 = _t872; }
{ V _t873 = Get(_t867, "H");
H_857 = _t873; } }
M_858 = GetK(MODELS_44, key_853);
if ((!(Truthy(M_858)) || !(Truthy(headA_856)))) {
return default;
}
sk_859 = GetC(headA_856, "q", ref _ic[222]);
par_860 = GetC(GetC(sk_859, "e", ref _ic[223]), "parentNode", ref _ic[224]);
df_861 = (InvokeC(art_854, "querySelector", ref _ic[225], ((V)("defs"))) is var _t874 && Truthy(_t874) ? _t874 : InvokeC(art_854, "insertBefore", ref _ic[227], Call(el_14, V.Undef, ((V)("defs")), NewObj(0).V), GetC(art_854, "firstChild", ref _ic[226])));
dOf_862 = Fn((V _arrowThis882, int _argc875, V q_881, V _a878, V _a879, V _a880, V[] _rest876) => {
return (InvokeC(GetC(q_881, "e", ref _ic[228]), "getAttribute", ref _ic[229], ((V)("d"))) is var _t883 && Truthy(_t883) ? _t883 : ((V)("")));
}, 1, "", true);
fOf_863 = Fn((V _arrowThis891, int _argc884, V q_890, V _a887, V _a888, V _a889, V[] _rest885) => {
return ((InvokeC(GetC(q_890, "e", ref _ic[230]), "getAttribute", ref _ic[231], ((V)("fill"))) is var _t894 && Truthy(_t894) ? _t894 : ((GetC(GetC(q_890, "e", ref _ic[232]), "parentNode", ref _ic[233]) is var _t892 && !Truthy(_t892) ? _t892 : GetC(GetC(GetC(q_890, "e", ref _ic[234]), "parentNode", ref _ic[235]), "getAttribute", ref _ic[236])) is var _t893 && !Truthy(_t893) ? _t893 : InvokeC(GetC(GetC(q_890, "e", ref _ic[237]), "parentNode", ref _ic[238]), "getAttribute", ref _ic[239], ((V)("fill"))))) is var _t895 && Truthy(_t895) ? _t895 : ((V)("")));
}, 1, "", true);
sOf_864 = Fn((V _arrowThis903, int _argc896, V q_902, V _a899, V _a900, V _a901, V[] _rest897) => {
return ((InvokeC(GetC(q_902, "e", ref _ic[240]), "getAttribute", ref _ic[241], ((V)("stroke"))) is var _t906 && Truthy(_t906) ? _t906 : ((GetC(GetC(q_902, "e", ref _ic[242]), "parentNode", ref _ic[243]) is var _t904 && !Truthy(_t904) ? _t904 : GetC(GetC(GetC(q_902, "e", ref _ic[244]), "parentNode", ref _ic[245]), "getAttribute", ref _ic[246])) is var _t905 && !Truthy(_t905) ? _t905 : InvokeC(GetC(GetC(q_902, "e", ref _ic[247]), "parentNode", ref _ic[248]), "getAttribute", ref _ic[249], ((V)("stroke"))))) is var _t907 && Truthy(_t907) ? _t907 : ((V)("")));
}, 1, "", true);
S_865 = NewObj(25).Put("I", I_852).Put("key", key_853).Put("art", art_854).Put("items", items_855).Put("headA", headA_856).Put("H", H_857).Put("sk", sk_859).Put("par", par_860).Put("df", df_861).Put("u", GetC(I_852, "u", ref _ic[250])).Put("HX", GetC(headA_856, "cx", ref _ic[251])).Put("HY", GetC(headA_856, "cy", ref _ic[252])).Put("d", dOf_862).Put("f", fOf_863).Put("s", sOf_864).Put("el", el_14).Put("hide", Fn((V _arrowThis915, int _argc908, V pred_914, V _a911, V _a912, V _a913, V[] _rest909) => {
return InvokeC(items_855, "filter", ref _ic[256], Fn((V _arrowThis923, int _argc916, V q_922, V _a919, V _a920, V _a921, V[] _rest917) => {
if (((SEq(q_922, sk_859) || SEqS(GetC(q_922, "role", ref _ic[253]), "xHide")) || !(Truthy(Call(pred_914, V.Undef, q_922))))) {
return (false ? V.True : V.False);
}
Set(q_922, "role", ((V)("xHide")));
Set(GetC(GetC(q_922, "e", ref _ic[254]), "style", ref _ic[255]), "display", ((V)("none")));
return (true ? V.True : V.False);
return default;
}, 1, "", true));
}, 1, "hide", true)).Put("path", Fn((V _arrowThis933, int _argc924, V a_930, V p_931, V before_932, V _a929, V[] _rest925) => {
return Call(el_14, V.Undef, ((V)("path")), a_930, (p_931 is var _t934 && Truthy(_t934) ? _t934 : GetC(S_865, "LG", ref _ic[257])), before_932);
}, 3, "path", true)).Put("g", Fn((V _arrowThis943, int _argc935, V p_941, V before_942, V _a939, V _a940, V[] _rest936) => {
return Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, (p_941 is var _t944 && Truthy(_t944) ? _t944 : GetC(S_865, "LG", ref _ic[258])), before_942);
}, 2, "g", true)).Put("outline", Fn((V _arrowThis953, int _argc945, V q_951, V n_952, V _a949, V _a950, V[] _rest946) => {
return Call(resample_34, V.Undef, InvokeC(InvokeC(H_857, "flat", ref _ic[260], GetC(q_951, "segs", ref _ic[259]), ((V)(8D))), "filter", ref _ic[261], Fn((V _arrowThis963, int _argc954, V p_960, V i_961, V A_962, V _a959, V[] _rest955) => {
return ((!(Truthy(i_961)) || (Hypot((ToNum(GetIdx(p_960, 0D)) - ToNum(GetIdx(GetIdx(A_962, (ToNum(i_961) - 1D)), 0D))), (ToNum(GetIdx(p_960, 1D)) - ToNum(GetIdx(GetIdx(A_962, (ToNum(i_961) - 1D)), 1D)))) > 0.01)) ? V.True : V.False);
}, 3, "", true)), (n_952 is var _t964 && Truthy(_t964) ? _t964 : ((V)(64D))));
}, 2, "outline", true)).Put("rgrad", Fn((V _arrowThis974, int _argc965, V id_971, V st_972, V o_973, V _a970, V[] _rest966) => {
V g_975 = default;
g_975 = Call(el_14, V.Undef, ((V)("radialGradient")), Object_assign(NewObj(4).Put("id", Add(id_971, GetC(I_852, "u", ref _ic[262]))).Put("cx", ((V)("38%"))).Put("cy", ((V)("30%"))).Put("r", ((V)("75%"))).V, (o_973 is var _t976 && Truthy(_t976) ? _t976 : NewObj(0).V)), df_861);
InvokeC(st_972, "forEach", ref _ic[263], Fn((V _arrowThis990, int _argc977, V _a979, V _a980, V _a981, V _a982, V[] _rest978) => {
V of_985 = default;
V cl_987 = default;
V op_989 = default;
{ V _t983 = ListOf(_a979);
{ V _t984 = GetIdx(_t983, 0D);
of_985 = _t984; }
{ V _t986 = GetIdx(_t983, 1D);
cl_987 = _t986; }
{ V _t988 = GetIdx(_t983, 2D);
op_989 = _t988; }
}
return Call(el_14, V.Undef, ((V)("stop")), (!op_989.IsNullish ? NewObj(3).Put("offset", of_985).Put("stop-color", cl_987).Put("stop-opacity", op_989).V : NewObj(2).Put("offset", of_985).Put("stop-color", cl_987).V), g_975);
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("url(#").V(id_971).V(GetC(I_852, "u", ref _ic[264])).S(")").End()));
return default;
}, 3, "rgrad", true)).Put("lgrad", Fn((V _arrowThis1000, int _argc991, V id_997, V st_998, V o_999, V _a996, V[] _rest992) => {
V g_1001 = default;
g_1001 = Call(el_14, V.Undef, ((V)("linearGradient")), Object_assign(NewObj(5).Put("id", Add(id_997, GetC(I_852, "u", ref _ic[265]))).Put("x1", ((V)(0D))).Put("y1", ((V)(0D))).Put("x2", ((V)(1D))).Put("y2", ((V)(0D))).V, (o_999 is var _t1002 && Truthy(_t1002) ? _t1002 : NewObj(0).V)), df_861);
InvokeC(st_998, "forEach", ref _ic[266], Fn((V _arrowThis1016, int _argc1003, V _a1005, V _a1006, V _a1007, V _a1008, V[] _rest1004) => {
V of_1011 = default;
V cl_1013 = default;
V op_1015 = default;
{ V _t1009 = ListOf(_a1005);
{ V _t1010 = GetIdx(_t1009, 0D);
of_1011 = _t1010; }
{ V _t1012 = GetIdx(_t1009, 1D);
cl_1013 = _t1012; }
{ V _t1014 = GetIdx(_t1009, 2D);
op_1015 = _t1014; }
}
return Call(el_14, V.Undef, ((V)("stop")), (!op_1015.IsNullish ? NewObj(3).Put("offset", of_1011).Put("stop-color", cl_1013).Put("stop-opacity", op_1015).V : NewObj(2).Put("offset", of_1011).Put("stop-color", cl_1013).V), g_1001);
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("url(#").V(id_997).V(GetC(I_852, "u", ref _ic[267])).S(")").End()));
return default;
}, 3, "lgrad", true)).Put("clip", Fn((V _arrowThis1024, int _argc1017, V id_1023, V _a1020, V _a1021, V _a1022, V[] _rest1018) => {
V cp_1025 = default;
cp_1025 = Call(el_14, V.Undef, ((V)("clipPath")), NewObj(1).Put("id", Add(id_1023, GetC(I_852, "u", ref _ic[268]))).V, df_861);
return NewObj(2).Put("p", Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("d", ((V)("M0 0"))).V, cp_1025)).Put("url", ((V)(JsStrBuf.Begin().S("url(#").V(id_1023).V(GetC(I_852, "u", ref _ic[269])).S(")").End()))).V;
return default;
}, 1, "clip", true)).Put("dk", Fn((V _arrowThis1034, int _argc1026, V q_1032, V k_1033, V _a1030, V _a1031, V[] _rest1027) => {
return (!(!(Truthy((GetC(GetC(q_1032, "e", ref _ic[270]), "closest", ref _ic[271]) is var _t1035 && !Truthy(_t1035) ? _t1035 : InvokeC(GetC(q_1032, "e", ref _ic[272]), "closest", ref _ic[273], ((V)((Truthy(k_1033) ? JsStrBuf.Begin().S("[data-k=\"").V(k_1033).S("\"]").End() : "[data-k]")))))))) ? V.True : V.False);
}, 2, "dk", true)).Put("decals", Fn((V _arrowThis1044, int _argc1036, V pred_1042, V par_1043, V _a1040, V _a1041, V[] _rest1037) => {
return InvokeC(InvokeC(S_865, "hide", ref _ic[279], pred_1042), "map", ref _ic[280], Fn((V _arrowThis1052, int _argc1045, V q_1051, V _a1048, V _a1049, V _a1050, V[] _rest1046) => {
V a_1053 = default;
a_1053 = NewObj(0).V;
InvokeC(DA_24, "forEach", ref _ic[275], Fn((V _arrowThis1061, int _argc1054, V k_1060, V _a1057, V _a1058, V _a1059, V[] _rest1055) => {
V v_1062 = default;
v_1062 = Call(inh_25, V.Undef, GetC(q_1051, "e", ref _ic[274]), k_1060);
if (!v_1062.IsNullish) {
SetK(a_1053, k_1060, v_1062);
}
return default;
}, 1, "", true));
if (GetC(a_1053, "fill", ref _ic[276]).IsNullish) {
Set(a_1053, "fill", ((V)("#000")));
}
return NewObj(3).Put("e", Call(el_14, V.Undef, ((V)("path")), a_1053, (par_1043 is var _t1063 && Truthy(_t1063) ? _t1063 : GetC(S_865, "LG", ref _ic[277])))).Put("L", Call(subs_23, V.Undef, GetC(q_1051, "segs", ref _ic[278]), ((V)(6D)))).Put("q", q_1051).V;
return default;
}, 1, "", true));
}, 2, "decals", true)).V;
Set(S_865, "gB", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, par_860, GetC(sk_859, "e", ref _ic[281])));
Set(S_865, "LG", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, par_860, GetC(GetC(sk_859, "e", ref _ic[282]), "nextSibling", ref _ic[283])));
B_866 = Set(I_852, "bk", Object_assign(NewObj(10).Put("kind", key_853).Put("sn", ((V)(1D))).Put("bodyG", GetC(c_850, "bodyG", ref _ic[284])).Put("d", ((V)(""))).Put("ya", ((V)(30D))).Put("yb", ((V)(90D))).Put("rx", ((V)(30D))).Put("rT", Fn((V _arrowThis1070, int _argc1064, V _a1066, V _a1067, V _a1068, V _a1069, V[] _rest1065) => {
return ((V)(20D));
}, 0, "rT", true)).Put("S", S_865).Put("M", M_858).V, (InvokeC(M_858, "setup", ref _ic[285], S_865) is var _t1071 && Truthy(_t1071) ? _t1071 : NewObj(0).V)));
if (Truthy(GetC(B_866, "zE", ref _ic[286]))) {
Set(I_852, "zE", GetC(B_866, "zE", ref _ic[287]));
}
return default;
}, 1, "", true));
Set(SN_45, "draw", Fn((V _arrowThis1079, int _argc1072, V c_1078, V _a1075, V _a1076, V _a1077, V[] _rest1073) => {
try {
InvokeC(SN_45, "draw0", ref _ic[288], c_1078);
} catch (System.Exception _ex1080) {
V e_1081 = default;
e_1081 = Caught(_ex1080);
if (!(Truthy(GetC(SN_45, "err", ref _ic[289])))) {
Set(SN_45, "err", ((V)(1D)));
InvokeC(Set(G("window"), "__SNERR", (GetC(G("window"), "__SNERR", ref _ic[296]) is var _t1084 && Truthy(_t1084) ? _t1084 : Arr())), "push", ref _ic[297], ((V)(JsStrBuf.Begin().S("draw ").V((GetC(GetC(c_1078, "I", ref _ic[290]), "bk", ref _ic[291]) is var _t1082 && !Truthy(_t1082) ? _t1082 : GetC(GetC(GetC(c_1078, "I", ref _ic[292]), "bk", ref _ic[293]), "kind", ref _ic[294]))).S(" ").V((e_1081 is var _t1083 && !Truthy(_t1083) ? _t1083 : GetC(e_1081, "message", ref _ic[295]))).End())));
InvokeC(G("console"), "error", ref _ic[304], ((V)("SN3D draw")), (GetC(GetC(c_1078, "I", ref _ic[298]), "bk", ref _ic[299]) is var _t1085 && !Truthy(_t1085) ? _t1085 : GetC(GetC(GetC(c_1078, "I", ref _ic[300]), "bk", ref _ic[301]), "kind", ref _ic[302])), (e_1081 is var _t1086 && !Truthy(_t1086) ? _t1086 : GetC(e_1081, "stack", ref _ic[303])));
}
}
return default;
}, 1, "", true));
Set(SN_45, "draw0", Fn((V _arrowThis1094, int _argc1087, V c_1093, V _a1090, V _a1091, V _a1092, V[] _rest1088) => {
V I_1095 = default;
V P_1096 = default;
V now_1097 = default;
V sph_1098 = default;
V sphZ_1099 = default;
V glob_1100 = default;
V H_1101 = default;
V HY_1102 = default;
V B_1103 = default;
V M_1104 = default;
V dt_1105 = default;
double ts_1106 = 0;
double tg_1107 = 0;
double ly_1108 = 0;
V Q_1109 = default;
Tup g0_1110 = default;
Tup g1_1111 = default;
V D_1112 = default;
{ V _t1113 = c_1093;
if (_t1113.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1113));
{ V _t1114 = Get(_t1113, "I");
I_1095 = _t1114; }
{ V _t1115 = Get(_t1113, "P");
P_1096 = _t1115; }
{ V _t1116 = Get(_t1113, "now");
now_1097 = _t1116; }
{ V _t1117 = Get(_t1113, "sph");
sph_1098 = _t1117; }
{ V _t1118 = Get(_t1113, "sphZ");
sphZ_1099 = _t1118; }
{ V _t1119 = Get(_t1113, "glob");
glob_1100 = _t1119; }
{ V _t1120 = Get(_t1113, "H");
H_1101 = _t1120; }
{ V _t1121 = Get(_t1113, "HY");
HY_1102 = _t1121; } }
B_1103 = GetC(I_1095, "bk", ref _ic[305]);
M_1104 = (B_1103 is var _t1122 && !Truthy(_t1122) ? _t1122 : GetC(B_1103, "M", ref _ic[306]));
if (!(Truthy(M_1104))) {
return default;
}
dt_1105 = (GetC(c_1093, "dtS", ref _ic[307]) is var _t1123 && Truthy(_t1123) ? _t1123 : ((V)(0.016)));
ts_1106 = (ToNum(now_1097) / 1000D);
tg_1107 = ((((ToNum(GetC(P_1096, "x", ref _ic[308])) * 1.4) + (ToNum(GetC(P_1096, "tilt", ref _ic[309])) * 0.5)) + (ToNum(GetC(P_1096, "lean", ref _ic[310])) * 1.5)) + (ToNum(GetC(P_1096, "turn", ref _ic[311])) * 12D));
ly_1108 = (ToNum(GetC(P_1096, "lift", ref _ic[312])) - (ToNum(GetC(c_1093, "sq", ref _ic[313])) * 8D));
Q_1109 = (GetC(B_1103, "__q", ref _ic[314]) is var _t1124 && Truthy(_t1124) ? _t1124 : Set(B_1103, "__q", NewObj(4).Put("p", ((V)(tg_1107))).Put("v", ((V)(0D))).Put("l", ((V)(ly_1108))).Put("lv", ((V)(0D))).V));
OpSet(Q_1109, "v", 0, ((V)(((((tg_1107 - ToNum(GetC(Q_1109, "p", ref _ic[315]))) * 120D) - (ToNum(GetC(Q_1109, "v", ref _ic[316])) * 7D)) * ToNum(dt_1105)))));
OpSet(Q_1109, "p", 0, ((V)((ToNum(GetC(Q_1109, "v", ref _ic[317])) * ToNum(dt_1105)))));
OpSet(Q_1109, "lv", 0, ((V)(((((ly_1108 - ToNum(GetC(Q_1109, "l", ref _ic[318]))) * 140D) - (ToNum(GetC(Q_1109, "lv", ref _ic[319])) * 7.5)) * ToNum(dt_1105)))));
OpSet(Q_1109, "l", 0, ((V)((ToNum(GetC(Q_1109, "lv", ref _ic[320])) * ToNum(dt_1105)))));
g0_1110 = CallT(glob_1100, V.Undef, ((V)(40D)), HY_1102);
g1_1111 = CallT(glob_1100, V.Undef, ((V)(60D)), HY_1102);
D_1112 = Object_assign(NewObj(0).V, c_1093, NewObj(12).Put("B", B_1103).Put("ts", ((V)(ts_1106))).Put("P3", sph_1098).Put("Z3", sphZ_1099).Put("kS", ((V)((Hypot((ToNum(g1_1111.Get(0)) - ToNum(g0_1110.Get(0))), (ToNum(g1_1111.Get(1)) - ToNum(g0_1110.Get(1)))) / 20D)))).Put("ox", ((V)(H387((ToNum(GetC(Q_1109, "p", ref _ic[321])) - tg_1107), (-12D), 12D)))).Put("oy", ((V)(H387((ToNum(GetC(Q_1109, "l", ref _ic[322])) - ly_1108), (-6D), 6D)))).Put("front", ((V)((ToNum(GetC(c_1093, "cyh", ref _ic[323])) * ToNum(GetC(c_1093, "cp", ref _ic[324])))))).Put("bv", Fn((V _arrowThis1132, int _argc1125, V k_1131, V _a1128, V _a1129, V _a1130, V[] _rest1126) => {
double v_1133 = 0;
v_1133 = ToNum(GetK(P_1096, k_1131));
return ((V)(((v_1133 == v_1133) ? v_1133 : 0D)));
return default;
}, 1, "bv", true)).Put("hull", Fn((V _arrowThis1141, int _argc1134, V pts_1140, V _a1137, V _a1138, V _a1139, V[] _rest1135) => {
return Call(polyD_16, V.Undef, InvokeC(H_1101, "hull", ref _ic[325], pts_1140));
}, 1, "hull", true)).Put("set", Fn((V _arrowThis1151, int _argc1142, V e_1148, V a_1149, V v_1150, V _a1147, V[] _rest1143) => {
return InvokeC(e_1148, "setAttribute", ref _ic[326], a_1149, v_1150);
}, 3, "set", true)).Put("facing", Fn((V _arrowThis1164, int _argc1152, V x_1158, V y_1159, V z_1160, V nx_1161, V[] _rest1153) => {
V ny_1162 = default;
V nz_1163 = default;
ny_1162 = (_argc1152 > 4 ? _rest1153[0] : V.Undef);
nz_1163 = (_argc1152 > 5 ? _rest1153[1] : V.Undef);
return ((V)((ToNum(Call(sphZ_1099, V.Undef, Add(x_1158, nx_1161), Add(y_1159, ny_1162), Add(z_1160, nz_1163))) - ToNum(Call(sphZ_1099, V.Undef, x_1158, y_1159, z_1160)))));
}, 6, "facing", true)).V);
InvokeC(M_1104, "draw", ref _ic[327], B_1103, D_1112);
return default;
}, 1, "", true));
Set(SN_45, "order", Fn((V _arrowThis1174, int _argc1165, V g_1171, V list_1172, V key_1173, V _a1170, V[] _rest1166) => {
V k_1175 = default;
k_1175 = InvokeC(InvokeC(list_1172, "map", ref _ic[329], Fn((V _arrowThis1183, int _argc1176, V o_1182, V _a1179, V _a1180, V _a1181, V[] _rest1177) => {
return GetC(o_1182, "id", ref _ic[328]);
}, 1, "", true)), "join", ref _ic[330], ((V)(",")));
if (SEq(GetC(g_1171, "__ok", ref _ic[331]), k_1175)) {
return default;
}
Set(g_1171, "__ok", k_1175);
InvokeC(list_1172, "forEach", ref _ic[334], Fn((V _arrowThis1191, int _argc1184, V o_1190, V _a1187, V _a1188, V _a1189, V[] _rest1185) => {
return InvokeC(g_1171, "appendChild", ref _ic[333], GetC(o_1190, "e", ref _ic[332]));
}, 1, "", true));
return default;
}, 3, "", true));
sphereHull_46 = Fn((V _arrowThis1202, int _argc1192, V D_1198, V c_1199, V r_1200, V n_1201, V[] _rest1193) => {
V o_1203 = default;
o_1203 = Arr();
n_1201 = (n_1201 is var _t1204 && Truthy(_t1204) ? _t1204 : ((V)(8D)));
{
double i_1205 = 0;
i_1205 = 0D;
while (true) {
if (!(Le(((V)(i_1205)), n_1201))) break;
double th_1207 = 0;
double cr_1208 = 0;
V y_1209 = default;
th_1207 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_1205) / ToNum(n_1201)));
cr_1208 = FdLibm.Cos(th_1207);
y_1209 = Add(GetIdx(c_1199, 1D), ((V)((ToNum(r_1200) * FdLibm.Sin(th_1207)))));
if ((cr_1208 < 0.01)) {
InvokeC(o_1203, "push", ref _ic[336], InvokeC(D_1198, "P3", ref _ic[335], GetIdx(c_1199, 0D), y_1209, GetIdx(c_1199, 2D)));
goto _cont1206;
}
{
double k_1210 = 0;
k_1210 = 0D;
while (true) {
if (!((k_1210 < (2D * ToNum(n_1201))))) break;
double f_1212 = 0;
f_1212 = ((k_1210 / (2D * ToNum(n_1201))) * TAU_9);
InvokeC(o_1203, "push", ref _ic[338], InvokeC(D_1198, "P3", ref _ic[337], Add(GetIdx(c_1199, 0D), ((V)(((ToNum(r_1200) * cr_1208) * FdLibm.Sin(f_1212))))), y_1209, Add(GetIdx(c_1199, 2D), ((V)(((ToNum(r_1200) * cr_1208) * FdLibm.Cos(f_1212)))))));
k_1210++;
}
}
_cont1206: ;
i_1205++;
}
}
return o_1203;
return default;
}, 4, "", true);
Set(GetC(SN_45, "h", ref _ic[339]), "sphereHull", sphereHull_46);
tubeD_47 = Fn((V _arrowThis1222, int _argc1213, V D_1219, V C_1220, V R_1221, V _a1218, V[] _rest1214) => {
JsStrBuf d_1223 = null;
V SP_1224 = default;
d_1223 = JsStrBuf.Local("");
SP_1224 = InvokeC(C_1220, "map", ref _ic[340], Fn((V _arrowThis1233, int _argc1225, V c_1231, V i_1232, V _a1229, V _a1230, V[] _rest1226) => {
return Call(sphereHull_46, V.Undef, D_1219, c_1231, GetK(R_1221, i_1232), ((V)(5D)));
}, 2, "", true));
{
double i_1234 = 0;
i_1234 = 0D;
while (true) {
if (!((i_1234 < (ToNum(GetC(C_1220, "length", ref _ic[341])) - 1D)))) break;
d_1223.V(Call(polyW_18, V.Undef, InvokeC(GetC(D_1219, "H", ref _ic[343]), "hull", ref _ic[344], InvokeC(GetIdx(SP_1224, i_1234), "concat", ref _ic[342], GetIdx(SP_1224, (i_1234 + 1D))))));
i_1234++;
}
}
return ((V)(d_1223.Str));
return default;
}, 3, "", true);
Set(GetC(SN_45, "h", ref _ic[345]), "tubeD", tubeD_47);
pillowHull_48 = Fn((V _arrowThis1247, int _argc1236, V D_1242, V rings_1243, V z0_1244, V sg_1245, V[] _rest1237) => {
V o_1248 = default;
V extra_1246 = default;
extra_1246 = (_argc1236 > 4 ? _rest1237[0] : V.Undef);
o_1248 = (Truthy(extra_1246) ? InvokeC(extra_1246, "slice", ref _ic[346]) : Arr());
InvokeC(rings_1243, "forEach", ref _ic[352], Fn((V _arrowThis1256, int _argc1249, V R_1255, V _a1252, V _a1253, V _a1254, V[] _rest1250) => {
return InvokeC(GetC(R_1255, "Q", ref _ic[350]), "forEach", ref _ic[351], Fn((V _arrowThis1264, int _argc1257, V p_1263, V _a1260, V _a1261, V _a1262, V[] _rest1258) => {
return InvokeC(o_1248, "push", ref _ic[349], InvokeC(D_1242, "P3", ref _ic[348], GetIdx(p_1263, 0D), GetIdx(p_1263, 1D), Add(z0_1244, ((V)((ToNum(sg_1245) * ToNum(GetC(R_1255, "z", ref _ic[347]))))))));
}, 1, "", true));
}, 1, "", true));
return o_1248;
return default;
}, 5, "", true);
Set(GetC(SN_45, "h", ref _ic[353]), "pillowHull", pillowHull_48);
Set(GetC(SN_45, "h", ref _ic[357]), "frontArc", Fn((V _arrowThis1275, int _argc1265, V D_1271, V r_1272, V y_1273, V n_1274, V[] _rest1266) => {
V v_1276 = default;
V i0_1277 = default;
V o_1278 = default;
v_1276 = Arr();
{
double k_1279 = 0;
k_1279 = 0D;
while (true) {
if (!(Lt(((V)(k_1279)), n_1274))) break;
double f_1281 = 0;
f_1281 = ((k_1279 / ToNum(n_1274)) * TAU_9);
InvokeC(v_1276, "push", ref _ic[354], (GtN(Invoke(D_1271, "facing", ((V)((50D + (ToNum(r_1272) * FdLibm.Sin(f_1281))))), y_1273, ((V)((ToNum(r_1272) * FdLibm.Cos(f_1281)))), ((V)(FdLibm.Sin(f_1281))), ((V)(0D)), ((V)(FdLibm.Cos(f_1281)))), (-0.002)) ? V.True : V.False));
k_1279++;
}
}
i0_1277 = InvokeC(v_1276, "findIndex", ref _ic[355], Fn((V _arrowThis1290, int _argc1282, V o_1288, V k_1289, V _a1286, V _a1287, V[] _rest1283) => {
return (o_1288 is var _t1291 && !Truthy(_t1291) ? _t1291 : (!(Truthy(GetIdx(v_1276, (ToNum(Add(((V)((ToNum(k_1289) - 1D))), n_1274)) % ToNum(n_1274))))) ? V.True : V.False));
}, 2, "", true));
if (LtN(i0_1277, 0D)) {
i0_1277 = ((V)(0D));
}
o_1278 = Arr();
{
double j_1292 = 0;
j_1292 = 0D;
while (true) {
if (!(Le(((V)(j_1292)), n_1274))) break;
double k_1294 = 0;
k_1294 = (ToNum(Add(i0_1277, ((V)(j_1292)))) % ToNum(n_1274));
if (!(Truthy(GetIdx(v_1276, k_1294)))) {
break;
}
InvokeC(o_1278, "push", ref _ic[356], ((V)(((ToNum(Add(i0_1277, ((V)(j_1292)))) / ToNum(n_1274)) * TAU_9))));
j_1292++;
}
}
return o_1278;
return default;
}, 4, "", true));
Set(MODELS_44, "corny", NewObj(2).Put("setup", Fn((V _self1295, int _argc1296, V S_1302, V _a1299, V _a1300, V _a1301, V[] _rest1297) => {
V sk_1303 = default;
V O_1304 = default;
V rT_1305 = default;
double EL_1306 = 0;
V red_1307 = default;
V RF_1308 = default;
V pk_1309 = default;
V PF_1310 = default;
V popF_1311 = default;
V sh_1312 = default;
V st_1313 = default;
V bed_1314 = default;
V cl_1315 = default;
V KG_1316 = default;
V rim_1317 = default;
V rimL_1318 = default;
V K_1319 = default;
V add_1320 = default;
if (_self1295.IsNullish) _self1295 = GlobalV;
{ V _t1321 = S_1302;
if (_t1321.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1321));
{ V _t1322 = Get(_t1321, "sk");
sk_1303 = _t1322; } }
O_1304 = InvokeC(S_1302, "outline", ref _ic[358], sk_1303, ((V)(64D)));
rT_1305 = Fn((V _arrowThis1330, int _argc1323, V y_1329, V _a1326, V _a1327, V _a1328, V[] _rest1324) => {
return Call(halfW_39, V.Undef, O_1304, Call(clamp_12, V.Undef, y_1329, ((V)(41.2)), ((V)(86.8))));
}, 1, "", true);
EL_1306 = 0.11;
red_1307 = GetC((InvokeC(GetC(S_1302, "items", ref _ic[362]), "find", ref _ic[363], Fn((V _arrowThis1338, int _argc1331, V q_1337, V _a1334, V _a1335, V _a1336, V[] _rest1332) => {
return (GetC(q_1337, "inBody", ref _ic[359]) is var _t1339 && !Truthy(_t1339) ? _t1339 : InvokeC(NewRegExp(RX0, "^M15\\.00 41", ""), "test", ref _ic[361], InvokeC(S_1302, "d", ref _ic[360], q_1337)));
}, 1, "", true)) is var _t1340 && Truthy(_t1340) ? _t1340 : NewObj(0).V), "e", ref _ic[364]);
RF_1308 = (Truthy(red_1307) ? InvokeC(red_1307, "getAttribute", ref _ic[365], ((V)("fill"))) : ((V)("#f0464e")));
pk_1309 = InvokeC(S_1302, "hide", ref _ic[376], Fn((V _arrowThis1348, int _argc1341, V q_1347, V _a1344, V _a1345, V _a1346, V[] _rest1342) => {
return (((GetC(q_1347, "inBody", ref _ic[366]) is var _t1349 && !Truthy(_t1349) ? _t1349 : GetC(GetC(q_1347, "e", ref _ic[367]), "parentNode", ref _ic[368])) is var _t1350 && !Truthy(_t1350) ? _t1350 : GetC(GetC(GetC(q_1347, "e", ref _ic[369]), "parentNode", ref _ic[370]), "getAttribute", ref _ic[371])) is var _t1352 && !Truthy(_t1352) ? _t1352 : InvokeC(NewRegExp(RX1, "translate", ""), "test", ref _ic[375], (InvokeC(GetC(GetC(q_1347, "e", ref _ic[372]), "parentNode", ref _ic[373]), "getAttribute", ref _ic[374], ((V)("transform"))) is var _t1351 && Truthy(_t1351) ? _t1351 : ((V)("")))));
}, 1, "", true));
PF_1310 = GetC((InvokeC(pk_1309, "find", ref _ic[379], Fn((V _arrowThis1360, int _argc1353, V q_1359, V _a1356, V _a1357, V _a1358, V[] _rest1354) => {
return InvokeC(NewRegExp(RX2, "^url", ""), "test", ref _ic[378], InvokeC(S_1302, "f", ref _ic[377], q_1359));
}, 1, "", true)) is var _t1361 && Truthy(_t1361) ? _t1361 : NewObj(0).V), "e", ref _ic[380]);
popF_1311 = (Truthy(PF_1310) ? InvokeC(PF_1310, "getAttribute", ref _ic[381], ((V)("fill"))) : ((V)("#fff2c8")));
InvokeC(S_1302, "hide", ref _ic[385], Fn((V _arrowThis1369, int _argc1362, V q_1368, V _a1365, V _a1366, V _a1367, V[] _rest1363) => {
return (GetC(q_1368, "inBody", ref _ic[382]) is var _t1370 && !Truthy(_t1370) ? _t1370 : InvokeC(NewRegExp(RX3, "^(M15\\.00 41|M33\\.90 41|M57\\.00 41|M75\\.90 41|M13\\.5 39\\.5|M15 40\\.6)", ""), "test", ref _ic[384], InvokeC(S_1302, "d", ref _ic[383], q_1368)));
}, 1, "", true));
sh_1312 = InvokeC(S_1302, "path", ref _ic[387], NewObj(1).Put("fill", InvokeC(S_1302, "lgrad", ref _ic[386], ((V)("cnsh")), Arr(Arr(((V)(0D)), ((V)("#7a2a22")), ((V)(0.34))), Arr(((V)(0.14)), ((V)("#7a2a22")), ((V)(0.08))), Arr(((V)(0.3)), ((V)("#ffffff")), ((V)(0.32))), Arr(((V)(0.46)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.76)), ((V)("#5a1a14")), ((V)(0.05))), Arr(((V)(1D)), ((V)("#5a1a14")), ((V)(0.4)))))).V);
st_1313 = InvokeC(S_1302, "path", ref _ic[388], NewObj(1).Put("fill", RF_1308).V);
bed_1314 = InvokeC(S_1302, "path", ref _ic[390], NewObj(1).Put("fill", InvokeC(S_1302, "rgrad", ref _ic[389], ((V)("cnbd")), Arr(Arr(((V)(0D)), ((V)("#fff3c4"))), Arr(((V)(0.7)), ((V)("#f4d27a"))), Arr(((V)(1D)), ((V)("#d9a848")))), NewObj(3).Put("cx", ((V)("50%"))).Put("cy", ((V)("40%"))).Put("r", ((V)("60%"))).V)).V);
cl_1315 = InvokeC(S_1302, "clip", ref _ic[391], ((V)("cnc")));
KG_1316 = InvokeC(S_1302, "g", ref _ic[392]);
InvokeC(KG_1316, "setAttribute", ref _ic[394], ((V)("clip-path")), GetC(cl_1315, "url", ref _ic[393]));
rim_1317 = InvokeC(S_1302, "path", ref _ic[395], NewObj(1).Put("fill", RF_1308).V);
rimL_1318 = InvokeC(S_1302, "path", ref _ic[396], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffd0d0"))).Put("stroke-width", ((V)(0.9))).Put("opacity", ((V)(0.8))).Put("stroke-linecap", ((V)("round"))).V);
K_1319 = Arr();
add_1320 = Fn((V _arrowThis1382, int _argc1371, V rho_1377, V n_1378, V y_1379, V s_1380, V[] _rest1372) => {
V ph_1381 = default;
ph_1381 = (_argc1371 > 4 ? _rest1372[0] : V.Undef);
{
double i_1383 = 0;
i_1383 = 0D;
while (true) {
if (!(Lt(((V)(i_1383)), n_1378))) break;
V a_1385 = default;
V id_1386 = default;
a_1385 = Add(ph_1381, ((V)(((i_1383 / ToNum(n_1378)) * TAU_9))));
id_1386 = GetC(K_1319, "length", ref _ic[397]);
InvokeC(K_1319, "push", ref _ic[399], NewObj(7).Put("id", id_1386).Put("x", ((V)((50D + (ToNum(rho_1377) * FdLibm.Sin(ToNum(a_1385))))))).Put("z", ((V)((ToNum(rho_1377) * FdLibm.Cos(ToNum(a_1385)))))).Put("y", Add(y_1379, ((V)(((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(id_1386) * 2.3) + 1D))))) - 0.5) * 2.8))))).Put("s", ((V)((ToNum(s_1380) * (0.9 + (ToNum(Call(rnd_22, V.Undef, id_1386)) * 0.25)))))).Put("hk", ((V)((6D + (ToNum(Call(rnd_22, V.Undef, Add(id_1386, ((V)(9D))))) * 10D))))).Put("B", InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D))), "map", ref _ic[398], FnTup((V _arrowThis1394, int _argc1387, V j_1393, V _a1390, V _a1391, V _a1392, V[] _rest1388) => {
double aa_1395 = 0;
double dd_1396 = 0;
aa_1395 = ((ToNum(j_1393) * 1.257) + (ToNum(Call(rnd_22, V.Undef, Add(((V)((ToNum(id_1386) * 7D))), j_1393))) * 0.6));
dd_1396 = (1.7 + (ToNum(Call(rnd_22, V.Undef, Add(((V)((ToNum(id_1386) * 5D))), j_1393))) * 0.9));
return new Tup(((V)((FdLibm.Cos(aa_1395) * dd_1396))), ((V)((FdLibm.Sin(aa_1395) * dd_1396))), ((V)((2.5 + (ToNum(Call(rnd_22, V.Undef, Add(((V)((ToNum(id_1386) * 3D))), j_1393))) * 1D)))));
return default;
}, 1, "", true))).V);
i_1383++;
}
}
return default;
}, 5, "", true);
InvokeC(Arr(Arr(((V)(0D)), ((V)(1D)), ((V)(12.5)), ((V)(1.8)), ((V)(0D))), Arr(((V)(6.5)), ((V)(5D)), ((V)(16.5)), ((V)(1.75)), ((V)(0.4))), Arr(((V)(13D)), ((V)(9D)), ((V)(21D)), ((V)(1.75)), ((V)(0.1))), Arr(((V)(19.5)), ((V)(12D)), ((V)(25.5)), ((V)(1.7)), ((V)(0.35))), Arr(((V)(25.5)), ((V)(15D)), ((V)(30D)), ((V)(1.7)), ((V)(0.05))), Arr(((V)(30.5)), ((V)(18D)), ((V)(34.2)), ((V)(1.65)), ((V)(0.25))), Arr(((V)(34.5)), ((V)(21D)), ((V)(38D)), ((V)(1.6)), ((V)(0.15))), Arr(((V)(36.8)), ((V)(12D)), ((V)(38.8)), ((V)(1.5)), ((V)(0.3)))), "forEach", ref _ic[400], Fn((V _arrowThis1404, int _argc1397, V a_1403, V _a1400, V _a1401, V _a1402, V[] _rest1398) => {
return CallSpread(add_1320, V.Undef, new ArrBuilder().Spread(a_1403).V);
}, 1, "", true));
InvokeC(K_1319, "forEach", ref _ic[404], Fn((V _arrowThis1412, int _argc1405, V k_1411, V _a1408, V _a1409, V _a1410, V[] _rest1406) => {
Set(k_1411, "g", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, KG_1316));
Set(k_1411, "e", Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", popF_1311).V, GetC(k_1411, "g", ref _ic[401])));
Set(k_1411, "dot", Call(el_14, V.Undef, ((V)("path")), NewObj(2).Put("fill", ((V)("#d89a3a"))).Put("opacity", ((V)(0.8))).V, GetC(k_1411, "g", ref _ic[402])));
Set(k_1411, "id", ((V)(JsStrBuf.Begin().S("k").V(GetC(k_1411, "id", ref _ic[403])).End())));
return default;
}, 1, "", true));
return NewObj(15).Put("O", O_1304).Put("rT", rT_1305).Put("EL", ((V)(EL_1306))).Put("K", K_1319).Put("KG", KG_1316).Put("cl", cl_1315).Put("sh", sh_1312).Put("st", st_1313).Put("bed", bed_1314).Put("rim", rim_1317).Put("rimL", rimL_1318).Put("rx", ((V)(35D))).Put("ya", ((V)(44D))).Put("yb", ((V)(86D))).Put("zE", Fn((V _arrowThis1421, int _argc1413, V dx_1419, V dy_1420, V _a1417, V _a1418, V[] _rest1414) => {
V r_1422 = default;
r_1422 = Call(rT_1305, V.Undef, Add(GetC(S_1302, "HY", ref _ic[405]), dy_1420));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_1422) * ToNum(r_1422)) - (ToNum(dx_1419) * ToNum(dx_1419))))) + 0.3)));
return default;
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self1423, int _argc1424, V B_1430, V D_1431, V _a1428, V _a1429, V[] _rest1425) => {
V P3_1432 = default;
V Z3_1433 = default;
V set_1434 = default;
V EL_1435 = default;
V rT_1436 = default;
V pop_1437 = default;
V fz_1438 = default;
V PE_1439 = default;
V hp_1440 = default;
V vis_1441 = default;
JsStrBuf sd_1442 = null;
V ring_1443 = default;
V FR_1444 = default;
V FRb_1445 = default;
V FRl_1446 = default;
V L_1447 = default;
if (_self1423.IsNullish) _self1423 = GlobalV;
{ V _t1448 = D_1431;
if (_t1448.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1448));
{ V _t1449 = Get(_t1448, "P3");
P3_1432 = _t1449; }
{ V _t1450 = Get(_t1448, "Z3");
Z3_1433 = _t1450; }
{ V _t1451 = Get(_t1448, "set");
set_1434 = _t1451; } }
EL_1435 = GetC(B_1430, "EL", ref _ic[406]);
rT_1436 = GetC(B_1430, "rT", ref _ic[407]);
pop_1437 = Call(clamp_12, V.Undef, InvokeC(D_1431, "bv", ref _ic[409], ((V)("pop"))), ((V)(0D)), ((V)(1.6)));
fz_1438 = Call(clamp_12, V.Undef, InvokeC(D_1431, "bv", ref _ic[411], ((V)("cfz"))), ((V)(0D)), ((V)(1D)));
PE_1439 = FnTup((V _arrowThis1461, int _argc1452, V x_1458, V y_1459, V z_1460, V _a1457, V[] _rest1453) => {
Tup p_1462 = default;
p_1462 = CallT(P3_1432, V.Undef, x_1458, y_1459, z_1460);
return new Tup(p_1462.Get(0), Add(p_1462.Get(1), ((V)((ToNum(EL_1435) * ToNum(Call(Z3_1433, V.Undef, x_1458, y_1459, z_1460)))))));
return default;
}, 3, "", true);
hp_1440 = Arr();
{
double i_1463 = 0;
i_1463 = 0D;
while (true) {
if (!((i_1463 <= 14D))) break;
double y_1465 = 0;
V r_1466 = default;
y_1465 = (41.5 + ((45.5 * i_1463) / 14D));
r_1466 = Call(rT_1436, V.Undef, ((V)(y_1465)));
{
double k_1467 = 0;
k_1467 = 0D;
while (true) {
if (!((k_1467 < 24D))) break;
double f_1469 = 0;
f_1469 = ((k_1467 / 24D) * TAU_9);
InvokeC(hp_1440, "push", ref _ic[412], Call(PE_1439, V.Undef, ((V)((50D + (ToNum(r_1466) * FdLibm.Sin(f_1469))))), ((V)(y_1465)), ((V)((ToNum(r_1466) * FdLibm.Cos(f_1469))))));
k_1467++;
}
}
i_1463++;
}
}
{
double k_1470 = 0;
k_1470 = 0D;
while (true) {
if (!((k_1470 < 32D))) break;
double f_1472 = 0;
f_1472 = ((k_1470 / 32D) * TAU_9);
InvokeC(hp_1440, "push", ref _ic[413], Call(PE_1439, V.Undef, ((V)((50D + (35.6 * FdLibm.Sin(f_1472))))), ((V)(39.8)), ((V)((35.6 * FdLibm.Cos(f_1472))))));
k_1470++;
}
}
Set(B_1430, "d", InvokeC(D_1431, "hull", ref _ic[414], hp_1440));
Call(set_1434, V.Undef, GetC(B_1430, "sh", ref _ic[415]), ((V)("d")), GetC(B_1430, "d", ref _ic[416]));
vis_1441 = Fn((V _arrowThis1481, int _argc1473, V f_1479, V y_1480, V _a1477, V _a1478, V[] _rest1474) => {
V r_1482 = default;
r_1482 = Call(rT_1436, V.Undef, y_1480);
return (GtN(Invoke(D_1431, "facing", ((V)((50D + (ToNum(r_1482) * FdLibm.Sin(ToNum(f_1479)))))), y_1480, ((V)((ToNum(r_1482) * FdLibm.Cos(ToNum(f_1479))))), ((V)(FdLibm.Sin(ToNum(f_1479)))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(f_1479))))), 0.004) ? V.True : V.False);
return default;
}, 2, "", true);
sd_1442 = JsStrBuf.Local("");
{
double s_1483 = 0;
s_1483 = 0D;
while (true) {
if (!((s_1483 < 8D))) break;
double fc_1485 = 0;
double fa_1486 = 0;
double fb_1487 = 0;
V F_1488 = default;
V Q_1489 = default;
V ys_1490 = default;
fc_1485 = (((s_1483 + 0.5) * TAU_9) / 8D);
fa_1486 = (fc_1485 - (TAU_9 / 32D));
fb_1487 = (fc_1485 + (TAU_9 / 32D));
F_1488 = Arr();
{
double j_1491 = 0;
j_1491 = 0D;
while (true) {
if (!((j_1491 <= 12D))) break;
double f_1493 = 0;
f_1493 = (fa_1486 + (((fb_1487 - fa_1486) * j_1491) / 12D));
if (Truthy(Call(vis_1441, V.Undef, ((V)(f_1493)), ((V)(62D))))) {
InvokeC(F_1488, "push", ref _ic[417], ((V)(f_1493)));
}
j_1491++;
}
}
if (LtN(GetC(F_1488, "length", ref _ic[418]), 2D)) {
goto _cont1484;
}
Q_1489 = Arr();
ys_1490 = Arr(((V)(44.5)), ((V)(52D)), ((V)(60D)), ((V)(68D)), ((V)(76D)), ((V)(82D)), ((V)(85D)), ((V)(86.8)));
InvokeC(F_1488, "forEach", ref _ic[420], Fn((V _arrowThis1501, int _argc1494, V f_1500, V _a1497, V _a1498, V _a1499, V[] _rest1495) => {
return InvokeC(Q_1489, "push", ref _ic[419], Call(PE_1439, V.Undef, ((V)((50D + (ToNum(Call(rT_1436, V.Undef, ((V)(44.5)))) * FdLibm.Sin(ToNum(f_1500)))))), ((V)(44.5)), ((V)((ToNum(Call(rT_1436, V.Undef, ((V)(44.5)))) * FdLibm.Cos(ToNum(f_1500)))))));
}, 1, "", true));
InvokeC(ys_1490, "forEach", ref _ic[423], Fn((V _arrowThis1509, int _argc1502, V y_1508, V _a1505, V _a1506, V _a1507, V[] _rest1503) => {
V f_1510 = default;
V r_1511 = default;
f_1510 = GetIdx(F_1488, (ToNum(GetC(F_1488, "length", ref _ic[421])) - 1D));
r_1511 = Call(rT_1436, V.Undef, y_1508);
InvokeC(Q_1489, "push", ref _ic[422], Call(PE_1439, V.Undef, ((V)((50D + (ToNum(r_1511) * FdLibm.Sin(ToNum(f_1510)))))), y_1508, ((V)((ToNum(r_1511) * FdLibm.Cos(ToNum(f_1510)))))));
return default;
}, 1, "", true));
InvokeC(InvokeC(InvokeC(F_1488, "slice", ref _ic[425]), "reverse", ref _ic[426]), "forEach", ref _ic[427], Fn((V _arrowThis1519, int _argc1512, V f_1518, V _a1515, V _a1516, V _a1517, V[] _rest1513) => {
V r_1520 = default;
r_1520 = Call(rT_1436, V.Undef, ((V)(86.8)));
InvokeC(Q_1489, "push", ref _ic[424], Call(PE_1439, V.Undef, ((V)((50D + (ToNum(r_1520) * FdLibm.Sin(ToNum(f_1518)))))), ((V)(86.8)), ((V)((ToNum(r_1520) * FdLibm.Cos(ToNum(f_1518)))))));
return default;
}, 1, "", true));
InvokeC(InvokeC(InvokeC(ys_1490, "slice", ref _ic[429]), "reverse", ref _ic[430]), "forEach", ref _ic[431], Fn((V _arrowThis1528, int _argc1521, V y_1527, V _a1524, V _a1525, V _a1526, V[] _rest1522) => {
V f_1529 = default;
V r_1530 = default;
f_1529 = GetIdx(F_1488, 0D);
r_1530 = Call(rT_1436, V.Undef, y_1527);
InvokeC(Q_1489, "push", ref _ic[428], Call(PE_1439, V.Undef, ((V)((50D + (ToNum(r_1530) * FdLibm.Sin(ToNum(f_1529)))))), y_1527, ((V)((ToNum(r_1530) * FdLibm.Cos(ToNum(f_1529)))))));
return default;
}, 1, "", true));
sd_1442.V(Call(polyW_18, V.Undef, Q_1489));
_cont1484: ;
s_1483++;
}
}
Call(set_1434, V.Undef, GetC(B_1430, "st", ref _ic[432]), ((V)("d")), (((V)(sd_1442.Str)) is var _t1531 && Truthy(_t1531) ? _t1531 : ((V)("M0 0"))));
ring_1443 = Fn((V _arrowThis1540, int _argc1532, V r_1538, V y_1539, V _a1536, V _a1537, V[] _rest1533) => {
V o_1541 = default;
o_1541 = Arr();
{
double k_1542 = 0;
k_1542 = 0D;
while (true) {
if (!((k_1542 < 40D))) break;
double f_1544 = 0;
f_1544 = ((k_1542 / 40D) * TAU_9);
InvokeC(o_1541, "push", ref _ic[433], Call(PE_1439, V.Undef, ((V)((50D + (ToNum(r_1538) * FdLibm.Sin(f_1544))))), y_1539, ((V)((ToNum(r_1538) * FdLibm.Cos(f_1544))))));
k_1542++;
}
}
return o_1541;
return default;
}, 2, "", true);
Call(set_1434, V.Undef, GetC(B_1430, "bed", ref _ic[434]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_1443, V.Undef, ((V)(34.2)), ((V)(40.6)))));
FR_1444 = Arr();
FRb_1445 = Arr();
FRl_1446 = Arr();
InvokeC(InvokeC(GetC(SN_45, "h", ref _ic[438]), "frontArc", ref _ic[439], D_1431, ((V)(36D)), ((V)(41D)), ((V)(60D))), "forEach", ref _ic[440], Fn((V _arrowThis1552, int _argc1545, V f_1551, V _a1548, V _a1549, V _a1550, V[] _rest1546) => {
InvokeC(FR_1444, "push", ref _ic[435], Call(PE_1439, V.Undef, ((V)((50D + (36.8 * FdLibm.Sin(ToNum(f_1551)))))), ((V)(39.2)), ((V)((36.8 * FdLibm.Cos(ToNum(f_1551)))))));
InvokeC(FRb_1445, "push", ref _ic[436], Call(PE_1439, V.Undef, ((V)((50D + (36.1 * FdLibm.Sin(ToNum(f_1551)))))), ((V)(44.2)), ((V)((36.1 * FdLibm.Cos(ToNum(f_1551)))))));
InvokeC(FRl_1446, "push", ref _ic[437], Call(PE_1439, V.Undef, ((V)((50D + (36.3 * FdLibm.Sin(ToNum(f_1551)))))), ((V)(40.5)), ((V)((36.3 * FdLibm.Cos(ToNum(f_1551)))))));
return default;
}, 1, "", true));
Call(set_1434, V.Undef, GetC(B_1430, "rim", ref _ic[441]), ((V)("d")), (Call(polyW_18, V.Undef, InvokeC(FR_1444, "concat", ref _ic[444], InvokeC(InvokeC(FRb_1445, "slice", ref _ic[442]), "reverse", ref _ic[443]))) is var _t1553 && Truthy(_t1553) ? _t1553 : ((V)("M0 0"))));
Call(set_1434, V.Undef, GetC(B_1430, "rimL", ref _ic[445]), ((V)("d")), (Call(runs_21, V.Undef, FRl_1446, InvokeC(FRl_1446, "map", ref _ic[446], Fn((V _arrowThis1560, int _argc1554, V _a1556, V _a1557, V _a1558, V _a1559, V[] _rest1555) => {
return (true ? V.True : V.False);
}, 0, "", true))) is var _t1561 && Truthy(_t1561) ? _t1561 : ((V)("M0 0"))));
if (GtN(GetC(FR_1444, "length", ref _ic[447]), 2D)) {
V a_1562 = default;
V z_1563 = default;
V L_1564 = default;
a_1562 = GetIdx(FR_1444, 0D);
z_1563 = GetIdx(FR_1444, (ToNum(GetC(FR_1444, "length", ref _ic[448])) - 1D));
L_1564 = (Lt(GetIdx(a_1562, 0D), GetIdx(z_1563, 0D)) ? FR_1444 : InvokeC(InvokeC(FR_1444, "slice", ref _ic[449]), "reverse", ref _ic[450]));
Call(set_1434, V.Undef, GetC(GetC(B_1430, "cl", ref _ic[451]), "p", ref _ic[452]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H100((ToNum(GetIdx(GetIdx(L_1564, 0D), 0D)) - 40D))).S(" ").N(H100(ToNum(Add(GetIdx(GetIdx(L_1564, 0D), 1D), ((V)(0.6)))))).S("L").N(H100((ToNum(GetIdx(GetIdx(L_1564, 0D), 0D)) - 40D))).S(" -200L").N(H100(ToNum(Add(GetIdx(GetIdx(L_1564, (ToNum(GetC(L_1564, "length", ref _ic[453])) - 1D)), 0D), ((V)(40D)))))).S(" -200L").N(H100(ToNum(Add(GetIdx(GetIdx(L_1564, (ToNum(GetC(L_1564, "length", ref _ic[454])) - 1D)), 0D), ((V)(40D)))))).S(" ").N(H100(ToNum(Add(GetIdx(GetIdx(L_1564, (ToNum(GetC(L_1564, "length", ref _ic[455])) - 1D)), 1D), ((V)(0.6)))))).V(InvokeC(InvokeC(InvokeC(InvokeC(L_1564, "slice", ref _ic[456]), "reverse", ref _ic[457]), "map", ref _ic[458], Fn((V _arrowThis1572, int _argc1565, V p_1571, V _a1568, V _a1569, V _a1570, V[] _rest1566) => {
return ((V)(JsStrBuf.Begin().S("L").N(H100(ToNum(GetIdx(p_1571, 0D)))).S(" ").N(H100(ToNum(Add(GetIdx(p_1571, 1D), ((V)(0.6)))))).End()));
}, 1, "", true)), "join", ref _ic[459], ((V)("")))).S("Z").End())));
}
L_1447 = InvokeC(InvokeC(GetC(B_1430, "K", ref _ic[485]), "map", ref _ic[486], Fn((V _arrowThis1589, int _argc1582, V k_1588, V _a1585, V _a1586, V _a1587, V[] _rest1583) => {
double hgt_1590 = 0;
double jp_1591 = 0;
V x_1592 = default;
double y_1593 = 0;
Tup C_1594 = default;
double s_1595 = 0;
JsStrBuf d_1596 = null;
hgt_1590 = H387(((41D - ToNum(GetC(k_1588, "y", ref _ic[462]))) / 28D), 0D, 1D);
jp_1591 = (((ToNum(pop_1437) * ToNum(GetC(k_1588, "hk", ref _ic[463]))) * (0.6 + (0.4 * FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_1431, "ts", ref _ic[464])) * 9D))), GetC(k_1588, "hk", ref _ic[465]))))))) + ((ToNum(fz_1438) * FdLibm.Sin(((ToNum(GetC(D_1431, "ts", ref _ic[466])) * 37D) + (ToNum(GetC(k_1588, "hk", ref _ic[467])) * 3D)))) * 0.6));
x_1592 = Add(Add(GetC(k_1588, "x", ref _ic[468]), ((V)(((ToNum(GetC(D_1431, "ox", ref _ic[469])) * 0.25) * hgt_1590)))), ((V)(((ToNum(fz_1438) * FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_1431, "ts", ref _ic[470])) * 41D))), GetC(k_1588, "hk", ref _ic[471]))))) * 0.5))));
y_1593 = ((ToNum(GetC(k_1588, "y", ref _ic[472])) - ((ToNum(GetC(D_1431, "oy", ref _ic[473])) * 0.3) * hgt_1590)) - Max(0D, jp_1591));
C_1594 = CallT(PE_1439, V.Undef, x_1592, ((V)(y_1593)), GetC(k_1588, "z", ref _ic[474]));
s_1595 = (ToNum(GetC(k_1588, "s", ref _ic[475])) * ToNum(GetC(D_1431, "kS", ref _ic[476])));
d_1596 = new JsStrBuf("");
InvokeC(GetC(k_1588, "B", ref _ic[477]), "forEach", ref _ic[478], Fn((V _arrowThis1604, int _argc1597, V b_1603, V _a1600, V _a1601, V _a1602, V[] _rest1598) => {
d_1596.V(Call(circD_19, V.Undef, Arr(Add(C_1594.Get(0), ((V)(((ToNum(GetIdx(b_1603, 0D)) * s_1595) * 0.55)))), Add(C_1594.Get(1), ((V)(((ToNum(GetIdx(b_1603, 1D)) * s_1595) * 0.55))))), ((V)(((ToNum(GetIdx(b_1603, 2D)) * s_1595) * 0.55)))));
return default;
}, 1, "", true));
Call(set_1434, V.Undef, GetC(k_1588, "e", ref _ic[479]), ((V)("d")), ((V)(d_1596.Str)));
Call(set_1434, V.Undef, GetC(k_1588, "dot", ref _ic[480]), ((V)("d")), Call(circD_19, V.Undef, Arr(Add(C_1594.Get(0), ((V)(((ToNum(GetIdx(GetIdx(GetC(k_1588, "B", ref _ic[481]), 1D), 0D)) * s_1595) * 0.3)))), Add(C_1594.Get(1), ((V)((0.7 * s_1595))))), ((V)(((0.85 * s_1595) * 0.55)))));
return NewObj(3).Put("id", GetC(k_1588, "id", ref _ic[482])).Put("e", GetC(k_1588, "g", ref _ic[483])).Put("z", Call(Z3_1433, V.Undef, x_1592, ((V)(y_1593)), GetC(k_1588, "z", ref _ic[484]))).V;
return default;
}, 1, "", true)), "sort", ref _ic[487], Fn((V _arrowThis1581, int _argc1573, V a_1579, V b_1580, V _a1577, V _a1578, V[] _rest1574) => {
return ((V)((ToNum(GetC(a_1579, "z", ref _ic[460])) - ToNum(GetC(b_1580, "z", ref _ic[461])))));
}, 2, "", true));
InvokeC(SN_45, "order", ref _ic[489], GetC(B_1430, "KG", ref _ic[488]), L_1447);
return default;
}, 2, "draw", false)).V);
Set(MODELS_44, "nori", NewObj(2).Put("setup", Fn((V _self1605, int _argc1606, V S_1612, V _a1609, V _a1610, V _a1611, V[] _rest1607) => {
V sk_1613 = default;
V O_1614 = default;
double T_1615 = 0;
double b_1616 = 0;
V rings_1617 = default;
V zF_1618 = default;
V GG_1619 = default;
V DC_1620 = default;
V BG_1621 = default;
V SG_1622 = default;
V swq_1623 = default;
V sh_1624 = default;
V SW_1625 = default;
V TOP_1626 = default;
V BK_1627 = default;
double n_1628 = 0;
V bkg_1629 = default;
V FL_1630 = default;
V SAL_1631 = default;
V shd_1632 = default;
V FK_1633 = default;
if (_self1605.IsNullish) _self1605 = GlobalV;
{ V _t1634 = S_1612;
if (_t1634.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1634));
{ V _t1635 = Get(_t1634, "sk");
sk_1613 = _t1635; } }
O_1614 = InvokeC(S_1612, "outline", ref _ic[490], sk_1613, ((V)(64D)));
T_1615 = 10.5;
b_1616 = 8D;
rings_1617 = Call(pillowRings_42, V.Undef, O_1614, ((V)(T_1615)), ((V)(b_1616)), ((V)(4D)));
zF_1618 = Call(pillowZ_43, V.Undef, O_1614, ((V)(T_1615)), ((V)(b_1616)));
InvokeC(S_1612, "hide", ref _ic[498], Fn((V _arrowThis1643, int _argc1636, V q_1642, V _a1639, V _a1640, V _a1641, V[] _rest1637) => {
return (GetC(q_1642, "inBody", ref _ic[491]) is var _t1648 && !Truthy(_t1648) ? _t1648 : (((InvokeC(S_1612, "dk", ref _ic[492], q_1642, ((V)("sal"))) is var _t1645 && Truthy(_t1645) ? _t1645 : ((SEqS(GetC(q_1642, "tag", ref _ic[493]), "circle") ? V.True : V.False) is var _t1644 && !Truthy(_t1644) ? _t1644 : InvokeC(NewRegExp(RX2, "^url", ""), "test", ref _ic[495], InvokeC(S_1612, "f", ref _ic[494], q_1642)))) is var _t1646 && Truthy(_t1646) ? _t1646 : (SEqS(InvokeC(S_1612, "f", ref _ic[496], q_1642), "#5aa04a") ? V.True : V.False)) is var _t1647 && Truthy(_t1647) ? _t1647 : (SEqS(InvokeC(S_1612, "s", ref _ic[497], q_1642), "#ffd0da") ? V.True : V.False)));
}, 1, "", true));
GG_1619 = InvokeC(S_1612, "g", ref _ic[499]);
DC_1620 = InvokeC(S_1612, "decals", ref _ic[502], Fn((V _arrowThis1656, int _argc1649, V q_1655, V _a1652, V _a1653, V _a1654, V[] _rest1650) => {
return (GetC(q_1655, "inBody", ref _ic[500]) is var _t1657 && !Truthy(_t1657) ? _t1657 : InvokeC(S_1612, "dk", ref _ic[501], q_1655, ((V)("dc"))));
}, 1, "", true), GG_1619);
BG_1621 = InvokeC(S_1612, "g", ref _ic[503]);
SG_1622 = InvokeC(S_1612, "g", ref _ic[504]);
swq_1623 = InvokeC(S_1612, "hide", ref _ic[507], Fn((V _arrowThis1665, int _argc1658, V q_1664, V _a1661, V _a1662, V _a1663, V[] _rest1659) => {
return (GetC(q_1664, "inBody", ref _ic[505]) is var _t1666 && !Truthy(_t1666) ? _t1666 : InvokeC(S_1612, "dk", ref _ic[506], q_1664, ((V)("sw"))));
}, 1, "", true));
sh_1624 = InvokeC(swq_1623, "find", ref _ic[510], Fn((V _arrowThis1674, int _argc1667, V q_1673, V _a1670, V _a1671, V _a1672, V[] _rest1668) => {
return InvokeC(NewRegExp(RX2, "^url", ""), "test", ref _ic[509], InvokeC(S_1612, "f", ref _ic[508], q_1673));
}, 1, "", true));
SW_1625 = NewObj(5).Put("st", InvokeC(S_1612, "path", ref _ic[512], NewObj(1).Put("fill", (Truthy(sh_1624) ? InvokeC(S_1612, "f", ref _ic[511], sh_1624) : ((V)("#2b4232")))).V, SG_1622)).Put("rim", InvokeC(S_1612, "path", ref _ic[513], NewObj(2).Put("fill", ((V)("#0f1c13"))).Put("opacity", ((V)(0.45))).V, SG_1622)).Put("fib", InvokeC(S_1612, "path", ref _ic[514], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#46644e"))).Put("stroke-width", ((V)(0.45))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.7))).V, SG_1622)).Put("shn", InvokeC(S_1612, "path", ref _ic[515], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#86a88c"))).Put("stroke-width", ((V)(1.3))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.45))).V, SG_1622)).Put("edge", InvokeC(S_1612, "path", ref _ic[516], NewObj(6).Put("fill", ((V)("none"))).Put("stroke", ((V)("#122017"))).Put("stroke-width", ((V)(0.7))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).Put("opacity", ((V)(0.7))).V, SG_1622)).V;
TOP_1626 = Arr();
InvokeC(Arr(Arr(Arr(((V)(31.5)), ((V)(65.5))), Arr(((V)(41D)), ((V)(64D))), Arr(((V)(50D)), ((V)(64.6)))), Arr(Arr(((V)(50D)), ((V)(64.6))), Arr(((V)(59D)), ((V)(64D))), Arr(((V)(68.5)), ((V)(65.5))))), "forEach", ref _ic[518], Fn((V _arrowThis1689, int _argc1675, V _a1677, V h_1681, V _a1679, V _a1680, V[] _rest1676) => {
V p0_1684 = default;
V c_1686 = default;
V p1_1688 = default;
{ V _t1682 = ListOf(_a1677);
{ V _t1683 = GetIdx(_t1682, 0D);
p0_1684 = _t1683; }
{ V _t1685 = GetIdx(_t1682, 1D);
c_1686 = _t1685; }
{ V _t1687 = GetIdx(_t1682, 2D);
p1_1688 = _t1687; }
}
{
double k_1690 = 0;
k_1690 = (Truthy(h_1681) ? 1D : 0D);
while (true) {
if (!((k_1690 <= 12D))) break;
double t_1692 = 0;
double u_1693 = 0;
t_1692 = (k_1690 / 12D);
u_1693 = (1D - t_1692);
InvokeC(TOP_1626, "push", ref _ic[517], Arr(((V)(((((u_1693 * u_1693) * ToNum(GetIdx(p0_1684, 0D))) + (((2D * u_1693) * t_1692) * ToNum(GetIdx(c_1686, 0D)))) + ((t_1692 * t_1692) * ToNum(GetIdx(p1_1688, 0D)))))), ((V)(((((u_1693 * u_1693) * ToNum(GetIdx(p0_1684, 1D))) + (((2D * u_1693) * t_1692) * ToNum(GetIdx(c_1686, 1D)))) + ((t_1692 * t_1692) * ToNum(GetIdx(p1_1688, 1D))))))));
k_1690++;
}
}
return default;
}, 2, "", true));
Set(SW_1625, "yt", Fn((V _arrowThis1701, int _argc1694, V x_1700, V _a1697, V _a1698, V _a1699, V[] _rest1695) => {
if (Le(x_1700, GetIdx(GetIdx(TOP_1626, 0D), 0D))) {
return GetIdx(GetIdx(TOP_1626, 0D), 1D);
}
{
double k_1702 = 0;
k_1702 = 1D;
while (true) {
if (!(Lt(((V)(k_1702)), GetC(TOP_1626, "length", ref _ic[519])))) break;
if (Le(x_1700, GetIdx(GetIdx(TOP_1626, k_1702), 0D))) {
V a_1704 = default;
V c_1705 = default;
double t_1706 = 0;
a_1704 = GetIdx(TOP_1626, (k_1702 - 1D));
c_1705 = GetIdx(TOP_1626, k_1702);
t_1706 = ((ToNum(x_1700) - ToNum(GetIdx(a_1704, 0D))) / ToNum((((V)((ToNum(GetIdx(c_1705, 0D)) - ToNum(GetIdx(a_1704, 0D))))) is var _t1707 && Truthy(_t1707) ? _t1707 : ((V)(1D)))));
return Add(GetIdx(a_1704, 1D), ((V)(((ToNum(GetIdx(c_1705, 1D)) - ToNum(GetIdx(a_1704, 1D))) * t_1706))));
}
k_1702++;
}
}
return GetIdx(GetIdx(TOP_1626, (ToNum(GetC(TOP_1626, "length", ref _ic[520])) - 1D)), 1D);
return default;
}, 1, "", true));
BK_1627 = Arr();
n_1628 = 0D;
while ((LtN(GetC(BK_1627, "length", ref _ic[521]), 12D) && (n_1628 < 400D))) {
double x_1708 = 0;
double y_1709 = 0;
n_1628++;
x_1708 = (31D + (ToNum(Call(rnd_22, V.Undef, ((V)((n_1628 * 3.3))))) * 38D));
y_1709 = (46D + (ToNum(Call(rnd_22, V.Undef, ((V)((n_1628 * 7.1))))) * 18D));
if (Truthy(InvokeC(BK_1627, "some", ref _ic[522], Fn((V _arrowThis1717, int _argc1710, V p_1716, V _a1713, V _a1714, V _a1715, V[] _rest1711) => {
return ((Hypot((ToNum(GetIdx(p_1716, 0D)) - x_1708), (ToNum(GetIdx(p_1716, 1D)) - y_1709)) < 4.6) ? V.True : V.False);
}, 1, "", true)))) {
continue;
}
InvokeC(BK_1627, "push", ref _ic[523], Arr(((V)(x_1708)), ((V)(y_1709)), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)((n_1628 * 1.9))))) * System.Math.PI)))));
}
bkg_1629 = Call(el_14, V.Undef, ((V)("path")), NewObj(3).Put("fill", ((V)("#ffffff"))).Put("stroke", ((V)("#ddd5c3"))).Put("stroke-width", ((V)(0.35))).V, BG_1621);
FL_1630 = Arr(Arr(((V)(43.92)), ((V)(18.79)), ((V)(2.48)), ((V)("#f8b897")), ((V)(1D)), ((V)(2.64))), Arr(((V)(46.89)), ((V)(18.71)), ((V)(2.48)), ((V)("#e97c55")), ((V)(1D)), ((V)(2.64))), Arr(((V)(50.17)), ((V)(18.41)), ((V)(2.37)), ((V)("#e97c55")), ((V)(1D)), ((V)(1.22))), Arr(((V)(53.59)), ((V)(18.65)), ((V)(2.2)), ((V)("#ee8a62")), ((V)(1D)), ((V)(2.49))), Arr(((V)(57.12)), ((V)(18.06)), ((V)(2.28)), ((V)("#f39a72")), ((V)(1D)), ((V)(1.32))), Arr(((V)(45.78)), ((V)(15.18)), ((V)(2.06)), ((V)("#f39a72")), ((V)(1D)), ((V)((-1.95)))), Arr(((V)(48.98)), ((V)(15.41)), ((V)(1.85)), ((V)("#f8b897")), ((V)(0D)), ((V)((-0.96)))), Arr(((V)(52.94)), ((V)(15.17)), ((V)(2.03)), ((V)("#f6ad8a")), ((V)(1D)), ((V)((-1.24)))), Arr(((V)(56.3)), ((V)(15.08)), ((V)(2.16)), ((V)("#e97c55")), ((V)(1D)), ((V)((-0.89)))), Arr(((V)(47.11)), ((V)(12.8)), ((V)(1.62)), ((V)("#e97c55")), ((V)(0D)), ((V)(1.24))), Arr(((V)(51.35)), ((V)(12.56)), ((V)(1.67)), ((V)("#f8b897")), ((V)(0D)), ((V)(0.66))), Arr(((V)(54.4)), ((V)(12.22)), ((V)(1.92)), ((V)("#f39a72")), ((V)(1D)), ((V)(1.1))), Arr(((V)(50.85)), ((V)(10.35)), ((V)(1.53)), ((V)("#f8b897")), ((V)(0D)), ((V)(0D))));
SAL_1631 = InvokeC(S_1612, "g", ref _ic[524]);
shd_1632 = InvokeC(S_1612, "path", ref _ic[525], NewObj(2).Put("fill", ((V)("#cfc6b2"))).Put("opacity", ((V)(0.4))).V, SAL_1631);
FK_1633 = InvokeC(FL_1630, "map", ref _ic[526], Fn((V _arrowThis1738, int _argc1718, V _a1720, V k_1724, V _a1722, V _a1723, V[] _rest1719) => {
V g_1739 = default;
V x_1727 = default;
V y_1729 = default;
V r_1731 = default;
V c_1733 = default;
V ft_1735 = default;
V z_1737 = default;
{ V _t1725 = ListOf(_a1720);
{ V _t1726 = GetIdx(_t1725, 0D);
x_1727 = _t1726; }
{ V _t1728 = GetIdx(_t1725, 1D);
y_1729 = _t1728; }
{ V _t1730 = GetIdx(_t1725, 2D);
r_1731 = _t1730; }
{ V _t1732 = GetIdx(_t1725, 3D);
c_1733 = _t1732; }
{ V _t1734 = GetIdx(_t1725, 4D);
ft_1735 = _t1734; }
{ V _t1736 = GetIdx(_t1725, 5D);
z_1737 = _t1736; }
}
g_1739 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, SAL_1631);
return NewObj(9).Put("k", k_1724).Put("x", x_1727).Put("y", y_1729).Put("r", r_1731).Put("z", z_1737).Put("rot", ((V)(((ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(k_1724) * 3.1))))) - 0.5) * 1.3)))).Put("g", g_1739).Put("b", Call(el_14, V.Undef, ((V)("path")), NewObj(4).Put("fill", c_1733).Put("stroke", ((V)("#cf6a44"))).Put("stroke-width", ((V)(0.3))).Put("stroke-opacity", ((V)(0.5))).V, g_1739)).Put("f", (Truthy(ft_1735) ? Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffe6d8"))).Put("stroke-width", ((V)(0.42))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.8))).V, g_1739) : V.Null)).V;
return default;
}, 2, "", true));
return NewObj(20).Put("O", O_1614).Put("T", ((V)(T_1615))).Put("b", ((V)(b_1616))).Put("rings", rings_1617).Put("zF", zF_1618).Put("DC", DC_1620).Put("SW", SW_1625).Put("BG", BG_1621).Put("bkg", bkg_1629).Put("BK", BK_1627).Put("SAL", SAL_1631).Put("shd", shd_1632).Put("FK", FK_1633).Put("slab", ((V)(1D))).Put("rx", ((V)(38D))).Put("ya", ((V)(20D))).Put("yb", ((V)(86D))).Put("rT", Fn((V _arrowThis1747, int _argc1740, V y_1746, V _a1743, V _a1744, V _a1745, V[] _rest1741) => {
return Call(halfW_39, V.Undef, O_1614, y_1746);
}, 1, "rT", true)).Put("zAt", Fn((V _arrowThis1756, int _argc1748, V x_1754, V y_1755, V _a1752, V _a1753, V[] _rest1749) => {
return Call(zF_1618, V.Undef, x_1754, y_1755);
}, 2, "zAt", true)).Put("zE", Fn((V _arrowThis1765, int _argc1757, V dx_1763, V dy_1764, V _a1761, V _a1762, V[] _rest1758) => {
return Add(Call(zF_1618, V.Undef, Add(GetC(S_1612, "HX", ref _ic[527]), dx_1763), Add(GetC(S_1612, "HY", ref _ic[528]), dy_1764)), ((V)(0.3)));
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self1766, int _argc1767, V B_1773, V D_1774, V _a1771, V _a1772, V[] _rest1768) => {
V P3_1775 = default;
V set_1776 = default;
V zF_1777 = default;
V umeV_1778 = default;
double nw_1779 = 0;
V fr_1780 = default;
double s_1781 = 0;
V S2_1782 = default;
V W_1783 = default;
double YB_1784 = 0;
V xl_1785 = default;
V xr_1786 = default;
double NU_1787 = 0;
double e_1788 = 0;
V nrm_1789 = default;
V line_1790 = default;
V L_1791 = default;
V lerp_1792 = default;
JsStrBuf dS_1793 = null;
JsStrBuf dR_1794 = null;
V fr2_1795 = default;
double ti_1796 = 0;
JsStrBuf fd_1797 = null;
V PS_1798 = default;
Tup sj_1799 = default;
V kS_1800 = default;
V M2_1801 = default;
V flk_1802 = default;
V fatL_1803 = default;
if (_self1766.IsNullish) _self1766 = GlobalV;
{ V _t1804 = D_1774;
if (_t1804.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1804));
{ V _t1805 = Get(_t1804, "P3");
P3_1775 = _t1805; }
{ V _t1806 = Get(_t1804, "set");
set_1776 = _t1806; } }
zF_1777 = GetC(B_1773, "zF", ref _ic[529]);
umeV_1778 = Call(clamp_12, V.Undef, InvokeC(D_1774, "bv", ref _ic[531], ((V)("ume"))), ((V)(0D)), ((V)(1.2)));
nw_1779 = (ToNum(Call(clamp_12, V.Undef, InvokeC(D_1774, "bv", ref _ic[533], ((V)("nwr"))), ((V)((-1D))), ((V)(1D)))) * 3D);
Set(B_1773, "d", InvokeC(D_1774, "hull", ref _ic[536], Call(pillowHull_48, V.Undef, D_1774, GetC(B_1773, "rings", ref _ic[534]), ((V)(0D)), ((V)(1D)), Call(pillowHull_48, V.Undef, D_1774, GetC(B_1773, "rings", ref _ic[535]), ((V)(0D)), ((V)((-1D)))))));
fr_1780 = (GeN(GetC(D_1774, "front", ref _ic[537]), 0D) ? V.True : V.False);
s_1781 = (Truthy(fr_1780) ? 1D : (-1D));
S2_1782 = Fn((V _arrowThis1816, int _argc1807, V x_1813, V y_1814, V dz_1815, V _a1812, V[] _rest1808) => {
return Call(P3_1775, V.Undef, x_1813, y_1814, ((V)((s_1781 * ToNum(Add(Call(zF_1777, V.Undef, x_1813, y_1814), dz_1815))))));
}, 3, "", true);
InvokeC(GetC(B_1773, "DC", ref _ic[539]), "forEach", ref _ic[540], Fn((V _arrowThis1824, int _argc1817, V o_1823, V _a1820, V _a1821, V _a1822, V[] _rest1818) => {
return Call(set_1776, V.Undef, GetC(o_1823, "e", ref _ic[538]), ((V)("d")), Call(decD_26, V.Undef, o_1823, Fn((V _arrowThis1833, int _argc1825, V x_1831, V y_1832, V _a1829, V _a1830, V[] _rest1826) => {
return Call(S2_1782, V.Undef, x_1831, y_1832, ((V)(0.2)));
}, 2, "", true)));
}, 1, "", true));
InvokeC(GetC(B_1773, "BG", ref _ic[541]), "setAttribute", ref _ic[542], ((V)("opacity")), ((V)((Truthy(fr_1780) ? 0D : 1D))));
if (!(Truthy(fr_1780))) {
Call(set_1776, V.Undef, GetC(B_1773, "bkg", ref _ic[543]), ((V)("d")), InvokeC(InvokeC(GetC(B_1773, "BK", ref _ic[544]), "map", ref _ic[545], Fn((V _arrowThis1847, int _argc1834, V _a1836, V _a1837, V _a1838, V _a1839, V[] _rest1835) => {
V x_1842 = default;
V y_1844 = default;
V a_1846 = default;
{ V _t1840 = ListOf(_a1836);
{ V _t1841 = GetIdx(_t1840, 0D);
x_1842 = _t1841; }
{ V _t1843 = GetIdx(_t1840, 1D);
y_1844 = _t1843; }
{ V _t1845 = GetIdx(_t1840, 2D);
a_1846 = _t1845; }
}
return Call(polyW_18, V.Undef, Array_from(NewObj(1).Put("length", ((V)(10D))).V, Fn((V _arrowThis1856, int _argc1848, V __1854, V k_1855, V _a1852, V _a1853, V[] _rest1849) => {
double f_1857 = 0;
f_1857 = ((ToNum(k_1855) / 10D) * TAU_9);
return Call(S2_1782, V.Undef, ((V)((ToNum(Add(x_1842, ((V)(((1.65 * FdLibm.Cos(f_1857)) * FdLibm.Cos(ToNum(a_1846))))))) - ((0.8 * FdLibm.Sin(f_1857)) * FdLibm.Sin(ToNum(a_1846)))))), Add(Add(y_1844, ((V)(((1.65 * FdLibm.Cos(f_1857)) * FdLibm.Sin(ToNum(a_1846)))))), ((V)(((0.8 * FdLibm.Sin(f_1857)) * FdLibm.Cos(ToNum(a_1846)))))), ((V)(0.2)));
return default;
}, 2, "", true)));
}, 1, "", true)), "join", ref _ic[546], ((V)(""))));
}
W_1783 = GetC(B_1773, "SW", ref _ic[547]);
YB_1784 = 87.5;
xl_1785 = Fn((V _arrowThis1865, int _argc1858, V y_1864, V _a1861, V _a1862, V _a1863, V[] _rest1859) => {
return ((V)((31.5 - ((2D * (ToNum(y_1864) - 65.5)) / 22D))));
}, 1, "", true);
xr_1786 = Fn((V _arrowThis1873, int _argc1866, V y_1872, V _a1869, V _a1870, V _a1871, V[] _rest1867) => {
return ((V)((68.5 + ((2D * (ToNum(y_1872) - 65.5)) / 22D))));
}, 1, "", true);
NU_1787 = 16D;
e_1788 = 0.25;
nrm_1789 = FnTup((V _arrowThis1883, int _argc1874, V x_1880, V y_1881, V z_1882, V _a1879, V[] _rest1875) => {
double gx_1884 = 0;
double gy_1885 = 0;
double sg_1886 = 0;
double L__1887 = 0;
if ((System.Math.Abs(ToNum(z_1882)) < 0.05)) {
return new Tup(((V)(0D)), ((V)(1D)), ((V)(0D)));
}
gx_1884 = ((ToNum(Call(zF_1777, V.Undef, Add(x_1880, ((V)(e_1788))), y_1881)) - ToNum(Call(zF_1777, V.Undef, ((V)((ToNum(x_1880) - e_1788))), y_1881))) / (2D * e_1788));
gy_1885 = ((ToNum(Call(zF_1777, V.Undef, x_1880, Add(y_1881, ((V)(e_1788))))) - ToNum(Call(zF_1777, V.Undef, x_1880, ((V)((ToNum(y_1881) - e_1788)))))) / (2D * e_1788));
sg_1886 = (GtN(z_1882, 0D) ? 1D : (-1D));
L__1887 = Hypot(gx_1884, gy_1885, 1D);
return new Tup(((V)((((-gx_1884) * sg_1886) / L__1887))), ((V)((((-gy_1885) * sg_1886) / L__1887))), ((V)((sg_1886 / L__1887))));
return default;
}, 3, "", true);
line_1790 = Fn((V _arrowThis1895, int _argc1888, V u_1894, V _a1891, V _a1892, V _a1893, V[] _rest1889) => {
double x0_1896 = 0;
V y0_1897 = default;
V P_1898 = default;
V Y_1899 = default;
x0_1896 = (H1900(65D) + (ToNum(u_1894) * (H1901(65D) - H1900(65D))));
y0_1897 = Add(InvokeC(W_1783, "yt", ref _ic[548], ((V)(x0_1896))), ((V)(nw_1779)));
P_1898 = Arr();
Y_1899 = Arr();
{
double j_1902 = 0;
j_1902 = 0D;
while (true) {
if (!((j_1902 <= 6D))) break;
InvokeC(Y_1899, "push", ref _ic[550], Arr(Add(y0_1897, ((V)(((((YB_1784 - ToNum(GetC(B_1773, "b", ref _ic[549]))) - ToNum(y0_1897)) * j_1902) / 6D)))), ((V)(1D))));
j_1902++;
}
}
{
double j_1904 = 0;
j_1904 = 1D;
while (true) {
if (!((j_1904 <= 6D))) break;
InvokeC(Y_1899, "push", ref _ic[552], Arr(((V)((YB_1784 - (ToNum(GetC(B_1773, "b", ref _ic[551])) * (1D - FdLibm.Cos((((1D - (j_1904 / 6D)) * System.Math.PI) / 2D))))))), ((V)(1D))));
j_1904++;
}
}
{
double j_1906 = 0;
j_1906 = 1D;
while (true) {
if (!((j_1906 <= 6D))) break;
InvokeC(Y_1899, "push", ref _ic[554], Arr(((V)((YB_1784 - (ToNum(GetC(B_1773, "b", ref _ic[553])) * (1D - FdLibm.Cos((((j_1906 / 6D) * System.Math.PI) / 2D))))))), ((V)((-1D)))));
j_1906++;
}
}
{
double j_1908 = 0;
j_1908 = 1D;
while (true) {
if (!((j_1908 <= 6D))) break;
InvokeC(Y_1899, "push", ref _ic[557], Arr(((V)(((YB_1784 - ToNum(GetC(B_1773, "b", ref _ic[555]))) + (((ToNum(y0_1897) - (YB_1784 - ToNum(GetC(B_1773, "b", ref _ic[556])))) * j_1908) / 6D)))), ((V)((-1D)))));
j_1908++;
}
}
InvokeC(Y_1899, "forEach", ref _ic[559], Fn((V _arrowThis1922, int _argc1910, V _a1912, V j_1916, V _a1914, V _a1915, V[] _rest1911) => {
double yy_1923 = 0;
double x_1924 = 0;
double z_1925 = 0;
Tup n_1926 = default;
V y_1919 = default;
V sg_1921 = default;
{ V _t1917 = ListOf(_a1912);
{ V _t1918 = GetIdx(_t1917, 0D);
y_1919 = _t1918; }
{ V _t1920 = GetIdx(_t1917, 1D);
sg_1921 = _t1920; }
}
yy_1923 = Min(ToNum(y_1919), (YB_1784 - 0.02));
x_1924 = (H1900(yy_1923) + (ToNum(u_1894) * (H1901(yy_1923) - H1900(yy_1923))));
z_1925 = (ToNum(sg_1921) * ToNum(Call(zF_1777, V.Undef, ((V)(x_1924)), ((V)(yy_1923)))));
n_1926 = CallT(nrm_1789, V.Undef, ((V)(x_1924)), ((V)(yy_1923)), ((V)(z_1925)));
InvokeC(P_1898, "push", ref _ic[558], NewObj(3).Put("p", Call(P3_1775, V.Undef, ((V)(x_1924)), ((V)(yy_1923)), ((V)(z_1925)))).Put("f", Invoke(D_1774, "facing", ((V)(x_1924)), ((V)(yy_1923)), ((V)(z_1925)), n_1926.Get(0), n_1926.Get(1), n_1926.Get(2))).Put("rim", ((GtN(j_1916, 6D) && LtN(j_1916, 19D)) ? V.True : V.False)).V);
return default;
}, 2, "", true));
return P_1898;
return default;
}, 1, "", true);
L_1791 = Arr();
{
double i_1927 = 0;
i_1927 = 0D;
while (true) {
if (!((i_1927 <= NU_1787))) break;
InvokeC(L_1791, "push", ref _ic[560], Call(line_1790, V.Undef, ((V)((i_1927 / NU_1787)))));
i_1927++;
}
}
lerp_1792 = FnTup((V _arrowThis1938, int _argc1929, V a_1935, V c_1936, V t_1937, V _a1934, V[] _rest1930) => {
return new Tup(Add(GetIdx(a_1935, 0D), ((V)(((ToNum(GetIdx(c_1936, 0D)) - ToNum(GetIdx(a_1935, 0D))) * ToNum(t_1937))))), Add(GetIdx(a_1935, 1D), ((V)(((ToNum(GetIdx(c_1936, 1D)) - ToNum(GetIdx(a_1935, 1D))) * ToNum(t_1937))))));
}, 3, "", true);
dS_1793 = JsStrBuf.Local("");
dR_1794 = JsStrBuf.Local("");
{
double i_1939 = 0;
i_1939 = 0D;
while (true) {
if (!((i_1939 < NU_1787))) break;
V A_1941 = default;
V C_1942 = default;
V G_1943 = default;
V n_1944 = default;
double G0_1945 = 0;
V j0_1946 = default;
V j1_1947 = default;
V side_1948 = default;
V sa_1949 = default;
V sc_1950 = default;
V ra_1951 = default;
V rc_1952 = default;
A_1941 = GetIdx(L_1791, i_1939);
C_1942 = GetIdx(L_1791, (i_1939 + 1D));
G_1943 = InvokeC(A_1941, "map", ref _ic[563], Fn((V _arrowThis1961, int _argc1953, V q_1959, V j_1960, V _a1957, V _a1958, V[] _rest1954) => {
return ((V)((ToNum(Add(GetC(q_1959, "f", ref _ic[561]), GetC(GetK(C_1942, j_1960), "f", ref _ic[562]))) / 2D)));
}, 2, "", true));
n_1944 = GetC(G_1943, "length", ref _ic[564]);
G0_1945 = 0.05;
j0_1946 = InvokeC(G_1943, "findIndex", ref _ic[565], Fn((V _arrowThis1969, int _argc1962, V g_1968, V _a1965, V _a1966, V _a1967, V[] _rest1963) => {
return (GtN(g_1968, G0_1945) ? V.True : V.False);
}, 1, "", true));
if (LtN(j0_1946, 0D)) {
goto _cont1940;
}
j1_1947 = j0_1946;
while ((Lt(Add(j1_1947, ((V)(1D))), n_1944) && GtN(GetK(G_1943, Add(j1_1947, ((V)(1D)))), G0_1945))) {
PostInc(ref j1_1947, 1D);
}
side_1948 = Fn((V _arrowThis1978, int _argc1970, V pick_1976, V rimOnly_1977, V _a1974, V _a1975, V[] _rest1971) => {
V o_1979 = default;
V a0_1980 = default;
V a1_1981 = default;
V cut_1982 = default;
o_1979 = Arr();
a0_1980 = j0_1946;
a1_1981 = j1_1947;
if (Truthy(rimOnly_1977)) {
while ((Le(a0_1980, a1_1981) && !(Truthy(GetC(GetK(A_1941, a0_1980), "rim", ref _ic[566]))))) {
PostInc(ref a0_1980, 1D);
}
while ((Ge(a1_1981, a0_1980) && !(Truthy(GetC(GetK(A_1941, a1_1981), "rim", ref _ic[567]))))) {
PostInc(ref a1_1981, -1D);
}
if (Gt(a0_1980, a1_1981)) {
return V.Null;
}
}
cut_1982 = FnTup((V _arrowThis1991, int _argc1983, V j_1989, V k_1990, V _a1987, V _a1988, V[] _rest1984) => {
double t_1992 = 0;
t_1992 = ((ToNum(GetK(G_1943, j_1989)) - G0_1945) / ToNum((((V)((ToNum(GetK(G_1943, j_1989)) - ToNum(GetK(G_1943, k_1990))))) is var _t1993 && Truthy(_t1993) ? _t1993 : ((V)(1D)))));
return CallT(lerp_1792, V.Undef, GetC(GetK(pick_1976, j_1989), "p", ref _ic[568]), GetC(GetK(pick_1976, k_1990), "p", ref _ic[569]), ((V)(H387(t_1992, 0D, 1D))));
return default;
}, 2, "", true);
if ((!(Truthy(rimOnly_1977)) && GtN(j0_1946, 0D))) {
InvokeC(o_1979, "push", ref _ic[570], Call(cut_1982, V.Undef, j0_1946, ((V)((ToNum(j0_1946) - 1D)))));
}
{
V j_1994 = default;
j_1994 = a0_1980;
while (true) {
if (!(Le(j_1994, a1_1981))) break;
InvokeC(o_1979, "push", ref _ic[572], GetC(GetK(pick_1976, j_1994), "p", ref _ic[571]));
PostInc(ref j_1994, 1D);
}
}
if ((!(Truthy(rimOnly_1977)) && LtN(j1_1947, (ToNum(n_1944) - 1D)))) {
InvokeC(o_1979, "push", ref _ic[573], Call(cut_1982, V.Undef, j1_1947, Add(j1_1947, ((V)(1D)))));
}
return o_1979;
return default;
}, 2, "", true);
sa_1949 = Call(side_1948, V.Undef, A_1941);
sc_1950 = Call(side_1948, V.Undef, C_1942);
dS_1793.V(Call(polyW_18, V.Undef, InvokeC(sa_1949, "concat", ref _ic[576], InvokeC(InvokeC(sc_1950, "slice", ref _ic[574]), "reverse", ref _ic[575]))));
ra_1951 = Call(side_1948, V.Undef, A_1941, ((V)(1D)));
rc_1952 = Call(side_1948, V.Undef, C_1942, ((V)(1D)));
if (Truthy(((ra_1951 is var _t1996 && !Truthy(_t1996) ? _t1996 : rc_1952) is var _t1997 && !Truthy(_t1997) ? _t1997 : (GtN(GetC(ra_1951, "length", ref _ic[577]), 1D) ? V.True : V.False)))) {
dR_1794.V(Call(polyW_18, V.Undef, InvokeC(ra_1951, "concat", ref _ic[580], InvokeC(InvokeC(rc_1952, "slice", ref _ic[578]), "reverse", ref _ic[579]))));
}
_cont1940: ;
i_1939++;
}
}
Call(set_1776, V.Undef, GetC(W_1783, "st", ref _ic[581]), ((V)("d")), (((V)(dS_1793.Str)) is var _t1998 && Truthy(_t1998) ? _t1998 : ((V)("M0 0"))));
Call(set_1776, V.Undef, GetC(W_1783, "rim", ref _ic[582]), ((V)("d")), (((V)(dR_1794.Str)) is var _t1999 && Truthy(_t1999) ? _t1999 : ((V)("M0 0"))));
fr2_1795 = (Ge(GetC(GetIdx(GetIdx(L_1791, ((double)(ToInt32(NU_1787) >> (int)(ToUint32(1D) & 31)))), 0D), "f", ref _ic[583]), GetC(GetIdx(GetIdx(L_1791, ((double)(ToInt32(NU_1787) >> (int)(ToUint32(1D) & 31)))), 24D), "f", ref _ic[584])) ? V.True : V.False);
ti_1796 = (Truthy(fr2_1795) ? 0D : 24D);
Call(set_1776, V.Undef, GetC(W_1783, "edge", ref _ic[585]), ((V)("d")), (Call(runs_21, V.Undef, InvokeC(L_1791, "map", ref _ic[587], Fn((V _arrowThis2007, int _argc2000, V P_2006, V _a2003, V _a2004, V _a2005, V[] _rest2001) => {
return GetC(GetIdx(P_2006, ti_1796), "p", ref _ic[586]);
}, 1, "", true)), InvokeC(L_1791, "map", ref _ic[589], Fn((V _arrowThis2015, int _argc2008, V P_2014, V _a2011, V _a2012, V _a2013, V[] _rest2009) => {
return (GtN(GetC(GetIdx(P_2014, ti_1796), "f", ref _ic[588]), 0.05) ? V.True : V.False);
}, 1, "", true))) is var _t2016 && Truthy(_t2016) ? _t2016 : ((V)("M0 0"))));
fd_1797 = new JsStrBuf("");
InvokeC(Arr(((V)(0.084)), ((V)(0.216)), ((V)(0.354)), ((V)(0.495)), ((V)(0.641)), ((V)(0.781)), ((V)(0.916))), "forEach", ref _ic[594], Fn((V _arrowThis2024, int _argc2017, V u_2023, V _a2020, V _a2021, V _a2022, V[] _rest2018) => {
V P_2025 = default;
P_2025 = Call(line_1790, V.Undef, u_2023);
fd_1797.V(Call(runs_21, V.Undef, InvokeC(P_2025, "map", ref _ic[591], Fn((V _arrowThis2033, int _argc2026, V q_2032, V _a2029, V _a2030, V _a2031, V[] _rest2027) => {
return GetC(q_2032, "p", ref _ic[590]);
}, 1, "", true)), InvokeC(P_2025, "map", ref _ic[593], Fn((V _arrowThis2042, int _argc2034, V q_2040, V j_2041, V _a2038, V _a2039, V[] _rest2035) => {
return (((GtN(GetC(q_2040, "f", ref _ic[592]), 0.08) && GtN(j_2041, 0D)) && LtN(j_2041, 24D)) ? V.True : V.False);
}, 2, "", true))));
return default;
}, 1, "", true));
Call(set_1776, V.Undef, GetC(W_1783, "fib", ref _ic[595]), ((V)("d")), (((V)(fd_1797.Str)) is var _t2043 && Truthy(_t2043) ? _t2043 : ((V)("M0 0"))));
PS_1798 = Call(line_1790, V.Undef, ((V)((Truthy(fr2_1795) ? 0.06 : 0.94))));
sj_1799 = (Truthy(fr2_1795) ? new Tup(((V)(1D)), ((V)(5D))) : new Tup(((V)(19D)), ((V)(23D))));
Call(set_1776, V.Undef, GetC(W_1783, "shn", ref _ic[596]), ((V)("d")), (Call(runs_21, V.Undef, InvokeC(PS_1798, "map", ref _ic[598], Fn((V _arrowThis2051, int _argc2044, V q_2050, V _a2047, V _a2048, V _a2049, V[] _rest2045) => {
return GetC(q_2050, "p", ref _ic[597]);
}, 1, "", true)), InvokeC(PS_1798, "map", ref _ic[600], Fn((V _arrowThis2060, int _argc2052, V q_2058, V j_2059, V _a2056, V _a2057, V[] _rest2053) => {
return (((GtN(GetC(q_2058, "f", ref _ic[599]), 0.05) && Ge(j_2059, sj_1799.Get(0))) && Le(j_2059, sj_1799.Get(1))) ? V.True : V.False);
}, 2, "", true))) is var _t2061 && Truthy(_t2061) ? _t2061 : ((V)("M0 0"))));
kS_1800 = GetC(D_1774, "kS", ref _ic[601]);
M2_1801 = FnTup((V _arrowThis2070, int _argc2062, V a_2068, V c_2069, V _a2066, V _a2067, V[] _rest2063) => {
return new Tup(((V)((ToNum(Add(GetIdx(a_2068, 0D), GetIdx(c_2069, 0D))) / 2D))), ((V)((ToNum(Add(GetIdx(a_2068, 1D), GetIdx(c_2069, 1D))) / 2D))));
}, 2, "", true);
flk_1802 = Fn((V _arrowThis2080, int _argc2071, V o_2077, V C_2078, V r_2079, V _a2076, V[] _rest2072) => {
V P_2081 = default;
JsStrBuf d_2082 = null;
P_2081 = Arr();
{
double i_2083 = 0;
i_2083 = 0D;
while (true) {
if (!((i_2083 < 7D))) break;
double a_2085 = 0;
double rr_2086 = 0;
double x_2087 = 0;
double y_2088 = 0;
a_2085 = ((i_2083 * TAU_9) / 7D);
rr_2086 = (ToNum(r_2079) * (0.72 + (0.5 * ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(GetC(o_2077, "k", ref _ic[602])) * 7D) + i_2083))))))));
x_2087 = ((rr_2086 * FdLibm.Cos(a_2085)) * 1.32);
y_2088 = ((rr_2086 * FdLibm.Sin(a_2085)) * 0.74);
InvokeC(P_2081, "push", ref _ic[607], Arr(((V)((ToNum(Add(GetIdx(C_2078, 0D), ((V)((x_2087 * FdLibm.Cos(ToNum(GetC(o_2077, "rot", ref _ic[603])))))))) - (y_2088 * FdLibm.Sin(ToNum(GetC(o_2077, "rot", ref _ic[604]))))))), Add(Add(GetIdx(C_2078, 1D), ((V)((x_2087 * FdLibm.Sin(ToNum(GetC(o_2077, "rot", ref _ic[605]))))))), ((V)((y_2088 * FdLibm.Cos(ToNum(GetC(o_2077, "rot", ref _ic[606])))))))));
i_2083++;
}
}
d_2082 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(pt_15, V.Undef, Call(M2_1801, V.Undef, GetIdx(P_2081, 6D), GetIdx(P_2081, 0D)))).End());
{
double i_2089 = 0;
i_2089 = 0D;
while (true) {
if (!((i_2089 < 7D))) break;
d_2082.S("Q").V(Call(pt_15, V.Undef, GetIdx(P_2081, i_2089))).S(" ").V(Call(pt_15, V.Undef, Call(M2_1801, V.Undef, GetIdx(P_2081, i_2089), GetIdx(P_2081, ((i_2089 + 1D) % 7D)))));
i_2089++;
}
}
return ((V)(string.Concat(d_2082.Str, "Z")));
return default;
}, 3, "", true);
fatL_1803 = Fn((V _arrowThis2100, int _argc2091, V o_2097, V C_2098, V r_2099, V _a2096, V[] _rest2092) => {
V q_2101 = default;
q_2101 = FnTup((V _arrowThis2110, int _argc2102, V x_2108, V y_2109, V _a2106, V _a2107, V[] _rest2103) => {
return new Tup(((V)((ToNum(Add(GetIdx(C_2098, 0D), ((V)((ToNum(x_2108) * FdLibm.Cos(ToNum(GetC(o_2097, "rot", ref _ic[608])))))))) - (ToNum(y_2109) * FdLibm.Sin(ToNum(GetC(o_2097, "rot", ref _ic[609]))))))), Add(Add(GetIdx(C_2098, 1D), ((V)((ToNum(x_2108) * FdLibm.Sin(ToNum(GetC(o_2097, "rot", ref _ic[610]))))))), ((V)((ToNum(y_2109) * FdLibm.Cos(ToNum(GetC(o_2097, "rot", ref _ic[611]))))))));
}, 2, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(pt_15, V.Undef, Call(q_2101, V.Undef, ((V)(((-0.75) * ToNum(r_2099)))), ((V)(((-0.2) * ToNum(r_2099))))))).S("Q").V(Call(pt_15, V.Undef, Call(q_2101, V.Undef, ((V)(0D)), ((V)((0.12 * ToNum(r_2099))))))).S(" ").V(Call(pt_15, V.Undef, Call(q_2101, V.Undef, ((V)((0.72 * ToNum(r_2099)))), ((V)(((-0.14) * ToNum(r_2099))))))).S("M").V(Call(pt_15, V.Undef, Call(q_2101, V.Undef, ((V)(((-0.55) * ToNum(r_2099)))), ((V)((0.22 * ToNum(r_2099))))))).S("Q").V(Call(pt_15, V.Undef, Call(q_2101, V.Undef, ((V)(0D)), ((V)((0.5 * ToNum(r_2099))))))).S(" ").V(Call(pt_15, V.Undef, Call(q_2101, V.Undef, ((V)((0.5 * ToNum(r_2099)))), ((V)((0.26 * ToNum(r_2099))))))).End()));
return default;
}, 3, "", true);
Call(set_1776, V.Undef, GetC(B_1773, "shd", ref _ic[612]), ((V)("d")), Call(ellD_20, V.Undef, Call(P3_1775, V.Undef, ((V)(50D)), ((V)(20D)), ((V)(0D))), ((V)((((8.6 * ToNum(kS_1800)) * Max(0.35, System.Math.Abs(ToNum(GetC(D_1774, "front", ref _ic[613]))))) + (2.2 * ToNum(kS_1800))))), ((V)((1.7 * ToNum(kS_1800)))), ((V)(0D))));
InvokeC(SN_45, "order", ref _ic[633], GetC(B_1773, "SAL", ref _ic[614]), InvokeC(InvokeC(GetC(B_1773, "FK", ref _ic[630]), "map", ref _ic[631], Fn((V _arrowThis2127, int _argc2120, V o_2126, V _a2123, V _a2124, V _a2125, V[] _rest2121) => {
double up_2128 = 0;
V x_2129 = default;
double y_2130 = 0;
V C_2131 = default;
double r_2132 = 0;
up_2128 = (ToNum(umeV_1778) * (5D + (3D * ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(GetC(o_2126, "k", ref _ic[617])) * 5.3))))))));
x_2129 = Add(GetC(o_2126, "x", ref _ic[618]), ((V)((((ToNum(GetC(o_2126, "x", ref _ic[619])) - 50D) * 0.18) * ToNum(umeV_1778)))));
y_2130 = (ToNum(GetC(o_2126, "y", ref _ic[620])) - up_2128);
C_2131 = Call(P3_1775, V.Undef, x_2129, ((V)(y_2130)), GetC(o_2126, "z", ref _ic[621]));
r_2132 = (ToNum(GetC(o_2126, "r", ref _ic[622])) * ToNum(kS_1800));
Call(set_1776, V.Undef, GetC(o_2126, "b", ref _ic[623]), ((V)("d")), Call(flk_1802, V.Undef, o_2126, C_2131, ((V)(r_2132))));
if (Truthy(GetC(o_2126, "f", ref _ic[624]))) {
Call(set_1776, V.Undef, GetC(o_2126, "f", ref _ic[625]), ((V)("d")), Call(fatL_1803, V.Undef, o_2126, C_2131, ((V)(r_2132))));
}
return NewObj(3).Put("id", ((V)(JsStrBuf.Begin().S("f").V(GetC(o_2126, "k", ref _ic[626])).End()))).Put("e", GetC(o_2126, "g", ref _ic[627])).Put("z", InvokeC(D_1774, "Z3", ref _ic[629], x_2129, ((V)(y_2130)), GetC(o_2126, "z", ref _ic[628]))).V;
return default;
}, 1, "", true)), "sort", ref _ic[632], Fn((V _arrowThis2119, int _argc2111, V a_2117, V b_2118, V _a2115, V _a2116, V[] _rest2112) => {
return ((V)((ToNum(GetC(a_2117, "z", ref _ic[615])) - ToNum(GetC(b_2118, "z", ref _ic[616])))));
}, 2, "", true)));
return default;
}, 2, "draw", false)).V);
slabD_49 = Fn((V _arrowThis2144, int _argc2133, V D_2139, V Q_2140, V zf_2141, V zb_2142, V[] _rest2134) => {
V F_2145 = default;
V K_2146 = default;
V d_2147 = default;
V W_2143 = default;
W_2143 = (_argc2133 > 4 ? _rest2134[0] : V.Undef);
W_2143 = (W_2143 is var _t2148 && Truthy(_t2148) ? _t2148 : GetC(D_2139, "P3", ref _ic[634]));
F_2145 = InvokeC(Q_2140, "map", ref _ic[635], Fn((V _arrowThis2156, int _argc2149, V p_2155, V _a2152, V _a2153, V _a2154, V[] _rest2150) => {
return Call(W_2143, V.Undef, GetIdx(p_2155, 0D), GetIdx(p_2155, 1D), zf_2141);
}, 1, "", true));
K_2146 = InvokeC(Q_2140, "map", ref _ic[636], Fn((V _arrowThis2164, int _argc2157, V p_2163, V _a2160, V _a2161, V _a2162, V[] _rest2158) => {
return Call(W_2143, V.Undef, GetIdx(p_2163, 0D), GetIdx(p_2163, 1D), zb_2142);
}, 1, "", true));
d_2147 = Add(Call(polyW_18, V.Undef, F_2145), Call(polyW_18, V.Undef, K_2146));
{
double i_2165 = 0;
i_2165 = 0D;
while (true) {
if (!(Lt(((V)(i_2165)), GetC(Q_2140, "length", ref _ic[637])))) break;
double j_2167 = 0;
j_2167 = ((i_2165 + 1D) % ToNum(GetC(Q_2140, "length", ref _ic[638])));
d_2147 = Add(d_2147, Call(polyW_18, V.Undef, Arr(GetIdx(F_2145, i_2165), GetIdx(F_2145, j_2167), GetIdx(K_2146, j_2167), GetIdx(K_2146, i_2165))));
i_2165++;
}
}
return d_2147;
return default;
}, 5, "", true);
Set(GetC(SN_45, "h", ref _ic[639]), "slabD", slabD_49);
PEf_50 = Fn((V _arrowThis2177, int _argc2168, V D_2174, V EL_2175, V rT_2176, V _a2173, V[] _rest2169) => {
return FnTup((V _arrowThis2187, int _argc2178, V x_2184, V y_2185, V z_2186, V _a2183, V[] _rest2179) => {
V p_2188 = default;
p_2188 = InvokeC(D_2174, "P3", ref _ic[640], x_2184, y_2185, z_2186);
return new Tup(GetIdx(p_2188, 0D), Add(GetIdx(p_2188, 1D), ((V)((ToNum(EL_2175) * (ToNum(InvokeC(D_2174, "Z3", ref _ic[641], x_2184, y_2185, z_2186)) - ToNum(Call(rT_2176, V.Undef, y_2185))))))));
return default;
}, 3, "", true);
}, 3, "", true);
Set(MODELS_44, "toco", NewObj(2).Put("setup", Fn((V _self2189, int _argc2190, V S_2196, V _a2193, V _a2194, V _a2195, V[] _rest2191) => {
V sk_2197 = default;
V O_2198 = default;
double th_2199 = 0;
double W0_2200 = 0;
V Wy_2201 = default;
V lt_2202 = default;
V mt_2203 = default;
V LF_2204 = default;
V MF_2205 = default;
V SG_2206 = default;
V back_2207 = default;
V FG_2208 = default;
V F_2209 = default;
V add_2210 = default;
V sp_2211 = default;
V hl_2212 = default;
if (_self2189.IsNullish) _self2189 = GlobalV;
{ V _t2213 = S_2196;
if (_t2213.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2213));
{ V _t2214 = Get(_t2213, "sk");
sk_2197 = _t2214; } }
O_2198 = InvokeC(S_2196, "outline", ref _ic[642], sk_2197, ((V)(64D)));
th_2199 = 1.5;
W0_2200 = 9.5;
Wy_2201 = Fn((V _arrowThis2222, int _argc2215, V y_2221, V _a2218, V _a2219, V _a2220, V[] _rest2216) => {
return ((V)((W0_2200 * Pow(H387(((87.5 - ToNum(y_2221)) / 45.5), 0D, 1D), 0.85))));
}, 1, "", true);
lt_2202 = GetIdx(InvokeC(S_2196, "hide", ref _ic[649], Fn((V _arrowThis2230, int _argc2223, V q_2229, V _a2226, V _a2227, V _a2228, V[] _rest2224) => {
return (((GetC(q_2229, "inBody", ref _ic[643]) is var _t2231 && !Truthy(_t2231) ? _t2231 : InvokeC(NewRegExp(RX2, "^url", ""), "test", ref _ic[645], InvokeC(S_2196, "f", ref _ic[644], q_2229))) is var _t2232 && !Truthy(_t2232) ? _t2232 : (SEqS(GetC(q_2229, "tag", ref _ic[646]), "path") ? V.True : V.False)) is var _t2233 && !Truthy(_t2233) ? _t2233 : InvokeC(NewRegExp(RX4, "^M12\\.00 88", ""), "test", ref _ic[648], InvokeC(S_2196, "d", ref _ic[647], q_2229)));
}, 1, "", true)), 0D);
mt_2203 = GetIdx(InvokeC(S_2196, "hide", ref _ic[653], Fn((V _arrowThis2241, int _argc2234, V q_2240, V _a2237, V _a2238, V _a2239, V[] _rest2235) => {
return (GetC(q_2240, "inBody", ref _ic[650]) is var _t2242 && !Truthy(_t2242) ? _t2242 : InvokeC(NewRegExp(RX5, "^M11\\.50 88", ""), "test", ref _ic[652], InvokeC(S_2196, "d", ref _ic[651], q_2240)));
}, 1, "", true)), 0D);
InvokeC(S_2196, "hide", ref _ic[659], Fn((V _arrowThis2250, int _argc2243, V q_2249, V _a2246, V _a2247, V _a2248, V[] _rest2244) => {
return (GetC(q_2249, "inBody", ref _ic[654]) is var _t2251 && !Truthy(_t2251) ? _t2251 : ((((SEqS(GetC(q_2249, "tag", ref _ic[655]), "rect") || SEqS(InvokeC(S_2196, "s", ref _ic[656], q_2249), "#ffb02e")) || SEqS(InvokeC(S_2196, "f", ref _ic[657], q_2249), "#d9952a")) || SEqS(InvokeC(S_2196, "s", ref _ic[658], q_2249), "#fff6cf")) ? V.True : V.False));
}, 1, "", true));
LF_2204 = (Truthy(lt_2202) ? InvokeC(S_2196, "f", ref _ic[660], lt_2202) : ((V)("#86d24e")));
MF_2205 = (Truthy(mt_2203) ? InvokeC(S_2196, "f", ref _ic[661], mt_2203) : ((V)("#8a4526")));
SG_2206 = InvokeC(S_2196, "g", ref _ic[664], GetC(S_2196, "par", ref _ic[662]), GetC(sk_2197, "e", ref _ic[663]));
InvokeC(SG_2206, "appendChild", ref _ic[666], GetC(sk_2197, "e", ref _ic[665]));
back_2207 = Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", InvokeC(S_2196, "f", ref _ic[667], sk_2197)).V, SG_2206, GetC(sk_2197, "e", ref _ic[668]));
FG_2208 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, SG_2206, GetC(sk_2197, "e", ref _ic[669]));
F_2209 = Arr();
add_2210 = Fn((V _arrowThis2263, int _argc2252, V a_2258, V kind_2259, V dz_2260, V r_2261, V[] _rest2253) => {
V id_2262 = default;
id_2262 = (_argc2252 > 4 ? _rest2253[0] : V.Undef);
return InvokeC(F_2209, "push", ref _ic[671], NewObj(6).Put("a", a_2258).Put("kind", kind_2259).Put("dz", dz_2260).Put("r", r_2261).Put("id", Add(kind_2259, GetC(F_2209, "length", ref _ic[670]))).Put("e", Call(el_14, V.Undef, ((V)("path")), (SEqS(kind_2259, "l") ? NewObj(4).Put("fill", LF_2204).Put("stroke", ((V)("#4d9a2a"))).Put("stroke-width", ((V)(0.45))).Put("stroke-opacity", ((V)(0.55))).V : (SEqS(kind_2259, "m") ? NewObj(1).Put("fill", MF_2205).V : (SEqS(kind_2259, "t") ? NewObj(1).Put("fill", ((V)("#ff5a4a"))).V : NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffb02e"))).Put("stroke-width", ((V)(1.5))).Put("stroke-linecap", ((V)("round"))).V))), FG_2208)).V);
}, 5, "", true);
{
double i_2264 = 0;
i_2264 = 0D;
while (true) {
if (!((i_2264 < 13D))) break;
Call(add_2210, V.Undef, ((V)((0.08 + (i_2264 * 0.07)))), ((V)("m")), ((V)(((NumTruthy((i_2264 % 2D)) ? 1D : (-1D)) * 0.3))), ((V)(3.6)));
i_2264++;
}
}
{
double i_2266 = 0;
i_2266 = 0D;
while (true) {
if (!((i_2266 < 30D))) break;
Call(add_2210, V.Undef, ((V)((0.025 + (i_2266 * 0.0328)))), ((V)("l")), GetIdx(Arr(((V)((-0.45))), ((V)(0.1)), ((V)(0.5)), ((V)((-0.1))), ((V)(0.35)), ((V)((-0.35)))), (i_2266 % 6D)), ((V)((3.3 + ((i_2266 % 3D) * 0.45)))));
i_2266++;
}
}
InvokeC(Arr(Arr(((V)(0.16)), ((V)(0.2))), Arr(((V)(0.36)), ((V)((-0.3)))), Arr(((V)(0.62)), ((V)(0.3))), Arr(((V)(0.84)), ((V)((-0.2))))), "forEach", ref _ic[672], Fn((V _arrowThis2279, int _argc2268, V _a2270, V _a2271, V _a2272, V _a2273, V[] _rest2269) => {
V a_2276 = default;
V dz_2278 = default;
{ V _t2274 = ListOf(_a2270);
{ V _t2275 = GetIdx(_t2274, 0D);
a_2276 = _t2275; }
{ V _t2277 = GetIdx(_t2274, 1D);
dz_2278 = _t2277; }
}
return Call(add_2210, V.Undef, a_2276, ((V)("t")), dz_2278, ((V)(2.7)));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(0.24)), ((V)(0.1))), Arr(((V)(0.5)), ((V)((-0.2)))), Arr(((V)(0.7)), ((V)(0.25))), Arr(((V)(0.92)), ((V)(0D)))), "forEach", ref _ic[673], Fn((V _arrowThis2291, int _argc2280, V _a2282, V _a2283, V _a2284, V _a2285, V[] _rest2281) => {
V a_2288 = default;
V dz_2290 = default;
{ V _t2286 = ListOf(_a2282);
{ V _t2287 = GetIdx(_t2286, 0D);
a_2288 = _t2287; }
{ V _t2289 = GetIdx(_t2286, 1D);
dz_2290 = _t2289; }
}
return Call(add_2210, V.Undef, a_2288, ((V)("c")), dz_2290, ((V)(2.4)));
}, 1, "", true));
sp_2211 = InvokeC(S_2196, "path", ref _ic[674], NewObj(2).Put("fill", ((V)("#d9952a"))).Put("opacity", ((V)(0.5))).V);
hl_2212 = InvokeC(S_2196, "path", ref _ic[675], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#fff6cf"))).Put("stroke-width", ((V)(1.2))).Put("opacity", ((V)(0.7))).Put("stroke-linecap", ((V)("round"))).V);
return NewObj(16).Put("O", O_2198).Put("th", ((V)(th_2199))).Put("Wy", Wy_2201).Put("SG", SG_2206).Put("back", back_2207).Put("FG", FG_2208).Put("F", F_2209).Put("sp", sp_2211).Put("hl", hl_2212).Put("slab", ((V)(1D))).Put("rx", ((V)(38D))).Put("ya", ((V)(44D))).Put("yb", ((V)(86D))).Put("rT", Fn((V _arrowThis2299, int _argc2292, V y_2298, V _a2295, V _a2296, V _a2297, V[] _rest2293) => {
return Call(halfW_39, V.Undef, O_2198, y_2298);
}, 1, "rT", true)).Put("zAt", Fn((V _arrowThis2308, int _argc2300, V x_2306, V y_2307, V _a2304, V _a2305, V[] _rest2301) => {
return Add(Call(Wy_2201, V.Undef, y_2307), ((V)(th_2199)));
}, 2, "zAt", true)).Put("zE", Fn((V _arrowThis2317, int _argc2309, V dx_2315, V dy_2316, V _a2313, V _a2314, V[] _rest2310) => {
return Add(Add(Call(Wy_2201, V.Undef, Add(GetC(S_2196, "HY", ref _ic[676]), dy_2316)), ((V)(th_2199))), ((V)(0.3)));
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self2318, int _argc2319, V B_2325, V D_2326, V _a2323, V _a2324, V[] _rest2320) => {
V P3_2327 = default;
V Z3_2328 = default;
V set_2329 = default;
V snap_2330 = default;
double k_2331 = 0;
V W_2332 = default;
V th_2333 = default;
V fr_2334 = default;
V sh_2335 = default;
V L_2336 = default;
double s_2337 = 0;
V SP_2338 = default;
V hp_2339 = default;
if (_self2318.IsNullish) _self2318 = GlobalV;
{ V _t2340 = D_2326;
if (_t2340.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2340));
{ V _t2341 = Get(_t2340, "P3");
P3_2327 = _t2341; }
{ V _t2342 = Get(_t2340, "Z3");
Z3_2328 = _t2342; }
{ V _t2343 = Get(_t2340, "set");
set_2329 = _t2343; } }
snap_2330 = Call(clamp_12, V.Undef, InvokeC(D_2326, "bv", ref _ic[678], ((V)("snap"))), ((V)((-0.8))), ((V)(1.6)));
k_2331 = (1D + (ToNum(snap_2330) * 0.6));
W_2332 = Fn((V _arrowThis2351, int _argc2344, V y_2350, V _a2347, V _a2348, V _a2349, V[] _rest2345) => {
return ((V)((ToNum(InvokeC(B_2325, "Wy", ref _ic[679], y_2350)) * k_2331)));
}, 1, "", true);
th_2333 = GetC(B_2325, "th", ref _ic[680]);
fr_2334 = (GeN(GetC(D_2326, "front", ref _ic[681]), 0D) ? V.True : V.False);
sh_2335 = Fn((V _arrowThis2359, int _argc2352, V sg_2358, V _a2355, V _a2356, V _a2357, V[] _rest2353) => {
V o_2360 = default;
o_2360 = Arr();
InvokeC(GetC(B_2325, "O", ref _ic[684]), "forEach", ref _ic[685], Fn((V _arrowThis2368, int _argc2361, V p_2367, V _a2364, V _a2365, V _a2366, V[] _rest2362) => {
V z_2369 = default;
z_2369 = Call(W_2332, V.Undef, GetIdx(p_2367, 1D));
InvokeC(o_2360, "push", ref _ic[682], Call(P3_2327, V.Undef, GetIdx(p_2367, 0D), GetIdx(p_2367, 1D), ((V)((ToNum(sg_2358) * ToNum(z_2369))))));
InvokeC(o_2360, "push", ref _ic[683], Call(P3_2327, V.Undef, GetIdx(p_2367, 0D), GetIdx(p_2367, 1D), ((V)((ToNum(sg_2358) * ToNum(Add(z_2369, th_2333)))))));
return default;
}, 1, "", true));
return InvokeC(D_2326, "hull", ref _ic[686], o_2360);
return default;
}, 1, "", true);
Set(B_2325, "d", Call(sh_2335, V.Undef, ((V)(1D))));
Call(set_2329, V.Undef, GetC(B_2325, "back", ref _ic[687]), ((V)("d")), Call(sh_2335, V.Undef, ((V)((-1D)))));
L_2336 = InvokeC(InvokeC(GetC(B_2325, "F", ref _ic[710]), "map", ref _ic[711], Fn((V _arrowThis2387, int _argc2379, V o_2385, V i_2386, V _a2383, V _a2384, V[] _rest2380) => {
double a_2388 = 0;
double @out_2389 = 0;
double wob_2390 = 0;
double x_2391 = 0;
double y_2392 = 0;
double z_2393 = 0;
V C_2394 = default;
double r_2395 = 0;
a_2388 = (System.Math.PI * (1D - ToNum(GetC(o_2385, "a", ref _ic[690]))));
@out_2389 = (SEqS(GetC(o_2385, "kind", ref _ic[694]), "l") ? (1.8 + ((ToNum(GetC(o_2385, "r", ref _ic[691])) - 3.3) * 1.4)) : (SEqS(GetC(o_2385, "kind", ref _ic[693]), "m") ? 1.2 : (SEqS(GetC(o_2385, "kind", ref _ic[692]), "t") ? 3.4 : 4.2)));
wob_2390 = ((FdLibm.Sin(((ToNum(GetC(D_2326, "ts", ref _ic[695])) * 3D) + (ToNum(i_2386) * 1.7))) * 0.4) + ((ToNum(snap_2330) * FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_2326, "ts", ref _ic[696])) * 18D))), i_2386)))) * 0.8));
x_2391 = ((50D + ((38D + @out_2389) * FdLibm.Cos(a_2388))) + (ToNum(GetC(D_2326, "ox", ref _ic[697])) * 0.15));
y_2392 = ((86D - (((44D + @out_2389) + wob_2390) * FdLibm.Sin(a_2388))) - (ToNum(GetC(D_2326, "oy", ref _ic[698])) * 0.25));
z_2393 = ((ToNum(GetC(o_2385, "dz", ref _ic[699])) * ToNum(Call(W_2332, V.Undef, ((V)(y_2392))))) * 1.6);
C_2394 = Call(P3_2327, V.Undef, ((V)(x_2391)), ((V)(y_2392)), ((V)(z_2393)));
r_2395 = ((ToNum(GetC(o_2385, "r", ref _ic[700])) * ToNum(GetC(D_2326, "kS", ref _ic[701]))) * (SEqS(GetC(o_2385, "kind", ref _ic[702]), "l") ? (1D + H387((ToNum(Call(W_2332, V.Undef, ((V)(y_2392)))) / 14D), 0D, 0.4)) : 1D));
if (SEqS(GetC(o_2385, "kind", ref _ic[703]), "c")) {
Tup t_2396 = default;
t_2396 = new Tup(((V)(FdLibm.Cos((a_2388 + 1.2)))), ((V)((-FdLibm.Sin((a_2388 + 1.2))))));
Call(set_2329, V.Undef, GetC(o_2385, "e", ref _ic[704]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(pt_15, V.Undef, Arr(((V)((ToNum(GetIdx(C_2394, 0D)) - (ToNum(t_2396.Get(0)) * r_2395)))), ((V)((ToNum(GetIdx(C_2394, 1D)) - (ToNum(t_2396.Get(1)) * r_2395))))))).S("L").V(Call(pt_15, V.Undef, Arr(Add(GetIdx(C_2394, 0D), ((V)((ToNum(t_2396.Get(0)) * r_2395)))), Add(GetIdx(C_2394, 1D), ((V)((ToNum(t_2396.Get(1)) * r_2395))))))).End())));
} else {
if (SEqS(GetC(o_2385, "kind", ref _ic[705]), "t")) {
Call(set_2329, V.Undef, GetC(o_2385, "e", ref _ic[706]), ((V)("d")), Call(ellD_20, V.Undef, C_2394, ((V)(r_2395)), ((V)((r_2395 * 0.9))), ((V)((-a_2388)))));
} else {
Call(set_2329, V.Undef, GetC(o_2385, "e", ref _ic[707]), ((V)("d")), Call(circD_19, V.Undef, C_2394, ((V)(r_2395))));
}
}
return NewObj(3).Put("id", GetC(o_2385, "id", ref _ic[708])).Put("e", GetC(o_2385, "e", ref _ic[709])).Put("z", Call(Z3_2328, V.Undef, ((V)(x_2391)), ((V)(y_2392)), ((V)(z_2393)))).V;
return default;
}, 2, "", true)), "sort", ref _ic[712], Fn((V _arrowThis2378, int _argc2370, V a_2376, V b_2377, V _a2374, V _a2375, V[] _rest2371) => {
return ((V)((ToNum(GetC(a_2376, "z", ref _ic[688])) - ToNum(GetC(b_2377, "z", ref _ic[689])))));
}, 2, "", true));
InvokeC(SN_45, "order", ref _ic[714], GetC(B_2325, "FG", ref _ic[713]), L_2336);
s_2337 = (Truthy(fr_2334) ? 1D : (-1D));
SP_2338 = Arr(Arr(((V)(24D)), ((V)(78D))), Arr(((V)(76D)), ((V)(79D))), Arr(((V)(31D)), ((V)(84D))), Arr(((V)(69D)), ((V)(84D))), Arr(((V)(22D)), ((V)(64D))), Arr(((V)(78D)), ((V)(63D))), Arr(((V)(36D)), ((V)(49D))), Arr(((V)(64D)), ((V)(48D))), Arr(((V)(45D)), ((V)(70D))), Arr(((V)(57D)), ((V)(77D))));
Call(set_2329, V.Undef, GetC(B_2325, "sp", ref _ic[715]), ((V)("d")), InvokeC(InvokeC(SP_2338, "map", ref _ic[717], Fn((V _arrowThis2408, int _argc2397, V _a2399, V _a2400, V _a2401, V _a2402, V[] _rest2398) => {
V x_2405 = default;
V y_2407 = default;
{ V _t2403 = ListOf(_a2399);
{ V _t2404 = GetIdx(_t2403, 0D);
x_2405 = _t2404; }
{ V _t2406 = GetIdx(_t2403, 1D);
y_2407 = _t2406; }
}
return Call(circD_19, V.Undef, Call(P3_2327, V.Undef, x_2405, y_2407, ((V)((s_2337 * ToNum(Add(Add(Call(W_2332, V.Undef, y_2407), th_2333), ((V)(0.1)))))))), ((V)((0.8 * ToNum(GetC(D_2326, "kS", ref _ic[716]))))));
}, 1, "", true)), "join", ref _ic[718], ((V)(""))));
hp_2339 = Arr();
{
double i_2409 = 0;
i_2409 = 0D;
while (true) {
if (!((i_2409 <= 24D))) break;
double a_2411 = 0;
double x_2412 = 0;
double y_2413 = 0;
a_2411 = ((System.Math.PI * i_2409) / 24D);
x_2412 = (50D + (33.5 * FdLibm.Cos(a_2411)));
y_2413 = (86D - (39.5 * FdLibm.Sin(a_2411)));
InvokeC(hp_2339, "push", ref _ic[719], Call(P3_2327, V.Undef, ((V)(x_2412)), ((V)(y_2413)), ((V)((s_2337 * ToNum(Add(Add(Call(W_2332, V.Undef, ((V)(y_2413))), th_2333), ((V)(0.15)))))))));
i_2409++;
}
}
Call(set_2329, V.Undef, GetC(B_2325, "hl", ref _ic[720]), ((V)("d")), Call(runs_21, V.Undef, hp_2339, InvokeC(hp_2339, "map", ref _ic[721], Fn((V _arrowThis2420, int _argc2414, V _a2416, V _a2417, V _a2418, V _a2419, V[] _rest2415) => {
return (true ? V.True : V.False);
}, 0, "", true))));
InvokeC(SN_45, "order", ref _ic[733], GetC(B_2325, "SG", ref _ic[722]), (Truthy(fr_2334) ? Arr(NewObj(2).Put("id", ((V)("b"))).Put("e", GetC(B_2325, "back", ref _ic[723])).V, NewObj(2).Put("id", ((V)("f"))).Put("e", GetC(B_2325, "FG", ref _ic[724])).V, NewObj(2).Put("id", ((V)("s"))).Put("e", GetC(GetC(GetC(B_2325, "S", ref _ic[725]), "sk", ref _ic[726]), "e", ref _ic[727])).V) : Arr(NewObj(2).Put("id", ((V)("s"))).Put("e", GetC(GetC(GetC(B_2325, "S", ref _ic[728]), "sk", ref _ic[729]), "e", ref _ic[730])).V, NewObj(2).Put("id", ((V)("f"))).Put("e", GetC(B_2325, "FG", ref _ic[731])).V, NewObj(2).Put("id", ((V)("b"))).Put("e", GetC(B_2325, "back", ref _ic[732])).V)));
return default;
}, 2, "draw", false)).V);
Set(MODELS_44, "churro", NewObj(2).Put("setup", Fn((V _self2421, int _argc2422, V S_2428, V _a2425, V _a2426, V _a2427, V[] _rest2423) => {
V sk_2429 = default;
V O_2430 = default;
V rT_2431 = default;
V ch_2432 = default;
V CF_2433 = default;
V sh_2434 = default;
V gv_2435 = default;
V cr_2436 = default;
V sug_2437 = default;
V dz_2438 = default;
V dzh_2439 = default;
V cap_2440 = default;
V cg_2441 = default;
V cg2_2442 = default;
V SU_2443 = default;
V DR_2444 = default;
V yd_2445 = default;
V DZ_2446 = default;
V pre_2447 = default;
if (_self2421.IsNullish) _self2421 = GlobalV;
{ V _t2448 = S_2428;
if (_t2448.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2448));
{ V _t2449 = Get(_t2448, "sk");
sk_2429 = _t2449; } }
O_2430 = InvokeC(S_2428, "outline", ref _ic[734], sk_2429, ((V)(64D)));
rT_2431 = Fn((V _arrowThis2457, int _argc2450, V y_2456, V _a2453, V _a2454, V _a2455, V[] _rest2451) => {
return Call(halfW_39, V.Undef, O_2430, Call(clamp_12, V.Undef, y_2456, ((V)(12.2)), ((V)(86.8))));
}, 1, "", true);
ch_2432 = GetIdx(InvokeC(S_2428, "hide", ref _ic[738], Fn((V _arrowThis2465, int _argc2458, V q_2464, V _a2461, V _a2462, V _a2463, V[] _rest2459) => {
return (GetC(q_2464, "inBody", ref _ic[735]) is var _t2466 && !Truthy(_t2466) ? _t2466 : InvokeC(NewRegExp(RX6, "^M29 \\d+ L29 22", ""), "test", ref _ic[737], InvokeC(S_2428, "d", ref _ic[736], q_2464)));
}, 1, "", true)), 0D);
CF_2433 = (Truthy(ch_2432) ? InvokeC(S_2428, "f", ref _ic[739], ch_2432) : ((V)("#5e3620")));
InvokeC(S_2428, "hide", ref _ic[748], Fn((V _arrowThis2474, int _argc2467, V q_2473, V _a2470, V _a2471, V _a2472, V[] _rest2468) => {
return (GetC(q_2473, "inBody", ref _ic[740]) is var _t2480 && !Truthy(_t2480) ? _t2480 : (((((InvokeC(S_2428, "dk", ref _ic[741], q_2473, ((V)("dz"))) is var _t2475 && Truthy(_t2475) ? _t2475 : (SEqS(InvokeC(S_2428, "s", ref _ic[742], q_2473), "#9a5420") ? V.True : V.False)) is var _t2476 && Truthy(_t2476) ? _t2476 : (SEqS(InvokeC(S_2428, "s", ref _ic[743], q_2473), "#ffe8c0") ? V.True : V.False)) is var _t2477 && Truthy(_t2477) ? _t2477 : (SEqS(InvokeC(S_2428, "s", ref _ic[744], q_2473), "#b8865e") ? V.True : V.False)) is var _t2478 && Truthy(_t2478) ? _t2478 : (SEqS(InvokeC(S_2428, "s", ref _ic[745], q_2473), "#a87652") ? V.True : V.False)) is var _t2479 && Truthy(_t2479) ? _t2479 : ((SEqS(GetC(q_2473, "tag", ref _ic[746]), "circle") && SEqS(InvokeC(S_2428, "f", ref _ic[747], q_2473), "#ffffff")) ? V.True : V.False)));
}, 1, "", true));
sh_2434 = InvokeC(S_2428, "path", ref _ic[750], NewObj(1).Put("fill", InvokeC(S_2428, "lgrad", ref _ic[749], ((V)("crsh")), Arr(Arr(((V)(0D)), ((V)("#6a3410")), ((V)(0.38))), Arr(((V)(0.16)), ((V)("#6a3410")), ((V)(0.08))), Arr(((V)(0.32)), ((V)("#fff2d0")), ((V)(0.34))), Arr(((V)(0.48)), ((V)("#fff2d0")), ((V)(0D))), Arr(((V)(0.78)), ((V)("#4a2008")), ((V)(0.06))), Arr(((V)(1D)), ((V)("#4a2008")), ((V)(0.42)))))).V);
gv_2435 = InvokeC(S_2428, "path", ref _ic[751], NewObj(6).Put("fill", ((V)("none"))).Put("stroke", ((V)("#9a5420"))).Put("stroke-width", ((V)(1.1))).Put("opacity", ((V)(0.55))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V);
cr_2436 = InvokeC(S_2428, "path", ref _ic[752], NewObj(6).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffe8c0"))).Put("stroke-width", ((V)(0.85))).Put("opacity", ((V)(0.6))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V);
sug_2437 = InvokeC(S_2428, "path", ref _ic[753], NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.9))).V);
dz_2438 = InvokeC(S_2428, "path", ref _ic[754], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#4e2c18"))).Put("stroke-width", ((V)(2.1))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V);
dzh_2439 = InvokeC(S_2428, "path", ref _ic[755], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#9a6a48"))).Put("stroke-width", ((V)(0.6))).Put("opacity", ((V)(0.8))).Put("stroke-linecap", ((V)("round"))).V);
cap_2440 = InvokeC(S_2428, "path", ref _ic[756], NewObj(1).Put("fill", CF_2433).V);
cg_2441 = InvokeC(S_2428, "path", ref _ic[757], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#b8865e"))).Put("stroke-width", ((V)(1.1))).Put("opacity", ((V)(0.7))).Put("stroke-linecap", ((V)("round"))).V);
cg2_2442 = InvokeC(S_2428, "path", ref _ic[758], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#a87652"))).Put("stroke-width", ((V)(1.2))).Put("opacity", ((V)(0.55))).Put("stroke-linecap", ((V)("round"))).V);
SU_2443 = InvokeC(Array_from(NewObj(1).Put("length", ((V)(30D))).V, FnTup((V _arrowThis2501, int _argc2493, V __2499, V i_2500, V _a2497, V _a2498, V[] _rest2494) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_2500) * 3.1))))) * TAU_9))), ((V)((46D + (ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_2500) * 7.7))))) * 38D)))));
}, 2, "", true)), "filter", ref _ic[759], Fn((V _arrowThis2492, int _argc2481, V _a2483, V _a2484, V _a2485, V _a2486, V[] _rest2482) => {
V f_2489 = default;
V y_2491 = default;
{ V _t2487 = ListOf(_a2483);
{ V _t2488 = GetIdx(_t2487, 0D);
f_2489 = _t2488; }
{ V _t2490 = GetIdx(_t2487, 1D);
y_2491 = _t2490; }
}
return (!((((System.Math.Abs(FdLibm.Atan2(FdLibm.Sin(ToNum(f_2489)), FdLibm.Cos(ToNum(f_2489)))) < 0.62) && GtN(y_2491, 41D)) && LtN(y_2491, 64D))) ? V.True : V.False);
}, 1, "", true));
DR_2444 = Arr(Arr(((V)(0D)), ((V)(6.5)), ((V)(0.17))), Arr(((V)(0.5)), ((V)(2.2)), ((V)(0.13))), Arr(((V)((-0.5))), ((V)(2.4)), ((V)(0.13))), Arr(((V)(0.98)), ((V)(9.5)), ((V)(0.15))), Arr(((V)((-0.98))), ((V)(10.5)), ((V)(0.15))), Arr(((V)(1.75)), ((V)(7D)), ((V)(0.16))), Arr(((V)((-1.8))), ((V)(8.5)), ((V)(0.14))), Arr(((V)(2.5)), ((V)(10D)), ((V)(0.15))), Arr(((V)((-2.55))), ((V)(6.5)), ((V)(0.16))), Arr(((V)(3.14)), ((V)(9D)), ((V)(0.17))));
yd_2445 = Fn((V _arrowThis2509, int _argc2502, V f_2508, V _a2505, V _a2506, V _a2507, V[] _rest2503) => {
double y_2510 = 0;
y_2510 = (37D + (1.2 * FdLibm.Sin(((5D * ToNum(f_2508)) + 0.7))));
InvokeC(DR_2444, "forEach", ref _ic[760], Fn((V _arrowThis2524, int _argc2511, V _a2513, V _a2514, V _a2515, V _a2516, V[] _rest2512) => {
double d_2525 = 0;
V c_2519 = default;
V L_2521 = default;
V w_2523 = default;
{ V _t2517 = ListOf(_a2513);
{ V _t2518 = GetIdx(_t2517, 0D);
c_2519 = _t2518; }
{ V _t2520 = GetIdx(_t2517, 1D);
L_2521 = _t2520; }
{ V _t2522 = GetIdx(_t2517, 2D);
w_2523 = _t2522; }
}
d_2525 = (FdLibm.Atan2(FdLibm.Sin((ToNum(f_2508) - ToNum(c_2519))), FdLibm.Cos((ToNum(f_2508) - ToNum(c_2519)))) / ToNum(w_2523));
if ((System.Math.Abs(d_2525) < 1D)) {
y_2510 = Max(y_2510, (37D + (ToNum(L_2521) * System.Math.Sqrt((1D - (d_2525 * d_2525))))));
}
return default;
}, 1, "", true));
return ((V)(y_2510));
return default;
}, 1, "", true);
DZ_2446 = Arr(Arr(((V)(67D)), ((V)(0.4)), ((V)(1.1))), Arr(((V)(75.2)), ((V)(2.3)), ((V)(4D))), Arr(((V)(83D)), ((V)(4.3)), ((V)(2.6))));
pre_2447 = Fn((V _arrowThis2533, int _argc2526, V P_2532, V _a2529, V _a2530, V _a2531, V[] _rest2527) => {
V c_2534 = default;
c_2534 = Call(clamp_12, V.Undef, (((V)(ToNum(GetC(P_2532, "cork", ref _ic[762])))) is var _t2536 && Truthy(_t2536) ? _t2536 : ((V)(0D))), ((V)((-1.2))), ((V)(1.2)));
return (Truthy(c_2534) ? Object_assign(NewObj(0).V, P_2532, NewObj(2).Put("spin", Add((((V)(ToNum(GetC(P_2532, "spin", ref _ic[763])))) is var _t2537 && Truthy(_t2537) ? _t2537 : ((V)(0D))), ((V)((ToNum(c_2534) * 17D))))).Put("hyaw", Add((((V)(ToNum(GetC(P_2532, "hyaw", ref _ic[764])))) is var _t2538 && Truthy(_t2538) ? _t2538 : ((V)(0D))), ((V)((ToNum(c_2534) * 0.2))))).V) : P_2532);
return default;
}, 1, "", true);
return NewObj(19).Put("O", O_2430).Put("rT", rT_2431).Put("sh", sh_2434).Put("gv", gv_2435).Put("cr", cr_2436).Put("sug", sug_2437).Put("dz", dz_2438).Put("dzh", dzh_2439).Put("cap", cap_2440).Put("cg", cg_2441).Put("cg2", cg2_2442).Put("SU", SU_2443).Put("yd", yd_2445).Put("DZ", DZ_2446).Put("pre", pre_2447).Put("rx", ((V)(21D))).Put("ya", ((V)(22D))).Put("yb", ((V)(82D))).Put("zE", Fn((V _arrowThis2547, int _argc2539, V dx_2545, V dy_2546, V _a2543, V _a2544, V[] _rest2540) => {
V r_2548 = default;
r_2548 = Call(rT_2431, V.Undef, Add(GetC(S_2428, "HY", ref _ic[765]), dy_2546));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_2548) * ToNum(r_2548)) - (ToNum(dx_2545) * ToNum(dx_2545))))) + 0.3)));
return default;
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self2549, int _argc2550, V B_2556, V D_2557, V _a2554, V _a2555, V[] _rest2551) => {
V P3_2558 = default;
V set_2559 = default;
V rT_2560 = default;
V cork_2561 = default;
V P_2562 = default;
V vis_2563 = default;
V hp_2564 = default;
V fz_2565 = default;
V tw_2566 = default;
JsStrBuf gd_2567 = null;
JsStrBuf cd_2568 = null;
JsStrBuf zd_2569 = null;
JsStrBuf zh_2570 = null;
V A_2571 = default;
if (_self2549.IsNullish) _self2549 = GlobalV;
{ V _t2572 = D_2557;
if (_t2572.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2572));
{ V _t2573 = Get(_t2572, "P3");
P3_2558 = _t2573; }
{ V _t2574 = Get(_t2572, "set");
set_2559 = _t2574; } }
rT_2560 = GetC(B_2556, "rT", ref _ic[766]);
cork_2561 = Call(clamp_12, V.Undef, InvokeC(D_2557, "bv", ref _ic[768], ((V)("cork"))), ((V)((-1.2))), ((V)(1.2)));
P_2562 = Fn((V _arrowThis2584, int _argc2575, V f_2581, V y_2582, V k_2583, V _a2580, V[] _rest2576) => {
double r_2585 = 0;
r_2585 = (ToNum(Call(rT_2560, V.Undef, y_2582)) * ToNum((k_2583 is var _t2586 && Truthy(_t2586) ? _t2586 : ((V)(1D)))));
return Call(P3_2558, V.Undef, ((V)((50D + (r_2585 * FdLibm.Sin(ToNum(f_2581)))))), y_2582, ((V)((r_2585 * FdLibm.Cos(ToNum(f_2581))))));
return default;
}, 3, "", true);
vis_2563 = Fn((V _arrowThis2595, int _argc2587, V f_2593, V y_2594, V _a2591, V _a2592, V[] _rest2588) => {
V r_2596 = default;
r_2596 = Call(rT_2560, V.Undef, y_2594);
return (GtN(Invoke(D_2557, "facing", ((V)((50D + (ToNum(r_2596) * FdLibm.Sin(ToNum(f_2593)))))), y_2594, ((V)((ToNum(r_2596) * FdLibm.Cos(ToNum(f_2593))))), ((V)(FdLibm.Sin(ToNum(f_2593)))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(f_2593))))), 0.01) ? V.True : V.False);
return default;
}, 2, "", true);
hp_2564 = Arr();
{
double i_2597 = 0;
i_2597 = 0D;
while (true) {
if (!((i_2597 <= 18D))) break;
double y_2599 = 0;
y_2599 = (12.2 + ((74.6 * i_2597) / 18D));
{
double k_2600 = 0;
k_2600 = 0D;
while (true) {
if (!((k_2600 < 24D))) break;
InvokeC(hp_2564, "push", ref _ic[769], Call(P_2562, V.Undef, ((V)(((k_2600 / 24D) * TAU_9))), ((V)(y_2599)), ((V)(1.02))));
k_2600++;
}
}
i_2597++;
}
}
Set(B_2556, "d", InvokeC(D_2557, "hull", ref _ic[770], hp_2564));
Call(set_2559, V.Undef, GetC(B_2556, "sh", ref _ic[771]), ((V)("d")), GetC(B_2556, "d", ref _ic[772]));
fz_2565 = Fn((V _arrowThis2610, int _argc2602, V f_2608, V y_2609, V _a2606, V _a2607, V[] _rest2603) => {
return ((((System.Math.Abs(FdLibm.Atan2(FdLibm.Sin(ToNum(f_2608)), FdLibm.Cos(ToNum(f_2608)))) < 0.6) && GtN(y_2609, 40D)) && LtN(y_2609, 66D)) ? V.True : V.False);
}, 2, "", true);
tw_2566 = Fn((V _arrowThis2618, int _argc2611, V y_2617, V _a2614, V _a2615, V _a2616, V[] _rest2612) => {
return ((V)((((ToNum(cork_2561) * 0.9) * (51D - ToNum(y_2617))) / 75D)));
}, 1, "", true);
gd_2567 = JsStrBuf.Local("");
cd_2568 = JsStrBuf.Local("");
{
double k_2619 = 0;
k_2619 = 0D;
while (true) {
if (!((k_2619 < 8D))) break;
V G_2621 = default;
V Go_2622 = default;
V C_2623 = default;
V Co_2624 = default;
G_2621 = Arr();
Go_2622 = Arr();
C_2623 = Arr();
Co_2624 = Arr();
{
double y_2625 = 0;
y_2625 = 39D;
while (true) {
if (!((y_2625 <= 85D))) break;
V fg_2627 = default;
V fc_2628 = default;
fg_2627 = Add(((V)((((k_2619 + 0.5) * TAU_9) / 8D))), Call(tw_2566, V.Undef, ((V)(y_2625))));
fc_2628 = Add(((V)(((k_2619 * TAU_9) / 8D))), Call(tw_2566, V.Undef, ((V)(y_2625))));
InvokeC(G_2621, "push", ref _ic[773], Call(P_2562, V.Undef, fg_2627, ((V)(y_2625)), ((V)(0.985))));
InvokeC(Go_2622, "push", ref _ic[774], (Call(vis_2563, V.Undef, fg_2627, ((V)(y_2625))) is var _t2629 && !Truthy(_t2629) ? _t2629 : (!(Truthy(Call(fz_2565, V.Undef, fg_2627, ((V)(y_2625))))) ? V.True : V.False)));
InvokeC(C_2623, "push", ref _ic[775], Call(P_2562, V.Undef, fc_2628, ((V)(y_2625)), ((V)(1.01))));
InvokeC(Co_2624, "push", ref _ic[776], (Call(vis_2563, V.Undef, fc_2628, ((V)(y_2625))) is var _t2630 && !Truthy(_t2630) ? _t2630 : (!(Truthy(Call(fz_2565, V.Undef, fc_2628, ((V)(y_2625))))) ? V.True : V.False)));
y_2625 = (y_2625 + 2D);
}
}
gd_2567.V(Call(runs_21, V.Undef, G_2621, Go_2622));
cd_2568.V(Call(runs_21, V.Undef, C_2623, Co_2624));
k_2619++;
}
}
Call(set_2559, V.Undef, GetC(B_2556, "gv", ref _ic[777]), ((V)("d")), (((V)(gd_2567.Str)) is var _t2631 && Truthy(_t2631) ? _t2631 : ((V)("M0 0"))));
Call(set_2559, V.Undef, GetC(B_2556, "cr", ref _ic[778]), ((V)("d")), (((V)(cd_2568.Str)) is var _t2632 && Truthy(_t2632) ? _t2632 : ((V)("M0 0"))));
Call(set_2559, V.Undef, GetC(B_2556, "sug", ref _ic[779]), ((V)("d")), (InvokeC(InvokeC(InvokeC(GetC(B_2556, "SU", ref _ic[781]), "filter", ref _ic[782], Fn((V _arrowThis2656, int _argc2645, V _a2647, V _a2648, V _a2649, V _a2650, V[] _rest2646) => {
V f_2653 = default;
V y_2655 = default;
{ V _t2651 = ListOf(_a2647);
{ V _t2652 = GetIdx(_t2651, 0D);
f_2653 = _t2652; }
{ V _t2654 = GetIdx(_t2651, 1D);
y_2655 = _t2654; }
}
return Call(vis_2563, V.Undef, Add(f_2653, Call(tw_2566, V.Undef, y_2655)), y_2655);
}, 1, "", true)), "map", ref _ic[783], Fn((V _arrowThis2644, int _argc2633, V _a2635, V _a2636, V _a2637, V _a2638, V[] _rest2634) => {
V f_2641 = default;
V y_2643 = default;
{ V _t2639 = ListOf(_a2635);
{ V _t2640 = GetIdx(_t2639, 0D);
f_2641 = _t2640; }
{ V _t2642 = GetIdx(_t2639, 1D);
y_2643 = _t2642; }
}
return Call(circD_19, V.Undef, Call(P_2562, V.Undef, Add(f_2641, Call(tw_2566, V.Undef, y_2643)), y_2643, ((V)(1.02))), ((V)((0.5 * ToNum(GetC(D_2557, "kS", ref _ic[780]))))));
}, 1, "", true)), "join", ref _ic[784], ((V)(""))) is var _t2657 && Truthy(_t2657) ? _t2657 : ((V)("M0 0"))));
zd_2569 = new JsStrBuf("");
zh_2570 = new JsStrBuf("");
InvokeC(GetC(B_2556, "DZ", ref _ic[789]), "forEach", ref _ic[790], Fn((V _arrowThis2671, int _argc2658, V _a2660, V _a2661, V _a2662, V _a2663, V[] _rest2659) => {
V Q_2672 = default;
V ok_2673 = default;
V Qh_2674 = default;
V okh_2675 = default;
V yc_2666 = default;
V p1_2668 = default;
V p2_2670 = default;
{ V _t2664 = ListOf(_a2660);
{ V _t2665 = GetIdx(_t2664, 0D);
yc_2666 = _t2665; }
{ V _t2667 = GetIdx(_t2664, 1D);
p1_2668 = _t2667; }
{ V _t2669 = GetIdx(_t2664, 2D);
p2_2670 = _t2669; }
}
Q_2672 = Arr();
ok_2673 = Arr();
Qh_2674 = Arr();
okh_2675 = Arr();
{
double k_2676 = 0;
k_2676 = 0D;
while (true) {
if (!((k_2676 <= 96D))) break;
double f_2678 = 0;
V y_2679 = default;
V ff_2680 = default;
V v_2681 = default;
f_2678 = ((k_2676 / 96D) * TAU_9);
y_2679 = Add(Add(yc_2666, ((V)((2.3 * FdLibm.Sin(ToNum(Add(((V)((3D * f_2678))), p1_2668))))))), ((V)((0.5 * FdLibm.Sin(ToNum(Add(((V)((7D * f_2678))), p2_2670)))))));
ff_2680 = Add(((V)(f_2678)), Call(tw_2566, V.Undef, y_2679));
v_2681 = Call(vis_2563, V.Undef, ff_2680, y_2679);
InvokeC(Q_2672, "push", ref _ic[785], Call(P_2562, V.Undef, ff_2680, y_2679, ((V)(1.03))));
InvokeC(ok_2673, "push", ref _ic[786], v_2681);
InvokeC(Qh_2674, "push", ref _ic[787], Call(P_2562, V.Undef, ff_2680, ((V)((ToNum(y_2679) - 0.55))), ((V)(1.04))));
InvokeC(okh_2675, "push", ref _ic[788], (v_2681 is var _t2682 && !Truthy(_t2682) ? _t2682 : ((FdLibm.Cos(ToNum(Add(Add(((V)((f_2678 * 3D))), p1_2668), ((V)(0.6))))) > 0.1) ? V.True : V.False)));
k_2676++;
}
}
zd_2569.V(Call(runs_21, V.Undef, Q_2672, ok_2673));
zh_2570.V(Call(runs_21, V.Undef, Qh_2674, okh_2675));
return default;
}, 1, "", true));
Call(set_2559, V.Undef, GetC(B_2556, "dz", ref _ic[791]), ((V)("d")), (((V)(zd_2569.Str)) is var _t2683 && Truthy(_t2683) ? _t2683 : ((V)("M0 0"))));
Call(set_2559, V.Undef, GetC(B_2556, "dzh", ref _ic[792]), ((V)("d")), (((V)(zh_2570.Str)) is var _t2684 && Truthy(_t2684) ? _t2684 : ((V)("M0 0"))));
A_2571 = InvokeC(GetC(SN_45, "h", ref _ic[793]), "frontArc", ref _ic[794], D_2557, ((V)(21D)), ((V)(40D)), ((V)(160D)));
if (GtN(GetC(A_2571, "length", ref _ic[795]), 1D)) {
V t2_2685 = default;
V yd_2686 = default;
V Q_2687 = default;
V fb_2688 = default;
V fa_2689 = default;
t2_2685 = Call(tw_2566, V.Undef, ((V)(42D)));
yd_2686 = Fn((V _arrowThis2697, int _argc2690, V f_2696, V _a2693, V _a2694, V _a2695, V[] _rest2691) => {
return InvokeC(B_2556, "yd", ref _ic[796], ((V)((ToNum(f_2696) - ToNum(t2_2685)))));
}, 1, "", true);
Q_2687 = Arr();
InvokeC(A_2571, "forEach", ref _ic[798], Fn((V _arrowThis2705, int _argc2698, V f_2704, V _a2701, V _a2702, V _a2703, V[] _rest2699) => {
return InvokeC(Q_2687, "push", ref _ic[797], Call(P_2562, V.Undef, f_2704, Call(yd_2686, V.Undef, f_2704), ((V)(1.035))));
}, 1, "", true));
fb_2688 = GetIdx(A_2571, (ToNum(GetC(A_2571, "length", ref _ic[799])) - 1D));
fa_2689 = GetIdx(A_2571, 0D);
{
V y_2706 = default;
y_2706 = Call(yd_2686, V.Undef, fb_2688);
while (true) {
if (!(GeN(y_2706, 13D))) break;
InvokeC(Q_2687, "push", ref _ic[800], Call(P_2562, V.Undef, fb_2688, y_2706, ((V)(1.035))));
y_2706 = ((V)((ToNum(y_2706) - 2.5)));
}
}
{
double i_2708 = 0;
i_2708 = (ToNum(GetC(A_2571, "length", ref _ic[801])) - 1D);
while (true) {
if (!((i_2708 >= 0D))) break;
InvokeC(Q_2687, "push", ref _ic[802], Call(P_2562, V.Undef, GetIdx(A_2571, i_2708), ((V)(12.4)), ((V)(1.035))));
i_2708 = (i_2708 - 4D);
}
}
InvokeC(Q_2687, "push", ref _ic[803], Call(P_2562, V.Undef, GetIdx(A_2571, 0D), ((V)(12.4)), ((V)(1.035))));
{
double y_2710 = 0;
y_2710 = 13D;
while (true) {
if (!(Le(((V)(y_2710)), Call(yd_2686, V.Undef, fa_2689)))) break;
InvokeC(Q_2687, "push", ref _ic[804], Call(P_2562, V.Undef, fa_2689, ((V)(y_2710)), ((V)(1.035))));
y_2710 = (y_2710 + 2.5);
}
}
Call(set_2559, V.Undef, GetC(B_2556, "cap", ref _ic[805]), ((V)("d")), Call(polyW_18, V.Undef, Q_2687));
Call(set_2559, V.Undef, GetC(B_2556, "cg", ref _ic[806]), ((V)("d")), Call(runs_21, V.Undef, InvokeC(A_2571, "map", ref _ic[807], Fn((V _arrowThis2719, int _argc2712, V f_2718, V _a2715, V _a2716, V _a2717, V[] _rest2713) => {
return Call(P_2562, V.Undef, f_2718, ((V)(17D)), ((V)(1.04)));
}, 1, "", true)), InvokeC(A_2571, "map", ref _ic[809], Fn((V _arrowThis2727, int _argc2720, V f_2726, V _a2723, V _a2724, V _a2725, V[] _rest2721) => {
return ((FdLibm.Cos(ToNum(Add(f_2726, GetC(D_2557, "yh", ref _ic[808])))) > 0.35) ? V.True : V.False);
}, 1, "", true))));
Call(set_2559, V.Undef, GetC(B_2556, "cg2", ref _ic[810]), ((V)("d")), Call(runs_21, V.Undef, InvokeC(A_2571, "map", ref _ic[812], Fn((V _arrowThis2735, int _argc2728, V f_2734, V _a2731, V _a2732, V _a2733, V[] _rest2729) => {
return Call(P_2562, V.Undef, f_2734, ((V)((22D + (ToNum(Add(Add(f_2734, GetC(D_2557, "yh", ref _ic[811])), ((V)(0.9)))) * 8D)))), ((V)(1.045)));
}, 1, "", true)), InvokeC(A_2571, "map", ref _ic[814], Fn((V _arrowThis2743, int _argc2736, V f_2742, V _a2739, V _a2740, V _a2741, V[] _rest2737) => {
return ((System.Math.Abs(ToNum(Add(Add(f_2742, GetC(D_2557, "yh", ref _ic[813])), ((V)(0.85))))) < 0.16) ? V.True : V.False);
}, 1, "", true))));
}
return default;
}, 2, "draw", false)).V);
tiltW_51 = Fn((V _arrowThis2754, int _argc2744, V D_2750, V al_2751, V yc_2752, V zc_2753, V[] _rest2745) => {
double ca_2755 = 0;
double sa_2756 = 0;
V HX_2757 = default;
V cyh_2758 = default;
V syh_2759 = default;
V R_2760 = default;
ca_2755 = FdLibm.Cos(ToNum(al_2751));
sa_2756 = FdLibm.Sin(ToNum(al_2751));
HX_2757 = GetC(D_2750, "HX", ref _ic[815]);
cyh_2758 = GetC(D_2750, "cyh", ref _ic[816]);
syh_2759 = GetC(D_2750, "syh", ref _ic[817]);
R_2760 = FnTup((V _arrowThis2770, int _argc2761, V x_2767, V y_2768, V z_2769, V _a2766, V[] _rest2762) => {
Tup cs_2771 = default;
double dx_2772 = 0;
double x1_2773 = 0;
double z1_2774 = 0;
double u_2775 = 0;
double w_2776 = 0;
cs_2771 = (Truthy(GetC(D_2750, "yawH", ref _ic[818])) ? Tup.Of(InvokeC(D_2750, "yawH", ref _ic[819], y_2768)) : new Tup(cyh_2758, syh_2759));
dx_2772 = (ToNum(x_2767) - ToNum(HX_2757));
x1_2773 = ((dx_2772 * ToNum(cs_2771.Get(0))) + (ToNum(z_2769) * ToNum(cs_2771.Get(1))));
z1_2774 = (((-dx_2772) * ToNum(cs_2771.Get(1))) + (ToNum(z_2769) * ToNum(cs_2771.Get(0))));
u_2775 = (ToNum(y_2768) - ToNum(yc_2752));
w_2776 = (z1_2774 - ToNum(zc_2753));
return new Tup(Add(HX_2757, ((V)(x1_2773))), Add(Add(yc_2752, ((V)((u_2775 * ca_2755)))), ((V)((w_2776 * sa_2756)))), ((V)(((ToNum(zc_2753) - (u_2775 * sa_2756)) + (w_2776 * ca_2755)))));
return default;
}, 3, "", true);
return NewObj(3).Put("P", Fn((V _arrowThis2786, int _argc2777, V x_2783, V y_2784, V z_2785, V _a2782, V[] _rest2778) => {
Tup r_2787 = default;
r_2787 = CallT(R_2760, V.Undef, x_2783, y_2784, z_2785);
return InvokeC(D_2750, "headT", ref _ic[820], r_2787.Get(0), r_2787.Get(1));
return default;
}, 3, "P", true)).Put("Z", Fn((V _arrowThis2797, int _argc2788, V x_2794, V y_2795, V z_2796, V _a2793, V[] _rest2789) => {
return CallT(R_2760, V.Undef, x_2794, y_2795, z_2796).Get(2);
}, 3, "Z", true)).Put("F", Fn((V _arrowThis2810, int _argc2798, V x_2804, V y_2805, V z_2806, V nx_2807, V[] _rest2799) => {
V ny_2808 = default;
V nz_2809 = default;
ny_2808 = (_argc2798 > 4 ? _rest2799[0] : V.Undef);
nz_2809 = (_argc2798 > 5 ? _rest2799[1] : V.Undef);
return ((V)((ToNum(CallT(R_2760, V.Undef, Add(x_2804, nx_2807), Add(y_2805, ny_2808), Add(z_2806, nz_2809)).Get(2)) - ToNum(CallT(R_2760, V.Undef, x_2804, y_2805, z_2806).Get(2)))));
}, 6, "F", true)).V;
return default;
}, 4, "", true);
Set(GetC(SN_45, "h", ref _ic[821]), "tiltW", tiltW_51);
Set(MODELS_44, "frankie", NewObj(2).Put("setup", Fn((V _self2811, int _argc2812, V S_2818, V _a2815, V _a2816, V _a2817, V[] _rest2813) => {
V sk_2819 = default;
double T_2820 = 0;
double b_2821 = 0;
V rr_2822 = default;
V O_2823 = default;
V OF_2824 = default;
V rings_2825 = default;
V ringsF_2826 = default;
V zF_2827 = default;
V sau_2828 = default;
V bi_2829 = default;
V zz_2830 = default;
V SG_2831 = default;
V topY_2832 = default;
V OFi_2833 = default;
V back_2834 = default;
V inB_2835 = default;
V sg_2836 = default;
V sp_2837 = default;
V sh_2838 = default;
V kc_2839 = default;
V ms_2840 = default;
V lip_2841 = default;
V shn_2842 = default;
if (_self2811.IsNullish) _self2811 = GlobalV;
{ V _t2843 = S_2818;
if (_t2843.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2843));
{ V _t2844 = Get(_t2843, "sk");
sk_2819 = _t2844; } }
T_2820 = 11D;
b_2821 = 9.5;
rr_2822 = Fn((V _arrowThis2853, int _argc2845, V y0_2851, V n_2852, V _a2849, V _a2850, V[] _rest2846) => {
V Q_2854 = default;
Q_2854 = Arr();
{
double k_2855 = 0;
k_2855 = 0D;
while (true) {
if (!((k_2855 < 72D))) break;
double f_2857 = 0;
double c_2858 = 0;
double s_2859 = 0;
double ax_2860 = 0;
double ay_2861 = 0;
f_2857 = ((k_2855 / 72D) * TAU_9);
c_2858 = FdLibm.Cos(f_2857);
s_2859 = FdLibm.Sin(f_2857);
ax_2860 = 42D;
ay_2861 = ((88D - ToNum(y0_2851)) / 2D);
InvokeC(Q_2854, "push", ref _ic[822], Arr(((V)((50D + ((ax_2860 * Sign(c_2858)) * Pow(System.Math.Abs(c_2858), (2D / ToNum(n_2852))))))), ((V)(((ToNum(Add(((V)(88D)), y0_2851)) / 2D) + ((ay_2861 * Sign(s_2859)) * Pow(System.Math.Abs(s_2859), (2D / ToNum(n_2852)))))))));
k_2855++;
}
}
return Q_2854;
return default;
}, 2, "", true);
O_2823 = Call(rr_2822, V.Undef, ((V)(53D)), ((V)(2.8)));
OF_2824 = Call(rr_2822, V.Undef, ((V)(43D)), ((V)(2.8)));
rings_2825 = Call(pillowRings_42, V.Undef, O_2823, ((V)(T_2820)), ((V)(b_2821)), ((V)(5D)));
ringsF_2826 = Call(pillowRings_42, V.Undef, OF_2824, ((V)(T_2820)), ((V)(b_2821)), ((V)(5D)));
zF_2827 = Call(pillowZ_43, V.Undef, O_2823, ((V)(T_2820)), ((V)(b_2821)));
sau_2828 = GetIdx(InvokeC(S_2818, "hide", ref _ic[826], Fn((V _arrowThis2869, int _argc2862, V q_2868, V _a2865, V _a2866, V _a2867, V[] _rest2863) => {
return (GetC(q_2868, "inBody", ref _ic[823]) is var _t2870 && !Truthy(_t2870) ? _t2870 : InvokeC(NewRegExp(RX7, "^M14 41", ""), "test", ref _ic[825], InvokeC(S_2818, "d", ref _ic[824], q_2868)));
}, 1, "", true)), 0D);
bi_2829 = GetIdx(InvokeC(S_2818, "hide", ref _ic[830], Fn((V _arrowThis2878, int _argc2871, V q_2877, V _a2874, V _a2875, V _a2876, V[] _rest2872) => {
return (GetC(q_2877, "inBody", ref _ic[827]) is var _t2879 && !Truthy(_t2879) ? _t2879 : InvokeC(NewRegExp(RX8, "^M13 43", ""), "test", ref _ic[829], InvokeC(S_2818, "d", ref _ic[828], q_2877)));
}, 1, "", true)), 0D);
InvokeC(S_2818, "hide", ref _ic[835], Fn((V _arrowThis2887, int _argc2880, V q_2886, V _a2883, V _a2884, V _a2885, V[] _rest2881) => {
return (GetC(q_2886, "inBody", ref _ic[831]) is var _t2889 && !Truthy(_t2889) ? _t2889 : (InvokeC(NewRegExp(RX9, "^M9 50 Q9 31|^M14 43\\.6|^M16 46 L20|^M16 56", ""), "test", ref _ic[833], InvokeC(S_2818, "d", ref _ic[832], q_2886)) is var _t2888 && Truthy(_t2888) ? _t2888 : (SEqS(InvokeC(S_2818, "s", ref _ic[834], q_2886), "#e8402e") ? V.True : V.False)));
}, 1, "", true));
InvokeC(GetC(sk_2819, "e", ref _ic[837]), "setAttribute", ref _ic[838], ((V)("fill")), InvokeC(S_2818, "lgrad", ref _ic[836], ((V)("fkb")), Arr(Arr(((V)(0D)), ((V)("#c9782f"))), Arr(((V)(0.16)), ((V)("#d98f42"))), Arr(((V)(0.42)), ((V)("#eeb265"))), Arr(((V)(0.78)), ((V)("#f6cf92"))), Arr(((V)(1D)), ((V)("#eebd7c")))), NewObj(2).Put("x2", ((V)(0D))).Put("y2", ((V)(1D))).V));
zz_2830 = Fn((V _arrowThis2897, int _argc2890, V y_2896, V _a2893, V _a2894, V _a2895, V[] _rest2891) => {
return ((V)(H2898(((88D - ToNum(y_2896)) / 26D))));
}, 1, "", true);
SG_2831 = InvokeC(S_2818, "g", ref _ic[841], GetC(S_2818, "par", ref _ic[839]), GetC(sk_2819, "e", ref _ic[840]));
InvokeC(SG_2831, "appendChild", ref _ic[843], GetC(sk_2819, "e", ref _ic[842]));
topY_2832 = Fn((V _arrowThis2906, int _argc2899, V x_2905, V _a2902, V _a2903, V _a2904, V[] _rest2900) => {
V m_2907 = default;
m_2907 = ((V)(1000000000D));
{
double i_2908 = 0;
i_2908 = 0D;
while (true) {
if (!(Lt(((V)(i_2908)), GetC(O_2823, "length", ref _ic[844])))) break;
V a_2910 = default;
V c_2911 = default;
a_2910 = GetIdx(O_2823, i_2908);
c_2911 = GetIdx(O_2823, ((i_2908 + 1D) % ToNum(GetC(O_2823, "length", ref _ic[845]))));
if (((((ToNum(GetIdx(a_2910, 0D)) - ToNum(x_2905)) * (ToNum(GetIdx(c_2911, 0D)) - ToNum(x_2905))) <= 0D) && !SEq(GetIdx(a_2910, 0D), GetIdx(c_2911, 0D)))) {
V y_2912 = default;
y_2912 = Add(GetIdx(a_2910, 1D), ((V)((((ToNum(GetIdx(c_2911, 1D)) - ToNum(GetIdx(a_2910, 1D))) * (ToNum(x_2905) - ToNum(GetIdx(a_2910, 0D)))) / (ToNum(GetIdx(c_2911, 0D)) - ToNum(GetIdx(a_2910, 0D)))))));
if (Lt(y_2912, m_2907)) {
m_2907 = y_2912;
}
}
i_2908++;
}
}
return m_2907;
return default;
}, 1, "", true);
OFi_2833 = InvokeC(Call(offset_41, V.Undef, OF_2824, ((V)(1.5))), "map", ref _ic[846], FnTup((V _arrowThis2920, int _argc2913, V p_2919, V _a2916, V _a2917, V _a2918, V[] _rest2914) => {
return new Tup(GetIdx(p_2919, 0D), ((V)(Min(ToNum(GetIdx(p_2919, 1D)), 62D))));
}, 1, "", true));
back_2834 = Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", InvokeC(S_2818, "lgrad", ref _ic[847], ((V)("fkf")), Arr(Arr(((V)(0D)), ((V)("#bf6c28"))), Arr(((V)(0.3)), ((V)("#d48a3e"))), Arr(((V)(1D)), ((V)("#e9ae63")))), NewObj(2).Put("x2", ((V)(0D))).Put("y2", ((V)(1D))).V)).V, SG_2831, GetC(sk_2819, "e", ref _ic[848]));
inB_2835 = Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", InvokeC(S_2818, "rgrad", ref _ic[849], ((V)("fki")), Arr(Arr(((V)(0D)), ((V)("#fff8ea"))), Arr(((V)(0.6)), ((V)("#ffeccb"))), Arr(((V)(1D)), ((V)("#f2d29c")))), NewObj(1).Put("cy", ((V)("70%"))).V)).V, SG_2831, GetC(sk_2819, "e", ref _ic[850]));
sg_2836 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, SG_2831, GetC(sk_2819, "e", ref _ic[851]));
sp_2837 = Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", InvokeC(S_2818, "lgrad", ref _ic[852], ((V)("fks")), Arr(Arr(((V)(0D)), ((V)("#f08660"))), Arr(((V)(0.38)), ((V)("#d85434"))), Arr(((V)(0.78)), ((V)("#b23d26"))), Arr(((V)(1D)), ((V)("#8c2c1c")))), NewObj(2).Put("x2", ((V)(0D))).Put("y2", ((V)(1D))).V)).V, sg_2836);
sh_2838 = Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffd8c6"))).Put("stroke-width", ((V)(1.3))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.75))).V, sg_2836);
kc_2839 = Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#e8402e"))).Put("stroke-width", ((V)(2.1))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V, sg_2836);
ms_2840 = Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffd43b"))).Put("stroke-width", ((V)(1.8))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V, sg_2836);
lip_2841 = Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#fff3dc"))).Put("stroke-width", ((V)(1.7))).Put("opacity", ((V)(0.85))).Put("stroke-linecap", ((V)("round"))).V, SG_2831);
shn_2842 = Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#fff4dc"))).Put("stroke-width", ((V)(4D))).Put("opacity", ((V)(0.2))).Put("stroke-linecap", ((V)("round"))).V, SG_2831);
return NewObj(30).Put("O", O_2823).Put("OF", OF_2824).Put("OFi", OFi_2833).Put("topY", topY_2832).Put("T", ((V)(T_2820))).Put("b", ((V)(b_2821))).Put("rings", rings_2825).Put("ringsF", ringsF_2826).Put("zF", zF_2827).Put("zz", zz_2830).Put("SG", SG_2831).Put("back", back_2834).Put("inB", inB_2835).Put("sg", sg_2836).Put("sp", sp_2837).Put("sh", sh_2838).Put("kc", kc_2839).Put("ms", ms_2840).Put("lip", lip_2841).Put("shn", shn_2842).Put("z0", ((V)(4D))).Put("AL", ((V)(0.45))).Put("YC", ((V)(70D))).Put("slab", ((V)(1D))).Put("rx", ((V)(41D))).Put("ya", ((V)(50D))).Put("yb", ((V)(87D))).Put("rT", Fn((V _arrowThis2928, int _argc2921, V y_2927, V _a2924, V _a2925, V _a2926, V[] _rest2922) => {
return Call(halfW_39, V.Undef, O_2823, y_2927);
}, 1, "rT", true)).Put("zAt", Fn((V _arrowThis2937, int _argc2929, V x_2935, V y_2936, V _a2933, V _a2934, V[] _rest2930) => {
return Add(((V)((4D * H2938(ToNum(y_2936))))), Call(zF_2827, V.Undef, x_2935, y_2936));
}, 2, "zAt", true)).Put("zE", Fn((V _arrowThis2947, int _argc2939, V dx_2945, V dy_2946, V _a2943, V _a2944, V[] _rest2940) => {
return Add(Add(((V)((4D * H2938(ToNum(Add(GetC(S_2818, "HY", ref _ic[853]), dy_2946)))))), Call(zF_2827, V.Undef, Add(GetC(S_2818, "HX", ref _ic[854]), dx_2945), Add(GetC(S_2818, "HY", ref _ic[855]), dy_2946))), ((V)(0.3)));
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self2948, int _argc2949, V B_2955, V D_2956, V _a2953, V _a2954, V[] _rest2950) => {
V set_2957 = default;
double slip_2958 = 0;
V hug_2959 = default;
V z0_2960 = default;
V zc_2961 = default;
V W_2962 = default;
V P_2963 = default;
V zz_2964 = default;
V fr_2965 = default;
double s_2966 = 0;
V half_2967 = default;
double r_2968 = 0;
double yS_2969 = 0;
V sph_2970 = default;
V line_2971 = default;
V lp_2972 = default;
V sn_2973 = default;
V L_2974 = default;
if (_self2948.IsNullish) _self2948 = GlobalV;
{ V _t2975 = D_2956;
if (_t2975.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2975));
{ V _t2976 = Get(_t2975, "set");
set_2957 = _t2976; } }
slip_2958 = (ToNum(Call(clamp_12, V.Undef, InvokeC(D_2956, "bv", ref _ic[857], ((V)("slip"))), ((V)((-1.3))), ((V)(1.3)))) * 15D);
hug_2959 = Call(clamp_12, V.Undef, InvokeC(D_2956, "bv", ref _ic[859], ((V)("hug"))), ((V)((-1D))), ((V)(1.5)));
z0_2960 = Add(GetC(B_2955, "z0", ref _ic[860]), ((V)((ToNum(hug_2959) * 3D))));
zc_2961 = Add(z0_2960, GetC(B_2955, "T", ref _ic[861]));
W_2962 = Call(tiltW_51, V.Undef, D_2956, GetC(B_2955, "AL", ref _ic[862]), GetC(B_2955, "YC", ref _ic[863]), zc_2961);
P_2963 = GetC(W_2962, "P", ref _ic[864]);
zz_2964 = Fn((V _arrowThis2984, int _argc2977, V y_2983, V _a2980, V _a2981, V _a2982, V[] _rest2978) => {
return ((V)((ToNum(z0_2960) * ToNum(InvokeC(B_2955, "zz", ref _ic[865], y_2983)))));
}, 1, "", true);
fr_2965 = (GeN(GetC(D_2956, "front", ref _ic[866]), 0D) ? V.True : V.False);
s_2966 = (Truthy(fr_2965) ? 1D : (-1D));
half_2967 = Fn((V _arrowThis2993, int _argc2985, V sg_2991, V RG_2992, V _a2989, V _a2990, V[] _rest2986) => {
V o_2994 = default;
o_2994 = Arr();
InvokeC(RG_2992, "forEach", ref _ic[871], Fn((V _arrowThis3002, int _argc2995, V R_3001, V _a2998, V _a2999, V _a3000, V[] _rest2996) => {
return InvokeC(GetC(R_3001, "Q", ref _ic[869]), "forEach", ref _ic[870], Fn((V _arrowThis3010, int _argc3003, V p_3009, V _a3006, V _a3007, V _a3008, V[] _rest3004) => {
return InvokeC(o_2994, "push", ref _ic[868], Call(P_2963, V.Undef, GetIdx(p_3009, 0D), GetIdx(p_3009, 1D), ((V)((ToNum(sg_2991) * ToNum(Add(Call(zz_2964, V.Undef, GetIdx(p_3009, 1D)), GetC(R_3001, "z", ref _ic[867]))))))));
}, 1, "", true));
}, 1, "", true));
return InvokeC(D_2956, "hull", ref _ic[872], o_2994);
return default;
}, 2, "", true);
Set(B_2955, "d", Call(half_2967, V.Undef, ((V)(1D)), (Truthy(fr_2965) ? GetC(B_2955, "rings", ref _ic[873]) : GetC(B_2955, "ringsF", ref _ic[874]))));
Call(set_2957, V.Undef, GetC(B_2955, "back", ref _ic[875]), ((V)("d")), Call(half_2967, V.Undef, ((V)((-1D))), (Truthy(fr_2965) ? GetC(B_2955, "ringsF", ref _ic[876]) : GetC(B_2955, "rings", ref _ic[877]))));
Call(set_2957, V.Undef, GetC(B_2955, "inB", ref _ic[878]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(B_2955, "OFi", ref _ic[879]), "map", ref _ic[880], Fn((V _arrowThis3018, int _argc3011, V p_3017, V _a3014, V _a3015, V _a3016, V[] _rest3012) => {
return Call(P_2963, V.Undef, GetIdx(p_3017, 0D), GetIdx(p_3017, 1D), ((V)(((-s_2966) * (ToNum(Call(zz_2964, V.Undef, GetIdx(p_3017, 1D))) - 0.2)))));
}, 1, "", true))));
r_2968 = (8.4 - (Max(0D, (-ToNum(hug_2959))) * 0.8));
yS_2969 = (52.5 - (Max(0D, (-ToNum(hug_2959))) * 1.5));
sph_2970 = Fn((V _arrowThis3026, int _argc3019, V c_3025, V _a3022, V _a3023, V _a3024, V[] _rest3020) => {
V o_3027 = default;
o_3027 = Arr();
{
double i_3028 = 0;
i_3028 = 0D;
while (true) {
if (!((i_3028 <= 6D))) break;
double th_3030 = 0;
double cr_3031 = 0;
th_3030 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_3028) / 6D));
cr_3031 = FdLibm.Cos(th_3030);
{
double k_3032 = 0;
k_3032 = 0D;
while (true) {
if (!((k_3032 < 12D))) break;
double f_3034 = 0;
f_3034 = ((k_3032 / 12D) * TAU_9);
InvokeC(o_3027, "push", ref _ic[881], Call(P_2963, V.Undef, Add(GetIdx(c_3025, 0D), ((V)(((r_2968 * cr_3031) * FdLibm.Sin(f_3034))))), Add(GetIdx(c_3025, 1D), ((V)((r_2968 * FdLibm.Sin(th_3030))))), Add(GetIdx(c_3025, 2D), ((V)(((r_2968 * cr_3031) * FdLibm.Cos(f_3034)))))));
k_3032++;
}
}
i_3028++;
}
}
return o_3027;
return default;
}, 1, "", true);
Call(set_2957, V.Undef, GetC(B_2955, "sp", ref _ic[882]), ((V)("d")), InvokeC(D_2956, "hull", ref _ic[884], InvokeC(Call(sph_2970, V.Undef, Arr(((V)((12D + slip_2958))), ((V)(yS_2969)), ((V)(0D)))), "concat", ref _ic[883], Call(sph_2970, V.Undef, Arr(((V)((88D + slip_2958))), ((V)(yS_2969)), ((V)(0D)))))));
line_2971 = Fn((V _arrowThis3045, int _argc3035, V fn_3041, V x0_3042, V x1_3043, V st_3044, V[] _rest3036) => {
V Q_3046 = default;
V ok_3047 = default;
Q_3046 = Arr();
ok_3047 = Arr();
{
V x_3048 = default;
x_3048 = x0_3042;
while (true) {
if (!(Le(x_3048, x1_3043))) break;
V ph_3050 = default;
double ny_3051 = 0;
double nz_3052 = 0;
ph_3050 = Call(fn_3041, V.Undef, x_3048);
ny_3051 = (-FdLibm.Cos(ToNum(ph_3050)));
nz_3052 = FdLibm.Sin(ToNum(ph_3050));
InvokeC(Q_3046, "push", ref _ic[885], Call(P_2963, V.Undef, Add(x_3048, ((V)(slip_2958))), ((V)((yS_2969 + ((r_2968 * ny_3051) * 1.03)))), ((V)(((r_2968 * nz_3052) * 1.03)))));
InvokeC(ok_3047, "push", ref _ic[886], (GtN(Invoke(W_2962, "F", Add(x_3048, ((V)(slip_2958))), ((V)((yS_2969 + (r_2968 * ny_3051)))), ((V)((r_2968 * nz_3052))), ((V)(((ny_3051 * 0D) + 0D))), ((V)(ny_3051)), ((V)(nz_3052))), 0.02) ? V.True : V.False));
x_3048 = Add(x_3048, st_3044);
}
}
return Call(runs_21, V.Undef, Q_3046, ok_3047);
return default;
}, 4, "", true);
Call(set_2957, V.Undef, GetC(B_2955, "kc", ref _ic[887]), ((V)("d")), (Call(line_2971, V.Undef, Fn((V _arrowThis3060, int _argc3053, V x_3059, V _a3056, V _a3057, V _a3058, V[] _rest3054) => {
return ((V)((0.32 + (0.24 * FdLibm.Sin(((ToNum(x_3059) - 15D) * 0.9))))));
}, 1, "", true), ((V)(15D)), ((V)(85D)), ((V)(0.9))) is var _t3061 && Truthy(_t3061) ? _t3061 : ((V)("M0 0"))));
Call(set_2957, V.Undef, GetC(B_2955, "ms", ref _ic[888]), ((V)("d")), (Call(line_2971, V.Undef, Fn((V _arrowThis3069, int _argc3062, V x_3068, V _a3065, V _a3066, V _a3067, V[] _rest3063) => {
double u_3070 = 0;
double tri_3071 = 0;
u_3070 = ((ToNum(x_3068) - 16D) / 4D);
tri_3071 = ((System.Math.Abs(((((u_3070 % 2D) + 2D) % 2D) - 1D)) * 2D) - 1D);
return ((V)(((-0.2) + (0.3 * tri_3071))));
return default;
}, 1, "", true), ((V)(16D)), ((V)(84D)), ((V)(1D))) is var _t3072 && Truthy(_t3072) ? _t3072 : ((V)("M0 0"))));
Call(set_2957, V.Undef, GetC(B_2955, "sh", ref _ic[889]), ((V)("d")), (Call(line_2971, V.Undef, Fn((V _arrowThis3079, int _argc3073, V _a3075, V _a3076, V _a3077, V _a3078, V[] _rest3074) => {
return ((V)(0.95));
}, 0, "", true), ((V)(18D)), ((V)(82D)), ((V)(4D))) is var _t3080 && Truthy(_t3080) ? _t3080 : ((V)("M0 0"))));
lp_2972 = Arr();
sn_2973 = Arr();
{
double x_3081 = 0;
x_3081 = 12D;
while (true) {
if (!((x_3081 <= 88D))) break;
V ty_3083 = default;
ty_3083 = InvokeC(B_2955, "topY", ref _ic[890], ((V)(x_3081)));
if (GtN(ty_3083, 72D)) {
goto _cont3082;
}
InvokeC(lp_2972, "push", ref _ic[891], Call(P_2963, V.Undef, ((V)(x_3081)), Add(ty_3083, ((V)(0.5))), ((V)((s_2966 * ToNum(Add(Call(zz_2964, V.Undef, Add(ty_3083, ((V)(0.5)))), ((V)(0.7)))))))));
if (((x_3081 >= 24D) && (x_3081 <= 76D))) {
InvokeC(sn_2973, "push", ref _ic[893], Call(P_2963, V.Undef, ((V)(x_3081)), Add(ty_3083, ((V)(5.2))), ((V)((s_2966 * ToNum(Add(Call(zz_2964, V.Undef, Add(ty_3083, ((V)(5.2)))), ((V)((ToNum(GetC(B_2955, "T", ref _ic[892])) * 0.9))))))))));
}
_cont3082: ;
x_3081 = (x_3081 + 2D);
}
}
Call(set_2957, V.Undef, GetC(B_2955, "lip", ref _ic[894]), ((V)("d")), Call(runs_21, V.Undef, lp_2972, InvokeC(lp_2972, "map", ref _ic[895], Fn((V _arrowThis3090, int _argc3084, V _a3086, V _a3087, V _a3088, V _a3089, V[] _rest3085) => {
return (true ? V.True : V.False);
}, 0, "", true))));
Call(set_2957, V.Undef, GetC(B_2955, "shn", ref _ic[896]), ((V)("d")), Call(runs_21, V.Undef, sn_2973, InvokeC(sn_2973, "map", ref _ic[897], Fn((V _arrowThis3097, int _argc3091, V _a3093, V _a3094, V _a3095, V _a3096, V[] _rest3092) => {
return (true ? V.True : V.False);
}, 0, "", true))));
L_2974 = InvokeC(Arr(NewObj(3).Put("id", ((V)("b"))).Put("e", GetC(B_2955, "back", ref _ic[900])).Put("z", InvokeC(W_2962, "Z", ref _ic[901], ((V)(50D)), ((V)(68D)), ((V)(((-ToNum(z0_2960)) - 6D))))).V, NewObj(3).Put("id", ((V)("i"))).Put("e", GetC(B_2955, "inB", ref _ic[902])).Put("z", Add(InvokeC(W_2962, "Z", ref _ic[903], ((V)(50D)), ((V)(68D)), ((V)(((-s_2966) * ToNum(z0_2960))))), ((V)((s_2966 * 0.01))))).V, NewObj(3).Put("id", ((V)("s"))).Put("e", GetC(B_2955, "sg", ref _ic[904])).Put("z", InvokeC(W_2962, "Z", ref _ic[905], ((V)((50D + slip_2958))), ((V)(yS_2969)), ((V)(0D)))).V, NewObj(3).Put("id", ((V)("f"))).Put("e", GetC(GetC(GetC(B_2955, "S", ref _ic[906]), "sk", ref _ic[907]), "e", ref _ic[908])).Put("z", InvokeC(W_2962, "Z", ref _ic[909], ((V)(50D)), ((V)(68D)), Add(z0_2960, ((V)(6D))))).V, NewObj(3).Put("id", ((V)("l"))).Put("e", GetC(B_2955, "lip", ref _ic[910])).Put("z", Add(InvokeC(W_2962, "Z", ref _ic[911], ((V)(50D)), ((V)(68D)), ((V)((s_2966 * ToNum(Add(z0_2960, ((V)(6D)))))))), ((V)(0.01)))).V, NewObj(3).Put("id", ((V)("h"))).Put("e", GetC(B_2955, "shn", ref _ic[912])).Put("z", Add(InvokeC(W_2962, "Z", ref _ic[913], ((V)(50D)), ((V)(68D)), ((V)((s_2966 * ToNum(Add(z0_2960, ((V)(6D)))))))), ((V)(0.02)))).V), "sort", ref _ic[914], Fn((V _arrowThis3106, int _argc3098, V a_3104, V b_3105, V _a3102, V _a3103, V[] _rest3099) => {
return ((V)((ToNum(GetC(a_3104, "z", ref _ic[898])) - ToNum(GetC(b_3105, "z", ref _ic[899])))));
}, 2, "", true));
InvokeC(SN_45, "order", ref _ic[916], GetC(B_2955, "SG", ref _ic[915]), L_2974);
return default;
}, 2, "draw", false)).V);
Set(MODELS_44, "peppi", NewObj(2).Put("setup", Fn((V _self3107, int _argc3108, V S_3114, V _a3111, V _a3112, V _a3113, V[] _rest3109) => {
V sk_3115 = default;
V O_3116 = default;
double T_3117 = 0;
double b_3118 = 0;
V rings_3119 = default;
V cheese_3120 = default;
V cr_3121 = default;
V CR_3122 = default;
V face_3123 = default;
V dec_3124 = default;
V DC_3125 = default;
V spots_3126 = default;
V strings_3127 = default;
V crust_3128 = default;
V @char_3129 = default;
V cl_3130 = default;
if (_self3107.IsNullish) _self3107 = GlobalV;
{ V _t3131 = S_3114;
if (_t3131.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3131));
{ V _t3132 = Get(_t3131, "sk");
sk_3115 = _t3132; } }
O_3116 = InvokeC(S_3114, "outline", ref _ic[917], sk_3115, ((V)(56D)));
T_3117 = 2.3;
b_3118 = 1.4;
rings_3119 = Call(pillowRings_42, V.Undef, O_3116, ((V)(T_3117)), ((V)(b_3118)), ((V)(2D)));
cheese_3120 = InvokeC(S_3114, "f", ref _ic[918], sk_3115);
cr_3121 = GetIdx(InvokeC(S_3114, "hide", ref _ic[922], Fn((V _arrowThis3140, int _argc3133, V q_3139, V _a3136, V _a3137, V _a3138, V[] _rest3134) => {
return (GetC(q_3139, "inBody", ref _ic[919]) is var _t3141 && !Truthy(_t3141) ? _t3141 : InvokeC(NewRegExp(RX10, "^M6\\.5 75\\.5", ""), "test", ref _ic[921], InvokeC(S_3114, "d", ref _ic[920], q_3139)));
}, 1, "", true)), 0D);
CR_3122 = (Truthy(cr_3121) ? InvokeC(S_3114, "f", ref _ic[923], cr_3121) : ((V)("#eaa95c")));
InvokeC(S_3114, "hide", ref _ic[927], Fn((V _arrowThis3149, int _argc3142, V q_3148, V _a3145, V _a3146, V _a3147, V[] _rest3143) => {
return (GetC(q_3148, "inBody", ref _ic[924]) is var _t3150 && !Truthy(_t3150) ? _t3150 : InvokeC(NewRegExp(RX11, "^M18 80\\.5", ""), "test", ref _ic[926], InvokeC(S_3114, "d", ref _ic[925], q_3148)));
}, 1, "", true));
InvokeC(GetC(sk_3115, "e", ref _ic[929]), "setAttribute", ref _ic[930], ((V)("fill")), InvokeC(S_3114, "rgrad", ref _ic[928], ((V)("pzd")), Arr(Arr(((V)(0D)), ((V)("#ffe9bf"))), Arr(((V)(0.6)), ((V)("#f0c886"))), Arr(((V)(1D)), ((V)("#c99450"))))));
face_3123 = InvokeC(S_3114, "path", ref _ic[931], NewObj(1).Put("fill", cheese_3120).V);
dec_3124 = InvokeC(S_3114, "g", ref _ic[932]);
DC_3125 = InvokeC(S_3114, "decals", ref _ic[935], Fn((V _arrowThis3158, int _argc3151, V q_3157, V _a3154, V _a3155, V _a3156, V[] _rest3152) => {
return (GetC(q_3157, "inBody", ref _ic[933]) is var _t3159 && !Truthy(_t3159) ? _t3159 : InvokeC(S_3114, "dk", ref _ic[934], q_3157, ((V)("tp"))));
}, 1, "", true), dec_3124);
spots_3126 = InvokeC(S_3114, "path", ref _ic[936], NewObj(2).Put("fill", ((V)("#c98a44"))).Put("opacity", ((V)(0.4))).V);
strings_3127 = InvokeC(S_3114, "path", ref _ic[937], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffd45c"))).Put("stroke-width", ((V)(1.6))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.95))).V);
crust_3128 = InvokeC(S_3114, "path", ref _ic[938], NewObj(1).Put("fill", CR_3122).V);
@char_3129 = InvokeC(S_3114, "path", ref _ic[939], NewObj(2).Put("fill", ((V)("#a8642a"))).Put("opacity", ((V)(0.4))).V);
cl_3130 = InvokeC(S_3114, "path", ref _ic[940], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffeccc"))).Put("stroke-width", ((V)(1.3))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.8))).V);
return NewObj(21).Put("O", O_3116).Put("T", ((V)(T_3117))).Put("b", ((V)(b_3118))).Put("rings", rings_3119).Put("face", face_3123).Put("dec", dec_3124).Put("DC", DC_3125).Put("spots", spots_3126).Put("strings", strings_3127).Put("crust", crust_3128).Put("char", @char_3129).Put("cl", cl_3130).Put("slab", ((V)(1D))).Put("rx", ((V)(41D))).Put("ya", ((V)(20D))).Put("yb", ((V)(78D))).Put("rT", Fn((V _arrowThis3167, int _argc3160, V y_3166, V _a3163, V _a3164, V _a3165, V[] _rest3161) => {
return Call(halfW_39, V.Undef, O_3116, y_3166);
}, 1, "rT", true)).Put("zAt", Fn((V _arrowThis3176, int _argc3168, V x_3174, V y_3175, V _a3172, V _a3173, V[] _rest3169) => {
return ((V)((Truthy(Call(inside_35, V.Undef, O_3116, x_3174, y_3175)) ? T_3117 : 0D)));
}, 2, "zAt", true)).Put("zE", Fn((V _arrowThis3183, int _argc3177, V _a3179, V _a3180, V _a3181, V _a3182, V[] _rest3178) => {
return ((V)((T_3117 + 0.25)));
}, 0, "zE", true)).Put("cheese", cheese_3120).Put("back", InvokeC(S_3114, "rgrad", ref _ic[941], ((V)("pzb")), Arr(Arr(((V)(0D)), ((V)("#fff2d2"))), Arr(((V)(0.6)), ((V)("#f2d39a"))), Arr(((V)(1D)), ((V)("#d6a660")))))).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self3184, int _argc3185, V B_3191, V D_3192, V _a3189, V _a3190, V[] _rest3186) => {
V P3_3193 = default;
V set_3194 = default;
V T_3195 = default;
V pull_3196 = default;
double flop_3197 = 0;
V W_3198 = default;
V all_3199 = default;
V fr_3200 = default;
double s_3201 = 0;
V cir_3202 = default;
V C_3203 = default;
V R_3204 = default;
V lp_3205 = default;
JsStrBuf sd_3206 = null;
if (_self3184.IsNullish) _self3184 = GlobalV;
{ V _t3207 = D_3192;
if (_t3207.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3207));
{ V _t3208 = Get(_t3207, "P3");
P3_3193 = _t3208; }
{ V _t3209 = Get(_t3207, "set");
set_3194 = _t3209; } }
T_3195 = GetC(B_3191, "T", ref _ic[942]);
pull_3196 = Call(clamp_12, V.Undef, InvokeC(D_3192, "bv", ref _ic[944], ((V)("pull"))), ((V)(0D)), ((V)(1.2)));
flop_3197 = (ToNum(Call(clamp_12, V.Undef, InvokeC(D_3192, "bv", ref _ic[946], ((V)("flop"))), ((V)((-1D))), ((V)(1D)))) * 10D);
W_3198 = Fn((V _arrowThis3219, int _argc3210, V x_3216, V y_3217, V z_3218, V _a3215, V[] _rest3211) => {
double u_3220 = 0;
u_3220 = H387(((46D - ToNum(y_3217)) / 36D), 0D, 1D);
return Call(P3_3193, V.Undef, x_3216, Add(y_3217, ((V)((((System.Math.Abs(flop_3197) * u_3220) * u_3220) * 0.35)))), Add(z_3218, ((V)(((flop_3197 * u_3220) * u_3220)))));
return default;
}, 3, "", true);
all_3199 = Arr();
InvokeC(GetC(B_3191, "rings", ref _ic[953]), "forEach", ref _ic[954], Fn((V _arrowThis3228, int _argc3221, V R_3227, V _a3224, V _a3225, V _a3226, V[] _rest3222) => {
return InvokeC(GetC(R_3227, "Q", ref _ic[951]), "forEach", ref _ic[952], Fn((V _arrowThis3236, int _argc3229, V p_3235, V _a3232, V _a3233, V _a3234, V[] _rest3230) => {
InvokeC(all_3199, "push", ref _ic[948], Call(W_3198, V.Undef, GetIdx(p_3235, 0D), GetIdx(p_3235, 1D), GetC(R_3227, "z", ref _ic[947])));
InvokeC(all_3199, "push", ref _ic[950], Call(W_3198, V.Undef, GetIdx(p_3235, 0D), GetIdx(p_3235, 1D), ((V)((-ToNum(GetC(R_3227, "z", ref _ic[949])))))));
return default;
}, 1, "", true));
}, 1, "", true));
Set(B_3191, "d", InvokeC(D_3192, "hull", ref _ic[955], all_3199));
fr_3200 = (GeN(GetC(D_3192, "front", ref _ic[956]), 0D) ? V.True : V.False);
s_3201 = (Truthy(fr_3200) ? 1D : (-1D));
Call(set_3194, V.Undef, GetC(B_3191, "face", ref _ic[957]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(GetIdx(GetC(B_3191, "rings", ref _ic[958]), (ToNum(GetC(GetC(B_3191, "rings", ref _ic[959]), "length", ref _ic[960])) - 1D)), "Q", ref _ic[961]), "map", ref _ic[962], Fn((V _arrowThis3244, int _argc3237, V p_3243, V _a3240, V _a3241, V _a3242, V[] _rest3238) => {
return Call(W_3198, V.Undef, GetIdx(p_3243, 0D), GetIdx(p_3243, 1D), ((V)((s_3201 * ToNum(T_3195)))));
}, 1, "", true))));
Call(set_3194, V.Undef, GetC(B_3191, "face", ref _ic[963]), ((V)("fill")), (Truthy(fr_3200) ? GetC(B_3191, "cheese", ref _ic[964]) : GetC(B_3191, "back", ref _ic[965])));
InvokeC(GetC(B_3191, "dec", ref _ic[966]), "setAttribute", ref _ic[967], ((V)("opacity")), ((V)((Truthy(fr_3200) ? 1D : 0D))));
Call(set_3194, V.Undef, GetC(B_3191, "spots", ref _ic[968]), ((V)("opacity")), ((V)((Truthy(fr_3200) ? 0D : 0.4))));
cir_3202 = Fn((V _arrowThis3256, int _argc3245, V x_3251, V y_3252, V r_3253, V z_3254, V[] _rest3246) => {
V n_3255 = default;
n_3255 = (_argc3245 > 4 ? _rest3246[0] : V.Undef);
return Call(polyW_18, V.Undef, Array_from(NewObj(1).Put("length", (n_3255 is var _t3257 && Truthy(_t3257) ? _t3257 : ((V)(14D)))).V, Fn((V _arrowThis3266, int _argc3258, V __3264, V k_3265, V _a3262, V _a3263, V[] _rest3259) => {
return Call(W_3198, V.Undef, Add(x_3251, ((V)((ToNum(r_3253) * FdLibm.Cos(((ToNum(k_3265) / ToNum((n_3255 is var _t3267 && Truthy(_t3267) ? _t3267 : ((V)(14D))))) * TAU_9)))))), Add(y_3252, ((V)((ToNum(r_3253) * FdLibm.Sin(((ToNum(k_3265) / ToNum((n_3255 is var _t3268 && Truthy(_t3268) ? _t3268 : ((V)(14D))))) * TAU_9)))))), z_3254);
}, 2, "", true)));
}, 5, "", true);
if (Truthy(fr_3200)) {
InvokeC(GetC(B_3191, "DC", ref _ic[970]), "forEach", ref _ic[971], Fn((V _arrowThis3277, int _argc3269, V o_3275, V i_3276, V _a3273, V _a3274, V[] _rest3270) => {
return Call(set_3194, V.Undef, GetC(o_3275, "e", ref _ic[969]), ((V)("d")), Call(decD_26, V.Undef, o_3275, Fn((V _arrowThis3286, int _argc3278, V x_3284, V y_3285, V _a3282, V _a3283, V[] _rest3279) => {
return Call(W_3198, V.Undef, x_3284, y_3285, Add(Add(T_3195, ((V)(0.15))), ((V)((ToNum(i_3276) * 0.004)))));
}, 2, "", true)));
}, 2, "", true));
} else {
Call(set_3194, V.Undef, GetC(B_3191, "spots", ref _ic[972]), ((V)("d")), InvokeC(InvokeC(Arr(Arr(((V)(44D)), ((V)(40D)), ((V)(1.4))), Arr(((V)(58D)), ((V)(46D)), ((V)(1.3))), Arr(((V)(50D)), ((V)(58D)), ((V)(1.5))), Arr(((V)(40D)), ((V)(62D)), ((V)(1.1))), Arr(((V)(62D)), ((V)(64D)), ((V)(1.2))), Arr(((V)(30D)), ((V)(66D)), ((V)(1D))), Arr(((V)(70D)), ((V)(60D)), ((V)(1.3)))), "map", ref _ic[973], Fn((V _arrowThis3300, int _argc3287, V _a3289, V _a3290, V _a3291, V _a3292, V[] _rest3288) => {
V x_3295 = default;
V y_3297 = default;
V r_3299 = default;
{ V _t3293 = ListOf(_a3289);
{ V _t3294 = GetIdx(_t3293, 0D);
x_3295 = _t3294; }
{ V _t3296 = GetIdx(_t3293, 1D);
y_3297 = _t3296; }
{ V _t3298 = GetIdx(_t3293, 2D);
r_3299 = _t3298; }
}
return Call(cir_3202, V.Undef, x_3295, y_3297, r_3299, ((V)(((-ToNum(T_3195)) - 0.15))), ((V)(8D)));
}, 1, "", true)), "join", ref _ic[974], ((V)(""))));
}
C_3203 = Arr();
R_3204 = Arr();
{
double i_3301 = 0;
i_3301 = 0D;
while (true) {
if (!((i_3301 <= 10D))) break;
double t_3303 = 0;
double u_3304 = 0;
double x_3305 = 0;
double y_3306 = 0;
t_3303 = (i_3301 / 10D);
u_3304 = (1D - t_3303);
x_3305 = ((((u_3304 * u_3304) * 7.5) + (((2D * u_3304) * t_3303) * 50D)) + ((t_3303 * t_3303) * 92.5));
y_3306 = (((((u_3304 * u_3304) * 80D) + (((2D * u_3304) * t_3303) * 91.5)) + ((t_3303 * t_3303) * 80D)) + (ToNum(pull_3196) * 6D));
InvokeC(C_3203, "push", ref _ic[975], Arr(((V)(x_3305)), ((V)(y_3306)), ((V)(0D))));
InvokeC(R_3204, "push", ref _ic[976], ((V)((4.6 - (0.9 * Pow((System.Math.Abs((t_3303 - 0.5)) * 2D), 3D))))));
i_3301++;
}
}
Call(set_3194, V.Undef, GetC(B_3191, "crust", ref _ic[977]), ((V)("d")), Call(tubeD_47, V.Undef, D_3192, C_3203, R_3204));
lp_3205 = InvokeC(InvokeC(C_3203, "slice", ref _ic[978], ((V)(1D)), ((V)((-1D)))), "map", ref _ic[979], Fn((V _arrowThis3315, int _argc3307, V c_3313, V i_3314, V _a3311, V _a3312, V[] _rest3308) => {
return Call(P3_3193, V.Undef, GetIdx(c_3313, 0D), ((V)((ToNum(GetIdx(c_3313, 1D)) - (ToNum(GetK(R_3204, Add(i_3314, ((V)(1D))))) * 0.72)))), ((V)(((s_3201 * ToNum(GetK(R_3204, Add(i_3314, ((V)(1D)))))) * 0.55))));
}, 2, "", true));
Call(set_3194, V.Undef, GetC(B_3191, "cl", ref _ic[980]), ((V)("d")), Call(runs_21, V.Undef, lp_3205, InvokeC(lp_3205, "map", ref _ic[981], Fn((V _arrowThis3322, int _argc3316, V _a3318, V _a3319, V _a3320, V _a3321, V[] _rest3317) => {
return (true ? V.True : V.False);
}, 0, "", true))));
Call(set_3194, V.Undef, GetC(B_3191, "char", ref _ic[982]), ((V)("d")), InvokeC(InvokeC(Arr(Arr(((V)(1.6)), ((V)((-0.1))), ((V)(1.1))), Arr(((V)(3.2)), ((V)(0.25)), ((V)(0.8))), Arr(((V)(4.6)), ((V)((-0.2))), ((V)(1.2))), Arr(((V)(6.3)), ((V)(0.15)), ((V)(0.9))), Arr(((V)(7.7)), ((V)((-0.15))), ((V)(1D))), Arr(((V)(8.9)), ((V)(0.3)), ((V)(0.7)))), "map", ref _ic[985], Fn((V _arrowThis3336, int _argc3323, V _a3325, V _a3326, V _a3327, V _a3328, V[] _rest3324) => {
double a_3337 = 0;
double f_3338 = 0;
Tup c_3339 = default;
V rr_3340 = default;
V i_3331 = default;
V dy_3333 = default;
V r_3335 = default;
{ V _t3329 = ListOf(_a3325);
{ V _t3330 = GetIdx(_t3329, 0D);
i_3331 = _t3330; }
{ V _t3332 = GetIdx(_t3329, 1D);
dy_3333 = _t3332; }
{ V _t3334 = GetIdx(_t3329, 2D);
r_3335 = _t3334; }
}
a_3337 = System.Math.Floor(ToNum(i_3331));
f_3338 = (ToNum(i_3331) - a_3337);
c_3339 = new Tup(Add(GetIdx(GetIdx(C_3203, a_3337), 0D), ((V)(((ToNum(GetIdx(GetIdx(C_3203, (a_3337 + 1D)), 0D)) - ToNum(GetIdx(GetIdx(C_3203, a_3337), 0D))) * f_3338)))), Add(GetIdx(GetIdx(C_3203, a_3337), 1D), ((V)(((ToNum(GetIdx(GetIdx(C_3203, (a_3337 + 1D)), 1D)) - ToNum(GetIdx(GetIdx(C_3203, a_3337), 1D))) * f_3338)))));
rr_3340 = GetIdx(R_3204, a_3337);
return Call(ellD_20, V.Undef, Call(P3_3193, V.Undef, c_3339.Get(0), Add(c_3339.Get(1), ((V)((ToNum(dy_3333) * ToNum(rr_3340))))), ((V)(((s_3201 * ToNum(rr_3340)) * 0.82)))), ((V)((ToNum(r_3335) * ToNum(GetC(D_3192, "kS", ref _ic[983]))))), ((V)(((ToNum(r_3335) * 0.65) * ToNum(GetC(D_3192, "kS", ref _ic[984]))))), ((V)(0D)));
return default;
}, 1, "", true)), "join", ref _ic[986], ((V)(""))));
sd_3206 = new JsStrBuf("");
if (GtN(pull_3196, 0.02)) {
InvokeC(Arr(((V)(20D)), ((V)(33D)), ((V)(47D)), ((V)(61D)), ((V)(75D))), "forEach", ref _ic[988], Fn((V _arrowThis3349, int _argc3341, V x_3347, V i_3348, V _a3345, V _a3346, V[] _rest3342) => {
double yb_3350 = 0;
V a_3351 = default;
V b_3352 = default;
V m_3353 = default;
yb_3350 = (74D + ((1D - Pow(((ToNum(x_3347) - 50D) / 42D), 2D)) * 5D));
a_3351 = Call(W_3198, V.Undef, x_3347, ((V)((yb_3350 - 1D))), ((V)((s_3201 * ToNum(Add(T_3195, ((V)(0.3))))))));
b_3352 = Call(P3_3193, V.Undef, Add(x_3347, ((V)((FdLibm.Sin((ToNum(i_3348) * 2.1)) * 1.2)))), ((V)(((yb_3350 + 2D) + (ToNum(pull_3196) * 6D)))), ((V)((s_3201 * 1D))));
m_3353 = Call(P3_3193, V.Undef, Add(x_3347, ((V)(((FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_3192, "ts", ref _ic[987])) * 6D))), i_3348))) * 0.8) * ToNum(pull_3196))))), ((V)(((yb_3350 + 1D) + (ToNum(pull_3196) * 3D)))), ((V)((s_3201 * ToNum(Add(T_3195, ((V)(0.5))))))));
sd_3206.S("M").V(Call(pt_15, V.Undef, a_3351)).S("Q").V(Call(pt_15, V.Undef, m_3353)).S(" ").V(Call(pt_15, V.Undef, b_3352));
return default;
}, 2, "", true));
}
Call(set_3194, V.Undef, GetC(B_3191, "strings", ref _ic[989]), ((V)("d")), (((V)(sd_3206.Str)) is var _t3354 && Truthy(_t3354) ? _t3354 : ((V)("M0 0"))));
Call(set_3194, V.Undef, GetC(B_3191, "strings", ref _ic[990]), ((V)("stroke-width")), ((V)(H100((0.6 + (ToNum(pull_3196) * 1.2))))));
return default;
}, 2, "draw", false)).V);
Set(MODELS_44, "sunny", NewObj(2).Put("setup", Fn((V _self3355, int _argc3356, V S_3362, V _a3359, V _a3360, V _a3361, V[] _rest3357) => {
V sk_3363 = default;
V O_3364 = default;
V rT_3365 = default;
double YK_3366 = 0;
V crack_3367 = default;
V spk_3368 = default;
V open_3369 = default;
V yolk_3370 = default;
V capE_3371 = default;
V capL_3372 = default;
V SP_3373 = default;
V OS_3374 = default;
V roll_3375 = default;
if (_self3355.IsNullish) _self3355 = GlobalV;
{ V _t3376 = S_3362;
if (_t3376.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3376));
{ V _t3377 = Get(_t3376, "sk");
sk_3363 = _t3377; } }
O_3364 = InvokeC(S_3362, "outline", ref _ic[991], sk_3363, ((V)(72D)));
rT_3365 = Fn((V _arrowThis3385, int _argc3378, V y_3384, V _a3381, V _a3382, V _a3383, V[] _rest3379) => {
return Call(halfW_39, V.Undef, O_3364, Call(clamp_12, V.Undef, y_3384, ((V)(12.2)), ((V)(91.8))));
}, 1, "", true);
YK_3366 = 31.8;
InvokeC(S_3362, "hide", ref _ic[995], Fn((V _arrowThis3393, int _argc3386, V q_3392, V _a3389, V _a3390, V _a3391, V[] _rest3387) => {
return (GetC(q_3392, "inBody", ref _ic[992]) is var _t3394 && !Truthy(_t3394) ? _t3394 : ((SEqS(InvokeC(S_3362, "s", ref _ic[993], q_3392), "#c9a87c") || SEqS(InvokeC(S_3362, "f", ref _ic[994], q_3392), "#d8c09c")) ? V.True : V.False));
}, 1, "", true));
crack_3367 = InvokeC(S_3362, "path", ref _ic[996], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#c9a87c"))).Put("stroke-width", ((V)(0.9))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V);
spk_3368 = InvokeC(S_3362, "path", ref _ic[997], NewObj(2).Put("fill", ((V)("#d8c09c"))).Put("opacity", ((V)(0.55))).V);
open_3369 = InvokeC(S_3362, "path", ref _ic[998], NewObj(1).Put("fill", ((V)("#fffdf6"))).V);
yolk_3370 = InvokeC(S_3362, "path", ref _ic[1000], NewObj(1).Put("fill", InvokeC(S_3362, "rgrad", ref _ic[999], ((V)("sny")), Arr(Arr(((V)(0D)), ((V)("#fff3a8"))), Arr(((V)(0.6)), ((V)("#ffc42c"))), Arr(((V)(1D)), ((V)("#ef9410")))), NewObj(3).Put("cx", ((V)("42%"))).Put("cy", ((V)("35%"))).Put("r", ((V)("70%"))).V)).V);
capE_3371 = Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", InvokeC(S_3362, "f", ref _ic[1001], sk_3363)).V, GetC(S_3362, "gB", ref _ic[1002]));
capL_3372 = Call(el_14, V.Undef, ((V)("path")), NewObj(3).Put("fill", ((V)("none"))).Put("stroke", ((V)("#c9a87c"))).Put("stroke-width", ((V)(0.8))).V, GetC(S_3362, "gB", ref _ic[1003]));
SP_3373 = InvokeC(Array_from(NewObj(1).Put("length", ((V)(18D))).V, FnTup((V _arrowThis3415, int _argc3407, V __3413, V i_3414, V _a3411, V _a3412, V[] _rest3408) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_3414) * 3.7))))) * TAU_9))), ((V)((16D + (ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_3414) * 5.9))))) * 72D)))));
}, 2, "", true)), "filter", ref _ic[1004], Fn((V _arrowThis3406, int _argc3395, V _a3397, V _a3398, V _a3399, V _a3400, V[] _rest3396) => {
V f_3403 = default;
V y_3405 = default;
{ V _t3401 = ListOf(_a3397);
{ V _t3402 = GetIdx(_t3401, 0D);
f_3403 = _t3402; }
{ V _t3404 = GetIdx(_t3401, 1D);
y_3405 = _t3404; }
}
return (!((((System.Math.Abs(FdLibm.Atan2(FdLibm.Sin(ToNum(f_3403)), FdLibm.Cos(ToNum(f_3403)))) < 0.55) && GtN(y_3405, 50D)) && LtN(y_3405, 72D))) ? V.True : V.False);
}, 1, "", true));
OS_3374 = InvokeC(O_3364, "filter", ref _ic[1005], Fn((V _arrowThis3424, int _argc3416, V p_3422, V i_3423, V _a3420, V _a3421, V[] _rest3417) => {
return (((ToNum(i_3423) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true));
roll_3375 = Fn((V _arrowThis3435, int _argc3425, V a_3431, V P_3432, V G_3433, V sy_3434, V[] _rest3426) => {
double c_3436 = 0;
double s_3437 = 0;
V lf_3438 = default;
V px_3439 = default;
V cx_3440 = default;
double cy_3441 = 0;
double my_3442 = 0;
c_3436 = FdLibm.Cos(ToNum(a_3431));
s_3437 = FdLibm.Sin(ToNum(a_3431));
lf_3438 = (((V)(ToNum(GetC(P_3432, "lift", ref _ic[1006])))) is var _t3443 && Truthy(_t3443) ? _t3443 : ((V)(0D)));
px_3439 = (((V)(ToNum(GetC(P_3432, "x", ref _ic[1007])))) is var _t3444 && Truthy(_t3444) ? _t3444 : ((V)(0D)));
cx_3440 = Add(((V)(50D)), px_3439);
cy_3441 = ((ToNum(G_3433) - ToNum(lf_3438)) - ((ToNum(G_3433) - 56D) * ToNum(sy_3434)));
my_3442 = (-1000000000D);
InvokeC(OS_3374, "forEach", ref _ic[1008], Fn((V _arrowThis3452, int _argc3445, V p_3451, V _a3448, V _a3449, V _a3450, V[] _rest3446) => {
V gx_3453 = default;
double gy_3454 = 0;
double y_3455 = 0;
gx_3453 = Add(GetIdx(p_3451, 0D), px_3439);
gy_3454 = ((ToNum(G_3433) - ToNum(lf_3438)) - ((ToNum(G_3433) - ToNum(GetIdx(p_3451, 1D))) * ToNum(sy_3434)));
y_3455 = ((cy_3441 + ((ToNum(gx_3453) - ToNum(cx_3440)) * s_3437)) + ((gy_3454 - cy_3441) * c_3436));
if ((y_3455 > my_3442)) {
my_3442 = y_3455;
}
return default;
}, 1, "", true));
return NewObj(5).Put("c", ((V)(c_3436))).Put("s", ((V)(s_3437))).Put("cx", cx_3440).Put("cy", ((V)(cy_3441))).Put("up", ((V)((my_3442 - (ToNum(G_3433) - ToNum(lf_3438)))))).V;
return default;
}, 4, "", true);
return NewObj(15).Put("O", O_3364).Put("rT", rT_3365).Put("YK", ((V)(YK_3366))).Put("crack", crack_3367).Put("spk", spk_3368).Put("open", open_3369).Put("yolk", yolk_3370).Put("capE", capE_3371).Put("capL", capL_3372).Put("SP", SP_3373).Put("roll", roll_3375).Put("rx", ((V)(30D))).Put("ya", ((V)(30D))).Put("yb", ((V)(88D))).Put("zE", Fn((V _arrowThis3464, int _argc3456, V dx_3462, V dy_3463, V _a3460, V _a3461, V[] _rest3457) => {
V r_3465 = default;
r_3465 = Call(rT_3365, V.Undef, Add(GetC(S_3362, "HY", ref _ic[1009]), dy_3463));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_3465) * ToNum(r_3465)) - (ToNum(dx_3462) * ToNum(dx_3462))))) + 0.3)));
return default;
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self3466, int _argc3467, V B_3473, V D_3474, V _a3471, V _a3472, V[] _rest3468) => {
V P3_3475 = default;
V set_3476 = default;
V rT_3477 = default;
V YK_3478 = default;
V cap_3479 = default;
V wob_3480 = default;
V ring_3481 = default;
V y0_3482 = default;
V hp_3483 = default;
V rk_3484 = default;
V CA_3485 = default;
V cq_3486 = default;
double EL_3487 = 0;
V PE_3488 = default;
double yr_3489 = 0;
double yk_3490 = 0;
double lift_3491 = 0;
double tip_3492 = 0;
double ct_3493 = 0;
double st_3494 = 0;
Tup pv_3495 = default;
V cp_3496 = default;
V cl_3497 = default;
if (_self3466.IsNullish) _self3466 = GlobalV;
{ V _t3498 = D_3474;
if (_t3498.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3498));
{ V _t3499 = Get(_t3498, "P3");
P3_3475 = _t3499; }
{ V _t3500 = Get(_t3498, "set");
set_3476 = _t3500; } }
rT_3477 = GetC(B_3473, "rT", ref _ic[1010]);
YK_3478 = GetC(B_3473, "YK", ref _ic[1011]);
cap_3479 = Call(clamp_12, V.Undef, InvokeC(D_3474, "bv", ref _ic[1013], ((V)("cap"))), ((V)(0D)), ((V)(1.2)));
wob_3480 = Call(clamp_12, V.Undef, InvokeC(D_3474, "bv", ref _ic[1015], ((V)("wob"))), ((V)(0D)), ((V)(1.6)));
ring_3481 = Fn((V _arrowThis3510, int _argc3501, V r_3507, V y_3508, V n_3509, V _a3506, V[] _rest3502) => {
return Array_from(NewObj(1).Put("length", n_3509).V, Fn((V _arrowThis3519, int _argc3511, V __3517, V k_3518, V _a3515, V _a3516, V[] _rest3512) => {
double f_3520 = 0;
f_3520 = ((ToNum(k_3518) / ToNum(n_3509)) * TAU_9);
return Call(P3_3475, V.Undef, ((V)((50D + (ToNum(r_3507) * FdLibm.Sin(f_3520))))), y_3508, ((V)((ToNum(r_3507) * FdLibm.Cos(f_3520)))));
return default;
}, 2, "", true));
}, 3, "", true);
y0_3482 = (GtN(cap_3479, 0.02) ? YK_3478 : ((V)(12.2)));
hp_3483 = Arr();
{
double i_3521 = 0;
i_3521 = 0D;
while (true) {
if (!((i_3521 <= 18D))) break;
V y_3523 = default;
y_3523 = Add(y0_3482, ((V)((((91.8 - ToNum(y0_3482)) * i_3521) / 18D))));
InvokeSpread(hp_3483, "push", new ArrBuilder().Spread(Call(ring_3481, V.Undef, Call(rT_3477, V.Undef, y_3523), y_3523, ((V)(24D)))).V);
i_3521++;
}
}
Set(B_3473, "d", InvokeC(D_3474, "hull", ref _ic[1016], hp_3483));
Call(set_3476, V.Undef, GetC(B_3473, "spk", ref _ic[1017]), ((V)("d")), (InvokeC(InvokeC(InvokeC(GetC(B_3473, "SP", ref _ic[1019]), "filter", ref _ic[1020], Fn((V _arrowThis3547, int _argc3536, V _a3538, V _a3539, V _a3540, V _a3541, V[] _rest3537) => {
V f_3544 = default;
V y_3546 = default;
{ V _t3542 = ListOf(_a3538);
{ V _t3543 = GetIdx(_t3542, 0D);
f_3544 = _t3543; }
{ V _t3545 = GetIdx(_t3542, 1D);
y_3546 = _t3545; }
}
return ((Gt(y_3546, Add(y0_3482, ((V)(1D)))) && GtN(Invoke(D_3474, "facing", ((V)((50D + (ToNum(Call(rT_3477, V.Undef, y_3546)) * FdLibm.Sin(ToNum(f_3544)))))), y_3546, ((V)((ToNum(Call(rT_3477, V.Undef, y_3546)) * FdLibm.Cos(ToNum(f_3544))))), ((V)(FdLibm.Sin(ToNum(f_3544)))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(f_3544))))), 0.05)) ? V.True : V.False);
}, 1, "", true)), "map", ref _ic[1021], Fn((V _arrowThis3535, int _argc3524, V _a3526, V _a3527, V _a3528, V _a3529, V[] _rest3525) => {
V f_3532 = default;
V y_3534 = default;
{ V _t3530 = ListOf(_a3526);
{ V _t3531 = GetIdx(_t3530, 0D);
f_3532 = _t3531; }
{ V _t3533 = GetIdx(_t3530, 1D);
y_3534 = _t3533; }
}
return Call(circD_19, V.Undef, Call(P3_3475, V.Undef, ((V)((50D + (ToNum(Add(Call(rT_3477, V.Undef, y_3534), ((V)(0.1)))) * FdLibm.Sin(ToNum(f_3532)))))), y_3534, ((V)((ToNum(Add(Call(rT_3477, V.Undef, y_3534), ((V)(0.1)))) * FdLibm.Cos(ToNum(f_3532)))))), ((V)((0.75 * ToNum(GetC(D_3474, "kS", ref _ic[1018]))))));
}, 1, "", true)), "join", ref _ic[1022], ((V)(""))) is var _t3548 && Truthy(_t3548) ? _t3548 : ((V)("M0 0"))));
rk_3484 = Call(rT_3477, V.Undef, YK_3478);
CA_3485 = InvokeC(GetC(SN_45, "h", ref _ic[1023]), "frontArc", ref _ic[1024], D_3474, rk_3484, YK_3478, ((V)(72D)));
cq_3486 = InvokeC(CA_3485, "map", ref _ic[1025], Fn((V _arrowThis3557, int _argc3549, V f_3555, V i_3556, V _a3553, V _a3554, V[] _rest3550) => {
return Call(P3_3475, V.Undef, ((V)((50D + (ToNum(Add(rk_3484, ((V)(0.1)))) * FdLibm.Sin(ToNum(f_3555)))))), Add(YK_3478, ((V)((NumTruthy((ToNum(i_3556) % 2D)) ? (-1.6) : 1.4)))), ((V)((ToNum(Add(rk_3484, ((V)(0.1)))) * FdLibm.Cos(ToNum(f_3555))))));
}, 2, "", true));
if (LeN(cap_3479, 0.02)) {
Call(set_3476, V.Undef, GetC(B_3473, "crack", ref _ic[1026]), ((V)("d")), (Call(runs_21, V.Undef, cq_3486, InvokeC(cq_3486, "map", ref _ic[1027], Fn((V _arrowThis3564, int _argc3558, V _a3560, V _a3561, V _a3562, V _a3563, V[] _rest3559) => {
return (true ? V.True : V.False);
}, 0, "", true))) is var _t3565 && Truthy(_t3565) ? _t3565 : ((V)("M0 0"))));
InvokeC(Arr(((V)("open")), ((V)("yolk")), ((V)("capE")), ((V)("capL"))), "forEach", ref _ic[1028], Fn((V _arrowThis3573, int _argc3566, V k_3572, V _a3569, V _a3570, V _a3571, V[] _rest3567) => {
return Call(set_3476, V.Undef, GetK(B_3473, k_3572), ((V)("d")), ((V)("M0 0")));
}, 1, "", true));
return default;
}
Call(set_3476, V.Undef, GetC(B_3473, "crack", ref _ic[1029]), ((V)("d")), ((V)("M0 0")));
EL_3487 = 0.22;
PE_3488 = FnTup((V _arrowThis3583, int _argc3574, V x_3580, V y_3581, V z_3582, V _a3579, V[] _rest3575) => {
Tup p_3584 = default;
p_3584 = CallT(P3_3475, V.Undef, x_3580, y_3581, z_3582);
return new Tup(p_3584.Get(0), Add(p_3584.Get(1), ((V)((EL_3487 * (ToNum(InvokeC(D_3474, "Z3", ref _ic[1030], x_3580, y_3581, z_3582)) - ToNum(rk_3484)))))));
return default;
}, 3, "", true);
Call(set_3476, V.Undef, GetC(B_3473, "open", ref _ic[1031]), ((V)("d")), Call(polyW_18, V.Undef, Array_from(NewObj(1).Put("length", ((V)(36D))).V, FnTup((V _arrowThis3593, int _argc3585, V __3591, V k_3592, V _a3589, V _a3590, V[] _rest3586) => {
double f_3594 = 0;
f_3594 = ((ToNum(k_3592) / 36D) * TAU_9);
return CallT(PE_3488, V.Undef, ((V)((50D + (ToNum(rk_3484) * FdLibm.Sin(f_3594))))), YK_3478, ((V)((ToNum(rk_3484) * FdLibm.Cos(f_3594)))));
return default;
}, 2, "", true))));
yr_3489 = ((ToNum(rk_3484) * 0.62) * (1D + ((ToNum(wob_3480) * 0.06) * FdLibm.Sin((ToNum(GetC(D_3474, "ts", ref _ic[1032])) * 15D)))));
yk_3490 = ((ToNum(YK_3478) - 1.2) - ((ToNum(wob_3480) * 0.6) * FdLibm.Sin((ToNum(GetC(D_3474, "ts", ref _ic[1033])) * 17D))));
Call(set_3476, V.Undef, GetC(B_3473, "yolk", ref _ic[1034]), ((V)("d")), Call(polyW_18, V.Undef, Array_from(NewObj(1).Put("length", ((V)(30D))).V, FnTup((V _arrowThis3603, int _argc3595, V __3601, V k_3602, V _a3599, V _a3600, V[] _rest3596) => {
double f_3604 = 0;
f_3604 = ((ToNum(k_3602) / 30D) * TAU_9);
return CallT(PE_3488, V.Undef, ((V)((50D + (yr_3489 * FdLibm.Sin(f_3604))))), ((V)(yk_3490)), ((V)((yr_3489 * FdLibm.Cos(f_3604)))));
return default;
}, 2, "", true))));
lift_3491 = (ToNum(cap_3479) * 11D);
tip_3492 = (((ToNum(cap_3479) * 58D) * System.Math.PI) / 180D);
ct_3493 = FdLibm.Cos(tip_3492);
st_3494 = FdLibm.Sin(tip_3492);
pv_3495 = new Tup(((V)(50D)), YK_3478, ((V)((-ToNum(rk_3484)))));
cp_3496 = Arr();
{
double i_3605 = 0;
i_3605 = 0D;
while (true) {
if (!((i_3605 <= 8D))) break;
double y_3607 = 0;
V r_3608 = default;
y_3607 = (12.2 + (((ToNum(YK_3478) - 12.2) * i_3605) / 8D));
r_3608 = Call(rT_3477, V.Undef, ((V)(y_3607)));
{
double k_3609 = 0;
k_3609 = 0D;
while (true) {
if (!((k_3609 < 20D))) break;
double f_3611 = 0;
double x_3612 = 0;
double z_3613 = 0;
double vy_3614 = 0;
double vz_3615 = 0;
f_3611 = ((k_3609 / 20D) * TAU_9);
x_3612 = (50D + (ToNum(r_3608) * FdLibm.Sin(f_3611)));
z_3613 = (ToNum(r_3608) * FdLibm.Cos(f_3611));
vy_3614 = (y_3607 - ToNum(pv_3495.Get(1)));
vz_3615 = (z_3613 - ToNum(pv_3495.Get(2)));
InvokeC(cp_3496, "push", ref _ic[1035], Call(P3_3475, V.Undef, ((V)(x_3612)), ((V)(((ToNum(Add(pv_3495.Get(1), ((V)((vy_3614 * ct_3493))))) - (vz_3615 * st_3494)) - lift_3491))), Add(Add(pv_3495.Get(2), ((V)((vy_3614 * st_3494)))), ((V)((vz_3615 * ct_3493))))));
k_3609++;
}
}
i_3605++;
}
}
Call(set_3476, V.Undef, GetC(B_3473, "capE", ref _ic[1036]), ((V)("d")), InvokeC(D_3474, "hull", ref _ic[1037], cp_3496));
cl_3497 = Arr();
{
double k_3616 = 0;
k_3616 = 0D;
while (true) {
if (!((k_3616 <= 24D))) break;
double f_3618 = 0;
double x_3619 = 0;
double z_3620 = 0;
double vz_3621 = 0;
f_3618 = (((-System.Math.PI) / 2D) + ((System.Math.PI * k_3616) / 24D));
x_3619 = (50D + (ToNum(rk_3484) * FdLibm.Sin(f_3618)));
z_3620 = (ToNum(rk_3484) * FdLibm.Cos(f_3618));
vz_3621 = (z_3620 - ToNum(pv_3495.Get(2)));
InvokeC(cl_3497, "push", ref _ic[1038], Call(P3_3475, V.Undef, ((V)(x_3619)), ((V)(((ToNum(pv_3495.Get(1)) - (vz_3621 * st_3494)) - lift_3491))), Add(pv_3495.Get(2), ((V)((vz_3621 * ct_3493))))));
k_3616++;
}
}
Call(set_3476, V.Undef, GetC(B_3473, "capL", ref _ic[1039]), ((V)("d")), Call(runs_21, V.Undef, cl_3497, InvokeC(cl_3497, "map", ref _ic[1040], Fn((V _arrowThis3628, int _argc3622, V _a3624, V _a3625, V _a3626, V _a3627, V[] _rest3623) => {
return (true ? V.True : V.False);
}, 0, "", true))));
return default;
}, 2, "draw", false)).V);
Set(MODELS_44, "khinki", NewObj(2).Put("setup", Fn((V _self3629, int _argc3630, V S_3636, V _a3633, V _a3634, V _a3635, V[] _rest3631) => {
V sk_3637 = default;
V O_3638 = default;
V rT_3639 = default;
V KN_3640 = default;
V kn_3641 = default;
V KF_3642 = default;
double Y0_3643 = 0;
double Y1_3644 = 0;
V tw_3645 = default;
V xw_3646 = default;
V dep_3647 = default;
V PG_3648 = default;
V LN_3649 = default;
V knob_3650 = default;
V KG_3651 = default;
V KL_3652 = default;
V pep_3653 = default;
V cone_3654 = default;
V kp_3655 = default;
V PE_3656 = default;
double LC_3657 = 0;
V limb_3658 = default;
if (_self3629.IsNullish) _self3629 = GlobalV;
{ V _t3659 = S_3636;
if (_t3659.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3659));
{ V _t3660 = Get(_t3659, "sk");
sk_3637 = _t3660; } }
O_3638 = InvokeC(S_3636, "outline", ref _ic[1041], sk_3637, ((V)(80D)));
rT_3639 = Fn((V _arrowThis3668, int _argc3661, V y_3667, V _a3664, V _a3665, V _a3666, V[] _rest3662) => {
return Call(halfW_39, V.Undef, O_3638, Call(clamp_12, V.Undef, y_3667, ((V)(27.6)), ((V)(90.2))));
}, 1, "", true);
KN_3640 = Fn((V _arrowThis3676, int _argc3669, V y_3675, V _a3672, V _a3673, V _a3674, V[] _rest3670) => {
return ((V)((GeN(y_3675, 20.5) ? (6.9 - ((28.5 - ToNum(y_3675)) * 0.16)) : (5.62 * System.Math.Sqrt(Max(0D, (1D - Pow(((20.5 - ToNum(y_3675)) / 3.6), 2D))))))));
}, 1, "", true);
kn_3641 = GetIdx(InvokeC(S_3636, "hide", ref _ic[1045], Fn((V _arrowThis3684, int _argc3677, V q_3683, V _a3680, V _a3681, V _a3682, V[] _rest3678) => {
return (GetC(q_3683, "inBody", ref _ic[1042]) is var _t3685 && !Truthy(_t3685) ? _t3685 : InvokeC(NewRegExp(RX12, "^url\\(#k", ""), "test", ref _ic[1044], InvokeC(S_3636, "f", ref _ic[1043], q_3683)));
}, 1, "", true)), 0D);
KF_3642 = (Truthy(kn_3641) ? InvokeC(S_3636, "f", ref _ic[1046], kn_3641) : ((V)("#e3c895")));
InvokeC(S_3636, "hide", ref _ic[1049], Fn((V _arrowThis3693, int _argc3686, V q_3692, V _a3689, V _a3690, V _a3691, V[] _rest3687) => {
return (GetC(q_3692, "inBody", ref _ic[1047]) is var _t3694 && !Truthy(_t3694) ? _t3694 : InvokeC(S_3636, "dk", ref _ic[1048], q_3692));
}, 1, "", true));
Y0_3643 = 28.2;
Y1_3644 = 90D;
tw_3645 = Fn((V _arrowThis3702, int _argc3695, V y_3701, V _a3698, V _a3699, V _a3700, V[] _rest3696) => {
return ((V)((0.55 * Pow((1D - H387(((ToNum(y_3701) - Y0_3643) / 30.8), 0D, 1D)), 2D))));
}, 1, "", true);
xw_3646 = Fn((V _arrowThis3710, int _argc3703, V y_3709, V _a3706, V _a3707, V _a3708, V[] _rest3704) => {
return ((V)(Pow((1D - H387(((ToNum(y_3709) - Y0_3643) / 44D), 0D, 1D)), 2D)));
}, 1, "", true);
dep_3647 = Fn((V _arrowThis3718, int _argc3711, V y_3717, V _a3714, V _a3715, V _a3716, V[] _rest3712) => {
return ((V)((LeN(y_3717, 59D) ? (0.8 + (3D * Pow((1D - H387(((ToNum(y_3717) - Y0_3643) / 30.8), 0D, 1D)), 0.8))) : (LeN(y_3717, 81D) ? (0.8 + (0.55 * FdLibm.Sin(((((ToNum(y_3717) - 59D) / 22D) * System.Math.PI) / 2D)))) : (0.4 + (0.95 * FdLibm.Cos(((H387(((ToNum(y_3717) - 81D) / 9D), 0D, 1D) * System.Math.PI) / 2D))))))));
}, 1, "", true);
PG_3648 = InvokeC(S_3636, "g", ref _ic[1050]);
LN_3649 = InvokeC(S_3636, "g", ref _ic[1051]);
knob_3650 = InvokeC(S_3636, "path", ref _ic[1052], NewObj(1).Put("fill", KF_3642).V);
KG_3651 = InvokeC(S_3636, "g", ref _ic[1053]);
KL_3652 = InvokeC(S_3636, "g", ref _ic[1054]);
pep_3653 = InvokeC(S_3636, "path", ref _ic[1055], NewObj(1).Put("fill", ((V)("#3e3028"))).V);
cone_3654 = Call(longSet_32, V.Undef, S_3636, NewObj(13).Put("N", ((V)(18D))).Put("ph", ((V)(((-TAU_9) / 36D)))).Put("rT", rT_3639).Put("y0", ((V)(Y0_3643))).Put("y1", ((V)(Y1_3644))).Put("NY", ((V)(24D))).Put("SY", Arr(((V)(28.2)), ((V)(36D)), ((V)(45D)), ((V)(56D)), ((V)(68D)), ((V)(79D)), ((V)(89.6)))).Put("tw", tw_3645).Put("dep", dep_3647).Put("cols", Arr(((V)("#b08c56")), ((V)("#ead6ac")), ((V)("#fdf3dc")))).Put("lc", ((V)("#a68552"))).Put("lw", ((V)(0.6))).Put("LS", Arr(Arr(((V)(0D)), ((V)(0.8))), Arr(((V)(0.45)), ((V)(0.55))), Arr(((V)(0.8)), ((V)(0.34))), Arr(((V)(1D)), ((V)(0.2))))).V, PG_3648, LN_3649);
kp_3655 = Call(pleatSet_29, V.Undef, NewObj(11).Put("N", ((V)(7D))).Put("rT", KN_3640).Put("y0", ((V)(18.2))).Put("yG", ((V)(28.8))).Put("yR", ((V)(28.8))).Put("ph", ((V)(0.3))).Put("tw", Fn((V _arrowThis3726, int _argc3719, V u_3725, V _a3722, V _a3723, V _a3724, V[] _rest3720) => {
return ((V)((1.25 * (1D - ToNum(u_3725)))));
}, 1, "tw", true)).Put("dep", Fn((V _arrowThis3733, int _argc3727, V _a3729, V _a3730, V _a3731, V _a3732, V[] _rest3728) => {
return ((V)(1D));
}, 0, "dep", true)).Put("cols", Arr(((V)("#a8844e")), ((V)("#e2c896")), ((V)("#fff6e2")))).Put("lc", ((V)("#9c7a48"))).Put("lw", ((V)(0.55))).V, KG_3651, KL_3652);
PE_3656 = InvokeC(Array_from(NewObj(1).Put("length", ((V)(26D))).V, FnTup((V _arrowThis3763, int _argc3755, V __3761, V i_3762, V _a3759, V _a3760, V[] _rest3756) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_3762) * 4.1))))) * TAU_9))), ((V)((31D + (ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_3762) * 2.3))))) * 22D)))));
}, 2, "", true)), "concat", ref _ic[1058], InvokeC(InvokeC(Array_from(NewObj(1).Put("length", ((V)(30D))).V, FnTup((V _arrowThis3754, int _argc3746, V __3752, V i_3753, V _a3750, V _a3751, V[] _rest3747) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_3753) * 3.7) + 9D))))) * TAU_9))), ((V)((58D + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_3753) * 1.9) + 4D))))) * 29D)))));
}, 2, "", true)), "filter", ref _ic[1056], Fn((V _arrowThis3745, int _argc3734, V _a3736, V _a3737, V _a3738, V _a3739, V[] _rest3735) => {
V f_3742 = default;
V y_3744 = default;
{ V _t3740 = ListOf(_a3736);
{ V _t3741 = GetIdx(_t3740, 0D);
f_3742 = _t3741; }
{ V _t3743 = GetIdx(_t3740, 1D);
y_3744 = _t3743; }
}
return (!((LtN(y_3744, 84D) && (System.Math.Abs(FdLibm.Atan2(FdLibm.Sin(ToNum(f_3742)), FdLibm.Cos(ToNum(f_3742)))) < 0.75))) ? V.True : V.False);
}, 1, "", true)), "slice", ref _ic[1057], ((V)(0D)), ((V)(14D))));
LC_3657 = 0D;
limb_3658 = Fn((V _arrowThis3777, int _argc3764, V q_3770, V kind_3771, V c_3772, V ax_3773, V[] _rest3765) => {
V ar_3778 = default;
double N_3779 = 0;
double H_3780 = 0;
double ph_3781 = 0;
double th0_3782 = 0;
double th1_3783 = 0;
double NS_3784 = 0;
double BE_3785 = 0;
V S3_3786 = default;
V P2_3787 = default;
V NV_3788 = default;
V BR_3789 = default;
V TH_3790 = default;
JsStrBuf dL_3791 = null;
JsStrBuf dD_3792 = null;
JsStrBuf dG_3793 = null;
V E_3774 = default;
V R_3775 = default;
V glob_3776 = default;
E_3774 = (_argc3764 > 4 ? _rest3765[0] : V.Undef);
R_3775 = (_argc3764 > 5 ? _rest3765[1] : V.Undef);
glob_3776 = (_argc3764 > 6 ? _rest3765[2] : V.Undef);
ar_3778 = (SEqS(kind_3771, "arm") ? V.True : V.False);
if (!(Truthy(GetC(q_3770, "dec", ref _ic[1059])))) {
V u_3794 = default;
V gr_3795 = default;
V fd_3796 = default;
u_3794 = ((V)(JsStrBuf.Begin().S("kl").N(LC_3657++).V(GetC(S_3636, "u", ref _ic[1060])).End()));
gr_3795 = Fn((V _arrowThis3806, int _argc3797, V n_3803, V col_3804, V st_3805, V _a3802, V[] _rest3798) => {
V g_3807 = default;
g_3807 = Call(el_14, V.Undef, ((V)("linearGradient")), NewObj(6).Put("id", Add(n_3803, u_3794)).Put("gradientUnits", ((V)("userSpaceOnUse"))).Put("x1", ((V)(0D))).Put("y1", ((V)(0D))).Put("x2", ((V)(0D))).Put("y2", ((V)(1D))).V, GetC(S_3636, "df", ref _ic[1061]));
InvokeC(st_3805, "forEach", ref _ic[1062], Fn((V _arrowThis3819, int _argc3808, V _a3810, V _a3811, V _a3812, V _a3813, V[] _rest3809) => {
V o_3816 = default;
V op_3818 = default;
{ V _t3814 = ListOf(_a3810);
{ V _t3815 = GetIdx(_t3814, 0D);
o_3816 = _t3815; }
{ V _t3817 = GetIdx(_t3814, 1D);
op_3818 = _t3817; }
}
return Call(el_14, V.Undef, ((V)("stop")), NewObj(3).Put("offset", o_3816).Put("stop-color", col_3804).Put("stop-opacity", op_3818).V, g_3807);
}, 1, "", true));
return g_3807;
return default;
}, 3, "", true);
fd_3796 = (Truthy(ar_3778) ? Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(0.45)), ((V)(0.85))), Arr(((V)(0.92)), ((V)(0D)))) : Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))));
Set(q_3770, "dGr", Arr(Call(gr_3795, V.Undef, ((V)("d")), ((V)("#8a6436")), fd_3796), Call(gr_3795, V.Undef, ((V)("l")), ((V)("#fffaf0")), fd_3796), Call(gr_3795, V.Undef, ((V)("g")), ((V)("#a68552")), fd_3796)));
Set(q_3770, "dec", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, GetC(GetC(q_3770, "e", ref _ic[1063]), "parentNode", ref _ic[1064]), GetC(GetC(q_3770, "e", ref _ic[1065]), "nextSibling", ref _ic[1066])));
Set(q_3770, "dD", Call(el_14, V.Undef, ((V)("path")), NewObj(2).Put("fill", ((V)(JsStrBuf.Begin().S("url(#d").V(u_3794).S(")").End()))).Put("opacity", ((V)(0.2))).V, GetC(q_3770, "dec", ref _ic[1067])));
Set(q_3770, "dL", Call(el_14, V.Undef, ((V)("path")), NewObj(2).Put("fill", ((V)(JsStrBuf.Begin().S("url(#l").V(u_3794).S(")").End()))).Put("opacity", ((V)(0.45))).V, GetC(q_3770, "dec", ref _ic[1068])));
Set(q_3770, "dG", Call(el_14, V.Undef, ((V)("path")), NewObj(6).Put("fill", ((V)("none"))).Put("stroke", ((V)(JsStrBuf.Begin().S("url(#g").V(u_3794).S(")").End()))).Put("stroke-width", ((V)(0.42))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).Put("opacity", ((V)(0.7))).V, GetC(q_3770, "dec", ref _ic[1069])));
}
N_3779 = (Truthy(ar_3778) ? 8D : 10D);
H_3780 = (System.Math.PI / N_3779);
ph_3781 = (Truthy(ar_3778) ? 0D : H_3780);
th0_3782 = (Truthy(ar_3778) ? 0.04 : 0.14);
th1_3783 = (Truthy(ar_3778) ? 0.84 : 0.9);
NS_3784 = 8D;
BE_3785 = 0.38;
{
Tup r0_3820 = default;
Tup t0_3821 = default;
r0_3820 = CallT(glob_3776, V.Undef, ((V)((ToNum(GetIdx(c_3772, 0D)) - ToNum(GetIdx(GetIdx(ax_3773, 1D), 0D))))), ((V)((ToNum(GetIdx(c_3772, 1D)) - ToNum(GetIdx(GetIdx(ax_3773, 1D), 1D))))));
t0_3821 = CallT(glob_3776, V.Undef, Add(GetIdx(c_3772, 0D), GetIdx(GetIdx(ax_3773, 1D), 0D)), Add(GetIdx(c_3772, 1D), GetIdx(GetIdx(ax_3773, 1D), 1D)));
InvokeC(GetC(q_3770, "dGr", ref _ic[1070]), "forEach", ref _ic[1071], Fn((V _arrowThis3829, int _argc3822, V g_3828, V _a3825, V _a3826, V _a3827, V[] _rest3823) => {
Call(SA_31, V.Undef, g_3828, ((V)("x1")), ((V)(H100(ToNum(r0_3820.Get(0))))));
Call(SA_31, V.Undef, g_3828, ((V)("y1")), ((V)(H100(ToNum(r0_3820.Get(1))))));
Call(SA_31, V.Undef, g_3828, ((V)("x2")), ((V)(H100(ToNum(t0_3821.Get(0))))));
Call(SA_31, V.Undef, g_3828, ((V)("y2")), ((V)(H100(ToNum(t0_3821.Get(1))))));
return default;
}, 1, "", true));
}
S3_3786 = FnTup((V _arrowThis3838, int _argc3830, V th_3836, V f_3837, V _a3834, V _a3835, V[] _rest3831) => {
return new Tup(((V)((FdLibm.Sin(ToNum(th_3836)) * FdLibm.Sin(ToNum(f_3837))))), ((V)((-FdLibm.Cos(ToNum(th_3836))))), ((V)((FdLibm.Sin(ToNum(th_3836)) * FdLibm.Cos(ToNum(f_3837))))));
}, 2, "", true);
P2_3787 = Fn((V _arrowThis3846, int _argc3839, V s_3845, V _a3842, V _a3843, V _a3844, V[] _rest3840) => {
return Call(glob_3776, V.Undef, Add(Add(Add(GetIdx(c_3772, 0D), ((V)((ToNum(GetIdx(s_3845, 0D)) * ToNum(GetIdx(GetIdx(ax_3773, 0D), 0D)))))), ((V)((ToNum(GetIdx(s_3845, 1D)) * ToNum(GetIdx(GetIdx(ax_3773, 1D), 0D)))))), ((V)((ToNum(GetIdx(s_3845, 2D)) * ToNum(GetIdx(GetIdx(ax_3773, 2D), 0D)))))), Add(Add(Add(GetIdx(c_3772, 1D), ((V)((ToNum(GetIdx(s_3845, 0D)) * ToNum(GetIdx(GetIdx(ax_3773, 0D), 1D)))))), ((V)((ToNum(GetIdx(s_3845, 1D)) * ToNum(GetIdx(GetIdx(ax_3773, 1D), 1D)))))), ((V)((ToNum(GetIdx(s_3845, 2D)) * ToNum(GetIdx(GetIdx(ax_3773, 2D), 1D)))))));
}, 1, "", true);
NV_3788 = FnTup((V _arrowThis3854, int _argc3847, V s_3853, V _a3850, V _a3851, V _a3852, V[] _rest3848) => {
V n_3855 = default;
V l_3856 = default;
n_3855 = Arr(((V)(0D)), ((V)(0D)), ((V)(0D)));
{
double i_3857 = 0;
i_3857 = 0D;
while (true) {
if (!((i_3857 < 3D))) break;
double k_3859 = 0;
k_3859 = (ToNum(GetIdx(s_3853, i_3857)) / ToNum(GetIdx(R_3775, i_3857)));
{
double j_3860 = 0;
j_3860 = 0D;
while (true) {
if (!((j_3860 < 3D))) break;
OpSetK(n_3855, ((V)(j_3860)), 0, ((V)((k_3859 * ToNum(GetIdx(GetIdx(E_3774, i_3857), j_3860))))));
j_3860++;
}
}
i_3857++;
}
}
l_3856 = (((V)(Hypot(ToNum(GetIdx(n_3855, 0D)), ToNum(GetIdx(n_3855, 1D)), ToNum(GetIdx(n_3855, 2D))))) is var _t3862 && Truthy(_t3862) ? _t3862 : ((V)(1D)));
return new Tup(((V)((ToNum(GetIdx(n_3855, 0D)) / ToNum(l_3856)))), ((V)((ToNum(GetIdx(n_3855, 1D)) / ToNum(l_3856)))), ((V)((ToNum(GetIdx(n_3855, 2D)) / ToNum(l_3856)))));
return default;
}, 1, "", true);
BR_3789 = Fn((V _arrowThis3870, int _argc3863, V n_3869, V _a3866, V _a3867, V _a3868, V[] _rest3864) => {
return ((V)((((ToNum(GetIdx(n_3869, 0D)) * ToNum(GetIdx(LV_27, 0D))) + (ToNum(GetIdx(n_3869, 1D)) * ToNum(GetIdx(LV_27, 1D)))) + (ToNum(GetIdx(n_3869, 2D)) * ToNum(GetIdx(LV_27, 2D))))));
}, 1, "", true);
TH_3790 = Array_from(NewObj(1).Put("length", ((V)((NS_3784 + 1D)))).V, Fn((V _arrowThis3879, int _argc3871, V __3877, V i_3878, V _a3875, V _a3876, V[] _rest3872) => {
return ((V)((System.Math.PI * (th0_3782 + (((th1_3783 - th0_3782) * ToNum(i_3878)) / NS_3784)))));
}, 2, "", true));
dL_3791 = JsStrBuf.Local("");
dD_3792 = JsStrBuf.Local("");
dG_3793 = JsStrBuf.Local("");
{
double k_3880 = 0;
k_3880 = 0D;
while (true) {
if (!((k_3880 < N_3779))) break;
double fg_3882 = 0;
V G3_3883 = default;
fg_3882 = (ph_3781 + ((k_3880 * 2D) * H_3780));
G3_3883 = InvokeC(TH_3790, "map", ref _ic[1072], FnTup((V _arrowThis3891, int _argc3884, V th_3890, V _a3887, V _a3888, V _a3889, V[] _rest3885) => {
return CallT(S3_3786, V.Undef, th_3890, ((V)(fg_3882)));
}, 1, "", true));
dG_3793.V(Call(runs_21, V.Undef, InvokeC(G3_3883, "map", ref _ic[1073], P2_3787), InvokeC(G3_3883, "map", ref _ic[1074], Fn((V _arrowThis3899, int _argc3892, V s_3898, V _a3895, V _a3896, V _a3897, V[] _rest3893) => {
return (GtN(CallT(NV_3788, V.Undef, s_3898).Get(2), 0.03) ? V.True : V.False);
}, 1, "", true))));
{
double side_3900 = 0;
side_3900 = 0D;
while (true) {
if (!((side_3900 < 2D))) break;
double fa_3902 = 0;
double fb_3903 = 0;
double fm_3904 = 0;
V nm_3905 = default;
double d_3906 = 0;
V pd_3907 = default;
fa_3902 = (fg_3882 + (side_3900 * H_3780));
fb_3903 = (fa_3902 + H_3780);
fm_3904 = (fa_3902 + (H_3780 / 2D));
nm_3905 = Call(NV_3788, V.Undef, Call(S3_3786, V.Undef, ((V)((System.Math.PI / 2D))), ((V)(fm_3904))));
if (LtN(GetIdx(nm_3905, 2D), 0.05)) {
goto _cont3901;
}
d_3906 = (ToNum(Call(BR_3789, V.Undef, Call(NV_3788, V.Undef, Call(S3_3786, V.Undef, ((V)((System.Math.PI / 2D))), ((V)((fm_3904 + (NumTruthy(side_3900) ? BE_3785 : (-BE_3785))))))))) - ToNum(Call(BR_3789, V.Undef, nm_3905)));
if ((System.Math.Abs(d_3906) < 0.03)) {
goto _cont3901;
}
pd_3907 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(InvokeC(TH_3790, "map", ref _ic[1078], Fn((V _arrowThis3923, int _argc3916, V th_3922, V _a3919, V _a3920, V _a3921, V[] _rest3917) => {
return Call(P2_3787, V.Undef, Call(S3_3786, V.Undef, th_3922, ((V)(fa_3902))));
}, 1, "", true)), "concat", ref _ic[1079], InvokeC(InvokeC(InvokeC(TH_3790, "slice", ref _ic[1075]), "reverse", ref _ic[1076]), "map", ref _ic[1077], Fn((V _arrowThis3915, int _argc3908, V th_3914, V _a3911, V _a3912, V _a3913, V[] _rest3909) => {
return Call(P2_3787, V.Undef, Call(S3_3786, V.Undef, th_3914, ((V)(fb_3903))));
}, 1, "", true))), "map", ref _ic[1080], pt_15), "join", ref _ic[1081], ((V)("L")))).S("Z").End()));
if ((d_3906 > 0D)) {
dL_3791.V(pd_3907);
} else {
dD_3792.V(pd_3907);
}
_cont3901: ;
side_3900++;
}
}
k_3880++;
}
}
Call(SA_31, V.Undef, GetC(q_3770, "dL", ref _ic[1082]), ((V)("d")), (((V)(dL_3791.Str)) is var _t3924 && Truthy(_t3924) ? _t3924 : ((V)("M0 0"))));
Call(SA_31, V.Undef, GetC(q_3770, "dD", ref _ic[1083]), ((V)("d")), (((V)(dD_3792.Str)) is var _t3925 && Truthy(_t3925) ? _t3925 : ((V)("M0 0"))));
Call(SA_31, V.Undef, GetC(q_3770, "dG", ref _ic[1084]), ((V)("d")), (((V)(dG_3793.Str)) is var _t3926 && Truthy(_t3926) ? _t3926 : ((V)("M0 0"))));
return default;
}, 7, "", true);
return NewObj(16).Put("O", O_3638).Put("rT", rT_3639).Put("KN", KN_3640).Put("tw", tw_3645).Put("xw", xw_3646).Put("dep", dep_3647).Put("knob", knob_3650).Put("cone", cone_3654).Put("kp", kp_3655).Put("pep", pep_3653).Put("PE", PE_3656).Put("limb", limb_3658).Put("rx", ((V)(37D))).Put("ya", ((V)(44D))).Put("yb", ((V)(88D))).Put("zE", Fn((V _arrowThis3935, int _argc3927, V dx_3933, V dy_3934, V _a3931, V _a3932, V[] _rest3928) => {
V r_3936 = default;
r_3936 = Call(rT_3639, V.Undef, Add(GetC(S_3636, "HY", ref _ic[1085]), dy_3934));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_3936) * ToNum(r_3936)) - (ToNum(dx_3933) * ToNum(dx_3933))))) + 0.3)));
return default;
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self3937, int _argc3938, V B_3944, V D_3945, V _a3942, V _a3943, V[] _rest3939) => {
V P3_3946 = default;
V Z3_3947 = default;
V set_3948 = default;
V rT_3949 = default;
V kt_3950 = default;
V kq_3951 = default;
V hp_3952 = default;
V TW_3953 = default;
double sw_3954 = 0;
V KP_3955 = default;
V KZ_3956 = default;
V kh_3957 = default;
if (_self3937.IsNullish) _self3937 = GlobalV;
{ V _t3958 = D_3945;
if (_t3958.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3958));
{ V _t3959 = Get(_t3958, "P3");
P3_3946 = _t3959; }
{ V _t3960 = Get(_t3958, "Z3");
Z3_3947 = _t3960; }
{ V _t3961 = Get(_t3958, "set");
set_3948 = _t3961; } }
rT_3949 = GetC(B_3944, "rT", ref _ic[1086]);
kt_3950 = Call(clamp_12, V.Undef, InvokeC(D_3945, "bv", ref _ic[1088], ((V)("kt"))), ((V)((-1.2))), ((V)(1.2)));
kq_3951 = Call(clamp_12, V.Undef, InvokeC(D_3945, "bv", ref _ic[1090], ((V)("knot"))), ((V)((-1.2))), ((V)(1.2)));
hp_3952 = Arr();
{
double i_3962 = 0;
i_3962 = 0D;
while (true) {
if (!((i_3962 <= 20D))) break;
double y_3964 = 0;
V r_3965 = default;
y_3964 = (27.6 + ((62.6 * i_3962) / 20D));
r_3965 = Call(rT_3949, V.Undef, ((V)(y_3964)));
{
double k_3966 = 0;
k_3966 = 0D;
while (true) {
if (!((k_3966 < 24D))) break;
double f_3968 = 0;
f_3968 = ((k_3966 / 24D) * TAU_9);
InvokeC(hp_3952, "push", ref _ic[1091], Call(P3_3946, V.Undef, ((V)((50D + (ToNum(r_3965) * FdLibm.Sin(f_3968))))), ((V)(y_3964)), ((V)((ToNum(r_3965) * FdLibm.Cos(f_3968))))));
k_3966++;
}
}
i_3962++;
}
}
Set(B_3944, "d", InvokeC(D_3945, "hull", ref _ic[1092], hp_3952));
TW_3953 = Fn((V _arrowThis3976, int _argc3969, V y_3975, V _a3972, V _a3973, V _a3974, V[] _rest3970) => {
return Add(InvokeC(B_3944, "tw", ref _ic[1093], y_3975), ((V)(((ToNum(kt_3950) * 0.6) * ToNum(InvokeC(B_3944, "xw", ref _ic[1094], y_3975))))));
}, 1, "", true);
Call(longDraw_33, V.Undef, D_3945, GetC(B_3944, "cone", ref _ic[1095]), P3_3946, Z3_3947, TW_3953);
Call(set_3948, V.Undef, GetC(B_3944, "pep", ref _ic[1096]), ((V)("d")), (InvokeC(InvokeC(InvokeC(GetC(B_3944, "PE", ref _ic[1099]), "filter", ref _ic[1100], Fn((V _arrowThis4002, int _argc3991, V _a3993, V _a3994, V _a3995, V _a3996, V[] _rest3992) => {
V ff_4003 = default;
V f_3999 = default;
V y_4001 = default;
{ V _t3997 = ListOf(_a3993);
{ V _t3998 = GetIdx(_t3997, 0D);
f_3999 = _t3998; }
{ V _t4000 = GetIdx(_t3997, 1D);
y_4001 = _t4000; }
}
ff_4003 = Add(f_3999, Call(TW_3953, V.Undef, y_4001));
return (GtN(Invoke(D_3945, "facing", ((V)((50D + (ToNum(Call(rT_3949, V.Undef, y_4001)) * FdLibm.Sin(ToNum(ff_4003)))))), y_4001, ((V)((ToNum(Call(rT_3949, V.Undef, y_4001)) * FdLibm.Cos(ToNum(ff_4003))))), ((V)(FdLibm.Sin(ToNum(ff_4003)))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(ff_4003))))), 0.08) ? V.True : V.False);
return default;
}, 1, "", true)), "map", ref _ic[1101], Fn((V _arrowThis3988, int _argc3977, V _a3979, V _a3980, V _a3981, V _a3982, V[] _rest3978) => {
V ff_3989 = default;
V r_3990 = default;
V f_3985 = default;
V y_3987 = default;
{ V _t3983 = ListOf(_a3979);
{ V _t3984 = GetIdx(_t3983, 0D);
f_3985 = _t3984; }
{ V _t3986 = GetIdx(_t3983, 1D);
y_3987 = _t3986; }
}
ff_3989 = Add(f_3985, Call(TW_3953, V.Undef, y_3987));
r_3990 = Add(Call(rT_3949, V.Undef, y_3987), ((V)((ToNum(InvokeC(B_3944, "dep", ref _ic[1097], y_3987)) * 0.55))));
return Call(circD_19, V.Undef, Call(P3_3946, V.Undef, ((V)((50D + (ToNum(r_3990) * FdLibm.Sin(ToNum(ff_3989)))))), y_3987, ((V)((ToNum(r_3990) * FdLibm.Cos(ToNum(ff_3989)))))), ((V)((0.5 * ToNum(GetC(D_3945, "kS", ref _ic[1098]))))));
return default;
}, 1, "", true)), "join", ref _ic[1102], ((V)(""))) is var _t4004 && Truthy(_t4004) ? _t4004 : ((V)("M0 0"))));
sw_3954 = (((FdLibm.Sin((ToNum(GetC(D_3945, "ts", ref _ic[1103])) * 1.6)) * 0.5) + (ToNum(GetC(D_3945, "ox", ref _ic[1104])) * 0.25)) + (ToNum(kq_3951) * 3.5));
KP_3955 = Fn((V _arrowThis4014, int _argc4005, V x_4011, V y_4012, V z_4013, V _a4010, V[] _rest4006) => {
double u_4015 = 0;
u_4015 = H387(((28.8 - ToNum(y_4012)) / 12D), 0D, 1D);
return Call(P3_3946, V.Undef, Add(x_4011, ((V)(((sw_3954 * u_4015) * u_4015)))), ((V)((ToNum(y_4012) - ((ToNum(GetC(D_3945, "oy", ref _ic[1105])) * 0.25) * u_4015)))), z_4013);
return default;
}, 3, "", true);
KZ_3956 = Fn((V _arrowThis4025, int _argc4016, V x_4022, V y_4023, V z_4024, V _a4021, V[] _rest4017) => {
return Call(Z3_3947, V.Undef, x_4022, y_4023, z_4024);
}, 3, "", true);
kh_3957 = Arr();
{
double i_4026 = 0;
i_4026 = 0D;
while (true) {
if (!((i_4026 <= 12D))) break;
double y_4028 = 0;
V r_4029 = default;
y_4028 = (28.8 - (((28.8 - 16.95) * i_4026) / 12D));
r_4029 = InvokeC(B_3944, "KN", ref _ic[1106], ((V)(y_4028)));
{
double k_4030 = 0;
k_4030 = 0D;
while (true) {
if (!((k_4030 < 16D))) break;
double f_4032 = 0;
f_4032 = ((k_4030 / 16D) * TAU_9);
InvokeC(kh_3957, "push", ref _ic[1107], Call(KP_3955, V.Undef, ((V)((50D + (ToNum(r_4029) * FdLibm.Sin(f_4032))))), ((V)(y_4028)), ((V)((ToNum(r_4029) * FdLibm.Cos(f_4032))))));
k_4030++;
}
}
i_4026++;
}
}
Call(set_3948, V.Undef, GetC(B_3944, "knob", ref _ic[1108]), ((V)("d")), InvokeC(D_3945, "hull", ref _ic[1109], kh_3957));
Call(pleatDraw_30, V.Undef, D_3945, GetC(B_3944, "kp", ref _ic[1110]), KP_3955, KZ_3956, ((V)(((ToNum(kt_3950) * 0.4) + (ToNum(kq_3951) * 0.5)))));
return default;
}, 2, "draw", false)).V);
Set(MODELS_44, "maki", NewObj(2).Put("setup", Fn((V _self4033, int _argc4034, V S_4040, V _a4037, V _a4038, V _a4039, V[] _rest4035) => {
double R0_4041 = 0;
double YT_4042 = 0;
double AL_4043 = 0;
double KF_4044 = 0;
V rT_4045 = default;
V ang_4046 = default;
V face_4047 = default;
V SG_4048 = default;
V TG_4049 = default;
V SS_4050 = default;
V TS_4051 = default;
V NR_4052 = default;
Tup C_4053 = default;
V SCc_4054 = default;
V SM_4055 = default;
V ringXZ_4056 = default;
V clip_4057 = default;
V bed_4058 = default;
V fr_4059 = default;
V shr_4060 = default;
V PC_4061 = default;
V GSH_4062 = default;
V GT_4063 = default;
V ses_4064 = default;
V top_4065 = default;
V tgr_4066 = default;
V tse_4067 = default;
V nori_4068 = default;
V bedE_4069 = default;
V VG_4070 = default;
V scl_4071 = default;
V LGR_4072 = default;
V limb_4073 = default;
if (_self4033.IsNullish) _self4033 = GlobalV;
R0_4041 = 29D;
YT_4042 = 38.6;
AL_4043 = FdLibm.Asin(0.44);
KF_4044 = (21.5 / 17.8);
rT_4045 = Fn((V _arrowThis4081, int _argc4074, V y_4080, V _a4077, V _a4078, V _a4079, V[] _rest4075) => {
return ((V)((GtN(y_4080, 82D) ? ((System.Math.Sqrt(Max(0D, (36D - ((ToNum(y_4080) - 82D) * (ToNum(y_4080) - 82D))))) + R0_4041) - 6D) : R0_4041)));
}, 1, "", true);
InvokeC(S_4040, "hide", ref _ic[1113], Fn((V _arrowThis4089, int _argc4082, V q_4088, V _a4085, V _a4086, V _a4087, V[] _rest4083) => {
return (GetC(q_4088, "inBody", ref _ic[1111]) is var _t4090 && !Truthy(_t4090) ? _t4090 : InvokeC(S_4040, "dk", ref _ic[1112], q_4088));
}, 1, "", true));
ang_4046 = Fn((V _arrowThis4098, int _argc4091, V f_4097, V _a4094, V _a4095, V _a4096, V[] _rest4092) => {
return ((V)(FdLibm.Atan2(FdLibm.Sin(ToNum(f_4097)), FdLibm.Cos(ToNum(f_4097)))));
}, 1, "", true);
face_4047 = Fn((V _arrowThis4107, int _argc4099, V f_4105, V y_4106, V _a4103, V _a4104, V[] _rest4100) => {
return ((((System.Math.Abs(H4108(ToNum(f_4105))) < 0.6) && GtN(y_4106, 52D)) && LtN(y_4106, 75D)) ? V.True : V.False);
}, 2, "", true);
SG_4048 = InvokeC(Array_from(NewObj(1).Put("length", ((V)(300D))).V, FnTup((V _arrowThis4125, int _argc4117, V __4123, V i_4124, V _a4121, V _a4122, V[] _rest4118) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4124) * 2.31) + 1D))))) * TAU_9))), ((V)(((YT_4042 + 2D) + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4124) * 1.73) + 2D))))) * (84D - YT_4042))))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4124) * 3.1) + 5D))))) * System.Math.PI))));
}, 2, "", true)), "filter", ref _ic[1114], Fn((V _arrowThis4116, int _argc4109, V g_4115, V _a4112, V _a4113, V _a4114, V[] _rest4110) => {
return (!(Truthy(Call(face_4047, V.Undef, GetIdx(g_4115, 0D), GetIdx(g_4115, 1D)))) ? V.True : V.False);
}, 1, "", true));
TG_4049 = Array_from(NewObj(1).Put("length", ((V)(52D))).V, FnTup((V _arrowThis4134, int _argc4126, V __4132, V i_4133, V _a4130, V _a4131, V[] _rest4127) => {
return new Tup(((V)((24.3 + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4133) * 1.37) + 7D))))) * 4.2)))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4133) * 2.9) + 3D))))) * TAU_9))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4133) * 4.3) + 1D))))) * System.Math.PI))));
}, 2, "", true));
SS_4050 = InvokeC(Array_from(NewObj(1).Put("length", ((V)(34D))).V, FnTup((V _arrowThis4151, int _argc4143, V __4149, V i_4150, V _a4147, V _a4148, V[] _rest4144) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4150) * 5.1) + 11D))))) * TAU_9))), ((V)(((YT_4042 + 4D) + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4150) * 2.2) + 9D))))) * (80D - YT_4042))))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4150) * 1.9) + 4D))))) * System.Math.PI))));
}, 2, "", true)), "filter", ref _ic[1115], Fn((V _arrowThis4142, int _argc4135, V g_4141, V _a4138, V _a4139, V _a4140, V[] _rest4136) => {
return (!(Truthy(Call(face_4047, V.Undef, GetIdx(g_4141, 0D), GetIdx(g_4141, 1D)))) ? V.True : V.False);
}, 1, "", true));
TS_4051 = Array_from(NewObj(1).Put("length", ((V)(10D))).V, FnTup((V _arrowThis4160, int _argc4152, V __4158, V i_4159, V _a4156, V _a4157, V[] _rest4153) => {
return new Tup(((V)((24.5 + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4159) * 3.3) + 2D))))) * 3.8)))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4159) * 1.1) + 8D))))) * TAU_9))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4159) * 2.7) + 6D))))) * System.Math.PI))));
}, 2, "", true));
NR_4052 = Fn((V _arrowThis4168, int _argc4161, V f_4167, V _a4164, V _a4165, V _a4166, V[] _rest4162) => {
return ((V)((KF_4044 * ((17.8 + (0.8 * FdLibm.Sin(((3D * ToNum(f_4167)) + 1.1)))) + (0.45 * FdLibm.Sin(((5D * ToNum(f_4167)) + 0.3)))))));
}, 1, "", true);
C_4053 = new Tup(((V)(50.5)), ((V)((-1.2))));
SCc_4054 = Fn((V _arrowThis4178, int _argc4169, V a_4175, V b_4176, V c_4177, V _a4174, V[] _rest4170) => {
return ((V)((((KF_4044 * ((ToNum(c_4177) - (ToNum(a_4175) * ToNum(C_4053.Get(0)))) - (ToNum(b_4176) * ToNum(C_4053.Get(1))))) + (ToNum(a_4175) * ToNum(C_4053.Get(0)))) + (ToNum(b_4176) * ToNum(C_4053.Get(1))))));
}, 3, "", true);
SM_4055 = FnTup((V _arrowThis4187, int _argc4179, V x_4185, V z_4186, V _a4183, V _a4184, V[] _rest4180) => {
return new Tup(Add(C_4053.Get(0), ((V)(((ToNum(x_4185) - ToNum(C_4053.Get(0))) * KF_4044)))), Add(C_4053.Get(1), ((V)(((ToNum(z_4186) - ToNum(C_4053.Get(1))) * KF_4044)))));
}, 2, "", true);
ringXZ_4056 = Fn((V _arrowThis4196, int _argc4188, V rf_4194, V n_4195, V _a4192, V _a4193, V[] _rest4189) => {
return Array_from(NewObj(1).Put("length", n_4195).V, FnTup((V _arrowThis4205, int _argc4197, V __4203, V k_4204, V _a4201, V _a4202, V[] _rest4198) => {
double f_4206 = 0;
f_4206 = ((ToNum(k_4204) / ToNum(n_4195)) * TAU_9);
return new Tup(Add(C_4053.Get(0), ((V)((ToNum(Call(rf_4194, V.Undef, ((V)(f_4206)))) * FdLibm.Sin(f_4206))))), Add(C_4053.Get(1), ((V)((ToNum(Call(rf_4194, V.Undef, ((V)(f_4206)))) * FdLibm.Cos(f_4206))))));
return default;
}, 2, "", true));
}, 2, "", true);
clip_4057 = Fn((V _arrowThis4217, int _argc4207, V Q_4213, V a_4214, V b_4215, V c_4216, V[] _rest4208) => {
V o_4218 = default;
o_4218 = Arr();
{
double i_4219 = 0;
i_4219 = 0D;
while (true) {
if (!(Lt(((V)(i_4219)), GetC(Q_4213, "length", ref _ic[1116])))) break;
V p_4221 = default;
V q_4222 = default;
double s1_4223 = 0;
double s2_4224 = 0;
p_4221 = GetIdx(Q_4213, i_4219);
q_4222 = GetIdx(Q_4213, ((i_4219 + 1D) % ToNum(GetC(Q_4213, "length", ref _ic[1117]))));
s1_4223 = (((ToNum(a_4214) * ToNum(GetIdx(p_4221, 0D))) + (ToNum(b_4215) * ToNum(GetIdx(p_4221, 1D)))) - ToNum(c_4216));
s2_4224 = (((ToNum(a_4214) * ToNum(GetIdx(q_4222, 0D))) + (ToNum(b_4215) * ToNum(GetIdx(q_4222, 1D)))) - ToNum(c_4216));
if ((s1_4223 <= 0D)) {
InvokeC(o_4218, "push", ref _ic[1118], p_4221);
}
if (((s1_4223 * s2_4224) < 0D)) {
double t_4225 = 0;
t_4225 = (s1_4223 / (s1_4223 - s2_4224));
InvokeC(o_4218, "push", ref _ic[1119], Arr(Add(GetIdx(p_4221, 0D), ((V)(((ToNum(GetIdx(q_4222, 0D)) - ToNum(GetIdx(p_4221, 0D))) * t_4225)))), Add(GetIdx(p_4221, 1D), ((V)(((ToNum(GetIdx(q_4222, 1D)) - ToNum(GetIdx(p_4221, 1D))) * t_4225))))));
}
i_4219++;
}
}
return o_4218;
return default;
}, 4, "", true);
bed_4058 = Call(ringXZ_4056, V.Undef, Fn((V _arrowThis4233, int _argc4226, V f_4232, V _a4229, V _a4230, V _a4231, V[] _rest4227) => {
return ((V)((ToNum(Call(NR_4052, V.Undef, f_4232)) - 0.7)));
}, 1, "", true), ((V)(64D)));
fr_4059 = Call(clip_4057, V.Undef, bed_4058, ((V)((-0.08))), ((V)((-1D))), Call(SCc_4054, V.Undef, ((V)((-0.08))), ((V)((-1D))), ((V)((-(3.8 + 4D))))));
shr_4060 = Fn((V _arrowThis4242, int _argc4234, V Q_4240, V k_4241, V _a4238, V _a4239, V[] _rest4235) => {
double cx_4243 = 0;
double cz_4244 = 0;
cx_4243 = (ToNum(InvokeC(Q_4240, "reduce", ref _ic[1120], Fn((V _arrowThis4253, int _argc4245, V s_4251, V p_4252, V _a4249, V _a4250, V[] _rest4246) => {
return Add(s_4251, GetIdx(p_4252, 0D));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(Q_4240, "length", ref _ic[1121])));
cz_4244 = (ToNum(InvokeC(Q_4240, "reduce", ref _ic[1122], Fn((V _arrowThis4262, int _argc4254, V s_4260, V p_4261, V _a4258, V _a4259, V[] _rest4255) => {
return Add(s_4260, GetIdx(p_4261, 1D));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(Q_4240, "length", ref _ic[1123])));
return InvokeC(Q_4240, "map", ref _ic[1124], FnTup((V _arrowThis4270, int _argc4263, V p_4269, V _a4266, V _a4267, V _a4268, V[] _rest4264) => {
return new Tup(((V)((cx_4243 + ((ToNum(GetIdx(p_4269, 0D)) - cx_4243) * ToNum(k_4241))))), ((V)((cz_4244 + ((ToNum(GetIdx(p_4269, 1D)) - cz_4244) * ToNum(k_4241))))));
}, 1, "", true));
return default;
}, 2, "", true);
PC_4061 = Arr(NewObj(5).Put("n", ((V)("s"))).Put("Q", Call(clip_4057, V.Undef, bed_4058, ((V)(0.08)), ((V)(1D)), Call(SCc_4054, V.Undef, ((V)(0.08)), ((V)(1D)), ((V)((2.6 + 4D)))))).Put("h", ((V)(2.2))).Put("sd", ((V)("#d9542a"))).Put("top", InvokeC(S_4040, "rgrad", ref _ic[1125], ((V)("mks")), Arr(Arr(((V)(0D)), ((V)("#ffb894"))), Arr(((V)(0.6)), ((V)("#ff7c4a"))), Arr(((V)(1D)), ((V)("#e65a2c")))))).V, NewObj(8).Put("n", ((V)("a"))).Put("Q", Call(clip_4057, V.Undef, fr_4059, ((V)(1D)), ((V)((-0.3))), Call(SCc_4054, V.Undef, ((V)(1D)), ((V)((-0.3))), ((V)((54.8 - 2.7)))))).Put("h", ((V)(1.7))).Put("sd", ((V)("#5e8e30"))).Put("top", InvokeC(S_4040, "rgrad", ref _ic[1126], ((V)("mka")), Arr(Arr(((V)(0D)), ((V)("#f8f4ba"))), Arr(((V)(0.6)), ((V)("#e6e690"))), Arr(((V)(1D)), ((V)("#b4c862")))))).Put("in", ((V)("#eef0b0"))).Put("ik", ((V)(0.55))).Put("io", ((V)(0.8))).V, NewObj(8).Put("n", ((V)("k"))).Put("Q", Call(clip_4057, V.Undef, fr_4059, ((V)((-1D))), ((V)(0.3)), Call(SCc_4054, V.Undef, ((V)((-1D))), ((V)(0.3)), ((V)((-(56.2 - 2.7))))))).Put("h", ((V)(1.4))).Put("sd", ((V)("#2e6a22"))).Put("top", InvokeC(S_4040, "rgrad", ref _ic[1127], ((V)("mkk")), Arr(Arr(((V)(0D)), ((V)("#b6ea80"))), Arr(((V)(0.6)), ((V)("#86cc52"))), Arr(((V)(1D)), ((V)("#4f9a2e")))))).Put("in", ((V)("#e2f6c0"))).Put("ik", ((V)(0.5))).Put("io", ((V)(0.85))).V);
GSH_4062 = InvokeC(S_4040, "path", ref _ic[1128], NewObj(2).Put("fill", ((V)("#d6ccb7"))).Put("opacity", ((V)(0.75))).V);
GT_4063 = Arr(InvokeC(S_4040, "path", ref _ic[1129], NewObj(3).Put("fill", ((V)("#ffffff"))).Put("stroke", ((V)("#cfc5b0"))).Put("stroke-width", ((V)(0.26))).V), InvokeC(S_4040, "path", ref _ic[1130], NewObj(3).Put("fill", ((V)("#fbf9f4"))).Put("stroke", ((V)("#cfc5b0"))).Put("stroke-width", ((V)(0.26))).V), InvokeC(S_4040, "path", ref _ic[1131], NewObj(3).Put("fill", ((V)("#efeae0"))).Put("stroke", ((V)("#c4b9a2"))).Put("stroke-width", ((V)(0.26))).V));
ses_4064 = InvokeC(S_4040, "path", ref _ic[1132], NewObj(3).Put("fill", ((V)("#e6c682"))).Put("stroke", ((V)("#b48a42"))).Put("stroke-width", ((V)(0.24))).V);
top_4065 = InvokeC(S_4040, "path", ref _ic[1134], NewObj(1).Put("fill", InvokeC(S_4040, "rgrad", ref _ic[1133], ((V)("mkt")), Arr(Arr(((V)(0D)), ((V)("#fdfbf7"))), Arr(((V)(0.6)), ((V)("#f3efe6"))), Arr(((V)(1D)), ((V)("#ddd5c4")))), NewObj(3).Put("cx", ((V)("45%"))).Put("cy", ((V)("40%"))).Put("r", ((V)("65%"))).V)).V);
tgr_4066 = InvokeC(S_4040, "path", ref _ic[1135], NewObj(3).Put("fill", ((V)("#ffffff"))).Put("stroke", ((V)("#cfc5b0"))).Put("stroke-width", ((V)(0.26))).V);
tse_4067 = InvokeC(S_4040, "path", ref _ic[1136], NewObj(3).Put("fill", ((V)("#e6c682"))).Put("stroke", ((V)("#b48a42"))).Put("stroke-width", ((V)(0.22))).V);
nori_4068 = InvokeC(S_4040, "path", ref _ic[1137], NewObj(1).Put("fill", ((V)("#1f3326"))).V);
bedE_4069 = InvokeC(S_4040, "path", ref _ic[1138], NewObj(1).Put("fill", ((V)("#f1ece0"))).V);
VG_4070 = InvokeC(S_4040, "g", ref _ic[1139]);
scl_4071 = InvokeC(S_4040, "clip", ref _ic[1140], ((V)("mksc")));
InvokeC(PC_4061, "forEach", ref _ic[1150], Fn((V _arrowThis4279, int _argc4271, V p_4277, V i_4278, V _a4275, V _a4276, V[] _rest4272) => {
Set(p_4277, "id", ((V)(JsStrBuf.Begin().S("v").V(i_4278).End())));
Set(p_4277, "sdE", Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", GetC(p_4277, "sd", ref _ic[1141])).V, VG_4070));
Set(p_4277, "e", Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", GetC(p_4277, "top", ref _ic[1142])).V, VG_4070));
Set(p_4277, "ex", (SEqS(GetC(p_4277, "n", ref _ic[1146]), "s") ? Call(Fn((V _arrowThis4286, int _argc4280, V _a4282, V _a4283, V _a4284, V _a4285, V[] _rest4281) => {
V g_4287 = default;
g_4287 = Call(el_14, V.Undef, ((V)("g")), NewObj(1).Put("clip-path", GetC(scl_4071, "url", ref _ic[1143])).V, VG_4070);
Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffe6d6"))).Put("stroke-width", ((V)(2.1))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.6))).V, g_4287);
return g_4287;
return default;
}, 0, "", true), V.Undef) : Call(el_14, V.Undef, ((V)("path")), NewObj(2).Put("fill", GetC(p_4277, "in", ref _ic[1144])).Put("opacity", GetC(p_4277, "io", ref _ic[1145])).V, VG_4070)));
Set(p_4277, "QI", (Truthy(GetC(p_4277, "ik", ref _ic[1149])) ? Call(shr_4060, V.Undef, GetC(p_4277, "Q", ref _ic[1147]), GetC(p_4277, "ik", ref _ic[1148])) : V.Null));
return default;
}, 2, "", true));
LGR_4072 = Array_from(NewObj(1).Put("length", ((V)(9D))).V, FnTup((V _arrowThis4296, int _argc4288, V __4294, V i_4295, V _a4292, V _a4293, V[] _rest4289) => {
return new Tup(((V)((0.22 + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4295) * 2.7) + 1D))))) * 0.62)))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4295) * 1.9) + 3D))))) * TAU_9))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4295) * 3.3) + 2D))))) * System.Math.PI))));
}, 2, "", true));
limb_4073 = Fn((V _arrowThis4310, int _argc4297, V q_4303, V kind_4304, V c_4305, V ax_4306, V[] _rest4298) => {
V S3_4311 = default;
V P2_4312 = default;
V NZ_4313 = default;
double RA_4314 = 0;
JsStrBuf dg_4315 = null;
JsStrBuf ds_4316 = null;
V E_4307 = default;
V R_4308 = default;
V glob_4309 = default;
E_4307 = (_argc4297 > 4 ? _rest4298[0] : V.Undef);
R_4308 = (_argc4297 > 5 ? _rest4298[1] : V.Undef);
glob_4309 = (_argc4297 > 6 ? _rest4298[2] : V.Undef);
if (!(Truthy(GetC(q_4303, "dec", ref _ic[1151])))) {
Set(q_4303, "dec", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, GetC(GetC(q_4303, "e", ref _ic[1152]), "parentNode", ref _ic[1153]), GetC(GetC(q_4303, "e", ref _ic[1154]), "nextSibling", ref _ic[1155])));
Set(q_4303, "dG", Call(el_14, V.Undef, ((V)("path")), NewObj(3).Put("fill", ((V)("#ffffff"))).Put("stroke", ((V)("#cfc5b0"))).Put("stroke-width", ((V)(0.24))).V, GetC(q_4303, "dec", ref _ic[1156])));
Set(q_4303, "dS", Call(el_14, V.Undef, ((V)("path")), NewObj(3).Put("fill", ((V)("#e6c682"))).Put("stroke", ((V)("#b48a42"))).Put("stroke-width", ((V)(0.22))).V, GetC(q_4303, "dec", ref _ic[1157])));
}
S3_4311 = FnTup((V _arrowThis4325, int _argc4317, V th_4323, V f_4324, V _a4321, V _a4322, V[] _rest4318) => {
return new Tup(((V)((FdLibm.Sin(ToNum(th_4323)) * FdLibm.Sin(ToNum(f_4324))))), ((V)((-FdLibm.Cos(ToNum(th_4323))))), ((V)((FdLibm.Sin(ToNum(th_4323)) * FdLibm.Cos(ToNum(f_4324))))));
}, 2, "", true);
P2_4312 = Fn((V _arrowThis4333, int _argc4326, V s_4332, V _a4329, V _a4330, V _a4331, V[] _rest4327) => {
return Call(glob_4309, V.Undef, Add(Add(Add(GetIdx(c_4305, 0D), ((V)((ToNum(GetIdx(s_4332, 0D)) * ToNum(GetIdx(GetIdx(ax_4306, 0D), 0D)))))), ((V)((ToNum(GetIdx(s_4332, 1D)) * ToNum(GetIdx(GetIdx(ax_4306, 1D), 0D)))))), ((V)((ToNum(GetIdx(s_4332, 2D)) * ToNum(GetIdx(GetIdx(ax_4306, 2D), 0D)))))), Add(Add(Add(GetIdx(c_4305, 1D), ((V)((ToNum(GetIdx(s_4332, 0D)) * ToNum(GetIdx(GetIdx(ax_4306, 0D), 1D)))))), ((V)((ToNum(GetIdx(s_4332, 1D)) * ToNum(GetIdx(GetIdx(ax_4306, 1D), 1D)))))), ((V)((ToNum(GetIdx(s_4332, 2D)) * ToNum(GetIdx(GetIdx(ax_4306, 2D), 1D)))))));
}, 1, "", true);
NZ_4313 = Fn((V _arrowThis4341, int _argc4334, V s_4340, V _a4337, V _a4338, V _a4339, V[] _rest4335) => {
double n0_4342 = 0;
double n1_4343 = 0;
double n2_4344 = 0;
n0_4342 = 0D;
n1_4343 = 0D;
n2_4344 = 0D;
{
double i_4345 = 0;
i_4345 = 0D;
while (true) {
if (!((i_4345 < 3D))) break;
double k_4347 = 0;
k_4347 = (ToNum(GetIdx(s_4340, i_4345)) / ToNum(GetIdx(R_4308, i_4345)));
n0_4342 = (n0_4342 + (k_4347 * ToNum(GetIdx(GetIdx(E_4307, i_4345), 0D))));
n1_4343 = (n1_4343 + (k_4347 * ToNum(GetIdx(GetIdx(E_4307, i_4345), 1D))));
n2_4344 = (n2_4344 + (k_4347 * ToNum(GetIdx(GetIdx(E_4307, i_4345), 2D))));
i_4345++;
}
}
return ((V)((n2_4344 / ToNum((((V)(Hypot(n0_4342, n1_4343, n2_4344))) is var _t4348 && Truthy(_t4348) ? _t4348 : ((V)(1D)))))));
return default;
}, 1, "", true);
RA_4314 = (ToNum(Add(Add(GetIdx(R_4308, 0D), GetIdx(R_4308, 1D)), GetIdx(R_4308, 2D))) / 3D);
dg_4315 = new JsStrBuf("");
ds_4316 = new JsStrBuf("");
InvokeC(LGR_4072, "forEach", ref _ic[1160], Fn((V _arrowThis4363, int _argc4349, V _a4351, V i_4355, V _a4353, V _a4354, V[] _rest4350) => {
double T_4364 = 0;
V s_4365 = default;
V e1_4366 = default;
V e2_4367 = default;
Tup sz_4368 = default;
V Q_4369 = default;
V th_4358 = default;
V f_4360 = default;
V o_4362 = default;
{ V _t4356 = ListOf(_a4351);
{ V _t4357 = GetIdx(_t4356, 0D);
th_4358 = _t4357; }
{ V _t4359 = GetIdx(_t4356, 1D);
f_4360 = _t4359; }
{ V _t4361 = GetIdx(_t4356, 2D);
o_4362 = _t4361; }
}
T_4364 = (ToNum(th_4358) * System.Math.PI);
s_4365 = Call(S3_4311, V.Undef, ((V)(T_4364)), f_4360);
if (LtN(Call(NZ_4313, V.Undef, s_4365), 0.15)) {
return default;
}
e1_4366 = Arr(((V)(FdLibm.Cos(ToNum(f_4360)))), ((V)(0D)), ((V)((-FdLibm.Sin(ToNum(f_4360))))));
e2_4367 = Arr(((V)((FdLibm.Cos(T_4364) * FdLibm.Sin(ToNum(f_4360))))), ((V)(FdLibm.Sin(T_4364))), ((V)((FdLibm.Cos(T_4364) * FdLibm.Cos(ToNum(f_4360))))));
sz_4368 = (SEqN(i_4355, 4D) ? new Tup(((V)(1.1)), ((V)(0.55))) : new Tup(((V)(1.5)), ((V)(0.72))));
Q_4369 = Arr();
{
double k_4370 = 0;
k_4370 = 0D;
while (true) {
if (!((k_4370 < 8D))) break;
double t_4372 = 0;
double a_4373 = 0;
double b_4374 = 0;
double ca_4375 = 0;
double sa_4376 = 0;
t_4372 = ((k_4370 / 8D) * TAU_9);
a_4373 = ((ToNum(sz_4368.Get(0)) / RA_4314) * FdLibm.Cos(t_4372));
b_4374 = ((ToNum(sz_4368.Get(1)) / RA_4314) * FdLibm.Sin(t_4372));
ca_4375 = FdLibm.Cos(ToNum(o_4362));
sa_4376 = FdLibm.Sin(ToNum(o_4362));
InvokeC(Q_4369, "push", ref _ic[1159], Call(P2_4312, V.Undef, InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[1158], Fn((V _arrowThis4384, int _argc4377, V j_4383, V _a4380, V _a4381, V _a4382, V[] _rest4378) => {
return ((V)((((ToNum(GetK(s_4365, j_4383)) * 1.04) + (((ToNum(GetK(e1_4366, j_4383)) * ca_4375) + (ToNum(GetK(e2_4367, j_4383)) * sa_4376)) * a_4373)) + ((((-ToNum(GetK(e1_4366, j_4383))) * sa_4376) + (ToNum(GetK(e2_4367, j_4383)) * ca_4375)) * b_4374))));
}, 1, "", true))));
k_4370++;
}
}
if (SEqN(i_4355, 4D)) {
ds_4316.V(Call(polyW_18, V.Undef, Q_4369));
} else {
dg_4315.V(Call(polyW_18, V.Undef, Q_4369));
}
return default;
}, 2, "", true));
Call(SA_31, V.Undef, GetC(q_4303, "dG", ref _ic[1161]), ((V)("d")), (((V)(dg_4315.Str)) is var _t4385 && Truthy(_t4385) ? _t4385 : ((V)("M0 0"))));
Call(SA_31, V.Undef, GetC(q_4303, "dS", ref _ic[1162]), ((V)("d")), (((V)(ds_4316.Str)) is var _t4386 && Truthy(_t4386) ? _t4386 : ((V)("M0 0"))));
return default;
}, 7, "", true);
return NewObj(27).Put("R0", ((V)(R0_4041))).Put("YT", ((V)(YT_4042))).Put("AL", ((V)(AL_4043))).Put("rT", rT_4045).Put("SM", SM_4055).Put("SG", SG_4048).Put("TG", TG_4049).Put("SS", SS_4050).Put("TS", TS_4051).Put("GT", GT_4063).Put("GSH", GSH_4062).Put("ses", ses_4064).Put("top", top_4065).Put("tgr", tgr_4066).Put("tse", tse_4067).Put("nori", nori_4068).Put("bedE", bedE_4069).Put("VG", VG_4070).Put("PC", PC_4061).Put("scl", scl_4071).Put("NO", Call(ringXZ_4056, V.Undef, Fn((V _arrowThis4394, int _argc4387, V f_4393, V _a4390, V _a4391, V _a4392, V[] _rest4388) => {
return Add(Call(NR_4052, V.Undef, f_4393), ((V)(0.85)));
}, 1, "", true), ((V)(64D)))).Put("BD", Call(ringXZ_4056, V.Undef, NR_4052, ((V)(64D)))).Put("limb", limb_4073).Put("rx", ((V)(29D))).Put("ya", ((V)(36D))).Put("yb", ((V)(86D))).Put("zE", Fn((V _arrowThis4403, int _argc4395, V dx_4401, V dy_4402, V _a4399, V _a4400, V[] _rest4396) => {
V r_4404 = default;
r_4404 = Call(rT_4045, V.Undef, Add(GetC(S_4040, "HY", ref _ic[1163]), dy_4402));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_4404) * ToNum(r_4404)) - (ToNum(dx_4401) * ToNum(dx_4401))))) + 0.3)));
return default;
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self4405, int _argc4406, V B_4412, V D_4413, V _a4410, V _a4411, V[] _rest4407) => {
V set_4414 = default;
V W_4415 = default;
V P_4416 = default;
V rT_4417 = default;
V veg_4418 = default;
V YT_4419 = default;
V hp_4420 = default;
V ovalQ_4421 = default;
V oval_4422 = default;
V g3_4423 = default;
JsStrBuf gs_4424 = null;
double dx_4425 = 0;
double dy_4426 = 0;
JsStrBuf sd_4427 = null;
V ring_4428 = default;
V TP_4429 = default;
JsStrBuf tg_4430 = null;
JsStrBuf ts_4431 = null;
V L_4432 = default;
V ord_4433 = default;
if (_self4405.IsNullish) _self4405 = GlobalV;
{ V _t4434 = D_4413;
if (_t4434.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4434));
{ V _t4435 = Get(_t4434, "set");
set_4414 = _t4435; } }
W_4415 = Call(tiltW_51, V.Undef, D_4413, GetC(B_4412, "AL", ref _ic[1164]), ((V)(60D)), GetC(B_4412, "R0", ref _ic[1165]));
P_4416 = GetC(W_4415, "P", ref _ic[1166]);
rT_4417 = GetC(B_4412, "rT", ref _ic[1167]);
veg_4418 = Call(clamp_12, V.Undef, InvokeC(D_4413, "bv", ref _ic[1169], ((V)("veg"))), ((V)(0D)), ((V)(1.3)));
YT_4419 = GetC(B_4412, "YT", ref _ic[1170]);
hp_4420 = Arr();
{
double i_4436 = 0;
i_4436 = 0D;
while (true) {
if (!((i_4436 <= 14D))) break;
V y_4438 = default;
V r_4439 = default;
y_4438 = Add(YT_4419, ((V)((((88D - ToNum(YT_4419)) * i_4436) / 14D))));
r_4439 = Call(rT_4417, V.Undef, y_4438);
{
double k_4440 = 0;
k_4440 = 0D;
while (true) {
if (!((k_4440 < 24D))) break;
double f_4442 = 0;
f_4442 = ((k_4440 / 24D) * TAU_9);
InvokeC(hp_4420, "push", ref _ic[1171], Call(P_4416, V.Undef, ((V)((50D + (ToNum(r_4439) * FdLibm.Sin(f_4442))))), y_4438, ((V)((ToNum(r_4439) * FdLibm.Cos(f_4442))))));
k_4440++;
}
}
i_4436++;
}
}
Set(B_4412, "d", InvokeC(D_4413, "hull", ref _ic[1172], hp_4420));
ovalQ_4421 = Fn((V _arrowThis4455, int _argc4443, V c_4449, V u_4450, V v_4451, V a_4452, V[] _rest4444) => {
double ca_4456 = 0;
double sa_4457 = 0;
V Q_4458 = default;
V b_4453 = default;
V o_4454 = default;
b_4453 = (_argc4443 > 4 ? _rest4444[0] : V.Undef);
o_4454 = (_argc4443 > 5 ? _rest4444[1] : V.Undef);
ca_4456 = FdLibm.Cos(ToNum(o_4454));
sa_4457 = FdLibm.Sin(ToNum(o_4454));
Q_4458 = Arr();
{
double k_4459 = 0;
k_4459 = 0D;
while (true) {
if (!((k_4459 < 8D))) break;
double t_4461 = 0;
double A_4462 = 0;
double Bb_4463 = 0;
t_4461 = ((k_4459 / 8D) * TAU_9);
A_4462 = (ToNum(a_4452) * FdLibm.Cos(t_4461));
Bb_4463 = (ToNum(b_4453) * FdLibm.Sin(t_4461));
InvokeC(Q_4458, "push", ref _ic[1173], Call(P_4416, V.Undef, Add(Add(GetIdx(c_4449, 0D), ((V)((((ToNum(GetIdx(u_4450, 0D)) * ca_4456) + (ToNum(GetIdx(v_4451, 0D)) * sa_4457)) * A_4462)))), ((V)(((((-ToNum(GetIdx(u_4450, 0D))) * sa_4457) + (ToNum(GetIdx(v_4451, 0D)) * ca_4456)) * Bb_4463)))), Add(Add(GetIdx(c_4449, 1D), ((V)((((ToNum(GetIdx(u_4450, 1D)) * ca_4456) + (ToNum(GetIdx(v_4451, 1D)) * sa_4457)) * A_4462)))), ((V)(((((-ToNum(GetIdx(u_4450, 1D))) * sa_4457) + (ToNum(GetIdx(v_4451, 1D)) * ca_4456)) * Bb_4463)))), Add(Add(GetIdx(c_4449, 2D), ((V)((((ToNum(GetIdx(u_4450, 2D)) * ca_4456) + (ToNum(GetIdx(v_4451, 2D)) * sa_4457)) * A_4462)))), ((V)(((((-ToNum(GetIdx(u_4450, 2D))) * sa_4457) + (ToNum(GetIdx(v_4451, 2D)) * ca_4456)) * Bb_4463))))));
k_4459++;
}
}
return Q_4458;
return default;
}, 6, "", true);
oval_4422 = Fn((V _arrowThis4476, int _argc4464, V c_4470, V u_4471, V v_4472, V a_4473, V[] _rest4465) => {
V b_4474 = default;
V o_4475 = default;
b_4474 = (_argc4464 > 4 ? _rest4465[0] : V.Undef);
o_4475 = (_argc4464 > 5 ? _rest4465[1] : V.Undef);
return Call(polyW_18, V.Undef, Call(ovalQ_4421, V.Undef, c_4470, u_4471, v_4472, a_4473, b_4474, o_4475));
}, 6, "", true);
g3_4423 = Arr(((V)("")), ((V)("")), ((V)("")));
gs_4424 = new JsStrBuf("");
dx_4425 = (0.32 * ToNum(GetC(D_4413, "kS", ref _ic[1174])));
dy_4426 = (0.42 * ToNum(GetC(D_4413, "kS", ref _ic[1175])));
InvokeC(GetC(B_4412, "SG", ref _ic[1179]), "forEach", ref _ic[1180], Fn((V _arrowThis4490, int _argc4477, V _a4479, V _a4480, V _a4481, V _a4482, V[] _rest4478) => {
double sf_4491 = 0;
double cf_4492 = 0;
V r_4493 = default;
V c_4494 = default;
V fz_4495 = default;
Tup p0_4496 = default;
Tup p1_4497 = default;
double b_4498 = 0;
V Q_4499 = default;
V f_4485 = default;
V y_4487 = default;
V o_4489 = default;
{ V _t4483 = ListOf(_a4479);
{ V _t4484 = GetIdx(_t4483, 0D);
f_4485 = _t4484; }
{ V _t4486 = GetIdx(_t4483, 1D);
y_4487 = _t4486; }
{ V _t4488 = GetIdx(_t4483, 2D);
o_4489 = _t4488; }
}
sf_4491 = FdLibm.Sin(ToNum(f_4485));
cf_4492 = FdLibm.Cos(ToNum(f_4485));
r_4493 = Add(Call(rT_4417, V.Undef, y_4487), ((V)(0.55)));
c_4494 = Arr(((V)((50D + (ToNum(r_4493) * sf_4491)))), y_4487, ((V)((ToNum(r_4493) * cf_4492))));
fz_4495 = Invoke(W_4415, "F", GetIdx(c_4494, 0D), GetIdx(c_4494, 1D), GetIdx(c_4494, 2D), ((V)(sf_4491)), ((V)(0D)), ((V)(cf_4492)));
if (LtN(fz_4495, 0.02)) {
return default;
}
p0_4496 = CallT(P_4416, V.Undef, GetIdx(c_4494, 0D), GetIdx(c_4494, 1D), GetIdx(c_4494, 2D));
p1_4497 = CallT(P_4416, V.Undef, Add(GetIdx(c_4494, 0D), ((V)(sf_4491))), GetIdx(c_4494, 1D), Add(GetIdx(c_4494, 2D), ((V)(cf_4492))));
b_4498 = (((((ToNum(p1_4497.Get(0)) - ToNum(p0_4496.Get(0))) / ToNum(GetC(D_4413, "kS", ref _ic[1176]))) * ToNum(GetIdx(LV_27, 0D))) + (((ToNum(p1_4497.Get(1)) - ToNum(p0_4496.Get(1))) / ToNum(GetC(D_4413, "kS", ref _ic[1177]))) * ToNum(GetIdx(LV_27, 1D)))) + (ToNum(fz_4495) * ToNum(GetIdx(LV_27, 2D))));
Q_4499 = Call(ovalQ_4421, V.Undef, c_4494, Arr(((V)(cf_4492)), ((V)(0D)), ((V)((-sf_4491)))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)(1.85)), ((V)(0.88)), o_4489);
OpSetK(g3_4423, ((V)(((b_4498 > 0.45) ? 0D : ((b_4498 > 0.12) ? 1D : 2D)))), 0, Call(polyW_18, V.Undef, Q_4499));
gs_4424.V(Call(polyW_18, V.Undef, InvokeC(Q_4499, "map", ref _ic[1178], FnTup((V _arrowThis4507, int _argc4500, V q_4506, V _a4503, V _a4504, V _a4505, V[] _rest4501) => {
return new Tup(Add(GetIdx(q_4506, 0D), ((V)(dx_4425))), Add(GetIdx(q_4506, 1D), ((V)(dy_4426))));
}, 1, "", true))));
return default;
}, 1, "", true));
InvokeC(GetC(B_4412, "GT", ref _ic[1181]), "forEach", ref _ic[1182], Fn((V _arrowThis4516, int _argc4508, V e_4514, V i_4515, V _a4512, V _a4513, V[] _rest4509) => {
return Call(set_4414, V.Undef, e_4514, ((V)("d")), (GetK(g3_4423, i_4515) is var _t4517 && Truthy(_t4517) ? _t4517 : ((V)("M0 0"))));
}, 2, "", true));
Call(set_4414, V.Undef, GetC(B_4412, "GSH", ref _ic[1183]), ((V)("d")), (((V)(gs_4424.Str)) is var _t4518 && Truthy(_t4518) ? _t4518 : ((V)("M0 0"))));
sd_4427 = new JsStrBuf("");
InvokeC(GetC(B_4412, "SS", ref _ic[1184]), "forEach", ref _ic[1185], Fn((V _arrowThis4532, int _argc4519, V _a4521, V _a4522, V _a4523, V _a4524, V[] _rest4520) => {
double sf_4533 = 0;
double cf_4534 = 0;
V r_4535 = default;
V c_4536 = default;
V f_4527 = default;
V y_4529 = default;
V o_4531 = default;
{ V _t4525 = ListOf(_a4521);
{ V _t4526 = GetIdx(_t4525, 0D);
f_4527 = _t4526; }
{ V _t4528 = GetIdx(_t4525, 1D);
y_4529 = _t4528; }
{ V _t4530 = GetIdx(_t4525, 2D);
o_4531 = _t4530; }
}
sf_4533 = FdLibm.Sin(ToNum(f_4527));
cf_4534 = FdLibm.Cos(ToNum(f_4527));
r_4535 = Add(Call(rT_4417, V.Undef, y_4529), ((V)(0.5)));
c_4536 = Arr(((V)((50D + (ToNum(r_4535) * sf_4533)))), y_4529, ((V)((ToNum(r_4535) * cf_4534))));
if (LtN(Invoke(W_4415, "F", GetIdx(c_4536, 0D), GetIdx(c_4536, 1D), GetIdx(c_4536, 2D), ((V)(sf_4533)), ((V)(0D)), ((V)(cf_4534))), 0.06)) {
return default;
}
sd_4427.V(Call(oval_4422, V.Undef, c_4536, Arr(((V)(cf_4534)), ((V)(0D)), ((V)((-sf_4533)))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)(1.15)), ((V)(0.55)), o_4531));
return default;
}, 1, "", true));
Call(set_4414, V.Undef, GetC(B_4412, "ses", ref _ic[1186]), ((V)("d")), (((V)(sd_4427.Str)) is var _t4537 && Truthy(_t4537) ? _t4537 : ((V)("M0 0"))));
ring_4428 = Fn((V _arrowThis4547, int _argc4538, V r_4544, V y_4545, V n_4546, V _a4543, V[] _rest4539) => {
return Array_from(NewObj(1).Put("length", n_4546).V, Fn((V _arrowThis4556, int _argc4548, V __4554, V k_4555, V _a4552, V _a4553, V[] _rest4549) => {
double f_4557 = 0;
f_4557 = ((ToNum(k_4555) / ToNum(n_4546)) * TAU_9);
return Call(P_4416, V.Undef, ((V)((50D + (ToNum(r_4544) * FdLibm.Sin(f_4557))))), y_4545, ((V)((ToNum(r_4544) * FdLibm.Cos(f_4557)))));
return default;
}, 2, "", true));
}, 3, "", true);
Call(set_4414, V.Undef, GetC(B_4412, "top", ref _ic[1187]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_4428, V.Undef, GetC(B_4412, "R0", ref _ic[1188]), YT_4419, ((V)(48D)))));
TP_4429 = Fn((V _arrowThis4567, int _argc4558, V x_4564, V z_4565, V h_4566, V _a4563, V[] _rest4559) => {
return Call(P_4416, V.Undef, x_4564, ((V)((ToNum(YT_4419) - ToNum((h_4566 is var _t4568 && Truthy(_t4568) ? _t4568 : ((V)(0D))))))), z_4565);
}, 3, "", true);
tg_4430 = new JsStrBuf("");
ts_4431 = new JsStrBuf("");
InvokeC(GetC(B_4412, "TG", ref _ic[1189]), "forEach", ref _ic[1190], Fn((V _arrowThis4582, int _argc4569, V _a4571, V _a4572, V _a4573, V _a4574, V[] _rest4570) => {
V r_4577 = default;
V f_4579 = default;
V o_4581 = default;
{ V _t4575 = ListOf(_a4571);
{ V _t4576 = GetIdx(_t4575, 0D);
r_4577 = _t4576; }
{ V _t4578 = GetIdx(_t4575, 1D);
f_4579 = _t4578; }
{ V _t4580 = GetIdx(_t4575, 2D);
o_4581 = _t4580; }
}
tg_4430.V(Call(oval_4422, V.Undef, Arr(((V)((50D + (ToNum(r_4577) * FdLibm.Sin(ToNum(f_4579)))))), ((V)((ToNum(YT_4419) - 0.12))), ((V)((ToNum(r_4577) * FdLibm.Cos(ToNum(f_4579)))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(1.65)), ((V)(0.8)), o_4581));
return default;
}, 1, "", true));
InvokeC(GetC(B_4412, "TS", ref _ic[1191]), "forEach", ref _ic[1192], Fn((V _arrowThis4596, int _argc4583, V _a4585, V _a4586, V _a4587, V _a4588, V[] _rest4584) => {
V r_4591 = default;
V f_4593 = default;
V o_4595 = default;
{ V _t4589 = ListOf(_a4585);
{ V _t4590 = GetIdx(_t4589, 0D);
r_4591 = _t4590; }
{ V _t4592 = GetIdx(_t4589, 1D);
f_4593 = _t4592; }
{ V _t4594 = GetIdx(_t4589, 2D);
o_4595 = _t4594; }
}
ts_4431.V(Call(oval_4422, V.Undef, Arr(((V)((50D + (ToNum(r_4591) * FdLibm.Sin(ToNum(f_4593)))))), ((V)((ToNum(YT_4419) - 0.14))), ((V)((ToNum(r_4591) * FdLibm.Cos(ToNum(f_4593)))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(1.15)), ((V)(0.55)), o_4595));
return default;
}, 1, "", true));
Call(set_4414, V.Undef, GetC(B_4412, "tgr", ref _ic[1193]), ((V)("d")), ((V)(tg_4430.Str)));
Call(set_4414, V.Undef, GetC(B_4412, "tse", ref _ic[1194]), ((V)("d")), ((V)(ts_4431.Str)));
Call(set_4414, V.Undef, GetC(B_4412, "nori", ref _ic[1195]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(B_4412, "NO", ref _ic[1196]), "map", ref _ic[1197], Fn((V _arrowThis4608, int _argc4597, V _a4599, V _a4600, V _a4601, V _a4602, V[] _rest4598) => {
V x_4605 = default;
V z_4607 = default;
{ V _t4603 = ListOf(_a4599);
{ V _t4604 = GetIdx(_t4603, 0D);
x_4605 = _t4604; }
{ V _t4606 = GetIdx(_t4603, 1D);
z_4607 = _t4606; }
}
return Call(TP_4429, V.Undef, x_4605, z_4607, ((V)(0.05)));
}, 1, "", true))));
Call(set_4414, V.Undef, GetC(B_4412, "bedE", ref _ic[1198]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(B_4412, "BD", ref _ic[1199]), "map", ref _ic[1200], Fn((V _arrowThis4620, int _argc4609, V _a4611, V _a4612, V _a4613, V _a4614, V[] _rest4610) => {
V x_4617 = default;
V z_4619 = default;
{ V _t4615 = ListOf(_a4611);
{ V _t4616 = GetIdx(_t4615, 0D);
x_4617 = _t4616; }
{ V _t4618 = GetIdx(_t4615, 1D);
z_4619 = _t4618; }
}
return Call(TP_4429, V.Undef, x_4617, z_4619, ((V)(0.08)));
}, 1, "", true))));
L_4432 = InvokeC(InvokeC(GetC(B_4412, "PC", ref _ic[1240]), "map", ref _ic[1241], Fn((V _arrowThis4638, int _argc4630, V p_4636, V i_4637, V _a4634, V _a4635, V[] _rest4631) => {
double h_4639 = 0;
double sw_4640 = 0;
V bot_4641 = default;
V tp_4642 = default;
V td_4643 = default;
double cx_4644 = 0;
double cz_4645 = 0;
h_4639 = ((ToNum(GetC(p_4636, "h", ref _ic[1203])) * (1D + (ToNum(veg_4418) * 0.6))) + ((ToNum(veg_4418) * 1.2) * Max(0D, FdLibm.Sin(((ToNum(GetC(D_4413, "ts", ref _ic[1204])) * 9D) + (ToNum(i_4637) * 1.7))))));
sw_4640 = ((ToNum(GetC(D_4413, "ox", ref _ic[1205])) * 0.06) + ((ToNum(veg_4418) * FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_4413, "ts", ref _ic[1206])) * 11D))), i_4637)))) * 0.5));
bot_4641 = InvokeC(GetC(p_4636, "Q", ref _ic[1207]), "map", ref _ic[1208], Fn((V _arrowThis4657, int _argc4646, V _a4648, V _a4649, V _a4650, V _a4651, V[] _rest4647) => {
V x_4654 = default;
V z_4656 = default;
{ V _t4652 = ListOf(_a4648);
{ V _t4653 = GetIdx(_t4652, 0D);
x_4654 = _t4653; }
{ V _t4655 = GetIdx(_t4652, 1D);
z_4656 = _t4655; }
}
return Call(TP_4429, V.Undef, x_4654, z_4656, ((V)(0.1)));
}, 1, "", true));
tp_4642 = InvokeC(GetC(p_4636, "Q", ref _ic[1209]), "map", ref _ic[1210], Fn((V _arrowThis4669, int _argc4658, V _a4660, V _a4661, V _a4662, V _a4663, V[] _rest4659) => {
V x_4666 = default;
V z_4668 = default;
{ V _t4664 = ListOf(_a4660);
{ V _t4665 = GetIdx(_t4664, 0D);
x_4666 = _t4665; }
{ V _t4667 = GetIdx(_t4664, 1D);
z_4668 = _t4667; }
}
return Call(TP_4429, V.Undef, Add(x_4666, ((V)(sw_4640))), z_4668, ((V)(h_4639)));
}, 1, "", true));
Call(set_4414, V.Undef, GetC(p_4636, "sdE", ref _ic[1211]), ((V)("d")), InvokeC(D_4413, "hull", ref _ic[1213], InvokeC(bot_4641, "concat", ref _ic[1212], tp_4642)));
td_4643 = Call(polyW_18, V.Undef, tp_4642);
Call(set_4414, V.Undef, GetC(p_4636, "e", ref _ic[1214]), ((V)("d")), td_4643);
if (SEqS(GetC(p_4636, "n", ref _ic[1215]), "s")) {
Call(set_4414, V.Undef, GetC(GetC(B_4412, "scl", ref _ic[1216]), "p", ref _ic[1217]), ((V)("d")), td_4643);
Call(set_4414, V.Undef, GetC(GetC(p_4636, "ex", ref _ic[1218]), "firstChild", ref _ic[1219]), ((V)("d")), InvokeC(InvokeC(Arr(((V)(37.5)), ((V)(46.5))), "map", ref _ic[1222], Fn((V _arrowThis4677, int _argc4670, V x0_4676, V _a4673, V _a4674, V _a4675, V[] _rest4671) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Array_from(NewObj(1).Put("length", ((V)(12D))).V, Fn((V _arrowThis4686, int _argc4678, V __4684, V k_4685, V _a4682, V _a4683, V[] _rest4679) => {
V q_4687 = default;
q_4687 = InvokeC(B_4412, "SM", ref _ic[1220], Add(x0_4676, ((V)((ToNum(k_4685) * 1.05)))), ((V)(((-14.5) + (ToNum(k_4685) * 1.45)))));
return Call(pt_15, V.Undef, Call(TP_4429, V.Undef, Add(GetIdx(q_4687, 0D), ((V)(sw_4640))), GetIdx(q_4687, 1D), ((V)((h_4639 + 0.02)))));
return default;
}, 2, "", true)), "join", ref _ic[1221], ((V)("L")))).End()));
}, 1, "", true)), "join", ref _ic[1223], ((V)(""))));
} else {
Call(set_4414, V.Undef, GetC(p_4636, "ex", ref _ic[1224]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(p_4636, "QI", ref _ic[1225]), "map", ref _ic[1226], Fn((V _arrowThis4699, int _argc4688, V _a4690, V _a4691, V _a4692, V _a4693, V[] _rest4689) => {
V x_4696 = default;
V z_4698 = default;
{ V _t4694 = ListOf(_a4690);
{ V _t4695 = GetIdx(_t4694, 0D);
x_4696 = _t4695; }
{ V _t4697 = GetIdx(_t4694, 1D);
z_4698 = _t4697; }
}
return Call(TP_4429, V.Undef, Add(x_4696, ((V)(sw_4640))), z_4698, ((V)((h_4639 + 0.02))));
}, 1, "", true))));
}
cx_4644 = (ToNum(InvokeC(GetC(p_4636, "Q", ref _ic[1227]), "reduce", ref _ic[1228], Fn((V _arrowThis4708, int _argc4700, V s_4706, V q_4707, V _a4704, V _a4705, V[] _rest4701) => {
return Add(s_4706, GetIdx(q_4707, 0D));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(GetC(p_4636, "Q", ref _ic[1229]), "length", ref _ic[1230])));
cz_4645 = (ToNum(InvokeC(GetC(p_4636, "Q", ref _ic[1231]), "reduce", ref _ic[1232], Fn((V _arrowThis4717, int _argc4709, V s_4715, V q_4716, V _a4713, V _a4714, V[] _rest4710) => {
return Add(s_4715, GetIdx(q_4716, 1D));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(GetC(p_4636, "Q", ref _ic[1233]), "length", ref _ic[1234])));
return NewObj(4).Put("id", GetC(p_4636, "id", ref _ic[1235])).Put("e", GetC(p_4636, "sdE", ref _ic[1236])).Put("ex", Arr(GetC(p_4636, "e", ref _ic[1237]), GetC(p_4636, "ex", ref _ic[1238]))).Put("z", InvokeC(W_4415, "Z", ref _ic[1239], ((V)(cx_4644)), ((V)((ToNum(YT_4419) - (h_4639 / 2D)))), ((V)(cz_4645)))).V;
return default;
}, 2, "", true)), "sort", ref _ic[1242], Fn((V _arrowThis4629, int _argc4621, V a_4627, V b_4628, V _a4625, V _a4626, V[] _rest4622) => {
return ((V)((ToNum(GetC(a_4627, "z", ref _ic[1201])) - ToNum(GetC(b_4628, "z", ref _ic[1202])))));
}, 2, "", true));
ord_4433 = Arr();
InvokeC(L_4432, "forEach", ref _ic[1248], Fn((V _arrowThis4725, int _argc4718, V l_4724, V _a4721, V _a4722, V _a4723, V[] _rest4719) => {
InvokeC(ord_4433, "push", ref _ic[1243], l_4724);
InvokeC(GetC(l_4724, "ex", ref _ic[1246]), "forEach", ref _ic[1247], Fn((V _arrowThis4734, int _argc4726, V e_4732, V j_4733, V _a4730, V _a4731, V[] _rest4727) => {
return InvokeC(ord_4433, "push", ref _ic[1245], NewObj(2).Put("id", ((V)(JsStrBuf.Begin().V(GetC(l_4724, "id", ref _ic[1244])).S("x").V(j_4733).End()))).Put("e", e_4732).V);
}, 2, "", true));
return default;
}, 1, "", true));
InvokeC(SN_45, "order", ref _ic[1250], GetC(B_4412, "VG", ref _ic[1249]), ord_4433);
return default;
}, 2, "draw", false)).V);
Set(MODELS_44, "noodle", NewObj(2).Put("setup", Fn((V _self4735, int _argc4736, V S_4742, V _a4739, V _a4740, V _a4741, V[] _rest4737) => {
double EL_4743 = 0;
V O_4744 = default;
V sid_4745 = default;
V PR_4746 = default;
V Y0_4747 = default;
V Y1_4748 = default;
V rT_4749 = default;
V hid_4750 = default;
V bro_4751 = default;
V BF_4752 = default;
V sk0_4753 = default;
V CK_4754 = default;
V sh_4755 = default;
V bd_4756 = default;
V rm_4757 = default;
V rimB_4758 = default;
V rimI_4759 = default;
V broth_4760 = default;
V FG_4761 = default;
V TG_4762 = default;
V rimF_4763 = default;
V rimL_4764 = default;
V FL_4765 = default;
V box_4766 = default;
V SP_4767 = default;
V hp_4768 = default;
V NS_4769 = default;
V SG_4770 = default;
V hang_4771 = default;
V hang2_4772 = default;
V ck_4773 = default;
V sticks_4774 = default;
if (_self4735.IsNullish) _self4735 = GlobalV;
EL_4743 = 0.178;
O_4744 = InvokeC(S_4742, "outline", ref _ic[1252], GetC(S_4742, "sk", ref _ic[1251]), ((V)(96D)));
sid_4745 = Fn((V _arrowThis4782, int _argc4775, V q_4781, V _a4778, V _a4779, V _a4780, V[] _rest4776) => {
V g_4783 = default;
g_4783 = (GetC(GetC(q_4781, "e", ref _ic[1253]), "closest", ref _ic[1254]) is var _t4784 && !Truthy(_t4784) ? _t4784 : InvokeC(GetC(q_4781, "e", ref _ic[1255]), "closest", ref _ic[1256], ((V)("[data-s]"))));
return (Truthy(g_4783) ? InvokeC(g_4783, "getAttribute", ref _ic[1257], ((V)("data-s"))) : ((V)("")));
return default;
}, 1, "", true);
PR_4746 = Arr();
{
double ys_4785 = 0;
ys_4785 = 46D;
while (true) {
if (!((ys_4785 <= 86.6))) break;
V r_4787 = default;
r_4787 = Call(halfW_39, V.Undef, O_4744, ((V)(ys_4785)));
if (GtN(r_4787, 0.5)) {
InvokeC(PR_4746, "push", ref _ic[1258], Arr(((V)((ys_4785 + (EL_4743 * ToNum(r_4787))))), r_4787));
}
ys_4785 = (ys_4785 + 0.4);
}
}
InvokeC(PR_4746, "sort", ref _ic[1259], Fn((V _arrowThis4796, int _argc4788, V p_4794, V q_4795, V _a4792, V _a4793, V[] _rest4789) => {
return ((V)((ToNum(GetIdx(p_4794, 0D)) - ToNum(GetIdx(q_4795, 0D)))));
}, 2, "", true));
Y0_4747 = GetIdx(GetIdx(PR_4746, 0D), 0D);
Y1_4748 = GetIdx(GetIdx(PR_4746, (ToNum(GetC(PR_4746, "length", ref _ic[1260])) - 1D)), 0D);
rT_4749 = Fn((V _arrowThis4804, int _argc4797, V y_4803, V _a4800, V _a4801, V _a4802, V[] _rest4798) => {
double i_4805 = 0;
V p_4806 = default;
V q_4807 = default;
double t_4808 = 0;
y_4803 = Call(clamp_12, V.Undef, y_4803, Y0_4747, Y1_4748);
i_4805 = 1D;
while (((i_4805 < (ToNum(GetC(PR_4746, "length", ref _ic[1261])) - 1D)) && Lt(GetIdx(GetIdx(PR_4746, i_4805), 0D), y_4803))) {
i_4805++;
}
p_4806 = GetIdx(PR_4746, (i_4805 - 1D));
q_4807 = GetIdx(PR_4746, i_4805);
t_4808 = (Gt(GetIdx(q_4807, 0D), GetIdx(p_4806, 0D)) ? ((ToNum(y_4803) - ToNum(GetIdx(p_4806, 0D))) / (ToNum(GetIdx(q_4807, 0D)) - ToNum(GetIdx(p_4806, 0D)))) : 0D);
return Add(GetIdx(p_4806, 1D), ((V)(((ToNum(GetIdx(q_4807, 1D)) - ToNum(GetIdx(p_4806, 1D))) * t_4808))));
return default;
}, 1, "", true);
hid_4750 = InvokeC(S_4742, "hide", ref _ic[1265], Fn((V _arrowThis4816, int _argc4809, V q_4815, V _a4812, V _a4813, V _a4814, V[] _rest4810) => {
return ((GetC(q_4815, "inBody", ref _ic[1262]) is var _t4817 && !Truthy(_t4817) ? _t4817 : InvokeC(S_4742, "dk", ref _ic[1263], q_4815, ((V)("top")))) is var _t4818 && !Truthy(_t4818) ? _t4818 : InvokeC(Arr(((V)("rim")), ((V)("broth")), ((V)("lip")), ((V)("sticks"))), "includes", ref _ic[1264], Call(sid_4745, V.Undef, q_4815)));
}, 1, "", true));
bro_4751 = InvokeC(hid_4750, "find", ref _ic[1266], Fn((V _arrowThis4826, int _argc4819, V q_4825, V _a4822, V _a4823, V _a4824, V[] _rest4820) => {
return (SEqS(Call(sid_4745, V.Undef, q_4825), "broth") ? V.True : V.False);
}, 1, "", true));
BF_4752 = (Truthy(bro_4751) ? InvokeC(S_4742, "f", ref _ic[1267], bro_4751) : ((V)("#efb35c")));
sk0_4753 = InvokeC(hid_4750, "find", ref _ic[1268], Fn((V _arrowThis4834, int _argc4827, V q_4833, V _a4830, V _a4831, V _a4832, V[] _rest4828) => {
return (SEqS(Call(sid_4745, V.Undef, q_4833), "sticks") ? V.True : V.False);
}, 1, "", true));
CK_4754 = (Truthy(sk0_4753) ? InvokeC(S_4742, "f", ref _ic[1269], sk0_4753) : ((V)("#d9a868")));
InvokeC(S_4742, "hide", ref _ic[1274], Fn((V _arrowThis4842, int _argc4835, V q_4841, V _a4838, V _a4839, V _a4840, V[] _rest4836) => {
return ((GetC(q_4841, "inBody", ref _ic[1270]) is var _t4843 && !Truthy(_t4843) ? _t4843 : (!(Truthy(InvokeC(S_4742, "dk", ref _ic[1271], q_4841))) ? V.True : V.False)) is var _t4844 && !Truthy(_t4844) ? _t4844 : ((SEqS(InvokeC(S_4742, "f", ref _ic[1272], q_4841), "#e2402e") || SEqS(InvokeC(S_4742, "s", ref _ic[1273], q_4841), "#e2402e")) ? V.True : V.False));
}, 1, "", true));
sh_4755 = InvokeC(S_4742, "path", ref _ic[1276], NewObj(1).Put("fill", InvokeC(S_4742, "lgrad", ref _ic[1275], ((V)("ndsh")), Arr(Arr(((V)(0D)), ((V)("#8a7a66")), ((V)(0.3))), Arr(((V)(0.15)), ((V)("#8a7a66")), ((V)(0.06))), Arr(((V)(0.3)), ((V)("#ffffff")), ((V)(0.4))), Arr(((V)(0.46)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.76)), ((V)("#6a5a46")), ((V)(0.05))), Arr(((V)(1D)), ((V)("#6a5a46")), ((V)(0.34)))))).V);
bd_4756 = InvokeC(S_4742, "path", ref _ic[1277], NewObj(1).Put("fill", ((V)("#e2402e"))).V);
rm_4757 = InvokeC(S_4742, "path", ref _ic[1278], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#e2402e"))).Put("stroke-width", ((V)(1D))).Put("stroke-linejoin", ((V)("round"))).Put("stroke-linecap", ((V)("round"))).V);
rimB_4758 = InvokeC(S_4742, "path", ref _ic[1279], NewObj(1).Put("fill", ((V)("#fbf3e6"))).V);
rimI_4759 = InvokeC(S_4742, "path", ref _ic[1280], NewObj(1).Put("fill", ((V)("#efe4d2"))).V);
broth_4760 = InvokeC(S_4742, "path", ref _ic[1281], NewObj(1).Put("fill", BF_4752).V);
FG_4761 = InvokeC(S_4742, "g", ref _ic[1282]);
TG_4762 = InvokeC(S_4742, "g", ref _ic[1283]);
rimF_4763 = InvokeC(S_4742, "path", ref _ic[1284], NewObj(1).Put("fill", ((V)("#fbf3e6"))).V);
rimL_4764 = InvokeC(S_4742, "path", ref _ic[1285], NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(0.8))).Put("opacity", ((V)(0.8))).V);
FL_4765 = InvokeC(S_4742, "decals", ref _ic[1287], Fn((V _arrowThis4852, int _argc4845, V q_4851, V _a4848, V _a4849, V _a4850, V[] _rest4846) => {
return (GetC(q_4851, "inBody", ref _ic[1286]) is var _t4853 && !Truthy(_t4853) ? _t4853 : (SEqS(Call(sid_4745, V.Undef, q_4851), "flat") ? V.True : V.False));
}, 1, "", true), FG_4761);
box_4766 = Fn((V _arrowThis4861, int _argc4854, V D__4860, V _a4857, V _a4858, V _a4859, V[] _rest4855) => {
V x0_4862 = default;
V x1_4863 = default;
V y0_4864 = default;
V y1_4865 = default;
x0_4862 = ((V)(1000000000D));
x1_4863 = ((V)((-1000000000D)));
y0_4864 = ((V)(1000000000D));
y1_4865 = ((V)((-1000000000D)));
InvokeC(D__4860, "forEach", ref _ic[1291], Fn((V _arrowThis4873, int _argc4866, V o_4872, V _a4869, V _a4870, V _a4871, V[] _rest4867) => {
return InvokeC(GetC(o_4872, "L", ref _ic[1289]), "forEach", ref _ic[1290], Fn((V _arrowThis4881, int _argc4874, V L_4880, V _a4877, V _a4878, V _a4879, V[] _rest4875) => {
return InvokeC(L_4880, "forEach", ref _ic[1288], Fn((V _arrowThis4889, int _argc4882, V p_4888, V _a4885, V _a4886, V _a4887, V[] _rest4883) => {
if (Lt(GetIdx(p_4888, 0D), x0_4862)) {
x0_4862 = GetIdx(p_4888, 0D);
}
if (Gt(GetIdx(p_4888, 0D), x1_4863)) {
x1_4863 = GetIdx(p_4888, 0D);
}
if (Lt(GetIdx(p_4888, 1D), y0_4864)) {
y0_4864 = GetIdx(p_4888, 1D);
}
if (Gt(GetIdx(p_4888, 1D), y1_4865)) {
y1_4865 = GetIdx(p_4888, 1D);
}
return default;
}, 1, "", true));
}, 1, "", true));
}, 1, "", true));
return NewObj(4).Put("x0", x0_4862).Put("x1", x1_4863).Put("y0", y0_4864).Put("y1", y1_4865).V;
return default;
}, 1, "", true);
SP_4767 = InvokeC(Arr(((V)("chashu")), ((V)("heap")), ((V)("egg")), ((V)("nar1")), ((V)("nar2"))), "map", ref _ic[1299], Fn((V _arrowThis4897, int _argc4890, V n_4896, V _a4893, V _a4894, V _a4895, V[] _rest4891) => {
V g_4898 = default;
V D__4899 = default;
V b_4900 = default;
double h_4901 = 0;
g_4898 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, TG_4762);
D__4899 = InvokeC(S_4742, "decals", ref _ic[1293], Fn((V _arrowThis4909, int _argc4902, V q_4908, V _a4905, V _a4906, V _a4907, V[] _rest4903) => {
return (GetC(q_4908, "inBody", ref _ic[1292]) is var _t4910 && !Truthy(_t4910) ? _t4910 : (SEq(Call(sid_4745, V.Undef, q_4908), n_4896) ? V.True : V.False));
}, 1, "", true), g_4898);
b_4900 = Call(box_4766, V.Undef, D__4899);
h_4901 = (ToNum(GetC(b_4900, "y1", ref _ic[1294])) - ToNum(GetC(b_4900, "y0", ref _ic[1295])));
return NewObj(6).Put("n", n_4896).Put("g", g_4898).Put("D", D__4899).Put("ax", ((V)((ToNum(Add(GetC(b_4900, "x0", ref _ic[1296]), GetC(b_4900, "x1", ref _ic[1297]))) / 2D)))).Put("ay", ((V)((ToNum(GetC(b_4900, "y1", ref _ic[1298])) - Min(2.2, (h_4901 * 0.3)))))).Put("lag", ((V)((SEqS(n_4896, "heap") ? 1D : 0.5)))).V;
return default;
}, 1, "", true));
hp_4768 = InvokeC(SP_4767, "find", ref _ic[1301], Fn((V _arrowThis4918, int _argc4911, V o_4917, V _a4914, V _a4915, V _a4916, V[] _rest4912) => {
return (SEqS(GetC(o_4917, "n", ref _ic[1300]), "heap") ? V.True : V.False);
}, 1, "", true));
Set(hp_4768, "sl", InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[1303], Fn((V _arrowThis4925, int _argc4919, V _a4921, V _a4922, V _a4923, V _a4924, V[] _rest4920) => {
return Call(el_14, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#b07c22"))).Put("stroke-width", ((V)(2.2))).Put("stroke-linecap", ((V)("round"))).V, GetC(hp_4768, "g", ref _ic[1302]));
}, 0, "", true)));
Set(hp_4768, "sl2", InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[1305], Fn((V _arrowThis4932, int _argc4926, V _a4928, V _a4929, V _a4930, V _a4931, V[] _rest4927) => {
return Call(el_14, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffd65e"))).Put("stroke-width", ((V)(1.5))).Put("stroke-linecap", ((V)("round"))).V, GetC(hp_4768, "g", ref _ic[1304]));
}, 0, "", true)));
NS_4769 = InvokeC(Arr(((V)("nori1")), ((V)("nori2"))), "map", ref _ic[1311], Fn((V _arrowThis4940, int _argc4933, V n_4939, V _a4936, V _a4937, V _a4938, V[] _rest4934) => {
V g_4941 = default;
V D__4942 = default;
V b_4943 = default;
g_4941 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, TG_4762);
D__4942 = InvokeC(S_4742, "decals", ref _ic[1307], Fn((V _arrowThis4951, int _argc4944, V q_4950, V _a4947, V _a4948, V _a4949, V[] _rest4945) => {
return (GetC(q_4950, "inBody", ref _ic[1306]) is var _t4952 && !Truthy(_t4952) ? _t4952 : (SEq(Call(sid_4745, V.Undef, q_4950), n_4939) ? V.True : V.False));
}, 1, "", true), g_4941);
b_4943 = Call(box_4766, V.Undef, D__4942);
return NewObj(5).Put("n", n_4939).Put("g", g_4941).Put("D", D__4942).Put("yb", ((V)((ToNum(GetC(b_4943, "y1", ref _ic[1308])) - 0.6)))).Put("cx", ((V)((ToNum(Add(GetC(b_4943, "x0", ref _ic[1309]), GetC(b_4943, "x1", ref _ic[1310]))) / 2D)))).V;
return default;
}, 1, "", true));
SG_4770 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, TG_4762);
hang_4771 = Call(el_14, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#b07c22"))).Put("stroke-width", ((V)(2.2))).Put("stroke-linecap", ((V)("round"))).V, SG_4770);
hang2_4772 = Call(el_14, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffd65e"))).Put("stroke-width", ((V)(1.5))).Put("stroke-linecap", ((V)("round"))).V, SG_4770);
ck_4773 = InvokeC(S_4742, "lgrad", ref _ic[1312], ((V)("ndck")), Arr(Arr(((V)(0D)), ((V)("#f4d6a4"))), Arr(((V)(0.5)), ((V)("#d9a868"))), Arr(((V)(1D)), ((V)("#a87a44")))), NewObj(4).Put("x1", ((V)(0D))).Put("y1", ((V)(0D))).Put("x2", ((V)(0D))).Put("y2", ((V)(1D))).V);
sticks_4774 = InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _ic[1314], Fn((V _arrowThis4959, int _argc4953, V _a4955, V _a4956, V _a4957, V _a4958, V[] _rest4954) => {
return Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", (Truthy(InvokeC(CK_4754, "startsWith", ref _ic[1313], ((V)("url")))) ? ck_4773 : CK_4754)).V, SG_4770);
}, 0, "", true));
return NewObj(29).Put("EL", ((V)(EL_4743))).Put("O", O_4744).Put("rT", rT_4749).Put("Y0", Y0_4747).Put("Y1", Y1_4748).Put("YR", Y0_4747).Put("YB", Add(Y0_4747, ((V)(0.3)))).Put("R0", Call(rT_4749, V.Undef, Y0_4747)).Put("sh", sh_4755).Put("bd", bd_4756).Put("rm", rm_4757).Put("rimB", rimB_4758).Put("rimI", rimI_4759).Put("broth", broth_4760).Put("FG", FG_4761).Put("TG", TG_4762).Put("rimF", rimF_4763).Put("rimL", rimL_4764).Put("FL", FL_4765).Put("SP", SP_4767).Put("NS", NS_4769).Put("SG", SG_4770).Put("hang", hang_4771).Put("hang2", hang2_4772).Put("sticks", sticks_4774).Put("rx", ((V)(34D))).Put("ya", ((V)(55D))).Put("yb", ((V)(86D))).Put("zE", Fn((V _arrowThis4968, int _argc4960, V dx_4966, V dy_4967, V _a4964, V _a4965, V[] _rest4961) => {
V r_4969 = default;
r_4969 = Call(rT_4749, V.Undef, Add(GetC(S_4742, "HY", ref _ic[1315]), dy_4967));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_4969) * ToNum(r_4969)) - (ToNum(dx_4966) * ToNum(dx_4966))))) + 0.3)));
return default;
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self4970, int _argc4971, V B_4977, V D_4978, V _a4975, V _a4976, V[] _rest4972) => {
V Z3_4979 = default;
V set_4980 = default;
V EL_4981 = default;
V rT_4982 = default;
V YR_4983 = default;
V YB_4984 = default;
V R0_4985 = default;
V PE_4986 = default;
V slurp_4987 = default;
V lid_4988 = default;
V ts_4989 = default;
V RP_4990 = default;
V ring_4991 = default;
V hp_4992 = default;
V A_4993 = default;
double yS_4994 = 0;
double hS_4995 = 0;
V rS_4996 = default;
double nS_4997 = 0;
double wS_4998 = 0;
double q_4999 = 0;
V SPI_5000 = default;
JsStrBuf rd_5001 = null;
V zOf_5002 = default;
V L_5003 = default;
V zt_5004 = default;
double ze_5005 = 0;
double lf_5006 = 0;
double dp_5007 = 0;
V T_5008 = default;
V E_5009 = default;
V tips_5010 = default;
JsStrBuf hd_5011 = null;
V FA_5012 = default;
if (_self4970.IsNullish) _self4970 = GlobalV;
{ V _t5013 = D_4978;
if (_t5013.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5013));
{ V _t5014 = Get(_t5013, "Z3");
Z3_4979 = _t5014; }
{ V _t5015 = Get(_t5013, "set");
set_4980 = _t5015; } }
{ V _t5016 = B_4977;
if (_t5016.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5016));
{ V _t5017 = Get(_t5016, "EL");
EL_4981 = _t5017; }
{ V _t5018 = Get(_t5016, "rT");
rT_4982 = _t5018; }
{ V _t5019 = Get(_t5016, "YR");
YR_4983 = _t5019; }
{ V _t5020 = Get(_t5016, "YB");
YB_4984 = _t5020; }
{ V _t5021 = Get(_t5016, "R0");
R0_4985 = _t5021; } }
PE_4986 = Call(PEf_50, V.Undef, D_4978, EL_4981, rT_4982);
slurp_4987 = Call(clamp_12, V.Undef, InvokeC(D_4978, "bv", ref _ic[1317], ((V)("slurp"))), ((V)(0D)), ((V)(1.2)));
lid_4988 = Call(clamp_12, V.Undef, InvokeC(D_4978, "bv", ref _ic[1319], ((V)("lid"))), ((V)((-1D))), ((V)(1.2)));
ts_4989 = GetC(D_4978, "ts", ref _ic[1320]);
RP_4990 = Fn((V _arrowThis5031, int _argc5022, V r_5028, V y_5029, V f_5030, V _a5027, V[] _rest5023) => {
return Call(PE_4986, V.Undef, ((V)((50D + (ToNum(r_5028) * FdLibm.Sin(ToNum(f_5030)))))), y_5029, ((V)((ToNum(r_5028) * FdLibm.Cos(ToNum(f_5030))))));
}, 3, "", true);
ring_4991 = Fn((V _arrowThis5041, int _argc5032, V r_5038, V y_5039, V n_5040, V _a5037, V[] _rest5033) => {
return Array_from(NewObj(1).Put("length", n_5040).V, Fn((V _arrowThis5050, int _argc5042, V __5048, V i_5049, V _a5046, V _a5047, V[] _rest5043) => {
return Call(RP_4990, V.Undef, r_5038, y_5039, ((V)(((ToNum(i_5049) / ToNum(n_5040)) * TAU_9))));
}, 2, "", true));
}, 3, "", true);
hp_4992 = Arr();
{
double i_5051 = 0;
i_5051 = 0D;
while (true) {
if (!((i_5051 <= 16D))) break;
V y_5053 = default;
y_5053 = Add(GetC(B_4977, "Y0", ref _ic[1321]), ((V)((((ToNum(GetC(B_4977, "Y1", ref _ic[1322])) - ToNum(GetC(B_4977, "Y0", ref _ic[1323]))) * i_5051) / 16D))));
InvokeC(Call(ring_4991, V.Undef, Call(rT_4982, V.Undef, y_5053), y_5053, ((V)(28D))), "forEach", ref _ic[1325], Fn((V _arrowThis5061, int _argc5054, V p_5060, V _a5057, V _a5058, V _a5059, V[] _rest5055) => {
return InvokeC(hp_4992, "push", ref _ic[1324], p_5060);
}, 1, "", true));
i_5051++;
}
}
Set(B_4977, "d", InvokeC(D_4978, "hull", ref _ic[1326], hp_4992));
Call(set_4980, V.Undef, GetC(B_4977, "sh", ref _ic[1327]), ((V)("d")), GetC(B_4977, "d", ref _ic[1328]));
A_4993 = InvokeC(GetC(SN_45, "h", ref _ic[1329]), "frontArc", ref _ic[1330], D_4978, ((V)(34D)), ((V)(58D)), ((V)(72D)));
if (GtN(GetC(A_4993, "length", ref _ic[1331]), 1D)) {
Call(set_4980, V.Undef, GetC(B_4977, "bd", ref _ic[1332]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(InvokeC(A_4993, "map", ref _ic[1336], Fn((V _arrowThis5077, int _argc5070, V f_5076, V _a5073, V _a5074, V _a5075, V[] _rest5071) => {
return Call(RP_4990, V.Undef, Add(Call(rT_4982, V.Undef, ((V)(55.4))), ((V)(0.05))), ((V)(55.4)), f_5076);
}, 1, "", true)), "concat", ref _ic[1337], InvokeC(InvokeC(InvokeC(A_4993, "slice", ref _ic[1333]), "reverse", ref _ic[1334]), "map", ref _ic[1335], Fn((V _arrowThis5069, int _argc5062, V f_5068, V _a5065, V _a5066, V _a5067, V[] _rest5063) => {
return Call(RP_4990, V.Undef, Add(Call(rT_4982, V.Undef, ((V)(57.1))), ((V)(0.05))), ((V)(57.1)), f_5068);
}, 1, "", true)))));
} else {
Call(set_4980, V.Undef, GetC(B_4977, "bd", ref _ic[1338]), ((V)("d")), ((V)("M0 0")));
}
yS_4994 = 58.8;
hS_4995 = 4D;
rS_4996 = Add(Call(rT_4982, V.Undef, ((V)((yS_4994 + (hS_4995 / 2D))))), ((V)(0.08)));
nS_4997 = Round(((TAU_9 * ToNum(rS_4996)) / 7.4));
wS_4998 = (TAU_9 / nS_4997);
q_4999 = 0.82;
SPI_5000 = Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(0D)), ((V)(0D))), Arr(((V)(q_4999)), ((V)(0D))), Arr(((V)(q_4999)), ((V)(0.8))), Arr(((V)((q_4999 * 0.25))), ((V)(0.8))), Arr(((V)((q_4999 * 0.25))), ((V)(0.3))), Arr(((V)((q_4999 * 0.62))), ((V)(0.3))), Arr(((V)((q_4999 * 0.62))), ((V)(0.55))));
rd_5001 = JsStrBuf.Local("");
{
double i_5078 = 0;
i_5078 = 0D;
while (true) {
if (!((i_5078 < nS_4997))) break;
double f0_5080 = 0;
double fm_5081 = 0;
f0_5080 = ((i_5078 - 0.41) * wS_4998);
fm_5081 = (f0_5080 + (0.41 * wS_4998));
if (LtN(Invoke(D_4978, "facing", ((V)((50D + (ToNum(rS_4996) * FdLibm.Sin(fm_5081))))), ((V)(yS_4994)), ((V)((ToNum(rS_4996) * FdLibm.Cos(fm_5081)))), ((V)(FdLibm.Sin(fm_5081))), ((V)(0D)), ((V)(FdLibm.Cos(fm_5081)))), 0.08)) {
goto _cont5079;
}
rd_5001.S("M").V(InvokeC(InvokeC(SPI_5000, "map", ref _ic[1339], Fn((V _arrowThis5093, int _argc5082, V _a5084, V _a5085, V _a5086, V _a5087, V[] _rest5083) => {
double f_5094 = 0;
double y_5095 = 0;
V r_5096 = default;
V u_5090 = default;
V v_5092 = default;
{ V _t5088 = ListOf(_a5084);
{ V _t5089 = GetIdx(_t5088, 0D);
u_5090 = _t5089; }
{ V _t5091 = GetIdx(_t5088, 1D);
v_5092 = _t5091; }
}
f_5094 = (f0_5080 + (ToNum(u_5090) * wS_4998));
y_5095 = (yS_4994 + (ToNum(v_5092) * hS_4995));
r_5096 = Add(Call(rT_4982, V.Undef, ((V)(y_5095))), ((V)(0.08)));
return Call(pt_15, V.Undef, Call(RP_4990, V.Undef, r_5096, ((V)(y_5095)), ((V)(f_5094))));
return default;
}, 1, "", true)), "join", ref _ic[1340], ((V)("L"))));
_cont5079: ;
i_5078++;
}
}
Call(set_4980, V.Undef, GetC(B_4977, "rm", ref _ic[1341]), ((V)("d")), (((V)(rd_5001.Str)) is var _t5097 && Truthy(_t5097) ? _t5097 : ((V)("M0 0"))));
Call(set_4980, V.Undef, GetC(B_4977, "rimB", ref _ic[1342]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_4991, V.Undef, ((V)(37D)), YR_4983, ((V)(56D)))));
Call(set_4980, V.Undef, GetC(B_4977, "rimI", ref _ic[1343]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_4991, V.Undef, ((V)(35.2)), Add(YR_4983, ((V)(0.1))), ((V)(56D)))));
Call(set_4980, V.Undef, GetC(B_4977, "broth", ref _ic[1344]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_4991, V.Undef, ((V)(33.6)), YB_4984, ((V)(56D)))));
zOf_5002 = Fn((V _arrowThis5105, int _argc5098, V y_5104, V _a5101, V _a5102, V _a5103, V[] _rest5099) => {
return Add(((V)(((ToNum(y_5104) - ToNum(YB_4984)) / ToNum(EL_4981)))), R0_4985);
}, 1, "", true);
InvokeC(GetC(B_4977, "FL", ref _ic[1346]), "forEach", ref _ic[1347], Fn((V _arrowThis5113, int _argc5106, V o_5112, V _a5109, V _a5110, V _a5111, V[] _rest5107) => {
return Call(set_4980, V.Undef, GetC(o_5112, "e", ref _ic[1345]), ((V)("d")), Call(decD_26, V.Undef, o_5112, Fn((V _arrowThis5122, int _argc5114, V x_5120, V y_5121, V _a5118, V _a5119, V[] _rest5115) => {
return Call(PE_4986, V.Undef, x_5120, YB_4984, Call(zOf_5002, V.Undef, y_5121));
}, 2, "", true)));
}, 1, "", true));
L_5003 = Arr();
InvokeC(GetC(B_4977, "SP", ref _ic[1368]), "forEach", ref _ic[1369], Fn((V _arrowThis5130, int _argc5123, V sp_5129, V _a5126, V _a5127, V _a5128, V[] _rest5124) => {
Tup A3_5131 = default;
Tup C_5132 = default;
Tup cy_5133 = default;
V kx_5134 = default;
double ky_5135 = 0;
double sy_5136 = 0;
double oy_5137 = 0;
A3_5131 = new Tup(Add(GetC(sp_5129, "ax", ref _ic[1348]), ((V)(((ToNum(GetC(D_4978, "ox", ref _ic[1349])) * 0.05) * ToNum(GetC(sp_5129, "lag", ref _ic[1350])))))), YB_4984, Call(zOf_5002, V.Undef, GetC(sp_5129, "ay", ref _ic[1351])));
C_5132 = CallT(PE_4986, V.Undef, A3_5131.Get(0), A3_5131.Get(1), A3_5131.Get(2));
cy_5133 = CallT(PE_4986, V.Undef, A3_5131.Get(0), Add(A3_5131.Get(1), ((V)(1D))), A3_5131.Get(2));
kx_5134 = GetC(D_4978, "kS", ref _ic[1352]);
ky_5135 = Hypot((ToNum(cy_5133.Get(0)) - ToNum(C_5132.Get(0))), (ToNum(cy_5133.Get(1)) - ToNum(C_5132.Get(1))));
sy_5136 = (SEqS(GetC(sp_5129, "n", ref _ic[1353]), "heap") ? (1D - (0.1 * ToNum(slurp_4987))) : 1D);
oy_5137 = (((-ToNum(GetC(D_4978, "oy", ref _ic[1354]))) * 0.08) * ToNum(GetC(sp_5129, "lag", ref _ic[1355])));
InvokeC(GetC(sp_5129, "D", ref _ic[1359]), "forEach", ref _ic[1360], Fn((V _arrowThis5145, int _argc5138, V o_5144, V _a5141, V _a5142, V _a5143, V[] _rest5139) => {
return Call(set_4980, V.Undef, GetC(o_5144, "e", ref _ic[1356]), ((V)("d")), Call(decD_26, V.Undef, o_5144, FnTup((V _arrowThis5154, int _argc5146, V x_5152, V y_5153, V _a5150, V _a5151, V[] _rest5147) => {
return new Tup(Add(C_5132.Get(0), ((V)(((ToNum(x_5152) - ToNum(GetC(sp_5129, "ax", ref _ic[1357]))) * ToNum(kx_5134))))), Add(Add(C_5132.Get(1), ((V)((((ToNum(y_5153) - ToNum(GetC(sp_5129, "ay", ref _ic[1358]))) * ky_5135) * sy_5136)))), ((V)(oy_5137))));
}, 2, "", true)));
}, 1, "", true));
if (Truthy(GetC(sp_5129, "sl", ref _ic[1361]))) {
Tup top_5155 = default;
top_5155 = new Tup(C_5132.Get(0), ((V)((ToNum(C_5132.Get(1)) - ((9D * ky_5135) * sy_5136)))));
InvokeC(GetC(sp_5129, "sl", ref _ic[1363]), "forEach", ref _ic[1364], Fn((V _arrowThis5164, int _argc5156, V e_5162, V j_5163, V _a5160, V _a5161, V[] _rest5157) => {
JsStrBuf d_5165 = null;
d_5165 = JsStrBuf.Local("");
if (GtN(slurp_4987, 0.03)) {
double h_5166 = 0;
V x0_5167 = default;
h_5166 = (13D * ToNum(slurp_4987));
x0_5167 = Add(top_5155.Get(0), ((V)((((ToNum(j_5163) - 1D) * 3.2) * ToNum(kx_5134)))));
{
double i_5168 = 0;
i_5168 = 0D;
while (true) {
if (!((i_5168 <= 14D))) break;
double u_5170 = 0;
u_5170 = (i_5168 / 14D);
d_5165.S((NumTruthy(i_5168) ? "L" : "M")).N(H100(ToNum(Add(x0_5167, ((V)(((1.1 * ToNum(kx_5134)) * FdLibm.Sin((((u_5170 * 9D) + (ToNum(j_5163) * 2.1)) + (ToNum(ts_4989) * 9D)))))))))).S(" ").N(H100((ToNum(top_5155.Get(1)) - ((h_5166 * u_5170) * ky_5135))));
i_5168++;
}
}
}
Call(set_4980, V.Undef, e_5162, ((V)("d")), (((V)(d_5165.Str)) is var _t5171 && Truthy(_t5171) ? _t5171 : ((V)("M0 0"))));
Call(set_4980, V.Undef, GetK(GetC(sp_5129, "sl2", ref _ic[1362]), j_5163), ((V)("d")), (((V)(d_5165.Str)) is var _t5172 && Truthy(_t5172) ? _t5172 : ((V)("M0 0"))));
return default;
}, 2, "", true));
}
InvokeC(L_5003, "push", ref _ic[1367], NewObj(3).Put("id", GetC(sp_5129, "n", ref _ic[1365])).Put("e", GetC(sp_5129, "g", ref _ic[1366])).Put("z", Call(Z3_4979, V.Undef, A3_5131.Get(0), A3_5131.Get(1), A3_5131.Get(2))).V);
return default;
}, 1, "", true));
InvokeC(GetC(B_4977, "NS", ref _ic[1380]), "forEach", ref _ic[1381], Fn((V _arrowThis5180, int _argc5173, V sh_5179, V _a5176, V _a5177, V _a5178, V[] _rest5174) => {
V z_5181 = default;
double sw_5182 = 0;
z_5181 = Call(zOf_5002, V.Undef, GetC(sh_5179, "yb", ref _ic[1370]));
sw_5182 = H387(((-ToNum(GetC(D_4978, "ox", ref _ic[1371]))) * 0.05), (-0.6), 0.6);
InvokeC(GetC(sh_5179, "D", ref _ic[1374]), "forEach", ref _ic[1375], Fn((V _arrowThis5190, int _argc5183, V o_5189, V _a5186, V _a5187, V _a5188, V[] _rest5184) => {
return Call(set_4980, V.Undef, GetC(o_5189, "e", ref _ic[1372]), ((V)("d")), Call(decD_26, V.Undef, o_5189, Fn((V _arrowThis5199, int _argc5191, V x_5197, V y_5198, V _a5195, V _a5196, V[] _rest5192) => {
double up_5200 = 0;
up_5200 = (Max(0D, (ToNum(GetC(sh_5179, "yb", ref _ic[1373])) - ToNum(y_5198))) / 20D);
return Call(PE_4986, V.Undef, Add(x_5197, ((V)(((sw_5182 * up_5200) * 5D)))), ((V)(((ToNum(y_5198) - (ToNum(EL_4981) * (ToNum(z_5181) - ToNum(R0_4985)))) + ((up_5200 * up_5200) * 0.3)))), ((V)((ToNum(z_5181) - (up_5200 * 1.5)))));
return default;
}, 2, "", true)));
}, 1, "", true));
InvokeC(L_5003, "push", ref _ic[1379], NewObj(3).Put("id", GetC(sh_5179, "n", ref _ic[1376])).Put("e", GetC(sh_5179, "g", ref _ic[1377])).Put("z", ((V)((ToNum(Call(Z3_4979, V.Undef, GetC(sh_5179, "cx", ref _ic[1378]), ((V)((ToNum(YB_4984) - 8D))), z_5181)) - 4D)))).V);
return default;
}, 1, "", true));
zt_5004 = Call(zOf_5002, V.Undef, ((V)(46.4)));
ze_5005 = (ToNum(zt_5004) - 9D);
lf_5006 = Max(0D, ToNum(lid_4988));
dp_5007 = Min(0D, ToNum(lid_4988));
T_5008 = Arr(Arr(((V)(53.8)), ((V)(39.6))), Arr(((V)(56.8)), ((V)(41.2))));
E_5009 = Arr(Arr(((V)(88.6)), ((V)(13.4))), Arr(((V)(92.4)), ((V)(17.4))));
tips_5010 = Arr();
InvokeC(GetC(B_4977, "sticks", ref _ic[1385]), "forEach", ref _ic[1386], Fn((V _arrowThis5209, int _argc5201, V e_5207, V i_5208, V _a5205, V _a5206, V[] _rest5202) => {
V t3_5210 = default;
Tup e3_5211 = default;
Tup a_5212 = default;
Tup b_5213 = default;
double dx_5214 = 0;
double dy_5215 = 0;
V l_5216 = default;
double nx_5217 = 0;
double ny_5218 = 0;
double w0_5219 = 0;
double w1_5220 = 0;
t3_5210 = Arr(((V)((ToNum(GetIdx(GetK(T_5008, i_5208), 0D)) - (2D * lf_5006)))), ((V)((((ToNum(GetIdx(GetK(T_5008, i_5208), 1D)) - (ToNum(EL_4981) * (ToNum(zt_5004) - ToNum(R0_4985)))) - (11D * lf_5006)) - (2.5 * dp_5007)))), zt_5004);
e3_5211 = new Tup(((V)(((ToNum(GetIdx(GetK(E_5009, i_5208), 0D)) - (5D * lf_5006)) + (2D * dp_5007)))), ((V)((((ToNum(GetIdx(GetK(E_5009, i_5208), 1D)) - (ToNum(EL_4981) * (ze_5005 - ToNum(R0_4985)))) - (8D * lf_5006)) - (3D * dp_5007)))), ((V)(ze_5005)));
a_5212 = CallT(PE_4986, V.Undef, GetIdx(t3_5210, 0D), GetIdx(t3_5210, 1D), GetIdx(t3_5210, 2D));
b_5213 = CallT(PE_4986, V.Undef, e3_5211.Get(0), e3_5211.Get(1), e3_5211.Get(2));
dx_5214 = (ToNum(b_5213.Get(0)) - ToNum(a_5212.Get(0)));
dy_5215 = (ToNum(b_5213.Get(1)) - ToNum(a_5212.Get(1)));
l_5216 = (((V)(Hypot(dx_5214, dy_5215))) is var _t5221 && Truthy(_t5221) ? _t5221 : ((V)(1D)));
nx_5217 = ((-dy_5215) / ToNum(l_5216));
ny_5218 = (dx_5214 / ToNum(l_5216));
w0_5219 = (0.72 * ToNum(GetC(D_4978, "kS", ref _ic[1382])));
w1_5220 = (1.15 * ToNum(GetC(D_4978, "kS", ref _ic[1383])));
InvokeC(tips_5010, "push", ref _ic[1384], t3_5210);
Call(set_4980, V.Undef, e_5207, ((V)("d")), Call(polyD_16, V.Undef, Arr(Arr(Add(a_5212.Get(0), ((V)((nx_5217 * w0_5219)))), Add(a_5212.Get(1), ((V)((ny_5218 * w0_5219))))), Arr(Add(b_5213.Get(0), ((V)((nx_5217 * w1_5220)))), Add(b_5213.Get(1), ((V)((ny_5218 * w1_5220))))), Arr(((V)((ToNum(b_5213.Get(0)) - (nx_5217 * w1_5220)))), ((V)((ToNum(b_5213.Get(1)) - (ny_5218 * w1_5220))))), Arr(((V)((ToNum(a_5212.Get(0)) - (nx_5217 * w0_5219)))), ((V)((ToNum(a_5212.Get(1)) - (ny_5218 * w0_5219))))))));
return default;
}, 2, "", true));
hd_5011 = JsStrBuf.Local("");
if ((lf_5006 > 0.04)) {
Tup m3_5222 = default;
Tup b3_5223 = default;
m3_5222 = new Tup(((V)((ToNum(Add(GetIdx(GetIdx(tips_5010, 0D), 0D), GetIdx(GetIdx(tips_5010, 1D), 0D))) / 2D))), ((V)(((ToNum(Add(GetIdx(GetIdx(tips_5010, 0D), 1D), GetIdx(GetIdx(tips_5010, 1D), 1D))) / 2D) + 0.6))), zt_5004);
b3_5223 = new Tup(((V)(48D)), ((V)((ToNum(YB_4984) - 8D))), Add(zt_5004, ((V)(3D))));
{
double j_5224 = 0;
j_5224 = 0D;
while (true) {
if (!((j_5224 < 4D))) break;
V Q_5226 = default;
Q_5226 = Arr();
{
double i_5227 = 0;
i_5227 = 0D;
while (true) {
if (!((i_5227 <= 16D))) break;
double u_5229 = 0;
V x_5230 = default;
V y_5231 = default;
V z_5232 = default;
u_5229 = (i_5227 / 16D);
x_5230 = Add(Add(Add(m3_5222.Get(0), ((V)(((ToNum(b3_5223.Get(0)) - ToNum(m3_5222.Get(0))) * u_5229)))), ((V)((((j_5224 - 1.5) * 1.1) * u_5229)))), ((V)(((1.2 * FdLibm.Sin((((u_5229 * 10D) + (j_5224 * 1.9)) + (ToNum(ts_4989) * 4D)))) * FdLibm.Sin((u_5229 * System.Math.PI))))));
y_5231 = Add(m3_5222.Get(1), ((V)(((ToNum(b3_5223.Get(1)) - ToNum(m3_5222.Get(1))) * u_5229))));
z_5232 = Add(m3_5222.Get(2), ((V)(((ToNum(b3_5223.Get(2)) - ToNum(m3_5222.Get(2))) * u_5229))));
InvokeC(Q_5226, "push", ref _ic[1387], Call(PE_4986, V.Undef, x_5230, y_5231, z_5232));
i_5227++;
}
}
hd_5011.V(Call(runs_21, V.Undef, Q_5226, InvokeC(Q_5226, "map", ref _ic[1388], Fn((V _arrowThis5239, int _argc5233, V _a5235, V _a5236, V _a5237, V _a5238, V[] _rest5234) => {
return (true ? V.True : V.False);
}, 0, "", true))));
j_5224++;
}
}
}
Call(set_4980, V.Undef, GetC(B_4977, "hang", ref _ic[1389]), ((V)("d")), (((V)(hd_5011.Str)) is var _t5240 && Truthy(_t5240) ? _t5240 : ((V)("M0 0"))));
Call(set_4980, V.Undef, GetC(B_4977, "hang2", ref _ic[1390]), ((V)("d")), (((V)(hd_5011.Str)) is var _t5241 && Truthy(_t5241) ? _t5241 : ((V)("M0 0"))));
InvokeC(L_5003, "push", ref _ic[1392], NewObj(3).Put("id", ((V)("st"))).Put("e", GetC(B_4977, "SG", ref _ic[1391])).Put("z", Add(Call(Z3_4979, V.Undef, ((V)(70D)), ((V)((ToNum(YB_4984) - 12D))), zt_5004), ((V)(1D)))).V);
InvokeC(L_5003, "sort", ref _ic[1395], Fn((V _arrowThis5250, int _argc5242, V a_5248, V b_5249, V _a5246, V _a5247, V[] _rest5243) => {
return ((V)((ToNum(GetC(a_5248, "z", ref _ic[1393])) - ToNum(GetC(b_5249, "z", ref _ic[1394])))));
}, 2, "", true));
InvokeC(SN_45, "order", ref _ic[1397], GetC(B_4977, "TG", ref _ic[1396]), L_5003);
FA_5012 = InvokeC(GetC(SN_45, "h", ref _ic[1398]), "frontArc", ref _ic[1399], D_4978, ((V)(37D)), YR_4983, ((V)(72D)));
Call(set_4980, V.Undef, GetC(B_4977, "rimF", ref _ic[1400]), ((V)("d")), (GtN(GetC(FA_5012, "length", ref _ic[1406]), 1D) ? Call(polyW_18, V.Undef, InvokeC(InvokeC(FA_5012, "map", ref _ic[1404], Fn((V _arrowThis5266, int _argc5259, V f_5265, V _a5262, V _a5263, V _a5264, V[] _rest5260) => {
return Call(RP_4990, V.Undef, ((V)(37.2)), YR_4983, f_5265);
}, 1, "", true)), "concat", ref _ic[1405], InvokeC(InvokeC(InvokeC(FA_5012, "slice", ref _ic[1401]), "reverse", ref _ic[1402]), "map", ref _ic[1403], Fn((V _arrowThis5258, int _argc5251, V f_5257, V _a5254, V _a5255, V _a5256, V[] _rest5252) => {
return Call(RP_4990, V.Undef, ((V)(33.4)), YB_4984, f_5257);
}, 1, "", true)))) : ((V)("M0 0"))));
Call(set_4980, V.Undef, GetC(B_4977, "rimL", ref _ic[1407]), ((V)("d")), (GtN(GetC(FA_5012, "length", ref _ic[1410]), 1D) ? Call(runs_21, V.Undef, InvokeC(FA_5012, "map", ref _ic[1408], Fn((V _arrowThis5274, int _argc5267, V f_5273, V _a5270, V _a5271, V _a5272, V[] _rest5268) => {
return Call(RP_4990, V.Undef, ((V)(36.3)), ((V)((ToNum(YR_4983) - 0.05))), f_5273);
}, 1, "", true)), InvokeC(FA_5012, "map", ref _ic[1409], Fn((V _arrowThis5281, int _argc5275, V _a5277, V _a5278, V _a5279, V _a5280, V[] _rest5276) => {
return (true ? V.True : V.False);
}, 0, "", true))) : ((V)("M0 0"))));
return default;
}, 2, "draw", false)).V);
Set(MODELS_44, "flossie", NewObj(2).Put("setup", Fn((V _self5282, int _argc5283, V S_5289, V _a5286, V _a5287, V _a5288, V[] _rest5284) => {
V sk_5290 = default;
V C_5291 = default;
double R_5292 = 0;
V pf_5293 = default;
V PF_5294 = default;
V BF_5295 = default;
V fP_5296 = default;
V fB_5297 = default;
V st_5298 = default;
V stick_5299 = default;
V sts_5300 = default;
V BG_5301 = default;
V FG_5302 = default;
V sP_5303 = default;
V sB_5304 = default;
V PU_5305 = default;
double n_5306 = 0;
V wisp_5307 = default;
V wisp2_5308 = default;
V spk_5309 = default;
if (_self5282.IsNullish) _self5282 = GlobalV;
{ V _t5310 = S_5289;
if (_t5310.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5310));
{ V _t5311 = Get(_t5310, "sk");
sk_5290 = _t5311; } }
C_5291 = Arr(((V)(50D)), ((V)(51D)));
R_5292 = 28D;
pf_5293 = InvokeC(S_5289, "hide", ref _ic[1416], Fn((V _arrowThis5319, int _argc5312, V q_5318, V _a5315, V _a5316, V _a5317, V[] _rest5313) => {
return (((GetC(q_5318, "inBody", ref _ic[1411]) is var _t5320 && !Truthy(_t5320) ? _t5320 : (SEqS(GetC(q_5318, "tag", ref _ic[1412]), "circle") ? V.True : V.False)) is var _t5321 && !Truthy(_t5321) ? _t5321 : (!SEq(q_5318, GetC(S_5289, "sk", ref _ic[1413])) ? V.True : V.False)) is var _t5322 && !Truthy(_t5322) ? _t5322 : InvokeC(NewRegExp(RX2, "^url", ""), "test", ref _ic[1415], InvokeC(S_5289, "f", ref _ic[1414], q_5318)));
}, 1, "", true));
PF_5294 = (InvokeC(pf_5293, "find", ref _ic[1421], Fn((V _arrowThis5330, int _argc5323, V q_5329, V _a5326, V _a5327, V _a5328, V[] _rest5324) => {
return (InvokeC(NewRegExp(RX13, "#p_", ""), "test", ref _ic[1418], InvokeC(S_5289, "f", ref _ic[1417], q_5329)) is var _t5331 && Truthy(_t5331) ? _t5331 : InvokeC(NewRegExp(RX14, "url\\(#p", ""), "test", ref _ic[1420], InvokeC(S_5289, "f", ref _ic[1419], q_5329)));
}, 1, "", true)) is var _t5332 && Truthy(_t5332) ? _t5332 : NewObj(0).V);
BF_5295 = (InvokeC(pf_5293, "find", ref _ic[1424], Fn((V _arrowThis5340, int _argc5333, V q_5339, V _a5336, V _a5337, V _a5338, V[] _rest5334) => {
return InvokeC(NewRegExp(RX15, "url\\(#b", ""), "test", ref _ic[1423], InvokeC(S_5289, "f", ref _ic[1422], q_5339));
}, 1, "", true)) is var _t5341 && Truthy(_t5341) ? _t5341 : NewObj(0).V);
fP_5296 = (Truthy(GetC(PF_5294, "e", ref _ic[1426])) ? InvokeC(S_5289, "f", ref _ic[1425], PF_5294) : ((V)("#ffbede")));
fB_5297 = (Truthy(GetC(BF_5295, "e", ref _ic[1428])) ? InvokeC(S_5289, "f", ref _ic[1427], BF_5295) : ((V)("#b8e0ff")));
st_5298 = GetIdx(InvokeC(S_5289, "hide", ref _ic[1432], Fn((V _arrowThis5349, int _argc5342, V q_5348, V _a5345, V _a5346, V _a5347, V[] _rest5343) => {
return (GetC(q_5348, "inBody", ref _ic[1429]) is var _t5350 && !Truthy(_t5350) ? _t5350 : InvokeC(NewRegExp(RX16, "^M46 74", ""), "test", ref _ic[1431], InvokeC(S_5289, "d", ref _ic[1430], q_5348)));
}, 1, "", true)), 0D);
InvokeC(S_5289, "hide", ref _ic[1437], Fn((V _arrowThis5358, int _argc5351, V q_5357, V _a5354, V _a5355, V _a5356, V[] _rest5352) => {
return (GetC(q_5357, "inBody", ref _ic[1433]) is var _t5359 && !Truthy(_t5359) ? _t5359 : (((SEqS(InvokeC(S_5289, "s", ref _ic[1434], q_5357), "#ff8ac4") || SEqS(InvokeC(S_5289, "s", ref _ic[1435], q_5357), "#ffffff")) || SEqS(InvokeC(S_5289, "s", ref _ic[1436], q_5357), "#b8e0ff")) ? V.True : V.False));
}, 1, "", true));
InvokeC(S_5289, "hide", ref _ic[1442], Fn((V _arrowThis5367, int _argc5360, V q_5366, V _a5363, V _a5364, V _a5365, V[] _rest5361) => {
return ((((!(Truthy(GetC(q_5366, "inBody", ref _ic[1438]))) && SEqS(GetC(q_5366, "tag", ref _ic[1439]), "path")) && SEqS(GetC(q_5366, "role", ref _ic[1440]), "face")) && LtN(GetC(q_5366, "cy", ref _ic[1441]), 40D)) ? V.True : V.False);
}, 1, "", true));
stick_5299 = Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", (Truthy(st_5298) ? InvokeC(S_5289, "f", ref _ic[1443], st_5298) : ((V)("#ffffff")))).V, GetC(S_5289, "gB", ref _ic[1444]));
sts_5300 = Call(el_14, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ff8ac4"))).Put("stroke-width", ((V)(1.3))).Put("stroke-linecap", ((V)("round"))).V, GetC(S_5289, "gB", ref _ic[1445]));
BG_5301 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, GetC(S_5289, "gB", ref _ic[1446]));
FG_5302 = InvokeC(S_5289, "g", ref _ic[1447]);
sP_5303 = InvokeC(S_5289, "rgrad", ref _ic[1448], ((V)("flp")), Arr(Arr(((V)(0D)), ((V)("#fff3f9"))), Arr(((V)(0.55)), ((V)("#ffcbe5"))), Arr(((V)(1D)), ((V)("#f7afd3")))), NewObj(3).Put("cx", ((V)("42%"))).Put("cy", ((V)("36%"))).Put("r", ((V)("68%"))).V);
sB_5304 = InvokeC(S_5289, "rgrad", ref _ic[1449], ((V)("flb")), Arr(Arr(((V)(0D)), ((V)("#f4fbff"))), Arr(((V)(0.55)), ((V)("#cbe8ff"))), Arr(((V)(1D)), ((V)("#a6d2f6")))), NewObj(3).Put("cx", ((V)("42%"))).Put("cy", ((V)("36%"))).Put("r", ((V)("68%"))).V);
PU_5305 = Arr();
n_5306 = 34D;
{
double i_5368 = 0;
i_5368 = 0D;
while (true) {
if (!((i_5368 < n_5306))) break;
double yy_5370 = 0;
double rr_5371 = 0;
double a_5372 = 0;
double dx_5373 = 0;
double dz_5374 = 0;
double dy_5375 = 0;
yy_5370 = (1D - ((2D * (i_5368 + 0.5)) / n_5306));
rr_5371 = System.Math.Sqrt((1D - (yy_5370 * yy_5370)));
a_5372 = (i_5368 * 2.39996);
dx_5373 = (rr_5371 * FdLibm.Cos(a_5372));
dz_5374 = (rr_5371 * FdLibm.Sin(a_5372));
dy_5375 = (-yy_5370);
if (((dz_5374 > 0.3) && (dy_5375 > (-0.55)))) {
goto _cont5369;
}
if ((dy_5375 > 0.8)) {
goto _cont5369;
}
InvokeC(PU_5305, "push", ref _ic[1450], NewObj(5).Put("d", Arr(((V)(dx_5373)), ((V)(dy_5375)), ((V)(dz_5374)))).Put("rho", ((V)(((R_5292 - 3D) + (ToNum(Call(rnd_22, V.Undef, ((V)(i_5368)))) * 3D))))).Put("r", ((V)((10D + (ToNum(Call(rnd_22, V.Undef, ((V)((i_5368 * 3D))))) * 4D))))).Put("c", (((i_5368 % 3D) == 1D) ? sB_5304 : sP_5303)).Put("id", ((V)(JsStrBuf.Begin().S("u").N(i_5368).End()))).V);
_cont5369: ;
i_5368++;
}
}
InvokeC(PU_5305, "forEach", ref _ic[1452], Fn((V _arrowThis5383, int _argc5376, V o_5382, V _a5379, V _a5380, V _a5381, V[] _rest5377) => {
Set(o_5382, "e", Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", GetC(o_5382, "c", ref _ic[1451])).V, BG_5301));
return default;
}, 1, "", true));
wisp_5307 = InvokeC(S_5289, "path", ref _ic[1453], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1.4))).Put("opacity", ((V)(0.55))).Put("stroke-linecap", ((V)("round"))).V);
wisp2_5308 = InvokeC(S_5289, "path", ref _ic[1454], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#b8e0ff"))).Put("stroke-width", ((V)(1.8))).Put("opacity", ((V)(0.85))).Put("stroke-linecap", ((V)("round"))).V);
spk_5309 = InvokeC(S_5289, "path", ref _ic[1455], NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.95))).V);
return NewObj(15).Put("C", C_5291).Put("R", ((V)(R_5292))).Put("PU", PU_5305).Put("BG", BG_5301).Put("FG", FG_5302).Put("stick", stick_5299).Put("sts", sts_5300).Put("wisp", wisp_5307).Put("wisp2", wisp2_5308).Put("spk", spk_5309).Put("rx", ((V)(28D))).Put("ya", ((V)(30D))).Put("yb", ((V)(76D))).Put("rT", Fn((V _arrowThis5391, int _argc5384, V y_5390, V _a5387, V _a5388, V _a5389, V[] _rest5385) => {
return ((V)(System.Math.Sqrt(Max(0D, ((R_5292 * R_5292) - ((ToNum(y_5390) - ToNum(GetIdx(C_5291, 1D))) * (ToNum(y_5390) - ToNum(GetIdx(C_5291, 1D)))))))));
}, 1, "rT", true)).Put("zE", Fn((V _arrowThis5400, int _argc5392, V dx_5398, V dy_5399, V _a5396, V _a5397, V[] _rest5393) => {
return ((V)((System.Math.Sqrt(Max(0D, (((R_5292 * R_5292) - (ToNum(dx_5398) * ToNum(dx_5398))) - (ToNum(dy_5399) * ToNum(dy_5399))))) + 0.3)));
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self5401, int _argc5402, V B_5408, V D_5409, V _a5406, V _a5407, V[] _rest5403) => {
V P3_5410 = default;
V Z3_5411 = default;
V set_5412 = default;
V C_5413 = default;
V R_5414 = default;
V fl_5415 = default;
double sw_5416 = 0;
V ts_5417 = default;
V sp_5418 = default;
JsStrBuf sd_5419 = null;
V L_5420 = default;
V S3_5421 = default;
V wl_5422 = default;
JsStrBuf kd_5423 = null;
if (_self5401.IsNullish) _self5401 = GlobalV;
{ V _t5424 = D_5409;
if (_t5424.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5424));
{ V _t5425 = Get(_t5424, "P3");
P3_5410 = _t5425; }
{ V _t5426 = Get(_t5424, "Z3");
Z3_5411 = _t5426; }
{ V _t5427 = Get(_t5424, "set");
set_5412 = _t5427; } }
{ V _t5428 = B_5408;
if (_t5428.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5428));
{ V _t5429 = Get(_t5428, "C");
C_5413 = _t5429; }
{ V _t5430 = Get(_t5428, "R");
R_5414 = _t5430; } }
fl_5415 = Call(clamp_12, V.Undef, InvokeC(D_5409, "bv", ref _ic[1457], ((V)("fluff"))), ((V)(0D)), ((V)(1.6)));
sw_5416 = (ToNum(InvokeC(D_5409, "bv", ref _ic[1458], ((V)("swirl")))) * TAU_9);
ts_5417 = GetC(D_5409, "ts", ref _ic[1459]);
sp_5418 = Arr();
{
double i_5431 = 0;
i_5431 = 0D;
while (true) {
if (!((i_5431 <= 8D))) break;
double th_5433 = 0;
double cr_5434 = 0;
th_5433 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_5431) / 8D));
cr_5434 = FdLibm.Cos(th_5433);
{
double k_5435 = 0;
k_5435 = 0D;
while (true) {
if (!((k_5435 < 20D))) break;
double f_5437 = 0;
f_5437 = ((k_5435 / 20D) * TAU_9);
InvokeC(sp_5418, "push", ref _ic[1460], Call(P3_5410, V.Undef, Add(GetIdx(C_5413, 0D), ((V)(((ToNum(R_5414) * cr_5434) * FdLibm.Sin(f_5437))))), Add(GetIdx(C_5413, 1D), ((V)((ToNum(R_5414) * FdLibm.Sin(th_5433))))), ((V)(((ToNum(R_5414) * cr_5434) * FdLibm.Cos(f_5437))))));
k_5435++;
}
}
i_5431++;
}
}
Set(B_5408, "d", InvokeC(D_5409, "hull", ref _ic[1461], sp_5418));
Call(set_5412, V.Undef, GetC(B_5408, "stick", ref _ic[1462]), ((V)("d")), InvokeC(GetC(SN_45, "h", ref _ic[1463]), "tubeD", ref _ic[1464], D_5409, Arr(Arr(((V)(50D)), ((V)(76D)), ((V)(0D))), Arr(((V)(50D)), ((V)(97.4)), ((V)(0D)))), Arr(((V)(3.7)), ((V)(3.3)))));
sd_5419 = new JsStrBuf("");
InvokeC(Arr(((V)(80D)), ((V)(85.5)), ((V)(91D)), ((V)(96D))), "forEach", ref _ic[1467], Fn((V _arrowThis5445, int _argc5438, V y0_5444, V _a5441, V _a5442, V _a5443, V[] _rest5439) => {
V Q_5446 = default;
V ok_5447 = default;
Q_5446 = Arr();
ok_5447 = Arr();
{
double j_5448 = 0;
j_5448 = 0D;
while (true) {
if (!((j_5448 <= 8D))) break;
double a_5450 = 0;
V y_5451 = default;
double r_5452 = 0;
a_5450 = ((-1.4) + ((j_5448 / 8D) * 2.8));
y_5451 = Add(y0_5444, ((V)((j_5448 * 0.42))));
r_5452 = 3.75;
InvokeC(Q_5446, "push", ref _ic[1465], Call(P3_5410, V.Undef, ((V)((50D + (r_5452 * FdLibm.Sin(a_5450))))), y_5451, ((V)((r_5452 * FdLibm.Cos(a_5450))))));
InvokeC(ok_5447, "push", ref _ic[1466], (GtN(Invoke(D_5409, "facing", ((V)((50D + (r_5452 * FdLibm.Sin(a_5450))))), y_5451, ((V)((r_5452 * FdLibm.Cos(a_5450)))), ((V)(FdLibm.Sin(a_5450))), ((V)(0D)), ((V)(FdLibm.Cos(a_5450)))), 0D) ? V.True : V.False));
j_5448++;
}
}
sd_5419.V(Call(runs_21, V.Undef, Q_5446, ok_5447));
return default;
}, 1, "", true));
Call(set_5412, V.Undef, GetC(B_5408, "sts", ref _ic[1468]), ((V)("d")), (((V)(sd_5419.Str)) is var _t5453 && Truthy(_t5453) ? _t5453 : ((V)("M0 0"))));
L_5420 = InvokeC(InvokeC(GetC(B_5408, "PU", ref _ic[1485]), "map", ref _ic[1486], Fn((V _arrowThis5471, int _argc5463, V o_5469, V i_5470, V _a5467, V _a5468, V[] _rest5464) => {
double ca_5472 = 0;
double sa_5473 = 0;
double dx_5474 = 0;
double dz_5475 = 0;
double rho_5476 = 0;
double up_5477 = 0;
V x_5478 = default;
double y_5479 = 0;
double z_5480 = 0;
V c_5481 = default;
V zz_5482 = default;
ca_5472 = FdLibm.Cos(sw_5416);
sa_5473 = FdLibm.Sin(sw_5416);
dx_5474 = ((ToNum(GetIdx(GetC(o_5469, "d", ref _ic[1471]), 0D)) * ca_5472) + (ToNum(GetIdx(GetC(o_5469, "d", ref _ic[1472]), 2D)) * sa_5473));
dz_5475 = (((-ToNum(GetIdx(GetC(o_5469, "d", ref _ic[1473]), 0D))) * sa_5473) + (ToNum(GetIdx(GetC(o_5469, "d", ref _ic[1474]), 2D)) * ca_5472));
rho_5476 = ((ToNum(GetC(o_5469, "rho", ref _ic[1475])) * (1D + (ToNum(fl_5415) * 0.1))) + (FdLibm.Sin(ToNum(Add(((V)((ToNum(ts_5417) * 1.3))), i_5470))) * 0.4));
up_5477 = H387((-ToNum(GetIdx(GetC(o_5469, "d", ref _ic[1476]), 1D))), 0D, 1D);
x_5478 = Add(Add(GetIdx(C_5413, 0D), ((V)((rho_5476 * dx_5474)))), ((V)(((ToNum(GetC(D_5409, "ox", ref _ic[1477])) * 0.2) * up_5477))));
y_5479 = (ToNum(Add(GetIdx(C_5413, 1D), ((V)((rho_5476 * ToNum(GetIdx(GetC(o_5469, "d", ref _ic[1478]), 1D))))))) - ((ToNum(GetC(D_5409, "oy", ref _ic[1479])) * 0.25) * up_5477));
z_5480 = (rho_5476 * dz_5475);
c_5481 = Call(P3_5410, V.Undef, x_5478, ((V)(y_5479)), ((V)(z_5480)));
zz_5482 = Call(Z3_5411, V.Undef, x_5478, ((V)(y_5479)), ((V)(z_5480)));
Call(set_5412, V.Undef, GetC(o_5469, "e", ref _ic[1480]), ((V)("d")), Call(circD_19, V.Undef, c_5481, ((V)(((ToNum(GetC(o_5469, "r", ref _ic[1481])) * (1D + (ToNum(fl_5415) * 0.22))) * ToNum(GetC(D_5409, "kS", ref _ic[1482])))))));
return NewObj(3).Put("id", GetC(o_5469, "id", ref _ic[1483])).Put("e", GetC(o_5469, "e", ref _ic[1484])).Put("z", zz_5482).V;
return default;
}, 2, "", true)), "sort", ref _ic[1487], Fn((V _arrowThis5462, int _argc5454, V a_5460, V b_5461, V _a5458, V _a5459, V[] _rest5455) => {
return ((V)((ToNum(GetC(a_5460, "z", ref _ic[1469])) - ToNum(GetC(b_5461, "z", ref _ic[1470])))));
}, 2, "", true));
InvokeC(L_5420, "forEach", ref _ic[1495], Fn((V _arrowThis5490, int _argc5483, V l_5489, V _a5486, V _a5487, V _a5488, V[] _rest5484) => {
V tg_5491 = default;
tg_5491 = (GtN(GetC(l_5489, "z", ref _ic[1490]), 6D) ? GetC(B_5408, "FG", ref _ic[1488]) : GetC(B_5408, "BG", ref _ic[1489]));
if (!SEq(GetC(GetC(l_5489, "e", ref _ic[1491]), "parentNode", ref _ic[1492]), tg_5491)) {
InvokeC(tg_5491, "appendChild", ref _ic[1494], GetC(l_5489, "e", ref _ic[1493]));
}
return default;
}, 1, "", true));
InvokeC(SN_45, "order", ref _ic[1499], GetC(B_5408, "BG", ref _ic[1496]), InvokeC(L_5420, "filter", ref _ic[1498], Fn((V _arrowThis5499, int _argc5492, V l_5498, V _a5495, V _a5496, V _a5497, V[] _rest5493) => {
return (LeN(GetC(l_5498, "z", ref _ic[1497]), 6D) ? V.True : V.False);
}, 1, "", true)));
InvokeC(SN_45, "order", ref _ic[1503], GetC(B_5408, "FG", ref _ic[1500]), InvokeC(L_5420, "filter", ref _ic[1502], Fn((V _arrowThis5507, int _argc5500, V l_5506, V _a5503, V _a5504, V _a5505, V[] _rest5501) => {
return (GtN(GetC(l_5506, "z", ref _ic[1501]), 6D) ? V.True : V.False);
}, 1, "", true)));
S3_5421 = FnTup((V _arrowThis5516, int _argc5508, V x_5514, V y_5515, V _a5512, V _a5513, V[] _rest5509) => {
double dz_5517 = 0;
dz_5517 = System.Math.Sqrt(Max(0D, (((ToNum(R_5414) * ToNum(R_5414)) - ((ToNum(x_5514) - ToNum(GetIdx(C_5413, 0D))) * (ToNum(x_5514) - ToNum(GetIdx(C_5413, 0D))))) - ((ToNum(y_5515) - ToNum(GetIdx(C_5413, 1D))) * (ToNum(y_5515) - ToNum(GetIdx(C_5413, 1D)))))));
return new Tup(Call(P3_5410, V.Undef, x_5514, y_5515, ((V)((dz_5517 + 0.2)))), (GtN(Invoke(D_5409, "facing", x_5514, y_5515, ((V)(dz_5517)), ((V)((ToNum(x_5514) - ToNum(GetIdx(C_5413, 0D))))), ((V)((ToNum(y_5515) - ToNum(GetIdx(C_5413, 1D))))), ((V)(dz_5517))), 0.5) ? V.True : V.False));
return default;
}, 2, "", true);
wl_5422 = Fn((V _arrowThis5525, int _argc5518, V pts_5524, V _a5521, V _a5522, V _a5523, V[] _rest5519) => {
V Q_5526 = default;
Q_5526 = InvokeC(pts_5524, "map", ref _ic[1504], FnTup((V _arrowThis5534, int _argc5527, V p_5533, V _a5530, V _a5531, V _a5532, V[] _rest5528) => {
return CallT(S3_5421, V.Undef, GetIdx(p_5533, 0D), GetIdx(p_5533, 1D));
}, 1, "", true));
return Call(runs_21, V.Undef, InvokeC(Q_5526, "map", ref _ic[1505], Fn((V _arrowThis5542, int _argc5535, V q_5541, V _a5538, V _a5539, V _a5540, V[] _rest5536) => {
return GetIdx(q_5541, 0D);
}, 1, "", true)), InvokeC(Q_5526, "map", ref _ic[1506], Fn((V _arrowThis5550, int _argc5543, V q_5549, V _a5546, V _a5547, V _a5548, V[] _rest5544) => {
return GetIdx(q_5549, 1D);
}, 1, "", true)));
return default;
}, 1, "", true);
Call(set_5412, V.Undef, GetC(B_5408, "wisp", ref _ic[1507]), ((V)("d")), (Call(wl_5422, V.Undef, Arr(Arr(((V)(33D)), ((V)(40D))), Arr(((V)(38D)), ((V)(36D))), Arr(((V)(44D)), ((V)(34.5))), Arr(((V)(50D)), ((V)(35.5))), Arr(((V)(56D)), ((V)(37.5))), Arr(((V)(61D)), ((V)(37D))), Arr(((V)(66D)), ((V)(34D))))) is var _t5551 && Truthy(_t5551) ? _t5551 : ((V)("M0 0"))));
Call(set_5412, V.Undef, GetC(B_5408, "wisp2", ref _ic[1508]), ((V)("d")), (Call(wl_5422, V.Undef, Arr(Arr(((V)(28D)), ((V)(70D))), Arr(((V)(33D)), ((V)(73D))), Arr(((V)(38D)), ((V)(74.5))), Arr(((V)(43D)), ((V)(73D))), Arr(((V)(47D)), ((V)(71D))))) is var _t5552 && Truthy(_t5552) ? _t5552 : ((V)("M0 0"))));
kd_5423 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)(24D)), ((V)(20D)), ((V)(0D))), Arr(((V)(78D)), ((V)(16D)), ((V)(1.7))), Arr(((V)(88D)), ((V)(36D)), ((V)(3.1)))), "forEach", ref _ic[1510], Fn((V _arrowThis5566, int _argc5553, V _a5555, V _a5556, V _a5557, V _a5558, V[] _rest5554) => {
double a_5567 = 0;
double s_5568 = 0;
Tup p_5569 = default;
V x_5561 = default;
V y_5563 = default;
V ph_5565 = default;
{ V _t5559 = ListOf(_a5555);
{ V _t5560 = GetIdx(_t5559, 0D);
x_5561 = _t5560; }
{ V _t5562 = GetIdx(_t5559, 1D);
y_5563 = _t5562; }
{ V _t5564 = GetIdx(_t5559, 2D);
ph_5565 = _t5564; }
}
a_5567 = Max(0D, FdLibm.Sin(ToNum(Add(((V)((ToNum(ts_5417) * 2.1))), ph_5565))));
s_5568 = ((1.2 + (1.4 * a_5567)) * ToNum(GetC(D_5409, "kS", ref _ic[1509])));
p_5569 = CallT(P3_5410, V.Undef, x_5561, y_5563, ((V)(0D)));
if ((a_5567 > 0.05)) {
kd_5423.S("M").N(H100(ToNum(p_5569.Get(0)))).S(" ").N(H100((ToNum(p_5569.Get(1)) - s_5568))).S("L").N(H100(ToNum(Add(p_5569.Get(0), ((V)((s_5568 * 0.3))))))).S(" ").N(H100((ToNum(p_5569.Get(1)) - (s_5568 * 0.3)))).S("L").N(H100(ToNum(Add(p_5569.Get(0), ((V)(s_5568)))))).S(" ").N(H100(ToNum(p_5569.Get(1)))).S("L").N(H100(ToNum(Add(p_5569.Get(0), ((V)((s_5568 * 0.3))))))).S(" ").N(H100(ToNum(Add(p_5569.Get(1), ((V)((s_5568 * 0.3))))))).S("L").N(H100(ToNum(p_5569.Get(0)))).S(" ").N(H100(ToNum(Add(p_5569.Get(1), ((V)(s_5568)))))).S("L").N(H100((ToNum(p_5569.Get(0)) - (s_5568 * 0.3)))).S(" ").N(H100(ToNum(Add(p_5569.Get(1), ((V)((s_5568 * 0.3))))))).S("L").N(H100((ToNum(p_5569.Get(0)) - s_5568))).S(" ").N(H100(ToNum(p_5569.Get(1)))).S("L").N(H100((ToNum(p_5569.Get(0)) - (s_5568 * 0.3)))).S(" ").N(H100((ToNum(p_5569.Get(1)) - (s_5568 * 0.3)))).S("Z");
}
return default;
}, 1, "", true));
Call(set_5412, V.Undef, GetC(B_5408, "spk", ref _ic[1511]), ((V)("d")), (((V)(kd_5423.Str)) is var _t5570 && Truthy(_t5570) ? _t5570 : ((V)("M0 0"))));
return default;
}, 2, "draw", false)).V);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
