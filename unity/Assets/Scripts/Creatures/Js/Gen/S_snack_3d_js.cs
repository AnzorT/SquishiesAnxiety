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
        static double H98(double v_56) { return (Round((v_56 * 100D)) / 100D); }
        // clamp (snack-3d.js:9), called directly
        static double H385(double v_64, double a_65, double b_66) { return ((v_64 < a_65) ? a_65 : ((v_64 > b_66) ? b_66 : v_64)); }
        // r3 (snack-3d.js:61), called directly
        static double H674(double v_582) { return (Round((v_582 * 1000D)) / 1000D); }
        // xl (snack-3d.js:219), called directly
        static double H1926(double y_1890) { return (31.5 - ((2D * (y_1890 - 65.5)) / 22D)); }
        // xr (snack-3d.js:219), called directly
        static double H1927(double y_1898) { return (68.5 + ((2D * (y_1898 - 65.5)) / 22D)); }
        // SM (snack-3d.js:9), called directly
        static double H2924(double t_74) { t_74 = H385(t_74, 0D, 1D); return ((t_74 * t_74) * (3D - (2D * t_74))); }
        // zz (snack-3d.js:350), called directly
        static double H2964(double y_2922) { return H2924(((88D - y_2922) / 26D)); }
        // ang (snack-3d.js:493), called directly
        static double H4134(double f_4123) { return FdLibm.Atan2(FdLibm.Sin(f_4123), FdLibm.Cos(f_4123)); }
        static readonly IC[] _ic = new IC[1509];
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
V halfW_38 = default;
V offset_39 = default;
V pillowRings_40 = default;
V pillowZ_41 = default;
V MODELS_42 = default;
V SN_43 = default;
V sphereHull_44 = default;
V tubeD_45 = default;
V pillowHull_46 = default;
V slabD_47 = default;
V PEf_48 = default;
V tiltW_49 = default;
if (_self1.IsNullish) _self1 = GlobalV;
if (Truthy(GetC(G("window"), "SN3D", ref _ic[0]))) {
return default;
}
NS_8 = ((V)("http://www.w3.org/2000/svg"));
TAU_9 = (System.Math.PI * 2D);
D2R_10 = (System.Math.PI / 180D);
r2_11 = Fn((V _arrowThis57, int _argc50, V v_56, V _a53, V _a54, V _a55, V[] _rest51) => {
return ((V)((Round((ToNum(v_56) * 100D)) / 100D)));
}, 1, "", true);
clamp_12 = Fn((V _arrowThis67, int _argc58, V v_64, V a_65, V b_66, V _a63, V[] _rest59) => {
return (Lt(v_64, a_65) ? a_65 : (Gt(v_64, b_66) ? b_66 : v_64));
}, 3, "", true);
SM_13 = Fn((V _arrowThis75, int _argc68, V t_74, V _a71, V _a72, V _a73, V[] _rest69) => {
t_74 = Call(clamp_12, V.Undef, t_74, ((V)(0D)), ((V)(1D)));
return ((V)(((ToNum(t_74) * ToNum(t_74)) * (3D - (2D * ToNum(t_74))))));
return default;
}, 1, "", true);
el_14 = Fn((V _arrowThis86, int _argc76, V tag_82, V a_83, V par_84, V before_85, V[] _rest77) => {
V e_87 = default;
e_87 = InvokeC(G("document"), "createElementNS", ref _ic[1], NS_8, tag_82);
{
foreach (V _k88 in ForInKeys(a_83)) {
V k_89 = default;
k_89 = _k88;
InvokeC(e_87, "setAttribute", ref _ic[2], k_89, GetK(a_83, k_89));
}
}
if (Truthy(par_84)) {
if (Truthy(before_85)) {
InvokeC(par_84, "insertBefore", ref _ic[3], e_87, before_85);
} else {
InvokeC(par_84, "appendChild", ref _ic[4], e_87);
}
}
return e_87;
return default;
}, 4, "", true);
pt_15 = Fn((V _arrowThis97, int _argc90, V p_96, V _a93, V _a94, V _a95, V[] _rest91) => {
return ((V)(JsStrBuf.Begin().N(H98(ToNum(GetIdx(p_96, 0D)))).S(" ").N(H98(ToNum(GetIdx(p_96, 1D)))).End()));
}, 1, "", true);
polyD_16 = Fn((V _arrowThis106, int _argc99, V Q_105, V _a102, V _a103, V _a104, V[] _rest100) => {
return ((V)((GtN(GetC(Q_105, "length", ref _ic[7]), 2D) ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(Q_105, "map", ref _ic[5], pt_15), "join", ref _ic[6], ((V)("L")))).S("Z").End() : "")));
}, 1, "", true);
area_17 = Fn((V _arrowThis114, int _argc107, V Q_113, V _a110, V _a111, V _a112, V[] _rest108) => {
double a_115 = 0;
a_115 = 0D;
{
double i_116 = 0;
i_116 = 0D;
while (true) {
if (!(Lt(((V)(i_116)), GetC(Q_113, "length", ref _ic[8])))) break;
V p_118 = default;
V q_119 = default;
p_118 = GetIdx(Q_113, i_116);
q_119 = GetIdx(Q_113, ((i_116 + 1D) % ToNum(GetC(Q_113, "length", ref _ic[9]))));
a_115 = (a_115 + ((ToNum(GetIdx(p_118, 0D)) * ToNum(GetIdx(q_119, 1D))) - (ToNum(GetIdx(q_119, 0D)) * ToNum(GetIdx(p_118, 1D)))));
i_116++;
}
}
return ((V)((a_115 / 2D)));
return default;
}, 1, "", true);
polyW_18 = Fn((V _arrowThis127, int _argc120, V Q_126, V _a123, V _a124, V _a125, V[] _rest121) => {
V a_128 = default;
if (LtN(GetC(Q_126, "length", ref _ic[10]), 3D)) {
return ((V)(""));
}
a_128 = Call(area_17, V.Undef, Q_126);
if ((System.Math.Abs(ToNum(a_128)) < 0.02)) {
return ((V)(""));
}
return Call(polyD_16, V.Undef, (GtN(a_128, 0D) ? InvokeC(InvokeC(Q_126, "slice", ref _ic[11]), "reverse", ref _ic[12]) : Q_126));
return default;
}, 1, "", true);
circD_19 = Fn((V _arrowThis137, int _argc129, V c_135, V r_136, V _a133, V _a134, V[] _rest130) => {
return ((V)(JsStrBuf.Begin().S("M").N(H98((ToNum(GetIdx(c_135, 0D)) - ToNum(r_136)))).S(" ").N(H98(ToNum(GetIdx(c_135, 1D)))).S("a").N(H98(ToNum(r_136))).S(" ").N(H98(ToNum(r_136))).S(" 0 1 0 ").N(H98((2D * ToNum(r_136)))).S(" 0a").N(H98(ToNum(r_136))).S(" ").N(H98(ToNum(r_136))).S(" 0 1 0 ").N(H98(((-2D) * ToNum(r_136)))).S(" 0Z").End()));
}, 2, "", true);
ellD_20 = Fn((V _arrowThis148, int _argc138, V c_144, V rx_145, V ry_146, V a_147, V[] _rest139) => {
V o_149 = default;
double ca_150 = 0;
double sa_151 = 0;
o_149 = Arr();
ca_150 = FdLibm.Cos(ToNum((a_147 is var _t152 && Truthy(_t152) ? _t152 : ((V)(0D)))));
sa_151 = FdLibm.Sin(ToNum((a_147 is var _t153 && Truthy(_t153) ? _t153 : ((V)(0D)))));
{
double k_154 = 0;
k_154 = 0D;
while (true) {
if (!((k_154 < 16D))) break;
double f_156 = 0;
double x_157 = 0;
double y_158 = 0;
f_156 = ((k_154 / 16D) * TAU_9);
x_157 = (ToNum(rx_145) * FdLibm.Cos(f_156));
y_158 = (ToNum(ry_146) * FdLibm.Sin(f_156));
InvokeC(o_149, "push", ref _ic[13], Arr(((V)((ToNum(Add(GetIdx(c_144, 0D), ((V)((x_157 * ca_150))))) - (y_158 * sa_151)))), Add(Add(GetIdx(c_144, 1D), ((V)((x_157 * sa_151)))), ((V)((y_158 * ca_150))))));
k_154++;
}
}
return Call(polyW_18, V.Undef, o_149);
return default;
}, 4, "", true);
runs_21 = Fn((V _arrowThis167, int _argc159, V pts_165, V ok_166, V _a163, V _a164, V[] _rest160) => {
JsStrBuf d_168 = null;
V pen_169 = default;
d_168 = JsStrBuf.Local("");
pen_169 = (false ? V.True : V.False);
{
double i_170 = 0;
i_170 = 0D;
while (true) {
if (!(Lt(((V)(i_170)), GetC(pts_165, "length", ref _ic[14])))) break;
if (Truthy(GetIdx(ok_166, i_170))) {
d_168.S((Truthy(pen_169) ? "L" : "M")).V(Call(pt_15, V.Undef, GetIdx(pts_165, i_170)));
pen_169 = (true ? V.True : V.False);
} else {
pen_169 = (false ? V.True : V.False);
}
i_170++;
}
}
return ((V)(d_168.Str));
return default;
}, 2, "", true);
rnd_22 = Fn((V _arrowThis179, int _argc172, V s_178, V _a175, V _a176, V _a177, V[] _rest173) => {
double v_180 = 0;
v_180 = (FdLibm.Sin(((ToNum(s_178) * 127.1) + 311.7)) * 43758.5453);
return ((V)((v_180 - System.Math.Floor(v_180))));
return default;
}, 1, "", true);
subs_23 = Fn((V _arrowThis189, int _argc181, V segs_187, V n_188, V _a185, V _a186, V[] _rest182) => {
V @out_190 = default;
V cur_191 = default;
V p_192 = default;
@out_190 = Arr();
cur_191 = V.Null;
p_192 = Arr(((V)(0D)), ((V)(0D)));
{
foreach (V _k193 in new JsIter(segs_187)) {
V g_194 = default;
g_194 = _k193;
V c_195 = default;
c_195 = GetC(g_194, "c", ref _ic[15]);
if (SEqS(c_195, "M")) {
cur_191 = Arr(GetIdx(GetC(g_194, "p", ref _ic[16]), 0D));
InvokeC(@out_190, "push", ref _ic[17], cur_191);
p_192 = GetIdx(GetC(g_194, "p", ref _ic[18]), 0D);
} else {
if (SEqS(c_195, "Z")) {
if (Truthy(cur_191)) {
Set(cur_191, "closed", ((V)(1D)));
}
} else {
if (!(Truthy(cur_191))) {
continue;
} else {
if ((SEqS(c_195, "L") || SEqS(c_195, "T"))) {
InvokeC(cur_191, "push", ref _ic[20], GetIdx(GetC(g_194, "p", ref _ic[19]), 0D));
p_192 = GetIdx(GetC(g_194, "p", ref _ic[21]), 0D);
} else {
if ((SEqS(c_195, "Q") || SEqS(c_195, "S"))) {
V a_196 = default;
V b_197 = default;
a_196 = GetIdx(GetC(g_194, "p", ref _ic[22]), 0D);
b_197 = GetIdx(GetC(g_194, "p", ref _ic[23]), 1D);
{
double k_198 = 0;
k_198 = 1D;
while (true) {
if (!(Le(((V)(k_198)), n_188))) break;
double t_200 = 0;
double u_201 = 0;
t_200 = (k_198 / ToNum(n_188));
u_201 = (1D - t_200);
InvokeC(cur_191, "push", ref _ic[24], Arr(((V)(((((u_201 * u_201) * ToNum(GetIdx(p_192, 0D))) + (((2D * u_201) * t_200) * ToNum(GetIdx(a_196, 0D)))) + ((t_200 * t_200) * ToNum(GetIdx(b_197, 0D)))))), ((V)(((((u_201 * u_201) * ToNum(GetIdx(p_192, 1D))) + (((2D * u_201) * t_200) * ToNum(GetIdx(a_196, 1D)))) + ((t_200 * t_200) * ToNum(GetIdx(b_197, 1D))))))));
k_198++;
}
}
p_192 = b_197;
} else {
if (SEqS(c_195, "C")) {
V a_202 = default;
V b_203 = default;
V e_204 = default;
a_202 = GetIdx(GetC(g_194, "p", ref _ic[25]), 0D);
b_203 = GetIdx(GetC(g_194, "p", ref _ic[26]), 1D);
e_204 = GetIdx(GetC(g_194, "p", ref _ic[27]), 2D);
{
double k_205 = 0;
k_205 = 1D;
while (true) {
if (!(Le(((V)(k_205)), n_188))) break;
double t_207 = 0;
double u_208 = 0;
t_207 = (k_205 / ToNum(n_188));
u_208 = (1D - t_207);
InvokeC(cur_191, "push", ref _ic[28], Arr(((V)(((((((u_208 * u_208) * u_208) * ToNum(GetIdx(p_192, 0D))) + ((((3D * u_208) * u_208) * t_207) * ToNum(GetIdx(a_202, 0D)))) + ((((3D * u_208) * t_207) * t_207) * ToNum(GetIdx(b_203, 0D)))) + (((t_207 * t_207) * t_207) * ToNum(GetIdx(e_204, 0D)))))), ((V)(((((((u_208 * u_208) * u_208) * ToNum(GetIdx(p_192, 1D))) + ((((3D * u_208) * u_208) * t_207) * ToNum(GetIdx(a_202, 1D)))) + ((((3D * u_208) * t_207) * t_207) * ToNum(GetIdx(b_203, 1D)))) + (((t_207 * t_207) * t_207) * ToNum(GetIdx(e_204, 1D))))))));
k_205++;
}
}
p_192 = e_204;
}
}
}
}
}
}
}
}
return @out_190;
return default;
}, 2, "", true);
DA_24 = Arr(((V)("fill")), ((V)("stroke")), ((V)("stroke-width")), ((V)("opacity")), ((V)("stroke-linecap")), ((V)("stroke-linejoin")), ((V)("fill-opacity")), ((V)("stroke-opacity")));
inh_25 = Fn((V _arrowThis217, int _argc209, V e_215, V k_216, V _a213, V _a214, V[] _rest210) => {
{
V n_218 = default;
n_218 = e_215;
while (true) {
if (!(Truthy((n_218 is var _t220 && !Truthy(_t220) ? _t220 : GetC(n_218, "getAttribute", ref _ic[29]))))) break;
V v_221 = default;
if (Truthy(((SEqS(GetC(n_218, "tagName", ref _ic[30]), "g") ? V.True : V.False) is var _t222 && !Truthy(_t222) ? _t222 : InvokeC(n_218, "hasAttribute", ref _ic[31], ((V)("filter")))))) {
break;
}
v_221 = InvokeC(n_218, "getAttribute", ref _ic[32], k_216);
if ((!v_221.IsNullish && !(Truthy((((SEqS(k_216, "opacity") && !SEq(n_218, e_215)) ? V.True : V.False) is var _t223 && !Truthy(_t223) ? _t223 : InvokeC(n_218, "hasAttribute", ref _ic[33], ((V)("data-k")))))))) {
return v_221;
}
n_218 = GetC(n_218, "parentNode", ref _ic[34]);
}
}
return V.Null;
return default;
}, 2, "", true);
decD_26 = Fn((V _arrowThis232, int _argc224, V o_230, V f_231, V _a228, V _a229, V[] _rest225) => {
return (InvokeC(InvokeC(GetC(o_230, "L", ref _ic[39]), "map", ref _ic[40], Fn((V _arrowThis240, int _argc233, V L_239, V _a236, V _a237, V _a238, V[] _rest234) => {
return ((V)((GtN(GetC(L_239, "length", ref _ic[38]), 1D) ? JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(L_239, "map", ref _ic[35], Fn((V _arrowThis248, int _argc241, V p_247, V _a244, V _a245, V _a246, V[] _rest242) => {
return Call(pt_15, V.Undef, Call(f_231, V.Undef, GetIdx(p_247, 0D), GetIdx(p_247, 1D)));
}, 1, "", true)), "join", ref _ic[36], ((V)("L")))).S((Truthy(GetC(L_239, "closed", ref _ic[37])) ? "Z" : "")).End() : "")));
}, 1, "", true)), "join", ref _ic[41], ((V)(""))) is var _t249 && Truthy(_t249) ? _t249 : ((V)("M0 0")));
}, 2, "", true);
LV_27 = Call(Fn((V _arrowThis257, int _argc250, V v_256, V _a253, V _a254, V _a255, V[] _rest251) => {
double L_258 = 0;
L_258 = Hypot(ToNum(GetIdx(v_256, 0D)), ToNum(GetIdx(v_256, 1D)), ToNum(GetIdx(v_256, 2D)));
return InvokeC(v_256, "map", ref _ic[42], Fn((V _arrowThis266, int _argc259, V c_265, V _a262, V _a263, V _a264, V[] _rest260) => {
return ((V)((ToNum(c_265) / L_258)));
}, 1, "", true));
return default;
}, 1, "", true), V.Undef, Arr(((V)((-0.5))), ((V)((-0.55))), ((V)(0.67))));
pal_28 = Fn((V _arrowThis277, int _argc267, V dark_273, V mid_274, V light_275, V n_276, V[] _rest268) => {
V hx_278 = default;
V A_279 = default;
V M_280 = default;
V L_281 = default;
hx_278 = Fn((V _arrowThis289, int _argc282, V c_288, V _a285, V _a286, V _a287, V[] _rest283) => {
return InvokeC(Arr(((V)(1D)), ((V)(3D)), ((V)(5D))), "map", ref _ic[44], Fn((V _arrowThis297, int _argc290, V i_296, V _a293, V _a294, V _a295, V[] _rest291) => {
return ((V)(ParseInt(InvokeC(c_288, "slice", ref _ic[43], i_296, Add(i_296, ((V)(2D)))), ((V)(16D)))));
}, 1, "", true));
}, 1, "", true);
A_279 = Call(hx_278, V.Undef, dark_273);
M_280 = Call(hx_278, V.Undef, mid_274);
L_281 = Call(hx_278, V.Undef, light_275);
return Array_from(NewObj(1).Put("length", Add(n_276, ((V)(1D)))).V, Fn((V _arrowThis306, int _argc298, V __304, V i_305, V _a302, V _a303, V[] _rest299) => {
double t_307 = 0;
V a_308 = default;
V b_309 = default;
double u_310 = 0;
t_307 = (ToNum(i_305) / ToNum(n_276));
a_308 = ((t_307 < 0.5) ? A_279 : M_280);
b_309 = ((t_307 < 0.5) ? M_280 : L_281);
u_310 = ((t_307 < 0.5) ? (t_307 / 0.5) : ((t_307 - 0.5) / 0.5));
return ((V)(JsStrBuf.Begin().S("#").V(InvokeC(InvokeC(a_308, "map", ref _ic[47], Fn((V _arrowThis319, int _argc311, V v_317, V k_318, V _a315, V _a316, V[] _rest312) => {
return InvokeC(InvokeC(((V)(Round(ToNum(Add(v_317, ((V)(((ToNum(GetK(b_309, k_318)) - ToNum(v_317)) * u_310)))))))), "toString", ref _ic[45], ((V)(16D))), "padStart", ref _ic[46], ((V)(2D)), ((V)("0")));
}, 2, "", true)), "join", ref _ic[48], ((V)("")))).End()));
return default;
}, 2, "", true));
return default;
}, 4, "", true);
pleatSet_29 = Fn((V _arrowThis329, int _argc320, V sp_326, V par_327, V linePar_328, V _a325, V[] _rest321) => {
V F_330 = default;
double H_331 = 0;
F_330 = Arr();
H_331 = (TAU_9 / (2D * ToNum(GetC(sp_326, "N", ref _ic[49]))));
{
double k_332 = 0;
k_332 = 0D;
while (true) {
if (!(Lt(((V)(k_332)), GetC(sp_326, "N", ref _ic[50])))) break;
V fg_334 = default;
double j_335 = 0;
fg_334 = Add((GetC(sp_326, "ph", ref _ic[51]) is var _t336 && Truthy(_t336) ? _t336 : ((V)(0D))), ((V)(((k_332 * TAU_9) / ToNum(GetC(sp_326, "N", ref _ic[52]))))));
j_335 = ((ToNum(Call(rnd_22, V.Undef, ((V)((k_332 * 1.7))))) - 0.5) * ToNum((GetC(sp_326, "jit", ref _ic[53]) is var _t337 && Truthy(_t337) ? _t337 : ((V)(0D)))));
{
double side_338 = 0;
side_338 = 0D;
while (true) {
if (!((side_338 < 2D))) break;
InvokeC(F_330, "push", ref _ic[56], NewObj(7).Put("side", ((V)(side_338))).Put("fa", (NumTruthy(side_338) ? Add(fg_334, ((V)(H_331))) : fg_334)).Put("fb", (NumTruthy(side_338) ? Add(fg_334, ((V)((2D * H_331)))) : Add(fg_334, ((V)(H_331))))).Put("yge", Add(GetC(sp_326, "yG", ref _ic[54]), ((V)((j_335 * 0.5))))).Put("yre", Add(GetC(sp_326, "yR", ref _ic[55]), ((V)(j_335)))).Put("id", ((V)(JsStrBuf.Begin().S("p").N(k_332).S("_").N(side_338).End()))).Put("e", Call(el_14, V.Undef, ((V)("path")), NewObj(0).V, par_327)).V);
side_338++;
}
}
k_332++;
}
}
return NewObj(6).Put("sp", sp_326).Put("F", F_330).Put("H", ((V)(H_331))).Put("par", par_327).Put("ln", Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", GetC(sp_326, "lc", ref _ic[57])).Put("stroke-width", GetC(sp_326, "lw", ref _ic[58])).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.75))).V, (linePar_328 is var _t340 && Truthy(_t340) ? _t340 : GetC(par_327, "parentNode", ref _ic[59])))).Put("PAL", Call(pal_28, V.Undef, GetIdx(GetC(sp_326, "cols", ref _ic[60]), 0D), GetIdx(GetC(sp_326, "cols", ref _ic[61]), 1D), GetIdx(GetC(sp_326, "cols", ref _ic[62]), 2D), ((V)(24D)))).V;
return default;
}, 3, "", true);
pleatDraw_30 = Fn((V _arrowThis352, int _argc341, V D_347, V PS_348, V proj_349, V Z_350, V[] _rest342) => {
V sp_353 = default;
V F_354 = default;
V H_355 = default;
V rT_356 = default;
V y0_357 = default;
V yR_358 = default;
V tw_359 = default;
V dep_360 = default;
V U_361 = default;
V TW_362 = default;
V P3d_363 = default;
JsStrBuf gl_364 = null;
JsStrBuf lob_365 = null;
V L_366 = default;
V xt_351 = default;
xt_351 = (_argc341 > 4 ? _rest342[0] : V.Undef);
{ V _t367 = PS_348;
if (_t367.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t367));
{ V _t368 = Get(_t367, "sp");
sp_353 = _t368; }
{ V _t369 = Get(_t367, "F");
F_354 = _t369; }
{ V _t370 = Get(_t367, "H");
H_355 = _t370; } }
{ V _t371 = sp_353;
if (_t371.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t371));
{ V _t372 = Get(_t371, "rT");
rT_356 = _t372; }
{ V _t373 = Get(_t371, "y0");
y0_357 = _t373; }
{ V _t374 = Get(_t371, "yR");
yR_358 = _t374; }
{ V _t375 = Get(_t371, "tw");
tw_359 = _t375; }
{ V _t376 = Get(_t371, "dep");
dep_360 = _t376; } }
U_361 = Fn((V _arrowThis384, int _argc377, V y_383, V _a380, V _a381, V _a382, V[] _rest378) => {
return ((V)(H385(((ToNum(y_383) - ToNum(y0_357)) / (ToNum(yR_358) - ToNum(y0_357))), 0D, 1D)));
}, 1, "", true);
TW_362 = Fn((V _arrowThis393, int _argc386, V u_392, V _a389, V _a390, V _a391, V[] _rest387) => {
return Add(Call(tw_359, V.Undef, u_392), ((V)((ToNum(xt_351) * (1D - ToNum(u_392))))));
}, 1, "", true);
P3d_363 = Fn((V _arrowThis403, int _argc394, V f_400, V y_401, V ridge_402, V _a399, V[] _rest395) => {
V u_404 = default;
V ff_405 = default;
V r_406 = default;
u_404 = Call(U_361, V.Undef, y_401);
ff_405 = Add(f_400, Call(TW_362, V.Undef, u_404));
r_406 = Add(Call(rT_356, V.Undef, y_401), (Truthy(ridge_402) ? Call(dep_360, V.Undef, u_404) : ((V)((-0.25)))));
return Call(proj_349, V.Undef, ((V)((50D + (ToNum(r_406) * FdLibm.Sin(ToNum(ff_405)))))), y_401, ((V)((ToNum(r_406) * FdLibm.Cos(ToNum(ff_405))))));
return default;
}, 3, "", true);
gl_364 = new JsStrBuf("");
lob_365 = new JsStrBuf("");
L_366 = Arr();
InvokeC(F_354, "forEach", ref _ic[108], Fn((V _arrowThis414, int _argc407, V o_413, V _a410, V _a411, V _a412, V[] _rest408) => {
double um_415 = 0;
V ym_416 = default;
V fm_417 = default;
V rm_418 = default;
double be_419 = 0;
V az_420 = default;
double g_421 = 0;
Tup n_422 = default;
Tup m_423 = default;
V fz_424 = default;
Tup p0_425 = default;
Tup p1_426 = default;
double sx_427 = 0;
double sy_428 = 0;
V ln_429 = default;
double b_430 = 0;
V ra_431 = default;
V rb_432 = default;
V ea_433 = default;
V eb_434 = default;
V A_435 = default;
V B_436 = default;
V lo_437 = default;
V c_438 = default;
um_415 = 0.45;
ym_416 = Add(y0_357, ((V)(((ToNum(yR_358) - ToNum(y0_357)) * um_415))));
fm_417 = Add(((V)((ToNum(Add(GetC(o_413, "fa", ref _ic[63]), GetC(o_413, "fb", ref _ic[64]))) / 2D))), Call(TW_362, V.Undef, ((V)(um_415))));
rm_418 = Call(rT_356, V.Undef, ym_416);
be_419 = (FdLibm.Atan2(ToNum(Add(Call(dep_360, V.Undef, ((V)(um_415))), ((V)(0.25)))), (ToNum(rm_418) * ToNum(H_355))) * (Truthy(GetC(o_413, "side", ref _ic[65])) ? 1D : (-1D)));
az_420 = Add(fm_417, ((V)(be_419)));
g_421 = FdLibm.Atan(((ToNum(Call(rT_356, V.Undef, Add(ym_416, ((V)(1D))))) - ToNum(Call(rT_356, V.Undef, ((V)((ToNum(ym_416) - 1D)))))) / 2D));
n_422 = new Tup(((V)((FdLibm.Sin(ToNum(az_420)) * FdLibm.Cos(g_421)))), ((V)((-FdLibm.Sin(g_421)))), ((V)((FdLibm.Cos(ToNum(az_420)) * FdLibm.Cos(g_421)))));
m_423 = new Tup(((V)((50D + (ToNum(rm_418) * FdLibm.Sin(ToNum(fm_417)))))), ym_416, ((V)((ToNum(rm_418) * FdLibm.Cos(ToNum(fm_417))))));
fz_424 = Invoke(D_347, "facing", m_423.Get(0), m_423.Get(1), m_423.Get(2), n_422.Get(0), n_422.Get(1), n_422.Get(2));
if (LeN(fz_424, 0.02)) {
if (!SEqN(GetC(o_413, "on", ref _ic[66]), 0D)) {
Set(o_413, "on", ((V)(0D)));
InvokeC(GetC(o_413, "e", ref _ic[67]), "setAttribute", ref _ic[68], ((V)("d")), ((V)("M0 0")));
}
return default;
}
Set(o_413, "on", ((V)(1D)));
p0_425 = CallT(proj_349, V.Undef, m_423.Get(0), m_423.Get(1), m_423.Get(2));
p1_426 = CallT(proj_349, V.Undef, Add(m_423.Get(0), n_422.Get(0)), Add(m_423.Get(1), n_422.Get(1)), Add(m_423.Get(2), n_422.Get(2)));
sx_427 = ((ToNum(p1_426.Get(0)) - ToNum(p0_425.Get(0))) / ToNum(GetC(D_347, "kS", ref _ic[69])));
sy_428 = ((ToNum(p1_426.Get(1)) - ToNum(p0_425.Get(1))) / ToNum(GetC(D_347, "kS", ref _ic[70])));
ln_429 = (((V)(Hypot(sx_427, sy_428, ToNum(fz_424)))) is var _t439 && Truthy(_t439) ? _t439 : ((V)(1D)));
b_430 = ((((sx_427 * ToNum(GetIdx(LV_27, 0D))) + (sy_428 * ToNum(GetIdx(LV_27, 1D)))) + (ToNum(fz_424) * ToNum(GetIdx(LV_27, 2D)))) / ToNum(ln_429));
ra_431 = (SEqN(GetC(o_413, "side", ref _ic[71]), 1D) ? V.True : V.False);
rb_432 = (SEqN(GetC(o_413, "side", ref _ic[72]), 0D) ? V.True : V.False);
ea_433 = (Truthy(ra_431) ? GetC(o_413, "yre", ref _ic[73]) : GetC(o_413, "yge", ref _ic[74]));
eb_434 = (Truthy(rb_432) ? GetC(o_413, "yre", ref _ic[75]) : GetC(o_413, "yge", ref _ic[76]));
A_435 = Arr();
B_436 = Arr();
lo_437 = Arr();
{
double i_440 = 0;
i_440 = 0D;
while (true) {
if (!((i_440 <= 10D))) break;
InvokeC(A_435, "push", ref _ic[78], Call(P3d_363, V.Undef, GetC(o_413, "fa", ref _ic[77]), Add(y0_357, ((V)((((ToNum(ea_433) - ToNum(y0_357)) * i_440) / 10D)))), ra_431));
InvokeC(B_436, "push", ref _ic[80], Call(P3d_363, V.Undef, GetC(o_413, "fb", ref _ic[79]), Add(y0_357, ((V)((((ToNum(eb_434) - ToNum(y0_357)) * i_440) / 10D)))), rb_432));
i_440++;
}
}
{
double i_442 = 0;
i_442 = 1D;
while (true) {
if (!((i_442 <= 5D))) break;
double t_444 = 0;
V f_445 = default;
double s_446 = 0;
V y_447 = default;
V u_448 = default;
double r_449 = 0;
V ff_450 = default;
t_444 = (i_442 / 6D);
f_445 = Add(GetC(o_413, "fa", ref _ic[81]), ((V)(((ToNum(GetC(o_413, "fb", ref _ic[82])) - ToNum(GetC(o_413, "fa", ref _ic[83]))) * t_444))));
s_446 = FdLibm.Sin((((Truthy(GetC(o_413, "side", ref _ic[84])) ? (1D - t_444) : t_444) * System.Math.PI) / 2D));
y_447 = Add(GetC(o_413, "yge", ref _ic[85]), ((V)(((ToNum(GetC(o_413, "yre", ref _ic[86])) - ToNum(GetC(o_413, "yge", ref _ic[87]))) * s_446))));
u_448 = Call(U_361, V.Undef, y_447);
r_449 = ((ToNum(Call(rT_356, V.Undef, y_447)) - 0.25) + (ToNum(Add(Call(dep_360, V.Undef, u_448), ((V)(0.25)))) * s_446));
ff_450 = Add(f_445, Call(TW_362, V.Undef, u_448));
InvokeC(lo_437, "push", ref _ic[88], Call(proj_349, V.Undef, ((V)((50D + (r_449 * FdLibm.Sin(ToNum(ff_450)))))), y_447, ((V)((r_449 * FdLibm.Cos(ToNum(ff_450)))))));
i_442++;
}
}
InvokeC(GetC(o_413, "e", ref _ic[92]), "setAttribute", ref _ic[93], ((V)("d")), Call(polyD_16, V.Undef, InvokeC(A_435, "concat", ref _ic[91], lo_437, InvokeC(InvokeC(B_436, "slice", ref _ic[89]), "reverse", ref _ic[90]))));
c_438 = GetIdx(GetC(PS_348, "PAL", ref _ic[94]), Round((H385((0.3 + (0.95 * b_430)), 0D, 1D) * 24D)));
if (!SEq(GetC(o_413, "c", ref _ic[95]), c_438)) {
Set(o_413, "c", c_438);
InvokeC(GetC(o_413, "e", ref _ic[96]), "setAttribute", ref _ic[97], ((V)("fill")), c_438);
}
if (!(Truthy(GetC(o_413, "side", ref _ic[98])))) {
gl_364.S("M").V(InvokeC(InvokeC(A_435, "map", ref _ic[99], pt_15), "join", ref _ic[100], ((V)("L"))));
}
if (Truthy(GetC(sp_353, "lobe", ref _ic[101]))) {
lob_365.S("M").V(InvokeC(InvokeC(lo_437, "map", ref _ic[103], Fn((V _arrowThis458, int _argc451, V p_457, V _a454, V _a455, V _a456, V[] _rest452) => {
return Call(pt_15, V.Undef, Arr(GetIdx(p_457, 0D), Add(GetIdx(p_457, 1D), ((V)((0.7 * ToNum(GetC(D_347, "kS", ref _ic[102]))))))));
}, 1, "", true)), "join", ref _ic[104], ((V)("L"))));
}
InvokeC(L_366, "push", ref _ic[107], NewObj(3).Put("id", GetC(o_413, "id", ref _ic[105])).Put("e", GetC(o_413, "e", ref _ic[106])).Put("z", Call(Z_350, V.Undef, m_423.Get(0), m_423.Get(1), m_423.Get(2))).V);
return default;
}, 1, "", true));
InvokeC(L_366, "sort", ref _ic[111], Fn((V _arrowThis467, int _argc459, V a_465, V b_466, V _a463, V _a464, V[] _rest460) => {
return ((V)((ToNum(GetC(a_465, "z", ref _ic[109])) - ToNum(GetC(b_466, "z", ref _ic[110])))));
}, 2, "", true));
InvokeC(SN_43, "order", ref _ic[113], GetC(PS_348, "par", ref _ic[112]), L_366);
InvokeC(GetC(PS_348, "ln", ref _ic[114]), "setAttribute", ref _ic[115], ((V)("d")), (((V)(gl_364.Str)) is var _t468 && Truthy(_t468) ? _t468 : ((V)("M0 0"))));
return ((V)(lob_365.Str));
return default;
}, 5, "", true);
SA_31 = Fn((V _arrowThis478, int _argc469, V e_475, V k_476, V v_477, V _a474, V[] _rest470) => {
if (!SEq(GetK(e_475, ((V)(JsStrBuf.Begin().S("_").V(k_476).End()))), v_477)) {
SetK(e_475, ((V)(JsStrBuf.Begin().S("_").V(k_476).End())), v_477);
InvokeC(e_475, "setAttribute", ref _ic[116], k_476, v_477);
}
return default;
}, 3, "", true);
longSet_32 = Fn((V _arrowThis489, int _argc479, V S_485, V sp_486, V par_487, V linePar_488, V[] _rest480) => {
V F_490 = default;
double H_491 = 0;
V u_492 = default;
V LG_493 = default;
V lg_494 = default;
F_490 = Arr();
H_491 = (TAU_9 / (2D * ToNum(GetC(sp_486, "N", ref _ic[117]))));
u_492 = GetC(S_485, "u", ref _ic[118]);
LG_493 = Fn((V _arrowThis503, int _argc495, V id_501, V a_502, V _a499, V _a500, V[] _rest496) => {
return Call(el_14, V.Undef, ((V)("linearGradient")), Object_assign(NewObj(6).Put("id", Add(id_501, u_492)).Put("gradientUnits", ((V)("userSpaceOnUse"))).Put("x1", ((V)(50D))).Put("y1", GetC(sp_486, "y0", ref _ic[119])).Put("x2", ((V)(50D))).Put("y2", GetC(sp_486, "y1", ref _ic[120])).V, (a_502 is var _t504 && Truthy(_t504) ? _t504 : NewObj(0).V)), GetC(S_485, "df", ref _ic[121]));
}, 2, "", true);
{
double k_505 = 0;
k_505 = 0D;
while (true) {
if (!(Lt(((V)(k_505)), GetC(sp_486, "N", ref _ic[122])))) break;
V fg_507 = default;
fg_507 = Add((GetC(sp_486, "ph", ref _ic[123]) is var _t508 && Truthy(_t508) ? _t508 : ((V)(0D))), ((V)(((k_505 * TAU_9) / ToNum(GetC(sp_486, "N", ref _ic[124]))))));
{
double side_509 = 0;
side_509 = 0D;
while (true) {
if (!((side_509 < 2D))) break;
V g_511 = default;
g_511 = Call(LG_493, V.Undef, ((V)(JsStrBuf.Begin().S("lp").N(k_505).S("_").N(side_509).End())));
InvokeC(F_490, "push", ref _ic[128], NewObj(7).Put("side", ((V)(side_509))).Put("fa", (NumTruthy(side_509) ? Add(fg_507, ((V)(H_491))) : fg_507)).Put("fb", (NumTruthy(side_509) ? Add(fg_507, ((V)((2D * H_491)))) : Add(fg_507, ((V)(H_491))))).Put("id", ((V)(JsStrBuf.Begin().S("p").N(k_505).S("_").N(side_509).End()))).Put("g", g_511).Put("st", InvokeC(GetC(sp_486, "SY", ref _ic[126]), "map", ref _ic[127], Fn((V _arrowThis518, int _argc512, V _a514, V _a515, V _a516, V _a517, V[] _rest513) => {
return Call(el_14, V.Undef, ((V)("stop")), NewObj(2).Put("offset", ((V)(0D))).Put("stop-color", GetIdx(GetC(sp_486, "cols", ref _ic[125]), 1D)).V, g_511);
}, 0, "", true))).Put("e", Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", ((V)(JsStrBuf.Begin().S("url(#lp").N(k_505).S("_").N(side_509).V(u_492).S(")").End()))).V, par_487)).V);
side_509++;
}
}
k_505++;
}
}
lg_494 = Call(LG_493, V.Undef, ((V)("lpl")));
InvokeC(GetC(sp_486, "LS", ref _ic[130]), "forEach", ref _ic[131], Fn((V _arrowThis530, int _argc519, V _a521, V _a522, V _a523, V _a524, V[] _rest520) => {
V o_527 = default;
V op_529 = default;
{ V _t525 = ListOf(_a521);
{ V _t526 = GetIdx(_t525, 0D);
o_527 = _t526; }
{ V _t528 = GetIdx(_t525, 1D);
op_529 = _t528; }
}
return Call(el_14, V.Undef, ((V)("stop")), NewObj(3).Put("offset", o_527).Put("stop-color", GetC(sp_486, "lc", ref _ic[129])).Put("stop-opacity", op_529).V, lg_494);
}, 1, "", true));
return NewObj(8).Put("sp", sp_486).Put("F", F_490).Put("H", ((V)(H_491))).Put("par", par_487).Put("lg", lg_494).Put("YS", Array_from(NewObj(1).Put("length", Add(GetC(sp_486, "NY", ref _ic[132]), ((V)(1D)))).V, Fn((V _arrowThis539, int _argc531, V __537, V i_538, V _a535, V _a536, V[] _rest532) => {
return Add(GetC(sp_486, "y0", ref _ic[133]), ((V)((((ToNum(GetC(sp_486, "y1", ref _ic[134])) - ToNum(GetC(sp_486, "y0", ref _ic[135]))) * ToNum(i_538)) / ToNum(GetC(sp_486, "NY", ref _ic[136]))))));
}, 2, "", true))).Put("ln", Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)(JsStrBuf.Begin().S("url(#lpl").V(u_492).S(")").End()))).Put("stroke-width", GetC(sp_486, "lw", ref _ic[137])).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V, (linePar_488 is var _t540 && Truthy(_t540) ? _t540 : GetC(par_487, "parentNode", ref _ic[138])))).Put("PAL", Call(pal_28, V.Undef, GetIdx(GetC(sp_486, "cols", ref _ic[139]), 0D), GetIdx(GetC(sp_486, "cols", ref _ic[140]), 1D), GetIdx(GetC(sp_486, "cols", ref _ic[141]), 2D), ((V)(24D)))).V;
return default;
}, 4, "", true);
longDraw_33 = Fn((V _arrowThis552, int _argc541, V D_547, V PS_548, V proj_549, V Z_550, V[] _rest542) => {
V sp_553 = default;
V F_554 = default;
V H_555 = default;
V YS_556 = default;
V rT_557 = default;
V dep_558 = default;
V SY_559 = default;
V r3_560 = default;
V gT_561 = default;
V X3_562 = default;
JsStrBuf gl_563 = null;
V L_564 = default;
Tup t0_565 = default;
Tup t1_566 = default;
V TW_551 = default;
TW_551 = (_argc541 > 4 ? _rest542[0] : V.Undef);
{ V _t567 = PS_548;
if (_t567.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t567));
{ V _t568 = Get(_t567, "sp");
sp_553 = _t568; }
{ V _t569 = Get(_t567, "F");
F_554 = _t569; }
{ V _t570 = Get(_t567, "H");
H_555 = _t570; }
{ V _t571 = Get(_t567, "YS");
YS_556 = _t571; } }
{ V _t572 = sp_553;
if (_t572.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t572));
{ V _t573 = Get(_t572, "rT");
rT_557 = _t573; }
{ V _t574 = Get(_t572, "dep");
dep_558 = _t574; }
{ V _t575 = Get(_t572, "SY");
SY_559 = _t575; } }
r3_560 = Fn((V _arrowThis583, int _argc576, V v_582, V _a579, V _a580, V _a581, V[] _rest577) => {
return ((V)((Round((ToNum(v_582) * 1000D)) / 1000D)));
}, 1, "", true);
gT_561 = Fn((V _arrowThis591, int _argc584, V y_590, V _a587, V _a588, V _a589, V[] _rest585) => {
return ((V)(FdLibm.Atan(((ToNum(Call(rT_557, V.Undef, Add(y_590, ((V)(1D))))) - ToNum(Call(rT_557, V.Undef, ((V)((ToNum(y_590) - 1D)))))) / 2D))));
}, 1, "", true);
X3_562 = FnTup((V _arrowThis601, int _argc592, V f_598, V y_599, V ridge_600, V _a597, V[] _rest593) => {
V ff_602 = default;
V r_603 = default;
ff_602 = Add(f_598, Call(TW_551, V.Undef, y_599));
r_603 = Add(Call(rT_557, V.Undef, y_599), (Truthy(ridge_600) ? Call(dep_558, V.Undef, y_599) : ((V)((-0.25)))));
return new Tup(((V)((50D + (ToNum(r_603) * FdLibm.Sin(ToNum(ff_602)))))), y_599, ((V)((ToNum(r_603) * FdLibm.Cos(ToNum(ff_602))))));
return default;
}, 3, "", true);
gl_563 = new JsStrBuf("");
L_564 = Arr();
InvokeC(F_554, "forEach", ref _ic[182], Fn((V _arrowThis611, int _argc604, V o_610, V _a607, V _a608, V _a609, V[] _rest605) => {
V vis_612 = default;
V zs_613 = default;
V C_614 = default;
V ra_615 = default;
V A3_616 = default;
V A_617 = default;
V B_618 = default;
V a_619 = default;
V bq_620 = default;
double vx_621 = 0;
double vy_622 = 0;
V vv_623 = default;
double of_624 = 0;
vis_612 = (false ? V.True : V.False);
zs_613 = ((V)(0D));
C_614 = InvokeC(SY_559, "map", ref _ic[148], Fn((V _arrowThis632, int _argc625, V y_631, V _a628, V _a629, V _a630, V[] _rest626) => {
V fm_633 = default;
V rm_634 = default;
double be_635 = 0;
V az_636 = default;
V g_637 = default;
Tup n_638 = default;
Tup m_639 = default;
V fz_640 = default;
V p0_641 = default;
Tup p1_642 = default;
double sx_643 = 0;
double sy_644 = 0;
V ln_645 = default;
double b_646 = 0;
fm_633 = Add(((V)((ToNum(Add(GetC(o_610, "fa", ref _ic[142]), GetC(o_610, "fb", ref _ic[143]))) / 2D))), Call(TW_551, V.Undef, y_631));
rm_634 = Call(rT_557, V.Undef, y_631);
be_635 = (FdLibm.Atan2(ToNum(Add(Call(dep_558, V.Undef, y_631), ((V)(0.25)))), (ToNum(rm_634) * ToNum(H_555))) * (Truthy(GetC(o_610, "side", ref _ic[144])) ? 1D : (-1D)));
az_636 = Add(fm_633, ((V)(be_635)));
g_637 = Call(gT_561, V.Undef, y_631);
n_638 = new Tup(((V)((FdLibm.Sin(ToNum(az_636)) * FdLibm.Cos(ToNum(g_637))))), ((V)((-FdLibm.Sin(ToNum(g_637))))), ((V)((FdLibm.Cos(ToNum(az_636)) * FdLibm.Cos(ToNum(g_637))))));
m_639 = new Tup(((V)((50D + (ToNum(rm_634) * FdLibm.Sin(ToNum(fm_633)))))), y_631, ((V)((ToNum(rm_634) * FdLibm.Cos(ToNum(fm_633))))));
fz_640 = Invoke(D_547, "facing", m_639.Get(0), m_639.Get(1), m_639.Get(2), n_638.Get(0), n_638.Get(1), n_638.Get(2));
if (GtN(fz_640, 0.02)) {
vis_612 = (true ? V.True : V.False);
}
zs_613 = Add(zs_613, Call(Z_550, V.Undef, m_639.Get(0), m_639.Get(1), m_639.Get(2)));
p0_641 = Call(proj_549, V.Undef, m_639.Get(0), m_639.Get(1), m_639.Get(2));
p1_642 = CallT(proj_549, V.Undef, Add(m_639.Get(0), n_638.Get(0)), Add(m_639.Get(1), n_638.Get(1)), Add(m_639.Get(2), n_638.Get(2)));
sx_643 = ((ToNum(p1_642.Get(0)) - ToNum(GetIdx(p0_641, 0D))) / ToNum(GetC(D_547, "kS", ref _ic[145])));
sy_644 = ((ToNum(p1_642.Get(1)) - ToNum(GetIdx(p0_641, 1D))) / ToNum(GetC(D_547, "kS", ref _ic[146])));
ln_645 = (((V)(Hypot(sx_643, sy_644, ToNum(fz_640)))) is var _t647 && Truthy(_t647) ? _t647 : ((V)(1D)));
b_646 = ((((sx_643 * ToNum(GetIdx(LV_27, 0D))) + (sy_644 * ToNum(GetIdx(LV_27, 1D)))) + (ToNum(fz_640) * ToNum(GetIdx(LV_27, 2D)))) / ToNum(ln_645));
return NewObj(2).Put("p", p0_641).Put("c", GetIdx(GetC(PS_548, "PAL", ref _ic[147]), Round((H385((0.3 + (0.95 * b_646)), 0D, 1D) * 24D)))).V;
return default;
}, 1, "", true));
if (!(Truthy(vis_612))) {
if (!SEqN(GetC(o_610, "on", ref _ic[149]), 0D)) {
Set(o_610, "on", ((V)(0D)));
InvokeC(GetC(o_610, "e", ref _ic[150]), "setAttribute", ref _ic[151], ((V)("d")), ((V)("M0 0")));
}
return default;
}
Set(o_610, "on", ((V)(1D)));
ra_615 = (SEqN(GetC(o_610, "side", ref _ic[152]), 1D) ? V.True : V.False);
A3_616 = InvokeC(YS_556, "map", ref _ic[154], FnTup((V _arrowThis655, int _argc648, V y_654, V _a651, V _a652, V _a653, V[] _rest649) => {
return CallT(X3_562, V.Undef, GetC(o_610, "fa", ref _ic[153]), y_654, ra_615);
}, 1, "", true));
A_617 = InvokeC(A3_616, "map", ref _ic[155], Fn((V _arrowThis663, int _argc656, V p_662, V _a659, V _a660, V _a661, V[] _rest657) => {
return Call(proj_549, V.Undef, GetIdx(p_662, 0D), GetIdx(p_662, 1D), GetIdx(p_662, 2D));
}, 1, "", true));
B_618 = InvokeC(YS_556, "map", ref _ic[157], Fn((V _arrowThis671, int _argc664, V y_670, V _a667, V _a668, V _a669, V[] _rest665) => {
Tup p_672 = default;
p_672 = CallT(X3_562, V.Undef, GetC(o_610, "fb", ref _ic[156]), y_670, (!(Truthy(ra_615)) ? V.True : V.False));
return Call(proj_549, V.Undef, p_672.Get(0), p_672.Get(1), p_672.Get(2));
return default;
}, 1, "", true));
InvokeC(GetC(o_610, "e", ref _ic[160]), "setAttribute", ref _ic[161], ((V)("d")), Call(polyD_16, V.Undef, InvokeC(A_617, "concat", ref _ic[159], InvokeC(B_618, "reverse", ref _ic[158]))));
a_619 = GetC(GetIdx(C_614, 0D), "p", ref _ic[162]);
bq_620 = GetC(GetIdx(C_614, (ToNum(GetC(C_614, "length", ref _ic[163])) - 1D)), "p", ref _ic[164]);
vx_621 = (ToNum(GetIdx(bq_620, 0D)) - ToNum(GetIdx(a_619, 0D)));
vy_622 = (ToNum(GetIdx(bq_620, 1D)) - ToNum(GetIdx(a_619, 1D)));
vv_623 = (((V)(((vx_621 * vx_621) + (vy_622 * vy_622)))) is var _t673 && Truthy(_t673) ? _t673 : ((V)(1D)));
Call(SA_31, V.Undef, GetC(o_610, "g", ref _ic[165]), ((V)("x1")), ((V)(H674(ToNum(GetIdx(a_619, 0D))))));
Call(SA_31, V.Undef, GetC(o_610, "g", ref _ic[166]), ((V)("y1")), ((V)(H674(ToNum(GetIdx(a_619, 1D))))));
Call(SA_31, V.Undef, GetC(o_610, "g", ref _ic[167]), ((V)("x2")), ((V)(H674(ToNum(GetIdx(bq_620, 0D))))));
Call(SA_31, V.Undef, GetC(o_610, "g", ref _ic[168]), ((V)("y2")), ((V)(H674(ToNum(GetIdx(bq_620, 1D))))));
of_624 = 0D;
InvokeC(C_614, "forEach", ref _ic[174], Fn((V _arrowThis683, int _argc675, V s_681, V i_682, V _a679, V _a680, V[] _rest676) => {
of_624 = Max(of_624, H385(((((ToNum(GetIdx(GetC(s_681, "p", ref _ic[169]), 0D)) - ToNum(GetIdx(a_619, 0D))) * vx_621) + ((ToNum(GetIdx(GetC(s_681, "p", ref _ic[170]), 1D)) - ToNum(GetIdx(a_619, 1D))) * vy_622)) / ToNum(vv_623)), 0D, 1D));
Call(SA_31, V.Undef, GetK(GetC(o_610, "st", ref _ic[171]), i_682), ((V)("offset")), ((V)(H674(of_624))));
Call(SA_31, V.Undef, GetK(GetC(o_610, "st", ref _ic[172]), i_682), ((V)("stop-color")), GetC(s_681, "c", ref _ic[173]));
return default;
}, 2, "", true));
if (!(Truthy(GetC(o_610, "side", ref _ic[175])))) {
gl_563.V(Call(runs_21, V.Undef, A_617, InvokeC(A3_616, "map", ref _ic[177], Fn((V _arrowThis692, int _argc684, V p_690, V i_691, V _a688, V _a689, V[] _rest685) => {
V ff_693 = default;
V g_694 = default;
ff_693 = Add(GetC(o_610, "fa", ref _ic[176]), Call(TW_551, V.Undef, GetK(YS_556, i_691)));
g_694 = Call(gT_561, V.Undef, GetK(YS_556, i_691));
return (GtN(Invoke(D_547, "facing", GetIdx(p_690, 0D), GetIdx(p_690, 1D), GetIdx(p_690, 2D), ((V)((FdLibm.Sin(ToNum(ff_693)) * FdLibm.Cos(ToNum(g_694))))), ((V)((-FdLibm.Sin(ToNum(g_694))))), ((V)((FdLibm.Cos(ToNum(ff_693)) * FdLibm.Cos(ToNum(g_694)))))), 0.05) ? V.True : V.False);
return default;
}, 2, "", true))));
}
InvokeC(L_564, "push", ref _ic[181], NewObj(3).Put("id", GetC(o_610, "id", ref _ic[178])).Put("e", GetC(o_610, "e", ref _ic[179])).Put("z", ((V)((ToNum(zs_613) / ToNum(GetC(SY_559, "length", ref _ic[180])))))).V);
return default;
}, 1, "", true));
InvokeC(L_564, "sort", ref _ic[185], Fn((V _arrowThis703, int _argc695, V a_701, V b_702, V _a699, V _a700, V[] _rest696) => {
return ((V)((ToNum(GetC(a_701, "z", ref _ic[183])) - ToNum(GetC(b_702, "z", ref _ic[184])))));
}, 2, "", true));
InvokeC(SN_43, "order", ref _ic[187], GetC(PS_548, "par", ref _ic[186]), L_564);
InvokeC(GetC(PS_548, "ln", ref _ic[188]), "setAttribute", ref _ic[189], ((V)("d")), (((V)(gl_563.Str)) is var _t704 && Truthy(_t704) ? _t704 : ((V)("M0 0"))));
t0_565 = CallT(proj_549, V.Undef, ((V)(50D)), GetC(sp_553, "y0", ref _ic[190]), ((V)(0D)));
t1_566 = CallT(proj_549, V.Undef, ((V)(50D)), GetC(sp_553, "y1", ref _ic[191]), ((V)(0D)));
Call(SA_31, V.Undef, GetC(PS_548, "lg", ref _ic[192]), ((V)("x1")), ((V)(H674(ToNum(t0_565.Get(0))))));
Call(SA_31, V.Undef, GetC(PS_548, "lg", ref _ic[193]), ((V)("y1")), ((V)(H674(ToNum(t0_565.Get(1))))));
Call(SA_31, V.Undef, GetC(PS_548, "lg", ref _ic[194]), ((V)("x2")), ((V)(H674(ToNum(t1_566.Get(0))))));
Call(SA_31, V.Undef, GetC(PS_548, "lg", ref _ic[195]), ((V)("y2")), ((V)(H674(ToNum(t1_566.Get(1))))));
return default;
}, 5, "", true);
resample_34 = Fn((V _arrowThis713, int _argc705, V Q_711, V n_712, V _a709, V _a710, V[] _rest706) => {
V L_714 = default;
V tot_715 = default;
V @out_716 = default;
double j_717 = 0;
L_714 = Arr(((V)(0D)));
{
double i_718 = 0;
i_718 = 1D;
while (true) {
if (!(Le(((V)(i_718)), GetC(Q_711, "length", ref _ic[196])))) break;
V a_720 = default;
V b_721 = default;
a_720 = GetIdx(Q_711, (i_718 - 1D));
b_721 = GetIdx(Q_711, (i_718 % ToNum(GetC(Q_711, "length", ref _ic[197]))));
InvokeC(L_714, "push", ref _ic[198], Add(GetIdx(L_714, (i_718 - 1D)), ((V)(Hypot((ToNum(GetIdx(b_721, 0D)) - ToNum(GetIdx(a_720, 0D))), (ToNum(GetIdx(b_721, 1D)) - ToNum(GetIdx(a_720, 1D))))))));
i_718++;
}
}
tot_715 = GetIdx(L_714, (ToNum(GetC(L_714, "length", ref _ic[199])) - 1D));
@out_716 = Arr();
j_717 = 0D;
{
double k_722 = 0;
k_722 = 0D;
while (true) {
if (!(Lt(((V)(k_722)), n_712))) break;
double s_724 = 0;
V a_725 = default;
V b_726 = default;
double u_727 = 0;
s_724 = ((ToNum(tot_715) * k_722) / ToNum(n_712));
while (LtN(GetIdx(L_714, (j_717 + 1D)), s_724)) {
j_717++;
}
a_725 = GetIdx(Q_711, j_717);
b_726 = GetIdx(Q_711, ((j_717 + 1D) % ToNum(GetC(Q_711, "length", ref _ic[200]))));
u_727 = ((s_724 - ToNum(GetIdx(L_714, j_717))) / ToNum((((V)((ToNum(GetIdx(L_714, (j_717 + 1D))) - ToNum(GetIdx(L_714, j_717))))) is var _t728 && Truthy(_t728) ? _t728 : ((V)(1D)))));
InvokeC(@out_716, "push", ref _ic[201], Arr(Add(GetIdx(a_725, 0D), ((V)(((ToNum(GetIdx(b_726, 0D)) - ToNum(GetIdx(a_725, 0D))) * u_727)))), Add(GetIdx(a_725, 1D), ((V)(((ToNum(GetIdx(b_726, 1D)) - ToNum(GetIdx(a_725, 1D))) * u_727))))));
k_722++;
}
}
return @out_716;
return default;
}, 2, "", true);
inside_35 = Fn((V _arrowThis738, int _argc729, V O_735, V x_736, V y_737, V _a734, V[] _rest730) => {
V c_739 = default;
c_739 = (false ? V.True : V.False);
{
double i_740 = 0;
double j_741 = 0;
i_740 = 0D;
j_741 = (ToNum(GetC(O_735, "length", ref _ic[202])) - 1D);
while (true) {
if (!(Lt(((V)(i_740)), GetC(O_735, "length", ref _ic[203])))) break;
V a_743 = default;
V b_744 = default;
a_743 = GetIdx(O_735, i_740);
b_744 = GetIdx(O_735, j_741);
if ((!SEq((Gt(GetIdx(a_743, 1D), y_737) ? V.True : V.False), (Gt(GetIdx(b_744, 1D), y_737) ? V.True : V.False)) && Lt(x_736, Add(((V)((((ToNum(GetIdx(b_744, 0D)) - ToNum(GetIdx(a_743, 0D))) * (ToNum(y_737) - ToNum(GetIdx(a_743, 1D)))) / (ToNum(GetIdx(b_744, 1D)) - ToNum(GetIdx(a_743, 1D)))))), GetIdx(a_743, 0D))))) {
c_739 = (!(Truthy(c_739)) ? V.True : V.False);
}
j_741 = i_740++;
}
}
return c_739;
return default;
}, 3, "", true);
segDist_36 = Fn((V _arrowThis754, int _argc745, V O_751, V x_752, V y_753, V _a750, V[] _rest746) => {
double m_755 = 0;
m_755 = 1000000000D;
{
double i_756 = 0;
i_756 = 0D;
while (true) {
if (!(Lt(((V)(i_756)), GetC(O_751, "length", ref _ic[204])))) break;
V a_758 = default;
V b_759 = default;
double vx_760 = 0;
double vy_761 = 0;
V L_762 = default;
double t_763 = 0;
double dx_764 = 0;
double dy_765 = 0;
double d_766 = 0;
a_758 = GetIdx(O_751, i_756);
b_759 = GetIdx(O_751, ((i_756 + 1D) % ToNum(GetC(O_751, "length", ref _ic[205]))));
vx_760 = (ToNum(GetIdx(b_759, 0D)) - ToNum(GetIdx(a_758, 0D)));
vy_761 = (ToNum(GetIdx(b_759, 1D)) - ToNum(GetIdx(a_758, 1D)));
L_762 = (((V)(((vx_760 * vx_760) + (vy_761 * vy_761)))) is var _t767 && Truthy(_t767) ? _t767 : ((V)(1D)));
t_763 = H385(((((ToNum(x_752) - ToNum(GetIdx(a_758, 0D))) * vx_760) + ((ToNum(y_753) - ToNum(GetIdx(a_758, 1D))) * vy_761)) / ToNum(L_762)), 0D, 1D);
dx_764 = (ToNum(Add(GetIdx(a_758, 0D), ((V)((vx_760 * t_763))))) - ToNum(x_752));
dy_765 = (ToNum(Add(GetIdx(a_758, 1D), ((V)((vy_761 * t_763))))) - ToNum(y_753));
d_766 = ((dx_764 * dx_764) + (dy_765 * dy_765));
if ((d_766 < m_755)) {
m_755 = d_766;
}
i_756++;
}
}
return ((V)(System.Math.Sqrt(m_755)));
return default;
}, 3, "", true);
sdist_37 = Fn((V _arrowThis777, int _argc768, V O_774, V x_775, V y_776, V _a773, V[] _rest769) => {
return ((V)(((Truthy(Call(inside_35, V.Undef, O_774, x_775, y_776)) ? 1D : (-1D)) * ToNum(Call(segDist_36, V.Undef, O_774, x_775, y_776)))));
}, 3, "", true);
halfW_38 = Fn((V _arrowThis786, int _argc778, V O_784, V y_785, V _a782, V _a783, V[] _rest779) => {
V lo_787 = default;
V hi_788 = default;
lo_787 = ((V)(1000000000D));
hi_788 = ((V)((-1000000000D)));
{
double i_789 = 0;
i_789 = 0D;
while (true) {
if (!(Lt(((V)(i_789)), GetC(O_784, "length", ref _ic[206])))) break;
V a_791 = default;
V b_792 = default;
a_791 = GetIdx(O_784, i_789);
b_792 = GetIdx(O_784, ((i_789 + 1D) % ToNum(GetC(O_784, "length", ref _ic[207]))));
if (((((ToNum(GetIdx(a_791, 1D)) - ToNum(y_785)) * (ToNum(GetIdx(b_792, 1D)) - ToNum(y_785))) <= 0D) && !SEq(GetIdx(a_791, 1D), GetIdx(b_792, 1D)))) {
V x_793 = default;
x_793 = Add(GetIdx(a_791, 0D), ((V)((((ToNum(GetIdx(b_792, 0D)) - ToNum(GetIdx(a_791, 0D))) * (ToNum(y_785) - ToNum(GetIdx(a_791, 1D)))) / (ToNum(GetIdx(b_792, 1D)) - ToNum(GetIdx(a_791, 1D)))))));
if (Lt(x_793, lo_787)) {
lo_787 = x_793;
}
if (Gt(x_793, hi_788)) {
hi_788 = x_793;
}
}
i_789++;
}
}
return ((V)((Lt(hi_788, lo_787) ? 0D : ((ToNum(hi_788) - ToNum(lo_787)) / 2D))));
return default;
}, 2, "", true);
offset_39 = Fn((V _arrowThis802, int _argc794, V O_800, V b_801, V _a798, V _a799, V[] _rest795) => {
V n_803 = default;
if (!(Truthy(b_801))) {
return O_800;
}
n_803 = GetC(O_800, "length", ref _ic[208]);
return InvokeC(O_800, "map", ref _ic[209], FnTup((V _arrowThis812, int _argc804, V p_810, V i_811, V _a808, V _a809, V[] _rest805) => {
V a_813 = default;
V c_814 = default;
double tx_815 = 0;
double ty_816 = 0;
V L_817 = default;
double nx_818 = 0;
double ny_819 = 0;
a_813 = GetIdx(O_800, (ToNum(Add(((V)((ToNum(i_811) - 1D))), n_803)) % ToNum(n_803)));
c_814 = GetIdx(O_800, (ToNum(Add(i_811, ((V)(1D)))) % ToNum(n_803)));
tx_815 = (ToNum(GetIdx(c_814, 0D)) - ToNum(GetIdx(a_813, 0D)));
ty_816 = (ToNum(GetIdx(c_814, 1D)) - ToNum(GetIdx(a_813, 1D)));
L_817 = (((V)(Hypot(tx_815, ty_816))) is var _t820 && Truthy(_t820) ? _t820 : ((V)(1D)));
nx_818 = ((-ty_816) / ToNum(L_817));
ny_819 = (tx_815 / ToNum(L_817));
if (!(Truthy(Call(inside_35, V.Undef, O_800, Add(GetIdx(p_810, 0D), ((V)((nx_818 * 0.4)))), Add(GetIdx(p_810, 1D), ((V)((ny_819 * 0.4)))))))) {
nx_818 = (-nx_818);
ny_819 = (-ny_819);
}
return new Tup(Add(GetIdx(p_810, 0D), ((V)((nx_818 * ToNum(b_801))))), Add(GetIdx(p_810, 1D), ((V)((ny_819 * ToNum(b_801))))));
return default;
}, 2, "", true));
return default;
}, 2, "", true);
pillowRings_40 = Fn((V _arrowThis831, int _argc821, V O_827, V T_828, V b_829, V K_830, V[] _rest822) => {
V R_832 = default;
R_832 = Arr();
{
double k_833 = 0;
k_833 = 0D;
while (true) {
if (!(Le(((V)(k_833)), K_830))) break;
double th_835 = 0;
th_835 = (((k_833 / ToNum(K_830)) * System.Math.PI) / 2D);
InvokeC(R_832, "push", ref _ic[210], NewObj(2).Put("z", ((V)((ToNum(T_828) * FdLibm.Sin(th_835))))).Put("Q", Call(offset_39, V.Undef, O_827, ((V)((ToNum(b_829) * (1D - FdLibm.Cos(th_835))))))).V);
k_833++;
}
}
return R_832;
return default;
}, 4, "", true);
pillowZ_41 = Fn((V _arrowThis845, int _argc836, V O_842, V T_843, V b_844, V _a841, V[] _rest837) => {
return Fn((V _arrowThis854, int _argc846, V x_852, V y_853, V _a850, V _a851, V[] _rest847) => {
V d_855 = default;
double u_856 = 0;
d_855 = Call(sdist_37, V.Undef, O_842, x_852, y_853);
if (LeN(d_855, 0D)) {
return ((V)(0D));
}
u_856 = Min(1D, (ToNum(d_855) / ToNum(b_844)));
return ((V)((ToNum(T_843) * System.Math.Sqrt((1D - ((1D - u_856) * (1D - u_856)))))));
return default;
}, 2, "", true);
}, 3, "", true);
MODELS_42 = NewObj(0).V;
SN_43 = Set(G("window"), "SN3D", NewObj(2).Put("MODELS", MODELS_42).Put("h", NewObj(25).Put("el", el_14).Put("pt", pt_15).Put("polyD", polyD_16).Put("polyW", polyW_18).Put("circD", circD_19).Put("ellD", ellD_20).Put("runs", runs_21).Put("resample", resample_34).Put("inside", inside_35).Put("sdist", sdist_37).Put("halfW", halfW_38).Put("offset", offset_39).Put("pillowRings", pillowRings_40).Put("pillowZ", pillowZ_41).Put("clamp", clamp_12).Put("SM", SM_13).Put("r2", r2_11).Put("rnd", rnd_22).Put("subs", subs_23).Put("decD", decD_26).Put("pal", pal_28).Put("pleatSet", pleatSet_29).Put("pleatDraw", pleatDraw_30).Put("longSet", longSet_32).Put("longDraw", longDraw_33).V).V);
Set(SN_43, "setup", Fn((V _arrowThis864, int _argc857, V c_863, V _a860, V _a861, V _a862, V[] _rest858) => {
try {
InvokeC(SN_43, "setup0", ref _ic[211], c_863);
} catch (System.Exception _ex865) {
V e_866 = default;
e_866 = Caught(_ex865);
InvokeC(Set(G("window"), "__SNERR", (GetC(G("window"), "__SNERR", ref _ic[214]) is var _t868 && Truthy(_t868) ? _t868 : Arr())), "push", ref _ic[215], ((V)(JsStrBuf.Begin().S("setup ").V(GetC(c_863, "key", ref _ic[212])).S(" ").V((e_866 is var _t867 && !Truthy(_t867) ? _t867 : GetC(e_866, "message", ref _ic[213]))).End())));
InvokeC(G("console"), "error", ref _ic[218], ((V)("SN3D setup")), GetC(c_863, "key", ref _ic[216]), (e_866 is var _t869 && !Truthy(_t869) ? _t869 : GetC(e_866, "stack", ref _ic[217])));
}
return default;
}, 1, "", true));
Set(SN_43, "setup0", Fn((V _arrowThis877, int _argc870, V c_876, V _a873, V _a874, V _a875, V[] _rest871) => {
V I_878 = default;
V key_879 = default;
V art_880 = default;
V items_881 = default;
V headA_882 = default;
V H_883 = default;
V M_884 = default;
V sk_885 = default;
V par_886 = default;
V df_887 = default;
V dOf_888 = default;
V fOf_889 = default;
V sOf_890 = default;
V S_891 = default;
V B_892 = default;
{ V _t893 = c_876;
if (_t893.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t893));
{ V _t894 = Get(_t893, "I");
I_878 = _t894; }
{ V _t895 = Get(_t893, "key");
key_879 = _t895; }
{ V _t896 = Get(_t893, "art");
art_880 = _t896; }
{ V _t897 = Get(_t893, "items");
items_881 = _t897; }
{ V _t898 = Get(_t893, "headA");
headA_882 = _t898; }
{ V _t899 = Get(_t893, "H");
H_883 = _t899; } }
M_884 = GetK(MODELS_42, key_879);
if ((!(Truthy(M_884)) || !(Truthy(headA_882)))) {
return default;
}
sk_885 = GetC(headA_882, "q", ref _ic[219]);
par_886 = GetC(GetC(sk_885, "e", ref _ic[220]), "parentNode", ref _ic[221]);
df_887 = (InvokeC(art_880, "querySelector", ref _ic[222], ((V)("defs"))) is var _t900 && Truthy(_t900) ? _t900 : InvokeC(art_880, "insertBefore", ref _ic[224], Call(el_14, V.Undef, ((V)("defs")), NewObj(0).V), GetC(art_880, "firstChild", ref _ic[223])));
dOf_888 = Fn((V _arrowThis908, int _argc901, V q_907, V _a904, V _a905, V _a906, V[] _rest902) => {
return (InvokeC(GetC(q_907, "e", ref _ic[225]), "getAttribute", ref _ic[226], ((V)("d"))) is var _t909 && Truthy(_t909) ? _t909 : ((V)("")));
}, 1, "", true);
fOf_889 = Fn((V _arrowThis917, int _argc910, V q_916, V _a913, V _a914, V _a915, V[] _rest911) => {
return ((InvokeC(GetC(q_916, "e", ref _ic[227]), "getAttribute", ref _ic[228], ((V)("fill"))) is var _t920 && Truthy(_t920) ? _t920 : ((GetC(GetC(q_916, "e", ref _ic[229]), "parentNode", ref _ic[230]) is var _t918 && !Truthy(_t918) ? _t918 : GetC(GetC(GetC(q_916, "e", ref _ic[231]), "parentNode", ref _ic[232]), "getAttribute", ref _ic[233])) is var _t919 && !Truthy(_t919) ? _t919 : InvokeC(GetC(GetC(q_916, "e", ref _ic[234]), "parentNode", ref _ic[235]), "getAttribute", ref _ic[236], ((V)("fill"))))) is var _t921 && Truthy(_t921) ? _t921 : ((V)("")));
}, 1, "", true);
sOf_890 = Fn((V _arrowThis929, int _argc922, V q_928, V _a925, V _a926, V _a927, V[] _rest923) => {
return ((InvokeC(GetC(q_928, "e", ref _ic[237]), "getAttribute", ref _ic[238], ((V)("stroke"))) is var _t932 && Truthy(_t932) ? _t932 : ((GetC(GetC(q_928, "e", ref _ic[239]), "parentNode", ref _ic[240]) is var _t930 && !Truthy(_t930) ? _t930 : GetC(GetC(GetC(q_928, "e", ref _ic[241]), "parentNode", ref _ic[242]), "getAttribute", ref _ic[243])) is var _t931 && !Truthy(_t931) ? _t931 : InvokeC(GetC(GetC(q_928, "e", ref _ic[244]), "parentNode", ref _ic[245]), "getAttribute", ref _ic[246], ((V)("stroke"))))) is var _t933 && Truthy(_t933) ? _t933 : ((V)("")));
}, 1, "", true);
S_891 = NewObj(25).Put("I", I_878).Put("key", key_879).Put("art", art_880).Put("items", items_881).Put("headA", headA_882).Put("H", H_883).Put("sk", sk_885).Put("par", par_886).Put("df", df_887).Put("u", GetC(I_878, "u", ref _ic[247])).Put("HX", GetC(headA_882, "cx", ref _ic[248])).Put("HY", GetC(headA_882, "cy", ref _ic[249])).Put("d", dOf_888).Put("f", fOf_889).Put("s", sOf_890).Put("el", el_14).Put("hide", Fn((V _arrowThis941, int _argc934, V pred_940, V _a937, V _a938, V _a939, V[] _rest935) => {
return InvokeC(items_881, "filter", ref _ic[253], Fn((V _arrowThis949, int _argc942, V q_948, V _a945, V _a946, V _a947, V[] _rest943) => {
if (((SEq(q_948, sk_885) || SEqS(GetC(q_948, "role", ref _ic[250]), "xHide")) || !(Truthy(Call(pred_940, V.Undef, q_948))))) {
return (false ? V.True : V.False);
}
Set(q_948, "role", ((V)("xHide")));
Set(GetC(GetC(q_948, "e", ref _ic[251]), "style", ref _ic[252]), "display", ((V)("none")));
return (true ? V.True : V.False);
return default;
}, 1, "", true));
}, 1, "hide", true)).Put("path", Fn((V _arrowThis959, int _argc950, V a_956, V p_957, V before_958, V _a955, V[] _rest951) => {
return Call(el_14, V.Undef, ((V)("path")), a_956, (p_957 is var _t960 && Truthy(_t960) ? _t960 : GetC(S_891, "LG", ref _ic[254])), before_958);
}, 3, "path", true)).Put("g", Fn((V _arrowThis969, int _argc961, V p_967, V before_968, V _a965, V _a966, V[] _rest962) => {
return Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, (p_967 is var _t970 && Truthy(_t970) ? _t970 : GetC(S_891, "LG", ref _ic[255])), before_968);
}, 2, "g", true)).Put("outline", Fn((V _arrowThis979, int _argc971, V q_977, V n_978, V _a975, V _a976, V[] _rest972) => {
return Call(resample_34, V.Undef, InvokeC(InvokeC(H_883, "flat", ref _ic[257], GetC(q_977, "segs", ref _ic[256]), ((V)(8D))), "filter", ref _ic[258], Fn((V _arrowThis989, int _argc980, V p_986, V i_987, V A_988, V _a985, V[] _rest981) => {
return ((!(Truthy(i_987)) || (Hypot((ToNum(GetIdx(p_986, 0D)) - ToNum(GetIdx(GetIdx(A_988, (ToNum(i_987) - 1D)), 0D))), (ToNum(GetIdx(p_986, 1D)) - ToNum(GetIdx(GetIdx(A_988, (ToNum(i_987) - 1D)), 1D)))) > 0.01)) ? V.True : V.False);
}, 3, "", true)), (n_978 is var _t990 && Truthy(_t990) ? _t990 : ((V)(64D))));
}, 2, "outline", true)).Put("rgrad", Fn((V _arrowThis1000, int _argc991, V id_997, V st_998, V o_999, V _a996, V[] _rest992) => {
V g_1001 = default;
g_1001 = Call(el_14, V.Undef, ((V)("radialGradient")), Object_assign(NewObj(4).Put("id", Add(id_997, GetC(I_878, "u", ref _ic[259]))).Put("cx", ((V)("38%"))).Put("cy", ((V)("30%"))).Put("r", ((V)("75%"))).V, (o_999 is var _t1002 && Truthy(_t1002) ? _t1002 : NewObj(0).V)), df_887);
InvokeC(st_998, "forEach", ref _ic[260], Fn((V _arrowThis1016, int _argc1003, V _a1005, V _a1006, V _a1007, V _a1008, V[] _rest1004) => {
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
return ((V)(JsStrBuf.Begin().S("url(#").V(id_997).V(GetC(I_878, "u", ref _ic[261])).S(")").End()));
return default;
}, 3, "rgrad", true)).Put("lgrad", Fn((V _arrowThis1026, int _argc1017, V id_1023, V st_1024, V o_1025, V _a1022, V[] _rest1018) => {
V g_1027 = default;
g_1027 = Call(el_14, V.Undef, ((V)("linearGradient")), Object_assign(NewObj(5).Put("id", Add(id_1023, GetC(I_878, "u", ref _ic[262]))).Put("x1", ((V)(0D))).Put("y1", ((V)(0D))).Put("x2", ((V)(1D))).Put("y2", ((V)(0D))).V, (o_1025 is var _t1028 && Truthy(_t1028) ? _t1028 : NewObj(0).V)), df_887);
InvokeC(st_1024, "forEach", ref _ic[263], Fn((V _arrowThis1042, int _argc1029, V _a1031, V _a1032, V _a1033, V _a1034, V[] _rest1030) => {
V of_1037 = default;
V cl_1039 = default;
V op_1041 = default;
{ V _t1035 = ListOf(_a1031);
{ V _t1036 = GetIdx(_t1035, 0D);
of_1037 = _t1036; }
{ V _t1038 = GetIdx(_t1035, 1D);
cl_1039 = _t1038; }
{ V _t1040 = GetIdx(_t1035, 2D);
op_1041 = _t1040; }
}
return Call(el_14, V.Undef, ((V)("stop")), (!op_1041.IsNullish ? NewObj(3).Put("offset", of_1037).Put("stop-color", cl_1039).Put("stop-opacity", op_1041).V : NewObj(2).Put("offset", of_1037).Put("stop-color", cl_1039).V), g_1027);
}, 1, "", true));
return ((V)(JsStrBuf.Begin().S("url(#").V(id_1023).V(GetC(I_878, "u", ref _ic[264])).S(")").End()));
return default;
}, 3, "lgrad", true)).Put("clip", Fn((V _arrowThis1050, int _argc1043, V id_1049, V _a1046, V _a1047, V _a1048, V[] _rest1044) => {
V cp_1051 = default;
cp_1051 = Call(el_14, V.Undef, ((V)("clipPath")), NewObj(1).Put("id", Add(id_1049, GetC(I_878, "u", ref _ic[265]))).V, df_887);
return NewObj(2).Put("p", Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("d", ((V)("M0 0"))).V, cp_1051)).Put("url", ((V)(JsStrBuf.Begin().S("url(#").V(id_1049).V(GetC(I_878, "u", ref _ic[266])).S(")").End()))).V;
return default;
}, 1, "clip", true)).Put("dk", Fn((V _arrowThis1060, int _argc1052, V q_1058, V k_1059, V _a1056, V _a1057, V[] _rest1053) => {
return (!(!(Truthy((GetC(GetC(q_1058, "e", ref _ic[267]), "closest", ref _ic[268]) is var _t1061 && !Truthy(_t1061) ? _t1061 : InvokeC(GetC(q_1058, "e", ref _ic[269]), "closest", ref _ic[270], ((V)((Truthy(k_1059) ? JsStrBuf.Begin().S("[data-k=\"").V(k_1059).S("\"]").End() : "[data-k]")))))))) ? V.True : V.False);
}, 2, "dk", true)).Put("decals", Fn((V _arrowThis1070, int _argc1062, V pred_1068, V par_1069, V _a1066, V _a1067, V[] _rest1063) => {
return InvokeC(InvokeC(S_891, "hide", ref _ic[276], pred_1068), "map", ref _ic[277], Fn((V _arrowThis1078, int _argc1071, V q_1077, V _a1074, V _a1075, V _a1076, V[] _rest1072) => {
V a_1079 = default;
a_1079 = NewObj(0).V;
InvokeC(DA_24, "forEach", ref _ic[272], Fn((V _arrowThis1087, int _argc1080, V k_1086, V _a1083, V _a1084, V _a1085, V[] _rest1081) => {
V v_1088 = default;
v_1088 = Call(inh_25, V.Undef, GetC(q_1077, "e", ref _ic[271]), k_1086);
if (!v_1088.IsNullish) {
SetK(a_1079, k_1086, v_1088);
}
return default;
}, 1, "", true));
if (GetC(a_1079, "fill", ref _ic[273]).IsNullish) {
Set(a_1079, "fill", ((V)("#000")));
}
return NewObj(3).Put("e", Call(el_14, V.Undef, ((V)("path")), a_1079, (par_1069 is var _t1089 && Truthy(_t1089) ? _t1089 : GetC(S_891, "LG", ref _ic[274])))).Put("L", Call(subs_23, V.Undef, GetC(q_1077, "segs", ref _ic[275]), ((V)(6D)))).Put("q", q_1077).V;
return default;
}, 1, "", true));
}, 2, "decals", true)).V;
Set(S_891, "gB", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, par_886, GetC(sk_885, "e", ref _ic[278])));
Set(S_891, "LG", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, par_886, GetC(GetC(sk_885, "e", ref _ic[279]), "nextSibling", ref _ic[280])));
B_892 = Set(I_878, "bk", Object_assign(NewObj(10).Put("kind", key_879).Put("sn", ((V)(1D))).Put("bodyG", GetC(c_876, "bodyG", ref _ic[281])).Put("d", ((V)(""))).Put("ya", ((V)(30D))).Put("yb", ((V)(90D))).Put("rx", ((V)(30D))).Put("rT", Fn((V _arrowThis1096, int _argc1090, V _a1092, V _a1093, V _a1094, V _a1095, V[] _rest1091) => {
return ((V)(20D));
}, 0, "rT", true)).Put("S", S_891).Put("M", M_884).V, (InvokeC(M_884, "setup", ref _ic[282], S_891) is var _t1097 && Truthy(_t1097) ? _t1097 : NewObj(0).V)));
if (Truthy(GetC(B_892, "zE", ref _ic[283]))) {
Set(I_878, "zE", GetC(B_892, "zE", ref _ic[284]));
}
return default;
}, 1, "", true));
Set(SN_43, "draw", Fn((V _arrowThis1105, int _argc1098, V c_1104, V _a1101, V _a1102, V _a1103, V[] _rest1099) => {
try {
InvokeC(SN_43, "draw0", ref _ic[285], c_1104);
} catch (System.Exception _ex1106) {
V e_1107 = default;
e_1107 = Caught(_ex1106);
if (!(Truthy(GetC(SN_43, "err", ref _ic[286])))) {
Set(SN_43, "err", ((V)(1D)));
InvokeC(Set(G("window"), "__SNERR", (GetC(G("window"), "__SNERR", ref _ic[293]) is var _t1110 && Truthy(_t1110) ? _t1110 : Arr())), "push", ref _ic[294], ((V)(JsStrBuf.Begin().S("draw ").V((GetC(GetC(c_1104, "I", ref _ic[287]), "bk", ref _ic[288]) is var _t1108 && !Truthy(_t1108) ? _t1108 : GetC(GetC(GetC(c_1104, "I", ref _ic[289]), "bk", ref _ic[290]), "kind", ref _ic[291]))).S(" ").V((e_1107 is var _t1109 && !Truthy(_t1109) ? _t1109 : GetC(e_1107, "message", ref _ic[292]))).End())));
InvokeC(G("console"), "error", ref _ic[301], ((V)("SN3D draw")), (GetC(GetC(c_1104, "I", ref _ic[295]), "bk", ref _ic[296]) is var _t1111 && !Truthy(_t1111) ? _t1111 : GetC(GetC(GetC(c_1104, "I", ref _ic[297]), "bk", ref _ic[298]), "kind", ref _ic[299])), (e_1107 is var _t1112 && !Truthy(_t1112) ? _t1112 : GetC(e_1107, "stack", ref _ic[300])));
}
}
return default;
}, 1, "", true));
Set(SN_43, "draw0", Fn((V _arrowThis1120, int _argc1113, V c_1119, V _a1116, V _a1117, V _a1118, V[] _rest1114) => {
V I_1121 = default;
V P_1122 = default;
V now_1123 = default;
V sph_1124 = default;
V sphZ_1125 = default;
V glob_1126 = default;
V H_1127 = default;
V HY_1128 = default;
V B_1129 = default;
V M_1130 = default;
V dt_1131 = default;
double ts_1132 = 0;
double tg_1133 = 0;
double ly_1134 = 0;
V Q_1135 = default;
Tup g0_1136 = default;
Tup g1_1137 = default;
V D_1138 = default;
{ V _t1139 = c_1119;
if (_t1139.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1139));
{ V _t1140 = Get(_t1139, "I");
I_1121 = _t1140; }
{ V _t1141 = Get(_t1139, "P");
P_1122 = _t1141; }
{ V _t1142 = Get(_t1139, "now");
now_1123 = _t1142; }
{ V _t1143 = Get(_t1139, "sph");
sph_1124 = _t1143; }
{ V _t1144 = Get(_t1139, "sphZ");
sphZ_1125 = _t1144; }
{ V _t1145 = Get(_t1139, "glob");
glob_1126 = _t1145; }
{ V _t1146 = Get(_t1139, "H");
H_1127 = _t1146; }
{ V _t1147 = Get(_t1139, "HY");
HY_1128 = _t1147; } }
B_1129 = GetC(I_1121, "bk", ref _ic[302]);
M_1130 = (B_1129 is var _t1148 && !Truthy(_t1148) ? _t1148 : GetC(B_1129, "M", ref _ic[303]));
if (!(Truthy(M_1130))) {
return default;
}
dt_1131 = (GetC(c_1119, "dtS", ref _ic[304]) is var _t1149 && Truthy(_t1149) ? _t1149 : ((V)(0.016)));
ts_1132 = (ToNum(now_1123) / 1000D);
tg_1133 = ((((ToNum(GetC(P_1122, "x", ref _ic[305])) * 1.4) + (ToNum(GetC(P_1122, "tilt", ref _ic[306])) * 0.5)) + (ToNum(GetC(P_1122, "lean", ref _ic[307])) * 1.5)) + (ToNum(GetC(P_1122, "turn", ref _ic[308])) * 12D));
ly_1134 = (ToNum(GetC(P_1122, "lift", ref _ic[309])) - (ToNum(GetC(c_1119, "sq", ref _ic[310])) * 8D));
Q_1135 = (GetC(B_1129, "__q", ref _ic[311]) is var _t1150 && Truthy(_t1150) ? _t1150 : Set(B_1129, "__q", NewObj(4).Put("p", ((V)(tg_1133))).Put("v", ((V)(0D))).Put("l", ((V)(ly_1134))).Put("lv", ((V)(0D))).V));
OpSet(Q_1135, "v", 0, ((V)(((((tg_1133 - ToNum(GetC(Q_1135, "p", ref _ic[312]))) * 120D) - (ToNum(GetC(Q_1135, "v", ref _ic[313])) * 7D)) * ToNum(dt_1131)))));
OpSet(Q_1135, "p", 0, ((V)((ToNum(GetC(Q_1135, "v", ref _ic[314])) * ToNum(dt_1131)))));
OpSet(Q_1135, "lv", 0, ((V)(((((ly_1134 - ToNum(GetC(Q_1135, "l", ref _ic[315]))) * 140D) - (ToNum(GetC(Q_1135, "lv", ref _ic[316])) * 7.5)) * ToNum(dt_1131)))));
OpSet(Q_1135, "l", 0, ((V)((ToNum(GetC(Q_1135, "lv", ref _ic[317])) * ToNum(dt_1131)))));
g0_1136 = CallT(glob_1126, V.Undef, ((V)(40D)), HY_1128);
g1_1137 = CallT(glob_1126, V.Undef, ((V)(60D)), HY_1128);
D_1138 = Object_assign(NewObj(0).V, c_1119, NewObj(12).Put("B", B_1129).Put("ts", ((V)(ts_1132))).Put("P3", sph_1124).Put("Z3", sphZ_1125).Put("kS", ((V)((Hypot((ToNum(g1_1137.Get(0)) - ToNum(g0_1136.Get(0))), (ToNum(g1_1137.Get(1)) - ToNum(g0_1136.Get(1)))) / 20D)))).Put("ox", ((V)(H385((ToNum(GetC(Q_1135, "p", ref _ic[318])) - tg_1133), (-12D), 12D)))).Put("oy", ((V)(H385((ToNum(GetC(Q_1135, "l", ref _ic[319])) - ly_1134), (-6D), 6D)))).Put("front", ((V)((ToNum(GetC(c_1119, "cyh", ref _ic[320])) * ToNum(GetC(c_1119, "cp", ref _ic[321])))))).Put("bv", Fn((V _arrowThis1158, int _argc1151, V k_1157, V _a1154, V _a1155, V _a1156, V[] _rest1152) => {
double v_1159 = 0;
v_1159 = ToNum(GetK(P_1122, k_1157));
return ((V)(((v_1159 == v_1159) ? v_1159 : 0D)));
return default;
}, 1, "bv", true)).Put("hull", Fn((V _arrowThis1167, int _argc1160, V pts_1166, V _a1163, V _a1164, V _a1165, V[] _rest1161) => {
return Call(polyD_16, V.Undef, InvokeC(H_1127, "hull", ref _ic[322], pts_1166));
}, 1, "hull", true)).Put("set", Fn((V _arrowThis1177, int _argc1168, V e_1174, V a_1175, V v_1176, V _a1173, V[] _rest1169) => {
return InvokeC(e_1174, "setAttribute", ref _ic[323], a_1175, v_1176);
}, 3, "set", true)).Put("facing", Fn((V _arrowThis1190, int _argc1178, V x_1184, V y_1185, V z_1186, V nx_1187, V[] _rest1179) => {
V ny_1188 = default;
V nz_1189 = default;
ny_1188 = (_argc1178 > 4 ? _rest1179[0] : V.Undef);
nz_1189 = (_argc1178 > 5 ? _rest1179[1] : V.Undef);
return ((V)((ToNum(Call(sphZ_1125, V.Undef, Add(x_1184, nx_1187), Add(y_1185, ny_1188), Add(z_1186, nz_1189))) - ToNum(Call(sphZ_1125, V.Undef, x_1184, y_1185, z_1186)))));
}, 6, "facing", true)).V);
InvokeC(M_1130, "draw", ref _ic[324], B_1129, D_1138);
return default;
}, 1, "", true));
Set(SN_43, "order", Fn((V _arrowThis1200, int _argc1191, V g_1197, V list_1198, V key_1199, V _a1196, V[] _rest1192) => {
V k_1201 = default;
k_1201 = InvokeC(InvokeC(list_1198, "map", ref _ic[326], Fn((V _arrowThis1209, int _argc1202, V o_1208, V _a1205, V _a1206, V _a1207, V[] _rest1203) => {
return GetC(o_1208, "id", ref _ic[325]);
}, 1, "", true)), "join", ref _ic[327], ((V)(",")));
if (SEq(GetC(g_1197, "__ok", ref _ic[328]), k_1201)) {
return default;
}
Set(g_1197, "__ok", k_1201);
InvokeC(list_1198, "forEach", ref _ic[331], Fn((V _arrowThis1217, int _argc1210, V o_1216, V _a1213, V _a1214, V _a1215, V[] _rest1211) => {
return InvokeC(g_1197, "appendChild", ref _ic[330], GetC(o_1216, "e", ref _ic[329]));
}, 1, "", true));
return default;
}, 3, "", true));
sphereHull_44 = Fn((V _arrowThis1228, int _argc1218, V D_1224, V c_1225, V r_1226, V n_1227, V[] _rest1219) => {
V o_1229 = default;
o_1229 = Arr();
n_1227 = (n_1227 is var _t1230 && Truthy(_t1230) ? _t1230 : ((V)(8D)));
{
double i_1231 = 0;
i_1231 = 0D;
while (true) {
if (!(Le(((V)(i_1231)), n_1227))) break;
double th_1233 = 0;
double cr_1234 = 0;
V y_1235 = default;
th_1233 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_1231) / ToNum(n_1227)));
cr_1234 = FdLibm.Cos(th_1233);
y_1235 = Add(GetIdx(c_1225, 1D), ((V)((ToNum(r_1226) * FdLibm.Sin(th_1233)))));
if ((cr_1234 < 0.01)) {
InvokeC(o_1229, "push", ref _ic[333], InvokeC(D_1224, "P3", ref _ic[332], GetIdx(c_1225, 0D), y_1235, GetIdx(c_1225, 2D)));
goto _cont1232;
}
{
double k_1236 = 0;
k_1236 = 0D;
while (true) {
if (!((k_1236 < (2D * ToNum(n_1227))))) break;
double f_1238 = 0;
f_1238 = ((k_1236 / (2D * ToNum(n_1227))) * TAU_9);
InvokeC(o_1229, "push", ref _ic[335], InvokeC(D_1224, "P3", ref _ic[334], Add(GetIdx(c_1225, 0D), ((V)(((ToNum(r_1226) * cr_1234) * FdLibm.Sin(f_1238))))), y_1235, Add(GetIdx(c_1225, 2D), ((V)(((ToNum(r_1226) * cr_1234) * FdLibm.Cos(f_1238)))))));
k_1236++;
}
}
_cont1232: ;
i_1231++;
}
}
return o_1229;
return default;
}, 4, "", true);
Set(GetC(SN_43, "h", ref _ic[336]), "sphereHull", sphereHull_44);
tubeD_45 = Fn((V _arrowThis1248, int _argc1239, V D_1245, V C_1246, V R_1247, V _a1244, V[] _rest1240) => {
JsStrBuf d_1249 = null;
V SP_1250 = default;
d_1249 = JsStrBuf.Local("");
SP_1250 = InvokeC(C_1246, "map", ref _ic[337], Fn((V _arrowThis1259, int _argc1251, V c_1257, V i_1258, V _a1255, V _a1256, V[] _rest1252) => {
return Call(sphereHull_44, V.Undef, D_1245, c_1257, GetK(R_1247, i_1258), ((V)(5D)));
}, 2, "", true));
{
double i_1260 = 0;
i_1260 = 0D;
while (true) {
if (!((i_1260 < (ToNum(GetC(C_1246, "length", ref _ic[338])) - 1D)))) break;
d_1249.V(Call(polyW_18, V.Undef, InvokeC(GetC(D_1245, "H", ref _ic[340]), "hull", ref _ic[341], InvokeC(GetIdx(SP_1250, i_1260), "concat", ref _ic[339], GetIdx(SP_1250, (i_1260 + 1D))))));
i_1260++;
}
}
return ((V)(d_1249.Str));
return default;
}, 3, "", true);
Set(GetC(SN_43, "h", ref _ic[342]), "tubeD", tubeD_45);
pillowHull_46 = Fn((V _arrowThis1273, int _argc1262, V D_1268, V rings_1269, V z0_1270, V sg_1271, V[] _rest1263) => {
V o_1274 = default;
V extra_1272 = default;
extra_1272 = (_argc1262 > 4 ? _rest1263[0] : V.Undef);
o_1274 = (Truthy(extra_1272) ? InvokeC(extra_1272, "slice", ref _ic[343]) : Arr());
InvokeC(rings_1269, "forEach", ref _ic[349], Fn((V _arrowThis1282, int _argc1275, V R_1281, V _a1278, V _a1279, V _a1280, V[] _rest1276) => {
return InvokeC(GetC(R_1281, "Q", ref _ic[347]), "forEach", ref _ic[348], Fn((V _arrowThis1290, int _argc1283, V p_1289, V _a1286, V _a1287, V _a1288, V[] _rest1284) => {
return InvokeC(o_1274, "push", ref _ic[346], InvokeC(D_1268, "P3", ref _ic[345], GetIdx(p_1289, 0D), GetIdx(p_1289, 1D), Add(z0_1270, ((V)((ToNum(sg_1271) * ToNum(GetC(R_1281, "z", ref _ic[344]))))))));
}, 1, "", true));
}, 1, "", true));
return o_1274;
return default;
}, 5, "", true);
Set(GetC(SN_43, "h", ref _ic[350]), "pillowHull", pillowHull_46);
Set(GetC(SN_43, "h", ref _ic[354]), "frontArc", Fn((V _arrowThis1301, int _argc1291, V D_1297, V r_1298, V y_1299, V n_1300, V[] _rest1292) => {
V v_1302 = default;
V i0_1303 = default;
V o_1304 = default;
v_1302 = Arr();
{
double k_1305 = 0;
k_1305 = 0D;
while (true) {
if (!(Lt(((V)(k_1305)), n_1300))) break;
double f_1307 = 0;
f_1307 = ((k_1305 / ToNum(n_1300)) * TAU_9);
InvokeC(v_1302, "push", ref _ic[351], (GtN(Invoke(D_1297, "facing", ((V)((50D + (ToNum(r_1298) * FdLibm.Sin(f_1307))))), y_1299, ((V)((ToNum(r_1298) * FdLibm.Cos(f_1307)))), ((V)(FdLibm.Sin(f_1307))), ((V)(0D)), ((V)(FdLibm.Cos(f_1307)))), (-0.002)) ? V.True : V.False));
k_1305++;
}
}
i0_1303 = InvokeC(v_1302, "findIndex", ref _ic[352], Fn((V _arrowThis1316, int _argc1308, V o_1314, V k_1315, V _a1312, V _a1313, V[] _rest1309) => {
return (o_1314 is var _t1317 && !Truthy(_t1317) ? _t1317 : (!(Truthy(GetIdx(v_1302, (ToNum(Add(((V)((ToNum(k_1315) - 1D))), n_1300)) % ToNum(n_1300))))) ? V.True : V.False));
}, 2, "", true));
if (LtN(i0_1303, 0D)) {
i0_1303 = ((V)(0D));
}
o_1304 = Arr();
{
double j_1318 = 0;
j_1318 = 0D;
while (true) {
if (!(Le(((V)(j_1318)), n_1300))) break;
double k_1320 = 0;
k_1320 = (ToNum(Add(i0_1303, ((V)(j_1318)))) % ToNum(n_1300));
if (!(Truthy(GetIdx(v_1302, k_1320)))) {
break;
}
InvokeC(o_1304, "push", ref _ic[353], ((V)(((ToNum(Add(i0_1303, ((V)(j_1318)))) / ToNum(n_1300)) * TAU_9))));
j_1318++;
}
}
return o_1304;
return default;
}, 4, "", true));
Set(MODELS_42, "corny", NewObj(2).Put("setup", Fn((V _self1321, int _argc1322, V S_1328, V _a1325, V _a1326, V _a1327, V[] _rest1323) => {
V sk_1329 = default;
V O_1330 = default;
V rT_1331 = default;
double EL_1332 = 0;
V red_1333 = default;
V RF_1334 = default;
V pk_1335 = default;
V PF_1336 = default;
V popF_1337 = default;
V sh_1338 = default;
V st_1339 = default;
V bed_1340 = default;
V cl_1341 = default;
V KG_1342 = default;
V rim_1343 = default;
V rimL_1344 = default;
V K_1345 = default;
V add_1346 = default;
if (_self1321.IsNullish) _self1321 = GlobalV;
{ V _t1347 = S_1328;
if (_t1347.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1347));
{ V _t1348 = Get(_t1347, "sk");
sk_1329 = _t1348; } }
O_1330 = InvokeC(S_1328, "outline", ref _ic[355], sk_1329, ((V)(64D)));
rT_1331 = Fn((V _arrowThis1356, int _argc1349, V y_1355, V _a1352, V _a1353, V _a1354, V[] _rest1350) => {
return Call(halfW_38, V.Undef, O_1330, Call(clamp_12, V.Undef, y_1355, ((V)(41.2)), ((V)(86.8))));
}, 1, "", true);
EL_1332 = 0.11;
red_1333 = GetC((InvokeC(GetC(S_1328, "items", ref _ic[359]), "find", ref _ic[360], Fn((V _arrowThis1364, int _argc1357, V q_1363, V _a1360, V _a1361, V _a1362, V[] _rest1358) => {
return (GetC(q_1363, "inBody", ref _ic[356]) is var _t1365 && !Truthy(_t1365) ? _t1365 : InvokeC(NewRegExp(RX0, "^M15\\.00 41", ""), "test", ref _ic[358], InvokeC(S_1328, "d", ref _ic[357], q_1363)));
}, 1, "", true)) is var _t1366 && Truthy(_t1366) ? _t1366 : NewObj(0).V), "e", ref _ic[361]);
RF_1334 = (Truthy(red_1333) ? InvokeC(red_1333, "getAttribute", ref _ic[362], ((V)("fill"))) : ((V)("#f0464e")));
pk_1335 = InvokeC(S_1328, "hide", ref _ic[373], Fn((V _arrowThis1374, int _argc1367, V q_1373, V _a1370, V _a1371, V _a1372, V[] _rest1368) => {
return (((GetC(q_1373, "inBody", ref _ic[363]) is var _t1375 && !Truthy(_t1375) ? _t1375 : GetC(GetC(q_1373, "e", ref _ic[364]), "parentNode", ref _ic[365])) is var _t1376 && !Truthy(_t1376) ? _t1376 : GetC(GetC(GetC(q_1373, "e", ref _ic[366]), "parentNode", ref _ic[367]), "getAttribute", ref _ic[368])) is var _t1378 && !Truthy(_t1378) ? _t1378 : InvokeC(NewRegExp(RX1, "translate", ""), "test", ref _ic[372], (InvokeC(GetC(GetC(q_1373, "e", ref _ic[369]), "parentNode", ref _ic[370]), "getAttribute", ref _ic[371], ((V)("transform"))) is var _t1377 && Truthy(_t1377) ? _t1377 : ((V)("")))));
}, 1, "", true));
PF_1336 = GetC((InvokeC(pk_1335, "find", ref _ic[376], Fn((V _arrowThis1386, int _argc1379, V q_1385, V _a1382, V _a1383, V _a1384, V[] _rest1380) => {
return InvokeC(NewRegExp(RX2, "^url", ""), "test", ref _ic[375], InvokeC(S_1328, "f", ref _ic[374], q_1385));
}, 1, "", true)) is var _t1387 && Truthy(_t1387) ? _t1387 : NewObj(0).V), "e", ref _ic[377]);
popF_1337 = (Truthy(PF_1336) ? InvokeC(PF_1336, "getAttribute", ref _ic[378], ((V)("fill"))) : ((V)("#fff2c8")));
InvokeC(S_1328, "hide", ref _ic[382], Fn((V _arrowThis1395, int _argc1388, V q_1394, V _a1391, V _a1392, V _a1393, V[] _rest1389) => {
return (GetC(q_1394, "inBody", ref _ic[379]) is var _t1396 && !Truthy(_t1396) ? _t1396 : InvokeC(NewRegExp(RX3, "^(M15\\.00 41|M33\\.90 41|M57\\.00 41|M75\\.90 41|M13\\.5 39\\.5|M15 40\\.6)", ""), "test", ref _ic[381], InvokeC(S_1328, "d", ref _ic[380], q_1394)));
}, 1, "", true));
sh_1338 = InvokeC(S_1328, "path", ref _ic[384], NewObj(1).Put("fill", InvokeC(S_1328, "lgrad", ref _ic[383], ((V)("cnsh")), Arr(Arr(((V)(0D)), ((V)("#7a2a22")), ((V)(0.34))), Arr(((V)(0.14)), ((V)("#7a2a22")), ((V)(0.08))), Arr(((V)(0.3)), ((V)("#ffffff")), ((V)(0.32))), Arr(((V)(0.46)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.76)), ((V)("#5a1a14")), ((V)(0.05))), Arr(((V)(1D)), ((V)("#5a1a14")), ((V)(0.4)))))).V);
st_1339 = InvokeC(S_1328, "path", ref _ic[385], NewObj(1).Put("fill", RF_1334).V);
bed_1340 = InvokeC(S_1328, "path", ref _ic[387], NewObj(1).Put("fill", InvokeC(S_1328, "rgrad", ref _ic[386], ((V)("cnbd")), Arr(Arr(((V)(0D)), ((V)("#fff3c4"))), Arr(((V)(0.7)), ((V)("#f4d27a"))), Arr(((V)(1D)), ((V)("#d9a848")))), NewObj(3).Put("cx", ((V)("50%"))).Put("cy", ((V)("40%"))).Put("r", ((V)("60%"))).V)).V);
cl_1341 = InvokeC(S_1328, "clip", ref _ic[388], ((V)("cnc")));
KG_1342 = InvokeC(S_1328, "g", ref _ic[389]);
InvokeC(KG_1342, "setAttribute", ref _ic[391], ((V)("clip-path")), GetC(cl_1341, "url", ref _ic[390]));
rim_1343 = InvokeC(S_1328, "path", ref _ic[392], NewObj(1).Put("fill", RF_1334).V);
rimL_1344 = InvokeC(S_1328, "path", ref _ic[393], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffd0d0"))).Put("stroke-width", ((V)(0.9))).Put("opacity", ((V)(0.8))).Put("stroke-linecap", ((V)("round"))).V);
K_1345 = Arr();
add_1346 = Fn((V _arrowThis1408, int _argc1397, V rho_1403, V n_1404, V y_1405, V s_1406, V[] _rest1398) => {
V ph_1407 = default;
ph_1407 = (_argc1397 > 4 ? _rest1398[0] : V.Undef);
{
double i_1409 = 0;
i_1409 = 0D;
while (true) {
if (!(Lt(((V)(i_1409)), n_1404))) break;
V a_1411 = default;
V id_1412 = default;
a_1411 = Add(ph_1407, ((V)(((i_1409 / ToNum(n_1404)) * TAU_9))));
id_1412 = GetC(K_1345, "length", ref _ic[394]);
InvokeC(K_1345, "push", ref _ic[396], NewObj(7).Put("id", id_1412).Put("x", ((V)((50D + (ToNum(rho_1403) * FdLibm.Sin(ToNum(a_1411))))))).Put("z", ((V)((ToNum(rho_1403) * FdLibm.Cos(ToNum(a_1411)))))).Put("y", Add(y_1405, ((V)(((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(id_1412) * 2.3) + 1D))))) - 0.5) * 2.8))))).Put("s", ((V)((ToNum(s_1406) * (0.9 + (ToNum(Call(rnd_22, V.Undef, id_1412)) * 0.25)))))).Put("hk", ((V)((6D + (ToNum(Call(rnd_22, V.Undef, Add(id_1412, ((V)(9D))))) * 10D))))).Put("B", InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D)), ((V)(3D)), ((V)(4D))), "map", ref _ic[395], FnTup((V _arrowThis1420, int _argc1413, V j_1419, V _a1416, V _a1417, V _a1418, V[] _rest1414) => {
double aa_1421 = 0;
double dd_1422 = 0;
aa_1421 = ((ToNum(j_1419) * 1.257) + (ToNum(Call(rnd_22, V.Undef, Add(((V)((ToNum(id_1412) * 7D))), j_1419))) * 0.6));
dd_1422 = (1.7 + (ToNum(Call(rnd_22, V.Undef, Add(((V)((ToNum(id_1412) * 5D))), j_1419))) * 0.9));
return new Tup(((V)((FdLibm.Cos(aa_1421) * dd_1422))), ((V)((FdLibm.Sin(aa_1421) * dd_1422))), ((V)((2.5 + (ToNum(Call(rnd_22, V.Undef, Add(((V)((ToNum(id_1412) * 3D))), j_1419))) * 1D)))));
return default;
}, 1, "", true))).V);
i_1409++;
}
}
return default;
}, 5, "", true);
InvokeC(Arr(Arr(((V)(0D)), ((V)(1D)), ((V)(12.5)), ((V)(1.8)), ((V)(0D))), Arr(((V)(6.5)), ((V)(5D)), ((V)(16.5)), ((V)(1.75)), ((V)(0.4))), Arr(((V)(13D)), ((V)(9D)), ((V)(21D)), ((V)(1.75)), ((V)(0.1))), Arr(((V)(19.5)), ((V)(12D)), ((V)(25.5)), ((V)(1.7)), ((V)(0.35))), Arr(((V)(25.5)), ((V)(15D)), ((V)(30D)), ((V)(1.7)), ((V)(0.05))), Arr(((V)(30.5)), ((V)(18D)), ((V)(34.2)), ((V)(1.65)), ((V)(0.25))), Arr(((V)(34.5)), ((V)(21D)), ((V)(38D)), ((V)(1.6)), ((V)(0.15))), Arr(((V)(36.8)), ((V)(12D)), ((V)(38.8)), ((V)(1.5)), ((V)(0.3)))), "forEach", ref _ic[397], Fn((V _arrowThis1430, int _argc1423, V a_1429, V _a1426, V _a1427, V _a1428, V[] _rest1424) => {
return CallSpread(add_1346, V.Undef, new ArrBuilder().Spread(a_1429).V);
}, 1, "", true));
InvokeC(K_1345, "forEach", ref _ic[401], Fn((V _arrowThis1438, int _argc1431, V k_1437, V _a1434, V _a1435, V _a1436, V[] _rest1432) => {
Set(k_1437, "g", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, KG_1342));
Set(k_1437, "e", Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", popF_1337).V, GetC(k_1437, "g", ref _ic[398])));
Set(k_1437, "dot", Call(el_14, V.Undef, ((V)("path")), NewObj(2).Put("fill", ((V)("#d89a3a"))).Put("opacity", ((V)(0.8))).V, GetC(k_1437, "g", ref _ic[399])));
Set(k_1437, "id", ((V)(JsStrBuf.Begin().S("k").V(GetC(k_1437, "id", ref _ic[400])).End())));
return default;
}, 1, "", true));
return NewObj(15).Put("O", O_1330).Put("rT", rT_1331).Put("EL", ((V)(EL_1332))).Put("K", K_1345).Put("KG", KG_1342).Put("cl", cl_1341).Put("sh", sh_1338).Put("st", st_1339).Put("bed", bed_1340).Put("rim", rim_1343).Put("rimL", rimL_1344).Put("rx", ((V)(35D))).Put("ya", ((V)(44D))).Put("yb", ((V)(86D))).Put("zE", Fn((V _arrowThis1447, int _argc1439, V dx_1445, V dy_1446, V _a1443, V _a1444, V[] _rest1440) => {
V r_1448 = default;
r_1448 = Call(rT_1331, V.Undef, Add(GetC(S_1328, "HY", ref _ic[402]), dy_1446));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_1448) * ToNum(r_1448)) - (ToNum(dx_1445) * ToNum(dx_1445))))) + 0.3)));
return default;
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self1449, int _argc1450, V B_1456, V D_1457, V _a1454, V _a1455, V[] _rest1451) => {
V P3_1458 = default;
V Z3_1459 = default;
V set_1460 = default;
V EL_1461 = default;
V rT_1462 = default;
V pop_1463 = default;
V fz_1464 = default;
V PE_1465 = default;
V hp_1466 = default;
V vis_1467 = default;
JsStrBuf sd_1468 = null;
V ring_1469 = default;
V FR_1470 = default;
V FRb_1471 = default;
V FRl_1472 = default;
V L_1473 = default;
if (_self1449.IsNullish) _self1449 = GlobalV;
{ V _t1474 = D_1457;
if (_t1474.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1474));
{ V _t1475 = Get(_t1474, "P3");
P3_1458 = _t1475; }
{ V _t1476 = Get(_t1474, "Z3");
Z3_1459 = _t1476; }
{ V _t1477 = Get(_t1474, "set");
set_1460 = _t1477; } }
EL_1461 = GetC(B_1456, "EL", ref _ic[403]);
rT_1462 = GetC(B_1456, "rT", ref _ic[404]);
pop_1463 = Call(clamp_12, V.Undef, InvokeC(D_1457, "bv", ref _ic[406], ((V)("pop"))), ((V)(0D)), ((V)(1.6)));
fz_1464 = Call(clamp_12, V.Undef, InvokeC(D_1457, "bv", ref _ic[408], ((V)("cfz"))), ((V)(0D)), ((V)(1D)));
PE_1465 = FnTup((V _arrowThis1487, int _argc1478, V x_1484, V y_1485, V z_1486, V _a1483, V[] _rest1479) => {
Tup p_1488 = default;
p_1488 = CallT(P3_1458, V.Undef, x_1484, y_1485, z_1486);
return new Tup(p_1488.Get(0), Add(p_1488.Get(1), ((V)((ToNum(EL_1461) * ToNum(Call(Z3_1459, V.Undef, x_1484, y_1485, z_1486)))))));
return default;
}, 3, "", true);
hp_1466 = Arr();
{
double i_1489 = 0;
i_1489 = 0D;
while (true) {
if (!((i_1489 <= 14D))) break;
double y_1491 = 0;
V r_1492 = default;
y_1491 = (41.5 + ((45.5 * i_1489) / 14D));
r_1492 = Call(rT_1462, V.Undef, ((V)(y_1491)));
{
double k_1493 = 0;
k_1493 = 0D;
while (true) {
if (!((k_1493 < 24D))) break;
double f_1495 = 0;
f_1495 = ((k_1493 / 24D) * TAU_9);
InvokeC(hp_1466, "push", ref _ic[409], Call(PE_1465, V.Undef, ((V)((50D + (ToNum(r_1492) * FdLibm.Sin(f_1495))))), ((V)(y_1491)), ((V)((ToNum(r_1492) * FdLibm.Cos(f_1495))))));
k_1493++;
}
}
i_1489++;
}
}
{
double k_1496 = 0;
k_1496 = 0D;
while (true) {
if (!((k_1496 < 32D))) break;
double f_1498 = 0;
f_1498 = ((k_1496 / 32D) * TAU_9);
InvokeC(hp_1466, "push", ref _ic[410], Call(PE_1465, V.Undef, ((V)((50D + (35.6 * FdLibm.Sin(f_1498))))), ((V)(39.8)), ((V)((35.6 * FdLibm.Cos(f_1498))))));
k_1496++;
}
}
Set(B_1456, "d", InvokeC(D_1457, "hull", ref _ic[411], hp_1466));
Call(set_1460, V.Undef, GetC(B_1456, "sh", ref _ic[412]), ((V)("d")), GetC(B_1456, "d", ref _ic[413]));
vis_1467 = Fn((V _arrowThis1507, int _argc1499, V f_1505, V y_1506, V _a1503, V _a1504, V[] _rest1500) => {
V r_1508 = default;
r_1508 = Call(rT_1462, V.Undef, y_1506);
return (GtN(Invoke(D_1457, "facing", ((V)((50D + (ToNum(r_1508) * FdLibm.Sin(ToNum(f_1505)))))), y_1506, ((V)((ToNum(r_1508) * FdLibm.Cos(ToNum(f_1505))))), ((V)(FdLibm.Sin(ToNum(f_1505)))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(f_1505))))), 0.004) ? V.True : V.False);
return default;
}, 2, "", true);
sd_1468 = JsStrBuf.Local("");
{
double s_1509 = 0;
s_1509 = 0D;
while (true) {
if (!((s_1509 < 8D))) break;
double fc_1511 = 0;
double fa_1512 = 0;
double fb_1513 = 0;
V F_1514 = default;
V Q_1515 = default;
V ys_1516 = default;
fc_1511 = (((s_1509 + 0.5) * TAU_9) / 8D);
fa_1512 = (fc_1511 - (TAU_9 / 32D));
fb_1513 = (fc_1511 + (TAU_9 / 32D));
F_1514 = Arr();
{
double j_1517 = 0;
j_1517 = 0D;
while (true) {
if (!((j_1517 <= 12D))) break;
double f_1519 = 0;
f_1519 = (fa_1512 + (((fb_1513 - fa_1512) * j_1517) / 12D));
if (Truthy(Call(vis_1467, V.Undef, ((V)(f_1519)), ((V)(62D))))) {
InvokeC(F_1514, "push", ref _ic[414], ((V)(f_1519)));
}
j_1517++;
}
}
if (LtN(GetC(F_1514, "length", ref _ic[415]), 2D)) {
goto _cont1510;
}
Q_1515 = Arr();
ys_1516 = Arr(((V)(44.5)), ((V)(52D)), ((V)(60D)), ((V)(68D)), ((V)(76D)), ((V)(82D)), ((V)(85D)), ((V)(86.8)));
InvokeC(F_1514, "forEach", ref _ic[417], Fn((V _arrowThis1527, int _argc1520, V f_1526, V _a1523, V _a1524, V _a1525, V[] _rest1521) => {
return InvokeC(Q_1515, "push", ref _ic[416], Call(PE_1465, V.Undef, ((V)((50D + (ToNum(Call(rT_1462, V.Undef, ((V)(44.5)))) * FdLibm.Sin(ToNum(f_1526)))))), ((V)(44.5)), ((V)((ToNum(Call(rT_1462, V.Undef, ((V)(44.5)))) * FdLibm.Cos(ToNum(f_1526)))))));
}, 1, "", true));
InvokeC(ys_1516, "forEach", ref _ic[420], Fn((V _arrowThis1535, int _argc1528, V y_1534, V _a1531, V _a1532, V _a1533, V[] _rest1529) => {
V f_1536 = default;
V r_1537 = default;
f_1536 = GetIdx(F_1514, (ToNum(GetC(F_1514, "length", ref _ic[418])) - 1D));
r_1537 = Call(rT_1462, V.Undef, y_1534);
InvokeC(Q_1515, "push", ref _ic[419], Call(PE_1465, V.Undef, ((V)((50D + (ToNum(r_1537) * FdLibm.Sin(ToNum(f_1536)))))), y_1534, ((V)((ToNum(r_1537) * FdLibm.Cos(ToNum(f_1536)))))));
return default;
}, 1, "", true));
InvokeC(InvokeC(InvokeC(F_1514, "slice", ref _ic[422]), "reverse", ref _ic[423]), "forEach", ref _ic[424], Fn((V _arrowThis1545, int _argc1538, V f_1544, V _a1541, V _a1542, V _a1543, V[] _rest1539) => {
V r_1546 = default;
r_1546 = Call(rT_1462, V.Undef, ((V)(86.8)));
InvokeC(Q_1515, "push", ref _ic[421], Call(PE_1465, V.Undef, ((V)((50D + (ToNum(r_1546) * FdLibm.Sin(ToNum(f_1544)))))), ((V)(86.8)), ((V)((ToNum(r_1546) * FdLibm.Cos(ToNum(f_1544)))))));
return default;
}, 1, "", true));
InvokeC(InvokeC(InvokeC(ys_1516, "slice", ref _ic[426]), "reverse", ref _ic[427]), "forEach", ref _ic[428], Fn((V _arrowThis1554, int _argc1547, V y_1553, V _a1550, V _a1551, V _a1552, V[] _rest1548) => {
V f_1555 = default;
V r_1556 = default;
f_1555 = GetIdx(F_1514, 0D);
r_1556 = Call(rT_1462, V.Undef, y_1553);
InvokeC(Q_1515, "push", ref _ic[425], Call(PE_1465, V.Undef, ((V)((50D + (ToNum(r_1556) * FdLibm.Sin(ToNum(f_1555)))))), y_1553, ((V)((ToNum(r_1556) * FdLibm.Cos(ToNum(f_1555)))))));
return default;
}, 1, "", true));
sd_1468.V(Call(polyW_18, V.Undef, Q_1515));
_cont1510: ;
s_1509++;
}
}
Call(set_1460, V.Undef, GetC(B_1456, "st", ref _ic[429]), ((V)("d")), (((V)(sd_1468.Str)) is var _t1557 && Truthy(_t1557) ? _t1557 : ((V)("M0 0"))));
ring_1469 = Fn((V _arrowThis1566, int _argc1558, V r_1564, V y_1565, V _a1562, V _a1563, V[] _rest1559) => {
V o_1567 = default;
o_1567 = Arr();
{
double k_1568 = 0;
k_1568 = 0D;
while (true) {
if (!((k_1568 < 40D))) break;
double f_1570 = 0;
f_1570 = ((k_1568 / 40D) * TAU_9);
InvokeC(o_1567, "push", ref _ic[430], Call(PE_1465, V.Undef, ((V)((50D + (ToNum(r_1564) * FdLibm.Sin(f_1570))))), y_1565, ((V)((ToNum(r_1564) * FdLibm.Cos(f_1570))))));
k_1568++;
}
}
return o_1567;
return default;
}, 2, "", true);
Call(set_1460, V.Undef, GetC(B_1456, "bed", ref _ic[431]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_1469, V.Undef, ((V)(34.2)), ((V)(40.6)))));
FR_1470 = Arr();
FRb_1471 = Arr();
FRl_1472 = Arr();
InvokeC(InvokeC(GetC(SN_43, "h", ref _ic[435]), "frontArc", ref _ic[436], D_1457, ((V)(36D)), ((V)(41D)), ((V)(60D))), "forEach", ref _ic[437], Fn((V _arrowThis1578, int _argc1571, V f_1577, V _a1574, V _a1575, V _a1576, V[] _rest1572) => {
InvokeC(FR_1470, "push", ref _ic[432], Call(PE_1465, V.Undef, ((V)((50D + (36.8 * FdLibm.Sin(ToNum(f_1577)))))), ((V)(39.2)), ((V)((36.8 * FdLibm.Cos(ToNum(f_1577)))))));
InvokeC(FRb_1471, "push", ref _ic[433], Call(PE_1465, V.Undef, ((V)((50D + (36.1 * FdLibm.Sin(ToNum(f_1577)))))), ((V)(44.2)), ((V)((36.1 * FdLibm.Cos(ToNum(f_1577)))))));
InvokeC(FRl_1472, "push", ref _ic[434], Call(PE_1465, V.Undef, ((V)((50D + (36.3 * FdLibm.Sin(ToNum(f_1577)))))), ((V)(40.5)), ((V)((36.3 * FdLibm.Cos(ToNum(f_1577)))))));
return default;
}, 1, "", true));
Call(set_1460, V.Undef, GetC(B_1456, "rim", ref _ic[438]), ((V)("d")), (Call(polyW_18, V.Undef, InvokeC(FR_1470, "concat", ref _ic[441], InvokeC(InvokeC(FRb_1471, "slice", ref _ic[439]), "reverse", ref _ic[440]))) is var _t1579 && Truthy(_t1579) ? _t1579 : ((V)("M0 0"))));
Call(set_1460, V.Undef, GetC(B_1456, "rimL", ref _ic[442]), ((V)("d")), (Call(runs_21, V.Undef, FRl_1472, InvokeC(FRl_1472, "map", ref _ic[443], Fn((V _arrowThis1586, int _argc1580, V _a1582, V _a1583, V _a1584, V _a1585, V[] _rest1581) => {
return (true ? V.True : V.False);
}, 0, "", true))) is var _t1587 && Truthy(_t1587) ? _t1587 : ((V)("M0 0"))));
if (GtN(GetC(FR_1470, "length", ref _ic[444]), 2D)) {
V a_1588 = default;
V z_1589 = default;
V L_1590 = default;
a_1588 = GetIdx(FR_1470, 0D);
z_1589 = GetIdx(FR_1470, (ToNum(GetC(FR_1470, "length", ref _ic[445])) - 1D));
L_1590 = (Lt(GetIdx(a_1588, 0D), GetIdx(z_1589, 0D)) ? FR_1470 : InvokeC(InvokeC(FR_1470, "slice", ref _ic[446]), "reverse", ref _ic[447]));
Call(set_1460, V.Undef, GetC(GetC(B_1456, "cl", ref _ic[448]), "p", ref _ic[449]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").N(H98((ToNum(GetIdx(GetIdx(L_1590, 0D), 0D)) - 40D))).S(" ").N(H98(ToNum(Add(GetIdx(GetIdx(L_1590, 0D), 1D), ((V)(0.6)))))).S("L").N(H98((ToNum(GetIdx(GetIdx(L_1590, 0D), 0D)) - 40D))).S(" -200L").N(H98(ToNum(Add(GetIdx(GetIdx(L_1590, (ToNum(GetC(L_1590, "length", ref _ic[450])) - 1D)), 0D), ((V)(40D)))))).S(" -200L").N(H98(ToNum(Add(GetIdx(GetIdx(L_1590, (ToNum(GetC(L_1590, "length", ref _ic[451])) - 1D)), 0D), ((V)(40D)))))).S(" ").N(H98(ToNum(Add(GetIdx(GetIdx(L_1590, (ToNum(GetC(L_1590, "length", ref _ic[452])) - 1D)), 1D), ((V)(0.6)))))).V(InvokeC(InvokeC(InvokeC(InvokeC(L_1590, "slice", ref _ic[453]), "reverse", ref _ic[454]), "map", ref _ic[455], Fn((V _arrowThis1598, int _argc1591, V p_1597, V _a1594, V _a1595, V _a1596, V[] _rest1592) => {
return ((V)(JsStrBuf.Begin().S("L").N(H98(ToNum(GetIdx(p_1597, 0D)))).S(" ").N(H98(ToNum(Add(GetIdx(p_1597, 1D), ((V)(0.6)))))).End()));
}, 1, "", true)), "join", ref _ic[456], ((V)("")))).S("Z").End())));
}
L_1473 = InvokeC(InvokeC(GetC(B_1456, "K", ref _ic[482]), "map", ref _ic[483], Fn((V _arrowThis1615, int _argc1608, V k_1614, V _a1611, V _a1612, V _a1613, V[] _rest1609) => {
double hgt_1616 = 0;
double jp_1617 = 0;
V x_1618 = default;
double y_1619 = 0;
Tup C_1620 = default;
double s_1621 = 0;
JsStrBuf d_1622 = null;
hgt_1616 = H385(((41D - ToNum(GetC(k_1614, "y", ref _ic[459]))) / 28D), 0D, 1D);
jp_1617 = (((ToNum(pop_1463) * ToNum(GetC(k_1614, "hk", ref _ic[460]))) * (0.6 + (0.4 * FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_1457, "ts", ref _ic[461])) * 9D))), GetC(k_1614, "hk", ref _ic[462]))))))) + ((ToNum(fz_1464) * FdLibm.Sin(((ToNum(GetC(D_1457, "ts", ref _ic[463])) * 37D) + (ToNum(GetC(k_1614, "hk", ref _ic[464])) * 3D)))) * 0.6));
x_1618 = Add(Add(GetC(k_1614, "x", ref _ic[465]), ((V)(((ToNum(GetC(D_1457, "ox", ref _ic[466])) * 0.25) * hgt_1616)))), ((V)(((ToNum(fz_1464) * FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_1457, "ts", ref _ic[467])) * 41D))), GetC(k_1614, "hk", ref _ic[468]))))) * 0.5))));
y_1619 = ((ToNum(GetC(k_1614, "y", ref _ic[469])) - ((ToNum(GetC(D_1457, "oy", ref _ic[470])) * 0.3) * hgt_1616)) - Max(0D, jp_1617));
C_1620 = CallT(PE_1465, V.Undef, x_1618, ((V)(y_1619)), GetC(k_1614, "z", ref _ic[471]));
s_1621 = (ToNum(GetC(k_1614, "s", ref _ic[472])) * ToNum(GetC(D_1457, "kS", ref _ic[473])));
d_1622 = new JsStrBuf("");
InvokeC(GetC(k_1614, "B", ref _ic[474]), "forEach", ref _ic[475], Fn((V _arrowThis1630, int _argc1623, V b_1629, V _a1626, V _a1627, V _a1628, V[] _rest1624) => {
d_1622.V(Call(circD_19, V.Undef, Arr(Add(C_1620.Get(0), ((V)(((ToNum(GetIdx(b_1629, 0D)) * s_1621) * 0.55)))), Add(C_1620.Get(1), ((V)(((ToNum(GetIdx(b_1629, 1D)) * s_1621) * 0.55))))), ((V)(((ToNum(GetIdx(b_1629, 2D)) * s_1621) * 0.55)))));
return default;
}, 1, "", true));
Call(set_1460, V.Undef, GetC(k_1614, "e", ref _ic[476]), ((V)("d")), ((V)(d_1622.Str)));
Call(set_1460, V.Undef, GetC(k_1614, "dot", ref _ic[477]), ((V)("d")), Call(circD_19, V.Undef, Arr(Add(C_1620.Get(0), ((V)(((ToNum(GetIdx(GetIdx(GetC(k_1614, "B", ref _ic[478]), 1D), 0D)) * s_1621) * 0.3)))), Add(C_1620.Get(1), ((V)((0.7 * s_1621))))), ((V)(((0.85 * s_1621) * 0.55)))));
return NewObj(3).Put("id", GetC(k_1614, "id", ref _ic[479])).Put("e", GetC(k_1614, "g", ref _ic[480])).Put("z", Call(Z3_1459, V.Undef, x_1618, ((V)(y_1619)), GetC(k_1614, "z", ref _ic[481]))).V;
return default;
}, 1, "", true)), "sort", ref _ic[484], Fn((V _arrowThis1607, int _argc1599, V a_1605, V b_1606, V _a1603, V _a1604, V[] _rest1600) => {
return ((V)((ToNum(GetC(a_1605, "z", ref _ic[457])) - ToNum(GetC(b_1606, "z", ref _ic[458])))));
}, 2, "", true));
InvokeC(SN_43, "order", ref _ic[486], GetC(B_1456, "KG", ref _ic[485]), L_1473);
return default;
}, 2, "draw", false)).V);
Set(MODELS_42, "nori", NewObj(2).Put("setup", Fn((V _self1631, int _argc1632, V S_1638, V _a1635, V _a1636, V _a1637, V[] _rest1633) => {
V sk_1639 = default;
V O_1640 = default;
double T_1641 = 0;
double b_1642 = 0;
V rings_1643 = default;
V zF_1644 = default;
V GG_1645 = default;
V DC_1646 = default;
V BG_1647 = default;
V SG_1648 = default;
V swq_1649 = default;
V sh_1650 = default;
V SW_1651 = default;
V TOP_1652 = default;
V BK_1653 = default;
double n_1654 = 0;
V bkg_1655 = default;
V FL_1656 = default;
V SAL_1657 = default;
V shd_1658 = default;
V FK_1659 = default;
if (_self1631.IsNullish) _self1631 = GlobalV;
{ V _t1660 = S_1638;
if (_t1660.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1660));
{ V _t1661 = Get(_t1660, "sk");
sk_1639 = _t1661; } }
O_1640 = InvokeC(S_1638, "outline", ref _ic[487], sk_1639, ((V)(64D)));
T_1641 = 10.5;
b_1642 = 8D;
rings_1643 = Call(pillowRings_40, V.Undef, O_1640, ((V)(T_1641)), ((V)(b_1642)), ((V)(4D)));
zF_1644 = Call(pillowZ_41, V.Undef, O_1640, ((V)(T_1641)), ((V)(b_1642)));
InvokeC(S_1638, "hide", ref _ic[495], Fn((V _arrowThis1669, int _argc1662, V q_1668, V _a1665, V _a1666, V _a1667, V[] _rest1663) => {
return (GetC(q_1668, "inBody", ref _ic[488]) is var _t1674 && !Truthy(_t1674) ? _t1674 : (((InvokeC(S_1638, "dk", ref _ic[489], q_1668, ((V)("sal"))) is var _t1671 && Truthy(_t1671) ? _t1671 : ((SEqS(GetC(q_1668, "tag", ref _ic[490]), "circle") ? V.True : V.False) is var _t1670 && !Truthy(_t1670) ? _t1670 : InvokeC(NewRegExp(RX2, "^url", ""), "test", ref _ic[492], InvokeC(S_1638, "f", ref _ic[491], q_1668)))) is var _t1672 && Truthy(_t1672) ? _t1672 : (SEqS(InvokeC(S_1638, "f", ref _ic[493], q_1668), "#5aa04a") ? V.True : V.False)) is var _t1673 && Truthy(_t1673) ? _t1673 : (SEqS(InvokeC(S_1638, "s", ref _ic[494], q_1668), "#ffd0da") ? V.True : V.False)));
}, 1, "", true));
GG_1645 = InvokeC(S_1638, "g", ref _ic[496]);
DC_1646 = InvokeC(S_1638, "decals", ref _ic[499], Fn((V _arrowThis1682, int _argc1675, V q_1681, V _a1678, V _a1679, V _a1680, V[] _rest1676) => {
return (GetC(q_1681, "inBody", ref _ic[497]) is var _t1683 && !Truthy(_t1683) ? _t1683 : InvokeC(S_1638, "dk", ref _ic[498], q_1681, ((V)("dc"))));
}, 1, "", true), GG_1645);
BG_1647 = InvokeC(S_1638, "g", ref _ic[500]);
SG_1648 = InvokeC(S_1638, "g", ref _ic[501]);
swq_1649 = InvokeC(S_1638, "hide", ref _ic[504], Fn((V _arrowThis1691, int _argc1684, V q_1690, V _a1687, V _a1688, V _a1689, V[] _rest1685) => {
return (GetC(q_1690, "inBody", ref _ic[502]) is var _t1692 && !Truthy(_t1692) ? _t1692 : InvokeC(S_1638, "dk", ref _ic[503], q_1690, ((V)("sw"))));
}, 1, "", true));
sh_1650 = InvokeC(swq_1649, "find", ref _ic[507], Fn((V _arrowThis1700, int _argc1693, V q_1699, V _a1696, V _a1697, V _a1698, V[] _rest1694) => {
return InvokeC(NewRegExp(RX2, "^url", ""), "test", ref _ic[506], InvokeC(S_1638, "f", ref _ic[505], q_1699));
}, 1, "", true));
SW_1651 = NewObj(5).Put("st", InvokeC(S_1638, "path", ref _ic[509], NewObj(1).Put("fill", (Truthy(sh_1650) ? InvokeC(S_1638, "f", ref _ic[508], sh_1650) : ((V)("#2b4232")))).V, SG_1648)).Put("rim", InvokeC(S_1638, "path", ref _ic[510], NewObj(2).Put("fill", ((V)("#0f1c13"))).Put("opacity", ((V)(0.45))).V, SG_1648)).Put("fib", InvokeC(S_1638, "path", ref _ic[511], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#46644e"))).Put("stroke-width", ((V)(0.45))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.7))).V, SG_1648)).Put("shn", InvokeC(S_1638, "path", ref _ic[512], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#86a88c"))).Put("stroke-width", ((V)(1.3))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.45))).V, SG_1648)).Put("edge", InvokeC(S_1638, "path", ref _ic[513], NewObj(6).Put("fill", ((V)("none"))).Put("stroke", ((V)("#122017"))).Put("stroke-width", ((V)(0.7))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).Put("opacity", ((V)(0.7))).V, SG_1648)).V;
TOP_1652 = Arr();
InvokeC(Arr(Arr(Arr(((V)(31.5)), ((V)(65.5))), Arr(((V)(41D)), ((V)(64D))), Arr(((V)(50D)), ((V)(64.6)))), Arr(Arr(((V)(50D)), ((V)(64.6))), Arr(((V)(59D)), ((V)(64D))), Arr(((V)(68.5)), ((V)(65.5))))), "forEach", ref _ic[515], Fn((V _arrowThis1715, int _argc1701, V _a1703, V h_1707, V _a1705, V _a1706, V[] _rest1702) => {
V p0_1710 = default;
V c_1712 = default;
V p1_1714 = default;
{ V _t1708 = ListOf(_a1703);
{ V _t1709 = GetIdx(_t1708, 0D);
p0_1710 = _t1709; }
{ V _t1711 = GetIdx(_t1708, 1D);
c_1712 = _t1711; }
{ V _t1713 = GetIdx(_t1708, 2D);
p1_1714 = _t1713; }
}
{
double k_1716 = 0;
k_1716 = (Truthy(h_1707) ? 1D : 0D);
while (true) {
if (!((k_1716 <= 12D))) break;
double t_1718 = 0;
double u_1719 = 0;
t_1718 = (k_1716 / 12D);
u_1719 = (1D - t_1718);
InvokeC(TOP_1652, "push", ref _ic[514], Arr(((V)(((((u_1719 * u_1719) * ToNum(GetIdx(p0_1710, 0D))) + (((2D * u_1719) * t_1718) * ToNum(GetIdx(c_1712, 0D)))) + ((t_1718 * t_1718) * ToNum(GetIdx(p1_1714, 0D)))))), ((V)(((((u_1719 * u_1719) * ToNum(GetIdx(p0_1710, 1D))) + (((2D * u_1719) * t_1718) * ToNum(GetIdx(c_1712, 1D)))) + ((t_1718 * t_1718) * ToNum(GetIdx(p1_1714, 1D))))))));
k_1716++;
}
}
return default;
}, 2, "", true));
Set(SW_1651, "yt", Fn((V _arrowThis1727, int _argc1720, V x_1726, V _a1723, V _a1724, V _a1725, V[] _rest1721) => {
if (Le(x_1726, GetIdx(GetIdx(TOP_1652, 0D), 0D))) {
return GetIdx(GetIdx(TOP_1652, 0D), 1D);
}
{
double k_1728 = 0;
k_1728 = 1D;
while (true) {
if (!(Lt(((V)(k_1728)), GetC(TOP_1652, "length", ref _ic[516])))) break;
if (Le(x_1726, GetIdx(GetIdx(TOP_1652, k_1728), 0D))) {
V a_1730 = default;
V c_1731 = default;
double t_1732 = 0;
a_1730 = GetIdx(TOP_1652, (k_1728 - 1D));
c_1731 = GetIdx(TOP_1652, k_1728);
t_1732 = ((ToNum(x_1726) - ToNum(GetIdx(a_1730, 0D))) / ToNum((((V)((ToNum(GetIdx(c_1731, 0D)) - ToNum(GetIdx(a_1730, 0D))))) is var _t1733 && Truthy(_t1733) ? _t1733 : ((V)(1D)))));
return Add(GetIdx(a_1730, 1D), ((V)(((ToNum(GetIdx(c_1731, 1D)) - ToNum(GetIdx(a_1730, 1D))) * t_1732))));
}
k_1728++;
}
}
return GetIdx(GetIdx(TOP_1652, (ToNum(GetC(TOP_1652, "length", ref _ic[517])) - 1D)), 1D);
return default;
}, 1, "", true));
BK_1653 = Arr();
n_1654 = 0D;
while ((LtN(GetC(BK_1653, "length", ref _ic[518]), 12D) && (n_1654 < 400D))) {
double x_1734 = 0;
double y_1735 = 0;
n_1654++;
x_1734 = (31D + (ToNum(Call(rnd_22, V.Undef, ((V)((n_1654 * 3.3))))) * 38D));
y_1735 = (46D + (ToNum(Call(rnd_22, V.Undef, ((V)((n_1654 * 7.1))))) * 18D));
if (Truthy(InvokeC(BK_1653, "some", ref _ic[519], Fn((V _arrowThis1743, int _argc1736, V p_1742, V _a1739, V _a1740, V _a1741, V[] _rest1737) => {
return ((Hypot((ToNum(GetIdx(p_1742, 0D)) - x_1734), (ToNum(GetIdx(p_1742, 1D)) - y_1735)) < 4.6) ? V.True : V.False);
}, 1, "", true)))) {
continue;
}
InvokeC(BK_1653, "push", ref _ic[520], Arr(((V)(x_1734)), ((V)(y_1735)), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)((n_1654 * 1.9))))) * System.Math.PI)))));
}
bkg_1655 = Call(el_14, V.Undef, ((V)("path")), NewObj(3).Put("fill", ((V)("#ffffff"))).Put("stroke", ((V)("#ddd5c3"))).Put("stroke-width", ((V)(0.35))).V, BG_1647);
FL_1656 = Arr(Arr(((V)(43.92)), ((V)(18.79)), ((V)(2.48)), ((V)("#f8b897")), ((V)(1D)), ((V)(2.64))), Arr(((V)(46.89)), ((V)(18.71)), ((V)(2.48)), ((V)("#e97c55")), ((V)(1D)), ((V)(2.64))), Arr(((V)(50.17)), ((V)(18.41)), ((V)(2.37)), ((V)("#e97c55")), ((V)(1D)), ((V)(1.22))), Arr(((V)(53.59)), ((V)(18.65)), ((V)(2.2)), ((V)("#ee8a62")), ((V)(1D)), ((V)(2.49))), Arr(((V)(57.12)), ((V)(18.06)), ((V)(2.28)), ((V)("#f39a72")), ((V)(1D)), ((V)(1.32))), Arr(((V)(45.78)), ((V)(15.18)), ((V)(2.06)), ((V)("#f39a72")), ((V)(1D)), ((V)((-1.95)))), Arr(((V)(48.98)), ((V)(15.41)), ((V)(1.85)), ((V)("#f8b897")), ((V)(0D)), ((V)((-0.96)))), Arr(((V)(52.94)), ((V)(15.17)), ((V)(2.03)), ((V)("#f6ad8a")), ((V)(1D)), ((V)((-1.24)))), Arr(((V)(56.3)), ((V)(15.08)), ((V)(2.16)), ((V)("#e97c55")), ((V)(1D)), ((V)((-0.89)))), Arr(((V)(47.11)), ((V)(12.8)), ((V)(1.62)), ((V)("#e97c55")), ((V)(0D)), ((V)(1.24))), Arr(((V)(51.35)), ((V)(12.56)), ((V)(1.67)), ((V)("#f8b897")), ((V)(0D)), ((V)(0.66))), Arr(((V)(54.4)), ((V)(12.22)), ((V)(1.92)), ((V)("#f39a72")), ((V)(1D)), ((V)(1.1))), Arr(((V)(50.85)), ((V)(10.35)), ((V)(1.53)), ((V)("#f8b897")), ((V)(0D)), ((V)(0D))));
SAL_1657 = InvokeC(S_1638, "g", ref _ic[521]);
shd_1658 = InvokeC(S_1638, "path", ref _ic[522], NewObj(2).Put("fill", ((V)("#cfc6b2"))).Put("opacity", ((V)(0.4))).V, SAL_1657);
FK_1659 = InvokeC(FL_1656, "map", ref _ic[523], Fn((V _arrowThis1764, int _argc1744, V _a1746, V k_1750, V _a1748, V _a1749, V[] _rest1745) => {
V g_1765 = default;
V x_1753 = default;
V y_1755 = default;
V r_1757 = default;
V c_1759 = default;
V ft_1761 = default;
V z_1763 = default;
{ V _t1751 = ListOf(_a1746);
{ V _t1752 = GetIdx(_t1751, 0D);
x_1753 = _t1752; }
{ V _t1754 = GetIdx(_t1751, 1D);
y_1755 = _t1754; }
{ V _t1756 = GetIdx(_t1751, 2D);
r_1757 = _t1756; }
{ V _t1758 = GetIdx(_t1751, 3D);
c_1759 = _t1758; }
{ V _t1760 = GetIdx(_t1751, 4D);
ft_1761 = _t1760; }
{ V _t1762 = GetIdx(_t1751, 5D);
z_1763 = _t1762; }
}
g_1765 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, SAL_1657);
return NewObj(9).Put("k", k_1750).Put("x", x_1753).Put("y", y_1755).Put("r", r_1757).Put("z", z_1763).Put("rot", ((V)(((ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(k_1750) * 3.1))))) - 0.5) * 1.3)))).Put("g", g_1765).Put("b", Call(el_14, V.Undef, ((V)("path")), NewObj(4).Put("fill", c_1759).Put("stroke", ((V)("#cf6a44"))).Put("stroke-width", ((V)(0.3))).Put("stroke-opacity", ((V)(0.5))).V, g_1765)).Put("f", (Truthy(ft_1761) ? Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffe6d8"))).Put("stroke-width", ((V)(0.42))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.8))).V, g_1765) : V.Null)).V;
return default;
}, 2, "", true));
return NewObj(20).Put("O", O_1640).Put("T", ((V)(T_1641))).Put("b", ((V)(b_1642))).Put("rings", rings_1643).Put("zF", zF_1644).Put("DC", DC_1646).Put("SW", SW_1651).Put("BG", BG_1647).Put("bkg", bkg_1655).Put("BK", BK_1653).Put("SAL", SAL_1657).Put("shd", shd_1658).Put("FK", FK_1659).Put("slab", ((V)(1D))).Put("rx", ((V)(38D))).Put("ya", ((V)(20D))).Put("yb", ((V)(86D))).Put("rT", Fn((V _arrowThis1773, int _argc1766, V y_1772, V _a1769, V _a1770, V _a1771, V[] _rest1767) => {
return Call(halfW_38, V.Undef, O_1640, y_1772);
}, 1, "rT", true)).Put("zAt", Fn((V _arrowThis1782, int _argc1774, V x_1780, V y_1781, V _a1778, V _a1779, V[] _rest1775) => {
return Call(zF_1644, V.Undef, x_1780, y_1781);
}, 2, "zAt", true)).Put("zE", Fn((V _arrowThis1791, int _argc1783, V dx_1789, V dy_1790, V _a1787, V _a1788, V[] _rest1784) => {
return Add(Call(zF_1644, V.Undef, Add(GetC(S_1638, "HX", ref _ic[524]), dx_1789), Add(GetC(S_1638, "HY", ref _ic[525]), dy_1790)), ((V)(0.3)));
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self1792, int _argc1793, V B_1799, V D_1800, V _a1797, V _a1798, V[] _rest1794) => {
V P3_1801 = default;
V set_1802 = default;
V zF_1803 = default;
V umeV_1804 = default;
double nw_1805 = 0;
V fr_1806 = default;
double s_1807 = 0;
V S2_1808 = default;
V W_1809 = default;
double YB_1810 = 0;
V xl_1811 = default;
V xr_1812 = default;
double NU_1813 = 0;
double e_1814 = 0;
V nrm_1815 = default;
V line_1816 = default;
V L_1817 = default;
V lerp_1818 = default;
JsStrBuf dS_1819 = null;
JsStrBuf dR_1820 = null;
V fr2_1821 = default;
double ti_1822 = 0;
JsStrBuf fd_1823 = null;
V PS_1824 = default;
Tup sj_1825 = default;
V kS_1826 = default;
V M2_1827 = default;
V flk_1828 = default;
V fatL_1829 = default;
if (_self1792.IsNullish) _self1792 = GlobalV;
{ V _t1830 = D_1800;
if (_t1830.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t1830));
{ V _t1831 = Get(_t1830, "P3");
P3_1801 = _t1831; }
{ V _t1832 = Get(_t1830, "set");
set_1802 = _t1832; } }
zF_1803 = GetC(B_1799, "zF", ref _ic[526]);
umeV_1804 = Call(clamp_12, V.Undef, InvokeC(D_1800, "bv", ref _ic[528], ((V)("ume"))), ((V)(0D)), ((V)(1.2)));
nw_1805 = (ToNum(Call(clamp_12, V.Undef, InvokeC(D_1800, "bv", ref _ic[530], ((V)("nwr"))), ((V)((-1D))), ((V)(1D)))) * 3D);
Set(B_1799, "d", InvokeC(D_1800, "hull", ref _ic[533], Call(pillowHull_46, V.Undef, D_1800, GetC(B_1799, "rings", ref _ic[531]), ((V)(0D)), ((V)(1D)), Call(pillowHull_46, V.Undef, D_1800, GetC(B_1799, "rings", ref _ic[532]), ((V)(0D)), ((V)((-1D)))))));
fr_1806 = (GeN(GetC(D_1800, "front", ref _ic[534]), 0D) ? V.True : V.False);
s_1807 = (Truthy(fr_1806) ? 1D : (-1D));
S2_1808 = Fn((V _arrowThis1842, int _argc1833, V x_1839, V y_1840, V dz_1841, V _a1838, V[] _rest1834) => {
return Call(P3_1801, V.Undef, x_1839, y_1840, ((V)((s_1807 * ToNum(Add(Call(zF_1803, V.Undef, x_1839, y_1840), dz_1841))))));
}, 3, "", true);
InvokeC(GetC(B_1799, "DC", ref _ic[536]), "forEach", ref _ic[537], Fn((V _arrowThis1850, int _argc1843, V o_1849, V _a1846, V _a1847, V _a1848, V[] _rest1844) => {
return Call(set_1802, V.Undef, GetC(o_1849, "e", ref _ic[535]), ((V)("d")), Call(decD_26, V.Undef, o_1849, Fn((V _arrowThis1859, int _argc1851, V x_1857, V y_1858, V _a1855, V _a1856, V[] _rest1852) => {
return Call(S2_1808, V.Undef, x_1857, y_1858, ((V)(0.2)));
}, 2, "", true)));
}, 1, "", true));
InvokeC(GetC(B_1799, "BG", ref _ic[538]), "setAttribute", ref _ic[539], ((V)("opacity")), ((V)((Truthy(fr_1806) ? 0D : 1D))));
if (!(Truthy(fr_1806))) {
Call(set_1802, V.Undef, GetC(B_1799, "bkg", ref _ic[540]), ((V)("d")), InvokeC(InvokeC(GetC(B_1799, "BK", ref _ic[541]), "map", ref _ic[542], Fn((V _arrowThis1873, int _argc1860, V _a1862, V _a1863, V _a1864, V _a1865, V[] _rest1861) => {
V x_1868 = default;
V y_1870 = default;
V a_1872 = default;
{ V _t1866 = ListOf(_a1862);
{ V _t1867 = GetIdx(_t1866, 0D);
x_1868 = _t1867; }
{ V _t1869 = GetIdx(_t1866, 1D);
y_1870 = _t1869; }
{ V _t1871 = GetIdx(_t1866, 2D);
a_1872 = _t1871; }
}
return Call(polyW_18, V.Undef, Array_from(NewObj(1).Put("length", ((V)(10D))).V, Fn((V _arrowThis1882, int _argc1874, V __1880, V k_1881, V _a1878, V _a1879, V[] _rest1875) => {
double f_1883 = 0;
f_1883 = ((ToNum(k_1881) / 10D) * TAU_9);
return Call(S2_1808, V.Undef, ((V)((ToNum(Add(x_1868, ((V)(((1.65 * FdLibm.Cos(f_1883)) * FdLibm.Cos(ToNum(a_1872))))))) - ((0.8 * FdLibm.Sin(f_1883)) * FdLibm.Sin(ToNum(a_1872)))))), Add(Add(y_1870, ((V)(((1.65 * FdLibm.Cos(f_1883)) * FdLibm.Sin(ToNum(a_1872)))))), ((V)(((0.8 * FdLibm.Sin(f_1883)) * FdLibm.Cos(ToNum(a_1872)))))), ((V)(0.2)));
return default;
}, 2, "", true)));
}, 1, "", true)), "join", ref _ic[543], ((V)(""))));
}
W_1809 = GetC(B_1799, "SW", ref _ic[544]);
YB_1810 = 87.5;
xl_1811 = Fn((V _arrowThis1891, int _argc1884, V y_1890, V _a1887, V _a1888, V _a1889, V[] _rest1885) => {
return ((V)((31.5 - ((2D * (ToNum(y_1890) - 65.5)) / 22D))));
}, 1, "", true);
xr_1812 = Fn((V _arrowThis1899, int _argc1892, V y_1898, V _a1895, V _a1896, V _a1897, V[] _rest1893) => {
return ((V)((68.5 + ((2D * (ToNum(y_1898) - 65.5)) / 22D))));
}, 1, "", true);
NU_1813 = 16D;
e_1814 = 0.25;
nrm_1815 = FnTup((V _arrowThis1909, int _argc1900, V x_1906, V y_1907, V z_1908, V _a1905, V[] _rest1901) => {
double gx_1910 = 0;
double gy_1911 = 0;
double sg_1912 = 0;
double L__1913 = 0;
if ((System.Math.Abs(ToNum(z_1908)) < 0.05)) {
return new Tup(((V)(0D)), ((V)(1D)), ((V)(0D)));
}
gx_1910 = ((ToNum(Call(zF_1803, V.Undef, Add(x_1906, ((V)(e_1814))), y_1907)) - ToNum(Call(zF_1803, V.Undef, ((V)((ToNum(x_1906) - e_1814))), y_1907))) / (2D * e_1814));
gy_1911 = ((ToNum(Call(zF_1803, V.Undef, x_1906, Add(y_1907, ((V)(e_1814))))) - ToNum(Call(zF_1803, V.Undef, x_1906, ((V)((ToNum(y_1907) - e_1814)))))) / (2D * e_1814));
sg_1912 = (GtN(z_1908, 0D) ? 1D : (-1D));
L__1913 = Hypot(gx_1910, gy_1911, 1D);
return new Tup(((V)((((-gx_1910) * sg_1912) / L__1913))), ((V)((((-gy_1911) * sg_1912) / L__1913))), ((V)((sg_1912 / L__1913))));
return default;
}, 3, "", true);
line_1816 = Fn((V _arrowThis1921, int _argc1914, V u_1920, V _a1917, V _a1918, V _a1919, V[] _rest1915) => {
double x0_1922 = 0;
V y0_1923 = default;
V P_1924 = default;
V Y_1925 = default;
x0_1922 = (H1926(65D) + (ToNum(u_1920) * (H1927(65D) - H1926(65D))));
y0_1923 = Add(InvokeC(W_1809, "yt", ref _ic[545], ((V)(x0_1922))), ((V)(nw_1805)));
P_1924 = Arr();
Y_1925 = Arr();
{
double j_1928 = 0;
j_1928 = 0D;
while (true) {
if (!((j_1928 <= 6D))) break;
InvokeC(Y_1925, "push", ref _ic[547], Arr(Add(y0_1923, ((V)(((((YB_1810 - ToNum(GetC(B_1799, "b", ref _ic[546]))) - ToNum(y0_1923)) * j_1928) / 6D)))), ((V)(1D))));
j_1928++;
}
}
{
double j_1930 = 0;
j_1930 = 1D;
while (true) {
if (!((j_1930 <= 6D))) break;
InvokeC(Y_1925, "push", ref _ic[549], Arr(((V)((YB_1810 - (ToNum(GetC(B_1799, "b", ref _ic[548])) * (1D - FdLibm.Cos((((1D - (j_1930 / 6D)) * System.Math.PI) / 2D))))))), ((V)(1D))));
j_1930++;
}
}
{
double j_1932 = 0;
j_1932 = 1D;
while (true) {
if (!((j_1932 <= 6D))) break;
InvokeC(Y_1925, "push", ref _ic[551], Arr(((V)((YB_1810 - (ToNum(GetC(B_1799, "b", ref _ic[550])) * (1D - FdLibm.Cos((((j_1932 / 6D) * System.Math.PI) / 2D))))))), ((V)((-1D)))));
j_1932++;
}
}
{
double j_1934 = 0;
j_1934 = 1D;
while (true) {
if (!((j_1934 <= 6D))) break;
InvokeC(Y_1925, "push", ref _ic[554], Arr(((V)(((YB_1810 - ToNum(GetC(B_1799, "b", ref _ic[552]))) + (((ToNum(y0_1923) - (YB_1810 - ToNum(GetC(B_1799, "b", ref _ic[553])))) * j_1934) / 6D)))), ((V)((-1D)))));
j_1934++;
}
}
InvokeC(Y_1925, "forEach", ref _ic[556], Fn((V _arrowThis1948, int _argc1936, V _a1938, V j_1942, V _a1940, V _a1941, V[] _rest1937) => {
double yy_1949 = 0;
double x_1950 = 0;
double z_1951 = 0;
Tup n_1952 = default;
V y_1945 = default;
V sg_1947 = default;
{ V _t1943 = ListOf(_a1938);
{ V _t1944 = GetIdx(_t1943, 0D);
y_1945 = _t1944; }
{ V _t1946 = GetIdx(_t1943, 1D);
sg_1947 = _t1946; }
}
yy_1949 = Min(ToNum(y_1945), (YB_1810 - 0.02));
x_1950 = (H1926(yy_1949) + (ToNum(u_1920) * (H1927(yy_1949) - H1926(yy_1949))));
z_1951 = (ToNum(sg_1947) * ToNum(Call(zF_1803, V.Undef, ((V)(x_1950)), ((V)(yy_1949)))));
n_1952 = CallT(nrm_1815, V.Undef, ((V)(x_1950)), ((V)(yy_1949)), ((V)(z_1951)));
InvokeC(P_1924, "push", ref _ic[555], NewObj(3).Put("p", Call(P3_1801, V.Undef, ((V)(x_1950)), ((V)(yy_1949)), ((V)(z_1951)))).Put("f", Invoke(D_1800, "facing", ((V)(x_1950)), ((V)(yy_1949)), ((V)(z_1951)), n_1952.Get(0), n_1952.Get(1), n_1952.Get(2))).Put("rim", ((GtN(j_1942, 6D) && LtN(j_1942, 19D)) ? V.True : V.False)).V);
return default;
}, 2, "", true));
return P_1924;
return default;
}, 1, "", true);
L_1817 = Arr();
{
double i_1953 = 0;
i_1953 = 0D;
while (true) {
if (!((i_1953 <= NU_1813))) break;
InvokeC(L_1817, "push", ref _ic[557], Call(line_1816, V.Undef, ((V)((i_1953 / NU_1813)))));
i_1953++;
}
}
lerp_1818 = FnTup((V _arrowThis1964, int _argc1955, V a_1961, V c_1962, V t_1963, V _a1960, V[] _rest1956) => {
return new Tup(Add(GetIdx(a_1961, 0D), ((V)(((ToNum(GetIdx(c_1962, 0D)) - ToNum(GetIdx(a_1961, 0D))) * ToNum(t_1963))))), Add(GetIdx(a_1961, 1D), ((V)(((ToNum(GetIdx(c_1962, 1D)) - ToNum(GetIdx(a_1961, 1D))) * ToNum(t_1963))))));
}, 3, "", true);
dS_1819 = JsStrBuf.Local("");
dR_1820 = JsStrBuf.Local("");
{
double i_1965 = 0;
i_1965 = 0D;
while (true) {
if (!((i_1965 < NU_1813))) break;
V A_1967 = default;
V C_1968 = default;
V G_1969 = default;
V n_1970 = default;
double G0_1971 = 0;
V j0_1972 = default;
V j1_1973 = default;
V side_1974 = default;
V sa_1975 = default;
V sc_1976 = default;
V ra_1977 = default;
V rc_1978 = default;
A_1967 = GetIdx(L_1817, i_1965);
C_1968 = GetIdx(L_1817, (i_1965 + 1D));
G_1969 = InvokeC(A_1967, "map", ref _ic[560], Fn((V _arrowThis1987, int _argc1979, V q_1985, V j_1986, V _a1983, V _a1984, V[] _rest1980) => {
return ((V)((ToNum(Add(GetC(q_1985, "f", ref _ic[558]), GetC(GetK(C_1968, j_1986), "f", ref _ic[559]))) / 2D)));
}, 2, "", true));
n_1970 = GetC(G_1969, "length", ref _ic[561]);
G0_1971 = 0.05;
j0_1972 = InvokeC(G_1969, "findIndex", ref _ic[562], Fn((V _arrowThis1995, int _argc1988, V g_1994, V _a1991, V _a1992, V _a1993, V[] _rest1989) => {
return (GtN(g_1994, G0_1971) ? V.True : V.False);
}, 1, "", true));
if (LtN(j0_1972, 0D)) {
goto _cont1966;
}
j1_1973 = j0_1972;
while ((Lt(Add(j1_1973, ((V)(1D))), n_1970) && GtN(GetK(G_1969, Add(j1_1973, ((V)(1D)))), G0_1971))) {
PostInc(ref j1_1973, 1D);
}
side_1974 = Fn((V _arrowThis2004, int _argc1996, V pick_2002, V rimOnly_2003, V _a2000, V _a2001, V[] _rest1997) => {
V o_2005 = default;
V a0_2006 = default;
V a1_2007 = default;
V cut_2008 = default;
o_2005 = Arr();
a0_2006 = j0_1972;
a1_2007 = j1_1973;
if (Truthy(rimOnly_2003)) {
while ((Le(a0_2006, a1_2007) && !(Truthy(GetC(GetK(A_1967, a0_2006), "rim", ref _ic[563]))))) {
PostInc(ref a0_2006, 1D);
}
while ((Ge(a1_2007, a0_2006) && !(Truthy(GetC(GetK(A_1967, a1_2007), "rim", ref _ic[564]))))) {
PostInc(ref a1_2007, -1D);
}
if (Gt(a0_2006, a1_2007)) {
return V.Null;
}
}
cut_2008 = FnTup((V _arrowThis2017, int _argc2009, V j_2015, V k_2016, V _a2013, V _a2014, V[] _rest2010) => {
double t_2018 = 0;
t_2018 = ((ToNum(GetK(G_1969, j_2015)) - G0_1971) / ToNum((((V)((ToNum(GetK(G_1969, j_2015)) - ToNum(GetK(G_1969, k_2016))))) is var _t2019 && Truthy(_t2019) ? _t2019 : ((V)(1D)))));
return CallT(lerp_1818, V.Undef, GetC(GetK(pick_2002, j_2015), "p", ref _ic[565]), GetC(GetK(pick_2002, k_2016), "p", ref _ic[566]), ((V)(H385(t_2018, 0D, 1D))));
return default;
}, 2, "", true);
if ((!(Truthy(rimOnly_2003)) && GtN(j0_1972, 0D))) {
InvokeC(o_2005, "push", ref _ic[567], Call(cut_2008, V.Undef, j0_1972, ((V)((ToNum(j0_1972) - 1D)))));
}
{
V j_2020 = default;
j_2020 = a0_2006;
while (true) {
if (!(Le(j_2020, a1_2007))) break;
InvokeC(o_2005, "push", ref _ic[569], GetC(GetK(pick_2002, j_2020), "p", ref _ic[568]));
PostInc(ref j_2020, 1D);
}
}
if ((!(Truthy(rimOnly_2003)) && LtN(j1_1973, (ToNum(n_1970) - 1D)))) {
InvokeC(o_2005, "push", ref _ic[570], Call(cut_2008, V.Undef, j1_1973, Add(j1_1973, ((V)(1D)))));
}
return o_2005;
return default;
}, 2, "", true);
sa_1975 = Call(side_1974, V.Undef, A_1967);
sc_1976 = Call(side_1974, V.Undef, C_1968);
dS_1819.V(Call(polyW_18, V.Undef, InvokeC(sa_1975, "concat", ref _ic[573], InvokeC(InvokeC(sc_1976, "slice", ref _ic[571]), "reverse", ref _ic[572]))));
ra_1977 = Call(side_1974, V.Undef, A_1967, ((V)(1D)));
rc_1978 = Call(side_1974, V.Undef, C_1968, ((V)(1D)));
if (Truthy(((ra_1977 is var _t2022 && !Truthy(_t2022) ? _t2022 : rc_1978) is var _t2023 && !Truthy(_t2023) ? _t2023 : (GtN(GetC(ra_1977, "length", ref _ic[574]), 1D) ? V.True : V.False)))) {
dR_1820.V(Call(polyW_18, V.Undef, InvokeC(ra_1977, "concat", ref _ic[577], InvokeC(InvokeC(rc_1978, "slice", ref _ic[575]), "reverse", ref _ic[576]))));
}
_cont1966: ;
i_1965++;
}
}
Call(set_1802, V.Undef, GetC(W_1809, "st", ref _ic[578]), ((V)("d")), (((V)(dS_1819.Str)) is var _t2024 && Truthy(_t2024) ? _t2024 : ((V)("M0 0"))));
Call(set_1802, V.Undef, GetC(W_1809, "rim", ref _ic[579]), ((V)("d")), (((V)(dR_1820.Str)) is var _t2025 && Truthy(_t2025) ? _t2025 : ((V)("M0 0"))));
fr2_1821 = (Ge(GetC(GetIdx(GetIdx(L_1817, ((double)(ToInt32(NU_1813) >> (int)(ToUint32(1D) & 31)))), 0D), "f", ref _ic[580]), GetC(GetIdx(GetIdx(L_1817, ((double)(ToInt32(NU_1813) >> (int)(ToUint32(1D) & 31)))), 24D), "f", ref _ic[581])) ? V.True : V.False);
ti_1822 = (Truthy(fr2_1821) ? 0D : 24D);
Call(set_1802, V.Undef, GetC(W_1809, "edge", ref _ic[582]), ((V)("d")), (Call(runs_21, V.Undef, InvokeC(L_1817, "map", ref _ic[584], Fn((V _arrowThis2033, int _argc2026, V P_2032, V _a2029, V _a2030, V _a2031, V[] _rest2027) => {
return GetC(GetIdx(P_2032, ti_1822), "p", ref _ic[583]);
}, 1, "", true)), InvokeC(L_1817, "map", ref _ic[586], Fn((V _arrowThis2041, int _argc2034, V P_2040, V _a2037, V _a2038, V _a2039, V[] _rest2035) => {
return (GtN(GetC(GetIdx(P_2040, ti_1822), "f", ref _ic[585]), 0.05) ? V.True : V.False);
}, 1, "", true))) is var _t2042 && Truthy(_t2042) ? _t2042 : ((V)("M0 0"))));
fd_1823 = new JsStrBuf("");
InvokeC(Arr(((V)(0.084)), ((V)(0.216)), ((V)(0.354)), ((V)(0.495)), ((V)(0.641)), ((V)(0.781)), ((V)(0.916))), "forEach", ref _ic[591], Fn((V _arrowThis2050, int _argc2043, V u_2049, V _a2046, V _a2047, V _a2048, V[] _rest2044) => {
V P_2051 = default;
P_2051 = Call(line_1816, V.Undef, u_2049);
fd_1823.V(Call(runs_21, V.Undef, InvokeC(P_2051, "map", ref _ic[588], Fn((V _arrowThis2059, int _argc2052, V q_2058, V _a2055, V _a2056, V _a2057, V[] _rest2053) => {
return GetC(q_2058, "p", ref _ic[587]);
}, 1, "", true)), InvokeC(P_2051, "map", ref _ic[590], Fn((V _arrowThis2068, int _argc2060, V q_2066, V j_2067, V _a2064, V _a2065, V[] _rest2061) => {
return (((GtN(GetC(q_2066, "f", ref _ic[589]), 0.08) && GtN(j_2067, 0D)) && LtN(j_2067, 24D)) ? V.True : V.False);
}, 2, "", true))));
return default;
}, 1, "", true));
Call(set_1802, V.Undef, GetC(W_1809, "fib", ref _ic[592]), ((V)("d")), (((V)(fd_1823.Str)) is var _t2069 && Truthy(_t2069) ? _t2069 : ((V)("M0 0"))));
PS_1824 = Call(line_1816, V.Undef, ((V)((Truthy(fr2_1821) ? 0.06 : 0.94))));
sj_1825 = (Truthy(fr2_1821) ? new Tup(((V)(1D)), ((V)(5D))) : new Tup(((V)(19D)), ((V)(23D))));
Call(set_1802, V.Undef, GetC(W_1809, "shn", ref _ic[593]), ((V)("d")), (Call(runs_21, V.Undef, InvokeC(PS_1824, "map", ref _ic[595], Fn((V _arrowThis2077, int _argc2070, V q_2076, V _a2073, V _a2074, V _a2075, V[] _rest2071) => {
return GetC(q_2076, "p", ref _ic[594]);
}, 1, "", true)), InvokeC(PS_1824, "map", ref _ic[597], Fn((V _arrowThis2086, int _argc2078, V q_2084, V j_2085, V _a2082, V _a2083, V[] _rest2079) => {
return (((GtN(GetC(q_2084, "f", ref _ic[596]), 0.05) && Ge(j_2085, sj_1825.Get(0))) && Le(j_2085, sj_1825.Get(1))) ? V.True : V.False);
}, 2, "", true))) is var _t2087 && Truthy(_t2087) ? _t2087 : ((V)("M0 0"))));
kS_1826 = GetC(D_1800, "kS", ref _ic[598]);
M2_1827 = FnTup((V _arrowThis2096, int _argc2088, V a_2094, V c_2095, V _a2092, V _a2093, V[] _rest2089) => {
return new Tup(((V)((ToNum(Add(GetIdx(a_2094, 0D), GetIdx(c_2095, 0D))) / 2D))), ((V)((ToNum(Add(GetIdx(a_2094, 1D), GetIdx(c_2095, 1D))) / 2D))));
}, 2, "", true);
flk_1828 = Fn((V _arrowThis2106, int _argc2097, V o_2103, V C_2104, V r_2105, V _a2102, V[] _rest2098) => {
V P_2107 = default;
JsStrBuf d_2108 = null;
P_2107 = Arr();
{
double i_2109 = 0;
i_2109 = 0D;
while (true) {
if (!((i_2109 < 7D))) break;
double a_2111 = 0;
double rr_2112 = 0;
double x_2113 = 0;
double y_2114 = 0;
a_2111 = ((i_2109 * TAU_9) / 7D);
rr_2112 = (ToNum(r_2105) * (0.72 + (0.5 * ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(GetC(o_2103, "k", ref _ic[599])) * 7D) + i_2109))))))));
x_2113 = ((rr_2112 * FdLibm.Cos(a_2111)) * 1.32);
y_2114 = ((rr_2112 * FdLibm.Sin(a_2111)) * 0.74);
InvokeC(P_2107, "push", ref _ic[604], Arr(((V)((ToNum(Add(GetIdx(C_2104, 0D), ((V)((x_2113 * FdLibm.Cos(ToNum(GetC(o_2103, "rot", ref _ic[600])))))))) - (y_2114 * FdLibm.Sin(ToNum(GetC(o_2103, "rot", ref _ic[601]))))))), Add(Add(GetIdx(C_2104, 1D), ((V)((x_2113 * FdLibm.Sin(ToNum(GetC(o_2103, "rot", ref _ic[602]))))))), ((V)((y_2114 * FdLibm.Cos(ToNum(GetC(o_2103, "rot", ref _ic[603])))))))));
i_2109++;
}
}
d_2108 = JsStrBuf.Local(JsStrBuf.Begin().S("M").V(Call(pt_15, V.Undef, Call(M2_1827, V.Undef, GetIdx(P_2107, 6D), GetIdx(P_2107, 0D)))).End());
{
double i_2115 = 0;
i_2115 = 0D;
while (true) {
if (!((i_2115 < 7D))) break;
d_2108.S("Q").V(Call(pt_15, V.Undef, GetIdx(P_2107, i_2115))).S(" ").V(Call(pt_15, V.Undef, Call(M2_1827, V.Undef, GetIdx(P_2107, i_2115), GetIdx(P_2107, ((i_2115 + 1D) % 7D)))));
i_2115++;
}
}
return ((V)(string.Concat(d_2108.Str, "Z")));
return default;
}, 3, "", true);
fatL_1829 = Fn((V _arrowThis2126, int _argc2117, V o_2123, V C_2124, V r_2125, V _a2122, V[] _rest2118) => {
V q_2127 = default;
q_2127 = FnTup((V _arrowThis2136, int _argc2128, V x_2134, V y_2135, V _a2132, V _a2133, V[] _rest2129) => {
return new Tup(((V)((ToNum(Add(GetIdx(C_2124, 0D), ((V)((ToNum(x_2134) * FdLibm.Cos(ToNum(GetC(o_2123, "rot", ref _ic[605])))))))) - (ToNum(y_2135) * FdLibm.Sin(ToNum(GetC(o_2123, "rot", ref _ic[606]))))))), Add(Add(GetIdx(C_2124, 1D), ((V)((ToNum(x_2134) * FdLibm.Sin(ToNum(GetC(o_2123, "rot", ref _ic[607]))))))), ((V)((ToNum(y_2135) * FdLibm.Cos(ToNum(GetC(o_2123, "rot", ref _ic[608]))))))));
}, 2, "", true);
return ((V)(JsStrBuf.Begin().S("M").V(Call(pt_15, V.Undef, Call(q_2127, V.Undef, ((V)(((-0.75) * ToNum(r_2125)))), ((V)(((-0.2) * ToNum(r_2125))))))).S("Q").V(Call(pt_15, V.Undef, Call(q_2127, V.Undef, ((V)(0D)), ((V)((0.12 * ToNum(r_2125))))))).S(" ").V(Call(pt_15, V.Undef, Call(q_2127, V.Undef, ((V)((0.72 * ToNum(r_2125)))), ((V)(((-0.14) * ToNum(r_2125))))))).S("M").V(Call(pt_15, V.Undef, Call(q_2127, V.Undef, ((V)(((-0.55) * ToNum(r_2125)))), ((V)((0.22 * ToNum(r_2125))))))).S("Q").V(Call(pt_15, V.Undef, Call(q_2127, V.Undef, ((V)(0D)), ((V)((0.5 * ToNum(r_2125))))))).S(" ").V(Call(pt_15, V.Undef, Call(q_2127, V.Undef, ((V)((0.5 * ToNum(r_2125)))), ((V)((0.26 * ToNum(r_2125))))))).End()));
return default;
}, 3, "", true);
Call(set_1802, V.Undef, GetC(B_1799, "shd", ref _ic[609]), ((V)("d")), Call(ellD_20, V.Undef, Call(P3_1801, V.Undef, ((V)(50D)), ((V)(20D)), ((V)(0D))), ((V)((((8.6 * ToNum(kS_1826)) * Max(0.35, System.Math.Abs(ToNum(GetC(D_1800, "front", ref _ic[610]))))) + (2.2 * ToNum(kS_1826))))), ((V)((1.7 * ToNum(kS_1826)))), ((V)(0D))));
InvokeC(SN_43, "order", ref _ic[630], GetC(B_1799, "SAL", ref _ic[611]), InvokeC(InvokeC(GetC(B_1799, "FK", ref _ic[627]), "map", ref _ic[628], Fn((V _arrowThis2153, int _argc2146, V o_2152, V _a2149, V _a2150, V _a2151, V[] _rest2147) => {
double up_2154 = 0;
V x_2155 = default;
double y_2156 = 0;
V C_2157 = default;
double r_2158 = 0;
up_2154 = (ToNum(umeV_1804) * (5D + (3D * ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(GetC(o_2152, "k", ref _ic[614])) * 5.3))))))));
x_2155 = Add(GetC(o_2152, "x", ref _ic[615]), ((V)((((ToNum(GetC(o_2152, "x", ref _ic[616])) - 50D) * 0.18) * ToNum(umeV_1804)))));
y_2156 = (ToNum(GetC(o_2152, "y", ref _ic[617])) - up_2154);
C_2157 = Call(P3_1801, V.Undef, x_2155, ((V)(y_2156)), GetC(o_2152, "z", ref _ic[618]));
r_2158 = (ToNum(GetC(o_2152, "r", ref _ic[619])) * ToNum(kS_1826));
Call(set_1802, V.Undef, GetC(o_2152, "b", ref _ic[620]), ((V)("d")), Call(flk_1828, V.Undef, o_2152, C_2157, ((V)(r_2158))));
if (Truthy(GetC(o_2152, "f", ref _ic[621]))) {
Call(set_1802, V.Undef, GetC(o_2152, "f", ref _ic[622]), ((V)("d")), Call(fatL_1829, V.Undef, o_2152, C_2157, ((V)(r_2158))));
}
return NewObj(3).Put("id", ((V)(JsStrBuf.Begin().S("f").V(GetC(o_2152, "k", ref _ic[623])).End()))).Put("e", GetC(o_2152, "g", ref _ic[624])).Put("z", InvokeC(D_1800, "Z3", ref _ic[626], x_2155, ((V)(y_2156)), GetC(o_2152, "z", ref _ic[625]))).V;
return default;
}, 1, "", true)), "sort", ref _ic[629], Fn((V _arrowThis2145, int _argc2137, V a_2143, V b_2144, V _a2141, V _a2142, V[] _rest2138) => {
return ((V)((ToNum(GetC(a_2143, "z", ref _ic[612])) - ToNum(GetC(b_2144, "z", ref _ic[613])))));
}, 2, "", true)));
return default;
}, 2, "draw", false)).V);
slabD_47 = Fn((V _arrowThis2170, int _argc2159, V D_2165, V Q_2166, V zf_2167, V zb_2168, V[] _rest2160) => {
V F_2171 = default;
V K_2172 = default;
V d_2173 = default;
V W_2169 = default;
W_2169 = (_argc2159 > 4 ? _rest2160[0] : V.Undef);
W_2169 = (W_2169 is var _t2174 && Truthy(_t2174) ? _t2174 : GetC(D_2165, "P3", ref _ic[631]));
F_2171 = InvokeC(Q_2166, "map", ref _ic[632], Fn((V _arrowThis2182, int _argc2175, V p_2181, V _a2178, V _a2179, V _a2180, V[] _rest2176) => {
return Call(W_2169, V.Undef, GetIdx(p_2181, 0D), GetIdx(p_2181, 1D), zf_2167);
}, 1, "", true));
K_2172 = InvokeC(Q_2166, "map", ref _ic[633], Fn((V _arrowThis2190, int _argc2183, V p_2189, V _a2186, V _a2187, V _a2188, V[] _rest2184) => {
return Call(W_2169, V.Undef, GetIdx(p_2189, 0D), GetIdx(p_2189, 1D), zb_2168);
}, 1, "", true));
d_2173 = Add(Call(polyW_18, V.Undef, F_2171), Call(polyW_18, V.Undef, K_2172));
{
double i_2191 = 0;
i_2191 = 0D;
while (true) {
if (!(Lt(((V)(i_2191)), GetC(Q_2166, "length", ref _ic[634])))) break;
double j_2193 = 0;
j_2193 = ((i_2191 + 1D) % ToNum(GetC(Q_2166, "length", ref _ic[635])));
d_2173 = Add(d_2173, Call(polyW_18, V.Undef, Arr(GetIdx(F_2171, i_2191), GetIdx(F_2171, j_2193), GetIdx(K_2172, j_2193), GetIdx(K_2172, i_2191))));
i_2191++;
}
}
return d_2173;
return default;
}, 5, "", true);
Set(GetC(SN_43, "h", ref _ic[636]), "slabD", slabD_47);
PEf_48 = Fn((V _arrowThis2203, int _argc2194, V D_2200, V EL_2201, V rT_2202, V _a2199, V[] _rest2195) => {
return FnTup((V _arrowThis2213, int _argc2204, V x_2210, V y_2211, V z_2212, V _a2209, V[] _rest2205) => {
V p_2214 = default;
p_2214 = InvokeC(D_2200, "P3", ref _ic[637], x_2210, y_2211, z_2212);
return new Tup(GetIdx(p_2214, 0D), Add(GetIdx(p_2214, 1D), ((V)((ToNum(EL_2201) * (ToNum(InvokeC(D_2200, "Z3", ref _ic[638], x_2210, y_2211, z_2212)) - ToNum(Call(rT_2202, V.Undef, y_2211))))))));
return default;
}, 3, "", true);
}, 3, "", true);
Set(MODELS_42, "toco", NewObj(2).Put("setup", Fn((V _self2215, int _argc2216, V S_2222, V _a2219, V _a2220, V _a2221, V[] _rest2217) => {
V sk_2223 = default;
V O_2224 = default;
double th_2225 = 0;
double W0_2226 = 0;
V Wy_2227 = default;
V lt_2228 = default;
V mt_2229 = default;
V LF_2230 = default;
V MF_2231 = default;
V SG_2232 = default;
V back_2233 = default;
V FG_2234 = default;
V F_2235 = default;
V add_2236 = default;
V sp_2237 = default;
V hl_2238 = default;
if (_self2215.IsNullish) _self2215 = GlobalV;
{ V _t2239 = S_2222;
if (_t2239.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2239));
{ V _t2240 = Get(_t2239, "sk");
sk_2223 = _t2240; } }
O_2224 = InvokeC(S_2222, "outline", ref _ic[639], sk_2223, ((V)(64D)));
th_2225 = 1.5;
W0_2226 = 9.5;
Wy_2227 = Fn((V _arrowThis2248, int _argc2241, V y_2247, V _a2244, V _a2245, V _a2246, V[] _rest2242) => {
return ((V)((W0_2226 * Pow(H385(((87.5 - ToNum(y_2247)) / 45.5), 0D, 1D), 0.85))));
}, 1, "", true);
lt_2228 = GetIdx(InvokeC(S_2222, "hide", ref _ic[646], Fn((V _arrowThis2256, int _argc2249, V q_2255, V _a2252, V _a2253, V _a2254, V[] _rest2250) => {
return (((GetC(q_2255, "inBody", ref _ic[640]) is var _t2257 && !Truthy(_t2257) ? _t2257 : InvokeC(NewRegExp(RX2, "^url", ""), "test", ref _ic[642], InvokeC(S_2222, "f", ref _ic[641], q_2255))) is var _t2258 && !Truthy(_t2258) ? _t2258 : (SEqS(GetC(q_2255, "tag", ref _ic[643]), "path") ? V.True : V.False)) is var _t2259 && !Truthy(_t2259) ? _t2259 : InvokeC(NewRegExp(RX4, "^M12\\.00 88", ""), "test", ref _ic[645], InvokeC(S_2222, "d", ref _ic[644], q_2255)));
}, 1, "", true)), 0D);
mt_2229 = GetIdx(InvokeC(S_2222, "hide", ref _ic[650], Fn((V _arrowThis2267, int _argc2260, V q_2266, V _a2263, V _a2264, V _a2265, V[] _rest2261) => {
return (GetC(q_2266, "inBody", ref _ic[647]) is var _t2268 && !Truthy(_t2268) ? _t2268 : InvokeC(NewRegExp(RX5, "^M11\\.50 88", ""), "test", ref _ic[649], InvokeC(S_2222, "d", ref _ic[648], q_2266)));
}, 1, "", true)), 0D);
InvokeC(S_2222, "hide", ref _ic[656], Fn((V _arrowThis2276, int _argc2269, V q_2275, V _a2272, V _a2273, V _a2274, V[] _rest2270) => {
return (GetC(q_2275, "inBody", ref _ic[651]) is var _t2277 && !Truthy(_t2277) ? _t2277 : ((((SEqS(GetC(q_2275, "tag", ref _ic[652]), "rect") || SEqS(InvokeC(S_2222, "s", ref _ic[653], q_2275), "#ffb02e")) || SEqS(InvokeC(S_2222, "f", ref _ic[654], q_2275), "#d9952a")) || SEqS(InvokeC(S_2222, "s", ref _ic[655], q_2275), "#fff6cf")) ? V.True : V.False));
}, 1, "", true));
LF_2230 = (Truthy(lt_2228) ? InvokeC(S_2222, "f", ref _ic[657], lt_2228) : ((V)("#86d24e")));
MF_2231 = (Truthy(mt_2229) ? InvokeC(S_2222, "f", ref _ic[658], mt_2229) : ((V)("#8a4526")));
SG_2232 = InvokeC(S_2222, "g", ref _ic[661], GetC(S_2222, "par", ref _ic[659]), GetC(sk_2223, "e", ref _ic[660]));
InvokeC(SG_2232, "appendChild", ref _ic[663], GetC(sk_2223, "e", ref _ic[662]));
back_2233 = Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", InvokeC(S_2222, "f", ref _ic[664], sk_2223)).V, SG_2232, GetC(sk_2223, "e", ref _ic[665]));
FG_2234 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, SG_2232, GetC(sk_2223, "e", ref _ic[666]));
F_2235 = Arr();
add_2236 = Fn((V _arrowThis2289, int _argc2278, V a_2284, V kind_2285, V dz_2286, V r_2287, V[] _rest2279) => {
V id_2288 = default;
id_2288 = (_argc2278 > 4 ? _rest2279[0] : V.Undef);
return InvokeC(F_2235, "push", ref _ic[668], NewObj(6).Put("a", a_2284).Put("kind", kind_2285).Put("dz", dz_2286).Put("r", r_2287).Put("id", Add(kind_2285, GetC(F_2235, "length", ref _ic[667]))).Put("e", Call(el_14, V.Undef, ((V)("path")), (SEqS(kind_2285, "l") ? NewObj(4).Put("fill", LF_2230).Put("stroke", ((V)("#4d9a2a"))).Put("stroke-width", ((V)(0.45))).Put("stroke-opacity", ((V)(0.55))).V : (SEqS(kind_2285, "m") ? NewObj(1).Put("fill", MF_2231).V : (SEqS(kind_2285, "t") ? NewObj(1).Put("fill", ((V)("#ff5a4a"))).V : NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffb02e"))).Put("stroke-width", ((V)(1.5))).Put("stroke-linecap", ((V)("round"))).V))), FG_2234)).V);
}, 5, "", true);
{
double i_2290 = 0;
i_2290 = 0D;
while (true) {
if (!((i_2290 < 13D))) break;
Call(add_2236, V.Undef, ((V)((0.08 + (i_2290 * 0.07)))), ((V)("m")), ((V)(((NumTruthy((i_2290 % 2D)) ? 1D : (-1D)) * 0.3))), ((V)(3.6)));
i_2290++;
}
}
{
double i_2292 = 0;
i_2292 = 0D;
while (true) {
if (!((i_2292 < 30D))) break;
Call(add_2236, V.Undef, ((V)((0.025 + (i_2292 * 0.0328)))), ((V)("l")), GetIdx(Arr(((V)((-0.45))), ((V)(0.1)), ((V)(0.5)), ((V)((-0.1))), ((V)(0.35)), ((V)((-0.35)))), (i_2292 % 6D)), ((V)((3.3 + ((i_2292 % 3D) * 0.45)))));
i_2292++;
}
}
InvokeC(Arr(Arr(((V)(0.16)), ((V)(0.2))), Arr(((V)(0.36)), ((V)((-0.3)))), Arr(((V)(0.62)), ((V)(0.3))), Arr(((V)(0.84)), ((V)((-0.2))))), "forEach", ref _ic[669], Fn((V _arrowThis2305, int _argc2294, V _a2296, V _a2297, V _a2298, V _a2299, V[] _rest2295) => {
V a_2302 = default;
V dz_2304 = default;
{ V _t2300 = ListOf(_a2296);
{ V _t2301 = GetIdx(_t2300, 0D);
a_2302 = _t2301; }
{ V _t2303 = GetIdx(_t2300, 1D);
dz_2304 = _t2303; }
}
return Call(add_2236, V.Undef, a_2302, ((V)("t")), dz_2304, ((V)(2.7)));
}, 1, "", true));
InvokeC(Arr(Arr(((V)(0.24)), ((V)(0.1))), Arr(((V)(0.5)), ((V)((-0.2)))), Arr(((V)(0.7)), ((V)(0.25))), Arr(((V)(0.92)), ((V)(0D)))), "forEach", ref _ic[670], Fn((V _arrowThis2317, int _argc2306, V _a2308, V _a2309, V _a2310, V _a2311, V[] _rest2307) => {
V a_2314 = default;
V dz_2316 = default;
{ V _t2312 = ListOf(_a2308);
{ V _t2313 = GetIdx(_t2312, 0D);
a_2314 = _t2313; }
{ V _t2315 = GetIdx(_t2312, 1D);
dz_2316 = _t2315; }
}
return Call(add_2236, V.Undef, a_2314, ((V)("c")), dz_2316, ((V)(2.4)));
}, 1, "", true));
sp_2237 = InvokeC(S_2222, "path", ref _ic[671], NewObj(2).Put("fill", ((V)("#d9952a"))).Put("opacity", ((V)(0.5))).V);
hl_2238 = InvokeC(S_2222, "path", ref _ic[672], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#fff6cf"))).Put("stroke-width", ((V)(1.2))).Put("opacity", ((V)(0.7))).Put("stroke-linecap", ((V)("round"))).V);
return NewObj(16).Put("O", O_2224).Put("th", ((V)(th_2225))).Put("Wy", Wy_2227).Put("SG", SG_2232).Put("back", back_2233).Put("FG", FG_2234).Put("F", F_2235).Put("sp", sp_2237).Put("hl", hl_2238).Put("slab", ((V)(1D))).Put("rx", ((V)(38D))).Put("ya", ((V)(44D))).Put("yb", ((V)(86D))).Put("rT", Fn((V _arrowThis2325, int _argc2318, V y_2324, V _a2321, V _a2322, V _a2323, V[] _rest2319) => {
return Call(halfW_38, V.Undef, O_2224, y_2324);
}, 1, "rT", true)).Put("zAt", Fn((V _arrowThis2334, int _argc2326, V x_2332, V y_2333, V _a2330, V _a2331, V[] _rest2327) => {
return Add(Call(Wy_2227, V.Undef, y_2333), ((V)(th_2225)));
}, 2, "zAt", true)).Put("zE", Fn((V _arrowThis2343, int _argc2335, V dx_2341, V dy_2342, V _a2339, V _a2340, V[] _rest2336) => {
return Add(Add(Call(Wy_2227, V.Undef, Add(GetC(S_2222, "HY", ref _ic[673]), dy_2342)), ((V)(th_2225))), ((V)(0.3)));
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self2344, int _argc2345, V B_2351, V D_2352, V _a2349, V _a2350, V[] _rest2346) => {
V P3_2353 = default;
V Z3_2354 = default;
V set_2355 = default;
V snap_2356 = default;
double k_2357 = 0;
V W_2358 = default;
V th_2359 = default;
V fr_2360 = default;
V sh_2361 = default;
V L_2362 = default;
double s_2363 = 0;
V SP_2364 = default;
V hp_2365 = default;
if (_self2344.IsNullish) _self2344 = GlobalV;
{ V _t2366 = D_2352;
if (_t2366.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2366));
{ V _t2367 = Get(_t2366, "P3");
P3_2353 = _t2367; }
{ V _t2368 = Get(_t2366, "Z3");
Z3_2354 = _t2368; }
{ V _t2369 = Get(_t2366, "set");
set_2355 = _t2369; } }
snap_2356 = Call(clamp_12, V.Undef, InvokeC(D_2352, "bv", ref _ic[675], ((V)("snap"))), ((V)((-0.8))), ((V)(1.6)));
k_2357 = (1D + (ToNum(snap_2356) * 0.6));
W_2358 = Fn((V _arrowThis2377, int _argc2370, V y_2376, V _a2373, V _a2374, V _a2375, V[] _rest2371) => {
return ((V)((ToNum(InvokeC(B_2351, "Wy", ref _ic[676], y_2376)) * k_2357)));
}, 1, "", true);
th_2359 = GetC(B_2351, "th", ref _ic[677]);
fr_2360 = (GeN(GetC(D_2352, "front", ref _ic[678]), 0D) ? V.True : V.False);
sh_2361 = Fn((V _arrowThis2385, int _argc2378, V sg_2384, V _a2381, V _a2382, V _a2383, V[] _rest2379) => {
V o_2386 = default;
o_2386 = Arr();
InvokeC(GetC(B_2351, "O", ref _ic[681]), "forEach", ref _ic[682], Fn((V _arrowThis2394, int _argc2387, V p_2393, V _a2390, V _a2391, V _a2392, V[] _rest2388) => {
V z_2395 = default;
z_2395 = Call(W_2358, V.Undef, GetIdx(p_2393, 1D));
InvokeC(o_2386, "push", ref _ic[679], Call(P3_2353, V.Undef, GetIdx(p_2393, 0D), GetIdx(p_2393, 1D), ((V)((ToNum(sg_2384) * ToNum(z_2395))))));
InvokeC(o_2386, "push", ref _ic[680], Call(P3_2353, V.Undef, GetIdx(p_2393, 0D), GetIdx(p_2393, 1D), ((V)((ToNum(sg_2384) * ToNum(Add(z_2395, th_2359)))))));
return default;
}, 1, "", true));
return InvokeC(D_2352, "hull", ref _ic[683], o_2386);
return default;
}, 1, "", true);
Set(B_2351, "d", Call(sh_2361, V.Undef, ((V)(1D))));
Call(set_2355, V.Undef, GetC(B_2351, "back", ref _ic[684]), ((V)("d")), Call(sh_2361, V.Undef, ((V)((-1D)))));
L_2362 = InvokeC(InvokeC(GetC(B_2351, "F", ref _ic[707]), "map", ref _ic[708], Fn((V _arrowThis2413, int _argc2405, V o_2411, V i_2412, V _a2409, V _a2410, V[] _rest2406) => {
double a_2414 = 0;
double @out_2415 = 0;
double wob_2416 = 0;
double x_2417 = 0;
double y_2418 = 0;
double z_2419 = 0;
V C_2420 = default;
double r_2421 = 0;
a_2414 = (System.Math.PI * (1D - ToNum(GetC(o_2411, "a", ref _ic[687]))));
@out_2415 = (SEqS(GetC(o_2411, "kind", ref _ic[691]), "l") ? (1.8 + ((ToNum(GetC(o_2411, "r", ref _ic[688])) - 3.3) * 1.4)) : (SEqS(GetC(o_2411, "kind", ref _ic[690]), "m") ? 1.2 : (SEqS(GetC(o_2411, "kind", ref _ic[689]), "t") ? 3.4 : 4.2)));
wob_2416 = ((FdLibm.Sin(((ToNum(GetC(D_2352, "ts", ref _ic[692])) * 3D) + (ToNum(i_2412) * 1.7))) * 0.4) + ((ToNum(snap_2356) * FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_2352, "ts", ref _ic[693])) * 18D))), i_2412)))) * 0.8));
x_2417 = ((50D + ((38D + @out_2415) * FdLibm.Cos(a_2414))) + (ToNum(GetC(D_2352, "ox", ref _ic[694])) * 0.15));
y_2418 = ((86D - (((44D + @out_2415) + wob_2416) * FdLibm.Sin(a_2414))) - (ToNum(GetC(D_2352, "oy", ref _ic[695])) * 0.25));
z_2419 = ((ToNum(GetC(o_2411, "dz", ref _ic[696])) * ToNum(Call(W_2358, V.Undef, ((V)(y_2418))))) * 1.6);
C_2420 = Call(P3_2353, V.Undef, ((V)(x_2417)), ((V)(y_2418)), ((V)(z_2419)));
r_2421 = ((ToNum(GetC(o_2411, "r", ref _ic[697])) * ToNum(GetC(D_2352, "kS", ref _ic[698]))) * (SEqS(GetC(o_2411, "kind", ref _ic[699]), "l") ? (1D + H385((ToNum(Call(W_2358, V.Undef, ((V)(y_2418)))) / 14D), 0D, 0.4)) : 1D));
if (SEqS(GetC(o_2411, "kind", ref _ic[700]), "c")) {
Tup t_2422 = default;
t_2422 = new Tup(((V)(FdLibm.Cos((a_2414 + 1.2)))), ((V)((-FdLibm.Sin((a_2414 + 1.2))))));
Call(set_2355, V.Undef, GetC(o_2411, "e", ref _ic[701]), ((V)("d")), ((V)(JsStrBuf.Begin().S("M").V(Call(pt_15, V.Undef, Arr(((V)((ToNum(GetIdx(C_2420, 0D)) - (ToNum(t_2422.Get(0)) * r_2421)))), ((V)((ToNum(GetIdx(C_2420, 1D)) - (ToNum(t_2422.Get(1)) * r_2421))))))).S("L").V(Call(pt_15, V.Undef, Arr(Add(GetIdx(C_2420, 0D), ((V)((ToNum(t_2422.Get(0)) * r_2421)))), Add(GetIdx(C_2420, 1D), ((V)((ToNum(t_2422.Get(1)) * r_2421))))))).End())));
} else {
if (SEqS(GetC(o_2411, "kind", ref _ic[702]), "t")) {
Call(set_2355, V.Undef, GetC(o_2411, "e", ref _ic[703]), ((V)("d")), Call(ellD_20, V.Undef, C_2420, ((V)(r_2421)), ((V)((r_2421 * 0.9))), ((V)((-a_2414)))));
} else {
Call(set_2355, V.Undef, GetC(o_2411, "e", ref _ic[704]), ((V)("d")), Call(circD_19, V.Undef, C_2420, ((V)(r_2421))));
}
}
return NewObj(3).Put("id", GetC(o_2411, "id", ref _ic[705])).Put("e", GetC(o_2411, "e", ref _ic[706])).Put("z", Call(Z3_2354, V.Undef, ((V)(x_2417)), ((V)(y_2418)), ((V)(z_2419)))).V;
return default;
}, 2, "", true)), "sort", ref _ic[709], Fn((V _arrowThis2404, int _argc2396, V a_2402, V b_2403, V _a2400, V _a2401, V[] _rest2397) => {
return ((V)((ToNum(GetC(a_2402, "z", ref _ic[685])) - ToNum(GetC(b_2403, "z", ref _ic[686])))));
}, 2, "", true));
InvokeC(SN_43, "order", ref _ic[711], GetC(B_2351, "FG", ref _ic[710]), L_2362);
s_2363 = (Truthy(fr_2360) ? 1D : (-1D));
SP_2364 = Arr(Arr(((V)(24D)), ((V)(78D))), Arr(((V)(76D)), ((V)(79D))), Arr(((V)(31D)), ((V)(84D))), Arr(((V)(69D)), ((V)(84D))), Arr(((V)(22D)), ((V)(64D))), Arr(((V)(78D)), ((V)(63D))), Arr(((V)(36D)), ((V)(49D))), Arr(((V)(64D)), ((V)(48D))), Arr(((V)(45D)), ((V)(70D))), Arr(((V)(57D)), ((V)(77D))));
Call(set_2355, V.Undef, GetC(B_2351, "sp", ref _ic[712]), ((V)("d")), InvokeC(InvokeC(SP_2364, "map", ref _ic[714], Fn((V _arrowThis2434, int _argc2423, V _a2425, V _a2426, V _a2427, V _a2428, V[] _rest2424) => {
V x_2431 = default;
V y_2433 = default;
{ V _t2429 = ListOf(_a2425);
{ V _t2430 = GetIdx(_t2429, 0D);
x_2431 = _t2430; }
{ V _t2432 = GetIdx(_t2429, 1D);
y_2433 = _t2432; }
}
return Call(circD_19, V.Undef, Call(P3_2353, V.Undef, x_2431, y_2433, ((V)((s_2363 * ToNum(Add(Add(Call(W_2358, V.Undef, y_2433), th_2359), ((V)(0.1)))))))), ((V)((0.8 * ToNum(GetC(D_2352, "kS", ref _ic[713]))))));
}, 1, "", true)), "join", ref _ic[715], ((V)(""))));
hp_2365 = Arr();
{
double i_2435 = 0;
i_2435 = 0D;
while (true) {
if (!((i_2435 <= 24D))) break;
double a_2437 = 0;
double x_2438 = 0;
double y_2439 = 0;
a_2437 = ((System.Math.PI * i_2435) / 24D);
x_2438 = (50D + (33.5 * FdLibm.Cos(a_2437)));
y_2439 = (86D - (39.5 * FdLibm.Sin(a_2437)));
InvokeC(hp_2365, "push", ref _ic[716], Call(P3_2353, V.Undef, ((V)(x_2438)), ((V)(y_2439)), ((V)((s_2363 * ToNum(Add(Add(Call(W_2358, V.Undef, ((V)(y_2439))), th_2359), ((V)(0.15)))))))));
i_2435++;
}
}
Call(set_2355, V.Undef, GetC(B_2351, "hl", ref _ic[717]), ((V)("d")), Call(runs_21, V.Undef, hp_2365, InvokeC(hp_2365, "map", ref _ic[718], Fn((V _arrowThis2446, int _argc2440, V _a2442, V _a2443, V _a2444, V _a2445, V[] _rest2441) => {
return (true ? V.True : V.False);
}, 0, "", true))));
InvokeC(SN_43, "order", ref _ic[730], GetC(B_2351, "SG", ref _ic[719]), (Truthy(fr_2360) ? Arr(NewObj(2).Put("id", ((V)("b"))).Put("e", GetC(B_2351, "back", ref _ic[720])).V, NewObj(2).Put("id", ((V)("f"))).Put("e", GetC(B_2351, "FG", ref _ic[721])).V, NewObj(2).Put("id", ((V)("s"))).Put("e", GetC(GetC(GetC(B_2351, "S", ref _ic[722]), "sk", ref _ic[723]), "e", ref _ic[724])).V) : Arr(NewObj(2).Put("id", ((V)("s"))).Put("e", GetC(GetC(GetC(B_2351, "S", ref _ic[725]), "sk", ref _ic[726]), "e", ref _ic[727])).V, NewObj(2).Put("id", ((V)("f"))).Put("e", GetC(B_2351, "FG", ref _ic[728])).V, NewObj(2).Put("id", ((V)("b"))).Put("e", GetC(B_2351, "back", ref _ic[729])).V)));
return default;
}, 2, "draw", false)).V);
Set(MODELS_42, "churro", NewObj(2).Put("setup", Fn((V _self2447, int _argc2448, V S_2454, V _a2451, V _a2452, V _a2453, V[] _rest2449) => {
V sk_2455 = default;
V O_2456 = default;
V rT_2457 = default;
V ch_2458 = default;
V CF_2459 = default;
V sh_2460 = default;
V gv_2461 = default;
V cr_2462 = default;
V sug_2463 = default;
V dz_2464 = default;
V dzh_2465 = default;
V cap_2466 = default;
V cg_2467 = default;
V cg2_2468 = default;
V SU_2469 = default;
V DR_2470 = default;
V yd_2471 = default;
V DZ_2472 = default;
V pre_2473 = default;
if (_self2447.IsNullish) _self2447 = GlobalV;
{ V _t2474 = S_2454;
if (_t2474.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2474));
{ V _t2475 = Get(_t2474, "sk");
sk_2455 = _t2475; } }
O_2456 = InvokeC(S_2454, "outline", ref _ic[731], sk_2455, ((V)(64D)));
rT_2457 = Fn((V _arrowThis2483, int _argc2476, V y_2482, V _a2479, V _a2480, V _a2481, V[] _rest2477) => {
return Call(halfW_38, V.Undef, O_2456, Call(clamp_12, V.Undef, y_2482, ((V)(12.2)), ((V)(86.8))));
}, 1, "", true);
ch_2458 = GetIdx(InvokeC(S_2454, "hide", ref _ic[735], Fn((V _arrowThis2491, int _argc2484, V q_2490, V _a2487, V _a2488, V _a2489, V[] _rest2485) => {
return (GetC(q_2490, "inBody", ref _ic[732]) is var _t2492 && !Truthy(_t2492) ? _t2492 : InvokeC(NewRegExp(RX6, "^M29 \\d+ L29 22", ""), "test", ref _ic[734], InvokeC(S_2454, "d", ref _ic[733], q_2490)));
}, 1, "", true)), 0D);
CF_2459 = (Truthy(ch_2458) ? InvokeC(S_2454, "f", ref _ic[736], ch_2458) : ((V)("#5e3620")));
InvokeC(S_2454, "hide", ref _ic[745], Fn((V _arrowThis2500, int _argc2493, V q_2499, V _a2496, V _a2497, V _a2498, V[] _rest2494) => {
return (GetC(q_2499, "inBody", ref _ic[737]) is var _t2506 && !Truthy(_t2506) ? _t2506 : (((((InvokeC(S_2454, "dk", ref _ic[738], q_2499, ((V)("dz"))) is var _t2501 && Truthy(_t2501) ? _t2501 : (SEqS(InvokeC(S_2454, "s", ref _ic[739], q_2499), "#9a5420") ? V.True : V.False)) is var _t2502 && Truthy(_t2502) ? _t2502 : (SEqS(InvokeC(S_2454, "s", ref _ic[740], q_2499), "#ffe8c0") ? V.True : V.False)) is var _t2503 && Truthy(_t2503) ? _t2503 : (SEqS(InvokeC(S_2454, "s", ref _ic[741], q_2499), "#b8865e") ? V.True : V.False)) is var _t2504 && Truthy(_t2504) ? _t2504 : (SEqS(InvokeC(S_2454, "s", ref _ic[742], q_2499), "#a87652") ? V.True : V.False)) is var _t2505 && Truthy(_t2505) ? _t2505 : ((SEqS(GetC(q_2499, "tag", ref _ic[743]), "circle") && SEqS(InvokeC(S_2454, "f", ref _ic[744], q_2499), "#ffffff")) ? V.True : V.False)));
}, 1, "", true));
sh_2460 = InvokeC(S_2454, "path", ref _ic[747], NewObj(1).Put("fill", InvokeC(S_2454, "lgrad", ref _ic[746], ((V)("crsh")), Arr(Arr(((V)(0D)), ((V)("#6a3410")), ((V)(0.38))), Arr(((V)(0.16)), ((V)("#6a3410")), ((V)(0.08))), Arr(((V)(0.32)), ((V)("#fff2d0")), ((V)(0.34))), Arr(((V)(0.48)), ((V)("#fff2d0")), ((V)(0D))), Arr(((V)(0.78)), ((V)("#4a2008")), ((V)(0.06))), Arr(((V)(1D)), ((V)("#4a2008")), ((V)(0.42)))))).V);
gv_2461 = InvokeC(S_2454, "path", ref _ic[748], NewObj(6).Put("fill", ((V)("none"))).Put("stroke", ((V)("#9a5420"))).Put("stroke-width", ((V)(1.1))).Put("opacity", ((V)(0.55))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V);
cr_2462 = InvokeC(S_2454, "path", ref _ic[749], NewObj(6).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffe8c0"))).Put("stroke-width", ((V)(0.85))).Put("opacity", ((V)(0.6))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V);
sug_2463 = InvokeC(S_2454, "path", ref _ic[750], NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.9))).V);
dz_2464 = InvokeC(S_2454, "path", ref _ic[751], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#4e2c18"))).Put("stroke-width", ((V)(2.1))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V);
dzh_2465 = InvokeC(S_2454, "path", ref _ic[752], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#9a6a48"))).Put("stroke-width", ((V)(0.6))).Put("opacity", ((V)(0.8))).Put("stroke-linecap", ((V)("round"))).V);
cap_2466 = InvokeC(S_2454, "path", ref _ic[753], NewObj(1).Put("fill", CF_2459).V);
cg_2467 = InvokeC(S_2454, "path", ref _ic[754], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#b8865e"))).Put("stroke-width", ((V)(1.1))).Put("opacity", ((V)(0.7))).Put("stroke-linecap", ((V)("round"))).V);
cg2_2468 = InvokeC(S_2454, "path", ref _ic[755], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#a87652"))).Put("stroke-width", ((V)(1.2))).Put("opacity", ((V)(0.55))).Put("stroke-linecap", ((V)("round"))).V);
SU_2469 = InvokeC(Array_from(NewObj(1).Put("length", ((V)(30D))).V, FnTup((V _arrowThis2527, int _argc2519, V __2525, V i_2526, V _a2523, V _a2524, V[] _rest2520) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_2526) * 3.1))))) * TAU_9))), ((V)((46D + (ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_2526) * 7.7))))) * 38D)))));
}, 2, "", true)), "filter", ref _ic[756], Fn((V _arrowThis2518, int _argc2507, V _a2509, V _a2510, V _a2511, V _a2512, V[] _rest2508) => {
V f_2515 = default;
V y_2517 = default;
{ V _t2513 = ListOf(_a2509);
{ V _t2514 = GetIdx(_t2513, 0D);
f_2515 = _t2514; }
{ V _t2516 = GetIdx(_t2513, 1D);
y_2517 = _t2516; }
}
return (!((((System.Math.Abs(FdLibm.Atan2(FdLibm.Sin(ToNum(f_2515)), FdLibm.Cos(ToNum(f_2515)))) < 0.62) && GtN(y_2517, 41D)) && LtN(y_2517, 64D))) ? V.True : V.False);
}, 1, "", true));
DR_2470 = Arr(Arr(((V)(0D)), ((V)(6.5)), ((V)(0.17))), Arr(((V)(0.5)), ((V)(2.2)), ((V)(0.13))), Arr(((V)((-0.5))), ((V)(2.4)), ((V)(0.13))), Arr(((V)(0.98)), ((V)(9.5)), ((V)(0.15))), Arr(((V)((-0.98))), ((V)(10.5)), ((V)(0.15))), Arr(((V)(1.75)), ((V)(7D)), ((V)(0.16))), Arr(((V)((-1.8))), ((V)(8.5)), ((V)(0.14))), Arr(((V)(2.5)), ((V)(10D)), ((V)(0.15))), Arr(((V)((-2.55))), ((V)(6.5)), ((V)(0.16))), Arr(((V)(3.14)), ((V)(9D)), ((V)(0.17))));
yd_2471 = Fn((V _arrowThis2535, int _argc2528, V f_2534, V _a2531, V _a2532, V _a2533, V[] _rest2529) => {
double y_2536 = 0;
y_2536 = (37D + (1.2 * FdLibm.Sin(((5D * ToNum(f_2534)) + 0.7))));
InvokeC(DR_2470, "forEach", ref _ic[757], Fn((V _arrowThis2550, int _argc2537, V _a2539, V _a2540, V _a2541, V _a2542, V[] _rest2538) => {
double d_2551 = 0;
V c_2545 = default;
V L_2547 = default;
V w_2549 = default;
{ V _t2543 = ListOf(_a2539);
{ V _t2544 = GetIdx(_t2543, 0D);
c_2545 = _t2544; }
{ V _t2546 = GetIdx(_t2543, 1D);
L_2547 = _t2546; }
{ V _t2548 = GetIdx(_t2543, 2D);
w_2549 = _t2548; }
}
d_2551 = (FdLibm.Atan2(FdLibm.Sin((ToNum(f_2534) - ToNum(c_2545))), FdLibm.Cos((ToNum(f_2534) - ToNum(c_2545)))) / ToNum(w_2549));
if ((System.Math.Abs(d_2551) < 1D)) {
y_2536 = Max(y_2536, (37D + (ToNum(L_2547) * System.Math.Sqrt((1D - (d_2551 * d_2551))))));
}
return default;
}, 1, "", true));
return ((V)(y_2536));
return default;
}, 1, "", true);
DZ_2472 = Arr(Arr(((V)(67D)), ((V)(0.4)), ((V)(1.1))), Arr(((V)(75.2)), ((V)(2.3)), ((V)(4D))), Arr(((V)(83D)), ((V)(4.3)), ((V)(2.6))));
pre_2473 = Fn((V _arrowThis2559, int _argc2552, V P_2558, V _a2555, V _a2556, V _a2557, V[] _rest2553) => {
V c_2560 = default;
c_2560 = Call(clamp_12, V.Undef, (((V)(ToNum(GetC(P_2558, "cork", ref _ic[759])))) is var _t2562 && Truthy(_t2562) ? _t2562 : ((V)(0D))), ((V)((-1.2))), ((V)(1.2)));
return (Truthy(c_2560) ? Object_assign(NewObj(0).V, P_2558, NewObj(2).Put("spin", Add((((V)(ToNum(GetC(P_2558, "spin", ref _ic[760])))) is var _t2563 && Truthy(_t2563) ? _t2563 : ((V)(0D))), ((V)((ToNum(c_2560) * 17D))))).Put("hyaw", Add((((V)(ToNum(GetC(P_2558, "hyaw", ref _ic[761])))) is var _t2564 && Truthy(_t2564) ? _t2564 : ((V)(0D))), ((V)((ToNum(c_2560) * 0.2))))).V) : P_2558);
return default;
}, 1, "", true);
return NewObj(19).Put("O", O_2456).Put("rT", rT_2457).Put("sh", sh_2460).Put("gv", gv_2461).Put("cr", cr_2462).Put("sug", sug_2463).Put("dz", dz_2464).Put("dzh", dzh_2465).Put("cap", cap_2466).Put("cg", cg_2467).Put("cg2", cg2_2468).Put("SU", SU_2469).Put("yd", yd_2471).Put("DZ", DZ_2472).Put("pre", pre_2473).Put("rx", ((V)(21D))).Put("ya", ((V)(22D))).Put("yb", ((V)(82D))).Put("zE", Fn((V _arrowThis2573, int _argc2565, V dx_2571, V dy_2572, V _a2569, V _a2570, V[] _rest2566) => {
V r_2574 = default;
r_2574 = Call(rT_2457, V.Undef, Add(GetC(S_2454, "HY", ref _ic[762]), dy_2572));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_2574) * ToNum(r_2574)) - (ToNum(dx_2571) * ToNum(dx_2571))))) + 0.3)));
return default;
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self2575, int _argc2576, V B_2582, V D_2583, V _a2580, V _a2581, V[] _rest2577) => {
V P3_2584 = default;
V set_2585 = default;
V rT_2586 = default;
V cork_2587 = default;
V P_2588 = default;
V vis_2589 = default;
V hp_2590 = default;
V fz_2591 = default;
V tw_2592 = default;
JsStrBuf gd_2593 = null;
JsStrBuf cd_2594 = null;
JsStrBuf zd_2595 = null;
JsStrBuf zh_2596 = null;
V A_2597 = default;
if (_self2575.IsNullish) _self2575 = GlobalV;
{ V _t2598 = D_2583;
if (_t2598.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2598));
{ V _t2599 = Get(_t2598, "P3");
P3_2584 = _t2599; }
{ V _t2600 = Get(_t2598, "set");
set_2585 = _t2600; } }
rT_2586 = GetC(B_2582, "rT", ref _ic[763]);
cork_2587 = Call(clamp_12, V.Undef, InvokeC(D_2583, "bv", ref _ic[765], ((V)("cork"))), ((V)((-1.2))), ((V)(1.2)));
P_2588 = Fn((V _arrowThis2610, int _argc2601, V f_2607, V y_2608, V k_2609, V _a2606, V[] _rest2602) => {
double r_2611 = 0;
r_2611 = (ToNum(Call(rT_2586, V.Undef, y_2608)) * ToNum((k_2609 is var _t2612 && Truthy(_t2612) ? _t2612 : ((V)(1D)))));
return Call(P3_2584, V.Undef, ((V)((50D + (r_2611 * FdLibm.Sin(ToNum(f_2607)))))), y_2608, ((V)((r_2611 * FdLibm.Cos(ToNum(f_2607))))));
return default;
}, 3, "", true);
vis_2589 = Fn((V _arrowThis2621, int _argc2613, V f_2619, V y_2620, V _a2617, V _a2618, V[] _rest2614) => {
V r_2622 = default;
r_2622 = Call(rT_2586, V.Undef, y_2620);
return (GtN(Invoke(D_2583, "facing", ((V)((50D + (ToNum(r_2622) * FdLibm.Sin(ToNum(f_2619)))))), y_2620, ((V)((ToNum(r_2622) * FdLibm.Cos(ToNum(f_2619))))), ((V)(FdLibm.Sin(ToNum(f_2619)))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(f_2619))))), 0.01) ? V.True : V.False);
return default;
}, 2, "", true);
hp_2590 = Arr();
{
double i_2623 = 0;
i_2623 = 0D;
while (true) {
if (!((i_2623 <= 18D))) break;
double y_2625 = 0;
y_2625 = (12.2 + ((74.6 * i_2623) / 18D));
{
double k_2626 = 0;
k_2626 = 0D;
while (true) {
if (!((k_2626 < 24D))) break;
InvokeC(hp_2590, "push", ref _ic[766], Call(P_2588, V.Undef, ((V)(((k_2626 / 24D) * TAU_9))), ((V)(y_2625)), ((V)(1.02))));
k_2626++;
}
}
i_2623++;
}
}
Set(B_2582, "d", InvokeC(D_2583, "hull", ref _ic[767], hp_2590));
Call(set_2585, V.Undef, GetC(B_2582, "sh", ref _ic[768]), ((V)("d")), GetC(B_2582, "d", ref _ic[769]));
fz_2591 = Fn((V _arrowThis2636, int _argc2628, V f_2634, V y_2635, V _a2632, V _a2633, V[] _rest2629) => {
return ((((System.Math.Abs(FdLibm.Atan2(FdLibm.Sin(ToNum(f_2634)), FdLibm.Cos(ToNum(f_2634)))) < 0.6) && GtN(y_2635, 40D)) && LtN(y_2635, 66D)) ? V.True : V.False);
}, 2, "", true);
tw_2592 = Fn((V _arrowThis2644, int _argc2637, V y_2643, V _a2640, V _a2641, V _a2642, V[] _rest2638) => {
return ((V)((((ToNum(cork_2587) * 0.9) * (51D - ToNum(y_2643))) / 75D)));
}, 1, "", true);
gd_2593 = JsStrBuf.Local("");
cd_2594 = JsStrBuf.Local("");
{
double k_2645 = 0;
k_2645 = 0D;
while (true) {
if (!((k_2645 < 8D))) break;
V G_2647 = default;
V Go_2648 = default;
V C_2649 = default;
V Co_2650 = default;
G_2647 = Arr();
Go_2648 = Arr();
C_2649 = Arr();
Co_2650 = Arr();
{
double y_2651 = 0;
y_2651 = 39D;
while (true) {
if (!((y_2651 <= 85D))) break;
V fg_2653 = default;
V fc_2654 = default;
fg_2653 = Add(((V)((((k_2645 + 0.5) * TAU_9) / 8D))), Call(tw_2592, V.Undef, ((V)(y_2651))));
fc_2654 = Add(((V)(((k_2645 * TAU_9) / 8D))), Call(tw_2592, V.Undef, ((V)(y_2651))));
InvokeC(G_2647, "push", ref _ic[770], Call(P_2588, V.Undef, fg_2653, ((V)(y_2651)), ((V)(0.985))));
InvokeC(Go_2648, "push", ref _ic[771], (Call(vis_2589, V.Undef, fg_2653, ((V)(y_2651))) is var _t2655 && !Truthy(_t2655) ? _t2655 : (!(Truthy(Call(fz_2591, V.Undef, fg_2653, ((V)(y_2651))))) ? V.True : V.False)));
InvokeC(C_2649, "push", ref _ic[772], Call(P_2588, V.Undef, fc_2654, ((V)(y_2651)), ((V)(1.01))));
InvokeC(Co_2650, "push", ref _ic[773], (Call(vis_2589, V.Undef, fc_2654, ((V)(y_2651))) is var _t2656 && !Truthy(_t2656) ? _t2656 : (!(Truthy(Call(fz_2591, V.Undef, fc_2654, ((V)(y_2651))))) ? V.True : V.False)));
y_2651 = (y_2651 + 2D);
}
}
gd_2593.V(Call(runs_21, V.Undef, G_2647, Go_2648));
cd_2594.V(Call(runs_21, V.Undef, C_2649, Co_2650));
k_2645++;
}
}
Call(set_2585, V.Undef, GetC(B_2582, "gv", ref _ic[774]), ((V)("d")), (((V)(gd_2593.Str)) is var _t2657 && Truthy(_t2657) ? _t2657 : ((V)("M0 0"))));
Call(set_2585, V.Undef, GetC(B_2582, "cr", ref _ic[775]), ((V)("d")), (((V)(cd_2594.Str)) is var _t2658 && Truthy(_t2658) ? _t2658 : ((V)("M0 0"))));
Call(set_2585, V.Undef, GetC(B_2582, "sug", ref _ic[776]), ((V)("d")), (InvokeC(InvokeC(InvokeC(GetC(B_2582, "SU", ref _ic[778]), "filter", ref _ic[779], Fn((V _arrowThis2682, int _argc2671, V _a2673, V _a2674, V _a2675, V _a2676, V[] _rest2672) => {
V f_2679 = default;
V y_2681 = default;
{ V _t2677 = ListOf(_a2673);
{ V _t2678 = GetIdx(_t2677, 0D);
f_2679 = _t2678; }
{ V _t2680 = GetIdx(_t2677, 1D);
y_2681 = _t2680; }
}
return Call(vis_2589, V.Undef, Add(f_2679, Call(tw_2592, V.Undef, y_2681)), y_2681);
}, 1, "", true)), "map", ref _ic[780], Fn((V _arrowThis2670, int _argc2659, V _a2661, V _a2662, V _a2663, V _a2664, V[] _rest2660) => {
V f_2667 = default;
V y_2669 = default;
{ V _t2665 = ListOf(_a2661);
{ V _t2666 = GetIdx(_t2665, 0D);
f_2667 = _t2666; }
{ V _t2668 = GetIdx(_t2665, 1D);
y_2669 = _t2668; }
}
return Call(circD_19, V.Undef, Call(P_2588, V.Undef, Add(f_2667, Call(tw_2592, V.Undef, y_2669)), y_2669, ((V)(1.02))), ((V)((0.5 * ToNum(GetC(D_2583, "kS", ref _ic[777]))))));
}, 1, "", true)), "join", ref _ic[781], ((V)(""))) is var _t2683 && Truthy(_t2683) ? _t2683 : ((V)("M0 0"))));
zd_2595 = new JsStrBuf("");
zh_2596 = new JsStrBuf("");
InvokeC(GetC(B_2582, "DZ", ref _ic[786]), "forEach", ref _ic[787], Fn((V _arrowThis2697, int _argc2684, V _a2686, V _a2687, V _a2688, V _a2689, V[] _rest2685) => {
V Q_2698 = default;
V ok_2699 = default;
V Qh_2700 = default;
V okh_2701 = default;
V yc_2692 = default;
V p1_2694 = default;
V p2_2696 = default;
{ V _t2690 = ListOf(_a2686);
{ V _t2691 = GetIdx(_t2690, 0D);
yc_2692 = _t2691; }
{ V _t2693 = GetIdx(_t2690, 1D);
p1_2694 = _t2693; }
{ V _t2695 = GetIdx(_t2690, 2D);
p2_2696 = _t2695; }
}
Q_2698 = Arr();
ok_2699 = Arr();
Qh_2700 = Arr();
okh_2701 = Arr();
{
double k_2702 = 0;
k_2702 = 0D;
while (true) {
if (!((k_2702 <= 96D))) break;
double f_2704 = 0;
V y_2705 = default;
V ff_2706 = default;
V v_2707 = default;
f_2704 = ((k_2702 / 96D) * TAU_9);
y_2705 = Add(Add(yc_2692, ((V)((2.3 * FdLibm.Sin(ToNum(Add(((V)((3D * f_2704))), p1_2694))))))), ((V)((0.5 * FdLibm.Sin(ToNum(Add(((V)((7D * f_2704))), p2_2696)))))));
ff_2706 = Add(((V)(f_2704)), Call(tw_2592, V.Undef, y_2705));
v_2707 = Call(vis_2589, V.Undef, ff_2706, y_2705);
InvokeC(Q_2698, "push", ref _ic[782], Call(P_2588, V.Undef, ff_2706, y_2705, ((V)(1.03))));
InvokeC(ok_2699, "push", ref _ic[783], v_2707);
InvokeC(Qh_2700, "push", ref _ic[784], Call(P_2588, V.Undef, ff_2706, ((V)((ToNum(y_2705) - 0.55))), ((V)(1.04))));
InvokeC(okh_2701, "push", ref _ic[785], (v_2707 is var _t2708 && !Truthy(_t2708) ? _t2708 : ((FdLibm.Cos(ToNum(Add(Add(((V)((f_2704 * 3D))), p1_2694), ((V)(0.6))))) > 0.1) ? V.True : V.False)));
k_2702++;
}
}
zd_2595.V(Call(runs_21, V.Undef, Q_2698, ok_2699));
zh_2596.V(Call(runs_21, V.Undef, Qh_2700, okh_2701));
return default;
}, 1, "", true));
Call(set_2585, V.Undef, GetC(B_2582, "dz", ref _ic[788]), ((V)("d")), (((V)(zd_2595.Str)) is var _t2709 && Truthy(_t2709) ? _t2709 : ((V)("M0 0"))));
Call(set_2585, V.Undef, GetC(B_2582, "dzh", ref _ic[789]), ((V)("d")), (((V)(zh_2596.Str)) is var _t2710 && Truthy(_t2710) ? _t2710 : ((V)("M0 0"))));
A_2597 = InvokeC(GetC(SN_43, "h", ref _ic[790]), "frontArc", ref _ic[791], D_2583, ((V)(21D)), ((V)(40D)), ((V)(160D)));
if (GtN(GetC(A_2597, "length", ref _ic[792]), 1D)) {
V t2_2711 = default;
V yd_2712 = default;
V Q_2713 = default;
V fb_2714 = default;
V fa_2715 = default;
t2_2711 = Call(tw_2592, V.Undef, ((V)(42D)));
yd_2712 = Fn((V _arrowThis2723, int _argc2716, V f_2722, V _a2719, V _a2720, V _a2721, V[] _rest2717) => {
return InvokeC(B_2582, "yd", ref _ic[793], ((V)((ToNum(f_2722) - ToNum(t2_2711)))));
}, 1, "", true);
Q_2713 = Arr();
InvokeC(A_2597, "forEach", ref _ic[795], Fn((V _arrowThis2731, int _argc2724, V f_2730, V _a2727, V _a2728, V _a2729, V[] _rest2725) => {
return InvokeC(Q_2713, "push", ref _ic[794], Call(P_2588, V.Undef, f_2730, Call(yd_2712, V.Undef, f_2730), ((V)(1.035))));
}, 1, "", true));
fb_2714 = GetIdx(A_2597, (ToNum(GetC(A_2597, "length", ref _ic[796])) - 1D));
fa_2715 = GetIdx(A_2597, 0D);
{
V y_2732 = default;
y_2732 = Call(yd_2712, V.Undef, fb_2714);
while (true) {
if (!(GeN(y_2732, 13D))) break;
InvokeC(Q_2713, "push", ref _ic[797], Call(P_2588, V.Undef, fb_2714, y_2732, ((V)(1.035))));
y_2732 = ((V)((ToNum(y_2732) - 2.5)));
}
}
{
double i_2734 = 0;
i_2734 = (ToNum(GetC(A_2597, "length", ref _ic[798])) - 1D);
while (true) {
if (!((i_2734 >= 0D))) break;
InvokeC(Q_2713, "push", ref _ic[799], Call(P_2588, V.Undef, GetIdx(A_2597, i_2734), ((V)(12.4)), ((V)(1.035))));
i_2734 = (i_2734 - 4D);
}
}
InvokeC(Q_2713, "push", ref _ic[800], Call(P_2588, V.Undef, GetIdx(A_2597, 0D), ((V)(12.4)), ((V)(1.035))));
{
double y_2736 = 0;
y_2736 = 13D;
while (true) {
if (!(Le(((V)(y_2736)), Call(yd_2712, V.Undef, fa_2715)))) break;
InvokeC(Q_2713, "push", ref _ic[801], Call(P_2588, V.Undef, fa_2715, ((V)(y_2736)), ((V)(1.035))));
y_2736 = (y_2736 + 2.5);
}
}
Call(set_2585, V.Undef, GetC(B_2582, "cap", ref _ic[802]), ((V)("d")), Call(polyW_18, V.Undef, Q_2713));
Call(set_2585, V.Undef, GetC(B_2582, "cg", ref _ic[803]), ((V)("d")), Call(runs_21, V.Undef, InvokeC(A_2597, "map", ref _ic[804], Fn((V _arrowThis2745, int _argc2738, V f_2744, V _a2741, V _a2742, V _a2743, V[] _rest2739) => {
return Call(P_2588, V.Undef, f_2744, ((V)(17D)), ((V)(1.04)));
}, 1, "", true)), InvokeC(A_2597, "map", ref _ic[806], Fn((V _arrowThis2753, int _argc2746, V f_2752, V _a2749, V _a2750, V _a2751, V[] _rest2747) => {
return ((FdLibm.Cos(ToNum(Add(f_2752, GetC(D_2583, "yh", ref _ic[805])))) > 0.35) ? V.True : V.False);
}, 1, "", true))));
Call(set_2585, V.Undef, GetC(B_2582, "cg2", ref _ic[807]), ((V)("d")), Call(runs_21, V.Undef, InvokeC(A_2597, "map", ref _ic[809], Fn((V _arrowThis2761, int _argc2754, V f_2760, V _a2757, V _a2758, V _a2759, V[] _rest2755) => {
return Call(P_2588, V.Undef, f_2760, ((V)((22D + (ToNum(Add(Add(f_2760, GetC(D_2583, "yh", ref _ic[808])), ((V)(0.9)))) * 8D)))), ((V)(1.045)));
}, 1, "", true)), InvokeC(A_2597, "map", ref _ic[811], Fn((V _arrowThis2769, int _argc2762, V f_2768, V _a2765, V _a2766, V _a2767, V[] _rest2763) => {
return ((System.Math.Abs(ToNum(Add(Add(f_2768, GetC(D_2583, "yh", ref _ic[810])), ((V)(0.85))))) < 0.16) ? V.True : V.False);
}, 1, "", true))));
}
return default;
}, 2, "draw", false)).V);
tiltW_49 = Fn((V _arrowThis2780, int _argc2770, V D_2776, V al_2777, V yc_2778, V zc_2779, V[] _rest2771) => {
double ca_2781 = 0;
double sa_2782 = 0;
V HX_2783 = default;
V cyh_2784 = default;
V syh_2785 = default;
V R_2786 = default;
ca_2781 = FdLibm.Cos(ToNum(al_2777));
sa_2782 = FdLibm.Sin(ToNum(al_2777));
HX_2783 = GetC(D_2776, "HX", ref _ic[812]);
cyh_2784 = GetC(D_2776, "cyh", ref _ic[813]);
syh_2785 = GetC(D_2776, "syh", ref _ic[814]);
R_2786 = FnTup((V _arrowThis2796, int _argc2787, V x_2793, V y_2794, V z_2795, V _a2792, V[] _rest2788) => {
Tup cs_2797 = default;
double dx_2798 = 0;
double x1_2799 = 0;
double z1_2800 = 0;
double u_2801 = 0;
double w_2802 = 0;
cs_2797 = (Truthy(GetC(D_2776, "yawH", ref _ic[815])) ? Tup.Of(InvokeC(D_2776, "yawH", ref _ic[816], y_2794)) : new Tup(cyh_2784, syh_2785));
dx_2798 = (ToNum(x_2793) - ToNum(HX_2783));
x1_2799 = ((dx_2798 * ToNum(cs_2797.Get(0))) + (ToNum(z_2795) * ToNum(cs_2797.Get(1))));
z1_2800 = (((-dx_2798) * ToNum(cs_2797.Get(1))) + (ToNum(z_2795) * ToNum(cs_2797.Get(0))));
u_2801 = (ToNum(y_2794) - ToNum(yc_2778));
w_2802 = (z1_2800 - ToNum(zc_2779));
return new Tup(Add(HX_2783, ((V)(x1_2799))), Add(Add(yc_2778, ((V)((u_2801 * ca_2781)))), ((V)((w_2802 * sa_2782)))), ((V)(((ToNum(zc_2779) - (u_2801 * sa_2782)) + (w_2802 * ca_2781)))));
return default;
}, 3, "", true);
return NewObj(3).Put("P", Fn((V _arrowThis2812, int _argc2803, V x_2809, V y_2810, V z_2811, V _a2808, V[] _rest2804) => {
Tup r_2813 = default;
r_2813 = CallT(R_2786, V.Undef, x_2809, y_2810, z_2811);
return InvokeC(D_2776, "headT", ref _ic[817], r_2813.Get(0), r_2813.Get(1));
return default;
}, 3, "P", true)).Put("Z", Fn((V _arrowThis2823, int _argc2814, V x_2820, V y_2821, V z_2822, V _a2819, V[] _rest2815) => {
return CallT(R_2786, V.Undef, x_2820, y_2821, z_2822).Get(2);
}, 3, "Z", true)).Put("F", Fn((V _arrowThis2836, int _argc2824, V x_2830, V y_2831, V z_2832, V nx_2833, V[] _rest2825) => {
V ny_2834 = default;
V nz_2835 = default;
ny_2834 = (_argc2824 > 4 ? _rest2825[0] : V.Undef);
nz_2835 = (_argc2824 > 5 ? _rest2825[1] : V.Undef);
return ((V)((ToNum(CallT(R_2786, V.Undef, Add(x_2830, nx_2833), Add(y_2831, ny_2834), Add(z_2832, nz_2835)).Get(2)) - ToNum(CallT(R_2786, V.Undef, x_2830, y_2831, z_2832).Get(2)))));
}, 6, "F", true)).V;
return default;
}, 4, "", true);
Set(GetC(SN_43, "h", ref _ic[818]), "tiltW", tiltW_49);
Set(MODELS_42, "frankie", NewObj(2).Put("setup", Fn((V _self2837, int _argc2838, V S_2844, V _a2841, V _a2842, V _a2843, V[] _rest2839) => {
V sk_2845 = default;
double T_2846 = 0;
double b_2847 = 0;
V rr_2848 = default;
V O_2849 = default;
V OF_2850 = default;
V rings_2851 = default;
V ringsF_2852 = default;
V zF_2853 = default;
V sau_2854 = default;
V bi_2855 = default;
V zz_2856 = default;
V SG_2857 = default;
V topY_2858 = default;
V OFi_2859 = default;
V back_2860 = default;
V inB_2861 = default;
V sg_2862 = default;
V sp_2863 = default;
V sh_2864 = default;
V kc_2865 = default;
V ms_2866 = default;
V lip_2867 = default;
V shn_2868 = default;
if (_self2837.IsNullish) _self2837 = GlobalV;
{ V _t2869 = S_2844;
if (_t2869.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t2869));
{ V _t2870 = Get(_t2869, "sk");
sk_2845 = _t2870; } }
T_2846 = 11D;
b_2847 = 9.5;
rr_2848 = Fn((V _arrowThis2879, int _argc2871, V y0_2877, V n_2878, V _a2875, V _a2876, V[] _rest2872) => {
V Q_2880 = default;
Q_2880 = Arr();
{
double k_2881 = 0;
k_2881 = 0D;
while (true) {
if (!((k_2881 < 72D))) break;
double f_2883 = 0;
double c_2884 = 0;
double s_2885 = 0;
double ax_2886 = 0;
double ay_2887 = 0;
f_2883 = ((k_2881 / 72D) * TAU_9);
c_2884 = FdLibm.Cos(f_2883);
s_2885 = FdLibm.Sin(f_2883);
ax_2886 = 42D;
ay_2887 = ((88D - ToNum(y0_2877)) / 2D);
InvokeC(Q_2880, "push", ref _ic[819], Arr(((V)((50D + ((ax_2886 * Sign(c_2884)) * Pow(System.Math.Abs(c_2884), (2D / ToNum(n_2878))))))), ((V)(((ToNum(Add(((V)(88D)), y0_2877)) / 2D) + ((ay_2887 * Sign(s_2885)) * Pow(System.Math.Abs(s_2885), (2D / ToNum(n_2878)))))))));
k_2881++;
}
}
return Q_2880;
return default;
}, 2, "", true);
O_2849 = Call(rr_2848, V.Undef, ((V)(53D)), ((V)(2.8)));
OF_2850 = Call(rr_2848, V.Undef, ((V)(43D)), ((V)(2.8)));
rings_2851 = Call(pillowRings_40, V.Undef, O_2849, ((V)(T_2846)), ((V)(b_2847)), ((V)(5D)));
ringsF_2852 = Call(pillowRings_40, V.Undef, OF_2850, ((V)(T_2846)), ((V)(b_2847)), ((V)(5D)));
zF_2853 = Call(pillowZ_41, V.Undef, O_2849, ((V)(T_2846)), ((V)(b_2847)));
sau_2854 = GetIdx(InvokeC(S_2844, "hide", ref _ic[823], Fn((V _arrowThis2895, int _argc2888, V q_2894, V _a2891, V _a2892, V _a2893, V[] _rest2889) => {
return (GetC(q_2894, "inBody", ref _ic[820]) is var _t2896 && !Truthy(_t2896) ? _t2896 : InvokeC(NewRegExp(RX7, "^M14 41", ""), "test", ref _ic[822], InvokeC(S_2844, "d", ref _ic[821], q_2894)));
}, 1, "", true)), 0D);
bi_2855 = GetIdx(InvokeC(S_2844, "hide", ref _ic[827], Fn((V _arrowThis2904, int _argc2897, V q_2903, V _a2900, V _a2901, V _a2902, V[] _rest2898) => {
return (GetC(q_2903, "inBody", ref _ic[824]) is var _t2905 && !Truthy(_t2905) ? _t2905 : InvokeC(NewRegExp(RX8, "^M13 43", ""), "test", ref _ic[826], InvokeC(S_2844, "d", ref _ic[825], q_2903)));
}, 1, "", true)), 0D);
InvokeC(S_2844, "hide", ref _ic[832], Fn((V _arrowThis2913, int _argc2906, V q_2912, V _a2909, V _a2910, V _a2911, V[] _rest2907) => {
return (GetC(q_2912, "inBody", ref _ic[828]) is var _t2915 && !Truthy(_t2915) ? _t2915 : (InvokeC(NewRegExp(RX9, "^M9 50 Q9 31|^M14 43\\.6|^M16 46 L20|^M16 56", ""), "test", ref _ic[830], InvokeC(S_2844, "d", ref _ic[829], q_2912)) is var _t2914 && Truthy(_t2914) ? _t2914 : (SEqS(InvokeC(S_2844, "s", ref _ic[831], q_2912), "#e8402e") ? V.True : V.False)));
}, 1, "", true));
InvokeC(GetC(sk_2845, "e", ref _ic[834]), "setAttribute", ref _ic[835], ((V)("fill")), InvokeC(S_2844, "lgrad", ref _ic[833], ((V)("fkb")), Arr(Arr(((V)(0D)), ((V)("#c9782f"))), Arr(((V)(0.16)), ((V)("#d98f42"))), Arr(((V)(0.42)), ((V)("#eeb265"))), Arr(((V)(0.78)), ((V)("#f6cf92"))), Arr(((V)(1D)), ((V)("#eebd7c")))), NewObj(2).Put("x2", ((V)(0D))).Put("y2", ((V)(1D))).V));
zz_2856 = Fn((V _arrowThis2923, int _argc2916, V y_2922, V _a2919, V _a2920, V _a2921, V[] _rest2917) => {
return ((V)(H2924(((88D - ToNum(y_2922)) / 26D))));
}, 1, "", true);
SG_2857 = InvokeC(S_2844, "g", ref _ic[838], GetC(S_2844, "par", ref _ic[836]), GetC(sk_2845, "e", ref _ic[837]));
InvokeC(SG_2857, "appendChild", ref _ic[840], GetC(sk_2845, "e", ref _ic[839]));
topY_2858 = Fn((V _arrowThis2932, int _argc2925, V x_2931, V _a2928, V _a2929, V _a2930, V[] _rest2926) => {
V m_2933 = default;
m_2933 = ((V)(1000000000D));
{
double i_2934 = 0;
i_2934 = 0D;
while (true) {
if (!(Lt(((V)(i_2934)), GetC(O_2849, "length", ref _ic[841])))) break;
V a_2936 = default;
V c_2937 = default;
a_2936 = GetIdx(O_2849, i_2934);
c_2937 = GetIdx(O_2849, ((i_2934 + 1D) % ToNum(GetC(O_2849, "length", ref _ic[842]))));
if (((((ToNum(GetIdx(a_2936, 0D)) - ToNum(x_2931)) * (ToNum(GetIdx(c_2937, 0D)) - ToNum(x_2931))) <= 0D) && !SEq(GetIdx(a_2936, 0D), GetIdx(c_2937, 0D)))) {
V y_2938 = default;
y_2938 = Add(GetIdx(a_2936, 1D), ((V)((((ToNum(GetIdx(c_2937, 1D)) - ToNum(GetIdx(a_2936, 1D))) * (ToNum(x_2931) - ToNum(GetIdx(a_2936, 0D)))) / (ToNum(GetIdx(c_2937, 0D)) - ToNum(GetIdx(a_2936, 0D)))))));
if (Lt(y_2938, m_2933)) {
m_2933 = y_2938;
}
}
i_2934++;
}
}
return m_2933;
return default;
}, 1, "", true);
OFi_2859 = InvokeC(Call(offset_39, V.Undef, OF_2850, ((V)(1.5))), "map", ref _ic[843], FnTup((V _arrowThis2946, int _argc2939, V p_2945, V _a2942, V _a2943, V _a2944, V[] _rest2940) => {
return new Tup(GetIdx(p_2945, 0D), ((V)(Min(ToNum(GetIdx(p_2945, 1D)), 62D))));
}, 1, "", true));
back_2860 = Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", InvokeC(S_2844, "lgrad", ref _ic[844], ((V)("fkf")), Arr(Arr(((V)(0D)), ((V)("#bf6c28"))), Arr(((V)(0.3)), ((V)("#d48a3e"))), Arr(((V)(1D)), ((V)("#e9ae63")))), NewObj(2).Put("x2", ((V)(0D))).Put("y2", ((V)(1D))).V)).V, SG_2857, GetC(sk_2845, "e", ref _ic[845]));
inB_2861 = Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", InvokeC(S_2844, "rgrad", ref _ic[846], ((V)("fki")), Arr(Arr(((V)(0D)), ((V)("#fff8ea"))), Arr(((V)(0.6)), ((V)("#ffeccb"))), Arr(((V)(1D)), ((V)("#f2d29c")))), NewObj(1).Put("cy", ((V)("70%"))).V)).V, SG_2857, GetC(sk_2845, "e", ref _ic[847]));
sg_2862 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, SG_2857, GetC(sk_2845, "e", ref _ic[848]));
sp_2863 = Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", InvokeC(S_2844, "lgrad", ref _ic[849], ((V)("fks")), Arr(Arr(((V)(0D)), ((V)("#f08660"))), Arr(((V)(0.38)), ((V)("#d85434"))), Arr(((V)(0.78)), ((V)("#b23d26"))), Arr(((V)(1D)), ((V)("#8c2c1c")))), NewObj(2).Put("x2", ((V)(0D))).Put("y2", ((V)(1D))).V)).V, sg_2862);
sh_2864 = Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffd8c6"))).Put("stroke-width", ((V)(1.3))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.75))).V, sg_2862);
kc_2865 = Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#e8402e"))).Put("stroke-width", ((V)(2.1))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V, sg_2862);
ms_2866 = Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffd43b"))).Put("stroke-width", ((V)(1.8))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V, sg_2862);
lip_2867 = Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#fff3dc"))).Put("stroke-width", ((V)(1.7))).Put("opacity", ((V)(0.85))).Put("stroke-linecap", ((V)("round"))).V, SG_2857);
shn_2868 = Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#fff4dc"))).Put("stroke-width", ((V)(4D))).Put("opacity", ((V)(0.2))).Put("stroke-linecap", ((V)("round"))).V, SG_2857);
return NewObj(30).Put("O", O_2849).Put("OF", OF_2850).Put("OFi", OFi_2859).Put("topY", topY_2858).Put("T", ((V)(T_2846))).Put("b", ((V)(b_2847))).Put("rings", rings_2851).Put("ringsF", ringsF_2852).Put("zF", zF_2853).Put("zz", zz_2856).Put("SG", SG_2857).Put("back", back_2860).Put("inB", inB_2861).Put("sg", sg_2862).Put("sp", sp_2863).Put("sh", sh_2864).Put("kc", kc_2865).Put("ms", ms_2866).Put("lip", lip_2867).Put("shn", shn_2868).Put("z0", ((V)(4D))).Put("AL", ((V)(0.45))).Put("YC", ((V)(70D))).Put("slab", ((V)(1D))).Put("rx", ((V)(41D))).Put("ya", ((V)(50D))).Put("yb", ((V)(87D))).Put("rT", Fn((V _arrowThis2954, int _argc2947, V y_2953, V _a2950, V _a2951, V _a2952, V[] _rest2948) => {
return Call(halfW_38, V.Undef, O_2849, y_2953);
}, 1, "rT", true)).Put("zAt", Fn((V _arrowThis2963, int _argc2955, V x_2961, V y_2962, V _a2959, V _a2960, V[] _rest2956) => {
return Add(((V)((4D * H2964(ToNum(y_2962))))), Call(zF_2853, V.Undef, x_2961, y_2962));
}, 2, "zAt", true)).Put("zE", Fn((V _arrowThis2973, int _argc2965, V dx_2971, V dy_2972, V _a2969, V _a2970, V[] _rest2966) => {
return Add(Add(((V)((4D * H2964(ToNum(Add(GetC(S_2844, "HY", ref _ic[850]), dy_2972)))))), Call(zF_2853, V.Undef, Add(GetC(S_2844, "HX", ref _ic[851]), dx_2971), Add(GetC(S_2844, "HY", ref _ic[852]), dy_2972))), ((V)(0.3)));
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self2974, int _argc2975, V B_2981, V D_2982, V _a2979, V _a2980, V[] _rest2976) => {
V set_2983 = default;
double slip_2984 = 0;
V hug_2985 = default;
V z0_2986 = default;
V zc_2987 = default;
V W_2988 = default;
V P_2989 = default;
V zz_2990 = default;
V fr_2991 = default;
double s_2992 = 0;
V half_2993 = default;
double r_2994 = 0;
double yS_2995 = 0;
V sph_2996 = default;
V line_2997 = default;
V lp_2998 = default;
V sn_2999 = default;
V L_3000 = default;
if (_self2974.IsNullish) _self2974 = GlobalV;
{ V _t3001 = D_2982;
if (_t3001.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3001));
{ V _t3002 = Get(_t3001, "set");
set_2983 = _t3002; } }
slip_2984 = (ToNum(Call(clamp_12, V.Undef, InvokeC(D_2982, "bv", ref _ic[854], ((V)("slip"))), ((V)((-1.3))), ((V)(1.3)))) * 15D);
hug_2985 = Call(clamp_12, V.Undef, InvokeC(D_2982, "bv", ref _ic[856], ((V)("hug"))), ((V)((-1D))), ((V)(1.5)));
z0_2986 = Add(GetC(B_2981, "z0", ref _ic[857]), ((V)((ToNum(hug_2985) * 3D))));
zc_2987 = Add(z0_2986, GetC(B_2981, "T", ref _ic[858]));
W_2988 = Call(tiltW_49, V.Undef, D_2982, GetC(B_2981, "AL", ref _ic[859]), GetC(B_2981, "YC", ref _ic[860]), zc_2987);
P_2989 = GetC(W_2988, "P", ref _ic[861]);
zz_2990 = Fn((V _arrowThis3010, int _argc3003, V y_3009, V _a3006, V _a3007, V _a3008, V[] _rest3004) => {
return ((V)((ToNum(z0_2986) * ToNum(InvokeC(B_2981, "zz", ref _ic[862], y_3009)))));
}, 1, "", true);
fr_2991 = (GeN(GetC(D_2982, "front", ref _ic[863]), 0D) ? V.True : V.False);
s_2992 = (Truthy(fr_2991) ? 1D : (-1D));
half_2993 = Fn((V _arrowThis3019, int _argc3011, V sg_3017, V RG_3018, V _a3015, V _a3016, V[] _rest3012) => {
V o_3020 = default;
o_3020 = Arr();
InvokeC(RG_3018, "forEach", ref _ic[868], Fn((V _arrowThis3028, int _argc3021, V R_3027, V _a3024, V _a3025, V _a3026, V[] _rest3022) => {
return InvokeC(GetC(R_3027, "Q", ref _ic[866]), "forEach", ref _ic[867], Fn((V _arrowThis3036, int _argc3029, V p_3035, V _a3032, V _a3033, V _a3034, V[] _rest3030) => {
return InvokeC(o_3020, "push", ref _ic[865], Call(P_2989, V.Undef, GetIdx(p_3035, 0D), GetIdx(p_3035, 1D), ((V)((ToNum(sg_3017) * ToNum(Add(Call(zz_2990, V.Undef, GetIdx(p_3035, 1D)), GetC(R_3027, "z", ref _ic[864]))))))));
}, 1, "", true));
}, 1, "", true));
return InvokeC(D_2982, "hull", ref _ic[869], o_3020);
return default;
}, 2, "", true);
Set(B_2981, "d", Call(half_2993, V.Undef, ((V)(1D)), (Truthy(fr_2991) ? GetC(B_2981, "rings", ref _ic[870]) : GetC(B_2981, "ringsF", ref _ic[871]))));
Call(set_2983, V.Undef, GetC(B_2981, "back", ref _ic[872]), ((V)("d")), Call(half_2993, V.Undef, ((V)((-1D))), (Truthy(fr_2991) ? GetC(B_2981, "ringsF", ref _ic[873]) : GetC(B_2981, "rings", ref _ic[874]))));
Call(set_2983, V.Undef, GetC(B_2981, "inB", ref _ic[875]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(B_2981, "OFi", ref _ic[876]), "map", ref _ic[877], Fn((V _arrowThis3044, int _argc3037, V p_3043, V _a3040, V _a3041, V _a3042, V[] _rest3038) => {
return Call(P_2989, V.Undef, GetIdx(p_3043, 0D), GetIdx(p_3043, 1D), ((V)(((-s_2992) * (ToNum(Call(zz_2990, V.Undef, GetIdx(p_3043, 1D))) - 0.2)))));
}, 1, "", true))));
r_2994 = (8.4 - (Max(0D, (-ToNum(hug_2985))) * 0.8));
yS_2995 = (52.5 - (Max(0D, (-ToNum(hug_2985))) * 1.5));
sph_2996 = Fn((V _arrowThis3052, int _argc3045, V c_3051, V _a3048, V _a3049, V _a3050, V[] _rest3046) => {
V o_3053 = default;
o_3053 = Arr();
{
double i_3054 = 0;
i_3054 = 0D;
while (true) {
if (!((i_3054 <= 6D))) break;
double th_3056 = 0;
double cr_3057 = 0;
th_3056 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_3054) / 6D));
cr_3057 = FdLibm.Cos(th_3056);
{
double k_3058 = 0;
k_3058 = 0D;
while (true) {
if (!((k_3058 < 12D))) break;
double f_3060 = 0;
f_3060 = ((k_3058 / 12D) * TAU_9);
InvokeC(o_3053, "push", ref _ic[878], Call(P_2989, V.Undef, Add(GetIdx(c_3051, 0D), ((V)(((r_2994 * cr_3057) * FdLibm.Sin(f_3060))))), Add(GetIdx(c_3051, 1D), ((V)((r_2994 * FdLibm.Sin(th_3056))))), Add(GetIdx(c_3051, 2D), ((V)(((r_2994 * cr_3057) * FdLibm.Cos(f_3060)))))));
k_3058++;
}
}
i_3054++;
}
}
return o_3053;
return default;
}, 1, "", true);
Call(set_2983, V.Undef, GetC(B_2981, "sp", ref _ic[879]), ((V)("d")), InvokeC(D_2982, "hull", ref _ic[881], InvokeC(Call(sph_2996, V.Undef, Arr(((V)((12D + slip_2984))), ((V)(yS_2995)), ((V)(0D)))), "concat", ref _ic[880], Call(sph_2996, V.Undef, Arr(((V)((88D + slip_2984))), ((V)(yS_2995)), ((V)(0D)))))));
line_2997 = Fn((V _arrowThis3071, int _argc3061, V fn_3067, V x0_3068, V x1_3069, V st_3070, V[] _rest3062) => {
V Q_3072 = default;
V ok_3073 = default;
Q_3072 = Arr();
ok_3073 = Arr();
{
V x_3074 = default;
x_3074 = x0_3068;
while (true) {
if (!(Le(x_3074, x1_3069))) break;
V ph_3076 = default;
double ny_3077 = 0;
double nz_3078 = 0;
ph_3076 = Call(fn_3067, V.Undef, x_3074);
ny_3077 = (-FdLibm.Cos(ToNum(ph_3076)));
nz_3078 = FdLibm.Sin(ToNum(ph_3076));
InvokeC(Q_3072, "push", ref _ic[882], Call(P_2989, V.Undef, Add(x_3074, ((V)(slip_2984))), ((V)((yS_2995 + ((r_2994 * ny_3077) * 1.03)))), ((V)(((r_2994 * nz_3078) * 1.03)))));
InvokeC(ok_3073, "push", ref _ic[883], (GtN(Invoke(W_2988, "F", Add(x_3074, ((V)(slip_2984))), ((V)((yS_2995 + (r_2994 * ny_3077)))), ((V)((r_2994 * nz_3078))), ((V)(((ny_3077 * 0D) + 0D))), ((V)(ny_3077)), ((V)(nz_3078))), 0.02) ? V.True : V.False));
x_3074 = Add(x_3074, st_3070);
}
}
return Call(runs_21, V.Undef, Q_3072, ok_3073);
return default;
}, 4, "", true);
Call(set_2983, V.Undef, GetC(B_2981, "kc", ref _ic[884]), ((V)("d")), (Call(line_2997, V.Undef, Fn((V _arrowThis3086, int _argc3079, V x_3085, V _a3082, V _a3083, V _a3084, V[] _rest3080) => {
return ((V)((0.32 + (0.24 * FdLibm.Sin(((ToNum(x_3085) - 15D) * 0.9))))));
}, 1, "", true), ((V)(15D)), ((V)(85D)), ((V)(0.9))) is var _t3087 && Truthy(_t3087) ? _t3087 : ((V)("M0 0"))));
Call(set_2983, V.Undef, GetC(B_2981, "ms", ref _ic[885]), ((V)("d")), (Call(line_2997, V.Undef, Fn((V _arrowThis3095, int _argc3088, V x_3094, V _a3091, V _a3092, V _a3093, V[] _rest3089) => {
double u_3096 = 0;
double tri_3097 = 0;
u_3096 = ((ToNum(x_3094) - 16D) / 4D);
tri_3097 = ((System.Math.Abs(((((u_3096 % 2D) + 2D) % 2D) - 1D)) * 2D) - 1D);
return ((V)(((-0.2) + (0.3 * tri_3097))));
return default;
}, 1, "", true), ((V)(16D)), ((V)(84D)), ((V)(1D))) is var _t3098 && Truthy(_t3098) ? _t3098 : ((V)("M0 0"))));
Call(set_2983, V.Undef, GetC(B_2981, "sh", ref _ic[886]), ((V)("d")), (Call(line_2997, V.Undef, Fn((V _arrowThis3105, int _argc3099, V _a3101, V _a3102, V _a3103, V _a3104, V[] _rest3100) => {
return ((V)(0.95));
}, 0, "", true), ((V)(18D)), ((V)(82D)), ((V)(4D))) is var _t3106 && Truthy(_t3106) ? _t3106 : ((V)("M0 0"))));
lp_2998 = Arr();
sn_2999 = Arr();
{
double x_3107 = 0;
x_3107 = 12D;
while (true) {
if (!((x_3107 <= 88D))) break;
V ty_3109 = default;
ty_3109 = InvokeC(B_2981, "topY", ref _ic[887], ((V)(x_3107)));
if (GtN(ty_3109, 72D)) {
goto _cont3108;
}
InvokeC(lp_2998, "push", ref _ic[888], Call(P_2989, V.Undef, ((V)(x_3107)), Add(ty_3109, ((V)(0.5))), ((V)((s_2992 * ToNum(Add(Call(zz_2990, V.Undef, Add(ty_3109, ((V)(0.5)))), ((V)(0.7)))))))));
if (((x_3107 >= 24D) && (x_3107 <= 76D))) {
InvokeC(sn_2999, "push", ref _ic[890], Call(P_2989, V.Undef, ((V)(x_3107)), Add(ty_3109, ((V)(5.2))), ((V)((s_2992 * ToNum(Add(Call(zz_2990, V.Undef, Add(ty_3109, ((V)(5.2)))), ((V)((ToNum(GetC(B_2981, "T", ref _ic[889])) * 0.9))))))))));
}
_cont3108: ;
x_3107 = (x_3107 + 2D);
}
}
Call(set_2983, V.Undef, GetC(B_2981, "lip", ref _ic[891]), ((V)("d")), Call(runs_21, V.Undef, lp_2998, InvokeC(lp_2998, "map", ref _ic[892], Fn((V _arrowThis3116, int _argc3110, V _a3112, V _a3113, V _a3114, V _a3115, V[] _rest3111) => {
return (true ? V.True : V.False);
}, 0, "", true))));
Call(set_2983, V.Undef, GetC(B_2981, "shn", ref _ic[893]), ((V)("d")), Call(runs_21, V.Undef, sn_2999, InvokeC(sn_2999, "map", ref _ic[894], Fn((V _arrowThis3123, int _argc3117, V _a3119, V _a3120, V _a3121, V _a3122, V[] _rest3118) => {
return (true ? V.True : V.False);
}, 0, "", true))));
L_3000 = InvokeC(Arr(NewObj(3).Put("id", ((V)("b"))).Put("e", GetC(B_2981, "back", ref _ic[897])).Put("z", InvokeC(W_2988, "Z", ref _ic[898], ((V)(50D)), ((V)(68D)), ((V)(((-ToNum(z0_2986)) - 6D))))).V, NewObj(3).Put("id", ((V)("i"))).Put("e", GetC(B_2981, "inB", ref _ic[899])).Put("z", Add(InvokeC(W_2988, "Z", ref _ic[900], ((V)(50D)), ((V)(68D)), ((V)(((-s_2992) * ToNum(z0_2986))))), ((V)((s_2992 * 0.01))))).V, NewObj(3).Put("id", ((V)("s"))).Put("e", GetC(B_2981, "sg", ref _ic[901])).Put("z", InvokeC(W_2988, "Z", ref _ic[902], ((V)((50D + slip_2984))), ((V)(yS_2995)), ((V)(0D)))).V, NewObj(3).Put("id", ((V)("f"))).Put("e", GetC(GetC(GetC(B_2981, "S", ref _ic[903]), "sk", ref _ic[904]), "e", ref _ic[905])).Put("z", InvokeC(W_2988, "Z", ref _ic[906], ((V)(50D)), ((V)(68D)), Add(z0_2986, ((V)(6D))))).V, NewObj(3).Put("id", ((V)("l"))).Put("e", GetC(B_2981, "lip", ref _ic[907])).Put("z", Add(InvokeC(W_2988, "Z", ref _ic[908], ((V)(50D)), ((V)(68D)), ((V)((s_2992 * ToNum(Add(z0_2986, ((V)(6D)))))))), ((V)(0.01)))).V, NewObj(3).Put("id", ((V)("h"))).Put("e", GetC(B_2981, "shn", ref _ic[909])).Put("z", Add(InvokeC(W_2988, "Z", ref _ic[910], ((V)(50D)), ((V)(68D)), ((V)((s_2992 * ToNum(Add(z0_2986, ((V)(6D)))))))), ((V)(0.02)))).V), "sort", ref _ic[911], Fn((V _arrowThis3132, int _argc3124, V a_3130, V b_3131, V _a3128, V _a3129, V[] _rest3125) => {
return ((V)((ToNum(GetC(a_3130, "z", ref _ic[895])) - ToNum(GetC(b_3131, "z", ref _ic[896])))));
}, 2, "", true));
InvokeC(SN_43, "order", ref _ic[913], GetC(B_2981, "SG", ref _ic[912]), L_3000);
return default;
}, 2, "draw", false)).V);
Set(MODELS_42, "peppi", NewObj(2).Put("setup", Fn((V _self3133, int _argc3134, V S_3140, V _a3137, V _a3138, V _a3139, V[] _rest3135) => {
V sk_3141 = default;
V O_3142 = default;
double T_3143 = 0;
double b_3144 = 0;
V rings_3145 = default;
V cheese_3146 = default;
V cr_3147 = default;
V CR_3148 = default;
V face_3149 = default;
V dec_3150 = default;
V DC_3151 = default;
V spots_3152 = default;
V strings_3153 = default;
V crust_3154 = default;
V @char_3155 = default;
V cl_3156 = default;
if (_self3133.IsNullish) _self3133 = GlobalV;
{ V _t3157 = S_3140;
if (_t3157.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3157));
{ V _t3158 = Get(_t3157, "sk");
sk_3141 = _t3158; } }
O_3142 = InvokeC(S_3140, "outline", ref _ic[914], sk_3141, ((V)(56D)));
T_3143 = 2.3;
b_3144 = 1.4;
rings_3145 = Call(pillowRings_40, V.Undef, O_3142, ((V)(T_3143)), ((V)(b_3144)), ((V)(2D)));
cheese_3146 = InvokeC(S_3140, "f", ref _ic[915], sk_3141);
cr_3147 = GetIdx(InvokeC(S_3140, "hide", ref _ic[919], Fn((V _arrowThis3166, int _argc3159, V q_3165, V _a3162, V _a3163, V _a3164, V[] _rest3160) => {
return (GetC(q_3165, "inBody", ref _ic[916]) is var _t3167 && !Truthy(_t3167) ? _t3167 : InvokeC(NewRegExp(RX10, "^M6\\.5 75\\.5", ""), "test", ref _ic[918], InvokeC(S_3140, "d", ref _ic[917], q_3165)));
}, 1, "", true)), 0D);
CR_3148 = (Truthy(cr_3147) ? InvokeC(S_3140, "f", ref _ic[920], cr_3147) : ((V)("#eaa95c")));
InvokeC(S_3140, "hide", ref _ic[924], Fn((V _arrowThis3175, int _argc3168, V q_3174, V _a3171, V _a3172, V _a3173, V[] _rest3169) => {
return (GetC(q_3174, "inBody", ref _ic[921]) is var _t3176 && !Truthy(_t3176) ? _t3176 : InvokeC(NewRegExp(RX11, "^M18 80\\.5", ""), "test", ref _ic[923], InvokeC(S_3140, "d", ref _ic[922], q_3174)));
}, 1, "", true));
InvokeC(GetC(sk_3141, "e", ref _ic[926]), "setAttribute", ref _ic[927], ((V)("fill")), InvokeC(S_3140, "rgrad", ref _ic[925], ((V)("pzd")), Arr(Arr(((V)(0D)), ((V)("#ffe9bf"))), Arr(((V)(0.6)), ((V)("#f0c886"))), Arr(((V)(1D)), ((V)("#c99450"))))));
face_3149 = InvokeC(S_3140, "path", ref _ic[928], NewObj(1).Put("fill", cheese_3146).V);
dec_3150 = InvokeC(S_3140, "g", ref _ic[929]);
DC_3151 = InvokeC(S_3140, "decals", ref _ic[932], Fn((V _arrowThis3184, int _argc3177, V q_3183, V _a3180, V _a3181, V _a3182, V[] _rest3178) => {
return (GetC(q_3183, "inBody", ref _ic[930]) is var _t3185 && !Truthy(_t3185) ? _t3185 : InvokeC(S_3140, "dk", ref _ic[931], q_3183, ((V)("tp"))));
}, 1, "", true), dec_3150);
spots_3152 = InvokeC(S_3140, "path", ref _ic[933], NewObj(2).Put("fill", ((V)("#c98a44"))).Put("opacity", ((V)(0.4))).V);
strings_3153 = InvokeC(S_3140, "path", ref _ic[934], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffd45c"))).Put("stroke-width", ((V)(1.6))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.95))).V);
crust_3154 = InvokeC(S_3140, "path", ref _ic[935], NewObj(1).Put("fill", CR_3148).V);
@char_3155 = InvokeC(S_3140, "path", ref _ic[936], NewObj(2).Put("fill", ((V)("#a8642a"))).Put("opacity", ((V)(0.4))).V);
cl_3156 = InvokeC(S_3140, "path", ref _ic[937], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffeccc"))).Put("stroke-width", ((V)(1.3))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.8))).V);
return NewObj(21).Put("O", O_3142).Put("T", ((V)(T_3143))).Put("b", ((V)(b_3144))).Put("rings", rings_3145).Put("face", face_3149).Put("dec", dec_3150).Put("DC", DC_3151).Put("spots", spots_3152).Put("strings", strings_3153).Put("crust", crust_3154).Put("char", @char_3155).Put("cl", cl_3156).Put("slab", ((V)(1D))).Put("rx", ((V)(41D))).Put("ya", ((V)(20D))).Put("yb", ((V)(78D))).Put("rT", Fn((V _arrowThis3193, int _argc3186, V y_3192, V _a3189, V _a3190, V _a3191, V[] _rest3187) => {
return Call(halfW_38, V.Undef, O_3142, y_3192);
}, 1, "rT", true)).Put("zAt", Fn((V _arrowThis3202, int _argc3194, V x_3200, V y_3201, V _a3198, V _a3199, V[] _rest3195) => {
return ((V)((Truthy(Call(inside_35, V.Undef, O_3142, x_3200, y_3201)) ? T_3143 : 0D)));
}, 2, "zAt", true)).Put("zE", Fn((V _arrowThis3209, int _argc3203, V _a3205, V _a3206, V _a3207, V _a3208, V[] _rest3204) => {
return ((V)((T_3143 + 0.25)));
}, 0, "zE", true)).Put("cheese", cheese_3146).Put("back", InvokeC(S_3140, "rgrad", ref _ic[938], ((V)("pzb")), Arr(Arr(((V)(0D)), ((V)("#fff2d2"))), Arr(((V)(0.6)), ((V)("#f2d39a"))), Arr(((V)(1D)), ((V)("#d6a660")))))).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self3210, int _argc3211, V B_3217, V D_3218, V _a3215, V _a3216, V[] _rest3212) => {
V P3_3219 = default;
V set_3220 = default;
V T_3221 = default;
V pull_3222 = default;
double flop_3223 = 0;
V W_3224 = default;
V all_3225 = default;
V fr_3226 = default;
double s_3227 = 0;
V cir_3228 = default;
V C_3229 = default;
V R_3230 = default;
V lp_3231 = default;
JsStrBuf sd_3232 = null;
if (_self3210.IsNullish) _self3210 = GlobalV;
{ V _t3233 = D_3218;
if (_t3233.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3233));
{ V _t3234 = Get(_t3233, "P3");
P3_3219 = _t3234; }
{ V _t3235 = Get(_t3233, "set");
set_3220 = _t3235; } }
T_3221 = GetC(B_3217, "T", ref _ic[939]);
pull_3222 = Call(clamp_12, V.Undef, InvokeC(D_3218, "bv", ref _ic[941], ((V)("pull"))), ((V)(0D)), ((V)(1.2)));
flop_3223 = (ToNum(Call(clamp_12, V.Undef, InvokeC(D_3218, "bv", ref _ic[943], ((V)("flop"))), ((V)((-1D))), ((V)(1D)))) * 10D);
W_3224 = Fn((V _arrowThis3245, int _argc3236, V x_3242, V y_3243, V z_3244, V _a3241, V[] _rest3237) => {
double u_3246 = 0;
u_3246 = H385(((46D - ToNum(y_3243)) / 36D), 0D, 1D);
return Call(P3_3219, V.Undef, x_3242, Add(y_3243, ((V)((((System.Math.Abs(flop_3223) * u_3246) * u_3246) * 0.35)))), Add(z_3244, ((V)(((flop_3223 * u_3246) * u_3246)))));
return default;
}, 3, "", true);
all_3225 = Arr();
InvokeC(GetC(B_3217, "rings", ref _ic[950]), "forEach", ref _ic[951], Fn((V _arrowThis3254, int _argc3247, V R_3253, V _a3250, V _a3251, V _a3252, V[] _rest3248) => {
return InvokeC(GetC(R_3253, "Q", ref _ic[948]), "forEach", ref _ic[949], Fn((V _arrowThis3262, int _argc3255, V p_3261, V _a3258, V _a3259, V _a3260, V[] _rest3256) => {
InvokeC(all_3225, "push", ref _ic[945], Call(W_3224, V.Undef, GetIdx(p_3261, 0D), GetIdx(p_3261, 1D), GetC(R_3253, "z", ref _ic[944])));
InvokeC(all_3225, "push", ref _ic[947], Call(W_3224, V.Undef, GetIdx(p_3261, 0D), GetIdx(p_3261, 1D), ((V)((-ToNum(GetC(R_3253, "z", ref _ic[946])))))));
return default;
}, 1, "", true));
}, 1, "", true));
Set(B_3217, "d", InvokeC(D_3218, "hull", ref _ic[952], all_3225));
fr_3226 = (GeN(GetC(D_3218, "front", ref _ic[953]), 0D) ? V.True : V.False);
s_3227 = (Truthy(fr_3226) ? 1D : (-1D));
Call(set_3220, V.Undef, GetC(B_3217, "face", ref _ic[954]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(GetIdx(GetC(B_3217, "rings", ref _ic[955]), (ToNum(GetC(GetC(B_3217, "rings", ref _ic[956]), "length", ref _ic[957])) - 1D)), "Q", ref _ic[958]), "map", ref _ic[959], Fn((V _arrowThis3270, int _argc3263, V p_3269, V _a3266, V _a3267, V _a3268, V[] _rest3264) => {
return Call(W_3224, V.Undef, GetIdx(p_3269, 0D), GetIdx(p_3269, 1D), ((V)((s_3227 * ToNum(T_3221)))));
}, 1, "", true))));
Call(set_3220, V.Undef, GetC(B_3217, "face", ref _ic[960]), ((V)("fill")), (Truthy(fr_3226) ? GetC(B_3217, "cheese", ref _ic[961]) : GetC(B_3217, "back", ref _ic[962])));
InvokeC(GetC(B_3217, "dec", ref _ic[963]), "setAttribute", ref _ic[964], ((V)("opacity")), ((V)((Truthy(fr_3226) ? 1D : 0D))));
Call(set_3220, V.Undef, GetC(B_3217, "spots", ref _ic[965]), ((V)("opacity")), ((V)((Truthy(fr_3226) ? 0D : 0.4))));
cir_3228 = Fn((V _arrowThis3282, int _argc3271, V x_3277, V y_3278, V r_3279, V z_3280, V[] _rest3272) => {
V n_3281 = default;
n_3281 = (_argc3271 > 4 ? _rest3272[0] : V.Undef);
return Call(polyW_18, V.Undef, Array_from(NewObj(1).Put("length", (n_3281 is var _t3283 && Truthy(_t3283) ? _t3283 : ((V)(14D)))).V, Fn((V _arrowThis3292, int _argc3284, V __3290, V k_3291, V _a3288, V _a3289, V[] _rest3285) => {
return Call(W_3224, V.Undef, Add(x_3277, ((V)((ToNum(r_3279) * FdLibm.Cos(((ToNum(k_3291) / ToNum((n_3281 is var _t3293 && Truthy(_t3293) ? _t3293 : ((V)(14D))))) * TAU_9)))))), Add(y_3278, ((V)((ToNum(r_3279) * FdLibm.Sin(((ToNum(k_3291) / ToNum((n_3281 is var _t3294 && Truthy(_t3294) ? _t3294 : ((V)(14D))))) * TAU_9)))))), z_3280);
}, 2, "", true)));
}, 5, "", true);
if (Truthy(fr_3226)) {
InvokeC(GetC(B_3217, "DC", ref _ic[967]), "forEach", ref _ic[968], Fn((V _arrowThis3303, int _argc3295, V o_3301, V i_3302, V _a3299, V _a3300, V[] _rest3296) => {
return Call(set_3220, V.Undef, GetC(o_3301, "e", ref _ic[966]), ((V)("d")), Call(decD_26, V.Undef, o_3301, Fn((V _arrowThis3312, int _argc3304, V x_3310, V y_3311, V _a3308, V _a3309, V[] _rest3305) => {
return Call(W_3224, V.Undef, x_3310, y_3311, Add(Add(T_3221, ((V)(0.15))), ((V)((ToNum(i_3302) * 0.004)))));
}, 2, "", true)));
}, 2, "", true));
} else {
Call(set_3220, V.Undef, GetC(B_3217, "spots", ref _ic[969]), ((V)("d")), InvokeC(InvokeC(Arr(Arr(((V)(44D)), ((V)(40D)), ((V)(1.4))), Arr(((V)(58D)), ((V)(46D)), ((V)(1.3))), Arr(((V)(50D)), ((V)(58D)), ((V)(1.5))), Arr(((V)(40D)), ((V)(62D)), ((V)(1.1))), Arr(((V)(62D)), ((V)(64D)), ((V)(1.2))), Arr(((V)(30D)), ((V)(66D)), ((V)(1D))), Arr(((V)(70D)), ((V)(60D)), ((V)(1.3)))), "map", ref _ic[970], Fn((V _arrowThis3326, int _argc3313, V _a3315, V _a3316, V _a3317, V _a3318, V[] _rest3314) => {
V x_3321 = default;
V y_3323 = default;
V r_3325 = default;
{ V _t3319 = ListOf(_a3315);
{ V _t3320 = GetIdx(_t3319, 0D);
x_3321 = _t3320; }
{ V _t3322 = GetIdx(_t3319, 1D);
y_3323 = _t3322; }
{ V _t3324 = GetIdx(_t3319, 2D);
r_3325 = _t3324; }
}
return Call(cir_3228, V.Undef, x_3321, y_3323, r_3325, ((V)(((-ToNum(T_3221)) - 0.15))), ((V)(8D)));
}, 1, "", true)), "join", ref _ic[971], ((V)(""))));
}
C_3229 = Arr();
R_3230 = Arr();
{
double i_3327 = 0;
i_3327 = 0D;
while (true) {
if (!((i_3327 <= 10D))) break;
double t_3329 = 0;
double u_3330 = 0;
double x_3331 = 0;
double y_3332 = 0;
t_3329 = (i_3327 / 10D);
u_3330 = (1D - t_3329);
x_3331 = ((((u_3330 * u_3330) * 7.5) + (((2D * u_3330) * t_3329) * 50D)) + ((t_3329 * t_3329) * 92.5));
y_3332 = (((((u_3330 * u_3330) * 80D) + (((2D * u_3330) * t_3329) * 91.5)) + ((t_3329 * t_3329) * 80D)) + (ToNum(pull_3222) * 6D));
InvokeC(C_3229, "push", ref _ic[972], Arr(((V)(x_3331)), ((V)(y_3332)), ((V)(0D))));
InvokeC(R_3230, "push", ref _ic[973], ((V)((4.6 - (0.9 * Pow((System.Math.Abs((t_3329 - 0.5)) * 2D), 3D))))));
i_3327++;
}
}
Call(set_3220, V.Undef, GetC(B_3217, "crust", ref _ic[974]), ((V)("d")), Call(tubeD_45, V.Undef, D_3218, C_3229, R_3230));
lp_3231 = InvokeC(InvokeC(C_3229, "slice", ref _ic[975], ((V)(1D)), ((V)((-1D)))), "map", ref _ic[976], Fn((V _arrowThis3341, int _argc3333, V c_3339, V i_3340, V _a3337, V _a3338, V[] _rest3334) => {
return Call(P3_3219, V.Undef, GetIdx(c_3339, 0D), ((V)((ToNum(GetIdx(c_3339, 1D)) - (ToNum(GetK(R_3230, Add(i_3340, ((V)(1D))))) * 0.72)))), ((V)(((s_3227 * ToNum(GetK(R_3230, Add(i_3340, ((V)(1D)))))) * 0.55))));
}, 2, "", true));
Call(set_3220, V.Undef, GetC(B_3217, "cl", ref _ic[977]), ((V)("d")), Call(runs_21, V.Undef, lp_3231, InvokeC(lp_3231, "map", ref _ic[978], Fn((V _arrowThis3348, int _argc3342, V _a3344, V _a3345, V _a3346, V _a3347, V[] _rest3343) => {
return (true ? V.True : V.False);
}, 0, "", true))));
Call(set_3220, V.Undef, GetC(B_3217, "char", ref _ic[979]), ((V)("d")), InvokeC(InvokeC(Arr(Arr(((V)(1.6)), ((V)((-0.1))), ((V)(1.1))), Arr(((V)(3.2)), ((V)(0.25)), ((V)(0.8))), Arr(((V)(4.6)), ((V)((-0.2))), ((V)(1.2))), Arr(((V)(6.3)), ((V)(0.15)), ((V)(0.9))), Arr(((V)(7.7)), ((V)((-0.15))), ((V)(1D))), Arr(((V)(8.9)), ((V)(0.3)), ((V)(0.7)))), "map", ref _ic[982], Fn((V _arrowThis3362, int _argc3349, V _a3351, V _a3352, V _a3353, V _a3354, V[] _rest3350) => {
double a_3363 = 0;
double f_3364 = 0;
Tup c_3365 = default;
V rr_3366 = default;
V i_3357 = default;
V dy_3359 = default;
V r_3361 = default;
{ V _t3355 = ListOf(_a3351);
{ V _t3356 = GetIdx(_t3355, 0D);
i_3357 = _t3356; }
{ V _t3358 = GetIdx(_t3355, 1D);
dy_3359 = _t3358; }
{ V _t3360 = GetIdx(_t3355, 2D);
r_3361 = _t3360; }
}
a_3363 = System.Math.Floor(ToNum(i_3357));
f_3364 = (ToNum(i_3357) - a_3363);
c_3365 = new Tup(Add(GetIdx(GetIdx(C_3229, a_3363), 0D), ((V)(((ToNum(GetIdx(GetIdx(C_3229, (a_3363 + 1D)), 0D)) - ToNum(GetIdx(GetIdx(C_3229, a_3363), 0D))) * f_3364)))), Add(GetIdx(GetIdx(C_3229, a_3363), 1D), ((V)(((ToNum(GetIdx(GetIdx(C_3229, (a_3363 + 1D)), 1D)) - ToNum(GetIdx(GetIdx(C_3229, a_3363), 1D))) * f_3364)))));
rr_3366 = GetIdx(R_3230, a_3363);
return Call(ellD_20, V.Undef, Call(P3_3219, V.Undef, c_3365.Get(0), Add(c_3365.Get(1), ((V)((ToNum(dy_3359) * ToNum(rr_3366))))), ((V)(((s_3227 * ToNum(rr_3366)) * 0.82)))), ((V)((ToNum(r_3361) * ToNum(GetC(D_3218, "kS", ref _ic[980]))))), ((V)(((ToNum(r_3361) * 0.65) * ToNum(GetC(D_3218, "kS", ref _ic[981]))))), ((V)(0D)));
return default;
}, 1, "", true)), "join", ref _ic[983], ((V)(""))));
sd_3232 = new JsStrBuf("");
if (GtN(pull_3222, 0.02)) {
InvokeC(Arr(((V)(20D)), ((V)(33D)), ((V)(47D)), ((V)(61D)), ((V)(75D))), "forEach", ref _ic[985], Fn((V _arrowThis3375, int _argc3367, V x_3373, V i_3374, V _a3371, V _a3372, V[] _rest3368) => {
double yb_3376 = 0;
V a_3377 = default;
V b_3378 = default;
V m_3379 = default;
yb_3376 = (74D + ((1D - Pow(((ToNum(x_3373) - 50D) / 42D), 2D)) * 5D));
a_3377 = Call(W_3224, V.Undef, x_3373, ((V)((yb_3376 - 1D))), ((V)((s_3227 * ToNum(Add(T_3221, ((V)(0.3))))))));
b_3378 = Call(P3_3219, V.Undef, Add(x_3373, ((V)((FdLibm.Sin((ToNum(i_3374) * 2.1)) * 1.2)))), ((V)(((yb_3376 + 2D) + (ToNum(pull_3222) * 6D)))), ((V)((s_3227 * 1D))));
m_3379 = Call(P3_3219, V.Undef, Add(x_3373, ((V)(((FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_3218, "ts", ref _ic[984])) * 6D))), i_3374))) * 0.8) * ToNum(pull_3222))))), ((V)(((yb_3376 + 1D) + (ToNum(pull_3222) * 3D)))), ((V)((s_3227 * ToNum(Add(T_3221, ((V)(0.5))))))));
sd_3232.S("M").V(Call(pt_15, V.Undef, a_3377)).S("Q").V(Call(pt_15, V.Undef, m_3379)).S(" ").V(Call(pt_15, V.Undef, b_3378));
return default;
}, 2, "", true));
}
Call(set_3220, V.Undef, GetC(B_3217, "strings", ref _ic[986]), ((V)("d")), (((V)(sd_3232.Str)) is var _t3380 && Truthy(_t3380) ? _t3380 : ((V)("M0 0"))));
Call(set_3220, V.Undef, GetC(B_3217, "strings", ref _ic[987]), ((V)("stroke-width")), ((V)(H98((0.6 + (ToNum(pull_3222) * 1.2))))));
return default;
}, 2, "draw", false)).V);
Set(MODELS_42, "sunny", NewObj(2).Put("setup", Fn((V _self3381, int _argc3382, V S_3388, V _a3385, V _a3386, V _a3387, V[] _rest3383) => {
V sk_3389 = default;
V O_3390 = default;
V rT_3391 = default;
double YK_3392 = 0;
V crack_3393 = default;
V spk_3394 = default;
V open_3395 = default;
V yolk_3396 = default;
V capE_3397 = default;
V capL_3398 = default;
V SP_3399 = default;
V OS_3400 = default;
V roll_3401 = default;
if (_self3381.IsNullish) _self3381 = GlobalV;
{ V _t3402 = S_3388;
if (_t3402.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3402));
{ V _t3403 = Get(_t3402, "sk");
sk_3389 = _t3403; } }
O_3390 = InvokeC(S_3388, "outline", ref _ic[988], sk_3389, ((V)(72D)));
rT_3391 = Fn((V _arrowThis3411, int _argc3404, V y_3410, V _a3407, V _a3408, V _a3409, V[] _rest3405) => {
return Call(halfW_38, V.Undef, O_3390, Call(clamp_12, V.Undef, y_3410, ((V)(12.2)), ((V)(91.8))));
}, 1, "", true);
YK_3392 = 31.8;
InvokeC(S_3388, "hide", ref _ic[992], Fn((V _arrowThis3419, int _argc3412, V q_3418, V _a3415, V _a3416, V _a3417, V[] _rest3413) => {
return (GetC(q_3418, "inBody", ref _ic[989]) is var _t3420 && !Truthy(_t3420) ? _t3420 : ((SEqS(InvokeC(S_3388, "s", ref _ic[990], q_3418), "#c9a87c") || SEqS(InvokeC(S_3388, "f", ref _ic[991], q_3418), "#d8c09c")) ? V.True : V.False));
}, 1, "", true));
crack_3393 = InvokeC(S_3388, "path", ref _ic[993], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#c9a87c"))).Put("stroke-width", ((V)(0.9))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).V);
spk_3394 = InvokeC(S_3388, "path", ref _ic[994], NewObj(2).Put("fill", ((V)("#d8c09c"))).Put("opacity", ((V)(0.55))).V);
open_3395 = InvokeC(S_3388, "path", ref _ic[995], NewObj(1).Put("fill", ((V)("#fffdf6"))).V);
yolk_3396 = InvokeC(S_3388, "path", ref _ic[997], NewObj(1).Put("fill", InvokeC(S_3388, "rgrad", ref _ic[996], ((V)("sny")), Arr(Arr(((V)(0D)), ((V)("#fff3a8"))), Arr(((V)(0.6)), ((V)("#ffc42c"))), Arr(((V)(1D)), ((V)("#ef9410")))), NewObj(3).Put("cx", ((V)("42%"))).Put("cy", ((V)("35%"))).Put("r", ((V)("70%"))).V)).V);
capE_3397 = Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", InvokeC(S_3388, "f", ref _ic[998], sk_3389)).V, GetC(S_3388, "gB", ref _ic[999]));
capL_3398 = Call(el_14, V.Undef, ((V)("path")), NewObj(3).Put("fill", ((V)("none"))).Put("stroke", ((V)("#c9a87c"))).Put("stroke-width", ((V)(0.8))).V, GetC(S_3388, "gB", ref _ic[1000]));
SP_3399 = InvokeC(Array_from(NewObj(1).Put("length", ((V)(18D))).V, FnTup((V _arrowThis3441, int _argc3433, V __3439, V i_3440, V _a3437, V _a3438, V[] _rest3434) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_3440) * 3.7))))) * TAU_9))), ((V)((16D + (ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_3440) * 5.9))))) * 72D)))));
}, 2, "", true)), "filter", ref _ic[1001], Fn((V _arrowThis3432, int _argc3421, V _a3423, V _a3424, V _a3425, V _a3426, V[] _rest3422) => {
V f_3429 = default;
V y_3431 = default;
{ V _t3427 = ListOf(_a3423);
{ V _t3428 = GetIdx(_t3427, 0D);
f_3429 = _t3428; }
{ V _t3430 = GetIdx(_t3427, 1D);
y_3431 = _t3430; }
}
return (!((((System.Math.Abs(FdLibm.Atan2(FdLibm.Sin(ToNum(f_3429)), FdLibm.Cos(ToNum(f_3429)))) < 0.55) && GtN(y_3431, 50D)) && LtN(y_3431, 72D))) ? V.True : V.False);
}, 1, "", true));
OS_3400 = InvokeC(O_3390, "filter", ref _ic[1002], Fn((V _arrowThis3450, int _argc3442, V p_3448, V i_3449, V _a3446, V _a3447, V[] _rest3443) => {
return (((ToNum(i_3449) % 2D) == 0D) ? V.True : V.False);
}, 2, "", true));
roll_3401 = Fn((V _arrowThis3461, int _argc3451, V a_3457, V P_3458, V G_3459, V sy_3460, V[] _rest3452) => {
double c_3462 = 0;
double s_3463 = 0;
V lf_3464 = default;
V px_3465 = default;
V cx_3466 = default;
double cy_3467 = 0;
double my_3468 = 0;
c_3462 = FdLibm.Cos(ToNum(a_3457));
s_3463 = FdLibm.Sin(ToNum(a_3457));
lf_3464 = (((V)(ToNum(GetC(P_3458, "lift", ref _ic[1003])))) is var _t3469 && Truthy(_t3469) ? _t3469 : ((V)(0D)));
px_3465 = (((V)(ToNum(GetC(P_3458, "x", ref _ic[1004])))) is var _t3470 && Truthy(_t3470) ? _t3470 : ((V)(0D)));
cx_3466 = Add(((V)(50D)), px_3465);
cy_3467 = ((ToNum(G_3459) - ToNum(lf_3464)) - ((ToNum(G_3459) - 56D) * ToNum(sy_3460)));
my_3468 = (-1000000000D);
InvokeC(OS_3400, "forEach", ref _ic[1005], Fn((V _arrowThis3478, int _argc3471, V p_3477, V _a3474, V _a3475, V _a3476, V[] _rest3472) => {
V gx_3479 = default;
double gy_3480 = 0;
double y_3481 = 0;
gx_3479 = Add(GetIdx(p_3477, 0D), px_3465);
gy_3480 = ((ToNum(G_3459) - ToNum(lf_3464)) - ((ToNum(G_3459) - ToNum(GetIdx(p_3477, 1D))) * ToNum(sy_3460)));
y_3481 = ((cy_3467 + ((ToNum(gx_3479) - ToNum(cx_3466)) * s_3463)) + ((gy_3480 - cy_3467) * c_3462));
if ((y_3481 > my_3468)) {
my_3468 = y_3481;
}
return default;
}, 1, "", true));
return NewObj(5).Put("c", ((V)(c_3462))).Put("s", ((V)(s_3463))).Put("cx", cx_3466).Put("cy", ((V)(cy_3467))).Put("up", ((V)((my_3468 - (ToNum(G_3459) - ToNum(lf_3464)))))).V;
return default;
}, 4, "", true);
return NewObj(15).Put("O", O_3390).Put("rT", rT_3391).Put("YK", ((V)(YK_3392))).Put("crack", crack_3393).Put("spk", spk_3394).Put("open", open_3395).Put("yolk", yolk_3396).Put("capE", capE_3397).Put("capL", capL_3398).Put("SP", SP_3399).Put("roll", roll_3401).Put("rx", ((V)(30D))).Put("ya", ((V)(30D))).Put("yb", ((V)(88D))).Put("zE", Fn((V _arrowThis3490, int _argc3482, V dx_3488, V dy_3489, V _a3486, V _a3487, V[] _rest3483) => {
V r_3491 = default;
r_3491 = Call(rT_3391, V.Undef, Add(GetC(S_3388, "HY", ref _ic[1006]), dy_3489));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_3491) * ToNum(r_3491)) - (ToNum(dx_3488) * ToNum(dx_3488))))) + 0.3)));
return default;
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self3492, int _argc3493, V B_3499, V D_3500, V _a3497, V _a3498, V[] _rest3494) => {
V P3_3501 = default;
V set_3502 = default;
V rT_3503 = default;
V YK_3504 = default;
V cap_3505 = default;
V wob_3506 = default;
V ring_3507 = default;
V y0_3508 = default;
V hp_3509 = default;
V rk_3510 = default;
V CA_3511 = default;
V cq_3512 = default;
double EL_3513 = 0;
V PE_3514 = default;
double yr_3515 = 0;
double yk_3516 = 0;
double lift_3517 = 0;
double tip_3518 = 0;
double ct_3519 = 0;
double st_3520 = 0;
Tup pv_3521 = default;
V cp_3522 = default;
V cl_3523 = default;
if (_self3492.IsNullish) _self3492 = GlobalV;
{ V _t3524 = D_3500;
if (_t3524.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3524));
{ V _t3525 = Get(_t3524, "P3");
P3_3501 = _t3525; }
{ V _t3526 = Get(_t3524, "set");
set_3502 = _t3526; } }
rT_3503 = GetC(B_3499, "rT", ref _ic[1007]);
YK_3504 = GetC(B_3499, "YK", ref _ic[1008]);
cap_3505 = Call(clamp_12, V.Undef, InvokeC(D_3500, "bv", ref _ic[1010], ((V)("cap"))), ((V)(0D)), ((V)(1.2)));
wob_3506 = Call(clamp_12, V.Undef, InvokeC(D_3500, "bv", ref _ic[1012], ((V)("wob"))), ((V)(0D)), ((V)(1.6)));
ring_3507 = Fn((V _arrowThis3536, int _argc3527, V r_3533, V y_3534, V n_3535, V _a3532, V[] _rest3528) => {
return Array_from(NewObj(1).Put("length", n_3535).V, Fn((V _arrowThis3545, int _argc3537, V __3543, V k_3544, V _a3541, V _a3542, V[] _rest3538) => {
double f_3546 = 0;
f_3546 = ((ToNum(k_3544) / ToNum(n_3535)) * TAU_9);
return Call(P3_3501, V.Undef, ((V)((50D + (ToNum(r_3533) * FdLibm.Sin(f_3546))))), y_3534, ((V)((ToNum(r_3533) * FdLibm.Cos(f_3546)))));
return default;
}, 2, "", true));
}, 3, "", true);
y0_3508 = (GtN(cap_3505, 0.02) ? YK_3504 : ((V)(12.2)));
hp_3509 = Arr();
{
double i_3547 = 0;
i_3547 = 0D;
while (true) {
if (!((i_3547 <= 18D))) break;
V y_3549 = default;
y_3549 = Add(y0_3508, ((V)((((91.8 - ToNum(y0_3508)) * i_3547) / 18D))));
InvokeSpread(hp_3509, "push", new ArrBuilder().Spread(Call(ring_3507, V.Undef, Call(rT_3503, V.Undef, y_3549), y_3549, ((V)(24D)))).V);
i_3547++;
}
}
Set(B_3499, "d", InvokeC(D_3500, "hull", ref _ic[1013], hp_3509));
Call(set_3502, V.Undef, GetC(B_3499, "spk", ref _ic[1014]), ((V)("d")), (InvokeC(InvokeC(InvokeC(GetC(B_3499, "SP", ref _ic[1016]), "filter", ref _ic[1017], Fn((V _arrowThis3573, int _argc3562, V _a3564, V _a3565, V _a3566, V _a3567, V[] _rest3563) => {
V f_3570 = default;
V y_3572 = default;
{ V _t3568 = ListOf(_a3564);
{ V _t3569 = GetIdx(_t3568, 0D);
f_3570 = _t3569; }
{ V _t3571 = GetIdx(_t3568, 1D);
y_3572 = _t3571; }
}
return ((Gt(y_3572, Add(y0_3508, ((V)(1D)))) && GtN(Invoke(D_3500, "facing", ((V)((50D + (ToNum(Call(rT_3503, V.Undef, y_3572)) * FdLibm.Sin(ToNum(f_3570)))))), y_3572, ((V)((ToNum(Call(rT_3503, V.Undef, y_3572)) * FdLibm.Cos(ToNum(f_3570))))), ((V)(FdLibm.Sin(ToNum(f_3570)))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(f_3570))))), 0.05)) ? V.True : V.False);
}, 1, "", true)), "map", ref _ic[1018], Fn((V _arrowThis3561, int _argc3550, V _a3552, V _a3553, V _a3554, V _a3555, V[] _rest3551) => {
V f_3558 = default;
V y_3560 = default;
{ V _t3556 = ListOf(_a3552);
{ V _t3557 = GetIdx(_t3556, 0D);
f_3558 = _t3557; }
{ V _t3559 = GetIdx(_t3556, 1D);
y_3560 = _t3559; }
}
return Call(circD_19, V.Undef, Call(P3_3501, V.Undef, ((V)((50D + (ToNum(Add(Call(rT_3503, V.Undef, y_3560), ((V)(0.1)))) * FdLibm.Sin(ToNum(f_3558)))))), y_3560, ((V)((ToNum(Add(Call(rT_3503, V.Undef, y_3560), ((V)(0.1)))) * FdLibm.Cos(ToNum(f_3558)))))), ((V)((0.75 * ToNum(GetC(D_3500, "kS", ref _ic[1015]))))));
}, 1, "", true)), "join", ref _ic[1019], ((V)(""))) is var _t3574 && Truthy(_t3574) ? _t3574 : ((V)("M0 0"))));
rk_3510 = Call(rT_3503, V.Undef, YK_3504);
CA_3511 = InvokeC(GetC(SN_43, "h", ref _ic[1020]), "frontArc", ref _ic[1021], D_3500, rk_3510, YK_3504, ((V)(72D)));
cq_3512 = InvokeC(CA_3511, "map", ref _ic[1022], Fn((V _arrowThis3583, int _argc3575, V f_3581, V i_3582, V _a3579, V _a3580, V[] _rest3576) => {
return Call(P3_3501, V.Undef, ((V)((50D + (ToNum(Add(rk_3510, ((V)(0.1)))) * FdLibm.Sin(ToNum(f_3581)))))), Add(YK_3504, ((V)((NumTruthy((ToNum(i_3582) % 2D)) ? (-1.6) : 1.4)))), ((V)((ToNum(Add(rk_3510, ((V)(0.1)))) * FdLibm.Cos(ToNum(f_3581))))));
}, 2, "", true));
if (LeN(cap_3505, 0.02)) {
Call(set_3502, V.Undef, GetC(B_3499, "crack", ref _ic[1023]), ((V)("d")), (Call(runs_21, V.Undef, cq_3512, InvokeC(cq_3512, "map", ref _ic[1024], Fn((V _arrowThis3590, int _argc3584, V _a3586, V _a3587, V _a3588, V _a3589, V[] _rest3585) => {
return (true ? V.True : V.False);
}, 0, "", true))) is var _t3591 && Truthy(_t3591) ? _t3591 : ((V)("M0 0"))));
InvokeC(Arr(((V)("open")), ((V)("yolk")), ((V)("capE")), ((V)("capL"))), "forEach", ref _ic[1025], Fn((V _arrowThis3599, int _argc3592, V k_3598, V _a3595, V _a3596, V _a3597, V[] _rest3593) => {
return Call(set_3502, V.Undef, GetK(B_3499, k_3598), ((V)("d")), ((V)("M0 0")));
}, 1, "", true));
return default;
}
Call(set_3502, V.Undef, GetC(B_3499, "crack", ref _ic[1026]), ((V)("d")), ((V)("M0 0")));
EL_3513 = 0.22;
PE_3514 = FnTup((V _arrowThis3609, int _argc3600, V x_3606, V y_3607, V z_3608, V _a3605, V[] _rest3601) => {
Tup p_3610 = default;
p_3610 = CallT(P3_3501, V.Undef, x_3606, y_3607, z_3608);
return new Tup(p_3610.Get(0), Add(p_3610.Get(1), ((V)((EL_3513 * (ToNum(InvokeC(D_3500, "Z3", ref _ic[1027], x_3606, y_3607, z_3608)) - ToNum(rk_3510)))))));
return default;
}, 3, "", true);
Call(set_3502, V.Undef, GetC(B_3499, "open", ref _ic[1028]), ((V)("d")), Call(polyW_18, V.Undef, Array_from(NewObj(1).Put("length", ((V)(36D))).V, FnTup((V _arrowThis3619, int _argc3611, V __3617, V k_3618, V _a3615, V _a3616, V[] _rest3612) => {
double f_3620 = 0;
f_3620 = ((ToNum(k_3618) / 36D) * TAU_9);
return CallT(PE_3514, V.Undef, ((V)((50D + (ToNum(rk_3510) * FdLibm.Sin(f_3620))))), YK_3504, ((V)((ToNum(rk_3510) * FdLibm.Cos(f_3620)))));
return default;
}, 2, "", true))));
yr_3515 = ((ToNum(rk_3510) * 0.62) * (1D + ((ToNum(wob_3506) * 0.06) * FdLibm.Sin((ToNum(GetC(D_3500, "ts", ref _ic[1029])) * 15D)))));
yk_3516 = ((ToNum(YK_3504) - 1.2) - ((ToNum(wob_3506) * 0.6) * FdLibm.Sin((ToNum(GetC(D_3500, "ts", ref _ic[1030])) * 17D))));
Call(set_3502, V.Undef, GetC(B_3499, "yolk", ref _ic[1031]), ((V)("d")), Call(polyW_18, V.Undef, Array_from(NewObj(1).Put("length", ((V)(30D))).V, FnTup((V _arrowThis3629, int _argc3621, V __3627, V k_3628, V _a3625, V _a3626, V[] _rest3622) => {
double f_3630 = 0;
f_3630 = ((ToNum(k_3628) / 30D) * TAU_9);
return CallT(PE_3514, V.Undef, ((V)((50D + (yr_3515 * FdLibm.Sin(f_3630))))), ((V)(yk_3516)), ((V)((yr_3515 * FdLibm.Cos(f_3630)))));
return default;
}, 2, "", true))));
lift_3517 = (ToNum(cap_3505) * 11D);
tip_3518 = (((ToNum(cap_3505) * 58D) * System.Math.PI) / 180D);
ct_3519 = FdLibm.Cos(tip_3518);
st_3520 = FdLibm.Sin(tip_3518);
pv_3521 = new Tup(((V)(50D)), YK_3504, ((V)((-ToNum(rk_3510)))));
cp_3522 = Arr();
{
double i_3631 = 0;
i_3631 = 0D;
while (true) {
if (!((i_3631 <= 8D))) break;
double y_3633 = 0;
V r_3634 = default;
y_3633 = (12.2 + (((ToNum(YK_3504) - 12.2) * i_3631) / 8D));
r_3634 = Call(rT_3503, V.Undef, ((V)(y_3633)));
{
double k_3635 = 0;
k_3635 = 0D;
while (true) {
if (!((k_3635 < 20D))) break;
double f_3637 = 0;
double x_3638 = 0;
double z_3639 = 0;
double vy_3640 = 0;
double vz_3641 = 0;
f_3637 = ((k_3635 / 20D) * TAU_9);
x_3638 = (50D + (ToNum(r_3634) * FdLibm.Sin(f_3637)));
z_3639 = (ToNum(r_3634) * FdLibm.Cos(f_3637));
vy_3640 = (y_3633 - ToNum(pv_3521.Get(1)));
vz_3641 = (z_3639 - ToNum(pv_3521.Get(2)));
InvokeC(cp_3522, "push", ref _ic[1032], Call(P3_3501, V.Undef, ((V)(x_3638)), ((V)(((ToNum(Add(pv_3521.Get(1), ((V)((vy_3640 * ct_3519))))) - (vz_3641 * st_3520)) - lift_3517))), Add(Add(pv_3521.Get(2), ((V)((vy_3640 * st_3520)))), ((V)((vz_3641 * ct_3519))))));
k_3635++;
}
}
i_3631++;
}
}
Call(set_3502, V.Undef, GetC(B_3499, "capE", ref _ic[1033]), ((V)("d")), InvokeC(D_3500, "hull", ref _ic[1034], cp_3522));
cl_3523 = Arr();
{
double k_3642 = 0;
k_3642 = 0D;
while (true) {
if (!((k_3642 <= 24D))) break;
double f_3644 = 0;
double x_3645 = 0;
double z_3646 = 0;
double vz_3647 = 0;
f_3644 = (((-System.Math.PI) / 2D) + ((System.Math.PI * k_3642) / 24D));
x_3645 = (50D + (ToNum(rk_3510) * FdLibm.Sin(f_3644)));
z_3646 = (ToNum(rk_3510) * FdLibm.Cos(f_3644));
vz_3647 = (z_3646 - ToNum(pv_3521.Get(2)));
InvokeC(cl_3523, "push", ref _ic[1035], Call(P3_3501, V.Undef, ((V)(x_3645)), ((V)(((ToNum(pv_3521.Get(1)) - (vz_3647 * st_3520)) - lift_3517))), Add(pv_3521.Get(2), ((V)((vz_3647 * ct_3519))))));
k_3642++;
}
}
Call(set_3502, V.Undef, GetC(B_3499, "capL", ref _ic[1036]), ((V)("d")), Call(runs_21, V.Undef, cl_3523, InvokeC(cl_3523, "map", ref _ic[1037], Fn((V _arrowThis3654, int _argc3648, V _a3650, V _a3651, V _a3652, V _a3653, V[] _rest3649) => {
return (true ? V.True : V.False);
}, 0, "", true))));
return default;
}, 2, "draw", false)).V);
Set(MODELS_42, "khinki", NewObj(2).Put("setup", Fn((V _self3655, int _argc3656, V S_3662, V _a3659, V _a3660, V _a3661, V[] _rest3657) => {
V sk_3663 = default;
V O_3664 = default;
V rT_3665 = default;
V KN_3666 = default;
V kn_3667 = default;
V KF_3668 = default;
double Y0_3669 = 0;
double Y1_3670 = 0;
V tw_3671 = default;
V xw_3672 = default;
V dep_3673 = default;
V PG_3674 = default;
V LN_3675 = default;
V knob_3676 = default;
V KG_3677 = default;
V KL_3678 = default;
V pep_3679 = default;
V cone_3680 = default;
V kp_3681 = default;
V PE_3682 = default;
double LC_3683 = 0;
V limb_3684 = default;
if (_self3655.IsNullish) _self3655 = GlobalV;
{ V _t3685 = S_3662;
if (_t3685.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3685));
{ V _t3686 = Get(_t3685, "sk");
sk_3663 = _t3686; } }
O_3664 = InvokeC(S_3662, "outline", ref _ic[1038], sk_3663, ((V)(80D)));
rT_3665 = Fn((V _arrowThis3694, int _argc3687, V y_3693, V _a3690, V _a3691, V _a3692, V[] _rest3688) => {
return Call(halfW_38, V.Undef, O_3664, Call(clamp_12, V.Undef, y_3693, ((V)(27.6)), ((V)(90.2))));
}, 1, "", true);
KN_3666 = Fn((V _arrowThis3702, int _argc3695, V y_3701, V _a3698, V _a3699, V _a3700, V[] _rest3696) => {
return ((V)((GeN(y_3701, 20.5) ? (6.9 - ((28.5 - ToNum(y_3701)) * 0.16)) : (5.62 * System.Math.Sqrt(Max(0D, (1D - Pow(((20.5 - ToNum(y_3701)) / 3.6), 2D))))))));
}, 1, "", true);
kn_3667 = GetIdx(InvokeC(S_3662, "hide", ref _ic[1042], Fn((V _arrowThis3710, int _argc3703, V q_3709, V _a3706, V _a3707, V _a3708, V[] _rest3704) => {
return (GetC(q_3709, "inBody", ref _ic[1039]) is var _t3711 && !Truthy(_t3711) ? _t3711 : InvokeC(NewRegExp(RX12, "^url\\(#k", ""), "test", ref _ic[1041], InvokeC(S_3662, "f", ref _ic[1040], q_3709)));
}, 1, "", true)), 0D);
KF_3668 = (Truthy(kn_3667) ? InvokeC(S_3662, "f", ref _ic[1043], kn_3667) : ((V)("#e3c895")));
InvokeC(S_3662, "hide", ref _ic[1046], Fn((V _arrowThis3719, int _argc3712, V q_3718, V _a3715, V _a3716, V _a3717, V[] _rest3713) => {
return (GetC(q_3718, "inBody", ref _ic[1044]) is var _t3720 && !Truthy(_t3720) ? _t3720 : InvokeC(S_3662, "dk", ref _ic[1045], q_3718));
}, 1, "", true));
Y0_3669 = 28.2;
Y1_3670 = 90D;
tw_3671 = Fn((V _arrowThis3728, int _argc3721, V y_3727, V _a3724, V _a3725, V _a3726, V[] _rest3722) => {
return ((V)((0.55 * Pow((1D - H385(((ToNum(y_3727) - Y0_3669) / 30.8), 0D, 1D)), 2D))));
}, 1, "", true);
xw_3672 = Fn((V _arrowThis3736, int _argc3729, V y_3735, V _a3732, V _a3733, V _a3734, V[] _rest3730) => {
return ((V)(Pow((1D - H385(((ToNum(y_3735) - Y0_3669) / 44D), 0D, 1D)), 2D)));
}, 1, "", true);
dep_3673 = Fn((V _arrowThis3744, int _argc3737, V y_3743, V _a3740, V _a3741, V _a3742, V[] _rest3738) => {
return ((V)((LeN(y_3743, 59D) ? (0.8 + (3D * Pow((1D - H385(((ToNum(y_3743) - Y0_3669) / 30.8), 0D, 1D)), 0.8))) : (LeN(y_3743, 81D) ? (0.8 + (0.55 * FdLibm.Sin(((((ToNum(y_3743) - 59D) / 22D) * System.Math.PI) / 2D)))) : (0.4 + (0.95 * FdLibm.Cos(((H385(((ToNum(y_3743) - 81D) / 9D), 0D, 1D) * System.Math.PI) / 2D))))))));
}, 1, "", true);
PG_3674 = InvokeC(S_3662, "g", ref _ic[1047]);
LN_3675 = InvokeC(S_3662, "g", ref _ic[1048]);
knob_3676 = InvokeC(S_3662, "path", ref _ic[1049], NewObj(1).Put("fill", KF_3668).V);
KG_3677 = InvokeC(S_3662, "g", ref _ic[1050]);
KL_3678 = InvokeC(S_3662, "g", ref _ic[1051]);
pep_3679 = InvokeC(S_3662, "path", ref _ic[1052], NewObj(1).Put("fill", ((V)("#3e3028"))).V);
cone_3680 = Call(longSet_32, V.Undef, S_3662, NewObj(13).Put("N", ((V)(18D))).Put("ph", ((V)(((-TAU_9) / 36D)))).Put("rT", rT_3665).Put("y0", ((V)(Y0_3669))).Put("y1", ((V)(Y1_3670))).Put("NY", ((V)(24D))).Put("SY", Arr(((V)(28.2)), ((V)(36D)), ((V)(45D)), ((V)(56D)), ((V)(68D)), ((V)(79D)), ((V)(89.6)))).Put("tw", tw_3671).Put("dep", dep_3673).Put("cols", Arr(((V)("#b08c56")), ((V)("#ead6ac")), ((V)("#fdf3dc")))).Put("lc", ((V)("#a68552"))).Put("lw", ((V)(0.6))).Put("LS", Arr(Arr(((V)(0D)), ((V)(0.8))), Arr(((V)(0.45)), ((V)(0.55))), Arr(((V)(0.8)), ((V)(0.34))), Arr(((V)(1D)), ((V)(0.2))))).V, PG_3674, LN_3675);
kp_3681 = Call(pleatSet_29, V.Undef, NewObj(11).Put("N", ((V)(7D))).Put("rT", KN_3666).Put("y0", ((V)(18.2))).Put("yG", ((V)(28.8))).Put("yR", ((V)(28.8))).Put("ph", ((V)(0.3))).Put("tw", Fn((V _arrowThis3752, int _argc3745, V u_3751, V _a3748, V _a3749, V _a3750, V[] _rest3746) => {
return ((V)((1.25 * (1D - ToNum(u_3751)))));
}, 1, "tw", true)).Put("dep", Fn((V _arrowThis3759, int _argc3753, V _a3755, V _a3756, V _a3757, V _a3758, V[] _rest3754) => {
return ((V)(1D));
}, 0, "dep", true)).Put("cols", Arr(((V)("#a8844e")), ((V)("#e2c896")), ((V)("#fff6e2")))).Put("lc", ((V)("#9c7a48"))).Put("lw", ((V)(0.55))).V, KG_3677, KL_3678);
PE_3682 = InvokeC(Array_from(NewObj(1).Put("length", ((V)(26D))).V, FnTup((V _arrowThis3789, int _argc3781, V __3787, V i_3788, V _a3785, V _a3786, V[] _rest3782) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_3788) * 4.1))))) * TAU_9))), ((V)((31D + (ToNum(Call(rnd_22, V.Undef, ((V)((ToNum(i_3788) * 2.3))))) * 22D)))));
}, 2, "", true)), "concat", ref _ic[1055], InvokeC(InvokeC(Array_from(NewObj(1).Put("length", ((V)(30D))).V, FnTup((V _arrowThis3780, int _argc3772, V __3778, V i_3779, V _a3776, V _a3777, V[] _rest3773) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_3779) * 3.7) + 9D))))) * TAU_9))), ((V)((58D + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_3779) * 1.9) + 4D))))) * 29D)))));
}, 2, "", true)), "filter", ref _ic[1053], Fn((V _arrowThis3771, int _argc3760, V _a3762, V _a3763, V _a3764, V _a3765, V[] _rest3761) => {
V f_3768 = default;
V y_3770 = default;
{ V _t3766 = ListOf(_a3762);
{ V _t3767 = GetIdx(_t3766, 0D);
f_3768 = _t3767; }
{ V _t3769 = GetIdx(_t3766, 1D);
y_3770 = _t3769; }
}
return (!((LtN(y_3770, 84D) && (System.Math.Abs(FdLibm.Atan2(FdLibm.Sin(ToNum(f_3768)), FdLibm.Cos(ToNum(f_3768)))) < 0.75))) ? V.True : V.False);
}, 1, "", true)), "slice", ref _ic[1054], ((V)(0D)), ((V)(14D))));
LC_3683 = 0D;
limb_3684 = Fn((V _arrowThis3803, int _argc3790, V q_3796, V kind_3797, V c_3798, V ax_3799, V[] _rest3791) => {
V ar_3804 = default;
double N_3805 = 0;
double H_3806 = 0;
double ph_3807 = 0;
double th0_3808 = 0;
double th1_3809 = 0;
double NS_3810 = 0;
double BE_3811 = 0;
V S3_3812 = default;
V P2_3813 = default;
V NV_3814 = default;
V BR_3815 = default;
V TH_3816 = default;
JsStrBuf dL_3817 = null;
JsStrBuf dD_3818 = null;
JsStrBuf dG_3819 = null;
V E_3800 = default;
V R_3801 = default;
V glob_3802 = default;
E_3800 = (_argc3790 > 4 ? _rest3791[0] : V.Undef);
R_3801 = (_argc3790 > 5 ? _rest3791[1] : V.Undef);
glob_3802 = (_argc3790 > 6 ? _rest3791[2] : V.Undef);
ar_3804 = (SEqS(kind_3797, "arm") ? V.True : V.False);
if (!(Truthy(GetC(q_3796, "dec", ref _ic[1056])))) {
V u_3820 = default;
V gr_3821 = default;
V fd_3822 = default;
u_3820 = ((V)(JsStrBuf.Begin().S("kl").N(LC_3683++).V(GetC(S_3662, "u", ref _ic[1057])).End()));
gr_3821 = Fn((V _arrowThis3832, int _argc3823, V n_3829, V col_3830, V st_3831, V _a3828, V[] _rest3824) => {
V g_3833 = default;
g_3833 = Call(el_14, V.Undef, ((V)("linearGradient")), NewObj(6).Put("id", Add(n_3829, u_3820)).Put("gradientUnits", ((V)("userSpaceOnUse"))).Put("x1", ((V)(0D))).Put("y1", ((V)(0D))).Put("x2", ((V)(0D))).Put("y2", ((V)(1D))).V, GetC(S_3662, "df", ref _ic[1058]));
InvokeC(st_3831, "forEach", ref _ic[1059], Fn((V _arrowThis3845, int _argc3834, V _a3836, V _a3837, V _a3838, V _a3839, V[] _rest3835) => {
V o_3842 = default;
V op_3844 = default;
{ V _t3840 = ListOf(_a3836);
{ V _t3841 = GetIdx(_t3840, 0D);
o_3842 = _t3841; }
{ V _t3843 = GetIdx(_t3840, 1D);
op_3844 = _t3843; }
}
return Call(el_14, V.Undef, ((V)("stop")), NewObj(3).Put("offset", o_3842).Put("stop-color", col_3830).Put("stop-opacity", op_3844).V, g_3833);
}, 1, "", true));
return g_3833;
return default;
}, 3, "", true);
fd_3822 = (Truthy(ar_3804) ? Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(0.45)), ((V)(0.85))), Arr(((V)(0.92)), ((V)(0D)))) : Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(1D)), ((V)(1D)))));
Set(q_3796, "dGr", Arr(Call(gr_3821, V.Undef, ((V)("d")), ((V)("#8a6436")), fd_3822), Call(gr_3821, V.Undef, ((V)("l")), ((V)("#fffaf0")), fd_3822), Call(gr_3821, V.Undef, ((V)("g")), ((V)("#a68552")), fd_3822)));
Set(q_3796, "dec", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, GetC(GetC(q_3796, "e", ref _ic[1060]), "parentNode", ref _ic[1061]), GetC(GetC(q_3796, "e", ref _ic[1062]), "nextSibling", ref _ic[1063])));
Set(q_3796, "dD", Call(el_14, V.Undef, ((V)("path")), NewObj(2).Put("fill", ((V)(JsStrBuf.Begin().S("url(#d").V(u_3820).S(")").End()))).Put("opacity", ((V)(0.2))).V, GetC(q_3796, "dec", ref _ic[1064])));
Set(q_3796, "dL", Call(el_14, V.Undef, ((V)("path")), NewObj(2).Put("fill", ((V)(JsStrBuf.Begin().S("url(#l").V(u_3820).S(")").End()))).Put("opacity", ((V)(0.45))).V, GetC(q_3796, "dec", ref _ic[1065])));
Set(q_3796, "dG", Call(el_14, V.Undef, ((V)("path")), NewObj(6).Put("fill", ((V)("none"))).Put("stroke", ((V)(JsStrBuf.Begin().S("url(#g").V(u_3820).S(")").End()))).Put("stroke-width", ((V)(0.42))).Put("stroke-linecap", ((V)("round"))).Put("stroke-linejoin", ((V)("round"))).Put("opacity", ((V)(0.7))).V, GetC(q_3796, "dec", ref _ic[1066])));
}
N_3805 = (Truthy(ar_3804) ? 8D : 10D);
H_3806 = (System.Math.PI / N_3805);
ph_3807 = (Truthy(ar_3804) ? 0D : H_3806);
th0_3808 = (Truthy(ar_3804) ? 0.04 : 0.14);
th1_3809 = (Truthy(ar_3804) ? 0.84 : 0.9);
NS_3810 = 8D;
BE_3811 = 0.38;
{
Tup r0_3846 = default;
Tup t0_3847 = default;
r0_3846 = CallT(glob_3802, V.Undef, ((V)((ToNum(GetIdx(c_3798, 0D)) - ToNum(GetIdx(GetIdx(ax_3799, 1D), 0D))))), ((V)((ToNum(GetIdx(c_3798, 1D)) - ToNum(GetIdx(GetIdx(ax_3799, 1D), 1D))))));
t0_3847 = CallT(glob_3802, V.Undef, Add(GetIdx(c_3798, 0D), GetIdx(GetIdx(ax_3799, 1D), 0D)), Add(GetIdx(c_3798, 1D), GetIdx(GetIdx(ax_3799, 1D), 1D)));
InvokeC(GetC(q_3796, "dGr", ref _ic[1067]), "forEach", ref _ic[1068], Fn((V _arrowThis3855, int _argc3848, V g_3854, V _a3851, V _a3852, V _a3853, V[] _rest3849) => {
Call(SA_31, V.Undef, g_3854, ((V)("x1")), ((V)(H98(ToNum(r0_3846.Get(0))))));
Call(SA_31, V.Undef, g_3854, ((V)("y1")), ((V)(H98(ToNum(r0_3846.Get(1))))));
Call(SA_31, V.Undef, g_3854, ((V)("x2")), ((V)(H98(ToNum(t0_3847.Get(0))))));
Call(SA_31, V.Undef, g_3854, ((V)("y2")), ((V)(H98(ToNum(t0_3847.Get(1))))));
return default;
}, 1, "", true));
}
S3_3812 = FnTup((V _arrowThis3864, int _argc3856, V th_3862, V f_3863, V _a3860, V _a3861, V[] _rest3857) => {
return new Tup(((V)((FdLibm.Sin(ToNum(th_3862)) * FdLibm.Sin(ToNum(f_3863))))), ((V)((-FdLibm.Cos(ToNum(th_3862))))), ((V)((FdLibm.Sin(ToNum(th_3862)) * FdLibm.Cos(ToNum(f_3863))))));
}, 2, "", true);
P2_3813 = Fn((V _arrowThis3872, int _argc3865, V s_3871, V _a3868, V _a3869, V _a3870, V[] _rest3866) => {
return Call(glob_3802, V.Undef, Add(Add(Add(GetIdx(c_3798, 0D), ((V)((ToNum(GetIdx(s_3871, 0D)) * ToNum(GetIdx(GetIdx(ax_3799, 0D), 0D)))))), ((V)((ToNum(GetIdx(s_3871, 1D)) * ToNum(GetIdx(GetIdx(ax_3799, 1D), 0D)))))), ((V)((ToNum(GetIdx(s_3871, 2D)) * ToNum(GetIdx(GetIdx(ax_3799, 2D), 0D)))))), Add(Add(Add(GetIdx(c_3798, 1D), ((V)((ToNum(GetIdx(s_3871, 0D)) * ToNum(GetIdx(GetIdx(ax_3799, 0D), 1D)))))), ((V)((ToNum(GetIdx(s_3871, 1D)) * ToNum(GetIdx(GetIdx(ax_3799, 1D), 1D)))))), ((V)((ToNum(GetIdx(s_3871, 2D)) * ToNum(GetIdx(GetIdx(ax_3799, 2D), 1D)))))));
}, 1, "", true);
NV_3814 = FnTup((V _arrowThis3880, int _argc3873, V s_3879, V _a3876, V _a3877, V _a3878, V[] _rest3874) => {
V n_3881 = default;
V l_3882 = default;
n_3881 = Arr(((V)(0D)), ((V)(0D)), ((V)(0D)));
{
double i_3883 = 0;
i_3883 = 0D;
while (true) {
if (!((i_3883 < 3D))) break;
double k_3885 = 0;
k_3885 = (ToNum(GetIdx(s_3879, i_3883)) / ToNum(GetIdx(R_3801, i_3883)));
{
double j_3886 = 0;
j_3886 = 0D;
while (true) {
if (!((j_3886 < 3D))) break;
OpSetK(n_3881, ((V)(j_3886)), 0, ((V)((k_3885 * ToNum(GetIdx(GetIdx(E_3800, i_3883), j_3886))))));
j_3886++;
}
}
i_3883++;
}
}
l_3882 = (((V)(Hypot(ToNum(GetIdx(n_3881, 0D)), ToNum(GetIdx(n_3881, 1D)), ToNum(GetIdx(n_3881, 2D))))) is var _t3888 && Truthy(_t3888) ? _t3888 : ((V)(1D)));
return new Tup(((V)((ToNum(GetIdx(n_3881, 0D)) / ToNum(l_3882)))), ((V)((ToNum(GetIdx(n_3881, 1D)) / ToNum(l_3882)))), ((V)((ToNum(GetIdx(n_3881, 2D)) / ToNum(l_3882)))));
return default;
}, 1, "", true);
BR_3815 = Fn((V _arrowThis3896, int _argc3889, V n_3895, V _a3892, V _a3893, V _a3894, V[] _rest3890) => {
return ((V)((((ToNum(GetIdx(n_3895, 0D)) * ToNum(GetIdx(LV_27, 0D))) + (ToNum(GetIdx(n_3895, 1D)) * ToNum(GetIdx(LV_27, 1D)))) + (ToNum(GetIdx(n_3895, 2D)) * ToNum(GetIdx(LV_27, 2D))))));
}, 1, "", true);
TH_3816 = Array_from(NewObj(1).Put("length", ((V)((NS_3810 + 1D)))).V, Fn((V _arrowThis3905, int _argc3897, V __3903, V i_3904, V _a3901, V _a3902, V[] _rest3898) => {
return ((V)((System.Math.PI * (th0_3808 + (((th1_3809 - th0_3808) * ToNum(i_3904)) / NS_3810)))));
}, 2, "", true));
dL_3817 = JsStrBuf.Local("");
dD_3818 = JsStrBuf.Local("");
dG_3819 = JsStrBuf.Local("");
{
double k_3906 = 0;
k_3906 = 0D;
while (true) {
if (!((k_3906 < N_3805))) break;
double fg_3908 = 0;
V G3_3909 = default;
fg_3908 = (ph_3807 + ((k_3906 * 2D) * H_3806));
G3_3909 = InvokeC(TH_3816, "map", ref _ic[1069], FnTup((V _arrowThis3917, int _argc3910, V th_3916, V _a3913, V _a3914, V _a3915, V[] _rest3911) => {
return CallT(S3_3812, V.Undef, th_3916, ((V)(fg_3908)));
}, 1, "", true));
dG_3819.V(Call(runs_21, V.Undef, InvokeC(G3_3909, "map", ref _ic[1070], P2_3813), InvokeC(G3_3909, "map", ref _ic[1071], Fn((V _arrowThis3925, int _argc3918, V s_3924, V _a3921, V _a3922, V _a3923, V[] _rest3919) => {
return (GtN(CallT(NV_3814, V.Undef, s_3924).Get(2), 0.03) ? V.True : V.False);
}, 1, "", true))));
{
double side_3926 = 0;
side_3926 = 0D;
while (true) {
if (!((side_3926 < 2D))) break;
double fa_3928 = 0;
double fb_3929 = 0;
double fm_3930 = 0;
V nm_3931 = default;
double d_3932 = 0;
V pd_3933 = default;
fa_3928 = (fg_3908 + (side_3926 * H_3806));
fb_3929 = (fa_3928 + H_3806);
fm_3930 = (fa_3928 + (H_3806 / 2D));
nm_3931 = Call(NV_3814, V.Undef, Call(S3_3812, V.Undef, ((V)((System.Math.PI / 2D))), ((V)(fm_3930))));
if (LtN(GetIdx(nm_3931, 2D), 0.05)) {
goto _cont3927;
}
d_3932 = (ToNum(Call(BR_3815, V.Undef, Call(NV_3814, V.Undef, Call(S3_3812, V.Undef, ((V)((System.Math.PI / 2D))), ((V)((fm_3930 + (NumTruthy(side_3926) ? BE_3811 : (-BE_3811))))))))) - ToNum(Call(BR_3815, V.Undef, nm_3931)));
if ((System.Math.Abs(d_3932) < 0.03)) {
goto _cont3927;
}
pd_3933 = ((V)(JsStrBuf.Begin().S("M").V(InvokeC(InvokeC(InvokeC(InvokeC(TH_3816, "map", ref _ic[1075], Fn((V _arrowThis3949, int _argc3942, V th_3948, V _a3945, V _a3946, V _a3947, V[] _rest3943) => {
return Call(P2_3813, V.Undef, Call(S3_3812, V.Undef, th_3948, ((V)(fa_3928))));
}, 1, "", true)), "concat", ref _ic[1076], InvokeC(InvokeC(InvokeC(TH_3816, "slice", ref _ic[1072]), "reverse", ref _ic[1073]), "map", ref _ic[1074], Fn((V _arrowThis3941, int _argc3934, V th_3940, V _a3937, V _a3938, V _a3939, V[] _rest3935) => {
return Call(P2_3813, V.Undef, Call(S3_3812, V.Undef, th_3940, ((V)(fb_3929))));
}, 1, "", true))), "map", ref _ic[1077], pt_15), "join", ref _ic[1078], ((V)("L")))).S("Z").End()));
if ((d_3932 > 0D)) {
dL_3817.V(pd_3933);
} else {
dD_3818.V(pd_3933);
}
_cont3927: ;
side_3926++;
}
}
k_3906++;
}
}
Call(SA_31, V.Undef, GetC(q_3796, "dL", ref _ic[1079]), ((V)("d")), (((V)(dL_3817.Str)) is var _t3950 && Truthy(_t3950) ? _t3950 : ((V)("M0 0"))));
Call(SA_31, V.Undef, GetC(q_3796, "dD", ref _ic[1080]), ((V)("d")), (((V)(dD_3818.Str)) is var _t3951 && Truthy(_t3951) ? _t3951 : ((V)("M0 0"))));
Call(SA_31, V.Undef, GetC(q_3796, "dG", ref _ic[1081]), ((V)("d")), (((V)(dG_3819.Str)) is var _t3952 && Truthy(_t3952) ? _t3952 : ((V)("M0 0"))));
return default;
}, 7, "", true);
return NewObj(16).Put("O", O_3664).Put("rT", rT_3665).Put("KN", KN_3666).Put("tw", tw_3671).Put("xw", xw_3672).Put("dep", dep_3673).Put("knob", knob_3676).Put("cone", cone_3680).Put("kp", kp_3681).Put("pep", pep_3679).Put("PE", PE_3682).Put("limb", limb_3684).Put("rx", ((V)(37D))).Put("ya", ((V)(44D))).Put("yb", ((V)(88D))).Put("zE", Fn((V _arrowThis3961, int _argc3953, V dx_3959, V dy_3960, V _a3957, V _a3958, V[] _rest3954) => {
V r_3962 = default;
r_3962 = Call(rT_3665, V.Undef, Add(GetC(S_3662, "HY", ref _ic[1082]), dy_3960));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_3962) * ToNum(r_3962)) - (ToNum(dx_3959) * ToNum(dx_3959))))) + 0.3)));
return default;
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self3963, int _argc3964, V B_3970, V D_3971, V _a3968, V _a3969, V[] _rest3965) => {
V P3_3972 = default;
V Z3_3973 = default;
V set_3974 = default;
V rT_3975 = default;
V kt_3976 = default;
V kq_3977 = default;
V hp_3978 = default;
V TW_3979 = default;
double sw_3980 = 0;
V KP_3981 = default;
V KZ_3982 = default;
V kh_3983 = default;
if (_self3963.IsNullish) _self3963 = GlobalV;
{ V _t3984 = D_3971;
if (_t3984.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t3984));
{ V _t3985 = Get(_t3984, "P3");
P3_3972 = _t3985; }
{ V _t3986 = Get(_t3984, "Z3");
Z3_3973 = _t3986; }
{ V _t3987 = Get(_t3984, "set");
set_3974 = _t3987; } }
rT_3975 = GetC(B_3970, "rT", ref _ic[1083]);
kt_3976 = Call(clamp_12, V.Undef, InvokeC(D_3971, "bv", ref _ic[1085], ((V)("kt"))), ((V)((-1.2))), ((V)(1.2)));
kq_3977 = Call(clamp_12, V.Undef, InvokeC(D_3971, "bv", ref _ic[1087], ((V)("knot"))), ((V)((-1.2))), ((V)(1.2)));
hp_3978 = Arr();
{
double i_3988 = 0;
i_3988 = 0D;
while (true) {
if (!((i_3988 <= 20D))) break;
double y_3990 = 0;
V r_3991 = default;
y_3990 = (27.6 + ((62.6 * i_3988) / 20D));
r_3991 = Call(rT_3975, V.Undef, ((V)(y_3990)));
{
double k_3992 = 0;
k_3992 = 0D;
while (true) {
if (!((k_3992 < 24D))) break;
double f_3994 = 0;
f_3994 = ((k_3992 / 24D) * TAU_9);
InvokeC(hp_3978, "push", ref _ic[1088], Call(P3_3972, V.Undef, ((V)((50D + (ToNum(r_3991) * FdLibm.Sin(f_3994))))), ((V)(y_3990)), ((V)((ToNum(r_3991) * FdLibm.Cos(f_3994))))));
k_3992++;
}
}
i_3988++;
}
}
Set(B_3970, "d", InvokeC(D_3971, "hull", ref _ic[1089], hp_3978));
TW_3979 = Fn((V _arrowThis4002, int _argc3995, V y_4001, V _a3998, V _a3999, V _a4000, V[] _rest3996) => {
return Add(InvokeC(B_3970, "tw", ref _ic[1090], y_4001), ((V)(((ToNum(kt_3976) * 0.6) * ToNum(InvokeC(B_3970, "xw", ref _ic[1091], y_4001))))));
}, 1, "", true);
Call(longDraw_33, V.Undef, D_3971, GetC(B_3970, "cone", ref _ic[1092]), P3_3972, Z3_3973, TW_3979);
Call(set_3974, V.Undef, GetC(B_3970, "pep", ref _ic[1093]), ((V)("d")), (InvokeC(InvokeC(InvokeC(GetC(B_3970, "PE", ref _ic[1096]), "filter", ref _ic[1097], Fn((V _arrowThis4028, int _argc4017, V _a4019, V _a4020, V _a4021, V _a4022, V[] _rest4018) => {
V ff_4029 = default;
V f_4025 = default;
V y_4027 = default;
{ V _t4023 = ListOf(_a4019);
{ V _t4024 = GetIdx(_t4023, 0D);
f_4025 = _t4024; }
{ V _t4026 = GetIdx(_t4023, 1D);
y_4027 = _t4026; }
}
ff_4029 = Add(f_4025, Call(TW_3979, V.Undef, y_4027));
return (GtN(Invoke(D_3971, "facing", ((V)((50D + (ToNum(Call(rT_3975, V.Undef, y_4027)) * FdLibm.Sin(ToNum(ff_4029)))))), y_4027, ((V)((ToNum(Call(rT_3975, V.Undef, y_4027)) * FdLibm.Cos(ToNum(ff_4029))))), ((V)(FdLibm.Sin(ToNum(ff_4029)))), ((V)(0D)), ((V)(FdLibm.Cos(ToNum(ff_4029))))), 0.08) ? V.True : V.False);
return default;
}, 1, "", true)), "map", ref _ic[1098], Fn((V _arrowThis4014, int _argc4003, V _a4005, V _a4006, V _a4007, V _a4008, V[] _rest4004) => {
V ff_4015 = default;
V r_4016 = default;
V f_4011 = default;
V y_4013 = default;
{ V _t4009 = ListOf(_a4005);
{ V _t4010 = GetIdx(_t4009, 0D);
f_4011 = _t4010; }
{ V _t4012 = GetIdx(_t4009, 1D);
y_4013 = _t4012; }
}
ff_4015 = Add(f_4011, Call(TW_3979, V.Undef, y_4013));
r_4016 = Add(Call(rT_3975, V.Undef, y_4013), ((V)((ToNum(InvokeC(B_3970, "dep", ref _ic[1094], y_4013)) * 0.55))));
return Call(circD_19, V.Undef, Call(P3_3972, V.Undef, ((V)((50D + (ToNum(r_4016) * FdLibm.Sin(ToNum(ff_4015)))))), y_4013, ((V)((ToNum(r_4016) * FdLibm.Cos(ToNum(ff_4015)))))), ((V)((0.5 * ToNum(GetC(D_3971, "kS", ref _ic[1095]))))));
return default;
}, 1, "", true)), "join", ref _ic[1099], ((V)(""))) is var _t4030 && Truthy(_t4030) ? _t4030 : ((V)("M0 0"))));
sw_3980 = (((FdLibm.Sin((ToNum(GetC(D_3971, "ts", ref _ic[1100])) * 1.6)) * 0.5) + (ToNum(GetC(D_3971, "ox", ref _ic[1101])) * 0.25)) + (ToNum(kq_3977) * 3.5));
KP_3981 = Fn((V _arrowThis4040, int _argc4031, V x_4037, V y_4038, V z_4039, V _a4036, V[] _rest4032) => {
double u_4041 = 0;
u_4041 = H385(((28.8 - ToNum(y_4038)) / 12D), 0D, 1D);
return Call(P3_3972, V.Undef, Add(x_4037, ((V)(((sw_3980 * u_4041) * u_4041)))), ((V)((ToNum(y_4038) - ((ToNum(GetC(D_3971, "oy", ref _ic[1102])) * 0.25) * u_4041)))), z_4039);
return default;
}, 3, "", true);
KZ_3982 = Fn((V _arrowThis4051, int _argc4042, V x_4048, V y_4049, V z_4050, V _a4047, V[] _rest4043) => {
return Call(Z3_3973, V.Undef, x_4048, y_4049, z_4050);
}, 3, "", true);
kh_3983 = Arr();
{
double i_4052 = 0;
i_4052 = 0D;
while (true) {
if (!((i_4052 <= 12D))) break;
double y_4054 = 0;
V r_4055 = default;
y_4054 = (28.8 - (((28.8 - 16.95) * i_4052) / 12D));
r_4055 = InvokeC(B_3970, "KN", ref _ic[1103], ((V)(y_4054)));
{
double k_4056 = 0;
k_4056 = 0D;
while (true) {
if (!((k_4056 < 16D))) break;
double f_4058 = 0;
f_4058 = ((k_4056 / 16D) * TAU_9);
InvokeC(kh_3983, "push", ref _ic[1104], Call(KP_3981, V.Undef, ((V)((50D + (ToNum(r_4055) * FdLibm.Sin(f_4058))))), ((V)(y_4054)), ((V)((ToNum(r_4055) * FdLibm.Cos(f_4058))))));
k_4056++;
}
}
i_4052++;
}
}
Call(set_3974, V.Undef, GetC(B_3970, "knob", ref _ic[1105]), ((V)("d")), InvokeC(D_3971, "hull", ref _ic[1106], kh_3983));
Call(pleatDraw_30, V.Undef, D_3971, GetC(B_3970, "kp", ref _ic[1107]), KP_3981, KZ_3982, ((V)(((ToNum(kt_3976) * 0.4) + (ToNum(kq_3977) * 0.5)))));
return default;
}, 2, "draw", false)).V);
Set(MODELS_42, "maki", NewObj(2).Put("setup", Fn((V _self4059, int _argc4060, V S_4066, V _a4063, V _a4064, V _a4065, V[] _rest4061) => {
double R0_4067 = 0;
double YT_4068 = 0;
double AL_4069 = 0;
double KF_4070 = 0;
V rT_4071 = default;
V ang_4072 = default;
V face_4073 = default;
V SG_4074 = default;
V TG_4075 = default;
V SS_4076 = default;
V TS_4077 = default;
V NR_4078 = default;
Tup C_4079 = default;
V SCc_4080 = default;
V SM_4081 = default;
V ringXZ_4082 = default;
V clip_4083 = default;
V bed_4084 = default;
V fr_4085 = default;
V shr_4086 = default;
V PC_4087 = default;
V GSH_4088 = default;
V GT_4089 = default;
V ses_4090 = default;
V top_4091 = default;
V tgr_4092 = default;
V tse_4093 = default;
V nori_4094 = default;
V bedE_4095 = default;
V VG_4096 = default;
V scl_4097 = default;
V LGR_4098 = default;
V limb_4099 = default;
if (_self4059.IsNullish) _self4059 = GlobalV;
R0_4067 = 29D;
YT_4068 = 38.6;
AL_4069 = FdLibm.Asin(0.44);
KF_4070 = (21.5 / 17.8);
rT_4071 = Fn((V _arrowThis4107, int _argc4100, V y_4106, V _a4103, V _a4104, V _a4105, V[] _rest4101) => {
return ((V)((GtN(y_4106, 82D) ? ((System.Math.Sqrt(Max(0D, (36D - ((ToNum(y_4106) - 82D) * (ToNum(y_4106) - 82D))))) + R0_4067) - 6D) : R0_4067)));
}, 1, "", true);
InvokeC(S_4066, "hide", ref _ic[1110], Fn((V _arrowThis4115, int _argc4108, V q_4114, V _a4111, V _a4112, V _a4113, V[] _rest4109) => {
return (GetC(q_4114, "inBody", ref _ic[1108]) is var _t4116 && !Truthy(_t4116) ? _t4116 : InvokeC(S_4066, "dk", ref _ic[1109], q_4114));
}, 1, "", true));
ang_4072 = Fn((V _arrowThis4124, int _argc4117, V f_4123, V _a4120, V _a4121, V _a4122, V[] _rest4118) => {
return ((V)(FdLibm.Atan2(FdLibm.Sin(ToNum(f_4123)), FdLibm.Cos(ToNum(f_4123)))));
}, 1, "", true);
face_4073 = Fn((V _arrowThis4133, int _argc4125, V f_4131, V y_4132, V _a4129, V _a4130, V[] _rest4126) => {
return ((((System.Math.Abs(H4134(ToNum(f_4131))) < 0.6) && GtN(y_4132, 52D)) && LtN(y_4132, 75D)) ? V.True : V.False);
}, 2, "", true);
SG_4074 = InvokeC(Array_from(NewObj(1).Put("length", ((V)(300D))).V, FnTup((V _arrowThis4151, int _argc4143, V __4149, V i_4150, V _a4147, V _a4148, V[] _rest4144) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4150) * 2.31) + 1D))))) * TAU_9))), ((V)(((YT_4068 + 2D) + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4150) * 1.73) + 2D))))) * (84D - YT_4068))))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4150) * 3.1) + 5D))))) * System.Math.PI))));
}, 2, "", true)), "filter", ref _ic[1111], Fn((V _arrowThis4142, int _argc4135, V g_4141, V _a4138, V _a4139, V _a4140, V[] _rest4136) => {
return (!(Truthy(Call(face_4073, V.Undef, GetIdx(g_4141, 0D), GetIdx(g_4141, 1D)))) ? V.True : V.False);
}, 1, "", true));
TG_4075 = Array_from(NewObj(1).Put("length", ((V)(52D))).V, FnTup((V _arrowThis4160, int _argc4152, V __4158, V i_4159, V _a4156, V _a4157, V[] _rest4153) => {
return new Tup(((V)((24.3 + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4159) * 1.37) + 7D))))) * 4.2)))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4159) * 2.9) + 3D))))) * TAU_9))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4159) * 4.3) + 1D))))) * System.Math.PI))));
}, 2, "", true));
SS_4076 = InvokeC(Array_from(NewObj(1).Put("length", ((V)(34D))).V, FnTup((V _arrowThis4177, int _argc4169, V __4175, V i_4176, V _a4173, V _a4174, V[] _rest4170) => {
return new Tup(((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4176) * 5.1) + 11D))))) * TAU_9))), ((V)(((YT_4068 + 4D) + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4176) * 2.2) + 9D))))) * (80D - YT_4068))))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4176) * 1.9) + 4D))))) * System.Math.PI))));
}, 2, "", true)), "filter", ref _ic[1112], Fn((V _arrowThis4168, int _argc4161, V g_4167, V _a4164, V _a4165, V _a4166, V[] _rest4162) => {
return (!(Truthy(Call(face_4073, V.Undef, GetIdx(g_4167, 0D), GetIdx(g_4167, 1D)))) ? V.True : V.False);
}, 1, "", true));
TS_4077 = Array_from(NewObj(1).Put("length", ((V)(10D))).V, FnTup((V _arrowThis4186, int _argc4178, V __4184, V i_4185, V _a4182, V _a4183, V[] _rest4179) => {
return new Tup(((V)((24.5 + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4185) * 3.3) + 2D))))) * 3.8)))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4185) * 1.1) + 8D))))) * TAU_9))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4185) * 2.7) + 6D))))) * System.Math.PI))));
}, 2, "", true));
NR_4078 = Fn((V _arrowThis4194, int _argc4187, V f_4193, V _a4190, V _a4191, V _a4192, V[] _rest4188) => {
return ((V)((KF_4070 * ((17.8 + (0.8 * FdLibm.Sin(((3D * ToNum(f_4193)) + 1.1)))) + (0.45 * FdLibm.Sin(((5D * ToNum(f_4193)) + 0.3)))))));
}, 1, "", true);
C_4079 = new Tup(((V)(50.5)), ((V)((-1.2))));
SCc_4080 = Fn((V _arrowThis4204, int _argc4195, V a_4201, V b_4202, V c_4203, V _a4200, V[] _rest4196) => {
return ((V)((((KF_4070 * ((ToNum(c_4203) - (ToNum(a_4201) * ToNum(C_4079.Get(0)))) - (ToNum(b_4202) * ToNum(C_4079.Get(1))))) + (ToNum(a_4201) * ToNum(C_4079.Get(0)))) + (ToNum(b_4202) * ToNum(C_4079.Get(1))))));
}, 3, "", true);
SM_4081 = FnTup((V _arrowThis4213, int _argc4205, V x_4211, V z_4212, V _a4209, V _a4210, V[] _rest4206) => {
return new Tup(Add(C_4079.Get(0), ((V)(((ToNum(x_4211) - ToNum(C_4079.Get(0))) * KF_4070)))), Add(C_4079.Get(1), ((V)(((ToNum(z_4212) - ToNum(C_4079.Get(1))) * KF_4070)))));
}, 2, "", true);
ringXZ_4082 = Fn((V _arrowThis4222, int _argc4214, V rf_4220, V n_4221, V _a4218, V _a4219, V[] _rest4215) => {
return Array_from(NewObj(1).Put("length", n_4221).V, FnTup((V _arrowThis4231, int _argc4223, V __4229, V k_4230, V _a4227, V _a4228, V[] _rest4224) => {
double f_4232 = 0;
f_4232 = ((ToNum(k_4230) / ToNum(n_4221)) * TAU_9);
return new Tup(Add(C_4079.Get(0), ((V)((ToNum(Call(rf_4220, V.Undef, ((V)(f_4232)))) * FdLibm.Sin(f_4232))))), Add(C_4079.Get(1), ((V)((ToNum(Call(rf_4220, V.Undef, ((V)(f_4232)))) * FdLibm.Cos(f_4232))))));
return default;
}, 2, "", true));
}, 2, "", true);
clip_4083 = Fn((V _arrowThis4243, int _argc4233, V Q_4239, V a_4240, V b_4241, V c_4242, V[] _rest4234) => {
V o_4244 = default;
o_4244 = Arr();
{
double i_4245 = 0;
i_4245 = 0D;
while (true) {
if (!(Lt(((V)(i_4245)), GetC(Q_4239, "length", ref _ic[1113])))) break;
V p_4247 = default;
V q_4248 = default;
double s1_4249 = 0;
double s2_4250 = 0;
p_4247 = GetIdx(Q_4239, i_4245);
q_4248 = GetIdx(Q_4239, ((i_4245 + 1D) % ToNum(GetC(Q_4239, "length", ref _ic[1114]))));
s1_4249 = (((ToNum(a_4240) * ToNum(GetIdx(p_4247, 0D))) + (ToNum(b_4241) * ToNum(GetIdx(p_4247, 1D)))) - ToNum(c_4242));
s2_4250 = (((ToNum(a_4240) * ToNum(GetIdx(q_4248, 0D))) + (ToNum(b_4241) * ToNum(GetIdx(q_4248, 1D)))) - ToNum(c_4242));
if ((s1_4249 <= 0D)) {
InvokeC(o_4244, "push", ref _ic[1115], p_4247);
}
if (((s1_4249 * s2_4250) < 0D)) {
double t_4251 = 0;
t_4251 = (s1_4249 / (s1_4249 - s2_4250));
InvokeC(o_4244, "push", ref _ic[1116], Arr(Add(GetIdx(p_4247, 0D), ((V)(((ToNum(GetIdx(q_4248, 0D)) - ToNum(GetIdx(p_4247, 0D))) * t_4251)))), Add(GetIdx(p_4247, 1D), ((V)(((ToNum(GetIdx(q_4248, 1D)) - ToNum(GetIdx(p_4247, 1D))) * t_4251))))));
}
i_4245++;
}
}
return o_4244;
return default;
}, 4, "", true);
bed_4084 = Call(ringXZ_4082, V.Undef, Fn((V _arrowThis4259, int _argc4252, V f_4258, V _a4255, V _a4256, V _a4257, V[] _rest4253) => {
return ((V)((ToNum(Call(NR_4078, V.Undef, f_4258)) - 0.7)));
}, 1, "", true), ((V)(64D)));
fr_4085 = Call(clip_4083, V.Undef, bed_4084, ((V)((-0.08))), ((V)((-1D))), Call(SCc_4080, V.Undef, ((V)((-0.08))), ((V)((-1D))), ((V)((-(3.8 + 4D))))));
shr_4086 = Fn((V _arrowThis4268, int _argc4260, V Q_4266, V k_4267, V _a4264, V _a4265, V[] _rest4261) => {
double cx_4269 = 0;
double cz_4270 = 0;
cx_4269 = (ToNum(InvokeC(Q_4266, "reduce", ref _ic[1117], Fn((V _arrowThis4279, int _argc4271, V s_4277, V p_4278, V _a4275, V _a4276, V[] _rest4272) => {
return Add(s_4277, GetIdx(p_4278, 0D));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(Q_4266, "length", ref _ic[1118])));
cz_4270 = (ToNum(InvokeC(Q_4266, "reduce", ref _ic[1119], Fn((V _arrowThis4288, int _argc4280, V s_4286, V p_4287, V _a4284, V _a4285, V[] _rest4281) => {
return Add(s_4286, GetIdx(p_4287, 1D));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(Q_4266, "length", ref _ic[1120])));
return InvokeC(Q_4266, "map", ref _ic[1121], FnTup((V _arrowThis4296, int _argc4289, V p_4295, V _a4292, V _a4293, V _a4294, V[] _rest4290) => {
return new Tup(((V)((cx_4269 + ((ToNum(GetIdx(p_4295, 0D)) - cx_4269) * ToNum(k_4267))))), ((V)((cz_4270 + ((ToNum(GetIdx(p_4295, 1D)) - cz_4270) * ToNum(k_4267))))));
}, 1, "", true));
return default;
}, 2, "", true);
PC_4087 = Arr(NewObj(5).Put("n", ((V)("s"))).Put("Q", Call(clip_4083, V.Undef, bed_4084, ((V)(0.08)), ((V)(1D)), Call(SCc_4080, V.Undef, ((V)(0.08)), ((V)(1D)), ((V)((2.6 + 4D)))))).Put("h", ((V)(2.2))).Put("sd", ((V)("#d9542a"))).Put("top", InvokeC(S_4066, "rgrad", ref _ic[1122], ((V)("mks")), Arr(Arr(((V)(0D)), ((V)("#ffb894"))), Arr(((V)(0.6)), ((V)("#ff7c4a"))), Arr(((V)(1D)), ((V)("#e65a2c")))))).V, NewObj(8).Put("n", ((V)("a"))).Put("Q", Call(clip_4083, V.Undef, fr_4085, ((V)(1D)), ((V)((-0.3))), Call(SCc_4080, V.Undef, ((V)(1D)), ((V)((-0.3))), ((V)((54.8 - 2.7)))))).Put("h", ((V)(1.7))).Put("sd", ((V)("#5e8e30"))).Put("top", InvokeC(S_4066, "rgrad", ref _ic[1123], ((V)("mka")), Arr(Arr(((V)(0D)), ((V)("#f8f4ba"))), Arr(((V)(0.6)), ((V)("#e6e690"))), Arr(((V)(1D)), ((V)("#b4c862")))))).Put("in", ((V)("#eef0b0"))).Put("ik", ((V)(0.55))).Put("io", ((V)(0.8))).V, NewObj(8).Put("n", ((V)("k"))).Put("Q", Call(clip_4083, V.Undef, fr_4085, ((V)((-1D))), ((V)(0.3)), Call(SCc_4080, V.Undef, ((V)((-1D))), ((V)(0.3)), ((V)((-(56.2 - 2.7))))))).Put("h", ((V)(1.4))).Put("sd", ((V)("#2e6a22"))).Put("top", InvokeC(S_4066, "rgrad", ref _ic[1124], ((V)("mkk")), Arr(Arr(((V)(0D)), ((V)("#b6ea80"))), Arr(((V)(0.6)), ((V)("#86cc52"))), Arr(((V)(1D)), ((V)("#4f9a2e")))))).Put("in", ((V)("#e2f6c0"))).Put("ik", ((V)(0.5))).Put("io", ((V)(0.85))).V);
GSH_4088 = InvokeC(S_4066, "path", ref _ic[1125], NewObj(2).Put("fill", ((V)("#d6ccb7"))).Put("opacity", ((V)(0.75))).V);
GT_4089 = Arr(InvokeC(S_4066, "path", ref _ic[1126], NewObj(3).Put("fill", ((V)("#ffffff"))).Put("stroke", ((V)("#cfc5b0"))).Put("stroke-width", ((V)(0.26))).V), InvokeC(S_4066, "path", ref _ic[1127], NewObj(3).Put("fill", ((V)("#fbf9f4"))).Put("stroke", ((V)("#cfc5b0"))).Put("stroke-width", ((V)(0.26))).V), InvokeC(S_4066, "path", ref _ic[1128], NewObj(3).Put("fill", ((V)("#efeae0"))).Put("stroke", ((V)("#c4b9a2"))).Put("stroke-width", ((V)(0.26))).V));
ses_4090 = InvokeC(S_4066, "path", ref _ic[1129], NewObj(3).Put("fill", ((V)("#e6c682"))).Put("stroke", ((V)("#b48a42"))).Put("stroke-width", ((V)(0.24))).V);
top_4091 = InvokeC(S_4066, "path", ref _ic[1131], NewObj(1).Put("fill", InvokeC(S_4066, "rgrad", ref _ic[1130], ((V)("mkt")), Arr(Arr(((V)(0D)), ((V)("#fdfbf7"))), Arr(((V)(0.6)), ((V)("#f3efe6"))), Arr(((V)(1D)), ((V)("#ddd5c4")))), NewObj(3).Put("cx", ((V)("45%"))).Put("cy", ((V)("40%"))).Put("r", ((V)("65%"))).V)).V);
tgr_4092 = InvokeC(S_4066, "path", ref _ic[1132], NewObj(3).Put("fill", ((V)("#ffffff"))).Put("stroke", ((V)("#cfc5b0"))).Put("stroke-width", ((V)(0.26))).V);
tse_4093 = InvokeC(S_4066, "path", ref _ic[1133], NewObj(3).Put("fill", ((V)("#e6c682"))).Put("stroke", ((V)("#b48a42"))).Put("stroke-width", ((V)(0.22))).V);
nori_4094 = InvokeC(S_4066, "path", ref _ic[1134], NewObj(1).Put("fill", ((V)("#1f3326"))).V);
bedE_4095 = InvokeC(S_4066, "path", ref _ic[1135], NewObj(1).Put("fill", ((V)("#f1ece0"))).V);
VG_4096 = InvokeC(S_4066, "g", ref _ic[1136]);
scl_4097 = InvokeC(S_4066, "clip", ref _ic[1137], ((V)("mksc")));
InvokeC(PC_4087, "forEach", ref _ic[1147], Fn((V _arrowThis4305, int _argc4297, V p_4303, V i_4304, V _a4301, V _a4302, V[] _rest4298) => {
Set(p_4303, "id", ((V)(JsStrBuf.Begin().S("v").V(i_4304).End())));
Set(p_4303, "sdE", Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", GetC(p_4303, "sd", ref _ic[1138])).V, VG_4096));
Set(p_4303, "e", Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", GetC(p_4303, "top", ref _ic[1139])).V, VG_4096));
Set(p_4303, "ex", (SEqS(GetC(p_4303, "n", ref _ic[1143]), "s") ? Call(Fn((V _arrowThis4312, int _argc4306, V _a4308, V _a4309, V _a4310, V _a4311, V[] _rest4307) => {
V g_4313 = default;
g_4313 = Call(el_14, V.Undef, ((V)("g")), NewObj(1).Put("clip-path", GetC(scl_4097, "url", ref _ic[1140])).V, VG_4096);
Call(el_14, V.Undef, ((V)("path")), NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffe6d6"))).Put("stroke-width", ((V)(2.1))).Put("stroke-linecap", ((V)("round"))).Put("opacity", ((V)(0.6))).V, g_4313);
return g_4313;
return default;
}, 0, "", true), V.Undef) : Call(el_14, V.Undef, ((V)("path")), NewObj(2).Put("fill", GetC(p_4303, "in", ref _ic[1141])).Put("opacity", GetC(p_4303, "io", ref _ic[1142])).V, VG_4096)));
Set(p_4303, "QI", (Truthy(GetC(p_4303, "ik", ref _ic[1146])) ? Call(shr_4086, V.Undef, GetC(p_4303, "Q", ref _ic[1144]), GetC(p_4303, "ik", ref _ic[1145])) : V.Null));
return default;
}, 2, "", true));
LGR_4098 = Array_from(NewObj(1).Put("length", ((V)(9D))).V, FnTup((V _arrowThis4322, int _argc4314, V __4320, V i_4321, V _a4318, V _a4319, V[] _rest4315) => {
return new Tup(((V)((0.22 + (ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4321) * 2.7) + 1D))))) * 0.62)))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4321) * 1.9) + 3D))))) * TAU_9))), ((V)((ToNum(Call(rnd_22, V.Undef, ((V)(((ToNum(i_4321) * 3.3) + 2D))))) * System.Math.PI))));
}, 2, "", true));
limb_4099 = Fn((V _arrowThis4336, int _argc4323, V q_4329, V kind_4330, V c_4331, V ax_4332, V[] _rest4324) => {
V S3_4337 = default;
V P2_4338 = default;
V NZ_4339 = default;
double RA_4340 = 0;
JsStrBuf dg_4341 = null;
JsStrBuf ds_4342 = null;
V E_4333 = default;
V R_4334 = default;
V glob_4335 = default;
E_4333 = (_argc4323 > 4 ? _rest4324[0] : V.Undef);
R_4334 = (_argc4323 > 5 ? _rest4324[1] : V.Undef);
glob_4335 = (_argc4323 > 6 ? _rest4324[2] : V.Undef);
if (!(Truthy(GetC(q_4329, "dec", ref _ic[1148])))) {
Set(q_4329, "dec", Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, GetC(GetC(q_4329, "e", ref _ic[1149]), "parentNode", ref _ic[1150]), GetC(GetC(q_4329, "e", ref _ic[1151]), "nextSibling", ref _ic[1152])));
Set(q_4329, "dG", Call(el_14, V.Undef, ((V)("path")), NewObj(3).Put("fill", ((V)("#ffffff"))).Put("stroke", ((V)("#cfc5b0"))).Put("stroke-width", ((V)(0.24))).V, GetC(q_4329, "dec", ref _ic[1153])));
Set(q_4329, "dS", Call(el_14, V.Undef, ((V)("path")), NewObj(3).Put("fill", ((V)("#e6c682"))).Put("stroke", ((V)("#b48a42"))).Put("stroke-width", ((V)(0.22))).V, GetC(q_4329, "dec", ref _ic[1154])));
}
S3_4337 = FnTup((V _arrowThis4351, int _argc4343, V th_4349, V f_4350, V _a4347, V _a4348, V[] _rest4344) => {
return new Tup(((V)((FdLibm.Sin(ToNum(th_4349)) * FdLibm.Sin(ToNum(f_4350))))), ((V)((-FdLibm.Cos(ToNum(th_4349))))), ((V)((FdLibm.Sin(ToNum(th_4349)) * FdLibm.Cos(ToNum(f_4350))))));
}, 2, "", true);
P2_4338 = Fn((V _arrowThis4359, int _argc4352, V s_4358, V _a4355, V _a4356, V _a4357, V[] _rest4353) => {
return Call(glob_4335, V.Undef, Add(Add(Add(GetIdx(c_4331, 0D), ((V)((ToNum(GetIdx(s_4358, 0D)) * ToNum(GetIdx(GetIdx(ax_4332, 0D), 0D)))))), ((V)((ToNum(GetIdx(s_4358, 1D)) * ToNum(GetIdx(GetIdx(ax_4332, 1D), 0D)))))), ((V)((ToNum(GetIdx(s_4358, 2D)) * ToNum(GetIdx(GetIdx(ax_4332, 2D), 0D)))))), Add(Add(Add(GetIdx(c_4331, 1D), ((V)((ToNum(GetIdx(s_4358, 0D)) * ToNum(GetIdx(GetIdx(ax_4332, 0D), 1D)))))), ((V)((ToNum(GetIdx(s_4358, 1D)) * ToNum(GetIdx(GetIdx(ax_4332, 1D), 1D)))))), ((V)((ToNum(GetIdx(s_4358, 2D)) * ToNum(GetIdx(GetIdx(ax_4332, 2D), 1D)))))));
}, 1, "", true);
NZ_4339 = Fn((V _arrowThis4367, int _argc4360, V s_4366, V _a4363, V _a4364, V _a4365, V[] _rest4361) => {
double n0_4368 = 0;
double n1_4369 = 0;
double n2_4370 = 0;
n0_4368 = 0D;
n1_4369 = 0D;
n2_4370 = 0D;
{
double i_4371 = 0;
i_4371 = 0D;
while (true) {
if (!((i_4371 < 3D))) break;
double k_4373 = 0;
k_4373 = (ToNum(GetIdx(s_4366, i_4371)) / ToNum(GetIdx(R_4334, i_4371)));
n0_4368 = (n0_4368 + (k_4373 * ToNum(GetIdx(GetIdx(E_4333, i_4371), 0D))));
n1_4369 = (n1_4369 + (k_4373 * ToNum(GetIdx(GetIdx(E_4333, i_4371), 1D))));
n2_4370 = (n2_4370 + (k_4373 * ToNum(GetIdx(GetIdx(E_4333, i_4371), 2D))));
i_4371++;
}
}
return ((V)((n2_4370 / ToNum((((V)(Hypot(n0_4368, n1_4369, n2_4370))) is var _t4374 && Truthy(_t4374) ? _t4374 : ((V)(1D)))))));
return default;
}, 1, "", true);
RA_4340 = (ToNum(Add(Add(GetIdx(R_4334, 0D), GetIdx(R_4334, 1D)), GetIdx(R_4334, 2D))) / 3D);
dg_4341 = new JsStrBuf("");
ds_4342 = new JsStrBuf("");
InvokeC(LGR_4098, "forEach", ref _ic[1157], Fn((V _arrowThis4389, int _argc4375, V _a4377, V i_4381, V _a4379, V _a4380, V[] _rest4376) => {
double T_4390 = 0;
V s_4391 = default;
V e1_4392 = default;
V e2_4393 = default;
Tup sz_4394 = default;
V Q_4395 = default;
V th_4384 = default;
V f_4386 = default;
V o_4388 = default;
{ V _t4382 = ListOf(_a4377);
{ V _t4383 = GetIdx(_t4382, 0D);
th_4384 = _t4383; }
{ V _t4385 = GetIdx(_t4382, 1D);
f_4386 = _t4385; }
{ V _t4387 = GetIdx(_t4382, 2D);
o_4388 = _t4387; }
}
T_4390 = (ToNum(th_4384) * System.Math.PI);
s_4391 = Call(S3_4337, V.Undef, ((V)(T_4390)), f_4386);
if (LtN(Call(NZ_4339, V.Undef, s_4391), 0.15)) {
return default;
}
e1_4392 = Arr(((V)(FdLibm.Cos(ToNum(f_4386)))), ((V)(0D)), ((V)((-FdLibm.Sin(ToNum(f_4386))))));
e2_4393 = Arr(((V)((FdLibm.Cos(T_4390) * FdLibm.Sin(ToNum(f_4386))))), ((V)(FdLibm.Sin(T_4390))), ((V)((FdLibm.Cos(T_4390) * FdLibm.Cos(ToNum(f_4386))))));
sz_4394 = (SEqN(i_4381, 4D) ? new Tup(((V)(1.1)), ((V)(0.55))) : new Tup(((V)(1.5)), ((V)(0.72))));
Q_4395 = Arr();
{
double k_4396 = 0;
k_4396 = 0D;
while (true) {
if (!((k_4396 < 8D))) break;
double t_4398 = 0;
double a_4399 = 0;
double b_4400 = 0;
double ca_4401 = 0;
double sa_4402 = 0;
t_4398 = ((k_4396 / 8D) * TAU_9);
a_4399 = ((ToNum(sz_4394.Get(0)) / RA_4340) * FdLibm.Cos(t_4398));
b_4400 = ((ToNum(sz_4394.Get(1)) / RA_4340) * FdLibm.Sin(t_4398));
ca_4401 = FdLibm.Cos(ToNum(o_4388));
sa_4402 = FdLibm.Sin(ToNum(o_4388));
InvokeC(Q_4395, "push", ref _ic[1156], Call(P2_4338, V.Undef, InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[1155], Fn((V _arrowThis4410, int _argc4403, V j_4409, V _a4406, V _a4407, V _a4408, V[] _rest4404) => {
return ((V)((((ToNum(GetK(s_4391, j_4409)) * 1.04) + (((ToNum(GetK(e1_4392, j_4409)) * ca_4401) + (ToNum(GetK(e2_4393, j_4409)) * sa_4402)) * a_4399)) + ((((-ToNum(GetK(e1_4392, j_4409))) * sa_4402) + (ToNum(GetK(e2_4393, j_4409)) * ca_4401)) * b_4400))));
}, 1, "", true))));
k_4396++;
}
}
if (SEqN(i_4381, 4D)) {
ds_4342.V(Call(polyW_18, V.Undef, Q_4395));
} else {
dg_4341.V(Call(polyW_18, V.Undef, Q_4395));
}
return default;
}, 2, "", true));
Call(SA_31, V.Undef, GetC(q_4329, "dG", ref _ic[1158]), ((V)("d")), (((V)(dg_4341.Str)) is var _t4411 && Truthy(_t4411) ? _t4411 : ((V)("M0 0"))));
Call(SA_31, V.Undef, GetC(q_4329, "dS", ref _ic[1159]), ((V)("d")), (((V)(ds_4342.Str)) is var _t4412 && Truthy(_t4412) ? _t4412 : ((V)("M0 0"))));
return default;
}, 7, "", true);
return NewObj(27).Put("R0", ((V)(R0_4067))).Put("YT", ((V)(YT_4068))).Put("AL", ((V)(AL_4069))).Put("rT", rT_4071).Put("SM", SM_4081).Put("SG", SG_4074).Put("TG", TG_4075).Put("SS", SS_4076).Put("TS", TS_4077).Put("GT", GT_4089).Put("GSH", GSH_4088).Put("ses", ses_4090).Put("top", top_4091).Put("tgr", tgr_4092).Put("tse", tse_4093).Put("nori", nori_4094).Put("bedE", bedE_4095).Put("VG", VG_4096).Put("PC", PC_4087).Put("scl", scl_4097).Put("NO", Call(ringXZ_4082, V.Undef, Fn((V _arrowThis4420, int _argc4413, V f_4419, V _a4416, V _a4417, V _a4418, V[] _rest4414) => {
return Add(Call(NR_4078, V.Undef, f_4419), ((V)(0.85)));
}, 1, "", true), ((V)(64D)))).Put("BD", Call(ringXZ_4082, V.Undef, NR_4078, ((V)(64D)))).Put("limb", limb_4099).Put("rx", ((V)(29D))).Put("ya", ((V)(36D))).Put("yb", ((V)(86D))).Put("zE", Fn((V _arrowThis4429, int _argc4421, V dx_4427, V dy_4428, V _a4425, V _a4426, V[] _rest4422) => {
V r_4430 = default;
r_4430 = Call(rT_4071, V.Undef, Add(GetC(S_4066, "HY", ref _ic[1160]), dy_4428));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_4430) * ToNum(r_4430)) - (ToNum(dx_4427) * ToNum(dx_4427))))) + 0.3)));
return default;
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self4431, int _argc4432, V B_4438, V D_4439, V _a4436, V _a4437, V[] _rest4433) => {
V set_4440 = default;
V W_4441 = default;
V P_4442 = default;
V rT_4443 = default;
V veg_4444 = default;
V YT_4445 = default;
V hp_4446 = default;
V ovalQ_4447 = default;
V oval_4448 = default;
V g3_4449 = default;
JsStrBuf gs_4450 = null;
double dx_4451 = 0;
double dy_4452 = 0;
JsStrBuf sd_4453 = null;
V ring_4454 = default;
V TP_4455 = default;
JsStrBuf tg_4456 = null;
JsStrBuf ts_4457 = null;
V L_4458 = default;
V ord_4459 = default;
if (_self4431.IsNullish) _self4431 = GlobalV;
{ V _t4460 = D_4439;
if (_t4460.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t4460));
{ V _t4461 = Get(_t4460, "set");
set_4440 = _t4461; } }
W_4441 = Call(tiltW_49, V.Undef, D_4439, GetC(B_4438, "AL", ref _ic[1161]), ((V)(60D)), GetC(B_4438, "R0", ref _ic[1162]));
P_4442 = GetC(W_4441, "P", ref _ic[1163]);
rT_4443 = GetC(B_4438, "rT", ref _ic[1164]);
veg_4444 = Call(clamp_12, V.Undef, InvokeC(D_4439, "bv", ref _ic[1166], ((V)("veg"))), ((V)(0D)), ((V)(1.3)));
YT_4445 = GetC(B_4438, "YT", ref _ic[1167]);
hp_4446 = Arr();
{
double i_4462 = 0;
i_4462 = 0D;
while (true) {
if (!((i_4462 <= 14D))) break;
V y_4464 = default;
V r_4465 = default;
y_4464 = Add(YT_4445, ((V)((((88D - ToNum(YT_4445)) * i_4462) / 14D))));
r_4465 = Call(rT_4443, V.Undef, y_4464);
{
double k_4466 = 0;
k_4466 = 0D;
while (true) {
if (!((k_4466 < 24D))) break;
double f_4468 = 0;
f_4468 = ((k_4466 / 24D) * TAU_9);
InvokeC(hp_4446, "push", ref _ic[1168], Call(P_4442, V.Undef, ((V)((50D + (ToNum(r_4465) * FdLibm.Sin(f_4468))))), y_4464, ((V)((ToNum(r_4465) * FdLibm.Cos(f_4468))))));
k_4466++;
}
}
i_4462++;
}
}
Set(B_4438, "d", InvokeC(D_4439, "hull", ref _ic[1169], hp_4446));
ovalQ_4447 = Fn((V _arrowThis4481, int _argc4469, V c_4475, V u_4476, V v_4477, V a_4478, V[] _rest4470) => {
double ca_4482 = 0;
double sa_4483 = 0;
V Q_4484 = default;
V b_4479 = default;
V o_4480 = default;
b_4479 = (_argc4469 > 4 ? _rest4470[0] : V.Undef);
o_4480 = (_argc4469 > 5 ? _rest4470[1] : V.Undef);
ca_4482 = FdLibm.Cos(ToNum(o_4480));
sa_4483 = FdLibm.Sin(ToNum(o_4480));
Q_4484 = Arr();
{
double k_4485 = 0;
k_4485 = 0D;
while (true) {
if (!((k_4485 < 8D))) break;
double t_4487 = 0;
double A_4488 = 0;
double Bb_4489 = 0;
t_4487 = ((k_4485 / 8D) * TAU_9);
A_4488 = (ToNum(a_4478) * FdLibm.Cos(t_4487));
Bb_4489 = (ToNum(b_4479) * FdLibm.Sin(t_4487));
InvokeC(Q_4484, "push", ref _ic[1170], Call(P_4442, V.Undef, Add(Add(GetIdx(c_4475, 0D), ((V)((((ToNum(GetIdx(u_4476, 0D)) * ca_4482) + (ToNum(GetIdx(v_4477, 0D)) * sa_4483)) * A_4488)))), ((V)(((((-ToNum(GetIdx(u_4476, 0D))) * sa_4483) + (ToNum(GetIdx(v_4477, 0D)) * ca_4482)) * Bb_4489)))), Add(Add(GetIdx(c_4475, 1D), ((V)((((ToNum(GetIdx(u_4476, 1D)) * ca_4482) + (ToNum(GetIdx(v_4477, 1D)) * sa_4483)) * A_4488)))), ((V)(((((-ToNum(GetIdx(u_4476, 1D))) * sa_4483) + (ToNum(GetIdx(v_4477, 1D)) * ca_4482)) * Bb_4489)))), Add(Add(GetIdx(c_4475, 2D), ((V)((((ToNum(GetIdx(u_4476, 2D)) * ca_4482) + (ToNum(GetIdx(v_4477, 2D)) * sa_4483)) * A_4488)))), ((V)(((((-ToNum(GetIdx(u_4476, 2D))) * sa_4483) + (ToNum(GetIdx(v_4477, 2D)) * ca_4482)) * Bb_4489))))));
k_4485++;
}
}
return Q_4484;
return default;
}, 6, "", true);
oval_4448 = Fn((V _arrowThis4502, int _argc4490, V c_4496, V u_4497, V v_4498, V a_4499, V[] _rest4491) => {
V b_4500 = default;
V o_4501 = default;
b_4500 = (_argc4490 > 4 ? _rest4491[0] : V.Undef);
o_4501 = (_argc4490 > 5 ? _rest4491[1] : V.Undef);
return Call(polyW_18, V.Undef, Call(ovalQ_4447, V.Undef, c_4496, u_4497, v_4498, a_4499, b_4500, o_4501));
}, 6, "", true);
g3_4449 = Arr(((V)("")), ((V)("")), ((V)("")));
gs_4450 = new JsStrBuf("");
dx_4451 = (0.32 * ToNum(GetC(D_4439, "kS", ref _ic[1171])));
dy_4452 = (0.42 * ToNum(GetC(D_4439, "kS", ref _ic[1172])));
InvokeC(GetC(B_4438, "SG", ref _ic[1176]), "forEach", ref _ic[1177], Fn((V _arrowThis4516, int _argc4503, V _a4505, V _a4506, V _a4507, V _a4508, V[] _rest4504) => {
double sf_4517 = 0;
double cf_4518 = 0;
V r_4519 = default;
V c_4520 = default;
V fz_4521 = default;
Tup p0_4522 = default;
Tup p1_4523 = default;
double b_4524 = 0;
V Q_4525 = default;
V f_4511 = default;
V y_4513 = default;
V o_4515 = default;
{ V _t4509 = ListOf(_a4505);
{ V _t4510 = GetIdx(_t4509, 0D);
f_4511 = _t4510; }
{ V _t4512 = GetIdx(_t4509, 1D);
y_4513 = _t4512; }
{ V _t4514 = GetIdx(_t4509, 2D);
o_4515 = _t4514; }
}
sf_4517 = FdLibm.Sin(ToNum(f_4511));
cf_4518 = FdLibm.Cos(ToNum(f_4511));
r_4519 = Add(Call(rT_4443, V.Undef, y_4513), ((V)(0.55)));
c_4520 = Arr(((V)((50D + (ToNum(r_4519) * sf_4517)))), y_4513, ((V)((ToNum(r_4519) * cf_4518))));
fz_4521 = Invoke(W_4441, "F", GetIdx(c_4520, 0D), GetIdx(c_4520, 1D), GetIdx(c_4520, 2D), ((V)(sf_4517)), ((V)(0D)), ((V)(cf_4518)));
if (LtN(fz_4521, 0.02)) {
return default;
}
p0_4522 = CallT(P_4442, V.Undef, GetIdx(c_4520, 0D), GetIdx(c_4520, 1D), GetIdx(c_4520, 2D));
p1_4523 = CallT(P_4442, V.Undef, Add(GetIdx(c_4520, 0D), ((V)(sf_4517))), GetIdx(c_4520, 1D), Add(GetIdx(c_4520, 2D), ((V)(cf_4518))));
b_4524 = (((((ToNum(p1_4523.Get(0)) - ToNum(p0_4522.Get(0))) / ToNum(GetC(D_4439, "kS", ref _ic[1173]))) * ToNum(GetIdx(LV_27, 0D))) + (((ToNum(p1_4523.Get(1)) - ToNum(p0_4522.Get(1))) / ToNum(GetC(D_4439, "kS", ref _ic[1174]))) * ToNum(GetIdx(LV_27, 1D)))) + (ToNum(fz_4521) * ToNum(GetIdx(LV_27, 2D))));
Q_4525 = Call(ovalQ_4447, V.Undef, c_4520, Arr(((V)(cf_4518)), ((V)(0D)), ((V)((-sf_4517)))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)(1.85)), ((V)(0.88)), o_4515);
OpSetK(g3_4449, ((V)(((b_4524 > 0.45) ? 0D : ((b_4524 > 0.12) ? 1D : 2D)))), 0, Call(polyW_18, V.Undef, Q_4525));
gs_4450.V(Call(polyW_18, V.Undef, InvokeC(Q_4525, "map", ref _ic[1175], FnTup((V _arrowThis4533, int _argc4526, V q_4532, V _a4529, V _a4530, V _a4531, V[] _rest4527) => {
return new Tup(Add(GetIdx(q_4532, 0D), ((V)(dx_4451))), Add(GetIdx(q_4532, 1D), ((V)(dy_4452))));
}, 1, "", true))));
return default;
}, 1, "", true));
InvokeC(GetC(B_4438, "GT", ref _ic[1178]), "forEach", ref _ic[1179], Fn((V _arrowThis4542, int _argc4534, V e_4540, V i_4541, V _a4538, V _a4539, V[] _rest4535) => {
return Call(set_4440, V.Undef, e_4540, ((V)("d")), (GetK(g3_4449, i_4541) is var _t4543 && Truthy(_t4543) ? _t4543 : ((V)("M0 0"))));
}, 2, "", true));
Call(set_4440, V.Undef, GetC(B_4438, "GSH", ref _ic[1180]), ((V)("d")), (((V)(gs_4450.Str)) is var _t4544 && Truthy(_t4544) ? _t4544 : ((V)("M0 0"))));
sd_4453 = new JsStrBuf("");
InvokeC(GetC(B_4438, "SS", ref _ic[1181]), "forEach", ref _ic[1182], Fn((V _arrowThis4558, int _argc4545, V _a4547, V _a4548, V _a4549, V _a4550, V[] _rest4546) => {
double sf_4559 = 0;
double cf_4560 = 0;
V r_4561 = default;
V c_4562 = default;
V f_4553 = default;
V y_4555 = default;
V o_4557 = default;
{ V _t4551 = ListOf(_a4547);
{ V _t4552 = GetIdx(_t4551, 0D);
f_4553 = _t4552; }
{ V _t4554 = GetIdx(_t4551, 1D);
y_4555 = _t4554; }
{ V _t4556 = GetIdx(_t4551, 2D);
o_4557 = _t4556; }
}
sf_4559 = FdLibm.Sin(ToNum(f_4553));
cf_4560 = FdLibm.Cos(ToNum(f_4553));
r_4561 = Add(Call(rT_4443, V.Undef, y_4555), ((V)(0.5)));
c_4562 = Arr(((V)((50D + (ToNum(r_4561) * sf_4559)))), y_4555, ((V)((ToNum(r_4561) * cf_4560))));
if (LtN(Invoke(W_4441, "F", GetIdx(c_4562, 0D), GetIdx(c_4562, 1D), GetIdx(c_4562, 2D), ((V)(sf_4559)), ((V)(0D)), ((V)(cf_4560))), 0.06)) {
return default;
}
sd_4453.V(Call(oval_4448, V.Undef, c_4562, Arr(((V)(cf_4560)), ((V)(0D)), ((V)((-sf_4559)))), Arr(((V)(0D)), ((V)(1D)), ((V)(0D))), ((V)(1.15)), ((V)(0.55)), o_4557));
return default;
}, 1, "", true));
Call(set_4440, V.Undef, GetC(B_4438, "ses", ref _ic[1183]), ((V)("d")), (((V)(sd_4453.Str)) is var _t4563 && Truthy(_t4563) ? _t4563 : ((V)("M0 0"))));
ring_4454 = Fn((V _arrowThis4573, int _argc4564, V r_4570, V y_4571, V n_4572, V _a4569, V[] _rest4565) => {
return Array_from(NewObj(1).Put("length", n_4572).V, Fn((V _arrowThis4582, int _argc4574, V __4580, V k_4581, V _a4578, V _a4579, V[] _rest4575) => {
double f_4583 = 0;
f_4583 = ((ToNum(k_4581) / ToNum(n_4572)) * TAU_9);
return Call(P_4442, V.Undef, ((V)((50D + (ToNum(r_4570) * FdLibm.Sin(f_4583))))), y_4571, ((V)((ToNum(r_4570) * FdLibm.Cos(f_4583)))));
return default;
}, 2, "", true));
}, 3, "", true);
Call(set_4440, V.Undef, GetC(B_4438, "top", ref _ic[1184]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_4454, V.Undef, GetC(B_4438, "R0", ref _ic[1185]), YT_4445, ((V)(48D)))));
TP_4455 = Fn((V _arrowThis4593, int _argc4584, V x_4590, V z_4591, V h_4592, V _a4589, V[] _rest4585) => {
return Call(P_4442, V.Undef, x_4590, ((V)((ToNum(YT_4445) - ToNum((h_4592 is var _t4594 && Truthy(_t4594) ? _t4594 : ((V)(0D))))))), z_4591);
}, 3, "", true);
tg_4456 = new JsStrBuf("");
ts_4457 = new JsStrBuf("");
InvokeC(GetC(B_4438, "TG", ref _ic[1186]), "forEach", ref _ic[1187], Fn((V _arrowThis4608, int _argc4595, V _a4597, V _a4598, V _a4599, V _a4600, V[] _rest4596) => {
V r_4603 = default;
V f_4605 = default;
V o_4607 = default;
{ V _t4601 = ListOf(_a4597);
{ V _t4602 = GetIdx(_t4601, 0D);
r_4603 = _t4602; }
{ V _t4604 = GetIdx(_t4601, 1D);
f_4605 = _t4604; }
{ V _t4606 = GetIdx(_t4601, 2D);
o_4607 = _t4606; }
}
tg_4456.V(Call(oval_4448, V.Undef, Arr(((V)((50D + (ToNum(r_4603) * FdLibm.Sin(ToNum(f_4605)))))), ((V)((ToNum(YT_4445) - 0.12))), ((V)((ToNum(r_4603) * FdLibm.Cos(ToNum(f_4605)))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(1.65)), ((V)(0.8)), o_4607));
return default;
}, 1, "", true));
InvokeC(GetC(B_4438, "TS", ref _ic[1188]), "forEach", ref _ic[1189], Fn((V _arrowThis4622, int _argc4609, V _a4611, V _a4612, V _a4613, V _a4614, V[] _rest4610) => {
V r_4617 = default;
V f_4619 = default;
V o_4621 = default;
{ V _t4615 = ListOf(_a4611);
{ V _t4616 = GetIdx(_t4615, 0D);
r_4617 = _t4616; }
{ V _t4618 = GetIdx(_t4615, 1D);
f_4619 = _t4618; }
{ V _t4620 = GetIdx(_t4615, 2D);
o_4621 = _t4620; }
}
ts_4457.V(Call(oval_4448, V.Undef, Arr(((V)((50D + (ToNum(r_4617) * FdLibm.Sin(ToNum(f_4619)))))), ((V)((ToNum(YT_4445) - 0.14))), ((V)((ToNum(r_4617) * FdLibm.Cos(ToNum(f_4619)))))), Arr(((V)(1D)), ((V)(0D)), ((V)(0D))), Arr(((V)(0D)), ((V)(0D)), ((V)(1D))), ((V)(1.15)), ((V)(0.55)), o_4621));
return default;
}, 1, "", true));
Call(set_4440, V.Undef, GetC(B_4438, "tgr", ref _ic[1190]), ((V)("d")), ((V)(tg_4456.Str)));
Call(set_4440, V.Undef, GetC(B_4438, "tse", ref _ic[1191]), ((V)("d")), ((V)(ts_4457.Str)));
Call(set_4440, V.Undef, GetC(B_4438, "nori", ref _ic[1192]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(B_4438, "NO", ref _ic[1193]), "map", ref _ic[1194], Fn((V _arrowThis4634, int _argc4623, V _a4625, V _a4626, V _a4627, V _a4628, V[] _rest4624) => {
V x_4631 = default;
V z_4633 = default;
{ V _t4629 = ListOf(_a4625);
{ V _t4630 = GetIdx(_t4629, 0D);
x_4631 = _t4630; }
{ V _t4632 = GetIdx(_t4629, 1D);
z_4633 = _t4632; }
}
return Call(TP_4455, V.Undef, x_4631, z_4633, ((V)(0.05)));
}, 1, "", true))));
Call(set_4440, V.Undef, GetC(B_4438, "bedE", ref _ic[1195]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(B_4438, "BD", ref _ic[1196]), "map", ref _ic[1197], Fn((V _arrowThis4646, int _argc4635, V _a4637, V _a4638, V _a4639, V _a4640, V[] _rest4636) => {
V x_4643 = default;
V z_4645 = default;
{ V _t4641 = ListOf(_a4637);
{ V _t4642 = GetIdx(_t4641, 0D);
x_4643 = _t4642; }
{ V _t4644 = GetIdx(_t4641, 1D);
z_4645 = _t4644; }
}
return Call(TP_4455, V.Undef, x_4643, z_4645, ((V)(0.08)));
}, 1, "", true))));
L_4458 = InvokeC(InvokeC(GetC(B_4438, "PC", ref _ic[1237]), "map", ref _ic[1238], Fn((V _arrowThis4664, int _argc4656, V p_4662, V i_4663, V _a4660, V _a4661, V[] _rest4657) => {
double h_4665 = 0;
double sw_4666 = 0;
V bot_4667 = default;
V tp_4668 = default;
V td_4669 = default;
double cx_4670 = 0;
double cz_4671 = 0;
h_4665 = ((ToNum(GetC(p_4662, "h", ref _ic[1200])) * (1D + (ToNum(veg_4444) * 0.6))) + ((ToNum(veg_4444) * 1.2) * Max(0D, FdLibm.Sin(((ToNum(GetC(D_4439, "ts", ref _ic[1201])) * 9D) + (ToNum(i_4663) * 1.7))))));
sw_4666 = ((ToNum(GetC(D_4439, "ox", ref _ic[1202])) * 0.06) + ((ToNum(veg_4444) * FdLibm.Sin(ToNum(Add(((V)((ToNum(GetC(D_4439, "ts", ref _ic[1203])) * 11D))), i_4663)))) * 0.5));
bot_4667 = InvokeC(GetC(p_4662, "Q", ref _ic[1204]), "map", ref _ic[1205], Fn((V _arrowThis4683, int _argc4672, V _a4674, V _a4675, V _a4676, V _a4677, V[] _rest4673) => {
V x_4680 = default;
V z_4682 = default;
{ V _t4678 = ListOf(_a4674);
{ V _t4679 = GetIdx(_t4678, 0D);
x_4680 = _t4679; }
{ V _t4681 = GetIdx(_t4678, 1D);
z_4682 = _t4681; }
}
return Call(TP_4455, V.Undef, x_4680, z_4682, ((V)(0.1)));
}, 1, "", true));
tp_4668 = InvokeC(GetC(p_4662, "Q", ref _ic[1206]), "map", ref _ic[1207], Fn((V _arrowThis4695, int _argc4684, V _a4686, V _a4687, V _a4688, V _a4689, V[] _rest4685) => {
V x_4692 = default;
V z_4694 = default;
{ V _t4690 = ListOf(_a4686);
{ V _t4691 = GetIdx(_t4690, 0D);
x_4692 = _t4691; }
{ V _t4693 = GetIdx(_t4690, 1D);
z_4694 = _t4693; }
}
return Call(TP_4455, V.Undef, Add(x_4692, ((V)(sw_4666))), z_4694, ((V)(h_4665)));
}, 1, "", true));
Call(set_4440, V.Undef, GetC(p_4662, "sdE", ref _ic[1208]), ((V)("d")), InvokeC(D_4439, "hull", ref _ic[1210], InvokeC(bot_4667, "concat", ref _ic[1209], tp_4668)));
td_4669 = Call(polyW_18, V.Undef, tp_4668);
Call(set_4440, V.Undef, GetC(p_4662, "e", ref _ic[1211]), ((V)("d")), td_4669);
if (SEqS(GetC(p_4662, "n", ref _ic[1212]), "s")) {
Call(set_4440, V.Undef, GetC(GetC(B_4438, "scl", ref _ic[1213]), "p", ref _ic[1214]), ((V)("d")), td_4669);
Call(set_4440, V.Undef, GetC(GetC(p_4662, "ex", ref _ic[1215]), "firstChild", ref _ic[1216]), ((V)("d")), InvokeC(InvokeC(Arr(((V)(37.5)), ((V)(46.5))), "map", ref _ic[1219], Fn((V _arrowThis4703, int _argc4696, V x0_4702, V _a4699, V _a4700, V _a4701, V[] _rest4697) => {
return ((V)(JsStrBuf.Begin().S("M").V(InvokeC(Array_from(NewObj(1).Put("length", ((V)(12D))).V, Fn((V _arrowThis4712, int _argc4704, V __4710, V k_4711, V _a4708, V _a4709, V[] _rest4705) => {
V q_4713 = default;
q_4713 = InvokeC(B_4438, "SM", ref _ic[1217], Add(x0_4702, ((V)((ToNum(k_4711) * 1.05)))), ((V)(((-14.5) + (ToNum(k_4711) * 1.45)))));
return Call(pt_15, V.Undef, Call(TP_4455, V.Undef, Add(GetIdx(q_4713, 0D), ((V)(sw_4666))), GetIdx(q_4713, 1D), ((V)((h_4665 + 0.02)))));
return default;
}, 2, "", true)), "join", ref _ic[1218], ((V)("L")))).End()));
}, 1, "", true)), "join", ref _ic[1220], ((V)(""))));
} else {
Call(set_4440, V.Undef, GetC(p_4662, "ex", ref _ic[1221]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(GetC(p_4662, "QI", ref _ic[1222]), "map", ref _ic[1223], Fn((V _arrowThis4725, int _argc4714, V _a4716, V _a4717, V _a4718, V _a4719, V[] _rest4715) => {
V x_4722 = default;
V z_4724 = default;
{ V _t4720 = ListOf(_a4716);
{ V _t4721 = GetIdx(_t4720, 0D);
x_4722 = _t4721; }
{ V _t4723 = GetIdx(_t4720, 1D);
z_4724 = _t4723; }
}
return Call(TP_4455, V.Undef, Add(x_4722, ((V)(sw_4666))), z_4724, ((V)((h_4665 + 0.02))));
}, 1, "", true))));
}
cx_4670 = (ToNum(InvokeC(GetC(p_4662, "Q", ref _ic[1224]), "reduce", ref _ic[1225], Fn((V _arrowThis4734, int _argc4726, V s_4732, V q_4733, V _a4730, V _a4731, V[] _rest4727) => {
return Add(s_4732, GetIdx(q_4733, 0D));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(GetC(p_4662, "Q", ref _ic[1226]), "length", ref _ic[1227])));
cz_4671 = (ToNum(InvokeC(GetC(p_4662, "Q", ref _ic[1228]), "reduce", ref _ic[1229], Fn((V _arrowThis4743, int _argc4735, V s_4741, V q_4742, V _a4739, V _a4740, V[] _rest4736) => {
return Add(s_4741, GetIdx(q_4742, 1D));
}, 2, "", true), ((V)(0D)))) / ToNum(GetC(GetC(p_4662, "Q", ref _ic[1230]), "length", ref _ic[1231])));
return NewObj(4).Put("id", GetC(p_4662, "id", ref _ic[1232])).Put("e", GetC(p_4662, "sdE", ref _ic[1233])).Put("ex", Arr(GetC(p_4662, "e", ref _ic[1234]), GetC(p_4662, "ex", ref _ic[1235]))).Put("z", InvokeC(W_4441, "Z", ref _ic[1236], ((V)(cx_4670)), ((V)((ToNum(YT_4445) - (h_4665 / 2D)))), ((V)(cz_4671)))).V;
return default;
}, 2, "", true)), "sort", ref _ic[1239], Fn((V _arrowThis4655, int _argc4647, V a_4653, V b_4654, V _a4651, V _a4652, V[] _rest4648) => {
return ((V)((ToNum(GetC(a_4653, "z", ref _ic[1198])) - ToNum(GetC(b_4654, "z", ref _ic[1199])))));
}, 2, "", true));
ord_4459 = Arr();
InvokeC(L_4458, "forEach", ref _ic[1245], Fn((V _arrowThis4751, int _argc4744, V l_4750, V _a4747, V _a4748, V _a4749, V[] _rest4745) => {
InvokeC(ord_4459, "push", ref _ic[1240], l_4750);
InvokeC(GetC(l_4750, "ex", ref _ic[1243]), "forEach", ref _ic[1244], Fn((V _arrowThis4760, int _argc4752, V e_4758, V j_4759, V _a4756, V _a4757, V[] _rest4753) => {
return InvokeC(ord_4459, "push", ref _ic[1242], NewObj(2).Put("id", ((V)(JsStrBuf.Begin().V(GetC(l_4750, "id", ref _ic[1241])).S("x").V(j_4759).End()))).Put("e", e_4758).V);
}, 2, "", true));
return default;
}, 1, "", true));
InvokeC(SN_43, "order", ref _ic[1247], GetC(B_4438, "VG", ref _ic[1246]), ord_4459);
return default;
}, 2, "draw", false)).V);
Set(MODELS_42, "noodle", NewObj(2).Put("setup", Fn((V _self4761, int _argc4762, V S_4768, V _a4765, V _a4766, V _a4767, V[] _rest4763) => {
double EL_4769 = 0;
V O_4770 = default;
V sid_4771 = default;
V PR_4772 = default;
V Y0_4773 = default;
V Y1_4774 = default;
V rT_4775 = default;
V hid_4776 = default;
V bro_4777 = default;
V BF_4778 = default;
V sk0_4779 = default;
V CK_4780 = default;
V sh_4781 = default;
V bd_4782 = default;
V rm_4783 = default;
V rimB_4784 = default;
V rimI_4785 = default;
V broth_4786 = default;
V FG_4787 = default;
V TG_4788 = default;
V rimF_4789 = default;
V rimL_4790 = default;
V FL_4791 = default;
V box_4792 = default;
V SP_4793 = default;
V hp_4794 = default;
V NS_4795 = default;
V SG_4796 = default;
V hang_4797 = default;
V hang2_4798 = default;
V ck_4799 = default;
V sticks_4800 = default;
if (_self4761.IsNullish) _self4761 = GlobalV;
EL_4769 = 0.178;
O_4770 = InvokeC(S_4768, "outline", ref _ic[1249], GetC(S_4768, "sk", ref _ic[1248]), ((V)(96D)));
sid_4771 = Fn((V _arrowThis4808, int _argc4801, V q_4807, V _a4804, V _a4805, V _a4806, V[] _rest4802) => {
V g_4809 = default;
g_4809 = (GetC(GetC(q_4807, "e", ref _ic[1250]), "closest", ref _ic[1251]) is var _t4810 && !Truthy(_t4810) ? _t4810 : InvokeC(GetC(q_4807, "e", ref _ic[1252]), "closest", ref _ic[1253], ((V)("[data-s]"))));
return (Truthy(g_4809) ? InvokeC(g_4809, "getAttribute", ref _ic[1254], ((V)("data-s"))) : ((V)("")));
return default;
}, 1, "", true);
PR_4772 = Arr();
{
double ys_4811 = 0;
ys_4811 = 46D;
while (true) {
if (!((ys_4811 <= 86.6))) break;
V r_4813 = default;
r_4813 = Call(halfW_38, V.Undef, O_4770, ((V)(ys_4811)));
if (GtN(r_4813, 0.5)) {
InvokeC(PR_4772, "push", ref _ic[1255], Arr(((V)((ys_4811 + (EL_4769 * ToNum(r_4813))))), r_4813));
}
ys_4811 = (ys_4811 + 0.4);
}
}
InvokeC(PR_4772, "sort", ref _ic[1256], Fn((V _arrowThis4822, int _argc4814, V p_4820, V q_4821, V _a4818, V _a4819, V[] _rest4815) => {
return ((V)((ToNum(GetIdx(p_4820, 0D)) - ToNum(GetIdx(q_4821, 0D)))));
}, 2, "", true));
Y0_4773 = GetIdx(GetIdx(PR_4772, 0D), 0D);
Y1_4774 = GetIdx(GetIdx(PR_4772, (ToNum(GetC(PR_4772, "length", ref _ic[1257])) - 1D)), 0D);
rT_4775 = Fn((V _arrowThis4830, int _argc4823, V y_4829, V _a4826, V _a4827, V _a4828, V[] _rest4824) => {
double i_4831 = 0;
V p_4832 = default;
V q_4833 = default;
double t_4834 = 0;
y_4829 = Call(clamp_12, V.Undef, y_4829, Y0_4773, Y1_4774);
i_4831 = 1D;
while (((i_4831 < (ToNum(GetC(PR_4772, "length", ref _ic[1258])) - 1D)) && Lt(GetIdx(GetIdx(PR_4772, i_4831), 0D), y_4829))) {
i_4831++;
}
p_4832 = GetIdx(PR_4772, (i_4831 - 1D));
q_4833 = GetIdx(PR_4772, i_4831);
t_4834 = (Gt(GetIdx(q_4833, 0D), GetIdx(p_4832, 0D)) ? ((ToNum(y_4829) - ToNum(GetIdx(p_4832, 0D))) / (ToNum(GetIdx(q_4833, 0D)) - ToNum(GetIdx(p_4832, 0D)))) : 0D);
return Add(GetIdx(p_4832, 1D), ((V)(((ToNum(GetIdx(q_4833, 1D)) - ToNum(GetIdx(p_4832, 1D))) * t_4834))));
return default;
}, 1, "", true);
hid_4776 = InvokeC(S_4768, "hide", ref _ic[1262], Fn((V _arrowThis4842, int _argc4835, V q_4841, V _a4838, V _a4839, V _a4840, V[] _rest4836) => {
return ((GetC(q_4841, "inBody", ref _ic[1259]) is var _t4843 && !Truthy(_t4843) ? _t4843 : InvokeC(S_4768, "dk", ref _ic[1260], q_4841, ((V)("top")))) is var _t4844 && !Truthy(_t4844) ? _t4844 : InvokeC(Arr(((V)("rim")), ((V)("broth")), ((V)("lip")), ((V)("sticks"))), "includes", ref _ic[1261], Call(sid_4771, V.Undef, q_4841)));
}, 1, "", true));
bro_4777 = InvokeC(hid_4776, "find", ref _ic[1263], Fn((V _arrowThis4852, int _argc4845, V q_4851, V _a4848, V _a4849, V _a4850, V[] _rest4846) => {
return (SEqS(Call(sid_4771, V.Undef, q_4851), "broth") ? V.True : V.False);
}, 1, "", true));
BF_4778 = (Truthy(bro_4777) ? InvokeC(S_4768, "f", ref _ic[1264], bro_4777) : ((V)("#efb35c")));
sk0_4779 = InvokeC(hid_4776, "find", ref _ic[1265], Fn((V _arrowThis4860, int _argc4853, V q_4859, V _a4856, V _a4857, V _a4858, V[] _rest4854) => {
return (SEqS(Call(sid_4771, V.Undef, q_4859), "sticks") ? V.True : V.False);
}, 1, "", true));
CK_4780 = (Truthy(sk0_4779) ? InvokeC(S_4768, "f", ref _ic[1266], sk0_4779) : ((V)("#d9a868")));
InvokeC(S_4768, "hide", ref _ic[1271], Fn((V _arrowThis4868, int _argc4861, V q_4867, V _a4864, V _a4865, V _a4866, V[] _rest4862) => {
return ((GetC(q_4867, "inBody", ref _ic[1267]) is var _t4869 && !Truthy(_t4869) ? _t4869 : (!(Truthy(InvokeC(S_4768, "dk", ref _ic[1268], q_4867))) ? V.True : V.False)) is var _t4870 && !Truthy(_t4870) ? _t4870 : ((SEqS(InvokeC(S_4768, "f", ref _ic[1269], q_4867), "#e2402e") || SEqS(InvokeC(S_4768, "s", ref _ic[1270], q_4867), "#e2402e")) ? V.True : V.False));
}, 1, "", true));
sh_4781 = InvokeC(S_4768, "path", ref _ic[1273], NewObj(1).Put("fill", InvokeC(S_4768, "lgrad", ref _ic[1272], ((V)("ndsh")), Arr(Arr(((V)(0D)), ((V)("#8a7a66")), ((V)(0.3))), Arr(((V)(0.15)), ((V)("#8a7a66")), ((V)(0.06))), Arr(((V)(0.3)), ((V)("#ffffff")), ((V)(0.4))), Arr(((V)(0.46)), ((V)("#ffffff")), ((V)(0D))), Arr(((V)(0.76)), ((V)("#6a5a46")), ((V)(0.05))), Arr(((V)(1D)), ((V)("#6a5a46")), ((V)(0.34)))))).V);
bd_4782 = InvokeC(S_4768, "path", ref _ic[1274], NewObj(1).Put("fill", ((V)("#e2402e"))).V);
rm_4783 = InvokeC(S_4768, "path", ref _ic[1275], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#e2402e"))).Put("stroke-width", ((V)(1D))).Put("stroke-linejoin", ((V)("round"))).Put("stroke-linecap", ((V)("round"))).V);
rimB_4784 = InvokeC(S_4768, "path", ref _ic[1276], NewObj(1).Put("fill", ((V)("#fbf3e6"))).V);
rimI_4785 = InvokeC(S_4768, "path", ref _ic[1277], NewObj(1).Put("fill", ((V)("#efe4d2"))).V);
broth_4786 = InvokeC(S_4768, "path", ref _ic[1278], NewObj(1).Put("fill", BF_4778).V);
FG_4787 = InvokeC(S_4768, "g", ref _ic[1279]);
TG_4788 = InvokeC(S_4768, "g", ref _ic[1280]);
rimF_4789 = InvokeC(S_4768, "path", ref _ic[1281], NewObj(1).Put("fill", ((V)("#fbf3e6"))).V);
rimL_4790 = InvokeC(S_4768, "path", ref _ic[1282], NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(0.8))).Put("opacity", ((V)(0.8))).V);
FL_4791 = InvokeC(S_4768, "decals", ref _ic[1284], Fn((V _arrowThis4878, int _argc4871, V q_4877, V _a4874, V _a4875, V _a4876, V[] _rest4872) => {
return (GetC(q_4877, "inBody", ref _ic[1283]) is var _t4879 && !Truthy(_t4879) ? _t4879 : (SEqS(Call(sid_4771, V.Undef, q_4877), "flat") ? V.True : V.False));
}, 1, "", true), FG_4787);
box_4792 = Fn((V _arrowThis4887, int _argc4880, V D__4886, V _a4883, V _a4884, V _a4885, V[] _rest4881) => {
V x0_4888 = default;
V x1_4889 = default;
V y0_4890 = default;
V y1_4891 = default;
x0_4888 = ((V)(1000000000D));
x1_4889 = ((V)((-1000000000D)));
y0_4890 = ((V)(1000000000D));
y1_4891 = ((V)((-1000000000D)));
InvokeC(D__4886, "forEach", ref _ic[1288], Fn((V _arrowThis4899, int _argc4892, V o_4898, V _a4895, V _a4896, V _a4897, V[] _rest4893) => {
return InvokeC(GetC(o_4898, "L", ref _ic[1286]), "forEach", ref _ic[1287], Fn((V _arrowThis4907, int _argc4900, V L_4906, V _a4903, V _a4904, V _a4905, V[] _rest4901) => {
return InvokeC(L_4906, "forEach", ref _ic[1285], Fn((V _arrowThis4915, int _argc4908, V p_4914, V _a4911, V _a4912, V _a4913, V[] _rest4909) => {
if (Lt(GetIdx(p_4914, 0D), x0_4888)) {
x0_4888 = GetIdx(p_4914, 0D);
}
if (Gt(GetIdx(p_4914, 0D), x1_4889)) {
x1_4889 = GetIdx(p_4914, 0D);
}
if (Lt(GetIdx(p_4914, 1D), y0_4890)) {
y0_4890 = GetIdx(p_4914, 1D);
}
if (Gt(GetIdx(p_4914, 1D), y1_4891)) {
y1_4891 = GetIdx(p_4914, 1D);
}
return default;
}, 1, "", true));
}, 1, "", true));
}, 1, "", true));
return NewObj(4).Put("x0", x0_4888).Put("x1", x1_4889).Put("y0", y0_4890).Put("y1", y1_4891).V;
return default;
}, 1, "", true);
SP_4793 = InvokeC(Arr(((V)("chashu")), ((V)("heap")), ((V)("egg")), ((V)("nar1")), ((V)("nar2"))), "map", ref _ic[1296], Fn((V _arrowThis4923, int _argc4916, V n_4922, V _a4919, V _a4920, V _a4921, V[] _rest4917) => {
V g_4924 = default;
V D__4925 = default;
V b_4926 = default;
double h_4927 = 0;
g_4924 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, TG_4788);
D__4925 = InvokeC(S_4768, "decals", ref _ic[1290], Fn((V _arrowThis4935, int _argc4928, V q_4934, V _a4931, V _a4932, V _a4933, V[] _rest4929) => {
return (GetC(q_4934, "inBody", ref _ic[1289]) is var _t4936 && !Truthy(_t4936) ? _t4936 : (SEq(Call(sid_4771, V.Undef, q_4934), n_4922) ? V.True : V.False));
}, 1, "", true), g_4924);
b_4926 = Call(box_4792, V.Undef, D__4925);
h_4927 = (ToNum(GetC(b_4926, "y1", ref _ic[1291])) - ToNum(GetC(b_4926, "y0", ref _ic[1292])));
return NewObj(6).Put("n", n_4922).Put("g", g_4924).Put("D", D__4925).Put("ax", ((V)((ToNum(Add(GetC(b_4926, "x0", ref _ic[1293]), GetC(b_4926, "x1", ref _ic[1294]))) / 2D)))).Put("ay", ((V)((ToNum(GetC(b_4926, "y1", ref _ic[1295])) - Min(2.2, (h_4927 * 0.3)))))).Put("lag", ((V)((SEqS(n_4922, "heap") ? 1D : 0.5)))).V;
return default;
}, 1, "", true));
hp_4794 = InvokeC(SP_4793, "find", ref _ic[1298], Fn((V _arrowThis4944, int _argc4937, V o_4943, V _a4940, V _a4941, V _a4942, V[] _rest4938) => {
return (SEqS(GetC(o_4943, "n", ref _ic[1297]), "heap") ? V.True : V.False);
}, 1, "", true));
Set(hp_4794, "sl", InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[1300], Fn((V _arrowThis4951, int _argc4945, V _a4947, V _a4948, V _a4949, V _a4950, V[] _rest4946) => {
return Call(el_14, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#b07c22"))).Put("stroke-width", ((V)(2.2))).Put("stroke-linecap", ((V)("round"))).V, GetC(hp_4794, "g", ref _ic[1299]));
}, 0, "", true)));
Set(hp_4794, "sl2", InvokeC(Arr(((V)(0D)), ((V)(1D)), ((V)(2D))), "map", ref _ic[1302], Fn((V _arrowThis4958, int _argc4952, V _a4954, V _a4955, V _a4956, V _a4957, V[] _rest4953) => {
return Call(el_14, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffd65e"))).Put("stroke-width", ((V)(1.5))).Put("stroke-linecap", ((V)("round"))).V, GetC(hp_4794, "g", ref _ic[1301]));
}, 0, "", true)));
NS_4795 = InvokeC(Arr(((V)("nori1")), ((V)("nori2"))), "map", ref _ic[1308], Fn((V _arrowThis4966, int _argc4959, V n_4965, V _a4962, V _a4963, V _a4964, V[] _rest4960) => {
V g_4967 = default;
V D__4968 = default;
V b_4969 = default;
g_4967 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, TG_4788);
D__4968 = InvokeC(S_4768, "decals", ref _ic[1304], Fn((V _arrowThis4977, int _argc4970, V q_4976, V _a4973, V _a4974, V _a4975, V[] _rest4971) => {
return (GetC(q_4976, "inBody", ref _ic[1303]) is var _t4978 && !Truthy(_t4978) ? _t4978 : (SEq(Call(sid_4771, V.Undef, q_4976), n_4965) ? V.True : V.False));
}, 1, "", true), g_4967);
b_4969 = Call(box_4792, V.Undef, D__4968);
return NewObj(5).Put("n", n_4965).Put("g", g_4967).Put("D", D__4968).Put("yb", ((V)((ToNum(GetC(b_4969, "y1", ref _ic[1305])) - 0.6)))).Put("cx", ((V)((ToNum(Add(GetC(b_4969, "x0", ref _ic[1306]), GetC(b_4969, "x1", ref _ic[1307]))) / 2D)))).V;
return default;
}, 1, "", true));
SG_4796 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, TG_4788);
hang_4797 = Call(el_14, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#b07c22"))).Put("stroke-width", ((V)(2.2))).Put("stroke-linecap", ((V)("round"))).V, SG_4796);
hang2_4798 = Call(el_14, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffd65e"))).Put("stroke-width", ((V)(1.5))).Put("stroke-linecap", ((V)("round"))).V, SG_4796);
ck_4799 = InvokeC(S_4768, "lgrad", ref _ic[1309], ((V)("ndck")), Arr(Arr(((V)(0D)), ((V)("#f4d6a4"))), Arr(((V)(0.5)), ((V)("#d9a868"))), Arr(((V)(1D)), ((V)("#a87a44")))), NewObj(4).Put("x1", ((V)(0D))).Put("y1", ((V)(0D))).Put("x2", ((V)(0D))).Put("y2", ((V)(1D))).V);
sticks_4800 = InvokeC(Arr(((V)(0D)), ((V)(1D))), "map", ref _ic[1311], Fn((V _arrowThis4985, int _argc4979, V _a4981, V _a4982, V _a4983, V _a4984, V[] _rest4980) => {
return Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", (Truthy(InvokeC(CK_4780, "startsWith", ref _ic[1310], ((V)("url")))) ? ck_4799 : CK_4780)).V, SG_4796);
}, 0, "", true));
return NewObj(29).Put("EL", ((V)(EL_4769))).Put("O", O_4770).Put("rT", rT_4775).Put("Y0", Y0_4773).Put("Y1", Y1_4774).Put("YR", Y0_4773).Put("YB", Add(Y0_4773, ((V)(0.3)))).Put("R0", Call(rT_4775, V.Undef, Y0_4773)).Put("sh", sh_4781).Put("bd", bd_4782).Put("rm", rm_4783).Put("rimB", rimB_4784).Put("rimI", rimI_4785).Put("broth", broth_4786).Put("FG", FG_4787).Put("TG", TG_4788).Put("rimF", rimF_4789).Put("rimL", rimL_4790).Put("FL", FL_4791).Put("SP", SP_4793).Put("NS", NS_4795).Put("SG", SG_4796).Put("hang", hang_4797).Put("hang2", hang2_4798).Put("sticks", sticks_4800).Put("rx", ((V)(34D))).Put("ya", ((V)(55D))).Put("yb", ((V)(86D))).Put("zE", Fn((V _arrowThis4994, int _argc4986, V dx_4992, V dy_4993, V _a4990, V _a4991, V[] _rest4987) => {
V r_4995 = default;
r_4995 = Call(rT_4775, V.Undef, Add(GetC(S_4768, "HY", ref _ic[1312]), dy_4993));
return ((V)((System.Math.Sqrt(Max(0D, ((ToNum(r_4995) * ToNum(r_4995)) - (ToNum(dx_4992) * ToNum(dx_4992))))) + 0.3)));
return default;
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self4996, int _argc4997, V B_5003, V D_5004, V _a5001, V _a5002, V[] _rest4998) => {
V Z3_5005 = default;
V set_5006 = default;
V EL_5007 = default;
V rT_5008 = default;
V YR_5009 = default;
V YB_5010 = default;
V R0_5011 = default;
V PE_5012 = default;
V slurp_5013 = default;
V lid_5014 = default;
V ts_5015 = default;
V RP_5016 = default;
V ring_5017 = default;
V hp_5018 = default;
V A_5019 = default;
double yS_5020 = 0;
double hS_5021 = 0;
V rS_5022 = default;
double nS_5023 = 0;
double wS_5024 = 0;
double q_5025 = 0;
V SPI_5026 = default;
JsStrBuf rd_5027 = null;
V zOf_5028 = default;
V L_5029 = default;
V zt_5030 = default;
double ze_5031 = 0;
double lf_5032 = 0;
double dp_5033 = 0;
V T_5034 = default;
V E_5035 = default;
V tips_5036 = default;
JsStrBuf hd_5037 = null;
V FA_5038 = default;
if (_self4996.IsNullish) _self4996 = GlobalV;
{ V _t5039 = D_5004;
if (_t5039.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5039));
{ V _t5040 = Get(_t5039, "Z3");
Z3_5005 = _t5040; }
{ V _t5041 = Get(_t5039, "set");
set_5006 = _t5041; } }
{ V _t5042 = B_5003;
if (_t5042.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5042));
{ V _t5043 = Get(_t5042, "EL");
EL_5007 = _t5043; }
{ V _t5044 = Get(_t5042, "rT");
rT_5008 = _t5044; }
{ V _t5045 = Get(_t5042, "YR");
YR_5009 = _t5045; }
{ V _t5046 = Get(_t5042, "YB");
YB_5010 = _t5046; }
{ V _t5047 = Get(_t5042, "R0");
R0_5011 = _t5047; } }
PE_5012 = Call(PEf_48, V.Undef, D_5004, EL_5007, rT_5008);
slurp_5013 = Call(clamp_12, V.Undef, InvokeC(D_5004, "bv", ref _ic[1314], ((V)("slurp"))), ((V)(0D)), ((V)(1.2)));
lid_5014 = Call(clamp_12, V.Undef, InvokeC(D_5004, "bv", ref _ic[1316], ((V)("lid"))), ((V)((-1D))), ((V)(1.2)));
ts_5015 = GetC(D_5004, "ts", ref _ic[1317]);
RP_5016 = Fn((V _arrowThis5057, int _argc5048, V r_5054, V y_5055, V f_5056, V _a5053, V[] _rest5049) => {
return Call(PE_5012, V.Undef, ((V)((50D + (ToNum(r_5054) * FdLibm.Sin(ToNum(f_5056)))))), y_5055, ((V)((ToNum(r_5054) * FdLibm.Cos(ToNum(f_5056))))));
}, 3, "", true);
ring_5017 = Fn((V _arrowThis5067, int _argc5058, V r_5064, V y_5065, V n_5066, V _a5063, V[] _rest5059) => {
return Array_from(NewObj(1).Put("length", n_5066).V, Fn((V _arrowThis5076, int _argc5068, V __5074, V i_5075, V _a5072, V _a5073, V[] _rest5069) => {
return Call(RP_5016, V.Undef, r_5064, y_5065, ((V)(((ToNum(i_5075) / ToNum(n_5066)) * TAU_9))));
}, 2, "", true));
}, 3, "", true);
hp_5018 = Arr();
{
double i_5077 = 0;
i_5077 = 0D;
while (true) {
if (!((i_5077 <= 16D))) break;
V y_5079 = default;
y_5079 = Add(GetC(B_5003, "Y0", ref _ic[1318]), ((V)((((ToNum(GetC(B_5003, "Y1", ref _ic[1319])) - ToNum(GetC(B_5003, "Y0", ref _ic[1320]))) * i_5077) / 16D))));
InvokeC(Call(ring_5017, V.Undef, Call(rT_5008, V.Undef, y_5079), y_5079, ((V)(28D))), "forEach", ref _ic[1322], Fn((V _arrowThis5087, int _argc5080, V p_5086, V _a5083, V _a5084, V _a5085, V[] _rest5081) => {
return InvokeC(hp_5018, "push", ref _ic[1321], p_5086);
}, 1, "", true));
i_5077++;
}
}
Set(B_5003, "d", InvokeC(D_5004, "hull", ref _ic[1323], hp_5018));
Call(set_5006, V.Undef, GetC(B_5003, "sh", ref _ic[1324]), ((V)("d")), GetC(B_5003, "d", ref _ic[1325]));
A_5019 = InvokeC(GetC(SN_43, "h", ref _ic[1326]), "frontArc", ref _ic[1327], D_5004, ((V)(34D)), ((V)(58D)), ((V)(72D)));
if (GtN(GetC(A_5019, "length", ref _ic[1328]), 1D)) {
Call(set_5006, V.Undef, GetC(B_5003, "bd", ref _ic[1329]), ((V)("d")), Call(polyW_18, V.Undef, InvokeC(InvokeC(A_5019, "map", ref _ic[1333], Fn((V _arrowThis5103, int _argc5096, V f_5102, V _a5099, V _a5100, V _a5101, V[] _rest5097) => {
return Call(RP_5016, V.Undef, Add(Call(rT_5008, V.Undef, ((V)(55.4))), ((V)(0.05))), ((V)(55.4)), f_5102);
}, 1, "", true)), "concat", ref _ic[1334], InvokeC(InvokeC(InvokeC(A_5019, "slice", ref _ic[1330]), "reverse", ref _ic[1331]), "map", ref _ic[1332], Fn((V _arrowThis5095, int _argc5088, V f_5094, V _a5091, V _a5092, V _a5093, V[] _rest5089) => {
return Call(RP_5016, V.Undef, Add(Call(rT_5008, V.Undef, ((V)(57.1))), ((V)(0.05))), ((V)(57.1)), f_5094);
}, 1, "", true)))));
} else {
Call(set_5006, V.Undef, GetC(B_5003, "bd", ref _ic[1335]), ((V)("d")), ((V)("M0 0")));
}
yS_5020 = 58.8;
hS_5021 = 4D;
rS_5022 = Add(Call(rT_5008, V.Undef, ((V)((yS_5020 + (hS_5021 / 2D))))), ((V)(0.08)));
nS_5023 = Round(((TAU_9 * ToNum(rS_5022)) / 7.4));
wS_5024 = (TAU_9 / nS_5023);
q_5025 = 0.82;
SPI_5026 = Arr(Arr(((V)(0D)), ((V)(1D))), Arr(((V)(0D)), ((V)(0D))), Arr(((V)(q_5025)), ((V)(0D))), Arr(((V)(q_5025)), ((V)(0.8))), Arr(((V)((q_5025 * 0.25))), ((V)(0.8))), Arr(((V)((q_5025 * 0.25))), ((V)(0.3))), Arr(((V)((q_5025 * 0.62))), ((V)(0.3))), Arr(((V)((q_5025 * 0.62))), ((V)(0.55))));
rd_5027 = JsStrBuf.Local("");
{
double i_5104 = 0;
i_5104 = 0D;
while (true) {
if (!((i_5104 < nS_5023))) break;
double f0_5106 = 0;
double fm_5107 = 0;
f0_5106 = ((i_5104 - 0.41) * wS_5024);
fm_5107 = (f0_5106 + (0.41 * wS_5024));
if (LtN(Invoke(D_5004, "facing", ((V)((50D + (ToNum(rS_5022) * FdLibm.Sin(fm_5107))))), ((V)(yS_5020)), ((V)((ToNum(rS_5022) * FdLibm.Cos(fm_5107)))), ((V)(FdLibm.Sin(fm_5107))), ((V)(0D)), ((V)(FdLibm.Cos(fm_5107)))), 0.08)) {
goto _cont5105;
}
rd_5027.S("M").V(InvokeC(InvokeC(SPI_5026, "map", ref _ic[1336], Fn((V _arrowThis5119, int _argc5108, V _a5110, V _a5111, V _a5112, V _a5113, V[] _rest5109) => {
double f_5120 = 0;
double y_5121 = 0;
V r_5122 = default;
V u_5116 = default;
V v_5118 = default;
{ V _t5114 = ListOf(_a5110);
{ V _t5115 = GetIdx(_t5114, 0D);
u_5116 = _t5115; }
{ V _t5117 = GetIdx(_t5114, 1D);
v_5118 = _t5117; }
}
f_5120 = (f0_5106 + (ToNum(u_5116) * wS_5024));
y_5121 = (yS_5020 + (ToNum(v_5118) * hS_5021));
r_5122 = Add(Call(rT_5008, V.Undef, ((V)(y_5121))), ((V)(0.08)));
return Call(pt_15, V.Undef, Call(RP_5016, V.Undef, r_5122, ((V)(y_5121)), ((V)(f_5120))));
return default;
}, 1, "", true)), "join", ref _ic[1337], ((V)("L"))));
_cont5105: ;
i_5104++;
}
}
Call(set_5006, V.Undef, GetC(B_5003, "rm", ref _ic[1338]), ((V)("d")), (((V)(rd_5027.Str)) is var _t5123 && Truthy(_t5123) ? _t5123 : ((V)("M0 0"))));
Call(set_5006, V.Undef, GetC(B_5003, "rimB", ref _ic[1339]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_5017, V.Undef, ((V)(37D)), YR_5009, ((V)(56D)))));
Call(set_5006, V.Undef, GetC(B_5003, "rimI", ref _ic[1340]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_5017, V.Undef, ((V)(35.2)), Add(YR_5009, ((V)(0.1))), ((V)(56D)))));
Call(set_5006, V.Undef, GetC(B_5003, "broth", ref _ic[1341]), ((V)("d")), Call(polyW_18, V.Undef, Call(ring_5017, V.Undef, ((V)(33.6)), YB_5010, ((V)(56D)))));
zOf_5028 = Fn((V _arrowThis5131, int _argc5124, V y_5130, V _a5127, V _a5128, V _a5129, V[] _rest5125) => {
return Add(((V)(((ToNum(y_5130) - ToNum(YB_5010)) / ToNum(EL_5007)))), R0_5011);
}, 1, "", true);
InvokeC(GetC(B_5003, "FL", ref _ic[1343]), "forEach", ref _ic[1344], Fn((V _arrowThis5139, int _argc5132, V o_5138, V _a5135, V _a5136, V _a5137, V[] _rest5133) => {
return Call(set_5006, V.Undef, GetC(o_5138, "e", ref _ic[1342]), ((V)("d")), Call(decD_26, V.Undef, o_5138, Fn((V _arrowThis5148, int _argc5140, V x_5146, V y_5147, V _a5144, V _a5145, V[] _rest5141) => {
return Call(PE_5012, V.Undef, x_5146, YB_5010, Call(zOf_5028, V.Undef, y_5147));
}, 2, "", true)));
}, 1, "", true));
L_5029 = Arr();
InvokeC(GetC(B_5003, "SP", ref _ic[1365]), "forEach", ref _ic[1366], Fn((V _arrowThis5156, int _argc5149, V sp_5155, V _a5152, V _a5153, V _a5154, V[] _rest5150) => {
Tup A3_5157 = default;
Tup C_5158 = default;
Tup cy_5159 = default;
V kx_5160 = default;
double ky_5161 = 0;
double sy_5162 = 0;
double oy_5163 = 0;
A3_5157 = new Tup(Add(GetC(sp_5155, "ax", ref _ic[1345]), ((V)(((ToNum(GetC(D_5004, "ox", ref _ic[1346])) * 0.05) * ToNum(GetC(sp_5155, "lag", ref _ic[1347])))))), YB_5010, Call(zOf_5028, V.Undef, GetC(sp_5155, "ay", ref _ic[1348])));
C_5158 = CallT(PE_5012, V.Undef, A3_5157.Get(0), A3_5157.Get(1), A3_5157.Get(2));
cy_5159 = CallT(PE_5012, V.Undef, A3_5157.Get(0), Add(A3_5157.Get(1), ((V)(1D))), A3_5157.Get(2));
kx_5160 = GetC(D_5004, "kS", ref _ic[1349]);
ky_5161 = Hypot((ToNum(cy_5159.Get(0)) - ToNum(C_5158.Get(0))), (ToNum(cy_5159.Get(1)) - ToNum(C_5158.Get(1))));
sy_5162 = (SEqS(GetC(sp_5155, "n", ref _ic[1350]), "heap") ? (1D - (0.1 * ToNum(slurp_5013))) : 1D);
oy_5163 = (((-ToNum(GetC(D_5004, "oy", ref _ic[1351]))) * 0.08) * ToNum(GetC(sp_5155, "lag", ref _ic[1352])));
InvokeC(GetC(sp_5155, "D", ref _ic[1356]), "forEach", ref _ic[1357], Fn((V _arrowThis5171, int _argc5164, V o_5170, V _a5167, V _a5168, V _a5169, V[] _rest5165) => {
return Call(set_5006, V.Undef, GetC(o_5170, "e", ref _ic[1353]), ((V)("d")), Call(decD_26, V.Undef, o_5170, FnTup((V _arrowThis5180, int _argc5172, V x_5178, V y_5179, V _a5176, V _a5177, V[] _rest5173) => {
return new Tup(Add(C_5158.Get(0), ((V)(((ToNum(x_5178) - ToNum(GetC(sp_5155, "ax", ref _ic[1354]))) * ToNum(kx_5160))))), Add(Add(C_5158.Get(1), ((V)((((ToNum(y_5179) - ToNum(GetC(sp_5155, "ay", ref _ic[1355]))) * ky_5161) * sy_5162)))), ((V)(oy_5163))));
}, 2, "", true)));
}, 1, "", true));
if (Truthy(GetC(sp_5155, "sl", ref _ic[1358]))) {
Tup top_5181 = default;
top_5181 = new Tup(C_5158.Get(0), ((V)((ToNum(C_5158.Get(1)) - ((9D * ky_5161) * sy_5162)))));
InvokeC(GetC(sp_5155, "sl", ref _ic[1360]), "forEach", ref _ic[1361], Fn((V _arrowThis5190, int _argc5182, V e_5188, V j_5189, V _a5186, V _a5187, V[] _rest5183) => {
JsStrBuf d_5191 = null;
d_5191 = JsStrBuf.Local("");
if (GtN(slurp_5013, 0.03)) {
double h_5192 = 0;
V x0_5193 = default;
h_5192 = (13D * ToNum(slurp_5013));
x0_5193 = Add(top_5181.Get(0), ((V)((((ToNum(j_5189) - 1D) * 3.2) * ToNum(kx_5160)))));
{
double i_5194 = 0;
i_5194 = 0D;
while (true) {
if (!((i_5194 <= 14D))) break;
double u_5196 = 0;
u_5196 = (i_5194 / 14D);
d_5191.S((NumTruthy(i_5194) ? "L" : "M")).N(H98(ToNum(Add(x0_5193, ((V)(((1.1 * ToNum(kx_5160)) * FdLibm.Sin((((u_5196 * 9D) + (ToNum(j_5189) * 2.1)) + (ToNum(ts_5015) * 9D)))))))))).S(" ").N(H98((ToNum(top_5181.Get(1)) - ((h_5192 * u_5196) * ky_5161))));
i_5194++;
}
}
}
Call(set_5006, V.Undef, e_5188, ((V)("d")), (((V)(d_5191.Str)) is var _t5197 && Truthy(_t5197) ? _t5197 : ((V)("M0 0"))));
Call(set_5006, V.Undef, GetK(GetC(sp_5155, "sl2", ref _ic[1359]), j_5189), ((V)("d")), (((V)(d_5191.Str)) is var _t5198 && Truthy(_t5198) ? _t5198 : ((V)("M0 0"))));
return default;
}, 2, "", true));
}
InvokeC(L_5029, "push", ref _ic[1364], NewObj(3).Put("id", GetC(sp_5155, "n", ref _ic[1362])).Put("e", GetC(sp_5155, "g", ref _ic[1363])).Put("z", Call(Z3_5005, V.Undef, A3_5157.Get(0), A3_5157.Get(1), A3_5157.Get(2))).V);
return default;
}, 1, "", true));
InvokeC(GetC(B_5003, "NS", ref _ic[1377]), "forEach", ref _ic[1378], Fn((V _arrowThis5206, int _argc5199, V sh_5205, V _a5202, V _a5203, V _a5204, V[] _rest5200) => {
V z_5207 = default;
double sw_5208 = 0;
z_5207 = Call(zOf_5028, V.Undef, GetC(sh_5205, "yb", ref _ic[1367]));
sw_5208 = H385(((-ToNum(GetC(D_5004, "ox", ref _ic[1368]))) * 0.05), (-0.6), 0.6);
InvokeC(GetC(sh_5205, "D", ref _ic[1371]), "forEach", ref _ic[1372], Fn((V _arrowThis5216, int _argc5209, V o_5215, V _a5212, V _a5213, V _a5214, V[] _rest5210) => {
return Call(set_5006, V.Undef, GetC(o_5215, "e", ref _ic[1369]), ((V)("d")), Call(decD_26, V.Undef, o_5215, Fn((V _arrowThis5225, int _argc5217, V x_5223, V y_5224, V _a5221, V _a5222, V[] _rest5218) => {
double up_5226 = 0;
up_5226 = (Max(0D, (ToNum(GetC(sh_5205, "yb", ref _ic[1370])) - ToNum(y_5224))) / 20D);
return Call(PE_5012, V.Undef, Add(x_5223, ((V)(((sw_5208 * up_5226) * 5D)))), ((V)(((ToNum(y_5224) - (ToNum(EL_5007) * (ToNum(z_5207) - ToNum(R0_5011)))) + ((up_5226 * up_5226) * 0.3)))), ((V)((ToNum(z_5207) - (up_5226 * 1.5)))));
return default;
}, 2, "", true)));
}, 1, "", true));
InvokeC(L_5029, "push", ref _ic[1376], NewObj(3).Put("id", GetC(sh_5205, "n", ref _ic[1373])).Put("e", GetC(sh_5205, "g", ref _ic[1374])).Put("z", ((V)((ToNum(Call(Z3_5005, V.Undef, GetC(sh_5205, "cx", ref _ic[1375]), ((V)((ToNum(YB_5010) - 8D))), z_5207)) - 4D)))).V);
return default;
}, 1, "", true));
zt_5030 = Call(zOf_5028, V.Undef, ((V)(46.4)));
ze_5031 = (ToNum(zt_5030) - 9D);
lf_5032 = Max(0D, ToNum(lid_5014));
dp_5033 = Min(0D, ToNum(lid_5014));
T_5034 = Arr(Arr(((V)(53.8)), ((V)(39.6))), Arr(((V)(56.8)), ((V)(41.2))));
E_5035 = Arr(Arr(((V)(88.6)), ((V)(13.4))), Arr(((V)(92.4)), ((V)(17.4))));
tips_5036 = Arr();
InvokeC(GetC(B_5003, "sticks", ref _ic[1382]), "forEach", ref _ic[1383], Fn((V _arrowThis5235, int _argc5227, V e_5233, V i_5234, V _a5231, V _a5232, V[] _rest5228) => {
V t3_5236 = default;
Tup e3_5237 = default;
Tup a_5238 = default;
Tup b_5239 = default;
double dx_5240 = 0;
double dy_5241 = 0;
V l_5242 = default;
double nx_5243 = 0;
double ny_5244 = 0;
double w0_5245 = 0;
double w1_5246 = 0;
t3_5236 = Arr(((V)((ToNum(GetIdx(GetK(T_5034, i_5234), 0D)) - (2D * lf_5032)))), ((V)((((ToNum(GetIdx(GetK(T_5034, i_5234), 1D)) - (ToNum(EL_5007) * (ToNum(zt_5030) - ToNum(R0_5011)))) - (11D * lf_5032)) - (2.5 * dp_5033)))), zt_5030);
e3_5237 = new Tup(((V)(((ToNum(GetIdx(GetK(E_5035, i_5234), 0D)) - (5D * lf_5032)) + (2D * dp_5033)))), ((V)((((ToNum(GetIdx(GetK(E_5035, i_5234), 1D)) - (ToNum(EL_5007) * (ze_5031 - ToNum(R0_5011)))) - (8D * lf_5032)) - (3D * dp_5033)))), ((V)(ze_5031)));
a_5238 = CallT(PE_5012, V.Undef, GetIdx(t3_5236, 0D), GetIdx(t3_5236, 1D), GetIdx(t3_5236, 2D));
b_5239 = CallT(PE_5012, V.Undef, e3_5237.Get(0), e3_5237.Get(1), e3_5237.Get(2));
dx_5240 = (ToNum(b_5239.Get(0)) - ToNum(a_5238.Get(0)));
dy_5241 = (ToNum(b_5239.Get(1)) - ToNum(a_5238.Get(1)));
l_5242 = (((V)(Hypot(dx_5240, dy_5241))) is var _t5247 && Truthy(_t5247) ? _t5247 : ((V)(1D)));
nx_5243 = ((-dy_5241) / ToNum(l_5242));
ny_5244 = (dx_5240 / ToNum(l_5242));
w0_5245 = (0.72 * ToNum(GetC(D_5004, "kS", ref _ic[1379])));
w1_5246 = (1.15 * ToNum(GetC(D_5004, "kS", ref _ic[1380])));
InvokeC(tips_5036, "push", ref _ic[1381], t3_5236);
Call(set_5006, V.Undef, e_5233, ((V)("d")), Call(polyD_16, V.Undef, Arr(Arr(Add(a_5238.Get(0), ((V)((nx_5243 * w0_5245)))), Add(a_5238.Get(1), ((V)((ny_5244 * w0_5245))))), Arr(Add(b_5239.Get(0), ((V)((nx_5243 * w1_5246)))), Add(b_5239.Get(1), ((V)((ny_5244 * w1_5246))))), Arr(((V)((ToNum(b_5239.Get(0)) - (nx_5243 * w1_5246)))), ((V)((ToNum(b_5239.Get(1)) - (ny_5244 * w1_5246))))), Arr(((V)((ToNum(a_5238.Get(0)) - (nx_5243 * w0_5245)))), ((V)((ToNum(a_5238.Get(1)) - (ny_5244 * w0_5245))))))));
return default;
}, 2, "", true));
hd_5037 = JsStrBuf.Local("");
if ((lf_5032 > 0.04)) {
Tup m3_5248 = default;
Tup b3_5249 = default;
m3_5248 = new Tup(((V)((ToNum(Add(GetIdx(GetIdx(tips_5036, 0D), 0D), GetIdx(GetIdx(tips_5036, 1D), 0D))) / 2D))), ((V)(((ToNum(Add(GetIdx(GetIdx(tips_5036, 0D), 1D), GetIdx(GetIdx(tips_5036, 1D), 1D))) / 2D) + 0.6))), zt_5030);
b3_5249 = new Tup(((V)(48D)), ((V)((ToNum(YB_5010) - 8D))), Add(zt_5030, ((V)(3D))));
{
double j_5250 = 0;
j_5250 = 0D;
while (true) {
if (!((j_5250 < 4D))) break;
V Q_5252 = default;
Q_5252 = Arr();
{
double i_5253 = 0;
i_5253 = 0D;
while (true) {
if (!((i_5253 <= 16D))) break;
double u_5255 = 0;
V x_5256 = default;
V y_5257 = default;
V z_5258 = default;
u_5255 = (i_5253 / 16D);
x_5256 = Add(Add(Add(m3_5248.Get(0), ((V)(((ToNum(b3_5249.Get(0)) - ToNum(m3_5248.Get(0))) * u_5255)))), ((V)((((j_5250 - 1.5) * 1.1) * u_5255)))), ((V)(((1.2 * FdLibm.Sin((((u_5255 * 10D) + (j_5250 * 1.9)) + (ToNum(ts_5015) * 4D)))) * FdLibm.Sin((u_5255 * System.Math.PI))))));
y_5257 = Add(m3_5248.Get(1), ((V)(((ToNum(b3_5249.Get(1)) - ToNum(m3_5248.Get(1))) * u_5255))));
z_5258 = Add(m3_5248.Get(2), ((V)(((ToNum(b3_5249.Get(2)) - ToNum(m3_5248.Get(2))) * u_5255))));
InvokeC(Q_5252, "push", ref _ic[1384], Call(PE_5012, V.Undef, x_5256, y_5257, z_5258));
i_5253++;
}
}
hd_5037.V(Call(runs_21, V.Undef, Q_5252, InvokeC(Q_5252, "map", ref _ic[1385], Fn((V _arrowThis5265, int _argc5259, V _a5261, V _a5262, V _a5263, V _a5264, V[] _rest5260) => {
return (true ? V.True : V.False);
}, 0, "", true))));
j_5250++;
}
}
}
Call(set_5006, V.Undef, GetC(B_5003, "hang", ref _ic[1386]), ((V)("d")), (((V)(hd_5037.Str)) is var _t5266 && Truthy(_t5266) ? _t5266 : ((V)("M0 0"))));
Call(set_5006, V.Undef, GetC(B_5003, "hang2", ref _ic[1387]), ((V)("d")), (((V)(hd_5037.Str)) is var _t5267 && Truthy(_t5267) ? _t5267 : ((V)("M0 0"))));
InvokeC(L_5029, "push", ref _ic[1389], NewObj(3).Put("id", ((V)("st"))).Put("e", GetC(B_5003, "SG", ref _ic[1388])).Put("z", Add(Call(Z3_5005, V.Undef, ((V)(70D)), ((V)((ToNum(YB_5010) - 12D))), zt_5030), ((V)(1D)))).V);
InvokeC(L_5029, "sort", ref _ic[1392], Fn((V _arrowThis5276, int _argc5268, V a_5274, V b_5275, V _a5272, V _a5273, V[] _rest5269) => {
return ((V)((ToNum(GetC(a_5274, "z", ref _ic[1390])) - ToNum(GetC(b_5275, "z", ref _ic[1391])))));
}, 2, "", true));
InvokeC(SN_43, "order", ref _ic[1394], GetC(B_5003, "TG", ref _ic[1393]), L_5029);
FA_5038 = InvokeC(GetC(SN_43, "h", ref _ic[1395]), "frontArc", ref _ic[1396], D_5004, ((V)(37D)), YR_5009, ((V)(72D)));
Call(set_5006, V.Undef, GetC(B_5003, "rimF", ref _ic[1397]), ((V)("d")), (GtN(GetC(FA_5038, "length", ref _ic[1403]), 1D) ? Call(polyW_18, V.Undef, InvokeC(InvokeC(FA_5038, "map", ref _ic[1401], Fn((V _arrowThis5292, int _argc5285, V f_5291, V _a5288, V _a5289, V _a5290, V[] _rest5286) => {
return Call(RP_5016, V.Undef, ((V)(37.2)), YR_5009, f_5291);
}, 1, "", true)), "concat", ref _ic[1402], InvokeC(InvokeC(InvokeC(FA_5038, "slice", ref _ic[1398]), "reverse", ref _ic[1399]), "map", ref _ic[1400], Fn((V _arrowThis5284, int _argc5277, V f_5283, V _a5280, V _a5281, V _a5282, V[] _rest5278) => {
return Call(RP_5016, V.Undef, ((V)(33.4)), YB_5010, f_5283);
}, 1, "", true)))) : ((V)("M0 0"))));
Call(set_5006, V.Undef, GetC(B_5003, "rimL", ref _ic[1404]), ((V)("d")), (GtN(GetC(FA_5038, "length", ref _ic[1407]), 1D) ? Call(runs_21, V.Undef, InvokeC(FA_5038, "map", ref _ic[1405], Fn((V _arrowThis5300, int _argc5293, V f_5299, V _a5296, V _a5297, V _a5298, V[] _rest5294) => {
return Call(RP_5016, V.Undef, ((V)(36.3)), ((V)((ToNum(YR_5009) - 0.05))), f_5299);
}, 1, "", true)), InvokeC(FA_5038, "map", ref _ic[1406], Fn((V _arrowThis5307, int _argc5301, V _a5303, V _a5304, V _a5305, V _a5306, V[] _rest5302) => {
return (true ? V.True : V.False);
}, 0, "", true))) : ((V)("M0 0"))));
return default;
}, 2, "draw", false)).V);
Set(MODELS_42, "flossie", NewObj(2).Put("setup", Fn((V _self5308, int _argc5309, V S_5315, V _a5312, V _a5313, V _a5314, V[] _rest5310) => {
V sk_5316 = default;
V C_5317 = default;
double R_5318 = 0;
V pf_5319 = default;
V PF_5320 = default;
V BF_5321 = default;
V fP_5322 = default;
V fB_5323 = default;
V st_5324 = default;
V stick_5325 = default;
V sts_5326 = default;
V BG_5327 = default;
V FG_5328 = default;
V sP_5329 = default;
V sB_5330 = default;
V PU_5331 = default;
double n_5332 = 0;
V wisp_5333 = default;
V wisp2_5334 = default;
V spk_5335 = default;
if (_self5308.IsNullish) _self5308 = GlobalV;
{ V _t5336 = S_5315;
if (_t5336.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5336));
{ V _t5337 = Get(_t5336, "sk");
sk_5316 = _t5337; } }
C_5317 = Arr(((V)(50D)), ((V)(51D)));
R_5318 = 28D;
pf_5319 = InvokeC(S_5315, "hide", ref _ic[1413], Fn((V _arrowThis5345, int _argc5338, V q_5344, V _a5341, V _a5342, V _a5343, V[] _rest5339) => {
return (((GetC(q_5344, "inBody", ref _ic[1408]) is var _t5346 && !Truthy(_t5346) ? _t5346 : (SEqS(GetC(q_5344, "tag", ref _ic[1409]), "circle") ? V.True : V.False)) is var _t5347 && !Truthy(_t5347) ? _t5347 : (!SEq(q_5344, GetC(S_5315, "sk", ref _ic[1410])) ? V.True : V.False)) is var _t5348 && !Truthy(_t5348) ? _t5348 : InvokeC(NewRegExp(RX2, "^url", ""), "test", ref _ic[1412], InvokeC(S_5315, "f", ref _ic[1411], q_5344)));
}, 1, "", true));
PF_5320 = (InvokeC(pf_5319, "find", ref _ic[1418], Fn((V _arrowThis5356, int _argc5349, V q_5355, V _a5352, V _a5353, V _a5354, V[] _rest5350) => {
return (InvokeC(NewRegExp(RX13, "#p_", ""), "test", ref _ic[1415], InvokeC(S_5315, "f", ref _ic[1414], q_5355)) is var _t5357 && Truthy(_t5357) ? _t5357 : InvokeC(NewRegExp(RX14, "url\\(#p", ""), "test", ref _ic[1417], InvokeC(S_5315, "f", ref _ic[1416], q_5355)));
}, 1, "", true)) is var _t5358 && Truthy(_t5358) ? _t5358 : NewObj(0).V);
BF_5321 = (InvokeC(pf_5319, "find", ref _ic[1421], Fn((V _arrowThis5366, int _argc5359, V q_5365, V _a5362, V _a5363, V _a5364, V[] _rest5360) => {
return InvokeC(NewRegExp(RX15, "url\\(#b", ""), "test", ref _ic[1420], InvokeC(S_5315, "f", ref _ic[1419], q_5365));
}, 1, "", true)) is var _t5367 && Truthy(_t5367) ? _t5367 : NewObj(0).V);
fP_5322 = (Truthy(GetC(PF_5320, "e", ref _ic[1423])) ? InvokeC(S_5315, "f", ref _ic[1422], PF_5320) : ((V)("#ffbede")));
fB_5323 = (Truthy(GetC(BF_5321, "e", ref _ic[1425])) ? InvokeC(S_5315, "f", ref _ic[1424], BF_5321) : ((V)("#b8e0ff")));
st_5324 = GetIdx(InvokeC(S_5315, "hide", ref _ic[1429], Fn((V _arrowThis5375, int _argc5368, V q_5374, V _a5371, V _a5372, V _a5373, V[] _rest5369) => {
return (GetC(q_5374, "inBody", ref _ic[1426]) is var _t5376 && !Truthy(_t5376) ? _t5376 : InvokeC(NewRegExp(RX16, "^M46 74", ""), "test", ref _ic[1428], InvokeC(S_5315, "d", ref _ic[1427], q_5374)));
}, 1, "", true)), 0D);
InvokeC(S_5315, "hide", ref _ic[1434], Fn((V _arrowThis5384, int _argc5377, V q_5383, V _a5380, V _a5381, V _a5382, V[] _rest5378) => {
return (GetC(q_5383, "inBody", ref _ic[1430]) is var _t5385 && !Truthy(_t5385) ? _t5385 : (((SEqS(InvokeC(S_5315, "s", ref _ic[1431], q_5383), "#ff8ac4") || SEqS(InvokeC(S_5315, "s", ref _ic[1432], q_5383), "#ffffff")) || SEqS(InvokeC(S_5315, "s", ref _ic[1433], q_5383), "#b8e0ff")) ? V.True : V.False));
}, 1, "", true));
InvokeC(S_5315, "hide", ref _ic[1439], Fn((V _arrowThis5393, int _argc5386, V q_5392, V _a5389, V _a5390, V _a5391, V[] _rest5387) => {
return ((((!(Truthy(GetC(q_5392, "inBody", ref _ic[1435]))) && SEqS(GetC(q_5392, "tag", ref _ic[1436]), "path")) && SEqS(GetC(q_5392, "role", ref _ic[1437]), "face")) && LtN(GetC(q_5392, "cy", ref _ic[1438]), 40D)) ? V.True : V.False);
}, 1, "", true));
stick_5325 = Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", (Truthy(st_5324) ? InvokeC(S_5315, "f", ref _ic[1440], st_5324) : ((V)("#ffffff")))).V, GetC(S_5315, "gB", ref _ic[1441]));
sts_5326 = Call(el_14, V.Undef, ((V)("path")), NewObj(4).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ff8ac4"))).Put("stroke-width", ((V)(1.3))).Put("stroke-linecap", ((V)("round"))).V, GetC(S_5315, "gB", ref _ic[1442]));
BG_5327 = Call(el_14, V.Undef, ((V)("g")), NewObj(0).V, GetC(S_5315, "gB", ref _ic[1443]));
FG_5328 = InvokeC(S_5315, "g", ref _ic[1444]);
sP_5329 = InvokeC(S_5315, "rgrad", ref _ic[1445], ((V)("flp")), Arr(Arr(((V)(0D)), ((V)("#fff3f9"))), Arr(((V)(0.55)), ((V)("#ffcbe5"))), Arr(((V)(1D)), ((V)("#f7afd3")))), NewObj(3).Put("cx", ((V)("42%"))).Put("cy", ((V)("36%"))).Put("r", ((V)("68%"))).V);
sB_5330 = InvokeC(S_5315, "rgrad", ref _ic[1446], ((V)("flb")), Arr(Arr(((V)(0D)), ((V)("#f4fbff"))), Arr(((V)(0.55)), ((V)("#cbe8ff"))), Arr(((V)(1D)), ((V)("#a6d2f6")))), NewObj(3).Put("cx", ((V)("42%"))).Put("cy", ((V)("36%"))).Put("r", ((V)("68%"))).V);
PU_5331 = Arr();
n_5332 = 34D;
{
double i_5394 = 0;
i_5394 = 0D;
while (true) {
if (!((i_5394 < n_5332))) break;
double yy_5396 = 0;
double rr_5397 = 0;
double a_5398 = 0;
double dx_5399 = 0;
double dz_5400 = 0;
double dy_5401 = 0;
yy_5396 = (1D - ((2D * (i_5394 + 0.5)) / n_5332));
rr_5397 = System.Math.Sqrt((1D - (yy_5396 * yy_5396)));
a_5398 = (i_5394 * 2.39996);
dx_5399 = (rr_5397 * FdLibm.Cos(a_5398));
dz_5400 = (rr_5397 * FdLibm.Sin(a_5398));
dy_5401 = (-yy_5396);
if (((dz_5400 > 0.3) && (dy_5401 > (-0.55)))) {
goto _cont5395;
}
if ((dy_5401 > 0.8)) {
goto _cont5395;
}
InvokeC(PU_5331, "push", ref _ic[1447], NewObj(5).Put("d", Arr(((V)(dx_5399)), ((V)(dy_5401)), ((V)(dz_5400)))).Put("rho", ((V)(((R_5318 - 3D) + (ToNum(Call(rnd_22, V.Undef, ((V)(i_5394)))) * 3D))))).Put("r", ((V)((10D + (ToNum(Call(rnd_22, V.Undef, ((V)((i_5394 * 3D))))) * 4D))))).Put("c", (((i_5394 % 3D) == 1D) ? sB_5330 : sP_5329)).Put("id", ((V)(JsStrBuf.Begin().S("u").N(i_5394).End()))).V);
_cont5395: ;
i_5394++;
}
}
InvokeC(PU_5331, "forEach", ref _ic[1449], Fn((V _arrowThis5409, int _argc5402, V o_5408, V _a5405, V _a5406, V _a5407, V[] _rest5403) => {
Set(o_5408, "e", Call(el_14, V.Undef, ((V)("path")), NewObj(1).Put("fill", GetC(o_5408, "c", ref _ic[1448])).V, BG_5327));
return default;
}, 1, "", true));
wisp_5333 = InvokeC(S_5315, "path", ref _ic[1450], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#ffffff"))).Put("stroke-width", ((V)(1.4))).Put("opacity", ((V)(0.55))).Put("stroke-linecap", ((V)("round"))).V);
wisp2_5334 = InvokeC(S_5315, "path", ref _ic[1451], NewObj(5).Put("fill", ((V)("none"))).Put("stroke", ((V)("#b8e0ff"))).Put("stroke-width", ((V)(1.8))).Put("opacity", ((V)(0.85))).Put("stroke-linecap", ((V)("round"))).V);
spk_5335 = InvokeC(S_5315, "path", ref _ic[1452], NewObj(2).Put("fill", ((V)("#ffffff"))).Put("opacity", ((V)(0.95))).V);
return NewObj(15).Put("C", C_5317).Put("R", ((V)(R_5318))).Put("PU", PU_5331).Put("BG", BG_5327).Put("FG", FG_5328).Put("stick", stick_5325).Put("sts", sts_5326).Put("wisp", wisp_5333).Put("wisp2", wisp2_5334).Put("spk", spk_5335).Put("rx", ((V)(28D))).Put("ya", ((V)(30D))).Put("yb", ((V)(76D))).Put("rT", Fn((V _arrowThis5417, int _argc5410, V y_5416, V _a5413, V _a5414, V _a5415, V[] _rest5411) => {
return ((V)(System.Math.Sqrt(Max(0D, ((R_5318 * R_5318) - ((ToNum(y_5416) - ToNum(GetIdx(C_5317, 1D))) * (ToNum(y_5416) - ToNum(GetIdx(C_5317, 1D)))))))));
}, 1, "rT", true)).Put("zE", Fn((V _arrowThis5426, int _argc5418, V dx_5424, V dy_5425, V _a5422, V _a5423, V[] _rest5419) => {
return ((V)((System.Math.Sqrt(Max(0D, (((R_5318 * R_5318) - (ToNum(dx_5424) * ToNum(dx_5424))) - (ToNum(dy_5425) * ToNum(dy_5425))))) + 0.3)));
}, 2, "zE", true)).V;
return default;
}, 1, "setup", false)).Put("draw", Fn((V _self5427, int _argc5428, V B_5434, V D_5435, V _a5432, V _a5433, V[] _rest5429) => {
V P3_5436 = default;
V Z3_5437 = default;
V set_5438 = default;
V C_5439 = default;
V R_5440 = default;
V fl_5441 = default;
double sw_5442 = 0;
V ts_5443 = default;
V sp_5444 = default;
JsStrBuf sd_5445 = null;
V L_5446 = default;
V S3_5447 = default;
V wl_5448 = default;
JsStrBuf kd_5449 = null;
if (_self5427.IsNullish) _self5427 = GlobalV;
{ V _t5450 = D_5435;
if (_t5450.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5450));
{ V _t5451 = Get(_t5450, "P3");
P3_5436 = _t5451; }
{ V _t5452 = Get(_t5450, "Z3");
Z3_5437 = _t5452; }
{ V _t5453 = Get(_t5450, "set");
set_5438 = _t5453; } }
{ V _t5454 = B_5434;
if (_t5454.IsNullish) throw TypeErr("Cannot destructure " + ToStr(_t5454));
{ V _t5455 = Get(_t5454, "C");
C_5439 = _t5455; }
{ V _t5456 = Get(_t5454, "R");
R_5440 = _t5456; } }
fl_5441 = Call(clamp_12, V.Undef, InvokeC(D_5435, "bv", ref _ic[1454], ((V)("fluff"))), ((V)(0D)), ((V)(1.6)));
sw_5442 = (ToNum(InvokeC(D_5435, "bv", ref _ic[1455], ((V)("swirl")))) * TAU_9);
ts_5443 = GetC(D_5435, "ts", ref _ic[1456]);
sp_5444 = Arr();
{
double i_5457 = 0;
i_5457 = 0D;
while (true) {
if (!((i_5457 <= 8D))) break;
double th_5459 = 0;
double cr_5460 = 0;
th_5459 = (((-System.Math.PI) / 2D) + ((System.Math.PI * i_5457) / 8D));
cr_5460 = FdLibm.Cos(th_5459);
{
double k_5461 = 0;
k_5461 = 0D;
while (true) {
if (!((k_5461 < 20D))) break;
double f_5463 = 0;
f_5463 = ((k_5461 / 20D) * TAU_9);
InvokeC(sp_5444, "push", ref _ic[1457], Call(P3_5436, V.Undef, Add(GetIdx(C_5439, 0D), ((V)(((ToNum(R_5440) * cr_5460) * FdLibm.Sin(f_5463))))), Add(GetIdx(C_5439, 1D), ((V)((ToNum(R_5440) * FdLibm.Sin(th_5459))))), ((V)(((ToNum(R_5440) * cr_5460) * FdLibm.Cos(f_5463))))));
k_5461++;
}
}
i_5457++;
}
}
Set(B_5434, "d", InvokeC(D_5435, "hull", ref _ic[1458], sp_5444));
Call(set_5438, V.Undef, GetC(B_5434, "stick", ref _ic[1459]), ((V)("d")), InvokeC(GetC(SN_43, "h", ref _ic[1460]), "tubeD", ref _ic[1461], D_5435, Arr(Arr(((V)(50D)), ((V)(76D)), ((V)(0D))), Arr(((V)(50D)), ((V)(97.4)), ((V)(0D)))), Arr(((V)(3.7)), ((V)(3.3)))));
sd_5445 = new JsStrBuf("");
InvokeC(Arr(((V)(80D)), ((V)(85.5)), ((V)(91D)), ((V)(96D))), "forEach", ref _ic[1464], Fn((V _arrowThis5471, int _argc5464, V y0_5470, V _a5467, V _a5468, V _a5469, V[] _rest5465) => {
V Q_5472 = default;
V ok_5473 = default;
Q_5472 = Arr();
ok_5473 = Arr();
{
double j_5474 = 0;
j_5474 = 0D;
while (true) {
if (!((j_5474 <= 8D))) break;
double a_5476 = 0;
V y_5477 = default;
double r_5478 = 0;
a_5476 = ((-1.4) + ((j_5474 / 8D) * 2.8));
y_5477 = Add(y0_5470, ((V)((j_5474 * 0.42))));
r_5478 = 3.75;
InvokeC(Q_5472, "push", ref _ic[1462], Call(P3_5436, V.Undef, ((V)((50D + (r_5478 * FdLibm.Sin(a_5476))))), y_5477, ((V)((r_5478 * FdLibm.Cos(a_5476))))));
InvokeC(ok_5473, "push", ref _ic[1463], (GtN(Invoke(D_5435, "facing", ((V)((50D + (r_5478 * FdLibm.Sin(a_5476))))), y_5477, ((V)((r_5478 * FdLibm.Cos(a_5476)))), ((V)(FdLibm.Sin(a_5476))), ((V)(0D)), ((V)(FdLibm.Cos(a_5476)))), 0D) ? V.True : V.False));
j_5474++;
}
}
sd_5445.V(Call(runs_21, V.Undef, Q_5472, ok_5473));
return default;
}, 1, "", true));
Call(set_5438, V.Undef, GetC(B_5434, "sts", ref _ic[1465]), ((V)("d")), (((V)(sd_5445.Str)) is var _t5479 && Truthy(_t5479) ? _t5479 : ((V)("M0 0"))));
L_5446 = InvokeC(InvokeC(GetC(B_5434, "PU", ref _ic[1482]), "map", ref _ic[1483], Fn((V _arrowThis5497, int _argc5489, V o_5495, V i_5496, V _a5493, V _a5494, V[] _rest5490) => {
double ca_5498 = 0;
double sa_5499 = 0;
double dx_5500 = 0;
double dz_5501 = 0;
double rho_5502 = 0;
double up_5503 = 0;
V x_5504 = default;
double y_5505 = 0;
double z_5506 = 0;
V c_5507 = default;
V zz_5508 = default;
ca_5498 = FdLibm.Cos(sw_5442);
sa_5499 = FdLibm.Sin(sw_5442);
dx_5500 = ((ToNum(GetIdx(GetC(o_5495, "d", ref _ic[1468]), 0D)) * ca_5498) + (ToNum(GetIdx(GetC(o_5495, "d", ref _ic[1469]), 2D)) * sa_5499));
dz_5501 = (((-ToNum(GetIdx(GetC(o_5495, "d", ref _ic[1470]), 0D))) * sa_5499) + (ToNum(GetIdx(GetC(o_5495, "d", ref _ic[1471]), 2D)) * ca_5498));
rho_5502 = ((ToNum(GetC(o_5495, "rho", ref _ic[1472])) * (1D + (ToNum(fl_5441) * 0.1))) + (FdLibm.Sin(ToNum(Add(((V)((ToNum(ts_5443) * 1.3))), i_5496))) * 0.4));
up_5503 = H385((-ToNum(GetIdx(GetC(o_5495, "d", ref _ic[1473]), 1D))), 0D, 1D);
x_5504 = Add(Add(GetIdx(C_5439, 0D), ((V)((rho_5502 * dx_5500)))), ((V)(((ToNum(GetC(D_5435, "ox", ref _ic[1474])) * 0.2) * up_5503))));
y_5505 = (ToNum(Add(GetIdx(C_5439, 1D), ((V)((rho_5502 * ToNum(GetIdx(GetC(o_5495, "d", ref _ic[1475]), 1D))))))) - ((ToNum(GetC(D_5435, "oy", ref _ic[1476])) * 0.25) * up_5503));
z_5506 = (rho_5502 * dz_5501);
c_5507 = Call(P3_5436, V.Undef, x_5504, ((V)(y_5505)), ((V)(z_5506)));
zz_5508 = Call(Z3_5437, V.Undef, x_5504, ((V)(y_5505)), ((V)(z_5506)));
Call(set_5438, V.Undef, GetC(o_5495, "e", ref _ic[1477]), ((V)("d")), Call(circD_19, V.Undef, c_5507, ((V)(((ToNum(GetC(o_5495, "r", ref _ic[1478])) * (1D + (ToNum(fl_5441) * 0.22))) * ToNum(GetC(D_5435, "kS", ref _ic[1479])))))));
return NewObj(3).Put("id", GetC(o_5495, "id", ref _ic[1480])).Put("e", GetC(o_5495, "e", ref _ic[1481])).Put("z", zz_5508).V;
return default;
}, 2, "", true)), "sort", ref _ic[1484], Fn((V _arrowThis5488, int _argc5480, V a_5486, V b_5487, V _a5484, V _a5485, V[] _rest5481) => {
return ((V)((ToNum(GetC(a_5486, "z", ref _ic[1466])) - ToNum(GetC(b_5487, "z", ref _ic[1467])))));
}, 2, "", true));
InvokeC(L_5446, "forEach", ref _ic[1492], Fn((V _arrowThis5516, int _argc5509, V l_5515, V _a5512, V _a5513, V _a5514, V[] _rest5510) => {
V tg_5517 = default;
tg_5517 = (GtN(GetC(l_5515, "z", ref _ic[1487]), 6D) ? GetC(B_5434, "FG", ref _ic[1485]) : GetC(B_5434, "BG", ref _ic[1486]));
if (!SEq(GetC(GetC(l_5515, "e", ref _ic[1488]), "parentNode", ref _ic[1489]), tg_5517)) {
InvokeC(tg_5517, "appendChild", ref _ic[1491], GetC(l_5515, "e", ref _ic[1490]));
}
return default;
}, 1, "", true));
InvokeC(SN_43, "order", ref _ic[1496], GetC(B_5434, "BG", ref _ic[1493]), InvokeC(L_5446, "filter", ref _ic[1495], Fn((V _arrowThis5525, int _argc5518, V l_5524, V _a5521, V _a5522, V _a5523, V[] _rest5519) => {
return (LeN(GetC(l_5524, "z", ref _ic[1494]), 6D) ? V.True : V.False);
}, 1, "", true)));
InvokeC(SN_43, "order", ref _ic[1500], GetC(B_5434, "FG", ref _ic[1497]), InvokeC(L_5446, "filter", ref _ic[1499], Fn((V _arrowThis5533, int _argc5526, V l_5532, V _a5529, V _a5530, V _a5531, V[] _rest5527) => {
return (GtN(GetC(l_5532, "z", ref _ic[1498]), 6D) ? V.True : V.False);
}, 1, "", true)));
S3_5447 = FnTup((V _arrowThis5542, int _argc5534, V x_5540, V y_5541, V _a5538, V _a5539, V[] _rest5535) => {
double dz_5543 = 0;
dz_5543 = System.Math.Sqrt(Max(0D, (((ToNum(R_5440) * ToNum(R_5440)) - ((ToNum(x_5540) - ToNum(GetIdx(C_5439, 0D))) * (ToNum(x_5540) - ToNum(GetIdx(C_5439, 0D))))) - ((ToNum(y_5541) - ToNum(GetIdx(C_5439, 1D))) * (ToNum(y_5541) - ToNum(GetIdx(C_5439, 1D)))))));
return new Tup(Call(P3_5436, V.Undef, x_5540, y_5541, ((V)((dz_5543 + 0.2)))), (GtN(Invoke(D_5435, "facing", x_5540, y_5541, ((V)(dz_5543)), ((V)((ToNum(x_5540) - ToNum(GetIdx(C_5439, 0D))))), ((V)((ToNum(y_5541) - ToNum(GetIdx(C_5439, 1D))))), ((V)(dz_5543))), 0.5) ? V.True : V.False));
return default;
}, 2, "", true);
wl_5448 = Fn((V _arrowThis5551, int _argc5544, V pts_5550, V _a5547, V _a5548, V _a5549, V[] _rest5545) => {
V Q_5552 = default;
Q_5552 = InvokeC(pts_5550, "map", ref _ic[1501], FnTup((V _arrowThis5560, int _argc5553, V p_5559, V _a5556, V _a5557, V _a5558, V[] _rest5554) => {
return CallT(S3_5447, V.Undef, GetIdx(p_5559, 0D), GetIdx(p_5559, 1D));
}, 1, "", true));
return Call(runs_21, V.Undef, InvokeC(Q_5552, "map", ref _ic[1502], Fn((V _arrowThis5568, int _argc5561, V q_5567, V _a5564, V _a5565, V _a5566, V[] _rest5562) => {
return GetIdx(q_5567, 0D);
}, 1, "", true)), InvokeC(Q_5552, "map", ref _ic[1503], Fn((V _arrowThis5576, int _argc5569, V q_5575, V _a5572, V _a5573, V _a5574, V[] _rest5570) => {
return GetIdx(q_5575, 1D);
}, 1, "", true)));
return default;
}, 1, "", true);
Call(set_5438, V.Undef, GetC(B_5434, "wisp", ref _ic[1504]), ((V)("d")), (Call(wl_5448, V.Undef, Arr(Arr(((V)(33D)), ((V)(40D))), Arr(((V)(38D)), ((V)(36D))), Arr(((V)(44D)), ((V)(34.5))), Arr(((V)(50D)), ((V)(35.5))), Arr(((V)(56D)), ((V)(37.5))), Arr(((V)(61D)), ((V)(37D))), Arr(((V)(66D)), ((V)(34D))))) is var _t5577 && Truthy(_t5577) ? _t5577 : ((V)("M0 0"))));
Call(set_5438, V.Undef, GetC(B_5434, "wisp2", ref _ic[1505]), ((V)("d")), (Call(wl_5448, V.Undef, Arr(Arr(((V)(28D)), ((V)(70D))), Arr(((V)(33D)), ((V)(73D))), Arr(((V)(38D)), ((V)(74.5))), Arr(((V)(43D)), ((V)(73D))), Arr(((V)(47D)), ((V)(71D))))) is var _t5578 && Truthy(_t5578) ? _t5578 : ((V)("M0 0"))));
kd_5449 = new JsStrBuf("");
InvokeC(Arr(Arr(((V)(24D)), ((V)(20D)), ((V)(0D))), Arr(((V)(78D)), ((V)(16D)), ((V)(1.7))), Arr(((V)(88D)), ((V)(36D)), ((V)(3.1)))), "forEach", ref _ic[1507], Fn((V _arrowThis5592, int _argc5579, V _a5581, V _a5582, V _a5583, V _a5584, V[] _rest5580) => {
double a_5593 = 0;
double s_5594 = 0;
Tup p_5595 = default;
V x_5587 = default;
V y_5589 = default;
V ph_5591 = default;
{ V _t5585 = ListOf(_a5581);
{ V _t5586 = GetIdx(_t5585, 0D);
x_5587 = _t5586; }
{ V _t5588 = GetIdx(_t5585, 1D);
y_5589 = _t5588; }
{ V _t5590 = GetIdx(_t5585, 2D);
ph_5591 = _t5590; }
}
a_5593 = Max(0D, FdLibm.Sin(ToNum(Add(((V)((ToNum(ts_5443) * 2.1))), ph_5591))));
s_5594 = ((1.2 + (1.4 * a_5593)) * ToNum(GetC(D_5435, "kS", ref _ic[1506])));
p_5595 = CallT(P3_5436, V.Undef, x_5587, y_5589, ((V)(0D)));
if ((a_5593 > 0.05)) {
kd_5449.S("M").N(H98(ToNum(p_5595.Get(0)))).S(" ").N(H98((ToNum(p_5595.Get(1)) - s_5594))).S("L").N(H98(ToNum(Add(p_5595.Get(0), ((V)((s_5594 * 0.3))))))).S(" ").N(H98((ToNum(p_5595.Get(1)) - (s_5594 * 0.3)))).S("L").N(H98(ToNum(Add(p_5595.Get(0), ((V)(s_5594)))))).S(" ").N(H98(ToNum(p_5595.Get(1)))).S("L").N(H98(ToNum(Add(p_5595.Get(0), ((V)((s_5594 * 0.3))))))).S(" ").N(H98(ToNum(Add(p_5595.Get(1), ((V)((s_5594 * 0.3))))))).S("L").N(H98(ToNum(p_5595.Get(0)))).S(" ").N(H98(ToNum(Add(p_5595.Get(1), ((V)(s_5594)))))).S("L").N(H98((ToNum(p_5595.Get(0)) - (s_5594 * 0.3)))).S(" ").N(H98(ToNum(Add(p_5595.Get(1), ((V)((s_5594 * 0.3))))))).S("L").N(H98((ToNum(p_5595.Get(0)) - s_5594))).S(" ").N(H98(ToNum(p_5595.Get(1)))).S("L").N(H98((ToNum(p_5595.Get(0)) - (s_5594 * 0.3)))).S(" ").N(H98((ToNum(p_5595.Get(1)) - (s_5594 * 0.3)))).S("Z");
}
return default;
}, 1, "", true));
Call(set_5438, V.Undef, GetC(B_5434, "spk", ref _ic[1508]), ((V)("d")), (((V)(kd_5449.Str)) is var _t5596 && Truthy(_t5596) ? _t5596 : ((V)("M0 0"))));
return default;
}, 2, "draw", false)).V);
return default;
}, 0, "", false), V.Undef);
        }
    }
}
